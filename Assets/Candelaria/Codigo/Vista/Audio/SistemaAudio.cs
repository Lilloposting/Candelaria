using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Todo lo que se oye. Los sonidos se sintetizan al abrir el juego en hilos aparte y se van cargando de a poco.
    /// Otros sistemas de la vista pueden usar SistemaAudio.Tocar (plano) y SistemaAudio.TocarEn (en el mundo).
    /// </summary>
    public sealed class SistemaAudio : Sistema
    {
        const int Fuentes3D = 22, Fuentes2D = 6, Hablantes = 4, Motores = 3;
        static SistemaAudio yo;
        /// <summary>Suena parejo, sin posición (menús, celular). Clave desconocida: no hace nada.</summary>
        public static void Tocar(string clave, float vol = 1f, float retardo = 0f) { if (yo != null) yo.Pedir(clave, Vector3.zero, vol, false, retardo, 0f); }
        /// <summary>Suena en un punto del mundo.</summary>
        public static void TocarEn(string clave, Vector3 pos, float vol = 1f, float retardo = 0f) { if (yo == null) return; if (clave == "musiquita") yo.Sonido(clave, pos, vol); else yo.Pedir(clave, pos, vol, true, retardo, 0f); }
        /// <summary>¿Terminó bien mi noche? Casa propia o de un amigo, donde una mina o el after. Lo demás (banca, Copec, preso, noqueado...) es de los malos.</summary>
        public static bool FinalBueno(IPartida p)
        {
            if (p == null || p.Run == null) return false; List<JugadorRun> l = p.Run.Jugadores; for (int i = 0; i < l.Count; i++) if (l[i].Slot == p.MiSlot) return l[i].Llego && Bueno(l[i].Donde); return p.Yo != null && p.Yo.Llego && !p.Yo.Muerto;
        }
        static bool Bueno(string donde) { return donde != null && (donde.StartsWith("casa:", StringComparison.Ordinal) || donde == "mina" || donde == "after"); }
        /// <summary>0..1: qué tan encima está la persecución. La interfaz lo puede usar para los bordes.</summary>
        public static float Persecucion { get; private set; }

        // ---------- fábrica en otros hilos ----------
        struct Pega { public int Tipo; public string Clave; public int Variante; }         // 0 efecto, 1 ambiente, 2 música, 3 voz
        struct Lista { public Pega P; public float[] Datos; }
        readonly ConcurrentQueue<Pega> pegas = new ConcurrentQueue<Pega>(); readonly ConcurrentQueue<Lista> listas = new ConcurrentQueue<Lista>(); volatile string falla;
        void Trabajar()
        {
            Pega p; while (pegas.TryDequeue(out p))
            {
                try { float[] d = p.Tipo == 0 ? BancoSonidos.Crear(p.Clave, p.Variante) : p.Tipo == 1 ? BancoSonidos.CrearAmbiente(p.Clave) : p.Tipo == 2 ? Musica.Crear(p.Clave) : BancoVoz.Crear(p.Variante); if (d != null && d.Length > 0) listas.Enqueue(new Lista { P = p, Datos = d }); }
                catch (Exception e) { falla = p.Clave + ": " + e; }
            }
        }
        readonly Dictionary<string, AudioClip[]> clips = new Dictionary<string, AudioClip[]>(); readonly AudioClip[] silabas = new AudioClip[BancoVoz.Total];
        void Recibir()
        {
            if (falla != null) { Debug.LogWarning("Audio: " + falla); falla = null; }
            int cupo = 400000; Lista l;                                                         // muestras por cuadro, para no pegar tirones
            while (cupo > 0 && listas.TryDequeue(out l))
            {
                int canales = l.P.Tipo == 2 ? Musica.Canales : 1; AudioClip c = AudioClip.Create(l.P.Clave + l.P.Variante, l.Datos.Length / canales, canales, Sinte.Hz, false); c.SetData(l.Datos, 0); cupo -= l.Datos.Length;
                if (l.P.Tipo == 0) { AudioClip[] v; if (!clips.TryGetValue(l.P.Clave, out v)) { InfoSonido i = BancoSonidos.Info(l.P.Clave); clips[l.P.Clave] = v = new AudioClip[i != null ? i.Variantes : 1]; } v[l.P.Variante] = c; }
                else if (l.P.Tipo == 3) silabas[l.P.Variante] = c;
                else foreach (Bucle b in bucles) if (b.Clave == l.P.Clave) b.F.clip = c;
            }
        }

        // ---------- fuentes ----------
        sealed class Voz { public AudioSource F; public Transform T; public string Clave = ""; public float Fin, Peso; public int Sigue; }
        sealed class Bucle { public string Clave; public AudioSource F; public float Vol, Meta, Sube = 1f, Baja = 0.6f; public bool Musica; }
        sealed class Hablante { public AudioSource A, B; public Transform T; public readonly Balbuceo Frase = new Balbuceo(); public int Entidad, I; public float Reloj, Tono = 1f, Vol; public bool Activo, Par; }
        sealed class Andar { public int Id; public float Camino, Trepa, VyAntes; public Estado Pose; public int Visto; }
        sealed class Motorcito { public AudioSource F; public Transform T; public int Id; public float Vol; }
        struct Pendiente { public string Clave; public Vector3 Pos; public float Vol, Cuando, Ventana; public bool En3D; }
        struct Reciente { public string Clave; public Vector3 Pos; public float Cuando; }

        Transform raiz; readonly Voz[] v3 = new Voz[Fuentes3D], v2 = new Voz[Fuentes2D]; readonly List<Bucle> bucles = new List<Bucle>(); readonly Hablante[] habla = new Hablante[Hablantes]; readonly Motorcito[] motores = new Motorcito[Motores];
        readonly Dictionary<int, Andar> andares = new Dictionary<int, Andar>(); readonly List<int> viejos = new List<int>(); readonly List<Pendiente> pendientes = new List<Pendiente>(); readonly Reciente[] recientes = new Reciente[24]; int iReciente;
        Bucle grillos, viento, autos, lluvia, agua, pajaros, disco, bucleMotor, menu, p0, p1, p2, jefa, final; AudioLowPassFilter tapon; GameObject oyente; AnimationCurve caida; System.Random az = new System.Random(7);
        Bucle[] musicas; float reloj, tAmbiente, tLejos = 9f, cercaAgua, chapoteo, corte = 22000f, persec, sosten, tFinal = -1f; int cuadro; bool jefaViva; int idJefa; int semillaVoz; float tLatido, verde, tRemate;

        protected override void Crear()
        {
            yo = this; Persecucion = 0f; raiz = new GameObject("Audio").transform; raiz.SetParent(J.transform, false);
            caida = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.05f, 0.92f), new Keyframe(0.18f, 0.55f), new Keyframe(0.42f, 0.22f), new Keyframe(0.72f, 0.06f), new Keyframe(1f, 0f)); for (int i = 0; i < caida.length; i++) caida.SmoothTangents(i, 0f);
            for (int i = 0; i < v3.Length; i++) { v3[i] = new Voz { F = Fuente("Mundo " + i, true) }; v3[i].T = v3[i].F.transform; }
            for (int i = 0; i < v2.Length; i++) { v2[i] = new Voz { F = Fuente("Plano " + i, false) }; v2[i].T = v2[i].F.transform; }
            for (int i = 0; i < habla.Length; i++) { Hablante h = new Hablante { A = Fuente("Habla " + i, true) }; h.T = h.A.transform; h.B = h.A.gameObject.AddComponent<AudioSource>(); Preparar(h.B, true); h.A.maxDistance = h.B.maxDistance = Reglas.RangoVoz * 1.3f; h.A.priority = h.B.priority = 90; habla[i] = h; }
            for (int i = 0; i < motores.Length; i++) { Motorcito m = new Motorcito { F = Fuente("Motor " + i, true) }; m.T = m.F.transform; m.F.loop = true; m.F.maxDistance = 60f; m.F.priority = 110; motores[i] = m; }
            grillos = NuevoBucle("grillos", 0.5f); viento = NuevoBucle("viento", 0.5f); autos = NuevoBucle("autos", 0.5f); lluvia = NuevoBucle("lluvia", 0.5f); agua = NuevoBucle("agua_corre", 0.8f); pajaros = NuevoBucle("pajaros", 0.3f); disco = NuevoBucle("disco", 1f);
            bucleMotor = NuevoBucle("motor_bucle", 1f); disco.F.spatialBlend = 1f; disco.F.maxDistance = 130f; disco.F.spread = 70f;
            menu = Tema("menu", 0.8f, 0.7f); p0 = Tema("persec_0", 1.2f, 0.35f); p1 = Tema("persec_1", 1f, 0.3f); p2 = Tema("persec_2", 0.9f, 0.4f); jefa = Tema("jefa", 1.5f, 0.5f); final = Tema("final", 0.5f, 0.8f); musicas = new[] { menu, p0, p1, p2, jefa, final };

            // primero lo que se oye antes: menú e interfaz
            Encolar(2, "menu", 0); foreach (string k in new[] { "clic", "mover", "error", "aviso", "mensaje" }) Encolar(0, k, 0); for (int i = 0; i < BancoVoz.Total; i++) Encolar(3, "silaba", i);
            foreach (InfoSonido i in BancoSonidos.Lista) if (i.Clave != "clic" && i.Clave != "mover" && i.Clave != "error" && i.Clave != "aviso" && i.Clave != "mensaje") for (int v = 0; v < i.Variantes; v++) Encolar(0, i.Clave, v);
            foreach (string a in BancoSonidos.Ambientes) Encolar(1, a, 0); foreach (string m in Musica.Capas) if (m != "menu") Encolar(2, m, 0);
            int hilos = Mathf.Clamp(SystemInfo.processorCount - 2, 1, 3); for (int i = 0; i < hilos; i++) Task.Run((Action)Trabajar);
        }
        void Encolar(int tipo, string clave, int variante) { pegas.Enqueue(new Pega { Tipo = tipo, Clave = clave, Variante = variante }); }
        AudioSource Fuente(string nombre, bool en3d) { GameObject g = new GameObject(nombre); g.transform.SetParent(raiz, false); AudioSource a = g.AddComponent<AudioSource>(); Preparar(a, en3d); return a; }
        void Preparar(AudioSource a, bool en3d)
        {
            a.playOnAwake = false; a.dopplerLevel = 0f; a.spatialBlend = en3d ? 1f : 0f; a.volume = 0f; if (!en3d) return;
            a.rolloffMode = AudioRolloffMode.Custom; a.SetCustomCurve(AudioSourceCurveType.CustomRolloff, caida); a.maxDistance = 45f; a.spread = 45f;
        }
        Bucle NuevoBucle(string clave, float sube) { Bucle b = new Bucle { Clave = clave, F = Fuente("Bucle " + clave, clave == "disco"), Sube = sube, Baja = sube }; b.F.loop = true; b.F.priority = 40; bucles.Add(b); return b; }
        Bucle Tema(string clave, float sube, float baja) { Bucle b = NuevoBucle(clave, sube); b.Baja = baja; b.Musica = true; b.F.priority = 0; b.F.bypassReverbZones = true; return b; }

        // ---------- pedir un sonido ----------
        static string Superficie(IMundo m, Vector3 p) { if (p.y < SistemaAtmosfera.PisoInterior) return "paso_adentro"; switch (m.Tipo(p.x, p.z)) { case TipoSuelo.Pasto: return "paso_pasto"; case TipoSuelo.Tierra: return "paso_tierra"; case TipoSuelo.Agua: return "paso_agua"; case TipoSuelo.Techo: return "paso_techo"; case TipoSuelo.Adentro: return "paso_adentro"; default: return "paso_asfalto"; } }
        /// <summary>ventana: si el mismo sonido ya partió cerca hace menos de esos segundos, no se repite (la sala y la vista a veces avisan lo mismo).</summary>
        void Pedir(string clave, Vector3 pos, float vol, bool en3d, float retardo, float ventana)
        {
            if (string.IsNullOrEmpty(clave) || vol <= 0.001f) return;
            if (retardo > 0f) { if (pendientes.Count < 32) pendientes.Add(new Pendiente { Clave = clave, Pos = pos, Vol = vol, En3D = en3d, Cuando = reloj + retardo, Ventana = ventana }); return; }
            if (clave == "paso" && J.Partida != null && J.Partida.Mundo != null) clave = Superficie(J.Partida.Mundo, pos);
            InfoSonido i = BancoSonidos.Info(clave); AudioClip[] var; if (i == null || !clips.TryGetValue(clave, out var)) return;
            float dist = 0f; if (en3d) { dist = Vector3.Distance(pos, Oido()); if (dist > i.Alcance) return; }
            float win = Mathf.Max(i.Espera, ventana); for (int k = 0; k < recientes.Length; k++) if (recientes[k].Clave == clave && reloj - recientes[k].Cuando < win && (!en3d || (recientes[k].Pos - pos).sqrMagnitude < 12f)) return;
            if (en3d && i.Unico) for (int k = 0; k < v3.Length; k++) if (v3[k].Clave == clave && v3[k].Fin > reloj + 0.12f && (v3[k].T.position - pos).sqrMagnitude < 64f) return;
            AudioClip c = var[az.Next(var.Length)]; if (c == null) c = var[0]; if (c == null) return;
            float cuanto = i.Volumen * Mathf.Clamp(vol, 0f, 1.6f), peso = cuanto * (en3d ? Mathf.Clamp01(1f - dist / i.Alcance) : 1f); Voz[] pozo = en3d ? v3 : v2; Voz v = null, floja = null; int iguales = 0;
            for (int k = 0; k < pozo.Length; k++) { Voz x = pozo[k]; if (x.Fin <= reloj) { if (v == null) v = x; continue; } if (x.Clave == clave) iguales++; if (floja == null || x.Peso < floja.Peso) floja = x; }
            if (iguales >= i.Maximo) return; if (v == null) { if (floja == null || floja.Peso >= peso) return; v = floja; }
            AudioSource f = v.F; f.Stop(); f.clip = c; f.pitch = 1f + ((float)az.NextDouble() * 2f - 1f) * i.Tono; f.volume = Mathf.Clamp01(cuanto); f.priority = clave.StartsWith("paso", StringComparison.Ordinal) ? 200 : 120; if (en3d) { f.maxDistance = i.Alcance; v.T.position = pos; }
            f.Play(); v.Clave = clave; v.Peso = peso; v.Fin = reloj + c.length / Mathf.Max(0.2f, f.pitch) + 0.02f; v.Sigue = 0; recientes[iReciente] = new Reciente { Clave = clave, Pos = pos, Cuando = reloj }; iReciente = (iReciente + 1) % recientes.Length;
        }
        Vector3 Oido() { return oyente != null ? oyente.transform.position : J.Camara != null ? J.Camara.transform.position : Vector3.zero; }
        void Pisada(string clave, Vector3 pos, float vol, float tono) { int antes = iReciente; Pedir(clave, pos, vol, true, 0f, 0f); if (tono != 1f && iReciente != antes) for (int k = 0; k < v3.Length; k++) if (v3[k].Clave == clave && (v3[k].T.position - pos).sqrMagnitude < 0.001f && v3[k].Fin > reloj) { v3[k].F.pitch *= tono; v3[k].Fin = reloj + (v3[k].Fin - reloj) / tono; break; } }

        /// <summary>Un sonido tal como lo manda la sala. En "musiquita" N no es volumen: es la velocidad (0.35 a 1). "aguja" corta el himno que esté sonando al lado.</summary>
        void Sonido(string clave, Vector3 pos, float n)
        {
            if (clave == "musiquita") { Pisada(clave, pos, 1f, n > 0f ? Mathf.Clamp(n, 0.35f, 1.2f) : 1f); return; }
            if (clave == "aguja") for (int k = 0; k < v3.Length; k++) if (v3[k].Clave == "himno" && v3[k].Fin > reloj && (v3[k].T.position - pos).sqrMagnitude < 100f) { v3[k].F.Stop(); v3[k].Fin = 0f; }
            Pedir(clave, pos, n > 0f ? n : 1f, true, 0f, 0.09f);
        }

        // ---------- eventos de la sala ----------
        public override void AlEvento(in Evento e)
        {
            IPartida p = J.Partida; if (p == null) return; Vector3 pos = e.Pos.U(); int mio = p.Mia != null ? p.Mia.Id : -1; bool yoFui = e.A == mio && mio >= 0;
            switch (e.Tipo)
            {
                case TipoEvento.Sonido: Sonido(e.Txt, pos + Vector3.up * 0.8f, e.N); break;
                case TipoEvento.Decir: Hablar(e.A, e.Txt, pos); break;
                case TipoEvento.Chat: { IList<EntidadVista> l = p.Entidades; if (l != null) for (int i = 0; i < l.Count; i++) if (l[i].Clase == Clase.Monito && l[i].Slot == e.A) { Hablar(l[i].Id, e.Txt, l[i].Pos.U()); break; } break; }
                case TipoEvento.Dano: if (yoFui) Pedir("dano", pos, Mathf.Clamp(0.5f + e.N / 30f, 0.5f, 1.2f), false, 0f, 0.15f); else Pedir("dano", pos + Vector3.up, 0.6f, true, 0f, 0.15f); break;
                case TipoEvento.Curar: if (yoFui && e.N > 3f) Pedir("curar", pos, 0.8f, false, 0f, 0.4f); break;
                case TipoEvento.Golpe: if (e.B == 0) Pedir("manotazo", pos + Vector3.up, 1f, true, 0f, 0.1f); break;
                case TipoEvento.Flop: Pedir("caida", pos, yoFui ? 1f : 0.8f, true, 0.22f, 0.4f); break;
                case TipoEvento.Caido: Pedir("caida", pos, 1f, true, 0.1f, 0.4f); if (yoFui) Pedir("mareo", pos, 1f, false, 0.2f, 1f); break;
                case TipoEvento.Revivido: Pedir("revivir", pos, 1f, true, 0f, 0.3f); break;
                case TipoEvento.Muerto: if (yoFui) Remate(false); else Pedir("muerte", pos, 1f, true, 0f, 0.5f); break;
                case TipoEvento.Poder: Pedir("poder", pos, 0.9f, true, 0f, 0.25f); break;
                case TipoEvento.Item: { Vector3 q = Donde(e.A, pos); int n = Mathf.RoundToInt(e.N); if (n == 1) Pedir("item", q, 1f, !yoFui, 0f, 0.1f); else if (n == 3) Pedir("botar", q, 1f, true, 0f, 0.1f); else if (n == 2) { string k = ComoSuena(e.Txt); if (k != null) Pedir(k, q, 1f, true, 0f, 0.8f); } break; }
                case TipoEvento.Peste: if (yoFui) Pedir(e.N > 0.5f ? "error" : "curar", pos, 1f, false, 0f, 0.3f); break;
                case TipoEvento.Mini: Pedir("aviso", pos, 1f, false, 0f, 0.2f); break;
                case TipoEvento.MiniFin: Pedir(e.N > 0.75f ? "reja_acierto" : e.N > 0.25f ? "aviso" : "error", pos, 0.9f, false, 0f, 0.4f); break;
                case TipoEvento.Dormido: if (yoFui) { if (e.N > 1.5f) Remate(Bueno(e.Txt)); else Pedir("mareo", pos, 1f, false, 0f, 2f); } break;
                case TipoEvento.Telefono: Pedir("mensaje", pos, 1f, false, 0f, 0.3f); break;
                case TipoEvento.Toast: if (e.N > 1.5f) Pedir("error", pos, 0.5f, false, 0f, 0.5f); else if (e.N > 0.5f) Pedir("aviso", pos, 0.7f, false, 0f, 0.5f); break;
                case TipoEvento.Cine: if (e.Txt == "noche" || e.Txt == "skip") Pedir("mareo", pos, 1f, false, 0f, 2f); break;
                case TipoEvento.Reja: if (e.N > 1.5f && p.Mundo != null && e.A >= 0 && e.A < p.Mundo.Casas.Count) Pedir("reja_abre", p.Mundo.Casas[e.A].Reja.U(1f), 1f, true, 0f, 1.5f); break;
                case TipoEvento.Jefa: jefaViva = e.N > 0.5f; idJefa = e.A; if (jefaViva) Pedir("jefa", Donde(e.A, pos), 1f, false, 0f, 2f); break;
            }
        }
        /// <summary>La fanfarria o el trombón de mi final. Una sola vez aunque lo avisen el golpe, el sueño y el cierre de la noche.</summary>
        void Remate(bool bien) { if (reloj < tRemate) return; tRemate = reloj + 9f; Pedir(bien ? "victoria" : "muerte", Vector3.zero, 1f, false, 0f, 0.5f); }
        Vector3 Donde(int id, Vector3 def) { EntidadVista v = J.Partida != null ? J.Partida.Buscar(id) : null; return v != null ? v.Pos.U() + Vector3.up * 0.8f : def; }
        static string ComoSuena(string item)
        {
            switch (item) { case "completo": case "hamburguesa": case "papas": case "pan_con_queso": case "pan": case "helado": case "turbo_tasty": case "snack_gringo": case "barrita_proteina": case "calamar_frito": case "papas_mayo": case "mayo_casera": return "comer"; case "agua": case "bebida": case "cafe": case "piscola": case "chela": case "monster": case "ron": case "suero": case "tropical_gin": case "agua_litro_medio": case "chelas_comunitarias": case "piscola_hora_media": return "tomar"; case "curita": case "antibiotico": return "curar"; default: return null; }
        }

        // ---------- balbuceo ----------
        void Hablar(int id, string txt, Vector3 def)
        {
            IPartida p = J.Partida; EntidadVista v = p.Buscar(id); Vector3 pos = v != null ? v.Pos.U() : def; if ((pos - Oido()).sqrMagnitude > 50f * 50f) return;
            Hablante h = null; foreach (Hablante x in habla) if (x.Activo && x.Entidad == id) h = x; if (h == null) foreach (Hablante x in habla) if (!x.Activo) { h = x; break; } if (h == null) h = habla[id & (Hablantes - 1)];
            float tono = 1f; if (v != null && p.Fichas != null) { if (v.Clase == Clase.Monito && v.Modelo >= 0 && v.Modelo < p.Fichas.Jugables.Count) tono = p.Fichas.Jugables[v.Modelo].VozTono; else if (v.Clase == Clase.Npc && v.Modelo >= 0 && v.Modelo < p.Fichas.Npcs.Count) tono = p.Fichas.Npcs[v.Modelo].VozTono; }
            h.Frase.Partir(txt, 0.92f + 0.16f * Mathf.Clamp(tono, 0.5f, 1.8f), ++semillaVoz * 31 + id); h.Entidad = id; h.I = 0; h.Reloj = 0f; h.Tono = Mathf.Clamp(tono, 0.45f, 2.2f); h.Vol = 0.8f; h.Activo = h.Frase.N > 0; h.T.position = pos + Vector3.up * 1.4f;
        }
        void MoverVoces(float dt)
        {
            for (int k = 0; k < habla.Length; k++)
            {
                Hablante h = habla[k]; if (!h.Activo) continue; h.Reloj += dt; EntidadVista v = J.Partida != null ? J.Partida.Buscar(h.Entidad) : null; if (v != null) h.T.position = v.Pos.U() + Vector3.up * 1.4f;
                if (h.I < h.Frase.N && h.Reloj >= h.Frase.Cuando[h.I]) { AudioClip c = silabas[h.Frase.Silaba[h.I]]; if (c != null) { AudioSource f = h.Par ? h.A : h.B; h.Par = !h.Par; f.clip = c; f.pitch = h.Tono * h.Frase.Tono[h.I]; f.volume = h.Vol * h.Frase.Fuerza[h.I]; f.Play(); } h.I++; }
                if (h.I >= h.Frase.N && h.Reloj > h.Frase.Dura) h.Activo = false;
            }
        }

        // ---------- pasos y motores ----------
        void Caminantes(float dt)
        {
            IPartida p = J.Partida; IList<EntidadVista> l = p != null ? p.Entidades : null; if (l == null || p.Mundo == null) return; Vector3 o = Oido(); bool llueve = Mods(Modificador.Lluvia) && o.y > SistemaAtmosfera.PisoInterior; chapoteo -= dt;
            for (int i = 0; i < l.Count; i++)
            {
                EntidadVista v = l[i]; if (v.Clase != Clase.Monito && v.Clase != Clase.Npc) continue; Vector3 q = v.Pos.U(); if ((q - o).sqrMagnitude > 26f * 26f) continue;
                Andar a; if (!andares.TryGetValue(v.Id, out a)) { a = new Andar { Id = v.Id, Pose = v.Pose }; andares[v.Id] = a; } a.Visto = cuadro;
                bool grande = v.Clase == Clase.Npc && p.Fichas != null && v.Modelo >= 0 && v.Modelo < p.Fichas.Npcs.Count && p.Fichas.Npcs[v.Modelo].Clase == "jefa"; float rap = v.Vel.XZ.Largo;
                if (v.Pose != a.Pose) { if (v.Pose == Estado.Aire && v.Vel.Y > 2.5f) Pedir("salto", q, v.EsMia ? 1f : 0.7f, true, 0f, 0f); else if (a.Pose == Estado.Aire && v.Pose == Estado.DePie && a.VyAntes < -3f) Pedir("aterriza", q, Mathf.Clamp(-a.VyAntes / 8f, 0.4f, 1.3f), true, 0f, 0f); a.Pose = v.Pose; a.Camino = 0f; }
                a.VyAntes = v.Vel.Y; bool fantasma = v.Es(Marca.Fantasma) || v.Es(Marca.Invisible);
                if ((v.Pose == Estado.DePie || v.Pose == Estado.Bailando) && rap > 0.7f && !fantasma)
                {
                    a.Camino += rap * dt; float tranco = grande ? 1.9f : rap > 4.6f ? 1.55f : rap < 2.2f ? 0.72f : 1.02f;
                    if (a.Camino >= tranco) { a.Camino -= tranco; float vol = (rap > 4.6f ? 1.15f : 0.75f) * (v.Es(Marca.Agachado) ? 0.3f : 1f) * (v.EsMia ? 0.8f : 1f) * (grande ? 2f : 1f); string s = Superficie(p.Mundo, q); Pisada(s, q, vol, grande ? 0.68f : 1f); if ((llueve || v.Es(Marca.Mojado)) && s != "paso_adentro" && s != "paso_agua" && chapoteo <= 0f) { chapoteo = 0.1f; Pisada("paso_agua", q, vol * 0.45f, 1.2f); } }
                }
                else if (v.Pose == Estado.Trepando) { a.Trepa -= dt; if (a.Trepa <= 0f) { a.Trepa = 0.32f; Pedir("trepar", q, 1f, true, 0f, 0f); } }
            }
            if ((cuadro & 127) == 0) { viejos.Clear(); foreach (KeyValuePair<int, Andar> k in andares) if (cuadro - k.Value.Visto > 300) viejos.Add(k.Key); for (int i = 0; i < viejos.Count; i++) andares.Remove(viejos[i]); }
        }
        void Autos(float dt)
        {
            IList<EntidadVista> l = J.Partida != null ? J.Partida.Entidades : null; Vector3 o = Oido();
            // cada motor se queda con su auto mientras siga cerca; los libres toman el más cercano sin motor
            for (int m = 0; m < motores.Length; m++)
            {
                Motorcito x = motores[m]; EntidadVista v = null; if (l != null) for (int i = 0; i < l.Count; i++) if (l[i].Clase == Clase.Auto && l[i].Id == x.Id && x.Id != 0) v = l[i];
                if (v != null && (v.Pos.U() - o).sqrMagnitude > 62f * 62f) v = null;
                if (v == null && x.Vol < 0.02f) { x.Id = 0; float md = 55f * 55f; if (l != null) for (int i = 0; i < l.Count; i++) if (l[i].Clase == Clase.Auto) { bool tomado = false; for (int k = 0; k < motores.Length; k++) if (k != m && motores[k].Id == l[i].Id) tomado = true; float d = (l[i].Pos.U() - o).sqrMagnitude; if (!tomado && d < md) { md = d; v = l[i]; } } if (v != null) x.Id = v.Id; }
                x.Vol = Mathf.MoveTowards(x.Vol, v != null ? 1f : 0f, dt * 2.5f); if (v != null) { x.T.position = v.Pos.U() + Vector3.up * 0.6f; float rap = v.Vel.XZ.Largo; bool tuneado = v.Modelo == (int)TipoAuto.RiveMods || v.Modelo == (int)TipoAuto.Impreza; x.F.pitch = Mathf.Lerp(x.F.pitch, (tuneado ? 0.72f : 0.85f) + rap * 0.075f, 1f - Mathf.Exp(-5f * dt)); x.F.volume = x.Vol * (tuneado ? 0.9f : 0.55f) * (0.55f + 0.45f * Mathf.Clamp01(rap / 9f)); } else x.F.volume = x.Vol * 0.4f;
                AudioClip c = bucleMotor.F.clip; if (c != null && x.Vol > 0.01f) { if (!x.F.isPlaying) { x.F.clip = c; x.F.Play(); } } else if (x.F.isPlaying) x.F.Stop();
            }
        }
        bool Mods(Modificador m) { return J.Partida != null && J.Partida.Run != null && (J.Partida.Run.Mods & m) != 0; }

        public override void PartidaNueva(IPartida p) { andares.Clear(); jefaViva = false; persec = 0f; tFinal = -1f; Lugar c = p.Mundo != null ? p.Mundo.BuscarLugar("candelaria") : null; disco.F.transform.position = c != null ? c.Pos.U(2f) : new Vector3(0f, -9999f, 0f); }
        public override void PartidaCerrada() { andares.Clear(); pendientes.Clear(); jefaViva = false; persec = 0f; tFinal = -1f; for (int i = 0; i < habla.Length; i++) habla[i].Activo = false; }
        public override void FaseNueva(Fase f)
        {
            if (f == Fase.Final) { jefaViva = false; Remate(FinalBueno(J.Partida)); tFinal = reloj + 2.6f; } else tFinal = -1f;
            if (f == Fase.Lobby || f == Fase.Intro) jefaViva = false;
        }

        // ---------- cada cuadro ----------
        public override void Cuadro(float dt)
        {
            cuadro++; reloj += dt; Recibir(); AudioListener.volume = Mathf.Clamp01(J.Opciones.Volumen);
            for (int i = pendientes.Count - 1; i >= 0; i--) if (pendientes[i].Cuando <= reloj) { Pendiente x = pendientes[i]; pendientes.RemoveAt(i); Pedir(x.Clave, x.Pos, x.Vol, x.En3D, 0f, x.Ventana); }
        }
        public override void CuadroTarde(float dt)
        {
            BuscarOyente(); Caminantes(dt); Autos(dt); MoverVoces(dt); Ambiente(dt); Musicas(dt); Taponar(dt);
            for (int i = 0; i < bucles.Count; i++)
            {
                Bucle b = bucles[i]; if (b == bucleMotor) continue; b.Vol = Mathf.MoveTowards(b.Vol, b.Meta, dt * (b.Meta > b.Vol ? b.Sube : b.Baja)); float v = b.Vol * (b.Musica ? J.Opciones.VolumenMusica * 1.25f : 1f); b.F.volume = Mathf.Clamp01(v);
                if (b.F.clip == null) { b.Vol = 0f; continue; } bool capa = b == p0 || b == p1 || b == p2; if (capa) continue; if (b.Vol > 0.002f) { if (!b.F.isPlaying) b.F.Play(); } else if (b.F.isPlaying && b.Meta <= 0f) b.F.Stop();
            }
            // las tres capas de la persecución parten juntas y se paran juntas
            bool suena = p0.Vol + p1.Vol + p2.Vol > 0.003f || persec > 0.05f; if (p0.F.clip != null && p1.F.clip != null && p2.F.clip != null) { if (suena && !p0.F.isPlaying) { double t = AudioSettings.dspTime + 0.08; p0.F.PlayScheduled(t); p1.F.PlayScheduled(t); p2.F.PlayScheduled(t); } else if (!suena && p0.F.isPlaying) { p0.F.Stop(); p1.F.Stop(); p2.F.Stop(); } }
        }
        void BuscarOyente()
        {
            if (oyente != null || J.Camara == null) return; AudioListener a = J.Camara.GetComponent<AudioListener>(); if (a == null) a = J.Camara.gameObject.AddComponent<AudioListener>(); oyente = a.gameObject;
            tapon = oyente.GetComponent<AudioLowPassFilter>(); if (tapon == null) tapon = oyente.AddComponent<AudioLowPassFilter>(); tapon.enabled = false; tapon.lowpassResonanceQ = 1f;
        }
        void Ambiente(float dt)
        {
            IPartida p = J.Partida; bool afuera = p != null && p.Run != null && p.Run.Fase != Fase.Lobby; float hora = afuera ? p.Run.Hora : 4f, dia = Mathf.InverseLerp(6.2f, 7.1f, hora), llu = afuera && Mods(Modificador.Lluvia) ? 1f : 0f; Vector3 o = Oido(); bool local = o.y < SistemaAtmosfera.PisoInterior;
            tAmbiente -= dt;
            if (tAmbiente <= 0f)
            {
                tAmbiente = 0.4f; cercaAgua = 0f; verde = 0f;
                if (afuera && p.Mundo != null) for (int r = 1; r <= 3; r++) for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f + r * 0.4f, x = o.x + Mathf.Sin(a) * r * 9f, z = o.z + Mathf.Cos(a) * r * 9f; if (p.Mundo.EnRio(x, z) || p.Mundo.Tipo(x, z) == TipoSuelo.Agua) cercaAgua = Mathf.Max(cercaAgua, 1.2f - r * 0.3f); if (p.Mundo.Tipo(x, z) == TipoSuelo.Pasto) verde += 1f / 24f; }
            }
            grillos.Meta = afuera ? (1f - dia) * (1f - 0.85f * llu) * (0.28f + 0.5f * verde) : 0f; viento.Meta = afuera ? 0.22f + 0.2f * llu + (Mods(Modificador.Niebla) ? 0.15f : 0f) : 0f; autos.Meta = afuera ? 0.4f + 0.35f * dia : 0f; lluvia.Meta = llu * 0.75f; agua.Meta = cercaAgua * 0.65f; pajaros.Meta = afuera ? dia * (1f - 0.7f * llu) * 0.65f : 0f;
            disco.Meta = afuera && !local && hora < 6.5f ? 0.95f : 0f; if (local) { grillos.Meta = viento.Meta = agua.Meta = pajaros.Meta = 0f; autos.Meta *= 0.12f; lluvia.Meta *= 0.15f; }   // la calle, desde adentro de un local
            tLejos -= dt; if (tLejos <= 0f && afuera && !local) { tLejos = 11f + (float)az.NextDouble() * 24f; double q = az.NextDouble(); string k = q < 0.5 ? "lejos_perro" : q < 0.72 ? "lejos_moto" : q < 0.86 ? "lejos_grito" : "lejos_alarma"; float a = (float)az.NextDouble() * 6.283f; Pedir(k, o + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 90f, 1f, true, 0f, 3f); }
            // corazón: con poca vida se oye
            EstadoPropio y = p != null ? p.Yo : null; tLatido -= dt; if (afuera && y != null && p.Run.Fase == Fase.Run && !y.Muerto && !y.Llego && y.VidaMax > 0f && y.Vida / y.VidaMax < 0.28f && tLatido <= 0f) { tLatido = y.Vida <= 0f ? 1.25f : 0.95f; Pedir("latido", Vector3.zero, 1f - y.Vida / y.VidaMax, false, 0f, 0f); }
        }
        void Musicas(float dt)
        {
            IPartida p = J.Partida; Fase f = p != null && p.Run != null ? p.Run.Fase : Fase.Lobby; bool enMenu = p == null || f == Fase.Lobby; float susto = 0f, dJefa = 999f;
            if (f == Fase.Run && p.Entidades != null)
            {
                IList<EntidadVista> l = p.Entidades; Vector3 q = p.Mia != null ? p.Mia.Pos.U() : Oido();
                for (int i = 0; i < l.Count; i++) { EntidadVista v = l[i]; if (v.Clase != Clase.Npc) continue; float d = Vector3.Distance(v.Pos.U(), q); if (v.Id == idJefa) dJefa = d; if (v.Es(Marca.Persiguiendo) && !v.Es(Marca.Encantada) && d < 45f) susto += Mathf.Clamp01((46f - d) / 34f) * (v.Es(Marca.Furiosa) ? 1.5f : 1f); }
            }
            float meta = 1f - Mathf.Exp(-susto * 1.1f); if (meta > persec - 0.02f) sosten = 3.5f; else sosten -= dt; if (meta > persec) persec = Mathf.MoveTowards(persec, meta, dt * 0.9f); else if (sosten <= 0f) persec = Mathf.MoveTowards(persec, meta, dt * 0.14f); Persecucion = persec;
            bool conJefa = jefaViva && f == Fase.Run && dJefa < 75f;
            menu.Meta = enMenu ? 0.75f : 0f; final.Meta = f == Fase.Final && tFinal >= 0f && reloj > tFinal ? 0.8f : 0f; jefa.Meta = conJefa ? 0.85f : 0f; float k = conJefa || f != Fase.Run ? 0f : 1f;
            p0.Meta = k * 0.75f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.22f, persec)); p1.Meta = k * 0.85f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.28f, 0.5f, persec)); p2.Meta = k * 0.85f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.58f, 0.8f, persec));
            for (int i = 0; i < musicas.Length; i++) if (J.EnPausa) musicas[i].Meta *= 0.45f;
        }
        void Taponar(float dt)
        {
            if (tapon == null) return; IPartida p = J.Partida; float meta = 22000f; EntidadVista m = p != null ? p.Mia : null; EstadoPropio y = p != null ? p.Yo : null;
            if (m != null && p.Run != null && p.Run.Fase == Fase.Run) { if (m.Pose == Estado.Durmiendo) meta = 500f; else if (m.Pose == Estado.Caido) meta = 1100f; else if (m.Pose == Estado.Adentro || m.Pose == Estado.EnAuto) meta = 2200f; else if (m.Pose == Estado.Aturdido) meta = 1500f; else if (y != null && y.Curadera > 70f) meta = Mathf.Lerp(22000f, 5200f, (y.Curadera - 70f) / 30f * Mathf.Clamp01(J.Opciones.Curadera)); }
            corte = Mathf.Exp(Mathf.Lerp(Mathf.Log(corte), Mathf.Log(meta), 1f - Mathf.Exp(-4f * dt))); bool usa = corte < 19000f; if (tapon.enabled != usa) tapon.enabled = usa; if (usa) tapon.cutoffFrequency = corte;
        }
    }
}
