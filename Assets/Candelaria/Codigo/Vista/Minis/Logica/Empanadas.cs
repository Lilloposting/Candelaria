using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>Palmada a las manos ladronas y no a la de la señora. dato: empanadas;segundos;ladrón estrella.</summary>
    public sealed class Empanadas : MiniJuego
    {
        /// <summary>Q: 0 por salir, 1 afuera, 2 palmada, 3 se fue con una, 4 se fue sin nada.</summary>
        public struct Garra { public float T, Dura, TQ; public int Lugar, Q, Color; public bool Senora, Amague, Estrella; }
        public const int Lugares = 6; public readonly List<Garra> Garras = new List<Garra>(); public int Total, Quedan, Elegido = 1; public float Segundos, TPalmada = 9f, TChancla = 9f; public string Estrella = ""; public int UltimoLugar = -1; public bool ConMouse;
        /// <summary>Momentos en que el ladrón estrella se asoma a mirar.</summary>
        public readonly List<float> Asomadas = new List<float>(); int primera; float bloqueo;
        public static float X(int l) { return 330f + 270f * (l % 3); }
        public static float Y(int l) { return 230f + 230f * (l / 3); }
        protected override void Partir()
        {
            Total = Quedan = Math.Max(1, (int)Numero(0, 10f)); Segundos = Mate.Limitar(Numero(1, 22f), 20f, 23.5f); Estrella = Texto(2, "beals"); float cada = M(1.00f, 0.90f), dura = M(1.14f, 1.05f), t = 0.9f; float[] libre = new float[Lugares]; float estrella = Az.Entre(4.5f, 6.5f); int ant = -1;
            while (t < Segundos - dura * 0.8f)
            {
                float a = Az.F(), b = Az.F(), c = Az.F(); int l = Libre(libre, t, ant), col = Az.Entre(0, 5);
                if (t >= estrella && t + 0.6f < Segundos - dura) { Asomadas.Add(t); estrella = t + Az.Entre(6f, 7.5f); int l2 = Libre(libre, t, l); Poner(libre, t + 0.6f, dura * 1.05f, l, 9, false, false, true); Poner(libre, t + 0.62f, dura * 1.05f, l2, 9, false, false, true); t += 0.6f + cada * 1.5f; ant = l2; continue; }
                if (a < 0.18f) Poner(libre, t, dura, l, col, true, false, false);
                else if (a < 0.30f) { Poner(libre, t, 0.34f, l, col, false, true, false); int o = l % 3 == 2 ? l - 1 : l % 3 == 0 ? l + 1 : b < 0.5f ? l - 1 : l + 1; if (libre[o] > t + 0.42f) o = Libre(libre, t + 0.42f, l); Poner(libre, t + 0.42f, dura, o, col, false, false, false); l = o; }
                else { Poner(libre, t, dura, l, col, false, false, false); if (N > 0.5f && b < 0.07f) Poner(libre, t + 0.12f, dura, Libre(libre, t, l), (col + 1) % 5, c < 0.18f, false, false); }
                ant = l; t += cada * Mate.Mezcla(0.82f, 1.18f, c);
            }
            Garras.Sort((x, y) => x.T.CompareTo(y.T));
        }
        int Libre(float[] libre, float t, int menos) { int l = Az.Entre(0, Lugares); for (int i = 0; i < Lugares; i++) { int k = (l + i) % Lugares; if (k != menos && libre[k] <= t) return k; } return l; }
        void Poner(float[] libre, float t, float dura, int l, int color, bool sra, bool amague, bool estrella) { Garras.Add(new Garra { T = t, Dura = dura, Lugar = l, Color = color, Senora = sra, Amague = amague, Estrella = estrella }); libre[l] = t + dura + 0.35f; }
        public override float Dura { get { return Segundos; } }
        public override float Queda { get { return Segundos - T; } }
        public override float Marcador { get { return Mate.Limitar(10f * Quedan, 0f, 100f); } }
        /// <summary>Segundos que lleva asomado el ladrón estrella, o -1.</summary>
        public float Mirando { get { foreach (float a in Asomadas) if (T >= a && T < a + 0.6f) return T - a; return -1f; } }
        public static int LugarEn(float x, float y) { for (int i = 0; i < Lugares; i++) if (Math.Abs(x - X(i)) < 128f && Math.Abs(y - Y(i)) < 108f) return i; return -1; }
        protected override void Tick(in Mando m, float dt)
        {
            TPalmada += dt; TChancla += dt; bloqueo = Math.Max(0f, bloqueo - dt);
            if (m.HayPuntero && (m.MovX != 0f || m.MovY != 0f || m.Clic)) { int l = LugarEn(m.PunX, m.PunY); ConMouse = true; if (l >= 0) Elegido = l; }
            if (m.ABaja || m.DBaja || m.WBaja || m.SBaja) { ConMouse = false; int c = Elegido % 3, f = Elegido / 3; c = Mate.Limitar(c + (m.DBaja ? 1 : 0) - (m.ABaja ? 1 : 0), 0, 2); f = m.WBaja ? 0 : m.SBaja ? 1 : f; Elegido = f * 3 + c; }
            for (int i = primera; i < Garras.Count && Garras[i].T <= T; i++)
            {
                Garra g = Garras[i]; if (g.Q == 0) { g.Q = 1; g.TQ = 0f; Garras[i] = g; Anotar(g.Senora ? "senora" : "garra", X(g.Lugar), Y(g.Lugar), g.Lugar); continue; }
                g.TQ += dt; if (g.Q == 1 && g.TQ >= g.Dura) { g.Q = g.Senora || g.Amague ? 4 : 3; g.TQ = 0f; if (g.Q == 3) { Quedan--; Anotar("robo", X(g.Lugar), Y(g.Lugar), Quedan); } } Garras[i] = g; if (i == primera && g.Q > 1 && g.TQ > 0.6f) primera++;
            }
            if (m.AccionBaja && bloqueo <= 0f) { int l = m.Clic && m.HayPuntero ? LugarEn(m.PunX, m.PunY) : Elegido; if (l >= 0) Palmada(l); }
            if (Quedan <= 0) { Quedan = 0; Acabar(0f, "No quedó ni una"); } else if (T >= Segundos) Acabar(10f * Quedan, "Quedaron " + Quedan);
        }
        void Palmada(int l)
        {
            UltimoLugar = l; TPalmada = 0f; bloqueo = 0.16f;
            for (int i = primera; i < Garras.Count && Garras[i].T <= T; i++)
            {
                Garra g = Garras[i]; if (g.Q != 1 || g.Lugar != l) continue; g.Q = 2; g.TQ = 0f; Garras[i] = g;
                if (g.Senora) { Quedan--; TChancla = 0f; bloqueo = 0.5f; Anotar("chancla", X(l), Y(l), Quedan); } else Anotar("palmada", X(l), Y(l), l); return;
            }
            bloqueo = 0.24f; Anotar("mesa", X(l), Y(l));
        }
        public override void Reposar(float dt) { TPalmada += dt; TChancla += dt; for (int i = primera; i < Garras.Count && Garras[i].T <= T; i++) { Garra g = Garras[i]; g.TQ += dt; if (g.Q == 1) { g.Q = 4; g.TQ = 0f; } Garras[i] = g; } }
        public override void Empujon() { if (bloqueo <= 0f) Palmada(Elegido); }
    }
}
