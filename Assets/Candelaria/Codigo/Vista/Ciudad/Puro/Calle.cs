using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Cosas chicas de la vereda, entradas de los sectores solo en auto y los lugares de la segunda tanda del mapa.</summary>
    public sealed partial class Taller
    {
        // ---------- vereda: el frente (+Z) mira al muro, la solera queda atrás ----------
        /// <summary>Caja de empalme verde con aviso de peligro.</summary>
        void CajaLuz() { Pinta v = Pinta.De(Tinta.H(0x5f7d6a)), o = v.Por(0.75f); D.Caja(0, 0, 0, 0.86f, 0.10f, 0.46f, Pinta.De(Tinta.H(0xb0aea8), Capas.Hormigon)); D.Caja(0, 0.10f, 0, 0.78f, 1.10f, 0.38f, v, Lados.Muros); D.Caja(0, 1.20f, 0, 0.86f, 0.07f, 0.46f, o, Lados.Todos); D.Panel(0, 0.14f, 0.195f, 0.03f, 1.0f, o); D.Panel(0.20f, 0.78f, 0.196f, 0.20f, 0.20f, Pinta.De(Amarillo)); D.Panel(-0.20f, 0.30f, 0.196f, 0.22f, 0.20f, o); }
        /// <summary>Dos o tres bolsas de basura amontonadas.</summary>
        void Bolsas() { int n = Az.Entre(2, 4); for (int i = 0; i < n; i++) { float e = Az.Entre(0.26f, 0.38f), x = -0.35f + i * 0.40f, z = Az.Entre(-0.10f, 0.12f); Pinta q = Pinta.De(i == 1 && Az.Prob(0.4f) ? Tinta.H(0x3f6f9a) : Tinta.H(0x23262b)); D.Bola(new V3(x, e * 0.72f, z), e, e * 0.86f, e, 7, 4, q, -0.7f, Az, 0.14f); D.Cilindro(x, e * 1.46f, z, 0.035f, 0.075f, 0.13f, 5, q, false); } if (Az.Prob(0.35f)) D.Caja(0.62f, 0, 0.05f, 0.42f, 0.34f, 0.34f, Pinta.De(Tinta.H(0xb58a58))); }
        static readonly string[] Pie = { "COMPLETO $2", "HOY PIZZA", "ABIERTO", "HAY HIELO", "2X1 PAPAS", "SE ARRIENDA", "FÍO MAÑANA", "HAY COLACIÓN" };
        /// <summary>Pizarra de pie, de dos caras, cruzada en la vereda.</summary>
        void LetreroPie()
        {
            string t = Pie[Az.Entre(0, Pie.Length)]; Pinta m = Pinta.De(MaderaP, Capas.Madera), n = Pinta.De(Tinta.H(0x23302b)); Marco g = Base.Hijo(0, 0, 0, Mate.PI * 0.5f); for (int s = 0; s < 2; s++)
            {
                Fija(g.Hijo(0, 0, 0, s * Mate.PI)); V3 a = new V3(0.31f, 0.02f, 0.26f), b = new V3(0.31f, 1.0f, 0.02f), c = new V3(-0.31f, 1.0f, 0.02f), d = new V3(-0.31f, 0.02f, 0.26f); D.Cara(a, b, c, d, m); D.Cara(d, c, b, a, m.Por(0.6f)); V3 k = Malla.Cruz(b - a, d - a).Normal * 0.012f; V3 h0 = V3.Mezcla(a, b, 0.18f), h1 = V3.Mezcla(a, b, 0.94f), h2 = V3.Mezcla(d, c, 0.94f), h3 = V3.Mezcla(d, c, 0.18f); D.Cara(V3.Mezcla(h0, h3, 0.10f) + k, V3.Mezcla(h1, h2, 0.10f) + k, V3.Mezcla(h2, h1, 0.10f) + k, V3.Mezcla(h3, h0, 0.10f) + k, n);
                Marco cara = D.M; D.M = g.Hijo(0, 0, 0, s * Mate.PI); string[] p = t.Split(' '); for (int i = 0; i < p.Length && i < 2; i++) Letras.Texto(D, p[i], 0, 0.66f - i * 0.24f, 0.155f + i * 0.06f, 0.13f, 0.18f, Pinta.De(i == 0 ? Tinta.H(0xffe7b0) : Blanco), 0, 0, 0.48f); D.M = cara;
            }
            Fin();
        }
        /// <summary>Quiosco de diarios: cajón verde con alero, cortina a medio subir y revistas.</summary>
        void Quiosco()
        {
            Pinta v = Pinta.De(Tinta.H(0x2f6a58), Capas.Tabla, 1.4f), o = Pinta.De(Tinta.H(0x23463c)), cr = Pinta.De(Tinta.H(0xf0e2bd)); C.Caja(0, 0, 0, 2.4f, 2.35f, 1.6f, v, Lados.Muros); C.Caja(0, 2.35f, 0.12f, 2.8f, 0.16f, 2.05f, o, Lados.Todos); C.Caja(0, 2.51f, 0, 1.9f, 0.50f, 0.9f, Pinta.De(Tinta.H(0xc9493a)).Emite(0.22f, Zona, 0.1f), Lados.SinPiso); Letras.Texto(D, "DIARIOS", 0, 2.68f, 0.462f, 0.23f, 0.18f, Pinta.De(Tinta.H(0xfff0cf)).Emite(0.8f, Zona, 0.1f), 0, 0, 1.7f);
            C.Panel(0, 0.95f, 0.81f, 1.9f, 1.15f, Pinta.De(Calida, Capas.Vidrio).Emite(0.45f, Zona, 0.1f)); D.Caja(0, 0.86f, 0.95f, 2.1f, 0.07f, 0.34f, cr, Lados.Todos); for (int i = 0; i < 7; i++) { float x = -0.84f + i * 0.28f; D.Panel(x, 0.98f + (i % 2) * 0.05f, 0.825f, 0.21f, 0.30f, Pinta.De(Cosas[i % Cosas.Length]).Emite(0.12f, Zona, 0.1f)); D.Panel(x, 0.28f + (i % 3) * 0.04f, 0.815f, 0.21f, 0.32f, Pinta.De(Cosas[(i + 3) % Cosas.Length])); } K.Focos.Add(new FocoC { Pos = C.M.P(new V3(0, 1.6f, 1.5f)), Color = Calida, Radio = 5f, Fuerza = 0.5f, Zona = Zona });
        }
        /// <summary>Letrero municipal de dos patas, con el texto por los dos lados.</summary>
        void LetreroCalle(string t)
        {
            Pinta f = Pinta.De(Metal), v = Pinta.De(Tinta.H(0xe9e2cf)); if (t == "") return; for (int i = -1; i <= 1; i += 2) Palo(C, new V3(i * 0.8f, 0, 0), 2.1f, 0.08f, f); C.Caja(0, 1.05f, 0, 2.3f, 1.05f, 0.06f, v, Lados.Todos); for (int s = 0; s < 2; s++) { Fija(Base.Hijo(0, 0, 0, s * Mate.PI)); Borde(D, 0, 1.12f, 2.12f, 0.90f, 0.04f, 0.036f, Pinta.De(Rojo)); Parrafo(D, t, 0, 1.72f, 0.04f, 0.19f, 2.0f, Pinta.De(Rojo)); } Fin();
        }

        /// <summary>Casa a medio construir: bloques sin estuco, vanos sin ventana, fierros asomados y andamio.</summary>
        void CasaEnObra(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = o.Alto; Pinta b = Pinta.De(o.Color, Capas.Bloque), ho = Pinta.De(Tinta.H(0xb4b1aa), Capas.Hormigon), fi = Pinta.De(Tinta.H(0x8a4f36)), ne = Pinta.De(Tinta.H(0x1c1f24)), mad = Pinta.De(MaderaP, Capas.Madera), met = Pinta.De(Metal); Muros(w, d, 0, h - 0.25f, b); C.Caja(0, h - 0.25f, 0, w + 0.1f, 0.25f, d + 0.1f, ho, Lados.Todos);
            for (int i = 0; i < 4; i++) for (int k = 0; k < 3; k++) Palo(D, new V3(((i & 1) * 2 - 1) * (w * 0.5f - 0.25f - (k & 1) * 0.16f), h, ((i >> 1) * 2 - 1) * (d * 0.5f - 0.25f - (k >> 1) * 0.16f)), Az.Entre(0.6f, 1.2f), 0.035f, fi);
            for (int k = 0; k < 4; k++) { float l = Cara(k, w, d); int n = Math.Max(2, (int)(l / 3.4f)), p = k == 0 ? n / 2 : -1; Tira(C, 0, 0, l, 0.3f, 0.06f, ho); for (int i = 0; i <= n; i++) Tira(C, -l * 0.5f + 0.15f + i * (l - 0.3f) / n, 0, 0.3f, h - 0.25f, 0.05f, ho); for (int i = 0; i < n; i++) { float x = -l * 0.5f + (i + 0.5f) * l / n; if (i == p) { C.Panel(x, 0, 0.02f, 1.1f, 2.15f, ne); continue; } C.Panel(x, 0.95f, 0.02f, 1.4f, 1.2f, ne); if (Az.Prob(0.3f)) for (int j = 0; j < 3; j++) D.Panel(x, 1.05f + j * 0.38f, 0.04f, 1.7f, 0.18f, mad); } }
            int lado = Az.Prob(0.5f) ? 1 : 3; float la = Cara(lado, w, d); for (int i = 0; i < 3; i++) { float x = (i - 1) * 2.0f; Palo(D, new V3(x, 0, 0.35f), 3.6f, 0.05f, met); Palo(D, new V3(x, 0, 1.25f), 3.6f, 0.05f, met); D.Viga(new V3(x, 1.8f, 0.35f), new V3(x, 1.8f, 1.25f), 0.04f, 0.04f, met); } D.Caja(0, 1.85f, 0.8f, 4.3f, 0.06f, 0.85f, mad, Lados.Todos); D.Viga(new V3(-2f, 0.1f, 1.25f), new V3(0, 1.8f, 1.25f), 0.03f, 0.03f, met); D.Viga(new V3(2f, 0.1f, 1.25f), new V3(0, 1.8f, 1.25f), 0.03f, 0.03f, met);
            Cara(0, w, d); D.Caja(w * 0.32f, 0, 1.6f, 1.3f, 0.6f, 0.8f, Pinta.De(Tinta.H(0xa4583f), Capas.Ladrillo)); for (int i = 0; i < 3; i++) D.Caja(-w * 0.34f, i * 0.16f, 1.5f, 0.75f, 0.15f, 0.45f, Pinta.De(Tinta.H(0xcfc6b2))); Letras.Texto(D, "SE VENDE", 0, h - 0.62f, 0.06f, 0.30f, 0.18f, Pinta.De(Rojo), 0, 0, w * 0.4f);
        }

        // ---------- sectores solo en auto ----------
        /// <summary>Caseta con guardia, barrera levantada y letrero. La reja de alrededor viene en los muros del mapa.</summary>
        public void Acceso(AccesoP a)
        {
            En(a.Caseta, a.CasetaRot, 0.12f); float w = a.CasetaTam.X, d = a.CasetaTam.Z, h = a.CasetaAlto; Pinta m = Pinta.De(Tinta.H(0xe6dcc3), Capas.Estuco), te = Pinta.De(Tinta.H(0x7d4636), Capas.Teja), ma = Pinta.De(Tinta.H(0x2f4a3c)); Muros(w, d, 0, h, m); TechoCuatroAguas(w, d, h, 0.8f, 0.4f, te, ma);
            for (int k = 0; k < 4; k++) { float l = Cara(k, w, d); Tira(C, 0, 0, l, 0.8f, 0.05f, ma); if (k == 2) { Puerta(0, 0.85f, 2.05f, ma, ma); continue; } C.Panel(0, 1.0f, 0.03f, l * 0.72f, 1.2f, Pinta.De(Calida, Capas.Vidrio).Emite(0.7f, Zona, 0.08f)); Borde(D, 0, 1.0f, l * 0.72f, 1.2f, 0.07f, 0.055f, ma); } Fin(); Foco(0, 2f, 0, Calida, 8f, 0.9f);
            // barrera: pivote al lado de la caseta y brazo arriba, para que pase el Uber
            En(a.Pos, a.Rot); V2 r = Mate.Dir(a.Rot).Derecha; float lado = V2.Punto(a.Caseta - a.Pos, r) > 0 ? 1f : -1f, x0 = lado * (a.Largo * 0.5f + 0.35f); Pinta ro = Pinta.De(Rojo), bl = Pinta.De(Blanco), am = Pinta.De(Amarillo); C.Caja(x0, 0.12f, 0, 0.45f, 1.0f, 0.45f, am, Lados.SinPiso); int n = 9; float brazo = a.Largo * 0.92f, s = 0.9246f, co = 0.3809f; V3 p = new V3(x0, 1.0f, 0.30f), u = new V3(-lado * co, s, 0); for (int i = 0; i < n; i++) C.Viga(p + u * (brazo * i / n), p + u * (brazo * (i + 1) / n), 0.10f, 0.14f, i % 2 == 0 ? ro : bl); C.Caja(x0 + lado * 0.45f, 0.75f, 0.30f, 0.45f, 0.4f, 0.3f, Pinta.De(Fierro), Lados.Todos); C.Caja(x0, 1.12f, 0, 0.18f, 0.16f, 0.18f, Pinta.De(Tinta.H(0xff5140)).Emite(1f, CanalTitila, 0.05f), Lados.Todos);
            // letrero al otro lado, mirando al que llega
            float x1 = -lado * (a.Largo * 0.5f + 1.5f); for (int i = -1; i <= 1; i += 2) Palo(C, new V3(x1 + i * 0.95f, 0.12f, 1.2f), 2.5f, 0.09f, Pinta.De(Metal)); C.Caja(x1, 1.45f, 1.2f, 2.5f, 1.15f, 0.08f, Pinta.De(Tinta.H(0x23463c)), Lados.Todos); Letras.Texto(C, "SOLO AUTOS", x1, 2.12f, 1.25f, 0.28f, 0.18f, Prende(Tinta.H(0xffe7b0), 0.6f), 0, 0, 2.2f); Letras.Texto(D, a.Sector.ToUpperInvariant(), x1, 1.78f, 1.25f, 0.17f, 0.17f, Pinta.De(Blanco), 0, 0, 2.2f); Letras.Texto(D, "PEATONES NO", x1, 1.53f, 1.25f, 0.17f, 0.17f, Pinta.De(Blanco), 0, 0, 2.2f); Fin();
        }

        // ---------- lugares de la segunda tanda ----------
        /// <summary>Carrito de completos: casa rodante con ventanal, toldo y ampolletas.</summary>
        void Carrito(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = Math.Max(2.9f, o.Alto - 0.3f); Pinta c = Pinta.De(o.Color), cr = Pinta.De(Crema), ne = Pinta.De(Negro); Patio(o, Tinta.H(0x9d958a), Capas.Baldosa, 0.004f, 3f); C.Caja(0, 0.45f, 0, w, h - 0.45f, d, c, Lados.Todos); C.Caja(0, 1.15f, 0, w + 0.04f, 0.32f, d + 0.04f, cr, Lados.Muros); C.Caja(0, h, 0, w * 0.96f, 0.16f, d * 0.94f, cr, Lados.SinPiso); for (int i = 0; i < 4; i++) Rueda(C, ((i & 1) * 2 - 1) * (w * 0.30f), 0.42f, ((i >> 1) * 2 - 1) * (d * 0.5f - 0.30f), 0.42f, 1f, ne, Pinta.De(Metal)); C.Caja(0, 0, d * 0.5f - 0.10f, w * 0.96f, 0.45f, 0.1f, ne, Lados.Muros);
            Cara(0, w, d); C.Panel(-w * 0.08f, 1.55f, 0.03f, w * 0.62f, 1.05f, Pinta.De(Tinta.H(0xffd9a0), Capas.Vidrio).Emite(0.7f, Zona, 0.08f)); for (int i = 0; i < 4; i++) { float x = -w * 0.32f + i * w * 0.15f; D.Panel(x, 2.28f, 0.036f, 0.30f, 0.14f, Prende(Blanco)); D.Panel(x + 0.35f, 1.56f, 0.036f, 0.26f + (i % 2) * 0.2f, 0.26f, Pinta.De(Tinta.H(0x8a6a4c)).Emite(0.15f, Zona, 0.1f)); } D.Caja(-w * 0.08f, 1.46f, 0.22f, w * 0.66f, 0.08f, 0.42f, Pinta.De(Metal), Lados.Todos); for (int i = 0; i < 3; i++) D.Cilindro(-w * 0.28f + i * 0.17f, 1.54f, 0.26f, 0.045f, 0.04f, 0.20f, 6, Pinta.De(i == 0 ? Rojo : i == 1 ? Amarillo : Tinta.H(0xf2ead2))); Toldo(-w * 0.08f, 2.85f, w * 0.68f, 1.3f, 0.42f, Rojo, Blanco);
            Letras.Texto(C, "COMPLETOS", w * 0.385f, 2.30f, 0.04f, 0.26f, 0.19f, Prende(Tinta.H(0xffe7b0)), 0.02f, 0f, w * 0.20f); Letras.Texto(D, "LA TÍA", w * 0.385f, 1.90f, 0.04f, 0.24f, 0.19f, Prende(Amarillo, 0.8f), 0, 0, w * 0.17f); Ampolletas(-w * 0.48f, w * 0.48f, h + 0.02f, 0.10f, 0.6f, Ambar); Foco(0, 2.2f, 1.8f, Ambar, 9f, 0.9f); Fin(); MesaQuitasol(-w * 0.30f, d * 0.5f + 2.6f, Rojo); MesaQuitasol(w * 0.28f, d * 0.5f + 2.7f, Amarillo);
        }
        void Kiosco(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = o.Alto; Pinta m = Pinta.De(o.Color, Capas.Tabla), t = Pinta.De(Tinta.H(0x3d5a4a)); Cuerpo(w, d, h, m, t, 0.4f); Patio(o, Tinta.H(0x9d958a), Capas.Baldosa, 0.004f, 2f); Cara(0, w, d); Vidriera(-w * 0.12f, 0.9f, w * 0.60f, 1.6f, 1.2f, t, Adentro(Tinta.H(0xffe2ae), 0.7f)); D.Caja(-w * 0.12f, 0.80f, 0.24f, w * 0.64f, 0.08f, 0.42f, Pinta.De(MaderaP, Capas.Madera), Lados.Todos); Puerta(w * 0.34f, 1.0f, 2.15f, t, Pinta.De(Blanco)); Toldo(-w * 0.10f, h - 0.75f, w * 0.72f, 1.2f, 0.45f, Tinta.H(0x3d7a5a), Blanco); Letrero("KIOSCO SANTA BLANCA", 0, h - 0.62f, w * 0.92f, 0.60f, Tinta.H(0x8a3a30), Tinta.H(0xffe7b0), true); MaquinaBebidas(w * 0.5f + 0.75f, 0.45f); Foco(0, 2.2f, 1.8f, Calida, 8f, 0.7f);
            D.Caja(w * 0.10f, 0.88f, 0.30f, 0.42f, 0.24f, 0.28f, Pinta.De(Tinta.H(0xb58a58)), Lados.SinPiso); Letras.Texto(D, "PERDIDO", w * 0.10f, 0.96f, 0.445f, 0.075f, 0.18f, Pinta.De(Negro), 0, 0, 0.38f); Fin();
        }
        /// <summary>Quincho: techo de tejas sobre muros de palos, parrilla prendida y mesón.</summary>
        void Quincho(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = Math.Max(2.8f, o.Alto - 1.4f); Pinta palo = Pinta.De(Tinta.H(0x7d5436), Capas.Madera), muro = Pinta.De(Tinta.H(0xa8794f), Capas.Tabla, 1.2f), te = Pinta.De(Tinta.H(0x8f4f38), Capas.Teja); Patio(o, Tinta.H(0x9a7f5c), Capas.Tierra, 0.004f, 5f); Muros(w, d, 0, h, muro); TechoCuatroAguas(w, d, h, 1.7f, 1.0f, te, palo);
            for (int k = 0; k < 4; k++) { float l = Cara(k, w, d); int n = Math.Max(2, (int)(l / 3.2f)); Tira(C, 0, 0, l, 0.55f, 0.10f, Pinta.De(Tinta.H(0x8f887c), Capas.Roca, 3f)); for (int i = 0; i <= n; i++) C.Caja(-l * 0.5f + i * l / n, 0, 0.14f, 0.30f, h, 0.30f, palo, Lados.Frente | Lados.Izq | Lados.Der); for (int i = 0; i < n; i++) { float x = -l * 0.5f + (i + 0.5f) * l / n; if (k == 0 && i == n / 2) { Puerta(x, 1.3f, 2.2f, palo, Pinta.De(Crema)); continue; } C.Panel(x, 0.95f, 0.04f, l / n - 0.7f, 1.35f, k == 0 ? Adentro(Tinta.H(0xffb45a), 0.8f) : VidrioOscuro); if (k == 0) Comedor(x, 0.95f, l / n - 0.6f, 1.35f, 0.05f); } }
            Cara(0, w, d); Letrero("QUINCHO VECINAL", 0, h - 0.55f, 5.6f, 0.62f, Tinta.H(0x5a3a26), Tinta.H(0xffe7b0), true, 0.34f); Ampolletas(-w * 0.5f, w * 0.5f, h - 0.20f, 0.95f, 0.8f, Ambar); Foco(0, 2.4f, 2f, Ambar, 10f, 0.8f);
            float px = -w * 0.36f, pz = 2.6f; C.Cilindro(px, 0, pz, 0.62f, 0.62f, 0.85f, 9, Pinta.De(Tinta.H(0x8a5a4a), Capas.Ladrillo)); C.Cilindro(px, 0.85f, pz, 0.52f, 0.52f, 0.05f, 9, Prende(Tinta.H(0xff7a30), 0.9f, CanalFuego)); for (int i = -3; i <= 3; i++) D.Barra(new V3(px - 0.6f, 0.98f, pz + i * 0.15f), new V3(px + 0.6f, 0.98f, pz + i * 0.15f), 0.015f, 4, Pinta.De(Fierro)); Foco(px, 1.2f, pz, Tinta.H(0xff9a50), 6f, 0.7f); for (int i = 0; i < 2; i++) { float x = w * 0.12f + i * 3.4f; D.Caja(x, 0.68f, 3.0f, 2.4f, 0.08f, 0.8f, palo, Lados.Todos); for (int s = -1; s <= 1; s += 2) { D.Caja(x, 0.40f, 3.0f + s * 0.75f, 2.4f, 0.07f, 0.28f, palo, Lados.Todos); D.Caja(x + s * 0.9f, 0, 3.0f, 0.12f, 0.68f, 1.3f, palo, Lados.Muros); } } Fin();
        }
        void Lavanderia(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = o.Alto; Pinta m = Pinta.De(o.Color, Capas.Bloque), t = Pinta.De(Tinta.H(0x2f4a66)), marco = Pinta.De(Blanco); Cuerpo(w, d, h, m, t); Patio(o, Tinta.H(0x8f8a82), Capas.Baldosa, 0.004f, 2f); Cara(0, w, d); float vw = w * 0.60f, vx = -w * 0.14f; Vidriera(vx, 0.7f, vw, 2.3f, 1.6f, marco, Adentro(Tinta.H(0xd6efff), 0.85f), Interior.Vacio);
            int n = Math.Max(3, (int)(vw / 1.0f)); for (int i = 0; i < n; i++) for (int k = 0; k < 2; k++) { float x = vx - vw * 0.5f + (i + 0.5f) * vw / n, y = 0.84f + k * 0.92f; D.Panel(x, y, 0.09f, vw / n * 0.80f, 0.82f, Pinta.De(Blanco).Emite(0.35f, Zona, 0.1f)); int c = D.Ver(new V3(x, y + 0.36f, 0.095f), new V3(0, 0, 1), Pinta.De(i == 1 && k == 0 ? Tinta.H(0xe0702c) : Tinta.H(0x5b87a6)).Emite(0.2f, Zona, 0.1f), 0, 0); for (int q = 0; q <= 10; q++) { V2 e = Mate.Dir(Mate.DosPI * q / 10) * 0.24f; D.Ver(new V3(x - e.X, y + 0.36f + e.Z, 0.095f), new V3(0, 0, 1), Pinta.De(Tinta.H(0x23405a)).Emite(0.1f, Zona, 0.1f), 0, 0); if (q > 0) D.T(c, c + q, c + q + 1); } }
            PuertaDoble(w * 0.32f, 1.7f, 2.4f, marco, Adentro(Tinta.H(0xd6efff), 0.8f)); Letrero("LAVANDERÍA", -w * 0.10f, h - 1.55f, w * 0.72f, 0.95f, Tinta.H(0x2f4a66), Blanco, true); Neon("24 HORAS", w * 0.34f, h - 1.25f, 0.42f, Cian, 3.2f); Foco(0, 2.4f, 2.2f, Tinta.H(0xd6efff), 9f, 0.7f); for (int k = 1; k < 4; k++) { float l = Cara(k, w, d); if (k == 2) { Puerta(l * 0.25f, 1.1f, 2.2f, t, t, false); Trastienda(l); } else if (!Tapada(k, w, d)) for (int i = -1; i <= 1; i++) Ventana(i * l * 0.3f, 1.4f, 1.3f, 1.1f, VidrioOscuro, t, 1); } Fin();
        }
        /// <summary>El Santuario: baby fútbol de noche con reja baja, focos y un carro de smash al lado. Nada choca, así que las cosas grandes van en los bordes.</summary>
        void Santuario(ObraP o)
        {
            Cancha(o, false); float w = o.Tam.X, d = o.Tam.Z; Pinta az = Pinta.De(Tinta.H(0x3f7fa8)), ne = Pinta.De(Negro); Marco g = C.M; for (int s = -1; s <= 1; s += 2) Baranda(D, new V3(-w * 0.5f, 0, s * d * 0.5f), new V3(s > 0 ? -2.2f : w * 0.5f, 0, s * d * 0.5f), 1.1f, 1.1f, Pinta.De(Blanco), 0.05f); Baranda(D, new V3(2.2f, 0, d * 0.5f), new V3(w * 0.5f, 0, d * 0.5f), 1.1f, 1.1f, Pinta.De(Blanco), 0.05f);
            for (int s = -1; s <= 1; s += 2) C.Cilindro(s * 2.4f, 0, d * 0.5f, 0.12f, 0.12f, 3.6f, 6, az); Fija(g.Hijo(0, 0, d * 0.5f, 0)); Letrero("EL SANTUARIO", 0, 2.6f, 5.4f, 0.95f, Tinta.H(0x23404f), Tinta.H(0xffd23c), true, 0.1f); Letras.Texto(D, "FALTA UNO", 0, 2.36f, 0.12f, 0.2f, 0.18f, Prende(Blanco, 0.7f)); Fija(g);
            float cx = w * 0.5f - 4.2f, cz = d * 0.5f + 1.9f; Fija(g.Hijo(cx, 0, cz, 0)); C.Caja(0, 0.4f, 0, 4.6f, 2.2f, 2.1f, az, Lados.Todos); C.Caja(0, 0.12f, 0, 4.2f, 0.3f, 1.8f, ne, Lados.Muros); for (int i = 0; i < 4; i++) Rueda(C, ((i & 1) * 2 - 1) * 1.5f, 0.36f, ((i >> 1) * 2 - 1) * 0.95f, 0.36f, 1f, ne, Pinta.De(Metal)); C.Panel(-0.2f, 1.25f, 1.07f, 2.7f, 0.95f, Pinta.De(Tinta.H(0xffd9a0), Capas.Vidrio).Emite(0.8f, Zona, 0.08f)); D.Caja(-0.2f, 1.16f, 1.25f, 2.9f, 0.07f, 0.4f, Pinta.De(Metal), Lados.Todos); Letras.Texto(C, "SMASH", 0, 2.28f, 1.07f, 0.24f, 0.2f, Prende(Tinta.H(0xffd23c)), 0.02f); Foco(0, 2f, 2.2f, Ambar, 7f, 0.8f); Fin();
        }
        /// <summary>La obra eterna: losas con pilares, fierros a la vista, montón de tierra, betonera y el cartel que miente.</summary>
        void ObraEterna(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, piso = 3.2f; Patio(o, Suelo.ColTierra, Capas.Tierra, 0.004f); Pinta ho = Pinta.De(Tinta.H(0xb4b1aa), Capas.Hormigon), fi = Pinta.De(Tinta.H(0x8a4f36)), am = Pinta.De(Tinta.H(0xe2a62c)), mad = Pinta.De(MaderaP, Capas.Madera); float bw = w * 0.62f, bd = d * 0.52f, bz = -d * 0.16f;
            for (int p = 1; p <= 2; p++) { float fr = p == 1 ? 1f : 0.62f; C.Caja(-bw * (1f - fr) * 0.5f, p * piso, bz, bw * fr, 0.24f, bd, ho.Por(p == 1 ? 1f : 0.95f), Lados.Todos); }
            for (int i = 0; i < 4; i++) for (int j = 0; j < 3; j++) { float x = -bw * 0.5f + 0.4f + i * (bw - 0.8f) / 3f, z = bz - bd * 0.5f + 0.4f + j * (bd - 0.8f) / 2f; int q = x < bw * 0.12f ? 2 : 1; C.Caja(x, 0, z, 0.42f, q * piso, 0.42f, ho, Lados.Muros); for (int k = 0; k < 4; k++) Palo(D, new V3(x + ((k & 1) * 2 - 1) * 0.13f, q * piso + 0.2f, z + ((k >> 1) * 2 - 1) * 0.13f), Az.Entre(0.7f, 1.3f), 0.035f, fi); }
            Baranda(D, new V3(-bw * 0.5f, piso + 0.24f, bz + bd * 0.5f), new V3(bw * 0.5f, piso + 0.24f, bz + bd * 0.5f), 0.9f, 1.6f, am, 0.05f); for (int i = 0; i < 3; i++) { V3 a = new V3(bw * 0.36f + i * 0.1f, 0, bz + bd * 0.5f + 2.6f), b = new V3(bw * 0.36f + i * 0.1f, piso + 0.2f, bz + bd * 0.5f); if (i == 1) C.Viga(a, b, 0.9f, 0.06f, mad); }
            C.Bola(new V3(-w * 0.32f, 0.1f, d * 0.26f), 3.0f, 1.7f, 2.5f, 9, 5, Pinta.De(Tinta.H(0x94764f), Capas.Tierra), -0.3f, Az, 0.14f); D.Caja(w * 0.05f, 0, d * 0.22f, 2.2f, 0.7f, 1.2f, Pinta.De(Tinta.H(0xa4583f), Capas.Ladrillo)); D.Caja(w * 0.05f + 0.3f, 0.7f, d * 0.22f, 1.4f, 0.45f, 1.1f, Pinta.De(Tinta.H(0xa4583f), Capas.Ladrillo)); for (int i = 0; i < 5; i++) D.Barra(new V3(w * 0.18f, 0.12f + (i % 2) * 0.14f, d * 0.12f + i * 0.16f), new V3(w * 0.18f + 4f, 0.12f + (i % 2) * 0.14f, d * 0.12f + i * 0.16f), 0.05f, 5, fi, true);
            float mx = -w * 0.10f, mz = d * 0.30f; C.Barra(new V3(mx - 0.4f, 0.9f, mz), new V3(mx + 0.5f, 1.35f, mz), 0.55f, 9, Pinta.De(Tinta.H(0xe2842c)), true); for (int i = -1; i <= 1; i += 2) D.Viga(new V3(mx + i * 0.5f, 0, mz - 0.4f), new V3(mx, 1.0f, mz), 0.07f, 0.07f, Pinta.De(Fierro)); Cono(w * 0.30f, d * 0.42f); Cono(w * 0.38f, d * 0.38f); Cono(-w * 0.05f, d * 0.44f);
            Marco g = C.M; Fija(g.Hijo(w * 0.22f, 0, d * 0.5f - 0.5f, 0)); for (int i = -1; i <= 1; i += 2) C.Caja(i * 2.3f, 0, 0, 0.16f, 3.6f, 0.16f, mad, Lados.SinPiso); C.Caja(0, 1.5f, 0, 5.4f, 2.2f, 0.12f, Pinta.De(Blanco), Lados.Todos); C.Panel(0, 3.0f, 0.07f, 5.4f, 0.7f, Pinta.De(Tinta.H(0x2f62a8))); Letras.Texto(C, "ENTREGA INMEDIATA", 0, 3.22f, 0.08f, 0.32f, 0.18f, Prende(Blanco, 0.5f), 0, 0, 5f); Letras.Texto(D, "MARZO 2023", 0, 2.45f, 0.07f, 0.36f, 0.18f, Pinta.De(Rojo), 0, 0, 4.8f); Letras.Texto(D, "AHORA SÍ QUE SÍ", 0, 1.85f, 0.07f, 0.26f, 0.17f, Pinta.De(Tinta.H(0x3a4048)), 0, 0, 4.8f); Fija(g);
            C.Cilindro(-w * 0.40f, 0, d * 0.42f, 0.09f, 0.07f, 4.6f, 6, Pinta.De(Metal)); C.Caja(-w * 0.40f, 4.5f, d * 0.42f, 0.7f, 0.3f, 0.4f, Prende(Tinta.H(0xffe0a8)), Lados.Todos); Foco(-w * 0.34f, 4f, d * 0.36f, Tinta.H(0xffd09a), 13f, 0.8f); Fin();
        }
    }
}
