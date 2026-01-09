using BaseOnLine.Models;

namespace BaseOnLine.Services;

using BaseOnLine.Models;

public interface ICalculationService
{
    /// <summary>
    /// 计算坐标系转换参数
    /// </summary>
    CalculationResult Calculate(CoordinateSystem source, CoordinateSystem target);
}
