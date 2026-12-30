using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Maneras de despertar a alguien. Aquí: lo que se hace con algo en la mano (chela, piscola, hielo, completo, agua, café, trombón), lo que pasa solo (sirena, bocinazo, quiltro, agua del canal, beso de la vieja, poderes de Oriol, Palacios y Tuto).
    /// Las que se hacen entre varios (himno, line, alarmas, arrobas, "Ian ha despertado", LETHAL ALERT) están en ModuloDespertar.Entre.cs. Todas pasan por S.Espabilar: cada uno puede volver dos veces por noche.
    /// </summary>
    public sealed partial class ModuloDespertar : Modulo
    {
        public const float AlcanceItem = 2f, VidaPiscola = 45f, VidaHielo = 30f, VidaCompleto = 55f, ChanceCompleto = 0.5f, VidaPoder = 35f, RadioSirena = 25f, RadioBocina = 10f, VidaSirena = 30f, VidaCanal = 30f, VidaQuiltro = 35f, VidaTrombon = 40f, RadioTrombon = 8f, EntreBesos = 6f;
        public const float TrombonMin = 1.2f, TrombonMax = 2f, TrombonTope = 2.8f;

        sealed class Soplo { public Monito M; public float T; public int Mano; }
        sealed class Pista { public string Base, Item, Txt; }
        readonly List<Soplo> soplos = new List<Soplo>(); readonly Dictionary<int, Pista> pistas = new Dictionary<int, Pista>(); float tBeso;

        protected override void AlConectar() { S.AlMensaje += AlMensaje; S.AlAviso += AlAviso; }
        public override void IniciarRun() { Limpiar(); }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { soplos.Clear(); pistas.Clear(); ritos.Clear(); esperas.Clear(); tBeso = 0f; ianUsado = false; }

        /// <summary>El dormido o caído más cercano a esa persona.</summary>
        Monito Cerca(Monito m, float radio, bool caidos = false)
        { Monito r = null; float md = radio; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o == m || o.Fantasma || !(AyudaOla2.Raja(o) || caidos && o.Mov.Estado == Estado.Caido)) continue; float d = V3.Dist(o.Mov.Pos, m.Mov.Pos); if (d < md) { md = d; r = o; } } return r; }
        /// <summary>Lo trae de vuelta con algo fuerte. False si ya no hay caso.</summary>
        bool Volver(Monito b, Monito quien, string como, float vida, string frase = null)
        {
            if (!S.Espabilar(b, quien, como, vida)) return false; S.Visual("estrellas", b.Pos + new V3(0, 1.6f, 0), 1f, b.Id); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "despertar:" + como, A = b.Id, N = 2f, Pos = b.Pos, Para = -1, Radio = Reglas.RangoRelevante }); if (frase != null) S.Decir(b, frase); Quitar(b); return true;
        }

        // ---------- con algo en la mano ----------
        /// <summary>Usar algo al lado de un dormido es dárselo a él. Tiene que ir antes que el módulo de items.</summary>
        public override bool UsarItem(Monito m, string item, ref bool gasta)
        {
            if (item == "trombon") { gasta = false; if (Soplando(m) == null) { soplos.Add(new Soplo { M = m, Mano = m.Casilla }); S.Sonido("tarareo", m.Pos, 0.5f, 15f); S.Toast(m, "Aguanta y suelta cuando se ponga rojo", 0); } return true; }
            if (Array.IndexOf(Sirven, item) < 0) return false; Monito b = Cerca(m, AlcanceItem, true); if (b == null) return false; bool cabecea = AyudaOla2.Cabecea(b);
            switch (item)
            {
                case "chela": gasta = Volver(b, m, "chela", Reglas.VidaConChela, "¿Quién invita la otra?"); if (gasta) S.Tomar(b, 12f, "chela"); return true;
                case "piscola": gasta = Volver(b, m, "piscola", VidaPiscola, "¡Está helada!"); if (gasta) S.Tomar(b, 25f, "piscola"); return true;
                case "hielo": gasta = Volver(b, m, "hielo", VidaHielo, "¡Por la espalda no!"); return true;
                case "completo":
                    if (b.Llego && b.Despertadas >= Reglas.DespertadasMax) { gasta = false; S.Toast(m, "A " + b.Ficha.Nombre + " ya no lo despierta nada", 2); return true; }
                    if (S.Azar.Prob(ChanceCompleto)) Volver(b, m, "completo", VidaCompleto, "¿Ese completo es mío?"); else { S.Sonido("comer", b.Pos, 0.8f, 15f); S.Toast(m, b.Ficha.Nombre + " se lo comió dormido", 2); } return true;
                default:      // agua, café y monster: solo si recién cabecea
                    if (!cabecea) { gasta = false; S.Toast(m, "Eso ya no basta. Con una chela sí", 2); return true; }
                    S.Despertar(b, m); b.Quieto = 0f; b.Sueno = Math.Min(b.Sueno, item == "agua" ? 60f : 45f); if (item == "agua") { b.Curadera = Math.Max(Math.Min(b.Curadera, Reglas.CuraderaPiso), b.Curadera - 25f); b.Poner("mojado", 10f); S.Visual("salpicon", b.Pos, 1f, b.Id); } S.Sonido(item == "agua" ? "agua" : "tomar", b.Pos, 0.7f, 15f); S.Aviso("espabilo", b, item); return true;
            }
        }
        static readonly string[] Sirven = { "chela", "piscola", "hielo", "completo", "agua", "cafe", "monster" }, Verbos = { "darle la chela", "echarle la piscola", "hielo por la espalda", "pasarle el completo por la nariz", "tirarle el agua", "darle el café", "darle el monster" };
        Soplo Soplando(Monito m) { for (int i = 0; i < soplos.Count; i++) if (soplos[i].M == m) return soplos[i]; return null; }
        /// <summary>El trombón de Pepo en octavo: hay que soltar en el momento justo. Pepo le achunta siempre.</summary>
        void Soplar(Soplo s, float dt)
        {
            Monito m = s.M; s.T += dt; if (!m.EnPie || m.ItemActual != "trombon") { soplos.Remove(s); return; } m.Poner("quieto", 0.1f); bool sigue = m.Ent.Tiene(Boton.Item); if (sigue && s.T < TrombonTope || s.T < 0.4f) return; soplos.Remove(s);
            bool bien = m.Ficha.Id == "pepo" || s.T >= TrombonMin && s.T <= TrombonMax + 0.05f; S.Quitar(m, "trombon"); S.Sonido("trombon", m.Pos, bien ? 1f : 0.3f, bien ? 90f : 25f); S.Visual("notas", m.Pos + new V3(0, 1.6f, 0), bien ? 4f : 1f, m.Id);
            if (!bien) { S.Decir(m, "(sale un pitito)"); S.Aturdir(m, 1f); }
            else { S.Aviso("ruido", m, "40"); if (m.Ficha.Id == "tala") S.Decir(m, "Según yo era la corneta"); foreach (Npc n in S.Npcs) if (n.Hostil && n.Ficha.Clase != "jefa" && V3.Dist(n.Pos, m.Pos) < 10f) S.Aturdir(n, 3f); }
            for (int i = S.Monitos.Count - 1; i >= 0; i--) if (i < S.Monitos.Count) { Monito b = S.Monitos[i]; if (b == m || !AyudaOla2.Raja(b) || V3.Dist(b.Mov.Pos, m.Mov.Pos) > RadioTrombon) continue; if (bien) Volver(b, m, "trombon", VidaTrombon, "Ya, ya, por favor, basta"); else if (AyudaOla2.Cabecea(b)) Despabila(b, m, "trombon"); }
        }
        void Despabila(Monito b, Monito quien, string como) { S.Despertar(b, quien); b.Quieto = 0f; S.Aviso("espabilo", b, como); }

        // ---------- lo que pasa solo ----------
        void AlAviso(string clave, Entidad quien, string txt)
        {
            if (S.Fase != Fase.Run || quien == null) return; float r;
            if (clave == "poder") { Monito m = quien as Monito; if (m == null) return; string f = txt == "risa" ? "¿De qué se ríen?" : txt == "grito_espanol" ? "¡Vale, vale, ya desperté!" : txt == "animo_mi_perro" ? "Gracias mi perro" : null; if (f != null) Todos(m.Pos, Math.Max(9f, m.Ficha.PoderRadio), m, txt == "risa" ? "risa" : txt == "grito_espanol" ? "grito" : "animo", VidaPoder, f, true); }
            else if (clave == "ruido" && AyudaOla2.Numero(txt, out r) && r >= 35f) Todos(quien.Pos, RadioBocina, quien as Monito, "ruido", 0f, null, false);
        }
        void Todos(V3 p, float radio, Monito quien, string como, float vida, string frase, bool deTodo)
        {
            for (int i = S.Monitos.Count - 1; i >= 0; i--) { if (i >= S.Monitos.Count) continue; Monito b = S.Monitos[i]; if (b == quien || !AyudaOla2.Raja(b) || V3.Dist(b.Mov.Pos, p) > radio) continue; if (AyudaOla2.Cabecea(b)) Despabila(b, quien, como); else if (deTodo) Volver(b, quien, como, vida, frase); }
        }
        public override void Tick(float dt)
        {
            for (int i = soplos.Count - 1; i >= 0; i--) if (i < soplos.Count) Soplar(soplos[i], dt); if (tBeso > 0f) tBeso -= dt; TickRitos(dt);
            for (int i = S.Monitos.Count - 1; i >= 0; i--)
            {
                if (i >= S.Monitos.Count) continue; Monito b = S.Monitos[i]; if (!AyudaOla2.Raja(b)) continue;
                if (S.Tick % 6 == 0 && (S.Mundo.EnRio(b.Mov.Pos.X, b.Mov.Pos.Z) || S.Mundo.Tipo(b.Mov.Pos.X, b.Mov.Pos.Z) == TipoSuelo.Agua) && b.Mov.Pos.Y < -0.5f) { Monito q = S.Buscar(b.CargadoPor) as Monito; if (Volver(b, q, "canal", VidaCanal, "¡ESTÁ FRÍA!")) { S.Sonido("agua", b.Pos); S.Visual("salpicon", b.Pos, 2f, b.Id); b.Poner("mojado", 14f); } continue; }
                if ((S.Tick + b.Id) % Reglas.Hz != 0) continue;
                Npc n = S.NpcCerca(b.Mov.Pos, 2f, EsQuiltro); if (n != null && S.Azar.Prob(0.2f)) { S.Decir(n, "Guau (traducción: arriba)"); if (AyudaOla2.Cabecea(b)) Despabila(b, null, "quiltro"); else Volver(b, null, "quiltro", VidaQuiltro, "Ya, ya, si te quiero"); continue; }
                if (b.CargadoPor != 0 && tBeso <= 0f && (n = S.NpcCerca(b.Mov.Pos, 3.2f, EsVieja)) != null) Beso(b, n);
            }
        }
        static readonly Func<Npc, bool> EsQuiltro = n => n.Ficha.Id == "quiltro", EsVieja = n => n.Ficha.Id == "vieja_en_bata" && n.Vida > 0f;
        /// <summary>Si se lo llevan a caballito, la vieja en bata le da un beso en la frente. Despierta como nuevo y con un recuerdo.</summary>
        void Beso(Monito b, Npc vieja)
        {
            Monito q = S.Buscar(b.CargadoPor) as Monito, q2 = S.Buscar(b.CargadoPor2) as Monito; tBeso = EntreBesos; if (!Volver(b, q, "beso", 100f, "¿Quién fue? ¿QUIÉN FUE?")) return; if (q2 != null) q2.Rescates++;
            S.Decir(vieja, "Ay, mijito, venga. Un besito en la frente y a la casa"); S.Visual("corazones", b.Pos + new V3(0, 1.8f, 0), 2f, b.Id); vieja.Sacar("susto"); vieja.Poner("encantada", 6f, 1f, b.Id); S.Aviso("pegar_peste", b, "sifilis"); b.SinDano = 6f; if (q != null) q.SinDano = Math.Max(q.SinDano, 4f);
        }
        public override void Despues(float dt)
        {
            bool hay = false; for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Mov.Estado == Estado.Durmiendo || AyudaOla2.Raja(S.Monitos[i])) { hay = true; break; } if (!hay) return;
            for (int i = 0, k = S.Eventos.Count; i < k; i++) if (S.Eventos[i].Tipo == TipoEvento.Sonido && S.Eventos[i].Txt == "sirena") Todos(S.Eventos[i].Pos, RadioSirena, null, "sirena", VidaSirena, "¡Yo no fui!", true);
            for (int i = 0; i < S.Monitos.Count; i++) Pistear(S.Monitos[i]);
        }
        /// <summary>Al lado del aviso de la sala ("Llevar a caballito a…") le dice qué más puede hacer con lo que lleva en la mano.</summary>
        void Pistear(Monito m)
        {
            if (m.Jugador < 0 || m.AvisoId >= 0 || m.Aviso == "" || m.Casilla < Reglas.Bolsillos) return; int k = Array.IndexOf(Sirven, m.ItemActual); if (k < 0) return; Monito b = S.Buscar(-m.AvisoId) as Monito; if (b == null || k >= 4 && !AyudaOla2.Cabecea(b)) return;
            Pista p; if (!pistas.TryGetValue(m.Id, out p)) pistas[m.Id] = p = new Pista(); if (p.Base != m.Aviso || p.Item != m.ItemActual) { p.Base = m.Aviso; p.Item = m.ItemActual; p.Txt = m.Aviso + " · usar: " + Verbos[k]; } m.Aviso = p.Txt;
        }
    }
}
