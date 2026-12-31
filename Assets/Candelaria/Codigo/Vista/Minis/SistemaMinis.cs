using System;
using System.Collections.Generic;
using Cande.Minijuegos;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Todos los minijuegos menos la reja. La sala abre con el evento Mini ("tipo|título|instrucción|dato"), aquí se juega y se contesta con el mensaje "mini" (A = puntaje, N = resultado o -1 si se arrancó, Txt = tipo). Se cierra con MiniFin.
    /// La lógica está en Logica/, las barras y textos en Dibujo/ (ninguno conoce Unity) y el lugar con sus personajes, en 3D, en Escenario/. Esto lee teclas, sube triángulos y habla con la partida.
    /// Conexiones pasa Sonar al audio y EnchufesUI conecta ActorDe a los monitos y Jugando a la interfaz. Va después de SistemaMonitos.
    /// </summary>
    public sealed class SistemaMinis : Sistema
    {
        /// <summary>Clave de sonido, para que el audio la conecte. Las claves están en Claves.</summary>
        public static event Action<string> Sonar;
        public static SistemaMinis Yo { get; private set; }
        /// <summary>Todo lo que puede salir por Sonar. Las primeras ya existen en CONTRATO.md; desde "mini_abre" son nuevas.</summary>
        public static readonly string[] Claves = { "golpe", "paso", "tropiezo", "risa", "agua", "tomar", "eructo", "comer", "vidrio", "magia", "silbato", "chancleta", "mensaje", "victoria", "campana", "timbre", "barra", "aguja", "pelota",
            "mini_abre", "mini_ya", "mini_cierra", "mini_aviso", "mini_toque", "mini_bien", "mini_mal", "mini_tic", "mini_medias", "mini_gano", "mini_perdio", "pulso", "medio", "latido", "bostezo", "palmada" };
        /// <summary>
        /// Quién presta los monitos 3D: (ficha, padre, capa) => actor, o null si no hay. Con SistemaMonitos: m = CrearMuestra(ficha, padre, capa); Raiz = m.Raiz, Poner = (p, g) => { m.Posicion = p; m.Giro = g; }, Pose = e => m.Pose = e, Bailar = m.Bailar, Gesto = m.Gesto, Quitar = m.Quitar.
        /// Sin esto salen muñecos simples, también en 3D.
        /// </summary>
        public static Func<string, Transform, int, ActorMini> ActorDe;
        /// <summary>Para revisar sin teclado: si no es null, juega él.</summary>
        public static Func<MiniJuego, float, Mando> Piloto;
        /// <summary>false = no se saca la foto del escenario en este cuadro (para revisar rápido).</summary>
        public static bool Fotografiar = true;
        /// <summary>true si ese tipo de Mini es de este sistema.</summary>
        public static bool Dibuja(string tipo) { return Regla.De(tipo) != null; }
        /// <summary>Hay un minijuego abierto y el jugador está metido en él.</summary>
        public bool Jugando { get { return obra != null && obra.Ocupa; } }
        /// <summary>Tipo del que está abierto, o "".</summary>
        public string Abierto { get { return obra != null ? obra.J.Tipo : ""; } }

        const float Ancho = MiniJuego.Ancho, Alto = MiniJuego.Alto; readonly Pincel pincel = new Pincel(); Obra obra; bool eLibre, teniaOcupado;
        GameObject objeto; UIDocument doc; VisualElement velo, mueble, marco; Image foto, foto2; Escenario escenario; readonly LaminaMini[] laminas = new LaminaMini[3];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Limpiar() { Yo = null; Sonar = null; ActorDe = null; Piloto = null; Fotografiar = true; }
        protected override void Crear() { Yo = this; }

        // ---------- panel ----------
        /// <summary>Arma el panel la primera vez que hay partida, para que el primer minijuego no pegue un tirón.</summary>
        public override void PartidaNueva(IPartida p) { Soltar(); Armar(); }
        void Armar()
        {
            if (objeto != null) return; objeto = new GameObject("Minijuegos"); objeto.SetActive(false); objeto.transform.SetParent(J.transform, false); doc = objeto.AddComponent<UIDocument>(); doc.panelSettings = Ajustes(); objeto.SetActive(true);
            VisualElement raiz = doc.rootVisualElement; raiz.pickingMode = PickingMode.Ignore; raiz.style.position = Position.Absolute; raiz.style.left = 0f; raiz.style.top = 0f; raiz.style.right = 0f; raiz.style.bottom = 0f;
            velo = new VisualElement { pickingMode = PickingMode.Ignore }; Llenar(velo); velo.style.backgroundColor = new Color(0.08f, 0.04f, 0.1f, 0.55f); raiz.Add(velo);
            mueble = new VisualElement { pickingMode = PickingMode.Ignore }; IStyle s = mueble.style; s.position = Position.Absolute; s.left = new Length(50f, LengthUnit.Percent); s.top = new Length(50f, LengthUnit.Percent); s.width = Ancho; s.height = Alto; s.marginLeft = -Ancho * 0.5f; s.marginTop = -Alto * 0.5f - 8f; raiz.Add(mueble);
            // el escenario 3D va adentro del marco; la segunda copia es la doble visión de la curadera
            marco = new VisualElement { pickingMode = PickingMode.Ignore }; Llenar(marco); IStyle q = marco.style; q.overflow = Overflow.Hidden; q.borderTopLeftRadius = 34f; q.borderTopRightRadius = 34f; q.borderBottomLeftRadius = 34f; q.borderBottomRightRadius = 34f; q.backgroundColor = new Color(0.10f, 0.05f, 0.12f); mueble.Add(marco); foto = Lamina(marco); foto2 = Lamina(marco);
            Font letra = Resources.Load<Font>("UI/CandeTitulo"); for (int i = 0; i < 3; i++) { laminas[i] = new LaminaMini(pincel.Capas[i], letra, i == 0 ? 34f : 0f); mueble.Add(laminas[i]); } Ver(false);
        }
        static Image Lamina(VisualElement en) { Image i = new Image { pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.StretchToFill }; Llenar(i); en.Add(i); return i; }
        static void Llenar(VisualElement v) { v.style.position = Position.Absolute; v.style.left = 0f; v.style.top = 0f; v.style.right = 0f; v.style.bottom = 0f; }
        static PanelSettings Ajustes()
        {
            // Si existe el panel de la interfaz se copia: trae los shaders, que en un ejecutable no se encuentran solos.
            PanelSettings a = Resources.Load<PanelSettings>("UI/Panel"), p = a != null ? UnityEngine.Object.Instantiate(a) : ScriptableObject.CreateInstance<PanelSettings>(); p.name = "Panel de minijuegos"; ThemeStyleSheet t = Resources.Load<ThemeStyleSheet>("UI/TemaMinis"); if (t != null) p.themeStyleSheet = t; else if (p.themeStyleSheet == null) Debug.LogError("Falta Resources/UI/TemaMinis.tss");
            p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1600, 900); p.screenMatchMode = PanelScreenMatchMode.Expand; p.sortingOrder = 15f; p.clearColor = false; p.clearDepthStencil = true; return p;
        }
        void Ver(bool si) { if (velo == null) return; DisplayStyle d = si ? DisplayStyle.Flex : DisplayStyle.None; velo.style.display = d; mueble.style.display = d; }

        // ---------- lo que manda la sala ----------
        public override void AlEvento(in Evento e)
        {
            switch (e.Tipo)
            {
                case TipoEvento.Mini: if (e.Para < 0 || J.Partida == null || e.Para == J.Partida.MiSlot) Abrir(e); break;
                case TipoEvento.MiniFin: if (obra != null && (string.IsNullOrEmpty(e.Txt) || Primero(e.Txt) == obra.J.Tipo) && (e.Para < 0 || J.Partida == null || e.Para == J.Partida.MiSlot)) obra.Cerrar(e.N, e.A); break;
                case TipoEvento.Golpe: if (Jugando && J.Partida != null && J.Partida.Yo != null && e.B != 0 && e.B == J.Partida.Yo.MonitoId) obra.Empujon(); break;
            }
        }
        static string Primero(string txt) { int i = txt.IndexOf('|'); return i < 0 ? txt : txt.Substring(0, i); }
        void Abrir(in Evento e)
        {
            string tipo = Primero(e.Txt ?? ""); if (!Dibuja(tipo)) return; MiniJuego j = MiniJuego.Leer(e.Txt, e.N, e.B); Armar(); obra = new Obra(j, Vestir, MiFicha()); obra.Sonar = Suena; obra.Practica = e.A == 0; obra.Junto = !obra.Practica && (j.Junto || j.Comparado(EsAmigo)); if (escenario == null) escenario = new Escenario(objeto.transform); escenario.Actores = ActorDe; escenario.Trajes = Vestir; escenario.Montar(Tablado.De(tipo), obra); obra.AlTerminar = (p, r) => { if (J.Partida != null) J.Partida.Mensaje("mini", p, r, tipo); };
            eLibre = false; Ver(true); J.Ocupado = true; teniaOcupado = true; Suena("mini_abre"); Dibujar();
        }
        static void Suena(string k) { Action<string> s = Sonar; if (s != null) s(k); }
        bool EsAmigo(string id) { Catalogo c = J.Partida != null && J.Partida.Fichas != null ? J.Partida.Fichas : J.Fichas; return c != null && c.Jugable(id) != null; }
        void Soltar() { obra = null; Ver(false); if (escenario != null) escenario.Desmontar(); if (teniaOcupado) { teniaOcupado = false; if (J != null) J.Ocupado = false; } }
        public override void FaseNueva(Fase f) { Soltar(); }
        public override void PartidaCerrada() { Soltar(); }

        // ---------- cada cuadro ----------
        public override void Cuadro(float dt)
        {
            if (obra == null) return; if (J.Partida == null && Piloto == null) { Soltar(); return; } bool ocupa = obra.Ocupa; Keyboard k = Keyboard.current; EstadoPropio yo = J.Partida != null ? J.Partida.Yo : null; obra.Retenido = yo != null && yo.Mini == obra.J.Tipo; if (yo != null) obra.Curadera = yo.Curadera > 60f ? 60f + (yo.Curadera - 60f) * J.Opciones.Curadera : yo.Curadera;
            bool e = k != null && k[Key.E].isPressed; if (!e) eLibre = true; if (ocupa && k != null && !J.EnPausa && k[Key.Escape].wasPressedThisFrame) obra.Arrancar();
            obra.Cuadro(!ocupa ? new Mando() : Piloto != null ? obra.Jugando ? Piloto(obra.J, dt) : new Mando() : Leer(k), e && eLibre, dt); if (obra.Q == Obra.Acto.Cerrada) { Suena("mini_cierra"); Soltar(); return; }
            if (obra.Ocupa) { J.Ocupado = true; teniaOcupado = true; } else if (teniaOcupado) { teniaOcupado = false; J.Ocupado = false; } Dibujar();
        }
        /// <summary>El escenario se mueve al final, cuando los monitos ya hicieron su animación de este cuadro: encima van las manos y el cuerpo. Después se saca la foto.</summary>
        public override void CuadroTarde(float dt)
        {
            if (Jugando) J.Ocupado = true; if (obra == null || escenario == null) return; escenario.Cuadro(dt); if (!Fotografiar) return; escenario.Disparar(J.Opciones != null ? J.Opciones.Calidad : 2);
            if (foto.image != escenario.Foto) { foto.image = escenario.Foto; foto2.image = escenario.Foto; } float cu = Mate.Uno((obra.Curadera - 60f) / 40f); foto2.style.opacity = 0.38f * cu; foto2.style.translate = new StyleTranslate(new Translate(new Length((10f + 14f * cu) * Mathf.Sin(obra.Reloj * 0.8f + 1f)), new Length(5f * cu * Mathf.Cos(obra.Reloj * 1.1f)), 0f)); foto.MarkDirtyRepaint(); foto2.MarkDirtyRepaint();
        }

        void Dibujar()
        {
            obra.Dibujar(pincel); for (int i = 0; i < 3; i++) laminas[i].Refrescar(); velo.style.opacity = obra.Velo; mueble.style.opacity = Mathf.Clamp01(obra.Velo * 1.4f);
            mueble.style.translate = new StyleTranslate(new Translate(new Length(obra.CorreX), new Length(obra.CorreY), 0f)); mueble.style.scale = new StyleScale(new Scale(new Vector3(obra.Zoom, obra.Zoom, 1f))); mueble.style.rotate = new StyleRotate(new Rotate(new Angle(obra.Gira * Mathf.Rad2Deg)));
        }

        /// <summary>WASD o flechas, Espacio o clic. El mouse va en altos de pantalla y su posición en el lienzo del minijuego.</summary>
        Mando Leer(Keyboard k)
        {
            Mando m = new Mando(); Mouse r = Mouse.current; bool enPausa = J.EnPausa; if (enPausa) return m;
            if (k != null)
            {
                Tecla2(k[Key.A], k[Key.LeftArrow], out m.A, out m.ABaja); Tecla2(k[Key.D], k[Key.RightArrow], out m.D, out m.DBaja); Tecla2(k[Key.W], k[Key.UpArrow], out m.W, out m.WBaja); Tecla2(k[Key.S], k[Key.DownArrow], out m.S, out m.SBaja);
                KeyControl b = k[Key.Space]; m.Accion = b.isPressed; m.AccionBaja = b.wasPressedThisFrame; m.AccionSube = b.wasReleasedThisFrame;
            }
            if (r != null)
            {
                ButtonControl c = r.leftButton; m.Accion |= c.isPressed; m.AccionBaja |= c.wasPressedThisFrame; m.AccionSube |= c.wasReleasedThisFrame; m.Clic = c.wasPressedThisFrame; Vector2 d = r.delta.ReadValue() / Mathf.Max(1f, Screen.height); m.MovX = d.x; m.MovY = d.y;
                if (mueble != null && mueble.panel != null) { Vector2 p = r.position.ReadValue(); p = RuntimePanelUtils.ScreenToPanel(mueble.panel, new Vector2(p.x, Screen.height - p.y)); p = mueble.WorldToLocal(p); m.HayPuntero = true; m.PunX = p.x; m.PunY = p.y; }
            }
            if (m.AccionSube && m.Accion) m.AccionSube = false; return m;
        }
        static void Tecla2(KeyControl a, KeyControl b, out bool esta, out bool baja) { esta = a.isPressed || b.isPressed; baja = a.wasPressedThisFrame || b.wasPressedThisFrame; }

        // ---------- quién es quién ----------
        string MiFicha() { IPartida p = J.Partida; if (p != null && p.Run != null) foreach (JugadorRun j in p.Run.Jugadores) if (j.Slot == p.MiSlot && !string.IsNullOrEmpty(j.Ficha)) return j.Ficha; return J.Opciones != null ? J.Opciones.Ficha : "lillo"; }
        readonly Dictionary<string, Traje> ropero = new Dictionary<string, Traje>();
        Traje Vestir(string id)
        {
            Traje t; if (id == null) id = ""; if (ropero.TryGetValue(id, out t)) return t; Catalogo c = J.Partida != null && J.Partida.Fichas != null ? J.Partida.Fichas : J.Fichas; FichaJugable f = c != null ? c.Jugable(id) : null; FichaNpc n = c != null && f == null ? c.Npc(id) : null;
            if (c != null && f == null && n == null) foreach (FichaJugable q in c.Jugables) if (string.Equals(q.Nombre, id, StringComparison.OrdinalIgnoreCase) || q.Apodos.Contains(id)) { f = q; break; }
            t = f != null ? Traje.De(id, f) : n != null ? Traje.De(id, n) : Traje.Repuesto(id); ropero[id] = t; return t;
        }
    }
}
