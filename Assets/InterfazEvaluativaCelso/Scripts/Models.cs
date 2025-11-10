//frab´+
using System;
using System.Collections.Generic;

namespace InterfazEvaluativaCelso.Models
{
    [Serializable]
    public class Evaluacion
    {
        public int idEvaluacion;
        public List<Pregunta> preguntas;
    }

    [Serializable]
    public class Pregunta
    {
        public int idPregunta;
        public string enunciado;
        public Dictionary<string, string> opciones;
    }
}
