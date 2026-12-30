using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Lo que hay en un punto del suelo, sin contar puentes ni cosas encima.</summary>
    internal struct Suelito
    {
        public float Alto;
        /// <summary>Altura de la calle o vereda en ese punto (0 o 0.12): es la que vale arriba de un puente.</summary>
        public float Calle; public TipoSuelo Tipo, TipoCalle; public bool EnCalle, Rio, Canal, Rampa;
        /// <summary>En el canal: metros desde el borde hacia adentro y hacia dónde queda el eje.</summary>
        public float Adentro; public V2 AlEje;
    }

    /// <summary>Alturas y tipos de suelo por fórmula: calles, agua, cerros y rampas.</summary>
    internal sealed class Terreno
    {
        public const float AltoVereda = 0.12f, AltoIsla = 0.22f;
        enum Forma : byte { Calle, Agua, Laguna, Cerro, Rotonda, Rampa, Patio }
        struct Tramo { public V2 A, D; public float InvL2, Medio, Vereda; public Forma Forma; public short Cual; public TipoSuelo Tipo; }

        readonly MapaDatos d; readonly Grilla g; readonly List<Tramo> juntando = new List<Tramo>(); Tramo[] tramos;
        public Terreno(MapaDatos d)
        {
            this.d = d; g = new Grilla(d.Min, d.Max);
            foreach (CalleMapa c in d.Calles) Linea(c.Puntos, c.Medio, c.Vereda, Forma.Calle, c.Indice, c.Tipo == TipoCalle.Sendero ? TipoSuelo.Tierra : TipoSuelo.Asfalto);
            for (int i = 0; i < d.Aguas.Count; i++)
            {
                AguaMapa a = d.Aguas[i]; if (a.Tipo != TipoAgua.Laguna) Linea(a.Puntos, a.Ancho * 0.5f, 0f, Forma.Agua, i, TipoSuelo.Agua); else Mancha(a.Contorno, Forma.Laguna, i);
            }
            for (int i = 0; i < d.Cerros.Count; i++) Mancha(d.Cerros[i].Contorno, Forma.Cerro, i);
            for (int i = 0; i < d.Rotondas.Count; i++) { RotondaMapa r = d.Rotondas[i]; Poner(new Tramo { A = r.Pos, Forma = Forma.Rotonda, Cual = (short)i }, Solido.Redondo(r.Pos, r.Radio + 3f, 0, 0, 0)); }
            for (int i = 0; i < d.Rampas.Count; i++) { RampaMapa r = d.Rampas[i]; Poner(new Tramo { A = r.Pos, D = Mate.Dir(r.Rumbo), Forma = Forma.Rampa, Cual = (short)i }, Solido.Caja(r.Pos + Mate.Dir(r.Rumbo) * (r.Largo * 0.5f), r.Rumbo, r.Ancho * 0.5f, r.Largo * 0.5f, 0, 0, 0)); }
            for (int i = 0; i < d.Estacionamientos.Count; i++) { EstacionamientoMapa e = d.Estacionamientos[i]; Poner(new Tramo { A = e.Pos, D = Mate.Dir(e.Rot), Forma = Forma.Patio, Cual = (short)i }, Solido.Caja(e.Pos, e.Rot, e.Tam.X * 0.5f, e.Tam.Z * 0.5f, 0, 0, 0)); }
            g.Cerrar(); tramos = juntando.ToArray(); juntando.Clear();
        }
        void Poner(Tramo t, in Solido planta) { g.Agregar(juntando.Count, planta); juntando.Add(t); }
        void Linea(List<V2> p, float medio, float vereda, Forma f, int cual, TipoSuelo tipo)
        {
            for (int i = 0; i + 1 < p.Count; i++)
            {
                V2 a = p[i], v = p[i + 1] - a; float l2 = v.Largo2, m = medio + vereda; Solido s = Solido.Muro(a, p[i + 1], m * 2f, 0, 0, 0); s.Mz += m;
                Poner(new Tramo { A = a, D = v, InvL2 = l2 > 1e-6f ? 1f / l2 : 0f, Medio = medio, Vereda = vereda, Forma = f, Cual = (short)cual, Tipo = tipo }, s);
            }
        }
        void Mancha(List<V2> c, Forma f, int cual)
        { V2 a, b; Caja(c, out a, out b); Poner(new Tramo { Forma = f, Cual = (short)cual }, Solido.Caja((a + b) * 0.5f, 0f, (b.X - a.X) * 0.5f, (b.Z - a.Z) * 0.5f, 0, 0, 0)); }
        public static void Caja(List<V2> c, out V2 a, out V2 b)
        { a = new V2(1e9f, 1e9f); b = new V2(-1e9f, -1e9f); foreach (V2 p in c) { a.X = Math.Min(a.X, p.X); a.Z = Math.Min(a.Z, p.Z); b.X = Math.Max(b.X, p.X); b.Z = Math.Max(b.Z, p.Z); } }

        /// <summary>Metros hasta el borde del polígono: positivo adentro, negativo afuera.</summary>
        public static float AlBorde(List<V2> c, float x, float z)
        {
            bool dentro = false; float m = 1e18f;
            for (int i = 0, j = c.Count - 1; i < c.Count; j = i++)
            {
                V2 a = c[j], b = c[i]; if (a.Z > z != b.Z > z && x < (b.X - a.X) * (z - a.Z) / (b.Z - a.Z) + a.X) dentro = !dentro;
                float dx = b.X - a.X, dz = b.Z - a.Z, l2 = dx * dx + dz * dz, t = l2 > 1e-9f ? Mate.Uno(((x - a.X) * dx + (z - a.Z) * dz) / l2) : 0f, ex = a.X + dx * t - x, ez = a.Z + dz * t - z; m = Math.Min(m, ex * ex + ez * ez);
            }
            m = (float)Math.Sqrt(m); return dentro ? m : -m;
        }

        public float Altura(float x, float z) { Suelito s; Mirar(x, z, out s); return s.Alto; }
        public void Mirar(float x, float z, out Suelito s)
        {
            s = new Suelito { Tipo = TipoSuelo.Pasto, TipoCalle = TipoSuelo.Asfalto }; int de, hasta; g.Celda(x, z, out de, out hasta); int[] l = g.Lista;
            bool calzada = false, vereda = false, isla = false, sendero = false; float cerro = 0f, agua = 0f, rampa = -1e9f, canal2 = 1e18f; int canal = -1;
            for (int i = de; i < hasta; i++)
            {
                ref Tramo t = ref tramos[l[i]];
                switch (t.Forma)
                {
                    case Forma.Calle:
                    case Forma.Agua:
                        {
                            float px = x - t.A.X, pz = z - t.A.Z, k = Mate.Uno((px * t.D.X + pz * t.D.Z) * t.InvL2), ex = px - t.D.X * k, ez = pz - t.D.Z * k, e2 = ex * ex + ez * ez;
                            if (t.Forma == Forma.Calle) { float a = t.Medio + t.Vereda; if (e2 <= t.Medio * t.Medio) { if (t.Tipo == TipoSuelo.Tierra) sendero = true; else calzada = true; } else if (e2 <= a * a) vereda = true; }
                            else if (e2 < t.Medio * t.Medio)
                            {
                                AguaMapa w = d.Aguas[t.Cual]; float e = (float)Math.Sqrt(e2); agua = Math.Min(agua, w.Perfil(t.Medio - e));
                                if (w.Tipo == TipoAgua.Rio) s.Rio = true;
                                else if (e2 < canal2) { canal2 = e2; canal = t.Cual; s.Canal = true; s.Adentro = t.Medio - e; s.AlEje = e > 1e-4f ? new V2(-ex / e, -ez / e) : new V2(0, 0); }
                            }
                            break;
                        }
                    case Forma.Laguna: { float e = AlBorde(d.Aguas[t.Cual].Contorno, x, z); if (e > 0f) { agua = Math.Min(agua, d.Aguas[t.Cual].Perfil(e)); s.Tipo = TipoSuelo.Agua; } break; }
                    case Forma.Cerro: { float e = AlBorde(d.Cerros[t.Cual].Contorno, x, z); if (e > 0f) { cerro = Math.Max(cerro, d.Cerros[t.Cual].Altura(e)); s.Tipo = TipoSuelo.Tierra; } break; }
                    case Forma.Rotonda: { RotondaMapa r = d.Rotondas[t.Cual]; float e2 = (x - t.A.X) * (x - t.A.X) + (z - t.A.Z) * (z - t.A.Z); if (e2 < r.Isla * r.Isla) isla = true; else if (e2 < r.Radio * r.Radio) calzada = true; else if (e2 < (r.Radio + 3f) * (r.Radio + 3f)) vereda = true; break; }
                    case Forma.Rampa: { RampaMapa r = d.Rampas[t.Cual]; float px = x - t.A.X, pz = z - t.A.Z, u = px * t.D.X + pz * t.D.Z, v = px * t.D.Z - pz * t.D.X; if (u > -1f && u < r.Largo && Math.Abs(v) <= r.Ancho * 0.5f) rampa = -r.Hondo * Mate.Uno(u / r.Largo); break; }
                    case Forma.Patio: { EstacionamientoMapa e = d.Estacionamientos[t.Cual]; float px = x - t.A.X, pz = z - t.A.Z; if (Math.Abs(px * t.D.Z - pz * t.D.X) <= e.Tam.X * 0.5f && Math.Abs(px * t.D.X + pz * t.D.Z) <= e.Tam.Z * 0.5f && s.Tipo == TipoSuelo.Pasto) s.Tipo = TipoSuelo.Asfalto; break; }
                }
            }
            s.EnCalle = calzada || vereda || isla || sendero; s.Calle = isla ? AltoIsla : calzada || sendero || !vereda ? 0f : AltoVereda; s.TipoCalle = isla ? TipoSuelo.Pasto : calzada ? TipoSuelo.Asfalto : vereda ? TipoSuelo.Vereda : TipoSuelo.Tierra;
            if (agua < 0f)
            {
                if (s.Canal && rampa > agua) { agua = rampa; s.Rampa = true; }
                s.Alto = agua; s.Tipo = s.Rampa || s.Canal && !s.Rio && Math.Sqrt(canal2) > 1.7f ? TipoSuelo.Vereda : TipoSuelo.Agua; return;
            }
            s.Alto = cerro + s.Calle; if (s.EnCalle) s.Tipo = s.TipoCalle;
        }
    }
}
