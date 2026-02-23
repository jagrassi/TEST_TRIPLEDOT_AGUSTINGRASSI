using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;

public class UITransitionManager : MonoBehaviour
{
    [Header("Transition Settings")]
    [SerializeField] private int targetSceneBuildIndex = 0;
    [SerializeField] private float fadeOutDuration = 0.5f;

    [Header("Currency Configuration")]
    [SerializeField] private bool useCurrencyEffect = true;
    [SerializeField] private CurrencyCollector currencyCollector;
    [SerializeField] private RectTransform claimButtonTransform;
    [SerializeField] private float timeBetweenSounds = 0.1f;

    [Header("Final Transition Audio")]
    [Tooltip("El sonido que suena justo antes de cambiar la escena (ej: un Whoosh o Fanfarria)")]
    [SerializeField] private int finalTransitionSfxIndex = 2;

    [Header("UI References")]
    [SerializeField] private CanvasGroup mainPopupGroup;

    private bool isPlayingCoinSounds = false;

    /// <summary>
    /// Ahora pasamos el coinSfxIndex como parámetro desde el OnClick del Inspector
    /// </summary>
    public void ExecuteTransition(int coinSfxIndex)
    {
        // 1. Bloquear botón
        if (claimButtonTransform != null)
        {
            Button btn = claimButtonTransform.GetComponent<Button>();
            if (btn != null) btn.interactable = false;
        }

        // 2. Lógica de flujo
        if (useCurrencyEffect && currencyCollector != null)
        {
            isPlayingCoinSounds = true;
            StartCoroutine(PlayCoinSoundRoutine(coinSfxIndex)); // Pasamos el ID a la corrutina

            currencyCollector.Collect(claimButtonTransform.position, () => {
                isPlayingCoinSounds = false;
                DoFadeOutAndLoad();
            });
        }
        else
        {
            DoFadeOutAndLoad();
        }
    }

    private IEnumerator PlayCoinSoundRoutine(int sfxID)
    {
        while (isPlayingCoinSounds)
        {
            if (GlobalAudioManager.Instance != null)
                GlobalAudioManager.Instance.PlaySFXByIndex(sfxID);

            yield return new WaitForSeconds(timeBetweenSounds);
        }
    }

    private void DoFadeOutAndLoad()
    {
        // Reproducir sonido final de transición antes de irnos
        if (GlobalAudioManager.Instance != null)
            GlobalAudioManager.Instance.PlaySFXByIndex(finalTransitionSfxIndex);

        if (mainPopupGroup != null)
        {
            mainPopupGroup.DOFade(0, fadeOutDuration).OnComplete(() => {
                SceneManager.LoadScene(targetSceneBuildIndex);
            });
        }
        else
        {
            SceneManager.LoadScene(targetSceneBuildIndex);
        }
    }
}