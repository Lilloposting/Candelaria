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
        /// <summary>En las pruebas esperar parado no da sueño extra (eso lo prueba la base).</summary>
        sealed class SinQuieto : Modulo { public override void Tick(float dt) { foreach (Monito m in S.Monitos) m.Quieto = 0f; } }
        static Sala Armada(int jugadores = 1, int semilla = 7, IMundo mundo = null, params string[] fichas)
        {
            Sala s = new Sala(mundo ?? Pueblo(), Fichas(), semilla); s.Con(new ModuloLugares()).Con(new ModuloItems()).Con(new ModuloPestes()).Con(new ModuloUber()).Con(new SinQuieto());
            for (int i = 0; i < jugadores; i++) { s.Entrar("J" + i); if (i < fichas.Length) s.Mensaje(i, new MensajeCliente { Tipo = "elegir", Txt = fichas[i] }); }
            s.Mod<ModuloUber>().CancelaProb = 0f;          // que el conductor cancele lo prueba ElConductorCancela; aquí tiene que llegar
            s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); s.Termino = () => false; foreach (Monito m in s.Monitos) { m.Curadera = 20f; m.Sueno = 0f; s.RepartirCosas(m); } return s;
        }
        const int Mano = Reglas.ManoDer;
        /// <summary>Le pone eso en la mano derecha; vacío = manos libres. El celular, la billetera y las llaves siguen en su lugar.</summary>
        static void EnMano(Monito m, string item, int cuantos = 1) { m.Items[Mano] = item == "" ? null : item; m.Cantidad[Mano] = item == "" ? 0 : cuantos; }
        static void Plata(Monito m, int lucas) { int i = m.CasillaDe(Cosas.Billetera); m.Cantidad[i] = lucas + 1; }
        /// <summary>Deja solo a los jugadores, sin cosas tiradas que molesten.</summary>
        static void Limpio(Sala s) { foreach (Monito m in s.Monitos) if (m.Jugador < 0) s.Matar(m, null, "x"); foreach (Objeto o in s.Objetos) o.Borrar = true; s.Avanzar(); }
        static void Ir(Sala s, Monito m, float x, float z) { s.Mandar(m, new V2(x, z)); }
        static int apreton;
        /// <summary>Aprieta un botón un solo tick y suelta.</summary>
        static void Apretar(Sala s, int slot, Boton b, float rumbo = 0f, Boton junto = Boton.Nada) { s.Entrada(slot, new Entrada { Seq = (ushort)apreton++, Rumbo = rumbo, Botones = junto, Casilla = Mano }); s.Avanzar(); s.Entrada(slot, new Entrada { Seq = (ushort)apreton++, Rumbo = rumbo, Botones = b | junto, Casilla = Mano }); s.Avanzar(); }
        static void Mantener(Sala s, int slot, float seg) { s.Entrada(slot, new Entrada()); s.Avanzar(); Armar.Correr(s, seg, () => s.Entrada(slot, new Entrada { Botones = Boton.Usar })); s.Entrada(slot, new Entrada()); s.Avanzar(); }
        static void Usar(Sala s, Monito m, string item, int cuantos = 1) { s.RepartirCosas(m); EnMano(m, item, cuantos); Apretar(s, m.Jugador, Boton.Item, m.Rumbo); }
        static bool Hubo(Sala s, TipoEvento t, string txt = null) { foreach (Evento e in s.Eventos) if (e.Tipo == t && (txt == null || e.Txt == txt)) return true; return false; }
        static Interactuable Punto(Sala s, string tipo, string lugar = null) { foreach (Interactuable i in s.Interactuables) if (i.Tipo == tipo && (lugar == null || i.LugarId == lugar)) return i; return null; }
        /// <summary>Una banca normal, no la banquita de Abdo.</summary>
        static Interactuable Banca(Sala s) { return s.Interactuables.FindLast(i => i.Tipo == "banca"); }
        static Npc Mala(Sala s, Monito cerca, float d, string id = "vieja_en_bata") { Npc n = s.CrearNpc(id, cerca.Pos.XZ + new V2(0, d)); return n; }
        static bool Suelto(Monito m) { Estado e = m.Mov.Estado; return e == Estado.DePie || e == Estado.Aire; }

        // ---------- catálogo ----------
        [Prueba] static void CatalogoCompleto()
        {
            HashSet<string> v = new HashSet<string>(); foreach (ItemInfo i in CatalogoItems.Todos) { Ver.Si(v.Add(i.Id), "id repetido " + i.Id); Ver.Si(i.Nombre != "" && i.Efecto != "" && i.Icono != "" && i.Tipo != "" && i.Usos > 0, "ficha completa " + i.Id); Ver.Si(CatalogoItems.DeVariante(CatalogoItems.Variante(i.Id)) == i, "variante " + i.Id); }
            foreach (string id in "completo hamburguesa papas agua bebida cafe piscola chela monster helado pan_con_queso cargador curita antibiotico llaves linterna_buena bocina petardo hielo pano cono celular_robado parlante donuts".Split(' ')) Ver.Si(v.Contains(id), "falta " + id);
            Ver.Si(CatalogoItems.Todos.Length < 255, "cabe en un byte"); foreach (string id in Ids) Ver.Si(CatalogoItems.Inicial(id) != null, "sin item inicial " + id);
            Ver.Si(CatalogoItems.Normal("Paño") == "pano" && CatalogoItems.Normal("Café") == "cafe" && CatalogoItems.Normal("pan con queso") == "pan_con_queso" && CatalogoItems.Buscar("nada de nada") == null, "perdona tildes");
            MundoPlano w = Pueblo(); foreach (string id in new[] { "copec_pronto", "farmacia", "mcdo", "flannerys", "portal", "liquidos", "copec_trapenses" }) { List<Oferta> o = CartaLugares.Ofertas(id, w, 7, 4.2f); Ver.Si(o.Count > 1, "vende algo " + id); foreach (Oferta x in o) Ver.Si(x.Precio > 0, id + " regala " + x.Item.Id); } Ver.Si(CartaLugares.Ofertas("no_existe", w, 7, 4.2f).Count == 0, "lo que no existe no vende");
        }

        // ---------- plata y tiendas ----------
        [Prueba] static void CompraConYSinPlata()
        {
            Sala s = Armada(); Limpio(s); Monito m = s.MonitoDe(0); Interactuable t = Punto(s, "tienda", "copec_pronto"); Ver.Si(t != null, "la Copec vende"); Ir(s, m, t.Pos.X, t.Pos.Z);
            Apretar(s, 0, Boton.Usar); Evento ev = s.Eventos.Find(e => e.Tipo == TipoEvento.Tienda); Ver.Si(ev.Txt == "copec_pronto" && ev.A == t.Id && ev.Para == 0, "abre la tienda solo al que apretó");
            string compro = ""; s.AlAviso += (c, q, x) => { if (c == "compro") compro = x; }; void Pide(string item) { s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = item, A = t.Id }); }
            int precio = CatalogoItems.Buscar("completo").Precio; Pide("completo"); Ver.Si(!m.TieneItem("completo"), "sin plata no hay completo"); Plata(m, precio); Pide("completo"); Ver.Si(m.Items[Mano] == "completo" && m.Plata == 0 && compro == "completo" && m.Compras == 1 && m.Paradas.Contains("copec_pronto"), "compra, paga y cuenta como parada");
            Plata(m, 50); Pide("agua"); Ver.Si(m.Plata == 50 && !m.TieneItem("agua"), "con las manos llenas no cobra"); EnMano(m, ""); Pide("parlante"); Ver.Si(!m.TieneItem("parlante") && m.Plata == 50, "no vende lo que no tiene");
            m.Items[0] = null; m.Cantidad[0] = 0; Pide("agua"); Ver.Si(!m.TieneItem("agua"), "sin billetera no paga"); s.RepartirCosas(m); Plata(m, 50); Ir(s, m, 0, -100); Pide("agua"); Ver.Si(m.Plata == 50 && !m.TieneItem("agua"), "de lejos no se compra");
            Ver.Si(CatalogoItems.PrecioPara(4, 20f) == 4 && CatalogoItems.PrecioPara(4, 40f) == 3 && CatalogoItems.PrecioPara(1, 40f) == 1, "al entonado le rebajan");
        }
        [Prueba] static void DescuentoDePedro() { Sala s = Armada(1, 3, null, "pedro"); Limpio(s); Monito m = s.MonitoDe(0); Interactuable t = Punto(s, "tienda", "copec_pronto"); Ir(s, m, t.Pos.X, t.Pos.Z); Usar(s, m, "servilleta_dato"); Plata(m, 10); for (int i = 0; i < 2; i++) { EnMano(m, ""); s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "completo", A = t.Id }); Ver.Si(m.Plata == (i == 0 ? 8 : 4), "a mitad de precio una sola vez, quedan " + m.Plata); } }
        [Prueba] static void RobarOPreso()
        {
            int solo = 0, con = 0; const int n = 300; for (int k = 1; k <= n; k++) for (int j = 0; j < 2; j++)
                {
                    Sala s = Armada(2, k); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Interactuable t = Punto(s, "tienda", "copec_pronto"); Ir(s, m, t.Pos.X, t.Pos.Z); Ir(s, a, t.Pos.X + (j == 0 ? 60f : 2f), t.Pos.Z); s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "robar:monster", A = t.Id });
                    bool preso = m.Llego && m.Donde == "preso"; Ver.Si(preso != m.TieneItem("monster") && m.Plata == 0, "o se lo lleva o lo pillan"); if (preso) { Ver.Si(s.MonitoDe(0).Fantasma, "preso queda de fantasma"); if (j == 0) solo++; else con++; }
                }
            Ver.Cerca(solo / (float)n, 0.27f, 0.07f, "solo y sin que nadie mire"); Ver.Cerca(con / (float)n, 0.12f, 0.06f, "con un amigo distrayendo");
        }
        [Prueba] static void GanarLucas()
        {
            for (int k = 1; k <= 12; k++) { Sala x = Armada(2, k); int suma = 0; foreach (Objeto j in x.Objetos) if (j.Item == Cosas.Lucas) { Ver.Si(j.Cantidad >= 1 && j.Cantidad <= 3, "montoncito de " + j.Cantidad); suma += j.Cantidad; } Ver.Si(suma >= 10 && suma <= 16, "10 a 16 lucas en la calle: " + suma); foreach (Monito y in x.Monitos) Ver.Si(y.Plata == 0, "nadie sale con plata"); }
            Sala s = Armada(2, 5); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Objeto o = s.CrearObjeto(TipoObjeto.Item, m.Pos + new V3(0, 0, 3), -1f, 0, "lucas"); o.Cantidad = 5; Armar.Correr(s, 1f); Ver.Si(m.Plata == 0, "de lejos no"); Ir(s, m, o.Pos.X, o.Pos.Z); s.Avanzar(); s.Avanzar(); Ver.Si(m.Plata == 5 && !s.Objetos.Contains(o), "pasa por encima y va a la billetera");
            Ir(s, a, m.Pos.X + 1f, m.Pos.Z); s.Mensaje(0, new MensajeCliente { Tipo = "pasar_plata", A = a.Id, N = 2 }); Ver.Si(m.Plata == 3 && a.Plata == 2, "le pasa plata al amigo"); m.Items[0] = "curita"; m.Cantidad[0] = 1; EnMano(m, "completo"); o = s.CrearObjeto(TipoObjeto.Item, m.Pos, -1f, 0, "lucas"); Ir(s, a, 80, 80); Armar.Correr(s, 1.5f); Ver.Si(m.Plata == 0 && s.Objetos.Contains(o), "sin billetera y con las manos llenas, ahí queda"); o.Borrar = true; s.RepartirCosas(m);
            Interactuable p = Punto(s, "pega"); Ir(s, m, p.Pos.X, p.Pos.Z); s.Avanzar(); Ver.Si(p.Texto(m) == null, "la pega al lado de la disco espera a que el grupo se vaya"); Armar.Correr(s, Reglas.SalidaQuieta); Ir(s, m, p.Pos.X, p.Pos.Z); Mantener(s, 0, p.Segundos + 0.3f); Ver.Si(m.Plata >= 1 && m.Plata <= 2, "la pega paga"); int v = m.Plata; Mantener(s, 0, p.Segundos + 0.3f); Ver.Si(m.Plata == v, "no se puede repetir al tiro");
            int gane = 0, tiros = 0; for (int i = 1; i <= 6; i++) { Sala x = Armada(1, i); Limpio(x); Monito y = x.MonitoDe(0); Interactuable q = Punto(x, "apuesta"); Ir(x, y, q.Pos.X, q.Pos.Z); for (int j = 0; j < 12; j++) { Plata(y, 20); Mantener(x, 0, 1.7f); Ver.Si(y.Plata == 18 || y.Plata == 22 || y.Plata == 20, "cachipún " + y.Plata); if (y.Plata != 20) tiros++; if (y.Plata == 22) gane++; Armar.Correr(x, 2f); } } Ver.Si(tiros > 30 && gane > tiros * 0.3f && gane < tiros * 0.72f, "se gana la mitad: " + gane + "/" + tiros);
            Interactuable c = Punto(s, "cajero"); Ir(s, m, c.Pos.X, c.Pos.Z); v = m.Plata; Mantener(s, 0, 2.8f); Ver.Si(m.Plata - v <= 3, "el cajero no es un banco"); v = m.Plata; Mantener(s, 0, 2.8f); Ver.Si(m.Plata == v, "una vez por persona");
        }
        [Prueba] static void PedidoYCargador()
        {
            Sala s = Armada(1, 5); Limpio(s); Monito m = s.MonitoDe(0); Interactuable e0 = Punto(s, "reparto"); Ver.Si(e0 != null, "hay pedidos"); Ir(s, m, e0.Pos.X, e0.Pos.Z); string app = null; s.Entrada(0, new Entrada()); s.Avanzar(); Armar.Correr(s, 1.2f, () => { s.Entrada(0, new Entrada { Botones = Boton.Usar }); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Telefono) app = e.Txt; }); Ver.Si(app != null && app.StartsWith("Reparto|"), "le llega el pedido: " + app); string a = app.Split('|')[1]; foreach (Lugar l in s.Mundo.Lugares) if (l.Nombre == a) Ir(s, m, l.Entrada.X, l.Entrada.Z); s.Avanzar(); Ver.Si(m.Plata >= 2, "al llegar le pagan");
            Interactuable c = Punto(s, "cargador"); Ver.Si(c != null, "la Copec tiene enchufe"); Ir(s, m, c.Pos.X, c.Pos.Z); m.Bateria = 10f; Mantener(s, 0, 4.4f); Ver.Cerca(m.Bateria, 55f, 1.5f, "batería"); m.Items[Reglas.ManoIzq] = null; m.Bateria = 10f; Armar.Correr(s, 16f); Ver.Si(m.Aviso != "Enchufar el celular", "sin celular no hay qué enchufar");
        }

        // ---------- items ----------
        [Prueba] static void CadaItemHaceLoSuyo()
        {
            Sala s = Armada(2, 9, null, "maluk", "tfer"); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); void Lejos() { Ir(s, m, 0, -100); Ir(s, a, 0, -160); m.Mov.Rumbo = 0f; m.Vida = 20f; m.Curadera = 50f; m.Mov.Pila = 10f; m.Mov.EsperaPila = 5f; m.Efectos.Clear(); a.Efectos.Clear(); foreach (Npc n in s.Npcs) n.Borrar = true; foreach (Objeto o in s.Objetos) o.Borrar = true; s.Avanzar(); }
            void Come(string id, float vida, float cur, float pila) { Lejos(); m.Vida = 20f; m.Curadera = 50f; m.Mov.Pila = 10f; m.Mov.EsperaPila = 5f; Usar(s, m, id); Ver.Cerca(m.Vida, 20f + vida, 0.5f, id + " vida"); Ver.Cerca(m.Curadera, 50f + cur, 0.6f, id + " curadera"); Ver.Cerca(m.Mov.Pila, 10f + pila, 1.5f, id + " pila"); Ver.Si(!m.TieneItem(id), id + " se gasta"); }
            Come("completo", 30, -12, 0); Come("hamburguesa", 40, 0, 0); Come("papas", 18, 0, 0); Come("agua", 0, -25, 0); Come("bebida", 0, 0, 40); Come("cafe", 0, -10, 60); Come("piscola", 0, 25, 0); Ver.Si(m.Tiene("valiente"), "piscola da valentía"); Come("chela", 10, 12, 0); Come("helado", 12, 0, 0); Come("pan_con_queso", 15, 0, 15); Come("curita", 25, 0, 0);
            Come("tropical_gin", 0, 10, 40); Come("mayo_casera", 20, 0, 0); Come("barrita_proteina", 10, 0, 25); Come("piscola_hora_media", 0, 14, 40); Come("chelas_comunitarias", 0, 8, 20); Come("snack_gringo", 15, 0, 0); Come("turbo_tasty", 60, 0, 0); Come("suero", 25, -36, 0); Come("ron", 0, 32, 0); Come("calamar_frito", 35, 0, 0); Come("agua_litro_medio", 0, -25, 0);
            Lejos(); Usar(s, m, "promo"); foreach (string it in new[] { "piscola", "bebida", "hielo" }) Ver.Si(m.TieneItem(it) || s.Objetos.Exists(o => o.Item == it), "la promo trae " + it); Ver.Si(!m.TieneItem("promo"), "la promo se abre"); Lejos(); Ir(s, a, 0, -98); EnMano(a, ""); Usar(s, m, "six_pack"); s.Avanzar(); Ver.Si(a.TieneItem("chela") && (m.TieneItem("chela") || s.Objetos.Exists(o => o.Item == "chela")), "el six pack se reparte"); EnMano(a, "");
            Lejos(); m.Vida = 100f; Npc v = Mala(s, m, 10f); void Pega(float espera, string que) { m.Vida = 100f; m.VidaMax = 100f; m.SinDano = 0f; s.Danar(m, v, 20f, "x"); Ver.Cerca(100f - m.Vida, espera, 0.1f, que); }
            Pega(20f, "sin nada"); m.Poner("valiente", 5f); Pega(15f, "valiente aguanta más"); m.Sacar("valiente"); m.Curadera = 60f; Pega(16f, "prendido le duele menos (lo pone la base, una sola vez)"); m.Curadera = 50f; Usar(s, m, "cono"); Ver.Si(m.Tiene("cono"), "se lo pone"); Pega(0f, "el cono aguanta uno"); m.Sacar("escudo"); Pega(20f, "pero uno solo"); m.Poner("cono", 900f, 2f); Pega(0f, "con fuerza 2 aguanta dos"); m.Sacar("escudo"); Pega(0f, "el segundo"); m.Sacar("escudo"); Pega(20f, "y no tres"); EnMano(m, "cabezal_usado"); Pega(0f, "el cabezal también"); Ver.Si(!m.TieneItem("cabezal_usado"), "y se rompe");
            Lejos(); Usar(s, m, "monster"); Ver.Si(m.Tiene("pila_infinita") && m.Mov.Pila > 99f, "monster"); Armar.Correr(s, 8.2f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Mov.Pila < 10f && m.Tiene("lento"), "y después fundido"); Lejos(); m.Sueno = 60f; Usar(s, m, "cafe"); Ver.Cerca(m.Sueno, 30f, 0.5f, "el café despabila"); m.Sueno = 60f; Usar(s, m, "monster"); Ver.Cerca(m.Sueno, 25f, 0.5f, "el monster más"); m.Vida = 20f; m.Poner("bajon", 5f, 1.6f); Usar(s, m, "completo"); Ver.Cerca(m.Vida, 68f, 0.5f, "volado, la comida cura 60% más"); m.Vida = 20f; Usar(s, m, "completo"); Ver.Si(m.Vida > 60f, "y le dura"); m.Vida = 20f; m.Sacar("bajon"); m.Poner("bajon", 60f, 1.4f); m.Poner("aderezo", 60f, 8f); Usar(s, m, "completo"); Ver.Cerca(m.Vida, 70f, 0.5f, "con cheddar y orégano"); Usar(s, m, "completo"); Ver.Cerca(m.Vida, 100f, 0.5f, "pero solo una comida"); Lejos(); m.Bateria = 10f; Usar(s, m, "cargador"); Ver.Cerca(m.Bateria, 55f, 1f, "cargador");
            Lejos(); Usar(s, m, "papas_mayo"); Armar.Correr(s, 3.2f); Ver.Cerca(m.Vida, 55f, 2f, "papas mayo de a poco");
            Lejos(); v = Mala(s, m, 3f); Usar(s, m, "aire_comprimido"); Armar.Correr(s, 0.5f, () => s.MoverNpc(v, new V2(0, 0), 3f)); Ver.Si(v.Pos.Z - m.Pos.Z > 5.5f, "la empuja " + (v.Pos.Z - m.Pos.Z)); Lejos(); v = Mala(s, m, 4f); Usar(s, m, "bocina"); Ver.Si(v.Tiene("aturdido") && v.Tiene("lento"), "bocina espanta");
            foreach (string it in new[] { "guion_abejas", "excusas" }) { Lejos(); v = Mala(s, m, 3f); Usar(s, m, it); Ver.Si(v.Tiene("aturdido"), it); } foreach (string it in new[] { "audifonos", "pinganillo" }) { Lejos(); v = Mala(s, m, 12f); Usar(s, m, it); Ver.Si(Hubo(s, TipoEvento.Toast), it + " avisa"); }
            Lejos(); v = Mala(s, m, 4f); Usar(s, m, "linterna_buena"); Ver.Si(v.Tiene("aturdido") && m.TieneItem("linterna_buena"), "encandila y no se gasta"); m.Linterna = true; m.Bateria = 50f; Armar.Correr(s, 5f); Ver.Si(m.Bateria > 49.5f, "no gasta batería " + m.Bateria);
            foreach (string it in new[] { "boleta", "plumon" }) { Lejos(); v = Mala(s, m, 3f, "pacos"); Usar(s, m, it); Ver.Si(m.Tiene("pase"), it); } Lejos(); Usar(s, m, "live_location"); Ver.Si(a.Tiene("marcada"), "live location"); Lejos(); Usar(s, m, "link_reu"); Ver.Si(m.Tiene("reu") && Hubo(s, TipoEvento.Telefono), "link de la reu"); Armar.Correr(s, 1f, () => s.Entrada(1, Armar.Ent(new V2(0, 1)))); Ver.Si(a.Tiene("rapido"), "corren hacia él"); Armar.Correr(s, 1f, () => s.Entrada(1, Armar.Ent(new V2(0, -1)))); Ver.Si(!a.Tiene("rapido"), "y para el otro lado no");
            Lejos(); Ir(s, a, 0, -98); a.Recarga = 30f; Usar(s, m, "cables"); Ver.Cerca(a.Recarga, 10f, 0.3f, "cables"); Lejos(); float z = m.Pos.Z; Usar(s, m, "notebook"); Armar.Correr(s, 1.6f, () => s.Entrada(0, new Entrada())); Ver.Cerca(m.Pos.Z - z, 12f, 3.5f, "notebook");
            Lejos(); s.CrearObjeto(TipoObjeto.Aceite, m.Pos + new V3(3, 0, 0)); s.CrearObjeto(TipoObjeto.Charco, m.Pos + new V3(0, 0, -3)); Usar(s, m, "pano"); s.Avanzar(); Ver.Si(s.Objetos.Count == 0, "el paño limpia");
        }
        [Prueba] static void NadaSeGastaDeMas() { Sala s = Armada(1, 4); Limpio(s); Monito m = s.MonitoDe(0); Ir(s, m, 0, -100); m.Vida = m.VidaMax; m.Bateria = 100f; foreach (string it in new[] { "antibiotico", "curita", "cargador", "billetera:abdo", "llaves:abdo", "aire_comprimido", "cabezal_usado", "boleta", "excusas", "guion_abejas", "calamar_frito", "cables", "audifonos" }) { Usar(s, m, it); Ver.Si(m.TieneItem(it) && Hubo(s, TipoEvento.Toast) && !Hubo(s, TipoEvento.Item), it + " no se gasta y avisa"); } }
        [Prueba] static void ComparteConElAmigo() { Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Ir(s, m, 0, -100); Ir(s, a, 0, -98); a.Vida = m.Vida = 50f; Usar(s, m, "papas"); Ver.Cerca(a.Vida, 68f, 0.5f, "las papas se comparten"); Usar(s, m, "chelas_comunitarias", 6); Ver.Si(m.Cantidad[Mano] == 4, "salieron dos chelas, quedan " + m.Cantidad[Mano]); }
        [Prueba] static void RecogerBotarPasar()
        {
            Sala s = Armada(2, 4, null, "ian", "abdo"); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Ir(s, m, 0, -100); Ir(s, a, 0, -140); EnMano(m, "agua", 2); Apretar(s, 0, Boton.Botar); Ver.Si(!m.TieneItem("agua") && s.Objetos.Count == 1, "lo bota"); s.Avanzar(); Ver.Si(m.Aviso == "Recoger agüita" && CatalogoItems.DeVariante(s.Objetos[0].Extra).Id == "agua", "se ve qué es: " + m.Aviso);
            Apretar(s, 0, Boton.Usar); s.Avanzar(); Ver.Si(m.Cantidad[Mano] == 2 && s.Objetos.Count == 0, "lo recoge"); s.CrearObjeto(TipoObjeto.Item, m.Pos, -1f, 0, "Café"); s.Avanzar(); Apretar(s, 0, Boton.Usar); s.Avanzar(); Ver.Si(m.TieneItem("cafe") && !m.TieneItem("agua") && s.Objetos.Count == 1 && s.Objetos[0].Cantidad == 2, "manos llenas: cambia lo de la mano"); s.Objetos[0].Borrar = true;
            Ir(s, a, 0.8f, -100); s.Avanzar(); s.Avanzar(); Ver.Si(!m.Aviso.StartsWith("Pasarle"), "recién salidos de la disco no se ofrece pasar: " + m.Aviso); Armar.Correr(s, Reglas.SalidaCalma); Ir(s, a, 0.8f, -100); s.Avanzar(); s.Avanzar(); Ver.Si(m.Aviso.StartsWith("Pasarle café sin azúcar"), "ofrece pasar: " + m.Aviso); Apretar(s, 0, Boton.Usar); Ver.Si(a.TieneItem("cafe") && !m.TieneItem("cafe"), "se lo pasa");
            EnMano(a, ""); m.Items[0] = null; EnMano(m, "billetera:ian", 8); Ver.Si(m.Plata == 7, "siete lucas"); Apretar(s, 0, Boton.Usar); Ver.Si(a.Plata == 7 && m.Plata == 0 && a.TieneItem("billetera:ian"), "la billetera va con su plata"); s.AlSuelo(a, Mano); Ir(s, m, 40, 0); Objeto b = s.Objetos.Find(o => o.Item == "billetera:ian"); Ir(s, a, b.Pos.X, b.Pos.Z); s.Avanzar(); s.Avanzar(); Ver.Si(a.Aviso == "Recoger billetera de ian (7 lucas)" && b.Es(Marca.Brillo), "dice de quién es: " + a.Aviso);
            Ir(s, a, 60, 0); Npc v = Mala(s, a, 3f); v.Poner(b.Pos); Armar.Correr(s, 55f); Ver.Si(!b.Borrar, "un minuto la respetan"); Armar.Correr(s, 60f); Ver.Si(b.Borrar, "después se la lleva cualquiera");
            s.RepartirCosas(m); EnMano(m, "curita"); m.Items[1] = null; m.Cantidad[1] = 0; s.Mensaje(0, new MensajeCliente { Tipo = "guardar", A = Mano }); Ver.Si(m.Items[1] == "curita" && m.Items[Mano] == null, "la curita va al bolsillo");
        }
        [Prueba] static void LanzarCosas()
        {
            Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); void Tira(string it, float seg) { s.RepartirCosas(m); EnMano(m, it); Apretar(s, 0, Boton.Lanzar); Armar.Correr(s, seg, () => s.Entrada(0, new Entrada())); } string ruido = ""; s.AlAviso += (c, q, x) => { if (c == "ruido") ruido = x; };
            Ir(s, m, 0, -100); Ir(s, a, 50, -93); Plata(m, 6); EnMano(m, m.Items[0], 7); m.Items[0] = null; m.Cantidad[0] = 0; Apretar(s, 0, Boton.Lanzar); Armar.Correr(s, 2f, () => s.Entrada(0, new Entrada())); Ver.Si(!m.TieneBilletera && s.Objetos.Count == 1 && s.Objetos[0].Cantidad == 7, "la billetera vuela con la plata adentro"); s.Objetos[0].Borrar = true;
            Ir(s, m, 0, -100); Ir(s, a, 0, -93); Tira("agua", 1.5f); Ver.Si(a.TieneItem("agua") && !m.TieneItem("agua"), "el amigo la cacha"); Ir(s, a, 50, -93); Tira("agua", 2f); Ver.Si(s.Objetos.Count == 1 && s.Objetos[0].Tipo == TipoObjeto.Item && s.Objetos[0].Pos.Z > -94f, "queda en el suelo, lejos"); s.Objetos[0].Borrar = true;
            Npc v = Mala(s, m, 6f); float vida = v.Vida; Tira("piscola", 1f); Ver.Si(v.Vida < vida && s.Objetos.Count == 0, "un piscolazo duele y se quiebra"); v.Efectos.Clear(); Tira("petardo", 0.2f); Ir(s, m, 0, -110); v.Poner(new V3(0, 0, -93)); Armar.Correr(s, 2.5f); Ver.Si(v.Tiene("aturdido") && ruido == "50" && s.Objetos.Count == 0, "revienta el petardo");
            Ir(s, m, 0, -100); v.Efectos.Clear(); v.Poner(new V3(0, 0, -91)); v.Mov.Estado = Estado.DePie; Tira("parlante", 2f); Armar.Correr(s, 1f); Ver.Si(v.Tiene("bailando") && ruido == "35", "la pone a bailar"); Armar.Correr(s, 16f); Ver.Si(!v.Tiene("bailando") && s.Objetos.Count == 0, "y después para");
            v.Borrar = true; Tira("celular_robado", 3f); Ver.Si(ruido == "30", "suena el celular"); Tira("hielo", 1.5f); Objeto h = s.Objetos.Find(o => o.Item == "hielo"); Ver.Si(h != null && h.Tipo == TipoObjeto.Charco, "hielo en el suelo"); a.Poner(h.Pos); s.Avanzar(); s.Avanzar(); Ver.Si(a.Tiene("resbala"), "resbala"); a.Poner(new V3(60, 0, 0)); Npc p = s.CrearNpc("pacos", new V2(0, -86)); Tira("donuts", 2.5f); Ver.Si(p != null && s.Objetos.Exists(o => o.Tipo == TipoObjeto.Donuts), "las donuts quedan para los pacos"); Tira("aceite_oliva", 2.5f); Ver.Si(s.Objetos.Exists(o => o.Tipo == TipoObjeto.Aceite), "aceite"); Tira("piscina_cheddar", 2.5f); Objeto ch = s.Objetos.Find(o => o.Item == "piscina_cheddar"); a.Poner(ch.Pos); a.Mov.Estado = Estado.DePie; s.Avanzar(); s.Avanzar(); Ver.Si(a.Tiene("lento"), "el cheddar se pega"); a.Poner(new V3(60, 0, 0)); Tira("pelota_rugby", 3f); Ver.Si(s.Objetos.Exists(o => o.Item == "pelota_rugby" && o.Tipo == TipoObjeto.Item), "la pelota se puede recoger");
        }
        [Prueba] static void SeTeCaeElHelado()
        {
            int cayo = 0; for (int k = 1; k <= 8; k++) { Sala x = Armada(1, k); Limpio(x); Monito y = x.MonitoDe(0); EnMano(y, "helado"); Armar.Correr(x, 10f, () => { y.Mov.Pila = 100f; x.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr)); }); if (!y.TieneItem("helado")) cayo++; } Ver.Si(cayo >= 4, "corriendo se cae: " + cayo + "/8"); { Sala x = Armada(1, 2); Limpio(x); Monito y = x.MonitoDe(0); EnMano(y, "helado"); Armar.Correr(x, 15f, () => x.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(y.TieneItem("helado"), "caminando no"); }
            Sala s = Armada(8, 3, null, "lillo", "tfer", "tala", "ian", "tuto", "kevin", "pascal", "maluk"); foreach (Objeto o in s.Objetos) o.Borrar = true; s.Avanzar(); for (int i = 0; i < 8; i++) Ir(s, s.MonitoDe(i), i * 1.2f, -100); Monito m = s.MonitoDe(0); EnMano(m, "helado"); s.Flop(m, new V3(0, 2, 0), 1f); List<int> hablo = new List<int>(); Armar.Correr(s, 9f, () => { foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir) hablo.Add(e.A); });
            for (int i = 1; i < 8; i++) Ver.Si(hablo.Contains(s.MonitoDe(i).Id), s.MonitoDe(i).Ficha.Id + " reacciona"); Ver.Si(m.TieneItem("helado"), "Tfer le dio el suyo"); Ver.Si(s.MonitoDe(3).TieneItem("helado"), "Ian tiene helados gratis"); int tirados = s.Objetos.FindAll(o => o.Tipo == TipoObjeto.Helado).Count; Ver.Si(tirados == 2, "Tala se comió el del piso; quedan los de Tuto y Pascal: " + tirados); Armar.Correr(s, 20f); Ver.Si(m.Cantidad[m.CasillaDe("helado")] == 2, "y llega el de USA");
        }

        // ---------- pestes ----------
        [Prueba] static void PesteYCura()
        {
            foreach (string p in ModuloPestes.Todas)
            {
                Sala s = Armada(1, 11); Limpio(s); Monito m = s.MonitoDe(0); Ir(s, m, 0, -100); s.Aviso("pegar_peste", m, p); Ver.Si(m.Peste == p && Hubo(s, TipoEvento.Peste, p), "se pega " + p); int quieto = 0, gritos = 0; float maxPila = 0f; int botado = 0; s.AlAviso += (c, q, x) => { if (c == "ruido") gritos++; };
                Armar.Correr(s, 90f, () => { s.Entrada(0, new Entrada()); if (m.Tiene("quieto")) quieto++; maxPila = Math.Max(maxPila, m.Mov.Pila); if (!m.TieneItem("agua")) { botado++; EnMano(m, "agua"); } m.Sueno = 0f; }); if (p == "ladillas") Ver.Si(quieto > 100 && botado > 2, "se rasca y se le caen cosas " + quieto + " " + botado); if (p == "gonorrea") Ver.Si(gritos >= 4, "arde " + gritos);
                Ver.Si(m.Peste == p, "sola no se quita"); Interactuable f = Punto(s, "tienda", "farmacia"); Ir(s, m, f.Pos.X, f.Pos.Z); s.RepartirCosas(m); s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "cura_peste", A = f.Id }); Ver.Si(m.Peste == p, "gratis no"); Plata(m, 10); s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "cura_peste", A = f.Id }); Ver.Si(m.Peste == "" && m.Plata == 7 && Hubo(s, TipoEvento.Peste, p), "la doctora la cura"); s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "cura_peste", A = f.Id }); Ver.Si(m.Plata == 7, "sano no paga");
                s.Aviso("pegar_peste", m); Ver.Si(m.Peste != "", "al azar"); Usar(s, m, "antibiotico"); Ver.Si(m.Peste == "" && !m.TieneItem("antibiotico"), "o el antibiótico");
            }
        }
        sealed class PoderFalso : Modulo { public int N; public override bool UsarPoder(Monito m) { N++; return true; } }
        [Prueba] static void SifilisAlReves() { Sala s = Armada(1, 11); PoderFalso p = new PoderFalso(); s.Con(p); Limpio(s); Monito m = s.MonitoDe(0); m.Ficha.PoderRecarga = 0.1f; s.Aviso("pegar_peste", m, "sifilis"); for (int i = 0; i < 300; i++) { m.PesteT = 99f; m.Mov.Estado = Estado.DePie; m.Recarga = 0f; m.Curadera = 0f; m.Sueno = 0f; Apretar(s, 0, Boton.Poder); } Ver.Cerca(p.N / 300f, 1f - ModuloPestes.AlReves, 0.08f, "a veces sale bien"); s.Aviso("curar_peste", m); p.N = 0; for (int i = 0; i < 50; i++) { m.Mov.Estado = Estado.DePie; m.Recarga = 0f; Apretar(s, 0, Boton.Poder); } Ver.Si(p.N == 50, "sano siempre sale bien"); }

        // ---------- descansar ----------
        [Prueba] static void BancaDescansa()
        {
            Sala s = Armada(2, 4); Limpio(s); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Interactuable b = Banca(s); Ir(s, m, b.Pos.X, b.Pos.Z + 1f); Ir(s, a, b.Pos.X + 1f, b.Pos.Z + 1f); m.Mov.Pila = 0f; m.Vida = 50f; m.Curadera = 60f; Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Sentado && m.Paradas.Contains("banca"), "se sienta"); Armar.Correr(s, 4f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Mov.Pila > 95f && m.Vida > 54f && m.Curadera < 56f, "descansa");
            Armar.Correr(s, 0.3f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(Suelto(m), "se para caminando"); Ir(s, m, b.Pos.X, b.Pos.Z + 1f); Apretar(s, 0, Boton.Usar); s.Danar(m, Mala(s, m, 5f), 5f, "x"); Ver.Si(Suelto(m), "un golpe lo para"); Apretar(s, 0, Boton.Usar); Apretar(s, 1, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Sentado && a.Mov.Estado == Estado.Sentado && V3.Dist(m.Mov.Pos, a.Mov.Pos) > 0.6f, "caben dos"); Apretar(s, 1, Boton.Usar); Ver.Si(Suelto(a), "E también para");
            m.Sueno = 0f; Armar.Correr(s, 14f, () => { s.Entrada(0, new Entrada()); s.Entrada(1, new Entrada()); }); Ver.Si(m.Mov.Estado == Estado.Sentado, "sin sueño ni paradas no se duerme"); m.Sueno = 50f; Armar.Correr(s, 0.2f); Ver.Si(m.Mov.Estado == Estado.Durmiendo && !m.Llego, "con sueño cabecea: " + m.Mov.Estado); Ir(s, a, b.Pos.X, b.Pos.Z + 1f); Mantener(s, 1, 3f); s.Avanzar(); Ver.Si(Suelto(m) && V3.Dist(m.Pos, b.Pos) < 2.5f && V3.Dist(m.Pos, b.Pos) > 0.5f, "el amigo lo despierta y baja de la banca " + m.Mov.Estado + m.Pos);
            Ir(s, a, 90, 90); Ir(s, m, b.Pos.X, b.Pos.Z + 1f); m.Sueno = 50f; Apretar(s, 0, Boton.Usar); Armar.Correr(s, 12.5f + Reglas.TiempoDespertar + 1f, () => { s.Entrada(0, new Entrada()); s.Entrada(1, new Entrada()); }); Ver.Si(m.Llego && m.Donde == "banca" && s.MonitoDe(0).Fantasma, "si nadie lo despierta, amanece en la banca: " + m.Donde);
        }
        [Prueba] static void LaBanquitaDeAbdo()
        {
            for (int k = 1; k <= 12; k++) { Sala s = Armada(1, k); Limpio(s); Monito m = s.MonitoDe(0); Interactuable b = Punto(s, "banca"); Ver.Si(V3.Dist(b.Pos, s.Mundo.Bancas[0]) < 0.1f, "es la primera de la lista"); Ir(s, m, b.Pos.X, b.Pos.Z + 1f); m.Sueno = k % 2 == 0 ? 90f : 5f; Apretar(s, 0, Boton.Usar); bool cine = false; Armar.Correr(s, 17f, () => { s.Entrada(0, new Entrada()); cine |= Hubo(s, TipoEvento.Cine, "skip"); }); Ver.Si(cine && Suelto(m) && !m.Llego && V3.Dist(m.Pos, b.Pos) > 20f && m.Sueno < 60f, "skip cutscene: despierta en otra parte y sigue " + m.Mov.Estado + m.Sueno); }
        }
        [Prueba] static void DormirDondeUnaMina()
        {
            int peste = 0, n = 120; for (int k = 1; k <= n; k++) { Sala s = Armada(1, k); Limpio(s); Monito m = s.MonitoDe(0); s.Aviso("invita_noche", m, "123"); Ver.Si(Suelto(m) && Hubo(s, TipoEvento.Toast), "sin sueño no se puede"); m.Sueno = 60f; s.Aviso("invita_noche", m, "123"); Ver.Si(m.Mov.Estado == Estado.Adentro && Hubo(s, TipoEvento.Cine, "noche"), "fundido"); s.Danar(m, null, 500, "x"); Armar.Correr(s, 3.3f, () => s.Entrada(0, new Entrada())); Ver.Si(m.Llego && m.Donde == "mina" && s.MonitoDe(0).Fantasma, "ahí termina su noche: " + m.Donde); if (m.Peste != "") peste++; } Ver.Cerca(peste / (float)n, 0.35f, 0.1f, "35% amanece con peste");
            { Sala s = Armada(1, 2); Monito m = s.MonitoDe(0); m.Sueno = 60f; s.Aviso("invita_noche", m, "vieja"); Armar.Correr(s, 3.3f); Ver.Si(m.Donde == "vieja" && m.Peste == "sifilis", "la vieja en bata siempre deja recuerdo"); }
        }
        [Prueba] static void RefugioYVelas()
        {
            Sala s = Armada(1, 4); Limpio(s); Monito m = s.MonitoDe(0); Interactuable r = Punto(s, "refugio"); Ir(s, m, r.Pos.X, r.Pos.Z); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Adentro, "se esconde"); float v = m.Vida; s.Danar(m, Mala(s, m, 2f), 30f, "x"); Ver.Si(m.Vida == v, "ahí no le pegan"); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada())); Armar.Correr(s, 0.3f, () => s.Entrada(0, Armar.Ent(new V2(1, 0)))); Ver.Si(Suelto(m), "sale caminando"); Armar.Correr(s, 31f, () => s.Entrada(0, new Entrada())); m.Sueno = 0f; Ir(s, m, r.Pos.X, r.Pos.Z); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.Adentro, "vuelve a entrar"); Armar.Correr(s, 26f, () => s.Entrada(0, new Entrada())); Ver.Si(Suelto(m), "si no sale, lo echan");
            Ver.Si(Punto(s, "velaton") == null, "sin velatón no hay velas"); Sala x = new Sala(Pueblo(), Fichas(), 5); x.Con(new PonVelaton()).Con(new ModuloLugares()); x.Entrar("J"); x.Empezar(5); while (x.Fase == Fase.Intro) x.Avanzar(); x.Avanzar(); Interactuable p = Punto(x, "velaton"); Ver.Si(p != null && x.Objetos.FindAll(o => o.Tipo == TipoObjeto.Vela).Count >= 10, "velatón en la rotonda"); m = x.MonitoDe(0); m.Vida = 40f; Ir(x, m, p.Pos.X, p.Pos.Z); Mantener(x, 0, 1.8f); Armar.Correr(x, 6f); Ver.Si(m.Vida > 52f, "la vela hace bien " + m.Vida);
        }
        sealed class PonVelaton : Modulo { public override void IniciarRun() { S.Run.Mods |= Modificador.Velaton; } }

        // ---------- uber ----------
        static bool EsperarUber(Sala s, Monito m, float max = 170f) { for (int i = 0; i < max * Reglas.Hz; i++) { s.Entrada(0, new Entrada()); s.Avanzar(); if (s.Autos.Exists(a => a.Tipo == TipoAuto.Uber && a.Extra == 1)) return true; } return false; }
        static bool Subirse(Sala s, Monito m) { for (int i = 0; i < 6 && m.Mov.Estado != Estado.EnAuto; i++) { Auto a = s.Autos.Find(x => x.Extra == 1); if (a == null) return false; s.Mandar(m, a.Pos.XZ + new V2(2, 0)); Mantener(s, m.Jugador, 1.4f); } return m.Mov.Estado == Estado.EnAuto; }
        static Sala ConUber(int jugadores, int semilla, IMundo w = null) { Sala s = Armada(jugadores, semilla, w); Limpio(s); for (int i = 0; i < jugadores; i++) { Monito m = s.MonitoDe(i); m.Bateria = 60f; m.VidaMax = m.Vida = 100f; Plata(m, 20); } return s; }
        static void Contar(Dictionary<string, int> n, string c) { int v; n.TryGetValue(c, out v); n[c] = v + 1; }
        /// <summary>Un viaje completo desde un punto al azar. chat = lo que le dicen al chofer cada 3 s. Devuelve cómo terminó y revisa que quede bien parado.</summary>
        static string Viajar(int semilla, IMundo w, float lejos, string pide, float cerca, string chat = null)
        {
            Sala s = ConUber(1, semilla, w); Monito m = s.MonitoDe(0); V2 de = s.Mundo.PuntoCalle(s.Azar, new V2(0, 0), 0f, lejos); float r0;
            for (int i = 0; i < 10 && V2.Dist(s.Mundo.PuntoAuto(de, out r0), de) > cerca * 0.6f; i++) de = s.Mundo.PuntoCalle(s.Azar, new V2(0, 0), 0f, lejos);          // donde se pide pasan autos (en la punta del cerro el auto queda en la calle más cercana)
            s.Mandar(m, de); string como = null, nombre; CasaAmigo casa; V2 punto = ModuloUber.Punto(s.Mundo, pide, m.Ficha.Id, out nombre, out casa);
            s.AlAviso += (c, q, t) => { if (c == "bajo_uber" && q == m) como = t; }; s.Mensaje(0, new MensajeCliente { Tipo = "uber", Txt = pide }); Ver.Si(m.Plata == 20 - Reglas.UberLucas && m.Bateria < 60f - ModuloUber.Bateria + 0.01f, "cobra " + Reglas.UberLucas + " lucas y batería: " + m.Plata + " " + m.Bateria); float t0 = s.Tiempo; Ver.Si(EsperarUber(s, m), "llega, semilla " + semilla); t0 = s.Tiempo - t0; Ver.Si(t0 > 32f && t0 < 82f || m.Ficha.Id == "ilabaca", "llega en 35 a 75 s: " + t0); Ver.Si(V2.Dist(s.Autos[0].Pos.XZ, de) < cerca, "llega cerca, semilla " + semilla + ": a " + V2.Dist(s.Autos[0].Pos.XZ, de) + " m de " + de);
            Ver.Si(Subirse(s, m), "se sube, semilla " + semilla + m.Pos + s.Autos.Count); int globos = 0; Armar.Correr(s, 190f, () => { m.Sueno = 0f; if (m.Mov.Estado != Estado.EnAuto) return; s.Entrada(0, new Entrada()); if (chat != null && s.Tick % 90 == 0) s.Mensaje(0, new MensajeCliente { Tipo = "chat", Txt = chat }); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir) globos++; }); Ver.Si(como != null, "se baja, semilla " + semilla);
            Ver.Si(m.Llego && como == "llego" && m.Donde.StartsWith("casa:") || Suelto(m) && s.Mundo.Libre(m.Pos, Reglas.Radio, Reglas.Alto) && V2.Dist(s.Mundo.Caminable(m.Pos.XZ), m.Pos.XZ) < 0.6f && !(s.Mundo.EnRio(m.Pos.X, m.Pos.Z) && m.Pos.Y < -0.5f), "queda de pie en un lugar válido, semilla " + semilla + " " + como + m.Mov.Estado + m.Pos); Ver.Cerca(m.Vida, como == "choque" ? 100f - ModuloUber.DanoChoque : 100f, 0.5f, "vida después de " + como + ", semilla " + semilla); Ver.Si(s.Autos.Count == 0, "el auto se va"); Ver.Si(globos >= 1, "el chofer habla");
            if (como == "copec") { bool hay = false; foreach (Lugar l in s.Mundo.Lugares) hay |= l.Id.Contains("copec") && V2.Dist(l.Entrada, m.Pos.XZ) < 50f; Ver.Si(hay, "la Copec está al lado, semilla " + semilla); } if (como == "llego") Ver.Si(V2.Dist(m.Pos.XZ, punto) < 45f, "llegó donde pidió, semilla " + semilla + ": " + m.Ficha.Id + " a " + V2.Dist(m.Pos.XZ, punto) + " m de " + punto + ", quedó en " + m.Pos + m.Donde); return como;
        }
        static void Repartido(Dictionary<string, int> n, int total, float tol, float llega) { float otros = (1f - llega) / 0.55f; foreach (KeyValuePair<string, float> k in new Dictionary<string, float> { { "llego", llega }, { "copec", 0.25f * otros }, { "choque", 0.15f * otros }, { "otro_barrio", 0.1f * otros }, { "se_paso", 0.05f * otros } }) { int c; n.TryGetValue(k.Key, out c); Ver.Cerca(c / (float)total, k.Value, tol, k.Key); } }
        [Prueba] static void UberTeDejaDondeQuiere() { Dictionary<string, int> n = new Dictionary<string, int>(); string[] pide = { "", "mcdo", "portal", "lillo", "cualquier cosa" }; const int total = 300; for (int k = 1; k <= total; k++) Contar(n, Viajar(k, null, 150f, pide[k % pide.Length], 1f)); Repartido(n, total, 0.075f, ModuloUber.Llega); }
        [Prueba] static void AguantarleLaConversacion()
        {
            int bien = 0, mal = 0, total = 160; for (int k = 1; k <= total; k++) { if (Viajar(k, null, 150f, "lillo", 1f, "sí po, qué buena") == "llego") bien++; if (Viajar(k, null, 150f, "lillo", 1f, "ya cállate un rato") == "llego") mal++; } Ver.Si(bien > mal + total * 0.1f, "conversarle ayuda: " + bien + " contra " + mal); Ver.Cerca(mal / (float)total, ModuloUber.LlegaPesado, 0.1f, "tratarlo mal"); Ver.Si(bien / (float)total < ModuloUber.LlegaAmable + 0.08f, "pero no es seguro");
        }
        [Prueba] static void UberSinPlataNoViene()
        {
            Sala s = ConUber(2, 6); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); ModuloUber u = s.Mod<ModuloUber>(); Ir(s, a, 90, 90); Plata(m, 6); Ver.Si(!u.Pedir(m, "") && m.Plata == 6, "sin plata no viene"); Plata(m, 9); m.Bateria = ModuloUber.Bateria - 1f; Ver.Si(!u.Pedir(m, ""), "sin batería tampoco"); m.Bateria = 50f; m.Items[Reglas.ManoIzq] = null; Ver.Si(!u.Pedir(m, ""), "ni sin celular"); s.RepartirCosas(m); Plata(m, 9); Ver.Si(u.Pedir(m, "") && m.Plata == 2, "ahora sí"); Ver.Si(!u.Pedir(m, "") && m.Plata == 2, "uno a la vez"); Ver.Si(EsperarUber(s, m), "llega");
            int boc = 0; Armar.Correr(s, 35f, () => { if (Hubo(s, TipoEvento.Sonido, "bocina")) boc++; }); Ver.Si(s.Autos.Count == 0 && m.Plata == 2 && boc >= 1, "toca bocina, se va y cobra igual"); s.RepartirCosas(m); Plata(m, 4); s.Mandar(a, m.Pos.XZ + new V2(1, 0)); Plata(a, 5); Ver.Si(u.Pedir(m, "") && m.Plata == 0 && a.Plata == 2, "entre dos se paga a medias " + m.Plata + "," + a.Plata); Ver.Si(u.Pedir(m, "cancelar") && m.Plata == 5, "cancelar cuesta 2"); Armar.Correr(s, 90f); Ver.Si(s.Autos.Count == 0, "y no llega"); Ver.Si(ModuloUber.Tarifa(Modificador.UberCaro) == 10 && ModuloUber.Tarifa(Modificador.Nada) == 7, "tarifas: 7 lucas, 10 con Uber caro");
        }
        [Prueba] static void ElConductorCancela()
        {
            Ver.Si(new ModuloUber().CancelaProb == ModuloUber.Cancela && ModuloUber.Cancela > 0.2f && ModuloUber.Cancela < 0.4f, "de fábrica cancela uno de cada tres o cuatro");
            Sala s = ConUber(1, 4); Monito m = s.MonitoDe(0); ModuloUber u = s.Mod<ModuloUber>(); u.CancelaProb = 1f; Plata(m, 9); float b = m.Bateria; Ver.Si(u.Pedir(m, "") && m.Plata == 9 - Reglas.UberLucas, "cobra al pedir");
            bool aviso = false; Armar.Correr(s, 80f, () => { foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Telefono && e.Txt.Contains("canceló")) aviso = true; }); Ver.Si(aviso && m.Plata == 9 && s.Autos.Count == 0 && !m.Tiene("espera_uber"), "cancela antes de aparecer, avisa al celular y devuelve la plata: " + m.Plata + " " + s.Autos.Count);
            Ver.Si(m.Bateria < b - ModuloUber.Bateria + 0.01f, "la batería no vuelve: " + m.Bateria); u.CancelaProb = 0f; Ver.Si(u.Pedir(m, "") && EsperarUber(s, m), "se puede pedir de nuevo y esta vez llega");
        }
        [Prueba] static void ElQuintoSeQuedaAbajo()
        {
            Sala s = ConUber(6, 8); Monito m = s.MonitoDe(0), herido = s.MonitoDe(1); s.Mod<ModuloUber>().Pedir(m, "mcdo"); Ver.Si(EsperarUber(s, m), "llega"); Auto a = s.Autos[0]; for (int i = 2; i < 6; i++) Ir(s, s.MonitoDe(i), a.Pos.X + 60f, a.Pos.Z); s.Mandar(herido, a.Pos.XZ + new V2(2.5f, 0)); s.Danar(herido, null, 500, "x"); s.Mandar(m, a.Pos.XZ + new V2(2, 0)); m.Mov.Estado = Estado.DePie; Ver.Si(s.Cargar(m, herido), "lo carga");
            for (int k = 0; k < 3 && m.Mov.Estado != Estado.EnAuto; k++) Mantener(s, 0, 1.4f); Ver.Si(m.Mov.Estado == Estado.EnAuto && herido.Mov.Estado == Estado.EnAuto && herido.Vida > 0f, "suben los dos y el aire lo revive: " + herido.Mov.Estado);
            for (int i = 2; i < 6; i++) s.Mandar(s.MonitoDe(i), a.Pos.XZ + new V2(-2, i * 0.3f)); Apretar(s, 2, Boton.Usar); Apretar(s, 3, Boton.Usar); Ver.Si(a.Extra == 1 && s.MonitoDe(3).Mov.Estado == Estado.EnAuto, "van cuatro"); Apretar(s, 4, Boton.Usar); string aviso = ""; foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Toast && e.Para == 4) aviso = e.Txt;
            Ver.Si(a.Extra == 2 && s.MonitoDe(4).Mov.Estado == Estado.DePie && Hubo(s, TipoEvento.Decir, "Caben cuatro nomás, jefe"), "el quinto no sube y el auto parte"); Ver.Si(aviso.Contains("partió sin ti a McDo"), "le dice para dónde: " + aviso); float v = m.Vida; s.Danar(m, null, 50, "x"); Ver.Si(m.Vida == v, "arriba no le pegan"); Armar.Correr(s, 2f); if (a.Extra == 2) { Apretar(s, 0, Boton.Saltar); Ver.Si(m.Mov.Estado == Estado.Flop, "se puede tirar andando: " + m.Mov.Estado); }
            Armar.Correr(s, 190f, () => { foreach (Monito x in s.Monitos) x.Sueno = 0f; }); foreach (Monito x in s.Monitos) if (!x.Llego) Ver.Si(Suelto(x), "todos abajo y de pie: " + x.Mov.Estado); Ver.Si(s.Autos.Count == 0, "el auto se fue");
        }
        [Prueba] static void LaMaquinaCedeElAsiento()
        {
            Sala s = Armada(1, 9); Monito m = s.MonitoDe(0); Plata(m, 9); m.Bateria = 60f; foreach (Objeto o in s.Objetos) o.Borrar = true; ModuloUber u = s.Mod<ModuloUber>(); u.Pedir(m, "mcdo"); Ver.Si(EsperarUber(s, m), "llega"); Auto a = s.Autos[0]; Interactuable p = Punto(s, "uber"); if (p.Segundos > 0f) p.Hacer(m); List<Monito> ia = s.Monitos.FindAll(x => x.Jugador < 0); while (ia.Count < 4) { Monito n = s.NuevoMonito(s.Fichas.Jugables[ia.Count]); ia.Add(n); }
            Ir(s, m, a.Pos.X + 60f, a.Pos.Z); foreach (Monito x in ia) { s.Mandar(x, a.Pos.XZ + new V2(2, 0)); p.Hacer(x); } int sentados = ia.FindAll(x => x.Mov.Estado == Estado.EnAuto).Count; Ver.Si(sentados == 4, "sin jugadores cerca se suben: " + sentados); s.Mandar(m, a.Pos.XZ + new V2(2, 0)); p.Hacer(m); Ver.Si(m.Mov.Estado == Estado.EnAuto && ia.FindAll(x => x.Mov.Estado == Estado.EnAuto).Count == 3 && a.Extra == 1, "uno le cede el cupo");
            Sala t = Armada(1, 9); m = t.MonitoDe(0); Plata(m, 9); m.Bateria = 60f; t.Mod<ModuloUber>().Pedir(m, "mcdo"); EsperarUber(t, m); a = t.Autos[0]; p = Punto(t, "uber"); if (p.Segundos > 0f) p.Hacer(m); t.Mandar(m, a.Pos.XZ + new V2(2, 0)); ia = t.Monitos.FindAll(x => x.Jugador < 0); while (ia.Count < 4) { Monito n = t.NuevoMonito(t.Fichas.Jugables[ia.Count]); ia.Add(n); } foreach (Monito x in ia) p.Hacer(x); Ver.Si(ia.FindAll(x => x.Mov.Estado == Estado.EnAuto).Count == 3, "con un jugador esperando le guardan el suyo");
        }
        [Prueba] static void ElDormidoVaDeBulto()
        {
            for (int k = 1; k < 40; k++)
            {
                Sala s = ConUber(2, k); Monito m = s.MonitoDe(0), d = s.MonitoDe(1); s.Matar(d, null, "x"); Ver.Si(d.Llego, "noqueado"); s.Mod<ModuloUber>().Pedir(m, "lillo"); EsperarUber(s, m); Auto a = s.Autos[0]; s.Mandar(m, a.Pos.XZ + new V2(2, 0)); m.Mov.Estado = Estado.DePie; s.Mandar(d, a.Pos.XZ + new V2(2.5f, 0)); Ver.Si(s.Cargar(m, d), "lo toma"); for (int j = 0; j < 3 && m.Mov.Estado != Estado.EnAuto; j++) Mantener(s, 0, 1.4f);
                Ver.Si(Array.IndexOf(a.Asientos, d.Id) >= 0 && d.Llego && d.CargadoPor == 0, "va en un asiento sin despertar " + d.Mov.Estado); string como = null; s.AlAviso += (c, q, t) => { if (c == "bajo_uber" && q == m) como = t; }; Armar.Correr(s, 120f, () => { m.Sueno = 0f; if (como == null) s.Entrada(0, new Entrada()); }); if (como != "llego") continue;
                Ver.Si(V3.Dist(d.Pos, m.Pos) < 8f && d.Mov.Estado == Estado.Muerto && d.Donde == "noqueado", "lo dejan al lado, tal como iba: " + d.Mov.Estado + V3.Dist(d.Pos, m.Pos)); return;
            }
            Ver.Si(false, "ningún viaje llegó");
        }
        [Prueba] static void DormirseEnElUber()
        {
            Sala s = ConUber(2, 3); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); Ir(s, m, -180, -180); s.Mod<ModuloUber>().Pedir(m, "portal"); EsperarUber(s, m); Auto u = s.Autos[0]; s.Mandar(a, u.Pos.XZ + new V2(-2, 0)); Subirse(s, m); for (int i = 0; i < 3 && a.Mov.Estado != Estado.EnAuto; i++) Mantener(s, 1, 1.4f); Ver.Si(a.Mov.Estado == Estado.EnAuto, "suben los dos"); for (int i = 0; i < 600 && u.Extra != 2; i++) s.Avanzar(); s.Entrada(0, new Entrada()); s.Entrada(1, new Entrada()); s.Avanzar();
            m.Sueno = 100f; s.Avanzar(); s.Avanzar(); Ver.Si(m.Mov.Estado == Estado.Durmiendo && Array.IndexOf(u.Asientos, m.Id) >= 0, "se durmió y sigue arriba"); a.Sueno = 0f; Mantener(s, 1, 2.8f); Ver.Si(m.Mov.Estado == Estado.EnAuto && !m.Llego, "el amigo lo despierta y sigue sentado: " + m.Mov.Estado); m.Sueno = 100f; for (int i = 0; i < 30 * 13 && Array.IndexOf(u.Asientos, m.Id) >= 0; i++) { a.Sueno = 0f; s.Avanzar(); } Ver.Si(Array.IndexOf(u.Asientos, m.Id) < 0 || m.Mov.Estado == Estado.Durmiendo, "o duerme hasta llegar"); Armar.Correr(s, 100f, () => { a.Sueno = 0f; if (!m.Llego && m.EnPie) m.Sueno = 0f; }); Ver.Si(s.Autos.Count == 0 && Suelto(a) && (Suelto(m) || m.Llego), "nadie queda pegado en el auto: " + m.Mov.Estado);
        }
        [Prueba] static void CasaFueraDelMapa()
        {
            for (int k = 1; k < 40; k++)
            {
                MundoPlano w = Pueblo(); w.Casas.Add(new CasaAmigo { Indice = 1, Id = "casa_vicho", Apodo = "Vicho", Calle = "Chicureo", Reja = new V2(-190, 190), Entrada = new V2(-190, 195), Lejos = true, Afuera = true }); Sala s = ConUber(1, k, w); Monito m = s.MonitoDe(0); s.Mensaje(0, new MensajeCliente { Tipo = "uber", Txt = "Vicho" }); EsperarUber(s, m); Subirse(s, m); string como = null; s.AlAviso += (c, q, t) => { if (c == "bajo_uber") como = t; }; Armar.Correr(s, 60f, () => { m.Sueno = 0f; if (como == null) s.Entrada(0, new Entrada()); }); if (como != "llego") { Ver.Si(!m.Llego, "si no llegó, sigue la noche"); continue; }
                Ver.Si(m.Llego && m.Donde == "casa:vicho" && s.MonitoDe(0).Fantasma, "llegó a Chicureo y ahí durmió: " + m.Donde); return;
            }
            Ver.Si(false, "ningún viaje llegó");
        }
        [Prueba] static void ChoqueYEscondite()
        {
            for (int k = 1; k < 80; k++)
            {
                Sala s = ConUber(1, k); s.Fichas.Agregar(new FichaNpc { Id = "chofer_uber", Nombre = "Chofer", Clase = "transporte" }); Monito m = s.MonitoDe(0); s.Mod<ModuloUber>().Pedir(m, "portal"); EsperarUber(s, m); Subirse(s, m); Auto a = s.Autos[0]; for (int i = 0; i < 2200 && a.Extra != 3 && m.Mov.Estado == Estado.EnAuto; i++) { s.Entrada(0, new Entrada()); s.Avanzar(); } if (a.Extra != 3) continue;
                Ver.Si(m.Mov.Estado == Estado.Flop && Hubo(s, TipoEvento.Sonido, "vidrio"), "salen volando"); Armar.Correr(s, 4f); Ver.Si(Suelto(m), "se para"); Npc c = s.Npcs.Find(n => n.Ficha.Id == "chofer_uber"); Ver.Si(c != null, "el chofer se baja"); int globos = 0; Armar.Correr(s, 12f, () => { s.Entrada(0, new Entrada()); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir && e.A == c.Id) globos++; }); Ver.Si(globos >= 3, "y sigue conversando " + globos);
                foreach (Objeto o in s.Objetos) o.Borrar = true; s.Avanzar(); s.Mandar(m, a.Pos.XZ + new V2(1.5f, 0)); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado == Estado.EnAuto, "sirve de escondite"); float v = m.Vida; s.Danar(m, Mala(s, m, 2f), 30f, "x"); Ver.Si(m.Vida == v, "ahí no le pegan"); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada())); Armar.Correr(s, 0.3f, () => s.Entrada(0, Armar.Ent(new V2(1, 0)))); Ver.Si(Suelto(m), "sale caminando"); s.Avanzar(); Apretar(s, 0, Boton.Usar); Ver.Si(m.Mov.Estado != Estado.EnAuto, "no se puede vivir ahí"); Armar.Correr(s, 95f, () => s.Entrada(0, new Entrada())); Ver.Si(s.Autos.Count == 0 && Suelto(m), "después se llevan el auto"); return;
            }
            Ver.Si(false, "ningún choque en 80 viajes");
        }
        [Prueba] static void ElChoferNoSeCalla()
        {
            for (int k = 1; k < 40; k++)
            {
                Sala s = ConUber(1, k); Monito m = s.MonitoDe(0); Ir(s, m, -180, -180); s.Mod<ModuloUber>().Pedir(m, "portal"); EsperarUber(s, m); Subirse(s, m); Apretar(s, 0, Boton.Usar); s.Avanzar(); s.Avanzar(); Auto a = s.Autos[0]; if (a.Extra != 2) continue;
                List<string> dijo = new List<string>(); Action oye = () => { s.Entrada(0, new Entrada()); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir && e.A == a.Id) dijo.Add(e.Txt); }; Armar.Correr(s, 11f, oye); if (a.Extra != 2) continue; int callados = dijo.Count; Ver.Si(callados >= 4 && callados <= 7, "un globo cada 2 a 3 s: " + callados); Ver.Si(dijo.Contains("¿Les molesta la conversación? Ya, sigo"), "pregunta si molesta"); float rapido = a.Rapidez;
                s.Mensaje(0, new MensajeCliente { Tipo = "chat", Txt = "ya po" }); dijo.Clear(); Armar.Correr(s, 2f, oye); if (a.Extra != 2 || rapido < 8f) continue; Ver.Si(a.Rapidez < rapido * 0.85f, "si le contestan maneja más lento " + a.Rapidez + " de " + rapido); int v = m.Plata; s.Aviso("waja", m); Ver.Si(m.Plata == v - 2, "la waja se paga"); return;
            }
            Ver.Si(false, "ningún viaje largo");
        }
        [Prueba] static void UberAtropellaSuave()
        {
            Sala s = ConUber(2, 6); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); s.Mod<ModuloUber>().Pedir(m, ""); Ir(s, a, 90, -90); bool voló = false, puesto = false; Armar.Correr(s, 90f, () => { Auto u = s.Autos.Count > 0 ? s.Autos[0] : null; if (u != null && u.Extra == 0 && u.Rapidez > 8f && !puesto) { puesto = true; a.Poner(u.Pos + (Mate.Dir(u.Rumbo) * 6f).Con(0f)); a.Mov.Estado = Estado.DePie; } voló |= a.Mov.Estado == Estado.Flop; }); Ver.Si(puesto && voló, "lo bota"); Ver.Si(a.Vida > 99f && Suelto(a), "sin daño y se para");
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
        [Prueba] static void UberEnElPueblo() { IMundo w = Real(); if (w == null) { Console.WriteLine("       (sin mapa real todavía)"); return; } Dictionary<string, int> n = new Dictionary<string, int>(); const int total = 80; for (int k = 1; k <= total; k++) Contar(n, Viajar(k, w, 600f, k % 3 == 0 ? "mcdonalds" : "", 80f)); Repartido(n, total, 0.15f, ModuloUber.Llega); }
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
                Sala s = Armada(8, k * 13, k > 4 ? Real() : null); Azar z = new Azar(k); Entrada[] e = new Entrada[8]; float[] calma = new float[8]; string[] tipos = { "banca", "banca", "uber", "uber", "refugio", "tienda", "pasar", "recoger", "pega", "apuesta" }, pide = { "completo", "agua", "piscola", "helado", "cura_peste", "chela", "papas", "robar:agua" }; foreach (Monito m in s.Monitos) m.VidaMax = m.Vida = 5000f;
                Armar.Correr(s, 100f, () =>
                {
                    for (int i = 0; i < 8; i++)
                    {
                        Monito m = s.MonitoDe(i); if (m == null || m.Fantasma) continue; vistos.Add(m.Mov.Estado); if (calma[i] <= 0f) m.Sueno = Math.Min(m.Sueno, 40f); if (z.Prob(0.02f)) { string t = z.Uno(tipos); Interactuable p = s.Interactuables.Find(x => x.Tipo == t) ?? z.Uno(s.Interactuables); if (Suelto(m)) s.Mandar(m, p.Pos.XZ + z.EnCirculo(1.2f)); }
                        if (z.Prob(0.2f)) e[i] = new Entrada { Mover = z.Prob(0.4f) ? z.EnCirculo(1f) : new V2(0, 0), Rumbo = z.Entre(-3f, 3f), Botones = (Boton)z.Entre(0, 1024), Casilla = (byte)z.Entre(0, 4) }; if (z.Prob(0.15f)) e[i].Botones |= Boton.Usar; if (z.Prob(0.6f)) e[i].Botones &= ~Boton.Usar; if (z.Prob(0.1f)) e[i].Botones &= ~Boton.Saltar;
                        e[i].Seq++; if (m.Mov.Estado == Estado.Sentado && calma[i] <= 0f && z.Prob(0.05f)) calma[i] = 20f; calma[i] -= Reglas.Dt; s.Entrada(i, calma[i] > 0f ? new Entrada() : e[i]);
                        if (z.Prob(0.0004f)) s.Aviso("invita_noche", m); if (z.Prob(0.002f)) s.Aviso("pegar_peste", m); if (z.Prob(0.003f)) { m.Bateria = 90f; if (m.TieneBilletera) Plata(m, 20); s.Mensaje(i, new MensajeCliente { Tipo = "uber", Txt = z.Uno(s.Mundo.Lugares).Id }); } if (z.Prob(0.02f)) s.Mensaje(i, new MensajeCliente { Tipo = "tienda", Txt = z.Uno(pide), A = z.Uno(s.Interactuables).Id });
                        if (z.Prob(0.05f)) s.Dar(m, z.Uno(CatalogoItems.Todos).Id); if (z.Prob(0.001f)) s.Matar(m, null, "x"); if (z.Prob(0.0006f)) s.Danar(m, null, 9999f, "x"); if (m.Mov.Estado == Estado.Caido) m.TCaido = 60f;
                    }
                    if (z.Prob(0.02f)) { Monito c = s.Monitos.Find(m => !m.Fantasma && (m.Mov.Estado == Estado.Muerto || m.Mov.Estado == Estado.Caido || m.Mov.Estado == Estado.Durmiendo && m.Llego)); if (c != null) { if (c.Mov.Estado == Estado.Durmiendo) s.Despertar(c, null); else s.Revivir(c, null, 5000f); } }
                });
                Armar.Correr(s, 175f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, new Entrada()); foreach (Monito m in s.Monitos) if (!m.Llego) m.Sueno = 0f; });
                foreach (Monito m in s.Monitos) if (!m.Llego && m.Vivo) Ver.Si((Suelto(m) || m.Mov.Estado == Estado.Sentado) && m.Mini == "" && (!m.Tiene("quieto") || m.Peste == "ladillas") && m.CargadoPor == 0, "semilla " + k + ": " + m.Ficha.Id + " quedó " + m.Mov.Estado + " " + m.CargadoPor + "," + m.Cargando); else Ver.Si(m.Fantasma || m.Donde != null, "terminó en alguna parte");
                Ver.Si(s.Autos.Count == 0, "sin autos botados: " + s.Autos.Count); Ver.Si(s.Objetos.Count < 250, "sin basura infinita " + s.Objetos.Count);
            }
            foreach (Estado x in new[] { Estado.Flop, Estado.Caido, Estado.Sentado, Estado.Durmiendo, Estado.EnAuto, Estado.Adentro }) Ver.Si(vistos.Contains(x), "la prueba no pasó por " + x);
        }
        [Prueba] static void RevanchaLimpia() { Sala s = Armada(2, 5); Plata(s.MonitoDe(0), 50); s.MonitoDe(0).Bateria = 80f; s.Mod<ModuloUber>().Pedir(s.MonitoDe(0), ""); s.MonitoDe(1).Sueno = 60f; s.Aviso("invita_noche", s.MonitoDe(1)); s.Aviso("descuento", null); Armar.Correr(s, 1f); s.Terminar(); s.Empezar(9); while (s.Fase == Fase.Intro) s.Avanzar(); Armar.Correr(s, 60f); Ver.Si(s.Autos.Count == 0, "el uber de la otra run no llega"); foreach (Monito m in s.Monitos) Ver.Si(Suelto(m), "todos sueltos"); }
        static long PorTick(Sala s) { long antes = GC.GetAllocatedBytesForCurrentThread(); Armar.Correr(s, 60f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, Armar.Ent(new V2(Mate.Sen(i), Mate.Cos(i)))); }); return (GC.GetAllocatedBytesForCurrentThread() - antes) / 1800; }
        [Prueba] static void LugaresBarato()
        {
            Sala b = new Sala(Pueblo(), Fichas(), 5); for (int i = 0; i < 8; i++) b.Entrar("J" + i); b.Empezar(5); while (b.Fase == Fase.Intro) b.Avanzar(); long solo = PorTick(b); Sala s = Armada(8, 5); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); long todo = PorTick(s); Ver.Si(w.ElapsedMilliseconds < 1500, "60 s en " + w.ElapsedMilliseconds + " ms"); Ver.Si(todo - solo < 400, "memoria por tick " + todo + ", de la base " + solo);
        }
    }
}
