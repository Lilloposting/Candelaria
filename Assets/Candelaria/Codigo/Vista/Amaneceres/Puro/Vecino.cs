using System;
using System.Collections.Generic;

namespace Cande.Amanecer
{
    /// <summary>Los que ya están despiertos cuando uno amanece: la Vieja del Pepo, la Tía Pocha, un paco, la cajera y gente que va a trabajar. Parados, miran a -Z y miden 1,4 m.</summary>
    public static class Vecino
    {
        public static readonly string[] Tipos = { "vieja", "pocha", "paco", "cajera", "oficinista", "senora" };
        static V3 P(float x, float y, float z) { return new V3(x, y, z); }
        /// <summary>Opciones: cara (2 despierto, 3 retando, 0 durmiendo), der / izq = alto, jarra, frente, abajo, espera; lleva = chancla, termo, taza, mopa, maletin, celular; mira = grados que gira la cabeza.</summary>
        public static void Poner(Barro b, string tipo, Arg a)
        {
            Rasgos r = new Rasgos { Id = tipo }; int cara = 2; string der = "abajo", izq = "abajo", lleva = ""; Pinta ropa = new Pinta(0x6EC5E9, Mat.Tela), adorno = 0xFFFFFF; bool vestido = true, leopardo = false; float alto = 1f;
            switch (tipo)
            {
                case "vieja": r.Piel = 0xF4A6B8; r.Sec = 0xFFE4E8; r.Pelo = 0xD8D4DC; r.Peinado = "tubos"; r.Cosa = "gafas"; cara = 3; der = "alto"; izq = "jarra"; lleva = "chancla"; ropa = new Pinta(0x6EC5E9, Mat.Tela); adorno = 0xF6F1E6; alto = 0.94f; break;
                case "pocha": r.Piel = 0xC9628F; r.Sec = 0xF2C14E; r.Pelo = 0xE8862E; r.Peinado = "melena"; r.Cosa = "labial"; der = "frente"; izq = "jarra"; lleva = "termo"; ropa = new Pinta(0xE8B45A, Mat.Peluche); leopardo = true; adorno = 0xD6336C; r.Ancho = 1.1f; break;
                case "paco": r.Piel = 0x6A8A5A; r.Sec = 0xC8D8A8; r.Pelo = 0x2A2A22; r.Peinado = "corto"; r.Cosa = "gorra"; r.CosaC = 0x3E6A3E; ropa = new Pinta(0x3E6A3E, Mat.Tela); adorno = 0xE8F03A; vestido = false; der = "frente"; lleva = "taza"; izq = "jarra"; r.Ancho = 1.15f; break;
                case "cajera": r.Piel = 0xC8453A; r.Sec = 0xFFD23F; r.Pelo = 0x4A2418; r.Peinado = "melena"; r.Cosa = "visera"; r.CosaC = 0xFFC92E; ropa = new Pinta(0xB3261E, Mat.Tela); adorno = 0xFFD23F; vestido = false; der = "costado"; izq = "costado"; lleva = "mopa"; break;
                case "oficinista": r.Piel = 0xB89A7A; r.Sec = 0xE8D8C0; r.Pelo = 0x3A2A20; r.Peinado = "ordenado"; ropa = new Pinta(0x3A4460, Mat.Tela); adorno = 0xFDFBF2; vestido = false; lleva = "maletin"; izq = "espera"; break;
                case "senora": r.Piel = 0x8AA8C0; r.Sec = 0xE0ECF4; r.Pelo = 0x6A5A6A; r.Peinado = "melena"; r.Cosa = "gafas"; ropa = new Pinta(0x8A4A7A, Mat.Puntos); adorno = 0xF2C14E; der = "espera"; lleva = "celular"; break;
            }
            cara = a.E("cara", cara); der = a.T("der", der); izq = a.T("izq", izq); lleva = a.T("lleva", lleva); if (a.Si("c")) ropa = a.C("c", 0, Mat.Tela); Pinta piel = new Pinta(r.Piel, Mat.Peluche), sec = new Pinta(r.Sec, Mat.Peluche), punta = piel.Hacia(r.Sec, 0.6f); float w = r.Ancho; Arg an = a; b.Entra(0, 0, 0, 0f, 0f, 0f, alto);
            b.Viva("respira", 0, 0, 0, 0.35f, c =>
            {
                for (int s = -1; s <= 1; s += 2) { c.Tubo(new[] { P(s * 0.095f * w, 0.44f, 0), P(s * 0.10f * w, 0.07f, 0) }, 0.075f, 0.06f, vestido ? piel : ropa.Por(0.7f), 8, 1); if (tipo == "pocha") { c.Bola(s * 0.10f, 0.075f, -0.045f, 0.066f, 0.045f, 0.11f, new Pinta(0xF29AC0, Mat.Peluche), 11, 7); c.Torno(s * 0.10f, 0, 0.05f, 8, 0xC8352E, 0.015f, 0f, 0.028f, 0.07f); } else c.Bola(s * 0.10f * w, 0.045f, -0.045f, 0.068f, 0.045f, 0.115f, vestido ? new Pinta(tipo == "vieja" ? 0xF57AA8u : 0x3A2A30u) : new Pinta(0x1B1B20, Mat.Brillo), 11, 7); }
                c.Forma(16, 11, (u, v) => { float t = Mate.PI * v, y = -Mate.Cos(t), s = Mate.Sen(t), k = 1f - 0.14f * y; V2 d = Mate.Dir(Mate.DosPI * u); return P(d.X * s * 0.205f * k * w, 0.66f + y * 0.32f, d.Z * s * 0.18f * k * w); }, vestido ? sec : ropa, true, P(0, 0.66f, 0));
                if (vestido) { float bajo = 0.07f; c.Forma(24, 12, (u, v) => { V2 d = Mate.Dir(Mate.DosPI * u); float y = Mate.Mezcla(bajo, 0.90f, v), rad = v < 0.55f ? Mate.Mezcla(0.29f, 0.235f, v / 0.55f) : Mate.Mezcla(0.235f, 0.15f, Mate.Suave((v - 0.55f) / 0.45f)); rad += 0.010f * Mate.Sen(u * Mate.DosPI * 9f) * (1f - v); return P(d.X * rad * w, y, d.Z * rad * 0.90f * w); }, ropa, true, P(0, 0.5f, 0), (u, v) => leopardo && Mate.Sen(u * 47f + 3f * Mate.Sen(v * 21f)) * Mate.Sen(v * 38f + 2f * Mate.Sen(u * 25f)) > 0.42f ? new Pinta(0x5A3018, Mat.Peluche) : v < 0.07f || v > 0.95f ? new Pinta(adorno.C, Mat.Tela) : tipo == "vieja" && (int)(v * 12f) % 3 == 0 ? ropa.Por(0.90f) : ropa); c.Tubo(new[] { P(0.0f, 0.88f, -0.14f * w), P(0.02f, 0.6f, -0.222f * w), P(0.02f, 0.1f, -0.262f * w) }, 0.012f, 0.012f, adorno, 6, 3); List<V3> ci = new List<V3>(); for (int i = 0; i <= 18; i++) { V2 d = Mate.Dir(i * Mate.DosPI / 18f); ci.Add(P(d.X * 0.242f * w, 0.53f, d.Z * 0.222f * w)); } c.Tubo(ci, 0.018f, 0.018f, adorno, 6, 1); }
                else if (tipo == "paco") { for (int i = 0; i < 2; i++) c.Torno(0, 0.56f + i * 0.16f, 0, 18, new Pinta(adorno.C, 0, 0.25f), 0.232f * w, 0f, 0.224f * w, 0.055f); c.Estrella(0.10f, 0.80f, -0.19f * w, 0.035f, 0.012f, new Pinta(0xE8BE4A, Mat.Metal)); }
                else if (tipo == "cajera") { c.Caja(0, 0.38f, -0.195f, 0.28f, 0.36f, 0.03f, adorno, 0.02f); c.Caja(0.07f, 0.78f, -0.185f, 0.10f, 0.05f, 0.02f, 0xFDFBF2, 0.004f); }
                else { c.Prisma(0, 0.80f, -0.205f, 0.03f, adorno, -0.06f, 0.10f, 0.06f, 0.10f, 0f, -0.20f); c.Prisma(0, 0.80f, -0.222f, 0.012f, 0xC8352E, -0.018f, 0.08f, 0.018f, 0.08f, 0.026f, -0.16f, 0, -0.20f, -0.026f, -0.16f); }
                Pinta man = tipo == "cajera" ? piel : ropa; V3 hd = Brazo(c, 1f, der, w, man, punta, tipo == "cajera" ? piel : ropa), hi = Brazo(c, -1f, izq, w, man, punta, tipo == "cajera" ? piel : ropa); Carga(c, lleva, hd, hi);
            });
            b.Viva(cara == 3 ? "despierta" : "cabeza", Marco.De(P(0, 1.10f, -0.03f), -a.N("mira"), a.N("baja", cara == 0 ? 16f : -4f)), 0.35f, c => Dormilon.Cabeza(c, r, piel, sec, cara)); b.Sale();
        }
        static V3 Brazo(Barro b, float s, string pose, float w, Pinta manga, Pinta mano, Pinta q)
        {
            V3 h = P(s * 0.175f * w, 0.84f, 0), c = P(s * 0.27f * w, 0.62f, 0.02f), m = P(s * 0.25f * w, 0.42f, -0.06f); switch (pose) { case "alto": c = P(s * 0.38f * w, 0.92f, -0.04f); m = P(s * 0.40f * w, 1.22f, -0.12f); break; case "jarra": c = P(s * 0.43f * w, 0.68f, 0.04f); m = P(s * 0.23f * w, 0.52f, -0.10f); break; case "frente": c = P(s * 0.29f * w, 0.62f, -0.06f); m = P(s * 0.17f * w, 0.66f, -0.31f); break; case "costado": c = P(s > 0 ? 0.34f : -0.12f, 0.64f, s > 0 ? -0.02f : -0.24f); m = P(0.36f, s > 0 ? 0.86f : 0.62f, -0.22f); break; case "espera": c = P(s * 0.28f * w, 0.62f, -0.04f); m = P(s * 0.15f * w, 0.86f, -0.27f); break; }
            b.Tubo(new[] { h, c, m }, 0.070f, 0.052f, q, 8, 4); b.Bola(m.X, m.Y, m.Z, 0.060f, mano, 10, 7); return m;
        }
        static void Carga(Barro b, string q, V3 d, V3 i)
        {
            switch (q)
            {
                case "chancla": b.Entra(d.X, d.Y + 0.05f, d.Z - 0.02f, 20f, -62f, 0f); b.Bola(0, 0.03f, -0.06f, 0.062f, 0.018f, 0.165f, 0x2F9AD0, 14, 6); b.Tubo(new[] { P(-0.05f, 0.045f, 0.0f), P(0, 0.095f, -0.07f), P(0.05f, 0.045f, 0.0f) }, 0.012f, 0.012f, 0xF6F1E6, 6, 3); b.Sale(); break;
                case "termo": b.Entra(d.X, d.Y - 0.10f, d.Z - 0.05f); Objetos.Tabla["termo"](b, Arg.Leer("termo h=0.30 c=C8352E")); b.Sale(); break;
                case "taza": b.Entra(d.X, d.Y + 0.02f, d.Z - 0.06f); Objetos.Tabla["taza"](b, Arg.Leer("taza c=F6F1E6 humo")); b.Sale(); break;
                case "celular": b.Entra(d.X, d.Y - 0.02f, d.Z - 0.05f, 180f, 20f, 0f, 0.55f); Objetos.Tabla["celular"](b, Arg.Leer("celular p=9ACCF0")); b.Sale(); break;
                case "maletin": b.Caja(d.X, d.Y - 0.32f, d.Z, 0.11f, 0.26f, 0.36f, new Pinta(0x5A3420, Mat.Brillo), 0.025f); b.Tubo(new[] { P(d.X, d.Y - 0.06f, d.Z - 0.07f), P(d.X, d.Y, d.Z - 0.05f), P(d.X, d.Y, d.Z + 0.05f), P(d.X, d.Y - 0.06f, d.Z + 0.07f) }, 0.012f, 0.012f, 0x2A1A14, 6, 2); break;
                case "mopa": { b.Entra(d.X + 0.02f, 0, d.Z - 0.03f); Objetos.Tabla["escoba"](b, Arg.Leer("escoba mopa cae=0")); b.Sale(); break; }
                case "revista": b.Entra(d.X, d.Y, d.Z - 0.06f, 0f, -50f); Objetos.Tabla["revista"](b, Arg.Leer("revista")); b.Sale(); break;
            }
        }
    }
}
