using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>Los casilleros: qué recuerdo te llevas esta noche. Uno por persona; los que no tienes dicen cómo se consiguen.</summary>
    internal sealed class PantallaCasilleros : PantallaHub
    {
        sealed class Casillero { public FichaRecuerdo R; public BotonHub B; public Label Que; public DibujoHub I; }
        readonly List<Casillero> todos = new List<Casillero>(); Label cuantos, pie;
        protected override void Armar()
        {
            VisualElement g = KitHub.Caja("cas-g"); foreach (FichaRecuerdo r in Recuerdos.Todos)
            {
                Casillero c = new Casillero { R = r, Que = KitHub.Texto("", "cas-q") }; c.I = KitHub.Icono(() => Perfil.Yo.Tiene(c.R) ? c.R.Final : "candado", 50f, "cas-ic"); c.B = new BotonHub("", () => Tocar(c), "cas-b"); c.B.Add(KitHub.Caja("cas-i", c.I, KitHub.Caja("hb-crece", KitHub.Texto(r.Nombre, "cas-n tt"), c.Que))); g.Add(c.B); todos.Add(c);
            }
            cuantos = KitHub.Texto("", "pa-s"); pie = KitHub.Texto("", "pa-s hb-crece"); Raiz.Add(KitHub.Panel("hb-todo pa-v", KitHub.Panel("pa-p cas-p", KitHub.Caja("hb-fila pa-ca", KitHub.Caja("", KitHub.Texto("Tus recuerdos", "pa-t tt"), cuantos), new BotonHub("Cerrar", () => S.CerrarCasilleros(), "pa-x")), g, KitHub.Caja("hb-fila cas-pie", pie, new BotonHub("Salir sin recuerdo", () => { S.Equipar(""); Llenar(); }, "hb-bm")))));
        }
        void Tocar(Casillero c) { if (!Perfil.Yo.Tiene(c.R)) { KitHub.Suena("fallo"); return; } S.Equipar(Perfil.Yo.D.Recuerdo == c.R.Id ? "" : c.R.Id); KitHub.Suena("acierto"); Llenar(); }
        protected override void AlAbrir() { Llenar(); }
        void Llenar()
        {
            int n = 0; foreach (Casillero c in todos)
            {
                bool si = Perfil.Yo.Tiene(c.R), puesto = si && Perfil.Yo.D.Recuerdo == c.R.Id; if (si) n++; FichaFinal f = Finales.Buscar(c.R.Final); KitHub.Clase(c.B, "cas-no", !si); KitHub.Clase(c.B, "cas-si", puesto); KitHub.Poner(c.Que, si ? c.R.Que : f != null ? "Te falta: " + f.Titulo : ""); c.I.MarkDirtyRepaint();
            }
            KitHub.Poner(cuantos, n + " de " + todos.Count + ". Te puedes llevar uno por noche."); KitHub.Poner(pie, Perfil.Yo.D.Sifilis ? "Traes una sífilis de otra noche: se te pega sola hasta que pases por la farmacia." : "Algunos funcionan solos y otros se usan con un botón. Ninguno es obligatorio.");
        }
    }

    /// <summary>El muro de fotos: todos los finales. A color los que tienes; en gris los que faltan, con una pista.</summary>
    internal sealed class PantallaMuro : PantallaHub
    {
        sealed class Foto { public FichaFinal F; public BotonHub B; public FotoHub I; public Label N; }
        readonly List<Foto> fotos = new List<Foto>(); FotoHub grande; Label cuantos, titulo, texto, recN, recQ, tipo; DibujoHub recI; VisualElement cajaRec; Foto vista; float tFoto;
        protected override void Armar()
        {
            VisualElement g = KitHub.Caja("mu-g"); foreach (string id in Pv.AtlasHub.Finales)
            {
                FichaFinal f = Finales.Buscar(id); if (f == null) continue; Foto x = new Foto { F = f, N = KitHub.Texto("", "mu-n") }; x.I = new FotoHub(() => S.Atlas, 3f, "mu-i").Pedazo(Pv.AtlasHub.Uv(id)); x.B = new BotonHub("", () => Mostrar(x), "mu-f"); x.B.Add(KitHub.Caja("mu-m", x.I, x.N)); x.B.RegisterCallback<PointerEnterEvent>(e => Mostrar(x)); g.Add(x.B); fotos.Add(x);
            }
            grande = new FotoHub(() => S.Atlas, 16f, "mu-gr"); titulo = KitHub.Texto("", "mu-dt tt"); tipo = KitHub.Texto("", "pa-s"); texto = KitHub.Texto("", "mu-dx"); recI = KitHub.Icono(() => vista != null && Perfil.Yo.D.Tiene(vista.F.Id) ? vista.F.Id : "candado", 46f, "cas-ic"); recN = KitHub.Texto("", "mu-re-n tt"); recQ = KitHub.Texto("", "mu-re-q"); cajaRec = KitHub.Caja("hb-fila mu-re", recI, KitHub.Caja("hb-crece", recN, recQ)); cuantos = KitHub.Texto("", "pa-s");
            Raiz.Add(KitHub.Panel("hb-todo pa-v", KitHub.Panel("pa-p mu-p", KitHub.Caja("hb-fila pa-ca", KitHub.Caja("", KitHub.Texto("Amanecimos en…", "pa-t tt"), cuantos), new BotonHub("Cerrar", () => S.CerrarPantallas(), "pa-x")), KitHub.Caja("mu-c", g, KitHub.Caja("mu-d", grande, titulo, tipo, texto, cajaRec)))));
        }
        protected override void AlAbrir()
        {
            foreach (Foto x in fotos) { bool si = Perfil.Yo.D.Tiene(x.F.Id); KitHub.Clase(x.B, "mu-no", !si); KitHub.Poner(x.N, si ? x.F.Titulo : "¿?"); x.I.Tinte(si ? 0xFFFFFFu : 0x3A3644u).Mirar(); } KitHub.Poner(cuantos, Perfil.Yo.CuantosFinales + " de " + fotos.Count + " finales · " + Perfil.Yo.CuantosHuevos + " de " + MedidasHub.Huevos.Length + " secretos de la disco · " + Mathf.Min(24, Perfil.Yo.D.Buenos.Count) + " de 24 amigos con final bueno");
            Foto p = null; foreach (Foto x in fotos) if (p == null && Perfil.Yo.D.Tiene(x.F.Id)) p = x; vista = null; Mostrar(p ?? fotos[0]);
        }
        void Mostrar(Foto x)
        {
            if (x == vista) return; vista = x; bool si = Perfil.Yo.D.Tiene(x.F.Id); foreach (Foto y in fotos) KitHub.Clase(y.B, "mu-si", y == x); grande.Pedazo(Pv.AtlasHub.Uv(x.F.Id)).Tinte(si ? 0xFFFFFFu : 0x3A3644u).Mirar(); KitHub.Poner(titulo, si ? x.F.Titulo : "Todavía no"); int v; Perfil.Yo.D.Finales.TryGetValue(x.F.Id, out v); string t = x.F.Tipo == TipoFinal.Bueno ? x.F.Dificil ? "Final bueno y difícil" : "Final bueno" : x.F.Tipo == TipoFinal.Regular ? "Final más o menos" : x.F.Tipo == TipoFinal.Malo ? "Final malo" : "Final especial";
            KitHub.Poner(tipo, si ? t + (v > 1 ? " · " + v + " veces" : " · una vez") : t); KitHub.Poner(texto, si ? "" : "Pista: " + x.F.Pista); FichaRecuerdo r = Recuerdos.Buscar(x.F.Recuerdo); KitHub.Ver(cajaRec, r != null); if (r != null) { KitHub.Poner(recN, si ? r.Nombre : "Deja un recuerdo"); KitHub.Poner(recQ, si ? r.Que : "Lo sabrás cuando te pase"); recI.MarkDirtyRepaint(); }
        }
        public override void Cuadro(float dt) { base.Cuadro(dt); if ((tFoto -= dt) > 0f) return; tFoto = 0.3f; foreach (Foto x in fotos) x.I.Mirar(); grande.Mirar(); }
    }

    /// <summary>El VIP: qué tan brava viene la noche. Decide el anfitrión; los demás miran.</summary>
    internal sealed class PantallaVip : PantallaHub
    {
        static readonly string[] Bravura = { "Piola", "Normal", "Brava" }, BravuraQue = { "Menos gente que te corretee. Para enseñarle a alguien.", "Como siempre: a veces llegas.", "Todas salieron hoy. Suerte." };
        // mismo orden que los bits de Modificador
        static readonly string[] Mods = { "Corte de luz", "Lluvia", "Niebla", "Partido en el CDA", "Control de pacos", "Puente cortado", "Noche de minas", "Uber caro", "Quiltros", "Velatón" };
        readonly List<BotonHub> bravos = new List<BotonHub>(), mods = new List<BotonHub>(), amigos = new List<BotonHub>(); BotonHub azarMods, azarAmigos; Label quien, bravuraQue; readonly Dictionary<string, float> v = new Dictionary<string, float> { { "bravura", 1f }, { "mods", -1f }, { "amigos", -1f } };
        protected override void Armar()
        {
            quien = KitHub.Texto("", "pa-s"); bravuraQue = KitHub.Texto("", "pa-s"); VisualElement a = KitHub.Caja("vip-f"), b = KitHub.Caja("vip-f"), c = KitHub.Caja("vip-f"); for (int i = 0; i < 3; i++) { int k = i; BotonHub x = new BotonHub(Bravura[k], () => Poner("bravura", k), "vip-b vip-a tt"); a.Add(x); bravos.Add(x); }
            azarMods = new BotonHub("Al azar", () => Poner("mods", -1f), "vip-b"); b.Add(azarMods); for (int i = 0; i < Mods.Length; i++) { int k = i; BotonHub x = new BotonHub(Mods[k], () => { int m = Mathf.Max(0, (int)v["mods"]) ^ 1 << k; Poner("mods", m); }, "vip-b"); b.Add(x); mods.Add(x); }
            azarAmigos = new BotonHub("Los que caigan", () => Poner("amigos", -1f), "vip-b"); c.Add(azarAmigos); for (int i = 0; i <= 7; i++) { int k = i; BotonHub x = new BotonHub(k == 0 ? "Nadie" : k.ToString(), () => Poner("amigos", k), "vip-b vip-n"); c.Add(x); amigos.Add(x); }
            Raiz.Add(KitHub.Panel("hb-todo pa-v", KitHub.Panel("pa-p vip-p", KitHub.Caja("hb-fila pa-ca", KitHub.Caja("", KitHub.Texto("Cómo viene la noche", "pa-t tt"), quien), new BotonHub("Cerrar", () => S.CerrarPantallas(), "pa-x")), KitHub.Texto("QUÉ TAN BRAVA", "vip-l tt"), a, bravuraQue, KitHub.Texto("QUÉ PASA AFUERA", "vip-l tt"), b, KitHub.Texto("AMIGOS DE LA MÁQUINA", "vip-l tt"), c)));
        }
        public void Limpiar() { v["bravura"] = 1f; v["mods"] = v["amigos"] = -1f; }
        /// <summary>La sala avisó cómo quedó una opción.</summary>
        public void Llego(string clave, float n) { if (v.ContainsKey(clave)) { v[clave] = n; Pintar(); } }
        void Poner(string clave, float n) { if (!S.SoyAnfitrion) { S.Decir("Eso lo decide el anfitrión"); return; } v[clave] = n; S.Mandar("opcion", 0, n, clave); Pintar(); }
        protected override void AlAbrir() { Pintar(); }
        void Pintar()
        {
            KitHub.Poner(quien, S.SoyAnfitrion ? "Eres el anfitrión: tú mandas" : "Lo decide el anfitrión. Tú, a mirar"); int b = Mathf.Clamp((int)v["bravura"], 0, 2); KitHub.Poner(bravuraQue, BravuraQue[b]); for (int i = 0; i < 3; i++) KitHub.Clase(bravos[i], "vip-si", i == b); int m = (int)v["mods"], a = (int)v["amigos"]; KitHub.Clase(azarMods, "vip-si", m < 0); for (int i = 0; i < mods.Count; i++) KitHub.Clase(mods[i], "vip-si", m >= 0 && (m & 1 << i) != 0); KitHub.Clase(azarAmigos, "vip-si", a < 0); for (int i = 0; i < amigos.Count; i++) KitHub.Clase(amigos[i], "vip-si", a == i);
        }
    }

    /// <summary>
    /// Al otro día: dónde amaneció cada uno, los números, los premios, las estrellas y el recuerdo nuevo. A la derecha no hay nada escrito encima:
    /// se ve el muro de la disco en 3D con la foto que te acabas de ganar.
    /// </summary>
    internal sealed class PantallaResumen : PantallaHub
    {
        VisualElement lista, premios, cajaRec, cajaMio, numeros, panel; Label titular, recH, recN, recQ, mioH, mioT, mioX, nuevo, cuenta; DibujoHub estrellas, recI; BotonHub otra, lobby, equipar; readonly List<FotoHub> caras = new List<FotoHub>(); readonly List<VisualElement> filas = new List<VisualElement>(); float tDatos, tFoto; string huella = ""; int nEstrellas; FichaRecuerdo rec;
        protected override void Armar()
        {
            titular = KitHub.Texto("", "re-t tt"); estrellas = new DibujoHub((p, w, h) => { for (int i = 0; i < 3; i++) { float k = KitHub.Rebote((Edad - 0.7f - i * 0.28f) * 3.2f), x = w / 6f + i * w / 3f; p.Estrella(x, h * 0.54f, h * 0.45f, 0x453E4E); if (i < nEstrellas && k > 0f) p.Estrella(x, h * 0.54f, h * 0.45f * k, 0xFDB43A); } }, "re-es"); lista = KitHub.Rollo("re-lista"); numeros = KitHub.Caja("re-nu"); premios = KitHub.Rollo("re-lista re-pr");
            recH = KitHub.Texto("RECUERDO NUEVO", "re-rec-h tt"); recN = KitHub.Texto("", "re-rec-n tt"); recQ = KitHub.Texto("", "re-rec-q"); recI = KitHub.Icono(() => rec != null ? rec.Final : "", 72f, "cas-ic"); equipar = new BotonHub("Llevarlo la próxima", () => { if (rec == null) return; S.Equipar(rec.Id); KitHub.Suena("acierto"); Pintar(); }, "re-rec-b hb-ambar"); cajaRec = KitHub.Caja("hb-fila re-rec", recI, KitHub.Caja("hb-crece", recH, recN, recQ, equipar));
            otra = new BotonHub("Otra noche", () => S.Mandar("empezar"), "re-b hb-ambar"); lobby = new BotonHub("Volver a la disco", () => S.Mandar("lobby"), "re-b"); cuenta = KitHub.Texto("", "re-cu");
            panel = KitHub.Panel("re-p", KitHub.Caja("hb-fila", KitHub.Caja("hb-crece", KitHub.Texto("AL OTRO DÍA", "re-h tt"), titular), estrellas), KitHub.Caja("re-c", KitHub.Caja("re-iz", KitHub.Texto("DÓNDE AMANECIÓ CADA UNO", "hb-h tt"), lista, numeros), KitHub.Caja("re-de", cajaRec, KitHub.Texto("PREMIOS", "hb-h tt"), premios)), KitHub.Caja("hb-fila re-pie", otra, lobby, new BotonHub("Salir al menú", () => S.SalirAlMenu(), "re-b"), cuenta)); Raiz.Add(panel);
            nuevo = KitHub.Texto("FINAL NUEVO", "re-mio-n tt"); mioH = KitHub.Texto("TU FINAL", "re-mio-h tt"); mioT = KitHub.Texto("", "re-mio-t tt"); mioX = KitHub.Texto("", "re-mio-x"); cajaMio = KitHub.Caja("re-mio", KitHub.Caja("re-mio-p", nuevo, mioH, mioT, mioX)); Raiz.Add(cajaMio);
        }
        protected override void AlAbrir() { huella = ""; tDatos = 0f; rec = null; foreach (string id in Perfil.Yo.Nuevos) { FichaFinal f = Finales.Buscar(id); FichaRecuerdo r = f != null ? Recuerdos.Buscar(f.Recuerdo) : null; if (r != null && (rec == null || f.Tipo == TipoFinal.Especial || f.Dificil)) rec = r; } Pintar(); KitHub.Suena("gano"); }

        void Pintar()
        {
            EstadoRun r = S.Run; if (r == null) return; nEstrellas = Mathf.Max(0, Perfil.Yo.Estrellas); KitHub.Ver(estrellas, Perfil.Yo.Estrellas >= 0); KitHub.Ver(cajaRec, rec != null); if (rec != null) { KitHub.Poner(recN, rec.Nombre); KitHub.Poner(recQ, rec.Que); recI.MarkDirtyRepaint(); bool puesto = Perfil.Yo.D.Recuerdo == rec.Id; KitHub.Ver(equipar, rec.Id != "sifilis"); equipar.text = puesto ? "Va contigo" : "Llevarlo la próxima"; int mas = Perfil.Yo.Nuevos.Count - 1; KitHub.Poner(recH, mas > 0 ? "RECUERDO NUEVO · Y " + mas + " MÁS EN LOS CASILLEROS" : "RECUERDO NUEVO"); }
            FichaFinal m = Finales.Buscar(Perfil.Yo.Ultimo); KitHub.Ver(cajaMio, m != null); if (m != null) { KitHub.Poner(mioT, m.Titulo); int v; Perfil.Yo.D.Finales.TryGetValue(m.Id, out v); bool nu = Perfil.Yo.Nuevos.Contains(m.Id); KitHub.Ver(nuevo, nu); string ex = ""; foreach (string id in Perfil.Yo.Nuevos) { FichaFinal f = Finales.Buscar(id); if (f != null && f.Tipo == TipoFinal.Especial) ex += (ex == "" ? "Y además: " : ", ") + f.Titulo; } KitHub.Poner(mioX, ex != "" ? ex : nu ? "Van " + Perfil.Yo.CuantosFinales + " de " + Finales.Todos.Length : "Van " + v + " veces"); }
            // huella: si nada cambió no se rehace la lista
            string h = r.Titular + "|" + r.Premios.Count; foreach (AmanecioHub a in S.Amanecidos) h += "|" + a.Id + a.Donde + a.Causa; if (h == huella) return; huella = h; KitHub.Poner(titular, string.IsNullOrEmpty(r.Titular) ? "Amanecieron repartidos" : r.Titular); lista.Clear(); caras.Clear(); filas.Clear();
            foreach (AmanecioHub a in S.Amanecidos)
            {
                AmanecioHub x = a; FotoHub c = KitHub.Cara(() => x.Ficha.Id, 48f, 12f, "cas-ic"); c.Fondo(KitHub.Mezcla(KitHub.Rgb(x.Ficha.ColorPelaje, 0x6A5A7A), 0x15101C, 0.3f)); caras.Add(c); FichaFinal f = x.Final; int pu = f != null && x.Termino ? Finales.Puntos(f, x.Donde, S.Mundo) : 0; bool yo = x.Slot >= 0 && x.Slot == S.MiSlot; string n = x.Slot >= 0 ? S.NombreDe(x.Slot) : x.Ficha.Nombre;
                VisualElement v = KitHub.Caja("re-j" + (yo ? " re-yo" : ""), c, KitHub.Caja("hb-crece", KitHub.Texto(n == x.Ficha.Nombre ? n : n + " (" + x.Ficha.Nombre + ")", "re-j-n tt"), KitHub.Texto(S.Contar(x), "re-j-x")), new DibujoHub((p, w, al) => { for (int i = 0; i < 3; i++) p.Estrella(w / 6f + i * w / 3f, al * 0.54f, al * 0.42f, i < pu ? 0xFDB43Au : 0x453E4Eu); }, "re-j-p")); KitHub.Titulos(v); lista.Add(v); filas.Add(v);
            }
            numeros.Clear(); Numero(S.Paradas.ToString(), S.Paradas == 1 ? "parada tuya" : "paradas tuyas"); Numero(S.Costalazos.ToString(), "costalazos"); Numero(r.Vaca.ToString(), r.Vaca == 1 ? "luca de vuelto" : "lucas de vuelto"); Numero("#" + r.Numero, "noche"); KitHub.Titulos(numeros);
            premios.Clear(); foreach (string s in r.Premios) { string[] p = KitHub.Partes(s, 3); int sl; int.TryParse(p[0], out sl); JugadorRun j = S.Jugador(sl); string q = j != null ? j.Ficha : ""; FotoHub c = KitHub.Cara(() => q, 44f, 11f, "cas-ic"); caras.Add(c); VisualElement v = KitHub.Caja("hb-fila re-pre", c, KitHub.Caja("hb-crece", KitHub.Texto(p[1], "re-pre-n tt"), KitHub.Texto(p[2], "re-pre-x"))); KitHub.Titulos(v); premios.Add(v); } if (r.Premios.Count == 0) premios.Add(KitHub.Texto("Hoy nadie se lució", "re-pre-x"));
        }
        void Numero(string a, string b) { numeros.Add(KitHub.Caja("re-n", KitHub.Texto(a, "re-n1 tt"), KitHub.Texto(b, "re-n2"))); }
        public override void Cuadro(float dt)
        {
            base.Cuadro(dt); if (Edad < 2.5f) estrellas.MarkDirtyRepaint(); if ((tFoto -= dt) <= 0f) { tFoto = 0.2f; foreach (FotoHub f in caras) f.Mirar(); }
            if ((tDatos -= dt) <= 0f) { tDatos = 0.35f; Pintar(); bool a = S.SoyAnfitrion; KitHub.Ver(otra, a); KitHub.Ver(lobby, a); int q = S.Run != null ? Mathf.Max(0, Mathf.CeilToInt(45f - S.Run.TFase)) : 0; KitHub.Poner(cuenta, a ? "A la disco en " + q + " s" : "Esperando al anfitrión · " + q + " s"); }
            float k = KitHub.Frena(Edad * 2.2f); KitHub.Mover(panel, (1f - k) * -240f, 0f); KitHub.Alfa(panel, k); for (int i = 0; i < filas.Count; i++) { float z = Mathf.Clamp01((Edad - 0.35f - i * 0.12f) * 5f); if (Edad < 3f) { KitHub.Alfa(filas[i], z); KitHub.Mover(filas[i], (1f - KitHub.Frena(z)) * -50f, 0f); } } KitHub.Alfa(cajaMio, Mathf.Clamp01((Edad - 1.4f) * 3f));
        }
    }
}
