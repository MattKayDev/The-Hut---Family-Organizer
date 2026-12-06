using System.Text.Json;
using Microsoft.Data.Sqlite;
using TheHut.Shared.Models;
using TheHut.Shared.Services;

namespace TheHut.Server.Services;

public class SqliteHouseholdRepository
{
    private readonly string _connectionString;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public SqliteHouseholdRepository(IConfiguration config)
    {
        var dataDir = config["THEHUT_DATA_DIR"] ?? Environment.GetEnvironmentVariable("THEHUT_DATA_DIR") ?? "data";
        Directory.CreateDirectory(dataDir);
        var dbPath = Path.Combine(dataDir, "thehut.db");
        _connectionString = $"Data Source={dbPath};Cache=Shared";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            PRAGMA journal_mode = WAL;
            CREATE TABLE IF NOT EXISTS Households (
                HouseholdId TEXT PRIMARY KEY,
                StateJson TEXT NOT NULL,
                UpdatedAtUtc TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public async Task<HutStateSnapshot> GetSnapshotAsync(string householdKey = "default")
    {
        await _lock.WaitAsync();
        try
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT StateJson FROM Households WHERE HouseholdId = $id";
            cmd.Parameters.AddWithValue("$id", householdKey);

            var raw = await cmd.ExecuteScalarAsync() as string;
            if (!string.IsNullOrWhiteSpace(raw))
            {
                var parsed = JsonSerializer.Deserialize<HutStateSnapshot>(raw, _jsonOptions);
                if (parsed is not null) return parsed;
            }

            var demo = DemoDataFactory.CreateDemoSnapshot();
            await SaveInternalAsync(conn, householdKey, demo);
            return demo;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveSnapshotAsync(HutStateSnapshot snapshot, string householdKey = "default")
    {
        await _lock.WaitAsync();
        try
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await SaveInternalAsync(conn, householdKey, snapshot);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<HutStateSnapshot> ResetToDemoAsync(string householdKey = "default")
    {
        var demo = DemoDataFactory.CreateDemoSnapshot();
        await SaveSnapshotAsync(demo, householdKey);
        return demo;
    }

    private async Task SaveInternalAsync(SqliteConnection conn, string householdKey, HutStateSnapshot snapshot)
    {
        var json = JsonSerializer.Serialize(snapshot, _jsonOptions);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Households (HouseholdId, StateJson, UpdatedAtUtc)
            VALUES ($id, $json, $utc)
            ON CONFLICT(HouseholdId) DO UPDATE SET
                StateJson = excluded.StateJson,
                UpdatedAtUtc = excluded.UpdatedAtUtc;
            """;
        cmd.Parameters.AddWithValue("$id", householdKey);
        cmd.Parameters.AddWithValue("$json", json);
        cmd.Parameters.AddWithValue("$utc", DateTime.UtcNow.ToString("O"));
        await cmd.ExecuteNonQueryAsync();
    }
}
