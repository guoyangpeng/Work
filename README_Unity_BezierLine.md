# Unity 贝塞尔曲线线条渲染器（带 URP 流动效果）

## 功能概述

本项目提供了一套完整的 Unity 解决方案，用于使用 LineRenderer 组件绘制带有**贝塞尔曲线效果**和**URP 流动材质**的动态线条。

## 文件说明

### 1. `BezierUtils.cs`
贝塞尔曲线工具类，提供：
- 二次贝塞尔曲线计算
- 三次贝塞尔曲线计算
- 平滑路径生成（自动计算控制点）

### 2. `URPFlowingLineShader.shader`
专为 Universal Render Pipeline (URP) 设计的着色器，支持：
- 基础颜色和流动颜色
- 可调节的流动速度
- 流动宽度和强度控制
- 噪声纹理细节

### 3. `FlowingLineShader.shader`
内置渲染管线版本的流动着色器（备用）

### 4. `BezierLineRenderer.cs`
核心组件，功能包括：
- 自动将离散点转换为平滑贝塞尔曲线
- 支持手动或自动生成路径点
- 可调节曲线平滑度
- 集成 URP 流动材质
- 支持颜色渐变
- 编辑器 Gizmos 预览

### 5. `BezierLineRendererDemo.cs`
演示脚本，展示三种使用模式：
- **模式 0**: 静态圆形路径
- **模式 1**: 动态波浪运动路径
- **模式 2**: 鼠标交互绘制

## 快速开始

### 步骤 1: 导入文件到 Unity

将所有文件复制到 Unity 项目的 `Assets/Scripts` 和 `Assets/Shaders` 文件夹中。

### 步骤 2: 创建线条对象

1. 在 Hierarchy 中创建空 GameObject
2. 添加 `BezierLineRenderer` 组件
3. （可选）添加 `BezierLineRendererDemo` 组件用于测试

### 步骤 3: 配置 URP（如未配置）

确保项目已配置 Universal Render Pipeline：
- Window > Rendering > Universal Render Pipeline Asset
- 创建或选择 URP Asset
- 在 Quality Settings 中应用

### 步骤 4: 设置材质

在 Inspector 中：
1. 点击 "Create Flowing Material" 按钮（通过代码调用）
2. 或手动创建材质并选择 `Universal Render Pipeline/FlowingLine` 着色器
3. 调整颜色、流动速度等参数

## 使用方法

### 方法 1: 在 Inspector 中手动设置点

```csharp
// 在 BezierLineRenderer 组件的 Path Points 列表中添加点
// 可以在编辑器中直接拖拽 GameObject 作为子物体，设置 autoGenerateFromChildren = true
```

### 方法 2: 通过代码动态添加点

```csharp
public class Example : MonoBehaviour
{
    private BezierLineRenderer lineRenderer;
    
    void Start()
    {
        lineRenderer = GetComponent<BezierLineRenderer>();
        
        // 创建流动材质
        Material material = lineRenderer.CreateFlowingMaterial();
        
        // 添加路径点
        List<Vector3> points = new List<Vector3>
        {
            new Vector3(-5, 0, 0),
            new Vector3(-2, 2, 0),
            new Vector3(0, -1, 0),
            new Vector3(3, 3, 0),
            new Vector3(5, 0, 0)
        };
        
        lineRenderer.SetPoints(points);
    }
}
```

### 方法 3: 运行时动态更新

```csharp
void Update()
{
    // 实时更新点位置实现动画效果
    Vector3[] newPoints = GetDynamicPoints();
    lineRenderer.SetPoints(new List<Vector3>(newPoints));
}
```

## 参数说明

### BezierLineRenderer 组件参数

| 参数 | 类型 | 说明 |
|------|------|------|
| Auto Generate From Children | bool | 是否从子物体位置自动生成路径点 |
| Path Points | List\<Vector3\> | 路径点列表 |
| Segments Per Curve | int (1-50) | 每段曲线的分段数，值越大越平滑 |
| Control Point Distance Factor | float (0.1-1.0) | 控制点距离系数，影响弯曲程度 |
| Line Width | float | 线条宽度 |
| Use World Space | bool | 是否使用世界空间坐标 |
| Color Gradient | Gradient | 线条颜色渐变 |
| Enable Flow Effect | bool | 是否启用流动效果 |
| Flow Speed | float (0-5) | 流动速度 |
| Flow Intensity | float (0-1) | 流动强度 |

### URP 流动材质参数

| 参数 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| Base Color | Color | 白色 | 线条基础颜色 |
| Flow Color | Color | 青色 | 流动高光颜色 |
| Flow Speed | Float | 1.0 | 流动动画速度 |
| Flow Width | Range (0-1) | 0.2 | 流动带宽度 |
| Flow Intensity | Range (0-1) | 1.0 | 流动效果强度 |

## API 参考

### BezierLineRenderer 公共方法

```csharp
// 添加单个点
void AddPoint(Vector3 point)

// 添加多个点
void AddPoints(Vector3[] points)

// 清除所有点
void ClearPoints()

// 设置全部点
void SetPoints(List<Vector3> points)

// 从子物体生成路径点
void GeneratePathFromChildren()

// 手动更新线条
void UpdateBezierLine()

// 设置材质
void SetMaterial(Material material)

// 创建流动材质
Material CreateFlowingMaterial()
```

### BezierUtils 静态方法

```csharp
// 计算二次贝塞尔曲线上的点
Vector3 CalculateQuadratic(Vector3 p0, Vector3 p1, Vector3 p2, float t)

// 计算三次贝塞尔曲线上的点
Vector3 CalculateCubic(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)

// 生成平滑路径
List<Vector3> GenerateSmoothPath(List<Vector3> points, int segmentsPerCurve = 10)
```

## 高级技巧

### 1. 创建闭合环路

```csharp
lineRenderer.loop = true; // 设置 LineRenderer 的 loop 属性
```

### 2. 自定义流动效果

修改 Shader 中的流动算法，可以创建不同的视觉效果：
- 脉冲效果：使用脉冲函数代替正弦波
- 双向流动：叠加多个不同方向的流动
- 随机扰动：加入时间相关的噪声

### 3. 性能优化

- 减少 `segmentsPerCurve` 以提高性能
- 缓存路径点计算结果
- 只在必要时调用 `UpdateBezierLine()`

### 4. 与其他效果结合

- 添加粒子系统沿路径发射
- 使用 Post-processing 增强发光效果
- 结合音频响应创建音乐可视化

## 常见问题

### Q: 材质不显示流动效果？
A: 确保：
1. 使用了正确的 URP Shader
2. 项目配置了 URP
3. `_FlowSpeed` 不为 0
4. 材质已正确赋值给 LineRenderer

### Q: 曲线不够平滑？
A: 增加 `segmentsPerCurve` 的值（建议 20-30）

### Q: 如何改变曲线弯曲程度？
A: 调整 `controlPointDistanceFactor`，值越大弯曲越明显

### Q: 支持 Built-in 渲染管线吗？
A: 支持，使用 `FlowingLineShader.shader` 代替 URP 版本

## 许可证

本代码仅供学习和参考使用。

## 更新日志

- **v1.0**: 初始版本
  - 贝塞尔曲线平滑处理
  - URP 流动材质支持
  - 三种演示模式
  - 完整的 API 文档
