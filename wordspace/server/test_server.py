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


if __name__ == "__main__":
    unittest.main()
