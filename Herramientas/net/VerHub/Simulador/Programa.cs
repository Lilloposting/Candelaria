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
    sealed class PartidaFalsa : IPartida
    {
        public bool Conectada { get { return true; } } public string Error { get { return ""; } } public bool SoyAnfitrion { get; set; } = true; public int MiSlot { get; set; } public float PingMs { get { return 30f; } } public EstadoRun Run { get; } = new EstadoRun(); public EstadoPropio Yo { get; } = new EstadoPropio(); public IMundo Mundo { get; set; } public Catalogo Fichas { get; set; }
        public readonly List<EntidadVista> L = new List<EntidadVista>(); public IList<EntidadVista> Entidades { get { return L; } } public EntidadVista Buscar(int id) { return L.Find(e => e.Id == id); } public EntidadVista Mia { get { return Buscar(Yo.MonitoId); } }
        public readonly Queue<Evento> Q = new Queue<Evento>(); public readonly List<string> Mandados = new List<string>(); public void Actualizar(float dt, in Entrada e) { Run.TFase += dt; } public bool SacarEvento(out Evento e) { if (Q.Count > 0) { e = Q.Dequeue(); return true; } e = new Evento(); return false; }
        public void Mensaje(string t, int a = 0, float n = 0f, string x = "") { Mandados.Add(t + "(" + a + "," + n.ToString(CultureInfo.InvariantCulture) + "," + x + ")"); if (t == "elegir") { Run.Jugadores.Find(j => j.Slot == MiSlot).Ficha = x; } } public void Cerrar() { }
    }

    static partial class Programa
    {
        static Juego J; static SistemaHub H; static PartidaFalsa P; static Catalogo F; static MethodInfo paso, tarde; static Dictionary<string, float[]> medidas; static VisualElement raiz;
        static T Priv<T>(object o, string n) { return (T)o.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o); }

        // SimuladorHub <escena> <ancho> <alto> <salida.html> <recursos UI (letras)> <personajes.json> <carpeta con retratos o -> <Hub.uss> <medidas.txt|-> <fondo.png|->
        static int Main(string[] a)
        {
            int w = int.Parse(a[1]), h = int.Parse(a[2]); Screen.width = w; Screen.height = h; if (a[8] != "-") medidas = File.ReadAllLines(a[8]).Select(l => l.Split(' ')).ToDictionary(p => p[0], p => p.Skip(1).Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray());
            Resources.Cosas["TextAsset:Datos/personajes"] = new TextAsset { text = File.ReadAllText(a[5]) }; Resources.Cosas["Font:UI/CandeTexto"] = new Font { name = "CandeTexto" }; Resources.Cosas["Font:UI/CandeTitulo"] = new Font { name = "CandeTitulo" }; Resources.Cosas["StyleSheet:UI/Hub"] = new StyleSheet();
            PlayerPrefs.SetString("perfil", a[0].StartsWith("nuevo") ? "" : "{\"v\":1,\"finales\":[\"mi_casa\",\"casabdo\",\"copec\",\"mcdo\",\"donde_pepo\",\"banca\",\"calle\",\"noqueado\",\"una_chela\",\"mayonesa\",\"todos_juntos\",\"after\"],\"recuerdo\":\"mayonesa\",\"ficha\":\"lillo\",\"buenos\":[\"lillo\",\"tala\",\"pepo\"],\"huevos\":[\"patente\",\"helado\",\"abejas\",\"falta_1\",\"bulla\",\"encuesta\"],\"algo_nuevo\":{\"x\":1}}");
            Dictionary<string, RenderTexture> fotos = new Dictionary<string, RenderTexture>(); SistemaHub.RetratoDe = id => { RenderTexture t; if (fotos.TryGetValue(id, out t)) return t; string f = Path.Combine(a[6], id + ".png"); if (!File.Exists(f)) return fotos[id] = null; int fw, fh; Color32[] c = Exportador.LeerPng(f, out fw, out fh); t = new RenderTexture(fw, fh, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Array.Copy(c, t.datos, c.Length); return fotos[id] = t; };
            SistemaHub.MiniPoderDe = id => id == "lillo" ? new[] { "Imparable, y waja en círculo", "Los golpes le llenan la rabia; llena, 8 segundos sin que nada lo bote y pegando doble." } : id == "tala" ? new[] { "Obeso y no para de hablar", "30% más de vida y los empujones le rebotan. Si se queda conversando, las enemigas se aburren." } : new[] { "Enorme", "25% más grande. Los empujones normales no lo botan y al correr corre a la gente." };
            GameObject cam = new GameObject("cam"); Camera.main = cam.AddComponent<Camera>(); Camera.main.aspect = (float)w / h; J = new GameObject("Candelaria").AddComponent<Juego>(); F = J.Fichas; H = new SistemaHub(); Priv<List<Sistema>>(J, "sistemas").Add(H); typeof(Sistema).GetMethod("Conectar", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(H, new object[] { J }); paso = typeof(Juego).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance); tarde = typeof(Juego).GetMethod("LateUpdate", BindingFlags.NonPublic | BindingFlags.Instance); raiz = Priv<VisualElement>(H, "capa").parent;
            Exportador.Escala = Math.Min(w / 1600f, h / 900f); if (a[0] == "prueba") return Prueba() == 0 && UnityEngine.Debug.Errores == 0 ? 0 : 1; P = new PartidaFalsa { Fichas = F, Mundo = new MundoConHub(new MundoPlano()) }; Escena(a[0]); Cuadros(3); if (Exportador.Malas > 0) Console.Error.WriteLine("triangulos al reves: " + Exportador.Malas);
            string css = Exportador.Css(File.ReadAllText(a[7])), fondo = a[9] != "-" ? "url(file://" + Path.GetFullPath(a[9]) + ") 0 0/100% 100%" : "linear-gradient(#1a1030,#3a1a4a)"; File.WriteAllText(a[3], Exportador.Html(raiz, css, a[4], medidas, fondo)); if (Exportador.Malas > 0) Console.Error.WriteLine("triangulos al reves: " + Exportador.Malas); if (P.Mandados.Count > 0) Console.Error.WriteLine("mandados: " + string.Join(" ", P.Mandados)); return UnityEngine.Debug.Errores > 0 ? 1 : 0;
        }
        static void Cuadros(int n, float dt = 1f / 60f) { for (int i = 0; i < n; i++) { Exportador.Medir(raiz, "0", medidas); Time.frameCount++; Time.deltaTime = dt; paso.Invoke(J, null); tarde.Invoke(J, null); Keyboard.Bajas.Clear(); } }
        static void Segundos(float s) { Cuadros((int)(s * 60f)); }
        static void Tecla(Key k) { Keyboard.Bajas.Add(k); Cuadros(1); }
        static void Abrir(Fase f) { P.Run.Fase = f; typeof(Juego).GetMethod("Abrir", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(J, new object[] { P }); Cuadros(2); }
        static void Cambia(Fase f) { P.Run.Fase = f; P.Run.TFase = 0f; Cuadros(1); }
        static void Ev(TipoEvento t, string x = "", int a = 0, float n = 0f, int para = -1) { P.Q.Enqueue(new Evento { Tipo = t, Txt = x, A = a, N = n, Para = para }); Cuadros(1); }
        static void Jugador(int slot, string nombre, string ficha, bool adentro, bool listo = false, bool bot = false) { P.Run.Jugadores.Add(new JugadorRun { Slot = slot, Nombre = nombre, Ficha = ficha, Listo = listo, EsBot = bot, Anfitrion = slot == 0, MonitoId = adentro ? 10 + slot : 0, Vivo = true }); if (adentro) P.L.Add(new EntidadVista { Id = 10 + slot, Clase = Clase.Monito, Modelo = F.Jugable(ficha).Indice, Slot = slot, Pos = new V3(slot, MedidasHub.Piso, 0f), EsMia = slot == 0, Vida01 = 1f }); }
        static void Adentro() { P.Yo.MonitoId = 10; P.Run.Jugadores[0].MonitoId = 10; P.L.Add(new EntidadVista { Id = 10, Clase = Clase.Monito, Modelo = F.Jugable(P.Run.Jugadores[0].Ficha).Indice, Slot = 0, Pos = new V3(0f, MedidasHub.Piso, -5f), EsMia = true, Vida01 = 1f }); Cuadros(2); }

        static void Escena(string e)
        {
            P.Run.Codigo = "KDZ7QM"; P.Run.Numero = 4; Jugador(0, "Lillo", "lillo", false); if (e != "nuevo") { Jugador(1, "Talita", "tala", false); Jugador(2, "Kuch", "prato", true, true); Jugador(3, "el Abdo", "abdo", true); Jugador(4, "Ian", "ian", false); } else P.Run.Codigo = ""; Abrir(Fase.Lobby); Segundos(0.6f);
            switch (e)
            {
                case "nuevo": case "elegir": break;
                case "disputa": Ev(TipoEvento.Hub, "charla|Cachipún por Tala|Talita te lo quiere quitar|Piedra|Papel|Tijera", 0, 9f, 0); Segundos(1.6f); break;
                case "previa": Adentro(); Segundos(0.6f); Ev(TipoEvento.Hub, "musica|Cumbia del completo", 0); Ev(TipoEvento.Hub, "huevo|patente|La patente|Pintada con plumón negro. Es un documento legal. Con lluvia, menos.", 7, 12f, 0); Segundos(1.2f); break;
                case "listo": Adentro(); foreach (JugadorRun j in P.Run.Jugadores) { j.Listo = true; j.MonitoId = 10 + j.Slot; } Ev(TipoEvento.Hub, "cuenta", 0, 3f); Ev(TipoEvento.Hub, "contacto|la_que_jotea|La que jotea|@numero.falso", 0, 0f, 0); Segundos(0.7f); break;
                case "charla": Adentro(); P.L.Add(new EntidadVista { Id = 70, Clase = Clase.Npc, Modelo = F.Npc("la_que_jotea").Indice, Pos = new V3(2f, MedidasHub.Piso, 1f), Vida01 = 1f }); Ev(TipoEvento.Hub, "charla|La que Jotea|Si fueras completo, ¿cuál serías?|Italiano, y se me cae la palta|Uno normal|No como completos", 70, 15f, 0); Segundos(2.2f); break;
                case "casilleros": Adentro(); Ev(TipoEvento.Hub, "pantalla|casilleros", 0, 0f, 0); Segundos(0.6f); break;
                case "muro": Adentro(); Ev(TipoEvento.Hub, "pantalla|muro", 0, 0f, 0); Segundos(0.6f); break;
                case "vip": Adentro(); Ev(TipoEvento.Hub, "opcion|mods", 0, 82f); Ev(TipoEvento.Hub, "opcion|bravura", 0, 2f); Ev(TipoEvento.Hub, "pantalla|vip", 0, 0f, 0); Segundos(0.6f); break;
                case "guardarropia": Adentro(); Ev(TipoEvento.Hub, "pantalla|guardarropia", 0, 0f, 0); Segundos(0.6f); break;
                case "resumen":
                    Adentro(); P.Run.Codigo = ""; Cambia(Fase.Intro); Segundos(0.2f); foreach (JugadorRun j in P.Run.Jugadores) { j.MonitoId = 10 + j.Slot; if (P.Buscar(10 + j.Slot) == null) P.L.Add(new EntidadVista { Id = 10 + j.Slot, Clase = Clase.Monito, Modelo = F.Jugable(j.Ficha).Indice, Slot = j.Slot, Vida01 = 1f }); } P.L.Add(new EntidadVista { Id = 30, Clase = Clase.Monito, Modelo = F.Jugable("valde").Indice, Slot = -1, Vida01 = 1f }); P.L.Add(new EntidadVista { Id = 31, Clase = Clase.Monito, Modelo = F.Jugable("pascal").Indice, Slot = -1, Vida01 = 1f }); Cambia(Fase.Run); Segundos(1f); P.Yo.Paradas = 6; Segundos(0.6f);
                    for (int i = 0; i < 9; i++) P.Q.Enqueue(new Evento { Tipo = TipoEvento.Flop, A = 10 + i % 5, Para = -1 }); Ev(TipoEvento.Dormido, "lugar:copec_pronto", 11, 2f); Ev(TipoEvento.Muerto, "Lo botó la Hartmann", 31); Ev(TipoEvento.Dormido, "casa:lillo", 30, 2f); P.Run.Jugadores[0].Donde = "casa:lillo"; P.Run.Jugadores[1].Donde = "lugar:copec_pronto"; P.Run.Jugadores[2].Donde = "casa:lillo"; P.Run.Jugadores[3].Donde = "vieja"; P.Run.Jugadores[4].Donde = "mina"; P.Run.Vaca = 7; P.Run.Titular = "4 de 7 durmieron en cama"; P.Run.Premios.AddRange(new[] { "0|El dueño de casa|Lillo recibió a tres y barrió después", "1|Costalazo de oro|Tala se cayó 9 veces. Nadie contó más", "3|El desayunado|Abdo probó la palta de la Tía Pocha" });
                    Ev(TipoEvento.Final, "tour|Tour completo|tarjeta|0", 10, 1f, 0); Ev(TipoEvento.Final, "mi_casa_lejos|Llegué en Uber|cinco_estrellas|3", 10, 1f, 0); Ev(TipoEvento.Final, "noche|4 de 7 durmieron en cama||2", 14, 1f); Cambia(Fase.Final); Segundos(4.5f); break;
            }
        }
    }
}
