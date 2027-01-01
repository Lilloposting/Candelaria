using System;
using System.Collections.Generic;
using System.IO;

namespace Cande.Pruebas
{
    /// <summary>Un pueblo plano y grande, con todas las paradas y casas cerca y lejos por una avenida recta hacia el norte.</summary>
    sealed class MundoAvenida : IMundo
    {
        readonly List<Lugar> lug = new List<Lugar>(); readonly List<CasaAmigo> cas = new List<CasaAmigo>(); readonly List<V3> ban = new List<V3>(); readonly bool[] rejas = new bool[16];
        public MundoAvenida()
        {
            L("candelaria", "Candelaria", "disco", 0, 0, 24, 22, "inicio"); L("liquidos", "Líquidos", "botilleria", 40, 20, 12, 12, "compra"); L("mcdonalds", "McDo", "comida", 30, 330, 24, 18, "compra"); L("copec_dehesa", "Copec Av. La Dehesa", "bencinera", -30, 720, 26, 24, "compra");
            L("copec_pronto", "Pronto Copec", "bencinera", 30, 900, 26, 24, "compra"); L("farmacia", "Farmacia", "salud", -30, 480, 14, 13, "farmacia"); L("plaza_corral", "Plaza del Corral", "plaza", -60, 160, 20, 20, "evento"); L("cerro", "El cerro", "parque", 90, 560, 12, 12, "mirador"); L("cda", "CDA", "deporte", 80, 640, 26, 15, "evento");
            L("portal", "Portal", "mall", 90, 100, 58, 46, "refugio"); L("wendys", "KFC", "comida", -40, 260, 18, 15, "cura"); L("streat", "Streat", "comida", -50, 1000, 16, 16, "cura"); L("pumptrack", "Pumptrack", "deporte", 80, 820, 40, 24, "evento");
            C("lillo", 0, 1230); C("pepo", 30, 480); C("abdo", -60, 600); C("tala", 0, 1100, true); C("maluk", 60, 250); ban.Add(new V3(-20, 0, 560)); ban.Add(new V3(20, 0, 60));
        }
        void L(string id, string nombre, string tipo, float x, float z, float a, float b, string f) { lug.Add(new Lugar { Indice = lug.Count, Id = id, Nombre = nombre, Tipo = tipo, Pos = new V2(x, z), Tam = new V2(a, b), Entrada = new V2(x + (x > 0 ? -1f : 1f) * (a * 0.5f + 1f), z), RumboEntrada = x > 0 ? -Mate.PI * 0.5f : Mate.PI * 0.5f, Funcion = f }); }
        void C(string a, float x, float z, bool lejos = false) { cas.Add(new CasaAmigo { Indice = cas.Count, Id = "casa_" + a, Apodo = a, Pos = new V2(x, z + 12f), Tam = new V2(14, 11), Entrada = new V2(x, z + 6f), Reja = new V2(x, z), RumboReja = Mate.PI, Lejos = lejos }); }
        public IList<Lugar> Lugares { get { return lug; } }
        public IList<CasaAmigo> Casas { get { return cas; } }
        public IList<V3> Bancas { get { return ban; } }
        public V2 Min { get { return new V2(-300, -300); } }
        public V2 Max { get { return new V2(300, 1400); } }
        public Lugar BuscarLugar(string id) { return lug.Find(l => l.Id == id); }
        public CasaAmigo BuscarCasa(string a) { return cas.Find(c => c.Apodo == a); }
        public float Suelo(float x, float z, float y) { return 0f; }
        public V3 Mover(V3 p, V3 d, float r, float h, out Choque c) { c = new Choque(); V3 q = p + d; q.X = Mate.Limitar(q.X, -300, 300); q.Z = Mate.Limitar(q.Z, -300, 1400); return q; }
        public bool Libre(V3 p, float r, float h) { return true; }
        public bool Ve(V3 a, V3 b) { return true; }
        public bool Ruta(V2 de, V2 a, List<V2> p, ModoRuta m) { p.Clear(); p.Add(a); return true; }
        public V2 Caminable(V2 p) { return p; }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return c + Mate.Dir(az.Entre(0f, Mate.DosPI)) * az.Entre(min, max); }
        public V2 PuntoAuto(V2 p, out float r) { r = 0f; return new V2(0, p.Z); }
        public bool RutaAuto(V2 de, V2 a, List<V2> p) { p.Clear(); p.Add(a); return true; }
        public TipoSuelo Tipo(float x, float z) { return TipoSuelo.Asfalto; }
        public bool EnRio(float x, float z) { return x > 15f && x < 45f && z > 320f && z < 324f; }      // pasa justo por debajo del McDo, para probar que adentro nadie se moja
        public bool SoloAuto(float x, float z) { return false; }
        public void AbrirReja(int c, bool a) { rejas[c] = a; }
        public bool RejaAbierta(int c) { return rejas[c]; }
        public void CortarPuente(int i, bool c) { }
        public int Puentes { get { return 0; } }
    }

    static partial class PruebaParadas
    {
        static string json;
        static Catalogo Fichas()
        {
            if (json == null) { DirectoryInfo d = new DirectoryInfo(Directory.GetCurrentDirectory()); const string cual = "Assets/Candelaria/Resources/Datos/personajes.json"; while (d != null && !File.Exists(Path.Combine(d.FullName, cual))) d = d.Parent; Ver.Si(d != null, "no encuentro " + cual); json = File.ReadAllText(Path.Combine(d.FullName, cual)); }
            return Catalogo.Leer(json);
        }
        static void Dice(string s) { Console.WriteLine("       " + s); }

        /// <summary>Una sala con jugadores de prueba. Los amigos de la máquina se sacan para que el grupo sea exacto, salvo que se pidan.</summary>
        sealed class Mesa
        {
            public Sala S; public ModuloParadas P; public MundoConInteriores W; public readonly List<Monito> J = new List<Monito>(); public float Puntaje = 90f, Demora = 6f; readonly Dictionary<int, float> minis = new Dictionary<int, float>(); readonly Dictionary<int, string> tipos = new Dictionary<int, string>(); public readonly List<Evento> Vistos = new List<Evento>(); public bool Contesta = true; public string Avisos = "";
            public Mesa(int n, int semilla = 5, bool solos = true, string[] fichas = null)
            {
                W = new MundoConInteriores(new MundoAvenida()); S = new Sala(W, PruebaParadas.Fichas(), semilla); P = new ModuloParadas(); P.Autopiloto = m => m.Jugador >= 0; S.Con(P); S.AlAviso += (c, q, t) => { if (c.StartsWith("mision")) Avisos += c + ":" + t + " "; };
                for (int i = 0; i < n; i++) { int k = S.Entrar("J" + i); if (fichas != null && i < fichas.Length) S.Mensaje(k, new MensajeCliente { Tipo = "elegir", Txt = fichas[i] }); }
                S.Empezar(semilla); while (S.Fase == Fase.Intro) S.Avanzar(); for (int i = 0; i < n; i++) J.Add(S.MonitoDe(i)); if (solos) foreach (Monito m in new List<Monito>(S.Monitos)) if (m.Jugador < 0) { m.Llego = true; m.Mov.Estado = Estado.Adentro; }
                foreach (Monito m in J) { m.Curadera = 45f; m.Sueno = 60f; }
            }
            public void Paso()
            {
                S.Avanzar(); foreach (Evento e in S.Eventos) { Vistos.Add(e); if (e.Tipo == TipoEvento.Mini) { minis[e.Para] = 0f; tipos[e.Para] = e.Txt.Split('|')[0]; } if (e.Tipo == TipoEvento.MiniFin) minis.Remove(e.Para); }
                if (!Contesta) return; foreach (int k in new List<int>(minis.Keys)) { minis[k] += Reglas.Dt; if (minis[k] > Demora) { minis.Remove(k); Mensaje(k, tipos[k], (int)Puntaje); } }
            }
            /// <summary>Contesta un minijuego y anota lo que salió entre ticks, igual que la red.</summary>
            public void Mensaje(int slot, string tipo, int puntaje) { int d = S.Eventos.Count; S.Mensaje(slot, new MensajeCliente { Tipo = "mini", Txt = tipo, A = puntaje, N = 1 }); for (int i = d; i < S.Eventos.Count; i++) Vistos.Add(S.Eventos[i]); }
            public void Correr(float seg, Func<bool> hasta = null) { int n = (int)(seg * Reglas.Hz); for (int i = 0; i < n && S.Fase == Fase.Run && (hasta == null || !hasta()); i++) Paso(); }
            /// <summary>Se para en ese punto y aprieta E.</summary>
            public void Usar(Monito m, string texto) { foreach (Interactuable i in new List<Interactuable>(S.Interactuables)) { if (i.Borrar) continue; string t = i.Texto(m); if (t == null || !t.StartsWith(texto)) continue; LocalInterior l = P.LocalDe(m); if ((l == null) != (W.En(i.Pos) == null) || l != null && W.En(i.Pos) != l) continue; i.Hacer(m); return; } Ver.Si(false, "no hay nada que diga \"" + texto + "\""); }
            public void Entrar(string lugar, int cuantos = 99) { LocalInterior l = W.Local(lugar); for (int i = 0; i < J.Count && i < cuantos; i++) { S.Mandar(J[i], l.Afuera); Ver.Si(P.Entrar(J[i], l), "entra " + i); } Paso(); foreach (Monito m in J.GetRange(0, Math.Min(cuantos, J.Count))) Ver.Si(P.LocalDe(m) == l && W.En(m.Pos) == l, "está adentro: " + m.Pos); }
            public T Mision<T>(string id) where T : MisionParada { return (T)P.Mision(id); }
            public int Veces(string prefijo) { int n = 0; foreach (Evento e in Vistos) if (e.Txt != null && e.Txt.StartsWith(prefijo)) n++; return n; }
        }

        // ---------- los locales ----------
        [Prueba] static void PlanosSinRincones()
        {
            MundoConInteriores w = new MundoConInteriores(new MundoAvenida()); List<V2> r = new List<V2>(); int puntos = 0; Ver.Si(w.Locales.Count == 9, "4 locales, pronto y 4 casas con after: " + w.Locales.Count);
            foreach (PlanoInterior p in MedidasInteriores.Todos)
            {
                LocalInterior l = w.Locales.Find(x => x.Plano == p); List<PuntoInterior> todos = new List<PuntoInterior>(p.Puntos); todos.AddRange(p.Sitios);
                foreach (PuntoInterior q in todos)
                {
                    V3 a = l.AMundo(p.Puerta), b = l.AMundo(q.Pos); if (q.Id == "dormido" || q.Id == "pelotero") b = w.CaminableEn(b); foreach (bool corre in new[] { false, true })
                    {
                        Ver.Si(w.RutaEn(a, b, r), p.Id + ": no hay ruta a " + q.Id); EstadoMov e = new EstadoMov { Pos = a, EnSuelo = true, Pila = 100f }; ParamMov pm = ParamMov.Normal; int k = 0, t = 0; while (k < r.Count && t++ < 900) { V2 v = r[k] - e.Pos.XZ; if (v.Largo < 0.3f) { k++; continue; } Movimiento.Paso(ref e, new Entrada { Mover = v.Normal, Botones = corre ? Boton.Correr : Boton.Nada }, pm, w); }
                        Ver.Si(k == r.Count, p.Id + ": se pega yendo a " + q.Id + " en " + l.ALocal(e.Pos)); Ver.Si(V2.Dist(e.Pos.XZ, b.XZ) < Math.Max(0.7f, q.Radio), p.Id + ": lejos de " + q.Id + " " + V2.Dist(e.Pos.XZ, b.XZ));
                    }
                    puntos++;
                }
                for (int k = 0; k < 6; k++) Ver.Si(w.Libre(l.AMundo(p.Aparecer(k)), Reglas.Radio, Reglas.Alto), p.Id + ": aparecer " + k);
            }
            Dice(puntos + " puntos alcanzables, corriendo y caminando");
        }
        [Prueba] static void NadieAtraviesaMuebles()
        {
            MundoConInteriores w = new MundoConInteriores(new MundoAvenida()); Azar az = new Azar(4); List<V2> r = new List<V2>(); int saltos = 0;
            foreach (PlanoInterior p in MedidasInteriores.Todos)
            {
                LocalInterior l = w.Locales.Find(x => x.Plano == p);
                for (int v = 0; v < 60; v++)
                {
                    EstadoMov e = new EstadoMov { Pos = l.AMundo(p.Aparecer(v)), EnSuelo = true, Pila = 100f }; ParamMov pm = ParamMov.Normal; pm.PilaInfinita = true; V2 d = new V2(0, 1);
                    for (int t = 0; t < 420; t++)
                    {
                        if (t % 17 == 0) d = Mate.Dir(az.Entre(0f, Mate.DosPI)); if (t % 90 == 45) { e.Vel = (Mate.Dir(az.Entre(0f, Mate.DosPI)) * az.Entre(6f, 14f)).Con(az.Entre(1f, 5f)); e.EnSuelo = false; e.Estado = Estado.Flop; e.T = -1f; }
                        if (e.Estado == Estado.Flop && e.T >= 0f && e.EnSuelo) e.Estado = Estado.DePie; bool alto = e.Pos.Y > l.Piso + 0.7f; Movimiento.Paso(ref e, new Entrada { Mover = d, Botones = Boton.Correr | (t % 23 < 12 ? Boton.Saltar : Boton.Nada) }, pm, w); if (!alto && e.Pos.Y > l.Piso + 0.7f && e.EnSuelo) saltos++;
                        V3 q = l.ALocal(e.Pos); Ver.Si(Math.Abs(q.X) <= p.MedioX - 0.37f && Math.Abs(q.Z) <= p.MedioZ - 0.37f && q.Y >= -0.01f && q.Y + Reglas.Alto <= p.Alto + 0.02f, p.Id + ": se salió en " + q + " " + e.Estado);
                    }
                    // donde haya quedado, encuentra la puerta
                    Ver.Si(w.RutaEn(e.Pos, l.AMundo(p.Puerta), r), p.Id + ": atrapado en " + l.ALocal(e.Pos));
                }
            }
            Ver.Si(saltos > 0, "los mostradores se pueden saltar"); Dice(saltos + " veces se subieron a algo");
        }
        [Prueba] static void AdentroNoSeVeNiSeMoja()
        {
            Mesa z = new Mesa(1); Monito m = z.J[0]; LocalInterior l = z.W.Local("mcdonalds"); z.Entrar("mcdonalds"); V3 arriba = l.Centro.Con(1f);
            Ver.Si(!z.W.Ve(arriba, m.Pos + new V3(0, 1f, 0)), "de la calle no se ve para adentro"); Ver.Si(!z.W.Ve(l.AMundo(new V3(-10f, 1.5f, 6f)), l.AMundo(new V3(-10f, 1.5f, 0f))), "el muro de la cocina tapa"); Ver.Si(z.W.Ve(l.AMundo(new V3(-2f, 1.5f, 6.5f)), l.AMundo(new V3(-2f, 1.5f, 0f))), "por encima del mostrador se ve"); Ver.Si(!z.W.Ve(l.AMundo(new V3(-2f, 0.5f, 6.5f)), l.AMundo(new V3(-2f, 0.5f, 0f))), "agachado detrás, no");
            float vida = m.Vida; z.Correr(5f); Ver.Cerca(m.Vida, vida, 0.1f, "el río de abajo no moja"); Ver.Si(z.P.LocalDe(m) == l, "sigue adentro"); Ver.Cerca(z.W.Suelo(l.Centro.X, l.Centro.Z, 2f), 0f, 0f, "arriba el suelo es el del pueblo");
            // una jefa pegada a la puerta no entra ni pega
            Npc j = z.S.CrearNpc("hartmann", l.Afuera); z.S.Danar(m, j, 50f, "jefa"); Ver.Cerca(m.Vida, vida, 0.1f, "no le llega el brazo"); j.Poner(l.AMundo(new V3(0, 0, 0))); z.Correr(1f); Ver.Si(z.W.En(j.Pos) == null, "si aparece adentro, la sacan");
        }
        static int Fundidos(Mesa z, int a) { return z.Vistos.FindAll(e => AvisosParada.Es(e, AvisosParada.Puerta) && e.A == a).Count; }
        [Prueba] static void PuertasCargadosCosasYFantasmas()
        {
            Mesa z = new Mesa(4); z.P.Autopiloto = null; Sala s = z.S; LocalInterior l = z.W.Local("copec_dehesa"); z.Entrar("copec_dehesa"); Monito a = z.J[0], b = z.J[1], c = z.J[2], d = z.J[3];
            z.Correr(ModuloParadas.SinSalir); z.Usar(a, "Salir"); Ver.Si(z.P.LocalDe(a) == null && V2.Dist(a.Pos.XZ, l.Afuera) < 3f && a.Pos.Y > -1f, "sale a la vereda " + a.Pos); Ver.Si(AprietaE(z, 0, "Entrar a la Copec") && Fundidos(z, l.Indice) == 1, "un fundido al entrar: " + Fundidos(z, l.Indice)); z.Correr(ModuloParadas.SinSalir); Ver.Si(AprietaE(z, 0, "Salir") && Fundidos(z, -1) == 1, "y uno al salir"); Ver.Si(!z.Vistos.Exists(e => e.Tipo == TipoEvento.Cine), "sin el fundido a negro de la interfaz");
            s.Dar(b, "completo"); s.AlSuelo(b, Reglas.ManoDer); Objeto o = s.Objetos[s.Objetos.Count - 1]; Ver.Si(z.W.En(o.Pos) == l && V3.Dist(o.Pos, b.Pos) < 2f, "lo que se cae queda adentro: " + o.Pos);
            // uno se noquea: entre dos lo sacan a caballito
            s.Matar(d, null, "x"); z.Correr(0.2f); Monito f = s.MonitoDe(3); Ver.Si(f.Fantasma && z.W.En(f.Pos) == l && f.Pos.Y > l.Piso, "el fantasma aparece adentro, con su cuerpo (sale volando cuando quiere): " + f.Pos); Ver.Si(z.P.LocalDe(d) == l && z.W.En(d.Pos) == l, "el cuerpo queda adentro");
            b.Poner(z.W.CaminableEn(d.Pos + new V3(0.8f, 0, 0))); c.Poner(z.W.CaminableEn(d.Pos + new V3(-0.8f, 0, 0))); Ver.Si(s.Cargar(b, d) && s.Cargar(c, d), "lo toman"); z.Correr(0.3f); Ver.Si(s.Cargadores(d) == 2, "entre dos"); s.Soltar(c); s.Soltar(b); z.Correr(0.2f); Ver.Si(z.P.LocalDe(d) == l && z.W.En(d.Pos) == l, "si lo sueltan adentro queda adentro: " + d.Pos);
            b.Poner(z.W.CaminableEn(d.Pos + new V3(0.8f, 0, 0))); c.Poner(z.W.CaminableEn(d.Pos + new V3(-0.8f, 0, 0))); Ver.Si(s.Cargar(b, d) && s.Cargar(c, d), "de nuevo"); z.Correr(0.2f); z.P.Salir(b); z.Correr(0.3f); Ver.Si(s.Cargadores(d) == 2 && z.P.LocalDe(d) == null && z.P.LocalDe(c) == null && d.Pos.Y > -2f, "salen los tres juntos: " + s.Cargadores(d) + " " + d.Pos + c.Pos);
        }
        [Prueba] static void DormirseAdentroEsElFinalDeEseLugar()
        {
            Mesa z = new Mesa(2); z.P.Autopiloto = null; z.Entrar("mcdonalds"); Monito a = z.J[0]; a.Sueno = 99.95f; z.J[1].Sueno = 0f; z.Correr(1f); Ver.Si(a.Mov.Estado == Estado.Durmiendo, "cabecea"); z.Correr(Reglas.TiempoDespertar + 1f, () => { z.J[1].Quieto = 0f; return false; }); Ver.Si(a.Llego && a.Donde == "lugar:mcdonalds", "amaneció en el McDo: " + a.Donde); Ver.Si(z.S.Fase == Fase.Run, "el otro sigue");
        }

        // ---------- McDo ----------
        [Prueba] static void ElBajonSeGana()
        {
            foreach (int n in new[] { 1, 2, 8 }) for (int k = 0; k < 4; k++)
                {
                    Mesa z = new Mesa(n, 20 + k); z.Puntaje = 100f; z.Entrar("mcdonalds"); MisionMcdo mi = z.Mision<MisionMcdo>("mcdo"); float sueno = z.J[0].Sueno, max = z.J[0].VidaMax; z.Usar(z.J[0], "Pedir el bajón"); Ver.Si(mi.Jugando, "parte"); z.Correr(92f, () => !mi.Jugando);
                    Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, n + " jugadores, semilla " + k + ": " + mi.Ultima + " · " + mi.QueToca + " · " + mi.T.ToString("0") + " s"); Ver.Si(mi.T > 20f && mi.T < 91f, "dura " + mi.T);
                    Monito m = z.J[0]; Ver.Si(m.Sueno < sueno - 25f, "baja el sueño: " + m.Sueno); Ver.Cerca(m.VidaMax, max * 1.2f, 0.1f, "20% más de vida"); Ver.Si(m.Tiene("guata_llena") && m.Paradas.Contains("mcdonalds"), "premio y parada"); Ver.Si(z.P.Sellos == 1 && z.Veces("sello|mcdo") >= 1, "sello"); foreach (Monito o in z.J) Ver.Si(!o.TieneItem("bandeja"), "la bandeja no sale de ahí");
                    if (k == 0) { Dice(n + " jugadores: " + mi.T.ToString("0") + " s, " + mi.Ultima + ", " + mi.Gente.Count + " participaron"); z.P.Autopiloto = null; m.SinDano = 0f; s: ; z.Correr(ModuloParadas.GuataSegundos + 1f, () => { foreach (Monito o in z.J) { o.Quieto = 0f; o.Sueno = 10f; } return false; }); Ver.Cerca(m.VidaMax, max, 0.1f, "se le pasa a los 4 minutos"); if (n < 0) goto s; }
                }
        }
        [Prueba] static void ElBajonSePierdeOSeAbandona()
        {
            Mesa z = new Mesa(1); z.Entrar("mcdonalds"); MisionMcdo mi = z.Mision<MisionMcdo>("mcdo"); z.P.Autopiloto = null; z.Contesta = false; z.Usar(z.J[0], "Pedir el bajón"); z.Correr(100f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Perdida && z.P.Sellos == 0 && !z.J[0].Tiene("guata_llena"), "sin hacer nada se pierde: " + mi.Ultima); Ver.Si(mi.T <= 91f, "a los 90 s"); z.J[0].Sueno = 20f; z.Correr(26f); Ver.Si(mi.Disponible(z.J[0]), "se puede intentar de nuevo");
            z.Usar(z.J[0], "Pedir el bajón"); z.Correr(3f); z.P.Salir(z.J[0]); z.Correr(8f); Ver.Si(!mi.Jugando && mi.Ultima == EstadoMision.Abandonada, "irse es abandonar: " + mi.Ultima); Ver.Si(z.Avisos.Contains("mision_abandonada:mcdo"), z.Avisos);
            // pedir cualquier cosa: igual se come, pero no sale perfecta
            Mesa y = new Mesa(3, 9); y.Puntaje = 10f; y.Entrar("mcdonalds"); MisionMcdo mj = y.Mision<MisionMcdo>("mcdo"); y.Usar(y.J[0], "Pedir el bajón"); y.Correr(92f, () => !mj.Jugando); Ver.Si(mj.Ultima != EstadoMision.Perfecta && mj.Aciertos == 0, "pedido malo: " + mj.Ultima);
        }
        [Prueba] static void LaBandejaSeCaeSiCorres()
        {
            int corriendo = 0, despacio = 0; for (int k = 0; k < 10; k++) foreach (bool corre in new[] { true, false })
                {
                    Mesa z = new Mesa(1, 50 + k); z.Puntaje = 100f; z.Entrar("mcdonalds"); MisionMcdo mi = z.Mision<MisionMcdo>("mcdo"); z.Usar(z.J[0], "Pedir el bajón"); Monito m = z.J[0]; z.Correr(80f, () => mi.Quien() == m); if (mi.Quien() != m) continue; z.P.Autopiloto = null; z.S.Asientos[0].Entradas.Clear(); ushort q = 0; m.Curadera = 60f; List<V2> r = new List<V2>(); PuntoInterior p; mi.L.Plano.Punto("mesa_grupo", out p); V3 meta = mi.L.AMundo(p.Pos); bool cayo = false;
                    for (int t = 0; t < 400 && !cayo && V3.Dist(m.Pos, meta) > 1f; t++) { z.W.RutaEn(m.Pos, meta, r); V2 d = r.Count > 0 ? (r[0] - m.Pos.XZ).Normal : new V2(0, 0); bool para = !corre && mi.Vuelco > 0.55f || !corre && mi.Vuelco > 0.2f && m.Vel.XZ.Largo < 0.3f; z.S.Entrada(0, new Entrada { Seq = q++, Mover = para ? new V2(0, 0) : d, Rumbo = Mate.Rumbo(d), Botones = corre ? Boton.Correr : Boton.Nada }); z.Paso(); cayo = mi.Quien() == null; }
                    if (cayo) { if (corre) corriendo++; else despacio++; }
                }
            Dice("de 10: corriendo se cae " + corriendo + ", despacio " + despacio); Ver.Si(corriendo >= 7 && despacio <= 3, "corriendo " + corriendo + ", despacio " + despacio);
        }
        [Prueba] static void SeDuermeOSeDesconectaElDeLaBandeja()
        {
            Mesa z = new Mesa(3, 12); z.Puntaje = 100f; z.Entrar("mcdonalds"); MisionMcdo mi = z.Mision<MisionMcdo>("mcdo"); z.Usar(z.J[0], "Pedir el bajón"); z.Correr(80f, () => mi.Quien() != null); Monito m = mi.Quien(); Ver.Si(m != null, "alguien la lleva"); m.Sueno = 100f; z.Paso(); z.Paso(); Ver.Si(m.Mov.Estado == Estado.Durmiendo, "se durmió: " + m.Mov.Estado); z.Correr(1f); Ver.Si(mi.Quien() != m, "ya no la tiene"); z.Correr(60f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, "la termina otro: " + mi.Ultima); Ver.Si(m.EnPie, "y lo despertaron");
            Mesa y = new Mesa(3, 13); y.Puntaje = 100f; y.Entrar("mcdonalds"); mi = y.Mision<MisionMcdo>("mcdo"); y.Usar(y.J[0], "Pedir el bajón"); y.Correr(80f, () => mi.Quien() != null); m = mi.Quien(); Ver.Si(m != null, "alguien la lleva"); y.S.Salir(m.Jugador); y.Correr(60f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, "se desconectó: sigue la máquina y ganan: " + mi.Ultima);
            // todos se duermen adentro: la misión se corta sola
            Mesa x = new Mesa(2, 14); x.Entrar("mcdonalds"); mi = x.Mision<MisionMcdo>("mcdo"); x.Usar(x.J[0], "Pedir el bajón"); foreach (Monito o in x.J) o.Sueno = 100f; x.Correr(10f, () => !mi.Jugando); Ver.Si(!mi.Jugando && mi.Ultima == EstadoMision.Abandonada, "nadie en pie: " + mi.Ultima);
            // se desconecta en medio de un minijuego
            Mesa w = new Mesa(2, 15); w.Contesta = false; w.Entrar("mcdonalds"); mi = w.Mision<MisionMcdo>("mcdo"); w.Usar(w.J[0], "Pedir el bajón"); w.Correr(40f, () => w.J[0].Mini != "" || w.J[1].Mini != ""); Monito d = w.J[0].Mini != "" ? w.J[0] : w.J[1]; Ver.Si(d.Mini == "preguntas", "le tocó pedir"); w.S.Salir(d.Jugador); w.Correr(1f); Ver.Si(d.Mini == "" && d.Jugador < 0, "se cierra"); Ver.Si(mi.Jugando, "la misión sigue");
        }

        // ---------- Copec ----------
        [Prueba] static void ElCompletoSeGanaYSePierde()
        {
            foreach (int n in new[] { 1, 2, 8 }) for (int k = 0; k < 4; k++)
                {
                    Mesa z = new Mesa(n, 30 + k); z.Puntaje = 95f; z.Demora = 9f; z.Entrar("copec_dehesa"); MisionCopec mi = z.Mision<MisionCopec>("copec"); Monito m = z.J[0]; m.Bateria = 20f; z.Usar(m, "Hacer la fila"); z.Correr(90f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, n + " jugadores, semilla " + k + ": " + mi.Ultima + " · " + mi.QueToca + " fila " + mi.Fila);
                    Ver.Si(m.Tiene("respeto") && m.Sueno < 45f && m.Bateria > 90f, "respeto, sueño y batería: " + m.Sueno + " " + m.Bateria); if (k == 0) Dice(n + " jugadores: " + mi.T.ToString("0") + " s, " + mi.Ultima);
                }
            // le pegan a todos: queda convencerlo o el video. Alguna vez sale y alguna vez no
            int gana = 0, pierde = 0; for (int k = 0; k < 16; k++) { Mesa z = new Mesa(1, 60 + k); z.Puntaje = 0f; z.Entrar("copec_dehesa"); MisionCopec mi = z.Mision<MisionCopec>("copec"); z.Usar(z.J[0], "Hacer la fila"); z.Correr(95f, () => !mi.Jugando); if (mi.Ultima == EstadoMision.Perdida) pierde++; else gana++; Ver.Si(z.J[0].Vida >= 10f, "aquí no se muere nadie"); Ver.Si(mi.Ultima != EstadoMision.Perfecta, "no es perfecta"); }
            Dice("perdiendo los cornetes: " + gana + " igual lo logran, " + pierde + " no"); Ver.Si(gana > 0 && pierde > 0, gana + "/" + pierde);
            Mesa a = new Mesa(1); a.Entrar("copec_dehesa"); MisionCopec mc = a.Mision<MisionCopec>("copec"); a.Usar(a.J[0], "Hacer la fila"); a.P.Autopiloto = null; a.Correr(4f); a.P.Salir(a.J[0]); a.Correr(8f); Ver.Si(mc.Ultima == EstadoMision.Abandonada, "abandona");
            // apuestas: se devuelven si la pelea se corta y pagan doble si gana
            Mesa y = new Mesa(3, 8); y.P.Autopiloto = null; y.Contesta = false; y.Entrar("copec_dehesa"); mc = y.Mision<MisionCopec>("copec"); y.Usar(y.J[0], "Hacer la fila"); y.S.DarPlata(y.J[1], 3); y.Usar(y.J[0], "Buscarle el odio"); y.Usar(y.J[1], "Apostarle"); y.Usar(y.J[1], "Apostarle"); Ver.Si(y.J[1].Plata == 1, "apostó 2"); y.P.Minis.Cerrar(y.J[0]); Ver.Si(y.J[1].Plata == 3, "se devuelven: " + y.J[1].Plata); y.Usar(y.J[0], "Buscarle el odio"); y.Usar(y.J[1], "Apostarle"); y.Correr(5f); y.S.Mensaje(0, new MensajeCliente { Tipo = "mini", Txt = "cornetes", A = 100, N = 1 }); Ver.Si(y.J[1].Plata == 4 && mc.Respetado, "cobra doble: " + y.J[1].Plata);
        }
        [Prueba] static void CornetesDeEncuentroValenAdentro()
        {
            Mesa z = new Mesa(2); z.P.Autopiloto = null; LocalInterior l = z.W.Local("copec_dehesa"); z.S.Mandar(z.J[0], l.Afuera); z.Paso(); z.S.Aviso("gano_mini", z.J[0], "cornetes"); z.Entrar("copec_dehesa"); z.Usar(z.J[1], "Hacer la fila"); Ver.Si(z.Mision<MisionCopec>("copec").Respetado, "el choro se acuerda");
        }

        // ---------- Líquidos ----------
        [Prueba] static void CierraEnUnMinuto()
        {
            foreach (int n in new[] { 1, 3, 8 }) for (int k = 0; k < 4; k++)
                {
                    Mesa z = new Mesa(n, 40 + k); z.Entrar("liquidos"); MisionLiquidos mi = z.Mision<MisionLiquidos>("liquidos"); Monito m = z.J[0]; z.P.Autopiloto = null; z.Correr(4f); Ver.Si(!mi.Jugando && mi.Cortina >= 1f, "entrar a mirar no baja la cortina"); z.P.Autopiloto = o => true; z.Usar(m, "Sacar el pisco"); Ver.Si(mi.Jugando, "parte con la primera cosa"); z.Correr(85f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, n + " jugadores, semilla " + k + ": " + mi.Ultima + " · " + mi.QueToca + " en caja " + mi.EnCaja + " de " + mi.Piden + " falta " + mi.Falta);
                    if (k == 0) Dice(n + " jugadores: " + mi.T.ToString("0") + " s, " + mi.Ultima); Ver.Si(m.Tiene("maletin"), "maletín"); m.Curadera = 40f; float c = m.Curadera; m.Items[3] = null; Ver.Si(z.P.UsarPremio(m, "maletin") && m.Curadera > c + 5f, "toma del maletín sin manos"); Ver.Si(m.Efectos.Exists(e => e.Clave == "copete" && e.Queda > Reglas.CopeteDura * 1.4f), "el copete dura más");
                    z.Correr(85f, () => mi.Cerrada); Ver.Si(mi.Cerrada && mi.Cortina <= 0f, "la cortina llega al suelo igual"); z.Paso(); foreach (Monito o in z.J) Ver.Si(z.P.LocalDe(o) == null, "todos afuera"); Ver.Si(!z.P.Entrar(m, mi.L), "ya no se entra"); z.P.Autopiloto = null; z.Correr(MisionLiquidos.Descanso + 2f, () => { foreach (Monito o in z.J) { o.Quieto = 0f; o.Sueno = 10f; } return false; }); Ver.Si(mi.Cerrada, "si todos tienen el maletín, no vuelve a abrir");
                }
        }
        [Prueba] static void LiquidosSePierdeYNadieQuedaEncerrado()
        {
            Mesa z = new Mesa(3, 3); z.P.Autopiloto = null; z.Entrar("liquidos"); MisionLiquidos mi = z.Mision<MisionLiquidos>("liquidos"); z.Usar(z.J[0], "Sacar el pisco"); z.Correr(5f); Monito a = z.J[0], b = z.J[1]; b.Sueno = 100f; z.Correr(0.5f); Ver.Si(b.Mov.Estado == Estado.Durmiendo, "se durmió uno adentro"); z.S.Salir(2); z.Correr(80f, () => mi.Cerrada); z.Paso();
            Ver.Si(mi.Ultima == EstadoMision.Perdida, "se pierde: " + mi.Ultima); foreach (Monito o in z.J) Ver.Si(z.P.LocalDe(o) == null && o.Pos.Y > -2f, "quedó encerrado " + o.Ficha.Id + " " + o.Pos); Ver.Si(!a.Tiene("maletin"), "sin premio");
            // abandonar y volver antes de que cierre
            Mesa y = new Mesa(1, 4); y.P.Autopiloto = null; y.Entrar("liquidos"); mi = y.Mision<MisionLiquidos>("liquidos"); y.Usar(y.J[0], "Sacar el hielo"); y.Correr(4f); y.P.Salir(y.J[0]); y.Correr(16f); Ver.Si(mi.Ultima == EstadoMision.Abandonada && !mi.Cerrada, "abandona"); y.Entrar("liquidos"); y.Correr(2f); Ver.Si(mi.Jugando && mi.Queda < 62f, "vuelve con el tiempo que quedaba: " + mi.Queda);
            // rodar con la promo sin pagar: a veces resulta y a veces va preso
            int preso = 0, zafa = 0; for (int k = 0; k < 24; k++) { Mesa x = new Mesa(1, 70 + k); x.P.Autopiloto = null; x.Entrar("liquidos"); mi = x.Mision<MisionLiquidos>("liquidos"); foreach (string q in new[] { "Sacar el pisco", "Sacar la bebida", "Sacar el hielo", "Sacar los vasos" }) { x.Usar(x.J[0], q); x.Usar(x.J[0], "Dejar en la caja"); } Ver.Si(mi.Completa && mi.Falta > 0, "completa y sin pagar"); x.Correr(80f, () => { x.J[0].Sueno = 10f; return mi.Cortina < 0.34f; }); x.Usar(x.J[0], "Rodar sin pagar: 35% de ir preso"); if (x.J[0].Donde == "preso") preso++; else { zafa++; Ver.Si(x.J[0].Tiene("maletin") && x.P.LocalDe(x.J[0]) == null, "zafó con premio"); } }
            Dice("rodando sin pagar: " + zafa + " zafan, " + preso + " presos"); Ver.Si(preso > 0 && zafa > preso, zafa + "/" + preso);
        }

        // ---------- la plaza ----------
        static void ALaPlaza(Mesa z, int cuantos = 99) { MisionPlaza mi = z.Mision<MisionPlaza>("plaza"); for (int i = 0; i < z.J.Count && i < cuantos; i++) z.S.Mandar(z.J[i], mi.Centro.XZ + Mate.Dir(i * 0.8f) * 3f); z.Correr(1f); }
        [Prueba] static void HacerManoConElTuto()
        {
            foreach (int n in new[] { 1, 2, 7 }) for (int k = 0; k < 4; k++)
                {
                    Mesa z = new Mesa(n, 80 + k, true, new[] { "abdo", "risv", "lillo", "pepo", "tala", "ian", "vicho" }); foreach (Monito m in new List<Monito>(z.S.Monitos)) if (m.Jugador < 0) { if (m.Ficha.Id == "tuto") goto otra; z.S.Monitos.Remove(m); }
                    z.Puntaje = 85f; ALaPlaza(z); MisionPlaza mi = z.Mision<MisionPlaza>("plaza"); Ver.Si(mi.Tuto != null && mi.Tuto.Ficha.Id == "tuto", "el Tuto está en la plaza"); Monito t = mi.Tuto; z.Usar(z.J[0], "Hacer mano"); z.Correr(90f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, n + " jugadores, semilla " + k + ": " + mi.Ultima + " · " + mi.QueToca + " sospecha " + mi.Sospecha);
                    Ver.Si(mi.Tuto == null && t.EnPie && z.S.Monitos.Contains(t), "se suma al grupo"); if (k == 0) Dice(n + " jugadores: " + mi.T.ToString("0") + " s, " + mi.Ultima); Monito a = z.J[0]; a.Curadera = 40f; Ver.Si(z.P.UsarPremio(a, "dura") && a.Tiene("volado"), "volado cuando quiera");
                    otra: ;
                }
        }
        [Prueba] static void LaPlazaSePierdeYSeAbandona()
        {
            int pierde = 0; for (int k = 0; k < 10; k++) { Mesa z = new Mesa(2, 90 + k, true, new[] { "abdo", "risv" }); z.Puntaje = 5f; ALaPlaza(z); MisionPlaza mi = z.Mision<MisionPlaza>("plaza"); z.Usar(z.J[0], "Hacer mano"); z.Correr(90f, () => !mi.Jugando); if (mi.Ultima == EstadoMision.Perdida) pierde++; Ver.Si(!mi.Jugando, "termina"); Ver.Si(mi.Ultima != EstadoMision.Perfecta, "perfecta no"); } Dice("saludando mal: pierden " + pierde + " de 10"); Ver.Si(pierde >= 3, "casi siempre los cachan: " + pierde);
            Mesa y = new Mesa(2, 91, true, new[] { "abdo", "risv" }); ALaPlaza(y); MisionPlaza mj = y.Mision<MisionPlaza>("plaza"); y.Usar(y.J[0], "Hacer mano"); y.P.Autopiloto = null; y.Correr(3f); foreach (Monito m in y.J) y.S.Mandar(m, new V2(0, 0)); y.Correr(8f); Ver.Si(!mj.Jugando && mj.Ultima == EstadoMision.Abandonada, "se fueron: " + mj.Ultima); y.Correr(8f); Ver.Si(mj.Tuto == null, "al Tuto no lo dejan amarrado");
            // con el grupo lleno no se crea un noveno; con el Tuto en el grupo, precio de amigo
            Mesa x = new Mesa(8, 92, true, new[] { "abdo", "risv", "lillo", "pepo", "tala", "ian", "vicho", "beals" }); ALaPlaza(x); Ver.Si(x.Mision<MisionPlaza>("plaza").Tuto == null && x.S.Monitos.Count == 8, "sin noveno"); mj = x.Mision<MisionPlaza>("plaza"); x.Puntaje = 90f; x.Usar(x.J[0], "Hacer mano"); x.Correr(90f, () => !mj.Jugando); Ver.Si(mj.Ultima == EstadoMision.Ganada || mj.Ultima == EstadoMision.Perfecta, "con 8: " + mj.Ultima + " " + mj.QueToca);
            Mesa w = new Mesa(2, 93, true, new[] { "tuto", "risv" }); ALaPlaza(w); mj = w.Mision<MisionPlaza>("plaza"); Ver.Si(mj.Tuto == null, "ya venía"); w.Usar(w.J[0], "Hacer mano"); Ver.Si(w.Vistos.Count >= 0 && w.S.Eventos.Exists(e => e.Txt != null && e.Txt.Contains("Precio de amigo")), "precio de amigo");
            // se duerme uno y se desconecta el otro: no queda pegada
            Mesa v = new Mesa(2, 94, true, new[] { "abdo", "risv" }); ALaPlaza(v); mj = v.Mision<MisionPlaza>("plaza"); v.Usar(v.J[0], "Hacer mano"); v.Correr(3f); v.J[0].Sueno = 100f; v.S.Salir(1); v.Correr(95f, () => !mj.Jugando); Ver.Si(!mj.Jugando, "termina igual: " + mj.Ultima);
        }

        // ---------- todas por igual ----------
        static readonly string[] Cuatro = { "mcdo", "copec", "liquidos", "plaza" }, Ocho = { "abdo", "risv", "lillo", "pepo", "tala", "ian", "vicho", "beals" };
        static string Parte(string id) { return id == "mcdo" ? "Pedir el bajón" : id == "copec" ? "Hacer la fila" : id == "liquidos" ? "Sacar los vasos" : "Hacer mano"; }
        static Mesa Partir(string id, int n, int semilla, out MisionParada mi)
        {
            Mesa z = new Mesa(n, semilla, true, Ocho) { Puntaje = 95f }; mi = z.P.Mision(id); if (mi.L != null) z.Entrar(mi.L.Id); else ALaPlaza(z); z.Usar(z.J[0], Parte(id)); Ver.Si(mi.Jugando, id + " parte con " + n); return z;
        }
        [Prueba] static void GanarPerderYAbandonarCon1YCon8()
        {
            MisionParada mi; string dice = ""; foreach (string id in Cuatro) foreach (int n in new[] { 1, 8 })
                {
                    Mesa z = Partir(id, n, 401, out mi); z.Correr(95f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, id + " con " + n + " se gana: " + mi.Ultima); dice += id + " con " + n + ": " + mi.T.ToString("0") + " s, "; foreach (Monito m in z.J) Ver.Si(!z.P.LeFalta(m, id) || !mi.Gente.Contains(m), "cobró el que participó");
                    z = Partir(id, n, 402, out mi); z.P.Autopiloto = null; z.Contesta = false; z.Correr(100f, () => { foreach (Monito m in z.J) { m.Quieto = 0f; m.Sueno = Math.Min(m.Sueno, 50f); } return !mi.Jugando; }); Ver.Si(mi.Ultima == EstadoMision.Perdida && !z.P.TieneSello(id), id + " con " + n + " de brazos cruzados se pierde: " + mi.Ultima); Ver.Si(z.J[0].Sueno < 50f || z.J[0].Quieto == 0f, "consuelo");
                    z = Partir(id, n, 403, out mi); z.P.Autopiloto = null; z.Correr(2f); foreach (Monito m in z.J) { z.P.Salir(m); z.S.Mandar(m, new V2(-200f, 0f)); } z.Correr(9f, () => !mi.Jugando); Ver.Si(!mi.Jugando && mi.Ultima == EstadoMision.Abandonada && !z.P.TieneSello(id), id + " con " + n + " se abandona: " + mi.Ultima); foreach (Monito m in z.J) Ver.Si(!m.TieneItem("bandeja") && !m.TieneItem("pisco") && !m.TieneItem("vasos"), "nadie se lleva las cosas de la misión");
                }
            Dice(dice);
        }
        [Prueba] static void UnoSeDuermeYOtroSeDesconectaEnTodas()
        {
            MisionParada mi; foreach (string id in Cuatro) for (int k = 0; k < 5; k++)
                {
                    Mesa z = Partir(id, 4, 410 + k, out mi); z.Correr(3f + k * 4f); if (!mi.Jugando) continue; Monito a = z.J[1], b = z.J[2]; a.Sueno = 100f; z.S.Salir(2); z.Correr(95f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, id + " igual la sacan los demás: " + mi.Ultima + " " + mi.QueToca); z.Correr(12f, () => a.EnPie); Ver.Si(a.EnPie, id + ": al dormido lo despertaron"); Ver.Si(b.EnPie && b.Jugador < 0, "el desconectado sigue con la máquina");
                    // después cada uno puede salir
                    z.P.Autopiloto = null; foreach (Monito m in z.J) { if (z.P.LocalDe(m) != null) z.P.Salir(m); Ver.Si(z.P.LocalDe(m) == null && z.W.En(m.Pos) == null, id + ": salió " + m.Ficha.Id); }
                }
        }

        // ---------- lo demás ----------
        [Prueba] static void PasanCosasEnTodas()
        {
            string[] ids = { "mcdo", "copec", "liquidos", "plaza" }; int total = 0; foreach (string id in ids)
            {
                Mesa z = new Mesa(3, 7, true, new[] { "abdo", "risv", "lillo" }); string[] todos = z.P.Mision(id).Sucesos; Ver.Si(todos.Length >= 5, id + " tiene " + todos.Length + " sucesos");
                foreach (string s in todos)
                {
                    bool salio = false; for (int k = 0; k < 6 && !salio; k++)
                    {
                        z = new Mesa(3, 100 + k, true, new[] { "abdo", "risv", "lillo" }); z.Puntaje = 90f; MisionParada mi = z.P.Mision(id); if (mi.L != null) z.Entrar(mi.L.Id); else ALaPlaza(z); z.Usar(z.J[0], Parte(id)); z.Correr(4f + k * 6f); if (!mi.Jugando) continue; int npcs = z.S.Npcs.Count; if (!mi.Provocar(s)) continue; salio = true; total++; Ver.Si(z.S.Eventos.Exists(e => e.Txt == "suceso|" + id + "|" + s && e.A == 1), "avisa " + s);
                        z.Correr(100f, () => !mi.Jugando); Ver.Si(!mi.Jugando, id + "/" + s + " termina"); z.Correr(2f); foreach (Npc n in z.S.Npcs) Ver.Si(n.Mov.Pos.Y > -80f, "nadie se cae al vacío");
                    }
                    Ver.Si(salio, id + ": nunca salió " + s);
                }
            }
            Dice(total + " sucesos probados"); HashSet<string> v = new HashSet<string>(); for (int k = 0; k < 14; k++) { Mesa z = new Mesa(2, 200 + k); z.Puntaje = 100f; z.Entrar("mcdonalds"); z.Usar(z.J[0], "Pedir"); z.Correr(92f, () => !z.P.Mision("mcdo").Jugando); foreach (Evento e in z.Vistos) if (e.Txt != null && e.Txt.StartsWith("suceso|") && e.A == 1) v.Add(e.Txt); } Ver.Si(v.Count >= 5, "en 14 visitas salieron " + v.Count + " distintos");
        }
        [Prueba] static void ParadasCortas()
        {
            Mesa z = new Mesa(2, 11, true, new[] { "abdo", "risv" }); z.Puntaje = 95f; string dice = ""; int van = 0;
            foreach (MisionParada mi in new List<MisionParada>(z.P.Misiones))
            {
                if (!(mi is MisionCorta)) continue; van++; foreach (Monito m in z.J) { m.Sueno = 60f; m.Vida = 50f; z.P.Salir(m); z.S.Mandar(m, mi.Centro.XZ); }
                if (mi.L != null) { foreach (Monito m in z.J) { z.S.Mandar(m, mi.L.Afuera); z.P.Entrar(m, mi.L); } } z.Correr(1f); string parte = null; foreach (Interactuable i in z.S.Interactuables) if (parte == null && !i.Borrar && i.Tipo != "salida" && i.Tipo != "tienda" && V3.Dist(i.Pos, z.J[0].Pos) < 25f) { string t = i.Texto(z.J[0]); if (t != null) { parte = t; i.Hacer(z.J[0]); } }
                Ver.Si(mi.Jugando, mi.Id + " no parte: " + parte); z.Correr(60f, () => !mi.Jugando); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, mi.Id + ": " + mi.Ultima + " · " + mi.QueToca); Ver.Si(z.J[0].Sueno < 55f && z.P.TieneSello(mi.Id) && z.J[0].Paradas.Contains(mi.LugarId), mi.Id + " da su premio: " + z.J[0].Sueno); dice += mi.Id + " " + mi.T.ToString("0") + "s, ";
            }
            Dice(dice); Ver.Si(van >= 9, "son " + van); Ver.Si(z.P.EnRacha && z.P.NocheHistorica, "racha y noche histórica"); float v0 = z.S.Param(z.J[0]).Velocidad; z.J[0].Sacar("rapido"); z.J[0].Sacar("rapido_racha"); float v1 = z.S.Param(z.J[0]).Velocidad; Ver.Cerca(v0 / v1, 1.05f, 0.002f, "5% más rápido"); Ver.Si(z.J[0].Tiene("noche_historica"), "marca para los finales");
            // el after jugado en su encuentro vale igual
            Mesa y = new Mesa(1); y.S.Mandar(y.J[0], y.P.LocalAfter.Afuera); y.Paso(); y.S.Aviso("gano_mini", y.J[0], "baile"); Ver.Si(y.P.TieneSello("after"), "sello del after por encuentro"); int otra = y.P.LocalAfter.Casa.Indice == 1 ? 0 : 1; y.P.PonerAfter(otra); Ver.Si(y.P.LocalAfter.Casa.Indice == otra && y.P.Mision("after") != null, "encuentros puede cambiar la casa");
        }
        [Prueba] static void ElPremioEsUnoSolo()
        {
            Mesa z = new Mesa(2, 21); z.Puntaje = 100f; z.P.Autopiloto = m => m.Jugador == 0; z.Entrar("mcdonalds", 1); MisionMcdo mi = z.Mision<MisionMcdo>("mcdo"); z.Usar(z.J[0], "Pedir el bajón"); z.Correr(92f, () => { z.J[1].Quieto = 0f; return !mi.Jugando; }); Ver.Si(z.J[0].Tiene("guata_llena") && !z.J[1].Tiene("guata_llena"), "solo el que fue"); z.Correr(14f); z.P.Salir(z.J[0]); z.J[0].Sueno = z.J[1].Sueno = 20f; z.Entrar("mcdonalds", 1); Ver.Si(!mi.Disponible(z.J[0]), "él ya no puede solo"); z.P.Salir(z.J[0]); z.Entrar("mcdonalds"); Ver.Si(mi.Disponible(z.J[1]) && mi.Disponible(z.J[0]), "si trae a otro, sí"); float max = z.J[0].VidaMax; z.P.Autopiloto = m => m.Jugador >= 0; z.Usar(z.J[1], "Pedir el bajón"); z.Correr(92f, () => !mi.Jugando); Ver.Si(z.J[1].Tiene("guata_llena"), "el otro recibe el suyo: " + mi.Ultima + " " + mi.QueToca + " " + mi.T + " " + z.J[0].Mov.Estado + z.J[1].Mov.Estado + mi.Intentos); Ver.Cerca(z.J[0].VidaMax, max, 0.1f, "al primero no se le suma dos veces"); Ver.Si(z.P.Sellos == 1, "un solo sello");
            // no se te cae la mano al primer golpe, al segundo sí
            Monito a = z.J[1]; z.P.Autopiloto = null; a.SinDano = 0f; for (int i = 0; i < 2; i++) if (!string.IsNullOrEmpty(a.Items[2 + i])) { a.Items[2 + i] = null; } a.Items[2] = "celular:x"; a.Cantidad[2] = 1; a.Items[3] = "completo"; a.Cantidad[3] = 1; z.S.Flop(a, new V3(0, 2, 0), 1f, 1f); Ver.Si(a.TieneItem("completo") && a.TieneCelular, "primer golpe: no suelta"); z.Correr(3f); z.S.Flop(a, new V3(0, 2, 0), 1f, 1f); Ver.Si(!a.TieneItem("completo"), "segundo golpe: suelta");
        }
        [Prueba] static void RespetoSeNota()
        {
            Mesa z = new Mesa(1); z.Puntaje = 100f; z.Entrar("copec_dehesa"); MisionCopec mi = z.Mision<MisionCopec>("copec"); Monito m = z.J[0]; float[] vuela = new float[2]; for (int k = 0; k < 2; k++)
            {
                if (k == 1) { z.P.Autopiloto = x => true; z.Usar(m, "Hacer la fila"); z.Correr(90f, () => !mi.Jugando); z.P.Salir(m); } else z.P.Salir(m); z.P.Autopiloto = null; m.Curadera = 20f; z.S.Mandar(m, new V2(100, 0)); Npc n = z.S.CrearNpc("vieja_en_bata", new V2(100, 1.3f)); n.Mente = m; z.S.Entrada(0, new Entrada()); z.Correr(1.2f); m.Mov.Rumbo = 0f; z.S.Entrada(0, new Entrada { Rumbo = 0f, Botones = Boton.Golpe }); z.Paso(); vuela[k] = n.Mov.Vel.Largo; n.Borrar = true; z.S.Entrada(0, new Entrada()); z.Correr(1f); if (k == 0) { z.S.Mandar(m, mi.L.Afuera); z.Entrar("copec_dehesa"); }
            }
            Ver.Si(vuela[1] > vuela[0] * 1.15f, "empuja más fuerte: " + vuela[0] + " → " + vuela[1]); Npc e = z.S.CrearNpc("vieja_en_bata", new V2(102, 0)); e.Mente = m; e.Objetivo = m.Id; e.Extra = 1; z.Correr(0.2f); Ver.Si(e.Tiene("aturdido"), "la enemiga la piensa un segundo"); Npc h = z.S.CrearNpc("hartmann", new V2(103, 0)); h.Mente = m; h.Objetivo = m.Id; h.Extra = 1; z.Correr(0.3f); Ver.Si(!h.Tiene("aturdido"), "la jefa no");
        }
        [Prueba] static void LosAmigosDeLaMaquinaAyudan()
        {
            // un jugador que solo parte la misión y se queda quieto: lo demás lo hacen los amigos
            int gana = 0; for (int k = 0; k < 8; k++)
            {
                Mesa z = new Mesa(1, 300 + k, false); z.P.Autopiloto = null; z.Contesta = false; LocalInterior l = z.W.Local("mcdonalds"); int amigos = 0; foreach (Monito m in z.S.Monitos) { m.Sueno = 20f; m.Curadera = 45f; if (m.Jugador < 0) { z.S.Mandar(m, l.Afuera + new V2(3f + amigos, 2f)); amigos++; } } z.S.Mandar(z.J[0], l.Afuera); z.P.Entrar(z.J[0], l); z.Correr(8f); int adentro = 0; foreach (Monito m in z.S.Monitos) if (m.Jugador < 0 && z.P.LocalDe(m) == l) adentro++; Ver.Si(adentro == amigos && amigos >= 2, "entran con él " + adentro + " de " + amigos);
                MisionMcdo mi = z.Mision<MisionMcdo>("mcdo"); z.Usar(z.J[0], "Pedir el bajón"); z.Correr(92f, () => { z.J[0].Quieto = 0f; return !mi.Jugando; }); if (mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta) gana++; z.S.Mandar(z.J[0], l.Afuera); z.P.Salir(z.J[0]); z.S.Mandar(z.J[0], new V2(0, 0)); z.Correr(20f, () => { z.J[0].Quieto = 0f; return false; }); foreach (Monito m in z.S.Monitos) if (m.Jugador < 0 && m.EnPie) Ver.Si(z.P.LocalDe(m) == null, "si él se va, salen: " + m.Ficha.Id);
            }
            Dice("la máquina sola saca el bajón " + gana + " de 8"); Ver.Si(gana >= 5, "la máquina ayuda: " + gana);
        }

        // ---------- la cuenta del sueño ----------
        /// <summary>Un curado que sabe adónde va: corre cuando le da la pila, se detiene de a ratos y se tropieza. Al llegar a una puerta entra y ModuloParadas hace el resto.</summary>
        sealed class Caminante : Modulo
        {
            public string[] Paradas = new string[0]; public V2 Casa; public int[] Va; public float[] Llego; float[] espera; ushort q; public float Distraido = 0.12f;
            public override void IniciarRun() { int n = S.Monitos.Count; Va = new int[n]; Llego = new float[n]; espera = new float[n]; }
            public override void Tick(float dt)
            {
                ModuloParadas p = S.Mod<ModuloParadas>(); q++; for (int i = 0; i < Va.Length; i++)
                {
                    Monito m = S.Monitos[i]; m.EntAntes = m.Ent; m.Ent = new Entrada { Seq = q, Rumbo = m.Mov.Rumbo }; if (!m.EnPie || p.LocalDe(m) != null) continue; LocalInterior l = Va[i] < Paradas.Length ? p.Mision(Paradas[Va[i]]).L : null; V2 meta = l != null ? l.Afuera : Va[i] < Paradas.Length ? p.Mision(Paradas[Va[i]]).Centro.XZ : Casa;
                    if (V2.Dist(meta, m.Pos.XZ) < 1.6f) { if (Va[i] >= Paradas.Length) { if (S.PuedeDormir(m)) { Llego[i] = S.Tiempo; S.Llegar(m, "casa:lillo"); } continue; } Va[i]++; if (l != null) p.Entrar(m, l); continue; }
                    if (espera[i] > 0f) { espera[i] -= dt; continue; } if (S.Azar.Prob(Distraido * dt / 3f)) { espera[i] = 3f; continue; } V2 d = (meta - m.Pos.XZ).Normal; bool corre = m.Mov.Pila > 40f || m.EntAntes.Tiene(Boton.Correr) && m.Mov.Pila > 8f; m.Ent = new Entrada { Seq = q, Mover = d, Rumbo = Mate.Rumbo(d), Botones = corre ? Boton.Correr : Boton.Nada };
                }
            }
        }
        /// <summary>Fracción que llega despierta a su casa, y cuánto se demora.</summary>
        static float Probar(float metros, string[] paradas, out float minutos, float distraido = 0.12f)
        {
            int llegan = 0, total = 0; minutos = 0f; for (int k = 0; k < 4; k++)
            {
                MundoConInteriores w = new MundoConInteriores(new MundoAvenida()); Sala s = new Sala(w, Fichas(), 500 + k); Caminante c = new Caminante { Paradas = paradas, Casa = new V2(0, metros + 10f), Distraido = distraido }; s.Con(c); s.Con(new ModuloParadas()); for (int i = 0; i < 4; i++) s.Entrar("B" + i, true); s.Empezar(500 + k);
                int n = 0; while (s.Fase != Fase.Final && n++ < 30 * 900) s.Avanzar(); for (int i = 0; i < c.Va.Length; i++) { total++; if (c.Llego[i] > 0f) { llegan++; minutos += c.Llego[i] / 60f; } }
            }
            minutos /= Math.Max(1, llegan); return (float)llegan / total;
        }
        [Prueba] static void DirectoALaCasaLejosNoAlcanza()
        {
            float t; float directo = Probar(1230f, new string[0], out t); Dice("1.230 m directo: llega " + (directo * 100f).ToString("0") + "%"); float una = Probar(1230f, new[] { "mcdo" }, out t); Dice("con 1 parada: " + (una * 100f).ToString("0") + "%, " + t.ToString("0.0") + " min"); float dos = Probar(1230f, new[] { "mcdo", "copec" }, out t); Dice("con 2 paradas: " + (dos * 100f).ToString("0") + "%, " + t.ToString("0.0") + " min"); float cerca = Probar(480f, new string[0], out t); Dice("480 m directo: " + (cerca * 100f).ToString("0") + "%, " + t.ToString("0.0") + " min");
            Ver.Si(directo <= 0.12f, "directo llega " + directo); Ver.Si(dos >= 0.85f, "con dos paradas llega " + dos);
        }
        [Prueba] static void ParadasBaratas()
        {
            Mesa z = new Mesa(8, 6); z.Puntaje = 90f; z.Entrar("mcdonalds"); z.Usar(z.J[0], "Pedir"); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); z.Correr(60f); Dice("60 s con 8 adentro en " + w.ElapsedMilliseconds + " ms"); Ver.Si(w.ElapsedMilliseconds < 2500, "lento: " + w.ElapsedMilliseconds);
        }
    }
}
