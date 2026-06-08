using UnityEngine;

/// <summary>
/// 家具拖拽控制器
/// 实现鼠标拖拽家具在室内地面平面内移动，并限制在墙壁范围内
/// </summary>
public class FurnitureDragController : MonoBehaviour
{
    [Header("拖拽设置")]
    [Tooltip("地面平面，用于计算拖拽位置")]
    public Transform groundPlane;
    
    [Tooltip("相机，用于射线检测")]
    public Camera mainCamera;
    
    [Header("边界限制")]
    [Tooltip("室内区域的最小X坐标")]
    public float minX = -5f;
    [Tooltip("室内区域的最大X坐标")]
    public float maxX = 5f;
    [Tooltip("室内区域的最小Z坐标")]
    public float minZ = -5f;
    [Tooltip("室内区域的最大Z坐标")]
    public float maxZ = 5f;
    
    [Header("可选：使用碰撞体边界")]
    [Tooltip("是否使用碰撞体自动检测边界（如果为true，将忽略手动设置的min/max值）")]
    public bool useColliderBounds = false;
    [Tooltip("房间碰撞体（用于自动获取边界）")]
    public Collider roomCollider;
    
    [Header("偏移设置")]
    [Tooltip("家具距离地面的高度偏移")]
    public float heightOffset = 0.5f;
    
    [Header("调试")]
    [Tooltip("是否显示边界 gizmo")]
    public bool showGizmos = true;
    
    // 私有变量
    private Plane dragPlane;
    private Vector3 offset;
    private bool isDragging = false;
    private Rigidbody furnitureRigidbody;
    private Bounds roomBounds;
    private Vector3 dragStartPosition;
    private Vector3 mouseDownWorldPos;
    
    void Start()
    {
        // 初始化相机
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        // 初始化地面平面
        if (groundPlane == null)
        {
            // 尝试查找名为"Ground"的对象
            GameObject ground = GameObject.Find("Ground");
            if (ground != null)
            {
                groundPlane = ground.transform;
            }
            else
            {
                // 如果找不到，使用世界空间的水平面
                Debug.LogWarning("未找到地面平面，使用世界空间Y=0平面");
            }
        }
        
        // 获取刚体组件（如果存在）
        furnitureRigidbody = GetComponent<Rigidbody>();
        if (furnitureRigidbody != null)
        {
            // 如果是刚体，设置为运动学模式以便我们直接控制位置
            furnitureRigidbody.isKinematic = true;
        }
        
        // 如果使用碰撞体边界，计算房间边界
        if (useColliderBounds && roomCollider != null)
        {
            roomBounds = roomCollider.bounds;
            minX = roomBounds.min.x;
            maxX = roomBounds.max.x;
            minZ = roomBounds.min.z;
            maxZ = roomBounds.max.z;
        }
        
        // 初始化拖拽平面
        UpdateDragPlane();
    }
    
    void Update()
    {
        // 处理鼠标输入
        if (Input.GetMouseButtonDown(0))
        {
            StartDrag();
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            Drag();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            EndDrag();
        }
    }
    
    /// <summary>
    /// 开始拖拽
    /// </summary>
    void StartDrag()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        // 检测是否点击到当前家具
        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            if (hit.collider.gameObject == gameObject)
            {
                isDragging = true;
                
                // 更新拖拽平面
                UpdateDragPlane();
                
                // 记录拖拽开始时的物体位置
                dragStartPosition = transform.position;
                
                // 计算鼠标点击点在拖拽平面上的世界坐标
                float enter;
                if (dragPlane.Raycast(ray, out enter))
                {
                    mouseDownWorldPos = ray.GetPoint(enter);
                }
                else
                {
                    // 如果射线没有与平面相交，使用碰撞点
                    mouseDownWorldPos = hit.point;
                }
                
                // 如果有刚体，暂时禁用物理
                if (furnitureRigidbody != null)
                {
                    furnitureRigidbody.isKinematic = true;
                }
                
                Debug.Log("开始拖拽家具: " + gameObject.name);
            }
        }
    }
    
    /// <summary>
    /// 执行拖拽
    /// </summary>
    void Drag()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        float enter;
        
        // 计算射线与拖拽平面的交点
        if (dragPlane.Raycast(ray, out enter))
        {
            Vector3 currentMouseWorldPos = ray.GetPoint(enter);
            
            // 计算鼠标移动的距离
            Vector3 mouseDelta = currentMouseWorldPos - mouseDownWorldPos;
            
            // 根据鼠标移动量计算目标位置（基于初始位置）
            Vector3 targetPosition = dragStartPosition + mouseDelta;
            
            // 应用高度偏移
            targetPosition.y = GetGroundHeight(targetPosition.x, targetPosition.z) + heightOffset;
            
            // 限制在边界内
            targetPosition = ClampToBounds(targetPosition);
            
            // 应用新位置
            transform.position = targetPosition;
        }
    }
    
    /// <summary>
    /// 结束拖拽
    /// </summary>
    void EndDrag()
    {
        if (isDragging)
        {
            isDragging = false;
            
            // 如果之前有刚体且需要恢复物理，可以在这里处理
            // furnitureRigidbody.isKinematic = false;
            
            Debug.Log("结束拖拽家具: " + gameObject.name);
        }
    }
    
    /// <summary>
    /// 更新拖拽平面（与地面平行）
    /// </summary>
    void UpdateDragPlane()
    {
        if (groundPlane != null)
        {
            dragPlane = new Plane(groundPlane.up, groundPlane.position);
        }
        else
        {
            // 默认使用水平面
            dragPlane = new Plane(Vector3.up, Vector3.zero);
        }
    }
    
    /// <summary>
    /// 获取地面高度
    /// </summary>
    float GetGroundHeight(float x, float z)
    {
        if (groundPlane != null)
        {
            // 如果地面是平面，返回地面的Y坐标
            return groundPlane.position.y;
        }
        else
        {
            // 默认地面高度为0
            return 0f;
        }
    }
    
    /// <summary>
    /// 将位置限制在边界内
    /// </summary>
    Vector3 ClampToBounds(Vector3 position)
    {
        // 获取家具的碰撞体边界（如果存在）
        Bounds furnitureBounds = GetFurnitureBounds();
        
        float halfSizeX = furnitureBounds.extents.x;
        float halfSizeZ = furnitureBounds.extents.z;
        
        // 限制X坐标（考虑家具自身大小）
        position.x = Mathf.Clamp(position.x, minX + halfSizeX, maxX - halfSizeX);
        
        // 限制Z坐标（考虑家具自身大小）
        position.z = Mathf.Clamp(position.z, minZ + halfSizeZ, maxZ - halfSizeZ);
        
        return position;
    }
    
    /// <summary>
    /// 获取家具的边界
    /// </summary>
    Bounds GetFurnitureBounds()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            return col.bounds;
        }
        
        // 如果没有碰撞体，使用渲染器边界
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            return rend.bounds;
        }
        
        // 如果都没有，返回一个默认的小边界
        return new Bounds(transform.position, Vector3.one);
    }
    
    /// <summary>
    /// 绘制调试 Gizmo
    /// </summary>
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        // 绘制边界框
        Color boundaryColor = new Color(1, 0, 0, 0.5f);
        Gizmos.color = boundaryColor;
        
        float y = groundPlane != null ? groundPlane.position.y : 0;
        
        Vector3 corner1 = new Vector3(minX, y, minZ);
        Vector3 corner2 = new Vector3(maxX, y, maxZ);
        
        Gizmos.DrawLine(new Vector3(minX, y, minZ), new Vector3(maxX, y, minZ));
        Gizmos.DrawLine(new Vector3(maxX, y, minZ), new Vector3(maxX, y, maxZ));
        Gizmos.DrawLine(new Vector3(maxX, y, maxZ), new Vector3(minX, y, maxZ));
        Gizmos.DrawLine(new Vector3(minX, y, maxZ), new Vector3(minX, y, minZ));
        
        // 绘制角落标记
        Gizmos.DrawWireSphere(corner1, 0.2f);
        Gizmos.DrawWireSphere(corner2, 0.2f);
        Gizmos.DrawWireSphere(new Vector3(minX, y, maxZ), 0.2f);
        Gizmos.DrawWireSphere(new Vector3(maxX, y, minZ), 0.2f);
    }
}
