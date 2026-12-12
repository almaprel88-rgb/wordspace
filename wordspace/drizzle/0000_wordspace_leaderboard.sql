CREATE TABLE `leaderboard` (
  `player_id` text PRIMARY KEY NOT NULL,
  `token_hash` text NOT NULL,
  `name` text NOT NULL,
  `level` text NOT NULL,
  `points` integer NOT NULL,
  `updated_at` integer NOT NULL
);
--> statement-breakpoint
CREATE INDEX `leaderboard_points` ON `leaderboard` (`points` DESC, `updated_at` ASC);
