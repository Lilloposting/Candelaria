using System;

namespace Cande.Previa
{
    /// <summary>Dibujos planos de la previa en un cuadro de 100 x 100: el ícono de cada recuerdo y los afiches con letras. Las fotos y todo lo que tenga gente es 3D: ver FotosHub.</summary>
    public static class EstampasHub
    {
        const uint Crema = 0xFDF3D6, Negro = 0x17131C, Ambar = 0xFDB43A, Rosa = 0xFF5FA2, Cafe = 0x6A4028, Verde = 0x4F9D5B, Rojo = 0xD6423B, Celeste = 0x7FD3EA;

        static void Tarro(PincelHub p, float x, float y, float w) { p.Redondo(x, y - w * 1.15f, w, w * 1.15f, w * 0.16f, 0xFBF3D2); p.Redondo(x + w * 0.04f, y - w * 1.36f, w * 0.92f, w * 0.27f, w * 0.06f, 0x2B5FC4); p.Rect(x, y - w * 0.82f, w, w * 0.5f, 0x2B5FC4); p.Texto("MAYO", x + w * 0.5f, y - w * 0.46f, w * 0.24f, w * 0.055f, 0xFFFFFF, w * 0.8f); }

        // ---------- recuerdos y cosas ----------
        /// <summary>Ícono de un recuerdo (por su id de final) o de una cosa personal: celular, billetera, llaves, bolsillo, mano, nada.</summary>
        public static void Icono(PincelHub p, string id)
        {
            switch (id)
            {
                case "mi_casa": for (int s = 0; s < 2; s++) { p.Guardar(); p.Mover(30 + s * 40, 54 - s * 8, -90 + s * 14); p.Redondo(-34, -15, 66, 30, 15, 0x3E7F63); p.Redondo(-30, -11, 26, 22, 10, 0x2C5E49); for (int i = 0; i < 6; i++) p.Circulo(6 + i / 2 * 8, i % 2 == 0 ? -5 : 5, 2.4f, 0x1F4A39); p.Volver(); } break;
                case "mi_casa_lejos": for (int i = 0; i < 5; i++) p.Estrella(50 + Mate.Sen((i - 2) * 0.62f) * 36, 66 - Mate.Cos((i - 2) * 0.62f) * 30, i == 2 ? 17 : 13, Ambar); p.Texto("5.0", 50, 86, 15, 3.2f, Crema); break;
                case "casabdo": p.Redondo(8, 26, 84, 50, 18, 0xF6F1E6); p.Redondo(16, 34, 68, 34, 12, 0xFFFFFF); p.Texto("ABDO", 50, 58, 14, 2.6f, 0x6A4C9C); break;
                case "playa_de_aro": p.Poli(0xF6F1E6, 18, 18, 80, 14, 86, 82, 24, 88); for (int i = 0; i < 4; i++) p.Poli(0x3E7F63, 19 + i * 0.4f, 28 + i * 15, 81 + i * 1.3f, 24 + i * 15, 81.4f + i * 1.3f, 29 + i * 15, 19.4f + i * 0.4f, 33 + i * 15); break;
                case "mayonesa": Tarro(p, 24, 88, 52); break;
                case "donde_pepo": p.Elipse(50, 74, 42, 11, 0xFFFFFF); p.Poli(0xE9B45C, 16, 66, 78, 40, 86, 62, 24, 80); p.Poli(0x5C2E12, 16, 56, 72, 26, 86, 46, 24, 68); p.Poli(0xC98A3C, 16, 56, 24, 68, 24, 80, 16, 66); break;
                case "donde_un_amigo": p.Redondo(24, 10, 52, 80, 4, 0xF1E7D2); for (int i = 0; i < 4; i++) p.Rect(24, 22 + i * 16, 52, 7, 0xE76F51); p.Rect(20, 8, 60, 5, Cafe); break;
                case "todos_juntos": p.Arco(32, 34, 17, 10, 0, 360, Ambar); p.Palo(44, 46, 82, 82, 10, Ambar); p.Palo(70, 70, 80, 60, 9, Ambar); p.Palo(60, 60, 69, 51, 8, Ambar); break;
                case "donde_una_mina": p.Palo(20, 84, 66, 38, 11, Rosa); p.Palo(64, 40, 84, 20, 13, 0xF8A9CB); for (int i = 0; i < 4; i++) p.Palo(62 + i * 6, 34 - i * 6, 54 + i * 6, 26 - i * 6, 5, 0xFFFFFF); break;
                case "after": p.Redondo(22, 8, 56, 84, 8, 0x3A3742); p.Circulo(50, 62, 21, 0x17151B); p.Circulo(50, 62, 13, 0x6B6474); p.Circulo(50, 62, 5, 0x17151B); p.Circulo(50, 26, 11, 0x17151B); p.Circulo(50, 26, 5.5f, 0x6B6474); break;
                case "copec": p.Redondo(6, 44, 88, 26, 13, 0xE2A85C); p.Redondo(2, 40, 96, 14, 7, 0xB04A2A); p.Redondo(10, 34, 80, 12, 6, 0x9CC25A); for (int i = 0; i < 6; i++) p.Palo(14 + i * 13, 32, 22 + i * 13, 42, 4, 0xFFF6DC); for (int i = 0; i < 3; i++) p.Palo(30 + i * 20, 22, 30 + i * 20, 12, 3, Celeste); break;
                case "mcdo": p.Poli(Rojo, 20, 42, 80, 42, 74, 90, 26, 90); p.Arco(50, 40, 18, 6, 180, 360, 0xFFC72C); p.Circulo(50, 66, 12, 0xFFC72C); p.Circulo(46, 64, 2, Negro); p.Circulo(54, 64, 2, Negro); p.Arco(50, 66, 6, 2, 20, 160, Negro); break;
                case "banca": for (int i = 0; i < 3; i++) p.Rect(10, 22 + i * 12, 80, 8, 0x8A5A34); p.Rect(6, 58, 88, 9, 0xA87042); p.Rect(16, 66, 7, 24, 0x4A4552); p.Rect(77, 66, 7, 24, 0x4A4552); break;
                case "conos": p.Poli(0xF27A2B, 22, 22, 38, 12, 45, 30, 55, 30, 62, 12, 78, 22, 85, 88, 15, 88); p.Poli(0xC9561C, 45, 30, 55, 30, 50, 50); p.Rect(15, 54, 70, 8, 0xE8F06A); p.Rect(15, 70, 70, 8, 0xE8F06A); p.Rect(46, 50, 8, 38, 0xC9561C); break;
                case "calle": p.Poli(0xF27A2B, 24, 84, 44, 8, 56, 8, 76, 84); p.Poli(0xFFFFFF, 34, 47, 66, 47, 70, 62, 30, 62); p.Poli(0xFFFFFF, 41, 21, 59, 21, 61.6f, 31, 38.4f, 31); p.Redondo(10, 82, 80, 10, 3, 0xD8611B); break;
                case "vieja": p.Circulo(50, 50, 24, 0xA8D84A); for (int i = 0; i < 9; i++) { float g = i * Mate.DosPI / 9; p.Palo(50 + Mate.Cos(g) * 22, 50 + Mate.Sen(g) * 22, 50 + Mate.Cos(g) * 36, 50 + Mate.Sen(g) * 36, 5, 0x7FB02E); p.Circulo(50 + Mate.Cos(g) * 38, 50 + Mate.Sen(g) * 38, 5.5f, 0xA8D84A); } p.Circulo(42, 46, 6, 0xFFFFFF); p.Circulo(58, 46, 6, 0xFFFFFF); p.Circulo(43, 48, 2.6f, Negro); p.Circulo(57, 48, 2.6f, Negro); p.Arco(50, 54, 8, 2.8f, 20, 160, Negro); break;
                case "preso": p.Circulo(50, 50, 38, 0xC98A4A); p.Circulo(50, 47, 34, 0xF27CA6); p.Circulo(50, 48, 12, 0x2A2632); { uint[] k = { 0xFFFFFF, Ambar, Celeste, 0x3E7F63 }; for (int i = 0; i < 12; i++) { float g = i * 0.62f, r = 19 + i % 3 * 4.6f, x = 50 + Mate.Cos(g) * r, y = 47 + Mate.Sen(g) * r; p.Palo(x, y, x + 4, y + 2.4f, 2.6f, k[i % 4]); } } break;
                case "noqueado": p.Poli(0xC8414E, 14, 50, 24, 24, 54, 14, 84, 30, 88, 60, 64, 84, 30, 80); p.Poli(0xE07A7E, 24, 50, 32, 32, 54, 24, 74, 36, 76, 58, 60, 72, 34, 70); p.Arco(50, 48, 16, 5, 200, 380, 0xFBE3D8); p.Circulo(38, 58, 6, 0xFBE3D8); break;
                case "mapocho": for (int s = -1; s <= 1; s += 2) { p.Elipse(50 + s * 23, 48, 20, 28, Ambar); p.Elipse(50 + s * 23, 48, 9, 15, 0x2A2632); p.Circulo(50 + s * 30, 30, 4, 0xFFF3C8); } p.Rect(44, 44, 12, 7, 0xE08E22); break;
                case "cana_mortal": p.Redondo(6, 36, 38, 28, 12, 0x17151B); p.Redondo(56, 36, 38, 28, 12, 0x17151B); p.Rect(40, 40, 20, 6, 0x17151B); p.Palo(14, 44, 24, 42, 4, 0x8A8494); p.Palo(64, 44, 74, 42, 4, 0x8A8494); p.Redondo(6, 34, 88, 6, 3, Ambar); break;
                case "una_chela": p.Poli(0xD8B98A, 24, 20, 76, 20, 80, 92, 20, 92); p.Poli(0xB99560, 24, 20, 33, 26, 42, 20, 50, 26, 58, 20, 67, 26, 76, 20, 76, 14, 24, 14); p.Circulo(40, 54, 3.4f, Negro); p.Circulo(60, 54, 3.4f, Negro); p.Arco(50, 74, 9, 3.4f, 200, 340, Negro); break;
                case "intocable": p.Poli(0xFFFFFF, 10, 72, 12, 40, 34, 36, 48, 54, 82, 58, 92, 72); p.Redondo(6, 70, 88, 12, 6, Rojo); p.Poli(0x2B5FC4, 28, 64, 38, 46, 46, 54, 38, 66); for (int i = 0; i < 3; i++) p.Palo(42 + i * 9, 50 + i * 2.5f, 38 + i * 9, 57 + i * 2.5f, 3, 0x4A4552); break;
                case "monje": p.Arco(50, 26, 14, 6, 0, 360, 0xC9C4D0); p.Palo(50, 40, 50, 50, 5, 0xC9C4D0); p.Redondo(24, 48, 52, 42, 8, 0x2B5FC4); p.Texto("MI", 50, 68, 11, 2.6f, Crema); p.Texto("VIEJO", 50, 83, 10, 2.3f, Crema, 42); break;
                case "jefa": p.Poli(Rojo, 12, 22, 34, 18, 56, 52, 92, 66, 92, 76, 50, 74, 26, 46); p.Palo(22, 32, 20, 82, 7, Rojo); p.Poli(0x8C1F22, 20, 26, 34, 20, 54, 52, 46, 58); break;
                case "tour": p.Redondo(6, 24, 88, 54, 8, 0x3E7F63); p.Rect(6, 34, 88, 10, 0x17151B); p.Texto("CLIENTE", 34, 57, 8, 1.8f, Crema, 46); for (int i = 0; i < 6; i++) { p.Circulo(18 + i * 12.6f, 68, 4.6f, i < 5 ? Ambar : 0x2C5E49u); } break;
                case "completo": p.Poli(0xFFD24F, 12, 74, 10, 28, 30, 48, 50, 16, 70, 48, 90, 28, 88, 74); p.Rect(12, 70, 76, 13, 0xE08E22); p.Circulo(50, 62, 6, Rojo); p.Circulo(28, 64, 4.4f, Celeste); p.Circulo(72, 64, 4.4f, Celeste); p.Circulo(50, 14, 5, Ambar); p.Circulo(10, 26, 4.6f, Ambar); p.Circulo(90, 26, 4.6f, Ambar); break;
                case "celular": p.Redondo(26, 6, 48, 88, 9, 0x17151B); p.Redondo(31, 15, 38, 66, 3, 0x4FA8F0); p.Redondo(36, 22, 28, 14, 3, 0xFFFFFF); p.Redondo(36, 42, 22, 11, 3, 0xA9E5B4); p.Circulo(50, 87, 3.4f, 0x4A4552); break;
                case "billetera": p.Redondo(8, 26, 84, 56, 10, 0x8A5A34); p.Redondo(8, 20, 76, 20, 8, 0x6A4028); p.Redondo(60, 44, 36, 20, 8, 0xA87042); p.Circulo(70, 54, 4.6f, Ambar); break;
                case "llaves": p.Arco(34, 32, 16, 8, 0, 360, Ambar); p.Palo(45, 44, 78, 80, 9, Ambar); p.Palo(68, 69, 77, 60, 8, Ambar); p.Palo(34, 48, 28, 82, 8, 0xC9C4D0); p.Palo(28, 78, 40, 80, 7, 0xC9C4D0); break;
                case "bolsillo": p.Poli(0x4C70A6, 14, 24, 86, 24, 82, 72, 50, 90, 18, 72); p.Rect(12, 16, 76, 13, 0x36517A); for (int i = 0; i < 6; i++) p.Palo(24 + i * 10, 35, 29 + i * 10, 35, 2.4f, Ambar); break;
                case "mano": p.Redondo(26, 40, 48, 46, 16, 0xE8B58E); for (int i = 0; i < 4; i++) p.Palo(32 + i * 12, 46, 30 + i * 13.2f, 18 + (i == 0 || i == 3 ? 7 : 0), 10.5f, 0xE8B58E); p.Palo(28, 64, 10, 48, 11, 0xE8B58E); break;
                case "puerta": p.Redondo(24, 8, 52, 84, 3, 0x4DFF8A); p.Rect(30, 14, 40, 78, 0x1C2A24); p.Circulo(62, 54, 4, Ambar); break;
                case "candado": p.Arco(50, 40, 17, 9, 180, 360, 0x8B8292); p.Rect(28.5f, 38, 9, 14, 0x8B8292); p.Rect(62.5f, 38, 9, 14, 0x8B8292); p.Redondo(20, 48, 60, 42, 8, 0xA89DB4); p.Circulo(50, 65, 6, 0x2A2632); p.Rect(47, 66, 6, 13, 0x2A2632); break;
                case "ojo": p.Elipse(50, 50, 42, 25, Crema); p.Circulo(50, 50, 18, 0x3E7F63); p.Circulo(50, 50, 9, Negro); p.Circulo(44, 44, 4.4f, 0xFFFFFF); break;
                default: p.Texto("?", 50, 76, 50, 9, 0x7A7282); break;
            }
        }

        // ---------- afiches y easter eggs (100 de ancho, el alto lo da AtlasHub) ----------
        public static void Afiche(PincelHub p, string id)
        {
            switch (id)
            {
                case "dj": p.Degradado(0, 0, 100, 133, 0x3A1060, 0xE8327C); for (int i = 0; i < 9; i++) p.Poli(i % 2 == 0 ? 0x5B1A80u : 0x8C2090u, 50, 70, -20 + i * 16, 0, -8 + i * 16, 0); p.Circulo(50, 70, 30, Negro); p.Circulo(50, 70, 22, 0x2A2632); p.Circulo(50, 70, 10, Ambar); p.Texto("DJ TEMÓN", 50, 26, 14, 3, Crema, 88); p.Texto("TODA LA NOCHE", 50, 116, 8, 1.7f, Crema, 84); p.Texto("LA MISMA CUMBIA", 50, 127, 6, 1.3f, Ambar, 84); break;
                case "promo": p.Degradado(0, 0, 100, 133, 0x0E4F56, 0x1F8A7A); p.Poli(0xBFE4EF, 32, 44, 68, 44, 64, 96, 36, 96); p.Poli(0x7A3E1C, 33, 54, 67, 54, 64, 94, 36, 94); for (int i = 0; i < 3; i++) p.Redondo(38 + i * 8, 58 + i % 2 * 9, 8, 8, 2, 0xDDF2F6); p.Palo(58, 90, 70, 34, 2.4f, Rojo); p.Circulo(66, 44, 7, 0xB6D94C); p.Texto("PISCOLA", 50, 27, 15, 3.2f, Ambar, 82); p.Texto("70/30", 50, 116, 14, 3, Crema); p.Texto("O AL REVÉS", 50, 128, 6, 1.3f, Crema); break;
                case "bano": p.Rect(0, 0, 100, 60, 0x2B5FC4); p.Texto("BAÑO", 50, 32, 17, 3.6f, 0xFFFFFF, 84); p.Texto("1 CHELA, 1 VUELTA", 50, 50, 6.5f, 1.4f, 0xFFFFFF, 88); break;
                case "patente": p.Redondo(0, 0, 100, 36, 4, 0xF6F1E6); p.Redondo(2.4f, 2.4f, 95.2f, 31.2f, 3, 0x33313B); p.Redondo(4, 4, 92, 28, 2.4f, 0xF6F1E6); p.Texto("EN.TR.", 34, 25, 15, 3.6f, 0x17131C, 50); p.Texto("4M1T3", 76, 26.5f, 13, 4.4f, 0x17131C, 30); p.Linea(1.6f, 0x17131C, 58, 29, 74, 30.5f, 92, 28); p.Texto("CHILE", 50, 9.4f, 3.6f, 0.9f, 0x2B5FC4); break;
                case "encuesta": p.Rect(0, 0, 100, 125, 0xFBF6E8); p.Rect(0, 0, 100, 26, 0x3E7F63); p.Texto("CANDE", 50, 12, 8, 1.9f, 0xFFFFFF); p.Texto("EL VIERNES?", 50, 22.5f, 7, 1.6f, 0xFFFFFF, 84); { string[] t = { "SI", "NO", "PEPO" }; float[] v = { 0.6f, 0.14f, 0.96f }; string[] n = { "9", "2", "14" }; for (int i = 0; i < 3; i++) { float y = 34 + i * 27; p.Texto(t[i], 8, y + 8, 7.5f, 1.6f, 0x33313B, 66, -1); p.Texto(n[i], 92, y + 8, 7.5f, 1.6f, 0x33313B, 0, 1); p.Redondo(8, y + 12, 84, 9, 4, 0xDCD5C4); p.Redondo(8, y + 12, 84 * v[i], 9, 4, i == 2 ? Rojo : Verde); } } p.Texto("ENCUESTA CERRADA", 50, 119, 5, 1.1f, 0x8B8292); break;
                case "se_busca": p.Rect(0, 0, 100, 125, 0xF4E3A8); p.Rect(0, 0, 100, 3, 0xDDC882); p.Texto("SE BUSCA", 50, 20, 13, 3, Rojo, 88); { string[] t = { "ESCALERA", "HORNO ELÉCTRICO", "IMPRESORA", "HIELERAS", "PALOS DE GOLF", "TOPEROL TALLA 10" }; for (int i = 0; i < t.Length; i++) { p.Rect(7, 29.5f + i * 11, 5, 5, 0x33313B); p.Rect(8, 30.5f + i * 11, 3, 3, 0xF4E3A8); p.Texto(t[i], 16, 35.6f + i * 11, 6, 1.3f, 0x33313B, 76, -1); } } p.Texto("LO DEVUELVO", 50, 105, 7.5f, 1.7f, 0x33313B); for (int i = 0; i < 7; i++) { p.Rect(2 + i * 14, 110, 12.6f, 15, i == 2 || i == 5 ? 0xCBB878u : 0xFBF1C6u); if (i != 2 && i != 5) p.Texto("VALDE", 8.3f + i * 14, 119, 3.6f, 0.8f, 0x33313B, 10); } break;
                case "contacto": p.Rect(0, 0, 100, 78, 0xFBF8F0); for (int i = 0; i < 6; i++) { p.Rect(0, i * 14 + 6, 100, 0.8f, 0xE6E0D2); p.Rect(i * 18 + 6, 0, 0.8f, 78, 0xE6E0D2); } p.Texto("LLAMA DE PARTE", 50, 22, 8, 1.8f, 0x2B5FC4, 88); p.Texto("DE PEDRO", 50, 37, 10, 2.3f, 0x2B5FC4, 88); p.Texto("NO DIGAS DE QUE", 50, 52, 6, 1.3f, 0x2B5FC4, 84); p.Arco(76, 64, 9, 1.8f, 0, 360, 0xB98A4A); p.Texto("ZI", 26, 70, 9, 2, 0x2B5FC4); break;
                case "falta1": p.Rect(0, 0, 100, 50, 0xF4F0E6); p.Texto("FALTA 1", 50, 34, 19, 4.6f, Rojo, 88); break;
                case "placa": p.Redondo(0, 0, 100, 26, 2, 0x4A3220); p.Texto("AMANECIMOS EN...", 50, 17, 8.4f, 1.8f, 0xFFD98A, 90); break;
                default: p.Rect(0, 0, 100, 100, 0x33313B); break;
            }
        }
    }

    /// <summary>Una sola textura con las fotos de los finales y los afiches. Se pinta en CPU al abrir el juego, en otro hilo.</summary>
    public static class AtlasHub
    {
        public const int Ancho = 2048, Alto = 1440, Foto = 252; const int Paso = 256, PorFila = 8;
        /// <summary>Orden de las fotos en el muro y en el atlas.</summary>
        public static readonly string[] Finales = { "mi_casa", "casabdo", "donde_pepo", "donde_un_amigo", "todos_juntos", "donde_una_mina", "mi_casa_lejos", "playa_de_aro", "mayonesa", "after", "copec", "mcdo", "banca", "calle", "vieja", "preso", "noqueado", "mapocho", "cana_mortal", "una_chela", "intocable", "monje", "jefa", "tour", "completo", "conos", "mirando_el_cielo", "desayuno_con_reto", "auto_del_mods" };
        struct Zona { public string Id; public int X, Y, W, H; public bool Foto; public Zona(string id, int x, int y, int w, int h, bool foto = false) { Id = id; X = x; Y = y; W = w; H = h; Foto = foto; } }
        static readonly Zona[] zonas = { new Zona("dj", 4, 1028, 270, 360), new Zona("promo", 282, 1028, 270, 360), new Zona("encuesta", 560, 1028, 264, 330), new Zona("se_busca", 832, 1028, 288, 360), new Zona("los24", 1128, 1028, 420, 281, true), new Zona("abeja", 1556, 1028, 240, 134, true), new Zona("abeja2", 1556, 1168, 240, 134, true), new Zona("banca_vacia", 1804, 1028, 200, 200, true), new Zona("patente", 1128, 1316, 300, 108), new Zona("contacto", 1804, 1236, 200, 156), new Zona("falta1", 1436, 1316, 220, 110), new Zona("placa", 560, 1366, 264, 69), new Zona("bano", 1664, 1316, 132, 79) };
        static Zona DeFoto(int i) { return new Zona(Finales[i], 2 + i % PorFila * Paso, 2 + i / PorFila * Paso, Foto, Foto, true); }
        /// <summary>u0, v0, u1, v1 con v hacia arriba, como en Unity. null si no existe.</summary>
        public static float[] Uv(string id)
        {
            int i = Array.IndexOf(Finales, id); Zona z = new Zona(); if (i >= 0) z = DeFoto(i); else { bool hay = false; foreach (Zona q in zonas) if (q.Id == id) { z = q; hay = true; } if (!hay) return null; }
            return new[] { (z.X + 1f) / Ancho, 1f - (z.Y + z.H - 1f) / Alto, (z.X + z.W - 1f) / Ancho, 1f - (z.Y + 1f) / Alto };
        }
        /// <summary>Cuánto baja la V entre los dos cuadros de la película del VIP.</summary>
        public const float PasoTele = -140f / Alto;
        /// <summary>RGBA, primera fila = la de abajo (como Texture2D). capas: las de TexturasHub, para que las fotos tengan la misma madera y tela.</summary>
        public static byte[] Pintar(byte[][] capas)
        {
            byte[] r = new byte[Ancho * Alto * 4]; for (int i = 3; i < r.Length; i += 4) r[i] = 255; PincelHub p = new PincelHub(); FotosHub f = new FotosHub(capas);
            for (int i = 0; i < Finales.Length; i++) { Zona z = DeFoto(i); f.Sacar(z.Id, r, z.X, z.Y, z.W, z.H, Ancho, Alto); }
            foreach (Zona z in zonas) { if (z.Foto) { f.Sacar(z.Id, r, z.X, z.Y, z.W, z.H, Ancho, Alto); continue; } p.Limpiar(); p.Orilla = 1.2f; p.Mover(z.X, z.Y, 0f, z.W / 100f); EstampasHub.Afiche(p, z.Id); Volcar(p, r, z.X, z.Y, z.W, z.H); }
            return r;
        }
        /// <summary>Pinta los triángulos del pincel dentro de un recorte.</summary>
        public static void Volcar(PincelHub p, byte[] r, int rx, int ry, int rw, int rh, int ancho = Ancho, int alto = Alto)
        {
            for (int t = 0; t < p.Ni; t += 3)
            {
                int a = p.I[t], b = p.I[t + 1], c = p.I[t + 2]; float ax = p.X[a], ay = p.Y[a], bx = p.X[b], by = p.Y[b], cx = p.X[c], cy = p.Y[c], ar = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax); if (Math.Abs(ar) < 1e-6f) continue; ar = 1f / ar;
                int x0 = Math.Max(rx, (int)Math.Floor(Math.Min(ax, Math.Min(bx, cx)))), x1 = Math.Min(rx + rw - 1, (int)Math.Ceiling(Math.Max(ax, Math.Max(bx, cx)))), y0 = Math.Max(ry, (int)Math.Floor(Math.Min(ay, Math.Min(by, cy)))), y1 = Math.Min(ry + rh - 1, (int)Math.Ceiling(Math.Max(ay, Math.Max(by, cy))));
                uint ca = p.C[a], cb = p.C[b], cc = p.C[c]; float a0 = ca >> 24, a1 = cb >> 24, a2 = cc >> 24; bool plano = ca == cb && cb == cc && ca >> 24 == 255;
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                    {
                        float qx = x + 0.5f, qy = y + 0.5f, w1 = ((qx - ax) * (cy - ay) - (qy - ay) * (cx - ax)) * ar, w2 = ((bx - ax) * (qy - ay) - (by - ay) * (qx - ax)) * ar, w0 = 1f - w1 - w2; if (w0 < 0f || w1 < 0f || w2 < 0f) continue; int k = ((alto - 1 - y) * ancho + x) * 4;
                        if (plano) { r[k] = (byte)(ca >> 16); r[k + 1] = (byte)(ca >> 8); r[k + 2] = (byte)ca; continue; }
                        float al = (w0 * a0 + w1 * a1 + w2 * a2) / 255f; for (int j = 0; j < 3; j++) { int s = 16 - j * 8; float v = w0 * (ca >> s & 255) + w1 * (cb >> s & 255) + w2 * (cc >> s & 255); r[k + j] = (byte)(r[k + j] + (v - r[k + j]) * al + 0.5f); }
                    }
            }
        }
    }
}
