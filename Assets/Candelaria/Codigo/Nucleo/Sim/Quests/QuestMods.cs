using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Sí o sí fue el mods (COLA punto 2: la quest de Rive Mods). Rive está sacando "el parche de la noche" y le faltan testers. Sale lejos de los lugares de su encuentro (EncMods, en el McDo), para que no haya dos Rive.
    /// 1 no prende: empujarle el auto (regala un mod) · 2 los pendrives: tres sin etiqueta botados por ahí; cada uno que recoges lo pruebas (sale bueno o "obviamente era fake")
    /// · 3 instalar el parche: el minijuego de los mods · 4 en producción: "All the mods" para todos y llegar al server (el auto se va a otra cuadra; hasta dos se cuelgan del maletero, y en la primera curva se cae alguno)
    /// · 5 el patch note: la caja de donuts y, al que tenga sueño, dormir en el auto (final Dormí en el auto del Mods).
    /// </summary>
    public sealed class QuestMods : Quest
    {
        public const float Empuje = 3f, Beta = 32f, Llega = 12f, Sube = 7f, Despedida = 60f, Vel = 8.5f, Curva = 0.8f, SeCae = 0.3f;
        public const int Pendrives = 3, Maletero = 2;
        /// <summary>Donde se pone el encuentro de los mods: la quest va a 160 m de esos lugares.</summary>
        static readonly string[] Suyos = { "mcdonalds", "portal", "copec_trapenses", "shell_trapenses" };
        static readonly string[] FRive = { "Está en beta. Tú también estás en beta", "No es un bug, es una función", "Noventa y nueve por ciento... ya casi...", "Key europea, no necesitas VPN", "Es fake, pero fake del bueno", "Te lo parcho, te lo buffeo, te lo dejo sano", "Yo no vendo, yo comparto con costo" };
        static readonly string[] Fake = { "Obviamente era fake", "Era un virus. Pero un virus simpático", "Ese pendrive era de otro mods", "Venía con publicidad" };

        Npc riv; Auto auto; Monito foco; V2 parqueo, server; float rumbo, giro, rumboAntes, tDice, tParte, tBeta, tAdios; int iRuta, juntados, total; bool dijo, enMini, maneja, curva, tarde, llego, copia;
        readonly List<V2> ruta = new List<V2>(); readonly List<Objeto> pens = new List<Objeto>(); readonly List<Monito> colgados = new List<Monito>(); Interactuable tGancho;

        public Npc Rive { get { return riv; } }
        public Auto Auto { get { return auto; } }
        public int Juntados { get { return juntados; } }
        public int Total { get { return total; } }
        public IList<Objeto> Pens { get { return pens; } }
        public IList<Monito> Colgados { get { return colgados; } }
        public V2 Server { get { return server; } }
        public bool Tarde { get { return tarde; } }

        public QuestMods() : base("mods", "Sí o sí fue el mods", "No prende", "Los pendrives", "Instalar el parche", "Probarlo en producción", "El patch note") { }

        // ---------- el gancho ----------
        public override bool Buscar(out V3 donde)
        {
            donde = default(V3); if (Anda("rive_mods") || !HayCupo()) return false; foco = null; int n = 0;
            foreach (Monito m in S.Monitos) if (Persona(m) && AyudaOla2.Libre(m) && AyudaOla2.Afuera(m) && Q.LejosDeLaDisco(m.Pos.XZ) && S.Azar.Prob(1f / ++n)) foco = m;
            if (foco == null) return false; V2 p; if (!Sitio(foco.Pos.XZ, 22f, 40f, out p)) return false;
            float r; V2 a = S.Mundo.PuntoAuto(p, out r); if (V2.Dist(a, p) > 16f || !Q.LejosDeLaDisco(a) || !LejosDeLoSuyo(a)) return false; parqueo = a; rumbo = r; donde = Suelo(a); return true;
        }
        bool LejosDeLoSuyo(V2 p) { if (Q.SinReglas) return true; foreach (string id in Suyos) { Lugar l = S.Mundo.BuscarLugar(id); if (l != null && V2.Dist(l.Entrada, p) < 160f) return false; } return true; }
        protected override void AlOfrecer(V3 donde)
        {
            auto = PonerAuto(TipoAuto.RiveMods, parqueo, rumbo); V2 d = Mate.Dir(rumbo); riv = Poner("rive_mods", parqueo + d.Derecha * 2.6f, rumbo); if (riv == null) { Cerrar(EstadoQuest.Dejada, ""); return; }
            riv.Vida = riv.VidaMax = 999f; juntados = total = 0; colgados.Clear(); pens.Clear(); dijo = tarde = maneja = enMini = curva = llego = copia = false; giro = 0f;
            tGancho = Tecla(riv.Pos, 3f, 0f, m => dijo && Etapa == EstadoQuest.Ofrecida ? "Escuchar al Mods" : null, Empezar, 3); tGancho.Sigue = riv.Id; Toca("Un auto con neón te hace cambio de luces", donde);
        }
        protected override void Esperar(float dt)
        {
            if (riv == null) return; Monito c = JugadorCerca(riv.Pos, 26f); if (c == null) return; Mirar(riv, c.Pos);
            if (!dijo) { dijo = true; Luces(); Di("Epa, compa. Tengo un trabajito. Pagado en mods"); S.Toast(c, "Rive Mods te hace cambio de luces. E para escucharlo", 1); Toca("Rive Mods tiene un trabajito: escúchalo", riv.Pos); }
            else Charla(riv, FRive, ref tDice, dt, 9f);
        }
        void Luces() { V3 f = auto.Pos + (Mate.Dir(auto.Rumbo) * 2.2f).Con(0.7f); S.Visual("luz", f, 5f); S.Sonido("bocina", auto.Pos, 0.25f, 18f); }
        void Di(string frase) { if (riv == null || riv.Borrar) return; S.Decir(riv, frase); Guino("palacios", riv.Pos, 9f, "Porfavor no rive slang"); }          // si Palacios anda cerca cuando Rive habla, contesta solo (su ficha)
        V3 Atras() { return Suelo(auto.Pos.XZ - Mate.Dir(auto.Rumbo) * 2.7f); }

        // ---------- 1. no prende ----------
        protected override void AlEmpezar(Monito m)
        {
            tGancho.Borrar = true; Di("No prende. Otra vez. Empújenlo y te regalo un mod. Full vanilla no: uno bueno"); Toca("El auto del Mods no prende: empújenlo desde atrás", Atras());
            Tecla(Atras(), 2.6f, Empuje, x => Paso == 0 ? "Empujar el auto del Mods" : null, Empujar, 3);             if (!Guino("risv", riv.Pos, 12f, "¿Risv Mods? Ni la organización lo sabe")) Guino("beals", riv.Pos, 12f, "Rivemodz. Lo escribí yo");
        }
        void Empujar(Monito m)
        {
            if (Paso != 0) return; Meter(m); Monito b = Maquina(m.Pos, 8f); if (b != null) { Meter(b); S.Decir(b, "Yo empujo. Yo empujo"); }
            S.Sonido("motor", auto.Pos, 1f, 30f); S.Visual("humo", auto.Pos - (Mate.Dir(auto.Rumbo) * 2.4f).Con(-0.4f), 2f); Luces(); Di("¡Prendió! Te regalo uno: pata de fibra. No es fake. Casi");
            Premiar(m, riv, "pila"); m.Poner("rapido_mods", 8f, 1.35f); S.Visual("vapor", m.Pos, 1f, m.Id); Avanzar("Prendió el auto del Mods"); Botar();
        }

        // ---------- 2. los pendrives ----------
        void Botar()
        {
            pens.Clear(); juntados = 0; V2 de = auto.Pos.XZ;
            for (int i = 0; i < Pendrives; i++) for (int k = 0; k < 6; k++)
            {
                V2 p; if (!Sitio(de, 40f, 110f, out p)) continue; bool lejos = true; foreach (Objeto o in pens) lejos &= V2.Dist(o.Pos.XZ, p) > 30f; if (!lejos) continue;
                Objeto x = Dejar(TipoObjeto.Utileria, Suelo(p) + new V3(0, 0.05f, 0), "", (byte)Utileria.Pendrive); x.Marcar(Marca.Brillo, true); pens.Add(x);
                Tecla(x.Pos, 2.2f, 0f, m => !x.Borrar && Paso == 1 ? "Recoger un pendrive sin etiqueta" : null, m => Recoger(m, x), 4); break;
            }
            total = pens.Count; Di("Al empujar se me cayeron los pendrives. Son " + (total > 0 ? total.ToString() : "tres") + ". Sin etiqueta. Uno es el server");
            if (total == 0) { Avanzar("Los pendrives estaban en la guantera"); PonerParche(); return; } Contar();
        }
        void Contar() { Toca("Recojan los pendrives sin etiqueta (" + juntados + " de " + total + "). Cada uno trae un mod: bueno o fake"); }
        void Recoger(Monito m, Objeto o)
        {
            if (Paso != 1 || o.Borrar) return; o.Borrar = true; juntados++; Meter(m); Probar(m, S.Azar.Prob(0.7f));
            if (juntados < total) { Contar(); return; } Avanzar("Están los " + total + " pendrives"); PonerParche();
        }
        /// <summary>Lo que trae un pendrive (o un parche que salió malo): los mods del encuentro, en corto.</summary>
        void Probar(Monito m, bool bueno)
        {
            S.Sonido("aguja", m.Pos, 0.6f, 18f);
            if (bueno)
            {
                switch (S.Azar.Entre(0, 4))
                {
                    case 0: { int n = 0; foreach (Npc x in S.Npcs) if (x.Hostil && !x.Borrar && V3.Dist(x.Pos, m.Pos) < 45f) { x.Poner("marcada", 12f); n++; } S.Toast(m, n > 0 ? "Ojitos: ves a las enemigas a través de las paredes" : "Ojitos: no hay nadie que mirar. Igual funciona", 1); break; }
                    case 1: m.Poner("rapido_mods", 8f, 1.4f); S.Visual("vapor", m.Pos, 1f, m.Id); S.Toast(m, "Pata de fibra: corres más 8 segundos", 1); break;
                    case 2: m.Poner("invisible", 8f); S.Visual("teleport", m.Pos, 1f, m.Id); S.Toast(m, "Cachitos: 8 segundos sin que te reconozca nadie", 1); break;
                    default: m.Recarga = 0f; S.Visual("luz", m.Pos + new V3(0, 1f, 0), 1.5f, m.Id); S.Toast(m, "RAM europea: el poder, listo", 1); break;
                }
                return;
            }
            switch (S.Azar.Entre(0, 3))
            {
                case 0: Tiron(m); m.Poner("lento_lag", 4f, 0.6f); S.Toast(m, "Laggeas", 2); break;
                case 1: m.Poner("marcada", 8f); S.Toast(m, "Salió al revés: las enemigas te ven a ti", 2); break;
                default: S.Sonido("bocina", m.Pos, 1f, 60f); S.Aviso("ruido", m, "40"); S.Toast(m, "Se te pegó la bocina en la cabeza", 2); break;
            }
            S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = m.Ficha.Nombre + ": \"" + S.Azar.Uno(Fake) + "\"", N = 0, Pos = m.Pos, Para = -1, Radio = 18f }); Guino("pablo", m.Pos, 15f, "Sí o sí fue el mods");
        }
        void Tiron(Monito m)
        {
            if (!m.EnPie || m.Mini != "" || m.CargadoPor != 0 || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) return; Choque c; V3 p = S.Mundo.Mover(m.Mov.Pos, (Mate.Dir(m.Mov.Rumbo) * -3f).Con(0f), Reglas.Radio, Reglas.Alto, out c);
            p.Y = S.Mundo.Suelo(p.X, p.Z, m.Mov.Pos.Y); m.Mov.Pos = m.Pos = p; S.Visual("teleport", p, 1f, m.Id);
        }

        // ---------- 3. instalar el parche ----------
        void PonerParche() { Toca("Vuelvan donde el Mods a instalar el parche", Atras()); Tecla(Atras(), 2.8f, 0f, x => Paso == 2 && !enMini ? "Instalar el parche (All the mods)" : null, Instalar, 3); }
        void Instalar(Monito m)
        {
            if (Paso != 2 || enMini) return; Meter(m); JuegoMini j = Minis.Mods("all_the_mods", "All the mods"); Di("Noventa y nueve por ciento... ya casi..."); Guino("tuto", riv.Pos, 14f, "La RAM europea te la vendo a doce lucas. Definitivo");
            enMini = Q.Minis.Abrir(m, new PedidoMini { Juego = j, Base = 0.12f }, (q, pts) =>
            {
                enMini = false; if (Paso != 2 || Etapa != EstadoQuest.Activa) return; float r = MinisParadas.Resultado(j, pts); if (r < 0f) return;
                if (r >= 1f) { Di("¡Cien por ciento! Instalado. La garantía dura hasta que arranco"); Premiar(q, riv, "poder"); Avanzar("Parche instalado: All the mods"); Produccion(); return; }
                if (r >= 0.5f) { Di("Se pegó en el noventa y nueve. Otra"); S.Toast(q, "Quedó en 99%. Otra vez", 0); return; }
                Di("Obviamente era fake. Otra, compa"); Probar(q, false);
            });
            if (!enMini) S.Toast(m, "Ahora no se puede: termina lo que estás haciendo", 2);
        }

        // ---------- 4. probarlo en producción ----------
        void Produccion()
        {
            bool hay = false; for (int i = 0; i < 6 && !hay; i++) { V2 p; if (!Sitio(auto.Pos.XZ, 120f, 200f, out p)) continue; float r; V2 a = S.Mundo.PuntoAuto(p, out r); if (LejosDeLoSuyo(a) && Q.LejosDeLaDisco(a) && S.Mundo.RutaAuto(auto.Pos.XZ, a, ruta) && ruta.Count > 0) { V2 fin = ruta[ruta.Count - 1]; if (LejosDeLoSuyo(fin) && Q.LejosDeLaDisco(fin)) { server = fin; hay = true; } } }          // el server es donde de verdad estaciona: la ruta termina en la calle más cercana, no en el punto pedido
            if (!hay) { server = S.Mundo.Caminable(auto.Pos.XZ + Mate.Dir(auto.Rumbo) * 120f); ruta.Clear(); ruta.Add(server); }
            iRuta = 0; tParte = Sube; tBeta = Beta; Reloj = Beta; maneja = curva = tarde = llego = false; giro = 0f; rumboAntes = auto.Rumbo; colgados.Clear();
            foreach (Monito m in S.Monitos) if (!m.Fantasma && m.EnPie && V3.Dist(m.Pos, auto.Pos) < 30f && (Metidos.Contains(m) || m.Jugador < 0)) Parchar(m);
            Di("Está en beta. Ustedes también. Nos vemos en el server: donde estacione. Cuélguense del maletero o corran");
            Toca("¡All the mods! Lleguen al server antes de que se acabe. Hasta dos se cuelgan del maletero", Suelo(server));
            Interactuable t = Tecla(auto.Pos, 3.4f, 0.4f, x => Paso == 3 && !maneja && colgados.Count < Maletero && !colgados.Contains(x) ? "Colgarse del maletero del Mods" : null, Colgar, 4); t.Sigue = auto.Id;
            Guino("kevin", riv.Pos, 14f, "¿Dónde está el patch note?");
        }
        void Parchar(Monito m)
        {
            Meter(m); m.Poner("rapido_mods", Beta, 1.3f); m.Poner("pila_infinita", Beta); S.Visual("luz", m.Pos + new V3(0, 1f, 0), 1.5f, m.Id);
            foreach (Npc x in S.Npcs) if (x.Hostil && !x.Borrar && V3.Dist(x.Pos, m.Pos) < 45f) x.Poner("marcada", Beta); if (m.Jugador >= 0) S.Toast(m, "All the mods: corres más, no te cansas y ves a las enemigas (" + (int)Beta + " s)", 1);
        }
        void Colgar(Monito m)
        {
            if (Paso != 3 || maneja || colgados.Count >= Maletero || colgados.Contains(m) || m.CargadoPor != 0) return; Meter(m); S.Soltar(m); colgados.Add(m); m.Mov.Estado = Estado.EnAuto; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); m.Usando = 0; m.TUsando = 0f; Sostener();
            S.Decir(m, colgados.Count == 1 ? "Me cuelgo. Si me caigo, fue el mods" : "Yo también. ¿Cabe? Cabe"); S.Sonido("golpe", auto.Pos, 0.4f, 12f);
        }
        /// <summary>Los colgados van sentados atrás, en el maletero abierto.</summary>
        void Sostener()
        {
            V2 d = Mate.Dir(auto.Rumbo);
            for (int i = colgados.Count - 1; i >= 0; i--) { Monito m = colgados[i]; if (m.Mov.Estado != Estado.EnAuto || m.Llego) { colgados.RemoveAt(i); if (!m.Llego) { V2 q = S.Mundo.Caminable(auto.Pos.XZ - d * 3.4f); m.Poner(q.Con(S.Mundo.Suelo(q.X, q.Z, auto.Pos.Y + 1f))); m.Mov.EnSuelo = true; } continue; } V2 p = auto.Pos.XZ - d * 2.2f + d.Derecha * (i == 0 ? 0.42f : -0.42f); m.Mov.Pos = m.Pos = p.Con(auto.Pos.Y + 0.55f); m.Mov.Rumbo = m.Rumbo = auto.Rumbo + Mate.PI; m.Mov.Vel = new V3(0, 0, 0); m.Quieto = 0f; }
        }
        void Bajar(Monito m, bool cae)
        {
            colgados.Remove(m); V2 d = Mate.Dir(auto.Rumbo); S.Dejar(m, auto.Pos.XZ - d * 3.6f + d.Derecha * (cae ? 1.5f : 0.8f), auto.Pos.Y); if (!cae) return;
            S.Danar(m, null, 10f, "se cayó del maletero del Mods"); if (m.EnPie) S.Flop(m, (d * -3f + d.Derecha * 2f).Con(2.5f), 1.3f); S.Toast(m, "Te caíste en la primera curva. Fue el mods", 2); Di("¡Se cayó uno! No hay reembolso");
        }
        void Producir(float dt)
        {
            tBeta -= dt; Reloj = Math.Max(0f, tBeta); if (tBeta <= 0f && !tarde) { tarde = true; S.Toast(-1, "Se acabó el All the mods. Igual lleguen al server", 0); }
            if (!maneja)
            {
                Mirar(riv, auto.Pos); Sostener(); if ((tParte -= dt) > 0f) return; maneja = true; riv.Borrar = true; riv = null; S.Sonido("motor", auto.Pos, 1f, 30f); S.Visual("humo", auto.Pos - (Mate.Dir(auto.Rumbo) * 2.4f).Con(-0.4f), 2f);
                S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "Rive Mods arrancó al server" + (colgados.Count > 0 ? " con " + colgados.Count + " colgado" + (colgados.Count > 1 ? "s" : "") + " del maletero" : ""), N = 0, Pos = auto.Pos, Para = -1, Radio = 60f }); return;
            }
            if (!llego)
            {
                float antes = auto.Rumbo; llego = Manejar(auto, ruta, ref iRuta, Vel, dt); giro += Math.Abs(Mate.DifAngulo(antes, auto.Rumbo)); Sostener();
                if (!curva && giro > Curva) { curva = true; for (int i = colgados.Count - 1; i >= 0; i--) if (S.Azar.Prob(SeCae)) Bajar(colgados[i], true); }
                if (!llego) return; V2 d = Mate.Dir(auto.Rumbo); riv = Poner("rive_mods", auto.Pos.XZ + d.Derecha * 2.6f, auto.Rumbo); if (riv != null) riv.Vida = riv.VidaMax = 999f;
                for (int i = colgados.Count - 1; i >= 0; i--) Bajar(colgados[i], false); S.Sonido("frenazo", auto.Pos, 0.8f, 40f); Luces(); Ir(auto.Pos);
                Di("Server arriba. ¿Quién llegó?");
            }
            Monito c = JugadorCerca(auto.Pos, Llega); if (c != null) PatchNote(c);
        }

        // ---------- 5. el patch note ----------
        void PatchNote(Monito m)
        {
            Avanzar(tarde ? "Llegaron tarde al server, pero llegaron" : "Llegaron al server a tiempo"); tAdios = Despedida; Reloj = Despedida;
            S.Parlante(auto.Pos, "Notas del parche 1.0: se agregó Prato, se eliminó a Herobrine" + (Amigo("palacios") != null ? ", Palacios sigue sin entender el rive slang" : "") + ". Lo demás: full vanilla", 90f);
            foreach (Monito o in S.Monitos) if (!o.Fantasma && o.EnPie && V3.Dist(o.Pos, auto.Pos) < 30f && o != m) { Meter(o); S.Curar(o, 15f); }
            if (!tarde) { Premiar(m, riv, "item:donuts+vida:15"); Di("La caja de donuts. Me la gané. Te la gané. Tómala"); } else { Premiar(m, riv, "vida:15"); Di("Llegaron tarde: se desinstaló solo. Las donuts me las como yo"); }
            Di("Si alguien quiere, que duerma en el auto. El ventilador del notebook arrulla"); Toca("Rive publicó el patch note. Con sueño: E en el auto para dormir ahí", Suelo(auto.Pos.XZ));
            Interactuable t = Tecla(auto.Pos, 3.4f, 1.2f, x => Paso == 4 ? "Dormir en el auto del Mods" : null, x => { if (Dormir(x, "auto_mods", "Te quedaste dormido en el auto del Mods", "El ventilador suena como avión. Arrulla igual")) { Meter(x); Di("Shhh. Está descargando"); } }, 4); t.Sigue = auto.Id;
        }

        // ---------- cada tick ----------
        protected override void Jugar(float dt)
        {
            if (!maneja && (riv == null || riv.Borrar || S.Buscar(riv.Id) != riv) || auto == null || auto.Borrar) { Cerrar(EstadoQuest.Dejada, "Rive Mods se fue. Se le cayó el server"); return; }
            if (riv != null && !copia && S.Tick % 60 == 5 && Anda("rive_mods", riv.Pos, 80f)) { copia = true; Di("¿Ese es otro mods? Me están copiando los mods"); }
            if (riv != null) { Monito c = JugadorCerca(riv.Pos, 10f); if (c != null && Paso != 3) Mirar(riv, c.Pos); if (Paso != 3) Charla(riv, FRive, ref tDice, dt, 11f); }
            switch (Paso)
            {
                case 0: if (S.Tick % 30 == 0) Ir(Atras()); break;
                case 1: if (S.Tick % 30 == 0) { Monito yo = Metidos.Count > 0 ? Metidos[0] : null; V3 desde = yo != null ? yo.Pos : auto.Pos; Objeto mejor = null; float md = 1e9f; foreach (Objeto o in pens) if (!o.Borrar && V3.Dist(o.Pos, desde) < md) { md = V3.Dist(o.Pos, desde); mejor = o; } if (mejor != null) Ir(mejor.Pos); } break;
                case 2: if (S.Tick % 30 == 0) Ir(Atras()); break;
                case 3: Producir(dt); break;
                case 4: tAdios -= dt; Reloj = Math.Max(0f, tAdios); if (tAdios <= 0f) { Di("Me voy. Se me cae el server"); Cerrar(EstadoQuest.Lista, "Sí o sí fue el mods: lista"); } break;
            }
        }
        internal override void Golpe(Monito m, Cuerpo a) { if (a == riv && riv != null) Di(S.Azar.Prob(0.5f) ? "¡La caja NO, compa!" : "Baneado. Quedaste baneado. Mentira"); }
        protected override void AlCerrar(EstadoQuest fin) { for (int i = colgados.Count - 1; i >= 0; i--) Bajar(colgados[i], false); colgados.Clear(); ruta.Clear(); enMini = false; if (auto != null) { auto.Rapidez = 0f; auto.Extra = 1; } }
    }
}
