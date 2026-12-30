using System;
using System.Collections.Generic;

namespace Cande.Amanecer
{
    /// <summary>Un pedazo de la maqueta que se mueve solo: respira, flota, cuelga, gira. Su malla está en su propio marco.</summary>
    public sealed class Pieza
    {
        public Barro Malla; public Marco Base; public string Anim = ""; public float Fase, Desde = 0f, Hasta = 2f;
        /// <summary>Se ve en este momento de la escena (k = 0..1).</summary>
        public bool Visible(float k) { return k >= Desde && k < Hasta; }
        /// <summary>Humo y zetas: no dan sombra ni se hornean.</summary>
        public bool Aire { get { return Anim == "zzz" || Anim == "vapor"; } }
        /// <summary>Marco a los t segundos. camara: rumbo en grados desde donde mira la cámara, para lo que siempre da la cara.</summary>
        public Marco En(float t, float camara)
        {
            float f = Fase * 7.13f, s; switch (Anim)
            {
                case "respira": { s = Mate.Sen(t * 1.9f + f); Marco m = Base; m.Y = m.Y * (1f + 0.030f * s); m.X = m.X * (1f + 0.012f * s); return m; }
                case "cabeza": { s = Mate.Sen(t * 1.9f + f - 0.5f); Marco m = Base; m.O = m.O + new V3(0f, 0.007f * s, 0f); return m.Por(Marco.De(new V3(0, 0, 0), 0f, 1.6f * s, 0f)); }
                case "despierta": { s = Mate.Uno(1f - Math.Abs(((t * 0.8f + f) % 3f) - 0.2f) * 6f); Marco m = Base; m.O = m.O + new V3(0f, 0.02f * s, 0f); return m.Por(Marco.De(new V3(0, 0, 0), 5f * Mate.Sen(t * 0.9f), 0f, 3f * Mate.Sen(t * 0.7f))); }
                case "zzz": { float k = t * 0.34f + Fase; k -= (float)Math.Floor(k); float g = Mate.Sen(Mate.PI * Mate.Uno(k * 1.02f)); return Marco.De(Base.O + new V3(0.10f * Mate.Sen(k * 7f + f) + 0.16f * k, 0.85f * k, -0.06f * k), -camara, 0f, -12f + 18f * Mate.Sen(k * 5f), 0.02f + (0.45f + 0.75f * k) * g); }
                case "vapor": { float k = t * 0.30f + Fase; k -= (float)Math.Floor(k); return Marco.De(Base.O + new V3(0.05f * Mate.Sen(k * 6f + f), 0.30f * k, 0f), -camara, 0f, 0f, 0.02f + 1.1f * Mate.Sen(Mate.PI * k)); }
                case "orbita": { float a = t * 2.1f + Fase * Mate.DosPI; Marco m = Marco.De(Base.O + new V3(Mate.Sen(a) * 0.36f, 0.05f * Mate.Sen(t * 3f + f), Mate.Cos(a) * 0.36f), t * 160f, 0f, 14f); return m; }
                case "gira": return Base.Por(Marco.De(new V3(0, 0, 0), t * 34f + Fase * 360f));
                case "gira_rapido": return Base.Por(Marco.De(new V3(0, 0, 0), t * 420f));
                case "flota": return Base.Por(Marco.De(new V3(0f, 0.025f * Mate.Sen(t * 1.5f + f), 0f), 4f * Mate.Sen(t * 0.7f + f)));
                case "cuelga": return Base.Por(Marco.De(new V3(0, 0, 0), 0f, 1.2f * Mate.Sen(t * 1.1f + f), 2.6f * Mate.Sen(t * 1.35f + f)));
                case "tiembla": return Base.Por(Marco.De(new V3(0.004f * Mate.Sen(t * 61f), 0.004f * Mate.Sen(t * 47f + 1f), 0f), 0f, 0f, 0.8f * Mate.Sen(t * 53f)));
                case "nada": { float a = t * 0.8f + Fase * Mate.DosPI; return Base.Por(Marco.De(new V3(Mate.Sen(a) * 0.17f, 0.03f * Mate.Sen(t * 1.7f + f), Mate.Cos(a) * 0.06f), a * 57.2958f + 90f)); }
                case "cola": return Base.Por(Marco.De(new V3(0, 0, 0), 16f * Mate.Sen(t * 5f + f)));
                case "late": return Base.Por(Marco.De(new V3(0, 0, 0), 0f, 0f, 0f, 1f + 0.05f * Mate.Uno(Mate.Sen(t * 6.5f + f))));
                case "parpadea": return Mate.Sen(t * 4.5f + f) > -0.2f ? Base : Base.Por(Marco.De(new V3(0, 0, 0), 0f, 0f, 0f, 0.001f));
                default: return Base;
            }
        }
    }

    /// <summary>Foco chico: velador, refri abierto, pantalla.</summary>
    public struct Foco { public V3 P; public float Alcance, Fuerza; public uint Color; }

    /// <summary>Cómo es cada amigo de lejos: colores de su ficha más el peinado y la cosa que lo distingue.</summary>
    public sealed class Rasgos
    {
        public string Id = "", Peinado = "corto", Cosa = ""; public uint Piel = 0xC98F5A, Sec = 0xE8D2B0, Pelo = 0x3A2A20, CosaC = 0x2B2B33, Ropa = 0; public bool ConRopa, Mangas = true; public float Ancho = 1f, Oreja = 1f;
        /// <summary>Cosas puestas, separadas por coma.</summary>
        public bool Lleva(string c) { return Array.IndexOf(Cosa.Split(','), c) >= 0; }
        public Rasgos Con(string cosa) { Rasgos r = (Rasgos)MemberwiseClone(); r.Cosa = r.Cosa == "" ? cosa : r.Cosa + "," + cosa; return r; }
        public static uint Hex(string h, uint def) { uint c; h = (h ?? "").TrimStart('#'); return uint.TryParse(h, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out c) ? c : def; }
    }

    /// <summary>Un monito dormido: cuerpo, cabeza con los ojos cerrados y la misma cabeza con un ojo abierto para el final de la escena.</summary>
    public static class Dormilon
    {
        /// <summary>Puntos del cuerpo en metros. El frente es -Z; acostado, los pies apuntan a -Z y la guata hacia arriba.</summary>
        public sealed class Pose { public V3 Cadera, Pecho, Panza, Cabeza, Frente, Arriba, CodoI, ManoI, CodoD, ManoD, RodI, PieI, RodD, PieD; public float Manta; public bool Saco; }
        static V3 P(float x, float y, float z) { return new V3(x, y, z); }
        public static readonly string[] Poses = { "cama", "lado", "piso", "guata", "estrella", "sentado", "sofa", "mesa", "tina", "saco", "abrazo", "reposera" };
        public static Pose De(string cual)
        {
            Pose p = new Pose { Cadera = P(0, .17f, -.12f), Pecho = P(0, .19f, .28f), Panza = P(0, 1, 0), Cabeza = P(0, .30f, .70f), Frente = P(.30f, .86f, -.40f), Arriba = P(-.12f, .30f, .9f), CodoI = P(-.31f, .13f, .10f), ManoI = P(-.12f, .33f, -.02f), CodoD = P(.33f, .10f, .16f), ManoD = P(.40f, .09f, -.12f), RodI = P(-.13f, .15f, -.50f), PieI = P(-.15f, .10f, -.84f), RodD = P(.13f, .19f, -.48f), PieD = P(.18f, .10f, -.82f) };
            switch (cual)
            {
                case "cama": p.Manta = 1f; p.CodoD = P(.36f, .22f, .22f); p.ManoD = P(.30f, .36f, .62f); p.CodoI = P(-.33f, .28f, .12f); p.ManoI = P(-.16f, .43f, -.05f); break;
                case "lado": p.Panza = P(.9f, .3f, 0); p.Frente = P(.80f, .22f, -.42f); p.Arriba = P(.05f, .25f, .95f); p.Cabeza = P(.03f, .27f, .68f); p.CodoI = P(.30f, .12f, .28f); p.ManoI = P(.40f, .09f, .56f); p.CodoD = P(.24f, .36f, .10f); p.ManoD = P(.42f, .12f, .05f); p.RodI = P(.30f, .12f, -.34f); p.PieI = P(.02f, .10f, -.66f); p.RodD = P(.33f, .27f, -.30f); p.PieD = P(.12f, .20f, -.70f); break;
                case "abrazo": p = De("lado"); p.CodoD = P(.36f, .38f, .14f); p.ManoD = P(.56f, .24f, .12f); p.ManoI = P(.54f, .12f, .30f); break;
                case "guata": p.Panza = P(0, -1, 0); p.Cadera = P(0, .20f, -.12f); p.Pecho = P(0, .17f, .28f); p.Cabeza = P(.04f, .24f, .69f); p.Frente = P(.85f, .10f, -.50f); p.Arriba = P(.10f, .30f, .92f); p.CodoI = P(-.40f, .10f, .40f); p.ManoI = P(-.36f, .07f, .76f); p.CodoD = P(.38f, .09f, .14f); p.ManoD = P(.62f, .07f, .34f); p.RodD = P(.26f, .11f, -.44f); p.PieD = P(.30f, .10f, -.80f); break;
                case "estrella": p.CodoI = P(-.40f, .10f, .30f); p.ManoI = P(-.68f, .08f, .44f); p.CodoD = P(.40f, .10f, .30f); p.ManoD = P(.66f, .08f, .52f); p.RodI = P(-.26f, .13f, -.46f); p.PieI = P(-.40f, .10f, -.80f); p.RodD = P(.24f, .20f, -.46f); p.PieD = P(.42f, .10f, -.78f); break;
                case "saco": p.Saco = true; break;
                case "sentado": p.Cadera = P(0, .17f, 0); p.Pecho = P(0, .52f, .07f); p.Panza = P(0, 0, -1); p.Cabeza = P(.05f, .92f, .0f); p.Frente = P(.30f, -.42f, -.86f); p.Arriba = P(.30f, .88f, -.32f); p.CodoI = P(-.31f, .34f, .02f); p.ManoI = P(-.17f, .24f, -.24f); p.CodoD = P(.31f, .34f, .02f); p.ManoD = P(.20f, .22f, -.26f); p.RodI = P(-.14f, .16f, -.38f); p.PieI = P(-.15f, -.33f, -.42f); p.RodD = P(.14f, .16f, -.38f); p.PieD = P(.16f, -.33f, -.46f); break;
                case "sofa": p.Cadera = P(0, .16f, -.12f); p.Pecho = P(.02f, .45f, .12f); p.Panza = P(0, .5f, -.86f); p.Cabeza = P(.10f, .82f, .22f); p.Frente = P(.38f, .30f, -.86f); p.Arriba = P(.42f, .80f, .36f); p.CodoI = P(-.36f, .34f, .10f); p.ManoI = P(-.62f, .30f, -.04f); p.CodoD = P(.36f, .30f, .02f); p.ManoD = P(.22f, .34f, -.20f); p.RodI = P(-.20f, .16f, -.46f); p.PieI = P(-.30f, -.30f, -.62f); p.RodD = P(.18f, .17f, -.46f); p.PieD = P(.26f, -.30f, -.66f); break;
                case "mesa": p.Cadera = P(0, .17f, .10f); p.Pecho = P(0, .47f, -.10f); p.Panza = P(0, -.45f, -.86f); p.Cabeza = P(.02f, .62f, -.42f); p.Frente = P(.86f, .06f, -.50f); p.Arriba = P(-.08f, .30f, -.90f); p.CodoI = P(-.36f, .42f, -.30f); p.ManoI = P(-.26f, .43f, -.62f); p.CodoD = P(.36f, .42f, -.22f); p.ManoD = P(.42f, .43f, -.56f); p.RodI = P(-.14f, .16f, -.30f); p.PieI = P(-.15f, -.33f, -.22f); p.RodD = P(.14f, .16f, -.30f); p.PieD = P(.16f, -.33f, -.26f); break;
                case "tina": p.Cadera = P(0, .10f, -.10f); p.Pecho = P(0, .30f, .22f); p.Panza = P(0, .8f, -.6f); p.Cabeza = P(.04f, .60f, .46f); p.Frente = P(.42f, .60f, -.62f); p.Arriba = P(.10f, .62f, .70f); p.CodoI = P(-.36f, .52f, .16f); p.ManoI = P(-.50f, .28f, -.02f); p.CodoD = P(.37f, .54f, .10f); p.ManoD = P(.50f, .28f, -.02f); p.RodI = P(-.15f, .30f, -.46f); p.PieI = P(-.17f, .58f, -.80f); p.RodD = P(.14f, .34f, -.46f); p.PieD = P(.18f, .66f, -.80f); break;
                case "reposera": p.Cadera = P(0, .12f, -.12f); p.Pecho = P(0, .32f, .22f); p.Panza = P(0, .8f, -.6f); p.Cabeza = P(.03f, .60f, .50f); p.Frente = P(.36f, .62f, -.62f); p.Arriba = P(.05f, .62f, .74f); p.CodoI = P(-.33f, .30f, .02f); p.ManoI = P(-.40f, .22f, -.26f); p.CodoD = P(.34f, .50f, .34f); p.ManoD = P(.14f, .84f, .66f); p.RodI = P(-.12f, .17f, -.50f); p.PieI = P(-.14f, .12f, -.86f); p.RodD = P(.14f, .24f, -.46f); p.PieD = P(.06f, .20f, -.84f); break;
            }
            return p;
        }

        /// <summary>Arma al monito en el marco actual de b. manta: color de la frazada (o null) y largo de la cama para que caiga por los lados.</summary>
        public static void Poner(Barro b, Rasgos r, string cual, float fase, Pinta? manta = null, float anchoCama = 1f, bool despierta = true, string ronquido = "Z", bool ko = false)
        {
            Pose p = De(cual); Pinta piel = new Pinta(r.Piel, Mat.Peluche), sec = new Pinta(r.Sec, Mat.Peluche), punta = piel.Hacia(r.Sec, 0.7f);
            b.Viva("respira", 0f, 0f, 0f, fase, c =>
            {
                if (!p.Saco) Cuerpo(c, r, p, piel, sec, punta, p.Manta > 0f && manta.HasValue); else Saco(c, manta ?? new Pinta(0x3D6E8C, Mat.Tela));
                if (p.Manta > 0f && manta.HasValue) Manta(c, manta.Value, anchoCama);
            });
            Marco cab = Marco.Mirando(p.Cabeza, p.Frente.Normal, p.Arriba.Normal); if (ko) despierta = false; for (int k = 0; k < 2; k++) { if (k == 1 && !despierta) break; int kk = k; Pieza q = b.Viva(k == 0 ? "cabeza" : "despierta", cab, fase, c => Cabeza(c, r, piel, sec, ko ? 4 : kk)); if (despierta) { if (k == 0) q.Hasta = 0.80f; else q.Desde = 0.80f; } }
            if (ronquido == "" || ko) return; V3 z = p.Cabeza + new V3(0.10f, 0.26f, -0.04f); for (int i = 0; i < 3; i++) { Pieza q = b.Viva("zzz", z.X, z.Y, z.Z, fase * 0.37f + i / 3f, c => c.Texto(ronquido, 0f, -0.08f, 0f, ronquido.Length > 1 ? 0.13f : 0.17f, new Pinta(0xFFF6DC, Mat.Liso, 0.35f), 0f, 0.26f)); q.Malla.TapaTodas(Horno.Nada); if (despierta) q.Hasta = 0.80f; }
        }

        static void Cuerpo(Barro b, Rasgos r, Pose p, Pinta piel, Pinta sec, Pinta punta, bool tapado)
        {
            V3 eje = (p.Pecho - p.Cadera).Normal, medio = (p.Pecho + p.Cadera) * 0.5f; float w = r.Ancho; b.Entra(Marco.Mirando(medio, p.Panza.Normal, eje)); Pinta pp = piel, ss = sec, br = piel; if (r.ConRopa) { pp = new Pinta(r.Ropa, Mat.Tela); ss = pp; if (r.Mangas) br = pp; }
            b.Forma(16, 11, (u, v) => { float a = Mate.PI * v, y = -Mate.Cos(a), s = Mate.Sen(a), k = 1f - 0.14f * y; V2 d = Mate.Dir(Mate.DosPI * u); return new V3(d.X * s * 0.205f * k * w, y * 0.345f, d.Z * s * 0.175f * k * (0.5f + 0.5f * w)); }, piel, true, new V3(0, 0, 0), (u, v) => { V2 d = Mate.Dir(Mate.DosPI * u); float y = -Mate.Cos(Mate.PI * v); return d.Z < -0.55f && Math.Abs(y + 0.05f) < 0.78f ? ss : pp; }); b.Sale();
            V3 lado = Barro.Cruz(eje, p.Panza).Normal; if (lado.X < 0f) lado = lado * -1f; V3 ho = p.Pecho + eje * 0.10f; float hw = 0.175f * w;
            b.Tubo(new[] { ho - lado * hw, p.CodoI, p.ManoI }, r.ConRopa && r.Mangas ? 0.070f : 0.060f, 0.050f, br); b.Tubo(new[] { ho + lado * hw, p.CodoD, p.ManoD }, r.ConRopa && r.Mangas ? 0.070f : 0.060f, 0.050f, br); b.Bola(p.ManoI.X, p.ManoI.Y, p.ManoI.Z, 0.062f, punta, 10, 7); b.Bola(p.ManoD.X, p.ManoD.Y, p.ManoD.Z, 0.062f, punta, 10, 7);
            if (tapado) return; V3 hc = p.Cadera - eje * 0.02f; b.Tubo(new[] { hc - lado * 0.10f * w, p.RodI, p.PieI }, 0.084f, 0.062f, piel); b.Tubo(new[] { hc + lado * 0.10f * w, p.RodD, p.PieD }, 0.084f, 0.062f, piel); Pie(b, p.RodI, p.PieI, p.Panza, punta); Pie(b, p.RodD, p.PieD, p.Panza, punta);
        }
        static void Pie(Barro b, V3 rod, V3 pie, V3 panza, Pinta q) { V3 baja = (pie - rod).Normal, al = panza - baja * Barro.Punto(panza, baja); if (al.Largo < 0.1f) al = new V3(0, 0, -1); b.Entra(Marco.Mirando(pie, al.Normal, baja * -1f)); b.Bola(0f, -0.02f, -0.045f, 0.072f, 0.055f, 0.115f, q, 10, 7); b.Sale(); }
        static void Saco(Barro b, Pinta q)
        {
            Pinta f = q.Hacia(0xFFFFFF, 0.35f); b.Forma(16, 14, (u, v) => { float z = -0.92f + 1.42f * v, w = 0.20f + 0.14f * Mate.Suave(v * 1.6f), cierre = Mate.Uno(v * 9f) * Mate.Uno((1f - v) * 14f + 0.55f), y = 0.16f + 0.03f * Mate.Sen(v * 26f) * cierre; V2 d = Mate.Dir(Mate.DosPI * u); return new V3(d.X * w * cierre, Math.Max(0.012f, y + d.Z * y * cierre), z); }, q, true, new V3(0f, 0.12f, -0.2f), (u, v) => (int)(v * 7f) % 2 == 0 ? q : q.Por(0.86f)); b.Bola(0f, 0.10f, 0.66f, 0.30f, 0.10f, 0.24f, f, 14, 8); b.Palo(0.02f, 0.335f, -0.55f, 0.02f, 0.345f, 0.42f, 0.009f, new Pinta(0xF2D27A, Mat.Metal), 5);
        }
        /// <summary>Frazada: una sábana de alturas que sigue el bulto del cuerpo.</summary>
        static void Manta(Barro b, Pinta q, float ancho)
        {
            float w = ancho * 0.5f + 0.04f; Pinta borde = q.Hacia(0xFFFFFF, 0.55f); Func<float, float, float> alto = (x, z) => { float torso = Mate.Suave((z + 0.42f) / 0.3f), pies = (float)Math.Exp(-(z + 0.84f) * (z + 0.84f) * 60f), h = 0.20f + 0.17f * torso + 0.10f * pies, c = 0.30f + 0.03f * torso, e = Mate.Uno(1f - x * x / (c * c)); return 0.035f + h * (float)Math.Sqrt(e) * 0.96f + 0.012f * Mate.Sen(x * 17f + z * 9f) + 0.010f * Mate.Sen(z * 23f - x * 6f); };
            b.Forma(26, 24, (u, v) => { float x = Mate.Mezcla(-w, w, u), z = Mate.Mezcla(-1.06f, 0.22f, v), baja = Mate.Suave((Math.Abs(x) - (w - 0.07f)) / 0.07f), pie = Mate.Suave((-0.98f - z) / 0.08f); return new V3(x, alto(x, z) - 0.20f * Math.Max(baja, pie), z); }, q, false, null, (u, v) => v > 0.88f ? borde : q);
        }

        static Pinta Lisa(uint c, float k) { return new Pinta(Pinta.Mezcla(0, c, k)); }
        /// <summary>Cabeza de unos 60 cm que mira a -Z, con su pelo y su cosa. cara: 0 durmiendo, 1 abre un ojo, 2 despierto a media asta, 3 retando, 4 noqueado.</summary>
        public static void Cabeza(Barro b, Rasgos r, Pinta piel, Pinta sec, int cara)
        {
            bool abierta = cara == 1; float re = cara == 3 ? 1f : 0f;
            uint rubor = Pinta.Mezcla(r.Piel, 0xE8705A, 0.30f); Pinta pr = new Pinta(rubor, Mat.Peluche), pelo = new Pinta(r.Pelo, Mat.Peluche);
            b.Forma(20, 14, (u, v) => { float a = Mate.PI * v, y = -Mate.Cos(a), s = Mate.Sen(a), k = 1f + 0.17f * y - 0.06f * y * y; V2 d = Mate.Dir(Mate.DosPI * u); return new V3(d.X * s * 0.25f * k, y * 0.30f, d.Z * s * 0.235f * k); }, piel, true, new V3(0, 0, 0), (u, v) => { V2 d = Mate.Dir(Mate.DosPI * u); float y = -Mate.Cos(Mate.PI * v); return d.Z < -0.2f && Math.Abs(Math.Abs(d.X) - 0.74f) < 0.24f && Math.Abs(y + 0.22f) < 0.24f ? pr : piel; });
            for (int s = -1; s <= 1; s += 2)
            {
                float o0 = r.Oreja; b.Bola(s * (0.262f + 0.02f * (o0 - 1f)), 0.10f * (o0 - 1f), 0.01f, 0.036f * o0, 0.070f * o0, 0.056f, piel, 10, 7); b.Bola(s * (0.276f + 0.02f * (o0 - 1f)), 0.10f * (o0 - 1f), -0.012f, 0.026f * o0, 0.044f * o0, 0.036f, piel.Hacia(rubor, 0.8f).Por(0.86f), 8, 6);
                float ex = s * 0.092f, ey = 0.040f, ez = -0.168f, er = 0.082f; Pinta parpado = Lisa(r.Piel, 0.80f).Hacia(0xD08A80, 0.14f); bool ojo = abierta && s > 0 || cara == 2 || cara == 3;
                if (ojo) { b.Bola(ex, ey, ez, er * 0.95f, new Pinta(0xFFFDF4, Mat.Brillo), 14, 9); b.Bola(ex - 0.012f, ey - 0.006f, ez - er * 0.80f, 0.032f, 0.032f, 0.018f, new Pinta(0x151015, Mat.Brillo), 10, 7); b.Entra(ex, ey, ez, 0f, cara == 1 ? 26f : cara == 2 ? 4f : 20f); b.Bola(0f, 0f, 0f, er * 1.04f, er * 1.04f, er * 1.04f, parpado, 14, 6, 0.55f, 1f); b.Sale(); }
                else if (cara == 4) { b.Bola(ex, ey, ez, er, parpado, 14, 9); for (int d = -1; d <= 1; d += 2) b.Palo(ex - 0.042f, ey - 0.042f * d, ez - er * 0.86f, ex + 0.042f, ey + 0.042f * d, ez - er * 0.86f, 0.012f, 0x1E1418, 6); }
                else { b.Bola(ex, ey, ez, er, parpado, 14, 9); V3[] l = new V3[7]; for (int i = 0; i < 7; i++) { float a = (i - 3) / 3f * 1.12f, e = -0.36f - 0.10f * Mate.Cos(a); l[i] = new V3(ex + Mate.Sen(a) * Mate.Cos(e) * er * 1.01f, ey + Mate.Sen(e) * er * 1.01f, ez - Mate.Cos(a) * Mate.Cos(e) * er * 1.01f); } b.Tubo(l, 0.0075f, 0.0075f, 0x2A1A1E, 5, 1); }
                V3[] o = new V3[5]; for (int i = 0; i < 5; i++) { float a = (i - 2) / 2f * 0.9f; o[i] = new V3(ex + Mate.Sen(a) * er * 0.95f, ey - 0.076f - 0.012f * Mate.Cos(a), ez - Mate.Cos(a) * er * 0.60f + 0.005f); } b.Tubo(o, 0.009f, 0.009f, Lisa(r.Piel, 0.62f), 5, 1);
                float ce = abierta && s > 0 ? 0.045f : 0f; b.Tubo(new[] { new V3(ex - s * 0.055f, 0.148f + ce * 0.6f - 0.030f * re, -0.214f - 0.012f * re), new V3(ex + s * 0.01f, 0.166f + ce - 0.008f * re, -0.211f), new V3(ex + s * 0.075f, 0.148f + ce * 0.7f, -0.176f) }, 0.014f, 0.010f, Lisa(r.Pelo, 0.9f), 6, 3);
            }
            if (cara == 3) { b.Bola(0f, -0.140f, -0.186f, 0.060f, 0.040f, 0.024f, 0x47141A, 14, 8); b.Bola(0f, -0.160f, -0.196f, 0.036f, 0.016f, 0.016f, 0xD66A6A, 9, 6); b.Caja(0f, -0.122f, -0.212f, 0.062f, 0.014f, 0.012f, 0xFFFDF4, 0.003f); }
            else if (cara == 2) b.Tubo(new[] { new V3(-0.050f, -0.130f, -0.196f), new V3(0.0f, -0.140f, -0.200f), new V3(0.055f, -0.126f, -0.194f) }, 0.009f, 0.008f, 0x4A1A1E, 5, 3);
            else if (abierta) b.Tubo(new[] { new V3(-0.045f, -0.128f, -0.196f), new V3(0.0f, -0.140f, -0.200f), new V3(0.050f, -0.122f, -0.194f) }, 0.008f, 0.007f, 0x4A1A1E, 5, 3);
            else { b.Bola(0.006f, -0.135f, -0.186f, 0.040f, 0.034f, 0.022f, 0x47141A, 12, 7); b.Bola(0.006f, -0.152f, -0.196f, 0.024f, 0.012f, 0.014f, 0xD66A6A, 8, 5); b.Tubo(new[] { new V3(0.036f, -0.148f, -0.196f), new V3(0.052f, -0.180f, -0.190f), new V3(0.056f, -0.214f, -0.176f) }, 0.007f, 0.012f, new Pinta(0xCFEAF6, Mat.Vidrio), 6, 3); }
            Peinar(b, r, pelo); Cosa(b, r);
        }
        static void Casco(Barro b, Pinta q, float desde, float inclina, float mas = 1f, float z = 0.012f) { b.Entra(0f, 0.004f, z, 0f, inclina); b.Bola(0f, 0f, 0f, 0.282f * mas, 0.322f * mas, 0.262f * mas, q, 18, 8, desde, 1f); b.Sale(); }
        static void Mechon(Barro b, Pinta q, float az, float el, float largo, float r, float caida = 0f) { V2 d = Mate.Dir(az); float s = Mate.Cos(el), c = Mate.Sen(el); V3 n = new V3(d.X * s, c, d.Z * s), a = new V3(n.X * 0.25f, n.Y * 0.29f, n.Z * 0.235f), f = a + n * largo; f.Y -= caida; b.Tubo(new[] { a, (a + f) * 0.5f + new V3(0f, 0.012f, 0f), f }, r, r * 0.35f, q, 6, 3); }
        static void Peinar(Barro b, Rasgos r, Pinta q)
        {
            switch (r.Peinado)
            {
                case "bowl": b.Entra(0f, 0.0f, 0.0f, 0f, 3f); b.Torno(0f, 0f, 0f, 20, q, 0.270f, 0.105f, 0.300f, 0.095f, 0.300f, 0.14f, 0.285f, 0.21f, 0.22f, 0.29f, 0.12f, 0.335f, 0f, 0.348f); b.Sale(); break;
                case "aplastado": Casco(b, q, 0.60f, 16f); for (int i = 0; i < 6; i++) Mechon(b, q, 1.2f + i * 0.28f, 0.62f + i % 2 * 0.2f, 0.09f, 0.036f, 0.02f); break;
                case "mullet": Casco(b, q, 0.60f, 20f); b.Bola(0f, -0.10f, 0.205f, 0.175f, 0.235f, 0.075f, q, 12, 9); for (int i = 0; i < 5; i++) Mechon(b, q, Mate.PI - 0.7f + i * 0.35f + Mate.PI, 0.95f, 0.05f, 0.035f); break;
                case "chascon": Casco(b, q, 0.58f, 14f); for (int i = 0; i < 17; i++) Mechon(b, q, i * 2.4f, 0.45f + 0.95f * ((i * 7 % 17) / 17f), 0.10f + 0.03f * (i % 3), 0.038f); break;
                case "remolino": { Casco(b, q, 0.62f, 18f); V3[] p = new V3[11]; for (int i = 0; i < 11; i++) { float a = i * 0.85f, k = 1f - i / 11f; p[i] = new V3(Mate.Cos(a) * 0.055f * k, 0.30f + i * 0.0135f, Mate.Sen(a) * 0.055f * k); } b.Tubo(p, 0.026f, 0.012f, q, 6, 3); break; }
                case "antenas": Casco(b, q, 0.63f, 16f); for (int s = -1; s <= 1; s += 2) { b.Tubo(new[] { new V3(s * 0.07f, 0.28f, -0.05f), new V3(s * 0.12f, 0.40f, -0.07f), new V3(s * 0.19f, 0.46f, -0.09f) }, 0.016f, 0.012f, q, 6, 3); b.Bola(s * 0.195f, 0.468f, -0.092f, 0.034f, q, 10, 7); } break;
                case "atras": Casco(b, q, 0.60f, 22f); for (int i = 0; i < 9; i++) { float x = (i - 4) * 0.045f; b.Tubo(new[] { new V3(x, 0.255f - 0.4f * x * x, -0.14f), new V3(x * 1.1f, 0.345f - x * x, -0.02f), new V3(x * 1.1f, 0.30f - x * x, 0.16f), new V3(x, 0.16f, 0.27f) }, 0.030f, 0.014f, q, 6, 3); } break;
                case "tubos": { Casco(b, q, 0.58f, 14f); uint[] tc = { 0xF57AA8, 0x7AC8E8, 0xF7D85A }; for (int i = 0; i < 9; i++) { float a = i < 3 ? Mate.PI + (i - 1) * 0.55f : i * 1.05f, e = i < 3 ? 0.95f : 0.75f + 0.3f * (i % 2); V3 n = new V3(Mate.Sen(a) * Mate.Cos(e), Mate.Sen(e), Mate.Cos(a) * Mate.Cos(e)); b.Entra(n.X * 0.27f, n.Y * 0.31f, n.Z * 0.255f, a * 57.3f, 0f, 90f); b.Cil(0f, -0.055f, 0f, 0.042f, 0.11f, tc[i % 3], 10); b.Cil(0f, -0.04f, 0f, 0.047f, 0.08f, q, 10); b.Sale(); } break; }
                case "melena": Casco(b, q, 0.56f, 18f, 1.05f); b.Bola(0f, 0.12f, 0.09f, 0.315f, 0.26f, 0.22f, q, 16, 10); for (int s = -1; s <= 1; s += 2) { b.Bola(s * 0.27f, -0.10f, 0.08f, 0.10f, 0.22f, 0.13f, q, 12, 9); b.Bola(s * 0.23f, -0.27f, 0.09f, 0.09f, 0.09f, 0.10f, q, 10, 7); } for (int i = 0; i < 5; i++) b.Bola((i - 2) * 0.085f, 0.285f - 0.012f * (i - 2) * (i - 2), -0.12f, 0.062f, 0.055f, 0.06f, q, 9, 7); break;
                case "ordenado": Casco(b, q, 0.62f, 18f); b.Entra(0.05f, 0.235f, -0.13f, 0f, 0f, -14f); b.Bola(0f, 0f, 0f, 0.18f, 0.055f, 0.10f, q, 12, 7); b.Sale(); break;
                case "parado": Casco(b, q, 0.63f, 18f); for (int i = 0; i < 6; i++) { float z = -0.17f + i * 0.055f; b.Tubo(new[] { new V3(0f, 0.255f + 0.012f * i, z), new V3(0.004f * (i % 2), 0.36f, z - 0.01f), new V3(0f, 0.415f, z - 0.03f) }, 0.042f, 0.012f, q, 6, 3); } break;
                case "jockey": { Pinta g = new Pinta(r.CosaC, Mat.Tela); Casco(b, new Pinta(r.Pelo, Mat.Peluche), 0.60f, 20f, 0.99f); b.Entra(0f, 0.09f, 0.02f, 0f, 8f); b.Torno(0f, 0f, 0f, 20, g, 0.287f, 0f, 0.287f, 0.05f, 0.27f, 0.13f, 0.20f, 0.21f, 0.09f, 0.255f, 0f, 0.262f); b.Forma(12, 4, (u, v) => { float a = (u - 0.5f) * 2.1f; return new V3(Mate.Sen(a) * (0.27f + 0.02f * v), 0.018f - 0.035f * v * v, -Mate.Cos(a) * (0.27f + 0.17f * v)); }, g.Por(0.85f), false); b.Bola(0f, 0.262f, 0f, 0.022f, g.Por(0.85f), 8, 5); b.Sale(); break; }
                case "gorro": { Pinta g = new Pinta(r.CosaC, Mat.Tela); Mechon(b, q, Mate.PI + 0.3f, 0.75f, 0.03f, 0.05f); Mechon(b, q, Mate.PI - 0.3f, 0.8f, 0.03f, 0.05f); b.Entra(0f, 0f, 0.02f, 0f, -72f); b.Bola(0f, 0f, 0f, 0.300f, 0.300f, 0.335f, g, 18, 10, 0f, 0.62f); b.Sale(); List<V3> p = new List<V3>(); for (int i = 0; i <= 16; i++) { float a = Mate.DosPI * i / 16f; p.Add(new V3(Mate.Sen(a) * 0.285f, 0.015f + Mate.Cos(a) * 0.315f, -0.075f - 0.02f * Mate.Cos(a))); } b.Tubo(p, 0.024f, 0.024f, g.Por(0.88f), 7, 1); b.Bola(0f, 0.10f, 0.29f, 0.12f, 0.15f, 0.09f, g, 12, 8); for (int s = -1; s <= 1; s += 2) { b.Tubo(new[] { new V3(s * 0.08f, -0.27f, -0.12f), new V3(s * 0.09f, -0.34f, -0.17f), new V3(s * 0.085f, -0.44f, -0.19f) }, 0.009f, 0.009f, g.Por(0.6f), 5, 3); } b.Bola(0f, -0.31f, 0.02f, 0.21f, 0.075f, 0.19f, g.Por(0.94f), 14, 8); break; }
                default: Casco(b, q, 0.62f, 18f); for (int i = 0; i < 6; i++) Mechon(b, q, Mate.PI - 0.75f + i * 0.3f, 0.86f, 0.055f, 0.036f); break;
            }
        }
        static void Cosa(Barro b, Rasgos r)
        {
            Pinta c = new Pinta(r.CosaC); foreach (string cual in r.Cosa.Split(',')) switch (cual)
            {
                case "mechon": for (int i = 0; i < 5; i++) { float x = -0.05f + i * 0.026f; b.Tubo(new[] { new V3(x, 0.27f, -0.13f), new V3(x * 1.2f, 0.30f, -0.21f), new V3(x * 1.4f + 0.01f, 0.23f, -0.255f) }, 0.022f, 0.008f, new Pinta(r.CosaC, Mat.Peluche, 0.06f), 6, 3); } break;
                case "antenita": b.Palo(0.10f, 0.30f, 0.02f, 0.13f, 0.50f, 0.02f, 0.008f, new Pinta(0xC9CED4, Mat.Metal), 5); b.Bola(0.13f, 0.51f, 0.02f, 0.026f, new Pinta(0x36E0D0, 0, 1f), 9, 6); break;
                case "pinganillo": b.Bola(0.285f, -0.01f, -0.02f, 0.030f, 0.036f, 0.030f, new Pinta(0x1B1B20, Mat.Brillo), 9, 6); b.Tubo(new[] { new V3(0.29f, -0.02f, -0.03f), new V3(0.25f, -0.12f, -0.14f), new V3(0.12f, -0.15f, -0.215f) }, 0.009f, 0.009f, 0x1B1B20, 5, 3); b.Bola(0.10f, -0.15f, -0.222f, 0.022f, 0x1B1B20, 8, 6); break;
                case "micro": b.Tubo(new[] { new V3(-0.29f, -0.04f, -0.02f), new V3(-0.25f, -0.15f, -0.16f), new V3(-0.12f, -0.16f, -0.235f) }, 0.010f, 0.010f, 0x1B1B20, 5, 3); b.Bola(-0.10f, -0.16f, -0.240f, 0.026f, new Pinta(0xFF2A2A, 0, 0.9f), 9, 6); break;
                case "bufanda": { Pinta u = c.Con(Mat.Tela), w = new Pinta(r.Sec, Mat.Tela); List<V3> p = new List<V3>(); for (int i = 0; i <= 16; i++) { float a = Mate.DosPI * i / 16f; p.Add(new V3(Mate.Sen(a) * 0.17f, -0.285f, Mate.Cos(a) * 0.16f)); } b.Tubo(p, 0.055f, 0.055f, u, 8, 1); for (int i = 0; i < 4; i++) b.Caja(0.10f, -0.40f - i * 0.055f, -0.20f - i * 0.006f, 0.11f, 0.055f, 0.03f, i % 2 == 0 ? w : u, 0.008f); break; }
                case "visera": { Pinta g = c.Con(Mat.Tela); b.Entra(0f, 0.10f, 0.02f, 0f, 6f); b.Torno(0f, 0f, 0f, 20, g, 0.285f, 0f, 0.285f, 0.07f, 0.275f, 0.07f); b.Forma(12, 4, (u, v) => { float a = (u - 0.5f) * 2.0f; return new V3(Mate.Sen(a) * (0.27f + 0.02f * v), 0.018f - 0.03f * v * v, -Mate.Cos(a) * (0.27f + 0.15f * v)); }, g.Por(0.85f), false); b.Sale(); break; }
                case "gorra": { Pinta g = c.Con(Mat.Tela); b.Entra(0f, 0.13f, 0.01f, 0f, -6f); b.Torno(0f, 0f, 0f, 20, new Pinta(0x16181A, Mat.Brillo), 0.280f, 0f, 0.285f, 0.06f); b.Torno(0f, 0.06f, 0f, 20, g, 0.285f, 0f, 0.35f, 0.07f, 0.33f, 0.11f, 0f, 0.15f); b.Forma(12, 3, (u, v) => { float a = (u - 0.5f) * 1.9f; return new V3(Mate.Sen(a) * 0.27f, 0.01f - 0.03f * v, -Mate.Cos(a) * (0.27f + 0.09f * v)); }, new Pinta(0x16181A, Mat.Brillo), false); b.Estrella(0f, 0.10f, -0.345f, 0.035f, 0.012f, new Pinta(0xE8BE4A, Mat.Metal)); b.Sale(); break; }
                case "gafas": { Pinta q = new Pinta(0x5A2A3A, Mat.Brillo); for (int s = -1; s <= 1; s += 2) { List<V3> p = new List<V3>(); for (int i = 0; i <= 14; i++) { V2 d = Mate.Dir(i * Mate.DosPI / 14f); p.Add(new V3(s * 0.092f + d.X * 0.082f, 0.035f + d.Z * 0.070f, -0.255f)); } b.Tubo(p, 0.009f, 0.009f, q, 5, 1); b.Palo(s * 0.17f, 0.05f, -0.250f, s * 0.262f, 0.04f, -0.01f, 0.008f, q, 5); } b.Palo(-0.015f, 0.045f, -0.258f, 0.015f, 0.045f, -0.258f, 0.009f, q, 5); break; }
                case "labial": b.Bola(0.010f, -0.128f, -0.200f, 0.062f, 0.020f, 0.012f, 0xC8203A, 12, 6); b.Bola(0.050f, -0.112f, -0.192f, 0.030f, 0.008f, 0.010f, 0xC8203A, 8, 5); for (int s = -1; s <= 1; s += 2) b.Bola(s * 0.092f, 0.092f, -0.236f, 0.060f, 0.022f, 0.012f, 0x6AA8E8, 10, 5); break;
                case "audifonos": { List<V3> p = new List<V3>(); for (int i = 0; i <= 12; i++) { float a = (i / 12f - 0.5f) * 3.3f; p.Add(new V3(Mate.Sen(a) * 0.300f, 0.03f + Mate.Cos(a) * 0.325f, 0.03f)); } b.Tubo(p, 0.020f, 0.020f, c.Con(Mat.Brillo), 7, 1); for (int s = -1; s <= 1; s += 2) { b.Entra(s * 0.275f, -0.005f, 0.0f, 0f, 0f, s * -90f); b.Cil(0f, 0f, 0f, 0.095f, 0.055f, c.Con(Mat.Brillo), 16, 0.085f); b.Cil(0f, 0.055f, 0f, 0.055f, 0.006f, new Pinta(r.Sec, Mat.Brillo, 0.25f), 14); b.Sale(); } break; }
                case "corona": { Pinta q = new Pinta(0xF7C52E, Mat.Liso); b.Entra(0.03f, 0.25f, 0.02f, 0f, 8f, -10f); b.Torno(0f, 0f, 0f, 18, q, 0.16f, 0.03f, 0.205f, 0f, 0.21f, 0.09f, 0.17f, 0.09f, 0.16f, 0.03f); for (int i = 0; i < 6; i++) { b.Entra(0f, 0f, 0f, i * 60f); b.Prisma(0f, 0.09f, -0.208f, 0.04f, q, -0.075f, -0.01f, 0.075f, -0.01f, 0f, 0.10f); b.Bola(0.02f, 0.045f, -0.205f, 0.022f, 0.022f, 0.012f, 0xD79A12, 8, 5); b.Sale(); } b.Sale(); break; }
                case "antifaz": { Pinta q = c.Con(Mat.Tela); b.Forma(16, 5, (u, v) => { float a = (u - 0.5f) * 2.5f; return new V3(Mate.Sen(a) * 0.276f, 0.035f + (v - 0.5f) * (0.15f - 0.03f * Math.Abs(u - 0.5f)), -Mate.Cos(a) * 0.262f + 0.006f); }, q, false, new V3(0, 0, 0)); List<V3> p = new List<V3>(); for (int i = 0; i <= 10; i++) { float a = Mate.PI + 1.2f + i / 10f * (Mate.DosPI - 2.4f); p.Add(new V3(Mate.Sen(a) * 0.268f, 0.045f, Mate.Cos(a) * 0.255f)); } b.Tubo(p, 0.012f, 0.012f, q.Por(0.7f), 5, 1); break; }
                case "cabezal": { Pinta q = c.Con(Mat.Brillo); List<V3> p = new List<V3>(); for (int i = 0; i <= 18; i++) { float a = Mate.DosPI * i / 18f; p.Add(new V3(Mate.Sen(a) * 0.275f, 0.165f, Mate.Cos(a) * 0.262f)); } b.Tubo(p, 0.052f, 0.052f, q, 8, 1); b.Tubo(new[] { new V3(-0.24f, 0.17f, 0.03f), new V3(-0.15f, 0.31f, 0.03f), new V3(0.15f, 0.31f, 0.03f), new V3(0.24f, 0.17f, 0.03f) }, 0.040f, 0.040f, q, 7, 3); for (int s = -1; s <= 1; s += 2) b.Tubo(new[] { new V3(s * 0.262f, 0.14f, -0.03f), new V3(s * 0.272f, -0.02f, -0.05f), new V3(s * 0.165f, -0.17f, -0.10f) }, 0.050f, 0.034f, q, 7, 3); break; }
                case "plumon": b.Entra(0.268f, 0.075f, 0.02f, 0f, 78f, -4f); b.Cil(0f, -0.10f, 0f, 0.018f, 0.16f, 0x1B1B20, 9); b.Cil(0f, 0.06f, 0f, 0.020f, 0.07f, 0x3A3A44, 9); b.Sale(); break;
                case "lentes": { Pinta q = new Pinta(0x15151A, Mat.Brillo); for (int s = -1; s <= 1; s += 2) b.Bola(s * 0.092f, 0.045f, -0.236f, 0.078f, 0.055f, 0.026f, q, 12, 7); b.Palo(-0.03f, 0.06f, -0.246f, 0.03f, 0.06f, -0.246f, 0.010f, q, 5); for (int s = -1; s <= 1; s += 2) b.Palo(s * 0.165f, 0.055f, -0.215f, s * 0.262f, 0.04f, -0.01f, 0.009f, q, 5); break; }
            }
        }
    }
}
