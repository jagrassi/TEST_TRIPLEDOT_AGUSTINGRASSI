using UnityEngine;
using System.Collections.Generic;

public class SettingsPopupLoader : MonoBehaviour
{
    [SerializeField] private SettingRow rowPrefab;    // El prefab de la fila
    [SerializeField] private Transform container;      // El objeto con Vertical Layout Group
    [SerializeField] private List<SettingData> settingsList; // Arrastra aquí tus Scriptable Objects

    void Start()
    {
        // Limpiar contenedor por si hay basura de diseño
        foreach (Transform child in container) Destroy(child.gameObject);

        // Generar filas
        foreach (var data in settingsList)
        {
            SettingRow newRow = Instantiate(rowPrefab, container);
            newRow.Setup(data);
        }
    }
}