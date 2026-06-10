using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    // 对外公开输入值
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool RunHeld { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool LockPressed { get; private set; }
    public bool CrouchPressed { get; private set; }
    public bool AttackPressed { get; private set; }

    public MovementHistory MovementHistory { get; private set; }
    public MoveIntentResolver MoveIntentResolver { get; private set; }
    public InputBuffer InputBuffer { get; private set; }

    [Header("鼠标灵敏度")]
    public float mouseSensitivity = 100f;

    // 输入动作资产
    private PlayerInputActions _inputActions;
    private CharacterMotor _motor;

    private void Awake()
    {
        // 初始化输入系统
        _inputActions = new PlayerInputActions();
        
        // 获取组件
        _motor = GetComponent<CharacterMotor>();
        MovementHistory = GetComponent<MovementHistory>();
        MoveIntentResolver = GetComponent<MoveIntentResolver>();
        InputBuffer = GetComponent<InputBuffer>();
    }

    /// <summary>
    /// 每帧调用，读取所有输入
    /// </summary>
    public void Tick()
    {
        ReadMovement();
        ReadActions();
        UpdateResolvers();
    }

    /// <summary>
    /// 读取移动、视角、奔跑输入
    /// </summary>
    private void ReadMovement()
    {
        // 移动输入 WASD
        MoveInput = _inputActions.Player.Move.ReadValue<Vector2>();
        
        // 视角输入 鼠标
        LookInput = _inputActions.Player.Look.ReadValue<Vector2>() * mouseSensitivity;
        
        // 奔跑 LeftShift
        RunHeld = _inputActions.Player.Run.IsPressed();
    }

    /// <summary>
    /// 读取跳跃、锁定、下蹲输入
    /// </summary>
    private void ReadActions()
    {
        // 跳跃 空格键（按下瞬间）
        JumpPressed = _inputActions.Player.Jump.WasPressedThisFrame();
        
        // 按下跳跃时加入输入缓冲
        if (JumpPressed)
        {
            InputBuffer.AddInput(BufferedInputType.Jump);
        }

        // 锁定 鼠标中键（按下瞬间）
        LockPressed = _inputActions.Player.Lock.WasPressedThisFrame();
        
        // 下蹲 Ctrl键（按下瞬间）
        CrouchPressed = _inputActions.Player.Crouch.WasPressedThisFrame();

        // 攻击键
        AttackPressed = _inputActions.Player.Attack.WasPressedThisFrame();

        if (AttackPressed)
            InputBuffer.AddInput(BufferedInputType.Attack);
    }

    /// <summary>
    /// 更新移动解析器与历史记录
    /// </summary>
    private void UpdateResolvers()
    {
        Vector3 moveDirection = _motor.CalculateMoveDirection();

        MovementHistory.UpdateInput(MoveInput, moveDirection);
        MoveIntentResolver.Tick(MoveInput);
    }

    #region 输入系统启用/禁用
    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }
    #endregion
}