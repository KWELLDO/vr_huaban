# XR交互与Pico3适配配置指南

## 1. 安装必要的Unity包

### 1.1 通过Unity Package Manager安装
1. 打开 `Window > Package Manager`
2. 确保 `Packages: Unity Registry` 已选中
3. 安装以下包：
   - **XR Interaction Toolkit** (版本 3.0 或更高)
   - **Netcode for GameObjects** (最新稳定版)
   - **OpenXR Plugin** (最新稳定版)
   - **XR Plug-in Management** (最新稳定版)
   - **Unity Transport** (用于网络通信)

### 1.2 安装Pico Unity Integration SDK
1. 从Pico开发者网站下载最新的Pico Unity Integration SDK
2. 在Package Manager中点击 `+ > Add package from tarball`
3. 选择下载的Pico SDK tarball文件
4. 按照安装向导完成安装

## 2. 配置XR Plug-in Management

### 2.1 启用OpenXR
1. 打开 `Project Settings > XR Plug-in Management`
2. 勾选 `OpenXR`
3. 确保 `Initialize XR on Startup` 已勾选

### 2.2 添加Pico控制器配置文件
1. 在 `XR Plug-in Management > OpenXR` 选项卡中
2. 点击 `Add Controller Profile`
3. 选择 `Pico Controller Profile`
4. 确保配置文件已添加到列表中

## 3. 配置输入动作

### 3.1 创建输入动作映射
1. 打开 `Window > Input System > Create Action Map`
2. 创建一个新的动作映射，命名为 `XRControllerActions`
3. 添加以下动作：

| 动作名称 | 绑定路径 | 描述 |
|---------|---------|------|
| Move | `<XRController>{LeftHand}/Move` | 左手移动 |
| Move | `<XRController>{RightHand}/Move` | 右手移动 |
| Rotate | `<XRController>{LeftHand}/Rotate` | 左手旋转 |
| Rotate | `<XRController>{RightHand}/Rotate` | 右手旋转 |
| Teleport | `<XRController>{LeftHand}/Teleport Mode Activate` | 左手 teleportation |
| Teleport | `<XRController>{RightHand}/Teleport Mode Activate` | 右手 teleportation |
| Activate | `<XRController>{LeftHand}/Activate` | 左手触发按钮 |
| Activate | `<XRController>{RightHand}/Activate` | 右手触发按钮 |
| Grab | `<XRController>{LeftHand}/Grab` | 左手抓取 |
| Grab | `<XRController>{RightHand}/Grab` | 右手抓取 |

### 3.2 保存输入动作
1. 将输入动作映射保存为 `Assets/InputActions/XRControllerActions.inputactions`
2. 在XR Rig的控制器上引用此动作映射

## 4. 配置XR Rig控制器

### 4.1 左手控制器配置
1. 选择XR Rig下的 `LeftHand Controller`
2. 添加 `XR Controller` 组件
3. 添加 `Action Based Controller` 组件
4. 配置动作映射：
   - Move Action: 引用输入动作中的 `Move` (左手)
   - Rotate Action: 引用输入动作中的 `Rotate` (左手)
   - Teleport Mode Activate: 引用输入动作中的 `Teleport` (左手)
   - Select Action: 引用输入动作中的 `Activate` (左手)
   - Grab Action: 引用输入动作中的 `Grab` (左手)
5. 添加 `Line Renderer` 组件用于 teleportation 射线

### 4.2 右手控制器配置
1. 选择XR Rig下的 `RightHand Controller`
2. 执行与左手控制器相同的配置

## 5. 配置Pico3特定设置

### 5.1 Android构建设置
1. 打开 `File > Build Settings`
2. 选择 `Android` 平台
3. 点击 `Switch Platform`
4. 点击 `Player Settings`
5. 在 `Player > Other Settings` 中：
   - 设置 `Minimum API Level` 为 29
   - 设置 `Target API Level` 为 33
   - 设置 `Package Name` (例如：com.opencollabvr.app)
   - 设置 `Version Code` 为 1
   - 设置 `Version Name` 为 0.1.0
   - 在 `Configuration` 下，设置 `Scripting Backend` 为 `IL2CPP`
   - 勾选 `ARM64` 架构

### 5.2 Pico3性能优化
1. 在 `Player > Other Settings` 中：
   - 关闭 `Auto Graphics API`
   - 确保 `OpenGLES3` 或 `Vulkan` 已添加
2. 在 `Quality` 选项卡中：
   - 创建新的质量配置文件，命名为 `Pico3`
   - 设置 `Rendering Path` 为 `Forward`
   - 关闭 `Shadows` 或设置为 `Soft Shadows`
   - 设置 `Shadow Resolution` 为 `Medium`
   - 关闭 `Ambient Occlusion`
   - 设置 `Anti Aliasing` 为 `2x MSAA`

## 6. 测试配置

### 6.1 在编辑器中测试
1. 点击 `Play` 按钮
2. 检查控制台输出是否有错误
3. 使用模拟控制器测试交互

### 6.2 构建到Pico3测试
1. 连接Pico3设备到电脑
2. 确保设备已开启开发者模式
3. 在 `Build Settings` 中，点击 `Build and Run`
4. 等待构建完成并安装到设备
5. 测试基本交互：
   - 移动和旋转
   - teleportation
   - 手柄射线

## 7. 常见问题解决

### 7.1 设备无法识别
- 确保Pico3已开启开发者模式
- 检查USB连接是否稳定
- 尝试重新安装Pico SDK

### 7.2 控制器无响应
- 检查输入动作映射是否正确
- 确保Pico控制器配置文件已添加
- 检查控制器组件是否正确配置

### 7.3 性能问题
- 优化场景复杂度
- 调整质量设置
- 关闭不必要的功能

## 8. 后续优化

1. **手势识别**：根据需要添加Pico3的手势识别功能
2. **眼动追踪**：如果设备支持，配置眼动追踪
3. **手部追踪**：添加手部追踪支持
4. **性能分析**：使用Unity Profiler分析和优化性能

通过以上配置，您的OpenCollabVR项目应该已经适配了Pico3设备，并可以进行基本的XR交互。