using System;

namespace Cande.Puro
{
    /// <summary>Textura chica (512x512) con letreros, pantallas y dibujos, pintada a mano por codigo. Fila 0 = abajo, como Texture2D.</summary>
    public static class Atlas
    {
        public const int Lado = 512, Paso = 64;
        static UV4 Cel(int x, int y, int w = 1, int h = 1) { const float m = 1.5f; return new UV4((x * Paso + m) / Lado, (y * Paso + m) / Lado, ((x + w) * Paso - m) / Lado, ((y + h) * Paso - m) / Lado); }
        /// <summary>Celda blanca: el centro, para que nada se cuele al achicar la textura.</summary>
        public static readonly UV4 Blanco = new UV4(32f / Lado, 32f / Lado, 32f / Lado, 32f / Lado);
        public static readonly UV4 Ojo = Cel(1, 0), Espiral = Cel(2, 0), Skip = Cel(3, 0), Reu = Cel(4, 0), Vip = Cel(5, 0), Chat = Cel(6, 0), Rec = Cel(7, 0),
            Patente = Cel(0, 1, 2), Carton = Cel(2, 1, 2), SeVende = Cel(4, 1, 2), Lista = Cel(6, 1), Boleta = Cel(7, 1),
            Franjas = Cel(0, 2), Cuadros = Cel(1, 2), Parches = Cel(2, 2), Naipe = Cel(3, 2), Tarot = Cel(4, 2), Teclas = Cel(5, 2), Diez = Cel(6, 2), Uni = Cel(7, 2),
            CaraMeta = Cel(0, 3), Pacos = Cel(1, 3, 2), App = Cel(3, 3), Precio = Cel(4, 3), Hartas = Cel(5, 3), Mapa = Cel(6, 3), Parrilla = Cel(7, 3),
            PatAuto = Cel(0, 4, 2), Rive = Cel(2, 4, 2), Sushi = Cel(4, 4), Rayo = Cel(5, 4), Cruz = Cel(6, 4), Papas = Cel(7, 4),
            Notebook = Cel(0, 5), Lector = Cel(1, 5), Radar = Cel(2, 5), Radio = Cel(3, 5), Teclado = Cel(4, 5, 2), Mancha = Cel(6, 5), Reclamo = Cel(7, 5), Seguidores = Cel(0, 6, 2), Taxi = Cel(2, 6), Flyer = Cel(3, 6), Diente = Cel(4, 6), Corazon = Cel(5, 6), Bidon = Cel(6, 6), Cinta = Cel(7, 6), OjoSobrio = Cel(0, 7), Regla = Cel(1, 7), Qr = Cel(2, 7), Buscada = Cel(3, 7, 2);

        static byte[] px;
        /// <summary>RGBA, 4 bytes por pixel.</summary>
        public static byte[] Pintar()
        {
            px = new byte[Lado * Lado * 4]; for (int i = 0; i < px.Length; i++) px[i] = 255;
            Globo(64, 0, true); Globo(0, 448, false);
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
                {
                    float dx = (x - 31.5f) / 31.5f, dy = (y - 31.5f) / 31.5f, r = G.Raiz(dx * dx + dy * dy), a = (float)Math.Atan2(dy, dx), s = Mate.Sen(r * 17f - a);
                    P(128 + x, y, r > 1f ? H(0x101418) : Tinte.Mezcla(H(0x1A1020), H(0xFF5FD8), G.Paso(-0.12f, 0.12f, s)));
                }
            Fondo(3, 0, 1, H(0xD7263D)); Disco(224, 32, 29, H(0xF24556)); Texto("SKIP", 224, 32, 2, H(0xFFFFFF));
            Fondo(4, 0, 1, H(0xF4F1E6)); Caja(256, 46, 64, 18, H(0x3A2C6B)); Texto("REU", 288, 55, 2, H(0xFFFFFF)); Disco(276, 26, 11, H(0xD6459B)); Rayas(292, 12, 22, 4, H(0x8A8A90));
            Fondo(5, 0, 1, H(0xE8B923)); Texto("VIP", 352, 32, 3, H(0x3B2A05));
            Fondo(6, 0, 1, H(0x0E1A22)); Caja(390, 44, 34, 9, H(0x2A3942)); Caja(404, 30, 38, 9, H(0x0F7A5F)); Caja(390, 16, 28, 9, H(0x2A3942)); Caja(408, 4, 34, 8, H(0x0F7A5F));
            Fondo(7, 0, 1, H(0x15181E)); Disco(480, 38, 11, H(0xFF3030)); Texto("REC", 480, 14, 2, H(0xFFFFFF));
            Fondo(0, 1, 2, H(0xF6F1E2)); Marco(0, 64, 128, 64, H(0xB9B09A)); Texto("PATENTE", 64, 106, 2, H(0x23232B)); Texto("EN TRÁMITE", 64, 80, 2, H(0xC0272D));
            Fondo(2, 1, 2, H(0xB98A56)); Marco(128, 64, 128, 64, H(0x8C6538)); Texto("YAPP 26", 192, 97, 3, H(0x1B1712)); Rayas(140, 72, 104, 2, H(0x9A7142));
            Fondo(4, 1, 2, H(0xFFE34D)); Marco(256, 64, 128, 64, H(0xD7263D)); Texto("SE VENDE", 320, 98, 2, H(0xD7263D)); Texto("CONVERSABLE", 320, 80, 1, H(0x23232B));
            Fondo(6, 1, 1, H(0xF7F4EA)); for (int i = 0; i < 6; i++) { Caja(398, 68 + i * 10, 40, 3, H(0x6A6A78)); Caja(389, 67 + i * 10, 5, 5, i % 2 == 0 ? H(0x2FA35A) : H(0xC0272D)); }
            Fondo(7, 1, 1, H(0xF3F0E4)); Texto("TOTAL", 480, 118, 1, H(0x444444)); for (int i = 0; i < 5; i++) { Caja(456, 74 + i * 7, 22 + (i * 7) % 11, 2, H(0x77777D)); Caja(494, 74 + i * 7, 10, 2, H(0x44444A)); }
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { P(x, 128 + y, x / 8 % 2 == 0 ? H(0xF4F1E6) : H(0x3E9BD0)); bool a = x / 16 % 2 == 0, b = y / 16 % 2 == 0; P(64 + x, 128 + y, a && b ? H(0x7A1420) : a || b ? H(0xB3263A) : H(0xD9485A)); }
            Fondo(2, 2, 1, H(0xFFFFFF)); Disco(144, 176, 12, H(0xD7263D)); Caja(164, 162, 22, 22, H(0x2A6FBF)); Disco(178, 144, 11, H(0xF2C14E)); Caja(134, 134, 24, 18, H(0x2FA35A)); Texto("OK", 146, 143, 1, H(0xFFFFFF)); Texto("CL", 175, 173, 1, H(0xFFFFFF));
            Fondo(3, 2, 1, H(0xFBF8EF)); Marco(192, 128, 64, 64, H(0xC9C3B2)); Texto("A", 202, 180, 2, H(0xC0272D)); Rombo(224, 160, 15, H(0xC0272D));
            Fondo(4, 2, 1, H(0x3A2370)); Marco(256, 128, 64, 64, H(0xF2C14E)); Estrella(288, 160, 21, H(0xF2C14E)); Disco(288, 160, 6, H(0x3A2370));
            Fondo(5, 2, 1, H(0xD9DCE2)); for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) Caja(325 + i * 14, 131 + j * 10, 10, 7, i == 3 ? H(0xF26B3A) : H(0x565B68)); Caja(325, 173, 54, 15, H(0xA9C48B)); Texto("12.000", 354, 180, 1, H(0x20301A));
            Fondo(6, 2, 1, H(0xD7263D)); Texto("10", 416, 160, 5, H(0xFFFFFF));
            Fondo(7, 2, 1, H(0xFFFFFF)); Texto("UNI", 480, 168, 3, H(0xC8414E)); Texto("OF USA", 480, 146, 1, H(0x2A3B66)); Caja(454, 138, 52, 2, H(0xC8414E));
            Fondo(0, 3, 1, H(0x0B1020)); Disco(18, 230, 6, H(0x9FC2FF)); Disco(46, 230, 6, H(0x9FC2FF)); for (int i = -16; i <= 16; i++) { int yy = 206 + i * i / 26; Caja(32 + i, yy, 1, 4, H(0x9FC2FF)); }
            Fondo(1, 3, 2, H(0xFFFFFF)); Caja(64, 206, 128, 34, H(0x1F6B3E)); Texto("PACOS", 128, 223, 4, H(0xFFFFFF));
            Fondo(3, 3, 1, H(0x14151A)); Texto("TU", 224, 232, 2, H(0xFFFFFF)); Texto("APP", 224, 210, 3, H(0x39D98A));
            Fondo(4, 3, 1, H(0x2B2B33)); Texto("ITALIANO", 288, 244, 1, H(0xFFE08A)); Texto("$2.990", 288, 226, 1, H(0xFF6B5A)); Texto("$3.990", 288, 212, 1, H(0x6DBE45)); Texto("$?.??0", 288, 199, 1, H(0xFFFFFF));
            Fondo(5, 3, 1, H(0xFFFFFF)); for (int i = 0; i < 26; i++) Disco(324 + (int)(G.Azar(i + 3) * 56), 196 + (int)(G.Azar(i + 71) * 56), 3 + i % 3, i % 3 == 0 ? H(0xF2C14E) : i % 3 == 1 ? H(0xD7263D) : H(0x3E9BD0));
            Fondo(6, 3, 1, H(0xDDE6D5)); Caja(384, 218, 64, 5, H(0xFFFFFF)); Caja(410, 192, 6, 64, H(0xFFFFFF)); Caja(410, 218, 5, 30, H(0x3E7BFF)); Disco(412, 246, 5, H(0xD7263D)); Caja(420, 196, 24, 18, H(0xA9D29A));
            Fondo(7, 3, 1, H(0x2A211C)); for (int i = 0; i < 8; i++) Caja(448, 195 + i * 8, 64, 3, H(0x77716C));
            Fondo(0, 4, 2, H(0xF4F4F0)); Marco(0, 256, 128, 64, H(0x23232B)); Texto("CAN 407", 64, 290, 3, H(0x1A1A20)); Texto("CHILE", 64, 268, 1, H(0x1A1A20));
            Fondo(2, 4, 2, H(0x0B0910)); Texto("RIVE", 192, 296, 4, H(0x00E5A8)); Texto("MODS", 192, 270, 2, H(0xFF3DF2));
            Fondo(4, 4, 1, H(0xF4F1E6)); Disco(288, 288, 24, H(0x4FA8D8)); Disco(288, 288, 17, H(0xF4F1E6)); Disco(288, 288, 10, H(0xE9907A));
            Fondo(5, 4, 1, H(0x5B2A9C)); Franja(362, 318, 326, 286, 15, H(0xFFD23F)); Franja(336, 292, 362, 290, 13, H(0xFFD23F)); Franja(362, 292, 330, 258, 13, H(0xFFD23F)); Caja(320, 278, 64, 21, H(0x3A1670)); Texto("WAJA", 352, 288, 2, H(0xFFFFFF));   // lata inventada: un rayo
            Fondo(6, 4, 1, H(0xFFFFFF)); Caja(408, 264, 16, 48, H(0x2FB36B)); Caja(392, 280, 48, 16, H(0x2FB36B));
            Fondo(7, 4, 1, H(0xF2B632)); Caja(448, 278, 64, 26, H(0xC0272D)); Texto("PAPAS", 480, 291, 2, H(0xFFFFFF)); Disco(466, 267, 6, H(0xFFE08A)); Disco(490, 268, 7, H(0xFFE08A));
            Fondo(0, 5, 1, H(0x07120F)); for (int i = 0; i < 9; i++) Caja(5 + (i * 5) % 14, 325 + i * 6, 18 + (i * 13) % 26, 2, i % 3 == 0 ? H(0x00E5A8) : H(0x3FA38A));
            Fondo(1, 5, 1, H(0xF4F4F0)); for (int i = 0; i < 17; i++) Caja(70 + i * 3, 334, 1 + i % 2, 36, H(0x111111));
            Fondo(2, 5, 1, H(0x101510)); Texto("88", 160, 356, 4, H(0xFF4A2A)); Texto("KM/H", 160, 334, 1, H(0xFF4A2A));
            Fondo(3, 5, 1, H(0x1B1D22)); for (int i = 0; i < 6; i++) for (int j = 0; j < 5; j++) Disco(200 + i * 10, 328 + j * 9, 2, H(0x5B606C));
            Fondo(4, 5, 2, H(0x2A2D36)); for (int i = 0; i < 14; i++) for (int j = 0; j < 5; j++) Caja(260 + i * 9, 325 + j * 12, 7, 9, (i + j) % 7 == 0 ? H(0x36E0D0) : H(0x5C6272));
            Fondo(6, 5, 1, H(0xF4F1E8)); Disco(402, 362, 9, H(0xE9D67A)); Disco(424, 344, 12, H(0xC0392B)); Disco(408, 336, 6, H(0x6DBE45)); Disco(432, 368, 5, H(0x6DBE45)); Disco(394, 340, 4, H(0xE9D67A));
            Fondo(7, 5, 1, H(0xFFFFFF)); Texto("!", 480, 352, 7, H(0xD7263D));
            Fondo(0, 6, 2, H(0x23121C)); Texto("23", 40, 416, 4, H(0xFFFFFF)); Texto("SEGUIDORES", 92, 416, 1, H(0xFFB3D1)); Disco(14, 416, 6, H(0xFF4F7B));
            Fondo(2, 6, 1, H(0xF6C915)); Texto("¿LIBRE?", 160, 416, 1, H(0x1A1A1A)); Marco(128, 384, 64, 64, H(0x1A1A1A));
            Fondo(3, 6, 1, H(0xFF8A1F)); Texto("GRATIS", 224, 430, 1, H(0xFFFFFF)); Texto("HASTA", 224, 414, 1, H(0x1B1B3A)); Texto("LAS 12", 224, 402, 1, H(0x1B1B3A));
            Fondo(4, 6, 1, H(0xFFFFFF)); for (int i = 1; i < 8; i++) Caja(256 + i * 8, 384, 1, 64, H(0xC9C3B8)); Caja(256, 415, 64, 2, H(0xB9B0A4));
            Fondo(5, 6, 1, H(0xFFFFFF)); Corazones(352, 414, H(0xE8324F)); Fondo(6, 6, 1, H(0xBFE4F2)); Caja(384, 400, 64, 20, H(0x2A6FBF)); Texto("AGUA", 416, 410, 2, H(0xFFFFFF)); Fondo(7, 6, 1, H(0xC49A63)); Caja(474, 384, 12, 64, H(0xE4CFA2)); Caja(448, 410, 64, 10, H(0xE4CFA2)); Texto("USA", 463, 432, 2, H(0x6B4B25));
            Fondo(1, 7, 1, H(0xFFFFFF)); Texto("REGLA", 96, 490, 1, H(0xD7263D)); Texto("9", 96, 468, 4, H(0x23232B)); Fondo(2, 7, 1, H(0xFFFFFF)); for (int i = 0; i < 10; i++) for (int j = 0; j < 10; j++) if (G.Azar(i * 13 + j * 7 + 2) > 0.5f || i < 3 && j < 3 || i > 6 && j > 6 || i < 3 && j > 6) Caja(135 + i * 5, 455 + j * 5, 5, 5, H(0x1E7A45));
            Fondo(3, 7, 2, H(0xF4F1E6)); Marco(192, 448, 128, 64, H(0xB9B09A)); Texto("SE BUSCA", 256, 492, 2, H(0x23232B)); Texto("HAY RECOMPENSA", 256, 468, 1, H(0xC0272D));
            byte[] r0 = px; px = null; return r0;
        }

        /// <summary>Blanco del ojo (el centro mira a +Z). Curado: rosado casi desde la pupila y con venas gruesas, para que se note de lejos. Sobrio: blanco hueso y apenas el borde rojo.</summary>
        static void Globo(int ox, int oy, bool curado)
        {
            Tinte centro = curado ? new Tinte(1f, 0.93f, 0.89f) : new Tinte(0.99f, 0.965f, 0.93f), orilla = curado ? new Tinte(0.94f, 0.50f, 0.45f) : new Tinte(0.95f, 0.60f, 0.55f), sangre = curado ? new Tinte(0.78f, 0.12f, 0.12f) : new Tinte(0.80f, 0.16f, 0.14f);
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
                {
                    float dx = (x - 31.5f) / 31.5f, dy = (y - 31.5f) / 31.5f, r = G.Raiz(dx * dx + dy * dy), a = (float)Math.Atan2(dy, dx), vena = 0f; Tinte c = Tinte.Mezcla(centro, orilla, curado ? G.Paso(0.26f, 0.96f, r) * 0.92f : G.Paso(0.52f, 1.02f, r) * 0.85f);
                    for (int k = 0; k < 11; k++) { float va = k * 0.571f + G.Azar(k + 5) * 0.4f, w = (float)Math.Sin(r * 13f + k * 2.1f) * 0.10f, d = G.Abs(Mate.Angulo(a - va - w)) * r, desde = curado ? 0.28f + G.Azar(k + 40) * 0.18f : 0.40f + G.Azar(k + 40) * 0.22f; if (r > desde) vena = Math.Max(vena, 1f - d / (curado ? 0.044f : 0.030f)); }
                    P(ox + x, oy + y, Tinte.Mezcla(c, sangre, Mate.Uno(vena) * (curado ? 0.85f * G.Paso(0.24f, 0.48f, r) : 0.62f * G.Paso(0.36f, 0.7f, r))));
                }
        }

        static Tinte H(uint v) { return Tinte.De(v); }
        static void P(int x, int y, Tinte c) { if (x < 0 || y < 0 || x >= Lado || y >= Lado) return; int i = (y * Lado + x) * 4; px[i] = B(c.R); px[i + 1] = B(c.G); px[i + 2] = B(c.B); px[i + 3] = 255; }
        public static byte B(float v) { return (byte)Mate.Limitar((int)(v * 255f + 0.5f), 0, 255); }
        static void Caja(int x, int y, int w, int h, Tinte c) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) P(x + i, y + j, c); }
        static void Fondo(int cx, int cy, int w, Tinte c) { Caja(cx * Paso, cy * Paso, w * Paso, Paso, c); }
        static void Marco(int x, int y, int w, int h, Tinte c) { Caja(x, y, w, 3, c); Caja(x, y + h - 3, w, 3, c); Caja(x, y, 3, h, c); Caja(x + w - 3, y, 3, h, c); }
        static void Rayas(int x, int y, int w, int n, Tinte c) { for (int i = 0; i < n; i++) Caja(x, y + i * 7, w - i * 3 % 7, 2, c); }
        static void Disco(int x, int y, int r, Tinte c) { for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++) if (i * i + j * j <= r * r) P(x + i, y + j, c); }
        /// <summary>Linea gruesa entre dos puntos.</summary>
        static void Franja(int x0, int y0, int x1, int y1, int g, Tinte c) { int n = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)); for (int i = 0; i <= n; i++) Caja(x0 + (x1 - x0) * i / n - g / 2, y0 + (y1 - y0) * i / n, g, 1, c); }
        static void Rombo(int x, int y, int r, Tinte c) { for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++) if (Math.Abs(i) * 1.3f + Math.Abs(j) <= r) P(x + i, y + j, c); }
        static void Estrella(int x, int y, int r, Tinte c) { for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++) { float a = (float)Math.Atan2(i, j), d = G.Raiz(i * i + j * j), k = G.Abs(Mate.Angulo(a * 5f)) / Mate.PI; if (d < r * (1f - 0.55f * k)) P(x + i, y + j, c); } }
        static void Corazones(int x, int y, Tinte c) { for (int j = -26; j <= 26; j++) for (int i = -28; i <= 28; i++) { float a = i / 20f, b = j / 20f, q = a * a + b * b - 1f; if (q * q * q - a * a * b * b * b <= 0f) P(x + i, y + j, c); } }

        // letra de 5x7, una cadena de filas en hexadecimal (bit 4 = izquierda)
        const string Letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!?$./¿¡", ConTilde = "ÁÉÍÓÚÑ", SinTilde = "AEIOUN";
        static readonly string[] Dibujo = {
            "0E11111F111111","1E11111E11111E","0E11101010110E","1E11111111111E","1F10101E10101F","1F10101E101010","0E11101711110F","1111111F111111","0E04040404040E","0702020202120C","11121418141211","1010101010101F","111B1515111111","11191513111111","0E11111111110E",
            "1E11111E101010","0E11111115120D","1E11111E141211","0F10100E01011E","1F040404040404","1111111111110E","11111111110A04","11111115151B11","11110A040A1111","11110A04040404","1F01020408101F",
            "0E11131519110E","040C040404040E","0E11010204081F","1F02040201110E","02060A121F0202","1F101E0101110E","0608101E11110E","1F010204080808","0E11110E11110E","0E11110F01020C","04040404040004","0E110102040004","040F140E051E04","00000000000C0C","01020204080810","0400040810110E","04000404040404" };
        /// <summary>Texto centrado en (cx, cy). La tilde y la raya de la Ñ van encima de la letra y no cuentan para centrar.</summary>
        static void Texto(string s, int cx, int cy, int esc, Tinte c)
        {
            int w = 0; foreach (char ch in s) w += ch == ' ' ? 3 * esc : 6 * esc; w -= esc; int x = cx - w / 2, y0 = cy + 7 * esc / 2;
            foreach (char ch in s)
            {
                if (ch == ' ') { x += 3 * esc; continue; }
                int q = ConTilde.IndexOf(ch); if (ch == 'Ñ') Caja(x + esc, y0 + esc, 3 * esc, esc, c); else if (q >= 0) { Caja(x + 2 * esc, y0 + esc, esc, esc, c); Caja(x + 3 * esc, y0 + 2 * esc, esc, esc, c); }
                int k = Letras.IndexOf(q >= 0 ? SinTilde[q] : ch); if (k >= 0) for (int f = 0; f < 7; f++) { int b = Convert.ToInt32(Dibujo[k].Substring(f * 2, 2), 16); for (int i = 0; i < 5; i++) if ((b >> (4 - i) & 1) != 0) Caja(x + i * esc, y0 - (f + 1) * esc, esc, esc, c); }
                x += 6 * esc;
            }
        }
    }

    /// <summary>Textura repetible de mechones: R = alto del mechon, G = tono al azar por mechon, B = manchones grandes.</summary>
    public static class TexturaPelo
    {
        public const int Lado = 256;
        public static byte[] Pintar(int porLado = 24)
        {
            byte[] px = new byte[Lado * Lado * 4]; float cel = Lado / (float)porLado; float[] X = new float[porLado * porLado], Y = new float[X.Length], A = new float[X.Length], T = new float[X.Length];
            for (int i = 0; i < X.Length; i++) { X[i] = (i % porLado + 0.12f + G.Azar(i * 3) * 0.76f) * cel; Y[i] = (i / porLado + 0.12f + G.Azar(i * 5 + 1) * 0.76f) * cel; A[i] = 0.62f + 0.38f * G.Azar(i * 7 + 2); T[i] = G.Azar(i * 11 + 9); }
            for (int y = 0; y < Lado; y++) for (int x = 0; x < Lado; x++)
                {
                    int cx = (int)(x / cel), cy = (int)(y / cel); float alto = 0f, tono = 0.5f;
                    for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++)
                        {
                            int gx = (cx + i + porLado) % porLado, gy = (cy + j + porLado) % porLado, k = gy * porLado + gx; float dx = G.Abs(x + 0.5f - X[k]), dy = G.Abs(y + 0.5f - Y[k]); if (dx > Lado / 2) dx = Lado - dx; if (dy > Lado / 2) dy = Lado - dy;
                            float r = (dx * dx + dy * dy) / (cel * cel * 0.92f), h = A[k] * (1f - r); if (h > alto) { alto = h; tono = T[k]; }
                        }
                    float u = x / (float)Lado * Mate.DosPI, v = y / (float)Lado * Mate.DosPI, m = 0.5f + 0.25f * Mate.Sen(u + 1.3f * Mate.Sen(v)) + 0.25f * Mate.Cos(2f * v + Mate.Sen(u * 2f));
                    int o = (y * Lado + x) * 4; px[o] = Atlas.B(alto); px[o + 1] = Atlas.B(tono); px[o + 2] = Atlas.B(m); px[o + 3] = 255;
                }
            return px;
        }
    }
}
