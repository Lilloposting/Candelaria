using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Piezas que no van en las celdas: vallas del puente cortado y rampas del canal.</summary>
    public sealed partial class Taller
    {
        /// <summary>Todo lo que se dibuje va a una sola malla con origen propio.</summary>
        Malla Suelta() { Malla m = new Malla(); C = D = L = m; Zona = 0; Az = new Azar(5); Usar(Marco.Mundo); return m; }

        /// <summary>Vallas en las dos puntas de un puente, en ejes del puente.</summary>
        public Malla Vallas(PuenteP p)
        {
            Malla m = Suelta(); Pinta ho = Pinta.De(Tinta.H(0xc4c1b8), Capas.Hormigon), am = Pinta.De(Amarillo), ne = Pinta.De(Negro); for (int s = -1; s <= 1; s += 2)
            {
                float z = s * (p.Largo * 0.5f - 0.7f), k = z / (p.Largo * 0.5f), y = p.Alto * (1f - k * k); Fija(Marco.Mundo.Hijo(0, y, z, s > 0 ? 0f : Mate.PI)); int n = Math.Max(3, (int)(p.Ancho / 2.4f)); float w = p.Ancho / n;
                for (int i = 0; i < n; i++) { float x = -p.Ancho * 0.5f + (i + 0.5f) * w; m.Caja(x, 0, 0, w - 0.12f, 0.35f, 0.6f, ho); m.Caja(x, 0.35f, 0, w - 0.12f, 0.65f, 0.28f, ho); for (int j = 0; j < 4; j++) m.Panel(x - w * 0.36f + j * w * 0.24f, 0.45f, 0.145f, w * 0.24f, 0.42f, (j + i) % 2 == 0 ? am : ne); m.Caja(x, 1.0f, 0, 0.16f, 0.2f, 0.16f, Pinta.De(Tinta.H(0xff9a30)).Emite(1f, CanalTitila, 0.02f), Lados.Todos); }
                for (int i = -1; i <= 1; i += 2) m.Caja(i * 2.6f, 0, 0, 0.14f, 2.9f, 0.14f, Pinta.De(Metal)); m.Caja(0, 1.75f, 0, 6f, 1.15f, 0.10f, Pinta.De(Tinta.H(0xe8792a)), Lados.Todos); Letras.Texto(m, "PUENTE CORTADO", 0, 2.28f, 0.06f, 0.38f, 0.19f, ne, 0, 0, 5.4f); Letras.Texto(m, "DATE LA VUELTA", 0, 1.88f, 0.06f, 0.24f, 0.18f, ne, 0, 0, 5.4f);
            }
            return m;
        }
        /// <summary>Busca las rampas del canal midiendo el suelo a medio talud y las dibuja.</summary>
        public Malla RampasCanal(IMundo w)
        {
            Malla m = Suelta(); foreach (AguaP a in K.Pl.Aguas)
            {
                if (a.Tipo != "canal") continue; for (int lado = -1; lado <= 1; lado += 2) for (int i = 1; i < a.Pts.Count; i++)
                    {
                        V2 u = (a.Pts[i] - a.Pts[i - 1]).Normal, n = u.Derecha * lado; float l = V2.Dist(a.Pts[i], a.Pts[i - 1]), ini = -1f; for (float s = 0f; s <= l + 0.25f; s += 0.25f)
                        {
                            V2 q = a.Pts[i - 1] + u * Math.Min(s, l) + n * (a.Ancho * 0.5f - 2.6f); float y = w.Suelo(q.X, q.Z, -0.4f); bool hay = s <= l && y > -a.Hondo * 0.75f && y < -0.25f; if (hay && ini < 0f) ini = s; if (hay || ini < 0f) continue;
                            if (s - ini > 2f) Rampa(m, a.Pts[i - 1] + u * ((s + ini) * 0.5f - 0.125f) + n * (a.Ancho * 0.5f), Mate.Rumbo(-n), s - ini, 5.2f, a.Hondo); ini = -1f;
                        }
                    }
            }
            return m;
        }
        void Rampa(Malla m, V2 p, float rumbo, float ancho, float largo, float hondo)
        {
            m.M = new Marco(p.Con(0), rumbo); Pinta q = Pinta.De(Tinta.H(0xb4b0a6), Capas.Hormigon), f = q.Por(0.8f); float a = ancho * 0.5f; V3 a0 = new V3(-a, 0.015f, 0), b0 = new V3(a, 0.015f, 0), a1 = new V3(-a, -hondo + 0.02f, largo), b1 = new V3(a, -hondo + 0.02f, largo); m.Cara(a0, a1, b1, b0, q); m.Tri(b0, b1, new V3(a, -hondo, 0), f); m.Tri(new V3(-a, -hondo, 0), a1, a0, f); for (int i = 1; i < 9; i++) { float t = i / 9f; m.Caja(0, -hondo * t + 0.0f, largo * t, ancho * 0.8f, 0.05f, 0.08f, f, Lados.SinPiso); } for (int s = -1; s <= 1; s += 2) m.Viga(new V3(s * (a - 0.08f), 0.8f, 0.3f), new V3(s * (a - 0.08f), 0.8f - hondo, largo), 0.05f, 0.05f, Pinta.De(Fierro));
        }
    }
}
