using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Lo que se ve jugando: brújula, vida, pila, curadera, batería, poder, casillas, plata, hora, amigos, aviso de E, flechas y efecto de curado.</summary>
    public sealed class Hud : Pantalla
    {
        static readonly Tinta CVida = Tinta.Hex("#f2614c"), CPila = Tinta.Hex("#fdb43a"), CCopete = Tinta.Hex("#c97bff"), CSueno = Tinta.Hex("#6fb4ff"), CBien = Tinta.Hex("#7ed07f"), Crema = Tinta.Hex("#fdf3d6"), Hueco = new Tinta(14, 12, 18, 225), Fondo = Tinta.Hex("#1f1c22");
        /// <summary>Barra con número: solo se redibuja si cambió.</summary>
        sealed class Medidor
        {
            public VisualElement Raiz; readonly Lienzo l; readonly Label num; float v, vis, seg, golpe; readonly float[] marcas; int ult = -1; readonly Tinta c; readonly float malo;
            /// <summary>malo: desde ese porcentaje la barra es mala noticia (curadera, sueño) y el tramo va pintado de rojo. 0 = es buena llena.</summary>
            public Medidor(string icono, string nombre, Tinta c, float malo, params float[] marcas) { this.c = c; this.malo = malo; this.marcas = marcas; l = new Lienzo(Pintar, "med-l"); num = Ui.Texto("", "med-n"); Label t = Ui.Texto(nombre, "med-t"); t.style.color = Ui.C(c.Claro(0.45f)); Raiz = Ui.Caja("med", Ui.Icono(icono, 20f, "med-i", c), t, l, num); }
            void Pintar(Trazos t, float w, float h)
            {
                t.RectRedondo(0f, 0f, w, h, h * 0.5f, Hueco); if (malo > 0f) { float m = 3f + (w - 6f) * malo / 100f; t.RectRedondo(m, 3f, w - 3f - m, h - 6f, (h - 6f) * 0.5f, new Tinta(242, 72, 60, 120)); } float a = (w - 6f) * Mathf.Clamp01(seg), b = (w - 6f) * Mathf.Clamp01(vis); if (a > b + 1f) t.RectRedondo(3f, 3f, Mathf.Max(h - 6f, a), h - 6f, h * 0.5f, Crema.Con(0.75f));
                if (b > 1f) { Tinta q = golpe > 0f ? Tinta.Mezcla(c, Crema, golpe) : c; t.RectRedondo(3f, 3f, Mathf.Max(h - 6f, b), h - 6f, h * 0.5f, q.Claro(0.12f), q.Oscuro(0.16f)); t.RectRedondo(7f, 5f, Mathf.Max(0f, b - 10f), 3f, 1.5f, new Tinta(255, 255, 255, 60)); }
                for (int i = 0; i < marcas.Length; i++) Marca(t, marcas[i], w, h);
            }
            static void Marca(Trazos t, float p, float w, float h) { float x = 3f + (w - 6f) * p / 100f; t.Rect(x - 1f, 3f, 2f, h - 6f, new Tinta(14, 12, 18, 150)); }
            public void Poner(float n, float dt, int muestra)
            {
                if (Mathf.Abs(n - v) > 0.03f && n < v) golpe = 1f; v = n; float a = vis, b = seg, g = golpe; vis = Mate.Amort(vis, n, 14f, dt); seg = seg < vis ? vis : Mate.Amort(seg, vis, 3f, dt); golpe = Mathf.Max(0f, golpe - dt * 4f);
                if (Mathf.Abs(vis - a) > 0.0006f || Mathf.Abs(seg - b) > 0.0006f || g != golpe) l.Repintar(); if (muestra != ult) { ult = muestra; num.text = muestra.ToString(); }
            }
        }
        sealed class Amigo { public VisualElement Raiz; public Label Nombre, Sub; public Lienzo Cara, Vida; public Recuerdo R; public float V = -1f; public int Est = -1; public string Txt, Donde = ""; }

        Lienzo tambaleo, brujula, cara, bateria, poder, aro, flechas, peste, mira; Label txtDestino, txtHora, txtLucas, txtBat, txtPoder, txtRecarga, txtAviso, txtPeste, txtPesteSub, txtNombre, txtItem, txtCopete, txtParadas, txtOjo, txtGuia; VisualElement cajaArriba, cajaHora, cajaParadas, fila, cajaAviso, cajaPeste, cajaMods, cajaAmigos, cajaLucas, cajaItem, abajo;
        /// <summary>Donde se apila lo de otros sistemas: bajo la hora y encima del aviso de la E (SistemaUI.Sitio).</summary>
        internal VisualElement Derecha, Sobre;
        Medidor vida, pila, copete, sueno; /// <summary>Adentro de la disco, antes de salir: sin hora, casa ni sueño.</summary>
        public bool Previa;
        readonly VisualElement[] casillas = new VisualElement[Reglas.Casillas]; readonly Lienzo[] dibItem = new Lienzo[Reglas.Casillas]; readonly Label[] cant = new Label[Reglas.Casillas]; readonly string[] items = new string[Reglas.Casillas], iconos = new string[Reglas.Casillas]; readonly float[] saltos = new float[Reglas.Casillas];
        readonly List<Amigo> amigos = new List<Amigo>(); float recarga, tPoder, progreso, tLucas, golpeVista, parpado, tItem; int lucas = -1, paradas = -1, batVista = -1, minuto = -1, segRec = -1, casilla = -1; Modificador mods = (Modificador)0xFFFF; string aviso = "", pestePuesta = ""; bool poderListo;

        protected override void Armar()
        {
            tambaleo = new Lienzo(PintarCurado, "todo"); Raiz.Add(tambaleo); flechas = new Lienzo(PintarFlechas, "todo"); Raiz.Add(flechas); mira = new Lienzo((t, w, h) => { t.Circulo(w * 0.5f, h * 0.5f, 3.4f, new Tinta(0, 0, 0, 90)); t.Circulo(w * 0.5f, h * 0.5f, 2.2f, Crema.Con(0.85f)); }, "mira"); Raiz.Add(mira);

            // arriba al centro: brújula y destino
            brujula = new Lienzo(PintarBrujula, "brujula"); txtDestino = Ui.Texto("", "destino tt"); Raiz.Add(cajaArriba = Ui.Caja("arriba", brujula, txtDestino, txtGuia = Ui.Texto("", "guia"))); Ui.Ver(txtGuia, false);
            // arriba a la derecha: hora y modificadores
            txtHora = Ui.Texto("4:07", "hora tt"); cajaMods = Ui.Caja("mods"); Raiz.Add(cajaHora = Ui.Caja("arriba-der", Ui.Caja("placa fila", Ui.Icono("luna", 22f, "", Tinta.Hex("#ffd98a")), txtHora), cajaParadas = Ui.Caja("placa fila mod", Ui.Icono("pin", 20f, "", Tinta.Hex("#ffd98a")), txtParadas = Ui.Texto("", "mod-t")), cajaConos = Ui.Caja("placa fila mod", Ui.Icono("cono", 20f, "", Tinta.Hex("#ffb066")), txtConos = Ui.Texto("", "mod-t")), cajaMods, Derecha = Ui.Caja("lado")));
            Ui.Ver(cajaConos, false);
            // arriba a la izquierda: los amigos
            cajaAmigos = Ui.Caja("amigos"); Raiz.Add(cajaAmigos);

            // abajo a la izquierda: yo
            vida = new Medidor("vida", "Vida", CVida, 0f); pila = new Medidor("pila", "Pila", CPila, 0f); copete = new Medidor("curadera", "Curadera", CCopete, Reglas.CuraderaWaja, Reglas.CuraderaTambalea, Reglas.CuraderaTropieza, Reglas.CuraderaWaja); sueno = new Medidor("zzz", "Sueño", CSueno, Reglas.SuenoAviso, Reglas.SuenoMinimo, Reglas.SuenoAviso); txtCopete = Ui.Texto("", "yo-copete");
            cara = Ui.Cara(() => U.MiFicha, 92f, () => U.Mio != null && U.Mio.Mov.Estado == Estado.Flop ? Retrato.Gesto.Botado : golpeVista > 0.4f ? Retrato.Gesto.Asustado : Retrato.Gesto.Normal, () => U.Tiempo, "yo-cara"); aroMini = new Lienzo(PintarMini, "todo"); cara.Add(aroMini); txtNombre = Ui.Texto("", "yo-nombre tt"); txtBat = Ui.Texto("", "yo-bat-n"); bateria = new Lienzo(PintarBateria, "yo-bat-l");
            VisualElement yo = Ui.Caja("yo placa", cara, Ui.Caja("yo-col", Ui.Caja("yo-fila", txtNombre, txtCopete, Ui.Caja("yo-bat", bateria, txtBat)), vida.Raiz, pila.Raiz, copete.Raiz, sueno.Raiz, txtOjo = Ui.Texto("", "yo-ojo"))); Ui.Ver(txtOjo, false); peste = new Lienzo((t, w, h) => Iconos.Dibujar(t, "bicho", w * 0.5f, h * 0.5f, 26f, Tinta.Hex("#b9f06a")), "peste-i"); txtPeste = Ui.Texto("", "peste-t tt"); txtPesteSub = Ui.Texto("", "peste-s"); cajaPeste = Ui.Caja("peste", peste, Ui.Caja("", txtPeste, txtPesteSub)); Raiz.Add(Ui.Caja("abajo-izq", cajaPeste, yo)); Ui.Ver(cajaPeste, false);

            // abajo al centro: casillas, plata y poder
            abajo = Ui.Movil(Ui.Caja("abajo")); txtItem = Ui.Texto("", "item-t"); cajaItem = Ui.Caja("item-n", txtItem); fila = Ui.Caja("casillas");
            for (int i = 0; i < Reglas.Casillas; i++)
            {
                int k = i; iconos[k] = ""; dibItem[k] = new Lienzo((t, w, h) => { if (iconos[k] == "") return; float s = 1f + saltos[k] * 0.35f; Iconos.Dibujar(t, iconos[k], w * 0.5f, h * 0.5f, Mathf.Min(w, h) * 0.78f * s); FichaJugable d = J.Fichas.Jugable(Cosas.De(items[k])); if (d != null && d != U.MiFicha) { t.Circulo(13f, h - 14f, 13f, new Tinta(14, 12, 18)); Retrato.Dibujar(t, d, 13f, h - 13f, 10.5f, 0f, Retrato.Gesto.Normal, false, false); } }, "todo"); cant[k] = Ui.Texto("", "cas-c tt"); bool bol = k < Reglas.Bolsillos; if (k == Reglas.Bolsillos) fila.Add(Ui.Caja("cas-sep")); casillas[k] = Ui.Caja(bol ? "cas cas-bol" : "cas", new Lienzo((t, w, h) => { if (iconos[k] != "") return; if (k == Reglas.ManoIzq) { t.Guardar(); t.Mover(w * 0.5f, h * 0.5f); t.Escalar(-1f, 1f); Iconos.Dibujar(t, "mano", 0f, 0f, h * 0.55f, Crema.Con(0.16f)); t.Volver(); } else Iconos.Dibujar(t, bol ? "bolsillo" : "mano", w * 0.5f, h * 0.5f, h * 0.55f, Crema.Con(0.16f)); }, "todo"), dibItem[k], cant[k]); fila.Add(Ui.Caja("cas-col", casillas[k], Ui.Texto((k + 1).ToString(), "cas-n tt")));
            }
            txtLucas = Ui.Texto("0", "lucas-t tt"); cajaLucas = Ui.Caja("cas lucas", Ui.Icono("lucas", 46f), txtLucas); fila.Add(Ui.Caja("cas-sep")); fila.Add(Ui.Caja("cas-col", cajaLucas, txtPlata = Ui.Texto("tu plata", "cas-n")));
            popPesos = Ui.Movil(Ui.Texto("", "lucas-t tt")); IStyle q = popPesos.style; q.position = Position.Absolute; q.left = -24f; q.width = 118f; q.top = -46f; q.fontSize = 25f; q.color = new Color(0.66f, 0.97f, 0.58f); q.unityTextAlign = TextAnchor.MiddleCenter; q.opacity = 0f;
            q.backgroundColor = new Color(0.07f, 0.13f, 0.07f, 0.92f); q.borderTopLeftRadius = q.borderTopRightRadius = q.borderBottomLeftRadius = q.borderBottomRightRadius = 14f; q.paddingTop = q.paddingBottom = 2f; cajaLucas.Add(popPesos);       // "+$100" en una pildora, encima del nombre del item
            poder = new Lienzo(PintarPoder, "todo"); txtRecarga = Ui.Texto("", "poder-n tt"); txtPoder = Ui.Texto("", "cas-n poder-t"); fila.Add(Ui.Caja("cas-sep")); fila.Add(Ui.Caja("cas-col poder-col", Ui.Caja("poder", poder, txtRecarga), Ui.Caja("fila", Ui.Tecla(Textos.Tecla("poder"), "tecla-s"), txtPoder)));
            abajo.Add(cajaItem); abajo.Add(fila); Raiz.Add(abajo); Ui.Alfa(cajaItem, 0f);

            // aviso de E
            aro = new Lienzo((t, w, h) => { float c = w * 0.5f, r = w * 0.5f - 5f; t.Circulo(c, c, r, new Tinta(24, 22, 28, 235)); t.Anillo(c, c, r, 4f, new Tinta(255, 255, 255, 40)); if (progreso > 0.004f) t.Arco(c, c, r, 6f, -90f, -90f + 360f * Mathf.Clamp01(progreso), CPila); }, "todo");
            txtAviso = Ui.Texto("", "aviso-t tt"); cajaAviso = Ui.Caja("aviso", Ui.Caja("aviso-e", aro, Ui.Texto(Textos.Tecla("usar"), "aviso-k tt")), txtAviso); Raiz.Add(Ui.Caja("aviso-caja", cajaAviso)); Raiz.Add(Sobre = Ui.Caja("sobre-aviso")); Ui.Ver(cajaAviso, false);

            // wajear a propósito (ModuloWaja): la tecla sobre el aviso de E, y los pacos bajo la hora
            txtWaja = Ui.Texto("", "mod-t"); cajaWaja = Ui.Caja("placa fila mod", Ui.Tecla(Textos.Tecla("wajear"), "tecla-s"), txtWaja); Sobre.Add(cajaWaja); Ui.Ver(cajaWaja, false);
            txtPacos = Ui.Texto("", "mod-t"); cajaPacos = Ui.Caja("placa fila mod", Ui.Icono("paco", 20f, "", Tinta.Hex("#ffd98a")), txtPacos); Derecha.Add(cajaPacos); Ui.Ver(cajaPacos, false);
        }

        protected override void AlAbrir() { etapaPacos = -1; wajaPuesta = pacosPuesto = -9; tOjos = tPacos = -99f; conosRobados = conosLleva = -1; tConos = 0f; Ui.Ver(cajaConos, false); paradas = -1; guiando = false; Ui.Ver(txtGuia, false); Ui.Ver(cajaArriba, !Previa); Ui.Ver(cajaHora, !Previa); Ui.Ver(sueno.Raiz, !Previa); Ui.Ver(cajaAmigos, !Previa); lucas = -1; batVista = -1; minuto = -1; mods = (Modificador)0xFFFF; casilla = -1; aviso = ""; pestePuesta = ""; golpeVista = 0f; for (int i = 0; i < items.Length; i++) items[i] = null; foreach (Amigo a in amigos) a.Raiz.RemoveFromHierarchy(); amigos.Clear(); Ui.Ver(cajaAviso, false); Ui.Ver(cajaPeste, false); }

        // ---------- cada cuadro ----------
        public override void Cuadro(float dt)
        {
            EstadoPropio y = U.Mio; EstadoRun r = U.Run; if (y == null || r == null) return; float t = U.Tiempo;
            FichaJugable f = U.MiFicha; if (f != null) { Ui.Poner(txtNombre, f.Nombre); Ui.Poner(txtPoder, f.PoderNombre); }
            float v01 = y.Vida / Mathf.Max(1f, y.VidaMax); vida.Poner(v01, dt, Mathf.CeilToInt(y.Vida)); pila.Poner(y.Mov.Pila / Reglas.PilaMax, dt, Mathf.RoundToInt(y.Mov.Pila)); copete.Poner(y.Curadera / 100f, dt, Mathf.RoundToInt(y.Curadera)); sueno.Poner(y.Sueno / 100f, dt, Mathf.RoundToInt(y.Sueno)); Ui.Poner(txtCopete, Copete.Nombre(y.Curadera)); Ui.Clase(sueno.Raiz, "med-mal", y.Sueno > Reglas.SuenoAviso);
            string ojo = Previa ? "" : y.Sueno > Reglas.SuenoAviso ? "Te estás quedando dormido: café o bajón" : y.Curadera > Reglas.CuraderaWaja ? "Te vas a ir de waja: toma agua" : ""; if (ojo != ojoPuesto) { ojoPuesto = ojo; Ui.Ver(txtOjo, ojo != ""); Ui.Poner(txtOjo, ojo); } Guiar(r, y); Waja(y, t);
            Ui.Clase(vida.Raiz, "med-mal", v01 < 0.3f); Ui.Clase(copete.Raiz, "med-mal", y.Curadera > Reglas.CuraderaWaja); if (Time.frameCount % 3 == 0) cara.Repintar(); Mini(dt);
            int b = Mathf.CeilToInt(y.Bateria); if (b != batVista) { batVista = b; txtBat.text = b + "%"; bateria.Repintar(); Ui.Clase(txtBat, "mal", b <= 15); }

            // casillas
            for (int i = 0; i < items.Length; i++)
            {
                string it = y.Items[i] ?? ""; int n = y.Cantidad[i]; if (n <= 0) it = "";
                if (items[i] != it) { if (items[i] != null && it != "") saltos[i] = 1f; items[i] = it; casillas[i][0].MarkDirtyRepaint(); iconos[i] = it == "" ? "" : U.Item(it).Icono; dibItem[i].Repintar(); Ui.Clase(casillas[i], "cas-llena", it != ""); if (i == y.Casilla) MostrarItem(); }
                bool plata = it != "" && (Cosas.Tipo(it) == Cosas.Billetera || it == Cosas.Lucas); Ui.Poner(cant[i], it == "" ? "" : plata ? Cifra(Cosas.Tipo(it) == Cosas.Billetera ? n - 1 : n) : n > 1 ? Numeros(n) : ""); if (saltos[i] > 0f) { saltos[i] = Mathf.Max(0f, saltos[i] - dt * 4f); dibItem[i].Repintar(); }
            }
            if (y.Casilla != casilla) { casilla = y.Casilla; for (int i = 0; i < casillas.Length; i++) Ui.Clase(casillas[i], "cas-si", i == casilla); MostrarItem(); } if (tItem > 0f) { tItem -= dt; Ui.Alfa(cajaItem, Mathf.Clamp01(tItem * 2f)); }

            bool solo = U.Mini.Abierta, fant = U.P.Mia != null && U.P.Mia.Es(Marca.Fantasma); if (solo || fant) { tItem = 0f; Ui.Alfa(cajaItem, 0f); } Ui.Ver(abajo, !fant); Ui.Ver(mira, !solo && !U.Celular.Abierta); if (!Previa) Ui.Ver(cajaArriba, !U.Celular.EnMapa);
            // plata, hora, modificadores
            if (tConos > 0f) { tConos = Mathf.Max(0f, tConos - dt * 2.5f); Ui.Escala(cajaConos, 1f + 0.14f * tConos); }
            Pesos(dt); if (y.Plata != lucas) { if (lucas >= 0) tLucas = 1f; lucas = y.Plata; Ui.Clase(cajaLucas, "lucas-cero", lucas <= 0); txtLucas.text = lucas.ToString(); } if (tLucas > 0f) { tLucas = Mathf.Max(0f, tLucas - dt * 2.5f); Ui.Escala(cajaLucas, 1f + 0.14f * tLucas); }
            int m = (int)(r.Hora * 60f); if (m != minuto) { minuto = m; txtHora.text = Textos.Hora(r.Hora); Ui.Clase(txtHora, "mal", r.Hora >= 6.5f); }
            if (r.Mods != mods) { mods = r.Mods; cajaMods.Clear(); foreach (Textos.Mod x in Textos.Mods) if ((mods & x.M) != 0) cajaMods.Add(Ui.Caja("placa fila mod", Ui.Icono(x.Icono, 20f, "", Tinta.Hex("#ffd98a")), Ui.Texto(x.Nombre, "mod-t"))); }

            bool dor = U.PuedoDormir; int pa = y.Paradas * 2 + (dor ? 1 : 0); if (pa != paradas) { paradas = pa; txtParadas.text = dor ? (y.Paradas == 1 ? "1 parada" : y.Paradas + " paradas") + " · ya puedes dormir" : "Paradas " + y.Paradas + " de " + Reglas.ParadasMinimas + " para dormir"; Ui.Clase(cajaParadas, "mod-bien", dor); }
            // poder
            recarga = y.Recarga; float total = f != null ? Mathf.Max(1f, f.PoderRecarga) : 40f; bool listo = recarga <= 0f; if (listo && !poderListo) { tPoder = 1f; Ui.Sonar("poder_listo"); } poderListo = listo; tPoder = Mathf.Max(0f, tPoder - dt * 1.6f); relleno = Mathf.Clamp01(1f - recarga / total); int sr = Mathf.CeilToInt(recarga); if (sr != segRec) { segRec = sr; txtRecarga.text = sr > 0 ? sr.ToString() : ""; }
            if (!listo || tPoder > 0f || Time.frameCount % 4 == 0) poder.Repintar();

            // aviso de E
            string av = y.Aviso ?? ""; if (av != aviso) { aviso = av; if (av != "") txtAviso.text = av; Ui.Ver(cajaAviso, av != ""); } if (av != "" && Mathf.Abs(progreso - y.Progreso) > 0.002f || progreso > 0f && y.Progreso <= 0f) { progreso = y.Progreso; aro.Repintar(); Ui.Escala(cajaAviso, 1f + 0.06f * Mathf.Clamp01(progreso)); }
            // peste
            string pe = y.Peste ?? ""; if (pe != pestePuesta) { pestePuesta = pe; Ui.Ver(cajaPeste, pe != ""); if (pe != "") { txtPeste.text = Textos.Peste(pe); txtPesteSub.text = Textos.PesteDetalle(pe); } }

            Amigos(); U.Celular.CuadroNotis(dt); golpeVista = Mathf.Max(0f, golpeVista - dt * 1.8f); curado = Mate.Amort(curado, Mathf.Clamp01((y.Curadera - 38f) / 62f) * J.Opciones.Curadera, 2f, dt); pesado = Mate.Amort(pesado, Mathf.Clamp01((y.Sueno - Reglas.SuenoAviso + 8f) / 28f), 2f, dt); Parpadear(dt); vidaBaja = v01 < 0.3f && y.Vida > 0f ? 1f - v01 / 0.3f : 0f; if (curado > 0.01f || pesado > 0.01f || golpeVista > 0f || vidaBaja > 0f || pintoCurado) { pintoCurado = curado > 0.01f || pesado > 0.01f || golpeVista > 0f || vidaBaja > 0f; tambaleo.Repintar(); }
            // la interfaz también anda curada
            float k = curado * curado; Ui.Mover(abajo, Mathf.Sin(t * 0.9f) * 7f * k, Mathf.Cos(t * 1.3f) * 5f * k); abajo.style.rotate = new Rotate(new Angle(Mathf.Sin(t * 0.7f) * 1.3f * k));
        }
        VisualElement cajaConos; Label txtConos; int conosRobados = -1, conosLleva = -1; float tConos;
        /// <summary>Contador de conos de la noche (evento "conos" de ModuloConos: N = robados, B = los que lleva encima; tres encima en una casa es un final).</summary>
        void Conos(int robados, int lleva)
        {
            if (robados == conosRobados && lleva == conosLleva) return; if (conosRobados >= 0 && (robados > conosRobados || lleva > conosLleva)) tConos = 1f; conosRobados = robados; conosLleva = lleva;
            bool hay = robados > 0 || lleva > 0; Ui.Ver(cajaConos, hay && !Previa); if (!hay) return; Ui.Clase(cajaConos, "mod-bien", lleva >= 3);
            txtConos.text = lleva >= 3 ? "¡Tres conos encima! A una casa" : lleva > 0 ? "Llevas " + lleva + " de 3 conos" + (robados > lleva ? " · " + robados + " robados" : "") : robados == 1 ? "1 cono robado" : robados + " conos robados";
        }
        string ojoPuesto = ""; bool guiando; internal bool Guiando { get { return Abierta && guiando; } }
        VisualElement cajaWaja, cajaPacos; Label txtWaja, txtPacos; int ojosWaja = -1, wajaPuesta = -9, etapaPacos = -1, pacosPuesto = -9; float tOjos = -99f, tPacos = -99f, avancePacos;
        /// <summary>Con más de 90 aparece la tecla de wajear, con cuántos te están mirando (evento "waja_ojos"). Si alguien te sapeó, cómo va la llamada y dónde andan los pacos ("waja_pacos").</summary>
        void Waja(EstadoPropio y, float t)
        {
            EntidadVista mia = U.P != null ? U.P.Mia : null; bool puede = !Previa && y.Curadera > ModuloWaja.Desde && (y.Mov.Estado == Estado.DePie || y.Mov.Estado == Estado.Bailando) && y.Mini == "" && !y.Llego && mia != null && !mia.Es(Marca.Fantasma) && !U.Mini.Abierta;
            int o = !puede ? -9 : t - tOjos < 2.5f ? Mathf.Min(ojosWaja, 9) : -1; if (o != wajaPuesta)
            {
                wajaPuesta = o; Ui.Ver(cajaWaja, puede); if (puede) Ui.Poner(txtWaja, o < 0 ? "Wajear a propósito" : o == 0 ? "Wajear a propósito · nadie te ve" : (o == 1 ? "Wajear · te ve 1" : "Wajear · te ven " + o) + ": no te atienden más");
                Ui.Clase(cajaWaja, "mod-bien", o == 0); Ui.Clase(cajaWaja, "am-mal", o > 0);          // verde si nadie mira, rojo si te ven (el rojo es el del amigo caído)
            }
            int e = Previa || t - tPacos > 3f ? -1 : etapaPacos, k = e == ModuloWaja.Llamando ? (int)(avancePacos * 10f) : e * 100; if (k == pacosPuesto) return; pacosPuesto = k; Ui.Ver(cajaPacos, e >= 0);
            if (e >= 0) Ui.Poner(txtPacos, e == ModuloWaja.Llamando ? "Te sapearon: llaman a los pacos " + Mathf.Clamp(k * 10, 0, 100) + "%" : e == ModuloWaja.Buscando ? "Los pacos te buscan: escóndete" : e == ModuloWaja.Viendo ? "¡Te vieron los pacos!" : e == ModuloWaja.Control ? "Control: camina derechito" : "Los pacos se van");
            Ui.Clase(cajaPacos, "mod-bien", e == ModuloWaja.SeVan); Ui.Clase(cajaPacos, "am-mal", e == ModuloWaja.Viendo);
        }
        /// <summary>El objetivo en una línea durante el primer minuto, hasta que se entienda solo (hizo las paradas o le dio sueño).</summary>
        void Guiar(EstadoRun r, EstadoPropio y)
        {
            bool si = !Previa && r.TFase > 1.5f && r.TFase < 45f && !U.PuedoDormir; if (si != guiando) { guiando = si; Ui.Ver(txtGuia, si); if (si) txtGuia.text = "Haz " + Reglas.ParadasMinimas + " paradas y anda a acostarte antes de quedarte dormido"; } if (si) Ui.Alfa(txtGuia, Mathf.Clamp01(Mathf.Min((r.TFase - 1.5f) * 2f, (45f - r.TFase) * 1.5f)));
        }
        float relleno = 1f, curado, pesado, vidaBaja; bool pintoCurado;
        static readonly string[] nums = { "0", "×1", "×2", "×3", "×4", "×5", "×6", "×7", "×8", "×9" }; static readonly string[] cifras = new string[100]; static string Cifra(int n) { return n < 0 ? "0" : n >= 100 ? n.ToString() : cifras[n] ?? (cifras[n] = n.ToString()); }
        static string Numeros(int n) { return n < nums.Length ? nums[n] : "×" + n; }
        void MostrarItem() { string it = casilla >= 0 && casilla < items.Length ? items[casilla] : ""; if (string.IsNullOrEmpty(it)) { tItem = 0f; Ui.Alfa(cajaItem, 0f); return; } FichaItem f = U.Item(it); txtItem.text = f.Efecto != "" ? f.Nombre + " · " + f.Efecto : f.Nombre; tItem = 3.2f; }

        // las monedas de robarle a la gente (evento Efecto "pesos": A = monito, N = pesos que lleva, B = cuanto sumo)
        Label txtPlata, popPesos; int pesos, pesosDe, pesosVisto = -1, pesosNoche = -1; float tPesos;
        void Pesos(float dt)
        {
            int noche = U.Run != null ? U.Run.Numero : 0; if (noche != pesosNoche) { pesosNoche = noche; pesos = 0; }        // cada noche parte sin monedas (y los ids se repiten)
            int p = U.Mio != null && U.Mio.MonitoId == pesosDe ? pesos : 0; if (p != pesosVisto) { pesosVisto = p; Ui.Poner(txtPlata, p > 0 ? "tu plata · $" + (p >= 1000 ? p / 1000 + "." + (p % 1000).ToString("000") : p.ToString()) : "tu plata"); }
            if (tPesos <= 0f) return; tPesos = Mathf.Max(0f, tPesos - dt); Ui.Alfa(popPesos, Mathf.Clamp01(tPesos * 1.6f)); Ui.Mover(popPesos, 0f, -22f * (1.6f - tPesos)); Ui.Escala(popPesos, 1f + 0.35f * Mathf.Clamp01((tPesos - 1.35f) * 4f));
        }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Efecto && e.Txt == "conos" && U.P != null && e.Para == U.P.MiSlot) { Conos((int)e.N, e.B); return; }
            if (e.Tipo == TipoEvento.Efecto && e.Txt == "pesos" && U.P != null && (e.Para < 0 || e.Para == U.P.MiSlot)) { pesosDe = e.A; pesos = Mathf.RoundToInt(e.N); if (e.B > 0 && popPesos != null) { popPesos.text = "+$" + e.B; tPesos = 1.6f; tLucas = 1f; } return; }
            if (e.Tipo == TipoEvento.Efecto && e.Txt == "mini_carga" && U.P != null && (e.Para < 0 || e.Para == U.P.MiSlot)) { if (e.N >= 1f && miniCarga < 1f) tMini = 1f; miniCarga = Mathf.Clamp01(e.N); aroMini.Repintar(); return; }
            if (e.Tipo == TipoEvento.Efecto && U.P != null && e.Para == U.P.MiSlot && e.Txt != null && e.Txt.StartsWith("waja_", StringComparison.Ordinal)) { if (e.Txt == "waja_ojos") { ojosWaja = (int)e.N; tOjos = U.Tiempo; } else if (e.Txt == "waja_pacos") { etapaPacos = e.B; avancePacos = e.N; tPacos = U.Tiempo; } return; }
            if (!Abierta) return; int yo = U.Mio != null ? U.Mio.MonitoId : 0;
            if (e.Tipo == TipoEvento.Dano && e.A == yo) { golpeVista = Mathf.Min(1f, golpeVista + 0.35f + e.N / 40f); cara.Repintar(); }
        }

        // ---------- amigos ----------
        void Amigos()
        {
            int yo = U.Mio != null ? U.Mio.MonitoId : 0, n = 0;
            for (int i = 0; i < U.Orden.Count; i++)
            {
                Recuerdo q = U.Orden[i]; if (q.Id == yo || q.Ficha == null) continue; Amigo a; if (n >= amigos.Count) { if (n >= 8) break; a = NuevoAmigo(); amigos.Add(a); cajaAmigos.Add(a.Raiz); } a = amigos[n++]; Ui.Ver(a.Raiz, true); if (a.R != q) { a.R = q; a.V = -1f; a.Est = -1; a.Txt = null; a.Cara.Repintar(); }
                int est = q.Llego || !q.Vivo ? 2 : q.Pide ? q.Pose == Estado.Durmiendo ? 3 : 1 : 0; if ((q.Marcas & Marca.Peste) != 0) est |= 8; if ((q.Marcas & Marca.ConLlaves) != 0) est |= 16; if (q.Slot >= 0) est |= 32; if (est != a.Est) { a.Est = est; a.Txt = null; a.Cara.Repintar(); a.Vida.Repintar(); Ui.Clase(a.Raiz, "am-mal", (est & 3) == 1); Ui.Clase(a.Raiz, "am-sue", (est & 3) == 3); Ui.Clase(a.Raiz, "am-ido", (est & 3) == 2); Ui.Poner(a.Nombre, q.Slot >= 0 ? U.NombreSlot(q.Slot) : q.Ficha.Nombre); }
                if (Mathf.Abs(q.Vida01 - a.V) > 0.01f) { a.V = q.Vida01; a.Vida.Repintar(); } if (a.Txt == null || (est & 1) != 0 && Time.frameCount % 15 == 0 || a.Donde != q.Donde) { a.Donde = q.Donde; int ca; string ic; a.Txt = (est & 3) == 2 ? U.Amanecio(q.Donde == "" && !q.Vivo ? "noqueado" : q.Donde, q.Ficha, out ca, out ic).Replace("amaneció ", "") : (est & 3) == 1 ? "¡caído! " + Mathf.CeilToInt(q.TCaido) + " s" : (est & 3) == 3 ? "se durmió " + Mathf.CeilToInt(q.TCaido) + " s" : q.Slot >= 0 ? q.Ficha.Nombre : "va solo"; Ui.Poner(a.Sub, a.Txt); }
            }
            for (int i = n; i < amigos.Count; i++) Ui.Ver(amigos[i].Raiz, false);
        }
        Amigo NuevoAmigo()
        {
            Amigo a = new Amigo(); a.Nombre = Ui.Texto("", "am-n tt"); a.Sub = Ui.Texto("", "am-s"); a.Cara = new Lienzo((t, w, h) => { if (a.R == null) return; int e = a.Est & 3; Retrato.Dibujar(t, a.R.Ficha, w * 0.5f, h * 0.53f, h * 0.4f, 0f, e == 1 ? Retrato.Gesto.Botado : e >= 2 ? Retrato.Gesto.Dormido : Retrato.Gesto.Normal, false, false); if ((a.Est & 16) != 0) Iconos.Dibujar(t, "llaves", w * 0.82f, h * 0.8f, 20f); else if ((a.Est & 8) != 0) Iconos.Dibujar(t, "bicho", w * 0.82f, h * 0.8f, 18f, Tinta.Hex("#b9f06a")); }, "am-c");
            a.Vida = new Lienzo((t, w, h) => { int e = a.Est & 3; t.RectRedondo(0f, 0f, w, h, h * 0.5f, Hueco); if (e == 0 && a.R != null && a.R.Vida01 > 0.01f) t.RectRedondo(1f, 1f, Mathf.Max(h - 2f, (w - 2f) * a.R.Vida01), h - 2f, h * 0.5f, a.R.Vida01 < 0.3f ? CVida : CBien); }, "am-v"); a.Raiz = Ui.Caja("am", a.Cara, Ui.Caja("am-col", a.Nombre, a.Sub, a.Vida)); U.Titulos(a.Raiz); return a;
        }

        // ---------- dibujos ----------
        void PintarBateria(Trazos t, float w, float h) { float b = Mathf.Clamp01(batVista / 100f); Tinta c = b <= 0.15f ? CVida : b < 0.35f ? CPila : CBien; t.Marco(0f, 0f, w - 4f, h, 4f, 2f, Crema.Con(0.7f)); t.RectRedondo(w - 3f, h * 0.3f, 3f, h * 0.4f, 1.5f, Crema.Con(0.7f)); if (b > 0f) t.RectRedondo(3.5f, 3.5f, Mathf.Max(2f, (w - 11f) * b), h - 7f, 2f, c); }
        Lienzo aroMini; float miniCarga = -1f, tMini; string miniDicho = "";
        /// <summary>De vuelta en el lobby: todavía no se sabe con quién se va a jugar.</summary>
        internal void Olvidar() { miniCarga = -1f; tMini = 0f; miniDicho = ""; aroMini.Repintar(); }
        /// <summary>El mini poder propio: un aro alrededor de la cara que se va llenando (evento "mini_carga", 0 a 1). Lleno = listo.</summary>
        void PintarMini(Trazos t, float w, float h)
        {
            if (miniCarga < 0f) return; float c = w * 0.5f, r = Mathf.Min(w, h) * 0.5f - 1f; bool lleno = miniCarga >= 1f; Tinta k = lleno ? new Tinta(126, 208, 127) : new Tinta(111, 180, 255); if (tMini > 0f) t.Anillo(c, c, r + 5f * (1f - tMini), 5f, k.Con(0.5f * tMini));
            t.Anillo(c, c, r, 4f, new Tinta(14, 12, 18, 190)); if (miniCarga > 0f) t.Arco(c, c, r, 4f, -90f, -90f + 360f * miniCarga, k, false);
        }
        /// <summary>La primera vez que se juega con un amigo se explica qué es el aro.</summary>
        void Mini(float dt)
        {
            if (tMini > 0f) { tMini = Mathf.Max(0f, tMini - dt * 1.8f); aroMini.Repintar(); } FichaJugable f = U.MiFicha; if (miniCarga < 0f || f == null || f.Id == miniDicho || Previa) return; miniDicho = f.Id; string[] m = SistemaUI.MiniPoder(f.Id); if (m != null) U.Toasts.Poner("Mini poder: " + m[0] + ". El aro de tu cara muestra cuándo está listo", 0);
        }
        void PintarPoder(Trazos t, float w, float h)
        {
            float c = w * 0.5f, r = c - 5f, p = poderListo ? 0.5f + 0.5f * Mathf.Sin(U.Tiempo * 3f) : 0f; if (poderListo) t.Halo(c, c, r + 13f, r + 13f, CPila.Con(0.35f + 0.25f * p + tPoder * 0.4f)); t.Circulo(c, c, r + 2f, new Tinta(14, 12, 18)); t.Elipse(c, c, r - 3f, r - 3f, 0f, poderListo ? Tinta.Hex("#ffce5c") : Tinta.Hex("#3a3640"), poderListo ? Tinta.Hex("#f0922c") : Tinta.Hex("#29262e"));
            if (!poderListo) t.Arco(c, c, r - 1f, 6f, -90f, -90f + 360f * relleno, CPila); FichaJugable f = U.MiFicha; if (poderListo) Iconos.Dibujar(t, IconoPoder(f), c, c, r * (1.2f + tPoder * 0.5f), Tinta.Hex("#3a1f0c"));
        }
        /// <summary>Un dibujo por poder; si es uno nuevo, la estrella.</summary>
        internal static string IconoPoder(FichaJugable f)
        {
            string p = f != null ? f.PoderId + " " + Textos.Plano(f.PoderNombre) : ""; if (Hay(p, "risa") || Hay(p, "grito") || Hay(p, "animaos") || Hay(p, "segun")) return "chat"; if (Hay(p, "aceite")) return "agua"; if (Hay(p, "tackle")) return "pelota"; if (Hay(p, "puke") || Hay(p, "vomit")) return "fantasma"; if (Hay(p, "escudo")) return "paco"; if (Hay(p, "speed") || Hay(p, "maquina")) return "pila"; if (Hay(p, "cachipun")) return "tijera"; if (Hay(p, "falta")) return "vida"; if (Hay(p, "paquete")) return "caja"; if (Hay(p, "animo")) return "vida"; if (Hay(p, "queso")) return "pan_queso"; if (Hay(p, "impreza")) return "auto"; if (Hay(p, "tuf") || Hay(p, "lanzar")) return "puno"; if (Hay(p, "torta")) return "torta"; if (Hay(p, "contacto")) return "telefono"; if (Hay(p, "reposera")) return "banca"; if (Hay(p, "maximini")) return "persona"; if (Hay(p, "maluk")) return "peligro"; return "poder";
        }
        static bool Hay(string a, string b) { return a.IndexOf(b, StringComparison.Ordinal) >= 0; }

        float distDestino = -1f; int metros = -1; CasaAmigo casaPuesta; Vector2 miPos;
        void PintarBrujula(Trazos t, float w, float h)
        {
            t.Sombra(4f, 6f, w - 8f, h - 10f, 14f, 9f, new Tinta(0, 0, 0, 120)); t.RectRedondo(0f, 2f, w, h - 4f, 14f, Fondo.Con(0.93f)); float yaw = U.RumboCamara, medio = w * 0.5f, ancho = 1.95f; float px = (w - 28f) / ancho;
            for (int i = 0; i < 24; i++) { float d = Mate.DifAngulo(yaw, i * Mate.PI / 12f), x = medio + d * px; if (x < 14f || x > w - 14f) continue; float a = Mathf.Clamp01(1.25f - Mathf.Abs(d) / (ancho * 0.5f)); if (i % 3 == 0) Letra(t, Textos.Rumbos[i / 3], x, h * 0.5f - 1f, i % 6 == 0 ? 17f : 12f, (i == 0 ? CVida : Crema).Con(a * (i % 6 == 0 ? 1f : 0.7f))); else t.Rect(x - 1f, h * 0.5f - 5f, 2f, 9f, Crema.Con(0.35f * a)); }
            CasaAmigo c = U.Destino; int yo = U.Mio != null ? U.Mio.MonitoId : 0;
            for (int i = 0; i < U.Orden.Count; i++) { Recuerdo r = U.Orden[i]; if (r.Id == yo || r.Ficha == null || !r.Vivo || r.Llego) continue; if (Previa) break; float d = Mate.DifAngulo(yaw, Mate.Rumbo(new V2(r.Pos.X - miPos.x, r.Pos.Z - miPos.y))), x = Mathf.Clamp(medio + d * px, 12f, w - 12f); bool mal = r.Pide; float s = mal ? 6.5f + Mathf.Sin(U.Tiempo * 9f) * 1.6f : 5f; t.Circulo(x, h - 9f, s + 2f, new Tinta(14, 12, 18)); t.Circulo(x, h - 9f, s, mal ? r.Pose == Estado.Durmiendo ? CSueno : CVida : Tinta.Hex(r.Ficha.ColorPelaje)); }
            if (!Previa) for (int i = 0; i < U.Puntos.Count; i++) { Punto q = U.Puntos[i]; float d = Mate.DifAngulo(yaw, Mate.Rumbo(new V2(q.Pos.X - miPos.x, q.Pos.Z - miPos.y))), x = Mathf.Clamp(medio + d * px, 20f, w - 20f); t.Circulo(x, h * 0.5f, 14f, new Tinta(14, 12, 18)); t.Anillo(x, h * 0.5f, 12.5f, 2.4f, q.C); Iconos.Dibujar(t, q.Icono, x, h * 0.5f, 15f, q.C); }
            if (c != null && !Previa) { float d = Mate.DifAngulo(yaw, Mate.Rumbo(new V2(c.Reja.X - miPos.x, c.Reja.Z - miPos.y))), x = medio + d * px; bool fuera = x < 22f || x > w - 22f; x = Mathf.Clamp(x, 22f, w - 22f); t.Circulo(x, h * 0.5f, 16f, new Tinta(14, 12, 18)); t.Circulo(x, h * 0.5f, 14f, CPila); Iconos.Dibujar(t, "casa", x, h * 0.5f - 0.5f, 19f, Tinta.Hex("#3a1f0c")); if (fuera) { float q = x < medio ? -1f : 1f; t.Triangulo(x + q * 17f, h * 0.5f - 7f, x + q * 24f, h * 0.5f, x + q * 17f, h * 0.5f + 7f, CPila); } }
            t.Triangulo(medio - 6f, 2f, medio + 6f, 2f, medio, 9f, CPila);
        }
        // letras de la rosa de los vientos con trazos: así la brújula es una sola malla y no mueve ocho textos por cuadro
        static void Letra(Trazos t, string s, float x, float y, float alto, Tinta c)
        {
            float g = alto * 0.2f, a = alto * 0.36f, e = a * 2f + alto * 0.24f, x0 = x - (s.Length - 1) * e * 0.5f, m = alto * 0.5f;
            for (int i = 0; i < s.Length; i++)
            {
                float q = x0 + i * e; switch (s[i])
                {
                    case 'N': t.Linea(q - a, y + m, q - a, y - m, g, c); t.Linea(q - a, y - m, q + a, y + m, g, c); t.Linea(q + a, y + m, q + a, y - m, g, c); break;
                    case 'E': t.Linea(q - a, y - m, q - a, y + m, g, c); for (int k = -1; k <= 1; k++) t.Linea(q - a, y + k * m, q + a * (k == 0 ? 0.6f : 1f), y + k * m, g, c); break;
                    case 'O': t.ArcoE(q, y, a * 1.1f, m, g, 0f, 360f, c, false); break;
                    case 'S': t.ArcoE(q, y - m * 0.5f, a, m * 0.5f, g, -30f, -270f, c); t.ArcoE(q, y + m * 0.5f, a, m * 0.5f, g, -90f, 150f, c); break;
                }
            }
        }

        /// <summary>Después de mover la cámara: brújula, distancia y flechas.</summary>
        internal void Ubicar(float dt)
        {
            EntidadVista m = U.P != null ? U.P.Mia : null; if (m != null) miPos = new Vector2(m.Pos.X, m.Pos.Z); brujula.Repintar(); CasaAmigo c = U.Destino;
            if (c != null) { distDestino = V2.Dist(new V2(miPos.x, miPos.y), c.Reja); int q = (int)(distDestino / 5f); if (q != metros || c != casaPuesta) { metros = q; casaPuesta = c; txtDestino.text = U.NombreCasa(c) + "  ·  " + (c.Afuera ? "solo en Uber" : c.Lejos ? Textos.Metros(distDestino) + ", solo en Uber" : Textos.Metros(distDestino)); } } else if (metros != -2) { metros = -2; txtDestino.text = ""; }
            if (Previa) c = null; bool tapa = U.Caido.Modo < 2, hay = !tapa && c != null && distDestino < 60f; if (!tapa) for (int i = 0; i < U.Orden.Count; i++) if (U.Orden[i].Pide) hay = true; if (hay || pintoFlechas) { pintoFlechas = hay; flechas.Repintar(); }
        }
        bool pintoFlechas;
        void PintarFlechas(Trazos t, float w, float h)
        {
            if (U.Caido.Modo < 2) return; int yo = U.Mio != null ? U.Mio.MonitoId : 0; float pu = 0.5f + 0.5f * Mathf.Sin(U.Tiempo * 6f);
            for (int i = 0; i < U.Orden.Count; i++)
            {
                Recuerdo r = U.Orden[i]; if (r.Id == yo || !r.Pide || r.Ficha == null) continue; bool sue = r.Pose == Estado.Durmiendo; Tinta cr = sue ? CSueno : CVida; float x, y, g; bool fuera = Borde(r.Pos.U() + new Vector3(0f, 1.5f, 0f), w, h, out x, out y, out g);
                if (fuera) { t.Guardar(); t.Mover(x, y); t.Girar(g); t.Triangulo(34f, 0f, 20f, -13f, 20f, 13f, cr); t.Volver(); } t.Circulo(x, y, 27f + pu * 3f, cr.Con(0.35f)); t.Circulo(x, y, 23f, new Tinta(24, 20, 26, 240)); Retrato.Dibujar(t, r.Ficha, x, y + 2f, 17f, U.Tiempo, sue ? Retrato.Gesto.Dormido : Retrato.Gesto.Botado, false, false); t.Arco(x, y, 23f, 4.5f, -90f, -90f + 360f * Mathf.Clamp01(r.TCaido / r.TotalCaido), cr);
            }
            CasaAmigo c = Previa ? null : U.Destino; if (c != null && distDestino < 60f && distDestino > 3f) { float x, y, g; Borde(new Vector3(c.Reja.X, 2.6f, c.Reja.Z), w, h, out x, out y, out g); t.Circulo(x, y, 19f + pu * 2f, CPila.Con(0.3f)); t.Circulo(x, y, 16f, CPila); Iconos.Dibujar(t, "reja", x, y, 21f, Tinta.Hex("#3a1f0c")); }
        }
        /// <summary>Dónde va el marcador: encima del punto si se ve, o pegado al borde. true si quedó en el borde.</summary>
        bool Borde(Vector3 m, float w, float h, out float x, out float y, out float grados)
        {
            Vector2 p; bool delante = U.APantalla(m, out p); float mx = 70f, my = 90f; grados = 0f; if (delante && p.x > mx && p.x < w - mx && p.y > my && p.y < h - my) { x = p.x; y = p.y; return false; }
            float dx = p.x - w * 0.5f, dy = p.y - h * 0.5f; if (!delante && dy < 0f) dy = -dy; if (Mathf.Abs(dx) < 1f && Mathf.Abs(dy) < 1f) dy = 1f; float k = Mathf.Min((w * 0.5f - mx) / Mathf.Max(1f, Mathf.Abs(dx)), (h * 0.5f - my) / Mathf.Max(1f, Mathf.Abs(dy))); x = w * 0.5f + dx * k; y = h * 0.5f + dy * k; grados = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg; return true;
        }

        // ---------- curado ----------
        float ojoPide, ojoT = 2f;
        void Parpadear(float dt) { ojoT -= dt; if (ojoT <= 0f) { ojoT = Mathf.Lerp(Mathf.Lerp(7f, 2.2f, curado), 1.7f, pesado) * (0.6f + 0.8f * Mathf.PerlinNoise(U.Tiempo, 3.7f)); ojoPide = 1f; } ojoPide = Mathf.Max(0f, ojoPide - dt * 3.2f); parpado = Mathf.Sin(Mathf.Clamp01(ojoPide) * Mathf.PI) * Mathf.Max(curado < 0.25f ? 0f : Mathf.Clamp01((curado - 0.25f) * 1.4f), pesado); }
        void PintarCurado(Trazos t, float w, float h)
        {
            float s = U.Tiempo; if (curado > 0.01f)
            {
                Tinta v = new Tinta(70, 18, 74), z = v.Con(0f); float a = curado * (0.5f + 0.08f * Mathf.Sin(s * 1.6f)), g = w * 0.24f, q = h * 0.3f; Tinta c = v.Con(a), e = v.Con(a * 0.9f);
                t.Degradado(0f, 0f, g, h, e, z, z, c); t.Degradado(w - g, 0f, g, h, z, e, c, z); t.Degradado(0f, h - q, w, q, z, c);
            }
            // párpados pesados: de curado y sobre todo de sueño
            { float b = Mathf.Clamp01((curado - 0.3f) * 1.45f) * 0.085f + pesado * 0.13f + parpado * (0.42f + 0.1f * pesado); if (b > 0.002f) { Tinta p = new Tinta(26, 10, 20, 236); Parpado(t, w, h * b, 0f, 1f, h, p); Parpado(t, w, h * b * 0.72f, h, -1f, h, p); } }
            if (golpeVista > 0f) { Tinta c = CVida.Con(0.5f * golpeVista), z = CVida.Con(0f); float g = w * 0.16f, q = h * 0.2f; t.Degradado(0f, 0f, g, h, c, z, z, c); t.Degradado(w - g, 0f, g, h, z, c, c, z); t.Degradado(0f, 0f, w, q, c, z); t.Degradado(0f, h - q, w, q, z, c); }
            if (vidaBaja > 0f) { float a = vidaBaja * (0.26f + 0.16f * Mathf.Sin(s * 5f)); Tinta c = new Tinta(170, 20, 24).Con(a), z = c.Con(0f); float g = w * 0.2f; t.Degradado(0f, 0f, g, h, c, z, z, c); t.Degradado(w - g, 0f, g, h, z, c, c, z); }
        }
        static void Parpado(Trazos t, float w, float alto, float y, float s, float h, Tinta c)
        {
            const int k = 24; float ya = y, orilla = h * 0.05f; Tinta z = c.Con(0f); for (int i = 0; i < k; i++) { float a = (float)i / k, b = (float)(i + 1) / k, ca = Mathf.Sin(a * Mathf.PI), cb = Mathf.Sin(b * Mathf.PI), ha = alto * (1.45f - 0.45f * ca), hb = alto * (1.45f - 0.45f * cb); t.Triangulo(a * w, ya, b * w, ya, b * w, y + s * hb, c, c, c); t.Triangulo(a * w, ya, b * w, y + s * hb, a * w, y + s * ha, c, c, c); t.Triangulo(a * w, y + s * ha, b * w, y + s * hb, b * w, y + s * (hb + orilla), c, c, z); t.Triangulo(a * w, y + s * ha, b * w, y + s * (hb + orilla), a * w, y + s * (ha + orilla), c, z, z); }
        }
    }
}
