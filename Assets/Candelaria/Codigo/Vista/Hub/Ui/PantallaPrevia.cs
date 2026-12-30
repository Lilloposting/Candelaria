using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Lo que se ve encima mientras uno anda adentro: el código, LISTO y quiénes faltan, la cuenta, la canción, los secretos y los Instagram.</summary>
    internal sealed class PantallaPrevia : PantallaHub
    {
        sealed class Uno { public VisualElement Raiz, Punto; public FotoHub Cara; public string Ficha = ""; public bool Listo, Hay; }
        readonly List<Uno> caras = new List<Uno>(); readonly List<string> faltan = new List<string>(); VisualElement cajaListo, cajaSala, cajaMus, cajaHue, chico; Label cod, listoT, listoS, cuenta, musica, hueH, hueT, hueX, secretos, barra; DibujoHub notas; float tMus = 99f, tHue, tDatos, tCuenta, n = -1f; readonly Queue<string[]> cola = new Queue<string[]>();

        protected override void Armar()
        {
            cod = KitHub.Texto("", "pr-cod tt"); cajaSala = KitHub.Caja("hb-fila pr-sala", KitHub.Texto("SALA", "hb-h tt"), cod); secretos = KitHub.Texto("", "pr-chico-t"); chico = KitHub.Caja("hb-fila pr-chico", KitHub.Icono("ojo", 24f), secretos); barra = KitHub.Texto("La barra está cerrada", "pr-chico-t"); Raiz.Add(KitHub.Caja("pr-izq", cajaSala, chico, KitHub.Caja("hb-fila pr-chico", barra))); KitHub.Ver(barra.parent, false);
            listoT = KitHub.Texto("", "pr-listo-t tt"); listoS = KitHub.Texto("", "pr-listo-s"); VisualElement cs = KitHub.Caja("pr-listo-c"); for (int i = 0; i < Reglas.MaxJugadores; i++) { Uno u = new Uno(); u.Cara = KitHub.Cara(() => u.Ficha, 38f, 11f); u.Punto = new DibujoHub((p, w, h) => { p.Circulo(w * 0.5f, h * 0.5f, w * 0.5f, 0x1C1722); p.Circulo(w * 0.5f, h * 0.5f, w * 0.36f, u.Listo ? 0x5FD96Fu : 0xF2614Cu); }, "pr-punto"); u.Raiz = KitHub.Caja("pr-cara", u.Cara, u.Punto); cs.Add(u.Raiz); caras.Add(u); }
            cajaListo = KitHub.Caja("hb-fila pr-listo", KitHub.Tecla("L"), KitHub.Caja("", listoT, listoS), cs); cuenta = KitHub.Texto("", "pr-cuenta tt"); Raiz.Add(KitHub.Caja("pr-arr", cajaListo, cuenta));
            musica = KitHub.Texto("", "pr-mus-t tt"); notas = KitHub.Cuadrado(new DibujoHub((p, w, h) => { for (int i = 0; i < 4; i++) { float a = 0.25f + 0.75f * Mathf.Abs(Mathf.Sin(tMus * (5f + i * 1.7f) + i * 2f)); p.Redondo(i * (w / 4f) + 1f, h * (1f - a), w / 4f - 2f, h * a, 2f, i % 2 == 0 ? 0xFF5FA2u : 0x7FE9FFu); } }), 22f); cajaMus = KitHub.Caja("hb-fila pr-mus", notas, musica);
            hueH = KitHub.Texto("", "pr-hue-n tt"); hueT = KitHub.Texto("", "pr-hue-t tt"); hueX = KitHub.Texto("", "pr-hue-x"); cajaHue = KitHub.Caja("pr-hue", hueH, hueT, hueX); Raiz.Add(KitHub.Caja("pr-der", cajaMus, cajaHue)); KitHub.Ver(cajaMus, false); KitHub.Ver(cajaHue, false);
        }
        public void Limpiar() { cola.Clear(); tMus = 99f; tHue = 0f; n = -1f; KitHub.Ver(cajaMus, false); KitHub.Ver(cajaHue, false); KitHub.Ver(barra.parent, false); KitHub.Poner(cuenta, ""); foreach (ManoU m in manos) m.V.RemoveFromHierarchy(); manos.Clear(); }
        protected override void AlAbrir() { tDatos = 0f; }

        // ---------- lo que avisa la sala ----------
        public void Musica(string t) { KitHub.Poner(musica, t); tMus = 0f; KitHub.Ver(cajaMus, true); }
        public void Barra(bool abierta) { KitHub.Ver(barra.parent, !abierta); }
        public void Huevo(string t, string x, int va, int de) { cola.Enqueue(new[] { "SECRETO " + va + " DE " + de, t, x, "" }); KitHub.Suena("acierto"); }
        public void Contacto(string quien, string usuario) { cola.Enqueue(new[] { "TE DIO SU INSTAGRAM", quien, usuario + ". Esta noche quizás te conteste", "pr-con" }); KitHub.Suena("mensaje"); }
        /// <summary>Segundos para salir; -1 = alguien se arrepintió.</summary>
        public void Cuenta(float s) { n = s; tCuenta = 0f; KitHub.Poner(cuenta, s < 0f ? "" : s < 0.5f ? "¡A la calle!" : Mathf.CeilToInt(s).ToString()); if (s > 0f) KitHub.Suena("tic"); }

        sealed class ManoU { public VisualElement V; public Vector3 Pos; public float Edad; }
        readonly List<ManoU> manos = new List<ManoU>();
        /// <summary>Piedra, papel o tijera arriba de la cabeza de quien la sacó.</summary>
        public void Mano(V3 donde, int k)
        {
            ManoU m = new ManoU { Pos = donde.U() + Vector3.up * 0.25f }; m.V = KitHub.Cuadrado(new DibujoHub((p, w, h) => { p.Circulo(w * 0.5f, h * 0.5f, w * 0.5f, 0xFDF6E2); p.Mover(w * 0.17f, h * 0.12f); PantallaCharla.Mano(p, w * 0.66f, Mathf.Clamp(k, 0, 2)); }), 74f); m.V.style.position = Position.Absolute; m.V.style.left = -37f; m.V.style.top = -74f; m.V.usageHints = UsageHints.DynamicTransform; KitHub.Alfa(m.V, 0f); Raiz.Add(m.V); manos.Add(m);
        }
        void Manos(float dt)
        {
            for (int i = manos.Count - 1; i >= 0; i--) { ManoU m = manos[i]; m.Edad += dt; if (m.Edad > 2.4f) { m.V.RemoveFromHierarchy(); manos.RemoveAt(i); continue; } Vector2 p; bool si = S.APantalla(m.Pos, out p); KitHub.Alfa(m.V, si ? Mathf.Clamp01((2.4f - m.Edad) * 4f) : 0f); KitHub.Mover(m.V, p.x, p.y + Mathf.Sin(m.Edad * 14f) * 7f * Mathf.Exp(-m.Edad * 3f)); KitHub.Escala(m.V, KitHub.Rebote(m.Edad * 4f)); }
        }

        static string Contigo(List<string> l) { l.Add("tú"); return KitHub.Juntar(l); }
        void Datos()
        {
            EstadoRun r = S.Run; if (r == null) return; bool sala = !string.IsNullOrEmpty(r.Codigo); KitHub.Ver(cajaSala, sala); KitHub.Poner(cod, r.Codigo); int h = Perfil.Yo.CuantosHuevos; KitHub.Poner(secretos, h + " de " + MedidasHub.Huevos.Length + " secretos"); JugadorRun yo = S.Jugador(S.MiSlot); bool mio = yo != null && yo.Listo; faltan.Clear(); int i = 0, gente = 0;
            foreach (JugadorRun j in r.Jugadores) { if (j.EsBot || i >= caras.Count) continue; gente++; bool li = j.Listo && j.MonitoId != 0; if (!li && j.Slot != S.MiSlot) faltan.Add(S.NombreDe(j.Slot)); Uno u = caras[i++]; if (u.Ficha != j.Ficha || !u.Hay) { u.Ficha = j.Ficha; FichaJugable f = S.Fichas.Jugable(j.Ficha); u.Cara.Fondo(f != null ? KitHub.Mezcla(KitHub.Rgb(f.ColorPelaje, 0x6A5A7A), 0x15101C, 0.3f) : 0x3B3641u); u.Cara.MarkDirtyRepaint(); } if (u.Listo != li) { u.Listo = li; u.Punto.MarkDirtyRepaint(); } u.Hay = true; KitHub.Ver(u.Raiz, true); KitHub.Clase(u.Raiz, "pr-no", j.MonitoId == 0); }
            for (; i < caras.Count; i++) { caras[i].Hay = false; KitHub.Ver(caras[i].Raiz, false); } KitHub.Ver(caras[0].Raiz.parent, gente > 1); KitHub.Clase(cajaListo, "pr-listo-si", mio);
            KitHub.Poner(listoT, mio ? faltan.Count == 0 ? "¡Nos vamos!" : "Estás listo" : "Estoy listo"); KitHub.Poner(listoS, mio ? faltan.Count == 0 ? "Se abre la puerta" : (faltan.Count == 1 ? "Falta " : "Faltan ") + KitHub.Juntar(faltan) : faltan.Count == 0 ? gente > 1 ? "Solo faltas tú" : "También con E en la puerta" : "Faltan " + (faltan.Count > 3 ? "otros " + faltan.Count + " y tú" : Contigo(faltan)));
        }
        public override void Cuadro(float dt)
        {
            base.Cuadro(dt); if ((tDatos -= dt) <= 0f) { tDatos = 0.15f; Datos(); foreach (Uno u in caras) u.Cara.Mirar(); }
            if (tMus < 7f) { tMus += dt; notas.MarkDirtyRepaint(); float k = KitHub.Frena(tMus * 3f) * Mathf.Clamp01((7f - tMus) * 2f); KitHub.Alfa(cajaMus, k); if (tMus >= 7f) KitHub.Ver(cajaMus, false); }
            if (tHue > 0f) { tHue -= dt; float e = 6.5f - tHue; KitHub.Alfa(cajaHue, Mathf.Clamp01(e * 6f) * Mathf.Clamp01(tHue * 3f)); KitHub.Mover(cajaHue, (1f - KitHub.Rebote(e * 3f)) * 260f, 0f); if (tHue <= 0f) KitHub.Ver(cajaHue, false); }
            else if (cola.Count > 0) { string[] q = cola.Dequeue(); KitHub.Poner(hueH, q[0]); KitHub.Poner(hueT, q[1]); KitHub.Poner(hueX, q[2]); KitHub.Clase(cajaHue, "pr-con", q[3] != ""); tHue = 6.5f; KitHub.Alfa(cajaHue, 0f); KitHub.Ver(cajaHue, true); }
            Manos(dt); if (n >= 0f) { tCuenta += dt; KitHub.Escala(cuenta, 1f + 0.6f * Mathf.Exp(-tCuenta * 7f)); }
        }
    }

    /// <summary>Una conversación de tres respuestas: las minas, el cachipún con el bartender y la disputa por un amigo. Se contesta con 1, 2 o 3.</summary>
    internal sealed class PantallaCharla : PantallaHub
    {
        readonly BotonHub[] botones = new BotonHub[3]; readonly Label[] textos = new Label[3]; readonly DibujoHub[] manos = new DibujoHub[3]; FotoHub cara; Label quien, frase; DibujoHub barra; string ficha = ""; float queda, total = 1f, tFoto; bool jugada; int letras; string dice = "";
        protected override void Armar()
        {
            cara = KitHub.Cara(() => ficha, 112f, 22f, "ch-cara"); quien = KitHub.Texto("", "ch-q tt"); frase = KitHub.Texto("", "ch-f"); barra = new DibujoHub((p, w, h) => { p.Redondo(0f, 0f, w, h, h * 0.5f, 0x120E17); float k = Mathf.Clamp01(queda / total); if (k > 0.01f) p.Redondo(0f, 0f, Mathf.Max(h, w * k), h, h * 0.5f, k < 0.3f ? 0xF2614Cu : 0xFF5FA2u); }, "ch-t"); VisualElement rs = KitHub.Caja("ch-rs");
            for (int i = 0; i < 3; i++) { int k = i; textos[k] = KitHub.Texto("", "ch-r-t"); manos[k] = KitHub.Cuadrado(new DibujoHub((p, w, h) => Mano(p, w, k)), 46f); botones[k] = new BotonHub("", () => Responder(k), "ch-r"); botones[k].Add(KitHub.Tecla((k + 1).ToString())); botones[k].Add(manos[k]); botones[k].Add(textos[k]); rs.Add(botones[k]); }
            Raiz.Add(KitHub.Caja("ch-c", KitHub.Panel("ch-p", KitHub.Caja("hb-fila", cara, KitHub.Caja("hb-crece", quien, frase)), barra, rs)));
        }
        /// <summary>0 piedra, 1 papel, 2 tijera.</summary>
        internal static void Mano(Cande.Previa.PincelHub p, float w, int k)
        {
            p.Mover(0f, 0f, 0f, w / 100f); p.Orilla = KitHub.Pixel; const uint c = 0xF1C79B, o = 0xC98F5E; p.Palo(50f, 98f, 50f, 74f, 30f, o); if (k == 0) { p.Redondo(22f, 30f, 56f, 50f, 20f, c); for (int i = 0; i < 4; i++) p.Palo(30f + i * 13f, 36f, 30f + i * 13f, 56f, 12f, i % 2 == 0 ? 0xF6D3ADu : c); p.Palo(28f, 66f, 58f, 64f, 13f, o); }
            else if (k == 1) { p.Redondo(24f, 44f, 52f, 40f, 14f, c); for (int i = 0; i < 4; i++) p.Palo(31f + i * 13f, 52f, 28f + i * 15f, 12f + (i == 0 || i == 3 ? 8f : 0f), 11.5f, c); p.Palo(28f, 66f, 9f, 46f, 12f, c); }
            else { p.Redondo(26f, 46f, 48f, 38f, 15f, c); p.Palo(42f, 52f, 26f, 10f, 12f, c); p.Palo(54f, 52f, 70f, 10f, 12f, c); p.Palo(34f, 60f, 60f, 62f, 13f, o); p.Palo(62f, 58f, 66f, 70f, 11f, o); }
        }
        /// <summary>deQuien: ficha del personaje, para su retrato ("" = sin cara).</summary>
        public void Llenar(string deQuien, string nombre, string que, string[] r, float segundos)
        {
            ficha = deQuien ?? ""; KitHub.Ver(cara, ficha != ""); cara.MarkDirtyRepaint(); cara.Mirar(); KitHub.Poner(quien, nombre); dice = que; letras = 0; KitHub.Poner(frase, ""); total = queda = Mathf.Max(1f, segundos); bool ma = r[0] == TextosHub.Manos[0] && r[1] == TextosHub.Manos[1]; for (int i = 0; i < 3; i++) { KitHub.Poner(textos[i], r[i]); KitHub.Ver(manos[i], ma); KitHub.Clase(botones[i], "ch-mano", ma); botones[i].SetEnabled(true); }
            jugada = false; Edad = 0f; KitHub.Suena("abrir"); Abrir();
        }
        public void Responder(int k) { if (jugada || Edad < 0.25f) return; jugada = true; S.Mandar("charla", k); for (int i = 0; i < 3; i++) if (i != k) botones[i].SetEnabled(false); }
        public override void Cuadro(float dt)
        {
            base.Cuadro(dt); queda -= dt; barra.MarkDirtyRepaint(); int n = Mathf.Min(dice.Length, (int)(Edad * 55f)); if (n != letras) { letras = n; KitHub.Poner(frase, dice.Substring(0, n)); } if ((tFoto -= dt) <= 0f) { tFoto = 0.2f; cara.Mirar(); }
            VisualElement p = Raiz[0]; KitHub.Alfa(p, Mathf.Clamp01(Edad * 7f)); KitHub.Mover(p, 0f, (1f - KitHub.Frena(Edad * 5f)) * 50f); int t = S.Numero; if (t >= 1 && t <= 3) Responder(t - 1); if (queda < -2.5f) Cerrar();
        }
    }
}
