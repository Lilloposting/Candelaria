using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Rejas, minijuego, muros y entrada a la casa.</summary>
    public sealed partial class ModuloReja
    {
        const float DuraAbierta = 30f, AlcanceMini = 3f, EsperaIA = 4f;

        sealed class Puerta
        {
            public int I; public string Txt = "", TxtEntrar = ""; public CasaAmigo Casa; public V2 Adentro; public V3 Pos; public bool Destino, Llamo, YaCedio, JefaDentro;
            public Interactuable Sostener;
            public Monito Quien; public int Slot, Avance, Ganadas, UltimaA, Semilla, Sostienen; public bool ConLlaves;
            public float Dif, TMini, TEspera, TAbierta;
        }

        readonly List<Puerta> puertas = new List<Puerta>();       // la primera es la del destino

        void Registrar(int i, bool destino)
        {
            CasaAmigo c = S.Mundo.Casas[i]; V2 a = c.Entrada - c.Reja; a = a.Largo2 > 0.5f ? a.Normal : -Mate.Dir(c.RumboReja);
            Puerta p = new Puerta { I = i, Txt = i.ToString(), Casa = c, Adentro = a, Destino = destino, TxtEntrar = destino ? "Entrar donde " + NombreDueno(c) : "Entrar a mi casa", Pos = c.Reja.Con(S.Mundo.Suelo(c.Reja.X, c.Reja.Z, 3f)) };
            puertas.Add(p);
            S.Interactua("reja", p.Pos, 2.2f, 0.5f, m => TextoReja(p, m), m => UsarReja(p, m)).LugarId = c.Id;
            p.Sostener = S.Interactua("sostener", p.Pos, 2.4f, 60f, m => p.Quien != null && p.Quien != m ? "Mantén para sostener la reja" : null, m => { }); p.Sostener.LugarId = c.Id;
            Interactuable e = S.Interactua("puerta", c.Entrada.Con(S.Mundo.Suelo(c.Entrada.X, c.Entrada.Z, 3f)), 2f, 0f, m => Puede(p, m) ? p.TxtEntrar : null, m => Entrar(p, m)); e.LugarId = c.Id; e.Prioridad = 1;
        }
        /// <summary>El destino es de todos; las demas casas, solo de su dueño.</summary>
        static bool Puede(Puerta p, Monito m) { return p.Destino || EsCasaDe(p.Casa, m.Ficha.Id); }
        static bool Dentro(Puerta p, V2 q) { return V2.Punto(q - p.Casa.Reja, p.Adentro) > 0.3f && V2.Dist(q, p.Casa.Pos) < Math.Max(p.Casa.Tam.X, p.Casa.Tam.Z) * 0.5f + 14f; }
        void PonerReja(Puerta p, int e) { rejas[p.I] = (byte)e; S.Emitir(new Evento { Tipo = TipoEvento.Reja, A = p.I, N = e, Pos = p.Pos, Para = -1 }); }
        bool HayLlaves(Puerta p)
        {
            if (!p.Destino || llavesAdentro) return true;                              // las de su casa cada uno las lleva puestas
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.ConLlaves && m.EnPie && V3.Dist(m.Pos, p.Pos) < 7f) return true; }
            return false;
        }
        void LlamarJefa(Puerta p, Monito m) { if (p.Llamo) return; p.Llamo = true; S.Aviso("llamar_jefa", m, p.Txt); }
        void Ruido(Monito m, string radio) { S.Aviso("ruido", m, radio); }

        string TextoReja(Puerta p, Monito m)
        {
            if (!Puede(p, m)) return null;
            if (rejas[p.I] == 2) return Dentro(p, m.Pos.XZ) ? "Cerrar la reja" : null;
            if (p.Quien != null) return null;
            return HayLlaves(p) ? "Abrir la reja" : "Forzar la reja sin llaves";
        }
        void UsarReja(Puerta p, Monito m)
        {
            if (rejas[p.I] == 2) { if (Despejada(p)) Cerrar(p, m); else S.Toast(m, "Hay alguien en la pasada", 2); return; }
            if (p.Quien != null || m.Mini != "") return;
            p.Quien = m; p.Slot = m.Jugador; p.ConLlaves = HayLlaves(p); p.Ganadas = p.UltimaA = p.Sostienen = 0; p.TMini = p.TEspera = 0f; p.Semilla = S.Azar.Entre(1, 1 << 27); m.Mini = MiniReja.Tipo;
            PonerReja(p, 1); LlamarJefa(p, m); S.Aviso("abriendo_reja", m, p.Txt); MandarMini(p);
        }

        // ---------- minijuego ----------
        float CalcularDif(Puerta p) { return MiniReja.Dificultad(p.ConLlaves, p.Quien.Curadera, p.Quien.Ficha.Suerte, p.Sostienen, JefaCerca(p, 10f), (S.Run.Mods & Modificador.Lluvia) != 0, p.YaCedio); }
        static int Faltan(Puerta p) { return Math.Max(1, MiniReja.Rondas(p.Dif) - p.Avance); }
        /// <summary>Abre el minijuego o, si ya esta abierto, le pone al dia la dificultad y las rondas.</summary>
        void MandarMini(Puerta p)
        {
            p.Dif = CalcularDif(p); if (p.Slot < 0) return;
            S.Emitir(new Evento { Tipo = TipoEvento.Mini, Txt = MiniReja.Tipo, A = p.I, N = p.Dif, B = MiniReja.Empacar(p.Semilla, Faltan(p)), Pos = p.Pos, Para = p.Slot });
        }
        void SoltarMini(Puerta p, bool gano)
        {
            Monito m = p.Quien; p.Quien = null; if (m.Mini == MiniReja.Tipo) m.Mini = "";
            if (p.Slot >= 0) S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Txt = MiniReja.Tipo, N = gano ? 1f : 0f, Para = p.Slot });
            if (!gano) PonerReja(p, 0);
        }
        /// <summary>
        /// Mensaje mini("reja", A aciertos que lleva, N): 0.5 acierto, 1 acierto y cree que gano, 0 fallo, -1 lo solto sin castigo.
        /// La sala lleva su propia cuenta: cada acierto vale uno, nunca mas rapido que MinRonda, y solo ella decide cuando abre.
        /// </summary>
        void Recibir(int slot, MensajeCliente x)
        {
            if (S.Fase != Fase.Run) return; Monito m = S.MonitoDe(slot); if (m == null) return;
            if (x.Tipo == "fantasma") { AccionFantasma(slot, m, x.Txt); return; }
            if (x.Tipo == "chat" || x.Tipo == "frase") { De(m).Mensajes++; return; }
            if (x.Tipo != "mini" || x.Txt != MiniReja.Tipo) return;
            Puerta p = null; for (int i = 0; i < puertas.Count; i++) if (puertas[i].Quien == m) p = puertas[i];
            if (p == null) return;
            if (x.N < 0f) { SoltarMini(p, false); return; }
            if (x.N < 0.25f) { Fallo(p); return; }
            bool cree = x.N > 0.75f, repite = cree && x.A == p.UltimaA; p.UltimaA = x.A;        // unos mandan el ultimo acierto y despues "gane": es el mismo
            bool vale = !repite && p.TMini + 0.05f >= MiniReja.MinRonda * (p.Ganadas + 1); if (vale) Acierto(p);
            if (p.Quien != null && (cree || !vale)) MandarMini(p);                      // le falta o va muy rapido: se le recuerda como va
        }
        void Acierto(Puerta p)
        {
            Monito m = p.Quien; p.Ganadas++; p.Avance++; p.TEspera = 0f; S.Sonido("reja_acierto", p.Pos);
            if (p.Avance >= MiniReja.Rondas(p.Dif)) Abrir(p, m);
        }
        void Fallo(Puerta p)
        {
            Monito m = p.Quien; De(m).Fallos++; if (!p.ConLlaves && p.Avance > 0) p.Avance--;      // con llaves no se pierde lo avanzado
            SoltarMini(p, false); S.Sonido("reja_falla", p.Pos, 1f, 60f); S.Visual("chispas", p.Pos, 1f, m.Id); S.Toast(m, "Se te resbaló la chapa", 2); Ruido(m, "30"); S.Aviso("fallo_reja", m, p.Txt);
        }
        void Abrir(Puerta p, Monito m)
        {
            SoltarMini(p, true); p.Avance = 0; p.YaCedio = true; p.TAbierta = 0f; p.JefaDentro = JefaAdentro(p); PonerReja(p, 2); S.Mundo.AbrirReja(p.I, true); De(m).Abrio++;
            S.Sonido("reja_abre", p.Pos, 1f, 70f); S.Visual("confeti", p.Pos, 2f, m.Id); S.DecirUna(m, m.Ficha.FrasesReja, 60f); S.Toast(-1, m.Ficha.Nombre + " abrió la reja: ¡adentro!", 1); S.Aviso("abrio_reja", m, p.Txt);
        }
        void Cerrar(Puerta p, Monito quien)
        {
            S.Mundo.AbrirReja(p.I, false); p.TAbierta = 0f; PonerReja(p, 0); S.Sonido("reja_cierra", p.Pos, 1f, 60f); S.Aviso("cerro_reja", quien, p.Txt); if (quien == null) return;
            int afuera = 0; foreach (Monito o in S.Monitos) if (o.Vivo && !o.Llego && !Dentro(p, o.Pos.XZ)) afuera++;
            Cuenta c = De(quien); if (p.Destino && afuera > c.DejoAfuera) c.DejoAfuera = afuera;
            if (p.Destino && afuera > 0) S.Toast(-1, quien.Ficha.Nombre + " cerró la reja con gente afuera", 2);
        }
        /// <summary>Aviso "jefa_cierra" (quien = la jefa, txt = cuanto baja el avance, 0..100): tranca la reja que tiene mas cerca.</summary>
        void PortazoDeJefa(Entidad jefa, string txt)
        {
            Puerta p = null; float md = 8f; for (int i = 0; i < puertas.Count; i++) { float d = V3.Dist(puertas[i].Pos, jefa.Pos); if (d < md) { md = d; p = puertas[i]; } }
            if (p == null) return; float baja; if (!Numero(txt, out baja)) baja = 50f;
            p.Avance = Math.Max(0, p.Avance - (int)Math.Ceiling(baja * 0.01f * (HayLlaves(p) ? 3 : 5)));
            if (p.Quien != null) SoltarMini(p, false); if (rejas[p.I] == 2) p.TAbierta = DuraAbierta;        // se cierra apenas nadie este parado en la pasada
            S.Toast(-1, "La jefa trancó la reja", 2);
        }

        void TickPuerta(Puerta p, float dt)
        {
            if (p.Quien != null) { TickMini(p, dt); return; }
            if (rejas[p.I] != 2) return;
            p.TAbierta += dt; bool jefa = JefaAdentro(p);
            if (jefa && !p.JefaDentro) { p.TAbierta = DuraAbierta; S.Toast(-1, "¡Entró la jefa! La reja se cierra sola", 2); }      // solo cuando cruza: si quedo encerrada, abrirle no es trampa
            p.JefaDentro = jefa; if (p.TAbierta >= DuraAbierta && Despejada(p)) { Cerrar(p, null); S.Toast(-1, "La reja se cerró", 2); }
        }
        void TickMini(Puerta p, float dt)
        {
            Monito m = p.Quien; Estado e = m.Mov.Estado;
            if (m.Mini != MiniReja.Tipo || !m.EnPie || e != Estado.DePie && e != Estado.Aire || V3.Dist(m.Mov.Pos, p.Pos) > AlcanceMini) { SoltarMini(p, false); return; }
            p.TMini += dt; p.TEspera += dt;
            int s = 0; for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Usando == p.Sostener.Id && S.Monitos[i].TUsando > 0.2f) s++;
            if (m.Jugador != p.Slot) { p.Slot = m.Jugador; p.Ganadas = p.UltimaA = 0; p.TMini = p.TEspera = 0f; MandarMini(p); }      // cambio de manos: lo tomo un jugador o quedo en la IA
            if (s != p.Sostienen) { p.Sostienen = s; MandarMini(p); }
            if (p.Slot >= 0) { if (p.TEspera > MiniReja.MaxEspera) SoltarMini(p, false); return; }
            if (p.TEspera < EsperaIA) return; p.TEspera = EsperaIA - 1.5f;             // la IA manda sus mensajes como un jugador; si se queda pegada, la sala tira el dado por ella
            if (S.Azar.Prob(MiniReja.ProbIA(p.Dif))) Acierto(p); else Fallo(p);
        }
        static bool EsJefa(Npc n) { return !n.Borrar && n.Ficha.Clase == "jefa"; }
        bool JefaCerca(Puerta p, float radio) { for (int i = 0; i < S.Npcs.Count; i++) if (EsJefa(S.Npcs[i]) && V3.Dist(S.Npcs[i].Pos, p.Pos) < radio) return true; return false; }
        bool JefaAdentro(Puerta p) { for (int i = 0; i < S.Npcs.Count; i++) if (EsJefa(S.Npcs[i]) && V2.Punto(S.Npcs[i].Pos.XZ - p.Casa.Reja, p.Adentro) > 1.2f && Dentro(p, S.Npcs[i].Pos.XZ)) return true; return false; }
        /// <summary>Nadie parado justo en la reja: no se cierra encima de un cuerpo.</summary>
        bool Despejada(Puerta p)
        {
            for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Vivo && !S.Monitos[i].Llego && V2.Dist(S.Monitos[i].Pos.XZ, p.Casa.Reja) < 1.1f) return false;
            for (int i = 0; i < S.Npcs.Count; i++) if (V2.Dist(S.Npcs[i].Pos.XZ, p.Casa.Reja) < S.Npcs[i].Radio + 0.7f) return false;
            return true;
        }

        // ---------- entrar ----------
        void Entrar(Puerta p, Monito m)
        {
            if (m.Llego || !m.Vivo || !Puede(p, m)) return; Monito c = m.Cargando != 0 ? S.Buscar(m.Cargando) as Monito : null;
            if (c != null) { m.Rescates++; DejarPasar(p, c); }
            if (!p.Destino) { De(m).SuCasa = 1; S.Toast(-1, m.Ficha.Nombre + " se fue a su casa", 0); }
            DejarPasar(p, m);
        }
        void DejarPasar(Puerta p, Monito m)
        {
            if (m.ConLlaves) { if (p.Destino) llavesAdentro = true; else BotarLlaves(m); }        // si entra a otra casa, las tira por la reja
            S.Llegar(m);
        }
        /// <summary>Un caido que alcanza la puerta arrastrandose tambien llega.</summary>
        bool Arrastrado(Monito m)
        {
            if (m.CargadoPor != 0) return false;
            for (int i = 0; i < puertas.Count; i++) if (Puede(puertas[i], m) && V2.Dist(m.Pos.XZ, puertas[i].Casa.Entrada) < 1.6f) { Entrar(puertas[i], m); return true; }
            return false;
        }

        // ---------- muros ----------
        /// <summary>Trepar mete ruido; cerca de una reja llama a la jefa, y curado se cae mal.</summary>
        void Trepar(Cuenta c)
        {
            Monito m = c.M; bool t = m.Mov.Estado == Estado.Trepando;
            if (t && !c.Trepando) { S.Sonido("trepar", m.Mov.Pos); Ruido(m, "14"); }
            if (!t && c.Trepando && m.Mov.Estado == Estado.Aire && m.Mov.Vel.Y > 1f)
            {
                c.Muros++; c.EnElAire = true;
                for (int i = 0; i < puertas.Count; i++) if (V2.Dist(m.Mov.Pos.XZ, puertas[i].Casa.Pos) < 30f) { S.Sonido("vidrio", m.Mov.Pos, 0.7f); Ruido(m, "35"); LlamarJefa(puertas[i], m); break; }
            }
            c.Trepando = t; if (!c.EnElAire || !m.Mov.EnSuelo) return;
            c.EnElAire = false; if (!m.EnPie || !S.Azar.Prob((m.Curadera - 30f) / 60f)) return;
            S.Sonido("caida", m.Mov.Pos); S.Danar(m, null, S.Azar.Entre(4f, 10f), "se cayó del muro"); if (m.EnPie) S.Flop(m, Mate.Dir(m.Mov.Rumbo).Con(1f), 1.3f);
        }
    }
}
