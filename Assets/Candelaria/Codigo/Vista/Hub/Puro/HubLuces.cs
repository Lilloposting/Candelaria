using System;

namespace Cande.Previa
{
    /// <summary>Una luz de la disco. Abre = coseno del medio ángulo del foco; -1 = alumbra para todos lados.</summary>
    public struct LuzDisco { public V3 Pos, Dir, Color; public float Alcance, Abre; }

    /// <summary>
    /// Las luces, calculadas igual para el shader del lugar (CandeHub), para las luces de Unity que alumbran a los monitos y para el visor.
    /// Colores en espacio lineal, con la fuerza incluida.
    /// </summary>
    public static class LucesHub
    {
        public const int Fijas = 12, Movedizas = 6, Total = Fijas + Movedizas;
        public const float Bpm = 98f;
        static V3 L(uint rgb, float f) { return new V3(Lin(rgb >> 16 & 255), Lin(rgb >> 8 & 255), Lin(rgb & 255)) * f; }
        static float Lin(uint b) { float c = b / 255f; return c <= 0.04045f ? c / 12.92f : (float)Math.Pow((c + 0.055f) / 1.055f, 2.4f); }
        static readonly uint[] ruedaColor = { 0xFF2E88, 0x2FB8FF, 0xFFA21F, 0x8A3CFF, 0x2BFF7A, 0xFF3A2E };
        /// <summary>Golpe del ritmo: 1 justo en el pulso y baja rápido.</summary>
        public static float Golpe(float t) { float f = t * Bpm / 60f; f -= (float)Math.Floor(f); return (float)Math.Exp(-f * 4.5f); }
        static V3 Rueda(float x) { int n = ruedaColor.Length, i = (int)Math.Floor(x); float f = Mate.Suave((x - i) * 3f - 2f); i = (i % n + n) % n; return V3.Mezcla(L(ruedaColor[i], 1f), L(ruedaColor[(i + 1) % n], 1f), f); }

        static readonly LuzDisco[] fijas = Fijar();
        static LuzDisco[] Fijar()
        {
            Func<float, float, float, float, uint, float, LuzDisco> p = (x, y, z, r, c, f) => new LuzDisco { Pos = new V3(x, y, z), Alcance = r * 1.2f, Color = L(c, f * 1.35f), Dir = new V3(0, -1, 0), Abre = -1f };
            return new[]
            {
                p(0f, 3.9f, 0.6f, 11f, 0xB070FF, 2.4f),          // pista (cambia de color)
                p(0f, 2.7f, 6.7f, 7.5f, 0xFF4FA8, 3.0f),        // DJ
                p(-12.5f, 2.5f, -0.6f, 6.5f, 0xFFB060, 3.6f),   // barra
                p(-12.5f, 2.5f, 3.4f, 6.5f, 0xFFB060, 3.6f),
                p(-9f, 2.5f, -6.9f, 5.5f, 0xFFC98A, 2.8f),      // guardarropía
                p(10.9f, 2.6f, -6.8f, 6.5f, 0xFF5AA0, 3.0f),    // VIP
                p(9.4f, 3f, 7.2f, 6.5f, 0x5FE0FF, 3.0f),        // casilleros
                p(12f, 3.1f, 1.2f, 7f, 0xFFCB90, 4.2f),         // muro de fotos
                p(0f, 2.9f, -7.6f, 6f, 0x7DFFB0, 1.9f),         // puerta
                p(-8.6f, 3.1f, 6.8f, 6f, 0xFFB45A, 3.0f),       // combos y reja
                p(-8.2f, 2.2f, -1.9f, 4.5f, 0xFFF0D8, 2.4f),    // beerpong
                p(5.7f, 2.9f, -5.6f, 6f, 0x7FA8FF, 2.0f)        // puerta del baño
            };
        }
        /// <summary>Hacia dónde apunta y de qué color es el cabezal i.</summary>
        public static void Movediza(int i, float t, out V3 pos, out V3 dir, out V3 color)
        {
            pos = DecoradoHub.Cabezales[i]; float a = t * (0.42f + i * 0.045f) + i * 1.7f, s = i % 2 == 0 ? 1f : -1f; V3 meta = new V3(Mate.Sen(a) * 3.4f * s, 0f, 0.6f + Mate.Cos(a * 1.31f + i) * 3.2f);
            dir = (meta - pos).Normal; color = Rueda(t * 0.16f + i * 0.5f) * (0.75f + 0.5f * Golpe(t));
        }
        /// <summary>animo 0..1: qué tan prendida está la pista (cuántos bailan). Llena el arreglo completo.</summary>
        public static void Llenar(float t, float animo, LuzDisco[] r)
        {
            float g = Golpe(t); for (int i = 0; i < Fijas; i++) { r[i] = fijas[i]; if (i == 0) r[i].Color = Rueda(t * 0.13f) * (1.5f + 0.9f * animo + 0.8f * g); else if (i == 1) r[i].Color = V3.Mezcla(fijas[1].Color, Rueda(t * 0.2f + 2f) * 3f, 0.5f) * (0.8f + 0.4f * g); }
            for (int i = 0; i < Movedizas; i++) { LuzDisco l = new LuzDisco { Alcance = 10f, Abre = 0.955f }; V3 c; Movediza(i, t, out l.Pos, out l.Dir, out c); l.Color = c * (16f + 8f * animo); r[Fijas + i] = l; }
        }
    }
}
