using System;

namespace Cande
{
    /// <summary>Un mueble en metros locales: X este, Z norte, (0,0) = centro del local. Si Y1 no pasa de Reglas.Escalon se sube caminando; hasta MedidasInteriores.Saltable se salta o se trepa; más alto es muro.</summary>
    public struct CajaInterior
    {
        public string Id; public float X0, Z0, X1, Z1, Y0, Y1;
        public CajaInterior(string id, float x0, float z0, float x1, float z1, float y0, float y1) { Id = id; X0 = x0; Z0 = z0; X1 = x1; Z1 = z1; Y0 = y0; Y1 = y1; }
        public V3 Centro { get { return new V3((X0 + X1) * 0.5f, (Y0 + Y1) * 0.5f, (Z0 + Z1) * 0.5f); } }
        public V3 Tam { get { return new V3(X1 - X0, Y1 - Y0, Z1 - Z0); } }
    }

    /// <summary>Un punto con nombre: donde se usa algo con E (Puntos) o donde se para un personaje (Sitios). Rumbo = hacia dónde mira quien está ahí.</summary>
    public struct PuntoInterior
    {
        public string Id; public V3 Pos; public float Radio, Rumbo;
        public PuntoInterior(string id, float x, float z, float radio, float rumbo, float y = 0f) { Id = id; Pos = new V3(x, y, z); Radio = radio; Rumbo = rumbo; }
    }

    /// <summary>Un pedazo de piso con nombre (la pista, el piso trapeado, el ruedo de los cornetes). No choca.</summary>
    public struct ZonaInterior
    {
        public string Id; public float X0, Z0, X1, Z1;
        public ZonaInterior(string id, float x0, float z0, float x1, float z1) { Id = id; X0 = x0; Z0 = z0; X1 = x1; Z1 = z1; }
        public bool Tiene(V3 p) { return p.X >= X0 && p.X <= X1 && p.Z >= Z0 && p.Z <= Z1; }
        public V3 Centro { get { return new V3((X0 + X1) * 0.5f, 0f, (Z0 + Z1) * 0.5f); } }
    }

    /// <summary>Un local por dentro: caja de 2·MedioX por 2·MedioZ. La puerta siempre está al medio del muro sur (x = 0).</summary>
    public sealed class PlanoInterior
    {
        public string Id, Nombre; public float MedioX, MedioZ, Alto = 3.4f, PuertaAncho = 2f;
        public CajaInterior[] Muebles = new CajaInterior[0]; public PuntoInterior[] Puntos = new PuntoInterior[0], Sitios = new PuntoInterior[0]; public ZonaInterior[] Zonas = new ZonaInterior[0];
        /// <summary>Cosas chicas que la vista dibuja por su cuenta y que también chocan (plantas, el balde). Van aparte de Muebles para no cambiar la firma de la luz guardada.</summary>
        public CajaInterior[] Estorbos = new CajaInterior[0]; CajaInterior[] choques;
        /// <summary>Muebles y estorbos: todo lo que no se atraviesa.</summary>
        public CajaInterior[] Choques { get { if (choques == null) { CajaInterior[] c = new CajaInterior[Muebles.Length + Estorbos.Length]; Muebles.CopyTo(c, 0); Estorbos.CopyTo(c, Muebles.Length); choques = c; } return choques; } }
        /// <summary>Donde se aprieta E para salir.</summary>
        public V3 Puerta { get { return new V3(0f, 0f, -MedioZ + 0.9f); } }
        /// <summary>Dónde aparece el que entra; k reparte a los que entran juntos. Mira al norte.</summary>
        public V3 Aparecer(int k) { k = ((k % 6) + 6) % 6; return new V3((k % 3 - 1) * 0.95f, 0f, -MedioZ + 1.5f + (k / 3) * 0.9f); }
        public bool Punto(string id, out PuntoInterior p) { return Buscar(Puntos, id, out p); }
        public bool Sitio(string id, out PuntoInterior p) { return Buscar(Sitios, id, out p); }
        static bool Buscar(PuntoInterior[] l, string id, out PuntoInterior p) { for (int i = 0; i < l.Length; i++) if (l[i].Id == id) { p = l[i]; return true; } p = new PuntoInterior(); return false; }
        public bool Zona(string id, out ZonaInterior z) { for (int i = 0; i < Zonas.Length; i++) if (Zonas[i].Id == id) { z = Zonas[i]; return true; } z = new ZonaInterior(); return false; }
    }

    /// <summary>
    /// Los locales por dentro. Los usan IGUAL MundoConInteriores (choques, pisos, vista) y SistemaInteriores (lo que se ve): si algo se mueve, se mueve aquí.
    /// Viven bajo el pueblo, sin girar, centrados en el mismo x/z de su lugar o de su casa. Ver LocalInterior para pasar de local a mundo.
    /// </summary>
    public static class MedidasInteriores
    {
        /// <summary>Altura del piso en el mundo (la disco está en −50). Si dos locales se pisan en planta, el segundo va BajoPiso más abajo.</summary>
        public const float Piso = -60f, BajoPiso = 7f;
        /// <summary>Mostradores y mesas hasta esta altura se saltan o se trepan.</summary>
        public const float Saltable = 1.3f;
        const float N = 0f, S = Mate.PI, E = Mate.PI * 0.5f, O = -Mate.PI * 0.5f;

        static CajaInterior M(string id, float x0, float z0, float x1, float z1, float y1, float y0 = 0f) { return new CajaInterior(id, x0, z0, x1, z1, y0, y1); }
        /// <summary>Una planta de DecoradoI.Planta(x, z, alto): el macetero y las hojas. Más alta que Saltable para que nadie se trepe.</summary>
        static CajaInterior H(float x, float z, float alto) { float r = alto * 0.21f; return new CajaInterior("planta", x - r, z - r, x + r, z + r, 0f, Saltable + 0.1f); }
        static PuntoInterior P(string id, float x, float z, float radio, float rumbo) { return new PuntoInterior(id, x, z, radio, rumbo); }

        // ---------- McDo ----------
        //  norte   cocina: freidora, parrilla | máquina de helados | estante
        //          muro -- mostrador con dos cajas y el retiro -- paso a la cocina -- muro
        //  oeste   mesa del fondo (Rive Mods)   mesa de los del COBS           juegos: pelotero y tobogán   este
        //          mesa del grupo      piso trapeado   columna   mesa_a, mesa_b
        //  sur     basurero                 PUERTA
        public static readonly PlanoInterior Mcdo = new PlanoInterior
        {
            Id = "mcdo", Nombre = "McDo", MedioX = 12f, MedioZ = 8f, Alto = 3.6f, PuertaAncho = 2.4f,
            Muebles = new[]
            {
                M("muro_cocina", -12f, 3.6f, -6.5f, 3.9f, 3.6f), M("mostrador", -6.5f, 3.6f, 4.5f, 4.4f, 1.1f), M("muro_cocina", 5.8f, 3.6f, 12f, 3.9f, 3.6f), M("letrero", -6f, 3.9f, 4f, 4.1f, 3.3f, 2.4f),
                M("freidora", -6f, 7.2f, -4f, 8f, 1.2f), M("parrilla", -3.6f, 7.2f, -1.2f, 8f, 1.2f), M("maquina_helados", 0.2f, 7.1f, 1.6f, 8f, 1.9f), M("estante", 2.4f, 7.3f, 5.5f, 8f, 2.1f), M("isla", -4.5f, 5.6f, 0.4f, 6.2f, 0.95f),
                M("mesa_grupo", -8.2f, -3.2f, -5.2f, -2f, 0.75f), M("banco", -8.2f, -1.7f, -5.2f, -1.25f, 0.45f), M("banco", -8.2f, -3.95f, -5.2f, -3.5f, 0.45f),
                M("mesa_fondo", -11.3f, 0.7f, -10.1f, 2.1f, 0.75f), M("sillon", -12f, 0.4f, -11.5f, 2.4f, 0.9f),
                M("mesa_cobs", -3f, 0.2f, -0.6f, 1.2f, 0.75f), M("banco", -3f, 1.45f, -0.6f, 1.9f, 0.45f), M("banco", -3f, -0.5f, -0.6f, -0.05f, 0.45f),
                M("mesa", 3f, -1f, 4.2f, 0.2f, 0.75f), M("silla", 3.3f, 0.45f, 3.9f, 0.95f, 0.45f), M("silla", 3.3f, -1.75f, 3.9f, -1.25f, 0.45f),
                M("mesa", 3f, -5.2f, 4.2f, -4f, 0.75f), M("silla", 3.3f, -3.75f, 3.9f, -3.25f, 0.45f), M("silla", 3.3f, -5.95f, 3.9f, -5.45f, 0.45f),
                M("columna", 1.4f, -3.4f, 2f, -2.8f, 3.6f), M("basurero", -11.9f, -6f, -11.2f, -5.3f, 1.1f),
                M("baranda", 7f, -8f, 7.1f, -2.8f, 1f), M("baranda", 7f, -1f, 7.1f, 3.6f, 1f), M("pelotero", 8.6f, 0.6f, 11.8f, 3.4f, 0.3f), M("tobogan", 9.8f, -6.4f, 11.6f, -2.4f, 2f)
            },
            Estorbos = new[] { H(-11.4f, -7.35f, 1.35f), H(6.5f, -7.4f, 1.2f), H(6.4f, 3.05f, 1.3f), M("balde", -3.42f, -1.72f, -2.98f, -1.18f, 0.6f) },
            Puntos = new[]
            {
                P("caja", -4.2f, 2.9f, 1.4f, N), P("caja2", -1.6f, 2.9f, 1.2f, N), P("retiro", 2.6f, 2.9f, 1.4f, N), P("mesa_grupo", -4.6f, -2.6f, 1.6f, O), P("mesa_fondo", -9.5f, 1.4f, 1.6f, O), P("mesa_cobs", 0.1f, 0.7f, 1.4f, O),
                P("juegos", 9.4f, -0.4f, 1.7f, N), P("pelotero", 10.2f, 2f, 1.6f, N), P("helados", 0.9f, 6.4f, 1.4f, N), P("cocina", -2f, 5f, 1.5f, N), P("basurero", -10.6f, -5.6f, 1.3f, O), P("puerta", 0f, -7.1f, 1.7f, S)
            },
            Sitios = new[] { P("cajera", -4.2f, 4.95f, 0f, S), P("guardia", 1.9f, -7.2f, 0f, N), P("rive", -10.7f, 2.7f, 0f, S), P("cobs1", -2.4f, 1.7f, 0f, S), P("cobs2", -1.2f, 1.7f, 0f, S), P("cobs3", -1.8f, -0.3f, 0f, N), P("dormido", 10.2f, 2f, 0f, O), P("cliente", 4.9f, 2.6f, 0f, N), P("colado", -6.7f, -1.4f, 0f, S) },
            Zonas = new[] { new ZonaInterior("trapeado", -3.4f, -5.2f, 1f, -1f), new ZonaInterior("juegos", 7.1f, -8f, 12f, 3.6f), new ZonaInterior("cocina", -12f, 4.4f, 12f, 8f), new ZonaInterior("mesa_grupo", -8.8f, -4.6f, -4.4f, -0.8f) }
        };

        // ---------- Líquidos ----------
        //  norte   refrigerador (bebida)                         congelador (hielo)
        //  oeste   repisa | góndola 1 | pisco | góndola 2 | góndola 3 | góndola 4 | vasos | góndola 5   este
        //          cajones         torre de latas                caja
        //  sur                      CORTINA
        public static readonly PlanoInterior Liquidos = new PlanoInterior
        {
            Id = "liquidos", Nombre = "Líquidos", MedioX = 9f, MedioZ = 7f, Alto = 3.4f, PuertaAncho = 3.2f,
            Muebles = new[]
            {
                M("repisa", -9f, -4f, -8.5f, 5f, 2f), M("gondola", -6.6f, -2.4f, -5.8f, 3.8f, 1.9f), M("gondola", -3.4f, -2.4f, -2.6f, 3.8f, 1.9f), M("gondola", -0.4f, -1f, 0.4f, 3.8f, 1.9f), M("gondola", 2.6f, -2.4f, 3.4f, 3.8f, 1.9f), M("gondola", 5.8f, -2.4f, 6.6f, 3.8f, 1.9f),
                M("refrigerador", -8.4f, 6.2f, 4.6f, 7f, 2.2f), M("congelador", 5.4f, 6f, 8.6f, 7f, 1f), M("mostrador", 3.4f, -5f, 6.6f, -4.3f, 1.05f), M("mostrador", 6.3f, -7f, 6.6f, -5f, 1.05f), M("cajones", -8.8f, -6.8f, -7.2f, -5.4f, 1.2f)
            },
            Estorbos = new[] { H(-8.4f, -4.6f, 1f) },
            Puntos = new[]
            {
                P("pisco", -4.6f, 2.2f, 1.3f, O), P("bebida", -2f, 5.4f, 1.4f, N), P("hielo", 7f, 5.2f, 1.4f, N), P("vasos", 4.6f, 0.4f, 1.3f, E), P("caja", 5f, -3.6f, 1.6f, S), P("cajones", -7f, -4.8f, 1.4f, O),
                P("torre", -1.6f, -3f, 1.2f, N), P("trastienda", 8f, 2f, 1.3f, E), P("oferta", -7.6f, 4.6f, 1.3f, O), P("puerta", 0f, -6.1f, 1.8f, S)
            },
            Sitios = new[] { P("dependiente", 5f, -5.7f, 0f, N), P("otro", -7.4f, -2.8f, 0f, N), P("monje", 1.6f, -3.4f, 0f, S) },
            Zonas = new[] { new ZonaInterior("torre", -2.3f, -3.6f, -0.9f, -2.5f), new ZonaInterior("cortina", -1.6f, -7f, 1.6f, -5f) }
        };

        // ---------- tienda de la Copec ----------
        //  norte   plancha                       cafetera
        //          mostrador: completos | caja | paso
        //  oeste   mesas altas          RUEDO (radio 3)          góndola | refrigeradores   este
        //  sur                          PUERTA        banca   enchufe
        public static readonly PlanoInterior Copec = new PlanoInterior
        {
            Id = "copec", Nombre = "la Copec", MedioX = 8f, MedioZ = 6.5f, Alto = 3.2f, PuertaAncho = 2.2f,
            Muebles = new[]
            {
                M("mostrador", -8f, 3.4f, -1.2f, 4.2f, 1.1f), M("vitrina_completos", -6.4f, 3.5f, -4.2f, 4.1f, 1.55f, 1.1f), M("plancha", -6.8f, 5.7f, -3.6f, 6.5f, 1.2f), M("cafetera", 0.4f, 5.6f, 2.4f, 6.5f, 1.6f),
                M("gondola", 3.6f, 0.4f, 4.4f, 4f, 1.5f), M("refrigerador", 7.3f, -3f, 8f, 4.6f, 2.1f), M("mesa_alta", -7.6f, -1.2f, -6.9f, -0.5f, 1.05f), M("mesa_alta", -7.6f, -4.4f, -6.9f, -3.7f, 1.05f),
                M("banca", 3f, -6.5f, 5.2f, -6f, 0.45f), M("revistero", 6.4f, -6.5f, 7.8f, -5.9f, 1.5f)
            },
            Estorbos = new[] { H(-7.5f, 2.6f, 1.2f) },
            Puntos = new[]
            {
                P("caja", -2.2f, 2.7f, 1.3f, N), P("completos", -5.3f, 2.7f, 1.3f, N), P("cafe", 1.4f, 4.9f, 1.3f, N), P("cargador", 6.9f, -4.4f, 1.3f, E), P("ruedo", 0f, -1.4f, 1.5f, N), P("cooler", 3.7f, -3.2f, 1.2f, O), P("vidrio", -6f, -5.4f, 1.3f, S), P("puerta", 0f, -5.6f, 1.6f, S)
            },
            Sitios = new[] { P("cajero", -2.2f, 4.8f, 0f, S), P("fila1", -5.3f, 1.8f, 0f, N), P("fila2", -5.6f, 0.6f, 0f, N), P("fila3", -5.4f, -0.6f, 0f, N), P("fila4", -5f, -1.8f, 0f, N), P("choro", 0f, 0.4f, 0f, S), P("chofer", 2.6f, -5.4f, 0f, N), P("paco1", 1.4f, -4.9f, 0f, N), P("paco2", 2.2f, -4.3f, 0f, N) },
            Zonas = new[] { new ZonaInterior("ruedo", -3f, -4.4f, 3f, 1.6f), new ZonaInterior("fila", -6.6f, -2.6f, -4f, 2.6f) }
        };

        // ---------- farmacia ----------
        public static readonly PlanoInterior Farmacia = new PlanoInterior
        {
            Id = "farmacia", Nombre = "la farmacia", MedioX = 6f, MedioZ = 5f, Alto = 3.2f,
            Muebles = new[]
            {
                M("estante", -6f, 4.4f, 6f, 5f, 2.3f), M("mostrador", -6f, 2.4f, 3.4f, 3.1f, 1.1f), M("gondola", -5.2f, -2.4f, -4.6f, 1f, 1.9f), M("gondola", -2.8f, -2.4f, -2.2f, 1f, 1.9f),
                M("sillas", 3.6f, -4.7f, 5.8f, -4.2f, 0.45f), M("numeros", 2.3f, -2.9f, 2.6f, -2.6f, 1.2f), M("balanza", 4.8f, 0.2f, 5.6f, 1f, 0.15f)
            },
            Estorbos = new[] { H(-5.5f, -4.5f, 1.3f), H(3.9f, 2.7f, 1.15f) },
            Puntos = new[] { P("caja", -0.5f, 1.7f, 1.4f, N), P("numero", 2.45f, -2f, 1.2f, S), P("balanza", 5.2f, 0.6f, 1f, E), P("sillas", 4.7f, -3.5f, 1.3f, N), P("puerta", 0f, -4.1f, 1.6f, S) },
            Sitios = new[] { P("farmaceutica", -0.5f, 3.75f, 0f, S), P("paciente", 0.9f, 1.5f, 0f, N) }
        };

        // ---------- la casa del after ----------
        //  norte   parlante | DJ | parlante    || clóset          cama
        //  oeste   sillón   PISTA              || pieza                       este
        //          beerpong                    (paso)   cocina: mesa, refri
        //  sur               PUERTA   cooler   || mesón
        public static readonly PlanoInterior After = new PlanoInterior
        {
            Id = "after", Nombre = "el after", MedioX = 10f, MedioZ = 8f, Alto = 3.2f,
            Muebles = new[]
            {
                M("muro", 3f, -8f, 3.2f, -2.6f, 3.2f), M("muro", 3f, -0.6f, 3.2f, 8f, 3.2f), M("muro", 3.2f, 2.2f, 7f, 2.4f, 3.2f), M("muro", 8.6f, 2.2f, 10f, 2.4f, 3.2f),
                M("parlante", -2.8f, 7.1f, -1.8f, 8f, 1.6f), M("mesa_dj", -1.3f, 7.1f, 1.1f, 7.8f, 1f), M("parlante", 1.6f, 7.1f, 2.6f, 8f, 1.6f),
                M("sillon", -9.7f, 2.2f, -8.9f, 5.6f, 0.45f), M("respaldo", -10f, 2.2f, -9.7f, 5.6f, 0.95f), M("mesa_centro", -7.9f, 3.2f, -6.9f, 4.6f, 0.4f),
                M("beerpong", -8.6f, -4.6f, -7.6f, -1.8f, 0.78f), M("cooler", 1.7f, -5.6f, 2.7f, -4.9f, 0.5f),
                M("closet", 3.4f, 6.6f, 6.6f, 8f, 2.3f), M("cama", 7.6f, 5.2f, 9.8f, 7.8f, 0.5f), M("refri", 9.1f, -7.9f, 10f, -6.9f, 1.9f), M("meson", 3.4f, -8f, 8.6f, -7.3f, 1f), M("mesa_cocina", 5.4f, -4.4f, 7.2f, -3.2f, 0.8f)
            },
            Estorbos = new[] { H(-9.4f, 7.3f, 1.7f), H(-9.4f, 0.35f, 1.5f), H(9.4f, 1.6f, 1.3f) },
            Puntos = new[] { P("beerpong", -6.9f, -3.2f, 1.5f, O), P("pista", -1.4f, 3.4f, 2.6f, N), P("cooler", 1.1f, -5.2f, 1.3f, E), P("sillon", -8.3f, 2f, 1.4f, O), P("closet", 5f, 5.8f, 1.5f, N), P("cocina", 8.3f, -6.4f, 1.4f, E), P("puerta", 0f, -7.1f, 1.6f, S) },
            Sitios = new[] { P("anfitrion", -4.6f, -5.2f, 0f, N), P("baila1", -3.4f, 4.4f, 0f, S), P("baila2", 0.9f, 4.8f, 0f, S), P("baila3", -0.8f, 1.6f, 0f, N), P("rival", -9.2f, -3.2f, 0f, E), P("cocina", 6.4f, -2.6f, 0f, S) },
            Zonas = new[] { new ZonaInterior("pista", -5f, 0.8f, 2.4f, 6.4f), new ZonaInterior("cocina", 3.2f, -8f, 10f, 2.2f), new ZonaInterior("pieza", 3.2f, 2.4f, 10f, 8f) }
        };

        public static readonly PlanoInterior[] Todos = { Mcdo, Liquidos, Copec, Farmacia, After };

        /// <summary>Qué local tiene por dentro ese lugar del mapa, o null si no se entra.</summary>
        public static PlanoInterior PlanoDe(Lugar l)
        {
            if (l == null) return null; if (l.Id == "mcdonalds" || l.Id == "mcdo") return Mcdo; if (l.Id == "liquidos" || l.Id == "botilleria" || l.Tipo == "botilleria") return Liquidos;
            if (l.Id.StartsWith("copec", StringComparison.Ordinal)) return Copec; return l.Funcion == "farmacia" ? Farmacia : null;
        }
    }

    /// <summary>Un local puesto en el mapa. MundoConInteriores.Locales los tiene todos; Indice viaja en los eventos.</summary>
    public sealed class LocalInterior
    {
        public int Indice; public PlanoInterior Plano;
        /// <summary>El lugar del mapa, o null si es una casa de amigo (after).</summary>
        public Lugar Lugar; public CasaAmigo Casa;
        public V2 Centro; public float Piso = MedidasInteriores.Piso;
        /// <summary>Dónde queda parado el que sale, en el pueblo, y hacia dónde mira.</summary>
        public V2 Afuera; public float RumboAfuera;
        /// <summary>"mcdonalds", "copec_dehesa"… o "casa_pepo" para un after.</summary>
        public string Id { get { return Lugar != null ? Lugar.Id : Casa != null ? Casa.Id : ""; } }
        public V3 AMundo(V3 local) { return new V3(Centro.X + local.X, Piso + local.Y, Centro.Z + local.Z); }
        public V3 ALocal(V3 mundo) { return new V3(mundo.X - Centro.X, mundo.Y - Piso, mundo.Z - Centro.Z); }
        public bool Planta(float x, float z, float margen = 0.5f) { return x > Centro.X - Plano.MedioX - margen && x < Centro.X + Plano.MedioX + margen && z > Centro.Z - Plano.MedioZ - margen && z < Centro.Z + Plano.MedioZ + margen; }
        /// <summary>true si ese punto del mundo está adentro.</summary>
        public bool Tiene(V3 p) { return p.Y > Piso - 1f && p.Y < Piso + Plano.Alto + 0.6f && Planta(p.X, p.Z); }
    }
}
