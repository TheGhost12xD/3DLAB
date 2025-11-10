//frab+
//este se le pone al electrodo

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ElectrodeInteraction : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private PhMeterUIController uiController;

    [Header("Valores de pH y Temperatura")]
    public float pH_Agua = 7.0f;
    public float pH_Acido = 2.0f;
    public float pH_Base = 12.0f;
    public float temperatura = 25.0f;

    private void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        uiController = FindObjectOfType<PhMeterUIController>();
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    /// <summary>
    /// Cuando el electrodo es tomado por el usuario
    /// </summary>
    private void OnGrab(SelectEnterEventArgs args)
    {
        if (uiController != null)
        {
            uiController.RemoveProtective();
        }
    }

    /// <summary>
    /// Cuando el electrodo se suelta
    /// </summary>
    private void OnRelease(SelectExitEventArgs args)
    {
        if (uiController != null)
        {
            uiController.ResetProtective();
        }
    }

    /// <summary>
    /// Detecta cuando el electrodo entra en contacto con una sustancia
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (uiController == null || !uiController.IsProtectiveRemoved())
            return;

        float phValue = 0f;

        if (other.CompareTag("pHAgua"))
        {
            phValue = pH_Agua;
        }
        else if (other.CompareTag("pHAcido"))
        {
            phValue = pH_Acido;
        }
        else if (other.CompareTag("pHBase"))
        {
            phValue = pH_Base;
        }
        else
        {
            return;
        }

        // Añadir variación decimal aleatoria (realismo)
        phValue += Random.Range(-0.25f, 0.25f);
        phValue = Mathf.Round(phValue * 100f) / 100f;

        float temperaturaValue = temperatura + Random.Range(-0.5f, 0.5f);
        temperaturaValue = Mathf.Round(temperaturaValue * 100f) / 100f;

        uiController.UpdateReadings(phValue, temperaturaValue);
    }
}