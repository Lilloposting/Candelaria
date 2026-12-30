using System.Collections.Generic;

namespace Cande.Previa
{
    /// <summary>Letra de neón: trazos sobre una grilla de 4 x 6. "x,y x,y; x,y x,y" con y hacia arriba; una C al final del trazo lo cierra.</summary>
    public static class LetrasHub
    {
        const string A = "A=0,0 0,4.4 1.2,6 2.8,6 4,4.4 4,0;0,2.6 4,2.6|B=0,0 0,6 2.6,6 3.7,5.2 3.7,4 2.8,3.2 0,3.2;2.8,3.2 4,2.2 4,1 2.8,0 0,0|C=4,5 3,6 1,6 0,4.8 0,1.2 1,0 3,0 4,1|D=0,0 0,6 2.6,6 4,4.6 4,1.4 2.6,0 0,0|E=4,6 0,6 0,0 4,0;0,3.1 3,3.1|F=4,6 0,6 0,0;0,3.1 3,3.1|G=4,5 3,6 1,6 0,4.8 0,1.2 1,0 3,0 4,1.2 4,2.8 2.4,2.8|H=0,0 0,6;4,0 4,6;0,3 4,3|I=2,0 2,6|J=3.6,6 3.6,1.4 2.4,0 1.2,0 0,1.2|K=0,0 0,6;4,6 0.2,2.6;1.4,3.6 4,0|L=0,6 0,0 3.8,0|M=0,0 0,6 2,2.8 4,6 4,0|N=0,0 0,6 4,0 4,6|O=1.2,0 0,1.4 0,4.6 1.2,6 2.8,6 4,4.6 4,1.4 2.8,0C|P=0,0 0,6 2.8,6 4,5 4,3.6 2.8,2.6 0,2.6|Q=1.2,0 0,1.4 0,4.6 1.2,6 2.8,6 4,4.6 4,1.4 2.8,0C;2.6,1.6 4.2,-0.4|R=0,0 0,6 2.8,6 4,5 4,3.8 2.8,2.8 0,2.8;2,2.8 4,0|S=3.9,5 2.9,6 1.1,6 0.1,5 0.1,4 1.1,3.2 2.9,2.8 3.9,2 3.9,1 2.9,0 1.1,0 0.1,1|T=0,6 4,6;2,6 2,0|U=0,6 0,1.3 1.2,0 2.8,0 4,1.3 4,6|V=0,6 2,0 4,6|W=0,6 0.9,0 2,3.6 3.1,0 4,6|X=0,0 4,6;0,6 4,0|Y=0,6 2,3 4,6;2,3 2,0|Z=0,6 4,6 0,0 4,0|0=1.2,0 0,1.4 0,4.6 1.2,6 2.8,6 4,4.6 4,1.4 2.8,0C;3.2,4.6 0.8,1.4|1=0.8,4.8 2.2,6 2.2,0;0.8,0 3.6,0|2=0.1,4.8 1.1,6 2.9,6 3.9,4.9 3.9,3.7 0,0 4,0|3=0.1,5 1.1,6 2.9,6 3.8,5 3.8,4 2.9,3.2 1.6,3.2;2.9,3.2 4,2.2 4,1 2.9,0 1.1,0 0.1,1|4=3,0 3,6 0,2 4,2|5=3.8,6 0.4,6 0.2,3.4 2.8,3.6 4,2.6 4,1.1 2.8,0 1.1,0 0.1,0.9|6=3.6,5.4 2.6,6 1.3,6 0,4.4 0,1.3 1.2,0 2.8,0 4,1.2 4,2.4 2.8,3.5 1.2,3.5 0,2.4|7=0,6 4,6 1.6,0|8=1.2,3.2 0.2,4.1 0.2,5.1 1.2,6 2.8,6 3.8,5.1 3.8,4.1 2.8,3.2C;1.2,3.2 0,2.1 0,1 1.2,0 2.8,0 4,1 4,2.1 2.8,3.2|9=0.4,0.6 1.4,0 2.7,0 4,1.6 4,4.7 2.8,6 1.2,6 0,4.8 0,3.6 1.2,2.5 2.8,2.5 4,3.6|-=0.8,3 3.2,3|:=2,1.4 2,1.8;2,4 2,4.4|.=2,0 2,0.3|!=2,6 2,2;2,0 2,0.3|?=0.1,4.8 1.1,6 2.9,6 3.9,4.9 3.9,4 2,2.8 2,1.8;2,0 2,0.3|+=2,1 2,5;0,3 4,3|/=0,0 4,6";
        static readonly Dictionary<char, float[][]> tabla = Leer();
        static Dictionary<char, float[][]> Leer()
        {
            Dictionary<char, float[][]> r = new Dictionary<char, float[][]>(); foreach (string g in A.Split('|'))
            {
                string[] t = g.Substring(2).Split(';'); float[][] l = new float[t.Length][]; for (int i = 0; i < t.Length; i++) { bool c = t[i].EndsWith("C"); string[] p = (c ? t[i].Substring(0, t[i].Length - 1) : t[i]).Trim().Split(' '); int n = p.Length + (c ? 1 : 0); l[i] = new float[n * 2]; for (int k = 0; k < n; k++) { string[] q = p[k % p.Length].Split(','); l[i][k * 2] = float.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture); l[i][k * 2 + 1] = float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture); } }
                r[g[0]] = l;
            }
            return r;
        }
        const string Tildes = "ÁÉÍÓÚÑÜ", Peladas = "AEIOUNU";
        /// <summary>Trazos de un texto con letras de alto dado, centrado en x = 0 y con la base en y = 0. Cada trazo son pares x, y.</summary>
        public static List<float[]> Trazos(string texto, float alto, out float ancho)
        {
            float k = alto / 6f, x = 0f; List<float[]> r = new List<float[]>(); texto = (texto ?? "").ToUpperInvariant();
            foreach (char ch in texto)
            {
                if (ch == ' ') { x += 3.4f; continue; } char c = ch; int t = Tildes.IndexOf(c); if (t >= 0) c = Peladas[t]; float[][] g; if (!tabla.TryGetValue(c, out g)) { x += 3.4f; continue; }
                bool flaca = c == 'I' || c == ':' || c == '.' || c == '!'; float d = flaca ? -1.2f : 0f; foreach (float[] l in g) { float[] m = new float[l.Length]; for (int i = 0; i < l.Length; i += 2) { m[i] = (x + d + l[i]) * k; m[i + 1] = l[i + 1] * k; } r.Add(m); }
                if (t == 5) r.Add(new[] { (x + 0.8f) * k, 7f * k, (x + 1.6f) * k, 7.4f * k, (x + 2.4f) * k, 7f * k, (x + 3.2f) * k, 7.4f * k }); else if (t >= 0) r.Add(new[] { (x + d + 1.8f) * k, 6.8f * k, (x + d + 2.9f) * k, 7.8f * k });
                x += flaca ? 3f : 5.4f;
            }
            ancho = System.Math.Max(0f, x - 1.4f) * k; foreach (float[] l in r) for (int i = 0; i < l.Length; i += 2) l[i] -= ancho * 0.5f; return r;
        }
        /// <summary>Escribe en neón. El texto mira hacia -Z local (frente del marco puesto con En) y se lee de izquierda a derecha para quien lo mira.</summary>
        public static float Neon(MallaHub m, string texto, float x, float y, float z, float alto, float grueso, PintaHub q, float anchoMax = 0f)
        {
            float w; List<float[]> l = Trazos(texto, alto, out w); if (anchoMax > 0f && w > anchoMax) { y += alto * (1f - anchoMax / w) * 0.5f; alto *= anchoMax / w; grueso *= (float)System.Math.Sqrt(anchoMax / w); l = Trazos(texto, alto, out w); }
            foreach (float[] t in l) { List<V3> p = new List<V3>(); for (int i = 0; i < t.Length; i += 2) p.Add(new V3(x + t[i], y + t[i + 1], z)); bool c = p.Count > 3 && V3.Dist(p[0], p[p.Count - 1]) < 1e-4f; if (c) p.RemoveAt(p.Count - 1); m.Tubo(p, grueso, 6, q, c); }
            return w;
        }
    }
}
