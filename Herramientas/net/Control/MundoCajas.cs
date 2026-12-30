using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Suelo plano con cajas derechas: lo justo para meter la cámara en líos. Las cajas tapan la vista y se puede estar arriba de ellas.</summary>
    sealed class MundoCajas : IMundo
    {
        public struct Caja { public V3 A, B; public bool Tiene(V3 p, float r) { return p.X > A.X - r && p.X < B.X + r && p.Y > A.Y - r && p.Y < B.Y + r && p.Z > A.Z - r && p.Z < B.Z + r; } }
        readonly MundoPlano plano = new MundoPlano(); public readonly List<Caja> Cajas = new List<Caja>(); public int Preguntas;
        public MundoCajas Con(float x0, float y0, float z0, float x1, float y1, float z1) { Cajas.Add(new Caja { A = new V3(x0, y0, z0), B = new V3(x1, y1, z1) }); return this; }
        public bool Metida(V3 p, float r) { foreach (Caja c in Cajas) if (c.Tiene(p, r)) return true; return false; }
        public bool Ve(V3 a, V3 b)
        {
            Preguntas++; V3 d = b - a; foreach (Caja c in Cajas) { float t0 = 0f, t1 = 1f; if (Eje(a.X, d.X, c.A.X, c.B.X, ref t0, ref t1) && Eje(a.Y, d.Y, c.A.Y, c.B.Y, ref t0, ref t1) && Eje(a.Z, d.Z, c.A.Z, c.B.Z, ref t0, ref t1)) return false; } return true;
        }
        static bool Eje(float p, float d, float a, float b, ref float t0, ref float t1) { if (Math.Abs(d) < 1e-6f) return p > a && p < b; float x = (a - p) / d, y = (b - p) / d; if (x > y) { float t = x; x = y; y = t; } if (x > t0) t0 = x; if (y < t1) t1 = y; return t0 < t1; }
        public float Suelo(float x, float z, float y) { float r = 0f; foreach (Caja c in Cajas) if (x >= c.A.X && x <= c.B.X && z >= c.A.Z && z <= c.B.Z && c.B.Y <= y + Reglas.Escalon && c.B.Y > r) r = c.B.Y; return r; }
        /// <summary>Empuja al cuerpo afuera de las cajas, para poder pasear a alguien.</summary>
        public V3 Mover(V3 p, V3 d, float r, float h, out Choque c)
        {
            c = new Choque(); V3 q = p + d; for (int v = 0; v < 4; v++) foreach (Caja k in Cajas)
                {
                    if (q.Y + h <= k.A.Y || q.Y + Reglas.Escalon >= k.B.Y) continue; float x = Mate.Limitar(q.X, k.A.X, k.B.X), z = Mate.Limitar(q.Z, k.A.Z, k.B.Z), dx = q.X - x, dz = q.Z - z, l = (float)Math.Sqrt(dx * dx + dz * dz); if (l >= r) continue; c.Muro = true;
                    if (l > 1e-4f) { q.X = x + dx / l * r; q.Z = z + dz / l * r; } else { float a = q.X - k.A.X, b = k.B.X - q.X, e = q.Z - k.A.Z, f = k.B.Z - q.Z, m = Math.Min(Math.Min(a, b), Math.Min(e, f)); if (m == a) q.X = k.A.X - r; else if (m == b) q.X = k.B.X + r; else if (m == e) q.Z = k.A.Z - r; else q.Z = k.B.Z + r; }
                }
            return q;
        }
        public bool Libre(V3 p, float r, float h) { foreach (Caja k in Cajas) { if (p.Y + h <= k.A.Y || p.Y >= k.B.Y) continue; float dx = p.X - Mate.Limitar(p.X, k.A.X, k.B.X), dz = p.Z - Mate.Limitar(p.Z, k.A.Z, k.B.Z); if (dx * dx + dz * dz < r * r) return false; } return true; }

        public IList<Lugar> Lugares { get { return plano.Lugares; } }
        public IList<CasaAmigo> Casas { get { return plano.Casas; } }
        public IList<V3> Bancas { get { return plano.Bancas; } }
        public V2 Min { get { return plano.Min; } }
        public V2 Max { get { return plano.Max; } }
        public Lugar BuscarLugar(string id) { return plano.BuscarLugar(id); }
        public CasaAmigo BuscarCasa(string a) { return plano.BuscarCasa(a); }
        public bool Ruta(V2 de, V2 a, List<V2> p, ModoRuta m) { return plano.Ruta(de, a, p, m); }
        public V2 Caminable(V2 p) { return p; }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return plano.PuntoCalle(az, c, min, max); }
        public V2 PuntoAuto(V2 p, out float r) { return plano.PuntoAuto(p, out r); }
        public bool RutaAuto(V2 de, V2 a, List<V2> p) { return plano.RutaAuto(de, a, p); }
        public TipoSuelo Tipo(float x, float z) { return TipoSuelo.Asfalto; }
        public bool EnRio(float x, float z) { return false; }
        public bool SoloAuto(float x, float z) { return false; }
        public void AbrirReja(int c, bool a) { }
        public bool RejaAbierta(int c) { return false; }
        public void CortarPuente(int i, bool c) { }
        public bool PuenteCortado(int i) { return false; }
        public int Puentes { get { return 0; } }
    }
}
