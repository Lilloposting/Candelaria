using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Cande.Pruebas
{
    /// <summary>Plan, celular, despertar, lances, items y El Regador, con las fichas de verdad (personajes.json) y un mundo plano con varios lugares.</summary>
    static partial class PruebaOla2
    {
        // ---------- armado ----------
        static string json;
        static Catalogo Fichas()
        {
            if (json == null) { const string cual = "Assets/Candelaria/Resources/Datos/personajes.json"; DirectoryInfo d = new DirectoryInfo(Directory.GetCurrentDirectory()); while (d != null && !File.Exists(Path.Combine(d.FullName, cual))) d = d.Parent; Ver.Si(d != null, "no encuentro " + cual); json = File.ReadAllText(Path.Combine(d.FullName, cual)); }
            return Catalogo.Leer(json);
        }
        static IMundo Pueblo()
        {
            MundoPlano w = new MundoPlano(); w.Lugares.Add(new Lugar { Indice = 3, Id = "mcdonalds", Nombre = "McDo", Tipo = "comida", Funcion = "cura", Pos = new V2(-80, 90), Tam = new V2(14, 10), Entrada = new V2(-80, 84) });
            w.Lugares.Add(new Lugar { Indice = 4, Id = "cerro", Nombre = "El cerro", Tipo = "parque", Funcion = "mirador", Pos = new V2(100, 100), Tam = new V2(20, 20), Entrada = new V2(100, 90) });
            w.Casas.Add(new CasaAmigo { Indice = 1, Id = "casa_abdo", Apodo = "abdo", Calle = "Av. Pedro Lira", Pos = new V2(-150, -100), Tam = new V2(12, 10), Entrada = new V2(-150, -93), Reja = new V2(-150, -86) }); return w;
        }
        sealed class Mesa
        {
            public Sala S; public ModuloPlan Plan = new ModuloPlan(); public ModuloCelular Cel = new ModuloCelular(); public ModuloDespertar Desp = new ModuloDespertar(); public ModuloExtras Ex = new ModuloExtras();
            public readonly List<Evento> E = new List<Evento>(); public readonly List<string> Avisos = new List<string>(); readonly Entrada[] ent = new Entrada[8]; ushort seq;
            /// <summary>Amigos en ese orden, uno por jugador; los de la máquina se sacan salvo que se pida.</summary>
            public Mesa(string amigos, int semilla = 7, bool maquina = false, IMundo mundo = null, params Modulo[] otros)
            {
                S = new Sala(mundo ?? Pueblo(), Fichas(), semilla); S.Con(Plan).Con(Cel).Con(Desp).Con(Ex); foreach (Modulo o in otros) S.Con(o); S.AlAviso += (c, q, t) => Avisos.Add(c + ":" + t); string[] a = amigos.Split(','); for (int i = 0; i < a.Length; i++) { S.Entrar("J" + i); }
                foreach (string x in a) for (int i = 0; i < a.Length; i++) S.Asientos[i].Ficha = "_"; for (int i = 0; i < a.Length; i++) S.Asientos[i].Ficha = a[i]; S.Empezar(semilla); while (S.Fase == Fase.Intro) S.Avanzar(); Guardar();
                if (!maquina) { foreach (Monito m in new List<Monito>(S.Monitos)) if (m.Jugador < 0) { m.Mov.Estado = Estado.Adentro; m.Llego = true; m.Donde = "casa:x"; } } foreach (Monito m in S.Monitos) { m.Curadera = 20f; m.Sueno = 0f; m.Bateria = 90f; }
            }
            void Guardar() { for (int i = 0; i < S.Eventos.Count; i++) E.Add(S.Eventos[i]); }
            public Monito M(int slot) { return AyudaDe(slot); }
            Monito AyudaDe(int slot) { foreach (Monito m in S.Monitos) if (!m.Fantasma && (m.Jugador == slot || m.SlotDueno == slot)) return m; return null; }
            public void Msj(int slot, string tipo, string txt = "", int a = 0, float n = 0f) { int k = S.Eventos.Count; S.Mensaje(slot, new MensajeCliente { Tipo = tipo, Txt = txt, A = a, N = n }); for (int i = k; i < S.Eventos.Count; i++) E.Add(S.Eventos[i]); }
            public bool Forzar(string id, Monito foco) { int k = S.Eventos.Count; bool ok = Ex.Forzar(id, foco); for (int i = k; i < S.Eventos.Count; i++) E.Add(S.Eventos[i]); return ok; }
            public void Ent(int slot, V2 mover, Boton b = Boton.Nada, byte casilla = 3, float rumbo = -99f) { ent[slot] = new Entrada { Mover = mover, Rumbo = rumbo > -90f ? rumbo : mover.Largo2 > 0f ? Mate.Rumbo(mover) : 0f, Botones = b, Casilla = casilla }; }
            public void Suelta() { for (int i = 0; i < 8; i++) ent[i] = new Entrada { Casilla = 3, Rumbo = ent[i].Rumbo }; }
            /// <summary>Corre mandando la entrada de cada uno. Nadie se queda dormido por estar quieto en una prueba, salvo que se pida.</summary>
            public void Correr(float seg, Action cada = null, bool despiertos = true)
            { int n = (int)(seg * Reglas.Hz + 0.5f); for (int i = 0; i < n && S.Fase == Fase.Run; i++) { if (cada != null) cada(); seq++; for (int k = 0; k < 8; k++) if (S.Asientos[k] != null) { Entrada e = ent[k]; e.Seq = seq; S.Entrada(k, e); } if (despiertos) foreach (Monito m in S.Monitos) { m.Quieto = 0f; if (m.Sueno > 60f && m.EnPie) m.Sueno = 60f; m.Waja = 0f; } S.Avanzar(); Guardar(); } }
            public void Aprieta(int slot, Boton b, byte casilla = 3, float rumbo = 0f) { Ent(slot, new V2(0, 0), Boton.Nada, casilla, rumbo); Correr(0.07f); Ent(slot, new V2(0, 0), b, casilla, rumbo); Correr(0.07f); Ent(slot, new V2(0, 0), Boton.Nada, casilla, rumbo); Correr(0.07f); }
            public void Pon(Monito m, float x, float z, float rumbo = 0f) { S.Mandar(m, new V2(x, z)); m.Mov.Rumbo = m.Rumbo = rumbo; if (m.Vivo && m.EnPie) m.Mov.Estado = Estado.DePie; }
            public void Mano(Monito m, string item, int n = 1) { m.Items[3] = item; m.Cantidad[3] = n; }
            /// <summary>Hace algo entre dos ticks sin perder lo que avisa la sala.</summary>
            public void Hacer(Action que) { int k = S.Eventos.Count; que(); for (int i = k; i < S.Eventos.Count; i++) E.Add(S.Eventos[i]); }
            public void Dormir(Monito m) { S.Cabecear(m); S.Terminar(m, ""); }
            public bool Hubo(Predicate<Evento> p) { return E.Exists(p); }
            public int Cuantos(Predicate<Evento> p) { return E.FindAll(p).Count; }
            public bool Tel(string parte) { return E.Exists(e => e.Tipo == TipoEvento.Telefono && e.Txt.Contains(parte)); }
            public bool Toast(string parte) { return E.Exists(e => e.Tipo == TipoEvento.Toast && e.Txt.Contains(parte)); }
        }
        static float Rumbo(Monito de, Monito a) { return Mate.Rumbo(a.Mov.Pos.XZ - de.Mov.Pos.XZ); }

        // ---------- plan ----------
        [Prueba] static void VotanAlSalirYSaleElPlan()
        {
            Mesa t = new Mesa("lillo,pablo"); t.Correr(0.1f); Ver.Cerca(t.Plan.Queda, 15f, 0.3f, "se abre la votación al salir"); t.Msj(0, "votar", "lugar:nada"); t.Msj(0, "votar", "lugar:mcdonalds"); t.Msj(1, "votar", "lugar:mcdonalds"); t.Correr(0.1f); Ver.Si(t.Plan.Queda < 3f, "votaron todos: cierra antes " + t.Plan.Queda);
            Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Votos && e.Txt == "0=lugar:mcdonalds;1=lugar:mcdonalds"), "manda los votos"); t.Correr(3f); Ver.Si(t.Plan.Plan == "lugar:mcdonalds" && t.Plan.Queda <= 0f, "el plan es el McDo: " + t.Plan.Plan); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Punto && e.A == -1 && e.B == 1 && e.Txt == "lugar:mcdonalds"), "queda marcado"); Ver.Si(t.Avisos.Contains("plan:lugar:mcdonalds"), "avisa a los demás módulos"); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Votos && e.N <= 0f), "avisa que se cerró");
        }
        [Prueba] static void EmpateLoGanaElPrimeroYSinVotosCadaUnoALaSuya()
        {
            Mesa t = new Mesa("lillo,pablo"); t.Correr(1f); t.Msj(0, "votar", "casa:abdo"); t.Correr(1f); t.Msj(1, "votar", "lugar:mcdonalds"); t.Correr(3f); Ver.Si(t.Plan.Plan == "casa:abdo", "empate: el primero " + t.Plan.Plan);
            Mesa q = new Mesa("lillo,pablo"); q.Correr(16f); Ver.Si(q.Plan.Plan == "" && q.Plan.Queda <= 0f && q.Toast("Cada uno a la suya"), "sin votos no hay plan");
            Mesa v = new Mesa("lillo,pablo"); v.Correr(0.5f); v.Msj(0, "votar", ""); v.Msj(1, "votar", ""); v.Correr(3f); Ver.Si(v.Plan.Plan == "", "votar vacío es cada uno a la suya");
        }
        [Prueba] static void NoSePuedeVotarACadaRato()
        {
            Mesa t = new Mesa("lillo,pablo"); t.Correr(16f); int n = t.Plan.Votaciones; for (int i = 0; i < 20; i++) { t.Msj(0, "votar", "casa:abdo"); t.Correr(0.5f); } Ver.Si(t.Plan.Votaciones == n && t.Toast("Recién votaron"), "hay que esperar"); t.Correr(32f); t.M(0).Items[2] = null; t.M(0).Cantidad[2] = 0; t.Msj(0, "votar", "casa:abdo"); Ver.Si(t.Plan.Votaciones == n, "sin celular no se propone"); t.Msj(1, "votar", "casa:abdo"); Ver.Si(t.Plan.Votaciones == n + 1 && t.Plan.Queda > 10f, "después se puede proponer otro plan"); t.Correr(13f); Ver.Si(t.Plan.Plan == "casa:abdo", "y gana: " + t.Plan.Plan);
        }
        [Prueba] static void PuntoDeCadaUno()
        {
            Mesa t = new Mesa("lillo,pablo,tala"); t.Correr(16f); t.Msj(0, "punto", "|-80|85"); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Punto && e.A == 0 && e.B == 1 && e.Txt == "lugar:mcdonalds" && Math.Abs(e.N - 90f) < 1f), "le pone el nombre del lugar"); t.Msj(0, "punto", "acá|1|2"); Ver.Si(t.Cuantos(e => e.Tipo == TipoEvento.Punto && e.A == 0 && e.B == 1) == 1, "no se puede llenar de puntos");
            foreach (string malo in new[] { "x", "a|NaN|3", "a|1", "||", "a|Infinity|2", "|" }) t.Msj(1, "punto", malo); Ver.Si(!t.Plan.HayPunto(t.M(1)), "lo que no se entiende se ignora"); t.Msj(1, "punto", "aquí | hay ; cosas|99999|-20"); t.Correr(0.2f); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Punto && e.A == 1 && e.B == 1 && e.Pos.X <= 200f && !e.Txt.Contains("|") && !e.Txt.Contains(";")), "queda dentro del mapa y con el texto limpio");
            t.Msj(1, "responder", "", 0, 1f); t.Msj(1, "responder", "", 0, 1f); Ver.Si(t.Cuantos(e => e.Tipo == TipoEvento.Punto && e.A == 0 && e.B == 2 && e.N == 1f) == 1, "voy, una sola vez"); t.Msj(2, "responder", "", 0, 0f); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Punto && e.A == 0 && e.B == 3 && e.N == 2f), "paso");
            t.Msj(2, "punto", "mi punto|50|50"); t.Correr(46f); Ver.Si(!t.Plan.HayPunto(t.M(2)) && t.Plan.HayPunto(t.M(0)), "el de Tala dura la mitad"); t.Pon(t.M(0), -80, 80); t.Correr(0.2f); Ver.Si(!t.Plan.HayPunto(t.M(0)) && t.Hubo(e => e.Tipo == TipoEvento.Punto && e.A == 0 && e.B == 0), "al llegar se borra"); t.Msj(1, "punto", ""); Ver.Si(!t.Plan.HayPunto(t.M(1)), "vacío lo borra");
        }
        [Prueba] static void SugiereAlVerUnLugar()
        { Mesa t = new Mesa("lillo"); t.Correr(18f); t.Pon(t.M(0), -80, 50); t.Correr(1f); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Punto && e.B == 4 && e.Txt == "lugar:mcdonalds" && e.Para == 0), "ofrece marcarlo"); Ver.Si(!t.Toast("Vi el McDo"), "sin repetirlo en un aviso"); t.Correr(45f); Ver.Si(t.Cuantos(e => e.Tipo == TipoEvento.Punto && e.B == 4 && e.Txt == "lugar:mcdonalds") == 1, "una sola vez"); }
        [Prueba] static void ElPlanSeCumpleYPremiaUnaVez()
        {
            Mesa t = new Mesa("lillo,pablo"); t.Plan.PonerPlan(""); t.Correr(16f); t.Pon(t.M(0), 0, 0); t.Pon(t.M(1), 0, 2); t.Plan.PonerPlan("lugar:mcdonalds"); t.M(0).Sueno = t.M(1).Sueno = 50f; t.Pon(t.M(0), -80, 80); t.Correr(1f); Ver.Si(t.M(0).Sueno < 42f && t.M(1).Sueno > 49f, "premia al que llegó: " + t.M(0).Sueno); Ver.Si(t.Avisos.Contains("plan_cumplido:lugar:mcdonalds"), "avisa");
            for (int i = 0; i < 6; i++) { t.Pon(t.M(0), 0, 0); t.Plan.PonerPlan("lugar:mcdonalds"); t.Correr(0.3f); t.Pon(t.M(0), -80, 80); t.Correr(1f); } Ver.Si(t.Avisos.FindAll(a => a == "plan_cumplido:lugar:mcdonalds").Count == 1, "el mismo lugar no premia dos veces");
            int v = t.Plan.Votaciones; t.Pon(t.M(0), 60, -90); t.Pon(t.M(1), 62, -90); t.Correr(45f); Ver.Si(t.Plan.Votaciones == v + 1 && t.Toast("¿Y ahora dónde?"), "al irse se vota de nuevo");
        }
        [Prueba] static void LosDeLaMaquinaVotanYMarcan()
        {
            int votos = 0, marcas = 0, voy = 0; for (int s = 1; s <= 6; s++) { Mesa t = new Mesa("lillo", s, true); t.Correr(15.5f); if (t.Hubo(e => e.Tipo == TipoEvento.Votos && e.Txt.Contains("1") && e.Txt.Contains("="))) votos++; t.Msj(0, "punto", "|60|28"); t.Correr(5f); if (t.Hubo(e => e.Tipo == TipoEvento.Punto && e.A == 0 && (e.B == 2 || e.B == 3))) voy++; foreach (Monito m in t.S.Monitos) if (m.Jugador < 0) t.Pon(m, 60, 60); t.Correr(120f, () => { foreach (Monito m in t.S.Monitos) m.Sueno = 5f; }); if (t.Hubo(e => e.Tipo == TipoEvento.Punto && e.A >= 100 && e.B == 1)) marcas++; }
            Ver.Si(votos >= 5, "votan " + votos); Ver.Si(voy >= 4, "contestan " + voy); Ver.Si(marcas >= 3, "marcan " + marcas);
        }

        // ---------- casino ----------
        [Prueba] static void LaCasaSeQuedaConCercaDelCincoPorCiento()
        {
            foreach (int j in new[] { 0, 1, 17, 36, 100, 101, 102, 103, 104, 105, 110, 111, 112 }) { float s = 0f; for (int n = 0; n <= 36; n++) s += Casino.Ruleta(n, j); Ver.Cerca(s / 37f, 0.95f, 0.012f, "ruleta, jugada " + j); }
            double tr = 0; for (int a = 0; a < 6; a++) for (int b = 0; b < 6; b++) for (int c = 0; c < 6; c++) tr += Casino.Traga(a, b, c) * (double)(Casino.Posiciones[a] * Casino.Posiciones[b] * Casino.Posiciones[c]) / 8000.0; Ver.Cerca((float)tr, 0.95f, 0.01f, "tragamonedas");
            Azar az = new Azar(5); int[] llega = new int[5]; float[] x = { 1.2f, 2f, 3f, 10f, 40f }; const int N = 600000; for (int i = 0; i < N; i++) { float c = Casino.Caida(az); Ver.Si(c >= 1f, "nunca bajo 1"); for (int k = 0; k < x.Length; k++) if (c >= x[k]) llega[k]++; } for (int k = 0; k < x.Length; k++) Ver.Cerca(llega[k] / (float)N * x[k], 0.95f, x[k] > 20f ? 0.04f : 0.015f, "avioncito retirándose en " + x[k]);
        }
        [Prueba] static void CasinoSoloConDolares()
        {
            Mesa t = new Mesa("pablo,lillo"); Monito p = t.M(0), l = t.M(1); Ver.Si(p.Dolares == 5000 && l.Dolares == 0, "solo Pablo tiene"); int plata = p.Plata; t.Msj(1, "casino", "ruleta", 100, 100f); Ver.Si(l.Dolares == 0 && t.Tel("casino|aviso|No tienes dólares"), "Lillo no puede");
            foreach (int a in new[] { -500, 0, 9, 50001, 5001, int.MinValue, int.MaxValue }) t.Msj(0, "casino", "ruleta", a, 100f); t.Msj(0, "casino", "ruleta", 100, 77f); t.Msj(0, "casino", "ruleta", 100, float.NaN); Ver.Si(p.Dolares == 5000, "apuestas raras no pasan: " + p.Dolares);
            t.Msj(0, "casino", "ruleta", 100, 100f); int d = p.Dolares; Ver.Si(d == 4900 || d == 5095, "se juega: " + d); for (int i = 0; i < 10; i++) t.Msj(0, "casino", "ruleta", 100, 100f); Ver.Si(p.Dolares == d, "de a una cada 1,5 s"); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Telefono && e.Txt.StartsWith("casino|ruleta|") && e.A == d && e.Para == 0), "cuenta el resultado"); Ver.Si(p.Plata == plata, "los dólares no son lucas");
            p.Sueno = 50f; float s0 = 50f; float jugado = 0f; for (int i = 0; i < 40; i++) { p.Dolares = 5000; t.Msj(0, "casino", "tragamonedas", 100); t.Correr(1.6f); jugado += 1.6f; } Ver.Si(p.Sueno > s0 + 4f, "apostar no reemplaza a parar en ninguna parte: " + p.Sueno); Ver.Si(p.Bateria < 75f, "gasta batería " + p.Bateria);
            t.S.AlSuelo(p, p.CasillaDe("celular")); p.Dolares = 5000; t.Msj(0, "casino", "ruleta", 100, 100f); Ver.Si(p.Dolares == 5000 && t.Toast("Sin celular no hay casino"), "sin celular no hay casino");
        }
        [Prueba] static void ElAvioncitoLoManejaLaSala()
        {
            Mesa t = new Mesa("pablo"); Monito p = t.M(0); int cayo = 0, cobro = 0, auto = 0; p.Dolares = 1000000;
            for (int i = 0; i < 60; i++)
            {
                p.Bateria = 90f; int antes = p.Dolares; bool solo = i % 2 == 0; int k = t.E.Count; t.Msj(0, "casino", "avion", 1000, solo ? 1.5f : 0f); Ver.Si(p.Dolares == antes - 1000, "descuenta al despegar"); t.Msj(0, "casino", "ruleta", 100, 100f); Ver.Si(p.Dolares == antes - 1000, "con el avión en el aire no se juega otra cosa"); t.Correr(1.7f); if (!solo) t.Msj(0, "casino", "avion", 0, 1f); t.Correr(2.2f); int neto = p.Dolares - antes;
                Evento fin = t.E.FindLast(e => e.Tipo == TipoEvento.Telefono && (e.Txt.StartsWith("casino|avion|cobro:") || e.Txt.StartsWith("casino|avion|cayo:"))); if (fin.Txt.Contains("cayo")) { cayo++; Ver.Si(neto == -1000 && fin.N == 0f, "cayó: pierde"); } else if (solo) { auto++; Ver.Si(neto == 500, "retiro automático en 1.5: " + neto); } else { cobro++; Ver.Si(neto > 200 && neto < 290, "a mano cerca de 1,25: " + neto); }
            }
            Ver.Si(cayo > 5 && cobro > 12 && auto > 10, "pasa de todo " + cayo + " " + cobro + " " + auto); t.Msj(0, "casino", "avion", 0, 1f); int d = p.Dolares; t.Correr(0.1f); Ver.Si(p.Dolares == d, "sin avión no hay nada que cobrar");
        }
        [Prueba] static void PrestarNoCreaDolaresYElMillonDaUnaLuca()
        {
            Mesa t = new Mesa("pablo,lillo,abdo"); Monito p = t.M(0), l = t.M(1); t.Msj(0, "casino", "prestar", 1200, 1f); Ver.Si(p.Dolares == 3800 && l.Dolares == 1200, "presta"); t.Correr(1.2f); t.Msj(1, "casino", "prestar", -500, 0f); t.Correr(1.2f); t.Msj(1, "casino", "prestar", 1201, 0f); t.Correr(1.2f); t.Msj(1, "casino", "prestar", 100, 1f); t.Correr(1.2f); t.Msj(1, "casino", "prestar", 100, 6f); Ver.Si(p.Dolares == 3800 && l.Dolares == 1200, "no se roba ni se inventa plata"); t.Msj(2, "casino", "pedir"); t.Msj(2, "casino", "pedir"); Ver.Si(t.Cuantos(e => e.Tipo == TipoEvento.Telefono && e.Txt.Contains("¿Me prestas") && e.Para == 0) == 1, "le llega el mensaje una vez");
            t.Msj(0, "casino", "retirar"); Ver.Si(t.Tel("Retiro mínimo"), "no se puede retirar"); int lucas = p.Plata; p.Dolares = 2500000; t.Msj(0, "casino", "retirar"); t.Msj(0, "casino", "retirar"); Ver.Si(p.Plata == lucas + 1 && p.Dolares == 1500000, "un millón de dólares = 1 luca, y una sola vez: " + p.Plata + " " + p.Dolares);
            Mesa q = new Mesa("lillo", 3, true); Monito pa = q.S.NuevoMonito(q.S.Fichas.Jugable("pablo")); pa.Dolares = 5000; pa.Bateria = 90f; foreach (Monito m in q.S.Monitos) if (m != pa && m.Ficha.Id == "pablo") m.Ficha = q.S.Fichas.Jugable("cleme"); q.Msj(0, "casino", "pedir"); q.Msj(0, "casino", "pedir"); Ver.Si(q.M(0).Dolares == 300 && pa.Dolares == 4700, "si a Pablo lo maneja la máquina, presta 300 una vez");
        }

        // ---------- llamar y citas ----------
        [Prueba] static void LlamarDespiertaAlQueCabecea()
        {
            Mesa t = new Mesa("lillo,pablo,abdo"); Monito a = t.M(0), b = t.M(1); t.Pon(b, 150, 150); int veces = 0; for (int i = 0; i < 5; i++) { b.Mov.Estado = Estado.DePie; t.S.Cabecear(b); t.Correr(0.5f); t.Msj(0, "llamar", "", 1); t.Msj(0, "llamar", "", 1); t.Correr(3.2f, null, false); if (b.EnPie) veces++; t.Correr(4f, null, false); } Ver.Si(veces == 3, "tres llamadas por noche y después silencio: " + veces); Ver.Si(t.Hubo(e => e.Txt == "llamada|Pablo|desperto" && e.Para == 0 && e.A == 1) && t.Hubo(e => e.Txt == "llamada|Pablo|suena"), "cuenta cómo va"); Ver.Si(a.Bateria < 85f, "gasta batería");
            if (!b.EnPie) { b.Mov.Estado = Estado.DePie; b.Llego = false; } t.Correr(6f); t.Dormir(b); t.Msj(0, "llamar", "", 1); t.Correr(3f, null, false); Ver.Si(!b.EnPie && t.Hubo(e => e.Txt == "llamada|Pablo|no_contesta"), "dormido del todo no contesta");
            Monito c = t.M(2); t.Pon(c, 50, 50); t.Correr(6.5f); t.S.AlSuelo(c, c.CasillaDe("celular")); t.Msj(0, "llamar", "", 2); Ver.Si(t.Toast("Suena botado en el suelo"), "sirve para encontrar un celular perdido"); t.S.AlSuelo(a, a.CasillaDe("celular")); t.Correr(6.5f); t.Msj(0, "llamar", "", 2); Ver.Si(t.Toast("Sin celular no puedes llamar"), "sin celular no llama");
        }
        static int Buena(string pregunta, string ops)
        { string[] b = { "Buscando un completo, ¿apañas?", "Fue un paso de baile", "Tengo un amigo que duerme en bancas", "Lo que tú invites", "Somos hartos, pero yo soy el simpático", "La que te guste a ti", "Media empanada, la otra media es sorpresa", "Pare", "Cerca. Creo que cerca", "Lo justo para escribirte" }; string[] o = ops.Split('/'); Ver.Si(o.Length == 3, "tres respuestas: " + ops); for (int i = 0; i < 3; i++) if (Array.IndexOf(b, o[i]) >= 0) return i; throw new Exception("FALLA: ninguna buena en " + ops); }
        /// <summary>Le da like hasta que contesten y responde bien (o mal). Devuelve si lo invitaron.</summary>
        static bool Conquistar(Mesa t, string app, bool bien, float seg = 200f)
        {
            Monito m = t.M(0); int visto = t.E.Count; for (float s = 0; s < seg && !t.Cel.Invitado(m); s += 4.2f) { m.Bateria = 90f; m.Curadera = 20f; t.Msj(0, app, "la_ex", 1); for (; visto < t.E.Count; visto++) { Evento e = t.E[visto]; if (e.Tipo != TipoEvento.Telefono) continue; string[] p = e.Txt.Split('|'); if (p.Length < 4 || p[0] != (app == "like" ? "instagram" : "tinder")) continue; int k = Buena(p[2], p[3]); t.Msj(0, "contestar", app, bien ? k : (k + 1) % 3); } t.Correr(4.2f); } return t.Cel.Invitado(m);
        }
        [Prueba] static void UnaMinaLoInvitaASuCasa()
        {
            int si = 0, mal = 0; Mesa ult = null; for (int s = 1; s <= 24; s++) { Mesa t = new Mesa("palacios", s); if (Conquistar(t, "swipe", true)) { si++; ult = t; } if (s % 2 == 0) { Mesa q = new Mesa("palacios", s + 50); if (Conquistar(q, "swipe", false)) mal++; } } Ver.Si(si >= 12 && si <= 23, "con labia y contestando bien resulta seguido: " + si + " de 24"); Ver.Si(mal * 2 < si, "contestando mal resulta menos: " + mal + " de 12");
            Monito m = ult.M(0); Ver.Si(ult.Hubo(e => e.Tipo == TipoEvento.Telefono && e.N == 1f && e.Pos.Largo > 1f && e.Txt.StartsWith("tinder|La Ex|")), "manda la dirección"); V3 c = ult.Cel.CasaDeCita(m); float d = V3.Dist(c, m.Pos); Ver.Si(d > 60f && d < 320f, "queda a caminata: " + d); m.Sueno = 10f; m.Paradas.Clear(); ult.Pon(m, c.X, c.Z); ult.Ent(0, new V2(0, 0)); ult.Correr(0.1f); ult.Ent(0, new V2(0, 0), Boton.Usar); ult.Correr(1.5f); Ver.Si(!m.Llego && ult.Toast("Todavía no tienes sueño"), "sin sueño no se puede"); ult.Suelta(); ult.Correr(0.2f); m.Sueno = 50f; ult.Ent(0, new V2(0, 0), Boton.Usar); ult.Correr(1.5f); Ver.Si(m.Llego && m.Donde == "mina", "termina la noche donde una mina: " + m.Donde); Ver.Si(ult.Hubo(e => e.Tipo == TipoEvento.Telefono && e.N == -1f), "borra la marca");
        }
        [Prueba] static void ElIntensoQuedaBloqueadoYLaInvitacionVence()
        {
            Mesa t = new Mesa("ian"); for (int i = 0; i < 40; i++) { t.Msj(0, "like", "", 1); t.Correr(0.55f); } Ver.Si(t.Tel("por intenso"), "se pasó de intenso"); for (int i = 0; i < 300; i++) t.Msj(0, "swipe", "la_ex", 1); Ver.Si(t.M(0).Bateria > 60f, "mandar mil likes juntos no hace nada");
            for (int s = 1; s < 30; s++) { Mesa q = new Mesa("palacios", s); if (!Conquistar(q, "like", true, 160f)) continue; int cosas = q.S.Interactuables.FindAll(i => i.Tipo == "mina").Count; Ver.Si(cosas == 1, "una puerta"); q.Correr(245f); Ver.Si(!q.Cel.Invitado(q.M(0)) && q.S.Interactuables.FindAll(i => i.Tipo == "mina").Count == 0, "a los 4 minutos ya se durmió"); for (int i = 0; i < 30; i++) { q.Msj(0, "swipe", "", 1); q.Correr(4.2f); } Ver.Si(!q.Cel.Invitado(q.M(0)), "una invitación por noche"); return; } Ver.Si(false, "nunca lo invitaron");
        }
        // ---------- despertar ----------
        /// <summary>Mundo plano con un canal hondo al poniente.</summary>
        sealed class ConCanal : IMundo
        {
            readonly IMundo b = Pueblo(); static bool Canal(float x) { return x < -100f; }
            public IList<Lugar> Lugares { get { return b.Lugares; } } public IList<CasaAmigo> Casas { get { return b.Casas; } } public IList<V3> Bancas { get { return b.Bancas; } } public V2 Min { get { return b.Min; } } public V2 Max { get { return b.Max; } }
            public Lugar BuscarLugar(string id) { return b.BuscarLugar(id); } public CasaAmigo BuscarCasa(string a) { return b.BuscarCasa(a); } public float Suelo(float x, float z, float y) { return Canal(x) ? -1.6f : 0f; }
            public V3 Mover(V3 p, V3 d, float r, float h, out Choque c) { return b.Mover(p, d, r, h, out c); } public bool Libre(V3 p, float r, float h) { return true; } public bool Ve(V3 a, V3 c) { return true; } public bool Ruta(V2 de, V2 a, List<V2> p, ModoRuta m) { return b.Ruta(de, a, p, m); } public V2 Caminable(V2 p) { return p; }
            public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return b.PuntoCalle(az, c, min, max); } public V2 PuntoAuto(V2 p, out float r) { return b.PuntoAuto(p, out r); } public bool RutaAuto(V2 de, V2 a, List<V2> p) { return b.RutaAuto(de, a, p); } public TipoSuelo Tipo(float x, float z) { return Canal(x) ? TipoSuelo.Agua : TipoSuelo.Asfalto; } public bool EnRio(float x, float z) { return false; }
            public bool SoloAuto(float x, float z) { return false; } public void AbrirReja(int c, bool a) { } public bool RejaAbierta(int c) { return false; } public void CortarPuente(int i, bool c) { } public int Puentes { get { return 0; } }
        }
        static Mesa Dormido(string amigos, int semilla = 7, IMundo mundo = null) { Mesa t = new Mesa(amigos, semilla, false, mundo); t.Correr(0.2f); t.Pon(t.M(0), 0, 50); t.Pon(t.M(1), 0, 51.2f); t.Dormir(t.M(1)); Ver.Si(t.M(1).Llego, "dormido"); return t; }
        [Prueba] static void ConAlgoEnLaMano()
        {
            Mesa t = Dormido("lillo,pablo"); Monito a = t.M(0), b = t.M(1); t.Mano(a, "agua"); t.Aprieta(0, Boton.Item); Ver.Si(b.Llego && a.TieneItem("agua") && t.Toast("Eso ya no basta"), "con agua ya no basta, y no se gasta"); t.Correr(0.1f); t.Mano(a, "chela"); t.Correr(0.1f); Ver.Si(a.Aviso.Contains("darle la chela"), "lo dice en pantalla: " + a.Aviso);
            float c = b.Curadera; t.Aprieta(0, Boton.Item); Ver.Si(b.EnPie && !b.Llego && b.Vida >= 40f && b.Curadera > c + 5f && !a.TieneItem("chela") && t.S.MonitoDe(1) == b, "la chela lo despierta y vuelve a manejarlo"); Ver.Si(t.Avisos.Contains("espabilo:chela"), "avisa cómo");
            t.Dormir(b); t.Mano(a, "piscola"); t.Aprieta(0, Boton.Item); Ver.Si(b.EnPie, "piscola en la nuca"); t.Dormir(b); foreach (string s in new[] { "chela", "piscola", "hielo", "completo" }) { t.Mano(a, s); t.Aprieta(0, Boton.Item); Ver.Si(b.Llego && a.TieneItem(s), "a la tercera no hay caso, y no se gasta: " + s); }
            t = Dormido("lillo,pablo"); a = t.M(0); b = t.M(1); t.S.Espabilar(b, a, "x", 50f); b.Curadera = 60f; t.S.Cabecear(b); t.Mano(a, "agua"); t.Aprieta(0, Boton.Item); Ver.Si(b.EnPie && b.Curadera < 40f && b.Sueno <= 60f && b.Despertadas == 1, "si recién cabecea, el agua sirve y no gasta despertada");
            t.Pon(b, 50, 50); t.Mano(a, "chela"); t.Aprieta(0, Boton.Item); Ver.Si(a.TieneItem("chela"), "sin nadie durmiendo al lado, el módulo no se mete"); int si = 0; for (int s = 1; s <= 40; s++) { Mesa q = Dormido("lillo,pablo", s); q.Mano(q.M(0), "completo"); q.Aprieta(0, Boton.Item); Ver.Si(!q.M(0).TieneItem("completo"), "se gasta"); if (q.M(1).EnPie) si++; } Ver.Si(si >= 11 && si <= 29, "el completo resulta la mitad: " + si + " de 40");
        }
        [Prueba] static void ElBesoDeLaTiaPocha()
        {
            Mesa t = Dormido("lillo,pablo,abdo"); Monito a = t.M(0), b = t.M(1), c = t.M(2); Npc w = t.S.CrearNpc("vieja_en_bata", new V2(0, 52)); w.Mente = "quieta"; Npc v = t.S.CrearNpc("tia_pocha", new V2(0, 52.5f)); t.Correr(3f); Ver.Si(b.Llego, "botado al lado de ella no basta"); t.Pon(c, 0.9f, 51); t.S.Cargar(a, b); t.S.Cargar(c, b); t.Correr(2.5f, () => { t.Pon(a, -0.8f, 51); t.Pon(c, 0.8f, 51); }); Ver.Si(!b.EnPie && a.Aviso.Contains("Tía Pocha"), "la Vieja del Pepo no besa; la Tía Pocha espera que se lo pidan: " + a.Aviso); t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(1.7f, () => { t.Pon(a, -0.8f, 51); t.Pon(c, 0.8f, 51); }); t.Suelta(); Ver.Si(b.EnPie && b.Vida >= 95f, "lo despierta un beso: " + b.Mov.Estado + " " + b.Vida); Ver.Si(t.Avisos.Contains("pegar_peste:sifilis"), "y le deja su recuerdo"); Ver.Si(a.Cargando == 0 && c.Cargando == 0, "los que cargaban quedan libres");
        }
        [Prueba] static void SirenaPoderesQuiltroYCanal()
        {
            Mesa t = Dormido("lillo,pablo"); t.S.Sonido("sirena", new V3(10, 0, 50)); t.S.Eventos.Clear(); t.Correr(0.1f); Ver.Si(t.M(1).Llego, "nada todavía"); Modulo m = new Sirenero(); Mesa u = Dormido("lillo,pablo"); u.S.Con(m); u.Correr(0.1f); Ver.Si(u.M(1).EnPie, "la sirena de los pacos lo despierta");
            foreach (string p in new[] { "risa", "grito_espanol", "animo_mi_perro" }) { Mesa q = Dormido("lillo,pablo,oriol"); q.Pon(q.M(2), 5, 50); q.S.Aviso("poder", q.M(2), "aceite"); Ver.Si(q.M(1).Llego, "otro poder no"); q.S.Aviso("poder", q.M(2), p); Ver.Si(q.M(1).EnPie, p + " lo despierta"); }
            Mesa b = Dormido("lillo,pablo"); b.S.Aviso("ruido", b.M(0), "40"); Ver.Si(b.M(1).Llego, "una bocina no despierta al que ya se durmió"); b.S.Espabilar(b.M(1), null, "x", 50); b.S.Cabecear(b.M(1)); b.S.Aviso("ruido", b.M(0), "20"); Ver.Si(!b.M(1).EnPie, "un ruido chico no"); b.S.Aviso("ruido", b.M(0), "40"); Ver.Si(b.M(1).EnPie, "al que cabecea sí");
            Mesa k = Dormido("lillo,pablo"); Npc n = k.S.CrearNpc("quiltro", new V2(0.5f, 51)); n.Mente = "quieto"; k.Correr(40f); Ver.Si(k.M(1).EnPie, "el quiltro lo lame");
            Mesa c = Dormido("lillo,pablo", 7, new ConCanal()); c.M(1).Mov.Pos = c.M(1).Pos = new V3(-120, -1.6f, 50); c.Correr(0.5f); Ver.Si(c.M(1).EnPie && c.M(1).Tiene("mojado"), "al canal: despierta mojado");
        }
        sealed class Sirenero : Modulo { bool ya; public override void Tick(float dt) { if (!ya) { ya = true; S.Sonido("sirena", new V3(10, 0, 50)); } } }
        [Prueba] static void DespertarEntreVarios()
        {
            // himno
            int solo = 0, tres = 0; for (int s = 1; s <= 30; s++) { Mesa h = Dormido("lillo,jadre,maluk,pepo", s); h.Pon(h.M(2), 1, 50); h.Pon(h.M(3), -1, 50); h.Msj(0, "despertar", "himno", 1); if (s % 2 == 0) { h.Correr(1f); h.Msj(2, "despertar", "himno", 1); h.Msj(3, "despertar", "himno", 1); } h.Correr(5.2f); if (h.M(1).EnPie) { if (s % 2 == 0) tres++; else solo++; } } Ver.Si(tres > solo - 2 && tres >= 9 && solo >= 3 && solo <= 13, "himno: solo " + solo + ", a coro " + tres + " de 15");
            Mesa t = Dormido("lillo,pablo"); t.Msj(0, "despertar", "himno", -1); t.Correr(5.2f); Ver.Si(t.M(1).EnPie, "Pablo se sabe el himno: siempre despierta"); t.Dormir(t.M(1)); t.Msj(0, "despertar", "himno", 1); t.Correr(6f); Ver.Si(!t.M(1).EnPie && t.Toast("Todavía no"), "no se puede repetir al tiro");
            // alarmas
            t = Dormido("lillo,pablo,abdo"); t.Pon(t.M(2), 1, 50.5f); t.Msj(0, "despertar", "alarmas", 1); t.Correr(12f); t.Msj(1, "posponer"); t.Correr(6f); Ver.Si(t.M(1).Llego && t.Toast("apretó posponer"), "apretó posponer: parte de nuevo"); t.Msj(1, "posponer"); t.Msj(2, "despertar", "alarmas", 1); t.Correr(6f); Ver.Si(t.M(1).EnPie, "con dos celulares va el doble de rápido y se pospone una sola vez"); Ver.Si(t.M(0).Bateria < 85f, "gasta batería");
            // arrobar
            t = Dormido("lillo,prato,abdo"); t.Pon(t.M(0), 150, 150); t.Pon(t.M(2), -150, 150); int i = 0; t.Correr(10.2f, () => { if (i++ % 2 == 0) for (int k = 0; k < 3; k++) t.Msj(0, "despertar", "arrobar", 1); }); Ver.Si(t.M(1).EnPie, "a Prato alcanza con uno que machaque: está acostumbrado");
            t = Dormido("lillo,pablo,abdo"); t.Pon(t.M(0), 150, 150); t.Pon(t.M(2), -150, 150); i = 0; t.Correr(10.5f, () => { if (i++ % 2 == 0) for (int k = 0; k < 3; k++) t.Msj(0, "despertar", "arrobar", 1); }); Ver.Si(!t.M(1).EnPie && t.Toast("Faltaron arrobas"), "uno solo no alcanza"); t.Correr(41f); t.Correr(10.2f, () => { if (i++ % 4 == 0) { t.Msj(0, "despertar", "arrobar", 1); t.Msj(2, "chat", "@pablo @pablo"); } }); Ver.Si(t.M(1).EnPie, "entre dos sí, aunque estén lejos y uno lo haga por el chat");
            // ian ha despertado
            t = Dormido("lillo,pablo,abdo"); t.Pon(t.M(0), 150, 150); t.Msj(0, "chat", "Ian ha despertado"); t.Correr(1f); Ver.Si(!t.M(1).EnPie, "falta que contesten"); t.Msj(2, "chat", "todo estaba planeado"); t.Correr(0.2f); Ver.Si(t.M(1).EnPie && t.M(1).Tiene("rapido"), "despertó creyéndose Ian"); t.Dormir(t.M(1)); t.Msj(0, "despertar", "ian", 1); Ver.Si(t.Toast("Ian ya despertó"), "una vez por noche");
            // lethal alert
            t = Dormido("lillo,pablo,abdo,maluk"); t.Pon(t.M(2), 80, 50); t.Pon(t.M(3), 90, 50); t.Pon(t.M(0), 0, 50); t.Msj(3, "chat", "LETHAL ALERT LETHAL ALERT"); t.Correr(3f); Ver.Si(!t.M(1).EnPie, "falta gente"); t.Pon(t.M(2), 1, 50); t.Correr(0.2f); Ver.Si(t.M(1).EnPie && t.M(2).Tiene("rapido"), "con Lillo falta uno menos"); t = Dormido("abdo,pablo,maluk"); t.Pon(t.M(2), 80, 50); t.Msj(0, "despertar", "quorum", 1); t.Correr(12.5f); Ver.Si(!t.M(1).EnPie && t.Toast("No hubo quórum"), "sin quórum no hay caso");
        }
        [Prueba] static void ElLineDelCda()
        {
            int agarra = 0; for (int s = 1; s <= 12; s++)
            {
                Mesa t = Dormido("lillo,pablo,abdo,maluk", s); t.Pon(t.M(2), 1.2f, 51.2f); t.Pon(t.M(3), 8, 51.2f); t.Msj(0, "despertar", "line", 1); Ver.Si(t.Toast("¡Line con"), "parte con lo que traen al salir de la disco"); Ver.Si(string.IsNullOrEmpty(t.M(0).Items[2]) && t.S.Objetos.Exists(o => o.Item == "celular:lillo"), "el celular quedó en el suelo: con los bolsillos llenos no cabe"); t.Correr(0.3f); t.Msj(2, "despertar", "line", 1); t.Correr(0.5f);
                Objeto o = t.S.CrearObjeto(TipoObjeto.Proyectil, new V3(1.5f, 1.2f, 51.2f), 5f, t.M(3).Id, "chela"); t.Correr(0.1f); Ver.Si(t.M(1).EnPie && o.Borrar && t.M(1).Vida >= 55f, "¡mía!"); if (t.M(1).TieneItem("chela")) agarra++;
            }
            Ver.Si(agarra >= 4 && agarra < 12, "a veces es pelota perdida: agarró " + agarra + " de 12"); Mesa q = Dormido("lillo,pablo"); for (int i = 2; i < 4; i++) { q.M(0).Items[i] = null; q.M(0).Cantidad[i] = 0; } q.Msj(0, "despertar", "line", 1); q.Correr(6.5f); Ver.Si(!q.M(1).EnPie && q.Toast("faltaba uno"), "uno solo no levanta a nadie");
        }
        [Prueba] static void ElTrombonHayQueSoltarloATiempo()
        {
            Mesa t = Dormido("lillo,pablo"); t.Mano(t.M(0), "trombon", 3); t.Ent(0, new V2(0, 0), Boton.Item); t.Correr(1.6f); t.Suelta(); t.Correr(0.2f); Ver.Si(t.M(1).EnPie && t.M(0).Cantidad[3] == 2, "bien soplado despierta y gasta uno"); t.Dormir(t.M(1)); t.Correr(1f); t.Ent(0, new V2(0, 0), Boton.Item); t.Correr(0.6f); t.Suelta(); t.Correr(0.2f); Ver.Si(!t.M(1).EnPie && t.M(0).Tiene("aturdido"), "mal soplado sale un pitito"); t.Correr(2f); t.Ent(0, new V2(0, 0), Boton.Item); t.Correr(4f); Ver.Si(!t.M(1).EnPie, "pasarse tampoco sirve");
        }
        [Prueba] static void NadieDespiertaMasDeDosVeces()
        {
            Mesa t = Dormido("tuto,pablo,abdo,maluk"); Monito b = t.M(1); int vueltas = 0; string[] como = { "himno", "alarmas", "arrobar", "ian", "quorum", "line" }; Azar az = new Azar(4); t.S.CrearNpc("quiltro", new V2(0.5f, 51)).Mente = "x";
            for (int i = 0; i < 40; i++) { foreach (int k in new[] { 0, 2, 3 }) { t.Pon(t.M(k), k - 1.5f, 50.5f); t.M(k).Bateria = 90f; t.Msj(k, "despertar", como[az.Entre(0, como.Length)], 1); t.Mano(t.M(k), az.Uno(new[] { "chela", "piscola", "completo", "hielo" })); t.Ent(k, new V2(0, 0), i % 2 == 0 ? Boton.Item : Boton.Nada); } t.Correr(3f); if (b.EnPie) { vueltas++; t.Dormir(b); } } Ver.Si(vueltas == 2 && b.Despertadas == 2, "dos veces y no más: " + vueltas);
        }

        // ---------- el regador ----------
        static Npc Regador(Mesa t) { return t.S.Npcs.Find(n => n.Ficha.Id == "el_regador" && !n.Borrar); }
        [Prueba] static void SiempreHayUnRegadorYSinFichaNoSeCae()
        { for (int s = 1; s <= 12; s++) { Mesa t = new Mesa("lillo", s); Ver.Si(Regador(t) != null, "hay uno en la semilla " + s); } Sala q = Armar.Sala(2, 5, null, new ModuloPlan(), new ModuloCelular(), new ModuloDespertar(), new ModuloExtras()); Armar.Correr(q, 120f); Ver.Si(q.Npcs.FindAll(n => n.Ficha.Id == "el_regador").Count == 0, "sin su ficha no aparece y el juego sigue"); }
        [Prueba] static void ElRegadorMojaAdelanteYNoAtras()
        {
            Mesa t = new Mesa("lillo,pablo,abdo"); Monito a = t.M(0), atras = t.M(1); Npc r = Regador(t); foreach (Npc n in t.S.Npcs) if (n != r) n.Borrar = true; t.Pon(t.M(2), 150, -150); t.Pon(a, 0, 100, 0f); t.S.Mandar(r, new V2(3, 106)); t.Pon(atras, 0, 60); t.Correr(3f); Ver.Si(r.Mov.Rumbo != 0f && V3.Dist(r.Pos, a.Pos) < 3f, "se acerca y se pone al lado: " + V3.Dist(r.Pos, a.Pos));
            t.Correr(2.5f, () => t.Pon(atras, (r.Mov.Pos.XZ - Mate.Dir(r.Mov.Rumbo) * 1.2f).X, (r.Mov.Pos.XZ - Mate.Dir(r.Mov.Rumbo) * 1.2f).Z)); Ver.Si(a.Tiene("mojado") && a.Es(Marca.Mojado), "el de adelante queda mojado"); Ver.Si(!atras.Tiene("mojado"), "el de atrás no"); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Efecto && e.Txt == "riega" && e.A == r.Id), "se ve la rociada");
            List<Objeto> ch = t.S.Objetos.FindAll(o => o.Item == "regador"); Ver.Si(ch.Count >= 1 && ch.Count <= 8, "charcos " + ch.Count); V2 f = Mate.Dir(r.Mov.Rumbo); foreach (Objeto o in ch) if (o.T < 1.2f) Ver.Si(V2.Punto(o.Pos.XZ - r.Mov.Pos.XZ, f) > 0f, "el charco queda adelante"); t.Pon(atras, -150, -150); t.Correr(12f); t.Correr(1f); Ver.Si(r.EstadoIA == "patrulla", "a los 10 s se despide: " + r.EstadoIA); t.Correr(20f); Ver.Si(r.EstadoIA == "patrulla" || r.Objetivo != a.Id, "no repite altiro con el mismo"); t.Correr(14f); Ver.Si(t.S.Objetos.FindAll(o => o.Item == "regador" && V3.Dist(o.Pos, a.Pos) < 5f && o.T > 13f).Count == 0, "se seca solo");
        }
        [Prueba] static void TeResbalasAlFrenteDelRegador()
        {
            int caidas = 0, caminando = 0; for (int s = 1; s <= 10; s++) { Mesa t = new Mesa("lillo,pablo", s); Monito a = t.M(0), b = t.M(1); Npc r = Regador(t); t.Pon(a, 0, 100); t.S.Mandar(r, new V2(1, 104)); t.Pon(b, 0, 60); t.Correr(6f); Ver.Si(r.EstadoIA == "conversa", "conversando"); V2 c = r.Mov.Pos.XZ + Mate.Dir(r.Mov.Rumbo) * 1.2f; b.Curadera = a.Curadera = 0f; bool corre = s % 2 == 0; b.Mov.Pila = 100f; int antes = b.Botadas; for (int k = 0; k < 3; k++) { t.Pon(b, c.X - 5f, c.Z); t.Ent(1, new V2(1, 0), corre ? Boton.Correr : Boton.Nada); t.Correr(corre ? 1.7f : 3f, () => b.Curadera = 0f); c = r.Mov.Pos.XZ + Mate.Dir(r.Mov.Rumbo) * 1.2f; } if (b.Botadas > antes) { if (corre) caidas++; else caminando++; } }
            Ver.Si(caidas >= 4, "el que pasa corriendo por delante se cae: " + caidas + " de 5"); Ver.Si(caminando == 0, "caminando no: " + caminando);
        }
        [Prueba] static void ElRegadorDespiertaSeEmocionaYLoTapaUnParaguas()
        {
            Mesa t = new Mesa("lillo,pablo"); Npc r = Regador(t); t.Pon(t.M(0), 150, -150); t.Pon(t.M(1), 0, 100); t.Dormir(t.M(1)); t.S.Mandar(r, new V2(2, 106)); t.Correr(8f); Ver.Si(t.M(1).EnPie && t.Avisos.Contains("espabilo:regador"), "le habló en la cara y despertó");
            t = new Mesa("lillo"); r = Regador(t); Monito a = t.M(0); t.Pon(a, 0, 100); t.S.Mandar(r, new V2(1, 104)); t.Correr(4f); t.E.Clear(); t.Msj(0, "chat", "¿y después qué pasó?"); t.Correr(1f); Ver.Si(t.Hubo(e => e.Txt == "riega" && e.N >= 4f), "si le contestas se emociona"); t.Mano(a, "paraguas"); t.Aprieta(0, Boton.Item); a.Sacar("mojado"); t.Correr(3f); Ver.Si(!a.Tiene("mojado") && a.TieneItem("paraguas"), "con paraguas abierto no moja"); t.Mano(a, "pasador", 3); t.Aprieta(0, Boton.Item, 3, Mate.Rumbo(r.Mov.Pos.XZ - a.Mov.Pos.XZ)); Ver.Si(r.EstadoIA == "patrulla" && a.Cantidad[3] == 2, "el pasador de diapositivas lo despide");
        }

        // ---------- lances ----------
        static void Limpio(Mesa t, string id)
        {
            Ver.Si(t.Ex.LanceActual == "", id + " no termina"); t.Correr(0.2f); Ver.Si(t.S.Interactuables.FindAll(i => i.Tipo == "lance" || i.Tipo == "encuesta").Count == 0, id + " deja teclas"); t.Correr(9f); Ver.Si(t.S.Npcs.FindAll(n => n.Mente != null && n.Mente.GetType().Name.StartsWith("Lance")).Count == 0, id + " deja gente"); Ver.Si(t.S.Autos.Count == 0, id + " deja autos"); foreach (Monito m in t.S.Monitos) if (!m.Fantasma && m.Jugador >= 0) Ver.Si(m.EnPie && m.Mov.Estado != Estado.EnAuto && !m.Tiene("quieto") && !float.IsNaN(m.Pos.X), id + " deja pegado a " + m.Ficha.Id + ": " + m.Mov.Estado);
        }
        [Prueba] static void TodosLosLancesPartenYTerminan()
        {
            string[] ids = ModuloExtras.Ids(); Ver.Si(ids.Length >= 12, "hay " + ids.Length); foreach (string id in ids) for (int s = 1; s <= 3; s++)
                {
                    Mesa t = new Mesa(s == 1 ? "risv" : "tala,risv,abdo", s, s == 3); t.Correr(62f); foreach (Npc n in t.S.Npcs) if (n.Ficha.Id == "el_regador") n.Borrar = true; if (id == "todos_abdo") { Npc e = t.S.CrearNpc("la_ex", new V2(0, 60)); e.Mente = "x"; e.Hostil = true; e.Marcar(Marca.Persiguiendo, true); t.Correr(0.1f); e.Pos = e.Mov.Pos; }
                    bool ok = false; for (int k = 0; k < 5 && !ok; k++) ok = t.Forzar(id, t.M(0)); if (!ok && (s == 1 && (id == "kick" || id == "todos_abdo"))) continue; Ver.Si(ok, id + " no parte (semilla " + s + ")"); Ver.Si(t.Ex.LanceActual == id || t.Ex.LanceActual == "", id); Azar az = new Azar(s); float seg = 0f;
                    while (t.Ex.LanceActual == id && seg < 190f) { t.Correr(1f, () => { if (t.S.Tick % 10 == 0) for (int j = 0; j < 3; j++) if (t.M(j) != null) t.Ent(j, az.Prob(0.3f) ? az.EnCirculo(1f) : new V2(0, 0), az.Prob(0.4f) ? Boton.Usar : az.Prob(0.1f) ? Boton.Golpe : Boton.Nada); }); seg += 1f; } foreach (Npc n in t.S.Npcs) if (n.Ficha.Id == "la_ex") n.Borrar = true; t.Suelta(); t.Correr(3f); foreach (Monito m in t.S.Monitos) if (!m.EnPie && m.Jugador >= 0) t.S.Revivir(m, null, 50f); Limpio(t, id); Ver.Si(seg < 189f, id + " no termina nunca");
                }
        }
        static Mesa Con(string id, string amigos, int semilla = 7, bool maquina = false) { Mesa t = new Mesa(amigos, semilla, maquina); t.Correr(62f); foreach (Npc n in t.S.Npcs) n.Borrar = true; for (int i = 0; i < amigos.Split(',').Length; i++) { t.Pon(t.M(i), i * 1.5f, 40); t.M(i).Sueno = 40f; } t.E.Clear(); bool ok = false; for (int k = 0; k < 8 && !ok; k++) ok = t.Forzar(id, t.M(0)); Ver.Si(ok, id + " no parte"); return t; }
        static V2 Donde(Mesa t, string id) { return t.E.FindLast(e => e.Txt == "lance:" + id && e.N == 1f).Pos.XZ; }
        static Interactuable Tecla(Mesa t, Monito m, string parte) { return t.S.Interactuables.Find(i => { if (i.Borrar || i.Texto == null) return false; string x = i.Texto(m); return x != null && x.Contains(parte); }); }
        [Prueba] static void Temblor()
        {
            Mesa t = Con("temblor", "lillo,pablo,abdo"); Monito a = t.M(0), b = t.M(1), c = t.M(2); t.Pon(a, 0, 40); t.Pon(b, 30, 40); t.Pon(c, 60, 40); c.Curadera = 80f; t.S.AlGolpear += (x, y) => { }; int ba = a.Botadas, bb = b.Botadas, bc = c.Botadas; float s0 = a.Sueno; t.Ent(0, new V2(0, 1), Boton.Agachar); t.Ent(1, new V2(0, 1), Boton.Correr); t.Ent(2, new V2(0, 1)); t.Correr(9.8f, () => { b.Curadera = 10f; c.Curadera = 80f; b.Mov.Pila = 100f; if (b.Pos.Z > 150f) t.Pon(b, 30, 40); });
            Ver.Si(a.Botadas == ba, "agachado no se cae"); Ver.Si(b.Botadas > bb, "corriendo sí"); Ver.Si(c.Botadas == bc, "el muy curado ni lo siente"); Ver.Si(a.Sueno < s0 - 8f, "despabila " + a.Sueno); Ver.Si(t.Hubo(e => e.Txt == "temblor" && e.Tipo == TipoEvento.Efecto), "se ve");
        }
        [Prueba] static void VentoleraEmpujaMenosAlQueSeAgacha()
        {
            Mesa t = Con("ventolera", "lillo,pablo,prato"); for (int i = 0; i < 3; i++) t.Pon(t.M(i), i * 25f - 30f, 0); V2 p0 = t.M(0).Pos.XZ, p1 = t.M(1).Pos.XZ, p2 = t.M(2).Pos.XZ; t.Ent(1, new V2(0, 0), Boton.Agachar); t.Correr(5f); float a = V2.Dist(p0, t.M(0).Pos.XZ), b = V2.Dist(p1, t.M(1).Pos.XZ), c = V2.Dist(p2, t.M(2).Pos.XZ); Ver.Cerca(a, 5.4f, 0.5f, "de pie"); Ver.Cerca(b, a * 0.4f, 0.4f, "agachado"); Ver.Cerca(c, a * 0.3f, 0.4f, "Prato"); Ver.Si(t.S.Objetos.FindAll(o => o.Item == "lucas").Count == 3, "vuelan tres lucas");
        }
        [Prueba] static void EncuestasLuzYKick()
        {
            Mesa t = Con("tengo_luz", "lillo,pablo,abdo"); t.Correr(0.5f); Ver.Si(t.M(0).Aviso.StartsWith("E: Sí"), "pregunta en pantalla: " + t.M(0).Aviso); t.Aprieta(0, Boton.Usar); t.Aprieta(1, Boton.Usar); t.Correr(10f); Ver.Si(t.Hubo(e => e.Txt == "barrio" && e.N == 1f), "ganó el sí"); foreach (Monito m in t.S.Monitos) m.Sueno = 30f; t.Correr(20f); Ver.Cerca(t.M(0).Sueno, 30f, 1f, "con luz no da sueño");
            t = Con("tengo_luz", "lillo,pablo,abdo"); t.Correr(10.5f); Ver.Si(t.Hubo(e => e.Txt == "barrio" && e.N == 0f), "nadie contestó: a oscuras"); t.Ent(0, new V2(0, 0), Boton.Agachar); t.Correr(0.5f); Ver.Si(t.M(0).Tiene("invisible") && !t.M(1).Tiene("invisible"), "a oscuras, agachado no te ven");
            t = Con("kick", "tala,pablo,abdo,maluk", 3); t.Correr(0.3f); int e0 = -1; for (int i = 0; i < 4; i++) if (t.M(i).Aviso == "") e0 = i; Ver.Si(e0 >= 0, "el acusado no vota"); for (int i = 0; i < 4; i++) if (i != e0) t.Aprieta(i, Boton.Usar); t.Correr(1f); Ver.Si(t.M(e0).Tiene("invisible") && t.Toast("Echaron a"), "lo echaron y nadie lo reconoce"); t.Correr(16f); Ver.Si(!t.M(e0).Tiene("invisible") && t.Toast("Agregaron a"), "y lo vuelven a agregar");
            t = Con("kick", "tala,pablo,abdo,maluk", 3); t.Correr(10.5f); Ver.Si(t.Toast("por partir la votación"), "sin votos, el echado es el que la partió"); Mesa solo = new Mesa("lillo"); solo.Correr(62f); Ver.Si(!solo.Ex.Forzar("kick"), "solo no hay a quién echar");
        }
        [Prueba] static void TodosSonAbdo()
        {
            Mesa t = new Mesa("lillo,abdo"); t.Correr(62f); foreach (Npc n in t.S.Npcs) n.Borrar = true; Npc e = t.S.CrearNpc("la_ex", new V2(0, 60)); e.Mente = "x"; e.Hostil = true; Ver.Si(!t.Forzar("todos_abdo", t.M(0)), "sin nadie persiguiendo no sale"); e.Marcar(Marca.Persiguiendo, true); t.M(1).Recarga = 30f; Ver.Si(t.Forzar("todos_abdo", t.M(0)), "sale"); Ver.Si(t.M(1).Recarga <= 0f && e.Tiene("aturdido"), "Abdo cargado y ellas pensando"); Ver.Si(t.M(0).Tiene("al_reves") || t.M(1).Tiene("al_reves"), "uno es Abdo −1"); int k = t.M(0).Tiene("al_reves") ? 0 : 1; t.Pon(t.M(k), 0, 0); t.Ent(k, new V2(0, 1)); t.Correr(2f); Ver.Si(t.M(k).Pos.Z < -2f, "camina al revés " + t.M(k).Pos.Z); t.M(0).SinDano = 0f; t.S.Danar(t.M(0), e, 5f, "x"); Ver.Si(t.S.Objetos.FindAll(o => o.Item == "llanto").Count == 2, "lloran todos");
        }
        [Prueba] static void Medusa()
        {
            int piedras = 0, lucas = 0; for (int s = 1; s <= 8; s++) { Mesa t = Con("medusa", "lillo,pablo", s); V2 p = Donde(t, "medusa"); for (int i = 0; i < 2; i++) { t.Pon(t.M(i), p.X + (i == 0 ? 1 : -1), p.Z); t.M(i).Sueno = 50f; } t.Aprieta(0, Boton.Usar); t.Aprieta(1, Boton.Usar); bool mirarse = s % 2 == 0; t.Ent(0, new V2(0, 0), Boton.Nada, 3, mirarse ? Mate.Rumbo(new V2(-1, 0)) : Mate.Rumbo(new V2(1, 0))); t.Ent(1, new V2(0, 0), Boton.Nada, 3, mirarse ? Mate.Rumbo(new V2(1, 0)) : Mate.Rumbo(new V2(-1, 0))); int tr = t.M(0).Tragos; t.Correr(30f); Ver.Si(t.Ex.LanceActual == "", "termina"); Ver.Si(t.M(0).Paradas.Contains("medusa"), "cuenta como parada"); if (mirarse) { Ver.Si(t.M(0).Tragos >= tr + 1 && t.M(0).Plata == 0, "si se miran, de piedra y toman"); piedras++; } else { lucas += t.M(0).Plata + t.M(1).Plata; Ver.Si(t.M(0).Tragos == tr, "mirando para afuera nadie te pilla"); } }
            Ver.Si(piedras == 4 && lucas == 16, "premio " + lucas);
        }
        [Prueba] static void ElBusPagaPocoYNoSeAbusa()
        {
            Mesa t = Con("bus", "lillo", 5); Monito m = t.M(0); V2 p = Donde(t, "bus"); int viajes = 0, cobrado = 0; float rato = 0f; while (t.Ex.LanceActual == "bus" && rato < 90f)
            { t.Pon(m, p.X, p.Z); m.Curadera = 20f; Interactuable i = Tecla(t, m, "Subirse al Bus"); if (i != null) { viajes++; i.Hacer(m); } else if ((i = Tecla(t, m, "Plantarse y cobrar 1")) != null) { int a = m.Plata; i.Hacer(m); cobrado += m.Plata - a; } else if ((i = Tecla(t, m, "Rojo")) != null) i.Hacer(m); t.Correr(0.5f); rato += 0.5f; } Ver.Si(viajes == 2 && cobrado <= 2, "dos viajes por persona: " + viajes + ", cobró " + cobrado); long total = 0; int n = 0; for (int s = 1; s <= 60; s++) { Mesa q = Con("bus", "lillo", s); Monito x = q.M(0); V2 c = Donde(q, "bus"); q.Pon(x, c.X, c.Z); for (int v = 0; v < 2; v++) { Interactuable i = Tecla(q, x, "Subirse"); if (i == null) break; n++; i.Hacer(x); for (int k = 0; k < 4; k++) { i = Tecla(q, x, k == 0 ? "Rojo" : k == 1 ? "Mayor" : k == 2 ? "Dentro" : "Pica"); if (i == null) break; i.Hacer(x); } } total += x.Plata; } Ver.Si(total < n * 1.2f, "arriesgándolo todo no conviene: " + total + " lucas en " + n + " viajes");
        }
        [Prueba] static void PiscoleandoMultaAlSobrio()
        {
            Mesa t = Con("piscoleando", "lillo,pablo"); V2 p = Donde(t, "piscoleando"); Monito a = t.M(0), b = t.M(1); t.Pon(b, p.X, p.Z + 90); a.Curadera = 30f; b.Curadera = 70f; int tr = a.Tragos; t.Pon(a, p.X - 5, p.Z + 8); t.Ent(0, new V2(1, 0), Boton.Correr); t.Correr(1.2f); t.Ent(0, new V2(0, 0)); t.Correr(4.5f); Ver.Si(a.Tragos == tr + 1 && a.Curadera > 40f, "muy sobrio: una piscola"); t.Pon(b, p.X - 5, p.Z + 8); b.Items[3] = null; t.Ent(1, new V2(1, 0), Boton.Correr); t.Correr(1.2f, () => b.Curadera = 70f); t.Ent(1, new V2(0, 0)); t.Correr(4.5f); Ver.Si(b.TieneItem("chela"), "bien curado: una para el camino"); tr = a.Tragos; t.Pon(a, p.X - 5, p.Z + 8); a.Mov.Pila = 100f; t.Ent(0, new V2(1, 0), Boton.Correr); t.Correr(1.2f); t.Suelta(); t.Correr(5f); Ver.Si(a.Tragos == tr, "una vez cada uno");
        }
        [Prueba] static void RemateAlReves()
        {
            Mesa t = Con("remate", "lillo,pablo"); V2 p = Donde(t, "remate"); Monito a = t.M(0), b = t.M(1); t.Pon(a, p.X + 1, p.Z); t.Pon(b, p.X - 1, p.Z); t.Aprieta(0, Boton.Usar); t.Aprieta(1, Boton.Usar); t.Aprieta(0, Boton.Usar); t.Correr(6.5f); Ver.Si(t.Toast("Llévalo a su auto"), "ganó el último en bajar"); Npc v = t.S.Npcs.Find(n => n.Dueno == -1 && !n.Borrar && n.Ficha.Id != "el_regador"); Objeto meta = t.S.Objetos.Find(o => o.Item == "auto_matri"); Ver.Si(v != null && meta != null, "camina a su auto"); float seg = 0f; while (t.Ex.LanceActual == "remate" && seg < 46f) { V2 d = (meta.Pos.XZ - v.Pos.XZ).Normal; t.Pon(a, v.Pos.X + d.X * 2f, v.Pos.Z + d.Z * 2f); t.Correr(0.5f); seg += 0.5f; } Ver.Si(a.Plata == 2 && b.Plata == 0, "cobra lo que ofreció: " + a.Plata);
            t = Con("remate", "lillo"); p = Donde(t, "remate"); a = t.M(0); t.Pon(a, p.X + 1, p.Z); for (int i = 0; i < 8; i++) t.Aprieta(0, Boton.Usar); t.Correr(7f); t.Pon(a, -190, -190); t.Correr(46f); Ver.Si(t.Ex.LanceActual == "" && a.Plata == 0, "si lo abandonas no paga");
        }
        [Prueba] static void MaxAmmo()
        {
            int[] n = new int[3]; for (int s = 1; s <= 30; s++) { Mesa t = Con("max_ammo", "lillo,pablo", s); V2 p = Donde(t, "max_ammo"); Monito a = t.M(0), b = t.M(1); t.Pon(a, p.X, p.Z); a.Recarga = b.Recarga = 40f; b.Mov.Pila = 5f; float bat = a.Bateria; t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(1.5f); t.Suelta(); Ver.Si(a.Bateria < bat - 2.5f, "gasta batería"); if (t.Toast("¡MAX AMMO!")) { n[0]++; Ver.Si(a.Recarga < 21f && b.Recarga < 21f, "medio poder a todos"); } else if (t.Toast("Salió Maximini")) { n[1]++; Ver.Si(!t.Toast("balos"), "es el soldadito, sin apellidos"); } else { n[2]++; Ver.Si(t.Toast("Era trampa"), "trampa"); } t.Correr(16f); Ver.Si(t.Ex.LanceActual == "", "termina"); } Ver.Si(n[0] >= 8 && n[1] >= 4 && n[2] >= 1, "sale de todo " + n[0] + " " + n[1] + " " + n[2]);
            for (int s = 1; s <= 12; s++) { Mesa t = Con("max_ammo", "risv", s); t.Pon(t.M(0), Donde(t, "max_ammo").X, Donde(t, "max_ammo").Z); t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(1.6f); Ver.Si(!t.Toast("Era trampa"), "a Risv no lo engañan"); }
        }
        [Prueba] static void Fogon()
        {
            Mesa t = Con("fogon", "lillo,pablo"); V2 p = Donde(t, "fogon"); Monito a = t.M(0); t.Pon(a, p.X + 1, p.Z); a.Vida = 50f; a.Curadera = 50f; t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(3f); t.Ent(0, new V2(0, 0)); t.Correr(0.2f); Ver.Si(a.Vida > 53f && a.Vida < 56f, "crudo " + a.Vida); t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(6f); Ver.Si(a.Aviso.Contains("SUÉLTALO"), "avisa cuándo: " + a.Aviso); t.Ent(0, new V2(0, 0)); t.Correr(0.2f); Ver.Si(a.Vida > 68f && a.Curadera < 45f, "dorado " + a.Vida); t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(9.6f); t.Suelta(); t.Correr(0.2f); Ver.Si(t.Toast("ahora es una antorcha") && a.Vida < 70f, "quemado"); float v = a.Vida; t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(7f); t.Suelta(); t.Correr(0.3f); Ver.Si(a.Vida <= v + 0.1f, "tres por persona"); a.Sueno = 30f; t.Correr(5f); Ver.Si(a.Sueno > 35f, "el calor da sueño " + a.Sueno); Ver.Si(a.Paradas.Contains("fogon"), "cuenta como parada");
        }
        [Prueba] static void GuerraDeEspadas()
        {
            Mesa t = Con("espadas", "lillo,pablo"); V2 p = Donde(t, "espadas"); Monito a = t.M(0), b = t.M(1); for (int i = 0; i < 2; i++) { t.M(i).Items[3] = null; t.M(i).Cantidad[3] = 0; t.Pon(t.M(i), p.X + i, p.Z); } t.Aprieta(0, Boton.Usar); t.Aprieta(1, Boton.Usar); Ver.Si(a.TieneItem("tubo_carton") && b.TieneItem("tubo_carton"), "cada uno con su tubo"); t.Correr(8f); Ver.Si(t.Toast("¡GUERRA DE ESPADAS!"), "empieza"); float vida = a.Vida; int k = 0; float seg = 0f; while (t.Ex.LanceActual == "espadas" && seg < 27f) { Monito yo = a; float md = 99f; V2 o = p; foreach (Npc n in t.S.Npcs) if (n.Dueno == -1 && !n.Tiene("aturdido") && V3.Dist(n.Pos, yo.Pos) < md) { md = V3.Dist(n.Pos, yo.Pos); o = n.Pos.XZ; } V2 d = o - yo.Pos.XZ; t.Ent(0, md > 1.3f ? d.Normal : new V2(0, 0), k++ % 3 == 0 ? Boton.Golpe : Boton.Nada, 3, Mate.Rumbo(d)); t.Correr(0.1f); seg += 0.1f; }
            Ver.Si(t.Ex.LanceActual == "", "termina"); Ver.Si(a.Vida >= vida - 0.1f && a.TieneCelular && b.TieneCelular, "nadie sale herido ni pierde el celular"); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Decir && e.Txt == "¡UNLIMITED POWER!"), "alguien gana"); Ver.Si(a.Plata + b.Plata <= 2, "un solo premio");
        }
        [Prueba] static void LosFuegosDelTuto()
        {
            Mesa t = new Mesa("lillo,pablo,abdo"); t.Correr(62f); foreach (Npc n in t.S.Npcs) n.Borrar = true; t.Pon(t.M(0), 0, 40); t.Pon(t.M(2), 5, 40); t.Pon(t.M(1), 60, 60); t.Dormir(t.M(1)); t.S.DarPlata(t.M(0), 9); Ver.Si(t.Forzar("fuegos", t.M(0)), "sale"); V2 p = Donde(t, "fuegos"); Ver.Si(V2.Dist(p, t.M(1).Pos.XZ) < 30f, "la caja aparece cerca del dormido"); Monito a = t.M(0); t.Pon(a, p.X, p.Z); Interactuable plata = Tecla(t, a, "Poner 1 luca"); for (int i = 0; i < 9; i++) plata.Hacer(a); Ver.Si(a.Plata == 4, "máximo cinco: " + a.Plata); Tecla(t, a, "Prender la mecha").Hacer(a); t.Correr(1f); t.Pon(a, p.X + 9, p.Z); t.Correr(2.3f); Ver.Si(t.M(1).EnPie && a.Mov.Estado == Estado.DePie, "despierta y el que arrancó queda bien"); t.Correr(13f); Ver.Si(t.Ex.LanceActual == "", "termina"); t = Con("fuegos", "lillo"); a = t.M(0); t.S.DarPlata(a, 3); p = Donde(t, "fuegos"); t.Pon(a, p.X, p.Z); Tecla(t, a, "Poner 1 luca").Hacer(a); Ver.Si(a.Plata == 2, "pone"); t.Correr(51f); Ver.Si(a.Plata == 3 && t.Ex.LanceActual == "", "si nadie lo prende, se devuelve: " + a.Plata);
        }
        [Prueba] static void CerroHoyoYLimosina()
        {
            Mesa t = Con("cerro_ahora", "risv,pablo"); t.Correr(0.3f); t.Aprieta(0, Boton.Usar); t.Aprieta(1, Boton.Usar); t.Correr(1f); Ver.Si(t.Toast("Se prendió una luz arriba"), "alguien va"); t.Pon(t.M(0), 100, 92); t.M(0).Sueno = 50f; t.Correr(5.5f); Ver.Si(t.M(0).Sueno < 38f && t.M(0).Paradas.Contains("cerro") && t.M(0).Plata == 1, "vista, parada y 1 luca: " + t.M(0).Sueno); t = Con("cerro_ahora", "risv,pablo"); float b = t.M(1).Bateria; t.Correr(48f); Ver.Si(t.Toast("Risv subió solo") && t.M(1).Bateria < b - 3f, "si nadie contesta, insiste dos veces");
            t = Con("hoyo_en_uno", "lillo"); Monito m = t.M(0); for (int i = 0; i < 3; i++) { Objeto o = t.S.Objetos.Find(x => x.Item == "pelota_golf"); Ver.Si(o != null, "hay pelota"); t.Pon(m, o.Pos.X - 2f, o.Pos.Z); t.Ent(0, new V2(1, 0)); t.Correr(0.6f, () => m.Curadera = 0f); t.Ent(0, new V2(0, 0)); t.Correr(1.6f); } Ver.Si(t.Toast("¡HOYO EN UNO!") && t.Toast("por un pelo") && m.Plata == 2, "a la tercera entra siempre: " + m.Plata);
            t = Con("limosina", "risv,pablo"); t.S.DarPlata(t.M(0), 9); V2 p = Donde(t, "limosina"); t.Pon(t.M(0), p.X + 1, p.Z); t.Pon(t.M(1), p.X - 1, p.Z); V3 de = t.M(1).Pos; Tecla(t, t.M(1), "¿Limosina?").Hacer(t.M(1)); t.Correr(7f); Ver.Si(t.M(0).Mov.Estado == Estado.EnAuto && t.M(1).Mov.Estado == Estado.EnAuto, "suben"); t.Correr(20f); float d = V3.Dist(de, t.M(1).Pos); Ver.Si(t.M(1).Mov.Estado == Estado.DePie && d > 25f && d < 75f, "los deja un poco más allá: " + d); Ver.Si(t.M(0).Plata == 7 && t.M(1).Plata == 0, "paga Risv, que iba arriba: " + t.M(0).Plata);
            Mesa l = Con("limosina", "risv,pablo"); l.S.DarPlata(l.M(0), 5); p = Donde(l, "limosina"); l.Pon(l.M(0), p.X + 60, p.Z + 60); l.Pon(l.M(1), p.X - 1, p.Z); Tecla(l, l.M(1), "¿Limosina?").Hacer(l.M(1)); l.Correr(27f); Ver.Si(l.M(0).Plata == 5, "si Risv no se subió, no paga: " + l.M(0).Plata);
        }
        [Prueba] static void LosLancesSalenSolosYNoAplastanLaNoche()
        {
            int min = 99, max = 0; HashSet<string> vistos = new HashSet<string>(); for (int s = 1; s <= 10; s++) { Mesa t = new Mesa("lillo,pablo,risv", s, true); Azar az = new Azar(s); t.Correr(620f, () => { if (t.S.Tick % 45 == 0) for (int i = 0; i < 3; i++) { t.Ent(i, az.EnCirculo(1f)); if (t.M(i) != null && t.M(i).Pos.XZ.Largo > 150f) t.Pon(t.M(i), 0, 30); } foreach (Monito m in t.S.Monitos) if (m.EnPie) { m.Vida = m.VidaMax; m.Sueno = 10f; } }); min = Math.Min(min, t.Ex.LancesHechos); max = Math.Max(max, t.Ex.LancesHechos); foreach (string a in t.Avisos) if (a.StartsWith("lance:")) vistos.Add(a); foreach (Monito m in t.S.Monitos) Ver.Si(m.Plata <= 14, "sin plata infinita: " + m.Plata); }
            Ver.Si(min >= ModuloExtras.LancesPorRun && max <= ModuloExtras.LancesPorRun, "en una noche de 10 minutos salen los " + ModuloExtras.LancesPorRun + ": entre " + min + " y " + max); Ver.Si(vistos.Count >= 11, "variados: " + vistos.Count);
        }

        // ---------- items ----------
        static Mesa Item(string item, string amigos = "lillo,pablo", int semilla = 7, int n = 1) { Mesa t = new Mesa(amigos, semilla); t.Correr(1f); foreach (Npc x in t.S.Npcs) x.Borrar = true; t.Correr(0.1f); t.Pon(t.M(0), 0, 50); if (t.M(1) != null) t.Pon(t.M(1), 0, 60); t.Mano(t.M(0), item, n); return t; }
        static Npc Mala(Mesa t, float x, float z, string id = "la_ex") { Npc n = t.S.CrearNpc(id, new V2(x, z)); n.Mente = "prueba"; n.Hostil = true; return n; }
        [Prueba] static void LaTablaDeItemsEstaCompleta()
        { HashSet<string> v = new HashSet<string>(); foreach (string id in "nueve_regla vote_kick pasador chaqueta_puerto paraguas caja_polera paleta nerf_agua siete_canciones cartilla_mufa chocolate_dubai tubo_carton malvavisco".Split(' ')) { ItemInfo i = CatalogoItems.Buscar(id); Ver.Si(i != null && i.Id == id && i.Precio > 0 && v.Add(id), "item " + id); Mesa t = Item(i.Id, "lillo,pablo", 3, i.Usos); bool g = true, usado = t.Ex.UsarItem(t.M(0), i.Id, ref g); Ver.Si(usado || !g && t.S.Eventos.Exists(e => e.Tipo == TipoEvento.Toast && e.Para == 0), i.Id + " tiene efecto, o dice por qué no"); } Mesa q = new Mesa("lillo"); Ver.Si(q.S.Objetos.Exists(o => o.Item == "trombon") && q.S.Objetos.FindAll(o => { ItemInfo i = CatalogoItems.Buscar(o.Item); return i != null && i.Botado; }).Count == 5, "cinco botados en el camino"); }
        [Prueba] static void ReglaVoteKickYMufa()
        {
            HashSet<string> reglas = new HashSet<string>(); for (int s = 1; s <= 24; s++) { Mesa t = Item("nueve_regla", "lillo,pablo", s); Npc n = Mala(t, 5, 50); t.Aprieta(0, Boton.Item); string r = t.Ex.ReglaActual; Ver.Si(r != "", "hay regla"); reglas.Add(r); t.Pon(t.M(1), 3, 52); if (r == "nadie_corre") { t.Ent(1, new V2(0, 1), Boton.Correr); t.Correr(2.5f); Ver.Si(t.M(1).Tiene("aturdido") || t.Toast("Rompiste la regla"), "corrió: se sienta"); } else if (r == "agachados") { t.Ent(1, new V2(0, 0), Boton.Agachar); t.Correr(3f); Ver.Si(n.Tiene("aturdido") && t.Toast("tu propia regla"), "ellas no se agachan y el que la puso tampoco"); Ver.Si(!t.M(1).Tiene("aturdido"), "el agachado cumple"); } else if (r == "nadie_habla") { t.Correr(2f); t.Msj(1, "chat", "hola"); t.Correr(0.1f); Ver.Si(t.M(1).Tiene("aturdido"), "habló"); } t.Correr(22f); Ver.Si(t.Ex.ReglaActual == "", "se acaba"); } Ver.Si(reglas.Count == 4, "salen las cuatro");
            int fuera = 0; for (int s = 1; s <= 20; s++) { Mesa t = Item("vote_kick", "lillo", s); Npc n = Mala(t, 0, 55); t.Aprieta(0, Boton.Item, 3, 0f); t.Correr(0.2f); t.Aprieta(0, Boton.Usar); t.Correr(5f); if (V3.Dist(n.Pos, t.M(0).Pos) > 40f) fuera++; else Ver.Si(t.Toast("Ganó el no"), "si pierde, vuela él"); Ver.Si(!t.M(0).TieneItem("vote_kick"), "se gasta"); } Ver.Si(fuera >= 9 && fuera <= 19, "solo, 70%: " + fuera + " de 20"); Mesa v = Item("vote_kick", "lillo,pablo,abdo"); Npc x = Mala(v, 0, 55); v.Aprieta(0, Boton.Item, 3, 0f); v.Aprieta(0, Boton.Usar); v.Aprieta(1, Boton.Usar); v.Correr(5f); Ver.Si(V3.Dist(x.Pos, new V3(0, 0, 55)) > 40f, "2 de 3 la expulsan");
            Mesa m = Item("cartilla_mufa", "maluk"); Npc e = Mala(m, 0, 56); m.Aprieta(0, Boton.Item, 3, 0f); Ver.Si(e.Tiene("mufada"), "mufada"); float vida = m.M(0).Vida; for (int i = 0; i < 2; i++) { m.M(0).SinDano = 0f; m.S.Danar(m.M(0), e, 10f, "x"); } Ver.Si(m.M(0).Vida == vida, "sus dos ataques fallan"); m.M(0).SinDano = 0f; m.S.Danar(m.M(0), e, 10f, "x"); Ver.Si(m.M(0).Vida < vida, "el tercero no");
        }
        [Prueba] static void ParaguasChaquetaYPoleras()
        {
            Mesa t = Item("paraguas"); Monito a = t.M(0); Npc e = Mala(t, 0, 80); t.S.Danar(a, e, 10f, "x"); Ver.Si(a.Vida < a.VidaMax, "cerrado no protege"); a.Vida = a.VidaMax; t.Aprieta(0, Boton.Item); a.SinDano = 0f; t.S.Danar(a, e, 10f, "x"); Ver.Si(a.Vida == a.VidaMax && !a.TieneItem("paraguas"), "abierto aguanta un golpe y se da vuelta"); t = Item("paraguas"); a = t.M(0); t.Aprieta(0, Boton.Item); a.Mov.Pos.Y = 12f; a.Mov.EnSuelo = false; a.Mov.Estado = Estado.Aire; t.Correr(5f); Ver.Si(a.Vida == a.VidaMax && a.Mov.EnSuelo && a.Botadas == 0, "cae flotando");
            t = Item("chaqueta_puerto"); a = t.M(0); e = Mala(t, 0, 53); t.Aprieta(0, Boton.Item); t.Correr(0.3f); Ver.Si(a.Tiene("pase") && e.Tiene("aturdido"), "los pacos lo saludan y ella respeta el pare"); t.Correr(3f); Ver.Si(!e.Tiene("aturdido"), "una sola vez"); t.S.Flop(a, new V3(0, 1, 0), 0.5f, 0f); t.Correr(2f); t.S.Flop(a, new V3(0, 1, 0), 0.5f, 0f); t.Correr(1f); Ver.Si(!a.Tiene("pase"), "a la segunda botada se le sale");
            Dictionary<string, int> n = new Dictionary<string, int>(); for (int s = 1; s <= 60; s++) { t = Item("caja_polera", "lillo", s); a = t.M(0); t.Aprieta(0, Boton.Item); string p = t.Ex.PoleraDe(a); int k; n.TryGetValue(p, out k); n[p] = k + 1; if (p == "firmada") Ver.Si(a.Plata == 6, "vendida"); if (p == "seleccion") { for (int i = 0; i < 9; i++) t.S.Aviso("compro", a, "agua"); Ver.Si(a.Plata == 4, "devuelve 1 luca, hasta 4 veces: " + a.Plata); } if (p == "arquero") { t.Mano(a, "completo"); t.S.Soltarse(a, 1f); t.Correr(0.2f); Ver.Si(a.TieneItem("completo") || a.TieneCelular, "no se le cae"); } t.Mano(a, "caja_polera"); t.Aprieta(0, Boton.Item); Ver.Si(a.TieneItem("caja_polera"), "una por noche"); } Ver.Si(n.Count >= 5, "salen distintas " + n.Count);
        }
        [Prueba] static void PaletaNerfCancionesYChocolate()
        {
            Mesa t = Item("paleta", "lillo,pablo", 7, 6); Monito a = t.M(0); Npc e = Mala(t, 0, 52.6f); t.Aprieta(0, Boton.Golpe, 3, 0f); Ver.Si(e.Tiene("aturdido") && a.Cantidad[3] == 5, "llega más lejos"); Objeto o = t.S.CrearObjeto(TipoObjeto.Proyectil, new V3(0, 1f, 51.6f), 5f, e.Id, "chela"); o.Vel = new V3(0, 0, -8); t.Correr(1f); t.Aprieta(0, Boton.Golpe, 3, 0f); Ver.Si(o.Vel.Z > 0f && o.Dueno == a.Id, "devuelve lo que le tiran");
            t = Item("nerf_agua", "lillo,pablo", 7, 5); a = t.M(0); Monito b = t.M(1); t.Pon(b, 0, 57); b.Curadera = 50f; t.Aprieta(0, Boton.Item, 3, 0f); Ver.Si(b.Curadera < 43f && a.Cantidad[3] == 4, "moja de lejos " + b.Curadera); b.Curadera = 15f; for (int i = 0; i < 2; i++) t.Aprieta(0, Boton.Item, 3, 0f); Ver.Si(b.Curadera >= 13.9f, "nadie queda sobrio"); a.Items[2] = "chela"; a.Cantidad[2] = 1; t.Aprieta(0, Boton.Item, 3, 0f); Ver.Si(a.Items[3] == "nerf_agua:chela" && a.Cantidad[3] == 3 && !a.TieneItem("chela"), "se carga con chela: " + a.Items[3]); t.Dormir(b); t.Aprieta(0, Boton.Item, 3, 0f); Ver.Si(b.EnPie, "un chorro de chela despierta al dormido");
            t = Item("siete_canciones", "lillo,pablo", 7, 7); a = t.M(0); b = t.M(1); t.Pon(b, 2, 50); a.Sueno = b.Sueno = 50f; for (int i = 0; i < 10; i++) t.Aprieta(0, Boton.Item); Ver.Si(a.Cantidad[3] == 6 && a.Sueno > 45f && a.Sueno < 47f && b.Sueno < 47f, "una canción a la vez: " + a.Sueno + " quedan " + a.Cantidad[3]); t = Item("chocolate_dubai"); t.M(0).Vida = 50f; t.Aprieta(0, Boton.Item); Ver.Si(t.M(0).Vida > 74f && !t.M(0).TieneItem("chocolate_dubai"), "+25"); t = Item("tubo_carton", "lillo", 7, 5); e = Mala(t, 0, 51.2f); t.Aprieta(0, Boton.Golpe, 3, 0f); Ver.Si(e.Tiene("aturdido") && t.M(0).Cantidad[3] == 4, "el tubo aturde y se gasta");
        }

        // ---------- todo junto ----------
        [Prueba] static void AguantaCualquierMensaje()
        {
            string[] tipos = { "votar", "punto", "responder", "casino", "llamar", "like", "swipe", "contestar", "telefono", "despertar", "posponer", "chat", "frase", "charla" }, txt = { "", "|", "lugar:", "casa:", "lugar:mcdonalds", "casa:abdo", "a|1|2", "|1e30|-1e30", "ruleta", "avion", "tragamonedas", "prestar", "pedir", "retirar", "himno", "line", "ian", "quorum", "arrobar", "alarmas", "@pablo", "ian ha despertado", "todo estaba planeado", "zzz", null }; float[] ns = { 0f, 1f, -1f, 100f, 1e9f, -1e9f, float.NaN, float.PositiveInfinity, 0.5f };
            for (int s = 1; s <= 4; s++) { Mesa t = new Mesa("pablo,lillo,tala,risv", s, true); Azar az = new Azar(s * 31); int lucas = 0; t.Correr(150f, () => { for (int k = 0; k < 3; k++) t.Msj(az.Entre(0, 5), az.Uno(tipos), az.Uno(txt), az.Prob(0.7f) ? az.Entre(-3, 130) : az.Prob(0.5f) ? int.MaxValue : int.MinValue, az.Uno(ns)); if (t.S.Tick % 20 == 0) for (int i = 0; i < 4; i++) t.Ent(i, az.EnCirculo(1f), (Boton)(1 << az.Entre(0, 10)), (byte)az.Entre(0, 4)); if (az.Prob(0.004f)) { Monito m = az.Uno(t.S.Monitos); if (m.EnPie) t.S.Cabecear(m); } }, false); long d = 0; foreach (Monito m in t.S.Monitos) { d += m.Dolares; lucas += m.Plata; Ver.Si(m.Dolares >= 0 && !float.IsNaN(m.Sueno) && !float.IsNaN(m.Pos.X) && !float.IsNaN(m.Bateria) && m.Bateria >= 0f, "sano"); } Ver.Si(lucas < 40, "no aparece plata de la nada: " + lucas); }
        }
        [Prueba] static void RapidaConOcho() { Mesa t = new Mesa("lillo,pablo,abdo,tala,risv,maluk,beals,ian"); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 8; i++) t.Ent(i, new V2(1, 1), Boton.Correr); t.Correr(120f); Ver.Si(w.ElapsedMilliseconds < 2500, "120 s de partida en " + w.ElapsedMilliseconds + " ms"); }
    }
}
