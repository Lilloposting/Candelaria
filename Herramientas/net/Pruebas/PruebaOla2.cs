using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Cande.Pruebas
{
    /// <summary>Plan, celular, despertar, lances, items y El Regador, con las fichas de verdad (personajes.json) y un mundo plano con varios lugares.</summary>
    static class PruebaOla2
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
            public Mesa(string amigos, int semilla = 7, bool maquina = false, IMundo mundo = null)
            {
                S = new Sala(mundo ?? Pueblo(), Fichas(), semilla); S.Con(Plan).Con(Cel).Con(Desp).Con(Ex); S.AlAviso += (c, q, t) => Avisos.Add(c + ":" + t); string[] a = amigos.Split(','); for (int i = 0; i < a.Length; i++) { S.Entrar("J" + i); }
                foreach (string x in a) for (int i = 0; i < a.Length; i++) S.Asientos[i].Ficha = "_"; for (int i = 0; i < a.Length; i++) S.Asientos[i].Ficha = a[i]; S.Empezar(semilla); while (S.Fase == Fase.Intro) S.Avanzar(); Guardar();
                if (!maquina) { foreach (Monito m in new List<Monito>(S.Monitos)) if (m.Jugador < 0) { m.Mov.Estado = Estado.Adentro; m.Llego = true; m.Donde = "casa:x"; } } foreach (Monito m in S.Monitos) { m.Curadera = 20f; m.Sueno = 0f; m.Bateria = 90f; }
            }
            void Guardar() { for (int i = 0; i < S.Eventos.Count; i++) E.Add(S.Eventos[i]); }
            public Monito M(int slot) { return AyudaDe(slot); }
            Monito AyudaDe(int slot) { foreach (Monito m in S.Monitos) if (!m.Fantasma && (m.Jugador == slot || m.SlotDueno == slot)) return m; return null; }
            public void Msj(int slot, string tipo, string txt = "", int a = 0, float n = 0f) { int k = S.Eventos.Count; S.Mensaje(slot, new MensajeCliente { Tipo = tipo, Txt = txt, A = a, N = n }); for (int i = k; i < S.Eventos.Count; i++) E.Add(S.Eventos[i]); }
            public void Ent(int slot, V2 mover, Boton b = Boton.Nada, byte casilla = 3, float rumbo = -99f) { ent[slot] = new Entrada { Mover = mover, Rumbo = rumbo > -90f ? rumbo : mover.Largo2 > 0f ? Mate.Rumbo(mover) : 0f, Botones = b, Casilla = casilla }; }
            public void Suelta() { for (int i = 0; i < 8; i++) ent[i] = new Entrada { Casilla = 3, Rumbo = ent[i].Rumbo }; }
            /// <summary>Corre mandando la entrada de cada uno. Nadie se queda dormido por estar quieto en una prueba, salvo que se pida.</summary>
            public void Correr(float seg, Action cada = null, bool despiertos = true)
            { int n = (int)(seg * Reglas.Hz + 0.5f); for (int i = 0; i < n && S.Fase == Fase.Run; i++) { if (cada != null) cada(); seq++; for (int k = 0; k < 8; k++) if (S.Asientos[k] != null) { Entrada e = ent[k]; e.Seq = seq; S.Entrada(k, e); } if (despiertos) foreach (Monito m in S.Monitos) { m.Quieto = 0f; if (m.Sueno > 60f && m.EnPie) m.Sueno = 60f; m.Waja = 0f; } S.Avanzar(); Guardar(); } }
            public void Aprieta(int slot, Boton b, byte casilla = 3, float rumbo = 0f) { Ent(slot, new V2(0, 0), Boton.Nada, casilla, rumbo); Correr(0.07f); Ent(slot, new V2(0, 0), b, casilla, rumbo); Correr(0.07f); Ent(slot, new V2(0, 0), Boton.Nada, casilla, rumbo); Correr(0.07f); }
            public void Pon(Monito m, float x, float z, float rumbo = 0f) { S.Mandar(m, new V2(x, z)); m.Mov.Rumbo = m.Rumbo = rumbo; if (m.Vivo && m.EnPie) m.Mov.Estado = Estado.DePie; }
            public void Mano(Monito m, string item, int n = 1) { m.Items[3] = item; m.Cantidad[3] = n; }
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
        { Mesa t = new Mesa("lillo"); t.Correr(18f); t.Pon(t.M(0), -80, 50); t.Correr(1f); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Punto && e.B == 4 && e.Txt == "lugar:mcdonalds" && e.Para == 0) && t.Toast("Vi el McDo"), "ofrece marcarlo"); t.Correr(45f); Ver.Si(t.Cuantos(e => e.Tipo == TipoEvento.Punto && e.B == 4 && e.Txt == "lugar:mcdonalds") == 1, "una sola vez"); }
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
    }
}
