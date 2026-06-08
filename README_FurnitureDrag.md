# Unity3D 家装交互 - 家具拖拽系统

## 功能说明

本系统实现了在Unity3D中通过鼠标拖拽家具在室内地面移动的功能，并包含墙壁边界限制，确保家具只能在室内范围内移动。

## 文件说明

### 1. FurnitureDragController.cs
**单个家具的拖拽控制器** - 直接挂载到每个需要拖拽的家具对象上

**主要功能：**
- 鼠标点击检测
- 拖拽移动
- 边界限制（考虑家具自身大小）
- 自动适配地面高度

**使用方式：**
```csharp
// 将此脚本挂载到家具GameObject上
// 在Inspector中配置以下参数：
// - Ground Plane: 拖拽的地面平面（可选）
// - Main Camera: 主相机（可选，默认使用Camera.main）
// - minX/maxX/minZ/maxZ: 房间边界坐标
// - Height Offset: 家具距离地面的高度
```

### 2. FurnitureDragManager.cs
**集中式拖拽管理器** - 挂载到场景中的空对象上，统一管理所有家具

**主要功能：**
- 统一管理场景中所有可拖拽家具
- 集中处理输入事件
- 全局边界控制

**使用方式：**
```csharp
// 创建一个空GameObject，挂载此脚本
// 将FurnitureDragController组件添加到各个家具上
// 在Manager的Inspector中配置全局参数
```

## 快速开始

### 方案一：使用单个控制器（推荐简单场景）

1. **创建家具对象**
   ```
   - 创建3D物体（如Cube代表沙发）
   - 添加Collider组件（BoxCollider）
   - 挂载 FurnitureDragController.cs 脚本
   ```

2. **创建地面**
   ```
   - 创建Plane作为地面
   - 命名为"Ground"
   ```

3. **配置参数**
   ```
   在Inspector中设置：
   - Ground Plane: 拖拽的地面
   - minX = -5, maxX = 5（房间宽度）
   - minZ = -5, maxZ = 5（房间深度）
   - Height Offset = 0.5（家具底部离地高度）
   ```

4. **运行测试**
   ```
   - 点击Play
   - 鼠标左键点击家具并拖拽
   - 家具会在地面上移动，但不会超出边界
   ```

### 方案二：使用管理器（推荐复杂场景）

1. **创建管理器**
   ```
   - 创建空GameObject，命名为"FurnitureManager"
   - 挂载 FurnitureDragManager.cs
   - 配置全局参数
   ```

2. **配置家具**
   ```
   - 为每个家具添加 FurnitureDragController.cs（不需要配置参数）
   - 或者只添加Collider，由Manager统一处理
   ```

## 核心功能详解

### 1. 边界限制
系统会自动考虑家具自身的大小，确保家具整体不会超出房间边界：

```csharp
// 计算家具半宽
float halfSizeX = furnitureBounds.extents.x;
float halfSizeZ = furnitureBounds.extents.z;

// 限制位置（考虑家具尺寸）
position.x = Mathf.Clamp(position.x, minX + halfSizeX, maxX - halfSizeX);
position.z = Mathf.Clamp(position.z, minZ + halfSizeZ, maxZ - halfSizeZ);
```

### 2. 两种边界设置方式

**方式A：手动设置坐标**
```csharp
minX = -5f;
maxX = 5f;
minZ = -5f;
maxZ = 5f;
```

**方式B：使用碰撞体自动获取**
```csharp
useColliderBounds = true;
roomCollider = 房间碰撞体; // 拖入房间的Collider
```

### 3. 地面适配
系统支持任意角度的地面平面，会自动计算射线与平面的交点。

## 进阶功能

### 1. 旋转功能
如需添加旋转功能，可在Drag方法后添加：
```csharp
if (Input.GetKey(KeyCode.R))
{
    transform.Rotate(0, 90 * Time.deltaTime, 0);
}
```

### 2. 吸附功能
实现网格吸附：
```csharp
float gridSize = 0.5f;
position.x = Mathf.Round(position.x / gridSize) * gridSize;
position.z = Mathf.Round(position.z / gridSize) * gridSize;
```

### 3. 碰撞检测
添加家具之间的碰撞检测：
```csharp
// 在Drag方法中添加
if (Physics.CheckSphere(transform.position, furnitureRadius))
{
    // 检测到碰撞，阻止移动
    return;
}
```

## 调试技巧

1. **显示边界Gizmo**
   - 勾选 `showGizmos` 选项
   - 在Scene视图中会显示红色边界框

2. **查看日志**
   - Console会输出拖拽开始/结束信息

3. **调整偏移量**
   - 如果家具陷入地面，增加 `heightOffset`
   - 如果家具悬浮太高，减小 `heightOffset`

## 注意事项

1. **Collider必需**
   - 家具必须有Collider组件才能被点击和检测边界

2. **相机设置**
   - 确保相机能拍摄到家具和地面
   - 推荐使用透视相机（Perspective）

3. **性能优化**
   - 大量家具时建议使用LayerMask优化射线检测
   - 可以考虑对象池技术

## 示例场景设置

```
Hierarchy结构：
├── Main Camera
├── Directional Light
├── Ground (Plane)
├── Room (Empty - 可选，用于定义边界)
│   └── BoxCollider (设置为Trigger)
├── FurnitureManager (挂载FurnitureDragManager)
└── Furnitures
    ├── Sofa (挂载FurnitureDragController)
    ├── Table (挂载FurnitureDragController)
    └── Chair (挂载FurnitureDragController)
```

## 常见问题

**Q: 家具无法拖拽？**
A: 检查是否有Collider组件，相机是否正确设置

**Q: 家具穿过墙壁？**
A: 检查边界值设置，确保启用了ClampToBounds函数

**Q: 家具高度不对？**
A: 调整heightOffset参数，或检查地面平面的Y坐标

## 扩展建议

1. **保存位置**：使用PlayerPrefs或JSON保存家具位置
2. **撤销重做**：实现命令模式支持操作撤销
3. **移动端适配**：添加触摸输入支持
4. **UI提示**：添加拖拽状态的UI反馈
5. **音效**：添加拖拽开始、结束、碰撞的音效
