using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Dónde amaneció cada uno, qué final le tocó y cuántas estrellas sacó el grupo. También hace andar el recuerdo que cada uno trajo de otra noche (ModuloFinales.Recuerdos.cs).
    /// Los finales se avisan dos veces: al dormirse (N = 0, todavía lo pueden despertar o llevar a otra parte) y al acabar la noche (N = 1, esos cuentan).
    /// </summary>
    public sealed partial class ModuloFinales : Modulo
    {
        /// <summary>Lo que se anota de cada amigo durante la noche.</summary>
        sealed class Cuenta
        {
            public Monito M; public string R = ""; public int Usos, Monjes, BotadasAntes; public bool Sifilis, Jefa, Historica, Rio; public float SuenoAntes, Colchon, TBistec = -1f, TBanca = -1f; public string PesteAntes = "";
            public readonly List<string> Tiendas = new List<string>(); public readonly List<int> Golpeados = new List<int>();
        }
        /// <summary>El resultado del grupo, para la pantalla final y el simulador.</summary>
        public sealed class Noche { public int Puntos, Personas, Estrellas, Bonos; public float Promedio; public string Titular = ""; }

        const float CercaBanca = 2.2f, CercaLugar = 7f; const int Monjes = 3, ParadasTour = 8, WajasFinal = 3, ParadasGrupo = 5, JuntosBono = 3, JuntosFinal = 4;
        readonly Dictionary<int, Cuenta> cuentas = new Dictionary<int, Cuenta>(); readonly HashSet<string>[] buenos = new HashSet<string>[Reglas.MaxJugadores]; readonly Asiento[] dequien = new Asiento[Reglas.MaxJugadores]; string plan = ""; bool conWajeado; readonly List<Cuenta> lista = new List<Cuenta>(), todas = new List<Cuenta>();
        /// <summary>Cómo le fue al grupo en la última noche (null hasta que se acaba).</summary>
        public Noche Ultima { get; private set; }

        /// <summary>Limpia el recuerdo que mandó un cliente: "" (ninguno), "id" o "id+sifilis". null si no existe.</summary>
        public static string Validar(string txt)
        {
            if (string.IsNullOrEmpty(txt)) return ""; string[] t = txt.Split('+'); if (t.Length > 2 || t.Length == 2 && t[1] != "sifilis") return null; if (t[0] != "" && Recuerdos.Buscar(t[0]) == null) return null; return t.Length == 1 || t[0] == "sifilis" ? t[0] : t[0] + "+sifilis";
        }

        protected override void AlConectar()
        {
            S.AlTerminar += AlTerminar; S.AlAcabar += Acabar; S.AlCaer += (m, quien, causa) => AlCaer(m); S.AlGolpear += AlGolpear; S.AlVencer += (n, quien) => { Monito m = quien as Monito; if (m != null && n.Ficha.Clase == "jefa") De(m).Jefa = true; };
            S.Cortesia = Cortesia; S.AlMensaje += AlMensaje;
            S.AlAviso += (clave, quien, txt) =>
            {
                Monito m = quien as Monito; if (clave == "plan") { plan = txt ?? ""; return; } if (m == null || m.Fantasma) return;
                if (clave == "noche_historica") De(m).Historica = true; else if (clave == "monje") De(m).Monjes++; else if (clave == "boto_jefa") De(m).Jefa = true;
            };
        }
        void AlMensaje(int slot, MensajeCliente m)
        {
            if (slot < 0 || slot >= buenos.Length) return;
            if (m.Tipo == "perfil") { HashSet<string> h = buenos[slot] = new HashSet<string>(); dequien[slot] = S.Asientos[slot]; foreach (string s in (m.Txt ?? "").Split(',')) if (S.Fichas.Jugable(s.Trim()) != null) h.Add(s.Trim()); }
            else if (m.Tipo == "recuerdo" && S.Fase == Fase.Run && string.IsNullOrEmpty(m.Txt)) Usar(S.MonitoDe(slot));
        }
        Cuenta De(Monito m) { Cuenta c; if (!cuentas.TryGetValue(m.Id, out c)) cuentas[m.Id] = c = new Cuenta { M = m, BotadasAntes = m.Botadas, SuenoAntes = m.Sueno }; else return c; todas.Add(c); return c; }
        static int Slot(Monito m) { return m.Jugador >= 0 ? m.Jugador : m.SlotDueno; }

        public override void TerminarRun() { cuentas.Clear(); todas.Clear(); lista.Clear(); plan = ""; conWajeado = false; }
        public override void IniciarRun()
        {
            Ultima = null; cuentas.Clear(); todas.Clear(); plan = ""; conWajeado = false;
            foreach (Monito m in S.Monitos) { Cuenta c = De(m); m.Final = ""; Asiento a = m.Jugador >= 0 ? S.Asientos[m.Jugador] : null; if (a != null) Equipar(c, a.Recuerdo); }
        }

        // ---------- dónde se quedó dormido ----------
        /// <summary>Distancia de un punto al borde de un lugar (0 = adentro).</summary>
        static float Lejos(Lugar l, V2 p) { V2 d = p - l.Pos, f = Mate.Dir(l.Rot); float x = Math.Abs(V2.Punto(d, f.Derecha)) - l.Tam.X * 0.5f, z = Math.Abs(V2.Punto(d, f)) - l.Tam.Z * 0.5f; return new V2(Math.Max(0f, x), Math.Max(0f, z)).Largo; }
        /// <summary>Traduce la posición a un Donde: el río, una banca, el lugar más cercano o simplemente la calle.</summary>
        public static string Ubicar(IMundo w, V3 p)
        {
            if (w.EnRio(p.X, p.Z) && p.Y > -20f) return "calle"; foreach (V3 b in w.Bancas) if (V3.Dist(b, p) < CercaBanca) return "banca";
            Lugar mejor = null; float md = CercaLugar; foreach (Lugar l in w.Lugares) { if (l.Tipo == "parque" || l.Tipo == "hito") continue; float d = Lejos(l, p.XZ); if (d < md) { md = d; mejor = l; } } return mejor != null ? "lugar:" + mejor.Id : "calle";
        }
        static bool Ahogado(IMundo w, Monito m) { return m.Causa != null && m.Causa.IndexOf("Mapocho", StringComparison.Ordinal) >= 0 || w.EnRio(m.Pos.X, m.Pos.Z) && m.Pos.Y < -1f && m.Pos.Y > -20f; }
        void AlTerminar(Monito m)
        {
            if (m.Fantasma) return; if (m.Donde == "") m.Donde = Ubicar(S.Mundo, m.Pos); else if (m.Donde == "noqueado" && Ahogado(S.Mundo, m)) m.Donde = "mapocho";
            FichaFinal f = Finales.De(m.Donde, m.Ficha.Id, S.Mundo); bool afuera = f.Id == "calle" || f.Id == "banca" || f.Id == "copec" || f.Id == "mcdo"; if (afuera && S.Run.Hora >= Reglas.HoraSol) f = Finales.Buscar("cana_mortal");
            m.Final = f.Id; Avisar(m, f, 0f); if (ConTresConos(m, f)) Avisar(m, Finales.Buscar("conos"), 0f); if (afuera) TalVezElWajeado(m);
        }
        /// <summary>Una de cada diez noches ya estaba ahí cuando te quedaste dormido. Nadie entiende cómo llegó.</summary>
        void TalVezElWajeado(Monito m)
        {
            if (conWajeado || !S.Azar.Prob(0.1f)) return; Npc n = S.CrearNpc("el_wajeado", m.Pos.XZ + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 1.4f, S.Azar.Entre(-3f, 3f)); if (n == null) return;
            conWajeado = true; n.Mente = this; n.Mov.Estado = Estado.Durmiendo; n.Marcar(Marca.Mojado, true); S.CrearObjeto(TipoObjeto.Vomito, n.Pos + new V3(0, 0.03f, 0), 60f, n.Id).Radio = 1.2f; S.DecirUna(n, n.Ficha.Frases, 30f);
        }
        void Avisar(Monito m, FichaFinal f, float n) { int s = Slot(m); if (s < 0 || S.Asientos[s] == null) return; S.Emitir(new Evento { Tipo = TipoEvento.Final, Txt = f.Id + "|" + f.Titulo + "|" + f.Recuerdo + "|" + (f.Tipo == TipoFinal.Especial ? 0 : Finales.Puntos(f, m.Donde, S.Mundo)), A = m.Id, N = n, Para = s }); }

        // ---------- se acabó la noche ----------
        void Acabar()
        {
            lista.Clear(); int personas = 0, puntos = 0; Dictionary<string, int> juntos = new Dictionary<string, int>(); HashSet<string> paradas = new HashSet<string>(); bool todosEnElPlan = Cosas.Tipo(plan) == "casa"; bool hayGente = false; foreach (Monito m in S.Monitos) if (!m.Fantasma && Slot(m) >= 0) hayGente = true;
            foreach (Monito m in S.Monitos)
            {
                if (m.Fantasma) continue; foreach (string p in m.Paradas) paradas.Add(p); if (!m.Llego) continue;                       // los de la máquina que seguían caminando no cuentan
                Cuenta c = De(m); lista.Add(c); personas++; FichaFinal f = Finales.Buscar(m.Final) ?? Finales.Buscar("calle"); puntos += Finales.Puntos(f, m.Donde, S.Mundo) + (f.Bueno && c.Historica ? 1 : 0);
                string casa = Casa(m.Donde); if (casa != "") { int k; juntos.TryGetValue(casa, out k); juntos[casa] = k + 1; } if (Slot(m) >= 0 || !hayGente) todosEnElPlan &= casa != "" && casa == Casa(plan);
            }
            int bonos = 0; foreach (int k in juntos.Values) if (k >= JuntosBono) { bonos++; break; } if (paradas.Count >= ParadasGrupo) bonos++; if (todosEnElPlan && personas > 1) bonos++;
            Noche n = Ultima = new Noche { Puntos = puntos + bonos, Personas = personas, Bonos = bonos }; n.Promedio = personas > 0 ? n.Puntos / (float)personas : 0f; n.Estrellas = personas > 0 ? Finales.Estrellas(n.Promedio) : 0; int enCama = 0;
            foreach (Cuenta c in lista)
            {
                Monito m = c.M; FichaFinal f = Finales.Buscar(m.Final); if (f == null) continue; if (f.Bueno) enCama++; int k = 0; string casa = Casa(m.Donde); if (casa != "") juntos.TryGetValue(casa, out k);
                if (k >= JuntosFinal || k >= 2 && k >= S.Run.Total) Avisar(m, Finales.Buscar("todos_juntos"), 1f); if (c.Monjes >= Monjes) Avisar(m, Finales.Buscar("monje"), 1f);
                if (f.Bueno)
                {
                    if (m.Wajas >= WajasFinal) Avisar(m, Finales.Buscar("una_chela"), 1f); if (ConTresConos(m, f)) Avisar(m, Finales.Buscar("conos"), 1f); if (m.Botadas == 0) Avisar(m, Finales.Buscar("intocable"), 1f); if (c.Jefa) Avisar(m, Finales.Buscar("jefa"), 1f); if (m.Paradas.Count >= ParadasTour) Avisar(m, Finales.Buscar("tour"), 1f);
                    int s = Slot(m); if (s >= 0) { if (buenos[s] == null || dequien[s] != S.Asientos[s]) { buenos[s] = new HashSet<string>(); dequien[s] = S.Asientos[s]; } bool nuevo = buenos[s].Add(m.Ficha.Id); if (nuevo && buenos[s].Count >= S.Fichas.Jugables.Count) Avisar(m, Finales.Buscar("completo"), 1f); }
                }
                Avisar(m, f, 1f);          // el principal al último: es el que queda en pantalla
            }
            n.Titular = enCama == 0 ? "Nadie durmió en una cama" : enCama == personas ? personas > 1 ? "Todos en cama" : "Durmió en cama" : enCama + " de " + personas + " durmieron en cama"; if (S.Run.Titular == "") S.Run.Titular = n.Titular;
            S.Emitir(new Evento { Tipo = TipoEvento.Final, Txt = "noche|" + n.Titular + "||" + n.Estrellas, A = n.Puntos, B = personas, N = 1f, Para = -1 });
        }
        /// <summary>Desvío por obras: se acostó en una casa con tres conos encima (ModuloConos.Lleva).</summary>
        static bool ConTresConos(Monito m, FichaFinal f) { return f != null && f.Bueno && Cosas.Tipo(m.Donde) == "casa" && ModuloConos.Lleva(m) >= ModuloConos.ParaElFinal; }
        /// <summary>Id de la casa de un Donde "casa:x", para comparar aunque uno diga el apodo y otro el id. "" si no es una casa.</summary>
        string Casa(string donde) { if (Cosas.Tipo(donde) != "casa") return ""; string x = Cosas.De(donde); CasaAmigo c = S.Mundo.BuscarCasa(x); return c != null ? c.Id : x; }
    }
}
