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
    /// <summary>Partida de mentira: las escenas le ponen los datos a mano.</summary>
    sealed class PartidaFalsa : IPartida
    {
        public bool Conectada { get { return true; } } public string Error { get { return ""; } } public bool SoyAnfitrion { get; set; } = true; public int MiSlot { get; set; } public float PingMs { get { return 30f; } } public EstadoRun Run { get; } = new EstadoRun(); public EstadoPropio Yo { get; } = new EstadoPropio(); public IMundo Mundo { get; set; } public Catalogo Fichas { get; set; }
        public readonly List<EntidadVista> L = new List<EntidadVista>(); public IList<EntidadVista> Entidades { get { return L; } } public EntidadVista Buscar(int id) { return L.Find(e => e.Id == id); } public EntidadVista Mia { get { return Buscar(Yo.MonitoId); } }
        public readonly Queue<Evento> Q = new Queue<Evento>(); public readonly List<string> Mandados = new List<string>(); public void Actualizar(float dt, in Entrada e) { Run.TFase += dt; } public bool SacarEvento(out Evento e) { if (Q.Count > 0) { e = Q.Dequeue(); return true; } e = new Evento(); return false; }
        public void Mensaje(string t, int a = 0, float n = 0f, string x = "") { Mandados.Add(t + "(" + a + "," + n.ToString(CultureInfo.InvariantCulture) + "," + x + ")"); } public void Cerrar() { }
    }

    static class Programa
    {
        static Juego J; static SistemaUI U; static PartidaFalsa P; static Catalogo F; static MethodInfo paso, tarde; static Dictionary<string, float[]> medidas; static VisualElement raiz;
        static T Priv<T>(object o, string n) { return (T)o.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o); }

        // Simulador <escena> <ancho> <alto> <salida.html> <recursos UI> <personajes.json> <mapa.json o -> [medidas.txt]
        static int Main(string[] a)
        {
            int w = int.Parse(a[1]), h = int.Parse(a[2]); Screen.width = w; Screen.height = h; string res = Path.GetFullPath(a[4]); if (a.Length > 7) medidas = File.ReadAllLines(a[7]).Select(l => l.Split(' ')).ToDictionary(p => p[0], p => p.Skip(1).Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray());
            Resources.Cosas["TextAsset:Datos/personajes"] = new TextAsset { text = File.ReadAllText(a[5]) }; Resources.Cosas["Font:UI/CandeTexto"] = new Font { name = "CandeTexto" }; Resources.Cosas["Font:UI/CandeTitulo"] = new Font { name = "CandeTitulo" }; Resources.Cosas["StyleSheet:UI/Estilos"] = new StyleSheet();
            GameObject c = new GameObject("cam"); Camera.main = c.AddComponent<Camera>(); Camera.main.aspect = (float)w / h; J = new GameObject("Candelaria").AddComponent<Juego>(); F = J.Fichas; U = new SistemaUI(); Priv<List<Sistema>>(J, "sistemas").Add(U); typeof(Sistema).GetMethod("Conectar", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(U, new object[] { J }); paso = typeof(Juego).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance); tarde = typeof(Juego).GetMethod("LateUpdate", BindingFlags.NonPublic | BindingFlags.Instance); raiz = Priv<UIDocument>(U, "doc").rootVisualElement;
            Exportador.Escala = Math.Min(w / 1600f, h / 900f); P = new PartidaFalsa { Fichas = F, Mundo = a[6] == "-" ? new MundoPlano() : LeerMundo(a[6]) };
            string fondo = Escena(a[0]); if (a[0] != "revoltijo") Cuadros(3); if (Exportador.Malas > 0) Console.Error.WriteLine("triangulos al reves: " + Exportador.Malas); string css = Exportador.Css(File.ReadAllText(Path.Combine(res, "Estilos.uss"))); File.WriteAllText(a[3], Exportador.Html(raiz, css, res, medidas, fondo)); if (P.Mandados.Count > 0) Console.Error.WriteLine("mandados: " + string.Join(" ", P.Mandados.TakeLast(12))); return Debug.Errores > 0 ? 1 : 0;
        }
        static IMundo LeerMundo(string f) { Type t = typeof(Sala).Assembly.GetType("Cande.MapaPueblo"); if (t == null) return new MundoPlano(); return (IMundo)t.GetMethod("Leer").Invoke(null, new object[] { File.ReadAllText(f) }); }
        /// <summary>Corre cuadros como lo haria Unity, con las medidas de la pasada anterior.</summary>
        static void Cuadros(int n, float dt = 1f / 60f) { for (int i = 0; i < n; i++) { Exportador.Medir(raiz, "0", medidas); Time.frameCount++; Time.deltaTime = dt; paso.Invoke(J, null); tarde.Invoke(J, null); Keyboard.Bajas.Clear(); } }
        static void Segundos(float s) { Cuadros((int)(s * 60f)); }
        static void Tecla(Key k) { Keyboard.Bajas.Add(k); Cuadros(1); }
        static void Abrir(Fase f) { P.Run.Fase = f; typeof(Juego).GetMethod("Abrir", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(J, new object[] { P }); Cuadros(2); }
        static void Fase_(Fase f) { P.Run.Fase = f; P.Run.TFase = 0f; }
        static void Ev(TipoEvento t, string x = "", int a = 0, float n = 0f, int b = 0, V3 p = default) { P.Q.Enqueue(new Evento { Tipo = t, Txt = x, A = a, N = n, B = b, Pos = p, Para = -1 }); }

        static EntidadVista Gente(int id, string ficha, V3 p, int slot = -1, Estado pose = Estado.DePie, float vida = 1f, Marca m = Marca.Nada) { EntidadVista e = new EntidadVista { Id = id, Clase = Clase.Monito, Modelo = F.Jugable(ficha).Indice, Pos = p, Slot = slot, Pose = pose, Vida01 = vida, Marcas = m }; P.L.Add(e); return e; }
        static void Jugador(int slot, string nombre, string ficha, bool listo = false, bool anf = false) { P.Run.Jugadores.Add(new JugadorRun { Slot = slot, Nombre = nombre, Ficha = ficha, Listo = listo, Anfitrion = anf, MonitoId = slot + 1, Vivo = true }); }
        static void Calle()
        {
            Jugador(0, "Lillo", "lillo", true, true); Jugador(1, "Pascal", "pascal"); Jugador(2, "el Abdo", "abdo"); Jugador(3, "Tutito", "tuto"); V3 o = P.Mundo is MundoPlano ? new V3(10, 0, 20) : new V3(2, 0, -20); EntidadVista yo = Gente(1, "lillo", o, 0); yo.EsMia = true;
            Gente(2, "pascal", o + new V3(-2.6f, 0, 7f), 1); Gente(3, "abdo", o + new V3(3.2f, 0, 9.5f), 2, Estado.DePie, 0.55f); Gente(4, "tuto", o + new V3(-14f, 0, -9f), 3, Estado.Caido, 0f); Gente(5, "tala", o + new V3(6f, 0, 17f), -1, Estado.DePie, 0.8f, Marca.ConLlaves); Gente(6, "pepo", o + new V3(-30f, 0, 60f), -1, Estado.Muerto, 0f); Gente(7, "ian", o + new V3(0f, 0, 80f), -1, Estado.Adentro);
            P.L.Add(new EntidadVista { Id = 40, Clase = Clase.Npc, Modelo = F.Npc("la_cobra").Indice, Pos = o + new V3(-5.5f, 0, 12f), Marcas = Marca.Persiguiendo, Vida01 = 0.7f, Slot = -1 }); J.Camara.transform.position = new Vector3(o.X, 3.2f, o.Z - 5.2f); J.Camara.transform.eulerAngles = new Vector3(9f, 6f, 0f);
            EstadoPropio y = P.Yo; y.MonitoId = 1; y.Vida = 74; y.Curadera = 63; y.Bateria = 46; y.Recarga = 0; y.Mov.Pila = 58; y.Mov.EnSuelo = true; y.Items[0] = "completo"; y.Cantidad[0] = 2; y.Items[1] = "piscola"; y.Cantidad[1] = 1; y.Casilla = 1; EstadoRun r = P.Run; r.Hora = 5.13f; r.Vaca = 23; r.CasaDestino = P.Mundo.BuscarCasa("Lillo") != null ? P.Mundo.BuscarCasa("Lillo").Indice : 0; r.Mods = Modificador.Lluvia | Modificador.UberCaro; r.Numero = 4; r.Semilla = 7; r.Total = 7;
        }
        const string Noche = "linear-gradient(#070a1c,#1a1830 45%,#2a2432 46%,#17151b)";
        static void Apretar(string texto) { foreach (Button b in Todos(raiz).OfType<Button>()) if (b.text == texto || Todos(b).OfType<Label>().Any(l => l.text == texto)) { b.Clic(); return; } Console.Error.WriteLine("no esta el boton " + texto); }
        static IEnumerable<VisualElement> Todos(VisualElement v) { yield return v; for (int i = 0; i < v.childCount; i++) foreach (VisualElement x in Todos(v[i])) yield return x; }

        static string Escena(string e)
        {
            switch (e)
            {
                case "menu": Segundos(0.4f); return "";
                case "menu_codigo": J.Aviso = "El online no está instalado todavía"; Apretar("Entrar con código"); Segundos(0.3f); Ev(TipoEvento.Nada); return "";
                case "opciones": Apretar("Opciones"); Segundos(0.3f); return ""; case "ayuda": Apretar("Cómo se juega"); Segundos(0.3f); return "";
                case "lobby": case "lobby_solo":
                    if (e == "lobby") { P.Run.Codigo = "KDZ7QM"; Jugador(0, "Lillo", "lillo", true, true); Jugador(1, "Pascal", "pascal", true); Jugador(2, "el Abdo", "abdo"); Jugador(3, "Kuch", "prato", true); Jugador(5, "Talita", "tala"); } else Jugador(0, "Lillo", "lillo", true, true);
                    Abrir(Fase.Lobby); if (e == "lobby") { Ev(TipoEvento.Chat, "falta 1 pal lol", 0); Ev(TipoEvento.Chat, "yo apaño, pero elijo primero", 1); Ev(TipoEvento.Chat, "quién tiene las llaves", 2); Ev(TipoEvento.Chat, "dd?", 3); } Segundos(0.5f); return "";
                case "intro1": case "intro2": case "intro3": Calle(); foreach (string s in new[] { "palacios|se quedó pegado en la fila del guardarropa", "beals|se durmió en el baño de la disco", "risv|apretó skip cutscene", "valde|se puso a dar un discurso y lo dejaron", "kevin|dijo \"voy y vuelvo\"" }) P.Run.Caidos.Add(s); Abrir(Fase.Intro); Segundos(e == "intro1" ? 3.4f : e == "intro2" ? 5.4f : 8.2f); return Noche;
                case "hud": case "hud_curado": case "hud_vacio":
                    Calle(); if (e == "hud_vacio") { P.L.RemoveAll(x => x.Id != 1); P.Yo.Items[0] = P.Yo.Items[1] = null; P.Run.Mods = 0; } Abrir(Fase.Run); Segundos(0.3f); if (e == "hud_vacio") return Noche; P.Yo.Aviso = "Comprar en Pronto Copec"; Ev(TipoEvento.Decir, "Quiero piscolas baratas", 2, 0, 0, P.L[1].Pos); Ev(TipoEvento.Decir, "¡AY MI HELADO!", 3, 0, 0, P.L[2].Pos); Ev(TipoEvento.Toast, "Tala encontró las llaves", 0, 1); Ev(TipoEvento.Toast, "Te cobraron la vaquita", 0, 2); Ev(TipoEvento.Chat, "wn estoy en la rotonda", 3); Ev(TipoEvento.Chat, "alguien vio mi celu?", 2); Ev(TipoEvento.Telefono, "whatsapp|Vuelta de Cande|Palacios: cabros las llaves quedaron en la Copec. Me acuerdo perfecto porque no me acuerdo de nada más");
                    if (e == "hud_curado") { P.Yo.Curadera = 92; P.Yo.Peste = "ladillas"; P.Yo.Vida = 22; P.Yo.Recarga = 61; P.Yo.Progreso = 0.6f; P.Yo.Aviso = "Revivir a Tuto"; Segundos(1f); Ev(TipoEvento.Dano, "", 1, 20, 40); } Segundos(0.35f); return Noche;
                case "chat": Calle(); Abrir(Fase.Run); for (int i = 0; i < 6; i++) Ev(TipoEvento.Chat, new[] { "chelitas hoy?", "caigo", "definitivo", "quién tiene batería", "yo no", "alguien que pida el uber porfa que me queda 1%" }[i], i % 4); Cuadros(2); Tecla(Key.T); Cuadros(4); Priv<Campo>(U.Chat, "campo").value = "voy en camino, no abran sin mi"; return Noche;
                case "rueda": Calle(); Abrir(Fase.Run); Cuadros(2); Tecla(Key.V); Segundos(0.3f); Ev(TipoEvento.Nada); return Noche; case "bailes": Calle(); Abrir(Fase.Run); Cuadros(2); Tecla(Key.B); Segundos(0.3f); return Noche;
                case "mapa": Calle(); Abrir(Fase.Run); Cuadros(2); Tecla(Key.M); { DateTime t0 = DateTime.UtcNow; while (Priv<Texture2D>(U.Celular, "textura") == null && (DateTime.UtcNow - t0).TotalSeconds < 40) Cuadros(1); Console.Error.WriteLine("plano en " + (DateTime.UtcNow - t0).TotalMilliseconds + " ms"); } Segundos(0.4f); return Noche;
                case "mapa_cerca": Escena("mapa"); for (int i = 0; i < 4; i++) Apretar("+"); Segundos(0.2f); return Noche;
                case "uber": Calle(); Abrir(Fase.Run); Cuadros(2); Tecla(Key.Tab); Tecla(Key.Digit1 + 1); Segundos(0.5f); return Noche;
                case "whatsapp": Calle(); Abrir(Fase.Run); Cuadros(2); foreach (string s in new[] { "whatsapp|Vuelta de Cande|Palacios: las llaves quedaron en la Copec, 100% seguro", "whatsapp|Vuelta de Cande|Risv: no wn, Palacios está puro hablando. Están en el McDo", "uber|Uber|Tu chofer va en camino: Yaris gris, 3 min", "whatsapp|El Choma|Hola amigo gana 200 lucas diarias desde tu casa haz clic aquí" }) Ev(TipoEvento.Telefono, s); Ev(TipoEvento.Chat, "ya voy para allá", 0); Ev(TipoEvento.Chat, "dd?", 1); Cuadros(2); Tecla(Key.Tab); Tecla(Key.Digit1 + 2); Segundos(0.3f); if (medidas != null || true) Apretar("Vuelta de Cande"); Segundos(0.4f); return Noche;
                case "grupo": Calle(); Abrir(Fase.Run); Cuadros(2); Tecla(Key.Tab); Tecla(Key.Digit1 + 3); Segundos(0.4f); Apretar("Pascal"); Segundos(0.3f); return Noche;
                case "tienda": Calle(); Abrir(Fase.Run); Cuadros(2); Ev(TipoEvento.Tienda, P.Mundo is MundoPlano ? "copec_pronto" : "pronto_copec", 7, 0, 0, P.L[0].Pos); Segundos(0.4f); P.Run.Vaca = 3; Segundos(0.2f); return Noche;
                case "reja": case "reja_bien": case "reja_mal":
                    Calle(); P.Yo.Mini = "reja"; Abrir(Fase.Run); Cuadros(2); { float dif = e == "reja" ? 0.18f : 0.7f; int sem = 12345 << 3 | (dif < 0.5f ? 3 : 5); Ev(TipoEvento.Mini, "reja", 0, dif, sem); Segundos(0.7f); JuegoAguja g = Priv<JuegoAguja>(U.Mini, "g"); int meta = e == "reja" ? 1 : e == "reja_bien" ? 2 : 99; int n = 0; while (n < 4000 && g.Vivo && g.Aciertos < meta) { n++; bool den = Math.Abs(Mate.DifAngulo(g.Aguja, g.Centro)) < g.Zona * 0.3f; if (g.Pausa <= 0f && (e == "reja_mal" ? g.Aciertos >= 1 ? Math.Abs(Mate.DifAngulo(g.Aguja, g.Centro)) > 1f : den : den)) Tecla(Key.E); else Cuadros(1); } if (e == "reja") Segundos(0.9f); else Cuadros(5); } return Noche;
                case "caido": Calle(); P.Yo.Mov.Estado = Estado.Caido; P.Yo.Vida = 0; P.Yo.TCaido = 22.4f; P.Yo.Progreso = 0.4f; Abrir(Fase.Run); Segundos(0.3f); return Noche;
                case "muerto": Calle(); Abrir(Fase.Run); Cuadros(2); Ev(TipoEvento.Muerto, "se lo llevó el Mapocho", 1); Segundos(0.6f); return Noche; case "fantasma": Calle(); P.L[0].Marcas = Marca.Fantasma; Abrir(Fase.Run); Segundos(0.3f); return Noche;
                case "noche": Calle(); Abrir(Fase.Run); Cuadros(2); Segundos(1f); Ev(TipoEvento.Cine, "noche", 1, 5); Segundos(2.6f); return Noche; case "skip": Calle(); Abrir(Fase.Run); Cuadros(2); Segundos(1f); Ev(TipoEvento.Cine, "skip", 1, 2.4f); Segundos(1.1f); return Noche;
                case "pausa": Calle(); Abrir(Fase.Run); Cuadros(2); Tecla(Key.Escape); Segundos(0.2f); return Noche;
                case "final": case "final_nadie": Calle(); Abrir(Fase.Run); Cuadros(3); foreach (EntidadVista x in P.L) if (x.Clase == Clase.Monito) x.Pose = e == "final" && x.Id != 4 && x.Id != 6 ? Estado.Adentro : Estado.Muerto; Ev(TipoEvento.Muerto, "se lo llevó el Mapocho", 4); Ev(TipoEvento.Muerto, "caña mortal", 6); Cuadros(3); P.Run.Premios.AddRange(new[] { "0|Cierro la reja 9:89|Lillo cerró la reja con 2 afuera", "1|El más curado|Pascal anduvo curado 6 min y dice que venía bien", "2|Skip cutscene|Abdo se quedó dormido 3 veces y no se acuerda de ninguna", "3|Amigo del piso|Tuto se fue al suelo 14 veces", "0|El que gastó la vaca|Lillo hizo 6 compras con la plata de todos" }); P.Run.Titular = e == "final" ? "4 de 7 llegaron a la casa de Lillo; el resto dice que va en 5" : "Nadie llegó a la casa de Lillo: la reja declara que ella siempre estuvo ahí"; Fase_(Fase.Final); Segundos(3f); return Noche;
                case "revoltijo": return Revoltijo();
            }
            Console.Error.WriteLine("escena desconocida " + e); return "";
        }

        static bool SeVe(VisualElement v) { while (v != null) { string d; if (v.style.css.TryGetValue("display", out d) && d == "none") return false; v = v.parent; } return true; }
        /// <summary>Aprieta de todo al azar con eventos raros: no puede caerse nada.</summary>
        static string Revoltijo()
        {
            System.Random z = new System.Random(5); Calle(); string[] txt = { "", "|", "||", "a|b", "reja", "aguja|Título|Instrucción|x", "copec_pronto", "nada", "uber|Uber|Llegó", "whatsapp|x|y: z", "whatsapp||", "noche", "skip|a|b", "final", "ladillas", "<b>hola</b>", new string('w', 300), null }; Key[] ks = { Key.Tab, Key.M, Key.V, Key.B, Key.T, Key.Enter, Key.Escape, Key.E, Key.Space, Key.Digit1, Key.Digit1 + 3, Key.R, Key.F }; Abrir(Fase.Lobby); int total = 0, pintados = 0;
            for (int v = 0; v < 60; v++)
            {
                Fase_((Fase)(v % 4)); for (int i = 0; i < 90; i++) { total++; if (z.Next(4) == 0) Ev((TipoEvento)z.Next(0, 28), txt[z.Next(txt.Length)], z.Next(-2, 45), (float)z.NextDouble() * 6f - 1f, z.Next(), new V3(z.Next(-50, 50), 0, z.Next(-50, 50))); if (z.Next(5) == 0) Keyboard.Bajas.Add(ks[z.Next(ks.Length)]); if (z.Next(12) == 0) { Button[] b = Todos(raiz).OfType<Button>().Where(x => x.text != "Salir al menú" && x.text != "Salir" && x.text != "Jugar solo" && SeVe(x)).ToArray(); if (b.Length > 0) b[z.Next(b.Length)].Clic(); } if (z.Next(20) == 0) P.Yo.Mini = P.Yo.Mini == "" ? "reja" : ""; if (z.Next(30) == 0) P.Yo.Items[z.Next(3)] = z.Next(2) == 0 ? null : txt[z.Next(txt.Length)]; if (z.Next(40) == 0) P.L[z.Next(P.L.Count)].Pose = (Estado)z.Next(0, 13); if (z.Next(50) == 0) P.Run.CasaDestino = z.Next(-1, 3); P.Yo.Curadera = z.Next(0, 101); Cuadros(1); if (J.Partida == null) Abrir(P.Run.Fase); }
                P.Mandados.Clear(); foreach (VisualElement x in Todos(raiz)) if (x.generateVisualContent != null) { Rect r0 = x.contentRect; x.contentRect = new Rect(0, 0, z.Next(1, 900), z.Next(1, 700)); MeshGenerationContext g = new MeshGenerationContext(); x.generateVisualContent(g); x.contentRect = r0; if (g.D != null) { pintados++; foreach (ushort q in g.D.I) if (q >= g.D.V.Count) Debug.LogError("indice fuera de la malla"); foreach (Vertex q in g.D.V) if (float.IsNaN(q.position.x) || float.IsNaN(q.position.y)) { Debug.LogError("vertice NaN"); break; } } }
            }
            typeof(Juego).GetMethod("CerrarPartida").Invoke(J, null); Cuadros(5); Console.Error.WriteLine("revoltijo: " + total + " cuadros, " + pintados + " dibujos, errores " + Debug.Errores); return "";
        }
    }
}
