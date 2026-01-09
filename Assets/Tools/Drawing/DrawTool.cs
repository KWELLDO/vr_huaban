using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;

public class DrawTool : MonoBehaviour
{
    [Header("Drawing Settings")]
    [SerializeField] private float lineWidth = 0.02f;
    [SerializeField] private Color defaultColor = Color.blue;
    [SerializeField] private float drawDistance = 20f;
    [SerializeField] private float pointThreshold = 0.01f;
    
    [Header("References")]
    [SerializeField] private XRRayInteractor rayInteractor;
    [SerializeField] private GameObject networkedLinePrefab;
    [SerializeField] private Transform lineContainer;
    
    private bool isDrawing = false;
    private Color currentColor;
    private List<Vector3> currentLinePoints;
    private GameObject currentLineObject;
    private NetworkedLine currentNetworkedLine;
    
    public enum DrawMode { Draw, Grab }
    private DrawMode currentMode = DrawMode.Draw;
    
    public Color CurrentColor { get { return currentColor; } }
    public DrawMode CurrentMode { get { return currentMode; } }
    
    private void Start()
    {
        currentColor = defaultColor;
        currentLinePoints = new List<Vector3>();
        
        // 确保有一个线条容器
        if (lineContainer == null)
        {
            lineContainer = new GameObject("LineContainer").transform;
            lineContainer.parent = transform;
        }
        
        // 注册输入事件
        if (rayInteractor != null)
        {
            rayInteractor.selectEntered.AddListener(StartDrawing);
            rayInteractor.selectExited.AddListener(StopDrawing);
        }
    }
    
    private void OnDestroy()
    {
        // 取消注册输入事件
        if (rayInteractor != null)
        {
            rayInteractor.selectEntered.RemoveListener(StartDrawing);
            rayInteractor.selectExited.RemoveListener(StopDrawing);
        }
    }
    
    private void Update()
    {
        if (isDrawing && currentMode == DrawMode.Draw)
        {
            UpdateDrawing();
        }
    }
    
    private void StartDrawing(SelectEnterEventArgs args)
    {
        if (currentMode != DrawMode.Draw) return;
        
        isDrawing = true;
        currentLinePoints.Clear();
        
        // 创建新的网络线条对象
        currentLineObject = Instantiate(networkedLinePrefab, lineContainer);
        currentNetworkedLine = currentLineObject.GetComponent<NetworkedLine>();
        
        if (currentNetworkedLine != null)
        {
            currentNetworkedLine.Initialize(currentColor, lineWidth);
        }
        
        Debug.Log("开始绘制");
    }
    
    private void UpdateDrawing()
    {
        if (rayInteractor == null || currentNetworkedLine == null) return;
        
        // 获取射线末端位置
        Vector3 hitPosition;
        if (GetRaycastHitPosition(out hitPosition))
        {
            // 检查是否需要添加新点
            if (currentLinePoints.Count == 0 || 
                Vector3.Distance(currentLinePoints[currentLinePoints.Count - 1], hitPosition) > pointThreshold)
            {
                currentLinePoints.Add(hitPosition);
                currentNetworkedLine.AddPoint(hitPosition);
            }
        }
    }
    
    private void StopDrawing(SelectExitEventArgs args)
    {
        if (currentMode != DrawMode.Draw) return;
        
        isDrawing = false;
        
        if (currentNetworkedLine != null && currentLinePoints.Count > 1)
        {
            // 完成线条绘制
            currentNetworkedLine.FinishDrawing();
            Debug.Log("绘制完成，点数: " + currentLinePoints.Count);
        }
        else if (currentLineObject != null)
        {
            // 线条太短，删除
            Destroy(currentLineObject);
            Debug.Log("线条太短，已删除");
        }
        
        currentLineObject = null;
        currentNetworkedLine = null;
        currentLinePoints.Clear();
    }
    
    private bool GetRaycastHitPosition(out Vector3 hitPosition)
    {
        RaycastHit hit;
        if (rayInteractor.TryGetCurrent3DRaycastHit(out hit))
        {
            hitPosition = hit.point;
            return true;
        }
        
        // 如果没有击中任何物体，使用射线末端位置
        Vector3 rayOrigin = rayInteractor.transform.position;
        Vector3 rayDirection = rayInteractor.transform.forward;
        hitPosition = rayOrigin + rayDirection * drawDistance;
        return true;
    }
    
    public void SetColor(Color color)
    {
        currentColor = color;
        Debug.Log("设置颜色: " + color.ToString());
    }
    
    public void SetDrawMode(DrawMode mode)
    {
        currentMode = mode;
        Debug.Log("切换模式: " + mode.ToString());
        
        // 如果正在绘制，停止绘制
        if (isDrawing)
        {
            StopDrawing(new SelectExitEventArgs());
        }
    }
    
    public void UndoLastLine()
    {
        // 查找最后绘制的线条并删除
        Transform[] allLines = lineContainer.GetComponentsInChildren<Transform>();
        if (allLines.Length > 1)
        {
            GameObject lastLine = allLines[allLines.Length - 1].gameObject;
            if (lastLine.GetComponent<NetworkedLine>() != null)
            {
                lastLine.GetComponent<NetworkedLine>().DeleteLine();
            }
        }
    }
    
    public void ClearAllLines()
    {
        // 删除所有线条
        NetworkedLine[] allNetworkedLines = lineContainer.GetComponentsInChildren<NetworkedLine>();
        foreach (var line in allNetworkedLines)
        {
            line.DeleteLine();
        }
    }
}