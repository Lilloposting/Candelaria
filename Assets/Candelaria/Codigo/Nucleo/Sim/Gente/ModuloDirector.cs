using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande
{
    /// <summary>
    /// El ritmo de la noche. Junta presupuesto con el tiempo, el avance y la calma, y lo gasta en gente que aparece fuera de vista;
    /// despues de una pelea da un respiro. Pone a cada quien en el lugar que dice su ficha (solo cuando hay alguien cerca) y elige los modificadores.
    /// </summary>
    public sealed class ModuloDirector : Modulo
    {
        public const int MaxNpcs = 14; const float Cerca = 95f, Lejos = 125f, MinAparece = 24f, MaxAparece = 60f;
        /// <summary>0 tranquilos, 1 en plena pelea.</summary>
        public float Tension { get; private set; }
        public float Presupuesto { get; private set; }
        /// <summary>Segundos de descanso que quedan: mientras tanto no aparece nadie.</summary>
        public float Respiro { get; private set; }
        /// <summary>Cuanto lleva la noche: 0 recien saliendo, 1 cuando el grupo ya se cae de sueño.</summary>
        public float Avance { get; private set; }
        /// <summary>La jefa de esta noche, elegida al partir.</summary>
        public string JefaId { get; private set; } = "";
        public int Puestos { get { return puestos.Count; } }
        /// <summary>Las fichas que coloca o suelta el director. El resto (encuentros, paradas, ola 2, uber, invocados) lo pone otro modulo. Se puede cambiar antes de partir la run: sacar una si otro modulo la quiere manejar, o agregar una enemiga nueva.</summary>
        public readonly HashSet<string> Mios = new HashSet<string>
        {
            "hartmann", "rena", "vieja_en_bata", "viejo_120", "ninja_pudahuel", "quiltro", "choma_hackeado", "la_cobra", "la_ex", "la_del_after", "influencer", "promotora", "dj", "bruja_tarot", "pacos", "segurito", "guardia_candelaria",
            "acomodador", "velero", "don_comedia", "meta_ai", "lomo_de_toro", "micrero", "heladero", "tia_completo", "bartender", "cajera_mcdo", "cajero_pronto", "farmaceutica", "dependiente_liquidos", "el_monje"
        };
        /// <summary>Para pruebas o partidas a la carta: si no es null, se usan estos modificadores.</summary>
        public Modificador? Fijos;

        sealed class Puesto { public FichaNpc F; public V2 P; public float Rumbo, Espera; public int NpcId; }
        /// <summary>Quien anda suelto: cuanto cuesta, cuantos a la vez, desde que segundo y cada cuanto.</summary>
        struct Suelto { public FichaNpc F; public float Costo, Desde, Cada, Listo; public int Max; }
        struct Vivo { public int Id; public float SinNadie; }

        readonly List<Puesto> puestos = new List<Puesto>(); readonly List<Suelto> sueltos = new List<Suelto>(); readonly List<Vivo> vivos = new List<Vivo>(); readonly List<V2> camino = new List<V2>(); readonly List<float> pesos = new List<float>();
        float calma, persecucion, trueno, reintento; bool pico, sol, vinoSola, hayDisco; int perseguidores, jefa, humanos; V2 meta, disco; string puerta = "";

        protected override void AlConectar()
        {
            S.AlHerir += (v, q, d, c) => { if (v is Monito && q is Npc) Tension = Mate.Uno(Tension + d / 80f); };
            S.AlCaer += (m, q, c) => { Tension = Mate.Uno(Tension + 0.35f); };
            S.AlAviso += AlAviso;
        }
        bool Mod(Modificador m) { return (S.Run.Mods & m) != 0; }

        // ---------- partir ----------
        public override void IniciarRun()
        {
            Olvidar(); humanos = S.Jugadores;                      // un bot de relleno cuenta como jugador
            Lugar c = S.Mundo.BuscarLugar("candelaria"); V2 ini = c != null ? c.Entrada : new V2(0, 0); meta = Rumbo(ini);
            int pide = (int)S.Run.Opcion("mods", -1f); if (Fijos.HasValue) S.Run.Mods = Fijos.Value; else if (pide >= 0) S.Run.Mods = (Modificador)pide; else ElegirMods(); if (Mod(Modificador.PuenteCortado)) CortarUno(ini);
            if (!S.Mundo.Ruta(ini, meta, camino, ModoRuta.Calle)) { camino.Clear(); camino.Add(meta); } camino.Insert(0, ini);
            Suelta("quiltro", 0.5f, 2, 0f, 55f); Suelta("choma_hackeado", 0.7f, 1, 45f, 90f); Suelta("la_cobra", 0.9f, 1, 50f, 80f); Suelta("la_ex", 0.9f, 1, 80f, 90f); Suelta("la_del_after", 0.8f, 1, 180f, 150f); Suelta("viejo_120", 1.1f, 1, 60f, 75f); Suelta("ninja_pudahuel", 1.5f, 1, 40f, 55f); Suelta("el_monje", 0.6f, 1, 25f, 75f);
            disco = ini; hayDisco = c != null; puerta = ElegirPuerta(); float pr = 0f, ph = 0f; foreach (FichaNpc f in S.Fichas.Npcs)
            {
                if (!Mios.Contains(f.Id)) continue; if (f.Id == "rena") pr = Math.Max(0.05f, f.Probabilidad); else if (f.Id == "hartmann") ph = Math.Max(0.05f, f.Probabilidad);
                if (f.Clase == "jefa") continue; bool suelta = Anda(f.Id);
                if (!suelta && f.Clase == "enemiga" && f.Id != "vieja_en_bata" && f.Id != "choro_copec") { Suelta(f.Id, 1.3f, 2, 60f, 45f); suelta = true; }
                if (!suelta) Colocar(f);
            }
            JefaId = pr + ph <= 0f ? "" : S.Azar.Prob(pr / (pr + ph)) ? "rena" : "hartmann";
            if (Mod(Modificador.PartidoCDA)) TercerTiempo(); if (Mod(Modificador.Quiltros)) for (int i = 0; i < 4; i++) Poner(S.Fichas.Npc("quiltro"), S.Mundo.PuntoCalle(S.Azar, DelCamino(0.15f + 0.22f * i), 2f, 25f), 0f);
            trueno = S.Azar.Entre(8f, 25f); Revisar();
        }
        public override void TerminarRun() { Olvidar(); }
        void Olvidar() { puerta = ""; puestos.Clear(); sueltos.Clear(); vivos.Clear(); camino.Clear(); Tension = Presupuesto = Respiro = Avance = calma = persecucion = reintento = 0f; pico = sol = vinoSola = false; jefa = perseguidores = 0; }
        void Suelta(string id, float costo, int max, float desde, float cada)
        {
            FichaNpc f = S.Fichas.Npc(id); if (f == null || !Mios.Contains(id)) return; if (f.Clase == "mina" && Mod(Modificador.NocheDeMinas)) { costo *= 0.5f; max *= 2; desde *= 0.4f; cada *= 0.4f; } if (id == "quiltro" && Mod(Modificador.Quiltros)) { costo *= 0.4f; max += 3; cada = 8f; }
            sueltos.Add(new Suelto { F = f, Costo = costo, Max = max, Desde = desde, Cada = cada });
        }
        bool Anda(string id) { for (int i = 0; i < sueltos.Count; i++) if (sueltos[i].F.Id == id) return true; return false; }
        /// <summary>De los que se ponen en la puerta de la disco (bartender, tía del completo, promotora...), el único que acompaña al guardia esta noche. El resto se va a sus otros lugares.</summary>
        string ElegirPuerta()
        {
            List<string> l = new List<string>(); foreach (FichaNpc f in S.Fichas.Npcs) { if (!Mios.Contains(f.Id) || f.Clase == "jefa" || Fijo(f) || Anda(f.Id)) continue; foreach (string d in f.Donde) if (Palabras(d).Contains("candelaria")) { l.Add(f.Id); break; } }
            return l.Count > 0 ? S.Azar.Uno(l) : "";
        }
        /// <summary>Id del que acompaña al guardia en la puerta esta noche ("" = nadie).</summary>
        public string Puerta { get { return puerta; } }

        /// <summary>Cada uno va a su casa: se toma la que quede mas al medio de las del grupo a las que se llega a pata.</summary>
        V2 Rumbo(V2 ini)
        {
            V2 suma = new V2(0, 0); int n = 0; for (int v = 0; v < 2 && n == 0; v++) foreach (CasaAmigo c in S.Mundo.Casas) if (!c.Lejos && !c.Afuera && (v == 1 || DelGrupo(c))) { suma = suma + c.Reja; n++; }
            if (n == 0) return ini; suma = suma * (1f / n); V2 r = ini; float md = 1e9f; foreach (CasaAmigo c in S.Mundo.Casas) { float d = V2.Dist(c.Reja, suma); if (!c.Lejos && !c.Afuera && d < md && (n < 2 || V2.Dist(c.Reja, ini) > 150f)) { md = d; r = c.Reja; } } return r;
        }
        bool DelGrupo(CasaAmigo c) { foreach (Monito m in S.Monitos) if (c.EsDe(m.Ficha.Id)) return true; return false; }

        // ---------- modificadores ----------
        static readonly Modificador[] Todos = { Modificador.CorteDeLuz, Modificador.Lluvia, Modificador.Niebla, Modificador.PartidoCDA, Modificador.ControlPacos, Modificador.PuenteCortado, Modificador.NocheDeMinas, Modificador.UberCaro, Modificador.Quiltros, Modificador.Velaton };
        void ElegirMods()
        {
            float r = S.Azar.F(); int n = r < 0.15f ? 0 : r < 0.5f ? 1 : r < 0.84f ? 2 : 3; Modificador m = Modificador.Nada; List<Modificador> l = new List<Modificador>(Todos); S.Azar.Barajar(l);
            for (int i = 0; i < l.Count && n > 0; i++) { if (l[i] == Modificador.PuenteCortado && S.Mundo.Puentes < 2 || l[i] == Modificador.Niebla && (m & Modificador.CorteDeLuz) != 0 || l[i] == Modificador.CorteDeLuz && (m & Modificador.Niebla) != 0) continue; m |= l[i]; n--; }
            S.Run.Mods = m;
        }
        /// <summary>Corta un puente al azar, pero nunca uno que deje al grupo sin camino.</summary>
        void CortarUno(V2 ini)
        {
            int n = S.Mundo.Puentes; if (n > 0) { int de = S.Azar.Entre(0, n); for (int k = 0; k < n; k++) { int i = (de + k) % n; S.Mundo.CortarPuente(i, true); if (S.Mundo.Ruta(ini, meta, camino, ModoRuta.Calle)) return; S.Mundo.CortarPuente(i, false); } }
            S.Run.Mods &= ~Modificador.PuenteCortado;
        }
        void TercerTiempo()
        {
            V2 p; float r; if (!Ubicar("CDA", false, out p, out r)) p = DelCamino(0.4f); string[] quienes = { "dj", "don_comedia", "viejo_120", "la_cobra" };
            foreach (string q in quienes) Poner(S.Fichas.Npc(q), S.Mundo.PuntoCalle(S.Azar, p, 3f, 22f), S.Azar.Entre(-3f, 3f)); FichaNpc h = S.Fichas.Npc("del_cobs"); for (int i = 0; i < 3; i++) Poner(h, S.Mundo.PuntoCalle(S.Azar, p, 3f, 25f), 0f);
            for (int i = 0; i < 6; i++) { V2 q = S.Mundo.PuntoCalle(S.Azar, p, 2f, 18f); S.CrearObjeto(TipoObjeto.Item, q.Con(S.Mundo.Suelo(q.X, q.Z, 3f) + 0.1f), -1f, 0, i % 3 == 2 ? "completo" : "chela"); }
        }

        // ---------- cada quien en su lugar ----------
        V2 DelCamino(float t) { float l = 0f; for (int i = 1; i < camino.Count; i++) l += V2.Dist(camino[i - 1], camino[i]); l *= Mate.Uno(t); for (int i = 1; i < camino.Count; i++) { float s = V2.Dist(camino[i - 1], camino[i]); if (l <= s && s > 0.01f) return V2.Mezcla(camino[i - 1], camino[i], l / s); l -= s; } return meta; }
        float AlCamino(V2 p) { float m = 1e9f, t; for (int i = 1; i < camino.Count; i++) m = Math.Min(m, Mate.DistSegmento(p, camino[i - 1], camino[i], out t)); return m; }
        void Poner(FichaNpc f, V2 p, float rumbo) { if (f != null) puestos.Add(new Puesto { F = f, P = p, Rumbo = rumbo }); }
        void Colocar(FichaNpc f)
        {
            bool local = f.Id == "cajera_mcdo" || f.Id == "cajero_pronto" || f.Id == "farmaceutica" || f.Id == "dependiente_liquidos";          // el que atiende un local está siempre: sin él no hay a quién comprarle
            bool pacos = f.Id == "pacos", mina = f.Clase == "mina" && Mod(Modificador.NocheDeMinas), seguro = f.Clase == "tienda" || Fijo(f) || mina || pacos && Mod(Modificador.ControlPacos) || f.Id == "velero" && Mod(Modificador.Velaton);
            if (!seguro && !S.Azar.Prob((pacos ? f.Probabilidad * 0.6f : f.Probabilidad) * 0.5f)) return;          // la mitad de gente por noche: que cada uno se luzca
            List<V2> ps = new List<V2>(); List<float> rs = new List<float>(); pesos.Clear();
            int sacados = 0; foreach (string d in f.Donde)
            {
                V2 p; float r; if (!Ubicar(d, local, out p, out r)) continue; if (hayDisco && !Fijo(f) && V2.Dist(p, disco) < (f.Id == puerta ? 0f : Reglas.SalidaRadio)) { sacados++; continue; }          // la salida de la disco: el guardia y el de la puerta, nadie más
                if (local) { bool ya = false; foreach (V2 o in ps) ya |= V2.Dist(o, p) < 6f; if (!ya) { Poner(f, p, r); ps.Add(p); } continue; }
                ps.Add(p); rs.Add(r); pesos.Add(1f / (30f + AlCamino(p))); if (pacos && Mod(Modificador.ControlPacos)) break;       // el primero de la lista es Alcalde Delano
            }
            if (local || ps.Count == 0 && sacados > 0) return; if (ps.Count == 0) { ps.Add(S.Mundo.PuntoCalle(S.Azar, DelCamino(S.Azar.Entre(0.1f, 0.85f)), 2f, 30f)); rs.Add(S.Azar.Entre(-3f, 3f)); pesos.Add(1f); }
            for (int k = mina ? 2 : 1; k > 0; k--)
            {
                int i = S.Azar.Peso(pesos); V2 p = ps[i]; if (k == 2) p = S.Mundo.PuntoCalle(S.Azar, DelCamino(S.Azar.Entre(0.2f, 0.9f)), 2f, 30f); Poner(f, p, rs[i]); if (pacos) Poner(f, p + Mate.Dir(rs[i]).Derecha * 3f, rs[i]);
                if (f.Id == "velero" && Mod(Modificador.Velaton)) for (int v = 0; v < 8; v++) { V2 q = S.Mundo.Caminable(p + Mate.Dir(v * Mate.PI / 4f) * 5f); S.CrearObjeto(TipoObjeto.Vela, q.Con(S.Mundo.Suelo(q.X, q.Z, 3f)), -1f).Radio = 2.5f; }
            }
        }
        static readonly char[] Cortes = { ' ', '_', '-', ',', '.', '\'', '(', ')' };
        /// <summary>Palabras que importan de un nombre, sin tildes ni articulos.</summary>
        static List<string> Palabras(string t)
        {
            char[] c = (t ?? "").ToLowerInvariant().ToCharArray(); for (int i = 0; i < c.Length; i++) { int k = "áéíóúüñ".IndexOf(c[i]); if (k >= 0) c[i] = "aeiouun"[k]; }
            List<string> r = new List<string>(); foreach (string p in new string(c).Split(Cortes, StringSplitOptions.RemoveEmptyEntries)) if (p.Length > 1 && p != "de" && p != "la" && p != "el" && p != "los" && p != "las" && p != "del" && p != "av" && p != "con") r.Add(p); return r;
        }
        static bool Contiene(List<string> grande, List<string> chico) { if (chico.Count == 0) return false; foreach (string p in chico) if (!grande.Contains(p)) return false; return true; }
        /// <summary>Traduce el campo donde de una ficha a un punto del mapa: casa de un amigo, local, o calle (por los lugares y casas que hay en ella).</summary>
        public bool Ubicar(string donde, bool enLaPuerta, out V2 p, out float rumbo)
        {
            List<string> d = Palabras(donde); p = new V2(0, 0); rumbo = 0f; if (d.Count == 0) return false;
            if (d.Contains("cualquier")) { p = S.Mundo.PuntoCalle(S.Azar, DelCamino(S.Azar.Entre(0.15f, 0.9f)), 2f, 30f); return true; }
            if (d.Contains("casa")) foreach (CasaAmigo c in S.Mundo.Casas) if (Contiene(d, Palabras(c.Apodo))) { p = S.Mundo.PuntoCalle(S.Azar, c.Reja, 7f, 16f); rumbo = Mate.Rumbo(p - c.Pos); return true; }
            Lugar mejor = null; int mp = 0; foreach (Lugar l in S.Mundo.Lugares) { List<string> a = Palabras(l.Nombre), b = Palabras(l.Id); int k = Contiene(d, a) ? a.Count * 2 + 1 : Contiene(d, b) ? b.Count * 2 : Contiene(a, d) || Contiene(b, d) ? d.Count : 0; if (k > mp) { mp = k; mejor = l; } }
            bool calle = donde.StartsWith("Av") || donde.StartsWith("Camino") || donde.StartsWith("José"); if (mejor != null && !(calle && mp < d.Count * 2)) { rumbo = mejor.RumboEntrada; V2 f = Mate.Dir(rumbo); p = enLaPuerta ? mejor.Entrada + f * 1.2f + f.Derecha * 1.8f : S.Mundo.PuntoCalle(S.Azar, mejor.Entrada, 3f, 14f); return true; }
            List<V2> l2 = new List<V2>(); foreach (Lugar l in S.Mundo.Lugares) { List<string> c = Palabras(l.Calle); if (Contiene(c, d) || Contiene(d, c)) l2.Add(l.Entrada); } foreach (CasaAmigo c in S.Mundo.Casas) { List<string> k = Palabras(c.Calle); if (Contiene(k, d) || Contiene(d, k)) l2.Add(c.Reja); }
            if (l2.Count == 0) return false; p = S.Mundo.PuntoCalle(S.Azar, S.Azar.Uno(l2), 6f, 40f); rumbo = S.Azar.Entre(-3f, 3f); return true;
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            Medir(dt); if (S.Tick % 15 == 0) { Revisar(); Limpiar(0.5f); } Clima(dt);
            if (Respiro > 0f) { Respiro -= dt; Presupuesto += Ritmo() * 0.3f * dt; return; }
            Presupuesto = Math.Min(5f, Presupuesto + Ritmo() * dt); reintento -= dt; if (S.Tick % 30 == 0) SinApuros();
            if (reintento <= 0f && !sol && !(pico && perseguidores == 0) && S.TFase > 45f && !(jefa != 0 && humanos < 5)) { reintento = 0.5f; Invocar(); }
        }
        /// <summary>Presupuesto por segundo.</summary>
        float Ritmo() { return (0.6f + 0.4f * S.Run.Opcion("bravura", 1f)) * 0.045f * (1f + S.TFase / 60f * 0.16f + Avance * 0.9f + Mate.Uno(calma / 45f)) * (0.6f + 0.13f * Math.Min(7, humanos)); }
        /// <summary>Cuantos sueltos a la vez.</summary>
        int Tope() { return Math.Min(5, 1 + (humanos + 1) / 3 + (int)(S.TFase / 240f)); }

        void Medir(float dt)
        {
            if (S.Tick % 6 == 0)
            {
                perseguidores = 0; for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Hostil && n.Es(Marca.Persiguiendo) && n.Objetivo != 0 && MasCerca(n.Mov.Pos.XZ) < 30f) perseguidores++; }
                float s = 0f; int k = 0; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.EnPie) { s += m.Sueno; k++; } } Avance = Mate.Uno(Math.Max(S.TFase / 540f, k > 0 ? s / k / 100f : 1f));
            }
            if (perseguidores > 0) { persecucion += dt; calma = 0f; Tension = Mate.Uno(Tension + 0.03f * Math.Min(3, perseguidores) * dt); }
            else { calma += dt; Tension = Math.Max(0f, Tension - (Respiro > 0f ? 0.11f : 0.06f) * dt); }
            if (Tension > 0.65f) pico = true;
            if (perseguidores == 0 && persecucion > 0f) { if (pico && Tension < 0.6f) { Respirar(16f + 8f * S.Azar.F()); pico = false; persecucion = 0f; } else if (!pico) { if (persecucion > 6f) Respirar(8f); persecucion = 0f; } }
            else if (pico && persecucion > 50f) { pico = false; persecucion = 0f; Respirar(12f); }
        }
        void Respirar(float s) { Respiro = Math.Max(Respiro, s); Presupuesto = Math.Min(Presupuesto, 0.6f); }

        /// <summary>Gasta presupuesto en alguien que no este puesto ya, y lo hace aparecer donde nadie mira.</summary>
        void Invocar()
        {
            if (vivos.Count >= Tope() || Gente() >= MaxNpcs - 3) return; pesos.Clear(); float tot = 0f;
            for (int i = 0; i < sueltos.Count; i++) { Suelto s = sueltos[i]; float w = s.Costo <= Presupuesto && S.TFase >= s.Desde && S.TFase >= s.Listo && Hay(s.F) < s.Max ? (0.15f + s.F.Probabilidad) * (s.F.Hostil ? 1.6f : 1f) : 0f; pesos.Add(w); tot += w; }
            if (tot <= 0f) return; int cual = S.Azar.Peso(pesos); Suelto e = sueltos[cual]; V2 p; if (!Escondite(out p)) return;
            Npc n = S.CrearNpc(e.F.Id, p, S.Azar.Entre(-3f, 3f)); if (n == null) return; Presupuesto -= e.Costo; e.Listo = S.TFase + e.Cada; sueltos[cual] = e; vivos.Add(new Vivo { Id = n.Id }); reintento = 3f;
        }
        int Hay(FichaNpc f) { int n = 0; for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Ficha == f) n++; return n; }
        /// <summary>La gente que cuenta para el tope (MaxNpcs): la que camina de relleno (ModuloPeatones) lleva su propia cuenta. vivos = sin los que ya se están borrando.
        /// Todo módulo que compare con MaxNpcs cuenta con esto, no con S.Npcs.Count.</summary>
        public static int Gente(Sala s, bool vivos = false) { int n = 0; for (int i = 0; i < s.Npcs.Count; i++) if (!s.Npcs[i].Ficha.Relleno && !(vivos && s.Npcs[i].Borrar)) n++; return n; }
        int Gente(bool vivos = false) { return Gente(S, vivos); }
        /// <summary>Un punto mas alla hacia donde va; si esta parado, por el camino del grupo.</summary>
        V2 Adelante(Monito m, float metros)
        {
            V2 p = m.Pos.XZ, v = m.Mov.Vel.XZ; if (v.Largo > 1f) return p + v.Normal * metros; int k = -1; float md = 45f, t0 = 0f, t; for (int i = 1; i < camino.Count; i++) { float d = Mate.DistSegmento(p, camino[i - 1], camino[i], out t); if (d < md) { md = d; k = i; t0 = t; } } if (k < 0) return p + (meta - p).Normal * metros;
            V2 a = V2.Mezcla(camino[k - 1], camino[k], t0); for (; k < camino.Count; k++) { float l = V2.Dist(a, camino[k]); if (l >= metros) return V2.Mezcla(a, camino[k], metros / l); metros -= l; a = camino[k]; } return meta;
        }
        /// <summary>Un punto de calle a 24-60 m de alguien del grupo, que nadie tenga cerca ni a la vista.</summary>
        public bool Escondite(out V2 p)
        {
            Monito m = null; int k = 0; for (int i = 0; i < S.Monitos.Count; i++) { Monito x = S.Monitos[i]; if (x.EnPie && x.Mov.Estado != Estado.Adentro && S.Azar.Prob(1f / (k += x.Jugador >= 0 ? 3 : 1) * (x.Jugador >= 0 ? 3 : 1))) m = x; } p = new V2(0, 0); if (m == null) return false;
            for (int i = 0; i < 4; i++) { p = S.Azar.Prob(0.7f) ? S.Mundo.PuntoCalle(S.Azar, Adelante(m, S.Azar.Entre(32f, 52f)), 0f, 12f) : S.Mundo.PuntoCalle(S.Azar, m.Pos.XZ, MinAparece + 2f, MaxAparece - 4f); if (V2.Dist(p, m.Pos.XZ) < MaxAparece && FueraDeVista(p, m.Pos.Y)) return true; }
            return false;
        }
        bool FueraDeVista(V2 p, float y)
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.Vivo || m.Llego) continue; V2 d = p - m.Pos.XZ; float l = d.Largo; if (l < MinAparece) return false; if (l > 70f) continue;
                if (Math.Abs(Mate.DifAngulo(m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo, Mate.Rumbo(d))) < 0.95f && S.Mundo.Ve(m.Pos + new V3(0, 1.5f, 0), p.Con(y + 1.2f))) return false;
            }
            return true;
        }
        float MasCerca(V2 p) { float r = 1e9f; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Vivo && !m.Llego) r = Math.Min(r, V2.Dist2(m.Pos.XZ, p)); } return (float)Math.Sqrt(r); }
        /// <summary>Los que atienden un local y el guardia de la disco: se prenden primero y no cuentan para el tope blando de puestos.</summary>
        static bool Fijo(FichaNpc f) { return f.Id == "cajera_mcdo" || f.Id == "cajero_pronto" || f.Id == "farmaceutica" || f.Id == "dependiente_liquidos" || f.Id == "guardia_candelaria"; }
        /// <summary>Prende los puestos que tienen a alguien cerca y apaga los que quedaron solos. Primero los fijos, después el resto.</summary>
        void Revisar()
        {
            int hay = Gente(); for (int i = 0; i < puestos.Count; i++)
            {
                Puesto p = puestos[i]; if (p.Espera > 0f) p.Espera -= 0.5f;
                if (p.NpcId != 0) { Npc n = S.Buscar(p.NpcId) as Npc; if (n == null || n.Ficha != p.F) { p.NpcId = 0; p.Espera = p.F.Clase == "tienda" ? 30f : 1e9f; } else if (!n.Es(Marca.Persiguiendo) && MasCerca(n.Mov.Pos.XZ) > Lejos) { p.P = n.Casa; n.Borrar = true; p.NpcId = 0; } }
            }
            for (int vuelta = 0; vuelta < 2; vuelta++)
                for (int i = 0; i < puestos.Count; i++)
                {
                    Puesto p = puestos[i]; bool fijo = Fijo(p.F); if (p.NpcId != 0 || fijo != (vuelta == 0) || p.Espera > 0f || hay >= MaxNpcs - (fijo ? 2 : 6) || MasCerca(p.P) > Cerca) continue;
                    Npc c = S.CrearNpc(p.F.Id, p.P, p.Rumbo); if (c != null) { p.NpcId = c.Id; hay++; }
                }
        }
        /// <summary>Se va el que quedo lejos; y si otros modulos trajeron mas gente, sobra el mas lejano.</summary>
        void Limpiar(float dt)
        {
            for (int i = vivos.Count - 1; i >= 0; i--)
            {
                Vivo v = vivos[i]; Npc n = S.Buscar(v.Id) as Npc; if (n == null || n.Borrar) { vivos.RemoveAt(i); continue; } if (n.Dueno != 0) continue;
                float d = MasCerca(n.Mov.Pos.XZ); v.SinNadie = d > MaxAparece + 25f ? v.SinNadie + dt : 0f; vivos[i] = v; if (v.SinNadie > 5f || d > Lejos || sol && d > 40f) { n.Borrar = true; vivos.RemoveAt(i); }
            }
            if (jefa != 0 && S.Buscar(jefa) == null) { S.Emitir(new Evento { Tipo = TipoEvento.Jefa, A = jefa, N = 0f, Para = -1 }); jefa = 0; }
            for (int hay = Gente(true); hay > MaxNpcs; hay--) if (!SacarLejano()) break;
        }
        bool SacarLejano() { Npc r = null; float md = -1f; for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Borrar || n.Dueno != 0 || n.Ficha.Clase == "jefa" || n.Ficha.Relleno) continue; float d = MasCerca(n.Mov.Pos.XZ); if (d > md) { md = d; r = n; } } if (r == null) return false; r.Borrar = true; for (int i = 0; i < puestos.Count; i++) if (puestos[i].NpcId == r.Id) { puestos[i].NpcId = 0; puestos[i].Espera = 10f; } return true; }

        void Clima(float dt)
        {
            if (!Mod(Modificador.Lluvia)) return; trueno -= dt; if (trueno <= 0f) { trueno = S.Azar.Entre(18f, 45f); V2 q = meta + S.Azar.EnCirculo(150f); S.Emitir(new Evento { Tipo = TipoEvento.Sonido, Txt = "trueno", Pos = q.Con(40f), N = S.Azar.Entre(0.5f, 1f), Para = -1 }); }
            if (S.Tick % 15 != 0) return;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || m.Mov.Estado != Estado.DePie) continue; if (m.Ficha.Id == "lillo" && !m.Tiene("lento")) m.Poner("lento", 0.8f, 0.8f);
                if (m.Mov.Vel.XZ.Largo > 5.4f && S.Azar.Prob(0.045f)) { m.Poner("resbala", 0.9f); S.Visual("salpicon", m.Pos, 0.6f, m.Id); }
            }
        }

        // ---------- avisos ----------
        void AlAviso(string clave, Entidad quien, string txt)
        {
            if (S.Fase != Fase.Run) return;
            switch (clave)
            {
                case "llamar_jefa": { int c; if (int.TryParse(txt, NumberStyles.Integer, CultureInfo.InvariantCulture, out c) && c >= 0 && c < S.Mundo.Casas.Count) TraerJefa(S.Mundo.Casas[c].Reja, 14f, 30f); break; }
                case "fallo_reja": Presupuesto += 0.5f; Tension = Mate.Uno(Tension + 0.05f); break;
                case "robo": case "monje": Presupuesto += 0.6f; break;
                case "bajo_uber": Respirar(6f); break;
                case "sol": sol = true; break;
            }
        }
        /// <summary>Mucho rato paseando sin que pase nada: la jefa sale a buscarlos, una vez por noche.</summary>
        void SinApuros()
        {
            if (vinoSola || jefa != 0 || sol || S.TFase < 200f || calma < 70f) return; Monito m = null; int k = 0; for (int i = 0; i < S.Monitos.Count; i++) { Monito x = S.Monitos[i]; if (x.EnPie && x.Mov.Estado != Estado.Adentro && x.Mov.Estado != Estado.EnAuto && S.Azar.Entre(0, ++k) == 0) m = x; }
            if (m == null) return; vinoSola = true; TraerJefa(m.Pos.XZ, 26f, 44f);
        }
        /// <summary>La trae a esa casa (o a donde anda el grupo). Si ya anda suelta, se cambia para alla.</summary>
        void TraerJefa(V2 donde, float min, float max)
        {
            Npc ya = S.Buscar(jefa) as Npc; if (ya != null) { if (V2.Dist(ya.Casa, donde) < 5f) return; ya.Casa = donde; if (V2.Dist(ya.Mov.Pos.XZ, donde) > 70f) S.Mandar(ya, S.Mundo.PuntoCalle(S.Azar, donde, min, max)); return; }
            if (JefaId == "") return; V2 p = donde; for (int i = 0; i < 12; i++) { p = S.Mundo.PuntoCalle(S.Azar, donde, min, max); if (MasCerca(p) > 11f && (i > 7 || !AlguienVe(p, 0f))) break; }
            if (Gente() >= MaxNpcs) SacarLejano(); Npc n = S.CrearNpc(JefaId, p, Mate.Rumbo(donde - p)); if (n == null) return; n.Casa = donde; jefa = n.Id;
            S.Emitir(new Evento { Tipo = TipoEvento.Jefa, A = n.Id, N = 1f, Txt = JefaId, Pos = n.Pos, Para = -1 }); S.Toast(-1, JefaId == "rena" ? "Tac. Tac. Tac. Viene la Rena" : "Chin chin chin. Viene la Hartmann", 2);
        }
        bool AlguienVe(V2 p, float y) { for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.EnPie && Math.Abs(Mate.DifAngulo(m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo, Mate.Rumbo(p - m.Pos.XZ))) < 0.8f && S.Mundo.Ve(m.Pos + new V3(0, 1.5f, 0), p.Con(m.Pos.Y + 1.2f))) return true; } return false; }
    }
}
