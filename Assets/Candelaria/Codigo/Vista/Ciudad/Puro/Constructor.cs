using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Capas de cada celda. Suelo se ve siempre; Cuerpo hasta media distancia; Detalle solo cerca; Lejos reemplaza a Cuerpo y Arbol.</summary>
    public enum Nivel { Suelo = 0, Cuerpo = 1, Detalle = 2, Arbol = 3, Lejos = 4 }
    public sealed class CeldaC { public const int Niveles = 5; public V2 Min; public int Ix, Iz; public readonly Malla[] M = { new Malla(), new Malla(), new Malla(), new Malla(), new Malla() }; public Malla this[Nivel n] { get { return M[(int)n]; } } }

    /// <summary>Foco de la calle o luz de un letrero: alimenta el mapa de luz y las luces de verdad.</summary>
    public struct FocoC { public V3 Pos; public uint Color; public float Radio, Fuerza; public int Zona; }
    /// <summary>Hoja de una reja: malla propia para poder animarla.</summary>
    public sealed class RejaC { public int Casa; public V3 Pos; public float Rumbo; public Malla Izq = new Malla(), Der = new Malla(); public float Hoja; }

    /// <summary>Junta todo el pueblo en mallas por celda. Corre entero fuera del hilo principal.</summary>
    public sealed class Constructor
    {
        public const float LadoCelda = 64f; public const int Zonas = 16;
        public readonly Plano Pl; public readonly Suelo Piso; public readonly List<CeldaC> Celdas = new List<CeldaC>(); public readonly List<FocoC> Focos = new List<FocoC>(); public readonly List<RejaC> Rejas = new List<RejaC>(); public Malla Fondo = new Malla();
        readonly CeldaC[] rej; readonly int nx, nz; readonly V2 o;
        public Constructor(Plano p)
        {
            Pl = p; Piso = new Suelo(p); int x0 = (int)Math.Floor((p.Min.X - 40f) / LadoCelda), z0 = (int)Math.Floor((p.Min.Z - 40f) / LadoCelda), x1 = (int)Math.Ceiling((p.Max.X + 40f) / LadoCelda), z1 = (int)Math.Ceiling((p.Max.Z + 40f) / LadoCelda); nx = x1 - x0; nz = z1 - z0; o = new V2(x0 * LadoCelda, z0 * LadoCelda); rej = new CeldaC[nx * nz];
            for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) { CeldaC c = new CeldaC { Min = o + new V2(x * LadoCelda, z * LadoCelda), Ix = x, Iz = z }; rej[z * nx + x] = c; Celdas.Add(c); }
        }
        /// <summary>0..1 mientras corre Todo.</summary>
        public volatile float Avance;
        public CeldaC En(V2 p) { return rej[Mate.Limitar((int)((p.Z - o.Z) / LadoCelda), 0, nz - 1) * nx + Mate.Limitar((int)((p.X - o.X) / LadoCelda), 0, nx - 1)]; }
        /// <summary>Zona eléctrica 0..15 (el pueblo partido en 4x4): sirve para cortar la luz por sectores.</summary>
        public int ZonaLuz(V2 p) { return ZonaLuz(p, Pl.Min, Pl.Max); }
        public static int ZonaLuz(V2 p, V2 min, V2 max) { return Mate.Limitar((int)((p.Z - min.Z) / (max.Z - min.Z) * 4f), 0, 3) * 4 + Mate.Limitar((int)((p.X - min.X) / (max.X - min.X) * 4f), 0, 3); }

        // --- quién ocupa cada lugar, para no poner ventanas contra un muro vecino ni postes dentro de una casa ---
        readonly Dictionary<int, List<ObraP>> donde = new Dictionary<int, List<ObraP>>();
        static int Clave(float x, float z) { return ((int)Math.Floor(x / 24f) + 4096) * 8192 + (int)Math.Floor(z / 24f) + 4096; }
        void Indexar() { foreach (ObraP e in Pl.Obras) { if (!e.Construccion) continue; float r = e.Tam.Largo * 0.5f; for (float x = e.Pos.X - r; x < e.Pos.X + r + 24f; x += 24f) for (float z = e.Pos.Z - r; z < e.Pos.Z + r + 24f; z += 24f) { int k = Clave(x, z); List<ObraP> l; if (!donde.TryGetValue(k, out l)) donde[k] = l = new List<ObraP>(); if (!l.Contains(e)) l.Add(e); } } }
        public bool HayObra(V2 p) { List<ObraP> l; if (!donde.TryGetValue(Clave(p.X, p.Z), out l)) return false; foreach (ObraP e in l) { V2 d = p - e.Pos, f = Mate.Dir(e.Rot); if (Math.Abs(V2.Punto(d, f)) < e.Tam.Z * 0.5f && Math.Abs(V2.Punto(d, f.Derecha)) < e.Tam.X * 0.5f) return true; } return false; }

        /// <summary>Altura del suelo donde se apoya algo (cerros y lomo de los puentes).</summary>
        public float Apoyo(V2 p) { return Piso.Campos.Cerro(p); }
        float Vereda(V2 p) { float a, v; Piso.Campos.Calles(p, out a, out v); return a > 0f && v < 0f ? Cotas.Vereda : 0f; }

        public void Todo()
        {
            Indexar(); Taller t = new Taller(this);
            foreach (EstacionP e in Pl.Estacionamientos) { Piso.Zonas.Add(new Zona(Geo.Rect(e.Pos, e.Tam, e.Rot), Pinta.De(Tinta.H(0x4f565d), Capas.Asfalto), 0.004f)); t.Estacionamiento(e); }
            foreach (AreaP a in Pl.Parques) Piso.Zonas.Add(new Zona(a.Contorno, Pinta.De(a.Tipo == "golf" ? Tinta.H(0x6fa24a) : a.Tipo == "plaza" ? Tinta.H(0x7d9a4e) : Suelo.ColPasto, Capas.Pasto), 0f));
            foreach (ObraP e in Pl.Obras) if (e.Estilo == "relleno") t.Relleno(e); else if (e.Tipo == "casa_amigo") t.CasaDeAmigo(e); else t.Lugar(e);
            Avance = 0.35f; foreach (MuroP m in Pl.Muros) t.Muro(m);
            foreach (AutoP a in Pl.Autos) t.Auto(a);
            foreach (ArbolP a in Pl.Arboles) t.Arbol(a, Apoyo(a.Pos));
            Azar ro = new Azar(18); foreach (CerroP c in Pl.Cerros) { Caja2 k = new Caja2(c.Contorno); int n = (int)((k.B.X - k.A.X) * (k.B.Z - k.A.Z) / 260f); for (int i = 0; i < n; i++) { V2 p = new V2(ro.Entre(k.A.X, k.B.X), ro.Entre(k.A.Z, k.B.Z)); float d = -Geo.DistPoligono(c.Contorno, p), a, v; Piso.Campos.Calles(p, out a, out v); if (d < 3f || v < 2f || p.X < Pl.Min.X || p.X > Pl.Max.X || p.Z < Pl.Min.Z || p.Z > Pl.Max.Z || CercaSendero(p, 3.5f)) continue; t.Roca(p, Apoyo(p) - 0.15f, ro.Prob(0.2f) ? ro.Entre(1.4f, 2.8f) : ro.Entre(0.45f, 1.1f)); } }
            foreach (MuebleP o in Pl.Muebles) t.Mueble(o, Apoyo(o.Pos) + Vereda(o.Pos));
            foreach (PuenteP p in Pl.Puentes) t.Puente(p);
            Avance = 0.6f; foreach (CeldaC c in Celdas) Piso.Hacer(c[Nivel.Suelo], c.Min); Avance = 0.85f;
            for (int i = 0; i < Pl.Calles.Count; i++) t.Marcas(Pl.Calles[i], i); foreach (V2 p in Pl.Cruces) t.Cruce(p);
            Calle(t); V2 fin = o + new V2(nx * LadoCelda, nz * LadoCelda); Horizonte.Hacer(Fondo, o, fin); Luz = new MapaLuz(o, fin, Focos); Luz.Pintar(null); foreach (CeldaC c in Celdas) foreach (Malla m in c.M) m.Cerrar(); Avance = 1f;
        }
        public MapaLuz Luz;
        bool CercaSendero(V2 p, float r) { float t; foreach (CalleP c in Pl.Calles) if (!c.Rodada) for (int i = 1; i < c.Pts.Count; i++) if (Mate.DistSegmento(p, c.Pts[i - 1], c.Pts[i], out t) < r) return true; return false; }
        /// <summary>Lo que no viene en el mapa: cables entre postes, señales, grifos, maceteros, tapas de alcantarilla.</summary>
        void Calle(Taller t)
        {
            // cables: une postes seguidos de la misma vereda
            Dictionary<int, List<KeyValuePair<float, V2>>> filas = new Dictionary<int, List<KeyValuePair<float, V2>>>(); V2 a, d; int c;
            foreach (MuebleP o in Pl.Muebles) { if (o.Tipo != "poste" || !Piso.Campos.Cerca(o.Pos, out a, out d, out c)) continue; CalleP k = Pl.Calles[c]; float s = 0, mejor = 1e9f, sm = 0; int lado = 0; for (int i = 1; i < k.Pts.Count; i++) { float u, q = Mate.DistSegmento(o.Pos, k.Pts[i - 1], k.Pts[i], out u), l = V2.Dist(k.Pts[i - 1], k.Pts[i]); if (q < mejor) { mejor = q; sm = s + u * l; lado = V2.Punto(o.Pos - k.Pts[i - 1], (k.Pts[i] - k.Pts[i - 1]).Derecha) > 0 ? 1 : 0; } s += l; } int cl = c * 2 + lado; List<KeyValuePair<float, V2>> f; if (!filas.TryGetValue(cl, out f)) filas[cl] = f = new List<KeyValuePair<float, V2>>(); f.Add(new KeyValuePair<float, V2>(sm, o.Pos)); }
            foreach (KeyValuePair<int, List<KeyValuePair<float, V2>>> f in filas) { List<KeyValuePair<float, V2>> l = f.Value; l.Sort((x, y) => x.Key.CompareTo(y.Key)); for (int i = 1; i < l.Count; i++) { V2 p = l[i - 1].Value, q = l[i].Value; float dd = V2.Dist(p, q); if (dd > 70f || dd < 8f) continue; t.Cables(p.Con(Alto(p)), q.Con(Alto(q)), (q - p).Normal); } }
            // señales en las esquinas, una por cruce
            foreach (V2 p in Pl.Cruces)
            {
                List<int> cs = new List<int>(); List<V2> ds = new List<V2>(); for (int i = 0; i < Pl.Calles.Count; i++) { CalleP k = Pl.Calles[i]; if (!k.Rodada) continue; for (int j = 0; j < k.Pts.Count; j++) if (V2.Dist2(k.Pts[j], p) < 1f) { cs.Add(i); ds.Add((k.Pts[Math.Min(j + 1, k.Pts.Count - 1)] - k.Pts[Math.Max(j - 1, 0)]).Normal); break; } } if (cs.Count < 2) continue;
                CalleP A = Pl.Calles[cs[0]], B = Pl.Calles[cs[1]]; V2 e = (ds[0] + ds[1] * (V2.Cruz(ds[0], ds[1]) > 0 ? 1f : -1f)).Normal; for (float r = 6f; r < 20f; r += 0.5f) { V2 q = p + e * r; float fa, fv; Piso.Campos.Calles(q, out fa, out fv); if (fa < 0.55f) continue; if (fv > -0.3f || HayObra(q)) break; t.En(q, 0f, Cotas.Vereda); t.SenalCalle(Corto(A.Nombre), Mate.Rumbo(ds[0]) + Mate.PI * 0.5f, Corto(B.Nombre), Mate.Rumbo(ds[1]) + Mate.PI * 0.5f); break; }
                if (A.Avenida != B.Avenida) { int m = A.Avenida ? 1 : 0; CalleP menor = Pl.Calles[cs[m]], mayor = Pl.Calles[cs[1 - m]]; for (int s = -1; s <= 1; s += 2) { V2 dir = ds[m] * s, q = p + dir * (mayor.Ancho * 0.5f + mayor.Vereda * 0.5f + 1.2f) - dir.Derecha * (menor.Ancho * 0.5f + 0.5f); float fa, fv; Piso.Campos.Calles(q, out fa, out fv); if (fa < 0.2f || fv > 0f || HayObra(q) || Lejos(p + dir * 12f, menor)) continue; t.En(q, Mate.Rumbo(dir), Cotas.Vereda); t.SenalPare(); } }
            }
            // adornos repetidos a lo largo de cada calle
            Azar az = new Azar(4107); for (int i = 0; i < Pl.Calles.Count; i++)
            {
                CalleP k = Pl.Calles[i]; if (!k.Rodada) continue; for (int j = 1; j < k.Pts.Count; j++)
                {
                    V2 u = (k.Pts[j] - k.Pts[j - 1]).Normal; float l = V2.Dist(k.Pts[j], k.Pts[j - 1]); for (float s = 9f; s < l - 6f; s += az.Entre(15f, 34f))
                    {
                        V2 e = k.Pts[j - 1] + u * s; float y = Piso.Campos.Puente(e); if (y > 0.01f || Piso.Campos.CercaPuente(e, 3f)) continue; if (az.Prob(0.45f)) t.Alcantarilla(e + u.Derecha * az.Entre(-2f, 2f), 0.012f); if (Piso.Campos.Otras(e, i) < 9f) continue; int lado = az.Prob(0.5f) ? 1 : -1; V2 q = e + u.Derecha * (lado * (k.Ancho * 0.5f + 0.62f)); if (Ocupado(q, 2.6f)) continue; float rum = Mate.Rumbo(u.Derecha * -lado); string est = Pl.EstiloEn(e);
                        t.En(q, rum, Cotas.Vereda); if (az.Prob(0.30f)) t.Grifo(); else if (est != "barrio" && est != "parcelas" && az.Prob(0.5f)) { t.En(e + u.Derecha * (lado * (k.Ancho * 0.5f + 0.75f)), rum, Cotas.Vereda); t.Macetero(); } t.Fin();
                    }
                }
            }
        }
        static string Corto(string n) { return n.Replace("Bernardo Larraín Cotapos", "B. Larraín Cotapos").Replace("Costanera San Josemaría Escrivá", "Costanera Escrivá").Replace("Camino San Francisco de Asís", "San Francisco de Asís").ToUpperInvariant(); }
        /// <summary>Un paradero pegado a la fachada: ahí el toldo le quedaría encima.</summary>
        public bool HayParadero(V2 p, float r) { foreach (MuebleP o in Pl.Muebles) if (o.Tipo == "paradero" && V2.Dist2(o.Pos, p) < r * r) return true; return false; }
        bool Lejos(V2 p, CalleP c) { float t; for (int i = 1; i < c.Pts.Count; i++) if (Mate.DistSegmento(p, c.Pts[i - 1], c.Pts[i], out t) < 2f) return false; return true; }
        bool Ocupado(V2 p, float r) { foreach (MuebleP o in Pl.Muebles) if (V2.Dist2(o.Pos, p) < r * r) return true; foreach (ObraP e in Pl.Obras) if (e.Estilo != "relleno" && (V2.Dist2(e.Entrada, p) < 36f || e.Apodo != "" && V2.Dist2(e.Reja, p) < 36f)) return true; return false; }
        static float Alto(V2 p) { return 7.8f; }
    }
}
