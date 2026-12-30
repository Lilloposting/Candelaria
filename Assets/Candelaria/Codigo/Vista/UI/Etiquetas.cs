using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Nombres y globos de texto sobre las cabezas. Reusa los elementos: nada se crea mientras se juega.</summary>
    public sealed class Etiquetas : Pantalla
    {
        sealed class Nombre { public VisualElement Raiz; public Label T; public Lienzo V; public float Vida = 1f; public int Id, Uso; public string Txt = ""; }
        sealed class Globo { public VisualElement Raiz, Cuerpo; public Label T; public Lienzo Cola; public int Id; public float Queda, Edad, Dura; public Vector3 Pos; public bool Vivo, Grita; }
        const int MaxNombres = 14, MaxGlobos = 10; const float RangoNombre = 34f, RangoGlobo = 45f;
        readonly List<Nombre> nombres = new List<Nombre>(); readonly List<Globo> globos = new List<Globo>(); int uso;

        protected override void Armar()
        {
            for (int i = 0; i < MaxNombres; i++) { Nombre n = new Nombre(); n.T = Ui.Texto("", "et-t tt"); n.V = new Lienzo((t, w, h) => { t.RectRedondo(0f, 0f, w, h, h * 0.5f, new Tinta(14, 12, 18, 190)); if (n.Vida > 0.01f) t.RectRedondo(1f, 1f, Mathf.Max(h - 2f, (w - 2f) * n.Vida), h - 2f, h * 0.5f, n.Vida < 0.35f ? new Tinta(242, 97, 76) : new Tinta(126, 208, 127)); }, "et-v"); n.Raiz = Ui.Movil(Ui.Caja("et", Ui.Caja("et-c", n.T, n.V))); Ui.Ver(n.Raiz, false); Raiz.Add(n.Raiz); nombres.Add(n); }
            for (int i = 0; i < MaxGlobos; i++) { Globo g = new Globo(); g.T = Ui.Texto("", "gl-t"); g.Cola = new Lienzo((t, w, h) => t.Convexo(new Tinta(253, 246, 226), w * 0.5f - 9f, -1f, w * 0.5f + 9f, -1f, w * 0.5f - 2f, h - 1f), "gl-cola"); g.Cuerpo = Ui.Caja("gl", g.T); g.Raiz = Ui.Movil(Ui.Caja("gl-c", Ui.Caja("gl-in", g.Cuerpo, g.Cola))); Ui.Ver(g.Raiz, false); Raiz.Add(g.Raiz); globos.Add(g); }
        }
        protected override void AlCerrar() { foreach (Globo g in globos) { g.Vivo = false; Ui.Ver(g.Raiz, false); } foreach (Nombre n in nombres) { n.Id = 0; Ui.Ver(n.Raiz, false); } }

        /// <summary>Pone una frase sobre una entidad. La usa el evento Decir; también se puede llamar desde afuera.</summary>
        public void Decir(int id, string frase, V3 pos)
        {
            if (string.IsNullOrEmpty(frase)) return; Globo g = null; foreach (Globo x in globos) if (x.Vivo && x.Id == id) g = x; if (g == null) foreach (Globo x in globos) if (!x.Vivo) { g = x; break; } if (g == null) { g = globos[0]; foreach (Globo x in globos) if (x.Queda < g.Queda) g = x; }
            g.Vivo = true; g.Id = id; g.Edad = 0f; g.Pos = pos.U(); g.Dura = g.Queda = 2.1f + Mathf.Min(4f, frase.Length * 0.055f); g.Grita = frase.Length < 40 && (frase.IndexOf('!') >= 0 || frase == frase.ToUpperInvariant() && frase.Length > 3); g.T.text = frase; Ui.Clase(g.Cuerpo, "gl-grito", g.Grita); Ui.Clase(g.Cuerpo, "gl-corto", frase.Length < 16); g.Raiz.BringToFront();
        }
        public override void AlEvento(in Evento e) { if (!Abierta) return; if (e.Tipo == TipoEvento.Decir) Decir(e.A, e.Txt, e.Pos); else if (e.Tipo == TipoEvento.Chat) { JugadorRun j = U.Jugador(e.A); if (j != null && j.MonitoId != 0) { EntidadVista v = U.P.Buscar(j.MonitoId); if (v != null) Decir(j.MonitoId, e.Txt, v.Pos); } } }

        /// <summary>Se llama después de mover cámara y cuerpos.</summary>
        internal void Ubicar(float dt)
        {
            if (U.P == null) return; uso++; EntidadVista mia = U.P.Mia; V3 yo = mia != null ? mia.Pos : new V3(0, 0, 0); IList<EntidadVista> l = U.P.Entidades; int n = 0;
            if (l != null) for (int i = 0; i < l.Count && n < MaxNombres; i++)
            {
                EntidadVista e = l[i]; if (e == null || e.EsMia || e.Es(Marca.Invisible)) continue; bool amigo = e.Clase == Clase.Monito; if (!amigo && (e.Clase != Clase.Npc || !e.Es(Marca.Marcada) && !e.Es(Marca.Persiguiendo))) continue; if (e.Pose == Estado.Adentro || e.Pose == Estado.Muerto && !e.Es(Marca.Fantasma)) continue;
                float d = V3.Dist(e.Pos, yo); if (d > (amigo ? RangoNombre : 20f)) continue; Vector2 p; if (!U.APantalla(U.Cabeza(e.Id, e.Pos), out p) || p.x < -60f || p.x > U.Ancho + 60f || p.y < -40f || p.y > U.Alto + 20f) continue;
                Nombre q = null; for (int k = 0; k < nombres.Count; k++) if (nombres[k].Id == e.Id) { q = nombres[k]; break; } if (q == null) for (int k = 0; k < nombres.Count; k++) if (nombres[k].Uso < uso - 1 || nombres[k].Id == 0) { q = nombres[k]; q.Id = e.Id; q.Txt = ""; q.Vida = -1f; break; } if (q == null) continue;
                q.Uso = uso; n++; string s = Titulo(e, amigo); if (!ReferenceEquals(q.Txt, s)) { q.Txt = s; Ui.Poner(q.T, s); Ui.Clase(q.T, "et-mala", !amigo); Ui.Clase(q.T, "et-solo", amigo && e.Slot < 0); } bool vida = e.Vida01 < 0.985f; Ui.Ver(q.V, vida); if (vida && Mathf.Abs(q.Vida - e.Vida01) > 0.01f) { q.Vida = e.Vida01; q.V.Repintar(); }
                Ui.Ver(q.Raiz, true); float a = Mathf.Clamp01((RangoNombre - d) / 9f) * (e.Es(Marca.Fantasma) ? 0.55f : 1f), esc = Mathf.Lerp(1.05f, 0.72f, d / RangoNombre); Ui.Alfa(q.Raiz, a); Ui.Mover(q.Raiz, p.x, p.y); Ui.Escala(q.Raiz, esc);
            }
            for (int k = 0; k < nombres.Count; k++) if (nombres[k].Id != 0 && nombres[k].Uso != uso) { Ui.Ver(nombres[k].Raiz, false); nombres[k].Id = 0; }
            foreach (Globo g in globos)
            {
                if (!g.Vivo) continue; g.Queda -= dt; g.Edad += dt; if (g.Queda <= 0f) { g.Vivo = false; Ui.Ver(g.Raiz, false); continue; }
                EntidadVista e = U.P.Buscar(g.Id); Vector3 m; if (e != null) { g.Pos = e.Pos.U(); m = U.Cabeza(e.Id, e.Pos); } else m = g.Pos + new Vector3(0f, 2.1f, 0f); float d = Vector3.Distance(g.Pos, yo.U()); Vector2 p; bool ve = U.APantalla(m, out p) && d < RangoGlobo; bool propio = e != null && e.EsMia; Ui.Ver(g.Raiz, ve); if (!ve) continue;
                float esc = Mathf.Lerp(1f, 0.62f, Mathf.Clamp01((d - 6f) / 34f)) * Rebote(g.Edad), ab = propio ? 8f : 30f * Mathf.Lerp(1f, 0.7f, d / RangoNombre), x = Mathf.Clamp(p.x, 170f, U.Ancho - 170f), y = Mathf.Clamp(p.y - ab, 120f, U.Alto - 60f); if (g.Grita) { x += Mathf.Sin(g.Edad * 47f) * 2.4f * Mathf.Clamp01(1f - g.Edad); y += Mathf.Cos(g.Edad * 53f) * 2f * Mathf.Clamp01(1f - g.Edad); }
                Ui.Mover(g.Raiz, x, y); Ui.Escala(g.Raiz, esc); Ui.Alfa(g.Raiz, Mathf.Clamp01(g.Queda * 4f));
            }
        }
        static float Rebote(float t) { if (t > 0.35f) return 1f; float k = t / 0.35f; return 1f + Mathf.Sin(k * Mathf.PI * 1.5f - Mathf.PI * 0.5f) * (1f - k) * 0.9f + (k - 1f) * 0.05f; }
        string Titulo(EntidadVista e, bool amigo)
        {
            if (!amigo) { FichaNpc f = U.NpcDe(e.Modelo); return f != null ? f.Nombre : ""; } FichaJugable a = U.FichaDe(e.Modelo); string n = a != null ? a.Nombre : ""; if (e.Slot < 0) return n; JugadorRun j = U.Jugador(e.Slot); return j != null && j.Nombre != "" ? j.Nombre : n;
        }
    }
}
