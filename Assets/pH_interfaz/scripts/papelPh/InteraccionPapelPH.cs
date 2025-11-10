using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PhPaperInteraction : MonoBehaviour
{
    [Header("Referencia UI")]
    public PhPaperUIController uiController;

    [Header("Colores por sustancia (temporal)")]
    public Color[] aguaColors = { Color.blue, Color.cyan, Color.green, Color.yellow };
    public Color[] acidoColors = { Color.red, Color.magenta, Color.yellow, Color.green };
    public Color[] baseColors = { Color.green, Color.yellow, Color.cyan, Color.blue };

    private bool hasMeasured = false;
    private XRGrabInteractable grab;

    private void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();

        // Asegurarse de que la UI esté oculta al inicio
        if (uiController != null)
        {
            uiController.HideUI();
        }
    }

    private void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (uiController != null)
        {
            uiController.ShowUI();
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (uiController != null)
        {
            uiController.HideUI();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasMeasured) return;

        if (other.CompareTag("pHAgua"))
        {
            uiController.SetColors(aguaColors);
            hasMeasured = true;
        }
        else if (other.CompareTag("pHAcido"))
        {
            uiController.SetColors(acidoColors);
            hasMeasured = true;
        }
        else if (other.CompareTag("pHBase"))
        {
            uiController.SetColors(baseColors);
            hasMeasured = true;
        }
    }
}