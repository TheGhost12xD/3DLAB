//frab+

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json; // Asegúrate de tener Newtonsoft.Json instalado

public class EvaluationUIController : MonoBehaviour
{
    [Header("Referencias UI")]
    public TextMeshProUGUI preguntaTexto;
    public List<Button> botonesOpciones; // Deben ser 4 botones
    public TextMeshProUGUI botonSiguienteTexto;
    public GameObject panelEvaluacion; // Panel raíz de la interfaz

    [Header("Colores de botones")]
    public Color colorNormal = new Color32(117, 28, 219, 255);      // #751CDB
    public Color colorSeleccionado = new Color32(78, 0, 65, 255);    // #4E0041

    private Evaluacion evaluacion;
    private int indicePreguntaActual = 0;
    private Dictionary<int, string> respuestasUsuario = new Dictionary<int, string>();

    void Start()
    {
        CargarJSONHardcodeado();
        MostrarPreguntaActual();
    }

    void CargarJSONHardcodeado()
    {
        string json = @"
        {
            ""idEvaluacion"": 1,
            ""preguntas"": [
                {
                    ""idPregunta"": 4,
                    ""enunciado"": ""El metal sodio reacciona con agua para dar hidróxido de sodio e hidrógeno gas:  2 Na(s) + 2H2O(l) → 2NaOH(ac) + H2(g). Si 10,0 g de sodio reaccionan con 8,75 g de agua: ¿Cuál es el reactivo limitante? Masas Molares (g/mol): Na = 23,0; H = 1,0; O = 16,0."",
                    ""opciones"": {
                        ""a"": ""NaOH."",
                        ""b"": ""H2O."",
                        ""c"": ""Na."",
                        ""d"": ""H2.""
                    }
                },
                {
                    ""idPregunta"": 5,
                    ""enunciado"": ""¿Cuántos moles de oxígeno (O₂) se necesitan para quemar completamente 2 moles de etano (C₂H₆)? Ecuación balanceada: 2 C₂H₆ + 7 O₂ → 4 CO₂ + 6 H₂O."",
                    ""opciones"": {
                        ""a"": ""3,5 mol."",
                        ""b"": ""5 mol."",
                        ""c"": ""7 mol."",
                        ""d"": ""14 mol.""
                    }
                },
                {
                    ""idPregunta"": 6,
                    ""enunciado"": ""¿Cuál es la masa de agua (H₂O) producida al reaccionar completamente 4 gramos de hidrógeno (H₂) con oxígeno (O₂)? Ecuación balanceada: 2 H₂ + O₂ → 2 H₂O. (Masa molar H₂ = 2 g/mol, H₂O = 18 g/mol)."",
                    ""opciones"": {
                        ""a"": ""18 g."",
                        ""b"": ""36 g."",
                        ""c"": ""72 g."",
                        ""d"": ""9 g.""
                    }
                }
            ]
        }";

        evaluacion = JsonConvert.DeserializeObject<Evaluacion>(json);
    }

    void MostrarPreguntaActual()
    {
        Pregunta p = evaluacion.preguntas[indicePreguntaActual];
        preguntaTexto.text = p.enunciado;

        List<string> claves = new List<string> { "a", "b", "c", "d" };

        for (int i = 0; i < botonesOpciones.Count; i++)
        {
            if (i < claves.Count)
            {
                string clave = claves[i];
                string valor = p.opciones[clave];

                botonesOpciones[i].gameObject.SetActive(true);
                botonesOpciones[i].GetComponentInChildren<TextMeshProUGUI>().text = valor;

                // Limpiar listeners previos
                botonesOpciones[i].onClick.RemoveAllListeners();

                int preguntaID = p.idPregunta;
                botonesOpciones[i].onClick.AddListener(() => SeleccionarOpcion(preguntaID, clave));

                // Resaltar si ya estaba seleccionado
                if (respuestasUsuario.ContainsKey(preguntaID) && respuestasUsuario[preguntaID] == clave)
                    botonesOpciones[i].GetComponent<Image>().color = colorSeleccionado;
                else
                    botonesOpciones[i].GetComponent<Image>().color = colorNormal;
            }
            else
            {
                botonesOpciones[i].gameObject.SetActive(false);
            }
        }

        botonSiguienteTexto.text = (indicePreguntaActual == evaluacion.preguntas.Count - 1) ? "Finalizar" : "Siguiente";
    }

    void SeleccionarOpcion(int idPregunta, string opcionSeleccionada)
    {
        respuestasUsuario[idPregunta] = opcionSeleccionada;
        Debug.Log($"Pregunta {idPregunta} → Opción seleccionada: {opcionSeleccionada}");

        // Actualizar colores de todos los botones de esta pregunta
        List<string> claves = new List<string> { "a", "b", "c", "d" };
        for (int i = 0; i < botonesOpciones.Count; i++)
        {
            string clave = claves[i];
            if (i < botonesOpciones.Count && botonesOpciones[i].gameObject.activeSelf)
            {
                botonesOpciones[i].GetComponent<Image>().color = (clave == opcionSeleccionada) ? colorSeleccionado : colorNormal;
            }
        }
    }

    public void BotonSiguiente()
    {
        if (indicePreguntaActual < evaluacion.preguntas.Count - 1)
        {
            indicePreguntaActual++;
            MostrarPreguntaActual();
        }
        else
        {
            FinalizarEvaluacion();
        }
    }

    void FinalizarEvaluacion()
    {
        Debug.Log("Evaluación finalizada.");
        foreach (var r in respuestasUsuario)
        {
            Debug.Log($"Pregunta {r.Key}: {r.Value}");
        }

        panelEvaluacion.SetActive(false); // Oculta la UI
    }
}

#region Clases JSON

[System.Serializable]
public class Evaluacion
{
    public int idEvaluacion;
    public List<Pregunta> preguntas;
}

[System.Serializable]
public class Pregunta
{
    public int idPregunta;
    public string enunciado;
    public Dictionary<string, string> opciones;
}

#endregion
