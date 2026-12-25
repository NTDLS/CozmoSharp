using Cozmos.Agent.Model;
using Dapper;
using NTDLS.SqliteDapperWrapper;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Cozmos.Agent.Storage
{
    /// <summary>Keeps the sessions, messages, personalities and settings in one SQLite file.</summary>
    public class CozmoDatabase
    {
        /// <summary>The name of the utility prompt that tells how to summarize a conversation.</summary>
        public const string CompactionPrompt = "Compaction";

        /// <summary>The name of the utility prompt that is added to the personality in agent mode.</summary>
        public const string AgentPrompt = "Agent mode";

        /// <summary>How many messages are read of a chat, plus any older ones that aren't summarized yet.</summary>
        public const int MaxMessages = 300;

        private readonly SqliteManagedFactory _database;

        /// <summary>Opens the database, and creates it if it isn't there yet.</summary>
        public CozmoDatabase(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            SqlMapper.AddTypeHandler(new ToolCallsHandler());
            _database = new SqliteManagedFactory($"Data Source={path};Foreign Keys=True;Pooling=False");
            Update();
        }

        // ---------------------------------------------------------------- Sessions

        /// <summary>All sessions, with the last used one first.</summary>
        public List<Session> GetSessions()
        {
            return _database.Query<Session>(
                "SELECT * FROM Session ORDER BY LastUsed DESC, Id DESC");
        }

        public Session AddSession(string title, int personalityId)
        {
            int id = _database.ExecuteScalar<int>(
                $"INSERT INTO Session (Title, PersonalityId, LastUsed) VALUES (@Title, @PersonalityId, {Now}) RETURNING Id",
                new { Title = title, PersonalityId = personalityId });
            return new Session { Id = id, Title = title, PersonalityId = personalityId };
        }

        public void SaveSession(Session session)
        {
            _database.Execute(
                """
                UPDATE Session SET Title = @Title, PersonalityId = @PersonalityId, TokenCount = @TokenCount,
                    Summary = @Summary, LastSummarizedId = @LastSummarizedId
                WHERE Id = @Id
                """,
                session);
        }

        /// <summary>Deletes a session and all of its messages.</summary>
        public void DeleteSession(int sessionId)
        {
            _database.Execute("DELETE FROM Session WHERE Id = @Id", new { Id = sessionId });
        }

        // ---------------------------------------------------------------- Messages

        /// <summary>The newest messages, oldest first. An agent can write thousands, with photos, so not all of them.</summary>
        public List<ChatMessage> GetMessages(Session session)
        {
            return _database.Query<ChatMessage>(
                $"""
                SELECT * FROM Message
                WHERE SessionId = @Id AND (Id > @LastSummarizedId
                    OR Id IN (SELECT Id FROM Message WHERE SessionId = @Id ORDER BY Id DESC LIMIT {MaxMessages}))
                ORDER BY Id
                """,
                session);
        }

        /// <summary>The messages right before this one, oldest first. Empty if it is the first one of the chat.</summary>
        public List<ChatMessage> GetOlderMessages(int sessionId, int messageId, int count)
        {
            return _database.Query<ChatMessage>(
                """
                SELECT * FROM
                    (SELECT * FROM Message WHERE SessionId = @SessionId AND Id < @MessageId ORDER BY Id DESC LIMIT @Count)
                ORDER BY Id
                """,
                new { SessionId = sessionId, MessageId = messageId, Count = count });
        }

        /// <summary>What the user wrote in the part that is summarized, with the newest first.</summary>
        public List<string> GetSummarizedUserTexts(Session session)
        {
            return _database.Query<string>(
                "SELECT Text FROM Message WHERE SessionId = @Id AND Id <= @LastSummarizedId AND Role = 'user' ORDER BY Id DESC",
                session);
        }

        public void AddMessage(ChatMessage message)
        {
            message.Id = _database.ExecuteScalar<int>(
                $"""
                INSERT INTO Message (SessionId, Role, Text, Thinking, IsComplete, ToolCalls, ToolCallId, ToolText, Photo, Written)
                VALUES (@SessionId, @Role, @Text, @Thinking, @IsComplete, @ToolCalls, @ToolCallId, @ToolText, @Photo, {Now})
                RETURNING Id
                """,
                message);
            _database.Execute($"UPDATE Session SET LastUsed = {Now} WHERE Id = @SessionId", message);
        }

        public void DeleteMessage(int messageId)
        {
            _database.Execute("DELETE FROM Message WHERE Id = @Id", new { Id = messageId });
        }

        // ---------------------------------------------------------------- Personalities

        public List<Personality> GetPersonalities()
        {
            return _database.Query<Personality>("SELECT Id, Name, Prompt FROM Personality ORDER BY Name, Id");
        }

        public Personality AddPersonality(string name, string prompt)
        {
            int id = _database.ExecuteScalar<int>(
                "INSERT INTO Personality (Name, Prompt) VALUES (@Name, @Prompt) RETURNING Id",
                new { Name = name, Prompt = prompt });
            return new Personality { Id = id, Name = name, Prompt = prompt };
        }

        public void SavePersonality(Personality personality)
        {
            _database.Execute("UPDATE Personality SET Name = @Name, Prompt = @Prompt WHERE Id = @Id", personality);
        }

        /// <summary>Deletes a personality. Sessions that used it get another one.</summary>
        public void DeletePersonality(int personalityId, int replacementId)
        {
            _database.Execute(
                "UPDATE Session SET PersonalityId = @ReplacementId WHERE PersonalityId = @Id",
                new { Id = personalityId, ReplacementId = replacementId });
            _database.Execute("DELETE FROM Personality WHERE Id = @Id", new { Id = personalityId });
        }

        // ---------------------------------------------------------------- Utility prompts

        public List<UtilityPrompt> GetUtilityPrompts()
        {
            return _database.Query<UtilityPrompt>("SELECT Name, Prompt FROM UtilityPrompt ORDER BY Name");
        }

        /// <summary>Reads one of them, such as <see cref="CompactionPrompt"/>.</summary>
        public string GetUtilityPrompt(string name)
        {
            return _database.QuerySingle<string>("SELECT Prompt FROM UtilityPrompt WHERE Name = @Name", new { Name = name });
        }

        public void SaveUtilityPrompt(UtilityPrompt prompt)
        {
            _database.Execute("UPDATE UtilityPrompt SET Prompt = @Prompt WHERE Name = @Name", prompt);
        }

        // ---------------------------------------------------------------- Settings

        public ModelSettings GetModelSettings()
        {
            ModelSettings defaults = new ModelSettings();
            return new ModelSettings
            {
                ServerUrl = GetSetting("ServerUrl"),
                ApiKey = Decrypt(GetSetting("ApiKey")),
                ModelName = GetSetting("ModelName"),
                EnableThinking = GetSetting("EnableThinking") == "yes",
                ReasoningEffort = GetSetting("ReasoningEffort"),
                Temperature = GetDecimal("Temperature"),
                ContextLength = GetNumber("ContextLength", defaults.ContextLength),
                MaxNewTokens = GetNumber("MaxNewTokens", defaults.MaxNewTokens),
                CompactionTarget = GetNumber("CompactionTarget", defaults.CompactionTarget),
                MaxPhotos = GetNumber("MaxPhotos", defaults.MaxPhotos)
            };
        }

        public void SaveModelSettings(ModelSettings settings)
        {
            SaveSetting("ServerUrl", settings.ServerUrl);
            SaveSetting("ApiKey", Encrypt(settings.ApiKey));
            SaveSetting("ModelName", settings.ModelName);
            SaveSetting("EnableThinking", settings.EnableThinking ? "yes" : "no");
            SaveSetting("ReasoningEffort", settings.ReasoningEffort);
            SaveSetting("Temperature", settings.Temperature?.ToString(CultureInfo.InvariantCulture) ?? "");
            SaveSetting("ContextLength", settings.ContextLength.ToString(CultureInfo.InvariantCulture));
            SaveSetting("MaxNewTokens", settings.MaxNewTokens.ToString(CultureInfo.InvariantCulture));
            SaveSetting("CompactionTarget", settings.CompactionTarget.ToString(CultureInfo.InvariantCulture));
            SaveSetting("MaxPhotos", settings.MaxPhotos.ToString(CultureInfo.InvariantCulture));
        }

        public AppSettings GetAppSettings()
        {
            AppSettings defaults = new AppSettings();
            string modelsFolder = GetSetting("LocalModelsFolder");
            return new AppSettings
            {
                Volume = GetNumber("Volume", defaults.Volume),
                LocalModelsFolder = modelsFolder == "" ? defaults.LocalModelsFolder : modelsFolder
            };
        }

        public void SaveAppSettings(AppSettings settings)
        {
            SaveSetting("Volume", settings.Volume.ToString(CultureInfo.InvariantCulture));
            SaveSetting("LocalModelsFolder", settings.LocalModelsFolder);
        }

        private string GetSetting(string name)
        {
            return _database.ExecuteScalar<string>("SELECT Value FROM Setting WHERE Name = @Name", new { Name = name }) ?? "";
        }

        private int GetNumber(string name, int defaultValue)
        {
            bool isNumber = int.TryParse(GetSetting(name), CultureInfo.InvariantCulture, out int number);
            return isNumber ? number : defaultValue;
        }

        /// <summary>Null if it is empty, or was never saved.</summary>
        private decimal? GetDecimal(string name)
        {
            bool isNumber = decimal.TryParse(GetSetting(name), CultureInfo.InvariantCulture, out decimal number);
            return isNumber ? number : null;
        }

        private void SaveSetting(string name, string value)
        {
            _database.Execute(
                "INSERT OR REPLACE INTO Setting (Name, Value) VALUES (@Name, @Value)", new { Name = name, Value = value });
        }

        /// <summary>Only the same Windows user on the same PC can decrypt it.</summary>
        private static string Encrypt(string text)
        {
            if (text == "")
            {
                return "";
            }
            byte[] bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(text), null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(bytes);
        }

        private static string Decrypt(string text)
        {
            if (text == "")
            {
                return "";
            }
            try
            {
                byte[] bytes = ProtectedData.Unprotect(Convert.FromBase64String(text), null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(bytes);
            }
            catch (CryptographicException)
            {
                return "";  // the file came from another PC or user, so the key must be typed in again
            }
        }

        // ---------------------------------------------------------------- Creating the tables

        /// <summary>The current time, as text that sorts correctly.</summary>
        private const string Now = "strftime('%Y-%m-%d %H:%M:%f', 'now')";

        /// <summary>
        /// Brings the file up to date. SQLite's own "user_version" says which steps were already done,
        /// so a later version can add a step here without losing anyone's sessions.
        /// </summary>
        private void Update()
        {
            int version = _database.ExecuteScalar<int>("PRAGMA user_version");
            if (version < 1)
            {
                // Everything or nothing, so that a crash here can't leave half a database behind.
                _database.Execute($"BEGIN; {FirstTables} PRAGMA user_version = 1; COMMIT;", new { Prompt = FirstPrompts.OldPersonality });
            }
            if (version < 2)
            {
                _database.Execute($"BEGIN; {SecondVersion} PRAGMA user_version = 2; COMMIT;", new
                {
                    BodyRules = "\n\n" + FirstPrompts.OldBodyRules,
                    CompactionPrompt,
                    FirstCompactionPrompt = FirstPrompts.Compaction
                });
            }
            if (version < 3)
            {
                _database.Execute(
                    """
                    BEGIN;
                    INSERT INTO UtilityPrompt (Name, Prompt) VALUES (@AgentPrompt, @FirstAgentPrompt);
                    PRAGMA user_version = 3;
                    COMMIT;
                    """,
                    new { AgentPrompt, FirstAgentPrompt = FirstPrompts.OldAgentPrompt });
            }
            if (version < 4)
            {
                ReplaceOldPrompts();
                _database.Execute("PRAGMA user_version = 4");
            }
            if (version < 5)
            {
                AddPersonality("Grumpy Pirate", FirstPrompts.GrumpyPirate);
                AddPersonality("Marvin", FirstPrompts.Marvin);
                AddPersonality("Curious Android", FirstPrompts.CuriousAndroid);
                _database.Execute("PRAGMA user_version = 5");
            }
        }

        /// <summary>Brings the livelier prompts, but never overwrites what the user wrote.</summary>
        private void ReplaceOldPrompts()
        {
            string oldPrompt = $"{FirstPrompts.OldPersonality}\n\n{FirstPrompts.OldBodyRules}";
            Personality? unchanged = GetPersonalities().Find(personality => IsSameText(personality.Prompt, oldPrompt));
            if (unchanged == null)
            {
                AddPersonality("Lively Cozmo", FirstPrompts.Cozmo);
            }
            else
            {
                unchanged.Prompt = FirstPrompts.Cozmo;
                SavePersonality(unchanged);
            }
            AddPersonality("Generic", FirstPrompts.Generic);

            if (IsSameText(GetUtilityPrompt(AgentPrompt), FirstPrompts.OldAgentPrompt))
            {
                SaveUtilityPrompt(new UtilityPrompt { Name = AgentPrompt, Prompt = FirstPrompts.AgentMode });
            }
        }

        /// <summary>A text box changes the line endings, which doesn't count.</summary>
        private static bool IsSameText(string first, string second)
        {
            return first.ReplaceLineEndings().Trim() == second.ReplaceLineEndings().Trim();
        }

        private const string FirstTables =
            """
            CREATE TABLE Personality (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Prompt TEXT NOT NULL
            );

            CREATE TABLE Session (
                Id INTEGER PRIMARY KEY,
                Title TEXT NOT NULL,
                PersonalityId INTEGER NOT NULL REFERENCES Personality (Id),
                TokenCount INTEGER NOT NULL DEFAULT 0,
                LastUsed TEXT NOT NULL
            );

            CREATE TABLE Message (
                Id INTEGER PRIMARY KEY,
                SessionId INTEGER NOT NULL REFERENCES Session (Id) ON DELETE CASCADE,
                Role TEXT NOT NULL,
                Text TEXT NOT NULL,
                Thinking TEXT NOT NULL,
                IsComplete INTEGER NOT NULL,
                Written TEXT NOT NULL
            );

            CREATE INDEX MessageSession ON Message (SessionId);

            CREATE TABLE Setting (
                Name TEXT PRIMARY KEY,
                Value TEXT NOT NULL
            );

            INSERT INTO Personality (Name, Prompt) VALUES ('Cozmo', @Prompt);
            """;

        /// <summary>Adds tools and compaction. The personalities have to tell him how to use his body.</summary>
        private const string SecondVersion =
            """
            ALTER TABLE Message ADD COLUMN ToolCalls TEXT NOT NULL DEFAULT '[]';
            ALTER TABLE Message ADD COLUMN ToolCallId TEXT NOT NULL DEFAULT '';
            ALTER TABLE Message ADD COLUMN ToolText TEXT NOT NULL DEFAULT '';
            ALTER TABLE Message ADD COLUMN Photo BLOB;

            UPDATE Personality SET Prompt = Prompt || @BodyRules;

            ALTER TABLE Session ADD COLUMN Summary TEXT NOT NULL DEFAULT '';
            ALTER TABLE Session ADD COLUMN LastSummarizedId INTEGER NOT NULL DEFAULT 0;

            CREATE TABLE UtilityPrompt (
                Name TEXT PRIMARY KEY,
                Prompt TEXT NOT NULL
            );

            INSERT INTO UtilityPrompt (Name, Prompt) VALUES (@CompactionPrompt, @FirstCompactionPrompt);

            UPDATE Setting SET Name = 'EnableThinking' WHERE Name = 'AllowThinking';
            """;

        /// <summary>Saves a list of tool calls as JSON, because they are only ever used together.</summary>
        private class ToolCallsHandler : SqlMapper.TypeHandler<List<ToolCall>>
        {
            public override List<ToolCall> Parse(object value)
            {
                return JsonSerializer.Deserialize<List<ToolCall>>((string)value) ?? new List<ToolCall>();
            }

            public override void SetValue(IDbDataParameter parameter, List<ToolCall>? value)
            {
                parameter.Value = JsonSerializer.Serialize(value);
            }
        }
    }
}
