using BaseOnLine.Models;

namespace BaseOnLine.Services;

using System;
using BaseOnLine.Models;

public class CalculationService : ICalculationService
{
    public CalculationResult Calculate(CoordinateSystem source, CoordinateSystem target)
    {
        // 检查退化情况
        if (source.IsDegenerate || target.IsDegenerate)
        {
            return new CalculationResult("点重合，无法计算");
        }

        var result = new CalculationResult
        {
            IsValid = true,
            SourceSystem = source,
            TargetSystem = target
        };

        // 计算平移量（使用第一个点作为基准）
        result.TranslationX = target.Point1.X - source.Point1.X;
        result.TranslationY = target.Point1.Y - source.Point1.Y;
        result.TranslationZ = target.Point1.Z - source.Point1.Z;

        // 获取并归一化方向向量
        var srcVec = source.DirectionVector.Normalize();
        var tgtVec = target.DirectionVector.Normalize();

        // 计算旋转角度（使用欧拉角近似）

        // 在XY平面上的旋转（绕Z轴）
        double srcAngleXY = Math.Atan2(srcVec.Y, srcVec.X);
        double tgtAngleXY = Math.Atan2(tgtVec.Y, tgtVec.X);
        result.RotationZ = NormalizeAngle((tgtAngleXY - srcAngleXY) * 180.0 / Math.PI);

        // 在YZ平面上的旋转（绕X轴）
        double srcAngleYZ = Math.Atan2(srcVec.Z, srcVec.Y);
        double tgtAngleYZ = Math.Atan2(tgtVec.Z, tgtVec.Y);
        result.RotationX = NormalizeAngle((tgtAngleYZ - srcAngleYZ) * 180.0 / Math.PI);

        // 在XZ平面上的旋转（绕Y轴）
        double srcAngleXZ = Math.Atan2(srcVec.Z, srcVec.X);
        double tgtAngleXZ = Math.Atan2(tgtVec.Z, tgtVec.X);
        result.RotationY = NormalizeAngle((tgtAngleXZ - srcAngleXZ) * 180.0 / Math.PI);

        return result;
    }

    private static double NormalizeAngle(double angle)
    {
        while (angle > 180) angle -= 360;
        while (angle < -180) angle += 360;
        return angle;
    }
}
