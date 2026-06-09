using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;

/// <summary>
/// 陶瓷纹理绘制完成事件
/// </summary>
[Serializable]
public class TextureDrawCompleteEvent : UnityEvent<float> { }

/// <summary>
/// 陶瓷刮刮乐绘制控制器
/// 功能：通过UGUI笔刷在3D陶瓷模型上绘制，类似刮刮乐效果
/// </summary>
public class CeramicScratchController : MonoBehaviour
{
    [Header("陶瓷模型设置")]
    [Tooltip("3D陶瓷模型")]
    public GameObject ceramicModel;
    
    [Tooltip("陶瓷完整纹理贴图（最终显示的效果）")]
    public Texture2D ceramicTexture;
    
    [Tooltip("陶瓷覆盖层颜色（未绘制区域的颜色）")]
    public Color overlayColor = new Color(0.8f, 0.8f, 0.8f, 1f);
    
    [Header("笔刷设置")]
    [Tooltip("UGUI笔刷Image对象")]
    public Image brushImage;
    
    [Tooltip("笔刷大小（像素直径）")]
    [Range(10, 200)]
    public float brushSize = 50f;
    
    [Tooltip("笔刷硬度（0-1，越小边缘越柔和）")]
    [Range(0f, 1f)]
    public float brushHardness = 0.8f;
    
    [Header("绘制纹理设置")]
    [Tooltip("绘制遮罩纹理的分辨率")]
    public int maskTextureResolution = 1024;
    
    [Header("完成检测设置")]
    [Tooltip("绘制完成阈值（0-1，达到此比例视为完成）")]
    [Range(0.9f, 1f)]
    public float completionThreshold = 0.98f;
    
    [Tooltip("检测完成的时间间隔（秒）")]
    public float checkInterval = 0.5f;
    
    [Header("事件")]
    [Tooltip("绘制完成事件")]
    public TextureDrawCompleteEvent onDrawComplete;
    
    [Tooltip("绘制进度变化事件")]
    public UnityEvent<float> onDrawProgressChanged;
    
    // 私有变量
    private Renderer ceramicRenderer;
    private Material ceramicMaterial;
    private Texture2D maskTexture;      // 遮罩纹理（记录绘制区域）
    private Texture2D displayTexture;   // 显示纹理（混合后的结果）
    private bool isDrawing = false;
    private Camera mainCamera;
    private float lastCheckTime = 0f;
    private float currentProgress = 0f;
    private bool isComplete = false;
    
    // UV映射相关
    private Vector2[] meshUVs;
    private Vector3[] meshVertices;
    private int[] meshTriangles;
    
    void Start()
    {
        Initialize();
    }
    
    /// <summary>
    /// 初始化所有组件和纹理
    /// </summary>
    public void Initialize()
    {
        if (ceramicModel == null)
        {
            Debug.LogError("CeramicScratchController: 请指定陶瓷模型！");
            return;
        }
        
        // 获取渲染器和材质
        ceramicRenderer = ceramicModel.GetComponent<Renderer>();
        if (ceramicRenderer == null)
        {
            Debug.LogError("CeramicScratchController: 陶瓷模型没有Renderer组件！");
            return;
        }
        
        // 创建或获取材质
        if (ceramicMaterial == null)
        {
            ceramicMaterial = new Material(Shader.Find("Custom/CeramicScratch"));
            if (ceramicMaterial == null)
            {
                // 如果自定义Shader不存在，使用标准Shader
                ceramicMaterial = new Material(Shader.Find("Standard"));
            }
            ceramicRenderer.material = ceramicMaterial;
        }
        
        mainCamera = Camera.main;
        
        // 初始化纹理
        InitializeTextures();
        
        // 获取网格数据用于UV映射
        CacheMeshData();
        
        // 设置笔刷
        SetupBrush();
        
        isComplete = false;
        currentProgress = 0f;
        
        Debug.Log("CeramicScratchController: 初始化完成");
    }
    
    /// <summary>
    /// 初始化遮罩纹理和显示纹理
    /// </summary>
    void InitializeTextures()
    {
        int resolution = maskTextureResolution;
        
        // 创建遮罩纹理（Alpha通道记录绘制程度，0=未绘制，1=已绘制）
        maskTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        maskTexture.filterMode = FilterMode.Bilinear;
        maskTexture.wrapMode = TextureWrapMode.Clamp;
        
        // 填充遮罩纹理为透明（未绘制状态）
        Color[] pixels = new Color[resolution * resolution];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 1f);
        }
        maskTexture.SetPixels(pixels);
        maskTexture.Apply();
        
        // 创建显示纹理
        displayTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        displayTexture.filterMode = FilterMode.Bilinear;
        displayTexture.wrapMode = TextureWrapMode.Clamp;
        
        // 将纹理应用到材质
        if (ceramicMaterial != null)
        {
            ceramicMaterial.SetTexture("_MainTex", ceramicTexture);
            ceramicMaterial.SetTexture("_MaskTex", maskTexture);
            ceramicMaterial.SetFloat("_OverlayAlpha", 1f);
        }
    }
    
    /// <summary>
    /// 缓存网格数据用于UV到纹理的映射
    /// </summary>
    void CacheMeshData()
    {
        MeshFilter meshFilter = ceramicModel.GetComponent<MeshFilter>();
        if (meshFilter == null)
        {
            Debug.LogWarning("CeramicScratchController: 陶瓷模型没有MeshFilter组件，将使用射线投射方式");
            return;
        }
        
        Mesh mesh = meshFilter.sharedMesh;
        if (mesh == null)
        {
            Debug.LogWarning("CeramicScratchController: 陶瓷模型没有网格数据");
            return;
        }
        
        meshVertices = mesh.vertices;
        meshUVs = mesh.uv;
        meshTriangles = mesh.triangles;
        
        Debug.Log($"CeramicScratchController: 缓存了 {meshVertices.Length} 个顶点，{meshTriangles.Length / 3} 个三角形");
    }
    
    /// <summary>
    /// 设置笔刷UI
    /// </summary>
    void SetupBrush()
    {
        if (brushImage != null)
        {
            RectTransform rectTransform = brushImage.rectTransform;
            rectTransform.sizeDelta = new Vector2(brushSize, brushSize);
            
            // 创建圆形笔刷纹理
            Texture2D brushTexture = CreateCircleBrushTexture((int)brushSize, brushHardness);
            Sprite brushSprite = Sprite.Create(brushTexture, 
                new Rect(0, 0, brushTexture.width, brushTexture.height), 
                new Vector2(0.5f, 0.5f));
            brushImage.sprite = brushSprite;
            brushImage.color = new Color(1f, 1f, 1f, 0.5f);
        }
        else
        {
            Debug.LogWarning("CeramicScratchController: 请指定笔刷Image对象");
        }
    }
    
    /// <summary>
    /// 创建圆形笔刷纹理
    /// </summary>
    Texture2D CreateCircleBrushTexture(int size, float hardness)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        
        float radius = size / 2f;
        float innerRadius = radius * hardness;
        float outerRadius = radius;
        
        Color centerColor = new Color(1f, 1f, 1f, 1f);
        Color edgeColor = new Color(1f, 1f, 1f, 0f);
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - radius;
                float dy = y - radius;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                
                float alpha;
                if (distance <= innerRadius)
                {
                    alpha = 1f;
                }
                else if (distance >= outerRadius)
                {
                    alpha = 0f;
                }
                else
                {
                    // 平滑过渡
                    float t = (distance - innerRadius) / (outerRadius - innerRadius);
                    alpha = 1f - Mathf.SmoothStep(0f, 1f, t);
                }
                
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        
        texture.Apply();
        return texture;
    }
    
    void Update()
    {
        if (!isComplete && ceramicModel != null)
        {
            // 处理输入
            HandleInput();
            
            // 定期检查绘制进度
            if (Time.time - lastCheckTime >= checkInterval)
            {
                CheckDrawProgress();
                lastCheckTime = Time.time;
            }
        }
        
        // 更新笔刷位置
        UpdateBrushPosition();
    }
    
    /// <summary>
    /// 处理输入
    /// </summary>
    void HandleInput()
    {
        if (Input.GetMouseButton(0))
        {
            isDrawing = true;
            DrawOnCeramic();
        }
        else
        {
            isDrawing = false;
        }
    }
    
    /// <summary>
    /// 更新笔刷UI位置
    /// </summary>
    void UpdateBrushPosition()
    {
        if (brushImage == null) return;
        
        Vector3 mousePos = Input.mousePosition;
        
        // 检查鼠标是否在陶瓷模型上方
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (hit.collider.gameObject == ceramicModel || 
                hit.transform.IsChildOf(ceramicModel.transform) ||
                hit.transform.parent == ceramicModel.transform)
            {
                // 转换世界坐标到屏幕坐标用于UI显示
                Vector3 screenPoint = mainCamera.WorldToScreenPoint(hit.point);
                brushImage.rectTransform.position = screenPoint;
                brushImage.enabled = true;
                return;
            }
        }
        
        // 鼠标不在陶瓷模型上时隐藏笔刷
        brushImage.enabled = false;
    }
    
    /// <summary>
    /// 在陶瓷模型上绘制
    /// </summary>
    void DrawOnCeramic()
    {
        Vector3 mousePos = Input.mousePosition;
        
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            // 检查是否击中陶瓷模型
            if (hit.collider.gameObject == ceramicModel || 
                hit.transform.IsChildOf(ceramicModel.transform) ||
                hit.transform.parent == ceramicModel.transform)
            {
                // 获取UV坐标
                Vector2 uv = hit.textureCoord;
                
                // 在遮罩纹理上绘制
                DrawOnMaskTexture(uv, hit.point, hit.normal);
            }
        }
    }
    
    /// <summary>
    /// 在遮罩纹理上绘制（核心绘制逻辑）
    /// </summary>
    void DrawOnMaskTexture(Vector2 uv, Vector3 worldPoint, Vector3 normal)
    {
        if (maskTexture == null) return;
        
        int resolution = maskTexture.width;
        
        // 将UV坐标转换为纹理像素坐标
        int centerX = Mathf.FloorToInt(uv.x * resolution);
        int centerY = Mathf.FloorToInt(uv.y * resolution);
        
        // 计算笔刷半径（像素）
        int brushRadius = Mathf.CeilToInt(brushSize / 2f);
        
        // 考虑视角对笔刷大小的影响
        float distanceFactor = Vector3.Distance(mainCamera.transform.position, worldPoint) / 5f;
        brushRadius = Mathf.CeilToInt(brushRadius * distanceFactor);
        brushRadius = Mathf.Clamp(brushRadius, 5, resolution / 4);
        
        // 绘制圆形区域
        for (int y = -brushRadius; y <= brushRadius; y++)
        {
            for (int x = -brushRadius; x <= brushRadius; x++)
            {
                int pixelX = centerX + x;
                int pixelY = centerY + y;
                
                // 检查像素是否在纹理范围内
                if (pixelX < 0 || pixelX >= resolution || pixelY < 0 || pixelY >= resolution)
                    continue;
                
                // 计算到圆心的距离
                float distance = Mathf.Sqrt(x * x + y * y);
                if (distance > brushRadius)
                    continue;
                
                // 计算alpha值（考虑笔刷硬度和距离）
                float alpha;
                float innerRadius = brushRadius * brushHardness;
                
                if (distance <= innerRadius)
                {
                    alpha = 1f;
                }
                else
                {
                    float t = (distance - innerRadius) / (brushRadius - innerRadius);
                    alpha = 1f - Mathf.SmoothStep(0f, 1f, t);
                }
                
                // 读取当前像素
                Color currentColor = maskTexture.GetPixel(pixelX, pixelY);
                
                // 混合颜色（降低Alpha，显示底层纹理）
                float newAlpha = Mathf.Max(0f, currentColor.a - alpha * 0.1f);
                
                maskTexture.SetPixel(pixelX, pixelY, 
                    new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha));
            }
        }
        
        maskTexture.Apply(false);
    }
    
    /// <summary>
    /// 检查绘制进度
    /// </summary>
    void CheckDrawProgress()
    {
        if (maskTexture == null) return;
        
        int resolution = maskTexture.width;
        int totalPixels = resolution * resolution;
        int drawnPixels = 0;
        
        // 采样检查（优化性能，不检查每个像素）
        int sampleRate = Mathf.Max(1, resolution / 100);
        int sampleCount = 0;
        
        for (int y = 0; y < resolution; y += sampleRate)
        {
            for (int x = 0; x < resolution; x += sampleRate)
            {
                Color pixel = maskTexture.GetPixel(x, y);
                if (pixel.a < 0.1f) // Alpha接近0表示已绘制
                {
                    drawnPixels++;
                }
                sampleCount++;
            }
        }
        
        // 计算绘制比例
        float progress = (float)drawnPixels / sampleCount;
        currentProgress = progress;
        
        // 触发进度事件
        onDrawProgressChanged?.Invoke(progress);
        
        // 检查是否完成
        if (progress >= completionThreshold && !isComplete)
        {
            isComplete = true;
            onDrawComplete?.Invoke(progress);
            Debug.Log($"CeramicScratchController: 绘制完成！进度：{progress:P2}");
            
            // 完全显示纹理
            if (ceramicMaterial != null)
            {
                ceramicMaterial.SetFloat("_OverlayAlpha", 0f);
            }
        }
    }
    
    /// <summary>
    /// 获取当前绘制进度
    /// </summary>
    public float GetDrawProgress()
    {
        return currentProgress;
    }
    
    /// <summary>
    /// 重置绘制状态
    /// </summary>
    public void ResetDraw()
    {
        isComplete = false;
        currentProgress = 0f;
        
        // 重置遮罩纹理
        if (maskTexture != null)
        {
            Color[] pixels = new Color[maskTexture.width * maskTexture.height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 1f);
            }
            maskTexture.SetPixels(pixels);
            maskTexture.Apply();
        }
        
        // 恢复材质
        if (ceramicMaterial != null)
        {
            ceramicMaterial.SetFloat("_OverlayAlpha", 1f);
        }
        
        Debug.Log("CeramicScratchController: 绘制已重置");
    }
    
    void OnDestroy()
    {
        // 清理资源
        if (maskTexture != null)
        {
            Destroy(maskTexture);
        }
        if (displayTexture != null)
        {
            Destroy(displayTexture);
        }
        if (ceramicMaterial != null && Application.isPlaying)
        {
            Destroy(ceramicMaterial);
        }
    }
    
#if UNITY_EDITOR
    void OnValidate()
    {
        // 编辑器下实时更新笔刷大小
        if (brushImage != null && Application.isPlaying)
        {
            SetupBrush();
        }
    }
#endif
}
