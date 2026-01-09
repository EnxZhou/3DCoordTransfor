namespace BaseOnLine.Models;

using System;

/// <summary>
/// 三维空间点
/// </summary>
public record Point3D(double X, double Y, double Z)
{
    public override string ToString() => $"({X:F3}, {Y:F3}, {Z:F3})";

    /// <summary>
    /// 计算向量长度
    /// </summary>
    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

    /// <summary>
    /// 归一化向量
    /// </summary>
    public Point3D Normalize()
    {
        var len = Length;
        return len < 1e-10 ? this : new Point3D(X / len, Y / len, Z / len);
    }

    /// <summary>
    /// 向量减法
    /// </summary>
    public static Point3D operator -(Point3D a, Point3D b)
        => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
}
