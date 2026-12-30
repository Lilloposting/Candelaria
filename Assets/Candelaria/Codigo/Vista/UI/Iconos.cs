using System;

namespace Cande.Vista
{
    /// <summary>Dibujitos de la interfaz: items, lugares y estados. Todo con Trazos, sin imágenes. C# puro.</summary>
    public static class Iconos
    {
        static readonly Tinta Crema = new Tinta(253, 243, 214), Noche = new Tinta(24, 22, 28), Ambar = new Tinta(253, 180, 58), Rojo = new Tinta(229, 83, 61), Verde = new Tinta(111, 191, 115), Azul = new Tinta(92, 158, 232), Rosa = new Tinta(255, 95, 162), Cafe = new Tinta(120, 72, 42), Gris = new Tinta(150, 152, 164);

        /// <summary>Pasa "Paño de cocina" o "pan con queso" a una clave conocida.</summary>
        public static string Clave(string item)
        {
            if (string.IsNullOrEmpty(item)) return ""; string s = Textos.Plano(item);
            for (int i = 0; i < pares.Length; i += 2) if (s.IndexOf(pares[i], StringComparison.Ordinal) >= 0) return pares[i + 1]; return s;
        }
        static readonly string[] pares = {
            "completo", "completo", "hambur", "hamburguesa", "burger", "hamburguesa", "papas", "papas", "queso", "pan_queso", "agua", "agua", "cafe", "cafe", "piscol", "piscola", "trago", "piscola", "gin", "piscola", "chela", "chela", "cerveza", "chela", "monster", "monster", "energ", "monster",
            "helado", "helado", "cargador", "cargador", "curita", "curita", "parche", "curita", "antibio", "antibiotico", "remedio", "antibiotico", "llave", "llaves", "linterna", "linterna", "bocina", "bocina", "petardo", "petardo", "hielo", "hielo", "pano", "pano", "cono", "cono", "celular", "celular",
            "parlante", "parlante", "billetera", "billetera", "donut", "donuts", "dona", "donuts", "bebida", "bebida", "empanada", "empanada", "calamar", "papas", "audifono", "audifonos", "pinganillo", "audifonos", "pelota", "pelota", "caja", "caja", "snack", "caja", "barrita", "barrita", "notebook", "notebook", "cable", "cargador", "torta", "torta", "vela", "vela", "carta", "cartas" };

        public static void Dibujar(Trazos t, string clave, float cx, float cy, float tam, Tinta? tinta = null)
        {
            t.Guardar(); t.Mover(cx, cy); t.Escalar(tam / 100f); Tinta c = tinta ?? Crema;
            switch (clave)
            {
                // ---------- items ----------
                case "completo": t.Girar(-18f); t.RectRedondo(-44f, -4f, 88f, 30f, 15f, new Tinta(236, 178, 102), new Tinta(196, 128, 62)); t.RectRedondo(-48f, -15f, 96f, 22f, 11f, new Tinta(214, 78, 62), new Tinta(168, 48, 44)); t.RectRedondo(-40f, -20f, 80f, 13f, 6f, new Tinta(134, 190, 84)); t.Quebrada(ola, 9, 6f, new Tinta(255, 246, 214)); break;
                case "hamburguesa": t.Huevo(0f, -16f, 42f, 24f, 2.6f, 0f, new Tinta(240, 184, 104), new Tinta(208, 138, 66)); t.RectRedondo(-44f, -4f, 88f, 10f, 5f, new Tinta(132, 192, 84)); t.RectRedondo(-42f, 3f, 84f, 14f, 6f, new Tinta(110, 58, 38)); t.Convexo(new Tinta(255, 206, 74), -34f, 3f, 34f, 3f, 14f, 15f, -10f, 10f); t.RectRedondo(-41f, 16f, 82f, 18f, 9f, new Tinta(222, 158, 82)); for (int i = 0; i < 5; i++) t.Elipse(-22f + i * 11f, -26f + (i % 2) * 7f, 2.6f, 1.7f, Crema); break;
                case "papas": for (int i = 0; i < 6; i++) t.RectRedondo(-27f + i * 9.4f, -40f + ((i * 7) % 4) * 5f, 7.4f, 44f, 2f, i % 2 == 0 ? new Tinta(255, 214, 96) : new Tinta(240, 184, 66)); t.Convexo(Rojo, Rojo.Oscuro(0.22f), -34f, -6f, -18f, 0f, 0f, 2f, 18f, 0f, 34f, -6f, 26f, 42f, -26f, 42f); t.Circulo(0f, 22f, 8f, new Tinta(255, 206, 74)); break;
                case "agua": Botella(t, new Tinta(134, 200, 240), new Tinta(74, 140, 210), new Tinta(240, 248, 255), new Tinta(52, 104, 190)); break;
                case "bebida": Lata(t, new Tinta(226, 66, 56), Crema); break;
                case "monster": Lata(t, new Tinta(34, 34, 42), new Tinta(140, 230, 80)); t.Convexo(new Tinta(140, 230, 80), 6f, -22f, -12f, 6f, -1f, 6f, -6f, 26f, 13f, -3f, 2f, -3f); break;
                case "cafe": Vapor(t); t.Convexo(new Tinta(250, 244, 230), new Tinta(214, 202, 182), -26f, -16f, 26f, -16f, 20f, 42f, -20f, 42f); t.RectRedondo(-30f, -22f, 60f, 11f, 5f, Cafe); t.RectRedondo(-24f, 4f, 48f, 18f, 3f, new Tinta(168, 110, 66)); break;
                case "piscola": t.Convexo(new Tinta(170, 96, 48, 240), new Tinta(96, 44, 24, 240), -25f, -18f, 25f, -18f, 20f, 42f, -20f, 42f); t.Convexo(new Tinta(230, 240, 250, 70), -28f, -40f, 28f, -40f, 25f, -18f, -25f, -18f); t.RectRedondo(-17f, -14f, 16f, 16f, 3f, new Tinta(240, 248, 255, 190)); t.RectRedondo(3f, -6f, 14f, 14f, 3f, new Tinta(240, 248, 255, 150)); t.Linea(8f, 14f, 24f, -48f, 5f, Rojo); break;
                case "chela": t.Marco(12f, -16f, 28f, 40f, 12f, 8f, new Tinta(230, 236, 244)); t.RectRedondo(-30f, -24f, 52f, 66f, 7f, new Tinta(255, 200, 66), new Tinta(226, 146, 34)); for (int i = 0; i < 4; i++) t.Circulo(-24f + i * 14f, -28f + (i % 2) * 4f, 10f, new Tinta(255, 250, 236)); t.RectRedondo(-19f, -8f, 6f, 40f, 3f, new Tinta(255, 230, 150, 150)); t.RectRedondo(-5f, -8f, 6f, 40f, 3f, new Tinta(255, 230, 150, 150)); break;
                case "helado": t.Convexo(new Tinta(232, 176, 104), new Tinta(190, 124, 62), -22f, 0f, 22f, 0f, 0f, 48f); t.Linea(-10f, 4f, 6f, 32f, 2.4f, new Tinta(168, 104, 52)); t.Linea(10f, 4f, -6f, 32f, 2.4f, new Tinta(168, 104, 52)); t.Circulo(-11f, -10f, 17f, new Tinta(255, 170, 196)); t.Circulo(12f, -10f, 17f, new Tinta(252, 238, 206)); t.Circulo(0f, -27f, 17f, new Tinta(142, 90, 62)); t.Circulo(3f, -45f, 6f, Rojo); break;
                case "pan_queso": t.RectRedondo(-40f, -4f, 80f, 34f, 14f, new Tinta(226, 168, 96), new Tinta(188, 122, 60)); t.Convexo(new Tinta(255, 212, 76), -44f, -6f, 44f, -6f, 34f, 14f, 8f, 4f, -20f, 16f); t.RectRedondo(-38f, -28f, 76f, 26f, 13f, new Tinta(240, 190, 118), new Tinta(214, 152, 82)); t.Circulo(20f, 3f, 4f, new Tinta(224, 168, 40)); break;
                case "cargador": t.RectRedondo(-22f, -30f, 44f, 42f, 10f, new Tinta(238, 238, 244), new Tinta(196, 198, 210)); t.RectRedondo(-13f, -46f, 8f, 18f, 2f, Gris); t.RectRedondo(5f, -46f, 8f, 18f, 2f, Gris); t.Curva(0f, 12f, 0f, 44f, 34f, 30f, 36f, 8f, 6f, new Tinta(238, 238, 244)); t.Convexo(Ambar, 5f, -24f, -10f, -6f, -1f, -6f, -5f, 7f, 10f, -11f, 1f, -11f); break;
                case "curita": t.Girar(-38f); t.RectRedondo(-46f, -16f, 92f, 32f, 16f, new Tinta(240, 188, 140), new Tinta(214, 152, 108)); t.RectRedondo(-15f, -16f, 30f, 32f, 3f, new Tinta(255, 226, 194)); for (int i = 0; i < 4; i++) t.Circulo(-6f + (i % 2) * 12f, -6f + (i / 2) * 12f, 2.4f, new Tinta(206, 150, 112)); break;
                case "antibiotico": t.Girar(-36f); t.RectRedondo(-42f, -17f, 84f, 34f, 17f, new Tinta(250, 246, 236), new Tinta(214, 210, 202)); t.RectRedondo(-42f, -17f, 42f, 34f, 17f, Rojo, Rojo.Oscuro(0.2f)); t.Rect(-20f, -17f, 20f, 34f, Tinta.Mezcla(Rojo, Rojo.Oscuro(0.2f), 0.5f)); t.RectRedondo(-30f, -11f, 60f, 6f, 3f, new Tinta(255, 255, 255, 110)); break;
                case "llaves": t.Anillo(-8f, -22f, 16f, 7f, Gris.Claro(0.4f)); Llave(t, -4f, -8f, 28f, Ambar); Llave(t, -14f, -8f, -4f, new Tinta(206, 210, 222)); break;
                case "linterna_buena": case "linterna": t.Girar(-35f); t.Convexo(new Tinta(255, 236, 150, 130), new Tinta(255, 236, 150, 40), 20f, -16f, 54f, -34f, 54f, 34f, 20f, 16f); t.RectRedondo(-46f, -10f, 48f, 20f, 5f, new Tinta(70, 74, 92), new Tinta(42, 44, 56)); t.Convexo(new Tinta(230, 190, 60), new Tinta(188, 142, 36), 0f, -10f, 20f, -18f, 20f, 18f, 0f, 10f); t.RectRedondo(-22f, -14f, 12f, 6f, 3f, Rojo); break;
                case "bocina": t.Girar(-14f); t.Convexo(new Tinta(236, 84, 66), new Tinta(184, 48, 44), -8f, -11f, 34f, -32f, 34f, 32f, -8f, 11f); t.Elipse(34f, 0f, 8f, 32f, new Tinta(252, 206, 180)); t.RectRedondo(-34f, -12f, 28f, 24f, 8f, new Tinta(240, 236, 226)); t.RectRedondo(-26f, 8f, 13f, 26f, 5f, new Tinta(64, 62, 76)); break;
                case "petardo": t.RectRedondo(-14f, -14f, 28f, 56f, 5f, Rojo, Rojo.Oscuro(0.25f)); t.RectRedondo(-14f, 0f, 28f, 8f, 0f, new Tinta(255, 206, 74)); t.RectRedondo(-14f, 22f, 28f, 8f, 0f, new Tinta(255, 206, 74)); t.Curva(0f, -14f, 0f, -30f, 12f, -22f, 16f, -34f, 4f, new Tinta(210, 200, 184)); t.Estrella(18f, -38f, 7, 14f, 6f, 8f, new Tinta(255, 220, 90)); break;
                case "hielo": t.Convexo(new Tinta(214, 240, 255), new Tinta(150, 208, 246), 0f, -40f, 38f, -20f, 38f, 22f, 0f, 42f, -38f, 22f, -38f, -20f); t.Convexo(new Tinta(238, 250, 255), 0f, -40f, 38f, -20f, 0f, 0f, -38f, -20f); t.Linea(0f, 0f, 0f, 40f, 3f, new Tinta(110, 176, 226)); break;
                case "pano": t.Convexo(new Tinta(250, 244, 230), new Tinta(222, 212, 194), -34f, -34f, 30f, -38f, 38f, 28f, 10f, 38f, -30f, 34f); for (int i = 0; i < 3; i++) t.Linea(-30f, -18f + i * 17f, 32f, -22f + i * 17f, 5f, new Tinta(214, 82, 72, 210)); t.Linea(-8f, -34f, -2f, 34f, 5f, new Tinta(214, 82, 72, 130)); break;
                case "cono": t.RectRedondo(-40f, 28f, 80f, 13f, 5f, new Tinta(214, 90, 30)); t.Convexo(new Tinta(252, 134, 50), new Tinta(226, 98, 30), -8f, -44f, 8f, -44f, 28f, 30f, -28f, 30f); t.Convexo(Crema, -15f, -18f, 15f, -18f, 20f, 0f, -20f, 0f); break;
                case "celular_robado": case "celular": t.RectRedondo(-23f, -44f, 46f, 88f, 10f, new Tinta(42, 42, 54), new Tinta(26, 26, 34)); t.RectRedondo(-18f, -36f, 36f, 68f, 4f, new Tinta(96, 196, 160), new Tinta(52, 120, 160)); t.Circulo(0f, 37f, 3f, Gris); break;
                case "parlante": t.RectRedondo(-30f, -44f, 60f, 88f, 9f, new Tinta(58, 56, 72), new Tinta(34, 32, 44)); t.Circulo(0f, 14f, 21f, new Tinta(20, 18, 26)); t.Circulo(0f, 14f, 14f, Rosa); t.Circulo(0f, 14f, 6f, new Tinta(20, 18, 26)); t.Circulo(0f, -24f, 11f, new Tinta(20, 18, 26)); t.Circulo(0f, -24f, 6f, Ambar); break;
                case "donuts": t.Circulo(0f, 2f, 40f, new Tinta(222, 162, 92)); t.Circulo(0f, -2f, 36f, new Tinta(255, 134, 178)); t.Circulo(0f, 0f, 13f, new Tinta(190, 122, 66)); t.Circulo(0f, 2f, 11f, Noche); for (int i = 0; i < 9; i++) { float q = i * 0.7f, r = 23f + (i % 2) * 5f; t.Linea(Mate.Cos(q) * r - 2f, Mate.Sen(q) * r - 2f, Mate.Cos(q) * r + 2f, Mate.Sen(q) * r + (i % 3) - 1f, 4f, i % 3 == 0 ? Crema : i % 3 == 1 ? new Tinta(110, 210, 220) : new Tinta(255, 220, 90)); } break;
                case "empanada": t.ArcoE(0f, 14f, 32f, 26f, 26f, 180f, 360f, new Tinta(232, 174, 98), false); t.Elipse(0f, 16f, 40f, 9f, new Tinta(214, 150, 78)); for (int i = 0; i < 7; i++) t.Circulo(-38f + i * 12.6f, 20f, 7f, new Tinta(206, 140, 70)); break;
                case "audifonos": t.ArcoE(0f, 6f, 34f, 36f, 9f, 180f, 360f, c); t.RectRedondo(-44f, 2f, 20f, 34f, 8f, c); t.RectRedondo(24f, 2f, 20f, 34f, 8f, c); break;
                case "pelota": t.Elipse(0f, 0f, 44f, 26f, -32f, new Tinta(186, 104, 58), new Tinta(128, 64, 36)); t.Linea(-16f, 10f, 16f, -10f, 4f, Crema); for (int i = -1; i <= 1; i++) t.Linea(i * 9f - 3f, -i * 5.6f - 5f, i * 9f + 3f, -i * 5.6f + 5f, 3f, Crema); break;
                case "barrita": t.Girar(-24f); t.RectRedondo(-42f, -14f, 84f, 28f, 5f, new Tinta(92, 190, 172), new Tinta(52, 132, 128)); t.RectRedondo(-20f, -8f, 40f, 16f, 4f, Crema); break;
                case "notebook": t.RectRedondo(-34f, -30f, 68f, 46f, 6f, new Tinta(60, 60, 76)); t.RectRedondo(-28f, -24f, 56f, 34f, 3f, new Tinta(110, 180, 236)); t.Convexo(new Tinta(170, 172, 186), -36f, 18f, 36f, 18f, 46f, 32f, -46f, 32f); break;
                case "torta": t.Convexo(new Tinta(250, 220, 150), new Tinta(232, 186, 104), -40f, -4f, 38f, -22f, 38f, 30f, -40f, 30f); t.Convexo(new Tinta(150, 84, 44), -40f, -4f, 38f, -22f, 38f, -12f, -40f, 6f); break;
                case "vela": t.RectRedondo(-10f, -6f, 20f, 48f, 5f, Crema, new Tinta(222, 206, 176)); t.Halo(0f, -24f, 34f, 34f, new Tinta(255, 190, 70, 130)); t.Elipse(0f, -22f, 8f, 14f, new Tinta(255, 170, 50)); t.Elipse(0f, -18f, 4f, 8f, new Tinta(255, 244, 190)); break;
                case "cartas": t.Guardar(); t.Girar(-14f); t.RectRedondo(-34f, -32f, 44f, 62f, 6f, new Tinta(214, 206, 190)); t.Volver(); t.Girar(10f); t.RectRedondo(-10f, -32f, 44f, 62f, 6f, Crema); t.Escalar(0.42f); t.Mover(28f, -2f); Corazon(t, Rojo); break;
                case "caja": t.Convexo(new Tinta(206, 158, 100), new Tinta(170, 120, 70), -38f, -16f, 38f, -16f, 38f, 38f, -38f, 38f); t.Convexo(new Tinta(228, 184, 126), -38f, -16f, -26f, -36f, 26f, -36f, 38f, -16f); t.RectRedondo(-7f, -36f, 14f, 40f, 0f, new Tinta(244, 220, 168)); break;

                case "billetera": t.RectRedondo(-42f, -28f, 84f, 60f, 11f, new Tinta(150, 88, 50), new Tinta(108, 60, 34)); t.RectRedondo(-36f, -36f, 66f, 14f, 4f, new Tinta(126, 196, 120)); t.RectRedondo(-42f, -22f, 84f, 54f, 11f, new Tinta(166, 100, 58), new Tinta(120, 68, 38)); t.RectRedondo(14f, -6f, 32f, 22f, 8f, new Tinta(196, 128, 76)); t.Circulo(27f, 5f, 5f, new Tinta(255, 214, 110)); break;
                case "mota": t.Curva(0f, 40f, 0f, 20f, 0f, 0f, 0f, -10f, 5f, new Tinta(84, 140, 70)); for (int i = -2; i <= 2; i++) { t.Guardar(); t.Mover(0f, 6f); t.Girar(i * 38f); t.Elipse(0f, -24f, 7f, 23f - Math.Abs(i) * 3f, 0f, new Tinta(140, 206, 100), new Tinta(84, 150, 70)); t.Volver(); } break;

                // ---------- estados y botones ----------
                case "mano": t.RectRedondo(-20f, -2f, 44f, 40f, 15f, c); for (int i = 0; i < 4; i++) t.RectRedondo(-20f + i * 11.4f, -36f + Math.Abs(i - 1.4f) * 5f, 9.6f, 46f, 4.8f, c); t.Guardar(); t.Mover(-22f, 18f); t.Girar(-46f); t.RectRedondo(-7f, -24f, 12f, 30f, 6f, c); t.Volver(); break;
                case "bolsillo": t.Convexo(c, -34f, -30f, 34f, -30f, 34f, 18f, 0f, 40f, -34f, 18f); t.Linea(-26f, -17f, 26f, -17f, 4f, Noche); t.Circulo(0f, -17f, 5f, Noche); break;
                case "zzz": for (int i = 0; i < 3; i++) { float s = 17f - i * 4.5f, zx = -20f + i * 21f, zy = 22f - i * 23f; t.Linea(zx - s, zy - s, zx + s, zy - s, 8f - i, c); t.Linea(zx + s, zy - s, zx - s, zy + s, 8f - i, c); t.Linea(zx - s, zy + s, zx + s, zy + s, 8f - i, c); } break;
                case "camara": t.RectRedondo(-40f, -26f, 80f, 58f, 14f, c); t.RectRedondo(-15f, -38f, 30f, 16f, 6f, c); t.Circulo(0f, 3f, 20f, Noche); t.Circulo(0f, 3f, 12f, c); t.Circulo(28f, -14f, 4f, Noche); break;
                case "fuego": t.Convexo(c, 0f, -46f, 22f, -10f, 30f, 14f, 20f, 36f, 0f, 44f, -20f, 36f, -30f, 14f, -18f, -8f); t.Triangulo(-30f, 14f, -26f, -24f, -8f, 4f, c); t.Elipse(0f, 24f, 11f, 15f, Noche); break;
                case "vida": case "corazon": Corazon(t, c); break;
                case "pila": case "rayo": t.Convexo(c, 8f, -46f, -28f, 8f, -4f, 8f, 2f, -4f); t.Convexo(c, -8f, 46f, 28f, -8f, 4f, -8f, -2f, 4f); break;
                case "curadera": t.Convexo(c, -28f, -34f, 28f, -34f, 5f, 2f, -5f, 2f); t.Linea(0f, 0f, 0f, 34f, 7f, c); t.Linea(-17f, 37f, 17f, 37f, 7f, c); break;
                case "bateria": t.Marco(-40f, -21f, 72f, 42f, 10f, 7f, c); t.RectRedondo(35f, -9f, 8f, 18f, 4f, c); t.RectRedondo(-29f, -10f, 34f, 20f, 4f, c); break;
                case "lucas": t.RectRedondo(-44f, -25f, 88f, 50f, 7f, new Tinta(126, 196, 120), new Tinta(82, 150, 88)); t.Marco(-38f, -19f, 76f, 38f, 4f, 3f, new Tinta(214, 240, 200, 160)); t.Circulo(0f, 0f, 14f, new Tinta(214, 240, 200)); t.Linea(0f, -8f, 0f, 8f, 4f, new Tinta(70, 130, 78)); break;
                case "reloj": t.Anillo(0f, 0f, 37f, 9f, c); t.Linea(0f, 0f, 0f, -21f, 8f, c); t.Linea(0f, 0f, 15f, 9f, 8f, c); break;
                case "luna": Luna(t, c); break;
                case "sol": t.Circulo(0f, 0f, 20f, c); for (int i = 0; i < 8; i++) { float q = i * Mate.PI / 4f; t.Linea(Mate.Cos(q) * 30f, Mate.Sen(q) * 30f, Mate.Cos(q) * 41f, Mate.Sen(q) * 41f, 7f, c); } break;
                case "chat": t.RectRedondo(-42f, -34f, 84f, 56f, 20f, c); t.Convexo(c, -22f, 14f, 2f, 18f, -26f, 42f); break;
                case "nota": t.Elipse(-18f, 28f, 14f, 11f, -18f, c, c); t.Linea(-6f, 26f, -6f, -34f, 7f, c); t.Curva(-6f, -34f, 12f, -28f, 24f, -18f, 20f, 2f, 8f, c); break;
                case "pin": t.Convexo(c, -23f, -4f, 23f, -4f, 0f, 44f); t.Circulo(0f, -14f, 28f, c); t.Circulo(0f, -14f, 11f, Noche); break;
                case "casa": t.Convexo(c, 0f, -40f, 44f, -4f, -44f, -4f); t.RectRedondo(-30f, -8f, 60f, 46f, 5f, c); t.RectRedondo(-10f, 10f, 20f, 28f, 4f, Noche); break;
                case "uber": case "auto": t.Convexo(c, -20f, -24f, 18f, -24f, 32f, -2f, -32f, -2f); t.RectRedondo(-46f, -6f, 92f, 25f, 9f, c); t.Circulo(-25f, 20f, 12f, c); t.Circulo(25f, 20f, 12f, c); t.Circulo(-25f, 20f, 5f, Noche); t.Circulo(25f, 20f, 5f, Noche); t.Convexo(Noche, -14f, -18f, -2f, -18f, -2f, -5f, -22f, -5f); t.Convexo(Noche, 4f, -18f, 14f, -18f, 22f, -5f, 4f, -5f); break;
                case "calavera": t.Huevo(0f, -8f, 34f, 32f, 2.4f, 0.06f, c, c); t.RectRedondo(-18f, 14f, 36f, 26f, 7f, c); t.Circulo(-13f, -5f, 9f, Noche); t.Circulo(13f, -5f, 9f, Noche); t.Linea(-6f, 28f, -6f, 38f, 3.4f, Noche); t.Linea(6f, 28f, 6f, 38f, 3.4f, Noche); break;
                case "fantasma": t.Huevo(0f, -8f, 32f, 36f, 2.3f, 0f, c, c); t.Rect(-31f, -4f, 62f, 34f, c); for (int i = 0; i < 3; i++) t.Circulo(-20.5f + i * 20.5f, 30f, 10.4f, c); t.Circulo(-11f, -10f, 6f, Noche); t.Circulo(11f, -10f, 6f, Noche); t.Elipse(0f, 7f, 6f, 8f, Noche); break;
                case "corona": t.Convexo(c, -40f, -22f, -18f, 6f, -16f, 30f, -34f, 30f); t.Convexo(c, 40f, -22f, 34f, 30f, 16f, 30f, 18f, 6f); t.Convexo(c, 0f, -36f, 22f, 12f, 22f, 30f, -22f, 30f, -22f, 12f); break;
                case "engranaje": t.Estrella(0f, 0f, 8, 45f, 31f, 0f, c); t.Circulo(0f, 0f, 33f, c); t.Circulo(0f, 0f, 14f, Noche); break;
                case "copiar": t.Marco(-14f, -40f, 50f, 58f, 9f, 8f, c); t.RectRedondo(-36f, -18f, 50f, 58f, 9f, c); break;
                case "candado": t.ArcoE(0f, -12f, 18f, 22f, 9f, 180f, 360f, c, false); t.RectRedondo(-30f, -10f, 60f, 48f, 9f, c); t.Circulo(0f, 10f, 6f, Noche); t.Linea(0f, 12f, 0f, 22f, 6f, Noche); break;
                case "equis": t.Linea(-24f, -24f, 24f, 24f, 14f, c); t.Linea(24f, -24f, -24f, 24f, 14f, c); break;
                case "listo": t.Linea(-30f, 4f, -8f, 26f, 14f, c); t.Linea(-8f, 26f, 32f, -24f, 14f, c); break;
                case "puno": t.RectRedondo(-34f, -22f, 62f, 50f, 16f, c); for (int i = 0; i < 3; i++) t.Linea(-15f + i * 15f, -20f, -15f + i * 15f, 0f, 3f, Noche); t.RectRedondo(-40f, -4f, 34f, 16f, 8f, c.Oscuro(0.16f)); break;
                case "papel": t.RectRedondo(-22f, -6f, 48f, 46f, 14f, c); for (int i = 0; i < 4; i++) t.RectRedondo(-22f + i * 12.4f, -40f + Math.Abs(i - 1.4f) * 5f, 10.6f, 48f, 5f, c); t.Guardar(); t.Mover(-24f, 18f); t.Girar(-42f); t.RectRedondo(-8f, -28f, 13f, 34f, 6f, c); t.Volver(); break;
                case "tijera": t.RectRedondo(-24f, -2f, 50f, 42f, 15f, c); t.Guardar(); t.Mover(-10f, 2f); t.Girar(-15f); t.RectRedondo(-6f, -46f, 12f, 50f, 6f, c); t.Volver(); t.Guardar(); t.Mover(10f, 2f); t.Girar(17f); t.RectRedondo(-6f, -46f, 12f, 50f, 6f, c); t.Volver(); t.Linea(-14f, 18f, 14f, 18f, 3f, Noche); break;
                case "estrella": t.Estrella(0f, 3f, 5, 46f, 20f, 0f, c); break;
                case "bicho": t.Elipse(0f, 6f, 20f, 26f, c); t.Circulo(0f, -24f, 12f, c); for (int l = -1; l <= 1; l += 2) for (int i = 0; i < 3; i++) t.Linea(l * 16f, -6f + i * 13f, l * 38f, -16f + i * 18f, 5f, c); t.Linea(0f, -14f, 0f, 30f, 3f, Noche); break;
                case "telefono": t.RectRedondo(-23f, -42f, 46f, 84f, 10f, c); t.RectRedondo(-16f, -32f, 32f, 58f, 3f, Noche); t.Circulo(0f, 34f, 3.4f, Noche); break;
                case "mapa": t.Convexo(c, -42f, -28f, -16f, -38f, -16f, 28f, -42f, 38f); t.Convexo(c.Oscuro(0.2f), -13f, -38f, 13f, -28f, 13f, 38f, -13f, 28f); t.Convexo(c, 16f, -28f, 42f, -38f, 42f, 28f, 16f, 38f); break;
                case "volver": t.Linea(-30f, 0f, 32f, 0f, 11f, c); t.Linea(-30f, 0f, -8f, -22f, 11f, c); t.Linea(-30f, 0f, -8f, 22f, 11f, c); break;
                case "flecha": t.Convexo(c, 0f, -40f, 34f, 34f, 0f, 18f, -34f, 34f); break;
                case "persona": t.Circulo(0f, -20f, 18f, c); t.RectRedondo(-28f, 4f, 56f, 40f, 20f, c); break;
                case "mas": t.Linea(0f, -30f, 0f, 30f, 13f, c); t.Linea(-30f, 0f, 30f, 0f, 13f, c); break;
                case "reja": for (int i = 0; i < 4; i++) t.Linea(-33f + i * 22f, -30f, -33f + i * 22f, 38f, 7f, c); t.Linea(-42f, -16f, 42f, -16f, 7f, c); t.Linea(-42f, 24f, 42f, 24f, 7f, c); for (int i = 0; i < 4; i++) t.Triangulo(-40f + i * 22f, -30f, -33f + i * 22f, -44f, -26f + i * 22f, -30f, c); break;
                case "peligro": t.Convexo(c, 0f, -42f, 46f, 38f, -46f, 38f); t.Linea(0f, -14f, 0f, 12f, 9f, Noche); t.Circulo(0f, 26f, 5f, Noche); break;
                case "compra": t.Convexo(c, -36f, -14f, 36f, -14f, 28f, 26f, -28f, 26f); t.Linea(-48f, -30f, -38f, -28f, 6f, c); t.Linea(-38f, -28f, -30f, 14f, 6f, c); t.Circulo(-18f, 38f, 7f, c); t.Circulo(18f, 38f, 7f, c); break;
                case "farmacia": t.RectRedondo(-13f, -40f, 26f, 80f, 5f, c); t.RectRedondo(-40f, -13f, 80f, 26f, 5f, c); break;
                case "banca": t.RectRedondo(-42f, -24f, 84f, 13f, 4f, c); t.RectRedondo(-42f, 2f, 84f, 11f, 4f, c); t.Linea(-30f, 12f, -34f, 36f, 7f, c); t.Linea(30f, 12f, 34f, 36f, 7f, c); break;
                case "disco": case "inicio": t.Circulo(0f, 6f, 34f, c); for (int i = -1; i <= 1; i++) { t.Linea(-31f, 6f + i * 14f, 31f, 6f + i * 14f, 3f, Noche); t.Linea(i * 14f, -24f, i * 14f, 36f, 3f, Noche); } t.Linea(0f, -28f, 0f, -48f, 5f, c); break;
                case "bencina": t.RectRedondo(-34f, -38f, 44f, 76f, 7f, c); t.RectRedondo(-26f, -30f, 28f, 22f, 4f, Noche); t.Curva(10f, 4f, 30f, 4f, 24f, 34f, 34f, 26f, 6f, c); t.Curva(34f, 26f, 40f, 10f, 34f, -10f, 22f, -22f, 6f, c); break;
                case "comida": t.Linea(-20f, -38f, -20f, 38f, 7f, c); t.Curva(-34f, -38f, -34f, -6f, -6f, -6f, -6f, -38f, 6f, c); t.Linea(18f, 0f, 18f, 38f, 8f, c); t.Elipse(18f, -18f, 13f, 22f, c); break;
                case "arbol": t.RectRedondo(-6f, 16f, 12f, 26f, 3f, c.Oscuro(0.3f)); t.Triangulo(-30f, 22f, 0f, -20f, 30f, 22f, c); t.Triangulo(-23f, -2f, 0f, -42f, 23f, -2f, c); break;
                case "paco": t.Convexo(c, 0f, -42f, 34f, -30f, 30f, 14f, 0f, 42f, -30f, 14f, -34f, -30f); t.Estrella(0f, -4f, 5, 18f, 8f, 0f, Noche); break;
                case "poder": t.Estrella(0f, 0f, 4, 46f, 14f, 0f, c); t.Estrella(28f, -28f, 4, 16f, 5f, 0f, c); break;
                case "punto": t.Circulo(0f, 0f, 22f, c); break;
                default: t.RectRedondo(-30f, -30f, 60f, 60f, 14f, c.Con(0.25f)); t.ArcoE(0f, -8f, 11f, 11f, 7f, 190f, 400f, c); t.Linea(5f, 2f, 0f, 9f, 7f, c); t.Circulo(0f, 20f, 4.4f, c); break;
            }
            t.Volver();
        }
        static readonly float[] ola = { -36f, -10f, -27f, -17f, -18f, -9f, -9f, -17f, 0f, -9f, 9f, -17f, 18f, -9f, 27f, -17f, 36f, -10f };
        static void Corazon(Trazos t, Tinta c) { t.Circulo(-19f, -14f, 21f, c); t.Circulo(19f, -14f, 21f, c); t.Convexo(c, -36.5f, -2f, 0f, -14f, 36.5f, -2f, 4f, 37f, -4f, 37f); t.Rect(-14f, -20f, 28f, 16f, c); }
        static void Luna(Trazos t, Tinta c) { for (int i = 0; i < 12; i++) { float q0 = -118f + i * 19.7f, w = 5f + 13f * Mate.Sen((i + 0.5f) / 12f * Mate.PI); t.Arco(4f, 0f, 34f - w * 0.5f, w, q0 + 120f, q0 + 140.4f, c, false); } }
        static void Botella(Trazos t, Tinta a, Tinta b, Tinta eti, Tinta tapa) { t.RectRedondo(-8f, -46f, 16f, 11f, 3f, tapa); t.Convexo(a, -7f, -36f, 7f, -36f, 18f, -18f, -18f, -18f); t.RectRedondo(-18f, -22f, 36f, 66f, 7f, a, b); t.Rect(-18f, -4f, 36f, 24f, eti); t.Circulo(0f, 8f, 7f, b); t.RectRedondo(-12f, -16f, 5f, 52f, 2.5f, new Tinta(255, 255, 255, 90)); }
        static void Lata(Trazos t, Tinta a, Tinta b) { t.RectRedondo(-23f, -40f, 46f, 80f, 9f, a.Claro(0.1f), a.Oscuro(0.2f)); t.RectRedondo(-20f, -44f, 40f, 9f, 4f, new Tinta(206, 210, 222)); t.RectRedondo(-20f, 35f, 40f, 8f, 4f, new Tinta(176, 180, 194)); if (a.R > 100) t.Curva(-22f, 14f, -8f, -16f, 8f, 20f, 22f, -12f, 9f, b); t.RectRedondo(-17f, -32f, 6f, 62f, 3f, new Tinta(255, 255, 255, 70)); }
        static void Vapor(Trazos t) { for (int i = -1; i <= 1; i++) t.Curva(i * 13f, -28f, i * 13f + 7f, -34f, i * 13f - 7f, -40f, i * 13f + 2f, -48f, 4f, new Tinta(255, 255, 255, 120)); }
        static void Llave(Trazos t, float x, float y, float g, Tinta c) { t.Guardar(); t.Mover(x, y); t.Girar(g * -1f); t.Linea(0f, 0f, 0f, 42f, 8f, c); t.Linea(0f, 30f, 11f, 30f, 6f, c); t.Linea(0f, 41f, 13f, 41f, 6f, c); t.Circulo(0f, 0f, 11f, c); t.Circulo(0f, -1f, 4f, Noche); t.Volver(); }

        /// <summary>Ícono para un lugar del mapa según su función.</summary>
        public static string DeLugar(Lugar l)
        {
            if (l == null) return "pin"; string n = Textos.Plano(l.Nombre + " " + l.Tipo + " " + l.Id);
            if (l.Id == "candelaria" || l.Hace("inicio") || n.Contains("disco")) return "disco"; if (l.Hace("farmacia") || n.Contains("farmacia") || n.Contains("clinica")) return "farmacia"; if (n.Contains("copec") || n.Contains("shell") || n.Contains("petro") || n.Contains("bencin")) return "bencina"; if (l.Hace("peligro") || n.Contains("comisar") || n.Contains("paco")) return "paco";
            if (n.Contains("burger") || n.Contains("mcdo") || n.Contains("wendy") || n.Contains("comida") || n.Contains("rest") || n.Contains("kfc") || n.Contains("pizza") || n.Contains("napoli")) return "comida"; if (l.Hace("compra") || n.Contains("mall") || n.Contains("super")) return "compra"; if (l.Hace("banca")) return "banca"; if (n.Contains("cerro") || n.Contains("parque") || n.Contains("plaza") || n.Contains("golf") || n.Contains("cancha")) return "arbol"; return "pin";
        }
    }
}
