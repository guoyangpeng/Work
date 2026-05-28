using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 贝塞尔曲线线条渲染器示例
/// 演示如何动态添加点并绘制带有流动效果的贝塞尔曲线
/// </summary>
public class BezierLineRendererDemo : MonoBehaviour
{
    [Header("演示设置")]
    [Tooltip("演示模式：0=静态路径，1=动态移动点，2=鼠标绘制")]
    [Range(0, 2)]
    public int demoMode = 1;
    
    [Tooltip("动态点的数量")]
    public int pointCount = 5;
    
    [Tooltip("动态点运动速度")]
    public float moveSpeed = 1.0f;
    
    [Tooltip("动态点运动范围")]
    public float moveRange = 3.0f;
    
    // 组件引用
    private BezierLineRenderer bezierLineRenderer;
    private List<Vector3> originalPositions = new List<Vector3>();
    private List<float> timeOffsets = new List<float>();
    private LineRenderer lineRenderer;

    void Start()
    {
        // 获取或添加 BezierLineRenderer 组件
        bezierLineRenderer = GetComponent<BezierLineRenderer>();
        if (bezierLineRenderer == null)
        {
            bezierLineRenderer = gameObject.AddComponent<BezierLineRenderer>();
        }
        
        lineRenderer = GetComponent<LineRenderer>();
        
        // 创建流动材质
        Material flowingMaterial = bezierLineRenderer.CreateFlowingMaterial();
        
        if (flowingMaterial != null)
        {
            // 设置材质属性
            flowingMaterial.SetColor("_BaseColor", new Color(0.2f, 0.6f, 1.0f, 0.8f));
            flowingMaterial.SetColor("_FlowColor", new Color(0.0f, 1.0f, 1.0f, 1.0f));
            flowingMaterial.SetFloat("_FlowSpeed", 1.0f);
            flowingMaterial.SetFloat("_FlowWidth", 0.3f);
            flowingMaterial.SetFloat("_FlowIntensity", 0.8f);
        }
        
        // 根据演示模式初始化
        InitializeDemo();
    }

    void Update()
    {
        switch (demoMode)
        {
            case 0:
                // 静态路径模式 - 不需要更新
                break;
                
            case 1:
                // 动态移动点模式
                UpdateDynamicPoints();
                break;
                
            case 2:
                // 鼠标绘制模式
                HandleMouseDrawing();
                break;
        }
    }

    /// <summary>
    /// 初始化演示
    /// </summary>
    void InitializeDemo()
    {
        if (demoMode == 0)
        {
            // 静态路径模式 - 创建一个圆形路径
            CreateCircularPath(8);
        }
        else if (demoMode == 1)
        {
            // 动态移动点模式 - 创建一排点
            CreateDynamicPoints(pointCount);
        }
        else if (demoMode == 2)
        {
            // 鼠标绘制模式 - 清空路径等待用户绘制
            bezierLineRenderer.ClearPoints();
            Debug.Log("鼠标绘制模式：点击鼠标左键添加点，右键清除所有点");
        }
    }

    /// <summary>
    /// 创建圆形路径
    /// </summary>
    void CreateCircularPath(int pointCount)
    {
        List<Vector3> points = new List<Vector3>();
        float radius = 3.0f;
        
        for (int i = 0; i < pointCount; i++)
        {
            float angle = (float)i / pointCount * Mathf.PI * 2;
            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0
            );
            points.Add(point);
        }
        
        bezierLineRenderer.SetPoints(points);
    }

    /// <summary>
    /// 创建动态点
    /// </summary>
    void CreateDynamicPoints(int count)
    {
        originalPositions.Clear();
        timeOffsets.Clear();
        
        List<Vector3> points = new List<Vector3>();
        
        for (int i = 0; i < count; i++)
        {
            Vector3 position = new Vector3(
                (i - count / 2) * 1.5f,
                0,
                0
            );
            
            originalPositions.Add(position);
            timeOffsets.Add(i * 0.5f);
            points.Add(position);
        }
        
        bezierLineRenderer.SetPoints(points);
    }

    /// <summary>
    /// 更新动态点位置
    /// </summary>
    void UpdateDynamicPoints()
    {
        if (originalPositions.Count == 0)
            return;
        
        List<Vector3> newPoints = new List<Vector3>();
        
        for (int i = 0; i < originalPositions.Count; i++)
        {
            float time = Time.time * moveSpeed + timeOffsets[i];
            float yOffset = Mathf.Sin(time) * moveRange;
            float zOffset = Mathf.Cos(time * 0.7f) * moveRange * 0.5f;
            
            Vector3 newPosition = originalPositions[i] + 
                                  new Vector3(0, yOffset, zOffset);
            newPoints.Add(newPosition);
        }
        
        bezierLineRenderer.SetPoints(newPoints);
    }

    /// <summary>
    /// 处理鼠标绘制
    /// </summary>
    void HandleMouseDrawing()
    {
        // 鼠标左键点击添加点
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = 5.0f; // 距离摄像机的距离
            
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            bezierLineRenderer.AddPoint(worldPos);
            
            Debug.Log("添加点：" + worldPos);
        }
        
        // 鼠标右键点击清除所有点
        if (Input.GetMouseButtonDown(1))
        {
            bezierLineRenderer.ClearPoints();
            originalPositions.Clear();
            timeOffsets.Clear();
            Debug.Log("已清除所有点");
        }
    }

    /// <summary>
    /// 在场景中绘制 Gizmos 显示信息
    /// </summary>
    void OnDrawGizmosSelected()
    {
        // 绘制信息文本位置
        Vector3 infoPos = transform.position + Vector3.up * 4;
        
        // 这里只是标记位置，实际文本需要使用 GUI 或 TextMesh
        Gizmos.DrawSphere(infoPos, 0.2f);
    }
}
