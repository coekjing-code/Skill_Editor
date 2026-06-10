using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimationTagController
    : MonoBehaviour
{
    private readonly HashSet<AnimationTag>
        activeTags = new();

    public bool HasTag(AnimationTag tag)
    {
        return activeTags.Contains(tag);
    }

    public void SetTag(AnimationTag tag)
    {
        activeTags.Add(tag);
    }

    public void ClearTag(AnimationTag tag)
    {
        activeTags.Remove(tag);
    }
}