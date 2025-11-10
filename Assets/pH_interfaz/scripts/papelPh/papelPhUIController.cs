using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PhPaperUIController : MonoBehaviour
{
    [Header("Paneles de color")]
    public Image[] colorPanels; // Asigna los 4 paneles en el inspector

    private bool hasMeasured = false;

    private void Start()
    {
        // Guardar colores iniciales de los paneles tal como están en el inspector
        // (esto permite que el efecto parta desde esos colores)
    }

    public void SetColors(Color[] newColors)
    {
        if (hasMeasured) return; // si ya midió, no cambia más

        StartCoroutine(TransitionColors(newColors, 2f)); // transición de 2 segundos
        hasMeasured = true;
    }

    private IEnumerator TransitionColors(Color[] targetColors, float duration)
    {
        // Colores iniciales actuales
        Color[] initialColors = new Color[colorPanels.Length];
        for (int i = 0; i < colorPanels.Length; i++)
        {
            initialColors[i] = colorPanels[i].color;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float tSmooth = Mathf.SmoothStep(0, 1, t);

            for (int i = 0; i < colorPanels.Length && i < targetColors.Length; i++)
            {
                colorPanels[i].color = Color.Lerp(initialColors[i], targetColors[i], tSmooth);
            }

            yield return null;
        }

        // Asegurar que al final estén exactamente en el color objetivo
        for (int i = 0; i < colorPanels.Length && i < targetColors.Length; i++)
        {
            colorPanels[i].color = targetColors[i];
        }
    }

    public void ShowUI()
    {
        gameObject.SetActive(true);
    }

    public void HideUI()
    {
        gameObject.SetActive(false);
    }
}