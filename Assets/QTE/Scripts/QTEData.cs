using UnityEngine;

[CreateAssetMenu(menuName = "QTE Data", fileName = "NewQTEData")]
public class QTEData : ScriptableObject
{
    public int keybindIndex;
    public Sprite sprite;
    public AnimatorOverrideController animOverride;
}