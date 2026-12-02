#!/usr/bin/env python3
"""Real HTTP/Oracle acceptance check; requires a successful solution build."""
import argparse
import json
from pathlib import Path
import os
import signal
import socket
import subprocess
import tempfile
import time
from urllib.request import Request, urlopen
from urllib.error import HTTPError, URLError
import uuid

ROOT = Path(__file__).resolve().parents[1]
BASE = "http://127.0.0.1:18085"
PORT = 18085


def require(condition, message):
    if not condition:
        raise RuntimeError(message)


def http(path, payload=None):
    data = None if payload is None else json.dumps(payload).encode()
    request = Request(BASE + path, data=data,
                      headers={"Content-Type": "application/json"} if data else {})
    try:
        with urlopen(request, timeout=8) as response:
            return response.status, response.headers, response.read()
    except HTTPError as error:
        with error:
            return error.code, error.headers, error.read()


def sql(text):
    with tempfile.NamedTemporaryFile(mode="w", suffix=".sql") as fixture:
        fixture.write(text)
        fixture.flush()
        subprocess.run(["dotnet", "run", "--project", "tools/Insurance.DbTool",
                        "--no-build", "--", "sql", fixture.name],
                       cwd=ROOT, check=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--expect-bug", action="store_true")
    mode.add_argument("--expect-fixed", action="store_true")
    args = parser.parse_args()
    marker = "P05-VERIFY-" + uuid.uuid4().hex
    # Refuse to contact an API that belongs to another session.
    with socket.socket() as sock:
        try:
            sock.bind(("127.0.0.1", PORT))
        except OSError as error:
            raise RuntimeError("Port 18085 is busy; stop only your own P05 API") from error

    print("P05 marker:", marker, flush=True)
    attempted = False
    with tempfile.TemporaryFile() as log:
        proc = subprocess.Popen(
            ["dotnet", "run", "--project", "src/Insurance.Api", "--no-build",
             "--no-launch-profile", "--", "--urls", BASE],
            cwd=ROOT, stdout=log, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            deadline = time.monotonic() + 45
            while time.monotonic() < deadline:
                require(proc.poll() is None, "P05 API exited before readiness")
                try:
                    code, _, body = http("/health")
                    if code == 200 and json.loads(body).get("database") == "oracle":
                        break
                except (URLError, TimeoutError, ValueError):
                    pass
                time.sleep(1)
            else:
                raise RuntimeError("P05 API/Oracle readiness timeout")

            attempted = True
            status, headers, body = http("/claims", {
                "policyId": 102, "incidentDate": "2026-06-30T15:30:00",
                "amount": 10, "description": marker})
            expected = 400 if args.expect_bug else 201
            print(f"P05 HTTP boundary: expected {expected}, observed {status}", flush=True)
            require(status == expected, "Unexpected HTTP boundary result")

            if args.expect_fixed:
                claim = json.loads(body)
                claim_id = claim.get("id")
                require(type(claim_id) is int and claim_id > 0, "Invalid claim id")
                require(claim.get("policyId") == 102 and claim.get("amount") == 10
                        and claim.get("status") == "OPEN"
                        and claim.get("description") == marker
                        and str(claim.get("incidentDate", ""))[:10] == "2026-06-30",
                        "Unexpected registration JSON")
                require(headers.get("Location") == f"/claims/{claim_id}",
                        "Incorrect Location")
                read_code, _, read_body = http(f"/claims/{claim_id}")
                require(read_code == 200 and json.loads(read_body).get("description") == marker,
                        "Persisted claim not found")
                predicate = f" AND id = {claim_id} AND amount = 10 AND status = 'OPEN' AND incident_date = DATE '2026-06-30'"
                expected_count = 1
            else:
                predicate = ""
                expected_count = 0

            sql(f"""DECLARE
  v_count NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_count FROM claims
    WHERE policy_id = 102 AND description = '{marker}'{predicate};
  IF v_count <> {expected_count} THEN
    RAISE_APPLICATION_ERROR(-20054, 'P05 unexpected persisted claim count');
  END IF;
END;
-- @statement
SELECT 'P05 real database persistence assertion' test_name, 'PASS' result FROM dual
""")
        finally:
            # Stop only the process group started by this script.
            try:
                os.killpg(proc.pid, signal.SIGTERM)
            except ProcessLookupError:
                pass
            try:
                proc.wait(timeout=10)
            except subprocess.TimeoutExpired:
                os.killpg(proc.pid, signal.SIGKILL)
                proc.wait()
            if attempted:
                subprocess.run(["bash", "scripts/reset-p05.sh", marker],
                               cwd=ROOT, check=True)
    print("P05 HTTP/Oracle PASS (" + ("intentional defect reproduced" if args.expect_bug
                                    else "fixed contract verified") + ")")


if __name__ == "__main__":
    main()
