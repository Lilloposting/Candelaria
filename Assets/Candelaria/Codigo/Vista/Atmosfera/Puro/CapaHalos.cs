using System;
using System.Collections.Generic;

namespace Cande.Vista
{
    /// <summary>
    /// Lo que se ve de cada luz aunque no tenga una luz real: halo, cono en el aire, poza en el suelo (se apaga a medida que la luz real entra, y no va si la fuente es SoloHalo), focos de autos, polillas, y los bancos de niebla. C# puro.
    /// </summary>
    public sealed class CapaHalos
    {
        public readonly LoteQuads Malla; readonly LoteQuads m; public float Tiempo, Niebla, Llueve; public int Calidad = 2; public TinteAire Bruma = TinteAire.Hex(0x1a2032);
        public CapaHalos(int max) { m = Malla = new LoteQuads(max); }
        static float Vuelta(float v, float l) { v %= l; return v < 0f ? v + l : v; }
        /// <summary>Halos, conos, pozas de mentira, polillas y bancos de Niebla del cuadro.</summary>
        public void Armar(PresupuestoLuces luces, V3 cam, V3 der, V3 arr, V3 fre)
        {
            m.Empezar(cam, der, arr, fre); float lejos = Calidad <= 0 ? 70f : Calidad == 1 ? 110f : 160f, denso = 1f + Niebla * 1.3f + Llueve * 0.5f, haz = 0.045f + 0.13f * Niebla + 0.06f * Llueve, conoMax = Calidad <= 0 ? 45f : 90f; Bancos(cam); List<FuenteLuz> l = luces.Fuentes; int polillas = 0;
            for (int i = 0; i < l.Count; i++)
            {
                FuenteLuz f = l[i]; if (f.Prendida < 0.02f || m.N > m.Max - 12) continue; V3 v = f.Pos - cam; float d = v.Largo; if (d > lejos || LoteQuads.Punto(v, fre) < -6f || d < 0.4f) continue; float k = f.Prendida * Mate.Uno((lejos - d) / (lejos * 0.25f)), cerca = Mate.Uno((d - 0.5f) / 1.5f); V3 a = f.Pos - v * (Math.Min(0.35f, d * 0.3f) / d); TinteAire b = TinteAire.Mezcla(f.Color, new TinteAire(1f, 1f, 1f), 0.35f);
                switch (f.Tipo)
                {
                    case TipoLuz.Foco:
                        m.Cartel(a, 1.25f * denso, 1.25f * denso, 0f, AtlasEfectos.Halo, f.Color, 0.42f * k * cerca, 1.5f, 1f); m.Cartel(a, 0.34f, 0.34f, 0f, AtlasEfectos.Halo, b, 0.95f * k * cerca, 3.2f, 3f);
                        { float lejosCono = Mate.Uno((conoMax - d) / 25f); if (lejosCono > 0f) { float alto = Math.Max(1f, f.Pos.Y - f.Suelo) * 0.5f; m.Raya(f.Pos - new V3(0f, alto, 0f), new V3(0f, 1f, 0f), alto, alto * 1.15f, AtlasEfectos.Cono, f.Color, haz * k * lejosCono * Mate.Uno((d - 3f) / 6f), 1f, 1f); } }
                        if (!f.SoloHalo && f.Real < 0.98f) m.Piso(new V3(f.Pos.X, f.Suelo + 0.05f, f.Pos.Z), 7.2f, 0f, AtlasEfectos.Poza, f.Color, 0.30f * k * (1f - f.Real), 0.42f, 1f);
                        if (d < 22f && polillas < 3 && Calidad > 0 && Llueve < 0.3f) { polillas++; for (int j = 0; j < 3; j++) { float t = Tiempo * (1.7f + j * 0.6f) + f.Fase + j * 2f; m.Cartel(f.Pos + new V3(Mate.Sen(t) * (0.35f + 0.2f * Mate.Sen(t * 1.7f)), -0.25f + 0.22f * Mate.Sen(t * 2.3f + j), Mate.Cos(t * 1.2f) * 0.4f), 0.045f * (0.25f + 0.75f * Math.Abs(Mate.Sen(Tiempo * 21f + j * 1.3f))), 0.045f, Mate.Sen(t) * 0.7f, AtlasEfectos.Polilla, new TinteAire(1f, 0.93f, 0.78f), 0.9f * k, 0.9f, 0f); } }
                        break;
                    case TipoLuz.Letrero: m.Cartel(a, f.Alcance * 0.17f * denso, f.Alcance * 0.13f * denso, 0f, AtlasEfectos.Halo, f.Color, 0.26f * k * cerca, 1.1f, 1f); if (!f.SoloHalo && f.Real < 0.98f) m.Piso(new V3(f.Pos.X, f.Suelo + 0.05f, f.Pos.Z), f.Alcance * 0.42f, 0f, AtlasEfectos.Poza, f.Color, 0.20f * k * (1f - f.Real), 0.4f, 1f); break;
                    case TipoLuz.Semaforo: m.Cartel(a, 0.45f * denso, 0.45f * denso, 0f, AtlasEfectos.Halo, f.Color, 0.75f * k * cerca, 1.8f, 3f); break;
                    case TipoLuz.Vela: m.Cartel(a, 0.42f, 0.42f, 0f, AtlasEfectos.Halo, f.Color, 0.55f * k * cerca, 1.5f, 1f); break;
                    case TipoLuz.Auto:
                        {
                            V3 lado = new V3(f.Dir.Z, 0f, -f.Dir.X).Normal; float de = LoteQuads.Punto(f.Dir, v * (-1f / d)); float fr = Mate.Uno(de * 1.3f + 0.15f), at = Mate.Uno(-de * 1.3f + 0.1f); V3 cola = f.Pos - new V3(f.Dir.X, 0f, f.Dir.Z).Normal * 4.3f + new V3(0f, 0.12f, 0f);
                            for (int j = -1; j <= 1; j += 2) { if (fr > 0.02f) { V3 q = f.Pos + lado * (0.62f * j) - v * (0.2f / d); m.Cartel(q, 0.25f + 0.75f * fr * denso, 0.25f + 0.55f * fr * denso, 0f, AtlasEfectos.Halo, b, 0.85f * k * fr * cerca, 2.6f, 3f); } if (at > 0.02f) m.Cartel(cola + lado * (0.62f * j), 0.36f * denso, 0.30f * denso, 0f, AtlasEfectos.Halo, new TinteAire(1f, 0.14f, 0.08f), 0.65f * k * at, 1.6f, 3f); }
                            if (!f.SoloHalo && f.Real < 0.98f) m.Piso(new V3(f.Pos.X + f.Dir.X * 6f, f.Suelo + 0.05f, f.Pos.Z + f.Dir.Z * 6f), 5.5f, 0f, AtlasEfectos.Poza, f.Color, 0.25f * k * (1f - f.Real), 0.4f, 1f); break;
                        }
                    case TipoLuz.Linterna: { float de = Mate.Uno(LoteQuads.Punto(f.Dir, v * (-1f / d)) * 1.4f); m.Cartel(a, 0.12f + 0.5f * de, 0.12f + 0.5f * de, 0f, AtlasEfectos.Halo, f.Color, (0.25f + 0.65f * de) * k * cerca, 2f, 1f); break; }
                    case TipoLuz.Destello: m.Cartel(a, f.Alcance * 0.12f, f.Alcance * 0.12f, 0f, AtlasEfectos.Halo, f.Color, 0.6f * k, 2.5f, 1f); break;
                }
            }
        }
        /// <summary>Bancos de niebla bajos que pasan caminando.</summary>
        void Bancos(V3 cam)
        {
            if (Niebla < 0.05f) return; int n = Calidad <= 0 ? 6 : Calidad == 1 ? 10 : 16; TinteAire c = Bruma; const float caja = 64f;
            for (int i = 0; i < n; i++) { float px = i * 37.3f + Tiempo * (0.5f + (i % 3) * 0.2f), pz = i * 53.9f - Tiempo * 0.35f; px = Vuelta(px - cam.X, caja) - caja * 0.5f; pz = Vuelta(pz - cam.Z, caja) - caja * 0.5f; float r = new V2(px, pz).Largo, al = Mate.Uno((r - 5f) / 8f) * Mate.Uno((caja * 0.5f - r) / 8f) * 0.17f * Niebla; if (al < 0.01f) continue; m.Cartel(new V3(cam.X + px, cam.Y - 0.6f + (i % 4) * 0.5f, cam.Z + pz), 8f + (i % 5) * 1.6f, 2.4f + (i % 3) * 0.7f, 0f, AtlasEfectos.Poza, c, al, 1f, 0f); }
        }
    }
}
