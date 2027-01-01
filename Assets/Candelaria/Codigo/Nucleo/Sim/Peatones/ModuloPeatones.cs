using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Gente de relleno por las veredas (fichas peaton_*): caminan, esperan micro, fuman, hablan por telefono, trotan o van curados. No piden nada ni se acercan.
    /// No cuentan para el tope del director: tienen el suyo, aparecen fuera de vista, lejos de la disco y pasado el primer minuto, y se borran lejos.
    /// Lo unico que se les puede hacer es robarles (E): la barra de MiniRobo. Bien = 100 pesos y nada mas; mal = grita, te corretea un rato y quedas "fichado" para los pacos.
    /// </summary>
    public sealed class ModuloPeatones : Modulo
    {
        public const int TopeBase = 5, TopeMax = 10, TopeCerca = 6, MismaFicha = 2, Premio = 100;
        public const float Desde = 60f, LejosDisco = 85f, MinAparece = 34f, MaxAparece = 72f, Mira = 70f, SeBorra = 115f, Aparte = 12f, Cada = 2.6f;
        public const float Fichado = 180f, Corretea = 6f, Reaccion = 1f, VelCorretea = 4.3f, VelTrote = 3.4f, Alcanza = 1.3f, DanoAlcanza = 6f, RadioRobo = 1.8f;
        public const string Camina = "camina", Espera = "espera", Fuma = "fuma", Telefono = "telefono", Trota = "trota", Curado = "curado", Roban = "roban", Persigue = "persigue", Ofendido = "ofendido", Susto = "susto";

        /// <summary>El estado de uno: va en Npc.Mente.</summary>
        public sealed class Peaton
        {
            public Npc N; public Interactuable Robar; public string Hace = "", Propio = ""; public float T, Dura, TVapor, TFrase, TRuta, TSolo, TAtasco, Mirar, Despues; public V2 Meta, Antes; public bool Va, SeVa;
            public readonly List<int> Robado = new List<int>();
            // el robo abierto
            public Monito Ladron; public int Slot, Semilla; public float Dif, TRobo;
        }

        readonly List<Peaton> gente = new List<Peaton>(); readonly List<FichaNpc> fichas = new List<FichaNpc>(); readonly List<float> pesos = new List<float>(); readonly List<V2> paraderos = new List<V2>(); readonly HashSet<int> avisados = new HashSet<int>();
        V2 disco; bool hayDisco; float espera; int rutas, ultima = -1, penultima = -1; Azar az = new Azar(1);
        /// <summary>Los que andan ahora (para pruebas y para mirar).</summary>
        public IList<Peaton> Gente { get { return gente; } }

        protected override void AlConectar()
        {
            S.AlMensaje += Recibir;
            S.AlGolpear += (m, c) => { Npc n = c as Npc; Peaton p = n != null ? n.Mente as Peaton : null; if (p != null) Empujado(p, m); };
        }
        public override void IniciarRun()
        {
            Olvidar(); foreach (FichaNpc f in S.Fichas.Npcs) if (f.Relleno) fichas.Add(f); az = new Azar(S.Run.Semilla * 7919 + 101);        // dado propio, sembrado con la noche: no les corre los numeros a los demas modulos
            Lugar c = S.Mundo.BuscarLugar("candelaria"); hayDisco = c != null; disco = c != null ? c.Entrada : new V2(0, 0); espera = 0f;
            MapaPueblo m = FabricaSala.Pueblo(S.Mundo); if (m != null) foreach (ObjetoMapa o in m.Datos.Objetos) if (o.Tipo == "paradero") paraderos.Add(o.Pos);
        }
        public override void TerminarRun() { Olvidar(); }
        void Olvidar() { gente.Clear(); fichas.Clear(); paraderos.Clear(); avisados.Clear(); ultima = penultima = -1; }

        /// <summary>Cuantos a la vez: uno mas por cada jugador sobre el primero.</summary>
        public int Tope() { return Math.Min(TopeMax, TopeBase + Math.Max(1, S.Jugadores)); }
        public static bool Es(Npc n) { return n != null && n.Mente is Peaton; }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            rutas = 1; for (int i = gente.Count - 1; i >= 0; i--) { Peaton p = gente[i]; if (p.N.Borrar || S.Buscar(p.N.Id) != p.N) { Sacar(p); gente.RemoveAt(i); } }
            if (fichas.Count == 0) return;
            if (S.Tick % 15 == 0) { Borrar(0.5f); espera -= 0.5f; if (espera <= 0f && S.TFase >= Desde && gente.Count < Tope() && Aparecer()) espera = Cada; }
            for (int i = 0; i < gente.Count; i++) Vivir(gente[i], dt);
            if (S.Tick % 300 == 0) for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Pesos > 0 && S.Monitos[i].Jugador >= 0) Pesos.Avisar(S, S.Monitos[i]);       // por si entró tarde o cambió de monito
        }
        public override void Despues(float dt)
        {
            if (gente.Count == 0) return;
            for (int i = 0; i < S.Eventos.Count; i++)
            {
                Evento e = S.Eventos[i]; if (e.Tipo != TipoEvento.Sonido) continue; float r = e.Txt == "petardo" ? 13f : e.Txt == "bocina" ? 10f : e.Txt == "grito" ? 9f : 0f; if (r <= 0f) continue;
                for (int k = 0; k < gente.Count; k++) { Peaton p = gente[k]; if (p.Hace != Roban && p.Hace != Persigue && p.N.Id != e.A && V2.Dist(p.N.Mov.Pos.XZ, e.Pos.XZ) < r && V2.Dist(p.N.Mov.Pos.XZ, e.Pos.XZ) > 0.3f) Asustar(p, e.Pos.XZ); }
            }
        }
        public override float AlDanar(Cuerpo v, Entidad quien, float dano, string causa) { return Es(v as Npc) ? 0f : dano; }      // no se pelean: solo se los bota o se les roba

        // ---------- aparecer y desaparecer ----------
        bool Aparecer()
        {
            Monito m = null; int k = 0; for (int i = 0; i < S.Monitos.Count; i++) { Monito x = S.Monitos[i]; if (!Centro(x)) continue; int w = x.Jugador >= 0 ? 3 : 1; k += w; if (az.Entre(0, k) < w) m = x; }
            if (m == null || Cerca(m.Pos.XZ, Mira) >= TopeCerca) return false;
            for (int i = 0; i < 5; i++)
            {
                V2 v = m.Mov.Vel.XZ; bool adelante = v.Largo > 1f && az.Prob(0.65f);       // casi siempre por donde va, para que se le cruce
                V2 p = adelante ? S.Mundo.PuntoCalle(az, m.Pos.XZ + v.Normal * az.Entre(40f, 58f), 0f, 14f) : S.Mundo.PuntoCalle(az, m.Pos.XZ, MinAparece + 2f, MaxAparece - 4f);
                if (!Sirve(p, m)) continue;
                FichaNpc f = Elegir(); if (f == null) return false; return Poner(f.Id, p, az.Entre(-3f, 3f)) != null;
            }
            return false;
        }
        /// <summary>Pone uno a mano, sin mirar topes ni distancias (pruebas, o un lugar que quiera gente). hace vacio = lo suyo o caminar.</summary>
        public Peaton Poner(string ficha, V2 p, float rumbo, string hace = "")
        {
            Npc n = S.CrearNpc(ficha, p, rumbo); if (n == null) return null;
            Peaton q = new Peaton { N = n, Propio = Quehacer(ficha), TFrase = az.Entre(6f, 16f) }; n.Mente = q; n.Hostil = false; gente.Add(q);
            q.Robar = S.Interactua("robar", n.Pos, RadioRobo, 0f, x => TextoRobo(q, x), x => Robar(q, x)); q.Robar.Sigue = n.Id;
            if (hace == Camina || hace == Trota || hace == Curado) Caminar(q, false); else if (hace != "") Pasar(q, hace); else if (q.Propio == Trota || q.Propio == Curado || q.Propio == Camina || az.Prob(0.5f)) Caminar(q, false); else Pasar(q, q.Propio);
            return q;
        }
        static bool Centro(Monito m) { return m.EnPie && !m.Fantasma && m.Mov.Estado != Estado.Adentro && m.Mov.Estado != Estado.EnAuto; }
        bool Sirve(V2 p, Monito m)
        {
            float d = V2.Dist(p, m.Pos.XZ); if (d < MinAparece || d > MaxAparece + 6f) return false; if (hayDisco && V2.Dist(p, disco) < LejosDisco) return false;
            if (S.Mundo.SoloAuto(p.X, p.Z) || S.Mundo.EnRio(p.X, p.Z) || S.Mundo.Tipo(p.X, p.Z) == TipoSuelo.Agua) return false;
            for (int i = 0; i < gente.Count; i++) if (V2.Dist(gente[i].N.Mov.Pos.XZ, p) < Aparte) return false;
            return FueraDeVista(p, S.Mundo.Suelo(p.X, p.Z, m.Pos.Y + 2f));
        }
        /// <summary>Nadie lo tiene cerca ni en la mira (casi 110 grados de cono, con muros de por medio). y = el suelo donde estaria: se mira a la guata y a la cabeza.</summary>
        public bool FueraDeVista(V2 p, float y)
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.Vivo || m.Llego || m.Fantasma) continue; V2 d = p - m.Pos.XZ; float l = d.Largo; if (l < MinAparece) return false; if (l > Mira) continue;
                if (Math.Abs(Mate.DifAngulo(m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo, Mate.Rumbo(d))) < 0.95f && (S.Mundo.Ve(m.Pos + new V3(0, 1.5f, 0), p.Con(y + 0.9f)) || S.Mundo.Ve(m.Pos + new V3(0, 1.5f, 0), p.Con(y + 1.75f)))) return false;
            }
            return true;
        }
        FichaNpc Elegir()
        {
            pesos.Clear(); float tot = 0f; for (int i = 0; i < fichas.Count; i++) { int hay = 0; for (int k = 0; k < gente.Count; k++) if (gente[k].N.Ficha == fichas[i]) hay++; float w = hay >= MismaFicha ? 0f : i == ultima ? 0.15f : i == penultima ? 0.5f : 1f; pesos.Add(w); tot += w; }
            if (tot <= 0f) return null; int c = az.Peso(pesos); penultima = ultima; ultima = c; return fichas[c];
        }
        int Cerca(V2 p, float r) { int n = 0; for (int i = 0; i < gente.Count; i++) if (V2.Dist2(gente[i].N.Mov.Pos.XZ, p) < r * r) n++; return n; }
        float MasCerca(V2 p) { float r = 1e18f; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Vivo && !m.Llego && !m.Fantasma) r = Math.Min(r, V2.Dist2(m.Pos.XZ, p)); } return (float)Math.Sqrt(r); }
        /// <summary>Se va el que quedo lejos, o el que nadie mira hace rato desde mas alla de 80 m. El ofendido se va apenas nadie lo mire.</summary>
        void Borrar(float dt)
        {
            for (int i = 0; i < gente.Count; i++)
            {
                Peaton p = gente[i]; if (p.Ladron != null) continue; float d = MasCerca(p.N.Mov.Pos.XZ); bool solo = (d > 80f || p.SeVa && d > 25f) && FueraDeVista(p.N.Mov.Pos.XZ, p.N.Mov.Pos.Y);
                bool disco = hayDisco && V2.Dist(p.N.Mov.Pos.XZ, this.disco) < LejosDisco - 5f && p.Hace != Persigue;
                p.TSolo = solo || disco && FueraDeVista(p.N.Mov.Pos.XZ, p.N.Mov.Pos.Y) ? p.TSolo + dt : 0f; if (d > SeBorra || p.TSolo > (p.SeVa || disco ? 1f : 6f)) p.N.Borrar = true;
            }
        }
        void Sacar(Peaton p) { if (p.Robar != null) p.Robar.Borrar = true; if (p.Ladron != null) Cerrar(p, false); }

        // ---------- que hace cada uno ----------
        static string Quehacer(string ficha)
        {
            switch (ficha) { case "peaton_micro": return Espera; case "peaton_pucho": return Fuma; case "peaton_celular": return Telefono; case "peaton_curado": return Curado; case "peaton_trote": return Trota; default: return Camina; }
        }
        void Pasar(Peaton p, string hace, float dura = -1f)
        {
            p.Hace = hace; p.T = 0f; p.Va = false; p.TVapor = az.Entre(1f, 3f); Npc n = p.N; n.EstadoIA = hace; n.TEstado = 0f;
            p.Dura = dura > 0f ? dura : hace == Espera ? az.Entre(18f, 40f) : hace == Fuma || hace == Telefono ? az.Entre(14f, 28f) : hace == Susto ? 3f : 30f;
            bool caza = hace == Persigue; n.Hostil = caza; n.Marcar(Marca.Persiguiendo, caza); if (!caza) n.Objetivo = 0; n.Marcar(Marca.Hablando, hace == Telefono);
            if (hace == Espera) { float r; V2 a = S.Mundo.PuntoAuto(n.Mov.Pos.XZ, out r); p.Mirar = V2.Dist(a, n.Mov.Pos.XZ) > 0.5f ? Mate.Rumbo(a - n.Mov.Pos.XZ) : n.Mov.Rumbo; } else p.Mirar = n.Mov.Rumbo;
        }
        /// <summary>A otra parte: sigue mas o menos para donde iba, nunca hacia la disco. La de la micro busca un paradero.</summary>
        void Caminar(Peaton p, bool lento)
        {
            Npc n = p.N; V2 yo = n.Mov.Pos.XZ, sigue = Mate.Dir(n.Mov.Rumbo); bool lejos = p.Propio == Trota, hay = false; V2 meta = yo;
            if (p.Propio == Espera && paraderos.Count > 0 && az.Prob(0.7f)) { float md = 70f; foreach (V2 q in paraderos) { float d = V2.Dist(q, yo); if (d < md && d > 3f && (!hayDisco || V2.Dist(q, disco) > LejosDisco)) { md = d; meta = q; hay = true; } } }
            for (int i = 0; i < 5 && !hay; i++) { V2 c = yo + sigue * (lejos ? 45f : 22f); V2 q = S.Mundo.PuntoCalle(az, c, lejos ? 20f : 10f, lejos ? 60f : 40f); if ((!hayDisco || V2.Dist(q, disco) > LejosDisco) && V2.Dist(q, yo) > 8f && !S.Mundo.SoloAuto(q.X, q.Z)) { meta = q; hay = true; } else sigue = sigue.Derecha; }
            if (!hay) meta = hayDisco ? yo + (yo - disco).Normal * 30f : yo + sigue * 30f;
            Pasar(p, p.Propio == Trota ? Trota : p.Propio == Curado ? Curado : lento ? Telefono : Camina, 90f); p.Meta = meta; p.Va = true; n.Ruta.Clear(); n.IRuta = 0; p.TRuta = 0f; p.TAtasco = 0f; p.Antes = yo;
        }
        /// <summary>Termino lo que hacia: lo suyo un rato, o seguir caminando.</summary>
        void Siguiente(Peaton p)
        {
            if (p.SeVa) { Caminar(p, false); return; }
            bool quieto = p.Hace == Espera || p.Hace == Fuma || p.Hace == Telefono && !p.Va;
            if (!quieto && (p.Propio == Espera || p.Propio == Fuma || p.Propio == Telefono) && az.Prob(0.65f)) { Pasar(p, p.Propio); return; }
            if ((p.Propio == Curado || p.Propio == Camina) && !quieto && az.Prob(0.3f)) { Pasar(p, Espera, az.Entre(4f, 9f)); return; }       // se para en la esquina, o a pensar
            Caminar(p, p.Propio == Telefono && az.Prob(0.5f));
        }

        void Vivir(Peaton p, float dt)
        {
            Npc n = p.N; p.T += dt; n.TEstado = p.T; if (p.TFrase > 0f) p.TFrase -= dt; if (p.Despues > 0f && (p.Despues -= dt) <= 0f) { S.DecirUna(n, n.Ficha.FrasesDerrota, 20f); p.TFrase = 12f; }
            if (n.Mov.Estado == Estado.Flop || n.Tiene("aturdido")) { if (p.Ladron != null) Cerrar(p, false); S.MoverNpc(n, new V2(0, 0), 0f); return; }       // si lo botan mientras le roban, se suelta sin castigo
            V2 dir = new V2(0, 0); float vel = 0f; V2 yo = n.Mov.Pos.XZ;
            switch (p.Hace)
            {
                case Roban: TickRobo(p, dt); n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, p.Mirar, 3f * dt); break;
                case Persigue:
                    {
                        Monito o = S.Buscar(n.Objetivo) as Monito; if (o == null || !Conducta.Blanco(o) || p.T > p.Dura) { Rendirse(p, o); break; }
                        V2 d = o.Pos.XZ - yo; float l = d.Largo; dir = l > 0.01f ? d * (1f / l) : new V2(0, 1);
                        if (p.T < Reaccion) { n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, Mate.Rumbo(dir), 8f * dt); dir = new V2(0, 0); break; }        // primero grita y se da vuelta: alcanzas a arrancar
                        vel = VelCorretea * (n.Ficha.Id == "peaton_trote" ? 1.15f : 1f);
                        if (p.TFrase <= 0f) { p.TFrase = az.Entre(2.2f, 3.2f); S.DecirUna(n, n.Ficha.FrasesAtaque, 30f); }
                        if (l < Alcanza + o.Radio && Math.Abs(o.Pos.Y - n.Mov.Pos.Y) < 1.4f) Alcanzar(p, o, dir);
                        break;
                    }
                case Susto: case Ofendido:
                    if (p.T > p.Dura) { if (p.Hace == Ofendido) p.SeVa = true; Siguiente(p); break; }
                    { V2 d = yo - p.Meta; dir = d.Largo2 > 0.01f ? d.Normal : Mate.Dir(n.Mov.Rumbo); vel = p.Hace == Susto ? 3.6f : 2.1f; }       // Meta = de donde arranca
                    break;
                case Espera: case Fuma:
                    n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, p.Mirar + 0.25f * Mate.Sen(p.T * 0.4f + n.Id), 2f * dt);
                    if (p.Hace == Fuma && (p.TVapor -= dt) <= 0f) { p.TVapor = az.Entre(3.2f, 5f); Vapor(n); }
                    if (p.T > p.Dura) Siguiente(p); else Charla(p, 9f, 16f, 26f); break;
                default:
                    if (!p.Va) { if (p.T > p.Dura) Siguiente(p); n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, p.Mirar, 2f * dt); Charla(p, 14f, 7f, 11f); break; }      // telefono parado
                    vel = p.Hace == Trota ? VelTrote : p.Hace == Telefono ? n.Ficha.Velocidad * 0.6f : n.Ficha.Velocidad;
                    if (Andar(p, dt, out dir)) { if (p.Hace == Trota) Caminar(p, false); else Siguiente(p); dir = new V2(0, 0); vel = 0f; break; }
                    if (p.Hace == Curado) { float g = 0.55f * Mate.Sen(p.T * 1.7f + n.Id) + 0.25f * Mate.Sen(p.T * 4.1f); dir = Mate.Dir(Mate.Rumbo(dir) + g); vel *= 0.85f + 0.2f * Mate.Sen(p.T * 2.3f); }
                    dir = Esquivar(n, dir); if (p.Hace == Telefono) Charla(p, 14f, 7f, 11f); else Charla(p, 9f, 16f, 26f);
                    break;
            }
            S.MoverNpc(n, vel > 0f ? dir : new V2(0, 0), vel); Separar(n);
            if (hayDisco && p.Hace != Persigue && p.Va && (S.Tick + n.Id) % 15 == 0 && V2.Dist(n.Mov.Pos.XZ, disco) < LejosDisco - 5f) Caminar(p, false);       // no se meten a la salida de la disco: se dan vuelta
        }
        /// <summary>Sigue su ruta hacia la meta. True al llegar.</summary>
        bool Andar(Peaton p, float dt, out V2 dir)
        {
            Npc n = p.N; V2 yo = n.Mov.Pos.XZ; dir = new V2(0, 0); if (V2.Dist(yo, p.Meta) < 1.2f) return true;
            p.TRuta -= dt; if (n.IRuta >= n.Ruta.Count && p.TRuta <= 0f && rutas > 0) { rutas--; p.TRuta = 4f; n.IRuta = 0; if (!S.Mundo.Ruta(yo, p.Meta, n.Ruta, ModoRuta.Calle) && n.Ruta.Count == 0) n.Ruta.Add(p.Meta); }
            while (n.IRuta < n.Ruta.Count && V2.Dist2(yo, n.Ruta[n.IRuta]) < 0.8f) n.IRuta++;
            if (n.Ruta.Count > 0 && n.IRuta >= n.Ruta.Count) return true;
            V2 hacia = n.IRuta < n.Ruta.Count ? n.Ruta[n.IRuta] : p.Meta; dir = (hacia - yo).Normal;
            p.TAtasco += dt; if (p.TAtasco > 1.5f) { bool quieto = V2.Dist(p.Antes, yo) < 0.6f; p.Antes = yo; p.TAtasco = 0f; if (quieto) return true; }        // pegado contra algo: a otra cosa
            return false;
        }
        /// <summary>No se le tira encima a nadie: si hay alguien justo adelante, se corre para un lado.</summary>
        V2 Esquivar(Npc n, V2 dir)
        {
            V2 yo = n.Mov.Pos.XZ; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!m.EnPie || m.Fantasma) continue; V2 d = m.Pos.XZ - yo; float l2 = d.Largo2; if (l2 < 6f && l2 > 0.01f && V2.Punto(d, dir) > 0.4f * (float)Math.Sqrt(l2)) return (dir + dir.Derecha * (V2.Cruz(dir, d) > 0f ? -1.2f : 1.2f)).Normal; }
            return dir;
        }
        void Separar(Npc n)
        {
            V2 yo = n.Mov.Pos.XZ, f = new V2(0, 0); Choque c;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!m.EnPie || m.Fantasma || m.Mov.Estado == Estado.Adentro) continue; V2 d = yo - m.Mov.Pos.XZ; float r = n.Radio + m.Radio + 0.05f, l = d.Largo; if (l < r && l > 0.001f && Math.Abs(n.Mov.Pos.Y - m.Mov.Pos.Y) < 1.4f) f = f + d * ((r - l) / l); }
            for (int i = 0; i < S.Npcs.Count; i++) { Npc o = S.Npcs[i]; if (o == n || o.Borrar) continue; V2 d = yo - o.Mov.Pos.XZ; float r = n.Radio + o.Radio + 0.05f, l = d.Largo; if (l < r && l > 0.001f && Math.Abs(n.Mov.Pos.Y - o.Mov.Pos.Y) < 1.4f) f = f + d * ((r - l) / l); }
            if (f.Largo2 > 0.0001f) { n.Mov.Pos = S.Mundo.Mover(n.Mov.Pos, f.Con(0f), Reglas.Radio, Reglas.Alto, out c); n.SincPos(); }
        }
        /// <summary>Habla poco y solo con alguien cerca. El del telefono habla con el telefono.</summary>
        void Charla(Peaton p, float radio, float min, float max)
        {
            if (p.TFrase > 0f) return; p.TFrase = 3f; Npc n = p.N; bool alguien = false;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.EnPie && !m.Fantasma && V3.Dist(m.Pos, n.Pos) < radio) { alguien = true; break; } }
            if (!alguien) return; p.TFrase = az.Entre(min, max); if (p.Hace == Telefono || az.Prob(0.5f)) S.DecirUna(n, n.Ficha.Frases, 22f);
        }
        void Vapor(Npc n)
        {
            if (MasCerca(n.Mov.Pos.XZ) > 35f) return; V2 f = Mate.Dir(n.Mov.Rumbo);
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "vapor", Pos = n.Pos + new V3(f.X * 0.22f, 1.2f, f.Z * 0.22f), Para = -1, Radio = 40f });
        }
        void Asustar(Peaton p, V2 de) { Pasar(p, Susto, az.Entre(2.5f, 3.5f)); p.Meta = de; if (az.Prob(0.5f)) S.Decir(p.N, "¡Ay!", 20f); }

        // ---------- robarle ----------
        static readonly string TextoE = "Robarle " + Premio + " pesos";        // se pregunta en cada tick: sin armar texto nuevo
        static bool Robable(Peaton p) { return p.Ladron == null && !p.SeVa && p.Hace != Persigue && p.Hace != Ofendido && p.Hace != Susto && p.Hace != Roban && p.N.Mov.Estado == Estado.DePie && !p.N.Tiene("aturdido"); }
        string TextoRobo(Peaton p, Monito m)
        {
            if (m.Jugador < 0 || !Robable(p) || p.Robado.Contains(m.Id) || m.Mini != "" || m.Cargando != 0 || m.Mov.Estado != Estado.DePie || V3.Dist(m.Pos, p.N.Pos) > RadioRobo + 0.1f) return null;
            return TextoE;
        }
        /// <summary>Te esta mirando: cuesta mas. Por la espalda sale mejor.</summary>
        static bool Atento(Npc n, Monito m) { V2 d = m.Pos.XZ - n.Mov.Pos.XZ; return d.Largo2 > 0.01f && Math.Abs(Mate.DifAngulo(n.Mov.Rumbo, Mate.Rumbo(d))) < 1.05f; }
        void Robar(Peaton p, Monito m)
        {
            if (TextoRobo(p, m) == null) return; bool atento = Atento(p.N, m);
            p.Ladron = m; p.Slot = m.Jugador; p.Semilla = az.Entre(1, 1 << 30); p.Dif = MiniRobo.Dificultad(m.Curadera, m.Ficha.Suerte, atento); p.TRobo = 0f; Pasar(p, Roban, 99f); p.Mirar = p.N.Mov.Rumbo; m.Mini = MiniRobo.Tipo;
            S.Emitir(new Evento { Tipo = TipoEvento.Mini, Txt = MiniRobo.Tipo + "|" + Minis.Limpio(p.N.Ficha.Nombre) + "|" + (atento ? "1" : "0"), A = p.N.Id, N = p.Dif, B = p.Semilla, Pos = p.N.Pos, Para = m.Jugador });
        }
        void TickRobo(Peaton p, float dt)
        {
            Monito m = p.Ladron; p.TRobo += dt; if (m == null) { Siguiente(p); return; }
            if (!m.EnPie || m.Mini != MiniRobo.Tipo || m.Jugador != p.Slot || V3.Dist(m.Pos, p.N.Pos) > 2.8f) { Cerrar(p, false); Siguiente(p); return; }       // se fue o lo interrumpieron: no pasa nada
            if (p.TRobo > MiniRobo.Previa + MiniRobo.Largo + 1.5f) Fallo(p);         // se demoró tanto que se dio cuenta solo
        }
        /// <summary>mini("robo", A = milisegundos de aguja cuando apretó, N = 1 cree que le achuntó, 0 falló, -1 la soltó). La sala lo revisa con la misma cuenta.</summary>
        void Recibir(int slot, MensajeCliente x)
        {
            if (x.Tipo != "mini" || x.Txt != MiniRobo.Tipo || S.Fase != Fase.Run) return; Monito m = S.MonitoDe(slot); if (m == null) return;
            Peaton p = null; for (int i = 0; i < gente.Count; i++) if (gente[i].Ladron == m) p = gente[i]; if (p == null) return;
            if (x.N < 0f) { Cerrar(p, false); Siguiente(p); return; }
            float t = x.A / 1000f; bool bien = x.N > 0.75f && p.TRobo >= MiniRobo.MinT && t >= 0f && t + MiniRobo.Previa <= p.TRobo + 0.25f && MiniRobo.Acierta(p.Semilla, p.Dif, t);
            if (bien) Exito(p); else Fallo(p);
        }
        void Cerrar(Peaton p, bool gano)
        {
            Monito m = p.Ladron; p.Ladron = null; if (m == null) return; if (m.Mini == MiniRobo.Tipo) m.Mini = "";
            if (p.Slot >= 0) S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Txt = MiniRobo.Tipo, N = gano ? 1f : 0f, Para = p.Slot });
        }
        void Exito(Peaton p)
        {
            Monito m = p.Ladron; Cerrar(p, true); p.Robado.Add(m.Id); Pesos.Dar(S, m, Premio); S.Visual("billetes", m.Pos, 3f, m.Id); S.Sonido("plata", m.Pos, 0.45f, 14f); S.Aviso("robo_peaton", m, "bien");
            if (avisados.Add(m.Id)) S.Toast(m, Premio + " pesos. Con diez robos juntas una luca", 1);
            if (az.Prob(0.5f)) p.Despues = az.Entre(3f, 5f);        // al rato se palpa el bolsillo
            Siguiente(p);
        }
        void Fallo(Peaton p)
        {
            Monito m = p.Ladron; Cerrar(p, false); if (m == null) { Siguiente(p); return; } Npc n = p.N; p.Robado.Add(m.Id);
            S.Sonido("grito", n.Pos, 1f, 45f); S.Visual("grito", n.Pos, 4f, n.Id); S.DecirUna(n, n.Ficha.FrasesAtaque, 45f); p.TFrase = 2.5f;
            m.Poner("fichado", Fichado); S.Toast(m, "¡Te pilló! Quedaste fichado: los pacos te tienen en la mira", 2); S.Aviso("robo_peaton", m, "mal");
            Pasar(p, Persigue, Corretea); n.Objetivo = m.Id;
        }
        void Alcanzar(Peaton p, Monito o, V2 dir)
        {
            Npc n = p.N; S.Sonido("golpe", o.Pos); S.Visual("estrellas", o.Pos, 1f, o.Id); S.Danar(o, n, DanoAlcanza, "lo correteó un peatón"); if (o.EnPie) S.Flop(o, (dir * 5f).Con(2.4f), 1f, 0.2f);
            S.Decir(n, "¡Y no vuelvas!", 30f); Rendirse(p, null);
        }
        void Rendirse(Peaton p, Monito o)
        {
            Npc n = p.N; if (o != null && p.T > p.Dura) S.Decir(n, "¡Te tengo fichado!", 30f);
            Pasar(p, Ofendido, az.Entre(6f, 9f)); p.Meta = o != null ? o.Pos.XZ : n.Mov.Pos.XZ - Mate.Dir(n.Mov.Rumbo); p.SeVa = true;
        }
        /// <summary>Le pegaron un empujon: el que corretea se rinde; el resto se ofende y se va.</summary>
        void Empujado(Peaton p, Monito m)
        {
            Npc n = p.N; if (p.Hace == Roban) return;
            if (p.Hace == Persigue) { S.Aturdir(n, 1.2f); S.Decir(n, "¡Ya, ya! Me rindo", 30f); Rendirse(p, null); p.Meta = m.Pos.XZ; return; }
            if (p.Hace == Ofendido) return; S.Decir(n, "¡Oye! ¿Qué te pasa?", 25f); Pasar(p, Ofendido, az.Entre(5f, 7f)); p.Meta = m.Pos.XZ;
        }
    }
}
