# 测试构建到Pico3指南

## 1. 构建前准备

### 1.1 设备准备
1. **开启开发者模式**：
   - 在Pico3中，打开 `设置 > 关于`
   - 连续点击 `版本号` 7次，直到提示开发者模式已开启
   - 返回 `设置`，进入 `开发者选项`
   - 开启 `USB调试` 和 `USB安装`

2. **连接设备**：
   - 使用USB-C数据线连接Pico3到电脑
   - 在设备上选择 `允许USB调试`
   - 确保电脑能识别设备（可在设备管理器中查看）

### 1.2 构建设置检查
1. 打开 `File > Build Settings`
2. 确保以下设置正确：
   - 选择 `Android` 平台
   - 勾选 `Development Build` 和 `Autoconnect Profiler`（调试用）
   - 确保 `CollaborationRoom.unity` 场景已添加到场景列表

3. 检查 `Player Settings`：
   - **Other Settings**：
     - `Minimum API Level`：29
     - `Target API Level`：33
     - `Scripting Backend`：IL2CPP
     - `Architecture`：ARM64
   - **Publishing Settings**：
     - 勾选 `Custom Main Gradle Template`（如果需要自定义Gradle配置）
     - 确保 `Keystore` 已配置（调试时可使用默认）

## 2. 执行构建

### 2.1 构建APK
1. 在 `Build Settings` 中，点击 `Build` 或 `Build and Run`
2. 选择保存APK的位置（例如：`Builds/OpenCollabVR_0.1.0.apk`）
3. 等待构建完成

### 2.2 直接安装到设备
1. 选择 `Build and Run`
2. Unity会自动构建APK并安装到连接的设备
3. 安装完成后，应用会自动启动

## 3. 测试应用

### 3.1 基础功能测试
1. **启动应用**：
   - 在Pico3中，找到 `OpenCollabVR` 应用并启动
   - 检查是否能正常进入VR场景

2. **基本交互测试**：
   - 测试头部追踪是否正常
   - 测试手柄追踪是否正常
   - 测试移动和旋转功能
   - 测试 teleportation 功能
   - 测试手柄射线是否显示

3. **网络功能测试**：
   - 测试房间创建功能
   - 测试房间加入功能
   - 测试玩家连接状态显示

### 3.2 性能测试
1. **帧率测试**：
   - 观察应用运行时的帧率
   - 目标：稳定72fps
   - 可使用Unity Profiler或Pico内置性能监控

2. **内存测试**：
   - 监控应用内存使用情况
   - 目标：内存占用 < 1GB

3. **延迟测试**：
   - 测试头部和手柄追踪延迟
   - 测试网络同步延迟
   - 目标：延迟 < 200ms

### 3.3 舒适度测试
1. **晕眩测试**：
   - 持续使用应用10-15分钟
   - 观察是否有晕眩感
   - 调整移动速度和旋转速度（如果需要）

2. **交互舒适度**：
   - 测试控制器按钮布局是否合理
   - 测试 teleportation 距离和速度是否合适
   - 测试射线长度和灵敏度

## 4. 调试与日志

### 4.1 查看日志
1. 使用 `adb logcat` 命令查看设备日志：
   ```bash
   adb logcat -s Unity
   ```

2. 在Unity编辑器中查看日志：
   - 连接设备
   - 打开 `Window > Analysis > Profiler`
   - 选择 `AndroidPlayer` 作为目标

### 4.2 常见问题解决

#### 4.2.1 构建失败
- **错误**：`Failed to build IL2CPP code`
  - 确保 `IL2CPP` 构建支持已安装
  - 检查项目中是否有不兼容IL2CPP的代码
  - 尝试清理项目：`File > Build Settings > Clean Build`

- **错误**：`Missing Android SDK`
  - 确保Android SDK已正确安装
  - 检查 `Edit > Preferences > External Tools > Android` 中的SDK路径

#### 4.2.2 应用崩溃
- **原因**：空引用或无效组件
  - 检查代码中的空引用检查
  - 确保所有必要组件都已正确添加
  - 查看日志中的具体错误信息

- **原因**：内存不足
  - 优化场景资源
  - 减少Draw Call数量
  - 关闭不必要的功能

#### 4.2.3 控制器无响应
- 确保Pico控制器配置文件已正确添加
- 检查输入动作映射是否正确
- 查看日志中是否有控制器相关错误

## 5. 构建优化

### 5.1 资源优化
1. **模型优化**：
   - 减少模型多边形数量
   - 使用LOD（Level of Detail）
   - 合并静态物体

2. **纹理优化**：
   - 降低纹理分辨率（例如：2048x2048或1024x1024）
   - 使用压缩纹理格式（例如：ASTC、ETC2）
   - 移除不必要的Alpha通道

3. **材质优化**：
   - 减少材质数量
   - 合并相似材质
   - 使用Shader Graph创建高效Shader

### 5.2 代码优化
1. **减少GC**：
   - 避免在Update中创建临时对象
   - 使用对象池
   - 优化字符串操作

2. **优化网络同步**：
   - 减少同步频率
   - 只同步必要的状态
   - 使用可靠传输和不可靠传输的结合

3. **使用异步编程**：
   - 避免在主线程中执行长时间操作
   - 使用协程或异步/等待模式

## 6. 发布准备

### 6.1 关闭调试选项
1. 在 `Build Settings` 中，取消勾选 `Development Build` 和 `Autoconnect Profiler`
2. 确保日志输出已关闭或仅保留必要日志
3. 移除所有调试用代码

### 6.2 版本管理
1. 更新 `Player Settings` 中的版本信息：
   - `Version Code`：递增（例如：从1到2）
   - `Version Name`：更新为新的版本号（例如：从0.1.0到0.2.0）

2. 保存构建版本：
   - 将构建好的APK保存到 `Builds` 目录
   - 命名格式：`OpenCollabVR_<version>_<date>.apk`

## 7. 后续测试

### 7.1 多人测试
1. 邀请2-4名测试人员
2. 测试多人同时在线情况
3. 测试协作绘制功能
4. 测试语音通信功能

### 7.2 跨平台测试
1. 测试不同设备间的兼容性：
   - Pico3与Pico4
   - Pico3与Meta Quest
   - PC VR与Pico3

2. 测试不同网络环境下的表现：
   - 局域网
   - 不同运营商网络
   - 高延迟网络

通过以上步骤，您可以完成OpenCollabVR项目的构建、测试和优化，确保应用在Pico3设备上能够稳定运行，提供良好的用户体验。