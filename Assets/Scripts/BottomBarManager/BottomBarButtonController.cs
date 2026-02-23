using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections; // Necesario para la corrutina

public class BottomBarButtonController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Image backgroundHighlight;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private GameObject lockOverlay;

    [Header("Lock Feedback")]
    [SerializeField] private GameObject lockMessageObject; // El texto o imagen de "Bloqueado"
    private CanvasGroup lockMessageCanvasGroup; // Para hacer un fade suave

    private BottomButtonData data;
    private BottomBarManager manager;
    private int myIndex;
    private Coroutine lockMessageCoroutine;

    public void Setup(BottomButtonData newData, BottomBarManager newManager, int index)
    {
        data = newData;
        manager = newManager;
        myIndex = index;

        if (iconImage != null) iconImage.sprite = data.icon;
        if (nameText != null) nameText.text = data.buttonName;
        if (lockOverlay != null) lockOverlay.SetActive(data.isLocked);

        // Configurar el mensaje de bloqueo si existe
        if (lockMessageObject != null)
        {
            lockMessageObject.SetActive(false);
            lockMessageCanvasGroup = lockMessageObject.GetComponent<CanvasGroup>();
            if (lockMessageCanvasGroup == null) lockMessageCanvasGroup = lockMessageObject.AddComponent<CanvasGroup>();
        }

        SetSelected(false);
    }

    public void OnButtonClick()
    {
        if (data.isLocked)
        {
            // 1. Efecto de vibración
            transform.DOShakePosition(0.4f, 10f, 10);

            // 2. Mostrar mensaje temporal
            ShowLockMessage();

            // 3. Sonido de error (opcional, ID 4 por ejemplo)
            if (GlobalAudioManager.Instance != null)
                GlobalAudioManager.Instance.PlaySFXByIndex(4);

            return;
        }

        manager.OnButtonSelected(myIndex);
    }

    private void ShowLockMessage()
    {
        if (lockMessageObject == null) return;

        // Si ya había una corrutina corriendo, la paramos para reiniciar el tiempo
        if (lockMessageCoroutine != null) StopCoroutine(lockMessageCoroutine);

        lockMessageCoroutine = StartCoroutine(LockMessageRoutine());
    }

    private IEnumerator LockMessageRoutine()
    {
        lockMessageObject.SetActive(true);
        lockMessageCanvasGroup.alpha = 0;

        // Aparece suavemente
        lockMessageCanvasGroup.DOFade(1f, 0.3f);

        // Espera 3 segundos
        yield return new WaitForSeconds(3f);

        // Desaparece suavemente y se apaga
        lockMessageCanvasGroup.DOFade(0f, 0.5f).OnComplete(() => {
            lockMessageObject.SetActive(false);
        });
    }

    public void SetSelected(bool state)
    {
        if (backgroundHighlight != null) backgroundHighlight.gameObject.SetActive(state);
        if (nameText != null) nameText.gameObject.SetActive(state);

        float targetScale = state ? 1.1f : 1.0f;
        transform.DOScale(targetScale, 0.2f);
    }
}