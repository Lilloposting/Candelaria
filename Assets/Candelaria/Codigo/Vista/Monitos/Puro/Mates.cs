using System;

namespace Cande.Puro
{
    /// <summary>Giro como cuaternion, con la misma convencion de Unity (Euler: primero Z, despues X, despues Y). Sin UnityEngine para poder mirar los monitos fuera del editor.</summary>
    public struct Q4
    {
        public float X, Y, Z, W;
        public Q4(float x, float y, float z, float w) { X = x; Y = y; Z = z; W = w; }
        public static Q4 Id { get { return new Q4(0f, 0f, 0f, 1f); } }
        public static Q4 Eje(V3 e, float rad) { e = e.Normal; float s = Mate.Sen(rad * 0.5f); return new Q4(e.X * s, e.Y * s, e.Z * s, Mate.Cos(rad * 0.5f)); }
        public static Q4 RX(float r) { return new Q4(Mate.Sen(r * 0.5f), 0f, 0f, Mate.Cos(r * 0.5f)); }
        public static Q4 RY(float r) { return new Q4(0f, Mate.Sen(r * 0.5f), 0f, Mate.Cos(r * 0.5f)); }
        public static Q4 RZ(float r) { return new Q4(0f, 0f, Mate.Sen(r * 0.5f), Mate.Cos(r * 0.5f)); }
        /// <summary>Radianes. Igual que Quaternion.Euler.</summary>
        public static Q4 Euler(float x, float y, float z) { return RY(y) * RX(x) * RZ(z); }
        public static Q4 operator *(Q4 a, Q4 b)
        {
            return new Q4(a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y, a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
                a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W, a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z);
        }
        public Q4 Inverso { get { return new Q4(-X, -Y, -Z, W); } }
        public V3 Rotar(V3 v)
        {
            float tx = 2f * (Y * v.Z - Z * v.Y), ty = 2f * (Z * v.X - X * v.Z), tz = 2f * (X * v.Y - Y * v.X);
            return new V3(v.X + W * tx + Y * tz - Z * ty, v.Y + W * ty + Z * tx - X * tz, v.Z + W * tz + X * ty - Y * tx);
        }
        public static Q4 Mezcla(Q4 a, Q4 b, float t)
        {
            float d = a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W, s = d < 0f ? -1f : 1f, u = 1f - t;
            Q4 q = new Q4(a.X * u + b.X * t * s, a.Y * u + b.Y * t * s, a.Z * u + b.Z * t * s, a.W * u + b.W * t * s);
            float l = (float)Math.Sqrt(q.X * q.X + q.Y * q.Y + q.Z * q.Z + q.W * q.W); if (l < 1e-6f) return Id;
            l = 1f / l; return new Q4(q.X * l, q.Y * l, q.Z * l, q.W * l);
        }
        /// <summary>Giro que lleva el eje Y hacia la direccion dada.</summary>
        public static Q4 DeY(V3 d) { return DeA(new V3(0f, 1f, 0f), d); }
        public static Q4 DeA(V3 a, V3 b)
        {
            a = a.Normal; b = b.Normal; float d = G.Punto(a, b); if (d > 0.99999f) return Id;
            if (d < -0.99999f) return Eje(Math.Abs(a.X) < 0.9f ? G.Cruz(a, new V3(1f, 0f, 0f)) : G.Cruz(a, new V3(0f, 0f, 1f)), Mate.PI);
            V3 c = G.Cruz(a, b); Q4 q = new Q4(c.X, c.Y, c.Z, 1f + d); return Mezcla(q, q, 0f);
        }
    }

    /// <summary>Color sRGB 0..1 mas un canal libre.</summary>
    public struct Tinte
    {
        public float R, G, B, A;
        public Tinte(float r, float g, float b, float a = 1f) { R = r; G = g; B = b; A = a; }
        public static Tinte Hex(string h, uint def = 0xC98F5A)
        {
            uint v = def; if (!string.IsNullOrEmpty(h)) { string s = h[0] == '#' ? h.Substring(1) : h; uint x; if (s.Length == 6 && uint.TryParse(s, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out x)) v = x; }
            return De(v);
        }
        public static Tinte De(uint v) { return new Tinte(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f); }
        public static Tinte Mezcla(Tinte a, Tinte b, float t) { t = Mate.Uno(t); return new Tinte(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t, a.A + (b.A - a.A) * t); }
        /// <summary>Menos que 1 oscurece, mas que 1 aclara hacia blanco.</summary>
        public Tinte Por(float k) { return k <= 1f ? new Tinte(R * k, G * k, B * k, A) : Mezcla(this, new Tinte(1f, 1f, 1f, A), k - 1f); }
        public Tinte ConA(float a) { return new Tinte(R, G, B, a); }
        public float Luz { get { return R * 0.3f + G * 0.59f + B * 0.11f; } }
    }

    public static class G
    {
        public const float Rad = Mate.PI / 180f;
        public static float Punto(V3 a, V3 b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }
        public static V3 Cruz(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
        /// <summary>Largo 1 aunque el vector sea chiquitito (V3.Normal da cero bajo 1e-5).</summary>
        public static V3 Uni(V3 v, V3 def) { double l = Math.Sqrt((double)v.X * v.X + (double)v.Y * v.Y + (double)v.Z * v.Z); if (!(l > 1e-18)) return def; return new V3((float)(v.X / l), (float)(v.Y / l), (float)(v.Z / l)); }
        public static V3 Por(V3 a, V3 b) { return new V3(a.X * b.X, a.Y * b.Y, a.Z * b.Z); }
        public static float Pot(float a, float b) { return (float)Math.Pow(a, b); }
        public static float Raiz(float a) { return a <= 0f ? 0f : (float)Math.Sqrt(a); }
        public static float Abs(float a) { return a < 0f ? -a : a; }
        /// <summary>0 bajo a, 1 sobre b, suave entremedio.</summary>
        public static float Paso(float a, float b, float v) { return Mate.Suave((v - a) / (b - a)); }
        public static float Campana(float d, float ancho) { d /= ancho; return (float)Math.Exp(-d * d); }
        public static float Azar(int n) { uint h = (uint)n * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; h *= 3266489917u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; }
        /// <summary>Ruido suave de una dimension, -1..1.</summary>
        public static float Ruido(float t, int semilla) { int i = (int)Math.Floor(t); float f = Mate.Suave(t - i); return Mate.Mezcla(Azar(i * 31 + semilla * 977), Azar((i + 1) * 31 + semilla * 977), f) * 2f - 1f; }
        public static int Semilla(string s) { int h = 17; if (s != null) for (int i = 0; i < s.Length; i++) h = h * 31 + s[i]; return h & 0x7FFFFFFF; }
    }

    /// <summary>Resorte amortiguado de un valor. Rebota si el freno es bajo.</summary>
    public struct Resorte
    {
        public float X, V;
        public void Paso(float meta, float fuerza, float freno, float dt)
        {
            // pasos chicos: con dt grande un resorte duro explota
            int n = dt > 0.017f ? (int)(dt / 0.0167f) + 1 : 1; float h = dt / n;
            for (int i = 0; i < n; i++) { V += ((meta - X) * fuerza - V * freno) * h; X += V * h; }
            if (float.IsNaN(X) || float.IsNaN(V) || X > 50f || X < -50f) { X = meta; V = 0f; }
        }
    }
}
