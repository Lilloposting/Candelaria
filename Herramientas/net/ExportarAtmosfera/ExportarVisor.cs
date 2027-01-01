using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cande.Vista;

namespace Cande.Pruebas
{
    /// <summary>Exporta escenas completas (cielo, luces, halos, lluvia, partículas y curadera) para verlas en un navegador con el mismo código que usa el juego.</summary>
    public static partial class ExportarAtmosfera
    {
        static string N(float v) { return float.IsNaN(v) ? "0" : v.ToString("0.######", CultureInfo.InvariantCulture); }
        static string Ar(params float[] v) { StringBuilder s = new StringBuilder("["); for (int i = 0; i < v.Length; i++) { if (i > 0) s.Append(','); s.Append(N(v[i])); } return s.Append(']').ToString(); }
        static string Li(TinteAire t, float w = 1f) { TinteAire l = t.Lineal; return Ar(l.R, l.G, l.B, w); }
        static string Ve(V3 v, float w = 0f) { return Ar(v.X, v.Y, v.Z, w); }
        static void Bruto(string f, LoteQuads q) { using (BinaryWriter w = new BinaryWriter(File.Create(f))) for (int i = 0; i < q.N * 4; i++) { VerticeQuad v = q.Vs[i]; w.Write(v.X); w.Write(v.Y); w.Write(v.Z); w.Write(v.R); w.Write(v.G); w.Write(v.B); w.Write(v.A); w.Write(v.U); w.Write(v.V); w.Write(v.Brillo); w.Write(v.Suma); } }

        sealed class Toma { public string Nombre = ""; public float Hora = 4.12f, Llueve, Niebla, Corte, Curadera, Rayo, T = 3f; public V3 Cam = new V3(-1.2f, 1.9f, -9f), Mira = new V3(0.6f, 1.6f, 6f); public bool Calle = true, Efectos, Ciudad = false; public float Fov = 62f; public Fugaz Fugaz; public string[] Lanza = new string[0]; public V3[] En = new V3[0]; public float[] Hace = new float[0], Cuanto = new float[0]; }

        /// <summary>Las fuentes de la calle de prueba: postes cada 22 m a los dos lados, dos letreros, un auto, un semáforo y una linterna.</summary>
        static PresupuestoLuces LucesCalle(bool conCalle)
        {
            PresupuestoLuces l = new PresupuestoLuces(24); if (!conCalle) return l; TinteAire cal = new TinteAire(1f, 0.71f, 0.34f);
            for (int i = -2; i < 9; i++) l.Agregar(new FuenteLuz { Tipo = TipoLuz.Foco, Pos = new V3(i % 2 == 0 ? -4.6f : 4.6f, 6f, i * 17f), Color = cal, Alcance = 18f, Fuerza = 34f, Suelo = 0f });
            l.Agregar(new FuenteLuz { Tipo = TipoLuz.Letrero, Pos = new V3(7.4f, 3.4f, 12f), Color = TinteAire.Hex(0xff4fb0), Alcance = 11f, Fuerza = 6.5f }); l.Agregar(new FuenteLuz { Tipo = TipoLuz.Letrero, Pos = new V3(-7.4f, 3.2f, 24f), Color = TinteAire.Hex(0x55e0c0), Alcance = 11f, Fuerza = 6.5f });
            l.Agregar(new FuenteLuz { Tipo = TipoLuz.Auto, Pos = new V3(-2f, 0.72f, 19f), Dir = new V3(0.05f, -0.10f, -1f).Normal, Color = TinteAire.Hex(0xfdfed6), Alcance = 26f, Fuerza = 70f }); l.Agregar(new FuenteLuz { Tipo = TipoLuz.Semaforo, Pos = new V3(5f, 4.6f, 46f), Color = TinteAire.Hex(0xff3b30), Alcance = 3f, Fuerza = 1f }); return l;
        }
        static void Visor(string dir) { Texturas(dir); Escribir(dir, TomasDePrueba(), t => LucesCalle(t.Calle)); }
        static void Texturas(string dir)
        {
            File.WriteAllBytes(Path.Combine(dir, "atlas.bin"), AtlasEfectos.Crear()); File.WriteAllBytes(Path.Combine(dir, "nubes.bin"), TexturasCielo.Nubes(256)); File.WriteAllBytes(Path.Combine(dir, "cerros.bin"), TexturasCielo.Cerros(4096, 128));
        }
        static List<Toma> TomasDePrueba()
        {
            List<Toma> tomas = new List<Toma>
            {
                new Toma { Nombre = "noche" }, new Toma { Nombre = "noche_lluvia", Llueve = 1f }, new Toma { Nombre = "noche_niebla", Niebla = 1f }, new Toma { Nombre = "noche_corte", Corte = 1f }, new Toma { Nombre = "noche_curado", Curadera = 95f, T = 5f }, new Toma { Nombre = "hora_azul", Hora = 6.05f }, new Toma { Nombre = "alba", Hora = 6.62f }, new Toma { Nombre = "sale_sol", Hora = 7.03f }, new Toma { Nombre = "dia", Hora = 7.6f }, new Toma { Nombre = "rayo", Llueve = 1f, Rayo = 0.9f },
                new Toma { Nombre = "cielo_noche", Calle = false, Cam = new V3(0, 2, 0), Mira = new V3(-6f, 6.4f, 8f) }, new Toma { Nombre = "cielo_este", Calle = false, Cam = new V3(0, 2, 0), Mira = new V3(10f, 4.4f, 2f) }, new Toma { Nombre = "cielo_ciudad", Calle = false, Cam = new V3(0, 2, 0), Mira = new V3(-8f, 5f, -7f) }, new Toma { Nombre = "cielo_alba", Calle = false, Hora = 6.7f, Cam = new V3(0, 2, 0), Mira = new V3(10f, 4.2f, 2f) }, new Toma { Nombre = "cielo_sol", Calle = false, Hora = 7.13f, Cam = new V3(0, 2, 0), Mira = new V3(10f, 4.2f, 2f) }, new Toma { Nombre = "cielo_dia", Calle = false, Hora = 8f, Cam = new V3(0, 2, 0), Mira = new V3(-6f, 6f, 8f) },
            };
            // el cielo de noche: la vía láctea arriba y su centro sobre la cordillera, la luna, una fugaz, la curadera, la niebla, la lluvia, el corte y cómo se apaga al amanecer
            Func<float, float, V3> hacia = (r, a) => new V3(0, 2, 0) + CieloNocturno.Hacia(r, a) * 10f; V3 o = new V3(0, 2, 0);
            Fugaz fu = new Fugaz { Desde = CieloNocturno.Hacia(214f, 46f), Hasta = CieloNocturno.Hacia(196f, 33f), Avance = 0.55f, Brillo = 1.4f };
            tomas.Add(new Toma { Nombre = "cielo_estrellas", Calle = false, Cam = o, Mira = hacia(205f, 34f) }); tomas.Add(new Toma { Nombre = "cielo_via_centro", Calle = false, Cam = o, Mira = hacia(122f, 16f) }); tomas.Add(new Toma { Nombre = "cielo_luna", Calle = false, Cam = o, Mira = hacia(318f, 32f) });
            tomas.Add(new Toma { Nombre = "cielo_fugaz", Calle = false, Cam = o, Mira = hacia(205f, 34f), Fugaz = fu }); tomas.Add(new Toma { Nombre = "cielo_curado", Calle = false, Curadera = 95f, T = 5f, Cam = o, Mira = hacia(205f, 34f) });
            tomas.Add(new Toma { Nombre = "cielo_niebla", Calle = false, Niebla = 1f, Cam = o, Mira = hacia(205f, 34f) }); tomas.Add(new Toma { Nombre = "cielo_lluvia", Calle = false, Llueve = 1f, Cam = o, Mira = hacia(205f, 34f) }); tomas.Add(new Toma { Nombre = "cielo_corte", Calle = false, Corte = 1f, Cam = o, Mira = hacia(205f, 34f) });
            foreach (float h in new[] { 5.6f, 5.9f, 6.15f, 6.4f, 6.62f }) tomas.Add(new Toma { Nombre = "cielo_" + ((int)h) + "_" + (int)Math.Round((h % 1f) * 60f), Calle = false, Hora = h, Cam = o, Mira = hacia(150f, 30f) });
            tomas.Add(new Toma { Nombre = "cielo_horizonte", Calle = false, Cam = new V3(0, 1.7f, 0), Mira = hacia(250f, 9f), Fov = 60f });
            // muestrario de efectos: cada uno en su lugar, a mitad de vida
            string[] cl = RecetasEfectos.Claves; int porToma = 10; for (int h = 0; h * porToma < cl.Length; h++) { int n = Math.Min(porToma, cl.Length - h * porToma); Toma t = new Toma { Nombre = "efectos_" + h, Calle = false, Efectos = true, Hora = 4.12f, Cam = new V3(0f, 2.9f, -6.4f), Mira = new V3(0f, 1.0f, 0.6f), Lanza = new string[n], En = new V3[n], Hace = new float[n], Cuanto = new float[n] }; for (int i = 0; i < n; i++) { t.Lanza[i] = cl[h * porToma + i]; t.En[i] = new V3((i % 5 - 2) * 2.1f, 0f, i < 5 ? -0.6f : 3.2f); string k = t.Lanza[i]; t.Hace[i] = k == "golpe" ? 0.09f : k == "explosion" || k == "petardo" || k == "grito" ? 0.14f : k == "onda" || k == "chispas" ? 0.2f : k == "zzz" ? 1.2f : k == "notas" ? 0.7f : 0.32f; t.Cuanto[i] = k == "onda" ? 1.1f : k == "explosion" ? 1.1f : 0f; } tomas.Add(t); }
            return tomas;
        }
        /// <summary>Resuelve cada toma con el mismo código del juego y deja lo que el visor necesita para dibujarla.</summary>
        static void Escribir(string dir, List<Toma> tomas, Func<Toma, PresupuestoLuces> luces)
        {
            StringBuilder js = new StringBuilder("["); bool primero = true;
            foreach (Toma t in tomas)
            {
                Mareo ma = Mareo.En(t.Curadera, 1f, t.T); float[] urp = new float[8]; Mareo.ParaUrp(Math.Abs(ma.Lente) * 100f >= 0.4f, ma.Lente, ma.Nivel > 0f ? ma.CentroX : 0.5f, ma.Nivel > 0f ? ma.CentroY : 0.5f, 1f, 0.85f, ma.Escala, urp); V3 fre = (t.Mira - t.Cam).Normal, der = LoteQuads.Cruz(new V3(0, 1, 0), fre).Normal, arr = LoteQuads.Cruz(fre, der); Clima c = Clima.En(t.Hora, t.Llueve, t.Niebla, t.Corte, t.Rayo); PresupuestoLuces l = luces(t);
                foreach (FuenteLuz f in l.Fuentes) f.Prendida = f.Tipo == TipoLuz.Auto ? Mate.Mezcla(0.15f, 1f, c.L.Noche) : f.Tipo == TipoLuz.Semaforo ? 1f - t.Corte : c.LuzPueblo; for (int i = 0; i < 60; i++) l.Actualizar(0.05f, t.Cam, fre, t.Cam + fre * 4f);
                CapaHalos ha = new CapaHalos(900) { Tiempo = t.T, Niebla = t.Niebla, Llueve = t.Llueve, Calidad = 2, Bruma = TinteAire.Mezcla(c.L.Neblina, c.L.AmbArriba, 0.55f) }; ha.Armar(l, t.Cam, der, arr, fre); Bruto(Path.Combine(dir, t.Nombre + ".halos"), ha.Malla);
                TinteAire la = TinteAire.Mezcla(c.Arriba, c.Medio, 0.4f); MotorParticulas m = new MotorParticulas(1400); m.Malla.Empezar(t.Cam, der, arr, fre); m.Ambiente = t.Calle ? new TinteAire(0.45f, 0.42f, 0.42f) : new TinteAire(0.75f, 0.75f, 0.8f); float edad = 0f; for (int i = 0; i < t.Lanza.Length; i++) edad = Math.Max(edad, t.Hace[i]);
                bool[] ya = new bool[t.Lanza.Length]; for (float s = 0f; s <= edad + 0.001f; s += 1f / 60f) { for (int i = 0; i < t.Lanza.Length; i++) if (!ya[i] && edad - s <= t.Hace[i]) { ya[i] = true; RecetasEfectos.Emitir(m, t.Lanza[i], t.En[i], t.Cuanto[i]); } m.Avanzar(1f / 60f); }
                if (t.Nombre == "efectos_3") { RecetasEfectos.Numero(m, new V3(-1f, 2.0f, 0), 48, TinteAire.Hex(0xff5a4a), 0.2f, false); RecetasEfectos.Numero(m, new V3(1.1f, 2.0f, 0), 15, TinteAire.Hex(0x86ec74), 0.17f, true); RecetasEfectos.Numero(m, new V3(3.1f, 2.0f, 0), 307, TinteAire.Hex(0xffe27a), 0.2f, false); RecetasEfectos.Numero(m, new V3(-3.2f, 2.0f, 0), 29, TinteAire.Hex(0xffe27a), 0.2f, false); for (int i = 0; i < 14; i++) m.Avanzar(1f / 60f); }
                if (t.Calle && t.Nombre == "noche") { for (int i = 0; i < 3; i++) RecetasEfectos.Polvo(m, new V3(1.0f, 0f, -2.2f - i * 0.8f), 3, 0.6f, TinteAire.Hex(0xa8a6a4), 0.10f, 0.42f); for (int i = 0; i < 10; i++) m.Avanzar(1f / 60f); }
                if (t.Llueve > 0f) { RuidoSinte r = new RuidoSinte(5); for (int i = 0; i < 60; i++) { RecetasEfectos.GotaPiso(m, new V3(r.S() * 7f, 0f, t.Cam.Z + 4f + r.S() * 7f)); if (i % 6 == 0) m.Avanzar(1f / 60f); } }
                m.Armar(t.Cam, der, arr, fre); Bruto(Path.Combine(dir, t.Nombre + ".part"), m.Malla);
                Lluvia ll = new Lluvia(1200); ll.Malla.Empezar(t.Cam, der, arr, fre); if (t.Llueve > 0f) ll.Armar(3.7f, t.Llueve * 0.75f, new V2(1.6f, -0.9f), new TinteAire(0.35f + la.R * 2.4f, 0.40f + la.G * 2.4f, 0.50f + la.B * 2.4f), 0.34f, t.Cam, der, arr, fre); Bruto(Path.Combine(dir, t.Nombre + ".lluvia"), ll.Malla);
                if (!primero) js.Append(",\n"); primero = false;
                js.Append("{\"nombre\":\"" + t.Nombre + "\",\"calle\":" + (t.Calle ? "true" : "false") + ",\"efectos\":" + (t.Efectos ? "true" : "false") + ",\"ciudad\":" + (t.Ciudad ? "true" : "false") + ",\"fov\":" + N(t.Fov) + ",\"cam\":" + Ve(t.Cam) + ",\"mira\":" + Ve(t.Mira) + ",\"cielo\":{\"_Cenit\":" + Li(c.L.Cenit) + ",\"_Medio\":" + Li(c.L.Medio) + ",\"_Horizonte\":" + Li(c.L.Horizonte) + ",\"_LadoSol\":" + Li(c.L.LadoSol) + ",\"_Bruma\":" + Li(c.Bruma) + ",\"_NubeLuz\":" + Li(c.L.NubeLuz) + ",\"_NubeSombra\":" + Li(c.L.NubeSombra) + ",\"_CerroLejos\":" + Li(c.L.CerroLejos) + ",\"_CerroCerca\":" + Li(c.L.CerroCerca)
                    + ",\"_SolDir\":" + Ve(c.Sol) + ",\"_LunaDir\":" + Ve(c.Luna, c.FuerzaLuna) + ",\"_SolColor\":" + Li(c.L.Luz, c.FuerzaSol) + ",\"_Ajuste\":" + Ar(c.Estrellas, c.Resplandor, c.Nubes, c.L.Nieve) + ",\"_Extra\":" + Ar(t.T + 40f, t.Rayo, c.LuzPueblo, c.Tapado) + ",\"_Via\":" + Ve(CieloNocturno.ViaPolo, c.Via) + ",\"_ViaCentro\":" + Ve(CieloNocturno.ViaCentro) + ",\"_Fugaz\":" + Ve(t.Fugaz.Desde, t.Fugaz.Avance) + ",\"_FugazFin\":" + Ve(t.Fugaz.Hasta, t.Fugaz.Brillo) + ",\"_Croma\":" + Ar(ma.Croma * 0.05f, 2f, 0f, 0f) + ",\"_Lente1\":" + Ar(urp[0], urp[1], urp[2], urp[3]) + ",\"_Lente2\":" + Ar(urp[4], urp[5], urp[6], urp[7]) + "},\"neblina\":" + Li(c.Bruma, c.Densidad) + ",\"arriba\":" + Li(c.Arriba) + ",\"medio\":" + Li(c.Medio) + ",\"abajo\":" + Li(c.Abajo) + ",\"luzDir\":" + Ve(c.DeDonde) + ",\"luzColor\":" + Li(c.ColorLuz, c.FuerzaLuz) + ",\"pueblo\":" + N(c.LuzPueblo) + ",\"nocheCiudad\":" + N(c.L.Noche) + ",\"mojado\":" + N(t.Llueve)
                    + ",\"post\":" + Ar(c.L.Exposicion + 0.1f * t.Corte, c.L.Contraste, c.L.Saturacion + 10f * ma.Nivel, c.L.Vineta + ma.Vineta, c.L.Resplandece * (1f + 0.55f * ma.Nivel + 0.35f * t.Niebla)) + ",\"mareo\":" + Ar(ma.Lente, ma.CentroX, ma.CentroY, ma.Escala, ma.Croma, ma.DobleX, ma.DobleY, ma.DobleAlfa, ma.Alabeo, ma.Matiz, t.T * 1.3f, ma.Nivel) + ",\"luces\":[");
                bool p2 = true; for (int i = 0; i < l.Casillas.Length; i++) { FuenteLuz f = l.Casillas[i]; if (f == null || f.Prendida < 0.01f) continue; if (!p2) js.Append(','); p2 = false; js.Append("{\"tipo\":\"" + f.Tipo + "\",\"pos\":" + Ve(f.Pos) + ",\"dir\":" + Ve(f.Dir) + ",\"color\":" + Li(f.Color, f.Fuerza * f.Prendida * l.Peso[i] * (1f + 0.25f * t.Niebla)) + ",\"alcance\":" + N(f.Alcance) + "}"); }
                js.Append("]}"); Console.WriteLine(t.Nombre + ": halos " + ha.Malla.N + ", partículas " + m.N + ", lluvia " + ll.Malla.N + ", luces reales " + Array.FindAll(l.Casillas, x => x != null).Length);
            }
            File.WriteAllText(Path.Combine(dir, "tomas.json"), js.Append("]").ToString());
        }
    }
}
