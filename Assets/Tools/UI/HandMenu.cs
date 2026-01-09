using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HandMenu : MonoBehaviour
{
    [Header("Menu Settings")]
    [SerializeField] private float menuDistance = 0.2f;
    [SerializeField] private float menuWidth = 0.2f;
    [SerializeField] private float menuHeight = 0.3f;
    [SerializeField] private Color menuBackgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    
    [Header("References")]
    [SerializeField] private Transform handTransform;
    [SerializeField] private ToolSelectionUI toolSelectionUI;
    [SerializeField] private ColorPalette colorPalette;
    [SerializeField] private InputActionReference toggleMenuActionReference;
    
    private bool isMenuOpen = false;
    private GameObject menuBackground;
    private Canvas menuCanvas;
    
    private void Start()
    {
        InitializeMenu();
        
        // 注册菜单切换事件
        if (toggleMenuActionReference != null)
        {
            toggleMenuActionReference.action.performed += ToggleMenu;
        }
        
        // 默认隐藏菜单
        HideMenu();
    }
    
    private void OnDestroy()
    {
        // 取消注册菜单切换事件
        if (toggleMenuActionReference != null)
        {
            toggleMenuActionReference.action.performed -= ToggleMenu;
        }
    }
    
    private void InitializeMenu()
    {
        // 创建菜单背景
        menuBackground = new GameObject("MenuBackground");
        menuBackground.transform.parent = transform;
        menuBackground.transform.localPosition = new Vector3(0, 0, menuDistance);
        menuBackground.transform.localRotation = Quaternion.identity;
        
        // 添加背景面板
        MeshFilter meshFilter = menuBackground.AddComponent<MeshFilter>();
        meshFilter.mesh = CreateMenuBackgroundMesh();
        
        MeshRenderer meshRenderer = menuBackground.AddComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        meshRenderer.material.color = menuBackgroundColor;
        
        // 添加Canvas
        menuCanvas = gameObject.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.WorldSpace;
        menuCanvas.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        menuCanvas.transform.localPosition = new Vector3(0, 0, menuDistance);
        
        // 配置Canvas大小
        RectTransform canvasRect = menuCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(menuWidth * 100, menuHeight * 100);
        
        // 确保工具选择UI和颜色选择UI是菜单的子物体
        if (toolSelectionUI != null)
        {
            toolSelectionUI.transform.parent = menuCanvas.transform;
            toolSelectionUI.transform.localPosition = new Vector3(-menuWidth * 50 / 2 + 0.1f, 0, 0);
            toolSelectionUI.transform.localRotation = Quaternion.identity;
            toolSelectionUI.transform.localScale = Vector3.one;
        }
        
        if (colorPalette != null)
        {
            colorPalette.transform.parent = menuCanvas.transform;
            colorPalette.transform.localPosition = new Vector3(menuWidth * 50 / 2 - 0.1f, 0, 0);
            colorPalette.transform.localRotation = Quaternion.identity;
            colorPalette.transform.localScale = Vector3.one;
        }
    }
    
    private Mesh CreateMenuBackgroundMesh()
    {
        Mesh mesh = new Mesh();
        
        // 创建顶点
        Vector3[] vertices = new Vector3[4];
        vertices[0] = new Vector3(-menuWidth / 2, -menuHeight / 2, 0);
        vertices[1] = new Vector3(menuWidth / 2, -menuHeight / 2, 0);
        vertices[2] = new Vector3(menuWidth / 2, menuHeight / 2, 0);
        vertices[3] = new Vector3(-menuWidth / 2, menuHeight / 2, 0);
        
        // 创建三角形
        int[] triangles = new int[6];
        triangles[0] = 0;
        triangles[1] = 1;
        triangles[2] = 2;
        triangles[3] = 0;
        triangles[4] = 2;
        triangles[5] = 3;
        
        // 创建UV
        Vector2[] uv = new Vector2[4];
        uv[0] = new Vector2(0, 0);
        uv[1] = new Vector2(1, 0);
        uv[2] = new Vector2(1, 1);
        uv[3] = new Vector2(0, 1);
        
        // 赋值给网格
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;
        mesh.RecalculateNormals();
        
        return mesh;
    }
    
    private void Update()
    {
        // 确保菜单始终面向玩家
        if (isMenuOpen && handTransform != null)
        {
            // 计算菜单位置
            transform.position = handTransform.position;
            
            // 计算菜单旋转（面向玩家）
            Transform cameraTransform = Camera.main.transform;
            if (cameraTransform != null)
            {
                Vector3 directionToCamera = cameraTransform.position - transform.position;
                directionToCamera.y = 0; // 仅在水平面上旋转
                transform.rotation = Quaternion.LookRotation(directionToCamera);
            }
        }
    }
    
    private void ToggleMenu(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (isMenuOpen)
        {
            HideMenu();
        }
        else
        {
            ShowMenu();
        }
    }
    
    public void ShowMenu()
    {
        isMenuOpen = true;
        
        // 显示菜单背景
        if (menuBackground != null)
        {
            menuBackground.SetActive(true);
        }
        
        // 显示UI组件
        if (toolSelectionUI != null)
        {
            toolSelectionUI.ShowUI();
        }
        
        if (colorPalette != null)
        {
            colorPalette.gameObject.SetActive(true);
        }
        
        Debug.Log("菜单已打开");
    }
    
    public void HideMenu()
    {
        isMenuOpen = false;
        
        // 隐藏菜单背景
        if (menuBackground != null)
        {
            menuBackground.SetActive(false);
        }
        
        // 隐藏UI组件
        if (toolSelectionUI != null)
        {
            toolSelectionUI.HideUI();
        }
        
        if (colorPalette != null)
        {
            colorPalette.gameObject.SetActive(false);
        }
        
        Debug.Log("菜单已关闭");
    }
    
    public bool IsMenuOpen()
    {
        return isMenuOpen;
    }
}