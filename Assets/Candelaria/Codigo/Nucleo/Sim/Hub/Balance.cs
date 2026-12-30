using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Para que nadie sea la mala elección: qué tan rápido le da sueño a cada amigo (1 = normal, menos = aguanta más). Compensa al que camina lento o vive lejos sin tocarle los atributos.
    /// Los números salen del simulador: CANDE_CALIBRAR (ver CONTRATO.md). Hay que volver a sacarlos cada vez que cambien el mapa, la IA o el sueño.
    /// </summary>
    public static class Balance
    {
        static readonly Dictionary<string, float> sueno = new Dictionary<string, float>
        {
            // calibrado
        };
        /// <summary>Solo para el simulador: una tabla de prueba en vez de la de arriba.</summary>
        public static Dictionary<string, float> Ensayo;
        public static float Sueno(string ficha) { float v; Dictionary<string, float> t = Ensayo ?? sueno; return ficha != null && t.TryGetValue(ficha, out v) ? v : 1f; }
    }
}
