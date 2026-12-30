using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Herramientas para armar fachadas. Se trabaja en un plano: X a lo largo del muro, Y arriba, el muro en z = 0 mirando a +Z.</summary>
    public sealed partial class Taller
    {
        public Malla C, D, L; public Marco Base; public int Zona; public Azar Az; public readonly Constructor K; public CeldaC Celda;
        public Taller(Constructor k) { K = k; }

        // canales de luz animados (sobre las 16 zonas eléctricas)
        public const int CanalNeon = 16, CanalVerdeA = 17, CanalAmarilloA = 18, CanalRojoA = 19, CanalVerdeB = 20, CanalAmarilloB = 21, CanalRojoB = 22, CanalCruz = 23, CanalFuego = 24, CanalTitila = 25;
        public static readonly uint Vidrio = Tinta.H(0x1a2432), Calida = Tinta.H(0xe9b768), Fria = Tinta.H(0x9fc3e6), Blanco = Tinta.H(0xf1efe8), Fierro = Tinta.H(0x23272e), Crema = Tinta.H(0xe9dfc6), Negro = Tinta.H(0x15171b), Rojo = Tinta.H(0xb93a3f), Amarillo = Tinta.H(0xe8b93c), Metal = Tinta.H(0x9aa1a8), Tronco = Tinta.H(0x6b4a33), MaderaP = Tinta.H(0xa8733f);

        /// <summary>Empieza un objeto en p con rumbo rot: todo lo que sigue va a la celda de p.</summary>
        public Taller En(V2 p, float rot, float y = 0f) { Celda = K.En(p); C = Celda[Nivel.Cuerpo]; D = Celda[Nivel.Detalle]; L = Celda[Nivel.Lejos]; Zona = K.ZonaLuz(p); Azar_(p); return Usar(new Marco(p.Con(y), rot)); }
        void Azar_(V2 p) { Az = new Azar((int)(p.X * 73.1f) * 31 + (int)(p.Z * 57.7f)); }
        public Taller Usar(Marco m) { Base = m; C.M = D.M = L.M = m; return this; }
        void Fija(Marco m) { C.M = D.M = L.M = m; }
        /// <summary>Pasa a trabajar sobre una cara de una caja centrada de ancho w y fondo d. 0 frente, 1 derecha, 2 atrás, 3 izquierda. Devuelve el largo de esa cara.</summary>
        public float Cara(int lado, float w, float d, float cx = 0f, float cz = 0f)
        {
            switch (lado) { case 0: Fija(Base.Hijo(cx, 0, cz + d * 0.5f, 0f)); return w; case 1: Fija(Base.Hijo(cx + w * 0.5f, 0, cz, Mate.PI * 0.5f)); return d; case 2: Fija(Base.Hijo(cx, 0, cz - d * 0.5f, Mate.PI)); return w; default: Fija(Base.Hijo(cx - w * 0.5f, 0, cz, -Mate.PI * 0.5f)); return d; }
        }
        public void Fin() { Fija(Base); }

        /// <summary>Vidrio que quizá está prendido.</summary>
        public Pinta Luz(float prob, float fuerza = 0.75f)
        {
            if (!Az.Prob(prob)) return VidrioOscuro;
            uint c = Az.Prob(0.86f) ? Tinta.Mezcla(Calida, Tinta.H(0xffd9a0), Az.F()) : Fria; return Pinta.De(c, Capas.Vidrio).Emite(fuerza * Az.Entre(0.55f, 1f), Zona, Az.Entre(0.15f, 0.55f));
        }
        public static Pinta VidrioOscuro { get { return Pinta.De(Vidrio, Capas.Vidrio); } }

        /// <summary>Marco plano de cuatro tablas alrededor de un hueco.</summary>
        public void Borde(Malla m, float x, float y, float w, float h, float g, float z, Pinta q)
        {
            float a = w * 0.5f; m.Panel(x, y - g, z, w + g * 2, g, q); m.Panel(x, y + h, z, w + g * 2, g, q); m.Panel(x - a - g * 0.5f, y, z, g, h, q); m.Panel(x + a + g * 0.5f, y, z, g, h, q);
        }
        /// <summary>Ventana con vidrio, marco, palillos y alféizar. y = borde inferior.</summary>
        public void Ventana(float x, float y, float w, float h, Pinta vidrio, Pinta marco, int palillos = 1, bool alfeizar = true)
        {
            C.Panel(x, y, 0.025f, w, h, vidrio); Borde(D, x, y, w, h, 0.11f, 0.055f, marco);
            if (palillos > 0) { D.Panel(x, y, 0.045f, 0.06f, h, marco); if (palillos > 1) D.Panel(x, y + h * 0.5f, 0.045f, w, 0.06f, marco); }
            if (alfeizar) D.Caja(x, y - 0.20f, 0.09f, w + 0.34f, 0.10f, 0.18f, marco, Lados.Frente | Lados.Arriba | Lados.Izq | Lados.Der | Lados.Abajo);
        }
        public void Puerta(float x, float w, float h, Pinta hoja, Pinta marco, bool conVidrio = true)
        {
            C.Panel(x, 0.02f, 0.115f, w, h, hoja); D.Panel(x - w * 0.5f - 0.06f, 0, 0.14f, 0.12f, h + 0.12f, marco); D.Panel(x + w * 0.5f + 0.06f, 0, 0.14f, 0.12f, h + 0.12f, marco); D.Panel(x, h, 0.14f, w, 0.12f, marco);
            if (conVidrio) D.Panel(x, h * 0.45f, 0.13f, w * 0.62f, h * 0.42f, VidrioOscuro); D.Caja(x - w * 0.36f, h * 0.42f, 0.17f, 0.05f, 0.16f, 0.08f, Pinta.De(Amarillo), Lados.SinPiso); D.Caja(x, 0f, 0.35f, w + 0.5f, 0.12f, 0.7f, Pinta.De(Tinta.H(0xa9a49b), Capas.Hormigon));
        }
        /// <summary>Toldo inclinado a rayas con faldón.</summary>
        public void Toldo(float x, float y, float w, float sale, float baja, uint a, uint b)
        {
            int n = Math.Max(3, (int)(w / 0.42f)); float p = w / n; for (int i = 0; i < n; i++)
            {
                float x1 = x + w * 0.5f - i * p, x0 = x1 - p; Pinta q = Pinta.De((i & 1) == 0 ? a : b); V3 a0 = new V3(x1, y - baja, sale), a1 = new V3(x1, y, 0.02f), b1 = new V3(x0, y, 0.02f), b0 = new V3(x0, y - baja, sale); C.Cara(a0, a1, b1, b0, q); C.Cara(b0, b1, a1, a0, q.Por(0.55f));
                D.Cara(new V3(x1, y - baja - 0.24f, sale + 0.01f), a0, b0, new V3(x0, y - baja - 0.24f, sale + 0.01f), q.Por(0.92f)); D.Cara(new V3(x0, y - baja - 0.24f, sale), b0, a0, new V3(x1, y - baja - 0.24f, sale), q.Por(0.5f));
            }
            Pinta lado = Pinta.De(a).Por(0.8f); D.Tri(new V3(x + w * 0.5f, y - baja, sale), new V3(x + w * 0.5f, y - baja, 0f), new V3(x + w * 0.5f, y, 0f), lado); D.Tri(new V3(x - w * 0.5f, y - baja, 0f), new V3(x - w * 0.5f, y - baja, sale), new V3(x - w * 0.5f, y, 0f), lado);
        }
        /// <summary>Cajón de letrero con texto. Prendido = se ilumina de noche.</summary>
        public void Letrero(string t, float x, float y, float w, float h, uint fondo, uint letra, bool prendido, float sale = 0.16f, float grosor = 0.17f)
        {
            Pinta q = Pinta.De(fondo), l = Pinta.De(letra); if (prendido) { q = q.Emite(0.16f, Zona, 0.12f); l = l.Emite(0.95f, Zona, 0.12f); }
            C.Caja(x, y, sale * 0.5f, w, h, sale, q, Lados.Todos & ~Lados.Atras); Letras.Texto(C, t, x, y + h * 0.24f, sale + 0.012f, h * 0.54f, grosor, l, 0f, 0f, w * 0.90f);
            if (prendido) K.Focos.Add(new FocoC { Pos = C.M.P(new V3(x, y, 1.6f)), Color = Tinta.Mezcla(letra, fondo, 0.4f), Radio = 7f, Fuerza = 0.38f, Zona = Zona });
        }
        /// <summary>Tubos de neón: letras corpóreas encendidas sobre soporte oscuro.</summary>
        public void Neon(string t, float x, float y, float alto, uint color, float maxAncho, int canal = -1, float z = 0.14f, float incl = 0f, float fuerza = 1f, float grosor = 0.12f)
        {
            Pinta q = Pinta.De(color).Emite(fuerza, canal >= 0 ? canal : Zona, 0.10f); Letras.Texto(C, t, x, y, z, alto, grosor, q, 0.05f, incl, maxAncho); K.Focos.Add(new FocoC { Pos = C.M.P(new V3(x, y, 2.2f)), Color = color, Radio = 5f + alto * 4f, Fuerza = 0.5f, Zona = Zona });
        }
        /// <summary>Tira horizontal que sobresale: zócalos, cornisas, cinturas.</summary>
        public void Tira(Malla m, float x, float y, float w, float h, float sale, Pinta q) { m.Caja(x, y, sale * 0.5f, w, h, sale, q, Lados.Frente | Lados.Arriba | Lados.Abajo | Lados.Izq | Lados.Der); }
        /// <summary>Baranda de barras verticales entre dos puntos locales.</summary>
        public void Baranda(Malla m, V3 a, V3 b, float alto, float paso, Pinta q, float g = 0.035f)
        {
            float l = V3.Dist(a, b); int n = Math.Max(1, (int)(l / paso)); m.Viga(a + new V3(0, alto, 0), b + new V3(0, alto, 0), g * 1.5f, g * 1.5f, q); m.Viga(a + new V3(0, 0.10f, 0), b + new V3(0, 0.10f, 0), g, g, q); for (int i = 0; i <= n; i++) { V3 p = V3.Mezcla(a, b, i / (float)n); bool pilar = i == 0 || i == n; Palo(m, p + new V3(0, pilar ? 0 : 0.10f, 0), alto - (pilar ? 0 : 0.10f), pilar ? g * 1.6f : g, q); }
        }
        /// <summary>Palo vertical de cuatro caras, sin tapas.</summary>
        public static void Palo(Malla m, V3 p, float alto, float g, Pinta q) { m.Caja(p.X, p.Y, p.Z, g, alto, g, q, Lados.Muros); }
        /// <summary>Escalera de incendio en zigzag pegada al muro.</summary>
        public void EscaleraFuego(float x, float primer, float piso, int pisos, float w, uint color)
        {
            Pinta q = Pinta.De(color); float sale = 1.25f;
            for (int i = 0; i < pisos; i++)
            {
                float y = primer + i * piso; C.Caja(x, y, sale * 0.5f, w, 0.10f, sale, q, Lados.Todos & ~Lados.Atras); D.Caja(x, y - 0.12f, sale - 0.04f, w, 0.12f, 0.08f, q, Lados.Todos);
                Baranda(D, new V3(x - w * 0.5f, y + 0.1f, sale - 0.04f), new V3(x + w * 0.5f, y + 0.1f, sale - 0.04f), 0.95f, 0.20f, q); Baranda(D, new V3(x - w * 0.5f, y + 0.1f, 0.04f), new V3(x - w * 0.5f, y + 0.1f, sale - 0.04f), 0.95f, 0.24f, q); Baranda(D, new V3(x + w * 0.5f, y + 0.1f, 0.04f), new V3(x + w * 0.5f, y + 0.1f, sale - 0.04f), 0.95f, 0.24f, q);
                D.Viga(new V3(x - w * 0.46f, y, sale), new V3(x - w * 0.46f, y - 0.9f, 0f), 0.06f, 0.06f, q); D.Viga(new V3(x + w * 0.46f, y, sale), new V3(x + w * 0.46f, y - 0.9f, 0f), 0.06f, 0.06f, q);
                if (i < pisos - 1) { float s = (i & 1) == 0 ? 1f : -1f, x0 = x - s * w * 0.38f, x1 = x + s * w * 0.30f; int np = 9; C.Viga(new V3(x0, y + 0.1f, 0.42f), new V3(x1, y + piso, 0.42f), 0.05f, 0.16f, q); C.Viga(new V3(x0, y + 0.1f, 0.95f), new V3(x1, y + piso, 0.95f), 0.05f, 0.16f, q); for (int k = 1; k < np; k++) { float t = k / (float)np; D.Caja(Mate.Mezcla(x0, x1, t), y + 0.1f + (piso - 0.1f) * t, 0.68f, 0.26f, 0.04f, 0.52f, q, Lados.Todos); } D.Viga(new V3(x0, y + 1f, 0.95f), new V3(x1, y + piso + 0.9f, 0.95f), 0.04f, 0.04f, q); }
            }
            D.Viga(new V3(x - w * 0.3f, primer, sale - 0.15f), new V3(x - w * 0.3f, primer - 1.6f, sale - 0.15f), 0.05f, 0.05f, q); D.Viga(new V3(x - w * 0.3f + 0.45f, primer, sale - 0.15f), new V3(x - w * 0.3f + 0.45f, primer - 1.6f, sale - 0.15f), 0.05f, 0.05f, q); for (int k = 1; k < 6; k++) D.Viga(new V3(x - w * 0.3f, primer - k * 0.27f, sale - 0.15f), new V3(x - w * 0.3f + 0.45f, primer - k * 0.27f, sale - 0.15f), 0.035f, 0.035f, q);
        }

        // ---------- techos (marco = centro de la obra) ----------
        public void TechoPlano(float w, float d, float y, float pretil, Pinta muro, Pinta techo, Pinta tapa)
        {
            float g = 0.28f; C.Piso(-w * 0.5f + g, -d * 0.5f + g, w * 0.5f - g, d * 0.5f - g, y - pretil, techo); // cara interior del pretil y su tapa
            C.Caja(0, y, d * 0.5f - g * 0.5f, w + 0.10f, 0.09f, g + 0.10f, tapa, Lados.Todos); C.Caja(0, y, -d * 0.5f + g * 0.5f, w + 0.10f, 0.09f, g + 0.10f, tapa, Lados.Todos); C.Caja(w * 0.5f - g * 0.5f, y, 0, g + 0.10f, 0.09f, d - g * 2, tapa, Lados.Izq | Lados.Der | Lados.Arriba); C.Caja(-w * 0.5f + g * 0.5f, y, 0, g + 0.10f, 0.09f, d - g * 2, tapa, Lados.Izq | Lados.Der | Lados.Arriba);
            float a = w * 0.5f - g, b = d * 0.5f - g, y0 = y - pretil; Pinta q = muro.Por(0.8f); C.Cara(new V3(a, y0, b), new V3(-a, y0, b), new V3(-a, y, b), new V3(a, y, b), q); C.Cara(new V3(-a, y0, -b), new V3(a, y0, -b), new V3(a, y, -b), new V3(-a, y, -b), q); C.Cara(new V3(-a, y0, b), new V3(-a, y0, -b), new V3(-a, y, -b), new V3(-a, y, b), q); C.Cara(new V3(a, y0, -b), new V3(a, y0, b), new V3(a, y, b), new V3(a, y, -b), q);
        }
        /// <summary>Techo a dos aguas con la cumbrera a lo ancho (X) o a lo hondo (Z).</summary>
        public void TechoDosAguas(float w, float d, float y, float alto, float alero, bool cumbreraX, Pinta teja, Pinta frontis, Pinta borde)
        {
            Marco g = C.M; if (!cumbreraX) { Fija(C.M.Hijo(0, 0, 0, Mate.PI * 0.5f)); float t = w; w = d; d = t; }
            float a = w * 0.5f + alero * 0.6f, b = d * 0.5f, e = alero, cae = alto / b * e, gr = 0.16f; V3 c0 = new V3(-a, y + alto, 0), c1 = new V3(a, y + alto, 0), f0 = new V3(-a, y - cae, b + e), f1 = new V3(a, y - cae, b + e), t0 = new V3(-a, y - cae, -b - e), t1 = new V3(a, y - cae, -b - e), up = new V3(0, gr, 0);
            FaldaTeja(f1 + up, c1 + up, c0 + up, f0 + up, teja); FaldaTeja(t0 + up, c0 + up, c1 + up, t1 + up, teja); C.Cara(f0, c0, c1, f1, borde.Por(0.7f)); C.Cara(t1, c1, c0, t0, borde.Por(0.7f)); // aleros por debajo
            C.Cara(f1, f1 + up, f0 + up, f0, borde); C.Cara(t0, t0 + up, t1 + up, t1, borde); C.Cara(c1, c1 + up, f1 + up, f1, borde); C.Cara(t1, t1 + up, c1 + up, c1, borde); C.Cara(f0, f0 + up, c0 + up, c0, borde); C.Cara(c0, c0 + up, t0 + up, t0, borde);
            float ww = w * 0.5f; C.Tri(new V3(ww, y, -b), new V3(ww, y + alto, 0), new V3(ww, y, b), frontis); C.Tri(new V3(-ww, y, b), new V3(-ww, y + alto, 0), new V3(-ww, y, -b), frontis); C.Caja(0, y + alto + gr - 0.05f, 0, a * 2, 0.12f, 0.30f, teja.Por(0.8f), Lados.Todos); Fija(g);
        }
        public void TechoCuatroAguas(float w, float d, float y, float alto, float alero, Pinta teja, Pinta borde)
        {
            Marco g = C.M; if (d > w) { Fija(C.M.Hijo(0, 0, 0, Mate.PI * 0.5f)); float t = w; w = d; d = t; }
            float a = w * 0.5f + alero, b = d * 0.5f + alero, cu = Math.Max(0.02f, w * 0.5f - d * 0.5f), y0 = y - 0.05f, gr = 0.14f; V3 u = new V3(0, gr, 0), p0 = new V3(-a, y0, b), p1 = new V3(a, y0, b), p2 = new V3(a, y0, -b), p3 = new V3(-a, y0, -b), c0 = new V3(-cu, y0 + alto, 0), c1 = new V3(cu, y0 + alto, 0);
            FaldaTeja(p1 + u, c1 + u, c0 + u, p0 + u, teja); FaldaTeja(p3 + u, c0 + u, c1 + u, p2 + u, teja); C.Tri(p2 + u, c1 + u, p1 + u, teja.Por(0.93f)); C.Tri(p0 + u, c0 + u, p3 + u, teja.Por(0.93f));
            C.Cara(p1, p1 + u, p0 + u, p0, borde); C.Cara(p2, p2 + u, p1 + u, p1, borde); C.Cara(p3, p3 + u, p2 + u, p2, borde); C.Cara(p0, p0 + u, p3 + u, p3, borde); C.Cara(p0, p3, p2, p1, borde.Por(0.65f)); D.Viga(c0 + u, c1 + u, 0.26f, 0.14f, teja.Por(0.78f)); foreach (V3 p in new[] { p0, p3 }) D.Viga(p + u, c0 + u, 0.22f, 0.12f, teja.Por(0.78f)); foreach (V3 p in new[] { p1, p2 }) D.Viga(p + u, c1 + u, 0.22f, 0.12f, teja.Por(0.78f)); Fija(g);
        }
        /// <summary>Falda de techo a..d (a,d abajo; b,c arriba) con la textura corriendo hacia abajo.</summary>
        void FaldaTeja(V3 a, V3 b, V3 c, V3 d, Pinta q) { float k = Capas.PorMetro(q.Capa) * q.Esc, h = V3.Dist((a + d) * 0.5f, (b + c) * 0.5f) * k, la = V3.Dist(a, d) * k, lb = V3.Dist(b, c) * k; V3 n = Malla.Cruz(b - a, d - a).Normal; int i = C.Ver(a, n, q, 0, 0); C.Ver(b, n, q, (la - lb) * 0.5f, h); C.Ver(c, n, q, (la + lb) * 0.5f, h); C.Ver(d, n, q, la, 0); C.T(i, i + 1, i + 2); C.T(i, i + 2, i + 3); }
        public void AireAcondicionado(float x, float y, float z, float e = 1f) { Pinta q = Pinta.De(Tinta.H(0xb9bec2)); D.Caja(x, y, z, 1.3f * e, 0.95f * e, 1.0f * e, q); D.Cilindro(x, y + 0.95f * e, z, 0.36f * e, 0.36f * e, 0.06f, 8, Pinta.De(Fierro)); D.Panel(x, y + 0.15f * e, z + 0.505f * e, 1.0f * e, 0.6f * e, Pinta.De(Tinta.H(0x6f767d), Capas.Zinc, 3f)); }
        public void Estanque(float x, float y, float z) { Pinta q = Pinta.De(Tinta.H(0x8a5a3c), Capas.Madera), f = Pinta.De(Fierro); for (int i = 0; i < 4; i++) Palo(C, new V3(x + ((i & 1) * 2 - 1) * 0.75f, y, z + ((i >> 1) * 2 - 1) * 0.75f), 1.5f, 0.12f, f); C.Cilindro(x, y + 1.5f, z, 1.15f, 1.15f, 1.9f, 10, q); C.Cilindro(x, y + 3.4f, z, 1.3f, 0.05f, 0.7f, 10, Pinta.De(Tinta.H(0x5a6068), Capas.Zinc), false); }
    }
}
