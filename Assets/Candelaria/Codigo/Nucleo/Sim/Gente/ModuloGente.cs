using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande
{
    /// <summary>Cosas que pasan una vez por persona o por run.</summary>
    public enum Hecho { Ex = 1, Promotora, Dj, Tarot, Cobra, After, Vaso, Acomodador, CuartoRey, Ovacion, Velaton }

    /// <summary>
    /// Toda la gente del pueblo que no es del grupo. Cualquier Npc que aparezca en la sala sin Mente ni Dueno recibe aqui su conducta segun la ficha.
    /// Este modulo reparte el ruido, las rutas, la separacion entre cuerpos, los proyectiles y los poderes robados o cambiados.
    /// </summary>
    public sealed class ModuloGente : Modulo
    {
        public const int RutasPorTick = 1;
        /// <summary>Cuanto se ve esta noche (niebla y corte de luz lo bajan) y cuanto duele (segun cuantos juegan).</summary>
        public float Luz = 1f, Dureza = 1f;
        public int RutasPedidas { get; private set; }

        struct Zona { public V2 P; public float R; }
        sealed class Vuelo { public Objeto O; public V2 Dir, De; public float Vel, Alcance, Dano; public int Dueno, Golpeado; public bool DeVuelta, EnSuelo; }
        struct Robo { public int Monito, Npc; public float Queda, Previa; }
        struct Prestamo { public Monito M; public FichaJugable Original; public float Queda; public int Grupo; }
        struct Embajada { public int Monito, Flyers; public float Queda; }

        readonly List<Conducta> gente = new List<Conducta>(); readonly List<Zona> zonas = new List<Zona>(); readonly List<Vuelo> vuelos = new List<Vuelo>();
        readonly List<Robo> robos = new List<Robo>(); readonly List<Prestamo> prestamos = new List<Prestamo>(); readonly List<Embajada> embajadas = new List<Embajada>();
        int rutas, grupo;
        internal int Seguidores;                                    // contador de la influencer: uno solo para toda la run
        readonly HashSet<int> hechos = new HashSet<int>();
        /// <summary>Anota algo que pasa una sola vez por persona (o por run, con id 0). True si es la primera.</summary>
        internal bool Anotar(Hecho h, int id) { return hechos.Add((int)h << 16 | id); }
        internal bool Paso(Hecho h, int id) { return hechos.Contains((int)h << 16 | id); }

        protected override void AlConectar()
        {
            S.AlGolpear += (m, c) => { Npc n = c as Npc; Conducta x = n != null ? n.Mente as Conducta : null; if (x != null) x.AlGolpe(m); Ruido(m.Pos.XZ, 10f, m); Flyer(m, c); };
            S.AlVencer += (n, q) => { Conducta c = n.Mente as Conducta; if (c != null) c.AlVencer(q); else n.Borrar = true; };
            S.AlAviso += AlAviso;
        }
        public override void IniciarRun()
        {
            Limpiar(); Seguidores = 23;
            Luz = (((S.Run.Mods & Modificador.Niebla) != 0) ? 0.65f : 1f) * (((S.Run.Mods & Modificador.CorteDeLuz) != 0) ? 0.85f : 1f);
            int j = S.Jugadores;
            Dureza = j <= 1 ? 1.1f : j == 2 ? 1.25f : j <= 4 ? 1.45f : 1.6f;
        }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { gente.Clear(); zonas.Clear(); vuelos.Clear(); robos.Clear(); prestamos.Clear(); embajadas.Clear(); hechos.Clear(); RutasPedidas = 0; }

        /// <summary>La conducta de cada ficha. Una enemiga nueva sin caso propio usa la comun; el resto se queda en su puesto.</summary>
        static Conducta Crear(FichaNpc f)
        {
            switch (f.Id)
            {
                case "hartmann": return new ConductaHartmann();
                case "rena": return new ConductaRena();
                case "vieja_en_bata": return new ConductaVieja();
                case "viejo_120": return new ConductaViejo();
                case "ninja_pudahuel": return new ConductaNinja();
                case "funado_cobs": case "del_cobs": return new ConductaRugby();
                case "la_ex": return new ConductaEx();
                case "influencer": return new ConductaInfluencer();
                case "promotora": return new ConductaPromotora();
                case "dj": return new ConductaDj();
                case "bruja_tarot": return new ConductaBruja();
                case "la_cobra": return new ConductaCobra();
                case "la_del_after": return new ConductaAfter();
                case "pacos": return new ConductaPaco();
                case "segurito": return new ConductaSegurito();
                case "guardia_candelaria": return new ConductaGuardia();
                case "quiltro": return new ConductaQuiltro();
                case "choma_hackeado": return new ConductaChoma();
                case "don_comedia": return new ConductaComedia();
                case "el_monje": return new ConductaMonje();
                case "meta_ai": return new ConductaMeta();
                case "lomo_de_toro": return new ConductaLomo();
                case "acomodador": return new ConductaAcomodador();
                case "velero": return new ConductaVelero();
                case "heladero": return new ConductaHeladero();
                case "tia_completo": return new ConductaTia();
                case "micrero": return new ConductaMicrero();
                case "bartender": return new ConductaBartender();
            }
            return f.Hostil ? new ConductaEnemiga() : (Conducta)new ConductaFija();
        }

        // ---------- tick ----------
        public override void Tick(float dt)
        {
            rutas = RutasPorTick;
            for (int i = gente.Count - 1; i >= 0; i--) { Npc n = gente[i].N; if (n.Borrar || S.Buscar(n.Id) != n) { gente[i].AlSalir(); gente.RemoveAt(i); } }
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (n.Borrar || n.Mente != null || n.Dueno != 0) continue;
                Conducta c = Crear(n.Ficha); gente.Add(c); c.Nacer(n, this, S);
            }
            if (S.Tick % 10 == 0) MedirZonas();
            Pasos();
            // el que parte cambia cada tick: asi las rutas se reparten parejo
            for (int k = 0, i = gente.Count > 0 ? S.Tick % gente.Count : 0; k < gente.Count; k++) { if (!gente[i].N.Borrar) gente[i].Vivir(); if (++i == gente.Count) i = 0; }
            Separar();
            for (int i = 0; i < gente.Count; i++) Mover(gente[i]);
            for (int i = vuelos.Count - 1; i >= 0; i--) Volar(vuelos[i], i);
            Poderes(dt);
        }
        public override void Despues(float dt)
        {
            // lo que suena fuerte se escucha, venga de donde venga
            for (int i = 0; i < S.Eventos.Count; i++)
            {
                Evento e = S.Eventos[i]; if (e.Tipo != TipoEvento.Sonido) continue;
                switch (e.Txt)
                {
                    case "petardo": Ruido(e.Pos.XZ, 38f, null); Susto(e.Pos.XZ, 13f, 4f); break;
                    case "bocina": Ruido(e.Pos.XZ, 28f, null); Susto(e.Pos.XZ, 10f, 3f); break;
                    case "grito": Ruido(e.Pos.XZ, 22f, null); break;
                    case "vidrio": Ruido(e.Pos.XZ, 22f, null); break;
                }
            }
        }
        void Mover(Conducta c)
        {
            Npc n = c.N; if (n.Borrar) return; V2 d = c.Dir; float v = c.Vel;
            if (c.Comun && v > 0f) d = Rodear(n, d);
            S.MoverNpc(n, v > 0f ? d : new V2(0, 0), v);
            if ((S.Tick + n.Id) % 30 == 0 && n.Mov.Pos.Y < -1.5f && S.Mundo.EnRio(n.Mov.Pos.X, n.Mov.Pos.Z)) { S.Sonido("agua", n.Pos); S.Mandar(n, n.Casa); }
        }

        // ---------- ruido y susto ----------
        void AlAviso(string clave, Entidad quien, string txt)
        {
            if (S.Fase != Fase.Run) return;
            switch (clave)
            {
                case "ruido": if (quien != null) Ruido(quien.Pos.XZ, Numero(txt, 20f), quien); break;
                case "susto": if (quien != null) Susto(quien.Pos.XZ, Numero(txt, 10f), 3.5f); break;
                case "poder": { Monito m = quien as Monito; if (m == null) break; if (txt != "stealth_puke" && txt != "contacto") Ruido(m.Pos.XZ, 24f, m); for (int i = 0; i < gente.Count; i++) gente[i].AlPoder(m); break; }
                case "cono_robado": { Monito m = quien as Monito; int id; if (m == null || !int.TryParse(txt, NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) break; for (int i = 0; i < gente.Count; i++) if (gente[i].N.Id == id) { gente[i].AlCono(m); break; } break; }
                case "prueba_lista": for (int i = 0; i < gente.Count; i++) { ConductaPaco p = gente[i] as ConductaPaco; if (p != null) p.Contestada(quien as Monito, txt); } break;
                case "compro": { Monito m = quien as Monito; if (m != null) for (int i = 0; i < gente.Count; i++) if (V2.Dist(gente[i].N.Mov.Pos.XZ, m.Pos.XZ) < 5f) gente[i].AlComprar(m, txt); break; }
                case "abriendo_reja": if (quien != null) Ruido(quien.Pos.XZ, 16f, quien); break;
                case "fallo_reja": if (quien != null) { Ruido(quien.Pos.XZ, 32f, quien); for (int i = 0; i < gente.Count; i++) { ConductaJefa j = gente[i] as ConductaJefa; if (j != null) j.Enfurecer(quien.Pos.XZ); } } break;
            }
        }
        static float Numero(string t, float def) { float v; return !string.IsNullOrEmpty(t) && float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : def; }
        /// <summary>Lo escuchan todas las que esten a menos de radio. fuerza = radio - distancia.</summary>
        public void Ruido(V2 p, float radio, Entidad quien)
        { for (int i = 0; i < gente.Count; i++) { Conducta c = gente[i]; if (c.N == quien) continue; float d = V2.Dist(c.N.Mov.Pos.XZ, p); if (d < radio && !c.N.Tiene("aturdido")) c.AlOir(p, radio - d, quien); } }
        public void Susto(V2 p, float radio, float segundos)
        { for (int i = 0; i < gente.Count; i++) { Conducta c = gente[i]; if (c.Comun && !c.Mueble && V2.Dist(c.N.Mov.Pos.XZ, p) < radio) { c.MiedoA = p; c.N.Poner("susto", segundos); } } }
        /// <summary>Pasos: correr se escucha a 15 m, caminar a 5, agachado nada.</summary>
        void Pasos()
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                if ((S.Tick + i * 4) % 15 != 0) continue; Monito m = S.Monitos[i]; if (!m.EnPie || !m.Mov.EnSuelo || m.Es(Marca.Agachado)) continue;
                float v = m.Mov.Vel.XZ.Largo; if (v > 4.6f) Ruido(m.Pos.XZ, 15f, m); else if (v > 1.5f) Ruido(m.Pos.XZ, 5f, m);
            }
        }

        // ---------- ayudas para las conductas ----------
        internal bool PedirRuta() { if (rutas <= 0) return false; rutas--; RutasPedidas++; return true; }
        internal Monito MasCerca(V2 p, float radio)
        { Monito r = null; float md = radio * radio; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!Conducta.Blanco(m)) continue; float d = V2.Dist2(m.Pos.XZ, p); if (d < md) { md = d; r = m; } } return r; }
        internal bool HayJugadores() { for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Jugador >= 0 && S.Monitos[i].Vivo) return true; return false; }
        internal int Cuantos(V2 p, float radio) { int n = 0; for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].EnPie && V2.Dist2(S.Monitos[i].Pos.XZ, p) < radio * radio) n++; return n; }
        internal Npc HostilCerca(V2 p, float radio, Npc menos = null)
        { Npc r = null; float md = radio * radio; for (int i = 0; i < gente.Count; i++) { Npc n = gente[i].N; if (!n.Hostil || n == menos || n.Borrar) continue; float d = V2.Dist2(n.Mov.Pos.XZ, p); if (d < md) { md = d; r = n; } } return r; }
        /// <summary>Cuantas otras lo estan atacando ahora: no se le tiran todas encima a la vez.</summary>
        internal int Encima(int monito, int menos)
        { int n = 0; for (int i = 0; i < gente.Count; i++) { Npc x = gente[i].N; if (x.Id != menos && x.Objetivo == monito && x.Es(Marca.Persiguiendo)) n++; } return n; }
        internal int Pegandole(int monito, int menos)
        { int n = 0; for (int i = 0; i < gente.Count; i++) { Npc x = gente[i].N; if (x.Id != menos && x.Objetivo == monito && (x.Extra == 1 || x.Extra == 2)) n++; } return n; }
        /// <summary>Algun amigo vivo tiene ese punto a la vista (35 grados del centro de su mirada).</summary>
        internal bool LaMiran(V3 p, float rango, float semi = 0.61f)
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || m.Mov.Estado == Estado.Adentro) continue; V2 d = p.XZ - m.Pos.XZ; if (d.Largo2 > rango * rango) continue;
                float r = m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo; if (d.Largo2 > 0.04f && Math.Abs(Mate.DifAngulo(r, Mate.Rumbo(d))) > semi) continue;
                if (S.Mundo.Ve(m.Pos + new V3(0, 1.5f, 0), p + new V3(0, 1.2f, 0))) return true;
            }
            return false;
        }
        /// <summary>Le cuenta a todas las hostiles cercanas donde esta alguien.</summary>
        internal void Sapear(Monito m, float radio) { for (int i = 0; i < gente.Count; i++) { Conducta c = gente[i]; if (c.N.Hostil) { float d = V2.Dist(c.N.Mov.Pos.XZ, m.Pos.XZ); if (d < radio) c.AlOir(m.Pos.XZ, radio - d, m); } } }
        internal T Otra<T>(Conducta yo, float radio) where T : Conducta { for (int i = 0; i < gente.Count; i++) { T t = gente[i] as T; if (t != null && t != yo && V2.Dist(t.N.Mov.Pos.XZ, yo.N.Mov.Pos.XZ) < radio) return t; } return null; }
        internal T Primera<T>() where T : Conducta { for (int i = 0; i < gente.Count; i++) { T t = gente[i] as T; if (t != null) return t; } return null; }

        // ---------- zonas donde no entra gente comun ----------
        void MedirZonas()
        {
            zonas.Clear();
            for (int i = 0; i < S.Objetos.Count; i++) if (S.Objetos[i].Tipo == TipoObjeto.Vela && !S.Objetos[i].Borrar) zonas.Add(new Zona { P = S.Objetos[i].Pos.XZ, R = Math.Max(4f, S.Objetos[i].Radio) });
            for (int i = 0; i < gente.Count; i++) if (gente[i].ZonaSegura > 0f) zonas.Add(new Zona { P = gente[i].N.Casa, R = gente[i].ZonaSegura });
        }
        public bool EnZona(V2 p) { for (int i = 0; i < zonas.Count; i++) if (V2.Dist2(p, zonas[i].P) < zonas[i].R * zonas[i].R) return true; return false; }
        V2 Rodear(Npc n, V2 d)
        {
            if (!n.Hostil) return d; V2 p = n.Mov.Pos.XZ;
            for (int i = 0; i < zonas.Count; i++)
            {
                V2 a = p - zonas[i].P; float l = a.Largo, r = zonas[i].R; if (l > r + 0.8f) continue; V2 f = l > 0.05f ? a * (1f / l) : new V2(1, 0);
                if (l < r) return f; float hacia = V2.Punto(d, f); if (hacia < 0f) { V2 lado = d - f * hacia; d = lado.Largo2 > 0.02f ? lado.Normal : f.Derecha; }
            }
            return d;
        }

        // ---------- separacion ----------
        void Separar()
        {
            for (int i = 0; i < gente.Count; i++)
            {
                Conducta a = gente[i]; if (a.N.Borrar) continue; V2 pa = a.N.Mov.Pos.XZ;
                for (int j = i + 1; j < gente.Count; j++)
                {
                    Conducta b = gente[j]; if (b.N.Borrar) continue; V2 d = pa - b.N.Mov.Pos.XZ; float r = a.N.Radio + b.N.Radio + 0.12f; if (d.Largo2 > r * r || Math.Abs(a.N.Mov.Pos.Y - b.N.Mov.Pos.Y) > 1.6f) continue;
                    if (Estorbarse(a, b)) continue;
                    float l = d.Largo; V2 f = l > 0.02f ? d * (1f / l) : Mate.Dir(a.N.Id); float k = (r - l) * 0.5f, t = a.Peso + b.Peso;
                    Correr(a, f * (k * 2f * b.Peso / t)); Correr(b, f * (-k * 2f * a.Peso / t)); pa = a.N.Mov.Pos.XZ;
                }
                if (a.Mueble) continue;
                for (int j = 0; j < S.Monitos.Count; j++)
                {
                    Monito m = S.Monitos[j]; if (!m.EnPie || m.Mov.Estado == Estado.Adentro) continue; V2 d = pa - m.Mov.Pos.XZ; float r = a.N.Radio + 0.34f; if (d.Largo2 > r * r || Math.Abs(a.N.Mov.Pos.Y - m.Mov.Pos.Y) > 1.4f) continue;
                    float l = d.Largo; Correr(a, (l > 0.02f ? d * (1f / l) : Mate.Dir(a.N.Id)) * ((r - l) * 0.6f));
                }
            }
        }
        void Correr(Conducta c, V2 d) { if (c.Mueble || c.N.Mov.Estado == Estado.Sentado) return; Choque x; c.N.Mov.Pos = S.Mundo.Mover(c.N.Mov.Pos, d.Con(0f), Reglas.Radio, Reglas.Alto, out x); }
        /// <summary>Dos que corren y se topan se hacen zancadilla. La pesada bota a la liviana.</summary>
        bool Estorbarse(Conducta a, Conducta b)
        {
            if (!a.N.Hostil || !b.N.Hostil || a.SinChoque > 0f || b.SinChoque > 0f || a.Mueble || b.Mueble || a.N.Mov.Estado == Estado.Flop || b.N.Mov.Estado == Estado.Flop) return false;
            V2 va = a.N.Mov.Vel.XZ, vb = b.N.Mov.Vel.XZ; if (Math.Max(va.Largo2, vb.Largo2) < 12f) return false;
            a.SinChoque = b.SinChoque = 5f; if (a.Peso == b.Peso && !S.Azar.Prob(0.45f)) return false;
            V2 f = (b.N.Mov.Pos.XZ - a.N.Mov.Pos.XZ).Normal; if (a.Peso <= b.Peso) S.Flop(a.N, (f * -3.5f).Con(2.6f), 1.2f); if (b.Peso <= a.Peso) S.Flop(b.N, (f * 3.5f).Con(2.6f), 1.2f);
            S.Sonido("golpe", a.N.Pos); S.Visual("estrellas", a.N.Pos, 1f, a.N.Id); S.Decir(a.Peso <= b.Peso ? a.N : b.N, "¡Oye, fíjate!"); return true;
        }

        // ---------- proyectiles (chanclas) ----------
        /// <summary>Tira una chancla: va, pega, y vuelve a su duena pegando otra vez.</summary>
        internal void Lanzar(Cuerpo quien, V2 dir, float vel, float alcance, float dano)
        {
            V2 p = quien.Mov.Pos.XZ + dir * 0.6f; Objeto o = S.CrearObjeto(TipoObjeto.Proyectil, p.Con(quien.Mov.Pos.Y + 1.25f), 9f, quien.Id, "chancla"); o.Rumbo = Mate.Rumbo(dir);
            Vuelo v = new Vuelo { O = o, Dir = dir, De = p, Vel = vel, Alcance = alcance, Dano = dano, Dueno = quien.Id }; vuelos.Add(v); S.Sonido("chancleta", o.Pos);
            Interactuable i = S.Interactua("chancla", o.Pos, 1.7f, 0f, m => m.Id != v.Dueno && !o.Borrar ? v.EnSuelo ? "Recoger la chancla" : "¡Atrápala!" : null, m =>
            { if (o.Borrar || !S.Dar(m, "chancla")) return; o.Borrar = true; S.Toast(m, "¡Atrapaste la chancla! Tírala, que vuelve", 1); Perdida(v); });
            i.Sigue = o.Id; i.Prioridad = 2;
        }
        void Perdida(Vuelo v) { Npc n = S.Buscar(v.Dueno) as Npc; ConductaVieja c = n != null ? n.Mente as ConductaVieja : null; if (c != null) c.SinChancla(); }
        void Volar(Vuelo v, int i)
        {
            Objeto o = v.O; if (o.Borrar || o.Queda >= 0f && o.Queda < Reglas.Dt * 1.5f) { if (!o.Borrar) Perdida(v); o.Borrar = true; vuelos.RemoveAt(i); return; }
            Cuerpo dueno = S.Buscar(v.Dueno) as Cuerpo; o.Rumbo = Mate.Angulo(o.Rumbo + 18f * Reglas.Dt);
            if (v.EnSuelo) { if (o.Queda > 4.6f) return; v.EnSuelo = false; v.DeVuelta = true; o.Extra = 0; }     // en el suelo un rato y vuelve sola
            if (v.DeVuelta)
            {
                if (dueno == null) { o.Borrar = true; return; } V2 h = dueno.Mov.Pos.XZ - o.Pos.XZ; if (h.Largo < 1f) { o.Borrar = true; Atajo(dueno); vuelos.RemoveAt(i); return; }
                v.Dir = h.Normal;
            }
            else if (V2.Dist(v.De, o.Pos.XZ) > v.Alcance) { v.DeVuelta = true; v.Golpeado = 0; }
            V3 sig = o.Pos + (v.Dir * (v.Vel * Reglas.Dt)).Con(0f);
            if (!v.DeVuelta && !S.Mundo.Ve(o.Pos, sig)) { v.EnSuelo = true; o.Extra = 1; o.Queda = Math.Min(o.Queda, 8.6f); o.Vel = new V3(0, 0, 0); o.Pos.Y = S.Mundo.Suelo(o.Pos.X, o.Pos.Z, o.Pos.Y) + 0.1f; S.Sonido("golpe", o.Pos, 0.6f); return; }
            o.Pos = sig; if (v.DeVuelta && dueno != null) o.Pos.Y = Mate.Hacia(o.Pos.Y, dueno.Mov.Pos.Y + 1.25f, 4f * Reglas.Dt); o.Vel = (v.Dir * v.Vel).Con(0f);
            Cuerpo c = Alcanza(v); if (c == null) return; v.Golpeado = c.Id;
            if (c.Tiene("escudo")) { v.DeVuelta = true; S.Visual("chispas", c.Pos, 1f, c.Id); if (dueno is Npc) { S.Danar(dueno, c, 25f, "su propia chancla"); S.Aturdir(dueno, 1.2f); } return; }
            Monito vm = c as Monito; bool deVieja = !(dueno is Monito); if (vm != null && vm.SinDano > 0f) return;
            S.Sonido("golpe", c.Pos); S.Visual("estrellas", c.Pos, 1f, c.Id); S.Danar(c, dueno, v.Dano * (deVieja ? Dureza : 1f), "un chancletazo a la distancia"); S.Empujar(c, (v.Dir * 4f).Con(1.5f)); if (!c.Borrar) S.Aturdir(c, deVieja ? 0.4f : 1.2f);
            ConductaVieja w = dueno is Npc ? ((Npc)dueno).Mente as ConductaVieja : null; if (w != null && vm != null) w.Le_di(vm);
            v.DeVuelta = true;
        }
        void Atajo(Cuerpo dueno) { Monito m = dueno as Monito; if (m != null) { S.Dar(m, "chancla"); return; } Npc n = dueno as Npc; ConductaVieja c = n != null ? n.Mente as ConductaVieja : null; if (c != null) c.ConChancla(); }
        Cuerpo Alcanza(Vuelo v)
        {
            V3 p = v.O.Pos; bool deMonito = S.Buscar(v.Dueno) is Monito;
            if (!deMonito) for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Id != v.Golpeado && Conducta.Blanco(m) && !m.Es(Marca.Agachado) && V2.Dist2(m.Pos.XZ, p.XZ) < 0.42f && p.Y > m.Pos.Y && p.Y < m.Pos.Y + 1.9f) return m; }
            for (int i = 0; i < gente.Count; i++) { Npc n = gente[i].N; if (n.Id != v.Dueno && n.Id != v.Golpeado && !n.Borrar && (!deMonito || n.Hostil) && V2.Dist2(n.Mov.Pos.XZ, p.XZ) < (n.Radio + 0.3f) * (n.Radio + 0.3f) && Math.Abs(p.Y - n.Mov.Pos.Y - 1f) < 1.3f) return n; }
            return null;
        }
        public override bool UsarItem(Monito m, string item, ref bool gasta) { if (item != "chancla") return false; Lanzar(m, Mate.Dir(m.Ent.Rumbo), 14f, 12f, 15f); return true; }

        // ---------- poderes robados, prestados y pulseras ----------
        public bool SinPoder(Monito m) { for (int i = 0; i < robos.Count; i++) if (robos[i].Monito == m.Id) return true; return false; }
        /// <summary>Lo deja sin poder un rato: la recarga queda clavada hasta que se lo devuelvan.</summary>
        internal void QuitarPoder(Monito m, float segundos, Npc quien)
        {
            int de = quien != null ? quien.Id : 0; S.Visual("magia", m.Pos, 1.5f, m.Id); S.Sonido("magia", m.Pos);
            for (int i = 0; i < robos.Count; i++) if (robos[i].Monito == m.Id) { Robo r = robos[i]; r.Queda = Math.Max(r.Queda, segundos); r.Npc = de; robos[i] = r; return; }
            robos.Add(new Robo { Monito = m.Id, Npc = de, Queda = segundos, Previa = m.Recarga }); m.Recarga = Math.Max(m.Recarga, segundos);
        }
        /// <summary>Devuelve el poder. listo = queda cargado.</summary>
        internal void DevolverPoder(Monito m, bool listo)
        { for (int i = robos.Count - 1; i >= 0; i--) if (robos[i].Monito == m.Id) { m.Recarga = listo ? 0f : robos[i].Previa; robos.RemoveAt(i); S.Sonido("poder", m.Pos); S.Toast(m, listo ? "Recuperaste tu poder, y cargado" : "Recuperaste tu poder", 1); } }
        /// <summary>Le pone por un rato el poder de otra ficha (o el mismo agrandado). El cuerpo y el nombre no cambian.
        /// grupoCambio positivo = cambio entre varios (se deshacen juntos y se avisa); negativo = solo suyo.</summary>
        internal void Prestar(Monito m, FichaJugable de, float segundos, float escala, int grupoCambio)
        {
            Deshacer(m); FichaJugable f = m.Ficha.Copia();
            f.PoderId = de.PoderId; f.PoderNombre = de.PoderNombre; f.PoderDescripcion = de.PoderDescripcion; f.PoderRadio = de.PoderRadio * escala; f.PoderDuracion = de.PoderDuracion * escala; f.PoderRecarga = de.PoderRecarga; f.FrasesPoder = de.FrasesPoder;
            prestamos.Add(new Prestamo { M = m, Original = m.Ficha, Queda = segundos, Grupo = grupoCambio }); m.Ficha = f;
        }
        internal int NuevoGrupo() { return ++grupo; }
        /// <summary>Deshace el cambio de poder de alguien, y el de todos los que cambiaron junto con el.</summary>
        internal void Deshacer(Monito m)
        {
            int g = 0; for (int i = 0; i < prestamos.Count; i++) if (prestamos[i].M == m) { g = prestamos[i].Grupo; break; }
            if (g == 0) return; for (int i = prestamos.Count - 1; i >= 0; i--) if (prestamos[i].Grupo == g) { prestamos[i].M.Ficha = prestamos[i].Original; prestamos.RemoveAt(i); }
        }
        internal bool ConPrestamo(Monito m) { for (int i = 0; i < prestamos.Count; i++) if (prestamos[i].M == m) return true; return false; }
        void Poderes(float dt)
        {
            for (int i = robos.Count - 1; i >= 0; i--)
            {
                Robo r = robos[i]; r.Queda -= dt; Monito m = S.Buscar(r.Monito) as Monito; if (m == null) { robos.RemoveAt(i); continue; } robos[i] = r;
                if (r.Queda <= 0f) DevolverPoder(m, false); else if (m.Recarga < r.Queda) m.Recarga = r.Queda;
            }
            for (int i = prestamos.Count - 1; i >= 0; i--)
            {
                if (i >= prestamos.Count) continue; Prestamo p = prestamos[i]; p.Queda -= dt; prestamos[i] = p; if (p.Queda > 0f && p.M.Vivo) continue;
                if (p.Grupo > 0) S.Toast(p.M, "Volvió tu poder de siempre", 0); Deshacer(p.M);
            }
            for (int i = embajadas.Count - 1; i >= 0; i--)
            {
                Embajada e = embajadas[i]; e.Queda -= dt; Monito m = S.Buscar(e.Monito) as Monito; if (m == null || !m.Vivo) { embajadas.RemoveAt(i); continue; } embajadas[i] = e;
                if (m.Recarga > 0f && !SinPoder(m)) m.Recarga = Math.Max(0f, m.Recarga - dt); if (e.Queda > 0f) continue; embajadas.RemoveAt(i); m.Sacar("embajador");
                if (e.Flyers > 0) { QuitarPoder(m, Math.Min(60f, 15f * e.Flyers), null); S.Toast(m, "Te sobraron " + e.Flyers + " flyers: sin poder un rato", 2); }
            }
        }
        /// <summary>Pulsera de embajador: el poder recarga al doble, pero hay que repartir los flyers.</summary>
        internal void Embajador(Monito m, float segundos, int flyers)
        {
            m.Poner("embajador", segundos);
            for (int i = 0; i < embajadas.Count; i++) if (embajadas[i].Monito == m.Id) { Embajada e = embajadas[i]; e.Flyers = Math.Min(5, e.Flyers + flyers); if (flyers == 0) e.Queda += segundos; embajadas[i] = e; return; }
            embajadas.Add(new Embajada { Monito = m.Id, Flyers = flyers, Queda = segundos });
        }
        /// <summary>El que tiene flyers se los pega a quien empuje.</summary>
        void Flyer(Monito m, Cuerpo a)
        {
            for (int i = 0; i < embajadas.Count; i++)
            {
                if (embajadas[i].Monito != m.Id || embajadas[i].Flyers <= 0) continue; Embajada e = embajadas[i]; Npc n = a as Npc; Monito o = a as Monito;
                e.Flyers -= n != null && n.Ficha.Clase == "jefa" ? Math.Min(2, e.Flyers) : 1; float queda = e.Queda; embajadas[i] = e; S.Visual("billetes", a.Pos, 1f, a.Id);
                if (o != null) { Embajador(o, queda, 1); S.Toast(o, m.Ficha.Nombre + " te pasó un flyer: pégaselo a otro", 2); } else if (n.Hostil) S.Aturdir(n, n.Ficha.Clase == "jefa" ? 1f : 1.5f);
                if (e.Flyers > 0) S.Toast(m, "Te quedan " + e.Flyers + " flyers", 0); else { Embajador(m, 60f, 0); S.Toast(m, "Embajador del mes: 60 s más de pulsera", 1); }
                return;
            }
        }

        public override float AlDanar(Cuerpo v, Entidad quien, float dano, string causa)
        { Npc n = v as Npc; if (n != null) { Conducta c = n.Mente as Conducta; return c != null ? c.AlDano(quien, dano) : dano; } return v.Tiene("respeto") ? dano * 0.9f : dano; }
    }
}
