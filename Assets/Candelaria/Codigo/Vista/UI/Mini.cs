using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Minijuego de la reja: una chapa por ronda, aguja que gira y zona verde. Cualquier otro Mini que nadie dibuje (MiniAjeno) usa la misma aguja con su propio título.
    /// reja: manda mini(A = aciertos de este intento, N = 0.5 acierto, 1 ganó, 0 falló, -1 la soltó). Otros: A = puntaje 0..100, N = 1 o 0.
    /// </summary>
    public sealed class Mini : Pantalla
    {
        readonly JuegoAguja g = new JuegoAguja(); Lienzo chapa, pasos; Label titulo, sub, juicio, boton; VisualElement caja; string tipo = ""; float sacude, brillo, tAbre, tFin, tJuicio, giroChapa; bool acabo, gano, esReja; int id;
        public override bool Ocupa { get { return true; } }
        protected override void Armar()
        {
            titulo = Ui.Texto("", "mi-t tt"); sub = Ui.Texto("", "mi-s"); pasos = new Lienzo(PintarPasos, "mi-p"); chapa = new Lienzo(Pintar, "mi-c"); juicio = Ui.Texto("", "mi-j tt"); boton = Ui.Texto("Aprieta justo en lo verde", "mi-b-t tt");
            caja = Ui.Movil(Ui.Caja("mini", titulo, sub, Ui.Caja("mi-m", chapa, juicio), pasos, Ui.Caja("fila mi-b", Ui.Tecla("E"), Ui.Tecla("Espacio", "tecla-l"), Ui.Tecla("Clic", "tecla-l"), boton), Ui.Texto(Textos.Tecla("pausa") + " la suelta", "mi-e"))); Raiz.Add(Ui.Panel("velo-r centro", caja));
        }
        /// <summary>La aguja va por el medio de lo verde (lo usa el jugador automático).</summary>
        internal bool EnVerde { get { return Abierta && g.Vivo && g.Pausa <= 0f && Mathf.Abs(Mate.DifAngulo(g.Aguja, g.Centro)) < g.Zona * 0.28f; } }
        public void Olvidar() { g.Vivo = false; tipo = ""; acabo = false; Cerrar(); }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Mini)
            {
                string[] p = Textos.Partes(e.Txt, 4); if (p[0] != "reja" && U.MiniAjeno != null && U.MiniAjeno(p[0])) return; bool sigue = Abierta && tipo == p[0] && !acabo; tipo = p[0]; esReja = tipo == "reja"; id = e.A; g.Abrir(tipo, esReja ? e.B : e.B << 3, e.N); if (sigue) { pasos.Repintar(); return; }
                titulo.text = p[1] != "" ? p[1] : esReja ? "LA CHAPA DE LA REJA" : Textos.Mayus(tipo); sub.text = p[2] != "" ? p[2] : esReja ? e.N >= 0.5f ? "Sin llaves: hay que forzarla. Son cinco" : "Clava la aguja tres veces" : "Apúntale a lo verde"; acabo = false; tAbre = 0f; brillo = sacude = 0f; tJuicio = 0f; juicio.text = ""; giroChapa = 0f; U.Chat.Dejar(); U.Celular.Cerrar(); U.Tienda.Cerrar(); U.Rueda.Cerrar(); Abrir(); chapa.Repintar(); pasos.Repintar(); Ui.Sonar("abrir");
            }
            else if (e.Tipo == TipoEvento.MiniFin && Abierta && Textos.Partes(e.Txt, 2)[0] == tipo) Acabar(e.N >= 0.75f);
        }
        void Acabar(bool bien) { if (acabo) return; acabo = true; gano = bien; g.Vivo = false; tFin = bien ? 0.95f : 0.6f; if (bien) Juicio("¡ABIERTA!", true); else if (sacude <= 0f) Juicio("Se soltó", false); if (!esReja && bien) juicio.text = "¡LO LOGRASTE!"; }
        void Juicio(string s, bool bien) { juicio.text = s; tJuicio = 0.55f; Ui.Clase(juicio, "mi-mal", !bien); }
        public void SoltarSolo() { if (!Abierta) return; if (!acabo) U.Mandar("mini", g.Aciertos, esReja ? -1f : 0f, tipo); Cerrar(); }
        protected override void AlCerrar() { g.Vivo = false; }
        void Apretar()
        {
            if (acabo) return; float dif = Mathf.Abs(Mate.DifAngulo(g.Aguja, g.Centro)) / Mathf.Max(0.01f, g.Zona * 0.5f);
            switch (g.Apretar())
            {
                case JuegoAguja.Que.Acierto: brillo = 1f; Juicio(dif < 0.35f ? "¡JUSTO!" : "¡BIEN!", true); Ui.Sonar("acierto"); if (esReja) U.Mandar("mini", g.Aciertos, 0.5f, tipo); break;
                case JuegoAguja.Que.Gano: brillo = 1f; Juicio("¡CEDIÓ!", true); Ui.Sonar("gano"); U.Mandar("mini", esReja ? g.Aciertos : 100, 1f, tipo); tFin = 1.6f; if (!esReja) Acabar(true); break;
                case JuegoAguja.Que.Fallo: sacude = 1f; Juicio(dif < 1.5f ? "¡CASI!" : "¡PIFIASTE!", false); Ui.Sonar("fallo"); U.Mandar("mini", esReja ? g.Aciertos : g.Hechas * 100 / Mathf.Max(1, g.Hechas + g.Faltan), 0f, tipo); Acabar(false); break;
                default: return;
            }
            pasos.Repintar();
        }
        public override void Cuadro(float dt)
        {
            tAbre += dt; g.Avanzar(dt); brillo = Mathf.Max(0f, brillo - dt * 2.4f); sacude = Mathf.Max(0f, sacude - dt * 1.7f); giroChapa = Mate.Amort(giroChapa, g.Hechas * 30f, 9f, dt); if (tJuicio > 0f) { tJuicio -= dt; Ui.Escala(juicio, 1f + 0.5f * Mathf.Clamp01(tJuicio - 0.35f) * 4f); if (tJuicio <= 0f && !acabo) juicio.text = ""; }
            float s = sacude * sacude * 16f; Ui.Mover(caja, Mathf.Sin(U.Tiempo * 71f) * s, Mathf.Cos(U.Tiempo * 83f) * s * 0.6f); Ui.Escala(caja, Mathf.SmoothStep(0.8f, 1f, Mathf.Clamp01(tAbre * 6f)) * (1f + brillo * 0.03f)); chapa.Repintar();
            if (acabo) { tFin -= dt; if (tFin <= 0f) Cerrar(); return; }
            if (!g.Vivo) { tFin -= dt; if (tFin <= 0f) Cerrar(); return; }        // ganó aquí y la sala no contestó
            if (tAbre > 0.6f && esReja && U.Mio != null && U.Mio.Mini == "" && tAbre > 1.5f) { Cerrar(); return; }        // la sala ya lo cerró
            if (tAbre > 0.25f && (SistemaUI.Bajo(Key.E) || SistemaUI.Bajo(Key.Space) || SistemaUI.Clic)) Apretar();
        }

        // ---------- dibujo ----------
        static float G(float rad) { return rad * Mathf.Rad2Deg - 90f; }        // 0 = arriba, crece hacia la derecha
        void Pintar(Trazos t, float w, float h)
        {
            float c = w * 0.5f, r = c - 26f; Tinta verde = new Tinta(104, 206, 96), rojo = new Tinta(242, 97, 76), ambar = new Tinta(253, 180, 58), acero = new Tinta(96, 98, 116); bool mal = acabo && !gano;
            t.Halo(c, c, c * 1.02f, c * 1.02f, (mal ? rojo : brillo > 0f || acabo ? verde : ambar).Con(0.22f + 0.4f * brillo)); t.Circulo(c, c + 6f, r + 14f, new Tinta(0, 0, 0, 120)); t.Elipse(c, c, r + 13f, r + 13f, 0f, new Tinta(118, 120, 140), new Tinta(56, 56, 72)); t.Circulo(c, c, r + 4f, new Tinta(20, 18, 24));
            for (int i = 0; i < 12; i++) { float a = i * 30f * Mathf.Deg2Rad; t.Circulo(c + Mathf.Cos(a) * (r + 8.6f), c + Mathf.Sin(a) * (r + 8.6f), 2.6f, new Tinta(40, 40, 52)); }
            // pista y zona
            t.Anillo(c, c, r - 16f, 34f, new Tinta(48, 44, 56)); for (int i = 0; i < 60; i++) { float a = i * 6f * Mathf.Deg2Rad, q = i % 5 == 0 ? 13f : 6f; t.Linea(c + Mathf.Cos(a) * (r - 2f), c + Mathf.Sin(a) * (r - 2f), c + Mathf.Cos(a) * (r - 2f - q), c + Mathf.Sin(a) * (r - 2f - q), 1.6f, new Tinta(253, 243, 214, 60)); }
            float z = g.Zona * Mathf.Rad2Deg * 0.5f, ce = G(g.Centro), pu = 0.5f + 0.5f * Mathf.Sin(U.Tiempo * 7f); if (!mal) { t.Arco(c, c, r - 16f, 42f, ce - z, ce + z, verde.Con(0.28f + 0.12f * pu), false); t.Arco(c, c, r - 16f, 32f, ce - z, ce + z, verde, false); t.Arco(c, c, r - 16f, 32f, ce - z * 0.35f, ce + z * 0.35f, verde.Claro(0.45f), false); }
            // la chapa: gira un poco con cada acierto
            t.Guardar(); t.Mover(c, c); t.Girar(giroChapa); t.Elipse(0f, 0f, r - 42f, r - 42f, 0f, acero.Claro(0.18f), acero.Oscuro(0.35f)); t.Anillo(0f, 0f, r - 50f, 3f, new Tinta(255, 255, 255, 40)); for (int i = 0; i < 4; i++) { float a = (i * 90f + 45f) * Mathf.Deg2Rad; float x = Mathf.Cos(a) * (r - 64f), y = Mathf.Sin(a) * (r - 64f); t.Circulo(x, y, 6f, acero.Oscuro(0.45f)); t.Linea(x - 3f, y - 3f, x + 3f, y + 3f, 2f, acero.Claro(0.2f)); }
            Tinta ojo = new Tinta(18, 16, 22); t.Circulo(0f, -10f, 21f, ojo); t.Convexo(ojo, -9f, 0f, 9f, 0f, 15f, 40f, -15f, 40f); t.Volver();
            // aguja
            float an = G(g.Aguja) * Mathf.Deg2Rad, ux = Mathf.Cos(an), uy = Mathf.Sin(an); Tinta ag = mal ? rojo : new Tinta(255, 240, 200); bool dentro = Mathf.Abs(Mate.DifAngulo(g.Aguja, g.Centro)) <= g.Zona * 0.5f && g.Vivo; if (dentro) ag = new Tinta(255, 255, 255);
            t.Linea(c + ux * (r - 58f), c + uy * (r - 58f) + 3f, c + ux * (r + 4f), c + uy * (r + 4f) + 3f, 11f, new Tinta(0, 0, 0, 90)); t.Linea(c + ux * (r - 60f), c + uy * (r - 60f), c + ux * (r + 6f), c + uy * (r + 6f), 10f, ag); t.Linea(c + ux * (r - 60f), c + uy * (r - 60f), c + ux * (r - 34f), c + uy * (r - 34f), 10f, rojo); if (dentro) t.Halo(c + ux * (r - 6f), c + uy * (r - 6f), 34f, 34f, new Tinta(255, 255, 220, 120));
            if (brillo > 0f) { float k = 1f - brillo; for (int i = 0; i < 14; i++) { float a = i * 25.7f * Mathf.Deg2Rad + i, d = r * (0.7f + k * 0.55f + i % 3 * 0.06f); t.Estrella(c + Mathf.Cos(a) * d, c + Mathf.Sin(a) * d, 4, 13f * brillo, 4f * brillo, i * 31f + k * 90f, i % 2 == 0 ? ambar : verde.Claro(0.3f)); } }
        }
        void PintarPasos(Trazos t, float w, float h)
        {
            int n = Mathf.Max(1, g.Hechas + Mathf.Max(0, g.Faltan)); float p = 52f, x0 = w * 0.5f - (n - 1) * p * 0.5f, y = h * 0.5f; for (int i = 0; i < n; i++) { float x = x0 + i * p; bool ya = i < g.Hechas, va = i == g.Hechas && g.Vivo; if (i < n - 1) t.Linea(x + 17f, y, x + p - 17f, y, 5f, i < g.Hechas - 1 || ya ? new Tinta(104, 206, 96) : new Tinta(72, 68, 84)); t.Circulo(x, y, 17f, ya ? new Tinta(104, 206, 96) : va ? new Tinta(253, 180, 58) : new Tinta(72, 68, 84)); t.Circulo(x, y, 13f, ya ? new Tinta(104, 206, 96) : new Tinta(30, 27, 34)); Iconos.Dibujar(t, ya ? "listo" : "candado", x, y, 19f, ya ? new Tinta(20, 44, 20) : va ? new Tinta(253, 180, 58) : new Tinta(120, 116, 134)); }
        }
    }
}
