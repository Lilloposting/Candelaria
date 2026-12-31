using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// El pueblo más el interior de Candelaria, que vive bajo tierra (MedidasHub.Piso) en el mismo x/z de la disco. Lo que pasa adentro lo resuelve con las cajas de MedidasHub;
    /// todo lo demás se lo pasa al mundo de verdad. La sala y el cliente usan la misma envoltura, para que la predicción choque igual.
    /// Las consultas sin altura (Caminable, Ruta, Tipo, EnRio…) siempre hablan del pueblo: adentro se usa RutaHub.
    /// </summary>
    public sealed class MundoConHub : IMundo
    {
        /// <summary>El mapa de verdad.</summary>
        public readonly IMundo Pueblo;
        /// <summary>Centro de la sala en el mundo.</summary>
        public readonly V2 Centro;
        public MundoConHub(IMundo pueblo) { Pueblo = pueblo; Centro = Medio(pueblo); }
        public static V2 Medio(IMundo m) { Lugar l = m.BuscarLugar("candelaria"); return l != null ? l.Pos : new V2(0, 0); }

        /// <summary>true si ese punto está adentro de la disco (y no en otro interior que alguien ponga más abajo).</summary>
        public bool Adentro(float x, float y, float z)
        {
            return y > MedidasHub.Piso - 2f && y < MedidasHub.Piso + MedidasHub.Alto + 1f && Math.Abs(x - Centro.X) < MedidasHub.MedioX + 2f && Math.Abs(z - Centro.Z) < MedidasHub.MedioZ + 2f;
        }

        public float Suelo(float x, float z, float y)
        {
            if (!Adentro(x, y, z)) return Pueblo.Suelo(x, z, y); float lx = x - Centro.X, lz = z - Centro.Z, ly = y - MedidasHub.Piso + Reglas.Escalon, r = 0f;
            foreach (CajaHub c in MedidasHub.Solidos) if (c.Y1 <= ly && c.Y1 > r && lx >= c.X0 && lx <= c.X1 && lz >= c.Z0 && lz <= c.Z1) r = c.Y1; return MedidasHub.Piso + r;
        }

        public V3 Mover(V3 pos, V3 delta, float radio, float alto, out Choque choque)
        {
            if (!Adentro(pos.X, pos.Y, pos.Z)) return Pueblo.Mover(pos, delta, radio, alto, out choque);
            choque = new Choque(); float x = pos.X - Centro.X + delta.X, z = pos.Z - Centro.Z + delta.Z, y = pos.Y + delta.Y, ly = y - MedidasHub.Piso;
            if (ly + alto > MedidasHub.Alto) { ly = MedidasHub.Alto - alto; y = MedidasHub.Piso + ly; choque.Techo = true; }
            for (int v = 0; v < 3; v++)
            {
                bool toco = false;
                foreach (CajaHub c in MedidasHub.Solidos)
                {
                    if (c.Y1 <= ly + Reglas.Escalon || c.Y0 >= ly + alto) continue;
                    float cx = Mate.Limitar(x, c.X0, c.X1), cz = Mate.Limitar(z, c.Z0, c.Z1), dx = x - cx, dz = z - cz, d2 = dx * dx + dz * dz; if (d2 >= radio * radio) continue;
                    V2 n; if (d2 > 1e-8f) { float d = (float)Math.Sqrt(d2); n = new V2(dx / d, dz / d); x = cx + n.X * radio; z = cz + n.Z * radio; }
                    else
                    {   // quedó adentro: sale por el lado más corto
                        float o = x - c.X0, e = c.X1 - x, s = z - c.Z0, t = c.Z1 - z, m = Math.Min(Math.Min(o, e), Math.Min(s, t));
                        if (m == o) { n = new V2(-1, 0); x = c.X0 - radio; } else if (m == e) { n = new V2(1, 0); x = c.X1 + radio; } else if (m == s) { n = new V2(0, -1); z = c.Z0 - radio; } else { n = new V2(0, 1); z = c.Z1 + radio; }
                    }
                    toco = true; Tocar(ref choque, n, MedidasHub.Piso + c.Y1, c.Y1 <= 1.4f);
                }
                float tx = MedidasHub.MedioX - radio, tz = MedidasHub.MedioZ - radio;
                if (x > tx) { x = tx; toco = true; Tocar(ref choque, new V2(-1, 0), MedidasHub.Piso + MedidasHub.Alto, false); } else if (x < -tx) { x = -tx; toco = true; Tocar(ref choque, new V2(1, 0), MedidasHub.Piso + MedidasHub.Alto, false); }
                if (z > tz) { z = tz; toco = true; Tocar(ref choque, new V2(0, -1), MedidasHub.Piso + MedidasHub.Alto, false); } else if (z < -tz) { z = -tz; toco = true; Tocar(ref choque, new V2(0, 1), MedidasHub.Piso + MedidasHub.Alto, false); }
                if (!toco) break;
            }
            return new V3(x + Centro.X, y, z + Centro.Z);
        }
        /// <summary>Con varios choques manda el que se puede trepar: así la barra se trepa aunque se esté rozando una pared.</summary>
        static void Tocar(ref Choque c, V2 n, float tope, bool trepable) { if (c.Muro && c.Trepable && !trepable) return; c.Muro = true; c.Normal = n; c.Tope = tope; c.Trepable = trepable; }

        public bool Libre(V3 p, float radio, float alto)
        {
            if (!Adentro(p.X, p.Y, p.Z)) return Pueblo.Libre(p, radio, alto); float x = p.X - Centro.X, z = p.Z - Centro.Z, y = p.Y - MedidasHub.Piso;
            if (Math.Abs(x) > MedidasHub.MedioX - radio || Math.Abs(z) > MedidasHub.MedioZ - radio || y + alto > MedidasHub.Alto) return false;
            foreach (CajaHub c in MedidasHub.Solidos) { if (c.Y1 <= y + 0.05f || c.Y0 >= y + alto) continue; float dx = x - Mate.Limitar(x, c.X0, c.X1), dz = z - Mate.Limitar(z, c.Z0, c.Z1); if (dx * dx + dz * dz < radio * radio) return false; }
            return true;
        }
        public bool Ve(V3 a, V3 b)
        {
            bool da = Adentro(a.X, a.Y, a.Z), db = Adentro(b.X, b.Y, b.Z); if (!da && !db) return Pueblo.Ve(a, b); if (da != db) return false;
            V3 p = MedidasHub.ALocal(Centro, a), q = MedidasHub.ALocal(Centro, b); foreach (CajaHub c in MedidasHub.Solidos) if (Corta(p, q - p, c)) return false; return true;
        }
        static bool Corta(V3 p, V3 d, CajaHub c)
        {
            float t0 = 0f, t1 = 1f; return Eje(p.X, d.X, c.X0, c.X1, ref t0, ref t1) && Eje(p.Y, d.Y, c.Y0, c.Y1, ref t0, ref t1) && Eje(p.Z, d.Z, c.Z0, c.Z1, ref t0, ref t1);
        }
        static bool Eje(float p, float d, float a, float b, ref float t0, ref float t1)
        {
            if (Math.Abs(d) < 1e-6f) return p > a && p < b; float x = (a - p) / d, y = (b - p) / d; if (x > y) { float t = x; x = y; y = t; } if (x > t0) t0 = x; if (y < t1) t1 = y; return t0 < t1;
        }

        // ---------- lo demás es del pueblo ----------
        public IList<Lugar> Lugares { get { return Pueblo.Lugares; } }
        public IList<CasaAmigo> Casas { get { return Pueblo.Casas; } }
        public IList<V3> Bancas { get { return Pueblo.Bancas; } }
        public V2 Min { get { return Pueblo.Min; } }
        public V2 Max { get { return Pueblo.Max; } }
        public Lugar BuscarLugar(string id) { return Pueblo.BuscarLugar(id); }
        public CasaAmigo BuscarCasa(string apodo) { return Pueblo.BuscarCasa(apodo); }
        public bool Ruta(V2 de, V2 a, List<V2> puntos, ModoRuta modo) { return Pueblo.Ruta(de, a, puntos, modo); }
        public V2 Caminable(V2 p) { return Pueblo.Caminable(p); }
        public V2 PuntoCalle(Azar az, V2 centro, float min, float max) { return Pueblo.PuntoCalle(az, centro, min, max); }
        public V2 PuntoAuto(V2 p, out float rumbo) { return Pueblo.PuntoAuto(p, out rumbo); }
        public bool RutaAuto(V2 de, V2 a, List<V2> puntos) { return Pueblo.RutaAuto(de, a, puntos); }
        public TipoSuelo Tipo(float x, float z) { return Pueblo.Tipo(x, z); }
        public bool EnRio(float x, float z) { return Pueblo.EnRio(x, z); }
        public bool SoloAuto(float x, float z) { return Pueblo.SoloAuto(x, z); }
        public void AbrirReja(int casa, bool abierta) { Pueblo.AbrirReja(casa, abierta); }
        public bool RejaAbierta(int casa) { return Pueblo.RejaAbierta(casa); }
        public void CortarPuente(int indice, bool cortado) { Pueblo.CortarPuente(indice, cortado); }
        public bool PuenteCortado(int indice) { return Pueblo.PuenteCortado(indice); }
        public int Puentes { get { return Pueblo.Puentes; } }
    }

    /// <summary>Por dónde se camina adentro de la disco, en metros locales. Una grilla de medio metro que se arma una sola vez con las cajas de MedidasHub.</summary>
    public static class RutaHub
    {
        const float Paso = 0.5f, Holgura = 0.46f; const int W = 56, H = 36;
        static readonly bool[] libre = Armar(); [ThreadStatic] static int[] viene, cola;      // una por hilo: el simulador juega varias noches a la vez
        static bool[] Armar() { bool[] g = new bool[W * H]; for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) g[j * W + i] = Cabe(Punto(j * W + i), Holgura); return g; }
        static V2 Punto(int k) { return new V2((k % W + 0.5f) * Paso - MedidasHub.MedioX, (k / W + 0.5f) * Paso - MedidasHub.MedioZ); }
        static int Celda(V2 p) { return Mate.Limitar((int)((p.Z + MedidasHub.MedioZ) / Paso), 0, H - 1) * W + Mate.Limitar((int)((p.X + MedidasHub.MedioX) / Paso), 0, W - 1); }
        /// <summary>true si ahí cabe alguien parado: no hay muro ni mueble que no se pueda subir caminando.</summary>
        public static bool Cabe(V2 p, float radio)
        {
            if (Math.Abs(p.X) > MedidasHub.MedioX - radio || Math.Abs(p.Z) > MedidasHub.MedioZ - radio) return false;
            foreach (CajaHub c in MedidasHub.Solidos) { if (c.Y1 <= Reglas.Escalon) continue; float dx = p.X - Mate.Limitar(p.X, c.X0, c.X1), dz = p.Z - Mate.Limitar(p.Z, c.Z0, c.Z1); if (dx * dx + dz * dz < radio * radio) return false; }
            return true;
        }
        /// <summary>Altura del piso para alguien que camina.</summary>
        public static float Piso(V2 p) { float r = 0f; foreach (CajaHub c in MedidasHub.Solidos) if (c.Y1 <= Reglas.Escalon && c.Y1 > r && p.X >= c.X0 && p.X <= c.X1 && p.Z >= c.Z0 && p.Z <= c.Z1) r = c.Y1; return r; }
        /// <summary>El punto libre más cercano.</summary>
        public static V2 Cercano(V2 p) { if (Cabe(p, Reglas.Radio)) return p; int k = CeldaLibre(p); return k < 0 ? p : Punto(k); }
        static int CeldaLibre(V2 p) { int k = Celda(p); if (libre[k]) return k; int r = -1; float md = 1e9f; for (int i = 0; i < libre.Length; i++) if (libre[i]) { float d = V2.Dist2(Punto(i), p); if (d < md) { md = d; r = i; } } return r; }
        /// <summary>Se puede ir derecho sin chocar.</summary>
        public static bool Derecho(V2 a, V2 b) { float l = V2.Dist(a, b); int n = Math.Max(1, (int)(l / 0.25f)); for (int i = 1; i <= n; i++) if (!Cabe(V2.Mezcla(a, b, i / (float)n), 0.42f)) return false; return true; }
        public static bool Buscar(V2 de, V2 a, List<V2> puntos)
        {
            puntos.Clear(); a = Cercano(a); if (Derecho(de, a)) { puntos.Add(a); return true; } int ini = CeldaLibre(de), fin = CeldaLibre(a); if (ini < 0 || fin < 0) return false;
            if (viene == null) { viene = new int[W * H]; cola = new int[W * H]; } for (int i = 0; i < viene.Length; i++) viene[i] = -1; int n = 0, m = 0; cola[n++] = fin; viene[fin] = fin;          // de atrás para adelante: el camino queda en orden
            while (m < n && viene[ini] < 0)
            {
                int k = cola[m++], x = k % W, y = k / W; for (int d = 0; d < 8; d++)
                {
                    int dx = d == 0 || d == 4 || d == 5 ? 1 : d == 1 || d == 6 || d == 7 ? -1 : 0, dy = d == 2 || d == 4 || d == 6 ? 1 : d == 3 || d == 5 || d == 7 ? -1 : 0, i = x + dx, j = y + dy; if (i < 0 || j < 0 || i >= W || j >= H) continue;
                    int q = j * W + i; if (!libre[q] || viene[q] >= 0 || d >= 4 && (!libre[y * W + i] || !libre[j * W + x])) continue; viene[q] = k; cola[n++] = q;
                }
            }
            if (viene[ini] < 0) return false; V2 p = de; int c = ini;
            while (c != fin) { int s = viene[c], mejor = s, t = s; for (int i = 0; i < 40 && t != fin; i++) { t = viene[t]; if (Derecho(p, Punto(t))) mejor = t; } p = Punto(mejor); if (mejor != fin) puntos.Add(p); c = mejor; }
            puntos.Add(a); return true;
        }
    }
}
