using System;
using System.Collections.Generic;

namespace Cande
{
    // Lances que son juegos en plena calle, sin pantalla aparte.

    /// <summary>Medusa: todos en círculo mirando el suelo; a la cuenta de tres miran a alguien. Si dos se miran, de piedra.</summary>
    sealed class LanceMedusa : Lance
    {
        public const float Junta = 7f, Abajo = 2f, Elige = 0.9f, Respiro = 1.6f, Semi = 0.27f, Piedra = 4f, Sueno = 10f, Radio = 3.6f; public const int Rondas = 3, PremioMax = 6;
        sealed class Uno { public Cuerpo C; public bool Cayo; public Cuerpo Miro, Va; } readonly List<Uno> rueda = new List<Uno>(); float t; int ronda, fase = -1;
        public int Ronda { get { return ronda; } }
        public LanceMedusa() : base("medusa") { }
        public override bool Puede() { return Adelante(18f, 40f); }
        public override void Partir()
        {
            for (int i = 0; i < 3; i++) { V2 q = P + Mate.Dir(i * 2.09f) * 2f; Npc n = Traer("colado", q, Mate.Rumbo(P - q)); if (n != null) rueda.Add(new Uno { C = n }); } Cosa(TipoObjeto.Paquete, Piso(P), "tiza", 0.3f); Aviso("Unos curados juegan Medusa y les falta gente");
            Tecla(Piso(P), Radio, 0f, m => fase == -1 && !Esta(m) ? "Jugar Medusa" : null, m => { if (!Esta(m) && rueda.Count < 8) { rueda.Add(new Uno { C = m }); S.Toast(m, "Mira a alguien cuando griten. Si te mira de vuelta, pierdes", 0); if (Vivos == 1) t = T; } });
        }
        bool Esta(Cuerpo c) { for (int i = 0; i < rueda.Count; i++) if (rueda[i].C == c) return true; return false; }
        int Vivos { get { int n = 0; foreach (Uno u in rueda) if (u.C is Monito) n++; return n; } }
        public override void Tick(float dt)
        {
            for (int i = rueda.Count - 1; i >= 0; i--) { Monito m = rueda[i].C as Monito; if (m != null && (!m.EnPie || D(m) > Radio + 2.5f) || rueda[i].C.Borrar) rueda.RemoveAt(i); }
            if (fase == -1)
            {
                if (Vivos > 0 && T - t > 2f) { Monito a = Maquina(9f, m => !Esta(m)); if (a != null && S.Tick % 20 == 0 && rueda.Count < 8) { rueda.Add(new Uno { C = a }); S.Mandar(a, P + Mate.Dir(rueda.Count * 1.1f) * 2f); } }
                if (Vivos == 0 && T > 40f) { Fin = true; return; } if (Vivos == 0 || T - t < Junta) return; if (rueda.Count < 2) { Fin = true; return; } fase = 0; t = T; S.Decir(rueda[0].C, "¡Todos mirando pa abajo! Tres... dos... uno..."); return;
            }
            float f = T - t; if (fase == 0) { foreach (Uno u in rueda) { Monito m = u.C as Monito; if (m != null) m.Poner("quieto", 0.15f); } if (f < Abajo) return; fase = 1; t = T; foreach (Uno u in rueda) if (!(u.C is Monito) || !AyudaOla2.EsJugador((Monito)u.C)) u.Va = Elegir(u); S.Decir(rueda[0].C, "¡YA!"); S.Sonido("silbato", Piso(P), 0.8f, 30f); return; }
            if (fase == 1) { foreach (Uno u in rueda) { if (u.Va != null) u.C.Mov.Rumbo = Mate.Rumbo(u.Va.Mov.Pos.XZ - u.C.Mov.Pos.XZ); else { Monito m = u.C as Monito; if (m != null) { m.Mov.Rumbo = m.Ent.Rumbo; m.Poner("quieto", 0.15f); } } } if (f < Elige) return; Mirarse(); fase = 2; t = T; return; }
            if (f < Respiro) return; if (++ronda < Rondas && rueda.Count >= 2) { fase = 0; t = T; S.Decir(rueda[0].C, "Otra. Tres... dos... uno..."); return; } Pagar(); Fin = true;
        }
        /// <summary>La máquina repite a quién miró la mitad de las veces: se le puede leer.</summary>
        Cuerpo Elegir(Uno u) { if (u.Miro != null && Esta(u.Miro) && S.Azar.Prob(0.5f)) return u.Miro; for (int i = 0; i < 8; i++) { Uno o = S.Azar.Uno(rueda); if (o != u) return o.C; } return null; }
        void Mirarse()
        {
            foreach (Uno u in rueda) { u.Miro = null; float mejor = Semi, r = u.C.Mov.Rumbo; foreach (Uno o in rueda) if (o != u) { float d = Math.Abs(Mate.DifAngulo(r, Mate.Rumbo(o.C.Mov.Pos.XZ - u.C.Mov.Pos.XZ))); if (d < mejor) { mejor = d; u.Miro = o.C; } } u.Va = null; }
            bool alguno = false; foreach (Uno u in rueda) foreach (Uno o in rueda) if (o != u && u.Miro == o.C && o.Miro == u.C) { alguno = true; u.Cayo = true; S.Aturdir(u.C, Piedra); S.Visual("humo", u.C.Mov.Pos, 1f, u.C.Id); Monito m = u.C as Monito; if (m != null) { S.Tomar(m, 8f, "medusa"); S.Toast(m, "¡MEDUSA! De piedra", 2); } }
            if (alguno) { S.Decir(rueda[0].C, "¡MEDUSA!"); S.Sonido("grito", Piso(P), 0.8f, 35f); } else S.Decir(rueda[0].C, "Nadie. Qué cobardes");
        }
        void Pagar()
        {
            int limpios = 0, dado = 0; Uno solo = null; foreach (Uno u in rueda) if (!u.Cayo) { limpios++; solo = u; }
            foreach (Uno u in rueda) { Monito m = u.C as Monito; if (m == null) continue; S.Despabilar(m, Sueno); S.Parada(m, "medusa"); if (u.Cayo) continue; if (dado < PremioMax) { S.DarPlata(m, 2); dado += 2; } S.Toast(m, "Nadie te pilló los ojos", 1); if (limpios == 1 && solo == u) { m.Recarga = 0f; S.Toast(m, "Único que quedó: poder cargado", 1); } }
        }
    }

    /// <summary>El Bus: cuatro cartas seguidas en el capó de un auto. Se apuesta el trago, no la plata, y te puedes plantar.</summary>
    sealed class LanceBus : Lance
    {
        public const float PorCarta = 6f, Abierto = 80f; public static readonly int[] Paga = { 0, 1, 2, 3, 8 }; readonly Dictionary<int, int> viajes = new Dictionary<int, int>(); Monito m; int carta, a, b; float t; Npc chofer; V2 lado;
        public int Carta { get { return m != null ? carta : -1; } }
        static readonly string[,] Dice = { { "Rojo", "Negro", null, null }, { "Mayor", "Menor", null, null }, { "Dentro", "Fuera", null, null }, { "Corazón", "Pica", "Trébol", "Diamante" } };
        public LanceBus() : base("bus") { }
        public override bool Puede() { return Adelante(18f, 45f); }
        public override void Partir()
        {
            float r; V2 q = S.Mundo.PuntoAuto(P, out r); lado = Mate.Dir(r); V2 capo = P; chofer = Traer("colado", P + lado.Derecha * 1.2f, Mate.Rumbo(-lado.Derecha)); Cosa(TipoObjeto.Paquete, Piso(capo) + new V3(0, 0.9f, 0), "naipe"); Aviso("Hay un curado jugando El Bus en un capó");
            for (int i = 0; i < 4; i++) { int k = i; Tecla(Piso(capo + lado * ((i - 1.5f) * 1f)), 0.95f, 0f, x => x == m && carta < 4 && Dice[carta, k] != null ? Dice[carta, k] + Quedan() : null, x => Jugar(k)); }
            Tecla(Piso(capo - lado.Derecha * 0.9f), 2.4f, 0f, x => m == null ? Viajes(x) < 2 ? "Subirse al Bus (se apuesta el trago)" : null : x == m && carta > 0 ? "Plantarse y cobrar " + Paga[carta] + (Paga[carta] == 1 ? " luca" : " lucas") : null, x => { if (m == null) Subir(x); else if (x == m && carta > 0) Cobrar(); }, 0);
        }
        string Quedan() { return " (" + (int)Math.Ceiling(Math.Max(0f, PorCarta - t)) + ")"; }
        int Viajes(Monito x) { int n; viajes.TryGetValue(x.Id, out n); return n; }
        void Subir(Monito x) { m = x; carta = 0; t = 0f; viajes[x.Id] = Viajes(x) + 1; Di(x.Ficha.Nombre + " se subió al Bus. ¿Rojo o negro?"); S.Parada(x, "bus"); }
        void Di(string s) { if (chofer != null) S.Decir(chofer, s); if (m != null) S.Toast(m, s, 0); }
        static int Valor(int c) { return c % 13 + 1; }
        static bool Roja(int c) { return c / 13 == 0 || c / 13 == 3; }
        static string Nombre(int c) { int v = Valor(c); return (v == 1 ? "as" : v == 11 ? "jota" : v == 12 ? "reina" : v == 13 ? "rey" : v.ToString()) + " de " + (c / 13 == 0 ? "corazón" : c / 13 == 1 ? "pica" : c / 13 == 2 ? "trébol" : "diamante"); }
        /// <summary>Pinta: 0 corazón, 1 pica, 2 trébol, 3 diamante. Igual valor siempre pierde.</summary>
        void Jugar(int k)
        {
            if (m == null || carta > 3) return; int c = S.Azar.Entre(0, 52), v = Valor(c); bool bien; switch (carta) { case 0: bien = Roja(c) == (k == 0); a = v; break; case 1: bien = k == 0 ? v > a : v < a; b = v; break; case 2: { int lo = Math.Min(a, b), hi = Math.Max(a, b); bien = k == 0 ? v > lo && v < hi : v < lo || v > hi; break; } default: bien = c / 13 == k; break; }
            t = 0f; S.Sonido("compra", Piso(P), 0.5f, 15f); if (!bien) { Perder("Salió " + Nombre(c) + ". Bájate del Bus"); return; } carta++; if (carta == 4) { Di("¡" + Nombre(c) + "! Le ganaste al Bus"); S.Visual("confeti", m.Pos + new V3(0, 1.8f, 0), 2f, m.Id); m.Recarga = 0f; Cobrar(); return; }
            Di("Salió " + Nombre(c) + ". " + (carta == 1 ? "¿Mayor o menor?" : carta == 2 ? "¿Dentro o fuera?" : "¿Qué pinta?") + " O te plantas");
        }
        void Perder(string s) { Monito x = m; Di(s); m = null; S.Tomar(x, 6f * (carta + 1), "bus"); carta = 0; }
        void Cobrar()
        {
            Monito x = m; S.DarPlata(x, Paga[carta]); if (carta >= 2) { Monito o = S.MonitoCerca(x.Pos, 6f, q => q != x); if (o != null) { S.Tomar(o, 8f, "bus"); S.Toast(o, x.Ficha.Nombre + " te regaló un trago del Bus", 0); S.Decir(x, "Regalo uno"); } } S.Despabilar(x, 3f * carta); m = null; carta = 0;
        }
        public override void Tick(float dt)
        {
            if (m != null) { if (!m.EnPie || D(m) > 5f) { m = null; carta = 0; } else if ((t += dt) > PorCarta) Perder("Se te fue el Bus"); m?.Poner("respeto_bus", 0.2f); } if (m == null && (T > Abierto || T > 25f && !AlgunoCerca(45f))) Fin = true;
        }
    }

    /// <summary>Guerra de espadas de cartón: todos contra todos, tres toques y afuera. Nadie sale herido, solo despeinado.</summary>
    sealed class LanceEspadas : Lance
    {
        public const float Junta = 8f, Dura = 25f, Sueno = 8f; public const int Toques = 3; sealed class Uno { public Cuerpo C; public int Queda = Toques, Dio; public float Espera; } readonly List<Uno> van = new List<Uno>(); bool guerra; float t = -1f;
        public LanceEspadas() : base("espadas") { }
        public override bool Puede() { return Adelante(16f, 40f); }
        public override void Partir()
        {
            Cosa(TipoObjeto.Paquete, Piso(P), "tubos", 0.8f); AyudaOla2.AlGrupo(S, "Risv", "¿GUERRA DE ESPADAS?"); Aviso("Hay un montón de tubos fosforescentes en la vereda");
            Tecla(Piso(P), 2.6f, 0f, m => !guerra && De(m) == null && van.Count < 8 ? "Agarrar una espada de cartón" : null, m => Entrar(m));
        }
        Uno De(Cuerpo c) { foreach (Uno u in van) if (u.C == c) return u; return null; }
        void Entrar(Monito m) { if (!S.Dar(m, "tubo_carton", 5)) { S.Toast(m, "Necesitas una mano libre", 2); return; } van.Add(new Uno { C = m }); if (t < 0f) { t = T; S.Toast(m, "Tres toques y quedas fuera. Empieza en " + (int)Junta + " s", 0); } }
        public override void Tick(float dt)
        {
            for (int i = van.Count - 1; i >= 0; i--) { Monito m = van[i].C as Monito; if (van[i].C.Borrar || m != null && (!m.EnPie || D(m) > 16f)) van.RemoveAt(i); else if (van[i].Espera > 0f) van[i].Espera -= dt; }
            if (!guerra)
            {
                if (t < 0f) { if (T > 40f) Fin = true; return; } if (van.Count == 0) { Fin = true; return; } if (S.Tick % 25 == 0 && van.Count < 6) { Monito a = Maquina(14f, m => De(m) == null); if (a != null) Entrar(a); } if (T - t < Junta) return;
                guerra = true; t = T; while (van.Count < 4) { Npc n = Traer("colado", P + Mate.Dir(van.Count * 1.7f) * 3f); if (n == null) break; van.Add(new Uno { C = n }); } if (van.Count < 2) { Fin = true; return; } S.Toast(-1, "¡GUERRA DE ESPADAS!", 0); S.Sonido("silbato", Piso(P), 1f, 40f); return;
            }
            foreach (Uno u in van) if (u.C is Monito) u.C.Poner("escudo", 0.2f);          // con espadas de cartón nadie se cae ni pierde las cosas
            foreach (Uno u in van)
            {
                Npc n = u.C as Npc; if (n == null || n.Mov.Estado == Estado.Flop || n.Tiene("aturdido")) continue; Uno o = null; float md = 14f; foreach (Uno x in van) if (x != u) { float d = V3.Dist(x.C.Mov.Pos, n.Mov.Pos); if (d < md) { md = d; o = x; } } if (o == null) continue;
                Andar(n, o.C.Mov.Pos.XZ, md > 1.3f ? 3.4f : 0.5f); if (md < 1.6f && u.Espera <= 0f) { u.Espera = 1.7f; if (S.Azar.Prob(0.4f)) Toque(u, o); if (Fin) return; break; }
            }
            Uno solo = van.Count == 1 ? van[0] : null; if (solo == null && T - t < Dura) return; foreach (Uno u in van) if (solo == null || u.Queda * 10 + u.Dio > solo.Queda * 10 + solo.Dio) solo = u; Ganar(solo);
        }
        public override void AlGolpear(Monito m, Cuerpo c) { if (!guerra) return; Uno u = De(m), o = De(c); if (u != null && o != null) Toque(u, o); }
        void Toque(Uno de, Uno a)
        {
            if (Fin || a.C is Monito && ((Monito)a.C).SinDano > 0f) return; de.Dio++; a.Queda--; S.Sonido("golpe", a.C.Mov.Pos, 0.6f, 25f); S.Visual("chispas", a.C.Mov.Pos + new V3(0, 1.2f, 0), 1f, a.C.Id); Monito m = a.C as Monito; if (m != null) { S.Despabilar(m, Sueno); m.Mov.Vel = m.Mov.Vel + (AyudaOla2.Desde(de.C.Mov.Pos, m.Mov.Pos) * 3f).Con(0f); m.SinDano = Math.Max(m.SinDano, 0.8f); } else S.Aturdir(a.C, 0.5f);
            if (a.Queda > 0) { if (m != null) S.Toast(m, "Te quedan " + a.Queda + " toques", 2); return; } van.Remove(a); if (m != null) { while (m.TieneItem("tubo_carton") && S.Quitar(m, "tubo_carton")) { } S.Toast(m, "Quedaste fuera de la guerra", 2); } else a.C.Poner("aturdido", 3f); if (van.Count == 1) Ganar(van[0]);
        }
        void Ganar(Uno u)
        {
            if (Fin) return; Fin = true; if (u == null) return; S.Decir(u.C, "¡UNLIMITED POWER!"); S.Sonido("victoria", u.C.Mov.Pos, 0.8f, 40f); Monito m = u.C as Monito; foreach (Uno x in van) { Monito o = x.C as Monito; if (o != null && x != u) while (o.TieneItem("tubo_carton") && S.Quitar(o, "tubo_carton")) { } } foreach (Monito o in S.Monitos) if (o.EnPie && D(o) < 16f) S.Parada(o, "espadas"); if (m == null) return; m.Recarga = 0f; S.DarPlata(m, 2); S.Toast(m, "Ganaste la guerra: 2 lucas, poder cargado y el tubo es tuyo", 1);
        }
    }

    /// <summary>Hoyo en uno, a la tercera: la pelota se empuja con el cuerpo. Las dos primeras fallan por un pelo y la tercera entra siempre.</summary>
    sealed class LanceHoyoEnUno : Lance
    {
        public const float Rueda = 1.4f, Abierto = 70f; Objeto pelota; V2 hoyo, de, a; float t = -1f; int van; Monito ultimo;
        public int Intentos { get { return van; } }
        public LanceHoyoEnUno() : base("hoyo_en_uno") { }
        public override bool Puede() { return Adelante(15f, 38f); }
        public override void Partir()
        { hoyo = P; de = S.Mundo.Caminable(P + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 4f); pelota = Cosa(TipoObjeto.Paquete, Piso(de), "pelota_golf", 0.3f); Cosa(TipoObjeto.Paquete, Piso(hoyo), "banderin", 0.3f); Aviso("Hay un banderín de golf en plena calle. Empuja la pelota"); }
        public override void Tick(float dt)
        {
            if (t < 0f)
            {
                foreach (Monito m in S.Monitos) if (AyudaOla2.Afuera(m) && m.Mov.Vel.XZ.Largo > 1.2f && V2.Dist(m.Mov.Pos.XZ, pelota.Pos.XZ) < 0.85f && Math.Abs(m.Mov.Pos.Y - pelota.Pos.Y) < 1.5f) { t = 0f; van++; ultimo = m; de = pelota.Pos.XZ; V2 d = (hoyo - de).Largo2 > 0.01f ? (hoyo - de).Normal : new V2(0, 1); a = van >= 3 ? hoyo : van == 1 ? hoyo + d * 2.6f + d.Derecha * 0.25f : hoyo - d.Derecha * 2.8f; S.Sonido("pelotazo", pelota.Pos); break; }
                if (t < 0f && (T > Abierto || T > 25f && !AlgunoCerca(45f))) Fin = true; return;
            }
            t += dt; float k = Mate.Uno(t / Rueda); V2 q; if (van == 2) { float g = k * 2f - 1f; V2 r = de - hoyo; q = g < 0f ? V2.Mezcla(de, hoyo + r.Normal * 0.25f, Mate.Suave(k * 2f)) : V2.Mezcla(hoyo + Mate.Dir(Mate.Rumbo(r) + g * 7f) * 0.25f, a, g * g); } else q = V2.Mezcla(de, a, Mate.Suave(k)); pelota.Pos = q.Con(S.Mundo.Suelo(q.X, q.Z, pelota.Pos.Y + 0.5f) + 0.05f); pelota.Rumbo += 9f * dt; if (k < 1f) return; t = -1f;
            if (van < 3) { S.Toast(ultimo, van == 1 ? "¡Se pasó por un pelo!" : "Dio la vuelta al hoyo y se salió. No puede ser", 2); S.Sonido("risa", pelota.Pos, 0.5f, 25f); P = pelota.Pos.XZ; return; }
            S.Toast(-1, "¡HOYO EN UNO! (en la tercera oportunidad): " + ultimo.Ficha.Nombre, 1); S.Visual("confeti", Piso(hoyo) + new V3(0, 1f, 0), 4f); S.Sonido("victoria", Piso(hoyo), 1f, 60f); foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && AyudaOla2.Dist(m, hoyo) < 14f) { S.Parada(m, "hoyo_en_uno"); S.Despabilar(m, 6f); } if (ultimo.EnPie) S.DarPlata(ultimo, 2); Fin = true;
        }
    }

    /// <summary>Fogón: se mantiene la E para tostar y se suelta cuando está dorado. El calor da sueño.</summary>
    sealed class LanceFogon : Lance
    {
        public const float Desde = 5f, Hasta = 7.5f, Tope = 9f, Dura = 65f, Calor = 15f, SuenoSeg = 1f; public const int PorPersona = 3; readonly Dictionary<int, float> tuesta = new Dictionary<int, float>(), cerca = new Dictionary<int, float>(); readonly Dictionary<int, int> van = new Dictionary<int, int>(), antorcha = new Dictionary<int, int>(); Interactuable fuego; float juntos; bool cargado;
        public LanceFogon() : base("fogon") { }
        public override float Peso() { return (S.Run.Mods & Modificador.CorteDeLuz) != 0 ? 2f : 1f; }
        public override bool Puede() { return Adelante(18f, 42f); }
        public override void Partir()
        {
            Cosa(TipoObjeto.Vela, Piso(P), "fogon", 1f); for (int i = 0; i < 2; i++) { V2 q = P + Mate.Dir(i * 2.4f + 0.7f) * 2.2f; Traer("colado", q, Mate.Rumbo(P - q)); } Aviso("Unos cabros sin luz prendieron un fogón y convidan malvaviscos");
            fuego = Tecla(Piso(P), 2.6f, 60f, m => Van(m) >= PorPersona ? null : Tostando(m) >= Desde ? "¡SUÉLTALO, está dorado!" : Tostando(m) > 0f ? "Tostando... todavía blanco" : "Tostar un malvavisco (mantén y suelta)", m => { });
        }
        int Van(Monito m) { int n; van.TryGetValue(m.Id, out n); return n; }
        float Tostando(Monito m) { float t; tuesta.TryGetValue(m.Id, out t); return t; }
        public override void Tick(float dt)
        {
            int hay = 0; foreach (Monito m in S.Monitos)
            {
                if (!m.EnPie || m.Fantasma) { tuesta.Remove(m.Id); continue; } if (D(m) < 4f) { hay++; float c; cerca.TryGetValue(m.Id, out c); cerca[m.Id] = c += dt; if (c > Calor) m.Sueno = Math.Min(99f, m.Sueno + SuenoSeg * dt); if (c > 6f) S.Parada(m, "fogon"); }
                float t = Tostando(m); if (m.Usando == fuego.Id && m.TUsando > 0f) { t += dt; tuesta[m.Id] = t; m.Quieto = 0f; if (t < Tope) continue; } if (t <= 0f) continue; tuesta[m.Id] = 0f; van[m.Id] = Van(m) + 1; m.Usando = 0; m.TUsando = 0f; m.EntAntes.Botones |= Boton.Usar; Comer(m, t);
            }
            juntos = hay >= 3 ? juntos + dt : 0f; if (juntos > 20f && !cargado) { cargado = true; foreach (Monito m in S.Monitos) if (m.EnPie && D(m) < 4f) { m.Recarga = 0f; S.Toast(m, "Buena conversa: poder cargado", 1); } }
            if (S.Tick % 40 == 0) { S.Visual("humo", Piso(P) + new V3(0, 0.8f, 0), 1f); foreach (Monito a in S.Monitos) if (!AyudaOla2.EsJugador(a) && AyudaOla2.Libre(a) && D(a) < 5f && Van(a) < 2 && S.Azar.Prob(0.12f)) { van[a.Id] = Van(a) + 1; Comer(a, S.Azar.Entre(3f, 9f)); } }
            foreach (Monito m in S.Monitos) { int q; if (!antorcha.TryGetValue(m.Id, out q) || S.Tick > q || !m.EnPie || S.Tick % 20 != 0) continue; S.Visual("chispas", m.Pos + new V3(0, 1.6f, 0), 1f, m.Id); S.Aviso("susto", m, "4"); foreach (Npc n in S.Npcs) if (Comun(n) && V3.Dist(n.Pos, m.Pos) < 4f) S.Aturdir(n, 0.6f); }
            if (T > Dura || T > 25f && !AlgunoCerca(45f)) Fin = true;
        }
        void Comer(Monito m, float t)
        {
            if (t < Desde) { S.Curar(m, 4f); S.Toast(m, "Crudo. Igual te lo comiste", 0); } else if (t < Hasta) { S.Curar(m, 15f); m.Curadera = Math.Max(Math.Min(m.Curadera, Reglas.CuraderaPiso), m.Curadera - 8f); if (Van(m) == 2) S.Dar(m, "malvavisco"); S.Toast(m, "¡Doradito! +15 de vida", 1); S.Visual("estrellas", m.Pos + new V3(0, 1.6f, 0), 1f, m.Id); }
            else { m.Vida = Math.Max(10f, m.Vida - 3f); antorcha[m.Id] = S.Tick + 20 * Reglas.Hz; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "antorcha", A = m.Id, N = 20f, Pos = m.Pos, Para = -1 }); S.Toast(m, "Se prendió: ahora es una antorcha (20 s)", 0); } S.Sonido("comer", m.Pos, 0.6f, 12f);
        }
    }
}
