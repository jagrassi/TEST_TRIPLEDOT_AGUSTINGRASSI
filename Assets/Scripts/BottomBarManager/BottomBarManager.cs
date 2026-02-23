using UnityEngine;
using System.Collections.Generic;

public class BottomBarManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private List<BottomButtonData> buttonsToCreate;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private Transform container;

    [Header("Initialization")]
    [Tooltip("¿Qué botón aparecerá seleccionado al abrir el juego?")]
    [SerializeField] private int defaultSelectedIndex = 0;

    private List<BottomBarButtonController> spawnedButtons = new List<BottomBarButtonController>();

    void Start()
    {
        InitializeBar();
    }

    private void InitializeBar()
    {
        // 1. Validaciones
        if (container == null || buttonPrefab == null)
        {
            Debug.LogError("Faltan referencias en el BottomBarManager.");
            return;
        }

        // 2. Limpieza (Forma segura para asegurar que no queden restos)
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        // 3. Creación masiva
        spawnedButtons.Clear();

        for (int i = 0; i < buttonsToCreate.Count; i++)
        {
            if (buttonsToCreate[i] == null) continue;

            GameObject go = Instantiate(buttonPrefab, container);
            // Aseguramos que el nombre en la jerarquía sea claro
            go.name = "Button_" + buttonsToCreate[i].buttonName;

            BottomBarButtonController ctrl = go.GetComponent<BottomBarButtonController>();

            if (ctrl != null)
            {
                ctrl.Setup(buttonsToCreate[i], this, i);
                spawnedButtons.Add(ctrl);
            }
        }

        // 4. Seleccionar el botón por defecto después de un breve momento
        // para que las animaciones de DOTween tengan tiempo de inicializarse
        if (spawnedButtons.Count > 0)
        {
            OnButtonSelected(defaultSelectedIndex);
        }
    }

    public void OnButtonSelected(int index)
    {
        // Evitamos errores si el índice está fuera de rango
        if (index < 0 || index >= spawnedButtons.Count) return;

        for (int i = 0; i < spawnedButtons.Count; i++)
        {
            spawnedButtons[i].SetSelected(i == index);
        }

        // Sonido
        if (GlobalAudioManager.Instance != null)
        {
            // Usamos el ID de sonido que viene en el ScriptableObject de ese botón
            GlobalAudioManager.Instance.PlaySFXByIndex(buttonsToCreate[index].sfxIndex);
        }
    }
}