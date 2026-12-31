using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>Apuntar, cargar y soltar. dato: vasos;tiros;aciertos del rival (-1 = no se sabe);rival.</summary>
    public sealed class Beerpong : MiniJuego
    {
        public enum Turno : byte { Apunta, Vuela, Rival }
        public struct Vaso { public float X; public int Fila; public bool Fuera; }
        /// <summary>Fuerza que pide cada fila: la de tres, la de dos y la del fondo.</summary>
        public static readonly float[] Fuerzas = { 0.50f, 0.66f, 0.82f };
        public const float PorTiro = 6f, Vuelo = 0.62f, Sube = 1.05f;
        public readonly List<Vaso> Vasos = new List<Vaso>(); public int Tiros, Hechos, Metidos, AciertosRival, MetioRival; public string Rival = ""; public bool RivalSeVe { get { return AciertosRival >= 0; } }
        public Turno Q; public float TQ, Mira, Vaiven, Fuerza, ErrorFuerza; public bool Carga;
        /// <summary>Último tiro: dónde cayó, si entró y en qué vaso.</summary>
        public float UltX, UltF; public bool UltDentro; public int UltVaso = -1; public bool RivalMetio;
        float f1, f2, amp, tcarga; bool[] planRival = new bool[0];

        protected override void Partir()
        {
            int v = Mate.Limitar((int)Numero(0, 6f), 1, 6); Tiros = Mate.Limitar((int)Numero(1, 4f), 1, 6); AciertosRival = (int)Numero(2, -1f); Rival = Texto(3, "anfitrion_after");
            float[] xs = { -1f, 0f, 1f, -0.5f, 0.5f, 0f }; int[] fs = { 0, 0, 0, 1, 1, 2 }; for (int i = 0; i < v; i++) Vasos.Add(new Vaso { X = xs[i], Fila = fs[i] });
            f1 = Az.F() * 6.28f; f2 = Az.F() * 6.28f; amp = M(0.40f, 0.78f); ErrorFuerza = M(0.065f, 0.044f); planRival = new bool[Tiros]; int n = Mate.Limitar(AciertosRival, 0, Tiros); for (int i = 0; i < n; i++) planRival[i] = true; Az.Barajar(planRival); Mira = Az.Entre(-0.8f, 0.8f);
        }
        public override float Queda { get { return Q == Turno.Apunta ? PorTiro - TQ : -1f; } }
        public override float Dura { get { return PorTiro; } }
        public override float Marcador { get { return 100f * Metidos / Tiros; } }
        public override float Resultado { get { if (Arranco) return 0f; if (!RivalSeVe) return Metidos * 2 >= Tiros ? 1f : 0.5f; return Metidos > MetioRival ? 1f : Metidos == MetioRival ? 0.5f : 0f; } }
        public float X { get { return Mira + Vaiven; } }
        /// <summary>Fila que alcanza esta fuerza, o -1.</summary>
        public int FilaDe(float f) { for (int i = 0; i < 3; i++) if (Math.Abs(f - Fuerzas[i]) <= ErrorFuerza) return i; return -1; }
        /// <summary>Vaso que se tomaría con esta mira y esta fuerza, o -1.</summary>
        public int VasoDe(float x, float f) { int fila = FilaDe(f), r = -1; float d = 0.5f; for (int i = 0; i < Vasos.Count; i++) { Vaso v = Vasos[i]; if (v.Fuera || v.Fila != fila) continue; float q = Math.Abs(v.X - x); if (q < d) { d = q; r = i; } } return r; }
        protected override void Tick(in Mando m, float dt)
        {
            TQ += dt; Vaiven = amp * (0.72f * Mate.Sen(T * 2.1f + f1) + 0.28f * Mate.Sen(T * 3.7f + f2));
            switch (Q)
            {
                case Turno.Apunta:
                    Mira = Mate.Limitar(Mira + m.Lado * 1.7f * dt + m.MovX * 5.2f, -1.7f, 1.7f);
                    if (!Carga && m.AccionBaja) { Carga = true; tcarga = 0f; Anotar("carga", 600f, 560f); }
                    if (Carga) { tcarga += dt; float u = tcarga / Sube % 2f; Fuerza = u < 1f ? u : 2f - u; if (m.AccionSube || !m.Accion && tcarga > 0.02f) Tirar(); }
                    if (Q == Turno.Apunta && TQ >= PorTiro) Tirar();
                    break;
                case Turno.Vuela:
                    if (TQ < Vuelo) break; Hechos++; if (UltDentro) { Vaso v = Vasos[UltVaso]; v.Fuera = true; Vasos[UltVaso] = v; Metidos++; Anotar("adentro", 600f + v.X * 100f, 330f, Metidos); } else Anotar(UltF < Fuerzas[0] - ErrorFuerza ? "corto" : UltF > Fuerzas[2] + ErrorFuerza ? "largo" : "borde", 600f + UltX * 100f, 340f); Q = Turno.Rival; TQ = 0f; break;
                case Turno.Rival:
                    if (TQ < 0.95f) break; if (RivalSeVe) { RivalMetio = planRival[Hechos - 1]; if (RivalMetio) { MetioRival++; Anotar("rival", 300f, 480f); } }
                    if (Hechos >= Tiros || T > 30.8f) Acabar(100f * Metidos / Tiros, Metidos == 0 ? "Ni una" : "Metiste " + Metidos + " de " + Tiros); else { Q = Turno.Apunta; TQ = 0f; Fuerza = 0f; } break;
            }
        }
        void Tirar() { Carga = false; UltX = X; UltF = Fuerza; UltVaso = VasoDe(UltX, UltF); UltDentro = UltVaso >= 0; Q = Turno.Vuela; TQ = 0f; Anotar("tiro", 600f + UltX * 80f, 560f); }
        public override void Empujon() { if (Q == Turno.Apunta && Carga) Tirar(); }
    }
}
