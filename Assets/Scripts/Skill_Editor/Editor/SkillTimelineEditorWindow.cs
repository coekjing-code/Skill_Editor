using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SkillTimelineEditorWindow : EditorWindow
{
    #region 基础配置
    private SkillConfig _curSkillConfig;
    private GameObject _previewTarget;

    private const float TrackHeight = 30f;
    private const float TimePixelScale = 130f;
    private const float LeftOffset = 140f;
    private Vector2 _scrollPos;
    private float _totalTime => _curSkillConfig ? _curSkillConfig.skillTotalTime : 3f;

    private readonly string[] _trackTitle =
    {
        "动画轨道",
        "音频轨道",
        "特效轨道",
        "碰撞盒轨道",
        "攻击事件轨道"
    };
    #endregion

    #region 拖拽&选中
    private TimelineTrackEvent _selectEvent;
    private bool _isDragItem;
    private bool _isDragEdge;
    private TimelineTrackEvent _dragEvt;
    private float _dragStartMouseX;
    private float _dragStartTime;
    private float _dragStartDur;
    #endregion

    [MenuItem("Skill Editor/技能时间轴编辑器")]
    public static void OpenEditor()
    {
        GetWindow<SkillTimelineEditorWindow>("CJ_SkillEditor");
    }

    private void OnGUI()
    {
        DrawHeader();
        if (_curSkillConfig == null)
        {
            EditorGUILayout.HelpBox("请先赋值 新版技能配置 SkillConfig", MessageType.Warning);
            return;
        }

        DrawPreviewBar();
        DrawOperateBtnRow();

        _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
        DrawTimeScaleLine();
        DrawAllTracks();
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();
        DrawEventList();
        EditorGUILayout.Space();
        DrawSelectEventDetail();

        ProcessDragLogic();
        ProcessEditorPreview();
        CheckDragDropAssets();
    }

    #region 顶部头部
    private void DrawHeader()
    {
        EditorGUILayout.BeginHorizontal();
        _curSkillConfig = EditorGUILayout.ObjectField("技能配置", _curSkillConfig, typeof(SkillConfig), false) as SkillConfig;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        _previewTarget = EditorGUILayout.ObjectField("预览绑定角色", _previewTarget, typeof(GameObject), true) as GameObject;
        EditorGUILayout.EndHorizontal();
    }

    private void DrawPreviewBar()
    {
        EditorGUILayout.BeginHorizontal("Box");
        if (GUILayout.Button("播放预览", GUILayout.Width(90)))
        {
            EditorSkillPreview.StartPreview(_curSkillConfig, _previewTarget);
        }
        if (GUILayout.Button("暂停预览", GUILayout.Width(90)))
        {
            EditorSkillPreview.PausePreview();
        }
        if (GUILayout.Button("重置预览", GUILayout.Width(90)))
        {
            EditorSkillPreview.StopPreview();
        }
        EditorGUILayout.LabelField($"预览时间：{EditorSkillPreview.CurTime:F2}s", EditorStyles.miniLabel);
        EditorGUILayout.EndHorizontal();
    }

    private void DrawOperateBtnRow()
    {
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("清空所有事件", GUILayout.Width(120)))
        {
            if (EditorUtility.DisplayDialog("确认", "确定清空所有轨道事件？", "确定", "取消"))
            {
                _curSkillConfig.allEvents.Clear();
                _selectEvent = null;
                EditorUtility.SetDirty(_curSkillConfig);
            }
        }
        if (GUILayout.Button("保存配置", GUILayout.Width(120)))
        {
            // 点保存时 → 同步特效Transform到配置
            var updatedEvt = EditorSkillPreview.SaveEffectTransformToConfig();

            // 如果当前正好选中了这个事件，手动刷新选中引用
            if (updatedEvt != null && _selectEvent == updatedEvt)
            {
                // 强制刷新面板显示
                _selectEvent = null;
                _selectEvent = updatedEvt;
            }

            AssetDatabase.SaveAssets();
            EditorUtility.SetDirty(_curSkillConfig);

            Repaint(); // <--- 加这一行！刷新界面！
        }
        EditorGUILayout.EndHorizontal();
    }
    #endregion

    #region 时间刻度 & 轨道绘制
    // 新增字段，保存轨道区域底部Y值
    private float _trackAreaBottom;
    private void DrawTimeScaleLine()
    {
        Rect rect = EditorGUILayout.GetControlRect(false, 26);
        Rect scaleRect = new Rect(rect.x + LeftOffset, rect.y, rect.width - LeftOffset, rect.height);

        

        Handles.color = Color.gray;
        for (float t = 0; t <= _totalTime; t += 0.5f)
        {
            float x = scaleRect.x + t * TimePixelScale;
            // 刻度线只画在 scaleRect 内，不会超出
            Handles.DrawLine(new Vector2(x, scaleRect.y), new Vector2(x, scaleRect.y + 10));
            GUI.Label(new Rect(x - 12, scaleRect.y + 12, 35, 14), t.ToString("F1"));
        }

        // 游标用实心矩形绘制，避免双影
        float cursorX = scaleRect.x + EditorSkillPreview.CurTime * TimePixelScale;
        float lineWidth = 2f;
        EditorGUI.DrawRect(new Rect(cursorX - lineWidth/2, scaleRect.y, lineWidth, _trackAreaBottom - scaleRect.y), Color.red);

        if (Event.current.type == EventType.MouseDown && scaleRect.Contains(Event.current.mousePosition))
        {
            float clickT = (Event.current.mousePosition.x - scaleRect.x) / TimePixelScale;
            EditorSkillPreview.SetTime(Mathf.Clamp(clickT, 0, _totalTime));
            Event.current.Use();
        }
    }

    private void DrawAllTracks()
    {
        // 记录轨道区域的上下边界，给游标使用
        float trackAreaTop = 0;
        float trackAreaBottom = 0;

        // 去掉所有额外的 GUILayout.Space，让轨道紧凑排列
        for (int i = 0; i < 5; i++)
        {
            SkillTrackType type = (SkillTrackType)i;

            // 1. 合并轨道名和轨道线，统一高度为 TrackHeight
            Rect trackRect = EditorGUILayout.GetControlRect(false, TrackHeight);
            Rect labelRect = new Rect(trackRect.x, trackRect.y, 120, trackRect.height);
            Rect trackDrawRect = new Rect(trackRect.x + LeftOffset, trackRect.y, trackRect.width - LeftOffset * 1.1f, trackRect.height);

            // 2. 轨道名垂直居中，和轨道线对齐
            GUI.Label(new Rect(labelRect.x + 8, labelRect.y + 8, 110, trackRect.height), _trackTitle[i], EditorStyles.boldLabel);

            // 3. 轨道背景绘制
            Color bg = i % 2 == 0 ? new Color(0.12f, 0.12f, 0.12f) : new Color(0.15f, 0.15f, 0.15f);
            EditorGUI.DrawRect(trackDrawRect, bg);

            // 4. 绘制轨道事件
            DrawTrackEvents(trackDrawRect, type);

            // 记录轨道区域边界
            if (i == 4) 
            {
                trackAreaTop = trackDrawRect.y;
                trackAreaBottom = trackAreaTop;
            }
        }

        // 保存给游标使用
        _trackAreaBottom = trackAreaBottom;
        
        // 分隔线，消除空白
        EditorGUILayout.Space(5);
        EditorGUI.DrawRect(EditorGUILayout.GetControlRect(false, 1), new Color(0.3f, 0.3f, 0.3f));
        EditorGUILayout.Space(5);
    }

    private void DrawTrackEvents(Rect trackRect, SkillTrackType trackType)
    {
        foreach (var evt in _curSkillConfig.allEvents)
        {
            if (evt.trackType != trackType) continue;

            float x = trackRect.x + evt.triggerTime * TimePixelScale;
            float width;

            if (IsCanDragDuration(trackType))
            {
                width = Mathf.Max(evt.duration * TimePixelScale, 10f);
            }
            else
            {
                float clipLength = 0.5f;
                if (trackType == SkillTrackType.Animation && evt.animClip != null)
                    clipLength = evt.animClip.length;
                else if (trackType == SkillTrackType.Audio && evt.audioClip != null)
                    clipLength = evt.audioClip.length;

                width = Mathf.Max(clipLength * TimePixelScale, 10f);
            }

            // 事件矩形上下留3像素边距，避免贴顶贴底
            Rect itemRect = new Rect(x, trackRect.y, width, TrackHeight);

            Color col = GetTrackColor(trackType);
            col.a = _selectEvent == evt ? 1f : 0.65f;
            EditorGUI.DrawRect(itemRect, col);

            string showName = GetEventShowName(evt);
            // 事件文字垂直居中
            GUI.Label(new Rect(itemRect.x + 4, itemRect.y + 4, 120, 18), showName, EditorStyles.miniLabel);

            if (IsCanDragDuration(trackType))
            {
                Rect edgeRect = new Rect(itemRect.xMax - 5, itemRect.y, 5, itemRect.height);
                EditorGUI.DrawRect(edgeRect, new Color(1, 1, 1, 0.25f));
                ProcessItemMouseDown(itemRect, edgeRect, evt);
            }
            else
            {
                if (Event.current.type == EventType.MouseDown && itemRect.Contains(Event.current.mousePosition))
                {
                    _selectEvent = evt;
                    _isDragItem = true;
                    _dragEvt = evt;
                    _dragStartMouseX = Event.current.mousePosition.x;
                    _dragStartTime = evt.triggerTime;
                    Event.current.Use();
                }
            }
        }
    }

    private void ProcessItemMouseDown(Rect itemRect, Rect edgeRect, TimelineTrackEvent evt)
    {
        if (Event.current.type != EventType.MouseDown) return;

        if (edgeRect.Contains(Event.current.mousePosition))
        {
            _isDragEdge = true;
            _dragEvt = evt;
            _dragStartMouseX = Event.current.mousePosition.x;
            _dragStartDur = evt.duration;
            _selectEvent = evt;
            Event.current.Use();
        }
        else if (itemRect.Contains(Event.current.mousePosition))
        {
            _isDragItem = true;
            _dragEvt = evt;
            _dragStartMouseX = Event.current.mousePosition.x;
            _dragStartTime = evt.triggerTime;
            _selectEvent = evt;
            Event.current.Use();
        }
    }
    #endregion

    #region 拖拽逻辑
    private void ProcessDragLogic()
    {
        if (Event.current.type == EventType.MouseDrag)
        {
            if (_isDragItem && _dragEvt != null)
            {
                float dx = Event.current.mousePosition.x - _dragStartMouseX;
                float newT = _dragStartTime + dx / TimePixelScale;
                newT = Mathf.Clamp(newT, 0, _totalTime);
                _dragEvt.triggerTime = newT;
                Repaint();
                EditorUtility.SetDirty(_curSkillConfig);
            }

            if (_isDragEdge && _dragEvt != null)
            {
                float dx = Event.current.mousePosition.x - _dragStartMouseX;
                float newDur = _dragStartDur + dx / TimePixelScale;
                newDur = Mathf.Clamp(newDur, 0.1f, _totalTime - _dragEvt.triggerTime);
                _dragEvt.duration = newDur;
                Repaint();
                EditorUtility.SetDirty(_curSkillConfig);
            }
        }

        if (Event.current.type == EventType.MouseUp)
        {
            _isDragItem = false;
            _isDragEdge = false;
            _dragEvt = null;
        }
    }
    #endregion

    #region 拖拽资源自动创建事件
    private void CheckDragDropAssets()
    {
        var evt = Event.current;
        if (evt.type == EventType.DragUpdated)
        {
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            evt.Use();
        }
        if (evt.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();
            foreach (var obj in DragAndDrop.objectReferences)
            {
                AutoCreateEventByDragAsset(obj);
            }
            evt.Use();
        }
    }

    private void AutoCreateEventByDragAsset(Object asset)
    {
        TimelineTrackEvent newEvt = new TimelineTrackEvent();
        newEvt.triggerTime = EditorSkillPreview.CurTime;
        newEvt.duration = 0.1f;

        if (asset is AnimationClip clip)
        {
            newEvt.trackType = SkillTrackType.Animation;
            newEvt.animClip = clip;
            newEvt.animSpeed = 1f;
        }
        else if (asset is AudioClip audioClip)
        {
            newEvt.trackType = SkillTrackType.Audio;
            newEvt.audioClip = audioClip;
            newEvt.audioVolume = 1f;
        }
        else if (asset is GameObject go && PrefabUtility.GetPrefabAssetType(go) != PrefabAssetType.NotAPrefab)
        {
            newEvt.trackType = SkillTrackType.Effect;
            newEvt.effectPrefab = go;
            newEvt.effectOffset = Vector3.zero;
        }
        else if (asset is GameObject sceneObj)
        {
            newEvt.trackType = SkillTrackType.HitBox;
            newEvt.hitBoxOwner = sceneObj;
            newEvt.colliderIndex = 0;
            newEvt.isHurt = true;
        }
        else
        {
            return;
        }

        _curSkillConfig.allEvents.Add(newEvt);
        _selectEvent = newEvt;
        EditorUtility.SetDirty(_curSkillConfig);
        Repaint();
    }
    #endregion

    #region 辅助工具
    private bool IsCanDragDuration(SkillTrackType type)
    {
        return type is SkillTrackType.HitBox or SkillTrackType.AttackEvent;
    }

    private Color GetTrackColor(SkillTrackType type)
    {
        return type switch
        {
            SkillTrackType.Animation => new Color(0.2f, 0.6f, 0.9f),
            SkillTrackType.Audio => new Color(0.9f, 0.7f, 0.2f),
            SkillTrackType.Effect => new Color(0.9f, 0.3f, 0.6f),
            SkillTrackType.HitBox => new Color(0.3f, 0.9f, 0.4f),
            SkillTrackType.AttackEvent => new Color(0.9f, 0.4f, 0.2f),
            _ => Color.gray
        };
    }

    private string GetEventShowName(TimelineTrackEvent evt)
    {
        return evt.trackType switch
        {
            SkillTrackType.Animation => evt.animClip ? evt.animClip.name : "未赋值动画",
            SkillTrackType.Audio => evt.audioClip ? evt.audioClip.name : "未赋值音频",
            SkillTrackType.Effect => evt.effectPrefab ? evt.effectPrefab.name : "未赋值特效",
            SkillTrackType.HitBox => evt.hitBoxOwner ? evt.hitBoxOwner.name : "未赋值碰撞体",
            SkillTrackType.AttackEvent => "攻击回调事件",
            _ => "未知"
        };
    }
    #endregion

    #region 事件列表 & 详情面板
    private void DrawEventList()
    {
        EditorGUILayout.LabelField("事件列表管理", EditorStyles.boldLabel);
        for (int i = 0; i < _curSkillConfig.allEvents.Count; i++)
        {
            var e = _curSkillConfig.allEvents[i];
            EditorGUILayout.BeginHorizontal("Box");

            GUI.enabled = false;
            EditorGUILayout.EnumPopup(e.trackType, GUILayout.Width(100));
            GUI.enabled = true;

            e.triggerTime = EditorGUILayout.FloatField("触发时间", e.triggerTime, GUILayout.Width(220));

            if (IsCanDragDuration(e.trackType))
                e.duration = EditorGUILayout.FloatField("持续时长", e.duration, GUILayout.Width(220));

            if (GUILayout.Button("删除", GUILayout.Width(60)))
            {
                if (_selectEvent == e) _selectEvent = null;
                _curSkillConfig.allEvents.RemoveAt(i);
                i--;
                EditorUtility.SetDirty(_curSkillConfig);
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private void DrawSelectEventDetail()
    {
        if (_selectEvent == null)
        {
            EditorGUILayout.HelpBox("请选中一个轨道事件进行参数编辑", MessageType.Info);
            return;
        }

        EditorGUILayout.BeginVertical("Box");
        EditorGUILayout.LabelField("事件详细配置", EditorStyles.boldLabel);

        GUI.enabled = false;
        EditorGUILayout.EnumPopup("事件类型", _selectEvent.trackType);
        GUI.enabled = true;

        switch (_selectEvent.trackType)
        {
            case SkillTrackType.Animation:
                _selectEvent.animClip = (AnimationClip)EditorGUILayout.ObjectField("动画剪辑", _selectEvent.animClip, typeof(AnimationClip), false);
                _selectEvent.animSpeed = EditorGUILayout.FloatField("播放速度", _selectEvent.animSpeed);
                _selectEvent.fadeIn = EditorGUILayout.FloatField("淡入时间", _selectEvent.fadeIn);
                _selectEvent.fadeOut = EditorGUILayout.FloatField("淡出回Idle", _selectEvent.fadeOut);
                break;

            case SkillTrackType.Audio:
                _selectEvent.audioClip = (AudioClip)EditorGUILayout.ObjectField("音频文件", _selectEvent.audioClip, typeof(AudioClip), false);
                _selectEvent.audioVolume = EditorGUILayout.Slider("音量", _selectEvent.audioVolume, 0f, 1f);
                break;

            case SkillTrackType.Effect:
                _selectEvent.effectPrefab = (GameObject)EditorGUILayout.ObjectField("特效预制体", _selectEvent.effectPrefab, typeof(GameObject), false);

                // -------------------------- 加这里 ---------------------------
                using (var check = new EditorGUI.ChangeCheckScope())
                {
                    _selectEvent.followTarget = (Transform)EditorGUILayout.ObjectField(
                        "跟随目标 (拖骨骼)", 
                        _selectEvent.followTarget, 
                        typeof(Transform), 
                        true
                    );

                    if (check.changed && _selectEvent.followTarget != null)
                    {
                        _selectEvent.followPath = GetTransformPath(_previewTarget?.transform, _selectEvent.followTarget);
                        EditorUtility.SetDirty(_curSkillConfig);
                    }
                }

                EditorGUILayout.LabelField("自动路径: " + _selectEvent.followPath);
                // --------------------------------------------------------------

                _selectEvent.effectOffset = EditorGUILayout.Vector3Field("位置偏移", _selectEvent.effectOffset);
                _selectEvent.effectRotation = EditorGUILayout.Vector3Field("旋转偏移", _selectEvent.effectRotation);
                break;

            case SkillTrackType.HitBox:
                _selectEvent.hitBoxOwner = (GameObject)EditorGUILayout.ObjectField("碰撞所属物体", _selectEvent.hitBoxOwner, typeof(GameObject), true);
                _selectEvent.colliderIndex = EditorGUILayout.IntField("子碰撞盒索引", _selectEvent.colliderIndex);
                _selectEvent.isHurt = EditorGUILayout.Toggle("开启伤害判定(红色)", _selectEvent.isHurt);
                break;

            case SkillTrackType.AttackEvent:
                EditorGUILayout.HelpBox("攻击事件请在运行时绑定UnityEvent，编辑器预览暂不执行", MessageType.Info);
                break;
        }
        EditorGUILayout.EndVertical();
        EditorUtility.SetDirty(_curSkillConfig);
    }
    #endregion

    #region 编辑器预览驱动
    private void ProcessEditorPreview()
    {
        if (EditorSkillPreview.IsPlaying)
        {
            EditorSkillPreview.Step();
            Repaint();
            SceneView.RepaintAll();
        }
    }
    #endregion

    /// <summary>
    /// 自动计算子物体相对于根物体的路径（手敲路径的噩梦彻底结束）
    /// </summary>
    private string GetTransformPath(Transform root, Transform target)
    {
        if (target == null || root == null) return string.Empty;
        if (target == root) return string.Empty;

        string path = target.name;
        Transform parent = target.parent;

        while (parent != null && parent != root)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }

        return path;
    }
}