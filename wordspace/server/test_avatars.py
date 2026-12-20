import sqlite3
import threading
import unittest

import accounts
import avatars


class AvatarTests(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(":memory:")
        self.addCleanup(self.db.close)
        self.db.row_factory = sqlite3.Row
        self.db.execute("CREATE TABLE leaderboard(player_id PRIMARY KEY, token_hash, name, level, points, updated_at)")
        accounts.initialize(self.db)
        avatars.initialize(self.db)
        self.pid = "c" * 32
        self.token = "a" * 64
        self.db.execute("INSERT INTO leaderboard VALUES (?,?,'Alex','A1',300,0)",
                        (self.pid, accounts.digest(self.token)))
        self.lock = threading.Lock()

    def change(self, choice, action="equip", token=None):
        data = {"playerId": self.pid, "id": choice, "action": action}
        return avatars.change(self.db, self.lock, data, token or self.token)

    def test_costs_and_milestones(self):
        self.assertEqual(self.change(4)[1], 403)
        self.assertEqual(self.change(7)[1], 403)
        self.assertEqual(self.change(7, "buy", "b" * 64)[1], 401)
        self.assertEqual(self.change(3, "buy")[1], 400)
        for _ in range(2):
            result, status = self.change(7, "buy")
            self.assertEqual(status, 200)
            self.assertEqual(result["collection"]["spent"], 100)
        self.assertEqual(self.change(8, "buy")[0]["collection"]["spent"], 300)
        self.assertEqual(self.change(9, "buy")[1], 409)
        self.assertEqual(self.change(3)[0]["collection"]["earned"], 300)
        self.assertEqual(self.change(0)[0]["collection"]["selected"], 0)
        self.assertEqual(self.change(7)[0]["collection"]["spent"], 300)
        self.assertTrue(avatars.rename(self.db, self.pid, False))
        self.assertFalse(avatars.rename(self.db, self.pid, False))

    def test_account_and_session(self):
        self.db.execute("INSERT INTO accounts(email, player_id, salt, verifier) VALUES ('a@example.org',?,1,1)", (self.pid,))
        session = accounts.session(self.db, self.pid)[0]
        self.assertEqual(self.change(7, "buy")[1], 401)
        self.assertEqual(self.change(7, "buy", session["token"])[1], 200)
        self.db.execute("DELETE FROM sessions")
        self.assertEqual(self.change(7, "equip", session["token"])[1], 401)
        new = accounts.session(self.db, self.pid)[0]
        self.assertEqual(self.change(7, "equip", new["token"])[0]["collection"]["spent"], 100)

    def test_legacy_and_cosmic_items(self):
        self.db.execute("INSERT INTO collections(player_id,owned,selected) VALUES (?,?,7)", (self.pid, 1 << 7))
        self.assertEqual(self.change(7)[0]["collection"]["spent"], 0)
        self.assertEqual(self.change(13)[1], 200)
        self.assertEqual(self.change(25)[1], 200)
        self.assertEqual(self.change(30)[1], 403)
        self.assertEqual(self.change(19, "buy")[1], 200)
        self.assertEqual(self.change(31)[1], 403)
        self.assertEqual(self.change(31, "buy")[0]["collection"]["spent"], 200)
        for choice in (7, 19, 31):
            self.assertEqual(self.change(choice)[0]["collection"]["spent"], 200)

    def test_all_items(self):
        self.db.execute("UPDATE leaderboard SET points=10000")
        for choice in avatars.MILESTONES:
            self.assertEqual(self.change(choice)[1], 200)
        for choice in avatars.PRICES:
            self.assertEqual(self.change(choice)[1], 403)
            self.assertEqual(self.change(choice, "buy")[1], 200)
        self.assertEqual(avatars.state(self.db, self.pid)["spent"], sum(avatars.PRICES.values()))
        self.assertEqual(self.change(37)[1], 400)
        self.assertEqual(self.change(-1)[1], 400)
