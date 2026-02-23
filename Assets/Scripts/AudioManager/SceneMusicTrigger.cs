using UnityEngine;

public class SceneMusicTrigger : MonoBehaviour
{
    public int musicIndexToPlay;

    void Start()
    {
        // Se ejecuta al cargar la escena
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.PlayMusicByIndex(musicIndexToPlay);
        }
    }
}