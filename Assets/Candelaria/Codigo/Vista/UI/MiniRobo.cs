using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Robarle a la gente que camina: una barra, una aguja que va y viene y un tramo verde. Se aprieta una vez (E, Espacio o clic).
    /// Las cuentas son las de MiniRobo, las mismas con que revisa la sala. Manda mini(Txt = "robo", A = milisegundos de aguja, N = 1 en lo verde, 0 afuera, -1 la soltó).
    /// El evento Mini trae Txt = "robo|nombre|1 si te está mirando", A = npc, N = dificultad, B = semilla.
    /// </summary>
    public sealed class MiniRobo : Pantalla
    {
        Lienzo barra; Label titulo, sub, juicio; VisualElement caja; int semilla; float dif, t, tAbre, tFin, tJuicio, sacude, brillo, quieta = -1f; bool vivo, mando, acabo, gano;
        public override bool Ocupa { get { return true; } }
        /// <summary>La aguja va por lo verde (lo usa el jugador automático).</summary>
        internal bool EnVerde { get { return Abierta && vivo && tAbre > Cande.MiniRobo.Previa && Cande.MiniRobo.Acierta(semilla, dif, t) && Cande.MiniRobo.Acierta(semilla, dif, t + 0.05f); } }
        protected override void Armar()
        {
            titulo = Ui.Texto("", "mi-t tt"); sub = Ui.Texto("", "mi-s"); juicio = Ui.Texto("", "mi-j tt"); barra = new Lienzo(Pintar); barra.style.width = 660f; barra.style.height = 150f;
            VisualElement medio = Ui.Caja("", barra, juicio); medio.style.width = 660f; medio.style.height = 190f; medio.style.alignItems = Align.Center; medio.style.justifyContent = Justify.Center; juicio.style.position = Position.Absolute; juicio.style.top = 118f;
            caja = Ui.Movil(Ui.Caja("mini", titulo, sub, medio, Ui.Caja("fila mi-b", Ui.Tecla("E"), Ui.Tecla("Espacio", "tecla-l"), Ui.Tecla("Clic", "tecla-l"), Ui.Texto("Mete la mano justo en lo verde", "mi-b-t tt")), Ui.Texto(Textos.Tecla("pausa") + " la suelta · no vale la pena, pero igual", "mi-e")));
            Raiz.Add(Ui.Panel("velo-r centro", caja));
        }
        public void Olvidar() { vivo = false; acabo = false; Cerrar(); }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Mini)
            {
                string[] p = (e.Txt ?? "").Split('|'); if (p[0] != Cande.MiniRobo.Tipo) return; bool mira = p.Length > 2 && p[2] == "1"; string quien = p.Length > 1 && p[1] != "" ? p[1] : "La persona";
                semilla = e.B; dif = e.N; t = 0f; tAbre = 0f; vivo = true; mando = acabo = gano = false; quieta = -1f; brillo = sacude = tJuicio = 0f; juicio.text = "";
                titulo.text = "ROBARLE " + Cande.ModuloPeatones.Premio + " PESOS"; sub.text = quien + (mira ? " te está mirando: cuesta más" : " está en otra: por la espalda sale mejor");
                U.Chat.Dejar(); U.Celular.Cerrar(); U.Tienda.Cerrar(); U.Rueda.Cerrar(); Abrir(); barra.Repintar(); Ui.Sonar("abrir");
            }
            else if (e.Tipo == TipoEvento.MiniFin && Abierta && e.Txt == Cande.MiniRobo.Tipo) Acabar(e.N >= 0.75f);
        }
        void Acabar(bool bien)
        {
            if (acabo) return; acabo = true; gano = bien; vivo = false; tFin = bien ? 1.1f : 0.3f;        // si te pilló, la pantalla se va al tiro: hay que correr
            if (bien) { brillo = 1f; Juicio("¡ADENTRO! +$" + Cande.ModuloPeatones.Premio, true); } else { sacude = Mathf.Max(sacude, 0.8f); Juicio("¡TE PILLÓ! ¡CORRE!", false); }
        }
        void Juicio(string s, bool bien) { juicio.text = s; tJuicio = 0.55f; Ui.Clase(juicio, "mi-mal", !bien); }
        public void SoltarSolo() { if (!Abierta) return; if (!mando && !acabo) U.Mandar("mini", 0, -1f, Cande.MiniRobo.Tipo); Cerrar(); }
        protected override void AlCerrar() { vivo = false; }
        void Apretar()
        {
            if (!vivo || mando) return; bool bien = Cande.MiniRobo.Acierta(semilla, dif, t); mando = true; quieta = Cande.MiniRobo.Aguja(semilla, dif, t);
            U.Mandar("mini", Mathf.RoundToInt(t * 1000f), bien ? 1f : 0f, Cande.MiniRobo.Tipo); Ui.Sonar(bien ? "acierto" : "fallo"); if (bien) brillo = 1f; else sacude = 1f; Juicio(bien ? "Despacito..." : "¡Uy!", bien); barra.Repintar();
        }
        public override void Cuadro(float dt)
        {
            if (U.Run == null || U.Run.Fase != Fase.Run) { Olvidar(); return; }
            tAbre += dt; if (vivo && !mando && tAbre > Cande.MiniRobo.Previa) t += dt;
            brillo = Mathf.Max(0f, brillo - dt * 2f); sacude = Mathf.Max(0f, sacude - dt * 1.7f); if (tJuicio > 0f) { tJuicio -= dt; Ui.Escala(juicio, 1f + 0.5f * Mathf.Clamp01(tJuicio - 0.35f) * 4f); }
            float s = sacude * sacude * 16f; Ui.Mover(caja, Mathf.Sin(U.Tiempo * 71f) * s, Mathf.Cos(U.Tiempo * 83f) * s * 0.6f); Ui.Escala(caja, Mathf.SmoothStep(0.8f, 1f, Mathf.Clamp01(tAbre * 6f)) * (1f + brillo * 0.03f)); barra.Repintar();
            if (acabo || mando && tAbre > Cande.MiniRobo.Previa + Cande.MiniRobo.Largo + 3f) { tFin -= dt; if (tFin <= 0f || !acabo) Cerrar(); return; }
            if (U.Mio != null && U.Mio.Mini == "" && tAbre > 1.5f) { Cerrar(); return; }        // la sala ya lo cerró
            if (vivo && !mando && t > Cande.MiniRobo.Largo) { mando = true; quieta = Cande.MiniRobo.Aguja(semilla, dif, t); U.Mandar("mini", Mathf.RoundToInt(t * 1000f), 0f, Cande.MiniRobo.Tipo); Juicio("Te demoraste...", false); return; }
            if (tAbre > 0.25f && (SistemaUI.Bajo(UnityEngine.InputSystem.Key.E) || SistemaUI.Bajo(UnityEngine.InputSystem.Key.Space) || SistemaUI.Clic)) Apretar();
        }

        // ---------- dibujo ----------
        void Pintar(Trazos d, float w, float h)
        {
            Tinta verde = new Tinta(104, 206, 96), rojo = new Tinta(242, 97, 76), ambar = new Tinta(253, 180, 58), crema = new Tinta(255, 240, 200), oro = new Tinta(246, 196, 70); bool mal = acabo && !gano;
            float x0 = 44f, x1 = w - 44f, y = h * 0.42f, alto = 46f, largo = x1 - x0;
            d.Sombra(x0 - 14f, y - alto * 0.5f - 12f, largo + 28f, alto + 24f, 30f, 14f, new Tinta(0, 0, 0, 120)); d.RectRedondo(x0 - 14f, y - alto * 0.5f - 12f, largo + 28f, alto + 24f, 30f, new Tinta(64, 60, 76), new Tinta(36, 33, 44));
            d.RectRedondo(x0, y - alto * 0.5f, largo, alto, alto * 0.5f, new Tinta(28, 25, 34), new Tinta(44, 40, 52));
            for (int i = 0; i <= 20; i++) { float x = x0 + largo * i / 20f, q = i % 5 == 0 ? 12f : 6f; d.Linea(x, y + alto * 0.5f + 4f, x, y + alto * 0.5f + 4f + q, 2f, new Tinta(255, 255, 255, 55)); }
            // lo verde, con la moneda encima
            float z = Cande.MiniRobo.Zona(dif), c = Cande.MiniRobo.Centro(semilla), za = x0 + largo * (c - z * 0.5f), zb = x0 + largo * (c + z * 0.5f), pu = 0.5f + 0.5f * Mathf.Sin(U.Tiempo * 7f);
            if (!mal) { d.RectRedondo(za - 4f, y - alto * 0.5f - 4f, zb - za + 8f, alto + 8f, 14f, verde.Con(0.22f + 0.15f * pu)); d.RectRedondo(za, y - alto * 0.5f + 5f, zb - za, alto - 10f, 10f, verde.Claro(0.15f), verde.Oscuro(0.15f)); }
            float mx = (za + zb) * 0.5f, my = y - alto * 0.5f - 26f; d.Circulo(mx, my + 3f, 15f, new Tinta(0, 0, 0, 90)); d.Elipse(mx, my, 15f, 15f, 0f, oro.Claro(0.25f), oro.Oscuro(0.2f)); d.Anillo(mx, my, 10f, 2.4f, oro.Oscuro(0.35f)); d.Linea(mx, my - 6f, mx, my + 6f, 3f, oro.Oscuro(0.4f));
            // la aguja: la mano que se mete al bolsillo
            float a = quieta >= 0f ? quieta : Cande.MiniRobo.Aguja(semilla, dif, t), ax = x0 + largo * a; bool dentro = Mathf.Abs(a - c) <= z * 0.5f && !mal; Tinta ag = mal ? rojo : dentro ? new Tinta(255, 255, 255) : crema;
            d.Linea(ax + 3f, y - alto * 0.5f - 8f + 3f, ax + 3f, y + alto * 0.5f + 8f + 3f, 9f, new Tinta(0, 0, 0, 90)); d.Linea(ax, y - alto * 0.5f - 8f, ax, y + alto * 0.5f + 8f, 8f, ag);
            d.Circulo(ax, y + alto * 0.5f + 20f, 13f, ag); for (int i = -1; i <= 1; i++) d.Linea(ax + i * 6f, y + alto * 0.5f + 14f, ax + i * 7f, y + alto * 0.5f + 2f, 5f, ag);
            if (brillo > 0f) { float k = 1f - brillo; for (int i = 0; i < 10; i++) { float an = i * 36f * Mathf.Deg2Rad + i, r = 34f + 70f * k; d.Estrella(mx + Mathf.Cos(an) * r, y + Mathf.Sin(an) * r * 0.6f, 4, 12f * brillo, 4f * brillo, i * 31f + k * 90f, i % 2 == 0 ? ambar : verde); } }
        }
    }
}
