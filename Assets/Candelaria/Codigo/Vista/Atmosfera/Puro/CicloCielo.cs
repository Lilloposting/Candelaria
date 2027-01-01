using System;

namespace Cande.Vista
{
    /// <summary>Color en sRGB (como se escribe en un hexadecimal), sin depender de Unity.</summary>
    public struct TinteAire
    {
        public float R, G, B; public TinteAire(float r, float g, float b) { R = r; G = g; B = b; }
        public static TinteAire Hex(int h) { return new TinteAire(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f); }
        public static TinteAire Mezcla(TinteAire a, TinteAire b, float t) { return new TinteAire(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t); }
        public static TinteAire operator *(TinteAire a, float k) { return new TinteAire(a.R * k, a.G * k, a.B * k); }
        static float L(float c) { return c <= 0.04045f ? c / 12.92f : (float)Math.Pow((c + 0.055f) / 1.055f, 2.4f); }
        public TinteAire Lineal { get { return new TinteAire(L(R), L(G), L(B)); } }
    }

    /// <summary>Todo lo que define cómo se ve una hora del día. Colores en sRGB.</summary>
    public struct Luminosidad
    {
        public TinteAire Cenit, Medio, Horizonte, LadoSol, Neblina, Luz, AmbArriba, AmbMedio, AmbAbajo, NubeLuz, NubeSombra, CerroLejos, CerroCerca;
        public float Densidad, FuerzaLuz, Estrellas, Resplandor, FuerzaSol, FuerzaLuna, Nubes, Nieve, Exposicion, Contraste, Saturacion, Resplandece, Vineta, Noche, Focos;
        static float M(float a, float b, float t) { return a + (b - a) * t; }
        public static Luminosidad Mezcla(in Luminosidad a, in Luminosidad b, float t)
        {
            Luminosidad r = new Luminosidad(); r.Cenit = TinteAire.Mezcla(a.Cenit, b.Cenit, t); r.Medio = TinteAire.Mezcla(a.Medio, b.Medio, t); r.Horizonte = TinteAire.Mezcla(a.Horizonte, b.Horizonte, t); r.LadoSol = TinteAire.Mezcla(a.LadoSol, b.LadoSol, t); r.Neblina = TinteAire.Mezcla(a.Neblina, b.Neblina, t); r.Luz = TinteAire.Mezcla(a.Luz, b.Luz, t);
            r.AmbArriba = TinteAire.Mezcla(a.AmbArriba, b.AmbArriba, t); r.AmbMedio = TinteAire.Mezcla(a.AmbMedio, b.AmbMedio, t); r.AmbAbajo = TinteAire.Mezcla(a.AmbAbajo, b.AmbAbajo, t); r.NubeLuz = TinteAire.Mezcla(a.NubeLuz, b.NubeLuz, t); r.NubeSombra = TinteAire.Mezcla(a.NubeSombra, b.NubeSombra, t); r.CerroLejos = TinteAire.Mezcla(a.CerroLejos, b.CerroLejos, t); r.CerroCerca = TinteAire.Mezcla(a.CerroCerca, b.CerroCerca, t);
            r.Densidad = M(a.Densidad, b.Densidad, t); r.FuerzaLuz = M(a.FuerzaLuz, b.FuerzaLuz, t); r.Estrellas = M(a.Estrellas, b.Estrellas, t); r.Resplandor = M(a.Resplandor, b.Resplandor, t); r.FuerzaSol = M(a.FuerzaSol, b.FuerzaSol, t); r.FuerzaLuna = M(a.FuerzaLuna, b.FuerzaLuna, t); r.Nubes = M(a.Nubes, b.Nubes, t); r.Nieve = M(a.Nieve, b.Nieve, t);
            r.Exposicion = M(a.Exposicion, b.Exposicion, t); r.Contraste = M(a.Contraste, b.Contraste, t); r.Saturacion = M(a.Saturacion, b.Saturacion, t); r.Resplandece = M(a.Resplandece, b.Resplandece, t); r.Vineta = M(a.Vineta, b.Vineta, t); r.Noche = M(a.Noche, b.Noche, t); r.Focos = M(a.Focos, b.Focos, t); return r;
        }
    }

    /// <summary>
    /// El reloj del cielo: de la noche cerrada de las 4:07 al sol duro de las 7 y algo. El este es +X, por donde está la cordillera.
    /// C# puro para poder dibujarlo y probarlo sin Unity.
    /// </summary>
    public static class CicloCielo
    {
        static readonly float[] horas; static readonly Luminosidad[] claves;
        static TinteAire H(int h) { return TinteAire.Hex(h); }
        static CicloCielo()
        {
            Luminosidad noche = new Luminosidad
            {
                Cenit = H(0x03020f), Medio = H(0x070818), Horizonte = H(0x12131f), LadoSol = H(0x12131f), Neblina = H(0x0c0d15), Luz = H(0x86a4e0), AmbArriba = H(0x27304f), AmbMedio = H(0x1c2238), AmbAbajo = H(0x15131a), NubeLuz = H(0x1b1c2b), NubeSombra = H(0x08080f), CerroLejos = H(0x0b0c18), CerroCerca = H(0x05060c),
                Densidad = 0.0052f, FuerzaLuz = 0.17f, Estrellas = 1f, Resplandor = 1f, FuerzaLuna = 1f, Nubes = 0.42f, Nieve = 0.10f, Exposicion = 0.34f, Contraste = 5f, Saturacion = 12f, Resplandece = 0.85f, Vineta = 0.27f, Noche = 1f, Focos = 1f
            };
            Luminosidad azul = noche; azul.Cenit = H(0x0a1330); azul.Medio = H(0x17274f); azul.Horizonte = H(0x3a4a72); azul.LadoSol = H(0x8a6a7c); azul.Neblina = H(0x222c45); azul.Luz = H(0x8aa6dc); azul.AmbArriba = H(0x3a4a78); azul.AmbMedio = H(0x2c3654); azul.AmbAbajo = H(0x1d1d28); azul.NubeLuz = H(0x4a4f70); azul.NubeSombra = H(0x1b2340); azul.CerroLejos = H(0x232f52); azul.CerroCerca = H(0x121a30); azul.Estrellas = 0.45f; azul.Resplandor = 0.7f; azul.Densidad = 0.0050f; azul.Nieve = 0.25f; azul.Resplandece = 0.75f; azul.Noche = 0.85f; azul.Vineta = 0.25f; azul.FuerzaLuz = 0.18f; azul.FuerzaLuna = 0.7f;
            Luminosidad alba = azul; alba.Cenit = H(0x2b4a86); alba.Medio = H(0x6d86b8); alba.Horizonte = H(0xd9a59a); alba.LadoSol = H(0xff9a55); alba.Neblina = H(0x8f8ea6); alba.Luz = H(0xffb98a); alba.AmbArriba = H(0x6276a6); alba.AmbMedio = H(0x6f6a86); alba.AmbAbajo = H(0x3a3440); alba.NubeLuz = H(0xffb7a0); alba.NubeSombra = H(0x6a6890); alba.CerroLejos = H(0x6e6f9a); alba.CerroCerca = H(0x33405e); alba.Estrellas = 0.05f; alba.Resplandor = 0.15f; alba.Densidad = 0.0034f; alba.Nieve = 0.7f; alba.FuerzaLuz = 0.12f; alba.FuerzaLuna = 0.15f; alba.Resplandece = 0.5f; alba.Noche = 0.35f; alba.Focos = 0.55f; alba.Vineta = 0.2f; alba.Exposicion = 0f; alba.Contraste = 10f; alba.Saturacion = 14f; alba.Nubes = 0.45f;
            Luminosidad sale = alba; sale.Cenit = H(0x3f78c4); sale.Medio = H(0x8fb6e4); sale.Horizonte = H(0xffcf9e); sale.LadoSol = H(0xffb05c); sale.Neblina = H(0xc3b6b4); sale.Luz = H(0xffbf78); sale.AmbArriba = H(0x7494c8); sale.AmbMedio = H(0x7f86a0); sale.AmbAbajo = H(0x4a4446); sale.NubeLuz = H(0xffe0b8); sale.NubeSombra = H(0x9b9fc0); sale.CerroLejos = H(0x8b98c0); sale.CerroCerca = H(0x4a6076); sale.Estrellas = 0f; sale.Resplandor = 0f; sale.FuerzaLuna = 0f; sale.FuerzaSol = 1f; sale.FuerzaLuz = 1.35f; sale.Densidad = 0.0022f; sale.Noche = 0f; sale.Focos = 0f; sale.Resplandece = 0.4f; sale.Vineta = 0.17f; sale.Nieve = 1f; sale.Contraste = 14f;
            Luminosidad dia = sale; dia.Cenit = H(0x3f86dc); dia.Medio = H(0x84b8f4); dia.Horizonte = H(0xc6def8); dia.LadoSol = H(0xf6ead0); dia.Neblina = H(0xb4cdec); dia.Luz = H(0xfff0d2); dia.AmbArriba = H(0x6f97d2); dia.AmbMedio = H(0x7489b4); dia.AmbAbajo = H(0x46505f); dia.NubeLuz = H(0xffffff); dia.NubeSombra = H(0xb9cdea); dia.CerroLejos = H(0x9db8dc); dia.CerroCerca = H(0x5f8298); dia.FuerzaLuz = 1.9f; dia.Densidad = 0.0016f; dia.Resplandece = 0.22f; dia.Contraste = 16f; dia.Saturacion = 16f; dia.Nubes = 0.5f; dia.Vineta = 0.14f;
            horas = new[] { 0f, 5.35f, 6.05f, 6.62f, 7.02f, 7.45f }; claves = new[] { noche, noche, azul, alba, sale, dia };
        }
        public static Luminosidad En(float hora)
        {
            if (hora <= horas[0]) return claves[0]; for (int i = 1; i < horas.Length; i++) if (hora < horas[i]) { float t = (hora - horas[i - 1]) / (horas[i] - horas[i - 1]); return Luminosidad.Mezcla(claves[i - 1], claves[i], t * t * (3f - 2f * t)); }
            return claves[claves.Length - 1];
        }
        /// <summary>Hacia dónde está el sol. Sale por el este con algo de norte.</summary>
        public static V3 Sol(float hora) { float alt = Math.Min(62f, (hora - 6.9f) * 42f) * Mate.PI / 180f, rum = (80f - (hora - 7f) * 18f) * Mate.PI / 180f; return new V3(Mate.Sen(rum) * Mate.Cos(alt), Mate.Sen(alt), Mate.Cos(rum) * Mate.Cos(alt)); }
        /// <summary>La luna va bajando al norponiente toda la noche.</summary>
        public static V3 Luna(float hora) { float alt = (46f - (hora - 4f) * 7f) * Mate.PI / 180f, rum = (318f - (hora - 4f) * 9f) * Mate.PI / 180f; return new V3(Mate.Sen(rum) * Mate.Cos(alt), Mate.Sen(alt), Mate.Cos(rum) * Mate.Cos(alt)); }
        /// <summary>De dónde viene la luz principal y qué tan fuerte. Hay una sola: es la luna, se apaga, y vuelve siendo sol. Nunca baja de 15 grados, para que las sombras sirvan.</summary>
        public static V3 DeDonde(float hora, out float quien)
        {
            const float cambio = 6.62f; bool sol = hora >= cambio; quien = Mate.Uno(Math.Abs(hora - cambio) / 0.22f); V3 d = sol ? Sol(hora) : Luna(hora); float min = Mate.Sen(15f * Mate.PI / 180f); if (d.Y < min) { V2 h = d.XZ.Normal * Mate.Cos(15f * Mate.PI / 180f); d = new V3(h.X, min, h.Z); } return d.Normal;
        }
    }

    /// <summary>La hora más el clima, ya resuelto en los números finales que se le pasan a la escena. Colores en sRGB.</summary>
    public struct Clima
    {
        public Luminosidad L; public TinteAire Bruma, Arriba, Medio, Abajo, ColorLuz; public V3 DeDonde, Sol, Luna; public float Densidad, FuerzaLuz, Sombra, Tapado, LuzPueblo, Reflejo, FuerzaLuna, FuerzaSol, Estrellas, Resplandor, Nubes, Relampago, Via;
        static float M(float a, float b, float t) { return a + (b - a) * t; }
        static TinteAire Mas(TinteAire a, TinteAire b, float k) { return new TinteAire(a.R + b.R * k, a.G + b.G * k, a.B + b.B * k); }
        /// <summary>llueve, niebla, corte y relampago van de 0 a 1.</summary>
        public static Clima En(float hora, float llueve, float niebla, float corte, float relampago)
        {
            Clima c = new Clima(); Luminosidad l = c.L = CicloCielo.En(hora); float sinSol = 1f - 0.72f * llueve - 0.35f * niebla * (1f - llueve); TinteAire rayo = new TinteAire(0.35f, 0.40f, 0.60f); c.Relampago = relampago; c.Tapado = Mate.Uno(niebla * 0.72f + llueve * 0.30f); c.LuzPueblo = l.Focos * (1f - corte);
            c.Bruma = Mas(TinteAire.Mezcla(l.Neblina, TinteAire.Mezcla(l.Horizonte, l.AmbArriba, 0.45f + 0.4f * niebla), Mate.Uno(niebla * 0.9f + llueve * 0.2f)), rayo, relampago * 0.35f);
            float amb = 1f - 0.14f * llueve + 0.10f * corte * l.Noche; c.Arriba = Mas(l.AmbArriba * amb, rayo, relampago); c.Medio = Mas(l.AmbMedio * amb, rayo, relampago * 0.7f); c.Abajo = Mas(l.AmbAbajo * amb, rayo, relampago * 0.3f); c.Reflejo = M(0.55f, 0.06f, l.Noche);
            c.Densidad = l.Densidad * (1f + llueve * 1.1f) + niebla * M(0.017f, 0.034f, l.Noche); float quien; c.DeDonde = CicloCielo.DeDonde(hora, out quien); c.ColorLuz = TinteAire.Mezcla(l.Luz, new TinteAire(0.75f, 0.82f, 1f), relampago); c.FuerzaLuz = l.FuerzaLuz * quien * Math.Max(0.12f, sinSol) + relampago * 1.1f; c.Sombra = M(0.95f, 0.8f, l.Noche) * (1f - 0.4f * niebla);
            c.Sol = CicloCielo.Sol(hora); c.Luna = CicloCielo.Luna(hora); c.FuerzaLuna = l.FuerzaLuna * (1f - 0.75f * llueve); c.FuerzaSol = l.FuerzaSol * Math.Max(0.05f, sinSol); c.Estrellas = l.Estrellas * (1f - 0.92f * llueve) * (1f - 0.9f * niebla) * (1f + 0.5f * corte); c.Resplandor = l.Resplandor * (1f - 0.6f * corte); c.Nubes = M(l.Nubes, 0.95f, llueve);
            // la vía láctea es lo primero que se pierde: con un poco de luz, niebla o lluvia ya no está; con el corte de luz se ve mejor que nunca
            float e = Mate.Uno(l.Estrellas); c.Via = e * e * (1f - 0.97f * llueve) * (1f - 0.95f * niebla) * (1f + 0.7f * corte); return c;
        }
    }

    /// <summary>Una estrella fugaz: cruza de Desde a Hasta mientras Avance va de 0 a 1. Brillo 0 = no hay ninguna.</summary>
    public struct Fugaz { public V3 Desde, Hasta; public float Avance, Brillo, Dura; public bool Grande; }

    /// <summary>
    /// La vía láctea y las estrellas fugaces. Las fugaces salen solo de los segundos de noche y la semilla de la sala: todos los clientes ven la misma al mismo tiempo sin mandar nada por la red.
    /// Nunca en el primer minuto de la noche ni con el cielo claro, la niebla o la lluvia. C# puro.
    /// </summary>
    public static class CieloNocturno
    {
        /// <summary>Polo de la vía láctea (la banda queda a 90 grados: cruza el cielo al sur, de este a oeste) y su centro, la parte gorda y tibia: bajita al sureste, encima de la cordillera.</summary>
        public static readonly V3 ViaPolo, ViaCentro;
        /// <summary>Cada cuántos segundos hay chance de una, desde cuándo y qué chance.</summary>
        public const float Ventana = 34f, Primera = 65f, Chance = 0.72f;
        static CieloNocturno()
        {
            ViaPolo = Hacia(20f, 50f); V3 arriba = new V3(0f, 1f, 0f), cruce = new V3(ViaPolo.Z, 0f, -ViaPolo.X).Normal, cima = (arriba - ViaPolo * ViaPolo.Y).Normal; float a = 22f * Mate.PI / 180f; ViaCentro = (cruce * Mate.Cos(a) + cima * Mate.Sen(a)).Normal;
        }
        /// <summary>Dirección con rumbo (0 norte, 90 este) y altura sobre el horizonte, en grados.</summary>
        public static V3 Hacia(float rumbo, float alto) { float r = rumbo * Mate.PI / 180f, h = alto * Mate.PI / 180f; return new V3(Mate.Sen(r) * Mate.Cos(h), Mate.Sen(h), Mate.Cos(r) * Mate.Cos(h)); }
        static float Azar(int k, int semilla, int i) { uint h = (uint)k * 73856093u ^ (uint)semilla * 19349663u ^ (uint)(i + 1) * 83492791u; h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; h *= 0x27d4eb2du; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; }
        /// <summary>Altura en grados de una dirección.</summary>
        public static float Altura(V3 d) { return (float)Math.Asin(Mate.Limitar(d.Y, -1f, 1f)) * 180f / Mate.PI; }
        /// <summary>La fugaz que hay a los segundos de noche que van (o Brillo 0). visible es Clima.Estrellas: con el cielo claro, niebla o lluvia no sale ninguna.</summary>
        public static Fugaz En(float segundos, int semilla, float visible)
        {
            Fugaz f = new Fugaz(); if (segundos < Primera || visible < 0.3f) return f; int k = (int)(segundos / Ventana); if (Azar(k, semilla, 0) > Chance) return f;
            bool grande = Azar(k, semilla, 1) < 0.12f; float dura = (0.55f + 0.5f * Azar(k, semilla, 2)) * (grande ? 1.7f : 1f), parte = k * Ventana + 4f + Azar(k, semilla, 3) * (Ventana - dura - 8f);   // entre una y otra pasan por lo menos 8 s
            if (parte < Primera) return f; float a = (segundos - parte) / dura; if (a < 0f || a > 1f) return f;
            // parte entre 20 y 52 grados y cae en diagonal; nunca se mete bajo el horizonte
            float alto = 20f + 32f * Azar(k, semilla, 5), giro = (Azar(k, semilla, 6) * 2f - 1f) * 65f * Mate.PI / 180f, largo = (9f + 13f * Azar(k, semilla, 7)) * (grande ? 1.5f : 1f); largo = Math.Min(largo, (alto - 9f) / Math.Max(0.4f, Mate.Cos(giro)));
            V3 desde = Hacia(Azar(k, semilla, 4) * 360f, alto), lado = new V3(desde.Z, 0f, -desde.X).Normal, sube = LoteQuads.Cruz(desde, lado), va = lado * Mate.Sen(giro) - sube * Mate.Cos(giro); float l = largo * Mate.PI / 180f;
            f.Desde = desde; f.Hasta = (desde * Mate.Cos(l) + va * Mate.Sen(l)).Normal; f.Avance = a; f.Dura = dura; f.Grande = grande; f.Brillo = (grande ? 2.4f : 0.9f + 0.7f * Azar(k, semilla, 8)) * Mate.Suave((visible - 0.3f) / 0.3f); return f;
        }
    }

    /// <summary>Texturas del cielo hechas por código: nubes que calzan en los bordes y el perfil de la cordillera.</summary>
    public static class TexturasCielo
    {
        static float Azar(int x, int y, int s) { uint h = (uint)(x * 374761393 + y * 668265263 + s * 1274126177); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777215f; }
        /// <summary>Ruido suave que se repite cada px por py celdas.</summary>
        static float RuidoSinte(float x, float y, int per, int s, int py = 0)
        {
            if (py == 0) py = per; int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); float fx = x - ix, fy = y - iy; fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy); int x0 = ((ix % per) + per) % per, y0 = ((iy % py) + py) % py, x1 = (x0 + 1) % per, y1 = (y0 + 1) % py;
            float a = Azar(x0, y0, s), b = Azar(x1, y0, s), c = Azar(x0, y1, s), d = Azar(x1, y1, s); return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
        }
        /// <summary>RGBA de lado x lado: R nube gruesa, G detalle, B jirones, A opaco. Se repite sin costura.</summary>
        public static byte[] Nubes(int lado)
        {
            byte[] o = new byte[lado * lado * 4];
            for (int y = 0; y < lado; y++) for (int x = 0; x < lado; x++)
                {
                    float u = x / (float)lado, v = y / (float)lado, a = 0f, b = 0f, am = 0.55f; int p = 4; for (int k = 0; k < 4; k++) { a += RuidoSinte(u * p, v * p, p, k) * am; am *= 0.5f; p *= 2; } am = 0.55f; p = 16; for (int k = 0; k < 3; k++) { b += RuidoSinte(u * p, v * p, p, 20 + k) * am; am *= 0.5f; p *= 2; }
                    float c = RuidoSinte(u * 4f + b * 0.6f, v * 24f, 4, 40, 24) * 0.6f + RuidoSinte(u * 8f, v * 48f, 8, 41, 48) * 0.4f; int i = (y * lado + x) * 4; o[i] = B(a / 1.03f); o[i + 1] = B(b / 0.96f); o[i + 2] = B(c); o[i + 3] = 255;
                }
            return o;
        }
        static byte B(float v) { return (byte)(Mate.Uno(v) * 255f + 0.5f); }
        /// <summary>Hasta qué pendiente (alto / distancia) llega la textura de cerros.</summary>
        public const float AltoCerros = 0.20f;
        /// <summary>
        /// Panorama de 360 grados de la cordillera y los cerros, hecho recorriendo un terreno de triángulos grandes desde el pueblo hacia afuera.
        /// RGBA: R luz de la cara, G nieve, B qué tan lejos está, A borde (0.5 es la silueta). u = 0 es el norte y crece al este; v = 0 es el horizonte.
        /// </summary>
        public static byte[] Cerros(int ancho, int alto)
        {
            const int G = 128; const float caja = 9.6f, celda = caja * 2f / G; float[] h = new float[(G + 1) * (G + 1)];
            for (int j = 0; j <= G; j++) for (int i = 0; i <= G; i++)
                {
                    float x = -caja + (i + 0.42f * (Azar(i, j, 31) - 0.5f)) * celda, z = -caja + (j + 0.42f * (Azar(i, j, 32) - 0.5f)) * celda, r = (float)Math.Sqrt(x * x + z * z), este = 0.5f + 0.5f * (x * 0.985f + z * 0.17f) / Math.Max(0.01f, r), n = 0f, am = 0.55f, f = 0.42f;
                    for (int k = 0; k < 4; k++) { float q = 1f - Math.Abs(RuidoSinte(x * f + 50f, z * f + 50f, 4096, 60 + k) * 2f - 1f); n += q * q * am; am *= 0.48f; f *= 2.05f; }
                    float lejos = Mate.Suave((r - 3.0f) / 2.2f) * Mate.Suave((9.6f - r) / 2.2f), poder = 0.10f + 0.90f * (float)Math.Pow(este, 1.35), cerca = Mate.Suave((r - 1.25f) / 0.5f) * Mate.Suave((3.0f - r) / 0.8f);
                    float cima = Math.Max(0f, (n - 0.16f) * 2.3f * lejos * poder), tope = 0.158f * Math.Max(1f, r); h[j * (G + 1) + i] = tope * (float)Math.Tanh(cima / tope) + cerca * (1f - 0.62f * este) * (0.02f + 0.20f * RuidoSinte(x * 0.9f + 20f, z * 0.9f + 20f, 4096, 90) * (0.65f + 0.35f * RuidoSinte(x * 2.6f + 20f, z * 2.6f + 20f, 4096, 91)));
                }
            byte[] o = new byte[ancho * alto * 4]; float[] rl = new float[alto], rn = new float[alto], rd = new float[alto]; V3 luz = new V3(-0.15f, 0.62f, 0.77f).Normal;
            for (int c = 0; c < ancho; c++)
            {
                float an = c * Mate.DosPI / ancho, sx = Mate.Sen(an), cz = Mate.Cos(an), max = 0f; int fila = 0; for (int y = 0; y < alto; y++) { rl[y] = 0.4f; rn[y] = 0f; rd[y] = 1f; }
                for (float r = 1.2f; r < 9.3f; r += 0.018f + r * 0.0022f)
                {
                    float gx = (sx * r + caja) / celda, gz = (cz * r + caja) / celda; int i = Mate.Limitar((int)gx, 0, G - 1), j = Mate.Limitar((int)gz, 0, G - 1); float fx = gx - i, fz = gz - j, a = h[j * (G + 1) + i], b = h[j * (G + 1) + i + 1], d = h[(j + 1) * (G + 1) + i], e = h[(j + 1) * (G + 1) + i + 1], dx, dz, al;
                    if (((i + j) & 1) == 0) { if (fx > fz) { dx = b - a; dz = e - b; al = a + dx * fx + dz * fz; } else { dx = e - d; dz = d - a; al = a + dx * fx + dz * fz; } } else { if (fx + fz < 1f) { dx = b - a; dz = d - a; al = a + dx * fx + dz * fz; } else { dx = e - d; dz = e - b; al = e - dx * (1f - fx) - dz * (1f - fz); } }
                    float pend = al / r; if (pend <= max) continue; V3 no = new V3(-dx / celda, 1f, -dz / celda).Normal; float lu = Mate.Uno(0.18f + 0.95f * Math.Max(0f, no.X * luz.X + no.Y * luz.Y + no.Z * luz.Z)), ni = Mate.Uno((al - 0.42f - 0.30f * (1f - no.Y)) / 0.08f) * Mate.Uno((r - 3f) / 0.6f);
                    int hasta = Math.Min(alto - 1, (int)(pend / AltoCerros * alto)); for (; fila <= hasta; fila++) { rl[fila] = lu; rn[fila] = ni; rd[fila] = Mate.Uno((r - 1.2f) / 7f); } max = pend;
                }
                for (int y = 0; y < alto; y++) { int k = (y * ancho + c) * 4, q = Math.Max(0, Math.Min(y, fila - 1)); float pe = (y + 0.5f) / alto * AltoCerros; o[k] = B(rl[q]); o[k + 1] = B(rn[q]); o[k + 2] = B(rd[q]); o[k + 3] = B(0.5f + (max - pe) / AltoCerros * alto / 16f); }
            }
            return o;
        }
    }
}
