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


if __name__ == "__main__":
    unittest.main()
