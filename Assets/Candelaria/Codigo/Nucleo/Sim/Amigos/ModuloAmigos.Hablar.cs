using System;
using System.Collections.Generic;

namespace Cande
{
    // Globos de texto, reacciones y bots para rellenar el lobby.
    public sealed partial class ModuloAmigos
    {
        const float EntreGlobos = 5.5f; float tHabla;          // entre todos los amigos, un globo cada tanto: si no, la salida es puro texto
        static readonly string[] VoyVoy = { "Voy voy", "Aguanta, voy", "Tranqui, te levanto", "Quédate ahí" };
        static readonly string[] Arranca = { "Corran wn", "Ahí viene, ahí viene", "Arranquen", "No no no no", "Chuta" };
        static readonly string[] YaFue = { "Ya, me aburrí, paso igual", "A la una, a las dos...", "Corramos no más", "No le tengo miedo. Un poco sí" };
        static readonly string[] Esperen = { "Esperen po", "Oe, espérenme", "¿Para dónde se fueron?", "Ya voy, ya voy" };
        static readonly string[] Falle = { "Uf, casi", "Se movió solo", "Era esa, te juro", "Quién hizo esta reja" };
        static readonly string[] Risa = { "JAJAJAJA", "Se cayó el wn", "Ohhh, tremendo", "Jajaja, ¿estás bien?" };
        static readonly string[] Despierta = { "Despierta wn", "Oe, no te duermas aquí", "Arriba, que falta poco", "Se nos quedó dormido" }, SeDurmio = { "Ya, ese durmió ahí nomás", "Buenas noches", "Mañana no se va a acordar" };
        static readonly string[] Vamos = { "¿Y si pasamos por ahí?", "Una paradita", "Acompáñenme a algo", "Tengo bajón" }, MeVoy = { "Ya, me voy a la casa", "Me bajó el sueño, chao", "Yo hasta aquí llego", "¿Quién se va para mi lado?" };
        static readonly string[] DondeUnAmigo = { "Hoy duermo donde {a}", "{a}, ¿me das asilo?", "Todos donde {a}" }, PidoUber = { "Pedí Uber", "Ya viene el Uber, creo", "Dice que llega en 5" }, Toma = { "Toma, pal Uber", "Pongo lo que falta" }, Caballito = { "A la una, a las dos... arriba {a}", "Agárralo de las patas, vamos con {a}", "A {a} no lo dejamos aquí" };
        static readonly string[] Reclamo = { "Oe", "Ya po, para", "¿Y eso por qué?", "Te la voy a cobrar" };

        /// <summary>Un globo, con turnos: uno a la vez entre todos y cada cual con su pausa. urgente se salta la pausa propia. Recién salidos de la disco (Reglas.SalidaCalma) la charla suelta va a un tercio.</summary>
        bool Di(Monito m, Mente b, string frase, bool urgente)
        {
            if (string.IsNullOrEmpty(frase) || tHabla > (urgente ? EntreGlobos - 0.9f : 0f) || !urgente && b.TCallado > 0f) return false;
            tHabla = !urgente && S.TFase < Reglas.SalidaCalma ? EntreGlobos * 3f : EntreGlobos; b.TCallado = b.C.HablaCada * S.Azar.Entre(0.8f, 1.6f); b.Ultima2 = b.Ultima1; b.Ultima1 = frase; S.Decir(m, frase); return true;
        }
        string Frase(Monito m, Mente b) { return UnaDe(m.Ficha.Frases, b); }
        /// <summary>Una al azar que no sea de las dos últimas que dijo.</summary>
        string UnaDe(List<string> l, Mente b) { if (l == null || l.Count == 0) return ""; for (int i = 0; i < 4; i++) { string f = S.Azar.Uno(l); if (f != b.Ultima1 && f != b.Ultima2) return f; } return ""; }

        void Conversar(Monito m, Mente b)
        {
            if (b.TResponde > 0f) { b.TResponde -= CadaPensar * Reglas.Dt; if (b.TResponde <= 0f) { Di(m, b, b.Responde, true); b.Responde = ""; } }
            if (b.TMiraLinterna <= 0f && m.EnPie)
            {
                b.TMiraLinterna = S.Azar.Entre(3f, 9f); bool quiere = m.Bateria > 12f && (b.Sigue != null ? b.Sigue.Linterna : S.Run.Hora < 6.2f);
                if (quiere != m.Linterna) b.Aprieta |= Boton.Linterna;
            }
            if (b.TCallado > 0f || tHabla > 0f || !m.EnPie || !AlguienEscucha(m)) return;
            if (m.Vida < Math.Max(b.C.CansadoBajo, m.VidaMax * 0.25f) && b.C.Cansado != "") { Di(m, b, b.C.Cansado, false); return; }
            bool enReja = b.Tarea == Tarea.Cuidar || b.Tarea == Tarea.Reja;
            if (enReja && S.Azar.Prob(0.5f)) { Di(m, b, b.C.Reja != "" && S.Azar.Prob(0.4f) ? b.C.Reja : UnaDe(m.Ficha.FrasesReja, b), false); return; }
            if (b.DEnemiga > 15f) Di(m, b, Frase(m, b), false);
        }
        bool AlguienEscucha(Monito m) { for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i] != m && (S.Monitos[i].Fantasma || S.Monitos[i].Vivo && !S.Monitos[i].Llego) && V3.Dist(S.Monitos[i].Pos, m.Pos) < Reglas.RangoVoz) return true; return false; }

        /// <summary>El amigo de la IA en pie más cercano, para que reaccione uno solo.</summary>
        Monito Testigo(V3 p, float r, Entidad menos) { Monito q = null; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m == menos || !m.EnPie || !LoManejaLaIA(m) || m.Mente == null) continue; float d = V3.Dist(m.Pos, p); if (d < r) { r = d; q = m; } } return q; }
        void Responder(Monito m, string frase, float cuando) { Mente b = De(m); if (b.TResponde > 0f || frase == "") return; b.Responde = frase; b.TResponde = cuando; b.MiraA = m.Pos.XZ; }

        void AlCaer(Monito m, Entidad quien, string causa) { Monito t = Testigo(m.Pos, 15f, m); if (t != null && S.Azar.Prob(0.4f)) Responder(t, S.Azar.Uno(Risa), S.Azar.Entre(0.5f, 1.2f)); }
        void AlGolpear(Monito quien, Cuerpo a)
        {
            Monito m = a as Monito; if (m == null || !LoManejaLaIA(m) || LoManejaLaIA(quien)) return; Mente b = De(m);
            Responder(m, S.Azar.Uno(Reclamo), 1.2f); if (b.TVenganza < -30f && S.Azar.Prob(0.3f)) { b.Venganza = quien.Id; b.TVenganza = 7f; }      // la webeada es de ida y vuelta
        }

        // ---------- mensajes ----------
        void Oir(int slot, MensajeCliente msg)
        {
            switch (msg.Tipo)
            {
                case "chat": case "frase":
                    {
                        if (slot < 0 || S.Fase != Fase.Run) return; Monito h = S.MonitoDe(slot); Monito t = h != null ? Testigo(h.Pos, 14f, h) : null; if (t == null || !S.Azar.Prob(0.4f)) return;
                        Mente b = De(t); b.MiraA = h.Pos.XZ; b.TMira = 3f; Responder(t, Frase(t, b), S.Azar.Entre(0.8f, 2f)); return;
                    }
                case "bot": if (slot == S.Anfitrion() && S.Fase != Fase.Run && S.Fase != Fase.Intro) { if (msg.A > 0) AgregarBot(msg.Txt); else QuitarBot(); } return;
                case "elegir": if (slot >= 0 && S.Fase != Fase.Run && S.Fase != Fase.Intro) CederFicha(slot, msg.Txt); return;
            }
        }

        // ---------- bots de relleno ----------
        static readonly string[] Nombres = { "El Primo", "El Colado", "El Vecino", "Don Nadie", "El Que Manejó", "El Compadre", "El Desconocido", "El Último" };
        /// <summary>Sienta a un bot en el lobby. En la run lo mueve la IA como a cualquier amigo. Devuelve su slot o -1 si no cabe.</summary>
        public int AgregarBot(string ficha = "")
        {
            if (S.Jugadores >= Reglas.MaxJugadores) return -1; int k = S.Azar.Entre(0, Nombres.Length); string nombre = Nombres[k];
            for (int i = 0; i < Nombres.Length; i++) { nombre = Nombres[(k + i) % Nombres.Length]; bool usado = false; foreach (Asiento x in S.Asientos) usado |= x != null && x.Nombre == nombre; if (!usado) break; }
            int slot = S.Entrar(nombre, true); if (slot < 0) return -1; Asiento a = S.Asientos[slot]; a.Listo = true;
            if (!string.IsNullOrEmpty(ficha)) S.Mensaje(slot, new MensajeCliente { Tipo = "elegir", Txt = ficha }); return slot;
        }
        /// <summary>Saca un bot (el último si no se dice cuál).</summary>
        public bool QuitarBot(int slot = -1) { for (int i = S.Asientos.Length - 1; i >= 0; i--) if (S.Asientos[i] != null && S.Asientos[i].EsBot && (slot < 0 || slot == i)) { S.Salir(i); return true; } return false; }
        /// <summary>Si un jugador quiere al amigo que tenía un bot, se lo cambia por el suyo.</summary>
        void CederFicha(int slot, string id)
        {
            Asiento a = S.Asientos[slot]; if (a == null || a.EsBot || a.Ficha == id || S.Fichas.Jugable(id) == null) return;
            foreach (Asiento x in S.Asientos) if (x != null && x.EsBot && x.Ficha == id) { x.Ficha = a.Ficha; a.Ficha = id; return; }
        }
    }
}
