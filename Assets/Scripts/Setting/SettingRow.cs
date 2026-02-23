using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingRow : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Toggle toggle;

    private SettingData _data;

    public void Setup(SettingData data)
    {
        _data = data;
        titleText.text = data.settingName;
        iconImage.sprite = data.icon;

        // Cargar el valor guardado o el valor por defecto
        bool savedValue = PlayerPrefs.GetInt(data.prefsKey, data.defaultValue ? 1 : 0) == 1;
        toggle.isOn = savedValue;

        // Escuchar cambios
        toggle.onValueChanged.AddListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool value)
    {
        PlayerPrefs.SetInt(_data.prefsKey, value ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log($"{_data.settingName} guardado como: {value}");
    }
}