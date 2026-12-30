using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Cande.Pruebas
{
    /// <summary>El pueblo de verdad (mapa.json) y un par de cuadras de juguete para medir los choques con regla.</summary>
    static class PruebaMapa
    {
        static string texto; static MapaPueblo real;
        static string Texto()
        {
            if (texto != null) return texto; DirectoryInfo d = new DirectoryInfo(Directory.GetCurrentDirectory()); const string cual = "Assets/Candelaria/Resources/Datos/mapa.json";
            while (d != null && !File.Exists(Path.Combine(d.FullName, cual))) d = d.Parent; Ver.Si(d != null, "no encuentro " + cual); return texto = File.ReadAllText(Path.Combine(d.FullName, cual));
        }
        static MapaPueblo Real() { if (real == null) real = MapaPueblo.Leer(Texto()); for (int i = 0; i < real.Casas.Count; i++) real.AbrirReja(i, false); for (int i = 0; i < real.Puentes; i++) real.CortarPuente(i, false); return real; }
        static V3 Arriba(IMundo m, V2 p) { return p.Con(m.Suelo(p.X, p.Z, 3f)); }
        static float Largo(V2 de, List<V2> r) { float l = 0; foreach (V2 p in r) { l += V2.Dist(de, p); de = p; } return l; }
        static void Dice(string s) { Console.WriteLine("       " + s); }

        /// <summary>Un caminante que sigue la ruta con el movimiento del juego. Devuelve "" si llega, o qué pasó.</summary>
        static string Caminar(IMundo m, V2 de, List<V2> ruta, bool corre, float radioLlegada, out EstadoMov e, out float segundos)
        {
            e = new EstadoMov { Pos = Arriba(m, de), EnSuelo = true, Pila = 100f }; ParamMov p = ParamMov.Normal; p.PilaInfinita = true; int i = 0, t = 0, quieto = 0; V2 antes = de; segundos = 0f;
            while (i < ruta.Count)
            {
                V2 v = ruta[i] - e.Pos.XZ; if (v.Largo < (i == ruta.Count - 1 ? radioLlegada : 0.7f)) { i++; continue; }
                Movimiento.Paso(ref e, new Entrada { Mover = v.Normal, Botones = corre ? Boton.Correr : Boton.Nada }, p, m); segundos = ++t * Reglas.Dt;
                if (t % 30 == 0) { quieto = V2.Dist(antes, e.Pos.XZ) < 0.8f ? quieto + 1 : 0; antes = e.Pos.XZ; if (quieto >= 2) return "pegado en " + e.Pos + " yendo a " + ruta[i] + " (punto " + i + " de " + ruta.Count + ")"; }
                if (t > 30 * 900) return "no termina nunca";
            }
            return "";
        }

        // ---------- carga y coordenadas ----------
        [Prueba] static void Carga()
        {
            // tiempo de procesador, y la mejor de varias: la máquina de pruebas puede estar ocupada
            Texto(); Process yo = Process.GetCurrentProcess(); double t0 = yo.TotalProcessorTime.TotalMilliseconds; MapaDatos d = MapaDatos.Leer(texto); yo.Refresh(); double lee = yo.TotalProcessorTime.TotalMilliseconds - t0, mejor = 1e9;
            for (int i = 0; i < 10 && (i < 3 || mejor >= 500); i++) { yo.Refresh(); t0 = yo.TotalProcessorTime.TotalMilliseconds; real = MapaPueblo.Leer(texto); yo.Refresh(); mejor = Math.Min(mejor, yo.TotalProcessorTime.TotalMilliseconds - t0); }
            Dice("json " + lee.ToString("0") + " ms, todo " + mejor.ToString("0") + " ms, " + d.Edificios.Count + " edificios, " + d.Arboles.Count + " árboles, " + real.Datos.Rampas.Count + " rampas"); Ver.Si(mejor < 500, "carga en " + mejor + " ms");
            Ver.Si(d.Calles.Count > 40 && d.Lugares.Count > 40 && d.Casas.Count >= 13 && d.Edificios.Count > 500 && d.Muros.Count > 200 && d.Bancas.Count >= 5 && d.Aguas.Count >= 2 && d.Cerros.Count >= 5 && d.Puentes.Count >= 8, "falta algo del mapa");
        }
        [Prueba] static void EjesYRotaciones()
        {
            // la esquina delantera derecha del cierre de cada casa viene escrita en mapa.json; tiene que caer donde dice Pos + Derecha·a + Dir·b
            MapaPueblo m = Real(); int n = 0;
            foreach (CasaAmigo c in m.Casas)
            {
                MuroMapa u = m.Datos.Muros.Find(x => x.De == c.Id); if (u == null) continue; V2 e = MapaDatos.Junto(c.Lote.Pos, c.Lote.Rot, (c.Lote.Tam.X - 0.3f) * 0.5f, (c.Lote.Tam.Z - 0.3f) * 0.5f); Ver.Si(V2.Dist(e, u.Puntos[1]) < 0.2f, c.Id + ": esquina " + e + " y en el mapa " + u.Puntos[1]); n++;
                Ver.Si(V2.Dist(MapaDatos.Junto(c.Pos, c.Rot, 0f, c.Tam.Z * 0.5f), c.Entrada) < 0.06f, c.Id + ": puerta"); Ver.Si(V2.Punto((c.Acceso - c.Reja).Normal, Mate.Dir(c.RumboReja)) > 0.99f, c.Id + ": la reja mira a la calle");
            }
            Ver.Si(n >= 10, "comparó " + n); Json j = Json.Leer(Texto())["lugares"][0]; Lugar l = m.Lugares[0]; Ver.Cerca(l.Pos.Z, -j["pos"][1].F(), 0.001f, "z al norte"); Ver.Cerca(l.Pos.X, j["pos"][0].F(), 0.001f, "x igual");
            Ver.Si(m.BuscarCasa("lillo") != null && m.BuscarCasa("LILLO") == m.BuscarCasa("casa_lillo") && m.BuscarCasa("nadie") == null, "busca casas");
            Ver.Si(m.BuscarLugar("dominicos") == null && m.BuscarLugar("los_dominicos").Pos.Z < 0f && m.BuscarCasa("ian").Pos.Z > 0f, "Dominicos al sur, el Huinganal al norte");
        }

        // ---------- rutas ----------
        [Prueba] static void RutasACasasYLugares()
        {
            MapaPueblo m = Real(); V2 ini = m.BuscarLugar("candelaria").Acceso; List<V2> r = new List<V2>(); StringBuilder mal = new StringBuilder(); EstadoMov e; float t;
            foreach (CasaAmigo c in m.Casas)
            {
                if (c.Lejos) continue; m.AbrirReja(c.Indice, false); if (!m.Ruta(ini, c.Reja, r, ModoRuta.Calle)) mal.Append(" " + c.Id); float l = Largo(ini, r); if (V2.Dist(r[r.Count - 1], c.Reja) > 1f) mal.Append(" " + c.Id + ":lejos"); if (l < 60f || l > 1350f) mal.Append(" " + c.Id + ":largo " + l);
                string x = Caminar(m, ini, r, true, 0.5f, out e, out t); if (x != "") mal.Append("\n         " + c.Id + " corriendo: " + x); x = Caminar(m, ini, r, false, 0.5f, out e, out t); if (x != "") mal.Append("\n         " + c.Id + " caminando: " + x);
                if (m.Ruta(ini, c.Entrada, r, ModoRuta.Calle)) mal.Append(" " + c.Id + ":entró con la reja cerrada"); if (V2.Dist(r[r.Count - 1], c.Acceso) > 1f) mal.Append(" " + c.Id + ":no llega a la reja"); if (m.Ruta(c.Entrada, ini, r, ModoRuta.Libre) || V2.Dist(r[r.Count - 1], c.Reja) > 2f) mal.Append(" " + c.Id + ":salió con la reja cerrada");
                m.AbrirReja(c.Indice, true); if (!m.Ruta(ini, c.Entrada, r, ModoRuta.Calle)) mal.Append(" " + c.Id + ":puerta"); x = Caminar(m, ini, r, true, 0.6f, out e, out t); if (x != "") mal.Append("\n         " + c.Id + " a la puerta: " + x);
                m.Ruta(c.Entrada, ini, r, ModoRuta.Libre); x = Caminar(m, m.Caminable(c.Entrada), r, true, 0.5f, out e, out t); if (x != "") mal.Append("\n         " + c.Id + " de vuelta: " + x); m.AbrirReja(c.Indice, false);
            }
            foreach (Lugar c in m.Lugares)
            {
                if (!m.Ruta(ini, c.Entrada, r, ModoRuta.Calle)) mal.Append(" " + c.Id); if (V2.Dist(r[r.Count - 1], c.Entrada) > 1.2f) mal.Append(" " + c.Id + ":entrada tapada " + r[r.Count - 1]);
                string x = Caminar(m, ini, r, true, 0.5f, out e, out t); if (x != "") mal.Append("\n         " + c.Id + ": " + x);
            }
            Ver.Si(mal.Length == 0, mal.ToString());
        }
        [Prueba] static void LaSalaParteEnCandelaria()
        {
            MapaPueblo m = Real(); Sala s = Armar.Sala(8, 7, m); Lugar c = m.BuscarLugar("candelaria"); Ver.Si(s.Fase == Fase.Run && s.Monitos.Count == 8, "parte");
            foreach (Monito a in s.Monitos) { Ver.Si(V2.Dist(a.Pos.XZ, c.Entrada) < 9f && m.Libre(a.Pos, 0.35f, Reglas.Alto), "aparece bien parado " + a.Pos); foreach (Monito b in s.Monitos) Ver.Si(a == b || V2.Dist(a.Pos.XZ, b.Pos.XZ) > 0.5f, "uno sobre otro en " + a.Pos); }
            foreach (Lugar b in m.Lugares) if (b.Tipo == "bencinera") { s.Mandar(s.Monitos[0], b.Entrada + Mate.Dir(b.RumboEntrada) * 5f); Ver.Si(s.Monitos[0].Pos.Y < 0.2f, b.Id + ": bajo la marquesina, no arriba"); } s.Mandar(s.Monitos[0], c.Acceso);
            Armar.Correr(s, 20f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, Armar.Ent(Mate.Dir(i * 0.7f), Boton.Correr)); }); foreach (Monito a in s.Monitos) Ver.Si(a.Vivo && a.Metros > 5f, a.Ficha.Id + " camina " + a.Metros);
        }
        [Prueba] static void DosMilPuntosYRutasAlAzar()
        {
            MapaPueblo m = Real(); Azar az = new Azar(11); List<V2> r = new List<V2>(); int mal = 0; double peor = 0; Stopwatch w = new Stopwatch(); V2[] p = new V2[2000];
            for (int i = 0; i < p.Length; i++)
            {
                V2 q = new V2(az.Entre(m.Min.X, m.Max.X), az.Entre(m.Min.Z, m.Max.Z)); p[i] = m.Caminable(q); Ver.Si(m.Libre(Arriba(m, p[i]), 0.35f, Reglas.Alto), "no cabe en " + p[i]); Ver.Si(!m.EnRio(p[i].X, p[i].Z) || m.Suelo(p[i].X, p[i].Z, 3f) > -0.1f, "en el río " + p[i]);
                Ver.Si(V2.Dist(p[i], q) < 45f, "muy lejos de lo pedido: " + q + " " + p[i]);
            }
            double medio = 1e9; for (int v = 0; v < 6 && (v < 2 || medio >= 0.3); v++) { w.Reset(); peor = 0; for (int i = 0; i + 1 < p.Length; i++) { double t0 = w.Elapsed.TotalMilliseconds; w.Start(); bool ok = m.Ruta(p[i], p[i + 1], r, i % 2 == 0 ? ModoRuta.Calle : ModoRuta.Libre); w.Stop(); peor = Math.Max(peor, w.Elapsed.TotalMilliseconds - t0); if (!ok && !m.SoloAuto(p[i + 1].X, p[i + 1].Z)) mal++; } medio = Math.Min(medio, w.Elapsed.TotalMilliseconds / p.Length); }     // la mejor vuelta: la máquina puede estar ocupada
            Dice("ruta al azar: " + medio.ToString("0.000") + " ms promedio, " + peor.ToString("0.0") + " la peor"); Ver.Si(mal == 0, mal + " sin ruta"); Ver.Si(medio < 0.3, "muy lenta");
            StringBuilder b = new StringBuilder(); EstadoMov e; float t; for (int i = 0; i < 120; i++) { if (m.SoloAuto(p[i + 1].X, p[i + 1].Z)) continue; m.Ruta(p[i], p[i + 1], r, i % 2 == 0 ? ModoRuta.Calle : ModoRuta.Libre); string x = Caminar(m, p[i], r, i % 3 > 0, 0.5f, out e, out t); if (x != "") b.Append("\n         " + p[i] + " a " + p[i + 1] + ": " + x); }
            Ver.Si(b.Length == 0, b.ToString());
        }

        // ---------- choques ----------
        /// <summary>Cuadra de juguete: json escrito a mano, con z al sur como el de verdad.</summary>
        static MapaPueblo Juguete(string mas)
        { return MapaPueblo.Leer("{\"limites\":{\"min\":[-60,-60],\"max\":[60,60]},\"calles\":[{\"id\":\"a\",\"nombre\":\"A\",\"tipo\":\"calle\",\"ancho\":8.5,\"vereda\":2.5,\"rodada\":true,\"puntos\":[[-58,40],[58,40]]}],\"red\":{\"nodos\":[[-58,40],[58,40]],\"aristas\":[[0,1,0,116]]}" + mas + "}"); }
        static string Caja(float x, float z, float w, float f, float rot, float alto) { return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{{\"id\":\"e\",\"tipo\":\"local\",\"pos\":[{0},{1}],\"tam\":[{2},{3}],\"rot\":{4},\"alto\":{5}}}", x, z, w, f, rot, alto); }
        static string Muro(string tipo, float alto, params float[] p) { StringBuilder b = new StringBuilder("{\"id\":\"m\",\"tipo\":\"" + tipo + "\",\"alto\":" + alto.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",\"puntos\":["); for (int i = 0; i < p.Length; i += 2) b.Append((i > 0 ? "," : "") + "[" + p[i].ToString(System.Globalization.CultureInfo.InvariantCulture) + "," + p[i + 1].ToString(System.Globalization.CultureInfo.InvariantCulture) + "]"); return b + "]}"; }

        [Prueba] static void PasaPorCallejonDeDosMetros()
        {
            for (int rot = 0; rot < 90; rot += 15)
            {
                double a = rot * Math.PI / 180; float ux = (float)Math.Cos(a), uz = (float)Math.Sin(a); // eje de fachada en json; el pasaje va perpendicular
                MapaPueblo m = Juguete(",\"edificios\":[" + Caja(-ux * 11f, -uz * 11f, 20f, 16f, rot, 6f) + "," + Caja(ux * 11f, uz * 11f, 20f, 16f, rot, 6f) + "]"); V2 eje = Mate.Dir((float)a), de = eje * -14f, hasta = eje * 14f;
                EstadoMov e; float t; List<V2> r = new List<V2> { hasta }; string x = Caminar(m, de, r, true, 0.5f, out e, out t); Ver.Si(x == "", "derecho a " + rot + ": " + x); Ver.Si(m.Ruta(de, hasta, r, ModoRuta.Libre) && Largo(de, r) < 31f, "la ruta usa el callejón a " + rot + ": " + Largo(de, r));
            }
        }
        [Prueba] static void NoAtraviesaADoceMetrosPorSegundo()
        {
            MapaPueblo m = Juguete(",\"muros\":[" + Muro("reja", 2.2f, -20f, 0f, 20f, 0f) + "]"); Azar az = new Azar(5); Choque c;
            for (int i = 0; i < 400; i++)
            {
                float r = az.Entre(-1.4f, 1.4f); V3 p = new V3(az.Entre(-8f, 8f), 0f, -1.5f); V2 d = Mate.Dir(r) * (12f * Reglas.Dt); bool toco = false;
                for (int k = 0; k < 40 && Math.Abs(p.X) < 18f; k++) { p = m.Mover(p, d.Con(0f), Reglas.Radio, Reglas.Alto, out c); toco |= c.Muro; Ver.Si(p.Z < -Reglas.Radio, "atravesó con rumbo " + r + " en " + p); if (c.Muro) { Ver.Si(c.Normal.Z < -0.99f && c.Trepable, "normal " + c.Normal); Ver.Cerca(c.Tope, 2.2f, 0.01f, "tope"); } } Ver.Si(toco || Math.Abs(p.X) >= 18f, "llegó a tocar");
            }
        }
        [Prueba] static void DeslizaSinTemblar()
        {
            // un muro inclinado y un rincón agudo: avanza parejo por el muro y en el rincón se queda quieto
            MapaPueblo m = Juguete(",\"muros\":[" + Muro("muro", 2.2f, -30f, 15f, 0f, -5f, 20f, 25f) + "]"); EstadoMov e = new EstadoMov { Pos = new V3(-26f, 0f, -16f), EnSuelo = true, Pila = 100f }; ParamMov p = ParamMov.Normal; p.PilaInfinita = true; V2 antes = e.Pos.XZ; float menor = 9f, mayor = 0f;
            for (int i = 0; i < 90; i++) { Movimiento.Paso(ref e, new Entrada { Mover = new V2(1f, 0.6f).Normal }, p, m); if (i > 20 && i < 80) { float v = V2.Dist(antes, e.Pos.XZ) * Reglas.Hz; menor = Math.Min(menor, v); mayor = Math.Max(mayor, v); } antes = e.Pos.XZ; }
            Ver.Si(menor > 2.2f && mayor - menor < 0.12f, "se desliza parejo: " + menor + " a " + mayor); for (int i = 0; i < 400; i++) Movimiento.Paso(ref e, new Entrada { Mover = new V2(0f, 1f), Botones = Boton.Correr }, p, m);
            V2 q = e.Pos.XZ; float tiembla = 0f; for (int i = 0; i < 90; i++) { Movimiento.Paso(ref e, new Entrada { Mover = new V2(0f, 1f), Botones = Boton.Correr }, p, m); tiembla = Math.Max(tiembla, V2.Dist(q, e.Pos.XZ)); } Ver.Si(tiembla < 0.02f, "tiembla en el rincón " + tiembla + " en " + e.Pos);
        }
        static string Trepar(MapaPueblo m, V2 de, V2 hacia, out EstadoMov e)
        { e = new EstadoMov { Pos = Arriba(m, de), EnSuelo = true, Pila = 100f }; bool trepo = false; for (int i = 0; i < 30 * 5; i++) { Movimiento.Paso(ref e, new Entrada { Mover = hacia, Botones = Boton.Saltar }, ParamMov.Normal, m); trepo |= e.Estado == Estado.Trepando; } return trepo ? "trepó" : ""; }
        [Prueba] static void TrepaMurosPeroNoEdificios()
        {
            MapaPueblo m = Juguete(",\"muros\":[" + Muro("muro", 2.4f, -20f, 0f, -2f, 0f) + "," + Muro("muro", 2.9f, 22f, 0f, 40f, 0f) + "],\"edificios\":[" + Caja(10f, -4f, 20f, 8f, 0f, 5f) + "," + Caja(-10f, -20f, 12f, 8f, 0f, 3f) + "]"); EstadoMov e;
            Trepar(m, new V2(-10f, -3f), new V2(0f, 1f), out e); Ver.Si(e.Pos.Z > 1f, "pasa el muro: " + e.Pos + e.Estado); Trepar(m, new V2(10f, -3f), new V2(0f, 1f), out e); Ver.Si(e.Pos.Z < 0f && e.Pos.Y < 1.5f, "el edificio no se trepa: " + e.Pos); Trepar(m, new V2(30f, -3f), new V2(0f, 1f), out e); Ver.Si(e.Pos.Z < 0f, "muro muy alto: " + e.Pos);
            Ver.Cerca(m.Suelo(-10f, 20f, 3f), 3f, 0.01f, "techo bajo pisable"); Ver.Cerca(m.Suelo(-10f, 20f, 0f), 0f, 0.01f, "desde abajo es el suelo"); Ver.Si(m.Tipo(-10f, 20f) == TipoSuelo.Techo && m.Tipo(0f, -40f) == TipoSuelo.Asfalto && m.Tipo(0f, -45.5f) == TipoSuelo.Vereda, "tipos de suelo"); Ver.Cerca(m.Suelo(0f, -45.5f, 0f), 0.12f, 0.001f, "vereda");
        }
        [Prueba] static void VeYNoVe()
        {
            MapaPueblo m = Juguete(",\"muros\":[" + Muro("reja", 2.2f, -20f, 0f, -2f, 0f) + "," + Muro("muro", 2.2f, 22f, 0f, 40f, 0f) + "],\"edificios\":[" + Caja(10f, 0f, 20f, 8f, 0f, 5f) + "]");
            Ver.Si(m.Ve(new V3(-10, 1.5f, -8), new V3(-10, 1.5f, 8)), "por la reja se ve"); Ver.Si(!m.Ve(new V3(30, 1.5f, -8), new V3(30, 1.5f, 8)), "el muro tapa"); Ver.Si(!m.Ve(new V3(10, 1.5f, -8), new V3(10, 1.5f, 8)), "el edificio tapa"); Ver.Si(m.Ve(new V3(10, 6f, -8), new V3(10, 6f, 8)), "por arriba se ve"); Ver.Si(m.Ve(new V3(-1, 1.5f, -8), new V3(-1, 1.5f, 8)), "por el lado se ve"); Ver.Si(m.Ve(new V3(30, 6f, -8), new V3(30, 0f, 8)), "pasa sobre el muro");
        }
        [Prueba] static void CorriendoComoLocosNadieQuedaAdentro()
        {
            MapaPueblo m = Real(); Azar az = new Azar(21); int metidos = 0; string donde = ""; Choque c;
            for (int k = 0; k < 40; k++)
            {
                EstadoMov e = new EstadoMov { Pos = Arriba(m, m.PuntoCalle(az, new V2(0, 0), 0f, 600f)), EnSuelo = true, Pila = 100f }; ParamMov p = ParamMov.Normal; p.Velocidad = 1.9f; p.PilaInfinita = true; V2 rumbo = new V2(0, 1); int seguidos = 0;
                for (int i = 0; i < 30 * 40; i++)
                {
                    if (i % 25 == 0) rumbo = Mate.Dir(az.Entre(0f, Mate.DosPI)); Movimiento.Paso(ref e, new Entrada { Mover = rumbo, Botones = Boton.Correr | (az.Prob(0.3f) ? Boton.Saltar : 0) }, p, m);
                    seguidos = m.Libre(e.Pos, Reglas.Radio - 0.03f, Reglas.Alto) || Math.Min(e.Pos.Z - m.Min.Z, m.Max.Z - e.Pos.Z) < 1.6f ? 0 : seguidos + 1; if (seguidos > 6) { metidos++; donde = e.Pos + " " + e.Estado; }     // al caer rozando un borde se corrige en los ticks siguientes
                    if (e.Pos.Y < -1.5f && m.EnRio(e.Pos.X, e.Pos.Z)) { V2 q = m.Caminable(e.Pos.XZ); e.Pos = Arriba(m, q); e.Vel = new V3(0, 0, 0); }
                    Ver.Si(e.Pos.X > m.Min.X && e.Pos.X < m.Max.X && e.Pos.Z > m.Min.Z && e.Pos.Z < m.Max.Z && e.Pos.Y > -4.2f && e.Pos.Y < 60f, "se salió del mundo " + e.Pos);
                }
            }
            Ver.Si(metidos <= 12, metidos + " veces metido en algo, ej " + donde); m.Mover(new V3(m.Max.X - 2f, 0, 0), new V3(30f, 0, 0), 0.38f, 1.75f, out c); Ver.Si(c.Muro, "el mundo tiene borde");
        }

        // ---------- canal, río, puentes y rejas ----------
        [Prueba] static void DelCanalSiempreSeSale()
        {
            MapaPueblo m = Real(); AguaMapa a = m.Datos.Aguas.Find(x => x.Tipo == TipoAgua.Canal); V2 ini = m.BuscarLugar("candelaria").Acceso; List<V2> r = new List<V2>(); StringBuilder mal = new StringBuilder(); int n = 0; float peor = 0f; EstadoMov e; float t;
            for (int i = 0; i + 1 < a.Puntos.Count; i++)
            {
                V2 v = a.Puntos[i + 1] - a.Puntos[i];
                for (float s = 0f; s < v.Largo; s += 7f) for (int k = -1; k <= 1; k++)
                    {
                        V2 p = a.Puntos[i] + v.Normal * s + v.Normal.Derecha * (k * 4.5f); if (p.X < m.Min.X + 4f || p.Z > m.Max.Z - 4f || m.EnRio(p.X, p.Z) || m.Suelo(p.X, p.Z, 0f) > -2f) continue; n++;
                        if (!m.Ruta(p, ini, r, ModoRuta.Calle)) { mal.Append("\n         sin ruta desde " + p); continue; }
                        float l = 0f; V2 q = p; foreach (V2 o in r) { float d = V2.Dist(q, o); for (float u = 0f; u < d; u += 0.5f) { V2 z = V2.Mezcla(q, o, u / d); if (m.Suelo(z.X, z.Z, m.AlturaTerreno(z.X, z.Z)) > -0.6f) { d = -1f; break; } l += 0.5f; } if (d < 0f) break; q = o; } peor = Math.Max(peor, l);
                        r.RemoveRange(Math.Min(r.Count, 6), Math.Max(0, r.Count - 6)); string x = Caminar(m, p, r, false, 0.6f, out e, out t); if (x != "" || e.Pos.Y < -0.3f && r.Count < 6) mal.Append("\n         " + p + ": " + x);
                    }
            }
            Dice(n + " puntos del canal, la salida más lejana a " + peor.ToString("0") + " m, " + m.Datos.Rampas.Count + " rampas"); Ver.Si(n > 100 && mal.Length == 0, mal.ToString()); Ver.Si(peor < 80f, "salida muy lejos: " + peor);
        }
        [Prueba] static void PorElCanalSePasaBajoLosPuentes()
        {
            MapaPueblo m = Real(); AguaMapa a = m.Datos.Aguas.Find(x => x.Tipo == TipoAgua.Canal); List<V2> r = new List<V2>(); foreach (V2 p in a.Puntos) if (p.X > m.Min.X + 3f && p.Z < m.Max.Z - 3f && !m.EnRio(p.X, p.Z)) r.Add(p); int bajo = 0;
            EstadoMov e = new EstadoMov { Pos = r[0].Con(-a.Hondo), EnSuelo = true, Pila = 100f }; ParamMov q = ParamMov.Normal; int i = 1; for (int t = 0; t < 30 * 600 && i < r.Count; t++) { V2 v = r[i] - e.Pos.XZ; if (v.Largo < 1f) { i++; continue; } Movimiento.Paso(ref e, new Entrada { Mover = v.Normal }, q, m); Ver.Cerca(e.Pos.Y, -a.Hondo, 0.4f, "sigue abajo en " + e.Pos); if (m.Suelo(e.Pos.X, e.Pos.Z, 1f) > -0.2f) bajo++; }
            Ver.Si(i == r.Count, "llega al final del canal, quedó en " + e.Pos); Ver.Si(bajo > 200, "pasó por debajo de los puentes: " + bajo);
        }
        [Prueba] static void ElCanalTapaYCuesta()
        {
            MapaPueblo m = Real(); AguaMapa a = m.Datos.Aguas.Find(x => x.Tipo == TipoAgua.Canal); int probados = 0;
            foreach (RampaMapa r in m.Datos.Rampas)
            {
                V2 f = Mate.Dir(r.Rumbo), arriba = r.Pos - f * 1.2f, abajo = r.Pos + f * (r.Largo + 1f); Ver.Cerca(m.Suelo(arriba.X, arriba.Z, 0f), 0.06f, 0.07f, "arriba de la rampa"); Ver.Cerca(m.Suelo(abajo.X, abajo.Z, 0f), -a.Hondo, 0.05f, "abajo de la rampa");
                List<V2> l = new List<V2> { arriba }; EstadoMov e; float t; string x = Caminar(m, abajo, l, false, 0.4f, out e, out t); Ver.Si(x == "" && e.Pos.Y > -0.1f, "sube la rampa en " + r.Pos + ": " + x); l[0] = abajo; x = Caminar(m, arriba, l, true, 0.4f, out e, out t); Ver.Si(x == "" && e.Pos.Y < -2.5f, "baja la rampa: " + x);
                V2 otro = r.Pos + f * (a.Ancho - 0.2f); if (m.Suelo(otro.X, otro.Z, 0f) > -0.05f) continue; Ver.Si(!m.Ve(abajo.Con(-a.Hondo + 1.5f), (r.Pos - f * 9f).Con(1.5f)), "el que está abajo no se ve de lejos"); probados++;
                V2 fuera = r.Pos + f * (a.Ancho + 2f); l[0] = fuera; e = new EstadoMov { Pos = (r.Pos + f * 9f).Con(-a.Hondo), EnSuelo = true, Pila = 100f }; for (int i = 0; i < 90; i++) Movimiento.Paso(ref e, new Entrada { Mover = f }, ParamMov.Normal, m); Ver.Si(e.Pos.Y < -0.55f, "sin rampa ni salto no se sube el talud " + e.Pos);
            }
            Ver.Si(probados > 5, "probó " + probados);
        }
        [Prueba] static void RioYPuentes()
        {
            MapaPueblo m = Real(); Ver.Si(m.Puentes >= 5, "puentes del río: " + m.Puentes); List<V2> r = new List<V2>(); PuenteMapa p = m.Datos.Puentes[0]; V2 f = Mate.Dir(p.Rot), a = p.Pos - f * 40f, b = p.Pos + f * 40f; EstadoMov e; float t;
            Ver.Si(m.EnRio(p.Pos.X, p.Pos.Z), "bajo el puente hay río"); Ver.Cerca(m.Suelo(p.Pos.X, p.Pos.Z, 1f), p.Lomo, 0.01f, "arriba del puente"); Ver.Si(m.Suelo(p.Pos.X, p.Pos.Z, -3f) < -3f, "abajo del puente"); Ver.Si(m.Suelo(p.Pos.X + 200f, p.Pos.Z, 0f) > -9f, "ok");
            Ver.Si(m.Ruta(a, b, r, ModoRuta.Calle) && Largo(a, r) < 95f, "cruza derecho: " + Largo(a, r)); string x = Caminar(m, a, r, true, 0.5f, out e, out t); Ver.Si(x == "", "cruza caminando: " + x); Ver.Cerca(V2.Punto(r[r.Count - 1] - b, f), 0f, 1f, "llega");
            m.CortarPuente(0, true); Ver.Si(m.PuenteCortado(0) && m.Ruta(a, b, r, ModoRuta.Calle) && Largo(a, r) > 200f, "cortado da la vuelta: " + Largo(a, r)); x = Caminar(m, a, r, true, 0.5f, out e, out t); Ver.Si(x == "", "la vuelta se camina: " + x);
            float ru; V2 au = m.PuntoAuto(a, out ru), bu = m.PuntoAuto(b, out ru); Ver.Si(m.RutaAuto(au, bu, r) && Largo(au, r) > 200f, "los autos también dan la vuelta"); List<V2> uno = new List<V2> { b }; x = Caminar(m, a, uno, true, 0.5f, out e, out t); Ver.Si(x != "", "la valla no deja pasar caminando");
            m.CortarPuente(0, false); Ver.Si(m.Ruta(a, b, r, ModoRuta.Calle) && Largo(a, r) < 95f, "se vuelve a abrir");
            for (int i = 0; i < m.Puentes; i++) for (int k = 0; k < m.Puentes; k++) if (i != k) { m.CortarPuente(i, true); m.CortarPuente(k, true); Ver.Si(m.Ruta(new V2(0, 0), new V2(0, -350), r, ModoRuta.Calle), "con dos puentes cortados igual se cruza"); m.CortarPuente(i, false); m.CortarPuente(k, false); }
        }
        [Prueba] static void RejasDeLasCasas()
        {
            MapaPueblo m = Real(); foreach (CasaAmigo c in m.Casas)
            {
                if (c.Afuera) continue; V2 f = Mate.Dir(c.RumboReja), de = c.Reja + f * 1.5f, a = c.Reja - f * 2f; List<V2> r = new List<V2> { a }; EstadoMov e; float t; Ver.Si(!m.RejaAbierta(c.Indice), "parte cerrada"); string x = Caminar(m, de, r, false, 0.5f, out e, out t); Ver.Si(x != "", c.Id + ": la reja cerrada para");
                Trepar(m, de, -f, out e); Ver.Si(V2.Punto(e.Pos.XZ - c.Reja, f) < -0.5f, c.Id + ": la reja se trepa " + e.Pos); m.AbrirReja(c.Indice, true); x = Caminar(m, de, r, true, 0.5f, out e, out t); Ver.Si(x == "", c.Id + ": abierta se pasa: " + x); m.AbrirReja(c.Indice, false);
                Ver.Si(V2.Dist(m.Caminable(c.Entrada), c.Acceso) < 2f, c.Id + ": con la reja cerrada el patio no cuenta"); Ver.Si(m.Libre(Arriba(m, c.Acceso), 0.38f, 1.75f), c.Id + ": acceso libre");
            }
        }

        [Prueba] static void ALasCasasLejosSoloSeEntraEnAuto()
        {
            MapaPueblo m = Real(); V2 ini = m.BuscarLugar("candelaria").Acceso; List<V2> r = new List<V2>(); EstadoMov e; float t; int lejos = 0, afuera = 0;
            foreach (CasaAmigo c in m.Casas)
            {
                if (c.Afuera) { afuera++; Ver.Si(m.RutaAuto(ini, c.Reja, r), c.Id + ": llega el auto"); continue; } if (!c.Lejos) { Ver.Si(!m.SoloAuto(c.Reja.X, c.Reja.Z), c.Id); continue; } lejos++;
                SectorMapa s = m.Datos.Sectores.Find(x => x.Dentro(c.Reja.X, c.Reja.Z)); Ver.Si(s != null, c.Id + ": tiene sector"); Ver.Si(s.Casetas.Count >= 1, c.Id + ": casetas " + s.Casetas.Count); Ver.Si(m.SoloAuto(c.Reja.X, c.Reja.Z) && m.SoloAuto(c.Entrada.X, c.Entrada.Z) && m.SoloAuto(c.Acceso.X, c.Acceso.Z), c.Id + ": casa y vereda adentro");
                Ver.Si(!m.Ruta(ini, c.Reja, r, ModoRuta.Calle) && !m.SoloAuto(r[r.Count - 1].X, r[r.Count - 1].Z) && V2.Dist(r[r.Count - 1], s.Borde(r[r.Count - 1])) < 4f, c.Id + ": la ruta llega a la caseta " + r[r.Count - 1]); string x = Caminar(m, ini, r, true, 1f, out e, out t); Ver.Si(x == "", c.Id + ": " + x);
                r.Clear(); r.Add(c.Reja); Caminar(m, e.Pos.XZ, r, true, 0.5f, out e, out t); Ver.Si(!m.SoloAuto(e.Pos.X, e.Pos.Z), c.Id + ": corriendo derecho no entra " + e.Pos);
                float ru; V2 auto = m.PuntoAuto(c.Reja, out ru); Ver.Si(m.RutaAuto(ini, auto, r) && m.SoloAuto(auto.X, auto.Z), c.Id + ": el auto si"); V2 baja = m.Caminable(auto + new V2(2f, 0f)); Ver.Si(m.SoloAuto(baja.X, baja.Z), c.Id + ": se baja adentro " + baja);
                m.AbrirReja(c.Indice, true); Ver.Si(m.Ruta(baja, c.Entrada, r, ModoRuta.Calle), c.Id + ": del auto a la puerta"); x = Caminar(m, baja, r, false, 0.6f, out e, out t); Ver.Si(x == "", x); m.AbrirReja(c.Indice, false);
                Ver.Si(m.Ruta(baja, ini, r, ModoRuta.Calle), c.Id + ": salir se puede"); x = Caminar(m, baja, r, true, 0.6f, out e, out t); Ver.Si(x == "", x);
            }
            Ver.Si(lejos == 4 && afuera == 2 && m.Datos.Sectores.Count == 3, "cuatro casas lejos en tres sectores y dos fuera del mapa: " + lejos + ", " + m.Datos.Sectores.Count + " y " + afuera); Ver.Si(m.BuscarCasa("camilo") == m.BuscarCasa("pascal") && m.BuscarCasa("camilo") != null, "Camilo vive con Pascal");
        }

        // ---------- calles y autos ----------
        [Prueba] static void PuntosDeCalleYAutos()
        {
            MapaPueblo m = Real(); Azar az = new Azar(9); List<V2> r = new List<V2>(); float ru; double ms = 0; Stopwatch w = new Stopwatch(); V2 antes = new V2(0, 0); int fuera = 0, total = 0;
            for (int i = 0; i < 500; i++)
            {
                V2 c = m.Caminable(new V2(az.Entre(m.Min.X, m.Max.X), az.Entre(m.Min.Z, m.Max.Z))), p = m.PuntoCalle(az, c, 30f, 90f); float d = V2.Dist(c, p); TipoSuelo s = m.Tipo(p.X, p.Z); Ver.Si(s == TipoSuelo.Asfalto || s == TipoSuelo.Vereda || s == TipoSuelo.Tierra || s == TipoSuelo.Pasto && d < 400f, "tipo " + s + " en " + p); Ver.Si(m.Libre(Arriba(m, p), 0.3f, 1.75f), "calle libre " + p); if (d < 29f || d > 91f) fuera++;
                V2 q = m.PuntoAuto(p, out ru); Ver.Si(m.Tipo(q.X, q.Z) == TipoSuelo.Asfalto || V2.Dist(q, m.Datos.Rotondas[0].Pos) < 17f, "auto en el asfalto " + q); w.Restart(); Ver.Si(m.RutaAuto(antes, q, r), "ruta de auto"); ms += w.Elapsed.TotalMilliseconds; V2 u = m.PuntoAuto(antes, out ru);
                foreach (V2 o in r) { for (float k = 0f; k < 1f; k += 0.1f) { V2 z = V2.Mezcla(u, o, k); total++; TipoSuelo ts = m.Tipo(z.X, z.Z); if (ts != TipoSuelo.Asfalto) fuera += ts == TipoSuelo.Vereda ? 1 : 100; } u = o; } antes = q;
            }
            Dice("ruta de auto " + (ms / 500).ToString("0.000") + " ms, fuera de la calzada " + fuera + " de " + total); Ver.Si(fuera < total * 0.02f, "autos por la vereda: " + fuera + " de " + total);
        }
        [Prueba] static void UsaPocoTiempoPorTick()
        {
            // 8 monitos con entrada y 30 npcs que siguen rutas, miran a los demás y recalculan camino dos veces por segundo
            MapaPueblo m = Real(); Azar az = new Azar(3); const int n = 38; EstadoMov[] e = new EstadoMov[n]; List<V2>[] r = new List<V2>[n]; int[] ir = new int[n]; ParamMov p = ParamMov.Normal; p.PilaInfinita = true; int ve = 0;
            for (int i = 0; i < n; i++) { e[i] = new EstadoMov { Pos = Arriba(m, m.PuntoCalle(az, new V2(0, 0), 5f, 90f)), EnSuelo = true, Pila = 100f }; r[i] = new List<V2>(64); m.Ruta(e[i].Pos.XZ, m.PuntoCalle(az, e[i].Pos.XZ, 5f, 80f), r[i], ModoRuta.Calle); }
            Stopwatch w = new Stopwatch(); long antes = 0; const int ticks = 900; for (int k = -200; k < ticks; k++)
            {
                if (k == 0) { w.Restart(); antes = GC.GetAllocatedBytesForCurrentThread(); }
                for (int i = 0; i < n; i++)
                {
                    if (ir[i] >= r[i].Count || (k + i) % 15 == 0 && i >= 8) { m.Ruta(e[i].Pos.XZ, i % 3 == 0 ? e[i % 8].Pos.XZ : m.PuntoCalle(az, e[i].Pos.XZ, 5f, 300f), r[i], i % 2 == 0 ? ModoRuta.Calle : ModoRuta.Libre); ir[i] = 0; }
                    V2 v = r[i][ir[i]] - e[i].Pos.XZ; if (v.Largo < 0.7f) ir[i]++; Movimiento.Paso(ref e[i], new Entrada { Mover = v.Normal, Botones = Boton.Correr }, p, m);
                    if (i >= 8) for (int j = 0; j < 8; j += 2) if (m.Ve(e[i].Pos + new V3(0, 1.5f, 0), e[j].Pos + new V3(0, 1.2f, 0))) ve++;
                }
            }
            double ms = w.Elapsed.TotalMilliseconds / ticks; long bytes = (GC.GetAllocatedBytesForCurrentThread() - antes) / ticks; Dice(ms.ToString("0.000") + " ms por tick, " + bytes + " bytes por tick, se ven " + ve); Ver.Si(ms < 2.0, "muy caro: " + ms); Ver.Si(bytes < 2000, "mucha basura: " + bytes);
        }
    }
}
