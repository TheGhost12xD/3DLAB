//frab+
//esta se le pone al canvas de la interfaz

using UnityEngine;
using TMPro;

public class PhMeterUIController : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_Text texto_pH;
    public TMP_Text texto_temp;
    public TMP_Text texto_mjs;

    private bool protectiveRemoved = false;

    private void Start()
    {
        texto_pH.text = "--";
        texto_temp.text = "-- °C";
        texto_mjs.text = "Remove protective";
    }

    public void RemoveProtective()
    {
        protectiveRemoved = true;
        texto_mjs.text = "Cal due";
    }

    public void ResetProtective()
    {
        protectiveRemoved = false;
        texto_pH.text = "--";
        texto_temp.text = "-- °C";
        texto_mjs.text = "Remove protective";
    }

    // Nuevo método para acceder al estado desde otro script
    public bool IsProtectiveRemoved()
    {
        return protectiveRemoved;
    }

    // Nuevo método para actualizar lecturas desde el electrodo
    public void UpdateReadings(float ph, float temp)
    {
        texto_pH.text = ph.ToString("F2");
        texto_temp.text = temp.ToString("F1") + " °C";
        texto_mjs.text = "Cal due";
    }
}