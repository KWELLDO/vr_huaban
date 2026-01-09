using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class XRPlayerController : MonoBehaviour
{
    [Header("XR References")]
    [SerializeField] private XRRig xrRig;
    [SerializeField] private ActionBasedContinuousMoveProvider continuousMoveProvider;
    [SerializeField] private ActionBasedSnapTurnProvider snapTurnProvider;
    [SerializeField] private ActionBasedTeleportationProvider teleportationProvider;
    
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 1.0f;
    [SerializeField] private float turnSpeed = 90.0f;
    [SerializeField] private float teleportMaxDistance = 10.0f;
    
    [Header("Input Actions")]
    [SerializeField] private InputActionReference teleportActionReference;
    [SerializeField] private InputActionReference moveActionReference;
    [SerializeField] private InputActionReference turnActionReference;
    
    private void Start()
    {
        // 初始化XR引用
        if (xrRig == null)
        {
            xrRig = GetComponent<XRRig>();
        }
        
        // 配置移动速度
        if (continuousMoveProvider != null)
        {
            continuousMoveProvider.moveSpeed = moveSpeed;
        }
        
        // 配置旋转速度
        if (snapTurnProvider != null)
        {
            snapTurnProvider.turnAmount = turnSpeed;
        }
        
        // 配置 teleportation
        if (teleportationProvider != null)
        {
            foreach (var source in teleportationProvider.teleportationSources)
            {
                if (source is LineRenderer teleportLine)
                {
                    // 这里可以配置 teleport line 的外观
                }
            }
        }
    }
    
    public void EnableTeleport(bool enable)
    {
        if (teleportationProvider != null)
        {
            teleportationProvider.enabled = enable;
        }
        
        if (teleportActionReference != null)
        {
            if (enable)
            {
                teleportActionReference.action.Enable();
            }
            else
            {
                teleportActionReference.action.Disable();
            }
        }
    }
    
    public void EnableContinuousMove(bool enable)
    {
        if (continuousMoveProvider != null)
        {
            continuousMoveProvider.enabled = enable;
        }
        
        if (moveActionReference != null)
        {
            if (enable)
            {
                moveActionReference.action.Enable();
            }
            else
            {
                moveActionReference.action.Disable();
            }
        }
    }
    
    public void EnableSnapTurn(bool enable)
    {
        if (snapTurnProvider != null)
        {
            snapTurnProvider.enabled = enable;
        }
        
        if (turnActionReference != null)
        {
            if (enable)
            {
                turnActionReference.action.Enable();
            }
            else
            {
                turnActionReference.action.Disable();
            }
        }
    }
    
    // 用于调试和测试
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
        if (continuousMoveProvider != null)
        {
            continuousMoveProvider.moveSpeed = speed;
        }
    }
    
    public void SetTurnSpeed(float speed)
    {
        turnSpeed = speed;
        if (snapTurnProvider != null)
        {
            snapTurnProvider.turnAmount = speed;
        }
    }
}