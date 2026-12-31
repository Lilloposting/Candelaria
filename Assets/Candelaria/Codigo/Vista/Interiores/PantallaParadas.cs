using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Pz = Cande.Interiores;

namespace Cande.Vista
{
    /// <summary>
    /// Lo que se ve en las paradas: la puerta que se abre, la tarjeta de la misión (qué hacer, qué falta, cuánto queda), los sellos con su efecto, los premios que se usan, cuánto se ladea la bandeja y la marca que lleva al punto que toca.
    /// UI Toolkit armado por código, sin hojas de estilo ni texturas externas. Usa la letra y el panel de la interfaz si están en Resources/UI.
    /// </summary>
    public sealed class PantallaParadas
    {
        static readonly Color Crema = C(0xfdf3d6), Fondo = C(0x26222a, 0.95f), Ambar = C(0xfdb43a), Verde = C(0x7ed07f), Rojo = C(0xf2614c), Gris = C(0xb9ae98), Hueco = C(0x100e14, 0.9f);
        sealed class SelloU { public string Id, Titulo, Detalle; public float Queda; public VisualElement V, Aro; public Label T; public float Salto; }
        sealed class PremioU { public string Id; public VisualElement V; public Label T; public int Usos; public float Queda; }

        readonly Juego J; readonly VisualElement raiz, columna, tarjeta, icono, barra, relleno, puntos, filaSellos, grande, grandeIcono, hojaIzq, hojaDer, bandeja, bandejaTabla, mini, miniHoja, cajaPremios, marca, marcaPin; readonly Label titulo, tiempo, que, estado, grandeT, grandeD, cartel, cartelS, racha, marcaL; readonly VisualElement cajaCartel;
        readonly List<SelloU> sellos = new List<SelloU>(); readonly List<PremioU> premios = new List<PremioU>(); readonly Dictionary<string, Texture2D> dibujos = new Dictionary<string, Texture2D>();
        string parada = ""; EstadoMision est; float queda, total, tarda, tGrande, tPuerta = 9f, durPuerta = 0.45f, tCartel = 9f, vuelco, tVuelco, golpe; int hecho, son = -1, segundo = -1; bool abierta, afuera, hayMarca; Vector3 marcaEn; float tMarca, tMostrar; PanelSettings ajustes;

        /// <summary>Cómo se llama y qué dibujo tiene cada parada.</summary>
        static readonly string[][] Nombres = { new[] { "mcdo", "El bajón" }, new[] { "copec", "La previa del completo" }, new[] { "liquidos", "Cierra en un minuto" }, new[] { "plaza", "Hacer mano" }, new[] { "farmacia", "La farmacia de turno" }, new[] { "pronto", "El café del Pronto" }, new[] { "after", "El after" }, new[] { "cerro", "El mirador" }, new[] { "cda", "Tercer tiempo" }, new[] { "portal", "Vitrinear" }, new[] { "kfc", "El balde" }, new[] { "streat", "Siete carnes" }, new[] { "pumptrack", "Una vuelta" }, new[] { "banquita", "La banquita de Abdo" } };
        static string Nombre(string id) { foreach (string[] n in Nombres) if (n[0] == id) return n[1]; return id; }

        public PantallaParadas(Juego j)
        {
            J = j; PanelSettings a = Resources.Load<PanelSettings>("UI/Panel"); ajustes = a != null ? UnityEngine.Object.Instantiate(a) : ScriptableObject.CreateInstance<PanelSettings>(); ajustes.name = "Panel de paradas"; ThemeStyleSheet te = Resources.Load<ThemeStyleSheet>("UI/Tema"); if (te != null) ajustes.themeStyleSheet = te; ajustes.scaleMode = PanelScaleMode.ScaleWithScreenSize; ajustes.referenceResolution = new Vector2Int(1600, 900); ajustes.screenMatchMode = PanelScreenMatchMode.Expand; ajustes.sortingOrder = 9f;
            GameObject g = new GameObject("Interfaz de paradas"); UnityEngine.Object.DontDestroyOnLoad(g); UIDocument d = g.AddComponent<UIDocument>(); d.panelSettings = ajustes; VisualElement r = d.rootVisualElement; raiz = Caja(); Lleno(raiz); if (r == null) { Debug.LogError("UI Toolkit no entregó la raíz de las paradas"); } else { r.pickingMode = PickingMode.Ignore; Lleno(r); r.Add(raiz); }
            Font f = Resources.Load<Font>("UI/CandeTexto"), ft = Resources.Load<Font>("UI/CandeTitulo"); if (f == null) f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); if (f != null) raiz.style.unityFontDefinition = FontDefinition.FromFont(f); raiz.style.color = Crema;

            // columna de la derecha, bajo la hora y los modificadores. Va en la interfaz, con los avisos de los demás: así se apilan y nada se tapa
            columna = Caja(); columna.style.width = 330f; columna.style.alignItems = Align.FlexEnd; columna.style.marginBottom = 8f; Sitio("derecha").Add(columna);
            tarjeta = Caja(); Placa(tarjeta, Fondo, 18f); tarjeta.style.width = 330f; tarjeta.style.paddingLeft = tarjeta.style.paddingRight = 14f; tarjeta.style.paddingTop = 11f; tarjeta.style.paddingBottom = 13f; tarjeta.style.borderLeftWidth = 6f; tarjeta.style.borderLeftColor = Ambar; columna.Add(tarjeta);
            VisualElement cab = Fila(); icono = Caja(); icono.style.width = icono.style.height = 46f; icono.style.marginRight = 10f; icono.style.flexShrink = 0f; titulo = Texto("", 19f, Crema, ft); titulo.style.flexGrow = 1f; titulo.style.flexShrink = 1f; titulo.style.whiteSpace = WhiteSpace.Normal; tiempo = Texto("", 27f, Ambar, ft); tiempo.style.marginLeft = 8f; cab.Add(icono); cab.Add(titulo); cab.Add(tiempo); tarjeta.Add(cab);
            que = Texto("", 18f, Crema, null); que.style.whiteSpace = WhiteSpace.Normal; que.style.marginTop = 6f; tarjeta.Add(que); puntos = Fila(); puntos.style.marginTop = 8f; puntos.style.flexWrap = Wrap.Wrap; tarjeta.Add(puntos); estado = Texto("", 15f, Gris, null); estado.style.marginTop = 4f; tarjeta.Add(estado);
            barra = Caja(); barra.style.height = 8f; barra.style.marginTop = 9f; Placa(barra, Hueco, 4f); relleno = Caja(); relleno.style.height = 8f; Placa(relleno, Ambar, 4f); barra.Add(relleno); tarjeta.Add(barra);
            // la cortina de Líquidos en chico: se ve cuánto espacio queda para salir
            mini = Caja(); mini.style.width = 96f; mini.style.height = 62f; mini.style.marginTop = 9f; mini.style.alignSelf = Align.Center; Placa(mini, C(0x3a2a18), 4f); mini.style.overflow = Overflow.Hidden; Borde(mini, C(0x59666c), 4f); miniHoja = Caja(); miniHoja.style.position = Position.Absolute; miniHoja.style.left = 0f; miniHoja.style.right = 0f; miniHoja.style.top = 0f; miniHoja.style.backgroundColor = C(0x9fb0b8); miniHoja.style.borderBottomWidth = 4f; miniHoja.style.borderBottomColor = C(0xe8b820); mini.Add(miniHoja); tarjeta.Add(mini);
            filaSellos = Caja(); filaSellos.style.flexDirection = FlexDirection.RowReverse; filaSellos.style.flexWrap = Wrap.Wrap; filaSellos.style.marginTop = 10f; filaSellos.style.width = 330f; columna.Add(filaSellos); racha = Texto("", 16f, C(0x3a1f0c), ft); Placa(racha, Ambar, 11f); racha.style.paddingLeft = racha.style.paddingRight = 12f; racha.style.paddingTop = 4f; racha.style.paddingBottom = 5f; racha.style.marginTop = 6f; columna.Add(racha); cajaPremios = Caja(); cajaPremios.style.alignItems = Align.FlexEnd; columna.Add(cajaPremios);

            // sello grande que cae al ganar
            grande = Caja(); grande.style.marginTop = 6f; grande.style.marginLeft = grande.style.marginRight = 24f; grande.style.alignItems = Align.Center; grandeIcono = Caja(); grandeIcono.style.width = grandeIcono.style.height = 150f; grande.Add(grandeIcono); grandeT = Texto("", 44f, C(0xffe9b8), ft); Sombra(grandeT); grandeT.style.marginTop = 6f; grandeD = Texto("", 22f, Crema, null); Sombra(grandeD); grandeD.style.maxWidth = 620f; grandeD.style.whiteSpace = WhiteSpace.Normal; grandeD.style.unityTextAlign = TextAnchor.UpperCenter; grande.Add(grandeT); grande.Add(grandeD); Sitio("medio").Add(grande);
            // bandeja que se ladea
            bandeja = Caja(); bandeja.style.marginBottom = 10f; bandeja.style.alignItems = Align.Center; bandejaTabla = Caja(); bandejaTabla.style.width = 210f; bandejaTabla.style.height = 14f; Placa(bandejaTabla, C(0x7a3a2a), 6f); for (int i = 0; i < 3; i++) { VisualElement x = Caja(); x.style.position = Position.Absolute; x.style.bottom = 13f; x.style.left = 24f + i * 58f; x.style.width = i == 1 ? 34f : 40f; x.style.height = i == 1 ? 44f : 27f; Placa(x, i == 0 ? C(0xd98f3c) : i == 1 ? C(0xc02a26) : C(0xf2c230), i == 0 ? 12f : 4f); bandejaTabla.Add(x); } bandeja.Add(bandejaTabla); Label bt = Texto("Afírmala: suave y sin correr", 16f, Crema, null); Sombra(bt); bt.style.marginTop = 10f; bandeja.Add(bt); Sitio("abajo").Add(bandeja);

            // la marca del punto que toca: un pin que se queda en la orilla de la pantalla cuando el punto está fuera de vista
            marca = Caja(); marca.style.position = Position.Absolute; marca.style.left = -40f; marca.style.top = -20f; marca.style.width = 80f; marca.style.alignItems = Align.Center; marcaPin = Caja(); marcaPin.style.width = marcaPin.style.height = 40f; Placa(marcaPin, Ambar, 20f); Borde(marcaPin, C(0x3a1f0c), 3f); marcaPin.style.borderBottomRightRadius = 2f; marcaPin.style.alignItems = Align.Center; marcaPin.style.justifyContent = Justify.Center; VisualElement ojo = Caja(); ojo.style.width = ojo.style.height = 13f; Placa(ojo, C(0x3a1f0c), 7f); marcaPin.Add(ojo); marca.Add(marcaPin); marcaL = Texto("", 16f, Crema, ft); Sombra(marcaL); marcaL.style.position = Position.Absolute; marcaL.style.top = -26f; marcaL.style.left = 0f; marcaL.style.right = 0f; marcaL.style.unityTextAlign = TextAnchor.MiddleCenter; marca.Add(marcaL); raiz.Add(marca);

            // la puerta: dos hojas que se abren
            hojaIzq = Hoja(true); hojaDer = Hoja(false); raiz.Add(hojaIzq); raiz.Add(hojaDer); cajaCartel = Caja(); Lleno(cajaCartel); cajaCartel.style.alignItems = Align.Center; cajaCartel.style.justifyContent = Justify.Center; cartel = Texto("", 64f, C(0xffe9b8), ft); Sombra(cartel); cartelS = Texto("", 22f, Crema, null); Sombra(cartelS); cajaCartel.Add(cartel); cajaCartel.Add(cartelS); raiz.Add(cajaCartel); Limpiar();
        }
        /// <summary>El lugar de la interfaz para ese tipo de aviso; si no está, la pantalla propia.</summary>
        VisualElement Sitio(string cual) { VisualElement v = SistemaUI.Yo != null ? SistemaUI.Yo.Sitio(cual) : null; return v ?? raiz; }
        VisualElement Hoja(bool izq) { VisualElement v = Caja(); v.style.position = Position.Absolute; v.style.top = 0f; v.style.bottom = 0f; v.style.width = Length.Percent(51f); if (izq) v.style.left = 0f; else v.style.right = 0f; v.style.backgroundColor = C(0x0b090f); VisualElement b = Caja(); b.style.position = Position.Absolute; b.style.top = 0f; b.style.bottom = 0f; b.style.width = 10f; if (izq) b.style.right = 0f; else b.style.left = 0f; b.style.backgroundColor = C(0x3a3440); v.Add(b); VisualElement m = Caja(); m.style.position = Position.Absolute; m.style.top = Length.Percent(44f); m.style.height = Length.Percent(14f); m.style.width = 9f; if (izq) m.style.right = 44f; else m.style.left = 44f; Placa(m, C(0xb9bec4), 4f); v.Add(m); return v; }

        public void Limpiar() { Cerrar(); foreach (SelloU s in sellos) s.V.RemoveFromHierarchy(); sellos.Clear(); foreach (PremioU p in premios) p.V.RemoveFromHierarchy(); premios.Clear(); Ver(racha, false); Ver(grande, false); tGrande = 0f; tPuerta = tCartel = 9f; Ver(hojaIzq, false); Ver(hojaDer, false); Ver(cajaCartel, false); Ver(bandeja, false); tVuelco = 0f; }
        void Cerrar() { abierta = hayMarca = false; parada = ""; Ver(tarjeta, false); Ver(marca, false); }

        /// <summary>Cambió de lado de la puerta aunque el aviso no haya llegado todavía.</summary>
        public void Cruzar(LocalInterior a, LocalInterior de) { if (tPuerta > durPuerta + 0.25f) Puerta(a, AvisosParada.Fundido); if (de != null && a == null && !afuera) Cerrar(); }
        void Puerta(LocalInterior a, float n) { tPuerta = 0f; durPuerta = Mathf.Max(0.2f, n); tCartel = a != null ? 0f : 9f; if (a != null) { cartel.text = a.Plano.Id == "after" ? "El after" : a.Lugar != null ? a.Lugar.Nombre : a.Plano.Nombre; cartelS.text = a.Casa != null ? "donde " + Mayus(a.Casa.Apodo) : Nombre(a.Plano.Id == "copec" && a.Lugar != null && a.Lugar.Id == "copec_pronto" ? "pronto" : a.Plano.Id); } }
        static string Mayus(string s) { return string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1); }

        public void AlEvento(in Evento e, MundoConInteriores m)
        {
            int slot = J.Partida != null ? J.Partida.MiSlot : -1; if (e.Para >= 0 && e.Para != slot) return;
            if (AvisosParada.Es(e, AvisosParada.Puerta)) { Puerta(m != null && e.A >= 0 && e.A < m.Locales.Count ? m.Locales[e.A] : null, e.N); return; }
            if (e.Tipo != TipoEvento.Efecto) return;
            if (AvisosParada.Es(e, AvisosParada.Mision)) Mision(e);
            else if (AvisosParada.Es(e, AvisosParada.Sello)) Sello(AvisosParada.Parte(e.Txt, 1), AvisosParada.Parte(e.Txt, 2), AvisosParada.Parte(e.Txt, 3), e.N);
            else if (AvisosParada.Es(e, AvisosParada.Premio)) Premio(AvisosParada.Parte(e.Txt, 1), AvisosParada.Parte(e.Txt, 2), e.A, e.N);
            else if (AvisosParada.Es(e, AvisosParada.Racha)) { bool dos = AvisosParada.Parte(e.Txt, 1) == "2"; racha.text = dos ? "NOCHE HISTÓRICA" : "EN RACHA  +5%"; Ver(racha, true); }
            else if (AvisosParada.Es(e, AvisosParada.Bandeja)) { EntidadVista mia = J.Partida.Mia; if (mia != null && e.A == mia.Id) { vuelco = e.N; tVuelco = 0.6f; } }
        }
        void Mision(in Evento e)
        {
            string id = AvisosParada.Parte(e.Txt, 1), q = AvisosParada.Parte(e.Txt, 2); int h, t; int.TryParse(AvisosParada.Parte(e.Txt, 3), out h); int.TryParse(AvisosParada.Parte(e.Txt, 4), out t); EstadoMision x = (EstadoMision)Mathf.Clamp(e.A, 0, 6);
            if (x == EstadoMision.Afuera) { if (id == parada) Cerrar(); return; } bool corre = x == EstadoMision.EnCurso, vive = corre || x == EstadoMision.PorPartir; if (x == EstadoMision.PorPartir && abierta && parada != id && est == EstadoMision.EnCurso) return;      // en medio de una, pasar por fuera de otra no la tapa
            bool nueva = !abierta || id != parada || vive && est != x;
            if (nueva) { abierta = true; parada = id; afuera = e.B < 0; total = Mathf.Max(1f, e.N); Fondo2(icono, Dibujo(id)); titulo.text = Nombre(id); son = -1; Ver(tarjeta, true); golpe = 1f; tMostrar = 0f; } if (que.text != q) { golpe = 1f; que.text = q; } est = x; queda = corre ? e.N : 0f; total = Mathf.Max(total, e.N); Ver(que, q != "");
            hayMarca = vive && AvisosParada.Parte(e.Txt, 5) == "1"; marcaEn = e.Pos.U() + Vector3.up * 1.7f; if (!hayMarca) Ver(marca, false);
            Color c = vive ? Ambar : x == EstadoMision.Perdida || x == EstadoMision.Abandonada ? Rojo : Verde; tarjeta.style.borderLeftColor = c; if (!vive) { tarda = 5f; estado.text = x == EstadoMision.Perfecta ? "PERFECTO" : x == EstadoMision.Ganada ? "LISTO" : x == EstadoMision.Perdida ? DeNuevo(id, e.N) : "La dejaron botada"; estado.style.color = c; } else estado.text = ""; if (!corre) { tiempo.text = ""; segundo = -1; }
            Ver(estado, !vive); Ver(barra, corre); if (!corre) h = t = 0; if (h != hecho || t != son) { hecho = h; son = t; puntos.Clear(); if (t > 0 && t <= 12) for (int i = 0; i < t; i++) { VisualElement p = Caja(); p.style.width = Mathf.Clamp(286f / t - 6f, 14f, 46f); p.style.height = 13f; p.style.marginRight = 6f; p.style.marginBottom = 3f; Placa(p, i < h ? Verde : Hueco, 6f); if (i >= h) Borde(p, C(0xfdf3d6, 0.25f), 2f); puntos.Add(p); } else if (t > 12) puntos.Add(Texto(h + " de " + t, 17f, Verde, null)); }
            Ver(puntos, t > 0);
        }
        static string DeNuevo(string id, float n) { return id == "liquidos" ? n > 0f ? "Cerró. Abre de nuevo en " + Reloj(n) : "Cerró. Será otra noche" : n > 0f ? "No resultó. En " + Mathf.CeilToInt(n) + " s se puede de nuevo" : "No resultó"; }
        void Sello(string id, string t, string d, float n)
        {
            SelloU s = sellos.Find(x => x.Id == id); if (s == null) { s = new SelloU { Id = id }; s.V = Caja(); s.V.style.width = 60f; s.V.style.alignItems = Align.Center; s.V.style.marginLeft = 4f; s.V.style.marginBottom = 4f; s.Aro = Caja(); s.Aro.style.width = s.Aro.style.height = 54f; Fondo2(s.Aro, Dibujo(id)); s.T = Texto("", 13f, Crema, null); Sombra(s.T); s.V.Add(s.Aro); s.V.Add(s.T); filaSellos.Add(s.V); sellos.Add(s); s.Aro.style.rotate = new Rotate(new Angle((id.Length * 37 % 21) - 10f)); }
            s.Titulo = t; s.Detalle = d; s.Queda = n; s.Salto = 1f; s.T.text = n > 0f ? Reloj(n) : n < 0f ? "la noche" : ""; tGrande = 4.6f; Fondo2(grandeIcono, Dibujo(id)); grandeT.text = t; grandeD.text = d; Ver(grande, true);
        }
        void Premio(string id, string n, int usos, float q)
        {
            PremioU p = premios.Find(x => x.Id == id); if (q == 0f || usos == 0) { if (p != null) { p.V.RemoveFromHierarchy(); premios.Remove(p); } return; }
            if (p == null) { p = new PremioU { Id = id }; p.V = Fila(); Placa(p.V, C(0x1f1c22, 0.93f), 11f); p.V.style.paddingLeft = p.V.style.paddingRight = 12f; p.V.style.paddingTop = 4f; p.V.style.paddingBottom = 5f; p.V.style.marginTop = 6f; p.T = Texto("", 15f, Crema, null); p.V.Add(p.T); cajaPremios.Add(p.V); premios.Add(p); } p.Usos = usos; p.Queda = q; p.T.text = n + (usos > 0 ? "  x" + usos + "  ·  con la mano vacía" : "");
        }

        public void Cuadro(float dt, IPartida p, LocalInterior aqui, float cortina)
        {
            bool juego = p != null && p.Run != null && p.Run.Fase == Fase.Run; Ver(columna, juego); if (abierta)
            {
                if (est == EstadoMision.EnCurso) { queda = Mathf.Max(0f, queda - dt); int s = Mathf.CeilToInt(queda); if (s != segundo) { segundo = s; tiempo.text = Reloj(queda); tiempo.style.color = s <= 12 ? Rojo : Ambar; } relleno.style.width = Length.Percent(100f * Mathf.Clamp01(queda / total)); relleno.style.backgroundColor = queda <= 12f ? Rojo : Ambar; if (queda <= 12f) golpe = Mathf.Max(golpe, 0.25f * (1f - Mathf.Repeat(queda, 1f))); if (queda <= 0f) { tarda += dt; if (tarda > 8f) Cerrar(); } else tarda = 0f; }
                else if (est == EstadoMision.PorPartir) { tMostrar += dt; if (afuera) Ver(tarjeta, tMostrar < 8f); }      // en la calle se asoma un rato y queda solo la marca; adentro, hasta que alguien parta
                else { tarda -= dt; if (tarda <= 0f) Cerrar(); } golpe = Mathf.MoveTowards(golpe, 0f, dt * 3f); float k = 1f + 0.05f * golpe; tarjeta.style.scale = new Scale(new Vector3(k, k, 1f)); tarjeta.style.transformOrigin = new TransformOrigin(Length.Percent(100f), Length.Percent(0f), 0f); bool lq = parada == "liquidos" && est == EstadoMision.EnCurso; Ver(mini, lq); if (lq) miniHoja.style.height = Length.Percent(100f * (1f - Mathf.Clamp01(cortina)));
            }
            Marca(dt, juego ? p : null); for (int i = 0; i < sellos.Count; i++) { SelloU s = sellos[i]; if (s.Queda > 0f) { int a = Mathf.CeilToInt(s.Queda); s.Queda = Mathf.Max(0f, s.Queda - dt); int b = Mathf.CeilToInt(s.Queda); if (a != b) { s.T.text = b > 0 ? Reloj(s.Queda) : ""; s.T.style.color = b <= 20 ? Rojo : Crema; } if (s.Queda <= 0f) s.Aro.style.opacity = 0.5f; } if (s.Salto > 0f) { s.Salto = Mathf.Max(0f, s.Salto - dt * 2f); float k = 1f + s.Salto * 0.5f; s.Aro.style.scale = new Scale(new Vector3(k, k, 1f)); s.Aro.style.opacity = 1f; } }
            if (tGrande > 0f) { tGrande -= dt; float a = 4.6f - tGrande, k = a < 0.16f ? Mathf.Lerp(2.7f, 0.92f, a / 0.16f) : a < 0.3f ? Mathf.Lerp(0.92f, 1f, (a - 0.16f) / 0.14f) : 1f; grandeIcono.style.scale = new Scale(new Vector3(k, k, 1f)); grandeIcono.style.rotate = new Rotate(new Angle(-9f)); float o = Mathf.Clamp01(tGrande * 2f); grande.style.opacity = o * Mathf.Clamp01(a * 9f); if (tGrande <= 0f) Ver(grande, false); }
            if (tPuerta < 5f) { tPuerta += dt; float t = Mathf.Clamp01((tPuerta - 0.06f) / durPuerta), k = t * t * (3f - 2f * t); bool ver = t < 1f; Ver(hojaIzq, ver); Ver(hojaDer, ver); if (ver) { hojaIzq.style.translate = new Translate(Length.Percent(-101f * k), new Length(0f)); hojaDer.style.translate = new Translate(Length.Percent(101f * k), new Length(0f)); } }
            if (tCartel < 5f) { tCartel += dt; float o = Mathf.Clamp01(tCartel * 6f) * Mathf.Clamp01((1.9f - tCartel) * 2f); cajaCartel.style.opacity = o; Ver(cajaCartel, tCartel < 1.95f); if (tCartel >= 1.95f) tCartel = 9f; }
            if (tVuelco > 0f) { tVuelco -= dt; Ver(bandeja, tVuelco > 0f); float g = Mathf.Sin(Time.time * 2.3f) * 5f + vuelco * 30f * Mathf.Sign(Mathf.Sin(Time.time * 0.9f) + 0.2f); bandejaTabla.style.rotate = new Rotate(new Angle(g)); bandejaTabla.style.backgroundColor = Color.Lerp(C(0x7a3a2a), Rojo, vuelco); }
        }

        /// <summary>El pin sobre el punto que toca, con los metros. Si queda fuera de la pantalla se pega a la orilla y la punta muestra para dónde. Al llegar se esconde: ahí manda el aviso de la E.</summary>
        void Marca(float dt, IPartida p)
        {
            Camera c = J.Camara; EntidadVista mia = p != null ? p.Mia : null; if (!hayMarca || !abierta || c == null || mia == null || p.Yo != null && p.Yo.Mini != "" || tPuerta < durPuerta) { Ver(marca, false); return; }
            float w = raiz.layout.width, h = raiz.layout.height, lejos = new Vector2(marcaEn.x - mia.Pos.X, marcaEn.z - mia.Pos.Z).magnitude; if (!(w > 10f) || !(h > 10f) || lejos < 1.3f) { Ver(marca, false); return; }
            tMarca += dt; Vector3 v = c.WorldToViewportPoint(marcaEn); Vector2 m = new Vector2(w * 0.5f, h * 0.5f), d = new Vector2(v.x * w, (1f - v.y) * h) - m; bool atras = v.z <= 0.05f; if (atras) d = -d; float mx = w * 0.5f - 60f, my = h * 0.5f - 90f, giro = 45f; bool orilla = atras || Mathf.Abs(d.x) > mx || Mathf.Abs(d.y) > my;
            if (orilla) { if (d.sqrMagnitude < 1f) d = Vector2.up; d *= Mathf.Min(mx / Mathf.Max(0.01f, Mathf.Abs(d.x)), my / Mathf.Max(0.01f, Mathf.Abs(d.y))); giro = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 45f; } else d.y += Mathf.Sin(tMarca * 4.5f) * 5f - 28f;
            Ver(marca, true); marca.style.translate = new Translate(new Length(m.x + d.x), new Length(m.y + d.y)); marcaPin.style.rotate = new Rotate(new Angle(giro)); marcaL.text = Mathf.CeilToInt(lejos) + " m";
        }

        // ---------- dibujos de los sellos ----------
        Texture2D Dibujo(string id)
        {
            Texture2D t; if (dibujos.TryGetValue(id, out t)) return t; const int n = 192; Pz.PapelI p = new Pz.PapelI(n, n); Pz.LaminasI.PintarSello(p, id, n); byte[] b = new byte[n * n * 4]; for (int y = 0; y < n; y++) Buffer.BlockCopy(p.Px, y * n * 4, b, (n - 1 - y) * n * 4, n * 4); t = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "Sello " + id, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; t.SetPixelData(b, 0); t.Apply(true, true); return dibujos[id] = t;
        }

        // ---------- atajos ----------
        static Color C(uint rgb, float a = 1f) { return new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, a); }
        static VisualElement Caja() { return new VisualElement { pickingMode = PickingMode.Ignore }; }
        static VisualElement Fila() { VisualElement v = Caja(); v.style.flexDirection = FlexDirection.Row; v.style.alignItems = Align.Center; return v; }
        static void Lleno(VisualElement v) { v.style.position = Position.Absolute; v.style.left = v.style.right = v.style.top = v.style.bottom = 0f; }
        static void Placa(VisualElement v, Color c, float r) { v.style.backgroundColor = c; v.style.borderTopLeftRadius = v.style.borderTopRightRadius = v.style.borderBottomLeftRadius = v.style.borderBottomRightRadius = r; }
        static void Borde(VisualElement v, Color c, float g) { v.style.borderLeftWidth = v.style.borderRightWidth = v.style.borderTopWidth = v.style.borderBottomWidth = g; v.style.borderLeftColor = v.style.borderRightColor = v.style.borderTopColor = v.style.borderBottomColor = c; }
        static Label Texto(string s, float tam, Color c, Font f) { Label l = new Label(s) { pickingMode = PickingMode.Ignore, enableRichText = false }; l.style.fontSize = tam; l.style.color = c; l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0f; l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0f; if (f != null) l.style.unityFontDefinition = FontDefinition.FromFont(f); return l; }
        static void Sombra(Label l) { l.style.textShadow = new TextShadow { offset = new Vector2(0f, 3f), blurRadius = 2f, color = new Color(0f, 0f, 0f, 0.8f) }; }
        static void Fondo2(VisualElement v, Texture2D t) { v.style.backgroundImage = new StyleBackground(t); }
        static void Ver(VisualElement v, bool si) { DisplayStyle d = si ? DisplayStyle.Flex : DisplayStyle.None; if (v.style.display != d) v.style.display = d; }
        static string Reloj(float s) { int n = Mathf.CeilToInt(s); return n < 60 ? n.ToString() : n / 60 + ":" + (n % 60).ToString("00"); }
    }
}
