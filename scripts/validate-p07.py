#!/usr/bin/env python3
"""Independent acceptance check for P07, using only reserved synthetic rows."""
import argparse
from contextlib import contextmanager
import http.client
import json
import os
from pathlib import Path
import signal
import socket
import subprocess
import tempfile
import time

ROOT = Path(__file__).resolve().parents[1]
PORT = 18087
IDS = tuple(range(970701, 970708))
INITIAL = dict(zip(IDS, ("OPEN", "IN_REVIEW", "APPROVED", "REJECTED",
                        "OPEN", "OPEN", "OPEN")))
POLICIES = (970700, 970710)
MARKER = "P07 reserved acceptance fixture"
ID_LIST = ",".join(map(str, IDS))
POLICY_LIST = ",".join(map(str, POLICIES))


def require(ok, message):
    if not ok:
        raise RuntimeError(message)


def check(label, actual, expected):
    require(actual == expected, f"{label}: expected {expected}, observed {actual}")
    print(f"PASS {label}: {actual}", flush=True)


def sql(source):
    with tempfile.TemporaryDirectory(prefix="p07-sql-") as tmp:
        path = Path(tmp) / "check.sql"
        path.write_text(source, encoding="utf-8")
        result = subprocess.run(
            ["dotnet", "run", "--project", "tools/Insurance.DbTool",
             "--no-build", "--", "sql", str(path)],
            cwd=ROOT, capture_output=True, text=True, timeout=60)
        require(result.returncode == 0,
                "DbTool failed; inspect the local Oracle error: " + result.stderr.strip())
        return result.stdout.strip()


def scalar(query, header):
    lines = sql(query).splitlines()
    require(header in lines, f"Missing SQL result header {header}")
    return lines[lines.index(header) + 1].strip()


def snapshot():
    output = sql(f"""SELECT id, status FROM claims WHERE id IN ({ID_LIST}) ORDER BY id
-- @statement
SELECT claim_id, old_status, new_status, NVL(reason,'<NULL>') AS reason
FROM claim_audit WHERE claim_id IN ({ID_LIST}) ORDER BY id""")
    states, audits = {}, []
    section = None
    for line in output.splitlines():
        if line == "ID | STATUS":
            section = "states"
        elif line == "CLAIM_ID | OLD_STATUS | NEW_STATUS | REASON":
            section = "audits"
        elif " | " in line and section == "states":
            ident, status = line.split(" | ")
            states[int(ident)] = status
        elif " | " in line and section == "audits":
            ident, old, new, reason = line.split(" | ", 3)
            audits.append((int(ident), old, new, reason))
    require(section == "audits", "Unexpected snapshot SQL output")
    return states, audits


def seed():
    # Collisions are rejected in the same PL/SQL unit before any writes.
    inserts = []
    for ident, status in INITIAL.items():
        policy = 970710 if ident == 970705 else 970700
        inserts.append(f"INSERT INTO claims (id,policy_id,incident_date,reported_at,amount,status,description) "
                       f"VALUES ({ident},{policy},DATE '2026-05-01',DATE '2026-05-02',10,'{status}','{MARKER}');")
    sql(f"""DECLARE
  n NUMBER;
BEGIN
  SELECT COUNT(*) INTO n FROM policies
    WHERE id IN ({POLICY_LIST}) OR policy_number IN ('P07-FIXTURE-A','P07-FIXTURE-B');
  IF n <> 0 THEN raise_application_error(-20071,'P07 policy collision'); END IF;
  SELECT COUNT(*) INTO n FROM claims WHERE id IN ({ID_LIST});
  IF n <> 0 THEN raise_application_error(-20072,'P07 claim collision'); END IF;
  INSERT INTO policies (id,policy_number,customer_ref,active_from,active_to,status)
    VALUES (970700,'P07-FIXTURE-A','CUSTOMER-A',DATE '2026-01-01',DATE '2026-12-31','ACTIVE');
  INSERT INTO policies (id,policy_number,customer_ref,active_from,active_to,status)
    VALUES (970710,'P07-FIXTURE-B','CUSTOMER-B',DATE '2026-01-01',DATE '2026-12-31','ACTIVE');
  {chr(10).join(inserts)}
  COMMIT;
EXCEPTION WHEN OTHERS THEN ROLLBACK; RAISE;
END;""")


def clean():
    # Never delete arbitrary rows or reuse an occupied fixture range.
    sql(f"""BEGIN
  DELETE FROM claim_audit WHERE claim_id IN (
    SELECT id FROM claims WHERE id IN ({ID_LIST}) AND description = '{MARKER}'
      AND policy_id IN ({POLICY_LIST}));
  DELETE FROM claims WHERE id IN ({ID_LIST}) AND description = '{MARKER}'
    AND policy_id IN ({POLICY_LIST});
  DELETE FROM policies WHERE (id=970700 AND policy_number='P07-FIXTURE-A')
    OR (id=970710 AND policy_number='P07-FIXTURE-B');
  COMMIT;
EXCEPTION WHEN OTHERS THEN ROLLBACK; RAISE;
END;""")
    check("fixture cleanup", snapshot(), ({}, []))
    check("fixture policies removed",
          scalar(f"SELECT COUNT(*) AS N FROM policies WHERE id IN ({POLICY_LIST})", "N"), "0")


def fixture_check():
    check("lab database user", scalar("SELECT USER AS DB_USER FROM dual", "DB_USER"), "CLAIMS_APP")
    check("fault constraint enabled and validated", scalar(
        "SELECT COUNT(*) AS N FROM user_constraints WHERE table_name='CLAIM_AUDIT' "
        "AND constraint_name='P07_AUDIT_FAULT_CK' AND status='ENABLED' AND validated='VALIDATED'", "N"), "1")
    check("initial synthetic state", snapshot(), (INITIAL, []))
    # Verify a real permitted insert and the expected ORA-02290 in one session;
    # explicitly roll back both. This tests the fixture, not the implementation.
    sql("""BEGIN
  INSERT INTO claim_audit (claim_id,old_status,new_status)
    VALUES (970701,'OPEN','IN_REVIEW');
  BEGIN
    INSERT INTO claim_audit (claim_id,old_status,new_status)
      VALUES (970707,'OPEN','IN_REVIEW');
    raise_application_error(-20073,'P07 fault did not occur');
  EXCEPTION WHEN OTHERS THEN
    IF SQLCODE <> -2290 THEN RAISE; END IF;
  END;
  ROLLBACK;
EXCEPTION WHEN OTHERS THEN ROLLBACK; RAISE;
END;""")
    check("fixture allows normal insert and rejects reserved audit (ORA-02290)",
          snapshot(), (INITIAL, []))


def request(method, path, payload=None, identities=()):
    conn = http.client.HTTPConnection("127.0.0.1", PORT, timeout=10)
    body = json.dumps(payload).encode() if payload is not None else None
    try:
        conn.putrequest(method, path)
        for identity in identities:
            conn.putheader("X-Lab-Identity", identity)
        if body is not None:
            conn.putheader("Content-Type", "application/json")
            conn.putheader("Content-Length", str(len(body)))
        conn.endheaders(body)
        response = conn.getresponse()
        return response.status, response.read().decode("utf-8", errors="replace")
    finally:
        conn.close()


def port_free():
    with socket.socket() as sock:
        require(sock.connect_ex(("127.0.0.1", PORT)) != 0,
                f"Port {PORT} busy; stop only your own previous P07 API")


@contextmanager
def api(lab):
    port_free()
    env = os.environ.copy()
    mode = "P07Lab" if lab else "Production"
    env.update(DOTNET_ENVIRONMENT=mode, ASPNETCORE_ENVIRONMENT=mode)
    env.pop("P07_LAB_ENABLED", None)
    if lab:
        env["P07_LAB_ENABLED"] = "1"
    with tempfile.TemporaryFile() as log:
        proc = subprocess.Popen(
            ["dotnet", "run", "--project", "src/Insurance.Api", "--no-build",
             "--no-launch-profile", "--", "--urls", f"http://127.0.0.1:{PORT}"],
            cwd=ROOT, env=env, stdout=log, stderr=log, start_new_session=True)
        try:
            for _ in range(60):
                require(proc.poll() is None, "API exited before health check")
                try:
                    code, body = request("GET", "/health")
                    if code == 200:
                        data = json.loads(body)
                        if data.get("status") == "healthy" and data.get("database") == "oracle" and (
                                not lab or data.get("mode") == "P07Lab"):
                            break
                except (OSError, ValueError, http.client.HTTPException):
                    pass
                time.sleep(1)
            else:
                raise RuntimeError("API/Oracle health not ready")
            yield
        finally:
            # Only the process group created by this validator.
            try:
                os.killpg(proc.pid, signal.SIGTERM)
            except ProcessLookupError:
                pass
            try:
                proc.wait(timeout=10)
            except subprocess.TimeoutExpired:
                os.killpg(proc.pid, signal.SIGKILL)
                proc.wait()


def exercise():
    states, audits = INITIAL.copy(), []
    def patch(ident, status, reason=None, identities=("CUSTOMER-A",)):
        payload = {"status": status}
        if reason is not None:
            payload["reason"] = reason
        return request("PATCH", f"/claims/{ident}/status", payload, identities)

    def unchanged(label, result, code):
        check(label + " HTTP", result[0], code)
        check(label + " persisted state/audit", snapshot(), (states, audits))

    def valid(label, ident, target, reason=None, identities=("CUSTOMER-A",)):
        old = states[ident]
        result = patch(ident, target, reason, identities)
        require(result[0] in (200, 204), f"{label}: HTTP {result[0]}")
        print(f"PASS {label} HTTP: {result[0]}", flush=True)
        states[ident] = target
        audits.append((ident, old, target, reason or "<NULL>"))
        check(label + " persisted state/audit", snapshot(), (states, audits))

    with api(True):
        print("PASS isolated P07Lab health", flush=True)
        unchanged("missing identity", patch(970706, "IN_REVIEW", identities=()), 401)
        unchanged("unknown identity", patch(970706, "IN_REVIEW", identities=("UNKNOWN",)), 401)
        unchanged("multiple identities", patch(970706, "IN_REVIEW", identities=("CUSTOMER-A","CUSTOMER-B")), 401)
        unchanged("foreign claim A to B", patch(970705, "IN_REVIEW"), 404)
        unchanged("foreign claim B to A", patch(970706, "IN_REVIEW", identities=("CUSTOMER-B",)), 404)
        # A positive identifier outside the reserved rows must be absent.
        check("missing claim fixture", scalar("SELECT COUNT(*) AS N FROM claims WHERE id=970799", "N"), "0")
        unchanged("missing claim", patch(970799, "IN_REVIEW"), 404)
        unchanged("unknown status", patch(970706, "ACTIVE"), 400)
        unchanged("skip intermediate", patch(970706, "APPROVED"), 409)
        unchanged("same state", patch(970706, "OPEN"), 409)
        unchanged("approved final", patch(970703, "IN_REVIEW"), 409)
        unchanged("rejected final", patch(970704, "IN_REVIEW"), 409)
        unchanged("reject without reason", patch(970702, "REJECTED"), 400)
        unchanged("reject blank reason", patch(970702, "REJECTED", "   "), 400)
        unchanged("reject oversized reason", patch(970702, "REJECTED", "x"*201), 400)
        valid("open to review", 970701, "IN_REVIEW")
        valid("review to approved", 970701, "APPROVED")
        valid("review to rejected", 970702, "REJECTED", "Synthetic decision")
        valid("B own claim", 970705, "IN_REVIEW", identities=("CUSTOMER-B",))
        result = patch(970707, "IN_REVIEW")
        unchanged("audit insertion fault rollback", result, 500)
        require("ORA-" not in result[1].upper() and "P07_AUDIT_FAULT_CK" not in result[1].upper(),
                "Internal Oracle detail exposed")
        print("PASS generic error on audit fault", flush=True)

    with api(False):
        unchanged("PATCH absent in normal mode", patch(970706, "IN_REVIEW"), 404)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    modes = parser.add_mutually_exclusive_group(required=True)
    modes.add_argument("--fixture-only", action="store_true")
    modes.add_argument("--expect-implemented", action="store_true")
    args = parser.parse_args()
    require(scalar("SELECT USER AS DB_USER FROM dual", "DB_USER") == "CLAIMS_APP",
            "Use only your isolated lab schema")
    if args.expect_implemented:
        port_free()
    seed()  # If collision/failure: no cleanup of pre-existing rows.
    try:
        fixture_check()
        if args.expect_implemented:
            exercise()
    finally:
        clean()
    print("P07 FIXTURE PASS" if args.fixture_only else "P07 HTTP/ORACLE PASS")


if __name__ == "__main__":
    main()
