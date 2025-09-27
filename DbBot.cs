using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

namespace AiSqlProject
{
    public class DbBot
    {
        private SqliteConnection sqliteConnection;
        private HttpClient httpClient;
        private string openAiApiKey;
        private Dictionary<string, string> strategies;
        private List<string> questions;

        public DbBot()
        {
            httpClient = new HttpClient();
            strategies = new Dictionary<string, string>();
            questions = new List<string>();
            InitializeStrategies();
            InitializeQuestions();
        }

        public static async Task Main(string[] args)
        {
            Console.WriteLine("Running DbBot.cs!");
            
            var dbBot = new DbBot();
            await dbBot.RunAsync();
            
            Console.WriteLine("Done!");
        }

        public async Task RunAsync()
        {
            try
            {
                // Setup database
                SetupDatabase();
                
                // Load configuration
                LoadConfiguration();
                
                // Test OpenAI connection
                await TestOpenAiConnection();
                
                // Run strategies
                await RunStrategies();
            }
            finally
            {
                CleanupResources();
            }
        }

        private void SetupDatabase()
        {
            string sqliteDbPath = GetPath("aidb.sqlite");
            string setupSqlPath = GetPath("setup.sql");
            string setupSqlDataPath = GetPath("setupData.sql");

            // Erase previous db
            if (File.Exists(sqliteDbPath))
            {
                File.Delete(sqliteDbPath);
            }

            // Create new database connection
            sqliteConnection = new SqliteConnection($"Data Source={sqliteDbPath}");
            sqliteConnection.Open();

            // Read SQL scripts
            string setupSqlScript = File.ReadAllText(setupSqlPath);
            string setupSqlDataScript = File.ReadAllText(setupSqlDataPath);

            // Execute scripts
            using (var command = new SqliteCommand(setupSqlScript, sqliteConnection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SqliteCommand(setupSqlDataScript, sqliteConnection))
            {
                command.ExecuteNonQuery();
            }
        }

        private void LoadConfiguration()
        {
            string configPath = GetPath("config.json");
            Console.WriteLine(configPath);
            
            string configJson = File.ReadAllText(configPath);
            var config = JsonSerializer.Deserialize<Dictionary<string, object>>(configJson);
            
            if (config != null && config.ContainsKey("openaiKey"))
            {
                openAiApiKey = config["openaiKey"].ToString();
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAiApiKey}");
            }
            else
            {
                throw new InvalidOperationException("OpenAI API key not found in config.json");
            }
        }

        private async Task TestOpenAiConnection()
        {
            try
            {
                // Simple test to verify the API key works
                var testRequest = new
                {
                    model = "gpt-4o",
                    messages = new[] { new { role = "user", content = "Hello" } },
                    max_tokens = 5
                };

                var json = JsonSerializer.Serialize(testRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                response.EnsureSuccessStatusCode();
                Console.WriteLine("OpenAI connection test passed!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"OpenAI connection test failed: {ex.Message}");
                Console.WriteLine("Continuing anyway - you may see errors during question processing...");
            }
        }

        private List<List<object>> RunSql(string query)
        {
            var results = new List<List<object>>();
            
            using (var command = new SqliteCommand(query, sqliteConnection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var row = new List<object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row.Add(reader.GetValue(i));
                    }
                    results.Add(row);
                }
            }
            
            return results;
        }

        private async Task<string> GetChatGptResponse(string content)
        {
            var request = new
            {
                model = "gpt-4o",
                messages = new[] { new { role = "user", content = content } },
                stream = false
            };

            var json = JsonSerializer.Serialize(request);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", httpContent);
            response.EnsureSuccessStatusCode();
            
            var responseJson = await response.Content.ReadAsStringAsync();
            var responseObj = JsonSerializer.Deserialize<JsonElement>(responseJson);
            
            var responseContent = responseObj.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            return responseContent ?? string.Empty;
        }

        private void InitializeStrategies()
        {
            string commonSqlOnlyRequest = " Give me a sqlite select statement that answers the question. Only respond with sqlite syntax. If there is an error do not explain it!";
            
            // We'll read the setup script when needed
            string setupSqlScript = File.Exists(GetPath("setup.sql")) ? File.ReadAllText(GetPath("setup.sql")) : "";
            
            strategies = new Dictionary<string, string>
            {
                ["zero_shot"] = setupSqlScript + commonSqlOnlyRequest,
                ["single_domain_double_shot"] = setupSqlScript +
                    " Which players scored more than 25 points in a game? " +
                    " \nSELECT p.player_name, ps.points, g.game_date\nFROM player p\nJOIN player_stats ps ON p.player_id = ps.player_id\nJOIN game g ON ps.game_id = g.game_id\nWHERE ps.points > 25\nORDER BY ps.points DESC;\n " +
                    commonSqlOnlyRequest
            };
        }

        private void InitializeQuestions()
        {
            questions = new List<string>
            {
                "Which team has the highest average points per game?",
                "Who are the top 5 players by total points scored?",
                "What is the home vs away win percentage for each team?",
                "Which players have the best points per minute ratio?",
                "Who has the most rebounds in a single game?",
                "What are the most recent game results?",
                "Which players have played the most minutes total?"
            };
        }

        private string SanitizeForJustSql(string value)
        {
            const string gptStartSqlMarker = "```sql";
            const string gptEndSqlMarker = "```";
            
            if (value.Contains(gptStartSqlMarker))
            {
                value = value.Split(gptStartSqlMarker)[1];
            }
            
            if (value.Contains(gptEndSqlMarker))
            {
                value = value.Split(gptEndSqlMarker)[0];
            }

            return value.Trim();
        }

        private async Task RunStrategies()
        {
            foreach (var strategy in strategies)
            {
                var responses = new
                {
                    strategy = strategy.Key,
                    prompt_prefix = strategy.Value,
                    questionResults = new List<object>()
                };

                var questionResults = new List<object>();
                Console.WriteLine("########################################################################");
                Console.WriteLine($"Running strategy: {strategy.Key}");

                foreach (var question in questions)
                {
                    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                    Console.WriteLine("Question:");
                    Console.WriteLine(question);
                    
                    string error = "None";
                    string sqlSyntaxResponse = "";
                    string queryRawResponse = "";
                    string friendlyResponse = "";

                    try
                    {
                        string getSqlFromQuestionEngineeredPrompt = strategy.Value + " " + question;
                        sqlSyntaxResponse = await GetChatGptResponse(getSqlFromQuestionEngineeredPrompt);
                        sqlSyntaxResponse = SanitizeForJustSql(sqlSyntaxResponse);
                        
                        Console.WriteLine("SQL Syntax Response:");
                        Console.WriteLine(sqlSyntaxResponse);
                        
                        var queryResults = RunSql(sqlSyntaxResponse);
                        queryRawResponse = JsonSerializer.Serialize(queryResults);
                        
                        Console.WriteLine("Query Raw Response:");
                        Console.WriteLine(queryRawResponse);
                        
                        string friendlyResultsPrompt = $"I asked a question \"{question}\" and the response was \"{queryRawResponse}\" Please, just give a concise response in a more friendly way? Please do not give any other suggests or chatter.";
                        friendlyResponse = await GetChatGptResponse(friendlyResultsPrompt);
                        
                        Console.WriteLine("Friendly Response:");
                        Console.WriteLine(friendlyResponse);
                    }
                    catch (Exception err)
                    {
                        error = err.Message;
                        Console.WriteLine(err.Message);
                    }

                    questionResults.Add(new
                    {
                        question = question,
                        sql = sqlSyntaxResponse,
                        queryRawResponse = queryRawResponse,
                        friendlyResponse = friendlyResponse,
                        error = error
                    });
                }

                var finalResponse = new
                {
                    strategy = strategy.Key,
                    prompt_prefix = strategy.Value,
                    questionResults = questionResults
                };

                string outputPath = GetPath($"response_{strategy.Key}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}.json");
                string outputJson = JsonSerializer.Serialize(finalResponse, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(outputPath, outputJson);
            }
        }

        private string GetPath(string fileName)
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            return Path.Combine(currentDirectory, fileName);
        }

        private void CleanupResources()
        {
            sqliteConnection?.Close();
            sqliteConnection?.Dispose();
            httpClient?.Dispose();
        }
    }
}