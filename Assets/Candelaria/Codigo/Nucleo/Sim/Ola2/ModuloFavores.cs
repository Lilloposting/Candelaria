using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Los personajes del camino piden cosas y, si se las das, te dan algo mejor. Cada noche 5 a 7 tienen un antojo (tabla Favores), con una cadena corta entre ellos.
    /// Nadie obliga: si los ignoras, siguen ahí. Se cumple con E y la cosa en la mano. A los que persiguen, además, se les pasa la rabia por toda la noche (hasta que les pegues).
    /// El globo es el evento Efecto "antojo:clave" (A = npc, N = segundos, 0 = ya no quiere, B = avance 0..100), que se repite mientras haya un jugador cerca. Al cumplir: Efecto "favor:npc|premios" (A = monito), aviso "favor" (txt = npc) y una parada.
    /// </summary>
    public sealed partial class ModuloFavores : Modulo
    {
        public const int CupoMin = 3, CupoMax = 4, ConLucasMax = 1, MiosMax = 2;
        public const float Primero = 60f, EntreVer = 70f, EntreMin = 100f, EntreMax = 150f, Ve = 40f, Oye = 7f, Alcance = 2.6f, Lado = 4.5f, SeVe = 65f, Repite = 2.5f, Lejos = 110f, ChanceVer = 0.4f, BateriaPide = 12f, EscoltaDura = 60f, PaseDura = 180f, AtajoMetros = 110f;

        internal sealed class Antojo
        {
            public Favor F; public Antojo Sigue; public bool Abierto, Hecho, Dicho, Aviso, Mio, EnCadena; public Npc N, Destino; public Interactuable Dar, Preguntar, Entrega; public Monito Hace, Lleva; public float T, TEmite, TDice, TSolo, TPlazo; public Objeto Prenda; public V3 Punto;
        }
        sealed class Escolta { public Npc N; public Monito M; public float Queda, TGolpe; }
        struct Cuidado { public Monito M; public float T; }

        readonly List<Antojo> noche = new List<Antojo>(); readonly List<Escolta> escoltas = new List<Escolta>(); readonly List<Cuidado> porDespertar = new List<Cuidado>(); readonly HashSet<string> amigas = new HashSet<string>(), hoyNo = new HashSet<string>(); readonly HashSet<int> angeles = new HashSet<int>(); readonly List<Favor> libres = new List<Favor>(); readonly List<V2> por = new List<V2>();
        int cupo, conLucas; float tPoner, tNuevo;

        /// <summary>Cuántos piden algo esta noche y cuántos ya quedaron contentos.</summary>
        public int Cupo { get { return cupo; } }
        public int Hechos { get { int n = 0; for (int i = 0; i < noche.Count; i++) if (noche[i].Hecho) n++; return n; } }
        public int Vistos { get { int n = 0; for (int i = 0; i < noche.Count; i++) if (noche[i].Abierto) n++; return n; } }
        /// <summary>Lo que quiere ese personaje ahora, o null.</summary>
        public Favor Quiere(Npc n) { for (int i = 0; i < noche.Count; i++) if (noche[i].N == n && noche[i].Abierto && !noche[i].Hecho) return noche[i].F; return null; }
        public bool Amiga(string npc) { return amigas.Contains(npc); }
        public bool ConAngel(Monito m) { return angeles.Contains(m.Id); }

        protected override void AlConectar() { S.AlAviso += AlAviso; S.AlGolpear += AlGolpear; }
        public override void IniciarRun()
        {
            Limpiar(); cupo = S.Azar.Entre(CupoMin, CupoMax + 1); tPoner = S.Tiempo + Primero + S.Azar.Entre(0f, 10f); tNuevo = S.Tiempo + 50f;
            List<Favor[]> cs = new List<Favor[]>(); foreach (Favor[] c in Favores.Cadenas) if (Array.TrueForAll(c, f => S.Fichas.Npc(f.Npc) != null)) cs.Add(c);
            if (cs.Count > 0) { Antojo antes = null; foreach (Favor f in S.Azar.Uno(cs)) { Antojo a = new Antojo { F = f, EnCadena = true, Abierto = antes == null }; if (antes != null) antes.Sigue = a; noche.Add(a); antes = a; if (f.Da.Contains("lucas:")) conLucas = 1; } }
            foreach (Favor f in Favores.Todos) if (S.Fichas.Npc(f.Npc) != null && !EsDeEsta(f.Npc)) libres.Add(f); S.Azar.Barajar(libres);
        }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { noche.Clear(); escoltas.Clear(); porDespertar.Clear(); amigas.Clear(); hoyNo.Clear(); angeles.Clear(); libres.Clear(); cupo = conLucas = 0; tPoner = 1e9f; tNuevo = 4f; }
        bool EsDeEsta(string npc) { for (int i = 0; i < noche.Count; i++) if (noche[i].F.Npc == npc) return true; return false; }

        // ---------- quién pide ----------
        static bool Jugando(Monito m) { return m.Jugador >= 0 && AyudaOla2.Afuera(m); }
        Monito JugadorCerca(V3 p, float radio) { Monito r = null; float md = radio; for (int i = 0; i < S.Monitos.Count; i++) if (Jugando(S.Monitos[i])) { float d = V3.Dist(S.Monitos[i].Pos, p); if (d < md) { md = d; r = S.Monitos[i]; } } return r; }
        /// <summary>Sirve quien puso el director. Los de un encuentro o un lance están en lo suyo; El Regador y la Tía Pocha son de esta misma casa.</summary>
        static bool Puede(Npc n) { return !n.Borrar && n.Vida > 0f && n.Caduca < 0f && (n.Dueno == 0 || n.Mente is Regador || n.Ficha.Id == "tia_pocha"); }
        void Buscar()
        {
            for (int i = 0; i < noche.Count; i++)
            {
                Antojo a = noche[i]; if (!a.Abierto || a.Hecho || a.N != null) continue; Npc n = null; float md = Ve; for (int k = 0; k < S.Npcs.Count; k++) { Npc x = S.Npcs[k]; if (x.Ficha.Id != a.F.Npc || !Puede(x)) continue; Monito j = JugadorCerca(x.Pos, md); if (j != null) { md = V3.Dist(j.Pos, x.Pos); n = x; } } if (n != null) Atar(a, n);
            }
            if (noche.Count >= cupo || S.Tiempo < tNuevo) return;          // de a uno: si no, los del centro se acaban en el primer minuto
            for (int k = 0; k < S.Npcs.Count; k++)
            {
                Npc n = S.Npcs[k]; if (!Puede(n) || hoyNo.Contains(n.Ficha.Id) || EsDeEsta(n.Ficha.Id) || JugadorCerca(n.Pos, Ve) == null) continue; Favor f = Libre(n.Ficha.Id); if (f == null || !S.Azar.Prob(n.Mente is Regador ? 0.35f : ChanceVer) || f.Da.Contains("lucas:") && conLucas >= ConLucasMax) { hoyNo.Add(n.Ficha.Id); continue; } Atar(Nuevo(f), n); return;
            }
        }
        Favor Libre(string npc) { for (int i = 0; i < libres.Count; i++) if (libres[i].Npc == npc) return libres[i]; return null; }
        Antojo Nuevo(Favor f) { Antojo a = new Antojo { F = f, Abierto = true }; noche.Add(a); tNuevo = S.Tiempo + EntreVer; libres.Remove(f); if (f.Da.Contains("lucas:")) conLucas++; tPoner = Math.Max(tPoner, S.Tiempo + EntreMin * 0.6f); return a; }
        /// <summary>Para pruebas y para otro módulo: que ese personaje quiera lo suyo desde ya.</summary>
        public bool Forzar(Npc n)
        { foreach (Antojo a in noche) if (a.F.Npc == n.Ficha.Id) { if (a.Hecho || a.N != null) return false; a.Abierto = true; Atar(a, n); return true; } foreach (Favor f in Favores.Todos) if (f.Npc == n.Ficha.Id) { Atar(Nuevo(f), n); return true; } return false; }
        /// <summary>Hace rato que nadie pide nada: aparece uno más adelante en el camino de un jugador.</summary>
        void Poner()
        {
            tPoner = S.Tiempo + S.Azar.Entre(EntreMin, EntreMax); int mios = 0; foreach (Antojo x in noche) if (x.Mio && x.N != null && !x.Hecho) mios++; if (mios >= MiosMax) return;
            Monito m = null; int n = 0; foreach (Monito x in S.Monitos) if (Jugando(x) && S.Azar.Prob(1f / ++n)) m = x; if (m == null) return; Antojo a = null; foreach (Antojo x in noche) if (x.Abierto && !x.Hecho && x.N == null) { a = x; break; }
            V2 p; if (a != null) { if (Sitio(m, 32f, 60f, true, out p)) Nacer(a, p); return; }
            if (noche.Count >= cupo) return; foreach (Favor f in libres) { if (!f.Suelto || f.Da.Contains("lucas:") && conLucas >= ConLucasMax || Anda(f.Npc)) continue; if (Sitio(m, 32f, 60f, true, out p)) Nacer(Nuevo(f), p); return; }
        }
        bool Anda(string npc) { for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Ficha.Id == npc && !S.Npcs[i].Borrar) return true; return false; }
        /// <summary>Un punto de la calle a esos metros: por el camino a su casa o para cualquier lado.</summary>
        bool Sitio(Monito m, float min, float max, bool adelante, out V2 p)
        {
            V2 yo = m.Pos.XZ; CasaAmigo c = S.Mundo.BuscarCasa(m.Ficha.Id); bool ruta = adelante && c != null && !c.Afuera && S.Mundo.Ruta(yo, c.Reja, por, ModoRuta.Calle) && por.Count > 0; p = yo;
            for (int i = 0; i < 8; i++) { p = S.Mundo.Caminable(ruta && i < 4 ? S.Mundo.PuntoCalle(S.Azar, AyudaOla2.EnRuta(S, yo, por, S.Azar.Entre(min, max)), 1f, 7f) : S.Mundo.PuntoCalle(S.Azar, yo, min, max)); float d = V2.Dist(p, yo); if (d > min * 0.6f && d < max * 1.5f && !S.Mundo.SoloAuto(p.X, p.Z) && !S.Mundo.EnRio(p.X, p.Z) && S.Mundo.Ruta(yo, p, tmp, ModoRuta.Libre)) return true; }
            return false;
        }
        static readonly List<V2> tmp = new List<V2>();
        void Nacer(Antojo a, V2 p) { Npc n = S.CrearNpc(a.F.Npc, p, S.Azar.Entre(0f, Mate.DosPI)); if (n == null) return; n.Mente = a; n.Dueno = -1; n.Hostil = false; a.Mio = true; a.TSolo = 0f; Atar(a, n); }

        // ---------- el antojo ----------
        void Atar(Antojo a, Npc n)
        {
            a.N = n; a.TEmite = 0f; a.Hace = null; string id = n.Ficha.Id;
            a.Dar = S.Interactua("favor", n.Pos, Alcance, a.F.Como == ComoFavor.Gesto ? a.F.Cuanto : a.F.Como == ComoFavor.Encargo ? 0.6f : 0f, m => Texto(a, m), m => Apretar(a, m)); a.Dar.Sigue = n.Id; a.Dar.Prioridad = 2;
            a.Preguntar = S.Interactua("favor_que", n.Pos, Alcance, 0f, m => !a.Hecho && a.Hace == null && a.Lleva == null && AyudaOla2.Libre(m) && !S.NoAtiende(m, a.N) ? "¿Qué necesita?" : null, m => Pedir(a, m)); a.Preguntar.Sigue = n.Id; a.Preguntar.Prioridad = -1;
            if (id == "vieja_en_bata" && a.Prenda == null) { V2 p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, n.Mov.Pos.XZ, 14f, 32f)); a.Prenda = S.CrearObjeto(TipoObjeto.Item, AyudaOla2.Suelo(S, p) + new V3(0, 0.1f, 0), -1f, 0, "chancla"); a.Prenda.Marcar(Marca.Brillo, true); }
        }
        void Desatar(Antojo a) { if (a.Dar != null) a.Dar.Borrar = a.Preguntar.Borrar = true; a.Dar = a.Preguntar = null; a.N = null; a.Hace = null; }
        /// <summary>En qué mano lleva algo que sirve; si está en un bolsillo, −2 menos el bolsillo; −1 si no tiene.</summary>
        static int Mano(Antojo a, Monito m)
        {
            if (m.Casilla >= Reglas.Bolsillos && m.Cantidad[m.Casilla] > 0 && a.F.Sirve(m.Items[m.Casilla])) return m.Casilla; for (int i = m.Items.Length - 1; i >= 0; i--) if (m.Cantidad[i] > 0 && a.F.Sirve(m.Items[i])) return i >= Reglas.Bolsillos ? i : -2 - i; return -1;
        }
        string Texto(Antojo a, Monito m)
        {
            if (a.Hecho || a.Hace != null || a.Lleva != null || !AyudaOla2.Libre(m)) return null; if (S.NoAtiende(m, a.N)) return m.Jugador >= 0 ? NoTePesca : null; string quien = AQuien(a.N.Ficha.Nombre);
            switch (a.F.Como)
            {
                case ComoFavor.Cosa: { int k = Mano(a, m); if (k == -1) return null; string c = m.Items[k >= 0 ? k : -2 - k]; return (k >= 0 ? "Darle " + TextosFavores.Cosa(c) + " " + quien : "Sacar del bolsillo " + TextosFavores.Cosa(c)); }
                case ComoFavor.Lucas: return m.Plata >= (int)a.F.Cuanto ? "Pasarle " + TextosFavores.Lucas((int)a.F.Cuanto) + " " + quien : null;
                case ComoFavor.Gesto: if ((a.F.Pide == "hora" || a.F.Pide == "foto") && !AyudaOla2.ConCelular(m, 2f) || a.F.Pide == "bateria" && !AyudaOla2.ConCelular(m, BateriaPide + 3f)) return null; return a.F.Tecla;
                case ComoFavor.Encargo: return a.F.Tecla;
                default: return a.F.Tecla;
            }
        }
        /// <summary>Lo vio wajear (ModuloWaja): ya no le pide nada ni le recibe.</summary>
        const string NoTePesca = "No te pesca: te vio wajear";
        static string AQuien(string n) { return n.StartsWith("El ", StringComparison.Ordinal) ? "al " + n.Substring(3) : n.StartsWith("La ", StringComparison.Ordinal) ? "a la " + n.Substring(3) : n.StartsWith("Los ", StringComparison.Ordinal) ? "a los " + n.Substring(4) : "a " + n; }
        void Apretar(Antojo a, Monito m)
        {
            if (a.Hecho || a.Hace != null || a.Lleva != null) return; if (S.NoAtiende(m, a.N)) { S.Toast(m, NoTePesca, 2); return; } if (!a.Dicho) Pedir(a, m);
            switch (a.F.Como)
            {
                case ComoFavor.Cosa:
                {
                    int k = Mano(a, m); if (k == -1) return; if (k < 0) { S.Sacar(m, -2 - k); return; } string c = m.Items[k]; m.Cantidad[k]--; if (m.Cantidad[k] <= 0) { m.Items[k] = null; m.Cantidad[k] = 0; } S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = c, N = 0, Pos = m.Pos, Para = -1, Radio = 40 }); Cumplir(a, m); break;
                }
                case ComoFavor.Lucas: if (S.Pagar(m, (int)a.F.Cuanto)) Cumplir(a, m); break;
                case ComoFavor.Gesto: Gesto(a, m); Cumplir(a, m); break;
                case ComoFavor.Rato: a.Hace = m; a.T = 0f; a.N.Objetivo = 0; S.Toast(m, a.F.Pide == "escucha" ? "Quédate al lado hasta que termine" : "Quédate ahí: " + (int)a.F.Cuanto + " s", 0); break;
                case ComoFavor.Encargo: Encargar(a, m); break;
            }
        }
        void Gesto(Antojo a, Monito m)
        {
            switch (a.F.Pide)
            {
                case "hora": { int min = (int)(S.Run.Hora * 60f); S.Decir(m, "Son las " + min / 60 % 24 + ":" + (min % 60).ToString("00")); break; }
                case "foto": m.Bateria = Math.Max(0f, m.Bateria - 1f); S.Visual("luz", a.N.Pos + new V3(0, 1.4f, 0), 3f); S.Sonido("aguja", m.Pos, 0.6f, 15f); break;
                case "bateria": m.Bateria = Math.Max(0f, m.Bateria - BateriaPide); S.Sonido("celular", a.N.Pos, 0.6f, 12f); break;
                case "dicho": S.Decir(m, a.F.Npc == "el_monje" ? "Tu viejo es choro. Muy, pero muy choro" : "¿Eres un completo? Porque te falta alguien que se haga cargo"); break;
                case "gracias": S.Decir(m, "Gracias"); break;
            }
        }
        /// <summary>Dice lo que quiere. En una cadena cuenta quién lo tiene, y ese otro queda esperando.</summary>
        void Pedir(Antojo a, Monito m)
        {
            S.Decir(a.N, a.F.Frase); a.TDice = 14f; bool nuevo = !a.Dicho; a.Dicho = true; if (nuevo) S.Sonido("mensaje", a.N.Pos, 0.5f, 14f); string extra = "";
            if (a.Prenda != null && !a.Prenda.Borrar) extra = ". Hay una botada " + AyudaOla2.Hacia(m.Pos, a.Prenda.Pos);
            if (a.Sigue != null && !a.Sigue.Hecho) { Antojo b = a.Sigue; if (!b.Abierto) { b.Abierto = true; Traer(b, m); } string n = b.F.Npc; FichaNpc f = S.Fichas.Npc(n); extra = ". " + f.Nombre + " tiene" + (b.N != null ? ", " + AyudaOla2.Hacia(m.Pos, b.N.Pos) : ""); }
            S.Toast(m, a.N.Ficha.Nombre + " quiere " + TextosFavores.Quiere(a.F) + extra, 0);
        }
        /// <summary>El que sigue en la cadena: el que ya esté cerca; si no hay, aparece uno.</summary>
        void Traer(Antojo b, Monito m)
        { Npc n = null; float md = 120f; for (int i = 0; i < S.Npcs.Count; i++) { Npc x = S.Npcs[i]; if (x.Ficha.Id == b.F.Npc && Puede(x) && V3.Dist(x.Pos, m.Pos) < md) { md = V3.Dist(x.Pos, m.Pos); n = x; } } V2 p; if (n != null) Atar(b, n); else if (Sitio(m, 40f, 75f, false, out p)) Nacer(b, p); }

        // ---------- cumplir ----------
        void Cumplir(Antojo a, Monito m)
        {
            Npc n = a.N; a.Hecho = true; S.Decir(n, a.F.Gracias); Mostrar(a, 0f); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "favor:" + a.F.Npc + "|" + a.F.Da, A = m.Id, B = n.Id, N = 1f, Pos = n.Pos, Para = -1, Radio = SeVe }); S.Visual("corazones", n.Pos + new V3(0, 1.8f, 0), 1.5f, n.Id); S.Sonido("victoria", m.Pos, 0.5f, 18f);
            if (n.Ficha.Hostil) { amigas.Add(n.Ficha.Id); Calmar(n); } bool llevo = false; foreach (string d in a.F.Da.Split('+')) llevo |= Premiar(d, m, n);
            if (n.Ficha.Hostil) S.Toast(m, n.Ficha.Nombre + " te deja tranquilo toda la noche. No le pegues", 1); S.Parada(m, "favor_" + a.F.Npc); S.Aviso("favor", m, a.F.Npc);
            bool mio = a.Mio; Desatar(a); if (mio && !llevo) { n.Mente = a; n.Caduca = 25f; mirones.Add(n); } if (mio && noche.Count < cupo) tPoner = Math.Min(tPoner, S.Tiempo + EntreMin);
        }
        readonly List<Npc> mirones = new List<Npc>();
        /// <summary>Entrega un premio. True si el personaje se va con el que ayudó.</summary>
        bool Premiar(string d, Monito m, Npc n)
        {
            int i = d.IndexOf(':'); string que = i < 0 ? d : d.Substring(0, i), x = i < 0 ? "" : d.Substring(i + 1); float v; if (!AyudaOla2.Numero(x, out v)) v = 0f;
            switch (que)
            {
                case "item":
                {
                    int k = x.IndexOf('*'), c = 1; if (k > 0) { int.TryParse(x.Substring(k + 1), out c); x = x.Substring(0, k); } ItemInfo o = CatalogoItems.Buscar(x); if (o != null && o.Usos > c) c = o.Usos;
                    if (!S.Dar(m, x, c)) { Objeto s = S.CrearObjeto(TipoObjeto.Item, AyudaOla2.Suelo(S, m.Pos.XZ + Mate.Dir(m.Rumbo) * 0.8f, m.Pos.Y + 1f) + new V3(0, 0.1f, 0), 120f, m.Id, x); s.Cantidad = c; s.Marcar(Marca.Brillo, true); } break;
                }
                case "lucas": if (!S.DarPlata(m, (int)v)) { Objeto s = S.CrearObjeto(TipoObjeto.Item, m.Pos + new V3(0.6f, 0.1f, 0), 180f, 0, Cosas.Lucas); s.Cantidad = (int)v; s.Marcar(Marca.Brillo, true); } break;
                case "vida": S.Curar(m, v); break;
                case "sueno": S.Despabilar(m, v); m.Quieto = 0f; break;
                case "poder": m.Recarga = 0f; S.Visual("luz", m.Pos + new V3(0, 1f, 0), 1.5f, m.Id); break;
                case "pila": m.Mov.Pila = Reglas.PilaMax; m.Poner("pila_infinita", 8f); break;
                case "pacos": m.Poner("pase", PaseDura); break;
                case "cura": S.Aviso("curar_peste", m); break;
                case "angel": angeles.Add(m.Id); break;
                case "dato": Dato(m); break;
                case "atajo": Adelantar(m); break;
                case "escolta": Acompanar(m, n); return true;
            }
            return false;
        }
        /// <summary>Le sopla dónde hay lucas botadas; si no queda ninguna cerca, dice dónde se le cayeron a él.</summary>
        void Dato(Monito m)
        {
            Objeto o = null; float md = 150f; for (int i = 0; i < S.Objetos.Count; i++) { Objeto x = S.Objetos[i]; if (x.Borrar || x.Tipo != TipoObjeto.Item || x.Item != Cosas.Lucas || x.Es(Marca.Brillo)) continue; float d = V3.Dist(x.Pos, m.Pos); if (d < md && d > 6f) { md = d; o = x; } }
            if (o == null) { V2 p; if (!Sitio(m, 18f, 42f, true, out p)) return; o = S.CrearObjeto(TipoObjeto.Item, AyudaOla2.Suelo(S, p) + new V3(0, 0.1f, 0), 240f, 0, Cosas.Lucas); o.Cantidad = 2; }
            o.Marcar(Marca.Brillo, true); S.Toast(m, "Dato: hay lucas botadas " + AyudaOla2.Hacia(m.Pos, o.Pos), 1); if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = PuntoDato, B = 1, Pos = o.Pos, Txt = "Lucas botadas", N = 60f, Para = m.Jugador });
        }
        /// <summary>Marcas solo para uno: entre los slots y los amigos de la máquina.</summary>
        public const int PuntoDato = 80, PuntoEncargo = 81;
        /// <summary>Lo deja 110 m más cerca de su casa, siempre donde se pueda andar a pie.</summary>
        void Adelantar(Monito m)
        {
            CasaAmigo c = S.Mundo.BuscarCasa(m.Ficha.Id); V2 yo = m.Pos.XZ, p = yo; if (c == null || c.Afuera || !S.Mundo.Ruta(yo, c.Reja, por, ModoRuta.Calle) || por.Count == 0) { if (!Sitio(m, 70f, AtajoMetros, false, out p)) return; }
            else { float largo = 0f; V2 a = yo; foreach (V2 q in por) { largo += V2.Dist(a, q); a = q; } for (float l = Math.Min(AtajoMetros, largo - 15f); l > 15f; l -= 15f) { p = S.Mundo.Caminable(AyudaOla2.EnRuta(S, yo, por, l)); if (!S.Mundo.SoloAuto(p.X, p.Z) && !S.Mundo.EnRio(p.X, p.Z)) break; p = yo; } } if (V2.Dist(p, yo) < 5f) return;
            S.Visual("teleport", m.Pos, 2f); S.Sonido("motor", m.Pos); S.Mandar(m, p); m.Mov.Estado = Estado.DePie; m.SinDano = Math.Max(m.SinDano, 3f); S.Visual("humo", m.Pos, 2f); S.Toast(m, "Te dejó " + (int)V2.Dist(p, yo) + " m más adelante", 1);
        }

        // ---------- lo que demora ----------
        void Rato(Antojo a, float dt)
        {
            Monito m = a.Hace; Npc n = a.N; string mal = !m.EnPie || m.CargadoPor != 0 || m.Mov.Estado == Estado.EnAuto || m.Mov.Estado == Estado.Adentro ? "" : V3.Dist(m.Pos, n.Pos) > Lado ? a.F.Pide == "silla" ? "¡Oiga, la silla!" : a.F.Pide == "baston" ? "¡Mi bastón, mocoso!" : "¡Si no he terminado!" : a.F.Npc == "funado_cobs" && m.Linterna ? "¿ME ESTÁS GRABANDO?" : null;
            if (mal != null) { a.Hace = null; if (mal != "") S.Decir(n, mal); S.Toast(m, "Se quedó a medias. Puedes partir de nuevo", 2); Mostrar(a, Repite + 1f); return; }
            a.T += dt; n.Poner("quieto", 0.2f); if (n.Hostil) { n.Poner("encantada", 0.3f); n.Objetivo = 0; } if (a.F.Pide != "escucha") m.Poner("lento", 0.2f, 0.7f); m.Quieto = 0f; if (S.Tick % 15 == 0) Mostrar(a, Repite + 1f);
            if (a.F.Pide == "escucha" && S.Tick % 80 == 0) S.DecirUna(n, n.Ficha.Frases); if (a.T >= a.F.Cuanto) Cumplir(a, m);
        }
        void Encargar(Antojo a, Monito m)
        {
            string cosa = "encargo:" + a.F.Npc; V2 p; if (!Sitio(m, 42f, 80f, false, out p)) { S.Toast(m, "Anda a saber dónde está. Pregunta después", 2); return; } if (!S.Dar(m, cosa)) { S.Toast(m, "Necesitas una mano libre", 2); return; }
            Npc d = null; foreach (string f in Reciben) if (d == null && f != a.F.Npc && S.Fichas.Npc(f) != null && !Anda(f)) d = S.CrearNpc(f, p); if (d == null) { d = S.CrearNpc(a.F.Npc, p); } d.Mente = a; d.Dueno = -1; d.Hostil = false; a.Destino = d; a.Lleva = m; a.TPlazo = a.F.Cuanto; a.Punto = d.Pos; Mostrar(a, 0f);
            a.Entrega = S.Interactua("encargo", d.Pos, Alcance, 0f, x => a.Destino != null && x.CasillaDe(cosa) >= 0 && AyudaOla2.Libre(x) ? "Entregarle el encargo" : null, x => { if (a.Destino == null || !S.Quitar(x, cosa)) return; S.Decir(a.Destino, "¿Para mí? Qué amable"); Entregado(a, x); }); a.Entrega.Sigue = d.Id; a.Entrega.Prioridad = 3;
            S.Decir(a.N, a.F.Npc == "la_cobra" ? "Está con intereses, dile" : "Es la que tiene cara de fiesta. Corre"); S.Toast(m, "Llévaselo " + AQuien(d.Ficha.Nombre) + ", " + AyudaOla2.Hacia(m.Pos, d.Pos) + ". Tienes " + (int)a.F.Cuanto + " s", 0); Marcar(a, 1);
        }
        static readonly string[] Reciben = { "don_comedia", "velero", "acomodador", "el_pegote", "heladero", "micrero" };
        /// <summary>El punto del encargo, para todos: si a uno se le cae, otro lo puede terminar.</summary>
        void Marcar(Antojo a, int puesto) { S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = PuntoEncargo, B = puesto, Pos = a.Punto, Txt = puesto == 1 ? "Entregar el encargo" : "", N = puesto == 1 ? a.F.Cuanto : 0f, Para = -1 }); }
        void Entregado(Antojo a, Monito m)
        { Marcar(a, 0); Npc d = a.Destino; if (a.N == null) a.N = d; else { d.Mente = a; d.Caduca = 20f; mirones.Add(d); } a.Destino = null; a.Entrega.Borrar = true; a.Lleva = null; Cumplir(a, m); }
        void Encargo(Antojo a, float dt)
        {
            a.TPlazo -= dt; if (a.Destino.Borrar) a.TPlazo = 0f; else S.MoverNpc(a.Destino, new V2(0, 0), 0f); if (a.TPlazo > 0f) return; string cosa = "encargo:" + a.F.Npc;
            foreach (Monito m in S.Monitos) if (m.CasillaDe(cosa) >= 0) S.Quitar(m, cosa); foreach (Objeto o in S.Objetos) if (o.Item == cosa) o.Borrar = true; if (a.Lleva != null) S.Toast(a.Lleva, "Se cansó de esperar el encargo", 2); Marcar(a, 0); a.Destino.Caduca = 6f; mirones.Add(a.Destino); a.Destino = null; a.Entrega.Borrar = true; a.Lleva = null; a.Hecho = true; Npc n = a.N; bool mio = a.Mio; Desatar(a); if (mio && n != null) { n.Caduca = 20f; mirones.Add(n); }
        }

        // ---------- amigos y paz ----------
        static void Calmar(Npc n) { n.Poner("encantada", 1.2f); n.Objetivo = 0; n.Marcar(Marca.Persiguiendo, false); }
        void AlGolpear(Monito m, Cuerpo c) { Npc n = c as Npc; if (n == null || !amigas.Remove(n.Ficha.Id)) return; n.Sacar("encantada"); S.Decir(n, "¿Y así me pagas?"); S.Toast(m, "Se acabó la paz con " + n.Ficha.Nombre, 2); }
        public override float AlDanar(Cuerpo victima, Entidad quien, float dano, string causa)
        { Npc n = victima as Npc; if (n != null) return n.Mente is Antojo || n.Mente is Escolta ? 0f : dano; Npc q = quien as Npc; return q != null && amigas.Contains(q.Ficha.Id) ? 0f : dano; }
        void Acompanar(Monito m, Npc n)
        {
            if (!(n.Mente is Antojo)) { Npc c = S.CrearNpc(n.Ficha.Id, n.Mov.Pos.XZ, n.Mov.Rumbo); if (c == null) return; n.Borrar = true; n = c; } Escolta e = new Escolta { N = n, M = m, Queda = EscoltaDura }; n.Mente = e; n.Dueno = -1; n.Hostil = false; n.Caduca = EscoltaDura + 6f; escoltas.Add(e);
        }
        /// <summary>Va al lado y bota a la que se acerque, una cada 6 s.</summary>
        void Escoltar(Escolta e, float dt)
        {
            Npc n = e.N; e.Queda -= dt; if (e.TGolpe > 0f) e.TGolpe -= dt; V2 a = e.M.Mov.Pos.XZ - Mate.Dir(e.M.Mov.Rumbo).Derecha * 1.6f, d = a - n.Mov.Pos.XZ; float l = d.Largo; if (l > 45f) S.Mandar(n, a); else S.MoverNpc(n, l > 0.6f ? d.Normal : new V2(0, 0), l > 0.6f ? Math.Min(7.2f, 1.5f + l * 1.6f) : 0f);
            if (e.TGolpe > 0f || S.Tick % 5 != 0) return; Npc mala = null; float md = 6f; for (int i = 0; i < S.Npcs.Count; i++) { Npc x = S.Npcs[i]; if (x.Borrar || !x.Hostil || x.Vida <= 0f || amigas.Contains(x.Ficha.Id) || x.Tiene("aturdido")) continue; float q = V3.Dist(x.Pos, e.M.Pos); if (q < md) { md = q; mala = x; } } if (mala == null) return;
            e.TGolpe = 6f; if (mala.Ficha.Clase == "jefa") S.Aturdir(mala, 0.6f); else S.Flop(mala, (AyudaOla2.Desde(e.M.Pos, mala.Pos) * 5f).Con(2.6f), 1.5f); S.Sonido(n.Ficha.Id == "quiltro" ? "perro" : "golpe", n.Pos); S.Decir(n, n.Ficha.Id == "quiltro" ? "¡GUAU!" : "¡A este no me lo toca nadie!");
        }
        void AlAviso(string clave, Entidad quien, string txt) { if (clave != "durmio" || S.Fase != Fase.Run) return; Monito m = quien as Monito; if (m != null && angeles.Contains(m.Id)) porDespertar.Add(new Cuidado { M = m, T = 3f }); }

        // ---------- cada tick ----------
        /// <summary>El globo con lo que quiere. seg = 0: ya no.</summary>
        void Mostrar(Antojo a, float seg) { if (a.N != null) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "antojo:" + a.F.Clave, A = a.N.Id, B = a.Hace != null ? Mate.Limitar((int)(100f * a.T / a.F.Cuanto), 0, 100) : 0, N = seg, Pos = a.N.Pos, Para = -1, Radio = SeVe }); }
        public override void Tick(float dt)
        {
            if (S.Tick % 15 == 0) Buscar(); if (S.Tiempo >= tPoner) Poner();
            for (int i = noche.Count - 1; i >= 0; i--)
            {
                Antojo a = noche[i]; if (a.Hecho || !a.Abierto) continue; if (a.Destino != null) { Encargo(a, dt); if (a.Hecho) continue; } if (a.N == null) continue; if (a.N.Borrar || S.Buscar(a.N.Id) != a.N || a.N.Vida <= 0f) { a.Mio = false; Desatar(a); continue; }
                if (a.Mio) { S.MoverNpc(a.N, new V2(0, 0), 0f); if (Olvidado(a, dt)) { if (!a.EnCadena) { noche.RemoveAt(i); libres.Add(a.F); if (a.F.Da.Contains("lucas:")) conLucas--; } continue; } }
                if (a.Hace != null) { Rato(a, dt); continue; } if (a.TDice > 0f) a.TDice -= dt; a.TEmite -= dt; if (a.TEmite > 0f || a.Lleva != null) continue; a.TEmite = Repite; if (JugadorCerca(a.N.Pos, SeVe) == null) continue; Mostrar(a, Repite + 1.5f); Monito m = JugadorCerca(a.N.Pos, 14f); if (m == null) continue;
                if (a.Mio) a.N.Mov.Rumbo = Mate.Rumbo(m.Pos.XZ - a.N.Mov.Pos.XZ); if (V3.Dist(m.Pos, a.N.Pos) < Oye && a.TDice <= 0f) { if (!a.Dicho) Pedir(a, m); else { S.Decir(a.N, a.F.Frase); a.TDice = 22f; } } else if (!a.Aviso) Soplar(a, m);
            }
            for (int i = mirones.Count - 1; i >= 0; i--) { if (mirones[i].Borrar || S.Buscar(mirones[i].Id) != mirones[i]) mirones.RemoveAt(i); else S.MoverNpc(mirones[i], new V2(0, 0), 0f); }
            for (int i = escoltas.Count - 1; i >= 0; i--) { Escolta e = escoltas[i]; if (e.N.Borrar || S.Buscar(e.N.Id) != e.N || e.Queda <= 0f || !e.M.EnPie) { if (!e.N.Borrar) { S.Decir(e.N, e.N.Ficha.Id == "quiltro" ? "Guau (traducción: hasta aquí llego)" : "Ya, hasta aquí no más, perro"); e.N.Caduca = 6f; mirones.Add(e.N); } escoltas.RemoveAt(i); } else Escoltar(e, dt); }
            for (int i = porDespertar.Count - 1; i >= 0; i--) { Cuidado c = porDespertar[i]; c.T -= dt; if (c.T > 0f) { porDespertar[i] = c; continue; } porDespertar.RemoveAt(i); if (!AyudaOla2.Cabecea(c.M) || !angeles.Remove(c.M.Id)) continue; S.Despertar(c.M, null); c.M.Quieto = 0f; S.Aviso("espabilo", c.M, "favor"); S.Toast(c.M, "Alguien te movió el hombro: te debían una", 1); S.Decir(c.M, "¿Quién fue?"); }
            if (amigas.Count > 0 && S.Tick % 20 == 0) for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Hostil && amigas.Contains(S.Npcs[i].Ficha.Id)) Calmar(S.Npcs[i]);
        }
        /// <summary>Uno de los amigos de la máquina se da cuenta y lo dice.</summary>
        void Soplar(Antojo a, Monito m) { Monito q = S.MonitoCerca(a.N.Pos, 14f, x => !AyudaOla2.EsJugador(x) && x.Mini == ""); if (q == null || V3.Dist(q.Pos, m.Pos) > 18f) return; a.Aviso = true; S.Decir(q, "Ese quiere " + TextosFavores.Quiere(a.F)); }
        /// <summary>Lo puso este módulo y ya nadie anda cerca: se va, y otro toma su lugar.</summary>
        bool Olvidado(Antojo a, float dt)
        {
            if (S.Tick % 15 != 0) return false; bool gente = a.Lleva != null; for (int i = 0; i < S.Monitos.Count && !gente; i++) gente = Jugando(S.Monitos[i]) && V3.Dist(S.Monitos[i].Pos, a.N.Pos) < Lejos; a.TSolo = gente ? 0f : a.TSolo + dt * 15f; if (a.TSolo < 15f) return false; a.N.Borrar = true; a.Mio = false; Desatar(a); return true;
        }
    }

    /// <summary>Cómo se dicen las cosas en los favores.</summary>
    public static class TextosFavores
    {
        static readonly string[,] Nombres =
        {
            { "cafe", "un café" }, { "hielo", "hielo" }, { "papas", "algo salado" }, { "agua", "agua" }, { "cargador", "un cargador" }, { "donuts", "donuts" }, { "pano", "un paño" }, { "petardo", "fuego" }, { "helado", "algo dulce" }, { "completo", "algo de comer" }, { "chela", "una chela" }, { "chancla", "su chancla" },
            { "firma", "una firma" }, { "musica", "silencio" }, { "dicho", "que le digas algo" }, { "escucha", "que lo escuchen" }, { "hora", "saber la hora" }, { "silla", "que le cuiden la silla" }, { "bateria", "batería" }, { "gracias", "que le den las gracias" }, { "pintura", "una mano de pintura" }, { "foto", "una foto" }, { "encargo", "que le lleven algo" }, { "baston", "que le sujeten el bastón" }
        };
        static readonly string[,] LaCosa =
        {
            { "cafe", "el café" }, { "hielo", "el hielo" }, { "papas", "las papas" }, { "agua", "el agua" }, { "bebida", "la bebida" }, { "cargador", "el cargador" }, { "cables", "los cables" }, { "donuts", "las donuts" }, { "pano", "el paño" }, { "petardo", "el petardo" }, { "velas", "las velas" }, { "helado", "el helado" }, { "completo", "el completo" }, { "hamburguesa", "la hamburguesa" }, { "pan_con_queso", "el pan con queso" }, { "empanada", "la empanada" },
            { "chela", "la chela" }, { "six_pack", "el six pack" }, { "chancla", "la chancla" }, { "chocolate_dubai", "el chocolate de Dubái" }, { "torta", "la torta" }, { "trencito", "el trencito" }, { "parlante", "el parlante" }, { "piscola", "la piscola" }, { "monster", "el monster" }, { "suero", "el suero" }, { "cono", "el cono" }, { "linterna_buena", "la linterna" }
        };
        static string De(string[,] t, string k, string si) { for (int i = 0; i < t.GetLength(0); i++) if (t[i, 0] == k) return t[i, 1]; return si; }
        /// <summary>"un café", "una firma", "2 lucas".</summary>
        public static string Quiere(Favor f) { return f.Como == ComoFavor.Lucas ? Lucas((int)f.Cuanto) : Clave(f.Clave); }
        /// <summary>Lo mismo a partir de la clave del evento "antojo:clave".</summary>
        public static string Clave(string clave) { return clave == Cosas.Lucas ? "unas lucas" : De(Nombres, clave, clave.Replace('_', ' ')); }
        /// <summary>"el café".</summary>
        public static string Cosa(string item) { string t = Cosas.Tipo(item); return De(LaCosa, t, t.Replace('_', ' ')); }
        public static string Lucas(int n) { return n == 1 ? "1 luca" : n + " lucas"; }
        /// <summary>Lista corta de lo que te dieron, para el aviso.</summary>
        public static string Premios(string da)
        {
            string r = ""; foreach (string d in da.Split('+'))
            {
                int i = d.IndexOf(':'); string q = i < 0 ? d : d.Substring(0, i), x = i < 0 ? "" : d.Substring(i + 1), t; int k = x.IndexOf('*');
                switch (q) { case "item": t = (k > 0 ? x.Substring(k + 1) + "× " + Cosa(x.Substring(0, k)).Split(new[] { ' ' }, 2)[1] : Cosa(x)); break; case "lucas": t = "+" + x + (x == "1" ? " luca" : " lucas"); break; case "vida": t = "+" + x + " de vida"; break; case "sueno": t = "menos sueño"; break; case "poder": t = "poder cargado"; break; case "pila": t = "pila llena"; break; case "pacos": t = "los pacos no te paran"; break; case "cura": t = "sin pestes"; break; case "angel": t = "alguien te despierta si te duermes"; break; case "escolta": t = "te acompaña un rato"; break; case "atajo": t = "un aventón"; break; default: continue; }
                r += (r == "" ? "" : ", ") + t;
            }
            return r == "" ? "un dato" : r;
        }
    }
}
