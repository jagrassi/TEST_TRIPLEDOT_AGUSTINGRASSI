using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening; // Asumiendo que usas DOTween para suavidad

public class FishEyeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private LayoutElement layoutElement;

    [Header("Settings")]
    [SerializeField] private float normalWidth = 150f;
    [SerializeField] private float expandedWidth = 300f;
    [SerializeField] private float duration = 0.3f;

    void Awake()
    {
        layoutElement = GetComponent<LayoutElement>();
        layoutElement.preferredWidth = normalWidth;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Al crecer el Preferred Width, el Layout Group empuja a los vecinos
        DOTween.To(() => layoutElement.preferredWidth, x => layoutElement.preferredWidth = x, expandedWidth, duration)
               .SetEase(Ease.OutBack);

        // También puedes animar la escala visual si quieres que sobresalga hacia arriba
        transform.DOScale(1.2f, duration);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DOTween.To(() => layoutElement.preferredWidth, x => layoutElement.preferredWidth = x, normalWidth, duration)
               .SetEase(Ease.OutQuad);

        transform.DOScale(1.0f, duration);
    }
}