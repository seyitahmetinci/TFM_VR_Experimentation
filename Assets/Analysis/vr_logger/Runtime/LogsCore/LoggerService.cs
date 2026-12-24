using UnityEngine;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using Newtonsoft.Json;

namespace VRLogger
{
    // Custom Converters para evitar StackOverflow con Vector3 y Quaternion al serializar
    public class Vector3Converter : JsonConverter<Vector3>
    {
        public override void WriteJson(JsonWriter writer, Vector3 value, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("x"); writer.WriteValue(value.x);
            writer.WritePropertyName("y"); writer.WriteValue(value.y);
            writer.WritePropertyName("z"); writer.WriteValue(value.z);
            writer.WriteEndObject();
        }
        public override Vector3 ReadJson(JsonReader reader, Type objectType, Vector3 existingValue, bool hasExistingValue, JsonSerializer serializer) => throw new NotImplementedException();
    }

    public class QuaternionConverter : JsonConverter<Quaternion>
    {
        public override void WriteJson(JsonWriter writer, Quaternion value, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("x"); writer.WriteValue(value.x);
            writer.WritePropertyName("y"); writer.WriteValue(value.y);
            writer.WritePropertyName("z"); writer.WriteValue(value.z);
            writer.WritePropertyName("w"); writer.WriteValue(value.w);
            writer.WriteEndObject();
        }
        public override Quaternion ReadJson(JsonReader reader, Type objectType, Quaternion existingValue, bool hasExistingValue, JsonSerializer serializer) => throw new NotImplementedException();
    }

    /// <summary>
    /// Sends the experiment events to MongoDB. The database may be missing (offline tests, no server): then the game
    /// must stay quiet and fast, so the service remembers that the server does not answer and skips the events,
    /// and looks again from time to time.
    /// </summary>
    public static class LoggerService
    {
        // Unknown: the first check has not finished, events are sent as usual.
        // Offline: the server did not answer, events are skipped (and counted) until a later check succeeds.
        enum ConnectionState { Unknown, Connected, Offline }

        const int PingSeconds = 5;
        const int RetrySeconds = 10;           // while offline, how often an event may check the server again
        const int InsertWarningSeconds = 30;   // failed inserts are reported at most this often
        const int MessageLength = 100;         // the part of a driver message that is shown

        static IMongoDatabase database;
        static IMongoCollection<BsonDocument> collection;
        static string connectionString;
        static string dbName;
        static string collectionName;
        static string userId = "UNKNOWN";
        static bool initialized;

        static ConnectionState state = ConnectionState.Unknown;
        static bool checking;
        static DateTime lastCheck;
        static int skippedEvents;

        static DateTime lastInsertWarning;
        static int hiddenInsertWarnings;

        /// <summary>Prints every event and its JSON to the console. Off by default: it is one or two lines per event.</summary>
        public static bool VerboseLogging { get; set; }

        // 🔹 Propiedad para comprobar si está inicializado
        public static bool IsInitialized => initialized;

        // True only after the server answered a ping. IsInitialized only means "the client object was created":
        // the MongoDB driver connects lazily.
        public static bool IsConnected => state == ConnectionState.Connected;

        // ==============================================================
        // 🔸 INIT
        // ==============================================================
        public static void Init(string connection, string db, string collectionToUse, string user)
        {
            userId = user;

            // Tracking starts again in every scene and round: for the same database only the user changes.
            // A new client each time would open new connections, and a new check, for nothing.
            if (initialized && connection == connectionString && db == dbName && collectionToUse == collectionName)
                return;

            try
            {
                var client = new MongoClient(connection);
                database = client.GetDatabase(db);
                collection = database.GetCollection<BsonDocument>(collectionToUse);

                connectionString = connection;
                dbName = db;
                collectionName = collectionToUse;
                initialized = true;
                state = ConnectionState.Unknown;
                skippedEvents = 0;

                // The connection string is not printed: it can hold a password
                Debug.Log($"[LoggerService] Checking the MongoDB server (database {db}, collection {collectionToUse}).");
                CheckConnection();
            }
            catch (Exception ex)
            {
                initialized = false;
                state = ConnectionState.Unknown;
                Debug.LogError($"[LoggerService] ❌ Error de conexión a MongoDB: {ex.Message}");
            }
        }

        // The MongoDB client does not connect until the first operation, so creating it proves nothing.
        // Ping the server (it does not block the game) and remember the answer.
        static async void CheckConnection()
        {
            if (checking) return;
            checking = true;
            lastCheck = DateTime.UtcNow;

            ConnectionState before = state;
            IMongoDatabase target = database;

            try
            {
                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(PingSeconds)))
                {
                    await target.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: cts.Token);
                }

                state = ConnectionState.Connected;

                if (before == ConnectionState.Offline)
                    Debug.Log($"[LoggerService] MongoDB answers again. {skippedEvents} events were not saved while it was offline.");
                else
                    Debug.Log("[LoggerService] ✅ Conexión a MongoDB verificada.");

                skippedEvents = 0;
            }
            catch (Exception ex)
            {
                state = ConnectionState.Offline;

                // Said once: the following events are skipped without a word
                if (before != ConnectionState.Offline)
                    Debug.LogWarning($"[LoggerService] MongoDB does not answer ({ex.GetType().Name}), so events are NOT saved to the database. " +
                                     $"The server is checked again every {RetrySeconds} s.");
            }
            finally
            {
                checking = false;
            }
        }

        // ==============================================================
        // 🔸 LOG EVENT
        // ==============================================================
        public static async Task LogEvent(
            string eventType,
            string eventName,
            object eventValue = null,
            object eventContext = null,
            bool save = true)
        {
            // GLOBAL PAUSE BLOCK: Prevent any logging if experiment is paused
            if (ParticipantFlowController.Instance != null && ParticipantFlowController.Instance.IsPaused)
                return;

            // Called before Init: most likely just startup noise
            if (!initialized)
                return;

            // The server does not answer: do not build the event, just count it and, now and then, look again
            if (state == ConnectionState.Offline)
            {
                skippedEvents++;
                if ((DateTime.UtcNow - lastCheck).TotalSeconds >= RetrySeconds)
                    CheckConnection();
                return;
            }

            // -------------------------
            // Construir documento BSON
            // -------------------------
            var logDoc = new BsonDocument
            {
                { "timestamp", DateTime.UtcNow },
                { "user_id", userId },
                { "event_type", eventType ?? "undefined" },
                { "event_name", eventName ?? "undefined" },
                { "save", save }
            };

            if (eventValue != null)
            {
                try
                {
                    var settings = new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                        Converters = new List<JsonConverter> { new Vector3Converter(), new QuaternionConverter() }
                    };
                    var valJson = JsonConvert.SerializeObject(eventValue, settings);
                    var valBson = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<BsonValue>(valJson);
                    logDoc.Add("event_value", valBson);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[LoggerService] ⚠️ No se pudo serializar event_value: {ex.Message}");
                    logDoc.Add("event_value", eventValue.ToString());
                }
            }
            else
            {
                logDoc.Add("event_value", BsonNull.Value);
            }

            // Añadir sesión y grupo automáticamente si hay UserSessionManager activo
            if (UserSessionManager.Instance != null)
            {
                logDoc.Add("session_id", UserSessionManager.Instance.GetSessionId());
                logDoc.Add("group_id", UserSessionManager.Instance.GetGroupId());
            }

            // Añadir contexto (si hay)
            if (eventContext != null)
            {
                try
                {
                    var settings = new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                        Converters = new List<JsonConverter> { new Vector3Converter(), new QuaternionConverter() }
                    };
                    var contextJson = JsonConvert.SerializeObject(eventContext, settings);
                    var contextBson = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<BsonDocument>(contextJson);
                    logDoc.Add("event_context", contextBson);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[LoggerService] ⚠️ No se pudo serializar event_context: {ex.Message}");
                }
            }

            if (VerboseLogging)
                Debug.Log($"[LoggerService] {eventType}/{eventName} → {logDoc.ToJson()}");

            // -------------------------
            // Inserción en MongoDB
            // -------------------------
            if (!save)
                return;

            try
            {
                await collection.InsertOneAsync(logDoc);
            }
            catch (Exception ex)
            {
                // A server that does not answer or a lost connection: stop sending until a check succeeds
                if (ex is TimeoutException || ex is MongoConnectionException)
                {
                    state = ConnectionState.Offline;
                    lastCheck = DateTime.UtcNow;
                }

                ReportFailedInsert(ex);
            }
        }

        // One short line, at most every InsertWarningSeconds: a server that is down fails every queued event
        static void ReportFailedInsert(Exception ex)
        {
            DateTime now = DateTime.UtcNow;
            if ((now - lastInsertWarning).TotalSeconds < InsertWarningSeconds)
            {
                hiddenInsertWarnings++;
                return;
            }

            lastInsertWarning = now;
            string hidden = hiddenInsertWarnings > 0 ? $" ({hiddenInsertWarnings} more like it since the last message)" : "";
            hiddenInsertWarnings = 0;

            Debug.LogWarning($"[LoggerService] An event could not be saved: {ex.GetType().Name}, {FirstPart(ex.Message)}{hidden}");
        }

        // The driver's messages are long and multi-line: the first line is enough
        static string FirstPart(string message)
        {
            if (string.IsNullOrEmpty(message)) return "no message";

            int lineEnd = message.IndexOfAny(new[] { '\r', '\n' });
            string line = lineEnd >= 0 ? message.Substring(0, lineEnd) : message;
            return line.Length > MessageLength ? line.Substring(0, MessageLength) + "…" : line;
        }
    }
}
