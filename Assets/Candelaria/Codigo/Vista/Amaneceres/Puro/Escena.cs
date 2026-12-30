using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande.Amanecer
{
    /// <summary>Una línea de la descripción: objeto, dónde va y sus opciones clave=valor.</summary>
    public sealed class Arg
    {
        public string Que = ""; public float X, Y, Z, Giro; readonly Dictionary<string, string> k = new Dictionary<string, string>();
        public static float Num(string s, float def = 0f) { float f; return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out f) ? f : def; }
        /// <summary>"refri 3.9 4.1 0 abierto dentro=mayo t=\"NO ABRIR\"": nombre, x, z y giro (0 mira al frente, 90 a la derecha). x puede venir como x@altura.</summary>
        public static Arg Leer(string linea)
        {
            List<string> p = new List<string>(); bool com = false; System.Text.StringBuilder s = new System.Text.StringBuilder(); foreach (char c in linea) { if (c == '"') { com = !com; continue; } if (c == ' ' && !com) { if (s.Length > 0) { p.Add(s.ToString()); s.Length = 0; } } else s.Append(c); } if (s.Length > 0) p.Add(s.ToString());
            Arg a = new Arg { Que = p[0] }; int n = 0; for (int i = 1; i < p.Count; i++)
            {
                string v = p[i]; int e = v.IndexOf('='); if (e > 0) { a.k[v.Substring(0, e)] = v.Substring(e + 1); continue; } string v0 = v; float alto = 0f; int ar = v.IndexOf('@'); if (n == 0 && ar > 0) { alto = Num(v.Substring(ar + 1)); v0 = v.Substring(0, ar); }
                float f; if (n < 3 && float.TryParse(v0, NumberStyles.Float, CultureInfo.InvariantCulture, out f)) { if (n == 0) { a.X = f; a.Y = alto; } else if (n == 1) a.Z = f; else a.Giro = f; n++; } else a.k[v] = "si";
            }
            return a;
        }
        public bool Si(string c) { return k.ContainsKey(c); }
        public string T(string c, string def = "") { string v; return k.TryGetValue(c, out v) ? v : def; }
        public float N(string c, float def = 0f) { string v; return k.TryGetValue(c, out v) ? Num(v, def) : def; }
        public int E(string c, int def = 0) { return (int)Math.Round(N(c, def)); }
        public Pinta C(string c, int def, int mat = 0) { string v; return new Pinta(k.TryGetValue(c, out v) ? Rasgos.Hex(v, (uint)def) : (uint)def, mat); }
    }

    /// <summary>Descripción de una maqueta, tal como viene en Resources/Datos/amaneceres.txt.</summary>
    public sealed class Maqueta
    {
        public string Id = "", Titulo = "", Bajada = "", Placa = "", TituloVisita = "", BajadaVisita = "", HoraFija = "";
        /// <summary>La hora del cartel: la de los datos o una de casa, siempre la misma para la misma maqueta.</summary>
        public string Hora { get { if (HoraFija != "") return HoraFija; int h = 7; foreach (char c in Id) h = h * 31 + c; h = (h & 0x7fffffff) % 230 + 565; return (h / 60 > 12 ? h / 60 - 12 : h / 60) + ":" + (h % 60).ToString("00") + (h < 720 ? " AM" : " PM"); } }
         public readonly List<string> Lineas = new List<string>(), Sitios = new List<string>(); readonly Dictionary<string, string> k = new Dictionary<string, string>();
        public Arg Clave(string c, string def) { string v; return Arg.Leer(c + " " + (k.TryGetValue(c, out v) ? v : def)); }
        public bool Tiene(string c) { return k.ContainsKey(c); }
        static readonly string[] Claves = { "piso", "muro", "ventana", "sol", "aire", "luz", "fondo", "camara", "tamano", "relleno", "extras" };

        /// <summary>[id] abre una maqueta; "clave: valor" la configura; "sitio:" dice dónde duerme cada uno; lo demás es un objeto por línea. # comenta.</summary>
        public static Dictionary<string, Maqueta> Leer(string texto, List<Rasgos> rasgos)
        {
            Dictionary<string, Maqueta> r = new Dictionary<string, Maqueta>(); Maqueta m = null; bool amigos = false; foreach (string cruda in (texto ?? "").Replace("\r", "").Split('\n'))
            {
                string l = cruda.Trim(); if (l.Length == 0 || l[0] == '#') continue;
                if (l[0] == '[') { string id = l.Trim('[', ']'); amigos = id == "amigos"; if (!amigos) { m = new Maqueta { Id = id }; r[id] = m; } continue; }
                if (amigos) { Arg a = Arg.Leer(l); if (rasgos != null) rasgos.Add(new Rasgos { Id = a.Que, Peinado = a.T("pelo", "corto"), Pelo = a.C("c", 0x3A2A20).C, Cosa = a.T("cosa"), CosaC = a.C("cc", 0x2B2B33).C, Ancho = a.N("ancho", 1f), Oreja = a.N("orejas", 1f), ConRopa = a.Si("ropa"), Ropa = a.C("ropa", 0).C, Mangas = !a.Si("sinmangas") }); continue; }
                if (m == null) continue; int e = l.IndexOf(':'); string c = e > 0 ? l.Substring(0, e) : ""; string v = e > 0 ? l.Substring(e + 1).Trim() : "";
                if (c == "titulo") m.Titulo = v; else if (c == "bajada") m.Bajada = v; else if (c == "placa") m.Placa = v; else if (c == "hora") m.HoraFija = v; else if (c == "visita") { int b = v.IndexOf('|'); m.TituloVisita = (b >= 0 ? v.Substring(0, b) : v).Trim(); m.BajadaVisita = b >= 0 ? v.Substring(b + 1).Trim() : ""; } else if (c == "sitio") m.Sitios.Add(v); else if (c != "" && Array.IndexOf(Claves, c) >= 0) m.k[c] = v; else m.Lineas.Add(l);
            }
            return r;
        }
    }

    /// <summary>Lo que necesita el shader para la luz. Mismos nombres que en CandeAmanecer.hlsl.</summary>
    public struct LuzEscena { public float[] SolDir, SolCol, Ven, VenB, VenC, Cielo, Piso; public float[][] Luz, LuzC; }

    /// <summary>Una maqueta ya construida: mallas, piezas que se mueven, luces y cámara. Sin Unity y apta para otro hilo.</summary>
    public sealed class Escena
    {
        public Maqueta De; public readonly Barro Fijo = new Barro(), Fondo = new Barro(), Haz = new Barro(); public LuzEscena Luz; public V3 Centro, Heroe; public float A = 4.4f, F = 4.4f, H = 2.5f; public readonly List<string> Faltan = new List<string>();
        float giro = 42f, picado = 25f, dist = 11.9f, fov = 26f, mira = 0.60f; V3 haciaSol; bool aire;

        const int Laminas = 24; const float AnchoLamina = 0.18f;      // el mismo ancho está en AmaHaz

        public static Escena Hacer(Maqueta m, IList<Rasgos> quienes, IList<Rasgos> relleno = null, bool hornear = true)
        {
            Escena e = new Escena { De = m }; e.Armar(quienes, relleno); if (hornear) e.Cocer(); return e;
        }
        static float[] Lin(Pinta p, float k) { return new[] { L(p.C >> 16) * k, L(p.C >> 8) * k, L(p.C) * k, 0f }; }
        static float L(uint b) { return (float)Math.Pow((b & 255) / 255f, 2.2); }

        void Armar(IList<Rasgos> quienes, IList<Rasgos> relleno)
        {
            Barro b = Fijo; Maqueta m = De; Arg t = m.Clave("tamano", ""); A = t.N("x", 4.4f); F = t.N("z", 4.4f); H = t.N("alto", 2.5f); Arg ca = m.Clave("camara", ""); giro = ca.N("giro", giro); picado = ca.N("picado", picado); dist = ca.N("dist", dist); mira = ca.N("mira", mira);
            aire = m.Tiene("aire"); Centro = new V3(A / 2f, mira, F / 2f); Arg ve = m.Clave("ventana", "izq a=2.65 y=1.45 w=1.5 h=1.35 panos=2 filas=2"), so = m.Clave("sol", ""); bool fondo = ve.Si("fondo");
            float el = so.N("alto", aire ? 17f : 29f) * Mate.PI / 180f, az = so.N("giro", aire ? 128f : fondo ? 158f : 114f) * Mate.PI / 180f; V2 dz = Mate.Dir(az - Mate.PI / 2f); // giro 90 = de frente al muro izquierdo, 180 = desde el fondo
            haciaSol = new V3(-Mate.Sen(az) * Mate.Cos(el), Mate.Sen(el), -Mate.Cos(az) * Mate.Cos(el)).Normal;
            float pal = ve.N("palo", 0.028f), va = ve.N("a", 2.65f), vy = ve.N("y", 1.45f), vw = ve.N("w", 1.5f), vh = ve.N("h", 1.35f); int pn = ve.E("panos", 2), pf = ve.E("filas", 2); Pinta sc = so.C("c", aire ? 0xFFC98C : 0xFFCE96);
            Luz.SolDir = new[] { haciaSol.X, haciaSol.Y, haciaSol.Z, so.N("fuerza", aire ? 2.5f : 4.2f) }; Luz.SolCol = Lin(sc, 1f); Luz.SolCol[3] = so.N("polvo", 1f);
            Luz.Ven = new[] { va - vw / 2f, vy - vh / 2f, va + vw / 2f, vy + vh / 2f }; Luz.VenB = new[] { aire ? 0f : fondo ? 2f : 1f, pn, pf, pal }; Luz.VenC = new[] { fondo ? F : 0f, 0f, ve.N("cielo", 1.15f), 0f };
            Arg lu = m.Clave("luz", ""); float am = lu.N("k", aire ? 0.66f : 0.60f); Luz.Cielo = Lin(lu.C("cielo", 0xB4C2E4), am); Luz.Piso = Lin(lu.C("rebote", aire ? 0x9A847C : 0xC29A7A), am * 0.72f);
            Escenario(m, fondo, va, vy, vw, vh, pn, pf, pal, ve.C("marco", 0xF4EEE0), ve.Si("reja"));
            Apretujar(quienes != null ? quienes.Count - m.Sitios.Count : 0); foreach (string l in m.Lineas) { Arg a = Arg.Leer(l); Action<Barro, Arg> f; if (!Objetos.Tabla.TryGetValue(a.Que, out f)) { Faltan.Add(a.Que); continue; } if (Estorba(a)) continue; b.Entra(a.X, a.Y, a.Z, -a.Giro, a.N("cab"), a.N("lad"), a.N("esc", 1f)); f(b, a); b.Sale(); }
            Heroe = Centro; if (m.Sitios.Count > 0) { Arg h0 = Arg.Leer(m.Sitios[0]); Heroe = new V3(h0.X, Math.Max(mira, h0.Y + 0.35f), h0.Z); }
            Acostar(quienes, relleno);
            // el parche de sol en el piso rebota luz tibia
            Luz.Luz = new float[3][]; Luz.LuzC = new float[3][]; int n = 0; if (!aire) { V3 c = fondo ? new V3(va, vy, F) : new V3(0f, vy, va); float k = vy / Math.Max(0.05f, haciaSol.Y); V3 q = c - haciaSol * k; q.X = Mate.Limitar(q.X, 0.5f, A - 0.4f); q.Z = Mate.Limitar(q.Z, 0.4f, F - 0.4f); Luz.Luz[0] = new[] { q.X, 0.35f, q.Z, 3.6f }; Luz.LuzC[0] = Lin(sc, 0.75f * Luz.SolDir[3] / 4.2f); n = 1; }
            foreach (Foco g in b.Focos) if (n < 3) { Luz.Luz[n] = new[] { g.P.X, g.P.Y, g.P.Z, g.Alcance }; Luz.LuzC[n] = Lin(new Pinta(g.Color), g.Fuerza); n++; } for (; n < 3; n++) { Luz.Luz[n] = new float[] { 0, -50, 0, 0.01f }; Luz.LuzC[n] = new float[4]; }
            Fondo_(m); Fijo.Cerrar(); foreach (Pieza p in Fijo.Piezas) p.Malla.Cerrar(); Fondo.Cerrar(); Haz.Cerrar();
        }

        static int MatDe(Arg a, int def)
        {
            foreach (KeyValuePair<string, int> x in nombres) if (a.Si(x.Key)) return x.Value; return def;
        }
        static readonly Dictionary<string, int> nombres = new Dictionary<string, int> { { "liso", Mat.Liso }, { "tablas", Mat.Tablas }, { "baldosa", Mat.Baldosa }, { "alfombra", Mat.Tela }, { "rayas", Mat.Rayas }, { "puntos", Mat.Puntos }, { "ladrillo", Mat.Ladrillo }, { "pasto", Mat.Pasto }, { "concreto", Mat.Concreto }, { "madera", Mat.Madera }, { "cuadros", Mat.Cuadros }, { "tierra", Mat.Tierra }, { "agua", Mat.Agua } };

        void Escenario(Maqueta m, bool alFondo, float va, float vy, float vw, float vh, int pn, int pf, float pal, Pinta marco, bool reja)
        {
            Barro b = Fijo; Arg pi = m.Clave("piso", "tablas c=C08A56"), mu = m.Clave("muro", "liso c=E9D9B4 c2=E9D9B4"); Pinta corte = 0xF6EFE0, base1 = new Pinta(0x5A3A26, Mat.Madera), pp = pi.C("c", 0xC08A56, MatDe(pi, Mat.Tablas));
            // zócalo de madera con su placa de bronce
            b.Caja(A / 2f - 0.02f, -0.36f, F / 2f + 0.02f, A + 0.42f, 0.24f, F + 0.42f, base1, 0.04f); b.Caja(A / 2f - 0.02f, -0.40f, F / 2f + 0.02f, A + 0.54f, 0.07f, F + 0.54f, base1.Por(0.8f), 0.03f); float x0 = aire ? 0f : -0.12f, z1 = aire ? F : F + 0.12f; b.Caja((x0 + A) / 2f, -0.12f, z1 / 2f, A - x0, 0.115f, z1, corte.Por(0.9f), 0.01f);
            string placa = m.Placa; if (placa != "") { float w = Math.Min(2.6f, Letras.Ancho(placa, 0.13f) + 0.3f); b.Caja(A / 2f, -0.335f, -0.205f, w, 0.19f, 0.03f, new Pinta(0xE2B04A, Mat.Metal), 0.012f); b.Texto(placa, A / 2f, -0.300f, -0.2215f, 0.115f, 0x3A2412, w - 0.2f, 0.2f); }
            float g = 0.075f; b.Pano(new V3(0, 0, 0), new V3(A, 0, 0), new V3(0, 0, F), new V3(0, 1, 0), pp, g); if (aire) return;
            Pinta p1 = mu.C("c", 0xE9D9B4, MatDe(mu, Mat.Liso)), p2 = mu.Si("c2") ? mu.C("c2", 0xE9D9B4) : p1, zoc = mu.C("zocalo", 0xF7F1E4); b.TapaAhora = Horno.SoloContacto;
            for (int s = 0; s < 2; s++)
            {
                bool izq = s == 0; float largo = izq ? F : A; V3 u = izq ? new V3(0, 0, 1) : new V3(1, 0, 0), n = izq ? new V3(1, 0, 0) : new V3(0, 0, -1), o = izq ? new V3(0, 0, 0) : new V3(0, 0, F), y = new V3(0, 1, 0); Pinta q = izq ? p1 : p2; bool hoyo = izq != alFondo; float gg = 0.11f;
                if (!hoyo) b.Pano(o, u * largo, y * H, n, q, gg);
                else
                {
                    float a0 = va - vw / 2f, a1 = va + vw / 2f, b0 = vy - vh / 2f, b1 = vy + vh / 2f; b.Pano(o, u * largo, y * b0, n, q, gg); b.Pano(o + y * b1, u * largo, y * (H - b1), n, q, gg); b.Pano(o + y * b0, u * a0, y * vh, n, q, gg); b.Pano(o + u * a1 + y * b0, u * (largo - a1), y * vh, n, q, gg);
                    V3 aden = n * -0.12f; b.Pano(o + u * a0 + y * b0, u * vw, aden, y, marco); b.Pano(o + u * a0 + y * b1, u * vw, aden, y * -1f, marco); b.Pano(o + u * a0 + y * b0, y * vh, aden, u, marco); b.Pano(o + u * a1 + y * b0, y * vh, aden, u * -1f, marco);
                    // lo que se ve afuera: cielo de amanecer y la cordillera
                    b.TapaAhora = Horno.Nada; b.Entra(izq ? new Marco { X = u, Y = y, Z = n * -1f, O = o } : new Marco { X = u, Y = y, Z = n * -1f, O = o }); float zz = 0.115f; Pinta ci = new Pinta(0xBFE0F6, Mat.Cielo), nar = new Pinta(0xFFE2AE, Mat.Cielo);
                    b.Forma(1, 8, (r, v) => new V3(a0 + vw * r, b0 + vh * v, zz), ci, false, new V3(va, vy, 1f), (r, v) => new Pinta(Pinta.Mezcla(0xFFE7B8, 0xA9D3F2, Mate.Suave(v * 1.15f - 0.1f)), Mat.Cielo));
                    float[] cumbres = { 0.20f, 0.34f, 0.27f, 0.45f, 0.36f, 0.52f, 0.33f, 0.40f, 0.24f }; for (int i = 0; i + 1 < cumbres.Length; i++) { float x2 = a0 + vw * i / 8f, x3 = a0 + vw * (i + 1) / 8f; int k = b.Ver(new V3(x2, b0, zz - 0.004f), new V3(0, 0, -1), new Pinta(0xB98FA8, Mat.Cielo)); b.Ver(new V3(x2, b0 + vh * cumbres[i], zz - 0.004f), new V3(0, 0, -1), new Pinta(0xE9B9AE, Mat.Cielo)); b.Ver(new V3(x3, b0 + vh * cumbres[i + 1], zz - 0.004f), new V3(0, 0, -1), new Pinta(0xE9B9AE, Mat.Cielo)); b.Ver(new V3(x3, b0, zz - 0.004f), new V3(0, 0, -1), new Pinta(0xB98FA8, Mat.Cielo)); b.Cuad(k, k + 1, k + 2, k + 3); }
                    if (reja) { Pinta fe = new Pinta(0x4A4E57, Mat.Metal); for (int i = 1; i < pn; i++) b.Palo(a0 + vw * i / pn, b0, 0.04f, a0 + vw * i / pn, b1, 0.04f, pal, fe, 8); for (int i = 1; i < pf; i++) b.Palo(a0, b0 + vh * i / pf, 0.04f, a1, b0 + vh * i / pf, 0.04f, pal, fe, 8); }
                    else for (int i = 0; i <= pn; i++) { float xx = a0 + vw * i / pn; b.Caja(xx, b0, 0.05f, pal * 2f, vh, 0.045f, marco, 0.006f); if (i <= pf) { float yy = b0 + vh * i / pf; b.Caja(va, yy - pal, 0.05f, vw, pal * 2f, 0.045f, marco, 0.006f); } }
                    b.TapaAhora = Horno.SoloContacto; float an = 0.075f; b.Caja(a0 - an / 2f, b0 - 0.02f, -0.012f, an, vh + 0.04f + an, 0.03f, marco); b.Caja(a1 + an / 2f, b0 - 0.02f, -0.012f, an, vh + 0.04f + an, 0.03f, marco); b.Caja(va, b1, -0.014f, vw + an * 2f, an, 0.034f, marco); b.Caja(va, b0 - 0.05f, -0.05f, vw + 0.26f, 0.05f, 0.15f, marco); b.Sale();
                }
                b.Pano(izq ? new V3(-0.12f, H, 0) : new V3(-0.12f, H, F), izq ? new V3(0.12f, 0, 0) : new V3(A + 0.12f, 0, 0), izq ? new V3(0, 0, F) : new V3(0, 0, 0.12f), y, corte); if (izq) b.Pano(new V3(-0.12f, -0.005f, 0), new V3(0.12f, 0, 0), y * (H + 0.005f), new V3(0, 0, -1), corte); else b.Pano(new V3(A, -0.005f, F), new V3(0, 0, 0.12f), y * (H + 0.005f), new V3(1, 0, 0), corte);
                if (izq) b.Caja(0.012f, 0f, F / 2f, 0.024f, 0.10f, F, zoc, 0.006f); else b.Caja(A / 2f, 0f, F - 0.012f, A, 0.10f, 0.024f, zoc, 0.006f);
            }
            b.TapaAhora = Horno.TapaTodo;
            // haz de luz: láminas de frente a la cámara; el shader las recorta con el dibujo de la ventana
            V3 cen = alFondo ? new V3(va, vy, F) : new V3(0f, vy, va); cen = cen - haciaSol * (0.5f * vy / haciaSol.Y); Pinta hz = new Pinta(0xFFFFFF, 0, 0.115f * Luz.SolCol[3]); for (int i = 0; i < Laminas; i++) { Haz.Entra(Marco.De(cen, -giro, picado)); Haz.Lamina(0f, 0f, 2.1f - i * AnchoLamina, 6.4f, 5f, hz); Haz.Sale(); }
            // polvo flotando en el haz
            Azar az = new Azar(m.Id.Length * 977 + 13); for (int i = 0; i < 90; i++) { float f = az.F(), h2 = az.F(), l = az.Entre(0.3f, 3.6f), s = az.Entre(0.006f, 0.013f); V3 o = (alFondo ? new V3(va - vw / 2f + vw * f, vy - vh / 2f + vh * h2, F) : new V3(0f, vy - vh / 2f + vh * h2, va - vw / 2f + vw * f)) - haciaSol * l; if (o.Y < 0.03f) continue; Haz.Entra(Marco.De(o, -giro, 20f)); Pinta q = new Pinta(0xFFF4D8, 1, 0.6f); int k = Haz.Ver(new V3(-s, 0, 0), new V3(0, 0, -1), q); Haz.Ver(new V3(0, s, 0), new V3(0, 0, -1), q); Haz.Ver(new V3(s, 0, 0), new V3(0, 0, -1), q); Haz.Ver(new V3(0, -s, 0), new V3(0, 0, -1), q); Haz.Cuad(k, k + 1, k + 2, k + 3); Haz.Sale(); }
        }

        // ---------- los que no caben ----------
        struct Hueco { public V3 P; public float Giro; public string Pose; }
        readonly List<Hueco> huecos = new List<Hueco>(); readonly List<V2> corridos = new List<V2>(); static readonly string[] Planos = { "alfombra", "suelo", "solera", "charco", "papeles", "cartas", "cables", "felpudo", "piedras", "boleta", "puente", "paradero", "barrotes", "arbol", "litera", "cama", "sillon", "banca", "reposera", "tina", "pajaritos" };
        /// <summary>Más gente que camas: duermen en fila en el piso, con los pies hacia la cámara, y si no alcanza, otra fila encima. extras: x, z, y, giro y paso de la fila.</summary>
        void Apretujar(int n)
        {
            if (n <= 0) return; Arg e = De.Clave("extras", ""); float x = e.N("x", A * 0.63f), z = e.N("z", F * 0.31f), y = e.N("y", 0.02f), g = e.N("giro", giro), paso = e.N("paso", 0.80f); V2 d = Mate.Dir((90f - g) * Mate.PI / 180f); float[] lado = { 0f, 1f, -1f, 0.5f, -0.5f, 1.4f, 0f }; string[] pose = { "estrella", "lado", "piso", "estrella", "piso", "estrella", "guata" };
            for (int i = 0; i < n && i < 7; i++) { int piso = i < 3 ? 0 : i < 6 ? 1 : 2; float k = lado[i] * paso; huecos.Add(new Hueco { P = new V3(x + d.X * k, y + piso * 0.30f, z + d.Z * k), Giro = g + (i % 2 == 0 ? 1f : -1f) * (6f + 9f * piso), Pose = pose[i] }); }
        }
        /// <summary>Lo que estaba donde ahora duerme alguien se corre (no se dibuja), junto con lo que tenía encima.</summary>
        bool Estorba(Arg a)
        {
            if (huecos.Count == 0 || a.Y > 1.05f || Array.IndexOf(Planos, a.Que) >= 0) return false; V2 p = new V2(a.X, a.Z); float suelo = huecos[0].P.Y + 0.06f; if (a.Y > suelo) { foreach (V2 c in corridos) if ((c - p).Largo < 0.62f) return true; return false; }
            foreach (Hueco h in huecos) { V2 e = Mate.Dir(-h.Giro * Mate.PI / 180f); for (int k = -1; k <= 1; k++) if ((new V2(h.P.X, h.P.Z) + e * (k * 0.62f) - p).Largo < 0.48f) { corridos.Add(p); return true; } } return false;
        }

        /// <summary>Reparte a los monitos en los sitios. Los que no caben duermen en el piso.</summary>
        void Acostar(IList<Rasgos> quienes, IList<Rasgos> relleno)
        {
            List<string> s = De.Sitios; int n = quienes != null ? quienes.Count : 0; for (int i = 0; i < n; i++)
            {
                if (i < s.Count) { Sitio(s[i], quienes[i], i); continue; } int k = i - s.Count; if (k >= huecos.Count) break; Hueco h = huecos[k]; Fijo.Entra(h.P.X, h.P.Y, h.P.Z, -h.Giro); Dormilon.Poner(Fijo, quienes[i], h.Pose, i * 0.31f, null, 1f, false); Fijo.Sale();
            }
            if (relleno == null) return; Arg r = De.Clave("relleno", ""); int hasta = r.E("n", 0); for (int i = n, j = 0; i < s.Count && i < hasta && j < relleno.Count; i++, j++) Sitio(s[i], relleno[j], i);
        }
        void Sitio(string l, Rasgos r, int i)
        {
            Arg a = Arg.Leer(l); Fijo.Entra(a.X, a.Y, a.Z, -a.Giro, a.N("cab"), a.N("lad"), a.N("esc", 1f)); bool m = a.Si("manta") || a.Que == "saco"; if (a.Si("cosa")) r = r.Con(a.T("cosa")); Dormilon.Poner(Fijo, r, a.Que, i * 0.31f + 0.07f, m ? (Pinta?)a.C("manta", 0x4E7FA8, a.Si("cuadros") ? Mat.Cuadros : a.Si("puntos") ? Mat.Puntos : Mat.Tela) : null, a.N("cama", 1f), i == 0, a.T("zzz", "Z"), a.Si("ko")); Fijo.Sale();
        }

        void Fondo_(Maqueta m)
        {
            // piso infinito: oscuro cerca, alba al fondo, y la sombra blanda de la maqueta
            Arg f = m.Clave("fondo", ""); uint cerca = f.C("cerca", 0x2A3352).C, medio = f.C("medio", 0x7D6A8E).C, lejos = f.C("lejos", 0xF2B98C).C; float g = giro * Mate.PI / 180f; V2 d = new V2(-Mate.Sen(g), Mate.Cos(g)); float a = A / 2f + 0.3f, z = F / 2f + 0.3f; Fondo.TapaAhora = Horno.Nada;
            Fondo.Entra(A / 2f, -0.41f, F / 2f); Fondo.Forma(64, 40, (u, v) => { V2 e = Mate.Dir(u * Mate.DosPI); float r = 0.02f + 46f * v * v * v + 5.5f * v; return new V3(e.X * r, 0f, e.Z * r); }, new Pinta(0, Mat.Cielo), true, null, (u, v) => { V2 e = Mate.Dir(u * Mate.DosPI); float r = 0.02f + 46f * v * v * v + 5.5f * v; V2 p = e * r; float k = V2.Punto(p, d); uint c = k < 4f ? Pinta.Mezcla(cerca, medio, Mate.Suave((k + 7f) / 11f)) : Pinta.Mezcla(medio, lejos, Mate.Suave((k - 4f) / 11f)); float q = new V2(Math.Max(0f, Math.Abs(p.X) - a), Math.Max(0f, Math.Abs(p.Z) - z)).Largo; return new Pinta(Pinta.Mezcla(0x0B0A14, c, 0.22f + 0.78f * Mate.Suave(q / 1.7f)), Mat.Cielo); }); Fondo.Sale();
        }

        /// <summary>Hornea las sombras. Es lo que demora: conviene otro hilo.</summary>
        public void Cocer()
        {
            Horno h = new Horno(); h.Sumar(Fijo, Marco.Suelto); foreach (Pieza p in Fijo.Piezas) if (!p.Aire && p.Desde <= 0f) h.Sumar(p.Malla, p.Base); h.Armar(); h.Hornear(Fijo, Marco.Suelto, haciaSol); foreach (Pieza p in Fijo.Piezas) if (!p.Aire) h.Hornear(p.Malla, p.Base, haciaSol, p.Anim == "cabeza" || p.Anim == "despierta" ? 0.32f : 1.1f);
        }

        /// <summary>Capas de pelo para todo lo que es de peluche. Una sola vez, después de Cocer.</summary>
        public void Pelaje(int capas) { Fijo.Pelaje(capas); foreach (Pieza p in Fijo.Piezas) p.Malla.Pelaje(capas); }

        /// <summary>Cámara a k = 0..1 de la escena: se acerca y gira muy lento. corre: cuánto se corre la maqueta hacia la derecha de la pantalla, en metros.</summary>
        public void Camara(float k, float corre, out V3 ojo, out V3 meta, out float campo)
        {
            float s = Mate.Suave(k) * 0.5f + k * 0.5f, g = (giro + Mate.Mezcla(-6f, 6f, s)) * Mate.PI / 180f, p = (picado + Mate.Mezcla(3.0f, -1.5f, s)) * Mate.PI / 180f, d = dist * Mate.Mezcla(1.20f, 0.93f, s); V2 h = new V2(Mate.Sen(g), -Mate.Cos(g)); V2 der = new V2(Mate.Cos(g), Mate.Sen(g)); V3 lado = new V3(-der.X * corre, 0f, -der.Z * corre);
            meta = Centro + (Heroe - Centro) * (0.34f * s) + lado; ojo = meta + new V3(h.X * Mate.Cos(p) * d, Mate.Sen(p) * d, h.Z * Mate.Cos(p) * d); campo = fov;
        }
        public float Giro(float k) { float s = Mate.Suave(k) * 0.5f + k * 0.5f; return giro + Mate.Mezcla(-6f, 6f, s); }
    }
}
