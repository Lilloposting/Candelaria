using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Edificios de relleno: locales del centro, casas continuas del pueblo, departamentos, galpones y casas con jardín.</summary>
    public sealed partial class Taller
    {
        static readonly uint[] Marcos = { Tinta.H(0x24513f), Tinta.H(0xece7da), Tinta.H(0x2b3038), Tinta.H(0x6d2f33), Tinta.H(0x2f4a66), Tinta.H(0x5b4634) };
        static readonly string[] Rubros = { "ALMACÉN", "LAVANDERÍA", "PELUQUERÍA", "FERRETERÍA", "PANADERÍA", "LIBRERÍA", "ÓPTICA", "VERDULERÍA", "ZAPATERÍA", "SASTRE", "EMPANADAS", "CAFÉ", "FLORES", "MASCOTAS", "TATUAJES", "CERRAJERO", "BAZAR", "HELADOS", "SUSHI", "PIZZA", "BICICLETAS", "FOTOS", "MINIMARKET", "ALFOMBRAS", "RELOJES" };

        /// <summary>Hay otra obra pegada a esa cara: no vale la pena ponerle ventanas.</summary>
        bool Tapada(int lado, float w, float d) { V2 p = lado == 0 ? Base.P2(0, d * 0.5f + 1.1f) : lado == 1 ? Base.P2(w * 0.5f + 1.1f, 0) : lado == 2 ? Base.P2(0, -d * 0.5f - 1.1f) : Base.P2(-w * 0.5f - 1.1f, 0); return K.HayObra(p); }

        public void Relleno(ObraP o)
        {
            En(o.Pos, o.Rot);
            if (o.EnObra) { CasaEnObra(o); Fin(); return; }
            switch (o.Tipo) { case "local": Local(o); break; case "casa_continua": Continua(o); break; case "departamentos": Deptos(o); break; case "galpon": Galpon(o); break; default: if (Poblado.EsTienda(o.Tipo)) Tienda(o); else Casa(o); break; }
            Fin();
        }
        static int CapaMuro(uint color, Azar a) { float l = Tinta.Luma(color), r = Tinta.R(color) - Tinta.B(color); return r > 0.22f && l < 0.68f && a.Prob(0.75f) ? Capas.Ladrillo : a.Prob(0.4f) ? Capas.Tabla : a.Prob(0.4f) ? Capas.Bloque : Capas.Estuco; }

        /// <summary>Caja de muros sin tapa.</summary>
        void Muros(float w, float d, float y0, float y1, Pinta q) { C.Caja(0, y0, 0, w, y1 - y0, d, q, Lados.Muros); }

        void Local(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = o.Alto; int pisos = o.Pisos; uint col = Tinta.Vario(o.Color, Az, 0.06f); int capa = CapaMuro(col, Az); if (capa == Capas.Ladrillo) col = Tinta.Mezcla(col, Tinta.H(0x7d4a3a), 0.45f); Pinta muro = Pinta.De(col, capa);
            uint tri = Marcos[Az.Entre(0, Marcos.Length)]; if (Math.Abs(Tinta.Luma(tri) - Tinta.Luma(col)) < 0.16f) tri = Tinta.Luma(col) > 0.5f ? Marcos[0] : Marcos[1]; Pinta marco = Pinta.De(tri), base1 = Pinta.De(Tinta.Por(tri, 0.9f), Capas.Madera); float alto1 = 3.7f; if (pisos == 1) alto1 = Math.Min(h - 0.9f, 3.6f); float piso = pisos > 1 ? (h - alto1 - 1.1f) / (pisos - 1) : 3f;
            Muros(w, d, 0, h, muro); TechoPlano(w, d, h, 0.9f, muro, Pinta.De(o.ColorTecho, Capas.Hormigon), marco); bool pilares = Az.Prob(0.55f), cintura = Az.Prob(0.7f), fuego = pisos >= 3 && Az.Prob(0.5f);
            for (int k = 0; k < 4; k++)
            {
                if (k > 0 && Tapada(k, w, d)) continue; float l = Cara(k, w, d);
                if (pilares) { C.Caja(l * 0.5f - 0.25f, 0, 0.05f, 0.5f, h, 0.14f, marco, Lados.Frente | Lados.Izq | Lados.Der); C.Caja(-l * 0.5f + 0.25f, 0, 0.05f, 0.5f, h, 0.14f, marco, Lados.Frente | Lados.Izq | Lados.Der); }
                if (cintura) Tira(C, 0, alto1, l, 0.34f, 0.14f, marco); Tira(C, 0, h - 0.62f, l + 0.2f, 0.40f, 0.22f, marco); if (Az.Prob(0.5f)) for (int i = 0, n = (int)(l / 0.8f); i < n; i++) D.Caja(-l * 0.5f + (i + 0.5f) * l / n, h - 0.86f, 0.09f, 0.22f, 0.24f, 0.18f, marco, Lados.Frente | Lados.Izq | Lados.Der | Lados.Abajo);
                if (k == 0) Vitrina(l, alto1, tri, o.Toldo, null, Az.Prob(0.35f)); else { Tira(C, 0, 0, l, 0.9f, 0.05f, base1); if (k == 2) { Puerta(l * 0.25f, 1.1f, 2.2f, Pinta.De(Tinta.H(0x565b62)), marco, false); Trastienda(l); } }
                float aw = Az.Prob(0.5f) ? 1.25f : 1.05f, ah = Az.Prob(0.5f) ? 1.75f : 1.45f; int nv = Math.Max(1, (int)((l - 1.2f) / 2.7f)); bool esc = fuego && k == (Tapada(1, w, d) ? 0 : 1); float xe = 0;
                for (int p = 1; p < pisos; p++) for (int i = 0; i < nv; i++) { float x = -l * 0.5f + (i + 0.5f) * l / nv; Ventana(x, alto1 + 0.34f + (p - 1) * piso + 0.75f, aw, Math.Min(ah, piso - 1.15f), Luz(0.13f), marco, 2); if (Az.Prob(0.05f) && k > 0) CajaAire(x, alto1 + (p - 1) * piso + 0.45f); }
                if (esc && nv > 0) { int i = nv / 2; xe = -l * 0.5f + (i + 0.5f) * l / nv; EscaleraFuego(xe, alto1 + 0.72f, piso, pisos - 1, Math.Min(3.4f, l - 1f), Tinta.H(0x3a3f57)); }
                if (Az.Prob(0.6f)) Bajada(l * 0.5f - 0.75f, h - 0.6f, marco);
            }
            Fin(); for (int i = Az.Entre(1, 4); i > 0; i--) AireAcondicionado(Az.Entre(-w * 0.3f, w * 0.3f), h - 0.9f, Az.Entre(-d * 0.3f, d * 0.3f), Az.Entre(0.8f, 1.3f)); if (pisos >= 3 && Az.Prob(0.35f)) Estanque(Az.Entre(-w * 0.2f, w * 0.2f), h - 0.9f, -d * 0.15f); if (pisos > 1 && Az.Prob(0.5f)) { C.Caja(w * 0.2f, h - 0.9f, -d * 0.22f, 2.6f, 2.3f, 3.2f, muro.Por(0.92f)); }
        }
        void CajaAire(float x, float y) { D.Caja(x, y, 0.28f, 0.8f, 0.55f, 0.5f, Pinta.De(Tinta.H(0xc3c7c9)), Lados.Todos & ~Lados.Atras); D.Panel(x, y + 0.06f, 0.54f, 0.62f, 0.42f, Pinta.De(Tinta.H(0x5b6168), Capas.Zinc, 3f)); }
        void Bajada(float x, float y, Pinta q) { D.Caja(x, 0.2f, 0.10f, 0.13f, y - 0.2f, 0.13f, q.Por(0.9f), Lados.Frente | Lados.Izq | Lados.Der); }
        void Trastienda(float l) { D.Caja(-l * 0.25f, 0.9f, 0.10f, 0.7f, 0.9f, 0.2f, Pinta.De(Metal), Lados.Todos & ~Lados.Atras); D.Barra(new V3(-l * 0.25f, 1.8f, 0.08f), new V3(-l * 0.25f, 3.4f, 0.08f), 0.04f, 5, Pinta.De(Metal)); C.Caja(l * 0.25f, 2.55f, 0.12f, 0.35f, 0.16f, 0.2f, Pinta.De(Calida).Emite(0.9f, Zona, 0.1f), Lados.Todos & ~Lados.Atras); K.Focos.Add(new FocoC { Pos = C.M.P(new V3(l * 0.25f, 2.4f, 1f)), Color = Calida, Radio = 5.5f, Fuerza = 0.45f, Zona = Zona }); }

        /// <summary>Primer piso comercial: zócalo de tableros, vidrio grande, puerta, letrero y toldo.</summary>
        public void Vitrina(float l, float alto, uint tri, uint toldo, string nombre, bool prendida)
        {
            Pinta m = Pinta.De(tri), tab = Pinta.De(Tinta.Por(tri, 0.86f), Capas.Madera); float ld = Az.Prob(0.5f) ? 1f : -1f, xp = ld * Az.Entre(0f, l * 0.5f - 1.6f), wp = 1.3f; Tira(C, 0, 0, l - 0.1f, 0.62f, 0.10f, tab); Tira(C, 0, alto - 0.85f, l - 0.1f, 0.85f, 0.12f, m);
            float y = 0.62f, h = alto - 0.95f - y; float izq = -l * 0.5f + 0.35f, der = l * 0.5f - 0.35f; Pano(izq, xp - wp * 0.5f - 0.2f, y, h, m, prendida); Pano(xp + wp * 0.5f + 0.2f, der, y, h, m, prendida);
            Puerta(xp, wp, 2.35f, Pinta.De(Tinta.Mezcla(tri, Tinta.H(0x6b3a2c), 0.5f), Capas.Madera), m); string t = nombre ?? Rubros[Az.Entre(0, Rubros.Length)]; uint letra = Tinta.Luma(tri) > 0.5f ? Tinta.H(0x3a2a22) : Tinta.H(0xf0dba6); Letras.Texto(D, t, 0, alto - 0.62f, 0.135f, 0.42f, 0.16f, prendida ? Pinta.De(letra).Emite(0.7f, Zona, 0.12f) : Pinta.De(letra), 0f, 0f, l * 0.8f);
            if (toldo != 0u && Az.Prob(0.7f) && !K.HayParadero(C.M.P2(0, 1.6f), l * 0.5f + 2.5f)) Toldo(0, alto - 0.82f, l - 0.7f, 1.35f, 0.62f, toldo, Blanco); if (prendida) K.Focos.Add(new FocoC { Pos = C.M.P(new V3(0, 1.8f, 1.8f)), Color = Calida, Radio = 7f, Fuerza = 0.5f, Zona = Zona });
            if (Az.Prob(0.22f)) MaquinaBebidas(-xp * 0.8f, -0.17f);        // metida en el muro: asoma menos de lo que ocupa un monito, así no se atraviesa ni tapa la cámara
        }
        void Pano(float a, float b, float y, float h, Pinta m, bool luz) { float w = b - a; if (w < 0.5f) return; Pinta v = luz ? Pinta.De(Tinta.Mezcla(Calida, Blanco, 0.2f), Capas.Vidrio).Emite(0.55f, Zona, 0.12f) : VidrioOscuro; C.Panel((a + b) * 0.5f, y, 0.03f, w, h, v); int n = Math.Max(1, (int)(w / 1.7f)); for (int i = 0; i <= n; i++) D.Panel(a + w * i / n, y, 0.07f, 0.10f, h, m); D.Panel((a + b) * 0.5f, y + h * 0.74f, 0.06f, w, 0.07f, m); }
        public void MaquinaBebidas(float x, float z)
        {
            uint col = Az.Prob(0.5f) ? Tinta.H(0xe0702c) : Tinta.H(0x3b7fae); C.Caja(x, 0.05f, z, 0.95f, 1.85f, 0.8f, Pinta.De(col), Lados.SinPiso); C.Panel(x + 0.12f, 0.75f, z + 0.41f, 0.6f, 1.0f, Pinta.De(Tinta.H(0xffe2b8)).Emite(0.75f, Zona, 0.1f)); D.Panel(x - 0.33f, 0.9f, z + 0.41f, 0.12f, 0.35f, Pinta.De(Fierro));
            Letras.Texto(D, "FRÍA", x + 0.12f, 1.12f, z + 0.42f, 0.18f, 0.2f, Pinta.De(col).Emite(0.3f, Zona, 0.1f)); D.Panel(x, 0.2f, z + 0.41f, 0.7f, 0.3f, Pinta.De(Fierro)); K.Focos.Add(new FocoC { Pos = C.M.P(new V3(x, 1.2f, z + 1.2f)), Color = col, Radio = 4f, Fuerza = 0.45f, Zona = Zona });
        }

        void Continua(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = o.Alto - (o.Techo == "dos_aguas" ? 0.6f : 0f); uint col = Tinta.Vario(o.Color, Az, 0.08f); Pinta muro = Pinta.De(col, Az.Prob(0.45f) ? Capas.Tabla : Capas.Estuco), marco = Pinta.De(Az.Prob(0.6f) ? Blanco : Marcos[Az.Entre(0, Marcos.Length)]), zoc = Pinta.De(Tinta.Por(col, 0.62f), Capas.Estuco);
            Muros(w, d, 0, h, muro); if (o.Techo == "dos_aguas") TechoDosAguas(w, d, h, Math.Min(2.4f, d * 0.22f), 0.45f, true, Pinta.De(o.ColorTecho, Capas.Teja), muro, marco.Por(0.9f)); else TechoPlano(w, d, h, 0.6f, muro, Pinta.De(o.ColorTecho, Capas.Zinc), zoc); float piso = (h - 0.4f) / o.Pisos;
            for (int k = 0; k < 4; k++)
            {
                if (k > 0 && Tapada(k, w, d)) continue; float l = Cara(k, w, d); Tira(C, 0, 0, l, 0.75f, 0.06f, zoc); int nv = Math.Max(1, (int)((l - 0.8f) / 2.6f)), pu = k == 0 ? Az.Entre(0, nv + 1) : -1; int n = k == 0 ? nv + 1 : nv;
                for (int p = 0; p < o.Pisos; p++) for (int i = 0; i < n; i++)
                    {
                        float x = -l * 0.5f + (i + 0.5f) * l / n; if (p == 0 && i == pu) { Puerta(x, 1.0f, 2.15f, Pinta.De(Marcos[Az.Entre(0, Marcos.Length)], Capas.Madera), marco); C.Caja(x + 0.75f, 2.0f, 0.10f, 0.14f, 0.22f, 0.16f, Pinta.De(Calida).Emite(0.9f, Zona, 0.1f), Lados.Todos & ~Lados.Atras); continue; }
                        Ventana(x, p * piso + 0.95f, Math.Min(1.15f, l / n - 0.5f), 1.25f, Luz(0.12f), marco, 2); if (k == 0 && Az.Prob(0.3f)) Jardinera(x, p * piso + 0.55f);
                    }
                if (k == 0 && o.Pisos > 1 && Az.Prob(0.3f)) { float x = 0; C.Caja(x, piso + 0.05f, 0.55f, Math.Min(3f, l * 0.6f), 0.12f, 1.1f, Pinta.De(Tinta.H(0x8f8a80), Capas.Hormigon), Lados.Todos & ~Lados.Atras); float bw = Math.Min(3f, l * 0.6f) * 0.5f; Baranda(D, new V3(-bw, piso + 0.17f, 1.05f), new V3(bw, piso + 0.17f, 1.05f), 0.95f, 0.16f, Pinta.De(Fierro)); Baranda(D, new V3(-bw, piso + 0.17f, 0.05f), new V3(-bw, piso + 0.17f, 1.05f), 0.95f, 0.2f, Pinta.De(Fierro)); Baranda(D, new V3(bw, piso + 0.17f, 0.05f), new V3(bw, piso + 0.17f, 1.05f), 0.95f, 0.2f, Pinta.De(Fierro)); }
            }
            Fin();
        }
        void Jardinera(float x, float y) { D.Caja(x, y, 0.16f, 1.0f, 0.22f, 0.26f, Pinta.De(MaderaP, Capas.Madera), Lados.Todos & ~Lados.Atras); D.Caja(x, y + 0.2f, 0.16f, 0.92f, 0.16f, 0.22f, Pinta.De(Tinta.H(0x5a8a48), Capas.Hoja), Lados.Todos & ~Lados.Atras); for (int i = 0; i < 4; i++) D.Caja(x - 0.36f + i * 0.24f, y + 0.33f, 0.2f, 0.09f, 0.09f, 0.09f, Pinta.De(i % 2 == 0 ? Rojo : Amarillo), Lados.SinPiso); }

        void Deptos(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = o.Alto; uint col = Tinta.Vario(o.Color, Az, 0.05f), col2 = Tinta.Mezcla(col, Az.Prob(0.5f) ? Tinta.H(0x7d5a48) : Tinta.H(0x59636b), 0.55f); Pinta muro = Pinta.De(col, Az.Prob(0.35f) ? Capas.Ladrillo : Capas.Estuco), otro = Pinta.De(col2, Capas.Hormigon), marco = Pinta.De(Tinta.H(0x3a4048)), losa = Pinta.De(Tinta.H(0xd2cec5), Capas.Hormigon);
            float piso = (h - 1.2f) / o.Pisos; Muros(w, d, 0, h, muro); TechoPlano(w, d, h, 0.8f, muro, Pinta.De(o.ColorTecho, Capas.Hormigon), otro); bool balcones = Az.Prob(0.75f);
            for (int k = 0; k < 4; k++)
            {
                if (Tapada(k, w, d)) continue; float l = Cara(k, w, d); int nv = Math.Max(1, (int)((l - 1f) / 3.3f)); Tira(C, 0, 0, l, 0.55f, 0.08f, otro); for (int p = 1; p <= o.Pisos; p++) if (k == 0 || p == o.Pisos) Tira(C, 0, p * piso + 0.02f, l + 0.12f, 0.16f, 0.10f, losa); int ent = k == 0 ? nv / 2 : -1;
                for (int p = 0; p < o.Pisos; p++) for (int i = 0; i < nv; i++)
                    {
                        float x = -l * 0.5f + (i + 0.5f) * l / nv, y = p * piso; if (p == 0 && i == ent) { C.Panel(x, 0.05f, 0.03f, 2.2f, 2.5f, Pinta.De(Calida, Capas.Vidrio).Emite(0.5f, Zona, 0.1f)); Borde(D, x, 0.05f, 2.2f, 2.5f, 0.12f, 0.07f, marco); D.Panel(x, 0.05f, 0.06f, 0.08f, 2.5f, marco); C.Caja(x, 2.75f, 0.9f, 3.4f, 0.18f, 1.8f, losa, Lados.Todos & ~Lados.Atras); K.Focos.Add(new FocoC { Pos = C.M.P(new V3(x, 2.4f, 1.6f)), Color = Calida, Radio = 6f, Fuerza = 0.5f, Zona = Zona }); continue; }
                        bool bal = balcones && k % 2 == 0 && p > 0 && (i + (k == 0 ? 0 : 1)) % 2 == 0;
                        if (bal) { C.Panel(x, y + 0.20f, 0.03f, 2.1f, 2.05f, Luz(0.13f, 0.6f)); Borde(D, x, y + 0.20f, 2.1f, 2.05f, 0.08f, 0.055f, marco); D.Panel(x, y + 0.2f, 0.05f, 0.07f, 2.05f, marco); C.Caja(x, y + 0.02f, 0.65f, 2.9f, 0.16f, 1.3f, losa, Lados.Todos & ~Lados.Atras); C.Caja(x, y + 0.18f, 1.24f, 2.9f, 0.85f, 0.08f, Pinta.De(col2, Capas.Liso), Lados.Todos); D.Caja(x - 1.42f, y + 0.18f, 0.62f, 0.07f, 0.85f, 1.2f, Pinta.De(col2), Lados.Todos); D.Caja(x + 1.42f, y + 0.18f, 0.62f, 0.07f, 0.85f, 1.2f, Pinta.De(col2), Lados.Todos); if (Az.Prob(0.4f)) D.Bola(new V3(x + 0.9f, y + 1.0f, 0.8f), 0.38f, 0.42f, 0.38f, 6, 3, Pinta.De(Tinta.H(0x4f7a42), Capas.Hoja)); }
                        else Ventana(x, y + 0.95f, 1.55f, 1.3f, Luz(0.13f, 0.6f), marco, 1);
                    }
            }
            Fin(); C.Caja(-w * 0.12f, h - 0.8f, 0, 4.2f, 2.6f, 3.6f, otro); AireAcondicionado(w * 0.28f, h - 0.8f, d * 0.12f, 1.2f); AireAcondicionado(w * 0.28f, h - 0.8f, -d * 0.18f, 1.2f); if (o.Pisos >= 6) { D.Barra(new V3(-w * 0.12f, h + 1.8f, 0), new V3(-w * 0.12f, h + 6f, 0), 0.05f, 5, Pinta.De(Fierro)); C.Caja(-w * 0.12f, h + 6f, 0, 0.22f, 0.22f, 0.22f, Pinta.De(Rojo).Emite(1f, CanalTitila, 0.1f), Lados.Todos); }
        }

        void Galpon(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z, h = o.Alto; Pinta z = Pinta.De(Tinta.Mezcla(o.Color, Tinta.H(0x8b9298), 0.5f), Capas.Zinc), t = Pinta.De(Tinta.H(0x6d747a), Capas.Zinc); Muros(w, d, 0, h - 0.5f, z); TechoDosAguas(w, d, h - 0.5f, 0.9f, 0.25f, true, t, z, t.Por(0.8f)); float l = Cara(0, w, d);
            C.Panel(-l * 0.12f, 0, 0.03f, Math.Min(3f, l * 0.5f), 2.5f, Pinta.De(Tinta.H(0xa5aaae), Capas.Tabla, 2f)); Borde(D, -l * 0.12f, 0, Math.Min(3f, l * 0.5f), 2.5f, 0.1f, 0.06f, t); Ventana(l * 0.34f, 1.5f, 0.9f, 0.6f, Luz(0.1f), t, 0, false); C.Caja(-l * 0.12f, 2.75f, 0.14f, 0.3f, 0.14f, 0.26f, Pinta.De(Calida).Emite(0.9f, Zona, 0.1f), Lados.Todos & ~Lados.Atras); K.Focos.Add(new FocoC { Pos = C.M.P(new V3(-l * 0.12f, 2.6f, 1f)), Color = Calida, Radio = 6f, Fuerza = 0.5f, Zona = Zona }); Fin();
        }

        // ---------- casas con jardín ----------
        public void Casa(ObraP o)
        {
            float w = o.Tam.X, d = o.Tam.Z; int pisos = Math.Max(1, o.Pisos); float ht = Mate.Limitar(Math.Min(w, d) * 0.24f, 1.4f, 2.6f), h = Math.Max(2.7f * pisos, o.Alto - 1.5f); uint col = Tinta.Vario(o.Color, Az, 0.05f); bool madera = Az.Prob(0.3f), ladr = !madera && Az.Prob(0.3f); if (ladr) col = Tinta.Mezcla(col, Tinta.H(0xa4583f), 0.6f);
            Pinta muro = Pinta.De(col, ladr ? Capas.Ladrillo : madera ? Capas.Tabla : Capas.Estuco), marco = Pinta.De(Az.Prob(0.7f) ? Blanco : Tinta.H(0x4a3a30)), teja = Pinta.De(o.ColorTecho == 0 ? Tinta.H(0x8a5a48) : Tinta.Vario(o.ColorTecho, Az, 0.08f), Capas.Teja), zoc = Pinta.De(Tinta.H(0x8d8880), Capas.Roca, 3f);
            Muros(w, d, 0, h, muro); if (o.Techo == "dos_aguas") TechoDosAguas(w, d, h, ht * 1.15f, 0.6f, Az.Prob(0.6f), teja, muro, marco.Por(0.92f)); else TechoCuatroAguas(w, d, h, ht, 0.65f, teja, marco.Por(0.92f)); float piso = h / pisos;
            int cochera = w > 9.5f && Az.Prob(0.6f) ? (Az.Prob(0.5f) ? 1 : -1) : 0; float xp = cochera == 0 ? Az.Entre(-w * 0.2f, w * 0.2f) : -cochera * w * 0.08f;
            for (int k = 0; k < 4; k++)
            {
                float l = Cara(k, w, d); Tira(C, 0, 0, l, 0.5f, 0.06f, zoc); int nv = Math.Max(1, (int)((l - 0.8f) / 3f));
                if (k == 0)
                {
                    Puerta(xp, 1.1f, 2.2f, Pinta.De(Marcos[Az.Entre(0, Marcos.Length)], Capas.Madera), marco); Porche(xp, marco, teja, !o.Id.StartsWith(Poblado.Marca, StringComparison.Ordinal)); if (cochera != 0) { float xc = cochera * (l * 0.5f - 1.9f); C.Panel(xc, 0, 0.04f, 2.9f, 2.3f, Pinta.De(Tinta.Mezcla(Blanco, col, 0.2f), Capas.Tabla, 1.5f)); Borde(D, xc, 0, 2.9f, 2.3f, 0.12f, 0.07f, marco); }
                    for (int p = 0; p < pisos; p++) for (int i = 0; i < nv; i++) { float x = -l * 0.5f + (i + 0.5f) * l / nv; if (p == 0 && (Math.Abs(x - xp) < 1.7f || cochera != 0 && Math.Abs(x - cochera * (l * 0.5f - 1.9f)) < 2.3f)) continue; Ventana(x, p * piso + 0.9f, 1.5f, 1.25f, Luz(0.16f), marco, 2); if (madera && Az.Prob(0.7f)) Postigos(x, p * piso + 0.9f, 1.5f, 1.25f, Pinta.De(Marcos[0])); }
                }
                else for (int p = 0; p < pisos; p++) for (int i = 0; i < nv; i++) { if (Az.Prob(0.25f)) continue; float x = -l * 0.5f + (i + 0.5f) * l / nv; if (k == 2 && p == 0 && i == 0) { C.Panel(x, 0.1f, 0.03f, 2f, 2.1f, Luz(0.12f)); Borde(D, x, 0.1f, 2f, 2.1f, 0.08f, 0.055f, marco); D.Panel(x, 0.1f, 0.05f, 0.07f, 2.1f, marco); continue; } Ventana(x, p * piso + 0.95f, 1.2f, 1.15f, Luz(0.12f), marco, 1); }
            }
            Fin(); if (Az.Prob(0.6f)) { float cx = w * 0.28f * (Az.Prob(0.5f) ? 1 : -1); C.Caja(cx, h * 0.6f, -d * 0.18f, 0.8f, h * 0.4f + ht + 0.5f, 0.8f, Pinta.De(Tinta.H(0x8a5a4a), Capas.Ladrillo)); C.Caja(cx, h + ht + 0.5f, -d * 0.18f, 1.0f, 0.14f, 1.0f, zoc, Lados.Todos); }
            if (o.ConLote) Jardin(o, xp, cochera);
        }
        void Postigos(float x, float y, float w, float h, Pinta q) { D.Panel(x - w * 0.5f - 0.36f, y - 0.05f, 0.05f, 0.42f, h + 0.1f, Pinta.De(q.C, Capas.Tabla, 2f)); D.Panel(x + w * 0.5f + 0.36f, y - 0.05f, 0.05f, 0.42f, h + 0.1f, Pinta.De(q.C, Capas.Tabla, 2f)); }
        /// <summary>Alero sobre la puerta. Sin pilares (las casas de Poblado) queda colgado con dos escuadras: los pilares no chocan y se atravesarían.</summary>
        void Porche(float x, Pinta marco, Pinta teja, bool pilares = true)
        {
            float w = 2.8f, s = 1.7f; if (pilares) { Palo(C, new V3(x - w * 0.5f + 0.1f, 0.1f, s), 2.35f, 0.15f, marco); Palo(C, new V3(x + w * 0.5f - 0.1f, 0.1f, s), 2.35f, 0.15f, marco); } else for (int i = -1; i <= 1; i += 2) D.Viga(new V3(x + i * (w * 0.5f - 0.15f), 1.95f, 0.05f), new V3(x + i * (w * 0.5f - 0.15f), 2.42f, s - 0.2f), 0.08f, 0.08f, marco); C.Caja(x, 0, s * 0.5f + 0.1f, w, 0.12f, s + 0.2f, Pinta.De(Tinta.H(0xa39c90), Capas.Baldosa)); V3 a = new V3(x + w * 0.5f + 0.15f, 2.42f, s + 0.25f), b = new V3(x + w * 0.5f + 0.15f, 2.95f, 0), c = new V3(x - w * 0.5f - 0.15f, 2.95f, 0), d = new V3(x - w * 0.5f - 0.15f, 2.42f, s + 0.25f); V3 u = new V3(0, 0.10f, 0); C.Cara(a + u, b + u, c + u, d + u, teja); C.Cara(d, c, b, a, marco.Por(0.7f)); C.Cara(a, a + u, d + u, d, marco); C.Cara(b, b + u, a + u, a, marco); C.Cara(d, d + u, c + u, c, marco);
            D.Caja(x, 2.55f, 0.6f, 0.2f, 0.24f, 0.2f, Pinta.De(Calida).Emite(0.95f, Zona, 0.1f), Lados.Todos); K.Focos.Add(new FocoC { Pos = C.M.P(new V3(x, 2.3f, 1.4f)), Color = Calida, Radio = 6.5f, Fuerza = 0.55f, Zona = Zona });
        }
        /// <summary>Camino de la puerta al portón, entrada de auto y un par de detalles.</summary>
        void Jardin(ObraP o, float xp, int cochera)
        {
            Marco lote = new Marco(o.LotePos.Con(0), o.LoteRot); V2 frente = lote.P2(0, o.LoteTam.Z * 0.5f), dl = frente - Base.O.XZ; float zf = V2.Punto(dl, new V2(Base.S, Base.C)), xf = V2.Punto(dl, new V2(Base.C, -Base.S)); float z0 = o.Tam.Z * 0.5f; Pinta c = Pinta.De(Tinta.H(0xb3aca0), Capas.Baldosa); float y = Cotas.Tierra + 0.025f;
            if (zf - z0 < 1f) return; Malla m = Celda[Nivel.Suelo]; Marco g = m.M; m.M = Base; float zm = z0 + (zf - z0) * 0.55f; Losa(m, xp, z0, xp, zm, 1.3f, y, c); Losa(m, xp, zm, xf, zf, 1.3f, y, c); if (cochera != 0) { float xc = cochera * (o.Tam.X * 0.5f - 1.9f); Losa(m, xc, z0, xc, zm, 2.8f, y + 0.004f, c); Losa(m, xc, zm, xf, zf, 2.8f, y + 0.004f, c); } m.M = g;
            if (Az.Prob(0.3f)) { D.Cilindro(xp + 2.4f, 0.05f, zm, 0.45f, 0.38f, 0.5f, 8, Pinta.De(Tinta.H(0xb0603f)), false); D.Bola(new V3(xp + 2.4f, 0.85f, zm), 0.5f, 0.5f, 0.5f, 7, 4, Pinta.De(Tinta.H(0x5b8a45), Capas.Hoja), -1f, Az, 0.12f); }
            if (Az.Prob(0.22f) && !o.Id.StartsWith(Poblado.Marca, StringComparison.Ordinal)) { float px = -xp * 0.6f, pz = -o.Tam.Z * 0.5f - 3.2f; D.Caja(px, 0.04f, pz, 2.2f, 0.5f, 0.9f, Pinta.De(MaderaP, Capas.Madera)); }
        }
        static void Losa(Malla m, float x0, float z0, float x1, float z1, float an, float y, Pinta q) { if (an <= 0f || z1 <= z0) return; float a = an * 0.5f; m.Cara(new V3(x0 - a, y, z0), new V3(x1 - a, y, z1), new V3(x1 + a, y, z1), new V3(x0 + a, y, z0), q); }
    }
}
