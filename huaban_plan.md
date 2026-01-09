# **OpenCollabVR - 开源VR协作平台**
## **项目计划书与MVP开发落地方案**

---

## **1. 项目愿景**
**让每个人都拥有自己的虚拟协作空间**，通过开源技术实现免费用、可自托管的VR实时协作工具，重塑远程沟通体验。

## **2. MVP核心目标**
- **时间**：8周交付可用版本
- **用户场景**：4人小组在VR中进行远程创意讨论
- **核心价值**：极低延迟的空间化语音+3D协同绘制
- **成功指标**：4人同时使用10分钟不晕眩，绘制同步延迟<200ms

## **3. 技术架构选择**

### **3.1 核心技术栈（全开源方案）**
```
VR客户端：      Unity 2022.3 LTS (个人版免费)
网络框架：      Netcode for GameObjects (NGO) + Unity Relay Service
                (避免Photon费用，完全开源)
语音方案：      Unity Voice Chat + Unity Transport
                或 WebRTC + 开源SFU服务器
部署目标：      Meta Quest 2/3 (Android APK)
                Windows PC VR (SteamVR/OpenXR)
开发协作：      GitHub + GitHub Actions CI/CD
许可证：        MIT License
```

### **3.2 为什么选择NGO而非Photon？**
| 对比项 | Netcode for GameObjects (NGO) | Photon Fusion |
|--------|-------------------------------|---------------|
| **成本** | 完全免费 | 免费层20CCU，超出收费 |
| **托管** | 可自建服务器，可用Unity Relay | 必须使用Photon云 |
| **所有权** | 100%开源，代码可控 | 闭源服务依赖 |
| **集成** | Unity官方，深度集成 | 第三方集成 |
| **学习曲线** | 中等，文档完善 | 较低，生态成熟 |

**决策**：为"人人用得起且可控"，选择NGO+自托管方案。

## **4. MVP功能规格 (Phase 1)**

### **4.1 必须功能（8周完成）**
```
[ ] 1. 房间系统
    - 4人上限房间
    - 房间号生成/加入（6位数字）
    - 基础连接状态显示
    
[ ] 2. 基础化身
    - 彩色球体+玩家名标签
    - 头部6DOF追踪同步
    - 手柄位置同步（无手指）
    
[ ] 3. 空间语音
    - 距离衰减（0-20米）
    - 3D空间化音效
    - 静音/取消静音（手柄菜单）
    - VAD（语音活动检测）
    
[ ] 4. 协作绘制
    - 3D线条绘制（5种颜色）
    - 基础3D形状：立方体、球体、圆柱体
    - 形状抓取/移动/旋转
    - 删除最后绘制/形状
    
[ ] 5. 基础交互
    - 瞬移移动
    - 射线交互UI
    - 工具选择：绘制/抓取模式
```

### **4.2 明确排除的功能（Phase 1不做）**
- ❌ 复杂的化身定制
- ❌ 文件导入/导出
- ❌ 录制/回放功能
- ❌ 复杂UI面板
- ❌ 多场景/环境切换
- ❌ 手势识别

## **5. 详细开发计划（8周）**

### **第1-2周：基础框架搭建**
```
里程碑：单机VR原型
任务分解：
1. Unity项目初始化（D-1）
   - 创建GitHub仓库 OpenCollabVR
   - 配置.gitignore、README、LICENSE
   - 设置Unity项目结构和场景

2. XR基础配置（D-2 ~ D-3）
   - 安装XR Interaction Toolkit 3.0
   - 配置OpenXR for Quest + PC VR
   - 实现瞬移移动和手柄输入

3. 基础场景（D-4 ~ D-5）
   - 创建协作房间场景
   - 添加基础光照和环境
   - 放置参考网格和虚拟桌子

4. 本地测试构建（D-6 ~ D-7）
   - Quest APK构建流程配置
   - 在Quest设备上测试基础交互
   - 性能基线测试（72/90fps目标）

交付物：可在Quest单机运行的基础VR场景
```

### **第3周：网络框架集成**
```
里程碑：两人网络连接测试
任务分解：
1. NGO集成（D-8 ~ D-9）
   - 安装Netcode for GameObjects
   - 配置NetworkManager和Relay
   - 创建简单的网络测试

2. 化身系统v1（D-10 ~ D-11）
   - NetworkTransform同步头部位置
   - 玩家名标签同步
   - 颜色区分不同玩家

3. 房间系统基础（D-12 ~ D-13）
   - 生成6位房间号
   - 加入/创建房间界面
   - 连接状态UI

4. 网络测试（D-14）
   - 两人联机测试（局域网）
   - 延迟和同步测试
   - 基础断线重连

交付物：两人可在局域网内看到对方化身
```

### **第4周：语音通信实现**
```
里程碑：空间语音聊天
任务分解：
1. 语音系统选择（D-15）
   - 评估方案：Unity Voice Chat vs WebRTC
   - 决策：优先Unity Voice Chat（集成简单）

2. 语音集成（D-16 ~ D-17）
   - 添加Networked Voice Chat组件
   - 配置3D音频空间化
   - 设置距离衰减曲线

3. UI和控制（D-18 ~ D-19）
   - 手柄菜单添加静音按钮
   - 语音活动指示器（说话时发光）
   - 音量调节基础功能

4. 语音测试（D-20 ~ D-21）
   - 清晰度测试
   - 延迟测试（<150ms目标）
   - 多房间隔离测试

交付物：两人可进行空间化语音交流
```

### **第5-6周：协作绘制系统**
```
里程碑：协同绘制和形状操作
任务分解：
1. 绘制系统架构（D-22）
   - 设计Networked Drawing组件
   - 确定数据同步策略（点流 vs 线段）

2. 3D线条绘制（D-23 ~ D-25）
   - 手柄射线绘制3D线条
   - 网络同步绘制点
   - 颜色选择和切换

3. 3D形状系统（D-26 ~ D-28）
   - 预制体：立方体、球体、圆柱体
   - Networked Grabbing实现
   - 同步位置/旋转/缩放

4. 工具系统（D-29 ~ D-30）
   - 射线交互的UI面板
   - 模式切换：绘制/抓取
   - 删除功能（撤销最后操作）

5. 协作测试（D-31 ~ D-32）
   - 4人同时绘制测试
   - 网络带宽监控
   - 冲突解决测试

交付物：4人可协同绘制和操作3D物体
```

### **第7周：优化与打磨**
```
里程碑：稳定测试版
任务分解：
1. 性能优化（D-33 ~ D-34）
   - Draw Call优化（合并批次）
   - 网络带宽优化
   - Quest性能分析（72fps稳定）

2. UX改进（D-35 ~ D-36）
   - 连接错误处理
   - 更好的视觉反馈
   - 舒适度调整（避免晕眩）

3. 多平台适配（D-37）
   - PC VR (SteamVR) 适配
   - 统一控制方案
   - 输入系统抽象

4. 文档编写（D-38）
   - 用户快速指南
   - 开发者构建指南
   - API基础文档

交付物：稳定运行的多平台测试版
```

### **第8周：部署与社区启动**
```
里程碑：开源发布
任务分解：
1. 最终测试（D-39 ~ D-40）
   - 压力测试（4人1小时会话）
   - 边界情况测试
   - 用户测试反馈收集

2. 部署准备（D-41 ~ D-42）
   - SideQuest发布包准备
   - GitHub Actions CI/CD配置
   - 版本号管理 v0.1.0

3. 开源发布（D-43）
   - 完善README（中英双语）
   - 贡献者指南CONTRIBUTING.md
   - Issue模板和PR模板

4. 社区启动（D-44 ~ D-45）
   - 创建Discord服务器
   - 录制演示视频
   - 发布公告（Reddit r/virtualreality等）

交付物：GitHub公开仓库 + SideQuest可下载APK
```

## **6. QwenCode开发执行方案**

### **6.1 代码结构（QwenCode可立即开始）**
```
OpenCollabVR/
├── .github/workflows/
│   └── build-quest.yml          # 自动构建Quest APK
├── Assets/
│   ├── _Project/
│   │   ├── Settings/           # 项目设置
│   │   ├── Resources/          # 配置资源
│   │   └── Plugins/            # 第三方插件
│   ├── Core/
│   │   ├── Networking/
│   │   │   ├── NetworkManager.cs
│   │   │   ├── RelayManager.cs
│   │   │   └── PlayerSpawner.cs
│   │   ├── Voice/
│   │   │   ├── VoiceManager.cs
│   │   │   └── VoiceIndicator.cs
│   │   └── Utilities/
│   │       ├── XRPlatformManager.cs
│   │       └── PerformanceMonitor.cs
│   ├── Player/
│   │   ├── XRPlayerController.cs
│   │   ├── SimpleAvatar.cs
│   │   ├── NetworkedAvatar.cs
│   │   └── PlayerNameTag.cs
│   ├── Tools/
│   │   ├── Drawing/
│   │   │   ├── DrawTool.cs
│   │   │   ├── NetworkedLine.cs
│   │   │   └── ColorPalette.cs
│   │   ├── Shapes/
│   │   │   ├── ShapeSpawner.cs
│   │   │   ├── NetworkedShape.cs
│   │   │   └── ShapeLibrary.cs
│   │   └── UI/
│   │       ├── ToolSelectionUI.cs
│   │       └── HandMenu.cs
│   └── UI/
│       ├── RoomUI/
│       │   ├── RoomManagerUI.cs
│       │   └── ConnectionStatus.cs
│       └── MainMenu/
│           └── MainMenuController.cs
├── Docs/
│   ├── api/                    # API文档
│   ├── guides/                 # 指南文档
│   └── architecture/           # 架构文档
└── ProjectSettings/            # Unity项目设置
```

### **6.2 第一个任务：Week 1具体实现**

**文件：`Assets/Core/Networking/NetworkManager.cs`**
```csharp
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Relay;
using Unity.Services.Core;
using System.Threading.Tasks;
using UnityEngine;

public class OpenCollabNetworkManager : MonoBehaviour
{
    public static OpenCollabNetworkManager Instance { get; private set; }
    
    [Header("Network Settings")]
    [SerializeField] private int maxPlayers = 4;
    [SerializeField] private string playerName = "Player";
    
    private UnityTransport transport;
    private bool isConnecting = false;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        transport = GetComponent<UnityTransport>();
        if (transport == null)
        {
            transport = gameObject.AddComponent<UnityTransport>();
        }
    }
    
    private async void Start()
    {
        await UnityServices.InitializeAsync();
    }
    
    public async void CreateRoom()
    {
        if (isConnecting) return;
        
        isConnecting = true;
        try
        {
            // 生成房间号（6位数字）
            string roomCode = GenerateRoomCode();
            
            // 使用Unity Relay创建房间
            var allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers);
            var joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            
            // 配置网络传输
            transport.SetHostRelayData(
                allocation.RelayServer.IpV4,
                (ushort)allocation.RelayServer.Port,
                allocation.AllocationIdBytes,
                allocation.Key,
                allocation.ConnectionData
            );
            
            // 启动主机
            NetworkManager.Singleton.StartHost();
            
            Debug.Log($"房间创建成功！房间号: {roomCode}, Relay Code: {joinCode}");
            RoomUIManager.Instance.ShowRoomCreated(roomCode, joinCode);
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"创建房间失败: {e.Message}");
            RoomUIManager.Instance.ShowError("创建房间失败，请检查网络连接");
        }
        finally
        {
            isConnecting = false;
        }
    }
    
    public async void JoinRoom(string joinCode)
    {
        if (isConnecting) return;
        
        isConnecting = true;
        try
        {
            var joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
            
            transport.SetClientRelayData(
                joinAllocation.RelayServer.IpV4,
                (ushort)joinAllocation.RelayServer.Port,
                joinAllocation.AllocationIdBytes,
                joinAllocation.Key,
                joinAllocation.ConnectionData,
                joinAllocation.HostConnectionData
            );
            
            NetworkManager.Singleton.StartClient();
            
            Debug.Log($"加入房间成功！Code: {joinCode}");
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"加入房间失败: {e.Message}");
            RoomUIManager.Instance.ShowError("加入房间失败，请检查房间号");
        }
        finally
        {
            isConnecting = false;
        }
    }
    
    private string GenerateRoomCode()
    {
        // 生成6位数字房间号
        return UnityEngine.Random.Range(100000, 999999).ToString();
    }
    
    public void SetPlayerName(string name)
    {
        playerName = name;
        // 网络化玩家名同步将在PlayerSpawner中处理
    }
    
    public void Disconnect()
    {
        if (NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }
    }
}
```

**文件：`Assets/Player/NetworkedAvatar.cs`**
```csharp
using Unity.Netcode;
using UnityEngine;
using UnityEngine.XR;

public class NetworkedAvatar : NetworkBehaviour
{
    [Header("Avatar References")]
    [SerializeField] private Transform headBone;
    [SerializeField] private Transform leftHandBone;
    [SerializeField] private Transform rightHandBone;
    
    [Header("Local Player References")]
    [SerializeField] private Camera xrCamera;
    [SerializeField] private Transform leftHandController;
    [SerializeField] private Transform rightHandController;
    
    [Header("Network Sync")]
    [SerializeField] private float updateRate = 10f; // Hz
    
    private NetworkVariable<Vector3> netHeadPosition = new NetworkVariable<Vector3>();
    private NetworkVariable<Quaternion> netHeadRotation = new NetworkVariable<Quaternion>();
    private NetworkVariable<Vector3> netLeftHandPosition = new NetworkVariable<Vector3>();
    private NetworkVariable<Quaternion> netLeftHandRotation = new NetworkVariable<Quaternion>();
    private NetworkVariable<Vector3> netRightHandPosition = new NetworkVariable<Vector3>();
    private NetworkVariable<Quaternion> netRightHandRotation = new NetworkVariable<Quaternion>();
    
    private NetworkVariable<Color> avatarColor = new NetworkVariable<Color>(Color.blue);
    private NetworkVariable<FixedString32Bytes> playerName = new NetworkVariable<FixedString32Bytes>("Player");
    
    private float updateTimer = 0f;
    
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            // 本地玩家：设置XR设备引用
            SetupLocalReferences();
            
            // 设置玩家名和颜色
            string name = OpenCollabNetworkManager.Instance?.PlayerName ?? "Player";
            SetPlayerNameServerRpc(name);
            SetAvatarColorServerRpc(GetRandomColor());
        }
        else
        {
            // 远程玩家：应用网络同步值
            UpdateRemoteAvatar();
        }
        
        // 订阅网络变量变化
        avatarColor.OnValueChanged += OnColorChanged;
        playerName.OnValueChanged += OnNameChanged;
    }
    
    private void SetupLocalReferences()
    {
        // 获取XR设备引用
        var xrRig = FindObjectOfType<Unity.XR.CoreUtils.XROrigin>();
        if (xrRig != null)
        {
            xrCamera = xrRig.Camera;
            
            // 获取手柄引用（需要XR Interaction Toolkit）
            var leftHand = GameObject.Find("LeftHand Controller");
            var rightHand = GameObject.Find("RightHand Controller");
            
            if (leftHand != null) leftHandController = leftHand.transform;
            if (rightHand != null) rightHandController = rightHand.transform;
        }
    }
    
    private void Update()
    {
        if (IsOwner)
        {
            // 本地玩家：发送更新到服务器
            updateTimer += Time.deltaTime;
            if (updateTimer >= 1f / updateRate)
            {
                SendTransformUpdates();
                updateTimer = 0f;
            }
        }
        else
        {
            // 远程玩家：应用网络同步
            UpdateRemoteAvatar();
        }
    }
    
    private void SendTransformUpdates()
    {
        if (xrCamera != null)
        {
            UpdateHeadTransformServerRpc(
                xrCamera.transform.position,
                xrCamera.transform.rotation
            );
        }
        
        if (leftHandController != null)
        {
            UpdateLeftHandTransformServerRpc(
                leftHandController.position,
                leftHandController.rotation
            );
        }
        
        if (rightHandController != null)
        {
            UpdateRightHandTransformServerRpc(
                rightHandController.position,
                rightHandController.rotation
            );
        }
    }
    
    private void UpdateRemoteAvatar()
    {
        if (headBone != null)
        {
            headBone.position = netHeadPosition.Value;
            headBone.rotation = netHeadRotation.Value;
        }
        
        if (leftHandBone != null)
        {
            leftHandBone.position = netLeftHandPosition.Value;
            leftHandBone.rotation = netLeftHandRotation.Value;
        }
        
        if (rightHandBone != null)
        {
            rightHandBone.position = netRightHandPosition.Value;
            rightHandBone.rotation = netRightHandRotation.Value;
        }
    }
    
    [ServerRpc]
    private void UpdateHeadTransformServerRpc(Vector3 position, Quaternion rotation)
    {
        netHeadPosition.Value = position;
        netHeadRotation.Value = rotation;
    }
    
    [ServerRpc]
    private void UpdateLeftHandTransformServerRpc(Vector3 position, Quaternion rotation)
    {
        netLeftHandPosition.Value = position;
        netLeftHandRotation.Value = rotation;
    }
    
    [ServerRpc]
    private void UpdateRightHandTransformServerRpc(Vector3 position, Quaternion rotation)
    {
        netRightHandPosition.Value = position;
        netRightHandRotation.Value = rotation;
    }
    
    [ServerRpc]
    private void SetPlayerNameServerRpc(string name)
    {
        playerName.Value = name;
    }
    
    [ServerRpc]
    private void SetAvatarColorServerRpc(Color color)
    {
        avatarColor.Value = color;
    }
    
    private void OnColorChanged(Color oldColor, Color newColor)
    {
        // 更新材质颜色
        var renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = newColor;
        }
    }
    
    private void OnNameChanged(FixedString32Bytes oldName, FixedString32Bytes newName)
    {
        // 更新名字标签
        var nameTag = GetComponentInChildren<PlayerNameTag>();
        if (nameTag != null)
        {
            nameTag.SetName(newName.ToString());
        }
    }
    
    private Color GetRandomColor()
    {
        Color[] colors = new Color[]
        {
            Color.red,
            Color.green,
            Color.blue,
            Color.yellow,
            Color.cyan,
            Color.magenta
        };
        
        return colors[Random.Range(0, colors.Length)];
    }
    
    public override void OnNetworkDespawn()
    {
        avatarColor.OnValueChanged -= OnColorChanged;
        playerName.OnValueChanged -= OnNameChanged;
    }
}
```

### **6.3 开发环境配置（给QwenCode的说明）**
```yaml
开发环境要求:
  Unity版本: 2022.3.20f1 LTS
  必须安装模块:
    - Android Build Support
    - OpenXR Plugin
    - XR Interaction Toolkit
    - Netcode for GameObjects
  
  编辑器设置:
    1. 打开Project Settings > XR Plug-in Management
    2. 启用OpenXR，添加Meta Quest Touch Controller Profile
    3. 设置Android Minimum API Level to 29
  
  初始步骤:
    1. 克隆仓库到本地
    2. 打开Unity Hub，添加项目
    3. 等待依赖包自动导入
    4. 打开场景: Assets/Scenes/CollaborationRoom.unity
    5. 构建到Quest: File > Build Settings > Android > Build
```

### **6.4 GitHub仓库初始化命令**
```bash
# 创建仓库结构
mkdir OpenCollabVR
cd OpenCollabVR

# 初始化Unity项目（假设Unity已安装）
# 或在Unity Hub中创建新项目，选择3D模板

# 初始化Git
git init

# 创建基础结构
mkdir -p Assets/{Core,Player,Tools,UI,Prefabs,Scenes}
mkdir -p Docs/{api,guides,architecture}
mkdir -p .github/workflows

# 创建必要的配置文件
echo "# OpenCollabVR - Open Source VR Collaboration Platform" > README.md
echo "MIT License" > LICENSE

# 创建.gitignore（Unity专用）
curl -o .gitignore https://raw.githubusercontent.com/github/gitignore/main/Unity.gitignore

# 初始提交
git add .
git commit -m "Initial commit: Project structure"
```

## **7. 质量保证与测试计划**

### **7.1 测试矩阵**
| 测试项 | 方法 | 频率 | 通过标准 |
|--------|------|------|----------|
| **网络连接** | 2-4人跨网络测试 | 每日 | 连接成功率 >95% |
| **语音延迟** | 录音分析 | 每周 | 端到端延迟 <200ms |
| **绘制同步** | 同时绘制复杂形状 | 每日 | 视觉差异 <5帧 |
| **性能** | Quest性能分析 | 每次构建 | 稳定72fps，内存<1GB |
| **晕眩测试** | 30分钟连续使用 | 每周 | 无严重不适反馈 |

### **7.2 自动化测试（Phase 2考虑）**
```yaml
# 计划中的GitHub Actions工作流
workflows:
  - 名称: 自动构建测试
    触发: push到main分支
    任务:
      - 构建Quest APK
      - 构建Windows版本
      - 运行单元测试（如果添加）
      - 上传构建产物
  
  - 名称: 发布工作流
    触发: 标签推送 (v*)
    任务:
      - 构建发布版本
      - 生成变更日志
      - 发布到GitHub Releases
      - 上传到SideQuest
```

## **8. 风险与缓解措施**

| 风险 | 可能性 | 影响 | 缓解措施 |
|------|--------|------|----------|
| **Unity NGO不稳定** | 中 | 高 | 1. 准备备用方案（Mirror）<br>2. 保持简单网络模型<br>3. 定期备份 |
| **Quest性能不足** | 低 | 高 | 1. 早期性能测试<br>2. 逐功能性能监控<br>3. 备用简化渲染模式 |
| **语音质量问题** | 中 | 中 | 1. 备用语音方案（WebRTC）<br>2. 可调节音频质量<br>3. 离线回退模式 |
| **开发时间超期** | 高 | 中 | 1. 严格功能裁剪<br>2. 每周可交付成果<br>3. 社区寻求帮助 |

## **9. 下一步立即行动**

### **给QwenCode的启动清单：**
1. ✅ 创建GitHub仓库 `OpenCollabVR`
2. ✅ 配置Unity开发环境（2022.3 LTS）
3. ⏳ 安装必需包：XR Interaction Toolkit, NGO, OpenXR
4. ⏳ 创建基础场景和玩家控制器
5. ⏳ 实现第一个网络测试（两人连接）

### **本周目标（Week 1完成）**
- [ ] Unity项目设置完成
- [ ] XR基础交互（瞬移、手柄射线）
- [ ] 基础场景搭建
- [ ] 能够在Quest上运行单机版本
- [ ] 提交第一次代码到GitHub

## **10. 成功标准**

### **Phase 1完成标准（8周后）**
1. **技术指标**
   - 4人同时在线，稳定运行1小时
   - 绘制同步延迟 <200ms
   - Quest 2上稳定72fps
   - 端到端语音延迟 <150ms

2. **用户体验**
   - 新用户5分钟内能创建/加入房间
   - 10分钟使用无晕眩感
   - 基础绘制功能直观易用

3. **开源指标**
   - GitHub Stars > 100
   - Discord社区 > 50人
   - 收到第一个外部PR

---

## **交付物总结**
**8周后您将获得：**
1. **完整开源代码**：MIT许可证，所有人可自由使用
2. **可运行的应用**：Quest APK + Windows版本
3. **开发者文档**：完整的构建和贡献指南
4. **测试用户群**：早期社区和反馈渠道
5. **扩展基础**：清晰的架构，便于Phase 2开发

**最重要的**：一个真正能用的VR协作工具，让人们能跨空间一起创造和沟通。

**是否准备好让QwenCode开始Week 1的开发？** 我可以提供更详细的技术实现细节或调整计划。