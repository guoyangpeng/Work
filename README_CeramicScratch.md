# Unity UGUI笔刷绘制陶瓷纹理功能

## 功能概述
实现通过拖动UGUI笔刷Image在3D陶瓷模型上绘制，类似刮刮乐效果将陶瓷纹理逐步显示出来，当绘制完成时触发事件回调。

## 文件说明

### 1. CeramicScratchController.cs
主控制器脚本，负责：
- 管理陶瓷模型的纹理绘制
- 处理鼠标输入和笔刷跟随
- 实时检测绘制进度
- 触发绘制完成事件

### 2. CeramicScratch.shader
自定义Shader，负责：
- 混合陶瓷纹理和覆盖层颜色
- 根据遮罩纹理的Alpha值控制显示程度

## 使用步骤

### 第一步：准备场景
1. 创建或导入3D陶瓷模型
2. 确保陶瓷模型有正确的UV展开
3. 准备陶瓷纹理贴图（完整的纹理效果）

### 第二步：创建UI笔刷
1. 在Canvas下创建一个Image对象作为笔刷
2. 调整Image的锚点为中心对齐
3. 暂时不需要设置Sprite（脚本会自动生成圆形笔刷）

### 第三步：配置控制器
1. 在场景中创建一个空GameObject
2. 添加 `CeramicScratchController` 组件
3. 配置以下参数：

#### 陶瓷模型设置
- **Ceramic Model**: 拖入你的3D陶瓷模型
- **Ceramic Texture**: 拖入陶瓷完整纹理贴图
- **Overlay Color**: 设置未绘制区域的覆盖颜色（默认灰色）

#### 笔刷设置
- **Brush Image**: 拖入UI笔刷Image对象
- **Brush Size**: 笔刷大小（像素直径，建议30-80）
- **Brush Hardness**: 笔刷硬度（0-1，越小边缘越柔和）

#### 绘制纹理设置
- **Mask Texture Resolution**: 遮罩纹理分辨率（建议512-1024）

#### 完成检测设置
- **Completion Threshold**: 绘制完成阈值（0.9-1.0，达到此比例视为完成）
- **Check Interval**: 检测完成的时间间隔（秒，建议0.3-0.5）

#### 事件设置
- **On Draw Complete**: 绘制完成事件（可绑定回调函数）
- **On Draw Progress Changed**: 绘制进度变化事件（可选）

### 第四步：监听事件（可选）

创建事件监听脚本：

```csharp
using UnityEngine;
using UnityEngine.UI;

public class CeramicDrawListener : MonoBehaviour
{
    public Text progressText;  // 显示进度的UI文本
    public GameObject completePanel;  // 完成提示面板
    
    void Start()
    {
        CeramicScratchController controller = FindObjectOfType<CeramicScratchController>();
        
        if (controller != null)
        {
            // 监听绘制完成事件
            controller.onDrawComplete.AddListener(OnDrawComplete);
            
            // 监听进度变化事件
            controller.onDrawProgressChanged.AddListener(OnProgressChanged);
        }
    }
    
    void OnDrawComplete(float progress)
    {
        Debug.Log("陶瓷纹理绘制完成！");
        
        if (completePanel != null)
        {
            completePanel.SetActive(true);
        }
        
        // 这里可以添加其他完成后的逻辑
        // 例如：播放音效、解锁下一关、显示奖励等
    }
    
    void OnProgressChanged(float progress)
    {
        if (progressText != null)
        {
            progressText.text = $"绘制进度：{progress:P1}";
        }
        
        Debug.Log($"当前绘制进度：{progress:P2}");
    }
    
    void OnDestroy()
    {
        CeramicScratchController controller = FindObjectOfType<CeramicScratchController>();
        
        if (controller != null)
        {
            controller.onDrawComplete.RemoveListener(OnDrawComplete);
            controller.onDrawProgressChanged.RemoveListener(OnProgressChanged);
        }
    }
}
```

## API参考

### CeramicScratchController 公共方法

#### Initialize()
手动初始化控制器（如果需要动态初始化）

```csharp
controller.Initialize();
```

#### GetDrawProgress()
获取当前绘制进度（0-1）

```csharp
float progress = controller.GetDrawProgress();
```

#### ResetDraw()
重置绘制状态，清空所有绘制

```csharp
controller.ResetDraw();
```

## 注意事项

1. **UV要求**: 陶瓷模型必须有正确的UV坐标，否则绘制位置会不准确
2. **性能优化**: 
   - 遮罩纹理分辨率不宜过高（建议512-1024）
   - 检测间隔不宜过短（建议0.3秒以上）
3. **笔刷显示**: 笔刷只会在鼠标悬停在陶瓷模型上时显示
4. **材质管理**: 脚本会自动创建材质实例，不会影响原材质
5. **多相机支持**: 默认使用Camera.main，如有多相机需修改代码

## 高级定制

### 修改笔刷形状
编辑 `CreateCircleBrushTexture` 方法可以创建不同形状的笔刷

### 调整绘制速度
修改 `DrawOnMaskTexture` 方法中的 `newAlpha` 计算逻辑：
```csharp
// 减小这个值可以减慢绘制速度
float newAlpha = Mathf.Max(0f, currentColor.a - alpha * 0.1f);
```

### 自定义完成条件
修改 `CheckDrawProgress` 方法中的完成判断逻辑

## 故障排除

### 问题：笔刷不显示
- 检查Brush Image是否已赋值
- 确保Canvas的Sorting Order正确
- 检查相机是否能射线检测到陶瓷模型

### 问题：绘制位置不准确
- 检查陶瓷模型的UV是否正确展开
- 确保陶瓷模型的Transform缩放为(1,1,1)

### 问题：完成事件不触发
- 调低Completion Threshold值
- 检查onDrawComplete事件是否已绑定
- 查看控制台日志确认进度检测是否正常工作

### 问题：Shader显示异常
- 确保Shader文件在Assets/Shader文件夹下
- 检查材质的Shader是否正确设置为"Custom/CeramicScratch"
