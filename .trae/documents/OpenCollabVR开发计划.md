# OpenCollabVR开发计划（适配Pico3）

## 项目初始化
1. 创建Unity项目（使用3D模板）
2. 初始化Git仓库
3. 创建基础目录结构
4. 配置.gitignore和许可证文件

## 开发前准备
1. 安装Pico Unity Integration SDK
2. 配置Pico3开发环境

## Week 1 开发任务

### 1. Unity项目设置
- 安装必要的Unity模块：Android Build Support, OpenXR Plugin, XR Interaction Toolkit, Netcode for GameObjects
- 安装Pico Unity Integration SDK
- 配置XR Plug-in Management，启用OpenXR并添加Pico Controller Profile
- 设置Android构建参数：Minimum API Level 29，Target API Level 33

### 2. 目录结构创建
```
OpenCollabVR/
├── Assets/
│   ├── Core/
│   │   └── Networking/
│   ├── Player/
│   ├── Tools/
│   ├── UI/
│   ├── Prefabs/
│   └── Scenes/
├── Docs/
└── .github/workflows/
```

### 3. 核心代码实现
- **NetworkManager.cs**：实现房间创建、加入和网络连接管理
- **NetworkedAvatar.cs**：实现玩家化身的网络同步
- 基础场景搭建：创建协作房间场景，添加光照和环境

### 4. Pico3适配
- 配置Pico3控制器输入映射
- 调整瞬移和交互机制适配Pico3手柄
- 测试Pico3设备上的性能

### 5. 本地测试
- 实现基础XR交互（瞬移、手柄射线）
- 构建到Pico3设备测试
- 提交第一次代码到GitHub

## 开发步骤
1. 创建项目和Git仓库
2. 安装必要的Unity包和Pico SDK
3. 创建基础目录结构
4. 实现NetworkManager.cs
5. 实现NetworkedAvatar.cs
6. 搭建基础场景
7. 配置Pico3 XR交互
8. 测试构建到Pico3

## 预期交付物
- 可在Pico3上运行的单机VR场景
- 基础XR交互功能（瞬移、手柄射线）
- 完整的项目结构和初始代码
- 第一次GitHub提交