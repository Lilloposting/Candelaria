using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>El celular: mapa, Uber, WhatsApp, Instagram, Tinder y las fichas del grupo. Hay que llevarlo encima (en un bolsillo o en la mano). Gasta batería (lo cuenta la sala con el mensaje "telefono").</summary>
    public sealed class Celular : Pantalla
    {
        sealed class Mensaje { public string Quien, Txt, Hora; public bool Mio; }
        sealed class Conversa { public string App, Titulo; public readonly List<Mensaje> M = new List<Mensaje>(); public int Nuevos; }
        /// <summary>Una app del celular. AgregarApp enchufa las de otros sistemas o reemplaza una de estas por su Id.</summary>
        public sealed class App { public string Id = "", Nombre = "", Icono = "poder"; public VisualElement Vista; public Action AlAbrir; public Action<float> Cuadro; internal Boton Tab; internal Label Globo; }
        const string Grupo = "Vuelta de Cande"; readonly List<App> apps = new List<App>(); const int Mapa = 0, Uber = 1, Wa = 2, Insta = 3, Tinder = 4, Fichas = 5;
        /// <summary>Agrega una app a la barra (o cambia la que tenga ese id). La vista ocupa toda la pantalla del celular; cuadro se llama solo mientras se ve.</summary>
        public App AgregarApp(string id, string nombre, string icono, VisualElement vista, Action alAbrir = null, Action<float> cuadro = null)
        {
            App a = apps.Find(x => x.Id == id); bool nueva = a == null; if (nueva) { a = new App { Id = id }; apps.Add(a); a.Tab = new Boton("", () => Ir(apps.IndexOf(a)), "cel-tab"); a.Tab.Add(Ui.Icono(() => a.Icono, 26f, "", () => apps.IndexOf(a) == app ? new Tinta(253, 180, 58) : new Tinta(253, 243, 214, 170))); a.Tab.Add(Ui.Texto(nombre, "cel-tab-t")); a.Globo = Ui.Texto("", "cel-g tt"); a.Tab.Add(a.Globo); Ui.Ver(a.Globo, false); barra.Add(a.Tab); } else if (a.Vista != null) a.Vista.RemoveFromHierarchy();
            a.Nombre = nombre; a.Icono = icono; a.Vista = vista; a.AlAbrir = alAbrir; a.Cuadro = cuadro; cuerpo.Insert(0, vista); Ui.Ver(vista, Abierta && apps.IndexOf(a) == app); U.Titulos(a.Tab); U.Titulos(vista); return a;
        }
        /// <summary>Número rojo sobre una app; 0 lo esconde.</summary>
        public void Avisos(string id, int cuantos) { App a = apps.Find(x => x.Id == id); if (a == null) return; Ui.Ver(a.Globo, cuantos > 0); Ui.Poner(a.Globo, cuantos.ToString()); }
        VisualElement marco, cuerpo, barra; Label txtHora, txtBat, txtTitulo, txtSin, txtSin2; VisualElement sinBat; Lienzo icoSin; bool sinCelular; int app = 2; float tAbre;
        readonly List<Conversa> chats = new List<Conversa>(); Conversa abierto; public override bool Ocupa { get { return true; } }

        protected override void Armar()
        {
            cuerpo = Ui.Caja("cel-c"); txtHora = Ui.Texto("", "cel-h tt"); txtBat = Ui.Texto("", "cel-h cel-bat"); txtTitulo = Ui.Texto("", "cel-ti tt"); barra = Ui.Caja("cel-b");
            AgregarApp("mapa", "Mapa", "mapa", ArmarMapa(), () => centro = false, CuadroMapa); AgregarApp("uber", "Uber", "auto", ArmarUber(), LlenarUber, CuadroUber); AgregarApp("whatsapp", "WhatsApp", "chat", ArmarWhatsapp(), () => VerChat(abierto == null && chats.Count == 1 ? chats[0] : abierto), CuadroWhatsapp);
            AgregarApp("instagram", "Instagram", "camara", ArmarInstagram(), LlenarInstagram); AgregarApp("tinder", "Tinder", "fuego", ArmarTinder(), () => Carta(0f), CuadroTinder); AgregarApp("amigos", "El grupo", "persona", ArmarAmigos(), () => VerFicha(ficha));
            sinBat = Ui.Panel("cel-sin", icoSin = Ui.Icono(() => sinCelular ? "telefono" : "bateria", 90f, "", () => new Tinta(242, 97, 76)), txtSin = Ui.Texto("", "cel-ti tt"), txtSin2 = Ui.Texto("", "cel-s cel-sc")); cuerpo.Add(sinBat); Ui.Ver(sinBat, false);
            marco = Ui.Panel("cel", Ui.Caja("cel-top", txtHora, txtTitulo, txtBat), cuerpo, barra); Raiz.Add(marco); ArmarNotis();
        }

        // ---------- abrir, cerrar, cambiar ----------
        public void Vaciar() { chats.Clear(); abierto = null; plano = null; if (textura != null) { UnityEngine.Object.Destroy(textura); textura = null; } mapaImg.image = null; app = 0; NocheNueva(); }
        public void NocheNueva() { chats.Clear(); abierto = null; elegido = null; pedido = 0f; mazo = 0; instaLlena = false; estadoUber.text = "Caben cuatro, ni uno más"; foreach (Nota n in notas) n.Queda = 0f; Globitos(); centro = false; }
        public void Tecla(string cual) { int k = apps.FindIndex(a => a.Id == cual); if (Abierta && app == k) { Cerrar(); return; } app = Mathf.Max(0, k); if (Abierta) Ir(app); else Abrir(); }
        /// <summary>El mapa ocupa casi toda la pantalla.</summary>
        internal bool EnMapa { get { return Abierta && app == Mapa; } }
        public void Atras() { if (app == Wa && abierto != null) { VerChat(null); return; } if (app == Fichas && ficha != null) { VerFicha(null); return; } Cerrar(); }
        protected override void AlAbrir() { tAbre = 0f; Ir(app); Ui.Sonar("abrir"); }
        protected override void AlCerrar() { U.SoltarFoco(); Ui.Sonar("cerrar"); }
        void Ir(int k)
        {
            if (k < 0 || k >= apps.Count) return; app = k; for (int i = 0; i < apps.Count; i++) { App a = apps[i]; Ui.Ver(a.Vista, i == k); Ui.Clase(a.Tab, "cel-tab-si", i == k); a.Tab[0].MarkDirtyRepaint(); } Ui.Clase(marco, "cel-ancho", k == Mapa); Ui.Clase(marco, "cel-hartas", apps.Count > 6); txtTitulo.text = apps[k].Nombre; U.Mandar("telefono", 0, 0f, apps[k].Id); if (apps[k].AlAbrir != null) apps[k].AlAbrir();
        }
        public override void Cuadro(float dt)
        {
            tAbre += dt; float k = Mathf.Clamp01(tAbre * 5f); k = 1f - (1f - k) * (1f - k) * (1f - k); Ui.Mover(marco, 0f, (1f - k) * 220f); Ui.Alfa(marco, k); EstadoPropio y = U.Mio; EstadoRun r = U.Run; if (y == null || r == null) return; Ui.Poner(txtHora, Textos.Hora(r.Hora)); int b = Mathf.CeilToInt(y.Bateria); if (b != bat) { bat = b; txtBat.text = b + "%"; Ui.Clase(txtBat, "mal", b <= 15); } bool nada = !U.Tengo(Cosas.Celular), sin = nada || y.Bateria <= 0f; if (sin && (sinCelular != nada || txtSin.text == "")) { sinCelular = nada; txtSin.text = nada ? "No tienes tu celular" : "Se murió el celular"; txtSin2.text = nada ? "Se te cayó o te lo robaron. Brilla en el suelo donde quedó" : "Busca un cargador o una Copec"; icoSin.Repintar(); } Ui.Ver(sinBat, sin); if (sin) return;
            if (!Campo.Escribiendo) for (int i = 0; i < apps.Count && i < 9; i++) if (SistemaUI.Bajo(Key.Digit1 + i)) { Ir(i); return; }
            if (app >= 0 && app < apps.Count && apps[app].Cuadro != null) apps[app].Cuadro(dt);
        }
        int bat = -1;
        void CuadroWhatsapp(float dt) { if (Campo.Escribiendo && SistemaUI.Entrar) { U.Chat.Mandar(campo); U.Foco(campo); } }

        // ---------- mapa ----------
        PlanoMapa plano; Texture2D textura; Image mapaImg; VisualElement ventana, hoja; Lienzo marcas; readonly List<Label> rotulos = new List<Label>(); Label cargando; float zoom = 0.9f, cx, cz; bool centro, arrastra; Vector2 ultimo; float ultZoom = -1f, ultX, ultZ;
        VisualElement ArmarMapa()
        {
            mapaImg = new Image(); mapaImg.pickingMode = PickingMode.Ignore; mapaImg.scaleMode = ScaleMode.StretchToFill; mapaImg.AddToClassList("mapa-i"); hoja = Ui.Movil(Ui.Caja("mapa-h", mapaImg)); marcas = new Lienzo(PintarMarcas, "todo"); cargando = Ui.Texto("Cargando el mapa…", "mapa-c");
            ventana = Ui.Panel("mapa", hoja, marcas, cargando); ventana.RegisterCallback<PointerDownEvent>(e => { if (e.button == 1) { Marcar(new Vector2(e.localPosition.x, e.localPosition.y)); return; } arrastra = true; ultimo = new Vector2(e.localPosition.x, e.localPosition.y); ventana.CapturePointer(e.pointerId); }); ventana.RegisterCallback<PointerMoveEvent>(e => { if (!arrastra) return; Vector2 p = new Vector2(e.localPosition.x, e.localPosition.y); cx -= (p.x - ultimo.x) / zoom; cz += (p.y - ultimo.y) / zoom; ultimo = p; });
            ventana.RegisterCallback<PointerUpEvent>(e => { arrastra = false; ventana.ReleasePointer(e.pointerId); }); ventana.RegisterCallback<WheelEvent>(e => { Zoom(e.delta.y > 0f ? 0.86f : 1.16f); e.StopPropagation(); });
            Boton a = new Boton("+", () => Zoom(1.3f), "mapa-b"), b = new Boton("−", () => Zoom(0.77f), "mapa-b"), c = new Boton("", () => centro = false, "mapa-b"); b.text = "-"; c.Add(Ui.Icono("persona", 24f)); VisualElement leyenda = Ui.Caja("mapa-l"); foreach (string[] x in new[] { new[] { "casa", "Hoy duermes" }, new[] { "disco", "Candelaria" }, new[] { "bencina", "Bencinera" }, new[] { "comida", "Comida" }, new[] { "farmacia", "Farmacia" }, new[] { "banca", "Banca" } }) leyenda.Add(Ui.Caja("fila mapa-lf", Ui.Icono(x[0], 20f, "", ColorLugar(x[0])), Ui.Texto(x[1], "mapa-lt")));
            ventana.Add(leyenda); ventana.Add(Ui.Texto("Clic derecho marca un punto para todos", "mapa-lt mapa-lp")); ventana.Add(Ui.Caja("mapa-bs", a, b, c)); return ventana;
        }
        /// <summary>Clic derecho: pone mi punto ahí (o en el lugar que esté debajo) para que lo vean todos. Sobre el mío, lo borra.</summary>
        void Marcar(Vector2 p)
        {
            float w = ventana.contentRect.width, h = ventana.contentRect.height; IMundo m = U.P != null ? U.P.Mundo : null; if (m == null || textura == null) return; V2 q = new V2(cx + (p.x - w * 0.5f) / zoom, cz - (p.y - h * 0.5f) / zoom); Punto mio = U.Puntos.Find(x => x.Clave == "slot" + U.P.MiSlot); if (mio != null && V2.Dist(mio.Pos.XZ, q) * zoom < 20f) { U.Mandar("punto"); return; }
            string s = "Aquí"; float md = 22f / zoom; foreach (Lugar l in m.Lugares) { float d = V2.Dist(l.Pos, q); if (d < md) { md = d; s = l.Nombre; q = l.Entrada; } } foreach (CasaAmigo c in m.Casas) { float d = V2.Dist(c.Pos, q); if (d < md) { md = d; s = "Donde " + U.NombreDueno(c); q = c.Reja; } } System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture; U.Mandar("punto", 0, 0f, s.Replace('|', ' ') + "|" + q.X.ToString("0.0", ci) + "|" + q.Z.ToString("0.0", ci));
        }
        void Zoom(float k) { zoom = Mathf.Clamp(zoom * k, 0.35f, 4f); }
        static Tinta ColorLugar(string ic) { switch (ic) { case "casa": return new Tinta(253, 180, 58); case "disco": return new Tinta(255, 95, 162); case "bencina": return new Tinta(242, 97, 76); case "comida": return new Tinta(255, 206, 92); case "farmacia": return new Tinta(126, 208, 127); case "banca": return new Tinta(150, 190, 240); case "compra": return new Tinta(206, 160, 255); case "paco": return new Tinta(110, 170, 120); case "arbol": return new Tinta(120, 180, 120); default: return new Tinta(222, 214, 196); } }
        /// <summary>Avanza el dibujo del plano aunque el celular esté cerrado, para que esté listo al abrirlo.</summary>
        internal void Preparar()
        {
            if (textura != null || U.P == null || U.P.Mundo == null) return; IMundo m = U.P.Mundo; if (plano == null) plano = new PlanoMapa(m, 1024); float t0 = Time.realtimeSinceStartup; while (!plano.Seguir(2) && Time.realtimeSinceStartup - t0 < (Abierta && app == Mapa ? 0.008f : 0.0015f)) { } if (!plano.Listo) return;
            int w = plano.Ancho, h = plano.Alto; Color32[] c = new Color32[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int o = (y * w + x) * 4; c[(h - 1 - y) * w + x] = new Color32(plano.Rgba[o], plano.Rgba[o + 1], plano.Rgba[o + 2], 255); }
            textura = new Texture2D(w, h, TextureFormat.RGBA32, true); textura.name = "Plano"; textura.wrapMode = TextureWrapMode.Clamp; textura.filterMode = FilterMode.Trilinear; textura.SetPixels32(c); textura.Apply(true, true); mapaImg.image = textura; float an = m.Max.X - m.Min.X, al = m.Max.Z - m.Min.Z; mapaImg.style.width = an; mapaImg.style.height = al; hoja.style.width = an; hoja.style.height = al; hoja.style.transformOrigin = new TransformOrigin(new Length(0f), new Length(0f), 0f); plano = null; Ui.Ver(cargando, false);
            foreach (Label l in rotulos) l.RemoveFromHierarchy(); rotulos.Clear(); int n = 0; foreach (Lugar l in m.Lugares) { Label r = Ui.Texto(l.Nombre, "mapa-r"); ventana.Insert(2 + n++, r); rotulos.Add(r); } foreach (CasaAmigo k in m.Casas) { Label r = Ui.Texto(U.NombreDueno(k), "mapa-r mapa-rc"); ventana.Insert(2 + n++, r); rotulos.Add(r); }
        }
        void CuadroMapa(float dt)
        {
            IMundo m = U.P.Mundo; EntidadVista yo = U.P.Mia; if (m == null) return; float w = ventana.contentRect.width, h = ventana.contentRect.height; if (!(w > 10f)) return; Ui.Ver(cargando, textura == null); if (textura == null) return;
            if (!centro) { centro = true; V3 p = yo != null ? yo.Pos : new V3(0, 0, 0); cx = p.X; cz = p.Z; zoom = Mathf.Max(0.8f, h / (m.Max.Z - m.Min.Z)); ultZoom = -1f; }
            float v = 420f * dt / zoom; if (!Campo.Escribiendo) { if (SistemaUI.Apretada(Key.A)) cx -= v; if (SistemaUI.Apretada(Key.D)) cx += v; if (SistemaUI.Apretada(Key.W)) cz += v; if (SistemaUI.Apretada(Key.S)) cz -= v; } cx = Mathf.Clamp(cx, m.Min.X, m.Max.X); cz = Mathf.Clamp(cz, m.Min.Z, m.Max.Z);
            if (ultZoom != zoom || ultX != cx || ultZ != cz) { ultZoom = zoom; ultX = cx; ultZ = cz; Ui.Mover(hoja, (m.Min.X - cx) * zoom + w * 0.5f, (cz - m.Max.Z) * zoom + h * 0.5f); hoja.style.scale = new Scale(new Vector3(zoom, zoom, 1f)); Rotular(m, w, h); marcas.Repintar(); } if ((Time.frameCount & 1) == 0) marcas.Repintar();
        }
        void Rotular(IMundo m, float w, float h)
        {
            int k = m.Lugares.Count; CasaAmigo d = U.Destino; puestos = 0; for (int i = 0; i < m.Casas.Count && k < rotulos.Count; i++, k++) { CasaAmigo c = m.Casas[i]; float x, y; Punto(c.Pos, w, h, out x, out y); y += c == d ? 21f : 11f; bool ver = x > 0f && x < w && y > 0f && y < h && (zoom > 0.95f || c == d) && Cabe(x, y, c.Apodo); Ui.Ver(rotulos[k], ver); if (ver) Ui.Mover(rotulos[k], x, y); }
            k = 0; for (int i = 0; i < m.Lugares.Count && k < rotulos.Count; i++, k++) { Lugar l = m.Lugares[i]; float x, y; Punto(l.Pos, w, h, out x, out y); string ic = Iconos.DeLugar(l); bool ver = x > 0f && x < w && y > 0f && y < h && (zoom > 1.25f || l.Id == "candelaria") && Cabe(x, y + 15f, l.Nombre); Ui.Ver(rotulos[k], ver); if (ver) Ui.Mover(rotulos[k], x, y + 15f); }
        }
        // no deja que dos nombres se pisen: gana el que llegó primero
        readonly float[] ocup = new float[3 * 96]; int puestos;
        bool Cabe(float x, float y, string s) { float a = 8f + s.Length * 3.9f; for (int i = 0; i < puestos; i++) if (Mathf.Abs(ocup[i * 3] - x) < a + ocup[i * 3 + 2] && Mathf.Abs(ocup[i * 3 + 1] - y) < 17f) return false; if (puestos < 96) { ocup[puestos * 3] = x; ocup[puestos * 3 + 1] = y; ocup[puestos * 3 + 2] = a; puestos++; } return true; }
        void Punto(V2 p, float w, float h, out float x, out float y) { x = (p.X - cx) * zoom + w * 0.5f; y = (cz - p.Z) * zoom + h * 0.5f; }
        void PintarMarcas(Trazos t, float w, float h)
        {
            IMundo m = U.P != null ? U.P.Mundo : null; if (m == null || textura == null) return; float x, y, s = Mathf.Clamp(zoom, 0.7f, 1.5f); Tinta borde = new Tinta(20, 18, 24, 230); CasaAmigo d = U.Destino;
            foreach (V3 b in m.Bancas) { Punto(b.XZ, w, h, out x, out y); if (x > 0f && x < w && y > 0f && y < h) t.Circulo(x, y, 3.4f * s, new Tinta(150, 190, 240)); }
            foreach (CasaAmigo c in m.Casas) { if (c == d) continue; Punto(c.Pos, w, h, out x, out y); if (x < -9f || x > w + 9f || y < -9f || y > h + 9f) continue; t.Circulo(x, y, 9.5f * s, borde); FichaJugable f = U.Dueno(c); Iconos.Dibujar(t, "casa", x, y, 13f * s, f != null ? Chat.Legible(Tinta.Hex(f.ColorPelaje)) : new Tinta(222, 214, 196)); if (c.Lejos || c.Afuera) { t.Circulo(x + 8f * s, y - 8f * s, 6.5f * s, borde); Iconos.Dibujar(t, "auto", x + 8f * s, y - 8f * s, 10f * s, new Tinta(253, 243, 214)); } }
            foreach (Lugar l in m.Lugares) { Punto(l.Pos, w, h, out x, out y); if (x < -14f || x > w + 14f || y < -14f || y > h + 14f) continue; string ic = Iconos.DeLugar(l); Tinta c = ColorLugar(ic); if (ic == "pin" || ic == "arbol") { t.Circulo(x, y, 4.5f * s, borde); t.Circulo(x, y, 3f * s, c); continue; } t.Circulo(x, y, 12f * s, borde); Iconos.Dibujar(t, ic, x, y, 16f * s, c); }
            EntidadVista yo = U.P.Mia; if (d != null) { Punto(d.Pos, w, h, out x, out y); float p = 0.5f + 0.5f * Mathf.Sin(U.Tiempo * 4f); if (yo != null) { float mx, my; Punto(yo.Pos.XZ, w, h, out mx, out my); float l = Mathf.Sqrt((x - mx) * (x - mx) + (y - my) * (y - my)); int n = Mathf.Min(80, (int)(l / 13f)); for (int i = 1; i < n; i++) { float q = (i + Mathf.Repeat(U.Tiempo * 1.4f, 1f)) / n; if (q < 1f) t.Circulo(Mathf.Lerp(mx, x, q), Mathf.Lerp(my, y, q), 2.1f, new Tinta(253, 180, 58, 170)); } } t.Circulo(x, y, 19f + p * 6f, new Tinta(253, 180, 58, 80)); t.Circulo(x, y, 16f, borde); t.Circulo(x, y, 14f, new Tinta(253, 180, 58)); Iconos.Dibujar(t, "casa", x, y - 1f, 19f, new Tinta(58, 31, 12)); }
            foreach (Punto q in U.Puntos) { Punto(q.Pos.XZ, w, h, out x, out y); t.Circulo(x, y, 18f + 4f * Mathf.Sin(U.Tiempo * 5f), q.C.Con(0.35f)); t.Circulo(x, y, 15f, borde); t.Anillo(x, y, 13.5f, 2.6f, q.C); Iconos.Dibujar(t, q.Icono, x, y, 16f, q.C); }
            int mio = U.Mio != null ? U.Mio.MonitoId : 0; foreach (Recuerdo r in U.Orden) { if (r.Id == mio || r.Ficha == null || !r.Vivo && !r.Llego) continue; Punto(r.Pos.XZ, w, h, out x, out y); if (r.Pide) t.Circulo(x, y, 15f + Mathf.Sin(U.Tiempo * 8f) * 3f, r.Pose == Estado.Durmiendo ? new Tinta(111, 180, 255, 130) : new Tinta(242, 97, 76, 130)); t.Circulo(x, y, 12f, borde); Retrato.Dibujar(t, r.Ficha, x, y + 1f, 10f, 0f, r.Llego || r.Pose == Estado.Durmiendo ? Retrato.Gesto.Dormido : r.Pose == Estado.Caido ? Retrato.Gesto.Botado : Retrato.Gesto.Normal, false, false); }
            if (yo != null) { Punto(yo.Pos.XZ, w, h, out x, out y); t.Circulo(x, y, 24f, new Tinta(255, 255, 255, 40)); t.Guardar(); t.Mover(x, y); t.Girar(U.RumboCamara * Mathf.Rad2Deg); t.Convexo(new Tinta(255, 244, 190, 90), 0f, 0f, -30f, -58f, 30f, -58f); t.Escalar(0.34f); Iconos.Dibujar(t, "flecha", 0f, 0f, 112f, borde); Iconos.Dibujar(t, "flecha", 0f, -1f, 84f, new Tinta(255, 255, 255)); t.Volver(); }
        }

        // ---------- uber ----------
        sealed class Viaje { public string Id, Nombre, Calle, Icono; public float Dist; public Boton B; public bool Lejos; }
        readonly List<Viaje> viajes = new List<Viaje>(); ScrollView rolloUber; Label estadoUber, notaUber; Boton pedir, verCasas, verLugares; Viaje elegido; float tUber, pedido; bool casas = true;
        VisualElement ArmarUber()
        {
            rolloUber = Ui.Rollo("crece"); estadoUber = Ui.Texto("Caben cuatro, ni uno más", "uber-e"); notaUber = Ui.Texto("", "uber-no"); pedir = new Boton("Elige a dónde", Pedir, "b-ambar uber-p"); verCasas = new Boton("Casas", () => { casas = true; LlenarUber(); }, "uber-tab"); verLugares = new Boton("Lugares", () => { casas = false; LlenarUber(); }, "uber-tab");
            return Ui.Caja("cel-v", Ui.Caja("fila uber-t", Ui.Icono("auto", 40f, "", new Tinta(253, 243, 214)), Ui.Caja("crece", Ui.Texto("¿A dónde, jefe?", "uber-ti tt"), estadoUber)), Ui.Caja("fila uber-tabs", verCasas, verLugares), rolloUber, notaUber, pedir);
        }
        void LlenarUber()
        {
            string antes = elegido != null ? elegido.Id : ""; viajes.Clear(); rolloUber.Clear(); elegido = null; Ui.Clase(verCasas, "uber-tab-si", casas); Ui.Clase(verLugares, "uber-tab-si", !casas); if (U.P == null || U.P.Mundo == null) return; IMundo m = U.P.Mundo; V2 yo = U.P.Mia != null ? U.P.Mia.Pos.XZ : new V2(0, 0); CasaAmigo d = U.Destino; List<Viaje> l = new List<Viaje>();
            if (casas) foreach (CasaAmigo x in m.Casas) l.Add(new Viaje { Id = x.Id, Nombre = x == d && U.EsMiCasa(x) ? "A tu casa" : "Donde " + U.NombreDueno(x), Calle = U.Direccion(x), Icono = "casa", Dist = x == d ? -1f : V2.Dist(x.Reja, yo), Lejos = x.Lejos || x.Afuera });
            else foreach (Lugar x in m.Lugares) { float q = V2.Dist(x.Entrada, yo); if (q > 45f) l.Add(new Viaje { Id = x.Id, Nombre = x.Nombre, Calle = x.Calle, Icono = Iconos.DeLugar(x), Dist = q }); }
            l.Sort((a, b) => a.Dist.CompareTo(b.Dist)); foreach (Viaje v in l) { Viaje w = v; w.B = new Boton("", () => Elegir(w), "uber-f"); w.B.Add(Ui.Icono(w.Icono, 26f, "", w.Dist < 0f ? new Tinta(253, 180, 58) : w.Icono == "casa" ? new Tinta(222, 214, 196) : ColorLugar(w.Icono))); string di = w.Dist < 0f ? Textos.Metros(V2.Dist(d.Reja, yo)) : Textos.Metros(w.Dist); w.B.Add(Ui.Caja("crece uber-n", Ui.Texto(w.Nombre, "uber-n1"), Ui.Texto((w.Calle != "" ? w.Calle + " · " : "") + di, "uber-n2"))); if (w.Lejos) w.B.Add(Ui.Texto("solo en Uber", "uber-pr")); viajes.Add(w); rolloUber.Add(w.B); }
            U.Titulos(rolloUber); Viaje va = null; foreach (Viaje v in viajes) if (v.Id == antes) va = v; if (va == null && viajes.Count > 0) va = viajes[0]; if (va != null) Elegir(va);
        }
        void Elegir(Viaje v) { elegido = v; foreach (Viaje x in viajes) Ui.Clase(x.B, "uber-si", x == v); Boton(); }
        void Boton()
        {
            if (U.Run == null || U.Mio == null) return; int p = Textos.Tarifa(U.Run.Mods), hay = U.Mio.Plata; if (pedido > 0f) { Ui.Poner(pedir, "Cancelar el viaje"); Ui.Poner(notaUber, "Tu conductor viene en camino. Cancelar cuesta 2 lucas"); return; }
            Ui.Poner(pedir, "Pedir por " + Textos.Lucas(p)); Ui.Poner(notaUber, !U.Tengo(Cosas.Billetera) ? "Sin billetera no puedes pagar" : hay >= p ? "Tienes " + Textos.Lucas(hay) : hay <= 0 ? "No tienes plata. Júntense: pagan los que estén al lado" : "Tienes " + Textos.Lucas(hay) + ". El resto lo ponen los que estén al lado");
        }
        void Pedir() { if (pedido > 0f) { U.Mandar("uber", 0, 0f, "cancelar"); pedido = 0f; estadoUber.text = "Viaje cancelado"; Boton(); return; } if (elegido == null) return; U.Mandar("uber", 0, 0f, elegido.Id); estadoUber.text = "Buscando chofer: " + elegido.Nombre + "…"; }
        void CuadroUber(float dt) { tUber += dt; if (tUber > 0.5f) { tUber = 0f; Boton(); } if (!Campo.Escribiendo && SistemaUI.Entrar && pedido <= 0f) Pedir(); }

        // ---------- whatsapp ----------
        VisualElement listaChats, cajaChat, cajaCampo; ScrollView rolloChats, rolloMsg; Label tituloChat; Campo campo;
        VisualElement ArmarWhatsapp()
        {
            rolloChats = Ui.Rollo("crece"); listaChats = Ui.Caja("cel-v", rolloChats); rolloMsg = Ui.Rollo("crece wa-r"); tituloChat = Ui.Texto("", "wa-t tt"); campo = new Campo(120, "wa-c"); Boton atras = new Boton("", () => VerChat(null), "wa-b"); atras.Add(Ui.Icono("volver", 24f)); Boton mandar = new Boton("", () => { U.Chat.Mandar(campo); U.Foco(campo); }, "wa-b wa-m"); mandar.Add(Ui.Icono("flecha", 24f, "wa-mi", new Tinta(20, 40, 26))); cajaCampo = Ui.Caja("fila wa-e", campo, mandar); cajaChat = Ui.Caja("cel-v", Ui.Caja("fila wa-h", atras, tituloChat), rolloMsg, cajaCampo);
            U.Chat.AlDecir += d => { if (U.Run == null || U.Run.Fase != Fase.Run) return; Recibir("whatsapp", Grupo, d.Quien, d.Txt, U.P != null && d.Slot == U.P.MiSlot); }; return Ui.Caja("cel-v", listaChats, cajaChat);
        }
        Conversa Buscar(string ap, string ti) { foreach (Conversa c in chats) if (c.App == ap && c.Titulo == ti) return c; Conversa n = new Conversa { App = ap, Titulo = ti }; chats.Insert(0, n); return n; }
        void Recibir(string ap, string ti, string quien, string txt, bool mio)
        {
            Conversa c = Buscar(ap, ti); c.M.Add(new Mensaje { Quien = quien, Txt = txt, Mio = mio, Hora = U.Run != null ? Textos.Hora(U.Run.Hora) : "" }); if (c.M.Count > 60) c.M.RemoveAt(0); chats.Remove(c); chats.Insert(0, c); bool leyendo = Abierta && app == Wa && abierto == c; if (!leyendo && !mio) c.Nuevos++; if (Abierta && app == Wa) { if (leyendo) { rolloMsg.Add(Burbuja(c.M[c.M.Count - 1])); Bajar(); } else if (abierto == null) VerChat(null); } Globitos();
        }
        VisualElement Burbuja(Mensaje m) { VisualElement b = Ui.Caja("wa-g" + (m.Mio ? " wa-mio" : "")); if (!m.Mio && m.Quien != "") { Label q = Ui.Texto(m.Quien, "wa-q tt"); q.style.color = Ui.C(ColorDe(m.Quien)); b.Add(q); } b.Add(Ui.Texto(m.Txt, "wa-x")); b.Add(Ui.Texto(m.Hora, "wa-o")); U.Titulos(b); return b; }
        Tinta ColorDe(string quien) { string q = Textos.Plano(quien); if (J.Fichas != null) foreach (FichaJugable f in J.Fichas.Jugables) if (Textos.Plano(f.Nombre) == q) return Chat.Legible(Tinta.Hex(f.ColorPelaje)); if (U.Run != null) foreach (JugadorRun j in U.Run.Jugadores) if (j.Nombre == quien) { FichaJugable f = J.Fichas.Jugable(j.Ficha); if (f != null) return Chat.Legible(Tinta.Hex(f.ColorPelaje)); } return new Tinta(126, 208, 127); }
        void Bajar() { rolloMsg.schedule.Execute(() => rolloMsg.scrollOffset = new Vector2(0f, 99999f)).ExecuteLater(40); }
        void VerChat(Conversa c)
        {
            abierto = c; Ui.Ver(listaChats, c == null); Ui.Ver(cajaChat, c != null);
            if (c == null) { rolloChats.Clear(); if (chats.Count == 0) rolloChats.Add(Ui.Texto("Nadie ha escrito. Raro.", "cel-nada")); foreach (Conversa x in chats) { Conversa y = x; Boton b = new Boton("", () => VerChat(y), "wa-f"); b.Add(Ui.Caja("wa-av", Ui.Icono(IconoApp(y.App, y.Titulo), 26f, "", new Tinta(24, 22, 28)))); string u = y.M.Count > 0 ? (y.M[y.M.Count - 1].Quien != "" ? y.M[y.M.Count - 1].Quien + ": " : "") + y.M[y.M.Count - 1].Txt : ""; b.Add(Ui.Caja("crece wa-n", Ui.Texto(y.Titulo, "wa-n1 tt"), Ui.Texto(u, "wa-n2"))); if (y.Nuevos > 0) b.Add(Ui.Texto(y.Nuevos.ToString(), "cel-g wa-nv tt")); rolloChats.Add(b); } U.Titulos(rolloChats); return; }
            c.Nuevos = 0; tituloChat.text = c.Titulo; rolloMsg.Clear(); foreach (Mensaje m in c.M) rolloMsg.Add(Burbuja(m)); Ui.Ver(cajaCampo, c.Titulo == Grupo); Globitos(); Bajar();
        }
        void Globitos() { int n = 0; foreach (Conversa c in chats) n += c.Nuevos; Avisos("whatsapp", n); nuevos = n; if (globo != null) { Ui.Ver(globo, n > 0); Ui.Poner(globo, n.ToString()); } }

        /// <summary>Evento Telefono: "app|título|texto". Si el texto parte con "Alguien: ", ese es quien habla.</summary>
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Telefono) return; string[] p = Textos.Partes(e.Txt, 4); string ap = Textos.Plano(p[0]), ti = p[1], tx = p[2]; if (ap == "casino" || ap == "llamada") return; if (e.N < 0f && (ap == "tinder" || ap == "instagram")) { U.QuitarPunto("invitacion"); if (tx == "") return; }        // esas apps, y las respuestas del cuarto pedazo, son de SistemaCelularExtra
            if (tx == "") { tx = ti; ti = p[0]; } if (tx == "") return; string quien = ""; int k = tx.IndexOf(": ", StringComparison.Ordinal); if (ap == "whatsapp" && k > 0 && k < 22) { quien = tx.Substring(0, k); tx = tx.Substring(k + 2); } else if (ap == "whatsapp" && ti != Grupo) quien = "";
            if (ap == "uber") { estadoUber.text = (ti != "" && Textos.Plano(ti) != "uber" ? ti + ". " : "") + tx; string pl = Textos.Plano(ti + " " + tx); if (pl.Contains("camino")) pedido = 75f; else if (pl.Contains("llego") || pl.Contains("cancel") || pl.Contains("se fue")) pedido = 0f; }
            if (e.Pos.Largo > 0.5f && e.N >= 0f && (ap == "tinder" || ap == "instagram" || Textos.Plano(tx).Contains("mi casa"))) U.PonerPunto("invitacion", ti == "" ? "Una mina" : ti, e.Pos, "corazon", new Tinta(255, 95, 162)); Recibir(ap, ti == "" ? Textos.Primera(p[0]) : ti, quien, tx, false); Avisar(ap, ti == "" ? Textos.Primera(p[0]) : ti, (quien != "" ? quien + ": " : "") + tx);
        }

        static string IconoApp(string ap, string ti) { return ap == "uber" ? "auto" : ap == "reparto" ? "caja" : ap == "tinder" ? "fuego" : ap == "instagram" ? "camara" : ti == Grupo ? "persona" : "chat"; }

        // ---------- instagram ----------
        static readonly string[] pies = { "sin filtro (mentira)", "último que llega paga", "domingo de flojera", "¿quién apaña?", "la noche es joven, yo no", "aquí, siendo un aporte", "no me busquen", "0 planes, 100 actitud", "me dijeron que sonriera", "foto de hace 3 años" };
        ScrollView rolloInsta; bool instaLlena;
        VisualElement ArmarInstagram() { rolloInsta = Ui.Rollo("crece in-ro"); return Ui.Caja("cel-v", rolloInsta); }
        /// <summary>Minas del pueblo mezcladas con los del grupo. Cada corazón es el mensaje like(1).</summary>
        void LlenarInstagram()
        {
            if (instaLlena || J.Fichas == null) return; instaLlena = true; rolloInsta.Clear(); List<FichaNpc> m = Minas(); int s = U.Run != null ? Mathf.Abs(U.Run.Semilla) : 7, k = 0;
            for (int i = 0; i < 14; i++) { bool mina = m.Count > 0 && i % 3 != 2; FichaJugable f; string id, nombre, pie; if (mina) { FichaNpc n = m[(s + k++) % m.Count]; f = U.CaraNpc(n); id = n.Id; nombre = n.Nombre; } else { FichaJugable a = J.Fichas.Jugables[(s / 3 + i * 5) % J.Fichas.Jugables.Count]; f = a; id = a.Id; nombre = a.Nombre; } pie = pies[(s + i * 3) % pies.Length]; rolloInsta.Add(Foto(f, id, nombre, pie, 11 + (s + i * 37) % 420, i)); } U.Titulos(rolloInsta);
        }
        VisualElement Foto(FichaJugable f, string id, string nombre, string pie, int likes, int i)
        {
            Tinta p = Tinta.Hex(f.ColorPelaje), q = Tinta.Hex(f.ColorSecundario); Lienzo foto = new Lienzo((t, w, h) => { if (Retrato.Tarjeta(t, f, w, h, 0f, i % 4 == 2 ? new Tinta(255, 226, 190) : new Tinta(255, 255, 255))) return; t.Degradado(0f, 0f, w, h, i % 2 == 0 ? q.Oscuro(0.2f) : p.Oscuro(0.45f), i % 2 == 0 ? p.Oscuro(0.5f) : q.Oscuro(0.45f)); t.Halo(w * (0.2f + i % 4 * 0.2f), h * 0.25f, 120f, 80f, new Tinta(255, 240, 200, 70)); Retrato.Dibujar(t, f, w * (0.42f + i % 3 * 0.08f), h * 0.6f, h * 0.36f, 0f, i % 4 == 0 ? Retrato.Gesto.Feliz : Retrato.Gesto.Normal); }, "ig-f");
            bool ya = false; Lienzo cora = Ui.Icono(() => "corazon", 28f, "", () => ya ? new Tinta(242, 72, 92) : new Tinta(253, 243, 214, 120)); Label n = Ui.Texto(likes + " likes", "ig-n"); Boton b = new Boton("", null, "ig-b"); b.clicked += () => { if (ya) return; ya = true; likes++; n.text = likes + " likes"; cora.Repintar(); U.Mandar("like", 1, 0f, id); }; b.Add(cora); return Ui.Caja("ig", Ui.Texto(nombre, "ig-q tt"), foto, Ui.Caja("fila ig-p", b, n), Ui.Texto(pie, "ig-t"));
        }
        List<FichaNpc> Minas() { List<FichaNpc> r = new List<FichaNpc>(); if (J.Fichas != null) foreach (FichaNpc n in J.Fichas.Npcs) if (n.Clase == "mina") r.Add(n); return r; }

        // ---------- tinder ----------
        VisualElement carta; Label cartaN, cartaT, cartaF; Lienzo cartaL; FichaNpc enCarta; int mazo; float vuela, dir;
        VisualElement ArmarTinder()
        {
            cartaN = Ui.Texto("", "td-n tt"); cartaT = Ui.Texto("", "td-t"); cartaF = Ui.Texto("", "td-f"); cartaL = new Lienzo((t, w, h) => { if (enCarta == null) return; Tinta p = Tinta.Hex(enCarta.ColorPelaje), q = Tinta.Hex(enCarta.ColorSecundario); if (!Retrato.Tarjeta(t, U.CaraNpc(enCarta), w, h, 0f, new Tinta(255, 255, 255))) { t.Degradado(0f, 0f, w, h, q.Oscuro(0.15f), p.Oscuro(0.55f)); t.Halo(w * 0.3f, h * 0.22f, 170f, 110f, new Tinta(255, 240, 210, 80)); Retrato.Dibujar(t, U.CaraNpc(enCarta), w * 0.5f, h * 0.44f, w * 0.34f, U.Tiempo); } t.Degradado(0f, h * 0.62f, w, h * 0.38f, new Tinta(10, 8, 14, 0), new Tinta(10, 8, 14, 235)); if (dir != 0f) Iconos.Dibujar(t, dir > 0f ? "corazon" : "equis", w * 0.5f, h * 0.3f, 130f, dir > 0f ? new Tinta(126, 230, 140) : new Tinta(242, 97, 76)); }, "todo");
            carta = Ui.Movil(Ui.Caja("td", cartaL, Ui.Caja("td-x", cartaN, cartaT, cartaF))); Boton no = new Boton("", () => Pasar(false), "td-b td-no"), si = new Boton("", () => Pasar(true), "td-b td-si"); no.Add(Ui.Icono("equis", 34f, "", new Tinta(242, 97, 76))); si.Add(Ui.Icono("corazon", 36f, "", new Tinta(126, 230, 140))); return Ui.Caja("cel-v", Ui.Caja("td-c", carta), Ui.Caja("fila td-bs", no, si));
        }
        void Carta(float d) { List<FichaNpc> m = Minas(); dir = 0f; vuela = 0f; Ui.Ver(carta, m.Count > 0); if (m.Count == 0) return; int s = U.Run != null ? Mathf.Abs(U.Run.Semilla) : 3; enCarta = m[(s + mazo * 3 + mazo / m.Count) % m.Count]; cartaN.text = enCarta.Nombre; cartaT.text = enCarta.Titulo; cartaF.text = enCarta.Frases.Count > 0 ? "“" + enCarta.Frases[(s + mazo) % enCarta.Frases.Count] + "”" : ""; cartaL.Repintar(); Ui.Mover(carta, 0f, 0f); carta.style.rotate = new Rotate(new Angle(0f)); Ui.Alfa(carta, 1f); }
        void Pasar(bool si) { if (enCarta == null || dir != 0f) return; dir = si ? 1f : -1f; vuela = 0f; cartaL.Repintar(); U.Mandar("swipe", si ? 1 : 0, 0f, enCarta.Id); }
        void CuadroTinder(float dt)
        {
            if (!Campo.Escribiendo && dir == 0f) { if (SistemaUI.Bajo(Key.A)) Pasar(false); else if (SistemaUI.Bajo(Key.D)) Pasar(true); } if (dir == 0f) { if (Time.frameCount % 3 == 0) cartaL.Repintar(); return; }
            vuela += dt; float k = Mathf.Clamp01((vuela - 0.18f) * 3.2f); Ui.Mover(carta, dir * k * k * 460f, k * 30f); carta.style.rotate = new Rotate(new Angle(dir * (4f + k * 18f))); Ui.Alfa(carta, 1f - k * 0.7f); if (k >= 1f) { mazo++; Carta(0f); }
        }

        // ---------- fichas ----------
        VisualElement cajaLista, cajaFicha; FichaJugable ficha; ScrollView rolloGrupo, rolloFicha;
        VisualElement ArmarAmigos() { rolloGrupo = Ui.Rollo("crece"); cajaLista = Ui.Caja("cel-v", rolloGrupo); rolloFicha = Ui.Rollo("crece"); Boton b = new Boton("", () => VerFicha(null), "wa-b"); b.Add(Ui.Icono("volver", 24f)); cajaFicha = Ui.Caja("cel-v", Ui.Caja("fila wa-h", b, Ui.Texto("Ficha", "wa-t tt")), rolloFicha); return Ui.Caja("cel-v", cajaLista, cajaFicha); }
        void VerFicha(FichaJugable f)
        {
            ficha = f; Ui.Ver(cajaLista, f == null); Ui.Ver(cajaFicha, f != null);
            if (f == null) { rolloGrupo.Clear(); foreach (Recuerdo r in U.Orden) { Recuerdo q = r; if (q.Ficha == null) continue; Boton b = new Boton("", () => VerFicha(q.Ficha), "wa-f"); b.Add(Ui.Cara(() => q.Ficha, 54f, () => q.Llego || !q.Vivo || q.Pose == Estado.Durmiendo ? Retrato.Gesto.Dormido : q.Pose == Estado.Caido ? Retrato.Gesto.Botado : Retrato.Gesto.Normal, null, "", false)); b.Add(Ui.Caja("crece wa-n", Ui.Texto(q.Ficha.Nombre, "wa-n1 tt"), Ui.Texto(Como(q), "wa-n2"))); rolloGrupo.Add(b); } U.Titulos(rolloGrupo); return; }
            rolloFicha.Clear(); rolloFicha.Add(Ui.Caja("ficha-c", Ui.Caja("ficha-r", Ui.Cara(() => f, 150f)), Ui.Texto(f.Nombre, "ficha-n tt"), Ui.Texto(f.Titulo, "ficha-ti"))); Dato("Vive en", U.Vive(f)); Dato(f.PoderNombre, f.PoderDescripcion); string[] mp = U.MiniPoderDe != null ? U.MiniPoderDe(f.Id) : null; if (mp != null && mp.Length > 1) Dato(mp[0], mp[1]); Dato("Debilidad", f.Debilidad); Dato("Si a alguien se le cae el helado", f.Helado); if (f.Socio != "") Dato("Socio", Nombre(f.Socio)); if (f.Rivalidad != "") Dato("Pica con", Nombre(f.Rivalidad)); U.Titulos(rolloFicha);
        }
        string Como(Recuerdo q) { int c; string i; return q.Llego || !q.Vivo ? U.Amanecio(q.Donde == "" && !q.Vivo ? "noqueado" : q.Donde, q.Ficha, out c, out i) : q.Slot >= 0 ? U.NombreSlot(q.Slot) : "va solo"; }
        string Nombre(string id) { FichaJugable f = J.Fichas.Jugable(id); return f != null ? f.Nombre : Textos.Primera(id); }
        void Dato(string a, string b) { if (!string.IsNullOrEmpty(b)) rolloFicha.Add(Ui.Caja("ficha-d", Ui.Texto(a, "ficha-d1 tt"), Ui.Texto(b, "ficha-d2"))); }

        // ---------- avisos con el celular guardado ----------
        sealed class Nota { public VisualElement Raiz; public Label Ti, Tx; public float Queda, Edad; public string Ap = "chat"; }
        readonly List<Nota> notas = new List<Nota>(); Label globo; VisualElement cajaNotis; int nuevos; Lienzo dibujo; float vibra;
        void ArmarNotis()
        {
            VisualElement pila = Ui.Caja("notas"); for (int i = 0; i < 3; i++) { Nota n = new Nota { Ti = Ui.Texto("", "nota-ti tt"), Tx = Ui.Texto("", "nota-tx") }; n.Raiz = Ui.Caja("nota", Ui.Icono(() => n.Ap, 30f, "nota-i", () => new Tinta(126, 208, 127)), Ui.Caja("crece", n.Ti, n.Tx)); Ui.Ver(n.Raiz, false); pila.Add(n.Raiz); notas.Add(n); }
            dibujo = new Lienzo((t, w, h) => { t.Guardar(); t.Mover(w * 0.5f, h * 0.5f); t.Girar(8f + (vibra > 0f ? Mathf.Sin(vibra * 50f) * 14f : 0f)); Iconos.Dibujar(t, "telefono", 0f, 0f, 48f, new Tinta(253, 243, 214)); t.Volver(); }, "noti-d"); globo = Ui.Texto("", "cel-g noti-g tt"); Ui.Ver(globo, false); U.Hud.Raiz.Add(cajaNotis = Ui.Caja("abajo-der", pila, Ui.Caja("noti", dibujo, Ui.Tecla(Textos.Tecla("celular"), "tecla-s"), globo)));
        }
        void Avisar(string ap, string ti, string tx) { vibra = 0.7f; if (Abierta) return; Nota n = notas[0]; notas.RemoveAt(0); notas.Add(n); n.Ap = IconoApp(ap, ti); n.Ti.text = ti; n.Tx.text = tx; n.Edad = 0f; n.Queda = 4f + tx.Length * 0.045f; Ui.Ver(n.Raiz, true); n.Raiz.BringToFront(); n.Raiz[0].MarkDirtyRepaint(); }
        /// <summary>Lo llama el HUD en cada cuadro.</summary>
        internal void CuadroNotis(float dt)
        {
            Preparar(); if (pedido > 0f) pedido -= dt; Ui.Ver(cajaNotis, !Abierta); if (vibra > 0f) { vibra = Mathf.Max(0f, vibra - dt); dibujo.Repintar(); } for (int i = 0; i < notas.Count; i++) { Nota n = notas[i]; if (n.Queda <= 0f) { if (Ui.SeVe(n.Raiz)) Ui.Ver(n.Raiz, false); continue; } n.Queda -= dt; n.Edad += dt; float a = Mathf.Clamp01(Mathf.Min(n.Edad * 6f, n.Queda * 4f)); Ui.Alfa(n.Raiz, a); Ui.Mover(n.Raiz, (1f - a) * 60f, 0f); }
        }
    }
}
