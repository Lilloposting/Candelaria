using System;

namespace Cande.Vista
{
    /// <summary>
    /// Cara de un amigo. Lo normal es su foto en 3D (FotoDe: la saca Fotos con el modelo de verdad). El dibujo con triángulos es solo el respaldo mientras
    /// la foto no está o si no hay sistema de monitos; usa los mismos colores de pelo y las mismas prendas que el modelo. C# puro.
    /// </summary>
    public static class Retrato
    {
        public enum Gesto { Normal, Hablando, Botado, Muerto, Feliz, Asustado, Dormido }
        [Flags] enum Cosa { Nada = 0, Jockey = 1, Gorro = 2, Corona = 4, Audifonos = 8, Cabezal = 16, Bufanda = 32, Corbata = 64, Plumon = 128, Pinganillo = 256, Capa = 512, Reposera = 1024, Delantal = 2048, Chaleco = 4096, Papel = 8192, Skip = 16384, Colador = 32768, Pano = 65536, Pulsera = 131072, Pelota = 262144, Vaso = 524288, Caja = 1048576, Aceite = 2097152, Cuello = 4194304, Mechon = 8388608, Capucha = 16777216 }
        enum Pelo { Corto, Largo, Mullet, Chascon, Olla, Atras, Tuna, Mechones, Remolino, Lado, Tapado }

        static bool Hay(string s, string q) { return s.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0; }
        static Cosa Cosas(FichaJugable f)
        {
            string a = f.Accesorio; Cosa c = Cosa.Nada;
            if (Hay(a, "jockey")) c |= Cosa.Jockey; if (Hay(a, "gorro") && !Hay(a, "perdido")) c |= Cosa.Gorro; if (Hay(a, "corona")) c |= Cosa.Corona; if (Hay(a, "aud") && Hay(a, "fonos")) c |= Cosa.Audifonos; if (Hay(a, "cabezal")) c |= Cosa.Cabezal;
            if (Hay(a, "bufanda")) c |= Cosa.Bufanda; if (Hay(a, "corbata")) c |= Cosa.Corbata; if (Hay(a, "plum")) c |= Cosa.Plumon; if (Hay(a, "pinganillo")) c |= Cosa.Pinganillo; if (Hay(a, "capa ")) c |= Cosa.Capa; if (Hay(a, "reposera")) c |= Cosa.Reposera;
            if (Hay(a, "delantal")) c |= Cosa.Delantal; if (Hay(a, "chaleco")) c |= Cosa.Chaleco; if (Hay(a, "papel")) c |= Cosa.Papel; if (Hay(a, "SKIP")) c |= Cosa.Skip; if (Hay(a, "colador")) c |= Cosa.Colador; if (Hay(a, "paño") || Hay(a, "pano ")) c |= Cosa.Pano; if (Hay(a, "pulsera")) c |= Cosa.Pulsera;
            if (Hay(a, "pelota")) c |= Cosa.Pelota; if (Hay(a, "vaso") || Hay(a, "piscola")) c |= Cosa.Vaso; if (Hay(a, "caja")) c |= Cosa.Caja; if (Hay(a, "aceite")) c |= Cosa.Aceite;
            switch (f.Id) { case "tala": case "tuto": c = c & ~Cosa.Audifonos | Cosa.Cuello; break; case "pablo": c = c & ~Cosa.Gorro | Cosa.Mechon; break; case "ilabaca": c = c & ~Cosa.Gorro | Cosa.Capucha; break; case "palacios": c &= ~Cosa.Plumon; break; } return c;
        }
        static Pelo Peinado(FichaJugable f, Cosa c)
        {
            string p = f.Pelo; if ((c & (Cosa.Jockey | Cosa.Gorro | Cosa.Cabezal | Cosa.Capucha)) != 0) return Pelo.Tapado; switch (f.Id) { case "prato": return Pelo.Tuna; case "facuse": return Pelo.Tuna; case "tuto": case "lillo": case "cleme": return Pelo.Chascon; case "tala": return Pelo.Mechones; case "abdo": case "beals": case "pascal": case "pedro": return Pelo.Lado; case "tfer": case "ian": case "vicho": return Pelo.Atras; }
            if (Hay(p, "mullet")) return Pelo.Mullet; if (p == "largo") return Pelo.Largo; if (Hay(p, "bowl") || Hay(p, "olla")) return Pelo.Olla; if (Hay(p, "tunazo") || Hay(p, "parado al medio")) return Pelo.Tuna; if (Hay(p, "antenas") || Hay(p, "mechones")) return Pelo.Mechones;
            if (Hay(p, "chasc") || Hay(p, "desordenado") || Hay(p, "despeinado")) return Pelo.Chascon; if (Hay(p, "atrás") || Hay(p, "atras")) return Pelo.Atras; if (Hay(p, "remolino")) return Pelo.Remolino; if (Hay(p, "por un lado") || Hay(p, "aplastado")) return Pelo.Lado; return Pelo.Corto;
        }
        // los mismos colores del modelo 3D (Rasgos.Amigo del módulo de monitos)
        static readonly string[] pelos = { "lillo", "#7a3f1b", "camilo", "#c9a262", "cleme", "#e8d9a8", "facuse", "#2a211c", "ian", "#6b4527", "jadre", "#16254a", "kevin", "#8a5a2b", "maluk", "#2a211c", "oriol", "#6b4527", "pablo", "#3b2a1c", "palacios", "#ffe066", "pascal", "#8a5a30", "pedro", "#222a3a", "pepo", "#2a211c", "prato", "#8c5a3c", "risv", "#6f141b", "tala", "#3a2a18", "tfer", "#8a4b2a", "tuto", "#3e4a2c", "valde", "#10224c", "vicho", "#2a211c" };
        static Tinta ColorPelo(FichaJugable f, Tinta piel)
        {
            for (int i = 0; i < pelos.Length; i += 2) if (pelos[i] == f.Id) return Tinta.Hex(pelos[i + 1]);
            string p = f.Pelo; if (Hay(p, "claro")) return new Tinta(201, 162, 98); if (Hay(p, "castaño")) return new Tinta(107, 69, 39); if (Hay(p, "negro") || Hay(p, "oscuro")) return new Tinta(42, 33, 28);
            return Tinta.Mezcla(piel, new Tinta(12, 8, 10), 0.52f);
        }
        static uint Semilla(string id) { uint h = 2166136261u; for (int i = 0; i < id.Length; i++) h = (h ^ id[i]) * 16777619u; return h; }
        static float Az(ref uint s) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (s & 0xFFFF) / 65535f; }

        // ---------- foto 3D ----------
        /// <summary>Ficha → número de su foto para Trazos.Foto; -1 si viene en camino, -2 si no va a haber. Lo pone Fotos.</summary>
        public static Func<FichaJugable, int> FotoDe;
        /// <summary>Lo mismo, con el modelo moviéndose (uno solo a la vez).</summary>
        public static Func<FichaJugable, int> VivoDe;
        /// <summary>La última cara salió de respaldo: hay que repintar cuando llegue la foto. Lo lee y lo apaga Lienzo.</summary>
        internal static bool Espera;
        /// <summary>El color liso que queda detrás del monito en su foto.</summary>
        public static Tinta Fondo(FichaJugable f) { return f != null ? Tinta.Hex(f.ColorPelaje).Oscuro(0.62f) : new Tinta(44, 42, 50); }
        /// <summary>La foto llenando una tarjeta. false si todavía no está (y entonces hay que dibujar la de respaldo).</summary>
        internal static bool Tarjeta(Trazos t, FichaJugable f, float w, float h, float r, Tinta tinta) { int k = FotoDe != null ? FotoDe(f) : -2; if (k == -1) Espera = true; if (k < 0) return false; t.Foto(k, 0f, 0f, w, h, r, tinta, 1.02f); return true; }
        /// <summary>La foto en un círculo. El estado se cuenta con giro, tinta y un dibujito, porque la foto es una sola.</summary>
        static void Foto(Trazos t, FichaJugable f, int k, float cx, float cy, float r, float t0, Gesto g, bool cuerpo)
        {
            float R = r * (cuerpo ? 1.27f : 1.16f), y = cy + (cuerpo ? r * 0.16f : 0f), giro = g == Gesto.Botado ? 26f + Mate.Sen(t0 * 5f) * 7f : g == Gesto.Muerto ? 90f : g == Gesto.Dormido ? -16f : t0 > 0f ? Mate.Sen(t0 * 0.9f + (Semilla(f.Id) & 15)) * 2.6f : 0f, z = g == Gesto.Hablando ? 1.06f + 0.05f * Mate.Sen(t0 * 11f) : 1.06f; Tinta q = g == Gesto.Muerto ? new Tinta(128, 124, 150) : g == Gesto.Dormido ? new Tinta(150, 172, 226) : g == Gesto.Botado ? new Tinta(255, 206, 196) : new Tinta(255, 255, 255), b = Tinta.Hex(f.ColorPelaje);
            t.Guardar(); t.Mover(cx, y); t.Circulo(0f, 0f, R + r * 0.05f, b.Oscuro(0.25f)); t.Girar(giro); t.Foto(k, -R, -R, R * 2f, R * 2f, R, q, z, cuerpo ? 0.03f : -0.01f); t.Volver();
            float s = R * 0.42f; if (g == Gesto.Dormido) Iconos.Dibujar(t, "zzz", cx + R * 0.72f, y - R * 0.68f, s * 1.5f, new Tinta(170, 210, 255)); else if (g == Gesto.Muerto) { t.Circulo(cx + R * 0.68f, y + R * 0.62f, s * 0.8f, new Tinta(24, 20, 26)); Iconos.Dibujar(t, "calavera", cx + R * 0.68f, y + R * 0.62f, s * 1.15f, new Tinta(255, 200, 190)); }
            else if (g == Gesto.Botado) for (int i = 0; i < 3; i++) { float a = t0 * 2.4f + i * Mate.DosPI / 3f; t.Estrella(cx + Mate.Cos(a) * R * 0.86f, y - R * 0.72f + Mate.Sen(a) * R * 0.24f, 5, s * 0.42f, s * 0.18f, a * 57f, new Tinta(255, 214, 92)); }
        }

        /// <summary>Dibuja la cabeza centrada en cx, cy; r es más o menos medio ancho. t0 = tiempo en segundos (parpadeo, mirada). cuerpo = con hombros.</summary>
        public static void Dibujar(Trazos t, FichaJugable f, float cx, float cy, float r, float t0 = 0f, Gesto g = Gesto.Normal, bool cuerpo = true, bool detalle = true)
        {
            if (f == null) { Desconocido(t, cx, cy, r); return; } if (FotoDe != null) { int k = FotoDe(f); if (k >= 0) { Foto(t, f, k, cx, cy, r, t0, g, cuerpo); return; } if (k == -1) Espera = true; }
            uint s = Semilla(f.Id); Tinta piel = Tinta.Hex(f.ColorPelaje), seg = Tinta.Hex(f.ColorSecundario); if (g == Gesto.Muerto) { piel = Gris(piel); seg = Gris(seg); }
            Cosa co = detalle ? Cosas(f) : Cosa.Nada; Pelo pe = Peinado(f, co); Tinta pelo = ColorPelo(f, piel); if (g == Gesto.Muerto) pelo = Gris(pelo);
            float ancho = 1f; if (Hay(f.Silueta, "alto") || Hay(f.Silueta, "flaco") || Hay(f.Silueta, "largo") || Hay(f.Silueta, "pierna")) ancho = 0.92f; else if (Hay(f.Silueta, "redond") || Hay(f.Silueta, "macizo") || Hay(f.Silueta, "grandote") || Hay(f.Silueta, "cuadrad") || Hay(f.Silueta, "ancho")) ancho = 1.07f;
            float rx = 40f * ancho, ry = 45f, bob = g == Gesto.Muerto ? 0f : Mate.Sen(t0 * 1.7f + (s & 7)) * 1.1f, lad = g == Gesto.Muerto || g == Gesto.Dormido ? 14f : g == Gesto.Botado ? -12f : Mate.Sen(t0 * 0.9f + (s & 15)) * 3.2f;
            Tinta ar = piel.Claro(0.16f), ab = piel.Oscuro(0.2f), punta0 = piel.Claro(0.05f), punta1 = piel.Oscuro(0.3f);
            t.Guardar(); t.Mover(cx, cy); t.Escalar(r / 50f);
            if (cuerpo) Cuerpo(t, f, co, piel, seg, ancho, t0, s);
            t.Mover(0f, bob); t.Girar(lad);
            if (pe == Pelo.Mullet) { for (int i = 0; i < 9; i++) { float q = i / 4f - 1f; t.Curva(q * 34f, 14f, q * 40f, 30f, q * 46f, 40f, q * 42f + 4f, 56f - Math.Abs(q) * 6f, 11f, i % 2 == 0 ? pelo.Oscuro(0.15f) : pelo); } }
            if (pe == Pelo.Largo) for (int i = 0; i < 12; i++) { float q = i / 5.5f - 1f, l = q < 0f ? -1f : 1f; t.Curva(l * (20f + Math.Abs(q) * 10f), -26f, l * 50f, -20f + i % 3 * 5f, l * (48f + Math.Abs(q) * 4f), 24f, l * (30f + Math.Abs(q) * 16f), 58f - Math.Abs(q) * 8f, 12f, i % 2 == 0 ? pelo.Oscuro(0.12f) : pelo); }
            int me = detalle ? 62 : 40; float me2 = Mate.Sen(t0 * 2.1f) * 0.12f; t.Pelusa(0f, 0f, rx, ry, 2.35f, 0.13f, me, 6.4f, (int)(s & 0xFFFF), punta0.Oscuro(0.14f), punta1, me2); if (detalle) t.Pelusa(0f, 0f, rx - 1.6f, ry - 1.6f, 2.35f, 0.13f, me - 11, 5.6f, (int)(s >> 3 & 0xFFFF), piel.Claro(0.1f), piel.Oscuro(0.2f), me2);
            t.Huevo(0f, 0f, rx, ry, 2.35f, 0.13f, ar, ab);
            t.Halo(-12f, -26f, 26f, 15f, new Tinta(255, 255, 255, 46));
            if (detalle) for (int i = 0; i < 7; i++) { float q = -1.1f + i * 0.37f, x = q * 24f, y = 33f + Mate.Cos(q * 2f) * 4f; t.Curva(x - 3f, y - 3f, x - 1f, y + 1f, x + 1f, y + 1f, x + 3f, y - 2f, 1.3f, piel.Oscuro(0.3f).Con(0.55f)); }
            Cabello(t, pe, pelo, rx, ry, s);
            Ojos(t, piel, s, t0, g, rx);
            Boca(t, piel, s, t0, g);
            Encima(t, co, piel, seg, rx, ry, t0, g);
            t.Volver();
        }
        static Tinta Gris(Tinta c) { int l = (int)(c.Luz * 150f + 40f); return Tinta.Mezcla(c, new Tinta(l, l, l + 12), 0.82f); }

        static void Cuerpo(Trazos t, FichaJugable f, Cosa co, Tinta piel, Tinta seg, float ancho, float t0, uint s)
        {
            float a = 44f * ancho;
            if ((co & Cosa.Capa) != 0) t.Convexo(seg, seg.Oscuro(0.3f), -30f, 40f, 30f, 40f, 58f, 96f, -58f, 96f);
            if ((co & Cosa.Reposera) != 0) for (int i = 0; i < 5; i++) t.RectRedondo(-46f + i * 18.5f, 22f, 18f, 60f, 4f, i % 2 == 0 ? new Tinta(240, 90, 80) : new Tinta(250, 244, 226));
            t.Pelusa(0f, 88f, a, 44f, 2.6f, 0f, 26, 8f, (int)(s >> 8) & 0xFFFF, piel, piel.Oscuro(0.3f), 0f);
            t.Huevo(0f, 88f, a, 44f, 2.6f, 0f, piel.Oscuro(0.12f), piel.Oscuro(0.3f)); t.Huevo(0f, 94f, a * 0.58f, 38f, 2.4f, 0f, seg, seg.Oscuro(0.2f));
            t.Halo(0f, 50f, 40f, 12f, new Tinta(10, 6, 20, 110));
            if ((co & Cosa.Chaleco) != 0) { t.Convexo(new Tinta(58, 72, 92), -a, 58f, -14f, 50f, -20f, 100f, -a, 100f); t.Convexo(new Tinta(58, 72, 92), a, 58f, 14f, 50f, 20f, 100f, a, 100f); }
            if ((co & Cosa.Delantal) != 0) { t.RectRedondo(-22f, 58f, 44f, 44f, 6f, new Tinta(238, 230, 214)); t.Linea(-20f, 60f, -14f, 48f, 4f, new Tinta(238, 230, 214)); t.Linea(20f, 60f, 14f, 48f, 4f, new Tinta(238, 230, 214)); }
            if ((co & Cosa.Corbata) != 0) { t.Convexo(new Tinta(178, 34, 52), -7f, 50f, 7f, 50f, 4f, 60f, -4f, 60f); t.Convexo(new Tinta(178, 34, 52), new Tinta(120, 20, 40), -4f, 60f, 4f, 60f, 10f, 92f, 0f, 100f, -10f, 92f); }
            if ((co & Cosa.Bufanda) != 0) { t.RectRedondo(-36f, 40f, 72f, 15f, 7f, new Tinta(214, 52, 60)); t.RectRedondo(-36f, 45f, 72f, 5f, 2f, new Tinta(28, 62, 160)); t.RectRedondo(14f, 46f, 14f, 38f, 5f, new Tinta(214, 52, 60)); }
            if ((co & Cosa.Cuello) != 0) { t.ArcoE(0f, 40f, 34f, 18f, 7f, 10f, 170f, new Tinta(30, 28, 36), false); for (int l = -1; l <= 1; l += 2) { t.Circulo(l * 24f, 58f, 12f, new Tinta(40, 38, 48)); t.Anillo(l * 24f, 58f, 7f, 3f, new Tinta(230, 214, 150)); } }
            if ((co & Cosa.Papel) != 0) { t.Guardar(); t.Mover(0f, 76f); t.Girar(-6f); t.RectRedondo(-21f, -9f, 42f, 20f, 2f, new Tinta(250, 246, 232)); t.Linea(-15f, -3f, 15f, -3f, 2.4f, new Tinta(60, 60, 70)); t.Linea(-15f, 4f, 8f, 4f, 2.4f, new Tinta(60, 60, 70)); t.Volver(); }
            if ((co & Cosa.Pano) != 0) { t.Convexo(new Tinta(245, 240, 226), -40f, 52f, -18f, 48f, -14f, 88f, -38f, 90f); t.Linea(-37f, 78f, -16f, 76f, 3f, new Tinta(206, 70, 64)); t.Linea(-37f, 84f, -16f, 82f, 1.6f, new Tinta(206, 70, 64)); }
            if ((co & Cosa.Skip) != 0) { t.RectRedondo(18f, 58f, 24f, 36f, 6f, new Tinta(34, 34, 42)); t.Circulo(30f, 71f, 7f, new Tinta(236, 74, 66)); t.Linea(24f, 84f, 36f, 84f, 3f, new Tinta(200, 200, 210)); }
            if ((co & Cosa.Pelota) != 0) { t.Elipse(30f, 76f, 17f, 11f, -28f, new Tinta(176, 96, 52), new Tinta(120, 60, 34)); t.Linea(24f, 79f, 36f, 73f, 2f, new Tinta(250, 244, 226)); }
            if ((co & Cosa.Caja) != 0) { t.RectRedondo(12f, 60f, 32f, 28f, 3f, new Tinta(196, 148, 92)); t.RectRedondo(24f, 60f, 8f, 28f, 0f, new Tinta(232, 206, 150)); }
            if ((co & Cosa.Aceite) != 0) { t.RectRedondo(18f, 62f, 14f, 30f, 5f, new Tinta(178, 172, 44)); t.RectRedondo(22f, 52f, 6f, 12f, 2f, new Tinta(98, 110, 40)); }
            if ((co & Cosa.Vaso) != 0) { t.Convexo(new Tinta(120, 60, 30, 235), new Tinta(80, 36, 20, 235), 14f, 62f, 38f, 62f, 35f, 94f, 17f, 94f); t.RectRedondo(18f, 65f, 8f, 8f, 2f, new Tinta(230, 240, 250, 190)); }
            if ((co & Cosa.Colador) != 0) { t.Anillo(28f, 76f, 12f, 3f, new Tinta(170, 176, 188)); t.Circulo(28f, 76f, 9f, new Tinta(120, 126, 140, 120)); t.Linea(38f, 66f, 48f, 56f, 4f, new Tinta(60, 50, 48)); }
            if ((co & Cosa.Pulsera) != 0) t.RectRedondo(-42f, 80f, 14f, 7f, 3f, new Tinta(255, 206, 70));
        }

        // mechas de trazo redondo: se ven blandas, no como puntas
        static void Mecha(Trazos t, float x, float y, float dx, float dy, float g, Tinta c) { t.Curva(x, y, x + dx * 0.1f, y + dy * 0.55f, x + dx * 0.5f, y + dy * 0.95f, x + dx, y + dy, g, c); }
        static void Cabello(Trazos t, Pelo p, Tinta c, float rx, float ry, uint s)
        {
            Tinta c2 = c.Claro(0.13f); uint z = s;
            switch (p)
            {
                case Pelo.Tapado: return;
                case Pelo.Olla: t.Huevo(0f, -27f, rx * 1.1f, 22f, 2.8f, 0f, c2, c); t.RectRedondo(-rx * 1.09f, -30f, rx * 2.18f, 16f, 7f, c); t.Curva(-20f, -40f, -8f, -46f, 6f, -45f, 14f, -41f, 3.4f, c2.Claro(0.2f)); return;
                case Pelo.Largo: for (int i = 0; i < 9; i++) { float q = i / 4f - 1f; Mecha(t, q * 6f + 4f, -46f, q * 34f, 13f + Math.Abs(q) * 7f, 10f, i % 2 == 0 ? c : c2); } return;
                case Pelo.Tuna: for (int i = 0; i < 6; i++) { float x = -12f + i * 4.8f; Mecha(t, x, -38f, (i - 2.5f) * 2.4f, -23f + Math.Abs(i - 2.5f) * 3f, 8f, i % 2 == 0 ? c : c2); } return;
                case Pelo.Mechones: Casco(t, c, c2, rx, 9f, 8, ref z); t.Curva(-8f, -40f, -12f, -60f, -22f, -62f, -27f, -55f, 5f, c); t.Circulo(-27f, -55f, 4.6f, c2); t.Curva(8f, -40f, 12f, -60f, 22f, -62f, 27f, -55f, 5f, c); t.Circulo(27f, -55f, 4.6f, c2); return;
                case Pelo.Remolino: Casco(t, c, c2, rx, 9f, 9, ref z); t.ArcoE(3f, -54f, 11f, 10f, 6f, 140f, 420f, c); t.ArcoE(3f, -53f, 5f, 4.5f, 4.4f, 90f, 330f, c2); return;
                case Pelo.Atras: for (int i = 0; i < 9; i++) { float q = i / 4f - 1f; Mecha(t, q * rx * 0.72f - 3f, -35f + Math.Abs(q) * 9f, 13f, -13f + Math.Abs(q) * 5f, 10f, i % 2 == 0 ? c : c2); } return;
                case Pelo.Lado: for (int i = 0; i < 9; i++) { float q = i / 4f - 1f; Mecha(t, q * rx * 0.74f, -35f + Math.Abs(q) * 9f, -11f, -7f + q * 5f, 10f, i % 2 == 0 ? c : c2); } return;
                case Pelo.Chascon: for (int i = 0; i < 15; i++) { float q = (i - 7f) / 7f, a = Az(ref z) - 0.5f; Mecha(t, q * rx * 0.86f, -33f + Math.Abs(q) * 16f, q * 12f + a * 16f, -19f + Math.Abs(q) * 9f + a * 8f, 8.5f, i % 2 == 0 ? c : c2); } return;
                default: Casco(t, c, c2, rx, p == Pelo.Mullet ? 12f : 10f, 9, ref z); return;
            }
        }
        static void Casco(Trazos t, Tinta c, Tinta c2, float rx, float alto, int k, ref uint z)
        { for (int i = 0; i < k; i++) { float q = i * 2f / (k - 1) - 1f, a = Az(ref z) - 0.5f; Mecha(t, q * rx * 0.76f, -34f + Math.Abs(q) * 10f, q * 4f + a * 9f, -alto + Math.Abs(q) * 3f + a * 4f, 10f, i % 2 == 0 ? c : c2); } }

        static void Ojos(Trazos t, Tinta piel, uint s, float t0, Gesto g, float rx)
        {
            uint z = s * 7u + 3u; float a1 = Az(ref z), a2 = Az(ref z), a3 = Az(ref z), a4 = Az(ref z), a5 = Az(ref z); float ex = 17.5f, ey = -5f, r0 = 14f + a1 * 2.4f, r1 = 14f + a2 * 2.4f, cruz = (a3 - 0.35f) * 7f;
            if (g == Gesto.Muerto || g == Gesto.Botado)
            {
                Tinta x = piel.Oscuro(0.75f); if (g == Gesto.Muerto) { for (int l = -1; l <= 1; l += 2) { t.Linea(l * ex - 7f, ey - 7f, l * ex + 7f, ey + 7f, 5f, x); t.Linea(l * ex + 7f, ey - 7f, l * ex - 7f, ey + 7f, 5f, x); } return; }
                for (int l = -1; l <= 1; l += 2) { t.Circulo(l * ex, ey, 14f, new Tinta(255, 244, 236)); t.ArcoE(l * ex, ey, 8f, 8f, 3f, t0 * 260f * l, t0 * 260f * l + 300f, x); t.ArcoE(l * ex, ey, 3.4f, 3.4f, 2.6f, t0 * 260f * l + 120f, t0 * 260f * l + 330f, x); }
                return;
            }
            float ci = (t0 + a4 * 5f) % (3.4f + a5 * 2f), pa = ci < 0.16f && t0 > 0f ? 1f : 0f, mx = Mate.Sen(t0 * 0.6f + a1 * 6f) * 3f, my = Mate.Cos(t0 * 0.43f + a2 * 6f) * 1.6f;
            Ojo(t, -ex, ey + a4 * 2.4f, r0, piel, 0.42f + a1 * 0.2f, -5f - a3 * 9f, mx + cruz, my + 2.5f, 4.4f + a2, pa, g);
            Ojo(t, ex, ey - a4 * 2.4f, r1, piel, 0.42f + a2 * 0.2f, 5f + a5 * 10f, mx - cruz * 0.8f, my + 2.5f + a5 * 2f, 4.4f + a1, pa, g);
        }
        static void Ojo(Trazos t, float x, float y, float r, Tinta piel, float cierre, float giro, float px, float py, float pr, float parpadeo, Gesto g)
        {
            if (g == Gesto.Asustado) { cierre = 0.1f; r *= 1.12f; pr *= 0.7f; } else if (g == Gesto.Feliz) cierre = Math.Min(cierre, 0.42f); if (parpadeo > 0f || g == Gesto.Dormido) cierre = 0.94f;
            t.Circulo(x, y + 1.6f, r + 2.2f, piel.Oscuro(0.36f)); t.Elipse(x, y, r, r, 0f, new Tinta(255, 246, 240), new Tinta(247, 188, 172));
            t.Curva(x - r * 0.9f, y + 2f, x - r * 0.6f, y + 4f, x - r * 0.55f, y + 1f, x - r * 0.35f, y + 3f, 1.1f, new Tinta(214, 60, 52, 190)); t.Curva(x + r * 0.88f, y + 4f, x + r * 0.6f, y + 3f, x + r * 0.55f, y + 7f, x + r * 0.3f, y + 6f, 1.1f, new Tinta(214, 60, 52, 190));
            t.Circulo(x + px, y + py, pr, new Tinta(28, 18, 22)); t.Circulo(x + px - pr * 0.3f, y + py - pr * 0.35f, pr * 0.3f, new Tinta(255, 255, 255, 230));
            Casquete(t, x, y, r + 1.7f, 1f - 2f * cierre, giro, piel.Claro(0.08f), piel.Oscuro(0.08f)); Casquete(t, x, y, r + 1.5f, 0.74f, 180f - giro * 0.4f, piel.Oscuro(0.14f), piel.Oscuro(0.06f));
            float ch = -(1f - 2f * cierre) * r, an = (float)Math.Sqrt(Math.Max(0f, r * r - ch * ch)); t.Guardar(); t.Mover(x, y); t.Girar(giro); t.Linea(-an, ch, an, ch, 2.5f, piel.Oscuro(0.62f)); t.Volver();
        }
        // la parte del círculo que queda por encima de una cuerda a altura corte (-1..1, hacia arriba positivo)
        static readonly float[] ca = new float[2 * 20];
        static void Casquete(Trazos t, float x, float y, float r, float corte, float giro, Tinta arriba, Tinta abajo)
        {
            float q = (float)Math.Asin(Mate.Limitar(corte, -0.98f, 0.98f)), g0 = -Mate.PI + q, g1 = -q; t.Guardar(); t.Mover(x, y); t.Girar(giro);
            for (int i = 0; i < 20; i++) { float a = Mate.Mezcla(g0, g1, i / 19f); ca[i * 2] = Mate.Cos(a) * r; ca[i * 2 + 1] = Mate.Sen(a) * r; } t.Convexo(arriba, abajo, ca); t.Volver();
        }
        static void Boca(Trazos t, Tinta piel, uint s, float t0, Gesto g)
        {
            Tinta c = piel.Oscuro(0.72f); int k = (int)(s >> 5) & 3;
            if (g == Gesto.Hablando) { float a = 4f + Math.Abs(Mate.Sen(t0 * 11f)) * 8f; t.Elipse(0f, 23f, 10f, a, new Tinta(64, 18, 28)); t.Elipse(0f, 23f + a * 0.45f, 6f, a * 0.42f, new Tinta(224, 96, 104)); return; }
            if (g == Gesto.Dormido) { t.Elipse(0f, 25f, 6f, 5f + 1.6f * Mate.Sen(t0 * 2f), new Tinta(64, 18, 28)); t.Elipse(14f, 27f, 5f + 3f * Math.Abs(Mate.Sen(t0 * 1.3f)), 5f + 3f * Math.Abs(Mate.Sen(t0 * 1.3f)), new Tinta(170, 220, 255, 130)); return; }
            if (g == Gesto.Muerto) { t.Curva(-9f, 25f, -4f, 20f, 4f, 20f, 9f, 25f, 3.4f, c); t.Elipse(5f, 28f, 4.4f, 6f, new Tinta(206, 98, 108)); return; }
            if (g == Gesto.Botado || g == Gesto.Asustado) { t.Elipse(0f, 24f, 7f, 8.5f, new Tinta(64, 18, 28)); return; }
            if (g == Gesto.Feliz || k == 0) { t.Curva(-13f, 19f, -7f, 29f, 7f, 29f, 13f, 19f, 3.6f, c); return; }
            if (k == 1) { t.Curva(-11f, 22f, -5f, 27f, 5f, 19f, 11f, 23f, 3.4f, c); return; }
            if (k == 2) { t.Curva(-7f, 23f, 0f, 25f, 6f, 24f, 13f, 18f, 3.4f, c); return; }
            t.Curva(-10f, 22f, -4f, 26f, 5f, 26f, 11f, 21f, 3.4f, c); t.RectRedondo(-3f, 23.5f, 6f, 5f, 1.4f, new Tinta(252, 246, 232));
        }
        static void Encima(Trazos t, Cosa co, Tinta piel, Tinta seg, float rx, float ry, float t0, Gesto g)
        {
            if ((co & Cosa.Jockey) != 0) { Tinta j = piel.R > 120 && piel.G < 100 ? new Tinta(36, 44, 66) : piel.Luz < 0.3f ? seg : new Tinta(214, 50, 52); t.Huevo(0f, -31f, rx * 1.05f, 21f, 2.6f, 0f, j.Claro(0.15f), j); t.RectRedondo(-rx * 1.05f, -31f, rx * 2.1f, 11f, 4f, j.Oscuro(0.12f)); t.RectRedondo(-4f, -26f, rx * 1.35f, 8f, 4f, j.Oscuro(0.28f)); t.Circulo(0f, -52f, 3.4f, j.Oscuro(0.2f)); }
            if ((co & Cosa.Gorro) != 0) { Tinta j = piel.Oscuro(0.45f); t.ArcoE(0f, -4f, rx + 5f, ry + 4f, 13f, 150f, 390f, j); t.ArcoE(0f, -4f, rx - 1f, ry - 2f, 3f, 155f, 385f, j.Oscuro(0.4f)); }
            if ((co & Cosa.Cabezal) != 0) { Tinta j = new Tinta(34, 40, 66), q = new Tinta(214, 52, 52); t.ArcoE(0f, -2f, rx + 1f, ry, 14f, 160f, 380f, j); t.Huevo(0f, -33f, rx * 0.98f, 19f, 2.6f, 0f, j.Claro(0.12f), j); for (int i = -1; i <= 1; i++) t.Curva(i * 14f, -51f + Math.Abs(i) * 3f, i * 16f, -44f, i * 17f, -34f, i * 17f, -22f, 5f, q); for (int l = -1; l <= 1; l += 2) { t.RectRedondo(l * (rx - 4f) - 7f, 0f, 14f, 26f, 6f, j.Oscuro(0.15f)); t.Anillo(l * (rx - 3f), 10f, 5f, 3f, q); } }
            if ((co & Cosa.Capucha) != 0) { Tinta j = new Tinta(240, 240, 236); t.ArcoE(0f, -4f, rx + 6f, ry + 5f, 17f, 146f, 394f, j); t.ArcoE(0f, -4f, rx - 2f, ry - 3f, 4f, 150f, 390f, new Tinta(196, 196, 200)); }
            if ((co & Cosa.Mechon) != 0) for (int i = 0; i < 3; i++) t.Curva(-22f + i * 7f, -36f, -20f + i * 7f, -50f, -14f + i * 7f, -52f, -8f + i * 7f, -44f, 8f, i == 1 ? new Tinta(150, 255, 90) : new Tinta(98, 226, 58));
            if ((co & Cosa.Corona) != 0) { Tinta q = new Tinta(255, 210, 74); t.Convexo(q, q.Oscuro(0.1f), -26f, -36f, -31f, -60f, -12f, -45f, 0f, -45f, 0f, -34f); t.Convexo(q, q.Oscuro(0.1f), 26f, -36f, 0f, -34f, 0f, -45f, 12f, -45f, 31f, -60f); t.Convexo(q, -15f, -40f, 0f, -66f, 15f, -40f); t.Circulo(-14f, -42f, 3f, new Tinta(214, 158, 36)); t.Circulo(10f, -45f, 4f, new Tinta(214, 158, 36)); t.Circulo(-1f, -53f, 2.4f, new Tinta(214, 158, 36)); }
            if ((co & Cosa.Audifonos) != 0) { Tinta j = seg.Luz > 0.35f ? seg : new Tinta(230, 224, 210); t.ArcoE(0f, -6f, rx + 6f, ry + 5f, 7f, 184f, 356f, new Tinta(30, 28, 36)); for (int l = -1; l <= 1; l += 2) { t.RectRedondo(l * (rx + 3f) - 8f, -16f, 16f, 28f, 7f, new Tinta(40, 38, 48)); t.RectRedondo(l * (rx + 5f) - 4f, -10f, 8f, 16f, 4f, j); } }
            if ((co & Cosa.Plumon) != 0) { t.Guardar(); t.Mover(rx - 1f, -20f); t.Girar(24f); t.RectRedondo(-4f, -24f, 8f, 34f, 3f, new Tinta(26, 26, 32)); t.RectRedondo(-4f, -24f, 8f, 10f, 3f, new Tinta(70, 70, 82)); t.Volver(); }
            if ((co & Cosa.Pinganillo) != 0) { t.Circulo(rx - 2f, 0f, 6f, new Tinta(34, 34, 42)); t.Curva(rx - 2f, 4f, rx - 4f, 20f, 26f, 26f, 18f, 24f, 2.6f, new Tinta(34, 34, 42)); t.Circulo(17f, 24f, 4f, new Tinta(34, 34, 42)); }
            if (g == Gesto.Asustado) { float y = (t0 * 26f) % 18f; t.Elipse(-rx - 4f, -20f + y, 3.4f, 5f, new Tinta(140, 210, 250, 220)); }
        }
        static void Desconocido(Trazos t, float cx, float cy, float r)
        { t.Guardar(); t.Mover(cx, cy); t.Escalar(r / 50f); Tinta c = new Tinta(62, 60, 72); t.Pelusa(0f, 0f, 38f, 43f, 2.35f, 0.13f, 34, 8f, 7, c, c.Oscuro(0.3f), 0f); t.Huevo(0f, 0f, 38f, 43f, 2.35f, 0.13f, c, c.Oscuro(0.25f)); t.ArcoE(0f, -12f, 11f, 11f, 6f, 190f, 400f, new Tinta(150, 146, 160)); t.Linea(4f, 0f, 0f, 8f, 6f, new Tinta(150, 146, 160)); t.Circulo(0f, 20f, 4f, new Tinta(150, 146, 160)); t.Volver(); }
    }
}
