using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Despertar entre varios. Mensaje "despertar" (Txt = manera, A = quién duerme, −1 = el más cercano) o escribirlo en el chat. El primero parte la manera; los demás se suman mandando lo mismo.</summary>
    public sealed partial class ModuloDespertar
    {
        public const float HimnoDura = 5f, HimnoRadio = 5f, HimnoVida = 25f, HimnoEspera = 30f, LineJunto = 2.5f, LineReune = 6f, LineDura = 5f, LineVida = 55f, LineSin = 30f, LineEspera = 25f, AlarmasTotal = 16f, AlarmasVida = 35f, AlarmasSueno = 30f, AlarmasRadio = 4f, AlarmasBateria = 5f,
            ArrobaDura = 10f, ArrobaPorSeg = 7f, ArrobaMaquina = 3f, ArrobaVida = 30f, ArrobaEspera = 40f, IanDura = 8f, IanVida = 45f, QuorumDura = 12f, QuorumRadio = 5f, QuorumVida = 60f, QuorumEspera = 40f;
        public const int ArrobaMeta = 80, ArrobaPrato = 60, QuorumSon = 4;

        /// <summary>Una manera de despertar en curso. Por dormido hay una a la vez.</summary>
        sealed class Rito { public string Que; public Monito B, Q; public float T, Dura, Avance, Tarareo; public bool Pospuso; public readonly List<Monito> Con = new List<Monito>(); public readonly Dictionary<int, float> Cuota = new Dictionary<int, float>(); }
        readonly List<Rito> ritos = new List<Rito>(); readonly Dictionary<string, float> esperas = new Dictionary<string, float>(); bool ianUsado;

        Rito De(Monito b) { for (int i = 0; i < ritos.Count; i++) if (ritos[i].B == b) return ritos[i]; return null; }
        void Quitar(Monito b) { Rito r = De(b); if (r != null) ritos.Remove(r); }
        void Mostrar(Rito r, float n) { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "despertar:" + r.Que, A = r.B.Id, N = n, Pos = r.B.Mov.Pos, Para = -1, Radio = 0f }); }
        bool Espera(Monito m, string clave, float seg) { float t; if (esperas.TryGetValue(clave, out t) && S.Tiempo < t) { S.Toast(m, "Todavía no. Espera " + (int)Math.Ceiling(t - S.Tiempo) + " s", 2); return true; } if (seg > 0f) esperas[clave] = S.Tiempo + seg; return false; }
        bool SinCaso(Monito m, Monito b) { if (!b.Llego || b.Despertadas < Reglas.DespertadasMax) return false; S.Toast(m, "A " + b.Ficha.Nombre + " ya no lo despierta nada", 2); return true; }

        void AlMensaje(int slot, MensajeCliente x)
        {
            if (S.Fase != Fase.Run) return; Monito m = S.MonitoDe(slot); if (m == null) return;
            if (x.Tipo == "posponer") { Posponer(slot); return; }
            if (x.Tipo == "despertar") { if (m.EnPie && !m.Fantasma) Empezar(m, x.Txt, x.A); return; }
            if (x.Tipo != "chat" || !m.EnPie || m.Fantasma) return; string t = x.Txt.ToLowerInvariant();
            if (t.Contains("ian ha despertado")) Empezar(m, "ian", -1); else if (t.Contains("lethal alert")) Empezar(m, "quorum", -1);
            else if (t.Contains("todo estaba planeado")) { for (int i = 0; i < ritos.Count; i++) if (ritos[i].Que == "ian") { Sumar(ritos[i], m); break; } }
            else if (t.IndexOf('@') >= 0) foreach (Monito b in S.Monitos) if (AyudaOla2.Raja(b) && b != m) { int n = 0; string q = "@" + b.Ficha.Id; for (int i = t.IndexOf(q, StringComparison.Ordinal); i >= 0; i = t.IndexOf(q, i + q.Length, StringComparison.Ordinal)) n++; if (n == 0) continue; for (int i = 0; i < Math.Min(n, 10); i++) Empezar(m, "arrobar", AyudaOla2.Clave(b)); break; }
        }
        /// <summary>El dormido más cercano a mano, o el que pidió. Las del celular sirven de lejos.</summary>
        Monito Quien(Monito m, int clave, bool lejos)
        { Monito b = clave >= 0 ? AyudaOla2.DeClave(S, clave) : Cerca(m, 1e5f); return b != null && b != m && AyudaOla2.Raja(b) && (lejos || V3.Dist(b.Mov.Pos, m.Mov.Pos) < HimnoRadio) ? b : null; }
        void Empezar(Monito m, string que, int clave)
        {
            bool lejos = que == "arrobar" || que == "ian" || que == "quorum"; Monito b = Quien(m, clave, lejos); if (b == null) { if (Array.IndexOf(Maneras, que) >= 0) S.Toast(m, "No hay a quién despertar", 2); return; }
            Rito r = De(b); if (r != null) { if (r.Que == que) Sumar(r, m); return; } if (Array.IndexOf(Maneras, que) < 0 || SinCaso(m, b)) return; string k = que + b.Id;
            switch (que)
            {
                case "himno": if (!AyudaOla2.Libre(m) || Espera(m, k, HimnoEspera)) return; r = new Rito { Dura = HimnoDura }; S.Decir(m, "(tararea el himno de Países Bajos)"); break;
                case "line": if (!AlLado(m, b)) { S.Toast(m, "Para el line hay que estar al lado y libre", 2); return; } if (Espera(m, k, LineEspera)) return; SoltarManos(m); r = new Rito { Dura = LineReune }; S.Toast(-1, "¡Line con " + b.Ficha.Nombre + "! Falta uno para levantarlo", 0); break;
                case "alarmas": if (!ConFono(m, b, AlarmasBateria) || Espera(m, k, 10f)) return; r = new Rito { Dura = AlarmasTotal * (b.Ficha.Id == "tfer" ? 2f : 1f) }; break;
                case "arrobar": if (!AyudaOla2.ConCelular(m, 2f)) { S.Toast(m, "Sin celular no se puede arrobar", 2); return; } if (!b.TieneItem(Cosas.Celular + ":" + b.Ficha.Id) || b.Bateria < 5f) { S.Toast(m, b.Ficha.Nombre + " no tiene el celular encima, o está muerto", 2); return; } if (Espera(m, k, ArrobaEspera)) return; r = new Rito { Dura = ArrobaDura }; b.Bateria -= 5f; S.Toast(-1, "¡Arroben todos a " + b.Ficha.Nombre + "!", 0); break;
                case "ian": if (ianUsado) { S.Toast(m, "Ian ya despertó una vez esta noche", 2); return; } if (!AyudaOla2.ConCelular(m, 5f)) { S.Toast(m, "Sin celular no se puede", 2); return; } ianUsado = true; m.Bateria -= 5f; r = new Rito { Dura = IanDura }; AyudaOla2.AlGrupo(S, m.Ficha.Nombre, "Ian ha despertado"); S.Toast(-1, "Contesten: \"Todo estaba planeado\"", 0); break;
                case "quorum": if (Espera(m, k, QuorumEspera)) return; r = new Rito { Dura = m.Ficha.Id == "tuto" ? 20f : QuorumDura }; S.Decir(m, "¡LETHAL ALERT! ¡LETHAL ALERT!", m.Ficha.Id == "tuto" ? 0f : 80f); S.Sonido("grito", m.Pos, 1f, 80f); S.Toast(-1, "Quórum donde " + b.Ficha.Nombre + ": júntense al lado", 0); break;
            }
            r.Que = que; r.B = b; r.Q = m; ritos.Add(r); Sumar(r, m); Mostrar(r, 0f);
        }
        static readonly string[] Maneras = { "himno", "line", "alarmas", "arrobar", "ian", "quorum" };
        static bool AlLado(Monito m, Monito b) { return AyudaOla2.Libre(m) && b.CargadoPor == 0 && V3.Dist(m.Mov.Pos, b.Mov.Pos) <= LineJunto + 0.1f; }
        /// <summary>El line se hace con las dos manos: igual que al llevar a caballito, lo que llevaba va al bolsillo si cabe y si no queda en el suelo.</summary>
        void SoltarManos(Monito m) { for (int i = Reglas.Bolsillos; i < m.Items.Length; i++) if (!string.IsNullOrEmpty(m.Items[i]) && !S.Guardar(m, i)) S.AlSuelo(m, i); }
        bool ConFono(Monito m, Monito b, float bat) { if (V3.Dist(m.Mov.Pos, b.Mov.Pos) > AlarmasRadio || !m.EnPie) return false; if (AyudaOla2.ConCelular(m, bat)) return true; if (m.Jugador >= 0) S.Toast(m, "Necesitas un celular con batería", 2); return false; }

        void Sumar(Rito r, Monito m)
        {
            if (r.Que == "arrobar") { Arroba(r, m); return; } if (r.Con.Contains(m) || m == r.B) return;
            switch (r.Que)
            {
                case "himno": if (!AyudaOla2.Libre(m) || V3.Dist(m.Mov.Pos, r.B.Mov.Pos) > HimnoRadio) return; break;
                case "line": if (r.Con.Count >= 2 || !AlLado(m, r.B)) return; SoltarManos(m); break;
                case "alarmas": if (!ConFono(m, r.B, AlarmasBateria)) return; m.Bateria -= AlarmasBateria; break;
                case "ian": if (m != r.Q && m.Jugador >= 0 && !AyudaOla2.ConCelular(m)) return; if (m != r.Q) AyudaOla2.AlGrupo(S, m.Ficha.Nombre, "Todo estaba planeado"); break;
            }
            r.Con.Add(m); if (r.Que == "line" && r.Con.Count == 2) { r.T = 0f; r.Dura = LineDura; S.Toast(-1, "¡Arriba! Que alguien le tire algo", 0); S.Decir(r.Q, "¡Juntos, ya!"); }
        }
        /// <summary>Cada mensaje es una arroba; más de siete por segundo no cuentan. Gasta 2 de batería por persona.</summary>
        void Arroba(Rito r, Monito m)
        {
            float hay; if (!r.Cuota.TryGetValue(m.Id, out hay)) { if (!AyudaOla2.ConCelular(m, 2f)) return; m.Bateria -= 2f; hay = ArrobaPorSeg; } if (hay < 1f) return; r.Cuota[m.Id] = hay - 1f; r.Avance += 1f; int n = (int)r.Avance;
            if (n % 10 != 0) return; S.Sonido("mensaje", r.B.Pos, 0.8f, 15f); Mostrar(r, r.Avance / Meta(r)); Choque c; if (r.B.CargadoPor == 0) { V2 d = Mate.Dir(r.B.Mov.Rumbo) * 0.05f; r.B.Mov.Pos = S.Mundo.Mover(r.B.Mov.Pos, d.Con(0f), Reglas.Radio, Reglas.Alto, out c); }       // de tanto vibrar se va corriendo
        }
        static int Meta(Rito r) { return r.B.Ficha.Id == "prato" ? ArrobaPrato : ArrobaMeta; }
        void Posponer(int slot)
        { Monito b = AyudaOla2.DeClave(S, slot); Rito r = b != null ? De(b) : null; if (r == null || r.Que != "alarmas" || r.Pospuso) return; r.Pospuso = true; r.Avance = 0f; S.Decir(b, "cinco minutitos más"); Mostrar(r, 0f); S.Toast(-1, b.Ficha.Nombre + " apretó posponer", 2); }

        // ---------- cada tick ----------
        void TickRitos(float dt)
        {
            for (int i = ritos.Count - 1; i >= 0; i--)
            {
                if (i >= ritos.Count) continue; Rito r = ritos[i]; if (!AyudaOla2.Raja(r.B)) { ritos.RemoveAt(i); continue; } r.T += dt; if (r.Que != "arrobar") Ayudar(r);
                switch (r.Que) { case "himno": Himno(r, dt); break; case "line": Line(r); break; case "alarmas": Alarmas(r, dt); break; case "arrobar": Arrobando(r, dt); break; case "ian": Ian(r); break; case "quorum": Quorum(r); break; }
            }
        }
        /// <summary>Los amigos de la máquina que estén al lado se suman solos, de a poco.</summary>
        void Ayudar(Rito r)
        {
            if ((S.Tick + r.B.Id) % 20 != 0 || r.T < 0.7f) return; bool ian = r.Que == "ian"; float radio = ian ? 1e5f : r.Que == "line" ? 2.6f : r.Que == "alarmas" ? AlarmasRadio : HimnoRadio;
            foreach (Monito a in S.Monitos) if (!AyudaOla2.EsJugador(a) && a.EnPie && !a.Fantasma && !r.Con.Contains(a) && V3.Dist(a.Mov.Pos, r.B.Mov.Pos) < radio && S.Azar.Prob(ian ? 0.35f : 0.6f)) { if (r.Que == "line" && !AlLado(a, r.B)) continue; if (r.Que == "alarmas" && !AyudaOla2.ConCelular(a, AlarmasBateria)) continue; Sumar(r, a); return; }
        }
        void Fallo(Rito r, string por) { ritos.Remove(r); Mostrar(r, -1f); if (por != null) S.Toast(r.Q, por, 2); }
        int Presentes(Rito r, float radio) { int n = 0; for (int i = r.Con.Count - 1; i >= 0; i--) { Monito m = r.Con[i]; if (m.EnPie && !m.Fantasma && V3.Dist(m.Mov.Pos, r.B.Mov.Pos) < radio) n++; else r.Con.RemoveAt(i); } return n; }

        void Himno(Rito r, float dt)
        {
            int voces = Presentes(r, HimnoRadio + 1f); if (voces == 0) { Fallo(r, "Se fueron todos a la mitad del himno"); return; } r.Tarareo -= dt; if (r.Tarareo <= 0f) { r.Tarareo = 1.2f; S.Sonido("tarareo", r.B.Pos, Math.Min(1f, 0.4f + 0.2f * voces), 18f); Mostrar(r, r.T / r.Dura); } if (r.T < r.Dura) return;
            bool sabe = Array.IndexOf(SeLoSaben, r.B.Ficha.Id) >= 0, sale = AyudaOla2.Cabecea(r.B) || sabe || S.Azar.Prob(0.5f + 0.15f * (voces - 1)); if (!sale) { Fallo(r, "Ni con el himno. A coro es más fácil"); return; }
            if (!Volver(r.B, r.Q, "himno", HimnoVida, "(se para firme, con la mano en el pecho)")) Fallo(r, null); else if (sabe) { r.B.Poner("tarareo", 20f); S.Aviso("ruido", r.B, "6"); }
        }
        static readonly string[] SeLoSaben = { "abdo", "ian", "kevin", "pablo", "oriol" };
        void Line(Rito r)
        {
            int n = Presentes(r, 3f); if (n == 0 || r.Con.Count < 2 && r.T > r.Dura) { Fallo(r, "Para el line faltaba uno más"); return; } if (n < 2) return; foreach (Monito m in r.Con) m.Poner("quieto", 0.2f); bool prato = false; foreach (Monito m in r.Con) prato |= m.Ficha.Id == "prato";
            for (int i = 0; i < S.Objetos.Count; i++)
            {
                Objeto o = S.Objetos[i]; if (o.Borrar || o.Tipo != TipoObjeto.Proyectil || o.Item == "" || r.Con.Exists(m => m.Id == o.Dueno) || V2.Dist(o.Pos.XZ, r.B.Mov.Pos.XZ) > 2f || Math.Abs(o.Pos.Y - r.B.Mov.Pos.Y) > 3.5f) continue;
                string it = o.Item; int cant = Math.Max(1, o.Cantidad); o.Borrar = true; Monito b = r.B; if (!Volver(b, r.Q, "line", LineVida, "¡MÍA!")) { Fallo(r, null); return; } b.Mov.Pila = Reglas.PilaMax; bool perdida = !prato && S.Azar.Prob(0.35f);
                if (perdida || !S.Dar(b, it, cant)) { V3 p = AyudaOla2.Suelo(S, b.Pos.XZ + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * (perdida ? 6f : 1f), b.Pos.Y + 1f); S.CrearObjeto(TipoObjeto.Item, p, 180f, b.Id, it).Cantidad = cant; if (perdida) S.Toast(-1, "Pelota perdida. O sea, line nuestro", 0); } return;
            }
            if (r.T < r.Dura) return;
            if (prato || S.Azar.Prob(0.6f)) { if (!Volver(r.B, r.Q, "line", LineSin, "¿Y la pelota?")) Fallo(r, null); return; }
            foreach (Monito m in r.Con) S.Flop(m, new V3(0, 2f, 0), 1.5f, 0f); Fallo(r, "Se les cayó. No tiraron nada");
        }
        void Alarmas(Rito r, float dt)
        {
            int fonos = Presentes(r, AlarmasRadio + 1f); if (fonos == 0) { Fallo(r, "Se fueron con los celulares"); return; } int antes = (int)(r.Avance / 2f); r.Avance += dt * fonos; int va = (int)(r.Avance / 2f); if (va != antes) { S.Sonido("celular", r.B.Pos, 1f, 25f); S.Aviso("ruido", r.Q, "15"); Mostrar(r, r.Avance / r.Dura); } if (r.Avance < r.Dura) return;
            Monito b = r.B; if (!Volver(b, r.Q, "alarmas", b.Ficha.Id == "tfer" ? 60f : AlarmasVida, "¿¡Qué hora es!?")) Fallo(r, null); else S.Despabilar(b, AlarmasSueno);
        }
        void Arrobando(Rito r, float dt)
        {
            foreach (Monito a in S.Monitos) { float hay; if (r.Cuota.TryGetValue(a.Id, out hay)) r.Cuota[a.Id] = Math.Min(ArrobaPorSeg, hay + ArrobaPorSeg * dt); if (!AyudaOla2.EsJugador(a) && a.EnPie && !a.Fantasma && (S.Tick + a.Id) % (int)(Reglas.Hz / ArrobaMaquina) == 0) Arroba(r, a); }
            if (r.Avance >= Meta(r)) { Monito b = r.B; if (Volver(b, r.Q, "arrobar", ArrobaVida, "¡YA! ¡YA! ¿¡QUÉ!?")) { b.Sueno = Math.Min(b.Sueno, 60f); S.Sonido("grito", b.Pos); S.Aviso("ruido", b, "20"); } else Fallo(r, null); return; }
            if (r.T >= r.Dura) Fallo(r, "Faltaron arrobas: " + (int)r.Avance + " de " + Meta(r));
        }
        void Ian(Rito r)
        {
            int son = 0; foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && m != r.Q) son++; int pide = son <= 1 ? 1 : 2; if (r.Con.Count - 1 >= pide)
            { Monito b = r.B; bool es = b.Ficha.Id == "ian"; if (!Volver(b, r.Q, "ian", es ? 999f : IanVida, es ? "Nunca dormí" : "Todo estaba planeado")) { Fallo(r, null); return; } S.Visual("luz", b.Pos + new V3(0, 1f, 0), 3f, b.Id); if (!es) { b.Poner("rapido", 25f, 1.12f); S.Toast(b, "Por 25 s eres Ian: rápido y sin amigos", 1); } return; }
            if (r.T >= r.Dura) { foreach (Monito m in r.Con) if (m.EnPie) S.Aturdir(m, 1.5f); Fallo(r, "Nadie contestó. Quedó en visto"); }
        }
        void Quorum(Rito r)
        {
            int hay = 0, pie = 0; bool lillo = false; foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma) { pie++; if (V3.Dist(m.Mov.Pos, r.B.Mov.Pos) < QuorumRadio) { hay++; lillo |= m.Ficha.Id == "lillo"; } } int pide = Math.Max(2, Math.Min(QuorumSon, pie) - (lillo ? 1 : 0));
            if (S.Tick % 30 == 0) Mostrar(r, Math.Min(0.99f, hay / (float)pide));
            if (hay >= pide) { Monito b = r.B; if (!Volver(b, r.Q, "quorum", QuorumVida, "¿Falta uno? Yo juego")) { Fallo(r, null); return; } foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && V3.Dist(m.Mov.Pos, b.Mov.Pos) < QuorumRadio + 1f) m.Poner("rapido", 15f, 1.1f); return; }
            if (r.T < r.Dura) return; S.Aviso("ruido", r.Q, "30"); Fallo(r, "No hubo quórum: " + hay + " de " + pide);
        }
    }
}
