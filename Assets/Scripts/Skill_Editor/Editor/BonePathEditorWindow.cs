using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class BonePathEditorWindow : EditorWindow
{
    // 拖拽目标骨骼
    public Transform dragBoneTarget;
    // 生成的路径点
    public List<Vector3> pathPoints = new List<Vector3>();
    
    // 根节点关键字（匹配到就停止向上回溯）
    public string rootKeyWord = "Root";
    // 是否反转路径（根→末端）
    public bool reversePath = true;

    [MenuItem("工具/骨骼路径生成器")]
    static void OpenWindow()
    {
        BonePathEditorWindow win = GetWindow<BonePathEditorWindow>("骨骼路径工具");
        win.minSize = new Vector2(300, 400);
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        
        // 拖拽骨骼对象
        dragBoneTarget = EditorGUILayout.ObjectField(
            "拖入目标骨骼", dragBoneTarget, typeof(Transform), true) as Transform;

        GUILayout.Space(5);
        rootKeyWord = EditorGUILayout.TextField("根节点匹配关键词", rootKeyWord);
        reversePath = EditorGUILayout.Toggle("自动反转路径(根→末端)", reversePath);

        GUILayout.Space(10);
        if (GUILayout.Button("自动生成骨骼路径", GUILayout.Height(35)))
        {
            AutoGenerateBonePath();
        }

        GUILayout.Space(5);
        EditorGUILayout.LabelField($"路径点数量：{pathPoints.Count}", EditorStyles.boldLabel);

        GUILayout.Space(10);
        if (GUILayout.Button("清空路径"))
        {
            pathPoints.Clear();
        }
    }

    /// <summary>
    /// 从拖拽的骨骼向上回溯自动生成路径
    /// </summary>
    void AutoGenerateBonePath()
    {
        if (dragBoneTarget == null)
        {
            EditorUtility.DisplayDialog("提示", "请先拖入目标骨骼物体", "确定");
            return;
        }

        pathPoints.Clear();
        Transform cur = dragBoneTarget;

        // 向上遍历父节点
        while (cur != null)
        {
            pathPoints.Add(cur.position);
            
            // 匹配到根节点就终止
            if (cur.name.Contains(rootKeyWord))
                break;

            cur = cur.parent;
        }

        // 反转：变成 根 -> 身体 -> 手臂 -> 手
        if (reversePath && pathPoints.Count > 1)
        {
            pathPoints.Reverse();
        }

        EditorUtility.DisplayDialog("完成", $"路径生成成功，共 {pathPoints.Count} 个点", "确定");
        SceneView.RepaintAll();
    }

    // Scene 视图绘制路径
    private void OnSceneGUI()
    {
        if (pathPoints == null || pathPoints.Count < 2) return;

        Handles.color = Color.cyan;
        for (int i = 0; i < pathPoints.Count - 1; i++)
        {
            Vector3 p1 = pathPoints[i];
            Vector3 p2 = pathPoints[i + 1];
            Handles.DrawLine(p1, p2, 2f);
            
            // 绘制路径点小球
            Handles.SphereHandleCap(0, p1, Quaternion.identity, 0.05f, EventType.Repaint);
        }
        // 最后一个点
        Handles.SphereHandleCap(0, pathPoints[pathPoints.Count - 1], Quaternion.identity, 0.05f, EventType.Repaint);
    }
}