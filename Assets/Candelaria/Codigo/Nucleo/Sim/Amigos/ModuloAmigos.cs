using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Maneja a los monitos sin jugador escribiendo Monito.Ent, o sea lo mismo que podría apretar una persona.
    /// Cada amigo PIENSA 6 veces por segundo (por turnos) y ACTÚA en cada tick. A lo más se calcula una ruta por tick entre todos.
    /// Con un jugador cerca lo acompañan toda la noche; solos pasean juntos, hacen sus paradas y cada uno se va a dormir a su casa o a la de un amigo.
    /// Partes: este archivo (grupo y reparto de roles), Decidir (qué hacer), Casa (paradas, Uber, reja, dormir y cargar), Caminar (cómo llegar), Hablar (globos y bots del lobby).
    /// </summary>
    public sealed partial class ModuloAmigos : Modulo
    {
        const int CadaPensar = 5, CadaGrupo = 6, CadaMapa = 30;
        const float LejosDeTodos = 220f, DeVuelta = 160f;                // si el jugador más cercano está más lejos que esto hacen su vida; si vuelve a estar cerca, lo siguen

        /// <summary>Quién decide si conviene usar el poder. Si nadie lo pone, se busca un módulo que implemente IAsesorPoder y si no, AsesorFichas.</summary>
        public IAsesorPoder Asesor;
        /// <summary>1 = cada noche alguno roba, se le ocurre ir lejos o calcula mal cuánto aguanta. 0 = todos juiciosos (pruebas).</summary>
        public float Locura = 1f;

        // lo que ve el grupo, se refresca cada CadaGrupo ticks
        readonly List<Monito> humanos = new List<Monito>(); readonly List<Npc> amenazas = new List<Npc>();
        readonly List<Interactuable> tiendas = new List<Interactuable>(), bancas = new List<Interactuable>(), juguetes = new List<Interactuable>(), rejas = new List<Interactuable>(), paradas = new List<Interactuable>();
        Monito guia;

        protected override void AlConectar() { S.AlMensaje += Oir; S.AlCaer += AlCaer; S.AlGolpear += AlGolpear; S.AlTerminar += AlTerminar; }
        public override void IniciarRun()
        {
            if (Asesor == null) Asesor = S.Mod<IAsesorPoder>() ?? new AsesorFichas(S);
            Olvidar();
        }
        public override void TerminarRun() { Olvidar(); }
        void Olvidar()
        {
            humanos.Clear(); amenazas.Clear(); tiendas.Clear(); bancas.Clear(); juguetes.Clear(); rejas.Clear(); paradas.Clear(); guia = null; tHabla = 8f; turnoRuta = 0;          // recién salidos, unos segundos sin globos
        }

        /// <summary>true si a ese monito lo mueve la máquina: no tiene jugador, es un bot o el jugador se cayó de la red.</summary>
        public bool LoManejaLaIA(Monito m) { if (m.Jugador < 0) return true; Asiento a = S.Asientos[m.Jugador]; return a == null || a.EsBot || !a.Conectado; }
        /// <summary>En qué anda un amigo de la IA ("Seguir", "Revivir", "Huir"...); "" si lo maneja una persona. Para depurar y para la interfaz.</summary>
        public string QueHace(Monito m) { Mente b = m.Mente as Mente; return b != null && LoManejaLaIA(m) ? b.Tarea.ToString() : ""; }

        Mente De(Monito m)
        {
            Mente b = m.Mente as Mente; if (b != null) return b;
            b = new Mente { C = Caracter.De(m.Ficha), Destino = m.Mov.Pos.XZ, MetaRuta = m.Mov.Pos.XZ, PosMuestra = m.Mov.Pos.XZ, RumboG = m.Mov.Rumbo, Casilla = (byte)m.Casilla, Seq = m.Ent.Seq, Ultima = m.Ent };
            int i = S.Monitos.IndexOf(m), n = Math.Max(1, S.Monitos.Count); b.Angulo = i * Mate.DosPI / n + S.Azar.Entre(-0.3f, 0.3f); b.Lado = ((i & 1) == 0 ? 1f : -1f) * S.Azar.Entre(1.4f, 3.6f);
            CasaAmigo suya = S.Mundo.BuscarCasa(m.Ficha.Id); b.ViveLejos = suya != null && (suya.Lejos || suya.Afuera); b.Ratero = S.Azar.Prob(0.1f * Locura); b.Antojo = S.Azar.Prob((b.C.Explora ? 0.45f : 0.2f) * Locura); b.Tope = Mate.Mezcla(84f, S.Azar.Entre(76f, 114f), Locura);      // cada noche calcula distinto cuánto aguanta: algunos se pasan
            b.TCallado = S.Azar.Entre(2f, b.C.HablaCada); b.TPajareo = S.Azar.Entre(8f, 25f); b.TArranque = S.TFase < 3f ? b.C.SaleTarde : 0f; m.Mente = b; return b;
        }

        public override void Tick(float dt)
        {
            if (S.Tick % CadaMapa == 0) MirarMapa();
            if (S.Tick % CadaGrupo == 0) { MirarGrupo(); Repartir(); }
            if (tHabla > 0f) tHabla -= dt;
            Rutear();
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.Vivo || m.Llego || !LoManejaLaIA(m)) continue;
                Mente b = De(m); b.Pasa(dt);
                if ((S.Tick + i) % CadaPensar == 0) Pensar(m, b);
                m.EntAntes = b.Ultima; m.Ent = Actuar(m, b, dt); m.Casilla = m.Ent.Casilla; b.Ultima = m.Ent;
            }
        }

        // ---------- lo que ve el grupo ----------
        void MirarMapa()
        {
            tiendas.Clear(); bancas.Clear(); juguetes.Clear(); rejas.Clear(); paradas.Clear();
            for (int i = 0; i < S.Interactuables.Count; i++)
            {
                Interactuable x = S.Interactuables[i]; if (x.Borrar) continue;
                switch (x.Tipo)
                {
                    case "banca": bancas.Add(x); paradas.Add(x); break;
                    case "tienda": tiendas.Add(x); paradas.Add(x); break;
                    case "cajero": case "pega": case "velaton": case "cargador": case "visita": juguetes.Add(x); paradas.Add(x); break;
                    case "refugio": case "apuesta": paradas.Add(x); break;
                    case "reja": case "sostener": case "puerta": rejas.Add(x); break;
                }
            }
        }
        /// <summary>Lo que se puede hacer con esa entidad (de ese tipo, si se dice), o null.</summary>
        Interactuable InterDe(int entidad, string tipo = null) { for (int i = 0; i < S.Interactuables.Count; i++) { Interactuable x = S.Interactuables[i]; if (x.Sigue == entidad && !x.Borrar && (tipo == null || x.Tipo == tipo)) return x; } return null; }

        void MirarGrupo()
        {
            humanos.Clear(); amenazas.Clear();
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Vivo && !m.Llego && !LoManejaLaIA(m)) humanos.Add(m); }
            for (int i = 0; i < S.Npcs.Count; i++) if (AsesorFichas.Amenaza(S.Npcs[i])) amenazas.Add(S.Npcs[i]);
            if (guia != null && (!guia.Vivo || guia.Llego || !LoManejaLaIA(guia) || guia.Mov.Estado == Estado.Caido && guia.Mov.T > 6f || De(guia).ADormir || !AndaSolo(guia))) guia = null;
            if (guia != null) return; float mejor = 1e9f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || !LoManejaLaIA(m) || !AndaSolo(m)) continue; Mente b = De(m); if (b.ADormir) continue;
                float d = b.C.Reaccion * 10f - b.C.Adelanto + (b.C.SaleTarde > 0f ? 30f : 0f) + (b.C.Directo ? 6f : 0f); if (d < mejor) { mejor = d; guia = m; }
            }
        }
        /// <summary>No tiene a un jugador cerca a quien seguir: anda por su cuenta con los demás sueltos.</summary>
        bool AndaSolo(Monito m)
        {
            Mente b = m.Mente as Mente; float d = b != null && b.Sigue != null && !LoManejaLaIA(b.Sigue) ? LejosDeTodos : DeVuelta;
            for (int i = 0; i < humanos.Count; i++) if (V2.Dist(humanos[i].Pos.XZ, m.Pos.XZ) < d) return false; return true;
        }

        // ---------- reparto: que no vayan todos a lo mismo ----------
        void Repartir()
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!LoManejaLaIA(m)) continue; Mente b = m.Mente as Mente; if (b == null) continue;
                Monito a = b.Rescata != 0 ? S.Buscar(b.Rescata) as Monito : null; if (a == null || !Botado(a) || a.CargadoPor != 0 || !m.EnPie) b.Rescata = 0;
                Npc n = b.Objetivo; if (n != null && (!AsesorFichas.Amenaza(n) || n.Objetivo == 0 || n.Objetivo == m.Id || !m.EnPie || V3.Dist(n.Pos, m.Pos) > 24f)) b.Objetivo = null;
            }
            for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (Botado(a) && a.CargadoPor == 0) BuscarRescate(a); else if (Cargable(a)) BuscarCargadores(a); }
            for (int i = 0; i < amenazas.Count; i++) BuscarDefensa(amenazas[i]);
        }
        /// <summary>Alguien lo puede parar todavía: sin vida o cabeceando.</summary>
        static bool Botado(Monito a) { return a.Mov.Estado == Estado.Caido || a.Mov.Estado == Estado.Durmiendo && !a.Llego; }
        void BuscarRescate(Monito a)
        {
            bool humano = !LoManejaLaIA(a), dormido = a.Mov.Estado == Estado.Durmiendo; Monito mejor = null; float mc = 1e9f; bool peligro = Cerca(a.Pos, 9f) != null;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m == a || !m.EnPie) continue; float d = V3.Dist(m.Pos, a.Pos);
                if (!LoManejaLaIA(m)) { if (d < 1.8f && m.Ent.Tiene(Boton.Usar)) return; continue; }      // ya lo está levantando una persona
                Mente b = De(m); if (b.Rescata == a.Id) return; if (b.Rescata != 0 || m.Mini != "" || m.Cargando != 0 || !PuedeMoverse(m)) continue;
                if (d / 4.8f + (dormido ? 1.7f : b.C.Demora + 2.5f) > a.TCaido) continue;                // no alcanza
                float c = d + b.C.Demora * 5f - b.C.Valentia * 8f + (peligro && b.C.Valentia < 0.4f ? 15f : 0f) + (b.MePersigue ? 20f : 0f) + (d > b.C.Rescate * (humano ? 1.6f : 1f) ? 45f : 0f);
                if (d < 90f && c < mc) { mc = c; mejor = m; }
            }
            if (mejor == null) return; Mente q = De(mejor); q.Rescata = a.Id; q.TDemora = dormido ? 0.2f : q.C.Demora * S.Azar.Entre(0.8f, 1.1f) * (humano && peligro ? 0.5f : 1f);
            Di(mejor, q, dormido ? S.Azar.Uno(Despierta) : q.C.Voy != "" ? q.C.Voy : S.Azar.Uno(VoyVoy), true);
        }
        static bool PuedeMoverse(Monito m) { return m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Aire || m.Mov.Estado == Estado.Trepando || m.Mov.Estado == Estado.Flop || m.Mov.Estado == Estado.Sentado; }
        void BuscarDefensa(Npc n)
        {
            Monito f = n.Objetivo != 0 ? S.Buscar(n.Objetivo) as Monito : null; bool jefa = n.Ficha.Clase == "jefa"; if (f == null || !f.Vivo || f.Llego || V3.Dist(n.Pos, f.Pos) > 14f) return;
            int faltan = !LoManejaLaIA(f) || f.Mov.Estado == Estado.Caido || jefa ? 2 : 1;
            for (int i = 0; i < S.Monitos.Count; i++) { Mente b = S.Monitos[i].Mente as Mente; if (b != null && b.Objetivo == n) faltan--; }
            while (faltan-- > 0)
            {
                Monito mejor = null; float mc = 1e9f;
                for (int i = 0; i < S.Monitos.Count; i++)
                {
                    Monito m = S.Monitos[i]; if (m == f || !m.EnPie || !LoManejaLaIA(m) || m.Mini != "" || m.Cargando != 0 || !PuedeMoverse(m)) continue; Mente b = De(m); float d = V3.Dist(m.Pos, n.Pos);
                    if (b.Objetivo != null || b.Rescata != 0 || b.Tarea == Tarea.Reja || b.C.Valentia < 0.3f || b.Ignora(-n.Id, S.Tiempo) || m.Vida < m.VidaMax * 0.3f || d > 10f + b.C.Valentia * 12f) continue;
                    float c = d - b.C.Valentia * 8f; if (c < mc) { mc = c; mejor = m; }
                }
                if (mejor == null) return; De(mejor).Objetivo = n;
            }
        }
        Npc Cerca(V3 p, float r) { Npc q = null; for (int i = 0; i < amenazas.Count; i++) { float d = V3.Dist(amenazas[i].Pos, p); if (d < r) { r = d; q = amenazas[i]; } } return q; }
    }
}
