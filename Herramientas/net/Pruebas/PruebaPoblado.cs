using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Cande.Ciudad;

namespace Cande.Pruebas
{
    /// <summary>El relleno grande del pueblo (Poblado, dentro de Relleno.Completar): lo mismo en todas las máquinas, lejos de la disco, choca donde se dibuja, no pisa calles y no corta rutas.</summary>
    static class PruebaPoblado
    {
        static string json; static MapaDatos solo, lleno; static MapaPueblo sin, con;
        static string Json() { return json ?? (json = Simulador.Archivo("Assets/Candelaria/Resources/Datos/mapa.json")); }
        /// <summary>El mapa tal cual (sin) y con todo el relleno, como lo arma SistemaCiudad.LeerMundo (con).</summary>
        static void Armar()
        {
            if (con != null) return; solo = MapaDatos.Leer(Json()); sin = new MapaPueblo(MapaDatos.Leer(Json())); lleno = MapaDatos.Leer(Json()); Relleno.Completar(lleno); con = new MapaPueblo(lleno);
            for (int i = 0; i < con.Casas.Count; i++) { con.AbrirReja(i, false); sin.AbrirReja(i, false); }
        }
        static Lugar Disco(MapaDatos d) { foreach (Lugar l in d.Lugares) if (l.Id == "candelaria") return l; return null; }
        static float DistDisco(Lugar disco, V2 p) { V2 v = p - disco.Pos, f = Mate.Dir(disco.Rot); float x = Math.Max(0f, Math.Abs(V2.Punto(v, f.Derecha)) - disco.Tam.X * 0.5f), z = Math.Max(0f, Math.Abs(V2.Punto(v, f)) - disco.Tam.Z * 0.5f); return (float)Math.Sqrt(x * x + z * z); }
        static bool Nuevo(string id) { return id.StartsWith(Poblado.Marca, StringComparison.Ordinal); }
        /// <summary>Árboles que no estaban en el mapa.</summary>
        static List<ArbolMapa> ArbolesNuevos()
        {
            HashSet<long> antes = new HashSet<long>(); foreach (ArbolMapa a in solo.Arboles) antes.Add(Clave(a.Pos)); List<ArbolMapa> r = new List<ArbolMapa>(); foreach (ArbolMapa a in lleno.Arboles) if (!antes.Contains(Clave(a.Pos))) r.Add(a); return r;
        }
        static long Clave(V2 p) { return (long)Math.Round(p.X * 100f) * 10000000L + (long)Math.Round(p.Z * 100f); }
        static V3 Arriba(IMundo m, V2 p) { return p.Con(m.Suelo(p.X, p.Z, 3f)); }
        static float Largo(V2 de, List<V2> r) { float l = 0; foreach (V2 p in r) { l += V2.Dist(de, p); de = p; } return l; }
        /// <summary>Un caminante que sigue la ruta con el movimiento del juego: "" si llega.</summary>
        static int pasos;
        static string Caminar(IMundo m, V2 de, List<V2> ruta, bool corre)
        {
            EstadoMov e = new EstadoMov { Pos = Arriba(m, de), EnSuelo = true, Pila = 100f }; ParamMov p = ParamMov.Normal; p.PilaInfinita = true; int i = 0, t = 0, quieto = 0; V2 antes = de;
            while (i < ruta.Count)
            {
                V2 v = ruta[i] - e.Pos.XZ; if (v.Largo < (i == ruta.Count - 1 ? 0.6f : 0.7f)) { i++; continue; }
                Movimiento.Paso(ref e, new Entrada { Mover = v.Normal, Botones = corre ? Boton.Correr : Boton.Nada }, p, m); t++; pasos++;
                if (t % 30 == 0) { quieto = V2.Dist(antes, e.Pos.XZ) < 0.8f ? quieto + 1 : 0; antes = e.Pos.XZ; if (quieto >= 2) return "pegado en " + e.Pos + " yendo a " + ruta[i]; }
                if (t > 30 * 900) return "no termina nunca";
            }
            return "";
        }

        [Prueba] static void SaleSiempreIgual()
        {
            Armar(); MapaDatos otro = MapaDatos.Leer(Json()); Relleno.Completar(otro); Ver.Si(Huella(otro) == Huella(lleno), "dos cargas del mismo mapa dan lo mismo");
            int e = otro.Edificios.Count, a = otro.Arboles.Count, o = otro.Objetos.Count; Relleno.Completar(otro); Ver.Si(otro.Edificios.Count == e && otro.Arboles.Count == a && otro.Objetos.Count == o, "completar dos veces no repite");
            Poblado.Cuenta n = Poblado.Ultima; Console.WriteLine("       " + n);
            Ver.Si(n.Casas >= 200 && n.Tiendas >= 15 && n.Arboles >= 400 && n.Arbustos >= 80 && n.Autos >= 30 && n.Paraderos >= 8 && n.Carteles >= 5 && n.Bodegas >= 50 && n.Cajas >= 5, "pone harto: " + n);
            Ver.Si(n.Casas <= Poblado.MaxCasas && n.Tiendas <= Poblado.MaxTiendas, "con tope: " + n);
        }
        static long Huella(MapaDatos d)
        {
            long h = 17; foreach (EdificioMapa x in d.Edificios) h = h * 31 + Clave(x.Pos) + x.Tipo.GetHashCode(); foreach (ArbolMapa x in d.Arboles) h = h * 31 + Clave(x.Pos); foreach (AutoMapa x in d.Autos) h = h * 31 + Clave(x.Pos); foreach (ObjetoMapa x in d.Objetos) h = h * 31 + Clave(x.Pos) + x.Tipo.GetHashCode(); return h;
        }

        [Prueba] static void NadaNuevoCercaDeLaDisco()
        {
            Armar(); Lugar disco = Disco(lleno); StringBuilder mal = new StringBuilder();
            foreach (EdificioMapa e in lleno.Edificios) if ((Nuevo(e.Id) || Poblado.EsTienda(e.Tipo)) && DistDisco(disco, e.Pos) < Poblado.LejosDisco + Math.Min(e.Tam.X, e.Tam.Z) * 0.5f) mal.Append(" " + e.Id + " " + e.Tipo);
            foreach (AutoMapa a in lleno.Autos) if (Nuevo(a.Id) && DistDisco(disco, a.Pos) < Poblado.LejosDisco) mal.Append(" " + a.Id);
            foreach (ObjetoMapa o in lleno.Objetos) if (Nuevo(o.Id) && DistDisco(disco, o.Pos) < Poblado.LejosDisco) mal.Append(" " + o.Id);
            foreach (ArbolMapa a in ArbolesNuevos()) if (DistDisco(disco, a.Pos) < Poblado.LejosDisco) mal.Append(" árbol " + a.Pos);
            Ver.Si(mal.Length == 0, "a menos de " + Poblado.LejosDisco + " m de la disco:" + mal);
        }

        [Prueba] static void LoNuevoChocaDondeSeDibuja()
        {
            Armar(); StringBuilder mal = new StringBuilder(); int n = 0;
            foreach (EdificioMapa e in lleno.Edificios)
            {
                if (!Nuevo(e.Id) && !Poblado.EsTienda(e.Tipo)) continue; n++; V2 f = Mate.Dir(e.Rot);
                foreach (V2 p in new[] { e.Pos, e.Pos + f * (e.Tam.Z * 0.5f - 0.25f), e.Pos - f * (e.Tam.Z * 0.5f - 0.25f), e.Pos + f.Derecha * (e.Tam.X * 0.5f - 0.25f) }) if (con.Libre(p.Con(0.05f), 0.2f, Reglas.Alto)) { mal.Append(" " + e.Id + " en " + p); break; }
                V2 afuera = e.Pos + f * (e.Tam.Z * 0.5f + 1.2f); Choque c; V3 q = con.Mover(afuera.Con(0f), (f * -2f).Con(0f), Reglas.Radio, Reglas.Alto, out c); if (V2.Punto(q.XZ - e.Pos, f) < e.Tam.Z * 0.5f) mal.Append(" " + e.Id + " se entra caminando");
            }
            foreach (AutoMapa a in lleno.Autos) if (Nuevo(a.Id) && con.Libre(a.Pos.Con(0.05f), 0.2f, 1f)) mal.Append(" " + a.Id);
            foreach (ObjetoMapa o in lleno.Objetos)
            {
                if (!Nuevo(o.Id) && o.Tipo != "cajas") continue; V2 p = o.Tipo == "cartel" ? MapaDatos.Junto(o.Pos, o.Rot, 2.2f, 0f) : o.Tipo == "paradero" ? MapaDatos.Junto(o.Pos, o.Rot, 0f, -0.72f) : o.Pos;
                if (con.Libre(p.Con(0.05f), 0.15f, 1f)) mal.Append(" " + o.Id + " (" + o.Tipo + ")");
            }
            foreach (ArbolMapa a in ArbolesNuevos()) if (a.Tipo != "arbusto" && con.Libre(a.Pos.Con(0.05f), 0.2f, 1f)) mal.Append(" árbol " + a.Pos);
            Ver.Si(n > 200, "edificios nuevos: " + n); Ver.Si(mal.Length == 0, "no chocan:" + mal);
        }

        [Prueba] static void NadaEnLaCalleNiEnElAgua()
        {
            Armar(); StringBuilder mal = new StringBuilder(); float t;
            foreach (EdificioMapa e in lleno.Edificios)
            {
                if (!Nuevo(e.Id)) continue; V2 f = Mate.Dir(e.Rot), r = f.Derecha; List<V2> pts = new List<V2> { e.Pos };
                for (int i = -1; i <= 1; i += 2) for (int k = -1; k <= 1; k += 2) { pts.Add(e.Pos + f * (k * e.Tam.Z * 0.5f) + r * (i * e.Tam.X * 0.5f)); pts.Add(e.Pos + f * (k * e.Tam.Z * 0.5f)); pts.Add(e.Pos + r * (i * e.Tam.X * 0.5f)); }
                foreach (V2 p in pts)
                {
                    foreach (CalleMapa c in lleno.Calles) for (int i = 1; i < c.Puntos.Count; i++) if (Mate.DistSegmento(p, c.Puntos[i - 1], c.Puntos[i], out t) < c.Medio + c.Vereda + (c.Rodada ? 0.3f : 0.6f)) { mal.Append(" " + e.Id + " pisa " + c.Id); goto otro; }
                    if (Math.Abs(con.AlturaTerreno(p.X, p.Z)) > 0.05f) { mal.Append(" " + e.Id + " en desnivel " + p); goto otro; }
                    if (con.SoloAuto(p.X, p.Z) != con.SoloAuto(e.Pos.X, e.Pos.Z)) { mal.Append(" " + e.Id + " en la reja de un sector"); goto otro; }
                }
            otro:;
            }
            Ver.Si(mal.Length == 0, mal.ToString());
        }

        [Prueba] static void TiendasAbiertas()
        {
            Armar(); Lugar disco = Disco(lleno); List<EdificioMapa> t = new List<EdificioMapa>(); HashSet<string> rubros = new HashSet<string>(); float s;
            foreach (EdificioMapa e in lleno.Edificios) if (Poblado.EsTienda(e.Tipo)) { t.Add(e); rubros.Add(Poblado.Rubro(e.Tipo)); Ver.Si(Poblado.Nombre(e.Tipo) != "ABIERTO" && Poblado.Nombre(e.Tipo).Length > 8, "nombre de " + e.Tipo); }
            Ver.Si(t.Count >= 15 && t.Count <= Poblado.MaxTiendas, "tiendas: " + t.Count); foreach (string r in new[] { "peluqueria", "ferreteria", "colchones", "optica", "sushi" }) Ver.Si(rubros.Contains(r), "falta " + r);
            foreach (EdificioMapa a in t)
            {
                Ver.Si(DistDisco(disco, a.Pos) > Poblado.LejosDisco, a.Id + " muy cerca de la disco"); foreach (EdificioMapa b in t) Ver.Si(a == b || V2.Dist(a.Pos, b.Pos) > 70f, a.Tipo + " y " + b.Tipo + " amontonadas");
                V2 frente = MapaDatos.Junto(a.Pos, a.Rot, 0f, a.Tam.Z * 0.5f + 1.5f); bool mira = false; foreach (CalleMapa c in lleno.Calles) if (c.Rodada) for (int i = 1; i < c.Puntos.Count; i++) if (Mate.DistSegmento(frente, c.Puntos[i - 1], c.Puntos[i], out s) < c.Medio + c.Vereda + 1f) mira = true;
                Ver.Si(mira, a.Tipo + " no da a la calle"); Ver.Si(!con.Libre(a.Pos.Con(0.05f), 0.2f, 1f), a.Tipo + " no choca");
            }
        }

        [Prueba] static void RutasSiguenConRelleno()
        {
            Armar(); V2 ini = con.BuscarLugar("candelaria").Acceso; List<V2> r = new List<V2>(), r0 = new List<V2>(); StringBuilder mal = new StringBuilder(); float total0 = 0f, total = 0f; int n = 0;
            List<KeyValuePair<string, V2>> metas = new List<KeyValuePair<string, V2>>(); foreach (Lugar l in con.Lugares) metas.Add(new KeyValuePair<string, V2>(l.Id, l.Entrada)); foreach (CasaAmigo c in con.Casas) if (!c.Lejos && !c.Afuera) metas.Add(new KeyValuePair<string, V2>(c.Id, c.Reja));
            foreach (KeyValuePair<string, V2> m in metas)
            {
                bool antes = sin.Ruta(ini, m.Value, r0, ModoRuta.Calle), ahora = con.Ruta(ini, m.Value, r, ModoRuta.Calle); if (!antes) continue; n++;
                if (!ahora) { mal.Append(" " + m.Key + ":sin ruta"); continue; } if (V2.Dist(r[r.Count - 1], m.Value) > 1.2f) mal.Append(" " + m.Key + ":no llega " + r[r.Count - 1]);
                float l0 = Largo(ini, r0), l1 = Largo(ini, r); total0 += l0; total += l1; if (l1 > l0 * 1.12f + 15f) mal.Append(" " + m.Key + ":rodea " + l0.ToString("0") + "->" + l1.ToString("0"));
                string x = Caminar(con, ini, r, n % 2 == 0); if (x != "") mal.Append("\n         " + m.Key + ": " + x);
            }
            Console.WriteLine("       " + n + " rutas, " + (total / Math.Max(1f, total0) * 100f).ToString("0.0") + "% del largo sin relleno");
            Ver.Si(n > 50, "rutas probadas " + n); Ver.Si(total < total0 * 1.03f, "rutas más largas: " + total + " vs " + total0); Ver.Si(mal.Length == 0, mal.ToString());
        }

        [Prueba] static void SeCaminaEntreLasCasasNuevas()
        {
            // de la puerta de una casa nueva a la de otra, por donde sea (ModoRuta.Libre): hay ruta y se llega caminando o corriendo
            Armar(); List<V2> puertas = new List<V2>(); foreach (EdificioMapa e in lleno.Edificios) if (Nuevo(e.Id) && e.Tipo != "galpon") puertas.Add(con.Caminable(MapaDatos.Junto(e.Pos, e.Rot, 0f, e.Tam.Z * 0.5f + 2.5f)));
            Azar az = new Azar(41); List<V2> r = new List<V2>(); StringBuilder mal = new StringBuilder(); int n = 0, sinRuta = 0; pasos = 0;
            for (int i = 0; i < puertas.Count && n < 90; i += 3)
            {
                V2 a = puertas[i], b = a; for (int k = 0; k < 40; k++) { V2 c = puertas[az.Entre(0, puertas.Count)]; if (V2.Dist(a, c) > 25f && V2.Dist(a, c) < 200f) { b = c; break; } } if (V2.Dist(a, b) < 20f || con.SoloAuto(a.X, a.Z) || con.SoloAuto(b.X, b.Z)) continue; n++;
                if (!con.Ruta(a, b, r, ModoRuta.Libre)) { if (sin.Ruta(a, b, r, ModoRuta.Libre)) sinRuta++; continue; }
                string x = Caminar(con, a, r, n % 2 == 0); if (x != "") mal.Append("\n         " + a + " a " + b + ": " + x);
            }
            Console.WriteLine("       " + n + " caminatas entre casas nuevas, " + (pasos / 30) + " s caminando"); Ver.Si(n > 40, "probadas " + n); Ver.Si(sinRuta == 0, sinRuta + " sin ruta"); Ver.Si(mal.Length == 0, mal.ToString());
        }
        [Prueba] static void CorriendoComoLocosNadieQuedaAdentro()
        {
            // como PruebaMapa, pero en el pueblo con relleno y partiendo cerca de lo nuevo
            Armar(); Azar az = new Azar(23); int metidos = 0; string donde = ""; List<EdificioMapa> nuevos = new List<EdificioMapa>(); foreach (EdificioMapa e in lleno.Edificios) if (Nuevo(e.Id)) nuevos.Add(e);
            for (int k = 0; k < 40; k++)
            {
                EdificioMapa x = nuevos[az.Entre(0, nuevos.Count)]; EstadoMov e = new EstadoMov { Pos = Arriba(con, con.Caminable(MapaDatos.Junto(x.Pos, x.Rot, 0f, x.Tam.Z * 0.5f + 3f))), EnSuelo = true, Pila = 100f }; ParamMov p = ParamMov.Normal; p.Velocidad = 1.9f; p.PilaInfinita = true; V2 rumbo = new V2(0, 1); int seguidos = 0;
                for (int i = 0; i < 30 * 30; i++)
                {
                    if (i % 25 == 0) rumbo = Mate.Dir(az.Entre(0f, Mate.DosPI)); Movimiento.Paso(ref e, new Entrada { Mover = rumbo, Botones = Boton.Correr | (az.Prob(0.3f) ? Boton.Saltar : 0) }, p, con);
                    seguidos = con.Libre(e.Pos, Reglas.Radio - 0.03f, Reglas.Alto) ? 0 : seguidos + 1; if (seguidos > 6) { metidos++; donde = e.Pos + " " + e.Estado; }
                    if (e.Pos.Y < -1.5f && con.EnRio(e.Pos.X, e.Pos.Z)) { e.Pos = Arriba(con, con.Caminable(e.Pos.XZ)); e.Vel = new V3(0, 0, 0); }
                }
            }
            Ver.Si(metidos <= 12, metidos + " veces metido en algo, ej " + donde);
        }
        [Prueba] static void LoQueSeBuscaSigueALaMano()
        {
            // bancas, puntos del mapa, entradas y accesos: siguen caminables donde estaban
            Armar(); StringBuilder mal = new StringBuilder(); List<KeyValuePair<string, V2>> p = new List<KeyValuePair<string, V2>>();
            foreach (BancaMapa b in lleno.Bancas) p.Add(new KeyValuePair<string, V2>("banca " + b.Id, b.Pos)); foreach (PuntoMapa e in lleno.Puntos) { p.Add(new KeyValuePair<string, V2>("punto " + e.Id, e.Pos)); foreach (V2 q in e.Otros) p.Add(new KeyValuePair<string, V2>("punto " + e.Id, q)); }
            foreach (Lugar l in con.Lugares) { p.Add(new KeyValuePair<string, V2>(l.Id + " entrada", l.Entrada)); p.Add(new KeyValuePair<string, V2>(l.Id + " acceso", l.Acceso)); } foreach (CasaAmigo c in con.Casas) p.Add(new KeyValuePair<string, V2>(c.Id + " acceso", c.Acceso));
            foreach (KeyValuePair<string, V2> x in p) { V2 a = sin.Caminable(x.Value), b = con.Caminable(x.Value); if (V2.Dist(a, b) > 1.5f) mal.Append(" " + x.Key + " " + a + "->" + b); }
            Ver.Si(mal.Length == 0, "se movió:" + mal);
        }

        [Prueba] static void CargaRapida()
        {
            Process yo = Process.GetCurrentProcess(); double mejor = 1e9; string js = Json();
            for (int i = 0; i < 4 && (i < 2 || mejor >= 900); i++) { MapaDatos d = MapaDatos.Leer(js); yo.Refresh(); double t0 = yo.TotalProcessorTime.TotalMilliseconds; Relleno.Completar(d); yo.Refresh(); mejor = Math.Min(mejor, yo.TotalProcessorTime.TotalMilliseconds - t0); }
            Console.WriteLine("       relleno completo: " + mejor.ToString("0") + " ms de procesador"); Ver.Si(mejor < 900, "relleno lento: " + mejor + " ms");
        }

        [Prueba] static void TiendasSeDibujan()
        {
            // cada rubro en una cuadra de juguete: arma mallas sanas y lo de adentro queda dentro de la caja (más letrero, toldo y bandera)
            foreach (string[] ru in Poblado.Rubros)
            {
                Plano pl = new Plano { Min = new V2(-40, -40), Max = new V2(40, 40) }; pl.Calles.Add(new CalleP { Id = "a", Nombre = "A", Ancho = 8.5f, Vereda = 2.5f, Pts = new List<V2> { new V2(-40, 19), new V2(40, 19) } });
                for (int k = 0; k < 2; k++) pl.Obras.Add(new ObraP { Id = Poblado.Marca + "t" + k, Tipo = "tienda_" + ru[0] + "_" + k, Estilo = "relleno", Pos = new V2(k * 20f - 10f, 3f), Tam = new V2(10f + k * 2f, 11f), Rot = 0f, Alto = k == 0 ? 4.6f : 7.6f, Pisos = 1 + k, Color = Tinta.H(0xd8c7a3), ColorTecho = Tinta.H(0x9aa0a3), Toldo = Tinta.H(0xb93a3f), Local = true });
                Constructor c = new Constructor(pl); c.Todo(); int nv = 0;
                foreach (CeldaC k in c.Celdas) foreach (Nivel nivel in new[] { Nivel.Cuerpo, Nivel.Detalle })
                    {
                        Malla m = k[nivel]; nv += m.NV; for (int i = 0; i < m.NI; i++) Ver.Si(m.I[i] >= 0 && m.I[i] < m.NV, ru[0] + ": índice fuera");
                        for (int i = 0; i < m.NV; i++) { Vert v = m.V[i]; Ver.Si(!float.IsNaN(v.X + v.Y + v.Z), ru[0] + ": NaN"); if (v.Y < 0.5f || v.Y > 7.9f) continue; Ver.Si(v.Z < 3f + 5.5f + 1.6f && v.Z > 3f - 5.5f - 0.5f && Math.Abs(v.X) < 22f, ru[0] + ": algo se sale del local en " + v.X + "," + v.Y + "," + v.Z); }
                    }
                Ver.Si(nv > 1500, ru[0] + ": casi no dibuja (" + nv + " vértices)"); Ver.Si(c.Focos.Count >= 4, ru[0] + ": sin luz");
            }
        }
    }
}
