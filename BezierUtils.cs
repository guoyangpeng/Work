using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 贝塞尔曲线工具类
/// 提供计算贝塞尔曲线上点的方法
/// </summary>
public static class BezierUtils
{
    /// <summary>
    /// 计算二次贝塞尔曲线上的点
    /// </summary>
    /// <param name="p0">起点</param>
    /// <param name="p1">控制点</param>
    /// <param name="p2">终点</param>
    /// <param name="t">参数 (0-1)</param>
    /// <returns>曲线上的点</returns>
    public static Vector3 CalculateQuadratic(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        float u = 1 - t;
        return u * u * p0 + 2 * u * t * p1 + t * t * p2;
    }

    /// <summary>
    /// 计算三次贝塞尔曲线上的点
    /// </summary>
    /// <param name="p0">起点</param>
    /// <param name="p1">第一控制点</param>
    /// <param name="p2">第二控制点</param>
    /// <param name="p3">终点</param>
    /// <param name="t">参数 (0-1)</param>
    /// <returns>曲线上的点</returns>
    public static Vector3 CalculateCubic(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        return u * u * u * p0 + 
               3 * u * u * t * p1 + 
               3 * u * t * t * p2 + 
               t * t * t * p3;
    }

    /// <summary>
    /// 生成平滑的贝塞尔曲线路径点
    /// </summary>
    /// <param name="points">原始路径点</param>
    /// <param name="segmentsPerCurve">每段曲线的分段数</param>
    /// <returns>平滑后的路径点列表</returns>
    public static List<Vector3> GenerateSmoothPath(List<Vector3> points, int segmentsPerCurve = 10)
    {
        List<Vector3> smoothPath = new List<Vector3>();

        if (points.Count < 2)
            return points;

        if (points.Count == 2)
        {
            // 只有两个点时，直接返回线性插值点
            for (int i = 0; i <= segmentsPerCurve; i++)
            {
                float t = i / (float)segmentsPerCurve;
                smoothPath.Add(Vector3.Lerp(points[0], points[1], t));
            }
            return smoothPath;
        }

        // 添加起始点
        smoothPath.Add(points[0]);

        // 对每对相邻点生成贝塞尔曲线
        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 p0 = points[i];
            Vector3 p3 = points[i + 1];

            // 计算控制点
            Vector3 p1, p2;

            if (i == 0)
            {
                // 起始段
                Vector3 dir = (p3 - p0).normalized;
                float distance = Vector3.Distance(p0, p3) * 0.3f;
                p1 = p0 + dir * distance;
                p2 = p3 - dir * distance;
            }
            else if (i == points.Count - 2)
            {
                // 结束段
                Vector3 prevDir = (points[i] - points[i - 1]).normalized;
                float distance = Vector3.Distance(p0, p3) * 0.3f;
                p1 = p0 + prevDir * distance;
                p2 = p3 - prevDir * distance;
            }
            else
            {
                // 中间段
                Vector3 prevDir = (points[i] - points[i - 1]).normalized;
                Vector3 nextDir = (p3 - points[i + 1]).normalized;
                float distance = Vector3.Distance(p0, p3) * 0.3f;
                
                // 使用平均方向
                Vector3 avgDir = (prevDir + nextDir).normalized;
                if (avgDir == Vector3.zero)
                    avgDir = Vector3.right;
                    
                p1 = p0 + avgDir * distance;
                p2 = p3 - avgDir * distance;
            }

            // 生成曲线点
            for (int j = 1; j <= segmentsPerCurve; j++)
            {
                float t = j / (float)segmentsPerCurve;
                smoothPath.Add(CalculateCubic(p0, p1, p2, p3, t));
            }
        }

        return smoothPath;
    }
}
