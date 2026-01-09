# 基础场景搭建指南

## 1. 创建场景
1. 在Unity编辑器中，选择 `File > New Scene`
2. 选择 `3D` 模板，点击 `Create`
3. 将场景保存为 `Assets/Scenes/CollaborationRoom.unity`

## 2. 配置XR设置
1. 打开 `Project Settings > XR Plug-in Management`
2. 勾选 `OpenXR`
3. 在 `OpenXR` 选项卡中，点击 `Add Controller Profile`，选择 `Pico Controller Profile`
4. 确保 `Android` 和 `Windows` 平台都已配置

## 3. 添加基础环境
1. 在场景中添加一个 `Plane` 作为地面
2. 调整地面大小（例如：20x20）
3. 添加基础光照：
   - 添加一个 `Directional Light` 作为主光源
   - 添加一个 `Ambient Light` 或 `Skybox`
4. 添加一个简单的桌子或参考平面（可选）

## 4. 添加XR Rig
1. 从 `GameObject > XR > XR Rig` 添加XR Rig到场景
2. 确保XR Rig包含以下组件：
   - XROrigin
   - Camera Offset
   - Main Camera
   - Left Hand Controller
   - Right Hand Controller

## 5. 配置网络管理器
1. 创建一个空的游戏对象，命名为 `NetworkManager`
2. 给它添加以下组件：
   - `Unity Transport`
   - `Network Manager`（来自Netcode for GameObjects）
   - `OpenCollabNetworkManager`（我们的自定义脚本）
3. 在 `Network Manager` 组件中：
   - 设置 `Player Prefab`（稍后创建）
   - 配置 `Network Settings`

## 6. 创建玩家预制体
1. 创建一个空的游戏对象，命名为 `PlayerAvatar`
2. 添加以下组件：
   - `Network Object`
   - `NetworkedAvatar` 脚本
   - `PlayerNameTag` 脚本
3. 添加一个 `Sphere` 作为玩家的视觉表示
4. 添加三个 `Transform` 作为骨骼：
   - HeadBone
   - LeftHandBone
   - RightHandBone
5. 将预制体保存到 `Assets/Prefabs/PlayerAvatar.prefab`
6. 将此预制体分配给 `Network Manager` 的 `Player Prefab`

## 7. 配置XR交互
1. 为左手和右手控制器添加以下组件：
   - `XR Controller`
   - `Action Based Controller`
   - `Line Renderer`（用于射线）
2. 设置输入动作映射：
   - 移动：`XRI RightHand/LeftHand Move`
   - 旋转：`XRI RightHand/LeftHand Rotate`
   -  teleportation：`XRI RightHand/LeftHand Teleport Mode Activate`
   - 触发按钮：`XRI RightHand/LeftHand Activate`

## 8. 添加协作绘制系统
1. 创建一个空的游戏对象，命名为 `DrawingManager`
2. 稍后将添加 `DrawTool` 脚本

## 9. 测试场景
1. 点击 `Play` 按钮在编辑器中测试
2. 检查控制台输出是否有错误
3. 构建到Pico 3设备进行测试

## 10. 后续步骤
1. 实现语音通信系统
2. 实现协作绘制功能
3. 添加房间UI
4. 配置Unity Relay服务

## 注意事项
- 确保所有必要的Unity包都已安装
- 检查Pico SDK的兼容性
- 测试时确保设备已连接并正确配置
- 定期保存场景和项目