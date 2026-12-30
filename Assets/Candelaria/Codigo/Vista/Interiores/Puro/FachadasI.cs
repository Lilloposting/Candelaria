using System;
using System.Collections.Generic;

namespace Cande.Interiores
{
    /// <summary>Letrero de una parada. X a la derecha y Z hacia la calle, en metros desde la puerta (mirando el local desde la calle, X crece a la derecha).</summary>
    public struct LetreroA { public string Lamina; public float X, Y, Z, Ancho, Giro; public bool Poste; public uint Halo; }
    /// <summary>Luz de afuera. Alcance y Fuerza sirven tal cual para SistemaAtmosfera.AgregarLuz.</summary>
    public struct LuzA { public float X, Y, Z, Alcance, Fuerza; public uint Color; public bool Disco; }
    public struct HumoA { public float X, Y, Z, Ancho, Alto, Fuerza; public uint Color; }
    /// <summary>Alguien parado afuera: dónde, hacia dónde mira (0 = a la calle), en qué está y qué ficha le queda. La sala decide si lo pone.</summary>
    public struct GenteA { public float X, Z, Rumbo; public Estado Pose; public string Ficha, Hace; }

    /// <summary>
    /// Cómo se ve una parada desde la calle para que den ganas de entrar. Son puros datos: SistemaInteriores los dibuja solo (DibujarAfuera) y Ciudad, Atmósfera, Gente o Audio pueden leerlos y ponerlos a su manera.
    /// </summary>
    public sealed class FachadaI
    {
        /// <summary>Id de la misión (mcdo, copec, liquidos, farmacia, after, plaza).</summary>
        public string Id, Nombre;
        /// <summary>Se dice una vez al verla de lejos.</summary>
        public string Gancho;
        /// <summary>A cuántos metros se nota: letrero, sonido y olor.</summary>
        public float SeVe = 110f, SeOye = 45f, SeHuele = 25f; public string Sonido = "";
        public LetreroA[] Letreros = new LetreroA[0]; public LuzA[] Luces = new LuzA[0]; public HumoA[] Humos = new HumoA[0]; public GenteA[] Gente = new GenteA[0];
        /// <summary>De metros de la fachada al mundo.</summary>
        public static V2 AMundo(V2 puerta, float rumbo, float x, float z) { V2 f = Mate.Dir(rumbo); return puerta + f * z - f.Derecha * x; }
    }

    public static class FachadasI
    {
        static LetreroA L(string lam, float x, float y, float z, float ancho, uint halo, bool poste = true, float giro = 0f) { return new LetreroA { Lamina = lam, X = x, Y = y, Z = z, Ancho = ancho, Halo = halo, Poste = poste, Giro = giro }; }
        static LuzA Z(float x, float y, float z, uint c, float alcance, float fuerza, bool disco = false) { return new LuzA { X = x, Y = y, Z = z, Color = c, Alcance = alcance, Fuerza = fuerza, Disco = disco }; }
        static HumoA U(float x, float y, float z, float ancho, float alto, float fuerza, uint c) { return new HumoA { X = x, Y = y, Z = z, Ancho = ancho, Alto = alto, Fuerza = fuerza, Color = c }; }
        static GenteA G(float x, float z, float rumbo, string ficha, string hace, Estado pose = Estado.DePie) { return new GenteA { X = x, Z = z, Rumbo = rumbo, Ficha = ficha, Hace = hace, Pose = pose }; }
        const float PI = Mate.PI;
        public static readonly FachadaI[] Todas =
        {
            new FachadaI { Id = "mcdo", Nombre = "McDo", Gancho = "Huele a papas fritas desde aquí", Sonido = "comer", SeVe = 130f, SeOye = 30f, SeHuele = 40f,
                Letreros = new[] { L("bajon_neon", 3.9f, 2.5f, 1.1f, 3.1f, 0xffb040), L("flecha_neon", -2.9f, 2.5f, 0.9f, 1.8f, 0xffd23a, true) },
                Luces = new[] { Z(0f, 2.8f, 1.6f, 0xffd08a, 12f, 9f), Z(3.4f, 2.6f, 2f, 0xffb040, 8f, 6f), Z(-2.6f, 2.6f, 1.8f, 0xffd23a, 6f, 4f) },
                Humos = new[] { U(-6f, 6.4f, -4f, 1.6f, 6f, 0.30f, 0xf4e8d4), U(-5.2f, 6.4f, -4.6f, 1.2f, 5f, 0.24f, 0xf4e8d4), U(1.4f, 0.25f, 1.4f, 0.6f, 1.6f, 0.10f, 0xfff0d8) },
                Gente = new[] { G(1.8f, 1.6f, PI, "colado", "mira el menú por el vidrio"), G(2.7f, 2f, 0.4f, "del_cobs", "se come unas papas parado"), G(-1.9f, 1.3f, 1.2f, "curao_bandejon", "duerme sentado contra el muro", Estado.Sentado) } },
            new FachadaI { Id = "copec", Nombre = "Copec", Gancho = "Hay completos. Y hay fila", Sonido = "cumbia", SeVe = 140f, SeOye = 40f, SeHuele = 30f,
                Letreros = new[] { L("completo_neon", 3.8f, 2.5f, 1f, 3.1f, 0xff8a3a), L("flecha_neon", -2.8f, 2.5f, 0.9f, 1.8f, 0xffb050, true) },
                Luces = new[] { Z(0f, 2.8f, 1.8f, 0xfff0cc, 13f, 9f), Z(3.2f, 2.5f, 2f, 0xff8a3a, 8f, 6f) },
                Humos = new[] { U(2.0f, 1.2f, 1.2f, 0.6f, 2.2f, 0.26f, 0xfff0dc), U(-1.4f, 1.1f, 0.9f, 0.3f, 1.4f, 0.16f, 0xffffff) },
                Gente = new[] { G(1.2f, 1.2f, PI, "colado", "hace la fila"), G(1.9f, 1.9f, PI, "del_cobs", "hace la fila y reclama"), G(2.5f, 2.7f, PI, "curao_bandejon", "se cuela en la fila"), G(-2.2f, 3f, 0.8f, "choro_copec", "boxea solo") } },
            new FachadaI { Id = "liquidos", Nombre = "Líquidos", Gancho = "Líquidos sigue abierto. Por ahora", Sonido = "reja_falla", SeVe = 110f, SeOye = 30f, SeHuele = 0f,
                Letreros = new[] { L("cierra_neon", 3.8f, 2.4f, 1f, 3.0f, 0x3ae0f0), L("flecha_neon", -2.9f, 2.4f, 0.9f, 1.8f, 0xff5a4a, true) },
                Luces = new[] { Z(0f, 2.6f, 1.6f, 0xd8f4ff, 11f, 8f), Z(3.2f, 2.5f, 2f, 0x3ae0f0, 8f, 6f), Z(-1.9f, 2.6f, 0.8f, 0xff3a2a, 6f, 4f) },
                Humos = new[] { U(-3.6f, 0.2f, 1.6f, 0.5f, 1.2f, 0.10f, 0xd8f4ff) },
                Gente = new[] { G(-1.6f, 2.2f, PI, "vago_disco", "cuenta monedas"), G(1.7f, 1.6f, -1.2f, "el_pegote", "discute quién pone la bebida") } },
            new FachadaI { Id = "farmacia", Nombre = "Farmacia", Gancho = "Farmacia de turno: curan de todo sin preguntar", SeVe = 80f, SeOye = 0f, SeHuele = 0f,
                Letreros = new[] { L("cruz_neon", 2.7f, 2.6f, 0.8f, 1.5f, 0x4affa0) }, Luces = new[] { Z(0f, 2.6f, 1.4f, 0xe8fff4, 9f, 7f), Z(2.4f, 2.9f, 1.4f, 0x4affa0, 8f, 6f) }, Gente = new[] { G(-1.6f, 1.6f, PI, "colado", "se rasca y mira para otro lado") } },
            new FachadaI { Id = "after", Nombre = "El after", Gancho = "Hay after. Nadie sabe de quién es la casa", Sonido = "cumbia", SeVe = 120f, SeOye = 60f, SeHuele = 0f,
                Letreros = new[] { L("after_neon", 0f, 2.35f, 0.4f, 2.8f, 0xff5ac0) }, Luces = new[] { Z(0f, 2.4f, 1.2f, 0xff5ac0, 10f, 7f, true), Z(-2.5f, 2.6f, -2f, 0x5ab8ff, 12f, 8f, true), Z(2.5f, 2.6f, -2f, 0xffa03a, 12f, 8f, true) }, Humos = new[] { U(0f, 2.4f, -4f, 1.4f, 4f, 0.14f, 0xd8a8e8) },
                Gente = new[] { G(-1.6f, 1.6f, 1.3f, "el_pegote", "discute de quién es la casa"), G(-0.8f, 2.2f, -1.6f, "la_que_jotea", "dice que es amiga del dueño"), G(1.6f, 1.3f, 0.2f, "vago_disco", "baila solo", Estado.Bailando) } },
            new FachadaI { Id = "plaza", Nombre = "La plaza", Gancho = "Brasas en lo oscuro y la risa del Tuto", Sonido = "risa", SeVe = 90f, SeOye = 45f, SeHuele = 35f,
                Letreros = new[] { L("plaza_letrero", 3.0f, 1.9f, 0.6f, 2.4f, 0xc8e0a0) }, Luces = new[] { Z(-2.2f, 3.2f, -1f, 0xffc070, 11f, 7f), Z(0.4f, 1f, -1.2f, 0x9aff7a, 4f, 2f) }, Humos = new[] { U(0.4f, 1.3f, -1.2f, 0.7f, 2.6f, 0.26f, 0xc8e8b8), U(-0.4f, 1.2f, -1.6f, 0.5f, 2f, 0.20f, 0xc8e8b8) },
                Gente = new[] { G(0.6f, -1.4f, 0.3f, "vende_mota", "no lo mira a uno"), G(-0.7f, -1.2f, -0.4f, "tuto", "webea fuerte"), G(4f, 2f, PI, "segurito", "da vueltas con la linterna") } }
        };
        /// <summary>Líquidos con la cortina abajo: un letrero apagado y nada más. Se pone y se saca con el aviso "cortina".</summary>
        public static readonly FachadaI LiquidosCerrado = new FachadaI { Id = "liquidos_cerrado", Nombre = "Líquidos", Gancho = "Líquidos cerró. Abre en un ratito", SeVe = 60f, SeOye = 0f, SeHuele = 0f, Letreros = new[] { L("cerrado_neon", 3.8f, 2.4f, 1f, 3.0f, 0x7a2a26) }, Luces = new[] { Z(2.6f, 2.5f, 1.4f, 0xc04a3a, 5f, 2.5f) } };
        public static FachadaI De(string id) { foreach (FachadaI f in Todas) if (f.Id == id) return f; return id == LiquidosCerrado.Id ? LiquidosCerrado : null; }
        /// <summary>La fachada de ese lugar del mapa, o null.</summary>
        public static FachadaI DeLugar(Lugar l) { PlanoInterior p = MedidasInteriores.PlanoDe(l); return p != null ? De(p.Id) : null; }

        /// <summary>Arma los letreros y el aire de una fachada en metros locales de Unity: Z hacia la calle, X como en los datos (al este del que mira hacia afuera va al revés).</summary>
        public static void Armar(FachadaI f, MallaI m, MallaI aire)
        {
            PintaI palo = new PintaI(0x2a2a30, CapaI.Metal), luz = new PintaI(0xffffff); m.Chico(true);
            foreach (LetreroA l in f.Letreros)
            {
                SitioI s = LaminasI.De(l.Lamina); float w = l.Ancho, h = w / s.Aspecto; m.En(-l.X, 0f, l.Z, PI + l.Giro); PintaI q = new PintaI(0xffffff, s.Capa).Brilla(0.62f, EfectoI.Neon + (l.X + 9f) * 0.13f % 0.9f);
                if (l.Poste) for (int k = -1; k <= 1; k += 2) { m.Barra(new V3(k * w * 0.34f, 0f, 0.05f), new V3(k * w * 0.34f, l.Y + 0.1f, 0.05f), 0.035f, 6, palo); m.Torno(k * w * 0.34f, 0f, 0.05f, 8, palo, true, 0.11f, 0f, 0.11f, 0.03f, 0.04f, 0.05f); }
                m.Blanda(-w * 0.5f - 0.05f, l.Y - 0.05f, 0f, w * 0.5f + 0.05f, l.Y + h + 0.05f, 0.1f, 0.03f, palo); m.Cuadro(0f, l.Y, -0.004f, w, h, q, s.U0, s.V0, s.U1, s.V1);
                int n = Math.Max(6, (int)((w + h) * 2f / 0.17f)); for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n * (w + h) * 2f, x, y; if (t < w) { x = t - w * 0.5f; y = 0f; } else if (t < w + h) { x = w * 0.5f; y = t - w; } else if (t < w * 2f + h) { x = w * 0.5f - (t - w - h); y = h; } else { x = -w * 0.5f; y = h - (t - w * 2f - h); } m.Bola(x, l.Y + y, -0.02f, 0.026f, 0.026f, 6, 4, luz.Con(PintaI.Mezcla(l.Halo, 0xffffff, 0.35f)).Brilla(1f, EfectoI.Ampolleta + i % 4 * 0.25f)); } m.Suelta();
                Volante(aire, new V3(-l.X, l.Y + h * 0.5f, l.Z + 0.25f), w * 0.85f, w * 0.6f, l.Halo, 0.20f, AireI.Halo, 0f, 0f);
            }
            if (f.Id == "plaza") { m.En(2.2f, 0f, -1f); m.Torno(0f, 0f, 0f, 8, palo, true, 0.13f, 0f, 0.12f, 0.12f, 0.05f, 0.2f, 0.045f, 3.1f); m.Torno(0f, 3.1f, 0f, 8, luz.Con(0xffd08a).Brilla(1f), true, 0.07f, 0f, 0.15f, 0.3f, 0f, 0.31f); m.Torno(0f, 3.42f, 0f, 8, palo, true, 0.2f, 0f, 0.03f, 0.14f, 0f, 0.15f); m.Suelta(); }
            // el after no tiene local: su puerta va en el muro, al lado de la reja, entreabierta y con la fiesta colándose por la rendija
            if (f.Id == "after") { m.En(0f, 0f, 0.1f, PI); m.Blanda(-0.66f, 0f, 0f, 0.66f, 2.24f, 0.1f, 0.03f, palo); m.Blanda(-0.56f, 0.02f, -0.05f, 0.44f, 2.14f, 0.02f, 0.02f, new PintaI(0x6a3a5e, CapaI.Madera)); m.Caja(0.45f, 0.02f, -0.02f, 0.55f, 2.14f, 0f, luz.Con(0xff7ad0).Brilla(1f, EfectoI.Disco), 63); m.Bola(0.34f, 1.05f, -0.08f, 0.045f, 0.045f, 8, 6, new PintaI(0xd8b050, CapaI.Metal)); m.Suelta(); }
            m.Chico(false); foreach (HumoA u in f.Humos) for (int i = 0; i < 6; i++) Volante(aire, new V3(-u.X, u.Y, u.Z), u.Ancho, u.Alto, u.Color, u.Fuerza, AireI.Humo, EfectoI.Vapor, i / 6f); foreach (LuzA l in f.Luces) Volante(aire, new V3(-l.X, l.Y, l.Z), 0.9f, 0.9f, l.Color, 0.10f, AireI.Halo, l.Disco ? EfectoI.Disco : 0f, 0f);
            if (f.Id == "after") for (int k = 0; k < 3; k++) Rayo(aire, new V3((k - 1) * 2.4f, 1.8f, -3f), new V3((k - 1) * 9f, 16f, -8f - k * 2f), 0.15f, 1.6f, k == 0 ? 0xff6ac8u : k == 1 ? 0xffffffu : 0x6ac8ffu);
        }
        static void Volante(MallaI a, V3 p, float w, float h, uint c, float alfa, int forma, float efecto, float dato) { a.Eje = p; a.Dato = dato; a.EjeLocal = false; PintaI q = new PintaI(c, forma).Brilla(alfa, efecto + (efecto == 0f ? 0.001f : 0f)); V3 n = new V3(0, 1, 0); int i = a.Ver(new V3(-w, -h, 0), n, q, 0, 0); a.Ver(new V3(-w, h, 0), n, q, 0, 1); a.Ver(new V3(w, h, 0), n, q, 1, 1); a.Ver(new V3(w, -h, 0), n, q, 1, 0); a.T(i, i + 1, i + 2); a.T(i, i + 2, i + 3); }
        /// <summary>Haz de color hacia el cielo: se ve de lejos.</summary>
        static void Rayo(MallaI a, V3 de, V3 hasta, float r0, float r1, uint c) { const int n = 10; PintaI q = new PintaI(c, AireI.Haz).Brilla(0.13f, EfectoI.Disco); V3 e = (hasta - de).Normal, s = MallaI.Cruz(new V3(0, 0, 1), e).Normal, u = MallaI.Cruz(e, s); int i0 = a.Nv; for (int i = 0; i <= n; i++) { float w = Mate.DosPI * i / n; V3 d = s * Mate.Cos(w) + u * Mate.Sen(w); a.Ver(de + d * r0, d, q, 0, 1f); a.Ver(hasta + d * r1, d, q, 0, 0f); } for (int i = 0; i < n; i++) { int k = i0 + i * 2; a.T(k, k + 3, k + 1); a.T(k, k + 2, k + 3); } }
    }
}
