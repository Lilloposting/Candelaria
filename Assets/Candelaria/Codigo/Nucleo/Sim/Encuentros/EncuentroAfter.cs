using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Un after en la casa de un amigo que no vino (y no sabe). Mesa, pista, cooler, sillón y una pared donde no hay que apoyarse; al minuto llegan los pacos. Los que se esconden en el clóset siguen hasta las 7.</summary>
    public sealed class EncAfter : Encuentro
    {
        enum Fiesta { Antes, Prendida, Pacos, Sigue }
        const float Radio = 8.5f; static readonly string[] Regalos = { "hielo", "donuts", "tequila", "chela", "piscola", "six_pack", "promo", "ron", "pipeno", "tropical_gin" }, Poses = { "t", "helicoptero", "gusano" };
        static readonly string[] FDueno = { "Pasen, pero no se apoyen en la pared", "¿Quién trajo hielo? ¿Nadie? ¿En serio?", "El baño es la segunda. No, la otra", "Bajen la voz, que la vieja de al lado...", "Yo tampoco vivo aquí" }, FAmigos = { "¿De quién es esta casa?", "Una y nos vamos", "Con amigos como estos..." };
        int casa = -1; string dueno = "", titulo = ""; Fiesta fiesta; Npc anfitrion; Objeto parlante; V2 centro, frente, puerta; bool pagado, trajeron; float tFiesta, tPacos, tSolo, tMusica; int multas;
        readonly Junta jBeer = new Junta(), jBaile = new Junta(); readonly HashSet<int> chelas = new HashSet<int>(), sillones = new HashSet<int>(), quedan = new HashSet<int>(), afuera = new HashSet<int>(); readonly Dictionary<int, int> partidos = new Dictionary<int, int>(), bailes = new Dictionary<int, int>(); readonly Dictionary<int, float> pared = new Dictionary<int, float>();
        readonly List<Monito> bailan = new List<Monito>(), juegan = new List<Monito>();
        struct Echado { public Monito M; public float T; public bool Closet; } readonly List<Echado> echados = new List<Echado>(); string contra = "";
        /// <summary>Los pacos llegan a los 60 s (90 con la mesa), pero esperan a que termine lo que se está jugando. Aguante = por si algo quedara abierto.</summary>
        float Limite { get { return trajeron ? 90f : 60f; } }
        const float Aguante = 42f; bool ultima;
        /// <summary>Todavía se puede partir un partido o un baile.</summary>
        bool Alcanza { get { return fiesta == Fiesta.Sigue || tFiesta < Limite; } }
        public int Casa { get { return casa; } }
        /// <summary>Adónde hay que llevar la mesa.</summary>
        public V2 Entrada { get { return casa >= 0 ? S.Mundo.Casas[casa].Reja + Mate.Dir(Rumbo) * 1.5f : S.Mundo.Caminable(Pos + Mate.Dir(Rumbo) * 7f); } }
        public bool HayMesa { get { Encuentro m = M.Buscar("mesa"); return m == null || trajeron; } }
        /// <summary>Antes, Prendida, Pacos o Sigue.</summary>
        public string Etapa { get { return fiesta.ToString(); } }
        protected override string Aviso { get { return titulo; } }
        /// <summary>Con casa no se muda: la fiesta, la reja y el aviso son de esa casa.</summary>
        public override bool Movil { get { return casa < 0; } }
        protected override float RadioAviso { get { return 45f; } }
        public override int Personajes { get { return 5; } }
        public override bool Ocupado { get { return fiesta == Fiesta.Pacos || Agarrados > 0 || base.Ocupado; } }

        public override bool ElegirLugar()
        {
            List<int> l = new List<int>(); IList<CasaAmigo> cs = S.Mundo.Casas;
            for (int i = 0; i < cs.Count; i++) if (M.CasaAjena(i) && T.Dist(cs[i].Reja) < 200f && M.Cabe(cs[i].Reja, this)) l.Add(i); if (l.Count > 1) l.Remove(M.UltimoAfter);
            if (l.Count == 0) { titulo = "Hay un after en un antejardín. Nadie sabe de quién es"; return M.EnLaCalle(this, false); }
            casa = S.Azar.Uno(l); M.UltimoAfter = casa; CasaAmigo c = cs[casa]; Pos = c.Reja; Rumbo = c.RumboReja; LugarId = c.Id; dueno = c.Apodo; FichaJugable f = S.Fichas.Jugable(c.Apodo.ToLowerInvariant()); if (f != null) dueno = f.Nombre; bool murio = false; foreach (string x in S.Run.Caidos) murio |= f != null && x.StartsWith(f.Id + "|", StringComparison.Ordinal);
            titulo = "After donde " + dueno + (murio ? ". Por eso estaba la casa sola" : ". " + dueno + " no sabe"); return true;
        }
        protected override void Armar()
        {
            frente = Mate.Dir(Rumbo); CasaAmigo c = casa >= 0 ? S.Mundo.Casas[casa] : null; if (c == null) titulo = "Hay un after en un antejardín. Nadie sabe de quién es"; centro = c != null ? V2.Mezcla(c.Entrada, c.Reja, 0.45f) : Pos; puerta = c != null ? c.Entrada : Pos - frente * 6f; V2 l = frente.Derecha;
            V2 mesa = centro + l * 4f, pista = centro - l * 4f, cooler = centro - frente * 1.5f + l * 1.2f, sillon = centro - frente * 1.5f - l * 1.4f;
            anfitrion = Crear("anfitrion_after", mesa + l * 1.6f, Mate.Rumbo(l * -1f)); Meter(anfitrion, mesa + l * 1.6f); Curados(2, pista, 2.2f, 0f, Mate.DosPI, true); Curados(2, Entrada, 2f, Rumbo - 0.6f, 1.2f);
            parlante = Poner(Utileria.Parlante, pista - l * 1.8f, Mate.Rumbo(l)); parlante.Marcar(Marca.Brillo, true); if (HayMesa) Poner(TipoObjeto.Mesa, mesa, 0, Rumbo); Poner(Utileria.Congelador, cooler, Rumbo); Poner(Utileria.Sillon, sillon, Rumbo); Poner(Utileria.Puerta, puerta + frente * 0.2f, Rumbo);
            Objeto v = Poner(TipoObjeto.Vela, centro, 0, 0f, Radio); v.Extra = 1;        // las comunes no entran a donde hay una vela: radio = el patio
            Tecla("after", Piso(Entrada), 2.4f, 0f, m => fiesta == Fiesta.Pacos || fiesta == Fiesta.Sigue || pagado ? null : trajeron ? "Entrar al after (gratis: trajeron la mesa)" : Regalo(m) != null ? "Entrar al after (con lo que traes)" : m.Plata >= 2 ? "Entrar al after (2 lucas)" : "Entrar al after (paga lo que tengas)", Entrar);
            Tecla("beerpong", Piso(mesa), 2f, 0f, m => !Andando(m) || !HayMesa || Van(partidos, m) >= 2 ? null : jBeer.Abierta ? jBeer.Puede(m) ? contra : null : !Alcanza || M.Jugandolo(this) > 0 && jugandoBeer ? null : "Jugar beerpong", m => { if (M.Perseguido(m)) return; if (jBeer.Abierta) jBeer.Sumar(m); else { jBeer.Partir(m, 4f, 2); contra = "Jugarle a " + m.Ficha.Nombre; } Participa(m); });
            Tecla("baile", Piso(pista), 2.6f, 0f, m => !Andando(m) || bailando || Van(bailes, m) >= 2 ? null : jBaile.Abierta ? jBaile.Puede(m) ? "Sumarse al baile" : null : Alcanza ? "Salir a la pista" : null, m => { if (M.Perseguido(m)) return; if (jBaile.Abierta) jBaile.Sumar(m); else jBaile.Partir(m, 4f, 8); Participa(m); });
            Tecla("cooler", Piso(cooler), 1.6f, 0f, m => Andando(m) && !chelas.Contains(m.Id) ? "Sacar una chela" : null, m => { chelas.Add(m.Id); Regalar(m, "chela"); Participa(m); });
            Tecla("sillon", Piso(sillon), 1.7f, 0f, m => !Andando(m) || Ocupa(sillon) ? null : fiesta == Fiesta.Sigue && S.PuedeDormir(m) ? "Quedarse a dormir en el sillón" : sillones.Contains(m.Id) ? null : "Sentarse en el sillón", m =>
            {
                if (fiesta == Fiesta.Sigue && S.PuedeDormir(m)) { S.Llegar(m, "after"); return; } sillones.Add(m.Id); Agarrar(m, Estado.Sentado, Piso(sillon) + new V3(0, 0.1f, 0), Rumbo); echados.Add(new Echado { M = m, T = 10f }); m.Poner("regenera", 10f, 1.5f);
            });
            Tecla("closet", Piso(puerta + frente * 0.6f), 2f, 0f, m => fiesta == Fiesta.Pacos && quedan.Count < 3 && Dentro(m) ? "Esconderse en el clóset" : null, m => { quedan.Add(m.Id); Agarrar(m, Estado.Adentro, m.Pos, Rumbo); echados.Add(new Echado { M = m, T = 10f, Closet = true }); S.Toast(m, "Calladito", 0); });
        }
        static int Van(Dictionary<int, int> d, Monito m) { int n; return d.TryGetValue(m.Id, out n) ? n : 0; }
        bool Ocupa(V2 sillon) { foreach (Echado e in echados) if (!e.Closet) return true; return false; }
        bool Andando(Monito m) { return pagado && (fiesta == Fiesta.Prendida || fiesta == Fiesta.Sigue) && !afuera.Contains(m.Id) && Dentro(m); }
        /// <summary>En el patio, de la reja para adentro.</summary>
        public bool Dentro(Monito m) { return D(m, centro) < Radio + 1f && (casa < 0 || V2.Punto(m.Pos.XZ - S.Mundo.Casas[casa].Reja, frente) < 0.3f); }
        static string Regalo(Monito m) { foreach (string r in Regalos) if (m.TieneItem(r)) return r; return null; }
        void Entrar(Monito m)
        {
            string r = Regalo(m); if (trajeron) S.Toast(m, "Pasen, los de la mesa", 1); else if (r != null) { S.Quitar(m, r); S.Decir(anfitrion ?? (Entidad)m, r == "hielo" ? "¡Trajo hielo! ¡El único!" : "Ya, con eso pasan todos"); } else Cobrar(m, 2, anfitrion);
            pagado = true; fiesta = Fiesta.Prendida; tFiesta = 0f; Abrir(); Participa(m); Di(anfitrion, FDueno); S.Toast(m, "Pasen al patio: mesa, pista, cooler y sillón", 0);
        }
        void Abrir() { if (casa < 0) return; M.DejarAbierta(casa); if (!S.Mundo.RejaAbierta(casa)) M.MoverReja(casa, true); }
        /// <summary>Llegó la mesa de beerpong: entrada gratis y 30 s más de fiesta.</summary>
        internal void TrajeronMesa() { if (Paso == Paso.Cerrado) return; trajeron = true; if (Paso == Paso.ALaVista) Poner(TipoObjeto.Mesa, centro + frente.Derecha * 4f, 0, Rumbo); }

        bool bailando, jugandoBeer;
        protected override void Pasar(float dt)
        {
            if (fiesta != Fiesta.Pacos && (tMusica += dt) > 4f) { tMusica = 0f; S.Sonido("cumbia", parlante.Pos, 1f, 60f); S.Visual("notas", parlante.Pos); }
            for (int i = echados.Count - 1; i >= 0; i--)
            {
                Echado e = echados[i]; e.T -= dt; Monito m = e.M; bool sale = !e.Closet && e.T < 9.4f && (m.Ent.Mover.Largo2 > 0.2f || m.Apreto(Boton.Saltar)); echados[i] = e; if (Agarrado(m) && e.T > 0f && !sale) continue;
                if (Agarrado(m)) { Largar(m); m.Sacar("regenera"); if (!sale && !e.Closet) S.Toast(m, "Alguien se te sentó encima", 0); } echados.RemoveAt(i);
            }
            if (fiesta == Fiesta.Antes) return; if (S.Tick % 30 == 0) Abrir(); int adentro = 0;
            foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && !afuera.Contains(m.Id) && Dentro(m)) { if (m.Jugador >= 0) adentro++; if (S.Tick % 15 == 0) { m.Poner("en_after", 1.5f); Curadera(m, 0.05f); } if (casa >= 0) Pared(m, dt); }
            if (adentro > 0 && S.Run.Hora < Reglas.HoraSol) S.Run.Hora += Reglas.HorasPorSegundo * dt;          // acá adentro la hora vuela: corre al doble
            if (S.Tick % 240 == 0) Di(S.Azar.Prob(0.6f) ? anfitrion : (Entidad)M.Amigo(centro, 9f), S.Azar.Prob(0.6f) ? FDueno : FAmigos);
            if (jBeer.Abierta && jBeer.Lista(dt, m => M.Libre(m) && Dentro(m))) Beerpong(); if (jBaile.Abierta && jBaile.Lista(dt, m => M.Libre(m) && Dentro(m))) Bailar();
            if (fiesta == Fiesta.Prendida)
            {
                tFiesta += dt; if (tFiesta > Limite && (tFiesta > Limite + Aguante || !base.Ocupado && !jBeer.Abierta && !jBaile.Abierta)) LlegaronLosPacos();
                else if (tFiesta > Limite && !ultima) { ultima = true; foreach (Monito m in S.Monitos) if (Dentro(m)) S.Toast(m, "Última canción: la vieja de al lado ya llamó a los pacos", 0); }
            } else if (fiesta == Fiesta.Pacos) { tPacos -= dt; if (tPacos <= 0f) Redada(); }
            else if (fiesta == Fiesta.Sigue) { tSolo = adentro > 0 || Agarrados > 0 ? 0f : tSolo + dt; if (tSolo > 20f || S.Run.Hora >= Reglas.HoraSol) { S.Toast(-1, "Se acabó el after", 0); Cerrar(); } }
        }
        /// <summary>3 segundos apoyado en la pared de la casa: un grito y una luca.</summary>
        void Pared(Monito m, float dt)
        {
            if (multas >= 2 || m.Jugador < 0) return; CasaAmigo c = S.Mundo.Casas[casa]; V2 d = Mate.Dir(c.RumboReja), v = m.Pos.XZ - c.Pos; float x = Math.Abs(V2.Punto(v, d.Derecha)) - c.Tam.X * 0.5f, z = Math.Abs(V2.Punto(v, d)) - c.Tam.Z * 0.5f, lejos = Math.Max(x, z) - Reglas.Radio; float t; pared.TryGetValue(m.Id, out t);
            t = lejos < 0.6f && m.Mini == "" && m.Mov.Estado == Estado.DePie && m.Mov.Vel.XZ.Largo < 1f ? t + dt : 0f; if (t > 3f) { t = 0f; multas++; Cobrar(m, 1); Di(anfitrion, "¡LA PARED! ¡No se apoyen en la pared!"); S.Sonido("grito", m.Pos); S.Toast(m, "Multa por apoyarse en la pared: 1 luca", 2); } pared[m.Id] = t;
        }

        // ---------- la mesa ----------
        void Beerpong()
        {
            jugandoBeer = true; juegan.Clear(); foreach (Monito m in jBeer.Quienes) partidos[m.Id] = Van(partidos, m) + 1;
            if (jBeer.Quienes.Count > 1) { Partida p = new Partida { Etiqueta = 1 }; int sem = M.NuevaSemilla(); Monito a = jBeer.Quienes[0], b = jBeer.Quienes[1]; M.Abrir(this, a, Minis.Beerpong(-1, b.Ficha.Id), 0f, sem, 0, 0, p); M.Abrir(this, b, Minis.Beerpong(-1, a.Ficha.Id), 0f, sem, 0, 0, p); juegan.Add(a); juegan.Add(b); if (p.Todas.Count == 0) { Devolver(juegan, partidos, null); jugandoBeer = false; } }
            else { int r = 0; for (int i = 0; i < 4; i++) if (S.Azar.Prob(0.45f)) r++; if (M.Abrir(this, jBeer.Quienes[0], Minis.Beerpong(r, anfitrion != null ? anfitrion.Ficha.Id : "anfitrion_after"), 0f, 0, 0, r) == null) { jugandoBeer = false; juegan.Add(jBeer.Quienes[0]); Devolver(juegan, partidos, null); } }
            jBeer.Vaciar();
        }
        /// <summary>El turno se devuelve al que no alcanzó a terminar (lo botaron, se cortó la fiesta).</summary>
        static void Devolver(List<Monito> l, Dictionary<int, int> van, Partida p) { foreach (Monito m in l) { bool termino = false; if (p != null) foreach (Sesion s in p.Todas) termino |= s.M == m; if (!termino) van[m.Id] = Math.Max(0, Van(van, m) - 1); } l.Clear(); }
        static int Vasos(int puntaje) { return (int)Math.Round(puntaje * 4 / 100.0); }
        void Cerveza(Monito m, int vasos) { for (int i = 0; i < vasos; i++) S.Tomar(m, 8f, "beerpong"); }
        public override void AlTerminarMini(Sesion s)
        {
            jugandoBeer = false; if (s.Interrumpida) { partidos[s.M.Id] = Van(partidos, s.M) - 1; return; } int yo = Vasos(s.Puntaje), el = s.Etiqueta; s.Resultado = yo > el ? 1f : yo == el ? 0.5f : 0f; Cerveza(s.M, el);
            if (s.Gano) s.Lucas = Premiar(s.M, 5); S.Toast(s.M, yo + " a " + el + (s.Gano ? ". ¡Le ganaste al dueño de casa!" : yo == el ? ". Empate" : ". Te ganó el dueño de casa"), s.Gano ? 1 : 0);
        }
        // ---------- la pista ----------
        void Bailar()
        {
            Partida p = new Partida { Etiqueta = 2 }; int sem = M.NuevaSemilla(); bailan.Clear(); foreach (Monito m in jBaile.Quienes) if (M.Abrir(this, m, Minis.Baile(Poses[m.Ficha.Indice % 3]), 0f, sem, 0, 0, p) != null) { bailes[m.Id] = Van(bailes, m) + 1; bailan.Add(m); } jBaile.Vaciar();
            bailando = p.Todas.Count > 0; if (!bailando) return; foreach (Monito a in S.Monitos) if (a.Jugador < 0 && a.EnPie && !a.Fantasma && p.Maquina.Count < 3 && D(a, centro) < Radio + 4f && Papeles.De(a.Ficha.Id) != Papel.Pasa) { p.Maquina.Add(a); p.Puntos.Add(M.PuntajeMaquina(a)); M.Llamar(a, 24f, 2.2f, parlante); }
        }
        public override void AlTerminarPartida(Partida p)
        {
            if (p.Etiqueta == 1)
            {
                jugandoBeer = false; if (p.Todas.Count < 2) { foreach (Sesion s in p.Todas) s.Resultado = -1f; Devolver(juegan, partidos, null); return; } juegan.Clear(); Sesion a = p.Todas[0], b = p.Todas[1]; int va = Vasos(a.Puntaje), vb = Vasos(b.Puntaje); a.Resultado = va > vb ? 1f : va == vb ? 0.5f : 0f; b.Resultado = 1f - a.Resultado; Cerveza(a.M, vb); Cerveza(b.M, va);
                Sesion g = a.Gano ? a : b.Gano ? b : null; if (g != null) g.Lucas = Premiar(g.M, 5); S.Toast(a.M, va + " a " + vb, a.Gano ? 1 : 0); S.Toast(b.M, vb + " a " + va, b.Gano ? 1 : 0); return;
            }
            bailando = false; Devolver(bailan, bailes, p); if (p.Todas.Count == 0) return; foreach (Sesion s in p.Todas) if (s.Gano) { s.Lucas = Premiar(s.M, 3); CargarPoder(s.M); }
            if (p.Todas.Count + p.Maquina.Count < 3 || p.Promedio <= 70) return;
            S.Toast(-1, "¡La casa entera está bailando!", 1); S.Visual("confeti", Piso(centro), 6f); foreach (Monito m in S.Monitos) if (m.EnPie && D(m, centro) < Radio + 1f) S.Curar(m, 20f); foreach (Npc n in S.Npcs) if (n.Hostil && !(n.Mente is Encuentro) && V2.Dist(n.Pos.XZ, Pos) < 25f) { if (n.Ficha.Clase == "jefa") n.Poner("lento", 6f, 0.6f); else n.Poner("bailando", 6f); }
        }

        // ---------- ¡los pacos! ----------
        void LlegaronLosPacos()
        {
            M.CortarMinis(this); Vaciar(); fiesta = Fiesta.Pacos; tPacos = 8f; parlante.Marcar(Marca.Brillo, false); S.Sonido("sirena", Pos.Con(0f), 1f, 70f);
            foreach (Monito m in S.Monitos) if (Dentro(m)) { S.Toast(m, "¡LOS PACOS! Sal del patio o escóndete en el clóset: 8 segundos", 2); if (m.Jugador < 0) { m.Sacar("puesto"); M.Llamar(m, 8f, 2f, null); } }
        }
        void Vaciar() { jBeer.Vaciar(); jBaile.Vaciar(); Devolver(bailan, bailes, null); Devolver(juegan, partidos, null); bailando = jugandoBeer = false; }
        void Redada()
        {
            int queda = 6; foreach (Monito m in S.Monitos)
            {
                if (m.Fantasma || !m.EnPie || quedan.Contains(m.Id)) continue; if (!Dentro(m)) { afuera.Add(m.Id); continue; } afuera.Add(m.Id); if (m.Jugador < 0) continue;
                if (Agarrado(m)) Largar(m); int n = queda > 0 ? Cobrar(m, Math.Min(2, queda)) : 0; queda -= n; V2 sale = Entrada - m.Pos.XZ; Botar(m, sale, 6f, 2f); S.Toast(m, n > 0 ? "Te pillaron parado en el patio: −" + n + (n == 1 ? " luca" : " lucas") : "Te pillaron y no tenías con qué pagar", 2); if (n == 0) S.Aviso("patrulla", m);
            }
            if (quedan.Count == 0) { Cerrar(); return; } fiesta = Fiesta.Sigue; tSolo = 0f; parlante.Marcar(Marca.Brillo, true); foreach (int id in quedan) { Monito m = S.Buscar(id) as Monito; if (m != null) S.Toast(m, "Se fueron los pacos. Para ustedes el after sigue hasta las 7", 1); }
        }
        protected override void AlCerrar() { Vaciar(); foreach (Echado e in echados) e.M.Sacar("regenera"); echados.Clear(); if (casa >= 0 && pagado) M.CerrarReja(casa); }
        /// <summary>Se fueron todos: el after sigue abierto por si vuelven.</summary>
        protected override void AlGuardar() { Vaciar(); echados.Clear(); if (casa >= 0 && pagado) M.CerrarReja(casa); }
    }

    /// <summary>La mesa de beerpong, botada en la calle: se lleva entre dos hasta el after. Uno solo la arrastra. Cada vez que se cae pierde una pata.</summary>
    public sealed class EncMesa : Encuentro
    {
        static readonly string[] FGrito = { "¡A la cuenta de tres! ¿A la de tres o después de tres?", "¡Pivotea! ¡PIVOTEA!", "Se me resbala", "Yo miro que no venga nadie" };
        readonly Monito[] llevan = new Monito[2]; readonly Interactuable[] puntas = new Interactuable[2]; Objeto mesa, foco; int patas = 4; float tMal, tRuido, tSolo, tIA, tTala, tLejos; bool talaYa; V2 destino; string adonde = "el after"; Interactuable suelta;
        public int Patas { get { return patas; } }
        public V2 Destino { get { return destino; } }
        public Objeto Mesa { get { return mesa; } }
        public bool Lleva(Monito m) { return llevan[0] == m || llevan[1] == m; }
        protected override string Aviso { get { return "Falta la mesa pal beerpong"; } }
        public override int Personajes { get { return 0; } }
        public override bool Ocupado { get { return llevan[0] != null || llevan[1] != null; } }
        EncAfter After { get { EncAfter a = M.Buscar("after") as EncAfter; return a != null && a.Paso != Paso.Cerrado ? a : null; } }
        public override bool ElegirLugar()
        {
            EncAfter a = After; if (a == null) return M.EnLaCalle(this, false, 0.25f, 0.7f); float m; int k = T.MasCerca(a.Pos, out m);
            for (int i = 0; i < 6; i++) { V2 d; float x = m - S.Azar.Entre(100f, 160f); if (x < 25f) x = m + S.Azar.Entre(100f, 160f); if (x > T.Largos[k] - 40f) continue; V2 p = S.Mundo.Caminable(T.Punto(k, x, out d)); if (!M.Cabe(p, this)) continue; Pos = p; Rumbo = Mate.Rumbo(-d); return true; } return false;
        }
        protected override void Armar()
        {
            EncAfter a = After; if (a != null) destino = a.Entrada; else { float m; V2 d; int k = T.MasCerca(Pos, out m); destino = S.Mundo.Caminable(T.Punto(k, Math.Min(T.Largos[k] - 30f, m + 130f), out d) + d.Derecha * 3f); adonde = "un carrete en la vereda"; Curados(3, destino, 2.2f); Poner(Utileria.Parlante, destino).Marcar(Marca.Brillo, true); }
            mesa = Poner(TipoObjeto.Mesa, Pos, patas, Rumbo + Mate.PI * 0.5f, 1.1f); mesa.Marcar(Marca.Brillo, true); foco = Poner(Utileria.Letrero, Al(0f, 2f), Rumbo);
            for (int i = 0; i < 2; i++) { int k = i; puntas[i] = Tecla("mesa", mesa.Pos, 1.4f, 0f, m => llevan[k] == null ? k == 0 && llevan[1] == null || k == 1 && llevan[0] == null ? "Tomar esta punta" : "Tomar la otra punta" : llevan[k].Jugador < 0 || llevan[k] != m ? "Relevarlo" : null, m => Tomar(m, k)); }
            suelta = TeclaPara("soltar_mesa", mesa.Pos, 3f, m => Lleva(m) ? "Soltar la mesa" : null, m => { S.Decir(m, "Se me resbala"); Dejar(m); }); Puntas();
        }
        V2 Eje { get { return Mate.Dir(mesa.Rumbo); } }
        void Puntas() { V2 e = Eje; for (int i = 0; i < 2; i++) puntas[i].Pos = mesa.Pos + (e * (i == 0 ? 1f : -1f)).Con(0f); suelta.Pos = mesa.Pos; }
        void Tomar(Monito m, int k)
        {
            if (Lleva(m) || M.Perseguido(m)) return; if (llevan[k] != null) Suelto(k); llevan[k] = m; m.Poner("manos", 0.2f); Participa(m); tMal = 0f; if (llevan[1 - k] == null) S.Toast(m, "Hay que llevarla a " + adonde + " (" + (int)V2.Dist(mesa.Pos.XZ, destino) + " m). Entre dos se va mejor", 0); S.DecirUna(m, FGrito);
        }
        void Suelto(int k) { if (llevan[k] != null) llevan[k].Sacar("manos"); llevan[k] = null; }
        void Dejar(Monito m) { for (int k = 0; k < 2; k++) if (llevan[k] == m) Suelto(k); mesa.Pos = Piso(S.Mundo.Caminable(mesa.Pos.XZ)); }
        void Caer()
        {
            Suelto(0); Suelto(1); mesa.Pos = Piso(S.Mundo.Caminable(mesa.Pos.XZ)); patas--; mesa.Extra = (byte)patas; tMal = 0f; S.Sonido("caida", mesa.Pos); S.Visual("polvo", mesa.Pos, 1.5f); Ruido(mesa, "20");
            if (patas <= 0) { S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "La mesa ya no tiene patas. Se jugará en el suelo", N = 2, Pos = mesa.Pos, Para = -1, Radio = 40f }); Cerrar(); } else S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = patas == 3 ? "Ya pesa menos, tiene tres patas" : patas == 2 ? "Le quedan dos patas" : "Le queda una pata", N = 2, Pos = mesa.Pos, Para = -1, Radio = 40f });
        }
        protected override void Pasar(float dt)
        {
            for (int k = 0; k < 2; k++) { Monito m = llevan[k]; if (m == null) continue; if (!m.EnPie || m.Mini != "" || m.Cargando != 0 || m.CargadoPor != 0) { Suelto(k); continue; } if (m.Mov.Estado == Estado.Flop || m.Mov.Estado == Estado.Aturdido) { Caer(); return; } if (m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) Suelto(k); }
            Monito a = llevan[0], b = llevan[1]; if (a == null && b == null) return; if (a == null || b == null) Ayudante(a ?? b, dt); else tSolo = 0f; a = llevan[0]; b = llevan[1]; Monito uno = a ?? b; if (uno.Jugador < 0 && (a == null || b == null || b.Jugador < 0 && a.Jugador < 0)) { Suelto(0); Suelto(1); return; }
            bool maquina = a != null && a.Jugador < 0 || b != null && b.Jugador < 0, dos = a != null && b != null; float sep = dos ? V2.Dist(a.Pos.XZ, b.Pos.XZ) : 0f; if (maquina && sep > 2.8f) dos = false;           // el ayudante todavía viene llegando
            if (dos && !maquina && (sep > 2.8f || sep < 1f)) { if ((tMal += dt) > 0.6f) { Caer(); return; } } else tMal = 0f;
            Monito h = uno.Jugador >= 0 ? uno : b; if (maquina && !Acompanar(h == a ? 1 : 0, h, sep, dt)) dos = false; V2 meta = dos && sep > 0.5f ? V2.Mezcla(a.Pos.XZ, b.Pos.XZ, 0.5f) : h.Pos.XZ - Mate.Dir(h.Rumbo) * 1.2f; mesa.Pos = meta.Con(h.Pos.Y + (dos ? 0.45f : 0.2f)); mesa.Rumbo = dos && sep > 0.5f ? Mate.Rumbo(a.Pos.XZ - b.Pos.XZ) : h.Rumbo + (llevan[1] == h ? Mate.PI : 0f);           // la punta libre queda siempre al otro lado
            float paso = dos ? tTala > 0f ? 0.60f : 0.75f : 0.50f; for (int k = 0; k < 2; k++) if (llevan[k] != null) { llevan[k].Poner("manos", 0.2f); llevan[k].Poner("lento", 0.2f, paso); llevan[k].EsperaGolpe = Math.Max(llevan[k].EsperaGolpe, 0.2f); if (llevan[k].Apreto(Boton.Botar)) { llevan[k].EntAntes.Botones |= Boton.Botar; Dejar(llevan[k]); return; } }
            if (!dos && (tRuido += dt) > 2f) { tRuido = 0f; Ruido(h, "12"); S.Sonido("tropiezo", mesa.Pos, 0.5f); } Puntas(); Tala(dt);
            if (S.Tick % 3 == 0) foreach (Npc n in S.Npcs) if (n.Hostil && n.Ficha.Clase != "jefa" && !(n.Mente is Encuentro) && V3.Dist(n.Pos, mesa.Pos) < 1.6f) S.Empujar(n, ((n.Pos - mesa.Pos).XZ.Normal * 6f).Con(1.5f));
            if (V2.Dist(mesa.Pos.XZ, destino) < 4f) Entregar();
        }
        /// <summary>
        /// Mientras lleva la mesa, al amigo de la máquina lo mueve el encuentro y no su cabeza (el efecto "quieto" le apaga las piernas a ModuloAmigos):
        /// se va a su punta y la sigue a 1,9 m del que manda. Si queda pegado a más de 4 m por 3 s, la suelta. False = la soltó.
        /// </summary>
        bool Acompanar(int k, Monito h, float sep, float dt)
        {
            Monito a = llevan[k]; tLejos = sep > 4f ? tLejos + dt : 0f; if (tLejos > 3f) { tLejos = 0f; tSolo = -6f; S.Decir(a, "Se me resbala"); Suelto(k); return false; }
            V2 v = a.Pos.XZ - h.Pos.XZ, punta = h.Pos.XZ + (sep > 0.3f ? v * (1f / sep) : Mate.Dir(h.Rumbo) * -1f) * 1.9f, d = punta - a.Pos.XZ; float l = d.Largo; a.Poner("quieto", 0.2f); a.Quieto = 0f;
            V2 anda = l > 0.05f ? d * ((Math.Min(6f, l * 10f) + Reglas.Freno * dt) / l) : new V2(0, 0); a.Mov.Vel = anda.Con(a.Mov.Vel.Y); if (sep > 0.3f) a.Mov.Rumbo = Mate.GirarHacia(a.Mov.Rumbo, Mate.Rumbo(-v), 10f * dt); return true;          // quieto frena 20 m/s²: se le suma para que quede en lo pedido
        }
        /// <summary>Un amigo de la máquina toma la otra punta al rato; a veces la suelta porque vio un completo.</summary>
        void Ayudante(Monito m, float dt)
        {
            if ((tSolo += dt) < 1.2f || m.Jugador < 0) return; tSolo = 0f; Monito a = M.Amigo(mesa.Pos.XZ, 9f, x => Papeles.De(x.Ficha.Id) == Papel.SeMete) ?? (M.Solo ? M.Amigo(mesa.Pos.XZ, 7f, x => Papeles.De(x.Ficha.Id) != Papel.Pasa && x.Ficha.Id != "tala") : null); if (a == null) return;
            int k = llevan[0] == null ? 0 : 1; llevan[k] = a; tIA = 10f; S.Decir(a, "Yo apaño");
        }
        void Tala(float dt)
        {
            for (int k = 0; k < 2; k++) if (llevan[k] != null && llevan[k].Jugador < 0) { if ((tIA -= dt) <= 0f) { tIA = 10f; if (S.Azar.Prob(0.08f)) { S.Decir(llevan[k], "¡Un completo!"); Caer(); return; } } }
            if (tTala > 0f) tTala -= dt; else if (!talaYa && S.Tick % 30 == 0) { Monito t = M.AmigoLlamado("tala", mesa.Pos.XZ, 4f); if (t != null && !Lleva(t)) { talaYa = true; tTala = 8f; S.Decir(t, "Yo voy arriba"); } }
        }
        public override void AlGolpear(Monito quien, Cuerpo a) { Monito t = a as Monito; if (t != null && t.Ficha.Id == "tala") tTala = 0f; }
        void Entregar()
        {
            List<Monito> l = new List<Monito>(); foreach (Monito m in llevan) if (m != null && m.Jugador >= 0) l.Add(m); Suelto(0); Suelto(1); int n = Repartir(l, 4 + patas); EncAfter a = After; if (a != null) a.TrajeronMesa(); foreach (Monito m in l) S.Toast(m, "¡Llegó la mesa! " + n + " lucas" + (a != null ? " y entrada gratis al after" : ""), 1); S.Visual("confeti", mesa.Pos); mesa.Borrar = true; Cerrar();
        }
        protected override void AlCerrar() { Suelto(0); Suelto(1); }
        protected override void AlGuardar() { AlCerrar(); }
    }
}
