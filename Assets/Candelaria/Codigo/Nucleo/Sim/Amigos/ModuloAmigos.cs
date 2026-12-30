using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Maneja a los monitos sin jugador escribiendo Monito.Ent, o sea lo mismo que podría apretar una persona.
    /// Cada amigo PIENSA 6 veces por segundo (por turnos) y ACTÚA en cada tick. A lo más se calcula una ruta por tick entre todos.
    /// Partes: este archivo (grupo y reparto de roles), Decidir (qué hacer), Caminar (cómo llegar), Hablar (globos y bots del lobby).
    /// </summary>
    public sealed partial class ModuloAmigos : Modulo
    {
        const int CadaPensar = 5, CadaGrupo = 6, CadaMapa = 30;
        const float LejosDeTodos = 140f;                                 // si el jugador está más lejos que esto y la casa queda antes, parten solos

        /// <summary>Quién decide si conviene usar el poder. Si nadie lo pone, se busca un módulo que implemente IAsesorPoder y si no, AsesorFichas.</summary>
        public IAsesorPoder Asesor;

        // lo que ve el grupo, se refresca cada CadaGrupo ticks
        readonly List<Monito> humanos = new List<Monito>(); readonly List<Npc> amenazas = new List<Npc>();
        readonly List<Interactuable> tiendas = new List<Interactuable>(), bancas = new List<Interactuable>(), juguetes = new List<Interactuable>(), enReja = new List<Interactuable>();
        Monito guia; Interactuable llaves, puerta; int abre, ayuda; float tSinAbrir, tEnReja;
        bool hayCasa, abierta; CasaAmigo casa; int casaIdx = -1;

        protected override void AlConectar() { S.AlMensaje += Oir; S.AlCaer += AlCaer; S.AlGolpear += AlGolpear; S.AlAviso += AlAviso; }
        public override void IniciarRun()
        {
            if (Asesor == null) Asesor = S.Mod<IAsesorPoder>() ?? new AsesorFichas(S);
            Olvidar();
        }
        public override void TerminarRun() { Olvidar(); }
        void Olvidar()
        {
            humanos.Clear(); amenazas.Clear(); tiendas.Clear(); bancas.Clear(); juguetes.Clear(); enReja.Clear(); guia = null; llaves = puerta = null; abre = ayuda = 0; tSinAbrir = tEnReja = 0f; hayCasa = abierta = false; casa = null; casaIdx = -1; tHabla = 4f; turnoRuta = 0;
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
            b.TCallado = S.Azar.Entre(2f, b.C.HablaCada); b.TPajareo = S.Azar.Entre(8f, 25f); b.TArranque = S.TFase < 3f ? b.C.SaleTarde : 0f; m.Mente = b; return b;
        }

        public override void Tick(float dt)
        {
            if (S.Tick % CadaMapa == 0 || casaIdx != S.Run.CasaDestino) MirarMapa();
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
            casaIdx = S.Run.CasaDestino; hayCasa = casaIdx >= 0 && casaIdx < S.Mundo.Casas.Count; casa = hayCasa ? S.Mundo.Casas[casaIdx] : null;
            tiendas.Clear(); bancas.Clear(); juguetes.Clear(); enReja.Clear(); llaves = puerta = null;
            for (int i = 0; i < S.Interactuables.Count; i++)
            {
                Interactuable x = S.Interactuables[i]; if (x.Borrar) continue; string t = x.Tipo;
                switch (t)
                {
                    case "llaves": llaves = x; break;
                    case "banca": bancas.Add(x); break;
                    case "tienda": tiendas.Add(x); break;
                    case "cajero": case "pega": case "velaton": case "cargador": juguetes.Add(x); break;
                    case "puerta": if (hayCasa && V2.Dist(x.Pos.XZ, casa.Entrada) < 2.5f) puerta = x; break;
                    case "reja": case "sostener": if (hayCasa && V2.Dist(x.Pos.XZ, casa.Reja) < 4f) enReja.Add(x); break;
                }
            }
            // las llaves pueden ser un objeto botado: su interactuable lo sigue
            for (int i = 0; i < S.Objetos.Count && llaves == null; i++) if (S.Objetos[i].Tipo == TipoObjeto.Llaves) llaves = InterDe(S.Objetos[i].Id);
        }
        /// <summary>Lo que se puede hacer con esa entidad (de ese tipo, si se dice), o null.</summary>
        Interactuable InterDe(int entidad, string tipo = null) { for (int i = 0; i < S.Interactuables.Count; i++) { Interactuable x = S.Interactuables[i]; if (x.Sigue == entidad && !x.Borrar && (tipo == null || x.Tipo == tipo)) return x; } return null; }

        void MirarGrupo()
        {
            humanos.Clear(); amenazas.Clear();
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Vivo && !m.Llego && !LoManejaLaIA(m)) humanos.Add(m); }
            for (int i = 0; i < S.Npcs.Count; i++) if (AsesorFichas.Amenaza(S.Npcs[i])) amenazas.Add(S.Npcs[i]);
            abierta = hayCasa && S.Mundo.RejaAbierta(casaIdx);
            if (guia != null && (!guia.Vivo || guia.Llego || !LoManejaLaIA(guia) || guia.Mov.Estado == Estado.Caido && guia.Mov.T > 6f || !AndaSolo(guia))) guia = null;
            if (guia != null) return; float mejor = 1e9f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || !LoManejaLaIA(m) || !AndaSolo(m)) continue; Caracter c = De(m).C;
                float d = (hayCasa ? V2.Dist(m.Pos.XZ, casa.Reja) : 0f) - c.Adelanto * 3f + c.Reaccion * 10f + (c.SaleTarde > 0f ? 30f : 0f); if (d < mejor) { mejor = d; guia = m; }
            }
        }
        /// <summary>No tiene a un jugador cerca a quien seguir: va por su cuenta a la casa con los demás sueltos.</summary>
        bool AndaSolo(Monito m)
        {
            if (humanos.Count == 0) return true; if (!hayCasa) return false; float d = 1e9f;
            for (int i = 0; i < humanos.Count; i++) d = Math.Min(d, V2.Dist(humanos[i].Pos.XZ, m.Pos.XZ));
            return d > LejosDeTodos && V2.Dist(casa.Reja, m.Pos.XZ) < d;
        }

        // ---------- reparto: que no vayan todos a lo mismo ----------
        void Repartir()
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!LoManejaLaIA(m)) continue; Mente b = m.Mente as Mente; if (b == null) continue;
                Monito a = b.Rescata != 0 ? S.Buscar(b.Rescata) as Monito : null; if (a == null || a.Mov.Estado != Estado.Caido || a.CargadoPor != 0 || !m.EnPie) b.Rescata = 0;
                Npc n = b.Objetivo; if (n != null && (!AsesorFichas.Amenaza(n) || n.Objetivo == 0 || n.Objetivo == m.Id || !m.EnPie || V3.Dist(n.Pos, m.Pos) > 24f)) b.Objetivo = null;
            }
            for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a.Mov.Estado == Estado.Caido && a.CargadoPor == 0) BuscarRescate(a); }
            for (int i = 0; i < amenazas.Count; i++) BuscarDefensa(amenazas[i]);
            RepartirReja();
        }
        void BuscarRescate(Monito a)
        {
            bool humano = !LoManejaLaIA(a); Monito mejor = null; float mc = 1e9f; bool peligro = Cerca(a.Pos, 9f) != null;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m == a || !m.EnPie) continue; float d = V3.Dist(m.Pos, a.Pos);
                if (!LoManejaLaIA(m)) { if (d < 1.8f && m.Ent.Tiene(Boton.Usar)) return; continue; }      // ya lo está levantando una persona
                Mente b = De(m); if (b.Rescata == a.Id) return; if (b.Rescata != 0 || m.Mini != "" || m.Cargando != 0 || !PuedeMoverse(m)) continue;
                if (d / 4.8f + b.C.Demora + 2.5f > a.TCaido) continue;                                   // no alcanza
                float c = d + b.C.Demora * 5f - b.C.Valentia * 8f + (peligro && b.C.Valentia < 0.4f ? 15f : 0f) + (b.MePersigue ? 20f : 0f) + (d > b.C.Rescate * (humano ? 1.6f : 1f) ? 45f : 0f);
                if (d < 90f && c < mc) { mc = c; mejor = m; }
            }
            if (mejor == null) return; Mente q = De(mejor); q.Rescata = a.Id; q.TDemora = q.C.Demora * S.Azar.Entre(0.8f, 1.1f) * (humano && peligro ? 0.5f : 1f);
            Di(mejor, q, q.C.Voy != "" ? q.C.Voy : S.Azar.Uno(VoyVoy), true);
        }
        static bool PuedeMoverse(Monito m) { return m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Aire || m.Mov.Estado == Estado.Trepando || m.Mov.Estado == Estado.Flop || m.Mov.Estado == Estado.Sentado; }
        void BuscarDefensa(Npc n)
        {
            Monito f = n.Objetivo != 0 ? S.Buscar(n.Objetivo) as Monito : null; bool enReja = hayCasa && !abierta && n.Ficha.Clase == "jefa" && V2.Dist(n.Pos.XZ, casa.Reja) < 9f;
            if (f == null || !f.Vivo || f.Llego || !enReja && V3.Dist(n.Pos, f.Pos) > 14f) return;
            int faltan = !LoManejaLaIA(f) || f.Mov.Estado == Estado.Caido || enReja ? 2 : 1;
            for (int i = 0; i < S.Monitos.Count; i++) { Mente b = S.Monitos[i].Mente as Mente; if (b != null && b.Objetivo == n) faltan--; }
            while (faltan-- > 0)
            {
                Monito mejor = null; float mc = 1e9f;
                for (int i = 0; i < S.Monitos.Count; i++)
                {
                    Monito m = S.Monitos[i]; if (m == f || !m.EnPie || !LoManejaLaIA(m) || m.Mini != "" || m.Id == abre || !PuedeMoverse(m)) continue; Mente b = De(m); float d = V3.Dist(m.Pos, n.Pos);
                    if (b.Objetivo != null || b.Rescata != 0 || b.C.Valentia < 0.3f || b.Ignora(-n.Id, S.Tiempo) || m.Vida < m.VidaMax * 0.3f || d > 10f + b.C.Valentia * 12f) continue;
                    float c = d - b.C.Valentia * 8f; if (c < mc) { mc = c; mejor = m; }
                }
                if (mejor == null) return; De(mejor).Objetivo = n;
            }
        }
        /// <summary>Uno abre, otro ayuda y el resto aguanta. Si hay un jugador al lado de la reja se le da la oportunidad primero.</summary>
        void RepartirReja()
        {
            const float dt = CadaGrupo * Reglas.Dt; abre = ayuda = 0; if (!hayCasa || abierta) { tSinAbrir = tEnReja = 0f; return; }
            bool alguien = false, humanoCerca = false;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie) continue; float d = V2.Dist(m.Pos.XZ, casa.Reja); if (d > 8f) continue; alguien = true;
                if (!LoManejaLaIA(m)) humanoCerca = true; if (m.Mini != "" || m.Usando > 0 && d < 5f && EsDeLaReja(m.Usando)) { if (abre == 0) abre = m.Id; else ayuda = m.Id; }
            }
            if (!alguien) { tSinAbrir = 0f; return; } tEnReja += dt; tSinAbrir = abre != 0 ? 0f : tSinAbrir + dt;
            if (abre == 0 && (!humanoCerca || tSinAbrir > 9f)) abre = MejorPara(0);
            if (abre != 0 && ayuda == 0 && enReja.Count > 1) ayuda = MejorPara(abre);
        }
        bool EsDeLaReja(int inter) { for (int i = 0; i < enReja.Count; i++) if (enReja[i].Id == inter) return true; return false; }
        int MejorPara(int menos)
        {
            int r = 0; float mc = 1e9f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Id == menos || !m.EnPie || !LoManejaLaIA(m) || !PuedeMoverse(m)) continue; Mente b = De(m); float d = V2.Dist(m.Pos.XZ, casa.Reja); if (d > 16f || b.Rescata != 0) continue;
                float c = d - (m.ConLlaves ? 40f : 0f) - b.C.Mano * 10f + m.Curadera * 0.06f + b.Fallos * 4f - (b.Tarea == Tarea.Reja ? 6f : 0f); if (c < mc) { mc = c; r = m.Id; }
            }
            return r;
        }
        Npc Cerca(V3 p, float r) { Npc q = null; for (int i = 0; i < amenazas.Count; i++) { float d = V3.Dist(amenazas[i].Pos, p); if (d < r) { r = d; q = amenazas[i]; } } return q; }
    }
}
