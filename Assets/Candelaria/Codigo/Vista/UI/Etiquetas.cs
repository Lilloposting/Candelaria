using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Nombres y globos de texto sobre las cabezas. Reusa los elementos: nada se crea mientras se juega.</summary>
    public sealed class Etiquetas : Pantalla
    {
        sealed class Nombre { public VisualElement Raiz; public Label T; public Lienzo V; public float Vida = 1f, Dist, X, Y, Esc, Alfa, Sube, Ve; public int Id, Uso; public string Txt = ""; public bool Vidita, Puesto; }
        sealed class Globo { public VisualElement Raiz, Cuerpo; public Label T; public Lienzo Cola; public int Id; public float Queda, Edad, Dura; public Vector3 Pos; public bool Vivo, Grita; public float Dist, X, Y, Esc, Ancho, Alto, Sube, Ve; public bool EnVista; }
        const int MaxNombres = 14, MaxGlobos = 10; const float RangoNombre = 34f, RangoGlobo = 45f;
        readonly List<Nombre> nombres = new List<Nombre>(); readonly List<Globo> globos = new List<Globo>(); int uso;
        /// <summary>Apodos que la sala le puso a alguien por esta noche (Efecto "apodo:texto", A = entidad, se repite cada 5 s): van en vez del nombre, también sobre la cabeza propia.</summary>
        readonly Dictionary<int, string> apodos = new Dictionary<int, string>(); readonly Dictionary<int, float> apodosHasta = new Dictionary<int, float>();

        protected override void Armar()
        {
            for (int i = 0; i < MaxNombres; i++) { Nombre n = new Nombre(); n.T = Ui.Texto("", "et-t tt"); n.V = new Lienzo((t, w, h) => { t.RectRedondo(0f, 0f, w, h, h * 0.5f, new Tinta(14, 12, 18, 190)); if (n.Vida > 0.01f) t.RectRedondo(1f, 1f, Mathf.Max(h - 2f, (w - 2f) * n.Vida), h - 2f, h * 0.5f, n.Vida < 0.35f ? new Tinta(242, 97, 76) : new Tinta(126, 208, 127)); }, "et-v"); n.Raiz = Ui.Movil(Ui.Caja("et", Ui.Caja("et-c", n.T, n.V))); Ui.Ver(n.Raiz, false); Raiz.Add(n.Raiz); nombres.Add(n); }
            for (int i = 0; i < MaxGlobos; i++) { Globo g = new Globo(); g.T = Ui.Texto("", "gl-t"); g.Cola = new Lienzo((t, w, h) => t.Convexo(new Tinta(253, 246, 226), w * 0.5f - 9f, -1f, w * 0.5f + 9f, -1f, w * 0.5f - 2f, h - 1f), "gl-cola"); g.Cuerpo = Ui.Caja("gl", g.T); g.Raiz = Ui.Movil(Ui.Caja("gl-c", Ui.Caja("gl-in", g.Cuerpo, g.Cola))); Ui.Ver(g.Raiz, false); Raiz.Add(g.Raiz); globos.Add(g); }
        }
        protected override void AlCerrar() { apodos.Clear(); apodosHasta.Clear(); foreach (Globo g in globos) { g.Vivo = false; Ui.Ver(g.Raiz, false); } foreach (Nombre n in nombres) { n.Id = 0; Ui.Ver(n.Raiz, false); } }

        /// <summary>Pone una frase sobre una entidad. La usa el evento Decir; también se puede llamar desde afuera.</summary>
        public void Decir(int id, string frase, V3 pos)
        {
            if (string.IsNullOrEmpty(frase)) return; Globo g = null; foreach (Globo x in globos) if (x.Vivo && x.Id == id) g = x; if (g == null) foreach (Globo x in globos) if (!x.Vivo) { g = x; break; } if (g == null) { g = globos[0]; foreach (Globo x in globos) if (x.Queda < g.Queda) g = x; }
            g.Vivo = true; g.Id = id; g.Edad = 0f; g.Pos = pos.U(); g.Dura = g.Queda = 2.1f + Mathf.Min(4f, frase.Length * 0.055f); g.Grita = frase.Length < 40 && (frase.IndexOf('!') >= 0 || frase == frase.ToUpperInvariant() && frase.Length > 3); g.T.text = frase; Ui.Clase(g.Cuerpo, "gl-grito", g.Grita); Ui.Clase(g.Cuerpo, "gl-corto", frase.Length < 16); g.Raiz.BringToFront();
        }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Efecto && e.Txt != null && e.Txt.StartsWith("apodo:", System.StringComparison.Ordinal)) { if (e.N > 0f && e.Txt.Length > 6) { apodos[e.A] = e.Txt.Substring(6); apodosHasta[e.A] = Time.time + 12f; } else { apodos.Remove(e.A); apodosHasta.Remove(e.A); } return; }
            if (e.Tipo == TipoEvento.Fase && (Fase)(int)e.N != Fase.Run) { apodos.Clear(); apodosHasta.Clear(); }
            Hablar(e);
        }
        void Hablar(in Evento e) { if (!Abierta) return; if (e.Tipo == TipoEvento.Decir) Decir(e.A, e.Txt, e.Pos); else if (e.Tipo == TipoEvento.Chat) { JugadorRun j = U.Jugador(e.A); if (j != null && j.MonitoId != 0) { EntidadVista v = U.P.Buscar(j.MonitoId); if (v != null) Decir(j.MonitoId, e.Txt, v.Pos); } } }

        /// <summary>Se llama después de mover cámara y cuerpos.</summary>
        internal void Ubicar(float dt)
        {
            if (U.P == null) return; uso++; EntidadVista mia = U.P.Mia; V3 yo = mia != null ? mia.Pos : new V3(0, 0, 0); IList<EntidadVista> l = U.P.Entidades; int n = 0;
            if (l != null) for (int i = 0; i < l.Count && n < MaxNombres; i++)
            {
                EntidadVista e = l[i]; if (e == null || e.EsMia && !Apodado(e.Id) || e.Es(Marca.Invisible)) continue; bool amigo = e.Clase == Clase.Monito; if (!amigo && (e.Clase != Clase.Npc || !e.Es(Marca.Marcada) && !e.Es(Marca.Persiguiendo))) continue; if (e.Pose == Estado.Adentro || e.Pose == Estado.Muerto && !e.Es(Marca.Fantasma)) continue;
                float d = V3.Dist(e.Pos, yo); if (d > (amigo ? RangoNombre : 20f)) continue; Vector2 p; if (!U.APantalla(U.Cabeza(e.Id, e.Pos), out p) || p.x < -60f || p.x > U.Ancho + 60f || p.y < -40f || p.y > U.Alto + 20f) continue;
                Nombre q = null; for (int k = 0; k < nombres.Count; k++) if (nombres[k].Id == e.Id) { q = nombres[k]; break; } if (q == null) for (int k = 0; k < nombres.Count; k++) if (nombres[k].Uso < uso - 1 || nombres[k].Id == 0) { q = nombres[k]; q.Id = e.Id; q.Txt = ""; q.Vida = -1f; break; } if (q == null) continue;
                q.Uso = uso; n++; string s = Titulo(e, amigo); if (!ReferenceEquals(q.Txt, s)) { q.Txt = s; Ui.Poner(q.T, s); Ui.Clase(q.T, "et-mala", !amigo); Ui.Clase(q.T, "et-solo", amigo && e.Slot < 0); } bool vida = e.Vida01 < 0.985f; Ui.Ver(q.V, vida); if (vida && Mathf.Abs(q.Vida - e.Vida01) > 0.01f) { q.Vida = e.Vida01; q.V.Repintar(); }
                q.Dist = d; q.Vidita = vida; q.X = p.x; q.Y = p.y; q.Alfa = Mathf.Clamp01((RangoNombre - d) / 9f) * (e.Es(Marca.Fantasma) ? 0.55f : 1f); q.Esc = Mathf.Lerp(1.05f, 0.72f, d / RangoNombre);
            }
            for (int k = 0; k < nombres.Count; k++) if (nombres[k].Id != 0 && nombres[k].Uso != uso) { Ui.Ver(nombres[k].Raiz, false); nombres[k].Id = 0; nombres[k].Sube = nombres[k].Ve = 0f; nombres[k].Puesto = false; }
            // lo que ya está ocupado: las letras grandes del medio si estoy en el suelo
            int modo = U.Caido.Modo; nr = 0; if (modo == 0) Ocupar(U.Ancho * 0.5f - 330f, U.Alto * 0.5f - 175f, U.Ancho * 0.5f + 330f, U.Alto * 0.5f + 130f); bool nada = modo == 1;
            // los nombres, del más cercano al más lejano; el que ya estaba puesto tiene preferencia para que no se turnen
            fila.Clear(); for (int k = 0; k < nombres.Count; k++) if (nombres[k].Id != 0) { int i = fila.Count; Nombre q = nombres[k]; fila.Add(q); while (i > 0 && Peso(fila[i - 1]) > Peso(q)) { fila[i] = fila[i - 1]; i--; } fila[i] = q; }
            for (int k = 0; k < fila.Count; k++)
            {
                Nombre q = fila[k]; float an = Mathf.Max(q.Vidita ? 70f : 0f, 12f + q.Txt.Length * 9.6f) * q.Esc * 0.5f, al = (q.Vidita ? 33f : 25f) * q.Esc, s = 0f; bool cabe = !nada; for (int v = 0; cabe; v++) { if (!Choca(q.X - an, q.Y - s - al, q.X + an, q.Y - s)) break; if (v == 2) cabe = false; else s += 24f * q.Esc; }
                if (cabe) Ocupar(q.X - an, q.Y - s - al, q.X + an, q.Y - s); if (!q.Puesto && q.Ve <= 0f) q.Sube = s; q.Puesto = cabe; q.Sube = Mate.Amort(q.Sube, cabe ? s : q.Sube, 12f, dt); q.Ve = Mathf.MoveTowards(q.Ve, cabe ? 1f : 0f, dt * 7f); Ui.Ver(q.Raiz, q.Ve > 0f); if (q.Ve <= 0f) continue; Ui.Alfa(q.Raiz, q.Alfa * q.Ve); Ui.Mover(q.Raiz, q.X, q.Y - q.Sube); Ui.Escala(q.Raiz, q.Esc);
            }
            hablan.Clear(); foreach (Globo g in globos)
            {
                if (!g.Vivo) continue; g.Queda -= dt; g.Edad += dt; if (g.Queda <= 0f) { g.Vivo = false; Ui.Ver(g.Raiz, false); continue; }
                EntidadVista e = U.P.Buscar(g.Id); Vector3 m; if (e != null) { g.Pos = e.Pos.U(); m = U.Cabeza(e.Id, e.Pos); } else m = g.Pos + new Vector3(0f, 2.1f, 0f); float d = Vector3.Distance(g.Pos, yo.U()); Vector2 p; g.EnVista = U.APantalla(m, out p) && d < RangoGlobo && !nada; if (!g.EnVista) { Ui.Ver(g.Raiz, false); g.Ve = 0f; continue; }
                bool propio = e != null && e.EsMia; float esc = Mathf.Lerp(1f, 0.62f, Mathf.Clamp01((d - 6f) / 34f)), letra = g.Grita ? 11.6f : 9.4f, largo = g.T.text.Length * letra; int filas = Mathf.Max(1, Mathf.CeilToInt(largo / 270f)); g.Dist = d; g.Esc = esc; g.Ancho = (Mathf.Min(largo, 284f) + 36f) * esc; g.Alto = (filas * (g.Grita ? 27f : 23f) + 32f) * esc; g.X = Mathf.Clamp(p.x, 170f, U.Ancho - 170f); g.Y = Mathf.Clamp(p.y - (propio ? 8f : 30f * Mathf.Lerp(1f, 0.7f, d / RangoNombre)), 120f, U.Alto - 60f);
                int i = hablan.Count; hablan.Add(g); while (i > 0 && hablan[i - 1].Dist > g.Dist) { hablan[i] = hablan[i - 1]; i--; } hablan[i] = g;
            }
            // los globos suben justo lo que haga falta para no tapar lo que ya está; si no caben ni así, calla el más lejano
            for (int k = 0; k < hablan.Count; k++)
            {
                Globo g = hablan[k]; float s = 0f; bool cabe = true; for (int v = 0; ; v++) { float techo = Techo(g.X - g.Ancho * 0.5f, g.Y - s - g.Alto, g.X + g.Ancho * 0.5f, g.Y - s); if (techo > 1e8f) break; if (v == 5 || techo - g.Alto < 60f) { cabe = false; break; } s = g.Y - techo + 3f; }
                if (cabe) Ocupar(g.X - g.Ancho * 0.5f, g.Y - s - g.Alto, g.X + g.Ancho * 0.5f, g.Y - s); if (g.Edad < 0.05f || g.Ve <= 0f) g.Sube = s; g.Sube = Mate.Amort(g.Sube, cabe ? s : g.Sube, 12f, dt); g.Ve = g.Edad < 0.05f ? cabe ? 1f : 0f : Mathf.MoveTowards(g.Ve, cabe ? 1f : 0f, dt * 7f); Ui.Ver(g.Raiz, g.Ve > 0f); if (g.Ve <= 0f) continue;
                float x = g.X, y = g.Y - g.Sube; if (g.Grita) { x += Mathf.Sin(g.Edad * 47f) * 2.4f * Mathf.Clamp01(1f - g.Edad); y += Mathf.Cos(g.Edad * 53f) * 2f * Mathf.Clamp01(1f - g.Edad); } Ui.Mover(g.Raiz, x, y); Ui.Escala(g.Raiz, g.Esc * Rebote(g.Edad)); Ui.Alfa(g.Raiz, Mathf.Clamp01(g.Queda * 4f) * g.Ve);
            }
        }
        readonly List<Nombre> fila = new List<Nombre>(); readonly List<Globo> hablan = new List<Globo>(); readonly float[] rect = new float[4 * 32]; int nr;
        static float Peso(Nombre n) { return n.Dist - (n.Puesto ? 0.8f : 0f); }
        void Ocupar(float x0, float y0, float x1, float y1) { if (nr >= 32) return; int k = nr++ * 4; rect[k] = x0; rect[k + 1] = y0; rect[k + 2] = x1; rect[k + 3] = y1; }
        bool Choca(float x0, float y0, float x1, float y1) { return Techo(x0, y0, x1, y1) < 1e8f; }
        /// <summary>Borde de arriba de lo más alto que tapa ese rectángulo; 1e9 si está libre.</summary>
        float Techo(float x0, float y0, float x1, float y1) { float r = 1e9f; for (int i = 0; i < nr; i++) { int k = i * 4; if (x0 < rect[k + 2] && x1 > rect[k] && y0 < rect[k + 3] && y1 > rect[k + 1] && rect[k + 1] < r) r = rect[k + 1]; } return r; }
        static float Rebote(float t) { if (t > 0.35f) return 1f; float k = t / 0.35f; return 1f + Mathf.Sin(k * Mathf.PI * 1.5f - Mathf.PI * 0.5f) * (1f - k) * 0.9f + (k - 1f) * 0.05f; }
        bool Apodado(int id) { float h; if (!apodosHasta.TryGetValue(id, out h)) return false; if (h > Time.time) return true; apodos.Remove(id); apodosHasta.Remove(id); return false; }
        string Titulo(EntidadVista e, bool amigo)
        {
            string apodo; if (amigo && Apodado(e.Id) && apodos.TryGetValue(e.Id, out apodo)) return apodo;
            if (!amigo) { FichaNpc f = U.NpcDe(e.Modelo); return f != null ? f.Nombre : ""; } FichaJugable a = U.FichaDe(e.Modelo); string n = a != null ? a.Nombre : ""; if (e.Slot < 0) return n; JugadorRun j = U.Jugador(e.Slot); return j != null && j.Nombre != "" ? j.Nombre : n;
        }
    }
}
