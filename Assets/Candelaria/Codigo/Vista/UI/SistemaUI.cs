using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Lo último que se supo de un amigo, aunque ya no esté cerca.</summary>
    public sealed class Recuerdo { public int Id, Modelo, Slot = -1; public V3 Pos; public float Vida01 = 1f, TVisto, TCaido; public Estado Pose; public Marca Marcas; public bool Cerca, Llego; public FichaJugable Ficha; public string Donde = "", Causa = "";
        public bool Vivo { get { return Pose != Estado.Muerto; } }
        /// <summary>En el suelo pero todavía se le puede parar o despertar.</summary>
        public bool Pide { get { return !Llego && (Pose == Estado.Caido || Pose == Estado.Durmiendo); } }
        public float TotalCaido { get { return Pose == Estado.Durmiendo ? Reglas.TiempoDespertar : Reglas.TiempoCaido; } }
    }

    /// <summary>Una marca que se ve en la brújula y en el mapa del celular.</summary>
    public sealed class Punto { public string Clave = "", Nombre = "", Icono = "pin"; public V3 Pos; public Tinta C = new Tinta(253, 180, 58); /// <summary>Segundos que le quedan; negativo = no se borra sola.</summary>
        public float Queda = -1f; }

    /// <summary>Una capa de la interfaz. SistemaUI las crea una vez y las llama en orden.</summary>
    public abstract class Pantalla
    {
        protected SistemaUI U; protected Juego J { get { return U.Juego; } } public VisualElement Raiz; public bool Abierta { get; private set; }
        internal void Conectar(SistemaUI u) { U = u; Raiz = Ui.Caja("capa"); Raiz.name = GetType().Name; Armar(); Ui.Ver(Raiz, false); }
        protected abstract void Armar();
        public void Abrir() { if (Abierta) return; Abierta = true; Ui.Ver(Raiz, true); AlAbrir(); }
        public void Cerrar() { if (!Abierta) return; Abierta = false; Ui.Ver(Raiz, false); AlCerrar(); }
        protected virtual void AlAbrir() { }
        protected virtual void AlCerrar() { }
        public virtual void Cuadro(float dt) { }
        public virtual void AlEvento(in Evento e) { }
        /// <summary>Libera el mouse y detiene al monito mientras esté abierta.</summary>
        public virtual bool Ocupa { get { return false; } }
    }

    /// <summary>
    /// Toda la interfaz, con UI Toolkit armado por código. No decide nada: lee J.Partida y manda mensajes.
    /// Lo que viene de otros módulos (modelos 3D, items, tablas, sonidos) se conecta en EnchufesUI. Todo es opcional: lo que falte tiene respaldo aquí.
    /// </summary>
    public sealed class SistemaUI : Sistema
    {
        public static SistemaUI Yo { get; private set; }

        // ---------- lo que conecta el integrador (todo opcional) ----------
        /// <summary>Id de entidad → punto del mundo justo encima de su cabeza. Sin esto se usa Pos + 2.1 m.</summary>
        public Func<int, Vector3?> CabezaDe;
        /// <summary>Qué vende una tienda (Evento.Tienda.Txt). Sin esto se usa la carta de Textos.</summary>
        public Func<string, List<FichaItem>> CartaDe;
        /// <summary>Casa → id o nombre de su barrio (CasaAmigo.Barrio en la rama del mapa). Se muestra cuando la calle dice "por confirmar".</summary>
        public Func<CasaAmigo, string> BarrioDe;
        /// <summary>Nombre, descripción e ícono de un item. Si devuelve null se usa la tabla de Textos.</summary>
        public Func<string, FichaItem?> ItemDe;
        /// <summary>Id de ficha → { nombre, descripción } de su mini poder (tabla MiniPoderes). Sin esto no se muestra.</summary>
        public Func<string, string[]> MiniPoderDe;
        /// <summary>Id de recuerdo → { nombre, qué hace } (tabla Recuerdos). Sin esto se muestra el id.</summary>
        public Func<string, string[]> RecuerdoDe;
        /// <summary>El lobby se juega adentro de la disco (SistemaHub): en vez de la pantalla completa se ve el HUD y un letrero con el código. AbrirGuardarropia muestra la grilla de amigos.</summary>
        public bool HubJugable;
        /// <summary>Con el hub, otro sistema muestra la pantalla de elegir antes de caer. En false la muestra la interfaz (mientras Yo.MonitoId sea 0) y manda "caer".</summary>
        public bool ElegirAjeno;
        /// <summary>true si otro sistema (SistemaMinis) dibuja ese minijuego. "reja" siempre es de aquí.</summary>
        public Func<string, bool> MiniAjeno;
        /// <summary>Se llama al cambiar cualquier opción. Sin esto solo se aplica pantalla completa y volumen general.</summary>
        public Action<Opciones> AplicarOpciones;
        /// <summary>Otro sistema (SistemaSalida) hace la salida: no se muestra la intro de la interfaz.</summary>
        public bool IntroAjena;
        /// <summary>Marcas de la brújula y del mapa. Las de los jugadores (evento Punto) entran solas; cualquiera puede agregar las suyas con PonerPunto.</summary>
        public readonly List<Punto> Puntos = new List<Punto>();
        /// <summary>Hay algo en 3D detrás del menú aunque no esté SistemaPortada: se quita el fondo liso.</summary>
        public bool MenuTransparente;
        /// <summary>Id de ficha (amigo o personaje) y capa → un modelo 3D suelto, o null si no se puede. Con esto las caras de la interfaz son fotos del monito de verdad; sin esto se dibujan.</summary>
        public Func<string, int, Modelo3D> ModeloDe;
        /// <summary>Capa de Unity reservada para el estudio de fotos: la cámara de juego no la debe mirar.</summary>
        public const int CapaFotos = 31;
        /// <summary>Otro sistema tiene una pantalla abierta: no se leen atajos.</summary>
        public Func<bool> OtroOcupa;
        /// <summary>Capa vacía sobre el HUD para que otros sistemas agreguen lo suyo (minijuegos).</summary>
        public VisualElement CapaAjena { get; private set; }

        // ---------- para las pantallas ----------
        internal Juego Juego { get { return J; } }
        internal IPartida P { get { return J.Partida; } }
        internal EstadoRun Run { get { return J.Partida != null ? J.Partida.Run : null; } }
        internal EstadoPropio Mio { get { return J.Partida != null ? J.Partida.Yo : null; } }
        internal float Tiempo { get; private set; }
        internal float Ancho = 1600f, Alto = 900f;
        /// <summary>Se ve el pueblo o la disco en 3D detrás de los menús.</summary>
        internal bool Hay3D { get { return MenuTransparente || SistemaPortada.Yo != null && SistemaPortada.Yo.Activa || P != null && fase == Fase.Lobby && HubJugable; } }
        internal readonly Dictionary<int, Recuerdo> Gente = new Dictionary<int, Recuerdo>(); internal readonly List<Recuerdo> Orden = new List<Recuerdo>();
        internal Hud Hud; internal Etiquetas Etiquetas; internal Chat Chat; internal Celular Celular; internal Tienda Tienda; internal Rueda Rueda; internal Mini Mini; internal Menu Menu; internal Lobby Lobby; internal Intro Intro; internal Final Final; internal Pausa Pausa; internal Cine Cine; internal Caido Caido; internal Toasts Toasts; internal Fotos Fotos; internal Papelito Papelito;
        readonly List<Pantalla> pantallas = new List<Pantalla>(); PanelSettings ajustes; UIDocument doc; VisualElement raiz; int pantallaAlto; Fase fase = (Fase)255; int focoEn = -1; float suelta; VisualElement focoA;

        protected override void Crear()
        {
            Yo = this; Campo.Olvidar(); Lienzo.ElegirEspacio(); Fotos = new Fotos(this); if (J.Camara != null) J.Camara.cullingMask &= ~(1 << CapaFotos); ajustes = Ajustes(); GameObject g = new GameObject("Interfaz"); UnityEngine.Object.DontDestroyOnLoad(g); doc = g.AddComponent<UIDocument>(); doc.panelSettings = ajustes;
            VisualElement r = doc.rootVisualElement; if (r == null) { Debug.LogError("UI Toolkit no entregó la raíz"); return; }
            r.style.position = Position.Absolute; r.style.left = 0f; r.style.top = 0f; r.style.right = 0f; r.style.bottom = 0f; r.pickingMode = PickingMode.Ignore;
            raiz = Ui.Caja("raiz"); r.Add(raiz); StyleSheet uss = Resources.Load<StyleSheet>("UI/Estilos"); if (uss != null) raiz.styleSheets.Add(uss); else Debug.LogWarning("Falta Resources/UI/Estilos.uss");
            Font f = Resources.Load<Font>("UI/CandeTexto"); if (f != null) raiz.style.unityFontDefinition = FontDefinition.FromFont(f); titulo = Resources.Load<Font>("UI/CandeTitulo");
            Hud = Poner(new Hud()); Etiquetas = Poner(new Etiquetas()); raiz.Insert(0, Etiquetas.Raiz); Caido = Poner(new Caido()); Papelito = Poner(new Papelito()); CapaAjena = Ui.Caja("capa"); raiz.Add(CapaAjena); Mini = Poner(new Mini()); Chat = Poner(new Chat()); Tienda = Poner(new Tienda()); Celular = Poner(new Celular()); Rueda = Poner(new Rueda());
            Intro = Poner(new Intro()); Lobby = Poner(new Lobby()); Final = Poner(new Final()); Menu = Poner(new Menu()); Cine = Poner(new Cine()); Pausa = Poner(new Pausa()); Toasts = Poner(new Toasts());
            Titulos(raiz); Toasts.Abrir(); Cine.Abrir(); Papelito.Abrir(); Menu.Abrir(); Opcion();
        }
        T Poner<T>(T p) where T : Pantalla { p.Conectar(this); pantallas.Add(p); raiz.Add(p.Raiz); return p; }

        Font titulo;
        /// <summary>Le pone la letra gorda a todo lo que tenga la clase "tt". Hay que llamarlo sobre lo que se arme después.</summary>
        internal void Titulos(VisualElement v) { if (titulo == null) return; if (v.ClassListContains("tt")) v.style.unityFontDefinition = FontDefinition.FromFont(titulo); int n = v.childCount; for (int i = 0; i < n; i++) Titulos(v[i]); }

        static PanelSettings Ajustes()
        {
            // el asset va en Resources para que la compilación no bote los shaders de UI Toolkit, que solo se referencian desde ahí
            PanelSettings a = Resources.Load<PanelSettings>("UI/Panel"), p = a != null ? UnityEngine.Object.Instantiate(a) : ScriptableObject.CreateInstance<PanelSettings>(); p.name = "Panel de Candelaria";
            ThemeStyleSheet t = Resources.Load<ThemeStyleSheet>("UI/Tema"); if (t != null) p.themeStyleSheet = t;
            p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1600, 900); p.screenMatchMode = PanelScreenMatchMode.Expand; p.sortingOrder = 10f; return p;
        }

        // ---------- ciclo ----------
        public override void PartidaNueva(IPartida p) { fase = (Fase)255; Gente.Clear(); Orden.Clear(); prestadaDe = casaDe = null; Menu.Cerrar(); Pausa.Cerrar(); J.EnPausa = false; Chat.Vaciar(); Celular.Vaciar(); Final.Vaciar(); Caido.Vaciar(); if (P != null && P.Run != null) CambiarA(P.Run.Fase); }
        public override void PartidaCerrada() { Papelito.Quitar(); foreach (Pantalla p in pantallas) if (p != Toasts && p != Cine && p != Papelito) p.Cerrar(); Mini.Olvidar(); Cine.Limpiar(); Menu.Abrir(); fase = (Fase)255; Gente.Clear(); Orden.Clear(); }
        public override void FaseNueva(Fase f) { CambiarA(f); }
        void CambiarA(Fase f)
        {
            if (f == fase || raiz == null) return; fase = f; SoltarFoco(); Papelito.Quitar(); Tienda.Cerrar(); Rueda.Cerrar(); Celular.Cerrar(); Mini.Olvidar(); Caido.Cerrar(); if (f != Fase.Run) Pausa.Cerrar();
            bool hub = f == Fase.Lobby && HubJugable; Lobby.Compacto = hub; if (f == Fase.Lobby) { Hud.Olvidar(); Lobby.Abrir(); } else Lobby.Cerrar(); if (f == Fase.Intro) { Puntos.Clear(); Gente.Clear(); Orden.Clear(); Celular.NocheNueva(); Final.Vaciar(); if (!IntroAjena) Intro.Abrir(); } else Intro.Cerrar(); if (f == Fase.Run || hub) { Hud.Cerrar(); Hud.Previa = hub; Hud.Abrir(); Etiquetas.Abrir(); Caido.Vaciar(); if (!hub) Caido.Abrir(); } else { Hud.Cerrar(); Etiquetas.Cerrar(); } if (f == Fase.Final) Final.Abrir(); else Final.Cerrar();
            if (f == Fase.Run || hub) Chat.Abrir(); else Chat.Cerrar();
        }
        public override void AlEvento(in Evento e)
        {
            if (raiz == null) return; Recuerdo r;
            switch (e.Tipo)
            {
                case TipoEvento.Caido: if (Gente.TryGetValue(e.A, out r)) { r.Pose = Estado.Caido; r.TCaido = Reglas.TiempoCaido; r.Pos = e.Pos; } break;
                case TipoEvento.Revivido: if (Gente.TryGetValue(e.A, out r)) { r.Pose = Estado.DePie; r.TCaido = 0f; r.Llego = false; r.Donde = r.Causa = ""; } break;
                case TipoEvento.Muerto: if (Gente.TryGetValue(e.A, out r)) { r.Pose = Estado.Muerto; r.Causa = e.Txt ?? ""; } break;
                case TipoEvento.Dormido: if (Gente.TryGetValue(e.A, out r)) { if (e.N < 1.5f) { r.Pose = Estado.Durmiendo; r.TCaido = Reglas.TiempoDespertar; r.Pos = e.Pos; } else { r.Llego = true; r.Donde = e.Txt ?? ""; r.TCaido = 0f; } } break;
            }
            if (e.Tipo == TipoEvento.Punto) AlPunto(e); for (int i = 0; i < pantallas.Count; i++) pantallas[i].AlEvento(e);
        }

        public override void Cuadro(float dt)
        {
            if (raiz == null) return; Tiempo += dt; Medir(); Recordar(dt); Fotos.Cuadro(dt);
            if (focoEn > 0 && --focoEn == 0 && focoA != null) { focoA.Focus(); focoA = null; }
            for (int i = Puntos.Count - 1; i >= 0; i--) if (Puntos[i].Queda >= 0f) { Puntos[i].Queda -= dt; if (Puntos[i].Queda < 0f) Puntos.RemoveAt(i); }
            Atajos(); for (int i = 0; i < pantallas.Count; i++) if (pantallas[i].Abierta) pantallas[i].Cuadro(dt);
            bool o = P == null || fase == Fase.Lobby && !HubJugable || fase == Fase.Final || Campo.Escribiendo || OtroOcupa != null && OtroOcupa(); for (int i = 0; i < pantallas.Count && !o; i++) o = pantallas[i].Abierta && pantallas[i].Ocupa;
            if (!o && Mio != null && Mio.Mini != "") o = true;
            if (o) suelta = 0.6f; else if (suelta > 0f) { suelta -= dt; Mouse m = Mouse.current; if (Apretada(Key.E) || Apretada(Key.Space) || Apretada(Key.Enter) || m != null && m.leftButton.isPressed) o = true; else suelta = 0f; }        // que el mismo botón que cerró no vuelva a abrir ni pegue un empujón
            J.Ocupado = o; J.EnPausa = Pausa.Abierta && P != null;
        }
        public override void CuadroTarde(float dt) { if (raiz == null) return; if (Etiquetas.Abierta) Etiquetas.Ubicar(dt); if (Hud.Abierta) Hud.Ubicar(dt); }
        void Medir()
        {
            float w = raiz.layout.width, h = raiz.layout.height; if (w > 1f && h > 1f) { Ancho = w; Alto = h; }
            if (Screen.height != pantallaAlto) { pantallaAlto = Screen.height; Lienzo.Pluma = Mathf.Clamp(900f / Mathf.Max(200f, Mathf.Min(Screen.height, Screen.width * 9f / 16f)), 0.25f, 3f); }
        }
        void Recordar(float dt)
        {
            if (P == null) return; for (int i = 0; i < Orden.Count; i++) { Recuerdo r = Orden[i]; r.Cerca = false; if (r.TCaido > 0f) r.TCaido = Mathf.Max(0f, r.TCaido - dt); }
            IList<EntidadVista> l = P.Entidades; if (l == null) return;
            for (int i = 0; i < l.Count; i++)
            {
                EntidadVista e = l[i]; if (e == null || e.Clase != Clase.Monito || e.Es(Marca.Fantasma)) continue; Recuerdo r;
                if (!Gente.TryGetValue(e.Id, out r)) { r = new Recuerdo { Id = e.Id }; Gente[e.Id] = r; Orden.Add(r); }
                if (r.Modelo != e.Modelo || r.Ficha == null) { r.Modelo = e.Modelo; r.Ficha = FichaDe(e.Modelo); }
                bool cae = e.Pose == Estado.Caido || e.Pose == Estado.Durmiendo; if (cae && r.Pose != e.Pose && r.TCaido <= 0f && !r.Llego) r.TCaido = e.Pose == Estado.Caido ? Reglas.TiempoCaido : Reglas.TiempoDespertar; if (!cae) r.TCaido = 0f;
                if (e.Slot >= 0) r.Slot = e.Slot; else if (r.Slot >= 0) { JugadorRun d = Jugador(r.Slot); if (d == null || r.Ficha == null || d.Ficha != r.Ficha.Id) r.Slot = -1; }        // el cuerpo dormido sigue siendo de su jugador
                r.Pos = e.Pos; r.Vida01 = e.Vida01; r.Pose = e.Pose; r.Marcas = e.Marcas; r.TVisto = Tiempo; r.Cerca = true;
            }
            if (Run != null) for (int k = 0; k < Run.Jugadores.Count; k++) { JugadorRun j = Run.Jugadores[k]; if (!j.Llego) continue; for (int i = 0; i < Orden.Count; i++) if (Orden[i].Slot == j.Slot) { Orden[i].Llego = true; if (j.Donde != "") Orden[i].Donde = j.Donde; } }
        }

        // ---------- teclado ----------
        internal static bool Bajo(Key k) { Keyboard t = Keyboard.current; return t != null && t[k].wasPressedThisFrame; }
        internal static bool Apretada(Key k) { Keyboard t = Keyboard.current; return t != null && t[k].isPressed; }
        internal static bool Entrar { get { return Bajo(Key.Enter) || Bajo(Key.NumpadEnter); } }
        internal static bool Clic { get { Mouse m = Mouse.current; return m != null && m.leftButton.wasPressedThisFrame; } }
        internal static int Numero() { for (int i = 0; i < 9; i++) if (Bajo(Key.Digit1 + i)) return i + 1; return 0; }
        void Atajos()
        {
            if (Bajo(Key.Escape)) { Escapar(); return; }
            if (Campo.Escribiendo) return; if (OtroOcupa != null && OtroOcupa()) return; bool run = P != null && (fase == Fase.Run || fase == Fase.Lobby && HubJugable && !Lobby.Ocupa_), mini = Mini.Abierta || Mio != null && Mio.Mini != "" && Mio.Mini != "reja";
            if (!run || Pausa.Abierta) return;
            if (Bajo(Key.Tab) && !mini && !Tienda.Abierta) AlCelular();
            else if (Bajo(Key.M) && !mini && !Tienda.Abierta) { Rueda.Cerrar(); Celular.Tecla("mapa"); }
            else if ((Entrar || Bajo(Key.T)) && !Tienda.Abierta && !Mini.Abierta && !Celular.Abierta) Chat.Escribir();
            else if (Bajo(Key.C) && !mini && !Tienda.Abierta && !Celular.Abierta) Rueda.Tecla(false);
            else if (Bajo(Key.H) && !Celular.Abierta && !Tienda.Abierta && !mini && Mio != null) Mandar("guardar", Mio.Casilla >= Reglas.Bolsillos ? Mio.Casilla : Reglas.ManoDer);
            else if (Bajo(Key.P) && !Celular.Abierta && !Tienda.Abierta && !mini) PasarPlata();
            else if (Bajo(Key.B) && !mini && !Tienda.Abierta && !Celular.Abierta) Rueda.Tecla(true);
        }
        void AlCelular() { Rueda.Cerrar(); if (Celular.Abierta) Celular.Cerrar(); else Celular.Abrir(); }
        /// <summary>Lo que piden los botones del mando: "pausa" es Esc y "celular" es Tab.</summary>
        public void Pedir(string que)
        {
            if (raiz == null || Campo.Escribiendo) return; if (que == "pausa") { Escapar(); return; } if (que != "celular" || OtroOcupa != null && OtroOcupa()) return;
            if (P != null && (fase == Fase.Run || fase == Fase.Lobby && HubJugable && !Lobby.Ocupa_) && !Pausa.Abierta && !Tienda.Abierta && !Mini.Abierta && (Mio == null || Mio.Mini == "")) AlCelular();
        }
        void Escapar()
        {
            if (Pausa.Abierta) { Pausa.Atras(); return; } if (P == null) { Menu.Atras(); return; }
            if (Lobby.Ocupa_ && !Lobby.SinCuerpo) { Lobby.VerGrilla(false); return; } if (Mini.Abierta) { Mini.SoltarSolo(); return; } if (Chat.Escribiendo) { Chat.Dejar(); return; } if (Rueda.Abierta) { Rueda.Cerrar(); return; } if (Tienda.Abierta) { Tienda.Cerrar(); return; } if (Celular.Abierta) { Celular.Atras(); return; }
            if (Campo.Escribiendo) { SoltarFoco(); return; } if (OtroOcupa != null && OtroOcupa()) return; Pausa.Abrir();
        }

        /// <summary>Una luca al amigo que esté al lado.</summary>
        void PasarPlata()
        {
            EntidadVista yo = P.Mia; if (yo == null || Mio == null || Mio.Plata <= 0) return; EntidadVista a = null; float md = 3.5f; IList<EntidadVista> l = P.Entidades; for (int i = 0; i < l.Count; i++) if (l[i].Clase == Clase.Monito && !l[i].EsMia && !l[i].Es(Marca.Fantasma)) { float d = V3.Dist(l[i].Pos, yo.Pos); if (d < md) { md = d; a = l[i]; } }
            if (a != null) Mandar("pasar_plata", a.Id, 1f); else Toasts.Poner("No hay nadie al lado para pasarle plata", 0);
        }
        /// <summary>Abre la grilla de amigos encima del hub.</summary>
        public void AbrirGuardarropia() { if (P != null && fase == Fase.Lobby) Lobby.VerGrilla(true); }
        public void CerrarGuardarropia() { Lobby.VerGrilla(false); }
        /// <summary>Pone o mueve una marca. La clave la identifica; segundos negativo = hasta que se quite.</summary>
        public Punto PonerPunto(string clave, string nombre, V3 pos, string icono, Tinta color, float segundos = -1f)
        { Punto p = Puntos.Find(x => x.Clave == clave); if (p == null) { p = new Punto { Clave = clave }; Puntos.Add(p); } p.Nombre = nombre ?? ""; p.Pos = pos; p.Icono = icono; p.C = color; p.Queda = segundos; return p; }
        public void QuitarPunto(string clave) { Puntos.RemoveAll(x => x.Clave == clave); }
        /// <summary>Evento Punto: A = slot, 100 + id del monito (amigo de la máquina) o -1 (el plan). B = 1 puesta, 0 borrada; 2 "voy", 3 "paso" y 4 "sugerencia" son de SistemaPlan. Txt = texto, "lugar:id" o "casa:apodo". N = segundos, 0 = no vence.</summary>
        void AlPunto(in Evento e)
        {
            string k = e.A < 0 ? "plan" : "slot" + e.A; if (e.B == 0) { QuitarPunto(k); return; } if (e.B != 1) return; JugadorRun j = e.A < 100 ? Jugador(e.A) : null; Recuerdo r; FichaJugable f = j != null && J.Fichas != null ? J.Fichas.Jugable(j.Ficha) : e.A >= 100 && Gente.TryGetValue(e.A - 100, out r) ? r.Ficha : null; IMundo m = P != null ? P.Mundo : null;
            string txt = e.Txt ?? "", t = Cosas.Tipo(txt), x = Cosas.De(txt), ic = "pin"; Lugar l = null; CasaAmigo c = null; if (m != null) { if (t == "lugar") l = m.BuscarLugar(x); else if (t == "casa") c = m.BuscarCasa(x); else { float md = 30f; foreach (Lugar q in m.Lugares) { float d = V2.Dist(q.Entrada, e.Pos.XZ); if (d < md) { md = d; l = q; } } foreach (CasaAmigo q in m.Casas) { float d = V2.Dist(q.Reja, e.Pos.XZ); if (d < md) { md = d; c = q; l = null; } } } }
            if (l != null) { ic = Iconos.DeLugar(l); if (t == "lugar") txt = l.Nombre; } else if (c != null) { ic = "casa"; if (t == "casa") txt = NombreCasa(c); } PonerPunto(k, txt, e.Pos, ic, f != null ? Chat.Legible(Tinta.Hex(f.ColorPelaje)) : new Tinta(126, 230, 140), e.N > 0f ? e.N : -1f); if (e.A >= 0) Ui.Sonar("mensaje");
        }

        // ---------- ayudas ----------
        internal void Mandar(string tipo, int a = 0, float n = 0f, string txt = "") { if (P != null) P.Mensaje(tipo, a, n, txt); }
        /// <summary>El foco se pide un par de cuadros después: recién ahí el elemento ya se ve.</summary>
        internal void Foco(VisualElement v) { focoA = v; focoEn = 2; }
        internal void SoltarFoco() { focoA = null; Campo.Soltar(); if (raiz != null && raiz.panel != null && raiz.focusController != null) { Focusable f = raiz.focusController.focusedElement; if (f != null) f.Blur(); } }
        internal FichaJugable FichaDe(int modelo) { Catalogo c = J.Fichas; return c != null && modelo >= 0 && modelo < c.Jugables.Count ? c.Jugables[modelo] : null; }
        readonly Dictionary<string, FichaJugable> caras = new Dictionary<string, FichaJugable>();
        /// <summary>Un personaje del pueblo con los datos que necesita Retrato.</summary>
        internal FichaJugable CaraNpc(FichaNpc n)
        {
            FichaJugable f; if (n == null) return null; if (caras.TryGetValue(n.Id, out f)) return f; f = new FichaJugable { Id = n.Id, Nombre = n.Nombre, ColorPelaje = n.ColorPelaje, ColorSecundario = n.ColorSecundario, Accesorio = n.Accesorio, Pelo = n.Clase == "mina" || n.Clase == "jefa" ? "largo" : "corto" }; caras[n.Id] = f; return f;
        }
        internal FichaNpc NpcDe(int modelo) { Catalogo c = J.Fichas; return c != null && modelo >= 0 && modelo < c.Npcs.Count ? c.Npcs[modelo] : null; }
        internal FichaJugable MiFicha { get { EntidadVista m = P != null ? P.Mia : null; if (m != null) return FichaDe(m.Modelo); JugadorRun j = Jugador(P != null ? P.MiSlot : -1); return J.Fichas != null ? J.Fichas.Jugable(j != null ? j.Ficha : J.Opciones.Ficha) : null; } }
        internal JugadorRun Jugador(int slot) { EstadoRun r = Run; if (r == null) return null; for (int i = 0; i < r.Jugadores.Count; i++) if (r.Jugadores[i].Slot == slot) return r.Jugadores[i]; return null; }
        internal string NombreSlot(int slot) { JugadorRun j = Jugador(slot); return j != null && j.Nombre != "" ? j.Nombre : "Curado " + (slot + 1); }
        internal FichaItem Item(string id)
        {
            string t = Cosas.Tipo(id), d = Cosas.De(id); if (d != "") { FichaItem f = Textos.Item(t); FichaJugable q = J.Fichas != null ? J.Fichas.Jugable(d) : null; f.Id = id; bool mio = q != null && q == MiFicha; if (!mio) { f.Nombre += " de " + (q != null ? q.Nombre : Textos.Primera(d)); if (t == Cosas.Llaves) f.Descripcion = "Abren su reja"; else if (t == Cosas.Billetera) f.Descripcion = "Pagas con su plata"; } return f; }
            if (ItemDe != null) { FichaItem? f = ItemDe(id); if (f.HasValue) return Completar(f.Value); } return Textos.Item(id); }
        /// <summary>Arregla lo que venga de otra tabla: ícono que no existe aquí y lo que quita de sueño.</summary>
        internal static FichaItem Completar(FichaItem f) { string k = Iconos.Clave(f.Id); f.Icono = Iconos.Existe(k) ? k : Iconos.Existe(f.Icono) ? f.Icono : Iconos.DeForma(f.Icono); f.Descripcion = Textos.ConSueno(f.Id, f.Descripcion); return f; }
        /// <summary>Adónde apunta la interfaz: la casa común de la run si hay, la mía, o una prestada si mi amigo no tiene casa en el mapa.</summary>
        internal CasaAmigo Destino { get { EstadoRun r = Run; if (r == null || P.Mundo == null) return null; if (r.CasaDestino >= 0 && r.CasaDestino < P.Mundo.Casas.Count) return P.Mundo.Casas[r.CasaDestino]; FichaJugable f = MiFicha; return CasaDe(f) ?? Prestada(f); } }
        /// <summary>El destino es mi casa (y no la de un amigo que me recibe).</summary>
        internal bool EsMiCasa(CasaAmigo c) { return c != null && c == CasaDe(MiFicha); }
        /// <summary>"Tu casa" o "Donde Lillo".</summary>
        internal string NombreCasa(CasaAmigo c) { return EsMiCasa(c) ? "Tu casa" : "Donde " + NombreDueno(c); }
        FichaJugable prestadaDe; IMundo prestadaEn; CasaAmigo prestada;
        /// <summary>La de su socio si se llega a pie; si no, la más cercana a la disco (pero no a la vuelta) donde se pueda entrar caminando. No cambia mientras se camina.</summary>
        CasaAmigo Prestada(FichaJugable f)
        {
            if (f == null || P == null || P.Mundo == null) return null; if (f == prestadaDe && prestadaEn == P.Mundo) return prestada; prestadaDe = f; prestadaEn = P.Mundo; prestada = null; IMundo m = P.Mundo; CasaAmigo s = J.Fichas != null ? CasaEn(m, J.Fichas.Jugable(f.Socio)) : null;
            if (s != null && !s.Lejos && !s.Afuera) return prestada = s; Lugar d = m.BuscarLugar("candelaria"); V2 de = d != null ? d.Entrada : new V2(0f, 0f); float mejor = 1e9f; foreach (CasaAmigo c in m.Casas) { if (c.Lejos || c.Afuera) continue; float q = V2.Dist(c.Reja, de); if (q < 250f) q += 5000f; if (q < mejor) { mejor = q; prestada = c; } } return prestada ?? (prestada = s);
        }
        FichaJugable casaDe; IMundo casaEn; CasaAmigo casaMia;
        internal CasaAmigo CasaDe(FichaJugable f)
        {
            if (f == null || P == null || P.Mundo == null) return null; if (f == casaDe && casaEn == P.Mundo) return casaMia; casaDe = f; casaEn = P.Mundo; casaMia = CasaEn(P.Mundo, f); return casaMia;
        }
        CasaAmigo CasaEn(IMundo m, FichaJugable f) { if (f == null) return null; CasaAmigo r = m.BuscarCasa(f.Id) ?? m.BuscarCasa(f.Nombre); if (r == null) foreach (CasaAmigo c in m.Casas) if (Dueno(c) == f) return c; return r; }
        /// <summary>Calle de una casa; si dice "por confirmar", su barrio.</summary>
        internal string Direccion(CasaAmigo c) { return Textos.Direccion(c, c != null && BarrioDe != null ? BarrioDe(c) : ""); }
        /// <summary>Dónde vive, para mostrar: calle, barrio, o que no tiene.</summary>
        internal string Vive(FichaJugable f) { CasaAmigo c = CasaDe(f); string s = Direccion(c); if (s == "" && f != null) s = Textos.Calle(f.CasaCalle); return s == "" ? "Sin casa fija: duerme donde un amigo" : s + (c != null && (c.Lejos || c.Afuera) ? " · lejos, solo en Uber" : ""); }
        internal bool Tengo(string tipo) { EstadoPropio y = Mio; if (y == null) return false; for (int i = 0; i < y.Items.Length; i++) if (y.Cantidad[i] > 0 && Cosas.Tipo(y.Items[i]) == tipo) return true; return false; }
        internal bool PuedoDormir { get { EstadoPropio y = Mio; return y != null && (y.Sueno >= Reglas.SuenoMinimo || y.Paradas >= Reglas.ParadasMinimas); } }
        /// <summary>"casa:abdo" → "en la casa de Abdo". calidad: 2 bueno, 1 más o menos, 0 malo.</summary>
        internal string Amanecio(string donde, FichaJugable de, out int calidad, out string icono)
        {
            string t = Cosas.Tipo(donde), x = Cosas.De(donde); calidad = 0; icono = "luna"; switch (t)
            {
                case "casa": { calidad = 2; icono = "casa"; CasaAmigo c = P != null && P.Mundo != null ? P.Mundo.BuscarCasa(x) : null; FichaJugable d = Dueno(c) ?? J.Fichas.Jugable(x); return d != null && d == de ? "amaneció en su casa" : "amaneció donde " + (d != null ? d.Nombre : Textos.Primera(x)); }
                case "mina": calidad = 2; icono = "corazon"; return "amaneció donde una mina"; case "after": calidad = 1; icono = "nota"; return "amaneció en el after"; case "mapocho": icono = "agua"; return "se lo llevó el Mapocho"; case "vieja": icono = "bicho"; return "amaneció en el sofá de la vieja en bata"; case "preso": icono = "reja"; return "amaneció en cana"; case "noqueado": icono = "calavera"; return "noqueado en la calle"; case "banca": icono = "banca"; return "amaneció en una banca";
                case "lugar": { Lugar l = P != null && P.Mundo != null ? P.Mundo.BuscarLugar(x) : null; icono = Iconos.DeLugar(l); return "amaneció en " + (l != null ? l.Nombre : Textos.Primera(x.Replace('_', ' '))); }
                case "": case "calle": icono = "arbol"; return "amaneció en la calle"; default: return "amaneció en " + Textos.Primera((x != "" ? x : t).Replace('_', ' '));
            }
        }
        internal FichaJugable Dueno(CasaAmigo c)
        {
            if (c == null || J.Fichas == null) return null; string a = Textos.Plano(c.Apodo); foreach (FichaJugable f in J.Fichas.Jugables) if (f.Id == a || Textos.Plano(f.Nombre) == a || c.Id == "casa_" + f.Id) return f;
            foreach (FichaJugable f in J.Fichas.Jugables) for (int i = 0; i < f.Apodos.Count; i++) if (Textos.Plano(f.Apodos[i]) == a) return f; return null;
        }
        internal string NombreDueno(CasaAmigo c) { FichaJugable f = Dueno(c); return f != null ? f.Nombre : c != null ? Textos.Primera(c.Apodo) : "alguien"; }
        internal Vector3 Cabeza(int id, V3 pos) { if (CabezaDe != null) { Vector3? v = CabezaDe(id); if (v.HasValue) return v.Value; } return pos.U() + new Vector3(0f, 2.1f, 0f); }
        /// <summary>Punto del mundo a unidades del panel. false si quedó detrás de la cámara.</summary>
        internal bool APantalla(Vector3 m, out Vector2 p)
        {
            Camera c = J.Camara; p = Vector2.zero; if (c == null) return false; Vector3 v = c.WorldToViewportPoint(m); p = new Vector2(v.x * Ancho, (1f - v.y) * Alto); if (v.z > 0.05f) return true;
            p = new Vector2(Ancho - p.x, Alto - p.y); return false;
        }
        internal float RumboCamara { get { Camera c = J.Camara; return c != null ? c.transform.eulerAngles.y * Mathf.Deg2Rad : 0f; } }
        internal void Opcion()
        {
            Opciones o = J.Opciones; o.Guardar(); if (AplicarOpciones != null) { AplicarOpciones(o); return; }
            AudioListener.volume = o.Volumen; if (Screen.fullScreen != o.PantallaCompleta) Screen.fullScreen = o.PantallaCompleta;
        }
    }
}
