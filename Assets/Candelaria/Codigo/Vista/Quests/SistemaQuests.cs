using System;
using System.Collections.Generic;
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Cande.Vista
{
    /// <summary>
    /// Lo que se ve de las quests largas (ModuloQuests): el panel chico con la quest y el paso que toca (Efecto "quest|..."), y, para el que se fumó la Tulita, el mundo medio verde
    /// con ovnis, extraterrestres y el sapo en 3D (Efecto "tulita", "sapo|frase"). La marca de adónde ir la dibuja SistemaPlan con el Punto A = AvisosQuest.Punto.
    /// Los ovnis no son entidades: los ve solo el que fumó, así que se arman aquí, con mallas propias, alrededor de su monito. Los demás lo ven actuando raro (eso lo manda la sala).
    /// </summary>
    public sealed class SistemaQuests : Sistema
    {
        public static SistemaQuests Yo { get; private set; }

        PanelQuest panel;
        PanelQuest P { get { return panel ?? (panel = new PanelQuest()); } }
        protected override void Crear() { Yo = this; }
        public override void PartidaNueva(IPartida p) { P.Limpiar(); volado = 0f; }
        public override void PartidaCerrada() { if (panel != null) panel.Quitar(); panel = null; Botar(); }
        public override void FaseNueva(Fase f) { if (f != Fase.Run) { P.Limpiar(); volado = 0f; } }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Efecto || e.Txt == null || J.Partida == null) return; if (e.Para >= 0 && e.Para != J.Partida.MiSlot) return;
            if (AvisosQuest.Es(e, AvisosQuest.Quest)) P.Panel(e);
            else if (e.Txt == AvisosQuest.Volado) { EntidadVista mia = J.Partida.Mia; if (mia == null || e.A == mia.Id) Volar(e.N, e.Pos); }
            else if (AvisosQuest.Es(e, AvisosQuest.Sapo)) { if (volado > 0f) P.Hablar(AvisosParada.Parte(e.Txt, 1), e.N); }
        }
        public override void Cuadro(float dt) { P.Cuadro(dt, J.Partida); CuadroVolado(dt, J.Partida); }
        public override void CuadroTarde(float dt) { P.Globo(J.Camara, sapo != null ? sapo.T.position + Vector3.up * 2.6f : Vector3.zero, sapo != null && peso > 0.5f, dt); }

        // ---------- volado pal pico ----------
        sealed class Cosa { public Transform T; public Vector3 Base; public float Fase, Radio, Alto, Vel; public int Tipo; }
        GameObject raizVolado; readonly List<Cosa> cosas = new List<Cosa>(); Cosa sapo; Transform ojoI, ojoD, guata; Volume volumen; ColorAdjustments ajuste; float volado, peso, tiempo, tMueve; Vector3 centro;
        void Volar(float n, V3 donde)
        {
            if (n <= 0f) { volado = 0f; return; } bool partia = volado <= 0f; volado = n; if (!partia) return; centro = donde.U(); if (raizVolado == null) ArmarVolado(); raizVolado.SetActive(true);
            EntidadVista mia = J.Partida != null ? J.Partida.Mia : null; Vector3 yo = mia != null ? mia.Pos.U() : centro; for (int i = 0; i < cosas.Count; i++) Ubicar(cosas[i], yo, true); Kit.Suena("abrir");
        }
        /// <summary>Lo armado de una vez: tres ovnis, cuatro marcianos y el sapo, más un volumen de posproceso que pone el mundo medio verde.</summary>
        void ArmarVolado()
        {
            raizVolado = new GameObject("Volado pal pico"); UnityEngine.Object.DontDestroyOnLoad(raizVolado); Material solido = MallaOla2.Material(false, true, 1.15f), luz = MallaOla2.Material(true, false, 1.6f);
            Mesh ovni = MallaOvni(), haz = MallaHaz(), marciano = MallaMarciano();
            for (int i = 0; i < 3; i++) { Transform t = MallaOla2.Cosa("Ovni " + i, raizVolado.transform, ovni, solido).transform; MallaOla2.Cosa("Haz", t, haz, luz); cosas.Add(new Cosa { T = t, Tipo = 0, Fase = i * 2.1f, Radio = 16f + i * 7f, Alto = 13f + i * 4f, Vel = 0.22f + i * 0.07f }); }
            for (int i = 0; i < 4; i++) { Transform t = MallaOla2.Cosa("Marciano " + i, raizVolado.transform, marciano, solido).transform; cosas.Add(new Cosa { T = t, Tipo = 1, Fase = i * 1.7f, Radio = 5.5f + i * 1.3f, Alto = 0f, Vel = 1.4f + i * 0.3f }); }
            GameObject s = new GameObject("Sapo"); s.transform.SetParent(raizVolado.transform, false); MallaOla2.Cosa("Cuerpo", s.transform, MallaSapo(), solido); Mesh ojo = MallaOjo();
            ojoI = MallaOla2.Cosa("Ojo", s.transform, ojo, solido).transform; ojoI.localPosition = new Vector3(-0.4f, 1.38f, 0.56f); ojoD = MallaOla2.Cosa("Ojo", s.transform, ojo, solido).transform; ojoD.localPosition = new Vector3(0.4f, 1.38f, 0.56f);
            guata = MallaOla2.Cosa("Buche", s.transform, MallaBuche(), solido).transform; guata.localPosition = new Vector3(0f, 0.86f, 0.8f); sapo = new Cosa { T = s.transform, Tipo = 2, Radio = 6f }; cosas.Add(sapo);
            GameObject v = new GameObject("Volumen volado"); v.transform.SetParent(raizVolado.transform, false); VolumeProfile pr = ScriptableObject.CreateInstance<VolumeProfile>(); pr.name = "Volado"; ajuste = pr.Add<ColorAdjustments>(false);
            ajuste.colorFilter.Override(new Color(0.66f, 1f, 0.58f)); ajuste.saturation.Override(28f); ajuste.hueShift.Override(-12f); volumen = v.AddComponent<Volume>(); volumen.isGlobal = true; volumen.priority = 60f; volumen.weight = 0f; volumen.sharedProfile = pr;
            raizVolado.SetActive(false);
        }
        /// <summary>Dónde se pone cada cosa respecto del que fumó: los ovnis dan vueltas arriba, los marcianos lo rodean, el sapo se sienta adelante.</summary>
        void Ubicar(Cosa c, Vector3 yo, bool primera)
        {
            if (c.Tipo == 1) { float a = c.Fase + UnityEngine.Random.Range(0f, 6.28f); c.Base = Suelo(yo + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * c.Radio); }
            else if (c.Tipo == 2) { Camera cam = J.Camara; Vector3 f = cam != null ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : Vector3.forward; if (f.sqrMagnitude < 0.1f) f = Vector3.forward; c.Base = Suelo(yo + f * c.Radio + Vector3.Cross(Vector3.up, f) * 2.2f); }
            if (primera) c.T.localScale = Vector3.one * 0.01f;
        }
        Vector3 Suelo(Vector3 p) { IPartida q = J.Partida; float y = q != null && q.Mundo != null ? q.Mundo.Suelo(p.x, p.z, p.y + 2f) : p.y; return new Vector3(p.x, y, p.z); }
        void CuadroVolado(float dt, IPartida p)
        {
            tiempo += dt; bool afuera = p != null && p.Run != null && p.Run.Fase == Fase.Run && !SistemaAtmosfera.Interior; if (volado > 0f) volado = Mathf.Max(0f, volado - dt);
            float meta = volado > 0f && afuera ? 1f : 0f; peso = Mathf.MoveTowards(peso, meta, dt * (meta > peso ? 0.7f : 0.45f)); if (volumen != null) volumen.weight = peso * 0.85f;
            if (raizVolado == null) return; if (peso <= 0.001f) { if (raizVolado.activeSelf) raizVolado.SetActive(false); return; } if (!raizVolado.activeSelf) raizVolado.SetActive(true);
            EntidadVista mia = p != null ? p.Mia : null; Vector3 yo = mia != null ? mia.Pos.U() : centro; float k = Mathf.SmoothStep(0f, 1f, peso); tMueve -= dt;
            for (int i = 0; i < cosas.Count; i++)
            {
                Cosa c = cosas[i]; Transform t = c.T;
                switch (c.Tipo)
                {
                    case 0:
                        {
                            float a = c.Fase + tiempo * c.Vel, baja = Mathf.Clamp01(Mathf.Sin(tiempo * 0.35f + c.Fase * 1.3f) * 1.6f - 0.9f); Vector3 q = yo + new Vector3(Mathf.Sin(a) * c.Radio, c.Alto - baja * (c.Alto - 6f) + Mathf.Sin(tiempo * 1.7f + c.Fase) * 0.8f, Mathf.Cos(a) * c.Radio);
                            t.position = q; t.rotation = Quaternion.Euler(Mathf.Sin(tiempo * 1.3f + c.Fase) * 9f, tiempo * 70f + c.Fase * 40f, Mathf.Cos(tiempo * 1.1f + c.Fase) * 9f); t.localScale = Vector3.one * (1.6f * k); Transform h = t.childCount > 0 ? t.GetChild(0) : null;
                            if (h != null) { h.localScale = new Vector3(1f, Mathf.Max(0.01f, baja), 1f); h.gameObject.SetActive(baja > 0.05f); } break;
                        }
                    case 1:
                        {
                            if (mia != null && Vector2.Distance(new Vector2(c.Base.x, c.Base.z), new Vector2(yo.x, yo.z)) < 2.4f || Vector2.Distance(new Vector2(c.Base.x, c.Base.z), new Vector2(yo.x, yo.z)) > c.Radio + 14f || tMueve <= 0f && UnityEngine.Random.value < 0.004f) Ubicar(c, yo, false);       // si te acercas, se teletransportan
                            Vector3 q = c.Base + Vector3.up * Mathf.Abs(Mathf.Sin(tiempo * c.Vel * 2.2f + c.Fase)) * 0.35f; t.position = q; Vector3 m = yo - q; m.y = 0f; if (m.sqrMagnitude > 0.01f) t.rotation = Quaternion.LookRotation(m.normalized) * Quaternion.Euler(0f, 0f, Mathf.Sin(tiempo * 3f + c.Fase) * 10f); t.localScale = Vector3.one * k; break;
                        }
                    case 2:
                        {
                            if (Vector2.Distance(new Vector2(c.Base.x, c.Base.z), new Vector2(yo.x, yo.z)) > 16f) Ubicar(c, yo, false); Vector3 m = yo - c.Base; m.y = 0f; t.position = c.Base; if (m.sqrMagnitude > 0.01f) t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(m.normalized), dt * 2f);
                            float pestanea = Mathf.Repeat(tiempo, 3.7f) < 0.14f ? 0.15f : 1f, buche = 1f + 0.35f * Mathf.Max(0f, Mathf.Sin(tiempo * 5f)) * (P.Hablando ? 1.6f : 0.6f); ojoI.localScale = ojoD.localScale = new Vector3(1f, pestanea, 1f); guata.localScale = new Vector3(buche, buche, buche); t.localScale = Vector3.one * (1.25f * k); break;
                        }
                }
            }
            if (tMueve <= 0f) tMueve = 1f;
        }
        void Botar() { if (raizVolado != null) UnityEngine.Object.Destroy(raizVolado); raizVolado = null; cosas.Clear(); sapo = null; volumen = null; ajuste = null; volado = peso = 0f; }

        // ---------- mallas ----------
        static Color32 K(uint c) { return new Color32((byte)(c >> 16 & 255), (byte)(c >> 8 & 255), (byte)(c & 255), 255); }
        /// <summary>Elipsoide con color por vértice.</summary>
        static void Bola(MallaOla2 m, Vector3 c, Vector3 r, Color32 col, int n = 14, float desde = 0f, float hasta = 1f)
        {
            int f = Mathf.Max(3, n / 2), a0 = -1;
            for (int j = 0; j <= f; j++) { float v = Mathf.Lerp(desde, hasta, j / (float)f) * Mathf.PI, y = -Mathf.Cos(v), s = Mathf.Sin(v); for (int i = 0; i <= n; i++) { float u = i * Mathf.PI * 2f / n; Vector3 d = new Vector3(Mathf.Sin(u) * s, y, Mathf.Cos(u) * s); int k = m.Punto(c + Vector3.Scale(d, r), new Vector3(d.x / r.x, d.y / r.y, d.z / r.z).normalized, col); if (a0 < 0) a0 = k; } }
            for (int j = 0; j < f; j++) for (int i = 0; i < n; i++) { int a = a0 + j * (n + 1) + i, b = a + n + 1; m.Tri(a, a + 1, b); m.Tri(a + 1, b + 1, b); }          // como MallaOla2.Cuadro: Cruz(b - a, c - a) apunta hacia afuera
        }
        /// <summary>Platillo: disco gris, cúpula verde que brilla y luces en el borde.</summary>
        static Mesh MallaOvni()
        {
            MallaOla2 m = new MallaOla2(); Bola(m, Vector3.zero, new Vector3(2.2f, 0.42f, 2.2f), K(0xB9C2CC), 22); Bola(m, new Vector3(0f, 0.2f, 0f), new Vector3(0.95f, 0.8f, 0.95f), K(0x8CFFA0), 16, 0.5f, 1f); Bola(m, new Vector3(0f, -0.35f, 0f), new Vector3(0.9f, 0.18f, 0.9f), K(0x5A6470), 14);
            for (int i = 0; i < 10; i++) { float a = i * Mathf.PI * 2f / 10f; Bola(m, new Vector3(Mathf.Sin(a) * 2.05f, 0.02f, Mathf.Cos(a) * 2.05f), Vector3.one * 0.16f, K(i % 2 == 0 ? 0xFDB43Au : 0x7FFFA0u), 8); }
            return m.Hacer("Ovni");
        }
        /// <summary>El rayo que baja del ovni: un cono de luz que se suma.</summary>
        static Mesh MallaHaz()
        {
            MallaOla2 m = new MallaOla2(); const int n = 18; Color32 arriba = new Color32(160, 255, 170, 120), abajo = new Color32(160, 255, 170, 20); float r0 = 0.7f, r1 = 2.6f, h = 12f;
            for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n, b = (i + 1) * Mathf.PI * 2f / n; Vector3 p0 = new Vector3(Mathf.Sin(a) * r0, -0.3f, Mathf.Cos(a) * r0), p1 = new Vector3(Mathf.Sin(b) * r0, -0.3f, Mathf.Cos(b) * r0), q0 = new Vector3(Mathf.Sin(a) * r1, -h, Mathf.Cos(a) * r1), q1 = new Vector3(Mathf.Sin(b) * r1, -h, Mathf.Cos(b) * r1); m.Cuadro(p0, p1, q1, q0, arriba, arriba, abajo, abajo); m.Cuadro(p0, q0, q1, p1, arriba, abajo, abajo, arriba); }
            return m.Hacer("Haz");
        }
        /// <summary>Marciano chico y verde: cabezón, ojos negros enormes y antenas.</summary>
        static Mesh MallaMarciano()
        {
            MallaOla2 m = new MallaOla2(); Color32 piel = K(0x7FE08A), oscuro = K(0x3E9A4E), negro = K(0x101410), blanco = K(0xF4FFF0);
            Bola(m, new Vector3(0f, 0.42f, 0f), new Vector3(0.22f, 0.34f, 0.2f), piel, 12); Bola(m, new Vector3(0f, 0.98f, 0f), new Vector3(0.36f, 0.3f, 0.32f), piel, 16);
            foreach (float s in new[] { -1f, 1f })
            {
                Bola(m, new Vector3(s * 0.15f, 0.99f, 0.25f), new Vector3(0.12f, 0.15f, 0.07f), negro, 10); Bola(m, new Vector3(s * 0.12f, 1.04f, 0.31f), Vector3.one * 0.03f, blanco, 6);
                Bola(m, new Vector3(s * 0.27f, 0.5f, 0.02f), new Vector3(0.06f, 0.2f, 0.06f), oscuro, 8); Bola(m, new Vector3(s * 0.1f, 0.06f, 0.02f), new Vector3(0.08f, 0.1f, 0.1f), oscuro, 8);
                m.Caja(new Vector3(s * 0.14f, 1.36f, 0f), new Vector3(0.03f, 0.22f, 0.03f), oscuro); Bola(m, new Vector3(s * 0.14f, 1.5f, 0f), Vector3.one * 0.07f, K(0xFDB43A), 8);
            }
            return m.Hacer("Marciano");
        }
        /// <summary>El sapo: gordo, sentado, verde con la guata clara y una boca de oreja a oreja.</summary>
        static Mesh MallaSapo()
        {
            MallaOla2 m = new MallaOla2(); Color32 verde = K(0x5FAE4A), claro = K(0xD8E8A0), oscuro = K(0x2F6A2A);
            Bola(m, new Vector3(0f, 0.75f, 0f), new Vector3(1f, 0.78f, 0.9f), verde, 20); Bola(m, new Vector3(0f, 0.62f, 0.28f), new Vector3(0.82f, 0.6f, 0.7f), claro, 16); Bola(m, new Vector3(0f, 1.0f, 0.66f), new Vector3(0.7f, 0.05f, 0.3f), oscuro, 14);
            foreach (float s in new[] { -1f, 1f }) { Bola(m, new Vector3(s * 0.85f, 0.25f, 0.35f), new Vector3(0.38f, 0.22f, 0.5f), verde, 12); Bola(m, new Vector3(s * 0.55f, 0.2f, 0.7f), new Vector3(0.22f, 0.16f, 0.26f), verde, 10); Bola(m, new Vector3(s * 0.4f, 1.3f, 0.3f), new Vector3(0.3f, 0.3f, 0.3f), verde, 12); }
            return m.Hacer("Sapo");
        }
        static Mesh MallaOjo() { MallaOla2 m = new MallaOla2(); Bola(m, Vector3.zero, new Vector3(0.2f, 0.2f, 0.12f), K(0xFFFFFF), 12); Bola(m, new Vector3(0f, 0f, 0.1f), new Vector3(0.1f, 0.12f, 0.05f), K(0x101410), 10); return m.Hacer("Ojo del sapo"); }
        static Mesh MallaBuche() { MallaOla2 m = new MallaOla2(); Bola(m, Vector3.zero, new Vector3(0.34f, 0.28f, 0.2f), K(0xE8F0B0), 12); return m.Hacer("Buche"); }

    }
}
