using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>
    /// Tiendas abiertas a las 4 AM (las pone Poblado): la vitrina no tiene vidrio que tape, se ve el local por dentro prendido, con la mercadería de su rubro y monitos quietos de adorno.
    /// El cascarón prendido va en Cuerpo (se ve de lejos como un local con luz) y lo de adentro en Detalle (solo de cerca). Todo queda dentro de la caja que choca. Además: cajas de cartón y carteles de avenida.
    /// </summary>
    public sealed partial class Taller
    {
        struct Rubro { public uint Luz, Fondo, Letra, Muro, Piso; public string Chico; public Rubro(uint luz, uint fondo, uint letra, uint muro, uint piso, string chico) { Luz = luz; Fondo = fondo; Letra = letra; Muro = muro; Piso = piso; Chico = chico; } }
        static Rubro DeRubro(string r)
        {
            switch (r)
            {
                case "peluqueria": return new Rubro(Tinta.H(0xfff1d8), Tinta.H(0x23324a), Tinta.H(0xf4d27a), Tinta.H(0xe8e2d4), Tinta.H(0x2b2b2e), "SIN HORA");
                case "ferreteria": return new Rubro(Tinta.H(0xf4f7ff), Tinta.H(0xd8b23a), Tinta.H(0x23262b), Tinta.H(0xd9d6cc), Tinta.H(0x8f8a80), "24 HORAS");
                case "colchones": return new Rubro(Tinta.H(0xeaf2ff), Tinta.H(0x2f5f9a), Tinta.H(0xffffff), Tinta.H(0xdfe6ee), Tinta.H(0xb9b2a6), "LIQUIDACIÓN");
                case "optica": return new Rubro(Tinta.H(0xf2fbff), Tinta.H(0xf1efe8), Tinta.H(0x23324a), Tinta.H(0xeef1f2), Tinta.H(0xcfd3d4), "ABIERTO");
                case "sushi": return new Rubro(Tinta.H(0xffe2b0), Tinta.H(0x15171b), Tinta.H(0xe8473c), Tinta.H(0xd8c09a), Tinta.H(0x5a3e2c), "HAY ROLL");
                case "lavanderia": return new Rubro(Tinta.H(0xe6f6ff), Tinta.H(0x3b9ac6), Tinta.H(0xffffff), Tinta.H(0xd7eef7), Tinta.H(0xd2d6d8), "ABIERTO");
                case "cerrajeria": return new Rubro(Tinta.H(0xfff3d6), Tinta.H(0x2b2f36), Tinta.H(0xe8b93c), Tinta.H(0xcfc6b0), Tinta.H(0x6d6a64), "24 HORAS");
                case "relojeria": return new Rubro(Tinta.H(0xfff0d0), Tinta.H(0x4a2f22), Tinta.H(0xf0dba6), Tinta.H(0xe0d2b8), Tinta.H(0x5b4634), "SÍ, ABIERTO");
                case "floreria": return new Rubro(Tinta.H(0xfff6e6), Tinta.H(0x2f6f5a), Tinta.H(0xffe7f0), Tinta.H(0xeee6dc), Tinta.H(0x9a8a74), "PARA PEDIR PERDÓN");
                case "tatuajes": return new Rubro(Tinta.H(0xffd0e8), Tinta.H(0x15171b), Tinta.H(0xff5fa8), Tinta.H(0x3a3440), Tinta.H(0x2b2b2e), "SIN CITA");
                case "mascotas": return new Rubro(Tinta.H(0xf0fff4), Tinta.H(0x3d7f5a), Tinta.H(0xffffff), Tinta.H(0xe4efe6), Tinta.H(0xc9c4ba), "URGENCIAS");
                default: return new Rubro(Tinta.H(0xfff0cc), Tinta.H(0xc9493a), Tinta.H(0xfff0cf), Tinta.H(0xe9dfc6), Tinta.H(0xa39c90), "ABIERTO");
            }
        }
        static readonly uint[] Pelos = { Tinta.H(0xf2c7a8), Tinta.H(0xc98a5e), Tinta.H(0xf4efe6), Tinta.H(0x9a9aa6), Tinta.H(0xe8a0a8), Tinta.H(0x8a6248), Tinta.H(0xf0c060), Tinta.H(0xa8c4e0) };
        static readonly uint[] Ropas = { Tinta.H(0x3b6fa0), Tinta.H(0xb93a3f), Tinta.H(0x2f6f5a), Tinta.H(0x23262b), Tinta.H(0xe8b93c), Tinta.H(0x6d3f4a), Tinta.H(0xd9d6cc) };

        public void Tienda(ObraP o)
        {
            string ru = Poblado.Rubro(o.Tipo); Rubro r = DeRubro(ru); float w = o.Tam.X, d = o.Tam.Z, h = o.Alto; int pisos = Math.Max(1, o.Pisos);
            uint col = Tinta.Vario(o.Color, Az, 0.06f), tri = Marcos[Az.Entre(0, Marcos.Length)]; if (Math.Abs(Tinta.Luma(tri) - Tinta.Luma(col)) < 0.16f) tri = Tinta.Luma(col) > 0.5f ? Marcos[0] : Marcos[1];
            Pinta muro = Pinta.De(col, CapaMuro(col, Az)), marco = Pinta.De(tri), techo = Pinta.De(o.ColorTecho == 0 ? Tinta.H(0x9aa0a3) : o.ColorTecho, Capas.Hormigon);
            float alto1 = pisos == 1 ? Math.Min(h - 0.8f, 3.8f) : 3.8f, yv = alto1 - 0.95f, yc = yv + 0.25f, p = Mate.Limitar(d - 1.2f, 2.4f, 5.6f), piso0 = 0.15f;
            C.Caja(0, 0, 0, w, h, d, muro, Lados.Atras | Lados.Izq | Lados.Der); TechoPlano(w, d, h, 0.8f, muro, techo, marco);
            for (int k = 1; k < 4; k++)
            {
                if (Tapada(k, w, d)) continue; float l = Cara(k, w, d); Tira(C, 0, 0, l, 0.6f, 0.06f, marco.Por(0.8f)); int nv = Math.Max(1, (int)((l - 1.2f) / 2.8f)); float pp = pisos > 1 ? (h - alto1 - 1.1f) / (pisos - 1) : 3f;
                for (int q = 1; q < pisos; q++) for (int i = 0; i < nv; i++) { if (Az.Prob(0.3f)) continue; Ventana(-l * 0.5f + (i + 0.5f) * l / nv, alto1 + 0.35f + (q - 1) * pp + 0.7f, 1.15f, Math.Min(1.4f, pp - 1.1f), Luz(0.14f), marco, 1); }
                if (k == 2) { Puerta(l * 0.25f, 1.0f, 2.2f, Pinta.De(Tinta.H(0x565b62)), marco, false); Trastienda(l); }
            }
            // frente: muro sobre la vitrina, pilares, letrero y, más arriba, los otros pisos
            float lf = Cara(0, w, d), a = lf * 0.5f - 0.45f; C.Panel(0, yv, 0, lf, h - yv, muro); for (int s = -1; s <= 1; s += 2) C.Caja(s * (lf * 0.5f - 0.225f), 0, -0.12f, 0.45f, yv, 0.36f, muro.Por(0.92f), Lados.Frente | Lados.Izq | Lados.Der);
            Tira(C, 0, yv - 0.02f, lf + 0.1f, 0.14f, 0.12f, marco); if (pisos > 1) { float pp = (h - alto1 - 1.1f) / (pisos - 1); int nv = Math.Max(1, (int)((lf - 1.2f) / 2.7f)); Tira(C, 0, alto1 + 0.1f, lf, 0.25f, 0.12f, marco); for (int q = 1; q < pisos; q++) for (int i = 0; i < nv; i++) Ventana(-lf * 0.5f + (i + 0.5f) * lf / nv, alto1 + 0.35f + (q - 1) * pp + 0.7f, 1.25f, Math.Min(1.5f, pp - 1.1f), Luz(0.2f), marco, 2); }
            Letrero(Poblado.Nombre(o.Tipo), 0, yv + 0.16f, Math.Min(lf * 0.92f, 9.5f), 0.66f, r.Fondo, r.Letra, true);
            // el local por dentro, prendido: piso, cielo, fondo y costados
            Pinta luzMuro = Pinta.De(r.Muro).Emite(0.42f, Zona, 0.1f), luzPiso = Pinta.De(r.Piso, Capas.Baldosa).Emite(0.22f, Zona, 0.1f), cielo = Pinta.De(Tinta.Mezcla(r.Luz, Blanco, 0.5f)).Emite(0.38f, Zona, 0.1f);
            C.Piso(-a, -p, a, 0f, piso0, luzPiso); C.Cara(new V3(-a, yc, 0f), new V3(-a, yc, -p), new V3(a, yc, -p), new V3(a, yc, 0f), cielo); C.Panel(0, piso0, -p, a * 2f, yc - piso0, luzMuro);
            C.Cara(new V3(-a, piso0, -p), new V3(-a, yc, -p), new V3(-a, yc, -0.3f), new V3(-a, piso0, -0.3f), luzMuro.Por(0.9f)); C.Cara(new V3(a, piso0, -0.3f), new V3(a, yc, -0.3f), new V3(a, yc, -p), new V3(a, piso0, -p), luzMuro.Por(0.9f));
            for (int i = 0; i < 2; i++) D.Caja((i - 0.5f) * a, yc - 0.06f, -p * 0.5f, Math.Min(1.6f, a * 0.8f), 0.06f, 0.28f, Pinta.De(Blanco).Emite(1f, Zona, 0.08f), Lados.Todos);
            // zócalo, puerta y palillos: el vidrio no tapa, se ve todo
            float xp = Poblado.Puerta(o.Pos) * Math.Max(0f, a - 1.1f), pw = 1.2f; Pinta zoc = Pinta.De(Tinta.Por(tri, 0.86f), Capas.Madera);
            if (xp - pw * 0.5f > -a + 0.2f) C.Caja((-a + xp - pw * 0.5f) * 0.5f, 0, -0.04f, xp - pw * 0.5f + a, 0.55f, 0.12f, zoc, Lados.Frente | Lados.Arriba | Lados.Atras);
            if (xp + pw * 0.5f < a - 0.2f) C.Caja((a + xp + pw * 0.5f) * 0.5f, 0, -0.04f, a - xp - pw * 0.5f, 0.55f, 0.12f, zoc, Lados.Frente | Lados.Arriba | Lados.Atras);
            C.Caja(xp, 0, -0.2f, pw + 0.2f, piso0, 0.5f, Pinta.De(Tinta.H(0xa9a49b), Capas.Hormigon)); int nm = Math.Max(1, (int)(a * 2f / 1.7f)); for (int i = 1; i < nm; i++) { float x = -a + a * 2f * i / nm; if (Math.Abs(x - xp) > pw * 0.5f + 0.1f) D.Caja(x, 0.55f, -0.03f, 0.07f, yv - 0.6f, 0.07f, marco, Lados.Muros); }
            for (int s = -1; s <= 1; s += 2) D.Caja(xp + s * pw * 0.5f, piso0, -0.03f, 0.08f, 2.3f, 0.08f, marco, Lados.Muros); D.Caja(xp, 2.3f + piso0, -0.03f, pw, 0.08f, 0.08f, marco, Lados.Todos);
            if (r.Chico != null) Neon(r.Chico, -xp * 0.55f, 1.55f, 0.2f, ru == "mascotas" || ru == "floreria" ? Tinta.H(0x5bff9a) : Tinta.H(0xff4a5a), Math.Min(2.2f, a * 0.9f), -1, -0.18f, 0f, 0.9f, 0.08f);
            if (o.Toldo != 0u && ru != "optica" && ru != "cerrajeria" && Az.Prob(0.55f) && !K.HayParadero(C.M.P2(0, 1.6f), lf * 0.5f + 2.5f)) Toldo(0, yv - 0.04f, lf - 0.7f, 1.2f, 0.45f, o.Toldo, Blanco);
            K.Focos.Add(new FocoC { Pos = C.M.P(new V3(0, 2.2f, 1.7f)), Color = r.Luz, Radio = 9.5f, Fuerza = 0.75f, Zona = Zona });
            Adentro(ru, a, p, piso0, yc, xp, lf);
            Fin();
        }

        /// <summary>Lo de adentro según el rubro. Marco = frente del local, z negativo hacia el fondo (que está en -p).</summary>
        void Adentro(string ru, float a, float p, float y, float yc, float xp, float lf)
        {
            float zf = -p + 0.32f; uint pelo = Pelos[Az.Entre(0, Pelos.Length)]; Pinta osc = Pinta.De(Tinta.H(0x3a2a22), Capas.Madera), metal = Pinta.De(Metal);
            switch (ru)
            {
                case "peluqueria":
                    for (int i = -1; i <= 1; i += 2)
                    {
                        float x = i * a * 0.45f; D.Panel(x, y + 1.0f, -p + 0.02f, 1.0f, 1.2f, Pinta.De(Tinta.H(0xbfe3f0), Capas.Vidrio).Emite(0.5f, Zona, 0.1f)); Borde(D, x, y + 1.0f, 1.0f, 1.2f, 0.07f, -p + 0.04f, Pinta.De(Fierro)); D.Caja(x, y + 0.88f, -p + 0.2f, 1.1f, 0.08f, 0.38f, Pinta.De(Blanco));
                        Silla(x, y, -p + 1.15f, Mate.PI, Pinta.De(Tinta.H(0x8f2a2a))); if (i < 0) Monito(x, y + 0.42f, -p + 1.15f, Mate.PI, 1, pelo, Ropas[Az.Entre(0, Ropas.Length)]);
                    }
                    Monito(-a * 0.45f + 0.75f, y, -p + 1.75f, Mate.PI * 0.8f, 0, Pelos[Az.Entre(0, Pelos.Length)], Tinta.H(0xf1efe8)); Banca(-xp * 0.5f, y, -0.85f, 1.6f); Monito(-xp * 0.5f - 0.35f, y + 0.42f, -0.85f, 0f, 1, Pelos[Az.Entre(0, Pelos.Length)], Ropas[Az.Entre(0, Ropas.Length)]);
                    for (int k = 0; k < 6; k++) D.Cilindro(-lf * 0.5f + 0.22f, 1.25f + k * 0.18f, 0.22f, 0.09f, 0.09f, 0.18f, 7, Pinta.De(k % 3 == 0 ? Rojo : k % 3 == 1 ? Blanco : Tinta.H(0x3b6fa0)).Emite(0.35f, Zona, 0.1f), k == 5); // el poste de barbero
                    break;
                case "ferreteria":
                    Repisa(0, y, zf, a * 2f - 0.4f, Math.Min(2.4f, yc - y - 0.2f), 4, 0.5f); Mostrador(xp * 0.4f, y, -p * 0.45f, 2.2f, 0.6f, Pinta.De(Tinta.H(0xc94a2a), Capas.Tabla));
                    Monito(xp * 0.4f, y, -p * 0.45f - 0.7f, 0f, 0, pelo, Tinta.H(0xd84a2a));
                    for (int i = 0; i < 6; i++) { float x = -xp * 0.6f + (i % 3 - 1) * 0.34f, yy = y + (i < 3 ? 0f : 0.36f); if (i == 5) x = -xp * 0.6f; D.Cilindro(x, yy, -0.7f, 0.15f, 0.15f, 0.34f, 8, Pinta.De(Cosas[i % Cosas.Length]), true); }
                    for (int i = 0; i < 5; i++) D.Barra(new V3(-a + 0.05f, y + 1.2f + (i % 2) * 0.3f, -p + 0.5f + i * 0.45f), new V3(-a + 0.05f, y + 1.65f + (i % 2) * 0.3f, -p + 0.5f + i * 0.45f), 0.03f, 4, Pinta.De(i % 2 == 0 ? Fierro : Rojo));
                    break;
                case "colchones":
                    {
                        int n = Math.Max(1, Math.Min(3, (int)((a * 2f + 0.3f) / 1.85f))); float paso = a * 2f / n; Pinta tela = Pinta.De(Tinta.H(0xf4f6fa), Capas.Tabla, 0.6f), base1 = Pinta.De(Tinta.H(0x3f5f8a));
                        for (int i = 0; i < n; i++)
                        {
                            float x = -a + (i + 0.5f) * paso, zc = -p * 0.5f; D.Caja(x, y, zc, 1.45f, 0.26f, Math.Min(1.95f, p - 0.9f), base1, Lados.SinPiso); D.Caja(x, y + 0.26f, zc, 1.45f, 0.24f, Math.Min(1.95f, p - 0.9f), i == 1 ? tela.Con(Tinta.H(0xdfe9f7)) : tela, Lados.SinPiso);
                            D.Caja(x, y + 0.5f, zc - Math.Min(1.95f, p - 0.9f) * 0.5f + 0.25f, 1.1f, 0.12f, 0.36f, Pinta.De(Blanco), Lados.SinPiso); D.Panel(x + 0.55f, y + 0.6f, zc + 0.95f, 0.36f, 0.22f, Pinta.De(Amarillo).Emite(0.3f, Zona, 0.1f));
                            if (i == n / 2) { Monito(x, y + 0.5f, zc + 0.15f, Mate.PI * 0.5f, 2, pelo, Ropas[Az.Entre(0, Ropas.Length)]); Marco g = D.M; D.M = g.Hijo(x + 0.25f, y + 0.95f, zc - 0.45f, 0f); Letras.Texto(D, "Z", 0f, 0f, 0f, 0.16f, 0.16f, Pinta.De(Blanco).Emite(0.8f, Zona, 0.1f)); Letras.Texto(D, "Z", 0.22f, 0.22f, 0f, 0.22f, 0.16f, Pinta.De(Blanco).Emite(0.8f, Zona, 0.1f)); Letras.Texto(D, "Z", 0.5f, 0.5f, 0f, 0.3f, 0.16f, Pinta.De(Blanco).Emite(0.8f, Zona, 0.1f)); D.M = g; }
                        }
                        Monito(-xp * 0.7f, y, -0.9f, Mate.PI * 0.15f, 0, Pelos[Az.Entre(0, Pelos.Length)], Tinta.H(0x2f5f9a)); D.Panel(0, y + 1.85f, -p + 0.03f, Math.Min(3f, a * 1.4f), 0.5f, Pinta.De(Rojo).Emite(0.5f, Zona, 0.1f)); Letras.Texto(D, "DUERMA AQUÍ", 0, y + 1.98f, -p + 0.05f, 0.24f, 0.16f, Pinta.De(Blanco).Emite(0.8f, Zona, 0.1f), 0f, 0f, Math.Min(2.8f, a * 1.3f));
                        break;
                    }
                case "optica":
                    {
                        D.Panel(0, y + 0.9f, -p + 0.03f, 1.3f, 1.6f, Pinta.De(Blanco).Emite(0.6f, Zona, 0.1f)); string[] fila = { "E", "F P", "T O Z", "L P E D", "P E C F D" }; for (int i = 0; i < fila.Length; i++) { float t = 0.28f - i * 0.045f; Letras.Texto(D, fila[i], 0, y + 2.25f - i * 0.29f - t, -p + 0.05f, t, 0.18f, Pinta.De(Negro), 0f, 0f, 1.15f); }
                        for (int s = -1; s <= 1; s += 2) { float x = s * a * 0.62f; D.Caja(x, y + 0.85f, -p + 0.2f, Math.Min(1.5f, a * 0.55f), 0.05f, 0.3f, Pinta.De(Blanco)); D.Caja(x, y + 1.35f, -p + 0.2f, Math.Min(1.5f, a * 0.55f), 0.05f, 0.3f, Pinta.De(Blanco)); for (int i = 0; i < 3; i++) for (int k = 0; k < 2; k++) Lentes(D, x + (i - 1) * 0.38f, y + 0.95f + k * 0.5f, -p + 0.22f, 0.07f, i == 1 ? Rojo : Fierro); }
                        Silla(0, y, -p + 1.9f, Mate.PI, Pinta.De(Tinta.H(0x23324a))); Monito(0, y + 0.42f, -p + 1.9f, Mate.PI, 1, pelo, Ropas[Az.Entre(0, Ropas.Length)]); Monito(xp * 0.5f, y, -1.0f, -Mate.PI * 0.2f, 0, Pelos[Az.Entre(0, Pelos.Length)], Tinta.H(0xf1efe8));
                        Marco g = Bandera(lf); Lentes(D, 0.05f, 0, 0.0f, 0.3f, Tinta.H(0x23324a)); D.M = g; // lentes gigantes colgando de la fachada
                        break;
                    }
                case "sushi":
                    {
                        float zb = -p * 0.55f, bw = a * 2f - 0.6f; Mostrador(0, y, zb, bw, 0.6f, Pinta.De(Tinta.H(0x6b4a33), Capas.Madera)); for (int i = 0; i < (int)(bw / 0.55f); i++) { float x = -bw * 0.5f + 0.28f + i * 0.55f; D.Cilindro(x, y + 1.0f, zb + 0.05f, 0.13f, 0.13f, 0.03f, 8, Pinta.De(Blanco)); D.Caja(x, y + 1.03f, zb + 0.05f, 0.16f, 0.06f, 0.08f, Pinta.De(i % 2 == 0 ? Tinta.H(0xf08a4a) : Blanco)); }
                        float xc = Az.Entre(-a * 0.4f, a * 0.4f); Monito(xc, y, zb - 0.75f, 0f, 0, pelo, Blanco); D.Cilindro(xc, y + 1.36f, zb - 0.75f, 0.16f, 0.19f, 0.26f, 8, Pinta.De(Blanco).Emite(0.1f, Zona, 0.1f)); // el gorro del maestro for (int s = -1; s <= 1; s += 2) { float x = s * Math.Min(1f, a * 0.4f); D.Cilindro(x, y, zb + 0.75f, 0.05f, 0.05f, 0.72f, 5, metal, false); D.Cilindro(x, y + 0.72f, zb + 0.75f, 0.2f, 0.2f, 0.06f, 8, Pinta.De(Rojo)); }
                        Monito(-Math.Min(1f, a * 0.4f), y + 0.78f, zb + 0.75f, Mate.PI, 1, Pelos[Az.Entre(0, Pelos.Length)], Ropas[Az.Entre(0, Ropas.Length)]);
                        for (int i = -1; i <= 1; i++) { D.Barra(new V3(i * a * 0.6f, yc, -p * 0.3f), new V3(i * a * 0.6f, yc - 0.35f, -p * 0.3f), 0.01f, 3, Pinta.De(Fierro)); D.Bola(new V3(i * a * 0.6f, yc - 0.55f, -p * 0.3f), 0.18f, 0.24f, 0.18f, 7, 4, Pinta.De(Tinta.H(0xd8342c)).Emite(0.8f, Zona, 0.1f)); }
                        for (int i = 0; i < 3; i++) D.Panel(xp + (i - 1) * 0.4f, 1.9f, 0.04f, 0.36f, 0.55f, Pinta.De(Tinta.H(0x23324a))); // cortinita de la puerta
                        break;
                    }
                case "lavanderia":
                    {
                        int n = Math.Max(2, (int)((a * 2f - 0.4f) / 0.78f)); for (int i = 0; i < n; i++) for (int k = 0; k < 2; k++) { float x = -a + 0.3f + (i + 0.5f) * (a * 2f - 0.6f) / n, yy = y + k * 0.9f; D.Caja(x, yy, -p + 0.35f, 0.7f, 0.86f, 0.62f, Pinta.De(Tinta.H(0xf4f6f6))); D.Panel(x, yy + 0.22f, -p + 0.665f, 0.42f, 0.42f, Pinta.De(Tinta.H(0x3b6fa0), Capas.Vidrio).Emite(0.3f, Zona, 0.1f)); }
                        Banca(-xp * 0.4f, y, -1.1f, 1.8f); Monito(-xp * 0.4f + 0.4f, y + 0.42f, -1.1f, 0f, 1, pelo, Ropas[Az.Entre(0, Ropas.Length)]); D.Caja(-xp * 0.4f - 0.5f, y + 0.45f, -1.1f, 0.5f, 0.3f, 0.36f, Pinta.De(Tinta.H(0xe8b93c)));
                        break;
                    }
                case "cerrajeria":
                    {
                        D.Panel(0, y + 0.9f, -p + 0.03f, a * 1.6f, 1.4f, Pinta.De(Tinta.H(0x5b4634), Capas.Madera)); for (int i = 0; i < 9; i++) for (int k = 0; k < 4; k++) D.Caja(-a * 0.7f + i * a * 1.4f / 8f, y + 1.05f + k * 0.32f, -p + 0.06f, 0.06f, 0.16f, 0.03f, Pinta.De(Tinta.H(0xd2a948)), Lados.Todos);
                        Mostrador(0, y, -p * 0.5f, Math.Min(2.6f, a * 1.4f), 0.6f, Pinta.De(Tinta.H(0x2b2f36))); Monito(0.3f, y, -p * 0.5f - 0.7f, 0f, 0, pelo, Tinta.H(0x23262b)); D.Caja(-0.5f, y + 0.95f, -p * 0.5f, 0.5f, 0.35f, 0.4f, metal);
                        Marco g = Bandera(lf); Pinta oro = Pinta.De(Tinta.H(0xd2a948)).Emite(0.4f, Zona, 0.1f); for (int i = 0; i < 8; i++) D.Barra(new V3(-0.35f + 0.22f * Mate.Cos(i * Mate.PI / 4f), 0.22f * Mate.Sen(i * Mate.PI / 4f), 0), new V3(-0.35f + 0.22f * Mate.Cos((i + 1) * Mate.PI / 4f), 0.22f * Mate.Sen((i + 1) * Mate.PI / 4f), 0), 0.04f, 4, oro); D.Caja(0.15f, -0.05f, 0, 0.8f, 0.1f, 0.06f, oro); D.Caja(0.4f, -0.2f, 0, 0.08f, 0.16f, 0.06f, oro); D.Caja(0.25f, -0.17f, 0, 0.08f, 0.12f, 0.06f, oro); D.M = g;
                        break;
                    }
                case "relojeria":
                    {
                        for (int i = 0; i < 5; i++) for (int k = 0; k < 3; k++) { float x = -a * 0.75f + i * a * 1.5f / 4f, yy = y + 1.0f + k * 0.5f, rr = 0.17f + (i + k) % 2 * 0.04f; D.Panel(x, yy - rr, -p + 0.03f, rr * 2f, rr * 2f, Pinta.De(Tinta.H(0xf6f0e0)).Emite(0.3f, Zona, 0.1f)); Pinta m = Pinta.De(Negro); V3 c = new V3(x, yy, -p + 0.05f); D.Barra(c, c + new V3(Mate.Sen(2.155f) * rr * 0.55f, Mate.Cos(2.155f) * rr * 0.55f, 0), 0.012f, 3, m); D.Barra(c, c + new V3(Mate.Sen(0.733f) * rr * 0.85f, Mate.Cos(0.733f) * rr * 0.85f, 0), 0.008f, 3, m); } // todos marcan las 4:07
                        Mostrador(xp * 0.3f, y, -p * 0.45f, 1.8f, 0.55f, Pinta.De(Tinta.H(0x4a2f22), Capas.Madera)); Monito(xp * 0.3f, y, -p * 0.45f - 0.7f, 0f, 0, pelo, Tinta.H(0x6d3f4a));
                        break;
                    }
                case "floreria":
                    {
                        uint[] flor = { Rojo, Tinta.H(0xff8fb8), Amarillo, Blanco, Tinta.H(0xb06ad0), Tinta.H(0xff7a30) }; for (int i = 0; i < 7; i++) { float x = -a + 0.45f + i * (a * 2f - 0.9f) / 6f, z = i % 2 == 0 ? -0.75f : -p + 0.6f; D.Cilindro(x, y, z, 0.2f, 0.24f, 0.4f, 8, Pinta.De(Tinta.H(0x2f4a3a)), false); for (int k = 0; k < 4; k++) D.Bola(new V3(x + (k % 2 - 0.5f) * 0.18f, y + 0.55f + k * 0.07f, z + (k / 2 - 0.5f) * 0.16f), 0.12f, 0.1f, 0.12f, 6, 3, Pinta.De(flor[(i + k) % flor.Length]).Emite(0.15f, Zona, 0.1f)); }
                        Mostrador(0, y, -p * 0.5f, 1.6f, 0.55f, Pinta.De(Blanco)); Monito(0.2f, y, -p * 0.5f - 0.7f, 0f, 0, pelo, Tinta.H(0x2f6f5a)); Monito(-xp * 0.3f, y, -p * 0.5f + 0.9f, Mate.PI, 0, Pelos[Az.Entre(0, Pelos.Length)], Ropas[Az.Entre(0, Ropas.Length)]);
                        break;
                    }
                case "tatuajes":
                    {
                        for (int i = 0; i < 4; i++) D.Panel(-a * 0.7f + i * a * 1.4f / 3f, y + 1.3f + (i % 2) * 0.25f, -p + 0.03f, 0.55f, 0.7f, Pinta.De(Cosas[(i + 2) % Cosas.Length]).Emite(0.35f, Zona, 0.1f));
                        D.Caja(0, y, -p * 0.5f, 0.7f, 0.5f, 1.9f, Pinta.De(Negro)); Monito(0, y + 0.5f, -p * 0.5f, Mate.PI * 0.5f, 2, pelo, Ropas[Az.Entre(0, Ropas.Length)]); Silla(0.85f, y, -p * 0.5f, -Mate.PI * 0.5f, Pinta.De(Negro)); Monito(0.85f, y + 0.42f, -p * 0.5f, -Mate.PI * 0.5f, 1, Pelos[Az.Entre(0, Pelos.Length)], Tinta.H(0x23262b));
                        break;
                    }
                case "mascotas":
                    {
                        Mostrador(0, y, -p * 0.55f, Math.Min(2.4f, a * 1.3f), 0.55f, Pinta.De(Blanco)); Monito(0, y, -p * 0.55f - 0.7f, 0f, 0, pelo, Tinta.H(0x3d7f5a)); for (int i = 0; i < 2; i++) Quiltro(-xp * 0.4f + i * 0.9f, y, -1.0f - i * 0.4f, i * 1.3f + 0.4f, i == 0 ? Tinta.H(0xc98a5e) : Tinta.H(0x2b2b2e));
                        Repisa(0, y, zf, a * 1.4f, 1.5f, 3, 0.4f);
                        break;
                    }
                default:
                    Repisa(0, y, zf, a * 2f - 0.4f, Math.Min(2.2f, yc - y - 0.3f), 4, 0.45f); for (int s = -1; s <= 1; s += 2) Repisa(s * (a - 0.3f), y, -p * 0.5f, 0.5f, 1.4f, 3, 0.4f); Mostrador(xp * 0.4f, y, -0.9f, 1.4f, 0.55f, Pinta.De(Tinta.H(0xc9493a)));
                    Monito(xp * 0.4f + (xp > 0 ? 0.9f : -0.9f), y, -1.0f, xp > 0 ? -Mate.PI * 0.5f : Mate.PI * 0.5f, 0, pelo, Ropas[Az.Entre(0, Ropas.Length)]); Monito(0, y, -p * 0.5f, Mate.PI, 0, Pelos[Az.Entre(0, Pelos.Length)], Ropas[Az.Entre(0, Ropas.Length)]);
                    break;
            }
        }

        // ---------- piezas de adentro ----------
        /// <summary>Monito quieto de adorno, de bolas como los del juego: 0 de pie, 1 sentado (y = asiento), 2 acostado. Mira hacia giro en el marco actual.</summary>
        void Monito(float x, float y, float z, float giro, int pose, uint pelo, uint ropa)
        {
            Marco g = D.M; D.M = g.Hijo(x, y, z, giro); Pinta pe = Pinta.De(pelo).Emite(0.10f, Zona, 0.1f), ro = Pinta.De(ropa).Emite(0.06f, Zona, 0.1f), ca = Pinta.De(Tinta.Mezcla(pelo, Crema, 0.55f)).Emite(0.10f, Zona, 0.1f), ojo = Pinta.De(Negro);
            if (pose == 2)
            {
                D.Bola(new V3(-0.1f, 0.2f, 0), 0.5f, 0.2f, 0.28f, 7, 4, ro); D.Bola(new V3(0.58f, 0.24f, 0), 0.26f, 0.23f, 0.25f, 7, 4, pe); D.Bola(new V3(0.62f, 0.26f, 0.17f), 0.15f, 0.12f, 0.08f, 6, 3, ca);
                for (int s = -1; s <= 1; s += 2) { D.Caja(0.66f + s * 0.07f, 0.34f, 0.24f, 0.07f, 0.015f, 0.01f, ojo, Lados.Todos); D.Bola(new V3(0.55f, 0.32f, s * 0.24f), 0.08f, 0.08f, 0.06f, 5, 3, pe); D.Bola(new V3(-0.62f, 0.14f, s * 0.11f), 0.18f, 0.08f, 0.08f, 5, 3, pe); }
                D.M = g; return;
            }
            float b = pose == 1 ? -0.1f : 0.32f;
            if (pose == 1) for (int s = -1; s <= 1; s += 2) D.Bola(new V3(s * 0.12f, 0.06f, 0.2f), 0.08f, 0.07f, 0.2f, 5, 3, pe); else for (int s = -1; s <= 1; s += 2) D.Cilindro(s * 0.12f, 0f, 0f, 0.08f, 0.09f, 0.36f, 6, pe, false);
            D.Bola(new V3(0, b + 0.32f, 0), 0.3f, 0.34f, 0.26f, 7, 4, ro); D.Bola(new V3(0, b + 0.86f, 0.02f), 0.27f, 0.25f, 0.25f, 7, 4, pe); D.Bola(new V3(0, b + 0.82f, 0.2f), 0.16f, 0.12f, 0.08f, 6, 3, ca);
            for (int s = -1; s <= 1; s += 2) { D.Bola(new V3(s * 0.075f, b + 0.9f, 0.255f), 0.035f, 0.04f, 0.02f, 5, 3, ojo); D.Bola(new V3(s * 0.25f, b + 0.97f, 0f), 0.08f, 0.08f, 0.05f, 5, 3, pe); D.Bola(new V3(s * 0.32f, b + 0.36f, 0.03f), 0.08f, 0.2f, 0.08f, 5, 3, pe); }
            D.M = g;
        }
        /// <summary>Marco de un letrero colgado perpendicular a la fachada, a la derecha, con su brazo de fierro. Devuelve el marco de antes.</summary>
        Marco Bandera(float lf) { Marco g = D.M; D.M = g.Hijo(lf * 0.5f - 0.3f, 2.5f, 0.78f, -Mate.PI * 0.5f); Pinta f = Pinta.De(Fierro); D.Barra(new V3(-0.78f, 0.42f, 0), new V3(0.6f, 0.42f, 0), 0.03f, 4, f); D.Barra(new V3(-0.35f, 0.42f, 0), new V3(-0.35f, 0.25f, 0), 0.015f, 3, f); D.Barra(new V3(0.45f, 0.42f, 0), new V3(0.45f, 0.25f, 0), 0.015f, 3, f); return g; }
        void Quiltro(float x, float y, float z, float giro, uint c)
        {
            Marco g = D.M; D.M = g.Hijo(x, y, z, giro); Pinta q = Pinta.De(c).Emite(0.08f, Zona, 0.1f); D.Bola(new V3(0, 0.32f, 0), 0.16f, 0.15f, 0.3f, 6, 3, q); D.Bola(new V3(0, 0.46f, 0.32f), 0.13f, 0.12f, 0.14f, 6, 3, q); D.Bola(new V3(0, 0.42f, 0.45f), 0.06f, 0.05f, 0.06f, 5, 3, Pinta.De(Negro));
            for (int i = 0; i < 4; i++) D.Cilindro(((i & 1) * 2 - 1) * 0.09f, 0f, ((i >> 1) * 2 - 1) * 0.18f, 0.035f, 0.035f, 0.24f, 4, q, false); D.Barra(new V3(0, 0.36f, -0.28f), new V3(0, 0.55f, -0.42f), 0.03f, 4, q); D.M = g;
        }
        void Silla(float x, float y, float z, float giro, Pinta q)
        {
            Marco g = D.M; D.M = g.Hijo(x, y, z, giro); D.Cilindro(0, 0, 0, 0.22f, 0.06f, 0.3f, 7, Pinta.De(Metal), false); D.Caja(0, 0.3f, 0, 0.6f, 0.12f, 0.6f, q, Lados.Todos); D.Caja(0, 0.42f, -0.26f, 0.6f, 0.55f, 0.1f, q, Lados.Todos); D.M = g;
        }
        void Banca(float x, float y, float z, float w) { D.Caja(x, y, z, w, 0.42f, 0.45f, Pinta.De(Tinta.H(0x6b4a33), Capas.Madera), Lados.SinPiso); }
        void Mostrador(float x, float y, float z, float w, float f, Pinta q) { D.Caja(x, y, z, w, 0.95f, f, q, Lados.SinPiso); D.Caja(x, y + 0.95f, z, w + 0.08f, 0.05f, f + 0.08f, Pinta.De(Tinta.H(0xe4e2da)), Lados.Todos); }
        /// <summary>Estante contra el fondo con mercadería de colores. z = cara de adelante.</summary>
        void Repisa(float x, float y, float z, float w, float h, int niveles, float f)
        {
            Pinta m = Pinta.De(Tinta.H(0x8a6a48), Capas.Madera); D.Caja(x, y, z - f, w, h, 0.04f, m.Por(0.8f), Lados.Frente); for (int s = -1; s <= 1; s += 2) D.Caja(x + s * w * 0.5f, y, z - f * 0.5f, 0.05f, h, f, m, Lados.Muros);
            for (int k = 0; k < niveles; k++)
            {
                float yy = y + 0.1f + k * (h - 0.15f) / niveles; D.Caja(x, yy, z - f * 0.5f, w, 0.04f, f, m, Lados.Frente | Lados.Arriba); float u = 0f;
                while (u < w - 0.2f) { float an = Az.Entre(0.14f, 0.34f), al = Az.Entre(0.12f, (h - 0.15f) / niveles - 0.08f); if (u + an > w - 0.08f) break; if (!Az.Prob(0.12f)) D.Caja(x - w * 0.5f + u + an * 0.5f + 0.04f, yy + 0.04f, z - f * 0.5f + 0.04f, an - 0.03f, al, f * 0.7f, Pinta.De(Cosas[Az.Entre(0, Cosas.Length)]).Emite(0.1f, Zona, 0.1f), Lados.Frente | Lados.Arriba | Lados.Izq | Lados.Der); u += an; }
            }
        }
        /// <summary>Par de lentes: dos aros octogonales y el puente, en el plano XY del marco.</summary>
        static void Lentes(Malla m, float x, float y, float z, float r, uint c)
        {
            Pinta q = Pinta.De(c); for (int s = -1; s <= 1; s += 2) { float cx = x + s * r * 1.15f; for (int i = 0; i < 8; i++) { float a0 = i * Mate.PI / 4f, a1 = (i + 1) * Mate.PI / 4f; m.Barra(new V3(cx + r * Mate.Cos(a0), y + r * Mate.Sen(a0), z), new V3(cx + r * Mate.Cos(a1), y + r * Mate.Sen(a1), z), r * 0.12f, 3, q); } }
            m.Barra(new V3(x - r * 0.15f, y + r * 0.2f, z), new V3(x + r * 0.15f, y + r * 0.2f, z), r * 0.1f, 3, q);
        }

        // ---------- vereda y avenida ----------
        /// <summary>Cajas de cartón apiladas (mudanza o reparto). Caben en 1,1 x 0,8 y no pasan de 0,85: es lo que choca en MapaPueblo.</summary>
        void Cajas()
        {
            Pinta k = Pinta.De(Tinta.H(0xb58a58), Capas.Tabla, 0.5f), cinta = Pinta.De(Tinta.H(0xd8c49a)); float x0 = Az.Entre(-0.2f, -0.1f); D.Caja(x0, 0, 0, 0.55f, 0.42f, 0.5f, k); D.Panel(x0, 0.0f, 0.251f, 0.08f, 0.42f, cinta); D.Caja(x0 + 0.5f, 0, 0.05f, 0.48f, 0.36f, 0.42f, k.Por(0.92f));
            if (Az.Prob(0.7f)) { D.Caja(x0 + 0.05f, 0.42f, 0.02f, 0.45f, 0.38f, 0.4f, k.Por(1.06f)); D.Panel(x0 + 0.05f, 0.42f, 0.221f, 0.07f, 0.38f, cinta); } if (Az.Prob(0.4f)) D.Caja(x0 + 0.5f, 0.36f, 0.05f, 0.32f, 0.22f, 0.3f, k.Por(0.85f));
        }
        /// <summary>Cartel grande de avenida en dos postes, con el aviso prendido de noche.</summary>
        void CartelGrande(string t)
        {
            Pinta f = Pinta.De(Tinta.H(0x5b6168)), marco = Pinta.De(Tinta.H(0x2b3037)); for (int s = -1; s <= 1; s += 2) C.Cilindro(s * 2.2f, 0, 0, 0.16f, 0.14f, 5.6f, 7, f);
            C.Caja(0, 2.8f, 0, 6.2f, 2.6f, 0.2f, marco, Lados.Todos); C.Panel(0, 2.92f, 0.105f, 5.96f, 2.36f, Pinta.De(Tinta.H(0xf3ecd8)).Emite(0.32f, Zona, 0.12f));
            uint tinta = Cosas[Math.Abs(t.Length * 7 + t[0]) % Cosas.Length]; C.Panel(0, 2.92f, 0.108f, 5.96f, 0.42f, Pinta.De(tinta).Emite(0.45f, Zona, 0.12f)); string[] p = t.Split(':'); Parrafo(C, p[0].Trim(), 0, 4.75f, 0.112f, p.Length > 1 ? 0.4f : 0.46f, 5.5f, Pinta.De(Tinta.H(0x23262b)));
            if (p.Length > 1) Parrafo(C, p[1].Trim(), 0, 3.85f - (p[1].Length > 22 ? 0f : 0.15f), 0.112f, 0.28f, 5.4f, Pinta.De(Tinta.Por(tinta, 0.7f)));
            for (int s = -1; s <= 1; s += 2) { D.Viga(new V3(s * 1.6f, 5.4f, 0.1f), new V3(s * 1.6f, 5.6f, 0.7f), 0.05f, 0.05f, f); D.Caja(s * 1.6f, 5.45f, 0.75f, 0.5f, 0.12f, 0.25f, Pinta.De(Blanco).Emite(0.9f, Zona, 0.1f), Lados.Todos); }
            K.Focos.Add(new FocoC { Pos = C.M.P(new V3(0, 3.6f, 1.6f)), Color = Tinta.H(0xfff1d8), Radio = 6f, Fuerza = 0.4f, Zona = Zona });
        }
    }
}
