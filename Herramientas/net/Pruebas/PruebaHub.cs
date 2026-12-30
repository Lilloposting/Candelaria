using System;
using System.Collections.Generic;
using System.IO;

namespace Cande.Pruebas
{
    /// <summary>Para armar partidas que parten en la disco, con las fichas de verdad.</summary>
    public static class EnHub
    {
        static Catalogo fichas;
        /// <summary>Busca un archivo del repositorio desde la carpeta donde se corre hacia arriba.</summary>
        public static string Archivo(string cual) { for (DirectoryInfo d = new DirectoryInfo(Directory.GetCurrentDirectory()); d != null; d = d.Parent) { string r = Path.Combine(d.FullName, cual); if (File.Exists(r)) return File.ReadAllText(r); } return null; }
        public static Catalogo Fichas() { return fichas ?? (fichas = Catalogo.Leer(Archivo("Assets/Candelaria/Resources/Datos/personajes.json"))); }
        /// <summary>El pueblo plano de pruebas con casas de varios amigos: unas cerca, otras lejos.</summary>
        public static MundoPlano Plano()
        {
            MundoPlano w = new MundoPlano(); w.Casas[0].Lejos = true; string[] a = { "abdo", "pepo", "tala", "ian", "pablo", "maluk" }; bool[] lejos = { false, false, true, false, false, true };
            for (int i = 0; i < a.Length; i++) w.Casas.Add(new CasaAmigo { Indice = i + 1, Id = "casa_" + a[i], Apodo = a[i], Calle = a[i], Pos = new V2(-150 + i * 50, -150), Tam = new V2(12, 10), Entrada = new V2(-150 + i * 50, -143), Reja = new V2(-150 + i * 50, -136), Lejos = lejos[i] });
            w.Lugares.Add(new Lugar { Indice = 3, Id = "mcdonalds", Nombre = "McDo", Tipo = "comida", Pos = new V2(-80, -60), Tam = new V2(20, 16), Entrada = new V2(-80, -50), Funcion = "compra" });
            w.Lugares.Add(new Lugar { Indice = 4, Id = "zoco", Nombre = "Zoco", Tipo = "mall", Pos = new V2(90, -60), Tam = new V2(30, 30), Entrada = new V2(90, -44), Funcion = "refugio" }); return w;
        }
        public static Sala Sala(int jugadores, int semilla = 5, params Modulo[] mas)
        {
            Sala s = new Sala(new MundoConHub(Plano()), Fichas(), semilla); s.Con(new ModuloHub()); foreach (Modulo m in mas) s.Con(m); s.Con(new ModuloFinales()); for (int i = 0; i < jugadores; i++) s.Entrar("J" + i); return s;
        }
        public static void Msg(Sala s, int slot, string tipo, int a = 0, float n = 0f, string txt = "") { s.Mensaje(slot, new MensajeCliente { Tipo = tipo, A = a, N = n, Txt = txt }); }
        /// <summary>Junta los eventos que van saliendo.</summary>
        public static List<Evento> Pasar(Sala s, float seg, Action antes = null) { List<Evento> l = new List<Evento>(s.Eventos); int n = (int)Math.Ceiling(seg * Reglas.Hz); for (int i = 0; i < n; i++) { if (antes != null) antes(); s.Avanzar(); l.AddRange(s.Eventos); } return l; }
        public static V3 Local(Sala s, Monito m) { return MedidasHub.ALocal(MundoConHub.Medio(s.Mundo), m.Mov.Pos); }
        public static void Poner(Sala s, Monito m, V3 local) { m.Poner(MedidasHub.AMundo(MundoConHub.Medio(s.Mundo), local)); m.Mov.Estado = Estado.DePie; m.Mov.EnSuelo = true; }
        public static void Quieto(Sala s, int slot, Boton b = Boton.Nada) { s.Entrada(slot, new Entrada { Botones = b, Rumbo = s.MonitoDe(slot) != null ? s.MonitoDe(slot).Rumbo : 0f }); }
        /// <summary>Se para en un punto de la disco y aprieta E (o lo mantiene).</summary>
        public static List<Evento> Usar(Sala s, int slot, V3 local, float seg = 0.2f)
        {
            Poner(s, s.MonitoDe(slot), local); List<Evento> l = Pasar(s, 0.1f, () => Quieto(s, slot)); l.AddRange(Pasar(s, seg, () => Quieto(s, slot, Boton.Usar))); l.AddRange(Pasar(s, 0.1f, () => Quieto(s, slot))); return l;
        }
        public static V3 Punto(string id) { return MedidasHub.Puntos[MedidasHub.Punto(id)].Pos; }
        public static bool Hay(List<Evento> l, TipoEvento t, string parte, int para = -9) { return l.Exists(e => e.Tipo == t && (e.Txt ?? "").StartsWith(parte, StringComparison.Ordinal) && (para == -9 || e.Para == para)); }
        /// <summary>Todos caen y salen a la calle.</summary>
        public static Sala Salir(Sala s) { for (int i = 0; i < 8; i++) if (s.Asientos[i] != null && !s.Asientos[i].EsBot) { Msg(s, i, "caer"); Msg(s, i, "listo", 1); } Pasar(s, 4f); while (s.Fase == Fase.Intro) s.Avanzar(); return s; }
    }

    static class PruebaHub
    {
        [Prueba] static void MedidasSinTropiezos()
        {
            MundoConHub w = new MundoConHub(new MundoPlano()); Func<V3, bool> libre = p => w.Libre(MedidasHub.AMundo(w.Centro, p), 0.36f, 1.75f);
            foreach (V3 p in MedidasHub.Aparecer) Ver.Si(libre(p), "se aparece en un hueco " + p); foreach (V3 p in MedidasHub.Minas) Ver.Si(libre(p), "mina " + p); foreach (V3 p in MedidasHub.Zapatos) Ver.Si(libre(p + new V3(0, 0.02f, 0)), "zapato " + p);
            Ver.Si(libre(MedidasHub.Bartender) && libre(MedidasHub.Guardia) && libre(MedidasHub.Regador) && libre(MedidasHub.Dj) && libre(MedidasHub.Wajeado), "la gente cabe donde está"); List<V2> r = new List<V2>();
            foreach (PuntoHub q in MedidasHub.Puntos) { Ver.Si(libre(q.Pos), "punto " + q.Id); if (q.Id != "dj") Ver.Si(RutaHub.Buscar(MedidasHub.Aparecer[0].XZ, q.Pos.XZ, r) && r.Count > 0, "se llega caminando a " + q.Id); }
            foreach (V3 z in MedidasHub.Zapatos) Ver.Si(RutaHub.Buscar(MedidasHub.Aparecer[0].XZ, z.XZ, r), "se llega al zapato " + z);
            foreach (HuevoHub h in MedidasHub.Huevos) if (h.Como == "mirar") { V2 c = RutaHub.Cercano(h.Pos.XZ); Ver.Si(V2.Dist(c, h.Pos.XZ) < h.Radio - 0.1f, "se alcanza " + h.Id + " desde " + c); Ver.Si(RutaHub.Buscar(MedidasHub.Aparecer[0].XZ, c, r), "se llega a " + h.Id); }
            Ver.Si(MedidasHub.Huevos.Length == 12, "son 12");
        }
        [Prueba] static void ChoquesYAlturas()
        {
            MundoConHub w = new MundoConHub(new MundoPlano()); V3 p = MedidasHub.AMundo(w.Centro, new V3(0, 0, 0)); Choque c; Ver.Cerca(w.Suelo(p.X, p.Z, p.Y), MedidasHub.Piso, 0f, "piso"); Ver.Cerca(w.Suelo(p.X, p.Z, 0f), 0f, 0f, "arriba sigue el pueblo");
            for (int k = 0; k < 24; k++) { V3 q = p; V2 d = Mate.Dir(k * Mate.DosPI / 24f) * 0.25f; for (int i = 0; i < 300; i++) { q = w.Mover(q, d.Con(0f), Reglas.Radio, Reglas.Alto, out c); q.Y = w.Suelo(q.X, q.Z, q.Y); } V3 l = MedidasHub.ALocal(w.Centro, q); Ver.Si(Math.Abs(l.X) <= MedidasHub.MedioX && Math.Abs(l.Z) <= MedidasHub.MedioZ && w.Libre(q, 0.3f, 1.7f), "no se atraviesa nada " + l); }
            V3 b = MedidasHub.AMundo(w.Centro, new V3(-10.3f, 0, 1.5f)); w.Mover(b, new V3(-0.3f, 0, 0), Reglas.Radio, Reglas.Alto, out c); Ver.Si(c.Muro && c.Trepable && c.Normal.X > 0.9f, "la barra choca y se trepa"); Ver.Cerca(c.Tope, MedidasHub.Piso + 1.1f, 0.01f, "hasta su borde");
            V3 t = MedidasHub.AMundo(w.Centro, new V3(0, 0, 6.1f)); t = w.Mover(t, new V3(0, 0, 0.3f), Reglas.Radio, Reglas.Alto, out c); Ver.Si(!c.Muro, "a la tarima se sube caminando"); Ver.Cerca(w.Suelo(t.X, t.Z, t.Y), MedidasHub.Piso + MedidasHub.TarimaAlto, 0.01f, "altura de la tarima");
            Ver.Si(!w.Ve(MedidasHub.AMundo(w.Centro, new V3(-9f, 1f, -5f)), MedidasHub.AMundo(w.Centro, new V3(-9f, 1f, -8.9f))) && w.Ve(p + new V3(0, 1, 0), p + new V3(3, 1, 0)) && !w.Ve(p, new V3(0, 1, 0)), "vista");
        }
        [Prueba] static void SinCaerNoHayCuerpo()
        {
            Sala s = EnHub.Sala(2); EnHub.Pasar(s, 1f); Ver.Si(s.Fase == Fase.Lobby && s.Monitos.Count == 0 && s.Asientos[0].MonitoId == 0, "pantalla de elegir: sin cuerpo"); EnHub.Msg(s, 0, "listo", 1); EnHub.Pasar(s, 5f); Ver.Si(s.Fase == Fase.Lobby, "sin caer no se sale");
            EnHub.Msg(s, 0, "elegir", 0, 0f, "pablo"); EnHub.Msg(s, 0, "bolsillos", 0, 0f, "llaves,celular,billetera"); EnHub.Msg(s, 0, "caer"); Monito m = s.MonitoDe(0); Ver.Si(m != null && m.Ficha.Id == "pablo" && s.Monitos.Count == 1, "cae el que eligió"); float y = m.Mov.Pos.Y; EnHub.Pasar(s, 1.5f);
            V3 l = EnHub.Local(s, m); Ver.Si(y > MedidasHub.Piso + 1.5f && Math.Abs(l.Y) < 0.01f && m.Mov.Estado == Estado.DePie, "cae parado adentro de la disco " + l); Ver.Si(m.Items[0] == "llaves:pablo" && m.Items[1] == "celular:pablo" && m.Items[Reglas.ManoIzq] == "billetera:pablo", "con las cosas en el orden que pidió");
            EnHub.Msg(s, 0, "bolsillos", 0, 0f, "llaves,llaves,billetera"); Ver.Si(m.Items[1] == "celular:pablo", "un orden inválido no se acepta"); Ver.Si(s.Npcs.Count >= 7 && s.Npcs.Exists(n => n.Ficha.Id == "el_wajeado") && s.Npcs.Exists(n => n.Ficha.Id == "el_regador"), "hay gente en la disco: " + s.Npcs.Count);
        }
        [Prueba] static void CaminaBailaYEmpujaSinPerderNada()
        {
            Sala s = EnHub.Sala(2); EnHub.Msg(s, 0, "caer"); EnHub.Msg(s, 1, "caer"); EnHub.Pasar(s, 1.5f); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); EnHub.Poner(s, a, new V3(0, 0, -2)); EnHub.Poner(s, b, new V3(0, 0, -0.8f)); int k = 0;
            EnHub.Pasar(s, 0.4f, () => s.Entrada(0, new Entrada { Rumbo = 0f, Botones = k++ == 3 ? Boton.Golpe : Boton.Nada })); Ver.Si(b.Mov.Estado == Estado.Flop, "se empujan"); EnHub.Pasar(s, 3f, () => EnHub.Quieto(s, 0)); Ver.Si(b.Mov.Estado == Estado.DePie && b.TieneCelular && b.TieneBilletera && b.ConLlaves && b.Vida >= b.VidaMax, "y no pierden nada");
            s.Danar(b, a, 500f, "x"); Ver.Si(b.Vida >= b.VidaMax && b.EnPie, "nadie se muere en la disco"); s.IrseDeWaja(b); Ver.Si(b.TieneCelular && b.Mov.Estado == Estado.Flop, "ni wajeando se le cae el celular"); EnHub.Pasar(s, 4f);
            EnHub.Poner(s, a, new V3(0, 0, 1)); List<Evento> l = null; EnHub.Msg(s, 0, "baile", 2); l = EnHub.Pasar(s, 1f, () => EnHub.Quieto(s, 0)); Ver.Si(a.Mov.Estado == Estado.Bailando && l.Exists(e => e.Tipo == TipoEvento.Baile && e.A == a.Id && e.N == 2f), "baila"); V3 p = a.Mov.Pos;
            EnHub.Pasar(s, 1f, () => s.Entrada(0, Armar.Ent(new V2(0, -1)))); Ver.Si(a.Mov.Estado != Estado.Bailando && V3.Dist(p, a.Mov.Pos) > 1.5f, "deja de bailar al moverse: " + a.Mov.Estado + " " + V3.Dist(p, a.Mov.Pos)); float sueno = a.Sueno; EnHub.Pasar(s, 60f); Ver.Si(s.Fase == Fase.Lobby && a.Sueno == sueno && s.Run.Hora == Reglas.HoraInicio, "aquí no pasa la noche");
        }
        [Prueba] static void LoQueTomasSaleContigo()
        {
            Sala s = EnHub.Sala(1); EnHub.Msg(s, 0, "elegir", 0, 0f, "ian"); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); Monito m = s.MonitoDe(0); float c0 = m.Curadera; EnHub.Usar(s, 0, EnHub.Punto("chela"), 1f); float c1 = m.Curadera; Ver.Si(c1 > c0 + 10f && m.Tragos == 1, "chela gratis " + c0 + " a " + c1);
            EnHub.Usar(s, 0, EnHub.Punto("chela"), 1f); Ver.Si(m.Tragos == 1, "de a una"); EnHub.Pasar(s, 3f); EnHub.Usar(s, 0, EnHub.Punto("piscola"), 1f); Ver.Si(m.Curadera > c1 + 20f && m.Tragos == 2, "y piscola"); float c2 = m.Curadera; EnHub.Msg(s, 0, "listo", 1); List<Evento> l = EnHub.Pasar(s, 3.3f);
            Ver.Si(s.Fase == Fase.Intro && EnHub.Hay(l, TipoEvento.Hub, "cuenta"), "salen: " + s.Fase); Monito n = s.MonitoDe(0); Ver.Si(n != m && n.Ficha.Id == "ian" && Math.Abs(n.Curadera - c2) < 3f && n.Tragos == 2, "sale con lo tomado: " + n.Curadera + " de " + c2); Ver.Si(n.Extra == (byte)n.Curadera, "se le nota en la salida"); Ver.Si(n.Mov.Pos.Y > -1f && s.Npcs.Count == 0 && s.Objetos.Count == 0 && s.Interactuables.Count == 0, "afuera, y la disco quedó vacía");
        }
        [Prueba] static void TodosListosOElAnfitrion()
        {
            Sala s = EnHub.Sala(3); for (int i = 0; i < 3; i++) EnHub.Msg(s, i, "caer"); EnHub.Pasar(s, 1f); EnHub.Msg(s, 0, "listo", 1); EnHub.Msg(s, 1, "listo", 1); EnHub.Pasar(s, 5f); Ver.Si(s.Fase == Fase.Lobby, "falta uno"); EnHub.Usar(s, 2, EnHub.Punto("puerta")); Ver.Si(s.Asientos[2].Listo, "la puerta también sirve"); EnHub.Pasar(s, 1f); EnHub.Msg(s, 1, "listo", 0); List<Evento> l = EnHub.Pasar(s, 4f);
            Ver.Si(s.Fase == Fase.Lobby && l.Exists(e => e.Tipo == TipoEvento.Hub && e.Txt == "cuenta" && e.N < 0f), "uno se arrepintió"); EnHub.Msg(s, 1, "empezar"); Ver.Si(s.Fase == Fase.Lobby, "solo el anfitrión apura"); EnHub.Msg(s, 0, "empezar"); Ver.Si(s.Fase == Fase.Intro, "el anfitrión decide");
            while (s.Fase == Fase.Intro) s.Avanzar(); foreach (Monito m in s.Monitos.ToArray()) if (m.Jugador >= 0 && !m.Fantasma) s.Llegar(m, "casa:abdo"); s.Avanzar(); Ver.Si(s.Fase == Fase.Final, "se acabó"); EnHub.Msg(s, 0, "lobby"); Ver.Si(s.Fase == Fase.Lobby && s.Monitos.Count == 0 && s.Asientos[0].MonitoId == 0, "de vuelta a la pantalla de elegir"); int id = 0; EnHub.Msg(s, 0, "caer"); id = s.MonitoDe(0).Id; Ver.Si(id > 8, "los números no se repiten con los de la noche: " + id); Ver.Cerca(s.MonitoDe(0).Curadera, 28f, 0.1f, "la previa parte de nuevo");
        }
        [Prueba] static void DisputaPorUnAmigo()
        {
            int gano = 0, perdio = 0; for (int semilla = 1; semilla <= 12; semilla++)
            {
                Sala s = EnHub.Sala(2, semilla); s.Asientos[0].Ficha = "pablo"; s.Asientos[1].Ficha = "ian"; EnHub.Msg(s, 1, "elegir", 0, 0f, "pablo"); Ver.Si(EnHub.Hay(s.Eventos, TipoEvento.Hub, "charla|", 0) && EnHub.Hay(s.Eventos, TipoEvento.Hub, "charla|", 1), "los dos juegan"); EnHub.Msg(s, 0, "caer"); Ver.Si(s.MonitoDe(0) == null, "primero se resuelve");
                if (semilla % 2 == 0) { EnHub.Msg(s, 0, "charla", 0); EnHub.Msg(s, 1, "charla", semilla % 4 == 0 ? 1 : 2); EnHub.Pasar(s, 0.2f); } else EnHub.Pasar(s, 30f);
                bool a = s.Asientos[1].Ficha == "pablo"; if (a) gano++; else perdio++; Ver.Si(a ? s.Asientos[0].Ficha == "ian" : s.Asientos[0].Ficha == "pablo" && s.Asientos[1].Ficha == "ian", "nadie queda repetido ni sin amigo"); if (semilla % 2 == 0) Ver.Si(a == (semilla % 4 == 0), "papel le gana a piedra, tijera no");
            }
            Ver.Si(gano > 1 && perdio > 1, gano + " y " + perdio); Sala t = EnHub.Sala(2); EnHub.Msg(t, 0, "elegir", 0, 0f, "pablo"); EnHub.Msg(t, 0, "caer"); EnHub.Msg(t, 1, "elegir", 0, 0f, "pablo"); Ver.Si(t.Asientos[1].Ficha != "pablo" && !EnHub.Hay(t.Eventos, TipoEvento.Hub, "charla|"), "si ya cayó no se discute");
            int bot = t.Entrar("Bot", true); t.Asientos[bot].Ficha = "tala"; EnHub.Msg(t, 1, "elegir", 0, 0f, "tala"); Ver.Si(t.Asientos[1].Ficha == "tala" && t.Asientos[bot].Ficha != "tala", "la máquina cede");
        }
        [Prueba] static void CambiarseAdentro() { Sala s = EnHub.Sala(1); EnHub.Msg(s, 0, "elegir", 0, 0f, "ian"); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 2f); Monito a = s.MonitoDe(0); a.Curadera = 61f; List<Evento> l = EnHub.Usar(s, 0, EnHub.Punto("guardarropia")); Ver.Si(EnHub.Hay(l, TipoEvento.Hub, "pantalla|guardarropia", 0), "abre la pantalla"); EnHub.Msg(s, 0, "elegir", 0, 0f, "tala"); s.Avanzar(); Monito b = s.MonitoDe(0); Ver.Si(b != a && b.Ficha.Id == "tala" && s.Monitos.Count == 1 && V3.Dist(a.Mov.Pos, b.Mov.Pos) < 0.5f && Math.Abs(b.Curadera - 61f) < 1f, "queda en el mismo lugar e igual de curado"); }
        [Prueba] static void MinasConTresRespuestas()
        {
            int si = 0, no = 0; HashSet<string> quienes = new HashSet<string>(); for (int semilla = 1; semilla <= 10; semilla++) foreach (bool bien in new[] { true, false })
                {
                    Sala s = EnHub.Sala(1, semilla); EnHub.Msg(s, 0, "elegir", 0, 0f, "pablo"); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); Interactuable i = s.Interactuables.Find(x => x.Tipo == "mina"); Npc n = (Npc)s.Buscar(i.Sigue); quienes.Add(n.Ficha.Id); MinaHub d = Array.Find(TextosHub.Minas, x => x.Ficha == n.Ficha.Id);
                    V2 lado = RutaHub.Cercano(MedidasHub.ALocal(MundoConHub.Medio(s.Mundo), n.Mov.Pos).XZ + new V2(0.6f, 0.9f)); List<Evento> l = EnHub.Usar(s, 0, lado.Con(RutaHub.Piso(lado))); bool dio = false, corto = false;
                    for (int v = 0; v < 2; v++)
                    {
                        Evento q = l.FindLast(e => e.Tipo == TipoEvento.Hub && e.Txt.StartsWith("charla|")); Ver.Si(q.Txt != null && q.A == n.Id && q.N > 5f, "abre la conversación"); string[] t = q.Txt.Split('|'); Ver.Si(t.Length == 6, "tres respuestas"); PreguntaHub p = Array.Find(d.Preguntas, x => x.Frase == t[2]); Ver.Si(p != null, "pregunta conocida"); int cual = 0; for (int r = 0; r < 3; r++) if (p.P[Array.IndexOf(p.R, t[3 + r])] == (bien ? 1 : -1)) cual = r;
                        EnHub.Msg(s, 0, "charla", cual); l = EnHub.Pasar(s, 0.2f, () => EnHub.Quieto(s, 0)); if (EnHub.Hay(l, TipoEvento.Hub, "contacto|" + n.Ficha.Id, 0)) dio = true; if (EnHub.Hay(l, TipoEvento.Toast, "Te dejó hablando solo", 0)) corto = true;
                    }
                    Ver.Si(bien ? dio && !corto : corto && !dio, "si le caes bien te da su Instagram y si no te deja hablando solo"); if (bien) si++; else no++; Ver.Si(i.Texto(s.MonitoDe(0)) == null, "una vez por noche"); EnHub.Salir(s); Monito m = s.MonitoDe(0); Ver.Si(m.Contactos.Count == (bien ? 1 : 0) && (!bien || m.Contactos[0] == n.Ficha.Id), "sale con el contacto anotado");
                }
            Ver.Si(si == 10 && no == 10 && quienes.Count >= 3, "varias minas distintas: " + quienes.Count);
        }
        [Prueba] static void ElZapatoVale2Lucas()
        {
            Sala s = EnHub.Sala(1); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); Monito m = s.MonitoDe(0); Interactuable z = s.Interactuables.Find(x => x.Tipo == "zapato"), w = s.Interactuables.Find(x => x.Tipo == "wajeado"); V3 l = MedidasHub.ALocal(MundoConHub.Medio(s.Mundo), z.Pos); List<Evento> ev = EnHub.Usar(s, 0, new V3(l.X, l.Y - 0.05f, l.Z)); Ver.Si(m.TieneItem("zapato"), "lo encuentra");
            EnHub.Usar(s, 0, MedidasHub.Wajeado + new V3(0.2f, 0, -1.7f)); Ver.Si(!m.TieneItem("zapato") && m.Plata == 2 && s.Mod<ModuloHub>().ZapatoEntregado, "se lo devuelve: " + m.Plata); EnHub.Usar(s, 0, MedidasHub.Wajeado + new V3(0.2f, 0, -1.7f)); Ver.Si(m.Plata == 2, "una vez"); Ver.Si(!s.Interactuables.Exists(x => x.Tipo == "zapato"), "no hay otro zapato"); EnHub.Salir(s); Ver.Si(s.MonitoDe(0).Plata == 2, "y con eso sale: " + s.MonitoDe(0).Plata);
        }
        [Prueba] static void ElCharcoDelWajeado()
        {
            Sala s = EnHub.Sala(3); for (int i = 0; i < 3; i++) EnHub.Msg(s, i, "caer"); EnHub.Pasar(s, 1.5f); Monito m = s.MonitoDe(0); m.Curadera = 0f; V3 w = MedidasHub.Wajeado; EnHub.Poner(s, m, w + new V3(0.3f, 0, -3.4f)); bool cayo = false; EnHub.Pasar(s, 1.6f, () => { s.Entrada(0, Armar.Ent(new V2(0, 1))); cayo |= m.Mov.Estado == Estado.Flop; }); Ver.Si(!cayo, "caminando no pasa nada");
            EnHub.Poner(s, m, w + new V3(0.3f, 0, -4f)); m.Mov.Vel = new V3(0, 0, 0); EnHub.Pasar(s, 1.6f, () => { s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr)); cayo |= m.Mov.Estado == Estado.Flop; }); Ver.Si(cayo, "corriendo se resbala"); Ver.Si(m.TieneCelular, "sin perder el celular"); EnHub.Pasar(s, 5f);
            Objeto c = s.Objetos.Find(o => o.Tipo == TipoObjeto.Vomito && o.Queda < 0f); EnHub.Poner(s, m, w + new V3(0.5f, 0, -2f)); EnHub.Poner(s, s.MonitoDe(1), w + new V3(-0.6f, 0, -2f)); EnHub.Msg(s, 0, "baile", 1); EnHub.Msg(s, 1, "baile", 1); float r = 0f; List<Evento> l = EnHub.Pasar(s, 12f, () => { EnHub.Quieto(s, 0); EnHub.Quieto(s, 1); r = Math.Max(r, c.Radio); }); Ver.Si(EnHub.Hay(l, TipoEvento.Decir, "Aléjense, viene otra") && r > 2.3f, "otra más: " + r);
        }
        [Prueba] static void ElRegadorRiega()
        {
            int conCharco = 0, cayeron = 0; for (int semilla = 1; semilla <= 6; semilla++)
            {
                Sala s = EnHub.Sala(1, semilla); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); Monito m = s.MonitoDe(0); Npc n = s.Npcs.Find(x => x.Ficha.Id == "el_regador"); EnHub.Poner(s, m, new V3(5.6f, 0, -1.2f)); EnHub.Pasar(s, 9f, () => EnHub.Quieto(s, 0)); Ver.Si(V3.Dist(n.Mov.Pos, m.Mov.Pos) < 3f, "se le pone al frente: " + V3.Dist(n.Mov.Pos, m.Mov.Pos)); V2 f = Mate.Dir(n.Mov.Rumbo);
                List<Objeto> ch = s.Objetos.FindAll(o => o.Item == "regador"); if (ch.Count > 0) conCharco++; foreach (Objeto o in ch) Ver.Si(o.Queda < 11f || V2.Punto(o.Pos.XZ - n.Mov.Pos.XZ, f) > 0.3f, "riega para adelante"); Ver.Si(m.Tiene("mojado"), "lo dejó mojado"); int antes = ch.Count; EnHub.Msg(s, 0, "chat", 0, 0f, "no te escucho"); Ver.Si(s.Objetos.FindAll(o => o.Item == "regador").Count >= antes, "si le contestan se emociona");
                m.Curadera = 0f; bool cae = false; EnHub.Pasar(s, 4f, () => { V2 d = n.Mov.Pos.XZ - m.Mov.Pos.XZ; s.Entrada(0, Armar.Ent(d.Largo > 0.8f ? d.Normal : new V2(1, 0), Boton.Correr)); cae |= m.Mov.Estado == Estado.Flop; }); if (cae) cayeron++;
            }
            Ver.Si(conCharco == 6 && cayeron >= 4, "se resbalan al frente de él: " + cayeron + " de 6");
        }
        [Prueba] static void CachipunConElBartender()
        {
            Sala s = EnHub.Sala(1, 4); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); Monito m = s.MonitoDe(0); int gano = 0, lavo = 0; bool cerro = false; for (int v = 0; v < 60 && !cerro; v++)
            { m.Curadera = 20f; m.Waja = 0f; m.Sacar("quieto"); List<Evento> l = EnHub.Usar(s, 0, EnHub.Punto("cachipun")); while (EnHub.Hay(l, TipoEvento.Hub, "charla|", 0)) { EnHub.Msg(s, 0, "charla", 2); l = EnHub.Pasar(s, 0.1f, () => EnHub.Quieto(s, 0)); } if (m.Curadera > 45f) gano++; else if (m.Tiene("quieto")) lavo++; cerro |= EnHub.Hay(l, TipoEvento.Hub, "barra"); }
            Ver.Si(gano >= 3 && lavo >= 1 && cerro, "tijera gana seguido (" + gano + " a " + lavo + ") y tres seguidas cierran la barra"); int t = m.Tragos; EnHub.Pasar(s, 4f); EnHub.Usar(s, 0, EnHub.Punto("chela"), 1f); Ver.Si(m.Tragos == t, "cerrada"); EnHub.Pasar(s, 40f); EnHub.Usar(s, 0, EnHub.Punto("chela"), 1f); Ver.Si(m.Tragos == t + 1, "y vuelve a abrir");
        }
        [Prueba] static void PracticaSinPremio()
        {
            Sala s = EnHub.Sala(1); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); Monito m = s.MonitoDe(0); foreach (string t in new[] { "cornetes", "beerpong" })
            { List<Evento> l = EnHub.Usar(s, 0, EnHub.Punto("practica_" + t)); Evento e = l.Find(x => x.Tipo == TipoEvento.Mini); Ver.Si(e.Txt != null && e.Txt.StartsWith(t + "|") && e.Para == 0 && m.Mini == t, "abre " + t); EnHub.Msg(s, 0, "mini", 90, 1f, t); Ver.Si(m.Mini == "" && s.Eventos.Exists(x => x.Tipo == TipoEvento.MiniFin && x.N == 1f) && m.Plata == 0, "cierra sin premio"); s.Avanzar(); }
            List<Evento> r = EnHub.Usar(s, 0, EnHub.Punto("practica_reja")); Evento q = r.Find(x => x.Tipo == TipoEvento.Mini); Ver.Si(q.Txt == "reja" && (q.B & 7) == 3 && q.N < 0.5f, "reja con tres rondas"); EnHub.Msg(s, 0, "mini", 1, 0.5f, "reja"); EnHub.Msg(s, 0, "mini", 2, 0.5f, "reja"); Ver.Si(m.Mini == "reja", "va en dos"); EnHub.Msg(s, 0, "mini", 3, 1f, "reja"); Ver.Si(m.Mini == "", "a la tercera abre");
            EnHub.Usar(s, 0, EnHub.Punto("practica_cornetes")); EnHub.Msg(s, 0, "mini", 0, -1f, "cornetes"); Ver.Si(m.Mini == "", "se puede soltar");
        }
        [Prueba] static void DoceHuevos()
        {
            Sala s = EnHub.Sala(1); EnHub.Msg(s, 0, "perfil", 1, 23f); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); ModuloHub h = s.Mod<ModuloHub>(); Ver.Si(h.HuevosDe(0) == 1, "trae los de su perfil"); int n = 1;
            for (int i = 1; i < MedidasHub.Huevos.Length; i++)
            {
                HuevoHub x = MedidasHub.Huevos[i]; List<Evento> l; if (x.Como == "barra") { EnHub.Poner(s, s.MonitoDe(0), new V3(-11.25f, 1.1f, 1.5f)); EnHub.Msg(s, 0, "baile", 0); l = new List<Evento>(s.Eventos); } else { V2 c = RutaHub.Cercano(x.Pos.XZ); l = EnHub.Usar(s, 0, c.Con(RutaHub.Piso(c))); }
                bool dio = EnHub.Hay(l, TipoEvento.Hub, "huevo|" + x.Id, 0); if (x.Id == "corona") Ver.Si(!dio, "la corona espera a los 24"); else { n++; Ver.Si(dio && l.Find(e => e.Tipo == TipoEvento.Hub && e.Txt.StartsWith("huevo|")).A == n, "encuentra " + x.Id); }
            }
            EnHub.Msg(s, 0, "perfil", h.HuevosDe(0), 24f); List<Evento> f = EnHub.Usar(s, 0, new V3(0, 0, 0.6f)); Ver.Si(EnHub.Hay(f, TipoEvento.Hub, "huevo|corona", 0) && h.HuevosDe(0) == 4095, "con los 24 amigos sale el último");
        }
        [Prueba] static void SeSubeALaBarraABailar()
        {
            Sala s = EnHub.Sala(1); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1.5f); Monito m = s.MonitoDe(0); m.Curadera = 14f; EnHub.Poner(s, m, new V3(-9.4f, 0, 3.6f)); int k = 0; bool arriba = false; EnHub.Pasar(s, 1.5f, () => { V3 l = EnHub.Local(s, m); arriba |= MedidasHub.SobreBarra(l) && m.Mov.EnSuelo; s.Entrada(0, new Entrada { Mover = new V2(arriba ? 0f : -1f, 0), Rumbo = -1.57f, Botones = !arriba && k++ > 3 ? Boton.Saltar : Boton.Nada }); });
            Ver.Si(arriba, "se sube de un salto: " + EnHub.Local(s, m)); EnHub.Pasar(s, 0.5f, () => EnHub.Quieto(s, 0)); EnHub.Msg(s, 0, "baile", 1); Ver.Si(EnHub.Hay(s.Eventos, TipoEvento.Hub, "huevo|barra", 0), "y baila arriba");
        }
        [Prueba] static void ElVipLoManejaElAnfitrion()
        {
            Sala s = EnHub.Sala(2); EnHub.Msg(s, 1, "opcion", 0, 2f, "bravura"); Ver.Si(s.Run.Opcion("bravura", 1f) == 1f, "el invitado no"); EnHub.Msg(s, 0, "opcion", 0, 9f, "bravura"); EnHub.Msg(s, 0, "opcion", 0, 0f, "amigos"); EnHub.Msg(s, 0, "opcion", 0, 1f, "cualquiera"); Ver.Si(s.Run.Opcion("bravura", 1f) == 2f && s.Run.Opciones.Count == 2, "valores válidos"); EnHub.Salir(s); Ver.Si(s.Monitos.Count == 2, "sin amigos de la máquina: " + s.Monitos.Count);
        }
        [Prueba] static void LaPistaSePrendeYSeSientan()
        {
            Sala s = EnHub.Sala(3); for (int i = 0; i < 3; i++) { EnHub.Msg(s, i, "caer"); } EnHub.Pasar(s, 1.5f); for (int i = 0; i < 3; i++) { EnHub.Poner(s, s.MonitoDe(i), new V3(-2 + i * 1.5f, 0, 0)); EnHub.Msg(s, i, "baile", i); } List<Evento> l = EnHub.Pasar(s, 7f, () => { for (int i = 0; i < 3; i++) EnHub.Quieto(s, i); }); Ver.Si(EnHub.Hay(l, TipoEvento.Hub, "pista") && s.Mod<ModuloHub>().PistaPrendida, "se prende");
            for (int i = 0; i < 3; i++) { int k = i; EnHub.Pasar(s, 0.5f, () => s.Entrada(k, Armar.Ent(new V2(0, -1)))); } EnHub.Pasar(s, 6f, () => { for (int i = 0; i < 3; i++) EnHub.Quieto(s, i); }); Ver.Si(!s.Mod<ModuloHub>().PistaPrendida, "se apaga");
            int c = s.Mod<ModuloHub>().Cancion; EnHub.Usar(s, 0, EnHub.Punto("dj")); Ver.Si(s.Mod<ModuloHub>().Cancion != c, "cambia la música"); V3 a = MedidasHub.Asientos[0]; EnHub.Usar(s, 0, new V3(a.X, MedidasHub.VipAlto, a.Z + 0.75f)); Monito m = s.MonitoDe(0); Ver.Si(m.Mov.Estado == Estado.Sentado, "se sienta: " + m.Mov.Estado); EnHub.Pasar(s, 1f, () => EnHub.Quieto(s, 0)); EnHub.Pasar(s, 0.5f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(m.Mov.Estado == Estado.DePie, "y se para");
        }
        [Prueba] static void LosBotsHacenLaPrevia()
        {
            Sala s = EnHub.Sala(1); for (int i = 0; i < 4; i++) s.Entrar("B" + i, true); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1f); Ver.Si(s.Monitos.Count == 5, "caen los de la máquina"); int bailes = 0; float t0 = 0f; foreach (Monito m in s.Monitos) t0 += m.Tragos; HashSet<int> movidos = new HashSet<int>(); Dictionary<int, V3> p = new Dictionary<int, V3>(); foreach (Monito m in s.Monitos) p[m.Id] = m.Mov.Pos;
            List<Evento> l = EnHub.Pasar(s, 90f, () => { EnHub.Quieto(s, 0); foreach (Monito m in s.Monitos) { if (V3.Dist(m.Mov.Pos, p[m.Id]) > 4f) movidos.Add(m.Id); Ver.Si(MedidasHub.Adentro(MundoConHub.Medio(s.Mundo), m.Mov.Pos), "nadie se sale"); } }); foreach (Evento e in l) if (e.Tipo == TipoEvento.Baile) bailes++; float t1 = 0f; foreach (Monito m in s.Monitos) t1 += m.Tragos; Ver.Si(movidos.Count >= 4 && bailes >= 3 && t1 > t0, "pasean " + movidos.Count + ", bailan " + bailes + ", toman " + t1);
            EnHub.Msg(s, 0, "listo", 1); EnHub.Pasar(s, 4f); Ver.Si(s.Fase == Fase.Intro, "los de la máquina siempre están listos");
        }
        [Prueba] static void SeVaYEntraOtro()
        {
            Sala s = EnHub.Sala(2); EnHub.Msg(s, 1, "caer"); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1f); s.Salir(1); s.Avanzar(); Ver.Si(s.Monitos.Count == 1, "el cuerpo se va con él"); int k = s.Entrar("Nuevo"); Ver.Si(k == 1, "mismo asiento"); s.Avanzar(); Ver.Si(!s.Mod<ModuloHub>().Cayo(1) && s.MonitoDe(1) == null, "parte de la pantalla de elegir");
            EnHub.Msg(s, 1, "caer"); EnHub.Salir(s); int t = s.Entrar("Tarde"); Ver.Si(t == 2 && s.MonitoDe(2) != null && !s.MonitoDe(2).Fantasma, "el que llega tarde toma a un amigo de la máquina"); foreach (Monito m in s.Monitos.ToArray()) if (m.Jugador < 0) s.Matar(m, null, "x"); int u = s.Entrar("Muy tarde"); Ver.Si(s.MonitoDe(u) != null && s.MonitoDe(u).Fantasma, "si no quedan, mira de fantasma"); for (int i = 0; i < 3; i++) s.Matar(s.MonitoDe(i), null, "x"); s.Avanzar(); Ver.Si(s.Fase == Fase.Final, "el fantasma tardón no alarga la noche");
        }
        /// <summary>Un módulo cualquiera no se entera de lo que pasa en la disco.</summary>
        sealed class Chismoso : Modulo
        {
            public readonly List<string> Oyo = new List<string>(); protected override void AlConectar() { S.AlMensaje += (k, m) => { if (S.Fase == Fase.Lobby) Oyo.Add("m:" + m.Tipo); }; S.AlAviso += (c, q, t) => { if (S.Fase == Fase.Lobby) Oyo.Add("a:" + c); }; S.AlGolpear += (a, b) => { if (S.Fase == Fase.Lobby) Oyo.Add("golpe"); }; }
            public override void Tick(float dt) { if (S.Fase == Fase.Lobby) Oyo.Add("tick"); } public override float AlDanar(Cuerpo v, Entidad q, float d, string c) { if (S.Fase == Fase.Lobby) Oyo.Add("dano"); return d; }
        }
        [Prueba] static void LosDemasModulosNoSeEnteran()
        {
            Chismoso c = new Chismoso(); Sala s = EnHub.Sala(2, 5, c); EnHub.Msg(s, 0, "caer"); EnHub.Msg(s, 1, "caer"); EnHub.Pasar(s, 1.5f); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); EnHub.Usar(s, 0, EnHub.Punto("piscola"), 1f); foreach (string t in new[] { "baile", "frase", "mini", "tienda", "uber", "guardar", "like", "punto", "votar" }) EnHub.Msg(s, 0, t); EnHub.Poner(s, a, new V3(0, 0, -2)); EnHub.Poner(s, b, new V3(0, 0, -0.8f)); int k = 0;
            EnHub.Pasar(s, 0.4f, () => s.Entrada(0, new Entrada { Rumbo = 0f, Botones = k++ == 3 ? Boton.Golpe : Boton.Nada })); s.IrseDeWaja(a); Ver.Si(c.Oyo.Count == 0, "no les llega nada: " + string.Join(",", c.Oyo)); EnHub.Msg(s, 0, "chat", 0, 0f, "hola"); EnHub.Msg(s, 0, "listo", 1); Ver.Si(c.Oyo.Count == 2, "salvo los mensajes de menú");
        }
        /// <summary>La disco con todas las reglas que haya unidas y el pueblo de verdad: lobby, noche, final y lobby de nuevo, dos veces.</summary>
        [Prueba] static void ConTodoLoDemas()
        {
            Sala s = SimuladorBalance.Nueva(new MundoConHub(SimuladorBalance.Mundo()), 9); if (s.Mod<ModuloHub>() == null) s.Con(new ModuloHub()); for (int i = 0; i < 3; i++) s.Entrar("J" + i); s.Entrar("Bot", true); Azar az = new Azar(4); string[] tipos = { "baile", "frase", "chat", "mini", "charla", "tienda", "uber", "guardar", "like", "casino" };
            for (int v = 0; v < 2; v++)
            {
                for (int i = 0; i < 3; i++) EnHub.Msg(s, i, "caer"); EnHub.Pasar(s, 25f, () => { for (int i = 0; i < 3; i++) { s.Entrada(i, new Entrada { Seq = (ushort)s.Tick, Mover = Mate.Dir(s.Tick / 40 * 1.7f + i * 2f), Rumbo = i, Botones = (az.Prob(0.3f) ? Boton.Usar : 0) | (az.Prob(0.05f) ? Boton.Golpe | Boton.Poder | Boton.Item | Boton.Botar : 0) | (i == 0 ? Boton.Correr : 0) }); if (az.Prob(0.02f)) EnHub.Msg(s, i, az.Uno(tipos), az.Entre(0, 3), 1f, "reja"); } if (s.Fase == Fase.Lobby) foreach (Asiento a in s.Asientos) if (a != null) a.Listo = a.EsBot; });
                Ver.Si(s.Fase == Fase.Lobby && s.Monitos.Count == 4, "siguen los cuatro en la disco: " + s.Fase + " " + s.Monitos.Count); foreach (Monito m in s.Monitos) Ver.Si(m.EnPie && m.TieneCelular && m.TieneBilletera && m.ConLlaves && MedidasHub.Adentro(MundoConHub.Medio(s.Mundo), m.Mov.Pos), m.Ficha.Id + " entero y adentro");
                EnHub.Msg(s, 0, "empezar", 31 + v); while (s.Fase == Fase.Intro) s.Avanzar(); EnHub.Pasar(s, 20f, () => { for (int i = 0; i < 3; i++) s.Entrada(i, new Entrada { Seq = (ushort)s.Tick, Mover = Mate.Dir(i), Rumbo = i }); }); Ver.Si(s.Fase == Fase.Run && s.Monitos.Count >= 4, "la noche corre");
                for (int i = 0; i < 3; i++) { Monito m = s.MonitoDe(i); if (m != null && !m.Fantasma) s.Llegar(m, i == 0 ? "casa:" + m.Ficha.Id : i == 1 ? "after" : "vieja"); } List<Evento> l = EnHub.Pasar(s, 6f); Ver.Si(s.Fase == Fase.Final, "se acaba"); for (int i = 0; i < 3; i++) { int k = i; Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Final && e.Para == k && e.N == 1f), "final de " + i); } Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Final && e.Para == -1), "la noche del grupo"); EnHub.Msg(s, 0, "lobby"); Ver.Si(s.Fase == Fase.Lobby && s.Monitos.Count == 0, "y de vuelta");
            }
        }
        [Prueba] static void SinMundoConHubSigueSirviendo() { Sala s = new Sala(new MundoPlano(), EnHub.Fichas(), 3).Con(new ModuloHub()).Con(new ModuloFinales()); s.Entrar("a"); EnHub.Msg(s, 0, "caer"); EnHub.Pasar(s, 1f); Ver.Si(s.Monitos.Count == 0, "sin interior no hay cuerpos"); EnHub.Msg(s, 0, "empezar", 7); Ver.Si(s.Fase == Fase.Intro, "y se puede partir igual"); }
        [Prueba] static void LaDiscoEsLiviana() { Sala s = EnHub.Sala(8); for (int i = 0; i < 8; i++) EnHub.Msg(s, i, "caer"); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); for (int t = 0; t < 1800; t++) { for (int i = 0; i < 8; i++) s.Entrada(i, Armar.Ent(Mate.Dir(t * 0.02f + i), Boton.Correr)); s.Avanzar(); } Ver.Si(w.ElapsedMilliseconds < 1500, "un minuto con 8 en " + w.ElapsedMilliseconds + " ms"); }
    }
}
