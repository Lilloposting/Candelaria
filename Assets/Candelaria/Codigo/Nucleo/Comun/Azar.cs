using System.Collections.Generic;

namespace Cande
{
    /// <summary>Azar con semilla, igual en todas las máquinas. Nunca usar UnityEngine.Random ni System.Random dentro del Nucleo.</summary>
    public sealed class Azar
    {
        uint s;
        public Azar(int semilla) { s = (uint)semilla * 2654435761u ^ 0x9E3779B9u; if (s == 0) s = 1; for (int i = 0; i < 4; i++) Sig(); }
        uint Sig() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        /// <summary>[0,1)</summary>
        public float F() { return (Sig() >> 8) * (1f / 16777216f); }
        public float Entre(float a, float b) { return a + (b - a) * F(); }
        /// <summary>[a,b)</summary>
        public int Entre(int a, int b) { return b <= a ? a : a + (int)(Sig() % (uint)(b - a)); }
        public bool Prob(float p) { return F() < p; }
        public T Uno<T>(IList<T> l) { return l[Entre(0, l.Count)]; }
        public void Barajar<T>(IList<T> l) { for (int i = l.Count - 1; i > 0; i--) { int j = Entre(0, i + 1); T t = l[i]; l[i] = l[j]; l[j] = t; } }
        /// <summary>Elige un índice según pesos.</summary>
        public int Peso(IList<float> pesos)
        {
            float tot = 0; for (int i = 0; i < pesos.Count; i++) tot += pesos[i];
            float r = F() * tot; for (int i = 0; i < pesos.Count; i++) { r -= pesos[i]; if (r < 0) return i; }
            return pesos.Count - 1;
        }
        public V2 EnCirculo(float radio) { float a = F() * Mate.DosPI, r = (float)System.Math.Sqrt(F()) * radio; return Mate.Dir(a) * r; }
        public Azar Hijo(int sal) { return new Azar((int)(Sig() ^ (uint)sal * 2246822519u)); }
    }
}
