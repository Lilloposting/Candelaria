using System;

namespace Cande.Puro
{
    /// <summary>Autos cuadrados y simpaticos. Largo en Z (frente hacia +Z), ruedas aparte para que giren, vidrios aparte porque son transparentes.</summary>
    public static class Coches
    {
        public const int Tipos = 6, Furgon = 5;   // Furgon: TipoAuto que agrega el modulo encuentros
        public const float RadioRueda = 0.33f;
        static Tinte C(uint v) { return Tinte.De(v); }
        static readonly uint[] Transito = { 0xB95A65, 0xE9D8B8, 0x748CA6, 0x3B7262, 0xC0876D, 0xD9D9DE, 0x4A4F5C, 0xE3B341 };
        static bool Bajo(int t) { return t == (int)TipoAuto.RiveMods; }
        static float Baja(int t) { return Bajo(t) ? -0.09f : 0f; }
        public static Tinte Color(int tipo, int v) { switch ((TipoAuto)tipo) { case TipoAuto.Uber: return C(0x8C929C); case TipoAuto.Impreza: return C(0x1B47A8); case TipoAuto.Paco: return C(0xF1F4F0); case TipoAuto.RiveMods: return C(0x18141F); case (TipoAuto)Furgon: return C(0xF2EEE2); default: return C(Transito[(v & 0x7FFFFFFF) % Transito.Length]); } }
        /// <summary>0 delantera izquierda, 1 delantera derecha, 2 y 3 atras.</summary>
        public static V3 PosRueda(int tipo, int i) { return new V3((i & 1) == 0 ? -0.78f : 0.78f, RadioRueda, i < 2 ? 1.32f : -1.30f); }
        public const int Puestos = 5;
        /// <summary>Punto de la cadera de cada pasajero. 0 chofer (izquierda), 1 copiloto, 2, 3 y 4 atras apretados.</summary>
        public static V3 Asiento(int tipo, int i) { return new V3(i == 0 ? -0.36f : i == 1 ? 0.36f : i == 2 ? 0.46f : i == 3 ? -0.46f : 0f, 0.42f + Baja(tipo), i < 2 ? 0.18f : i == 4 ? -0.60f : -0.68f); }
        public static V3 Foco(int tipo, int lado) { return new V3(0.60f * lado, 0.72f + Baja(tipo), 2.16f); }
        public static V3 Baliza { get { return new V3(0f, 1.78f, -0.18f); } }

        // estacion de la carroceria: z, medio ancho abajo, medio ancho al medio, medio ancho arriba, y abajo, y medio, y arriba
        static readonly float[] Cuerpo = {
             2.16f, 0.74f, 0.80f, 0.74f, 0.36f, 0.58f, 0.84f,
             2.02f, 0.80f, 0.85f, 0.78f, 0.27f, 0.58f, 0.90f,
             1.00f, 0.82f, 0.88f, 0.80f, 0.25f, 0.60f, 0.99f,
             0.92f, 0.82f, 0.88f, 0.80f, 0.25f, 0.60f, 1.00f,
            -1.24f, 0.82f, 0.88f, 0.80f, 0.25f, 0.60f, 1.02f,
            -1.32f, 0.82f, 0.88f, 0.80f, 0.25f, 0.60f, 1.02f,
            -2.04f, 0.79f, 0.85f, 0.77f, 0.29f, 0.60f, 0.98f,
            -2.14f, 0.74f, 0.80f, 0.73f, 0.40f, 0.60f, 0.92f };
        static void Quad(Malla m, V3 a, V3 b, V3 c, V3 d, V3 afuera) { V3 n = G.Cruz(b - a, d - a); if (n.Largo < 1e-7f) n = G.Cruz(c - b, d - b); n = G.Uni(n, afuera); if (G.Punto(n, afuera) < 0f) n = n * -1f; m.Cuad(m.Vert(a, n, 0.5f, 0.5f), m.Vert(b, n, 0.5f, 0.5f), m.Vert(c, n, 0.5f, 0.5f), m.Vert(d, n, 0.5f, 0.5f)); }

        public static void Carroceria(Malla m, int tipo, int v)
        {
            Tinte c = Color(tipo, v), negro = C(0x1A1B20), cromo = C(0xC9CDD2); float dy = Baja(tipo); TipoAuto t = (TipoAuto)tipo; float lus = t == TipoAuto.RiveMods || t == TipoAuto.Impreza ? 0.7f : 0.35f; int n = Cuerpo.Length / 7;
            Func<int, int, V3> P = (i, k) => { int o = i * 7; float x = Cuerpo[o + 1 + (k > 2 ? 5 - k : k)], y = Cuerpo[o + 4 + (k > 2 ? 5 - k : k)] + dy; return new V3(k > 2 ? -x : x, y, Cuerpo[o]); };   // 0..2 derecha de abajo hacia arriba, 3..5 izquierda de arriba hacia abajo
            for (int i = 0; i < n - 1; i++) for (int k = 0; k < 6; k++)
                {
                    int k2 = (k + 1) % 6; bool techo = k == 2, piso = k == 5; if (techo && i == 3) continue;   // el hueco de la cabina
                    if (t == TipoAuto.RiveMods && techo && i == 5) continue;                                     // maletero abierto
                    m.Liza(piso ? negro : t == TipoAuto.Paco && (k == 0 || k == 4) ? C(0x1F6B3E) : t == TipoAuto.Transito && (v & 8) != 0 && (k == 0 || k == 4) ? c.Por(0.75f) : c, 0, 0f, piso ? 0f : lus); V3 af = piso ? new V3(0, -1, 0) : techo ? new V3(0, 1, 0) : new V3(k < 2 ? 1f : -1f, 0.2f, 0f); Quad(m, P(i, k), P(i + 1, k), P(i + 1, k2), P(i, k2), af);
                }
            foreach (int i in new[] { 0, n - 1 }) { m.Liza(c, 0, 0f, lus); V3 af = new V3(0f, 0f, i == 0 ? 1f : -1f); Quad(m, P(i, 0), P(i, 1), P(i, 4), P(i, 5), af); Quad(m, P(i, 1), P(i, 2), P(i, 3), P(i, 4), af); }
            // techo y pilares
            float yb = 1.00f + dy, yt = 1.62f + dy; V3[] b = { new V3(0.78f, yb, 0.94f), new V3(-0.78f, yb, 0.94f), new V3(-0.78f, yb + 0.02f, -1.26f), new V3(0.78f, yb + 0.02f, -1.26f) }, a = { new V3(0.64f, yt - 0.03f, 0.34f), new V3(-0.64f, yt - 0.03f, 0.34f), new V3(-0.64f, yt - 0.03f, -0.86f), new V3(0.64f, yt - 0.03f, -0.86f) };
            Tinte ct = t == TipoAuto.Uber || t == TipoAuto.Transito ? c : c; m.Liza(ct, 0, 0f, lus); for (int i = 0; i < 4; i++) m.Tubo(5, b[i], a[i], 0.055f, 0.050f, false); for (int s = -1; s <= 1; s += 2) m.Tubo(5, new V3(0.80f * s, yb, -0.24f), new V3(0.665f * s, yt - 0.02f, -0.27f), 0.045f, 0.040f, false);
            m.Liza(ct, 0, 0f, lus).En(0f, yt, -0.26f); m.Caja(4, 1.42f, 0.11f, 1.34f, 7f);
            // adentro: piso, asientos, tablero, manubrio
            m.Liza(C(0x24242A), 0).En(0f, 0.30f + dy, -0.15f); m.Bloque(1.52f, 0.06f, 2.10f); Tinte as_ = t == TipoAuto.Impreza ? C(0x23305E) : t == TipoAuto.RiveMods ? C(0x3A1040) : C(0x4A4640);
            for (int i = 0; i < 2; i++) { float x = i == 0 ? -0.36f : 0.36f; m.Liza(as_, 0).En(x, 0.40f + dy, 0.10f); m.Caja(3, 0.50f, 0.18f, 0.52f, 5f); m.En(x, 0.72f + dy, -0.17f).Girada(-10f, 0f, 0f); m.Caja(3, 0.50f, 0.66f, 0.13f, 5f); }
            m.Liza(as_, 0).En(0f, 0.40f + dy, -0.76f); m.Caja(3, 1.36f, 0.18f, 0.50f, 6f); m.En(0f, 0.72f + dy, -1.05f).Girada(-10f, 0f, 0f); m.Caja(3, 1.36f, 0.66f, 0.13f, 6f);
            m.Liza(negro, 0).En(0f, 0.90f + dy, 0.80f); m.Caja(3, 1.50f, 0.22f, 0.30f, 6f); m.Liza(negro, 0, 0f, 0.3f).En(-0.36f, 0.92f + dy, 0.60f).Girada(-62f, 0f, 0f); m.Toro(5, 16, 0.155f, 0.017f);
            // parachoques, focos, patentes
            Tinte pa = t == TipoAuto.Impreza || t == TipoAuto.RiveMods ? c.Por(0.8f) : negro; m.Liza(pa, 0, 0f, 0.2f).En(0f, 0.42f + dy, 2.14f); m.Caja(3, 1.66f, 0.20f, 0.20f, 6f); m.En(0f, 0.44f + dy, -2.12f); m.Caja(3, 1.66f, 0.20f, 0.20f, 6f);
            m.Liza(negro, 0, 0f, 0.3f).En(0f, 0.70f + dy, 2.165f); m.Bloque(0.72f, 0.17f, 0.03f); m.Liza(cromo, 0, 0f, 0.9f); for (int i = 0; i < 3; i++) { m.En(0f, 0.645f + i * 0.055f + dy, 2.182f); m.Bloque(0.70f, 0.012f, 0.01f); }
            for (int s = -1; s <= 1; s += 2)
            {
                bool feo = t == TipoAuto.RiveMods && s < 0; m.Liza(feo ? C(0xFFC23A) : C(0xFDFED6), 0, 1f).En(0.60f * s, 0.71f + dy, 2.155f); m.Bloque(0.32f, 0.17f, 0.05f); m.Liza(C(0xFF9A2E), 0, 0.5f).En(0.795f * s, 0.71f + dy, 2.12f); m.Bloque(0.07f, 0.15f, 0.06f);
                m.Liza(C(0xE01B2F), 0, 0.75f).En(0.60f * s, 0.76f + dy, -2.135f); m.Bloque(0.30f, 0.15f, 0.05f); m.Liza(C(0xFFF3DC), 0, 0.2f).En(0.40f * s, 0.76f + dy, -2.135f); m.Bloque(0.10f, 0.13f, 0.05f);
                m.Liza(c, 0, 0f, lus).En(0.97f * s, 1.06f + dy, 0.74f); m.Caja(3, 0.20f, 0.13f, 0.10f, 5f); m.Liza(C(0x9FB4C6), 0, 0f, 1f).En(0.97f * s, 1.06f + dy, 0.688f); m.Bloque(0.15f, 0.09f, 0.006f);
                m.Liza(negro, 0, 0f, 0.3f); for (int i = 0; i < 2; i++) { m.En(0.893f * s, 0.84f + dy, i == 0 ? 0.06f : -0.98f); m.Bloque(0.03f, 0.03f, 0.14f); m.En(0.878f * s, 0.62f + dy, i == 0 ? -0.24f : 0.93f); m.Bloque(0.012f, 0.62f, 0.014f); }
                for (int i = 0; i < 2; i++) { float z = i == 0 ? 1.32f : -1.30f; m.Liza(C(0x101014), 0).En(0.80f * s, RadioRueda + 0.02f, z).Girada(0f, 0f, 90f); m.Torno(18, 0.001f, -0.092f, 0.405f, -0.092f, 0.405f, 0.092f, 0.001f, 0.092f); m.Liza(t == TipoAuto.Paco ? C(0x1F6B3E) : pa, 0, 0f, 0.2f).En(0.875f * s, RadioRueda + 0.02f, z).Girada(0f, 0f, 90f); m.Toro(5, 20, 0.415f, 0.030f, 0f, 0.5f); m.Toro(5, 20, 0.415f, 0.030f, 0.5f, 1f); }
            }
            m.Liza(new Tinte(1, 1, 1), 0); m.Celda = t == TipoAuto.RiveMods ? Atlas.Rive : Atlas.PatAuto; m.En(0f, 0.46f + dy, 2.247f); m.Cartel(0.42f, 0.17f); m.En(0f, 0.60f + dy, -2.150f).Girada(0f, 180f, 0f); m.Cartel(0.42f, 0.17f);
            switch (t)
            {
                case TipoAuto.Uber: m.Liza(new Tinte(1, 1, 1), 0, 0.9f).En(0.42f, 1.10f + dy, 0.93f).Girada(-44f, 0f, 0f); m.Celda = Atlas.App; m.Bloque(0.22f, 0.20f, 0.012f, true); m.Liza(C(0x2E8B4A), 0).En(0f, 1.36f + dy, 0.44f); m.Torno(7, 0.055f, -0.07f, 0.012f, 0.01f, 0.040f, 0.01f, 0.001f, 0.075f); break;
                case TipoAuto.Impreza:
                    m.Liza(c.Por(0.86f), 0, 0f, lus).En(0f, 1.02f, 1.46f).Girada(4f, 0f, 0f); m.Caja(3, 0.46f, 0.12f, 0.42f, 5f); m.Liza(negro, 0).En(0f, 1.03f, 1.672f); m.Bloque(0.38f, 0.07f, 0.02f); Aleron(m, c, 1.36f, -1.94f, 0.24f); m.Liza(C(0xD9A441), 0, 0f, 0.5f); for (int s = -1; s <= 1; s += 2) { m.En(0.874f * s, 0.46f, 0f); m.Bloque(0.012f, 0.05f, 1.70f); m.Liza(C(0xFFF6CF), 0, 0.9f).En(0.48f * s, 0.44f, 2.248f).Girada(90f, 0f, 0f); m.Torno(14, 0.085f, 0f, 0.001f, 0.012f); m.Liza(C(0xD9A441), 0, 0f, 0.5f); } m.Liza(cromo, 0, 0f, 0.9f).En(0.52f, 0.31f, -2.22f).Girada(90f, 0f, 0f); m.Torno(12, 0.062f, -0.12f, 0.066f, 0.05f, 0.050f, 0.05f, 0.050f, -0.05f); break;
                case TipoAuto.Paco:
                    m.Liza(new Tinte(1, 1, 1), 0); m.Celda = Atlas.Pacos; for (int s = -1; s <= 1; s += 2) { m.En(0.853f * s, 0.805f, -0.24f).Girada(-10.8f, 90f * s, 0f); m.Cartel(0.86f, 0.30f); } m.En(0f, 0.962f, 1.50f).Girada(-85f, 0f, 0f); m.Cartel(0.86f, 0.36f);
                    m.Liza(C(0x26282E), 0).En(0f, 1.695f, -0.18f); m.Caja(3, 1.10f, 0.05f, 0.24f, 6f); m.Liza(C(0x2FFF6A), 0, 1f, 0.8f); for (int s = -1; s <= 1; s += 2) { m.En(0.34f * s, 1.775f, -0.18f); m.Caja(4, 0.38f, 0.13f, 0.20f, 5f); } m.Liza(C(0xF4F7F7), 0, 0.8f).En(0f, 1.765f, -0.18f); m.Caja(3, 0.24f, 0.10f, 0.19f, 5f); break;
                case TipoAuto.RiveMods:
                    Aleron(m, C(0xC8414E), 1.44f, -2.02f, 0.36f); m.Liza(C(0x00E5A8), 0, 1f); m.En(0f, 0.17f, 0f); for (int s = -1; s <= 1; s += 2) { m.En(0.76f * s, 0.165f, 0f); m.Bloque(0.030f, 0.030f, 1.95f); } m.En(0f, 0.17f, 2.02f); m.Bloque(1.30f, 0.030f, 0.030f); m.En(0f, 0.17f, -2.02f); m.Bloque(1.30f, 0.030f, 0.030f);
                    m.Liza(c, 0, 0f, 0.15f).En(0f, 1.27f, -1.36f).Girada(-22f, 0f, 0f); m.Bloque(1.52f, 0.72f, 0.05f); m.Liza(C(0x101014), 0).En(0f, 0.62f, -1.72f); m.Bloque(1.48f, 0.05f, 0.72f); m.Base(new V3(0f, 0.65f, -1.70f), Q4.RY(Mate.PI), 1.25f); Utiles.Notebook(m); m.SinBase(); m.Liza(C(0xDDE1E6), 0).En(0.48f, 0.82f, -1.66f).Girada(90f, 0f, 0f); m.Toro(5, 16, 0.15f, 0.018f); m.Liza(C(0x00E5A8), 0, 0.5f); for (int i = 0; i < 4; i++) { m.En(0.48f, 0.82f, -1.66f).Girada(0f, 0f, i * 45f); m.Bloque(0.26f, 0.035f, 0.012f); }
                    for (int i = 0; i < 6; i++) { uint[] cc = { 0xD7263D, 0x36E0D0, 0xF2C14E }; m.Liza(C(cc[i % 3]), 0); V3 q = new V3(-0.62f + 0.05f * i, 0.67f, -1.95f); m.Tubo(5, Malla.Arco(q, q + new V3(0.18f, 0.16f + 0.03f * i, 0.18f), q + new V3(0.30f, 0.02f, 0.30f), 7), k => 0.013f); }
                    m.Base(new V3(0.36f, 0.42f, 0.14f), Q4.RY(0.2f), 1.25f); Utiles.Dibujar(m, "donuts"); m.SinBase(); m.Liza(cromo, 0, 0f, 0.9f); for (int s = -1; s <= 1; s += 2) { m.En(0.50f * s, 0.24f, -2.20f).Girada(90f, 0f, 0f); m.Torno(12, 0.080f, -0.16f, 0.086f, 0.05f, 0.066f, 0.05f, 0.066f, -0.05f); } m.Liza(C(0xFF3DF2), 0, 0.15f, 0.5f); for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 3; i++) { m.En(0.886f * s, 0.52f + 0.05f * i, 0.30f - 0.18f * i).Girada(-16f, 0f, 0f); m.Bloque(0.012f, 0.024f, 0.9f - 0.2f * i); } break;
                case (TipoAuto)Furgon: m.Liza(c, 0, 0f, 0.3f).En(0f, 1.44f, -1.23f); m.Caja(5, 1.72f, 1.30f, 1.80f, 34f); m.Liza(C(0xE8742A), 0, 0f, 0.3f); for (int s = -1; s <= 1; s += 2) { m.En(0.864f * s, 1.20f, -1.23f); m.Bloque(0.012f, 0.20f, 1.70f); m.En(0.876f * s, 0.80f, -0.10f); m.Bloque(0.012f, 0.10f, 2.0f); } m.Liza(negro, 0).En(0f, 1.36f, -2.135f); m.Bloque(0.02f, 1.30f, 0.01f); break;
                default: if ((v & 1) == 1) { m.Liza(c.Por(1.2f), 0, 0f, lus).En(0f, 0.93f, 1.5f); m.Bloque(0.02f, 0.02f, 0.02f); } break;
            }
        }
        static void Aleron(Malla m, Tinte c, float y, float z, float alto) { m.Liza(c, 0, 0f, 0.6f).En(0f, y, z).Girada(6f, 0f, 0f); m.Caja(3, 1.62f, 0.05f, 0.34f, 5f); for (int s = -1; s <= 1; s += 2) { m.En(0.80f * s, y - 0.02f, z); m.Bloque(0.03f, 0.17f, 0.36f); m.En(0.50f * s, y - alto * 0.5f - 0.02f, z + 0.02f); m.Bloque(0.05f, alto, 0.12f); } }

        public static void Rueda(Malla m, int tipo, V3 p)
        {
            Tinte aro = tipo == (int)TipoAuto.Impreza ? C(0xE3AE3A) : tipo == (int)TipoAuto.RiveMods ? C(0xFF3DF2) : C(0xC3C8CE); float r = RadioRueda; m.Base(p, Q4.Id); m.Liza(C(0x16161A), 0, 0f, 0.1f).Girada(0f, 0f, 90f); m.Torno(18, r * 0.62f, -0.115f, r * 0.94f, -0.115f, r, -0.085f, r, 0.085f, r * 0.94f, 0.115f, r * 0.62f, 0.115f);
            for (int s = -1; s <= 1; s += 2) { m.Liza(aro.Por(0.55f), 0, 0f, 0.5f).En(0.080f * s, 0f, 0f).Girada(0f, 0f, -90f * s); m.Torno(16, r * 0.63f, 0f, 0.001f, 0.002f); m.Liza(aro, 0, 0f, 0.8f).En(0.112f * s, 0f, 0f).Girada(0f, 0f, 90f); m.Toro(5, 18, r * 0.60f, 0.020f); for (int i = 0; i < 5; i++) { float a = i * Mate.DosPI / 5f; m.En(0.100f * s, Mate.Cos(a) * r * 0.31f, Mate.Sen(a) * r * 0.31f).Girada(a * 57.2958f, 0f, 0f); m.Bloque(0.030f, r * 0.58f, 0.052f); } m.En(0.112f * s, 0f, 0f); m.Bola(3, 0.022f, 0.050f, 0.050f); }
            m.SinBase();
        }
        public static void Ruedas(Malla m, int tipo) { for (int i = 0; i < 4; i++) Rueda(m, tipo, PosRueda(tipo, i)); }

        /// <summary>Vidrios para el material transparente. El color va premultiplicado y A = cuanto tapa.</summary>
        public static void Vidrios(Malla m, int tipo)
        {
            float dy = Baja(tipo), yb = 1.02f + dy, yt = 1.58f + dy; bool oscuro = tipo == (int)TipoAuto.RiveMods; m.Liza(new Tinte(0.035f, 0.06f, 0.10f), 0, oscuro ? 0.72f : 0.38f, 1f);
            Quad(m, new V3(0.77f, yb, 0.95f), new V3(-0.77f, yb, 0.95f), new V3(-0.63f, yt, 0.36f), new V3(0.63f, yt, 0.36f), new V3(0f, 0.5f, 1f)); Quad(m, new V3(0.77f, yb, -1.28f), new V3(-0.77f, yb, -1.28f), new V3(-0.63f, yt, -0.88f), new V3(0.63f, yt, -0.88f), new V3(0f, 0.5f, -1f));
            for (int s = -1; s <= 1; s += 2) { Quad(m, new V3(0.80f * s, yb, 0.90f), new V3(0.80f * s, yb, -0.22f), new V3(0.665f * s, yt, -0.25f), new V3(0.655f * s, yt, 0.32f), new V3(s, 0.2f, 0f)); Quad(m, new V3(0.80f * s, yb, -0.26f), new V3(0.80f * s, yb, -1.24f), new V3(0.655f * s, yt, -0.84f), new V3(0.665f * s, yt, -0.29f), new V3(s, 0.2f, 0f)); }
            // brillo diagonal en el parabrisas
            m.Liza(new Tinte(0.16f, 0.19f, 0.22f), 0, 0.02f); Quad(m, new V3(0.30f, yb + 0.02f, 0.955f), new V3(0.06f, yb + 0.02f, 0.955f), new V3(-0.16f, yt - 0.03f, 0.385f), new V3(0.02f, yt - 0.03f, 0.385f), new V3(0f, 0.5f, 1f));
        }
    }
}
