using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>Cuatro carriles de flechas al ritmo. dato: sonido;segundos;pose.</summary>
    public sealed class Baile : MiniJuego
    {
        /// <summary>Q: 0 viene, 1 perfecta, 2 bien, 3 se pasó.</summary>
        public struct Flecha { public float T; public int Carril, Q; public float TQ; }
        public const float Vista = 1.75f; public float Perfecto, Bien;
        public readonly List<Flecha> Flechas = new List<Flecha>(); public string Sonido = "", Pose = ""; public float Segundos, Golpe_, Pulso; public int Racha, Mejor, Perfectos, Bienes, Perdidas, Aire;
        /// <summary>Último juicio: 1 perfecto, 2 bien, 3 mal. Último carril apretado, para el paso de baile.</summary>
        public int Juicio, UltimoCarril = -1; public float TJuicio = 9f, TPaso = 9f; public readonly float[] TCarril = { 9f, 9f, 9f, 9f };
        /// <summary>Lugar en pantalla (0..3) de cada carril: A, S, W, D. Cambia si se cruzan.</summary>
        public readonly float[] Lugar = { 0f, 1f, 2f, 3f }; readonly int[] meta = { 0, 1, 2, 3 }; public float Cruce = -1f; int ca, cb, primera, pulsos; bool cruzo; float aturde;
        public float Bpm;
        protected override void Partir()
        {
            Sonido = Texto(0, "cumbia"); Segundos = Mate.Limitar(Numero(1, 24f), 20f, 25.5f); Pose = Texto(2, "t"); Bpm = M(104f, 138f); Perfecto = M(0.060f, 0.043f); Bien = M(0.125f, 0.095f); Golpe_ = 60f / Bpm; int ant = -1;
            for (int k = 3; k * Golpe_ < Segundos - 0.8f; k++)
            {
                float t = k * Golpe_; int c = Az.Entre(0, 4); if (c == ant && Az.Prob(0.6f)) c = (c + 1 + Az.Entre(0, 3)) % 4; Poner(t, c); bool media = Az.Prob(0.32f), doble = Az.Prob(0.14f); int o = Az.Entre(1, 4);
                if (doble && N > 0.6f) Poner(t, (c + o) % 4); else if (media) { c = (c + o) % 4; Poner(t + Golpe_ * 0.5f, c); }
                ant = c;
            }
            if (N > 0.5f) { Cruce = Az.Entre(8f, 15f); ca = Az.Entre(0, 4); cb = (ca + Az.Entre(1, 4)) % 4; }
        }
        void Poner(float t, int c) { Flechas.Add(new Flecha { T = t, Carril = c }); }
        public override float Dura { get { return Segundos; } }
        public override float Queda { get { return Segundos - T; } }
        float Puntos { get { return Perfectos + 0.6f * Bienes - 0.25f * Aire; } }
        public override float Marcador { get { int h = Perfectos + Bienes + Perdidas; return h == 0 ? 50f : Mate.Limitar(100f * Puntos / h, 0f, 100f); } }
        public bool PorCruzar { get { return Cruce > 0f && !cruzo && T > Cruce - 1f; } }
        public int CruceA { get { return ca; } }
        public int CruceB { get { return cb; } }
        protected override void Tick(in Mando m, float dt)
        {
            TJuicio += dt; TPaso += dt; for (int i = 0; i < 4; i++) TCarril[i] += dt; aturde = Math.Max(0f, aturde - dt); Pulso = T / Golpe_ - (float)Math.Floor(T / Golpe_); int p = (int)(T / Golpe_ * 2f); if (p > pulsos) { pulsos = p; Anotar(p % 2 == 0 ? "pulso" : "medio", 0f, 0f, p / 2); }
            if (PorCruzar && T >= Cruce) { cruzo = true; int q = meta[ca]; meta[ca] = meta[cb]; meta[cb] = q; Anotar("cruce"); }
            for (int i = 0; i < 4; i++) Lugar[i] = Mate.Hacia(Lugar[i], meta[i], dt * 6f);
            if (aturde <= 0f) { if (m.ABaja) Pisar(0); if (m.SBaja) Pisar(1); if (m.WBaja) Pisar(2); if (m.DBaja) Pisar(3); }
            for (int i = primera; i < Flechas.Count && Flechas[i].T < T; i++)
            {
                Flecha f = Flechas[i]; if (f.Q != 0) { f.TQ += dt; Flechas[i] = f; if (i == primera && f.TQ > 1f) primera++; continue; }
                if (T - f.T <= Bien) continue; f.Q = 3; f.TQ = 0f; Flechas[i] = f; Perdidas++; Racha = 0; Juicio = 3; TJuicio = 0f; Anotar("sepaso", 0f, 0f, f.Carril);
            }
            if (T >= Segundos) Acabar(100f * Puntos / Math.Max(1, Flechas.Count), Mejor >= 16 ? "Te soltaste entero" : "Se acabó el tema");
        }
        void Pisar(int c)
        {
            TCarril[c] = 0f; UltimoCarril = c; TPaso = 0f; int k = -1; float d = Bien; for (int i = primera; i < Flechas.Count && Flechas[i].T < T + Bien; i++) if (Flechas[i].Q == 0 && Flechas[i].Carril == c && Math.Abs(Flechas[i].T - T) < d) { d = Math.Abs(Flechas[i].T - T); k = i; }
            if (k < 0) { Aire++; Racha = 0; Juicio = 3; TJuicio = 0f; Anotar("aire", 0f, 0f, c); return; }
            Flecha f = Flechas[k]; f.Q = d <= Perfecto ? 1 : 2; f.TQ = 0f; Flechas[k] = f; if (f.Q == 1) Perfectos++; else Bienes++; Racha++; Mejor = Math.Max(Mejor, Racha); Juicio = f.Q; TJuicio = 0f; Anotar(f.Q == 1 ? "perfecto" : "bien", 0f, 0f, c); if (Racha > 0 && Racha % 8 == 0) Anotar("racha", 0f, 0f, Racha);
        }
        public override void Reposar(float dt) { TJuicio += dt; TPaso += dt; for (int i = 0; i < 4; i++) TCarril[i] += dt; }
        public override void Empujon() { aturde = 0.6f; }
    }
}
