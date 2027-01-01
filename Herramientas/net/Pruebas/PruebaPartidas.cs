using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Cande.Pruebas
{
    /// <summary>Cuentas de muchas noches jugadas solo por amigos de la máquina en el pueblo de verdad.</summary>
    sealed class Resumen
    {
        public int Noches, Gente, Bien, Regular, Mal, Lejos, SuCasa, SinJefa, Colgadas, Pegados, Fuera, Excepciones, Rescates, Levantados, Caidas, Ticks, Lentos;
        public readonly List<float> Minutos = new List<float>(); public readonly List<string> Fallas = new List<string>(), Rarezas = new List<string>(); public double MsTotal, MsPeor; public string DondePeor = ""; public readonly int[] Ms = new int[4000];       // histograma en centésimas de ms
        public readonly SortedDictionary<string, int> Finales = new SortedDictionary<string, int>(), Causas = new SortedDictionary<string, int>(), Poderes = new SortedDictionary<string, int>(), Items = new SortedDictionary<string, int>(), Recogidos = new SortedDictionary<string, int>(), Lugares = new SortedDictionary<string, int>(), Npcs = new SortedDictionary<string, int>(), Tocados = new SortedDictionary<string, int>(), Mods = new SortedDictionary<string, int>(), Avisos = new SortedDictionary<string, int>(), Ubers = new SortedDictionary<string, int>();
        public readonly SortedDictionary<string, int[]> PorAmigo = new SortedDictionary<string, int[]>();          // noches, buenas, suma de paradas
        public static void Uno(SortedDictionary<string, int> d, string k, int n = 1) { if (string.IsNullOrEmpty(k)) k = "?"; int v; d.TryGetValue(k, out v); d[k] = v + n; }
        static void Junta(SortedDictionary<string, int> a, SortedDictionary<string, int> b) { foreach (KeyValuePair<string, int> x in b) Uno(a, x.Key, x.Value); }
        public void Tiempo(double ms, string cual, float t) { MsTotal += ms; Ticks++; Ms[Math.Min(Ms.Length - 1, (int)(ms * 100))]++; if (ms > 6) Lentos++; if (ms > MsPeor) { MsPeor = ms; DondePeor = cual + " a los " + t.ToString("0.0") + " s"; } }
        public double Percentil(double p) { long tot = 0, va = 0; foreach (int n in Ms) tot += n; for (int i = 0; i < Ms.Length; i++) { va += Ms[i]; if (va >= tot * p) return i / 100.0; } return 0; }
        public void Sumar(Resumen o)
        {
            Noches += o.Noches; Gente += o.Gente; Bien += o.Bien; Regular += o.Regular; Mal += o.Mal; Lejos += o.Lejos; SuCasa += o.SuCasa; SinJefa += o.SinJefa; Colgadas += o.Colgadas; Pegados += o.Pegados; Fuera += o.Fuera; Excepciones += o.Excepciones; Rescates += o.Rescates; Levantados += o.Levantados; Caidas += o.Caidas; Ticks += o.Ticks; Lentos += o.Lentos; MsTotal += o.MsTotal; if (o.MsPeor > MsPeor) { MsPeor = o.MsPeor; DondePeor = o.DondePeor; }
            for (int i = 0; i < Ms.Length; i++) Ms[i] += o.Ms[i]; Minutos.AddRange(o.Minutos); Fallas.AddRange(o.Fallas); Rarezas.AddRange(o.Rarezas); Junta(Finales, o.Finales); Junta(Causas, o.Causas); Junta(Poderes, o.Poderes); Junta(Items, o.Items); Junta(Recogidos, o.Recogidos); Junta(Lugares, o.Lugares); Junta(Npcs, o.Npcs); Junta(Tocados, o.Tocados); Junta(Mods, o.Mods); Junta(Avisos, o.Avisos); Junta(Ubers, o.Ubers);
            foreach (KeyValuePair<string, int[]> x in o.PorAmigo) { int[] v; if (!PorAmigo.TryGetValue(x.Key, out v)) PorAmigo[x.Key] = v = new int[3]; for (int i = 0; i < 3; i++) v[i] += x.Value[i]; }
        }
        public float Min(float p) { if (Minutos.Count == 0) return 0f; Minutos.Sort(); return Minutos[Math.Min(Minutos.Count - 1, (int)(Minutos.Count * p))]; }
        public float Porcentaje(int n) { return Gente == 0 ? 0f : 100f * n / Gente; }
        static string Lista(string titulo, SortedDictionary<string, int> d)
        { List<KeyValuePair<string, int>> l = new List<KeyValuePair<string, int>>(d); l.Sort((a, b) => b.Value.CompareTo(a.Value)); StringBuilder s = new StringBuilder(titulo + " (" + l.Count + "): "); foreach (KeyValuePair<string, int> x in l) s.Append(x.Key + " " + x.Value + ", "); return s.ToString().TrimEnd(',', ' '); }
        static string Faltan(string titulo, IEnumerable<string> todos, SortedDictionary<string, int> d) { StringBuilder s = new StringBuilder(); foreach (string x in todos) if (!d.ContainsKey(x)) s.Append(" " + x); return s.Length == 0 ? null : "  NUNCA " + titulo + ":" + s; }
        public string Texto(Catalogo f, IMundo m)
        {
            StringBuilder s = new StringBuilder(); Action<string> l = x => { if (x != null) s.AppendLine(x); };
            l(Noches + " noches, " + Gente + " amigos: excepciones " + Excepciones + ", colgadas " + Colgadas + ", pegados " + Pegados + ", fuera del mundo " + Fuera);
            l("duracion en minutos: p10 " + Min(0.1f).ToString("0.0") + ", mediana " + Min(0.5f).ToString("0.0") + ", p90 " + Min(0.9f).ToString("0.0"));
            l("durmieron bien " + Porcentaje(Bien).ToString("0.0") + "%, regular " + Porcentaje(Regular).ToString("0.0") + "%, mal " + Porcentaje(Mal).ToString("0.0") + "%; en casa lejos " + Porcentaje(Lejos).ToString("0.0") + "%, en la suya " + Porcentaje(SuCasa).ToString("0.0") + "%; caídas " + Caidas + ", levantados " + Levantados + ", rescates " + Rescates + "; noches sin jefa " + SinJefa);
            l("tick: medio " + (MsTotal / Math.Max(1, Ticks)).ToString("0.000") + " ms, p50 " + Percentil(0.5).ToString("0.00") + ", p99 " + Percentil(0.99).ToString("0.00") + ", p99.9 " + Percentil(0.999).ToString("0.00") + ", peor " + MsPeor.ToString("0.0") + " (" + DondePeor + "), de mas de 6 ms " + Lentos + " de " + Ticks);
            l(Lista("finales", Finales)); l(Lista("los botaron", Tocados)); l(Lista("los noqueo", Causas)); l(Lista("poderes", Poderes)); List<string> t = new List<string>(); foreach (FichaJugable x in f.Jugables) t.Add(x.PoderId); l(Faltan("poder", t, Poderes));
            l(Lista("items usados", Items)); t.Clear(); foreach (ItemInfo x in CatalogoItems.Todos) if (x.Tipo != "clave" && x.Tipo != "plata" && x.Tipo != "servicio") t.Add(x.Id); l(Faltan("item", t, Items)); l(Lista("recogidos", Recogidos));
            l(Lista("paradas", Lugares)); t.Clear(); foreach (Lugar x in m.Lugares) t.Add(x.Id); l(Faltan("lugar", t, Lugares)); l(Lista("npcs que aparecieron", Npcs)); t.Clear(); foreach (FichaNpc x in f.Npcs) t.Add(x.Id); l(Faltan("npc", t, Npcs)); l(Lista("modificadores", Mods)); l(Lista("avisos", Avisos)); l(Lista("uber", Ubers));
            StringBuilder a = new StringBuilder("por amigo (% bien, paradas): "); foreach (KeyValuePair<string, int[]> x in PorAmigo) a.Append(x.Key + " " + (100 * x.Value[1] / Math.Max(1, x.Value[0])) + "% " + (x.Value[2] / (float)Math.Max(1, x.Value[0])).ToString("0.0") + ", "); l(a.ToString());
            for (int i = 0; i < Fallas.Count && i < 12; i++) l("  FALLA " + Fallas[i]); for (int i = 0; i < Rarezas.Count && i < 25; i++) l("  raro: " + Rarezas[i]); return s.ToString();
        }
    }

    /// <summary>Tiempo de procesador de este hilo: no cuenta lo que la máquina le presta a otros programas.</summary>
    static class Reloj
    {
        struct Hora { public long S, Ns; } [DllImport("libc", EntryPoint = "clock_gettime")] static extern int Leer(int cual, out Hora h);
        static readonly bool linux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && IntPtr.Size == 8;
        public static double Ms() { Hora h; return linux && Leer(3, out h) == 0 ? h.S * 1000.0 + h.Ns / 1e6 : Stopwatch.GetTimestamp() * 1000.0 / Stopwatch.Frequency; }
    }

    static class Simulador
    {
        public const float MaxMinutos = 22f;
        public static string Archivo(string cual) { DirectoryInfo d = new DirectoryInfo(Directory.GetCurrentDirectory()); while (d != null && !File.Exists(Path.Combine(d.FullName, cual))) d = d.Parent; Ver.Si(d != null, "no encuentro " + cual); return File.ReadAllText(Path.Combine(d.FullName, cual)); }
        const string Datos = "Assets/Candelaria/Resources/Datos/"; static string mapa; static Catalogo fichas;
        /// <summary>Con CANDE_RELLENO=1 el pueblo trae el relleno que se ve en el juego (casas, árboles, muebles y autos de Relleno), como SistemaCiudad.LeerMundo.</summary>
        public static MapaPueblo Pueblo() { if (mapa == null) mapa = Archivo(Datos + "mapa.json"); if (Environment.GetEnvironmentVariable("CANDE_RELLENO") == null) return MapaPueblo.Leer(mapa); MapaDatos d = MapaDatos.Leer(mapa); Cande.Ciudad.Relleno.Completar(d); return new MapaPueblo(d); }
        /// <summary>El pueblo con la disco y los locales por dentro, como en el juego.</summary>
        public static IMundo Mundo() { return FabricaSala.Envolver(Pueblo()); }
        public static Catalogo Fichas() { return fichas ?? (fichas = Catalogo.Leer(Archivo(Datos + "personajes.json"))); }

        /// <summary>Juega esas noches repartidas en hilos: cada hilo tiene su propio pueblo.</summary>
        public static Resumen Jugar(int noches, int semilla, int hilos = 0)
        {
            if (hilos <= 0) hilos = Environment.ProcessorCount; Catalogo f = Fichas(); Pueblo(); int sigue = -1; Resumen todo = new Resumen(); List<Thread> l = new List<Thread>();
            for (int h = 0; h < hilos; h++)
            {
                Thread t = new Thread(() => { Resumen r = new Resumen(); IMundo m = Mundo(); int i; while ((i = Interlocked.Increment(ref sigue)) < noches) Noche(m, f, semilla + i, 1 + i % 8, r); lock (todo) todo.Sumar(r); }, 16 << 20); t.Start(); l.Add(t);
            }
            foreach (Thread t in l) t.Join(); return todo;
        }

        sealed class Vista { public V2 P; public float T; }
        public static void Noche(IMundo m, Catalogo f, int semilla, int bots, Resumen r)
        {
            string cual = "semilla " + semilla + " con " + bots + " bots"; Sala s = FabricaSala.Nueva(m, f, semilla); HashSet<int> vistos = new HashSet<int>(); bool jefa = false; Dictionary<int, Vista> marcas = new Dictionary<int, Vista>(); ModuloAmigos ia = s.Mod<ModuloAmigos>();
            s.AlAviso += (c, q, x) => { Resumen.Uno(r.Avisos, c); if (c == "poder") Resumen.Uno(r.Poderes, x); else if (c == "parada") Resumen.Uno(r.Lugares, x); else if (c == "bajo_uber") Resumen.Uno(r.Ubers, x); }; s.AlMorir += (a, q, c) => Resumen.Uno(r.Causas, c);
            try
            {
                for (int i = 0; i < bots; i++) s.Entrar("Bot " + i, true); s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar();
                int tope = (int)(MaxMinutos * 60f * Reglas.Hz), n = 0;
                for (; n < tope && s.Fase == Fase.Run; n++)
                {
                    double t0 = Reloj.Ms(); s.Avanzar(); r.Tiempo(Reloj.Ms() - t0, cual, s.TFase);
                    for (int i = 0; i < s.Eventos.Count; i++) { Evento e = s.Eventos[i]; if (e.Tipo == TipoEvento.Item) { if (e.N == 2f) Resumen.Uno(r.Items, Cosas.Tipo(e.Txt)); else if (e.N == 1f) Resumen.Uno(r.Recogidos, Cosas.Tipo(e.Txt)); } else if (e.Tipo == TipoEvento.Jefa && e.N == 1f) jefa = true; else if (e.Tipo == TipoEvento.Revivido) r.Levantados++; else if (e.Tipo == TipoEvento.Caido) { r.Caidas++; Resumen.Uno(r.Tocados, e.Txt); } }
                    if (n % 30 == 0) Mirar(s, m, ia, vistos, marcas, r, cual);
                }
                if (s.Fase == Fase.Run) { r.Colgadas++; StringBuilder b = new StringBuilder(cual + " no termina:"); foreach (Monito x in s.Monitos) if (!x.Llego) b.Append(" " + x.Ficha.Id + " " + ia.QueHace(x) + " " + x.Mov.Estado + " " + x.Pos + " sueño " + (int)x.Sueno); r.Fallas.Add(b.ToString()); }
                r.Noches++; r.Minutos.Add(n / 60f / Reglas.Hz); if (!jefa) r.SinJefa++; for (int b = 0; b < 10; b++) if (((int)s.Run.Mods >> b & 1) != 0) Resumen.Uno(r.Mods, ((Modificador)(1 << b)).ToString()); Cerrar(s, m, r);
            }
            catch (Exception x) { r.Excepciones++; r.Fallas.Add(cual + " a los " + (int)s.TFase + " s: " + x); }
        }
        /// <summary>Una vez por segundo: quien aparecio, quien se salio del mundo y quien quiere caminar y no avanza.</summary>
        static void Mirar(Sala s, IMundo m, ModuloAmigos ia, HashSet<int> vistos, Dictionary<int, Vista> marcas, Resumen r, string cual)
        {
            foreach (Npc n in s.Npcs) if (vistos.Add(n.Id)) Resumen.Uno(r.Npcs, n.Ficha.Id);
            foreach (Monito a in s.Monitos)
            {
                if (!a.EnPie) { marcas.Remove(a.Id); continue; } V3 p = a.Pos; if (float.IsNaN(p.X) || p.X < m.Min.X || p.X > m.Max.X || p.Z < m.Min.Z || p.Z > m.Max.Z || p.Y < -6f && ((MundoConInteriores)m).En(p) == null || p.Y > 60f) { r.Fuera++; r.Rarezas.Add(cual + ": " + a.Ficha.Id + " fuera en " + p); }
                Vista v; if (!marcas.TryGetValue(a.Id, out v)) marcas[a.Id] = v = new Vista { P = p.XZ };
                bool quiere = a.Ent.Mover.Largo > 0.5f && a.Mov.Estado != Estado.EnAuto && a.Mov.Estado != Estado.Adentro && a.Cargando == 0; if (V2.Dist(v.P, p.XZ) > 2.5f || !quiere) { if (V2.Dist(v.P, p.XZ) > 2.5f) { v.P = p.XZ; v.T = 0f; } continue; }
                v.T += 1f; if (v.T < 15f) continue; v.T = 0f; r.Pegados++; r.Rarezas.Add(cual + " a los " + (int)s.TFase + " s: " + a.Ficha.Id + " pegado en " + p + " (" + ia.QueHace(a) + ", " + a.Mov.Estado + ")");
            }
        }
        static void Cerrar(Sala s, IMundo m, Resumen r)
        {
            foreach (Monito a in s.Monitos)
            {
                if (a.Fantasma) continue; string d = a.Donde, k = d; bool bien = ModuloReja.Bien(a); CasaAmigo c = d.StartsWith("casa:") ? m.BuscarCasa(Cosas.De(d)) : null; r.Gente++; r.Rescates += a.Rescates; int[] v; if (!r.PorAmigo.TryGetValue(a.Ficha.Id, out v)) r.PorAmigo[a.Ficha.Id] = v = new int[3]; v[0]++; v[2] += a.Paradas.Count; if (bien) v[1]++;
                if (c != null) { bool suya = string.Equals(c.Apodo, a.Ficha.Id, StringComparison.OrdinalIgnoreCase); k = (suya ? "mi_casa" : "casa_amigo") + (c.Lejos ? "_lejos" : ""); if (c.Lejos) r.Lejos++; if (suya) r.SuCasa++; }
                else if (d == "") { k = "calle"; foreach (Lugar l in m.Lugares) if (V2.Dist(l.Entrada, a.Pos.XZ) < 14f) k = l.Tipo == "bencinera" ? "copec" : l.Hace("cura") || l.Hace("compra") ? "local" : k; if (s.Run.Hora >= Reglas.HoraSol) k = "cana_mortal"; }
                Resumen.Uno(r.Finales, k); if (bien) r.Bien++; else if (d == "after" || d == "vieja") r.Regular++; else r.Mal++;
            }
        }

        /// <summary>dotnet run -- simular [noches] [semilla] [hilos]</summary>
        public static int Consola(string[] a)
        {
            int n = a.Length > 1 ? int.Parse(a[1]) : 200, sem = a.Length > 2 ? int.Parse(a[2]) : 1, h = a.Length > 3 ? int.Parse(a[3]) : 0; Stopwatch w = Stopwatch.StartNew(); Resumen r = Jugar(n, sem, h);
            Console.Write(r.Texto(Fichas(), Pueblo())); Console.WriteLine("listo en " + w.Elapsed.TotalSeconds.ToString("0.0") + " s"); return r.Excepciones + r.Colgadas == 0 ? 0 : 1;
        }
    }

    static class PruebaPartidas
    {
        [Prueba] static void VeinteNochesSinPersonas()
        {
            Resumen r = Simulador.Jugar(20, 9001); Console.Write("       " + r.Texto(Simulador.Fichas(), Simulador.Pueblo()).Replace("\n", "\n       ")); Console.WriteLine();
            Ver.Si(r.Excepciones == 0, "sin excepciones: " + (r.Fallas.Count > 0 ? r.Fallas[0] : "")); Ver.Si(r.Colgadas == 0, "ninguna se cuelga: " + (r.Fallas.Count > 0 ? r.Fallas[0] : "")); Ver.Si(r.Fuera == 0, "nadie se sale del mundo");
        }

        /// <summary>Le sopla a cada cliente lo que haría un amigo de la máquina en su lugar. El cliente lo aprieta, viaja por la red y la sala usa lo que llegó.</summary>
        sealed class Apuntador : Modulo
        {
            public readonly Entrada[] Sopla = new Entrada[Reglas.MaxJugadores];
            public override void Tick(float dt) { foreach (Asiento a in S.Asientos) { if (a == null) continue; a.Conectado = false; Monito m = S.MonitoDe(a.Slot); if (m == null || m.Fantasma || m.Llego) { Sopla[a.Slot] = new Entrada(); continue; } Sopla[a.Slot] = m.Ent; m.Ent = a.Ultima; m.EntAntes = antes[a.Slot]; antes[a.Slot] = a.Ultima; } }
            readonly Entrada[] antes = new Entrada[Reglas.MaxJugadores];
        }
        [Prueba] static void CuatroClientesJueganUnaNocheEntera()
        {
            TransporteMemoria red = new TransporteMemoria(7) { Latencia = 0.05f, Variacion = 0.02f, Perdida = 0.03f, Duplicados = 0.01f, Desorden = 0.03f }; Catalogo f = Simulador.Fichas(); Apuntador ap = new Apuntador(); Sala s = FabricaSala.Nueva(Simulador.Mundo(), f, 4).Con(ap);
            List<IPartida> ps = new List<IPartida>(); PartidaLocal h = new PartidaLocal(s, "Dueño", "lillo", red, "NOCHE1"); ps.Add(h); int[] cons = new int[4]; for (int i = 1; i < 4; i++) ps.Add(new ClientePartida(red.NuevoCliente(out cons[i]), Simulador.Mundo(), f, "Visita " + i, new[] { "", "abdo", "pepo", "risv" }[i], 500 + i));
            StringBuilder[] vio = { new StringBuilder(), new StringBuilder(), new StringBuilder(), new StringBuilder() }; List<float> corr = new List<float>(); int[] van = new int[4]; float[] falta = new float[4]; Azar az = new Azar(3); bool empezo = false; Evento e; const float paso = 0.008f; float t = 0f, peorTick = 0f; int fallas = 0;
            for (; t < 60f * Simulador.MaxMinutos && s.Fase != Fase.Final; t += paso)
            {
                red.Avanzar(paso); if (!empezo && t > 1f) { empezo = true; foreach (IPartida p in ps) Ver.Si(p.Conectada, "conectado: " + p.Error); h.Mensaje("empezar", 77); }
                for (int i = 0; i < 4; i++)
                {
                    falta[i] -= paso; if (falta[i] > 0f) continue; float dt = (i == 0 ? 0.0167f : 0.02f + i * 0.004f) * az.Entre(0.8f, 1.2f); falta[i] += dt; IPartida p = ps[i]; double a = i == 0 ? Reloj.Ms() : 0; p.Actualizar(dt, ap.Sopla[p.MiSlot < 0 ? 0 : p.MiSlot]); if (i == 0 && t > 15f) peorTick = Math.Max(peorTick, (float)(Reloj.Ms() - a));
                    while (p.SacarEvento(out e)) if (e.Tipo == TipoEvento.Fase || e.Tipo == TipoEvento.Dormido || e.Tipo == TipoEvento.Muerto || e.Tipo == TipoEvento.Revivido || e.Tipo == TipoEvento.Reja || e.Tipo == TipoEvento.Premio || e.Tipo == TipoEvento.Jefa) vio[i].Append(e.Tipo + ":" + e.A + ":" + e.N.ToString("0") + " ");
                    ClientePartida c = p as ClientePartida; if (c == null) continue; if (c.Correcciones != van[i]) { van[i] = c.Correcciones; corr.Add(c.UltimaCorreccion); } fallas = Math.Max(fallas, c.Fallas); Ver.Si(t < 1f || c.Conectada, "sigue conectado a los " + (int)s.TFase + " s: " + c.Error);
                }
            }
            Ver.Si(s.Fase == Fase.Final, "la noche termina: van " + (int)s.TFase + " s"); for (int k = 0; k < 400; k++) { red.Avanzar(paso); for (int i = 0; i < 4; i++) { ps[i].Actualizar(paso, new Entrada()); while (ps[i].SacarEvento(out e)) if (e.Tipo == TipoEvento.Fase || e.Tipo == TipoEvento.Dormido || e.Tipo == TipoEvento.Muerto || e.Tipo == TipoEvento.Revivido || e.Tipo == TipoEvento.Reja || e.Tipo == TipoEvento.Premio || e.Tipo == TipoEvento.Jefa) vio[i].Append(e.Tipo + ":" + e.A + ":" + e.N.ToString("0") + " "); } }
            Ver.Si(fallas == 0, "ningún paquete hizo saltar a un cliente"); long x, y, z, w; float baja = 0f; for (int i = 1; i < 4; i++) { red.Medir(cons[i], out x, out y, out z, out w); baja = Math.Max(baja, (x + y * 40) / t / 1024f); }
            for (int i = 0; i < 4; i++)
            {
                IPartida p = ps[i]; Ver.Si(p.Run.Fase == Fase.Final && p.Run.Titular == s.Run.Titular && p.Run.Titular != "", "el mismo titular: " + p.Run.Titular); Ver.Si(vio[i].ToString() == vio[0].ToString(), "vieron lo mismo en el mismo orden, " + i); Ver.Si(p.Run.Premios.Count == s.Run.Premios.Count && p.Run.Premios.Count >= 4, "premios");
                foreach (JugadorRun j in p.Run.Jugadores) { Monito c = s.CuerpoDe(j.Slot); Ver.Si(j.Llego && j.Donde == c.Donde, "todos saben dónde amaneció " + j.Ficha + ": " + j.Donde + " / " + c.Donde); }
                for (int k = 0; k < s.Mundo.Casas.Count; k++) { Ver.Si(p.Mundo.RejaAbierta(k) == s.Mundo.RejaAbierta(k), "la misma reja " + k); } for (int k = 0; k < s.Mundo.Puentes; k++) Ver.Si(p.Mundo.PuenteCortado(k) == s.Mundo.PuenteCortado(k), "el mismo puente");
            }
            string dondes = ""; foreach (JugadorRun j in h.Run.Jugadores) dondes += j.Ficha + " " + (j.Donde == "" ? "calle" : j.Donde) + ", ";
            Console.WriteLine("       noche de " + (t / 60f).ToString("0.0") + " min con 4 clientes: corrección p95 " + Banco.P95(corr).ToString("0.00") + " m, baja " + baja.ToString("0.0") + " KB/s, peor cuadro del anfitrión " + peorTick.ToString("0.0") + " ms; " + dondes + s.Run.Titular); Ver.Si(Banco.P95(corr) < 0.4f && corr.Count > 3000, "corrección p95 " + Banco.P95(corr) + " en " + corr.Count); Ver.Si(baja < 40f, "baja " + baja);
        }
    }
}
