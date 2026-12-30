using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Casas de los amigos: la casa, el buzón con su nombre, la reja que se abre y un detalle propio de cada uno.</summary>
    public sealed partial class Taller
    {
        public void CasaDeAmigo(ObraP o)
        {
            En(o.Pos, o.Rot); if (o.Forma == "torre") { o.Pisos = Math.Max(3, (int)((o.Alto - 1.2f) / 3.1f)); Deptos(o); } else { if (o.ColorTecho == Tinta.H(0x7a8288)) o.ColorTecho = Tejas[Math.Abs(o.Indice) % Tejas.Length]; Casa(o); } Fin();
            float rum = o.ConLote ? o.LoteRot : o.Rot; En(o.Reja, rum); string nom = o.Apodo.ToUpperInvariant(); uint pil = o.Forma == "casa" ? Tinta.H(0xd9cfbb) : Tinta.H(0xa9a297);
            // hojas de la reja, con el gozne en cada pilar; quedan cerradas en giro 0
            RejaC r = new RejaC { Casa = o.Indice, Pos = Base.P(new V3(0, 0, -0.15f)), Rumbo = rum, Hoja = 1.60f }; Hoja(r.Der, 1f, r.Hoja); Hoja(r.Izq, -1f, r.Hoja); K.Rejas.Add(r);
            // arco con el nombre, luces y citófono
            Pinta f = Pinta.De(Fierro), ma = Pinta.De(MaderaP, Capas.Madera); for (int s = -1; s <= 1; s += 2) { C.Caja(s * 1.86f, 0, -0.15f, 0.44f, 2.75f, 0.44f, Pinta.De(pil, Capas.Estuco), Lados.SinPiso); C.Caja(s * 1.86f, 2.75f, -0.15f, 0.58f, 0.12f, 0.58f, Pinta.De(Tinta.Por(pil, 0.8f)), Lados.Todos); C.Caja(s * 1.86f, 2.87f, -0.15f, 0.26f, 0.36f, 0.26f, Prende(Calida), Lados.Todos); D.Cilindro(s * 1.86f, 3.23f, -0.15f, 0.24f, 0.03f, 0.14f, 4, f, false); Foco(s * 1.86f, 2.9f, 0.7f, Calida, 8.5f, 0.75f); }
            D.Caja(1.86f, 1.25f, 0.10f, 0.20f, 0.32f, 0.08f, Pinta.De(Metal)); D.Panel(1.86f, 1.42f, 0.145f, 0.08f, 0.08f, Prende(VerdeN, 0.6f));
            // buzón con el apodo, en la vereda
            Marco g = Base; Fija(g.Hijo(2.85f, 0, 0.42f, 0)); Palo(C, new V3(0, 0, 0), 1.05f, 0.10f, ma); C.Caja(0, 1.05f, 0, 0.92f, 0.34f, 0.42f, Pinta.De(Tinta.H(0xc2463e)), Lados.Todos); C.Barra(new V3(-0.46f, 1.39f, 0), new V3(0.46f, 1.39f, 0), 0.21f, 10, Pinta.De(Tinta.H(0xb03c35)), true); D.Caja(-0.52f, 1.30f, 0.08f, 0.04f, 0.34f, 0.06f, Pinta.De(Amarillo), Lados.Todos); C.Panel(0, 1.09f, 0.215f, 0.84f, 0.27f, Prende(Tinta.H(0xf4ecd8), 0.12f)); Letras.Texto(C, nom, 0, 1.15f, 0.222f, 0.16f, 0.19f, Pinta.De(Tinta.H(0x3a2a22)), 0, 0, 0.76f); Fija(g);
            // cartel de la casa sobre la reja
            C.Caja(0, 2.95f, -0.15f, 3.3f, 0.07f, 0.07f, f, Lados.Todos); Fija(g.Hijo(0, 0, -0.10f, 0)); C.Caja(0, 3.02f, 0, 2.3f, 0.62f, 0.08f, ma, Lados.Todos); Letras.Texto(C, nom, 0, 3.17f, 0.05f, 0.33f, 0.18f, Prende(Tinta.H(0xffe7b0), 0.7f), 0, 0, 2.0f); Fija(g); Detalles(o); Fin();
        }
        static readonly uint[] Tejas = { Tinta.H(0x8a5a48), Tinta.H(0x5f676d), Tinta.H(0x9a6a52), Tinta.H(0x4f5b55), Tinta.H(0x74594f) };
        /// <summary>Hoja de reja de w metros que nace en el gozne (x = 0) y crece hacia el centro.</summary>
        void Hoja(Malla m, float s, float w)
        {
            Pinta f = Pinta.De(Tinta.H(0x2a3038)), oro = Pinta.De(Tinta.H(0xc79a4a)); float a = 2.15f; m.M = Marco.Mundo; float d = -s; m.Caja(d * 0.04f, 0.06f, 0, 0.09f, a, 0.09f, f, Lados.Todos); m.Caja(d * (w - 0.05f), 0.06f, 0, 0.09f, a, 0.09f, f, Lados.Todos); for (int i = 0; i < 3; i++) m.Caja(d * w * 0.5f, i == 0 ? 0.12f : i == 1 ? 0.95f : 1.95f, 0, w - 0.1f, 0.08f, 0.06f, f, Lados.Todos); m.Caja(d * w * 0.5f, 0.20f, 0, w - 0.14f, 0.70f, 0.03f, f.Por(1.25f), Lados.Todos); int n = 9; for (int i = 1; i < n; i++) { float x = d * w * i / n; m.Caja(x, 0.95f, 0, 0.035f, 1.0f + 0.30f * Mate.Sen(i * Mate.PI / n), 0.035f, f, Lados.Todos); m.Cilindro(x, 1.95f + 0.30f * Mate.Sen(i * Mate.PI / n), 0, 0.045f, 0f, 0.13f, 4, oro, false); }
            for (int k = 0; k < 2; k++) { V3 c = new V3(d * (w - 0.18f), 1.20f, k == 0 ? 0.05f : -0.05f); m.Caja(c.X, c.Y, c.Z, 0.16f, 0.26f, 0.05f, oro, Lados.Todos); }
        }
        /// <summary>Una seña de cada dueño, siempre dentro del lote.</summary>
        void Detalles(ObraP o)
        {
            float zp = -3.2f; switch (o.Apodo.ToLowerInvariant()) // marco = reja, Z hacia la calle: el jardín queda en z negativo
            {
                case "lillo": for (int i = 0; i < 7; i++) for (int k = 0; k < 2; k++) D.Caja(3.2f + i * 0.42f + k * 0.14f, 0.02f, zp - 0.8f, 0.10f, 0.11f, 0.28f, Pinta.De(i % 3 == 0 ? Rojo : i % 3 == 1 ? Blanco : Tinta.H(0x3b6fa0))); Cartel(4.4f, zp, "NO TOCAR EL TIMBRE, LLAMAR"); break;
                case "pepo": D.Cilindro(-4f, 0, zp, 0.35f, 0.28f, 0.45f, 7, Pinta.De(Tinta.H(0xb0603f))); Cartel(4.2f, zp, "SILENCIO, POR FAVOR"); break;
                case "abdo": Cartel(4.2f, zp, "ASABDO"); C.Caja(-5.2f, 0, zp - 0.6f, 1.6f, 0.9f, 0.7f, Pinta.De(Tinta.H(0x8a5a4a), Capas.Ladrillo)); C.Caja(-5.2f, 0.9f, zp - 0.6f, 0.6f, 1.1f, 0.5f, Pinta.De(Tinta.H(0x8a5a4a), Capas.Ladrillo)); C.Caja(-5.2f, 0.62f, zp - 0.24f, 0.9f, 0.22f, 0.03f, Prende(Tinta.H(0xff7a30), 0.8f, CanalFuego), Lados.Todos); break;
                case "ian": Cartel(4.2f, zp, "ESTA NO ES LA DIRECCIÓN"); break;
                case "tala": Cartel(4.2f, zp, "UBER: 4 MINUTOS"); break;
                case "pablo": C.Caja(-5f, 0.72f, zp - 0.8f, 2.6f, 0.06f, 1.4f, Pinta.De(Tinta.H(0x2f6f5a)), Lados.Todos); D.Caja(-5f, 0.78f, zp - 0.8f, 0.03f, 0.15f, 1.5f, Pinta.De(Blanco), Lados.Todos); for (int i = 0; i < 4; i++) Palo(D, new V3(-5f + ((i & 1) * 2 - 1) * 1.1f, 0, zp - 0.8f + ((i >> 1) * 2 - 1) * 0.55f), 0.72f, 0.07f, Pinta.De(Fierro)); break;
                case "maluk": Cartel(4.2f, zp, "NO APOYARSE EN EL QUINCHO"); break;
                case "oriol": Cartel(4.2f, zp, "CUANDO VIVÍA ACÁ"); break;
                case "valde": Malla m = Celda[Nivel.Suelo]; m.M = Base; for (int i = -1; i <= 1; i += 2) m.Cara(new V3(i * 0.7f - 0.09f, 0.036f, -4.5f), new V3(i * 0.7f - 0.09f, 0.036f, -0.4f), new V3(i * 0.7f + 0.09f, 0.036f, -0.4f), new V3(i * 0.7f + 0.09f, 0.036f, -4.5f), Pinta.De(Tinta.H(0x2c2a2a))); m.M = Marco.Mundo; Cono(3.6f, zp); break;
                case "palacios": Cartel(4.2f, zp, "SIN PARRILLA HASTA NUEVO AVISO"); break;
                case "risv": Cartel(4.2f, zp, "WAITING ROOM"); for (int i = 0; i < 3; i++) { D.Caja(-3.4f - i * 0.7f, 0.42f, zp, 0.55f, 0.06f, 0.5f, Pinta.De(Tinta.H(0x3b6fa0)), Lados.Todos); D.Caja(-3.4f - i * 0.7f, 0.48f, zp - 0.24f, 0.55f, 0.5f, 0.06f, Pinta.De(Tinta.H(0x3b6fa0)), Lados.Todos); Palo(D, new V3(-3.4f - i * 0.7f, 0, zp), 0.42f, 0.08f, Pinta.De(Metal)); } break;
                case "tuto": Cartel(4.2f, zp, "DE ESO NO SE HABLA"); break;
            }
        }
        void Cartel(float x, float z, string t) { Pinta m = Pinta.De(MaderaP, Capas.Madera); Palo(D, new V3(x, 0, z), 1.5f, 0.10f, m); D.Caja(x, 0.95f, z + 0.07f, 1.5f, 0.72f, 0.05f, m, Lados.Todos); Marco g = C.M; Fija(g.Hijo(x, 0, z + 0.10f, 0)); int n = (t.Length > 13 ? 2 : 1) + (t.Length > 24 ? 1 : 0); Parrafo(D, t, 0, 1.24f + (n - 1) * 0.11f, 0, 0.125f, 1.35f, Pinta.De(Blanco)); Fija(g); }
    }
}
