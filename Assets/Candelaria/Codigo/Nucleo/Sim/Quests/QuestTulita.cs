using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// La Tulita de Tala (COLA punto 2). Parte haciendo mano en la plaza y termina, si nadie los saca, durmiendo en el pasto mirando el cielo.
    /// 1 un favor pal de la mano (precio de amigo: la mano sale a mitad) · 2 la otra mano: la Tulita · 3 fuego (botado, prestado o cambiado) · 4 la pipa de Pedro (si no anda, está muteado en una esquina)
    /// · 5 se la fuman (el mundo verde, ovnis, extraterrestres y el sapo solo para los que fumaron; los demás los ven raros) · 6 mirando el cielo (final propio si se duermen ahí).
    /// En caricatura: el de la mano, el vago y el sapo son inventados; nadie del grupo vende nada. Las cosas de la quest van "en el bolsillo de la quest": no ocupan manos.
    /// </summary>
    public sealed class QuestTulita : Quest
    {
        public const float RadioPlaza = 30f, Volado = 45f, Juntos = 6f, Rueda = 8f, SeTiran = 30f, SuenoTirado = 4.5f, PrecioTulita = 2f;
        public const int Saltos = 5;
        public const string Fuego = "encendedor", Pipa = "pipa", Tulita = "tulita";
        static readonly string[] Garganta = { "agua", "bebida", "cafe", "chela", "monster", "fanta" }, Comida = { "completo", "papas", "pan_con_queso", "empanada", "hamburguesa", "chela", "trencito" };

        sealed class Fumador { public Monito M; public float Queda, TRaro, TSapo; public bool Tirado, Salvo; public int Saltos; }

        V3 plaza; bool hayPlaza; Npc dealer; Interactuable tGancho; Objeto enSuelo, pipaSuelo; Npc vago; bool pedroMio, tutoDijo, otraGratis, enMano, prendida; float tRueda, tTala, tVer, tBot, tDealer;
        Interactuable tPrender, tDarle; V3 donde; readonly List<Fumador> fumaron = new List<Fumador>();
        /// <summary>Quién lleva cada cosa (null = nadie todavía).</summary>
        public Monito ConTulita { get; private set; }
        public Monito ConFuego { get; private set; }
        public Monito Pedro { get; private set; }
        public bool ConPipa { get; private set; }
        public Monito ConPipaSuelta { get; private set; }
        /// <summary>Para pruebas: dónde quedó el encendedor botado y el vago.</summary>
        public Objeto EncendedorBotado { get { return enSuelo; } }
        public Npc Vago { get { return vago; } }
        public V3 Plaza { get { return plaza; } }
        public int Fumaron { get { return fumaron.Count; } }
        public bool Tirado(Monito m) { foreach (Fumador f in fumaron) if (f.M == m) return f.Tirado && !f.Salvo; return false; }

        public QuestTulita() : base("tulita", "La Tulita de Tala", "Un favor pal de la mano", "La otra mano", "Fuego", "La pipa de Pedro", "La Tulita", "Mirando el cielo") { }

        // ---------- dónde y quién la ofrece ----------
        /// <summary>La plaza de esta noche: donde se hace mano (el punto que deja la parada de la plaza).</summary>
        bool BuscarPlaza()
        {
            if (hayPlaza) return true; foreach (Interactuable i in S.Interactuables) if (!i.Borrar && i.Tipo == "pega" && i.LugarId == "plaza") { plaza = i.Pos; hayPlaza = true; return true; }
            return false;
        }
        public override bool Buscar(out V3 p) { p = plaza; if (!BuscarPlaza()) return false; p = plaza; return GenteCerca(plaza, RadioPlaza); }
        Npc ElDeLaMano() { if (dealer != null && !dealer.Borrar && S.Buscar(dealer.Id) == dealer && V3.Dist(dealer.Pos, plaza) < 12f) return dealer; dealer = S.NpcCerca(plaza, 12f, n => n.Ficha.Id == "vende_mota"); return dealer; }
        /// <summary>Donde está el de la mano; si no anda, un poco al lado del centro (en el centro está la tecla de la mano de la plaza).</summary>
        V3 DondeDealer() { Npc n = ElDeLaMano(); return n != null ? n.Pos : plaza + new V3(1.6f, 0f, 0f); }
        string DiceMano(string frase) { Npc n = ElDeLaMano(); if (n != null) S.Decir(n, frase); else S.Toast(-1, "El de la Mano: \"" + frase + "\"", 0); return frase; }

        protected override void AlOfrecer(V3 p)
        {
            DiceMano("Psst. Primo. Tengo algo especial. Pero primero un favorcito"); Toca("El de la Mano te hace señas en la plaza", plaza);
            tGancho = Tecla(DondeDealer(), 3f, 0f, m => "Escuchar al de la Mano", Empezar, 1);          // misma prioridad que la mano de la plaza: gana la que esté más cerca
            foreach (Monito m in S.Monitos) if (Persona(m) && V3.Dist(m.Pos, plaza) < RadioPlaza + 10f) S.Toast(m, "El de la Mano te hace señas: tiene algo especial", 1);
        }
        protected override void Esperar(float dt) { tGancho.Pos = DondeDealer(); if ((tDealer += dt) > 9f) { tDealer = 0f; DiceMano(S.Azar.Prob(0.5f) ? "Psst. Primo. Ven, ven" : "No mires. Ven. No, mira. Ven"); } }

        // ---------- el favor y la otra mano ----------
        protected override void AlEmpezar(Monito m)
        {
            tGancho.Borrar = true; DiceMano("Llevo toda la noche saludando. Tráeme algo pa la garganta y te hago precio de amigo"); Toca("Tráele al de la Mano algo pa la garganta: agua, bebida, café o una chela", plaza); Tala("¿Tulita de TALA? ¿Y nadie me va a preguntar por qué se llama así?");
            Interactuable dar = Tecla(plaza, 2.8f, 0f, x => Paso == 0 && ConGarganta(x) >= 0 ? "Darle " + TextosFavores.Cosa(x.Items[ConGarganta(x)]) + " al de la Mano" : null, DarFavor, 3);
            Interactuable otra = Tecla(plaza, 2.6f, 0f, x => Paso == 1 && !enMano ? "Pedirle la otra mano: la Tulita (" + (otraGratis ? "gratis" : TextosFavores.Lucas(Precio(x))) + ")" : null, PedirTulita, 1);
            tVer = 0f; lugarFavor = dar; lugarOtra = otra;
        }
        Interactuable lugarFavor, lugarOtra;
        static int En(string item, string[] lista) { return Array.IndexOf(lista, Cosas.Tipo(item)); }
        static int ConGarganta(Monito m) { for (int i = m.Items.Length - 1; i >= 0; i--) if (m.Cantidad[i] > 0 && m.Items[i] != null && En(m.Items[i], Garganta) >= 0) return i; return -1; }
        static int ConComida(Monito m) { for (int i = m.Items.Length - 1; i >= 0; i--) if (m.Cantidad[i] > 0 && m.Items[i] != null && En(m.Items[i], Comida) >= 0) return i; return -1; }
        void Gastar(Monito m, int k) { string c = m.Items[k]; m.Cantidad[k]--; if (m.Cantidad[k] <= 0) { m.Items[k] = null; m.Cantidad[k] = 0; } S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = c, N = 0, Pos = m.Pos, Para = -1, Radio = 40 }); }
        int Precio(Monito m) { return m.Tiene("precio_amigo") ? 1 : (int)PrecioTulita; }
        void DarFavor(Monito m)
        {
            int k = ConGarganta(m); if (Paso != 0 || k < 0) return; Gastar(m, k); Meter(m); DiceMano("Ahhh. Ahora sí somos primos. Primos de verdad"); S.Visual("corazones", DondeDealer() + new V3(0, 1.9f, 0), 1.5f, dealer != null ? dealer.Id : 0);
            foreach (Monito o in S.Monitos) if (!o.Fantasma && o.EnPie && V3.Dist(o.Pos, plaza) < RadioPlaza) o.Poner("precio_amigo", 900f);
            Premiar(m, ElDeLaMano(), "vida:10"); Avanzar("Precio de amigo: la mano de la plaza les sale a mitad");
            Toca("Hagan la mano de la plaza (sale a mitad) o pídanle la otra: la Tulita", plaza);
        }
        void PedirTulita(Monito m)
        {
            if (Paso != 1 || enMano) return; int precio = otraGratis ? 0 : Precio(m); if (precio > 0 && m.Plata < precio) { S.Toast(m, "La Tulita sale " + TextosFavores.Lucas(precio) + ". O hagan la mano de la plaza y se la regala", 2); return; }
            if (precio > 0 && !S.Pagar(m, precio)) return; otraGratis = false; Meter(m); DiceMano("Esta es otra mano. Más lenta. Con cariño");
            enMano = Q.Minis.Abrir(m, new PedidoMini { Juego = Minis.Mano("segurito"), Base = 0.2f }, (q, pts) =>
            {
                enMano = false; if (Paso != 1 || Etapa != EstadoQuest.Activa) return; float r = MinisParadas.Resultado(Minis.Mano("segurito"), pts);
                if (r < 0f) { otraGratis = true; return; } if (r >= 0.5f) { DarTulita(q, "La otra mano salió. Tienen la Tulita de Tala"); return; }
                otraGratis = true; DiceMano("Se me cayó al pasto. Ya la recogí. Otra, primo, gratis"); S.Toast(q, "Se le cayó. La otra va gratis", 2);
            });
            if (!enMano) { otraGratis = precio > 0; S.Toast(m, "Ahora no se puede: termina lo que estás haciendo", 2); }
        }
        void DarTulita(Monito m, string porQue)
        {
            if (Paso != 1 || m == null) return; ConTulita = m; Meter(m); DiceMano("La Tulita de Tala. Mucho más poderosa. Según yo"); S.Visual("humo", m.Pos + new V3(0, 1.5f, 0), 1f, m.Id); S.Sonido("compra", m.Pos, 0.7f, 20f);
            Tala("Ya, pero NADIE me preguntó por el nombre"); Avanzar(porQue); PrepararFuego();
        }

        // ---------- fuego ----------
        void PrepararFuego()
        {
            V2 de = ConTulita != null ? ConTulita.Pos.XZ : plaza.XZ, p;
            if (Sitio(de, 55f, 100f, out p)) { enSuelo = Dejar(TipoObjeto.Item, Suelo(p) + new V3(0, 0.05f, 0), Fuego); enSuelo.Marcar(Marca.Brillo, true); Objeto o = enSuelo; Tecla(o.Pos, 2.2f, 0f, x => !o.Borrar && ConFuego == null ? "Recoger el encendedor (para la Tulita)" : null, x => { if (ConFuego != null || o.Borrar) return; o.Borrar = true; TenerFuego(x, x.Ficha.Nombre + " encontró un encendedor botado"); }, 4); }
            V2 q; for (int i = 0; i < 5; i++) if (Sitio(de, 40f, 90f, out q) && (enSuelo == null || V2.Dist(q, enSuelo.Pos.XZ) > 35f) && ModuloDirector.Gente(S) < ModuloDirector.MaxNpcs) { vago = Poner("vago_disco", q, S.Azar.Entre(0f, Mate.DosPI)); break; }
            if (enSuelo == null && vago == null) { V2 c = S.Mundo.Caminable(de + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 18f); enSuelo = Dejar(TipoObjeto.Item, Suelo(c) + new V3(0, 0.05f, 0), Fuego); enSuelo.Marcar(Marca.Brillo, true); Objeto o = enSuelo; Tecla(o.Pos, 2.2f, 0f, x => !o.Borrar && ConFuego == null ? "Recoger el encendedor (para la Tulita)" : null, x => { if (ConFuego != null || o.Borrar) return; o.Borrar = true; TenerFuego(x, x.Ficha.Nombre + " encontró un encendedor botado"); }, 4); }      // sin sitio a la distancia de siempre: más cerca, pero hay
            if (vago != null) { Npc v = vago; Interactuable t = Tecla(v.Pos, 2.6f, 0f, x => ConFuego != null ? null : x.Plata > 0 ? "Cambiarle el encendedor al vago (1 luca)" : ConComida(x) >= 0 ? "Cambiarle el encendedor al vago por " + TextosFavores.Cosa(x.Items[ConComida(x)]) : null, Cambiar, 3); t.Sigue = v.Id; S.Decir(v, "Pssst. Tengo fuego. Pero el fuego no es gratis"); }
            Toca(vago != null ? "Consigan fuego: hay un encendedor botado (brilla) o el vago se los presta por una luca" : "Consigan fuego: hay un encendedor botado (brilla)"); tVer = 0f;
        }
        void Cambiar(Monito m)
        {
            if (ConFuego != null || vago == null) return; if (m.Plata > 0) S.Pagar(m, 1); else { int k = ConComida(m); if (k < 0) return; Gastar(m, k); }
            S.Decir(vago, "Trato hecho. Es de mi cuñado. Cuídalo"); TenerFuego(m, "El vago les cambió el encendedor");
        }
        void TenerFuego(Monito m, string porQue)
        {
            if (Paso != 2 || ConFuego != null) return; ConFuego = m; Meter(m); S.Sonido("compra", m.Pos, 0.5f, 15f); if (enSuelo != null) enSuelo.Borrar = true;
            if (vago != null && !vago.Borrar) { S.Decir(vago, "Ya, me voy a otra esquina"); vago.Caduca = 6f; } Avanzar(porQue); PrepararPipa();
        }
        /// <summary>Lo que no viene en las teclas: el Tuto que presta, una máquina que recogió el encendedor, el encendedor que se llevó alguien.</summary>
        void MirarFuego(float dt)
        {
            foreach (Monito o in S.Monitos) if (!o.Fantasma && o.EnPie && o.TieneItem(Fuego)) { TenerFuego(o, o.Ficha.Nombre + " consiguió un encendedor"); return; }
            Monito t = Amigo("tuto"); if (t != null && t.EnPie && !tutoDijo && ConTulita != null && V3.Dist(t.Pos, ConTulita.Pos) < 4f) { tutoDijo = true; S.Decir(t, "¿Fuego? El mío se lo presté al vago. Definitivo"); }
            if (enSuelo != null && enSuelo.Borrar && ConFuego == null) { enSuelo = null; V2 p; if (Sitio((ConTulita ?? Metidos[0]).Pos.XZ, 50f, 90f, out p)) { enSuelo = Dejar(TipoObjeto.Item, Suelo(p) + new V3(0, 0.05f, 0), Fuego); enSuelo.Marcar(Marca.Brillo, true); Objeto o = enSuelo; Tecla(o.Pos, 2.2f, 0f, x => !o.Borrar && ConFuego == null ? "Recoger el encendedor (para la Tulita)" : null, x => { if (ConFuego != null || o.Borrar) return; o.Borrar = true; TenerFuego(x, x.Ficha.Nombre + " encontró un encendedor botado"); }, 4); S.Toast(-1, "Alguien se llevó el encendedor. Hay otro botado más allá", 0); } }
            if ((tVer -= dt) > 0f) return; tVer = 1f; V3 yo = (ConTulita ?? Metidos[0]).Pos; V3 mejor = plaza; float md = 1e9f;
            if (enSuelo != null && !enSuelo.Borrar) { md = V3.Dist(enSuelo.Pos, yo); mejor = enSuelo.Pos; } if (vago != null && !vago.Borrar && V3.Dist(vago.Pos, yo) < md) mejor = vago.Pos; Ir(mejor);
        }

        // ---------- la pipa ----------
        void PrepararPipa()
        {
            Pedro = Amigo("pedro"); tVer = 0f; tBot = 0f;
            if (Pedro != null) { Monito p = Pedro; Interactuable t = Tecla(p.Pos, 2.4f, 0f, x => ConPipa || !p.EnPie ? null : x == p ? "Sacar la pipa del bolsillo" : "Pedirle la pipa a Pedro", x => SacarPipa(x), 3); t.Sigue = p.Id; S.Decir(p, "zi. tengo una pipa en el bolsillo. no pregunten"); Toca("Pedro anda con una pipa en el bolsillo. Júntense con él", p.Pos); return; }
            if (TraerPedro()) return;
            V2 q; if (!Sitio((ConTulita ?? Metidos[0]).Pos.XZ, 50f, 90f, out q)) q = S.Mundo.Caminable((ConTulita ?? Metidos[0]).Pos.XZ + new V2(6f, 6f));
            pipaSuelo = Dejar(TipoObjeto.Item, Suelo(q) + new V3(0, 0.05f, 0), Pipa); pipaSuelo.Marcar(Marca.Brillo, true); Objeto o = pipaSuelo;
            Tecla(o.Pos, 2.2f, 0f, x => !o.Borrar && !ConPipa ? "Recoger la pipa de Pedro (se le cayó)" : null, x => { if (ConPipa || o.Borrar) return; o.Borrar = true; ConPipaSuelta = x; TenerPipa(x, "Encontraron la pipa de Pedro. Pedro no, la pipa sí"); }, 4);
            Toca("Pedro no vino, pero se le cayó la pipa. Búsquenla (brilla)", o.Pos);
        }
        /// <summary>No venía en el grupo: está muteado en una esquina, como el Tuto en la plaza. Al desmutearlo se suma.</summary>
        bool TraerPedro()
        {
            FichaJugable f = S.Fichas.Jugable("pedro"); int n = 0; foreach (Monito m in S.Monitos) if (!m.Fantasma) n++; if (f == null || n >= Reglas.MaxGrupo) return false;
            V2 q; if (!Sitio((ConTulita ?? Metidos[0]).Pos.XZ, 60f, 110f, out q)) return false;
            Monito p = S.NuevoMonito(f); p.Poner(Suelo(q)); p.Mov.EnSuelo = true; p.Mov.Rumbo = p.Rumbo = S.Azar.Entre(0f, Mate.DosPI); p.Sueno = 0f; p.Curadera = 40f; S.Run.Total++; bool murio = S.Run.Caidos.RemoveAll(x => x.StartsWith("pedro|", StringComparison.Ordinal)) > 0;
            Pedro = p; pedroMio = true; S.Decir(p, "...", 20f); S.Toast(-1, murio ? "Pedro no murió: está muteado en una esquina, con la pipa" : "Pedro está muteado en una esquina, con la pipa", 1);
            Interactuable t = Tecla(p.Pos, 2.4f, 0f, x => ConPipa || x == p || !p.EnPie ? null : "Desmutear a Pedro", x => SacarPipa(x), 3); t.Sigue = p.Id; Toca("Pedro está muteado en una esquina. Vayan a buscarlo", p.Pos); return true;
        }
        void SacarPipa(Monito x)
        {
            Monito p = Pedro; if (ConPipa || p == null || !p.EnPie) return; Meter(x); Meter(p);
            if (pedroMio) { pedroMio = false; if (p.Jugador < 0) p.Mente = null; S.Decir(p, "ah, hola. estaba muteado. zi, tengo la pipa"); S.Toast(-1, "Pedro se sumó al grupo", 1); S.Aviso("se_sumo", p, "pedro"); }
            else S.Decir(p, S.Azar.Prob(0.5f) ? "ya, quedó. zi" : "no pregunten, tengo un contacto");
            TenerPipa(p, "Pedro sacó la pipa. Zi");
        }
        void TenerPipa(Monito m, string porQue) { if (Paso != 3 || ConPipa) return; ConPipa = true; Avanzar(porQue); tVer = 0f; Toca("Júntense los que quieran y préndanla: la Tulita, el fuego y la pipa a menos de " + (int)Juntos + " m"); PonerPrender(); }
        void MirarPipa(float dt)
        {
            foreach (Monito o in S.Monitos) if (!o.Fantasma && o.EnPie && o.TieneItem(Pipa)) { ConPipaSuelta = o; TenerPipa(o, o.Ficha.Nombre + " recogió la pipa de Pedro"); return; }
            if (pipaSuelo != null && pipaSuelo.Borrar && !ConPipa) { V2 c = S.Mundo.Caminable((ConTulita ?? Metidos[0]).Pos.XZ + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 25f); pipaSuelo = Dejar(TipoObjeto.Item, Suelo(c) + new V3(0, 0.05f, 0), Pipa); pipaSuelo.Marcar(Marca.Brillo, true); Objeto o = pipaSuelo; Tecla(o.Pos, 2.2f, 0f, x => !o.Borrar && !ConPipa ? "Recoger la pipa de Pedro (se le cayó)" : null, x => { if (ConPipa || o.Borrar) return; o.Borrar = true; ConPipaSuelta = x; TenerPipa(x, "Encontraron la pipa de Pedro"); }, 4); S.Toast(-1, "Alguien pateó la pipa. Quedó más allá", 0); }
            Monito p = Pedro; if ((tVer -= dt) <= 0f) { tVer = 1f; if (pipaSuelo != null) Ir(pipaSuelo.Pos); else if (p != null) { Ir(p.Pos); if (!pedroMio) Toca(p.EnPie ? "Pedro anda con una pipa en el bolsillo. Júntense con él" : "Pedro tiene la pipa, pero está raja: despiértenlo", p.Pos); } }
            if (p == null || pedroMio || !p.EnPie || p.Jugador >= 0 || ConTulita == null) return;
            if (V3.Dist(p.Pos, ConTulita.Pos) < 3.5f) { if ((tBot += dt) > 1.5f) SacarPipa(p); } else tBot = 0f;     // Pedro de la máquina la saca solo cuando está al lado
        }
        /// <summary>Pedro muteado en su esquina: no se mueve ni se duerme hasta que lo vayan a buscar.</summary>
        void Sujetar() { Monito p = Pedro; if (!pedroMio || p == null || p.Jugador >= 0 || !p.EnPie) return; p.Ent = new Entrada { Rumbo = p.Mov.Rumbo, Casilla = (byte)p.Casilla }; p.Sueno = 0f; p.Quieto = 0f; }

        // ---------- se la fuman ----------
        Monito Cerca(Monito de, Monito m) { return m != null && de != null && m.EnPie && V3.Dist(m.Pos, de.Pos) < Juntos ? m : null; }
        bool Juntitos() { Monito t = ConTulita; if (t == null || !t.EnPie) return false; if (Cerca(t, ConFuego) == null) return false; Monito pipa = ConPipaSuelta ?? Pedro; return pipa == null || Cerca(t, pipa) != null; }
        string Falta()
        {
            Monito t = ConTulita; if (t == null) return "Nadie tiene la Tulita"; if (!t.EnPie) return t.Ficha.Nombre + " tiene la Tulita, pero está raja"; if (Cerca(t, ConFuego) == null) return "Falta que se acerque " + ConFuego.Ficha.Nombre + " con el fuego";
            Monito p = ConPipaSuelta ?? Pedro; if (p != null && Cerca(t, p) == null) return "Falta que se acerque " + p.Ficha.Nombre + " con la pipa"; return "";
        }
        void PonerPrender()
        {
            tPrender = Tecla(ConTulita.Pos, 2.6f, 1.5f, x => Paso == 4 && !prendida && Juntitos() ? "Prender la Tulita de Tala" : null, Prender, 3);
            tDarle = Tecla(ConTulita.Pos, Juntos, 0f, x => Paso == 4 && prendida && tRueda > 0f && !Fumo(x) ? "Darle una a la Tulita" : null, x => Fumar(x), 2);
        }
        void Prender(Monito m)
        {
            if (prendida || !Juntitos()) return; prendida = true; donde = ConTulita.Pos; tRueda = Rueda; S.Sonido("magia", donde, 1f, 30f); S.Visual("humo", donde + new V3(0, 1.5f, 0), 4f);
            Fumar(ConTulita); Fumar(m); Monito p = Pedro; if (p != null && p.Jugador < 0 && Cerca(ConTulita, p) != null) Fumar(p);
            foreach (Monito o in S.Monitos) if (o.Jugador < 0 && !o.Fantasma && o.EnPie && !Fumo(o) && V3.Dist(o.Pos, donde) < Juntos && S.Azar.Prob(0.6f)) Fumar(o);
            S.Toast(-1, "Prendieron la Tulita. Los que quieran: E para darle una (" + (int)Rueda + " s)", 1); Tala("Les dije que era poderosa. ¿Me preguntaron por qué se llama así? No");
            Toca("Volados pal pico. Los que no fumaron: cuídenlos", donde); Reloj = Volado;
        }
        bool Fumo(Monito m) { foreach (Fumador f in fumaron) if (f.M == m) return true; return false; }
        void Fumar(Monito m)
        {
            if (m == null || Fumo(m) || !m.EnPie) return; Meter(m); fumaron.Add(new Fumador { M = m, Queda = Volado, TRaro = S.Azar.Entre(2f, 5f), TSapo = S.Azar.Entre(1f, 3f) });
            m.Poner("volado", Volado + 15f); m.Poner("bajon", Volado + 15f, 1.6f); m.Poner("lento_tulita", Volado + 15f, 0.85f); m.Poner("tulita", Volado + 15f); S.Visual("humo", m.Pos + new V3(0, 1.6f, 0), 3f, m.Id); S.Aviso("volado", m, Tulita);
            if (m.Jugador >= 0) { S.Toast(m, "Quedaste volado pal pico. ¿Eso es un ovni?", 1); Volar(m, Volado); }
        }
        void Volar(Monito m, float n) { if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosQuest.Volado, A = m.Id, N = n, Pos = donde, Para = m.Jugador }); }
        static readonly string[] Raros = { "¡WN, UN OVNI! ¡AHÍ! ¡AHÍIII!", "¿Ustedes ven al sapo o soy yo?", "El sapo dice que lo saludemos normal", "Tengo las manos de otro", "¿Siempre fue verde todo?", "Me están llamando de arriba. De arriba arriba", "Los marcianos son buena onda, chiquillos", "Ya vuelvo, me voy en la nave", "No me miren, estoy pensando en todo", "Shhh. Están aterrizando", "Le pregunté al marciano por el nombre. Tampoco sabía" };
        static readonly string[] DelSapo = { "Croac. Yo no vi nada", "Soy el sapo. Sapeo, pero con cariño", "Los de arriba te mandan saludos. Normal, wn, normal", "Croac. Pregúntale a Tala por el nombre", "Acuéstate. El cielo está bueno hoy", "Croac. El pasto está tibio", "Mañana no le cuentes a nadie. Croac", "Esa nave es de un primo", "Croac. Croac. Eso era todo" };
        void Volando(float dt)
        {
            if (tRueda > 0f) tRueda -= dt; Reloj = Math.Max(0f, Reloj - dt); bool quedan = false;
            for (int i = 0; i < fumaron.Count; i++)
            {
                Fumador f = fumaron[i]; Monito m = f.M; if (f.Queda <= 0f) continue; f.Queda -= dt; if (m.Llego || !m.Vivo) { f.Queda = 0f; continue; } quedan = true; m.Sueno = Math.Min(99f, m.Sueno + 0.25f * dt);
                if (S.Tick % 60 == i % 60) Volar(m, f.Queda); if (!m.EnPie) continue;
                if ((f.TSapo -= dt) <= 0f && m.Jugador >= 0) { f.TSapo = S.Azar.Entre(4f, 7f); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosQuest.Sapo + "|" + S.Azar.Uno(DelSapo), A = m.Id, N = 3.5f, Pos = donde, Para = m.Jugador }); }
                if ((f.TRaro -= dt) > 0f) continue; f.TRaro = S.Azar.Entre(4.5f, 8f); S.Decir(m, S.Azar.Uno(Raros), 30f); float r = S.Azar.F();     // lo que ven todos: hablan solos, se quedan tiesos, bailan, miran estrellas
                if (r < 0.35f) S.Visual("pose_t", m.Pos, 2.5f, m.Id); else if (r < 0.6f && m.Mov.Estado == Estado.DePie && m.Ent.Mover.Largo2 < 0.04f) { m.Mov.Estado = Estado.Bailando; m.Mov.T = 0f; S.Emitir(new Evento { Tipo = TipoEvento.Baile, A = m.Id, N = S.Azar.Entre(0, 8), Pos = m.Pos, Para = -1, Radio = 60 }); } else S.Visual("estrellas", m.Pos + new V3(0, 1.9f, 0), 1.5f, m.Id);
            }
            if (!quedan && tRueda <= 0f) { foreach (Fumador f in fumaron) if (f.M.Jugador >= 0) Volar(f.M, 0f); Avanzar("Se les está pasando. O no"); Tirarse(); }
        }

        // ---------- mirando el cielo ----------
        void Tirarse()
        {
            int n = 0; foreach (Fumador f in fumaron)
            {
                Monito m = f.M; if (m.Llego || !m.EnPie || V3.Dist(m.Pos, donde) > SeTiran || m.Mov.Estado == Estado.EnAuto || m.Mov.Estado == Estado.Adentro) { f.Salvo = true; continue; }
                Tirar(m); f.Tirado = true; n++; Fumador g = f; Interactuable t = Tecla(m.Pos, 2.2f, 1f, x => x != g.M && g.Tirado && !g.Salvo && g.M.Mov.Estado == Estado.Sentado ? "Sacar a " + g.M.Ficha.Nombre + " de aquí" : null, x => Levantar(g, x), 3); t.Sigue = m.Id;
                S.Decir(m, S.Azar.Prob(0.5f) ? "Me voy a tirar un ratito. A mirar el cielo" : "Miren. Las estrellas. Son como... estrellas"); if (m.Jugador >= 0) S.Toast(m, "Te tiraste a mirar el cielo. Espacio varias veces para pararte, o quédate", 0);
            }
            if (n == 0) { Cerrar(EstadoQuest.Lista, "La Tulita de Tala: nadie se tiró al pasto. Todos enteros"); return; }
            Toca("Se tiraron a mirar el cielo. Sáquenlos de ahí o se quedan dormidos", donde);
        }
        void Tirar(Monito m) { S.Soltar(m); m.Mov.Estado = Estado.Sentado; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); m.Usando = 0; }
        void Levantar(Fumador f, Monito quien)
        {
            if (f.Salvo) return; f.Salvo = true; Monito m = f.M; if (m.Mov.Estado == Estado.Sentado) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; } S.Despabilar(m, 30f); m.Quieto = 0f; m.Sacar("lento_tulita");
            if (quien != null && quien != m) { Meter(quien); quien.Rescates++; S.Decir(quien, "Ya, arriba. El cielo va a seguir ahí mañana"); S.Toast(-1, quien.Ficha.Nombre + " sacó a " + m.Ficha.Nombre + " del pasto", 1); } else S.Toast(m, "Te paraste a duras penas", 1);
        }
        void MirandoElCielo(float dt)
        {
            bool queda = false; int durmieron = 0;
            foreach (Fumador f in fumaron)
            {
                if (!f.Tirado) continue; Monito m = f.M; if (m.Llego) { if (m.Donde == "cielo") durmieron++; continue; } if (f.Salvo) continue;
                switch (m.Mov.Estado)
                {
                    case Estado.Sentado: queda = true; m.Sueno = Math.Min(100f, m.Sueno + SuenoTirado * dt); m.Quieto = 0f; if (m.Jugador >= 0 && m.Apreto(Boton.Saltar) && ++f.Saltos >= Saltos) Levantar(f, m); else if (m.Jugador < 0) m.Ent = new Entrada { Rumbo = m.Mov.Rumbo, Casilla = (byte)m.Casilla }; break;      // la máquina tirada no se para ni despierta a nadie
                    case Estado.Durmiendo: queda = true; if (m.TCaido <= Reglas.Dt * 1.5f) { S.Decir(m, "zzz... ovni... zzz", 20f); S.Terminar(m, "cielo"); durmieron++; } break;
                    case Estado.DePie: case Estado.Aire: case Estado.Bailando: f.Salvo = true; break;                // lo despertaron o se paró solo
                    default: if (!m.Vivo) f.Salvo = true; else queda = true; break;
                }
            }
            if (queda) return; Tala("Y al final nadie me preguntó por el nombre");
            Cerrar(EstadoQuest.Lista, durmieron > 0 ? "La Tulita de Tala: " + (durmieron == 1 ? "uno se quedó" : durmieron + " se quedaron") + " mirando el cielo" : "La Tulita de Tala: los sacaron a tiempo del pasto");
        }

        // ---------- cada tick ----------
        protected override void Jugar(float dt)
        {
            Sujetar(); Repartir(); if (lugarFavor != null) lugarFavor.Pos = lugarOtra.Pos = DondeDealer(); if (tPrender != null) tPrender.Pos = tDarle.Pos = prendida ? donde : ConTulita != null ? ConTulita.Pos : plaza;
            if ((tTala += dt) > 30f) { tTala = 0f; Tala(S.Azar.Uno(TalaReclama)); }
            switch (Paso)
            {
                case 0: if (S.Tick % 75 == 0) { Npc n = ElDeLaMano(); if (n != null) Antojo(n, "agua", 0f, 3f); } break;
                case 1: if (S.Tick % 75 == 0) { Npc n = ElDeLaMano(); if (n != null) Antojo(n, Cosas.Lucas, 0f, 3f); } break;
                case 2: MirarFuego(dt); break;
                case 3: MirarPipa(dt); break;
                case 4: if (!prendida) { if (S.Tick % 30 == 0) { string f = Falta(); Toca(f == "" ? "Están todos. Préndanla (E al que tiene la Tulita)" : "Júntense para prenderla. " + f, ConTulita != null ? ConTulita.Pos : plaza); } } else Volando(dt); break;
                case 5: MirandoElCielo(dt); break;
            }
        }
        internal override void Aviso(string clave, Entidad quien, string txt)
        {
            if (Etapa != EstadoQuest.Activa || Paso != 1) return; Monito m = quien as Monito;
            if (clave == "mision_ganada" && txt == "plaza" && m != null) { DiceMano("Por esa mano tan linda, la otra va de regalo"); DarTulita(m, "Por la mano de la plaza, la Tulita va de regalo"); }
            else if (clave == "gano_mini" && txt == "mano" && m != null && V3.Dist(m.Pos, plaza) < 45f) DarTulita(m, "Salió la mano. La Tulita va de regalo");
        }
        /// <summary>Si al que llevaba algo se le acabó la noche, se lo pasa al amigo más cercano.</summary>
        void Repartir()
        {
            if (S.Tick % 15 != 0) return; ConTulita = Pasar(ConTulita, "la Tulita"); ConFuego = Pasar(ConFuego, "el fuego"); if (ConPipaSuelta != null) ConPipaSuelta = Pasar(ConPipaSuelta, "la pipa");
            if (Pedro != null && (Pedro.Llego || !Pedro.Vivo) && ConPipa && ConPipaSuelta == null) { ConPipaSuelta = Pasar(Pedro, "la pipa"); Pedro = null; }
        }
        Monito Pasar(Monito de, string que)
        {
            if (de == null || !de.Llego && de.Vivo && !de.Fantasma) return de; Monito a = null; float md = 1e9f; foreach (Monito m in S.Monitos) if (m != de && !m.Fantasma && m.EnPie) { float d = V3.Dist(m.Pos, de.Pos) - (Persona(m) ? 30f : 0f); if (d < md) { md = d; a = m; } }
            if (a != null) { S.Toast(-1, de.Ficha.Nombre + " le pasó " + que + " a " + a.Ficha.Nombre, 0); Meter(a); } return a;
        }
        static readonly string[] TalaReclama = { "Ei kbros. ¿Nadie me va a preguntar por el nombre?", "44 mensajes y nadie pregunta por qué se llama Tulita de Tala", "Deja preguntar... no, nadie pregunta", "Es MI Tulita. Bueno, se llama como yo. Pregunten", "Yo ya compré. ¿Saben por qué se llama así? No, porque no preguntan" };
        void Tala(string frase) { Monito t = Amigo("tala"); if (t != null && t.EnPie && !t.Fantasma) S.Decir(t, frase); }

        /// <summary>Por si se durmió del todo por otro lado (sin pasar por el tick): sigue siendo mirando el cielo. Va antes que ModuloFinales.</summary>
        internal override void Termino(Monito m) { if (m.Donde == "" && Paso == 5 && Tirado(m)) m.Donde = "cielo"; }
        protected override void AlCerrar(EstadoQuest fin)
        {
            foreach (Fumador f in fumaron) { if (f.M.Jugador >= 0) Volar(f.M, 0f); if (!f.M.Llego && f.M.Mov.Estado == Estado.Sentado && f.Tirado && !f.Salvo) { f.M.Mov.Estado = Estado.DePie; f.M.Mov.T = 0f; } }
            if (pedroMio && Pedro != null && Pedro.Jugador < 0) { Pedro.Mente = null; pedroMio = false; }
        }
    }
}
