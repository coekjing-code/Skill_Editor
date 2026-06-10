using UnityEngine;

[CreateAssetMenu(fileName = "ComboData", menuName = "Combat/Combo Data")]
public class ComboData : ScriptableObject
{
    public ComboStep[] steps;
}