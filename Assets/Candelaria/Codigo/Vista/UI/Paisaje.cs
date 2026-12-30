using System;

namespace Cande.Vista
{
    /// <summary>El fondo del menú: Candelaria a las 4 y tanto, de noche, con la reja del destino al fondo. C# puro.</summary>
    public static class Paisaje
    {
        static float Az(ref uint s) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (s & 0xFFFF) / 65535f; }
        static float Lomo(float x, float a, float f) { return Mate.Sen(x * 0.0041f * f + a) * 0.5f + Mate.Sen(x * 0.0097f * f + a * 2.3f) * 0.3f + Mate.Sen(x * 0.021f * f + a * 0.7f) * 0.12f; }

        public static void Cielo(Trazos t, float w, float h)
        {
            t.Degradado(0f, 0f, w, h * 0.45f, Tinta.Hex("#03020f"), Tinta.Hex("#0b0f2a")); t.Degradado(0f, h * 0.45f, w, h * 0.35f, Tinta.Hex("#0b0f2a"), Tinta.Hex("#3a2440")); t.Rect(0f, h * 0.78f, w, h * 0.22f, Tinta.Hex("#15131a"));
            uint s = 77u; for (int i = 0; i < 150; i++) { float x = Az(ref s) * w, y = Az(ref s) * Az(ref s) * h * 0.6f, r = 0.7f + Az(ref s) * 1.3f; t.Circulo(x, y, r, new Tinta(255, 250, 230, (int)(70 + Az(ref s) * 170))); }
            float lx = w * 0.56f, ly = h * 0.15f; t.Halo(lx, ly, 150f, 150f, new Tinta(255, 236, 190, 60)); t.Circulo(lx, ly, 34f, new Tinta(255, 240, 206)); t.Circulo(lx - 10f, ly - 7f, 7f, new Tinta(232, 212, 172)); t.Circulo(lx + 11f, ly + 9f, 5f, new Tinta(232, 212, 172)); t.Circulo(lx + 8f, ly - 13f, 3.4f, new Tinta(232, 212, 172));
            Cerro(t, w, h * 0.60f, h * 0.12f, 1.1f, 0.8f, Tinta.Hex("#1b1838"), h); Cerro(t, w, h * 0.67f, h * 0.075f, 3.6f, 1.3f, Tinta.Hex("#131129"), h); s = 5u; for (int i = 0; i < 46; i++) { float x = Az(ref s) * w, y = h * (0.685f + Az(ref s) * 0.055f); t.Circulo(x, y, 1.3f + Az(ref s), new Tinta(255, 206, 120, (int)(90 + Az(ref s) * 130))); }
        }
        static void Cerro(Trazos t, float w, float y, float alto, float a, float f, Tinta c, float h) { const int k = 60; Tinta b = c.Claro(0.03f); for (int i = 0; i < k; i++) { float x0 = w * i / k, x1 = w * (i + 1) / k, y0 = y - Lomo(x0, a, f) * alto, y1 = y - Lomo(x1, a, f) * alto; t.Triangulo(x0, y0, x1, y1, x1, h * 0.8f, c, c, b); t.Triangulo(x0, y0, x1, h * 0.8f, x0, h * 0.8f, c, b, b); } }

        /// <summary>Calle, fachadas y pozos de luz. Lo quieto va aquí; el neón y los amigos van en Vivo.</summary>
        public static void Calle(Trazos t, float w, float h)
        {
            float so = h * 0.765f, ve = h * 0.815f; uint s = 91u;
            // edificios del fondo
            float x = w * 0.30f; for (int i = 0; x < w * 1.02f && i < 14; i++) { float an = 80f + Az(ref s) * 90f, al = 70f + Az(ref s) * 110f; Tinta c = i % 3 == 0 ? Tinta.Hex("#1d2036") : i % 3 == 1 ? Tinta.Hex("#241d30") : Tinta.Hex("#182630"); t.Degradado(x, so - al, an, al, c.Claro(0.05f), c.Oscuro(0.25f)); for (float vx = x + 12f; vx < x + an - 18f; vx += 23f) for (float vy = so - al + 14f; vy < so - 24f; vy += 29f) if (Az(ref s) < 0.34f) t.RectRedondo(vx, vy, 11f, 15f, 1.5f, Tinta.Hex("#c99a58").Con(0.5f + Az(ref s) * 0.4f)); else t.RectRedondo(vx, vy, 11f, 15f, 1.5f, new Tinta(10, 10, 20, 150)); x += an + 6f; }
            // la disco
            float dx = w * 0.655f, dw = w * 0.325f, dy = h * 0.40f; t.Sombra(dx, dy + 20f, dw, so - dy - 10f, 8f, 40f, new Tinta(0, 0, 0, 150)); t.Degradado(dx, dy, dw, so - dy, Tinta.Hex("#3a2336"), Tinta.Hex("#5a2f3a"));
            for (int f = 0; f < 15; f++) for (float bx = dx + (f % 2) * 17f; bx < dx + dw - 8f; bx += 34f) { float by = dy + 10f + f * 22.6f; if (by > so - 10f) break; t.RectRedondo(bx + 1.5f, by, Math.Min(30f, dx + dw - bx - 3f), 18f, 2f, new Tinta(255, 190, 160, 9 + (int)(Az(ref s) * 13f))); }
            t.RectRedondo(dx - 12f, dy - 12f, dw + 24f, 22f, 4f, Tinta.Hex("#241723")); t.RectRedondo(dx - 12f, dy - 12f, dw + 24f, 5f, 2f, Tinta.Hex("#5b3a50"));
            float px = dx + dw * 0.5f - 62f, py = so - 158f; t.RectRedondo(px - 12f, py - 12f, 148f, 172f, 6f, Tinta.Hex("#1d1119")); t.Degradado(px, py, 124f, 158f, Tinta.Hex("#ff9a4a"), Tinta.Hex("#7a2c4a")); t.Rect(px + 60f, py, 4f, 158f, Tinta.Hex("#1d1119")); t.Halo(px + 62f, py + 80f, 190f, 150f, new Tinta(255, 150, 80, 70));
            for (int i = 0; i < 6; i++) { float a = dx + dw * 0.5f - 132f + i * 44f; t.Convexo(i % 2 == 0 ? Tinta.Hex("#c83c4a") : Tinta.Hex("#f3e4cc"), i % 2 == 0 ? Tinta.Hex("#8f2738") : Tinta.Hex("#bfa990"), a + 10f, py - 44f, a + 54f, py - 44f, a + 46f, py - 10f, a + 2f, py - 10f); }
            for (int q = 0; q < 2; q++) { float ax = q == 0 ? dx + 26f : dx + dw - 100f; t.RectRedondo(ax, so - 122f, 74f, 62f, 4f, Tinta.Hex("#1a1019")); t.Degradado(ax + 5f, so - 117f, 64f, 52f, Tinta.Hex("#aa8a55"), Tinta.Hex("#6b4a38")); t.Rect(ax + 35f, so - 117f, 4f, 52f, Tinta.Hex("#1a1019")); }
            // vereda y calle
            t.Degradado(0f, so, w, ve - so, Tinta.Hex("#2b3040"), Tinta.Hex("#1c2130")); for (float vx = -20f; vx < w; vx += 78f) t.Linea(vx + 16f, so, vx, ve, 1.4f, new Tinta(8, 10, 18, 120)); t.Rect(0f, ve, w, 5f, Tinta.Hex("#454a5c")); t.Degradado(0f, ve + 5f, w, h - ve, Tinta.Hex("#1f1c22"), Tinta.Hex("#121016"));
            for (float vx = 30f; vx < w; vx += 190f) t.Convexo(Tinta.Hex("#8a6428"), vx, h * 0.915f, vx + 96f, h * 0.915f, vx + 88f, h * 0.928f, vx - 10f, h * 0.928f);
            // luz calida en el suelo
            t.Halo(dx + dw * 0.5f, so + 26f, dw * 0.8f, 74f, new Tinta(255, 160, 80, 120)); Foco(t, w * 0.505f, so, h, 1f); t.Degradado(0f, 0f, w * 0.5f, h, new Tinta(5, 4, 14, 190), new Tinta(5, 4, 14, 0), new Tinta(5, 4, 14, 0), new Tinta(5, 4, 14, 190));
        }
        static void Foco(Trazos t, float x, float so, float h, float k)
        {
            float al = h * 0.43f, l = x + 62f; Tinta p = Tinta.Hex("#0f0d16"); t.Triangulo(l, so - al + 8f, l - 150f, so + 40f, l + 150f, so + 40f, new Tinta(255, 206, 120, (int)(80 * k)), new Tinta(255, 206, 120, 0), new Tinta(255, 206, 120, 0)); t.Halo(l, so + 30f, 210f, 46f, new Tinta(255, 190, 96, (int)(150 * k)));
            t.Linea(x, so + 8f, x, so - al, 8f, p); t.Curva(x, so - al, x, so - al - 24f, x + 30f, so - al - 20f, l, so - al, 6f, p); t.RectRedondo(l - 22f, so - al - 5f, 44f, 10f, 4f, p); t.Halo(l, so - al + 6f, 46f, 34f, new Tinta(255, 220, 140, 200)); t.Elipse(l, so - al + 6f, 15f, 5f, Tinta.Hex("#fff0b8"));
        }

        static readonly float[] trazo = new float[32];
        /// <summary>El letrero de neón (una palmatoria) y los amigos saliendo. k = brillo del neón 0..1.</summary>
        public static void Vivo(Trazos t, float w, float h, float s, float k, FichaJugable[] f)
        {
            float so = h * 0.765f, dx = w * 0.655f, dw = w * 0.325f, dy = h * 0.40f, cx = dx + dw * 0.5f, cy = dy - 74f; Tinta rosa = Tinta.Mezcla(Tinta.Hex("#5a2440"), Tinta.Hex("#ff5fa2"), k), am = Tinta.Mezcla(Tinta.Hex("#5a3a1a"), Tinta.Hex("#ffd36a"), k);
            t.Halo(cx, cy + 8f, 210f, 130f, new Tinta(255, 95, 162, (int)(95 * k))); t.RectRedondo(cx - 21f, cy - 6f, 42f, 66f, 7f, rosa.Con(0.16f)); t.Marco(cx - 21f, cy - 6f, 42f, 66f, 7f, 5f, rosa); t.Linea(cx - 46f, cy + 62f, cx + 46f, cy + 62f, 5f, rosa); t.Arco(cx + 50f, cy + 50f, 13f, 5f, -120f, 120f, rosa); float ll = Mate.Sen(s * 5f) * 3f; t.Curva(cx, cy - 10f, cx - 20f, cy - 28f, cx - 6f + ll, cy - 44f, cx + ll, cy - 64f, 5f, am); t.Curva(cx, cy - 10f, cx + 20f, cy - 28f, cx + 8f + ll, cy - 44f, cx + ll, cy - 64f, 5f, am); t.Halo(cx, cy - 34f, 56f, 56f, new Tinta(255, 211, 106, (int)(110 * k)));
            for (int i = 0; i < 5; i++) { float a = i * 1.256f + s * 0.2f; t.Linea(cx - 92f + i * 5f, cy - 28f + i * 19f, cx - 64f, cy - 20f + i * 17f, 3.4f, am.Con(0.6f + 0.4f * Mate.Sen(a * 3f))); t.Linea(cx + 92f - i * 5f, cy - 28f + i * 19f, cx + 70f, cy - 20f + i * 17f, 3.4f, am.Con(0.6f + 0.4f * Mate.Cos(a * 3f))); }
            if (f == null) return; for (int i = 0; i < f.Length; i++) { if (f[i] == null) continue; float x = w * (0.475f + i * 0.108f), paso = Mate.Sen(s * 2.2f + i * 1.9f), y = so - 34f + (i % 2) * 34f; t.Elipse(x, y + 92f, 46f, 9f, new Tinta(4, 3, 10, 130)); t.Guardar(); t.Mover(x + paso * 5f, y); t.Girar(paso * 4f); Monito(t, f[i], s + i * 1.7f, paso); t.Volver(); }
        }
        // cuerpo entero en chico: patas flacas, brazos de fideo
        static void Monito(Trazos t, FichaJugable f, float s, float paso)
        {
            Tinta p = Tinta.Hex(f.ColorPelaje), q = p.Oscuro(0.3f), z = Tinta.Hex(f.ColorSecundario); t.Curva(-9f, 48f, -11f, 62f, -13f - paso * 4f, 70f, -13f - paso * 5f, 84f, 8f, q); t.Curva(9f, 48f, 11f, 62f, 13f - paso * 4f, 70f, 13f - paso * 5f, 84f, 8f, q); t.Elipse(-17f - paso * 5f, 88f, 12f, 6f, z.Oscuro(0.2f)); t.Elipse(17f - paso * 5f, 88f, 12f, 6f, z.Oscuro(0.2f));
            t.Curva(-20f, 22f, -40f, 30f, -38f - paso * 6f, 44f, -30f - paso * 8f, 54f, 8f, q); t.Curva(20f, 22f, 42f, 24f, 40f + paso * 6f, 10f, 46f + paso * 8f, 0f, 8f, q); t.Circulo(-30f - paso * 8f, 56f, 7f, p); t.Circulo(46f + paso * 8f, -2f, 7f, p);
            t.Pelusa(0f, 32f, 21f, 25f, 2.4f, -0.1f, 34, 4.6f, f.Indice + 3, p, q, 0f); t.Huevo(0f, 32f, 21f, 25f, 2.4f, -0.1f, p, q); t.Huevo(0f, 36f, 12f, 17f, 2.3f, 0f, z, z.Oscuro(0.2f)); Retrato.Dibujar(t, f, 0f, -14f, 34f, s, Retrato.Gesto.Normal, false);
        }
    }
}
