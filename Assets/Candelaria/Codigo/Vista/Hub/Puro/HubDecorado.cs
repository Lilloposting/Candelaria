using System;
using System.Collections.Generic;

namespace Cande.Previa
{
    /// <summary>
    /// La disco por dentro, en metros locales de MedidasHub (piso en y = 0). Solo arma mallas: SistemaHub las sube a la GPU y mueve las piezas sueltas.
    /// Lo que tapa el paso sale de MedidasHub.Solidos; aquí no se inventan choques, solo adornos contra muros, arriba del piso o muy flacos.
    /// </summary>
    public sealed partial class DecoradoHub
    {
        public const uint Piso = 0x3A3541, Muro = 0x4A3150, MuroBarra = 0x24444C, Techo = 0x17151D, Negro = 0x17151C, Metal = 0x8D8A96, Bronce = 0xC99A3E, Madera = 0x7A4A2C, MaderaOsc = 0x3E2622, Rosa = 0xFF3F9A, Cian = 0x35E0FF, Ambar = 0xFFB02E, Verde = 0x4DFF8A, Violeta = 0x9A5BFF, Crema = 0xFDF3D6, Rojo = 0xC8302C;
        const float Mx = MedidasHub.MedioX, Mz = MedidasHub.MedioZ, Al = MedidasHub.Alto;

        /// <summary>Todo lo quieto.</summary>
        public readonly MallaHub Fijo = new MallaHub();
        /// <summary>Piezas que se mueven, centradas en su eje: bola disco, disco de vinilo, cabezal de luz (mira hacia +Z), hojas de la puerta (bisagra en x = 0, crecen hacia +X), saco de los combos (cuelga del origen).</summary>
        public readonly MallaHub Bola = new MallaHub(), Vinilo = new MallaHub(), Cabezal = new MallaHub(), Hoja = new MallaHub(), Saco = new MallaHub();
        /// <summary>Cono de luz de largo 1 y radio 1 hacia +Z (se escala). uv: u alrededor, v a lo largo.</summary>
        public readonly MallaHub Haz = new MallaHub();
        /// <summary>Los que cuelgan los cabezales, uno por luz movediza.</summary>
        public static readonly V3[] Cabezales = { new V3(-4.4f, 4.18f, -2.2f), new V3(4.4f, 4.18f, -2.2f), new V3(-4.4f, 4.18f, 3.4f), new V3(4.4f, 4.18f, 3.4f), new V3(-2f, 4.18f, 5f), new V3(2f, 4.18f, 5f) };
        public static readonly V3[] Vinilos = { new V3(-1.05f, 1.575f, 7.36f), new V3(1.05f, 1.575f, 7.36f) };
        public static readonly V3 SacoPos = new V3(-8.05f, 2.02f, 7.55f), HojaO = new V3(-1.25f, 0f, -8.9f), HojaE = new V3(1.25f, 0f, -8.9f);

        readonly MallaHub m; uint sem = 77;
        float Az() { sem = sem * 1664525u + 1013904223u; return (sem >> 8 & 0xFFFF) / 65535f; }
        float Az(float a, float b) { return a + (b - a) * Az(); }
        static PintaHub Q(uint c, int capa = CapaHub.Liso, float esc = 1f) { return new PintaHub(c, capa, esc); }
        static PintaHub Luz(uint c, float f = 1f, float ef = 0f) { return new PintaHub(c).Brilla(f, ef); }

        public DecoradoHub()
        {
            m = Fijo; m.Sombra = Tapado; Cuarto(); Pista(); Arriba(); Puerta(); Barra(); Dj(); Vip(); Casilleros(); Guardarropia(); Juegos(); Mesitas(); Detalles(); Sueltos();
            foreach (MallaHub x in new[] { Fijo, Bola, Vinilo, Cabezal, Hoja, Saco, Haz }) x.Cerrar();
        }

        // ---------- sombra de contacto ----------
        /// <summary>Cuánta luz ambiente llega a un punto: baja en rincones, al pie de los muebles y debajo de las cubiertas.</summary>
        public static float Tapado(V3 p, V3 n)
        {
            float s = 1f; bool piso = n.Y > 0.6f, techo = n.Y < -0.6f, muro = !piso && !techo;
            if (!techo) { if (muro) s *= 1f - 0.5f * E(p.Y, 0.3f); }
            if (muro) s *= 1f - 0.35f * E(Al - p.Y, 0.5f);
            if (n.X < 0.7f) s *= 1f - 0.38f * E(Mx - p.X, 0.35f); if (n.X > -0.7f) s *= 1f - 0.38f * E(p.X + Mx, 0.35f); if (n.Z < 0.7f) s *= 1f - 0.38f * E(Mz - p.Z, 0.35f); if (n.Z > -0.7f) s *= 1f - 0.38f * E(p.Z + Mz, 0.35f);
            if (muro) { if (Math.Abs(n.X) > 0.7f && Mx - Math.Abs(p.X) < 0.3f || Math.Abs(n.Z) > 0.7f && Mz - Math.Abs(p.Z) < 0.3f) s = Math.Min(1f, s * 1.45f); }
            for (int i = 0; i < MedidasHub.Solidos.Length; i++)
            {
                CajaHub c = MedidasHub.Solidos[i]; if (p.Y > c.Y1 + 0.02f || p.Y < c.Y0 - 0.02f && !piso) continue; if (piso && p.Y > c.Y0 + 0.06f) continue;
                float dx = Math.Max(c.X0 - p.X, p.X - c.X1), dz = Math.Max(c.Z0 - p.Z, p.Z - c.Z1), d = dx > 0f && dz > 0f ? (float)Math.Sqrt(dx * dx + dz * dz) : Math.Max(dx, dz); if (d > 1.6f) continue;
                if (piso) s *= d < 0f ? 0.42f : 1f - 0.52f * E(d, 0.38f);
                else if (muro && d > 0.03f) { float hacia = dx > dz ? n.X * (p.X > c.X1 ? -1f : 1f) : n.Z * (p.Z > c.Z1 ? -1f : 1f); if (hacia > 0.3f) s *= 1f - 0.42f * E(d, 0.4f); }
            }
            return Mate.Limitar(s, 0.12f, 1f);
        }
        static float E(float d, float k) { return d < 0f ? 1f : (float)Math.Exp(-d / k); }

        // ---------- la caja ----------
        void Suelo(float x0, float z0, float x1, float z1, float y, float paso, PintaHub q) { m.Pano(new V3(x0, y, z0), new V3(x0, y, z1), new V3(x1, y, z0), paso, q); }
        /// <summary>Paño de muro visto desde adentro. eje: 0 norte, 1 este, 2 sur, 3 oeste. a..b a lo largo de izquierda a derecha para quien lo mira.</summary>
        void Pared(int eje, float a, float b, float y0, float y1, float d, PintaHub q, float paso = 0.55f)
        {
            V3 p, u; switch (eje) { case 0: p = new V3(a, y0, Mz - d); u = new V3(1, 0, 0); break; case 1: p = new V3(Mx - d, y0, -a); u = new V3(0, 0, -1); break; case 2: p = new V3(-a, y0, -Mz + d); u = new V3(-1, 0, 0); break; default: p = new V3(-Mx + d, y0, a); u = new V3(0, 0, 1); break; }
            m.Pano(p, p + new V3(0, y1 - y0, 0), p + u * (b - a), paso, q);
        }
        void Cuarto()
        {
            PintaHub piso = Q(Piso, CapaHub.Baldosa, 0.42f); float a = MedidasHub.PistaX0 - 0.16f, b = MedidasHub.PistaX1 + 0.16f, c = MedidasHub.PistaZ0 - 0.16f, d = MedidasHub.PistaZ1 + 0.16f;
            Suelo(-Mx, -Mz, a, Mz, 0f, 0.4f, piso); Suelo(b, -Mz, Mx, Mz, 0f, 0.4f, piso); Suelo(a, -Mz, b, c, 0f, 0.4f, piso); Suelo(a, d, b, Mz, 0f, 0.4f, piso);
            for (int e = 0; e < 4; e++)
            {
                float w = e % 2 == 0 ? Mx : Mz; uint color = e == 3 ? MuroBarra : e == 0 ? 0x2C2634u : Muro; Pared(e, -w, w, 1.16f, Al, 0f, Q(color, CapaHub.Ladrillo, 0.5f)); Pared(e, -w, w, 0.16f, 1.12f, 0.03f, Q(PintaHub.Mezcla(color, MaderaOsc, 0.6f), CapaHub.Madera, 0.6f));
                Zocalo(e, w, 0f, 0.16f, 0.06f, Q(Negro)); Zocalo(e, w, 1.10f, 1.17f, 0.07f, Q(0x5A4634, CapaHub.Madera)); Zocalo(e, w, Al - 0.22f, Al, 0.10f, Q(0x201C26)); Zocalo(e, w, Al - 0.26f, Al - 0.22f, 0.12f, Luz(e == 1 ? Ambar : e == 3 ? Cian : Rosa, 0.6f, EfectoHub.Tira + e * 0.2f));
            }
            m.Pano(new V3(-Mx, Al, Mz), new V3(-Mx, Al, -Mz), new V3(Mx, Al, Mz), 1.2f, Q(Techo, CapaHub.Concreto, 0.3f));
        }
        void Zocalo(int e, float w, float y0, float y1, float d, PintaHub q)
        { switch (e) { case 0: m.Caja(-w, y0, Mz - d, w, y1, Mz, q, 28); break; case 1: m.Caja(Mx - d, y0, -w, Mx, y1, w, q, 13); break; case 2: m.Caja(-w, y0, -Mz, w, y1, -Mz + d, q, 44); break; default: m.Caja(-Mx, y0, -w, -Mx + d, y1, w, q, 14); break; } }

        void Pista()
        {
            float x0 = MedidasHub.PistaX0, x1 = MedidasHub.PistaX1, z0 = MedidasHub.PistaZ0, z1 = MedidasHub.PistaZ1; m.CaraUv(new V3(x0, 0.012f, z0), new V3(x0, 0.012f, z1), new V3(x1, 0.012f, z1), new V3(x1, 0.012f, z0), Luz(0xFFFFFF, 1f, EfectoHub.Pista));
            PintaHub b = Q(0x55525E, CapaHub.Metal); m.Caja(x0 - 0.18f, 0f, z0 - 0.18f, x0, 0.03f, z1 + 0.18f, b, 11); m.Caja(x1, 0f, z0 - 0.18f, x1 + 0.18f, 0.03f, z1 + 0.18f, b, 11); m.Caja(x0, 0f, z0 - 0.18f, x1, 0.03f, z0, b, 56); m.Caja(x0, 0f, z1, x1, 0.03f, z1 + 0.18f, b, 56);
            foreach (CajaHub c in MedidasHub.Solidos) if (c.Id == "columna")
                {
                    float r = 0.03f; m.Blanda(c.X0, 0f, c.Z0, c.X1, c.Y1, c.Z1, 0.05f, Q(0x2B2733, CapaHub.Metal)); m.Caja(c.X0 - 0.05f, 0f, c.Z0 - 0.05f, c.X1 + 0.05f, 0.24f, c.Z1 + 0.05f, Q(Negro)); m.Caja(c.X0 - 0.05f, 3.9f, c.Z0 - 0.05f, c.X1 + 0.05f, 4.02f, c.Z1 + 0.05f, Q(Negro), 63);
                    for (int i = 0; i < 4; i++) { float x = i % 2 == 0 ? c.X0 : c.X1, z = i < 2 ? c.Z0 : c.Z1; m.Barra(new V3(x, 0.26f, z), new V3(x, 3.88f, z), r, 6, Luz(Violeta, 0.85f, EfectoHub.Tira + i * 0.11f)); }
                }
        }

        void Arriba()
        {
            // cercha cuadrada sobre la pista
            float x0 = -4.4f, x1 = 4.4f, z0 = -3.9f, z1 = 5f; Cercha(new V3(x0, 4.5f, z0), new V3(x1, 4.5f, z0)); Cercha(new V3(x0, 4.5f, z1), new V3(x1, 4.5f, z1)); Cercha(new V3(x0, 4.5f, z0), new V3(x0, 4.5f, z1)); Cercha(new V3(x1, 4.5f, z0), new V3(x1, 4.5f, z1));
            foreach (float x in new[] { x0, x1 }) foreach (float z in new[] { z0, z1 }) m.Barra(new V3(x, 4.6f, z), new V3(x, Al, z), 0.015f, 5, Q(Metal, CapaHub.Metal)); m.Barra(new V3(x0, 4.6f, 0.6f), new V3(x1, 4.6f, 0.6f), 0.03f, 6, Q(Metal, CapaHub.Metal)); V3 bo = MedidasHub.Bola; m.Barra(new V3(bo.X, bo.Y + 0.44f, bo.Z), new V3(bo.X, 4.6f, bo.Z), 0.018f, 6, Q(Metal));
            foreach (V3 c in Cabezales) { m.Caja(c.X - 0.13f, c.Y + 0.12f, c.Z - 0.13f, c.X + 0.13f, c.Y + 0.24f, c.Z + 0.13f, Q(Negro), 63); m.Caja(c.X - 0.17f, c.Y - 0.05f, c.Z - 0.035f, c.X - 0.135f, c.Y + 0.14f, c.Z + 0.035f, Q(0x2A2730), 63); m.Caja(c.X + 0.135f, c.Y - 0.05f, c.Z - 0.035f, c.X + 0.17f, c.Y + 0.14f, c.Z + 0.035f, Q(0x2A2730), 63); }
            // ductos, vigas y cables
            for (int i = 0; i < 5; i++) { float z = -7.2f + i * 3.6f; m.Caja(-Mx, Al - 0.24f, z - 0.09f, Mx, Al, z + 0.09f, Q(0x211E29, CapaHub.Metal), 52); }
            Ducto(new V3(-13.78f, 4.72f, -5.6f), new V3(13.78f, 4.72f, -5.6f), 0.27f); Ducto(new V3(-9.6f, 4.55f, -5.6f), new V3(-9.6f, 4.55f, 8.82f), 0.21f); Ducto(new V3(9.8f, 4.55f, -5.6f), new V3(9.8f, 4.55f, 8.82f), 0.21f);
            for (int i = 0; i < 6; i++) { float x = Az(-12f, 12f), z = Az(-8f, 7f), l = Az(2f, 5f); List<V3> p = new List<V3>(); for (int k = 0; k <= 8; k++) { float t = k / 8f; p.Add(new V3(x + l * t, Al - 0.06f - 0.34f * 4f * t * (1f - t), z + Mate.Sen(t * 3f) * 0.3f)); } m.Tubo(p, 0.012f, 4, Q(0x0C0B10)); }
            // tachitos de luz fijos
            foreach (V3 p in new[] { new V3(-7f, 4.9f, -3f), new V3(7f, 4.9f, -2.4f), new V3(-7f, 4.9f, 6.6f), new V3(7.2f, 4.9f, 6.2f), new V3(0f, 4.9f, -7f) }) { m.Torno(p.X, p.Y, p.Z, 10, Q(Negro), false, 0.12f, -0.18f, 0.12f, 0.12f, 0f, 0.14f); m.Torno(p.X, p.Y, p.Z, 10, Luz(0xFFD9A0, 0.8f), false, 0f, -0.17f, 0.105f, -0.171f); }
        }
        void Cercha(V3 a, V3 b)
        {
            PintaHub q = Q(0x77747F, CapaHub.Metal); V3 d = b - a; float l = d.Largo; d = d * (1f / l); V3 s = new V3(d.Z, 0f, -d.X) * 0.11f, u = new V3(0f, 0.11f, 0f); for (int i = 0; i < 4; i++) { V3 o = s * (i % 2 == 0 ? 1f : -1f) + u * (i < 2 ? 1f : -1f); m.Barra(a + o, b + o, 0.018f, 5, q); }
            int n = (int)(l / 0.44f); for (int i = 0; i < n; i++) { V3 p = a + d * (l * i / n), r = a + d * (l * (i + 1) / n); float w = i % 2 == 0 ? 1f : -1f; for (int k = -1; k <= 1; k += 2) m.Barra(p + s * k + u * w, r + s * k - u * w, 0.010f, 4, q); m.Barra(p + s - u, r - s - u, 0.010f, 4, q); }
        }
        void Ducto(V3 a, V3 b, float r) { PintaHub q = Q(0x6A6874, CapaHub.Metal, 0.6f); m.Barra(a, b, r, 14, q); float l = V3.Dist(a, b); int n = (int)(l / 1.7f); for (int i = 1; i < n; i++) { V3 p = a + (b - a) * (i / (float)n), d = (b - a).Normal * 0.03f; m.Barra(p - d, p + d, r + 0.025f, 14, q.Por(0.8f)); } }

        void Puerta()
        {
            // marco, alfombra y zona de salida
            PintaHub q = Q(Negro, CapaHub.Metal); m.Caja(-1.5f, 0f, -Mz, -1.25f, 2.6f, -8.82f, q); m.Caja(1.25f, 0f, -Mz, 1.5f, 2.6f, -8.82f, q); m.Caja(-1.5f, 2.42f, -Mz, 1.5f, 2.66f, -8.82f, q, 63); m.Caja(-1.25f, 0f, -Mz, 1.25f, 2.42f, -8.97f, Q(0x05050A));
            m.Pano(new V3(-1.3f, 0.014f, -8.95f), new V3(-1.3f, 0.014f, -5.7f), new V3(1.3f, 0.014f, -8.95f), 0.3f, Q(0x7A1B2C, CapaHub.Tela, 1.6f)); foreach (float x in new[] { -1.3f, 1.22f }) m.Pano(new V3(x, 0.018f, -8.95f), new V3(x, 0.018f, -5.7f), new V3(x + 0.08f, 0.018f, -8.95f), 0.5f, Q(Bronce, CapaHub.Tela, 1.6f));
            float px0 = MedidasHub.PuertaX0, px1 = MedidasHub.PuertaX1, pz = MedidasHub.PuertaZ1; PintaHub l = Luz(Verde, 0.5f, EfectoHub.Puerta); m.Pano(new V3(px0, 0.016f, pz - 0.05f), new V3(px0, 0.016f, pz), new V3(px1, 0.016f, pz - 0.05f), 1f, l); m.Pano(new V3(px0, 0.016f, -Mz), new V3(px0, 0.016f, pz), new V3(px0 + 0.05f, 0.016f, -Mz), 1f, l); m.Pano(new V3(px1 - 0.05f, 0.016f, -Mz), new V3(px1 - 0.05f, 0.016f, pz), new V3(px1, 0.016f, -Mz), 1f, l);
            // letrero de salida
            m.En(0f, 2.78f, -8.8f, Mate.PI); m.Caja(-0.52f, 0f, 0f, 0.52f, 0.34f, 0.12f, Q(0x0F2A1C), 63); LetrasHub.Neon(m, "SALIDA", 0f, 0.08f, -0.02f, 0.18f, 0.014f, Luz(Verde, 1f, EfectoHub.Puerta)); m.Suelta();
            // jardineras flacas a los lados
            foreach (float x in new[] { -2.1f, 2.1f }) { m.Torno(x, 0f, -8.62f, 10, Q(0x2A2730), true, 0.2f, 0f, 0.26f, 0.5f, 0.22f, 0.5f, 0.2f, 0.44f, 0f, 0.44f); for (int i = 0; i < 11; i++) { float a = i * 2.4f, h = Az(0.5f, 1.05f), o = Az(0.12f, 0.34f); V3 b = new V3(x, 0.44f, -8.62f), t = new V3(x + Mate.Cos(a) * o, 0.44f + h, Math.Max(-8.9f, -8.62f + Mate.Sen(a) * o)); Hoja_(b, t, 0.07f, 0x2F6B45); } }
        }
        void Hoja_(V3 a, V3 b, float w, uint c)
        {
            V3 d = b - a, s = new V3(d.Z, 0f, -d.X); if (s.Largo < 1e-3f) s = new V3(1, 0, 0); s = s.Normal * w; V3 k = a + d * 0.55f + new V3(0, d.Y * 0.12f, 0); PintaHub q = Q(PintaHub.Mezcla(c, 0x9BD07A, Az() * 0.35f)); m.Cara(a, k - s, b, k + s, q); m.Cara(a, k + s, b, k - s, q);
        }

        // ---------- piezas chicas ----------
        void Vaso(float x, float y, float z, uint liquido, float lleno = 0.7f, float r = 0.036f, float h = 0.13f) { m.Torno(x, y, z, 8, Q(0xBFD6DE), true, 0f, 0.004f, r * 0.8f, 0.004f, r, h, r * 0.9f, h, r * 0.85f, h * lleno); m.Torno(x, y, z, 8, Luz(liquido, 0.18f), true, r * 0.86f, h * lleno, 0f, h * lleno + 0.002f); }
        void VasoRojo(float x, float y, float z) { m.Torno(x, y, z, 9, Q(0xD8332B), true, 0f, 0.002f, 0.032f, 0.002f, 0.046f, 0.12f); m.Torno(x, y, z, 9, Q(0xF7F2EA), true, 0.046f, 0.12f, 0.04f, 0.118f, 0.034f, 0.04f, 0f, 0.04f); }
        void Botella(float x, float y, float z, uint vidrio, uint etiqueta, int tipo, float luz = 0.06f)
        {
            PintaHub v = Luz(vidrio, luz), e = Q(etiqueta), t = Q(PintaHub.Mezcla(etiqueta, Negro, 0.6f)); switch (tipo % 4)
            {
                case 0: m.Torno(x, y, z, 7, v, true, 0f, 0f, 0.042f, 0f, 0.042f, 0.05f); m.Torno(x, y, z, 7, e, true, 0.043f, 0.05f, 0.043f, 0.15f); m.Torno(x, y, z, 7, v, true, 0.042f, 0.15f, 0.04f, 0.2f, 0.015f, 0.26f, 0.014f, 0.31f); m.Torno(x, y, z, 6, t, true, 0.017f, 0.3f, 0.017f, 0.335f, 0f, 0.336f); break;
                case 1: m.Torno(x, y, z, 7, v, true, 0f, 0f, 0.05f, 0f, 0.052f, 0.04f); m.Torno(x, y, z, 7, e, true, 0.053f, 0.04f, 0.053f, 0.12f); m.Torno(x, y, z, 7, v, true, 0.052f, 0.12f, 0.045f, 0.16f, 0.018f, 0.2f, 0.017f, 0.24f); m.Torno(x, y, z, 6, t, true, 0.022f, 0.235f, 0.022f, 0.275f, 0f, 0.276f); break;
                case 2: m.Torno(x, y, z, 4, v, false, 0f, 0f, 0.055f, 0f, 0.055f, 0.045f); m.Torno(x, y, z, 4, e, false, 0.0565f, 0.045f, 0.0565f, 0.14f); m.Torno(x, y, z, 4, v, false, 0.055f, 0.14f, 0.05f, 0.19f, 0.016f, 0.22f, 0.016f, 0.26f); m.Torno(x, y, z, 6, t, true, 0.02f, 0.255f, 0.02f, 0.295f, 0f, 0.296f); break;
                default: m.Torno(x, y, z, 7, v, true, 0f, 0f, 0.033f, 0f, 0.034f, 0.05f); m.Torno(x, y, z, 7, e, true, 0.035f, 0.05f, 0.035f, 0.115f); m.Torno(x, y, z, 7, v, true, 0.034f, 0.115f, 0.03f, 0.15f, 0.013f, 0.2f, 0.013f, 0.23f); m.Torno(x, y, z, 6, t, true, 0.015f, 0.225f, 0.015f, 0.242f, 0f, 0.243f); break;
            }
        }
        static readonly uint[] Vidrios = { 0x2E7D46, 0x7A4316, 0xD8EEF2, 0x8A1F3C, 0x3A6FC0, 0xD9A23A, 0x5B2A7A, 0xE8E2CE }, Etiquetas = { 0xF1E7D2, 0xD6423B, 0xFDB43A, 0x2B5FC4, 0x17151C, 0xE76F51, 0x3E7F63 };
        void BotellaAlAzar(float x, float y, float z, float luz = 0.10f) { Botella(x, y, z, Vidrios[(int)(Az() * 7.99f)], Etiquetas[(int)(Az() * 6.99f)], (int)(Az() * 3.99f), luz); }
        /// <summary>Lámina del atlas pegada en un plano: centro, tamaño, rumbo hacia donde da la espalda y ladeo.</summary>
        static void Lamina(MallaHub m, string id, float x, float y, float z, float w, float h, float rumbo, float ladeo = 0f, bool gris = false, float luz = 0f, float sale = 0.006f)
        {
            float[] u = AtlasHub.Uv(id); if (u == null) return; m.En(x, y, z, rumbo).Ladear(ladeo); PintaHub q = new PintaHub(gris ? 0x8A8894u : 0xFFFFFFu, CapaHub.Foto); q.Efecto = gris ? EfectoHub.Gris : 0f; q.Luz = luz; V3 n = new V3(0, 0, -1); w *= 0.5f; h *= 0.5f;
            int a = m.Ver(new V3(-w, -h, -sale), n, q, u[0], u[1]); m.Ver(new V3(-w, h, -sale), n, q, u[0], u[3]); m.Ver(new V3(w, h, -sale), n, q, u[2], u[3]); m.Ver(new V3(w, -h, -sale), n, q, u[2], u[1]); m.T(a, a + 1, a + 2); m.T(a, a + 2, a + 3); m.Suelta();
        }
        /// <summary>Lámina acostada mirando hacia arriba.</summary>
        void Servilleta(string id, float x, float y, float z, float w, float h, float giro)
        { float[] u = AtlasHub.Uv(id); PintaHub q = new PintaHub(0xFFFFFF, CapaHub.Foto); V3 n = new V3(0, 1, 0); m.En(x, y, z, giro); w *= 0.5f; h *= 0.5f; int a = m.Ver(new V3(-w, 0.003f, -h), n, q, u[0], u[1]); m.Ver(new V3(-w, 0.003f, h), n, q, u[0], u[3]); m.Ver(new V3(w, 0.003f, h), n, q, u[2], u[3]); m.Ver(new V3(w, 0.003f, -h), n, q, u[2], u[1]); m.T(a, a + 1, a + 2); m.T(a, a + 2, a + 3); m.Suelta(); }
        void Cuadro(string id, float x, float y, float z, float w, float h, float rumbo, uint marco, float ladeo = 0f, float g = 0.035f) { m.En(x, y, z, rumbo).Ladear(ladeo); m.Caja(-w * 0.5f - g, -h * 0.5f - g, -0.03f, w * 0.5f + g, h * 0.5f + g, 0f, Q(marco, CapaHub.Madera), 31); m.Suelta(); Lamina(m, id, x, y, z, w, h, rumbo, ladeo, false, 0f, 0.034f); }
        void Letrero(string t, float x, float y, float z, float rumbo, float alto, uint color, float fase, float anchoMax, bool placa = true)
        {
            float w; LetrasHub.Trazos(t, alto, out w); if (w > anchoMax) w = anchoMax; m.En(x, y, z, rumbo); if (placa) m.Blanda(-w * 0.5f - alto * 0.4f, -alto * 0.36f, 0.03f, w * 0.5f + alto * 0.4f, alto * 1.36f, 0.08f, 0.02f, Q(0x120F18)); LetrasHub.Neon(m, t, 0f, 0f, 0f, alto, alto * 0.045f, Luz(color, 1f, EfectoHub.Neon + fase), anchoMax);
            for (int s = -1; s <= 1; s += 2) m.Barra(new V3(s * w * 0.4f, alto * 0.5f, 0.03f), new V3(s * w * 0.4f, alto * 0.5f, 0.12f), 0.01f, 5, Q(Metal)); m.Suelta();
        }

        /// <summary>Código de la sala en neón: una vez en la pantalla del DJ y otra sobre la puerta.</summary>
        public static MallaHub Codigo(string codigo)
        {
            MallaHub c = new MallaHub(); if (string.IsNullOrEmpty(codigo)) return c.Cerrar(); string t = "SALA " + codigo;
            c.En(0f, 3.02f, 8.62f); LetrasHub.Neon(c, t, 0f, 0f, 0f, 0.36f, 0.017f, Luz(Cian, 1f, EfectoHub.Neon + 0.35f), 5f); c.En(0f, 3.4f, -8.86f, Mate.PI); LetrasHub.Neon(c, t, 0f, 0f, 0f, 0.42f, 0.019f, Luz(Cian, 1f, EfectoHub.Neon + 0.7f), 5f); return c.Cerrar();
        }
        public const int MuroColumnas = 10;
        /// <summary>Dónde va la foto i del muro (centro, en metros locales).</summary>
        public static V3 LugarFoto(int i) { int f = i / MuroColumnas, c = i % MuroColumnas; return new V3(Mx - 0.075f, 2.72f - f * 0.83f, 5.0f - c * 0.87f); }          // tres filas de diez, más juntas para caber en el tablero de siempre: 29 finales (caben 30)
        /// <summary>El muro de los finales: los que tiene, a color; los que faltan, en gris y con un signo de pregunta.</summary>
        public static MallaHub Fotos(Func<string, bool> tiene)
        {
            MallaHub f = new MallaHub(); f.Sombra = Tapado; uint s = 9; for (int i = 0; i < AtlasHub.Finales.Length; i++)
            {
                V3 p = LugarFoto(i); s = s * 1664525u + 1013904223u; float g = ((s >> 9 & 1023) / 1023f - 0.5f) * 0.14f; string id = AtlasHub.Finales[i]; bool si = tiene != null && tiene(id); f.En(p.X, p.Y, p.Z, Mate.PI * 0.5f).Ladear(g); f.Caja(-0.33f, -0.40f, -0.012f, 0.33f, 0.36f, 0f, Q(si ? 0xF7F2E6u : 0x8C8794u), 31);
                f.Caja(-0.05f, 0.33f, -0.018f, 0.05f, 0.40f, -0.01f, Q(si ? Ambar : 0x6A6672u), 31); f.Suelta(); Lamina(f, id, p.X, p.Y, p.Z, 0.58f, 0.58f, Mate.PI * 0.5f, g, !si, si ? 0.05f : 0f, 0.016f);
                if (!si) { f.En(p.X, p.Y, p.Z, Mate.PI * 0.5f).Ladear(g); LetrasHub.Neon(f, "?", 0f, -0.13f, -0.03f, 0.26f, 0.018f, Q(0xE9E4F0)); f.Suelta(); }
            }
            return f.Cerrar();
        }
    }
}
