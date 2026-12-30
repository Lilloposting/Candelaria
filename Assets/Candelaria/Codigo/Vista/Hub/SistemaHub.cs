using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>Un monito 3D suelto, prestado por el sistema de monitos (SistemaMonitos.CrearMuestra). Raiz y Quitar son obligatorios.</summary>
    public sealed class MunecoHub
    {
        public Transform Raiz; /// <summary>Posición local y giro en grados (0 = mira hacia +Z).</summary>
        public Action<Vector3, float> Poner; public Action<Estado> Pose; public Action<int> Bailar; public Action<string> Gesto; public Action Quitar;
    }

    /// <summary>Cómo terminó la noche de uno, para el resumen.</summary>
    public sealed class AmanecioHub { public int Id, Slot = -1; public FichaJugable Ficha; public string Donde = "", Causa = ""; public bool Termino; public FichaFinal Final; }

    /// <summary>
    /// El lobby jugable: la disco en 3D, la pantalla de elegir, LISTO, las conversaciones, casilleros, muro, VIP, secretos y el resumen de la noche.
    /// Va después de la interfaz, los monitos, la atmósfera y la cámara de juego en Arranque.Sistemas: mientras CamaraMia sea true, la cámara es de aquí, y adentro pisa la luz ambiente.
    /// No decide nada: lee la partida, escucha los eventos Hub y Final y manda mensajes. Todo lo que conecta el integrador es opcional.
    /// </summary>
    public sealed class SistemaHub : Sistema
    {
        public static SistemaHub Yo { get; private set; }

        // ---------- lo que conecta el integrador ----------
        /// <summary>Id de ficha (amigo o personaje) → su retrato 3D ya en una textura, o null si todavía no está. Se pregunta de a poco hasta que llegue.</summary>
        public static Func<string, Texture> RetratoDe;
        /// <summary>Id de ficha y padre → un monito 3D suelto. Con esto el amigo elegido se ve parado en la pista mientras eliges.</summary>
        public static Func<string, Transform, MunecoHub> CrearMuneco;
        /// <summary>Id de ficha → { nombre, descripción } de su mini poder.</summary>
        public static Func<string, string[]> MiniPoderDe;
        /// <summary>Sonido de interfaz: pasar, clic, abrir, cerrar, mensaje, acierto, fallo, gano, tic.</summary>
        public static Action<string> Sonar;
        /// <summary>true = una pantalla de aquí tapa todo: esconder HUD, etiquetas y chat de la interfaz.</summary>
        public static Action<bool> AlTapar;
        /// <summary>true mientras se muestra la escena de amanecer: el resumen espera.</summary>
        public static Func<bool> Amaneciendo;
        /// <summary>Corta las escenas de amanecer: se llama si a los TopeAmanecer segundos todavía no llega el resumen (la fase dura 45).</summary>
        public static Action CortarAmanecer; public static float TopeAmanecer = 24f;
        /// <summary>Se está escribiendo en el chat: no se leen teclas.</summary>
        public static Func<bool> Escribiendo;

        // ---------- para los demás ----------
        /// <summary>Estoy viendo la disco por dentro: apagar lluvia, neblina, halos y ruido de calle.</summary>
        public static bool Adentro { get { return Yo != null && Yo.escenario != null && Yo.escenario.Visible; } }
        /// <summary>Hay una pantalla que necesita el mouse: el monito no se mueve y no se leen atajos.</summary>
        public bool Ocupa { get { return elegir.Abierta || casilleros.Abierta || muro.Abierta || vip.Abierta || charla.Abierta || resumen.Abierta; } }
        /// <summary>La cámara la mueve este sistema.</summary>
        public bool CamaraMia { get; private set; }
        /// <summary>0..1: el golpe del ritmo con el que se mueven las luces (98 pulsos por minuto), para quien quiera calzar la música.</summary>
        public static float Golpe { get { return Yo != null && Yo.escenario != null ? Pv.LucesHub.Golpe(Yo.escenario.Tiempo) : 0f; } }

        // ---------- para las pantallas ----------
        internal EstadoRun Run { get { return J.Partida != null ? J.Partida.Run : null; } }
        internal IMundo Mundo { get { return J.Partida != null ? J.Partida.Mundo : null; } }
        internal Catalogo Fichas { get { return J.Fichas; } }
        internal int MiSlot { get { return J.Partida != null ? J.Partida.MiSlot : -1; } }
        internal bool SoyAnfitrion { get { return J.Partida != null && J.Partida.SoyAnfitrion; } }
        internal bool Conversando { get { return charla.Abierta; } }
        internal Texture Atlas { get { return escenario.Listo ? escenario.Atlas : null; } }
        internal readonly List<AmanecioHub> Amanecidos = new List<AmanecioHub>(); internal int Paradas, Costalazos;
        /// <summary>1, 2 o 3 si se apretó ese número en este cuadro; si no, 0.</summary>
        internal int Numero { get { if (Tecleando) return 0; for (int i = 0; i < 3; i++) if (Bajo(Key.Digit1 + i)) return i + 1; return 0; } }

        EscenarioHub escenario; readonly PantallaElegir elegir = new PantallaElegir(); readonly PantallaPrevia previa = new PantallaPrevia(); readonly PantallaCharla charla = new PantallaCharla(); readonly PantallaCasilleros casilleros = new PantallaCasilleros(); readonly PantallaMuro muro = new PantallaMuro(); readonly PantallaVip vip = new PantallaVip(); readonly PantallaResumen resumen = new PantallaResumen(); readonly List<PantallaHub> todas = new List<PantallaHub>();
        VisualElement capa, negro, cajaAviso; Label aviso; Fase fase = (Fase)255; V2 centro; Vector3 origen; bool presentado, tapado, ocupe, fotosAl = true; float tNegro, tAviso, tGente, tFinal, tCam, fov; float cierra; readonly Dictionary<int, AmanecioHub> porId = new Dictionary<int, AmanecioHub>();

        protected override void Crear()
        {
            Yo = this; escenario = new EscenarioHub(J.transform, J.Opciones.Calidad); capa = KitHub.Panel(); foreach (PantallaHub p in new PantallaHub[] { previa, elegir, charla, muro, vip, resumen, casilleros }) { p.Conectar(this, capa); todas.Add(p); }
            aviso = KitHub.Texto("", "pr-chico-t"); cajaAviso = KitHub.Caja("hb-fila pr-chico", aviso); cajaAviso.style.position = Position.Absolute; cajaAviso.style.bottom = 150f; cajaAviso.style.alignSelf = Align.Center; KitHub.Ver(cajaAviso, false); capa.Add(cajaAviso); negro = KitHub.Caja("hb-negro"); KitHub.Ver(negro, false); capa.Add(negro); Perfil.AlCambiar += () => { fotosAl = true; elegir.PerfilCambio(); };
        }

        // ---------- ciclo ----------
        public override void PartidaNueva(IPartida p) { Vaciar(); centro = p.Mundo != null ? MundoConHub.Medio(p.Mundo) : new V2(0f, 0f); origen = new Vector3(centro.X, MedidasHub.Piso, centro.Z); presentado = false; vip.Limpiar(); }
        public override void PartidaCerrada() { Vaciar(); }
        void Vaciar() { CerrarPantallas(); previa.Cerrar(); previa.Limpiar(); resumen.Cerrar(); elegir.Cerrar(); charla.Cerrar(); SoltarMunecos(); SoltarCamara(); escenario.Ver(false, origen); escenario.Soltar(); Tapar(false); fase = (Fase)255; Amanecidos.Clear(); porId.Clear(); cierra = 0f; KitHub.Ver(negro, false); tNegro = 0f; }
        public override void FaseNueva(Fase f)
        {
            fase = f; CerrarPantallas(); charla.Cerrar(); if (f != Fase.Final) resumen.Cerrar(); if (f != Fase.Lobby) { elegir.Cerrar(); previa.Cerrar(); previa.Limpiar(); }
            if (f == Fase.Lobby) { presentado = false; escenario.Puerta = 0f; escenario.Animo = 0.35f; } else if (f == Fase.Intro) { Amanecidos.Clear(); porId.Clear(); Paradas = Costalazos = 0; JugadorRun yo = Jugador(MiSlot); Perfil.Yo.NocheNueva(yo != null ? yo.Ficha : ""); } else if (f == Fase.Final) { tFinal = 0f; fotosAl = true; }
        }

        public override void AlEvento(in Evento e)
        {
            JugadorRun yo = Jugador(MiSlot); Perfil.Yo.AlEvento(e, MiSlot, yo != null ? yo.Ficha : ""); switch (e.Tipo)
            {
                case TipoEvento.Hub: Hub(e); break;
                case TipoEvento.Efecto: if (e.Txt == "manos" && fase == Fase.Lobby) previa.Mano(e.Pos, (int)e.N); break;
                case TipoEvento.Sonido: if (e.Txt == "golpe" && Adentro && V3.Dist(MedidasHub.ALocal(centro, e.Pos), Pv.DecoradoHub.SacoPos) < 2.5f) escenario.Pegar(); break;
                case TipoEvento.MiniFin: if (fase == Fase.Lobby && e.Txt == "cornetes" && e.N > 0f) escenario.Pegar(); break;
                case TipoEvento.Dormido: if (e.N > 1.5f) { AmanecioHub a = De(e.A); if (a != null) { a.Donde = e.Txt ?? ""; a.Termino = true; } } break;
                case TipoEvento.Muerto: { AmanecioHub a = De(e.A); if (a != null) { a.Causa = e.Txt ?? ""; if (a.Donde == "") a.Donde = "noqueado"; a.Termino = true; } break; }
                case TipoEvento.Revivido: { AmanecioHub a = De(e.A); if (a != null) { a.Causa = a.Donde = ""; a.Termino = false; } break; }
                case TipoEvento.Flop: if (fase == Fase.Run && De(e.A) != null) Costalazos++; break;
            }
        }
        void Hub(in Evento e)
        {
            string[] p = KitHub.Partes(e.Txt, 6); switch (p[0])
            {
                case "pantalla": CerrarPantallas(); if (p[1] == "guardarropia") { elegir.Guardarropia = true; elegir.Abrir(); } else if (p[1] == "casilleros") casilleros.Abrir(); else if (p[1] == "muro") muro.Abrir(); else if (p[1] == "vip") vip.Abrir(); KitHub.Suena("abrir"); break;
                case "charla": if (p[1] == "" && p[2] == "") { cierra = 0.35f; break; } cierra = 0f; { string f = ""; EntidadVista x = e.A != 0 && J.Partida != null ? J.Partida.Buscar(e.A) : null; if (x != null && x.Clase == Clase.Npc && x.Modelo >= 0 && x.Modelo < Fichas.Npcs.Count) f = Fichas.Npcs[x.Modelo].Id; charla.Llenar(f, p[1], p[2], new[] { p[3], p[4], p[5] }, e.N); } break;
                case "contacto": previa.Contacto(p[2], p[3]); break;
                case "huevo": previa.Huevo(p[2], p[3], e.A, Mathf.RoundToInt(e.N)); break;
                case "musica": previa.Musica(p[1]); break;
                case "pista": escenario.Animo = e.N > 0.5f ? 1f : 0.35f; break;
                case "barra": previa.Barra(e.N > 0.5f); break;
                case "opcion": vip.Llego(p[1], e.N); break;
                case "cuenta": previa.Cuenta(e.N); escenario.Puerta = e.N >= 0f ? 1f : 0f; break;
            }
        }

        public override void Cuadro(float dt)
        {
            KitHub.Medir(); if (escenario.Revisar()) fotosAl = true; IPartida p = J.Partida; EstadoRun r = Run; bool lobby = p != null && r != null && fase == Fase.Lobby, final_ = p != null && r != null && fase == Fase.Final;
            if (lobby) { if (!presentado) Presentar(p, r); Lobby(p, dt); } else if (p != null && r != null && (fase == Fase.Run || fase == Fase.Intro && r.TFase > 1f)) { if ((tGente -= dt) <= 0f) { tGente = 0.5f; Anotar(p, r); } } else if (final_) Final(p, r, dt);
            bool ver = lobby || resumen.Abierta; escenario.Ver(ver, origen); if (ver) { escenario.Codigo(r.Codigo); escenario.Corona(Perfil.Yo.D.Salidas.Count >= 24); if (fotosAl && escenario.Listo) { fotosAl = false; escenario.Fotos(Perfil.Yo.D.Tiene); } escenario.Cuadro(dt, p.Entidades, centro); }
            if (previa.Abierta) KitHub.Ver(previa.Raiz, !(elegir.Abierta || muro.Abierta || casilleros.Abierta || vip.Abierta)); Munecos(dt, lobby && elegir.Abierta); Teclas(); if (cierra > 0f && (cierra -= dt) <= 0f) charla.Cerrar(); for (int i = 0; i < todas.Count; i++) if (todas[i].Abierta) todas[i].Cuadro(dt);
            Tapar(elegir.Abierta || resumen.Abierta || muro.Abierta || casilleros.Abierta || vip.Abierta); bool o = Ocupa; if (o) { J.Ocupado = true; ocupe = true; } else if (ocupe) { ocupe = false; J.Ocupado = false; }          // si está la interfaz, ella lo vuelve a calcular con OtroOcupa
            if (tNegro > 0f) { tNegro -= dt; KitHub.Alfa(negro, tNegro > 0.35f ? (tNegro > 1.35f ? (1.5f - tNegro) / 0.15f : 1f) : tNegro / 0.35f); if (tNegro <= 0f) KitHub.Ver(negro, false); } if (tAviso > 0f && (tAviso -= dt) <= 0f) KitHub.Ver(cajaAviso, false);
        }
        void Lobby(IPartida p, float dt)
        {
            bool cuerpo = p.Yo != null && p.Yo.MonitoId != 0; if (!cuerpo) { if (previa.Abierta) previa.Cerrar(); if (!elegir.Abierta || elegir.Guardarropia) { elegir.Cerrar(); elegir.Guardarropia = false; elegir.Abrir(); } }
            else { if (elegir.Abierta && !elegir.Guardarropia) { elegir.Cerrar(); casilleros.Cerrar(); if (tNegro > 0f) tNegro = Mathf.Min(tNegro, 0.45f); } if (!previa.Abierta) previa.Abrir(); }
        }
        void Final(IPartida p, EstadoRun r, float dt)
        {
            tFinal += dt; if ((tGente -= dt) <= 0f) { tGente = 0.5f; Anotar(p, r); Ordenar(p, r); } bool viene = Amaneciendo != null && Amaneciendo(); if (viene && tFinal > TopeAmanecer && CortarAmanecer != null) { CortarAmanecer(); viene = false; } bool espera = tFinal < 1.2f || viene; if (!espera && !resumen.Abierta) { Anotar(p, r); Ordenar(p, r); resumen.Abrir(); tCam = 0f; } if (espera && resumen.Abierta) resumen.Cerrar();
        }
        public override void CuadroTarde(float dt)
        {
            bool quiero = elegir.Abierta || resumen.Abierta; if (quiero != CamaraMia) { if (quiero) { CamaraMia = true; if (J.Camara != null) fov = J.Camara.fieldOfView; tCam = 0f; } else SoltarCamara(); } if (CamaraMia && J.Camara != null) { tCam += dt; if (resumen.Abierta) CamaraMuro(); else CamaraElegir(); }
            EntidadVista mia = J.Partida != null ? J.Partida.Mia : null; float pista = CamaraMia ? 1f : mia != null && MedidasHub.EnPista(MedidasHub.ALocal(centro, mia.Pos)) ? 1f : 0.2f; escenario.Ambiente(J.Camara, pista);
        }

        // ---------- cámara ----------
        static readonly Vector3 Vitrina = new Vector3(0f, 0.012f, -2.35f);
        /// <summary>El elegido queda en el hueco que dejan los paneles: un poco a la derecha del medio.</summary>
        void CamaraElegir()
        {
            float asp = J.Camara.aspect, corre = 0.235f * Mathf.Min(1f, asp / 1.6f), f = 40f, dist = 4.75f, medio = dist * Mathf.Tan(f * 0.5f * Mathf.Deg2Rad) * asp; float e = 1f - KitHub.Frena(tCam * 0.9f); Vector3 o = origen + Vitrina + new Vector3(-corre * medio + Mathf.Sin(tCam * 0.21f) * 0.16f, 1.55f + Mathf.Sin(tCam * 0.33f) * 0.05f + e * 0.9f, -dist - e * 1.4f); Transform c = J.Camara.transform; c.position = o; c.rotation = Quaternion.Euler(9.5f + e * 9f, Mathf.Sin(tCam * 0.21f) * -2.1f, Mathf.Sin(tCam * 0.17f) * 0.35f); J.Camara.fieldOfView = f;
        }
        /// <summary>Se acerca a la foto del final de esta noche, que queda en el hueco de la derecha.</summary>
        void CamaraMuro()
        {
            int i = Mathf.Max(0, Array.IndexOf(Pv.AtlasHub.Finales, Perfil.Yo.Ultimo == "" ? "mi_casa" : Perfil.Yo.Ultimo)); V3 q = Pv.DecoradoHub.LugarFoto(i); float asp = J.Camara.aspect, f = 40f, k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tCam / 2.6f)), dist = Mathf.Lerp(5.4f, 1.95f, k) - Mathf.Sin(tCam * 0.2f) * 0.03f, medio = dist * Mathf.Tan(f * 0.5f * Mathf.Deg2Rad); Vector3 foto = origen + q.U(); float lado = 0.60f * medio * asp, alto = 0.20f * medio;
            Transform c = J.Camara.transform; c.position = foto + new Vector3(-dist, -alto + Mathf.Sin(tCam * 0.31f) * 0.012f, lado + Mathf.Sin(tCam * 0.23f) * 0.02f); c.rotation = Quaternion.Euler(0f, 90f, 0f); J.Camara.fieldOfView = f;
        }
        void SoltarCamara() { if (!CamaraMia) return; CamaraMia = false; if (J.Camara != null && fov > 1f) J.Camara.fieldOfView = fov; }

        // ---------- los que están eligiendo, en 3D ----------
        sealed class Parado { public string Ficha = ""; public MunecoHub M; public float Edad, Baila; public int Cual; }
        readonly Parado elegido = new Parado(); readonly Parado[] otros = new Parado[Reglas.MaxJugadores]; static readonly Vector3[] Fila = { new Vector3(-0.55f, 0f, 2.2f), new Vector3(1.2f, 0f, 2.1f), new Vector3(0.35f, 0f, 3.5f), new Vector3(1.75f, 0f, 3.6f), new Vector3(-0.65f, 0f, 4.4f), new Vector3(1.0f, 0f, 4.9f), new Vector3(2.4f, 0f, 5.0f), new Vector3(0.1f, 0f, 5.6f) };
        void Munecos(float dt, bool si)
        {
            escenario.extras.Clear(); if (!si || CrearMuneco == null) { SoltarMunecos(); return; } Mostrar(elegido, elegir.Mirando, Vitrina, 180f + Mathf.Sin(tCam * 0.6f) * 16f, dt, true); int n = 0; foreach (JugadorRun j in Run.Jugadores)
            { if (j.Slot < 0 || j.Slot >= otros.Length) continue; if (otros[j.Slot] == null) otros[j.Slot] = new Parado(); bool va = j.Slot != MiSlot && j.MonitoId == 0 && j.Ficha != elegir.Mirando; Mostrar(otros[j.Slot], va ? j.Ficha : "", Vitrina + Fila[n++ % Fila.Length], 180f - Fila[(n + 7) % Fila.Length].x * 12f, dt, false); }
            for (int i = 0; i < otros.Length; i++) if (otros[i] != null && Jugador(i) == null) Quitar(otros[i]);
        }
        void Mostrar(Parado p, string ficha, Vector3 donde, float giro, float dt, bool principal)
        {
            if (p.Ficha != ficha) { Quitar(p); p.Ficha = ficha ?? ""; p.Edad = 0f; p.Baila = principal ? 1.6f : 0.4f + p.Cual * 0.3f; if (p.Ficha != "") { p.M = CrearMuneco(p.Ficha, escenario.Raiz); if (p.M != null && principal && p.M.Gesto != null) p.M.Gesto("saludar"); } } if (p.M == null) return;
            p.Edad += dt; if (p.Baila > 0f && (p.Baila -= dt) <= 0f && p.M.Bailar != null) p.M.Bailar((p.Cual++ * 5 + ficha.Length) % 8); float s = principal ? KitHub.Rebote(p.Edad * 4f) * 0.35f + 0.65f : 1f; Vector3 q = donde + Vector3.up * Mathf.Max(0f, 0.32f * Mathf.Sin(Mathf.Clamp01(p.Edad * 3.4f) * Mathf.PI) * (principal ? 1f : 0f)); if (p.M.Poner != null) p.M.Poner(q, giro); else if (p.M.Raiz != null) { p.M.Raiz.localPosition = q; p.M.Raiz.localRotation = Quaternion.Euler(0f, giro, 0f); } if (p.M.Raiz != null) p.M.Raiz.localScale = Vector3.one * s; escenario.extras.Add(donde);
        }
        void Quitar(Parado p) { if (p.M != null) { if (p.M.Raiz != null) p.M.Raiz.localScale = Vector3.one; if (p.M.Quitar != null) p.M.Quitar(); p.M = null; } p.Ficha = ""; }
        void SoltarMunecos() { Quitar(elegido); foreach (Parado p in otros) if (p != null) Quitar(p); }

        // ---------- acciones ----------
        internal void Mandar(string tipo, int a = 0, float n = 0f, string txt = "") { if (J.Partida != null) J.Partida.Mensaje(tipo, a, n, txt); }
        /// <summary>Al llegar al lobby: quién soy, qué traigo y con quién jugué la última vez.</summary>
        void Presentar(IPartida p, EstadoRun r)
        {
            JugadorRun yo = Jugador(p.MiSlot); if (!p.Conectada || yo == null) return; presentado = true; Perfil q = Perfil.Yo; Mandar("perfil", q.MascaraHuevos, Mathf.Min(24, q.D.Salidas.Count), string.Join(",", q.D.Buenos.ToArray())); Mandar("recuerdo", 0, 0f, q.RecuerdoParaLaSala); MandarBolsillos();
            string f = Fichas.Jugable(q.D.Ficha) != null ? q.D.Ficha : J.Opciones.Ficha; if (f == yo.Ficha || Fichas.Jugable(f) == null || yo.MonitoId != 0) return; foreach (JugadorRun j in r.Jugadores) if (j.Slot != yo.Slot && j.Ficha == f && !j.EsBot) return; Mandar("elegir", 0, 0f, f);          // si otro llegó antes, no se lo peleo sin querer
        }
        internal void Elegir(string f) { Mandar("elegir", 0, 0f, f); Perfil.Yo.Elegir(f); J.Opciones.Ficha = f; J.Opciones.Guardar(); }
        internal void Caer() { Mandar("caer"); tNegro = 1.5f; KitHub.Alfa(negro, 0f); KitHub.Ver(negro, true); }
        internal void MandarBolsillos() { Mandar("bolsillos", 0, 0f, string.Join(",", Perfil.Yo.D.Bolsillos)); }
        internal void Equipar(string id) { Perfil.Yo.Equipar(id); Mandar("recuerdo", 0, 0f, Perfil.Yo.RecuerdoParaLaSala); }
        internal void AbrirCasilleros() { casilleros.Abrir(); KitHub.Suena("abrir"); }
        internal void CerrarCasilleros() { casilleros.Cerrar(); KitHub.Suena("cerrar"); }
        /// <summary>Cierra lo que se abre con E. La de elegir antes de caer no se cierra: ahí hay que caer.</summary>
        internal void CerrarPantallas() { bool algo = casilleros.Abierta || muro.Abierta || vip.Abierta; casilleros.Cerrar(); muro.Cerrar(); vip.Cerrar(); if (elegir.Abierta && elegir.Guardarropia) { elegir.Cerrar(); elegir.Guardarropia = false; algo = true; } if (algo) KitHub.Suena("cerrar"); }
        internal void SalirAlMenu() { J.CerrarPartida(); }
        internal void Decir(string s) { KitHub.Poner(aviso, s); KitHub.Ver(cajaAviso, true); tAviso = 2.6f; KitHub.Suena("fallo"); }
        void Tapar(bool si) { if (si == tapado) return; tapado = si; if (AlTapar != null) AlTapar(si); }

        static bool Bajo(Key k) { Keyboard t = Keyboard.current; return t != null && t[k].wasPressedThisFrame; }
        static bool Tecleando { get { return Escribiendo != null && Escribiendo(); } }
        void Teclas()
        {
            if (fase != Fase.Lobby || Tecleando || J.Partida == null) return; if (Bajo(Key.Escape)) { if (casilleros.Abierta) CerrarCasilleros(); else CerrarPantallas(); return; }
            if (elegir.Abierta && !casilleros.Abierta && !charla.Abierta && (Bajo(Key.Enter) || Bajo(Key.NumpadEnter))) { elegir.Aceptar(); return; }
            if (previa.Abierta && !Ocupa && !J.EnPausa && Bajo(Key.L)) { JugadorRun yo = Jugador(MiSlot); if (yo != null) { Mandar("listo", yo.Listo ? 0 : 1); KitHub.Suena(yo.Listo ? "cerrar" : "acierto"); } }
        }

        // ---------- datos ----------
        internal JugadorRun Jugador(int slot) { EstadoRun r = Run; if (r == null || slot < 0) return null; for (int i = 0; i < r.Jugadores.Count; i++) if (r.Jugadores[i].Slot == slot) return r.Jugadores[i]; return null; }
        internal string NombreDe(int slot) { JugadorRun j = Jugador(slot); return j != null && j.Nombre != "" ? j.Nombre : "Curado " + (slot + 1); }
        /// <summary>Punto del mundo a unidades del panel; false si queda detrás.</summary>
        internal bool APantalla(Vector3 m, out Vector2 p) { Camera c = J.Camara; p = Vector2.zero; if (c == null) return false; Vector3 v = c.WorldToViewportPoint(m); float w = capa.layout.width, h = capa.layout.height; p = new Vector2(v.x * w, (1f - v.y) * h); return v.z > 0.05f; }
        internal string DondeVive(FichaJugable f, out bool sin, out bool lejos)
        {
            CasaAmigo c = Mundo != null ? Mundo.BuscarCasa(f.Id) : null; string s = c != null && c.Calle != "" ? c.Calle : f.CasaCalle; bool nadie = s == "" || s.IndexOf("por confirmar", StringComparison.OrdinalIgnoreCase) >= 0; sin = c == null; lejos = c != null && (c.Lejos || c.Afuera); return !nadie ? s : sin ? "Sin casa fija: duerme donde un amigo" : "No quiso decir la dirección, pero está en el mapa";
        }

        // ---------- dónde amaneció cada uno ----------
        AmanecioHub De(int id)
        {
            AmanecioHub a; if (porId.TryGetValue(id, out a)) return a; EntidadVista e = J.Partida != null ? J.Partida.Buscar(id) : null; if (e == null || e.Clase != Clase.Monito || e.Es(Marca.Fantasma) || e.Modelo < 0 || e.Modelo >= Fichas.Jugables.Count || fase == Fase.Lobby) return null; a = new AmanecioHub { Id = id, Ficha = Fichas.Jugables[e.Modelo], Slot = e.Slot }; porId[id] = a; Amanecidos.Add(a); return a;
        }
        void Anotar(IPartida p, EstadoRun r)
        {
            if (p.Entidades != null) foreach (EntidadVista e in p.Entidades) if (e.Clase == Clase.Monito) { AmanecioHub a = De(e.Id); if (a != null && e.Slot >= 0) a.Slot = e.Slot; } if (p.Yo != null && p.Yo.Paradas > Paradas) Paradas = p.Yo.Paradas;
            foreach (JugadorRun j in r.Jugadores) { AmanecioHub a = null; foreach (AmanecioHub x in Amanecidos) if (x.Slot == j.Slot || x.Ficha.Id == j.Ficha) a = x; if (a == null) { FichaJugable f = Fichas.Jugable(j.Ficha); if (f == null || fase != Fase.Final) continue; a = new AmanecioHub { Id = -1 - j.Slot, Ficha = f }; Amanecidos.Add(a); } a.Slot = j.Slot; if (j.Donde != "") { a.Donde = j.Donde; a.Termino = true; } }
        }
        void Ordenar(IPartida p, EstadoRun r)
        {
            foreach (AmanecioHub a in Amanecidos) a.Final = a.Slot >= 0 && a.Slot == MiSlot && Perfil.Yo.Ultimo != "" ? Finales.Buscar(Perfil.Yo.Ultimo) : a.Termino && p.Mundo != null ? Finales.De(a.Donde, a.Ficha.Id, p.Mundo) : null;
            Amanecidos.Sort((a, b) => { int x = a.Slot == MiSlot ? -1 : a.Slot >= 0 ? a.Slot : 100, y = b.Slot == MiSlot ? -1 : b.Slot >= 0 ? b.Slot : 100; return x != y ? x.CompareTo(y) : string.CompareOrdinal(a.Ficha.Nombre, b.Ficha.Nombre); });
        }
        /// <summary>"amaneció donde Abdo".</summary>
        internal string Contar(AmanecioHub a)
        {
            if (!a.Termino) return "siguió caminando y nadie sabe"; string t = Cosas.Tipo(a.Donde), x = Cosas.De(a.Donde); if (a.Final != null && a.Final.Id == "cana_mortal") return "se durmió con el sol en la cara"; switch (t)
            {
                case "casa": { CasaAmigo c = Mundo != null ? Mundo.BuscarCasa(x) : null; string id = a.Final != null ? a.Final.Id : ""; if (id == "mi_casa") return "en su cama, con sus llaves"; if (id == "mi_casa_lejos") return "en su cama, y eso que vive lejos"; FichaJugable d = Fichas.Jugable(x) ?? (c != null ? Fichas.Jugable(c.Apodo) : null); return "donde " + (d != null ? d.Nombre : KitHub.Primera(c != null ? c.Apodo : x)); }
                case "mina": return "donde una mina"; case "after": return "en el after"; case "vieja": return "en el sofá de la Tía Pocha, con desayuno"; case "preso": return "en cana"; case "mapocho": return "río abajo, por el Mapocho"; case "banca": return "en una banca";
                case "noqueado": return a.Causa != "" ? "noqueado: " + a.Causa : "noqueado en la calle"; case "lugar": { Lugar l = Mundo != null ? Mundo.BuscarLugar(x) : null; return "en " + (l != null ? l.Nombre : KitHub.Primera(x.Replace('_', ' '))); } default: return "en la vía pública";
            }
        }
    }
}
