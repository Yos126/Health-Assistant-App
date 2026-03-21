using HS.Models;
using Microsoft.Maui.Storage;
using SQLite;
using System.IO;

namespace HS.Services;

public class DatabaseService
{
    private static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, "hs.db3");

    private static SQLiteAsyncConnection? _conn;
    private static readonly SemaphoreSlim _initLock = new(1, 1);

    public static SQLiteAsyncConnection Connection
    {
        get
        {
            if (_conn == null)
                _conn = new SQLiteAsyncConnection(DatabasePath);
            return _conn;
        }
    }

    public static async Task EnsureInitializedAsync()
    {
        await _initLock.WaitAsync();
        try
        {
            await Connection.CreateTableAsync<AppUser>();
            await Connection.CreateTableAsync<UserProfile>();
            await Connection.CreateTableAsync<WeightEntry>();
            await MigrateProfileColumnsAsync();
        }
        finally
        {
            _initLock.Release();
        }
    }

    private static async Task MigrateProfileColumnsAsync()
    {
        var alters = new[] 
        { 
            "ALTER TABLE profiles ADD COLUMN CurrentWeightKg REAL",
            "ALTER TABLE profiles ADD COLUMN TargetWeightKg REAL",
            "ALTER TABLE profiles ADD COLUMN TargetDateStr TEXT",
            "ALTER TABLE profiles ADD COLUMN ExerciseFrequency TEXT",
            "ALTER TABLE profiles ADD COLUMN GoalType TEXT",
            "ALTER TABLE profiles ADD COLUMN UnitsPreference TEXT",
            "ALTER TABLE profiles ADD COLUMN NotificationsEnabled INTEGER DEFAULT 1"
        };
        foreach (var sql in alters)
        {
            try { await Connection.ExecuteAsync(sql); }
            catch { /* column may already exist */ }
        }
    }
}
