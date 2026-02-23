using UnityEngine;

[CreateAssetMenu(fileName = "NewSetting", menuName = "UI/Settings/Setting Item")]
public class SettingData : ScriptableObject
{
    public string settingName;      // Ej: "Music", "SFX", "Notifications"
    public Sprite icon;            // El icono de la izquierda
    public bool defaultValue;      // ¿Encendido o apagado por defecto?
    public string prefsKey;        // La clave para guardar en PlayerPrefs (ej: "music_enabled")
}