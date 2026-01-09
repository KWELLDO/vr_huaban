# OpenCollabVR - Open Source VR Collaboration Platform

让每个人都拥有自己的虚拟协作空间，通过开源技术实现免费用、可自托管的VR实时协作工具，重塑远程沟通体验。

## MVP核心功能
- 4人小组在VR中进行远程创意讨论
- 极低延迟的空间化语音
- 3D协同绘制
- 支持Meta Quest 2/3和Pico 3

## 技术栈
- VR客户端：Unity 2022.3 LTS
- 网络框架：Netcode for GameObjects (NGO) + Unity Relay Service
- 语音方案：Unity Voice Chat + Unity Transport
- 部署目标：Meta Quest 2/3, Windows PC VR, Pico 3
- 许可证：MIT License

## 开发计划
- 第1-2周：基础框架搭建
- 第3周：网络框架集成
- 第4周：语音通信实现
- 第5-6周：协作绘制系统
- 第7周：优化与打磨
- 第8周：部署与社区启动

## 如何开始
### 开发环境要求
- Unity版本：2022.3.20f1 LTS
- 必须安装模块：Android Build Support, OpenXR Plugin, XR Interaction Toolkit, Netcode for GameObjects

### 初始步骤
1. 克隆仓库到本地
2. 打开Unity Hub，添加项目
3. 等待依赖包自动导入
4. 打开场景：Assets/Scenes/CollaborationRoom.unity
5. 构建到设备测试

## 贡献指南
欢迎提交Issue和Pull Request！请先阅读CONTRIBUTING.md文件。

## 许可证
MIT License