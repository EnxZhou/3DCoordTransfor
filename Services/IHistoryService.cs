using BaseOnLine.Models;

namespace BaseOnLine.Services;

using System.Threading.Tasks;
using System.Collections.Generic;
using BaseOnLine.Models;

public interface IHistoryService
{
    /// <summary>
    /// 保存计算结果到历史记录
    /// </summary>
    Task<int> SaveHistoryAsync(CalculationResult result, string? name = null, string? description = null);

    /// <summary>
    /// 获取所有历史记录（分页）
    /// </summary>
    Task<List<HistoryRecord>> GetAllHistoryAsync(int offset = 0, int limit = 50);

    /// <summary>
    /// 根据ID获取历史记录
    /// </summary>
    Task<HistoryRecord?> GetHistoryByIdAsync(int id);

    /// <summary>
    /// 更新历史记录
    /// </summary>
    Task<bool> UpdateHistoryAsync(HistoryRecord record);

    /// <summary>
    /// 删除历史记录
    /// </summary>
    Task<bool> DeleteHistoryAsync(int id);

    /// <summary>
    /// 搜索历史记录
    /// </summary>
    Task<List<HistoryRecord>> SearchHistoryAsync(string keyword);

    /// <summary>
    /// 获取历史记录总数
    /// </summary>
    Task<int> GetHistoryCountAsync();
}
