using UnityEngine;

[CreateAssetMenu(fileName = "NewButtonData", menuName = "UI/Bottom Bar Button Data")]
public class BottomButtonData : ScriptableObject
{
    public string buttonName;
    public Sprite icon;
    public bool isLocked;
    public int sfxIndex = 0; // ID del sonido en tu GlobalAudioManager
}