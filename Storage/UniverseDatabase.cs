using System.Globalization;
using Microsoft.Data.Sqlite;

namespace BlackHoleUniverse.Storage;

public class UniverseDatabase
{
    private readonly string connectionString;

    public UniverseDatabase(string path)
    {
        connectionString =
            $"Data Source={path};Pooling=True";

        using var connection = Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Checkpoints (
                Id INTEGER PRIMARY KEY,
                Tick INTEGER NOT NULL,
                UniverseAge REAL NOT NULL,
                RandomState TEXT NOT NULL,
                SavedAtUtc TEXT NOT NULL,
                Status TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Events (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UniverseAge REAL NOT NULL,
                Message TEXT NOT NULL,
                CreatedAtUtc TEXT NOT NULL
            );
            """;

        command.ExecuteNonQuery();

        EnsureWorldJsonColumn(connection);
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static void EnsureWorldJsonColumn(
        SqliteConnection connection)
    {
        bool exists = false;

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                "PRAGMA table_info(Checkpoints);";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                if (reader.GetString(1) == "WorldJson")
                {
                    exists = true;
                    break;
                }
            }
        }

        if (exists)
            return;

        using var alter = connection.CreateCommand();

        alter.CommandText = """
            ALTER TABLE Checkpoints
            ADD COLUMN WorldJson TEXT NOT NULL DEFAULT '';
            """;

        alter.ExecuteNonQuery();
    }

    public void SaveCheckpoint(CheckpointState state)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        using var command = connection.CreateCommand();
        command.Transaction = transaction;

        command.CommandText = """
            INSERT INTO Checkpoints
            (Id, Tick, UniverseAge, RandomState,
             SavedAtUtc, Status, WorldJson)
            VALUES (1, $tick, $age, $random,
                    $saved, $status, $world)
            ON CONFLICT(Id) DO UPDATE SET
                Tick = excluded.Tick,
                UniverseAge = excluded.UniverseAge,
                RandomState = excluded.RandomState,
                SavedAtUtc = excluded.SavedAtUtc,
                Status = excluded.Status,
                WorldJson = excluded.WorldJson;
            """;

        command.Parameters.AddWithValue(
            "$tick", state.Tick);
        command.Parameters.AddWithValue(
            "$age", state.UniverseAge);
        command.Parameters.AddWithValue(
            "$random", state.RandomState.ToString(
                CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue(
            "$saved", state.SavedAtUtc.ToString(
                "O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue(
            "$status", state.Status);
        command.Parameters.AddWithValue(
            "$world", state.WorldJson);

        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public CheckpointState? LoadCheckpoint()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Tick, UniverseAge, RandomState,
                   SavedAtUtc, Status, WorldJson
            FROM Checkpoints WHERE Id = 1;
            """;

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        return new CheckpointState
        {
            Tick = reader.GetInt64(0),
            UniverseAge = reader.GetDouble(1),
            RandomState = ulong.Parse(
                reader.GetString(2),
                CultureInfo.InvariantCulture),
            SavedAtUtc = DateTime.Parse(
                reader.GetString(3),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind),
            Status = reader.GetString(4),
            WorldJson = reader.GetString(5)
        };
    }

    /// <summary>
    /// Son olaylari eskiden yeniye dogru dondurur.
    /// </summary>
    public List<UniverseEvent> LoadRecentEvents(int limit)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT UniverseAge, Message, CreatedAtUtc
            FROM Events
            ORDER BY Id DESC
            LIMIT $limit;
            """;

        command.Parameters.AddWithValue("$limit", limit);

        var events = new List<UniverseEvent>();

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                events.Add(new UniverseEvent(
                    reader.GetDouble(0),
                    reader.GetString(1),
                    DateTime.Parse(
                        reader.GetString(2),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind)));
            }
        }

        events.Reverse();

        return events;
    }

    public void SaveEvent(double age, string message)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Events
            (UniverseAge, Message, CreatedAtUtc)
            VALUES ($age, $message, $date);
            """;

        command.Parameters.AddWithValue("$age", age);
        command.Parameters.AddWithValue(
            "$message", message);
        command.Parameters.AddWithValue(
            "$date", DateTime.UtcNow.ToString(
                "O", CultureInfo.InvariantCulture));

        command.ExecuteNonQuery();
    }
}
