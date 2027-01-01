using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Muebles de calle, autos estacionados, marcas viales, barandas de puente y puntos con gracia.</summary>
    public sealed partial class Taller
    {
        static readonly Pinta Cable = Pinta.De(Tinta.H(0x14161a));
        public void Mueble(MuebleP o, float y)
        {
            En(o.Pos, o.Rot, y);
            switch (o.Tipo)
            {
                case "poste": Poste(o); break;
                case "semaforo": Semaforo(o); break;
                case "paradero": Paradero(o); break;
                case "basurero": Basurero(); break;
                case "contenedor": Contenedor(); break;
                case "banca": Banca(); break;
                case "afiche": Afiche(o); break;
                case "salida": Salida(o); break;
                case "quiosco": Quiosco(); break;
                case "letrero": LetreroCalle(o.Texto); break;
                case "grifo": Grifo(); break;
                case "macetero": Macetero(); break;
                case "caja_luz": CajaLuz(); break;
                case "bolsas": Bolsas(); break;
                case "letrero_pie": LetreroPie(); break;
                case "cajas": Cajas(); break;
                case "cartel": CartelGrande(o.Texto); break;
                default: if (o.Tipo.StartsWith("evento_")) Evento(o); break;
            }
            Fin();
        }
        /// <summary>El frente (+Z) del poste mira a la calle.</summary>
        void Poste(MuebleP o)
        {
            bool madera = ((int)Math.Abs(o.Pos.X * 7f + o.Pos.Z * 3f) & 1) == 0; float h = madera ? 8.4f : 6.6f; Pinta q = madera ? Pinta.De(Tinta.H(0x7a4f33), Capas.Madera) : Pinta.De(Tinta.H(0x3a414a)); if (madera) { C.Cilindro(0, 0, 0, 0.17f, 0.12f, h, 7, q); C.Caja(0, h - 0.75f, 0, 1.9f, 0.12f, 0.12f, q, Lados.Todos); D.Caja(0, h - 1.35f, 0, 1.3f, 0.10f, 0.10f, q, Lados.Todos); for (int i = -1; i <= 1; i += 2) { D.Cilindro(i * 0.85f, h - 0.63f, 0, 0.05f, 0.06f, 0.16f, 5, Pinta.De(Tinta.H(0xd8dcd6))); D.Cilindro(i * 0.35f, h - 0.63f, 0, 0.05f, 0.06f, 0.16f, 5, Pinta.De(Tinta.H(0xd8dcd6))); } if (Az.Prob(0.25f)) C.Cilindro(0.34f, h - 2.2f, 0, 0.24f, 0.24f, 0.75f, 8, Pinta.De(Tinta.H(0x8d949a))); if (Az.Prob(0.3f)) D.Caja(0, 1.5f, 0.17f, 0.32f, 0.44f, 0.05f, Pinta.De(Tinta.H(0xe9e2cf)), Lados.Todos); }
            else { C.Cilindro(0, 0, 0, 0.20f, 0.17f, 0.5f, 7, q); C.Cilindro(0, 0.5f, 0, 0.085f, 0.07f, h - 0.5f, 6, q); }
            if (!o.Luz) return; V2 ca, cd; int cc; K.Piso.Campos.Cerca(o.Pos, out ca, out cd, out cc); float yl = 6.25f, br = 2.2f + (cc >= 0 ? Mate.Limitar((K.Pl.Calles[cc].Ancho - 12f) * 0.35f, 0f, 1.7f) : 0f); /* en avenidas anchas el brazo llega más adentro */ Pinta b = Pinta.De(Tinta.H(0x3a414a)); C.Viga(new V3(0, yl - 0.55f, 0), new V3(0, yl + 0.05f, br * 0.6f), 0.07f, 0.07f, b); C.Viga(new V3(0, yl + 0.05f, br * 0.6f), new V3(0, yl + 0.08f, br), 0.07f, 0.07f, b);
            C.Caja(0, yl, br + 0.18f, 0.30f, 0.15f, 0.72f, b, Lados.SinPiso); C.Caja(0, yl - 0.05f, br + 0.18f, 0.24f, 0.05f, 0.60f, Pinta.De(Tinta.H(0xffc46a)).Emite(1f, Zona, 0.06f), Lados.Todos); K.Focos.Add(new FocoC { Pos = Base.P(new V3(0, yl - 0.1f, br + 0.15f)), Color = Tinta.H(0xffb050), Radio = 14.5f, Fuerza = 1.0f, Zona = Zona });
        }
        public void Cables(V3 a, V3 b, V2 dir) { V2 s = dir.Derecha; En((a.XZ + b.XZ) * 0.5f, 0f); D.M = Marco.Mundo; for (int i = -1; i <= 1; i++) { V3 d = new V3(s.X, 0, s.Z) * (i * 0.8f); D.Cable(a + d, b + d, 0.55f + (i + 1) * 0.10f, 0.022f, 5, Cable); } Fin(); }
        /// <summary>El frente del semáforo mira al tránsito que llega.</summary>
        void Semaforo(MuebleP o)
        {
            Pinta q = Pinta.De(Tinta.H(0x2b3037)); C.Cilindro(0, 0, 0, 0.20f, 0.16f, 0.4f, 7, q); C.Cilindro(0, 0.4f, 0, 0.10f, 0.08f, 5.7f, 6, q); C.Viga(new V3(0, 5.8f, 0), new V3(-4.4f, 6.0f, 0), 0.10f, 0.10f, q); float r = Mate.Angulo(o.Rot); bool ns = Math.Abs(Mate.Cos(r)) > 0.707f; int g = ns ? CanalVerdeA : CanalVerdeB; Farol(-4.1f, 4.95f, g); Farol(-2.2f, 5.0f, g); Farol(0, 2.9f, g); D.Caja(0.0f, 1.15f, 0.12f, 0.16f, 0.24f, 0.1f, Pinta.De(Amarillo), Lados.SinPiso);
        }
        void Farol(float x, float y, int canal)
        {
            Pinta caja = Pinta.De(Tinta.H(0xc99a2e)), neg = Pinta.De(Negro); C.Caja(x, y, 0.12f, 0.40f, 1.12f, 0.26f, caja, Lados.Todos); C.Panel(x, y + 0.04f, 0.255f, 0.34f, 1.04f, neg); uint[] c = { Tinta.H(0x3ddc7a), Tinta.H(0xffc23c), Tinta.H(0xff4238) };
            for (int i = 0; i < 3; i++) { Pinta l = Pinta.De(c[i]).Emite(1f, canal + i, 0.02f); Marco g = C.M; C.M = g.Hijo(x, y + 0.20f + i * 0.35f, 0.262f, 0); int n = 8, j = C.Ver(new V3(0, 0, 0), new V3(0, 0, 1), l, 0, 0); for (int k = 0; k <= n; k++) { V2 d = Mate.Dir(Mate.DosPI * k / n) * 0.125f; C.Ver(new V3(-d.X, d.Z, 0), new V3(0, 0, 1), l, 0, 0); if (k > 0) C.T(j, j + k, j + k + 1); } C.M = g; D.Caja(x, y + 0.33f + i * 0.35f, 0.33f, 0.28f, 0.03f, 0.16f, neg, Lados.Todos); }
        }
        void Paradero(MuebleP o)
        {
            Pinta f = Pinta.De(Tinta.H(0xc9d0d4)), v = Pinta.De(Tinta.H(0x8fb0be)); for (int i = -1; i <= 1; i += 2) { Palo(C, new V3(i * 1.95f, 0, -0.72f), 2.45f, 0.10f, f); Palo(C, new V3(i * 1.95f, 0, 0.55f), 2.45f, 0.10f, f); } C.Caja(0, 2.42f, -0.08f, 4.3f, 0.14f, 1.75f, f, Lados.Todos); C.Caja(0, 2.56f, -0.08f, 3.9f, 0.10f, 1.4f, Pinta.De(Tinta.H(0x3c8a63)), Lados.SinPiso);
            C.Caja(0, 0.55f, -0.72f, 3.8f, 1.6f, 0.05f, v, Lados.Todos); D.Viga(new V3(-1.95f, 0.5f, -0.72f), new V3(1.95f, 0.5f, -0.72f), 0.06f, 0.06f, f); C.Caja(1.95f, 0.45f, -0.1f, 0.12f, 1.75f, 1.0f, Pinta.De(Tinta.H(0xf0e6cc)).Emite(0.55f, Zona, 0.1f), Lados.Todos); AsientoTablas(0, 0.42f, -0.42f, 2.6f); D.Caja(0, 2.40f, 0, 1.6f, 0.05f, 0.16f, Pinta.De(Tinta.H(0xeaf4ff)).Emite(0.9f, Zona, 0.08f), Lados.Todos);
            C.Cilindro(-2.6f, 0, 0.55f, 0.05f, 0.05f, 2.9f, 5, f); C.Caja(-2.6f, 2.25f, 0.55f, 0.62f, 0.72f, 0.05f, Pinta.De(Tinta.H(0x2f7f5d)), Lados.Todos); Letras.Texto(D, "BUS", -2.6f, 2.5f, 0.58f, 0.2f, 0.18f, Pinta.De(Blanco)); K.Focos.Add(new FocoC { Pos = Base.P(new V3(0, 2.2f, 0.4f)), Color = Tinta.H(0xdfeaff), Radio = 6f, Fuerza = 0.45f, Zona = Zona });
        }
        void AsientoTablas(float x, float y, float z, float w) { Pinta m = Pinta.De(MaderaP, Capas.Madera), f = Pinta.De(Fierro); for (int i = 0; i < 3; i++) D.Caja(x, y - 0.03f, z - 0.17f + i * 0.17f, w, 0.05f, 0.14f, m, Lados.Todos); D.Caja(x - w * 0.4f, 0, z, 0.07f, y - 0.03f, 0.4f, f, Lados.Muros); D.Caja(x + w * 0.4f, 0, z, 0.07f, y - 0.03f, 0.4f, f, Lados.Muros); }
        void Banca() { AsientoTablas(0, 0.45f, 0.02f, 1.8f); Pinta m = Pinta.De(MaderaP, Capas.Madera), f = Pinta.De(Fierro); for (int i = 0; i < 2; i++) C.Caja(0, 0.62f + i * 0.20f, -0.24f - i * 0.04f, 1.8f, 0.14f, 0.045f, m, Lados.Todos); D.Viga(new V3(-0.72f, 0.4f, -0.2f), new V3(-0.72f, 1.0f, -0.32f), 0.05f, 0.06f, f); D.Viga(new V3(0.72f, 0.4f, -0.2f), new V3(0.72f, 1.0f, -0.32f), 0.05f, 0.06f, f); C.Caja(0, 0.40f, 0.02f, 1.7f, 0.04f, 0.42f, m, Lados.Todos); }
        void Basurero() { Pinta v = Pinta.De(Tinta.H(0x3d7f5a), Capas.Tabla, 2f), g = Pinta.De(Tinta.H(0x4a5157)); C.Caja(0, 0.08f, 0, 0.50f, 0.78f, 0.50f, v); for (int i = 0; i < 4; i++) Palo(C, new V3(((i & 1) * 2 - 1) * 0.27f, 0, ((i >> 1) * 2 - 1) * 0.27f), 1.06f, 0.07f, g); C.Cilindro(0, 1.04f, 0, 0.48f, 0.16f, 0.16f, 4, g, true, false); D.Caja(0, 0.86f, 0, 0.40f, 0.03f, 0.40f, Pinta.De(Negro), Lados.Todos); }
        void Contenedor() { uint c = Az.Prob(0.6f) ? Tinta.H(0x3f7a55) : Tinta.H(0x456a86); Pinta q = Pinta.De(c, Capas.Tabla, 1.3f); C.Caja(0, 0.16f, 0, 1.1f, 0.98f, 1.9f, q); C.Cara(new V3(0.6f, 1.36f, -0.98f), new V3(-0.6f, 1.2f, -0.98f), new V3(-0.6f, 1.2f, 0.98f), new V3(0.6f, 1.36f, 0.98f), Pinta.De(Tinta.Por(c, 0.7f))); C.Caja(0, 1.12f, 0, 1.18f, 0.08f, 1.98f, Pinta.De(Tinta.Por(c, 0.7f)), Lados.Todos); C.Tri(new V3(0.6f, 1.36f, 0.98f), new V3(-0.6f, 1.2f, 0.98f), new V3(0.6f, 1.2f, 0.98f), Pinta.De(Tinta.Por(c, 0.6f))); C.Tri(new V3(0.6f, 1.2f, -0.98f), new V3(-0.6f, 1.2f, -0.98f), new V3(0.6f, 1.36f, -0.98f), Pinta.De(Tinta.Por(c, 0.6f))); C.Cara(new V3(0.6f, 1.2f, -0.98f), new V3(0.6f, 1.36f, -0.98f), new V3(0.6f, 1.36f, 0.98f), new V3(0.6f, 1.2f, 0.98f), Pinta.De(Tinta.Por(c, 0.6f))); for (int i = 0; i < 4; i++) D.Caja(((i & 1) * 2 - 1) * 0.42f, 0, ((i >> 1) * 2 - 1) * 0.75f, 0.12f, 0.17f, 0.16f, Pinta.De(Negro)); if (Az.Prob(0.6f)) { D.Bola(new V3(0.9f, 0.28f, Az.Entre(-0.6f, 0.6f)), 0.34f, 0.30f, 0.34f, 7, 4, Pinta.De(Tinta.H(0x23262b)), -0.9f, Az, 0.12f); } }
        void Afiche(MuebleP o) { Pinta f = Pinta.De(Fierro); D.Caja(0, 0, 0, 0.08f, 1.0f, 1.6f, f, Lados.Muros); C.Caja(0, 1.0f, 0, 0.12f, 1.5f, 1.9f, Pinta.De(Tinta.H(0xe8d9b4)), Lados.Todos); string t = o.Texto; int k = t.IndexOf(':'); string a = k > 0 ? t.Substring(0, k) : t, b = k > 0 ? t.Substring(k + 1).Trim(' ', '\'') : ""; for (int s = 0; s < 2; s++) { Fija(Base.Hijo(s == 0 ? 0.065f : -0.065f, 0, 0, s == 0 ? Mate.PI * 0.5f : -Mate.PI * 0.5f)); D.Panel(0, 1.9f, 0.003f, 1.8f, 0.5f, Pinta.De(Tinta.H(0x8a3550))); Letras.Texto(D, a.ToUpperInvariant(), 0, 2.02f, 0.01f, 0.26f, 0.18f, Pinta.De(Tinta.H(0xffe7b0)).Emite(0.3f, Zona, 0.1f), 0, 0, 1.65f); Parrafo(D, b, 0, 1.68f, 0.01f, 0.13f, 1.7f, Pinta.De(Tinta.H(0x3a2a35))); } Fin(); }
        /// <summary>Texto en varias líneas, de arriba hacia abajo.</summary>
        public static void Parrafo(Malla m, string t, float x, float y, float z, float alto, float ancho, Pinta q) { string lin = ""; foreach (string p in t.Split(' ')) { string s = lin == "" ? p : lin + " " + p; if (Letras.Ancho(s, alto) > ancho && lin != "") { Letras.Texto(m, lin, x, y, z, alto, 0.16f, q, 0, 0, ancho); y -= alto * 1.75f; lin = p; } else lin = s; } if (lin != "") Letras.Texto(m, lin, x, y, z, alto, 0.16f, q, 0, 0, ancho); }
        /// <summary>Pórtico verde de carretera en las salidas del mapa.</summary>
        void Salida(MuebleP o)
        {
            V2 cen = (K.Pl.Min + K.Pl.Max) * 0.5f, a, d; int c; K.Piso.Campos.Cerca(o.Pos, out a, out d, out c); if (V2.Punto(cen - o.Pos, d) < 0) d = -d; float an = c >= 0 ? K.Pl.Calles[c].Ancho * 0.5f + K.Pl.Calles[c].Vereda - 0.4f : 7f; En(o.Pos + d * 5f, Mate.Rumbo(d)); Pinta f = Pinta.De(Metal), v = Pinta.De(Tinta.H(0x1f6b45)); C.Cilindro(-an, 0, 0, 0.16f, 0.14f, 7.6f, 7, f); C.Cilindro(an, 0, 0, 0.16f, 0.14f, 7.6f, 7, f); C.Viga(new V3(-an, 7.3f, 0), new V3(an, 7.3f, 0), 0.2f, 0.2f, f); C.Viga(new V3(-an, 6.0f, 0), new V3(an, 6.0f, 0), 0.16f, 0.16f, f);
            C.Caja(0, 5.7f, 0.15f, Math.Min(an * 1.6f, 9f), 1.9f, 0.12f, v, Lados.Todos); Borde(D, 0, 5.8f, Math.Min(an * 1.6f, 9f) - 0.4f, 1.7f, 0.06f, 0.22f, Pinta.De(Blanco)); Letras.Texto(C, o.Texto, 0, 6.35f, 0.225f, 0.72f, 0.17f, Pinta.De(Blanco).Emite(0.35f, Zona, 0.1f), 0, 0, Math.Min(an * 1.6f, 9f) - 1f);
            Pinta am = Pinta.De(Amarillo), ne = Pinta.De(Negro); for (int i = -2; i <= 2; i++) { float x = i * an * 0.44f; C.Caja(x, 0, -3.6f, an * 0.36f, 0.75f, 0.35f, Pinta.De(Tinta.H(0xb8b6b0), Capas.Hormigon)); D.Panel(x, 0.25f, -3.42f, an * 0.30f, 0.22f, (i & 1) == 0 ? am : ne); }
        }

        void Evento(MuebleP o)
        {
            string t = o.Tipo.Substring(7);
            if (t == "lomo_de_toro") { V2 a, d; int c; K.Piso.Campos.Cerca(o.Pos, out a, out d, out c); float an = c >= 0 ? K.Pl.Calles[c].Ancho : 8f; int n = o.Texto.Contains("rodeo") ? 3 : 1; bool grande = o.Texto.Contains("trapenses"); for (int k = 0; k < n; k++) { En(o.Pos + d * ((k - (n - 1) * 0.5f) * 4.5f), Mate.Rumbo(d)); Lomo(an, grande ? 2.6f : 1.5f, grande ? 0.34f : 0.14f); } }
            else if (t == "camara") { Pinta f = Pinta.De(Metal); C.Cilindro(0, 0, 0, 0.10f, 0.08f, 3.6f, 6, f); C.Caja(0, 3.5f, 0.1f, 0.5f, 0.55f, 0.7f, Pinta.De(Tinta.H(0xe4e2da)), Lados.Todos); C.Panel(0, 3.62f, 0.46f, 0.28f, 0.28f, Pinta.De(Tinta.H(0xff5140)).Emite(1f, CanalTitila, 0.05f)); D.Caja(0, 2.2f, 0.12f, 0.75f, 0.75f, 0.05f, Pinta.De(Blanco), Lados.Todos); Letras.Texto(D, "50", 0, 2.4f, 0.15f, 0.34f, 0.2f, Pinta.De(Rojo)); }
            else if (t == "pacos" || t == "corte") { for (int i = -1; i <= 1; i++) { En(o.Pos, o.Rot); ValaPaco(i * 2.3f, t == "corte" ? 0f : -0.4f); } }      // los dos conos de las puntas los pone ModuloConos: se pueden robar
            else if (t == "uber") { En(o.Pos, o.Rot); }
        }
        void Lomo(float an, float l, float h) { int n = 6; Pinta am = Pinta.De(Tinta.H(0xd9a92f), Capas.Asfalto), as_ = Pinta.De(Suelo.ColAsfalto, Capas.Asfalto); for (int i = 0; i < n; i++) { float a = -0.5f + i / (float)n, b = -0.5f + (i + 1f) / n, ya = h * (1f - 4f * a * a), yb = h * (1f - 4f * b * b); int m = (int)(an / 1.1f); for (int k = 0; k < m; k++) { float x0 = -an * 0.5f + k * an / m, x1 = x0 + an / m; C.Cara(new V3(x0, ya + 0.01f, a * l), new V3(x0, yb + 0.01f, b * l), new V3(x1, yb + 0.01f, b * l), new V3(x1, ya + 0.01f, a * l), (k & 1) == 0 ? am : as_); } } }
        void ValaPaco(float x, float z) { Pinta b = Pinta.De(Blanco), r = Pinta.De(Rojo); for (int i = -1; i <= 1; i += 2) { D.Viga(new V3(x + i * 0.85f, 0, z - 0.35f), new V3(x + i * 0.85f, 1.05f, z), 0.06f, 0.06f, b); D.Viga(new V3(x + i * 0.85f, 0, z + 0.35f), new V3(x + i * 0.85f, 1.05f, z), 0.06f, 0.06f, b); } for (int k = 0; k < 8; k++) C.Caja(x - 0.875f + k * 0.25f, 0.72f, z, 0.25f, 0.28f, 0.06f, (k & 1) == 0 ? r : b, Lados.Todos); C.Caja(x, 1.02f, z, 0.14f, 0.16f, 0.14f, Pinta.De(Tinta.H(0xffa63c)).Emite(1f, CanalTitila, 0.05f), Lados.Todos); }
        public void Cono(float x, float z) { Pinta n = Pinta.De(Tinta.H(0xe8702a)); D.Caja(x, 0, z, 0.42f, 0.05f, 0.42f, n.Por(0.8f)); D.Cilindro(x, 0.05f, z, 0.16f, 0.035f, 0.62f, 7, n); D.Cilindro(x, 0.28f, z, 0.115f, 0.08f, 0.16f, 7, Pinta.De(Blanco), false); }

        // ---------- autos ----------
        public void Auto(AutoP a)
        {
            En(a.Pos, a.Rot); uint col = Tinta.Vario(a.Color, Az, 0.05f); Pinta q = Pinta.De(col), v = Pinta.De(Tinta.H(0x26303c), Capas.Vidrio), ne = Pinta.De(Tinta.H(0x1c1f24)), cr = Pinta.De(Tinta.H(0xb7bcc0)); bool cam = a.Camioneta; float w = cam ? 1.92f : 1.78f, l = cam ? 5.0f : 4.3f, y0 = cam ? 0.42f : 0.30f, y1 = cam ? 1.02f : 0.86f, y2 = cam ? 1.75f : 1.42f, hw = w * 0.5f, hl = l * 0.5f;
            // carrocería: perfil con capó y maletero apenas inclinados, como los sedanes cuadrados
            Bloque(C, hw, y0, y1 - 0.10f, -hl, hl, hw, q); float ch = y1 - 0.10f; float z0 = cam ? -0.35f : -hl * 0.88f, z1 = cam ? hl * 0.42f : hl * 0.42f; // hombro
            V3 A = new V3(hw, ch, hl), B = new V3(-hw, ch, hl), A2 = new V3(hw * 0.94f, y1, z1), B2 = new V3(-hw * 0.94f, y1, z1); C.Cara(A, A2, B2, B, q.Por(1.06f)); C.Tri(new V3(hw, ch, z1), A2, A, q); C.Tri(B, B2, new V3(-hw, ch, z1), q);
            V3 E = new V3(hw, ch, -hl), F = new V3(-hw, ch, -hl), E2 = new V3(hw * 0.94f, y1, z0), F2 = new V3(-hw * 0.94f, y1, z0); if (!cam) { C.Cara(F, F2, E2, E, q.Por(1.04f)); C.Tri(E, E2, new V3(hw, ch, z0), q); C.Tri(new V3(-hw, ch, z0), F2, F, q); }
            C.Cara(new V3(hw, ch, z0), E2, A2, new V3(hw, ch, z1), q); C.Cara(new V3(-hw, ch, z1), B2, F2, new V3(-hw, ch, z0), q);
            float t0 = cam ? -0.25f : -hl * 0.46f, t1 = hl * 0.10f, cw = hw * 0.80f; V3 a0 = new V3(hw * 0.94f, y1, z0), a1 = new V3(hw * 0.94f, y1, z1), b0 = new V3(cw, y2, t0), b1 = new V3(cw, y2, t1); // cabina
            VidrioLado(a0, b0, b1, a1, v, q, 1f); VidrioLado(new V3(-a1.X, a1.Y, a1.Z), new V3(-b1.X, b1.Y, b1.Z), new V3(-b0.X, b0.Y, b0.Z), new V3(-a0.X, a0.Y, a0.Z), v, q, 1f); VidrioLado(a1, b1, new V3(-b1.X, b1.Y, b1.Z), new V3(-a1.X, a1.Y, a1.Z), v, q, 0f); VidrioLado(new V3(-a0.X, a0.Y, a0.Z), new V3(-b0.X, b0.Y, b0.Z), b0, a0, v, q, 0f); C.Cara(new V3(-cw, y2, t0), new V3(-cw, y2, t1), b1, b0, q.Por(1.08f));
            if (cam) { C.Cara(new V3(-hw, ch, -hl), new V3(-hw, ch + 0.08f, z0), new V3(hw, ch + 0.08f, z0), new V3(hw, ch, -hl), Pinta.De(Tinta.H(0x2a2e33), Capas.Tabla)); C.Caja(hw - 0.04f, ch, (-hl + z0) * 0.5f, 0.08f, 0.24f, z0 + hl, q, Lados.Todos); C.Caja(-hw + 0.04f, ch, (-hl + z0) * 0.5f, 0.08f, 0.24f, z0 + hl, q, Lados.Todos); C.Caja(0, ch, -hl + 0.04f, w, 0.24f, 0.08f, q, Lados.Todos); }
            C.Caja(0, y0 - 0.06f, 0, w * 0.96f, 0.22f, l + 0.16f, ne, Lados.Todos); // parachoques corrido
            float rr = cam ? 0.40f : 0.33f, ez = hl * 0.64f; for (int i = 0; i < 4; i++) { float x = ((i & 1) * 2 - 1) * (hw - 0.02f), z = ((i >> 1) * 2 - 1) * ez; Rueda(C, x, rr, z, rr, (i & 1) == 1 ? 1f : -1f, ne, cr); }
            float yf = (y0 + ch) * 0.5f + 0.06f; for (int i = -1; i <= 1; i += 2) { C.Panel(i * hw * 0.68f, yf - 0.09f, hl + 0.012f, 0.40f, 0.20f, Pinta.De(Tinta.H(0xe9e6d6))); D.Panel(i * hw * 0.94f, yf - 0.09f, hl + 0.014f, 0.10f, 0.20f, Pinta.De(Tinta.H(0xe08a2c))); } D.Panel(0, yf - 0.09f, hl + 0.012f, w * 0.42f, 0.20f, ne); D.Panel(0, y0 + 0.02f, hl + 0.09f, 0.5f, 0.12f, Pinta.De(Blanco));
            Marco g = Base; Fija(Base.Hijo(0, 0, 0, Mate.PI)); for (int i = -1; i <= 1; i += 2) C.Panel(i * hw * 0.70f, yf - 0.08f, hl + 0.012f, 0.42f, 0.17f, Pinta.De(Tinta.H(0xa8262c))); D.Panel(0, y0 + 0.02f, hl + 0.09f, 0.5f, 0.12f, Pinta.De(Blanco)); Fija(g); for (int i = -1; i <= 1; i += 2) D.Caja(i * (hw + 0.09f), y1 - 0.02f, z1 - 0.18f, 0.18f, 0.13f, 0.10f, ne, Lados.Todos);
            Fin();
        }
        static void Bloque(Malla m, float hw, float y0, float y1, float z0, float z1, float hw2, Pinta q) { m.Caja(0, y0, (z0 + z1) * 0.5f, hw * 2, y1 - y0, z1 - z0, q, Lados.Muros); }
        /// <summary>Paño de cabina: marco del color del auto y vidrio metido.</summary>
        void VidrioLado(V3 a, V3 b, V3 c, V3 d, Pinta v, Pinta q, float pilar) { C.Cara(a, b, c, d, q); V3 n = Malla.Cruz(b - a, d - a).Normal * 0.012f, m = (a + b + c + d) * 0.25f; float k = 0.13f; V3 a2 = V3.Mezcla(a, m, k) + n, b2 = V3.Mezcla(b, m, k) + n, c2 = V3.Mezcla(c, m, k) + n, d2 = V3.Mezcla(d, m, k) + n; if (pilar > 0f) { V3 h0 = V3.Mezcla(a2, d2, 0.47f), h1 = V3.Mezcla(b2, c2, 0.47f), h2 = V3.Mezcla(a2, d2, 0.53f), h3 = V3.Mezcla(b2, c2, 0.53f); C.Cara(a2, b2, h1, h0, v); C.Cara(h2, h3, c2, d2, v); } else C.Cara(a2, b2, c2, d2, v); }
        static void Rueda(Malla m, float x, float y, float z, float r, float s, Pinta g, Pinta aro)
        {
            int n = 10; Pinta q = g; float a = 0.20f; int i0 = m.NV; for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * i / n); V3 nn = new V3(0, d.X, d.Z); m.Ver(new V3(x - s * a, y + d.X * r, z + d.Z * r), nn, q, 0, 0); m.Ver(new V3(x, y + d.X * r, z + d.Z * r), nn, q, 0, 0); if (i > 0) { int j = i0 + i * 2; if (s < 0) { m.T(j - 2, j + 1, j - 1); m.T(j - 2, j, j + 1); } else { m.T(j - 2, j - 1, j + 1); m.T(j - 2, j + 1, j); } } }
            for (int t = 0; t < 2; t++) { float rr = t == 0 ? r : r * 0.62f, xx = x + s * t * 0.012f; int c = m.Ver(new V3(xx, y, z), new V3(s, 0, 0), t == 0 ? g : aro, 0, 0); for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * i / n) * rr; m.Ver(new V3(xx, y + d.X, z + d.Z), new V3(s, 0, 0), t == 0 ? g : aro, 0, 0); if (i > 0) { if (s < 0) m.T(c, c + i, c + i + 1); else m.T(c, c + i + 1, c + i); } } }
        }

        // ---------- puentes ----------
        public void Puente(PuenteP p)
        {
            En(p.Pos, p.Rot); float an = p.Ancho * 0.5f, lb = Math.Max(4f, p.Largo - 2.6f); Pinta h = Pinta.De(Tinta.H(0xb5b2ab), Capas.Hormigon), f = Pinta.De(Tinta.H(0x3e5a6a)); int n = 7; Func<float, float> y = z => { float k = z / (p.Largo * 0.5f); return p.Alto * (1f - k * k) + Cotas.Vereda; };
            for (int s = -1; s <= 1; s += 2) for (int i = 0; i < n; i++)
                {
                    float z0 = -lb * 0.5f + i * lb / n, z1 = z0 + lb / n, x = s * (an - 0.10f); V3 a = new V3(x, y(z0), z0), b = new V3(x, y(z1), z1); C.Viga(a + new V3(0, 0.10f, 0), b + new V3(0, 0.10f, 0), 0.26f, 0.24f, h); C.Viga(a + new V3(0, p.Baranda - 0.12f, 0), b + new V3(0, p.Baranda - 0.12f, 0), 0.10f, 0.08f, f); C.Viga(a + new V3(0, p.Baranda * 0.55f, 0), b + new V3(0, p.Baranda * 0.55f, 0), 0.05f, 0.05f, f);
                    int m = 8; for (int k = 0; k < m; k++) Palo(D, V3.Mezcla(a, b, k / (float)m) + new V3(0, 0.2f, 0), p.Baranda - 0.3f, 0.035f, f); C.Caja(x, a.Y - 0.02f, z0, 0.30f, p.Baranda + 0.10f, 0.30f, h); if (i == n - 1) C.Caja(x, b.Y - 0.02f, z1, 0.30f, p.Baranda + 0.10f, 0.30f, h);
                }
            if (p.Rio) for (int i = -1; i <= 1; i++) { float z = i * p.Largo * 0.25f; C.Caja(0, -4f, z, p.Ancho * 0.72f, 3.5f, 1.2f, h.Por(0.85f), Lados.Muros); C.Caja(0, -0.95f, z, p.Ancho * 0.92f, 0.5f, 1.6f, h.Por(0.9f), Lados.Todos); }
            Fin();
        }

        // ---------- marcas viales ----------
        void Raya(Malla m, V2 a, V2 b, float an, Pinta q, float y) { V2 d = (b - a).Normal, s = d.Derecha * (an * 0.5f); Campo c = K.Piso.Campos; float ya = y + c.Puente(a), yb = y + c.Puente(b); m.Cara((a - s).Con(ya), (b - s).Con(yb), (b + s).Con(yb), (a + s).Con(ya), q); }
        public void Marcas(CalleP c, int idx)
        {
            if (!c.Rodada) return; Pinta am = Pinta.De(Tinta.H(0xd8a83a), Capas.Asfalto), bl = Pinta.De(Tinta.H(0xd9d9d4), Capas.Asfalto); Campo f = K.Piso.Campos; const float y = 0.018f; float falta = 0f; bool puentes = false;
            for (int i = 1; i < c.Pts.Count; i++)
            {
                V2 a = c.Pts[i - 1], b = c.Pts[i], d = (b - a).Normal, s = d.Derecha; float l = V2.Dist(a, b); puentes = f.CercaPuente((a + b) * 0.5f, l * 0.5f);
                // eje amarillo segmentado: 3 m pintado, 4 m vacío
                if (c.Tipo != "pasaje") for (float t = falta; t < l; t += 7f) { V2 p = a + d * t, q = a + d * Math.Min(l, t + 3f); if (f.Otras(p, idx) > 3.2f && f.Otras(q, idx) > 3.2f) Raya(En1(p), p, q, 0.16f, am, y); if (t + 7f >= l) { falta = t + 7f - l; break; } }
                if (c.Tipo == "pasaje") continue; float paso = puentes ? 4f : 16f, bor = c.Ancho * 0.5f - 0.42f; // bordes blancos continuos
                for (int k = -1; k <= 1; k += 2) for (float t = 0; t < l; t += paso) { float u = Math.Min(l, t + paso); Orilla(a + d * t + s * (bor * k), a + d * u + s * (bor * k), idx, bl, y, 0); }
            }
        }
        Malla En1(V2 p) { Malla m = K.En(p)[Nivel.Suelo]; m.M = Marco.Mundo; return m; }
        void Orilla(V2 a, V2 b, int idx, Pinta q, float y, int n) { Campo f = K.Piso.Campos; bool la = f.Otras(a, idx) > 0.9f, lb = f.Otras(b, idx) > 0.9f, lm = f.Otras((a + b) * 0.5f, idx) > 0.9f; if (la && lb && lm) { Raya(En1(a), a, b, 0.13f, q, y); return; } if (n > 4 || !la && !lb && !lm) return; V2 m = (a + b) * 0.5f; Orilla(a, m, idx, q, y, n + 1); Orilla(m, b, idx, q, y, n + 1); }
        /// <summary>Pasos de cebra y línea de detención en las llegadas a un cruce.</summary>
        public void Cruce(V2 p)
        {
            Pinta bl = Pinta.De(Tinta.H(0xdedcd4), Capas.Asfalto); Campo f = K.Piso.Campos; int brazos = 0; foreach (CalleP c in K.Pl.Calles) if (c.Rodada) foreach (V2 q in c.Pts) if (V2.Dist2(q, p) < 1f) { brazos++; break; } if (brazos < 2) return; bool avenida = false; foreach (CalleP c in K.Pl.Calles) if (c.Avenida) foreach (V2 q in c.Pts) if (V2.Dist2(q, p) < 1f) avenida = true; if (!avenida) return; foreach (RotondaP r in K.Pl.Rotondas) if (V2.Dist(r.Pos, p) < r.Radio + 4f) return;
            for (int ci = 0; ci < K.Pl.Calles.Count; ci++)
            {
                CalleP c = K.Pl.Calles[ci]; if (!c.Rodada || c.Tipo == "pasaje") continue; for (int i = 0; i < c.Pts.Count; i++) if (V2.Dist2(c.Pts[i], p) < 1f) for (int s = -1; s <= 1; s += 2)
                        {
                            int j = i + s; if (j < 0 || j >= c.Pts.Count) continue; V2 d = (c.Pts[j] - c.Pts[i]).Normal; float seg = V2.Dist(c.Pts[j], c.Pts[i]), t = 3f; while (t < Math.Min(seg - 4f, 26f) && Math.Min(f.Otras(p + d * t + d.Derecha * (c.Ancho * 0.45f), ci), f.Otras(p + d * t - d.Derecha * (c.Ancho * 0.45f), ci)) < 0.7f) t += 0.5f; if (t >= Math.Min(seg - 4f, 26f) || f.CercaPuente(p + d * (t + 2f), 0f)) continue;
                            int n = (int)((c.Ancho - 1.0f) / 1.0f); for (int k = 0; k < n; k++) { V2 q = p + d * t + d.Derecha * (-(n - 1) * 0.5f + k); Raya(En1(q), q, q + d * 2.6f, 0.52f, bl, 0.022f); }
                            V2 l0 = p + d * (t + 3.5f) + d.Derecha * (s > 0 == true ? -c.Ancho * 0.25f : -c.Ancho * 0.25f); V2 m0 = l0 - d.Derecha * (c.Ancho * 0.21f), m1 = l0 + d.Derecha * (c.Ancho * 0.21f); Raya(En1(l0), m0, m1, 0.34f, bl, 0.022f);
                        }
            }
        }
        public void Estacionamiento(EstacionP e)
        {
            Pinta bl = Pinta.De(Tinta.H(0xd4d3cd), Capas.Asfalto), tope = Pinta.De(Tinta.H(0x9fb0bb), Capas.Hormigon); float w = e.Tam.X, d = e.Tam.Z; En(e.Pos, e.Rot); List<float> filas = new List<float>(); if (d >= 16f) filas.Add(d * 0.5f - 2.9f); filas.Add(-(d * 0.5f - 2.9f)); if (d >= 30f) { filas.Add(2.6f); filas.Add(-2.6f); } Malla m = Celda[Nivel.Suelo]; Marco g = m.M; m.M = Base; int n = (int)((w - 1f) / 2.7f);
            foreach (float z in filas) for (int i = 0; i <= n; i++) { float x = -w * 0.5f + 0.55f + i * 2.7f; m.Cara(new V3(x - 0.06f, 0.02f, z - 2.4f), new V3(x - 0.06f, 0.02f, z + 2.4f), new V3(x + 0.06f, 0.02f, z + 2.4f), new V3(x + 0.06f, 0.02f, z - 2.4f), bl); if (i < n) { float zt = z + (Math.Abs(z) > 5f || filas.Count < 3 ? Math.Sign(z) * 2.45f : -Math.Sign(z) * 2.45f); C.Caja(x + 1.35f, 0, zt, 1.75f, 0.14f, 0.20f, tope); } }
            m.M = g; for (int s = -1; s <= 1; s += 2) if (w > 24f || s > 0) { FocoAlto(s * w * 0.27f, 0f); } Fin();
        }
        void FocoAlto(float x, float z) { Pinta q = Pinta.De(Tinta.H(0x3a414a)); C.Caja(x, 0, z, 0.6f, 0.5f, 0.6f, Pinta.De(Tinta.H(0xb0aea8), Capas.Hormigon)); C.Cilindro(x, 0.5f, z, 0.11f, 0.08f, 6.6f, 6, q); for (int s = -1; s <= 1; s += 2) { C.Viga(new V3(x, 7f, z), new V3(x, 7.1f, z + s * 0.9f), 0.07f, 0.07f, q); C.Caja(x, 7.0f, z + s * 1.1f, 0.34f, 0.12f, 0.7f, q, Lados.SinPiso); C.Caja(x, 6.96f, z + s * 1.1f, 0.28f, 0.04f, 0.6f, Pinta.De(Tinta.H(0xfff0cf)).Emite(1f, Zona, 0.06f), Lados.Todos); } K.Focos.Add(new FocoC { Pos = Base.P(new V3(x, 6.9f, z)), Color = Tinta.H(0xffc880), Radio = 16f, Fuerza = 1.0f, Zona = Zona }); }
        public void Grifo() { Pinta r = Pinta.De(Tinta.H(0xc2352f)); D.Cilindro(0, 0, 0, 0.17f, 0.17f, 0.10f, 8, r); D.Cilindro(0, 0.10f, 0, 0.12f, 0.12f, 0.50f, 8, r); D.Cilindro(0, 0.60f, 0, 0.15f, 0.05f, 0.18f, 8, r); D.Barra(new V3(-0.22f, 0.42f, 0), new V3(0.22f, 0.42f, 0), 0.065f, 6, r.Por(0.85f), true); D.Barra(new V3(0, 0.42f, 0), new V3(0, 0.42f, 0.2f), 0.08f, 6, r.Por(0.85f), true); }
        public void Macetero() { Pinta m = Pinta.De(Tinta.H(0xc58a4c), Capas.Madera); C.Caja(0, 0, 0, 1.7f, 0.62f, 0.75f, m); D.Caja(0, 0.56f, 0.38f, 1.82f, 0.08f, 0.08f, m.Por(0.8f), Lados.Todos); D.Caja(0, 0.56f, -0.38f, 1.82f, 0.08f, 0.08f, m.Por(0.8f), Lados.Todos); for (int i = 0; i < 4; i++) D.Bola(new V3(-0.6f + i * 0.4f, 0.68f, Az.Entre(-0.1f, 0.1f)), 0.30f, 0.24f, 0.30f, 6, 3, Pinta.De(Tinta.Vario(Tinta.H(0x558a45), Az, 0.12f), Capas.Hoja), -0.4f, Az, 0.15f); }
        public void Alcantarilla(V2 p, float y) { Malla m = K.En(p)[Nivel.Suelo]; m.M = new Marco(p.Con(y), 0f); m.Disco(0, 0, 0, 0.42f, 10, Pinta.De(Tinta.H(0x6b7075), Capas.Baldosa, 1.6f)); m.M = Marco.Mundo; }
        /// <summary>Señal de tránsito: 0 PARE, 1 nombre de calle doble, 2 ceda.</summary>
        public void SenalPare() { Pinta f = Pinta.De(Metal); C.Cilindro(0, 0, 0, 0.04f, 0.04f, 2.3f, 5, f); List<V2> p = new List<V2>(); C.M = D.M = Base.Hijo(0, 2.25f, 0.05f, 0f); int n = 8; for (int t = 0; t < 2; t++) { float r = t == 0 ? 0.40f : 0.35f; Pinta q = t == 0 ? Pinta.De(Blanco) : Pinta.De(Rojo); int c = C.Ver(new V3(0, 0, t * 0.01f), new V3(0, 0, 1), q, 0, 0); for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * (i + 0.5f) / n) * r; C.Ver(new V3(-d.X, d.Z, t * 0.01f), new V3(0, 0, 1), q, 0, 0); if (i > 0) C.T(c, c + i, c + i + 1); } } { int c = C.Ver(new V3(0, 0, -0.01f), new V3(0, 0, -1), f, 0, 0); for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * (i + 0.5f) / n) * 0.40f; C.Ver(new V3(d.X, d.Z, -0.01f), new V3(0, 0, -1), f, 0, 0); if (i > 0) C.T(c, c + i, c + i + 1); } } Letras.Texto(D, "PARE", 0, -0.09f, 0.02f, 0.19f, 0.2f, Pinta.De(Blanco)); Fin(); }
        public void SenalCalle(string a, float ra, string b, float rb) { Pinta f = Pinta.De(Metal), v = Pinta.De(Tinta.H(0x1f5a8a)); C.Cilindro(0, 0, 0, 0.045f, 0.045f, 2.9f, 5, f); for (int k = 0; k < 2; k++) { string t = k == 0 ? a : b; float r = k == 0 ? ra : rb; if (t == "") continue; float w = Math.Min(2.3f, Letras.Ancho(t, 0.17f) + 0.3f); for (int s = 0; s < 2; s++) { C.M = D.M = new Marco(Base.P(new V3(0, 2.45f + k * 0.34f, 0)), r + s * Mate.PI); C.Panel(0, 0, 0.025f, w, 0.30f, v); Letras.Texto(D, t, 0, 0.07f, 0.032f, 0.16f, 0.17f, Pinta.De(Blanco), 0, 0, w - 0.2f); } } Fin(); }
    }
}
