using System;
using System.Collections.Generic;
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Una app lista para enchufar al celular: calza con Celular.AgregarApp(id, nombre, icono, vista, alAbrir, cuadro).</summary>
    public sealed class AppExtra { public string Id, Nombre, Icono; public VisualElement Vista; public Action AlAbrir; public Action<float> Cuadro; }

    /// <summary>Casino, Llamar, Instagram y Tinder. Arma las vistas y reparte lo que contesta la sala; el celular (marco, batería, pestañas) es de la interfaz.</summary>
    public sealed class SistemaCelularExtra : Sistema
    {
        public static SistemaCelularExtra Yo { get; private set; }
        /// <summary>Las cuatro apps. Instagram y Tinder reemplazan a las de la interfaz (mismo id) y agregan los mensajes con respuesta.</summary>
        public readonly List<AppExtra> Apps = new List<AppExtra>();
        /// <summary>Número rojo sobre la pestaña de una app: id y cuántos.</summary>
        public Action<string, int> Avisos;
        /// <summary>Cierra el celular (al proponer un plan se vota en la pantalla grande).</summary>
        public Action CerrarCelular;

        AppCasino casino; AppLlamar llamar; AppMinas insta, tinder; string abierta = ""; float tAbierta; Fase fase = (Fase)255;
        protected override void Crear()
        {
            Yo = this; casino = new AppCasino(this); llamar = new AppLlamar(this); insta = new AppMinas(this, false); tinder = new AppMinas(this, true);
            Apps.Add(new AppExtra { Id = "instagram", Nombre = "Instagram", Icono = "camara", Vista = insta.Vista, AlAbrir = () => { Abri("instagram"); insta.Abrir(); }, Cuadro = d => { Toca("instagram"); insta.Cuadro(d); } });
            Apps.Add(new AppExtra { Id = "tinder", Nombre = "Tinder", Icono = "fuego", Vista = tinder.Vista, AlAbrir = () => { Abri("tinder"); tinder.Abrir(); }, Cuadro = d => { Toca("tinder"); tinder.Cuadro(d); } });
            Apps.Add(new AppExtra { Id = "llamar", Nombre = "Llamar", Icono = "telefono", Vista = llamar.Vista, AlAbrir = () => { Abri("llamar"); llamar.Abrir(); }, Cuadro = d => { Toca("llamar"); llamar.Cuadro(d); } });
            Apps.Add(new AppExtra { Id = "casino", Nombre = "CasiNO", Icono = "cartas", Vista = casino.Vista, AlAbrir = () => { Abri("casino"); casino.Abrir(); }, Cuadro = d => { Toca("casino"); casino.Cuadro(d); } });
        }
        void Abri(string id) { abierta = id; tAbierta = 0.4f; }
        void Toca(string id) { abierta = id; tAbierta = 0.4f; }
        /// <summary>Id de la app que se está mirando, o "".</summary>
        public string Mirando { get { return abierta; } }
        public override void Cuadro(float dt) { if (tAbierta > 0f) { tAbierta -= dt; if (tAbierta <= 0f) abierta = ""; } if (J.Partida != null) { EntidadVista mia = J.Partida.Mia; bool fantasma = mia != null && mia.Es(Marca.Fantasma); if (fantasma && !eraFantasma) casino.Vaciar(); eraFantasma = fantasma; llamar.Seguir(dt); insta.Seguir(dt); tinder.Seguir(dt); } }
        public override void PartidaNueva(IPartida p) { Noche(); }
        public override void FaseNueva(Fase f) { if (f == Fase.Intro && fase != f) Noche(); fase = f; }
        bool eraFantasma;
        void Noche() { eraFantasma = false; casino.Vaciar(); llamar.Vaciar(); insta.Vaciar(); tinder.Vaciar(); }

        public override void AlEvento(in Evento e)
        {
            IPartida p = J.Partida; if (p == null || e.Para >= 0 && e.Para != p.MiSlot) return; llamar.AlEvento(e); if (e.Tipo != TipoEvento.Telefono || e.Txt == null) return; string[] x = Kit.Partes(e.Txt, 4); switch (x[0].ToLowerInvariant())
            {
                case "casino": casino.Llega(x[1], x[2], e.A, e.N); break;
                case "llamada": llamar.Llega(x[1], x[2], e.A); break;
                case "instagram": insta.Llega(x[1], x[2], x[3], e.N, e.Pos); break;
                case "tinder": tinder.Llega(x[1], x[2], x[3], e.N, e.Pos); break;
            }
        }

        // ---------- para las apps ----------
        internal Juego Juego { get { return J; } }
        internal IPartida P { get { return J.Partida; } }
        internal void Mandar(string tipo, int a = 0, float n = 0f, string txt = "") { if (J.Partida != null) J.Partida.Mensaje(tipo, a, n, txt); }
        internal FichaJugable Ficha(string id) { return J.Fichas != null ? J.Fichas.Jugable(id) : null; }
        internal FichaJugable MiFicha { get { IPartida p = J.Partida; EntidadVista m = p != null ? p.Mia : null; return m != null && m.Clase == Clase.Monito && m.Modelo >= 0 && m.Modelo < p.Fichas.Jugables.Count ? p.Fichas.Jugables[m.Modelo] : null; } }
        internal bool SoyPablo { get { FichaJugable f = MiFicha; return f != null && f.Id == "pablo"; } }
        internal IEnumerable<JugadorRun> OtrosJugadores() { IPartida p = J.Partida; if (p == null || p.Run == null) yield break; foreach (JugadorRun j in p.Run.Jugadores) if (j.Slot != p.MiSlot && !j.EsBot) yield return j; }
        readonly Dictionary<string, FichaJugable> caras = new Dictionary<string, FichaJugable>();
        /// <summary>Una mina con los datos que necesita un retrato.</summary>
        internal FichaJugable CaraDe(FichaNpc n) { FichaJugable f; if (n == null) return null; if (!caras.TryGetValue(n.Id, out f)) caras[n.Id] = f = new FichaJugable { Id = n.Id, Nombre = n.Nombre, ColorPelaje = n.ColorPelaje, ColorSecundario = n.ColorSecundario, Accesorio = n.Accesorio, Pelo = "largo" }; return f; }
        internal List<FichaNpc> Minas() { List<FichaNpc> r = new List<FichaNpc>(); if (J.Fichas != null) foreach (FichaNpc n in J.Fichas.Npcs) if (n.Clase == "mina") r.Add(n); return r; }
        internal int Semilla { get { return J.Partida != null && J.Partida.Run != null ? Mathf.Abs(J.Partida.Run.Semilla) : 7; } }
    }
}
