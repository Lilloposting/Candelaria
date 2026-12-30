using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Lo que se hace con el celular además del Uber y el mapa: el casino en dólares, prestar dólares, llamar (para despertar al que cabecea o encontrar un teléfono perdido), Instagram y Tinder.
    /// Los dólares no sirven para nada fuera del casino. Las citas están en ModuloCelular.Citas.cs.
    /// </summary>
    public sealed partial class ModuloCelular : Modulo
    {
        public const float EntreJuegos = 1.5f, EntreAlivios = 20f, Alivio = 1.5f, BateriaJuego = 0.4f, BateriaLlamada = 2f, EntreLlamadas = 6f, EntreTonos = 1.5f, Suena = 2.5f, AppGasta = 0.12f, AppDura = 20f; public const int LlamadasMax = 3, PrestamoDePablo = 300;

        /// <summary>Estado del celular de una persona.</summary>
        sealed class Linea
        {
            public float TJuego = -99f, TAlivio = -99f, TLlamada = -99f, TPrestamo = -99f, App; public bool PidioDolares, Millonario, Retiro;
            public bool Vuela; public float TVuelo, Cae, Auto; public int Apuesta;       // avioncito
            public int VecesDespertado; public readonly Dictionary<int, float> Llamo = new Dictionary<int, float>();       // a quién llamó y cuándo
            // citas
            public float TLike = -99f, Intenso, Castigo, TMina, TPregunta; public int Charlas, Ronda, Puntos, Cita = -1; public string App2 = "", Mina = "", MinaId = ""; public readonly int[] Orden = new int[3]; public int Pregunta = -1, Usada = -1; public readonly HashSet<string> Queridos = new HashSet<string>();
        }
        sealed class Llamada { public Monito De, A; public float T; }

        readonly Dictionary<int, Linea> lineas = new Dictionary<int, Linea>(); readonly List<Llamada> llamadas = new List<Llamada>(); float tPablo;

        protected override void AlConectar() { S.AlMensaje += AlMensaje; S.AlTerminar += Colgar; }
        /// <summary>Se le acabó la noche con el avión en el aire: se cae ahí mismo. La sala avisa a AlTerminar antes de volverlo fantasma, así que todavía le llega.</summary>
        void Colgar(Monito m) { Linea l; if (S.Fase == Fase.Run && lineas.TryGetValue(m.Id, out l) && l.Vuela) Caer(m, l, Math.Min(Casino.Avion(l.TVuelo), l.Cae)); }
        public override void IniciarRun()
        {
            Limpiar(); tPablo = S.Azar.Entre(50f, 90f);
            foreach (Monito m in S.Monitos) { m.Dolares = m.Ficha.Id == "pablo" ? Casino.CaletaDePablo : 0; if (m.Dolares > 0) S.Toast(m, "Tienes " + AyudaOla2.Dolares(m.Dolares) + ". No sirven para nada", 0); }
        }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { lineas.Clear(); llamadas.Clear(); citas.Clear(); }
        Linea De(Monito m) { Linea l; if (!lineas.TryGetValue(m.Id, out l)) lineas[m.Id] = l = new Linea(); return l; }

        void AlMensaje(int slot, MensajeCliente x)
        {
            if (S.Fase != Fase.Run) return; Monito m = S.MonitoDe(slot); if (m == null || m.Fantasma || !m.EnPie) return;
            switch (x.Tipo)
            {
                case "telefono": De(m).App = x.Txt == "" || !m.TieneCelular ? 0f : AppDura; break;
                case "casino": EnCasino(m, x); break;
                case "llamar": Llamar(m, x.A); break;
                case "like": case "swipe": Gustar(m, x.Tipo == "like", x.A != 0, x.Txt); break;
                case "contestar": Contestar(m, x.A); break;
            }
        }

        // ---------- casino ----------
        void Decir(Monito m, string que, string dato, int neto = 0) { AyudaOla2.Telefono(S, m, "casino|" + que + "|" + dato, m.Dolares, neto); }
        bool No(Monito m, string porQue) { Decir(m, "aviso", porQue); return false; }
        bool Puede(Monito m)
        {
            if (!m.TieneCelular) { S.Toast(m, "Sin celular no hay casino", 2); return false; }
            return m.Bateria < 1f ? No(m, "Sin batería") : m.Cargando != 0 ? No(m, "Tienes las manos ocupadas") : m.Mini == "" || No(m, "Ahora no");
        }
        void EnCasino(Monito m, MensajeCliente x)
        {
            if (!Puede(m)) return; Linea l = De(m); l.App = AppDura; int jugada = (int)Math.Round(Mate.Limitar(x.N, -1f, 1e6f));
            switch (x.Txt)
            {
                case "saldo": Decir(m, "saldo", ""); break;
                case "ruleta": if (!Casino.JugadaValida(jugada)) No(m, "Esa jugada no existe"); else if (Apostar(m, l, x.A)) { int n = S.Azar.Entre(0, 37); Cobrar(m, l, "ruleta", n.ToString(), x.A, Casino.Ruleta(n, jugada)); } break;
                case "tragamonedas": if (Apostar(m, l, x.A)) Tragamonedas(m, l, x.A); break;
                case "avion": if (x.A > 0) Despegar(m, l, x.A, x.N); else if (l.Vuela) Bajarse(m, l, Math.Min(Casino.Avion(l.TVuelo), l.Cae)); else Decir(m, "saldo", ""); break;
                case "prestar": Prestar(m, l, x.A, AyudaOla2.DeClave(S, jugada)); break;
                case "pedir": Pedir(m, l); break;
                case "retirar": Retirar(m, l); break;
            }
        }
        bool Apostar(Monito m, Linea l, int a)
        {
            if (l.Vuela) return No(m, "Tienes un avión en el aire"); if (S.Tiempo - l.TJuego < EntreJuegos) return No(m, "Tranquilo, espera un segundo"); if (m.Dolares < Casino.Minimo) return No(m, "No tienes dólares. Pablo tiene");
            if (a < Casino.Minimo) return No(m, "Mínimo " + AyudaOla2.Dolares(Casino.Minimo)); if (a > Casino.Maximo) return No(m, "Máximo " + AyudaOla2.Dolares(Casino.Maximo)); if (a > m.Dolares) return No(m, "No te alcanza");
            l.TJuego = S.Tiempo; m.Dolares -= a; m.Bateria = Math.Max(0f, m.Bateria - BateriaJuego); m.Quieto = 0f; if (S.Tiempo - l.TAlivio >= EntreAlivios) { l.TAlivio = S.Tiempo; S.Despabilar(m, Alivio); } return true;       // la adrenalina despierta un poco, no más que un poco
        }
        void Tragamonedas(Monito m, Linea l, int a) { int p = Casino.Rodillo(S.Azar), q = Casino.Rodillo(S.Azar), r = Casino.Rodillo(S.Azar); Cobrar(m, l, "tragamonedas", Casino.Figuras[p] + "," + Casino.Figuras[q] + "," + Casino.Figuras[r], a, Casino.Traga(p, q, r)); }
        void Cobrar(Monito m, Linea l, string juego, string dato, int apuesta, float por)
        {
            int p = Casino.Paga(apuesta, por); m.Dolares = Math.Min(Casino.Tope, m.Dolares + p); Decir(m, juego, dato, p); if (p <= apuesta) return;
            if (por >= 20f) { S.Visual("confeti", m.Pos + new V3(0, 1.8f, 0), 2f, m.Id); S.Sonido("victoria", m.Pos, 0.7f, 30f); S.Decir(m, "¡SOY MILLONARIO!"); S.Toast(-1, m.Ficha.Nombre + " ganó " + AyudaOla2.Dolares(p) + ". No le sirven de nada", 0); }
            if (m.Dolares < Casino.RetiroMinimo || l.Millonario) return; l.Millonario = true; S.Visual("billetes", m.Pos, 3f, m.Id); S.Sonido("victoria", m.Pos, 1f, 60f); S.Toast(-1, m.Ficha.Nombre + " juntó un millón de dólares. Igual se va a pata", 1); S.Aviso("huevo", m, "millon");
        }
        void Despegar(Monito m, Linea l, int a, float auto) { if (!Apostar(m, l, a)) return; l.Vuela = true; l.TVuelo = 0f; l.Apuesta = a; l.Auto = auto > 1.005f && !float.IsNaN(auto) ? Math.Min(auto, Casino.AvionTope) : 0f; l.Cae = Math.Min(Casino.Caida(S.Azar), Casino.AvionTope + 1f); Decir(m, "avion", "sube"); }
        void Bajarse(Monito m, Linea l, float mult) { l.Vuela = false; Cobrar(m, l, "avion", "cobro:" + AyudaOla2.Mult(mult), l.Apuesta, mult); }
        void Caer(Monito m, Linea l, float mult) { l.Vuela = false; Decir(m, "avion", "cayo:" + AyudaOla2.Mult(mult)); }
        void Volar(Monito m, Linea l, float dt)
        {
            l.TVuelo += dt; float x = Casino.Avion(l.TVuelo);
            if (l.Auto > 0f && l.Auto <= l.Cae && x >= l.Auto) Bajarse(m, l, l.Auto); else if (x >= l.Cae) Caer(m, l, l.Cae); else if (x >= Casino.AvionTope) Bajarse(m, l, Casino.AvionTope);
        }
        void Retirar(Monito m, Linea l)
        {
            if (m.Dolares < Casino.RetiroMinimo) { No(m, "Retiro mínimo: " + AyudaOla2.Dolares(Casino.RetiroMinimo) + ". Te faltan " + AyudaOla2.Dolares(Casino.RetiroMinimo - m.Dolares)); return; }
            if (l.Retiro) { No(m, "Tu próximo retiro se procesa en 3 a 5 años hábiles"); return; }
            l.Retiro = true; m.Dolares -= Casino.RetiroMinimo; S.DarPlata(m, 1); Decir(m, "aviso", "Retiro aprobado. Menos comisión, menos impuesto, menos la comisión del impuesto: 1 luca"); S.Toast(-1, m.Ficha.Nombre + " retiró un millón de dólares. Le llegó 1 luca", 1);
        }
        void Prestar(Monito m, Linea l, int a, Monito b)
        {
            if (S.Tiempo - l.TPrestamo < 1f) return; l.TPrestamo = S.Tiempo; if (b == null || b == m || b.Llego) { No(m, "¿A quién?"); return; } if (a < 1 || a > m.Dolares) { No(m, "No te alcanza"); return; } if (!b.TieneCelular) { No(m, b.Ficha.Nombre + " no tiene celular"); return; }
            m.Dolares -= a; b.Dolares = Math.Min(Casino.Tope, b.Dolares + a); Decir(m, "saldo", ""); Decir(b, "saldo", ""); S.Toast(m, "Le prestaste " + AyudaOla2.Dolares(a) + " a " + b.Ficha.Nombre, 0); S.Toast(b, m.Ficha.Nombre + " te prestó " + AyudaOla2.Dolares(a) + ". Son para apostar nomás", 1);
        }
        void Pedir(Monito m, Linea l)
        {
            Monito p = null; foreach (Monito x in S.Monitos) if (x.Ficha.Id == "pablo" && !x.Fantasma) p = x; if (p == m) { No(m, "Pablo eres tú"); return; } if (p == null || !p.EnPie) { No(m, "Pablo no contesta"); return; }
            if (l.PidioDolares) { No(m, "Pablo: \"ya te presté, está anotado\""); return; }
            if (p.Jugador >= 0) { l.PidioDolares = true; AyudaOla2.Telefono(S, p, "WhatsApp|" + m.Ficha.Nombre + "|¿Me prestas dólares pal casino?"); return; }
            if (p.Dolares < PrestamoDePablo) { No(m, "Pablo: \"media caída, me quedé sin nada\""); return; }
            l.PidioDolares = true; p.Dolares -= PrestamoDePablo; m.Dolares += PrestamoDePablo; Decir(m, "saldo", ""); S.Decir(p, "Te presto, pero queda anotado"); S.Toast(m, "Pablo te prestó " + AyudaOla2.Dolares(PrestamoDePablo), 1);
        }
        /// <summary>Si a Pablo lo maneja la máquina, de vez en cuando le tienta una jugada y lo cuenta.</summary>
        void PabloApuesta(float dt)
        {
            tPablo -= dt; if (tPablo > 0f) return; tPablo = S.Azar.Entre(70f, 130f); foreach (Monito m in S.Monitos) if (m.Ficha.Id == "pablo" && !AyudaOla2.EsJugador(m) && m.EnPie && !m.Fantasma && AyudaOla2.ConCelular(m, 5f) && m.Dolares >= 200)
                { int antes = m.Dolares; Linea l = De(m); if (!Apostar(m, l, 200)) return; Tragamonedas(m, l, 200); S.Decir(m, m.Dolares > antes ? "Buy high, sell higher" : m.Dolares == antes ? "Salí empatado, o sea gané" : S.Azar.Prob(0.5f) ? "Media caída, pero es largo plazo" : "Eso era un arbitraje"); return; }
        }

        // ---------- llamar ----------
        void Avisar(Monito m, Monito a, string estado) { AyudaOla2.Telefono(S, m, "llamada|" + a.Ficha.Nombre + "|" + estado, AyudaOla2.Clave(a)); }
        void Llamar(Monito m, int clave)
        {
            Monito a = AyudaOla2.DeClave(S, clave); Linea l = De(m); if (a == null || a == m) { AyudaOla2.Telefono(S, m, "llamada||no_contesta", clave); return; }
            if (!AyudaOla2.ConCelular(m, BateriaLlamada)) { Avisar(m, a, "no_puedes"); S.Toast(m, m.TieneCelular ? "No te queda batería para llamar" : "Sin celular no puedes llamar", 2); return; }
            float t; if (S.Tiempo - l.TLlamada < EntreTonos || l.Llamo.TryGetValue(a.Id, out t) && S.Tiempo - t < EntreLlamadas) { Avisar(m, a, "ocupado"); return; } l.TLlamada = l.Llamo[a.Id] = S.Tiempo; m.Bateria -= BateriaLlamada; string cel = Cosas.Celular + ":" + a.Ficha.Id;
            if (a.TieneItem(cel) && a.Mov.Estado != Estado.Adentro) { if (a.Bateria <= 0f) { Avisar(m, a, "sin_bateria"); return; } Avisar(m, a, "suena"); llamadas.Add(new Llamada { De = m, A = a }); if (a.EnPie) { Avisar(a, m, "entra"); } return; }
            // lo tiene otro, o está botado: suena donde esté
            foreach (Monito o in S.Monitos) if (o != a && o.TieneItem(cel) && !o.Fantasma) { Sonar(o); Avisar(m, a, "contesta"); S.Decir(o, "¿Aló? No, " + a.Ficha.Nombre + " perdió el celular"); S.Toast(o, "Está sonando el celular de " + a.Ficha.Nombre, 0); return; }
            for (int i = 0; i < S.Objetos.Count; i++) { Objeto o = S.Objetos[i]; if (o.Borrar || o.Tipo != TipoObjeto.Item || o.Item != cel) continue; Sonar(o); o.Marcar(Marca.Brillo, true); Avisar(m, a, "sin_celular"); S.Toast(m, "Suena botado en el suelo " + AyudaOla2.Hacia(m.Pos, o.Pos), 1); return; }
            Avisar(m, a, "sin_celular");
        }
        void Sonar(Entidad e) { S.Sonido("celular", e.Pos, 1f, 40f); S.Visual("notas", e.Pos + new V3(0, 0.6f, 0), 1f, e.Id); S.Aviso("ruido", e, "14"); }
        void Sonando(Llamada c)
        {
            Monito a = c.A, m = c.De; if (!AyudaOla2.Cabecea(a)) { if (a.EnPie) { Avisar(m, a, "contesta"); if (!AyudaOla2.EsJugador(a)) S.Decir(a, S.Azar.Prob(0.5f) ? "¿Aló? ¿Dónde están?" : "Voy en 5"); } else Avisar(m, a, "no_contesta"); return; }
            Linea l = De(a); if (l.VecesDespertado >= LlamadasMax) { Avisar(m, a, "no_contesta"); S.Toast(m, a.Ficha.Nombre + " puso el celular en silencio", 2); return; }
            l.VecesDespertado++; S.Despertar(a, m); a.Quieto = 0f; S.Aviso("espabilo", a, "llamada"); Avisar(m, a, "desperto"); S.Toast(a, "Te despertó la llamada de " + m.Ficha.Nombre, 1); S.Decir(a, "¡No estaba durmiendo!");
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            for (int i = llamadas.Count - 1; i >= 0; i--) { Llamada c = llamadas[i]; float antes = c.T; c.T += dt; if ((int)(antes / 0.9f) != (int)(c.T / 0.9f) || antes == 0f) Sonar(c.A); if (c.T < Suena) continue; llamadas.RemoveAt(i); Sonando(c); }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; Linea l; if (m.Fantasma || !lineas.TryGetValue(m.Id, out l)) continue; if (l.Vuela) Volar(m, l, dt);
                if (l.App > 0f) { l.App -= dt; m.Bateria = Math.Max(0f, m.Bateria - AppGasta * dt); } Enamorarse(m, l, dt);
            }
            PabloApuesta(dt); TickCitas(dt);
        }
    }
}
