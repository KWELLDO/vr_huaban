using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ColorPalette : MonoBehaviour
{
    [Header("Color Settings")]
    [SerializeField] private Color[] presetColors = new Color[]
    {
        Color.red,
        Color.green,
        Color.blue,
        Color.yellow,
        Color.cyan,
        Color.magenta,
        Color.white,
        Color.black
    };
    
    [Header("UI Settings")]
    [SerializeField] private GameObject colorSwatchPrefab;
    [SerializeField] private Transform swatchContainer;
    [SerializeField] private float swatchSize = 0.05f;
    [SerializeField] private float swatchSpacing = 0.01f;
    [SerializeField] private Color selectedOutlineColor = Color.white;
    [SerializeField] private float selectedOutlineWidth = 0.01f;
    
    [Header("References")]
    [SerializeField] private DrawTool drawTool;
    
    private List<GameObject> colorSwatches = new List<GameObject>();
    private GameObject selectedSwatch;
    private Color currentSelectedColor;
    
    public delegate void ColorChangedHandler(Color newColor);
    public event ColorChangedHandler OnColorChanged;
    
    private void Start()
    {
        InitializeColorPalette();
    }
    
    private void InitializeColorPalette()
    {
        // 确保有一个容器
        if (swatchContainer == null)
        {
            swatchContainer = new GameObject("SwatchContainer").transform;
            swatchContainer.parent = transform;
        }
        
        // 创建颜色样本
        for (int i = 0; i < presetColors.Length; i++)
        {
            CreateColorSwatch(presetColors[i], i);
        }
        
        // 默认选择第一个颜色
        if (colorSwatches.Count > 0)
        {
            SelectColorSwatch(colorSwatches[0]);
        }
    }
    
    private void CreateColorSwatch(Color color, int index)
    {
        // 实例化颜色样本
        GameObject swatch = Instantiate(colorSwatchPrefab, swatchContainer);
        colorSwatches.Add(swatch);
        
        // 计算位置
        float x = (swatchSize + swatchSpacing) * (index % 4);
        float y = -(swatchSize + swatchSpacing) * (index / 4);
        swatch.transform.localPosition = new Vector3(x, y, 0);
        
        // 设置大小
        swatch.transform.localScale = Vector3.one * swatchSize;
        
        // 设置颜色
        Renderer renderer = swatch.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }
        
        // 添加碰撞器和交互
        Collider collider = swatch.GetComponent<Collider>();
        if (collider == null)
        {
            collider = swatch.AddComponent<BoxCollider>();
        }
        
        // 添加XR交互
        XRSimpleInteractable interactable = swatch.GetComponent<XRSimpleInteractable>();
        if (interactable == null)
        {
            interactable = swatch.AddComponent<XRSimpleInteractable>();
        }
        
        // 保存颜色到游戏对象
        swatch.GetComponent<XRSimpleInteractable>().selectEntered.AddListener((args) => SelectColorSwatch(swatch));
        
        // 添加选中效果
        swatch.AddComponent<LineRenderer>();
        UpdateSwatchSelection(swatch, false);
    }
    
    private void SelectColorSwatch(GameObject swatch)
    {
        // 更新之前选中的样本
        if (selectedSwatch != null)
        {
            UpdateSwatchSelection(selectedSwatch, false);
        }
        
        // 更新当前选中的样本
        selectedSwatch = swatch;
        UpdateSwatchSelection(swatch, true);
        
        // 获取选中的颜色
        Renderer renderer = swatch.GetComponent<Renderer>();
        if (renderer != null)
        {
            currentSelectedColor = renderer.material.color;
            
            // 通知DrawTool颜色变化
            if (drawTool != null)
            {
                drawTool.SetColor(currentSelectedColor);
            }
            
            // 触发事件
            OnColorChanged?.Invoke(currentSelectedColor);
            
            Debug.Log("选中颜色: " + currentSelectedColor.ToString());
        }
    }
    
    private void UpdateSwatchSelection(GameObject swatch, bool isSelected)
    {
        LineRenderer outline = swatch.GetComponent<LineRenderer>();
        if (outline != null)
        {
            if (isSelected)
            {
                // 显示选中轮廓
                outline.startWidth = selectedOutlineWidth;
                outline.endWidth = selectedOutlineWidth;
                outline.material.color = selectedOutlineColor;
                outline.positionCount = 4;
                
                float halfSize = swatchSize / 2f;
                Vector3[] corners = new Vector3[4];
                corners[0] = new Vector3(-halfSize, halfSize, 0);
                corners[1] = new Vector3(halfSize, halfSize, 0);
                corners[2] = new Vector3(halfSize, -halfSize, 0);
                corners[3] = new Vector3(-halfSize, -halfSize, 0);
                
                outline.SetPositions(corners);
                outline.loop = true;
            }
            else
            {
                // 隐藏选中轮廓
                outline.positionCount = 0;
            }
        }
    }
    
    public Color GetCurrentSelectedColor()
    {
        return currentSelectedColor;
    }
    
    public void SetSelectedColor(Color color)
    {
        // 查找匹配的颜色样本
        foreach (GameObject swatch in colorSwatches)
        {
            Renderer renderer = swatch.GetComponent<Renderer>();
            if (renderer != null && renderer.material.color == color)
            {
                SelectColorSwatch(swatch);
                break;
            }
        }
    }
    
    public void AddCustomColor(Color color)
    {
        // 扩展预设颜色数组
        Color[] newColors = new Color[presetColors.Length + 1];
        presetColors.CopyTo(newColors, 0);
        newColors[presetColors.Length] = color;
        presetColors = newColors;
        
        // 创建新的颜色样本
        CreateColorSwatch(color, presetColors.Length - 1);
    }
}