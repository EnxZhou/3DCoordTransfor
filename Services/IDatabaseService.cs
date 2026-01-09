namespace BaseOnLine.Services;

using System.Threading.Tasks;
using System.Collections.Generic;

public interface IDatabaseService
{
    /// <summary>
    /// 初始化数据库
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// 执行SQL查询（返回多行）
    /// </summary>
    Task<List<T>> QueryAsync<T>(string sql, object? parameters = null) where T : new();

    /// <summary>
    /// 执行SQL查询（返回单行）
    /// </summary>
    Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null) where T : new();

    /// <summary>
    /// 执行SQL命令（INSERT, UPDATE, DELETE）
    /// </summary>
    Task<int> ExecuteAsync(string sql, object? parameters = null);

    /// <summary>
    /// 执行标量查询
    /// </summary>
    Task<object?> ExecuteScalarAsync(string sql, object? parameters = null);
}
