using System;

namespace Cande.Vista
{
    /// <summary>Un vértice tal como se sube a la tarjeta: 32 bytes. Suma: 0 tapa lo de atrás, 1 solo agrega luz; con 2 de más el shader no lo difumina contra el suelo.</summary>
    public struct VerticeQuad { public float X, Y, Z; public byte R, G, B, A; public float U, V, Brillo, Suma; }

    /// <summary>Junta cuadraditos que miran a la cámara en un solo arreglo: partículas, lluvia, halos. Sin asignar memoria por cuadro.</summary>
    public sealed class LoteQuads
    {
        public readonly VerticeQuad[] Vs; public readonly int Max; public int N; public V3 Cam, Der, Arr, Fre;
        public LoteQuads(int max) { Max = max; Vs = new VerticeQuad[max * 4]; }
        public void Empezar(V3 cam, V3 der, V3 arr, V3 fre) { N = 0; Cam = cam; Der = der; Arr = arr; Fre = fre; }
        static byte B(float v) { return (byte)(v <= 0f ? 0f : v >= 1f ? 255f : v * 255f + 0.5f); }
        void Poner(V3 p, V3 a, V3 b, int forma, TinteAire c, float alfa, float brillo, float suma)
        {
            if (N >= Max) return; int i = N++ * 4; const float d = 1f / AtlasEfectos.Lado; float u0 = (forma % AtlasEfectos.Lado) * d, v0 = (forma / AtlasEfectos.Lado) * d, e = d / 128f; VerticeQuad w = new VerticeQuad { R = B(c.R), G = B(c.G), B = B(c.B), A = B(alfa), Brillo = brillo, Suma = suma };
            w.X = p.X - a.X - b.X; w.Y = p.Y - a.Y - b.Y; w.Z = p.Z - a.Z - b.Z; w.U = u0 + e; w.V = v0 + e; Vs[i] = w; w.X = p.X + a.X - b.X; w.Y = p.Y + a.Y - b.Y; w.Z = p.Z + a.Z - b.Z; w.U = u0 + d - e; Vs[i + 1] = w;
            w.X = p.X + a.X + b.X; w.Y = p.Y + a.Y + b.Y; w.Z = p.Z + a.Z + b.Z; w.V = v0 + d - e; Vs[i + 2] = w; w.X = p.X - a.X + b.X; w.Y = p.Y - a.Y + b.Y; w.Z = p.Z - a.Z + b.Z; w.U = u0 + e; Vs[i + 3] = w;
        }
        /// <summary>Mira a la cámara. ancho y alto son medias medidas.</summary>
        public void Cartel(V3 p, float ancho, float alto, float giro, int forma, TinteAire c, float alfa, float brillo, float suma)
        {
            float cs = Mate.Cos(giro), sn = Mate.Sen(giro); V3 a = Der * cs + Arr * sn, b = Arr * cs - Der * sn; Poner(p, a * ancho, b * alto, forma, c, alfa, brillo, suma);
        }
        /// <summary>Raya alineada con una dirección del mundo que igual mira a la cámara.</summary>
        public void Raya(V3 p, V3 dir, float largo, float ancho, int forma, TinteAire c, float alfa, float brillo, float suma) { V3 v = p - Cam, l = Cruz(dir, v); float n = l.Largo; if (n < 1e-5f) return; Poner(p, l * (ancho / n), dir * largo, forma, c, alfa, brillo, suma); }
        /// <summary>Acostado en el suelo.</summary>
        public void Piso(V3 p, float radio, float giro, int forma, TinteAire c, float alfa, float brillo, float suma) { float cs = Mate.Cos(giro) * radio, sn = Mate.Sen(giro) * radio; Poner(p, new V3(cs, 0f, sn), new V3(-sn, 0f, cs), forma, c, alfa, brillo, suma + 2f); }
        public static V3 Cruz(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
        public static float Punto(V3 a, V3 b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }
        /// <summary>Índices de todos los cuadrados; se hacen una sola vez.</summary>
        public static ushort[] Indices(int max) { ushort[] t = new ushort[max * 6]; for (int i = 0; i < max; i++) { int v = i * 4, k = i * 6; t[k] = (ushort)v; t[k + 1] = (ushort)(v + 2); t[k + 2] = (ushort)(v + 1); t[k + 3] = (ushort)v; t[k + 4] = (ushort)(v + 3); t[k + 5] = (ushort)(v + 2); } return t; }
    }
}
