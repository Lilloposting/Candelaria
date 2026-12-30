using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Tiendas, items, pestes, bancas, la noche, cargar amigos y el Uber.</summary>
    static class PruebaLugares
    {
        // ---------- armado ----------
        static MundoPlano Pueblo()
        {
            MundoPlano w = new MundoPlano();
            Lugar L(string id, string nombre, string tipo, float x, float z, params string[] f) { Lugar l = new Lugar { Indice = w.Lugares.Count, Id = id, Nombre = nombre, Tipo = tipo, Pos = new V2(x, z - 8), Tam = new V2(12, 10), Entrada = new V2(x, z) }; l.Funciones.AddRange(f); w.Lugares.Add(l); return l; }
            w.Bancas.Insert(0, new V3(-60, 0, 150));
            L("mcdo", "McDo", "comida", -100, -60, "compra", "refugio"); L("flannerys", "Flannery's", "bar", 120, -40, "cura", "llaves"); L("portal", "Portal", "mall", 90, 110, "compra", "cajero");
            L("copec_trapenses", "Copec Trapenses", "bencinera", -140, 100, "compra", "uber"); L("liquidos", "Botillería Líquidos", "tienda", 40, 60, "compra"); L("rotonda_trapenses", "Rotonda Los Trapenses", "rotonda", -150, -150, "velaton"); return w;
        }
        static readonly string[] Ids = { "palacios", "abdo", "risv", "pablo", "prato", "maluk", "beals", "tala", "jadre", "tfer", "lillo", "kevin", "tuto", "ian", "valde", "vicho", "facuse", "ilabaca", "pascal", "oriol", "pepo", "pedro", "camilo", "cleme" };
        static Catalogo Fichas()
        {
            Catalogo c = new Catalogo(); foreach (string i in Ids) c.Agregar(new FichaJugable { Id = i, Nombre = i, PoderId = i });
            c.Agregar(new FichaNpc { Id = "vieja_en_bata", Nombre = "Vieja en bata", Clase = "enemiga" }); c.Agregar(new FichaNpc { Id = "hartmann", Nombre = "Hartmann", Clase = "jefa", Vida = 400f }); c.Agregar(new FichaNpc { Id = "pacos", Nombre = "Pacos", Clase = "autoridad" }); c.Agregar(new FichaNpc { Id = "heladero", Nombre = "Heladero", Clase = "tienda" }); return c;
        }
        static Sala Armada(int jugadores = 1, int semilla = 7, IMundo mundo = null, params string[] fichas)
        {
            Sala s = new Sala(mundo ?? Pueblo(), Fichas(), semilla); s.Con(new ModuloLugares()).Con(new ModuloItems()).Con(new ModuloPestes()).Con(new ModuloUber());
            for (int i = 0; i < jugadores; i++) { s.Entrar("J" + i); if (i < fichas.Length) s.Mensaje(i, new MensajeCliente { Tipo = "elegir", Txt = fichas[i] }); }
            s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); s.Termino = () => false; foreach (Monito m in s.Monitos) { m.Curadera = 20f; Vaciar(m); } return s;
        }
        static void Vaciar(Monito m) { for (int i = 0; i < m.Items.Length; i++) { m.Items[i] = null; m.Cantidad[i] = 0; } }
        /// <summary>Deja solo a los jugadores, sin plata ni cosas tiradas que molesten.</summary>
        static void Limpio(Sala s) { foreach (Monito m in s.Monitos) if (m.Jugador < 0) s.Matar(m, null, "x"); foreach (Objeto o in s.Objetos) o.Borrar = true; s.Avanzar(); }
        static void Ir(Sala s, Monito m, float x, float z) { s.Mandar(m, new V2(x, z)); }
        static int apreton;
        /// <summary>Aprieta un botón un solo tick y suelta.</summary>
        static void Apretar(Sala s, int slot, Boton b, float rumbo = 0f, Boton junto = Boton.Nada) { s.Entrada(slot, new Entrada { Seq = (ushort)apreton++, Rumbo = rumbo, Botones = junto }); s.Avanzar(); s.Entrada(slot, new Entrada { Seq = (ushort)apreton++, Rumbo = rumbo, Botones = b | junto }); s.Avanzar(); }
        static void Mantener(Sala s, int slot, float seg) { s.Entrada(slot, new Entrada()); s.Avanzar(); Armar.Correr(s, seg, () => s.Entrada(slot, new Entrada { Botones = Boton.Usar })); s.Entrada(slot, new Entrada()); s.Avanzar(); }
        static void Usar(Sala s, Monito m, string item, int cuantos = 1) { Vaciar(m); m.Items[0] = item; m.Cantidad[0] = cuantos; m.Casilla = 0; Apretar(s, m.Jugador, Boton.Item, m.Rumbo); }
        static bool Hubo(Sala s, TipoEvento t, string txt = null) { foreach (Evento e in s.Eventos) if (e.Tipo == t && (txt == null || e.Txt == txt)) return true; return false; }
        static Interactuable Punto(Sala s, string tipo, string lugar = null) { foreach (Interactuable i in s.Interactuables) if (i.Tipo == tipo && (lugar == null || i.LugarId == lugar)) return i; return null; }
        /// <summary>Una banca normal, no la de Abdo (que falla más).</summary>
        static Interactuable Banca(Sala s) { return s.Interactuables.FindLast(i => i.Tipo == "banca"); }
        static Npc Mala(Sala s, Monito cerca, float d, string id = "vieja_en_bata") { Npc n = s.CrearNpc(id, cerca.Pos.XZ + new V2(0, d)); return n; }
        static bool Suelto(Monito m) { Estado e = m.Mov.Estado; return e == Estado.DePie || e == Estado.Aire; }

        // ---------- catálogo ----------
        [Prueba] static void CatalogoCompleto()
        {
            HashSet<string> v = new HashSet<string>(); foreach (ItemInfo i in CatalogoItems.Todos) { Ver.Si(v.Add(i.Id), "id repetido " + i.Id); Ver.Si(i.Nombre != "" && i.Descripcion != "" && i.Icono != "" && i.Tipo != "" && i.Usos > 0, "ficha completa " + i.Id); Ver.Si(CatalogoItems.DeVariante(CatalogoItems.Variante(i.Id)) == i, "variante " + i.Id); }
            foreach (string id in "completo hamburguesa papas agua bebida cafe piscola chela monster helado pan_con_queso cargador curita antibiotico llaves linterna_buena bocina petardo hielo pano cono celular_robado parlante donuts".Split(' ')) Ver.Si(v.Contains(id), "falta " + id);
            Ver.Si(CatalogoItems.Todos.Length < 255, "cabe en un byte"); foreach (string id in Ids) Ver.Si(CatalogoItems.Inicial(id) != null, "sin item inicial " + id);
            Ver.Si(CatalogoItems.Normal("Paño") == "pano" && CatalogoItems.Normal("Café") == "cafe" && CatalogoItems.Normal("pan con queso") == "pan_con_queso" && CatalogoItems.Buscar("nada de nada") == null, "perdona tildes");
            MundoPlano w = Pueblo(); foreach (string id in new[] { "copec_pronto", "farmacia", "mcdo", "flannerys", "portal", "liquidos", "copec_trapenses" }) { List<Oferta> o = CatalogoItems.Ofertas(id, w); Ver.Si(o.Count > 1, "vende algo " + id); foreach (Oferta x in o) Ver.Si(x.Precio > 0, id + " regala " + x.Item.Id); } Ver.Si(CatalogoItems.Ofertas("no_existe", w).Count == 0, "lo que no existe no vende");
        }

        // ---------- plata y tiendas ----------
        [Prueba] static void CompraConYSinPlata()
        {
            Sala s = Armada(); Limpio(s); Monito m = s.MonitoDe(0); Interactuable t = Punto(s, "tienda", "copec_pronto"); Ver.Si(t != null, "la Copec vende"); Ir(s, m, t.Pos.X, t.Pos.Z);
            Apretar(s, 0, Boton.Usar); Evento ev = s.Eventos.Find(e => e.Tipo == TipoEvento.Tienda); Ver.Si(ev.Txt == "copec_pronto" && ev.A == t.Id && ev.Para == 0, "abre la tienda solo al que apretó");
            string compro = ""; s.AlAviso += (c, q, x) => { if (c == "compro") compro = x; };
            void Pide(string item) { s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = item, A = t.Id }); }
            int precio = CatalogoItems.Buscar("completo").Precio; s.Run.Vaca = precio; Pide("completo"); Ver.Si(m.TieneItem("completo") && s.Run.Vaca == 0 && compro == "completo" && m.Compras == 1, "compra y descuenta");
            Pide("agua"); Ver.Si(!m.TieneItem("agua") && s.Run.Vaca == 0, "sin plata no hay agua"); s.Run.Vaca = 50; Pide("parlante"); Ver.Si(!m.TieneItem("parlante") && s.Run.Vaca == 50, "no vende lo que no tiene");
            Pide("cafe"); Pide("bebida"); int v = s.Run.Vaca; Pide("agua"); Ver.Si(s.Run.Vaca == v && !m.TieneItem("agua"), "con los bolsillos llenos no cobra");
            Ir(s, m, 0, -100); Vaciar(m); Pide("agua"); Ver.Si(s.Run.Vaca == v && !m.TieneItem("agua"), "de lejos no se compra");
        }
        [Prueba] static void DescuentoDePedro() { Sala s = Armada(1, 3, null, "pedro"); Limpio(s); Monito m = s.MonitoDe(0); Interactuable t = Punto(s, "tienda", "copec_pronto"); Ir(s, m, t.Pos.X, t.Pos.Z); Usar(s, m, "servilleta_dato"); s.Run.Vaca = 10; s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "completo", A = t.Id }); Ver.Si(s.Run.Vaca == 8, "a mitad de precio"); s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "completo", A = t.Id }); Ver.Si(s.Run.Vaca == 4, "una sola vez, quedan " + s.Run.Vaca); }
        [Prueba] static void OtraCarta() { CatalogoItems.Carta = (id, w) => id == "mcdo" ? new List<Oferta> { new Oferta { Item = CatalogoItems.Buscar("agua"), Precio = 9 } } : null; try { MundoPlano w = Pueblo(); Ver.Si(CatalogoItems.Ofertas("mcdo", w).Count == 1 && CatalogoItems.Ofertas("copec_pronto", w).Count > 5, "se puede enchufar otra carta"); } finally { CatalogoItems.Carta = null; } }
        [Prueba] static void GanarLucas()
        {
            Sala s = Armada(1, 5); int vaca = s.Run.Vaca, n = s.Run.Total; Ver.Si(vaca >= 4 * n && vaca <= 9 * n, "parte con 4 a 9 por persona: " + vaca); Limpio(s); Monito m = s.MonitoDe(0); s.Run.Vaca = 0;
            Objeto o = s.CrearObjeto(TipoObjeto.Item, m.Pos + new V3(0, 0, 3), -1f, 0, "lucas"); o.Cantidad = 5; s.Avanzar(); Ver.Si(s.Run.Vaca == 0, "de lejos no"); Ir(s, m, o.Pos.X, o.Pos.Z); s.Avanzar(); s.Avanzar(); Ver.Si(s.Run.Vaca == 5 && !s.Objetos.Contains(o), "pasa por encima y va a la vaca");
            Interactuable p = Punto(s, "pega"); Ir(s, m, p.Pos.X, p.Pos.Z); Mantener(s, 0, p.Segundos + 0.3f); Ver.Si(s.Run.Vaca > 5, "la pega paga"); int k = s.Run.Vaca; Mantener(s, 0, p.Segundos + 0.3f); Ver.Si(s.Run.Vaca == k, "no se puede repetir al tiro");
            int gane = 0, tiros = 0; for (int i = 1; i <= 6; i++) { Sala x = Armada(1, i); Limpio(x); Monito y = x.MonitoDe(0); Interactuable a = Punto(x, "apuesta"); Ir(x, y, a.Pos.X, a.Pos.Z); for (int j = 0; j < 12; j++) { x.Run.Vaca = 20; Mantener(x, 0, 1.7f); Ver.Si(x.Run.Vaca == 18 || x.Run.Vaca == 22 || x.Run.Vaca == 20, "cachipún " + x.Run.Vaca); if (x.Run.Vaca != 20) tiros++; if (x.Run.Vaca == 22) gane++; Armar.Correr(x, 2f); } } Ver.Si(tiros > 30 && gane > tiros * 0.3f && gane < tiros * 0.72f, "se gana la mitad: " + gane + "/" + tiros);
            Interactuable c = Punto(s, "cajero"); Ir(s, m, c.Pos.X, c.Pos.Z); k = s.Run.Vaca; Mantener(s, 0, 3.3f); int sale = s.Run.Vaca - k; Ver.Si(sale == 0 || sale >= 3 && sale <= 6, "cajero " + sale); k = s.Run.Vaca; Mantener(s, 0, 3.3f); Ver.Si(s.Run.Vaca == k, "una vez por persona");
        }
        [Prueba] static void PedidoYCargador()
        {
            Sala s = Armada(1, 5); Limpio(s); Monito m = s.MonitoDe(0); Interactuable r = Punto(s, "reparto"); Ver.Si(r != null, "hay pedidos"); Ir(s, m, r.Pos.X, r.Pos.Z); s.Run.Vaca = 0; string app = null; Armar.Correr(s, 1.2f, () => { s.Entrada(0, new Entrada { Botones = s.TFase % 1f > 0.02f ? Boton.Usar : Boton.Nada }); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Telefono) app = e.Txt; }); Ver.Si(app != null && app.StartsWith("Reparto|"), "le llega el pedido: " + app); string a = app.Split('|')[1]; foreach (Lugar l in s.Mundo.Lugares) if (l.Nombre == a) Ir(s, m, l.Entrada.X, l.Entrada.Z); s.Avanzar(); Ver.Si(s.Run.Vaca >= 3, "al llegar le pagan");
            Interactuable c = Punto(s, "cargador"); Ver.Si(c != null, "la Copec tiene enchufe"); Ir(s, m, c.Pos.X, c.Pos.Z); m.Bateria = 10f; Mantener(s, 0, 4.4f); Ver.Cerca(m.Bateria, 55f, 1.5f, "batería");
        }

        // ---------- items ----------
        [Prueba] static void CadaItemHaceLoSuyo()
        {
            Sala s = Armada(2, 9, null, "maluk", "tfer"); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); void Lejos() { Ir(s, m, 0, -100); Ir(s, a, 0, -160); m.Mov.Rumbo = 0f; m.Vida = 20f; m.Curadera = 50f; m.Mov.Pila = 10f; m.Mov.EsperaPila = 5f; m.Efectos.Clear(); a.Efectos.Clear(); foreach (Npc n in s.Npcs) n.Borrar = true; foreach (Objeto o in s.Objetos) o.Borrar = true; s.Avanzar(); }
            void Come(string id, float vida, float cur, float pila) { Lejos(); m.Vida = 20f; m.Curadera = 50f; m.Mov.Pila = 10f; m.Mov.EsperaPila = 5f; Usar(s, m, id); Ver.Cerca(m.Vida, 20f + vida, 0.5f, id + " vida"); Ver.Cerca(m.Curadera, 50f + cur, 0.6f, id + " curadera"); Ver.Cerca(m.Mov.Pila, 10f + pila, 1.5f, id + " pila"); Ver.Si(!m.TieneItem(id), id + " se gasta"); }
            Come("completo", 30, -12, 0); Come("hamburguesa", 40, 0, 0); Come("papas", 18, 0, 0); Come("agua", 0, -25, 0); Come("bebida", 0, 0, 40); Come("cafe", 0, -10, 60); Come("piscola", 0, 25, 0); Ver.Si(m.Tiene("valiente"), "piscola da valentía"); Come("chela", 10, 12, 0); Come("helado", 12, 0, 0); Come("pan_con_queso", 15, 0, 15); Come("curita", 25, 0, 0);
            Come("tropical_gin", 0, 10, 40); Come("mayo_casera", 20, 0, 0); Come("barrita_proteina", 10, 0, 25); Come("piscola_hora_media", 0, 14, 40); Come("chelas_comunitarias", 0, 8, 20); Come("snack_gringo", 15, 0, 0); Come("turbo_tasty", 60, 0, 0); Come("suero", 25, -36, 0); Come("ron", 0, 32, 0); Come("calamar_frito", 35, 0, 0); Come("agua_litro_medio", 0, -25, 0);
            Lejos(); Usar(s, m, "promo"); Ver.Si(m.TieneItem("piscola") && m.TieneItem("hielo") && m.TieneItem("bebida") && !m.TieneItem("promo"), "la promo trae todo"); Lejos(); Ir(s, a, 0, -98); Vaciar(a); Usar(s, m, "six_pack"); Ver.Si(a.TieneItem("chela") && m.TieneItem("chela"), "el six pack se reparte"); Vaciar(a);
            Lejos(); m.Vida = 100f; Npc v = Mala(s, m, 10f); void Pega(float espera, string que) { m.Vida = 100f; m.VidaMax = 100f; m.SinDano = 0f; s.Danar(m, v, 20f, "x"); Ver.Cerca(100f - m.Vida, espera, 0.1f, que); }
            Pega(20f, "sin nada"); m.Poner("valiente", 5f); Pega(15f, "valiente aguanta más"); m.Sacar("valiente"); m.Curadera = 80f; Pega(16f, "muy curado aguanta 25% más"); m.Curadera = 50f; Usar(s, m, "cono"); Ver.Si(m.Tiene("cono"), "se lo pone"); Pega(0f, "el cono aguanta uno"); m.Sacar("escudo"); Pega(20f, "pero uno solo"); m.Poner("cono", 900f, 2f); Pega(0f, "con fuerza 2 aguanta dos"); m.Sacar("escudo"); Pega(0f, "el segundo"); m.Sacar("escudo"); Pega(20f, "y no tres"); Vaciar(m); m.Items[1] = "cabezal_usado"; m.Cantidad[1] = 1; Pega(0f, "el cabezal también"); Ver.Si(!m.TieneItem("cabezal_usado"), "y se rompe");
            Lejos(); Usar(s, m, "monster"); Ver.Si(m.Tiene("pila_infinita") && m.Mov.Pila > 99f, "monster"); Armar.Correr(s, 8.2f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Mov.Pila < 10f && m.Tiene("lento"), "y después fundido"); Lejos(); m.Bateria = 10f; Usar(s, m, "cargador"); Ver.Cerca(m.Bateria, 55f, 1f, "cargador");
            Lejos(); Usar(s, m, "papas_mayo"); Armar.Correr(s, 3.2f); Ver.Cerca(m.Vida, 55f, 2f, "papas mayo de a poco");
            Lejos(); v = Mala(s, m, 3f); Usar(s, m, "aire_comprimido"); Armar.Correr(s, 0.5f, () => s.MoverNpc(v, new V2(0, 0), 3f)); Ver.Si(v.Pos.Z - m.Pos.Z > 5.5f, "la empuja " + (v.Pos.Z - m.Pos.Z)); Lejos(); v = Mala(s, m, 4f); Usar(s, m, "bocina"); Ver.Si(v.Tiene("aturdido") && v.Tiene("lento"), "bocina espanta");
            foreach (string it in new[] { "guion_abejas", "excusas" }) { Lejos(); v = Mala(s, m, 3f); Usar(s, m, it); Ver.Si(v.Tiene("aturdido"), it); } foreach (string it in new[] { "audifonos", "pinganillo" }) { Lejos(); v = Mala(s, m, 12f); Usar(s, m, it); Ver.Si(Hubo(s, TipoEvento.Toast), it + " avisa"); }
            Lejos(); v = Mala(s, m, 4f); Usar(s, m, "linterna_buena"); Ver.Si(v.Tiene("aturdido") && m.TieneItem("linterna_buena"), "encandila y no se gasta"); m.Linterna = true; m.Bateria = 50f; Armar.Correr(s, 5f); Ver.Si(m.Bateria > 49.5f, "no gasta batería " + m.Bateria);
            foreach (string it in new[] { "boleta", "plumon" }) { Lejos(); v = Mala(s, m, 3f, "pacos"); Usar(s, m, it); Ver.Si(m.Tiene("pase"), it); } Lejos(); Usar(s, m, "live_location"); Ver.Si(a.Tiene("marcada"), "live location"); Lejos(); Usar(s, m, "link_reu"); Ver.Si(m.Tiene("reu") && Hubo(s, TipoEvento.Telefono), "link de la reu"); Armar.Correr(s, 1f, () => s.Entrada(1, Armar.Ent(new V2(0, 1)))); Ver.Si(a.Tiene("rapido"), "corren hacia él"); Armar.Correr(s, 1f, () => s.Entrada(1, Armar.Ent(new V2(0, -1)))); Ver.Si(!a.Tiene("rapido"), "y para el otro lado no");
            Lejos(); Ir(s, a, 0, -98); a.Recarga = 30f; Usar(s, m, "cables"); Ver.Cerca(a.Recarga, 10f, 0.3f, "cables"); Lejos(); float z = m.Pos.Z; Usar(s, m, "notebook"); Armar.Correr(s, 1.6f, () => s.Entrada(0, new Entrada())); Ver.Cerca(m.Pos.Z - z, 12f, 3.5f, "notebook");
            Lejos(); s.CrearObjeto(TipoObjeto.Aceite, m.Pos + new V3(3, 0, 0)); s.CrearObjeto(TipoObjeto.Charco, m.Pos + new V3(0, 0, -3)); Usar(s, m, "pano"); s.Avanzar(); Ver.Si(s.Objetos.Count == 0, "el paño limpia");
        }
        [Prueba] static void NadaSeGastaDeMas() { Sala s = Armada(1, 4); Limpio(s); Monito m = s.MonitoDe(0); Ir(s, m, 0, -100); m.Vida = m.VidaMax; m.Bateria = 100f; foreach (string it in new[] { "antibiotico", "curita", "cargador", "llaves", "aire_comprimido", "cabezal_usado", "boleta", "excusas", "guion_abejas", "calamar_frito", "cables", "audifonos" }) { Usar(s, m, it); Ver.Si(m.TieneItem(it) && Hubo(s, TipoEvento.Toast) && !Hubo(s, TipoEvento.Item), it + " no se gasta y avisa"); } }
        [Prueba] static void TodosLosItemsSeUsan() { foreach (ItemInfo i in CatalogoItems.Todos) { if (i.Tipo == "plata" || i.Tipo == "servicio") continue; Sala s = Armada(1, 4); bool g = true; s.Eventos.Clear(); Ver.Si(s.Mod<ModuloItems>().UsarItem(s.MonitoDe(0), i.Id, ref g) || Hubo(s, TipoEvento.Toast), "nadie sabe usar " + i.Id); } }
        [Prueba] static void ComparteConElAmigo() { Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Ir(s, m, 0, -100); Ir(s, a, 0, -98); a.Vida = m.Vida = 50f; Usar(s, m, "papas"); Ver.Cerca(a.Vida, 68f, 0.5f, "las papas se comparten"); Usar(s, m, "chelas_comunitarias", 6); Ver.Si(m.Cantidad[0] == 4, "salieron dos chelas, quedan " + m.Cantidad[0]); }
        [Prueba] static void RecogerBotarPasar()
        {
            Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Ir(s, m, 0, -100); Ir(s, a, 0, -140); m.Items[0] = "agua"; m.Cantidad[0] = 2; Apretar(s, 0, Boton.Botar); Ver.Si(m.Cantidad[0] == 1 && s.Objetos.Count == 1, "bota una"); s.Avanzar(); Ver.Si(m.Aviso == "Recoger agua" && CatalogoItems.DeVariante(s.Objetos[0].Extra).Id == "agua", "se ve qué es: " + m.Aviso);
            Apretar(s, 0, Boton.Usar); s.Avanzar(); Ver.Si(m.Cantidad[0] == 2 && s.Objetos.Count == 0, "la recoge"); m.Items[1] = "chela"; m.Items[2] = "papas"; m.Cantidad[1] = m.Cantidad[2] = 1; s.CrearObjeto(TipoObjeto.Item, m.Pos, -1f, 0, "Café"); s.Avanzar(); Apretar(s, 0, Boton.Usar); s.Avanzar(); Ver.Si(m.TieneItem("cafe") && !m.TieneItem("agua") && s.Objetos.Count == 1 && s.Objetos[0].Cantidad == 2, "lleno: cambia lo de la mano");
            s.Objetos[0].Borrar = true; Ir(s, a, 0.8f, -100); s.Avanzar(); s.Avanzar(); Ver.Si(m.Aviso.StartsWith("Pasarle café a"), "ofrece pasar: " + m.Aviso); Apretar(s, 0, Boton.Usar); Ver.Si(a.TieneItem("cafe") && !m.TieneItem("cafe"), "se lo pasa");
        }
        [Prueba] static void LanzarCosas()
        {
            Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); void Tira(string it, float seg) { Vaciar(m); m.Items[0] = it; m.Cantidad[0] = 1; Apretar(s, 0, Boton.Lanzar); Armar.Correr(s, seg, () => s.Entrada(0, new Entrada())); } string ruido = ""; s.AlAviso += (c, q, x) => { if (c == "ruido") ruido = x; };
            Ir(s, m, 0, -100); Ir(s, a, 0, -93); Tira("agua", 1.5f); Ver.Si(a.TieneItem("agua") && !m.TieneItem("agua"), "el amigo la cacha"); Ir(s, a, 50, -93); Tira("agua", 2f); Ver.Si(s.Objetos.Count == 1 && s.Objetos[0].Tipo == TipoObjeto.Item && s.Objetos[0].Pos.Z > -94f, "queda en el suelo, lejos"); s.Objetos[0].Borrar = true;
            Npc v = Mala(s, m, 6f); float vida = v.Vida; Tira("piscola", 1f); Ver.Si(v.Vida < vida && s.Objetos.Count == 0, "un piscolazo duele y se quiebra"); v.Efectos.Clear(); Tira("petardo", 0.2f); Ir(s, m, 0, -110); v.Poner(new V3(0, 0, -93)); Armar.Correr(s, 2.5f); Ver.Si(v.Tiene("aturdido") && ruido == "50" && s.Objetos.Count == 0, "revienta el petardo");
            Ir(s, m, 0, -100); v.Efectos.Clear(); v.Poner(new V3(0, 0, -91)); v.Mov.Estado = Estado.DePie; Tira("parlante", 2f); Armar.Correr(s, 1f); Ver.Si(v.Tiene("bailando") && ruido == "35", "la pone a bailar"); Armar.Correr(s, 16f); Ver.Si(!v.Tiene("bailando") && s.Objetos.Count == 0, "y después para");
            v.Borrar = true; Tira("celular_robado", 3f); Ver.Si(ruido == "30", "suena el celular"); Tira("hielo", 1.5f); Objeto h = s.Objetos.Find(o => o.Item == "hielo"); Ver.Si(h != null && h.Tipo == TipoObjeto.Charco, "hielo en el suelo"); a.Poner(h.Pos); s.Avanzar(); s.Avanzar(); Ver.Si(a.Tiene("resbala"), "resbala"); a.Poner(new V3(60, 0, 0)); Npc p = s.CrearNpc("pacos", new V2(0, -86)); Tira("donuts", 2.5f); Ver.Si(p != null && s.Objetos.Exists(o => o.Tipo == TipoObjeto.Donuts), "las donuts quedan para los pacos"); Tira("aceite_oliva", 2.5f); Ver.Si(s.Objetos.Exists(o => o.Tipo == TipoObjeto.Aceite), "aceite"); Tira("piscina_cheddar", 2.5f); Objeto ch = s.Objetos.Find(o => o.Item == "piscina_cheddar"); a.Poner(ch.Pos); a.Mov.Estado = Estado.DePie; s.Avanzar(); s.Avanzar(); Ver.Si(a.Tiene("lento"), "el cheddar se pega"); a.Poner(new V3(60, 0, 0)); Tira("pelota_rugby", 3f); Ver.Si(s.Objetos.Exists(o => o.Item == "pelota_rugby" && o.Tipo == TipoObjeto.Item), "la pelota se puede recoger");
        }
        [Prueba] static void SeTeCaeElHelado()
        {
            int cayo = 0; for (int k = 1; k <= 8; k++) { Sala x = Armada(1, k); Limpio(x); Monito y = x.MonitoDe(0); y.Items[0] = "helado"; y.Cantidad[0] = 1; Armar.Correr(x, 10f, () => { y.Mov.Pila = 100f; x.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr)); }); if (!y.TieneItem("helado")) cayo++; } Ver.Si(cayo >= 4, "corriendo se cae: " + cayo + "/8"); { Sala x = Armada(1, 2); Limpio(x); Monito y = x.MonitoDe(0); y.Items[0] = "helado"; y.Cantidad[0] = 1; Armar.Correr(x, 15f, () => x.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(y.TieneItem("helado"), "caminando no"); }
            Sala s = Armada(8, 3, null, "lillo", "tfer", "tala", "ian", "tuto", "kevin", "pascal", "maluk"); foreach (Objeto o in s.Objetos) o.Borrar = true; s.Avanzar(); for (int i = 0; i < 8; i++) Ir(s, s.MonitoDe(i), i * 1.2f, -100); Monito m = s.MonitoDe(0); m.Items[0] = "helado"; m.Cantidad[0] = 1; s.Flop(m, new V3(0, 2, 0), 1f); List<int> hablo = new List<int>(); Armar.Correr(s, 9f, () => { foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir) hablo.Add(e.A); });
            for (int i = 1; i < 8; i++) Ver.Si(hablo.Contains(s.MonitoDe(i).Id), s.MonitoDe(i).Ficha.Id + " reacciona"); Ver.Si(m.TieneItem("helado"), "Tfer le dio el suyo"); Ver.Si(s.MonitoDe(3).TieneItem("helado"), "Ian tiene helados gratis"); int tirados = s.Objetos.FindAll(o => o.Tipo == TipoObjeto.Helado).Count; Ver.Si(tirados == 2, "Tala se comió el del piso; quedan los de Tuto y Pascal: " + tirados); Armar.Correr(s, 20f); Ver.Si(m.Cantidad[0] + m.Cantidad[1] == 2, "y llega el de USA");
        }

        // ---------- pestes ----------
        [Prueba] static void PesteYCura()
        {
            foreach (string p in ModuloPestes.Todas)
            {
                Sala s = Armada(1, 11); Limpio(s); Monito m = s.MonitoDe(0); Ir(s, m, 0, -100); s.Aviso("pegar_peste", m, p); Ver.Si(m.Peste == p && Hubo(s, TipoEvento.Peste, p), "se pega " + p); int quieto = 0, gritos = 0; float maxPila = 0f; int botado = 0; s.AlAviso += (c, q, x) => { if (c == "ruido") gritos++; };
                Armar.Correr(s, 90f, () => { s.Entrada(0, new Entrada()); if (m.Tiene("quieto")) quieto++; maxPila = Math.Max(maxPila, m.Mov.Pila); if (!m.TieneItem("agua")) { botado++; m.Items[0] = "agua"; m.Cantidad[0] = 1; } }); if (p == "ladillas") Ver.Si(quieto > 100 && botado > 2, "se rasca y se le caen cosas " + quieto + " " + botado); if (p == "gonorrea") Ver.Si(gritos >= 4, "arde " + gritos);
                Ver.Si(m.Peste == p, "sola no se quita"); Interactuable f = Punto(s, "tienda", "farmacia"); Ir(s, m, f.Pos.X, f.Pos.Z); s.Run.Vaca = 0; s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "cura_peste", A = f.Id }); Ver.Si(m.Peste == p, "gratis no"); s.Run.Vaca = 10; s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "cura_peste", A = f.Id }); Ver.Si(m.Peste == "" && s.Run.Vaca == 6 && Hubo(s, TipoEvento.Peste, p), "la doctora la cura"); s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "cura_peste", A = f.Id }); Ver.Si(s.Run.Vaca == 6, "sano no paga");
                s.Aviso("pegar_peste", m); Ver.Si(m.Peste != "", "al azar"); Usar(s, m, "antibiotico"); Ver.Si(m.Peste == "" && !m.TieneItem("antibiotico"), "o el antibiótico");
            }
        }
        sealed class PoderFalso : Modulo { public int N; public override bool UsarPoder(Monito m) { N++; return true; } }
        [Prueba] static void SifilisAlReves() { Sala s = Armada(1, 11); PoderFalso p = new PoderFalso(); s.Con(p); Limpio(s); Monito m = s.MonitoDe(0); m.Ficha.PoderRecarga = 0.1f; s.Aviso("pegar_peste", m, "sifilis"); for (int i = 0; i < 300; i++) { m.PesteT = 99f; m.Mov.Estado = Estado.DePie; m.Recarga = 0f; m.Curadera = 0f; Apretar(s, 0, Boton.Poder); } Ver.Cerca(p.N / 300f, 1f - ModuloPestes.AlReves, 0.08f, "a veces sale bien"); s.Aviso("curar_peste", m); p.N = 0; for (int i = 0; i < 50; i++) { m.Mov.Estado = Estado.DePie; m.Recarga = 0f; Apretar(s, 0, Boton.Poder); } Ver.Si(p.N == 50, "sano siempre sale bien"); }

        // ---------- descansar ----------
        [Prueba] static void BancaDescansa()
        {
            Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Interactuable b = Banca(s); Ir(s, m, b.Pos.X, b.Pos.Z + 1f); Ir(s, a, b.Pos.X + 1f, b.Pos.Z + 1f); m.Mov.Pila = 0f; m.Vida = 50f; m.Curadera = 60f; Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Sentado, "se sienta"); Armar.Correr(s, 4f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Mov.Pila > 95f && m.Vida > 54f && m.Curadera < 56f, "descansa");
            Armar.Correr(s, 0.3f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(Suelto(m), "se para caminando"); Ir(s, m, b.Pos.X, b.Pos.Z + 1f); Apretar(s, 0, Boton.Usar); s.Danar(m, Mala(s, m, 5f), 5f, "x"); Ver.Si(Suelto(m), "un golpe lo para"); Apretar(s, 0, Boton.Usar); Apretar(s, 1, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Sentado && a.Mov.Estado == Estado.Sentado && V3.Dist(m.Mov.Pos, a.Mov.Pos) > 0.6f, "caben dos"); Apretar(s, 1, Boton.Usar); Ver.Si(Suelto(a), "E también para");
            Armar.Correr(s, 13f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Mov.Estado == Estado.Durmiendo, "se duerme"); Ver.Si(a.Aviso.StartsWith("Despertar a"), a.Aviso); Apretar(s, 1, Boton.Usar); Ver.Si(Suelto(m) && V3.Dist(m.Pos, b.Pos) < 3f, "el amigo lo despierta en el mismo lugar");
        }
        [Prueba] static void SkipCutscene()
        {
            int skip = 0, n = 60; for (int k = 1; k <= n; k++) { Sala s = Armada(1, k); Limpio(s); Monito m = s.MonitoDe(0); Interactuable b = Banca(s); Ir(s, m, b.Pos.X, b.Pos.Z + 1f); m.Curadera = 60f; m.Vida = 50f; Apretar(s, 0, Boton.Usar); bool cine = false; Armar.Correr(s, 18.5f, () => { s.Entrada(0, new Entrada()); cine |= Hubo(s, TipoEvento.Cine, "skip"); }); Ver.Si(Suelto(m), "despierta de pie"); float d = V3.Dist(m.Pos, b.Pos); if (cine) { skip++; Ver.Si(d > 20f, "en otra parte " + d); } else Ver.Si(d < 3f && m.Vida > 80f && m.Curadera < 25f, "mejor que antes " + m.Vida + " " + m.Curadera); } Ver.Si(skip > n * 0.15f && skip < n * 0.47f, "30% skip cutscene: " + skip + "/" + n);
        }
        [Prueba] static void LaNoche()
        {
            int peste = 0, n = 80; for (int k = 1; k <= n; k++) { Sala s = Armada(1, k); Limpio(s); Monito m = s.MonitoDe(0); m.Vida = 10f; m.Curadera = 80f; float h = s.Run.Hora; s.Aviso("invita_noche", m); Ver.Si(m.Mov.Estado == Estado.Adentro && Hubo(s, TipoEvento.Cine, "noche"), "fundido"); s.Danar(m, null, 500, "x"); Armar.Correr(s, 6.3f, () => s.Entrada(0, new Entrada())); float min = (s.Run.Hora - h - 6.3f * Reglas.HorasPorSegundo) * 60f; Ver.Si(min > 34f && min < 61f, "pasan " + min + " minutos"); Ver.Si(Suelto(m) && m.Vida > 99f && m.Curadera <= Reglas.CuraderaPiso && s.Mundo.Libre(m.Pos, Reglas.Radio, Reglas.Alto), "despierta entero"); if (m.Peste != "") peste++; s.Aviso("invita_noche", m); Ver.Si(Suelto(m), "una sola por run"); } Ver.Si(peste > n * 0.5f && peste < n * 0.8f, "65% con peste: " + peste + "/" + n);
            { Sala s = Armada(1, 2); s.Run.Hora = 6.7f; s.Aviso("invita_noche", s.MonitoDe(0)); Armar.Correr(s, 6.3f); Ver.Si(s.Run.Hora < Reglas.HoraSol, "no regala la caña mortal"); }
        }
        [Prueba] static void RefugioYVelas()
        {
            Sala s = Armada(1, 4); Limpio(s); Monito m = s.MonitoDe(0); Interactuable r = Punto(s, "refugio"); Ir(s, m, r.Pos.X, r.Pos.Z); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Adentro, "se esconde"); float v = m.Vida; s.Danar(m, Mala(s, m, 2f), 30f, "x"); Ver.Si(m.Vida == v, "ahí no le pegan"); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada())); Armar.Correr(s, 0.3f, () => s.Entrada(0, Armar.Ent(new V2(1, 0)))); Ver.Si(Suelto(m), "sale caminando"); Armar.Correr(s, 31f, () => s.Entrada(0, new Entrada())); Ir(s, m, r.Pos.X, r.Pos.Z); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Adentro, "vuelve a entrar"); Armar.Correr(s, 26f, () => s.Entrada(0, new Entrada())); Ver.Si(Suelto(m), "si no sale, lo echan");
            Ver.Si(Punto(s, "velaton") == null, "sin velatón no hay velas"); Sala x = new Sala(Pueblo(), Fichas(), 5); x.Con(new PonVelaton()).Con(new ModuloLugares()); x.Entrar("J"); x.Empezar(5); while (x.Fase == Fase.Intro) x.Avanzar(); x.Avanzar(); Interactuable p = Punto(x, "velaton"); Ver.Si(p != null && x.Objetos.FindAll(o => o.Tipo == TipoObjeto.Vela).Count >= 10, "velatón en la rotonda"); m = x.MonitoDe(0); m.Vida = 40f; Ir(x, m, p.Pos.X, p.Pos.Z); Mantener(x, 0, 1.8f); Armar.Correr(x, 6f); Ver.Si(m.Vida > 52f, "la vela hace bien " + m.Vida);
        }
        sealed class PonVelaton : Modulo { public override void IniciarRun() { S.Run.Mods |= Modificador.Velaton; } }

        // ---------- cargar ----------
        [Prueba] static void CargarAlAmigo()
        {
            Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Ir(s, m, 0, -100); Ir(s, a, 0, -99); s.Danar(a, null, 500, "x"); Armar.Correr(s, 0.1f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Aviso.Contains("agachado: cargarlo"), m.Aviso); Apretar(s, 0, Boton.Usar, 0f, Boton.Agachar); Ver.Si(m.Cargando == a.Id && a.Mov.Estado == Estado.Caido, "se lo echa al hombro"); Armar.Correr(s, 2f, () => s.Entrada(0, Armar.Ent(new V2(0, -1)))); Ver.Si(V3.Dist(a.Pos, m.Pos) < 1.5f && m.Pos.Z < -103f && m.Pos.Z > -105.2f, "lo lleva, más lento " + m.Pos.Z);
            Ver.Si(m.Aviso.StartsWith("Soltar a"), m.Aviso); Apretar(s, 0, Boton.Usar); Ver.Si(m.Cargando == 0 && a.CargadoPor == 0, "lo suelta"); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada())); Mantener(s, 0, 4.3f); Ver.Si(a.Mov.Estado == Estado.DePie, "y lo revive ahí");
            Ir(s, a, m.Pos.X, m.Pos.Z + 1f); a.Curadera = 20f; Apretar(s, 0, Boton.Usar, 0f, Boton.Agachar); Ver.Si(m.Cargando == 0, "sobrio no se deja"); a.Curadera = 90f; Apretar(s, 0, Boton.Usar, 0f, Boton.Agachar); Ver.Si(a.Mov.Estado == Estado.Cargado, "curado sí"); s.Avanzar(); Ver.Si(a.Aviso.StartsWith("Saltar"), a.Aviso); Apretar(s, 1, Boton.Saltar); Armar.Correr(s, 1f, () => s.Entrada(1, new Entrada())); Ver.Si(m.Cargando == 0 && Suelto(a), "se puede bajar"); Ir(s, a, m.Pos.X, m.Pos.Z + 1f); Apretar(s, 0, Boton.Usar, 0f, Boton.Agachar); Apretar(s, 0, Boton.Lanzar); Ver.Si(a.Mov.Estado == Estado.Flop, "o tirarlo"); Armar.Correr(s, 3f); Ver.Si(Suelto(a), "y se para");
        }

        // ---------- uber ----------
        static bool EsperarUber(Sala s, Monito m, float max = 100f) { for (int i = 0; i < max * Reglas.Hz; i++) { s.Entrada(0, new Entrada()); s.Avanzar(); if (s.Autos.Exists(a => a.Tipo == TipoAuto.Uber && a.Extra == 1)) return true; } return false; }
        static bool Subirse(Sala s, Monito m) { for (int i = 0; i < 6 && m.Mov.Estado != Estado.EnAuto; i++) { Auto a = s.Autos.Find(x => x.Extra == 1); if (a == null) return false; s.Mandar(m, a.Pos.XZ + new V2(2, 0)); Mantener(s, m.Jugador, 1.4f); } return m.Mov.Estado == Estado.EnAuto; }
        static Sala ConUber(int jugadores, int semilla, IMundo w = null) { Sala s = Armada(jugadores, semilla, w); Limpio(s); s.Run.Vaca = 60; for (int i = 0; i < jugadores; i++) { Monito m = s.MonitoDe(i); m.Bateria = 60f; m.VidaMax = m.Vida = 100f; } return s; }
        /// <summary>Un viaje completo desde un punto al azar. Devuelve cómo terminó y revisa que quede bien parado.</summary>
        static string Viajar(int semilla, IMundo w, float lejos, string pide, float cerca)
        {
            Sala s = ConUber(1, semilla, w); Monito m = s.MonitoDe(0); s.Run.CasaDestino = semilla % s.Mundo.Casas.Count; V2 de = s.Mundo.PuntoCalle(s.Azar, new V2(0, 0), 0f, lejos); s.Mandar(m, de); string nombre, como = null; int v = s.Run.Vaca, sale = ModuloUber.Tarifa(V2.Dist(m.Pos.XZ, ModuloUber.Punto(s.Mundo, pide, s.Run.CasaDestino, out nombre)), s.Run.Mods);
            s.AlAviso += (c, q, t) => { if (c == "bajo_uber" && q == m) como = t; }; s.Mensaje(0, new MensajeCliente { Tipo = "uber", Txt = pide }); Ver.Si(s.Run.Vaca == v - sale && sale >= 2 && m.Bateria < 56f, "cobra lucas y batería"); float t0 = s.Tiempo; Ver.Si(EsperarUber(s, m), "llega, semilla " + semilla); t0 = s.Tiempo - t0; Ver.Si(t0 > 12f && t0 < 47f || m.Ficha.Id == "ilabaca", "llega en 15 a 40 s: " + t0); Ver.Si(V2.Dist(s.Autos[0].Pos.XZ, de) < cerca, "llega cerca");
            Ver.Si(Subirse(s, m), "se sube, semilla " + semilla + m.Pos + s.Autos.Count); int globos = 0; float arriba = s.Tiempo; Armar.Correr(s, 160f, () => { if (m.Mov.Estado == Estado.EnAuto) { s.Entrada(0, new Entrada()); arriba = s.Tiempo; foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir) globos++; } }); Ver.Si(como != null, "se baja, semilla " + semilla);
            Ver.Si(Suelto(m) && s.Mundo.Libre(m.Pos, Reglas.Radio, Reglas.Alto) && V2.Dist(s.Mundo.Caminable(m.Pos.XZ), m.Pos.XZ) < 0.6f && !(s.Mundo.EnRio(m.Pos.X, m.Pos.Z) && m.Pos.Y < -0.5f), "queda de pie en un lugar válido, semilla " + semilla + " " + como + m.Mov.Estado + m.Pos); Ver.Cerca(m.Vida, como == "choque" ? 100f - ModuloUber.DanoChoque : 100f, 0.5f, "vida después de " + como + ", semilla " + semilla); Ver.Si(s.Autos.Count == 0, "el auto se va"); Ver.Si(globos >= 1, "el chofer habla");
            if (como == "copec") { bool hay = false; foreach (Lugar l in s.Mundo.Lugares) hay |= l.Id.Contains("copec") && V2.Dist(l.Entrada, m.Pos.XZ) < 50f; Ver.Si(hay, "la Copec está al lado, semilla " + semilla); } return como;
        }
        static void Repartido(Dictionary<string, int> n, int total, float tol) { foreach (KeyValuePair<string, float> k in new Dictionary<string, float> { { "copec", 0.5f }, { "cerca", 0.18f }, { "choque", 0.17f }, { "otro_barrio", 0.1f }, { "se_paso", 0.05f } }) { int c; n.TryGetValue(k.Key, out c); Ver.Cerca(c / (float)total, k.Value, tol, k.Key); } }
        [Prueba] static void UberTeDejaDondeQuiere() { Dictionary<string, int> n = new Dictionary<string, int>(); string[] pide = { "", "mcdo", "portal", "lillo", "cualquier cosa" }; const int total = 300; for (int k = 1; k <= total; k++) { string c = Viajar(k, null, 150f, pide[k % pide.Length], 1f); int v; n.TryGetValue(c, out v); n[c] = v + 1; } Repartido(n, total, 0.075f); }
        [Prueba] static void UberTarifa() { Ver.Si(ModuloUber.Tarifa(0f, Modificador.Nada) == 2 && ModuloUber.Tarifa(260f, Modificador.Nada) == 3 && ModuloUber.Tarifa(1000f, Modificador.Nada) == 6 && ModuloUber.Tarifa(260f, Modificador.UberCaro) == 6, "2 más 1 cada 250 m, y el doble si está caro"); }
        [Prueba] static void UberSeVaSiNadieSube()
        {
            Sala s = ConUber(1, 6); Monito m = s.MonitoDe(0); ModuloUber u = s.Mod<ModuloUber>(); s.Run.Vaca = 1; Ver.Si(!u.Pedir(m, "") && s.Run.Vaca == 1, "sin plata no viene"); s.Run.Vaca = 20; m.Bateria = 2f; Ver.Si(!u.Pedir(m, ""), "sin batería tampoco"); m.Bateria = 50f; Ver.Si(u.Pedir(m, ""), "ahora sí"); int v = s.Run.Vaca; Ver.Si(v < 20 && !u.Pedir(m, "") && s.Run.Vaca == v, "uno a la vez"); Ver.Si(EsperarUber(s, m), "llega");
            int boc = 0; Armar.Correr(s, 35f, () => { if (Hubo(s, TipoEvento.Sonido, "bocina")) boc++; }); Ver.Si(s.Autos.Count == 0 && s.Run.Vaca == v && boc >= 1, "toca bocina, se va y cobra igual"); v = s.Run.Vaca; Ver.Si(u.Pedir(m, "") && u.Pedir(m, "cancelar") && s.Run.Vaca == v - 2, "cancelar cuesta 2"); Armar.Correr(s, 60f); Ver.Si(s.Autos.Count == 0, "y no llega");
        }
        [Prueba] static void ElQuintoSeQuedaAbajo()
        {
            Sala s = ConUber(6, 8); Monito m = s.MonitoDe(0), herido = s.MonitoDe(1); s.Mod<ModuloUber>().Pedir(m, "mcdo"); Ver.Si(EsperarUber(s, m), "llega"); Auto a = s.Autos[0]; for (int i = 2; i < 6; i++) Ir(s, s.MonitoDe(i), a.Pos.X + 60f, a.Pos.Z); s.Mandar(herido, a.Pos.XZ + new V2(2.5f, 0)); s.Danar(herido, null, 500, "x"); s.Mandar(m, a.Pos.XZ + new V2(2, 0)); m.Mov.Estado = Estado.DePie; Apretar(s, 0, Boton.Usar, 0f, Boton.Agachar); Ver.Si(m.Cargando == herido.Id, "lo carga");
            for (int k = 0; k < 3 && m.Mov.Estado != Estado.EnAuto; k++) Mantener(s, 0, 1.4f); Ver.Si(m.Mov.Estado == Estado.EnAuto && herido.Mov.Estado == Estado.EnAuto && herido.Vida > 0f, "suben los dos y el aire lo revive: " + herido.Mov.Estado);
            for (int i = 2; i < 6; i++) s.Mandar(s.MonitoDe(i), a.Pos.XZ + new V2(-2, i * 0.3f)); Apretar(s, 2, Boton.Usar); Apretar(s, 3, Boton.Usar); Ver.Si(a.Extra == 1 && s.MonitoDe(3).Mov.Estado == Estado.EnAuto, "van cuatro"); Apretar(s, 4, Boton.Usar); string aviso = ""; foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Toast && e.Para == 4) aviso = e.Txt;
            Ver.Si(a.Extra == 2 && s.MonitoDe(4).Mov.Estado == Estado.DePie && Hubo(s, TipoEvento.Decir, "Caben cuatro nomás, jefe"), "el quinto no sube y el auto parte"); Ver.Si(aviso.Contains("partió sin ti a McDo"), "le dice para dónde: " + aviso); float v = m.Vida; s.Danar(m, null, 50, "x"); Ver.Si(m.Vida == v, "arriba no le pegan"); Armar.Correr(s, 2f); if (a.Extra == 2) { Apretar(s, 0, Boton.Saltar); Ver.Si(m.Mov.Estado == Estado.Flop, "se puede tirar andando: " + m.Mov.Estado); }
            Armar.Correr(s, 170f); foreach (Monito x in s.Monitos) if (x.Vivo) Ver.Si(Suelto(x), "todos abajo y de pie: " + x.Mov.Estado); Ver.Si(s.Autos.Count == 0, "el auto se fue");
        }
        [Prueba] static void LaMaquinaCedeElAsiento()
        {
            Sala s = Armada(1, 9); Monito m = s.MonitoDe(0); s.Run.Vaca = 30; m.Bateria = 60f; foreach (Objeto o in s.Objetos) o.Borrar = true; ModuloUber u = s.Mod<ModuloUber>(); u.Pedir(m, "mcdo"); Ver.Si(EsperarUber(s, m), "llega"); Auto a = s.Autos[0]; Interactuable p = Punto(s, "uber"); if (p.Segundos > 0f) p.Hacer(m); List<Monito> ia = s.Monitos.FindAll(x => x.Jugador < 0); while (ia.Count < 4) { Monito n = s.NuevoMonito(s.Fichas.Jugables[ia.Count]); ia.Add(n); }
            Ir(s, m, a.Pos.X + 60f, a.Pos.Z); foreach (Monito x in ia) { s.Mandar(x, a.Pos.XZ + new V2(2, 0)); p.Hacer(x); } int sentados = ia.FindAll(x => x.Mov.Estado == Estado.EnAuto).Count; Ver.Si(sentados == 4, "sin jugadores cerca se suben: " + sentados); s.Mandar(m, a.Pos.XZ + new V2(2, 0)); p.Hacer(m); Ver.Si(m.Mov.Estado == Estado.EnAuto && ia.FindAll(x => x.Mov.Estado == Estado.EnAuto).Count == 3 && a.Extra == 1, "uno le cede el cupo");
            Sala t = Armada(1, 9); m = t.MonitoDe(0); t.Run.Vaca = 30; m.Bateria = 60f; t.Mod<ModuloUber>().Pedir(m, "mcdo"); EsperarUber(t, m); a = t.Autos[0]; p = Punto(t, "uber"); if (p.Segundos > 0f) p.Hacer(m); t.Mandar(m, a.Pos.XZ + new V2(2, 0)); ia = t.Monitos.FindAll(x => x.Jugador < 0); while (ia.Count < 4) { Monito n = t.NuevoMonito(t.Fichas.Jugables[ia.Count]); ia.Add(n); } foreach (Monito x in ia) p.Hacer(x); Ver.Si(ia.FindAll(x => x.Mov.Estado == Estado.EnAuto).Count == 3, "con un jugador esperando le guardan el suyo");
        }
        [Prueba] static void ChoqueYEscondite()
        {
            for (int k = 1; k < 60; k++)
            {
                Sala s = ConUber(1, k); s.Fichas.Agregar(new FichaNpc { Id = "chofer_uber", Nombre = "Chofer", Clase = "transporte" }); Monito m = s.MonitoDe(0); s.Mod<ModuloUber>().Pedir(m, "portal"); EsperarUber(s, m); Subirse(s, m); Auto a = s.Autos[0]; for (int i = 0; i < 2200 && a.Extra != 3 && m.Mov.Estado == Estado.EnAuto; i++) { s.Entrada(0, new Entrada()); s.Avanzar(); } if (a.Extra != 3) continue;
                Ver.Si(m.Mov.Estado == Estado.Flop && Hubo(s, TipoEvento.Sonido, "vidrio"), "salen volando"); Armar.Correr(s, 4f); Ver.Si(Suelto(m), "se para"); Npc c = s.Npcs.Find(n => n.Ficha.Id == "chofer_uber"); Ver.Si(c != null, "el chofer se baja"); int globos = 0; Armar.Correr(s, 12f, () => { s.Entrada(0, new Entrada()); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir && e.A == c.Id) globos++; }); Ver.Si(globos >= 3, "y sigue conversando " + globos);
                s.Mandar(m, a.Pos.XZ + new V2(1.5f, 0)); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.EnAuto, "sirve de escondite"); float v = m.Vida; s.Danar(m, Mala(s, m, 2f), 30f, "x"); Ver.Si(m.Vida == v, "ahí no le pegan"); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada())); Armar.Correr(s, 0.3f, () => s.Entrada(0, Armar.Ent(new V2(1, 0)))); Ver.Si(Suelto(m), "sale caminando"); s.Avanzar(); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado != Estado.EnAuto, "no se puede vivir ahí"); Armar.Correr(s, 95f, () => s.Entrada(0, new Entrada())); Ver.Si(s.Autos.Count == 0 && Suelto(m), "después se llevan el auto"); return;
            }
            Ver.Si(false, "ningún choque en 60 viajes");
        }
        [Prueba] static void ElChoferNoSeCalla()
        {
            for (int k = 1; k < 40; k++)
            {
                Sala s = ConUber(1, k); Monito m = s.MonitoDe(0); Ir(s, m, -180, -180); s.Mod<ModuloUber>().Pedir(m, "portal"); EsperarUber(s, m); Subirse(s, m); Apretar(s, 0, Boton.Usar); s.Avanzar(); s.Avanzar(); Auto a = s.Autos[0]; if (V2.Dist(a.Pos.XZ, a.Ruta.Count > 0 ? a.Ruta[0] : a.Pos.XZ) < 200f) continue;
                List<string> dijo = new List<string>(); Action oye = () => { s.Entrada(0, new Entrada()); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir && e.A == a.Id) dijo.Add(e.Txt); }; Armar.Correr(s, 11f, oye); if (a.Extra != 2) continue; int callados = dijo.Count; Ver.Si(callados >= 4 && callados <= 7, "un globo cada 2 a 3 s: " + callados); Ver.Si(dijo.Contains("¿Les molesta la conversación? Ya, sigo"), "pregunta si molesta"); float rapido = a.Rapidez;
                s.Mensaje(0, new MensajeCliente { Tipo = "chat", Txt = "ya po" }); dijo.Clear(); Armar.Correr(s, 2f, oye); if (a.Extra != 2) continue; Ver.Si(a.Rapidez < rapido * 0.85f, "si le contestan maneja más lento " + a.Rapidez + " de " + rapido); s.Run.Vaca = 10; m.Curadera = 90f; s.Aviso("waja", m); Ver.Si(s.Run.Vaca == 7, "la waja se paga"); return;
            }
            Ver.Si(false, "ningún viaje largo");
        }
        [Prueba] static void UberAtropellaSuave()
        {
            Sala s = Armada(2, 6); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); s.Run.Vaca = 30; m.Bateria = 60f; a.VidaMax = a.Vida = 100f; s.Mod<ModuloUber>().Pedir(m, ""); Ir(s, a, 90, -90); bool voló = false, puesto = false; Armar.Correr(s, 50f, () => { Auto u = s.Autos.Count > 0 ? s.Autos[0] : null; if (u != null && u.Extra == 0 && u.Rapidez > 8f && !puesto) { puesto = true; a.Poner(u.Pos + (Mate.Dir(u.Rumbo) * 6f).Con(0f)); a.Mov.Estado = Estado.DePie; } voló |= a.Mov.Estado == Estado.Flop; }); Ver.Si(puesto && voló, "lo bota"); Ver.Si(a.Vida > 99f && Suelto(a), "sin daño y se para");
        }

        // ---------- con el mapa de verdad ----------
        static IMundo real;
        /// <summary>El pueblo real si ya está integrado (módulo mapa + mapa.json); si no, null y la prueba se salta.</summary>
        static IMundo Real()
        {
            if (real != null) return real; Type t = typeof(Sala).Assembly.GetType("Cande.MapaPueblo"); System.Reflection.MethodInfo f = t != null ? t.GetMethod("Leer", new[] { typeof(string) }) : null; if (f == null) return null;
            for (System.IO.DirectoryInfo d = new System.IO.DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent) { string r = System.IO.Path.Combine(d.FullName, "Assets/Candelaria/Resources/Datos/mapa.json"); if (System.IO.File.Exists(r)) return real = (IMundo)f.Invoke(null, new object[] { System.IO.File.ReadAllText(r) }); }
            for (System.IO.DirectoryInfo d = new System.IO.DirectoryInfo(Environment.CurrentDirectory); d != null; d = d.Parent) { string r = System.IO.Path.Combine(d.FullName, "Assets/Candelaria/Resources/Datos/mapa.json"); if (System.IO.File.Exists(r)) return real = (IMundo)f.Invoke(null, new object[] { System.IO.File.ReadAllText(r) }); }
            return null;
        }
        [Prueba] static void UberEnElPueblo() { IMundo w = Real(); if (w == null) { Console.WriteLine("       (sin mapa real todavía)"); return; } Dictionary<string, int> n = new Dictionary<string, int>(); const int total = 80; for (int k = 1; k <= total; k++) { string c = Viajar(k, w, 600f, k % 3 == 0 ? "mcdonalds" : "", 80f); int v; n.TryGetValue(c, out v); n[c] = v + 1; } Repartido(n, total, 0.15f); }
        [Prueba] static void PuestosAlcanzables()
        {
            IMundo w = Real(); if (w == null) return; Sala s = Armada(1, 3, w); s.Avanzar(); List<V2> ruta = new List<V2>(); V2 ini = w.BuscarLugar("candelaria").Entrada; Dictionary<string, int> hay = new Dictionary<string, int>();
            foreach (Interactuable i in s.Interactuables) { int c; hay.TryGetValue(i.Tipo, out c); hay[i.Tipo] = c + 1; if (i.Tipo == "banca" || i.Tipo == "pasar") continue; V2 p = w.Caminable(i.Pos.XZ); Ver.Si(V2.Dist(p, i.Pos.XZ) < i.Radio && w.Ruta(ini, p, ruta, ModoRuta.Calle), i.Tipo + " " + i.LugarId + " inalcanzable en " + i.Pos); }
            foreach (string t in new[] { "tienda", "banca", "pega", "reparto", "apuesta", "cajero", "cargador", "refugio", "recoger" }) Ver.Si(hay.ContainsKey(t), "falta " + t); Console.WriteLine("       " + string.Join(" ", hay));
        }

        // ---------- que nadie quede pegado ----------
        [Prueba] static void NadieQuedaPegado()
        {
            HashSet<Estado> vistos = new HashSet<Estado>(); for (int k = 1; k <= 6; k++)
            {
                Sala s = Armada(8, k * 13, k > 4 ? Real() : null); Azar z = new Azar(k); s.Run.Vaca = 400; Entrada[] e = new Entrada[8]; float[] calma = new float[8]; string[] tipos = { "banca", "banca", "uber", "uber", "refugio", "tienda", "pasar", "recoger", "pega", "apuesta" }, pide = { "completo", "agua", "piscola", "helado", "cura_peste", "chela", "papas" }; foreach (Monito m in s.Monitos) m.VidaMax = m.Vida = 5000f; 
                Armar.Correr(s, 100f, () => { for (int i = 0; i < 8; i++) { Monito m = s.MonitoDe(i); if (m == null) continue; vistos.Add(m.Mov.Estado); if (z.Prob(0.02f)) { string t = z.Uno(tipos); Interactuable p = s.Interactuables.Find(x => x.Tipo == t) ?? z.Uno(s.Interactuables); if (Suelto(m)) s.Mandar(m, p.Pos.XZ + z.EnCirculo(1.2f)); } if (z.Prob(0.2f)) e[i] = new Entrada { Mover = z.Prob(0.4f) ? z.EnCirculo(1f) : new V2(0, 0), Rumbo = z.Entre(-3f, 3f), Botones = (Boton)z.Entre(0, 1024), Casilla = (byte)z.Entre(0, 3) }; if (z.Prob(0.15f)) e[i].Botones |= Boton.Usar; if (z.Prob(0.6f)) e[i].Botones &= ~Boton.Usar; if (z.Prob(0.1f)) e[i].Botones &= ~Boton.Saltar; e[i].Seq++; if (z.Prob(0.01f)) m.Curadera = 90f; if (m.Mov.Estado == Estado.Sentado && calma[i] <= 0f && z.Prob(0.05f)) calma[i] = 20f; calma[i] -= Reglas.Dt; s.Entrada(i, calma[i] > 0f ? new Entrada() : e[i]); if (z.Prob(0.004f)) s.Aviso(z.Prob(0.5f) ? "invita_noche" : "pegar_peste", m); if (z.Prob(0.003f)) { m.Bateria = 90f; s.Mensaje(i, new MensajeCliente { Tipo = "uber", Txt = z.Uno(s.Mundo.Lugares).Id }); } if (z.Prob(0.05f)) s.Mensaje(i, new MensajeCliente { Tipo = "tienda", Txt = z.Uno(pide), A = z.Uno(s.Interactuables).Id }); if (z.Prob(0.05f)) s.Dar(m, z.Uno(CatalogoItems.Todos).Id); if (z.Prob(0.0006f)) s.Danar(m, null, 9999f, "x"); if (m.Mov.Estado == Estado.Caido) { m.TCaido = 60f; if (z.Prob(0.005f)) s.Revivir(m, null, 5000f); } } });
                foreach (Monito m in s.Monitos) if (m.Mov.Estado == Estado.Caido && m.Vivo) s.Revivir(m, null, 100f);
                Armar.Correr(s, 130f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, new Entrada()); foreach (Monito m in s.Monitos) m.TCaido = 60f; }); foreach (Monito m in s.Monitos) if (m.Vivo && m.Mov.Estado != Estado.Caido) Ver.Si(Suelto(m) && m.Mini == "" && (!m.Tiene("quieto") || m.Peste == "ladillas") && (m.CargadoPor == 0 || m.Mov.Estado == Estado.Cargado), "semilla " + k + ": " + m.Ficha.Id + " quedó " + m.Mov.Estado + " " + m.Mini + m.Fuerza("quieto", -1f) + "," + m.CargadoPor + "," + m.Cargando + m.Peste);
                Ver.Si(s.Autos.Count == 0, "sin autos botados: " + s.Autos.Count); Ver.Si(s.Objetos.Count < 250, "sin basura infinita " + s.Objetos.Count);
            }
            foreach (Estado x in new[] { Estado.Flop, Estado.Caido, Estado.Sentado, Estado.Durmiendo, Estado.EnAuto, Estado.Cargado, Estado.Adentro }) Ver.Si(vistos.Contains(x), "la prueba no pasó por " + x);
        }
        [Prueba] static void RevanchaLimpia() { Sala s = Armada(2, 5); s.Run.Vaca = 50; s.MonitoDe(0).Bateria = 80f; s.Mod<ModuloUber>().Pedir(s.MonitoDe(0), ""); s.Aviso("invita_noche", s.MonitoDe(1)); s.Aviso("descuento", null); Armar.Correr(s, 3f); s.Terminar(); s.Empezar(9); while (s.Fase == Fase.Intro) s.Avanzar(); Armar.Correr(s, 60f); Ver.Si(s.Autos.Count == 0, "el uber de la otra run no llega"); foreach (Monito m in s.Monitos) Ver.Si(Suelto(m), "todos sueltos"); }
        [Prueba] static void LugaresBarato() { Sala s = Armada(8, 5); long antes = GC.GetAllocatedBytesForCurrentThread(); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); Armar.Correr(s, 60f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, Armar.Ent(new V2(Mate.Sen(i), Mate.Cos(i)))); }); long porTick = (GC.GetAllocatedBytesForCurrentThread() - antes) / 1800; Ver.Si(w.ElapsedMilliseconds < 1500, "60 s en " + w.ElapsedMilliseconds + " ms"); Ver.Si(porTick < 200, "memoria por tick " + porTick); }
    }
}
