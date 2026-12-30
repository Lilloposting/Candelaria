using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>El celular: mapa, Uber, WhatsApp y las fichas del grupo. Gasta batería (lo cuenta la sala con el mensaje "telefono").</summary>
    public sealed class Celular : Pantalla
    {
        sealed class Mensaje { public string Quien, Txt, Hora; public bool Mio; }
        sealed class Conversa { public string App, Titulo; public readonly List<Mensaje> M = new List<Mensaje>(); public int Nuevos; }
        const string Grupo = "Vuelta de Cande"; static readonly string[] apps = { "mapa", "uber", "whatsapp", "amigos" }, iconos = { "mapa", "auto", "chat", "persona" }, nombres = { "Mapa", "Uber", "WhatsApp", "El grupo" };
        VisualElement marco, cuerpo, barra; readonly VisualElement[] vistas = new VisualElement[4]; readonly Boton[] tabs = new Boton[4]; readonly Label[] globitos = new Label[4]; Label txtHora, txtBat, txtTitulo; VisualElement sinBat; int app = 2; float tAbre;
        readonly List<Conversa> chats = new List<Conversa>(); Conversa abierto; public override bool Ocupa { get { return true; } }

        protected override void Armar()
        {
            cuerpo = Ui.Caja("cel-c"); txtHora = Ui.Texto("", "cel-h tt"); txtBat = Ui.Texto("", "cel-h cel-bat"); txtTitulo = Ui.Texto("", "cel-ti tt"); barra = Ui.Caja("cel-b");
            for (int i = 0; i < 4; i++) { int k = i; tabs[k] = new Boton("", () => Ir(k), "cel-tab"); tabs[k].Add(Ui.Icono(() => iconos[k], 26f, "", () => app == k ? new Tinta(253, 180, 58) : new Tinta(253, 243, 214, 170))); tabs[k].Add(Ui.Texto(nombres[k], "cel-tab-t")); globitos[k] = Ui.Texto("", "cel-g tt"); tabs[k].Add(globitos[k]); Ui.Ver(globitos[k], false); barra.Add(tabs[k]); }
            vistas[0] = ArmarMapa(); vistas[1] = ArmarUber(); vistas[2] = ArmarWhatsapp(); vistas[3] = ArmarAmigos(); foreach (VisualElement v in vistas) { cuerpo.Add(v); Ui.Ver(v, false); }
            sinBat = Ui.Panel("cel-sin", Ui.Icono("bateria", 90f, "", new Tinta(242, 97, 76)), Ui.Texto("Se murió el celular", "cel-ti tt"), Ui.Texto("Busca un cargador o una Copec", "cel-s")); cuerpo.Add(sinBat); Ui.Ver(sinBat, false);
            marco = Ui.Panel("cel", Ui.Caja("cel-top", txtHora, txtTitulo, txtBat), cuerpo, barra); Raiz.Add(marco); ArmarNotis();
        }

        // ---------- abrir, cerrar, cambiar ----------
        public void Vaciar() { chats.Clear(); abierto = null; plano = null; if (textura != null) { UnityEngine.Object.Destroy(textura); textura = null; } mapaImg.image = null; app = 0; NocheNueva(); }
        public void NocheNueva() { chats.Clear(); abierto = null; elegido = null; estadoUber.text = "Paga la vaca. Caben cuatro."; foreach (Nota n in notas) n.Queda = 0f; Globitos(); centro = false; }
        public void Tecla(string cual) { int k = Array.IndexOf(apps, cual); if (Abierta && app == k) { Cerrar(); return; } app = Mathf.Max(0, k); if (Abierta) Ir(app); else Abrir(); }
        public void Atras() { if (app == 2 && abierto != null) { VerChat(null); return; } if (app == 3 && ficha != null) { VerFicha(null); return; } Cerrar(); }
        protected override void AlAbrir() { tAbre = 0f; Ir(app); Ui.Sonar("abrir"); }
        protected override void AlCerrar() { U.SoltarFoco(); Ui.Sonar("cerrar"); }
        void Ir(int k)
        {
            app = k; for (int i = 0; i < 4; i++) { Ui.Ver(vistas[i], i == k); Ui.Clase(tabs[i], "cel-tab-si", i == k); tabs[i][0].MarkDirtyRepaint(); } Ui.Clase(marco, "cel-ancho", k == 0); txtTitulo.text = nombres[k]; U.Mandar("telefono", 0, 0f, apps[k]);
            if (k == 0) centro = false; else if (k == 1) LlenarUber(); else if (k == 2) { if (abierto == null && chats.Count == 1) VerChat(chats[0]); else VerChat(abierto); } else VerFicha(ficha);
        }
        public override void Cuadro(float dt)
        {
            tAbre += dt; float k = Mathf.Clamp01(tAbre * 5f); k = 1f - (1f - k) * (1f - k) * (1f - k); Ui.Mover(marco, 0f, (1f - k) * 220f); Ui.Alfa(marco, k); EstadoPropio y = U.Mio; EstadoRun r = U.Run; if (y == null || r == null) return; Ui.Poner(txtHora, Textos.Hora(r.Hora)); int b = Mathf.CeilToInt(y.Bateria); if (b != bat) { bat = b; txtBat.text = b + "%"; Ui.Clase(txtBat, "mal", b <= 15); } bool sin = y.Bateria <= 0f; Ui.Ver(sinBat, sin); if (sin) return;
            if (!Campo.Escribiendo) for (int i = 0; i < 4; i++) if (SistemaUI.Bajo(Key.Digit1 + i)) { Ir(i); return; }
            if (app == 0) CuadroMapa(dt); else if (app == 1) CuadroUber(dt); else if (app == 2 && Campo.Escribiendo && SistemaUI.Entrar) { U.Chat.Mandar(campo); U.Foco(campo); }
        }
        int bat = -1;

        // ---------- mapa ----------
        PlanoMapa plano; Texture2D textura; Image mapaImg; VisualElement ventana, hoja; Lienzo marcas; readonly List<Label> rotulos = new List<Label>(); Label cargando; float zoom = 0.9f, cx, cz; bool centro, arrastra; Vector2 ultimo; float ultZoom = -1f, ultX, ultZ;
        VisualElement ArmarMapa()
        {
            mapaImg = new Image(); mapaImg.pickingMode = PickingMode.Ignore; mapaImg.scaleMode = ScaleMode.StretchToFill; mapaImg.AddToClassList("mapa-i"); hoja = Ui.Movil(Ui.Caja("mapa-h", mapaImg)); marcas = new Lienzo(PintarMarcas, "todo"); cargando = Ui.Texto("Cargando el mapa…", "mapa-c");
            ventana = Ui.Panel("mapa", hoja, marcas, cargando); ventana.RegisterCallback<PointerDownEvent>(e => { arrastra = true; ultimo = new Vector2(e.localPosition.x, e.localPosition.y); ventana.CapturePointer(e.pointerId); }); ventana.RegisterCallback<PointerMoveEvent>(e => { if (!arrastra) return; Vector2 p = new Vector2(e.localPosition.x, e.localPosition.y); cx -= (p.x - ultimo.x) / zoom; cz += (p.y - ultimo.y) / zoom; ultimo = p; });
            ventana.RegisterCallback<PointerUpEvent>(e => { arrastra = false; ventana.ReleasePointer(e.pointerId); }); ventana.RegisterCallback<WheelEvent>(e => { Zoom(e.delta.y > 0f ? 0.86f : 1.16f); e.StopPropagation(); });
            Boton a = new Boton("+", () => Zoom(1.3f), "mapa-b"), b = new Boton("−", () => Zoom(0.77f), "mapa-b"), c = new Boton("", () => centro = false, "mapa-b"); b.text = "-"; c.Add(Ui.Icono("persona", 24f)); VisualElement leyenda = Ui.Caja("mapa-l"); foreach (string[] x in new[] { new[] { "casa", "La casa" }, new[] { "disco", "Candelaria" }, new[] { "bencina", "Bencinera" }, new[] { "comida", "Comida" }, new[] { "farmacia", "Farmacia" }, new[] { "banca", "Banca" } }) leyenda.Add(Ui.Caja("fila mapa-lf", Ui.Icono(x[0], 20f, "", ColorLugar(x[0])), Ui.Texto(x[1], "mapa-lt")));
            ventana.Add(leyenda); ventana.Add(Ui.Caja("mapa-bs", a, b, c)); return ventana;
        }
        void Zoom(float k) { zoom = Mathf.Clamp(zoom * k, 0.35f, 4f); }
        static Tinta ColorLugar(string ic) { switch (ic) { case "casa": return new Tinta(253, 180, 58); case "disco": return new Tinta(255, 95, 162); case "bencina": return new Tinta(242, 97, 76); case "comida": return new Tinta(255, 206, 92); case "farmacia": return new Tinta(126, 208, 127); case "banca": return new Tinta(150, 190, 240); case "compra": return new Tinta(206, 160, 255); case "paco": return new Tinta(110, 170, 120); case "arbol": return new Tinta(120, 180, 120); default: return new Tinta(222, 214, 196); } }
        /// <summary>Avanza el dibujo del plano aunque el celular esté cerrado, para que esté listo al abrirlo.</summary>
        internal void Preparar()
        {
            if (textura != null || U.P == null || U.P.Mundo == null) return; IMundo m = U.P.Mundo; if (plano == null) plano = new PlanoMapa(m, 1024); float t0 = Time.realtimeSinceStartup; while (!plano.Seguir(2) && Time.realtimeSinceStartup - t0 < (Abierta && app == 0 ? 0.008f : 0.0015f)) { } if (!plano.Listo) return;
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
            foreach (CasaAmigo c in m.Casas) { if (c == d) continue; Punto(c.Pos, w, h, out x, out y); if (x < -9f || x > w + 9f || y < -9f || y > h + 9f) continue; t.Circulo(x, y, 9.5f * s, borde); FichaJugable f = U.Dueno(c); Iconos.Dibujar(t, "casa", x, y, 13f * s, f != null ? Chat.Legible(Tinta.Hex(f.ColorPelaje)) : new Tinta(222, 214, 196)); }
            foreach (Lugar l in m.Lugares) { Punto(l.Pos, w, h, out x, out y); if (x < -14f || x > w + 14f || y < -14f || y > h + 14f) continue; string ic = Iconos.DeLugar(l); Tinta c = ColorLugar(ic); if (ic == "pin" || ic == "arbol") { t.Circulo(x, y, 4.5f * s, borde); t.Circulo(x, y, 3f * s, c); continue; } t.Circulo(x, y, 12f * s, borde); Iconos.Dibujar(t, ic, x, y, 16f * s, c); }
            EntidadVista yo = U.P.Mia; if (d != null) { Punto(d.Pos, w, h, out x, out y); float p = 0.5f + 0.5f * Mathf.Sin(U.Tiempo * 4f); if (yo != null) { float mx, my; Punto(yo.Pos.XZ, w, h, out mx, out my); float l = Mathf.Sqrt((x - mx) * (x - mx) + (y - my) * (y - my)); int n = Mathf.Min(80, (int)(l / 13f)); for (int i = 1; i < n; i++) { float q = (i + Mathf.Repeat(U.Tiempo * 1.4f, 1f)) / n; if (q < 1f) t.Circulo(Mathf.Lerp(mx, x, q), Mathf.Lerp(my, y, q), 2.1f, new Tinta(253, 180, 58, 170)); } } t.Circulo(x, y, 19f + p * 6f, new Tinta(253, 180, 58, 80)); t.Circulo(x, y, 16f, borde); t.Circulo(x, y, 14f, new Tinta(253, 180, 58)); Iconos.Dibujar(t, "casa", x, y - 1f, 19f, new Tinta(58, 31, 12)); }
            int mio = U.Mio != null ? U.Mio.MonitoId : 0; foreach (Recuerdo r in U.Orden) { if (r.Id == mio || r.Ficha == null || !r.Vivo || r.Llego) continue; Punto(r.Pos.XZ, w, h, out x, out y); if (r.Pose == Estado.Caido) t.Circulo(x, y, 15f + Mathf.Sin(U.Tiempo * 8f) * 3f, new Tinta(242, 97, 76, 130)); t.Circulo(x, y, 12f, borde); Retrato.Dibujar(t, r.Ficha, x, y + 1f, 10f, 0f, r.Pose == Estado.Caido ? Retrato.Gesto.Botado : Retrato.Gesto.Normal, false, false); }
            if (yo != null) { Punto(yo.Pos.XZ, w, h, out x, out y); t.Circulo(x, y, 24f, new Tinta(255, 255, 255, 40)); t.Guardar(); t.Mover(x, y); t.Girar(U.RumboCamara * Mathf.Rad2Deg); t.Convexo(new Tinta(255, 244, 190, 90), 0f, 0f, -30f, -58f, 30f, -58f); t.Escalar(0.34f); Iconos.Dibujar(t, "flecha", 0f, 0f, 112f, borde); Iconos.Dibujar(t, "flecha", 0f, -1f, 84f, new Tinta(255, 255, 255)); t.Volver(); }
        }

        // ---------- uber ----------
        sealed class Viaje { public string Id, Nombre, Calle, Icono; public float Dist; public Boton B; public Label Precio; }
        readonly List<Viaje> viajes = new List<Viaje>(); ScrollView rolloUber; Label estadoUber; Boton pedir; Viaje elegido; float tUber;
        VisualElement ArmarUber() { rolloUber = Ui.Rollo("crece"); estadoUber = Ui.Texto("Paga la vaca. Caben cuatro.", "uber-e"); pedir = new Boton("Elige a dónde", Pedir, "b-ambar uber-p"); return Ui.Caja("cel-v", Ui.Caja("fila uber-t", Ui.Icono("auto", 40f, "", new Tinta(253, 243, 214)), Ui.Caja("crece", Ui.Texto("¿A dónde, jefe?", "uber-ti tt"), estadoUber)), rolloUber, pedir); }
        /// <summary>Misma cuenta que la sala: 2 lucas más 1 por cada 250 m; con Uber caro, el doble.</summary>
        int Precio(float d) { int p = 2 + (int)(d / 250f); return U.Run != null && (U.Run.Mods & Modificador.UberCaro) != 0 ? p * 2 : p; }
        void LlenarUber()
        {
            viajes.Clear(); rolloUber.Clear(); elegido = null; if (U.P == null || U.P.Mundo == null) return; IMundo m = U.P.Mundo; V2 yo = U.P.Mia != null ? U.P.Mia.Pos.XZ : new V2(0, 0); CasaAmigo d = U.Destino; List<Viaje> l = new List<Viaje>(); if (d != null) l.Add(new Viaje { Id = d.Id, Nombre = "Donde " + U.NombreDueno(d), Calle = d.Calle, Icono = "casa", Dist = -1f });
            foreach (Lugar x in m.Lugares) { float q = V2.Dist(x.Entrada, yo); if (q < 45f) continue; l.Add(new Viaje { Id = x.Id, Nombre = x.Nombre, Calle = x.Calle, Icono = Iconos.DeLugar(x), Dist = q }); } l.Sort((a, b) => a.Dist.CompareTo(b.Dist)); if (d != null) l[0].Dist = V2.Dist(d.Reja, yo);
            foreach (Viaje v in l) { Viaje w = v; w.Precio = Ui.Texto(Precio(w.Dist) + (Precio(w.Dist) == 1 ? " luca" : " lucas"), "uber-pr tt"); w.B = new Boton("", () => Elegir(w), "uber-f"); w.B.Add(Ui.Icono(w.Icono, 26f, "", ColorLugar(w.Icono))); w.B.Add(Ui.Caja("crece uber-n", Ui.Texto(w.Nombre, "uber-n1"), Ui.Texto((w.Calle != "" ? w.Calle + " · " : "") + Textos.Metros(w.Dist), "uber-n2"))); w.B.Add(w.Precio); viajes.Add(w); rolloUber.Add(w.B); }
            U.Titulos(rolloUber); if (viajes.Count > 0) Elegir(viajes[0]);
        }
        void Elegir(Viaje v) { elegido = v; foreach (Viaje x in viajes) Ui.Clase(x.B, "uber-si", x == v); Boton(); }
        void Boton() { if (elegido == null) return; int p = Precio(elegido.Dist), hay = U.Run != null ? U.Run.Vaca : 0; bool ok = hay >= p; Ui.Poner(pedir, ok ? "Pedir por " + Textos.Lucas(p) : "No alcanza: hay " + Textos.Lucas(hay)); if (pedir.enabledSelf != ok) pedir.SetEnabled(ok); }
        void Pedir() { if (elegido == null) return; U.Mandar("uber", 0, 0f, elegido.Id); estadoUber.text = "Buscando chofer para " + elegido.Nombre + "…"; }
        void CuadroUber(float dt) { tUber += dt; if (tUber > 0.5f) { tUber = 0f; Boton(); } if (!Campo.Escribiendo && SistemaUI.Entrar && pedir.enabledSelf) Pedir(); }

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
            Conversa c = Buscar(ap, ti); c.M.Add(new Mensaje { Quien = quien, Txt = txt, Mio = mio, Hora = U.Run != null ? Textos.Hora(U.Run.Hora) : "" }); if (c.M.Count > 60) c.M.RemoveAt(0); chats.Remove(c); chats.Insert(0, c); bool leyendo = Abierta && app == 2 && abierto == c; if (!leyendo && !mio) c.Nuevos++; if (Abierta && app == 2) { if (leyendo) { rolloMsg.Add(Burbuja(c.M[c.M.Count - 1])); Bajar(); } else if (abierto == null) VerChat(null); } Globitos();
        }
        VisualElement Burbuja(Mensaje m) { VisualElement b = Ui.Caja("wa-g" + (m.Mio ? " wa-mio" : "")); if (!m.Mio && m.Quien != "") { Label q = Ui.Texto(m.Quien, "wa-q tt"); q.style.color = Ui.C(ColorDe(m.Quien)); b.Add(q); } b.Add(Ui.Texto(m.Txt, "wa-x")); b.Add(Ui.Texto(m.Hora, "wa-o")); U.Titulos(b); return b; }
        Tinta ColorDe(string quien) { string q = Textos.Plano(quien); if (J.Fichas != null) foreach (FichaJugable f in J.Fichas.Jugables) if (Textos.Plano(f.Nombre) == q) return Chat.Legible(Tinta.Hex(f.ColorPelaje)); if (U.Run != null) foreach (JugadorRun j in U.Run.Jugadores) if (j.Nombre == quien) { FichaJugable f = J.Fichas.Jugable(j.Ficha); if (f != null) return Chat.Legible(Tinta.Hex(f.ColorPelaje)); } return new Tinta(126, 208, 127); }
        void Bajar() { rolloMsg.schedule.Execute(() => rolloMsg.scrollOffset = new Vector2(0f, 99999f)).ExecuteLater(40); }
        void VerChat(Conversa c)
        {
            abierto = c; Ui.Ver(listaChats, c == null); Ui.Ver(cajaChat, c != null);
            if (c == null) { rolloChats.Clear(); if (chats.Count == 0) rolloChats.Add(Ui.Texto("Nadie ha escrito. Raro.", "cel-nada")); foreach (Conversa x in chats) { Conversa y = x; Boton b = new Boton("", () => VerChat(y), "wa-f"); b.Add(Ui.Caja("wa-av", Ui.Icono(y.App == "uber" ? "auto" : y.App == "reparto" ? "caja" : y.Titulo == Grupo ? "persona" : "chat", 26f, "", new Tinta(24, 22, 28)))); string u = y.M.Count > 0 ? (y.M[y.M.Count - 1].Quien != "" ? y.M[y.M.Count - 1].Quien + ": " : "") + y.M[y.M.Count - 1].Txt : ""; b.Add(Ui.Caja("crece wa-n", Ui.Texto(y.Titulo, "wa-n1 tt"), Ui.Texto(u, "wa-n2"))); if (y.Nuevos > 0) b.Add(Ui.Texto(y.Nuevos.ToString(), "cel-g wa-nv tt")); rolloChats.Add(b); } U.Titulos(rolloChats); return; }
            c.Nuevos = 0; tituloChat.text = c.Titulo; rolloMsg.Clear(); foreach (Mensaje m in c.M) rolloMsg.Add(Burbuja(m)); Ui.Ver(cajaCampo, c.Titulo == Grupo); Globitos(); Bajar();
        }
        void Globitos() { int n = 0; foreach (Conversa c in chats) n += c.Nuevos; Ui.Ver(globitos[2], n > 0); Ui.Poner(globitos[2], n.ToString()); nuevos = n; if (globo != null) { Ui.Ver(globo, n > 0); Ui.Poner(globo, n.ToString()); } }

        /// <summary>Evento Telefono: "app|título|texto". Si el texto parte con "Alguien: ", ese es quien habla.</summary>
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Telefono) return; string[] p = Textos.Partes(e.Txt, 3); string ap = Textos.Plano(p[0]), ti = p[1], tx = p[2]; if (tx == "") { tx = ti; ti = p[0]; } if (tx == "") return; string quien = ""; int k = tx.IndexOf(": ", StringComparison.Ordinal); if (ap == "whatsapp" && k > 0 && k < 22) { quien = tx.Substring(0, k); tx = tx.Substring(k + 2); } else if (ap == "whatsapp" && ti != Grupo) quien = "";
            if (ap == "uber") estadoUber.text = (ti != "" && Textos.Plano(ti) != "uber" ? ti + ": " : "") + tx; Recibir(ap, ti == "" ? Textos.Primera(p[0]) : ti, quien, tx, false); Avisar(ap, ti == "" ? Textos.Primera(p[0]) : ti, (quien != "" ? quien + ": " : "") + tx);
        }

        // ---------- fichas ----------
        VisualElement cajaLista, cajaFicha; FichaJugable ficha; ScrollView rolloGrupo, rolloFicha;
        VisualElement ArmarAmigos() { rolloGrupo = Ui.Rollo("crece"); cajaLista = Ui.Caja("cel-v", rolloGrupo); rolloFicha = Ui.Rollo("crece"); Boton b = new Boton("", () => VerFicha(null), "wa-b"); b.Add(Ui.Icono("volver", 24f)); cajaFicha = Ui.Caja("cel-v", Ui.Caja("fila wa-h", b, Ui.Texto("Ficha", "wa-t tt")), rolloFicha); return Ui.Caja("cel-v", cajaLista, cajaFicha); }
        void VerFicha(FichaJugable f)
        {
            ficha = f; Ui.Ver(cajaLista, f == null); Ui.Ver(cajaFicha, f != null);
            if (f == null) { rolloGrupo.Clear(); foreach (Recuerdo r in U.Orden) { Recuerdo q = r; if (q.Ficha == null) continue; Boton b = new Boton("", () => VerFicha(q.Ficha), "wa-f"); b.Add(Ui.Cara(() => q.Ficha, 54f, () => !q.Vivo ? Retrato.Gesto.Muerto : q.Pose == Estado.Caido ? Retrato.Gesto.Botado : Retrato.Gesto.Normal, null, "", false)); b.Add(Ui.Caja("crece wa-n", Ui.Texto(q.Ficha.Nombre, "wa-n1 tt"), Ui.Texto(!q.Vivo ? "murió en el proceso" : q.Llego ? "llegó vivo" : q.Slot >= 0 ? U.NombreSlot(q.Slot) : "va solo", "wa-n2"))); rolloGrupo.Add(b); } U.Titulos(rolloGrupo); return; }
            rolloFicha.Clear(); rolloFicha.Add(Ui.Caja("ficha-c", Ui.Caja("ficha-r", Ui.Cara(() => f, 150f)), Ui.Texto(f.Nombre, "ficha-n tt"), Ui.Texto(f.Titulo, "ficha-ti"))); Dato(f.PoderNombre, f.PoderDescripcion); Dato("Debilidad", f.Debilidad); Dato("Si a alguien se le cae el helado", f.Helado); if (f.Socio != "") Dato("Socio", Nombre(f.Socio)); if (f.Rivalidad != "") Dato("Pica con", Nombre(f.Rivalidad)); U.Titulos(rolloFicha);
        }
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
        void Avisar(string ap, string ti, string tx) { vibra = 0.7f; if (Abierta) return; Nota n = notas[0]; notas.RemoveAt(0); notas.Add(n); n.Ap = ap == "uber" ? "auto" : ap == "reparto" ? "caja" : "chat"; n.Ti.text = ti; n.Tx.text = tx; n.Edad = 0f; n.Queda = 4f + tx.Length * 0.045f; Ui.Ver(n.Raiz, true); n.Raiz.BringToFront(); n.Raiz[0].MarkDirtyRepaint(); }
        /// <summary>Lo llama el HUD en cada cuadro.</summary>
        internal void CuadroNotis(float dt)
        {
            Preparar(); Ui.Ver(cajaNotis, !Abierta); if (vibra > 0f) { vibra = Mathf.Max(0f, vibra - dt); dibujo.Repintar(); } for (int i = 0; i < notas.Count; i++) { Nota n = notas[i]; if (n.Queda <= 0f) { if (Ui.SeVe(n.Raiz)) Ui.Ver(n.Raiz, false); continue; } n.Queda -= dt; n.Edad += dt; float a = Mathf.Clamp01(Mathf.Min(n.Edad * 6f, n.Queda * 4f)); Ui.Alfa(n.Raiz, a); Ui.Mover(n.Raiz, (1f - a) * 60f, 0f); }
        }
    }
}
