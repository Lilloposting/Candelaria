using System;

namespace Cande.Vista
{
    public enum ModoParticula : byte { Cartel, Estirada, Piso }

    public struct Particula
    {
        public V3 Pos, Vel; public float Edad, Dura, Tam0, Tam1, Alto, Giro, VelGiro, Peso, Roce, Alfa, Brillo, Suma, Entra, Suelo; public TinteAire Color; public int Forma; public ModoParticula Modo;
        /// <summary>Sigue la luz del ambiente (humo, polvo) en vez de brillar sola.</summary>
        public bool Opaca;
        /// <summary>Entidad a la que va pegada; 0 = ninguna. Pos pasa a ser relativa.</summary>
        public int De; public byte Rebota;
    }

    /// <summary>Partículas en C# puro: un arreglo fijo, sin basura, que termina en una sola malla. Se puede correr y dibujar fuera de Unity.</summary>
    public sealed class MotorParticulas
    {
        public readonly Particula[] P; public int N; public readonly LoteQuads Malla; readonly float[] prof; readonly int[] orden; public TinteAire Ambiente = new TinteAire(0.4f, 0.4f, 0.5f); public RuidoSinte Az = new RuidoSinte(1234);
        /// <summary>Dónde está una entidad ahora; la pone la vista.</summary>
        public Func<int, V3> Donde; public float Cantidad = 1f;
        public MotorParticulas(int max) { P = new Particula[max]; Malla = new LoteQuads(max); prof = new float[max]; orden = new int[max]; }
        public void Limpiar() { N = 0; }
        public void Agregar(in Particula p) { if (N < P.Length) P[N++] = p; else P[(int)(Az.U() * (P.Length - 1))] = p; }
        public void Avanzar(float dt)
        {
            for (int i = 0; i < N; i++)
            {
                P[i].Edad += dt; if (P[i].Edad >= P[i].Dura) { P[i] = P[--N]; i--; continue; }
                if (P[i].Edad < 0f) continue; V3 v = P[i].Vel; v.Y -= P[i].Peso * dt; if (P[i].Roce > 0f) v = v * (float)Math.Exp(-P[i].Roce * dt); V3 q = P[i].Pos + v * dt;
                if (P[i].Rebota > 0 && q.Y < P[i].Suelo && v.Y < 0f) { q.Y = P[i].Suelo; v.Y *= -0.38f; v.X *= 0.55f; v.Z *= 0.55f; P[i].VelGiro *= 0.5f; if (Math.Abs(v.Y) < 0.5f) { v = new V3(0, 0, 0); P[i].Peso = 0f; P[i].VelGiro = 0f; } }
                P[i].Vel = v; P[i].Pos = q; P[i].Giro += P[i].VelGiro * dt;
            }
        }
        /// <summary>Arma la malla del cuadro, de atrás para adelante.</summary>
        public void Armar(V3 cam, V3 der, V3 arr, V3 fre)
        {
            Malla.Empezar(cam, der, arr, fre); for (int i = 0; i < N; i++) { V3 p = P[i].Pos; if (P[i].De != 0 && Donde != null) p = p + Donde(P[i].De); prof[i] = -LoteQuads.Punto(p - cam, fre); orden[i] = i; } Array.Sort(prof, orden, 0, N);
            for (int k = 0; k < N; k++)
            {
                int i = orden[k]; if (P[i].Edad < 0f || prof[k] > -0.15f) continue; float u = P[i].Edad / P[i].Dura, e = P[i].Entra > 0f ? Mate.Uno(P[i].Edad / P[i].Entra) : 1f, sale = Mate.Uno((1f - u) * 2.2f), al = P[i].Alfa * e * sale; if (al <= 0.003f) continue;
                float s = P[i].Tam0 + (P[i].Tam1 - P[i].Tam0) * (1f - (1f - u) * (1f - u)); V3 p = P[i].Pos; if (P[i].De != 0 && Donde != null) p = p + Donde(P[i].De); TinteAire c = P[i].Color; if (P[i].Opaca) c = new TinteAire(Math.Min(1f, c.R * Ambiente.R), Math.Min(1f, c.G * Ambiente.G), Math.Min(1f, c.B * Ambiente.B)); float alto = P[i].Alto <= 0f ? 1f : P[i].Alto;
                switch (P[i].Modo) { case ModoParticula.Piso: Malla.Piso(p, s, P[i].Giro, P[i].Forma, c, al, P[i].Brillo, P[i].Suma); break; case ModoParticula.Estirada: { float l = P[i].Vel.Largo; if (l > 0.05f) Malla.Raya(p, P[i].Vel * (1f / l), s * alto * (0.6f + l * 0.12f), s, P[i].Forma, c, al, P[i].Brillo, P[i].Suma); break; } default: Malla.Cartel(p, s, s * alto, P[i].Giro, P[i].Forma, c, al, P[i].Brillo, P[i].Suma); break; }
            }
        }
    }

    /// <summary>Lluvia: gotas que dan la vuelta dentro de una caja que sigue a la cámara.</summary>
    public sealed class Lluvia
    {
        const float LX = 26f, LY = 15f; readonly V3[] g; public readonly LoteQuads Malla; float cae;
        public Lluvia(int max) { g = new V3[max]; Malla = new LoteQuads(max); RuidoSinte r = new RuidoSinte(77); for (int i = 0; i < max; i++) g[i] = new V3(r.U() * LX, r.U() * LY, r.U() * LX); }
        static float Vuelta(float v, float l) { v %= l; return v < 0f ? v + l : v; }
        public void Armar(float dt, float cuanta, V2 viento, TinteAire color, float alfa, V3 cam, V3 der, V3 arr, V3 fre)
        {
            Malla.Empezar(cam, der, arr, fre); cae += dt; int n = (int)(g.Length * Mate.Uno(cuanta)); const float vel = 17f; V3 dir = new V3(viento.X, -vel, viento.Z).Normal; if (cae > 3000f) cae -= 3000f;
            for (int i = 0; i < n; i++)
            {
                float k = 0.85f + (i & 7) * 0.045f, y = g[i].Y - cae * vel * k; V3 p = new V3(cam.X + Vuelta(g[i].X + cae * viento.X * k - cam.X, LX) - LX * 0.5f, cam.Y + Vuelta(y - cam.Y, LY) - LY * 0.45f, cam.Z + Vuelta(g[i].Z + cae * viento.Z * k - cam.Z, LX) - LX * 0.5f); float d = LoteQuads.Punto(p - cam, fre); if (d < 1.1f) continue;
                float a = alfa * Mate.Uno((d - 1.1f) / 3f) * Mate.Uno((LX * 0.5f - (p - cam).XZ.Largo) / 3f); if (a > 0.01f) Malla.Raya(p, dir, 0.24f + (i & 3) * 0.05f, 0.007f + d * 0.0009f, AtlasEfectos.Raya, color, a, 1f, 0.55f);
            }
        }
    }
}
