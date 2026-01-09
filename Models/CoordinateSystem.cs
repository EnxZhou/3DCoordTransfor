namespace BaseOnLine.Models;

/// <summary>
/// 坐标系（由两个点定义）
/// </summary>
public record CoordinateSystem(Point3D Point1, Point3D Point2)
{
    /// <summary>
    /// 获取从点1到点2的方向向量
    /// </summary>
    public Point3D DirectionVector => Point2 - Point1;

    /// <summary>
    /// 检查两点是否重合
    /// </summary>
    public bool IsDegenerate => DirectionVector.Length < 1e-10;
}
