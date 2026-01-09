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
    
    public string PlayerName { get { return playerName; } }
    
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
            // RoomUIManager.Instance.ShowRoomCreated(roomCode, joinCode);
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"创建房间失败: {e.Message}");
            // RoomUIManager.Instance.ShowError("创建房间失败，请检查网络连接");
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
            // RoomUIManager.Instance.ShowError("加入房间失败，请检查房间号");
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