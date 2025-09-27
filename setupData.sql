-- =========================
-- TEAM DATA
-- =========================
INSERT INTO team (team_id, name, city, coach_name) VALUES
(1, 'Lakers', 'Los Angeles', 'Frank Vogel'),
(2, 'Warriors', 'San Francisco', 'Steve Kerr'),
(3, 'Celtics', 'Boston', 'Joe Mazzulla'),
(4, 'Heat', 'Miami', 'Erik Spoelstra'),
(5, 'Nuggets', 'Denver', 'Michael Malone'),
(6, 'Bucks', 'Milwaukee', 'Adrian Griffin');

-- =========================
-- PLAYER DATA
-- =========================
INSERT INTO player (player_id, player_name, team_id, position) VALUES
(1, 'LeBron James', 1, 'Forward'),
(2, 'Anthony Davis', 1, 'Center'),
(3, 'Russell Westbrook', 1, 'Guard'),
(4, 'Stephen Curry', 2, 'Guard'),
(5, 'Klay Thompson', 2, 'Guard'),
(6, 'Draymond Green', 2, 'Forward'),
(7, 'Jayson Tatum', 3, 'Forward'),
(8, 'Jaylen Brown', 3, 'Guard'),
(9, 'Marcus Smart', 3, 'Guard'),
(10, 'Jimmy Butler', 4, 'Forward'),
(11, 'Bam Adebayo', 4, 'Center'),
(12, 'Tyler Herro', 4, 'Guard'),
(13, 'Nikola Jokic', 5, 'Center'),
(14, 'Jamal Murray', 5, 'Guard'),
(15, 'Aaron Gordon', 5, 'Forward'),
(16, 'Giannis Antetokounmpo', 6, 'Forward'),
(17, 'Khris Middleton', 6, 'Forward'),
(18, 'Jrue Holiday', 6, 'Guard');

-- =========================
-- GAME DATA
-- =========================
INSERT INTO game (game_id, game_date, home_team_id, away_team_id, home_team_score, away_team_score) VALUES
(1, '2024-01-15', 1, 2, 112, 108),
(2, '2024-01-18', 3, 4, 98, 105),
(3, '2024-01-22', 5, 6, 127, 115),
(4, '2024-01-25', 2, 3, 118, 124),
(5, '2024-01-28', 4, 1, 101, 109),
(6, '2024-02-01', 6, 5, 132, 125),
(7, '2024-02-05', 1, 3, 116, 110),
(8, '2024-02-08', 2, 4, 103, 97);

-- =========================
-- PLAYER STATS DATA
-- =========================
INSERT INTO player_stats (stat_id, player_id, game_id, points, rebounds, assists, minutes_played) VALUES
-- Game 1: Lakers vs Warriors
(1, 1, 1, 28, 8, 6, 38),
(2, 2, 1, 22, 12, 3, 35),
(3, 3, 1, 18, 4, 8, 32),
(4, 4, 1, 31, 5, 7, 40),
(5, 5, 1, 24, 6, 2, 36),
(6, 6, 1, 12, 10, 8, 34),

-- Game 2: Celtics vs Heat
(7, 7, 2, 26, 7, 4, 37),
(8, 8, 2, 19, 5, 3, 33),
(9, 9, 2, 8, 3, 7, 28),
(10, 10, 2, 29, 6, 5, 39),
(11, 11, 2, 15, 14, 2, 36),
(12, 12, 2, 21, 4, 6, 31),

-- Game 3: Nuggets vs Bucks
(13, 13, 3, 35, 15, 12, 42),
(14, 14, 3, 22, 4, 8, 38),
(15, 15, 3, 18, 8, 3, 32),
(16, 16, 3, 28, 11, 7, 40),
(17, 17, 3, 16, 6, 4, 34),
(18, 18, 3, 14, 3, 9, 36),

-- Game 4: Warriors vs Celtics
(19, 4, 4, 33, 6, 9, 41),
(20, 5, 4, 19, 7, 3, 35),
(21, 6, 4, 8, 12, 11, 37),
(22, 7, 4, 31, 9, 5, 40),
(23, 8, 4, 25, 6, 4, 38),
(24, 9, 4, 12, 2, 8, 30);
