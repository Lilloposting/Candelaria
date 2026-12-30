using System;
using System.Collections.Generic;

namespace Cande.Interiores
{
    /// <summary>Dónde quedó un dibujo en el atlas.</summary>
    public struct SitioI { public int Capa; public float U0, V0, U1, V1, Aspecto; }

    /// <summary>Atlas de dibujos hechos por código: pantallas, afiches, etiquetas, letreros. Todo es inventado; sin marcas ni logos de verdad.</summary>
    public static partial class LaminasI
    {
        public const int Lado = 1024; const int Orilla = 4;
        sealed class Hoja { public string Id; public int W, H, X, Y, Pag; public Action<PapelI> Pinta; }
        static readonly List<Hoja> hojas = new List<Hoja>(); static readonly Dictionary<string, Hoja> por = new Dictionary<string, Hoja>(); public static int Paginas { get; private set; }
        static void H(string id, int w, int h, Action<PapelI> p) { Hoja x = new Hoja { Id = id, W = w, H = h, Pinta = p }; hojas.Add(x); por[id] = x; }
        static LaminasI()
        {
            Mcdo(); Liquidos(); Copec(); Farmacia(); After(); Afuera();
            List<Hoja> o = new List<Hoja>(hojas); for (int i = 1; i < o.Count; i++) { Hoja h = o[i]; int j = i - 1; while (j >= 0 && (o[j].H < h.H || o[j].H == h.H && string.CompareOrdinal(o[j].Id, h.Id) > 0)) { o[j + 1] = o[j]; j--; } o[j + 1] = h; }
            List<int[]> rep = new List<int[]>(); // pag, y, alto, x libre
            List<int> usado = new List<int>(); foreach (Hoja h in o)
            {
                int w = h.W + Orilla * 2, a = h.H + Orilla * 2; int[] r = null; foreach (int[] q in rep) if (q[2] >= a && q[2] <= a * 1.5f + 8 && q[3] + w <= Lado) { r = q; break; }
                if (r == null) { int pag = -1; for (int i = 0; i < usado.Count; i++) if (usado[i] + a <= Lado) { pag = i; break; } if (pag < 0) { usado.Add(0); pag = usado.Count - 1; } r = new[] { pag, usado[pag], a, 0 }; usado[pag] += a; rep.Add(r); }
                h.Pag = r[0]; h.X = r[3] + Orilla; h.Y = r[1] + Orilla; r[3] += w;
            }
            Paginas = usado.Count;
        }
        public static bool Hay(string id) { return por.ContainsKey(id); }
        public static SitioI De(string id) { Hoja h; if (!por.TryGetValue(id, out h)) h = hojas[0]; return new SitioI { Capa = CapaI.Lamina + h.Pag, U0 = h.X / (float)Lado, U1 = (h.X + h.W) / (float)Lado, V1 = 1f - h.Y / (float)Lado, V0 = 1f - (h.Y + h.H) / (float)Lado, Aspecto = h.W / (float)h.H }; }
        /// <summary>RGBA de cada página, fila 0 abajo. Se puede llamar en otro hilo.</summary>
        public static byte[][] Pintar()
        {
            PapelI[] p = new PapelI[Paginas]; for (int i = 0; i < p.Length; i++) p[i] = new PapelI(Lado, Lado);
            foreach (Hoja h in hojas) { PapelI q = p[h.Pag]; q.Ventana(h.X, h.Y, h.W, h.H); h.Pinta(q); Orillar(q, h); }
            byte[][] r = new byte[p.Length][]; for (int i = 0; i < r.Length; i++) { byte[] b = new byte[Lado * Lado * 4]; for (int y = 0; y < Lado; y++) Buffer.BlockCopy(p[i].Px, y * Lado * 4, b, (Lado - 1 - y) * Lado * 4, Lado * 4); r[i] = b; }
            return r;
        }
        static void Orillar(PapelI q, Hoja h)
        {
            for (int y = h.Y - Orilla; y < h.Y + h.H + Orilla; y++) for (int x = h.X - Orilla; x < h.X + h.W + Orilla; x++) { int cx = Mate.Limitar(x, h.X, h.X + h.W - 1), cy = Mate.Limitar(y, h.Y, h.Y + h.H - 1); if (cx == x && cy == y || x < 0 || y < 0 || x >= Lado || y >= Lado) continue; Buffer.BlockCopy(q.Px, (cy * Lado + cx) * 4, q.Px, (y * Lado + x) * 4, 4); }
        }

        // ---------- dibujitos ----------
        const uint Pan = 0xe2973fu, PanC = 0xf2b65fu, Carne = 0x5c2f1cu, Lechuga = 0x7cb63cu, Queso = 0xffc22eu, Tomate = 0xd9412fu, Crema = 0xfff1d0u, Rojo = 0xc02a26u, Ama = 0xffc93au, Vino = 0x5a1a14u, Noche = 0x17131cu;
        static void Burga(PapelI p, float x, float y, float s, int carnes = 1, bool cara = false)
        {
            float h = 0.13f * s, y0 = y; p.Rect(x - s * 0.46f, y0 - s * 0.17f, s * 0.92f, s * 0.17f, Pan, s * 0.07f); y0 -= s * 0.17f;
            for (int i = 0; i < carnes; i++) { p.Rect(x - s * 0.50f, y0 - h, s, h, Carne, h * 0.5f); y0 -= h; p.Poli(Queso, x - s * 0.47f, y0 - h * 0.35f, x + s * 0.47f, y0 - h * 0.35f, x + s * 0.30f, y0 + h * 0.55f, x + s * 0.14f, y0 + h * 0.05f, x - s * 0.10f, y0 + h * 0.75f, x - s * 0.28f, y0 + h * 0.05f); y0 -= h * 0.35f; }
            for (int i = 0; i < 7; i++) p.Circulo(x - s * 0.45f + i * s * 0.15f, y0 - s * 0.02f, s * 0.075f, i % 2 == 0 ? Lechuga : 0x8fc94cu); p.Rect(x - s * 0.44f, y0 - s * 0.11f, s * 0.88f, s * 0.06f, Tomate, s * 0.03f); y0 -= s * 0.09f;
            p.Domo(x, y0, s * 0.49f, s * 0.36f, Pan); p.Elipse(x - s * 0.12f, y0 - s * 0.24f, s * 0.24f, s * 0.07f, PanC, 0.7f, -0.2f); if (!cara) for (int i = 0; i < 7; i++) p.Elipse(x + (i - 3) * s * 0.12f, y0 - s * (0.16f + (i % 2) * 0.09f), s * 0.024f, s * 0.014f, Crema, 1f, i);
            else { p.Circulo(x - s * 0.15f, y0 - s * 0.16f, s * 0.085f, 0xffffffu); p.Circulo(x + s * 0.15f, y0 - s * 0.16f, s * 0.085f, 0xffffffu); p.Circulo(x - s * 0.13f, y0 - s * 0.14f, s * 0.035f, Noche); p.Circulo(x + s * 0.13f, y0 - s * 0.14f, s * 0.035f, Noche); p.Rect(x - s * 0.245f, y0 - s * 0.26f, s * 0.19f, s * 0.085f, Pan); p.Rect(x + s * 0.055f, y0 - s * 0.26f, s * 0.19f, s * 0.085f, Pan); }
        }
        static void PapasF(PapelI p, float x, float y, float s, uint caja = Rojo) { for (int i = 0; i < 8; i++) { float d = (i - 3.5f) * s * 0.085f; p.Linea(x + d * 0.8f, y - s * 0.3f, x + d * 1.25f, y - s * (0.72f + (i * 7 % 5) * 0.055f), s * 0.085f, i % 2 == 0 ? 0xffd45au : 0xf5bd3au); } p.Poli(caja, x - s * 0.36f, y - s * 0.52f, x - s * 0.18f, y - s * 0.44f, x + s * 0.18f, y - s * 0.44f, x + s * 0.36f, y - s * 0.52f, x + s * 0.27f, y, x - s * 0.27f, y); p.Circulo(x, y - s * 0.2f, s * 0.1f, Ama); }
        static void VasoF(PapelI p, float x, float y, float s, uint c, uint banda, bool bombilla = true) { if (bombilla) { p.Linea(x + s * 0.04f, y - s * 0.75f, x + s * 0.12f, y - s * 1.05f, s * 0.05f, 0xf4f4f4u); p.Linea(x + s * 0.12f, y - s * 1.05f, x + s * 0.28f, y - s * 1.1f, s * 0.05f, Tomate); } p.Poli(c, x - s * 0.27f, y - s * 0.76f, x + s * 0.27f, y - s * 0.76f, x + s * 0.2f, y, x - s * 0.2f, y); p.Poli(banda, x - s * 0.247f, y - s * 0.5f, x + s * 0.247f, y - s * 0.5f, x + s * 0.222f, y - s * 0.24f, x - s * 0.222f, y - s * 0.24f); p.Rect(x - s * 0.3f, y - s * 0.82f, s * 0.6f, s * 0.09f, 0xf7f7f7u, s * 0.03f); }
        static void CafeF(PapelI p, float x, float y, float s, uint c = 0xf6ead2u) { p.Rect(x - s * 0.3f, y - s * 0.5f, s * 0.6f, s * 0.5f, c, s * 0.1f); p.Aro(x + s * 0.34f, y - s * 0.28f, s * 0.12f, s * 0.07f, c); p.Elipse(x, y - s * 0.5f, s * 0.3f, s * 0.07f, 0x4a2a18u); for (int i = -1; i < 2; i++) { p.Linea(x + i * s * 0.14f, y - s * 0.64f, x + i * s * 0.14f + s * 0.05f, y - s * 0.76f, s * 0.04f, 0xffffffu, 0.75f); p.Linea(x + i * s * 0.14f + s * 0.05f, y - s * 0.76f, x + i * s * 0.14f, y - s * 0.9f, s * 0.04f, 0xffffffu, 0.6f); } }
        static void HeladoF(PapelI p, float x, float y, float s, uint c = 0xfff3dcu) { p.Poli(0xd99a4au, x - s * 0.17f, y - s * 0.42f, x + s * 0.17f, y - s * 0.42f, x + s * 0.07f, y, x - s * 0.07f, y); p.Elipse(x, y - s * 0.48f, s * 0.24f, s * 0.12f, c); p.Elipse(x, y - s * 0.62f, s * 0.18f, s * 0.11f, c); p.Elipse(x + s * 0.01f, y - s * 0.74f, s * 0.11f, s * 0.09f, c); p.Linea(x + s * 0.01f, y - s * 0.8f, x + s * 0.07f, y - s * 0.9f, s * 0.05f, c); p.Elipse(x - s * 0.06f, y - s * 0.5f, s * 0.13f, s * 0.03f, 0xe8d6b0u, 0.8f, -0.2f); p.Elipse(x - s * 0.03f, y - s * 0.635f, s * 0.1f, s * 0.025f, 0xe8d6b0u, 0.8f, -0.2f); }
        /// <summary>Completo de lado: palta, tomate y mayo.</summary>
        static void CompletoF(PapelI p, float x, float y, float s, bool italiano = true) { p.Rect(x - s * 0.5f, y - s * 0.2f, s, s * 0.2f, Pan, s * 0.1f); p.Rect(x - s * 0.56f, y - s * 0.31f, s * 1.12f, s * 0.17f, 0xb8472eu, s * 0.085f); for (int i = 0; i < 9; i++) p.Circulo(x - s * 0.42f + i * s * 0.105f, y - s * 0.31f, s * 0.058f, i % 2 == 0 ? Tomate : 0xe5584au); if (italiano) for (int i = 0; i < 8; i++) p.Elipse(x - s * 0.39f + i * s * 0.112f, y - s * 0.36f, s * 0.075f, s * 0.05f, 0x9dc24au); for (int i = 0; i < 8; i++) p.Linea(x - s * 0.42f + i * s * 0.105f, y - s * (i % 2 == 0 ? 0.43f : 0.36f), x - s * 0.42f + (i + 1) * s * 0.105f, y - s * (i % 2 == 0 ? 0.36f : 0.43f), s * 0.05f, 0xfff6dcu); p.Rect(x - s * 0.5f, y - s * 0.17f, s, s * 0.19f, PanC, s * 0.09f); }
        public static void BotellaF(PapelI p, float x, float y, float s, uint vidrio, uint etiqueta, uint tapa) { p.Rect(x - s * 0.13f, y - s * 0.62f, s * 0.26f, s * 0.62f, vidrio, s * 0.05f); p.Poli(vidrio, x - s * 0.13f, y - s * 0.6f, x - s * 0.05f, y - s * 0.76f, x + s * 0.05f, y - s * 0.76f, x + s * 0.13f, y - s * 0.6f); p.Rect(x - s * 0.045f, y - s * 0.97f, s * 0.09f, s * 0.25f, vidrio); p.Rect(x - s * 0.055f, y - s, s * 0.11f, s * 0.09f, tapa, s * 0.02f); p.Rect(x - s * 0.13f, y - s * 0.46f, s * 0.26f, s * 0.28f, etiqueta); p.Rect(x - s * 0.1f, y - s * 0.58f, s * 0.035f, s * 0.54f, 0xffffffu, s * 0.015f, 0.28f); }
        static void Papel(PapelI p, uint c = 0xfaf6eau) { p.Fondo(c); p.Pecas(30, 1f, 3f, 0xd8cfb8u, 0.25f, 5); }
        /// <summary>Hoja escrita con plumón y pegada con scotch.</summary>
        static void Aviso(string id, int w, int h, uint tinta, params string[] l)
        { H(id, w, h, p => { Papel(p); float a = (h - 26f) / l.Length; for (int i = 0; i < l.Length; i++) p.Texto(l[i], w * 0.5f, 18f + a * i + a * 0.14f, a * 0.56f, tinta, 0.15f, 0.5f, w - 22f, 0.04f); p.Poli(0xe9dfa8u, w * 0.36f, 0f, w * 0.64f, 0f, w * 0.63f, 12f, w * 0.37f, 13f); }); }

        // ---------- McDo ----------
        static void PantallaMenu(string id, string tit, Action<PapelI> cosas) { H(id, 384, 250, p => { p.Degrade(0x4a1514u, 0x260c0eu); cosas(p); p.Rect(0, 0, 384, 44, Rojo); p.Rect(0, 44, 384, 4, Ama); p.Texto(tit, 18, 10, 25, Crema, 0.18f, 0f); }); }
        static void Precio(PapelI p, string n, string lucas, float x, float y, float w) { p.Texto(n, x, y, 12.5f, Crema, 0.15f, 0f, w - 46f); p.Rect(x + w - 40f, y - 5f, 40f, 23f, Ama, 7f); p.Texto(lucas, x + w - 20f, y, 13.5f, Vino, 0.19f, 0.5f, 34f); }
        static void Mcdo()
        {
            PantallaMenu("menu1", "LAS BURGAS", p => { p.Rayos(118, 150, 18, 0x5a1a16u, 0f, 0.7f); Burga(p, 112, 214, 118, 2); Precio(p, "HAMBURGUESA", "5", 206, 76, 162); Precio(p, "TURBO TASTY", "7", 206, 118, 162); p.Texto("QUEDAS TURBO PESADO", 206, 144, 8.5f, 0xf0a070u, 0.14f, 0f); p.Texto("BIGMAC PORFAVOR", 206, 196, 9.5f, 0xc89a80u, 0.13f, 0f); p.Texto("LO DE SIEMPRE", 206, 214, 9.5f, 0xc89a80u, 0.13f, 0f); });
            PantallaMenu("menu2", "EL BAJÓN", p => { PapasF(p, 70, 220, 150); p.Rect(158, 160, 74, 58, 0xf2c230u, 10f); p.Elipse(195, 160, 37, 12, 0xffdc5au); p.Elipse(195, 159, 26, 7, 0xfff0a0u); Precio(p, "PAPAS", "2", 246, 78, 122); Precio(p, "CHEDDAR", "2", 246, 118, 122); p.Texto("NUNCA MÁS", 246, 164, 9.5f, 0xf0a070u, 0.14f, 0f); p.Texto("VA A SER PISCINA", 246, 181, 9.5f, 0xf0a070u, 0.14f, 0f); });
            PantallaMenu("menu3", "CAJITA FELIZ", p => { p.Rayos(108, 150, 16, 0x7a2a18u, 0.2f, 0.8f); p.Poli(Rojo, 50, 120, 166, 120, 172, 222, 44, 222); p.Poli(0x9c1f1cu, 50, 120, 84, 88, 132, 88, 166, 120); p.Aro(108, 86, 20, 9, Ama); p.Circulo(88, 156, 9, Ama); p.Circulo(128, 156, 9, Ama); p.Linea(82, 184, 108, 198, 8, Ama); p.Linea(108, 198, 134, 184, 8, Ama); Precio(p, "DE BLOQUES", "4", 206, 82, 162); p.Texto("TRAE JUGUETE", 206, 118, 11, 0xffd9a0u, 0.14f, 0f); p.Texto("NO ES PA NIÑOS", 206, 142, 11, 0xffd9a0u, 0.14f, 0f); p.Texto("ES PA BEALS", 206, 166, 11, 0xffd9a0u, 0.14f, 0f); });
            PantallaMenu("menu4", "PARA DESPERTAR", p => { CafeF(p, 74, 214, 112); HeladoF(p, 168, 224, 152); p.Linea(128, 96, 210, 218, 13, Tomate); p.Linea(210, 96, 128, 218, 13, Tomate); Precio(p, "CAFÉ", "2", 236, 82, 132); Precio(p, "AGÜITA", "1", 236, 122, 132); p.Texto("HELADO", 236, 166, 12.5f, 0x9a8078u, 0.14f, 0f); p.Texto("NO FUNCIONA", 236, 188, 9.5f, 0xf07060u, 0.15f, 0f); });
            H("menu5", 384, 250, p => { p.Degrade(0xffc93au, 0xf08a24u); p.Rayos(270, 150, 22, 0xffdd70u, 0.1f, 0.8f); Burga(p, 270, 226, 150, 3, true); p.Grito("TURBO", 26, 30, 42, 0xffffffu, Rojo, 0.17f, 0f, 170); p.Grito("TASTY", 26, 86, 42, 0xffffffu, Rojo, 0.17f, 0f, 170); p.Rect(26, 150, 130, 60, Rojo, 14); p.Texto("7 LUCAS", 91, 168, 22, Crema, 0.17f, 0.5f, 108); });
            H("promo_mc", 250, 384, p => { p.Degrade(0xffd45au, 0xf08a24u); p.Rayos(125, 210, 20, 0xffe489u, 0.1f, 0.7f); Burga(p, 125, 312, 170, 3, true); p.Grito("¿TIENES", 125, 24, 34, 0xffffffu, Rojo); p.Grito("SUEÑO?", 125, 76, 40, 0xffffffu, Rojo, 0.17f, 0.5f, 220); p.Rect(20, 332, 210, 36, Rojo, 12); p.Texto("COME Y SIGUE", 125, 342, 16, Crema, 0.17f, 0.5f, 190); });
            H("mural_mc", 512, 220, p => { p.Fondo(0xf3e0b4u); for (int i = 0; i < 7; i++) p.Circulo(30 + i * 78, 236, 74, i % 2 == 0 ? 0xe8a33au : 0xd9572eu); p.Circulo(256, 92, 60, 0xffd45au); p.Rayos(256, 92, 22, 0xf7cf73u, 0f, 0.5f); Burga(p, 120, 186, 104, 1, true); PapasF(p, 246, 190, 118); VasoF(p, 342, 188, 96, 0xffffffu, Rojo); Burga(p, 432, 186, 92, 3, true); });
            H("piso_mojado", 150, 230, p => { p.Fondo(0xffc41fu); p.Marco(8, 8, 134, 214, Noche, 5, 10); p.Poli(Noche, 75, 26, 128, 118, 22, 118); p.Poli(0xffc41fu, 75, 44, 112, 108, 38, 108); p.Circulo(66, 66, 8, Noche); p.Linea(68, 76, 84, 92, 9, Noche); p.Linea(84, 92, 100, 88, 8, Noche); p.Linea(84, 92, 74, 104, 8, Noche); p.Texto("OJO", 75, 132, 30, Noche, 0.18f); p.Texto("RECIÉN", 75, 174, 14, Noche, 0.16f); p.Texto("TRAPEADO", 75, 196, 14, Noche, 0.16f, 0.5f, 118); });
            Aviso("no_funciona", 190, 130, 0xb8302au, "HELADOS:", "NO FUNCIONA", "NO PREGUNTE");
            Aviso("cerramos_mc", 200, 130, 0x24345cu, "NO SE PUEDE", "DORMIR EN", "LOS JUEGOS");
            Aviso("banos_mc", 170, 96, 0x24345cu, "BAÑO SOLO", "CON BOLETA");
            H("bandeja_mc", 200, 140, p => { p.Fondo(0xf6e4bdu); p.Rayos(100, 70, 16, 0xf0d295u, 0f, 0.8f); p.Marco(8, 8, 184, 124, Rojo, 4, 8); p.Texto("NO LA BOTES", 100, 58, 20, Rojo, 0.16f, 0.5f, 160); });
            H("envoltorio", 96, 96, p => { p.Fondo(0xf7edd6u); for (int i = -4; i < 8; i++) p.Linea(i * 24f, 0, i * 24f + 60, 96, 7, Ama); for (int i = -4; i < 8; i++) p.Linea(i * 24f + 12, 0, i * 24f + 72, 96, 3, Rojo); });
            H("caja_papas", 96, 96, p => { p.Fondo(Rojo); p.Circulo(48, 50, 26, Ama); p.Circulo(40, 44, 4, Rojo); p.Circulo(56, 44, 4, Rojo); p.Linea(38, 56, 48, 63, 4, Rojo); p.Linea(48, 63, 58, 56, 4, Rojo); });
            H("vaso_mc", 160, 80, p => { p.Fondo(0xf6f1e6u); p.Rect(0, 26, 160, 34, Rojo); p.Texto("McDo", 40, 33, 19, Ama, 0.2f); p.Texto("McDo", 120, 33, 19, Ama, 0.2f); });
            H("pedido", 256, 150, p => { p.Fondo(0x12202au); p.Rect(0, 0, 256, 34, 0x2f8f4au); p.Texto("LISTOS", 64, 9, 15, 0xffffffu, 0.17f); p.Texto("ESPERANDO", 190, 9, 15, 0xffffffu, 0.17f, 0.5f, 110); p.Rect(126, 34, 3, 116, 0x2a4050u); p.Texto("46", 64, 48, 36, 0x7dff9au, 0.16f); p.Texto("41", 64, 100, 36, 0x7dff9au, 0.16f); p.Texto("47", 160, 50, 24, 0xffd070u, 0.15f); p.Texto("48", 220, 50, 24, 0xffd070u, 0.15f); p.Texto("3", 160, 92, 24, 0xffd070u, 0.15f); p.Texto("3", 220, 92, 24, 0xffd070u, 0.15f); p.Texto("PACIENCIA", 190, 132, 8, 0x7f98a8u, 0.14f); });
            H("mods", 256, 160, p => { p.Fondo(0x0f6f78u); p.Rect(22, 18, 212, 112, 0xd6d2c6u); p.Rect(22, 18, 212, 20, 0x1c3f8cu); p.Texto("RIVE MODS", 30, 23, 10, 0xffffffu, 0.16f, 0f); p.Rect(216, 21, 14, 14, 0xc03a30u); p.Texto("INSTALANDO", 128, 50, 12, 0x202020u, 0.14f); p.Rect(38, 76, 180, 20, 0xffffffu); p.Marco(38, 76, 180, 20, 0x505050u, 2); for (int i = 0; i < 16; i++) p.Rect(42 + i * 11, 79, 8, 14, 0x2f9a3eu); p.Texto("99%  FALTA donut.dll", 128, 108, 10, 0x8a2020u, 0.14f, 0.5f, 190); p.Rect(0, 142, 256, 18, 0xbdb8aau); p.Rect(3, 144, 44, 14, 0x3a8a3cu, 3); });
            H("neon_mods", 200, 60, p => { p.Fondo(0x07191au); p.Texto("RIVE MODS", 100, 15, 30, 0x5cffe0u, 0.13f, 0.5f, 176); });
            H("juegos_mc", 320, 90, p => { p.Fondo(0x2f7fd0u); for (int i = 0; i < 9; i++) p.Circulo(18 + i * 36, i % 2 * 70 + 10, 12, i % 3 == 0 ? 0xffd23au : i % 3 == 1 ? 0xf0563au : 0x57c25au); p.Grito("JUEGOS", 160, 22, 42, 0xffffffu, 0x1b4a86u); });
            H("regla_juegos", 90, 240, p => { p.Fondo(0xffe08au); for (int i = 0; i < 10; i++) p.Rect(0, i * 24, i % 2 == 0 ? 30 : 18, 3, Vino); p.Rect(34, 104, 56, 6, Rojo); p.Texto("HASTA", 62, 78, 10, Vino, 0.16f); p.Texto("AQUÍ", 62, 118, 10, Vino, 0.16f); p.Texto("TALA", 62, 24, 11, 0x8a6a3au, 0.14f); p.Texto("NO CABE", 60, 42, 7.5f, 0x8a6a3au, 0.14f); });
            H("caja_reg", 128, 96, p => { p.Fondo(0x1a2630u); p.Rect(6, 6, 72, 84, 0x263a48u, 4); for (int i = 0; i < 4; i++) p.Rect(12, 14 + i * 14, 40 + i * 6 % 18, 6, 0x9fd0e0u, 2); for (int j = 0; j < 4; j++) for (int i = 0; i < 2; i++) p.Rect(84 + i * 21, 8 + j * 21, 18, 17, (i + j) % 3 == 0 ? 0xe06a3au : (i + j) % 3 == 1 ? 0xffc93au : 0x57a05au, 3); p.Rect(12, 72, 60, 13, 0x57c25au, 3); });
        }

        // ---------- Líquidos ----------
        public static readonly uint[] Vidrios = { 0x3f7a3cu, 0x6a3a16u, 0xd8e6eau, 0x23502cu, 0xc98a2eu, 0x8a1f2cu, 0x4aa0b8u, 0xe9e2c8u };
        static void Etiqueta(PapelI p, int i, float x, float w, float h)
        {
            string[] n = { "PISCO", "CHELA", "VODKA", "VINO", "RON", "TINTO", "GIN", "PIPEÑO" }, s = { "DEL BUENO", "BIEN FRÍA", "SIN APURO", "EN CAJA NO", "PIRATA", "MANCHA", "AL TIEMPO", "TERREMOTO" }; uint[] f = { 0xf3ead2u, 0xd9a528u, 0xf4f7fau, 0xefe4c4u, 0x2a1a14u, 0x6a1522u, 0xe88aa8u, 0xf7f1dcu }, t = { 0x9c2a20u, 0x5a1408u, 0x274a8cu, 0x3a2412u, 0xe0b05au, 0xf0d9b0u, 0xfff4f6u, 0x2f6a38u };
            p.Rect(x, 0, w, h, f[i]); p.Rect(x, 6, w, 3, t[i]); p.Rect(x, h - 9, w, 3, t[i]); if (i == 0) p.Estrella(x + w * 0.5f, 30, 14, 6, 5, t[i]); else if (i == 1) { p.Circulo(x + w * 0.5f, 30, 15, t[i]); p.Rect(x + w * 0.5f - 6, 22, 12, 17, Ama, 2); p.Circulo(x + w * 0.5f, 22, 7, 0xffffffu); } else if (i == 2) p.Poli(t[i], x + w * 0.5f, 14, x + w * 0.5f + 20, 44, x + w * 0.5f - 20, 44); else if (i == 3 || i == 5) for (int k = 0; k < 6; k++) p.Circulo(x + w * 0.5f + (k < 3 ? (k - 1) * 11 : k < 5 ? (k - 3.5f) * 11 : 0), k < 3 ? 22 : k < 5 ? 31 : 40, 6, i == 3 ? 0x7a9a3au : 0xc0506au); else if (i == 4) { p.Circulo(x + w * 0.5f, 28, 13, t[i]); p.Circulo(x + w * 0.5f - 5, 27, 3, f[i]); p.Circulo(x + w * 0.5f + 5, 27, 3, f[i]); p.Rect(x + w * 0.5f - 6, 36, 12, 7, t[i], 2); } else if (i == 6) for (int k = 0; k < 5; k++) p.Elipse(x + w * 0.5f, 30, 15, 5, t[i], 0.8f, k * 0.63f); else p.Domo(x + w * 0.5f, 42, 20, 22, t[i]);
            p.Texto(n[i], x + w * 0.5f, 52, 17, t[i], 0.18f, 0.5f, w - 14); p.Texto(s[i], x + w * 0.5f, 77, 7.5f, t[i], 0.14f, 0.5f, w - 14);
        }
        static void Liquidos()
        {
            for (int i = 0; i < 8; i++) { int k = i; H("etiqueta" + k, 192, 96, p => { p.Fondo(0x888888u); Etiqueta(p, k, 0, 96, 96); Etiqueta(p, k, 96, 96, 96); }); }
            H("chapa_cerveza", 128, 96, p => { p.Fondo(0xc9ccd0u); p.Rect(0, 14, 128, 68, 0xc02a26u); p.Rect(0, 14, 128, 5, Ama); p.Rect(0, 77, 128, 5, Ama); p.Texto("LA FRÍA", 64, 36, 22, 0xffffffu, 0.2f, 0.5f, 104); });
            H("caja_cerveza", 192, 128, p => { p.Fondo(0xb5342au); p.Rect(0, 0, 192, 18, 0x8f231cu); p.Texto("LA FRÍA", 96, 34, 32, 0xffffffu, 0.19f, 0.5f, 160); p.Texto("24 AMIGOS", 96, 80, 13, Ama, 0.16f); p.Texto("1 CHELA 1 KM", 96, 104, 9, 0xf3c9a0u, 0.14f); });
            H("caja_vino", 192, 128, p => { p.Fondo(0xc59a62u); p.Grano(12, 3); p.Rect(14, 18, 164, 92, 0x5a1522u); p.Texto("CAJA DE 12", 96, 34, 14, 0xf0d9b0u, 0.15f); p.Texto("TINTO", 96, 58, 28, 0xf0d9b0u, 0.17f); p.Texto("FRÁGIL", 96, 94, 8, 0xf0d9b0u, 0.15f); });
            H("oferta_promo", 384, 200, p => { p.Fondo(0xffd21fu); p.Rayos(192, 120, 28, 0xffe35au, 0f, 1f); p.Rect(0, 0, 384, 40, 0xc02a26u); p.Texto("LA PROMO COMPLETA", 192, 10, 21, 0xffffffu, 0.18f, 0.5f, 350); BotellaF(p, 52, 186, 128, 0x3f7a3cu, 0xf3ead2u, 0x9c2a20u); p.Texto("+", 92, 112, 22, Noche, 0.2f); BotellaF(p, 130, 186, 128, 0x3a1a14u, 0xc02a26u, 0xc02a26u); p.Texto("+", 170, 112, 22, Noche, 0.2f); p.Rect(186, 110, 60, 74, 0xe6f6ffu, 12); for (int i = 0; i < 7; i++) p.Rect(192 + i % 3 * 17, 118 + i / 3 * 20, 15, 15, i % 2 == 0 ? 0xa8dcf4u : 0xc8ecfbu, 4); p.Texto("HIELO", 216, 168, 9, 0x2a6a9cu, 0.18f); p.Texto("+", 262, 112, 22, Noche, 0.2f); for (int i = 0; i < 3; i++) p.Poli(0xffffffu, 280 + i * 9, 104 + i * 12, 330 + i * 9, 104 + i * 12, 324 + i * 9, 160 + i * 12, 286 + i * 9, 160 + i * 12); p.Estrella(348, 80, 34, 25, 12, 0xc02a26u); p.Texto("7", 348, 62, 34, 0xffffffu, 0.18f); });
            Aviso("se_cobra", 230, 130, 0xb8302au, "BOTELLA QUE", "SE QUIEBRA", "SE PAGA");
            Aviso("cierra_ya", 230, 130, 0xb8302au, "CERRAMOS EN", "UN MINUTO", "EN SERIO");
            Aviso("carnet", 190, 110, 0x24345cu, "CARNET", "EN LA MANO");
            Aviso("no_fiado", 190, 110, 0x24345cu, "HOY NO SE FÍA", "MAÑANA TAMPOCO");
            string[] pas = { "PISCOS", "RON Y GIN", "VINOS", "BEBIDAS", "VASOS", "CHELAS", "HIELO" }; uint[] cp = { 0x2f6a38u, 0x8a4a1cu, 0x6a1522u, 0x1f5a9cu, 0x5a4a8cu, 0xb87a14u, 0x2a8ab0u }; for (int i = 0; i < pas.Length; i++) { int k = i; H("pasillo" + k, 230, 64, p => { p.Fondo(cp[k]); p.Marco(5, 5, 220, 54, 0xffffffu, 2.5f, 6); p.Texto(pas[k], 115, 18, 27, 0xffffffu, 0.17f, 0.5f, 196); }); }
            H("hielo", 128, 150, p => { p.Fondo(0xd6effbu); for (int i = 0; i < 30; i++) p.Rect(4 + i * 37 % 112, 4 + i * 53 % 134, 20, 20, i % 3 == 0 ? 0xf2fbffu : i % 3 == 1 ? 0xb8e2f5u : 0xc9ebf8u, 5); p.Rect(10, 44, 108, 58, 0x1f6fb0u, 10); p.Texto("HIELO", 64, 54, 22, 0xffffffu, 0.19f, 0.5f, 94); p.Texto("NADIE TRAE NUNCA", 64, 86, 7, 0xd6effbu, 0.15f, 0.5f, 98); });
            H("vasos", 128, 80, p => { p.Fondo(0xd8e8f4u); p.Rect(0, 20, 128, 40, 0xe0403au); p.Texto("50 VASOS", 64, 32, 16, 0xffffffu, 0.18f, 0.5f, 110); });
            H("bebida", 160, 80, p => { p.Fondo(0x2a0f0cu); p.Rect(0, 16, 160, 48, 0xc8302au); p.Texto("COLA", 40, 28, 23, 0xffffffu, 0.2f); p.Texto("COLA", 120, 28, 23, 0xffffffu, 0.2f); });
            H("bebida_n", 160, 80, p => { p.Fondo(0xf08a1eu); p.Rect(0, 16, 160, 48, 0xffffffu); p.Texto("FANTÁSTICA", 80, 30, 19, 0xe86a10u, 0.2f, 0.5f, 140); });
            H("fria", 320, 56, p => { p.Fondo(0x0f4f86u); p.Texto("BIEN HELADA", 160, 13, 30, 0xe6f8ffu, 0.16f, 0.5f, 290); });
            H("oferta", 200, 200, p => { p.Fondo(0xc02a26u); p.Estrella(100, 100, 98, 76, 14, 0xffd21fu); p.Texto("OFERTA", 100, 58, 28, 0xc02a26u, 0.2f, 0.5f, 130); p.Texto("RELÁMPAGO", 100, 104, 17, 0xc02a26u, 0.18f, 0.5f, 130); p.Texto("-1 LUCA", 100, 134, 15, 0x17131cu, 0.17f, 0.5f, 100); });
            H("loteria", 160, 120, p => { p.Degrade(0x3f9a4au, 0x1f6a38u); p.Grito("RASPE", 80, 18, 28, 0xffe14au, 0x0f3a1cu); p.Texto("Y PIERDA", 80, 62, 17, 0xffffffu, 0.17f); for (int i = 0; i < 5; i++) p.Circulo(24 + i * 28, 102, 10, 0xffe14au); });
            H("camion", 220, 150, p => { p.Degrade(0x1d3a66u, 0xe08a4au); p.Poli(0x24324au, 0, 100, 50, 48, 92, 92, 140, 36, 220, 100, 220, 150, 0, 150); p.Poli(0xf2f2f2u, 140, 36, 158, 58, 146, 56, 132, 64, 126, 54); BotellaF(p, 110, 146, 118, 0x3f7a3cu, 0xf3ead2u, 0x9c2a20u); p.Texto("PISCO", 110, 98, 9, 0x9c2a20u, 0.18f); p.Texto("DEL VALLE DE ALLÁ", 110, 8, 11, 0xffffffu, 0.15f, 0.5f, 200); });
        }

        // ---------- Copec ----------
        static void Copec()
        {
            const uint Na = 0xe0662cu, Az = 0x2f4a8au;
            H("menu_co1", 384, 200, p => { p.Fondo(0x1c2a4cu); p.Rect(0, 0, 384, 40, Na); p.Texto("COMPLETOS", 18, 9, 22, 0xffffffu, 0.17f, 0f); CompletoF(p, 108, 150, 164); p.Rect(228, 60, 140, 40, Ama, 9); p.Texto("ITALIANO", 240, 74, 12, Vino, 0.16f, 0f, 84); p.Texto("4", 350, 70, 20, Vino, 0.19f); p.Texto("LA FILA ES", 298, 118, 11, 0xd0dcf4u, 0.14f); p.Texto("PARTE DE LA", 298, 138, 11, 0xd0dcf4u, 0.14f); p.Texto("EXPERIENCIA", 298, 158, 11, 0xd0dcf4u, 0.14f); p.Texto("NO LO DEJE SOLO CERCA DE BEALS", 108, 178, 8, 0x8fa4d0u, 0.14f, 0.5f, 200); });
            H("menu_co2", 384, 200, p => { p.Fondo(0x1c2a4cu); p.Rect(0, 0, 384, 40, Az); p.Texto("CAFÉ Y COMPAÑÍA", 18, 9, 22, 0xffffffu, 0.17f, 0f, 340); CafeF(p, 78, 176, 124); Precio(p, "CAFÉ", "2", 176, 66, 186); Precio(p, "EMPANADA", "3", 176, 102, 186); Precio(p, "MONSTER", "3", 176, 138, 186); p.Texto("LIMPIA UN VIDRIO Y EL CAFÉ VA GRATIS", 270, 176, 8.5f, 0xffc89au, 0.14f, 0.5f, 200); });
            H("franja_co", 512, 48, p => { p.Fondo(Na); p.Rect(0, 36, 512, 12, Az); p.Texto("LA PREVIA DEL COMPLETO", 256, 8, 20, 0xffffffu, 0.17f, 0.5f, 460); });
            string[] sn = { "PAPITAS", "RAMITAS", "CHISPOP", "MANÍ", "TRENCITO", "GALLETA", "CHICLE", "SUFLÉ" }; uint[] sf = { 0xf2c230u, 0xd9402cu, 0x3a8a4au, 0x8a5a2au, 0x7a2a1cu, 0x2f6ab0u, 0x5cc25au, 0xe87a1eu }; for (int i = 0; i < 8; i++) { int k = i; H("snack" + k, 90, 120, p => { p.Degrade(sf[k], PintaI.Mezcla(sf[k], 0u, 0.25f)); p.Rect(0, 0, 90, 9, 0xe9e9e9u); p.Rect(0, 111, 90, 9, 0xe9e9e9u); p.Circulo(45, 74, 24, 0xfff2cfu); for (int j = 0; j < 5; j++) p.Elipse(33 + j * 6, 70 + j % 2 * 9, 10, 6, k == 4 || k == 5 ? 0x5a2f18u : 0xeeb040u, 1f, j); p.Grito(sn[k], 45, 24, 17, 0xffffffu, 0x2a1410u, 0.17f, 0.5f, 76); }); }
            H("revistas", 256, 128, p => { uint[] c = { 0xd83a5au, 0x2f8ac0u, 0xf0b020u, 0x5a3a8au }; string[] t = { "AUTOS", "PESCA", "SUEÑOS", "CHISMES" }; for (int i = 0; i < 4; i++) { p.Rect(i * 64 + 2, 2, 60, 124, c[i], 3); p.Texto(t[i], i * 64 + 32, 10, 13, 0xffffffu, 0.18f, 0.5f, 52); p.Circulo(i * 64 + 32, 66, 18, 0xf2d0a8u); p.Domo(i * 64 + 32, 62, 19, 18, i % 2 == 0 ? 0x3a2018u : 0xc08a30u); p.Circulo(i * 64 + 26, 68, 2.4f, Noche); p.Circulo(i * 64 + 38, 68, 2.4f, Noche); p.Rect(i * 64 + 8, 98, 48, 5, 0xffffffu); p.Rect(i * 64 + 8, 108, 34, 5, 0xffffffu); } });
            Aviso("caja2", 170, 96, 0xb8302au, "CAJA 2", "CERRADA");
            Aviso("un_enchufe", 190, 100, 0x24345cu, "UN ENCHUFE", "UN CELULAR");
            Aviso("no_apure", 210, 120, 0x24345cu, "NO APURE", "AL CAJERO", "ES PEOR");
            H("cafetera", 128, 128, p => { p.Fondo(0x1a1c22u); p.Rect(8, 8, 112, 60, 0x0c2a34u, 6); CafeF(p, 34, 60, 46); p.Texto("ELIJA", 86, 22, 13, 0x8ff0ffu, 0.15f); p.Texto("CALENTANDO", 86, 44, 8, 0xffc070u, 0.15f, 0.5f, 60); for (int i = 0; i < 8; i++) { p.Circulo(22 + i % 4 * 28, 86 + i / 4 * 26, 9, i == 2 ? 0x57d06au : 0x4a505cu); p.Circulo(22 + i % 4 * 28, 86 + i / 4 * 26, 5, i == 2 ? 0xc0ffc8u : 0x7a8290u); } });
            H("cajero", 128, 128, p => { p.Fondo(0x103a6cu); p.Rect(0, 0, 128, 24, 0x0a2446u); p.Texto("CAJERO", 64, 6, 13, 0xffffffu, 0.17f); p.Texto("ESPERE UN", 64, 42, 12, 0xd6ecffu, 0.14f); p.Texto("MOMENTO", 64, 62, 12, 0xd6ecffu, 0.14f); for (int i = 0; i < 8; i++) { V2 d = Mate.Dir(i * Mate.PI / 4f); p.Circulo(64 + d.X * 13, 100 - d.Z * 13, 3.4f, PintaI.Mezcla(0x103a6cu, 0xffffffu, i / 7f)); } });
            H("reloj", 128, 128, p => { p.Fondo(0xf2f2eeu); p.Circulo(64, 64, 62, 0x20242cu); p.Circulo(64, 64, 54, 0xfafaf6u); for (int i = 0; i < 12; i++) { V2 d = Mate.Dir(i * Mate.PI / 6f); p.Linea(64 + d.X * 44, 64 - d.Z * 44, 64 + d.X * 50, 64 - d.Z * 50, i % 3 == 0 ? 5 : 3, 0x20242cu); } });
            H("bolsa_carbon", 100, 130, p => { p.Fondo(0xc9a26au); p.Grano(16, 9); p.Rect(8, 34, 84, 60, 0x2a2420u, 6); p.Texto("CARBÓN", 50, 46, 15, 0xffffffu, 0.18f, 0.5f, 74); p.Texto("PAL ASADO", 50, 74, 8, 0xe8a050u, 0.16f); });
            H("aceite", 90, 110, p => { p.Fondo(0x3a6a2au); p.Rect(6, 30, 78, 54, 0xf3ead2u, 5); p.Texto("ACEITE", 45, 38, 13, 0x3a5a1cu, 0.17f, 0.5f, 70); p.Texto("DE OLIVA", 45, 58, 9, 0x3a5a1cu, 0.16f, 0.5f, 70); p.Circulo(34, 16, 7, 0x9dc24au); p.Circulo(52, 18, 7, 0x7a9a2au); });
            H("pizarra", 200, 150, p => { p.Fondo(0x243229u); p.Marco(4, 4, 192, 142, 0x8a5a30u, 9); p.Texto("ACEITE HOY", 100, 24, 17, 0xf4f4e8u, 0.12f); p.Texto("3 A 8 LUCAS", 100, 56, 20, 0xffe07au, 0.12f, 0.5f, 164); p.Texto("ESTÁ PA ARBITRAR", 100, 92, 11, 0xa8e0b0u, 0.12f, 0.5f, 168); p.Linea(24, 128, 60, 118, 3, 0xff9a8au); p.Linea(60, 118, 96, 130, 3, 0xff9a8au); p.Linea(96, 130, 140, 112, 3, 0xff9a8au); p.Linea(140, 112, 176, 122, 3, 0xff9a8au); });
        }

        // ---------- Farmacia ----------
        static void Farmacia()
        {
            string[] n = { "SUERO", "TOSINOL", "CURITAS", "VITA C", "DORMIL NO", "BICHO OFF", "GEL", "ALOE" }; uint[] c = { 0x2a8ad0u, 0xe04a3au, 0xf0b89au, 0xf59a1cu, 0x6a4ab0u, 0x3a9a4au, 0x2ab0a8u, 0x8ac24au };
            for (int i = 0; i < 8; i++) { int k = i; H("remedio" + k, 96, 64, p => { p.Fondo(0xfbfbf8u); p.Rect(0, 0, 96, 20, c[k]); p.Rect(0, 56, 96, 8, c[k]); p.Texto(n[k], 48, 27, 14, PintaI.Mezcla(c[k], 0u, 0.25f), 0.18f, 0.5f, 82); p.Rect(74, 5, 12, 10, 0xffffffu); p.Rect(78.5f, 6, 3, 8, c[k]); p.Rect(76, 8.5f, 8, 3, c[k]); }); }
            H("turno", 384, 90, p => { p.Fondo(0x0f6a40u); p.Rect(20, 34, 48, 20, 0xffffffu); p.Rect(34, 20, 20, 48, 0xffffffu); p.Texto("FARMACIA DE TURNO", 226, 24, 24, 0xffffffu, 0.16f, 0.5f, 290); p.Texto("Y DE MAL HUMOR", 226, 60, 12, 0xa8f0c8u, 0.14f); });
            H("numero", 128, 90, p => { p.Fondo(0x0a0c0au); p.Texto("ATENDIENDO", 64, 10, 9, 0xc0c0c0u, 0.15f); p.Texto("86", 64, 30, 46, 0xff4a30u, 0.15f); });
            Aviso("sin_verguenza", 230, 130, 0x24345cu, "SI PICA", "PREGUNTE NOMÁS", "NO JUZGAMOS (MUCHO)");
            H("letras_ojo", 130, 200, p => { p.Fondo(0xfdfdfau); p.Texto("E", 65, 14, 42, Noche, 0.17f); p.Texto("ABDO", 65, 74, 22, Noche, 0.16f); p.Texto("COMPLETO", 65, 110, 14, Noche, 0.16f, 0.5f, 110); p.Texto("NOMANEJES", 65, 138, 10, Noche, 0.15f); p.Texto("TOMAAGUITA", 65, 160, 7, Noche, 0.15f); p.Texto("SILEESESTOESTASBIEN", 65, 178, 4.5f, Noche, 0.15f); });
            H("afiche_caña", 180, 240, p => { p.Degrade(0x7ad0f0u, 0x2a78c0u); p.Texto("¿CAÑA?", 90, 18, 30, 0xffffffu, 0.18f); p.Circulo(90, 132, 50, 0xf2d0a8u); p.Circulo(72, 126, 9, 0xffffffu); p.Circulo(108, 126, 9, 0xffffffu); p.Circulo(74, 129, 4, 0xb02a2au); p.Circulo(106, 129, 4, 0xb02a2au); p.Linea(72, 158, 90, 150, 5, Vino); p.Linea(90, 150, 108, 158, 5, Vino); p.Rect(56, 96, 68, 13, 0xe9f7ffu, 6); p.Texto("SUERO 5 LUCAS", 90, 204, 15, 0xffffffu, 0.17f, 0.5f, 160); });
            H("piso_flecha", 128, 128, p => { p.Fondo(0x2fae6au); p.Circulo(64, 64, 58, 0xffffffu); p.Texto("ESPERE", 64, 40, 15, 0x1a7a48u, 0.17f); p.Texto("SU TURNO", 64, 68, 13, 0x1a7a48u, 0.16f, 0.5f, 92); });
        }

        // ---------- After ----------
        static void After()
        {
            H("af_quiltros", 180, 250, p => { p.Degrade(0x2a1140u, 0xc02a6au); p.Texto("LOS QUILTROS", 90, 20, 19, 0xffe07au, 0.18f, 0.5f, 156); p.Circulo(90, 128, 48, 0xb87a40u); p.Poli(0x7a4a24u, 46, 104, 38, 62, 74, 86); p.Poli(0x7a4a24u, 134, 104, 142, 62, 106, 86); p.Circulo(72, 122, 9, 0xffffffu); p.Circulo(108, 122, 9, 0xffffffu); p.Circulo(74, 124, 4, Noche); p.Circulo(106, 124, 4, Noche); p.Elipse(90, 146, 13, 9, Noche); p.Elipse(90, 168, 9, 14, 0xe86a80u); p.Texto("EN VIVO", 90, 200, 20, 0xffffffu, 0.17f); p.Texto("ENTRADA: UN HUESO", 90, 228, 9, 0xffc8dcu, 0.14f, 0.5f, 156); });
            H("af_luna", 180, 250, p => { p.Degrade(0x0c1a3cu, 0x3a5a9cu); p.Pecas(60, 0.6f, 1.6f, 0xffffffu, 0.9f, 77); p.Circulo(90, 92, 46, 0xf6e8b8u); p.Circulo(76, 80, 8, 0xe0cd90u); p.Circulo(104, 104, 11, 0xe0cd90u); p.Poli(0x0a1024u, 0, 250, 0, 188, 40, 150, 78, 190, 120, 140, 180, 196, 180, 250); p.Texto("NO MIRES", 90, 206, 16, 0xffffffu, 0.16f); p.Texto("LA HORA", 90, 228, 14, 0xc8d8ffu, 0.15f); });
            H("af_rojo", 180, 250, p => { p.Fondo(0xe8432eu); p.Circulo(90, 108, 66, 0xf7e2c0u); p.Rect(80, 44, 20, 128, 0xe8432eu); p.Circulo(90, 108, 20, 0x1c1c24u); p.Texto("BAJEN", 90, 190, 24, 0xf7e2c0u, 0.19f); p.Texto("LA VOZ", 90, 220, 18, 0xf7e2c0u, 0.18f); });
            Aviso("pared", 250, 130, 0xb8302au, "NO SE APOYEN", "EN LA PARED", "DE VERDAD");
            Aviso("nevera", 150, 110, 0x24345cu, "EL QUESO", "ES DE IAN", "NO TOCAR");
            Aviso("bano_after", 170, 90, 0x24345cu, "BAÑO:", "LA OTRA PUERTA");
            Aviso("fila_beer", 220, 100, 0x24345cu, "SIGUE: LILLO", "DESPUÉS: LILLO");
            H("tele", 256, 144, p => { p.Degrade(0x1a5a2au, 0x2f8a3cu); p.Circulo(128, 72, 30, 0x2f8a3cu); p.Aro(128, 72, 30, 2.5f, 0xe6f6e6u); p.Linea(128, 0, 128, 144, 2.5f, 0xe6f6e6u); for (int i = 0; i < 9; i++) { p.Circulo(28 + i * 47 % 210, 30 + i * 37 % 100, 5, i % 2 == 0 ? 0xf0f0f0u : 0xd83030u); } p.Rect(10, 8, 88, 18, 0x101418u); p.Texto("REPETICIÓN", 54, 12, 9, 0xffffffu, 0.15f, 0.5f, 78); });
            H("pizza", 128, 128, p => { p.Fondo(0xd9b98au); p.Circulo(64, 64, 56, 0xc8843au); p.Circulo(64, 64, 49, 0xf0c050u); for (int i = 0; i < 9; i++) { V2 d = Mate.Dir(i * 2.4f) * (14f + i % 3 * 14f); p.Circulo(64 + d.X, 64 + d.Z, 7.5f, 0xb8302au); } p.Poli(0xd9b98au, 64, 64, 128, 40, 128, 100); });
            H("caja_pizza", 128, 128, p => { p.Fondo(0xe6d2aeu); p.Circulo(64, 58, 38, 0xc02a26u); p.Circulo(64, 58, 30, 0xe6d2aeu); p.Texto("PIZZA", 64, 50, 15, 0xc02a26u, 0.19f); p.Texto("BORDES QUEMADOS", 64, 106, 8.5f, 0x7a4a24u, 0.15f, 0.5f, 110); });
            H("alfombra", 256, 180, p => { p.Fondo(0x8a2a44u); p.Marco(9, 9, 238, 162, 0xf0c070u, 5); p.Marco(20, 20, 216, 140, 0x3a5a8au, 7); for (int i = 0; i < 5; i++) for (int j = 0; j < 3; j++) { float x = 48 + i * 40, y = 50 + j * 40; p.Poli((i + j) % 2 == 0 ? 0xf0c070u : 0x5ab0a8u, x, y - 15, x + 15, y, x, y + 15, x - 15, y); p.Poli(0x8a2a44u, x, y - 7, x + 7, y, x, y + 7, x - 7, y); } p.Grano(18, 4); });
            H("ciudad", 1000, 220, p => { p.Degrade(0x070a1cu, 0x2a2244u); p.Pecas(170, 0.5f, 1.4f, 0xffffffu, 0.8f, 12); Azar a = new Azar(9); for (int k = 0; k < 3; k++) { uint c = k == 0 ? 0x171a34u : k == 1 ? 0x10132au : 0x0a0c1cu; float x = -20; float y0 = k == 0 ? 96 : k == 1 ? 128 : 170; if (k == 0) { float yy = 110; for (int i = 0; i < 26; i++) { float y2 = 60 + a.F() * 60; p.Poli(c, i * 40, 220, i * 40, yy, i * 40 + 41, y2, i * 40 + 41, 220); yy = y2; } continue; } while (x < 1000) { float w = a.Entre(24f, 62f), h = a.Entre(10f, k == 1 ? 74f : 40f); p.Rect(x, y0 - h, w, 220, c); for (float yy = y0 - h + 6; yy < 214; yy += 9) for (float xx = x + 5; xx < x + w - 6; xx += 8) if (a.Prob(k == 1 ? 0.22f : 0.10f)) p.Rect(xx, yy, 4, 5, a.Prob(0.75f) ? 0xffcf7au : 0x9ad0ffu, 0, 0.9f); x += w + a.Entre(0f, 7f); } } });
            H("calle", 1000, 220, p => { p.Degrade(0x0a1024u, 0x1c2340u); p.Pecas(90, 0.5f, 1.3f, 0xffffffu, 0.7f, 31); Azar a = new Azar(21); for (int k = 0; k < 2; k++) { uint c = k == 0 ? 0x141a30u : 0x1f2638u; float x = -30; while (x < 1000) { float w = a.Entre(70f, 130f), h = a.Entre(k == 0 ? 90f : 60f, k == 0 ? 160f : 112f), y0 = 188 - h; p.Rect(x, y0, w, h, c); p.Rect(x, y0, w, 4, PintaI.Mezcla(c, 0xffffffu, 0.12f)); for (float yy = y0 + 14; yy < 160; yy += 24) for (float xx = x + 10; xx < x + w - 14; xx += 20) p.Rect(xx, yy, 11, 15, a.Prob(0.22f) ? 0xf0bd62u : 0x0c1220u); x += w + a.Entre(k == 0 ? 0f : 10f, k == 0 ? 6f : 90f); } } p.Rect(0, 186, 1000, 34, 0x2a2c34u); p.Rect(0, 184, 1000, 4, 0x5a5a5eu); for (int i = 0; i < 5; i++) { float x = 90 + i * 205; p.Rect(x - 2, 52, 5, 136, 0x15161cu); p.Linea(x, 54, x + 26, 48, 4, 0x15161cu); for (int r = 5; r > 0; r--) p.Circulo(x + 28, 52, r * 9, 0xffb45au, 0.07f); p.Elipse(x + 28, 51, 9, 4, 0xffe2b0u); for (int r = 5; r > 0; r--) p.Elipse(x + 28, 194, r * 17, r * 3.4f, 0xffa04au, 0.10f); } });
            H("iman", 64, 64, p => { p.Fondo(0xf4f4f0u); p.Circulo(18, 18, 9, 0xe04a3au); p.Rect(34, 8, 22, 20, 0x3a8ad0u, 3); p.Rect(8, 38, 20, 18, 0xffc93au, 3); p.Circulo(46, 46, 10, 0x57a05au); });
        }

        // ---------- afuera ----------
        static void Afuera()
        {
            H("flecha_neon", 200, 90, p => { p.Fondo(0x14080au); p.Poli(0xffd23au, 14, 34, 128, 34, 128, 12, 188, 46, 128, 80, 128, 58, 14, 58); p.Texto("PASE", 72, 38, 15, 0x5a1408u, 0.2f); });
            H("bajon_neon", 260, 110, p => { p.Fondo(0x1a0a0cu); p.Marco(8, 8, 244, 94, 0xffc93au, 4, 14); p.Texto("EL BAJÓN", 130, 24, 34, 0xffe08au, 0.15f, 0.5f, 214); p.Texto("LLENA LA GUATA", 130, 74, 13, 0xff7a5au, 0.15f); });
            H("completo_neon", 260, 110, p => { p.Fondo(0x0c1226u); p.Marco(8, 8, 244, 94, 0xff8a3au, 4, 14); CompletoF(p, 76, 72, 96); p.Texto("HAY", 186, 22, 22, 0xffffffu, 0.15f); p.Texto("COMPLETOS", 186, 56, 17, 0xffc07au, 0.16f, 0.5f, 112); p.Texto("Y CORNETES", 186, 82, 10, 0x8fc0ffu, 0.15f, 0.5f, 112); });
            H("cierra_neon", 260, 110, p => { p.Fondo(0x061418u); p.Marco(8, 8, 244, 94, 0x3ae0f0u, 4, 14); BotellaF(p, 44, 98, 84, 0x3f9a4cu, 0xf3ead2u, 0xe04a3au); p.Texto("LA PROMO", 162, 24, 23, 0xc8fbffu, 0.15f, 0.5f, 150); p.Texto("CIERRA YA YA YA", 162, 64, 14, 0xff6a5au, 0.16f, 0.5f, 150); });
            H("cruz_neon", 110, 110, p => { p.Fondo(0x04140cu); p.Rect(41, 10, 28, 90, 0x4affa0u, 4); p.Rect(10, 41, 90, 28, 0x4affa0u, 4); p.Rect(48, 17, 14, 76, 0xd6ffe8u); p.Rect(17, 48, 76, 14, 0xd6ffe8u); });
            H("after_neon", 260, 110, p => { p.Fondo(0x14081eu); p.Marco(8, 8, 244, 94, 0xff5ac0u, 4, 14); p.Texto("HAY AFTER", 130, 24, 31, 0xffc0ecu, 0.15f, 0.5f, 214); p.Texto("NADIE VIVE AQUÍ", 130, 72, 13, 0x8ae6ffu, 0.15f, 0.5f, 200); });
            H("plaza_letrero", 260, 110, p => { p.Fondo(0x24402cu); p.Marco(8, 8, 244, 94, 0xe6d2a0u, 4, 10); p.Texto("LA PLAZA", 130, 22, 30, 0xf4e8c4u, 0.15f, 0.5f, 210); p.Texto("NO PASA NADA AQUÍ", 130, 72, 12, 0xb8d8a0u, 0.15f, 0.5f, 210); });
        }
    }
}
