using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private GameObject settingsPrefab;
    private GameObject _activeSettings;

    void Awake() => Instance = this;

    public void OpenSettings()
    {
        if (_activeSettings == null)
        {
            _activeSettings = Instantiate(settingsPrefab, transform); 
        }
        else
        {
            _activeSettings.SetActive(true);
        }

        
    }
}