using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Cande;
using Cande.Vista;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Simulador
{
    /// <summary>Partida de mentira que ademas contesta como la sala: casino, llamadas, votos y minas.</summary>
    sealed class PartidaFalsa : IPartida
    {
        public bool Conectada { get { return true; } } public string Error { get { return ""; } } public bool SoyAnfitrion { get; set; } = true; public int MiSlot { get; set; } public float PingMs { get { return 30f; } } public EstadoRun Run { get; } = new EstadoRun(); public EstadoPropio Yo { get; } = new EstadoPropio(); public IMundo Mundo { get; set; } public Catalogo Fichas { get; set; }
        public readonly List<EntidadVista> L = new List<EntidadVista>(); public IList<EntidadVista> Entidades { get { return L; } } public EntidadVista Buscar(int id) { return L.Find(e => e.Id == id); } public EntidadVista Mia { get { return Buscar(Yo.MonitoId); } }
        public readonly Queue<Evento> Q = new Queue<Evento>(); public readonly List<string> Mandados = new List<string>(); public Action<string, int, float, string> Contesta; public void Actualizar(float dt, in Entrada e) { Run.TFase += dt; } public bool SacarEvento(out Evento e) { if (Q.Count > 0) { e = Q.Dequeue(); return true; } e = new Evento(); return false; }
        public void Mensaje(string t, int a = 0, float n = 0f, string x = "") { Mandados.Add(t + "(" + a + "," + n.ToString(CultureInfo.InvariantCulture) + "," + x + ")"); if (Contesta != null) Contesta(t, a, n, x); } public void Cerrar() { }
    }

    static class Programa
    {
        static Juego J; static SistemaUI U; static PartidaFalsa P; static Catalogo F; static MethodInfo paso, tarde; static Dictionary<string, float[]> medidas; static VisualElement raiz; static readonly List<Sistema> mios = new List<Sistema>();
        static T Priv<T>(object o, string n) { return (T)o.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o); }

        // SimuladorOla2 <escena> <ancho> <alto> <salida.html> <proyecto con la interfaz> <personajes.json> <mapa.json> <Ola2.uss> [medidas.txt|-] [fondo.png]
        static int Main(string[] a)
        {
            int w = int.Parse(a[1]), h = int.Parse(a[2]); Screen.width = w; Screen.height = h; string ui = Path.GetFullPath(a[4]), res = ui + "/Assets/Candelaria/Resources/UI"; if (a.Length > 8 && a[8] != "-") medidas = File.ReadAllLines(a[8]).Select(l => l.Split(' ')).ToDictionary(p => p[0], p => p.Skip(1).Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray());
            Resources.Cosas["TextAsset:Datos/personajes"] = new TextAsset { text = File.ReadAllText(a[5]) }; Resources.Cosas["Font:UI/CandeTexto"] = new Font { name = "CandeTexto" }; Resources.Cosas["Font:UI/CandeTitulo"] = new Font { name = "CandeTitulo" }; Resources.Cosas["StyleSheet:UI/Estilos"] = new StyleSheet(); Resources.Cosas["StyleSheet:UI/Ola2"] = new StyleSheet();
            GameObject c = new GameObject("cam"); Camera.main = c.AddComponent<Camera>(); Camera.main.aspect = (float)w / h; J = new GameObject("Candelaria").AddComponent<Juego>(); F = J.Fichas; U = new SistemaUI(); mios.AddRange(new Sistema[] { new SistemaSalida(), U, new SistemaPlan(), new SistemaCelularExtra(), new SistemaFavores(), new SistemaEfectosOla2(), new EnchufesOla2() });
            foreach (Sistema s in mios) { Priv<List<Sistema>>(J, "sistemas").Add(s); typeof(Sistema).GetMethod("Conectar", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(s, new object[] { J }); } paso = typeof(Juego).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance); tarde = typeof(Juego).GetMethod("LateUpdate", BindingFlags.NonPublic | BindingFlags.Instance); raiz = Priv<UIDocument>(U, "doc").rootVisualElement;
            Exportador.Escala = Math.Min(w / 1600f, h / 900f); P = new PartidaFalsa { Fichas = F, Mundo = a[6] == "-" ? new MundoPlano() : LeerMundo(a[6]) }; Escena(a[0]); Cuadros(3); if (Exportador.Malas > 0) Console.Error.WriteLine("triangulos al reves: " + Exportador.Malas);
            string css = Exportador.Css(File.ReadAllText(ui + "/Herramientas/ui/Estilos.uss") + "\n" + File.ReadAllText(a[7])), fondo = a.Length > 9 ? "url(file://" + Path.GetFullPath(a[9]) + ") 0 0/100% 100%" : "linear-gradient(#070a1c,#1a1830 45%,#2a2432 46%,#17151b)"; File.WriteAllText(a[3], Exportador.Html(raiz, css, res, medidas, fondo)); if (P.Mandados.Count > 0) Console.Error.WriteLine("mandados: " + string.Join(" ", P.Mandados.TakeLast(14))); return Debug.Errores > 0 ? 1 : 0;
        }
        static IMundo LeerMundo(string f) { Type t = typeof(Sala).Assembly.GetType("Cande.MapaPueblo"); if (t == null) return new MundoPlano(); return (IMundo)t.GetMethod("Leer").Invoke(null, new object[] { File.ReadAllText(f) }); }
        static void Cuadros(int n, float dt = 1f / 60f) { for (int i = 0; i < n; i++) { Exportador.Medir(raiz, "0", medidas); Time.frameCount++; Time.deltaTime = dt; paso.Invoke(J, null); tarde.Invoke(J, null); Keyboard.Bajas.Clear(); } }
        static void Segundos(float s) { Cuadros((int)(s * 60f)); }
        static void Tecla(Key k) { Keyboard.Bajas.Add(k); Cuadros(1); }
        static void Abrir(Fase f) { P.Run.Fase = f; typeof(Juego).GetMethod("Abrir", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(J, new object[] { P }); Cuadros(2); }
        static void Ev(TipoEvento t, string x = "", int a = 0, float n = 0f, int b = 0, V3 p = default, int para = -1) { P.Q.Enqueue(new Evento { Tipo = t, Txt = x, A = a, N = n, B = b, Pos = p, Para = para }); }
        static EntidadVista Gente(int id, string ficha, V3 p, int slot = -1, byte curadera = 60, Estado pose = Estado.DePie) { EntidadVista e = new EntidadVista { Id = id, Clase = Clase.Monito, Modelo = F.Jugable(ficha).Indice, Pos = p, Slot = slot, Pose = pose, Vida01 = 1f, Extra = curadera }; P.L.Add(e); return e; }
        static void Jugador(int slot, string nombre, string ficha) { P.Run.Jugadores.Add(new JugadorRun { Slot = slot, Nombre = nombre, Ficha = ficha, Anfitrion = slot == 0, MonitoId = slot + 1, Vivo = true }); }
        static IEnumerable<VisualElement> Todos(VisualElement v) { yield return v; for (int i = 0; i < v.childCount; i++) foreach (VisualElement x in Todos(v[i])) yield return x; }
        static bool SeVe(VisualElement v) { while (v != null) { string d; if (v.style.css.TryGetValue("display", out d) && d == "none") return false; v = v.parent; } return true; }
        static void Apretar(string texto) { foreach (Button b in Todos(raiz).OfType<Button>()) if (SeVe(b) && (b.text == texto || Todos(b).OfType<Label>().Any(l => l.text == texto))) { b.Clic(); return; } Console.Error.WriteLine("no esta el boton " + texto); }

        /// <summary>El grupo de la foto: el mismo que usa la escena 3D (VerSalida).</summary>
        static void Noche(string yo)
        {
            Lugar c = P.Mundo.BuscarLugar("candelaria"); V2 ini = c.Entrada; float r0 = c.RumboEntrada; string[] g = { yo, "lillo", "abdo", "tuto", "tala", "pascal", "ian" }; int[] cu = { 72, 58, 91, 66, 48, 77, 35 }; g = g.Distinct().ToArray();
            for (int i = 0; i < g.Length; i++) { V2 p = ini + Mate.Dir(r0) * (2f + i / 4 * 1.4f) + Mate.Dir(r0).Derecha * ((i % 4 - 1.5f) * 1.4f); EntidadVista e = Gente(i + 1, g[i], p.Con(P.Mundo.Suelo(p.X, p.Z, 2f)), i < 4 ? i : -1, (byte)cu[i]); e.Rumbo = r0; e.EsMia = i == 0; if (i < 4) Jugador(i, i == 0 ? "Pablito" : F.Jugable(g[i]).Nombre, g[i]); }
            EstadoPropio y = P.Yo; y.MonitoId = 1; y.Vida = 100; y.Curadera = 72; y.Bateria = 63; y.Sueno = 22; y.Mov.Pila = 88; y.Mov.EnSuelo = true; y.Items[0] = "billetera:" + yo; y.Cantidad[0] = 1; y.Items[1] = "llaves:" + yo; y.Cantidad[1] = 1; y.Items[2] = "celular:" + yo; y.Cantidad[2] = 1; EstadoRun r = P.Run; r.Hora = 4.12f; r.Semilla = 7; r.Numero = 1; r.Total = g.Length; r.Mods = Modificador.Lluvia | Modificador.UberCaro; r.Codigo = "KDZ7QM";
            foreach (string s in new[] { "palacios|se quedó pegado en la fila del guardarropa", "beals|se durmió en el baño de la disco", "risv|apretó skip cutscene", "valde|se puso a dar un discurso y lo dejaron" }) r.Caidos.Add(s); P.Contesta = Contesta;
        }
        static int saldo = 5000, tiro;
        static void Contesta(string t, int a, float n, string x)
        {
            if (t == "casino" && x == "saldo") Ev(TipoEvento.Telefono, "casino|saldo|", saldo); else if (t == "casino" && x == "avion" && a > 0) { saldo -= a; Ev(TipoEvento.Telefono, "casino|avion|sube", saldo); } else if (t == "casino" && x == "avion" && n == 1f) { saldo += 1172; Ev(TipoEvento.Telefono, "casino|avion|cobro:2.35", saldo, 1172); }
            else if (t == "casino" && x == "ruleta") { bool g = tiro++ == 0; saldo += g ? a : -a; Ev(TipoEvento.Telefono, "casino|ruleta|" + (g ? 28 : 0), saldo, g ? a * 2 : 0); } else if (t == "casino" && x == "tragamonedas") { saldo += a * 9; Ev(TipoEvento.Telefono, "casino|tragamonedas|completo,completo,completo", saldo, a * 10); } else if (t == "casino" && x == "retirar") Ev(TipoEvento.Telefono, "casino|aviso|Solicitud rechazada: retiro mínimo US$ 1.000.000. Siga participando", saldo);
            else if (t == "llamar") Ev(TipoEvento.Telefono, "llamada|Tuto|suena", a); else if (t == "saltar") Ev(TipoEvento.Efecto, "salida|2|4", 0);
        }
        static string Num(Vector3 v) { return v.x.ToString("0.###", CultureInfo.InvariantCulture) + "," + v.y.ToString("0.###", CultureInfo.InvariantCulture) + "," + v.z.ToString("0.###", CultureInfo.InvariantCulture); }
        static void Punto(int quien, string d, float n = 90f) { V2 p = d.StartsWith("casa:") ? P.Mundo.BuscarCasa(d.Substring(5)).Reja : P.Mundo.BuscarLugar(d.Substring(6)).Entrada; Ev(TipoEvento.Punto, d, quien, n, 1, p.Con(P.Mundo.Suelo(p.X, p.Z, 3f))); }

        static void Escena(string e)
        {
            string[] q = e.Split(':'); switch (q[0])
            {
                case "salida": Noche(q.Length > 2 ? q[2] : "pablo"); Abrir(Fase.Intro); Segundos(float.Parse(q[1], CultureInfo.InvariantCulture)); if (float.Parse(q[1], CultureInfo.InvariantCulture) > 4f) { Tecla(Key.Space); Cuadros(3); } return;
                case "votar": case "votar_listo": case "tira": Noche("pablo"); Abrir(Fase.Run); Camara(); Cuadros(2); Ev(TipoEvento.Votos, "", 0, 15); Segundos(0.6f); Ev(TipoEvento.Votos, "1=lugar:mcdonalds;104=lugar:mcdonalds;2=casa:abdo;3=lugar:copec_pronto;105=lugar:mcdonalds", 0, 9); Segundos(0.6f); if (q[0] != "votar") { Tecla(Key.Digit1); Segundos(q[0] == "tira" ? 1.3f : 0.4f); } return;
                case "plan": Noche("pablo"); foreach (EntidadVista m in P.L) m.Pos = m.Pos + new V3(-13.5f, 0f, 7f); Abrir(Fase.Run); { V3 y = P.L[0].Pos; J.Camara.transform.position = new Vector3(y.X + 0.8f, 3.1f, y.Z - 5.6f); J.Camara.transform.eulerAngles = new Vector3(4f, -6f, 0f); } { Vector3 c = J.Camara.transform.position, f = J.Camara.transform.forward; string s = "{\"n\":\"puntos\",\"pos\":[" + Num(c) + "],\"mira\":[" + Num(c + f * 10f) + "],\"fov\":62,\"puntos\":["; foreach (string d in new[] { "lugar:mcdonalds|16626746|1", "lugar:copec_pronto|14850620|0", "casa:abdo|7354290|0" }) { string[] x = d.Split('|'); V2 g = x[0].StartsWith("casa:") ? P.Mundo.BuscarCasa(x[0].Substring(5)).Reja : P.Mundo.BuscarLugar(x[0].Substring(6)).Entrada; s += (s.EndsWith("[") ? "" : ",") + "[" + Num(g.Con(P.Mundo.Suelo(g.X, g.Z, 3f)).U()) + "," + x[1] + "," + x[2] + "]"; } string sal = Environment.GetEnvironmentVariable("CANDE_PUNTOS"); if (!string.IsNullOrEmpty(sal)) File.WriteAllText(sal, s + "]}"); } Cuadros(2); Punto(-1, "lugar:mcdonalds", 0); Punto(1, "lugar:copec_pronto"); Punto(104, "casa:abdo"); Cuadros(2); Ev(TipoEvento.Punto, "Tuto", -1, 3, 2); Ev(TipoEvento.Punto, "Tala", -1, 105, 2); Ev(TipoEvento.Punto, "Abdo", 1, 2, 2); { Lugar f = P.Mundo.BuscarLugar("farmacia"); Ev(TipoEvento.Punto, "lugar:farmacia", 0, 7, 4, f.Entrada.Con(0f)); } Segundos(1.2f); return;
                case "casino": case "avion": case "avion_cae": case "avion_gana": case "ruleta": case "ruleta_gana": case "tragamonedas": case "retirar": case "sin_dolares":
                    if (q[0] == "sin_dolares") saldo = 0; Noche(q[0] == "sin_dolares" ? "prato" : "pablo"); Abrir(Fase.Run); Camara(); Cuadros(2); App("casino"); Segundos(1.2f); if (q[0].StartsWith("avion")) { Apretar("Avioncito"); Segundos(0.3f); Apretar("Despegar"); Segundos(7.2f); if (q[0] == "avion_cae") { Ev(TipoEvento.Telefono, "casino|avion|cayo:2.55", saldo); Segundos(0.25f); } else if (q[0] == "avion_gana") { foreach (Button b in Todos(raiz).OfType<Button>()) if (b.text.StartsWith("Bajarse")) { b.Clic(); break; } Segundos(0.55f); } }
                    else if (q[0].StartsWith("ruleta")) { Apretar("Ruleta"); Segundos(0.3f); Apretar("Negro"); Apretar("Girar la ruleta"); Segundos(q[0] == "ruleta" ? 2.4f : 4.4f); } else if (q[0] == "tragamonedas") { Apretar("Tragamonedas"); Segundos(0.3f); Apretar("Tirar la palanca"); Segundos(3.2f); } else if (q[0] == "retirar") { Apretar("Retirar"); Segundos(0.2f); Apretar("Retirar igual"); Segundos(0.3f); } return;
                case "llamar": case "llamando": Noche("pablo"); P.L[3].Pose = Estado.Durmiendo; Abrir(Fase.Run); Camara(); Cuadros(2); Punto(-1, "lugar:mcdonalds", 0); Ev(TipoEvento.Dormido, "", 4, 1); App("llamar"); Segundos(0.8f); if (q[0] == "llamando") { Button b = Todos(raiz).OfType<Button>().First(x => x.clases.Contains("o2-ll-b") && SeVe(x)); b.Clic(); Segundos(1f); } return;
                case "instagram": case "tinder": Noche("pablo"); Abrir(Fase.Run); Camara(); Cuadros(2); App(q[0]); Segundos(0.6f); return;
                case "charla": case "invita": Noche("pablo"); Abrir(Fase.Run); Camara(); Cuadros(2); { string mina = F.Npcs.First(x => x.Clase == "mina").Nombre; Ev(TipoEvento.Telefono, "tinder|" + mina + "|Hola, ¿tú no estabas en Cande recién?"); Ev(TipoEvento.Telefono, "tinder|" + mina + "|¿Y dónde andas ahora?|En la Copec, todo bajo control/Perdido, pero digno/¿Quién eres?", 0, 12); Segundos(0.3f); App("tinder"); Segundos(2.5f); if (q[0] == "invita") { Apretar("Perdido, pero digno"); Ev(TipoEvento.Telefono, "tinder|" + mina + "|Jajaja ya, vente. Estoy a tres cuadras", 0, 1, 0, new V3(120, 0, -40)); Segundos(0.6f); } } return;
                case "proponer": Noche("pablo"); Abrir(Fase.Run); Camara(); Cuadros(2); Ev(TipoEvento.Punto, "lugar:after", -1, 0, 5, P.Mundo.BuscarCasa("tuto").Reja.Con(0)); Cuadros(2); SistemaPlan.Yo.Proponer(); Segundos(0.8f); return;
                case "defiende": Noche("pablo"); Abrir(Fase.Run); Camara(); Cuadros(2); Punto(-1, "casa:abdo", 0); Segundos(9f); P.Run.TFase = 60f; Ev(TipoEvento.Votos, "", 0, 12); Cuadros(2); Tecla(Key.Digit0); Segundos(1.2f); Ev(TipoEvento.Votos, "-1=casa:abdo;1=lugar:mcdonalds;104=lugar:mcdonalds", 0, 9); Segundos(1f); return;
                case "favores":
                    Noche("pablo"); { V3 y = P.L[0].Pos; string[] n = { "guardia_candelaria", "la_ex", "quiltro", "la_cobra", "velero", "heladero" }, k = { "cafe", "bateria", "completo", "encargo", "petardo", "musica" }; for (int i = 0; i < n.Length; i++) { V2 h = new V2(-5f + i * 2.3f, 6f + i % 3 * 5f); P.L.Add(new EntidadVista { Id = 60 + i, Clase = Clase.Npc, Modelo = F.Npc(n[i]).Indice, Pos = y + h.Con(0f), Slot = -1, Vida01 = 1f }); } Abrir(Fase.Run); Camara(); Cuadros(2); for (int i = 0; i < n.Length; i++) Ev(TipoEvento.Efecto, "antojo:" + k[i], 60 + i, 6, i == 1 ? 60 : 0); Segundos(1f); Ev(TipoEvento.Efecto, "favor:dj|sueno:35+poder+pila", 3, 1, 63); if (q.Length > 1) Ev(TipoEvento.Efecto, "favor:guardia_candelaria|pacos+poder+lucas:3+item:cafe+angel", 1, 1, 60); Segundos(1.4f); } return;
                case "efectos":
                    Noche("pablo"); P.L[3].Pose = Estado.Durmiendo; { V3 y = P.L[0].Pos; P.L.Add(new EntidadVista { Id = 60, Clase = Clase.Npc, Modelo = F.Npc("el_regador").Indice, Pos = y + new V3(0f, 0f, 2f), Rumbo = Mate.PI, Slot = -1, Vida01 = 1f }); Abrir(Fase.Run); Camara(); Cuadros(2); Ev(TipoEvento.Efecto, "riega", 60, 3.5f, 0, y + new V3(0f, 1.4f, 1f)); Ev(TipoEvento.Efecto, "regla:nadie_corre", 1, 18, 0, y); Ev(TipoEvento.Efecto, "despertar:alarmas", 4, 0.6f); Ev(TipoEvento.Efecto, "polera:bulla", 2, 1); Ev(TipoEvento.Efecto, "disfraz:nadie", 3, 15); Ev(TipoEvento.Efecto, "barrio", 40, 0); Ev(TipoEvento.Efecto, "temblor", 0, 4); Segundos(0.9f); } return;
                case "posponer": Noche("pablo"); Abrir(Fase.Run); Camara(); Cuadros(2); P.L[0].Pose = Estado.Durmiendo; Ev(TipoEvento.Efecto, "despertar:alarmas", 1, 0.4f); Segundos(0.6f); return;
                case "revoltijo": Revoltijo(); return;
            }
            Console.Error.WriteLine("escena desconocida " + e);
        }
        static void Camara() { V3 y = P.L[0].Pos; J.Camara.transform.position = new Vector3(y.X + 4.4f, 3.3f, y.Z - 3.2f); J.Camara.transform.eulerAngles = new Vector3(8f, -14f, 0f); }
        static void App(string id) { Tecla(Key.Tab); Cuadros(1); System.Collections.IList l = Priv<System.Collections.IList>(U.GetType().GetField("Celular", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(U), "apps"); for (int i = 0; i < l.Count; i++) if ((string)l[i].GetType().GetField("Id").GetValue(l[i]) == id) { Tecla(Key.Digit1 + i); return; } Console.Error.WriteLine("no esta la app " + id); }
        /// <summary>De todo al azar: eventos raros, teclas y botones. No puede caerse nada.</summary>
        static void Revoltijo()
        {
            System.Random z = new System.Random(11); Noche("pablo"); string[] txt = { "", "|", "salida|2|4", "salida|x|", "casino|avion|sube", "casino|avion|cayo:1.5", "casino|avion|cobro:zz", "casino|ruleta|40", "casino|ruleta|7", "casino|ruleta|", "casino|tragamonedas|a,b", "casino|tragamonedas|corona,corona,corona", "casino|aviso|no", "casino|saldo|", "casino", "llamada|Tuto|suena", "llamada|Lillo|entra", "llamada||rara", "tinder|Cata|hola|a/b/c", "tinder|Cata|hola|a/b/c/d/e", "instagram|x|y", "tinder||", "lugar:mcdonalds", "casa:abdo", "casa:nadie", "lugar:", ":", "1=lugar:mcdonalds;2=;100=casa:abdo", "=;=;;", "9=x", "a=b", "-1=casa:abdo;1=lugar:mcdonalds", "antojo:cafe", "antojo:", "antojo:rara", "favor:heladero|item:helado*2+pila", "favor:|", "favor:x|item:+lucas:x+angel", "riega", "viento", "temblor", "barrio", "regla:nadie_corre", "regla:", "antorcha", "lance:bus", "lance:", "polera:colo", "polera:", "disfraz:abdo", "disfraz:nadie", "despertar:alarmas", "despertar:himno", "despertar:", "casino|aviso|Tranquilo, espera un segundo", "llamada|Tuto|ocupado", null, new string('w', 200) };
            Key[] ks = { Key.Tab, Key.V, Key.Y, Key.N, Key.Digit0, Key.Digit1, Key.Digit1 + 3, Key.Digit1 + 6, Key.Digit1 + 7, Key.Escape, Key.Space, Key.Enter }; TipoEvento[] te = { TipoEvento.Telefono, TipoEvento.Punto, TipoEvento.Votos, TipoEvento.Cine, TipoEvento.Dormido, TipoEvento.Revivido, TipoEvento.Muerto, TipoEvento.Efecto }; Abrir(Fase.Intro); int pintados = 0;
            for (int v = 0; v < 48; v++)
            {
                P.Run.Fase = (Fase)(v % 6 < 4 ? 2 : v % 6 == 4 ? 1 : 0); P.Run.TFase = 0f; for (int i = 0; i < 90; i++) { if (z.Next(3) == 0) Ev(te[z.Next(te.Length)], txt[z.Next(txt.Length)], z.Next(-2, 110), (float)z.NextDouble() * 16f - 1f, z.Next(0, 7), new V3(z.Next(-90, 90), 0, z.Next(-90, 90))); if (z.Next(5) == 0) Keyboard.Bajas.Add(ks[z.Next(ks.Length)]); if (z.Next(6) == 0) { Button[] b = Todos(raiz).OfType<Button>().Where(x => !x.text.StartsWith("Salir") && x.text != "Jugar solo" && SeVe(x)).ToArray(); if (b.Length > 0) b[z.Next(b.Length)].Clic(); } if (z.Next(40) == 0) P.L[z.Next(P.L.Count)].Pose = (Estado)z.Next(0, 13); Cuadros(1, z.Next(8) == 0 ? 0.1f : 1f / 60f); if (J.Partida == null) Abrir(P.Run.Fase); if (P.Q.Count > 60) P.Q.Clear(); }
                P.Mandados.Clear(); foreach (VisualElement x in Todos(raiz)) if (x.generateVisualContent != null) { Rect r0 = x.contentRect; x.contentRect = new Rect(0, 0, z.Next(1, 900), z.Next(1, 700)); MeshGenerationContext g = new MeshGenerationContext(); x.generateVisualContent(g); x.contentRect = r0; if (g.Todas.Count == 0) continue; pintados++; foreach (MeshWriteData d in g.Todas) { foreach (ushort k in d.I) if (k >= d.V.Count) Debug.LogError("indice fuera de la malla"); foreach (Vertex k in d.V) if (float.IsNaN(k.position.x) || float.IsNaN(k.position.y) || float.IsInfinity(k.position.x)) { Debug.LogError("vertice NaN"); break; } } }
            }
            typeof(Juego).GetMethod("CerrarPartida").Invoke(J, null); Cuadros(5); Console.Error.WriteLine("revoltijo: " + pintados + " dibujos, errores " + Debug.Errores); Environment.Exit(Debug.Errores > 0 ? 1 : 0);
        }
    }
}
