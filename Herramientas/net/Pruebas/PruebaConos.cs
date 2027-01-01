using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>COLA 3 y 4: los conos naranjos (robarlos, casco, megáfono, trancar la calle, pacos y el final con tres) y Abdo en la clínica.</summary>
    static class PruebaConos
    {
        const int Der = Reglas.ManoDer, Izq = Reglas.ManoIzq;
        static ushort seq;
        /// <summary>Una noche en el pueblo plano, sin amigos de la máquina, con estos módulos. fichas: las de los jugadores, en orden.</summary>
        static Sala Noche(int jugadores, int semilla, IMundo w, string[] fichas, params Modulo[] mods)
        {
            Sala s = new Sala(w ?? new MundoPlano(), EnHub.Fichas(), semilla); foreach (Modulo m in mods) s.Con(m);
            for (int i = 0; i < jugadores; i++) { s.Entrar("J" + i); if (fichas != null && i < fichas.Length) s.Asientos[i].Ficha = fichas[i]; }
            s.Run.Opciones["amigos"] = 0f; s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); s.Termino = () => false;
            foreach (Monito m in s.Monitos) { m.Curadera = 20f; m.Sueno = 0f; m.Bateria = 80f; } return s;
        }
        static Entrada Ent(Boton b, float rumbo, int casilla) { return new Entrada { Seq = seq++, Botones = b, Rumbo = rumbo, Casilla = (byte)casilla }; }
        /// <summary>Mantiene esos botones (o nada) un rato y junta los eventos.</summary>
        static List<Evento> Mantener(Sala s, int slot, float seg, Boton b = Boton.Nada, float rumbo = 0f, int casilla = Der)
        {
            List<Evento> l = new List<Evento>(); int n = (int)Math.Ceiling(seg * Reglas.Hz); for (int i = 0; i < n; i++) { foreach (Monito m in s.Monitos) m.Quieto = 0f; for (int k = 0; k < s.Asientos.Length; k++) if (s.Asientos[k] != null) s.Entrada(k, Ent(k == slot ? b : Boton.Nada, k == slot ? rumbo : 0f, casilla)); s.Avanzar(); l.AddRange(s.Eventos); }
            return l;
        }
        /// <summary>Aprieta un botón un tick y lo suelta.</summary>
        static List<Evento> Apretar(Sala s, int slot, Boton b, float rumbo = 0f, int casilla = Der) { Mantener(s, slot, 0.05f, Boton.Nada, rumbo, casilla); List<Evento> l = Mantener(s, slot, 0.04f, b, rumbo, casilla); l.AddRange(Mantener(s, slot, 0.1f, Boton.Nada, rumbo, casilla)); return l; }
        static bool Dijo(List<Evento> l, string parte) { foreach (Evento e in l) if ((e.Tipo == TipoEvento.Decir || e.Tipo == TipoEvento.Toast) && e.Txt != null && e.Txt.IndexOf(parte, StringComparison.OrdinalIgnoreCase) >= 0) return true; return false; }
        static int ConosParados(Sala s) { int n = 0; foreach (Objeto o in s.Objetos) if (!o.Borrar && o.Tipo == TipoObjeto.Utileria && o.Extra == (byte)Utileria.Cono) n++; return n; }
        static void EnMano(Monito m, int mano, string item) { m.Items[mano] = item; m.Cantidad[mano] = item == null ? 0 : 1; }

        // ---------- los conos ----------
        [Prueba] static void SeRobaConEYOcupaUnaMano()
        {
            ModuloConos c = new ModuloConos(); Sala s = Noche(1, 3, null, null, c, new ModuloItems()); Monito m = s.MonitoDe(0); s.Mandar(m, new V2(0, 120)); string suyo = m.Items[Der]; Objeto o = c.Poner(new V2(0, 121.2f));
            Ver.Si(Mantener(s, 0, 0.2f, Boton.Usar).Count >= 0 && !o.Borrar, "con medio segundo de E todavía no sale"); List<Evento> l = Mantener(s, 0, 0.6f, Boton.Usar);
            Ver.Si(o.Borrar && m.Items[Der] == "cono" && m.Cantidad[Der] == 1, "queda en la mano libre: " + m.Items[Der]); Ver.Si(m.Items[Izq] != null && Cosas.Tipo(m.Items[Izq]) == Cosas.Celular, "el celular sigue en la otra");
            Ver.Si(c.Robados(m) == 1 && ModuloConos.Lleva(m) == 1, "cuenta uno: " + c.Robados(m)); Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Efecto && e.Txt == "conos" && e.Para == 0 && e.N == 1f && e.B == 1), "el contador le llega al HUD");
            Ver.Si(Dijo(l, "clic der."), "le explica qué hacer con él"); Ver.Si(suyo == null || s.Objetos.Exists(x => !x.Borrar && x.Tipo == TipoObjeto.Item && x.Item == suyo), "lo que traía en la mano queda en el suelo");
        }
        [Prueba] static void DosConosLasDosManosYElTerceroDeCasco()
        {
            ModuloConos c = new ModuloConos(); Sala s = Noche(1, 4, null, null, c, new ModuloItems()); Monito m = s.MonitoDe(0); s.Mandar(m, new V2(0, 120)); EnMano(m, Der, null);
            c.Poner(new V2(0, 121.2f)); Mantener(s, 0, 0.7f, Boton.Usar); Ver.Si(ModuloConos.Lleva(m) == 1, "primero");
            Objeto dos = c.Poner(new V2(0, 121.2f)); Mantener(s, 0, 0.1f); List<Evento> l = Mantener(s, 0, 0.7f, Boton.Usar); Ver.Si(!dos.Borrar && ModuloConos.Lleva(m) == 1 && Dijo(l, "casco"), "con el celular en la otra mano no cabe: avisa que se lo ponga de casco: " + dos.Borrar + " " + ModuloConos.Lleva(m));
            l = Apretar(s, 0, Boton.Item); Ver.Si(m.Tiene(ModuloConos.EfectoCasco) && m.Items[Der] == null, "se lo pone de casco"); Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Efecto && e.Txt == "casco_cono" && e.A == m.Id && e.N == 1f), "la vista se entera del casco");
            Mantener(s, 0, 0.7f, Boton.Usar); Ver.Si(dos.Borrar && m.Items[Der] == "cono" && ModuloConos.Lleva(m) == 2, "ahora sí el segundo");
            Apretar(s, 0, Boton.Botar, 0f, Izq); Ver.Si(m.Items[Izq] == null && !m.TieneCelular, "bota el celular para tener la otra mano");
            s.Mandar(m, new V2(30, 120)); Objeto tres = c.Poner(new V2(30, 121.2f)); Mantener(s, 0, 0.7f, Boton.Usar, 0f, Izq); Ver.Si(tres.Borrar && m.Items[Izq] == "cono" && ModuloConos.Lleva(m) == 3 && c.Robados(m) == 3, "tres encima: " + ModuloConos.Lleva(m));
            m.Cantidad[Der] = 3; s.Avanzar(); Ver.Si(m.Cantidad[Der] == 1 && ModuloConos.Lleva(m) == 3 && s.Objetos.Exists(o => !o.Borrar && o.Tipo == TipoObjeto.Item && o.Item == "cono"), "un cono por mano: el que sobra va al suelo");
        }
        [Prueba] static void ElCascoAguantaUnGolpeYSeCae()
        {
            ModuloConos c = new ModuloConos(); Sala s = Noche(2, 5, null, null, c, new ModuloItems()); Monito m = s.MonitoDe(0), otro = s.MonitoDe(1); s.Mandar(m, new V2(0, 120)); s.Mandar(otro, new V2(5, 120)); EnMano(m, Der, "cono");
            Apretar(s, 0, Boton.Item); Ver.Si(m.Tiene(ModuloConos.EfectoCasco), "casco puesto"); float v = m.Vida; s.Danar(m, otro, 25f, "prueba");
            Ver.Si(m.Vida == v && !m.Tiene(ModuloConos.EfectoCasco), "aguantó el golpe y se gastó"); List<Evento> l = Mantener(s, 0, 0.2f);
            Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Efecto && e.Txt == "casco_cono" && e.A == m.Id && e.N == 0f), "la vista lo saca de la cabeza"); Ver.Si(s.Objetos.Exists(o => !o.Borrar && o.Tipo == TipoObjeto.Item && o.Item == "cono" && V3.Dist(o.Pos, m.Pos) < 3f), "queda botado al lado");
            Mantener(s, 0, 1f); s.Danar(m, otro, 25f, "prueba"); Ver.Si(m.Vida < v, "el segundo golpe ya duele");
        }
        [Prueba] static void ElMegafonoDespiertaDormidosYNoqueados()
        {
            ModuloConos c = new ModuloConos(); Sala s = Noche(3, 6, null, null, c, new ModuloItems()); Monito a = s.MonitoDe(0), b = s.MonitoDe(1), k = s.MonitoDe(2); s.Mandar(a, new V2(0, 120)); s.Mandar(b, new V2(4, 120)); s.Mandar(k, new V2(-5, 121)); EnMano(a, Der, "cono");
            s.Cabecear(b); s.Terminar(b, ""); s.Matar(k, null, "prueba"); Ver.Si(b.Llego && k.Llego && s.MonitoDe(1).Fantasma, "uno dormido del todo y otro noqueado");
            List<Evento> l = Apretar(s, 0, Boton.Item); Ver.Si(b.EnPie && k.EnPie && !a.Tiene(ModuloConos.EfectoCasco) && a.Items[Der] == "cono", "con gente dormida cerca es megáfono, no casco: " + b.Mov.Estado + " " + k.Mov.Estado);
            Ver.Si(b.Despertadas == 1 && k.Despertadas == 1 && s.MonitoDe(1) == b, "cuenta como despertada y vuelve a su cuerpo"); Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Sonido && e.Txt == "grito"), "suena el grito");
            a.Poner(ModuloConos.EfectoCasco, 100f); l = Apretar(s, 0, Boton.Item); Ver.Si(Dijo(l, "garganta") && a.Items[Der] == "cono", "con casco, el de la mano es megáfono, pero hay que esperar para gritar de nuevo");
            Mantener(s, 0, ModuloConos.EsperaMegafono); l = Apretar(s, 0, Boton.Item); Ver.Si(l.Exists(e => e.Tipo == TipoEvento.Sonido && e.Txt == "grito") && a.Items[Der] == "cono", "y grita de nuevo sin gastarlo");
            a.Sacar(ModuloConos.EfectoCasco); Mantener(s, 0, 0.2f); Apretar(s, 0, Boton.Item); Ver.Si(a.Tiene(ModuloConos.EfectoCasco) && a.Items[Der] == null, "sin nadie dormido y sin casco, se lo pone");
        }
        [Prueba] static void ConGSeQuedaParadoYNoSeCuentaDosVeces()
        {
            // con la mano libre: lo que traía caería al suelo en un lugar al azar y, si queda más cerca que el cono, la E lo recoge a eso (eso lo prueba SeRobaConEYOcupaUnaMano)
            ModuloConos c = new ModuloConos(); Sala s = Noche(1, 7, null, null, c, new ModuloItems()); Monito m = s.MonitoDe(0); s.Mandar(m, new V2(0, 120)); EnMano(m, Der, null); c.Poner(new V2(0, 121.2f)); Mantener(s, 0, 0.7f, Boton.Usar);
            int antes = ConosParados(s); List<Evento> l = Apretar(s, 0, Boton.Botar, Mate.PI * 0.5f); Objeto o = s.Objetos.FindLast(x => x.Tipo == TipoObjeto.Utileria && x.Extra == (byte)Utileria.Cono && !x.Borrar);
            Ver.Si(m.Items[Der] == null && ConosParados(s) == antes + 1 && o != null && o.Dueno == m.Id, "queda parado, no tirado"); Ver.Si(o.Pos.X > m.Pos.X + 0.6f, "adelante, hacia donde mira: " + o.Pos + " " + m.Pos); Ver.Si(Dijo(l, "medio de la calle"), "avisa que tranca la calle");
            s.Mandar(m, new V2(o.Pos.X - 1.1f, o.Pos.Z)); Mantener(s, 0, 0.7f, Boton.Usar, Mate.PI * 0.5f); Ver.Si(m.Items[Der] == "cono" && c.Robados(m) == 1, "el suyo lo saca de vuelta sin contarlo otra vez: " + c.Robados(m));
        }
        [Prueba] static void ElUberChocaConElConoPlantado()
        {
            int choques = 0;
            for (int k = 1; k <= 4; k++)
            {
                ModuloConos c = new ModuloConos(); Sala s = Noche(2, 20 + k, null, new[] { "ian", "tala" }, c, new ModuloUber()); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); s.Mandar(a, new V2(0, 20)); s.Mandar(b, new V2(40, 20));
                a.Items[0] = "billetera:ian"; a.Cantidad[0] = 21; bool aviso = false; s.AlAviso += (cl, q, t) => { if (cl == "choque_cono") aviso = true; };
                Ver.Si(s.Mod<ModuloUber>().Pedir(a, "lillo"), "pide el Uber"); int n = 0; while (!s.Autos.Exists(x => x.Tipo == TipoAuto.Uber && x.Extra == 1) && n++ < 120 * Reglas.Hz) Mantener(s, 0, Reglas.Dt);
                Auto u = s.Autos.Find(x => x.Tipo == TipoAuto.Uber); Ver.Si(u != null && u.Extra == 1, "llegó"); Objeto o = c.Poner(new V2(u.Pos.X, u.Pos.Z + 22f), b.Id); V3 donde = o.Pos;
                for (int i = 0; i < 4 && a.Mov.Estado != Estado.EnAuto; i++) { s.Mandar(a, u.Pos.XZ + new V2(2f, 0f)); Mantener(s, 0, 0.1f); Mantener(s, 0, 1.4f, Boton.Usar); } Ver.Si(a.Mov.Estado == Estado.EnAuto, "se sube: " + a.Mov.Estado + " " + a.Aviso);
                for (int i = 0; i < 60 * Reglas.Hz && u.Extra != 3; i++) Mantener(s, 0, Reglas.Dt);
                Ver.Si(aviso && u.Extra == 3, "chocó con el cono: " + u.Extra); Ver.Si(a.Mov.Estado != Estado.EnAuto, "salió volando"); Ver.Si(V3.Dist(o.Pos, donde) > 1.5f && !o.Borrar, "el cono quedó tirado a un lado"); choques++;
            }
            Ver.Si(choques == 4, "siempre choca");
            ModuloConos c2 = new ModuloConos(); Sala s2 = Noche(1, 9, null, new[] { "ian" }, c2); Monito m = s2.MonitoDe(0); Objeto x2 = c2.Poner(new V2(0, 50)); Auto vacio = s2.CrearAuto(TipoAuto.Uber, new V2(0, 47), 0f); vacio.Rapidez = 8f; vacio.Extra = 0; bool hubo = false; s2.AlAviso += (cl, q, t) => { if (cl == "choque_cono") hubo = true; };
            Mantener(s2, 0, 0.1f); Ver.Si(!hubo && V2.Dist(x2.Pos.XZ, new V2(0, 50)) > 1.5f, "sin pasajeros solo se lleva el cono por delante");
        }

        // ---------- pacos y seguritos ----------
        static Sala ConPaco(string quien, int semilla, out ModuloConos c, out Npc p, bool chaleco = false, float lejos = 3.6f)
        {
            c = new ModuloConos(); Sala s = Noche(1, semilla, null, new[] { "ian" }, c, new ModuloItems(), new ModuloGente()); Monito m = s.MonitoDe(0); s.Mandar(m, new V2(40, 120)); m.Mov.Rumbo = 0f; if (chaleco) m.Poner(ModuloConos.DeLaObra, 999f);
            p = s.CrearNpc(quien, new V2(40, 120f + lejos), Mate.PI); p.Poner("quieto", 0.8f); s.Avanzar(); return s;
        }
        [Prueba] static void ElPacoTeVeYTeLosRequisa()
        {
            ModuloConos c; Npc p; Sala s = ConPaco("pacos", 11, out c, out p); Monito m = s.MonitoDe(0); c.Poner(new V2(40, 121.2f)); List<Evento> l = Mantener(s, 0, 0.7f, Boton.Usar);
            Ver.Si(ModuloConos.Lleva(m) == 1 && Dijo(l, "te vio") && Dijo(l, "municipal"), "lo vio robárselo"); Ver.Si(p.EstadoIA == Ia.Persigue && p.Objetivo == m.Id, "lo persigue: " + p.EstadoIA);
            l = Mantener(s, 0, 4f); Ver.Si(ModuloConos.Lleva(m) == 0 && Dijo(l, "requisaron") && Dijo(l, "requiso"), "lo alcanza y se lo quita"); Ver.Si(s.Objetos.Exists(o => !o.Borrar && o.Tipo == TipoObjeto.Utileria && o.Extra == (byte)Utileria.Cono && V3.Dist(o.Pos, p.Pos) < 4f), "el cono queda parado al lado del paco");
            Ver.Si(c.Robados(m) == 1, "el robo igual cuenta");
        }
        [Prueba] static void ElSeguritoTambienYElQueCorreSeSalva()
        {
            ModuloConos c; Npc p; Sala s = ConPaco("segurito", 12, out c, out p); Monito m = s.MonitoDe(0); c.Poner(new V2(40, 121.2f)); Mantener(s, 0, 0.7f, Boton.Usar);
            Ver.Si(p.EstadoIA == Ia.Persigue, "el segurito también lo corretea: " + p.EstadoIA); List<Evento> l = Mantener(s, 0, 4f); Ver.Si(ModuloConos.Lleva(m) == 0 && Dijo(l, "informe"), "y se lo quita");
            s = ConPaco("pacos", 13, out c, out p, false, 11f); m = s.MonitoDe(0); c.Poner(new V2(40, 121.2f)); Mantener(s, 0, 0.7f, Boton.Usar); Ver.Si(p.EstadoIA == Ia.Persigue, "lo ve de lejos: " + p.EstadoIA);
            for (int i = 0; i < 8 * Reglas.Hz; i++) { m.Mov.Pila = 100f; s.Entrada(0, new Entrada { Seq = seq++, Mover = new V2(1, 0), Rumbo = Mate.PI * 0.5f, Botones = Boton.Correr, Casilla = Der }); s.Avanzar(); }
            Ver.Si(ModuloConos.Lleva(m) == 1 && p.EstadoIA != Ia.Persigue, "corriendo se le escapa: " + ModuloConos.Lleva(m) + " " + p.EstadoIA);
        }
        [Prueba] static void PasarConUnConoAlLadoDelPacoTambien()
        {
            ModuloConos c; Npc p; Sala s = ConPaco("pacos", 14, out c, out p); Monito m = s.MonitoDe(0); s.Mandar(m, new V2(80, 120)); EnMano(m, Der, "cono"); Mantener(s, 0, 1.5f);
            Ver.Si(p.EstadoIA != Ia.Persigue, "lejos no lo ve"); s.Mandar(m, new V2(40, 119f)); List<Evento> l = Mantener(s, 0, 1.5f); Ver.Si(Dijo(l, "y ese cono"), "¿y ese cono?"); Mantener(s, 0, 4f); Ver.Si(ModuloConos.Lleva(m) == 0, "se lo requisa");
            s = ConPaco("pacos", 15, out c, out p, true); m = s.MonitoDe(0); c.Poner(new V2(40, 121.2f)); List<Evento> l2 = Mantener(s, 0, 0.7f, Boton.Usar); Mantener(s, 0, 3f);
            Ver.Si(ModuloConos.Lleva(m) == 1 && p.EstadoIA != Ia.Persigue && Dijo(l2, "chaleco"), "con el chaleco de la obra nadie pregunta: " + p.EstadoIA);
        }

        // ---------- el final ----------
        static Sala Fin(string recuerdo = null)
        {
            Sala s = EnHub.Sala(1, 5, new ModuloConos()); s.Run.Opciones["amigos"] = 0f; s.Asientos[0].Ficha = "ian"; if (recuerdo != null) EnHub.Msg(s, 0, "recuerdo", 0, 0f, recuerdo);
            EnHub.Msg(s, 0, "empezar", 5); while (s.Fase == Fase.Intro) s.Avanzar(); s.Avanzar(); return s;
        }
        static List<string> Finales(List<Evento> l, float n) { List<string> r = new List<string>(); foreach (Evento e in l) if (e.Tipo == TipoEvento.Final && e.Para == 0 && e.N == n) r.Add(e.Txt.Split('|')[0]); return r; }
        [Prueba] static void TresConosHastaLaCama()
        {
            Sala s = Fin(); Monito m = s.MonitoDe(0); EnMano(m, Der, "cono"); EnMano(m, Izq, "cono"); m.Poner(ModuloConos.EfectoCasco, 900f); s.Llegar(m, "casa:ian");
            List<string> ahora = Finales(new List<Evento>(s.Eventos), 0f); Ver.Si(ahora.Count == 2 && ahora[0] == "mi_casa" && ahora[1] == "conos", "al acostarse: su casa y el de los conos: " + string.Join(",", ahora));
            List<string> fin = Finales(EnHub.Pasar(s, 0.1f), 1f); Ver.Si(s.Fase == Fase.Final && fin.Contains("conos") && fin[fin.Count - 1] == "mi_casa", "y queda guardado: " + string.Join(",", fin));
            s = Fin(); m = s.MonitoDe(0); EnMano(m, Der, "cono"); EnMano(m, Izq, "cono"); s.Llegar(m, "casa:abdo"); Ver.Si(!Finales(EnHub.Pasar(s, 0.1f), 1f).Contains("conos"), "con dos no alcanza");
            s = Fin(); m = s.MonitoDe(0); EnMano(m, Der, "cono"); EnMano(m, Izq, "cono"); m.Poner(ModuloConos.EfectoCasco, 900f); s.Llegar(m, "casa:abdo"); Ver.Si(Finales(EnHub.Pasar(s, 0.1f), 1f).Contains("conos"), "en la casa de otro también vale");
            s = Fin(); m = s.MonitoDe(0); EnMano(m, Der, "cono"); EnMano(m, Izq, "cono"); m.Poner(ModuloConos.EfectoCasco, 900f); s.Mandar(m, new V2(120, 120)); s.Terminar(m, ""); Ver.Si(!Finales(EnHub.Pasar(s, 0.1f), 1f).Contains("conos"), "en la calle no: tiene que ser una casa");
            FichaFinal f = Cande.Finales.Buscar("conos"); FichaRecuerdo r = Recuerdos.Buscar("chaleco"); Ver.Si(f != null && f.Tipo == TipoFinal.Especial && r != null && r.Final == "conos", "está en las tablas con su recuerdo");
            s = Fin("chaleco"); Ver.Si(s.MonitoDe(0).Tiene(ModuloConos.DeLaObra), "el chaleco hace que parezcas de la obra");
        }

        // ---------- Abdo en la clínica ----------
        static MundoPlano ConClinica() { MundoPlano w = new MundoPlano(); w.Lugares.Add(new Lugar { Indice = 3, Id = "clinica", Nombre = "Clínica", Tipo = "salud", Pos = new V2(100, -100), Tam = new V2(30, 20), Entrada = new V2(100, -88), Acceso = new V2(100, -85), RumboEntrada = 0f, Funcion = "cura" }); return w; }
        static Npc Enfermera(Sala s) { return s.Npcs.Find(n => n.Ficha.Id == ModuloClinica.Ficha && !n.Borrar); }
        [Prueba] static void AbdoTieneLosMediosCocos()
        {
            ModuloClinica c = new ModuloClinica(); Sala s = Noche(2, 8, ConClinica(), new[] { "abdo", "ian" }, c); Monito a = s.MonitoDe(0), i = s.MonitoDe(1); s.Mandar(a, new V2(0, 50)); s.Mandar(i, new V2(-50, 50)); a.Vida = 30f;
            Mantener(s, 0, 1f); Ver.Si(Enfermera(s) == null, "lejos de la clínica no hay nadie"); s.Mandar(a, new V2(100, -30)); Mantener(s, 0, 1f); Npc e = Enfermera(s); Objeto p = s.Objetos.Find(o => o.Tipo == TipoObjeto.Utileria && o.Extra == (byte)Utileria.Radiografia);
            Ver.Si(e != null && p != null && V2.Dist(e.Pos.XZ, new V2(100, -88)) < 5f, "al acercarse aparece la enfermera con su pantalla"); Ver.Si(e.Mente == (object)c && !e.Hostil, "la maneja la clínica y no pega");
            V2 casa = e.Pos.XZ; s.Flop(e, new V3(5f, 2f, 0f), 0.8f); Mantener(s, 0, 0.3f); Ver.Si(V2.Dist(e.Pos.XZ, casa) > 0.8f, "si la empujan, se mueve"); Mantener(s, 0, 4f); Ver.Si(V2.Dist(e.Pos.XZ, casa) < 0.8f && e.Mov.Estado == Estado.DePie, "y vuelve a su puesto: " + e.Mov.Estado);
            s.Mandar(a, new V2(96, -60)); List<Evento> l = Mantener(s, 0, 1f); Ver.Si(Dijo(l, "le toca su control"), "lo llama de lejos");
            s.Mandar(a, new V2(96.4f, -83.5f)); l = Mantener(s, 0, 9.5f);
            Ver.Si(c.Hecho && Dijo(l, "usted tiene los medios cocos"), "la radiografía"); Ver.Si(p.Extra == (byte)Utileria.Cocos && s.Objetos.FindAll(o => !o.Borrar && o.Tipo == TipoObjeto.Utileria && o.Extra == (byte)Utileria.Coco).Count == 2, "salen dos cocos en la pantalla y dos al suelo");
            Ver.Si(a.Vida == a.VidaMax, "vida llena: " + a.Vida); Ver.Si(l.Exists(x => x.Tipo == TipoEvento.Efecto && x.Txt == "apodo:Medios Cocos" && x.A == a.Id && x.N == 1f), "el apodo sobre la cabeza"); Ver.Si(a.Paradas.Contains("clinica"), "cuenta como parada");
            Ver.Si(l.Exists(x => x.Tipo == TipoEvento.Efecto && x.Txt == "corazones"), "lo jotea"); Ver.Si(l.Exists(x => x.Tipo == TipoEvento.Toast && x.Para == 1 && x.Txt.Contains("Medios Cocos")), "los demás se enteran");
            s.Mandar(a, new V2(96, -60)); Mantener(s, 0, 1f); s.Mandar(a, new V2(96.4f, -83.5f)); l = Mantener(s, 0, 12f); Ver.Si(!Dijo(l, "usted tiene los medios cocos") && Dijo(l, "medios cocos"), "una vez por noche; después lo saluda por el apodo");
            l = Mantener(s, 0, 5.1f); Ver.Si(l.Exists(x => x.Tipo == TipoEvento.Efecto && x.Txt == "apodo:Medios Cocos"), "el apodo se repite para el que llega después");
        }
        [Prueba] static void SinAbdoNoHayEnfermeraYRespetaElTope()
        {
            ModuloClinica c = new ModuloClinica(); Sala s = Noche(1, 9, ConClinica(), new[] { "ian" }, c); s.Mandar(s.MonitoDe(0), new V2(96.4f, -83.5f)); Mantener(s, 0, 2f); Ver.Si(Enfermera(s) == null, "sin Abdo en el grupo no sale");
            c = new ModuloClinica(); s = Noche(1, 9, ConClinica(), new[] { "abdo" }, c); for (int i = 0; i < ModuloDirector.MaxNpcs - 1; i++) s.CrearNpc("quiltro", new V2(-150 + i * 3, 150)); s.Mandar(s.MonitoDe(0), new V2(100, -40)); Mantener(s, 0, 2f);
            Ver.Si(Enfermera(s) == null, "con la calle llena no aparece"); foreach (Npc n in s.Npcs) n.Borrar = true; Mantener(s, 0, 1f); Ver.Si(Enfermera(s) != null, "cuando hay cupo, sí");
            s.Mandar(s.MonitoDe(0), new V2(-100, 150)); Mantener(s, 0, 1f); Ver.Si(Enfermera(s) == null && !s.Objetos.Exists(o => !o.Borrar && o.Tipo == TipoObjeto.Utileria), "y se va cuando no queda nadie cerca");
        }

        // ---------- en el pueblo de verdad ----------
        [Prueba] static void EnElPuebloLejosDeLaDisco()
        {
            IMundo w = Simulador.Mundo(); Lugar d = w.BuscarLugar("candelaria"), cl = w.BuscarLugar("clinica"); Ver.Si(d != null && cl != null && V2.Dist(cl.Entrada, d.Entrada) > ModuloConos.LejosDisco, "la clínica queda lejos de la disco");
            int conTodo = 0;
            for (int k = 1; k <= 6; k++)
            {
                Sala s = FabricaSala.Nueva(w, EnHub.Fichas(), 300 + k); s.Entrar("J0"); s.Asientos[0].Ficha = "abdo"; s.Run.Opciones["amigos"] = 0f; s.Run.Opciones["mods"] = k % 2 == 0 ? (float)(Modificador.PuenteCortado | Modificador.ControlPacos) : 0f; s.Empezar(300 + k); while (s.Fase == Fase.Intro) s.Avanzar(); s.Termino = () => false;
                ModuloConos c = s.Mod<ModuloConos>(); List<V2> l = new List<V2>(c.Sitios()); foreach (V2 p in l) Ver.Si(V2.Dist(p, d.Entrada) >= ModuloConos.LejosDisco, "ningún cono a menos de 80 m de la disco: " + p);
                Ver.Si(l.Count >= 10, "hartos conos repartidos: " + l.Count); bool alcotest = l.Exists(p => V2.Dist(p, new V2(-445.6f, 116.9f)) < 8f), obra = l.Exists(p => V2.Dist(p, w.BuscarLugar("obra").Pos) < 30f), corte = l.Exists(p => V2.Dist(p, new V2(-413.3f, -139f)) < 8f);
                Ver.Si(alcotest && obra && corte, "en el control, la obra y el corte: " + alcotest + obra + corte);
                foreach (Objeto o in s.Objetos) if (!o.Borrar && o.Tipo == TipoObjeto.Utileria && o.Extra == (byte)Utileria.Cono) Ver.Si(V2.Dist(o.Pos.XZ, d.Entrada) >= ModuloConos.LejosDisco, "lo parado tampoco: " + o.Pos);
                int antes = c.Parados; Monito m = s.MonitoDe(0); V2 ob = l.Find(p => V2.Dist(p, w.BuscarLugar("obra").Pos) < 30f); s.Mandar(m, ob + new V2(2f, 2f)); Armar.Correr(s, 1.5f); Ver.Si(c.Parados >= antes + 3, "los de la obra aparecen al acercarse: " + antes + " → " + c.Parados);
                Objeto cerca = null; foreach (Objeto o in s.Objetos) if (!o.Borrar && o.Tipo == TipoObjeto.Utileria && o.Extra == (byte)Utileria.Cono && (cerca == null || V3.Dist(o.Pos, m.Pos) < V3.Dist(cerca.Pos, m.Pos))) cerca = o;
                Ver.Si(cerca != null && Math.Abs(cerca.Pos.Y - w.Suelo(cerca.Pos.X, cerca.Pos.Z, cerca.Pos.Y + 1f)) < 0.3f, "parado en el suelo");
                s.Mandar(m, cl.Entrada + Mate.Dir(cl.RumboEntrada) * 30f); Armar.Correr(s, 1.5f); Npc e = Enfermera(s); Ver.Si(e != null && V2.Dist(e.Pos.XZ, cl.Entrada) < 8f, "la enfermera en la puerta de la clínica: " + (e != null ? e.Pos.ToString() : "nadie") + " entrada " + cl.Entrada + " npcs " + s.Npcs.Count + " yo " + m.Pos); conTodo++;
            }
            Ver.Si(conTodo == 6, "seis noches");
        }
    }
}
