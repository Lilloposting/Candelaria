using System;

namespace Cande
{
    /// <summary>
    /// Las cuentas del casino del celular. Todo en dólares de mentira que no compran nada: la casa se queda con cerca del 5% en cada juego, se juegue como se juegue. Funciones puras: las usan la sala y las pruebas.
    /// </summary>
    public static class Casino
    {
        public const int CaletaDePablo = 5000, Minimo = 10, Maximo = 50000, RetiroMinimo = 1000000, Tope = 99999999;
        /// <summary>El avioncito sube e^(k·t). Se cae solo, a lo más, en AvionTope.</summary>
        public const float AvionSube = 0.13f, AvionTope = 50f, Casa = 0.95f;

        /// <summary>En qué multiplicador se va a caer. P(llega a x) = 0,95 / x, así que retirarse en cualquier punto devuelve 0,95 en promedio.</summary>
        public static float Caida(Azar az) { return Math.Max(1f, Casa / (1f - az.F())); }
        public static float Avion(float t) { return (float)Math.Exp(AvionSube * t); }

        // ruleta de un solo cero: 0..36 un número; 100 rojo, 101 negro, 102 par, 103 impar, 104 del 1 al 18, 105 del 19 al 36, 110 a 112 docenas
        static readonly int[] Rojos = { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };
        public static bool Rojo(int n) { return Array.IndexOf(Rojos, n) >= 0; }
        public static bool JugadaValida(int j) { return j >= 0 && j <= 36 || j >= 100 && j <= 105 || j >= 110 && j <= 112; }
        /// <summary>Lo que se recibe por cada dólar puesto (0 si perdió). Número 35, sencillas 1,95, docenas 2,93: siempre cerca de 0,95 en promedio.</summary>
        public static float Ruleta(int salio, int jugada)
        {
            if (jugada <= 36) return salio == jugada ? 35f : 0f; if (salio == 0) return 0f;
            switch (jugada)
            {
                case 100: return Rojo(salio) ? 1.95f : 0f; case 101: return Rojo(salio) ? 0f : 1.95f; case 102: return salio % 2 == 0 ? 1.95f : 0f; case 103: return salio % 2 == 1 ? 1.95f : 0f; case 104: return salio <= 18 ? 1.95f : 0f; case 105: return salio > 18 ? 1.95f : 0f;
                default: return (salio - 1) / 12 == jugada - 110 ? 2.93f : 0f;
            }
        }

        // tragamonedas: tres rodillos iguales de 20 posiciones
        public static readonly string[] Figuras = { "completo", "chela", "piscola", "mayonesa", "aceite", "corona" };
        public static readonly int[] Posiciones = { 5, 6, 4, 2, 2, 1 };
        /// <summary>Tres iguales. Dos completos, chelas o piscolas devuelven la apuesta.</summary>
        public static readonly int[] Tres = { 8, 5, 13, 50, 60, 400 };
        public static int Rodillo(Azar az) { int r = az.Entre(0, 20); for (int i = 0; i < Posiciones.Length; i++) { r -= Posiciones[i]; if (r < 0) return i; } return 0; }
        public static float Traga(int a, int b, int c)
        {
            if (a == b && b == c) return Tres[a]; int par = a == b || a == c ? a : b == c ? b : -1; return par >= 0 && par <= 2 ? 1f : 0f;
        }
        public static int Paga(int apuesta, float por) { return (int)Math.Min(Tope, Math.Floor(apuesta * (double)por + 1e-4)); }
    }
}
