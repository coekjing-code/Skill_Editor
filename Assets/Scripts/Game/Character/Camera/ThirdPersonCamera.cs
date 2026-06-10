using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("跟随目标")]
    [SerializeField] private Transform target;

    [Header("相机节点")]
    [SerializeField] private Transform cameraPivot; // 相机俯仰节点

    [Header("相机控制")]
    [SerializeField] private float mouseSensitivity = 2f; // 鼠标灵敏度
    [SerializeField] private float verticalClamp = 80f; // 垂直视角限制（防止翻转）

    // 旋转值缓存
    private float _yaw; // 水平旋转（左右）
    private float _pitch; // 垂直旋转（上下）

    private void Start()
    {
        // 隐藏并锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 初始化相机旋转
        if (target != null)
        {
            _yaw = target.eulerAngles.y;
            _pitch = 0f;
        }
    }

    private void Update()
    {
        CameraRotation();
    }

    private void LateUpdate()
    {
        FollowTarget();
    }

    /// <summary>
    /// 精准相机旋转（无平滑插值）
    /// </summary>
    private void CameraRotation()
    {
        // 获取鼠标输入
        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        // 精准计算旋转值
        _yaw += mouseX * mouseSensitivity;
        _pitch -= mouseY * mouseSensitivity;

        // 限制垂直旋转角度（防止相机翻转）
        _pitch = Mathf.Clamp(_pitch, -verticalClamp, verticalClamp);

        // 应用旋转：Root控制水平，Pivot控制垂直
        transform.rotation = Quaternion.Euler(0, _yaw, 0);
        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0, 0);
    }

    /// <summary>
    /// 精准跟随目标（无平滑插值）
    /// </summary>
    private void FollowTarget()
    {
        if (target == null) return;
        
        // 相机根节点直接瞬移到目标位置，无任何平滑
        transform.position = target.position;
    }
}