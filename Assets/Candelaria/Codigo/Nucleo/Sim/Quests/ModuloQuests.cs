using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Las quests largas (Docs/QUESTS.md). Una sola ofrecida o activa a la vez por grupo: la primera no antes de los 90 s de la noche ni a menos de 80 m de la disco,
    /// y entre una y otra pasan 2 minutos y hay que moverse 150 m. Solo se ofrecen si hay al menos una persona jugando: la máquina sola no las busca.
    /// La vista se entera por el Efecto "quest|..." (el panel) y el Punto con A = AvisosQuest.Punto (la marca). Abre sus minijuegos con su propio MinisParadas.
    /// Avisa: "quest" (quien dijo que sí, txt = id), "quest_lista" / "quest_dejada" / "quest_perdida" (txt = id). Escucha todo lo que escuchen sus quests.
    /// </summary>
    public sealed class ModuloQuests : Modulo
    {
        public const float Primera = 90f, LejosDisco = 80f, Entre = 120f, Separa = 150f, TrasRetirar = 45f, Repite = 4f;
        public const int VecesPorNoche = 2;

        /// <summary>Las quests que existen. Para agregar una: su clase y una línea aquí (ver Docs/QUESTS.md).</summary>
        public static readonly List<Func<Quest>> Catalogo = new List<Func<Quest>> { () => new QuestTulita(), () => new QuestAfter(), () => new QuestMods(), () => new QuestVieja(), () => new QuestCobs(), () => new QuestMonje() };
        /// <summary>Segundos de fundido a negro de los que se quedan a dormir en una quest (lo mismo que donde una mina).</summary>
        public const float Fundido = 3f;

        /// <summary>La que se ofrece o se juega ahora, o null.</summary>
        public Quest Actual { get; private set; }
        public readonly List<Quest> Noche = new List<Quest>();
        /// <summary>Los minijuegos de las quests.</summary>
        public IMinijuegos Minis { get { return minis; } }
        /// <summary>Para pruebas: sin esperar la hora ni medir distancias.</summary>
        public bool SinReglas;

        sealed class Dormida { public Monito M; public string Donde = ""; public float T; }
        readonly List<Dormida> dormidas = new List<Dormida>(); readonly List<Auto> restos = new List<Auto>();
        MinisParadas minis; V2 disco, fin; bool hayDisco, hayFin; float tLibre;
        readonly Asiento[] aqui = new Asiento[Reglas.MaxJugadores]; bool marcaPuesta; string marcaTxt = ""; V3 marcaPos;          // la marca solo se manda cuando cambia o se corre 8 m (cada Punto suena en la pantalla), o al que llega

        protected override void AlConectar()
        {
            minis = new MinisParadas(S, EsMaquina);
            S.AlAviso += (c, q, t) => { if (S.Fase == Fase.Run && Actual != null) Actual.Aviso(c, q, t); };
            S.AlGolpear += (m, a) => { if (S.Fase == Fase.Run && Actual != null) Actual.Golpe(m, a); };
            S.AlTerminar += m => { if (S.Fase == Fase.Run && Actual != null && !m.Fantasma) Actual.Termino(m); };
        }
        bool EsMaquina(Monito m) { if (m.Jugador < 0) return true; Asiento a = S.Asientos[m.Jugador]; return a == null || a.EsBot || !a.Conectado; }
        public override void IniciarRun()
        {
            Limpiar(); Lugar d = S.Mundo.BuscarLugar("candelaria"); hayDisco = d != null; if (hayDisco) disco = d.Entrada; tLibre = Primera;
            foreach (Func<Quest> f in Catalogo) { Quest q = f(); q.Conectar(this, S); if (q.Preparar()) Noche.Add(q); } S.Azar.Barajar(Noche);
        }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { if (Actual != null) Actual.Cortar(); foreach (Quest q in Noche) q.Cortar(); Noche.Clear(); Actual = null; hayFin = false; marcaPuesta = false; marcaTxt = ""; for (int i = 0; i < aqui.Length; i++) aqui[i] = null; if (minis != null) minis.Limpiar(); dormidas.Clear(); restos.Clear(); }

        // ---------- lo que sigue aunque la quest ya se haya cerrado ----------
        /// <summary>
        /// Se queda a dormir donde lo invitó la quest: fundido a negro y, a los Fundido s, ahí termina su noche (Sala.Llegar con ese Donde). Lo lleva el módulo para que termine aunque la quest se cierre entremedio.
        /// grande y chico son los textos del fundido. False si no puede (no está de pie, va en auto, lo cargan) o todavía no tiene sueño (le avisa).
        /// </summary>
        public bool Dormir(Monito m, string donde, string grande, string chico)
        {
            Estado e = m.Mov.Estado; if (!m.EnPie || m.CargadoPor != 0 || e == Estado.EnAuto || e == Estado.Adentro || e == Estado.Trepando) return false;
            if (!S.PuedeDormir(m)) { S.Toast(m, "Todavía no tienes sueño. Da otra vuelta", 2); return false; }
            S.Soltar(m); if (minis.Abierto(m)) minis.Cerrar(m); m.Mini = ""; m.Mov.Vel = new V3(0, 0, 0); m.Mov.Estado = Estado.Adentro; m.Mov.T = 0f; S.Cine(m, "noche|" + Limpio(grande) + "|" + Limpio(chico), Fundido); dormidas.Add(new Dormida { M = m, Donde = donde }); return true;
        }
        /// <summary>El auto de una quest que ya se cerró: se borra cuando no lo esté mirando nadie.</summary>
        internal void Olvidar(Auto a) { if (!a.Borrar && !restos.Contains(a)) restos.Add(a); }
        void Pendientes(float dt)
        {
            for (int i = dormidas.Count - 1; i >= 0; i--) { Dormida d = dormidas[i]; d.T += dt; if (d.M.Mov.Estado != Estado.Adentro || d.M.Llego) { dormidas.RemoveAt(i); continue; } if (d.T < Fundido) continue; dormidas.RemoveAt(i); S.Llegar(d.M, d.Donde); }
            if (S.Tick % 30 == 11) for (int i = restos.Count - 1; i >= 0; i--) if (restos[i].Borrar || !Cerca(restos[i].Pos, 60f)) { restos[i].Borrar = true; restos.RemoveAt(i); }
        }

        /// <summary>Lejos de la disco (o de donde salieron, si el mapa no la tiene).</summary>
        public bool LejosDeLaDisco(V2 p) { return SinReglas || !hayDisco || V2.Dist(p, disco) >= LejosDisco; }
        /// <summary>Para pruebas y la consola: ofrece esa quest ahora mismo, si su gancho existe. Cierra la que hubiera.</summary>
        public bool Forzar(string id)
        {
            Quest q = Noche.Find(x => x.Id == id); if (q == null) { foreach (Func<Quest> f in Catalogo) { Quest x = f(); if (x.Id != id) continue; x.Conectar(this, S); if (!x.Preparar()) return false; Noche.Add(x); q = x; } if (q == null) return false; }
            if (Actual == q && q.Etapa == EstadoQuest.Ofrecida) return true;          // ya está ofrecida: no se arma dos veces
            if (Actual != null && Actual != q) { Actual.Cerrar(EstadoQuest.Dejada, ""); Soltar(); } V3 p; if (!q.Buscar(out p)) return false; Actual = q; q.Ofrecer(p); Mandar(-1); return true;
        }
        public Quest Buscar(string id) { return Noche.Find(x => x.Id == id); }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            if (S.Fase != Fase.Run) return; minis.Tick(dt); Pendientes(dt); Recibir(); if (!hayDisco && S.Tick < 3 && S.Monitos.Count > 0) { disco = S.Monitos[0].Mov.Pos.XZ; hayDisco = true; }
            if (Actual == null) { if (S.Tick % 15 == 0) Elegir(); return; }
            Quest a = Actual; a.Tick(dt);
            if (a == Actual && (a.Etapa == EstadoQuest.Ofrecida || a.Etapa == EstadoQuest.Activa)) Vigilar(a);
            if (a.Sucio || S.Tick % (int)(Repite * Reglas.Hz) == 0) { a.Sucio = false; Mandar(-1); }
            if (a.Etapa != EstadoQuest.Ofrecida && a.Etapa != EstadoQuest.Activa) Soltar();
        }
        public override void AlMover(Monito m, ref ParamMov p) { if (Actual != null && Actual.Etapa == EstadoQuest.Activa) Actual.AlMover(m, ref p); }
        public override float AlDanar(Cuerpo victima, Entidad quien, float dano, string causa) { Npc n = victima as Npc; return n != null && n.Mente is Quest && !n.Hostil ? 0f : dano; }

        /// <summary>Ya pasó el rato y hay dónde: ofrece la primera que calce.</summary>
        void Elegir()
        {
            if (!SinReglas && S.TFase < tLibre || !HayGente()) return;
            foreach (Quest q in Noche)
            {
                if (q.Ofrecida >= VecesPorNoche || q.Jugada) continue; V3 p; if (!q.Buscar(out p)) continue;
                if (!SinReglas && (!LejosDeLaDisco(p.XZ) || hayFin && V2.Dist(p.XZ, fin) < Separa)) continue; Actual = q; q.Ofrecer(p); Mandar(-1); return;
            }
        }
        /// <summary>Hay una persona en pie (para ofrecer) o al menos con la noche todavía abierta (para seguir: dormitando cuenta).</summary>
        bool HayGente(bool enPie = true) { foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && !m.Fantasma && (enPie ? m.EnPie : m.Vivo && !m.Llego) && !EsMaquina(m)) return true; return false; }
        /// <summary>Nadie dijo que sí, o la dejaron botada: se va y libera el cupo.</summary>
        void Vigilar(Quest a)
        {
            if (S.Tick % 15 != 0) return; bool gente = HayGente(a.Etapa == EstadoQuest.Ofrecida);
            if (a.Etapa == EstadoQuest.Ofrecida) { if (!gente || S.Tiempo - a.TEstado > a.Espera || !Cerca(a.Gancho, 90f)) a.Cerrar(EstadoQuest.Dejada, ""); return; }
            if (!gente) { a.Cerrar(EstadoQuest.Dejada, ""); return; }
            if (S.Tiempo - a.TAvance > a.Paciencia && !Cerca(a.ConMarca ? a.Donde : a.Gancho, 50f)) a.Cerrar(EstadoQuest.Dejada, a.Titulo + ": quedó a medias. Lo que sacaron, sacado está");
        }
        bool Cerca(V3 p, float r) { foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && !m.Fantasma && m.EnPie && V3.Dist(m.Pos, p) < r) return true; return false; }
        void Soltar()
        {
            Quest a = Actual; if (a == null) return; Actual = null; bool nunca = a.Paso == 0 && a.Metidos.Count == 0;
            tLibre = S.TFase + (nunca ? TrasRetirar : Entre); if (!nunca) { fin = Centro(a); hayFin = true; } Mandar(-1);
        }
        /// <summary>Dónde terminó: donde anda la gente que estaba metida, o la última marca.</summary>
        V2 Centro(Quest a) { V2 s = new V2(0, 0); int n = 0; foreach (Monito m in a.Metidos) if (!m.Fantasma && m.Vivo) { s = s + m.Pos.XZ; n++; } return n > 0 ? s * (1f / n) : a.ConMarca ? a.Donde.XZ : a.Gancho.XZ; }

        // ---------- lo que se ve ----------
        /// <summary>Al que acaba de conectarse se le cuenta la quest que va, con su marca.</summary>
        void Recibir()
        {
            for (int i = 0; i < aqui.Length; i++) { Asiento a = S.Asientos[i]; if (a != null && !a.Conectado) a = null; if (a == aqui[i]) continue; aqui[i] = a; if (a != null && Actual != null && S.TFase > 1f) Mandar(i); }
        }
        /// <summary>El panel de la quest y su marca, para todos (o para el que acaba de llegar).</summary>
        void Mandar(int para)
        {
            Quest a = Actual; if (a == null) return; bool vive = a.Etapa == EstadoQuest.Ofrecida || a.Etapa == EstadoQuest.Activa; int paso = Math.Min(a.Paso, a.Pasos.Length - 1);
            string que = a.Etapa == EstadoQuest.Ofrecida ? (a.Que != "" ? a.Que : "Alguien te ofrece algo. Acércate") : a.Que;
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosQuest.Quest + "|" + a.Id + "|" + a.Titulo + "|" + Limpio(que) + "|" + (a.Etapa == EstadoQuest.Lista ? a.Pasos.Length : a.Paso) + "|" + a.Pasos.Length + "|" + (vive && a.ConMarca ? "1" : "0") + "|" + Limpio(a.Pasos[paso]), A = (int)a.Etapa, N = Math.Max(0f, a.Reloj), Pos = a.ConMarca ? a.Donde : a.Gancho, Para = para });
            bool hay = vive && (a.ConMarca || a.Etapa == EstadoQuest.Ofrecida); string txt = hay ? Limpio(a.Titulo + ": " + a.Pasos[paso]) : ""; V3 pos = a.ConMarca ? a.Donde : a.Gancho;
            if (para < 0) { if (hay == marcaPuesta && txt == marcaTxt && (!hay || V3.Dist(pos, marcaPos) < 8f)) return; marcaPuesta = hay; marcaTxt = txt; marcaPos = pos; } else if (!hay) return;
            S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = AvisosQuest.Punto, B = hay ? 1 : 0, Txt = txt, Pos = pos, N = 0f, Para = para });
        }
        static string Limpio(string s) { return string.IsNullOrEmpty(s) ? "" : s.Replace('|', '/'); }
    }
}
