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

    /// <summary>
    /// Medidas del interior de Candelaria. Las usan IGUAL MundoConHub (choques y pisos) y SistemaHub (lo que se ve): si algo se mueve, se mueve aquí.
    /// La sala es una caja de 28 x 18 m bajo el pueblo, en el mismo x/z de Candelaria.
    ///
    ///   norte (+Z)   reja | combos | tarima del DJ | casilleros
    ///   oeste (-X)   barra         | pista         | muro de fotos      este (+X)
    ///   sur   (-Z)   guardarropía  | puerta        | VIP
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
            // columnas de la pista
            new CajaHub("columna", -5.75f, -4.35f, -5.05f, -3.65f, 0f, Alto), new CajaHub("columna", 5.05f, -4.35f, 5.75f, -3.65f, 0f, Alto),
            new CajaHub("columna", -5.75f, 5.05f, -5.05f, 5.75f, 0f, Alto), new CajaHub("columna", 5.05f, 5.05f, 5.75f, 5.75f, 0f, Alto),
            // mesa de beerpong y mesitas altas
            new CajaHub("beerpong", -8.7f, -3.2f, -7.7f, -0.6f, 0f, 0.78f),
            new CajaHub("mesita", -8.35f, 2.65f, -7.65f, 3.35f, 0f, 1.05f), new CajaHub("mesita", 7.65f, -1.75f, 8.35f, -1.05f, 0f, 1.05f), new CajaHub("mesita", 7.65f, 3.05f, 8.35f, 3.75f, 0f, 1.05f),
        };

        /// <summary>
        /// Los puntos con E. guardarropia, casilleros, muro, vip y barra abren una pantalla en la vista (SistemaHub la abre sola al apretar E cerca:
        /// la sala solo recibe los mensajes elegir / recuerdo / opcion_hub). puerta, dj y las practica_* los atiende la sala.
        /// </summary>
        public static readonly PuntoHub[] Puntos =
        {
            new PuntoHub("guardarropia", "Elegir amigo", -9f, 0f, -5.9f, 2.6f, Mate.PI),
            new PuntoHub("casilleros", "Elegir recuerdo", 9.4f, 0f, 7.4f, 2.3f, 0f),
            new PuntoHub("muro", "Ver los finales", 12.6f, 0f, 1.6f, 2.6f, Mate.PI * 0.5f),
            new PuntoHub("vip", "Opciones de la noche", 10.7f, VipAlto, -5.7f, 1.7f, Mate.PI),
            new PuntoHub("barra", "Practicar minijuegos", -10.1f, 0f, 1.5f, 1.8f, -Mate.PI * 0.5f),
            new PuntoHub("practica_cornetes", "Practicar cornetes", -8.05f, 0f, 7f, 1.5f, 0f),
            new PuntoHub("practica_beerpong", "Practicar beerpong", -7f, 0f, -1.9f, 1.4f, -Mate.PI * 0.5f),
            new PuntoHub("practica_reja", "Practicar la reja", -11.8f, 0f, 7.8f, 1.5f, 0f),
            new PuntoHub("dj", "Cambiar la música", 0f, TarimaAlto, 8.3f, 1.5f, Mate.PI),
            new PuntoHub("puerta", "Salir a la calle", 0f, 0f, -7.8f, 2.4f, Mate.PI),
        };

        /// <summary>De local a mundo. centro = Lugar "candelaria".Pos.</summary>
        public static V3 AMundo(V2 centro, V3 local) { return new V3(centro.X + local.X, Piso + local.Y, centro.Z + local.Z); }
        public static V3 ALocal(V2 centro, V3 mundo) { return new V3(mundo.X - centro.X, mundo.Y - Piso, mundo.Z - centro.Z); }
        /// <summary>true si ese punto del mundo está adentro de la disco.</summary>
        public static bool Adentro(V2 centro, V3 mundo) { return mundo.Y < Piso + Alto + 5f && mundo.Y > Piso - 5f && mundo.X > centro.X - MedioX - 1f && mundo.X < centro.X + MedioX + 1f && mundo.Z > centro.Z - MedioZ - 1f && mundo.Z < centro.Z + MedioZ + 1f; }
        public static bool EnPuerta(V3 local) { return local.X >= PuertaX0 && local.X <= PuertaX1 && local.Z >= PuertaZ0 && local.Z <= PuertaZ1; }
        public static bool EnPista(V3 local) { return local.X >= PistaX0 && local.X <= PistaX1 && local.Z >= PistaZ0 && local.Z <= PistaZ1; }
        /// <summary>Índice del punto con E más cercano, o -1.</summary>
        public static int Cerca(V3 local) { int r = -1; float md = 1e9f; for (int i = 0; i < Puntos.Length; i++) { float d = V3.Dist(local, Puntos[i].Pos); if (d <= Puntos[i].Radio && d < md) { md = d; r = i; } } return r; }
        public static int Punto(string id) { for (int i = 0; i < Puntos.Length; i++) if (Puntos[i].Id == id) return i; return -1; }
    }
}
