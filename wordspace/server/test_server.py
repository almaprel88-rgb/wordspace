import http.client
import json
import os
import tempfile
import threading
import unittest

os.environ.setdefault("WORDSPACE_DISABLE_BOT", "1")
_TMP_DIR = tempfile.TemporaryDirectory()
os.environ.setdefault("WORDSPACE_DB_PATH", os.path.join(_TMP_DIR.name, "test_wordspace.db"))

import accounts  # noqa: E402
import server  # noqa: E402


class ServerSecurityTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.httpd = server.WordspaceHTTPServer(("127.0.0.1", 0), server.WordspaceHandler)
        cls.port = cls.httpd.server_address[1]
        cls.thread = threading.Thread(target=cls.httpd.serve_forever, daemon=True)
        cls.thread.start()

    @classmethod
    def tearDownClass(cls):
        cls.httpd.shutdown()
        cls.httpd.server_close()
        server.DB_CONN.close()
        _TMP_DIR.cleanup()

    def setUp(self):
        accounts._attempts.clear()
        with server.db_lock, server.DB_CONN:
            for tbl in ("sessions", "email_codes", "accounts", "collections", "leaderboard", "visits"):
                server.DB_CONN.execute(f"DELETE FROM {tbl}")

    def request(self, method, path, body=None, headers=None):
        conn = http.client.HTTPConnection("127.0.0.1", self.port, timeout=5)
        try:
            hdrs = dict(headers or {})
            payload = None
            if body is not None:
                payload = json.dumps(body).encode("utf-8")
                hdrs.setdefault("Content-Type", "application/json")
            conn.request(method, path, body=payload, headers=hdrs)
            resp = conn.getresponse()
            raw = resp.read()
            return resp.status, dict(resp.getheaders()), raw
        finally:
            conn.close()

    def test_security_headers_and_static_dotfiles_blocked(self):
        status, headers, raw = self.request("GET", "/ranking")
        self.assertEqual(status, 200)
        low = {k.lower(): v for k, v in headers.items()}
        self.assertEqual(low.get("x-frame-options"), "DENY")
        self.assertEqual(low.get("x-content-type-options"), "nosniff")
        self.assertEqual(low.get("referrer-policy"), "strict-origin-when-cross-origin")
        self.assertIn("script-src 'self'", low.get("content-security-policy", ""))
        self.assertIn("frame-ancestors 'none'", low.get("content-security-policy", ""))
        self.assertNotIn(b"onclick=", raw)

        for blocked in ("/.env", "/.git/HEAD", "/server/server.py", "/server.py", "/tg_config.json", "/wordspace.db"):
            st, _, _ = self.request("GET", blocked)
            self.assertEqual(st, 404, f"Expected 404 for {blocked}")

    def test_cf_connecting_ip_spoofing_blocked_when_untrusted(self):
        # Even if attacker rotates CF-Connecting-IP on every request, X-Real-IP governs rate limit.
        for i in range(12):
            pid = f"{i:032x}"
            tok = f"{i:064x}"
            st, _, _ = self.request(
                "PUT",
                f"/api/leaderboard/{pid}",
                body={"name": f"Guest{i:02d}", "level": "A1", "points": 100},
                headers={
                    "Authorization": f"Bearer {tok}",
                    "X-Real-IP": "198.51.100.10",
                    "CF-Connecting-IP": f"203.0.113.{i + 1}",
                },
            )
            self.assertEqual(st, 200)

        st, _, _ = self.request(
            "PUT",
            f"/api/leaderboard/{99:032x}",
            body={"name": "GuestOverflow", "level": "A1", "points": 100},
            headers={
                "Authorization": f"Bearer {99:064x}",
                "X-Real-IP": "198.51.100.10",
                "CF-Connecting-IP": "203.0.113.250",
            },
        )
        self.assertEqual(st, 429)

    def test_cloud_progress_http_endpoints(self):
        st, _, _ = self.request("GET", "/api/progress")
        self.assertEqual(st, 401)
        st_reg, _, raw_reg = self.request(
            "POST",
            "/api/account/register",
            body={"email": "cloud@example.org", "password": "a long secure phrase", "name": "CloudUser"},
        )
        self.assertEqual(st_reg, 200)
        tok = json.loads(raw_reg.decode("utf-8"))["token"]
        hdrs = {"Authorization": f"Bearer {tok}"}

        st_get, _, raw_get = self.request("GET", "/api/progress", headers=hdrs)
        self.assertEqual(st_get, 200)
        self.assertEqual(json.loads(raw_get.decode("utf-8"))["revision"], 0)

        st_put, _, raw_put = self.request(
            "PUT",
            "/api/progress",
            body={
                "baseRevision": 0,
                "progress": {
                    "words": {"waiter": {"level": 3, "due": "2026-12-30", "difficult": False}},
                    "favorites": ["waiter"],
                    "level": "A2",
                },
            },
            headers=hdrs,
        )
        self.assertEqual(st_put, 200)
        put_data = json.loads(raw_put.decode("utf-8"))
        self.assertEqual(put_data["revision"], 1)
        self.assertEqual(put_data["progress"]["words"]["waiter"]["level"], 3)

        st_get2, _, raw_get2 = self.request("GET", "/api/progress", headers=hdrs)
        self.assertEqual(st_get2, 200)
        self.assertEqual(json.loads(raw_get2.decode("utf-8"))["progress"]["favorites"], ["waiter"])


if __name__ == "__main__":
    unittest.main()
