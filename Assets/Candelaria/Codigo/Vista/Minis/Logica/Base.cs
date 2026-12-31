using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande.Minijuegos
{
    /// <summary>Lo que aprieta el jugador en un cuadro. "Baja" es recién apretada. Las posiciones van en el lienzo de 1200 x 660 (y hacia abajo).</summary>
    public struct Mando
    {
        public bool A, D, W, S, Accion, ABaja, DBaja, WBaja, SBaja, AccionBaja, AccionSube, Clic, HayPuntero;
        public float MovX, MovY, PunX, PunY;
        public int Lado { get { return (D ? 1 : 0) - (A ? 1 : 0); } }
        public int Alto { get { return (W ? 1 : 0) - (S ? 1 : 0); } }
        /// <summary>Suma los flancos de otro cuadro que todavía no se jugó.</summary>
        internal void Juntar(in Mando m)
        {
            bool a = ABaja || m.ABaja, d = DBaja || m.DBaja, w = WBaja || m.WBaja, s = SBaja || m.SBaja, b = AccionBaja || m.AccionBaja, u = AccionSube || m.AccionSube, c = Clic || m.Clic; float x = MovX + m.MovX, y = MovY + m.MovY;
            this = m; ABaja = a; DBaja = d; WBaja = w; SBaja = s; AccionBaja = b; AccionSube = u; Clic = c; MovX = x; MovY = y;
        }
        internal void Gastar() { ABaja = DBaja = WBaja = SBaja = AccionBaja = AccionSube = Clic = false; MovX = MovY = 0f; }
    }

    /// <summary>Algo que pasó una vez dentro del minijuego: la escena lo convierte en estrellitas, sacudón y sonido.</summary>
    public struct Nota { public string Clave, Txt; public float X, Y, N; }

    /// <summary>Tiempos y cortes de la tabla de ENCUENTROS.md. Quien decide es la sala; aquí solo se usan para mostrar cómo vas.</summary>
    public sealed class Regla
    {
        public readonly string Tipo; public readonly float Minimo, Maximo; public readonly int Gana, Medias;
        Regla(string t, float a, float b, int g, int m) { Tipo = t; Minimo = a; Maximo = b; Gana = g; Medias = m; }
        public static readonly Regla[] Todas =
        {
            new Regla("cornetes", 3, 35, 56, 45), new Regla("mods", 3, 22, 60, 40), new Regla("banquita", 1, 17, 60, 36), new Regla("beerpong", 4, 32, 101, 101), new Regla("baile", 20, 26, 65, 45), new Regla("scrum", 2, 18, 58, 43),
            new Regla("fondo_blanco", 5, 14, 80, 55), new Regla("mano", 4, 20, 60, 25), new Regla("derecho", 5, 14, 50, 30), new Regla("timbre", 1, 20, 80, 50), new Regla("preguntas", 3, 26, 70, 50), new Regla("empanadas", 20, 24, 60, 30)
        };
        public static Regla De(string tipo) { for (int i = 0; i < Todas.Length; i++) if (Todas[i].Tipo == tipo) return Todas[i]; return null; }
    }

    /// <summary>
    /// Un minijuego sin pantalla: recibe teclas, avanza a paso fijo y termina con un puntaje de 0 a 100. No conoce Unity.
    /// Todo lo que depende del azar sale de la semilla y en el mismo orden, juegue como juegue cada uno: dos jugadores con la misma semilla ven lo mismo.
    /// </summary>
    public abstract class MiniJuego
    {
        public const float Paso = 1f / 120f, Ancho = 1200f, Alto = 660f;
        public Regla R; public string Titulo = "", Instruccion = ""; public string[] Dato = new string[0]; public float N, T; public int Semilla, Puntaje; public bool Termino, Arranco;
        /// <summary>La sala compara o promedia tu puntaje con el de otros: solo ella sabe quién ganó. Sale de los datos (ver Comparado) y también si el dato termina en ";junto".</summary>
        public bool Junto;
        /// <summary>Cómo terminó, en dos palabras, para el timbre del final.</summary>
        public string Como = "";
        public readonly List<Nota> Notas = new List<Nota>();
        protected Azar Az; float resto; Mando junta;

        public string Tipo { get { return R.Tipo; } }
        /// <summary>Segundos que quedan, o -1 si el juego no tiene reloj a la vista.</summary>
        public virtual float Queda { get { return R.Maximo - T; } }
        public virtual float Dura { get { return R.Maximo; } }
        /// <summary>El puntaje que saldría si terminara ahora: alimenta el termómetro.</summary>
        public abstract float Marcador { get; }
        /// <summary>1 ganó, 0.5 a medias, 0 perdió.</summary>
        public virtual float Resultado { get { return Puntaje >= R.Gana ? 1f : Puntaje >= R.Medias ? 0.5f : 0f; } }

        /// <summary>
        /// Los que la sala resuelve entre varios: pista, scrum y bandeja siempre; el Uber de don Erminio (la lista del portero y el pedido del McDo son de uno solo); beerpong contra un amigo (aciertos -1); cornetes si el rival es un amigo.
        /// esAmigo dice si ese id es una ficha jugable; sin él, los cornetes se toman como contra un personaje.
        /// </summary>
        public bool Comparado(Func<string, bool> esAmigo)
        {
            switch (Tipo) { case "baile": case "scrum": case "empanadas": return true; case "preguntas": return ((Preguntas)this).DeErminio; case "beerpong": return !((Beerpong)this).RivalSeVe; case "cornetes": return esAmigo != null && esAmigo(((Cornetes)this).Rival); default: return false; }
        }
        /// <summary>null si ese tipo no es de aquí (por ejemplo "reja").</summary>
        public static MiniJuego Crear(string tipo, string titulo, string instruccion, string dato, float n, int semilla)
        {
            MiniJuego j; switch (tipo)
            {
                case "cornetes": j = new Cornetes(); break; case "mods": j = new Mods(); break; case "banquita": j = new Banquita(); break; case "beerpong": j = new Beerpong(); break;
                case "baile": j = new Baile(); break; case "scrum": j = new Scrum(); break; case "fondo_blanco": j = new FondoBlanco(); break; case "mano": j = new Mano(); break;
                case "derecho": j = new Derecho(); break; case "timbre": j = new Timbre(); break; case "preguntas": j = new Preguntas(); break; case "empanadas": j = new Empanadas(); break; default: return null;
            }
            dato = dato ?? ""; bool junto = dato.EndsWith(";junto", StringComparison.Ordinal); if (junto) dato = dato.Substring(0, dato.Length - 6);
            j.R = Regla.De(tipo); j.Titulo = titulo ?? ""; j.Instruccion = instruccion ?? ""; j.Dato = dato.Split(';'); j.Crudo = dato; j.N = Mate.Uno(n); j.Semilla = semilla; j.Az = new Azar(semilla); j.Partir(); j.Junto = junto || j.Comparado(null); return j;
        }
        /// <summary>El texto entero del evento: "tipo|título|instrucción|dato".</summary>
        public static MiniJuego Leer(string txt, float n, int semilla) { string[] p = (txt ?? "").Split(new char[] { '|' }, 4); return Crear(p[0], p.Length > 1 ? p[1] : "", p.Length > 2 ? p[2] : "", p.Length > 3 ? p[3] : "", n, semilla); }

        protected string Crudo = "";
        protected string Texto(int i, string def) { return i < Dato.Length && Dato[i] != "" ? Dato[i] : def; }
        protected float Numero(int i, float def) { float v; return i < Dato.Length && float.TryParse(Dato[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : def; }
        protected float M(float facil, float dificil) { return Mate.Mezcla(facil, dificil, N); }
        protected void Anotar(string clave, float x = 600f, float y = 330f, float n = 1f, string txt = "") { Notas.Add(new Nota { Clave = clave, X = x, Y = y, N = n, Txt = txt }); }
        protected void Acabar(float puntaje, string como) { if (Termino) return; Termino = true; Puntaje = Mate.Limitar((int)Math.Round(puntaje), 0, 100); Como = como; }

        protected abstract void Partir();
        protected abstract void Tick(in Mando m, float dt);
        /// <summary>Alguien te empujó mientras jugabas.</summary>
        public abstract void Empujon();
        public void Avanzar(in Mando m, float dt)
        {
            if (Termino) return; junta.Juntar(m); resto += Mate.Limitar(dt, 0f, 0.1f);
            while (resto >= Paso && !Termino) { resto -= Paso; T += Paso; Tick(junta, Paso); junta.Gastar(); }
        }
        /// <summary>Ya terminó: solo avanzan los relojes que usa el dibujo.</summary>
        public virtual void Reposar(float dt) { }
        /// <summary>La sala cerró antes de que terminara.</summary>
        public void Cortar() { if (Termino) return; Termino = true; Puntaje = Mate.Limitar((int)Marcador, 0, 100); Como = "Se acabó el tiempo"; }
        /// <summary>Se arrancó: pierde con 0.</summary>
        public void Arrancar() { if (Termino) return; Termino = Arranco = true; Puntaje = 0; Como = "Te arrancaste"; }
    }
}
