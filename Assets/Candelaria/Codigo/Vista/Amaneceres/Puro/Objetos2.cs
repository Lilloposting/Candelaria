using System;
using System.Collections.Generic;

namespace Cande.Amanecer
{
    public static partial class Objetos
    {
        /// <summary>Tarro con tapa y etiqueta; la etiqueta mira al frente.</summary>
        static void Frasco(Barro b, float r, float h, Pinta q, Pinta tapa, string t = "", int n = 10)
        {
            b.Torno(0, 0, 0, n, q, 0f, 0f, r * 0.92f, 0f, r, h * 0.06f, r, h * 0.70f, r * 0.72f, h * 0.82f); b.Torno(0, h * 0.80f, 0, n, tapa, r * 0.80f, 0f, r * 0.80f, h * 0.18f, 0f, h * 0.19f);
            if (t == "") return; float al = h * 0.36f, y0 = h * 0.18f; b.Forma(6, 1, (u, v) => { float a = (u - 0.5f) * 2.0f; return P(Mate.Sen(a) * r * 1.03f, y0 + al * v, -Mate.Cos(a) * r * 1.03f); }, 0xFFFDF4, false, P(0, h * 0.4f, 0)); b.Texto(t, 0, y0 + al * 0.34f, -r * 1.06f, al * 0.36f, tapa, r * 1.35f, 0.24f);
        }
        static void Aparatos() { }
        static void Comida() { }
        static void Cosas() { }
        static void Bichos() { }
        static void Afuera() { }
    }
}
