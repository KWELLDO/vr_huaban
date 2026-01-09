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