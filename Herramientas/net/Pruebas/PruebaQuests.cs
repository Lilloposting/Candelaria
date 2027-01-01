using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Las quests largas (ModuloQuests) con todos los módulos en el pueblo de verdad: se ofrecen de a una, lejos de la disco y después de los 90 s; se juegan enteras; se pueden dejar a medias.</summary>
    static class PruebaQuests
    {
        static IMundo pueblo;
        /// <summary>Una noche con todo armado, ya en la calle, sin gente de ambiente y solo con las personas pedidas.</summary>
        static Sala Noche(int semilla, params string[] fichas)
        {
            if (pueblo == null) pueblo = Simulador.Mundo(); Sala s = FabricaSala.Nueva(pueblo, Simulador.Fichas(), semilla); for (int i = 0; i < fichas.Length; i++) { s.Entrar("J" + i); s.Asientos[i].Ficha = fichas[i]; }
            s.Mod<ModuloDirector>().Mios.Clear(); s.Mod<ModuloDirector>().Fijos = Modificador.Nada; s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar();
            foreach (Monito m in new List<Monito>(s.Monitos)) if (m.Jugador < 0) s.QuitarMonito(m); foreach (Monito m in s.Monitos) { m.Curadera = 20f; m.Sueno = 0f; m.Bateria = 90f; } return s;
        }
        static ModuloQuests Q(Sala s) { return s.Mod<ModuloQuests>(); }
        static readonly List<Evento> vistos = new List<Evento>();
        /// <summary>Corre guardando los eventos. Nadie se duerme de quieto en una prueba, salvo que se pida.</summary>
        static void Correr(Sala s, float seg, Action cada = null, bool despiertos = true)
        {
            int n = (int)(seg * Reglas.Hz + 0.5f); for (int i = 0; i < n && s.Fase == Fase.Run; i++)
            {
                if (despiertos) foreach (Monito m in s.Monitos) { m.Quieto = 0f; if (m.Sueno > 50f && m.EnPie) m.Sueno = 50f; m.Waja = 0f; }
                if (cada != null) cada(); foreach (Asiento a in s.Asientos) if (a != null && a.Entradas.Count == 0) s.Entrada(a.Slot, new Entrada()); s.Avanzar(); vistos.AddRange(s.Eventos);
            }
        }
        static bool Vio(Predicate<Evento> p) { return vistos.Exists(p); }
        static bool Panel(string id, EstadoQuest e) { return Vio(x => x.Tipo == TipoEvento.Efecto && x.Txt != null && x.Txt.StartsWith("quest|" + id + "|") && x.A == (int)e); }
        static Interactuable Tecla(Sala s, Monito m, string parte) { foreach (Interactuable i in s.Interactuables) if (!i.Borrar && i.Tipo == "quest") { string t = i.Texto(m); if (t != null && t.Contains(parte)) return i; } return null; }
        /// <summary>Lo lleva al lado de esa tecla y aprieta E el rato que pida.</summary>
        static bool Usar(Sala s, Monito m, string parte)
        {
            Interactuable i = Tecla(s, m, parte); if (i == null) return false; Entidad e = i.Sigue != 0 ? s.Buscar(i.Sigue) : null; V3 p = e != null ? e.Pos : i.Pos; s.Mandar(m, p.XZ + new V2(0.35f, 0.35f)); m.Mov.Estado = Estado.DePie; int k = m.Jugador;
            Correr(s, 0.1f, () => s.Entrada(k, new Entrada())); Correr(s, i.Segundos + 0.3f, () => s.Entrada(k, new Entrada { Botones = Boton.Usar })); Correr(s, 0.1f, () => s.Entrada(k, new Entrada())); return true;
        }
        static void Contestar(Sala s, Monito m, string tipo, int puntaje = 100)
        {
            Ver.Si(m.Mini == tipo, "se abrió el minijuego " + tipo + ": " + m.Mini); Correr(s, Minis.Buscar(tipo).Min + 0.5f); s.Mensaje(m.Jugador, new MensajeCliente { Tipo = "mini", Txt = tipo, A = puntaje, N = 1f }); Correr(s, 0.2f);
        }
        static V2 Disco(Sala s) { return s.Mundo.BuscarLugar("candelaria").Entrada; }
        static V3 Plaza(Sala s) { Interactuable i = s.Interactuables.Find(x => x.Tipo == "pega" && x.LugarId == "plaza"); Ver.Si(i != null, "hay plaza"); return i.Pos; }
        /// <summary>Una semilla donde la plaza queda lejos de la disco.</summary>
        static Sala ConPlazaLejos(params string[] fichas) { for (int k = 1; k < 40; k++) { Sala s = Noche(k, fichas); if (V2.Dist(Plaza(s).XZ, Disco(s)) > 120f) return s; } Ver.Si(false, "ninguna plaza lejos"); return null; }
        static string Quien(Sala s, Monito m) { Evento e = vistos.FindLast(x => x.Tipo == TipoEvento.Revivido && x.A == m.Id); if (e.Tipo != TipoEvento.Revivido) return "nadie"; Entidad q = s.Buscar(e.B); Evento t = vistos.FindLast(x => x.Tipo == TipoEvento.Toast && x.Para == 0); return (q is Monito ? ((Monito)q).Ficha.Id : e.B.ToString()) + " / " + t.Txt + " / " + string.Join(";", vistos.FindAll(x => x.Tipo == TipoEvento.Efecto && x.Txt != null && x.Txt.StartsWith("despertar")).ConvertAll(x => x.Txt)); }
        static void Poner(Sala s, Monito m, V2 p) { s.Mandar(m, p); m.Mov.Estado = Estado.DePie; }

        // ---------- reglas del armazón ----------
        [Prueba] static void NadaAntesDeLos90NiCercaDeLaDisco()
        {
            vistos.Clear(); Sala s = ConPlazaLejos("lillo"); Monito m = s.MonitoDe(0); V3 plaza = Plaza(s); Poner(s, m, plaza.XZ + new V2(2f, 2f));
            Correr(s, 85f, () => Poner(s, m, plaza.XZ + new V2(2f, 2f))); Ver.Si(Q(s).Actual == null && !Vio(e => e.Txt != null && e.Txt.StartsWith("quest|")), "antes de los 90 s nadie ofrece nada");
            V2 cerca = s.Mundo.Caminable(Disco(s) + new V2(15f, 10f)); Correr(s, 200f, () => Poner(s, m, cerca)); Ver.Si(Q(s).Actual == null, "al lado de la disco tampoco: " + (Q(s).Actual != null ? Q(s).Actual.Id : ""));
            Correr(s, 3f, () => Poner(s, m, plaza.XZ + new V2(2f, 2f))); Quest q = Q(s).Actual; Ver.Si(q != null && q.Etapa == EstadoQuest.Ofrecida, "en la plaza, ya pasados los 90 s, se ofrece una"); Ver.Si(V2.Dist(q.Gancho.XZ, Disco(s)) >= ModuloQuests.LejosDisco, "y lejos de la disco");
            Ver.Si(Panel(q.Id, EstadoQuest.Ofrecida) && Vio(e => e.Tipo == TipoEvento.Punto && e.A == AvisosQuest.Punto && e.B == 1), "se ve el panel y la marca");
        }
        [Prueba] static void SoloUnaALaVezYConEsperaEntreMedio()
        {
            vistos.Clear(); Sala s = ConPlazaLejos("lillo", "pablo"); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); V3 plaza = Plaza(s); V2 lejos = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, plaza.XZ, 160f, 220f));
            Correr(s, 100f, () => { Poner(s, a, plaza.XZ + new V2(2f, 0f)); Poner(s, b, lejos); }); Quest q = Q(s).Actual; Ver.Si(q != null && q.Id == "tulita", "uno en la plaza: se ofrece la Tulita"); Ver.Si(Usar(s, a, "Escuchar al de la Mano"), "y la acepta");
            bool otra = false; Correr(s, 110f, () => { Poner(s, a, plaza.XZ + new V2(2f, 0f)); Poner(s, b, lejos); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Efecto && e.Txt != null && e.Txt.StartsWith("quest|") && !e.Txt.StartsWith("quest|tulita|")) otra = true; });
            Ver.Si(!otra && Q(s).Actual == q && s.TFase > QuestAfter.Desde, "mientras esté esa, no se ofrece ninguna otra aunque el otro ande lejos y solo"); Ver.Si(!Q(s).Forzar("no_existe"), "una que no existe no se ofrece");
            // nadie dijo que sí: se va, y por un rato no hay otra
            vistos.Clear(); s = ConPlazaLejos("lillo"); a = s.MonitoDe(0); plaza = Plaza(s); Correr(s, 100f, () => Poner(s, a, plaza.XZ + new V2(2f, 0f))); q = Q(s).Actual; Ver.Si(q != null && q.Etapa == EstadoQuest.Ofrecida, "se ofrece");
            V2 escondite = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, plaza.XZ, 250f, 300f)); Correr(s, 3f, () => Poner(s, a, escondite)); Ver.Si(Q(s).Actual == null && q.Etapa == EstadoQuest.Dejada, "se fueron: se retira sola (" + q.Etapa + ")");
            Correr(s, ModuloQuests.TrasRetirar - 8f, () => Poner(s, a, plaza.XZ + new V2(2f, 0f))); Ver.Si(Q(s).Actual == null, "recién retirada: espera antes de ofrecer otra");
            Correr(s, 20f, () => Poner(s, a, plaza.XZ + new V2(2f, 0f))); Ver.Si(Q(s).Actual != null, "pasado el rato, se ofrece de nuevo");
        }

        // ---------- la Tulita de Tala ----------
        static QuestTulita Ofrecer(Sala s, Monito m)
        {
            V3 plaza = Plaza(s); Poner(s, m, plaza.XZ + new V2(2f, 0f)); Correr(s, 0.5f); Ver.Si(Q(s).Forzar("tulita"), "se ofrece la Tulita en la plaza"); QuestTulita q = Q(s).Actual as QuestTulita; Ver.Si(q != null && q.Etapa == EstadoQuest.Ofrecida, "ofrecida");
            Ver.Si(Usar(s, m, "Escuchar al de la Mano"), "se puede escuchar al de la mano"); Ver.Si(q.Etapa == EstadoQuest.Activa && q.Paso == 0, "partió: " + q.Etapa + " paso " + q.Paso); return q;
        }
        static void HastaElFuego(Sala s, Monito m, QuestTulita q)
        {
            m.Items[3] = "agua"; m.Cantidad[3] = 1; Ver.Si(Usar(s, m, "Darle el agua al de la Mano"), "el favor: " + m.Aviso); Ver.Si(q.Paso == 1 && m.Tiene("precio_amigo") && m.Items[3] == null, "paso 1 listo y precio de amigo");
            s.DarPlata(m, 5); Ver.Si(Usar(s, m, "Pedirle la otra mano"), "pide la otra mano"); Ver.Si(m.Plata == 4, "a mitad: una luca, le quedan " + m.Plata); Contestar(s, m, "mano"); Ver.Si(q.Paso == 2 && q.ConTulita == m, "tiene la Tulita: paso " + q.Paso);
        }
        [Prueba] static void LaTulitaCompletaTerminaMirandoElCielo()
        {
            vistos.Clear(); Sala s = Noche(5, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestTulita q = Ofrecer(s, m); HastaElFuego(s, m, q);
            // fuego: botado o con el vago
            if (q.EncendedorBotado != null) { Ver.Si(Usar(s, m, "Recoger el encendedor"), "recoge el encendedor botado"); } else { Ver.Si(q.Vago != null && Usar(s, m, "Cambiarle el encendedor"), "o se lo cambia al vago"); }
            Ver.Si(q.Paso == 3 && q.ConFuego == m, "hay fuego: paso " + q.Paso);
            // la pipa: Pedro no venía, está muteado en una esquina
            Ver.Si(q.Pedro != null && q.Pedro.Jugador < 0 && s.Monitos.Contains(q.Pedro), "aparece Pedro muteado"); V3 dondePedro = q.Pedro.Pos; Correr(s, 5f); Ver.Si(V3.Dist(q.Pedro.Pos, dondePedro) < 1.5f, "muteado no se mueve");
            Ver.Si(Usar(s, m, "Desmutear a Pedro"), "se desmutea"); Ver.Si(q.Paso == 4 && q.ConPipa, "hay pipa: paso " + q.Paso); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == q.Pedro.Id && e.Txt.Contains("pipa")), "Pedro avisa que tiene la pipa");
            // se la fuman
            Poner(s, q.Pedro, m.Pos.XZ + new V2(1.5f, 0f)); Correr(s, 0.2f); Ver.Si(Usar(s, m, "Prender la Tulita"), "se prende: " + m.Aviso); Ver.Si(q.Fumaron >= 1 && m.Tiene("volado") && m.Tiene("tulita"), "quedó volado");
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Efecto && e.Txt == AvisosQuest.Volado && e.Para == 0 && e.N > 0f), "a él le llega el mundo verde con ovnis");
            Correr(s, QuestTulita.Volado + 9f); Ver.Si(Vio(e => e.Tipo == TipoEvento.Efecto && e.Txt != null && e.Txt.StartsWith(AvisosQuest.Sapo + "|") && e.Para == 0), "el sapo le habla solo a él");
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == m.Id), "y se le ve hablando solo"); Ver.Si(q.Paso == 5 && q.Tirado(m) && m.Mov.Estado == Estado.Sentado, "se tiró a mirar el cielo: paso " + q.Paso + " " + m.Mov.Estado);
            foreach (Monito o in new List<Monito>(s.Monitos)) if (o.Jugador < 0 && !q.Tirado(o)) s.QuitarMonito(o);         // el Tuto de la plaza lo despertaría
            Correr(s, 45f, null, false); Ver.Si(m.Llego && m.Donde == "cielo" && m.Final == "mirando_el_cielo", "nadie lo sacó: se durmió mirando el cielo (" + m.Donde + ", " + m.Final + ", " + m.Mov.Estado + ", sueño " + m.Sueno + ", lo despertó " + Quien(s, m) + ")");
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Final && e.Txt.StartsWith("mirando_el_cielo|Mirando el cielo|foto_ovni|1")), "con su final, su recuerdo y un punto");
        }
        [Prueba] static void ALosQueNoFumaronSeLesVeRarosYLosSacan()
        {
            vistos.Clear(); Sala s = Noche(6, "lillo", "pablo"); Monito m = s.MonitoDe(0), b = s.MonitoDe(1); Correr(s, 2f); QuestTulita q = Ofrecer(s, m); HastaElFuego(s, m, q); Poner(s, b, s.Mundo.Caminable(m.Pos.XZ + new V2(40f, 0f)));
            if (q.EncendedorBotado != null) Usar(s, m, "Recoger el encendedor"); else Usar(s, m, "Cambiarle el encendedor"); Usar(s, m, "Desmutear a Pedro"); Poner(s, q.Pedro, m.Pos.XZ + new V2(1.2f, 0f)); Correr(s, 0.2f);
            Ver.Si(Usar(s, m, "Prender la Tulita"), "se prende"); Correr(s, QuestTulita.Rueda + 1f); Ver.Si(!b.Tiene("tulita") && !Vio(e => e.Txt == AvisosQuest.Volado && e.Para == 1), "Pablo no fumó: no ve ovnis");
            Poner(s, b, m.Pos.XZ + new V2(2.5f, 0f)); Correr(s, QuestTulita.Volado); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == m.Id && e.Txt.Length > 6) && Vio(e => e.Tipo == TipoEvento.Efecto && (e.Txt == "pose_t" || e.Txt == "estrellas") && e.A == m.Id || e.Tipo == TipoEvento.Baile && e.A == m.Id), "pero lo ve actuando raro");
            Ver.Si(q.Tirado(m), "Lillo se tiró al pasto"); Ver.Si(Usar(s, b, "Sacar a Lillo de aquí"), "Pablo lo puede sacar"); Ver.Si(m.Mov.Estado == Estado.DePie && !m.Llego, "lo sacó"); if (q.Tirado(q.Pedro)) Ver.Si(Usar(s, b, "Sacar a Pedro de aquí"), "y a Pedro"); Correr(s, 3f);
            Ver.Si(q.Etapa == EstadoQuest.Lista && Q(s).Actual == null && Panel("tulita", EstadoQuest.Lista), "la quest quedó lista: " + q.Etapa); Ver.Si(Vio(e => e.Tipo == TipoEvento.Punto && e.A == AvisosQuest.Punto && e.B == 0), "y se borró la marca");
        }
        [Prueba] static void LaTulitaSePuedeDejarAMedias()
        {
            vistos.Clear(); Sala s = Noche(5, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestTulita q = Ofrecer(s, m); m.Items[3] = "bebida"; m.Cantidad[3] = 1; Ver.Si(Usar(s, m, "Darle la bebida"), "hace el favor"); Ver.Si(q.Paso == 1 && m.Tiene("precio_amigo"), "precio de amigo");
            V2 lejos = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, q.Plaza.XZ, 250f, 320f)); Correr(s, q.Paciencia + 10f, () => Poner(s, m, lejos)); Ver.Si(q.Etapa == EstadoQuest.Dejada && Q(s).Actual == null, "quedó a medias: " + q.Etapa); Ver.Si(Panel("tulita", EstadoQuest.Dejada), "el panel lo dice");
            Ver.Si(m.Tiene("precio_amigo"), "lo que sacaron, sacado está"); Poner(s, m, q.Plaza.XZ); s.DarPlata(m, 4); Correr(s, 0.3f); Interactuable i = s.Interactuables.Find(x => x.Tipo == "pega" && x.LugarId == "plaza"); s.Mandar(m, i.Pos.XZ); Correr(s, 0.1f); Correr(s, 0.3f, () => s.Entrada(0, new Entrada { Botones = Boton.Usar }));
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Toast && e.Txt.Contains("Precio de amigo: a mitad")), "y la mano de la plaza les sale a mitad");
            Correr(s, 200f, () => Poner(s, m, q.Plaza.XZ + new V2(2f, 0f))); Ver.Si(Q(s).Actual == null || Q(s).Actual.Id != "tulita", "una que ya se jugó no se vuelve a ofrecer");
        }

        [Prueba] static void LaManoDeLaPlazaTambienDaLaTulita()
        {
            vistos.Clear(); Sala s = Noche(5, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestTulita q = Ofrecer(s, m); m.Items[3] = "cafe"; m.Cantidad[3] = 1; Ver.Si(Usar(s, m, "Darle el café"), "con un café también");
            Interactuable i = s.Interactuables.Find(x => x.Tipo == "pega" && x.LugarId == "plaza"); s.Mandar(m, i.Pos.XZ); Correr(s, 0.3f); Ver.Si(m.Aviso.StartsWith("Hacer mano"), "en el centro de la plaza sigue la mano de la plaza: " + m.Aviso);
            s.Aviso("mision_ganada", m, "plaza"); vistos.AddRange(s.Eventos); Correr(s, 0.2f); Ver.Si(q.Paso == 2 && q.ConTulita == m && Vio(e => e.Tipo == TipoEvento.Toast && e.Txt.Contains("regalo")), "ganar la mano de la plaza regala la Tulita: paso " + q.Paso);
            Ver.Si(q.EncendedorBotado != null || q.Vago != null, "y aparece de dónde sacar fuego"); Ver.Si(q.EncendedorBotado == null || V2.Dist(q.EncendedorBotado.Pos.XZ, s.Mundo.BuscarLugar("candelaria").Entrada) >= ModuloQuests.LejosDisco, "lejos de la disco");
        }

        // ---------- la del after ----------
        static QuestAfter Mina(Sala s, Monito m)
        {
            Q(s).SinReglas = true; V2 p = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, Disco(s), 220f, 300f)); Poner(s, m, p); Correr(s, 0.5f); Ver.Si(Q(s).Forzar("after"), "se ofrece la del after"); QuestAfter q = Q(s).Actual as QuestAfter; Ver.Si(q != null && q.Mina != null, "aparece la mina");
            Correr(s, 12f, () => Poner(s, m, p)); Ver.Si(V3.Dist(q.Mina.Pos, m.Pos) < 5f && Vio(e => e.Tipo == TipoEvento.Decir && e.A == q.Mina.Id && e.Txt.Contains("seguimos en mi casa")), "llega y te invita"); Ver.Si(Usar(s, m, "Escuchar a la del After"), "se escucha"); Ver.Si(q.Etapa == EstadoQuest.Activa, "partió");
            return q;
        }
        static void Traer(Sala s, Monito m, QuestAfter q)
        {
            m.Items[3] = "hielo"; m.Cantidad[3] = 1; Ver.Si(Usar(s, m, "Darle el hielo"), "le da el hielo: " + m.Aviso); Ver.Si(q.Traidos == 1 && q.Paso == 0, "uno de dos: " + q.Traidos + " paso " + q.Paso + " " + q.Etapa + " " + q.Que);
            m.Items[3] = "papas"; m.Cantidad[3] = 1; Ver.Si(Usar(s, m, "Darle las papas"), "le da las papas"); Ver.Si(q.Paso == 1, "hay papas y hielo: paso " + q.Paso); Ver.Si(Vio(e => e.Tipo == TipoEvento.Efecto && e.Txt == "favor:la_del_after|vida:50+pila"), "se ve el favor cumplido");
        }
        /// <summary>Camina al lado de ella; si viene un ex, lo empuja.</summary>
        static void Acompanar(Sala s, Monito m, QuestAfter q, float seg)
        {
            int t = 0; Correr(s, seg, () =>
            {
                if (q.Paso != 1 || q.Mina == null) return; t++; Npc e = q.Ex;
                if (e != null && V3.Dist(e.Pos, q.Mina.Pos) < 14f) { V2 d = (e.Pos.XZ - q.Mina.Pos.XZ).Normal; Poner(s, m, e.Pos.XZ - d * 0.9f); s.Entrada(0, new Entrada { Rumbo = Mate.Rumbo(d), Botones = t % 2 == 0 ? Boton.Golpe : Boton.Nada }); return; }
                V2 atras = q.Mina.Pos.XZ - Mate.Dir(q.Mina.Mov.Rumbo) * 2.2f; if (V2.Dist(m.Pos.XZ, atras) > 3f) Poner(s, m, atras);
            });
        }
        [Prueba] static void LaDelAfterTieneChallaYTerminaDondeElla()
        {
            vistos.Clear(); Sala s = Noche(8, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestAfter q = Mina(s, m); Traer(s, m, q);
            V2 casa = q.Casa; float largo = V2.Dist(q.Mina.Pos.XZ, casa); Ver.Si(largo > 60f, "su casa queda lejos: " + largo); Acompanar(s, m, q, 200f); Ver.Si(q.Paso == 2, "llegaron: paso " + q.Paso + ", corazones " + q.Corazones);
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.Txt.Contains("Tenemos que hablar")), "en el camino apareció la ex"); Ver.Si(q.Corazones >= 2, "y la espantó a tiempo: " + q.Corazones);
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Sonido && e.Txt == "cumbia") && Vio(e => e.Tipo == TipoEvento.Efecto && e.Txt == "confeti") && s.Objetos.Exists(o => o.Tipo == TipoObjeto.Mesa), "hay fiesta: cumbia, confeti y mesa de beerpong");
            Ver.Si(s.Npcs.FindAll(n => n.Mente == q && n != q.Mina).Count >= 2, "y amigas"); Ver.Si(Usar(s, m, "Beerpong contra sus amigas"), "se juega beerpong"); Contestar(s, m, "beerpong"); Ver.Si(q.Paso == 3 && q.Lucido == m, "se lució: paso " + q.Paso);
            m.Sueno = 40f; Ver.Si(Usar(s, m, "Quedarse a dormir donde ella"), "se puede quedar"); Ver.Si(q.Etapa == EstadoQuest.Lista, "la quest quedó lista: " + q.Etapa); Correr(s, 5f, null, false); Ver.Si(m.Llego && m.Final == "donde_una_mina", "durmió donde ella: " + m.Final);
            float dura = 0f; foreach (Evento e in vistos) if (e.Tipo == TipoEvento.Efecto && e.Txt != null && e.Txt.StartsWith("quest|after|") && e.A == (int)EstadoQuest.Activa) dura = Math.Max(dura, 1f); Ver.Si(dura > 0f && Panel("after", EstadoQuest.Lista), "se vio el panel");
        }
        [Prueba] static void SiLaDejanSolaSeVaYAlTiroLibera()
        {
            vistos.Clear(); Sala s = Noche(9, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestAfter q = Mina(s, m); Traer(s, m, q); V2 lejos = s.Mundo.Caminable(q.Mina.Pos.XZ + new V2(60f, 0f));
            Correr(s, QuestAfter.Sola * QuestAfter.Animo + 10f, () => Poner(s, m, lejos)); Ver.Si(q.Etapa == EstadoQuest.Perdida && Q(s).Actual != q, "sin nadie al lado se va sola: " + q.Etapa + " corazones " + q.Corazones);          // sin reglas, la que viene puede salir al tiro: lo que importa es que liberó el cupo Correr(s, 10f);
            Ver.Si(!s.Npcs.Exists(n => n.Ficha.Id == "la_del_after" && !n.Borrar), "y se fue de verdad"); Ver.Si(Panel("after", EstadoQuest.Perdida), "el panel dice que se perdió"); Ver.Si(m.Vida >= 99f || m.Mov.Pila > 0f, "lo que dio el favor se queda");
        }
        [Prueba] static void LaMinaDelAfterYaNoLaPoneElDirector()
        {
            Sala s = FabricaSala.Nueva(pueblo ?? (pueblo = Simulador.Mundo()), Simulador.Fichas(), 3); Ver.Si(!s.Mod<ModuloDirector>().Mios.Contains("la_del_after"), "la saca la quest"); Ver.Si(s.Mod<ModuloQuests>() != null, "el módulo está");
            Ver.Si(Finales.De("cielo", "lillo", pueblo).Id == "mirando_el_cielo" && Finales.Buscar("mirando_el_cielo").Tipo == TipoFinal.Regular, "el final nuevo"); FichaRecuerdo r = Recuerdos.Buscar("foto_ovni"); Ver.Si(r != null && r.Boton && r.Final == "mirando_el_cielo", "con su recuerdo");
            foreach (Func<Quest> f in ModuloQuests.Catalogo) { Quest q = f(); Ver.Si(q.Pasos.Length >= 4 && q.Pasos.Length <= 6, q.Id + ": de 4 a 6 pasos"); Ver.Si(q.Titulo.Length > 3 && q.Titulo.Length <= 28, q.Id + ": título corto"); foreach (string p in q.Pasos) Ver.Si(p.Length > 2 && p.Length <= 26 && p.IndexOf('|') < 0, q.Id + ": paso corto " + p); }
        }
    
        // ---------- parte 2: Rive Mods, la Vieja del Pepo, los del COBS y el Monje ----------
        /// <summary>Una noche con la persona lejos de la disco y la quest pedida ya ofrecida (sin reglas de hora ni distancia). asentar: segundos ahí antes de ofrecerla; con más de 10 se guardan los encuentros de la salida (como cuando se llega caminando) y dejan cupo de gente.</summary>
        static T Ofrecida<T>(Sala s, Monito m, string id, int intentos = 6, Monito otro = null, float asentar = 0.5f) where T : Quest
        {
            Q(s).SinReglas = true; for (int k = 0; k < intentos; k++)
            {
                V2 p = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, Disco(s), 220f, 320f)); Poner(s, m, p); foreach (Monito o in s.Monitos) if (o != m && !o.Fantasma) Poner(s, o, s.Mundo.Caminable(p + new V2(2f, 1f))); Correr(s, asentar); if (!Q(s).Forzar(id)) continue; T q = Q(s).Actual as T; if (q != null && q.Etapa == EstadoQuest.Ofrecida) return q;
            }
            Ver.Si(false, "se ofrece " + id); return null;
        }
        /// <summary>Corre hasta que se cumpla (o se acabe el rato). True si se cumplió.</summary>
        static bool Hasta(Sala s, float seg, Func<bool> listo, Action cada = null) { int n = (int)(seg * Reglas.Hz); for (int i = 0; i < n && s.Fase == Fase.Run; i++) { if (listo()) return true; Correr(s, 1f / Reglas.Hz, cada); } return listo(); }
        static void Empujar(Sala s, Monito m, Entidad a) { V2 d = (a.Pos.XZ - m.Pos.XZ).Normal; Poner(s, m, a.Pos.XZ - d * 0.9f); int k = m.Jugador; for (int i = 0; i < 6; i++) { Correr(s, 1f / Reglas.Hz, () => s.Entrada(k, new Entrada { Rumbo = Mate.Rumbo(d), Botones = i % 2 == 0 ? Boton.Golpe : Boton.Nada })); m.EsperaGolpe = 0f; } Correr(s, 0.3f); }

        [Prueba] static void LosModsCompletoTerminaDurmiendoEnElAuto()
        {
            vistos.Clear(); Sala s = Noche(11, "lillo", "palacios"); Monito m = s.MonitoDe(0), p = s.MonitoDe(1); Correr(s, 2f); QuestMods q = Ofrecida<QuestMods>(s, m, "mods", 6, p);
            Ver.Si(q.Rive != null && q.Auto != null && q.Auto.Tipo == TipoAuto.RiveMods, "aparece Rive con su auto"); Ver.Si(V2.Dist(q.Gancho.XZ, Disco(s)) >= ModuloQuests.LejosDisco, "lejos de la disco");
            Hasta(s, 6f, () => Tecla(s, m, "Escuchar al Mods") != null, () => { Poner(s, m, q.Rive.Pos.XZ + new V2(1.5f, 0f)); Poner(s, p, q.Rive.Pos.XZ + new V2(-1.5f, 2f)); }); Ver.Si(Usar(s, m, "Escuchar al Mods"), "se escucha al Mods"); Ver.Si(q.Etapa == EstadoQuest.Activa && q.Paso == 0, "partió");
            Ver.Si(Usar(s, m, "Empujar el auto del Mods"), "se empuja el auto"); Ver.Si(q.Paso == 1 && m.Tiene("rapido_mods"), "prendió y regaló pata de fibra: paso " + q.Paso); Ver.Si(q.Total >= 2, "botó pendrives: " + q.Total);
            foreach (Objeto o in q.Pens) Ver.Si(V2.Dist(o.Pos.XZ, q.Auto.Pos.XZ) > 30f && V2.Dist(o.Pos.XZ, Disco(s)) >= ModuloQuests.LejosDisco, "los pendrives quedan repartidos por el pueblo");
            int n = 0; while (q.Paso == 1 && n++ < 6) Ver.Si(Usar(s, m, "Recoger un pendrive"), "recoge un pendrive (" + q.Juntados + " de " + q.Total + ")"); Ver.Si(q.Paso == 2, "con los pendrives: paso " + q.Paso);
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Toast && e.Para == 0 && (e.Txt.StartsWith("Ojitos") || e.Txt.StartsWith("Pata") || e.Txt.StartsWith("Cachitos") || e.Txt.StartsWith("RAM") || e.Txt == "Laggeas" || e.Txt.StartsWith("Salió al revés") || e.Txt.StartsWith("Se te pegó"))), "cada pendrive trae su mod");
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == p.Id && e.Txt.Contains("rive slang")), "Palacios pidió que no hablara en rive slang");
            Ver.Si(Usar(s, m, "Instalar el parche"), "instala el parche"); Contestar(s, m, "mods"); Ver.Si(q.Paso == 3, "parche instalado: paso " + q.Paso); Ver.Si(m.Tiene("pila_infinita") && m.Tiene("rapido_mods"), "All the mods puesto");
            Ver.Si(Usar(s, m, "Colgarse del maletero"), "se cuelga del maletero"); Ver.Si(q.Colgados.Contains(m) && m.Mov.Estado == Estado.EnAuto, "va colgado"); V3 antes = q.Auto.Pos;
            Ver.Si(Hasta(s, 70f, () => q.Paso == 4, () => { if (q.Paso == 3 && !q.Colgados.Contains(m) && m.EnPie && V2.Dist(q.Auto.Pos.XZ, q.Server) < 2f) Poner(s, m, q.Auto.Pos.XZ + new V2(3f, 0f)); }), "llegaron al server: paso " + q.Paso + " " + m.Mov.Estado);
            Ver.Si(V3.Dist(q.Auto.Pos, antes) > 60f, "el auto cruzó el pueblo: " + V3.Dist(q.Auto.Pos, antes)); Ver.Si(Vio(e => e.Tipo == TipoEvento.Toast && e.Txt.StartsWith("Notas del parche")), "publicó el patch note");
            Ver.Si(q.Tarde || m.TieneItem("donuts") || s.Objetos.Exists(o => o.Item == "donuts"), "a tiempo: la caja de donuts"); m.Sueno = 40f;
            Ver.Si(Usar(s, m, "Dormir en el auto del Mods"), "se puede dormir en el auto"); Correr(s, ModuloQuests.Fundido + 1f, null, false); Ver.Si(m.Llego && m.Final == "auto_del_mods", "durmió en el auto del Mods: " + m.Donde + " " + m.Final);
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Cine && e.Txt.StartsWith("noche|") && e.Para == 0), "con su fundido a negro"); Correr(s, QuestMods.Despedida + 2f); Ver.Si(q.Etapa == EstadoQuest.Lista && Panel("mods", EstadoQuest.Lista), "la quest quedó lista: " + q.Etapa);
        }
        [Prueba] static void LosModsSePuedenDejarAMediasYNoHayDosRive()
        {
            vistos.Clear(); Sala s = Noche(12, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestMods q = Ofrecida<QuestMods>(s, m, "mods");
            Hasta(s, 6f, () => Tecla(s, m, "Escuchar al Mods") != null, () => Poner(s, m, q.Rive.Pos.XZ + new V2(1.5f, 0f))); Usar(s, m, "Escuchar al Mods"); Usar(s, m, "Empujar el auto del Mods"); Ver.Si(q.Paso == 1 && m.Tiene("rapido_mods"), "el primer paso dio su mod");
            Ver.Si(s.Npcs.FindAll(n => n.Ficha.Id == "rive_mods" && !n.Borrar).Count == 1, "hay un solo Rive"); Npc otro = s.CrearNpc("rive_mods", q.Rive.Pos.XZ + new V2(5f, 0f)); Correr(s, 2.5f); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == q.Rive.Id && e.Txt.Contains("copiando")), "si aparece otro Rive cerca, reclama"); otro.Borrar = true; Correr(s, 0.2f);
            V2 lejos = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, q.Auto.Pos.XZ, 260f, 330f)); Correr(s, q.Paciencia + 10f, () => Poner(s, m, lejos)); Ver.Si(q.Etapa == EstadoQuest.Dejada && Q(s).Actual != q, "quedó a medias: " + q.Etapa); Correr(s, 5f);
            Ver.Si(!s.Objetos.Exists(o => o.Tipo == TipoObjeto.Utileria && o.Extra == (byte)Utileria.Pendrive && !o.Borrar), "los pendrives se fueron"); Ver.Si(Panel("mods", EstadoQuest.Dejada), "el panel lo dice");
            Sala t = Noche(12, "lillo"); Monito j = t.MonitoDe(0); Correr(t, 2f); Q(t).SinReglas = true; V2 lj = t.Mundo.Caminable(t.Mundo.PuntoCalle(t.Azar, Disco(t), 220f, 320f)); Poner(t, j, lj); t.CrearNpc("rive_mods", lj + new V2(60f, 0f)); Correr(t, 0.5f);
            Ver.Si(!Q(t).Forzar("mods"), "si ya anda el Rive del McDo, no sale otro");
        }

        [Prueba] static void LaViejaCompletaTerminaEnDesayunoConReto()
        {
            vistos.Clear(); Sala s = Noche(13, "lillo", "tala"); Monito m = s.MonitoDe(0), t = s.MonitoDe(1); Correr(s, 2f); QuestVieja q = Ofrecida<QuestVieja>(s, m, "vieja"); Poner(s, t, m.Pos.XZ + new V2(30f, 0f));
            Ver.Si(q.Vieja != null && q.Vieja.Ficha.Id == "vieja_en_bata", "salió la Vieja en bata"); Hasta(s, 6f, () => Tecla(s, m, "Escuchar a la Vieja") != null, () => Poner(s, m, q.Vieja.Pos.XZ + new V2(2f, 0f)));
            Ver.Si(Usar(s, m, "Escuchar a la Vieja"), "se la escucha"); Ver.Si(q.Etapa == EstadoQuest.Activa && q.Chancla != null && V3.Dist(q.Chancla.Pos, q.Vieja.Pos) > 20f, "partió y la chancla quedó lejos");
            Ver.Si(Usar(s, m, "Recoger la chancla de la Vieja"), "recoge la chancla"); Ver.Si(Usar(s, m, "Devolverle la chancla"), "se la devuelve"); Ver.Si(q.Paso == 1 && (m.TieneItem("cafe") || s.Objetos.Exists(o => o.Item == "cafe" && !o.Borrar)), "paso 1 y le dio un café: " + q.Paso);
            Ver.Si(Usar(s, m, "Contestarle a la Vieja"), "la interrogan"); Contestar(s, m, "preguntas"); Ver.Si(q.Paso == 2 && q.Panadero != null, "le creyó y pidió pan: paso " + q.Paso);
            float d = V3.Dist(q.Panadero.Pos, q.Vieja.Pos); Ver.Si(d > 40f, "el panadero queda lejos: " + d); Ver.Si(Usar(s, m, "Ayudarle a cargar el saco"), "le ayuda con el saco"); Ver.Si(q.ConPan == m && q.Tibias, "tiene marraquetas calientitas");
            Ver.Si(Usar(s, m, "Darle las marraquetas"), "le da el pan"); Ver.Si(q.Paso == 3 && q.Tibias, "llegaron tibias: paso " + q.Paso);
            Poner(s, t, q.Vieja.Pos.XZ + new V2(4f, 3f)); Correr(s, 3f); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == q.Vieja.Id && e.Txt == "Tala, córrete") && Vio(e => e.Tipo == TipoEvento.Decir && e.A == t.Id && e.Txt == "No."), "Tala, córrete. No.");
            Correr(s, QuestVieja.Silencio + 1f, () => { Poner(s, m, q.Vieja.Pos.XZ + new V2(2f, 0f)); Poner(s, t, q.Vieja.Pos.XZ + new V2(4f, 3f)); }); Ver.Si(q.Paso == 4 && q.Ruido == 0, "callados: hay desayuno, paso " + q.Paso);
            Ver.Si(s.Objetos.Exists(o => o.Tipo == TipoObjeto.Mesa && !o.Borrar) && s.Objetos.Exists(o => o.Item == "pan_con_queso" && !o.Borrar), "con mesa y pan con queso");
            m.Sueno = 40f; Ver.Si(Usar(s, m, "Quedarse donde la Vieja del Pepo"), "se puede quedar"); Correr(s, ModuloQuests.Fundido + 1f, null, false); Ver.Si(m.Llego && m.Final == "desayuno_con_reto", "durmió donde la Vieja: " + m.Donde + " " + m.Final);
            Ver.Si(Finales.Buscar("desayuno_con_reto").Tipo == TipoFinal.Bueno && Recuerdos.Buscar("chancla_vieja").Final == "desayuno_con_reto", "final bueno con su recuerdo");
            Ver.Si(!vistos.Exists(e => e.Txt != null && (e.Txt.IndexOf("sífilis", StringComparison.OrdinalIgnoreCase) >= 0 || e.Txt.IndexOf("sifilis", StringComparison.OrdinalIgnoreCase) >= 0 || e.Txt.Contains("Pocha"))), "nada de la Tía Pocha ni pestes");
            Ver.Si(!vistos.Exists(e => e.Tipo == TipoEvento.Efecto && e.Txt == "curado|sifilis") && m.Peste == "", "no le pegó nada: " + m.Peste);
        }
        [Prueba] static void LaViejaLeTiraLaChanclaAlQueCorre()
        {
            vistos.Clear(); Sala s = Noche(14, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestVieja q = Ofrecida<QuestVieja>(s, m, "vieja"); V2 v = q.Vieja.Pos.XZ; float vida = m.Vida;
            Correr(s, 4f, () => { if (V2.Dist(m.Pos.XZ, v) > 11f || V2.Dist(m.Pos.XZ, v) < 4f) Poner(s, m, v + new V2(7f, 0f)); s.Entrada(0, new Entrada { Mover = new V2(0f, 1f), Rumbo = 0f, Botones = Boton.Correr }); });
            Ver.Si(q.Chanclazos >= 1 && m.Vida < vida, "al que corre le llega la chancla: " + q.Chanclazos + " vida " + m.Vida); Ver.Si(Vio(e => e.Tipo == TipoEvento.Sonido && e.Txt == "chancleta"), "suena la chancla");
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == q.Vieja.Id && (e.Txt.StartsWith("¡Chanclazo") || e.Txt.StartsWith("¡No te corras") || e.Txt.StartsWith("¡Aquí no") || e.Txt.StartsWith("¡Y esta"))), "y la reta"); Correr(s, 3f);
            int antes = q.Chanclazos; Correr(s, 6f, () => { if (V2.Dist(m.Pos.XZ, v) > 11f || V2.Dist(m.Pos.XZ, v) < 4f) Poner(s, m, v + new V2(7f, 0f)); s.Entrada(0, new Entrada { Mover = new V2(0f, 0.6f), Rumbo = 0f }); }); Ver.Si(q.Chanclazos == antes, "caminando no pasa nada: " + q.Chanclazos);
            Ver.Si(!s.Objetos.Exists(o => o.Tipo == TipoObjeto.Proyectil && !o.Borrar && o.Item == "chancla" && V3.Dist(o.Pos, q.Vieja.Pos) > 20f), "la chancla volvió sola");
        }
        [Prueba] static void ElPepoSeLleveSuChanclazoYSeVaALaCasa()
        {
            vistos.Clear(); Sala s = Noche(15, "lillo", "pepo"); Monito m = s.MonitoDe(0), p = s.MonitoDe(1); Correr(s, 2f); QuestVieja q = Ofrecida<QuestVieja>(s, m, "vieja"); Poner(s, p, m.Pos.XZ + new V2(30f, 0f));
            Hasta(s, 6f, () => Tecla(s, m, "Escuchar a la Vieja") != null, () => Poner(s, m, q.Vieja.Pos.XZ + new V2(2f, 0f))); Usar(s, m, "Escuchar a la Vieja"); Usar(s, m, "Recoger la chancla"); Usar(s, m, "Devolverle la chancla"); Ver.Si(q.Paso == 1, "paso 1");
            Poner(s, p, q.Vieja.Pos.XZ + new V2(3f, 0f)); Correr(s, 1.5f); Ver.Si(q.Paso == 2, "llegó el Pepo y se ganó su reto: paso " + q.Paso); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == q.Vieja.Id && e.Txt.StartsWith("¡PEPO!")), "¡PEPO!");
            Usar(s, m, "Ayudarle a cargar el saco"); Usar(s, m, "Darle las marraquetas"); Ver.Si(q.Paso == 3, "pan: paso " + q.Paso); Correr(s, QuestVieja.Silencio + 1f, () => { Poner(s, m, q.Vieja.Pos.XZ + new V2(2f, 0f)); Poner(s, p, q.Vieja.Pos.XZ + new V2(-2f, 0f)); });
            Ver.Si(q.Paso == 4, "desayuno: paso " + q.Paso); p.Sueno = 40f; Ver.Si(Usar(s, p, "Irse a la casa con la Vieja"), "el Pepo se va con ella"); Correr(s, ModuloQuests.Fundido + 1f, null, false);
            Ver.Si(p.Llego && p.Final == "mi_casa", "el Pepo amaneció en su casa: " + p.Donde + " " + p.Final); Ver.Si(q.Etapa == EstadoQuest.Activa, "a los demás les quedan unos segundos para quedarse");
            Correr(s, 9f); Ver.Si(q.Etapa == EstadoQuest.Lista, "y la Vieja se fue con él: " + q.Etapa);
        }
        [Prueba] static void ShhhSiCorrenSeDespiertaLaCuadra()
        {
            vistos.Clear(); Sala s = Noche(16, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestVieja q = Ofrecida<QuestVieja>(s, m, "vieja");
            Hasta(s, 6f, () => Tecla(s, m, "Escuchar a la Vieja") != null, () => Poner(s, m, q.Vieja.Pos.XZ + new V2(2f, 0f))); Usar(s, m, "Escuchar a la Vieja"); Usar(s, m, "Recoger la chancla"); Usar(s, m, "Devolverle la chancla");
            Usar(s, m, "Contestarle a la Vieja"); Contestar(s, m, "preguntas"); s.DarPlata(m, 2); Ver.Si(Usar(s, m, "Comprarle marraquetas"), "o se las compra"); Ver.Si(m.Plata == 1, "por una luca: " + m.Plata); Usar(s, m, "Darle las marraquetas"); Ver.Si(q.Paso == 3, "shhh: paso " + q.Paso);
            V2 v = q.Vieja.Pos.XZ; Correr(s, QuestVieja.Silencio * 3f, () => { if (V2.Dist(m.Pos.XZ, v) > 20f || V2.Dist(m.Pos.XZ, v) < 6f) Poner(s, m, v + new V2(10f, 0f)); s.Entrada(0, new Entrada { Mover = new V2(0f, 1f), Rumbo = 0f, Botones = Boton.Correr }); });
            Ver.Si(q.Ruido >= QuestVieja.Ruidos && q.Paso == 4, "corriendo se despertó la cuadra, pero igual hay desayuno: ruidos " + q.Ruido + " paso " + q.Paso); Ver.Si(Vio(e => e.Tipo == TipoEvento.Toast && e.Txt.StartsWith("Se prendió la luz de un vecino")), "se prenden las luces de los vecinos");
        }

        [Prueba] static void LaHieleraCompletaConElFunadoPerdonado()
        {
            // el Funado solo aparece si cabe en el tope de gente: se espera a que se guarden los encuentros de la salida, que no quede al justo por haber llegado teletransportado
            vistos.Clear(); Sala s = Noche(17, "lillo", "prato"); Monito m = s.MonitoDe(0), p = s.MonitoDe(1); Correr(s, 2f); QuestCobs q = Ofrecida<QuestCobs>(s, m, "cobs", 6, null, 11f); Poner(s, p, m.Pos.XZ + new V2(2f, 0f));
            Ver.Si(Array.TrueForAll(q.Gente, n => n != null && n.Ficha.Id == "del_cobs"), "aparece la patota"); Hasta(s, 6f, () => Tecla(s, m, "Preguntarles qué pasa") != null, () => { Poner(s, m, q.Gente[0].Pos.XZ + new V2(1.5f, 0f)); Poner(s, p, q.Gente[0].Pos.XZ + new V2(-1.5f, 1.5f)); });
            Ver.Si(Usar(s, m, "Preguntarles qué pasa"), "les pregunta"); Ver.Si(Usar(s, m, "Scrum contra el COBS"), "scrum"); Contestar(s, m, "scrum"); Ver.Si(q.Paso == 1 && q.Funado != null && q.Hielera != null, "ganó el scrum y aparece el ocho: paso " + q.Paso);
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == p.Id && e.Txt.Contains("Scrum")), "Prato se entusiasma"); float d = V3.Dist(q.Funado.Pos, q.Gente[0].Pos); Ver.Si(d > 40f, "el Funado está en otra cuadra: " + d);
            Ver.Si(Usar(s, m, "Escucharle su versión"), "le escucha su versión"); Ver.Si(q.Paso == 2 && q.Perdonado, "soltó la hielera: paso " + q.Paso);
            Poner(s, p, m.Pos.XZ + new V2(30f, 0f)); Ver.Si(Usar(s, m, "Cargar la hielera"), "carga la hielera"); Ver.Si(q.Carga == m, "la lleva"); Correr(s, 0.3f); Ver.Si(m.Tiene("lento_hielera") && m.Tiene("manos"), "sola pesa: va lento y con las manos ocupadas");
            Poner(s, p, m.Pos.XZ + new V2(1.5f, 0f)); Correr(s, 0.5f, () => Poner(s, p, m.Pos.XZ + new V2(1.5f, 0f))); Ver.Si(!m.Tiene("lento_hielera"), "entre dos no");
            Ver.Si(Usar(s, m, "Dejar la capitana en el suelo") && q.Carga == null && !m.Tiene("manos"), "se puede dejar en el suelo"); Ver.Si(Usar(s, m, "Cargar la hielera") && q.Carga == m, "y volver a tomarla");
            float largo = V2.Dist(m.Pos.XZ, q.DondeAsado); Ver.Si(largo > 40f, "el asado queda lejos: " + largo); Poner(s, m, q.DondeAsado + new V2(2f, 0f)); Correr(s, 0.5f); Ver.Si(q.Paso == 3 && q.Carga == null, "llegó la capitana: paso " + q.Paso); Ver.Si(m.TieneItem("chela") || s.Objetos.Exists(o => o.Item == "chela"), "con chela");
            Ver.Si(Usar(s, m, "Aprenderse el grito"), "el grito"); Contestar(s, m, "preguntas"); Ver.Si(q.Paso == 4, "les salió el grito: paso " + q.Paso);
            Npc mala = s.CrearNpc("la_ex", m.Pos.XZ + new V2(12f, 0f)); mala.Hostil = true; Ver.Si(Hasta(s, 8f, () => mala.Mov.Estado == Estado.Flop || mala.Tiene("aturdido"), () => { if (!mala.Borrar) s.Mandar(mala, m.Pos.XZ + new V2(2.5f, 0f)); }), "la patota bota a la que se acerca");
            Correr(s, QuestCobs.EscoltaPrato + 2f); Ver.Si(q.Etapa == EstadoQuest.Lista && Panel("cobs", EstadoQuest.Lista), "quedó lista: " + q.Etapa);
        }
        [Prueba] static void ConLaLinternaElFunadoArranca()
        {
            vistos.Clear(); Sala s = Noche(18, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestCobs q = Ofrecida<QuestCobs>(s, m, "cobs"); Hasta(s, 6f, () => Tecla(s, m, "Preguntarles qué pasa") != null, () => Poner(s, m, q.Gente[0].Pos.XZ + new V2(1.5f, 0f)));
            Usar(s, m, "Preguntarles qué pasa"); Ver.Si(Usar(s, m, "Fondo blanco contra el COBS"), "fondo blanco"); float c = m.Curadera; Contestar(s, m, "fondo_blanco"); Ver.Si(q.Paso == 1 && m.Curadera > c, "con fondo blanco también, y curado: paso " + q.Paso);
            V2 d = (q.Funado.Pos.XZ - q.Hielera.Pos.XZ).Normal; Poner(s, m, q.Funado.Pos.XZ + new V2(5f, 0f)); m.Linterna = true; m.Mov.Rumbo = m.Rumbo = Mate.Rumbo(q.Funado.Pos.XZ - m.Pos.XZ); Correr(s, 0.5f, () => { m.Linterna = true; s.Entrada(0, new Entrada { Rumbo = m.Mov.Rumbo }); });
            Ver.Si(q.Paso == 2 && !q.Perdonado, "el Funado se tapó la cara y arrancó: paso " + q.Paso); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.Txt.Contains("GRABANDO")), "¿me estás grabando?");
            V2 lejos = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, q.Hielera.Pos.XZ, 260f, 330f)); Correr(s, q.Paciencia + 10f, () => Poner(s, m, lejos)); Ver.Si(q.Etapa == EstadoQuest.Dejada, "a medias: " + q.Etapa);
        }

        [Prueba] static void ElMonjeCompletoDejaLaPlataDelUber()
        {
            vistos.Clear(); Sala s = Noche(19, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestMonje q = Ofrecida<QuestMonje>(s, m, "monje"); Ver.Si(q.Monje != null && q.Monje.Ficha.Id == "el_monje", "aparece el Monje");
            Ver.Si(Hasta(s, 12f, () => Tecla(s, m, "Escuchar al Monje") != null), "se acerca solo y te levanta la mano"); Ver.Si(Usar(s, m, "Escuchar al Monje"), "se le escucha"); int plata = m.Plata;
            Ver.Si(Hasta(s, QuestMonje.Escuchar + 10f, () => q.Paso == 1, () => Poner(s, m, q.Monje.Pos.XZ + new V2(1.5f, 0f))), "le aguantó la conversación: paso " + q.Paso + " oído " + q.Oido); Ver.Si(m.Plata == plata + 2, "invita su viejo: " + m.Plata);
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.A == q.Monje.Id && e.Txt.Contains("de mi viejo")), "todo es de su viejo");
            if (q.ElLocal != null) { Ver.Si(Hasta(s, 120f, () => Tecla(s, m, "a la cuenta de mi viejo") != null, () => Poner(s, m, q.Monje.Pos.XZ + new V2(1.5f, 0f))), "lo acompaña al local"); Ver.Si(Usar(s, m, "a la cuenta de mi viejo"), "pide a la cuenta del viejo"); }
            Ver.Si(q.Paso == 2, "comieron: paso " + q.Paso); Ver.Si(Usar(s, m, "Prestarle el celular"), "le presta el celular"); float b = m.Bateria; Correr(s, QuestMonje.Hablar + 1f); Ver.Si(q.Paso == 3 && m.Plata == plata + 5, "la secretaria del viejo: paso " + q.Paso + " plata " + m.Plata);
            Ver.Si(Vio(e => e.Tipo == TipoEvento.Telefono && e.Para == 0 && e.Txt.Contains("secretaria")), "le llega el WhatsApp");
            foreach (Npc h in new List<Npc>(q.Hermanos)) { Ver.Si(h.Ficha.Id == "el_monje" && V3.Dist(h.Pos, q.Monje.Pos) > 30f, "un hermano igual, lejos"); Poner(s, m, h.Pos.XZ + new V2(1.5f, 0f)); Correr(s, 0.2f); Ver.Si(Usar(s, m, "lo busca su hermano"), "le avisa al hermano"); }
            Ver.Si(Hasta(s, 90f, () => q.Paso == 4, () => Poner(s, m, q.Monje.Pos.XZ + new V2(1.5f, 0f))), "los hermanos llegan solos por la calle y sale la foto de los tres: paso " + q.Paso);
            Ver.Si(q.Hermanos.Count == 0 || Vio(e => e.Tipo == TipoEvento.Sonido && e.Txt == "foto"), "con foto"); plata = m.Plata;
            Ver.Si(Hasta(s, 120f, () => q.Etapa == EstadoQuest.Lista, () => { if (q.Monje != null) Poner(s, m, q.Monje.Pos.XZ + new V2(1.5f, 0f)); }), "el chofer del viejo lo pasó a buscar: " + q.Etapa + " paso " + q.Paso);
            Ver.Si(m.Plata == plata + ModuloUber.Tarifa(s.Run.Mods), "le dejó la plata del Uber: " + m.Plata); Ver.Si(q.AutoViejo != null && q.AutoViejo.Tipo == TipoAuto.Transito && V2.Dist(q.AutoViejo.Pos.XZ, q.Esquina) < 8f, "el auto del viejo llegó manejando hasta la esquina"); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.Txt.Contains("auto de mi viejo")), "llegó el auto del viejo");
        }
        [Prueba] static void SiLePeganAlMonjeSueltaLaPlataYSeAcaba()
        {
            vistos.Clear(); Sala s = Noche(20, "lillo"); Monito m = s.MonitoDe(0); Correr(s, 2f); QuestMonje q = Ofrecida<QuestMonje>(s, m, "monje"); Hasta(s, 12f, () => Tecla(s, m, "Escuchar al Monje") != null); Usar(s, m, "Escuchar al Monje");
            Npc n = q.Monje; Empujar(s, m, n); Ver.Si(q.Etapa == EstadoQuest.Perdida && Q(s).Actual != q, "se acabó: " + q.Etapa); Ver.Si(s.Objetos.Exists(o => o.Item == Cosas.Lucas && o.Cantidad == 5 && !o.Borrar), "soltó las 5 lucas");
            Ver.Si(Panel("monje", EstadoQuest.Perdida), "el panel lo dice"); Ver.Si(Vio(e => e.Tipo == TipoEvento.Decir && e.Txt.Contains("se va a enterar")), "su viejo se va a enterar");
        }

        /// <summary>Las seis en una noche larga con dos personas dando vueltas: nunca hay más de una, cada una sale lejos de la disco y entre una y otra pasa el rato.</summary>
        [Prueba] static void LasSeisDeAUnaYSeparadas()
        {
            vistos.Clear(); Sala s = Noche(21, "lillo", "pablo"); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); HashSet<string> vistas = new HashSet<string>(); List<V3> ganchos = new List<V3>(); List<float> cuando = new List<float>(); Quest antes = null; int k = 0;
            Correr(s, 600f, () =>
            {
                k++; if (k % 150 == 0) { Poner(s, a, s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, a.Pos.XZ, 60f, 140f))); Poner(s, b, s.Mundo.Caminable(a.Pos.XZ + new V2(3f, 0f))); }
                Quest q = Q(s).Actual; if (q != null && q != antes) { vistas.Add(q.Id); ganchos.Add(q.Gancho); cuando.Add(s.TFase); Ver.Si(V2.Dist(q.Gancho.XZ, Disco(s)) >= ModuloQuests.LejosDisco && s.TFase >= ModuloQuests.Primera, q.Id + " salió lejos de la disco y después del minuto y medio"); }
                antes = q; int n = ModuloDirector.Gente(s, true); Ver.Si(n <= ModuloDirector.MaxNpcs + 2, "no se pasa del tope de gente (sin los peatones de relleno, que tienen el suyo): " + n);
            });
            for (int i = 1; i < cuando.Count; i++) Ver.Si(cuando[i] - cuando[i - 1] >= ModuloQuests.TrasRetirar - 1f, "entre una y otra pasa el rato: " + (cuando[i] - cuando[i - 1]));
            Ver.Si(vistas.Count >= 3, "en diez minutos salen varias distintas: " + string.Join(",", vistas));
        }
}
}
