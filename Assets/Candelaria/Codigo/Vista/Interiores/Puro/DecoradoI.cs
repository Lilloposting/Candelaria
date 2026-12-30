using System;
using System.Collections.Generic;

namespace Cande.Interiores
{
    /// <summary>Una pieza que se mueve sola: la vista le pone un objeto propio y la anima. Pos en metros del local.</summary>
    public sealed class ParteI { public string Id; public MallaI M; public V3 Pos; public float Rumbo; }

    /// <summary>Un chorro de vapor o humo adentro.</summary>
    public struct VaporI { public V3 Pos; public float Ancho, Alto, Fuerza; public uint Color; public VaporI(float x, float y, float z, float ancho, float alto, float fuerza, uint c) { Pos = new V3(x, y, z); Ancho = ancho; Alto = alto; Fuerza = fuerza; Color = c; } }

    /// <summary>Todo lo que se ve de un local, sin Unity: malla fija, malla de aire (vidrios, vapor, haces), partes que se mueven, luces y aire general.</summary>
    public abstract class DecoradoI
    {
        public readonly PlanoInterior Pl; public readonly MallaI M = new MallaI(), Aire = new MallaI(); public readonly List<ParteI> Partes = new List<ParteI>(); public readonly List<FocoI> Focos = new List<FocoI>(); public readonly List<VaporI> Vapores = new List<VaporI>();
        /// <summary>Rectángulos que se reflejan en el piso brillante: centro x, z y medio ancho, medio fondo; y su color por fuerza.</summary>
        public readonly List<float[]> Reflejos = new List<float[]>();
        /// <summary>Luz de relleno que entra desde afuera (lineal).</summary>
        public V3 Ambiente = new V3(0.006f, 0.007f, 0.014f);
        /// <summary>Exposición, tinte y contraste propios de cada local (los usa el shader).</summary>
        public float Exposicion = 1f, Brillo = 1f; public uint Tinte = 0xffffff;
        /// <summary>Luz principal para los monitos (los muebles ya la traen cocinada).</summary>
        public uint ColorClave = 0xfff0d8; public float FuerzaClave = 0.55f; public V3 DirClave = new V3(-0.35f, 0.85f, -0.4f);
        /// <summary>Color del segundo circuito cuando nadie lo mueve.</summary>
        public uint ColorB = 0xffffff; public float FuerzaB = 1f;
        public float MedX { get { return Pl.MedioX; } } public float MedZ { get { return Pl.MedioZ; } } public float H { get { return Pl.Alto; } }
        protected const float PI = Mate.PI, Q = Mate.PI * 0.5f; protected readonly Azar Az;
        protected DecoradoI(PlanoInterior p) { Pl = p; Az = new Azar(p.Id.Length * 7919 + (int)(p.MedioX * 100f)); }
        protected abstract void Armar();
        public DecoradoI Hacer() { Armar(); M.Cerrar(); Aire.Cerrar(); foreach (ParteI p in Partes) p.M.Cerrar(); return this; }
        public static DecoradoI De(PlanoInterior p) { DecoradoI d = p.Id == "mcdo" ? new DecoMcdo() : p.Id == "liquidos" ? new DecoLiquidos() : p.Id == "copec" ? new DecoCopec() : p.Id == "farmacia" ? (DecoradoI)new DecoFarmacia() : new DecoAfter(); return d.Hacer(); }
        /// <summary>Cambia si cambian las medidas o la forma: sirve para saber si la luz guardada todavía calza.</summary>
        public int Firma()
        {
            uint h = 2166136261u; Action<int> s = v => { h = (h ^ (uint)v) * 16777619u; }; s(HornoI.Version); s(M.Nv); s(M.Ni); s(M.Panos.Count); s(Focos.Count); Action<float> f = v => s((int)Math.Round(v * 1000f)); f(Pl.MedioX); f(Pl.MedioZ); f(Pl.Alto); foreach (CajaInterior c in Pl.Muebles) { f(c.X0); f(c.X1); f(c.Z0); f(c.Z1); f(c.Y0); f(c.Y1); } return (int)h;
        }
        protected IEnumerable<CajaInterior> Todos(string id) { foreach (CajaInterior c in Pl.Muebles) if (c.Id == id) yield return c; }
        protected CajaInterior Uno(string id) { foreach (CajaInterior c in Pl.Muebles) if (c.Id == id) return c; return new CajaInterior(id, 0f, 0f, 1f, 1f, 0f, 1f); }
        protected PuntoInterior Pto(string id) { PuntoInterior p; Pl.Punto(id, out p); return p; }
        protected ZonaInterior Zn(string id) { ZonaInterior z; Pl.Zona(id, out z); return z; }

        // ---------- pintas de siempre ----------
        protected static PintaI Pi(uint c, int capa = 0, float esc = 1f) { return new PintaI(c, capa, esc); }
        protected static readonly PintaI Acero = new PintaI(0xb9bec4, CapaI.Metal), AceroO = new PintaI(0x6d737b, CapaI.Metal), Negro = new PintaI(0x1b1a1e, CapaI.Plastico), Blanco = new PintaI(0xf1efe8, CapaI.Plastico), MaderaC = new PintaI(0xb98350, CapaI.Madera), MaderaO = new PintaI(0x6b4428, CapaI.Madera);
        protected static PintaI La(string id, float luz = 0f, float efecto = 0f) { PintaI p = new PintaI(0xffffff, LaminasI.De(id).Capa); return p.Brilla(luz, efecto); }

        // ---------- sala ----------
        protected struct Hueco { public float A, B, Y0, Y1; public Hueco(float a, float b, float y0, float y1) { A = a; B = b; Y0 = y0; Y1 = y1; } }
        /// <summary>Hueco de a..b medidos en el eje del local (x o z), para el muro de ese lado.</summary>
        protected Hueco Hc(int lado, float a, float b, float y0, float y1) { float l = lado == 0 ? a + MedX : lado == 1 ? MedZ - b : lado == 2 ? MedX - b : a + MedZ; return new Hueco(l, l + b - a, y0, y1); }
        /// <summary>Muro de a hasta b que mira hacia la izquierda de quien va de a a b… visto desde adentro va de izquierda a derecha. Con huecos medidos en metros desde a.</summary>
        protected void Muro(V2 a, V2 b, float y0, float y1, PintaI q, params Hueco[] hs)
        {
            V2 d = (b - a).Normal; float l = V2.Dist(a, b), x = 0f; Array.Sort(hs, (p, r) => p.A.CompareTo(r.A)); Action<float, float, float, float> t = (u0, u1, v0, v1) => { if (u1 - u0 < 0.004f || v1 - v0 < 0.004f) return; V2 p = a + d * u0, r = a + d * u1; M.Pano(p.Con(v0), p.Con(v1), r.Con(v0), 3f, q); };
            foreach (Hueco h in hs) { t(x, h.A, y0, y1); t(h.A, h.B, y0, Math.Max(y0, Math.Min(y1, h.Y0))); t(h.A, h.B, Math.Min(y1, Math.Max(y0, h.Y1)), y1); x = h.B; } t(x, l, y0, y1);
        }
        /// <summary>Los cuatro muros con zócalo de otro color hasta alto z. Los huecos van por lado: 0 norte, 1 este, 2 sur, 3 oeste, medidos de izquierda a derecha mirando el muro desde adentro.</summary>
        protected void Muros(PintaI alto, PintaI bajo, float corte, Hueco[][] hs)
        {
            float x = MedX, z = MedZ; V2[] c = { new V2(-x, z), new V2(x, z), new V2(x, -z), new V2(-x, -z) }; for (int i = 0; i < 4; i++) { Hueco[] h = hs != null && hs[i] != null ? hs[i] : new Hueco[0]; if (corte > 0f) Muro(c[i], c[(i + 1) % 4], 0f, corte, bajo, (Hueco[])h.Clone()); Muro(c[i], c[(i + 1) % 4], corte, H, alto, (Hueco[])h.Clone()); }
        }
        protected void Piso(float x0, float z0, float x1, float z1, PintaI q, float y = 0f) { M.Pano(new V3(x0, y, z0), new V3(x0, y, z1), new V3(x1, y, z0), 4f, q); }
        protected void Cielo(float x0, float z0, float x1, float z1, PintaI q) { M.Pano(new V3(x0, H, z1), new V3(x0, H, z0), new V3(x1, H, z1), 4f, q); }
        /// <summary>Panel de luz en el cielo. circuito 1 = luz que se controla aparte.</summary>
        protected void PanelLuz(float x, float z, float w, float d, uint c, float fuerza, float efecto = 0f, int circuito = 0)
        {
            float y = H; bool op = M.Opaca; float den = M.Densidad; M.Opaca = false; M.Densidad = 0f; PintaI m = Pi(0xe4e4e0); M.Caja(x - w * 0.5f - 0.05f, y - 0.03f, z - d * 0.5f - 0.05f, x + w * 0.5f + 0.05f, y, z + d * 0.5f + 0.05f, m, 51); PintaI q = Pi(c).Brilla(1f, circuito == 1 ? EfectoI.Disco : efecto); M.Cara(new V3(x - w * 0.5f, y - 0.034f, z + d * 0.5f), new V3(x - w * 0.5f, y - 0.034f, z - d * 0.5f), new V3(x + w * 0.5f, y - 0.034f, z - d * 0.5f), new V3(x + w * 0.5f, y - 0.034f, z + d * 0.5f), q); M.Opaca = op; M.Densidad = den;
            Focos.Add(FocoI.Panel(new V3(x, y - 0.05f, z), new V3(w * 0.5f, 0, 0), new V3(0, 0, d * 0.5f), new V3(0, -1, 0), c, fuerza, circuito)); Reflejo(x, z, w * 0.5f, d * 0.5f, c, fuerza);
        }
        protected void Reflejo(float x, float z, float hw, float hd, uint c, float fuerza) { if (Reflejos.Count >= 16) return; float r, g, b; FocoI.Lineal(c, out r, out g, out b); float k = Math.Min(1f, fuerza * 0.08f); Reflejos.Add(new[] { x, z, hw, hd, r * k, g * k, b * k }); }
        protected void Bolita(float x, float y, float z, uint c, float fuerza, float radio = 0.1f, int circuito = 0) { Focos.Add(FocoI.Bola(new V3(x, y, z), c, fuerza, radio, circuito)); }

        // ---------- carteles ----------
        /// <summary>Cuadro con una lámina, en el marco actual, mirando a -Z. alto 0 = según su forma.</summary>
        protected void Lam(string id, float x, float y, float z, float ancho, float alto = 0f, float luz = 0f, float efecto = 0f) { SitioI s = LaminasI.De(id); if (alto <= 0f) alto = ancho / s.Aspecto; M.Cuadro(x, y, z, ancho, alto, La(id, luz, efecto), s.U0, s.V0, s.U1, s.V1); }
        protected void LamPiso(string id, float x, float y, float z, float ancho, float fondo) { SitioI s = LaminasI.De(id); M.Mantel(x, y, z, ancho, fondo, La(id), s.U0, s.V0, s.U1, s.V1); }
        /// <summary>Lámina enmarcada en un muro. lado 0 norte, 1 este, 2 sur, 3 oeste; s = metros a lo largo del muro (x o z del local); y = centro.</summary>
        protected void EnMuro(string id, int lado, float s, float y, float ancho, PintaI? marco = null, float luz = 0f, float giro = 0f, float sale = 0.02f)
        {
            SitioI t = LaminasI.De(id); float alto = ancho / t.Aspecto; Pared(lado, s, sale); M.Chico(true); if (marco.HasValue) M.Caja(-ancho * 0.5f - 0.045f, y - alto * 0.5f - 0.045f, 0f, ancho * 0.5f + 0.045f, y + alto * 0.5f + 0.045f, sale, marco.Value, 31); Lam(id, 0f, y - alto * 0.5f, -0.006f, ancho, alto, luz); M.Chico(false); M.Suelta();
        }
        /// <summary>Marco apoyado en un muro: x a la derecha de quien lo mira, -Z hacia la sala.</summary>
        protected void Pared(int lado, float s, float sale = 0f) { switch (lado) { case 0: M.En(s, 0f, MedZ - sale, 0f); break; case 1: M.En(MedX - sale, 0f, s, Q); break; case 2: M.En(s, 0f, -MedZ + sale, PI); break; default: M.En(-MedX + sale, 0f, s, -Q); break; } }
        /// <summary>Letras de tubo de neón, mirando a -Z en el marco actual.</summary>
        protected float Neon(string t, float x, float y, float z, float alto, float grueso, uint c, float fase = 0f, float anchoMax = 0f)
        {
            float w = LetrasI.Ancho(t) * alto / 6f; if (anchoMax > 0f && w > anchoMax) { alto *= anchoMax / w; w = anchoMax; } float e = alto / 6f; PintaI q = Pi(c).Brilla(1f, EfectoI.Neon + fase); List<V3> p = new List<V3>(); M.Chico(true); M.Eje = new V3(x, y, z);
            LetrasI.Trazos(t, (ax, ay, bx, by) => { V3 a = new V3(x - w * 0.5f + ax * e, y + ay * e, z), b = new V3(x - w * 0.5f + bx * e, y + by * e, z); if (p.Count > 0 && V3.Dist(p[p.Count - 1], a) > 1e-4f) { M.Tubo(p, grueso, 5, q); p.Clear(); } if (p.Count == 0) p.Add(a); p.Add(b); }); if (p.Count > 1) M.Tubo(p, grueso, 5, q); M.Chico(false); return w;
        }

        // ---------- puerta y ventanas ----------
        /// <summary>Puerta de salida de dos hojas de vidrio en el muro sur, con letrero SALIDA.</summary>
        protected void PuertaVidrio(uint marco, float alto = 2.35f)
        {
            float w = Pl.PuertaAncho, z = -MedZ; PintaI q = Pi(marco, CapaI.Metal); M.En(0, 0, z, 0f); M.Caja(-w * 0.5f - 0.08f, 0f, -0.12f, -w * 0.5f, alto + 0.08f, 0.06f, q, 63); M.Caja(w * 0.5f, 0f, -0.12f, w * 0.5f + 0.08f, alto + 0.08f, 0.06f, q, 63); M.Caja(-w * 0.5f, alto, -0.12f, w * 0.5f, alto + 0.08f, 0.06f, q, 63);
            for (int s = -1; s <= 1; s += 2) { float a = s < 0 ? -w * 0.5f : 0.01f, b = s < 0 ? -0.01f : w * 0.5f; M.Caja(a, 0f, -0.06f, a + 0.07f, alto, -0.01f, q, 63); M.Caja(b - 0.07f, 0f, -0.06f, b, alto, -0.01f, q, 63); M.Caja(a, 0f, -0.06f, b, 0.22f, -0.01f, q, 63); M.Caja(a, alto - 0.08f, -0.06f, b, alto, -0.01f, q, 63); M.Caja(a, 1.0f, -0.05f, b, 1.05f, -0.02f, q, 63); M.Barra(new V3(s * 0.12f, 0.85f, 0.05f), new V3(s * 0.12f, 1.4f, 0.05f), 0.018f, 6, Acero); Vidrio(new V3(a, 0.2f, -0.035f), new V3(a, alto, -0.035f), new V3(b, 0.2f, -0.035f), 0xb8d8e8, 0.10f, z); }
            M.Suelta(); M.En(0, 0, z, PI); M.Chico(true); M.Caja(-0.42f, alto + 0.16f, -0.09f, 0.42f, alto + 0.42f, 0f, Pi(0x0d3a22), 31); Letrero("SALIDA", 0f, alto + 0.215f, -0.1f, 0.15f, 0.014f, 0x7dffb0, 0.9f); M.Chico(false); M.Suelta(); M.Mantel(0f, 0.012f, z + 0.75f, w * 0.8f, 0.9f, Pi(0x2c2a2e, CapaI.Alfombra, 2f)); Bolita(0f, alto + 0.05f, z + 0.35f, 0x7dffb0, 0.05f, 0.05f);
        }
        /// <summary>Texto con trazos planos, sin tubo; brilla si luz es mayor que 0.</summary>
        protected float Letrero(string t, float x, float y, float z, float alto, float grueso, uint c, float luz = 0f, float anchoMax = 0f)
        {
            float w = LetrasI.Ancho(t) * alto / 6f; if (anchoMax > 0f && w > anchoMax) { float k = anchoMax / w; y += alto * (1f - k) * 0.5f; alto *= k; grueso *= k; w = anchoMax; } float e = alto / 6f; PintaI q = Pi(c).Brilla(luz); bool op = M.Opaca; M.Opaca = false; float den = M.Densidad; M.Densidad = 0f;
            LetrasI.Trazos(t, (ax, ay, bx, by) => { float x0 = x - w * 0.5f + ax * e, y0 = y + ay * e, x1 = x - w * 0.5f + bx * e, y1 = y + by * e, dx = x1 - x0, dy = y1 - y0, l = (float)Math.Sqrt(dx * dx + dy * dy); if (l < 1e-5f) return; dx *= grueso / l; dy *= grueso / l; x0 -= dx; y0 -= dy; x1 += dx; y1 += dy; M.CaraUv(new V3(x0 + dy, y0 - dx, z), new V3(x0 - dy, y0 + dx, z), new V3(x1 - dy, y1 + dx, z), new V3(x1 + dy, y1 - dx, z), q); }); M.Opaca = op; M.Densidad = den; return w;
        }
        /// <summary>Vidrio en la malla de aire, visto por los dos lados. Usa el marco del mundo (no el de M).</summary>
        protected void Vidrio(V3 a, V3 b, V3 d, uint c, float alfa, float dz = 0f, float dx = 0f) { V3 o = new V3(dx, 0f, dz); a += o; b += o; d += o; V3 e = b + (d - a); PintaI q = Pi(c, AireI.Vidrio).Brilla(alfa); Aire.CaraUv(a, b, e, d, q); Aire.CaraUv(d, e, b, a, q, 1f, 0f, 0f, 1f); }
        /// <summary>Ventanal con marco en un muro. lado como en EnMuro; a..b a lo largo del muro (en el eje del local).</summary>
        protected void Ventanal(int lado, float a, float b, float y0, float y1, int hojas, PintaI marco)
        {
            float c = (a + b) * 0.5f, w = b - a; Pared(lado, c); M.Caja(-w * 0.5f - 0.02f, y0 - 0.06f, -0.09f, w * 0.5f + 0.02f, y0, 0.12f, marco, 63); M.Caja(-w * 0.5f, y1, -0.03f, w * 0.5f, y1 + 0.07f, 0.12f, marco, 63); for (int i = 0; i <= hojas; i++) { float x = -w * 0.5f + w * i / hojas; M.Caja(x - 0.03f, y0, -0.02f, x + 0.03f, y1, 0.1f, marco, 51); } V3 p0 = M.P(new V3(-w * 0.5f, y0, 0.05f)), p1 = M.P(new V3(-w * 0.5f, y1, 0.05f)), p2 = M.P(new V3(w * 0.5f, y0, 0.05f)); M.Suelta(); Vidrio(p0, p1, p2, 0xa8c8e0, 0.13f);
        }
        /// <summary>Lo que se ve por las ventanas del sur: vereda, calle y edificios pintados.</summary>
        protected void Calle(float z, float ancho, uint piso, string fondo = "calle")
        {
            float d = M.Densidad; M.Densidad = 0f; bool op = M.Opaca; M.Opaca = false; M.Cara(new V3(-ancho, -0.05f, z - 9f), new V3(-ancho, -0.05f, z), new V3(ancho, -0.05f, z), new V3(ancho, -0.05f, z - 9f), Pi(piso, CapaI.Concreto, 0.5f)); SitioI s = LaminasI.De(fondo); float an = 7f * s.Aspecto; for (float x = -an; x < an * 1.01f; x += an) { M.En(x, 0f, z - 9f, PI); M.Cuadro(0f, -0.4f, 0f, an, 7f, La(fondo, 0.55f), s.U0, s.V0, s.U1, s.V1); } M.Suelta(); M.Opaca = op; M.Densidad = d;
        }

        // ---------- cosas ----------
        protected void Lampara(float x, float z, float y, float r, uint c, uint luz, float fuerza, float fase, int circuito = 0)
        {
            M.Chico(true); M.En(x, 0f, z); M.Eje = new V3(0f, H, 0f); M.Dato = fase; PintaI p = Pi(c, CapaI.Plastico); p.Efecto = EfectoI.Cuelga; PintaI cab = Pi(0x222222); cab.Efecto = EfectoI.Cuelga; M.Barra(new V3(0, H, 0), new V3(0, y + r * 0.8f, 0), 0.012f, 4, cab); M.Torno(0, y, 0, 14, p, true, r, 0f, r * 0.92f, r * 0.32f, r * 0.5f, r * 0.72f, r * 0.12f, r * 0.86f, 0.0f, r * 0.9f); PintaI d = p.Por(1.5f); M.Torno(0, y, 0, 14, d, true, 0.01f, r * 0.84f, r * 0.48f, r * 0.70f, r * 0.9f, r * 0.3f, r * 0.985f, 0f); PintaI b = Pi(luz).Brilla(1f); b.Efecto = EfectoI.Cuelga; M.Bola(0, y + r * 0.32f, 0, r * 0.3f, r * 0.3f, 8, 5, b); M.Suelta(); M.Chico(false);
            Focos.Add(FocoI.Panel(new V3(x, y + 0.02f, z), new V3(r * 0.7f, 0, 0), new V3(0, 0, r * 0.7f), new V3(0, -1, 0), luz, fuerza, circuito)); Bolita(x, y - 0.1f, z, luz, fuerza * 0.012f, 0.1f, circuito); Haz(x, y, z, r * 0.95f, r * 2.3f, y * 0.85f, luz, 0.10f);
        }
        /// <summary>Cono de luz en el aire.</summary>
        protected void Haz(float x, float y, float z, float r0, float r1, float largo, uint c, float alfa, float efecto = 0f)
        { const int n = 12; PintaI q = Pi(c, AireI.Haz).Brilla(alfa, efecto); int i0 = Aire.Nv; for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * i / n); V3 no = new V3(d.X, 0f, d.Z); Aire.Ver(new V3(x + d.X * r0, y, z + d.Z * r0), no, q, i / (float)n, 1f); Aire.Ver(new V3(x + d.X * r1, y - largo, z + d.Z * r1), no, q, i / (float)n, 0f); } for (int i = 0; i < n; i++) { int k = i0 + i * 2; Aire.T(k, k + 3, k + 1); Aire.T(k, k + 2, k + 3); } }
        /// <summary>Resplandor suave que siempre mira a la cámara (halo de neón o lámpara).</summary>
        protected void Halo(float x, float y, float z, float r, uint c, float alfa, float efecto = 0f) { Volante(new V3(x, y, z), r, r, Pi(c, AireI.Halo).Brilla(alfa, efecto), 0f); }
        void Volante(V3 p, float w, float h, PintaI q, float dato) { V3 ej = Aire.Eje; float da = Aire.Dato; Aire.Eje = p; Aire.Dato = dato; bool l = Aire.EjeLocal; Aire.EjeLocal = false; if (q.Efecto == 0f) q.Efecto = 0.001f; V3 n = new V3(0, 1, 0); int i = Aire.Ver(new V3(-w, -h, 0), n, q, 0, 0); Aire.Ver(new V3(-w, h, 0), n, q, 0, 1); Aire.Ver(new V3(w, h, 0), n, q, 1, 1); Aire.Ver(new V3(w, -h, 0), n, q, 1, 0); Aire.T(i, i + 1, i + 2); Aire.T(i, i + 2, i + 3); Aire.Eje = ej; Aire.Dato = da; Aire.EjeLocal = l; }
        /// <summary>Vapor: varias bocanadas que suben en bucle.</summary>
        protected void Vapor(float x, float y, float z, float ancho, float alto, float fuerza, uint c, int n = 5) { Vapores.Add(new VaporI(x, y, z, ancho, alto, fuerza, c)); for (int i = 0; i < n; i++) Volante(new V3(x, y, z), ancho, alto, Pi(c, AireI.Humo).Brilla(fuerza, EfectoI.Vapor + 0.999f * i / n), i / (float)n); }
        /// <summary>Caja de cartón cerrada con cinta.</summary>
        protected void CajaCarton(float x, float y, float z, float w, float h, float d, uint c = 0xc08d54, float giro = 0f) { M.Entra(x, y, z, giro); M.CajaC(0, 0, 0, w, h, d, Pi(c, CapaI.Carton)); M.Caja(-w * 0.5f - 0.002f, h * 0.35f, -0.04f, w * 0.5f + 0.002f, h + 0.003f, 0.04f, Pi(0xd8b67c, CapaI.Liso), 11); M.Sale(); }
        protected void Planta(float x, float z, float alto, uint maceta, int semilla)
        {
            Azar a = new Azar(semilla); M.Chico(true); M.En(x, 0f, z); M.Torno(0, 0, 0, 10, Pi(maceta, CapaI.Plastico), true, alto * 0.13f, 0f, alto * 0.18f, alto * 0.24f, alto * 0.15f, alto * 0.24f, 0f, alto * 0.21f); for (int i = 0; i < 11; i++) { float g = i * 2.4f + a.Entre(-0.3f, 0.3f), l = alto * a.Entre(0.38f, 0.62f), w = alto * 0.085f, sube = a.Entre(0.35f, 0.95f); PintaI q = Pi(i % 3 == 0 ? 0x4f8a3cu : i % 3 == 1 ? 0x3a6f34u : 0x6aa24au, CapaI.Liso); q.Efecto = EfectoI.Cuelga; M.Eje = new V3(0, alto * 0.2f, 0); M.Dato = 3f + i * 0.13f; M.Entra(0, alto * 0.2f, 0, g); V3 p0 = new V3(0, 0, 0.01f), p1 = new V3(-w, l * sube * 0.75f, l * 0.34f), p2 = new V3(w, l * sube * 0.75f, l * 0.34f), p3 = new V3(0, l * sube, l * 0.85f), pm = new V3(0, l * sube * 0.7f, l * 0.32f); Hoja(p0, p1, pm, q); Hoja(p0, pm, p2, q.Por(1.12f)); Hoja(p1, p3, pm, q.Por(0.92f)); Hoja(pm, p3, p2, q); M.Sale(); } M.Suelta(); M.Chico(false);
        }
        void Hoja(V3 a, V3 b, V3 c, PintaI q) { V3 e = M.Eje; M.Eje = new V3(0, 0, 0); V3 n = MallaI.Cruz(b - a, c - a).Normal; for (int s = 0; s < 2; s++) { V3 m = s == 0 ? n : n * -1f; int i = M.Ver(a, m, q, 0, 0); M.Ver(b, m, q, 0, 0.2f); M.Ver(c, m, q, 0.1f, 0.2f); if (s == 0) M.T(i, i + 1, i + 2); else M.T(i, i + 2, i + 1); } M.Eje = e; }
        /// <summary>Botella que se tambalea. Tipo 0..7 = etiquetas de LaminasI.</summary>
        protected void Botella(float x, float y, float z, int tipo, float alto, float giro, bool baila = true)
        {
            uint v = LaminasI.Vidrios[tipo & 7]; bool op = M.Opaca; M.Opaca = false; M.Entra(x, y, z, giro); M.Eje = new V3(0, 0, 0); M.Dato = Az.F(); float r = alto * (tipo == 0 || tipo == 4 ? 0.15f : tipo == 1 ? 0.13f : 0.125f), ef = baila ? EfectoI.Botella : 0f; PintaI q = Pi(v, CapaI.Plastico); q.Efecto = ef; const int n = 7; M.Torno(0, 0, 0, n, q, true, r, 0f, r, alto * 0.58f, r * 0.36f, alto * 0.76f, r * 0.33f, alto * 0.92f); PintaI t = Pi(tipo % 3 == 0 ? 0x9c2a20u : tipo % 3 == 1 ? 0xd9b23au : 0x24262cu, CapaI.Plastico); t.Efecto = ef; M.Torno(0, 0, 0, n, t, true, r * 0.42f, alto * 0.90f, r * 0.42f, alto, 0f, alto);
            SitioI s = LaminasI.De("etiqueta" + (tipo & 7)); PintaI e = La("etiqueta" + (tipo & 7)); e.Efecto = ef; float y0 = alto * 0.14f, y1 = alto * 0.46f, rr = r * 1.03f; int i0 = M.Nv; const int k = 4; for (int i = 0; i <= k; i++) { V2 d = Mate.Dir(PI + (i / (float)k - 0.5f) * -3.3f); V3 no = new V3(d.X, 0, d.Z); float u = Mate.Mezcla(s.U0, (s.U0 + s.U1) * 0.5f, i / (float)k); M.Ver(new V3(d.X * rr, y0, d.Z * rr), no, e, u, s.V0); M.Ver(new V3(d.X * rr, y1, d.Z * rr), no, e, u, s.V1); } for (int i = 0; i < k; i++) { int j = i0 + i * 2; M.Tri(j, j + 1, j + 3); M.Tri(j, j + 3, j + 2); }
            M.Sale(); M.Opaca = op;
        }
        /// <summary>Lata o tarro con una lámina enrollada.</summary>
        protected void Envase(float x, float y, float z, float r, float h, string lam, uint tapa, float giro = 0f, float efecto = 0f, int n = 9)
        {
            SitioI s = LaminasI.De(lam); bool op = M.Opaca; M.Opaca = false; M.Entra(x, y, z, giro); M.Eje = new V3(0, 0, 0); M.Dato = Az.F(); PintaI q = La(lam); q.Efecto = efecto; int i0 = M.Nv; for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(-Mate.DosPI * i / n + PI); V3 no = new V3(d.X, 0, d.Z); float u = Mate.Mezcla(s.U0, s.U1, i / (float)n); M.Ver(new V3(d.X * r, 0.004f, d.Z * r), no, q, u, s.V0); M.Ver(new V3(d.X * r, h * 0.94f, d.Z * r), no, q, u, s.V1); } for (int i = 0; i < n; i++) { int j = i0 + i * 2; M.Tri(j, j + 1, j + 3); M.Tri(j, j + 3, j + 2); } PintaI t = Pi(tapa, CapaI.Metal); t.Efecto = efecto; M.Torno(0, 0, 0, n, t, true, r, h * 0.94f, r * 0.8f, h, 0f, h); M.Sale(); M.Opaca = op;
        }
        /// <summary>Caja con la misma lámina por todos los lados parados.</summary>
        protected void CajaLam(float x, float y, float z, float w, float h, float d, string lam, uint tapa, float giro = 0f)
        {
            SitioI s = LaminasI.De(lam); PintaI q = La(lam); bool op = M.Opaca; M.Opaca = false; M.Entra(x, y, z, giro); for (int i = 0; i < 4; i++) { float a = i % 2 == 0 ? w : d, b = i % 2 == 0 ? d : w; M.Entra(0, 0, 0, i * Q); M.Cuadro(0, 0, -b * 0.5f, a, h, q, s.U0, s.V0, s.U1, s.V1); M.Sale(); } M.Caja(-w * 0.5f, 0, -d * 0.5f, w * 0.5f, h, d * 0.5f, Pi(tapa, CapaI.Carton), 8); M.Sale(); M.Opaca = op;
        }
        /// <summary>Vaso de fiesta o de papel.</summary>
        protected void Vaso(float x, float y, float z, float r, float h, uint c, uint adentro = 0) { M.Torno(x, y, z, 9, Pi(c, CapaI.Plastico), true, r * 0.72f, 0f, r, h, r * 0.9f, h, r * 0.8f, h * 0.55f, 0f, h * 0.55f); if (adentro != 0) M.Torno(x, y, z, 9, Pi(adentro), true, r * 0.86f, h * 0.72f, 0f, h * 0.74f); }
        /// <summary>Bandeja con lo que quepa. n = cuántas cosas.</summary>
        protected void Bandeja(float x, float y, float z, float giro, int n, uint c = 0x6b2f22)
        {
            M.Entra(x, y, z, giro); M.Blanda(-0.23f, 0f, -0.16f, 0.23f, 0.022f, 0.16f, 0.01f, Pi(c, CapaI.Plastico)); LamPiso("bandeja_mc", 0, 0.0245f, 0, 0.42f, 0.29f); if (n > 0) Hamburguesa(-0.1f, 0.026f, 0.03f, 0.065f); if (n > 1) Fritas(0.09f, 0.026f, 0.05f, 0.13f); if (n > 2) VasoMc(0.14f, 0.026f, -0.08f, 0.17f); if (n > 3) CajaLam(-0.05f, 0.026f, -0.09f, 0.1f, 0.06f, 0.1f, "envoltorio", 0xf7edd6, 0.4f); M.Sale();
        }
        protected void Hamburguesa(float x, float y, float z, float r) { M.Torno(x, y, z, 10, Pi(0xd98f3c), true, r * 0.8f, 0f, r, r * 0.12f, r, r * 0.3f, 0f, r * 0.32f); M.Torno(x, y, z, 10, Pi(0x74b03a), true, r * 1.12f, r * 0.34f, r * 1.1f, r * 0.44f, 0f, r * 0.45f); M.Torno(x, y, z, 10, Pi(0x4c2818), true, r * 1.04f, r * 0.45f, r * 1.04f, r * 0.68f, 0f, r * 0.7f); M.Torno(x, y, z, 4, Pi(0xffc22e), true, r * 1.2f, r * 0.7f, r * 1.2f, r * 0.75f, 0f, r * 0.76f); M.Torno(x, y, z, 10, Pi(0xd98f3c), true, r * 1.02f, r * 0.77f, r * 0.98f, r * 1.05f, r * 0.7f, r * 1.4f, r * 0.3f, r * 1.56f, 0f, r * 1.58f); }
        protected void Fritas(float x, float y, float z, float s) { M.Entra(x, y, z, Az.Entre(-0.4f, 0.4f)); SitioI l = LaminasI.De("caja_papas"); PintaI q = La("caja_papas"); M.CaraUv(new V3(-s * 0.3f, 0, -s * 0.15f), new V3(-s * 0.4f, s * 0.75f, -s * 0.22f), new V3(s * 0.4f, s * 0.75f, -s * 0.22f), new V3(s * 0.3f, 0, -s * 0.15f), q, l.U0, l.V0, l.U1, l.V1); M.CaraUv(new V3(s * 0.3f, 0, s * 0.15f), new V3(s * 0.4f, s * 0.9f, s * 0.22f), new V3(-s * 0.4f, s * 0.9f, s * 0.22f), new V3(-s * 0.3f, 0, s * 0.15f), q, l.U0, l.V0, l.U1, l.V1); PintaI r = Pi(0xc02a26); M.CaraUv(new V3(-s * 0.3f, 0, s * 0.15f), new V3(-s * 0.4f, s * 0.8f, s * 0.22f), new V3(-s * 0.4f, s * 0.75f, -s * 0.22f), new V3(-s * 0.3f, 0, -s * 0.15f), r); M.CaraUv(new V3(s * 0.3f, 0, -s * 0.15f), new V3(s * 0.4f, s * 0.75f, -s * 0.22f), new V3(s * 0.4f, s * 0.8f, s * 0.22f), new V3(s * 0.3f, 0, s * 0.15f), r); for (int i = 0; i < 12; i++) { float a = (i % 4 - 1.5f) * s * 0.16f, b = (i / 4 - 1f) * s * 0.1f; M.CajaC(a, s * 0.3f, b, s * 0.09f, s * Az.Entre(0.6f, 0.95f), s * 0.08f, Pi(i % 2 == 0 ? 0xffd45au : 0xf2ba38u)); } M.Sale(); }
        protected void VasoMc(float x, float y, float z, float h) { Envase(x, y, z, h * 0.27f, h, "vaso_mc", 0xf2f2f2, Az.Entre(0f, 6f)); M.Barra(new V3(x + h * 0.05f, y + h * 0.9f, z), new V3(x + h * 0.12f, y + h * 1.3f, z + h * 0.03f), h * 0.022f, 4, Pi(0xe04a3a)); }
        /// <summary>Mesa de una pata.</summary>
        protected void MesaPata(CajaInterior c, PintaI tapa, PintaI pata, float grosor = 0.05f)
        {
            float cx = (c.X0 + c.X1) * 0.5f, cz = (c.Z0 + c.Z1) * 0.5f, w = c.X1 - c.X0, d = c.Z1 - c.Z0; M.Blanda(c.X0, c.Y1 - grosor, c.Z0, c.X1, c.Y1, c.Z1, 0.018f, tapa); int n = Math.Max(w, d) > 1.9f ? 2 : 1; for (int i = 0; i < n; i++) { float t = n == 1 ? 0f : (i - 0.5f) * 0.62f, x = cx + (w >= d ? t * w : 0f), z = cz + (w < d ? t * d : 0f); M.Torno(x, 0f, z, 10, pata, true, 0.24f, 0f, 0.24f, 0.025f, 0.05f, 0.06f, 0.04f, c.Y1 - grosor); }
        }
        protected void Silla(float x, float z, float rumbo, PintaI q, PintaI pata, float alto = 0.45f)
        { M.En(x, 0f, z, rumbo); M.Blanda(-0.22f, alto - 0.05f, -0.22f, 0.22f, alto, 0.22f, 0.02f, q); M.Blanda(-0.21f, alto + 0.12f, 0.19f, 0.21f, alto + 0.46f, 0.235f, 0.02f, q); for (int s = -1; s <= 1; s += 2) { M.Barra(new V3(s * 0.19f, 0f, -0.19f), new V3(s * 0.17f, alto - 0.04f, -0.17f), 0.016f, 5, pata); M.Barra(new V3(s * 0.19f, 0f, 0.21f), new V3(s * 0.18f, alto + 0.4f, 0.21f), 0.016f, 5, pata); } M.Suelta(); }
        /// <summary>Refrigerador de puertas de vidrio a lo largo de X, mirando a -Z. llenar pone lo de cada repisa.</summary>
        protected void Refris(float x0, float x1, float z0, float z1, float alto, int puertas, uint marco, uint luz, float fuerza, string titulo, Action<int, float, float, float, float> llenar, int circuito = 1)
        {
            float w = (x1 - x0) / puertas; PintaI q = Pi(marco, CapaI.Metal), bl = Pi(0xdfe8ee); float yb = 0.18f, ya = alto - 0.28f; M.Caja(x0, 0f, z0, x1, yb, z1, q, 51); M.Caja(x0, ya, z0, x1, alto, z1, q, 59); M.Caja(x0, yb, z0, x0 + 0.05f, ya, z1, q, 51); M.Caja(x1 - 0.05f, yb, z0, x1, ya, z1, q, 51); M.Cara(new V3(x0, yb, z1 - 0.03f), new V3(x0, ya, z1 - 0.03f), new V3(x1, ya, z1 - 0.03f), new V3(x1, yb, z1 - 0.03f), bl);
            for (int i = 0; i < puertas; i++)
            {
                float a = x0 + w * i, b = a + w; if (i > 0) M.Caja(a - 0.035f, yb, z0, a + 0.035f, ya, z0 + 0.05f, q, 51); M.Barra(new V3(b - 0.09f, 0.75f, z0 - 0.03f), new V3(b - 0.09f, 1.35f, z0 - 0.03f), 0.014f, 5, Acero); M.Chico(true); for (int s = 0; s < 4; s++) { float y = yb + 0.03f + (ya - yb) * s / 4f; M.Caja(a + 0.04f, y - 0.025f, z0 + 0.10f, b - 0.04f, y, z1 - 0.04f, Pi(0xc4ccd2, CapaI.Metal), 24); llenar(s, a + 0.07f, b - 0.07f, y, z0 + 0.12f); } M.Chico(false);
                M.Opaca = false; M.Caja(a + 0.04f, yb, z0 + 0.055f, a + 0.065f, ya, z0 + 0.08f, Pi(luz).Brilla(0.9f, circuito == 1 ? 0f : 0f), 51); M.Opaca = true; Vidrio(new V3(a + 0.03f, yb, z0 + 0.02f), new V3(a + 0.03f, ya, z0 + 0.02f), new V3(b - 0.03f, yb, z0 + 0.02f), 0xa8dcf4, 0.10f);
            }
            for (float x = x0 + 0.5f; x < x1; x += 1.3f) Focos.Add(FocoI.Panel(new V3(x + 0.15f, (yb + ya) * 0.5f, z0 - 0.02f), new V3(0.55f, 0, 0), new V3(0, (ya - yb) * 0.45f, 0), new V3(0, 0, -1), luz, fuerza, 0)); Focos.Add(FocoI.Panel(new V3((x0 + x1) * 0.5f, ya - 0.02f, (z0 + z1) * 0.5f), new V3((x1 - x0) * 0.48f, 0, 0), new V3(0, 0, 0.15f), new V3(0, -1, 0), luz, fuerza * 2.2f, 0));
            if (titulo != null) { M.En((x0 + x1) * 0.5f, 0f, z0, 0f); M.Chico(true); float tw = Math.Min(x1 - x0 - 0.2f, 0.24f * LaminasI.De(titulo).Aspecto); for (float t = -(x1 - x0) * 0.5f + tw * 0.5f + 0.1f; t + tw * 0.5f <= (x1 - x0) * 0.5f; t += tw + 0.3f) Lam(titulo, t, ya + 0.02f, -0.006f, tw, 0.24f, 0.75f); M.Chico(false); M.Suelta(); }
        }
        protected ParteI Parte(string id, float x, float y, float z, float rumbo = 0f) { ParteI p = new ParteI { Id = id, M = new MallaI(), Pos = new V3(x, y, z), Rumbo = rumbo }; Partes.Add(p); return p; }
    }

    /// <summary>Formas de la malla de aire (transparente). Viajan en el canal de la capa.</summary>
    public static class AireI { public const int Vidrio = 0, Haz = 1, Halo = 2, Humo = 3; }
}
