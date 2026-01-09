using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class ToolSelectionUI : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] private GameObject toolButtonPrefab;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private float buttonSize = 0.05f;
    [SerializeField] private float buttonSpacing = 0.01f;
    [SerializeField] private Color selectedButtonColor = Color.white;
    [SerializeField] private Color deselectedButtonColor = Color.gray;
    
    [Header("References")]
    [SerializeField] private DrawTool drawTool;
    [SerializeField] private ColorPalette colorPalette;
    
    private enum ToolButtonType { Draw, Grab, Clear }
    private GameObject drawButton;
    private GameObject grabButton;
    private GameObject clearButton;
    private GameObject selectedButton;
    
    private void Start()
    {
        InitializeToolButtons();
    }
    
    private void InitializeToolButtons()
    {
        // 确保有一个按钮容器
        if (buttonContainer == null)
        {
            buttonContainer = new GameObject("ButtonContainer").transform;
            buttonContainer.parent = transform;
        }
        
        // 创建绘制按钮
        drawButton = CreateToolButton("Draw", ToolButtonType.Draw, 0);
        
        // 创建抓取按钮
        grabButton = CreateToolButton("Grab", ToolButtonType.Grab, 1);
        
        // 创建清除按钮
        clearButton = CreateToolButton("Clear", ToolButtonType.Clear, 2);
        
        // 默认选择绘制模式
        SelectToolButton(drawButton);
    }
    
    private GameObject CreateToolButton(string buttonText, ToolButtonType buttonType, int index)
    {
        // 实例化按钮
        GameObject button = Instantiate(toolButtonPrefab, buttonContainer);
        
        // 计算位置
        float y = -(buttonSize + buttonSpacing) * index;
        button.transform.localPosition = new Vector3(0, y, 0);
        
        // 设置大小
        button.transform.localScale = Vector3.one * buttonSize;
        
        // 设置文本
        Text textComponent = button.GetComponentInChildren<Text>();
        if (textComponent != null)
        {
            textComponent.text = buttonText;
        }
        
        // 添加碰撞器和交互
        Collider collider = button.GetComponent<Collider>();
        if (collider == null)
        {
            collider = button.AddComponent<BoxCollider>();
        }
        
        // 添加XR交互
        XRSimpleInteractable interactable = button.GetComponent<XRSimpleInteractable>();
        if (interactable == null)
        {
            interactable = button.AddComponent<XRSimpleInteractable>();
        }
        
        // 添加点击事件
        interactable.selectEntered.AddListener((args) => OnToolButtonSelected(buttonType));
        
        return button;
    }
    
    private void OnToolButtonSelected(ToolButtonType buttonType)
    {
        switch (buttonType)
        {
            case ToolButtonType.Draw:
                SelectToolButton(drawButton);
                SetDrawMode(DrawTool.DrawMode.Draw);
                break;
            case ToolButtonType.Grab:
                SelectToolButton(grabButton);
                SetDrawMode(DrawTool.DrawMode.Grab);
                break;
            case ToolButtonType.Clear:
                ClearAllDrawings();
                break;
        }
    }
    
    private void SelectToolButton(GameObject button)
    {
        // 更新之前选中的按钮
        if (selectedButton != null)
        {
            UpdateButtonAppearance(selectedButton, false);
        }
        
        // 更新当前选中的按钮
        selectedButton = button;
        UpdateButtonAppearance(button, true);
    }
    
    private void UpdateButtonAppearance(GameObject button, bool isSelected)
    {
        Renderer renderer = button.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = isSelected ? selectedButtonColor : deselectedButtonColor;
        }
    }
    
    private void SetDrawMode(DrawTool.DrawMode mode)
    {
        if (drawTool != null)
        {
            drawTool.SetDrawMode(mode);
        }
    }
    
    private void ClearAllDrawings()
    {
        if (drawTool != null)
        {
            drawTool.ClearAllLines();
        }
    }
    
    public void ShowUI()
    {
        gameObject.SetActive(true);
    }
    
    public void HideUI()
    {
        gameObject.SetActive(false);
    }
    
    public void ToggleUI()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }
}