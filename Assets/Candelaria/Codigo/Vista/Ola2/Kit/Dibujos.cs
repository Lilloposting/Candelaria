using System;

namespace Cande.Vista.Ola2
{
    /// <summary>Íconos propios (caja de 100 x 100 centrada en 0,0). Los del casino también se dibujan adentro de la malla de los rodillos.</summary>
    public static class Dibujos
    {
        static readonly Tono Tinta = new Tono(0x17151b), Crema = Tono.Crema, Oro = new Tono(0xffd24f);
        public static readonly string[] Rodillo = { "completo", "chela", "piscola", "mayonesa", "aceite", "corona" };
        public static void Pintar(Pluma p, string clave, float x, float y, float tam, Tono? tinta = null)
        {
            Tono c = tinta ?? Crema; p.Guardar(); p.Mover(x, y); p.Escalar(tam / 100f);
            switch (clave)
            {
                case "avion":
                    p.Girar(-18f); Tono av = tinta ?? new Tono(0xf2614c); p.Convexo(av.Oscuro(0.25f), -34f, 2f, -48f, -26f, -36f, -26f, -14f, -4f); p.Elipse(0f, 0f, 46f, 14f, av.Claro(0.18f), av.Oscuro(0.12f)); p.Convexo(av.Oscuro(0.12f), 8f, 4f, -18f, 4f, -34f, 30f, -20f, 30f); p.Elipse(24f, -4f, 11f, 6f, new Tono(0xbfe6ff), new Tono(0x7fb9e8)); p.Circulo(46f, 0f, 5f, Oro); break;
                case "completo":
                    p.Girar(-16f); p.Rect(-46f, -6f, 92f, 32f, new Tono(0xecb266), new Tono(0xc4803e), 16f); p.Rect(-50f, -14f, 100f, 22f, new Tono(0xd8553c), new Tono(0xa83426), 11f); p.Rect(-40f, -22f, 80f, 17f, new Tono(0x9ccf62), new Tono(0x78b044), 8f); for (int i = 0; i < 5; i++) p.Circulo(-32f + i * 16f, i % 2 == 0 ? -20f : -14f, 7.5f, new Tono(0xfff4d8)); break;
                case "chela":
                    p.Marco(12f, -16f, 30f, 40f, 13f, 8f, new Tono(0xe6ecf4)); p.Rect(-32f, -26f, 54f, 70f, new Tono(0xffc842), new Tono(0xe08e22), 8f); p.Circulo(-22f, -28f, 13f, Crema); p.Circulo(-4f, -33f, 16f, Crema); p.Circulo(14f, -27f, 12f, Crema); p.Rect(-24f, -12f, 7f, 44f, new Tono(0xffe9a8), 3f); break;
                case "piscola":
                    p.Convexo(new Tono(0xaa6030), new Tono(0x60301a), -26f, -20f, 26f, -20f, 21f, 44f, -21f, 44f); p.Rect(-18f, -12f, 18f, 17f, new Tono(230, 240, 250, 190), 4f); p.Rect(1f, -4f, 17f, 16f, new Tono(230, 240, 250, 150), 4f); p.Linea(10f, -48f, 2f, 16f, 6f, new Tono(0xf2614c)); p.Marco(-28f, -30f, 56f, 12f, 5f, 4f, new Tono(0xdfe8f2)); break;
                case "mayonesa":
                    p.Rect(-28f, -20f, 56f, 64f, new Tono(0xfffbe9), new Tono(0xe6dcb8), 10f); p.Rect(-30f, -40f, 60f, 20f, new Tono(0x3f7fd0), new Tono(0x2a5aa4), 6f); p.Rect(-28f, -4f, 56f, 28f, new Tono(0x3f7fd0), 2f); p.Elipse(0f, 10f, 17f, 9f, new Tono(0xffd24f), new Tono(0xf0a92c)); break;
                case "aceite":
                    p.Rect(-9f, -48f, 18f, 24f, new Tono(0x7a5a2a), new Tono(0x5c421e), 3f); p.Convexo(new Tono(0xb9c94a), new Tono(0x7e8f26), -10f, -26f, 10f, -26f, 24f, -6f, 24f, 44f, -24f, 44f, -24f, -6f); p.Rect(-18f, 4f, 36f, 26f, new Tono(0xfff4d8), 3f); p.Elipse(-4f, 17f, 8f, 6f, new Tono(0x6f8a2a), new Tono(0x55701e), 24f); p.Rect(-18f, -8f, 5f, 46f, new Tono(255, 255, 230, 110), 2f); break;
                case "corona":
                    p.Convexo(Oro, new Tono(0xe09422), -42f, -24f, -16f, 8f, -18f, 32f, -34f, 32f); p.Convexo(Oro, new Tono(0xe09422), 42f, -24f, 34f, 32f, 18f, 32f, 16f, 8f); p.Convexo(Oro, new Tono(0xe09422), 0f, -38f, 24f, 32f, -24f, 32f); p.Rect(-36f, 24f, 72f, 14f, new Tono(0xf0a92c), 4f); p.Circulo(-42f, -26f, 7f, new Tono(0xff5fa2)); p.Circulo(0f, -40f, 8f, new Tono(0x7ed07f)); p.Circulo(42f, -26f, 7f, new Tono(0x6fb4ff)); break;
                case "ruleta": for (int i = 0; i < 12; i++) p.Porcion(0f, 0f, 44f, i * 30f, i * 30f + 30f, i == 0 ? new Tono(0x3f9a56) : i % 2 == 0 ? new Tono(0xd13f38) : new Tono(0x24202a)); p.Arco(0f, 0f, 45f, 6f, 0f, 360f, Oro); p.Circulo(0f, 0f, 15f, Oro.Oscuro(0.2f)); p.Circulo(0f, 0f, 9f, Oro); p.Circulo(27f, -20f, 6f, new Tono(0xffffff)); break;
                case "siete": p.Rect(-46f, -34f, 92f, 68f, new Tono(0x4a2470), new Tono(0x2c1448), 12f); for (int i = 0; i < 3; i++) { p.Rect(-39f + i * 27f, -24f, 24f, 48f, new Tono(0xfff6dc), 5f); p.Linea(-34f + i * 27f, -12f, -20f + i * 27f, -12f, 6f, new Tono(0xe0402f)); p.Linea(-20f + i * 27f, -12f, -29f + i * 27f, 13f, 6f, new Tono(0xe0402f)); } break;
                case "dolar": p.Circulo(0f, 2f, 40f, new Tono(0x2f7d46)); p.Circulo(0f, -1f, 38f, new Tono(0x58b56a)); p.Arco(0f, -1f, 30f, 3f, 0f, 360f, new Tono(0x2f7d46)); p.Arco(0f, -10f, 9.5f, 6f, 90f, 330f, Crema); p.Arco(0f, 9f, 9.5f, 6f, -90f, 150f, Crema); p.Linea(0f, -25f, 0f, 24f, 4.5f, Crema); break;
                case "pin": p.Convexo(c, -23f, -4f, 23f, -4f, 0f, 44f); p.Circulo(0f, -14f, 28f, c); p.Circulo(0f, -14f, 11f, Tinta); break;
                case "casa": p.Convexo(c, 0f, -42f, 46f, -3f, -46f, -3f); p.Rect(-31f, -8f, 62f, 48f, c, 5f); p.Rect(-10f, 11f, 20f, 29f, Tinta, 4f); break;
                case "comida": p.Rect(-30f, -40f, 6f, 26f, c, 3f); p.Rect(-19f, -40f, 6f, 26f, c, 3f); p.Rect(-8f, -40f, 6f, 26f, c, 3f); p.Rect(-30f, -20f, 28f, 12f, c, 6f); p.Rect(-21f, -14f, 10f, 56f, c, 5f); p.Convexo(c, 14f, -42f, 30f, -30f, 30f, 6f, 14f, 6f); p.Rect(20f, -10f, 10f, 52f, c, 5f); break;
                case "bencina": p.Rect(-34f, -40f, 46f, 80f, c, 7f); p.Rect(-26f, -31f, 30f, 22f, Tinta, 4f); p.Linea(12f, -6f, 26f, 4f, 6f, c); p.Linea(26f, 4f, 26f, 26f, 6f, c); p.Linea(26f, 26f, 38f, 22f, 6f, c); p.Linea(38f, 22f, 38f, -20f, 6f, c); p.Linea(38f, -20f, 26f, -32f, 6f, c); break;
                case "botella": p.Rect(-8f, -46f, 16f, 30f, c, 4f); p.Convexo(c, -8f, -22f, 8f, -22f, 20f, -2f, 20f, 42f, -20f, 42f, -20f, -2f); p.Rect(-14f, 6f, 28f, 20f, Tinta, 3f); break;
                case "arbol": p.Rect(-6f, 10f, 12f, 34f, c, 4f); p.Circulo(0f, -12f, 26f, c); p.Circulo(-18f, 2f, 18f, c); p.Circulo(18f, 2f, 18f, c); break;
                case "farmacia": p.Rect(-13f, -40f, 26f, 80f, c, 6f); p.Rect(-40f, -13f, 80f, 26f, c, 6f); break;
                case "disco": p.Circulo(0f, 6f, 34f, c); for (int i = -1; i <= 1; i++) { p.Linea(-32f, 6f + i * 16f, 32f, 6f + i * 16f, 3f, Tinta); p.Linea(i * 16f, -24f, i * 16f, 36f, 3f, Tinta); } p.Linea(0f, -28f, 0f, -46f, 5f, c); break;
                case "telefono": p.Rect(-24f, -44f, 48f, 88f, c, 11f); p.Rect(-17f, -33f, 34f, 60f, Tinta, 4f); p.Circulo(0f, 35f, 4f, Tinta); break;
                case "auricular": p.Girar(-40f); p.Arco(0f, 22f, 42f, 15f, 205f, 335f, c); p.Rect(-50f, -8f, 24f, 28f, c, 9f); p.Rect(26f, -8f, 24f, 28f, c, 9f); break;
                case "corazon": p.Circulo(-18f, -12f, 21f, c); p.Circulo(18f, -12f, 21f, c); p.Convexo(c, -36f, 0f, 0f, -14f, 36f, 0f, 0f, 40f); break;
                case "chat": p.Rect(-42f, -36f, 84f, 58f, c, 20f); p.Convexo(c, -24f, 16f, 4f, 18f, -28f, 42f); break;
                case "camara": p.Rect(-40f, -26f, 80f, 58f, c, 14f); p.Rect(-15f, -38f, 30f, 18f, c, 6f); p.Circulo(0f, 3f, 20f, Tinta); p.Circulo(0f, 3f, 12f, c); break;
                case "listo": p.Linea(-30f, 4f, -8f, 26f, 14f, c); p.Linea(-8f, 26f, 32f, -24f, 14f, c); break;
                case "equis": p.Linea(-24f, -24f, 24f, 24f, 14f, c); p.Linea(24f, -24f, -24f, 24f, 14f, c); break;
                case "flecha": p.Convexo(c, 0f, -42f, 34f, 14f, 0f, 2f, 0f, 2f, -34f, 14f); break;
                case "luna": p.Circulo(0f, 0f, 34f, c); p.Circulo(15f, -10f, 29f, Tinta); break;
                case "estrella": p.Estrella(0f, 3f, 5, 46f, 20f, 0f, c); break;
                case "reloj": p.Arco(0f, 0f, 37f, 9f, 0f, 360f, c); p.Linea(0f, 0f, 0f, -21f, 8f, c); p.Linea(0f, 0f, 15f, 9f, 8f, c); break;
                case "compra": p.Convexo(c, -36f, -20f, 40f, -20f, 30f, 18f, -26f, 18f); p.Linea(-48f, -34f, -38f, -34f, 7f, c); p.Linea(-38f, -34f, -26f, 18f, 7f, c); p.Circulo(-18f, 34f, 8f, c); p.Circulo(20f, 34f, 8f, c); break;
                case "paco": p.Convexo(c, -34f, -34f, 0f, -44f, 34f, -34f, 30f, 14f, 0f, 44f, -30f, 14f); p.Estrella(0f, -2f, 5, 18f, 8f, 0f, Tinta); break;
                case "pelota": p.Circulo(0f, 0f, 38f, c); p.Estrella(0f, 0f, 5, 17f, 12f, 0f, Tinta); for (int i = 0; i < 5; i++) { float a = (i * 72f - 90f) * Mate.PI / 180f; p.Linea(Mate.Cos(a) * 17f, Mate.Sen(a) * 17f, Mate.Cos(a) * 34f, Mate.Sen(a) * 34f, 5f, Tinta); } break;
                default: p.Circulo(0f, 0f, 30f, c); break;
            }
            p.Volver();
        }
        /// <summary>Qué ícono le toca a un lugar del mapa.</summary>
        public static string DeLugar(Lugar l)
        {
            if (l == null) return "pin"; string t = (l.Tipo + " " + l.Id).ToLowerInvariant(); if (t.Contains("disco")) return "disco"; if (t.Contains("bencin")) return "bencina"; if (t.Contains("comida")) return "comida"; if (t.Contains("botiller") || t.Contains("liquid") || t.Contains("bar")) return "botella"; if (t.Contains("farmac") || t.Contains("salud")) return "farmacia"; if (t.Contains("mall") || t.Contains("super") || t.Contains("tienda")) return "compra";
            if (t.Contains("pacos") || t.Contains("comisar")) return "paco"; if (t.Contains("deporte")) return "pelota"; if (t.Contains("parque") || t.Contains("plaza") || t.Contains("cerro")) return "arbol"; return "pin";
        }
        /// <summary>Cara de monito curado: pelo, hocico y ojos a medio cerrar.</summary>
        public static void Cara(Pluma p, Tono pelo, Tono panza, float x, float y, float r)
        {
            for (int i = 0; i < 18; i++) { float a = i * Mate.DosPI / 18f, l = r * (1.13f + (i * 7 % 5) * 0.035f), g = 0.2f; p.Convexo(pelo.Oscuro(0.1f), x + Mate.Cos(a - g) * r * 0.9f, y + Mate.Sen(a - g) * r * 0.9f, x + Mate.Cos(a) * l, y + Mate.Sen(a) * l, x + Mate.Cos(a + g) * r * 0.9f, y + Mate.Sen(a + g) * r * 0.9f); }
            p.Elipse(x, y, r, r, pelo.Claro(0.12f), pelo.Oscuro(0.12f)); p.Elipse(x, y + r * 0.38f, r * 0.52f, r * 0.36f, panza, panza.Oscuro(0.1f)); p.Linea(x - r * 0.2f, y + r * 0.5f, x + r * 0.22f, y + r * 0.44f, r * 0.07f, new Tono(0x4a2a1c)); p.Elipse(x, y + r * 0.2f, r * 0.12f, r * 0.09f, Tinta, Tinta);
            for (int s = -1; s <= 1; s += 2) { float ox = x + s * r * 0.36f, oy = y - r * 0.12f; p.Elipse(ox, oy, r * 0.24f, r * 0.22f, new Tono(0xfff6ec), new Tono(0xffd9d2)); p.Circulo(ox + r * 0.04f, oy + r * 0.05f, r * 0.1f, Tinta); p.Convexo(pelo.Oscuro(0.22f), ox - r * 0.27f, oy - r * 0.26f, ox + r * 0.27f, oy - r * 0.26f, ox + r * 0.26f, oy + r * (s < 0 ? 0.03f : -0.03f), ox - r * 0.26f, oy + r * (s < 0 ? -0.03f : 0.03f)); }
        }
    }
}
