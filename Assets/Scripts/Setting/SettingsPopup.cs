using UnityEngine;

public class SettingsPopup : MonoBehaviour
{
    
    

    public void Close(int closeSfxIndex)
    {
       
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.PlaySFXByIndex(closeSfxIndex);
        }

        Destroy(gameObject);
    }
}