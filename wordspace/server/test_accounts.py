import hashlib
import sqlite3
import threading
import unittest

import accounts


class AccountTests(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(":memory:")
        self.addCleanup(self.db.close)
        self.db.row_factory = sqlite3.Row
        self.db.execute("CREATE TABLE leaderboard(player_id PRIMARY KEY, token_hash, name, level, points, updated_at)")
        accounts.initialize(self.db)
        self.data = dict(email="Player@example.org", password="a long test phrase", name="Player")
        accounts._attempts.clear()

    def request(self, mode, token="", **updates):
        return accounts.handle(mode, dict(self.data, **updates), token, "test", self.db,
            threading.RLock(), str.strip, lambda s: len(s) >= 2,
            lambda s: self.db.execute("SELECT 1 FROM leaderboard WHERE lower(name)=lower(?)", (s,)).fetchone())

    def test_registration_login_and_logout(self):
        player, status = self.request("register")
        self.assertEqual(status, 200)
        self.assertNotIn("email", player)
        self.assertEqual(self.request("register", email="player@example.org", name="Other")[1], 409)
        self.assertEqual(self.request("register", email="other@example.org", name="PLAYER")[1], 409)
        self.assertEqual(self.request("login", password="wrong password!")[1], 401)
        second, status = self.request("login", email="player@example.org", name=None)
        self.assertEqual(status, 200)
        self.assertEqual(player["playerId"], second["playerId"])
        self.assertEqual(second["name"], "Player")
        self.assertNotEqual(second["token"], player["token"])
        self.request("logout", player["token"])
        self.assertFalse(accounts.authorized(self.db, player["playerId"], accounts.digest(player["token"])))
        self.assertTrue(accounts.authorized(self.db, player["playerId"], accounts.digest(second["token"])))
        self.db.execute("UPDATE sessions SET expires=0")
        self.assertFalse(accounts.authorized(self.db, player["playerId"], accounts.digest(second["token"])))

    def test_link_requires_legacy_token(self):
        pid = "1" * 32
        token = "2" * 64
        self.db.execute("INSERT INTO leaderboard VALUES (?,?, 'OldName','B1',333,0)",
                        (pid, hashlib.sha256(token.encode()).hexdigest()))
        self.assertEqual(self.request("link", "3" * 64, playerId=pid)[1], 403)
        result, status = self.request("link", token, playerId=pid)
        self.assertEqual(status, 200)
        self.assertEqual((result["name"], result["level"], result["points"]), ("OldName","B1",333))
        self.assertEqual(self.request("link", token, playerId=pid, email="other@example.org")[1], 403)

    def test_validation(self):
        self.assertEqual(self.request("register", email="no-address")[1], 400)
        self.assertEqual(self.request("register", password="short")[1], 400)
        for _ in range(10):
            self.assertTrue(accounts.allowed(("account", "player@example.org"), 10))
        self.assertEqual(self.request("login")[1], 429)

    def test_email_verification_and_password_reset(self):
        player, status = self.request("register")
        self.assertEqual(status, 200)
        self.assertFalse(player["verified"])
        res, code_status = self.request("send_code", purpose="reset")
        self.assertEqual(code_status, 503)
        self.assertEqual(res["error"], "mail_unavailable")

        v_code = accounts._issue_code(self.db, "player@example.org", "verify")
        self.assertEqual(self.request("verify_email", code="000000")[1], 400)
        res, v_status = self.request("verify_email", code=v_code)
        self.assertEqual(v_status, 200)
        self.assertTrue(res["verified"])

        r_code = accounts._issue_code(self.db, "player@example.org", "reset")
        res, r_status = self.request("reset_password", code=r_code, newPassword="brand new long phrase")
        self.assertEqual(r_status, 200)
        self.assertEqual(res["playerId"], player["playerId"])
        self.assertTrue(res["verified"])
        self.assertFalse(accounts.authorized(self.db, player["playerId"], accounts.digest(player["token"])))
        self.assertEqual(self.request("login", password="a long test phrase")[1], 401)
        self.assertEqual(self.request("login", password="brand new long phrase")[1], 200)

    def test_verify_enumeration_and_reset_dos_guard(self):
        orig_host = accounts.os.environ.get("WORDSPACE_SMTP_HOST")
        orig_from = accounts.os.environ.get("WORDSPACE_SMTP_FROM")
        accounts.os.environ["WORDSPACE_SMTP_HOST"] = "127.0.0.1"
        accounts.os.environ["WORDSPACE_SMTP_FROM"] = "noreply@example.org"
        try:
            res, st = self.request("send_code", email="missing@example.org", purpose="verify")
            self.assertEqual(st, 200)
            self.assertTrue(res["ok"])
        finally:
            if orig_host is None:
                accounts.os.environ.pop("WORDSPACE_SMTP_HOST", None)
            else:
                accounts.os.environ["WORDSPACE_SMTP_HOST"] = orig_host
            if orig_from is None:
                accounts.os.environ.pop("WORDSPACE_SMTP_FROM", None)
            else:
                accounts.os.environ["WORDSPACE_SMTP_FROM"] = orig_from

        self.request("register")
        # Acquire both scrypt slots; reset_password with bad code should still reject 400 immediately
        # without waiting on or exhausting scrypt semaphore slots.
        self.assertTrue(accounts._slots.acquire(timeout=0.5))
        self.assertTrue(accounts._slots.acquire(timeout=0.5))
        try:
            res, st = self.request("reset_password", code="000000", newPassword="brand new long phrase")
            self.assertEqual(st, 400)
            self.assertEqual(res["error"], "bad_code")
        finally:
            accounts._slots.release()
            accounts._slots.release()

    def test_https_email_providers(self):
        orig = dict(accounts.os.environ)
        captured = []

        class _DummyResp:
            status = 200
            def __enter__(self): return self
            def __exit__(self, *a): return False
            def read(self): return b"{}"

        orig_urlopen = accounts.urllib.request.urlopen
        def fake_urlopen(req, timeout=None, context=None):
            captured.append((req.full_url, dict(req.header_items()), accounts.json.loads(req.data.decode("utf-8"))))
            return _DummyResp()

        accounts.urllib.request.urlopen = fake_urlopen
        try:
            accounts.os.environ.clear()
            accounts.os.environ.update(orig)
            accounts.os.environ["WORDSPACE_BREVO_API_KEY"] = "test-brevo-key"
            accounts.os.environ["WORDSPACE_SMTP_FROM"] = "sender@gmail.com"
            self.assertTrue(accounts.smtp_configured())
            self.assertTrue(accounts._send_email("user@example.org", "Subj", "Body"))
            self.assertEqual(captured[-1][0], "https://api.brevo.com/v3/smtp/email")
            self.assertEqual(captured[-1][2]["sender"]["email"], "sender@gmail.com")

            accounts.os.environ.pop("WORDSPACE_BREVO_API_KEY", None)
            accounts.os.environ["WORDSPACE_MAIL_WEBHOOK_URL"] = "https://script.google.com/macros/s/test/exec"
            accounts.os.environ["WORDSPACE_MAIL_WEBHOOK_TOKEN"] = "sec"
            self.assertTrue(accounts.smtp_configured())
            self.assertTrue(accounts._send_email("user@example.org", "Subj2", "Body2"))
            self.assertEqual(captured[-1][0], "https://script.google.com/macros/s/test/exec")
            self.assertEqual(captured[-1][2]["token"], "sec")
        finally:
            accounts.urllib.request.urlopen = orig_urlopen
            accounts.os.environ.clear()
            accounts.os.environ.update(orig)


if __name__ == "__main__":
    unittest.main()
