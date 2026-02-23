using UnityEngine;
using System.Collections.Generic;

public class GlobalAudioManager : MonoBehaviour
{
    public static GlobalAudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Library")]
    public List<AudioClip> sfxLibrary = new List<AudioClip>();
    public List<AudioClip> musicLibrary = new List<AudioClip>();

    private void Awake()
    {
        // Persistencia entre escenas
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Método para botones: Eliges el ID en el Inspector
    public void PlaySFXByIndex(int index)
    {
        if (index >= 0 && index < sfxLibrary.Count)
        {
            sfxSource.PlayOneShot(sfxLibrary[index]);
        }
        else
        {
            Debug.LogWarning("Audio index out of range in SFX Library!");
        }
    }

    // Método para cambiar música (ID 0 para Escena 1, ID 1 para Escena 2)
    public void PlayMusicByIndex(int index)
    {
        if (index >= 0 && index < musicLibrary.Count)
        {
            if (musicSource.clip == musicLibrary[index]) return; // Ya está sonando

            musicSource.clip = musicLibrary[index];
            musicSource.loop = true;
            musicSource.Play();
        }
    }
}