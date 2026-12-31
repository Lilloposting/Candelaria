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

    /// <summary>Carita de icono para el termómetro. Los personajes de verdad son 3D y están en el Escenario.</summary>
    public static class Muneco
    {
        /// <summary>animo: 1 contento, 0 ahí nomás, -1 sufriendo.</summary>
        public static void Carita(Pincel p, Traje t, float x, float y, float r, int animo, float reloj)
        {
            p.Circulo(x, y, r, t.Pelaje); bool pest = reloj % 3.1f < 0.12f; for (int s = -1; s <= 1; s += 2) { p.Elipse(x + s * r * 0.36f, y - r * 0.12f, r * 0.24f, r * 0.26f, Pal.Blanco); p.Circulo(x + s * r * 0.36f, y - r * 0.02f, r * 0.12f, Pal.Tinta); p.Caja(x + s * r * 0.36f - r * 0.28f, y - r * 0.44f, r * 0.56f, r * (pest ? 0.56f : animo > 0 ? 0.24f : 0.32f), r * 0.1f, t.Pelaje.Sombra(0.18f)); }
            if (animo > 0) p.Curva(x - r * 0.34f, y + r * 0.36f, x, y + r * 0.72f, x + r * 0.34f, y + r * 0.36f, r * 0.12f, Pal.Tinta); else if (animo == 0) p.Linea(x - r * 0.26f, y + r * 0.46f, x + r * 0.26f, y + r * 0.46f, r * 0.12f, Pal.Tinta); else p.Curva(x - r * 0.32f, y + r * 0.60f, x, y + r * 0.26f, x + r * 0.32f, y + r * 0.60f, r * 0.12f, Pal.Tinta);
        }
    }
}
