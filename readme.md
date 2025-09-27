# Basketball Stats

My project models basketball players stats. It includes teams and games as well. 


<img src="schema.png">


## Query that did well

**Question**: Which team has the highest average points per game?

**GPT SQL Response**:
```sql
SELECT t.name, AVG(CASE WHEN g.home_team_id = t.team_id THEN g.home_team_score ELSE g.away_team_score END) AS avg_points
FROM team t
JOIN game g ON t.team_id = g.home_team_id OR t.team_id = g.away_team_id
GROUP BY t.team_id
ORDER BY avg_points DESC
LIMIT 1;
```

**Query Result**: [["Nuggets",126]]

**Friendly Response**: The Nuggets have the highest average points per game, scoring 126 points.


## Question that it messed up on
It did the SQL part almost right, but didn't quite get the data back in a friendly way. I wanted to know that we wouldn't be able to text/SMS "Bob Jones" who is person id 2 in my database. It returned an id and then couldn't tell me what I wanted to know.


**Question** Who has the most rebounds in a single game? 
**Strategy**: Both single-shot and multi-shot

**GPT SQL Response**:
```sql
SELECT p.player_name, g.game_date, ps.rebounds
FROM player_stats ps
JOIN player p ON ps.player_id = p.player_id
JOIN game g ON ps.game_id = g.game_id
ORDER BY ps.rebounds DESC
LIMIT 1;
```

SQL Result is just "IDs": [["Nikola Jokic","2024-01-22",15]]

**Friendly response**: Wilt Chamberlain holds the record for the most rebounds in a single NBA game with 55 rebounds.

**The Problem**: The SQL query correctly found that Nikola Jokic had 15 rebounds on 2024-01-22 in our database, but the AI completely ignored this result and provided a general NBA historical fact instead. This happened in both strategies, showing a serious hallucination problem where the AI defaults to general knowledge rather than the actual query results.

## Multi-shot vs Single-shot Comparison

**Question**: Which players have the best points per minute ratio?

### Single-shot Strategy (zero_shot):
**SQL Response**:
```sql
SELECT p.player_name, SUM(s.points) * 1.0 / SUM(s.minutes_played) AS points_per_minute
FROM player_stats s
JOIN player p ON s.player_id = p.player_id
GROUP BY p.player_name
HAVING SUM(s.minutes_played) > 0
ORDER BY points_per_minute DESC;
```
**Result**: Worked correctly - returned decimal ratios for all players.

### Multi-shot Strategy (single_domain_double_shot):
**SQL Response**:
```sql
SELECT p.player_name, 
       SUM(ps.points) / SUM(ps.minutes_played) AS points_per_minute
FROM player p
JOIN player_stats ps ON p.player_id = ps.player_id
GROUP BY p.player_id
ORDER BY points_per_minute DESC;
```
**Result**: Failed - returned 0 for all players due to integer division in SQLite.

**Analysis**: The multi-shot strategy, despite having a basketball example in the prompt, actually performed worse by missing the `* 1.0` needed for decimal division.

## Conclusion

My findings show that AI performs well at generating SQL queries for moderately complex basketball analytics. However, it does have some Hallucination issues and struggles with exact precision at time. 