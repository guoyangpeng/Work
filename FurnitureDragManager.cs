using UnityEngine;

/// <summary>
/// 家具拖拽管理器
/// 用于管理场景中所有可拖拽的家具，提供更高级的功能
/// </summary>
public class FurnitureDragManager : MonoBehaviour
{
    [Header("全局设置")]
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
    [Tooltip("是否使用碰撞体自动检测边界")]
    public bool useColliderBounds = false;
    [Tooltip("房间碰撞体（用于自动获取边界）")]
    public Collider roomCollider;
    
    [Header("偏移设置")]
    [Tooltip("家具距离地面的高度偏移")]
    public float heightOffset = 0.5f;
    
    [Header("调试")]
    [Tooltip("是否显示边界 gizmo")]
    public bool showGizmos = true;
    
    // 当前正在拖拽的家具
    private GameObject currentDraggingObject;
    private Plane dragPlane;
    private Vector3 offset;
    private Bounds roomBounds;
    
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
            GameObject ground = GameObject.Find("Ground");
            if (ground != null)
            {
                groundPlane = ground.transform;
            }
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
        else if (Input.GetMouseButton(0) && currentDraggingObject != null)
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
        
        // 检测是否点击到可拖拽的家具
        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            // 检查是否有FurnitureDragController组件
            FurnitureDragController furniture = hit.collider.GetComponentInParent<FurnitureDragController>();
            if (furniture != null)
            {
                currentDraggingObject = furniture.gameObject;
                
                // 更新拖拽平面
                UpdateDragPlane();
                
                // 计算鼠标点击点相对于物体中心的偏移
                offset = currentDraggingObject.transform.position - hit.point;
                
                // 如果有刚体，设置为运动学模式
                Rigidbody rb = currentDraggingObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                }
                
                Debug.Log("开始拖拽家具: " + currentDraggingObject.name);
            }
        }
    }
    
    /// <summary>
    /// 执行拖拽
    /// </summary>
    void Drag()
    {
        if (currentDraggingObject == null) return;
        
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        float enter;
        
        // 计算射线与拖拽平面的交点
        if (dragPlane.Raycast(ray, out enter))
        {
            Vector3 targetPosition = ray.GetPoint(enter) + offset;
            
            // 应用高度偏移
            targetPosition.y = GetGroundHeight() + heightOffset;
            
            // 限制在边界内（考虑家具自身大小）
            targetPosition = ClampToBounds(targetPosition, currentDraggingObject);
            
            // 应用新位置
            currentDraggingObject.transform.position = targetPosition;
        }
    }
    
    /// <summary>
    /// 结束拖拽
    /// </summary>
    void EndDrag()
    {
        if (currentDraggingObject != null)
        {
            Debug.Log("结束拖拽家具: " + currentDraggingObject.name);
            
            // 恢复刚体物理（如果需要）
            Rigidbody rb = currentDraggingObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // 根据需求决定是否恢复物理
                // rb.isKinematic = false;
            }
            
            currentDraggingObject = null;
        }
    }
    
    /// <summary>
    /// 更新拖拽平面
    /// </summary>
    void UpdateDragPlane()
    {
        if (groundPlane != null)
        {
            dragPlane = new Plane(groundPlane.up, groundPlane.position);
        }
        else
        {
            dragPlane = new Plane(Vector3.up, Vector3.zero);
        }
    }
    
    /// <summary>
    /// 获取地面高度
    /// </summary>
    float GetGroundHeight()
    {
        if (groundPlane != null)
        {
            return groundPlane.position.y;
        }
        return 0f;
    }
    
    /// <summary>
    /// 将位置限制在边界内
    /// </summary>
    Vector3 ClampToBounds(Vector3 position, GameObject furniture)
    {
        // 获取家具的边界
        Bounds furnitureBounds = GetObjectBounds(furniture);
        
        float halfSizeX = furnitureBounds.extents.x;
        float halfSizeZ = furnitureBounds.extents.z;
        
        // 限制X坐标（考虑家具自身大小）
        position.x = Mathf.Clamp(position.x, minX + halfSizeX, maxX - halfSizeX);
        
        // 限制Z坐标（考虑家具自身大小）
        position.z = Mathf.Clamp(position.z, minZ + halfSizeZ, maxZ - halfSizeZ);
        
        return position;
    }
    
    /// <summary>
    /// 获取对象的边界
    /// </summary>
    Bounds GetObjectBounds(GameObject obj)
    {
        Collider col = obj.GetComponent<Collider>();
        if (col != null)
        {
            return col.bounds;
        }
        
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null)
        {
            return rend.bounds;
        }
        
        return new Bounds(obj.transform.position, Vector3.one);
    }
    
    /// <summary>
    /// 绘制调试 Gizmo
    /// </summary>
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        Color boundaryColor = new Color(1, 0, 0, 0.5f);
        Gizmos.color = boundaryColor;
        
        float y = groundPlane != null ? groundPlane.position.y : 0;
        
        Vector3 corner1 = new Vector3(minX, y, minZ);
        Vector3 corner2 = new Vector3(maxX, y, maxZ);
        
        Gizmos.DrawLine(new Vector3(minX, y, minZ), new Vector3(maxX, y, minZ));
        Gizmos.DrawLine(new Vector3(maxX, y, minZ), new Vector3(maxX, y, maxZ));
        Gizmos.DrawLine(new Vector3(maxX, y, maxZ), new Vector3(minX, y, maxZ));
        Gizmos.DrawLine(new Vector3(minX, y, maxZ), new Vector3(minX, y, minZ));
        
        Gizmos.DrawWireSphere(corner1, 0.2f);
        Gizmos.DrawWireSphere(corner2, 0.2f);
        Gizmos.DrawWireSphere(new Vector3(minX, y, maxZ), 0.2f);
        Gizmos.DrawWireSphere(new Vector3(maxX, y, minZ), 0.2f);
    }
}
