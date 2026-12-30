using System;

namespace Cande.Vista
{
    /// <summary>Pinta el plano del pueblo preguntándole al mundo qué hay en cada punto. De a pocas filas para no botar cuadros. C# puro.</summary>
    public sealed class PlanoMapa
    {
        public readonly int Ancho, Alto; public readonly byte[] Rgba; readonly byte[] tipo; readonly IMundo mundo; readonly float x0, z1, mx, mz; int fila; bool listo;
        public bool Listo { get { return listo; } }
        public float Avance { get { return listo ? 1f : (float)fila / (Alto * 2); } }
        static readonly Tinta[] colores = { new Tinta(74, 72, 84), new Tinta(58, 56, 66), new Tinta(38, 56, 46), new Tinta(62, 52, 44), new Tinta(34, 74, 104), new Tinta(120, 98, 74), new Tinta(120, 98, 74) };

        /// <param name="lado">Pixeles del lado más largo.</param>
        public PlanoMapa(IMundo m, int lado)
        {
            mundo = m; float w = Math.Max(10f, m.Max.X - m.Min.X), h = Math.Max(10f, m.Max.Z - m.Min.Z), k = lado / Math.Max(w, h); Ancho = Math.Max(16, (int)(w * k)); Alto = Math.Max(16, (int)(h * k));
            x0 = m.Min.X; z1 = m.Max.Z; mx = w / Ancho; mz = h / Alto; tipo = new byte[Ancho * Alto]; Rgba = new byte[Ancho * Alto * 4];
        }
        /// <summary>Hace unas filas más. Devuelve true cuando terminó.</summary>
        public bool Seguir(int filas)
        {
            while (!listo && filas-- > 0)
            {
                if (fila < Alto) { int f = fila * Ancho; float z = z1 - (fila + 0.5f) * mz; for (int i = 0; i < Ancho; i++) tipo[f + i] = (byte)mundo.Tipo(x0 + (i + 0.5f) * mx, z); }
                else Colorear(fila - Alto);
                if (++fila >= Alto * 2) listo = true;
            }
            return listo;
        }
        int Crudo(int x, int y) { return tipo[Mate.Limitar(y, 0, Alto - 1) * Ancho + Mate.Limitar(x, 0, Ancho - 1)]; }
        /// <summary>Tipo sin lo chico: autos estacionados, rejas y muros no son casas en el plano.</summary>
        int En(int x, int y)
        {
            int t = Crudo(x, y); if (!Casa(t)) return t; int n = 0, otro = (int)TipoSuelo.Pasto; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int q = Crudo(x + i, y + j); if (Casa(q)) n++; else otro = q; }
            return n >= 6 ? t : n >= 4 && Casa(Crudo(x - 2, y)) != Casa(Crudo(x + 2, y)) && Casa(Crudo(x, y - 2)) != Casa(Crudo(x, y + 2)) ? t : otro;
        }
        static bool Casa(int t) { return t == (int)TipoSuelo.Techo || t == (int)TipoSuelo.Adentro; }
        void Colorear(int y)
        {
            for (int x = 0; x < Ancho; x++)
            {
                // promedio con los vecinos: bordes suaves sin supermuestreo
                int r = 0, g = 0, b = 0, s = 0; int yo = En(x, y);
                for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int p = i == 0 && j == 0 ? 6 : i == 0 || j == 0 ? 2 : 1; Tinta c = colores[Math.Min(En(x + i, y + j), colores.Length - 1)]; r += c.R * p; g += c.G * p; b += c.B * p; s += p; }
                float k = 1f; if (Casa(yo)) { if (!Casa(En(x - 1, y - 1))) k = 1.22f; else if (!Casa(En(x + 1, y + 1))) k = 0.78f; } else if (Casa(En(x - 2, y - 2))) k = 0.72f;
                if (yo == (int)TipoSuelo.Agua && !AguaCerca(x, y)) k = 1.35f;
                int o = (y * Ancho + x) * 4; Rgba[o] = Lim(r * k / s); Rgba[o + 1] = Lim(g * k / s); Rgba[o + 2] = Lim(b * k / s); Rgba[o + 3] = 255;
            }
        }
        bool AguaCerca(int x, int y) { int a = (int)TipoSuelo.Agua; return En(x - 1, y) == a && En(x + 1, y) == a && En(x, y - 1) == a && En(x, y + 1) == a; }
        static byte Lim(float v) { return (byte)(v < 0f ? 0f : v > 255f ? 255f : v); }
    }
}
