using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Cande
{
    /// <summary>Un minijuego listo para mandar: el texto del evento y lo que la sala necesita para revisar la respuesta.</summary>
    public sealed class JuegoMini
    {
        public string Tipo = "", Titulo = "", Instruccion = "", Dato = "";
        /// <summary>Segundos que dura sí o sí (0 = puede terminar antes).</summary>
        public float Largo;
        /// <summary>En cuántas partes viene el puntaje (tiros, preguntas, empanadas). 0 = continuo.</summary>
        public int Partes;
        public float Fuerza = 1f, Aguante = 1f;
        /// <summary>Beerpong: vasos que metió el rival (-1 = contra un amigo, compara la sala).</summary>
        public int Rival = -1;
        /// <summary>Evento Mini.Txt.</summary>
        public string Txt { get { return Tipo + "|" + Titulo + "|" + Instruccion + "|" + Dato; } }
    }

    /// <summary>La tabla de los doce minijuegos (ENCUENTROS.md, parte 3): tiempos, cortes y base de dificultad. La sala saca el resultado de aquí, nunca de lo que diga el cliente.</summary>
    public static class Minis
    {
        public sealed class Regla { public string Tipo; public float Min, Max, Base; public int Gana, Medias; }
        /// <summary>Título e instrucción antes de partir, resultado antes de contestar, y lo que se espera de más por la red.</summary>
        public const float Entrada = 1f, Salida = 0.8f, Gracia = 3f, Arranca = 1.2f, Holgura = 0.5f;
        public static readonly Regla[] Todos =
        {
            R("cornetes", 3, 35, 56, 45, 0.30f), R("mods", 3, 22, 60, 40, 0.35f), R("banquita", 1, 17, 60, 36, 0.30f), R("beerpong", 4, 32, 50, 25, 0.35f), R("baile", 20, 26, 65, 45, 0.30f), R("scrum", 2, 18, 58, 43, 0.35f),
            R("fondo_blanco", 5, 14, 80, 55, 0.35f), R("mano", 4, 20, 60, 25, 0.35f), R("derecho", 5, 14, 50, 30, 0.30f), R("timbre", 1, 20, 80, 50, 0.35f), R("preguntas", 3, 26, 70, 50, 0.30f), R("empanadas", 20, 24, 60, 30, 0.35f)
        };
        static Regla R(string t, float min, float max, int gana, int medias, float b) { return new Regla { Tipo = t, Min = min, Max = max, Gana = gana, Medias = medias, Base = b }; }
        public static Regla Buscar(string tipo) { foreach (Regla r in Todos) if (r.Tipo == tipo) return r; return null; }
        /// <summary>1 ganó, 0.5 a medias, 0 perdió.</summary>
        public static float Resultado(string tipo, int puntaje) { Regla r = Buscar(tipo); return r == null ? 0f : puntaje >= r.Gana ? 1f : puntaje >= r.Medias ? 0.5f : 0f; }
        /// <summary>Lo mismo, pero el beerpong contra la casa se decide por vasos y no por la tabla.</summary>
        public static float Resultado(JuegoMini j, int puntaje) { if (j.Tipo != "beerpong" || j.Rival < 0) return Resultado(j.Tipo, puntaje); int yo = (int)Math.Round(puntaje * j.Partes / 100.0); return yo > j.Rival ? 1f : yo == j.Rival ? 0.5f : 0f; }
        /// <summary>Lo que saca un amigo de la máquina: nunca se le abre pantalla.</summary>
        public static int DeMaquina(Monito m, Azar az) { return Mate.Limitar((int)(60f + 8f * (m.Ficha.Suerte - 3) - 0.35f * Math.Max(0f, m.Curadera - 50f) + az.Entre(-18f, 18f)), 0, 100); }
        /// <summary>N del evento: ya trae la curadera, la pantalla no la vuelve a sumar.</summary>
        public static float Dificultad(string tipo, float curadera, bool solo, float extra)
        { Regla r = Buscar(tipo); return Mate.Limitar((r != null ? r.Base : 0.3f) + 0.35f * Curado(curadera) + (solo ? -0.10f : 0f) + extra, 0.05f, 0.95f); }
        /// <summary>c de la fórmula: 0 hasta 40 de curadera, 1 con 100.</summary>
        public static float Curado(float curadera) { return Mate.Uno((curadera - 40f) / 60f); }

        /// <summary>
        /// Lo que la sala acepta de una respuesta que llegó a los t segundos de abierta. Antes del mínimo o pasada la hora vale 0;
        /// si el puntaje pide más tiempo del que hubo, se recorta a lo que se podía; los que van por partes se ajustan a la parte más cercana.
        /// </summary>
        public static int Aceptar(JuegoMini j, int puntaje, float t)
        {
            Regla r = Buscar(j.Tipo); if (r == null || t < r.Min + Entrada || t > r.Max + Entrada + Salida + Gracia) return 0;
            int p = Mate.Limitar(puntaje, 0, 100); float jugo = t - Entrada + Holgura; bool entero = jugo >= j.Largo;
            switch (j.Tipo)
            {
                case "banquita": if (!entero) p = Math.Min(p, (int)(59f * jugo / Math.Max(1f, j.Largo))); break;               // despierto = aguantó todos los segundos
                case "timbre": if (!entero) p = Math.Min(p, (int)(60f * jugo / Math.Max(1f, j.Largo))); break;
                case "baile": case "derecho": case "empanadas": if (!entero) p = 0; break;
                case "fondo_blanco": p = Math.Min(p, (int)(14f * jugo)); break;                                                 // la jarra baja 0.14 por segundo
                case "scrum": p = Math.Min(p, (int)(50f + 50f * 0.25f * j.Fuerza * jugo)); break;                               // un empujón bueno cada 0.16 s
                case "cornetes": p = Math.Min(p, (int)(50f + 50f * 2f * j.Fuerza * (float)Math.Ceiling(jugo) / Math.Max(1f, j.Aguante))); break;       // dos cornetes por quite
                case "beerpong": p = Math.Min(p, (int)(100f * (float)Math.Ceiling(jugo) / Math.Max(1, j.Partes))); break;
            }
            if (j.Partes > 0) p = (int)Math.Round(100.0 * Math.Round(p * j.Partes / 100.0) / j.Partes); return p;
        }

        // ---------- cómo se arma el texto de cada uno ----------
        static string N(float v, string f = "0.##") { return v.ToString(f, CultureInfo.InvariantCulture); }
        /// <summary>Ningún texto puede traer los separadores.</summary>
        public static string Limpio(string t) { if (string.IsNullOrEmpty(t)) return ""; return t.IndexOfAny(Malos) < 0 ? t : t.Replace('|', ' ').Replace(';', ',').Replace('/', '-'); }
        static readonly char[] Malos = { '|', ';', '/' };

        public static JuegoMini Cornetes(string rival, int aguante, int fuerza) { return new JuegoMini { Tipo = "cornetes", Titulo = "¡CORNETES!", Instruccion = "A y D esquivan, S se agacha, Espacio pega", Dato = rival + ";" + aguante + ";" + fuerza, Aguante = aguante, Fuerza = fuerza }; }
        public static JuegoMini Mods(string mod, string nombre, int clavadas = 3, int fallos = 3) { return new JuegoMini { Tipo = "mods", Titulo = "Instalando " + nombre, Instruccion = "Espacio justo en el 100%", Dato = mod + ";" + clavadas + ";" + fallos }; }
        public static JuegoMini Banquita(bool codazos) { return new JuegoMini { Tipo = "banquita", Titulo = "La banquita de Abdo", Instruccion = "Espacio de a poquito, sin pelar el ojo", Dato = "15;" + (codazos ? "1" : "0"), Largo = 15f }; }
        public static JuegoMini Beerpong(int aciertosRival, string rival) { return new JuegoMini { Tipo = "beerpong", Titulo = "Beerpong", Instruccion = "Apunta, mantén Espacio y suelta", Dato = "6;4;" + aciertosRival + ";" + rival, Partes = 4, Rival = aciertosRival }; }
        public static JuegoMini Baile(string pose, string sonido = "cumbia") { return new JuegoMini { Tipo = "baile", Titulo = "La pista", Instruccion = "Flechas al ritmo", Dato = sonido + ";24;" + pose, Largo = 24f }; }
        public static JuegoMini Scrum(float fuerza, string rival) { return new JuegoMini { Tipo = "scrum", Titulo = "Scrum contra el COBS", Instruccion = "A y D alternadas, sin patinar. Espacio aguanta", Dato = N(fuerza, "0.00") + ";" + rival, Fuerza = fuerza }; }
        public static JuegoMini FondoBlanco(float dif, string rival) { return new JuegoMini { Tipo = "fondo_blanco", Titulo = "Fondo blanco", Instruccion = "Mantén Espacio para empinar, suelta para bajar", Dato = N(Mate.Mezcla(11f, 8.8f, dif)) + ";" + rival }; }
        public static JuegoMini Mano(string vigila, int sospechas = 3) { return new JuegoMini { Tipo = "mano", Titulo = "Hacer mano", Instruccion = "Mantén Espacio cuando no mire. Después copia el saludo", Dato = vigila + ";" + sospechas }; }
        public static JuegoMini Derecho(bool aliento, string mira) { return new JuegoMini { Tipo = "derecho", Titulo = "Camine derechito", Instruccion = "A y D para no salirte", Dato = "10;3;" + mira + ";" + (aliento ? "1.25" : "1"), Largo = 10f }; }
        public static JuegoMini Timbre(int segundos, bool sujeto, string dueno) { return new JuegoMini { Tipo = "timbre", Titulo = "El que toca el timbre pierde", Instruccion = "Aleja el dedo con el mouse o WASD", Dato = segundos + ";" + (sujeto ? "1" : "0") + ";" + Limpio(dueno), Largo = segundos }; }
        public static JuegoMini Empanadas(string ladron) { return new JuegoMini { Tipo = "empanadas", Titulo = "Las empanadas de Bils", Instruccion = "Palmada a las manos, menos a la de la señora", Dato = "10;22;" + ladron, Largo = 22f, Partes = 10 }; }

        /// <summary>Una pregunta: las correctas van como índices de R (0..2) separados por coma, "*" si vale cualquiera o "=k" si es de memoria.</summary>
        public struct Pregunta { public string Texto, Ok; public string A, B, C; public Pregunta(string t, string ok, string a, string b, string c) { Texto = t; Ok = ok; A = a; B = b; C = c; } }
        public static JuegoMini Preguntas(string titulo, float segundos, float memoria, string texto, IList<Pregunta> ps, Azar az)
        {
            StringBuilder s = new StringBuilder(N(segundos)); s.Append(';').Append(N(memoria)).Append(';').Append(Limpio(texto)); string[] op = new string[3]; int[] orden = { 0, 1, 2 };
            foreach (Pregunta p in ps)
            {
                az.Barajar(orden); op[0] = p.A; op[1] = p.B; op[2] = p.C; s.Append('/').Append(Limpio(p.Texto)).Append(';');
                if (p.Ok[0] == '*' || p.Ok[0] == '=') s.Append(p.Ok); else { bool uno = false; for (int k = 0; k < 3; k++) if (p.Ok.IndexOf((char)('0' + orden[k])) >= 0) { if (uno) s.Append(','); s.Append(k + 1); uno = true; } }
                for (int k = 0; k < 3; k++) s.Append(';').Append(Limpio(op[orden[k]]));
            }
            return new JuegoMini { Tipo = "preguntas", Titulo = titulo, Instruccion = "Contesta con A, S o D", Dato = s.ToString(), Partes = ps.Count };
        }

        /// <summary>El de la barra de la disco: sin apuesta ni premio.</summary>
        public static JuegoMini DePractica(string tipo, Azar az)
        {
            switch (tipo)
            {
                case "cornetes": return Cornetes("choro_copec", 6, 1); case "mods": return Mods("full_vanilla", "Full vanilla"); case "banquita": return Banquita(false); case "beerpong": return Beerpong(2, "anfitrion_after"); case "baile": return Baile("t");
                case "scrum": return Scrum(1.25f, "del_cobs"); case "fondo_blanco": return FondoBlanco(0.3f, "del_cobs"); case "mano": return Mano("segurito"); case "derecho": return Derecho(false, "pacos"); case "timbre": return Timbre(15, false, "Lillo");
                case "preguntas": return BancoPreguntas.Erminio(az); case "empanadas": return Empanadas("beals");
            }
            return null;
        }
    }

    /// <summary>Las preguntas que hacen don Erminio (el chofer) y el portero de la vereda VIP.</summary>
    public static class BancoPreguntas
    {
        static readonly Minis.Pregunta Nietos = new Minis.Pregunta("¿Cuántos nietos tiene, don Erminio?", "*", "Siete", "Ninguno que llame", "Perdí la cuenta"), Memoria = new Minis.Pregunta("¿Cuántos nietos me dijo?", "=1", "Siete", "Ninguno que llame", "Perdí la cuenta");
        static readonly Minis.Pregunta[] Varias =
        {
            new Minis.Pregunta("¿Y la rodilla?", "0", "Ahí, con el frío", "¿Qué rodilla?", "Tengo un after"), new Minis.Pregunta("¿Lo dejo en la bajada, como siempre?", "0", "Como siempre, mijo", "En la Copec", "¿Hay cover?"),
            new Minis.Pregunta("¿Se tomó los remedios?", "0", "Con agüita", "Con piscola", "Setenta treinta"), new Minis.Pregunta("¿Le pongo su música?", "0", "Un tanguito", "Algo pa perrear", "¿Tiene aux?"),
            new Minis.Pregunta("¿Por qué huele a completo?", "0", "Es la colonia", "¿Quiere?", "Fue Beals"), new Minis.Pregunta("¿Y el bastón?", "0", "En el taller", "¿Cuál?", "Lo cambié por una chela"), new Minis.Pregunta("¿A qué hora se acuesta usted?", "0", "A las ocho", "Mañana", "Cuando cierren")
        };
        public static JuegoMini Erminio(Azar az)
        {
            int a = az.Entre(0, Varias.Length), b = (a + az.Entre(1, Varias.Length)) % Varias.Length;
            return Minis.Preguntas("¿Don Erminio?", 4f, 0f, "", new[] { Nietos, Varias[a], Varias[b], Memoria }, az);
        }
        static readonly string[] Apodos = { "Pepo 3", "Tuto 3", "Lillo 3", "Valde 3", "Cleme 3", "Risv 3", "Tala 3", "Beals 3", "Ian 3", "Maluk 3" };
        /// <summary>La lista: cinco apodos, todos con el 3, uno tachado y un +1 de Risv. En el texto de memoria van separados por coma y el que parte con "-" se dibuja tachado.</summary>
        public static JuegoMini Lista(Azar az, float memoria)
        {
            List<string> l = new List<string>(Apodos); az.Barajar(l); string tachado = l[1];
            string texto = l[0] + ", -" + tachado + ", " + l[2] + ", " + l[3] + ", " + l[4] + ", +1 de Risv";
            return Minis.Preguntas("La lista", 5f, memoria, texto, new[] { new Minis.Pregunta("¿Nombre?", "0", l[0], tachado, l[5]), new Minis.Pregunta("¿Qué número eres?", "0,1", "El 3", "El otro 3", "El 4"), new Minis.Pregunta("¿Con quién vienes?", "0", "Con el 3", "Solo, como Ian", "¿Aquí hay cover?") }, az);
        }
    }

    /// <summary>Un minijuego abierto en la pantalla de alguien.</summary>
    public sealed class Sesion
    {
        public Encuentro E; public Monito M; public int Slot, Num, Semilla, Etiqueta; public JuegoMini J; public float N, T;
        /// <summary>Lo que apostó: si lo interrumpen se le devuelve entero.</summary>
        public int Apuesta;
        /// <summary>Lucas ganadas (o perdidas) que se muestran al cerrar.</summary>
        public int Lucas;
        public int Puntaje;
        /// <summary>1 ganó, 0.5 a medias, 0 perdió, -1 interrumpido.</summary>
        public float Resultado = -1f;
        public bool Contestada, Cerrada; public Partida Junto;
        internal float TArranca; internal bool SoltoE; internal bool Estorbada, Resolviendo;
        public bool Gano { get { return Resultado >= 1f; } }
        public bool Interrumpida { get { return Resultado < 0f; } }
    }

    /// <summary>Varios jugando lo mismo a la vez (baile, scrum, familia del Uber, uno contra uno). Se resuelve cuando contestó el último; si los interrumpieron a todos, llega vacía.</summary>
    public sealed class Partida
    {
        public Encuentro E; public readonly List<Sesion> Todas = new List<Sesion>(); public int Etiqueta;
        /// <summary>Amigos de la máquina que también juegan, con el puntaje que les salió.</summary>
        public readonly List<Monito> Maquina = new List<Monito>(); public readonly List<int> Puntos = new List<int>();
        public int Promedio { get { int n = 0, t = 0; foreach (Sesion s in Todas) if (s.Contestada) { t += s.Puntaje; n++; } foreach (int p in Puntos) { t += p; n++; } return n == 0 ? 0 : t / n; } }
        public int Vivas { get { int n = 0; foreach (Sesion s in Todas) if (s.Contestada) n++; return n; } }
    }
}
