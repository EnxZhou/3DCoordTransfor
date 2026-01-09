using BaseOnLine.Models;

namespace BaseOnLine.Services;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseOnLine.Models;

public class HistoryService : IHistoryService
{
    private readonly IDatabaseService _database;

    public HistoryService(IDatabaseService database)
    {
        _database = database;
    }

    public async Task<int> SaveHistoryAsync(CalculationResult result, string? name = null, string? description = null)
    {
        if (!result.IsValid || result.SourceSystem == null || result.TargetSystem == null)
            return 0;

        var sql = @"
            INSERT INTO CalculationHistory (
                SourceP1X, SourceP1Y, SourceP1Z,
                SourceP2X, SourceP2Y, SourceP2Z,
                TargetP1X, TargetP1Y, TargetP1Z,
                TargetP2X, TargetP2Y, TargetP2Z,
                TranslationX, TranslationY, TranslationZ,
                RotationX, RotationY, RotationZ,
                CalculationName, Description, CreatedAt, UpdatedAt
            ) VALUES (
                @SourceP1X, @SourceP1Y, @SourceP1Z,
                @SourceP2X, @SourceP2Y, @SourceP2Z,
                @TargetP1X, @TargetP1Y, @TargetP1Z,
                @TargetP2X, @TargetP2Y, @TargetP2Z,
                @TranslationX, @TranslationY, @TranslationZ,
                @RotationX, @RotationY, @RotationZ,
                @CalculationName, @Description, @CreatedAt, @UpdatedAt
            );
            SELECT last_insert_rowid();
        ";

        var now = DateTime.Now;
        var parameters = new
        {
            SourceP1X = result.SourceSystem.Point1.X,
            SourceP1Y = result.SourceSystem.Point1.Y,
            SourceP1Z = result.SourceSystem.Point1.Z,
            SourceP2X = result.SourceSystem.Point2.X,
            SourceP2Y = result.SourceSystem.Point2.Y,
            SourceP2Z = result.SourceSystem.Point2.Z,
            TargetP1X = result.TargetSystem.Point1.X,
            TargetP1Y = result.TargetSystem.Point1.Y,
            TargetP1Z = result.TargetSystem.Point1.Z,
            TargetP2X = result.TargetSystem.Point2.X,
            TargetP2Y = result.TargetSystem.Point2.Y,
            TargetP2Z = result.TargetSystem.Point2.Z,
            result.TranslationX,
            result.TranslationY,
            result.TranslationZ,
            result.RotationX,
            result.RotationY,
            result.RotationZ,
            CalculationName = name,
            Description = description,
            CreatedAt = now.ToString("o"),
            UpdatedAt = now.ToString("o")
        };

        var id = await _database.ExecuteScalarAsync(sql, parameters);
        return Convert.ToInt32(id);
    }

    public async Task<List<HistoryRecord>> GetAllHistoryAsync(int offset = 0, int limit = 50)
    {
        var sql = @"
            SELECT * FROM CalculationHistory
            ORDER BY CreatedAt DESC
            LIMIT @Limit OFFSET @Offset
        ";

        return await _database.QueryAsync<HistoryRecord>(sql, new { Limit = limit, Offset = offset });
    }

    public async Task<HistoryRecord?> GetHistoryByIdAsync(int id)
    {
        var sql = "SELECT * FROM CalculationHistory WHERE Id = @Id";
        return await _database.QueryFirstOrDefaultAsync<HistoryRecord>(sql, new { Id = id });
    }

    public async Task<bool> UpdateHistoryAsync(HistoryRecord record)
    {
        var sql = @"
            UPDATE CalculationHistory SET
                SourceP1X = @SourceP1X, SourceP1Y = @SourceP1Y, SourceP1Z = @SourceP1Z,
                SourceP2X = @SourceP2X, SourceP2Y = @SourceP2Y, SourceP2Z = @SourceP2Z,
                TargetP1X = @TargetP1X, TargetP1Y = @TargetP1Y, TargetP1Z = @TargetP1Z,
                TargetP2X = @TargetP2X, TargetP2Y = @TargetP2Y, TargetP2Z = @TargetP2Z,
                TranslationX = @TranslationX, TranslationY = @TranslationY, TranslationZ = @TranslationZ,
                RotationX = @RotationX, RotationY = @RotationY, RotationZ = @RotationZ,
                CalculationName = @CalculationName, Description = @Description,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id
        ";

        record.UpdatedAt = DateTime.Now;
        var rowsAffected = await _database.ExecuteAsync(sql, record);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteHistoryAsync(int id)
    {
        var sql = "DELETE FROM CalculationHistory WHERE Id = @Id";
        var rowsAffected = await _database.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<List<HistoryRecord>> SearchHistoryAsync(string keyword)
    {
        var sql = @"
            SELECT * FROM CalculationHistory
            WHERE CalculationName LIKE @Keyword OR Description LIKE @Keyword
            ORDER BY CreatedAt DESC
        ";

        return await _database.QueryAsync<HistoryRecord>(sql, new { Keyword = $"%{keyword}%" });
    }

    public async Task<int> GetHistoryCountAsync()
    {
        var sql = "SELECT COUNT(*) FROM CalculationHistory";
        var result = await _database.ExecuteScalarAsync(sql);
        return Convert.ToInt32(result);
    }
}
