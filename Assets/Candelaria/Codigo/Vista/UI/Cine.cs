using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Fundidos y escenas cortas a pantalla completa: noche, skip, intro y final. Siempre está abierta; cuando no hay nada, no dibuja.</summary>
    public sealed class Cine : Pantalla
    {
        VisualElement negro, caja; Label grande, chico, vhs; Lienzo dibujo; float t, dura, alfa, meta, hora0; string clave = ""; bool activo;
        protected override void Armar()
        {
            negro = Ui.Caja("negro"); dibujo = new Lienzo(Pintar, "cine-d"); grande = Ui.Texto("", "cine-g tt"); chico = Ui.Texto("", "cine-c"); vhs = Ui.Texto("", "cine-v tt"); caja = Ui.Caja("capa centro", dibujo, grande, chico); Raiz.Add(negro); Raiz.Add(caja); Raiz.Add(vhs); Ui.Ver(negro, false); Ui.Ver(caja, false); Ui.Ver(vhs, false);
        }
        /// <summary>Funde a negro un rato y vuelve. La puede usar cualquier sistema.</summary>
        public void Fundir(float segundos) { Partir("", Mathf.Max(0.6f, segundos), "", ""); }
        void Partir(string k, float s, string g, string c) { clave = k; dura = s; t = 0f; activo = true; meta = 1f; grande.text = g; chico.text = c; hora0 = U.Run != null ? U.Run.Hora : Reglas.HoraInicio; Ui.Ver(negro, true); Ui.Ver(caja, g != "" || c != ""); Ui.Ver(vhs, k == "skip"); Ui.Ver(dibujo, k == "noche" || k == "skip"); }
        public void Limpiar() { activo = false; alfa = meta = 0f; Ui.Ver(negro, false); Ui.Ver(caja, false); Ui.Ver(vhs, false); }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Fase) { Fase f = (Fase)(int)e.N; if (f != Fase.Run) Fundir(0.7f); return; } if (e.Tipo != TipoEvento.Cine) return; float s = e.N > 0.3f ? Mathf.Min(e.N, 12f) : 0f; string[] p = Textos.Partes(e.Txt, 3);
            switch (p[0])
            {
                case "noche": Partir("noche", s > 0f ? s : 5f, p[1] != "" ? p[1] : "Te quedaste a dormir", p[2] != "" ? p[2] : "Nadie va a preguntar"); break;
                case "skip": Partir("skip", s > 0f ? s : 2.4f, p[1] != "" ? p[1] : "SKIP CUTSCENE", p[2] != "" ? p[2] : "¿Dónde estoy?"); break;
                case "final": case "intro": break;
                default: Partir("", s > 0f ? s : 1.6f, p[1], p[2]); break;
            }
        }
        public override void Cuadro(float dt)
        {
            if (!activo && alfa <= 0f) return; t += dt; if (activo && t > dura) { activo = false; meta = 0f; Ui.Ver(caja, false); Ui.Ver(vhs, false); }
            alfa = Mathf.MoveTowards(alfa, meta, dt * (meta > alfa ? clave == "skip" ? 14f : 3.4f : 1.7f)); Ui.Alfa(negro, alfa); if (alfa <= 0f) { Ui.Ver(negro, false); return; } if (!activo) return; float a = Mathf.Clamp01(Mathf.Min((t - 0.35f) * 3f, (dura - t) * 3f)); Ui.Alfa(caja, a);
            if (clave != "") dibujo.Repintar(); if (clave == "skip") { vhs.text = (int)(t * 6f) % 2 == 0 ? "» »" : "»"; Ui.Mover(grande, Mathf.Sin(t * 60f) * 2f, 0f); }
        }
        // el botón de adelantar de un control remoto, con la cinta corriendo
        void Adelantar(Trazos q, float w, float h)
        {
            float x = w * 0.5f, y = h * 0.52f, g = Mathf.Repeat(t * 5f, 1f), l = 1f + 0.07f * Mathf.Sin(t * 26f); Tinta am = new Tinta(253, 180, 58), cr = new Tinta(253, 243, 214);
            for (int i = 0; i < 9; i++) { float yy = 24f + i * (h - 48f) / 8f, v = Mathf.Repeat(t * (1.6f + i % 3 * 0.5f) + i * 0.37f, 1f), xx = (1f - v) * (w + 160f) - 80f; if (Mathf.Abs(yy - y) < 74f && Mathf.Abs(xx - x) < 190f) continue; q.Linea(xx, yy, xx + 70f, yy, 5f, cr.Con(0.12f + 0.2f * v)); }
            q.Halo(x, y, 190f, 130f, am.Con(0.3f)); q.Circulo(x, y, 82f * l, am.Oscuro(0.3f)); q.Circulo(x, y - 5f, 78f * l, am); Tinta n = new Tinta(58, 31, 12); q.Convexo(n, x - 42f + g * 4f, y - 41f, x - 2f + g * 4f, y - 5f, x - 42f + g * 4f, y + 31f); q.Convexo(n, x + g * 4f, y - 41f, x + 44f + g * 4f, y - 5f, x + g * 4f, y + 31f);
        }
        void Pintar(Trazos q, float w, float h)
        {
            if (clave == "skip") { Adelantar(q, w, h); return; }
            // un velador, la luna que cruza la ventana y el reloj que corre
            float k = Mathf.Clamp01(t / Mathf.Max(0.1f, dura)), x = w * 0.5f, y = h * 0.56f; q.RectRedondo(x - 150f, y - 130f, 300f, 220f, 18f, new Tinta(40, 34, 48)); q.RectRedondo(x - 138f, y - 118f, 276f, 196f, 10f, new Tinta(12, 14, 38), Tinta.Mezcla(new Tinta(40, 34, 84), new Tinta(230, 130, 90), k * k)); for (int i = 0; i < 14; i++) q.Circulo(x - 125f + i * 37 % 250, y - 105f + i * 53 % 110, 1.6f + i % 3 * 0.5f, new Tinta(255, 250, 230, (int)(200f * (1f - k))));
            Iconos.Dibujar(q, "luna", x - 100f + 200f * k, y - 30f - Mathf.Sin(k * Mathf.PI) * 52f, 52f, new Tinta(255, 236, 178)); q.Rect(x - 3f, y - 118f, 6f, 196f, new Tinta(40, 34, 48)); q.Rect(x - 138f, y - 24f, 276f, 6f, new Tinta(40, 34, 48));
            float r = 34f, cx = x + 178f, cy = y + 52f; q.Circulo(cx, cy, r + 6f, new Tinta(229, 83, 61)); q.Circulo(cx, cy, r, new Tinta(253, 243, 214)); float m = k * 900f - 90f, u = -20f + k * 75f; q.Linea(cx, cy, cx + Mathf.Cos(m * Mathf.Deg2Rad) * 25f, cy + Mathf.Sin(m * Mathf.Deg2Rad) * 25f, 4f, new Tinta(40, 30, 36)); q.Linea(cx, cy, cx + Mathf.Cos(u * Mathf.Deg2Rad) * 16f, cy + Mathf.Sin(u * Mathf.Deg2Rad) * 16f, 5f, new Tinta(40, 30, 36));
            for (int i = 0; i < 3; i++) { float z = Mathf.Repeat(t * 0.45f + i / 3f, 1f); q.Alfa = Mathf.Sin(z * Mathf.PI); float s = 9f + z * 15f, zx = x - 196f - z * 24f, zy = y + 30f - z * 120f; Tinta c = new Tinta(253, 243, 214); q.Linea(zx - s, zy - s, zx + s, zy - s, 5f, c); q.Linea(zx + s, zy - s, zx - s, zy + s, 5f, c); q.Linea(zx - s, zy + s, zx + s, zy + s, 5f, c); } q.Alfa = 1f;
        }
    }

    /// <summary>Cuando estás en el suelo, muerto o de fantasma.</summary>
    public sealed class Caido : Pantalla
    {
        VisualElement cCaido, cMuerto, cFantasma; Lienzo aro, fondo; Label seg, sub, causa; float tMuerto, reloj, ayuda; string causaTxt = ""; int modo = -1, miId;
        protected override void Armar()
        {
            fondo = new Lienzo((t, w, h) => { bool f = modo == 2; Tinta c = f ? new Tinta(70, 130, 200, 74) : new Tinta(140, 14, 22, modo == 1 ? 150 : 104), z = c.Con(0f); float g = w * 0.3f, q = h * 0.34f; t.Degradado(0f, 0f, g, h, c, z, z, c); t.Degradado(w - g, 0f, g, h, z, c, c, z); t.Degradado(0f, 0f, w, q, c, z); t.Degradado(0f, h - q, w, q, z, c); }, "todo"); Raiz.Add(fondo);
            aro = new Lienzo((t, w, h) => { float c = w * 0.5f, r = c - 8f, k = Mathf.Clamp01(reloj / Reglas.TiempoCaido); t.Circulo(c, c, r, new Tinta(24, 20, 26, 235)); t.Anillo(c, c, r, 9f, new Tinta(255, 255, 255, 30)); t.Arco(c, c, r, 9f, -90f, -90f + 360f * k, new Tinta(242, 97, 76)); if (ayuda > 0f) t.Arco(c, c, r - 13f, 9f, -90f, -90f + 360f * ayuda, new Tinta(126, 208, 127)); }, "todo");
            seg = Ui.Texto("", "caido-s tt"); sub = Ui.Texto("", "caido-b"); cCaido = Ui.Caja("caido", Ui.Texto("TE CAÍSTE", "caido-t tt"), Ui.Caja("caido-a", aro, seg), sub);
            causa = Ui.Texto("", "caido-b"); cMuerto = Ui.Caja("caido", Ui.Icono("calavera", 84f, "", new Tinta(253, 243, 214)), Ui.Texto("Moriste en el proceso", "caido-t tt"), causa, Ui.Texto("Buscando a otro amigo que manejar…", "caido-c"));
            VisualElement ay = Ui.Caja("fila fant"); foreach (string[] x in new[] { new[] { "R", "frase", "Tirar una frase" }, new[] { "F", "asustar", "Asustar" }, new[] { "E", "siguiente", "Seguir a otro" } }) ay.Add(Ui.Caja("fila fant-o", Ui.Tecla(x[0]), Ui.Texto(x[2], "fant-t")));
            cFantasma = Ui.Caja("fantasma", Ui.Caja("fila placa", Ui.Icono("fantasma", 34f, "", new Tinta(190, 226, 255)), Ui.Texto("Eres un fantasma. Vuela cerca y pena a los vivos", "fant-g tt")), ay); Raiz.Add(cCaido); Raiz.Add(cMuerto); Raiz.Add(cFantasma);
        }
        public void Vaciar() { causaTxt = ""; tMuerto = 0f; modo = -1; Cerrar(); }
        public override void AlEvento(in Evento e) { if (e.Tipo != TipoEvento.Muerto || e.A == 0 || e.A != miId) return; causaTxt = e.Txt ?? ""; causa.text = causaTxt == "" ? "Se quedó pegado" : Textos.Primera(causaTxt); tMuerto = 3f; }
        public override void Cuadro(float dt)
        {
            EstadoPropio y = U.Mio; EntidadVista m = U.P != null ? U.P.Mia : null; if (y == null) return; miId = y.MonitoId; if (tMuerto > 0f) tMuerto -= dt; bool fant = m != null && m.Es(Marca.Fantasma); int n = tMuerto > 0f ? 1 : fant ? 2 : y.Mov.Estado == Estado.Caido ? 0 : 3; if (n != modo) { modo = n; Ui.Ver(cCaido, n == 0); Ui.Ver(cMuerto, n == 1); Ui.Ver(cFantasma, n == 2); fondo.Repintar(); Ui.Ver(fondo, n != 3); }
            if (n == 0) { reloj = y.TCaido; ayuda = Mathf.Clamp01(y.Progreso); aro.Repintar(); Ui.Poner(seg, Num(Mathf.CeilToInt(Mathf.Max(0f, reloj)))); Ui.Poner(sub, ayuda > 0f ? "¡Te están levantando!" : "Arrástrate hacia un amigo y grita"); }
            if (n == 2 && !Campo.Escribiendo && !J.Ocupado) { if (SistemaUI.Bajo(UnityEngine.InputSystem.Key.R)) U.Mandar("fantasma", 0, 0f, "frase"); if (SistemaUI.Bajo(UnityEngine.InputSystem.Key.F)) U.Mandar("fantasma", 0, 0f, "asustar"); if (SistemaUI.Bajo(UnityEngine.InputSystem.Key.E)) U.Mandar("fantasma", 0, 0f, "siguiente"); }
        }
        static readonly string[] num = new string[64]; static string Num(int n) { if (n < 0 || n >= num.Length) return n.ToString(); return num[n] ?? (num[n] = n.ToString()); }
    }
}
