using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Sala de espera: código, quiénes están, a quién maneja cada uno y chat. Con Compacto (hub jugable) solo se ve un letrero con el código y los que están;
    /// VerGrilla abre la elección de amigo encima.
    /// </summary>
    public sealed class Lobby : Pantalla
    {
        sealed class Puesto { public VisualElement Raiz; public Label Nombre, Sub; public Lienzo Cara; public FichaJugable F; public bool Hay, Listo, Anf; }
        sealed class Carta { public Boton B; public FichaJugable F; public Label Quien; public Lienzo Cara; public int Slot = -2; }
        readonly List<Puesto> puestos = new List<Puesto>(); readonly List<Carta> cartas = new List<Carta>(); VisualElement grilla, cajaCod, atributos, hablado, cajaDato; Label codigo, copiado, nombre, titulo, poder, poderTxt, extra, frase, cuenta, pareja, dato, casa, mCod, mQuien; VisualElement pantalla, mini; Boton cerrar; internal bool Compacto; Boton listo, empezar; Lienzo grande; Campo campo; FichaJugable vista, mia; float tCopia, tRefresco, tFrase; int nFrase; readonly Lienzo[] puntos = new Lienzo[5]; ScrollView rollo;
        protected override void Armar()
        {
            codigo = Ui.Texto("", "lo-cod tt"); copiado = Ui.Texto("Mándalo al grupo", "lo-cs"); Boton cop = new Boton("", Copiar, "lo-cop"); cop.Add(Ui.Icono("copiar", 26f, "", new Tinta(58, 31, 12))); cajaCod = Ui.Caja("lo-p lo-cc", Ui.Texto("CÓDIGO DE LA SALA", "lo-h tt"), Ui.Caja("fila lo-cf", codigo, cop), copiado);
            VisualElement js = Ui.Caja("lo-js"); for (int i = 0; i < Reglas.MaxJugadores; i++) { Puesto p = new Puesto(); p.Nombre = Ui.Texto("", "lo-jn tt"); p.Sub = Ui.Texto("", "lo-js2"); p.Cara = new Lienzo((t, w, h) => { if (p.Hay) Retrato.Dibujar(t, p.F, w * 0.5f, h * 0.53f, h * 0.4f, 0f, p.Listo ? Retrato.Gesto.Feliz : Retrato.Gesto.Normal, false, false); else { t.Circulo(w * 0.5f, h * 0.5f, h * 0.34f, new Tinta(255, 255, 255, 14)); Iconos.Dibujar(t, "mas", w * 0.5f, h * 0.5f, 18f, new Tinta(255, 255, 255, 50)); } }, "lo-jc"); p.Raiz = Ui.Caja("lo-j", p.Cara, Ui.Caja("crece", p.Nombre, p.Sub), Ui.Icono(() => p.Anf ? "corona" : p.Listo ? "listo" : "", 22f, "", () => p.Anf ? new Tinta(253, 180, 58) : new Tinta(126, 208, 127))); js.Add(p.Raiz); puestos.Add(p); }
            cuenta = Ui.Texto("", "lo-h tt"); rollo = Ui.Rollo("crece lo-hr"); campo = new Campo(120, "lo-ch"); hablado = Ui.Caja("lo-p lo-chat", rollo, campo); cajaDato = Ui.Caja("lo-p", Ui.Texto("DATO", "lo-h tt"), dato = Ui.Texto("", "lo-ht"), Ui.Texto("El resto del grupo lo maneja la máquina. Cada uno termina la noche donde se duerme.", "lo-cs lo-da")); VisualElement izq = Ui.Caja("lo-izq", cajaCod, Ui.Caja("lo-p", cuenta, js), hablado, cajaDato);
            grilla = Ui.Caja("lo-g"); empezar = new Boton("¡Partir!", () => U.Mandar(SinCuerpo ? "caer" : "empezar"), "b-g b-ambar lo-e"); listo = new Boton("Estoy listo", () => { JugadorRun j = U.Jugador(U.P.MiSlot); U.Mandar("listo", j != null && j.Listo ? 0 : 1); }, "b-g lo-e"); VisualElement cen = Ui.Caja("lo-cen", Ui.Caja("fila lo-ti", Ui.Texto("¿QUIÉN ERES ESTA NOCHE?", "lo-tt tt"), cerrar = new Boton("Volver al menú", () => { if (Compacto && !SinCuerpo) VerGrilla(false); else J.CerrarPartida(); }, "b-m lo-sal")), grilla, Ui.Caja("fila lo-bot", listo, empezar));
            grande = Ui.Vivo(() => vista, () => tFrase < 1.4f ? Retrato.Gesto.Hablando : Retrato.Gesto.Normal, () => U.Tiempo, "lo-gr"); nombre = Ui.Texto("", "lo-dn tt"); titulo = Ui.Texto("", "lo-dt"); frase = Ui.Texto("", "lo-df"); atributos = Ui.Caja("lo-at"); poder = Ui.Texto("", "lo-po tt"); casa = Ui.Texto("", "lo-casa"); poderTxt = Ui.Texto("", "lo-px"); extra = Ui.Texto("", "lo-ex"); pareja = Ui.Texto("", "lo-dt");
            for (int i = 0; i < 5; i++) { int k = i; puntos[k] = new Lienzo((t, w, h) => { int v = vista != null ? Textos.Atributo(vista, k) : 0; for (int q = 0; q < 5; q++) t.RectRedondo(q * 24f, h * 0.5f - 5f, 19f, 10f, 5f, q < v ? new Tinta(253, 180, 58) : new Tinta(255, 255, 255, 34)); }, "lo-pu"); atributos.Add(Ui.Caja("fila lo-af", Ui.Texto(Textos.Atributos[k], "lo-an"), puntos[k])); }
            VisualElement der = Ui.Caja("lo-der lo-p", Ui.Caja("lo-gc", grande, Ui.Caja("lo-fc", frase)), nombre, titulo, Ui.Caja("fila lo-cas", Ui.Icono("casa", 20f, "lo-pi", new Tinta(253, 217, 138)), casa), atributos, Ui.Caja("lo-pc", Ui.Caja("fila", Ui.Icono(() => Hud.IconoPoder(vista), 30f, "lo-pi", () => new Tinta(253, 180, 58)), poder), poderTxt), extra, Ui.Caja("crece"), pareja); pantalla = Ui.Panel("lobby", izq, cen, der); Raiz.Add(pantalla); mCod = Ui.Texto("", "lm-c tt"); mQuien = Ui.Texto("", "lm-q"); mini = Ui.Caja("lm", Ui.Texto("CÓDIGO", "lo-h tt"), mCod, mQuien); Raiz.Add(mini); U.Chat.AlDecir += d => { if (Abierta) Dicho(d); };
        }
        void ArmarCartas()
        {
            if (cartas.Count > 0 || J.Fichas == null) return; foreach (FichaJugable f in J.Fichas.Jugables)
            {
                Carta c = new Carta { F = f }; Tinta p = Tinta.Hex(f.ColorPelaje); c.Cara = new Lienzo((t, w, h) => { bool o = Ajena(c); if (Retrato.Tarjeta(t, c.F, w, h, 12f, o ? new Tinta(92, 88, 104) : new Tinta(255, 255, 255))) { if (o) Iconos.Dibujar(t, "candado", w * 0.5f, h * 0.5f, 34f, new Tinta(253, 243, 214)); return; } t.RectRedondo(0f, 0f, w, h, 12f, o ? new Tinta(44, 42, 50) : p.Oscuro(0.45f), o ? new Tinta(32, 30, 36) : p.Oscuro(0.75f)); Retrato.Dibujar(t, c.F, w * 0.5f, h * 0.56f, h * 0.4f, 0f, Retrato.Gesto.Normal, false); if (o) t.RectRedondo(0f, 0f, w, h, 12f, new Tinta(28, 26, 33, 190)); if (o) Iconos.Dibujar(t, "candado", w * 0.5f, h * 0.5f, 34f, new Tinta(253, 243, 214)); }, "lo-ca"); c.Quien = Ui.Texto("", "lo-cq");
                c.B = new Boton("", () => { if (!Ajena(c)) { U.Mandar("elegir", 0, 0f, c.F.Id); J.Opciones.Ficha = c.F.Id; J.Opciones.Guardar(); } Mostrar(c.F); }, "lo-c"); c.B.Add(c.Cara); c.B.Add(Ui.Texto(f.Nombre, "lo-cn tt")); c.B.Add(c.Quien); c.B.RegisterCallback<PointerEnterEvent>(e => Mostrar(c.F)); c.B.RegisterCallback<PointerLeaveEvent>(e => Mostrar(mia)); c.B.RegisterCallback<FocusInEvent>(e => Mostrar(c.F)); grilla.Add(c.B); cartas.Add(c);
            }
            U.Titulos(grilla);
        }
        bool Ajena(Carta c) { return c.Slot >= 0 && U.P != null && c.Slot != U.P.MiSlot; }
        void Copiar() { GUIUtility.systemCopyBuffer = U.Run != null ? U.Run.Codigo : ""; copiado.text = "¡Copiado! Pégalo en el grupo"; tCopia = 2.5f; }
        bool pedida, sinAntes, enLan, conCodigo; string Manda { get { return enLan ? "Sin internet: sirve en la misma red" : "Mándalo al grupo"; } }
        /// <summary>En la disco se elige antes de caer: mientras el asiento no tenga cuerpo se ve la elección con el botón grande CAER.</summary>
        internal bool SinCuerpo { get { return Compacto && !U.ElegirAjeno && (U.Mio == null || U.Mio.MonitoId == 0); } }
        internal bool Ocupa_ { get { return Abierta && Compacto && Ui.SeVe(pantalla); } }
        public override bool Ocupa { get { return Ocupa_; } }
        public void VerGrilla(bool si) { if (!Abierta) return; Ui.Ver(pantalla, si); Ui.Ver(mini, !si); Fondo(si); if (si) { Refrescar(); Mostrar(mia); } else U.SoltarFoco(); }
        // con la elección abierta encima de la disco, el HUD de atrás estorba
        void Fondo(bool tapa) { float a = tapa && Compacto ? 0f : 1f; Ui.Alfa(U.Hud.Raiz, a); Ui.Alfa(U.Etiquetas.Raiz, a); Ui.Alfa(U.Chat.Raiz, a); }
        protected override void AlAbrir() { sinAntes = SinCuerpo; ArmarCartas(); tRefresco = 0f; mia = null; vista = null; pedida = false; dato.text = Textos.Consejos[Mathf.Abs(System.Environment.TickCount / 1000) % Textos.Consejos.Length]; rollo.Clear(); foreach (Chat.Dicho d in U.Chat.Historia) Dicho(d); Refrescar(); Mostrar(mia); VerGrilla(!Compacto || sinAntes); }
        protected override void AlCerrar() { Fondo(false); U.SoltarFoco(); }
        void Dicho(Chat.Dicho d) { Label q = Ui.Texto(d.Quien, "wa-q tt"); q.style.color = Ui.C(d.C); VisualElement v = Ui.Caja("lo-hd", q, Ui.Texto(d.Txt, "lo-ht")); U.Titulos(v); rollo.Add(v); while (rollo.childCount > 40) rollo.RemoveAt(0); rollo.schedule.Execute(() => rollo.scrollOffset = new Vector2(0f, 99999f)).ExecuteLater(40); }
        void Mostrar(FichaJugable f)
        {
            if (f == null) f = mia; if (f == null || f == vista) return; vista = f; nombre.text = f.Nombre; titulo.text = f.Titulo; poder.text = f.PoderNombre; poderTxt.text = f.PoderDescripcion; string[] mp = U.MiniPoderDe != null ? U.MiniPoderDe(f.Id) : null; extra.text = (mp != null && mp.Length > 1 ? mp[0] + ": " + mp[1] + "\n" : "") + (f.Debilidad != "" ? "Ojo: " + f.Debilidad : ""); casa.text = U.Vive(f); Ui.Poner(pareja, (J.Fichas.Jugable(f.Socio) != null ? "Socio: " + J.Fichas.Jugable(f.Socio).Nombre : "") + (J.Fichas.Jugable(f.Rivalidad) != null ? "   ·   Pica con " + J.Fichas.Jugable(f.Rivalidad).Nombre : "")); grande.Repintar(); grande.parent.style.backgroundColor = Ui.C(Retrato.Fondo(f)); foreach (Lienzo l in puntos) l.Repintar(); poder.parent[0].MarkDirtyRepaint(); nFrase = 0; Frase();
        }
        void Frase() { tFrase = 0f; frase.text = vista != null && vista.Frases.Count > 0 ? vista.Frases[nFrase++ % vista.Frases.Count] : ""; }
        void Refrescar()
        {
            EstadoRun r = U.Run; if (r == null || U.P == null) return; bool sala = !string.IsNullOrEmpty(r.Codigo); Ui.Ver(cajaCod, sala); Ui.Ver(cajaDato, !sala && r.Jugadores.Count <= 1); Ui.Ver(hablado, sala || r.Jugadores.Count > 1); bool lan = r.Codigo.IndexOf('.') > 0; Ui.Poner(codigo, r.Codigo); if (lan != enLan || !conCodigo) { enLan = lan; conCodigo = true; codigo.style.fontSize = lan ? 24f : StyleKeyword.Null; copiado.text = Manda; } Ui.Poner(cuenta, r.Jugadores.Count <= 1 && !sala ? "EL GRUPO" : "EN LA SALA · " + r.Jugadores.Count + " DE " + Reglas.MaxJugadores);
            for (int i = 0; i < puestos.Count; i++) { Puesto p = puestos[i]; JugadorRun j = U.Jugador(i); FichaJugable f = j != null ? J.Fichas.Jugable(j.Ficha) : null; bool hay = j != null, li = hay && j.Listo, an = hay && j.Anfitrion; if (p.Hay != hay || p.F != f || p.Listo != li || p.Anf != an) { p.Hay = hay; p.F = f; p.Listo = li; p.Anf = an; p.Cara.Repintar(); p.Raiz[2].MarkDirtyRepaint(); } Ui.Poner(p.Nombre, hay ? j.Nombre : "Falta uno"); Ui.Poner(p.Sub, hay ? (f != null ? f.Nombre : "eligiendo…") + (li && !an ? " · listo" : "") : "manda el código"); Ui.Clase(p.Raiz, "lo-vacio", !hay); Ui.Ver(p.Raiz, sala || hay || i < 1); }
            if (Compacto) { Ui.Poner(mCod, sala ? r.Codigo : "SOLO"); int li2 = 0; foreach (JugadorRun j in r.Jugadores) if (j.Listo) li2++; Ui.Poner(mQuien, r.Jugadores.Count + (r.Jugadores.Count == 1 ? " adentro" : " adentro · " + li2 + (li2 == 1 ? " listo" : " listos"))); bool sin = SinCuerpo; if (sin != sinAntes) { sinAntes = sin; VerGrilla(sin); return; } if (!Ui.SeVe(pantalla)) return; } Ui.Poner(cerrar, Compacto && !SinCuerpo ? "Listo" : "Volver al menú");
            foreach (Carta c in cartas) { int s = -1; foreach (JugadorRun j in r.Jugadores) if (j.Ficha == c.F.Id) s = j.Slot; if (s != c.Slot) { c.Slot = s; c.Cara.Repintar(); Ui.Clase(c.B, "lo-mia", s >= 0 && s == U.P.MiSlot); Ui.Clase(c.B, "lo-ocupada", Ajena(c)); Ui.Poner(c.Quien, s >= 0 ? s == U.P.MiSlot ? "TÚ" : U.NombreSlot(s) : Textos.Corto(c.F.Titulo, 30)); } }
            JugadorRun yo = U.Jugador(U.P.MiSlot); if (yo != null) { FichaJugable f = J.Fichas.Jugable(yo.Ficha); if (!pedida) { pedida = true; string q = J.Opciones.Ficha; if (q != yo.Ficha && J.Fichas.Jugable(q) != null) U.Mandar("elegir", 0, 0f, q); } if (f != mia) { bool igual = vista == mia; mia = f; if (igual || vista == null) Mostrar(f); } listo.text = yo.Listo ? "Ya no estoy listo" : "Estoy listo"; Ui.Clase(listo, "b-verde", yo.Listo); }
            bool anf = U.P.SoyAnfitrion; if (SinCuerpo) { Ui.Ver(empezar, true); Ui.Ver(listo, false); Ui.Poner(empezar, "¡CAER!"); return; } Ui.Ver(empezar, anf); Ui.Ver(listo, !anf); int faltan = 0; foreach (JugadorRun j in r.Jugadores) if (!j.Listo && !j.Anfitrion && !j.EsBot && j.Slot != U.P.MiSlot) faltan++; if (anf) Ui.Poner(empezar, faltan > 0 ? "Partir igual (" + (faltan == 1 ? "falta 1" : "faltan " + faltan) + ")" : "¡Partir!");
        }
        public override void Cuadro(float dt)
        {
            Ui.Clase(pantalla, "lobby-3d", U.Hay3D);
            tRefresco -= dt; if (tRefresco <= 0f) { tRefresco = 0.15f; Refrescar(); } if (tCopia > 0f) { tCopia -= dt; if (tCopia <= 0f) copiado.text = Manda; } tFrase += dt; if (tFrase > 4.5f) Frase(); if (Compacto && !Ui.SeVe(pantalla)) return; if ((Time.frameCount & 1) == 0) grande.Repintar(); if (Campo.Escribiendo && SistemaUI.Entrar) { U.Chat.Mandar(campo); U.Foco(campo); }
        }
    }
}
