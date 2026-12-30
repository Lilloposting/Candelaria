using System;

namespace Cande.Puro
{
    /// <summary>De teclas y palancas a Entrada, sin Unity.</summary>
    public static class Controles
    {
        public const Boton SeMantienen = Boton.Correr | Boton.Agachar;

        /// <summary>Palanca de caminar (x derecha, y adelante) girada por la cámara: queda en ejes del mundo y nunca pasa de 1.</summary>
        public static V2 Mover(float x, float y, float guinada) { V2 f = Mate.Dir(guinada), v = f * y + f.Derecha * x; float l = v.Largo; return l > 1f ? v * (1f / l) : v; }

        /// <summary>Le quita a una palanca el temblor del centro y le da curva: fino cerca, rápido al fondo.</summary>
        public static V2 Palanca(float x, float y, float muerta, float curva)
        {
            float l = (float)Math.Sqrt(x * x + y * y); if (l <= muerta) return new V2(0, 0); float k = (float)Math.Pow(Mate.Uno((l - muerta) / (0.95f - muerta)), curva) / l; return new V2(x * k, y * k);
        }

        /// <summary>Casilla que sigue o la anterior, dando la vuelta.</summary>
        public static int Pasar(int casilla, int cuanto) { int n = Reglas.Casillas; return ((casilla + cuanto) % n + n) % n; }

        /// <summary>
        /// La casilla sigue a las cosas: lo que se saca del bolsillo aparece en una mano y hay que quedar con esa mano elegida (si no, el próximo clic derecho lo guarda de vuelta);
        /// y si lo elegido está vacío y llega algo a una mano, se elige esa mano. Devuelve la casilla nueva.
        /// </summary>
        public static int Seguir(int casilla, string[] antes, string[] ahora, bool sacando)
        {
            string tenia = antes[casilla] ?? "", tiene = ahora[casilla] ?? "";
            if (sacando && casilla < Reglas.Bolsillos && tenia != "" && tiene != tenia) for (int h = Reglas.ManoDer; h >= Reglas.ManoIzq; h--) if (ahora[h] == tenia && antes[h] != tenia) return h;
            if (tenia == "" && tiene == "") for (int h = Reglas.ManoDer; h >= Reglas.ManoIzq; h--) if (string.IsNullOrEmpty(antes[h]) && !string.IsNullOrEmpty(ahora[h])) return h;
            return casilla;
        }
    }

    /// <summary>Lo que venía apretado al salir de un menú no cuenta hasta soltarlo: el clic que cerró la tienda no es un empujón. Correr y agacharse sí siguen.</summary>
    public struct Trabas
    {
        Boton trabados; bool jugaba;
        public Boton Filtrar(Boton b, bool jugando)
        {
            if (!jugando) { jugaba = false; trabados = Boton.Nada; return Boton.Nada; }
            if (!jugaba) { jugaba = true; trabados = b & ~Controles.SeMantienen; } trabados &= b; return b & ~trabados;
        }
    }
}
