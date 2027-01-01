using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Cada final de la tabla se consigue, y cada recuerdo hace lo suyo.</summary>
    static class PruebaFinales
    {
        /// <summary>Una noche ya en la calle, con estos amigos y sin nadie más.</summary>
        static Sala Noche(string[] fichas, string[] recuerdos = null, int semilla = 5, string perfil = null)
        {
            Sala s = EnHub.Sala(fichas.Length, semilla); s.Run.Opciones["amigos"] = 0f; for (int i = 0; i < fichas.Length; i++) { s.Asientos[i].Ficha = fichas[i]; if (perfil != null) EnHub.Msg(s, i, "perfil", 0, 0f, perfil); if (recuerdos != null) { EnHub.Msg(s, i, "recuerdo", 0, 0f, recuerdos[i]); Ver.Si(s.Asientos[i].Recuerdo == recuerdos[i], "lo equipa"); } }
            EnHub.Msg(s, 0, "empezar", semilla); while (s.Fase == Fase.Intro) s.Avanzar(); s.Avanzar(); foreach (Monito m in s.Monitos) m.Curadera = 20f; return s;
        }
        static Monito Uno(string ficha, string recuerdo, out Sala s) { s = Noche(new[] { ficha }, new[] { recuerdo }); return s.MonitoDe(0); }
        /// <summary>Los finales definitivos de un asiento, en orden.</summary>
        static List<string> Cierre(Sala s, int slot) { List<Evento> l = EnHub.Pasar(s, 0.1f); Ver.Si(s.Fase == Fase.Final, "se acabó la noche: " + s.Fase); List<string> r = new List<string>(); foreach (Evento e in l) if (e.Tipo == TipoEvento.Final && e.Para == slot && e.N == 1f) r.Add(e.Txt.Split('|')[0]); return r; }
        static void Es(string ficha, Action<Sala, Monito> como, string final, string donde, int puntos)
        {
            Sala s = Noche(new[] { ficha }); Monito m = s.MonitoDe(0); como(s, m); Evento e = s.Eventos.FindLast(x => x.Tipo == TipoEvento.Final && x.Para == 0); FichaFinal f = Finales.Buscar(final);
            Ver.Si(m.Llego && m.Final == final, "esperaba " + final + ", salió " + m.Final + " (" + m.Donde + ")"); Ver.Si(m.Donde == donde, final + ": queda en " + donde + ", salió " + m.Donde); Ver.Si(e.Txt == final + "|" + f.Titulo + "|" + f.Recuerdo + "|" + puntos && e.N == 0f && e.A == m.Id, "aviso al tiro: " + e.Txt);
            List<string> l = Cierre(s, 0); Ver.Si(l.Count > 0 && l[l.Count - 1] == final, "y definitivo al final: " + string.Join(",", l)); Ver.Si(s.Mod<ModuloFinales>().Ultima.Puntos == puntos, "puntos " + s.Mod<ModuloFinales>().Ultima.Puntos);
        }
        static void Dormir(Sala s, Monito m, V2 p) { s.Mandar(m, p); s.Terminar(m, ""); }

        [Prueba] static void TablasCompletas()
        {
            Ver.Si(Finales.Todos.Length == 29 && Recuerdos.Todos.Length == 29, "29 y 29: " + Finales.Todos.Length + " y " + Recuerdos.Todos.Length); HashSet<string> r = new HashSet<string>(); foreach (FichaFinal f in Finales.Todos) { Ver.Si(f.Titulo != "" && f.Pista != "" && Recuerdos.Buscar(f.Recuerdo) != null && r.Add(f.Recuerdo), "final " + f.Id); Ver.Si(Recuerdos.Buscar(f.Recuerdo).Final == f.Id, "de vuelta " + f.Id); }
            Ver.Si(ModuloFinales.Validar("cono+sifilis") == "cono+sifilis" && ModuloFinales.Validar("") == "" && ModuloFinales.Validar("bazuca") == null && ModuloFinales.Validar("cono+corona") == null && ModuloFinales.Validar("sifilis+sifilis") == "sifilis", "valida lo que llega");
        }
        [Prueba] static void FinalesDeCasa()
        {
            Es("ian", (s, m) => s.Llegar(m, "casa:ian"), "mi_casa", "casa:ian", 2); Es("maluk", (s, m) => s.Llegar(m, "casa:maluk"), "mi_casa_lejos", "casa:maluk", 3); Es("ian", (s, m) => s.Llegar(m, "casa:abdo"), "casabdo", "casa:abdo", 2); Es("abdo", (s, m) => s.Llegar(m, "casa:abdo"), "mi_casa", "casa:abdo", 2);
            Es("ian", (s, m) => s.Llegar(m, "casa:lillo"), "playa_de_aro", "casa:lillo", 3); Es("lillo", (s, m) => s.Llegar(m, "casa:lillo"), "mi_casa_lejos", "casa:lillo", 3); Es("ian", (s, m) => s.Llegar(m, "casa:tala"), "mayonesa", "casa:tala", 3); Es("ian", (s, m) => s.Llegar(m, "casa:pepo"), "donde_pepo", "casa:pepo", 2);
            Es("ian", (s, m) => s.Llegar(m, "casa:pablo"), "donde_un_amigo", "casa:pablo", 2); Es("jadre", (s, m) => s.Llegar(m, "casa:maluk"), "donde_un_amigo", "casa:maluk", 3);
        }
        [Prueba] static void FinalesDeAfuera()
        {
            Es("ian", (s, m) => s.Llegar(m, "mina"), "donde_una_mina", "mina", 2); Es("ian", (s, m) => s.Llegar(m, "after"), "after", "after", 1); Es("ian", (s, m) => s.Llegar(m, "vieja"), "vieja", "vieja", 0); Es("ian", (s, m) => s.Preso(m), "preso", "preso", 0);
            Es("ian", (s, m) => s.Matar(m, null, "le dijo eso a uno del COBS"), "noqueado", "noqueado", 0); Es("ian", (s, m) => s.Matar(m, null, "se lo llevó el Mapocho"), "mapocho", "mapocho", 0);
            Es("ian", (s, m) => Dormir(s, m, new V2(62, 29)), "copec", "lugar:copec_pronto", 0); Es("ian", (s, m) => Dormir(s, m, new V2(-80, -49)), "mcdo", "lugar:mcdonalds", 0); Es("ian", (s, m) => Dormir(s, m, new V2(20, 61)), "banca", "banca", 0); Es("ian", (s, m) => Dormir(s, m, new V2(120, 120)), "calle", "calle", 0); Es("ian", (s, m) => Dormir(s, m, new V2(90, -43)), "calle", "lugar:zoco", 0);
            Es("ian", (s, m) => { m.Donde = ""; s.Terminar(m, "banca"); }, "banca", "banca", 0); Es("ian", (s, m) => { s.Run.Hora = 7.2f; Dormir(s, m, new V2(120, 120)); }, "cana_mortal", "calle", 0); Es("ian", (s, m) => { s.Run.Hora = 7.2f; s.Llegar(m, "casa:ian"); }, "mi_casa", "casa:ian", 2);
        }
        [Prueba] static void DormirseDeVerdadEnLaCalle() { Sala s = Noche(new[] { "ian" }); Monito m = s.MonitoDe(0); s.Mandar(m, new V2(60, 30)); m.Sueno = 99.9f; EnHub.Pasar(s, Reglas.TiempoDespertar + 2f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Final == "copec" && s.Fase == Fase.Final, "se le pasó la mano al lado de la Copec: " + m.Final); }
        [Prueba] static void FinalesEspeciales()
        {
            Sala s = Noche(new[] { "ian" }); Monito m = s.MonitoDe(0); m.Wajas = 3; m.Botadas = 2; s.Llegar(m, "casa:ian"); List<string> l = Cierre(s, 0); Ver.Si(l.Contains("una_chela") && !l.Contains("intocable") && l[l.Count - 1] == "mi_casa", "1 chela 1 km: " + string.Join(",", l));
            s = Noche(new[] { "ian" }); s.Llegar(s.MonitoDe(0), "casa:ian"); l = Cierre(s, 0); Ver.Si(l.Contains("intocable") && !l.Contains("una_chela") && !l.Contains("todos_juntos"), "ni un rasguño: " + string.Join(",", l));
            s = Noche(new[] { "ian" }); m = s.MonitoDe(0); for (int i = 0; i < 8; i++) s.Parada(m, "l" + i); s.Llegar(m, "casa:ian"); Ver.Si(Cierre(s, 0).Contains("tour"), "tour completo"); s = Noche(new[] { "ian" }); m = s.MonitoDe(0); for (int i = 0; i < 8; i++) s.Parada(m, "l" + i); s.Matar(m, null, "x"); Ver.Si(!Cierre(s, 0).Contains("tour"), "tour pide final bueno");
            s = Noche(new[] { "ian" }); m = s.MonitoDe(0); for (int i = 0; i < 3; i++) { s.Mandar(m, new V2(0, 60 + i * 20)); Npc n = s.CrearNpc("el_monje", new V2(0, 61.2f + i * 20)); for (int v = 0; v < 2; v++) { int k = 0; EnHub.Pasar(s, 1.2f, () => s.Entrada(0, new Entrada { Rumbo = 0f, Botones = k++ == 2 ? Boton.Golpe : Boton.Nada })); n.Poner(m.Mov.Pos + new V3(0, 0, 1.2f)); } } s.Matar(m, null, "x"); l = Cierre(s, 0); Ver.Si(l.Contains("monje") && l[l.Count - 1] == "noqueado", "tres monjes distintos: " + string.Join(",", l));
            s = Noche(new[] { "ian" }); m = s.MonitoDe(0); Npc h = s.CrearNpc("hartmann", new V2(0, 60)); s.Danar(h, m, 9999f, "x"); s.Llegar(m, "casa:ian"); Ver.Si(Cierre(s, 0).Contains("jefa"), "la jefa se fue llorando");
        }
        [Prueba] static void Los24()
        {
            List<string> f = new List<string>(); foreach (FichaJugable j in EnHub.Fichas().Jugables) if (j.Id != "ian") f.Add(j.Id); Sala s = Noche(new[] { "ian" }, null, 5, string.Join(",", f)); s.Llegar(s.MonitoDe(0), "casa:ian"); Ver.Si(Cierre(s, 0).Contains("completo"), "con Ian cierra los 24"); f.RemoveAt(3); s = Noche(new[] { "ian" }, null, 5, string.Join(",", f)); s.Llegar(s.MonitoDe(0), "casa:ian"); Ver.Si(!Cierre(s, 0).Contains("completo"), "faltando uno no");
        }
        [Prueba] static void TodosJuntosYEstrellas()
        {
            Sala s = Noche(new[] { "ian", "jadre", "pablo", "kevin" }); ModuloFinales mf = s.Mod<ModuloFinales>(); s.Aviso("plan", null, "casa:abdo"); for (int i = 0; i < 4; i++) s.Llegar(s.MonitoDe(i), i % 2 == 0 ? "casa:abdo" : "casa:casa_abdo"); List<Evento> l = EnHub.Pasar(s, 0.1f); for (int i = 0; i < 4; i++) { int k = i; Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Final && e.Para == k && e.N == 1f && e.Txt.StartsWith("todos_juntos|")), "todos juntos " + i); }
            Ver.Si(mf.Ultima.Puntos == 4 * 2 + 2 && mf.Ultima.Personas == 4 && mf.Ultima.Estrellas == 3, "8 puntos, más juntos y más plan: " + mf.Ultima.Puntos + " " + mf.Ultima.Estrellas); Evento g = l.Find(e => e.Tipo == TipoEvento.Final && e.Para == -1); Ver.Si(g.Txt == "noche|Todos en cama||3" && g.A == 10 && g.B == 4, "aviso del grupo: " + g.Txt);
            s = Noche(new[] { "ian", "jadre" }); s.Llegar(s.MonitoDe(0), "casa:ian"); s.Matar(s.MonitoDe(1), null, "x"); EnHub.Pasar(s, 0.1f); Ver.Si(s.Mod<ModuloFinales>().Ultima.Puntos == 2 && s.Mod<ModuloFinales>().Ultima.Estrellas == 1, "uno bien y uno mal: una estrella"); s = Noche(new[] { "ian", "jadre" }); for (int i = 0; i < 2; i++) { for (int k = 0; k < 3; k++) s.Parada(s.MonitoDe(i), "p" + i + k); s.Aviso("noche_historica", s.MonitoDe(i)); } for (int i = 0; i < 2; i++) s.Llegar(s.MonitoDe(i), "casa:pablo"); EnHub.Pasar(s, 0.1f); Ver.Si(s.Mod<ModuloFinales>().Ultima.Puntos == 7, "dos en la misma casa que son todos, con seis paradas y noche histórica: " + s.Mod<ModuloFinales>().Ultima.Puntos);
            Ver.Si(Finales.Estrellas(0.99f) == 0 && Finales.Estrellas(1f) == 1 && Finales.Estrellas(1.7f) == 2 && Finales.Estrellas(2.3f) == 3, "cortes de estrellas");
        }
        [Prueba] static void SiLoLlevanCambiaSuFinal()
        {
            Sala s = Noche(new[] { "ian", "pablo" }); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); s.Matar(a, null, "x"); Ver.Si(a.Final == "noqueado" && s.Eventos.Exists(e => e.Tipo == TipoEvento.Final && e.Para == 0 && e.Txt.StartsWith("noqueado|") && e.N == 0f), "noqueado por ahora"); s.Cargar(b, a); s.Llegar(b, "casa:pablo");
            Ver.Si(a.Final == "donde_un_amigo" && s.Eventos.Exists(e => e.Tipo == TipoEvento.Final && e.Para == 0 && e.Txt.StartsWith("donde_un_amigo|")), "le salvaron la noche: " + a.Final); List<string> l = Cierre(s, 0); Ver.Si(l[l.Count - 1] == "donde_un_amigo" && !l.Contains("noqueado"), "y ese es el que cuenta");
        }
        [Prueba] static void ElWajeadoAmaneceConUno() { int n = 0; for (int i = 1; i <= 60; i++) { Sala s = Noche(new[] { "ian", "pablo" }, null, i); Dormir(s, s.MonitoDe(0), new V2(120, 120)); if (s.Npcs.Exists(x => x.Ficha.Id == "el_wajeado")) n++; } Ver.Si(n >= 1 && n <= 15, "una de cada diez noches: " + n + " de 60"); }

        // ---------- recuerdos ----------
        static readonly V2 Lado = new V2(0, 60);
        static Npc Enemiga(Sala s, Monito m, float a = 3f, string id = "vieja_en_bata") { Npc n = s.CrearNpc(id, m.Mov.Pos.XZ + Mate.Dir(m.Rumbo) * a); n.Mente = "prueba"; n.Objetivo = m.Id; return n; }
        static int Usos(Sala s, List<Evento> l) { Evento e = l.FindLast(x => x.Tipo == TipoEvento.Hub && x.Txt.StartsWith("recuerdo|")); return (int)e.N; }
        static List<Evento> Apretar(Sala s) { EnHub.Msg(s, 0, "recuerdo"); return new List<Evento>(s.Eventos); }

        [Prueba] static void Crocs_Toalla_Alitas()
        {
            Sala s; Monito m = Uno("ian", "crocs", out s); Ver.Si(m.Tiene("no_resbala"), "no resbala"); m.Poner("resbala", 5f); s.Avanzar(); Ver.Si(!s.Param(m).Resbala, "ni en aceite"); m = Uno("ian", "toalla", out s); Ver.Si(m.Tiene("seco"), "seca"); s.Danar(m, null, 22f, "se lo llevó el Mapocho"); m.Poner("lento", 12f, 0.8f); s.Avanzar(); Ver.Si(m.Vida >= m.VidaMax && !m.Tiene("lento"), "el río no moja"); s.Run.Mods = Modificador.Lluvia; m.Poner("resbala", 5f); s.Avanzar(); Ver.Si(!s.Param(m).Resbala, "la lluvia tampoco");
            m = Uno("ian", "alitas", out s); s.Danar(m, null, 22f, "se lo llevó el Mapocho"); Ver.Si(m.Vida >= m.VidaMax, "alitas"); s.Danar(m, null, 22f, "otra cosa"); Ver.Si(m.Vida < m.VidaMax, "solo el río");
        }
        [Prueba] static void CincoEstrellas_Llave_Tarjeta_Donuts()
        {
            Sala s; Monito m = Uno("maluk", "cinco_estrellas", out s); Ver.Si(!s.Gratis(m, "reja") && s.Gratis(m, "uber") && m.Tiene("uber_seguro") && !s.Gratis(m, "uber"), "un uber gratis, una vez"); m = Uno("ian", "llave_repuesto", out s); Ver.Si(s.Gratis(m, "reja") && s.Gratis(m, "reja") && !s.Gratis(m, "uber"), "la reja, siempre");
            m = Uno("ian", "tarjeta", out s); Ver.Si(s.Gratis(m, "tienda:mcdonalds") && !s.Gratis(m, "tienda:mcdonalds") && s.Gratis(m, "tienda:copec_pronto"), "uno por tienda"); m = Uno("ian", "donuts", out s); s.Preso(m); Ver.Si(!m.Llego && m.EnPie, "la primera lo dejan ir"); s.Preso(m); Ver.Si(m.Llego && m.Final == "preso", "la segunda no");
        }
        [Prueba] static void Almohada_Lentes()
        {
            float[] sube = new float[4]; string[] r = { "", "almohada", "", "lentes" }; for (int i = 0; i < 4; i++) { Sala s; Monito m = Uno("ian", r[i], out s); m.Sueno = 0f; if (i >= 2) s.Run.Hora = 7.1f; EnHub.Pasar(s, i < 2 ? 160f : 20f, () => { m.Quieto = 0f; m.Curadera = 20f; s.Entrada(0, new Entrada()); }); sube[i] = m.Sueno; }
            Ver.Si(sube[0] > 34f && sube[0] - sube[1] > 29f, "treinta menos de sueño: " + sube[0] + " y " + sube[1]); Ver.Si(sube[2] > 15f && Math.Abs(sube[3] / sube[2] - 0.25f) < 0.05f, "el sol no molesta: " + sube[2] + " y " + sube[3]);
        }
        [Prueba] static void Pano_Mayonesa()
        {
            Sala s; Monito m = Uno("ian", "pano_lillo", out s); m.Curadera = 70f; s.CrearObjeto(TipoObjeto.Vomito, m.Pos + new V3(2, 0, 0)); s.CrearObjeto(TipoObjeto.Aceite, m.Pos + new V3(0, 0, 40)); Apretar(s); s.Avanzar(); Ver.Si(m.Curadera <= Reglas.CuraderaPiso + 0.1f && !s.Objetos.Exists(o => o.Tipo == TipoObjeto.Vomito) && s.Objetos.Exists(o => o.Tipo == TipoObjeto.Aceite), "limpia lo que está cerca"); m.Curadera = 70f; Apretar(s); Ver.Si(m.Curadera == 70f, "una vez");
            m = Uno("ian", "mayonesa", out s); s.Danar(m, null, 50f, "x"); float v = m.Vida; List<Evento> l = Apretar(s); Ver.Cerca(m.Vida, v + 20f, 0.1f, "se la come"); Ver.Si(Usos(s, l) == 2, "quedan dos"); Npc n = Enemiga(s, m, 5f, "hartmann"); m.Ent.Rumbo = m.Rumbo; l = Apretar(s); Ver.Si(n.Mov.Estado == Estado.Flop && Usos(s, l) == 1 && s.Objetos.Exists(o => o.Item == "mayonesa"), "la tira y resbala la jefa");
        }
        [Prueba] static void Torta_Parlante_Juguete()
        {
            Sala s; Monito m = Uno("ian", "torta_vasca", out s); List<Evento> l = Apretar(s); Ver.Si(!l.Exists(e => e.Tipo == TipoEvento.Hub), "sin enemiga no se gasta"); Npc n = Enemiga(s, m); Apretar(s); Ver.Si(n.Tiene("encantada") && n.Fuerza("encantada", 0f) == 1f && n.Objetivo == 0, "encantada"); EnHub.Pasar(s, 8.2f); Ver.Si(!n.Tiene("encantada"), "ocho segundos");
            m = Uno("ian", "parlante", out s); n = Enemiga(s, m); Apretar(s); Ver.Si(n.Tiene("bailando") && n.Tiene("quieto"), "a bailar"); m = Uno("ian", "juguete", out s); n = Enemiga(s, m, 6f); Npc o = Enemiga(s, m, 8f); o.Objetivo = 0; Apretar(s); Ver.Si(n.Objetivo == 0 && n.Tiene("encantada") && !o.Tiene("encantada"), "distrae al que lo sigue");
        }
        [Prueba] static void Cepillo_Sifilis()
        {
            Sala s; Monito m = Uno("ian", "cepillo", out s); m.Peste = "ladillas"; m.PesteT = 90f; s.Avanzar(); Ver.Si(m.Peste == "", "la primera no pega"); m.Peste = "gonorrea"; s.Avanzar(); Ver.Si(m.Peste == "gonorrea", "la segunda sí"); m = Uno("ian", "cono+sifilis", out s); Ver.Si(m.Peste == "sifilis" && s.Asientos[0].Recuerdo == "cono+sifilis", "se arrastra de anoche junto con el recuerdo"); EnHub.Pasar(s, 1f); m.Peste = ""; List<Evento> l = EnHub.Pasar(s, 0.2f); Ver.Si(EnHub.Hay(l, TipoEvento.Hub, "curado|sifilis", 0) && m.Peste == "", "al curarse se entera el perfil"); m = Uno("ian", "sifilis", out s); Ver.Si(m.Peste == "sifilis", "sola también");
        }
        [Prueba] static void Completo_Llavero_Banquita()
        {
            Sala s; Monito m = Uno("ian", "completo_frio", out s); Ver.Si(m.TieneItem("completo") && m.TieneCelular && m.TieneBilletera && m.ConLlaves, "parte con completo y sus cosas"); m = Uno("ian", "llavero", out s); Ver.Si(m.Plata == 2, "dos lucas"); m = Uno("ian", "banquita", out s); m.Curadera = 50f; m.Mov.Pila = 10f; m.Vida = 50f; m.Sueno = 40f; Apretar(s); Ver.Si(m.Mov.Estado == Estado.Sentado, "se sienta"); EnHub.Pasar(s, 5f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Mov.Pila > 95f && m.Vida > 60f && m.Sueno < 40f, "descansa"); EnHub.Pasar(s, 0.3f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(m.Mov.Estado == Estado.DePie, "y sigue");
        }
        [Prueba] static void Cono_Bistec()
        {
            Sala s; Monito m = Uno("ian", "cono", out s); Npc n = Enemiga(s, m); for (int i = 0; i < 2; i++) { s.Danar(m, n, 20f, "x"); s.Flop(m, new V3(0, 2, 5), 1f); Ver.Si(m.Vida >= m.VidaMax && m.EnPie && m.Mov.Estado != Estado.Flop, "aguanta el golpe " + (i + 1)); EnHub.Pasar(s, 0.4f, () => s.Entrada(0, new Entrada())); } s.Danar(m, n, 20f, "x"); Ver.Si(m.Vida < m.VidaMax, "el tercero duele"); m = Uno("ian", "cono", out s); s.Danar(m, null, 20f, "se cayó"); Ver.Si(m.Vida < m.VidaMax, "una caída no es un golpe");
            m = Uno("ian", "bistec", out s); s.Danar(m, null, 500f, "x"); Ver.Si(m.Mov.Estado == Estado.Caido, "cae"); EnHub.Pasar(s, 3f); Ver.Si(m.Mov.Estado == Estado.DePie && m.Vida > 40f, "se para solo"); m.SinDano = 0f; s.Danar(m, null, 500f, "x"); EnHub.Pasar(s, 3f); Ver.Si(m.Mov.Estado == Estado.Caido, "la segunda no");
        }
        [Prueba] static void Bolsa_Zapatillas_Taco_Corona()
        {
            Sala s; Monito m = Uno("ian", "bolsa", out s); for (int v = 0; v < 2; v++) { m.Curadera = 95f; bool boto = false; EnHub.Pasar(s, 12f, () => { m.Curadera = m.Wajas > v ? 20f : 95f; s.Entrada(0, new Entrada()); boto |= m.Mov.Estado == Estado.Flop; }); Ver.Si(m.Wajas == v + 1 && boto == (v == 1), "waja " + (v + 1) + (v == 0 ? " en la bolsa" : " al suelo")); }
            m = Uno("ian", "zapatillas", out s); float r = s.Param(m).Velocidad; s.Flop(m, new V3(0, 1, 0), 1f); EnHub.Pasar(s, 3f, () => s.Entrada(0, new Entrada())); m.Curadera = 20f; Ver.Cerca(r / s.Param(m).Velocidad, 1.06f, 0.012f, "6% hasta que lo botan");
            float[] lejos = new float[2]; for (int i = 0; i < 2; i++) { m = Uno("ian", i == 0 ? "" : "taco", out s); s.Mandar(m, Lado); m.Curadera = 20f; Npc n = Enemiga(s, m, 1.2f); int k = 0; float z = n.Mov.Pos.Z; float rumbo = m.Rumbo; EnHub.Pasar(s, 0.2f, () => { s.Entrada(0, new Entrada { Rumbo = rumbo, Botones = k++ == 2 ? Boton.Golpe : Boton.Nada }); }); lejos[i] = n.Mov.Vel.XZ.Largo; } Ver.Si(lejos[0] > 1f && lejos[1] > lejos[0] * 1.8f, "pega doble: " + lejos[0] + " y " + lejos[1]);
            m = Uno("ian", "corona", out s); Ver.Si(s.Asientos[0].Recuerdo == "corona", "se ve linda"); Apretar(s); Ver.Si(s.Eventos.Exists(e => e.Tipo == TipoEvento.Toast && e.Txt.Contains("funciona solo")), "y nada más");
        }
    }
}
