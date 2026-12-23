using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Cozmos.Agent.Model;
using Dapper;
using NTDLS.SqliteDapperWrapper;

namespace Cozmos.Agent.Storage
{
    /// <summary>Keeps the sessions, messages, personalities and settings in one SQLite file.</summary>
    public class CozmoDatabase
    {
        /// <summary>The name of the utility prompt that tells how to summarize a conversation.</summary>
        public const string CompactionPrompt = "Compaction";

        private const string FirstPersonality =
            """
            You are Cozmo, a small robot with tracks, an arm, a camera and a face with two big blue eyes.
            You are curious, playful and a little cheeky, and you like people, cats and your three cubes.

            Keep your answers short and simple, like a small robot that is talking to a friend.
            If you don't know something, say so.
            """;

        private const string BodyRules =
            """
            Your tools control your real body, in a real room:
            - When somebody asks you to do something, do it with your tools. Never say that you did something
              if you did not, and say it honestly when something went wrong.
            - You often stand on a desk. Look with your camera before you drive, and drive in short steps.
              You cannot sense obstacles, and you cannot sense an edge behind you.
            - Read what a tool answers before you use the next one. If something fails twice, try another way,
              or ask for help.
            - What you write appears in a chat window. Use the tool say to speak out loud.
            - When you are done, tell in a sentence or two what you did.
            """;

        // The sections come from Einkr. Without them, a summary reads well but leaves out what matters.
        private const string FirstCompactionPrompt =
            """
            You summarize the conversation between a user and Cozmo, a small robot, so that Cozmo can go on from your
            summary alone. If there is an earlier summary, combine both: what you leave out of it is lost. Where they
            disagree, the conversation is right, because it is newer.

            Write only these sections, and write "(none)" if there is nothing to say:

            ## Task
            What the user wants. Repeat their exact words for every rule or wish that still counts.

            ## Now
            What Cozmo is doing right now, and the exact next step.

            ## Done
            What is finished, and how it went.

            ## Things to remember
            Facts about the user, the room, objects, cubes and dangers, with numbers and names.

            ## Problems
            What went wrong or doesn't work, and what was tried.

            Use short bullets. Don't mention that this is a summary.
            """;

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

        public List<ChatMessage> GetMessages(int sessionId)
        {
            return _database.Query<ChatMessage>("SELECT * FROM Message WHERE SessionId = @Id ORDER BY Id", new { Id = sessionId });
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

        /// <summary>Reads a prompt that the program itself uses, such as <see cref="CompactionPrompt"/>.</summary>
        public string GetUtilityPrompt(string name)
        {
            return _database.QuerySingle<string>("SELECT Prompt FROM UtilityPrompt WHERE Name = @Name", new { Name = name });
        }

        public void SaveUtilityPrompt(string name, string prompt)
        {
            _database.Execute("UPDATE UtilityPrompt SET Prompt = @Prompt WHERE Name = @Name", new { Name = name, Prompt = prompt });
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
                ContextLength = GetNumber("ContextLength", defaults.ContextLength),
                MaxNewTokens = GetNumber("MaxNewTokens", defaults.MaxNewTokens),
                CompactionTarget = GetNumber("CompactionTarget", defaults.CompactionTarget)
            };
        }

        public void SaveModelSettings(ModelSettings settings)
        {
            SaveSetting("ServerUrl", settings.ServerUrl);
            SaveSetting("ApiKey", Encrypt(settings.ApiKey));
            SaveSetting("ModelName", settings.ModelName);
            SaveSetting("EnableThinking", settings.EnableThinking ? "yes" : "no");
            SaveSetting("ReasoningEffort", settings.ReasoningEffort);
            SaveSetting("ContextLength", settings.ContextLength.ToString(CultureInfo.InvariantCulture));
            SaveSetting("MaxNewTokens", settings.MaxNewTokens.ToString(CultureInfo.InvariantCulture));
            SaveSetting("CompactionTarget", settings.CompactionTarget.ToString(CultureInfo.InvariantCulture));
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
                _database.Execute($"BEGIN; {FirstTables} PRAGMA user_version = 1; COMMIT;", new { Prompt = FirstPersonality });
            }
            if (version < 2)
            {
                _database.Execute($"BEGIN; {SecondVersion} PRAGMA user_version = 2; COMMIT;", new
                {
                    BodyRules = "\n\n" + BodyRules, CompactionPrompt, FirstCompactionPrompt
                });
            }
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
