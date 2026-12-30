using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Tipografía propia de trazos (caja 4x6), hecha malla. Sirve para letreros, neones, buzones y señales sin depender de fuentes.</summary>
    public static class Letras
    {
        static readonly Dictionary<char, float[][]> g = new Dictionary<char, float[][]>(); static readonly Dictionary<char, float> ancho = new Dictionary<char, float>();
        static void L(char c, float an, string t)
        {
            string[] tr = t.Split('|'); float[][] r = new float[tr.Length][];
            for (int i = 0; i < tr.Length; i++) { string[] p = tr[i].Split(' '); r[i] = new float[p.Length * 2]; for (int j = 0; j < p.Length; j++) { string[] q = p[j].Split(','); r[i][j * 2] = float.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture); r[i][j * 2 + 1] = float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture); } }
            g[c] = r; ancho[c] = an;
        }
        static Letras()
        {
            L('A', 4, "0,0 2,6 4,0|0.7,2 3.3,2"); L('B', 4, "0,0 0,6 3,6 3.8,5.2 3.8,3.9 3,3.1 0,3.1|3,3.1 4,2.3 4,0.9 3,0 0,0"); L('C', 4, "4,4.9 3,6 1,6 0,5 0,1 1,0 3,0 4,1.1"); L('D', 4, "0,0 0,6 2.6,6 4,4.6 4,1.4 2.6,0 0,0"); L('E', 3.6f, "3.6,6 0,6 0,0 3.6,0|0,3.1 3,3.1"); L('F', 3.5f, "3.5,6 0,6 0,0|0,3 2.9,3");
            L('G', 4, "4,4.9 3,6 1,6 0,5 0,1 1,0 3,0 4,1 4,2.8 2.3,2.8"); L('H', 4, "0,0 0,6|4,0 4,6|0,3 4,3"); L('I', 0.4f, "0.2,0 0.2,6"); L('J', 3, "3,6 3,1 2,0 1,0 0,1"); L('K', 3.9f, "0,0 0,6|3.8,6 0.1,2.6|1.3,3.6 3.9,0"); L('L', 3.4f, "0,6 0,0 3.4,0"); L('M', 5, "0,0 0,6 2.5,2 5,6 5,0"); L('N', 4, "0,0 0,6 4,0 4,6");
            L('O', 4.2f, "1.1,6 0,4.9 0,1.1 1.1,0 3.1,0 4.2,1.1 4.2,4.9 3.1,6 1.1,6"); L('P', 3.9f, "0,0 0,6 2.9,6 3.9,5 3.9,3.7 2.9,2.7 0,2.7"); L('Q', 4.2f, "1.1,6 0,4.9 0,1.1 1.1,0 3.1,0 4.2,1.1 4.2,4.9 3.1,6 1.1,6|2.6,1.6 4.4,-0.5"); L('R', 4, "0,0 0,6 2.9,6 3.9,5 3.9,3.8 2.9,2.8 0,2.8|2.2,2.8 4,0"); L('S', 3.9f, "3.8,5 2.9,6 1,6 0,5.1 0,4 1,3.2 2.9,2.8 3.9,2 3.9,0.9 2.9,0 1,0 0,1"); L('T', 4, "0,6 4,6|2,6 2,0");
            L('U', 4, "0,6 0,1.1 1.1,0 2.9,0 4,1.1 4,6"); L('V', 4, "0,6 2,0 4,6"); L('W', 5.6f, "0,6 1.3,0 2.8,4.6 4.3,0 5.6,6"); L('X', 4, "0,0 4,6|0,6 4,0"); L('Y', 4, "0,6 2,3 4,6|2,3 2,0"); L('Z', 3.8f, "0,6 3.8,6 0,0 3.8,0");
            L('0', 3.8f, "1,6 0,5 0,1 1,0 2.8,0 3.8,1 3.8,5 2.8,6 1,6"); L('1', 1.6f, "0,4.8 1.4,6 1.4,0"); L('2', 3.7f, "0,4.9 1,6 2.7,6 3.6,5 3.6,3.9 0,0 3.7,0"); L('3', 3.7f, "0,5.2 0.9,6 2.7,6 3.5,5.2 3.5,3.9 2.7,3.1 1.4,3.1|2.7,3.1 3.7,2.2 3.7,0.9 2.7,0 0.9,0 0,0.9"); L('4', 4, "3,0 3,6 0,1.7 4,1.7"); L('5', 3.7f, "3.5,6 0.3,6 0,3.2 1,3.7 2.7,3.7 3.7,2.7 3.7,1 2.7,0 1,0 0,0.9"); L('6', 3.7f, "3.4,5.3 2.6,6 1,6 0,5 0,1 1,0 2.7,0 3.7,1 3.7,2.5 2.7,3.4 0,3.2"); L('7', 3.6f, "0,6 3.6,6 1.3,0"); L('8', 3.8f, "1,3.2 0.2,4 0.2,5.2 1,6 2.8,6 3.6,5.2 3.6,4 2.8,3.2 1,3.2 0,2.2 0,0.9 1,0 2.8,0 3.8,0.9 3.8,2.2 2.8,3.2"); L('9', 3.7f, "0.3,0.7 1.1,0 2.7,0 3.7,1 3.7,5 2.7,6 1,6 0,5 0,3.6 1,2.7 3.7,2.8");
            L('.', 0.5f, "0.25,0 0.25,0.3"); L(',', 0.6f, "0.5,0.4 0.1,-0.9"); L('-', 2.2f, "0,2.9 2.2,2.9"); L('\'', 0.4f, "0.2,6 0.2,4.8"); L('!', 0.5f, "0.25,6 0.25,2|0.25,0.3 0.25,0"); L('/', 3, "0,-0.4 3,6.4"); L('+', 3, "0,3 3,3|1.5,1.5 1.5,4.5"); L('&', 4.2f, "4.2,0 0.7,4.4 0.7,5.3 1.4,6 2.2,6 2.9,5.3 2.9,4.4 0,1.8 0,0.9 0.9,0 2.2,0 4,2.4"); L('$', 3.9f, "3.8,4.8 2.9,5.5 1,5.5 0,4.8 0,3.9 1,3.2 2.9,2.8 3.9,2.1 3.9,1.2 2.9,0.5 1,0.5 0,1.2|1.95,6.3 1.95,-0.3"); L(':', 0.5f, "0.25,4 0.25,3.7|0.25,1 0.25,0.7"); L('?', 3.4f, "0,4.9 0.9,6 2.5,6 3.4,5.1 3.4,4 1.7,2.7 1.7,1.8|1.7,0.3 1.7,0"); L('#', 4, "1.2,0.5 1.7,5.5|2.6,0.5 3.1,5.5|0.2,2 3.9,2|0.4,4 4.1,4"); L('(', 1.2f, "1.2,6.4 0,4.6 0,1.4 1.2,-0.4"); L(')', 1.2f, "0,6.4 1.2,4.6 1.2,1.4 0,-0.4"); L('>', 2.4f, "0,5 2.4,3 0,1"); L('<', 2.4f, "2.4,5 0,3 2.4,1");
            // minúsculas redondas, para el neón cursivo
            L('a', 3.2f, "2.8,3.2 2,4 0.9,4 0,3 0,1 0.9,0 1.9,0 2.8,1|2.8,4 2.8,0.6 3.2,0"); L('b', 3, "0,6.4 0,0.4 0.6,0 2.1,0 3,1 3,3 2.1,4 0.8,4 0,3.2"); L('c', 2.8f, "2.8,3.2 2,4 0.9,4 0,3 0,1 0.9,0 2,0 2.8,0.8"); L('d', 3.2f, "2.8,3.2 2,4 0.9,4 0,3 0,1 0.9,0 1.9,0 2.8,1|2.8,6.4 2.8,0.6 3.2,0"); L('e', 3, "0,2.1 3,2.1 3,3 2.1,4 0.9,4 0,3 0,1 0.9,0 2.1,0 2.9,0.7"); L('f', 2.2f, "2.2,6.2 1.5,6.4 0.8,5.6 0.8,0|0,4 1.9,4"); L('g', 3, "3,3.2 2.1,4 0.9,4 0,3 0,1 0.9,0 2.1,0 3,0.8|3,4 3,-1.2 2.1,-2 0.7,-2"); L('h', 3, "0,6.4 0,0|0,3 1,4 2.1,4 3,3 3,0"); L('i', 0.5f, "0.25,4 0.25,0|0.25,5.6 0.25,5.3"); L('j', 1.5f, "1.2,4 1.2,-1.4 0.6,-2 0,-1.8|1.2,5.6 1.2,5.3"); L('k', 2.8f, "0,6.4 0,0|2.6,4 0,1.6|0.9,2.4 2.8,0"); L('l', 0.9f, "0.2,6.4 0.2,0.6 0.9,0"); L('m', 4.8f, "0,4 0,0|0,3 0.9,4 1.7,4 2.4,3.2 2.4,0|2.4,3 3.2,4 4,4 4.8,3.2 4.8,0"); L('n', 3, "0,4 0,0|0,3 1,4 2.1,4 3,3 3,0");
            L('o', 3, "0.9,4 0,3 0,1 0.9,0 2.1,0 3,1 3,3 2.1,4 0.9,4"); L('p', 3, "0,4 0,-2|0,3.2 0.8,4 2.1,4 3,3 3,1 2.1,0 0.8,0 0,0.8"); L('q', 3, "3,4 3,-2|3,3.2 2.2,4 0.9,4 0,3 0,1 0.9,0 2.2,0 3,0.8"); L('r', 2.1f, "0,4 0,0|0,2.8 1.1,4 2.1,3.9"); L('s', 2.7f, "2.6,3.4 1.9,4 0.7,4 0,3.3 0.1,2.6 2.6,1.6 2.7,0.8 2,0 0.7,0 0,0.6"); L('t', 2.1f, "0.8,5.6 0.8,0.8 1.4,0 2.1,0.2|0,4 1.9,4"); L('u', 3.2f, "0,4 0,1 0.9,0 1.9,0 2.8,1|2.8,4 2.8,0.6 3.2,0"); L('v', 3, "0,4 1.5,0 3,4"); L('w', 4.2f, "0,4 1,0 2.1,3.3 3.2,0 4.2,4"); L('x', 2.8f, "0,0 2.8,4|0,4 2.8,0"); L('y', 3, "0,4 1.6,0.2|3,4 1.2,-1.4 0.3,-2"); L('z', 2.7f, "0,4 2.7,4 0,0 2.7,0");
        }
        static char Base(char c, out int acento)
        {
            acento = 0; switch (c) { case 'Á': acento = 1; return 'A'; case 'É': acento = 1; return 'E'; case 'Í': acento = 1; return 'I'; case 'Ó': acento = 1; return 'O'; case 'Ú': acento = 1; return 'U'; case 'Ñ': acento = 2; return 'N'; case 'Ü': acento = 3; return 'U'; case 'á': acento = 1; return 'a'; case 'é': acento = 1; return 'e'; case 'í': acento = 1; return 'i'; case 'ó': acento = 1; return 'o'; case 'ú': acento = 1; return 'u'; case 'ñ': acento = 2; return 'n'; }
            return c;
        }
        const float Espacio = 1.35f, Blanco = 2.4f;
        /// <summary>Ancho del texto para un alto de mayúscula dado.</summary>
        public static float Ancho(string t, float alto) { float x = 0; int ac; foreach (char c0 in t) { char c = Base(c0, out ac); float a; x += c == ' ' ? Blanco : ancho.TryGetValue(c, out a) ? a + Espacio : 0; } return Math.Max(0, x - Espacio) * alto / 6f; }

        /// <summary>Escribe centrado en (x, y = línea base) sobre el plano z local, mirando a +Z. grosor en proporción de la caja (0.14 normal). relieve > 0 lo hace corpóreo.</summary>
        public static void Texto(Malla m, string t, float x, float y, float z, float alto, float grosor, Pinta q, float relieve = 0f, float inclinar = 0f, float maxAncho = 0f)
        {
            if (string.IsNullOrEmpty(t)) return; float an = Ancho(t, alto), k = alto / 6f; if (maxAncho > 0f && an > maxAncho) { float f = maxAncho / an; k *= f; an *= f; alto *= f; }
            float cx = 0; int ac;
            foreach (char c0 in t)
            {
                char c = Base(c0, out ac); if (c == ' ') { cx += Blanco; continue; } float[][] tr; if (!g.TryGetValue(c, out tr)) continue; float w = ancho[c];
                foreach (float[] s in tr) Trazo(m, s, x + an * 0.5f, y, z, cx, k, grosor * 6f * k * 0.5f, q, relieve, inclinar);
                float h = char.IsLower(c) ? 4.9f : 6.9f;
                if (ac == 1) Trazo(m, new[] { w * 0.5f - 0.3f, h, w * 0.5f + 0.7f, h + 1.1f }, x + an * 0.5f, y, z, cx, k, grosor * 5f * k * 0.5f, q, relieve, inclinar);
                else if (ac == 2) Trazo(m, new[] { w * 0.5f - 1.3f, h + 0.1f, w * 0.5f - 0.5f, h + 0.6f, w * 0.5f + 0.5f, h + 0.1f, w * 0.5f + 1.3f, h + 0.6f }, x + an * 0.5f, y, z, cx, k, grosor * 5f * k * 0.5f, q, relieve, inclinar);
                else if (ac == 3) { Trazo(m, new[] { w * 0.3f, h, w * 0.3f, h + 0.4f }, x + an * 0.5f, y, z, cx, k, grosor * 5f * k * 0.5f, q, relieve, inclinar); Trazo(m, new[] { w * 0.7f, h, w * 0.7f, h + 0.4f }, x + an * 0.5f, y, z, cx, k, grosor * 5f * k * 0.5f, q, relieve, inclinar); }
                cx += w + Espacio;
            }
        }
        /// <summary>Cinta con esquinas a inglete a lo largo de una polilínea x,y (en unidades de la caja). El texto se lee desde +Z, así que avanza hacia -X.</summary>
        public static void Trazo(Malla m, float[] s, float x0, float y0, float z, float cx, float k, float r, Pinta q, float relieve, float inclinar)
        {
            int n = s.Length / 2; bool cerrado = n > 3 && Math.Abs(s[0] - s[n * 2 - 2]) < 0.01f && Math.Abs(s[1] - s[n * 2 - 1]) < 0.01f; if (cerrado) n--; V3 nz = new V3(0, 0, 1); int i0 = m.NV; float[] lado = new float[n * 4];
            for (int i = 0; i < n; i++)
            {
                float px = s[i * 2], py = s[i * 2 + 1]; int ia = i > 0 ? i - 1 : cerrado ? n - 1 : -1, ib = i < n - 1 ? i + 1 : cerrado ? 0 : -1; float ax = 0, ay = 0, bx = 0, by = 0; if (ia >= 0) Unit(px - s[ia * 2], py - s[ia * 2 + 1], out ax, out ay); if (ib >= 0) Unit(s[ib * 2] - px, s[ib * 2 + 1] - py, out bx, out by);
                if (ia < 0) { ax = bx; ay = by; } if (ib < 0) { bx = ax; by = ay; }
                float mx = -(ay + by), my = ax + bx, l = (float)Math.Sqrt(mx * mx + my * my); if (l < 1e-3f) { mx = -ay; my = ax; l = 1; } mx /= l; my /= l; float co = mx * -ay + my * ax, e = r / Math.Max(co, 0.45f);
                float wx = (cx + px + py * inclinar) * k, wy = py * k; float ex = 0, ey = 0; if (ia < 0) { ex = -bx * r * 0.9f; ey = -by * r * 0.9f; } else if (ib < 0) { ex = ax * r * 0.9f; ey = ay * r * 0.9f; }
                lado[i * 4] = x0 - (wx + mx * e + ex); lado[i * 4 + 1] = y0 + wy + my * e + ey; lado[i * 4 + 2] = x0 - (wx - mx * e + ex); lado[i * 4 + 3] = y0 + wy - my * e + ey;
                m.Ver(new V3(lado[i * 4], lado[i * 4 + 1], z + relieve), nz, q, 0.5f, 0.5f); m.Ver(new V3(lado[i * 4 + 2], lado[i * 4 + 3], z + relieve), nz, q, 0.5f, 0.5f);
            }
            int fin = cerrado ? n : n - 1; for (int i = 0; i < fin; i++) { int a = i0 + i * 2, b = i0 + (i + 1) % n * 2; m.T(a, b + 1, a + 1); m.T(a, b, b + 1); }
            if (relieve <= 0.001f) return; Pinta c = q.Por(0.55f);
            for (int i = 0; i < fin; i++) { int j = (i + 1) % n; Canto(m, lado[i * 4], lado[i * 4 + 1], lado[j * 4], lado[j * 4 + 1], z, relieve, c); Canto(m, lado[j * 4 + 2], lado[j * 4 + 3], lado[i * 4 + 2], lado[i * 4 + 3], z, relieve, c); }
        }
        static void Canto(Malla m, float ax, float ay, float bx, float by, float z, float d, Pinta q) { m.Cara(new V3(ax, ay, z), new V3(bx, by, z), new V3(bx, by, z + d), new V3(ax, ay, z + d), q); }
        static void Unit(float x, float y, out float ox, out float oy) { float l = (float)Math.Sqrt(x * x + y * y); if (l < 1e-6f) l = 1; ox = x / l; oy = y / l; }
    }
}
