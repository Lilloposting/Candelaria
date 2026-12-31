using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Candelaria por dentro. En Fase.Lobby cada asiento parte sin cuerpo (pantalla de elegir); con "caer" aparece en la disco y se mueve con las mismas teclas.
    /// Nadie se muere ni pierde nada, pero la curadera, las lucas del Wajeado y los Instagram se los lleva puestos al salir.
    /// Aquí: quién está, disputas, LISTO y la salida. Barra, baño, baile y minijuegos en .Barra; minas, Wajeado, Regador y amigos de la máquina en .Gente.
    /// </summary>
    public sealed partial class ModuloHub : Modulo
    {
        const float Cuenta0 = 3f, CuraderaPrevia = 28f, EsperaDisputa = 9f;
        /// <summary>Lo que elige el anfitrión en el VIP, con su mínimo y su máximo.</summary>
        public static readonly string[] Claves = { "bravura", "mods", "amigos" }; static readonly float[] Minimo = { 0f, -1f, -1f }, Maximo = { 2f, 1023f, 7f };

        /// <summary>Una conversación de tres respuestas abierta para un jugador. Al(-1) = se le acabó el tiempo.</summary>
        sealed class Charla { public int Npc; public float Queda; public Action<int> Al; }
        sealed class Disputa { public int Reta, Tiene, JReta = -1, JTiene = -1, Vueltas; public string Ficha = ""; public float T; }
        sealed class Puesto
        {
            public int Slot; public Asiento A; public Monito M; public bool Cayo; public JuegoMini Juego; public readonly string[] Orden = { Cosas.Billetera, Cosas.Llaves, Cosas.Celular };
            // lo que se lleva a la noche
            public float Curadera = -1f, Waja; public int Lucas, Tragos; public readonly List<string> Contactos = new List<string>();
            // de su perfil
            public int Huevos, Amigos;
            // en la disco
            public Charla C; public string Mini = ""; public float TMini, EsperaFrase, EsperaTrago; public int Rondas, Racha, Sentado = -1; public V3 Vuelve; public readonly List<string> Minas = new List<string>(); public Cabeza B; public bool Listo;
            public void NocheNueva() { Cayo = false; M = null; Curadera = -1f; Waja = 0f; Lucas = Tragos = 0; Contactos.Clear(); C = null; Mini = ""; Sentado = -1; Minas.Clear(); B = null; Racha = 0; Listo = false; }
        }

        readonly Puesto[] puestos = new Puesto[Reglas.MaxJugadores]; readonly List<Disputa> disputas = new List<Disputa>(); readonly List<int> bailando = new List<int>();
        bool armada, recienSalieron; float cuenta = -1f; V2 centro;
        /// <summary>Segundos que faltan para salir, o -1.</summary>
        public float CuentaSalida { get { return cuenta; } }
        public bool Cayo(int slot) { return slot >= 0 && slot < puestos.Length && puestos[slot] != null && puestos[slot].Cayo; }
        /// <summary>Máscara de easter eggs que ya encontró ese asiento.</summary>
        public int HuevosDe(int slot) { Puesto p = De(slot); return p != null ? p.Huevos : 0; }

        protected override void AlConectar()
        {
            centro = MundoConHub.Medio(S.Mundo);
            S.AlMensaje += (slot, m) => { if (S.Fase == Fase.Lobby) return; if (m.Tipo == "baile") Bailar(S.MonitoDe(slot), m.A); else DeMenu(slot, m); };
        }
        /// <summary>false si la sala partió sin MundoConHub: entonces no hay disco y el lobby es solo una pantalla.</summary>
        bool HayDisco { get { return S.Mundo.Suelo(centro.X, centro.Z, MedidasHub.Piso + 1f) < MedidasHub.Piso + 2f; } }
        V3 M(V3 local) { return MedidasHub.AMundo(centro, local); }
        V3 L(V3 mundo) { return MedidasHub.ALocal(centro, mundo); }
        /// <summary>El puesto de ese asiento, o null si no hay nadie. Si se sentó otro, parte de cero.</summary>
        Puesto De(int slot)
        {
            if (slot < 0 || slot >= puestos.Length) return null; Asiento a = S.Asientos[slot]; Puesto p = puestos[slot];
            if (p != null && p.A != a) { if (p.M != null && S.Monitos.Contains(p.M)) S.QuitarMonito(p.M); p = puestos[slot] = null; for (int i = disputas.Count - 1; i >= 0; i--) if (disputas[i].Reta == slot || disputas[i].Tiene == slot) Cancelar(disputas[i]); }
            if (a != null && p == null) p = puestos[slot] = new Puesto { Slot = slot, A = a }; return p;
        }
        void Hub(int para, string txt, int a = 0, float n = 0f) { S.Emitir(new Evento { Tipo = TipoEvento.Hub, Txt = txt, A = a, N = n, Para = para }); }

        // ---------- mensajes ----------
        public override void MensajeLobby(int slot, MensajeCliente m)
        {
            Puesto p = De(slot); if (p == null) return; if (DeMenu(slot, m)) return;
            switch (m.Tipo)
            {
                case "elegir": Elegir(p, m.Txt); return;
                case "caer": Caer(p); return;
                case "charla": { Charla c = p.C; if (c == null || m.A < 0 || m.A > 2) return; Cerrar(p); c.Al(m.A); return; }
                case "opcion": Opcion(p, m.Txt, m.N); return;
            }
            if (p.M == null) return;
            switch (m.Tipo)
            {
                case "listo": AlListo(p); break;
                case "baile": Bailar(p.M, m.A); break;
                case "frase": if (p.EsperaFrase > 0f) return; p.EsperaFrase = 2f; if (p.M.Ficha.Frases.Count > 0) S.Decir(p.M, p.M.Ficha.Frases[Mate.Limitar(m.A, 0, p.M.Ficha.Frases.Count - 1)], Reglas.RangoVoz); Contestaron(p.M); break;
                case "chat": Contestaron(p.M); break;
                case "mini": RecibirMini(p, m); break;
            }
        }
        /// <summary>Lo que se puede mandar en cualquier momento.</summary>
        bool DeMenu(int slot, MensajeCliente m)
        {
            Puesto p = De(slot); if (p == null) return true;
            switch (m.Tipo)
            {
                case "perfil": p.Huevos = m.A & ((1 << MedidasHub.Huevos.Length) - 1); p.Amigos = Mate.Limitar((int)m.N, 0, 24); return true;
                case "recuerdo": { if (S.Fase == Fase.Run && m.Txt == "") return true; string id = ModuloFinales.Validar(m.Txt); if (id != null && S.Fase != Fase.Run && S.Fase != Fase.Intro) p.A.Recuerdo = id; return true; }
                case "bolsillos": Bolsillos(p, m.Txt); return true;
            }
            return false;
        }
        /// <summary>Qué va en cada bolsillo y en la mano: tienen que venir las tres cosas, una vez cada una.</summary>
        void Bolsillos(Puesto p, string txt)
        {
            string[] t = txt.Split(','); if (t.Length != 3) return; for (int i = 0; i < 3; i++) { t[i] = t[i].Trim(); if (!Cosas.Personal(t[i]) || Array.IndexOf(t, t[i]) != i) return; }
            for (int i = 0; i < 3; i++) p.Orden[i] = t[i]; if (p.M != null && S.Fase == Fase.Lobby) Ordenar(p.M, p.Orden);
        }
        static readonly int[] Lugares = { 0, 1, Reglas.ManoIzq };
        static void Ordenar(Monito m, string[] orden)
        {
            string[] c = new string[3]; int[] n = new int[3]; for (int i = 0; i < 3; i++) { int k = m.CasillaDe(orden[i]); if (k < 0) return; c[i] = m.Items[k]; n[i] = m.Cantidad[k]; } for (int i = 0; i < 3; i++) if (Array.IndexOf(Lugares, m.CasillaDe(orden[i])) < 0) return;
            for (int i = 0; i < 3; i++) { m.Items[Lugares[i]] = c[i]; m.Cantidad[Lugares[i]] = n[i]; }
        }
        void Opcion(Puesto p, string clave, float valor)
        {
            int k = Array.IndexOf(Claves, clave); if (k < 0 || float.IsNaN(valor)) return; if (p.Slot != S.Anfitrion()) { S.Toast(p.Slot, "Eso lo decide el anfitrión", 2); return; }
            valor = Mate.Limitar((float)Math.Floor(valor), Minimo[k], Maximo[k]); S.Run.Opciones[clave] = valor; Hub(-1, "opcion|" + clave, 0, valor);
        }

        // ---------- elegir amigo ----------
        void Elegir(Puesto p, string ficha)
        {
            if (p.A.Ficha == ficha) return; FichaJugable f = S.Fichas.Jugable(ficha); if (f == null) return; Puesto o = null; for (int i = 0; i < puestos.Length; i++) { Puesto x = De(i); if (x != null && x != p && x.A.Ficha == ficha) o = x; }
            if (o == null) return; if (o.A.EsBot) { o.A.Ficha = p.A.Ficha; p.A.Ficha = ficha; return; }                      // la máquina siempre cede
            if (EnDisputa(p) || EnDisputa(o)) { S.Toast(p.Slot, "Ya se lo están jugando", 2); return; } if (o.Cayo) { S.Toast(p.Slot, f.Nombre + " ya está adentro. Elige a otro", 2); return; }
            Disputa d = new Disputa { Reta = p.Slot, Tiene = o.Slot, Ficha = ficha }; disputas.Add(d); Jugar(d);
        }
        bool EnDisputa(Puesto p) { foreach (Disputa d in disputas) if (d.Reta == p.Slot || d.Tiene == p.Slot) return true; return false; }
        void Jugar(Disputa d)
        {
            d.T = EsperaDisputa; d.JReta = d.JTiene = -1; string n = S.Fichas.Jugable(d.Ficha).Nombre, otra = d.Vueltas > 0 ? "Empate. De nuevo: " : ""; Puesto a = De(d.Reta), b = De(d.Tiene);
            Abrir(a, 0, "Cachipún por " + n, otra + b.A.Nombre + " también quiere ser " + n, TextosHub.Manos, EsperaDisputa, k => d.JReta = k); Abrir(b, 0, "Cachipún por " + n, otra + a.A.Nombre + " te lo quiere quitar", TextosHub.Manos, EsperaDisputa, k => d.JTiene = k);
        }
        void Cancelar(Disputa d) { disputas.Remove(d); if (puestos[d.Reta] != null) Cerrar(puestos[d.Reta]); if (puestos[d.Tiene] != null) Cerrar(puestos[d.Tiene]); }
        void TickDisputas(float dt)
        {
            for (int i = disputas.Count - 1; i >= 0; i--)
            {
                Disputa d = disputas[i]; d.T -= dt; if (d.T > 0f && (d.JReta < 0 || d.JTiene < 0)) continue; if (d.JReta < 0) d.JReta = S.Azar.Entre(0, 3); if (d.JTiene < 0) d.JTiene = S.Azar.Entre(0, 3);
                Puesto a = De(d.Reta), b = De(d.Tiene); if (a == null || b == null || b.A.Ficha != d.Ficha) { Cancelar(d); continue; }
                if (d.JReta == d.JTiene && ++d.Vueltas < 3) { Jugar(d); continue; } Cancelar(d);
                bool gana = Gana(d.JReta, d.JTiene); if (gana) { b.A.Ficha = a.A.Ficha; a.A.Ficha = d.Ficha; } string n = S.Fichas.Jugable(d.Ficha).Nombre, m = TextosHub.Manos[d.JReta] + " contra " + TextosHub.Manos[d.JTiene].ToLowerInvariant() + ": ";
                S.Toast(a.Slot, m + (gana ? "eres " : "no hay caso con ") + n, gana ? 1 : 2); S.Toast(b.Slot, m + (gana ? "perdiste a " : "sigues siendo ") + n, gana ? 2 : 1);
            }
        }
        /// <summary>0 piedra, 1 papel, 2 tijera.</summary>
        static bool Gana(int a, int b) { return (a - b + 3) % 3 == 1; }

        // ---------- caer ----------
        void Caer(Puesto p)
        {
            if (p.Cayo || !HayDisco) return; if (EnDisputa(p)) { S.Toast(p.Slot, "Primero terminen el cachipún", 2); return; } if (S.Fichas.Jugable(p.A.Ficha) == null) return;
            Armar(); p.Cayo = true; Encarnar(p, M(MedidasHub.Aparecer[p.Slot] + new V3(0, MedidasHub.AltoCaer, 0)), MedidasHub.RumboAparecer); p.M.Mov.Estado = Estado.Aire; p.M.Mov.EnSuelo = false;
            S.Visual("polvo", M(MedidasHub.Aparecer[p.Slot]), 1f, p.M.Id); S.Sonido("caida", M(MedidasHub.Aparecer[p.Slot]), 0.7f, 30f); S.Toast(-1, p.A.Nombre + " cayó a Candelaria de " + p.M.Ficha.Nombre, 0); PonerAlDia(p.Slot);
        }
        void Encarnar(Puesto p, V3 donde, float rumbo)
        {
            Monito m = S.NuevoMonito(S.Fichas.Jugable(p.A.Ficha)); m.Jugador = p.A.EsBot ? -1 : p.Slot; p.A.MonitoId = m.Id; p.M = m; if (p.Curadera < 0f) p.Curadera = p.A.EsBot ? S.Azar.Entre(30f, 60f) : CuraderaPrevia;
            m.Curadera = p.Curadera; m.Waja = p.Waja; m.Tragos = p.Tragos; m.Sueno = 0f; Bolsillear(m, p.Lucas); Ordenar(m, p.Orden); m.Poner(donde); m.Mov.Rumbo = m.Rumbo = rumbo; p.A.Entradas.Clear();
        }
        static void Bolsillear(Monito m, int lucas) { int k = m.CasillaDe(Cosas.Billetera); if (k >= 0) m.Cantidad[k] = 1 + lucas; }
        void Anotar(Puesto p) { Monito m = p.M; if (m == null) return; p.Curadera = m.Curadera; p.Waja = m.Waja; p.Tragos = m.Tragos; p.Lucas = m.Plata; }
        /// <summary>Lo que se perdió el que recién llega.</summary>
        void PonerAlDia(int slot)
        {
            Hub(slot, "musica|" + TextosHub.Canciones[cancion], cancion); Hub(slot, "pista", 0, pistaPrendida ? 1f : 0f); if (barraCerrada > 0f) Hub(slot, "barra", 0, 0f); foreach (string c in Claves) { float v; if (S.Run.Opciones.TryGetValue(c, out v)) Hub(slot, "opcion|" + c, 0, v); }
        }

        // ---------- listo y la salida ----------
        void AlListo(Puesto p)
        {
            if (p.Listo == p.A.Listo) return; p.Listo = p.A.Listo; int n = 0, t = 0; foreach (Puesto x in puestos) if (x != null && x.A == S.Asientos[x.Slot] && !x.A.EsBot) { t++; if (x.Cayo && x.A.Listo) n++; }
            S.Toast(-1, p.A.Nombre + (p.Listo ? " está listo (" + n + " de " + t + ")" : " se arrepintió: otra más"), p.Listo ? 1 : 0); if (p.Listo) DiceNpc(guardia, TextosHub.Guardia, 0.5f);
        }
        void TickSalida(float dt)
        {
            int n = 0, listos = 0; foreach (Puesto p in puestos) if (p != null && !p.A.EsBot) { n++; if (p.Cayo && p.A.Listo) listos++; }
            if (n == 0 || listos < n) { if (cuenta >= 0f) { cuenta = -1f; Hub(-1, "cuenta", 0, -1f); } return; }
            if (cuenta < 0f) { cuenta = Cuenta0; Hub(-1, "cuenta", 0, Cuenta0); S.Sonido("reja_abre", M(new V3(0, 1f, -8.8f)), 1f, 60f); DiceNpc(guardia, TextosHub.Guardia, 1f); return; }
            int antes = (int)Math.Ceiling(cuenta); cuenta -= dt; int ahora = (int)Math.Ceiling(cuenta); if (cuenta <= 0f) { S.Empezar(0); return; } if (ahora != antes) Hub(-1, "cuenta", 0, ahora);
        }

        // ---------- vida del módulo ----------
        public override void TerminarRun()
        {
            if (S.Fase == Fase.Lobby) foreach (Puesto p in puestos) if (p != null && p.Cayo) Anotar(p);
            Desarmar(); disputas.Clear(); bailando.Clear(); cuenta = -1f; recienSalieron = false; if (S.Fase != Fase.Lobby) foreach (Puesto p in puestos) if (p != null) p.NocheNueva();
        }
        /// <summary>Lo que tomaste, las lucas del zapato y los Instagram salen contigo. El que no cayó parte como cualquiera.</summary>
        public override void IniciarRun()
        {
            for (int i = 0; i < puestos.Length; i++)
            {
                Puesto p = De(i); if (p == null) continue; Monito m = S.Buscar(p.A.MonitoId) as Monito;
                if (m != null) { Ordenar(m, p.Orden); if (p.Cayo) { m.Curadera = p.Curadera; m.Waja = Math.Min(p.Waja, 0.6f); m.Tragos = p.Tragos; Bolsillear(m, p.Lucas); m.Contactos.AddRange(p.Contactos); } } p.NocheNueva();
            }
            foreach (Monito m in S.Monitos) m.Extra = (byte)Mate.Limitar((int)m.Curadera, 0, 100); recienSalieron = true;          // para que en la salida cada uno se tambalee según lo que tomó
        }
        /// <summary>El primer tick de la noche, con todos los módulos ya armados: avisa "salieron" y un "instagram" por cada contacto que trae alguien.</summary>
        public override void Tick(float dt)
        {
            if (recienSalieron) { recienSalieron = false; S.Aviso("salieron", null); foreach (Monito m in S.Monitos) foreach (string c in m.Contactos) S.Aviso("instagram", m, c); }
            TickBaile();
        }
        public override void TickLobby(float dt)
        {
            for (int i = 0; i < puestos.Length; i++)
            {
                Puesto p = De(i); if (p == null) continue; if (p.C != null && (p.C.Queda -= dt) <= 0f) { Charla c = p.C; Cerrar(p); c.Al(-1); } if (p.EsperaFrase > 0f) p.EsperaFrase -= dt; if (p.EsperaTrago > 0f) p.EsperaTrago -= dt;
                if (p.M != null && p.M.Ficha.Id != p.A.Ficha) { Anotar(p); V3 d = p.M.Mov.Pos; float r = p.M.Mov.Rumbo; Soltarse(p); S.QuitarMonito(p.M); Encarnar(p, d, r); S.Visual("estrellas", d + new V3(0, 1f, 0), 1f, p.M.Id); }          // se cambió de amigo en el guardarropía
            }
            TickDisputas(dt); if (!armada) return; TickBots(dt); TickBaile(); TickBarra(dt); TickGente(dt); TickSalida(dt);
        }
        public override void DespuesLobby(float dt) { if (armada) Resbalones(dt); }

        // ---------- conversaciones de tres respuestas ----------
        void Abrir(Puesto p, int npc, string quien, string frase, string[] r, float segundos, Action<int> al)
        { Cerrar(p); p.C = new Charla { Npc = npc, Queda = segundos, Al = al }; Hub(p.Slot, "charla|" + quien + "|" + frase + "|" + r[0] + "|" + r[1] + "|" + r[2], npc, segundos); }
        void Cerrar(Puesto p) { if (p.C == null) return; p.C = null; if (!p.A.EsBot) Hub(p.Slot, "charla"); }
    }
}
