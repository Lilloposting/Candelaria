using System;

namespace Cande
{
    /// <summary>Punto en el suelo. X = este, Z = NORTE (ejes de Unity). Ojo: mapa.json usa z = sur; el cargador le cambia el signo.</summary>
    public struct V2 : IEquatable<V2>
    {
        public float X, Z;
        public V2(float x, float z) { X = x; Z = z; }
        public float Largo { get { return (float)Math.Sqrt(X * X + Z * Z); } }
        public float Largo2 { get { return X * X + Z * Z; } }
        public V2 Normal { get { float l = Largo; return l > 1e-5f ? new V2(X / l, Z / l) : new V2(0, 0); } }
        /// <summary>Giro de 90 grados a la derecha.</summary>
        public V2 Derecha { get { return new V2(Z, -X); } }
        public static V2 operator +(V2 a, V2 b) { return new V2(a.X + b.X, a.Z + b.Z); }
        public static V2 operator -(V2 a, V2 b) { return new V2(a.X - b.X, a.Z - b.Z); }
        public static V2 operator -(V2 a) { return new V2(-a.X, -a.Z); }
        public static V2 operator *(V2 a, float k) { return new V2(a.X * k, a.Z * k); }
        public static float Punto(V2 a, V2 b) { return a.X * b.X + a.Z * b.Z; }
        public static float Cruz(V2 a, V2 b) { return a.X * b.Z - a.Z * b.X; }
        public static float Dist(V2 a, V2 b) { return (a - b).Largo; }
        public static float Dist2(V2 a, V2 b) { return (a - b).Largo2; }
        public static V2 Mezcla(V2 a, V2 b, float t) { return a + (b - a) * t; }
        public V3 Con(float y) { return new V3(X, y, Z); }
        public bool Equals(V2 o) { return X == o.X && Z == o.Z; }
        public override bool Equals(object o) { return o is V2 && Equals((V2)o); }
        public override int GetHashCode() { return X.GetHashCode() * 397 ^ Z.GetHashCode(); }
        public override string ToString() { return "(" + X.ToString("0.0") + "," + Z.ToString("0.0") + ")"; }
    }

    /// <summary>Punto en el mundo, ejes de Unity: X este, Y arriba, Z norte. 1 unidad = 1 metro.</summary>
    public struct V3 : IEquatable<V3>
    {
        public float X, Y, Z;
        public V3(float x, float y, float z) { X = x; Y = y; Z = z; }
        public V2 XZ { get { return new V2(X, Z); } }
        public float Largo { get { return (float)Math.Sqrt(X * X + Y * Y + Z * Z); } }
        public V3 Normal { get { float l = Largo; return l > 1e-5f ? this * (1f / l) : new V3(0, 0, 0); } }
        public static V3 operator +(V3 a, V3 b) { return new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z); }
        public static V3 operator -(V3 a, V3 b) { return new V3(a.X - b.X, a.Y - b.Y, a.Z - b.Z); }
        public static V3 operator *(V3 a, float k) { return new V3(a.X * k, a.Y * k, a.Z * k); }
        public static float Dist(V3 a, V3 b) { return (a - b).Largo; }
        public static V3 Mezcla(V3 a, V3 b, float t) { return a + (b - a) * t; }
        public bool Equals(V3 o) { return X == o.X && Y == o.Y && Z == o.Z; }
        public override bool Equals(object o) { return o is V3 && Equals((V3)o); }
        public override int GetHashCode() { return (X.GetHashCode() * 397 ^ Y.GetHashCode()) * 397 ^ Z.GetHashCode(); }
        public override string ToString() { return "(" + X.ToString("0.0") + "," + Y.ToString("0.0") + "," + Z.ToString("0.0") + ")"; }
    }

    public static class Mate
    {
        public const float PI = 3.14159265f, DosPI = 6.28318531f;
        public static float Limitar(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
        public static int Limitar(int v, int a, int b) { return v < a ? a : v > b ? b : v; }
        public static float Uno(float v) { return Limitar(v, 0f, 1f); }
        public static float Mezcla(float a, float b, float t) { return a + (b - a) * t; }
        public static float Hacia(float v, float meta, float paso) { return v < meta ? Math.Min(v + paso, meta) : Math.Max(v - paso, meta); }
        public static float Suave(float t) { t = Uno(t); return t * t * (3f - 2f * t); }
        /// <summary>Acercamiento exponencial independiente del dt.</summary>
        public static float Amort(float v, float meta, float vel, float dt) { return meta + (v - meta) * (float)Math.Exp(-vel * dt); }
        public static float Sen(float a) { return (float)Math.Sin(a); }
        public static float Cos(float a) { return (float)Math.Cos(a); }
        /// <summary>Rumbo en radianes: 0 mira al norte (+Z) y crece hacia el este (+X), igual que el yaw de Unity.</summary>
        public static float Rumbo(V2 d) { return (float)Math.Atan2(d.X, d.Z); }
        public static V2 Dir(float rumbo) { return new V2(Sen(rumbo), Cos(rumbo)); }
        public static float Angulo(float a) { while (a > PI) a -= DosPI; while (a < -PI) a += DosPI; return a; }
        public static float DifAngulo(float de, float a) { return Angulo(a - de); }
        public static float GirarHacia(float de, float a, float paso) { float d = DifAngulo(de, a); return Angulo(de + Limitar(d, -paso, paso)); }
        public static float MezclaAngulo(float a, float b, float t) { return Angulo(a + DifAngulo(a, b) * t); }
        /// <summary>Distancia de p al segmento a-b y parámetro t (0..1) del punto más cercano.</summary>
        public static float DistSegmento(V2 p, V2 a, V2 b, out float t)
        {
            V2 d = b - a; float l2 = d.Largo2;
            t = l2 < 1e-6f ? 0f : Uno(V2.Punto(p - a, d) / l2);
            return V2.Dist(p, a + d * t);
        }
    }
}
