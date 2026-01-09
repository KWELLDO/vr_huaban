using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class NetworkedLine : NetworkBehaviour
{
    [Header("Line Renderer Settings")]
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float lineWidth = 0.02f;
    
    private NetworkVariable<Color> lineColor = new NetworkVariable<Color>(Color.blue);
    private NetworkVariable<float> networkLineWidth = new NetworkVariable<float>(0.02f);
    
    private List<Vector3> linePoints = new List<Vector3>();
    private bool isDrawing = true;
    
    public override void OnNetworkSpawn()
    {
        // 订阅网络变量变化
        lineColor.OnValueChanged += OnColorChanged;
        networkLineWidth.OnValueChanged += OnWidthChanged;
        
        // 如果是远程线条，应用初始值
        if (!IsOwner)
        {
            UpdateLineRenderer();
        }
    }
    
    public override void OnNetworkDespawn()
    {
        // 取消订阅网络变量变化
        lineColor.OnValueChanged -= OnColorChanged;
        networkLineWidth.OnValueChanged -= OnWidthChanged;
    }
    
    private void Start()
    {
        // 确保有LineRenderer组件
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
            }
        }
        
        // 配置LineRenderer
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.positionCount = 0;
        lineRenderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void InitializeServerRpc(Color color, float width)
    {
        lineColor.Value = color;
        networkLineWidth.Value = width;
        
        // 更新本地LineRenderer
        UpdateLineRenderer();
    }
    
    public void Initialize(Color color, float width)
    {
        if (IsOwner)
        {
            InitializeServerRpc(color, width);
        }
        else
        {
            // 如果不是所有者，直接调用服务器RPC
            InitializeServerRpc(color, width);
        }
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void AddPointServerRpc(Vector3 point)
    {
        linePoints.Add(point);
        
        // 广播更新给所有客户端
        UpdateLineClientRpc(linePoints.ToArray());
    }
    
    public void AddPoint(Vector3 point)
    {
        if (isDrawing)
        {
            linePoints.Add(point);
            
            // 更新本地LineRenderer
            UpdateLineRenderer();
            
            // 调用服务器RPC同步到其他客户端
            if (IsOwner)
            {
                AddPointServerRpc(point);
            }
        }
    }
    
    [ClientRpc]
    private void UpdateLineClientRpc(Vector3[] points)
    {
        linePoints.Clear();
        linePoints.AddRange(points);
        UpdateLineRenderer();
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void FinishDrawingServerRpc()
    {
        isDrawing = false;
        
        // 广播给所有客户端
        FinishDrawingClientRpc();
    }
    
    public void FinishDrawing()
    {
        isDrawing = false;
        
        if (IsOwner)
        {
            FinishDrawingServerRpc();
        }
    }
    
    [ClientRpc]
    private void FinishDrawingClientRpc()
    {
        isDrawing = false;
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void DeleteLineServerRpc()
    {
        // 在服务器上销毁对象
        NetworkObject.Despawn();
    }
    
    public void DeleteLine()
    {
        if (IsOwner)
        {
            DeleteLineServerRpc();
        }
        else
        {
            // 如果不是所有者，请求服务器删除
            DeleteLineServerRpc();
        }
    }
    
    private void UpdateLineRenderer()
    {
        if (lineRenderer == null) return;
        
        lineRenderer.positionCount = linePoints.Count;
        
        if (linePoints.Count > 0)
        {
            lineRenderer.SetPositions(linePoints.ToArray());
        }
        
        UpdateLineAppearance();
    }
    
    private void UpdateLineAppearance()
    {
        if (lineRenderer == null) return;
        
        lineRenderer.startColor = lineColor.Value;
        lineRenderer.endColor = lineColor.Value;
        lineRenderer.startWidth = networkLineWidth.Value;
        lineRenderer.endWidth = networkLineWidth.Value;
    }
    
    private void OnColorChanged(Color oldColor, Color newColor)
    {
        UpdateLineAppearance();
    }
    
    private void OnWidthChanged(float oldWidth, float newWidth)
    {
        UpdateLineAppearance();
    }
    
    // 获取线条的所有点
    public List<Vector3> GetLinePoints()
    {
        return new List<Vector3>(linePoints);
    }
    
    // 检查线条是否为空
    public bool IsEmpty()
    {
        return linePoints.Count < 2;
    }
}