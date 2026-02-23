using UnityEngine;
using System;
using System.Collections;
using DG.Tweening;

public class CurrencyCollector : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int amountOfCoins = 10;
    [SerializeField] private float spreadRadius = 150f;
    [SerializeField] private float travelDuration = 0.8f;

    [Header("References")]
    [SerializeField] private RectTransform targetCounter;
    [SerializeField] private Transform spawnParent;

    public void Collect(Vector3 spawnPosition, Action onComplete = null)
    {
        int coinsReachedTarget = 0;

        for (int i = 0; i < amountOfCoins; i++)
        {
            float delay = i * 0.05f;

            // Instanciar
            GameObject coin = Instantiate(coinPrefab, spawnParent);
            coin.transform.position = spawnPosition;
            coin.transform.localScale = Vector3.zero;

            // Secuencia de cada moneda
            Sequence s = DOTween.Sequence();

            // A) Aparecer y explotar hacia afuera
            Vector3 scatterPos = spawnPosition + (Vector3)UnityEngine.Random.insideUnitCircle * spreadRadius;
            s.Append(coin.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack));
            s.Join(coin.transform.DOMove(scatterPos, 0.3f).SetEase(Ease.OutQuad));
            s.PrependInterval(delay);

            // B) Volar al contador
            s.Append(coin.transform.DOMove(targetCounter.position, travelDuration).SetEase(Ease.InBack));

            // C) Al llegar al contador
            s.OnComplete(() => {
                targetCounter.DOPunchScale(new Vector3(0.15f, 0.15f, 0.15f), 0.2f, 5);
                Destroy(coin);

                coinsReachedTarget++;
                if (coinsReachedTarget >= amountOfCoins)
                {
                    // ¡Avisamos que terminó la última!
                    onComplete?.Invoke();
                }
            });
        }
    }
}