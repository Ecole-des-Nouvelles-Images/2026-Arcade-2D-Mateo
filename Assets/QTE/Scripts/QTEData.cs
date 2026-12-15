using UnityEngine;

[CreateAssetMenu(menuName = "QTE Data", fileName = "NewQTEData")]
public class QTEData : ScriptableObject
{
    public int keybindIndex;
    public AnimatorOverrideController keyboardAnimOverride;
    public AnimatorOverrideController controllerAnimOverride;
}