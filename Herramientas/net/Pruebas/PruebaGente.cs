using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Mundo plano con muros rectangulares, para que haya donde estrellarse y que rodear.</summary>
    public sealed class MundoMuros : IMundo
    {
        struct Caja { public float X0, Z0, X1, Z1; }
        readonly MundoPlano b = new MundoPlano(); readonly List<Caja> cajas = new List<Caja>(); const int Celda = 2, Lado = 160; readonly int[] de = new int[Lado * Lado]; readonly int[] cola = new int[Lado * Lado]; public TipoSuelo Piso = TipoSuelo.Asfalto;
        public MundoMuros Muro(float x0, float z0, float x1, float z1) { cajas.Add(new Caja { X0 = x0, Z0 = z0, X1 = x1, Z1 = z1 }); return this; }
        bool Choca(float x, float z, float r) { foreach (Caja c in cajas) if (x > c.X0 - r && x < c.X1 + r && z > c.Z0 - r && z < c.Z1 + r) return true; return false; }
        public V3 Mover(V3 p, V3 d, float r, float h, out Choque c)
        {
            c = new Choque(); V3 q = b.Mover(p, d, r, h, out c); if (!Choca(q.X, q.Z, r)) return q; c.Muro = true; c.Tope = 3f;
            if (!Choca(q.X, p.Z, r)) { c.Normal = new V2(0, d.Z > 0 ? -1 : 1); return new V3(q.X, q.Y, p.Z); } if (!Choca(p.X, q.Z, r)) { c.Normal = new V2(d.X > 0 ? -1 : 1, 0); return new V3(p.X, q.Y, q.Z); }
            c.Normal = -(d.XZ.Normal); return new V3(p.X, q.Y, p.Z);
        }
        public bool Libre(V3 p, float r, float h) { return !Choca(p.X, p.Z, r); }
        public bool Ve(V3 a, V3 z) { float l = V2.Dist(a.XZ, z.XZ); int n = 1 + (int)(l / 0.5f); for (int i = 0; i <= n; i++) { V3 p = V3.Mezcla(a, z, i / (float)n); if (Choca(p.X, p.Z, 0f)) return false; } return true; }
        public V2 Caminable(V2 p) { for (int k = 0; k < 40; k++) for (int a = 0; a < 8; a++) { V2 q = p + Mate.Dir(a * 0.785f) * (k * 0.5f); if (!Choca(q.X, q.Z, 0.5f)) return q; } return p; }
        int Idx(V2 p) { int x = Mate.Limitar((int)(p.X / Celda) + Lado / 2, 0, Lado - 1), z = Mate.Limitar((int)(p.Z / Celda) + Lado / 2, 0, Lado - 1); return z * Lado + x; }
        V2 Centro(int i) { return new V2((i % Lado - Lado / 2) * Celda, (i / Lado - Lado / 2) * Celda); }
        public bool Ruta(V2 a, V2 z, List<V2> p, ModoRuta m)
        {
            p.Clear(); if (Ve(a.Con(1), z.Con(1))) { p.Add(z); return true; } Array.Clear(de, 0, de.Length); int ini = Idx(z), fin = Idx(a), n = 0, k = 0; cola[n++] = ini; de[ini] = -1;       // desde la meta hacia atras
            while (k < n) { int c = cola[k++]; if (c == fin) break; int x = c % Lado, y = c / Lado; for (int v = 0; v < 4; v++) { int X = x + (v == 0 ? 1 : v == 1 ? -1 : 0), Y = y + (v == 2 ? 1 : v == 3 ? -1 : 0); if (X < 0 || Y < 0 || X >= Lado || Y >= Lado) continue; int s = Y * Lado + X; if (de[s] != 0) continue; V2 q = Centro(s); if (Choca(q.X, q.Z, 0.6f)) continue; de[s] = c + 1; cola[n++] = s; } }
            if (de[fin] == 0) return false; for (int c = fin; de[c] > 0; c = de[c] - 1) p.Add(Centro(c)); p.Add(z); return true;
        }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return Caminable(b.PuntoCalle(az, c, min, max)); }
        public IList<Lugar> Lugares { get { return b.Lugares; } }
        public IList<CasaAmigo> Casas { get { return b.Casas; } }
        public IList<V3> Bancas { get { return b.Bancas; } }
        public V2 Min { get { return b.Min; } }
        public V2 Max { get { return b.Max; } }
        public Lugar BuscarLugar(string id) { return b.BuscarLugar(id); }
        public CasaAmigo BuscarCasa(string a) { return b.BuscarCasa(a); }
        public float Suelo(float x, float z, float y) { return 0f; }
        public V2 PuntoAuto(V2 p, out float r) { return b.PuntoAuto(p, out r); }
        public bool RutaAuto(V2 a, V2 z, List<V2> p) { return b.RutaAuto(a, z, p); }
        public TipoSuelo Tipo(float x, float z) { return Piso; }
        public bool EnRio(float x, float z) { return false; } public bool SoloAuto(float x, float z) { return false; }
        public void AbrirReja(int c, bool a) { b.AbrirReja(c, a); }
        public bool RejaAbierta(int c) { return b.RejaAbierta(c); }
        public readonly bool[] Cortados = new bool[3];
        public void CortarPuente(int i, bool c) { Cortados[i] = c; }
        public int Puentes { get { return 3; } }
    }

    static class PruebaGente
    {
        // id, clase, vida, velocidad, vision, dano, probabilidad, donde
        static readonly string[] Tabla =
        {
            "hartmann|jefa|150|7.4|14|18|0.5|la reja de la casa", "rena|jefa|300|3.1|40|35|0.5|la reja de la casa", "vieja_en_bata|enemiga|100|2.6|16|9|0.6|esquina de la casa del Lillo", "viejo_120|enemiga|120|1.1|12|40|0.35|Copec Trapenses;Av. La Dehesa",
            "ninja_pudahuel|enemiga|120|8.5|30|18|0.5|Cerro", "matona|enemiga|80|5.4|16|12|0.5|cualquier calle del mapa", "la_ex|mina|80|5.2|18|0|0.35|Plaza del Corral", "influencer|mina|70|4.2|22|0|0.4|Candelaria", "promotora|mina|90|4.6|16|0|0.5|Candelaria", "dj|mina|110|1.6|20|0|0.35|Candelaria",
            "bruja_tarot|mina|100|0|9|0|0.3|Camino El Huinganal", "la_cobra|mina|100|5.6|20|0|0.45|Pronto Copec", "la_del_after|mina|90|3.6|16|0|0.35|Candelaria", "pacos|autoridad|200|5.6|25|0|0.85|farmacia", "segurito|autoridad|90|4.6|16|0|0.8|Plaza del Corral", "guardia_candelaria|autoridad|220|4.4|12|8|1|Candelaria",
            "quiltro|ambiente|60|7|18|0|0.7|callejón detrás de Candelaria", "choma_hackeado|broma|50|5|14|0|0.4|cualquier calle del mapa", "don_comedia|broma|60|3.8|14|4|0.6|Zoco", "meta_ai|broma|50|2.2|18|0|0.9|Portal La Dehesa", "lomo_de_toro|broma|160|1.2|10|6|0.8|Av. La Dehesa", "acomodador|ambiente|90|4.2|15|0|0.7|estacionamiento de Candelaria",
            "velero|ambiente|100|1.6|20|0|1|Rotonda Los Trapenses", "heladero|tienda|80|2.4|12|0|0.95|Laguna de los Patos", "tia_completo|tienda|130|1.5|9|10|0.95|Candelaria", "rive_mods|tienda|90|14|12|6|0.95|Pronto Copec", "micrero|transporte|180|10|25|12|0.6|farmacia", "bartender|tienda|100|1.8|8|0|1|Candelaria",
            "cajera_mcdo|tienda|100|2|10|0|1|McDo", "cajero_pronto|tienda|100|1.2|7|0|1|Pronto Copec", "farmaceutica|tienda|100|0|6|2|1|farmacia", "chofer_uber|transporte|100|13|20|0|0.9|Candelaria", "el_monje|ambiente|60|5|18|0|0.5|Copec Trapenses", "funado_cobs|enemiga|120|5.9|20|14|0.55|Copec Trapenses", "del_cobs|ambiente|130|5.6|18|10|0.6|Copec Trapenses"
        };
        static Catalogo Fichas()
        {
            Catalogo c = Armar.Fichas(), r = new Catalogo(); foreach (FichaJugable f in c.Jugables) { f.PoderRadio = 9f; r.Agregar(f); }
            foreach (string t in Tabla)
            {
                string[] p = t.Split('|'); float F(int i) { return float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture); }
                r.Agregar(new FichaNpc { Id = p[0], Nombre = p[0], Clase = p[1], Vida = F(2), Velocidad = F(3), Vision = F(4), Dano = F(5), Probabilidad = F(6), Donde = new List<string>(p[7].Split(';')), Frases = new List<string> { "hola", "chao" }, FrasesAtaque = new List<string> { "¡toma!" }, FrasesDerrota = new List<string> { "ay" } });
            }
            return r;
        }
        static Sala Nueva(int jugadores, int semilla = 7, IMundo mundo = null, params Modulo[] mods)
        {
            Sala s = new Sala(mundo ?? new MundoPlano(), Fichas(), semilla); s.Termino = () => false; foreach (Modulo m in mods) s.Con(m); if (mods.Length == 0) s.Con(new ModuloGente());
            for (int i = 0; i < jugadores; i++) s.Entrar("J" + i); s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); foreach (Monito m in s.Monitos) m.Curadera = 0f; return s;
        }
        /// <summary>Deja solo a los jugadores, en un punto vacio.</summary>
        static Monito Solo(Sala s, V2 p) { for (int i = s.Monitos.Count - 1; i >= 0; i--) if (s.Monitos[i].Jugador < 0) s.Monitos.RemoveAt(i); for (int i = 0; i < s.Monitos.Count; i++) s.Mandar(s.Monitos[i], p + new V2(i * 1.5f, 0)); return s.MonitoDe(0); }
        static void Quieto(Sala s, float seg, Action antes = null) { Armar.Correr(s, seg, () => { s.Entrada(0, new Entrada { Rumbo = s.MonitoDe(0) != null ? s.MonitoDe(0).Mov.Rumbo : 0f }); if (antes != null) antes(); }); }
        static bool Hubo(Sala s, TipoEvento t, string txt = null) { foreach (Evento e in s.Eventos) if (e.Tipo == t && (txt == null || e.Txt == txt)) return true; return false; }

        [Prueba] static void CadaUnoHaceSuCiclo()
        {
            foreach (FichaNpc f in Fichas().Npcs) for (int sem = 1; sem <= 3; sem++)
                {
                    Sala s = Nueva(3, sem, new MundoMuros().Muro(8, 40, 10, 60).Muro(-30, 30, -10, 32)); Azar az = new Azar(sem * 31); Vaca(s, 60); HashSet<string> estados = new HashSet<string>();
                    s.Mandar(s.MonitoDe(0), new V2(0, 50)); s.Mandar(s.MonitoDe(1), new V2(2, 52)); s.Mandar(s.MonitoDe(2), new V2(-14, 60)); Npc n = s.CrearNpc(f.Id, new V2(0, 59)), par = f.Id == "pacos" ? s.CrearNpc(f.Id, new V2(3, 59)) : null; Entrada[] e = new Entrada[3]; int t = 0;
                    try
                    {
                        Armar.Correr(s, 100f, () =>
                        {
                            t++; for (int i = 0; i < 3; i++)
                            {
                                Monito m = s.MonitoDe(i); if (m == null) continue; if ((t + i * 13) % 40 == 0) { V2 d = az.Prob(0.35f) ? new V2(0, 0) : az.Prob(0.5f) ? (n.Pos.XZ - m.Pos.XZ).Normal : Mate.Dir(az.Entre(-3f, 3f)); if (m.Pos.XZ.Largo > 110f) d = (-m.Pos.XZ).Normal; e[i] = new Entrada { Mover = d, Rumbo = Mate.Rumbo(n.Pos.XZ - m.Pos.XZ), Botones = (az.Prob(0.4f) ? Boton.Correr : 0) | (az.Prob(0.5f) ? Boton.Usar : 0) }; }
                                Entrada x = e[i]; if (az.Prob(0.02f)) x.Botones |= Boton.Golpe; if (az.Prob(0.01f)) x.Botones |= Boton.Saltar; if (az.Prob(0.01f)) x.Botones ^= Boton.Usar; s.Entrada(i, x); if (m.Mov.Estado == Estado.Caido) s.Revivir(m, null, 80f);
                                if (az.Prob(0.002f)) s.Aviso("poder", m, "risa");
                            }
                            if (n.Borrar || s.Buscar(n.Id) != n) { n = s.CrearNpc(f.Id, s.MonitoDe(0).Pos.XZ + new V2(9, 4)); } estados.Add(n.EstadoIA); Ver.Si(!float.IsNaN(n.Mov.Pos.X + n.Mov.Pos.Y + n.Mov.Pos.Z) && Math.Abs(n.Mov.Pos.Y) < 12f, f.Id + " en un punto valido " + n.Mov.Pos);
                        });
                    }
                    catch (Exception x) { throw new Exception(f.Id + " en " + n.EstadoIA + " (semilla " + sem + "): " + x.Message + "\n" + x.StackTrace); }
                    if (sem == 1 && Environment.GetEnvironmentVariable("VER") != null) Console.WriteLine("    " + f.Id + ": " + string.Join(" ", estados));
                    bool fija = f.Clase == "tienda" || f.Clase == "transporte" || f.Id == "lomo_de_toro" || f.Id == "velero"; Ver.Si(estados.Count >= (fija ? 1 : 3), f.Id + " pasa por varios estados: " + string.Join(" ", estados));
                }
        }

        // ---------- la enemiga comun ----------
        [Prueba] static void ElQueCorreEscapa()
        {
            foreach (string id in new[] { "matona", "vieja_en_bata" })
            { Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc(id, new V2(0, -105)); n.Hostil = true; Quieto(s, 0.5f); s.Aviso("ruido", m, "20"); Armar.Correr(s, 7.5f, () => s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr))); Ver.Si(m.Vida > m.VidaMax - 20f && V2.Dist(m.Pos.XZ, n.Pos.XZ) > 8f, id + ": corriendo se escapa, vida " + m.Vida + " dist " + V2.Dist(m.Pos.XZ, n.Pos.XZ)); Armar.Correr(s, 10f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(!n.Es(Marca.Persiguiendo), id + " se aburre: " + n.EstadoIA); }
        }
        [Prueba] static void AvisaAntesDePegar()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("matona", new V2(0, -92), Mate.PI); int aviso = -1, golpe = -1; Quieto(s, 8f, () => { if (n.Extra == 1 && aviso < 0) aviso = s.Tick; if (m.Vida < m.VidaMax && golpe < 0) golpe = s.Tick; });
            Ver.Si(aviso > 0 && golpe - aviso >= 15, "hay al menos medio segundo para reaccionar: " + aviso + " " + golpe); Ver.Si(m.Botadas > 0, "lo bota");
            s = Nueva(1); m = Solo(s, new V2(0, -100)); n = s.CrearNpc("matona", new V2(0, -92), Mate.PI); int esquivas = 0; bool antes = false;
            Armar.Correr(s, 8f, () => { bool a = n.Extra == 1 || n.Extra == 2; if (a && !antes) esquivas++; antes = a; s.Entrada(0, a ? Armar.Ent((m.Pos.XZ - n.Pos.XZ).Normal, Boton.Correr) : new Entrada()); }); Ver.Si(esquivas > 0 && m.Vida >= m.VidaMax, "si te corres con el aviso no te pega: " + esquivas + " vida " + m.Vida);
        }
        [Prueba] static void NoTodasPeganALaVezYSeSeparan()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); m.VidaMax = m.Vida = 5000f; List<Npc> l = new List<Npc>(); for (int i = 0; i < 6; i++) l.Add(s.CrearNpc("matona", new V2(0, -100) + Mate.Dir(i) * 9f)); int max = 0, encima = 0;
            Quieto(s, 15f, () => { s.Aviso("ruido", m, "20"); int k = 0; for (int i = 0; i < 6; i++) { if (l[i].Extra == 1 || l[i].Extra == 2) k++; for (int j = 0; j < i; j++) if (V2.Dist(l[i].Pos.XZ, l[j].Pos.XZ) < 0.35f) encima++; } max = Math.Max(max, k); });
            Ver.Si(max >= 1 && max <= 2, "a lo mas dos atacan a la vez: " + max); Ver.Si(encima < 40, "no se amontonan: " + encima); Ver.Si(m.DanoRecibido > 0f, "y pegan");
        }
        [Prueba] static void RodeaElMuro()
        { Sala s = Nueva(1, 3, new MundoMuros().Muro(-12, -90, 12, -88)); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("matona", new V2(0, -84)); Quieto(s, 0.3f); s.Aviso("ruido", m, "30"); float min = 99f; Quieto(s, 12f, () => { if (s.Tick % 30 == 0) s.Aviso("ruido", m, "30"); min = Math.Min(min, V2.Dist(n.Pos.XZ, m.Pos.XZ)); }); Ver.Si(min < 2.5f, "llega por el lado: " + min + " " + n.EstadoIA + n.Pos); }

        // ---------- reacciones ----------
        [Prueba] static void ReaccionaATodo()
        {
            Sala s; Monito m; Npc n; void Armarla() { s = Nueva(1); m = Solo(s, new V2(0, -100)); n = s.CrearNpc("matona", new V2(0, -90), Mate.PI); Quieto(s, 0.3f); } bool vio = false;
            Armarla(); s.CrearObjeto(TipoObjeto.Aceite, new V3(0, 0, -95), 14f).Radio = 2f; Quieto(s, 4f, () => vio |= n.Mov.Estado == Estado.Flop); Ver.Si(vio, "resbala en aceite");
            Armarla(); s.CrearObjeto(TipoObjeto.Queso, new V3(6, 0, -90), 8f); Quieto(s, 4f); Ver.Si(n.EstadoIA == Ia.Come && V2.Dist(n.Pos.XZ, new V2(6, -90)) < 2f, "se va al queso: " + n.EstadoIA); Quieto(s, 8f); Ver.Si(n.EstadoIA != Ia.Come, "se acaba el queso: " + n.EstadoIA);
            Armarla(); n.Poner("encantada", 5f, 1f, m.Id); Quieto(s, 4.5f); Ver.Si(n.EstadoIA == Ia.Encantada && m.Vida >= m.VidaMax && V2.Dist(n.Pos.XZ, m.Pos.XZ) < 3f, "encantada lo sigue y no pega: " + n.EstadoIA); Quieto(s, 3f); Ver.Si(n.EstadoIA != Ia.Encantada, "se le pasa");
            Armarla(); float d0 = V2.Dist(n.Pos.XZ, m.Pos.XZ); s.Sonido("petardo", m.Pos); Quieto(s, 0.1f, () => { }); s.Aviso("susto", m, "14"); Quieto(s, 3f); Ver.Si(V2.Dist(n.Pos.XZ, m.Pos.XZ) > d0 + 6f, "el petardo la espanta: " + V2.Dist(n.Pos.XZ, m.Pos.XZ));
            Armarla(); m.Poner("invisible", 10f); Quieto(s, 6f); Ver.Si(!n.Es(Marca.Persiguiendo) && m.Vida >= m.VidaMax, "invisible no lo ve: " + n.EstadoIA);
            Armarla(); m.Poner("escudo", 12f); vio = false; Quieto(s, 6f, () => vio |= n.Mov.Estado == Estado.Flop); Ver.Si(vio && m.Vida >= m.VidaMax, "contra el escudo la que vuela es ella");
            Armarla(); s.Mandar(n, new V2(0, -66)); n.Mov.Rumbo = 0f; m.Poner("marcada", 9f); Quieto(s, 1f); Ver.Si(n.Es(Marca.Persiguiendo), "marcado lo ven a 34 m y de espaldas: " + n.EstadoIA);
            Armarla(); vio = false; Quieto(s, 3f, () => { n.Poner("bailando", 0.5f); vio |= n.Pose == Estado.Bailando; }); Ver.Si(vio && m.Vida >= m.VidaMax, "baila con el parlante"); Quieto(s, 2f); Ver.Si(n.Pose != Estado.Bailando, "y deja de bailar");
            for (int k = 0; k < 2; k++) { s = Nueva(1); m = Solo(s, new V2(0, -100)); if (k == 1) m.Poner("volado", 9f); n = s.CrearNpc("matona", new V2(0, -87.5f), Mate.PI); Quieto(s, 0.6f); Ver.Si(n.Es(Marca.Persiguiendo) == (k == 0), "volado te ven de mas cerca: " + k + n.EstadoIA); }
            Armarla(); s.CrearObjeto(TipoObjeto.Vela, m.Pos, 25f).Radio = 4f; Quieto(s, 7f); Ver.Si(m.Vida >= m.VidaMax && V2.Dist(n.Pos.XZ, m.Pos.XZ) > 3f, "no entra al circulo de la vela: " + V2.Dist(n.Pos.XZ, m.Pos.XZ));
        }
        [Prueba] static void SeVenceAEmpujones() { Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("matona", new V2(0, -94), Mate.PI); Armar.Correr(s, 25f, () => { bool cerca = V2.Dist(n.Pos.XZ, m.Pos.XZ) < 2f; s.Entrada(0, new Entrada { Rumbo = Mate.Rumbo(n.Pos.XZ - m.Pos.XZ), Botones = cerca && s.Tick % 4 == 0 ? Boton.Golpe : 0 }); }); Ver.Si(n.Vida <= 0f && !n.Hostil && s.Objetos.Exists(o => o.Item == Cosas.Lucas), "se rinde y suelta una luca y se va: " + n.Vida + " " + n.EstadoIA + " a ti te quedo " + m.Vida); }

        // ---------- con nombre propio ----------
        [Prueba] static void LaViejaDuermeSiCaminas()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(-20, -100)); Npc n = s.CrearNpc("vieja_en_bata", new V2(0, -92)); Armar.Correr(s, 11f, () => s.Entrada(0, Armar.Ent(new V2(1, 0)))); Ver.Si(n.EstadoIA == "duerme" && m.Pos.X > 10f, "caminando pasas: " + n.EstadoIA);
            bool tiro = false, volvio = false; int alAire = 0; Armar.Correr(s, 14f, () => { float a = s.Tiempo; s.Entrada(0, Armar.Ent(new V2(0, (int)(a / 1.5f) % 2 == 0 ? 1 : -1) + new V2(m.Pos.X > 6 ? -0.5f : 0.2f, 0), Boton.Correr)); int k = 0; foreach (Objeto o in s.Objetos) if (o.Tipo == TipoObjeto.Proyectil) k++; tiro |= k > 0; volvio |= tiro && k == 0; alAire = Math.Max(alAire, k); });
            Ver.Si(tiro && volvio && alAire <= 2, "corriendo despierta, tira chanclas y vuelven: " + n.EstadoIA + " " + alAire);
        }
        [Prueba] static void LaChanclaSeAtrapaYSeTira()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); m.VidaMax = m.Vida = 900f; Npc n = s.CrearNpc("vieja_en_bata", new V2(0, -91)); s.Avanzar(); s.Aviso("ruido", m, "20"); int k = 0;
            Armar.Correr(s, 12f, () => { k++; bool cerca = false; foreach (Objeto o in s.Objetos) cerca |= o.Tipo == TipoObjeto.Proyectil && V2.Dist(o.Pos.XZ, m.Pos.XZ) < 1.9f; s.Entrada(0, Armar.Ent(new V2(k / 20 % 2 == 0 ? 1 : -1, 0), cerca && k % 2 == 0 ? Boton.Usar : 0)); });
            Ver.Si(m.TieneItem("chancla"), "la atrapa"); Npc e = s.CrearNpc("matona", m.Pos.XZ + new V2(0, -6)); s.Avanzar(); for (int i = 0; i < 3; i++) if (m.Items[i] == "chancla") k = i; int casilla = k; bool uso = false; Armar.Correr(s, 2.5f, () => { s.Entrada(0, new Entrada { Rumbo = Mate.PI, Casilla = (byte)casilla, Botones = uso ? 0 : Boton.Item }); uso = true; }); Ver.Si(e.Vida < e.Ficha.Vida && m.TieneItem("chancla"), "tirada pega y vuelve a la mano: " + e.Vida);
        }
        [Prueba] static void ElViejoSeDuermeSiLoEsquivas()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("viejo_120", new V2(0, -97)); bool siesta = false; float r = 0; Armar.Correr(s, 40f, () => { siesta |= n.EstadoIA == "siesta"; V2 d = m.Pos.XZ - n.Pos.XZ; bool lejos = d.Largo < 3.4f; r = n.Extra == 1 && lejos ? 1 : 0; s.Entrada(0, Armar.Ent(siesta ? new V2(0, 0) : r > 0 ? d.Normal : d.Largo > 4f ? -d.Normal : new V2(0, 0))); });
            Ver.Si(siesta && m.Vida >= m.VidaMax, "tres combos al aire y se duerme: " + n.EstadoIA + " vida " + m.Vida); float v = n.Vida; s.Danar(n, m, 50f, "x"); Ver.Si(n.Vida >= v, "pegarle no sirve");
        }
        [Prueba] static void AlNinjaSeLeMira()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("ninja_pudahuel", new V2(0, -85)); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada { Rumbo = Mate.Rumbo(n.Pos.XZ - m.Pos.XZ) })); Ver.Si(V2.Dist(n.Pos.XZ, m.Pos.XZ) > 12f && m.Vida >= m.VidaMax, "mirandolo casi no avanza");
            Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada { Rumbo = Mate.Rumbo(m.Pos.XZ - n.Pos.XZ) })); Ver.Si(m.Vida < m.VidaMax, "dandole la espalda, patada");
        }
        [Prueba] static void ElQuiltroSeHaceAmigo()
        { Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("quiltro", new V2(0, -96)); s.Dar(m, "completo"); Quieto(s, 0.2f); bool amigo = false; int k = 0; Armar.Correr(s, 6f, () => { amigo |= n.EstadoIA == "amigo"; s.Entrada(0, new Entrada { Botones = k++ > 2 && m.Aviso != "" ? Boton.Usar : 0 }); }); Ver.Si(amigo && !m.TieneItem("completo") && n.Dueno == m.Id, "con un completo: " + n.EstadoIA); }
        [Prueba] static void ElLomoBotaAlQueCorre()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -110)); s.CrearNpc("lomo_de_toro", new V2(0, -100)); s.Avanzar(); Armar.Correr(s, 6f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(m.Botadas == 0 && m.Pos.Z > -95f, "caminando no pasa nada");
            s.Mandar(m, new V2(0, -110)); Armar.Correr(s, 2.5f, () => s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr))); Ver.Si(m.Botadas == 1, "corriendo te sacas la mugre: " + m.Botadas);
        }

        [Prueba] static void AlFunadoLoEspantaLaLinterna()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("funado_cobs", new V2(0, -89), Mate.PI); bool tackle = false; Quieto(s, 9f, () => tackle |= n.Extra == 2); Ver.Si(tackle && m.Botadas > 0, "taclea en linea recta");
            s = Nueva(1); m = Solo(s, new V2(0, -100)); m.Bateria = 90f; m.Linterna = true; n = s.CrearNpc("funado_cobs", new V2(0, -91), Mate.PI); Armar.Correr(s, 5f, () => s.Entrada(0, new Entrada { Rumbo = Mate.Rumbo(n.Pos.XZ - m.Pos.XZ) })); Ver.Si(m.Botadas == 0 && V2.Dist(n.Pos.XZ, m.Pos.XZ) > 12f, "cree que lo graban y arranca: " + V2.Dist(n.Pos.XZ, m.Pos.XZ));
        }
        [Prueba] static void LaTiaYElItalianoQueSobra() { Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); m.VidaMax = m.Vida = 500f; Npc n = s.CrearNpc("tia_completo", new V2(0, -98)); s.Avanzar(); for (int i = 0; i < 3; i++) s.Aviso("compro", m, "completo"); Ver.Si(n.EstadoIA == "italiano", "al tercero sobra uno: " + n.EstadoIA); Quieto(s, 24f); Ver.Si(m.Vida < 500f, "si nadie se hace responsable, pinza"); }

        // ---------- jefas ----------
        [Prueba] static void LaHartmannSeEstrella()
        {
            int estrelladas = 0; for (int sem = 1; sem <= 10; sem++) { Sala s = Nueva(1, sem, new MundoMuros().Muro(-20, -104, 20, -102)); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("hartmann", new V2(0, -88), Mate.PI); n.Casa = new V2(0, -92); s.Avanzar(); bool choco = false; int cargas = 0; bool antes = false; float vida = n.Vida;
            Armar.Correr(s, 60f, () => { bool c = n.Extra == 2; if (c && !antes) cargas++; antes = c; choco |= n.EstadoIA == "estrellada"; V2 d = new V2(0, 0); if (!choco && c) d = new V2(m.Pos.X > 0 ? -1 : 1, 0); else if (!choco && Math.Abs(m.Pos.Z + 100f) > 1f) d = new V2(0, m.Pos.Z > -100f ? -1 : 1); s.Entrada(0, Armar.Ent(d, Boton.Correr)); });
            if (choco) { estrelladas++; Ver.Si(cargas > 0 && n.Vida < vida, "y le duele"); } }
            Ver.Si(estrelladas >= 9, "si la esquivas se estrella: " + estrelladas + " de 10");
        }
        [Prueba] static void LaHartmannSeVenceYVuelve()
        {
            Sala s = Nueva(4, 5); Solo(s, new V2(0, -100)); foreach (Monito x in s.Monitos) x.VidaMax = x.Vida = 400f; Npc n = s.CrearNpc("hartmann", new V2(0, -92), Mate.PI); n.Casa = new V2(0, -95); float t = -1f, libre = 0f; bool jefaVuelve = false;
            Armar.Correr(s, 110f, () => { if (n.EstadoIA == Ia.Vencida) { if (t < 0f) t = s.TFase; libre += Reglas.Dt; } else if (t > 0f) jefaVuelve = true; for (int i = 0; i < 4; i++) { Monito m = s.MonitoDe(i); if (m == null) continue; V2 d = n.Pos.XZ - m.Pos.XZ; s.Entrada(i, new Entrada { Rumbo = Mate.Rumbo(d), Mover = t < 0f && d.Largo > 1.4f && n.Extra != 2 ? d.Normal : new V2(0, 0), Botones = t < 0f && d.Largo < 2.2f && (s.Tick + i) % 3 == 0 ? Boton.Golpe : 0 }); } });
            Ver.Si(t > 4f && t < 80f, "cuatro la vencen, pero no altiro: " + t); Ver.Si(libre > 20f && jefaVuelve, "da " + libre + " s de reja libre y vuelve");
        }
        [Prueba] static void ALaRenaSeLeGanaCaminando()
        {
            Sala s = Nueva(1); Monito m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("rena", new V2(0, -110)); Armar.Correr(s, 60f, () => s.Entrada(0, Armar.Ent(Mate.Dir(s.TFase * 0.06f)))); Ver.Si(m.Vida >= m.VidaMax && V2.Dist(n.Pos.XZ, m.Pos.XZ) < 60f, "caminando no te pilla, pero viene: " + m.Vida + " a " + V2.Dist(n.Pos.XZ, m.Pos.XZ));
            Quieto(s, 25f); Ver.Si(m.Vida < m.VidaMax, "si te quedas parado, si: " + n.EstadoIA + V2.Dist(n.Pos.XZ, m.Pos.XZ));
        }
        [Prueba] static void ElPisotonSeSalta()
        {
            for (int salta = 0; salta < 2; salta++)
            {
                Sala s = Nueva(2, 4); Monito m = Solo(s, new V2(0, -100)); m.VidaMax = m.Vida = 500f; s.Mandar(s.MonitoDe(1), new V2(1.5f, -100)); Npc n = s.CrearNpc("rena", new V2(0, -98), Mate.PI); float alto = 0f, vida = 0f; bool piso = false; float aviso = 0f;
                Armar.Correr(s, 14f, () => { if (piso) return; aviso = n.Extra == 1 ? aviso + Reglas.Dt : 0f; if (n.Extra == 2) { piso = true; vida = m.Vida; } Boton b = salta == 1 && aviso > 0.62f ? Boton.Saltar : 0; for (int i = 0; i < 2; i++) s.Entrada(i, new Entrada { Botones = b }); });
                Armar.Correr(s, 0.1f, () => { }); if (salta == 0) { Armar.Correr(s, 0.8f, () => { alto = Math.Max(alto, m.Pos.Y); }); Ver.Si(piso && m.Vida < m.VidaMax && alto > 0.9f, "vuela por el aire: " + alto + " " + n.EstadoIA); } else Ver.Si(piso && vida >= m.VidaMax, "saltando justo no te bota: " + vida);
            }
        }
        [Prueba] static void ALaRenaSeLeEntierranLosTacos() { MundoMuros w = new MundoMuros { Piso = TipoSuelo.Pasto }; Sala s = Nueva(1, 3, w); Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("rena", new V2(0, -125)); bool e = false, vencida = false; float max = 0; Armar.Correr(s, 120f, () => { max = Math.Max(max, n.Vida); e |= n.EstadoIA == "enterrada"; vencida |= n.EstadoIA == Ia.Vencida; s.Entrada(0, Armar.Ent(Mate.Dir(s.TFase * 0.12f))); }); Ver.Si(e && n.Vida < max * 0.5f, "el pasto la gasta: " + n.Vida + "/" + max); }

        // ---------- minas ----------
        static Entrada Usa(Sala s, Monito m) { return new Entrada { Rumbo = m.Mov.Rumbo, Botones = m.Aviso != "" && (m.TUsando > 0f || s.Tick % 2 == 0) ? Boton.Usar : 0 }; }
        [Prueba] static void LaExRobaODaElPoder()
        {
            Sala s = Nueva(1, 6); Monito m = Solo(s, new V2(0, -100)); m.Recarga = 20f; s.CrearNpc("la_ex", new V2(0, -90)); bool conversa = false; Quieto(s, 20f, () => { foreach (Npc x in s.Npcs) conversa |= x.EstadoIA == Ia.Conversa; }); Ver.Si(conversa && m.Recarga <= 0f, "en visto: poder listo, " + m.Recarga);
            s = Nueva(1, 6); m = Solo(s, new V2(0, -100)); Npc n = s.CrearNpc("la_ex", new V2(0, -90)); for (int i = 0; i < 450 && n.EstadoIA != Ia.Huye; i++) { s.Entrada(0, Usa(s, m)); s.Avanzar(); } Quieto(s, 0.5f); ModuloGente g = s.Mod<ModuloGente>(); Ver.Si(g.SinPoder(m) && m.Recarga > 20f && n.EstadoIA == Ia.Huye, "contestaste: se lo llevo " + n.EstadoIA);
            Armar.Correr(s, 14f, () => { V2 d = n.Pos.XZ - m.Pos.XZ; m.Mov.Pila = 100f; s.Entrada(0, Armar.Ent(d.Normal, Boton.Correr)); }); Ver.Si(!g.SinPoder(m), "la tocas y lo devuelve");
        }
        [Prueba] static void LaBrujaCambiaPoderes()
        {
            Sala s = Nueva(2, 6); Monito m = Solo(s, new V2(0, -100)), o = s.MonitoDe(1); string a = m.Ficha.PoderId, b = o.Ficha.PoderId; s.Dar(m, "agua"); s.CrearNpc("bruja_tarot", new V2(0, -98.5f)); Armar.Correr(s, 6f, () => s.Entrada(0, Usa(s, m)));
            Ver.Si(m.Ficha.PoderId == b && o.Ficha.PoderId == a && m.Ficha.Nombre != o.Ficha.Nombre && !m.TieneItem("agua"), "cambiados: " + m.Ficha.PoderId); Ver.Si(m.Modelo != o.Modelo, "el cuerpo no cambia"); Quieto(s, 61f); Ver.Si(m.Ficha.PoderId == a && o.Ficha.PoderId == b, "y vuelven a los 60 s");
        }
        [Prueba] static void LaCobraCobraOEmbarga()
        {
            Sala s = Nueva(1, 6); Monito m = Solo(s, new V2(0, -100)); Vaca(s, 10); m.Recarga = 60f; s.CrearNpc("la_cobra", new V2(0, -90)); Quieto(s, 25f); Ver.Si(s.Run.Vaca == 4 && m.Recarga <= 0f, "paga 6 y queda cargado: " + s.Run.Vaca + " " + m.Recarga);
            s = Nueva(1, 6); m = Solo(s, new V2(0, -100)); s.CrearNpc("la_cobra", new V2(0, -90)); Quieto(s, 25f); Ver.Si(s.Mod<ModuloGente>().SinPoder(m), "sin plata, embargo");
        }
        [Prueba] static void LaDelAfterInvita()
        {
            Sala s = Nueva(2, 6); Monito m = Solo(s, new V2(0, -100)); s.Mandar(s.MonitoDe(1), new V2(40, -100)); string aviso = ""; s.AlAviso += (c, q, t) => { if (c == "invita_noche" && q == m) aviso = t; }; Npc n = s.CrearNpc("la_del_after", new V2(0, -92)); Armar.Correr(s, 22f, () => s.Entrada(0, Usa(s, m))); Ver.Si(aviso == n.Id.ToString(), "al decir que si avisa");
            s = Nueva(2, 6); m = Solo(s, new V2(0, -100)); s.Mandar(s.MonitoDe(1), new V2(40, -100)); aviso = ""; s.AlAviso += (c, q, t) => { if (c == "invita_noche") aviso = t; }; n = s.CrearNpc("la_del_after", new V2(0, -92)); Quieto(s, 50f); Ver.Si(aviso == "" && s.Buscar(n.Id) == null, "dos no y se va: " + n.EstadoIA);
        }
        [Prueba] static void LaPulseraYLosFlyers()
        {
            Sala s = Nueva(1, 6); Monito m = Solo(s, new V2(0, -100)); s.CrearNpc("promotora", new V2(0, -95)); for (int i = 0; i < 6 && !m.Tiene("embajador"); i++) { Armar.Correr(s, 20f, () => s.Entrada(0, m.Tiene("embajador") ? new Entrada() : Usa(s, m))); if (!m.Tiene("embajador") && s.Npcs.Count > 0) { s.Npcs[0].Borrar = true; s.Avanzar(); s = Nueva(1, 20 + i); m = Solo(s, new V2(0, -100)); s.CrearNpc("promotora", new V2(0, -95)); } }
            Ver.Si(m.Tiene("embajador"), "acepta la pulsera"); m.Recarga = 30f; Quieto(s, 5f); Ver.Cerca(m.Recarga, 20f, 1f, "recarga al doble"); Quieto(s, 60f); Ver.Si(s.Mod<ModuloGente>().SinPoder(m), "si no reparte, castigo");
        }
        [Prueba] static void ConElDjSeCorre() { Sala s = Nueva(1, 6); Monito m = Solo(s, new V2(0, -100)); s.CrearNpc("dj", new V2(0, -96)); bool rapido = false, lento = false, baila = false; Quieto(s, 50f, () => { rapido |= m.Fuerza("rapido", 1f) > 1.1f; lento |= m.Fuerza("lento", 1f) < 0.6f; baila |= Hubo(s, TipoEvento.Baile); }); Ver.Si(rapido && lento && baila, "tres temas: " + rapido + lento + baila); }

        // ---------- autoridad ----------
        [Prueba] static void LosPacosHacenCaminarDerecho()
        {
            Sala s = Nueva(1, 6); Monito m = Solo(s, new V2(0, -100)); m.Curadera = 60f; s.CrearNpc("pacos", new V2(0, -94)); Npc dos = s.CrearNpc("pacos", new V2(3, -94)); bool linea = false; float cur = 0; Vaca(s, 10); ushort q = 0;
            Armar.Correr(s, 14f, () => { m.Curadera = 30f + (linea ? 0f : 30f); foreach (Evento e in s.Eventos) if (e.Txt == "linea") { linea = true; cur = e.Pos.X; meta = e.Pos.XZ; ini = m.Pos.XZ; } V2 mv = new V2(0, 0); if (linea && !m.Tiene("pase")) mv = (meta + (meta - ini).Normal - m.Pos.XZ).Normal; Entrada x = Armar.Ent(mv); x.Seq = q++; s.Entrada(0, x); });
            Ver.Si(linea && m.Tiene("pase") && s.Run.Vaca == 10, "derecho pasa: linea " + linea + " vaca " + s.Run.Vaca);
            s = Nueva(1, 6); m = Solo(s, new V2(0, -100)); m.Curadera = 60f; Vaca(s, 10); s.CrearNpc("pacos", new V2(0, -94)); s.CrearNpc("pacos", new V2(3, -94)); linea = false; Quieto(s, 14f); Ver.Si(s.Run.Vaca == 6, "sin moverse, parte de 4: " + s.Run.Vaca);
        }
        [Prueba] static void LosPacosHuelenLaMota() { Sala s = Nueva(1, 6); Monito m = Solo(s, new V2(0, -100)); m.Curadera = 14f; Vaca(s, 10); s.Dar(m, "mota"); s.CrearNpc("pacos", new V2(0, -92)); s.CrearNpc("pacos", new V2(3, -92)); Quieto(s, 14f); Ver.Si(m.Llego && m.Donde == "preso", "se va en cana: " + m.Donde); }
        static V2 meta, ini; static void Vaca(Sala s, int n) { s.DarPlata(s.MonitoDe(0), n); }
        [Prueba] static void ElQueCorreEnElControlYLasDonuts()
        {
            Sala s = Nueva(1, 6); Monito m = Solo(s, new V2(-12, -100)); Npc n = s.CrearNpc("pacos", new V2(0, -94)); s.CrearNpc("pacos", new V2(3, -94)); bool persigue = false; Armar.Correr(s, 4f, () => { persigue |= n.EstadoIA == Ia.Persigue; s.Entrada(0, Armar.Ent(new V2(1, 0), Boton.Correr)); }); Ver.Si(persigue, "corriendo te siguen");
            s = Nueva(1, 6); m = Solo(s, new V2(0, -100)); m.Curadera = 60f; s.CrearObjeto(TipoObjeto.Donuts, new V3(5, 0, -92), 60f); n = s.CrearNpc("pacos", new V2(0, -94)); Npc dos = s.CrearNpc("pacos", new V2(3, -94)); Quieto(s, 5f); Ver.Si(n.EstadoIA == Ia.Come || dos.EstadoIA == Ia.Come, "las donuts los distraen: " + n.EstadoIA + " " + dos.EstadoIA); Quieto(s, 12f); Ver.Si(m.Tiene("pase"), "y despues dejan pasar");
        }
        [Prueba] static void ControlanALaJefa() { Sala s = Nueva(1, 6); Solo(s, new V2(0, -60)); s.CrearNpc("pacos", new V2(0, -94)); s.CrearNpc("pacos", new V2(3, -94)); Npc j = s.CrearNpc("rena", new V2(0, -100)); int t = 0; Quieto(s, 20f, () => { if (j.EstadoIA == "papeles") t++; }); Ver.Cerca(t / 30f, 8f, 0.3f, "8 s mostrando el carnet, una vez"); }

        // ---------- director ----------
        static Modulo[] Todo(Modificador? m = null) { ModuloDirector d = new ModuloDirector { Fijos = m }; d.Mios.Add("matona"); return new Modulo[] { d, new ModuloGente() }; }
        [Prueba] static void AparecenFueraDeVistaYSeVan()
        {
            int nuevas = 0; for (int sem = 1; sem <= 6; sem++)
            {
                Sala s = Nueva(2, sem, null, Todo(Modificador.Nada)); s.Npcs.Clear(); ModuloDirector d = s.Mod<ModuloDirector>(); HashSet<int> ya = new HashSet<int>(); foreach (Monito m in s.Monitos) m.VidaMax = m.Vida = 1e6f;
                Armar.Correr(s, 150f, () =>
                {
                    float t = s.TFase * 0.05f; for (int i = 0; i < 2; i++) s.Entrada(i, Armar.Ent(Mate.Dir(t + i), s.Tick / 200 % 2 == 0 ? Boton.Correr : 0)); Ver.Si(s.Npcs.Count <= ModuloDirector.MaxNpcs, "nunca mas de 26: " + s.Npcs.Count);
                    foreach (Npc n in s.Npcs) { if (!ya.Add(n.Id) || s.TFase < 18f || n.TEstado > 0.1f || n.Dueno != 0) continue; bool suelto = n.Ficha.Id == "matona" || n.Ficha.Id == "la_cobra" || n.Ficha.Id == "la_ex" || n.Ficha.Id == "ninja_pudahuel"; if (!suelto) continue; nuevas++; foreach (Monito m in s.Monitos) if (m.EnPie) Ver.Si(V2.Dist(m.Pos.XZ, n.Pos.XZ) > 22f, n.Ficha.Id + " aparece a " + V2.Dist(m.Pos.XZ, n.Pos.XZ)); }
                });
            }
            Ver.Si(nuevas >= 10, "aparece gente: " + nuevas);
        }
        [Prueba] static void LaTensionBajaDespuesDeUnaPelea()
        {
            Sala s = Nueva(1, 4, null, Todo(Modificador.Nada)); ModuloDirector d = s.Mod<ModuloDirector>(); Monito m = Solo(s, new V2(150, -150)); m.VidaMax = m.Vida = 1000f; Quieto(s, 1f); foreach (Npc x in s.Npcs) x.Borrar = true; Npc n = s.CrearNpc("matona", new V2(150, -140), Mate.PI); float max = 0f; Quieto(s, 40f, () => max = Math.Max(max, d.Tension)); Ver.Si(max > 0.6f, "sube con los golpes: " + max);
            foreach (Npc x in s.Npcs) x.Borrar = true; bool respiro = false; int antes = -1, durante = 0; float pre = 0f; Quieto(s, 9.5f, () => { respiro |= d.Respiro > 0f; if (d.Respiro > 0f) { if (antes < 0) { antes = 0; pre = d.Presupuesto; } } }); foreach (Npc x in s.Npcs) if (x.Ficha.Id == "matona" || x.Ficha.Id == "la_cobra") durante++;
            Ver.Si(d.Tension < max * 0.5f && respiro && durante == 0, "baja a " + d.Tension + " y nadie aparece en el respiro (" + durante + ")");
        }
        [Prueba] static void SubeConElTiempoYElAvance()
        { Sala s = Nueva(1, 4, null, Todo(Modificador.Nada)); ModuloDirector d = s.Mod<ModuloDirector>(); Monito m = Solo(s, new V2(0, 12)); Quieto(s, 0.5f); Ver.Si(d.Avance < 0.15f, "parte en cero: " + d.Avance); m.Sueno = 90f; Quieto(s, 0.5f); Ver.Si(d.Avance > 0.85f, "cayéndose de sueño: " + d.Avance); }
        [Prueba] static void CadaUnoEnSuLugar()
        {
            Sala s = Nueva(1, 4, null, Todo(Modificador.Nada)); ModuloDirector d = s.Mod<ModuloDirector>(); V2 p; float r; Ver.Si(d.Ubicar("Pronto Copec", true, out p, out r) && V2.Dist(p, new V2(60, 28)) < 4f, "Pronto " + p); Ver.Si(d.Ubicar("callejón detrás de Candelaria", false, out p, out r) && V2.Dist(p, new V2(0, 10)) < 16f, "Candelaria " + p); Ver.Si(d.Ubicar("esquina de la casa del Lillo", false, out p, out r) && V2.Dist(p, new V2(0, 136)) < 18f, "casa " + p);
            Ver.Si(!d.Ubicar("Marte", false, out p, out r), "lo que no existe, no");
            for (int k = 1; k <= 8; k++) { s = Nueva(1, k, null, Todo(Modificador.Nada)); bool caja = false, guardia = false; foreach (Npc n in s.Npcs) { caja |= n.Ficha.Id == "farmaceutica" && V2.Dist(n.Pos.XZ, new V2(-50, 27)) < 5f; guardia |= n.Ficha.Id == "guardia_candelaria"; } Ver.Si(caja && guardia, "la farmaceutica y el guardia estan puestos todas las noches, semilla " + k + ": " + string.Join(",", s.Npcs.ConvertAll(n => n.Ficha.Id + n.Pos))); }
        }
        [Prueba] static void LlamarALaJefa()
        {
            Dictionary<string, int> c = new Dictionary<string, int>(); for (int i = 1; i <= 16; i++)
            { Sala s = Nueva(1, i, null, Todo(Modificador.Nada)); Monito m = Solo(s, new V2(0, 130)); s.Avanzar(); s.Aviso("llamar_jefa", m, "0"); bool ev = Hubo(s, TipoEvento.Jefa); Npc j = null; foreach (Npc n in s.Npcs) if (n.Ficha.Clase == "jefa") { Ver.Si(j == null, "una sola"); j = n; } Ver.Si(ev && j != null && V2.Dist(j.Casa, new V2(0, 136)) < 1f && V2.Dist(j.Pos.XZ, m.Pos.XZ) > 8f, "aparece cerca de la reja"); s.Aviso("llamar_jefa", m, "0"); int k = 0; foreach (Npc n in s.Npcs) if (n.Ficha.Clase == "jefa") k++; Ver.Si(k == 1, "no se repite"); int v; c.TryGetValue(j.Ficha.Id, out v); c[j.Ficha.Id] = v + 1; s.Avanzar(); s.Aviso("fallo_reja", m, "0"); Ver.Si(j.Es(Marca.Furiosa), "fallar la enoja"); }
            Ver.Si(c.Count == 2, "a veces una, a veces la otra");
        }
        [Prueba] static void ModificadoresCambianLaNoche()
        {
            HashSet<int> cuantos = new HashSet<int>(); HashSet<Modificador> vistos = new HashSet<Modificador>(); for (int i = 1; i < 60; i++) { Sala s = Nueva(1, i, new MundoMuros(), Todo()); int n = 0; for (int b = 0; b < 10; b++) if (((int)s.Run.Mods >> b & 1) != 0) { n++; vistos.Add((Modificador)(1 << b)); } cuantos.Add(n); Ver.Si(n <= 3, "a lo mas 3"); }
            Ver.Si(cuantos.Count == 4 && vistos.Count == 10, "de 0 a 3, y salen todos: " + cuantos.Count + " " + vistos.Count);
            MundoMuros w = new MundoMuros(); Nueva(1, 3, w, Todo(Modificador.PuenteCortado)); Ver.Si((w.Cortados[0] ? 1 : 0) + (w.Cortados[1] ? 1 : 0) + (w.Cortados[2] ? 1 : 0) == 1, "un puente cortado");
            Ver.Si(Nueva(1, 3, null, Todo(Modificador.NocheDeMinas)).Mod<ModuloDirector>().Puestos > Nueva(1, 3, null, Todo(Modificador.Nada)).Mod<ModuloDirector>().Puestos + 3, "noche de minas: mas minas"); Ver.Si(Nueva(1, 3, null, Todo(Modificador.Niebla)).Mod<ModuloGente>().Luz < 0.7f, "con niebla ven menos");
            Sala v = Nueva(1, 3, null, Todo(Modificador.Velaton)); int velas = 0; foreach (Objeto o in v.Objetos) if (o.Tipo == TipoObjeto.Vela) velas++; Ver.Si(velas == 8, "velas en la rotonda");
        }
        [Prueba] static void NocheCompletaConTodosAdentro()
        {
            Sala s = Nueva(8, 9, new MundoMuros().Muro(-30, 40, -8, 44).Muro(8, 70, 40, 74), Todo(Modificador.NocheDeMinas | Modificador.Quiltros | Modificador.PartidoCDA | Modificador.Lluvia)); Azar az = new Azar(3); Entrada[] e = new Entrada[8]; int max = 0; Vaca(s, 60);
            Armar.Correr(s, 300f, () => { if (s.Tick % 30 == 0) for (int i = 0; i < 8; i++) { Monito m = s.MonitoDe(i); if (m == null) continue; if (m.Mov.Estado == Estado.Caido) s.Revivir(m, null, 60f); e[i] = new Entrada { Mover = (new V2(az.Entre(-60f, 60f), Math.Min(130f, s.TFase * 0.6f)) - m.Pos.XZ).Normal, Rumbo = az.Entre(-3f, 3f), Botones = (az.Prob(0.4f) ? Boton.Correr : 0) | (az.Prob(0.4f) ? Boton.Usar : 0) | (az.Prob(0.3f) ? Boton.Golpe : 0) }; } for (int i = 0; i < 8; i++) s.Entrada(i, e[i]); if (s.TFase > 150f && s.Tick % 300 == 0) s.Aviso("llamar_jefa", s.Monitos[0], "0"); max = Math.Max(max, s.Npcs.Count); Ver.Si(s.Npcs.Count <= ModuloDirector.MaxNpcs, "tope " + ModuloDirector.MaxNpcs + ": " + s.Npcs.Count); });
            Ver.Si(max >= ModuloDirector.MaxNpcs - 3, "hay harta gente: " + max);          // el director suelta gente hasta MaxNpcs - 3 y deja el resto para los puestos fijos
        }
        [Prueba] static void VeintiseisNpcsBaratos()
        {
            Sala s = Nueva(8, 9, new MundoMuros().Muro(-30, 40, -8, 44)); foreach (Monito m in s.Monitos) m.VidaMax = m.Vida = 1e6f; List<FichaNpc> l = s.Fichas.Npcs; for (int i = 0; i < 26; i++) s.CrearNpc(i % 2 == 0 ? "matona" : l[i].Id, new V2(i * 2 - 26, 30)); ModuloGente g = s.Mod<ModuloGente>();
            for (int i = 0; i < 90; i++) s.Avanzar(); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); long mem = GC.GetAllocatedBytesForCurrentThread(); int n = 900; for (int i = 0; i < n; i++) g.Tick(Reglas.Dt); double ms = w.Elapsed.TotalMilliseconds / n; mem = (GC.GetAllocatedBytesForCurrentThread() - mem) / n;
            if (Environment.GetEnvironmentVariable("VER") != null) Console.WriteLine("    " + ms.ToString("0.000") + " ms y " + mem + " bytes por tick"); Ver.Si(ms < 1.5, "tick de " + s.Npcs.Count + " npcs: " + ms + " ms"); Ver.Si(mem < 6000, "sin basura: " + mem + " bytes por tick");
        }
    }
}
