using System;
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// El panel chico de la quest (Efecto "quest|...", ver AvisosQuest) en la columna de la derecha, y el globo del sapo. Solo interfaz: lo usa SistemaQuests y el simulador de la ola 2 lo puede mirar sin Unity.
    /// </summary>
    public sealed class PanelQuest
    {
        static readonly Color Crema = C(0xfdf3d6), Fondo = C(0x221f27, 0.94f), Ambar = C(0xfdb43a), Verde = C(0x7ed07f), Rojo = C(0xf2614c), Gris = C(0xb9ae98), Hueco = C(0x100e14, 0.9f), Lima = C(0x9cff8a);
        VisualElement capa, tarjeta, puntos; Label etiqueta, titulo, paso, que, pie, globoSapo; Font letra, gorda;
        string id = "", txtQue = "", nombrePaso = ""; EstadoQuest est = EstadoQuest.Dejada; int hecho, total = -1; bool marca, abierta; Vector3 donde; float reloj, tCierra, golpe, tPie, tSapo;
        /// <summary>El sapo tiene algo que decir en este momento.</summary>
        public bool Hablando { get { return tSapo > 0f; } }

        public void Limpiar() { abierta = false; id = ""; total = -1; tSapo = 0f; if (tarjeta != null) Ver(tarjeta, false); if (globoSapo != null) Ver(globoSapo, false); }
        public void Quitar() { Limpiar(); if (capa != null) capa.RemoveFromHierarchy(); if (tarjeta != null) tarjeta.RemoveFromHierarchy(); capa = null; tarjeta = null; }

        void Armar()
        {
            letra = Resources.Load<Font>("UI/CandeTexto"); gorda = Resources.Load<Font>("UI/CandeTitulo"); capa = Kit.Capa("Quests");
            tarjeta = Caja(); tarjeta.style.width = 300f; Placa(tarjeta, Fondo, 16f); tarjeta.style.paddingLeft = tarjeta.style.paddingRight = 13f; tarjeta.style.paddingTop = 10f; tarjeta.style.paddingBottom = 11f; tarjeta.style.borderLeftWidth = 6f; tarjeta.style.borderLeftColor = Ambar; tarjeta.style.alignSelf = Align.FlexEnd;
            VisualElement cab = Fila(); etiqueta = Texto("QUEST", 12f, C(0x3a1f0c), gorda); Placa(etiqueta, Ambar, 7f); etiqueta.style.paddingLeft = etiqueta.style.paddingRight = 7f; etiqueta.style.paddingTop = 2f; etiqueta.style.paddingBottom = 3f; etiqueta.style.marginRight = 8f; etiqueta.style.flexShrink = 0f;
            titulo = Texto("", 19f, Crema, gorda); titulo.style.flexGrow = 1f; titulo.style.flexShrink = 1f; titulo.style.whiteSpace = WhiteSpace.Normal; cab.Add(etiqueta); cab.Add(titulo); tarjeta.Add(cab);
            paso = Texto("", 15f, Ambar, gorda); paso.style.marginTop = 5f; tarjeta.Add(paso); que = Texto("", 16f, Crema, letra); que.style.whiteSpace = WhiteSpace.Normal; que.style.marginTop = 3f; tarjeta.Add(que);
            puntos = Fila(); puntos.style.marginTop = 8f; tarjeta.Add(puntos); pie = Texto("", 14f, Gris, letra); pie.style.marginTop = 6f; tarjeta.Add(pie);
            Kit.EnSitio("derecha", capa, "", tarjeta); Ver(tarjeta, false);
            globoSapo = Texto("", 17f, C(0x173a12), gorda); Placa(globoSapo, Lima, 12f); globoSapo.style.paddingLeft = globoSapo.style.paddingRight = 10f; globoSapo.style.paddingTop = 5f; globoSapo.style.paddingBottom = 6f; globoSapo.style.position = Position.Absolute; globoSapo.style.maxWidth = 300f; globoSapo.style.whiteSpace = WhiteSpace.Normal; capa.Add(globoSapo); Ver(globoSapo, false);
        }
        /// <summary>"quest|id|título|qué hacer|paso|pasos|marca|nombre del paso", A = EstadoQuest, N = reloj, Pos = adónde.</summary>
        public void Panel(in Evento e)
        {
            if (capa == null) Armar(); string nid = AvisosParada.Parte(e.Txt, 1), t = AvisosParada.Parte(e.Txt, 2), q = AvisosParada.Parte(e.Txt, 3), np = AvisosParada.Parte(e.Txt, 7); int h, n; int.TryParse(AvisosParada.Parte(e.Txt, 4), out h); int.TryParse(AvisosParada.Parte(e.Txt, 5), out n);
            EstadoQuest x = (EstadoQuest)Mathf.Clamp(e.A, 0, 4); bool vive = x == EstadoQuest.Ofrecida || x == EstadoQuest.Activa; if (!vive && nid != id && !abierta) return;          // el cierre de una que nunca vi
            bool nueva = !abierta || nid != id || x != est; if (nueva) golpe = 1f; if (q != txtQue || np != nombrePaso || h != hecho) golpe = Mathf.Max(golpe, 0.6f);
            id = nid; est = x; txtQue = q; nombrePaso = np; marca = vive && AvisosParada.Parte(e.Txt, 6) == "1"; donde = e.Pos.U(); reloj = e.N; abierta = true; tCierra = vive ? 0f : 6f;
            titulo.text = t; etiqueta.text = x == EstadoQuest.Ofrecida ? "NUEVA" : x == EstadoQuest.Activa ? "QUEST" : x == EstadoQuest.Lista ? "LISTA" : x == EstadoQuest.Perdida ? "PERDIDA" : "A MEDIAS";
            Color c = vive ? Ambar : x == EstadoQuest.Lista ? Verde : x == EstadoQuest.Perdida ? Rojo : Gris; tarjeta.style.borderLeftColor = c; Placa(etiqueta, c, 7f);
            paso.text = x == EstadoQuest.Ofrecida ? n + " pasos" : x == EstadoQuest.Activa ? "Paso " + Mathf.Min(h + 1, n) + " de " + n + " · " + np : x == EstadoQuest.Lista ? "¡Lista! " + n + " de " + n : x == EstadoQuest.Perdida ? "Se perdió en el paso " + Mathf.Min(h + 1, n) : "Quedó a medias: " + h + " de " + n;
            que.text = vive ? q : x == EstadoQuest.Lista ? "Lo que sacaron, sacado está" : "Lo que sacaron en el camino se queda"; Ver(que, que.text != "");
            if (h != hecho || n != total) { hecho = h; total = n; puntos.Clear(); for (int i = 0; i < n && n <= 8; i++) { VisualElement p = Caja(); p.style.width = Mathf.Clamp(262f / n - 6f, 14f, 44f); p.style.height = 11f; p.style.marginRight = 6f; Placa(p, i < h || x == EstadoQuest.Lista ? Verde : i == h && x == EstadoQuest.Activa ? Ambar : Hueco, 6f); if (i > h || x == EstadoQuest.Ofrecida) Borde(p, C(0xfdf3d6, 0.25f), 2f); puntos.Add(p); } }
            Ver(tarjeta, true); if (nueva) Kit.Suena(vive ? "mensaje" : x == EstadoQuest.Lista ? "gano" : "fallo");
        }
        public void Cuadro(float dt, IPartida p)
        {
            if (capa != null) Kit.Colgar(capa); if (!abierta || tarjeta == null) return;
            if (p == null || p.Run == null || p.Run.Fase != Fase.Run) { Limpiar(); return; }
            if (tCierra > 0f) { tCierra -= dt; Alfa(tarjeta, Mathf.Clamp01(tCierra * 1.5f)); if (tCierra <= 0f) { abierta = false; Ver(tarjeta, false); } } else Alfa(tarjeta, 1f);
            golpe = Mathf.MoveTowards(golpe, 0f, dt * 2.5f); float k = 1f + 0.06f * golpe; tarjeta.style.scale = new Scale(new Vector3(k, k, 1f)); tarjeta.style.transformOrigin = new TransformOrigin(Length.Percent(100f), Length.Percent(0f), 0f);
            if (reloj > 0f) reloj = Mathf.Max(0f, reloj - dt); if ((tPie -= dt) > 0f) return; tPie = 0.25f;
            EntidadVista mia = p.Mia; string s = ""; if (marca && mia != null) { float d = new Vector2(donde.x - mia.Pos.X, donde.z - mia.Pos.Z).magnitude; s = d < 12f ? "Estás ahí" : "A " + Kit.Metros(d); }
            if (reloj > 0f) s += (s != "" ? "  ·  " : "") + Mathf.CeilToInt(reloj) + " s"; if (est == EstadoQuest.Ofrecida && s == "") s = "Nadie está obligado"; pie.text = s; Ver(pie, s != "");
        }

        public void Hablar(string frase, float n) { if (capa == null) Armar(); if (string.IsNullOrEmpty(frase)) return; globoSapo.text = frase; tSapo = Mathf.Max(1.5f, n); }
        /// <summary>El globo sobre la cabeza del sapo, mientras hable.</summary>
        public void Globo(Camera c, Vector3 donde, bool hay, float dt)
        {
            if (globoSapo == null) return; if (tSapo > 0f) tSapo -= dt; bool ver = tSapo > 0f && hay && c != null; Vector2 q = Vector2.zero; if (ver && !Kit.APantalla(c, donde, out q)) ver = false; Ver(globoSapo, ver); if (!ver) return;
            float w = globoSapo.layout.width > 1f ? globoSapo.layout.width : 200f; globoSapo.style.left = q.x - w * 0.5f; globoSapo.style.top = q.y - 40f; Alfa(globoSapo, Mathf.Clamp01(tSapo * 3f));
        }

        // ---------- atajos ----------
        static Color C(uint rgb, float a = 1f) { return new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, a); }
        static VisualElement Caja() { return new VisualElement { pickingMode = PickingMode.Ignore }; }
        static VisualElement Fila() { VisualElement v = Caja(); v.style.flexDirection = FlexDirection.Row; v.style.alignItems = Align.Center; return v; }
        static void Placa(VisualElement v, Color c, float r) { v.style.backgroundColor = c; v.style.borderTopLeftRadius = v.style.borderTopRightRadius = v.style.borderBottomLeftRadius = v.style.borderBottomRightRadius = r; }
        static void Borde(VisualElement v, Color c, float g) { v.style.borderLeftWidth = v.style.borderRightWidth = v.style.borderTopWidth = v.style.borderBottomWidth = g; v.style.borderLeftColor = v.style.borderRightColor = v.style.borderTopColor = v.style.borderBottomColor = c; }
        static Label Texto(string s, float tam, Color c, Font f) { Label l = new Label(s) { pickingMode = PickingMode.Ignore, enableRichText = false }; l.style.fontSize = tam; l.style.color = c; l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0f; l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0f; if (f != null) l.style.unityFontDefinition = FontDefinition.FromFont(f); return l; }
        static void Ver(VisualElement v, bool si) { DisplayStyle d = si ? DisplayStyle.Flex : DisplayStyle.None; if (v.style.display != d) v.style.display = d; }
        static void Alfa(VisualElement v, float a) { v.style.opacity = Mathf.Clamp01(a); }
    }
}
