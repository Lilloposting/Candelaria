using System;
using System.Collections.Generic;

namespace Cande.Puro
{
    /// <summary>Un cuerpo listo para dibujar: malla con huesos y la posicion de cada hueso en reposo (sin giros).</summary>
    public sealed partial class Cuerpo3
    {
        public Rasgos R; public Malla M = new Malla();
        public readonly V3[] Abs = new V3[H.Total], Local = new V3[H.Total];
        public V3 BocaAbajo = new V3(0f, -1f, 0f), BocaLado = new V3(1f, 0f, 0f); public float BocaAncho = 0.05f;
        /// <summary>Donde se cuelga lo que se lleva en la mano derecha, en coordenadas del hueso ManoD.</summary>
        public V3 Palma = new V3(0f, -0.055f, 0.045f);
        /// <summary>Metros de pelo cuando A = 1.</summary>
        public const float PeloMax = 0.07f;

        const float LCabeza = 0.60f, LTorso = 0.62f, LBrazo = 0.34f, LPierna = 0.34f, LMano = 0.22f;   // largos relativos de pelo

        public static Cuerpo3 Armar(Rasgos r, float detalle = 1f)
        {
            Cuerpo3 c = new Cuerpo3 { R = r, centro = new V3(0f, r.YCabeza, 0f) }; c.M.Detalle = detalle;
            if (r.Molde == Molde.Perro) c.Perro(); else if (r.Molde == Molde.Lomo) c.Lomo(); else { c.Esqueleto(); if (r.Molde == Molde.Celular) c.Celular(); else c.Monito(); }
            c.Cerrar(); return c;
        }

        V3 centro; float YCab { get { return centro.Y; } }

        // ---------- medidas ----------
        void Esqueleto()
        {
            Rasgos r = R; float yc = r.YCadera, yh = yc + r.TorsoAlto * 1.20f;
            Abs[H.Cadera] = new V3(0f, yc, 0f); Abs[H.Pecho] = new V3(0f, yc + r.TorsoAlto * 0.75f, 0f); Abs[H.Cabeza] = new V3(0f, r.YCuello - 0.02f, 0f); Abs[H.Guata] = new V3(0f, yc + r.TorsoAlto * 0.42f, r.Fondo * 0.45f);
            for (int s = -1; s <= 1; s += 2)
            {
                int h = s < 0 ? H.HombroI : H.HombroD, m = s < 0 ? H.MusloI : H.MusloD; float x = r.Hombros * s, xp = r.Cintura * 0.46f * s;
                Abs[h] = new V3(x, yh, 0f); Abs[h + 1] = new V3(x, yh - r.Brazo * 0.47f, 0f); Abs[h + 2] = new V3(x, yh - r.Brazo, 0f);
                Abs[m] = new V3(xp, yc - 0.01f, 0f); Abs[m + 1] = new V3(xp, 0.07f + r.Pierna * 0.5f, 0f); Abs[m + 2] = new V3(xp, 0.07f, 0f);
            }
            Vista();
            Abs[H.Cuelga] = new V3(0f, yc + r.TorsoAlto * 1.15f, -r.Fondo * 0.95f - 0.02f); Abs[H.Cuelga2] = Abs[H.Cuelga] + new V3(0f, -0.24f, -0.03f); Abs[H.Aparte] = new V3(0f, 0f, 0f);
        }
        /// <summary>Huesos de la cara, puestos sobre la superficie de la cabeza.</summary>
        void Vista()
        {
            Rasgos r = R; float yc = YCab;
            Abs[H.Pelo] = new V3(0f, yc + r.CabezaY * 0.75f, centro.Z - 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                V3 o = Frente(r.OjoSep * s, yc + r.OjoY); o = new V3(o.X, o.Y, o.Z - r.OjoR * 0.30f); int d = s < 0 ? 0 : 1;
                Abs[H.OjoI + d] = o; Abs[H.ParpI + d] = o; Abs[H.BajoI + d] = o; V3 ce = Frente(r.OjoSep * 1.02f * s, yc + r.OjoY + r.OjoR * 1.50f); Abs[H.CejaI + d] = ce + new V3(0f, 0f, 0.016f);
                Abs[H.OrejaI + d] = Lado(s, yc + r.CabezaY * (r.Orejas == Oreja.Raton ? 0.62f : 0.22f));
            }
            float yb = yc - r.CabezaY * (r.Molde == Molde.Celular ? 0.36f : 0.40f); BocaAncho = 0.053f * r.Boca; const float alto = 0.004f; V3 b = Frente(0f, yb);
            Abs[H.BocaSup] = new V3(0f, yb + alto, b.Z); Abs[H.BocaInf] = new V3(0f, yb - alto, b.Z); V3 l = Frente(BocaAncho, yb); Abs[H.BocaDer] = l; Abs[H.BocaIzq] = new V3(-l.X, l.Y, l.Z);
            BocaAbajo = (Frente(0f, yb - 0.05f) - b).Normal; BocaLado = (Frente(BocaAncho * 1.3f, yb) - Frente(BocaAncho * 0.7f, yb)).Normal;
        }

        V3 FCabeza(V3 d)
        {
            Rasgos r = R; float k = 1f + r.Huevo * d.Y, x = d.X * r.CabezaX * k, y = d.Y * r.CabezaY, z = d.Z * r.CabezaZ * (1f + r.Huevo * 0.55f * d.Y);
            if (r.Molde == Molde.Celular) { float m = G.Pot(G.Pot(G.Abs(d.X), 6f) + G.Pot(G.Abs(d.Y), 6f) + G.Pot(G.Abs(d.Z), 6f), -1f / 6f); return new V3(d.X * m * r.CabezaX, d.Y * m * r.CabezaY, d.Z * m * r.CabezaZ); }
            float bajo = G.Campana(d.Y + 0.42f, 0.30f);
            if (r.Mandibula > 0f) { x += d.X * r.Mandibula * G.Campana(d.Y + 0.62f, 0.34f) * 1.5f; z += Math.Max(0f, d.Z) * r.Mandibula * G.Campana(d.Y + 0.62f, 0.34f) * 1.1f; y -= r.Mandibula * 0.35f * G.Campana(d.Y + 0.9f, 0.4f); }
            if (d.Z > 0f) { float c = G.Campana(G.Abs(d.X) - 0.52f, 0.26f) * bajo * r.Cachetes; x += Math.Sign(d.X) * c; z += c * 0.7f; z += r.Hocico * G.Campana(d.X, 0.42f) * G.Campana(d.Y + 0.36f, 0.30f); }
            return new V3(x, y, z);
        }
        V3 EnCabeza(V3 d) { V3 p = FCabeza(d); return new V3(p.X, p.Y + centro.Y, p.Z + centro.Z); }
        /// <summary>Punto de la superficie de la cabeza, por delante, con esa x e y absolutas.</summary>
        public V3 Frente(float x, float y)
        {
            float dx = x / R.CabezaX, dy = (y - YCab) / R.CabezaY; V3 p = new V3(x, y, 0f);
            for (int i = 0; i < 14; i++) { float q = dx * dx + dy * dy; if (q > 0.96f) { float e = G.Raiz(0.96f / q); dx *= e; dy *= e; q = 0.96f; } V3 d = new V3(dx, dy, G.Raiz(1f - q)); p = EnCabeza(d); dx += (x - p.X) / R.CabezaX * 0.8f; dy += (y - p.Y) / R.CabezaY * 0.8f; }
            return p;
        }
        V3 Lado(int s, float y) { float dy = Mate.Limitar((y - YCab) / R.CabezaY, -0.95f, 0.95f); return EnCabeza(new V3(s * G.Raiz(1f - dy * dy), dy, -0.05f).Normal); }

        V3 FTorso(V3 d, float extra = 0f)
        {
            Rasgos r = R; float t = d.Y, an = Mate.Mezcla(r.Cintura, r.Hombros * 1.04f, G.Paso(-0.35f, 0.75f, t)), fo = Mate.Mezcla(r.Fondo, r.Fondo * 0.80f, G.Paso(-0.2f, 0.8f, t));
            float m = G.Pot(G.Pot(G.Abs(d.X), 2.5f) + G.Pot(G.Abs(d.Y), 2.5f) + G.Pot(G.Abs(d.Z), 2.5f), -1f / 2.5f); float z = d.Z * m * (fo + extra);
            if (d.Z > 0f) z += r.Guata * G.Campana(t + 0.22f, 0.55f) * G.Campana(d.X, 0.75f);
            return new V3(d.X * m * (an + extra), YTorso + d.Y * m * (r.TorsoAlto + extra), z);
        }
        float YTorso { get { return R.YCadera + R.TorsoAlto * 0.62f; } }
        Peso PesoTorso(V3 p)
        {
            float w = G.Paso(R.YCadera - 0.02f, R.YCadera + R.TorsoAlto * 1.0f, p.Y); V3 b = Abs[H.Guata]; float dx = p.X / (R.Cintura * 0.95f), dy = (p.Y - b.Y) / (R.TorsoAlto * 0.62f);
            float g = p.Z > 0f ? Mate.Uno(p.Z / (R.Fondo * 0.6f)) * Mate.Uno(1f - dx * dx - dy * dy) * 0.85f : 0f; return new Peso(H.Pecho, H.Cadera, w, H.Guata, g);
        }
        Peso PesoCabeza(V3 p) { return new Peso(H.Cabeza, H.Pecho, G.Paso(R.YCuello - 0.09f, R.YCuello + 0.02f, p.Y)); }
        Peso PesoBrazo(V3 p, int s)
        {
            int h = s < 0 ? H.HombroI : H.HombroD; float yc = Abs[h + 1].Y, ym = Abs[h + 2].Y;
            if (p.Y > yc + 0.04f) return new Peso(h); if (p.Y > yc - 0.04f) return new Peso(h, h + 1, (p.Y - yc + 0.04f) / 0.08f); if (p.Y > ym + 0.02f) return new Peso(h + 1); return new Peso(h + 1, h + 2, (p.Y - ym + 0.02f) / 0.04f);
        }
        Peso PesoPierna(V3 p, int s)
        {
            int h = s < 0 ? H.MusloI : H.MusloD; float yr = Abs[h + 1].Y, yp = Abs[h + 2].Y;
            if (p.Y > yr + 0.05f) return new Peso(h, H.Cadera, 1f - G.Paso(Abs[h].Y - 0.05f, Abs[h].Y + 0.05f, p.Y) * 0.5f); if (p.Y > yr - 0.05f) return new Peso(h, h + 1, (p.Y - yr + 0.05f) / 0.10f); if (p.Y > yp + 0.03f) return new Peso(h + 1); return new Peso(h + 1, h + 2, (p.Y - yp + 0.03f) / 0.06f);
        }

        // ---------- cuerpo comun ----------
        void Monito() { Torso(); for (int s = -1; s <= 1; s += 2) { Brazo(s); Pierna(s); } Cabeza(); if (!R.Lleva("cara_pantalla")) CaraCompleta(); Orejas(); Peinado(); Vestir(); }

        bool Cubre(params string[] c) { foreach (string x in c) if (R.Lleva(x)) return true; return false; }
        bool TorsoTapado { get { return Cubre("poleron", "poleron_uni", "poleron_grande", "buzo", "buzo_negro", "uniforme", "uniforme_paco", "terno", "chaqueta", "bata", "bata_blanca", "poncho", "abrigo", "camisa", "polera_rugby", "polera_mojada", "chaleco_inflable", "chaqueta_lentejuelas"); } }
        bool MangaTapada { get { return Cubre("camisa", "chaleco_inflable", "chaqueta_lentejuelas", "poleron", "poleron_uni", "poleron_grande", "buzo", "buzo_negro", "uniforme_paco", "terno", "chaqueta", "bata", "bata_blanca", "abrigo"); } }
        bool PiernaTapada { get { return Cubre("buzo", "buzo_negro", "uniforme_paco", "terno", "uniforme", "pantalon"); } }

        void Torso()
        {
            Rasgos r = R; bool tapado = TorsoTapado, chaleco = Cubre("chaleco", "chaleco_reflectante", "camisa_abierta"); float l = LTorso * r.LargoPelo; float yb = r.YCadera + r.TorsoAlto * 0.52f;
            M.Peluda(r.Pelaje, H.Cadera, l, 0.45f); M.Pesar = PesoTorso;
            M.Pintar = (p, n) =>
            {
                float dx = p.X / (r.Cintura * 0.70f), dy = (p.Y - yb) / (r.TorsoAlto * 0.86f), k = n.Z > 0f ? 1f - G.Paso(0.72f, 1.05f, dx * dx + dy * dy) : 0f; Tinte c = Tinte.Mezcla(r.Pelaje, r.Guatita, k);
                float a = l * (1f - 0.25f * k); if (r.Lleva("franjas_abeja") && n.Z < 0.35f) c = Tinte.Mezcla(c, r.Segundo, G.Paso(0.1f, 0.45f, Mate.Sen(p.Y * 46f)));
                if (r.Lleva("franjas_rugby")) c = Tinte.Mezcla(c, r.Segundo, G.Paso(0.62f, 0.86f, Mate.Cos((p.Y - yb) * 33f)) * 0.95f);
                if (r.Lleva("marca_banca") && n.Z < -0.2f) { float q = G.Paso(0.72f, 0.92f, Mate.Sen(p.Y * 60f)); c = Tinte.Mezcla(c, r.Pelaje.Por(0.7f), q); a *= 1f - 0.7f * q; }
                if (r.Lleva("waja") && n.Z > 0f) c = Tinte.Mezcla(c, Tinte.De(0xC9C46A), G.Paso(0.35f, 0.75f, G.Ruido(p.X * 22f + p.Y * 9f, 5) * 0.5f + 0.5f) * G.Paso(r.YCadera, r.YCadera + r.TorsoAlto, p.Y));
                if (r.Lleva("faldon") && p.Y < r.YCadera + r.TorsoAlto * 1.12f) a = 0f; if (tapado) a = 0f; else if (chaleco && !(n.Z > 0.5f && G.Abs(p.X) < r.Cintura * 0.36f)) a = 0f; if (r.Lleva("delantal_parrilla") || r.Lleva("delantal") || r.Lleva("delantal_mancha")) a *= n.Z > 0.2f ? 0f : 1f;
                c.A = Mate.Uno(a); return c;
            };
            M.Superficie(10, d => FTorso(d), 0.28f);
        }

        void Brazo(int s)
        {
            Rasgos r = R; int h = s < 0 ? H.HombroI : H.HombroD; V3 a = Abs[h], m = Abs[h + 2]; bool tapado = MangaTapada, corta = Cubre("uniforme", "camisa_abierta", "polera_rugby", "polera_mojada"); float l = LBrazo * r.LargoPelo; Tinte claro = r.Pelaje.Por(1.02f);
            M.Peluda(r.Pelaje, h, l, 0.5f); M.Pesar = p => PesoBrazo(p, s); M.Pintar = (p, n) => { Tinte c = Tinte.Mezcla(r.Pelaje, r.Manos, G.Paso(m.Y + 0.06f, m.Y + 0.02f, p.Y)); if (r.Lleva("franjas_rugby")) c = Tinte.Mezcla(c, r.Segundo, G.Campana(p.Y - a.Y + r.Brazo * 0.30f, 0.018f)); c.A = Mate.Uno(tapado || corta && p.Y > a.Y - r.Brazo * 0.46f ? 0f : l); return c; };
            V3[] pts = new V3[M.Div(8, 5)]; for (int i = 0; i < pts.Length; i++) pts[i] = V3.Mezcla(a, m, i / (float)(pts.Length - 1));
            bool forzudo = r.Id == "pablo" || r.Id == "micrero"; float bi = r.Id == "pablo" ? 0.85f : 0.42f; M.Tubo(9, pts, t => r.BrazoR * (1.16f - 0.30f * t + (forzudo ? bi * G.Campana(t - 0.26f, 0.15f) : 0f)));
            // mano de miton: bola aplastada mas pulgar hacia adelante
            float k = r.Mano; bool guante = s < 0 && r.Lleva("guante") || r.Lleva("guantes_box"); Tinte cm = s < 0 && r.Lleva("guante") ? r.Segundo : r.Manos;
            if (guante) M.Liza(cm, h + 2, 0f, 0.35f); else M.Peluda(cm, h + 2, LMano * r.LargoPelo, 0.3f); M.En(m.X, m.Y - 0.040f * k, 0.004f);
            if (r.Lleva("guantes_box")) { M.Bola(6, 0.066f, 0.078f, 0.075f); M.En(m.X - s * 0.02f, m.Y - 0.03f, 0.055f); M.Bola(4, 0.030f, 0.042f, 0.03f); }
            else { M.Bola(5, 0.036f * k, 0.056f * k, 0.047f * k); M.En(m.X - s * 0.008f * k, m.Y - 0.022f * k, 0.040f * k).Girada(-38f, 0f, 0f); M.Bola(3, 0.017f * k, 0.036f * k, 0.017f * k); }
            Palma = new V3(0f, -0.052f * k, 0.035f * k);
        }

        void Pierna(int s)
        {
            Rasgos r = R; int h = s < 0 ? H.MusloI : H.MusloD; V3 a = Abs[h] + new V3(0f, 0.03f, 0f), m = Abs[h + 2]; bool tapada = PiernaTapada; float l = LPierna * r.LargoPelo;
            M.Peluda(r.Pelaje, h, l, 0.5f); M.Pesar = p => PesoPierna(p, s);
            M.Pintar = (p, n) => { Tinte c = Tinte.Mezcla(r.Pelaje, r.Pies, r.Id == "jadre" || r.Id == "facuse" ? G.Paso(0.20f, 0.15f, p.Y) : 0f); c.A = Mate.Uno(tapada || r.Lleva("calcetas") && p.Y < m.Y + r.Pierna * 0.45f ? 0f : l * (0.7f + 0.3f * G.Paso(m.Y, m.Y + 0.1f, p.Y))); return c; };
            V3[] pts = new V3[M.Div(8, 5)]; for (int i = 0; i < pts.Length; i++) pts[i] = V3.Mezcla(a, m, i / (float)(pts.Length - 1));
            M.Tubo(9, pts, t => r.PiernaR * (1.22f - 0.42f * t)); Pata(s, h + 2, m);
        }

        void Pata(int s, int hueso, V3 m)
        {
            Rasgos r = R; float k = r.Pie, z = 0.032f * k + 0.012f;
            if (r.Lleva("crocs"))
            {
                M.Liza(r.Segundo, hueso, 0f, 0.15f).En(m.X, 0.040f, 0.038f); M.Bola(5, 0.064f, 0.046f, 0.100f); M.Liza(r.Segundo.Por(0.72f), hueso).En(m.X, 0.012f, 0.036f); M.Caja(3, 0.128f, 0.026f, 0.205f, 4f);
                for (int i = 0; i < 5; i++) { M.Liza(r.Segundo.Por(0.45f), hueso).En(m.X + (i % 3 - 1) * 0.026f, 0.078f - (i / 3) * 0.013f, 0.055f + (i / 3) * 0.034f); M.Bola(2, 0.008f, 0.005f, 0.008f); }
                M.Liza(r.Segundo.Por(1.25f), hueso).En(m.X, 0.056f, -0.004f).Girada(24f, 0f, 0f); M.Toro(5, 12, 0.060f, 0.011f, 0.25f, 0.75f); return;
            }
            if (r.Lleva("tacos"))
            {   // punta chica, empeine empinado y taco aguja
                Tinte c = Tinte.De(0xE8142B); M.Liza(c, hueso, 0.03f, 0.9f).En(m.X, 0.034f, 0.075f).Girada(20f, 0f, 0f); M.Bola(5, 0.058f, 0.034f, 0.095f); M.En(m.X, 0.068f, -0.012f).Girada(38f, 0f, 0f); M.Bola(5, 0.054f, 0.042f, 0.080f);
                M.Liza(c.Por(0.75f), hueso, 0f, 0.9f).En(m.X, 0f, -0.056f); M.Torno(7, 0.0001f, 0f, 0.009f, 0f, 0.011f, 0.045f, 0.026f, 0.085f, 0.0001f, 0.092f); return;
            }
            if (r.Lleva("mocasines") || r.Lleva("zapato_uno") && s > 0)
            {
                Tinte c = r.Lleva("mocasines") ? Tinte.De(0x6B3A1E) : Tinte.De(0x1C1C22); M.Liza(c, hueso, 0f, 0.4f).En(m.X, 0.036f, z + 0.010f); M.Bola(5, 0.052f, 0.034f, 0.096f); M.Liza(c.Por(0.6f), hueso).En(m.X, 0.010f, z + 0.008f); M.Caja(3, 0.106f, 0.020f, 0.196f, 4f); M.Liza(c.Por(1.25f), hueso, 0f, 0.4f).En(m.X, 0.062f, z + 0.030f).Girada(24f, 0f, 0f); M.Bloque(0.060f, 0.010f, 0.030f); return;
            }
            if (Cubre("zapatillas", "zapatillas_blancas", "uniforme_paco", "terno", "uniforme", "buzo", "buzo_negro", "calcetas", "chaqueta"))
            {
                bool blancas = r.Lleva("zapatillas_blancas"), oscuro = Cubre("uniforme_paco", "terno", "buzo_negro"); Tinte c = blancas || r.Lleva("buzo") ? Tinte.De(0xF6F6F2) : oscuro ? Tinte.De(0x17171B) : r.Lleva("zapatillas") ? Tinte.De(0x2C6BB8) : r.Lleva("calcetas") ? Tinte.De(0x222226) : Tinte.De(0xE8E4DA);
                M.Liza(c, hueso, 0f, oscuro ? 0.5f : 0.05f).En(m.X, 0.042f, z + 0.012f); M.Bola(5, 0.050f + 0.008f * k, 0.040f, 0.074f + 0.028f * k); M.Liza(c, hueso).En(m.X, 0.066f, -0.004f); M.Bola(4, 0.046f, 0.040f, 0.048f);
                M.Liza(oscuro ? Tinte.De(0x0E0E10) : Tinte.De(0xF2F0E8), hueso).En(m.X, 0.012f, z + 0.010f); M.Caja(3, 0.106f + 0.016f * k, 0.024f, 0.158f + 0.056f * k, 4f);
                if (!oscuro) { M.Liza(blancas ? Tinte.De(0xFF3B30) : Tinte.De(0xFFFFFF), hueso).En(m.X, 0.074f, z + 0.034f); for (int i = 0; i < 3; i++) { M.En(m.X, 0.081f - i * 0.006f, z + 0.018f + i * 0.021f); M.Tubo(4, new V3(-0.026f, 0f, 0f), new V3(0.026f, 0f, 0f), 0.0045f, 0.0045f, false); } }
                if (r.Lleva("calcetas")) { M.Liza(Tinte.De(0xF5F1E6), hueso - 1); M.Pesar = p => PesoPierna(p, s); M.Tubo(9, new V3(m.X, 0.07f, 0f), new V3(m.X, 0.07f + r.Pierna * 0.46f, 0f), 0.049f, 0.062f, false, 4); M.Color = r.Segundo; M.En(0f, 0f, 0f); M.Tubo(9, new V3(m.X, 0.03f + r.Pierna * 0.42f, 0f), new V3(m.X, 0.07f + r.Pierna * 0.44f, 0f), 0.063f, 0.066f, false, 2); }
                return;
            }
            if (r.Lleva("chanclas"))
            {
                M.Peluda(r.Pelaje.Por(0.9f), hueso, 0.2f).En(m.X, 0.040f, 0.030f); M.Bola(4, 0.046f, 0.030f, 0.076f); M.Liza(r.Segundo, hueso).En(m.X, 0.010f, 0.032f); M.Caja(3, 0.112f, 0.020f, 0.200f, 4f); M.Liza(r.Segundo.Por(0.8f), hueso).En(m.X, 0.040f, 0.055f).Girada(0f, 0f, 90f); M.Toro(4, 10, 0.050f, 0.012f, 0f, 0.5f); return;
            }
            M.Peluda(r.Pies, hueso, LMano * r.LargoPelo, 0.3f).En(m.X, 0.040f, z); M.Bola(5, 0.050f + 0.006f * k, 0.040f, 0.066f + 0.030f * k);
            for (int i = -1; i <= 1; i++) { M.En(m.X + i * 0.030f, 0.026f, z + 0.054f + 0.030f * k - G.Abs(i) * 0.012f); M.Bola(2, 0.017f, 0.018f, 0.020f); }
        }

        // ---------- cabeza ----------
        void Cabeza()
        {
            Rasgos r = R; float yc = YCab, l = LCabeza * r.LargoPelo; V3 oi = Abs[H.OjoI], od = Abs[H.OjoD], bo = Abs[H.BocaSup]; bool capucha = r.Lleva("capucha") || r.Lleva("cabezal") || r.Lleva("capucha_boletas"); float yCara = Mate.Mezcla(oi.Y, bo.Y, 0.44f); bool casco = !capucha && r.Peinado != PeloCabeza.Nada && r.Peinado != PeloCabeza.Ralo && !r.Lleva("turbante"); LimitesPelo();
            M.Peluda(r.Pelaje, H.Cabeza, l, 0.40f); M.Pesar = PesoCabeza; M.HaciaPeine = new V3(0f, -0.75f, -0.65f);
            M.Pintar = (p, n) =>
            {
                float dx = p.X / (r.CabezaX * 0.80f), dy = (p.Y - yCara) / (r.CabezaY * 0.70f), k = n.Z > -0.1f && p.Z > centro.Z ? 1f - G.Paso(0.62f, 1.06f, dx * dx + dy * dy) : 0f;
                float ojo = Math.Min(V3.Dist(p, oi), V3.Dist(p, od)) / r.OjoR; float bx = (p.X - bo.X) / (BocaAncho * 1.35f), by = (p.Y - bo.Y + 0.012f) / 0.036f, boca = p.Z > centro.Z ? G.Raiz(bx * bx + by * by) : 9f;
                Tinte c = Tinte.Mezcla(r.Pelaje, r.Cara, k); if (k > 0f) { float ch = G.Campana(G.Abs(p.X) - r.CabezaX * 0.62f, 0.045f) * G.Campana(p.Y - bo.Y - 0.035f, 0.038f); c = Tinte.Mezcla(c, new Tinte(0.93f, 0.45f, 0.42f), ch * 0.38f); }
                float a = l * Mate.Mezcla(1f, 0.30f, k); a *= G.Paso(1.05f, 1.75f, ojo) * G.Paso(0.75f, 1.6f, boca); if (r.Mandibula > 0.06f) a *= 0.8f;
                if (capucha && (k < 0.5f || p.Y > oi.Y + 0.06f)) a *= 0f; if (casco && BajoPelo(p, 0.10f)) a = 0f; float ceja = G.Raiz(G.Punto(new V3((G.Abs(p.X) - r.OjoSep) / 0.075f, (p.Y - Abs[H.CejaI].Y - 0.004f) / 0.024f, 0f), new V3((G.Abs(p.X) - r.OjoSep) / 0.075f, (p.Y - Abs[H.CejaI].Y - 0.004f) / 0.024f, 0f))); if (p.Z > centro.Z) a *= G.Paso(0.7f, 1.4f, ceja); c = Tinte.Mezcla(c, r.Cara.Por(0.72f), G.Paso(1.55f, 1.05f, ojo) * 0.55f); c.A = Mate.Uno(a); return c;
            };
            M.Superficie(12, EnCabeza, 0.36f);
        }

        void CaraCompleta() { Ojos(); Boca3(); }

        void Ojos()
        {
            Rasgos r = R; float R0 = r.OjoR, bl = M.Detalle < 0.7f ? 0.945f : 1f; Tinte piel = Tinte.Mezcla(r.Cara, r.Pelaje, 0.45f).Por(0.86f), ojera = Tinte.Mezcla(piel, new Tinte(0.62f, 0.25f, 0.30f), 0.38f);
            for (int d = 0; d < 2; d++)
            {
                int s = d == 0 ? -1 : 1; V3 o = Abs[H.OjoI + d];
                M.Liza(r.OjosDorados ? Tinte.De(0xFFD45A) : new Tinte(1f, 1f, 1f), H.Cabeza, r.SinPupila ? 0.75f : r.OjosDorados ? 0.35f : 0.05f, 0.55f).En(o); M.Celda = r.SinPupila ? Atlas.Blanco : r.Sobrio ? Atlas.OjoSobrio : Atlas.Ojo; M.Casquete(6, 16, R0 * bl, 0f, 2.0f, true);
                if (!r.SinPupila)
                {
                    M.Liza(new Tinte(0.055f, 0.04f, 0.05f), H.OjoI + d, 0f, 0.6f).En(o); M.Casquete(2, 12, R0 * 1.035f * bl, 0f, 0.36f);
                    M.Liza(new Tinte(1f, 1f, 1f), H.OjoI + d, 0.55f).En(o).Girada(Q4.RY(-0.13f) * Q4.RX(-0.15f)); M.Casquete(1, 6, R0 * 1.055f * bl, 0f, 0.075f);
                }
                if (r.SinParpados) continue;
                // parpado: media esfera del color de la piel con el borde abultado; el animador la baja girando en X
                M.Liza(piel, H.ParpI + d).En(o).Girada(Q4.RX(-Mate.PI * 0.5f)); M.Casquete(4, 14, R0 * 1.10f, 0f, 1.60f); M.Liza(piel.Por(0.80f), H.ParpI + d).En(o); M.Toro(5, 16, R0 * 1.095f, R0 * 0.085f);
                M.Liza(ojera, H.BajoI + d).En(o).Girada(Q4.RX(Mate.PI * 0.5f)); M.Casquete(4, 14, R0 * 1.075f, 0f, 1.58f); M.Liza(ojera.Por(0.86f), H.BajoI + d).En(o); M.Toro(4, 16, R0 * 1.07f, R0 * 0.07f);
                if (r.Lleva("pestanas") || r.Lleva("pestanas_gigantes"))
                {
                    float g = r.Lleva("pestanas_gigantes") ? 2.3f : 1f; for (int i = -2; i <= 2; i++) { float a = i * 0.36f + s * 0.22f; if (g > 2f && s > 0 && i == 2) continue; V3 b = new V3(Mate.Sen(a), 0f, Mate.Cos(a)) * (R0 * 1.12f); M.Liza(Tinte.De(0x15121A), H.ParpI + d).En(o); M.Tubo(4, Malla.Arco(b, b * (1f + 0.22f * g) + new V3(0f, 0.002f, 0f), b * (1f + 0.34f * g) + new V3(0f, 0.018f * g, 0f), 4), t => 0.0052f * (g > 2f ? 1.5f : 1f) * (1.05f - t), true); }
                }
            }
            for (int d = 0; d < 2; d++)
            {   // cejas
                int s = d == 0 ? -1 : 1; V3 c = Abs[H.CejaI + d]; float g = r.Lleva("cejas_viejo") ? 2.4f : 1f, w = R0 * 0.92f; Tinte col = r.Lleva("cejas_viejo") ? Tinte.De(0xF4F4F4) : r.Pelo.Luz > r.Cara.Luz * 0.85f ? r.Cara.Por(0.42f) : r.Pelo;
                V3 a = Frente(c.X - w, c.Y - 0.004f), b = Frente(c.X + w, c.Y - 0.004f), m = Frente(c.X, c.Y + 0.016f); V3 z = new V3(0f, 0f, 0.016f);
                M.Liza(col, H.CejaI + d); M.Tubo(6, Malla.Arco(a + z, m + z * 1.4f, b + z, 5), t => 0.0120f * g * (0.55f + 0.75f * G.Raiz(Mate.Sen(t * Mate.PI))), true);
            }
        }

        /// <summary>Boca de cuatro huesos: arriba, abajo y las dos comisuras. Moviendolos salen la linea seria, la sonrisa, el grito y el puchero.</summary>
        void Boca3()
        {
            Rasgos r = R; int lados = M.Div(22, 10); float yb = Abs[H.BocaSup].Y - 0.004f, w = BocaAncho; Tinte dentro = Tinte.De(0x3B0C14); bool labial = r.Lleva("labial") || r.Lleva("labial_corrido"); Tinte labio = labial ? r.Id == "rena" ? r.Segundo : Tinte.De(0xE0245E) : r.Cara.Por(0.60f);
            Func<float, float, float, V3> pun = (f, k, z) => { float x = w * k * Mate.Cos(f), y = 0.0045f * k * Mate.Sen(f); V3 p = Frente(x, yb); return new V3(x, yb + y, p.Z + z); };
            Func<float, float, Peso> pes = (f, k) => { float c = Mate.Cos(f), s = Mate.Sen(f), cc = c * c * k, sup = (s > 0f ? s * s : 0f) * k + (1f - k) * 0.5f, inf = (s < 0f ? s * s : 0f) * k + (1f - k) * 0.5f; return new Peso(H.BocaSup, H.BocaInf, sup + inf < 1e-5f ? 0.5f : sup / (sup + inf), c > 0f ? H.BocaDer : H.BocaIzq, cc); };
            int[] antes = null; float[] ks = { 0f, 0.5f, 0.82f, 1f }; V3 n = new V3(0f, 0f, 1f); M.Liza(dentro, H.Cabeza);
            for (int q = 0; q < ks.Length; q++)
            {
                int[] fila = new int[lados + 1]; for (int i = 0; i <= lados; i++) { float f = i / (float)lados * Mate.DosPI, k = ks[q]; M.Pesar = _ => pes(f, k); M.Color = Tinte.Mezcla(Tinte.De(0x5A141E), dentro, k); fila[i] = M.Vert(pun(f, k, 0.004f), n, 0.5f, 0.5f); }
                if (antes != null) for (int i = 0; i < lados; i++) M.Cuad(antes[i], antes[i + 1], fila[i + 1], fila[i]); antes = fila;
            }
            // labio: cordon alrededor
            float g = labial ? r.Id == "rena" ? 0.017f : 0.0110f : 0.0074f; M.Liza(labio, H.Cabeza, 0f, labial ? 0.7f : 0.1f); int[][] an = new int[7][];
            for (int q = 0; q < 7; q++)
            {
                an[q] = new int[lados + 1]; float a = q / 6f * Mate.PI, sale = Mate.Sen(a) * g * 0.85f, lejos = -Mate.Cos(a) * g;
                for (int i = 0; i <= lados; i++) { float f = i / (float)lados * Mate.DosPI; V3 o = new V3(Mate.Cos(f), Mate.Sen(f), 0f), p = pun(f, 1f, 0.002f) + o * lejos + new V3(0f, 0f, sale); M.Pesar = _ => pes(f, 1f); an[q][i] = M.Vert(p, (o * (-Mate.Cos(a)) + new V3(0f, 0f, Mate.Sen(a) + 0.05f)).Normal, 0.5f, 0.5f); }
                if (q > 0) for (int i = 0; i < lados; i++) M.Cuad(an[q - 1][i], an[q - 1][i + 1], an[q][i + 1], an[q][i]);
            }
            if (r.Id == "rena") { M.Liza(r.Segundo, H.Cabeza, 0f, 0.4f).En(Abs[H.BocaDer] + new V3(0.035f, 0.010f, 0.006f)).Girada(0f, 35f, 35f); M.Bola(3, 0.030f, 0.008f, 0.004f); }
            // dientes arriba, colgados del hueso de arriba; lengua abajo. El animador los estira solo cuando la boca se abre.
            float zt = Abs[H.BocaSup].Z + 0.0085f, wd = w * (r.Id == "promotora" ? 0.90f : r.Id == "quiltro" ? 0.85f : 0.62f), hd = r.Id == "promotora" ? 0.028f : 0.017f; M.Liza(new Tinte(0.98f, 0.96f, 0.90f), H.BocaSup, 0.05f, 0.4f); M.Celda = r.Id == "promotora" ? Atlas.Diente : Atlas.Blanco;
            M.Lamina(6, 1, (u, v) => { float x = (0.5f - u) * 2f * wd; V3 p = Frente(x, yb); return new V3(x, yb + 0.002f - (1f - v) * hd * (1f - 0.45f * (u * 2f - 1f) * (u * 2f - 1f)), p.Z + 0.0085f); });
            M.Liza(Tinte.De(0xE0576B), H.BocaInf, 0f, 0.3f).En(0f, yb + 0.012f, zt - 0.006f); M.Bola(4, w * 0.46f, 0.016f, 0.007f);
        }

        void Orejas()
        {
            Rasgos r = R; float l = 0.32f * r.LargoPelo; if (r.Orejas == Oreja.Nada || Cubre("capucha_boletas", "cabezal", "turbante", "cara_pantalla")) return; bool capucha = r.Lleva("capucha");
            for (int d = 0; d < 2; d++)
            {
                int s = d == 0 ? -1 : 1, h = H.OrejaI + d; V3 o = Abs[h]; Tinte dentro = Tinte.Mezcla(r.OrejaPunta, new Tinte(0.95f, 0.62f, 0.58f), 0.45f);
                if (r.Orejas == Oreja.Redonda || r.Orejas == Oreja.Chica || r.Orejas == Oreja.Raton)
                {
                    if (capucha) continue;
                    float k = r.Orejas == Oreja.Raton ? 1.55f : r.Orejas == Oreja.Chica ? 0.7f : 1f; k *= r.OrejaTam; V3 c = o + new V3(s * 0.038f * k, r.Orejas == Oreja.Raton ? 0.065f : 0.006f, -0.005f);
                    M.Peluda(r.OrejaPunta, h, l).En(c).Girada(0f, -s * 24f, 0f); M.Bola(5, 0.056f * k, 0.060f * k, 0.022f * k); M.Liza(dentro, h).En(c + new V3(s * 0.004f, 0f, 0.013f * k)).Girada(0f, -s * 24f, 0f); M.Bola(4, 0.035f * k, 0.039f * k, 0.013f * k);
                }
                else if (r.Orejas == Oreja.Doblada)
                {   // salen por los lados de la capucha y se caen
                    M.Peluda(r.Pelaje, h, l); V3 a = o + new V3(-s * 0.02f, 0.07f, 0f); M.Tubo(8, Malla.Arco(a, a + new V3(s * 0.11f, 0.075f, 0f), a + new V3(s * 0.125f, -0.045f, 0.02f), 7), t => 0.026f + 0.022f * Mate.Sen(t * Mate.PI), true, 0.55f);
                }
                else if (r.Orejas == Oreja.Atras)
                {
                    M.Peluda(r.OrejaPunta, h, l); M.Pintar = (p, n) => Tinte.Mezcla(r.Pelaje, r.OrejaPunta, G.Paso(o.Z - 0.05f, o.Z - 0.12f, p.Z)).ConA(l); V3 a = o + new V3(-s * 0.012f, 0.05f, 0.01f); M.Tubo(8, Malla.Arco(a, a + new V3(s * 0.05f, 0.05f, -0.06f), a + new V3(s * 0.045f, 0.035f, -0.18f), 7), t => 0.034f * (1f - t * 0.75f), true, 0.5f);
                }
                else if (r.Orejas == Oreja.Rena)
                {
                    M.Peluda(r.Pelaje, h, l); V3 a = o + new V3(-s * 0.01f, 0.02f, 0f); M.Tubo(8, Malla.Arco(a, a + new V3(s * 0.10f, 0.055f, 0f), a + new V3(s * 0.20f, 0.00f, 0.02f), 7), t => 0.016f + 0.034f * Mate.Sen(Mate.Uno(t * 0.9f + 0.05f) * Mate.PI), true, 0.6f);
                    M.Liza(dentro, h); M.Tubo(6, Malla.Arco(a + new V3(s * 0.03f, 0.012f, 0.022f), a + new V3(s * 0.10f, 0.05f, 0.028f), a + new V3(s * 0.17f, 0.008f, 0.040f), 5), t => 0.007f + 0.018f * Mate.Sen(t * Mate.PI), true, 0.5f);
                }
            }
        }

        /// <summary>Libera la malla cuando ya se subio a la tarjeta; el esqueleto queda para animar.</summary>
        public void Soltar() { M = null; }
        void Cerrar()
        {
            Abs[H.CosaI] = Abs[H.ManoI]; Abs[H.CosaD] = Abs[H.ManoD];
            for (int i = 0; i < H.Total; i++) Local[i] = H.Padre[i] < 0 ? Abs[i] : Abs[i] - Abs[H.Padre[i]];
        }
    }
}
