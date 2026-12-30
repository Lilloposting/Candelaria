using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>Una pantalla de la disco. SistemaHub las crea una vez y decide cuál está abierta.</summary>
    internal abstract class PantallaHub
    {
        protected SistemaHub S; public VisualElement Raiz; public bool Abierta { get; private set; } protected float Edad;
        public void Conectar(SistemaHub s, VisualElement capa) { S = s; Raiz = KitHub.Caja("hb-todo"); Raiz.name = GetType().Name; Armar(); KitHub.Titulos(Raiz); KitHub.Ver(Raiz, false); capa.Add(Raiz); }
        protected abstract void Armar();
        public void Abrir() { if (Abierta) { AlAbrir(); return; } Abierta = true; Edad = 0f; KitHub.Ver(Raiz, true); AlAbrir(); }
        public void Cerrar() { if (!Abierta) return; Abierta = false; KitHub.Ver(Raiz, false); AlCerrar(); }
        protected virtual void AlAbrir() { }
        protected virtual void AlCerrar() { }
        public virtual void Cuadro(float dt) { Edad += dt; }
    }

    /// <summary>
    /// Antes de caer: quién eres esta noche (los 24), el recuerdo que llevas, qué va en cada bolsillo y en la mano, quién más está y el botón CAER.
    /// En el guardarropía es la misma pantalla, con el cuerpo ya puesto. Al centro no hay nada a propósito: ahí se ve al amigo en 3D parado en la pista.
    /// </summary>
    internal sealed class PantallaElegir : PantallaHub
    {
        sealed class Carta { public FichaJugable F; public BotonHub B; public FotoHub Foto; public VisualElement Tapa, Bueno; public Label Quien; public int Slot = -2; public bool Adentro; }
        sealed class Puesto { public VisualElement Raiz; public FotoHub Cara; public Label Nombre, Estado; public string Ficha = ""; }
        static readonly string[] Atributos = { "Velocidad", "Aguante", "Suerte", "Hígado", "Labia" };
        readonly List<Carta> cartas = new List<Carta>(); readonly List<Puesto> puestos = new List<Puesto>(); readonly BotonHub[] bolsillos = new BotonHub[3]; readonly Label[] cosas = new Label[3]; readonly DibujoHub[] barras = new DibujoHub[5], iconos = new DibujoHub[3];
        VisualElement grilla, cajaCod, fraseCaja, mini, cajaVuelve, cajaJs; Label titulo, codigo, copiado, recN, recQ, cuantos, nombre, sub, casa, lejos, poder, poderT, miniN, miniT, ojo, frase; DibujoHub recI; BotonHub caer, copiar; FichaJugable vista, mia; string pide = ""; float tPide, tFoto, tDatos, tFrase, tCopia; int nFrase;
        /// <summary>El que se está mirando: SistemaHub lo pone en 3D al centro.</summary>
        public string Mirando { get { return vista != null ? vista.Id : ""; } }
        public bool Guardarropia;

        protected override void Armar()
        {
            Raiz.Add(new DibujoHub((p, w, h) =>
            {   // velo solo a los lados: el centro queda limpio para ver al monito
                float a = Mathf.Min(960f, w * 0.6f), b = Mathf.Min(560f, w * 0.35f); const int n = 6; for (int i = 0; i < n; i++) { float k0 = 1f - i / (float)n, k1 = 1f - (i + 1) / (float)n; p.Velo(a * i / n, 0f, a / n, h, 0x0B0713, Opaco(k0, 0.84f), Opaco(k1, 0.84f)); p.Velo(w - b * (i + 1) / n, 0f, b / n, h, 0x0B0713, Opaco(k1, 0.76f), Opaco(k0, 0.76f)); }
            }, "hb-todo"));

            // izquierda: los 24 y lo que llevas
            codigo = KitHub.Texto("", "el-cod-t tt"); copiado = KitHub.Texto("SALA", "hb-h tt"); copiar = new BotonHub("Copiar", Copiar, "el-cop hb-ambar"); cajaCod = KitHub.Caja("hb-fila el-cod", copiado, codigo, copiar); titulo = KitHub.Texto("¿Quién eres esta noche?", "el-tt tt"); grilla = KitHub.Caja("el-g");
            recI = KitHub.Icono(() => { FichaRecuerdo r = Equipado(); return r != null ? r.Final : "candado"; }, 60f, "el-rec-i"); recN = KitHub.Texto("", "el-rec-n tt"); recQ = KitHub.Texto("", "el-rec-q"); BotonHub rec = new BotonHub("", () => S.AbrirCasilleros(), "el-rec-b"); rec.Add(recI); rec.Add(KitHub.Caja("hb-crece", recN, recQ)); VisualElement cajaRec = KitHub.Caja("el-rec", KitHub.Texto("UN RECUERDO DE OTRA NOCHE", "hb-h tt"), rec);
            VisualElement fila = KitHub.Caja("el-bol-f"); for (int i = 0; i < 3; i++) { int k = i; iconos[k] = KitHub.Icono(() => Perfil.Yo.D.Bolsillos[k], 46f); cosas[k] = KitHub.Texto("", "el-bol-n"); bolsillos[k] = new BotonHub("", () => Mover(k), "el-bol-b" + (k == 2 ? " el-bol-m" : "")); bolsillos[k].Add(iconos[k]); bolsillos[k].Add(cosas[k]); bolsillos[k].Add(KitHub.Texto(k == 2 ? "en la mano" : "bolsillo", "el-bol-d")); fila.Add(bolsillos[k]); }
            VisualElement cajaBol = KitHub.Caja("el-bol", KitHub.Texto("DÓNDE VA CADA COSA · LO DE LA MANO SE CAE", "hb-h tt"), fila); Raiz.Add(KitHub.Panel("el-izq", KitHub.Caja("hb-fila el-ti", titulo, cajaCod), grilla, KitHub.Caja("hb-p el-lleva", cajaRec, cajaBol)));

            // centro: volver, lo que dice y quiénes están
            cajaVuelve = KitHub.Caja("el-vuelve", new BotonHub("Salir al menú", () => S.SalirAlMenu(), "hb-bm")); Raiz.Add(cajaVuelve); frase = KitHub.Texto("", "el-frase-t"); fraseCaja = KitHub.Caja("el-frase", frase); Raiz.Add(fraseCaja);
            cuantos = KitHub.Texto("", "hb-h tt"); VisualElement js = KitHub.Caja("el-js"); for (int i = 0; i < Reglas.MaxJugadores; i++) { Puesto p = new Puesto(); p.Cara = KitHub.Cara(() => p.Ficha, 36f, 10f, "el-j-c"); p.Nombre = KitHub.Texto("", "el-j-n tt"); p.Estado = KitHub.Texto("", "el-j-s"); p.Raiz = KitHub.Caja("el-j", p.Cara, KitHub.Caja("hb-crece", p.Nombre, p.Estado)); js.Add(p.Raiz); puestos.Add(p); } cajaJs = KitHub.Caja("hb-p el-cen", cuantos, js); Raiz.Add(cajaJs);

            // derecha: la ficha
            nombre = KitHub.Texto("", "el-dn tt"); sub = KitHub.Texto("", "el-dt"); casa = KitHub.Texto("", "el-casa-t"); lejos = KitHub.Texto("Queda lejos: ahí solo se llega en Uber", "el-lejos"); poder = KitHub.Texto("", "el-po-n tt"); poderT = KitHub.Texto("", "el-po-t"); miniN = KitHub.Texto("", "el-po-n el-po-m tt"); miniT = KitHub.Texto("", "el-po-t"); ojo = KitHub.Texto("", "el-ojo");
            VisualElement at = KitHub.Caja("el-at"); for (int i = 0; i < 5; i++) { int k = i; barras[k] = new DibujoHub((p, w, h) => { int v = vista != null ? Valor(vista, k) : 0; for (int q = 0; q < 5; q++) p.Redondo(0f, h - (q + 1) * (h / 5f) + 1.5f, w, h / 5f - 3f, 3f, q < v ? KitHub.Mezcla(0xE07A2A, 0xFFD25A, q / 4f) : 0x453E4E); }, "el-a-b"); at.Add(KitHub.Caja("el-a", barras[k], KitHub.Texto(Atributos[k], "el-a-t"))); }
            mini = KitHub.Caja("el-po", KitHub.Texto("SIEMPRE", "el-po-h tt"), miniN, miniT); Raiz.Add(KitHub.Caja("hb-p el-der", nombre, sub, KitHub.Caja("hb-fila el-casa", CasaIcono(), casa), lejos, at, KitHub.Caja("el-po", KitHub.Texto("PODER · Q", "el-po-h tt"), poder, poderT), mini, ojo));
            caer = new BotonHub("CAER", Aceptar, "hb-ambar el-caer tt"); Raiz.Add(caer);
        }
        static float Opaco(float k, float max) { return max * Mathf.SmoothStep(0f, 1f, k * 1.5f); }
        static DibujoHub CasaIcono() { return KitHub.Cuadrado(new DibujoHub((p, w, h) => { p.Mover(0f, 0f, 0f, w / 24f); p.Orilla = KitHub.Pixel; p.Poli(0xFDB43A, 12f, 2f, 23f, 12f, 1f, 12f); p.Redondo(4f, 11f, 16f, 11f, 2f, 0xFDB43A); p.Rect(10f, 15f, 4f, 7f, 0x3A1F0C); }), 22f); }
        static int Valor(FichaJugable f, int k) { return Mathf.Clamp(k == 0 ? f.Velocidad : k == 1 ? f.Aguante : k == 2 ? f.Suerte : k == 3 ? f.Higado : f.Labia, 0, 5); }

        void ArmarCartas()
        {
            if (cartas.Count > 0 || S.Fichas == null) return; foreach (FichaJugable f in S.Fichas.Jugables)
            {
                Carta c = new Carta { F = f }; c.Foto = KitHub.Cara(() => c.F.Id, 0f, 13f, "el-f"); c.Foto.Fondo(KitHub.Mezcla(KitHub.Rgb(f.ColorPelaje, 0x6A5A7A), 0x15101C, 0.45f)); c.Quien = KitHub.Texto("", "el-q tt"); c.Tapa = KitHub.Caja("el-tapa", KitHub.Icono("candado", 34f), c.Quien); c.Foto.Add(c.Tapa); c.Bueno = KitHub.Icono("completo", 24f, "el-bueno"); c.Foto.Add(c.Bueno);
                c.B = new BotonHub("", () => Tocar(c), "el-c"); c.B.Add(c.Foto); c.B.Add(KitHub.Texto(f.Nombre, "el-n tt")); c.B.RegisterCallback<PointerEnterEvent>(e => Mostrar(c.F)); c.B.RegisterCallback<PointerLeaveEvent>(e => Mostrar(Mia())); c.B.RegisterCallback<FocusInEvent>(e => Mostrar(c.F)); grilla.Add(c.B); cartas.Add(c);
            }
            KitHub.Titulos(grilla);
        }
        void Tocar(Carta c)
        {
            if (c.Slot >= 0 && c.Slot != S.MiSlot && c.Adentro) { S.Decir(c.F.Nombre + " ya está adentro. Elige a otro"); return; }          // si todavía no cae, la sala los pone a jugar al cachipún
            S.Elegir(c.F.Id); pide = c.F.Id; tPide = 1.2f; Mostrar(c.F); Refrescar();
        }
        void Mover(int k) { Perfil.Yo.Cambiar(k, k == 2 ? 0 : 2); S.MandarBolsillos(); LlenarCosas(); }
        void Copiar() { GUIUtility.systemCopyBuffer = S.Run != null ? S.Run.Codigo : ""; copiar.text = "¡Listo!"; tCopia = 1.8f; }
        public void Aceptar() { if (Guardarropia) { S.CerrarPantallas(); return; } if (S.Conversando) return; KitHub.Suena("abrir"); S.Caer(); }
        static FichaRecuerdo Equipado() { FichaRecuerdo r = Recuerdos.Buscar(Perfil.Yo.D.Recuerdo); return Perfil.Yo.Tiene(r) ? r : null; }
        FichaJugable Mia() { if (tPide > 0f && pide != "") { FichaJugable f = S.Fichas.Jugable(pide); if (f != null) return f; } return mia; }

        protected override void AlAbrir() { ArmarCartas(); vista = null; tDatos = 0f; titulo.text = Guardarropia ? "¿Te cambias de amigo?" : "¿Quién eres esta noche?"; caer.text = Guardarropia ? "LISTO" : "CAER"; KitHub.Ver(cajaVuelve, !Guardarropia); LlenarCosas(); Refrescar(); Mostrar(Mia() ?? S.Fichas.Jugable(Perfil.Yo.D.Ficha) ?? S.Fichas.Jugables[0]); }

        void LlenarCosas()
        {
            for (int i = 0; i < 3; i++) { KitHub.Poner(cosas[i], KitHub.Cosa(Perfil.Yo.D.Bolsillos[i])); iconos[i].MarkDirtyRepaint(); } FichaRecuerdo r = Equipado(); int n = Perfil.Yo.CuantosFinales; recI.MarkDirtyRepaint();
            KitHub.Poner(recN, r != null ? r.Nombre : n == 0 ? "Todavía ninguno" : "Ninguno"); KitHub.Poner(recQ, (r != null ? r.Que : n == 0 ? "Consigue un final y te llevas algo" : "Toca para elegir. Tienes " + n) + (Perfil.Yo.D.Sifilis ? ". Y arrastras una sífilis" : ""));
        }
        public void PerfilCambio() { if (!Abierta) return; LlenarCosas(); foreach (Carta c in cartas) KitHub.Ver(c.Bueno, Perfil.Yo.D.Buenos.Contains(c.F.Id)); }

        void Mostrar(FichaJugable f)
        {
            if (f == null || f == vista) return; vista = f; nombre.text = f.Nombre; sub.text = f.Titulo; bool sin, le; casa.text = S.DondeVive(f, out sin, out le); KitHub.Ver(lejos, le); poder.text = f.PoderNombre; poderT.text = f.PoderDescripcion; string[] m = SistemaHub.MiniPoderDe != null ? SistemaHub.MiniPoderDe(f.Id) : null; bool hay = m != null && m.Length > 1 && m[0] != ""; KitHub.Ver(mini, hay); if (hay) { miniN.text = m[0]; miniT.text = m[1]; }
            ojo.text = f.Debilidad != "" ? "Ojo: " + f.Debilidad : ""; foreach (DibujoHub d in barras) d.MarkDirtyRepaint(); nFrase = 0; tFrase = 0f; Frase();
        }
        void Frase() { string s = vista != null && vista.Frases.Count > 0 ? vista.Frases[nFrase++ % vista.Frases.Count] : ""; KitHub.Poner(frase, s); KitHub.Ver(fraseCaja, s != ""); }

        void Refrescar()
        {
            EstadoRun r = S.Run; if (r == null) return; bool sala = !string.IsNullOrEmpty(r.Codigo); KitHub.Ver(cajaCod, sala); KitHub.Ver(cajaJs, sala || r.Jugadores.Count > 1); KitHub.Poner(codigo, r.Codigo); JugadorRun yo = S.Jugador(S.MiSlot); FichaJugable f = yo != null ? S.Fichas.Jugable(yo.Ficha) : null; if (f != mia) { bool igual = vista == mia || vista == null; mia = f; if (pide == "" || f != null && f.Id == pide) { pide = ""; tPide = 0f; } if (igual) Mostrar(f); }
            string marca = tPide > 0f && pide != "" ? pide : f != null ? f.Id : "";
            foreach (Carta c in cartas)
            {
                int s = -1; bool ad = false; foreach (JugadorRun j in r.Jugadores) if (j.Ficha == c.F.Id) { s = j.Slot; ad = j.MonitoId != 0; } bool ajena = s >= 0 && s != S.MiSlot; KitHub.Clase(c.B, "el-mia", c.F.Id == marca); if (s != c.Slot || ad != c.Adentro) { c.Slot = s; c.Adentro = ad; KitHub.Ver(c.Tapa, ajena); KitHub.Ver(c.Tapa[0], ad); KitHub.Poner(c.Quien, ajena ? S.NombreDe(s) : ""); } KitHub.Ver(c.Bueno, !ajena && Perfil.Yo.D.Buenos.Contains(c.F.Id));
            }
            int n = 0; foreach (Puesto p in puestos)
            {
                JugadorRun j = n < r.Jugadores.Count ? r.Jugadores[n] : null; n++; bool hay = j != null; string q = hay ? j.Ficha : ""; if (p.Ficha != q) { p.Ficha = q; FichaJugable x = S.Fichas.Jugable(q); p.Cara.Fondo(x != null ? KitHub.Mezcla(KitHub.Rgb(x.ColorPelaje, 0x6A5A7A), 0x15101C, 0.4f) : 0x2C2733u); p.Cara.MarkDirtyRepaint(); } FichaJugable y = S.Fichas.Jugable(q);
                KitHub.Clase(p.Raiz, "el-j-no", !hay); KitHub.Poner(p.Nombre, hay ? j.Slot == S.MiSlot ? "Tú" : S.NombreDe(j.Slot) : "Falta uno"); bool dentro = hay && j.MonitoId != 0; KitHub.Clase(p.Estado, "el-j-si", dentro); string e = y != null ? y.Nombre : "eligiendo"; KitHub.Poner(p.Estado, !hay ? "manda el código" : e + (j.EsBot ? " · máquina" : dentro ? j.Listo ? " · listo" : " · adentro" : " · eligiendo"));
            }
            KitHub.Poner(cuantos, r.Jugadores.Count + (r.Jugadores.Count == 1 ? " CONECTADO" : " CONECTADOS")); bool trabado = S.Conversando && !Guardarropia; if (caer.enabledSelf == trabado) caer.SetEnabled(!trabado);
        }

        public override void Cuadro(float dt)
        {
            base.Cuadro(dt); if (tPide > 0f) tPide -= dt; else pide = ""; if (tCopia > 0f && (tCopia -= dt) <= 0f) copiar.text = "Copiar"; if ((tFrase += dt) > 4.5f) { tFrase = 0f; Frase(); } if ((tDatos -= dt) <= 0f) { tDatos = 0.12f; Refrescar(); }
            if ((tFoto -= dt) <= 0f) { tFoto = 0.2f; foreach (Carta c in cartas) c.Foto.Mirar(); foreach (Puesto p in puestos) p.Cara.Mirar(); } float k = KitHub.Frena(Edad * 3f); KitHub.Alfa(Raiz, k);
        }
    }
}
