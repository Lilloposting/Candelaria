using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Instagram y Tinder: likes, match, dos preguntas y, si salió bien, la casa de la mina marcada en el mapa. Todas son inventadas.</summary>
    public sealed partial class ModuloCelular
    {
        public const float EntreLikes = 0.5f, IntensoMax = 10f, BloqueoDura = 25f, EsperaMina = 35f, PreguntaDura = 20f, CitaDura = 240f, CitaCerca = 120f, CitaLejos = 260f; public const int CharlasMax = 2, Rondas = 2;
        /// <summary>Enchufe: esa persona consiguió un Instagram en la disco (en el hub, m.Contactos.Count &gt; 0).</summary>
        public Func<Monito, bool> ConContacto;

        /// <summary>La invitación que quedó en pie: dónde vive y hasta cuándo espera.</summary>
        sealed class Cita { public Monito M; public string App, Nombre; public V3 Pos; public float Queda; public Interactuable Puerta; public Objeto Vela; }
        readonly List<Cita> citas = new List<Cita>();
        public bool Invitado(Monito m) { return CitaDe(m) != null; }
        Cita CitaDe(Monito m) { for (int i = 0; i < citas.Count; i++) if (citas[i].M == m) return citas[i]; return null; }
        public V3 CasaDeCita(Monito m) { Cita c = CitaDe(m); return c != null ? c.Pos : default(V3); }

        static readonly string[] Ellas = { "La del Fernet", "La de la Chaqueta", "La Prima del DJ", "La de Contabilidad", "Miss Rotonda", "La Reina del Karaoke", "La del Segundo Piso", "La que Baila Sola" };
        struct Pregunta { public string Txt; public string[] R; }          // R: buena, más o menos, mala
        static Pregunta P(string t, string bien, string masomenos, string mal) { return new Pregunta { Txt = t, R = new[] { bien, masomenos, mal } }; }
        static readonly Pregunta[] Preguntas =
        {
            P("¿Qué haces despierto a esta hora?", "Buscando un completo, ¿apañas?", "Nada, ¿y tú?", "Le pegué a un monje"), P("¿Eres el que se cayó en la pista?", "Fue un paso de baile", "Puede ser", "No me he caído, el piso subió"),
            P("Cuéntame algo", "Tengo un amigo que duerme en bancas", "Algo", "Te mando la planilla del asado"), P("¿Chela o piscola?", "Lo que tú invites", "Sí", "Aceite de oliva extra virgen"),
            P("¿Vienes solo?", "Somos hartos, pero yo soy el simpático", "Más o menos", "Sí, como Ian"), P("¿Qué música te gusta?", "La que te guste a ti", "De todo", "El himno de Países Bajos"),
            P("¿Me trajiste algo?", "Media empanada, la otra media es sorpresa", "Mi presencia", "Hielo. Ya es agua"), P("¿Qué signo eres?", "Pare", "No sé", "Depende del convenio"),
            P("¿Dónde andas?", "Cerca. Creo que cerca", "En la calle", "Si supiera no te estaría escribiendo"), P("¿Cuánto tomaste?", "Lo justo para escribirte", "Una cerveza", "Sí")
        };
        static readonly string[] Cortes = { "jaja te hablo mañana", "me quedé dormida, perdón", "mi amiga dice que no", "visto a las 4:32" };

        /// <summary>A quien le gustó le puede llegar un mensaje. Con labia y batería es más fácil; ponerse intenso bloquea.</summary>
        void Gustar(Monito m, bool insta, bool si, string id)
        {
            Linea l = De(m); if (!m.TieneCelular || m.Bateria < 0.5f || S.Tiempo - l.TLike < EntreLikes) return; l.TLike = S.Tiempo; l.App = AppDura; m.Bateria -= si ? 0.3f : 0.1f; string app = insta ? "instagram" : "tinder"; if (!si) return;
            if (l.Castigo > 0f) { S.Toast(m, "Sigues bloqueado por intenso: " + (int)Math.Ceiling(l.Castigo) + " s", 2); return; } l.Intenso += 1f; if (l.Intenso > IntensoMax) { l.Intenso = 0f; l.Castigo = BloqueoDura; AyudaOla2.Telefono(S, m, app + "|Seguridad|Te bloqueamos un rato por intenso"); return; }
            FichaJugable amigo = S.Fichas.Jugable(id); if (amigo != null) { if (l.Queridos.Add(id)) foreach (Monito o in S.Monitos) if (o.Ficha.Id == id && o != m) S.Toast(o, "A " + m.Ficha.Nombre + " le gustó tu foto de 2019", 0); return; }
            if (l.Pregunta >= 0 || l.TMina != 0f || l.Charlas >= CharlasMax || CitaDe(m) != null || l.Cita == 1) return;
            float p = (insta ? 0.05f + 0.012f * m.Ficha.Labia : 0.08f + 0.02f * m.Ficha.Labia) + (ConContacto != null && ConContacto(m) ? 0.1f : 0f); if (m.Bateria < 10f) p *= 0.5f; if (!S.Azar.Prob(p)) return;
            FichaNpc f = S.Fichas.Npc(id); l.Mina = f != null && f.Clase == "mina" ? f.Nombre : S.Azar.Uno(Ellas); l.App2 = app; l.MinaId = id; l.Charlas++; l.Ronda = l.Puntos = 0; S.Sonido("celular", m.Pos, 0.7f, 12f); if (!insta) S.Toast(m, "¡Match con " + l.Mina + "!", 1); Preguntar(m, l);
        }
        void Preguntar(Monito m, Linea l)
        {
            int q; do q = S.Azar.Entre(0, Preguntas.Length); while (q == l.Usada); l.Usada = l.Pregunta = q; l.TPregunta = PreguntaDura; for (int i = 0; i < 3; i++) l.Orden[i] = i; for (int i = 2; i > 0; i--) { int j = S.Azar.Entre(0, i + 1), t = l.Orden[i]; l.Orden[i] = l.Orden[j]; l.Orden[j] = t; }
            Pregunta x = Preguntas[q]; AyudaOla2.Telefono(S, m, l.App2 + "|" + l.Mina + "|" + x.Txt + "|" + x.R[l.Orden[0]] + "/" + x.R[l.Orden[1]] + "/" + x.R[l.Orden[2]], AyudaOla2.Clave(m), PreguntaDura);
        }
        /// <summary>Contesta la pregunta abierta: buena vale 2, más o menos 1, mala 0.</summary>
        void Contestar(Monito m, int cual)
        {
            Linea l = De(m); if (l.Pregunta < 0 || cual < 0 || cual > 2 || !m.TieneCelular || m.Bateria <= 0f) return; l.Puntos += 2 - l.Orden[cual]; l.Pregunta = -1; l.App = AppDura;
            if (++l.Ronda < Rondas) { l.TMina = -2.5f; return; }          // piensa un poco y manda la otra
            l.TMina = EsperaMina; if (!S.Azar.Prob(Suerte(m, l.Puntos)) || !Invitar(m, l)) AyudaOla2.Telefono(S, m, l.App2 + "|" + l.Mina + "|" + S.Azar.Uno(Cortes));
        }
        /// <summary>Chance de que lo invite. puntos 0..4.</summary>
        public float Suerte(Monito m, int puntos) { return Mate.Limitar(0.02f + 0.04f * m.Ficha.Labia + 0.08f * puntos + (ConContacto != null && ConContacto(m) ? 0.2f : 0f) - (m.Bateria < 15f ? 0.1f : 0f) - (m.Curadera > 75f ? 0.1f : 0f), 0f, 0.9f); }
        static readonly List<V2> tmp = new List<V2>();
        bool Invitar(Monito m, Linea l)
        {
            V2 yo = m.Pos.XZ, p = yo; bool hay = false; for (int i = 0; i < 14 && !hay; i++) { p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, yo, CitaCerca, CitaLejos)); hay = V2.Dist(p, yo) > CitaCerca * 0.6f && !S.Mundo.SoloAuto(p.X, p.Z) && !S.Mundo.EnRio(p.X, p.Z) && S.Mundo.Ruta(yo, p, tmp, ModoRuta.Calle); }
            if (!hay) return false; l.Cita = 1; Cita c = new Cita { M = m, App = l.App2, Nombre = l.Mina, Pos = AyudaOla2.Suelo(S, p), Queda = CitaDura }; citas.Add(c); c.Vela = S.CrearObjeto(TipoObjeto.Vela, c.Pos, CitaDura + 5f, m.Id, "puerta_mina"); c.Vela.Radio = 0.4f;
            c.Puerta = S.Interactua("mina", c.Pos, 2.4f, 1.2f, x => x == m && AyudaOla2.Libre(x) ? "Tocarle el timbre a " + c.Nombre : null, x => Entrar(c)); c.Puerta.Prioridad = 1;
            AyudaOla2.Telefono(S, m, c.App + "|" + c.Nombre + "|ya, ven a mi casa. te espero 4 minutos", AyudaOla2.Clave(m), 1f, c.Pos); S.Toast(m, c.Nombre + " te invitó a su casa, " + AyudaOla2.Hacia(m.Pos, c.Pos), 1); S.Visual("corazones", m.Pos + new V3(0, 1.8f, 0), 2f, m.Id); return true;
        }
        void Entrar(Cita c)
        {
            Monito m = c.M; if (!S.PuedeDormir(m)) { S.Toast(m, "Todavía no tienes sueño. Date una vuelta", 2); return; } Cerrar(c, null); S.Aviso("invita_noche", m, "mina");
            if (m.Mov.Estado == Estado.Adentro || m.Llego) return; if (S.Azar.Prob(0.35f)) S.Aviso("pegar_peste", m); S.Llegar(m, "mina");           // si no hay módulo de lugares que haga la escena, termina aquí mismo
        }
        void Cerrar(Cita c, string adios) { citas.Remove(c); c.Puerta.Borrar = true; c.Vela.Borrar = true; AyudaOla2.Telefono(S, c.M, c.App + "|" + c.Nombre + "|" + (adios ?? "te abro"), AyudaOla2.Clave(c.M), -1f); }

        void Enamorarse(Monito m, Linea l, float dt)
        {
            if (l.Castigo > 0f) l.Castigo -= dt; if (l.Intenso > 0f) l.Intenso = Math.Max(0f, l.Intenso - dt * 0.25f);
            if (l.TMina < 0f) { l.TMina += dt; if (l.TMina >= 0f) { l.TMina = 0f; if (m.EnPie && m.TieneCelular) Preguntar(m, l); } } else if (l.TMina > 0f) l.TMina = Math.Max(0f, l.TMina - dt);
            if (l.Pregunta >= 0 && (l.TPregunta -= dt) <= 0f) { l.Pregunta = -1; l.TMina = EsperaMina; AyudaOla2.Telefono(S, m, l.App2 + "|" + l.Mina + "|ok, me dejaste en visto"); }
        }
        void TickCitas(float dt)
        {
            for (int i = citas.Count - 1; i >= 0; i--) { Cita c = citas[i]; c.Queda -= dt; if (c.M.Llego || !c.M.Vivo) Cerrar(c, "ya me dormí"); else if (c.Queda <= 0f) Cerrar(c, "ya me dormí, quedamos pa otra"); }
        }
    }
}
