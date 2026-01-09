using UnityEngine;
using UnityEngine.UI;

public class PlayerNameTag : MonoBehaviour
{
    [SerializeField] private Text nameText;
    [SerializeField] private Transform followTransform;
    [SerializeField] private Vector3 offset = new Vector3(0, 0.5f, 0);
    [SerializeField] private bool alwaysFaceCamera = true;
    
    private Camera mainCamera;
    
    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
        }
        
        if (nameText == null)
        {
            nameText = GetComponentInChildren<Text>();
        }
        
        if (followTransform == null)
        {
            followTransform = transform.parent;
        }
    }
    
    private void Update()
    {
        // 跟随目标变换
        if (followTransform != null)
        {
            transform.position = followTransform.position + offset;
        }
        
        // 始终面向相机
        if (alwaysFaceCamera && mainCamera != null)
        {
            transform.LookAt(transform.position + mainCamera.transform.forward);
        }
    }
    
    public void SetName(string name)
    {
        if (nameText != null)
        {
            nameText.text = name;
        }
    }
}