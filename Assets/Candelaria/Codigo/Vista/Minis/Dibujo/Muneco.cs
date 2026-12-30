using System;

namespace Cande.Minijuegos
{
    public enum Peinado : byte { Corto, Chascon, Mullet, Olla, Atras, Remolino, Mechas, Jockey, Gorro, Capucha, Tubos, Gorra, Mono }
    public enum Ropa : byte { Nada, Rugby, Reflectante, Bata, Delantal, Poleron, Camisa, Bufanda }
    public enum Boca : byte { Recta, Feliz, Abierta, Ondulada, Dientes, Chica, Chueca, Traga }

    /// <summary>Colores, peinado y ropa de un personaje, sacados de su ficha. Si la ficha todavía no existe, hay un traje de repuesto.</summary>
    public sealed class Traje
    {
        public string Id = "", Nombre = ""; public Tono Pelaje = new Tono(201, 143, 90), Segundo = new Tono(232, 210, 176), Pelo = new Tono(70, 40, 34); public Peinado Cabeza; public Ropa Ropa; public bool Lentes;
        static bool Hay(string s, string q) { return s != null && s.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0; }
        public static Traje De(string id, FichaJugable f)
        {
            Traje t = new Traje { Id = id, Nombre = f.Nombre, Pelaje = Tono.Hex(f.ColorPelaje), Segundo = Tono.Hex(f.ColorSecundario) }; string p = f.Pelo ?? "", a = f.Accesorio ?? "";
            t.Pelo = Hay(p, "claro") ? new Tono(196, 142, 78) : Hay(p, "castaño") ? new Tono(110, 68, 40) : Hay(p, "negro") || Hay(p, "oscuro") ? new Tono(38, 30, 38) : t.Pelaje.Brillo > 0.32f ? t.Pelaje.Sombra(0.68f) : t.Pelaje.Luz(0.42f);
            t.Cabeza = Hay(a, "jockey") ? Peinado.Jockey : Hay(a, "gorro") && !Hay(a, "perdido") ? Peinado.Gorro : Hay(p, "mullet") ? Peinado.Mullet : Hay(p, "bowl") || Hay(p, "olla") ? Peinado.Olla : Hay(p, "antenas") || Hay(p, "mechones") ? Peinado.Mechas : Hay(p, "chasc") || Hay(p, "despeinado") || Hay(p, "desordenado") ? Peinado.Chascon : Hay(p, "atrás") || Hay(p, "atras") ? Peinado.Atras : Hay(p, "remolino") ? Peinado.Remolino : Peinado.Corto;
            t.Ropa = Hay(a, "delantal") ? Ropa.Delantal : Hay(a, "chaleco") ? Ropa.Camisa : Hay(a, "bufanda") ? Ropa.Bufanda : Hay(a, "poler") ? Ropa.Poleron : Ropa.Nada; return t;
        }
        public static Traje De(string id, FichaNpc f)
        {
            Traje t = Repuesto(id); if (f == null) return t; t.Nombre = f.Nombre; t.Pelaje = Tono.Hex(f.ColorPelaje); t.Segundo = Tono.Hex(f.ColorSecundario); return t;
        }
        public static Traje Repuesto(string id)
        {
            switch (id)
            {
                case "choro_copec": return N(id, "El choro", 201, 138, 43, 46, 46, 56, 40, 26, 30, Peinado.Gorro, Ropa.Bata);
                case "del_cobs": return N(id, "El del COBS", 181, 83, 60, 240, 230, 210, 90, 48, 34, Peinado.Corto, Ropa.Rugby);
                case "anfitrion_after": return N(id, "El anfitrión", 94, 140, 154, 255, 209, 102, 44, 60, 72, Peinado.Atras, Ropa.Delantal);
                case "rive_mods": return N(id, "Rive Mods", 74, 56, 112, 0, 229, 168, 28, 20, 44, Peinado.Capucha, Ropa.Poleron);
                case "segurito": return N(id, "El segurito", 242, 209, 61, 43, 58, 103, 43, 58, 103, Peinado.Gorra, Ropa.Reflectante);
                case "pacos": return N(id, "El paco", 126, 168, 112, 216, 240, 0, 50, 84, 58, Peinado.Gorra, Ropa.Reflectante);
                case "vende_mota": { Traje t = N(id, "El de la esquina", 79, 157, 105, 228, 217, 240, 48, 92, 68, Peinado.Capucha, Ropa.Poleron); t.Lentes = true; return t; }
                case "chofer_uber": return N(id, "El chofer", 176, 160, 148, 57, 217, 138, 74, 62, 62, Peinado.Atras, Ropa.Camisa);
                case "guardia_candelaria": { Traje t = N(id, "El portero", 104, 84, 108, 230, 230, 230, 24, 18, 28, Peinado.Corto, Ropa.Camisa); t.Lentes = true; return t; }
                case "tia_completo": case "senora": return N(id, "La señora", 233, 139, 91, 255, 196, 214, 214, 200, 214, Peinado.Mono, Ropa.Delantal);
                case "quiltro": return N(id, "Un quiltro", 198, 134, 66, 46, 42, 37, 46, 42, 37, Peinado.Mechas, Ropa.Nada);
                case "lillo": return N(id, "Lillo", 229, 138, 60, 62, 127, 99, 110, 60, 34, Peinado.Chascon, Ropa.Nada);
                case "beals": return N(id, "Beals", 156, 203, 154, 242, 196, 107, 60, 84, 60, Peinado.Corto, Ropa.Nada);
                case "tuto": return N(id, "Tuto", 122, 158, 107, 242, 227, 198, 52, 66, 44, Peinado.Chascon, Ropa.Nada);
                case "prato": return N(id, "Prato", 237, 232, 220, 140, 90, 60, 104, 74, 56, Peinado.Corto, Ropa.Nada);
                case "risv": return N(id, "Risv", 196, 44, 56, 245, 241, 232, 104, 18, 30, Peinado.Remolino, Ropa.Nada);
                case "pablo": return N(id, "Pablo", 169, 180, 74, 91, 58, 41, 60, 50, 24, Peinado.Corto, Ropa.Nada);
                case "jadre": return N(id, "Jadre", 58, 108, 208, 217, 58, 63, 24, 36, 84, Peinado.Atras, Ropa.Bufanda);
                case "abdo": return N(id, "Abdo", 124, 92, 176, 244, 213, 141, 56, 36, 88, Peinado.Corto, Ropa.Nada);
                default: { uint h = 2166136261u; foreach (char c in id ?? "") h = (h ^ c) * 16777619u; Traje t = N(id, id, 0, 0, 0, 0, 0, 0, 0, 0, 0, (Peinado)(h % 7), (Ropa)(h / 7 % 8)); char ul = string.IsNullOrEmpty(id) ? 'a' : id[id.Length - 1]; if (char.IsDigit(ul)) h = (uint)(ul - '0') * 137u + 11u; t.Pelaje = Rueda(h % 360 / 360f, 0.62f, 0.74f); t.Segundo = Rueda((h / 360 + 137) % 360 / 360f, 0.86f, 0.4f); t.Pelo = t.Pelaje.Sombra(0.66f); return t; }
            }
        }
        static Traje N(string id, string n, int r, int g, int b, int r2, int g2, int b2, int r3, int g3, int b3, Peinado p, Ropa o) { return new Traje { Id = id, Nombre = n, Pelaje = new Tono(r, g, b), Segundo = new Tono(r2, g2, b2), Pelo = new Tono(r3, g3, b3), Cabeza = p, Ropa = o }; }
        static Tono Rueda(float h, float v, float s) { float q = h * 6f; Func<float, int> c = o => { float x = Math.Abs((q + o) % 6f - 3f) - 1f; return (int)(255f * v * (1f - s + s * Mate.Uno(x))); }; return new Tono(c(0f), c(4f), c(2f)); }
        public int Semilla { get { int h = 7; foreach (char c in Id) h = h * 31 + c; return h & 0xFFFF; } }
    }

    /// <summary>Gesto de una cara. Todo en 0 es una cara curada y tranquila.</summary>
    public struct Cara
    {
        /// <summary>Cuánto abre los ojos, 0..1. Ceja: -1 enojado, 1 preocupado. Giro: hacia dónde mira la cabeza, en radianes (0 de frente, 3.14 de espalda).</summary>
        public float Ojo, MiraX, MiraY, Ceja, Giro, Rubor, Abre, Cachete; public Boca Boca; public bool Mareado, Cerrado;
        public static Cara Curada(float t, int sem = 0) { return new Cara { Ojo = 0.52f + 0.05f * Mate.Sen(t * 1.3f + sem), MiraX = 0.35f * Mate.Sen(t * 0.7f + sem), Rubor = 0.5f, Cerrado = (t * 0.31f + sem * 0.37f) % 1f > 0.96f }; }
    }

    /// <summary>Cuerpo entero visto de frente o de espalda. Manos y pies van en unidades del monito (mide 230 de alto), medidos desde el suelo entre los pies.</summary>
    public struct Pose
    {
        public float X, Y, E, Inclina, Sube, Aplasta, GiroCabeza, IX, IY, DX, DY, PIX, PIY, PDX, PDY; public bool Espalda, ManosDetras; public Cara C;
        public static Pose Parado(float x, float y, float e) { return new Pose { X = x, Y = y, E = e, IX = -52f, IY = -72f, DX = 52f, DY = -72f, PIX = -17f, PDX = 17f, C = new Cara { Ojo = 0.5f, Rubor = 0.4f } }; }
    }

    /// <summary>Los monitos en dos dimensiones: cabeza de huevo peluda, ojos a medio cerrar, brazos de fideo y manos del segundo color.</summary>
    public static class Muneco
    {
        public static void Cuerpo(Pincel p, Traje t, in Pose q)
        {
            if (p.EcoAlfa > 0.02f) { float e = p.EcoAlfa, a = p.Alfa; Pose eco = q; eco.X += p.EcoX; eco.Y -= 4f; p.EcoAlfa = 0f; p.Alfa = a * e; Cuerpo(p, t, eco); p.Alfa = a; p.EcoAlfa = e; }
            p.Meter(); p.Mover(q.X, q.Y); p.Escalar(q.E); p.Girar(q.Inclina); float ap = 1f + q.Aplasta; float s = q.Sube; Tono os = t.Pelaje.Sombra(0.22f), pi = t.Pelaje.Sombra(0.1f);
            p.Curva(-15f, -58f - s, -24f + q.PIX * 0.3f, -30f - s * 0.5f, q.PIX, q.PIY - 8f, 25f, 21f, os); p.Curva(15f, -58f - s, 24f + q.PDX * 0.3f, -30f - s * 0.5f, q.PDX, q.PDY - 8f, 25f, 21f, os);
            p.Elipse(q.PIX - 4f, q.PIY - 7f, 19f, 11f, t.Segundo, t.Segundo.Sombra(0.25f)); p.Elipse(q.PDX + 4f, q.PDY - 7f, 19f, 11f, t.Segundo, t.Segundo.Sombra(0.25f));
            if (q.ManosDetras) Brazos(p, t, q, s, pi);
            p.Meter(); p.Mover(0f, -92f - s); p.Escalar(1f / (float)Math.Sqrt(ap), ap); Torso(p, t, q.Espalda); p.Sacar(); if (!q.ManosDetras) Brazos(p, t, q, s, pi);
            p.Meter(); p.Mover(0f, -172f * (0.5f + 0.5f * ap) - s); p.Girar(q.GiroCabeza); Cara c = q.C; if (q.Espalda) c.Giro += Mate.PI; Cabeza(p, t, 0f, 0f, 46f, c); p.Sacar(); p.Sacar();
        }
        static void Brazos(Pincel p, Traje t, in Pose q, float s, Tono col)
        {
            Tono m = t.Ropa == Ropa.Nada || t.Ropa == Ropa.Delantal || t.Ropa == Ropa.Bufanda ? col : Manga(t); Brazo(p, -29f, -120f - s, q.IX, q.IY, m, t.Segundo, 19f, 14f, -1f); Brazo(p, 29f, -120f - s, q.DX, q.DY, m, t.Segundo, 19f, 14f, 1f);
        }
        static Tono Manga(Traje t) { return t.Ropa == Ropa.Rugby ? new Tono(122, 30, 44) : t.Ropa == Ropa.Bata ? new Tono(176, 48, 60) : t.Ropa == Ropa.Camisa ? new Tono(232, 226, 214) : t.Ropa == Ropa.Reflectante ? t.Pelaje.Sombra(0.35f) : t.Pelaje.Sombra(0.45f); }
        /// <summary>Brazo de fideo con guante de felpa. codo empuja la curva hacia afuera.</summary>
        public static void Brazo(Pincel p, float x0, float y0, float x1, float y1, Tono manga, Tono mano, float ancho, float puno, float codo)
        {
            float dx = x1 - x0, dy = y1 - y0, l = (float)Math.Sqrt(dx * dx + dy * dy) + 0.01f, fl = Math.Max(0f, 82f - l) * 0.75f, cx = (x0 + x1) * 0.5f + codo * (10f + fl), cy = (y0 + y1) * 0.5f + 6f + fl * 0.35f; p.Curva(x0, y0, cx, cy, x1, y1, ancho, ancho * 0.82f, manga); Puno(p, x1, y1, puno, mano);
        }
        public static void Puno(Pincel p, float x, float y, float r, Tono t) { p.Pelusa(x, y, r, r, 0f, r * 0.16f, 18, 5, t.Sombra(0.12f), t.Sombra(0.3f)); p.Elipse(x, y, r, r, t.Luz(0.14f), t.Sombra(0.16f)); }
        static void Torso(Pincel p, Traje t, bool espalda)
        {
            p.Pelusa(0f, 0f, 36f, 44f, 0.16f, 5f, 44, t.Semilla, t.Pelaje.Sombra(0.1f), t.Pelaje.Sombra(0.34f)); Tono a = t.Pelaje, b = t.Pelaje.Sombra(0.24f);
            switch (t.Ropa)
            {
                case Ropa.Rugby: { Tono r = new Tono(122, 30, 44), w = new Tono(240, 230, 210); p.Huevo(0f, 0f, 38f, 45f, 0.16f, r.Luz(0.1f), r.Sombra(0.2f)); for (int i = 0; i < 3; i++) { float y = -20f + i * 21f, m = (float)Math.Sqrt(Math.Max(0f, 1f - y * y / 2025f)) * 38f * (1f + 0.16f * y / 45f) - 0.8f; p.Curva(-m, y, 0f, y + 7f, m, y, 9f, w.Sombra(i * 0.08f)); } p.Tres(-11f, -44f, 11f, -44f, 0f, -27f, w); break; }
                case Ropa.Bata: { Tono r = new Tono(176, 48, 60); p.Huevo(0f, 0f, 39f, 46f, 0.18f, r.Luz(0.08f), r.Sombra(0.25f)); if (!espalda) { p.Cuatro(-13f, -45f, 13f, -45f, 4f, 4f, -4f, 4f, a, b); p.Linea(-14f, -45f, -2f, 8f, 5f, Pal.Miel); p.Linea(14f, -45f, 2f, 8f, 5f, Pal.Miel); } p.Curva(-39f, 12f, 0f, 22f, 39f, 12f, 8f, Pal.Miel); break; }
                case Ropa.Reflectante: { p.Huevo(0f, 0f, 36f, 44f, 0.16f, a, b); Tono v = t.Id == "segurito" ? new Tono(60, 82, 150) : new Tono(206, 232, 24); p.Huevo(0f, 0f, 38f, 42f, 0.16f, v, v.Sombra(0.22f)); if (!espalda) p.Cuatro(-6f, -43f, 6f, -43f, 3f, 42f, -3f, 42f, a, b); p.Curva(-38f, 2f, 0f, 9f, 38f, 2f, 8f, Pal.Crema); p.Curva(-38f, 20f, 0f, 27f, 38f, 20f, 8f, Pal.Crema); break; }
                case Ropa.Delantal: p.Huevo(0f, 0f, 36f, 44f, 0.16f, a, b); if (!espalda) { p.Caja(-23f, -20f, 46f, 60f, 12f, Pal.Crema, Pal.Crema.Sombra(0.12f)); p.Linea(-20f, -18f, -12f, -42f, 4f, Pal.Crema); p.Linea(20f, -18f, 12f, -42f, 4f, Pal.Crema); p.Caja(-12f, 6f, 24f, 16f, 5f, Pal.Crema.Sombra(0.18f)); } break;
                case Ropa.Poleron: { Tono r = t.Cabeza == Peinado.Capucha ? Tono.Mezcla(t.Segundo, t.Pelaje, 0.35f).Sombra(0.35f) : t.Pelaje.Sombra(0.45f); p.Huevo(0f, 0f, 38f, 45f, 0.16f, r.Luz(0.1f), r.Sombra(0.2f)); if (!espalda) { p.Curva(-20f, 16f, 0f, 24f, 20f, 16f, 5f, r.Sombra(0.4f)); p.Linea(-7f, -38f, -8f, -16f, 3f, t.Segundo); p.Linea(7f, -38f, 8f, -18f, 3f, t.Segundo); } break; }
                case Ropa.Camisa: p.Huevo(0f, 0f, 38f, 45f, 0.16f, new Tono(240, 232, 218), new Tono(196, 180, 176)); if (!espalda) { p.Tres(-5f, -40f, 5f, -40f, 0f, -30f, t.Segundo.Sombra(0.3f)); p.Cuatro(-4f, -32f, 4f, -32f, 7f, 14f, -7f, 14f, t.Segundo, t.Segundo.Sombra(0.3f)); } break;
                default: p.Huevo(0f, 0f, 36f, 44f, 0.16f, a.Luz(0.08f), b); if (!espalda) p.Huevo(0f, 8f, 23f, 29f, 0.14f, t.Segundo.Luz(0.1f), t.Segundo.Sombra(0.14f)); if (t.Ropa == Ropa.Bufanda) { p.Curva(-24f, -34f, 0f, -20f, 24f, -34f, 13f, t.Segundo); p.Curva(14f, -28f, 22f, -8f, 16f, 10f, 11f, t.Segundo.Sombra(0.15f)); } break;
            }
        }

        /// <summary>Cabeza centrada en x, y; r es la mitad del alto.</summary>
        public static void Cabeza(Pincel p, Traje t, float x, float y, float r, in Cara c)
        {
            p.Meter(); p.Mover(x, y); p.Escalar(r / 46f); float g = Mate.Angulo(c.Giro), co = Mate.Cos(g), se = Mate.Sen(g); bool atras = co < -0.1f; Tono a = t.Pelaje.Luz(0.12f), b = t.Pelaje.Sombra(0.2f);
            if (t.Cabeza == Peinado.Mullet) for (int i = -4; i <= 4; i++) p.Curva(i * 8f - se * 14f, 12f, i * 9.5f - se * 18f, 32f, i * 11f - se * 20f, 50f - Math.Abs(i) * 2f, 13f, 5f, i % 2 == 0 ? t.Pelo : t.Pelo.Sombra(0.2f));
            float ox = -se * 40f; { float oi = -40f * co, od = 40f * co; if (se > -0.6f) p.Elipse(oi + ox * 0.15f, 4f, 9f, 11f, t.Pelaje.Sombra(0.12f), t.Pelaje.Sombra(0.3f)); if (se < 0.6f) p.Elipse(od + ox * 0.15f, 4f, 9f, 11f, t.Pelaje.Sombra(0.12f), t.Pelaje.Sombra(0.3f)); }
            p.Pelusa(0f, 0f, 39f, 45f, 0.09f, 6f, 54, t.Semilla, t.Pelaje.Sombra(0.06f), t.Pelaje.Sombra(0.34f)); p.Huevo(0f, 0f, 39f, 45f, 0.09f, a, b); p.Halo(-11f, -20f, 24f, 16f, new Tono(255, 246, 224, 60));
            if (!atras) Rasgos(p, t, c, se, co);
            Pelo(p, t, se, co, atras); p.Sacar();
        }
        static void Rasgos(Pincel p, Traje t, in Cara c, float se, float co)
        {
            float cx = se * 30f, an = 0.35f + 0.65f * Math.Max(0f, co); Tono os = t.Pelaje.Sombra(0.42f), ln = t.Pelaje.Sombra(0.72f);
            if (c.Rubor > 0f) { Tono ru = new Tono(255, 104, 96, (int)(120f * Mate.Uno(c.Rubor))); if (se < 0.75f) p.Halo(cx - 25f * an, 15f, 13f * an, 9f, ru); if (se > -0.75f) p.Halo(cx + 25f * an, 15f, 13f * an, 9f, ru); }
            if (c.Cachete != 0f) { float q = c.Cachete; p.Elipse(cx + Math.Sign(q) * 26f, 18f, 17f * Math.Abs(q), 15f * Math.Abs(q), t.Pelaje.Luz(0.2f), t.Pelaje.Sombra(0.1f)); }
            if (t.Lentes) { p.Curva(cx - 32f * an, -9f, cx, -13f, cx + 32f * an, -9f, 5f, Pal.Negro); p.Caja(cx - 31f * an, -13f, 27f * an, 19f, 8f, new Tono(40, 34, 58), Pal.Negro); p.Caja(cx + 4f * an, -13f, 27f * an, 19f, 8f, new Tono(40, 34, 58), Pal.Negro); p.Linea(cx - 25f * an, -8f, cx - 18f * an, -8f, 3f, new Tono(150, 150, 190)); p.Linea(cx + 10f * an, -8f, cx + 17f * an, -8f, 3f, new Tono(150, 150, 190)); }
            else for (int s = -1; s <= 1; s += 2)
                {
                    float vis = s * se < -0.8f ? 0f : 1f; if (vis <= 0f) continue; float ex = cx + s * 15.5f * an, ey = -5f, w = 13f * (0.55f + 0.45f * an), h = 14f, ap = c.Cerrado ? 0f : Mate.Uno(c.Ojo);
                    p.Curva(ex - w * 0.8f, ey + h * 0.75f, ex, ey + h * 1.45f, ex + w * 0.8f, ey + h * 0.75f, 3f, os.Con(0.6f));   // ojeras
                    if (c.Mareado) { p.Elipse(ex, ey, w, h, Pal.Blanco, new Tono(236, 226, 230)); for (int i = 0; i < 14; i++) { float q = i * 0.75f, l = 1.2f + i * 0.72f; p.P(ex + Mate.Cos(q) * l * w / 13f, ey + Mate.Sen(q) * l); } p.Trazo(2.4f, Pal.Tinta); continue; }
                    if (ap < 0.06f) { p.Elipse(ex, ey, w, h, t.Pelaje.Sombra(0.1f), t.Pelaje.Sombra(0.18f)); p.Curva(ex - w * 0.95f, ey + 3f, ex, ey + 10f, ex + w * 0.95f, ey + 3f, 3.6f, ln); }
                    else
                    {
                        p.Elipse(ex, ey, w, h, Pal.Blanco, new Tono(244, 226, 226)); float px = ex + Mate.Limitar(c.MiraX, -1f, 1f) * w * 0.45f + se * 3f, py = ey + 2f + Mate.Limitar(c.MiraY, -1f, 1f) * h * 0.4f; p.Circulo(px, py, 6f, Pal.Tinta); p.Circulo(px - 2f, py - 2.4f, 1.9f, Pal.Blanco);
                        // el párpado: un gajo de arriba que baja hasta donde alcance
                        float ly = ey - h + 2f * h * (1f - ap); int m = 12; float sen = Mate.Limitar((ly - ey) / h, -1f, 1f), an0 = (float)Math.Asin(sen); for (int i = 0; i <= m; i++) { float q = Mate.PI - an0 + (Mate.PI + 2f * an0) * i / m; p.P(ex + Mate.Cos(q) * (w + 1.2f), ey + Mate.Sen(q) * (h + 1.2f)); } p.Relleno(t.Pelaje.Sombra(0.06f), t.Pelaje.Sombra(0.2f)); float me = (float)Math.Sqrt(Math.Max(0f, 1f - sen * sen)) * (w + 1f); p.Curva(ex - me, ly, ex, ly + 2.5f, ex + me, ly, 3f, ln);
                    }
                    float ce = c.Ceja; p.Curva(ex - w * 0.9f, ey - h - 5f + s * ce * 5f, ex, ey - h - 9f - Math.Abs(ce), ex + w * 0.9f, ey - h - 5f - s * ce * 5f, 5.4f, t.Pelo);
                }
            float bx = cx * 1.08f, by = 22f, bw = 13f * an; Tono la = new Tono(86, 20, 34), le = new Tono(236, 108, 112);
            switch (c.Boca)
            {
                case Boca.Feliz: p.Curva(bx - bw, by - 2f, bx, by + 11f, bx + bw, by - 2f, 4f, ln); break;
                case Boca.Abierta: { float h = 5f + 9f * Mate.Uno(c.Abre); p.Elipse(bx, by + 2f, bw * 0.85f, h, la, la.Sombra(0.3f)); p.Elipse(bx, by + 2f + h * 0.5f, bw * 0.5f, h * 0.42f, le); break; }
                case Boca.Ondulada: for (int i = 0; i <= 12; i++) p.P(bx + (i / 6f - 1f) * bw, by + 3f * Mate.Sen(i * 1.4f)); p.Trazo(4f, ln); break;
                case Boca.Dientes: p.Caja(bx - bw, by - 5f, bw * 2f, 13f, 5f, la); p.Caja(bx - bw + 2f, by - 3f, bw * 2f - 4f, 4.6f, 2f, Pal.Blanco); p.Caja(bx - bw + 2f, by + 2.6f, bw * 2f - 4f, 3.6f, 1.6f, new Tono(240, 232, 224)); break;
                case Boca.Chica: p.Elipse(bx, by, 4.5f * an + 1f, 4f, la); break;
                case Boca.Chueca: p.Curva(bx - bw, by + 4f, bx + 2f, by + 6f, bx + bw, by - 4f, 4f, ln); break;
                case Boca.Traga: p.Elipse(bx, by, 8f * an + 2f, 7.5f, ln); p.Elipse(bx, by, 5.5f * an + 1f, 5f, la); break;
                default: p.Curva(bx - bw, by, bx, by + 2f, bx + bw, by, 4f, ln); break;
            }
        }
        static void Pelo(Pincel p, Traje t, float se, float co, bool atras)
        {
            Tono c = t.Pelo, d = t.Pelo.Sombra(0.25f), l = t.Pelo.Luz(0.14f); float o = -se * 9f, baja = atras ? 34f : 0f;
            if (t.Cabeza <= Peinado.Mechas)
            {
                // casco de pelo: de espalda baja hasta la nuca
                int m = 20; float lim = atras ? 0.55f : -0.30f; float a0 = (float)Math.Asin(lim); for (int i = 0; i <= m; i++) { float q = Mate.PI - a0 + (Mate.PI + 2f * a0) * i / m; p.P(Mate.Cos(q) * 41.5f * (1f + 0.09f * Mate.Sen(q)), Mate.Sen(q) * 47.5f); }
                if (t.Cabeza == Peinado.Olla) { p.P(40f, -9f); p.P(-40f, -9f); } else { p.P(30f + o, -15f + baja); p.P(o + 6f, -24f + baja * 1.35f); p.P(-24f + o, -17f + baja); } p.Relleno(l, d);
            }
            switch (t.Cabeza)
            {
                case Peinado.Chascon: for (int i = -4; i <= 4; i++) { float x = i * 8.6f + o; p.Curva(x, -34f - 6f * Mate.Cos(i * 0.4f), x + i * 1.5f, -52f, x + i * 4f + 5f, -60f + Math.Abs(i) * 5f, 14f, 4f, i % 2 == 0 ? c : d); } break;
                case Peinado.Mechas: p.Curva(-10f + o, -42f, -18f, -62f, -26f, -66f, 9f, 4f, c); p.Curva(8f + o, -42f, 16f, -66f, 24f, -64f, 9f, 4f, c); break;
                case Peinado.Remolino: for (int i = 0; i < 16; i++) { float q = i * 0.62f, r = 13f - i * 0.72f; p.P(o + Mate.Cos(q) * r, -52f - i * 0.7f + Mate.Sen(q) * r * 0.6f); } p.Trazo(8f, 5f, c); break;
                case Peinado.Atras: for (int i = -2; i <= 2; i++) p.Curva(i * 12f + o, -28f, i * 13f, -46f, i * 14f + se * -12f, -44f, 7f, 4f, i % 2 == 0 ? l : d); break;
                case Peinado.Corto: for (int i = -3; i <= 3; i++) p.Curva(i * 10f + o, -38f + Math.Abs(i) * 2f, i * 10.5f, -48f, i * 11f + 3f, -52f + Math.Abs(i) * 3f, 10f, 4f, i % 2 == 0 ? c : d); break;
                case Peinado.Jockey: case Peinado.Gorra: { Casco(p, t.Cabeza == Peinado.Gorra && t.Id == "segurito" ? Pal.Ambar : t.Cabeza == Peinado.Gorra ? new Tono(58, 98, 66) : new Tono(196, 48, 52), -13f, 1.1f); if (!atras) { Tono v = t.Cabeza == Peinado.Gorra ? Pal.Negro.Luz(0.15f) : new Tono(150, 30, 40); p.Elipse(se * 34f, -16f, 33f * (0.55f + 0.45f * Math.Abs(co)), 8f, v.Luz(0.1f), v.Sombra(0.3f)); if (t.Cabeza == Peinado.Gorra) p.Estrella(se * 32f, -31f, 7f, 5, 0.5f, 0f, Pal.Miel); } break; }
                case Peinado.Gorro: { Tono g = t.Segundo.Brillo < 0.3f ? new Tono(70, 74, 104) : t.Segundo; Casco(p, g, -14f, 1.12f); p.Curva(-40f, -17f, 0f, -9f, 40f, -17f, 12f, g.Luz(0.2f)); p.Pelusa(0f, -56f, 9f, 9f, 0f, 4f, 14, 3, g.Luz(0.3f), g.Luz(0.1f)); break; }
                case Peinado.Capucha: { Tono g = Tono.Mezcla(t.Segundo, t.Pelaje, 0.35f).Sombra(0.25f); if (atras) { p.Pelusa(0f, 0f, 44f, 49f, 0.09f, 3f, 40, 4, g, g.Sombra(0.3f)); p.Huevo(0f, 0f, 44f, 49f, 0.09f, g.Luz(0.1f), g.Sombra(0.25f)); break; } for (int i = 0; i <= 22; i++) { float q = 2.45f + (Mate.PI * 2f - 1.75f) * i / 22f; p.P(se * 6f + Mate.Cos(q) * 40f, 1f + Mate.Sen(q) * 45f); } p.Trazo(15f, g.Luz(0.08f)); break; }
                case Peinado.Mono: Casco(p, c, -20f, 1.02f); p.Pelusa(o, -56f, 17f, 14f, 0f, 3f, 18, 9, c, d); p.Elipse(o, -56f, 17f, 14f, l, d); break;
                case Peinado.Tubos: Casco(p, c, -18f, 1.02f); for (int i = -2; i <= 2; i++) p.Caja(i * 15f - 8f, -52f + Math.Abs(i) * 6f, 16f, 11f, 5f, Pal.Rosa, Pal.Rosa.Sombra(0.25f)); break;
            }
        }
        static void Casco(Pincel p, Tono t, float hasta, float ancho) { float an = (float)Math.Asin(hasta / 47f); for (int i = 0; i <= 18; i++) { float q = Mate.PI - an + (Mate.PI + 2f * an) * i / 18f; p.P(Mate.Cos(q) * 40f * ancho, Mate.Sen(q) * 49f); } p.Relleno(t.Luz(0.14f), t.Sombra(0.18f)); }
    }
}
