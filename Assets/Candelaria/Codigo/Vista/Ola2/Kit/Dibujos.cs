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
                case "cafe": p.Marco(14f, -10f, 28f, 32f, 12f, 7f, new Tono(0xf4efe4)); p.Convexo(new Tono(0xffffff), new Tono(0xd9d0c0), -34f, -20f, 26f, -20f, 18f, 40f, -26f, 40f); p.Elipse(-4f, -20f, 30f, 8f, new Tono(0x6b3f22), new Tono(0x4a2a16)); for (int i = -1; i <= 1; i++) p.Linea(-4f + i * 14f, -32f, i * 14f + 1f, -46f, 4f, new Tono(255, 255, 255, 150)); break;
                case "hielo": p.Rect(-34f, -22f, 38f, 38f, new Tono(0xd8f2ff), new Tono(0x9fd4f2), 7f); p.Rect(2f, -8f, 34f, 34f, new Tono(0xc6eafb), new Tono(0x86c4ea), 7f); p.Rect(-20f, 10f, 34f, 32f, new Tono(0xeaf8ff), new Tono(0xaadcf6), 7f); p.Rect(-28f, -16f, 8f, 16f, new Tono(255, 255, 255, 190), 3f); break;
                case "papas": for (int i = 0; i < 6; i++) p.Rect(-28f + i * 10f, -40f + i * 7 % 12, 8f, 44f, new Tono(0xffd766), new Tono(0xe9ab35), 2f); p.Convexo(new Tono(0xe5483a), new Tono(0xb02a22), -34f, -4f, 34f, -4f, 26f, 44f, -26f, 44f); p.Elipse(0f, 18f, 12f, 12f, new Tono(0xffd24f), new Tono(0xf0a92c)); break;
                case "agua": p.Rect(-8f, -48f, 16f, 12f, new Tono(0x3f7fd0), 3f); p.Convexo(new Tono(0xbfe6ff), new Tono(0x6fb4ea), -9f, -36f, 9f, -36f, 22f, -16f, 22f, 44f, -22f, 44f, -22f, -16f); p.Rect(-22f, 0f, 44f, 20f, new Tono(0x3f7fd0)); p.Rect(-14f, -12f, 6f, 50f, new Tono(255, 255, 255, 130), 3f); break;
                case "cargador": p.Quebrada(new[] { 30f, -40f, 8f, -34f, 30f, -10f, 2f, 2f, -8f, 14f }, 5, 7f, new Tono(0xe9e4da)); p.Rect(-36f, 8f, 34f, 30f, new Tono(0xffffff), new Tono(0xcfc8bc), 6f); p.Rect(-30f, 38f, 6f, 10f, new Tono(0x9aa0ac)); p.Rect(-14f, 38f, 6f, 10f, new Tono(0x9aa0ac)); break;
                case "donuts": p.Arco(0f, 0f, 26f, 26f, 0f, 360f, new Tono(0xd99a54)); p.Arco(0f, -2f, 26f, 20f, 0f, 360f, new Tono(0xff8fc0)); for (int i = 0; i < 9; i++) { float a = i * 40f * Mate.PI / 180f; p.Linea(Mate.Cos(a) * 24f, Mate.Sen(a) * 24f - 2f, Mate.Cos(a + 0.2f) * 30f, Mate.Sen(a + 0.2f) * 30f - 2f, 4f, i % 3 == 0 ? new Tono(0xffffff) : i % 3 == 1 ? Oro : new Tono(0x6fb4ff)); } break;
                case "pano": p.Convexo(new Tono(0xe2574a), new Tono(0xb8372e), -40f, -24f, 30f, -34f, 40f, 26f, 6f, 20f, -30f, 38f); p.Linea(-24f, -22f, -16f, 28f, 6f, new Tono(255, 255, 255, 150)); p.Linea(6f, -27f, 14f, 18f, 6f, new Tono(255, 255, 255, 150)); break;
                case "petardo": p.Girar(28f); p.Rect(-15f, -18f, 30f, 58f, new Tono(0xe5483a), new Tono(0xb02a22), 6f); p.Rect(-15f, -6f, 30f, 9f, Oro); p.Linea(0f, -18f, 7f, -34f, 5f, new Tono(0xe9e4da)); p.Estrella(9f, -40f, 7, 15f, 6f, 0f, Oro); break;
                case "helado": p.Convexo(new Tono(0xe5aa62), new Tono(0xb87a36), -20f, 2f, 20f, 2f, 0f, 48f); p.Circulo(-11f, -10f, 18f, new Tono(0xffb3cf)); p.Circulo(12f, -10f, 18f, new Tono(0xfff4d8)); p.Circulo(0f, -28f, 18f, new Tono(0x9a5a36)); break;
                case "chancla": p.Girar(20f); p.Elipse(0f, 0f, 22f, 44f, new Tono(0xff7fb0), new Tono(0xd84f86)); p.Elipse(0f, 0f, 16f, 37f, new Tono(0xffa8c9), new Tono(0xf07fa8)); p.Linea(0f, -20f, -15f, 6f, 8f, new Tono(0x5a2a6a)); p.Linea(0f, -20f, 15f, 6f, 8f, new Tono(0x5a2a6a)); break;
                case "lucas": p.Girar(-12f); p.Rect(-44f, -24f, 88f, 48f, new Tono(0x7fcf8c), new Tono(0x3f9a56), 6f); p.Marco(-38f, -18f, 76f, 36f, 4f, 3f, new Tono(0xdff5dc)); p.Circulo(0f, 0f, 12f, new Tono(0xdff5dc)); p.Linea(-3f, -6f, 1f, -7f, 4f, new Tono(0x2f7d46)); p.Linea(1f, -7f, 1f, 7f, 4f, new Tono(0x2f7d46)); break;
                case "firma": p.Rect(-32f, -38f, 56f, 74f, new Tono(0xfffbe9), new Tono(0xe6dcc0), 5f); p.Rect(-24f, -26f, 36f, 5f, new Tono(0xb9ab8a), 2f); p.Rect(-24f, -14f, 40f, 5f, new Tono(0xb9ab8a), 2f); p.Quebrada(new[] { -24f, 20f, -16f, 8f, -10f, 22f, -2f, 10f, 6f, 20f }, 5, 5f, new Tono(0x3f5fd0)); p.Linea(12f, 14f, 38f, -26f, 9f, new Tono(0x3a3540)); p.Convexo(Oro, 5f, 24f, 9f, 11f, 16f, 16f); break;
                case "musica": p.Elipse(-18f, 26f, 15f, 11f, c, c); p.Elipse(24f, 18f, 15f, 11f, c, c); p.Linea(-6f, 24f, -6f, -30f, 7f, c); p.Linea(36f, 16f, 36f, -38f, 7f, c); p.Linea(-6f, -30f, 36f, -38f, 11f, c); p.Linea(-40f, 40f, 42f, -44f, 10f, new Tono(0xe5483a)); break;
                case "oreja": p.Arco(-2f, -10f, 26f, 11f, -200f, 60f, new Tono(0xf0b48a)); p.Linea(12f, 13f, -4f, 36f, 11f, new Tono(0xf0b48a)); p.Arco(-4f, -8f, 12f, 8f, -190f, 80f, new Tono(0xc98560)); p.Arco(24f, 0f, 14f, 5f, -50f, 50f, c); p.Arco(24f, 0f, 25f, 5f, -50f, 50f, c); break;
                case "silla": p.Linea(-30f, -40f, 12f, 8f, 8f, new Tono(0x6fb4ea)); p.Rect(-6f, 4f, 40f, 9f, new Tono(0x6fb4ea), 4f); p.Linea(-4f, 10f, -22f, 42f, 7f, new Tono(0xd9d0c0)); p.Linea(28f, 10f, 34f, 42f, 7f, new Tono(0xd9d0c0)); p.Linea(-14f, 24f, 30f, 24f, 5f, new Tono(0xd9d0c0)); break;
                case "bateria": p.Rect(-40f, -20f, 72f, 40f, new Tono(0x3a3540), 9f); p.Rect(32f, -8f, 8f, 16f, new Tono(0x3a3540), 3f); p.Rect(-34f, -14f, 60f, 28f, new Tono(0x1f2a22), 5f); p.Rect(-34f, -14f, 16f, 28f, new Tono(0xe5483a), 5f); p.Convexo(Oro, 8f, -13f, -5f, 3f, 3f, 3f, -1f, 14f, 13f, -3f, 5f, -3f); break;
                case "brocha": p.Girar(35f); p.Rect(-7f, -46f, 14f, 44f, new Tono(0xb87a36), 5f); p.Rect(-17f, -6f, 34f, 14f, new Tono(0x9aa0ac), 3f); p.Convexo(new Tono(0xffe04a), new Tono(0xf0a92c), -17f, 8f, 17f, 8f, 12f, 38f, 0f, 46f, -12f, 38f); break;
                case "caja": p.Convexo(new Tono(0xd9a466), new Tono(0xb87a36), -40f, -14f, 40f, -14f, 36f, 40f, -36f, 40f); p.Convexo(new Tono(0xe9bc82), -40f, -14f, -26f, -36f, 26f, -36f, 40f, -14f); p.Rect(-7f, -36f, 14f, 46f, new Tono(0xf4efe4)); p.Rect(10f, 16f, 18f, 13f, new Tono(0xfffbe9), 2f); break;
                case "baston": p.Arco(-6f, -22f, 17f, 10f, 180f, 360f, new Tono(0x9a5a2a)); p.Linea(11f, -22f, 11f, 44f, 10f, new Tono(0x9a5a2a)); p.Linea(-23f, -22f, -23f, -12f, 10f, new Tono(0x9a5a2a)); p.Rect(5f, 38f, 12f, 9f, Tinta, 3f); break;
                case "rayo": p.Convexo(Oro, new Tono(0xf0922c), 10f, -46f, -28f, 8f, -4f, 8f); p.Convexo(Oro, new Tono(0xf0922c), -4f, 8f, -12f, 46f, 28f, -10f, 4f, -10f); break;
                case "pila": p.Rect(-20f, -34f, 40f, 72f, new Tono(0x3fa860), new Tono(0x2a7a44), 7f); p.Rect(-9f, -44f, 18f, 12f, new Tono(0xcfd4dc), 3f); p.Rect(-20f, -12f, 40f, 8f, new Tono(0xdff5dc)); p.Linea(-9f, 14f, 9f, 14f, 6f, new Tono(0xffffff)); p.Linea(0f, 5f, 0f, 23f, 6f, new Tono(0xffffff)); break;
                case "huella": p.Elipse(0f, 16f, 22f, 18f, c, c); for (int i = 0; i < 4; i++) p.Elipse(-27f + i * 18f, (i == 0 || i == 3) ? -8f : -24f, 9f, 12f, c, c); break;
                case "ala": p.Arco(0f, -36f, 18f, 6f, 0f, 360f, Oro); p.Circulo(0f, 6f, 17f, Crema); for (int k = -1; k <= 1; k += 2) { p.Elipse(k * 28f, 6f, 20f, 13f, new Tono(0xffffff), new Tono(0xdfe8f2), k * -24f); p.Elipse(k * 25f, 22f, 14f, 9f, new Tono(0xffffff), new Tono(0xdfe8f2), k * -14f); } break;
                case "auto": p.Convexo(new Tono(0xffd24f), new Tono(0xf0a92c), -24f, -26f, 18f, -26f, 32f, -2f, -34f, -2f); p.Rect(-46f, -4f, 92f, 28f, new Tono(0xffd24f), new Tono(0xe09422), 9f); p.Convexo(new Tono(0xbfe6ff), -18f, -20f, 13f, -20f, 22f, -4f, -24f, -4f); p.Circulo(-24f, 24f, 11f, Tinta); p.Circulo(24f, 24f, 11f, Tinta); p.Circulo(-24f, 24f, 5f, new Tono(0xcfd4dc)); p.Circulo(24f, 24f, 5f, new Tono(0xcfd4dc)); break;
                case "polera": p.Convexo(c, c.Oscuro(0.15f), -20f, -34f, 20f, -34f, 46f, -14f, 34f, 4f, 25f, -4f, 25f, 40f, -25f, 40f, -25f, -4f, -34f, 4f, -46f, -14f); p.Arco(0f, -36f, 11f, 6f, 0f, 180f, c.Oscuro(0.35f)); break;
                case "ficha": p.Rect(-30f, -40f, 60f, 80f, new Tono(0xfffbe9), new Tono(0xe6dcc0), 7f); p.Linea(-9f, -20f, 9f, -20f, 8f, new Tono(0xe5483a)); p.Linea(9f, -20f, -3f, 24f, 8f, new Tono(0xe5483a)); break;
                default: p.Circulo(0f, 0f, 30f, c); break;
            }
            p.Volver();
        }
        /// <summary>Gestos y premios que solo existen aquí: la interfaz no los tiene como item. Vacío si no es uno de esos.</summary>
        public static string Propio(string clave)
        {
            switch (clave)
            {
                case "firma": case "musica": case "bateria": case "silla": case "baston": case "chancla": case "lucas": case "pila": return clave;
                case "dicho": return "chat"; case "gracias": return "corazon"; case "escucha": return "oreja"; case "hora": return "reloj"; case "pintura": return "brocha"; case "foto": return "camara"; case "encargo": return "caja";
                case "vida": return "corazon"; case "cura": return "farmacia"; case "sueno": return "luna"; case "poder": return "rayo"; case "pacos": return "paco"; case "dato": return "pin"; case "atajo": return "auto"; case "escolta": return "huella"; case "angel": return "ala"; default: return "";
            }
        }
        /// <summary>El color de los premios, sobre fondo oscuro.</summary>
        public static Tono Tinte(string clave) { switch (clave) { case "vida": return Tono.Rojo; case "cura": return Tono.Verde; case "sueno": case "pacos": return new Tono(0x8fc6ff); case "dato": return Tono.Ambar; default: return Crema; } }
        /// <summary>El dibujo que más se parece a esa cosa.</summary>
        public static string DeCosa(string clave)
        {
            string p = Propio(clave); if (p != "") return p; switch (clave) { case "piscola": case "chela": case "completo": case "cafe": case "hielo": case "papas": case "agua": case "cargador": case "donuts": case "pano": case "petardo": case "helado": return clave; case "bebida": case "monster": return "agua"; case "hamburguesa": case "pan_con_queso": case "empanada": return "completo"; case "suero": return "farmacia"; case "linterna_buena": return "camara"; default: return "caja"; }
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
