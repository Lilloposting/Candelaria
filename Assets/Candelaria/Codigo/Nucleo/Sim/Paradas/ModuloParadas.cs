using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Las paradas: puertas de los locales, misiones, premios, sellos y rachas (PARADAS.md). Va DESPUÉS de Amigos y antes de Finales: adentro de un local o en una misión, a los amigos de la máquina los mueve este módulo.
    /// Partes: este archivo (puertas, quién está dónde, personajes), Premios (lo que se gana y cuánto dura) y Amigos (qué hace la máquina adentro). Cada misión está en su propio archivo Mision*.cs.
    /// </summary>
    public sealed partial class ModuloParadas : Modulo
    {
        /// <summary>Lo que baja el sueño aunque pierdas: algo alcanzaste a picotear.</summary>
        public const float SuenoConsuelo = 10f;
        /// <summary>Recién entrado, la E no te devuelve a la calle: durante estos segundos la puerta no ofrece salir y se alcanza a leer qué hay que hacer.</summary>
        public const float SinSalir = 2.5f;
        /// <summary>Personajes que con este módulo atienden adentro: el director no tiene que ponerlos en la vereda.</summary>
        public static readonly string[] DeAdentro = { "cajera_mcdo", "cajero_pronto", "farmaceutica", "dependiente_liquidos" };

        /// <summary>Quien abre los minijuegos. Si nadie lo pone antes de conectar el módulo, uno propio y simple.</summary>
        public IMinijuegos Minis;
        /// <summary>Dónde se hace mano esta noche. Para calzar con el mapa y con encuentros: el evento vende_mota de mapa.json. Si es null, la plaza o el parque más cercano, o un punto a mano de la disco.</summary>
        public Func<Sala, V2?> Plaza;
        /// <summary>En qué casa (índice en Mundo.Casas) armó su after encuentros esta noche, o −1. Se pregunta al partir la noche; con eso las dos partes son la misma fiesta y se entra por la puerta de la casa.</summary>
        public Func<Sala, int> AfterDe;
        /// <summary>Para pruebas: maneja también a este monito aunque lo tenga una persona (los minijuegos se le abren igual en la pantalla).</summary>
        public Func<Monito, bool> Autopiloto;

        /// <summary>Los locales. Si es null se saca de Sala.Mundo; hay que ponerlo solo si MundoConInteriores no es el envoltorio de más afuera.</summary>
        public MundoConInteriores Locales;

        MinisParadas propios; MundoConInteriores mundo; readonly List<MisionParada> misiones = new List<MisionParada>(); readonly Dictionary<int, Persona> personas = new Dictionary<int, Persona>(); readonly Dictionary<MisionParada, float> pobladas = new Dictionary<MisionParada, float>();
        readonly List<Actor> actores = new List<Actor>(); bool mudado, afterAjeno, avisoAfter, sigueElAfter; int entrantes; float tLejos, tOpina; string plan = "";
        public IList<MisionParada> Misiones { get { return misiones; } }
        public MisionParada Mision(string id) { foreach (MisionParada m in misiones) if (m.Id == id) return m; return null; }
        /// <summary>El local del after de esta noche, o null. PonerAfter lo cambia (índice en Mundo.Casas).</summary>
        public LocalInterior LocalAfter { get; private set; }

        /// <summary>Lo que este módulo sabe de cada monito.</summary>
        sealed class Persona
        {
            public Monito M; public LocalInterior En; public float TEn; public V3 Ultima; public bool Cargado;
            // premios
            public readonly HashSet<string> Premios = new HashSet<string>(); public float SinParar, Guata, Respeto; public bool GolpeGratis, UsoGolpe, Maletin; public int Tragos, Dura, Botadas;
            // la máquina
            public ushort Seq; public Entrada Ultimo; public int Tarea, TickTarea; public readonly List<V2> Ruta = new List<V2>(); public int IRuta; public V3 Meta; public float TRuta, TPuerta, Demora, TQuieto, TChueco; public V2 Muestra, Chueco; public bool Compro;
        }
        Persona De(Monito m) { Persona p; if (!personas.TryGetValue(m.Id, out p) || p.M != m) personas[m.Id] = p = new Persona { M = m, Botadas = m.Botadas, Demora = S.Azar.Entre(0.6f, 2.8f), Seq = m.Ent.Seq }; return p; }

        protected override void AlConectar()
        {
            propios = new MinisParadas(S, EsMaquina); if (Minis == null) Minis = propios;
            S.AlAviso += AlAviso; S.AlMensaje += (slot, e) => { if (e.Tipo == "premio" && S.Fase == Fase.Run) { Monito m = S.MonitoDe(slot); if (m != null) UsarPremio(m, e.Txt); } };
            S.AlGolpear += (m, c) => { if (S.Fase != Fase.Run) return; MasFuerte(m, c); foreach (MisionParada x in misiones) if (x.Aqui(m)) x.AlGolpe(m, c); };
            S.AlTerminar += m => { LocalInterior l = LocalDe(m); if (l != null && m.Donde == "") m.Donde = l.Lugar != null ? "lugar:" + l.Lugar.Id : "after"; };
        }
        public override void TerminarRun()
        {
            foreach (MisionParada m in misiones) m.Cortar(); misiones.Clear(); personas.Clear(); pobladas.Clear(); actores.Clear(); propios.Limpiar(); sellos.Clear(); nivelRacha = 0; mudado = afterAjeno = avisoAfter = false; plan = ""; entrantes = 0; if (mundo != null) mundo.Apurados.Clear(); LocalAfter = null; tLejos = 4f; tOpina = 25f; sinSufijo = -1;
        }
        public override void IniciarRun()
        {
            mundo = Locales ?? S.Mundo as MundoConInteriores;
            if (mundo != null) foreach (LocalInterior l in mundo.Locales)
                {
                    if (l.Lugar == null) continue; string id = l.Plano.Id; MisionParada m = id == "mcdo" ? new MisionMcdo(l) : id == "liquidos" ? new MisionLiquidos(l) : id == "farmacia" ? MisionCorta.Farmacia(l) : id == "copec" ? l.Lugar.Id == "copec_pronto" ? (MisionParada)MisionCorta.Pronto(l) : new MisionCopec(l) : null;
                    if (m != null) Agregar(m, l, l.Lugar.Id); PonerPuertas(l);
                }
            V2? p = Plaza != null ? Plaza(S) : null; V2 c = p.HasValue ? p.Value : BuscarPlaza(); c = S.Mundo.Caminable(c); MisionPlaza z = new MisionPlaza { Centro = c.Con(S.Mundo.Suelo(c.X, c.Z, 2f)) }; Agregar(z, null, "plaza");
            foreach (MisionParada m in MisionCorta.AlAireLibre(S.Mundo)) Agregar(m, null, m.LugarId);
            int casa = AfterDe != null ? AfterDe(S) : -1; if (casa >= 0) PonerAfter(casa, true); if (LocalAfter == null) ElegirAfter();
        }
        void Agregar(MisionParada m, LocalInterior l, string lugar) { m.L = l; m.LugarId = lugar; if (l != null) m.Centro = l.AMundo(new V3(0, 0, 0)); misiones.Add(m); m.Conectar(this, S); }
        V2 BuscarPlaza()
        {
            Lugar d = S.Mundo.BuscarLugar("candelaria"); V2 de = d != null ? d.Entrada : new V2(0, 0); Lugar r = null; float md = 420f;
            foreach (Lugar l in S.Mundo.Lugares) if (l.Tipo == "plaza" || l.Tipo == "parque" && !l.Hace("mirador") || l.Id.Contains("plaza") || l.Id.StartsWith("callejon", StringComparison.Ordinal)) { float x = V2.Dist(l.Entrada, de); if (x < md && x > 40f) { md = x; r = l; } }
            return r != null ? r.Entrada : S.Mundo.PuntoCalle(S.Azar, de, 110f, 190f);
        }

        // ---------- el after: una casa distinta cada noche ----------
        void ElegirAfter()
        {
            if (mundo == null) return; Lugar d = S.Mundo.BuscarLugar("candelaria"); V2 de = d != null ? d.Entrada : new V2(0, 0); List<int> l = new List<int>(); List<float> peso = new List<float>();
            foreach (LocalInterior x in mundo.Locales) if (x.Casa != null && !Viene(x.Casa.Apodo) && !EsElPlan(x.Casa)) { l.Add(x.Casa.Indice); peso.Add(1f / (60f + V2.Dist(x.Casa.Reja, de))); }
            if (l.Count > 0) PonerAfter(l[S.Azar.Peso(peso)]);
        }
        bool Viene(string ficha) { foreach (Monito m in S.Monitos) if (!m.Fantasma && string.Equals(m.Ficha.Id, ficha, StringComparison.OrdinalIgnoreCase)) return true; return false; }
        /// <summary>El grupo votó dormir ahí: la fiesta se hace en otra parte.</summary>
        bool EsElPlan(CasaAmigo c) { return Cosas.Tipo(plan) == "casa" && S.Mundo.BuscarCasa(Cosas.De(plan)) == c; }
        /// <summary>El after es donde ese amigo. Lo elige el módulo, con la puerta en la vereda. Si encuentros ya armó su after en un patio, se le dice cuál casa es (esto mismo con porElPatio, o el aviso "after_en" con el índice): entonces se entra por la puerta de la casa y las dos partes son la misma fiesta.</summary>
        public void PonerAfter(int casa, bool porElPatio = false)
        {
            if (mundo == null) return; if (porElPatio) afterAjeno = true; LocalInterior l = null; foreach (LocalInterior x in mundo.Locales) if (x.Casa != null && x.Casa.Indice == casa) l = x; if (l == null || l == LocalAfter && !porElPatio) return;
            MisionParada viejo = Mision("after"); if (viejo != null) { if (viejo.Jugando || Adentro(LocalAfter) > 0) return; misiones.Remove(viejo); foreach (Interactuable i in S.Interactuables) if (i.LugarId == LocalAfter.Id) i.Borrar = true; }
            LocalAfter = l; Agregar(MisionCorta.After(l), l, "after"); PonerPuertas(l, porElPatio); avisoAfter = !porElPatio;
        }
        int Adentro(LocalInterior l) { int n = 0; if (l != null) foreach (Monito m in S.Monitos) if (LocalDe(m) == l && !m.Llego) n++; return n; }

        // ---------- puertas ----------
        static string Al(LocalInterior l) { string n = l.Plano.Nombre; return l.Casa != null ? "al after donde " + l.Casa.Apodo.Substring(0, 1).ToUpperInvariant() + l.Casa.Apodo.Substring(1) : n.StartsWith("el ", StringComparison.Ordinal) ? "al " + n.Substring(3) : n == "McDo" ? "al McDo" : "a " + n; }
        public MisionParada MisionDe(LocalInterior l) { if (l == null) return null; foreach (MisionParada m in misiones) if (m.L == l) return m; return null; }
        void PonerPuertas(LocalInterior l, bool porElPatio = false)
        {
            string al = Al(l); MisionParada mi = MisionDe(l); V2 a = l.Lugar != null ? l.Lugar.Entrada : l.Afuera; a = porElPatio ? l.Casa.Entrada + Mate.Dir(l.RumboAfuera) * 0.8f + Mate.Dir(l.RumboAfuera).Derecha * 1.3f : S.Mundo.Caminable(a);
            // "tienda" para que los amigos de la máquina la cuenten entre sus paradas; la caja de verdad se muda adentro
            Interactuable e = S.Interactua("tienda", a.Con(S.Mundo.Suelo(a.X, a.Z, 2f)), l.Casa != null ? 1.7f : 2.3f, 0f, m => m.Mov.Estado != Estado.DePie ? null : mi != null && mi.Cerrada ? EsMaquina(m) ? null : mi.TextoCerrado : "Entrar " + al, m => Entrar(m, l)); e.LugarId = l.Id;
            e.Prioridad = l.Casa != null ? 0 : 1;      // la del after está al lado de la reja (o del clóset, si se entra por el patio): gana la que esté más cerca
            Interactuable s = S.Interactua("salida", l.AMundo(l.Plano.Puerta), 1.8f, 0f, m => De(m).TEn < SinSalir ? null : (mi != null ? mi.TextoSalir(m) : null) ?? "Salir a la calle", m => Salir(m)); s.LugarId = l.Id;
        }
        /// <summary>Las cajas y el enchufe que puso ModuloLugares en la vereda pasan adentro. Siguen siendo de él: solo cambian de sitio y de tipo.</summary>
        void Mudar()
        {
            mudado = true; if (mundo == null) return;
            for (int k = 0; k < S.Interactuables.Count; k++)
            {
                Interactuable i = S.Interactuables[k]; if (i.Borrar || i.Sigue != 0 || i.Tipo != "tienda" && i.Tipo != "cargador" || i.Texto == null || i.Prioridad == 1 && i.Tipo == "tienda") continue;
                foreach (LocalInterior l in mundo.Locales)
                {
                    if (l.Lugar == null || (i.LugarId != "" ? i.LugarId != l.Lugar.Id : V2.Dist(i.Pos.XZ, l.Lugar.Entrada) > 9f)) continue; string punto = i.Tipo == "cargador" ? "cargador" : l.Plano.Id == "mcdo" ? "caja2" : "caja"; PuntoInterior p; if (!l.Plano.Punto(punto, out p)) break;
                    MisionParada mi = MisionDe(l); Func<Monito, string> t = i.Texto; i.Pos = l.AMundo(p.Pos); i.Radio = Math.Min(i.Radio, p.Radio + 0.2f); i.Tipo = i.Tipo == "cargador" ? "enchufe" : "caja"; if (l.Plano.Id == "liquidos") i.Texto = m => mi != null && mi.Jugando ? null : t(m); break;
                }
            }
        }

        /// <summary>El local en que está ese monito, o null.</summary>
        public LocalInterior LocalDe(Monito m) { Persona p; if (personas.TryGetValue(m.Id, out p) && p.M == m) return p.En; return mundo != null ? mundo.En(m.Mov.Pos) : null; }
        public bool Entrar(Monito m, LocalInterior l)
        {
            if (!m.EnPie || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire || mundo == null) return false; MisionParada mi = MisionDe(l); if (mi != null && mi.Cerrada) { S.Toast(m, mi.TextoCerrado, 2); return false; }
            Cruzar(m, l.AMundo(l.Plano.Aparecer(entrantes++)), 0f, l); return true;
        }
        public void Salir(Monito m) { LocalInterior l = LocalDe(m); if (l == null) return; MisionParada mi = MisionDe(l); if (mi != null && !mi.AlSalir(m)) return; Sacar(m, l); }
        /// <summary>Lo deja en la vereda, aunque esté dormido o noqueado.</summary>
        void Sacar(Monito m, LocalInterior l)
        {
            V2 d = Mate.Dir(l.RumboAfuera), a = l.Afuera + d * (0.3f * (entrantes % 3)) + d.Derecha * ((entrantes++ % 5 - 2) * 0.75f); V3 p = a.Con(S.Mundo.Suelo(a.X, a.Z, 2f)); if (!S.Mundo.Libre(p, Reglas.Radio, Reglas.Alto)) p = l.Afuera.Con(S.Mundo.Suelo(l.Afuera.X, l.Afuera.Z, 2f)); Cruzar(m, p, l.RumboAfuera, null);
        }
        /// <summary>Cierran: todos para afuera.</summary>
        internal void Desalojar(LocalInterior l) { for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!m.Fantasma && LocalDe(m) == l && m.Mov.Estado != Estado.Adentro) Sacar(m, l); } }
        void Cruzar(Monito m, V3 a, float rumbo, LocalInterior l)
        {
            Pasar(m, a, rumbo, l); Monito c = m.Cargando != 0 ? S.Buscar(m.Cargando) as Monito : null;      // con el que lleva a caballito y con quien le ayuda
            if (c != null) { Pasar(c, a, rumbo, l); Monito o = S.Buscar(c.CargadoPor == m.Id ? c.CargadoPor2 : c.CargadoPor) as Monito; if (o != null && o != m) Pasar(o, l != null ? mundo.CaminableEn(a + new V3(0.9f, 0f, 0f)) : a + (Mate.Dir(rumbo).Derecha * 0.7f).Con(0f), rumbo, l); }
        }
        void Pasar(Monito m, V3 a, float rumbo, LocalInterior l)
        {
            Persona p = De(m); LocalInterior de = p.En; p.En = l; p.TEn = 0f; p.Ultima = a; p.TPuerta = 0f; p.Ruta.Clear(); p.Tarea = 0; m.Poner(a); m.Mov.Rumbo = m.Rumbo = rumbo; m.Mov.EnSuelo = true; if (m.Mov.Estado == Estado.Aire) m.Mov.Estado = Estado.DePie; m.Usando = 0; m.TUsando = 0f;
            S.Sonido("puerta", a, 0.7f, 18f); if (m.Jugador >= 0 && l != de) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Puerta + "|" + (l ?? de).Id, A = l != null ? l.Indice : -1, B = de != null ? de.Indice : -1, N = AvisosParada.Fundido, Pos = a, Para = m.Jugador }); S.Aviso(l != null ? "entro" : "salio", m, l != null ? l.Id : de != null ? de.Id : "");
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            if (!mudado) Mudar(); if (avisoAfter && LocalAfter != null) { avisoAfter = false; sigueElAfter = true; S.Aviso("after_en", null, LocalAfter.Casa.Indice.ToString()); sigueElAfter = false; } propios.Tick(dt);
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Fantasma) continue; Persona p = De(m); if (p.En != null) { p.TEn += dt; if (m.EnPie) m.SinDano = Math.Max(m.SinDano, 0.15f); }      // a la gente de la calle no le alcanza el brazo hasta aquí abajo
                if (m.EnPie) TickPremios(m, p, dt);
            }
            for (int i = 0; i < misiones.Count; i++)
            {
                MisionParada x = misiones[i]; bool hay = false; float cerca = x.L != null ? 0f : 60f; for (int k = 0; k < S.Monitos.Count && !hay; k++) { Monito m = S.Monitos[k]; hay = m.EnPie && (x.L != null ? LocalDe(m) == x.L : LocalDe(m) == null && !Retenido(m) && V2.Dist2(m.Mov.Pos.XZ, x.Centro.XZ) < cerca * cerca); }
                float sola; bool ya = pobladas.TryGetValue(x, out sola); if (hay) { if (!ya) x.Poblar(true); pobladas[x] = 0f; } else if (ya) { pobladas[x] = sola += dt; if (sola > 5f && !x.Jugando) { x.Poblar(false); pobladas.Remove(x); } }
                x.Fondo(dt); if (ya || hay || x.Jugando || x.Enfria > 0f) x.Tick(dt); if (S.Fase != Fase.Run) return;
            }
            TickActores(dt); Rachas(); DeLejos(dt);
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!m.Fantasma && m.Vivo && !m.Llego && Manejado(m)) Manejar(m, De(m), dt); }
            Apurar();
        }
        /// <summary>Está manteniendo E en algo que no es de este local (un paquete, por ejemplo): lo que salga de ahí tiene que caer adentro.</summary>
        bool AbreAlgo(Monito m) { if (m.Usando <= 0 || LocalDe(m) == null) return false; for (int i = 0; i < S.Interactuables.Count; i++) { Interactuable x = S.Interactuables[i]; if (x.Id == m.Usando) return x.Tipo != "parada" && x.Tipo != "caja" && x.Tipo != "enchufe"; } return false; }
        /// <summary>El que usa su poder o abre algo adentro de un local lo hace ahí: por este tick, Caminable cerca de él contesta con puntos del local y no de la vereda de arriba.</summary>
        void Apurar() { if (mundo == null) return; mundo.Apurados.Clear(); for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Fantasma || !m.EnPie || !m.Apreto(Boton.Poder) && !AbreAlgo(m)) continue; LocalInterior l = LocalDe(m); if (l != null && !mundo.Apurados.Contains(l)) mundo.Apurados.Add(l); } }
        public override void Despues(float dt)
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i];
                if (m.Fantasma) { LocalInterior f = mundo != null ? mundo.En(m.Mov.Pos) : null; if (f != null) m.Poner(f.Afuera.Con(S.Mundo.Suelo(f.Afuera.X, f.Afuera.Z, 2f) + 1.4f)); continue; }      // el fantasma sale a dar vueltas por el pueblo
                Persona p = De(m); p.Botadas = m.Botadas; if (p.UsoGolpe) { p.UsoGolpe = p.GolpeGratis = false; S.Toast(m, "La guata llena aguantó: no soltaste nada", 1); }
                if (mundo == null || m.Mov.Estado == Estado.Adentro) continue; LocalInterior l = mundo.En(m.Mov.Pos);
                if (l != p.En)
                {
                    if (p.En != null && (p.Cargado || m.CargadoPor != 0)) { V3 q = mundo.CaminableEn(p.Ultima); m.Poner(q); m.Mov.EnSuelo = true; l = p.En; }      // la sala lo soltó en la vereda de arriba: vuelve al lado de quien lo llevaba
                    else { p.En = l; p.TEn = 0f; }
                }
                p.Cargado = m.CargadoPor != 0; if (l != null && (m.Mov.EnSuelo || p.Cargado)) p.Ultima = m.Mov.Pos;
            }
            if (mundo == null) return; mundo.Apurados.Clear();
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (n.Borrar || n.Mente == this || n.Dueno < 0) continue;
                if (n.Dueno == 0) { if ((S.Tick + i) % 15 == 0) { LocalInterior q = mundo.En(n.Mov.Pos); if (q != null) S.Mandar(n, q.Afuera); } continue; }      // a la gente de la calle que aparezca aquí, para afuera
                Monito d = S.Buscar(n.Dueno) as Monito; if (d == null) continue; LocalInterior suyo = LocalDe(d), l = mundo.En(n.Mov.Pos); if (l == suyo) continue;                          // los que trae alguien andan con él
                if (suyo == null) S.Mandar(n, l.Afuera); else if (suyo.Planta(n.Mov.Pos.X, n.Mov.Pos.Z)) { n.Poner(mundo.CaminableEn(n.Mov.Pos.XZ.Con(suyo.Piso))); n.Mov.EnSuelo = true; n.Casa = n.Meta = n.Mov.Pos.XZ; }
            }
        }

        bool avisando;
        /// <summary>Cuenta afuera cómo salió un minijuego de una parada, sin tomarlo de vuelta como si fuera de un encuentro.</summary>
        internal void AvisarMini(Monito m, bool gano, string tipo) { avisando = true; S.Aviso(gano ? "gano_mini" : "perdio_mini", m, tipo); avisando = false; }
        /// <summary>Lo que solo existe dentro de una misión no se usa ni se come: se lleva adonde va.</summary>
        public override bool UsarItem(Monito m, string item, ref bool gasta)
        {
            if (item != "bandeja" && item != "pisco" && item != "vasos") return false; gasta = false; S.Toast(m, item == "bandeja" ? "Espérate a llegar a la mesa" : "Es de la promo: primero a la caja", 2); return true;
        }
        internal void BotarSueltos(params string[] items) { foreach (Objeto o in S.Objetos) if (o.Tipo == TipoObjeto.Item && Array.IndexOf(items, o.Item) >= 0) o.Borrar = true; }
        void AlAviso(string clave, Entidad quien, string txt)
        {
            if (S.Fase != Fase.Run) return; Monito m = quien as Monito;
            switch (clave)
            {
                case "parada": if (m != null) De(m).SinParar = 0f; break;
                case "tomo": if (m != null && De(m).Maletin && m.Tiene("copete")) m.Poner("copete", Reglas.CopeteDura * 1.5f, m.Fuerza("copete", 1f)); break;
                case "after_en": { int c; if (!sigueElAfter && int.TryParse(txt, out c)) PonerAfter(c, true); break; }
                case "plan": plan = txt ?? ""; if (!afterAjeno && LocalAfter != null && EsElPlan(LocalAfter.Casa)) ElegirAfter(); break;
                case "gano_mini": case "perdio_mini": if (m != null && !avisando) for (int i = 0; i < misiones.Count; i++) misiones[i].DeEncuentro(m, txt, clave == "gano_mini"); break;
                case "se_cayo":
                    {
                        if (m == null) break; Persona p = De(m); Objeto o = S.Objetos.Count > 0 ? S.Objetos[S.Objetos.Count - 1] : null; if (o == null || o.Item != txt || o.Dueno != m.Id || o.Borrar) break;
                        if (p.En != null) { V3 q = mundo.CaminableEn(m.Mov.Pos + (Mate.Dir(m.Mov.Rumbo + S.Azar.Entre(-1f, 1f)) * 0.8f).Con(0f)); o.Pos = q + new V3(0f, 0.05f, 0f); }      // que caiga al lado y no en la vereda de arriba
                        if (p.GolpeGratis && p.Guata > 0f && m.Botadas != p.Botadas && S.Recoger(m, o)) { p.UsoGolpe = true; break; }
                        foreach (MisionParada x in misiones) if (x.Jugando && x.Aqui(m)) x.AlCaerse(m, txt, o); break;
                    }
            }
        }
        /// <summary>Le pega de verdad aunque esté adentro (ver SinDano en Tick).</summary>
        internal void Pegarle(Monito m, Entidad quien, float dano, string causa) { float s = m.SinDano; m.SinDano = 0f; S.Danar(m, quien, Math.Min(dano, Math.Max(0f, m.Vida - 10f)), causa); m.SinDano = Math.Max(m.SinDano, s); }

        // ---------- personajes de las paradas ----------
        internal sealed class Actor
        {
            public Npc N; public MisionParada De; public string Suceso = ""; public V3 Puesto; public float Rumbo, Vel = 3f; public bool Fijo; public V3 Va; public bool Anda; internal readonly List<V2> Ruta = new List<V2>(); internal int I; internal float T;
            public bool Vive { get { return N != null && !N.Borrar; } }
            public void Ir(V3 a, float vel) { if (!Anda || V3.Dist(a, Va) > 0.3f) { Ruta.Clear(); I = 0; T = 0f; } Va = a; Vel = vel; Anda = true; }
            public bool Llego { get { return !Anda; } }
        }
        /// <summary>Pone a un personaje de esta parada. suceso = "" si se queda toda la visita. Si no hay ficha con ese id prueba con las otras; null si no hay ninguna.</summary>
        internal Actor Poner(MisionParada de, string suceso, V3 pos, float rumbo, params string[] ids)
        {
            Npc n = null; foreach (string id in ids) if (S.Fichas.Npc(id) != null) { n = S.CrearNpc(id, pos.XZ, rumbo); break; } if (n == null) return null;
            n.Mente = this; n.Dueno = -1; n.Hostil = false; n.Poner(pos); n.Mov.EnSuelo = true; n.Casa = n.Meta = pos.XZ; n.EstadoIA = "parada"; Actor a = new Actor { N = n, De = de, Suceso = suceso, Puesto = pos, Rumbo = rumbo }; actores.Add(a); return a;
        }
        internal Actor PonerEn(MisionParada de, string suceso, string sitio, params string[] ids) { PuntoInterior p; de.L.Plano.Sitio(sitio, out p); return Poner(de, suceso, de.L.AMundo(p.Pos), p.Rumbo, ids); }
        internal void SacarActores(MisionParada de, string suceso = null) { for (int i = actores.Count - 1; i >= 0; i--) if (actores[i].De == de && (suceso == null || actores[i].Suceso == suceso)) { actores[i].N.Borrar = true; actores.RemoveAt(i); } }
        internal void Sacar(Actor a) { if (a == null) return; a.N.Borrar = true; actores.Remove(a); }
        void TickActores(float dt)
        {
            for (int i = actores.Count - 1; i >= 0; i--)
            {
                Actor a = actores[i]; Npc n = a.N; if (n.Borrar || S.Buscar(n.Id) != n) { actores.RemoveAt(i); continue; } n.TEstado += dt; V2 yo = n.Mov.Pos.XZ, dir = new V2(0, 0); float vel = 0f;
                if (n.Mov.Estado == Estado.DePie || n.Mov.Estado == Estado.Aire)
                {
                    V3 meta = a.Anda ? a.Va : a.Puesto; float d = V2.Dist(yo, meta.XZ);
                    if (d < (a.Anda ? 0.45f : 0.35f)) { if (a.Anda) { a.Anda = false; a.Puesto = a.Va; } else n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, a.Rumbo, 6f * dt); }
                    else if (!a.Fijo || a.Anda)
                    {
                        a.T -= dt; if (a.T <= 0f) { a.T = 1.5f; a.Ruta.Clear(); a.I = 0; if (a.De.L != null && mundo != null) mundo.RutaEn(n.Mov.Pos, meta, a.Ruta); else if (d > 5f) S.Mundo.Ruta(yo, meta.XZ, a.Ruta, ModoRuta.Libre); }
                        while (a.I < a.Ruta.Count && V2.Dist(a.Ruta[a.I], yo) < 0.4f) a.I++; V2 paso = a.I < a.Ruta.Count ? a.Ruta[a.I] : meta.XZ; dir = (paso - yo).Normal; vel = a.Anda ? a.Vel : 2.2f;
                    }
                }
                S.MoverNpc(n, dir, vel);
            }
        }

        // ---------- que se note de lejos ----------
        static readonly string[] Vamos = { "Vamos {0} po", "¿Y si pasamos {0}?", "Banco ir {0}", "Tengo hambre. {0}, ¿o no?", "Oye, {0} un ratito" };
        /// <summary>Las paradas suenan mientras le falten a alguien que ande cerca, y los amigos de la máquina proponen ir a la que tienen más a mano.</summary>
        void DeLejos(float dt)
        {
            tLejos -= dt; if (tLejos <= 0f)
            {
                tLejos = 5f; foreach (MisionParada x in misiones) { if (x.Cerrada || x is MisionCorta && x.Id != "after") continue; V3 p = x.L == null ? x.Centro : x.Id == "after" && afterAjeno ? x.L.Casa.Entrada.Con(1f) : x.L.Afuera.Con(1f); string id = x.Id; if (S.MonitoCerca(p, 90f, m => !EsMaquina(m) && LeFalta(m, id)) == null) continue; S.Sonido(x.Id == "plaza" ? "risa" : x.Id == "mcdo" ? "comer" : "cumbia", p, 0.8f, x.Id == "after" ? 60f : 80f); S.Visual(x.Id == "mcdo" || x.Id == "plaza" ? "humo" : "luz", p + new V3(0f, 3f, 0f), 3f); }
            }
            tOpina -= dt; if (tOpina > 0f) return; tOpina = 9f;
            foreach (Monito m in S.Monitos)
            {
                if (!m.EnPie || !EsMaquina(m) || LocalDe(m) != null || m.Mini != "" || !S.Azar.Prob(0.4f)) continue; MisionParada r = null; float md = 110f;
                foreach (MisionParada x in misiones) { if (x.Cerrada || x.Jugando || !LeFalta(m, x.Id) || x is MisionCorta && x.Id != "after") continue; float d = V2.Dist(x.L != null ? x.L.Afuera : x.Centro.XZ, m.Mov.Pos.XZ); if (d < md && d > 12f) { md = d; r = x; } }
                if (r == null) continue; tOpina = 40f; string al = r.L != null ? Al(r.L) : "a la plaza", f = S.Azar.Uno(Vamos); S.Decir(m, f.StartsWith("{0}", StringComparison.Ordinal) || f.Contains(". {0}") ? f.Replace("{0}", al.Substring(0, 1).ToUpperInvariant() + al.Substring(1)) : f.Replace("{0}", al)); S.Aviso("propone_parada", m, r.Id); return;
            }
        }
    }
}
