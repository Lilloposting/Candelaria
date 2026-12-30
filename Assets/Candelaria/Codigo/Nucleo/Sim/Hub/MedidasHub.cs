namespace Cande
{
    /// <summary>Un sólido del hub en metros locales: X este, Z norte, (0,0) = centro de la sala. Y1 menor o igual a Reglas.Escalon se puede subir caminando.</summary>
    public struct CajaHub
    {
        public string Id; public float X0, Z0, X1, Z1, Y0, Y1;
        public CajaHub(string id, float x0, float z0, float x1, float z1, float y0, float y1) { Id = id; X0 = x0; Z0 = z0; X1 = x1; Z1 = z1; Y0 = y0; Y1 = y1; }
    }

    /// <summary>Un lugar del hub que se usa con E. Rumbo = hacia dónde mira quien lo usa.</summary>
    public struct PuntoHub
    {
        public string Id, Texto; public V3 Pos; public float Radio, Rumbo;
        public PuntoHub(string id, string texto, float x, float y, float z, float radio, float rumbo) { Id = id; Texto = texto; Pos = new V3(x, y, z); Radio = radio; Rumbo = rumbo; }
    }

    /// <summary>Un easter egg de la disco. Como: "mirar" (con E) o "barra" (bailar arriba de la barra). Pos = dónde está la cosa; Radio = desde dónde se alcanza.</summary>
    public struct HuevoHub
    {
        public string Id, Titulo, Texto, Como; public V3 Pos; public float Radio, Rumbo;
        public HuevoHub(string id, string titulo, string texto, float x, float y, float z, float rumbo, float radio = 1.7f, string como = "mirar") { Id = id; Titulo = titulo; Texto = texto; Como = como; Pos = new V3(x, y, z); Radio = radio; Rumbo = rumbo; }
    }

    /// <summary>
    /// Medidas del interior de Candelaria. Las usan IGUAL MundoConHub (choques y pisos) y SistemaHub (lo que se ve): si algo se mueve, se mueve aquí.
    /// La sala es una caja de 28 x 18 m bajo el pueblo, en el mismo x/z de Candelaria.
    ///
    ///   norte (+Z)   reja | combos | tarima del DJ | casilleros
    ///   oeste (-X)   barra         | pista         | muro de fotos      este (+X)
    ///   sur   (-Z)   guardarropía  | puerta | baño | VIP
    /// </summary>
    public static class MedidasHub
    {
        /// <summary>Altura del piso en el mundo.</summary>
        public const float Piso = -50f;
        public const float MedioX = 14f, MedioZ = 9f, Alto = 5.2f;
        /// <summary>Pista de baile (solo pintura y luz; no hay escalón).</summary>
        public const float PistaX0 = -4f, PistaX1 = 4f, PistaZ0 = -3.4f, PistaZ1 = 4.6f;
        /// <summary>Quien esté parado aquí cuenta como "en la puerta".</summary>
        public const float PuertaX0 = -3f, PuertaX1 = 3f, PuertaZ0 = -9f, PuertaZ1 = -6f;
        public const float TarimaAlto = 0.5f, VipAlto = 0.3f;
        /// <summary>Centro de la bola disco.</summary>
        public static readonly V3 Bola = new V3(0f, 4.15f, 0.6f);

        /// <summary>Dónde aparece cada asiento (0..7), mirando a la pista.</summary>
        public static readonly V3[] Aparecer =
        {
            new V3(-1.2f, 0f, -5.2f), new V3(1.2f, 0f, -5.2f), new V3(-3.4f, 0f, -5.0f), new V3(3.4f, 0f, -5.0f),
            new V3(-5.6f, 0f, -1.6f), new V3(5.6f, 0f, -1.6f), new V3(-5.6f, 0f, 1.6f), new V3(5.6f, 0f, 1.6f)
        };
        public const float RumboAparecer = 0f;
        /// <summary>CAER es literal: se aparece a esta altura sobre el piso.</summary>
        public const float AltoCaer = 2.2f;

        // gente de la disco (posición local y hacia dónde mira)
        public static readonly V3 Bartender = new V3(-12.5f, 0f, 1.6f), Dj = new V3(-0.9f, TarimaAlto, 8.35f), Guardia = new V3(3.4f, 0f, -8.2f), Wajeado = new V3(-6.2f, 0f, 3.95f), Regador = new V3(9.6f, 0f, -2.6f);
        public const float CharcoWajeado = 1.6f, CharcoWajeadoOtra = 2.4f;
        /// <summary>Dónde se paran las minas. La i usa el puesto i; Rumbo = hacia dónde miran.</summary>
        public static readonly V3[] Minas = { new V3(-9.6f, 0f, 3.6f), new V3(2.7f, 0f, 2.6f), new V3(9.2f, 0f, 3.7f), new V3(8.9f, VipAlto, -6.4f) };
        public static readonly float[] MinasRumbo = { Mate.PI * 0.5f, Mate.PI * 1.25f, -Mate.PI * 0.5f, 0f };
        /// <summary>Dónde puede estar botado el zapato del Wajeado: cada noche en uno distinto.</summary>
        public static readonly V3[] Zapatos = { new V3(-13f, 0f, -4.6f), new V3(-13.3f, 0f, 7f), new V3(4.5f, 0f, 7.1f), new V3(13.2f, 0f, 5.6f), new V3(12.6f, 0f, -3.6f), new V3(-4.2f, 0f, -7.9f), new V3(12.4f, VipAlto, -5.2f), new V3(-9.6f, 0f, 8.3f) };
        /// <summary>Donde se puede sentar uno: posición del cuerpo sentado (ya a la altura del asiento) y hacia dónde mira.</summary>
        public static readonly V3[] Asientos = { new V3(9.4f, VipAlto + 0.45f, -8.35f), new V3(11.6f, VipAlto + 0.45f, -8.35f), new V3(13.4f, VipAlto + 0.45f, -7f), new V3(8.4f, 0.45f, 6.35f), new V3(10.4f, 0.45f, 6.35f) };
        public static readonly float[] AsientosRumbo = { 0f, 0f, -Mate.PI * 0.5f, Mate.PI, Mate.PI };

        /// <summary>Muebles y muros interiores. Las cuatro paredes son los límites MedioX y MedioZ.</summary>
        public static readonly CajaHub[] Solidos =
        {
            // sur-oeste: guardarropía, un nicho cerrado con mesón
            new CajaHub("guardarropia", -12.8f, -9f, -5.2f, -6.7f, 0f, Alto),
            // oeste: barra con repisa; se puede pasar por detrás desde el sur
            new CajaHub("barra", -11.7f, -2.6f, -10.8f, 5.6f, 0f, 1.1f),
            new CajaHub("barra_fin", -14f, 5.1f, -11.7f, 5.6f, 0f, 1.1f),
            new CajaHub("repisa", -14f, -2.6f, -13.35f, 5.1f, 0f, 3.2f),
            // norte: cerrojo de práctica, máquina de combos, tarima, parlantes, casilleros
            new CajaHub("reja", -12.9f, 8.6f, -10.7f, 9f, 0f, 2.3f),
            new CajaHub("combos", -8.6f, 7.8f, -7.5f, 9f, 0f, 2.3f),
            new CajaHub("tarima", -3.7f, 6.2f, 3.7f, 9f, 0f, TarimaAlto),
            new CajaHub("mesa_dj", -1.7f, 7f, 1.7f, 7.75f, TarimaAlto, 1.55f),
            new CajaHub("parlante_o", -3.6f, 7.7f, -2.3f, 9f, TarimaAlto, 3.1f),
            new CajaHub("parlante_e", 2.3f, 7.7f, 3.6f, 9f, TarimaAlto, 3.1f),
            new CajaHub("casilleros", 5.6f, 8.35f, 13.2f, 9f, 0f, 2.2f),
            new CajaHub("banca", 7.6f, 6.1f, 11.2f, 6.6f, 0f, 0.45f),
            // sur-este: VIP en alto, con baranda, cordón, sillones y mesa
            new CajaHub("vip", 7.6f, -9f, 14f, -4.6f, 0f, VipAlto),
            new CajaHub("baranda", 7.55f, -9f, 7.65f, -4.6f, VipAlto, 1.3f),
            new CajaHub("cordon_o", 7.6f, -4.66f, 9.6f, -4.54f, VipAlto, 1.2f),
            new CajaHub("cordon_e", 11.6f, -4.66f, 14f, -4.54f, VipAlto, 1.2f),
            new CajaHub("sillon_s", 8.4f, -9f, 12.8f, -8.05f, VipAlto, 0.85f),
            new CajaHub("sillon_e", 13.05f, -8.4f, 14f, -5.4f, VipAlto, 0.85f),
            new CajaHub("mesa_vip", 9.9f, -7.2f, 11.5f, -6.3f, VipAlto, 0.85f),
            // sur: el baño, un nicho con la puerta cerrada que da al norte
            new CajaHub("bano", 4.3f, -9f, 7.1f, -6.9f, 0f, Alto),
            // columnas de la pista
            new CajaHub("columna", -5.75f, -4.35f, -5.05f, -3.65f, 0f, Alto), new CajaHub("columna", 5.05f, -4.35f, 5.75f, -3.65f, 0f, Alto),
            new CajaHub("columna", -5.75f, 5.05f, -5.05f, 5.75f, 0f, Alto), new CajaHub("columna", 5.05f, 5.05f, 5.75f, 5.75f, 0f, Alto),
            // mesa de beerpong y mesitas altas
            new CajaHub("beerpong", -8.7f, -3.2f, -7.7f, -0.6f, 0f, 0.78f),
            new CajaHub("mesita", -8.35f, 2.65f, -7.65f, 3.35f, 0f, 1.05f), new CajaHub("mesita", 7.65f, -1.75f, 8.35f, -1.05f, 0f, 1.05f), new CajaHub("mesita", 7.65f, 3.05f, 8.35f, 3.75f, 0f, 1.05f),
        };

        /// <summary>
        /// Los puntos con E. Todos los atiende la sala (ModuloHub) y su texto llega como cualquier aviso (Yo.Aviso).
        /// guardarropia, casilleros, muro y vip mandan el evento Hub "pantalla|id" al que apretó, para que la vista abra la suya.
        /// </summary>
        public static readonly PuntoHub[] Puntos =
        {
            new PuntoHub("guardarropia", "Cambiarte de amigo", -9f, 0f, -5.9f, 2.6f, Mate.PI),
            new PuntoHub("casilleros", "Elegir tu recuerdo", 9.4f, 0f, 7.4f, 2.3f, 0f),
            new PuntoHub("muro", "Ver los finales", 12.6f, 0f, 1.6f, 2.6f, Mate.PI * 0.5f),
            new PuntoHub("vip", "Opciones de la noche", 10.7f, VipAlto, -5.7f, 1.7f, Mate.PI),
            new PuntoHub("chela", "Pedir una chela", -10.3f, 0f, 4.6f, 1.2f, -Mate.PI * 0.5f),
            new PuntoHub("piscola", "Pedir una piscola", -10.3f, 0f, 2.6f, 1.2f, -Mate.PI * 0.5f),
            new PuntoHub("cachipun", "Jugarle al bartender la siguiente", -10.3f, 0f, 0.6f, 1.2f, -Mate.PI * 0.5f),
            new PuntoHub("agua", "Pedir agua", -10.3f, 0f, -1.4f, 1.2f, -Mate.PI * 0.5f),
            new PuntoHub("practica_cornetes", "Practicar cornetes", -8.05f, 0f, 7f, 1.5f, 0f),
            new PuntoHub("practica_beerpong", "Practicar beerpong", -7f, 0f, -1.9f, 1.4f, -Mate.PI * 0.5f),
            new PuntoHub("practica_reja", "Practicar la reja", -11.8f, 0f, 7.8f, 1.5f, 0f),
            new PuntoHub("dj", "Cambiar la música", 0.9f, TarimaAlto, 8.3f, 1.4f, Mate.PI),
            new PuntoHub("bano", "Pasar al baño", 5.7f, 0f, -6.2f, 1.4f, Mate.PI),
            new PuntoHub("puerta", "Listo para salir", 0f, 0f, -7.8f, 2.4f, Mate.PI),
        };

        /// <summary>Los 12 easter eggs. El último solo se ve cuando ya saliste con los 24 amigos (mensaje "perfil").</summary>
        public static readonly HuevoHub[] Huevos =
        {
            new HuevoHub("patente", "La patente", "Pintada con plumón negro. Es un documento legal. Con lluvia, menos.", -5.4f, 1.5f, 8.95f, 0f),
            new HuevoHub("abejas", "La película de las abejas", "Lleva seis horas puesta en el VIP. Nadie la pidió. Nadie la sacó.", 13.95f, 2.1f, -6.6f, Mate.PI * 0.5f, 2.5f),
            new HuevoHub("maximini", "Maximini", "Firme arriba de los casilleros, cuidando la salida. Hizo el saludo o se movió la luz.", 12.9f, 2.2f, 8.65f, 0f, 1.6f),
            new HuevoHub("foto_banca", "Una banca", "Una foto de una banca vacía. Atrás dice: \"skip cutscene\".", 13.95f, 1.6f, -2.6f, Mate.PI * 0.5f, 1.8f),
            new HuevoHub("encuesta", "La encuesta", "¿Cande el viernes? Sí: 9. No: 2. Pepo: 14.", -4.2f, 1.6f, -8.95f, Mate.PI, 1.8f),
            new HuevoHub("helado", "El helado", "En el piso, intacto. Dicen que si nadie mira, Tala.", 10.2f, 0f, -0.9f, 0f, 1.3f),
            new HuevoHub("falta_1", "Falta 1", "El cartel dice \"Falta 1\". Lleva ahí desde que abrió la disco.", -13.95f, 1.8f, -4.4f, -Mate.PI * 0.5f, 1.8f),
            new HuevoHub("contacto", "El contacto", "Una servilleta: \"Llama de parte de Pedro. No digas de qué\".", 8f, 1.05f, -1.4f, 0f, 1.5f),
            new HuevoHub("mayonesa", "Mayonesa", "Entre el pisco y la bebida hay un tarro de mayonesa. Alguien le puso nombre.", -13.4f, 1.3f, 4.4f, -Mate.PI * 0.5f, 1.7f),
            new HuevoHub("bulla", "La radio", "Una radio chica atrás del parlante. Está dando el partido. Es una repetición, pero igual gritan.", 4.1f, 0.4f, 8.6f, 0f, 1.6f),
            new HuevoHub("barra", "Arriba de la barra", "El bartender hizo como que no vio nada.", -11.25f, 1.1f, 1.5f, Mate.PI * 0.5f, 4.2f, "barra"),
            new HuevoHub("corona", "Los 24", "Hay una corona colgando de la bola disco. Te estaba esperando.", 0f, 3.2f, 0.6f, 0f, 2f),
        };
        public static int Huevo(string id) { for (int i = 0; i < Huevos.Length; i++) if (Huevos[i].Id == id) return i; return -1; }

        /// <summary>De local a mundo. centro = Lugar "candelaria".Pos.</summary>
        public static V3 AMundo(V2 centro, V3 local) { return new V3(centro.X + local.X, Piso + local.Y, centro.Z + local.Z); }
        public static V3 ALocal(V2 centro, V3 mundo) { return new V3(mundo.X - centro.X, mundo.Y - Piso, mundo.Z - centro.Z); }
        /// <summary>true si ese punto del mundo está adentro de la disco.</summary>
        public static bool Adentro(V2 centro, V3 mundo) { return mundo.Y < Piso + Alto + 5f && mundo.Y > Piso - 5f && mundo.X > centro.X - MedioX - 1f && mundo.X < centro.X + MedioX + 1f && mundo.Z > centro.Z - MedioZ - 1f && mundo.Z < centro.Z + MedioZ + 1f; }
        public static bool EnPuerta(V3 local) { return local.X >= PuertaX0 && local.X <= PuertaX1 && local.Z >= PuertaZ0 && local.Z <= PuertaZ1; }
        public static bool EnPista(V3 local) { return local.X >= PistaX0 && local.X <= PistaX1 && local.Z >= PistaZ0 && local.Z <= PistaZ1; }
        /// <summary>Índice del punto con E más cercano, o -1.</summary>
        public static int Cerca(V3 local) { int r = -1; float md = 1e9f; for (int i = 0; i < Puntos.Length; i++) { float d = V3.Dist(local, Puntos[i].Pos); if (d <= Puntos[i].Radio && d < md) { md = d; r = i; } } return r; }
        /// <summary>true si el cuerpo está parado arriba de la barra.</summary>
        public static bool SobreBarra(V3 l) { return l.Y > 0.9f && l.X > -11.95f && l.X < -10.55f && l.Z > -2.9f && l.Z < 5.9f; }
        public static int Punto(string id) { for (int i = 0; i < Puntos.Length; i++) if (Puntos[i].Id == id) return i; return -1; }
    }
}
