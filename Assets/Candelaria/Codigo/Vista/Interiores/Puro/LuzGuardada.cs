using System;
using System.IO;
using System.IO.Compression;

namespace Cande.Interiores
{
    /// <summary>La luz ya cocinada de un local, tal como va en Resources/Interiores/&lt;id&gt;.bytes.</summary>
    public sealed class LuzGuardada
    {
        public int Firma, Ancho, Alto, Sx, Sy, Sz; public V3 Smin; public byte[] Mapa, Vertices, Sondas;
        public static LuzGuardada De(HornoI h, int firma) { return new LuzGuardada { Firma = firma, Ancho = h.Ancho, Alto = h.Alto, Sx = h.Sx, Sy = h.Sy, Sz = h.Sz, Smin = h.Smin, Mapa = h.Mapa, Vertices = h.Vertices, Sondas = h.Sondas }; }
        public byte[] Escribir()
        {
            using (MemoryStream m = new MemoryStream())
            {
                BinaryWriter w = new BinaryWriter(m); w.Write(0x314E4943); foreach (int i in new[] { Firma, Ancho, Alto, Sx, Sy, Sz, Mapa.Length, Vertices.Length, Sondas.Length }) w.Write(i); w.Write(Smin.X); w.Write(Smin.Y); w.Write(Smin.Z); w.Flush();
                using (DeflateStream d = new DeflateStream(m, CompressionLevel.Optimal, true)) { Filtro(Mapa, Ancho * 4, true); d.Write(Mapa, 0, Mapa.Length); Filtro(Mapa, Ancho * 4, false); d.Write(Vertices, 0, Vertices.Length); d.Write(Sondas, 0, Sondas.Length); }
                return m.ToArray();
            }
        }
        /// <summary>null si el archivo no sirve.</summary>
        public static LuzGuardada Leer(byte[] b)
        {
            if (b == null || b.Length < 60 || BitConverter.ToInt32(b, 0) != 0x314E4943) return null; LuzGuardada l = new LuzGuardada(); int[] v = new int[9]; for (int i = 0; i < 9; i++) v[i] = BitConverter.ToInt32(b, 4 + i * 4); l.Firma = v[0]; l.Ancho = v[1]; l.Alto = v[2]; l.Sx = v[3]; l.Sy = v[4]; l.Sz = v[5]; l.Smin = new V3(BitConverter.ToSingle(b, 40), BitConverter.ToSingle(b, 44), BitConverter.ToSingle(b, 48));
            if (v[6] != l.Ancho * l.Alto * 4 || v[6] < 0 || v[6] > 1 << 26 || v[7] < 0 || v[7] > 1 << 26 || v[8] != l.Sx * l.Sy * l.Sz * 24) return null; l.Mapa = new byte[v[6]]; l.Vertices = new byte[v[7]]; l.Sondas = new byte[v[8]];
            using (DeflateStream d = new DeflateStream(new MemoryStream(b, 52, b.Length - 52), CompressionMode.Decompress)) if (!Todo(d, l.Mapa) || !Todo(d, l.Vertices) || !Todo(d, l.Sondas)) return null; Filtro(l.Mapa, l.Ancho * 4, false); return l;
        }
        static bool Todo(Stream s, byte[] b) { int n = 0; while (n < b.Length) { int k = s.Read(b, n, b.Length - n); if (k <= 0) return false; n += k; } return true; }
        /// <summary>Guarda diferencias con el pixel de al lado: se comprime a la mitad.</summary>
        static void Filtro(byte[] b, int fila, bool ida) { for (int y = 0; y * fila < b.Length; y++) { int o = y * fila; if (ida) for (int i = fila - 1; i >= 4; i--) b[o + i] = (byte)(b[o + i] - b[o + i - 4]); else for (int i = 4; i < fila; i++) b[o + i] = (byte)(b[o + i] + b[o + i - 4]); } }
    }
}
