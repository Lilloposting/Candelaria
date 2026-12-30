using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Pueblo plano con seis casas a distintas distancias, un muro trepable frente a cada una y lugares con llaves y refugio.</summary>
    sealed class MundoReja : IMundo
    {
        readonly MundoPlano b = new MundoPlano(); readonly List<Lugar> lug = new List<Lugar>(); readonly List<CasaAmigo> cas = new List<CasaAmigo>(); readonly bool[] abierta;
        const float AltoMuro = 2.2f, MedioMuro = 12f, MedioHoyo = 1.3f;
        public MundoReja()
        {
            string[] ids = { "lillo", "abdo", "tuto", "ian", "tala", "pablo" }; float[] dist = { 700, 260, 640, 480, 880, 760 };
            for (int i = 0; i < ids.Length; i++)
            {
                V2 f = Mate.Dir(i * Mate.DosPI / ids.Length), r = f * dist[i];
                cas.Add(new CasaAmigo { Indice = i, Id = "casa_" + ids[i], Apodo = ids[i], Calle = "Calle " + i, Reja = r, Entrada = r + f * 7f, Pos = r + f * 14f, Tam = new V2(12, 10), RumboReja = Mate.Rumbo(-f) });
            }
            lug.Add(new Lugar { Indice = 0, Id = "candelaria", Nombre = "Candelaria", Entrada = new V2(0, 0), Funcion = "inicio" });
            for (int i = 1; i <= 8; i++) { V2 f = Mate.Dir(i * 0.8f); Lugar l = new Lugar { Indice = i, Id = "local" + i, Nombre = "Local " + i, Entrada = f * (120f + i * 45f), Funcion = "compra", RumboEntrada = i }; if (i % 2 == 0) l.Funciones.Add("llaves"); if (i == 3) l.Funciones.Add("refugio"); lug.Add(l); }
            abierta = new bool[cas.Count];
        }
        public IList<Lugar> Lugares { get { return lug; } }
        public IList<CasaAmigo> Casas { get { return cas; } }
        public IList<V3> Bancas { get { return b.Bancas; } }
        public V2 Min { get { return new V2(-1000, -1000); } }
        public V2 Max { get { return new V2(1000, 1000); } }
        public Lugar BuscarLugar(string id) { return lug.Find(l => l.Id == id); }
        public CasaAmigo BuscarCasa(string a) { return cas.Find(c => c.Apodo == a); }
        public float Suelo(float x, float z, float y) { return 0f; }
        public V3 Mover(V3 p, V3 d, float radio, float alto, out Choque c)
        {
            c = new Choque(); V3 q = p + d;
            for (int i = 0; i < cas.Count; i++)
            {
                V2 f = -Mate.Dir(cas[i].RumboReja), e = q.XZ - cas[i].Reja; float lado = V2.Punto(e, f.Derecha), a0 = V2.Punto(p.XZ - cas[i].Reja, f), a1 = V2.Punto(e, f);
                if (Math.Abs(lado) > MedioMuro || Math.Abs(a0) > 3f || q.Y >= AltoMuro || abierta[i] && Math.Abs(lado) < MedioHoyo) continue;
                float s = a0 < 0f ? -1f : 1f; if (a1 * s >= radio - 0.001f) continue;
                V2 n = f * s, r = q.XZ + n * (radio - a1 * s); q = new V3(r.X, q.Y, r.Z); c.Muro = c.Trepable = true; c.Normal = n; c.Tope = AltoMuro;
            }
            return q;
        }
        public bool Libre(V3 p, float r, float h) { return true; }
        public bool Ve(V3 a, V3 c) { return true; }
        public bool Ruta(V2 de, V2 a, List<V2> p, ModoRuta m) { p.Clear(); p.Add(a); return true; }
        public V2 Caminable(V2 p) { return p; }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return c + Mate.Dir(az.Entre(0f, 6f)) * az.Entre(min, max); }
        public V2 PuntoAuto(V2 p, out float r) { r = 0f; return p; }
        public bool RutaAuto(V2 de, V2 a, List<V2> p) { return Ruta(de, a, p, ModoRuta.Calle); }
        public TipoSuelo Tipo(float x, float z) { return TipoSuelo.Asfalto; }
        public bool EnRio(float x, float z) { return false; } public bool SoloAuto(float x, float z) { return false; }
        public void AbrirReja(int c, bool a) { abierta[c] = a; }
        public bool RejaAbierta(int c) { return abierta[c]; }
        public void CortarPuente(int i, bool c) { }
        public int Puentes { get { return 0; } }
    }

    static class PruebaReja
    {
        /// <summary>Anota avisos y eventos, porque la sala los borra en cada tick.</summary>
        sealed class Oreja : Modulo
        {
            public readonly List<string> Avisos = new List<string>(); public readonly List<Evento> Vistos = new List<Evento>();
            protected override void AlConectar() { S.AlAviso += (c, q, t) => Avisos.Add(c + ":" + t); }
            public override void IniciarRun() { Avisos.Clear(); Vistos.Clear(); }
            public int Cuantos(string aviso) { return Avisos.FindAll(a => a.StartsWith(aviso + ":")).Count; }
            public Evento Ultimo(TipoEvento t) { return Vistos.FindLast(e => e.Tipo == t); }
        }
        sealed class Mesa
        {
            public Sala S; public ModuloReja R; public Oreja O; public CasaAmigo Casa; public int D;
            /// <summary>Avanza y guarda los eventos de cada tick.</summary>
            public void Correr(float seg, Action antes = null) { int n = (int)Math.Ceiling(seg * Reglas.Hz); for (int i = 0; i < n && S.Fase == Fase.Run; i++) { if (antes != null) antes(); S.Avanzar(); O.Vistos.AddRange(S.Eventos); } }
            /// <summary>Punto relativo a la reja de la casa que se prueba: positivo adentro.</summary>
            public V2 En(float adentro, float lado = 0f) { V2 f = (Casa.Entrada - Casa.Reja).Normal; return Casa.Reja + f * adentro + f.Derecha * lado; }
            public V2 HaciaAdentro { get { return (Casa.Entrada - Casa.Reja).Normal; } }
            public void Apretar(int slot, Boton b, float seg, V2 mover = default(V2)) { int k = 0; Correr(seg, () => S.Entrada(slot, new Entrada { Mover = mover, Botones = k++ == 0 ? Boton.Nada : b })); S.Entrada(slot, new Entrada()); Correr(0.1f); }
            public void Mini(int slot, int a, float n) { S.Mensaje(slot, new MensajeCliente { Tipo = "mini", Txt = "reja", A = a, N = n }); O.Vistos.AddRange(S.Eventos); }
            /// <summary>Deja las llaves de esa casa solo en manos de m (null = en las de nadie).</summary>
            public void Llaves(Monito m) { string k = "llaves:" + Casa.Apodo; foreach (Monito x in S.Monitos) S.Quitar(x, k); if (m != null) { int c = m.CasillaDe(Cosas.Llaves); if (c >= 0) m.Items[c] = null; m.Items[1] = k; m.Cantidad[1] = 1; } }
        }
        static Catalogo Fichas() { Catalogo c = Armar.Fichas(); c.Agregar(new FichaNpc { Id = "hartmann", Nombre = "La Hartmann", Clase = "jefa", Vida = 150 }); c.Agregar(new FichaNpc { Id = "quiltro", Nombre = "El Quiltro" }); return c; }
        static Mesa Poner(int jugadores, int semilla, bool sinIA = false)
        {
            Mesa m = new Mesa { R = new ModuloReja(), O = new Oreja() }; m.S = new Sala(new MundoReja(), Fichas(), semilla).Con(m.R).Con(m.O);
            for (int i = 0; i < jugadores; i++) m.S.Entrar("J" + i);
            Partir(m, semilla); if (sinIA) foreach (Monito x in m.S.Monitos) if (x.Jugador < 0) m.S.Matar(x, null, "prueba");
            foreach (Monito x in m.S.Monitos) { x.Curadera = 0f; x.Sueno = 50f; } return m;
        }
        static void Partir(Mesa m, int semilla) { m.S.Empezar(semilla); while (m.S.Fase == Fase.Intro) m.S.Avanzar(); m.D = semilla % m.S.Mundo.Casas.Count; m.Casa = m.S.Mundo.Casas[m.D]; }

        [Prueba] static void CadaCasaTieneSuRejaYNadieDestino()
        {
            Mesa m = Poner(3, 5); Ver.Si(m.S.Run.CasaDestino == -1, "sin destino comun"); foreach (string t in new[] { "reja", "puerta", "sostener" }) Ver.Si(m.S.Interactuables.FindAll(i => i.Tipo == t).Count == 6, "una " + t + " por casa");
            foreach (Monito x in m.S.Monitos) Ver.Si(x.ConLlaves, x.Ficha.Id + " sale con las llaves de su casa");
        }
        [Prueba] static void SinCasasNoRevienta() { Sala s = new Sala(new MundoPlano(), Fichas(), 3).Con(new ModuloReja()); s.Mundo.Casas.Clear(); s.Entrar("a"); s.Empezar(3); while (s.Fase == Fase.Intro) s.Avanzar(); s.Avanzar(); Ver.Si(s.Fase == Fase.Run, "sigue igual"); }

        static int Abrir(Mesa m, bool llaves)
        {
            Sala s = m.S; Monito a = s.MonitoDe(0); m.Llaves(llaves ? a : null); s.Mandar(a, m.En(-1f)); m.Correr(0.3f); Ver.Si(a.Aviso == (llaves ? "Abrir la reja" : "Forzar la reja sin llaves"), "texto: " + a.Aviso);
            m.Apretar(0, Boton.Usar, 0.8f); Ver.Si(a.Mini == "reja" && m.R.Rejas[m.D] == 1, "abre el minijuego"); int rondas = 0;
            Evento e = m.O.Ultimo(TipoEvento.Mini); Ver.Si(e.Para == 0 && e.A == m.D && MiniReja.Faltan(e.B) == (llaves ? 3 : 5), "evento Mini con las rondas: " + MiniReja.Faltan(e.B));
            while (a.Mini == "reja" && rondas < 9) { m.Correr(0.6f); rondas++; m.Mini(0, rondas, rondas == MiniReja.Faltan(e.B) ? 1f : 0.5f); }
            return rondas;
        }
        [Prueba] static void SeAbreConYSinLlaves()
        {
            for (int i = 1; i <= 20; i++) foreach (bool llaves in new[] { true, false })
                {
                    Mesa m = Poner(1, i); int r = Abrir(m, llaves); Ver.Si(r == (llaves ? 3 : 5), "rondas " + r); Ver.Si(m.S.Mundo.RejaAbierta(m.D) && m.R.Rejas[m.D] == 2 && m.O.Ultimo(TipoEvento.MiniFin).N == 1f, "queda abierta");
                    Ver.Si(m.O.Avisos.Contains("abriendo_reja:" + m.D) && m.O.Avisos.Contains("abrio_reja:" + m.D) && m.O.Cuantos("llamar_jefa") == 1, "avisa");
                    Monito a = m.S.MonitoDe(0); m.Correr(2.5f, () => m.S.Entrada(0, Armar.Ent(m.HaciaAdentro))); a.Sueno = 10f; m.Correr(0.1f); Ver.Si(a.Aviso == "Todavía no tienes sueño", "sin sueño no se acuesta: " + a.Aviso); m.Apretar(0, Boton.Usar, 0.2f); Ver.Si(!a.Llego, "ni apretando"); a.Sueno = 50f; m.Apretar(0, Boton.Usar, 0.2f); Ver.Si(a.Llego && a.Donde == "casa:" + m.Casa.Apodo, "se acuesta: " + a.Pos + m.Casa.Entrada + a.Donde);
                }
        }
        [Prueba] static void ElServidorNoCreeCualquierCosa()
        {
            Mesa m = Poner(2, 4); Monito a = m.S.MonitoDe(0); m.Llaves(a); m.S.Mandar(a, m.En(-1f)); m.Mini(0, 3, 1f); Ver.Si(m.R.Rejas[m.D] == 0, "sin minijuego abierto no pasa nada");
            m.Apretar(0, Boton.Usar, 0.6f); m.Mini(1, 3, 1f); m.Mini(0, 3, 1f); m.Mini(0, 3, 1f); Ver.Si(m.R.Rejas[m.D] == 1 && a.Mini == "reja", "ni otro jugador ni un \"gane\" al tiro");
            m.Correr(0.3f); m.Mini(0, 1, 0.5f); m.Mini(0, 2, 0.5f); m.Mini(0, 3, 1f); Ver.Si(m.R.Rejas[m.D] == 1, "tres de un golpe es muy rapido"); Ver.Si(MiniReja.Faltan(m.O.Ultimo(TipoEvento.Mini).B) == 2, "le recuerda que faltan 2");
            m.Correr(1f); m.Mini(0, 2, 0.5f); m.Mini(0, 2, 1f); Ver.Si(m.R.Rejas[m.D] == 1, "repetir el ultimo no cuenta doble"); m.Mini(0, 9, 0.5f); Ver.Si(m.R.Rejas[m.D] == 2, "abre cuando la sala conto tres");
        }
        [Prueba] static void FallarMeteRuidoYBajaElAvance()
        {
            Mesa m = Poner(1, 9); Monito a = m.S.MonitoDe(0); m.Llaves(null); m.S.Mandar(a, m.En(-1f)); m.Apretar(0, Boton.Usar, 0.8f); m.Correr(1.5f); m.Mini(0, 1, 0.5f); m.Mini(0, 2, 0.5f); m.Mini(0, 2, 0f);
            Ver.Si(a.Mini == "" && m.R.Rejas[m.D] == 0 && m.O.Cuantos("fallo_reja") == 1 && m.O.Avisos.Contains("ruido:30"), "se cierra y suena"); m.Apretar(0, Boton.Usar, 0.8f); Ver.Si(MiniReja.Faltan(m.O.Ultimo(TipoEvento.Mini).B) == 4, "sin llaves pierde uno de dos");
            m.S.Flop(a, new V3(0, 2, 0), 1f); m.Correr(0.1f); Ver.Si(a.Mini == "" && m.R.Rejas[m.D] == 0, "si lo botan suelta la reja");
        }
        [Prueba] static void DificultadSegunLlavesCuraderaYAyuda()
        {
            float con = MiniReja.Dificultad(true, 20, 3, 0, false, false, false), sin = MiniReja.Dificultad(false, 20, 3, 0, false, false, false); Ver.Si(con < 0.5f && sin >= 0.5f, "llaves"); Ver.Si(MiniReja.Dificultad(true, 90, 3, 0, false, false, false) > con, "curado cuesta mas"); Ver.Si(MiniReja.Zona(con) > MiniReja.Zona(sin) && MiniReja.Giro(con, 0) < MiniReja.Giro(sin, 0), "zona y giro");
            for (int i = 0; i < 50; i++) { float d = i / 49f; int bien = 0; for (int k = 0; k < 400; k++) if (MiniReja.Acierta(MiniReja.Empacar(i * 77 + 1, 3), k % 5, d, k * 0.05f)) bien++; Ver.Si(bien > 8 && bien < 200, "siempre se puede y nunca es gratis: " + bien); }
            Mesa m = Poner(2, 6); Monito a = m.S.MonitoDe(0), b = m.S.MonitoDe(1); m.Llaves(null); m.S.Mandar(a, m.En(-1f)); m.S.Mandar(b, m.En(-1f, 1f)); m.Apretar(0, Boton.Usar, 0.8f); float antes = m.O.Ultimo(TipoEvento.Mini).N;
            Ver.Si(b.Aviso == "Mantén para sostener la reja", "ofrece sostener: " + b.Aviso); int q = 0; m.Correr(1f, () => m.S.Entrada(1, new Entrada { Botones = q++ == 0 ? Boton.Nada : Boton.Usar })); Ver.Si(m.O.Ultimo(TipoEvento.Mini).N < antes - 0.05f, "sostener la hace mas facil"); Ver.Si(a.Mini == "reja", "sigue abierto");
        }
        [Prueba] static void LaIAAbreSola()
        {
            int abiertas = 0; for (int i = 1; i <= 20; i++) { Mesa m = Poner(1, i); Monito a = m.S.Monitos.Find(x => x.Jugador < 0); m.Llaves(a); m.S.Mandar(a, m.En(-1f)); int k = 0; m.Correr(30f, () => { a.EntAntes = a.Ent; a.Ent.Botones = k++ % 40 < 5 || m.S.Mundo.RejaAbierta(m.D) ? Boton.Nada : Boton.Usar; }); if (m.O.Cuantos("abrio_reja") > 0) abiertas++; }
            Ver.Si(abiertas >= 18, "la IA abre: " + abiertas + "/20");
        }
        [Prueba] static void SeCierraSolaODePortazo()
        {
            Mesa m = Poner(1, 3); Abrir(m, true); m.S.Mandar(m.S.MonitoDe(0), m.En(-6f)); m.Correr(33f); Ver.Si(m.R.Rejas[m.D] == 0 && !m.S.Mundo.RejaAbierta(m.D), "al rato se cierra");
            m = Poner(1, 3); Abrir(m, true); m.S.Mandar(m.S.MonitoDe(0), m.En(-6f)); Npc j = m.S.CrearNpc("hartmann", m.En(0f)); m.Correr(1f); Ver.Si(m.R.Rejas[m.D] == 2, "con ella en la reja no se cierra"); j.Poner(m.En(3f).Con(0f)); m.Correr(0.2f); Ver.Si(m.R.Rejas[m.D] == 0, "entro la jefa: se cierra"); Abrir(m, true); m.S.Mandar(m.S.MonitoDe(0), m.En(-6f)); m.Correr(5f); Ver.Si(m.R.Rejas[m.D] == 2, "encerrada adentro no la cierra de nuevo");
            m = Poner(1, 3); Abrir(m, true); j = m.S.CrearNpc("hartmann", m.En(-2f)); m.S.Aviso("jefa_cierra", j, "50"); m.Correr(0.1f); Ver.Si(m.R.Rejas[m.D] == 2, "con alguien en la pasada espera"); m.S.Mandar(m.S.MonitoDe(0), m.En(-6f)); m.Correr(0.1f); Ver.Si(m.R.Rejas[m.D] == 0, "la jefa la tranca");
            m = Poner(1, 3); m.Llaves(null); m.S.Mandar(m.S.MonitoDe(0), m.En(-1f)); m.Apretar(0, Boton.Usar, 0.8f); m.Correr(2f); for (int i = 1; i <= 4; i++) m.Mini(0, i, 0.5f); m.S.Aviso("jefa_cierra", m.S.CrearNpc("hartmann", m.En(-2f)), "50"); Ver.Si(m.S.MonitoDe(0).Mini == "", "te saca de la chapa"); m.S.Mandar(m.S.MonitoDe(0), m.En(-1f)); m.Apretar(0, Boton.Usar, 0.8f); Ver.Si(MiniReja.Faltan(m.O.Ultimo(TipoEvento.Mini).B) == 4, "baja la mitad del avance");
            m = Poner(2, 3); Abrir(m, true); m.S.Mandar(m.S.MonitoDe(1), m.En(-5f)); m.S.Mandar(m.S.MonitoDe(0), m.En(1.5f)); m.Apretar(0, Boton.Usar, 0.8f); Ver.Si(m.R.Rejas[m.D] == 0 && m.R.De(m.S.MonitoDe(0)).DejoAfuera >= 1, "la cierra un amigo y deja gente afuera");
        }
        [Prueba] static void TreparMeteRuidoYSirve()
        {
            Mesa m = Poner(1, 8); Monito a = m.S.MonitoDe(0); m.S.Mandar(a, m.En(-60f, 5f)); m.Correr(0.5f); Ver.Si(m.O.Cuantos("llamar_jefa") == 0, "lejos no hay jefa"); m.S.Mandar(a, m.En(-1f, 5f));
            m.Correr(2.5f, () => m.S.Entrada(0, Armar.Ent(m.HaciaAdentro, Boton.Saltar))); m.Correr(1f, () => m.S.Entrada(0, new Entrada())); Ver.Si(V2.Punto(a.Pos.XZ - m.Casa.Reja, m.HaciaAdentro) > 0.5f, "pasa al otro lado " + a.Pos);
            Ver.Si(m.R.De(a).Muros == 1 && m.O.Avisos.Contains("ruido:35") && m.O.Cuantos("llamar_jefa") == 1, "se escucha"); Ver.Si(a.Botadas == 0, "sobrio cae parado"); m.S.Mandar(a, m.Casa.Entrada); m.Apretar(0, Boton.Usar, 0.2f); Ver.Si(a.Llego && m.R.Rejas[m.D] == 0, "llega sin abrir la reja");
            m = Poner(1, 8); a = m.S.MonitoDe(0); m.S.Mandar(a, m.En(-1f, 5f)); m.Correr(2.5f, () => { a.Curadera = 95f; m.S.Entrada(0, new Entrada { Mover = m.HaciaAdentro, Botones = Boton.Saltar }); }); Ver.Si(a.Botadas == 1 && a.Vida < a.VidaMax, "curado se cae mal");
        }
        [Prueba] static void CadaUnoDuermeDondeQuiere()
        {
            Mesa m = Poner(8, 2, true); Sala s = m.S; Monito d = s.Monitos.Find(x => s.Mundo.BuscarCasa(x.Ficha.Id) != null), o = s.Monitos.Find(x => x != d); CasaAmigo c = s.Mundo.BuscarCasa(d.Ficha.Id); int sd = d.Jugador, so = o.Jugador;
            s.Mandar(d, c.Reja); m.Correr(0.2f); Ver.Si(d.Aviso == "Abrir la reja", "el dueño abre con lo suyo: " + d.Aviso); s.Mandar(d, new V2(5, 5)); s.Mandar(o, c.Reja); m.Correr(0.2f); Ver.Si(o.Aviso == "Forzar la reja sin llaves", "al otro le cuesta: " + o.Aviso);
            s.Mandar(d, c.Entrada); m.Apretar(sd, Boton.Usar, 0.3f); s.Mandar(o, c.Entrada); m.Correr(0.1f); Ver.Si(o.Aviso.StartsWith("Dormir donde"), "se puede dormir en casa ajena: " + o.Aviso); m.Apretar(so, Boton.Usar, 0.3f); Ver.Si(d.Donde == "casa:" + c.Apodo && o.Donde == d.Donde, "los dos en la misma");
            Terminar(m); Ver.Si(m.R.De(d).SuCasa == 1 && m.R.De(o).SuCasa == 0 && s.Run.Titular != "", "cuenta de quien es la casa: " + s.Run.Titular);
        }
        [Prueba] static void EntreDosDejanAUnoAcostado()
        {
            Mesa m = Poner(3, 7, true); Sala s = m.S; Monito a = s.MonitoDe(0), b = s.MonitoDe(1), c = s.MonitoDe(2); s.Mandar(a, m.Casa.Entrada); s.Mandar(b, m.Casa.Entrada + new V2(0.6f, 0)); s.Mandar(c, m.Casa.Entrada + new V2(0.3f, 0.5f)); s.Matar(c, null, "x"); Ver.Si(c.Llego && c.Jugador < 0, "noqueado: termino su noche");
            Ver.Si(s.Cargar(a, c) && s.Cargar(b, c), "lo toman entre dos"); m.Correr(0.1f); Ver.Si(a.Aviso == "Acostar a " + c.Ficha.Nombre, "ofrece acostarlo: " + a.Aviso); m.Apretar(0, Boton.Usar, 0.2f);
            Ver.Si(c.Donde == "casa:" + m.Casa.Apodo && c.CargadoPor == 0 && a.Cargando == 0 && b.Cargando == 0, "amanece ahi: " + c.Donde); Ver.Si(!a.Llego && !b.Llego && a.Rescates == 1 && b.Rescates == 1, "y ellos siguen su noche");
        }
        [Prueba] static void ElCaidoLlegaArrastrandose() { Mesa m = Poner(2, 3, true); Monito a = m.S.MonitoDe(0); m.S.Mandar(a, m.En(5f)); m.S.Danar(a, null, 999, "x"); m.Correr(4f, () => m.S.Entrada(0, Armar.Ent(m.HaciaAdentro))); Ver.Si(a.Llego && a.Donde.StartsWith("casa:"), "llega igual"); }
        static void Terminar(Mesa m) { m.S.Run.Hora = Reglas.HoraSol; m.Correr(400f, () => { foreach (Monito x in m.S.Monitos) if (x.EnPie && x.Mov.Estado == Estado.DePie) x.Sueno += 0.02f; }); Ver.Si(m.S.Fase == Fase.Final, "termina"); }
        [Prueba] static void ElSolLosDuermeATodos()
        {
            Mesa m = Poner(3, 5); Monito a = m.S.MonitoDe(0); m.S.Run.Hora = Reglas.HoraSol - 0.002f; m.Correr(2f); Ver.Si(m.O.Cuantos("sol") == 1, "avisa una vez"); float v = a.Sueno; m.Correr(5f); Ver.Si(a.Sueno > v + 4f && a.Vida > 0f, "da sueño, no quita vida: " + v + " a " + a.Sueno);
            Monito b = m.S.Monitos.FindLast(x => x.EnPie && x != a); b.Mov.Estado = Estado.Adentro; m.Correr(5f); Ver.Si(b.Mov.Estado != Estado.Adentro, "se acaba el refugio"); float t = m.S.TFase; Terminar(m); Ver.Si(a.Llego && a.Donde == "", "se durmio en la calle"); Ver.Si(m.R.Cuentas.FindAll(c => c.Sol > 0).Count >= 3, "cuenta a los que pillo el sol");
        }
        [Prueba] static void CientoCincuentaRunsTerminan()
        {
            int llegaron = 0; HashSet<string> titulos = new HashSet<string>(), titulares = new HashSet<string>();
            for (int i = 1; i <= 150; i++)
            {
                Mesa m = Poner(1 + i % 8, i); Sala s = m.S; Azar az = new Azar(i); s.Run.Hora = 6.9f; foreach (Monito y in s.Monitos) y.Sueno = az.Entre(20f, 90f); V2[] rumbo = new V2[8]; int tick = 0;
                foreach (Monito x in s.Monitos) { x.Curadera = az.Entre(0f, 90f); if (az.Prob(0.6f)) s.Mandar(x, m.En(az.Entre(-8f, 6f), az.Entre(-2f, 2f))); }
                string[] avisos = { "poder", "subio_uber", "durmio", "ruido", "ruido" };
                m.Correr(400f, () =>
                {
                    if (az.Prob(0.01f)) { Monito y = az.Uno(s.Monitos); s.Aviso(az.Uno(avisos), y, "20"); if (y.Vivo) y.Compras += az.Entre(0, 2); }
                    tick++; for (int j = 0; j < 8; j++) if (s.Asientos[j] != null)
                        {
                            if (tick % 20 == 1) rumbo[j] = az.Prob(0.5f) ? m.HaciaAdentro : Mate.Dir(az.Entre(0f, 6f)); Monito x = s.MonitoDe(j); s.Entrada(j, Armar.Ent(rumbo[j], (Boton)az.Entre(0, 256)));
                            if (x != null && x.Mini == "reja" && tick % 15 == 0) m.Mini(j, m.O.Avisos.Count % 4 + 1, az.Prob(0.8f) ? 1f : 0f); if (tick % 200 == j) s.Mensaje(j, new MensajeCliente { Tipo = "fantasma", Txt = az.Prob(0.5f) ? "asustar" : "siguiente" });
                        }
                });
                Ver.Si(s.Fase == Fase.Final, "se colgo la semilla " + i); Ver.Si(s.Run.Titular != "" && s.Run.Titular.IndexOf('{') < 0, "titular: " + s.Run.Titular); titulares.Add(s.Run.Titular); llegaron += s.Monitos.FindAll(x => x.Llego).Count;
                Ver.Si(s.Run.Premios.Count >= 3, "3 premios o mas"); HashSet<int> con = new HashSet<int>(); foreach (string p in s.Run.Premios) { string[] q = p.Split('|'); Ver.Si(q.Length == 3 && q[2].IndexOf('{') < 0, "premio bien escrito: " + p); con.Add(int.Parse(q[0])); titulos.Add(q[1]); }
                for (int j = 0; j < 8; j++) Ver.Si(s.Asientos[j] == null || con.Contains(j), "premio para cada jugador, semilla " + i + " slot " + j); Ver.Si(m.O.Vistos.FindAll(e => e.Tipo == TipoEvento.Premio).Count == s.Run.Premios.Count, "un evento por premio");
            }
            Ver.Si(llegaron > 50, "algunos llegan: " + llegaron); Ver.Si(titulos.Count >= 14, "premios distintos vistos: " + titulos.Count); Ver.Si(titulares.Count > 25, "titulares distintos: " + titulares.Count);
        }
        [Prueba] static void TodosBotadosNoSeHaceEterno() { Mesa m = Poner(2, 7, true); foreach (Monito x in m.S.Monitos) m.S.Danar(x, null, 999, "x"); m.Correr(12f); Ver.Si(m.S.Fase == Fase.Final, "sin nadie en pie se acaba en segundos"); }
        [Prueba] static void PremiosCalzanConLasEstadisticas()
        {
            Mesa m = Poner(4, 12, true); Monito a = m.S.MonitoDe(0), b = m.S.MonitoDe(1), c = m.S.MonitoDe(2); a.TiempoCurado = 200f; a.Botadas = 1; b.Botadas = 9; b.TiempoCurado = 90f; c.Compras = 7; c.Rescates = 3; c.DanoRecibido = 5f;
            List<string> r = new List<string>(); foreach (Monito x in m.S.Monitos) if (x != a && x != b && x != c && x.Jugador != 3) m.R.Cuentas.RemoveAll(k => k.M == x); Premios.Repartir(m.R.Cuentas, new Azar(1), r);
            Ver.Si(Premios.Lista.Length >= 14, "catalogo de premios: " + Premios.Lista.Length); Ver.Si(r.Exists(p => p.StartsWith("0|El más curado|") && p.Contains("3 min 20 s")), "curado: " + string.Join(" / ", r)); Ver.Si(r.Exists(p => p.StartsWith("1|Amigo del piso|") && p.Contains("9 veces")), "botado"); Ver.Si(r.Exists(p => p.StartsWith("2|")) && r.Exists(p => p.StartsWith("3|")), "todos con premio"); Ver.Si(!r.Exists(p => p.Contains("El más curado") && !p.StartsWith("0|")), "solo el mas alto");
            HashSet<string> t = new HashSet<string>(); foreach (Premios.Premio p in Premios.Lista) Ver.Si(t.Add(p.Titulo) && p.Titulo.IndexOf('|') < 0, "titulos unicos: " + p.Titulo);
        }
        [Prueba] static void FantasmaVuelaYAsusta()
        {
            Mesa m = Poner(2, 4, true); Sala s = m.S; Monito c = s.MonitoDe(0); s.Mandar(s.MonitoDe(1), new V2(100, 0)); s.Matar(c, null, "x"); m.Correr(0.2f); Monito a = s.MonitoDe(0); Ver.Si(a != c && a.Fantasma && c.Jugador < 0, "queda de fantasma y su cuerpo en el suelo");
            V3 p = a.Pos; m.Correr(1f, () => s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Saltar))); Ver.Si(a.Pos.Z > p.Z + 4f && a.Pos.Y > p.Y + 2f, "vuela " + a.Pos); m.Correr(20f, () => s.Entrada(0, Armar.Ent(new V2(-1, 0), Boton.Correr))); Ver.Si(a.Pos.X < -200f, "sin correa: " + a.Pos);
            s.Mensaje(0, new MensajeCliente { Tipo = "fantasma", Txt = "siguiente" }); s.CrearNpc("quiltro", a.Mov.Pos.XZ + new V2(2, 0)); s.Mensaje(0, new MensajeCliente { Tipo = "fantasma", Txt = "asustar" }); Ver.Si(m.O.Avisos.Contains("susto:9") && m.R.De(c).Sustos == 1, "asusta al quiltro y se le anota a el");
            s.Revivir(c, null, 50f); m.Correr(0.1f); Ver.Si(s.MonitoDe(0) == c && c.EnPie && !s.Monitos.Contains(a), "revivido vuelve a su cuerpo");
            s.Matar(c, null, "x"); int s2 = s.Entrar("tarde"); m.Correr(2.5f); Monito z = s.MonitoDe(s2); Ver.Si(z != null && z.Fantasma, "el que llega tarde y sin cuerpo tambien pena");
        }
        [Prueba] static void NoAsignaPorTick()
        {
            Mesa m = Poner(8, 4); m.Correr(20f); Sala s = m.S; for (int i = 0; i < 60; i++) s.Avanzar(); long a = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 600; i++) { s.Eventos.Clear(); m.R.Tick(Reglas.Dt); m.R.Despues(Reglas.Dt); }
            long b = GC.GetAllocatedBytesForCurrentThread() - a; Ver.Si(b < 4096, "asigna " + b + " bytes en 600 ticks");
        }
    }
}
