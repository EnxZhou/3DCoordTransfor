namespace BaseOnLine.Services;

using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection;
using Microsoft.Data.Sqlite;

public class DatabaseService : IDatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string databasePath)
    {
        _connectionString = $"Data Source={databasePath}";
    }

    public async Task InitializeAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var createTableSql = @"
            CREATE TABLE IF NOT EXISTS CalculationHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                SourceP1X REAL NOT NULL,
                SourceP1Y REAL NOT NULL,
                SourceP1Z REAL NOT NULL,
                SourceP2X REAL NOT NULL,
                SourceP2Y REAL NOT NULL,
                SourceP2Z REAL NOT NULL,
                TargetP1X REAL NOT NULL,
                TargetP1Y REAL NOT NULL,
                TargetP1Z REAL NOT NULL,
                TargetP2X REAL NOT NULL,
                TargetP2Y REAL NOT NULL,
                TargetP2Z REAL NOT NULL,
                TranslationX REAL NOT NULL,
                TranslationY REAL NOT NULL,
                TranslationZ REAL NOT NULL,
                RotationX REAL NOT NULL,
                RotationY REAL NOT NULL,
                RotationZ REAL NOT NULL,
                CalculationName TEXT NULL,
                Description TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );

            CREATE INDEX IF NOT EXISTS idx_calculation_created_at
                ON CalculationHistory(CreatedAt DESC);
            CREATE INDEX IF NOT EXISTS idx_calculation_name
                ON CalculationHistory(CalculationName);
        ";

        using var command = connection.CreateCommand();
        command.CommandText = createTableSql;
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<T>> QueryAsync<T>(string sql, object? parameters = null)
        where T : new()
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        var results = new List<T>();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(MapToObject<T>(reader));
        }

        return results;
    }

    public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null)
        where T : new()
    {
        var results = await QueryAsync<T>(sql, parameters);
        return results.FirstOrDefault();
    }

    public async Task<int> ExecuteAsync(string sql, object? parameters = null)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        return await command.ExecuteNonQueryAsync();
    }

    public async Task<object?> ExecuteScalarAsync(string sql, object? parameters = null)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        return await command.ExecuteScalarAsync();
    }

    private void AddParameters(SqliteCommand command, object? parameters)
    {
        if (parameters == null) return;

        foreach (var prop in parameters.GetType().GetProperties())
        {
            var value = prop.GetValue(parameters);
            command.Parameters.AddWithValue($"@{prop.Name}", value ?? DBNull.Value);
        }
    }

    private T MapToObject<T>(SqliteDataReader reader) where T : new()
    {
        var obj = new T();
        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        for (int i = 0; i < reader.FieldCount; i++)
        {
            var columnName = reader.GetName(i);
            var property = properties.FirstOrDefault(p =>
                p.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase));

            if (property != null && !reader.IsDBNull(i))
            {
                var value = reader.GetValue(i);

                // 处理DateTime转换
                if (property.PropertyType == typeof(DateTime) && value is string dateStr)
                {
                    property.SetValue(obj, DateTime.Parse(dateStr));
                }
                else
                {
                    property.SetValue(obj, Convert.ChangeType(value, property.PropertyType));
                }
            }
        }

        return obj;
    }
}
