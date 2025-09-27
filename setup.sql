-- =========================
-- TEAM TABLE
-- =========================
CREATE TABLE team (
    team_id INTEGER PRIMARY KEY AUTOINCREMENT, -- unique team identifier
    name VARCHAR(255) NOT NULL,                 -- team name
    city VARCHAR(255) NOT NULL,                 -- city of the team
    coach_name VARCHAR(255) NOT NULL            -- name of the coach
    -- Questions enabled: Team performance analysis, coach impact, home/away trends
);

-- =========================
-- PLAYER TABLE
-- =========================
CREATE TABLE player (
    player_id INTEGER PRIMARY KEY AUTOINCREMENT, -- unique player identifier
    player_name VARCHAR(255) NOT NULL,            -- player's name
    team_id INTEGER NOT NULL,                     -- foreign key to team
    position VARCHAR(50) NOT NULL,                -- position (e.g., Guard, Forward)
    FOREIGN KEY (team_id) REFERENCES team(team_id)
    -- Questions enabled: Player stats analysis, position comparisons, player-team impact
);

-- =========================
-- GAME TABLE
-- =========================
CREATE TABLE game (
    game_id INTEGER PRIMARY KEY AUTOINCREMENT,  -- unique game identifier
    game_date DATE NOT NULL,                    -- date of the game
    home_team_id INTEGER NOT NULL,             -- home team foreign key
    away_team_id INTEGER NOT NULL,             -- away team foreign key
    home_team_score SMALLINT NOT NULL,         -- home team points
    away_team_score SMALLINT NOT NULL,         -- away team points
    FOREIGN KEY (home_team_id) REFERENCES team(team_id),
    FOREIGN KEY (away_team_id) REFERENCES team(team_id)
    -- Questions enabled: Game results, home vs away performance, head-to-head stats
);

-- =========================
-- PLAYER STATS TABLE
-- =========================
CREATE TABLE player_stats (
    stat_id INTEGER PRIMARY KEY AUTOINCREMENT, -- unique stat record
    player_id INTEGER NOT NULL,                -- foreign key to player
    game_id INTEGER NOT NULL,                  -- foreign key to game
    points SMALLINT NOT NULL,                  -- points scored by player
    rebounds SMALLINT NOT NULL,                -- rebounds by player
    assists SMALLINT NOT NULL,                 -- assists by player
    minutes_played SMALLINT NOT NULL,          -- minutes played
    FOREIGN KEY (player_id) REFERENCES player(player_id),
    FOREIGN KEY (game_id) REFERENCES game(game_id)
    -- Questions enabled: Individual performance tracking, player efficiency, contribution to team
);
