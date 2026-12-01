#!/usr/bin/env python3
"""
P03 Validation: GET /policies/{id}/claims/summary endpoint
Tests against live API at http://127.0.0.1:8080
Uses only Python 3 standard library.
"""

import json
import sys
import urllib.request
import urllib.error
from decimal import Decimal
from typing import Optional, Dict, Any

API_BASE_URL = "http://127.0.0.1:8080"
ENDPOINT = "/policies/{id}/claims/summary"
TIMEOUT_SECONDS = 5

class TestResult:
    def __init__(self, name: str):
        self.name = name
        self.passed = False
        self.message = ""

    def fail(self, msg: str) -> None:
        self.passed = False
        self.message = msg

    def pass_test(self) -> None:
        self.passed = True
        self.message = "OK"

    def report(self) -> str:
        status = "PASS" if self.passed else "FAIL"
        return f"[{status}] {self.name}: {self.message}"

def fetch_summary(policy_id: int) -> tuple[Optional[Dict[str, Any]], int, str]:
    """Fetch claims summary for a policy. Returns (json_body, http_status, response_text)."""
    url = f"{API_BASE_URL}{ENDPOINT}".format(id=policy_id)
    try:
        with urllib.request.urlopen(url, timeout=TIMEOUT_SECONDS) as response:
            status = response.status
            body_text = response.read().decode("utf-8")
            json_body = json.loads(body_text, parse_float=Decimal)
            return json_body, status, body_text
    except urllib.error.HTTPError as e:
        body_text = e.read().decode("utf-8")
        return None, e.code, body_text
    except (urllib.error.URLError, TimeoutError) as e:
        raise RuntimeError(f"Connection error to {url}: {e}")

def validate_json_structure(body: Dict[str, Any], policy_id: int, expected_count: int,
                           expected_total: Decimal, expected_by_status: Dict[str, int]) -> Optional[str]:
    """Validate JSON structure and values. Returns error message if invalid, None if valid."""
    required_fields = ["policyId", "claimCount", "totalAmount", "byStatus"]
    for field in required_fields:
        if field not in body:
            return f"Missing required field: {field}"

    if body["policyId"] != policy_id:
        return f"policyId: expected {policy_id}, got {body['policyId']}"
    if body["claimCount"] != expected_count:
        return f"claimCount: expected {expected_count}, got {body['claimCount']}"
    if Decimal(str(body["totalAmount"])) != expected_total:
        return f"totalAmount: expected {expected_total}, got {body['totalAmount']}"

    by_status = body["byStatus"]
    if not isinstance(by_status, dict):
        return f"byStatus: expected dict, got {type(by_status).__name__}"
    if by_status != expected_by_status:
        return f"byStatus: expected {expected_by_status}, got {by_status}"

    return None

def test_policy_101() -> TestResult:
    """Policy 101: 2 claims, 1500 total, OPEN: 1, IN_REVIEW: 1"""
    result = TestResult("Policy 101 (2 claims)")
    try:
        body, status, response_text = fetch_summary(101)
        if status != 200:
            result.fail(f"Expected HTTP 200, got {status}")
            return result
        if body is None:
            result.fail("Response body is null")
            return result

        error = validate_json_structure(body, 101, 2, Decimal("1500.00"), {"OPEN": 1, "IN_REVIEW": 1})
        if error:
            result.fail(error)
            return result

        result.pass_test()
    except Exception as e:
        result.fail(str(e))
    return result

def test_policy_102() -> TestResult:
    """Policy 102: 1 claim, 250 total, APPROVED: 1"""
    result = TestResult("Policy 102 (1 claim)")
    try:
        body, status, response_text = fetch_summary(102)
        if status != 200:
            result.fail(f"Expected HTTP 200, got {status}")
            return result
        if body is None:
            result.fail("Response body is null")
            return result

        error = validate_json_structure(body, 102, 1, Decimal("250.00"), {"APPROVED": 1})
        if error:
            result.fail(error)
            return result

        result.pass_test()
    except Exception as e:
        result.fail(str(e))
    return result

def test_policy_103() -> TestResult:
    """Policy 103: 0 claims, 0 total, empty byStatus"""
    result = TestResult("Policy 103 (empty)")
    try:
        body, status, response_text = fetch_summary(103)
        if status != 200:
            result.fail(f"Expected HTTP 200, got {status}")
            return result
        if body is None:
            result.fail("Response body is null")
            return result

        error = validate_json_structure(body, 103, 0, Decimal("0.00"), {})
        if error:
            result.fail(error)
            return result

        result.pass_test()
    except Exception as e:
        result.fail(str(e))
    return result

def test_policy_104() -> TestResult:
    """Policy 104: 0 claims, 0 total, empty byStatus"""
    result = TestResult("Policy 104 (empty)")
    try:
        body, status, response_text = fetch_summary(104)
        if status != 200:
            result.fail(f"Expected HTTP 200, got {status}")
            return result
        if body is None:
            result.fail("Response body is null")
            return result

        error = validate_json_structure(body, 104, 0, Decimal("0.00"), {})
        if error:
            result.fail(error)
            return result

        result.pass_test()
    except Exception as e:
        result.fail(str(e))
    return result

def test_policy_99999() -> TestResult:
    """Policy 99999: HTTP 404, empty body"""
    result = TestResult("Policy 99999 (nonexistent)")
    try:
        body, status, response_text = fetch_summary(99999)
        if status != 404:
            result.fail(f"Expected HTTP 404, got {status}")
            return result
        if body is not None:
            result.fail(f"Expected no JSON body, got {body}")
            return result
        if response_text.strip() != "":
            result.fail(f"Expected empty response body, got: {response_text}")
            return result

        result.pass_test()
    except Exception as e:
        result.fail(str(e))
    return result

def main() -> int:
    print("P03 Validation: GET /policies/{id}/claims/summary")
    print(f"API Base URL: {API_BASE_URL}")
    print(f"Timeout: {TIMEOUT_SECONDS}s\n")

    results = [
        test_policy_101(),
        test_policy_102(),
        test_policy_103(),
        test_policy_104(),
        test_policy_99999(),
    ]

    for r in results:
        print(r.report())

    passed = sum(1 for r in results if r.passed)
    total = len(results)
    print(f"\nResults: {passed}/{total} passed")

    return 0 if passed == total else 1

if __name__ == "__main__":
    sys.exit(main())