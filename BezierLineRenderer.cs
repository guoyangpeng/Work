using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 贝塞尔曲线线条渲染器
/// 使用 LineRenderer 组件绘制带有贝塞尔曲线效果的线条，支持 URP 流动材质
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class BezierLineRenderer : MonoBehaviour
{
    [Header("路径点设置")]
    [Tooltip("是否自动根据子物体生成路径点")]
    public bool autoGenerateFromChildren = false;
    
    [Tooltip("路径点列表（可在 Inspector 中手动编辑）")]
    public List<Vector3> pathPoints = new List<Vector3>();
    
    [Header("贝塞尔曲线设置")]
    [Tooltip("每段曲线的分段数，值越大曲线越平滑")]
    [Range(1, 50)]
    public int segmentsPerCurve = 20;
    
    [Tooltip("控制点距离系数，影响曲线弯曲程度")]
    [Range(0.1f, 1.0f)]
    public float controlPointDistanceFactor = 0.3f;
    
    [Header("LineRenderer 设置")]
    [Tooltip("线条宽度")]
    [Range(0.001f, 1f)]
    public float lineWidth = 0.05f;
    
    [Tooltip("是否使用世界空间坐标")]
    public bool useWorldSpace = true;
    
    [Tooltip("线条起始颜色渐变")]
    public Gradient colorGradient;
    
    [Header("流动效果设置")]
    [Tooltip("是否启用流动效果")]
    public bool enableFlowEffect = true;
    
    [Tooltip("流动速度")]
    [Range(0f, 5f)]
    public float flowSpeed = 1.0f;
    
    [Tooltip("流动强度")]
    [Range(0f, 1f)]
    public float flowIntensity = 0.8f;
    
    // 私有变量
    private LineRenderer lineRenderer;
    private Material lineMaterial;
    private int flowSpeedPropertyId;
    private int flowIntensityPropertyId;

    void Awake()
    {
        // 获取或添加 LineRenderer 组件
        lineRenderer = GetComponent<LineRenderer>();
        
        // 初始化 LineRenderer 设置
        InitializeLineRenderer();
        
        // 获取 Shader 属性 ID
        flowSpeedPropertyId = Shader.PropertyToID("_FlowSpeed");
        flowIntensityPropertyId = Shader.PropertyToID("_FlowIntensity");
    }

    void Start()
    {
        // 如果设置为自动生成路径点，则从子物体生成
        if (autoGenerateFromChildren && transform.childCount > 0)
        {
            GeneratePathFromChildren();
        }
        
        // 更新线条
        UpdateBezierLine();
    }

    void Update()
    {
        // 如果启用了流动效果，更新材质参数
        if (enableFlowEffect && lineMaterial != null)
        {
            lineMaterial.SetFloat(flowSpeedPropertyId, flowSpeed);
            lineMaterial.SetFloat(flowIntensityPropertyId, flowIntensity);
        }
    }

    /// <summary>
    /// 初始化 LineRenderer 组件
    /// </summary>
    private void InitializeLineRenderer()
    {
        lineRenderer.useWorldSpace = useWorldSpace;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.positionCount = 0;
        lineRenderer.loop = false;
        lineRenderer.alignment = LineAlignment.View;
        lineRenderer.textureMode = LineTextureMode.Tile;
        
        // 设置颜色渐变
        if (colorGradient != null)
        {
            lineRenderer.colorGradient = colorGradient;
        }
        else
        {
            // 默认颜色渐变
            Gradient defaultGradient = new Gradient();
            defaultGradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(Color.white, 0f), 
                    new GradientColorKey(Color.white, 1f) 
                },
                new GradientAlphaKey[] { 
                    new GradientAlphaKey(1f, 0f), 
                    new GradientAlphaKey(1f, 1f) 
                }
            );
            lineRenderer.colorGradient = defaultGradient;
        }
    }

    /// <summary>
    /// 从子物体生成路径点
    /// </summary>
    public void GeneratePathFromChildren()
    {
        pathPoints.Clear();
        
        for (int i = 0; i < transform.childCount; i++)
        {
            pathPoints.Add(transform.GetChild(i).position);
        }
    }

    /// <summary>
    /// 添加路径点
    /// </summary>
    /// <param name="point">要添加的点</param>
    public void AddPoint(Vector3 point)
    {
        pathPoints.Add(point);
        UpdateBezierLine();
    }

    /// <summary>
    /// 添加多个路径点
    /// </summary>
    /// <param name="points">要添加的点数组</param>
    public void AddPoints(Vector3[] points)
    {
        pathPoints.AddRange(points);
        UpdateBezierLine();
    }

    /// <summary>
    /// 清除所有路径点
    /// </summary>
    public void ClearPoints()
    {
        pathPoints.Clear();
        UpdateBezierLine();
    }

    /// <summary>
    /// 设置路径点
    /// </summary>
    /// <param name="points">新的路径点列表</param>
    public void SetPoints(List<Vector3> points)
    {
        pathPoints = new List<Vector3>(points);
        UpdateBezierLine();
    }

    /// <summary>
    /// 更新贝塞尔曲线线条
    /// </summary>
    public void UpdateBezierLine()
    {
        if (pathPoints.Count == 0)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        // 生成平滑的贝塞尔曲线路径
        List<Vector3> smoothPath = BezierUtils.GenerateSmoothPath(pathPoints, segmentsPerCurve);
        
        // 设置 LineRenderer 的位置
        lineRenderer.positionCount = smoothPath.Count;
        lineRenderer.SetPositions(smoothPath.ToArray());
        
        // 如果需要，可以设置每个顶点的颜色
        if (lineRenderer.colorGradient != null)
        {
            SetVertexColors(smoothPath.Count);
        }
    }

    /// <summary>
    /// 设置顶点颜色
    /// </summary>
    /// <param name="vertexCount">顶点数量</param>
    private void SetVertexColors(int vertexCount)
    {
        Color[] colors = new Color[vertexCount];
        
        for (int i = 0; i < vertexCount; i++)
        {
            float t = (float)i / (vertexCount - 1);
            colors[i] = lineRenderer.colorGradient.Evaluate(t);
        }
        
        lineRenderer.startColor = colors[0];
        lineRenderer.endColor = colors[colors.Length - 1];
    }

    /// <summary>
    /// 设置材质
    /// </summary>
    /// <param name="material">要使用的材质</param>
    public void SetMaterial(Material material)
    {
        if (material == null)
        {
            Debug.LogWarning("尝试设置空材质！");
            return;
        }
        
        lineMaterial = material;
        lineRenderer.material = lineMaterial;
        
        // 初始化流动效果参数
        if (enableFlowEffect)
        {
            lineMaterial.SetFloat(flowSpeedPropertyId, flowSpeed);
            lineMaterial.SetFloat(flowIntensityPropertyId, flowIntensity);
        }
    }

    /// <summary>
    /// 创建带流动效果的 URP 材质
    /// </summary>
    /// <returns>创建的材质</returns>
    public Material CreateFlowingMaterial()
    {
        // 尝试加载 URP 流动着色器
        Shader shader = Shader.Find("Universal Render Pipeline/FlowingLine");
        
        if (shader == null)
        {
            Debug.LogWarning("未找到 URP 流动着色器，请确保 URPFlowingLineShader.shader 已导入项目。");
            // 回退到标准流动着色器
            shader = Shader.Find("Custom/FlowingLine");
        }
        
        if (shader == null)
        {
            Debug.LogError("未找到任何流动着色器！请确保着色器文件已正确导入。");
            return null;
        }
        
        Material material = new Material(shader);
        SetMaterial(material);
        
        return material;
    }

    /// <summary>
    /// 在编辑器中绘制 Gizmos 以显示原始路径点和贝塞尔曲线
    /// </summary>
    void OnDrawGizmos()
    {
        if (pathPoints.Count == 0)
            return;

        // 绘制原始路径点
        Gizmos.color = Color.red;
        foreach (Vector3 point in pathPoints)
        {
            Gizmos.DrawSphere(point, 0.1f);
        }

        // 绘制原始路径连线
        if (pathPoints.Count > 1)
        {
            Gizmos.color = Color.yellow;
            for (int i = 0; i < pathPoints.Count - 1; i++)
            {
                Gizmos.DrawLine(pathPoints[i], pathPoints[i + 1]);
            }
        }

        // 绘制贝塞尔曲线预览
        if (pathPoints.Count >= 2)
        {
            List<Vector3> smoothPath = BezierUtils.GenerateSmoothPath(pathPoints, segmentsPerCurve);
            
            Gizmos.color = Color.green;
            for (int i = 0; i < smoothPath.Count - 1; i++)
            {
                Gizmos.DrawLine(smoothPath[i], smoothPath[i + 1]);
            }
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// 在 Inspector 中验证输入
    /// </summary>
    void OnValidate()
    {
        // 确保至少有两个点才能形成曲线
        if (pathPoints.Count < 2 && lineRenderer != null)
        {
            lineRenderer.positionCount = pathPoints.Count;
            if (pathPoints.Count > 0)
            {
                lineRenderer.SetPositions(pathPoints.ToArray());
            }
        }
    }
#endif
}
