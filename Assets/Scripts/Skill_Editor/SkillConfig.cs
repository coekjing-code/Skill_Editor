using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Skill_New", menuName = "Skill/新版技能配置")]
public class SkillConfig : ScriptableObject
{
    [Header("技能总时长")]
    public float skillTotalTime = 2f;

    [Header("时间轴事件列表")]
    public List<TimelineTrackEvent> allEvents = new List<TimelineTrackEvent>();
}