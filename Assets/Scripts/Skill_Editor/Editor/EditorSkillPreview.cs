using UnityEditor;
using UnityEngine;

public static class EditorSkillPreview
{
    public static float CurTime { get; private set; }
    public static bool IsPlaying { get; private set; }

    private static SkillConfig _previewConfig;
    private static GameObject _previewTarget;
    private static float _totalTime;

    private static double _lastTime;
    private static bool _firedPreviewFlag;

    // 保存预览初始根节点快照，用来固定RootMotion基准
    private static Vector3 _originPos;
    private static Quaternion _originRot;

    public static void StartPreview(SkillConfig cfg, GameObject target)
    {
        _previewConfig = cfg;
        _previewTarget = target;
        _totalTime = cfg.skillTotalTime;
        CurTime = 0f;
        IsPlaying = true;
        _firedPreviewFlag = false;
        _lastTime = EditorApplication.timeSinceStartup;

        // 记录初始快照
        _originPos = _previewTarget.transform.position;
        _originRot = _previewTarget.transform.rotation;


        var anim = _previewTarget.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.enabled = false;
            anim.enabled = true;
            anim.applyRootMotion = true;
            anim.Update(0);
        }
    }

    public static void PausePreview()
    {
        IsPlaying = false;
    }

    public static void StopPreview()
    {
        IsPlaying = false;
        CurTime = 0f;
        _firedPreviewFlag = false;

        // 停止预览强制回到初始位置，彻底清掉RootMotion偏移
        if (_previewTarget != null)
        {
            _previewTarget.transform.position = _originPos;
            _previewTarget.transform.rotation = _originRot;
        }

        var anim = _previewTarget.GetComponentInChildren<Animator>();

        if (!anim) anim = _previewTarget.GetComponent<Animator>();
        if (anim != null)
        {
            anim.CrossFade("Idle", 0.15f);
            anim.Update(0.1f);
        }

        // 特效销毁
        if (_previewEffectInstance != null)
        {
            GameObject.DestroyImmediate(_previewEffectInstance);
            _previewEffectInstance = null;
        }
    }

    // ====================== 只有这里改动：拖动游标预览 ======================
    public static void SetTime(float t)
    {
        CurTime = Mathf.Clamp(t, 0, _totalTime);
        _firedPreviewFlag = false;

        // 【新增：拖动时间轴时，直接刷新动画到对应姿势】
        RefreshPreviewPoseByCurTime();
        UpdateEffectPreview(); 
    }

    public static void Step()
    {
        if (!IsPlaying) return;

        double now = EditorApplication.timeSinceStartup;
        float delta = (float)(now - _lastTime);
        _lastTime = now;

        CurTime += delta;

        if (CurTime >= _totalTime)
        {
            CurTime = _totalTime;
            IsPlaying = false;
            StopPreview();
        }

        RunPreviewEvent(delta);
        UpdateEffectPreview(); 
    }


    private static void RunPreviewEvent(float deltaTime)
    {
        if (_previewConfig == null || _previewTarget == null) return;

        Animator animator = _previewTarget.GetComponentInChildren<Animator>();
        if (animator == null) return;

        animator.Update(deltaTime);

        // 【修复关键】播放时禁止自动回原位
        animator.applyRootMotion = true;

        foreach (var e in _previewConfig.allEvents)
        {
            if (e.trackType != SkillTrackType.Animation) continue;
            if (e.animClip == null) continue;

            if (CurTime >= e.triggerTime && !_firedPreviewFlag)
            {
                _firedPreviewFlag = true;

                animator.StopPlayback();
                animator.StartPlayback();

                animator.CrossFade(e.animClip.name, e.fadeIn);
                animator.speed = e.animSpeed;

                animator.Update(0.01f);
            }
        }
    }

    // ====================== 新增：拖动时间轴时刷新姿势 ======================
    private static void RefreshPreviewPoseByCurTime()
    {
        if (_previewTarget == null || _previewConfig == null) return;

        // 关键：每次刷新姿势 先强制回归初始基准，防止偏移累加乱飘
        _previewTarget.transform.position = _originPos;
        _previewTarget.transform.rotation = _originRot;

        Animator anim = _previewTarget.GetComponentInChildren<Animator>();
        if (anim == null) return;

        // 找到当前时间应该显示的动画
        TimelineTrackEvent targetEvent = null;
        foreach (var e in _previewConfig.allEvents)
        {
            if (e.trackType != SkillTrackType.Animation || e.animClip == null) continue;
            if (CurTime >= e.triggerTime) targetEvent = e;
        }

        if (targetEvent != null)
        {
            // 👇 这一行是修复重点！分子分母反过来
            float normalizedTime = CurTime / targetEvent.animClip.length;

            // 限制在 0~1 之间，防止越界
            normalizedTime = Mathf.Clamp01(normalizedTime);

            // 直接跳帧、不播放、静止显示
            anim.Play(targetEvent.animClip.name, -1, normalizedTime);
            anim.speed = 0;
            anim.Update(0.01f);
        }
        else
        {
            anim.CrossFade("Idle", 0f);
            anim.speed = 0;
            anim.Update(0.01f);
        }
    }

    private static void ClearPreviewEffect()
    {
        if (_previewEffectInstance != null)
        {
            GameObject.DestroyImmediate(_previewEffectInstance);
            _previewEffectInstance = null;
        }
    }

    // ====================== 【核心】实时绘制特效预览 ======================
    public static GameObject _previewEffectInstance;

    private static void UpdateEffectPreview()
    {
        if (_previewTarget == null || _previewConfig == null) return;

        // 先销毁旧预览特效
        ClearPreviewEffect();

        // 找到当前时间应该显示的特效
        foreach (var e in _previewConfig.allEvents)
        {
            if (e.trackType != SkillTrackType.Effect) continue;
            if (e.effectPrefab == null) continue;
            if (CurTime < e.triggerTime) continue;

            Transform followTrans = null;
            bool useLocal = false;

            // 有路径 → 使用本地坐标
            // 优先用 followTarget，没有再用路径
            if (e.followTarget != null)
            {
                followTrans = e.followTarget;
                useLocal = true;
            }
            else if (!string.IsNullOrEmpty(e.followPath))
            {
                followTrans = _previewTarget.transform.Find(e.followPath);
                if (followTrans != null) useLocal = true;
            }

            if (followTrans == null)
            {
                followTrans = _previewTarget.transform;
                useLocal = false;
            }

            // 创建预览特效
            _previewEffectInstance = GameObject.Instantiate(e.effectPrefab);
            _previewEffectInstance.hideFlags = HideFlags.DontSave;

            if (useLocal)
            {
                // 有父物体 → 本地偏移
                _previewEffectInstance.transform.SetParent(followTrans, false);
                _previewEffectInstance.transform.localPosition = e.effectOffset;
                _previewEffectInstance.transform.localRotation = Quaternion.Euler(e.effectRotation);
            }
            else
            {
                // 无父物体 → 世界偏移
                _previewEffectInstance.transform.position = e.effectOffset;
                _previewEffectInstance.transform.rotation = Quaternion.Euler(e.effectRotation);
            }
        }
    }

    // ====================== 【保存时同步特效Transform到配置】 ======================
    public static TimelineTrackEvent SaveEffectTransformToConfig()
    {
        if (_previewEffectInstance == null || _previewConfig == null || _previewTarget == null)
            return null;

        // 找到当前预览的特效事件
        TimelineTrackEvent targetEvent = null;
        foreach (var e in _previewConfig.allEvents)
        {
            if (e.trackType != SkillTrackType.Effect) continue;
            if (e.effectPrefab == null) continue;
            if (CurTime >= e.triggerTime)
            {
                targetEvent = e;
            }
        }

        if (targetEvent == null) return null;

        // 自动判断本地/世界坐标
        bool isLocal = _previewEffectInstance.transform.parent != null;
        if (isLocal)
        {
            targetEvent.effectOffset = _previewEffectInstance.transform.localPosition;
            targetEvent.effectRotation = _previewEffectInstance.transform.localEulerAngles;
        }
        else
        {
            targetEvent.effectOffset = _previewEffectInstance.transform.position;
            targetEvent.effectRotation = _previewEffectInstance.transform.eulerAngles;
        }

        EditorUtility.SetDirty(_previewConfig);
        Debug.Log("✅ 特效Transform已保存到技能配置");

        return targetEvent;
    }
}