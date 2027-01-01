using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Los personajes que piden cosas y dan algo mejor a cambio.</summary>
    static partial class PruebaOla2
    {
        sealed class Plaza
        {
            public Mesa T; public ModuloFavores F = new ModuloFavores(); public Sala S { get { return T.S; } }
            public Plaza(string amigos, int semilla = 7, bool maquina = false, IMundo mundo = null) { T = new Mesa(amigos, semilla, maquina, mundo, F); }
            /// <summary>Pone a ese personaje a 1,5 m del primero y con ganas de lo suyo.</summary>
            public Npc Trae(string id) { Monito m = T.M(0); T.Pon(m, 0, 40); foreach (Npc x in S.Npcs) if (x.Ficha.Id == id) x.Borrar = true; T.Correr(0.07f); Npc n = S.CrearNpc(id, new V2(0, 41.5f)); Ver.Si(n != null, "existe " + id); Ver.Si(F.Forzar(n), "quiere algo: " + id); return n; }
            public void Vacia(Monito m) { for (int i = 2; i < 4; i++) { m.Items[i] = null; m.Cantidad[i] = 0; } }
        }
        static Favor Buscar(string npc) { foreach (Favor f in Favores.Todos) if (f.Npc == npc) return f; return null; }
        // lo que vale cada cosa, en lucas: para comprobar que siempre dan más de lo que piden
        static readonly Dictionary<string, float> Vale = new Dictionary<string, float> { { "completo", 2.5f }, { "hamburguesa", 4 }, { "papas", 1.5f }, { "agua", 1 }, { "bebida", 1 }, { "cafe", 2 }, { "piscola", 2.5f }, { "chela", 1.5f }, { "monster", 2.5f }, { "helado", 1 }, { "pan_con_queso", 1 }, { "cargador", 2 }, { "suero", 4 }, { "linterna_buena", 3 }, { "petardo", 1 }, { "hielo", 1.5f }, { "pano", 1 }, { "cono", 2 }, { "donuts", 2.5f }, { "chancla", 1 }, { "empanada", 2.5f }, { "cables", 1.5f }, { "velas", 1 }, { "chocolate", 1 }, { "trencito", 1 }, { "torta", 3 }, { "six_pack", 4 }, { "parlante", 4 } };
        static float Valor(string da)
        {
            float v = 0f; foreach (string d in da.Split('+')) { int i = d.IndexOf(':'); string q = i < 0 ? d : d.Substring(0, i), x = i < 0 ? "" : d.Substring(i + 1); switch (q) { case "item": { int k = x.IndexOf('*'); int c = k < 0 ? 1 : int.Parse(x.Substring(k + 1)); if (k > 0) x = x.Substring(0, k); Ver.Si(Vale.ContainsKey(x), "item conocido: " + x); v += Vale[x] * c; break; } case "lucas": v += float.Parse(x); break; case "vida": v += float.Parse(x) / 15f; break; case "sueno": v += float.Parse(x) / 10f; break; case "poder": case "pila": v += q == "poder" ? 2f : 1f; break; case "pacos": case "dato": case "cura": v += 2f; break; case "angel": case "escolta": case "atajo": v += 4f; break; default: Ver.Si(false, "premio que nadie entrega: " + d); break; } } return v;
        }
        static void Sano(Favor f)
        {
            Ver.Si(Fichas().Npc(f.Npc) != null, "tiene ficha: " + f.Npc); foreach (string t in new[] { f.Frase, f.Gracias }) Ver.Si(t.Length > 5 && t.Length <= 110, f.Npc + ": frase corta y con algo: " + t); Ver.Si(f.Como == ComoFavor.Cosa || f.Como == ComoFavor.Lucas || f.Tecla.Length > 3 && f.Tecla.Length < 40, f.Npc + " dice qué hacer"); float pide = 0.5f; if (f.Como == ComoFavor.Lucas) pide = f.Cuanto; if (f.Como == ComoFavor.Cosa) { foreach (string c in f.Pide.Split('|')) Ver.Si(Vale.ContainsKey(c), "se puede conseguir: " + c); pide = Vale[f.Clave]; }
            Ver.Si(Valor(f.Da) > pide + 0.4f, f.Npc + " da más de lo que pide: " + Valor(f.Da) + " por " + pide); Ver.Si(TextosFavores.Premios(f.Da).IndexOf(':') < 0 && TextosFavores.Quiere(f).IndexOf('_') < 0, f.Npc + " se lee bien: " + TextosFavores.Premios(f.Da) + " / " + TextosFavores.Quiere(f));
        }
        [Prueba] static void LaTablaDeFavoresEstaCompleta()
        {
            HashSet<string> ya = new HashSet<string>(); foreach (Favor f in Favores.Todos) { Ver.Si(ya.Add(f.Npc), "uno por personaje: " + f.Npc); Sano(f); } Ver.Si(ya.Count >= 24, "personajes con favor: " + ya.Count); int sueltos = 0; foreach (Favor f in Favores.Todos) if (f.Suelto) { sueltos++; Ver.Si(!Fichas().Npc(f.Npc).Hostil, "a los que persiguen los pone el director: " + f.Npc); } Ver.Si(sueltos >= 14, "sueltos " + sueltos);
            foreach (Favor[] c in Favores.Cadenas) { Ver.Si(c.Length >= 2 && c.Length <= 3, "máximo tres pasos"); foreach (Favor f in c) Sano(f); for (int i = 0; i + 1 < c.Length; i++) { bool lo = false; foreach (string d in c[i + 1].Da.Split('+')) lo |= c[i].Como == ComoFavor.Lucas ? d.StartsWith("lucas:") : d.StartsWith("item:") && c[i].Sirve(d.Substring(5).Split('*')[0]); Ver.Si(lo, "el " + c[i + 1].Npc + " da lo que pide el " + c[i].Npc); } }
        }
        [Prueba] static void CadaFavorSeCumpleYPremiaUnaVez()
        {
            foreach (Favor f in Favores.Todos)
            {
                Plaza p = null; Npc n = null; for (int s = 5; s < 25 && (n == null || p.F.Quiere(n) != f); s++) { p = new Plaza("lillo,pablo", s); n = p.Trae(f.Npc); } Ver.Si(p.F.Quiere(n) == f, f.Npc + " no sale con lo suyo"); Monito m = p.T.M(0); p.Vacia(m); m.Items[2] = "celular:lillo"; m.Cantidad[2] = 1; m.Bateria = 90f; m.Vida = 40f; m.Recarga = 30f; m.Sueno = 50f; p.T.Correr(0.2f); string id = f.Npc; Ver.Si(p.T.Hubo(e => e.Tipo == TipoEvento.Efecto && e.Txt == "antojo:" + f.Clave && e.A == n.Id && e.N > 0f), id + " muestra lo que quiere"); if (f.Como == ComoFavor.Lucas) p.S.DarPlata(m, 5); if (f.Como == ComoFavor.Cosa) { m.Items[3] = f.Clave; m.Cantidad[3] = 2; } int plata = m.Plata; p.T.Pon(m, n.Pos.X, n.Pos.Z - 1.5f); p.T.Correr(0.1f);
                Ver.Si(m.Aviso != "" && m.Aviso != "¿Qué necesita?", id + " ofrece cumplir: " + m.Aviso); p.T.Ent(0, new V2(0, 0), Boton.Usar); p.T.Correr(Math.Max(0.2f, f.Como == ComoFavor.Gesto || f.Como == ComoFavor.Encargo ? f.Cuanto > 5f ? 0.8f : f.Cuanto + 0.2f : 0.2f)); p.T.Suelta(); if (f.Como == ComoFavor.Rato) p.T.Correr(f.Cuanto + 0.3f, () => p.T.Pon(m, n.Pos.X, n.Pos.Z - 1.5f));
                if (f.Como == ComoFavor.Encargo) { Ver.Si(m.TieneItem("encargo"), id + " te pasa el encargo"); Evento q = p.T.E.FindLast(e => e.Tipo == TipoEvento.Punto && e.A == ModuloFavores.PuntoEncargo && e.B == 1); p.T.Pon(m, q.Pos.X + 1f, q.Pos.Z); p.T.Correr(0.1f); Ver.Si(m.Aviso == "Entregarle el encargo", id + ": " + m.Aviso); p.T.Aprieta(0, Boton.Usar); Ver.Si(!m.TieneItem("encargo"), id + " entregado"); }
                p.T.Correr(0.1f); Ver.Si(p.F.Hechos == 1 && p.T.Avisos.Contains("favor:" + id), id + " cumplido"); Ver.Si(m.Paradas.Contains("favor_" + id), id + " cuenta como parada"); Ver.Si(p.T.Hubo(e => e.Tipo == TipoEvento.Efecto && e.Txt == "favor:" + id + "|" + f.Da && e.A == m.Id), id + " avisa a la pantalla"); if (f.Como == ComoFavor.Cosa) Ver.Si(m.Cantidad[3] >= 1 && m.Items[3] != null, id + " gasta uno solo");
                foreach (string d in f.Da.Split('+')) { string[] x = d.Split(':'); switch (x[0]) { case "lucas": Ver.Si(m.Plata >= plata - (f.Como == ComoFavor.Lucas ? (int)f.Cuanto : 0) + int.Parse(x[1]), id + " paga " + m.Plata); break; case "item": { string it = x[1].Split('*')[0]; Ver.Si(m.TieneItem(it) || p.S.Objetos.Exists(o => o.Item == it), id + " da " + it); break; } case "vida": Ver.Si(m.Vida > 44f, id + " cura " + m.Vida); break; case "poder": Ver.Si(m.Recarga <= 0f, id + " carga el poder"); break; case "sueno": Ver.Si(m.Sueno < 45f, id + " despeja"); break; case "pacos": Ver.Si(m.Tiene("pase"), id + " da pase"); break; case "angel": Ver.Si(p.F.ConAngel(m), id + " te cuida"); break; case "escolta": Ver.Si(p.S.Npcs.Exists(q => q.Ficha.Id == id && q.Dueno == -1 && !q.Borrar), id + " te acompaña"); break; } }
                int antes = p.T.Avisos.FindAll(a => a == "favor:" + id).Count; for (int i = 0; i < 4; i++) { m.Items[3] = f.Clave; m.Cantidad[3] = 1; p.T.Aprieta(0, Boton.Usar); } Ver.Si(antes == 1 && p.T.Avisos.FindAll(a => a == "favor:" + id).Count == 1, id + " una sola vez"); Npc h = p.S.Buscar(n.Id) as Npc; if (Fichas().Npc(id).Hostil) { Ver.Si(p.F.Amiga(id) && h.Tiene("encantada"), id + " queda en paz"); float v = m.Vida; p.S.Danar(m, h, 20f, "x"); Ver.Si(m.Vida == v, id + " ya no hace daño"); }
            }
        }
        [Prueba] static void LosQuePersiguenSeEnojanSiLesPegas()
        {
            Plaza p = new Plaza("lillo"); Monito m = p.T.M(0); Npc n = p.Trae("choro_copec"); m.Items[3] = "completo"; m.Cantidad[3] = 1; p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Amiga("choro_copec"), "en paz"); p.T.Correr(30f); Ver.Si(n.Tiene("encantada"), "le dura"); p.T.Pon(m, n.Pos.X, n.Pos.Z - 1f); p.T.Aprieta(0, Boton.Golpe, 3, 0f); Ver.Si(!p.F.Amiga("choro_copec"), "le pegaste: se acabó"); float v = m.Vida; p.S.Danar(m, n, 10f, "x"); Ver.Si(m.Vida < v, "vuelve a pegar");
        }
        [Prueba] static void ElBolsilloElChocolateYLoQueNoSirve()
        {
            Plaza p = new Plaza("lillo"); Monito m = p.T.M(0); p.Vacia(m); m.Items[0] = "cargador"; m.Cantidad[0] = 1; p.Trae("dj"); p.T.Correr(0.1f); Ver.Si(m.Aviso.StartsWith("Sacar del bolsillo"), "está en el bolsillo: " + m.Aviso); p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Hechos == 0 && m.CasillaDe("cargador") >= 2, "primero a la mano"); p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Hechos == 1, "y después se da");
            p = new Plaza("lillo"); m = p.T.M(0); p.Trae("bartender"); m.Items[3] = "chela"; m.Cantidad[3] = 1; p.T.Correr(0.1f); Ver.Si(m.Aviso == "¿Qué necesita?", "eso no lo quiere: " + m.Aviso); p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Hechos == 0 && m.TieneItem("chela") && p.T.Toast("quiere agua"), "lo cuenta y no se queda con nada"); m.Items[3] = "chocolate_dubai"; m.Cantidad[3] = 1; p.T.Correr(0.1f); Ver.Si(m.Aviso.Contains("chocolate de Dubái"), "el chocolate vale por cualquiera"); p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Hechos == 1 && !m.TieneItem("chocolate_dubai"), "y se gasta");
            p = new Plaza("lillo"); m = p.T.M(0); p.Trae("bruja_tarot"); p.T.Correr(0.1f); p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Hechos == 0 && p.T.Toast("quiere 1 luca"), "sin plata no hay lectura"); p = new Plaza("lillo"); m = p.T.M(0); m.Bateria = 5f; p.Trae("la_ex"); p.T.Correr(0.1f); Ver.Si(m.Aviso == "¿Qué necesita?", "sin batería no se presta");
        }
        [Prueba] static void HayQueQuedarseHastaElFinal()
        {
            Plaza p = new Plaza("lillo"); Monito m = p.T.M(0); Npc n = p.Trae("el_pegote"); p.T.Aprieta(0, Boton.Usar); p.T.Correr(4f); Ver.Si(p.T.Hubo(e => e.Txt == "antojo:escucha" && e.B > 25), "se ve cuánto falta"); p.T.Pon(m, 20, 40); p.T.Correr(0.2f); Ver.Si(p.T.Toast("a medias") && p.F.Hechos == 0, "si te vas, no vale"); p.T.Pon(m, n.Pos.X, n.Pos.Z - 1.5f); p.T.Correr(0.1f); p.T.Aprieta(0, Boton.Usar); p.T.Correr(10.3f); Ver.Si(p.F.Hechos == 1, "pero puedes partir de nuevo");
            p = new Plaza("lillo"); m = p.T.M(0); n = p.Trae("funado_cobs"); p.T.Aprieta(0, Boton.Usar); p.T.Correr(1f); m.Linterna = true; p.T.Correr(0.2f); Ver.Si(p.F.Hechos == 0 && p.T.Hubo(e => e.Tipo == TipoEvento.Decir && e.Txt.Contains("GRABANDO")), "sin grabarlo");
        }
        [Prueba] static void ElEncargoSePuedeCaerYLoEntregaOtro()
        {
            Plaza p = new Plaza("lillo,pablo"); Monito m = p.T.M(0), b = p.T.M(1); p.Vacia(b); p.Trae("promotora"); p.T.Ent(0, new V2(0, 0), Boton.Usar); p.T.Correr(0.8f); p.T.Suelta(); Ver.Si(m.TieneItem("encargo:promotora"), "lo lleva en la mano"); Evento q = p.T.E.FindLast(e => e.Tipo == TipoEvento.Punto && e.A == ModuloFavores.PuntoEncargo); float d = V2.Dist(q.Pos.XZ, m.Pos.XZ); Ver.Si(d > 25f && d < 130f, "queda a mano: " + d);
            Objeto o = p.S.AlSuelo(m, m.CasillaDe("encargo:promotora")); Ver.Si(p.S.Recoger(b, o), "lo recoge otro"); p.T.Pon(b, q.Pos.X + 1f, q.Pos.Z); p.T.Correr(0.1f); p.T.Aprieta(1, Boton.Usar); Ver.Si(p.F.Hechos == 1 && b.Plata == 2 && m.Plata == 0, "cobra el que entregó"); Ver.Si(p.T.Hubo(e => e.Tipo == TipoEvento.Punto && e.A == ModuloFavores.PuntoEncargo && e.B == 0), "se borra el punto");
            p = new Plaza("lillo"); m = p.T.M(0); p.Trae("la_cobra"); p.T.Ent(0, new V2(0, 0), Boton.Usar); p.T.Correr(0.8f); p.T.Suelta(); p.T.Correr(61f); Ver.Si(!m.TieneItem("encargo") && p.T.Toast("Se cansó de esperar") && m.Plata == 0, "si no llegas, no hay premio"); p.T.Correr(30f); Ver.Si(p.S.Npcs.FindAll(x => x.Dueno == -1 && x.Mente != null && x.Mente.GetType().Name == "Antojo" && x.Caduca >= 0f).Count == 0, "no deja gente dando vueltas");
        }
        [Prueba] static void UnaCadenaDeTresPasos()
        {
            int largas = 0; for (int s = 1; s <= 24; s++)
            {
                Plaza p = new Plaza("lillo", s); Monito m = p.T.M(0); Favor[] c = null; p.T.Correr(0.1f); foreach (Favor[] x in Favores.Cadenas) { Npc t = p.S.CrearNpc(x[0].Npc, new V2(100, -100)); bool es = p.F.Forzar(t); if (es && ReferenceEquals(p.F.Quiere(t), x[0])) { c = x; t.Borrar = true; break; } t.Borrar = true; } if (c == null) continue; if (c.Length < 3) continue; largas++;
                Npc arriba = p.S.CrearNpc(c[0].Npc, new V2(0, 41.5f)); p.T.Pon(m, 0, 40); p.T.Correr(1.2f); Ver.Si(p.F.Quiere(arriba) == c[0], "semilla " + s + ": el primero espera"); p.T.Correr(3f); Ver.Si(p.T.Hubo(e => e.Tipo == TipoEvento.Toast && e.Txt.Contains(" tiene")), "cuenta quién lo tiene");
                Npc medio = p.S.Npcs.Find(n => p.F.Quiere(n) == c[1]); Ver.Si(medio != null, "aparece el segundo: " + c[1].Npc); p.T.Pon(m, medio.Pos.X + 1.4f, medio.Pos.Z); p.T.Correr(3f); Npc ultimo = p.S.Npcs.Find(n => p.F.Quiere(n) == c[2]); Ver.Si(ultimo != null, "aparece el tercero: " + c[2].Npc);
                p.Vacia(m); m.Items[2] = "celular:lillo"; m.Cantidad[2] = 1; m.Bateria = 80f; p.T.Pon(m, ultimo.Pos.X + 1.4f, ultimo.Pos.Z); p.T.Correr(0.2f); p.T.Ent(0, new V2(0, 0), Boton.Usar); p.T.Correr(c[2].Cuanto + 0.3f); p.T.Suelta(); Ver.Si(p.F.Hechos == 1, "el tercero no pide nada que haya que comprar: " + c[2].Npc);
                p.T.Pon(m, medio.Pos.X + 1.4f, medio.Pos.Z); p.T.Correr(0.2f); for (int i = 0; i < 2 && p.F.Hechos < 2; i++) p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Hechos == 2, "con eso cumples el segundo: " + c[1].Npc + ", lleva " + string.Join(",", m.Items) + " aviso " + m.Aviso);
                if (string.IsNullOrEmpty(m.Items[2]) || string.IsNullOrEmpty(m.Items[3]) || true) for (int i = 2; i < 4; i++) if (m.Items[i] != null && !c[0].Sirve(m.Items[i])) { Objeto o = p.S.Objetos.Find(q => c[0].Sirve(q.Item)); if (m.CasillaDe(c[0].Clave) < 0 && o != null) { m.Items[i] = null; m.Cantidad[i] = 0; p.S.Recoger(m, o); } }
                p.T.Pon(m, arriba.Pos.X, arriba.Pos.Z - 1.4f); p.T.Correr(0.2f); for (int i = 0; i < 2 && p.F.Hechos < 3; i++) p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.Hechos == 3, "y con eso el primero: " + c[0].Npc + ", lleva " + string.Join(",", m.Items) + " aviso " + m.Aviso);
            } Ver.Si(largas >= 8, "cadenas de tres probadas: " + largas);
        }
        [Prueba] static void TeDespiertanTeAcompananYTeAdelantan()
        {
            Plaza p = new Plaza("lillo"); Monito m = p.T.M(0); p.Trae("velero"); m.Items[3] = "petardo"; m.Cantidad[3] = 1; p.T.Aprieta(0, Boton.Usar); Ver.Si(p.F.ConAngel(m), "ángel"); p.S.Cabecear(m); p.T.Correr(2f, null, false); Ver.Si(!m.EnPie, "todavía"); p.T.Correr(1.5f, null, false); Ver.Si(m.EnPie && !p.F.ConAngel(m), "te mueven el hombro, una vez"); p.S.Cabecear(m); p.T.Correr(5f, null, false); Ver.Si(!m.EnPie, "la segunda no");
            p = new Plaza("lillo"); m = p.T.M(0); p.Trae("quiltro"); m.Items[3] = "completo"; m.Cantidad[3] = 1; p.T.Aprieta(0, Boton.Usar); p.T.Pon(m, 60, -40); p.T.Correr(6f, () => p.T.Ent(0, new V2(0.5f, 0))); Npc q = p.S.Npcs.Find(n => n.Ficha.Id == "quiltro" && !n.Borrar); Ver.Si(q != null && V3.Dist(q.Pos, m.Pos) < 5f, "te sigue"); p.T.Suelta(); Npc e = p.S.CrearNpc("la_ex", new V2(m.Pos.X + 3f, m.Pos.Z)); e.Mente = "x"; e.Hostil = true; bool boto = false; p.T.Correr(2f, () => boto |= e.Mov.Estado == Estado.Flop); Ver.Si(boto, "y bota a la que se acerque"); p.T.Correr(75f); Ver.Si(!p.S.Npcs.Exists(n => n.Ficha.Id == "quiltro"), "al minuto se va");
            p = new Plaza("lillo"); m = p.T.M(0); p.Trae("micrero"); V2 reja = p.S.Mundo.BuscarCasa("lillo").Reja; p.T.Pon(m, 0, -160); Npc mi = p.S.Npcs.Find(n => n.Ficha.Id == "micrero"); p.S.Mandar(mi, new V2(0, -158.5f)); p.T.Correr(0.1f); m.Items[3] = "helado"; m.Cantidad[3] = 1; float antes = V2.Dist(m.Pos.XZ, reja); p.T.Aprieta(0, Boton.Usar); float d = antes - V2.Dist(m.Pos.XZ, reja); Ver.Si(d > 90f && d < 130f && m.Mov.Estado == Estado.DePie, "te adelanta: " + d);
        }
        [Prueba] static void CadaNochePidenEntreTresYCuatro()
        {
            int[] cuantos = new int[9]; int hechos = 0; HashSet<string> salieron = new HashSet<string>(); for (int s = 1; s <= 30; s++)
            {
                Plaza p = new Plaza("lillo,pablo", s, true); Azar az = new Azar(s); V2 va = new V2(0, 0); int max = 0; p.T.Correr(480f, () =>
                {
                    if (p.S.Tick % 90 == 0) va = az.EnCirculo(1f).Normal; for (int j = 0; j < 2; j++) { Monito m = p.T.M(j); if (!m.EnPie) { p.S.Revivir(m, null, 60f); if (!m.EnPie) p.S.Despertar(m, null); } m.Vida = 80f; m.Curadera = 30f; Npc c = p.S.NpcCerca(m.Pos, 120f, n => p.F.Quiere(n) != null); V2 d = c != null && j == 0 ? c.Pos.XZ - m.Pos.XZ : va; p.T.Ent(j, d.Largo > 1.4f ? d.Normal : new V2(0, 0), p.S.Tick % 130 < 100 ? Boton.Usar : Boton.Nada); if (j == 0 && c != null && p.S.Tick % 60 == 0) { Favor f = p.F.Quiere(c); if (f.Como == ComoFavor.Cosa) { m.Items[3] = f.Clave; m.Cantidad[3] = 1; } else if (f.Como == ComoFavor.Lucas && m.Plata < 3) { m.Items[0] = "billetera:lillo"; m.Cantidad[0] = 5; } m.Bateria = 80f; } }
                    if (p.S.Tick % 30 == 0) max = Math.Max(max, p.F.Vistos);
                }); Ver.Si(p.F.Cupo >= ModuloFavores.CupoMin && p.F.Cupo <= ModuloFavores.CupoMax, "cupo " + p.F.Cupo); Ver.Si(max <= p.F.Cupo, "no se pasa: " + max + " de " + p.F.Cupo); cuantos[Math.Min(8, max)]++; hechos += p.F.Hechos; foreach (string a in p.T.Avisos) if (a.StartsWith("favor:")) salieron.Add(a);
            }
            int pedidos = 0, enRango = 0; for (int i = 0; i < cuantos.Length; i++) { pedidos += i * cuantos[i]; if (i >= ModuloFavores.CupoMin && i <= ModuloFavores.CupoMax) enRango += cuantos[i]; }
            Ver.Si(enRango >= 26, "noches con " + ModuloFavores.CupoMin + " a " + ModuloFavores.CupoMax + ": " + string.Join(" ", cuantos)); Ver.Si(hechos >= pedidos * 0.85f, "se cumplen: " + hechos + " de " + pedidos); Ver.Si(salieron.Count >= 12, "variedad: " + salieron.Count);
        }
        [Prueba] static void SiLosIgnorasNoPasaNada()
        {
            Plaza p = new Plaza("lillo", 3); Monito m = p.T.M(0); float v = m.Vida; p.T.Correr(200f, () => p.T.Ent(0, Mate.Dir(p.S.Tick * 0.003f))); Ver.Si(p.F.Hechos == 0 && m.Vida >= v && m.Plata == 0 && !m.Tiene("lento"), "sigues tu camino"); Ver.Si(p.F.Vistos >= 1, "pero están");
            p = new Plaza("lillo", 3, true); m = p.T.M(0); p.Trae("curao_bandejon"); p.T.Pon(m, 0, 30); Monito a = p.S.Monitos.Find(x => x.Jugador < 0 && !x.Fantasma); p.T.Pon(a, 2, 36); p.T.Correr(3f); Ver.Si(p.T.Hubo(e => e.Tipo == TipoEvento.Decir && e.A == a.Id && e.Txt == "Ese quiere agua"), "un amigo de la máquina avisa");
        }
    }
}
