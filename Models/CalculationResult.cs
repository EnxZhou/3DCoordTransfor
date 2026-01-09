namespace BaseOnLine.Models;

/// <summary>
/// 坐标系转换计算结果
/// </summary>
public class CalculationResult
{
    // 平移量
    public double TranslationX { get; set; }
    public double TranslationY { get; set; }
    public double TranslationZ { get; set; }

    // 旋转角度（度）
    public double RotationX { get; set; }
    public double RotationY { get; set; }
    public double RotationZ { get; set; }

    // 是否计算成功
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }

    // 输入数据（用于保存历史）
    public CoordinateSystem? SourceSystem { get; set; }
    public CoordinateSystem? TargetSystem { get; set; }

    public CalculationResult()
    {
    }

    public CalculationResult(string errorMessage)
    {
        IsValid = false;
        ErrorMessage = errorMessage;
    }
}
