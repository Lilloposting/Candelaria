using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande
{
    /// <summary>
    /// Los conos naranjos de la calle (COLA punto 3). Están parados en la obra, en los controles de pacos, en el corte de Santa Teresita, en los puentes cortados y en un par de esquinas;
    /// nunca a menos de 80 m de la disco. Son Objeto Utileria (Extra = Utileria.Cono): se sacan con E y ocupan una mano cada uno, así que con dos conos van las dos manos.
    /// En la mano: clic derecho = casco (aguanta un golpe) o megáfono si hay alguien dormido cerca (o si ya andas con casco); G = plantarlo en la calle, y si es en medio de la calle
    /// el próximo Uber con gente que pase por encima choca; R = tirárselo a alguien (eso lo hace ModuloItems). Si te ve un paco o un segurito, te persigue y te los requisa.
    /// Final especial "conos": dormir en una casa con tres encima (uno de casco y uno en cada mano).
    /// Avisos que manda: cono_robado (quien = el monito, txt = id del paco o segurito que lo vio) · choque_cono (quien = el Uber que pasó por encima de un cono plantado).
    /// Escucha: cono_requisado (quien = el monito, txt = id del que lo pilló). Eventos Efecto: "conos" (para uno: N = robados en la noche, B = cuántos lleva encima) y "casco_cono" (A = monito, N = 1 puesto, 0 se le cayó).
    /// </summary>
    public sealed class ModuloConos : Modulo
    {
        public const float LejosDisco = 80f, SueltosDesde = 200f, Separados = 70f, Asoma = 140f, RadioMegafono = 10f, VidaMegafono = 30f, EsperaMegafono = 4f, VeRobo = 18f, VePasar = 7f, EsperaReclamo = 25f, SacarSegundos = 0.5f, CascoDura = 900f;
        public const int ParaElFinal = 3, Sueltos = 3;
        public const string Item = "cono", EfectoCasco = "cono", DeLaObra = "de_la_obra";

        /// <summary>Un cono parado en el mundo. Puso: monito que lo dejó ahí (0 = la calle).</summary>
        sealed class Cono { public Objeto O; public Interactuable I; public int Puso; }
        /// <summary>Donde hay conos que todavía no se ponen: aparecen cuando alguien se acerca.</summary>
        sealed class Sitio { public readonly List<V2> P = new List<V2>(); public V2 Centro; public bool Puesto; public string De = ""; }
        sealed class Quien { public int Robados, Lleva = -1, Visto = -1; public float Megafono, Reclamo, Hud; public bool Casco; }

        readonly List<Cono> conos = new List<Cono>(); readonly List<Sitio> sitios = new List<Sitio>(); readonly Dictionary<int, Quien> quienes = new Dictionary<int, Quien>(); readonly List<V2> ruta = new List<V2>();
        Azar az = new Azar(1); V2 disco; bool hayDisco, revisados;

        /// <summary>Cuántos conos lleva encima: los de las manos más el casco.</summary>
        public static int Lleva(Monito m)
        {
            if (m == null) return 0; int n = m.Tiene(EfectoCasco) ? 1 : 0;
            for (int i = Reglas.Bolsillos; i < m.Items.Length; i++) if (m.Cantidad[i] > 0 && Cosas.Tipo(m.Items[i]) == Item) n += m.Cantidad[i]; return n;
        }
        /// <summary>Los conos parados que maneja este módulo (para pruebas y para el simulador).</summary>
        public int Parados { get { int n = 0; foreach (Cono c in conos) if (!c.O.Borrar) n++; return n; } }
        public int Robados(Monito m) { Quien q; return m != null && quienes.TryGetValue(m.Id, out q) ? q.Robados : 0; }
        /// <summary>Dónde quedan los sitios de esta noche, se hayan puesto o no.</summary>
        public IEnumerable<V2> Sitios() { foreach (Sitio s in sitios) foreach (V2 p in s.P) yield return p; }

        protected override void AlConectar()
        {
            S.AlAviso += (clave, quien, txt) => { if (clave == "cono_requisado" && S.Fase == Fase.Run) Requisar(quien as Monito, S.Buscar(Numero(txt)) as Npc); };
        }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { conos.Clear(); sitios.Clear(); quienes.Clear(); revisados = false; }
        public override void IniciarRun()
        {
            Limpiar(); az = new Azar(S.Run.Semilla ^ 0x0C0C0C);          // su propio azar: no le mueve los números a los demás módulos
            Lugar c = S.Mundo.BuscarLugar("candelaria"); hayDisco = c != null; disco = c != null ? c.Entrada : new V2(0, 0);
            MapaPueblo pueblo = FabricaSala.Pueblo(S.Mundo);
            if (pueblo != null)
            {
                foreach (PuntoMapa e in pueblo.Datos.Puntos) if (e.Tipo == "pacos" || e.Tipo == "corte") Agregar(e.Id, Marco(e.Pos, e.Rot, 3.6f, 0.4f), Marco(e.Pos, e.Rot, -3.6f, 0.4f));      // los dos de las vallas que dibuja la ciudad
                for (int i = 0; i < S.Mundo.Puentes && i < pueblo.Datos.Puentes.Count; i++)
                {
                    if (!S.Mundo.PuenteCortado(i)) continue; PuenteMapa p = pueblo.Datos.Puentes[i];
                    for (int s = -1; s <= 1; s += 2) { float z = s * (p.Largo * 0.5f + 1.4f), x = p.Ancho * 0.28f; Agregar("puente_" + p.Id, Marco(p.Pos, p.Rot, x, z), Marco(p.Pos, p.Rot, -x, z)); }
                }
            }
            foreach (Lugar l in S.Mundo.Lugares) if (l.Tipo == "obra") Obra(l);
            Repartir();
        }
        static V2 Marco(V2 p, float rumbo, float x, float z) { V2 f = Mate.Dir(rumbo); return p + f.Derecha * x + f * z; }
        /// <summary>Los tres de la obra eterna, al frente del sitio donde los dibujaba la ciudad. Si ahí no se llega, en la vereda de la entrada.</summary>
        void Obra(Lugar l)
        {
            float w = l.Tam.X, d = l.Tam.Z; V2 a = Marco(l.Pos, l.Rot, w * 0.30f, d * 0.42f), b = Marco(l.Pos, l.Rot, w * 0.38f, d * 0.38f), c = Marco(l.Pos, l.Rot, -w * 0.05f, d * 0.44f);
            if (Llega(a) && Llega(b) && Llega(c)) { Agregar(l.Id, a, b, c); return; }
            V2 f = Mate.Dir(l.RumboEntrada), q = l.Acceso.X != 0f || l.Acceso.Z != 0f ? l.Acceso : l.Entrada + f * 2f; Agregar(l.Id, q + f.Derecha * 1.6f, q, q - f.Derecha * 1.6f);
        }
        bool Llega(V2 p) { return V2.Dist(S.Mundo.Caminable(p), p) < 0.6f; }
        void Agregar(string de, params V2[] ps)
        {
            Sitio s = new Sitio { De = de }; V2 suma = new V2(0, 0);
            foreach (V2 p in ps) { V2 q = S.Mundo.Caminable(p); if (hayDisco && V2.Dist(q, disco) < LejosDisco || S.Mundo.EnRio(q.X, q.Z) || S.Mundo.SoloAuto(q.X, q.Z)) continue; s.P.Add(q); suma = suma + q; }
            if (s.P.Count == 0) return; s.Centro = suma * (1f / s.P.Count); sitios.Add(s);
        }
        /// <summary>Unos pocos sueltos por el camino del grupo a sus casas, lejos de la disco y lejos entre ellos.</summary>
        void Repartir()
        {
            if (!hayDisco) return; int puestos = 0;
            for (int k = 0; k < Sueltos * 8 && puestos < Sueltos; k++)
            {
                V2 p; CasaAmigo c = S.Monitos.Count > 0 ? S.Mundo.BuscarCasa(az.Uno(S.Monitos).Ficha.Id) : null; ruta.Clear();
                if (c != null && !c.Afuera && S.Mundo.Ruta(disco, c.Reja, ruta, ModoRuta.Calle) && ruta.Count > 1) p = EnRuta(az.Entre(0.35f, 0.9f)); else p = S.Mundo.PuntoCalle(az, disco, SueltosDesde, SueltosDesde * 2f);
                p = S.Mundo.Caminable(S.Mundo.PuntoCalle(az, p, 2f, 9f)); if (V2.Dist(p, disco) < SueltosDesde || Cerca(p, Separados) || CercaDeLugar(p, 25f)) continue;
                V2 f = Mate.Dir(az.Entre(0f, Mate.DosPI)); Agregar("suelto", p + f * 0.8f, p - f * 0.8f); puestos++;
            }
        }
        V2 EnRuta(float t)
        {
            float l = 0f; V2 p = disco; foreach (V2 q in ruta) { l += V2.Dist(p, q); p = q; } l *= t; p = disco;
            foreach (V2 q in ruta) { float d = V2.Dist(p, q); if (d >= l) return V2.Mezcla(p, q, l / Math.Max(0.01f, d)); l -= d; p = q; } return p;
        }
        bool Cerca(V2 p, float r) { foreach (Sitio s in sitios) if (V2.Dist(s.Centro, p) < r) return true; return false; }
        bool CercaDeLugar(V2 p, float r) { foreach (Lugar l in S.Mundo.Lugares) if (V2.Dist(l.Entrada, p) < r) return true; return false; }

        // ---------- en el mundo ----------
        /// <summary>Pone un cono parado. puso = monito que lo dejó (0 = es de la calle).</summary>
        public Objeto Poner(V2 p, int puso = 0, float rumbo = 0f)
        {
            Objeto o = S.CrearObjeto(TipoObjeto.Utileria, p.Con(S.Mundo.Suelo(p.X, p.Z, 2f)), -1f, puso); o.Extra = (byte)Utileria.Cono; o.Rumbo = rumbo; o.Radio = 0.35f;
            Cono c = new Cono { O = o, Puso = puso }; string robar = "Robarse el cono", sacar = "Sacar el cono";
            c.I = S.Interactua("cono", o.Pos, 1.5f, SacarSegundos, m => !o.Borrar && m.Disponible() && m.Cargando == 0 && !m.Fantasma ? c.Puso == 0 ? robar : sacar : null, m => Sacar(m, c)); c.I.Sigue = o.Id;
            conos.Add(c); return o;
        }
        void Sacar(Monito m, Cono c)
        {
            if (c.O.Borrar) return; int mano = ManoLibre(m);
            if (mano < 0) { int k = Cambiable(m, m.Casilla) ? m.Casilla : Cambiable(m, Reglas.ManoDer) ? Reglas.ManoDer : Cambiable(m, Reglas.ManoIzq) ? Reglas.ManoIzq : -1; if (k >= 0) { S.AlSuelo(m, k); mano = ManoLibre(m); } }      // deja en el suelo lo que tenía en la mano, si no es personal ni otro cono
            if (mano < 0) { S.Toast(m, Lleva(m) > 0 && !m.Tiene(EfectoCasco) ? "Manos llenas: ponte uno de casco (clic der.) o pásale algo a un amigo" : "Manos llenas: pásale algo a un amigo o bótalo con G", 2); return; }
            m.Items[mano] = Item; m.Cantidad[mano] = 1; c.O.Borrar = true; c.I.Borrar = true; conos.Remove(c);
            S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = Item, N = 1, Pos = c.O.Pos, Para = -1, Radio = 40 }); S.Sonido("golpe", c.O.Pos, 0.3f, 10f);
            Quien q = De(m); bool robo = c.Puso != m.Id; if (robo) q.Robados++; int lleva = Lleva(m);
            if (lleva >= ParaElFinal) S.Toast(m, "¡Tres conos encima! Llévalos a una casa y acuéstate ahí", 1);
            else if (q.Robados == 1 && robo) S.Toast(m, "Cono robado. Clic der.: casco o megáfono · G: plantarlo en la calle · R: tirarlo", 1);
            else if (robo) S.Toast(m, "Llevas " + lleva + " de " + ParaElFinal + " conos", 0);
            Hud(m, q); if (c.Puso == 0) Testigos(m, VeRobo, true);
        }
        static bool Cambiable(Monito m, int k) { return k >= Reglas.Bolsillos && k < m.Items.Length && !string.IsNullOrEmpty(m.Items[k]) && !Cosas.Personal(m.Items[k]) && Cosas.Tipo(m.Items[k]) != Item; }
        static int ManoLibre(Monito m) { for (int i = Reglas.Casillas - 1; i >= Reglas.Bolsillos; i--) if (string.IsNullOrEmpty(m.Items[i]) || m.Cantidad[i] <= 0) return i; return -1; }
        /// <summary>G con un cono en la mano: queda parado adelante. En medio de la calle se va al eje, donde pasan los autos.</summary>
        void Plantar(Monito m)
        {
            V2 d = Mate.Dir(m.Ent.Rumbo), p = m.Pos.XZ + d * 1.1f; float r; bool calle = S.Mundo.Tipo(p.X, p.Z) == TipoSuelo.Asfalto;
            if (calle) { V2 q = S.Mundo.PuntoAuto(p, out r); if (V2.Dist(q, p) < 4.5f && !S.Mundo.SoloAuto(q.X, q.Z)) p = q; else calle = false; }
            p = S.Mundo.Caminable(p); int k = m.Casilla; m.Cantidad[k]--; if (m.Cantidad[k] <= 0) { m.Items[k] = null; m.Cantidad[k] = 0; }
            Poner(p, m.Id, m.Ent.Rumbo); S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = Item, N = 3, Pos = p.Con(m.Pos.Y), Para = -1, Radio = 40 }); S.Sonido("golpe", m.Pos, 0.35f, 10f);
            S.Toast(m, calle ? "Cono en medio de la calle: el próximo Uber que pase choca" : "Dejaste el cono parado", calle ? 1 : 0); Hud(m, De(m));
        }

        // ---------- en la mano ----------
        public override bool UsarItem(Monito m, string item, ref bool gasta)
        {
            if (CatalogoItems.Normal(item) != Item) return false; Quien q = De(m);
            if (m.Tiene(EfectoCasco) || HayDormido(m)) { gasta = false; Megafono(m, q); return true; }
            m.Poner(EfectoCasco, CascoDura, 1f); q.Casco = true; Casco(m, true); S.Sonido("golpe", m.Pos, 0.4f, 10f); S.Toast(m, "Cono de casco: aguanta un golpe. Con otro en la mano, clic der. es megáfono", 1); gasta = true; return true;
        }
        bool HayDormido(Monito m) { foreach (Monito b in S.Monitos) if (b != m && AyudaOla2.Raja(b) && V3.Dist(b.Mov.Pos, m.Mov.Pos) < RadioMegafono) return true; return false; }
        static readonly string[] Gritos = { "¡ATENCIÓN! ¡ESTO ES UN CONO!", "¡DESPIERTEN, QUE SE VA LA MICRO!", "¡ARRIBA, QUE VIENE LA JEFA!", "¡SE CIERRA LA BARRA EN UN MINUTO!", "¡PROBANDO, PROBANDO! ¿SE ESCUCHA?" };
        static readonly string[] Despierta = { "¡Ya, ya! ¿Quién trajo un megáfono?", "¿Qué hora es? ¿Por qué un cono?", "No grites, wn, no grites" };
        /// <summary>El cono al revés es megáfono: despierta a los dormidos y noqueados de alrededor y asusta a las comunes.</summary>
        void Megafono(Monito m, Quien q)
        {
            if (q.Megafono > S.Tiempo) { S.Toast(m, "Se te secó la garganta", 2); return; } q.Megafono = S.Tiempo + EsperaMegafono;
            S.Decir(m, az.Uno(Gritos), 60f); S.Sonido("grito", m.Pos, 1f, 70f); S.Visual("grito", m.Pos, 1f, m.Id); S.Visual("onda", m.Pos, RadioMegafono); S.Aviso("ruido", m, "40"); S.Aviso("susto", m, "9");
            for (int i = S.Monitos.Count - 1; i >= 0; i--) { if (i >= S.Monitos.Count) continue; Monito b = S.Monitos[i]; if (b == m || !AyudaOla2.Raja(b) || V3.Dist(b.Mov.Pos, m.Mov.Pos) > RadioMegafono) continue; if (S.Espabilar(b, m, "megafono", VidaMegafono)) S.Decir(b, az.Uno(Despierta)); }
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            if (!revisados) { revisados = true; Revisar(); }
            if (S.Tick % 30 == 0) { Asomar(); Reclamos(); }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || m.Fantasma) continue; UnoPorMano(m);
                if (m.Apreto(Boton.Botar) && m.Casilla >= Reglas.Bolsillos && Cosas.Tipo(m.ItemActual) == Item && m.Cargando == 0 && m.Disponible()) { m.Tragar(Boton.Botar); Plantar(m); }
            }
            Cascos(); Autos();
            if (S.Tick % 15 == 0) foreach (Monito m in S.Monitos) { Quien q; if (!quienes.TryGetValue(m.Id, out q)) continue; Hud(m, q); if (q.Casco && S.Tick % 60 == 0) Casco(m, true); }      // el casco se repite: lo ve el que llega después
        }
        /// <summary>Los conos sueltos que dejó ModuloItems de botín se paran, lejos de la disco: así todos los conos del pueblo son iguales.</summary>
        void Revisar()
        {
            for (int i = 0; i < S.Objetos.Count; i++)
            {
                Objeto o = S.Objetos[i]; if (o.Borrar || o.Tipo != TipoObjeto.Item || o.Item != Item || o.Dueno != 0 || hayDisco && V2.Dist(o.Pos.XZ, disco) < LejosDisco) continue;
                o.Borrar = true; Poner(S.Mundo.Caminable(o.Pos.XZ), 0, az.Entre(0f, Mate.DosPI));
            }
        }
        /// <summary>Los sitios aparecen cuando alguien anda cerca (así no hay nada que dibujar ni mandar mientras están lejos).</summary>
        void Asomar()
        {
            foreach (Sitio s in sitios)
            {
                if (s.Puesto) continue; bool hay = false; foreach (Monito m in S.Monitos) if (!m.Llego && m.Vivo && !m.Fantasma && V2.Dist(m.Pos.XZ, s.Centro) < Asoma) { hay = true; break; } if (!hay) continue;
                s.Puesto = true; foreach (V2 p in s.P) Poner(p, 0, az.Entre(0f, Mate.DosPI));
            }
        }
        /// <summary>Un cono por mano: si algo los juntó en la misma, el que sobra va a la otra mano o al suelo.</summary>
        void UnoPorMano(Monito m)
        {
            for (int i = Reglas.Bolsillos; i < m.Items.Length; i++)
            {
                if (m.Cantidad[i] <= 1 || Cosas.Tipo(m.Items[i]) != Item) continue; int sobra = m.Cantidad[i] - 1; m.Cantidad[i] = 1;
                for (; sobra > 0; sobra--) { int k = ManoLibre(m); if (k >= 0) { m.Items[k] = Item; m.Cantidad[k] = 1; } else { Objeto o = S.CrearObjeto(TipoObjeto.Item, S.Mundo.Caminable(m.Pos.XZ + Mate.Dir(m.Mov.Rumbo).Derecha * 0.9f).Con(m.Pos.Y + 0.1f), 180f, m.Id, Item); o.Radio = 0.4f; S.Toast(m, "Un cono por mano", 0); } }
            }
        }
        /// <summary>Al que se le cae el casco (le pegaron) le queda el cono botado al lado.</summary>
        void Cascos()
        {
            foreach (Monito m in S.Monitos)
            {
                Quien q; if (!quienes.TryGetValue(m.Id, out q) || !q.Casco || m.Tiene(EfectoCasco)) continue; q.Casco = false; Casco(m, false); if (m.Llego || m.Fantasma) continue;
                V2 p = S.Mundo.Caminable(m.Pos.XZ + Mate.Dir(az.Entre(0f, Mate.DosPI)) * 1.4f); Objeto o = S.CrearObjeto(TipoObjeto.Item, p.Con(S.Mundo.Suelo(p.X, p.Z, m.Pos.Y + 1f) + 0.1f), 180f, m.Id, Item); o.Radio = 0.4f; S.Sonido("golpe", m.Pos, 0.5f, 15f);
            }
        }
        void Casco(Monito m, bool puesto) { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "casco_cono", A = m.Id, N = puesto ? 1f : 0f, Pos = m.Pos, Para = -1, Radio = Reglas.RangoRelevante }); }
        /// <summary>El auto que pasa por encima se lleva el cono. Si es un Uber con gente y el cono lo plantó alguien, choca.</summary>
        void Autos()
        {
            for (int k = 0; k < S.Autos.Count; k++)
            {
                Auto a = S.Autos[k]; if (a.Borrar || a.Rapidez < 2.5f) continue; V2 d = Mate.Dir(a.Rumbo);
                for (int i = conos.Count - 1; i >= 0; i--)
                {
                    Cono c = conos[i]; if (c.O.Borrar) continue; V2 v = c.O.Pos.XZ - a.Pos.XZ; float f = V2.Punto(v, d), l = V2.Punto(v, d.Derecha); if (f < -0.5f || f > 3.2f || Math.Abs(l) > 1.4f || Math.Abs(c.O.Pos.Y - a.Pos.Y) > 1.5f) continue;
                    V2 p = S.Mundo.Caminable(c.O.Pos.XZ + d * 3f + d.Derecha * (l >= 0f ? 2.4f : -2.4f)); c.O.Pos = p.Con(S.Mundo.Suelo(p.X, p.Z, c.O.Pos.Y + 1f)); S.Sonido("golpe", a.Pos, 0.8f, 30f); S.Visual("polvo", c.O.Pos, 1f);
                    if (a.Tipo != TipoAuto.Uber || a.Extra != 2 || c.Puso == 0 || !ConGente(a)) continue; int puso = c.Puso; c.Puso = 0; S.Aviso("choque_cono", a, "");
                    Monito q = S.Buscar(puso) as Monito; if (q != null && !q.Fantasma) S.Toast(q, a.Extra == 3 ? "¡Tu cono hizo chocar el Uber!" : "Tu cono salió volando", 1); break;
                }
            }
        }
        static bool ConGente(Auto a) { for (int i = 0; i < a.Asientos.Length; i++) if (a.Asientos[i] != 0) return true; return false; }

        // ---------- pacos y seguritos ----------
        static bool Autoridad(Npc n) { return n.Ficha.Id == "pacos" || n.Ficha.Id == "segurito"; }
        /// <summary>El paco o segurito que lo tiene a la vista, o null.</summary>
        Npc Testigo(Monito m, float radio)
        {
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (n.Borrar || n.Vida <= 0f || !Autoridad(n) || n.Tiene("encantada") || n.Tiene("aturdido")) continue; V2 v = m.Pos.XZ - n.Pos.XZ; float d = v.Largo; if (d > radio) continue;
                if (d > 5f && Math.Abs(Mate.DifAngulo(n.Mov.Rumbo, Mate.Rumbo(v))) > 1.75f) continue; if (S.Mundo.Ve(n.Pos + new V3(0, 1.5f, 0), m.Pos + new V3(0, 1.2f, 0))) return n;
            }
            return null;
        }
        void Testigos(Monito m, float radio, bool robando)
        {
            if (m.Tiene(DeLaObra)) { if (robando && Testigo(m, radio) != null) S.Toast(m, "Con el chaleco nadie pregunta nada", 1); return; }
            Npc n = Testigo(m, radio); if (n == null) return; De(m).Reclamo = S.Tiempo + EsperaReclamo; S.Aviso("cono_robado", m, n.Id.ToString(CultureInfo.InvariantCulture));
            S.Toast(m, robando ? n.Ficha.Nombre + " te vio. ¡Corre!" : "¿Y ese cono? " + n.Ficha.Nombre + " te pilló", 2);
        }
        /// <summary>Pasar con conos al lado de un paco o un segurito también cuenta.</summary>
        void Reclamos()
        {
            foreach (Monito m in S.Monitos) { if (!m.EnPie || m.Fantasma || m.Mov.Estado == Estado.Adentro || m.Mov.Estado == Estado.EnAuto || Lleva(m) == 0 || De(m).Reclamo > S.Tiempo) continue; Testigos(m, VePasar, false); }
        }
        /// <summary>Lo pillaron: le quitan todos los conos y quedan parados al lado del que lo pilló.</summary>
        void Requisar(Monito m, Npc n)
        {
            if (m == null) return; int k = 0; V2 de = n != null ? n.Pos.XZ : m.Pos.XZ; float rumbo = n != null ? n.Mov.Rumbo : m.Mov.Rumbo;
            for (int i = Reglas.Bolsillos; i < m.Items.Length; i++) if (Cosas.Tipo(m.Items[i]) == Item) { k += Math.Max(1, m.Cantidad[i]); m.Items[i] = null; m.Cantidad[i] = 0; }
            Quien q = De(m); if (m.Tiene(EfectoCasco)) { m.Sacar(EfectoCasco); k++; } if (q.Casco) { q.Casco = false; Casco(m, false); } if (k == 0) return;
            S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = Item, N = 0, Pos = m.Pos, Para = -1, Radio = 40 }); V2 f = Mate.Dir(rumbo);
            for (int i = 0; i < k; i++) Poner(S.Mundo.Caminable(de + f * 1.4f + f.Derecha * (1.2f + i * 0.9f)), 0, rumbo);
            S.Toast(m, k == 1 ? "Te requisaron el cono" : "Te requisaron los " + k + " conos", 2); Hud(m, q);
        }

        // ---------- interfaz ----------
        Quien De(Monito m) { Quien q; if (!quienes.TryGetValue(m.Id, out q)) quienes[m.Id] = q = new Quien(); return q; }
        /// <summary>El contador del HUD: se manda al cambiar y cada medio segundo mientras haya algo que mostrar.</summary>
        void Hud(Monito m, Quien q)
        {
            if (m.Jugador < 0) return; int lleva = Lleva(m); bool igual = lleva == q.Lleva && q.Robados == q.Visto; if (igual && (lleva == 0 && q.Robados == 0 || S.Tiempo < q.Hud)) return;
            q.Lleva = lleva; q.Visto = q.Robados; q.Hud = S.Tiempo + 3f; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "conos", A = m.Id, B = lleva, N = q.Robados, Para = m.Jugador });
        }
        static int Numero(string t) { int v; return int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : 0; }
    }
}
