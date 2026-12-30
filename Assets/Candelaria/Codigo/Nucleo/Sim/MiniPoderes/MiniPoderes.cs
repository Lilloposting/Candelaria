using System.Collections.Generic;

namespace Cande
{
    public enum Mini : byte
    {
        Ninguno, Enorme, Musculoso, Obeso, SinAmigos, Lloroso, Imparable, Rueda, Stickers, Cerro, Touch, Caminante,
        Foto, Empanizado, Mullet, Compas, Nel, A50, Tren, Piscola, UltimaHora, LlegoEn5, Pez, Guantes, Linea8
    }

    /// <summary>El mini poder de un amigo: siempre está, no se aprieta. Lo usa la sala para las reglas y la vista para el porte del monito y la tarjeta.</summary>
    public sealed class MiniPoder
    {
        public string Id = "", Nombre = "", Descripcion = ""; public Mini Cual;
        /// <summary>Porte del monito respecto del normal. Solo dibujo, salvo Radio.</summary>
        public float EscalaAlto = 1f, EscalaAncho = 1f;
        /// <summary>Radio del cuerpo en metros: más grande, más fácil de alcanzar.</summary>
        public float Radio = Reglas.Radio;
        /// <summary>Multiplica la vida máxima, y a cuánta distancia lo ven.</summary>
        public float Vida = 1f, Visible = 1f;
        /// <summary>Segundos entre una vez y la siguiente (0 = siempre está).</summary>
        public float Espera;
        /// <summary>Los amigos de la máquina lo dejan para el final al elegir a quién seguir.</summary>
        public bool NoLoSiguen;
    }

    /// <summary>Los 24, por id de ficha, y todos sus números. Los que cambian la física (rodar, cerro, trepar) están en Reglas porque también los usa la predicción del cliente. Docs/MINIPODERES.md los explica.</summary>
    public static class MiniPoderes
    {
        /// <summary>Entre todos los mini poderes juntos, la velocidad nunca se multiplica fuera de este rango.</summary>
        public const float VelMin = 0.6f, VelMax = 1.4f;

        // prato
        public const float EnormeAguanta = 0.25f, EnormeJefa = 0.7f, EnormePila = 5f, EnormeCorre = 4.6f, EnormeChoque = 6f, EnormeDano = 8f, EnormeEspera = 4f, EnormeTapa = 0.5f, EnormeTapaRadio = 2.4f;
        // pablo
        public const float MusculoFuerza = 1.6f, MusculoPila = 4f, MusculoBota = 3f;
        // tala
        public const float ObesoRebote = 5f, ObesoAguanta = 0.2f, ObesoJefa = 0.55f, LataRadio = 5f, LataLento = 0.6f, LataJefa = 0.8f, LataParte = 1.5f;
        // ian
        public const float SoloRadio = 20f, SoloVel = 1.12f, SoloVisible = 0.6f, SoloOlvido = 9f, ConoTarda = 20f, ConoEspera = 45f, ConoCelos = 8f;
        // abdo
        public const float LlantoDura = 6f, LlantoCharco = 1.5f, LlantoCharcoDura = 12f, PenaRadio = 8f, PenaDura = 2f, ConsueloRadio = 1.8f, ConsueloVida = 8f, LlantoAmigo = 25f;
        // lillo
        public const float RabiaGolpe = 25f, RabiaBotada = 25f, RabiaAmigo = 15f, RabiaBaja = 3f, RabiaDura = 8f, RabiaVel = 1.25f, RabiaDano = 0.6f, RabiaFuerza = 2f, RabiaExtra = 12f;
        public const float RegadorDura = 4f * Mate.PI / Reglas.GiroVel, RegadorRadio = 3.6f, RegadorDano = 10f, ChorroCuradera = 70f, ChorroAlcance = 4.5f, ChorroGasta = 7f, ChorroEspera = 1.3f;
        // valde
        public const float BoloDano = 14f, BoloEspera = 3f, ChuzaRadio = 25f, ChuzaPila = 15f, ChoqueRapidez = 6.5f, BolaVisible = 1.8f; public const int Chuza = 3;
        // palacios
        public const float StickerDura = 2.5f, StickerLento = 0.55f;
        // risv
        public const float CerroRadio = 6f, CerroDura = 4f, CerroFrase = 25f;
        // maluk
        public const float TouchTarda = 2f;
        // jadre
        public const float FotoRadio = 10f, FotoCiega = 6f, FotoDura = 1.5f;
        // tfer
        public const float CostraDura = 25f, CostraDano = 0.5f;
        // kevin
        public const float MulletRadio = 1.9f, MulletDano = 8f, MulletFuerza = 5f;
        // tuto
        public const float CompasRadio = 6f, CompasVel = 1.08f;
        // facuse
        public const float NelFrente = 1.3f, NelRebote = 5f;
        // ilabaca
        public const float A50Radio = 9f, A50Dano = 8f, A50Aturde = 1.1f, A50Bateria = 0.5f, A50Vuelve = 1.2f;
        // vicho
        public const float TrenRadio = 2.8f, TrenVel = 1.12f, TrenPila = 0.5f, TrenRapidez = 3.5f, TrenSuelta = 3.4f, TrenPegado = 1.3f, TrenAfloja = 0.96f;
        // pascal
        public const float PiscolaSuelo = 0.6f, PiscolaDura = 1.5f;
        // oriol
        public const float NoticiaRadio = 80f, NoticiaDura = 15f, NoticiaVel = 1.2f, NoticiaRevive = 0.5f;
        // pepo
        public const float PepoLejos = 45f, PepoTarda = 5f, PepoSinPeligro = 12f, PepoFalla = 0.2f, PepoReintenta = 8f; public const int PepoIntentos = 14;
        // pedro
        public const float PezRadio = 12f, PezVel = 1.15f, PezDura = 3f, PezMarca = 5f;
        // camilo
        public const float GuantesSerie = 5f, GuantesFuerza = 11f, GuantesSuelo = 2f, GuantesDano = 20f;
        // cleme
        public const float LineaRadio = 3f, LineaAnda = 1.2f, LineaVel = 0.85f, LineaDano = 0.75f, LineaRebote = 4.5f, LineaJefa = 10f;

        static readonly MiniPoder nadie = new MiniPoder();
        static readonly List<MiniPoder> todos = new List<MiniPoder>
        {
            // los que pidió el dueño
            new MiniPoder { Id = "prato", Cual = Mini.Enorme, Nombre = "Enorme", Descripcion = "Nadie lo bota a empujones y corriendo pasa por encima. Tapa a los que van detrás, pero se ve de lejos.", EscalaAlto = 1.25f, EscalaAncho = 1.28f, Radio = 0.5f, Visible = 1.35f },
            new MiniPoder { Id = "pablo", Cual = Mini.Musculoso, Nombre = "Musculoso", Descripcion = "Empuja 60% más fuerte y las bota, lleva a un amigo solo y sin ponerse lento, y trepa como si nada.", EscalaAlto = 1.08f, EscalaAncho = 1.12f, Radio = 0.4f },
            new MiniPoder { Id = "tala", Cual = Mini.Obeso, Nombre = "Obeso y no para de hablar", Descripcion = "30% más de vida y los empujones le rebotan. Si se queda conversando, a las enemigas les da lata y se ponen lentas.", EscalaAlto = 0.98f, EscalaAncho = 1.36f, Radio = 0.5f, Vida = 1.3f },
            new MiniPoder { Id = "ian", Cual = Mini.SinAmigos, Nombre = "No tiene amigos", Descripcion = "Solo, corre 12% más y las enemigas lo olvidan. Al rato lo adopta un cono, que aguanta un golpe por él.", EscalaAlto = 0.96f, EscalaAncho = 1.06f, Visible = 1f, Espera = ConoEspera, NoLoSiguen = true },
            new MiniPoder { Id = "abdo", Cual = Mini.Lloroso, Nombre = "Lloroso", Descripcion = "Si le pegan o cae un amigo, llora: charcos que resbalan y a la enemiga más cercana le da pena. Un abrazo lo calma.", Espera = 14f },
            new MiniPoder { Id = "lillo", Cual = Mini.Imparable, Nombre = "Imparable, y waja en círculo", Descripcion = "Los golpes le llenan la rabia: 8 s sin que nada lo bote y pegando doble. Muy curado pelea a chorros, y si se va de waja, riega en círculo." },
            new MiniPoder { Id = "valde", Cual = Mini.Rueda, Nombre = "Rueda", Descripcion = "Corriendo agachado se hace bolita: vuela en bajada, bota como bolos y le cuesta doblar.", EscalaAlto = 0.95f, EscalaAncho = 1.28f, Radio = 0.46f },
            // los que salieron del chat
            new MiniPoder { Id = "palacios", Cual = Mini.Stickers, Nombre = "Sesenta stickers", Descripcion = "La que le pega queda con la cara tapada de stickers: camina a ciegas y lento 2,5 s.", EscalaAlto = 0.96f, EscalaAncho = 1.1f, Espera = 15f },
            new MiniPoder { Id = "risv", Cual = Mini.Cerro, Nombre = "¿Cerro ahora?", Descripcion = "En subida corre 25% más sin cansarse; en pasto y tierra, la mitad de eso. Trepa muros de un envión y contagia a los que van con él.", EscalaAlto = 0.97f, EscalaAncho = 1.06f },
            new MiniPoder { Id = "maluk", Cual = Mini.Touch, Nombre = "Me atrasé un touch", Descripcion = "El empujón le llega 2 s tarde. Si alcanza a sentarse, trepar o subirse a un auto, se salva.", EscalaAlto = 0.96f, EscalaAncho = 1.08f, Espera = 8f },
            new MiniPoder { Id = "beals", Cual = Mini.Caminante, Nombre = "Al Apumanque caminando", Descripcion = "Caminando es imparable: 30% más rápido, bien derechito y nunca se tropieza." },
            new MiniPoder { Id = "jadre", Cual = Mini.Foto, Nombre = "Nuevo icono del grupo", Descripcion = "Alguien se cae cerca y saca la foto antes de pensar: el flash deja a las enemigas viendo estrellas.", EscalaAncho = 0.9f, Espera = 12f },
            new MiniPoder { Id = "tfer", Cual = Mini.Empanizado, Nombre = "Empanizado", Descripcion = "Al pararse de una caída queda con costra: el próximo golpe duele la mitad y no lo bota.", EscalaAlto = 1.07f, EscalaAncho = 0.97f },
            new MiniPoder { Id = "kevin", Cual = Mini.Mullet, Nombre = "Mullet con atraso", Descripcion = "El pelo llega después que la cabeza: latigazo a la que se le pegue por la espalda. Womp womp.", Espera = 9f },
            new MiniPoder { Id = "tuto", Cual = Mini.Compas, Nombre = "Marca el paso", Descripcion = "Camina a bombo y caja: los que van a 6 m se enderezan y avanzan 8% más rápido. Si él se cae, se desarma la banda.", EscalaAlto = 1.05f, EscalaAncho = 1.14f, Radio = 0.42f },
            new MiniPoder { Id = "facuse", Cual = Mini.Nel, Nombre = "Nel", Descripcion = "El primer golpe de frente lo para con la palma. No le duele, no se mueve y la que pegó rebota.", EscalaAlto = 0.9f, EscalaAncho = 1.08f, Espera = 20f },
            new MiniPoder { Id = "ilabaca", Cual = Mini.A50, Nombre = "El A50 no se muere", Descripcion = "Cuando lo botan, el celular sale volando, le pega a la más cercana y vuelve solo a su mano. La batería le dura el doble.", EscalaAlto = 1.05f, EscalaAncho = 0.95f, Espera = 10f },
            new MiniPoder { Id = "vicho", Cual = Mini.Tren, Nombre = "Yo te llevo", Descripcion = "Corriendo arma un trencito: él y los que van detrás avanzan 12% más rápido y gastan la mitad de pila. Si se cae, se cae el primero.", EscalaAncho = 0.94f },
            new MiniPoder { Id = "pascal", Cual = Mini.Piscola, Nombre = "La piscola no se bota", Descripcion = "El vaso queda siempre derecho: nunca suelta lo que lleva en las manos, se para 40% antes y cada trago le dura más.", EscalaAlto = 1.07f, EscalaAncho = 1.14f, Radio = 0.42f },
            new MiniPoder { Id = "oriol", Cual = Mini.UltimaHora, Nombre = "¡ÚLTIMA HORA!", Descripcion = "Cae un amigo y corre a cubrir la noticia: 20% más rápido hacia él, todos ven dónde está y lo levanta antes.", EscalaAlto = 1.09f, EscalaAncho = 0.98f },
            new MiniPoder { Id = "pepo", Cual = Mini.LlegoEn5, Nombre = "Llego en 5", Descripcion = "Si se queda atrás y se agacha quieto, se borra y a los 5 s sale de un arbusto al lado del grupo. A veces sale en otra cuadra.", EscalaAlto = 0.97f, EscalaAncho = 1.08f, Espera = 60f },
            new MiniPoder { Id = "pedro", Cual = Mini.Pez, Nombre = "El pez avisa", Descripcion = "Su pez nada hacia la enemiga más cercana. Si una se acerca da vueltas: queda marcada y Pedro aprieta el paso.", EscalaAlto = 0.93f, Espera = 10f },
            new MiniPoder { Id = "camilo", Cual = Mini.Guantes, Nombre = "Guantes de 14 onzas", Descripcion = "Cada tercer empujón seguido es un gancho: suena la campana y sale girando.", EscalaAncho = 1.08f },
            new MiniPoder { Id = "cleme", Cual = Mini.Linea8, Nombre = "Línea de 8", Descripcion = "Si camina con dos o más al lado se arma la línea: a nadie lo botan y la que choca rebota. Van más lento.", EscalaAlto = 1.06f, EscalaAncho = 0.95f }
        };
        static readonly Dictionary<string, MiniPoder> porId = Indexar();
        static Dictionary<string, MiniPoder> Indexar() { Dictionary<string, MiniPoder> d = new Dictionary<string, MiniPoder>(); foreach (MiniPoder p in todos) d[p.Id] = p; return d; }

        public static IList<MiniPoder> Todos { get { return todos; } }
        /// <summary>El de esa ficha. Nunca null: una ficha sin mini poder recibe uno neutro (porte 1, sin nombre).</summary>
        public static MiniPoder De(string fichaId) { MiniPoder p; return fichaId != null && porId.TryGetValue(fichaId, out p) ? p : nadie; }
        /// <summary>Para la vista: Valde va hecho bolita. Se deduce de lo que ya viaja por la red.</summary>
        public static bool Rodando(string fichaId, Marca marcas, Estado pose, float rapidez) { return De(fichaId).Cual == Mini.Rueda && pose == Estado.DePie && (marcas & Marca.Agachado) != 0 && rapidez > Reglas.Agachado * 1.6f; }
    }
}
