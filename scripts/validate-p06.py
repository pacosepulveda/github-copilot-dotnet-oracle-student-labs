#!/usr/bin/env python3
"""Read-only HTTP/Oracle contract check for isolated P06Lab; build first."""
import argparse
import json
import os
from pathlib import Path
import socket
import subprocess
import tempfile
import time
from urllib.error import HTTPError, URLError
from urllib.parse import urlencode
from urllib.request import Request, urlopen

ROOT = Path(__file__).resolve().parents[1]
BASE = "http://127.0.0.1:18086"
CONFIG = ROOT / "src/Insurance.Api/appsettings.P06Lab.json"
ROUTE = "/lab/p06/policies/{}/claims"
FIELDS = {"id", "policyId", "incidentDate", "amount", "status"}
FULL = FIELDS | {"description", "reportedAt"}


def require(condition, message):
    if not condition:
        raise RuntimeError(message)


def http(path, identity=None, params=None):
    if params:
        path += "?" + urlencode(params)
    headers = {} if identity is None else {"X-Lab-Identity": identity}
    try:
        with urlopen(Request(BASE + path, headers=headers), timeout=10) as response:
            data = response.read()
            return response.status, json.loads(data) if data else None
    except HTTPError as exc:
        data = exc.read()
        try:
            body = json.loads(data) if data else None
        except ValueError:
            body = None
        return exc.code, body


def check(label, actual, expected):
    require(actual == expected, f"{label}: expected {expected}, observed {actual}")
    print(f"PASS {label}: {actual}", flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    modes = parser.add_mutually_exclusive_group(required=True)
    modes.add_argument("--expect-vulnerable", action="store_true")
    modes.add_argument("--expect-fixed", action="store_true")
    args = parser.parse_args()
    fixed = args.expect_fixed
    config = json.loads(CONFIG.read_text()) if CONFIG.exists() else {}
    token = config.get("P06Lab", {}).get("ExampleToken")
    check("versioned configuration marker present", bool(token), not fixed)

    with socket.socket() as sock:
        require(sock.connect_ex(("127.0.0.1", 18086)) != 0,
                "Port 18086 already in use; stop only your previous P06 instance.")
    env = os.environ.copy()
    env.update(DOTNET_ENVIRONMENT="P06Lab", ASPNETCORE_ENVIRONMENT="P06Lab",
               P06_LAB_ENABLED="1")
    env.pop("P06Lab__ExampleToken", None)
    if fixed:
        env["P06Lab__ExampleToken"] = "P06-EXTERNAL-DEMO-MARKER"
    # Run without launch profile; explicit Kestrel loopback binding is in Program.cs.
    with tempfile.TemporaryFile() as log:
        proc = subprocess.Popen(
            ["dotnet", "run", "--project", "src/Insurance.Api", "--no-build",
             "--no-launch-profile"], cwd=ROOT, env=env, stdout=log, stderr=log)
        try:
            for _ in range(60):
                require(proc.poll() is None, "Lab API exited before health check")
                try:
                    code, body = http("/health")
                    if code == 200 and body == {
                        "status": "healthy", "database": "oracle", "mode": "P06Lab"
                    }:
                        break
                except (URLError, TimeoutError, ValueError):
                    pass
                time.sleep(1)
            else:
                raise RuntimeError("Lab API/Oracle health not ready")
            print("PASS isolated P06Lab health", flush=True)
            check("legacy route absent in lab mode", http("/claims")[0], 404)

            code, own = http(ROUTE.format(101), "CUSTOMER-A")
            check("A own policy", code, 200)
            require(isinstance(own, list) and {1001, 1002}.issubset(
                {row["id"] for row in own}), "Expected seed claims missing")
            require(all(row["policyId"] == 101 for row in own), "Foreign policy rows")
            require(all(set(row) == (FIELDS if fixed else FULL) for row in own),
                    "Unexpected response fields")
            print("PASS response field contract for selected checkpoint", flush=True)

            code, own_b = http(ROUTE.format(102), "CUSTOMER-B")
            check("B own policy", code, 200)
            require(any(row["id"] == 1003 for row in own_b), "Expected claim 1003")
            code, foreign = http(ROUTE.format(102), "CUSTOMER-A")
            check("A foreign policy", code, 404 if fixed else 200)
            if not fixed:
                require(any(row["id"] == 1003 for row in foreign),
                        "Expected synthetic access defect not reproduced")
            check("B foreign policy", http(ROUTE.format(101), "CUSTOMER-B")[0],
                  404 if fixed else 200)
            check("missing policy", http(ROUTE.format(999999), "CUSTOMER-A")[0], 404)
            check("missing identity", http(ROUTE.format(101))[0], 401)
            check("unknown identity", http(ROUTE.format(101), "UNKNOWN")[0], 401)
            code, filtered = http(ROUTE.format(101), "CUSTOMER-A",
                                  {"status": " open ", "search": "Synthetic claim A"})
            check("valid combined filters", code, 200)
            require(any(row["id"] == 1001 for row in filtered)
                    and all(row["status"] == "OPEN" and row["policyId"] == 101
                            for row in filtered), "Combined filters incorrect")
            code, invalid = http(ROUTE.format(101), "CUSTOMER-A", {"status": "ACTIVE"})
            check("invalid status on own policy", code, 400 if fixed else 200)
            if not fixed:
                require(invalid == [], "Expected empty result for invalid status")
            code, quoted = http(ROUTE.format(101), "CUSTOMER-A",
                                {"search": "P06 text's apostrophe"})
            check("literal apostrophe", code, 200 if fixed else 500)
            if fixed:
                require(quoted == [], "Unexpected result for literal search")
            else:
                require(isinstance(quoted, dict) and
                        quoted.get("detail") ==
                        "An unexpected error occurred while processing the query.",
                        "Expected controlled error without Oracle details")
        finally:
            if proc.poll() is None:
                proc.terminate()
                try:
                    proc.wait(timeout=10)
                except subprocess.TimeoutExpired:
                    proc.kill()
                    proc.wait()
    print("P06 HTTP/Oracle PASS (" +
          ("corrected contract" if fixed else "intentional defects reproduced") + ")")


if __name__ == "__main__":
    main()
