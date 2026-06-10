using UnityEngine;
using UnityEngine.Events;

// 轨道类型（请在选中类型后，只填写对应分组的字段）
public enum SkillTrackType
{
    Animation,    // 动画（瞬时）
    Audio,        // 音频（瞬时）
    Effect,       // 特效（瞬时）
    HitBox,       // 碰撞盒（持续）
    AttackEvent   // 攻击事件（持续）
}

[System.Serializable]
public class TimelineTrackEvent
{
    [Header("===== 基础信息（必须）=====")]
    public SkillTrackType trackType; // 选择类型后，只需要填写对应分组内容
    public float triggerTime;        // 触发时间（仅在编辑器轨道拖动修改）
    public float duration;           // 持续时长（仅碰撞盒/事件有效）

    // -----------------------------------------------------------------------------------
    [Header("===== 动画类型专用（选 Animation 才填）=====")]
    public AnimationClip animClip;   // 动画剪辑
    public float animSpeed = 1;      // 播放速度
    public float fadeIn = 0.15f;     // 动画淡入时间
    public float fadeOut = 0.15f;    // 回到Idle的淡出时间

    // -----------------------------------------------------------------------------------
    [Header("===== 音频类型专用（选 Audio 才填）=====")]
    public AudioClip audioClip;      // 音频文件
    public float audioVolume = 1;    // 音量

    // -----------------------------------------------------------------------------------
    [Header("===== 特效类型专用（选 Effect 才填）=====")]
    public GameObject effectPrefab;  // 特效预制体
    public Vector3 effectOffset;     // 生成偏移
    public Vector3 effectRotation;   // 旋转偏移
    public Transform followTarget;   // 【新增】拖入目标点
    public string followPath;        // 跟随骨骼路径

    // -----------------------------------------------------------------------------------
    [Header("===== 碰撞盒类型专用（选 HitBox 才填）=====")]
    public GameObject hitBoxOwner;   // 碰撞体所在物体
    public int colliderIndex;        // 子碰撞体索引
    public bool isHurt;              // 是否为伤害判定（红色）

    // -----------------------------------------------------------------------------------
    [Header("===== 攻击事件专用（选 AttackEvent 才填）=====")]
    public UnityEvent attackEvent;   // 触发回调事件
}