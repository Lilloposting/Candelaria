using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Menú principal.</summary>
    public sealed class Menu : Pantalla
    {
        Lienzo sombra; VisualElement tapa, columna, cajaCodigo, cajaAviso; Campo nombre, codigo; Label aviso, letrero, cargando; Boton solo, crear, entrar, ir; float tapado = 1f, tFotos; int pct = -1; bool pideCodigo, conectando, pidioFotos;
        protected override void Armar()
        {
            // detrás va el pueblo en 3D (SistemaPortada). Mientras se arma hay un fondo liso de noche que después se desvanece; a la izquierda queda una sombra para que se lea
            tapa = Ui.Caja("todo", new Lienzo((t, w, h) => { t.Degradado(0f, 0f, w, h * 0.72f, new Tinta(6, 5, 20), new Tinta(30, 20, 50)); t.Degradado(0f, h * 0.72f, w, h * 0.28f, new Tinta(30, 20, 50), new Tinta(66, 34, 58)); }, "todo"), cargando = Ui.Texto("", "menu-ca"));
            sombra = new Lienzo((t, w, h) => { Tinta n = new Tinta(8, 6, 18, 226), z = n.Con(0f); t.Degradado(0f, 0f, w * 0.30f, h, n, n.Con(0.86f), n.Con(0.86f), n); t.Degradado(w * 0.30f, 0f, w * 0.26f, h, n.Con(0.86f), z, z, n.Con(0.86f)); }, "todo"); Raiz.Add(Ui.Panel("todo", tapa, sombra));
            letrero = Ui.Texto("CANDELARIA", "menu-t tt"); nombre = new Campo(16, "menu-n"); nombre.SetValueWithoutNotify(J.Opciones.Nombre); nombre.RegisterValueChangedCallback(e => { J.Opciones.Nombre = (e.newValue ?? "").Trim(); }); nombre.RegisterCallback<FocusOutEvent>(e => J.Opciones.Guardar());
            codigo = new Campo(21, "menu-cod"); codigo.SetValueWithoutNotify(J.Opciones.UltimoCodigo); ir = new Boton("Entrar", Entrar, "b-ambar menu-ir"); cajaCodigo = Ui.Caja("menu-cc", Ui.Texto("Código de la sala, o la IP si están en la misma red", "menu-l"), Ui.Caja("fila", codigo, ir)); Ui.Ver(cajaCodigo, false);
            solo = new Boton("Jugar solo", () => { Guardar(); J.JugarSolo(); }, "b-g b-ambar"); crear = new Boton("Crear sala", () => { Guardar(); J.CrearSala(J.Online != null && J.Online.Problema != ""); }, "b-g"); entrar = new Boton("Entrar con código", () => { pideCodigo = !pideCodigo; Ui.Ver(cajaCodigo, pideCodigo); if (pideCodigo) U.Foco(codigo); }, "b-g");
            aviso = Ui.Texto("", "menu-a-t"); cajaAviso = Ui.Caja("menu-a", Ui.Icono("peligro", 24f, "", new Tinta(253, 180, 58)), aviso); Ui.Ver(cajaAviso, false);
            columna = Ui.Panel("menu-c", letrero, Ui.Texto("Son las 4:07 y hay que volver a la casa", "menu-s"), Ui.Caja("menu-nc", Ui.Texto("¿Quién eres?", "menu-l"), nombre), solo, crear, entrar, cajaCodigo, Ui.Caja("fila menu-fi", new Boton("Opciones", () => U.Pausa.SoloOpciones(), "b-m menu-1"), new Boton("Cómo se juega", () => U.Pausa.SoloAyuda(), "b-m")), new Boton("Salir", () => { J.Opciones.Guardar(); Application.Quit(); }, "b-l"), cajaAviso); Raiz.Add(columna);
        }
        void Guardar() { J.Opciones.Nombre = (nombre.value ?? "").Trim(); J.Opciones.Guardar(); J.Aviso = ""; }
        void Entrar() { string c = (codigo.value ?? "").Trim().ToUpperInvariant(); if (c == "") { J.Aviso = "Escribe el código que te mandaron"; return; } Guardar(); J.EntrarSala(c); }
        public void Atras() { if (pideCodigo) { pideCodigo = false; Ui.Ver(cajaCodigo, false); U.SoltarFoco(); } }
        protected override void AlAbrir() { tapado = U.Hay3D ? 0f : 1f; Tapar(); U.Foco(solo); }
        void Tapar() { Ui.Ver(tapa, tapado > 0f); Ui.Alfa(tapa, tapado); }
        protected override void AlCerrar() { U.SoltarFoco(); }
        public override void Cuadro(float dt)
        {
            float meta = U.Hay3D ? 0f : 1f; if (tapado != meta) { tapado = Mathf.MoveTowards(tapado, meta, dt * 1.4f); Tapar(); } SistemaPortada po = SistemaPortada.Yo; float av = po != null && po.Avance != null ? po.Avance() : 1f; int p = av < 1f ? Mathf.Min(99, (int)(av * 100f)) : -1; if (p != pct) { pct = p; cargando.text = p < 0 ? "" : "Armando el pueblo… " + p + "%"; }
            if (!pidioFotos) { tFotos += dt; if (tFotos > (po != null && po.Avance != null ? 60f : 2f) || U.Hay3D) { pidioFotos = true; U.Fotos.Precargar(); } }        // las caras del lobby se sacan mientras el jugador mira el menú
            bool c = J.Conectando; if (c != conectando) { conectando = c; solo.SetEnabled(!c); crear.SetEnabled(!c); entrar.SetEnabled(!c); ir.SetEnabled(!c); } string a = J.Aviso ?? ""; Ui.Ver(cajaAviso, a != ""); Ui.Poner(aviso, a); if (Campo.Escribiendo && pideCodigo && SistemaUI.Entrar && codigo.value != "") Entrar();
        }
    }

    /// <summary>Pausa, opciones y ayuda. También se abre desde el menú principal.</summary>
    public sealed class Pausa : Pantalla
    {
        VisualElement menu, opciones, ayuda; bool suelta; Label calidad, sigue; Boton volverLobby;
        public override bool Ocupa { get { return true; } }
        static readonly string[] calidades = { "Baja", "Media", "Alta", "Ultra" };
        protected override void Armar()
        {
            volverLobby = new Boton("Volver al lobby", () => { U.Mandar("lobby"); Cerrar(); }, "b-g"); menu = Ui.Panel("panel pausa", Ui.Texto("PAUSA", "pa-t tt"), sigue = Ui.Texto("", "pa-s"), new Boton("Seguir", Cerrar, "b-g b-ambar"), volverLobby, new Boton("Opciones", () => Ver(1), "b-g"), new Boton("Cómo se juega", () => Ver(2), "b-g"), new Boton("Salir al menú", () => { Cerrar(); J.CerrarPartida(); }, "b-g b-rojo"));
            Opciones o = J.Opciones; VisualElement v = Ui.Caja("op-l"); Barra(v, "Volumen", 0f, 1f, 0.05f, o.Volumen, n => o.Volumen = n, Por); Barra(v, "Música", 0f, 1f, 0.05f, o.VolumenMusica, n => o.VolumenMusica = n, Por); Barra(v, "Sensibilidad del mouse", 0.2f, 3f, 0.05f, o.Sensibilidad, n => o.Sensibilidad = n, x => x.ToString("0.00")); Barra(v, "Qué tan curado se ve", 0f, 1f, 0.05f, o.Curadera, n => o.Curadera = n, Por); Barra(v, "Campo de visión", 45f, 90f, 1f, o.Fov, n => o.Fov = n, x => x.ToString("0") + "°");
            calidad = Ui.Texto(calidades[Mathf.Clamp(o.Calidad, 0, 3)], "op-v op-cal tt"); v.Add(Ui.Caja("fila op-f", Ui.Texto("Gráficas", "op-n"), new Boton("<", () => Calidad(-1), "op-b"), calidad, new Boton(">", () => Calidad(1), "op-b"))); Marca(v, "Invertir el eje vertical", () => o.InvertirY, x => o.InvertirY = x); Marca(v, "Pantalla completa", () => o.PantallaCompleta, x => o.PantallaCompleta = x);
            opciones = Ui.Panel("panel opciones", Ui.Texto("OPCIONES", "pa-t tt"), v, new Boton("Listo", Atras, "b-g b-ambar")); VisualElement g = Ui.Caja("ay-g"); string[] c = Textos.ComoSeJuega; for (int i = 0; i + 2 < c.Length; i += 3) g.Add(Ui.Caja("ay-c", Ui.Icono(c[i], 46f, "", new Tinta(253, 180, 58)), Ui.Caja("crece ay-x", Ui.Texto(c[i + 1], "ay-t tt"), Ui.Texto(Textos.ConTeclas(c[i + 2]), "ay-s"))));
            VisualElement k = Ui.Caja("ay-k"); foreach (string[] x in new[] { new[] { "mover", "Moverse" }, new[] { "correr", "Correr" }, new[] { "saltar", "Saltar y trepar" }, new[] { "agachar", "Agacharse" }, new[] { "usar", "Usar" }, new[] { "golpe", "Empujar" }, new[] { "item", "Usar item" }, new[] { "botar", "Botar item" }, new[] { "poder", "Tu poder" }, new[] { "linterna", "Linterna" }, new[] { "casillas", "Elegir item" }, new[] { "celular", "Celular" }, new[] { "mapa", "Mapa" }, new[] { "marcar", "Marcar lo que miras" }, new[] { "chat", "Chat" }, new[] { "frases", "Frases" }, new[] { "bailes", "Bailar" }, new[] { "guardar", "Guardar en el bolsillo" }, new[] { "plata", "Pasar una luca" }, new[] { "pausa", "Pausa" } }) k.Add(Ui.Caja("fila ay-kf", Ui.Tecla(Textos.Tecla(x[0]), "tecla-l"), Ui.Texto(x[1], "ay-kt")));
            ayuda = Ui.Panel("panel ayuda", Ui.Texto("CÓMO SE JUEGA", "pa-t tt"), g, k, new Boton("Ya, caché", Atras, "b-g b-ambar")); Raiz.Add(Ui.Panel("velo centro", menu, opciones, ayuda));
        }
        static string Por(float x) { return Mathf.RoundToInt(x * 100f) + "%"; }
        void Barra(VisualElement en, string nombre, float a, float b, float paso, float v, System.Action<float> pon, System.Func<float, string> fmt) { Label n = Ui.Texto(fmt(v), "op-v tt"); en.Add(Ui.Caja("fila op-f", Ui.Texto(nombre, "op-n"), new Deslizador(a, b, paso, v, x => { pon(x); n.text = fmt(x); cambio = true; }), n)); }
        void Marca(VisualElement en, string nombre, System.Func<bool> lee, System.Action<bool> pon) { Boton b = null; b = new Boton(lee() ? "Sí" : "No", () => { pon(!lee()); b.text = lee() ? "Sí" : "No"; Ui.Clase(b, "op-si", lee()); U.Opcion(); }, "op-m"); Ui.Clase(b, "op-si", lee()); en.Add(Ui.Caja("fila op-f", Ui.Texto(nombre, "op-n"), b)); }
        void Calidad(int d) { Opciones o = J.Opciones; o.Calidad = Mathf.Clamp(o.Calidad + d, 0, 3); calidad.text = calidades[o.Calidad]; U.Opcion(); }
        bool cambio; float tCambio;
        void Ver(int k) { Ui.Ver(menu, k == 0); Ui.Ver(opciones, k == 1); Ui.Ver(ayuda, k == 2); }
        public void SoloOpciones() { suelta = true; Abrir(); Ver(1); }
        public void SoloAyuda() { suelta = true; Abrir(); Ver(2); }
        public void Atras() { if (Ui.SeVe(menu) || suelta) Cerrar(); else Ver(0); }
        protected override void AlAbrir() { if (!suelta) { Ver(0); sigue.text = U.P is PartidaLocal && string.IsNullOrEmpty(U.Run != null ? U.Run.Codigo : "") ? "La noche te espera" : "El resto sigue caminando"; Ui.Ver(volverLobby, U.P != null && U.P.SoyAnfitrion && U.Run != null && U.Run.Fase == Fase.Final); } Ui.Sonar("abrir"); }
        protected override void AlCerrar() { suelta = false; if (cambio) { cambio = false; U.Opcion(); } U.SoltarFoco(); Ui.Sonar("cerrar"); }
        public override void Cuadro(float dt) { if (!cambio) { tCambio = 0f; return; } tCambio += dt; if (tCambio > 0.25f) { cambio = false; tCambio = 0f; U.Opcion(); } }
    }
}
