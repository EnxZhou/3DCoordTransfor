namespace BaseOnLine.Models;

using System;

/// <summary>
/// 历史记录实体（映射到数据库）
/// </summary>
public class HistoryRecord
{
    public int Id { get; set; }

    // 原坐标系
    public double SourceP1X { get; set; }
    public double SourceP1Y { get; set; }
    public double SourceP1Z { get; set; }
    public double SourceP2X { get; set; }
    public double SourceP2Y { get; set; }
    public double SourceP2Z { get; set; }

    // 目标坐标系
    public double TargetP1X { get; set; }
    public double TargetP1Y { get; set; }
    public double TargetP1Z { get; set; }
    public double TargetP2X { get; set; }
    public double TargetP2Y { get; set; }
    public double TargetP2Z { get; set; }

    // 计算结果
    public double TranslationX { get; set; }
    public double TranslationY { get; set; }
    public double TranslationZ { get; set; }
    public double RotationX { get; set; }
    public double RotationY { get; set; }
    public double RotationZ { get; set; }

    // 元数据
    public string? CalculationName { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // 辅助属性（不映射到数据库）
    public Point3D SourcePoint1 => new(SourceP1X, SourceP1Y, SourceP1Z);
    public Point3D SourcePoint2 => new(SourceP2X, SourceP2Y, SourceP2Z);
    public Point3D TargetPoint1 => new(TargetP1X, TargetP1Y, TargetP1Z);
    public Point3D TargetPoint2 => new(TargetP2X, TargetP2Y, TargetP2Z);
}
