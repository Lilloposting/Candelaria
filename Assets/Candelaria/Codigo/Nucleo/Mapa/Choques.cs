using System;
using System.Collections.Generic;

namespace Cande
{
    [Flags]
    internal enum Rasgo : byte
    {
        Nada = 0, Circulo = 1, Trepable = 2,
        /// <summary>No tapa la vista (rejas de fierro, postes, troncos).</summary>
        Transparente = 4,
        /// <summary>Se puede estar parado encima.</summary>
        Pisable = 8,
        /// <summary>Tablero de puente: su altura exacta la da la calle.</summary>
        Tablero = 16,
        /// <summary>Tapa la vista pero no choca (arbustos).</summary>
        SoloVista = 32,
        /// <summary>Hay que rodearlo al caminar por el suelo.</summary>
        Rodear = 64
    }

    /// <summary>Un cuerpo duro del pueblo: caja orientada o cilindro, entre las alturas Base y Tope.</summary>
    internal struct Solido
    {
        public float X, Z, Cos, Sen, Mx, Mz, Base, Tope;
        /// <summary>Cuánto sube el tablero en su medio (puentes con lomo).</summary>
        public float Lomo; public Rasgo Rasgos;
        /// <summary>Interruptor que lo prende y apaga (rejas, vallas de puente); -1 = siempre está.</summary>
        public short Llave;
        public bool Es(Rasgo r) { return (Rasgos & r) != 0; }
        /// <summary>Mx a lo ancho (eje Derecha del rumbo), Mz hacia el frente del rumbo.</summary>
        public static Solido Caja(V2 c, float rumbo, float mx, float mz, float b, float tope, Rasgo r, int llave = -1)
        { return new Solido { X = c.X, Z = c.Z, Cos = Mate.Cos(rumbo), Sen = Mate.Sen(rumbo), Mx = mx, Mz = mz, Base = b, Tope = tope, Rasgos = r & ~Rasgo.Circulo, Llave = (short)llave }; }
        public static Solido Redondo(V2 c, float radio, float b, float tope, Rasgo r)
        { return new Solido { X = c.X, Z = c.Z, Cos = 1f, Mx = radio, Mz = radio, Base = b, Tope = tope, Rasgos = r | Rasgo.Circulo, Llave = -1 }; }
        /// <summary>Muro recto de a hasta b.</summary>
        public static Solido Muro(V2 a, V2 b, float grosor, float baja, float tope, Rasgo r, int llave = -1)
        { V2 d = b - a; return Caja((a + b) * 0.5f, Mate.Rumbo(d), grosor * 0.5f, d.Largo * 0.5f, baja, tope, r, llave); }

        /// <summary>Distancia horizontal desde el borde (negativa adentro) y normal hacia afuera.</summary>
        public float Distancia(float x, float z, out float nx, out float nz)
        {
            float dx = x - X, dz = z - Z;
            if ((Rasgos & Rasgo.Circulo) != 0)
            {
                float l = (float)Math.Sqrt(dx * dx + dz * dz);
                if (l < 1e-5f) { nx = 1f; nz = 0f; return -Mx; }
                nx = dx / l; nz = dz / l; return l - Mx;
            }
            float lx = dx * Cos - dz * Sen, lz = dx * Sen + dz * Cos;
            float ex = Math.Abs(lx) - Mx, ez = Math.Abs(lz) - Mz, ux, uz, dist;
            if (ex <= 0f && ez <= 0f) { if (ex > ez) { ux = lx < 0f ? -1f : 1f; uz = 0f; dist = ex; } else { ux = 0f; uz = lz < 0f ? -1f : 1f; dist = ez; } }
            else if (ez <= 0f) { ux = lx < 0f ? -1f : 1f; uz = 0f; dist = ex; }
            else if (ex <= 0f) { ux = 0f; uz = lz < 0f ? -1f : 1f; dist = ez; }
            else { dist = (float)Math.Sqrt(ex * ex + ez * ez); ux = (lx < 0f ? -ex : ex) / dist; uz = (lz < 0f ? -ez : ez) / dist; }
            nx = Cos * ux + Sen * uz; nz = -Sen * ux + Cos * uz; return dist;
        }
        /// <summary>Altura de la cara de arriba en ese punto, o -1e9 si no queda encima.</summary>
        public float Encima(float x, float z)
        {
            float dx = x - X, dz = z - Z;
            if ((Rasgos & Rasgo.Circulo) != 0) return dx * dx + dz * dz <= Mx * Mx ? Tope : -1e9f;
            float lz = dx * Sen + dz * Cos; if (Math.Abs(dx * Cos - dz * Sen) > Mx || Math.Abs(lz) > Mz) return -1e9f;
            return Lomo > 0f ? Tope + Lomo * (1f - lz * lz / (Mz * Mz)) : Tope;
        }
        /// <summary>Tramo t0..t1 del segmento que pasa por la planta agrandada en r. La esquina agrandada es cuadrada: peca de prudente.</summary>
        public bool Corta(V2 a, V2 d, float r, out float t0, out float t1)
        {
            float ox = a.X - X, oz = a.Z - Z; t0 = 0f; t1 = 1f;
            if ((Rasgos & Rasgo.Circulo) != 0)
            {
                float R = Mx + r, A = d.X * d.X + d.Z * d.Z, B = ox * d.X + oz * d.Z, C = ox * ox + oz * oz - R * R;
                if (A < 1e-9f) return C <= 0f;
                float q = B * B - A * C; if (q < 0f) return false; q = (float)Math.Sqrt(q);
                t0 = Math.Max(0f, (-B - q) / A); t1 = Math.Min(1f, (-B + q) / A); return t0 <= t1;
            }
            return Franja(ox * Cos - oz * Sen, d.X * Cos - d.Z * Sen, Mx + r, ref t0, ref t1) && Franja(ox * Sen + oz * Cos, d.X * Sen + d.Z * Cos, Mz + r, ref t0, ref t1);
        }
        static bool Franja(float o, float d, float m, ref float t0, ref float t1)
        {
            if (Math.Abs(d) < 1e-7f) return Math.Abs(o) <= m;
            float a = (-m - o) / d, b = (m - o) / d; if (a > b) { float t = a; a = b; b = t; }
            if (a > t0) t0 = a; if (b < t1) t1 = b; return t0 <= t1;
        }
    }

    /// <summary>Grilla espacial de cosas con caja orientada. Cada celda guarda todo lo que está a menos de Margen de ella: para un cuerpo chico basta mirar su propia celda.</summary>
    internal sealed class Grilla
    {
        public const float Lado = 8f, Margen = 1.6f;
        readonly V2 min; readonly int nx, nz; int[] inicio, lista; readonly List<int> celdas = new List<int>(), cosas = new List<int>();
        public Grilla(V2 min, V2 max) { this.min = min; nx = (int)Math.Ceiling((max.X - min.X) / Lado) + 1; nz = (int)Math.Ceiling((max.Z - min.Z) / Lado) + 1; }
        int CX(float x) { return Mate.Limitar((int)((x - min.X) / Lado), 0, nx - 1); }
        int CZ(float z) { return Mate.Limitar((int)((z - min.Z) / Lado), 0, nz - 1); }
        public void Agregar(int cosa, in Solido s)
        {
            float ex = Math.Abs(s.Cos) * s.Mx + Math.Abs(s.Sen) * s.Mz + Margen, ez = Math.Abs(s.Sen) * s.Mx + Math.Abs(s.Cos) * s.Mz + Margen;
            if (s.Es(Rasgo.Circulo)) ex = ez = s.Mx + Margen;
            float cerca = Lado * 0.7072f + Margen, a, b; int x1 = CX(s.X + ex), z1 = CZ(s.Z + ez);
            for (int j = CZ(s.Z - ez); j <= z1; j++) for (int i = CX(s.X - ex); i <= x1; i++)
                    if (s.Distancia(min.X + (i + 0.5f) * Lado, min.Z + (j + 0.5f) * Lado, out a, out b) <= cerca) { celdas.Add(j * nx + i); cosas.Add(cosa); }
        }
        /// <summary>Ordena todo en dos arreglos planos. Llamar una vez, al terminar de agregar.</summary>
        public void Cerrar()
        {
            inicio = new int[nx * nz + 1]; lista = new int[cosas.Count];
            for (int i = 0; i < celdas.Count; i++) inicio[celdas[i] + 1]++;
            for (int i = 1; i < inicio.Length; i++) inicio[i] += inicio[i - 1];
            int[] va = new int[nx * nz]; Array.Copy(inicio, va, va.Length);
            for (int i = 0; i < celdas.Count; i++) lista[va[celdas[i]]++] = cosas[i];
            celdas.Clear(); cosas.Clear(); celdas.TrimExcess(); cosas.TrimExcess();
        }
        public int[] Lista { get { return lista; } }
        public void Celda(float x, float z, out int de, out int hasta) { int c = CZ(z) * nx + CX(x); de = inicio[c]; hasta = inicio[c + 1]; }

        /// <summary>Recorre las celdas que toca un segmento, en orden.</summary>
        public struct Paseo
        {
            Grilla g; int i, j, si, sj, quedan; float tx, tz, dtx, dtz; bool primera;
            public Paseo(Grilla g, V2 a, V2 b)
            {
                this.g = g; i = g.CX(a.X); j = g.CZ(a.Z); int fi = g.CX(b.X), fj = g.CZ(b.Z); float dx = b.X - a.X, dz = b.Z - a.Z;
                si = dx < 0f ? -1 : 1; sj = dz < 0f ? -1 : 1; quedan = Math.Abs(fi - i) + Math.Abs(fj - j); primera = true;
                dtx = Math.Abs(dx) < 1e-6f ? 1e9f : Lado / Math.Abs(dx); dtz = Math.Abs(dz) < 1e-6f ? 1e9f : Lado / Math.Abs(dz);
                float bx = g.min.X + (i + (si > 0 ? 1 : 0)) * Lado, bz = g.min.Z + (j + (sj > 0 ? 1 : 0)) * Lado;
                tx = Math.Abs(dx) < 1e-6f ? 1e9f : (bx - a.X) / dx; tz = Math.Abs(dz) < 1e-6f ? 1e9f : (bz - a.Z) / dz;
            }
            public bool Sigue(out int de, out int hasta)
            {
                de = hasta = 0;
                if (!primera) { if (quedan-- <= 0) return false; if (tx < tz) { i += si; tx += dtx; } else { j += sj; tz += dtz; } if (i < 0 || j < 0 || i >= g.nx || j >= g.nz) return false; }
                primera = false; int c = j * g.nx + i; de = g.inicio[c]; hasta = g.inicio[c + 1]; return true;
            }
        }
    }

    /// <summary>Todos los sólidos del pueblo: mover un cilindro deslizando, pisos, techos y línea de vista. No asigna memoria.</summary>
    internal sealed class Choques
    {
        const float Piel = 0.001f, Aguanta = 0.02f;
        public Solido[] S; public readonly Grilla G; public bool[] Llaves; readonly List<Solido> juntando = new List<Solido>();
        /// <summary>Para el borde del canal, que se calcula por fórmula y no con cajas.</summary>
        public Terreno T;
        public Choques(V2 min, V2 max) { G = new Grilla(min, max); }
        public void Agregar(in Solido s) { G.Agregar(juntando.Count, s); juntando.Add(s); }
        public void Cerrar(int llaves) { S = juntando.ToArray(); juntando.Clear(); Llaves = new bool[llaves]; for (int i = 0; i < llaves; i++) Llaves[i] = true; G.Cerrar(); }
        public bool Prendido(in Solido s) { return s.Llave < 0 || Llaves[s.Llave]; }
        /// <summary>Le corta el paso a alguien con los pies en y (lo más bajo que el escalón se sube caminando).</summary>
        static bool Estorba(in Solido s, float y, float alto) { return y + Reglas.Escalon < s.Tope && y + alto > s.Base && (s.Rasgos & Rasgo.SoloVista) == 0; }

        public V3 Mover(V3 p, V3 d, float radio, float alto, out Choque c)
        {
            c = new Choque(); float x = p.X, z = p.Z, y = p.Y;
            if (d.Y > 0f) { float libre = Subida(x, z, y, radio, alto, d.Y); c.Techo = libre < d.Y; y += libre; }
            float largo = (float)Math.Sqrt(d.X * d.X + d.Z * d.Z), peor = 2f; int n = Math.Max(1, (int)Math.Ceiling(largo / Math.Max(0.1f, radio * 0.6f)));
            float px = d.X / n, pz = d.Z / n, ux = largo > 1e-6f ? d.X / largo : 0f, uz = largo > 1e-6f ? d.Z / largo : 0f;
            for (int k = 0; k < n; k++)
            {
                float ax = x, az = z; x += px; z += pz;
                float queda = Sacar(ref x, ref z, y, radio, alto, ux, uz, ref peor, ref c);
                if (queda <= Aguanta) continue;
                float antes = Hundido(ax, az, y, radio, alto); if (queda < antes) continue;
                x = ax + px; z = az + pz; if (Hundido(x, z, y, radio, alto) > antes + 1e-5f) { x = ax; z = az; break; }     // apretado entre dos cosas: a lo largo sí, más adentro no
            }
            return new V3(x, y, z);
        }
        /// <summary>Empuja hacia afuera de lo más hundido primero. Devuelve cuánto quedó adentro.</summary>
        float Sacar(ref float x, ref float z, float y, float radio, float alto, float ux, float uz, ref float peor, ref Choque c)
        {
            float hondo = 0f;
            for (int vuelta = 0; vuelta < 6; vuelta++)
            {
                int de, hasta, cual = -1; float nx = 0f, nz = 0f; hondo = 0f; G.Celda(x, z, out de, out hasta); int[] l = G.Lista;
                for (int i = de; i < hasta; i++)
                {
                    ref Solido s = ref S[l[i]]; if (!Estorba(s, y, alto) || !Prendido(s)) continue;
                    float a, b, h = radio - s.Distancia(x, z, out a, out b); if (h > hondo) { hondo = h; nx = a; nz = b; cual = l[i]; }
                }
                if (y < -Reglas.Escalon) { V2 n; float h = BordeCanal(x, z, radio, out n); if (h > hondo) { hondo = h; nx = n.X; nz = n.Z; cual = -2; } }
                if (cual == -1) return 0f;
                x += nx * (hondo + Piel); z += nz * (hondo + Piel);
                float contra = nx * ux + nz * uz;
                if (!c.Muro || contra < peor) { c.Muro = true; peor = contra; c.Normal = new V2(nx, nz); c.Tope = cual < 0 ? 0f : S[cual].Tope; c.Trepable = cual < 0 || S[cual].Es(Rasgo.Trepable); }
            }
            return hondo;
        }
        /// <summary>El que está abajo en el canal choca con el borde de arriba, salvo en las rampas.</summary>
        float BordeCanal(float x, float z, float radio, out V2 n)
        {
            Suelito s; n = new V2(0, 0); if (T == null) return 0f; T.Mirar(x, z, out s);
            if (!s.Canal || s.Rio || s.Rampa || s.Adentro >= radio) return 0f;
            n = s.AlEje; return radio - s.Adentro;
        }
        public float Hundido(float x, float z, float y, float radio, float alto)
        {
            int de, hasta; float hondo = 0f, a, b; G.Celda(x, z, out de, out hasta); int[] l = G.Lista;
            for (int i = de; i < hasta; i++) { ref Solido s = ref S[l[i]]; if (Estorba(s, y, alto) && Prendido(s)) hondo = Math.Max(hondo, radio - s.Distancia(x, z, out a, out b)); }
            if (y < -Reglas.Escalon) { V2 n; hondo = Math.Max(hondo, BordeCanal(x, z, radio, out n)); }
            return hondo;
        }
        float Subida(float x, float z, float y, float radio, float alto, float quiere)
        {
            int de, hasta; float a, b; G.Celda(x, z, out de, out hasta); int[] l = G.Lista;
            for (int i = de; i < hasta; i++)
            {
                ref Solido s = ref S[l[i]]; float hueco = s.Base - (y + alto);
                if (hueco > -0.05f && hueco < quiere && !s.Es(Rasgo.SoloVista) && Prendido(s) && s.Distancia(x, z, out a, out b) < radio * 0.9f) quiere = Math.Max(0f, hueco - Piel);
            }
            return quiere;
        }
        /// <summary>El piso duro más alto bajo tope en ese punto, o -1e9. tablero = es la calzada de un puente.</summary>
        public float Piso(float x, float z, float tope, out bool tablero)
        {
            int de, hasta; float alto = -1e9f; tablero = false; G.Celda(x, z, out de, out hasta); int[] l = G.Lista;
            for (int i = de; i < hasta; i++) { ref Solido s = ref S[l[i]]; if (!s.Es(Rasgo.Pisable) || s.Tope > tope || !Prendido(s)) continue; float h = s.Encima(x, z); if (h > alto && h <= tope) { alto = h; tablero = s.Es(Rasgo.Tablero); } }
            return alto;
        }
        public bool Ve(V3 a, V3 b)
        {
            V2 o = a.XZ, d = b.XZ - o; float dy = b.Y - a.Y; Grilla.Paseo g = new Grilla.Paseo(G, o, b.XZ); int de, hasta; int[] l = G.Lista;
            while (g.Sigue(out de, out hasta)) for (int i = de; i < hasta; i++)
                {
                    ref Solido s = ref S[l[i]]; float t0, t1; if (s.Es(Rasgo.Transparente) || !Prendido(s) || !s.Corta(o, d, 0f, out t0, out t1)) continue;
                    float y0 = a.Y + dy * t0, y1 = a.Y + dy * t1; if (Math.Min(y0, y1) < s.Tope - 0.06f && Math.Max(y0, y1) > s.Base) return false;
                }
            return true;
        }
        /// <summary>Alguien de radio r que camina por el suelo puede ir derecho de a hasta b sin tocar nada.</summary>
        public bool Pasa(V2 a, V2 b, float r)
        {
            V2 d = b - a; Grilla.Paseo g = new Grilla.Paseo(G, a, b); int de, hasta; int[] l = G.Lista;
            while (g.Sigue(out de, out hasta)) for (int i = de; i < hasta; i++) { float t0, t1; ref Solido s = ref S[l[i]]; if (s.Es(Rasgo.Rodear) && Prendido(s) && s.Corta(a, d, r, out t0, out t1)) return false; }
            return true;
        }
    }
}
