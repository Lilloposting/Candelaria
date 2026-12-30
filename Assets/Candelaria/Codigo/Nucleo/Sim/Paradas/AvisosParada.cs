using System;

namespace Cande
{
    /// <summary>En qué va una misión (Evento.A de "mision"). PorPartir: estás en el lugar y nadie la ha partido. Afuera: te fuiste, la tarjeta se guarda.</summary>
    public enum EstadoMision : byte { EnCurso = 0, Ganada = 1, Perfecta = 2, Perdida = 3, Abandonada = 4, PorPartir = 5, Afuera = 6 }

    /// <summary>
    /// Lo que las paradas le cuentan a la vista. Todo viaja en eventos que ya existen: no hay nada nuevo en la red. Partes del texto separadas por '|'.
    /// </summary>
    public static class AvisosParada
    {
        // todos son TipoEvento.Efecto
        /// <summary>"puerta|id del local", solo a quien cruza: A = índice del LocalInterior al entrar o −1 al salir, B = de cuál viene (−1 = de la calle), N = segundos del fundido.</summary>
        public const string Puerta = "puerta"; public const float Fundido = 0.45f;
        /// <summary>
        /// "mision|parada|qué hacer|hecho|total|marca": A = EstadoMision, B = índice del local o −1, Para = cada uno de los que están ahí (hayan apretado algo o no). Se repite cada 5 s y en cada cambio.
        /// Marca "1" = Pos es el punto adonde le toca ir a esa persona (el más cercano que puede usar); "0" = no hay uno, y Pos es el centro del lugar.
        /// N = segundos que quedan (EnCurso) o segundos para volver a intentarlo (Perdida y Abandonada).
        /// </summary>
        public const string Mision = "mision";
        /// <summary>"sello|parada|título|detalle": A = sellos distintos del grupo, N = segundos del premio (−1 = toda la noche, 0 = sin premio nuevo). Para = quien lo ganó.</summary>
        public const string Sello = "sello";
        /// <summary>"premio|clave|nombre": A = usos que quedan (−1 = no se gasta), N = segundos que quedan (−1 = toda la noche, 0 = se acabó). Para = su dueño.</summary>
        public const string Premio = "premio";
        /// <summary>"racha|1" (en racha) o "racha|2" (noche histórica). Para todos.</summary>
        public const string Racha = "racha";
        /// <summary>"suceso|parada|id": A = 1 empieza / 0 termina, B = índice del local o −1, N = segundos, Pos = dónde.</summary>
        public const string Suceso = "suceso";
        /// <summary>"cortina|id del lugar": A = índice del local, N = 1 abierta … 0 en el suelo (cerrado). Una vez por segundo mientras baja, adentro y en la vereda; mientras está cerrado, cada 3 s en la vereda, y una vez con N = 1 cuando vuelve a abrir.</summary>
        public const string Cortina = "cortina";
        /// <summary>"bandeja|": A = quien la lleva, N = 0 derecha … 1 se cae. Cuatro veces por segundo mientras la llevan.</summary>
        public const string Bandeja = "bandeja";

        public static bool Es(in Evento e, string clave) { return e.Tipo == TipoEvento.Efecto && e.Txt != null && e.Txt.StartsWith(clave, StringComparison.Ordinal) && e.Txt.Length > clave.Length && e.Txt[clave.Length] == '|'; }
        /// <summary>Parte número i de "a|b|c", o "".</summary>
        public static string Parte(string txt, int i) { if (txt == null) return ""; int de = 0; while (i-- > 0) { de = txt.IndexOf('|', de) + 1; if (de == 0) return ""; } int a = txt.IndexOf('|', de); return a < 0 ? txt.Substring(de) : txt.Substring(de, a - de); }
    }
}
