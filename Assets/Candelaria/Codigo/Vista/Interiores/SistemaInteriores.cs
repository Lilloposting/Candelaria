using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using Pz = Cande.Interiores; // piezas puras; con alias para no chocar con nombres de otros módulos

namespace Cande.Vista
{
    /// <summary>
    /// Los locales por dentro (McDo, Líquidos, la Copec, la farmacia y la casa del after), cómo se ven de afuera, la transición de la puerta y las ayudas de cada misión.
    /// Solo existe en pantalla el local donde está mi monito. Va después de Atmosfera y Camara en Arranque.Sistemas: adentro pisa la luz ambiente, la neblina y el largo de la cámara, y al salir los suelta.
    /// </summary>
    public sealed class SistemaInteriores : Sistema
    {
        public static SistemaInteriores Yo { get; private set; }
        /// <summary>Estoy dentro de un local: los demás sistemas pueden apagar lluvia, halos, relámpagos y ruido de calle.</summary>
        public static bool Adentro { get { return Yo != null && Yo.actual != null; } }
        /// <summary>El local donde está mi monito, o null.</summary>
        public LocalInterior Local { get { return actual; } }
        /// <summary>Dibujar letreros, humo y resplandores en la entrada de cada parada. Apagar si Ciudad los pone a su manera con FachadasI.</summary>
        public bool DibujarAfuera = true;
        /// <summary>Encuentra los locales en el mundo de la partida; se cambia solo si el mundo viene envuelto en otro.</summary>
        public Func<IMundo, MundoConInteriores> MundoDe = m => m as MundoConInteriores;
        /// <summary>Lo conecta el integrador: registra una luz de verdad para las fachadas (posición, color, alcance, fuerza) y devuelve su número. Ver SistemaAtmosfera.AgregarLuz.</summary>
        public static Func<Vector3, Color, float, float, int> AgregarLuz; public static Action<int> QuitarLuz;
        /// <summary>Todo está armado y con textura.</summary>
        public bool Lista { get { return listo; } }

        sealed class Pieza { public Transform T; public string Id; public Vector3 Casa, Vel, Giro; public float Suelta; }
        sealed class Sala3 { public Pz.DecoradoI D; public Pz.LuzGuardada Luz; public GameObject G; public Material Fijo, Aire; public readonly List<Pieza> Piezas = new List<Pieza>(); }
        sealed class Frente { public Pz.FachadaI F; public GameObject G; public Vector3 Pos; public float Rumbo; public int Local = -1; public readonly List<int> Luces = new List<int>(); }

        readonly Dictionary<string, Sala3> salas = new Dictionary<string, Sala3>(); readonly Dictionary<string, Mesh[]> mallasFrente = new Dictionary<string, Mesh[]>(); readonly List<Frente> frentes = new List<Frente>(); Transform raiz; MaterialInterior mat; Material frenteFijo, frenteAire; Task<bool> obra; byte[][] capas, hojas; bool listo; string falla;
        MundoConInteriores mundo; LocalInterior actual; float tiempo; PantallaParadas pantalla; readonly Vector4[] cuerpos = new Vector4[16], rotas = new Vector4[4]; int iRota;
        // lo que está pasando
        string suceso = ""; float tSuceso, cortina = 1f, cortinaVista = 1f, corte, mojado, cheddar; bool torre, torreBotada; Vector3 ultimaRisa = Vector3.one * 1e9f, ultimaCumbia = Vector3.one * 1e9f;
        // lo que se le pisa al ambiente
        bool pisado; float lejosAntes; LightShadows sombraAntes; Light sol;
        // guerra de papas
        readonly List<Pieza> papas = new List<Pieza>(); float tPapa;
        static readonly int GLuces = Shader.PropertyToID("_InteriorLuces"), GTiempo = Shader.PropertyToID("_InteriorTiempo"), GCuerpos = Shader.PropertyToID("_InteriorCuerpos"), GRotas = Shader.PropertyToID("_InteriorRotas");

        protected override void Crear()
        {
            Yo = this; raiz = new GameObject("Interiores").transform; raiz.SetParent(J.transform, false); mat = new MaterialInterior(); pantalla = new PantallaParadas(J);
            Dictionary<string, byte[]> luces = new Dictionary<string, byte[]>(); foreach (PlanoInterior p in MedidasInteriores.Todos) { TextAsset t = Resources.Load<TextAsset>("Interiores/" + p.Id); luces[p.Id] = t != null ? t.bytes : null; if (t != null) Resources.UnloadAsset(t); }
            obra = Task.Run(() => Preparar(luces));
        }
        /// <summary>En otro hilo: texturas, mallas y, si la luz guardada no calza con las medidas, la cocina de nuevo.</summary>
        bool Preparar(Dictionary<string, byte[]> luces)
        {
            try
            {
                byte[][] c = new byte[Pz.CapaI.Total][]; for (int i = 0; i < c.Length; i++) c[i] = Pz.CapaI.Hacer(i); capas = c; hojas = Pz.LaminasI.Pintar();
                foreach (PlanoInterior p in MedidasInteriores.Todos)
                {
                    Sala3 s = new Sala3 { D = Pz.DecoradoI.De(p) }; Pz.LuzGuardada l = Pz.LuzGuardada.Leer(luces[p.Id]); int firma = s.D.Firma(); int an, al; Pz.HornoI.Empacar(s.D.M, out an, out al);
                    if (l == null || l.Firma != firma || l.Vertices.Length != s.D.M.Nv * 4 || l.Ancho != an || l.Alto != al) { falla = (falla ?? "") + " " + p.Id; Pz.HornoI h = new Pz.HornoI(s.D.M, s.D.Focos, s.D.Ambiente, new V3(-p.MedioX, 0f, -p.MedioZ), new V3(p.MedioX, p.Alto, p.MedioZ), 0, false); h.Cocinar(); l = Pz.LuzGuardada.De(h, firma); }
                    Pz.HornoI.Poner(s.D.M, l.Vertices); foreach (Pz.ParteI q in s.D.Partes) Sondear(q, l); s.Luz = l; lock (salas) salas[p.Id] = s;
                }
                return true;
            }
            catch (Exception e) { falla = e.ToString(); return false; }
        }
        static void Sondear(Pz.ParteI q, Pz.LuzGuardada l)
        {
            for (int i = 0; i < q.M.Nv; i++) { Pz.VertI v = q.M.V[i]; float r, g, b, w; Pz.HornoI.Sonda(l.Sondas, l.Sx, l.Sy, l.Sz, l.Smin, new V3(v.X, v.Y, v.Z) + q.Pos, Pz.MallaI.Nor(v.N).Normal, out r, out g, out b, out w); q.M.V[i].L = Co(r) | Co(g) << 8 | Co(b) << 16 | Co(w) << 24; }
        }
        static uint Co(float x) { return (uint)Mathf.Clamp((int)(Mathf.Sqrt(Mathf.Clamp01(x / Pz.HornoI.Rango)) * 255f), 0, 255); }

        // ---------- ciclo ----------
        public override void PartidaNueva(IPartida p) { Vaciar(); mundo = MundoDe != null && p.Mundo != null ? MundoDe(p.Mundo) : null; if (mundo == null) Debug.LogWarning("La partida no trae MundoConInteriores: no se entra a ningún local"); pantalla.Limpiar(); }
        public override void PartidaCerrada() { Vaciar(); mundo = null; pantalla.Limpiar(); }
        public override void FaseNueva(Fase f) { if (f != Fase.Run) { suceso = ""; torre = false; cortina = cortinaVista = 1f; corte = 0f; pantalla.Limpiar(); if (f == Fase.Intro) { ultimaRisa = ultimaCumbia = Vector3.one * 1e9f; QuitarFrente("after"); QuitarFrente("plaza"); foreach (int k in new List<int>(cerrados)) Cerrado(k, false); } } }
        void Vaciar() { Soltar(); actual = null; cerrados.Clear(); foreach (Sala3 s in salas.Values) if (s.G != null) s.G.SetActive(false); foreach (Frente f in frentes) Botar(f); frentes.Clear(); suceso = ""; torre = false; cortina = cortinaVista = 1f; corte = mojado = cheddar = 0f; foreach (Pieza q in papas) UnityEngine.Object.Destroy(q.T.gameObject); papas.Clear(); for (int i = 0; i < 4; i++) rotas[i] = Vector4.zero; }

        public override void AlEvento(in Evento e)
        {
            pantalla.AlEvento(e, mundo);
            if (e.Tipo == TipoEvento.Sonido)
            {
                if (e.Txt == "vidrio" && actual != null && actual.Plano.Id == "liquidos" && actual.Tiene(e.Pos)) { if (!(torre && EnTorre(e.Pos))) Quebrar(e.Pos); }
                else if (e.Txt == "risa") ultimaRisa = e.Pos.U(); else if (e.Txt == "cumbia") ultimaCumbia = e.Pos.U(); return;
            }
            if (e.Tipo != TipoEvento.Efecto) return;
            if (e.Txt == "polvo") { if (torre && !torreBotada && actual != null && EnTorre(e.Pos)) BotarTorre(e.Pos); return; }
            // la sala hace sonar y humear las paradas que se ven de lejos: por ahí se sabe dónde quedaron la plaza y el after de esta noche
            if (e.Txt == "humo" && (e.Pos.U() - ultimaRisa - Vector3.up * 3f).sqrMagnitude < 0.1f) { PonerFrente("plaza", new Vector3(e.Pos.X, e.Pos.Y - 3f, e.Pos.Z), 0f); return; }
            if (e.Txt == "luz" && mundo != null && (e.Pos.U() - ultimaCumbia - Vector3.up * 3f).sqrMagnitude < 0.1f) { foreach (LocalInterior l in mundo.Locales) if (l.Casa != null) { bool patio = V2.Dist(l.Casa.Entrada, e.Pos.XZ) < 0.5f; if (!patio && V2.Dist(l.Afuera, e.Pos.XZ) > 1.5f) continue; V2 q = patio ? l.Casa.Entrada : l.Afuera - Mate.Dir(l.RumboAfuera) * 1.1f; PonerFrente("after", new Vector3(q.X, mundo.Suelo(q.X, q.Z, 3f), q.Z), l.RumboAfuera); break; } return; }
            if (AvisosParada.Es(e, AvisosParada.Cortina)) { Cerrado(e.A, e.N <= 0f); if (actual != null && e.A == actual.Indice) { cortina = e.N; if (cortinaVista - cortina > 0.12f) cortinaVista = cortina; } return; }
            if (AvisosParada.Es(e, AvisosParada.Suceso) && actual != null && e.B == actual.Indice)
            {
                string id = AvisosParada.Parte(e.Txt, 2); if (e.A == 1) { suceso = id; tSuceso = e.N; if (id == "torre_latas") ArmarTorre(); }
                else { if (id == suceso) suceso = ""; if (id == "torre_latas" && !torreBotada) torre = false; }
            }
        }

        public override void Cuadro(float dt)
        {
            tiempo += dt; if (!listo) Revisar(); Shader.SetGlobalVector(GTiempo, new Vector4(tiempo, dt, 0f, 0f)); IPartida p = J.Partida; EntidadVista mia = p != null ? p.Mia : null;
            LocalInterior l = mundo == null ? null : mia != null ? mundo.En(mia.Pos) : J.Camara != null ? mundo.En(J.Camara.transform.position.C()) : null; if (l != actual) Cambiar(l);
            if (tSuceso > 0f) { tSuceso -= dt; if (tSuceso <= -2f) suceso = ""; }
            corte = Mathf.MoveTowards(corte, suceso == "corte_luz" ? 1f : 0f, dt * (suceso == "corte_luz" ? 9f : 2.5f)); mojado = Mathf.MoveTowards(mojado, suceso == "piso_trapeado" ? 1f : 0f, dt * 0.8f); cheddar = Mathf.MoveTowards(cheddar, suceso == "piscina_cheddar" ? 1f : 0f, dt * 0.35f); cortinaVista = Mathf.MoveTowards(cortinaVista, cortina, dt * 0.12f);
            Cuerpos(p); if (actual != null) Mover(dt, p); Frentes(); pantalla.Cuadro(dt, p, actual, cortinaVista);
        }

        void Revisar()
        {
            if (obra == null || !obra.IsCompleted) return; if (!obra.Result) { if (falla != null) Debug.LogError("Interiores: " + falla); obra = null; return; }
            if (falla != null) Debug.LogWarning("La luz guardada no calza con las medidas; se cocinó de nuevo en baja calidad:" + falla + ". Corre Herramientas/net/VerInteriores -- guardar"); mat.Texturas(capas, hojas, J.Opciones.Calidad); capas = hojas = null; listo = true; if (actual != null) Armar(actual);
        }

        // ---------- armar y mostrar un local ----------
        void Cambiar(LocalInterior l)
        {
            LocalInterior antes = actual; actual = l; if (antes != null) { Sala3 s; if (salas.TryGetValue(antes.Plano.Id, out s) && s.G != null) s.G.SetActive(false); } suceso = ""; torre = torreBotada = false; corte = mojado = cheddar = 0f; cortina = cortinaVista = 1f; for (int i = 0; i < 4; i++) rotas[i] = Vector4.zero; foreach (Pieza q in papas) UnityEngine.Object.Destroy(q.T.gameObject); papas.Clear();
            if (l == null) Soltar(); else Armar(l); pantalla.Cruzar(l, antes); foreach (Frente f in frentes) if (f.G != null) f.G.SetActive(false);
        }
        void Armar(LocalInterior l)
        {
            if (!listo) return; Sala3 s; if (!salas.TryGetValue(l.Plano.Id, out s)) return;
            if (s.G == null)
            {
                s.G = new GameObject(l.Plano.Nombre); s.G.transform.SetParent(raiz, false); s.Fijo = mat.Fijo(s.D, MaterialInterior.Mapa(s.Luz)); s.Aire = mat.Aire(s.D); MaterialInterior.Poner(MaterialInterior.Subir(s.D.M, l.Plano.Id), "Fijo", s.G.transform, s.Fijo); if (s.Aire != null && s.D.Aire.Ni > 0) MaterialInterior.Poner(MaterialInterior.Subir(s.D.Aire, "aire"), "Aire", s.G.transform, s.Aire); Mesh lata = null;
                foreach (Pz.ParteI q in s.D.Partes) { bool esLata = q.Id.StartsWith("lata", StringComparison.Ordinal); Mesh m = esLata && lata != null ? lata : MaterialInterior.Subir(q.M, q.Id); if (esLata) lata = m; MeshRenderer r = MaterialInterior.Poner(m, q.Id, s.G.transform, s.Fijo); r.transform.localPosition = q.Pos.U(); r.transform.localRotation = Ejes.Giro(q.Rumbo); s.Piezas.Add(new Pieza { T = r.transform, Id = q.Id, Casa = q.Pos.U() }); }
                s.D.M.V = new Pz.VertI[0]; s.D.M.I = new int[0];
            }
            Vector3 o = new Vector3(l.Centro.X, l.Piso, l.Centro.Z); s.G.transform.position = o; s.G.SetActive(true); MaterialInterior.Origen(s.Fijo, o, l.Plano.Alto); MaterialInterior.Origen(s.Aire, o, l.Plano.Alto); foreach (Pieza q in s.Piezas) { q.T.localPosition = q.Casa; q.Suelta = 0f; bool ver = q.Id == "cortina"; if (q.T.gameObject.activeSelf != ver) q.T.gameObject.SetActive(ver); }
        }
        Sala3 S3 { get { Sala3 s; return actual != null && salas.TryGetValue(actual.Plano.Id, out s) && s.G != null ? s : null; } }

        void Cuerpos(IPartida p)
        {
            int n = 0; if (p != null && p.Entidades != null && actual != null) { IList<EntidadVista> l = p.Entidades; for (int i = 0; i < l.Count && n < 16; i++) { EntidadVista e = l[i]; if (e.Clase != Clase.Monito && e.Clase != Clase.Npc || e.Es(Marca.Fantasma) || e.Es(Marca.Invisible) || !actual.Tiene(e.Pos)) continue; bool echado = e.Pose == Estado.Durmiendo || e.Pose == Estado.Caido || e.Pose == Estado.Flop || e.Pose == Estado.Muerto; cuerpos[n++] = new Vector4(e.Pos.X, e.Pos.Y, e.Pos.Z, echado ? 0.6f : 0.36f); } }
            for (; n < 16; n++) cuerpos[n] = new Vector4(0f, -999f, 0f, 0f); Shader.SetGlobalVectorArray(GCuerpos, cuerpos); Shader.SetGlobalVectorArray(GRotas, rotas);
        }

        /// <summary>Lo que se mueve en el local de ahora.</summary>
        void Mover(float dt, IPartida p)
        {
            Sala3 s = S3; string id = actual.Plano.Id; float cura = p != null && p.Yo != null ? Movimiento.Tambaleo(p.Yo.Curadera) : 0.3f, b = 1f;
            if (s != null)
            {
                Color cb = MaterialInterior.Lin(s.D.ColorB); if (id == "after") cb = Fiesta(tiempo); else if (id == "liquidos") { float apuro = Mathf.Clamp01((0.6f - cortinaVista) / 0.6f), alarma = 0.5f + 0.5f * Mathf.Sin(tiempo * (5f + 7f * apuro)); b = Mathf.Lerp(0.25f + alarma * 1.6f * apuro, 1.3f, corte); }
                else if (id == "mcdo") b = 1f; MaterialInterior.ColorB(s.Fijo, cb); MaterialInterior.ColorB(s.Aire, cb);
                if (id == "mcdo") { ZonaInterior z; if (actual.Plano.Zona("trapeado", out z)) { float k = mojado; Vector2 c = new Vector2((z.X0 + z.X1) * 0.5f, (z.Z0 + z.Z1) * 0.5f), m = new Vector2(z.X1 - z.X0, z.Z1 - z.Z0) * (0.5f * k); MaterialInterior.Mojado(s.Fijo, k < 0.02f ? new Vector4(1f, 1f, -1f, -1f) : new Vector4(c.x - m.x, c.y - m.y, c.x + m.x, c.y + m.y)); } if (suceso == "guerra_papas") Papas(dt, s); }
                for (int i = 0; i < s.Piezas.Count; i++) Pieza1(s.Piezas[i], dt);
            }
            for (int i = papas.Count - 1; i >= 0; i--) { Pieza q = papas[i]; Volar(q, dt, 0.02f); if (q.Suelta > 9f) { UnityEngine.Object.Destroy(q.T.gameObject); papas.RemoveAt(i); } }
            float titila = corte > 0.02f && corte < 0.98f ? Mathf.PerlinNoise(tiempo * 30f, 0f) : 1f; Shader.SetGlobalVector(GLuces, new Vector4(Mathf.Lerp(1f, 0.05f, corte) * titila, b, 1f, cura));
        }
        void Pieza1(Pieza q, float dt)
        {
            bool ver; if (q.Id == "cortina") { q.T.localPosition = q.Casa + Vector3.up * (2.5f * cortinaVista + (cortinaVista < 0.98f && cortinaVista > 0.02f ? Mathf.Sin(tiempo * 31f) * 0.004f : 0f)); return; }
            if (q.Id == "cheddar") { ver = cheddar > 0.01f; if (q.T.gameObject.activeSelf != ver) q.T.gameObject.SetActive(ver); q.T.localPosition = q.Casa + Vector3.up * (-0.4f + 0.45f * cheddar + Mathf.Sin(tiempo * 1.7f) * 0.012f); return; }
            if (q.Id == "oferta") { ver = suceso == "oferta"; if (q.T.gameObject.activeSelf != ver) q.T.gameObject.SetActive(ver); if (ver) q.T.localRotation = Quaternion.Euler(0f, tiempo * 90f, 0f); return; }
            if (q.Id.StartsWith("lata", StringComparison.Ordinal)) { ver = torre; if (q.T.gameObject.activeSelf != ver) q.T.gameObject.SetActive(ver); if (ver && torreBotada) Volar(q, dt, 0.08f); else if (ver) q.T.localRotation = Quaternion.Euler(Mathf.Sin(tiempo * 3f + q.Casa.y * 2f) * q.Casa.y * 0.8f, 0f, Mathf.Cos(tiempo * 2.3f) * q.Casa.y * 0.8f); }
        }
        /// <summary>Caída simple con rebote en el piso.</summary>
        static void Volar(Pieza q, float dt, float radio)
        {
            q.Suelta += dt; Vector3 x = q.T.localPosition; q.Vel.y -= 11f * dt; x += q.Vel * dt; if (x.y < radio) { x.y = radio; q.Vel = new Vector3(q.Vel.x * 0.62f, -q.Vel.y * 0.36f, q.Vel.z * 0.62f); q.Giro *= 0.6f; if (q.Vel.sqrMagnitude < 0.05f) q.Vel = Vector3.zero; } q.T.localPosition = x; q.T.Rotate(q.Giro * dt, Space.World);
        }
        static Color Fiesta(float t) { float b = t * 0.9f; int i = Mathf.FloorToInt(b); float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((b - i) * 3f)); Color a = Tono(i), c = Tono(i + 1); return Color.Lerp(a, c, k) * (0.8f + 0.35f * Mathf.Pow(1f - (t * 1.8f - Mathf.Floor(t * 1.8f)), 2f)); }
        static readonly Color[] tonos = { new Color(1f, 0.08f, 0.55f), new Color(0.1f, 0.45f, 1f), new Color(0.75f, 0.12f, 1f), new Color(1f, 0.35f, 0.06f), new Color(0.06f, 0.9f, 0.75f) };
        static Color Tono(int i) { return tonos[(i % tonos.Length + tonos.Length) % tonos.Length]; }

        // ---------- cosas que pasan ----------
        bool EnTorre(V3 p) { ZonaInterior z; return actual != null && actual.Plano.Zona("torre", out z) && V3.Dist(actual.ALocal(p), z.Centro) < 2.2f; }
        void ArmarTorre() { torre = true; torreBotada = false; Sala3 s = S3; if (s == null) return; foreach (Pieza q in s.Piezas) if (q.Id.StartsWith("lata", StringComparison.Ordinal)) { q.T.localPosition = q.Casa; q.T.localRotation = Quaternion.identity; q.Suelta = 0f; } }
        void BotarTorre(V3 de) { torreBotada = true; Sala3 s = S3; if (s == null) return; Vector3 o = actual.ALocal(de).U(); foreach (Pieza q in s.Piezas) if (q.Id.StartsWith("lata", StringComparison.Ordinal)) { Vector3 d = q.Casa - o; d.y = 0f; d = d.sqrMagnitude > 0.01f ? d.normalized : Vector3.forward; q.Vel = d * UnityEngine.Random.Range(1f, 3.6f) + Vector3.up * UnityEngine.Random.Range(0.5f, 2.6f) + UnityEngine.Random.insideUnitSphere * 0.7f; q.Giro = UnityEngine.Random.insideUnitSphere * 620f; } }
        /// <summary>Desaparecen las botellas de la repisa más cercana a donde sonó el vidrio.</summary>
        void Quebrar(V3 p)
        {
            V3 q = actual.ALocal(p); float md = 9f; V3 r = q; foreach (CajaInterior c in actual.Plano.Muebles) { if (c.Id != "gondola" && c.Id != "repisa") continue; bool oeste = q.X < (c.X0 + c.X1) * 0.5f; V3 v = new V3(oeste && c.Id == "gondola" ? c.X0 + 0.15f : c.X1 - 0.15f, 0f, Mathf.Clamp(q.Z, c.Z0 + 0.15f, c.Z1 - 0.15f)); float d = V2.Dist(v.XZ, q.XZ); if (d < md) { md = d; r = v; } } if (md > 2.5f) return;
            float[] ys = { 0.66f, 1.14f, 1.56f }; r.Y = ys[iRota % 3]; V3 w = actual.AMundo(r); rotas[iRota++ % 4] = new Vector4(w.X, w.Y, w.Z, 0.24f);
        }
        void Papas(float dt, Sala3 s)
        {
            tPapa -= dt; if (tPapa > 0f || papas.Count > 60 || J.Partida == null) return; tPapa = 0.09f; Mesh m = PapaMalla(); GameObject g = MaterialInterior.Poner(m, "papa", s.G.transform, s.Fijo).gameObject; Vector3 a = new Vector3(UnityEngine.Random.Range(-9f, 5f), UnityEngine.Random.Range(1f, 1.8f), UnityEngine.Random.Range(-5f, 2.5f)); g.transform.localPosition = a; g.transform.localRotation = UnityEngine.Random.rotation; papas.Add(new Pieza { T = g.transform, Vel = new Vector3(UnityEngine.Random.Range(-5f, 5f), UnityEngine.Random.Range(2.5f, 5f), UnityEngine.Random.Range(-5f, 5f)), Giro = UnityEngine.Random.insideUnitSphere * 700f });
        }
        Mesh papa; Mesh PapaMalla() { if (papa != null) return papa; Pz.MallaI m = new Pz.MallaI(); m.CajaC(0f, -0.05f, 0f, 0.022f, 0.1f, 0.022f, new Pz.PintaI(0xffd45a), 63); for (int i = 0; i < m.Nv; i++) m.V[i].L = 0x00A0A0A0u; return papa = MaterialInterior.Subir(m.Cerrar(), "papa"); }

        // ---------- luz de adentro ----------
        /// <summary>Después de todos: la neblina, la luna y el largo de la cámara son de la calle, no de aquí.</summary>
        public override void CuadroTarde(float dt)
        {
            Sala3 s = S3; if (s == null) { Soltar(); return; } Camera c = J.Camara; Light l = RenderSettings.sun; if (!pisado) { pisado = true; lejosAntes = c != null ? c.farClipPlane : 0f; sol = l; if (sol != null) sombraAntes = sol.shadows; } if (c != null) c.farClipPlane = 60f;
            EntidadVista mia = J.Partida != null ? J.Partida.Mia : null; V3 q = actual.ALocal(mia != null ? mia.Pos : c != null ? c.transform.position.C() : new V3()); q.Y = 1.1f; float ap = Mathf.Lerp(1f, 0.05f, corte), bf = s.D.Pl.Id == "liquidos" ? 0.3f : 1f; Color cb = actual.Plano.Id == "after" ? Fiesta(tiempo) : MaterialInterior.Lin(s.D.ColorB) * bf; Color tin = MaterialInterior.Lin(s.D.Tinte) * s.D.Exposicion;
            Color lado = (Son(s, q, new V3(1, 0, 0), ap, cb) + Son(s, q, new V3(-1, 0, 0), ap, cb) + Son(s, q, new V3(0, 0, 1), ap, cb) + Son(s, q, new V3(0, 0, -1), ap, cb)) * 0.25f, arriba = Son(s, q, new V3(0, 1, 0), ap, cb), abajo = Son(s, q, new V3(0, -1, 0), ap, cb);
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Gama(Color.Lerp(lado, arriba, 0.75f) * tin * 0.85f); RenderSettings.ambientEquatorColor = Gama(lado * tin * 0.95f); RenderSettings.ambientGroundColor = Gama(Color.Lerp(lado, abajo, 0.7f) * tin); RenderSettings.fogDensity = 0.0008f; RenderSettings.fogColor = Color.black;
            if (l != null) { l.shadows = LightShadows.None; l.transform.rotation = Quaternion.LookRotation(-s.D.DirClave.U().normalized, Vector3.up); l.color = Ejes.Hex(s.D.ColorClave.ToString("x6"), Color.white); float nivel = Mathf.Clamp((arriba.r + arriba.g + arriba.b) * 0.8f, 0.05f, 1.3f); l.intensity = s.D.FuerzaClave * nivel * s.D.Exposicion; }
        }
        static Color Son(Sala3 s, V3 p, V3 n, float ap, Color cb) { float r, g, b, w; Pz.LuzGuardada l = s.Luz; Pz.HornoI.Sonda(l.Sondas, l.Sx, l.Sy, l.Sz, l.Smin, p, n, out r, out g, out b, out w); return new Color(r * ap + cb.r * w, g * ap + cb.g * w, b * ap + cb.b * w, 1f); }
        static Color Gama(Color c) { c.r = Mathf.Min(c.r, 4f); c.g = Mathf.Min(c.g, 4f); c.b = Mathf.Min(c.b, 4f); Color g = c.gamma; g.a = 1f; return g; }
        void Soltar() { if (!pisado) return; pisado = false; if (J.Camara != null && lejosAntes > 0f) J.Camara.farClipPlane = lejosAntes; if (sol != null) sol.shadows = sombraAntes; sol = null; }

        // ---------- por fuera ----------
        void Frentes()
        {
            if (!listo || !DibujarAfuera || mundo == null) return; if (frentes.Count == 0 || !tieneFijos) { tieneFijos = true; foreach (LocalInterior l in mundo.Locales) if (l.Lugar != null) PonerFrente(cerrados.Contains(l.Indice) ? "liquidos_cerrado" : l.Plano.Id, new Vector3(l.Lugar.Entrada.X, mundo.Suelo(l.Afuera.X, l.Afuera.Z, 3f), l.Lugar.Entrada.Z), l.RumboAfuera, true, l.Indice); }
            if (actual != null || J.Camara == null) return; Shader.SetGlobalVector(GLuces, new Vector4(1f, 1f, 1f, 0.3f)); if (frenteFijo != null) { Color c = Fiesta(tiempo); MaterialInterior.ColorB(frenteFijo, c); MaterialInterior.ColorB(frenteAire, c); } Vector3 o = J.Camara.transform.position; int vistos = 0;
            foreach (Frente f in frentes) { float d = (f.Pos - o).sqrMagnitude, m = f.F.SeVe + 30f; bool ver = d < m * m && vistos < 8; if (ver) vistos++; if (f.G.activeSelf != ver) f.G.SetActive(ver); }
        }
        bool tieneFijos; readonly HashSet<int> cerrados = new HashSet<int>();
        /// <summary>Líquidos bajó o subió la cortina: cambia el letrero de la calle.</summary>
        void Cerrado(int local, bool si)
        {
            if (si ? !cerrados.Add(local) : !cerrados.Remove(local)) return; for (int i = 0; i < frentes.Count; i++) { Frente f = frentes[i]; if (f.Local != local) continue; bool fijos = tieneFijos; Botar(f); frentes.RemoveAt(i); tieneFijos = fijos; PonerFrente(si ? "liquidos_cerrado" : "liquidos", f.Pos, f.Rumbo, true, local); return; }
        }
        void PonerFrente(string id, Vector3 pos, float rumbo, bool varios = false, int local = -1)
        {
            if (!listo || !DibujarAfuera) return; if (!varios) foreach (Frente x in frentes) if (x.F.Id == id) { if ((x.Pos - pos).sqrMagnitude < 4f) return; Botar(x); frentes.Remove(x); break; } Pz.FachadaI f = Pz.FachadasI.De(id); if (f == null) return; Mesh[] ms;
            if (!mallasFrente.TryGetValue(id, out ms)) { Pz.MallaI a = new Pz.MallaI(), b = new Pz.MallaI(); Pz.FachadasI.Armar(f, a, b); a.Cerrar(); b.Cerrar(); for (int i = 0; i < a.Nv; i++) a.V[i].L = 0x00484040u; mallasFrente[id] = ms = new[] { MaterialInterior.Subir(a, "frente " + id), MaterialInterior.Subir(b, "aire " + id) }; }
            if (frenteFijo == null) { Pz.DecoradoI d = salas["farmacia"].D; Texture2D negro = new Texture2D(1, 1, TextureFormat.RGBA32, false, true); negro.SetPixel(0, 0, Color.clear); negro.Apply(); frenteFijo = mat.Fijo(d, negro); frenteAire = mat.Aire(d); MaterialInterior.Mojado(frenteFijo, new Vector4(1f, 1f, -1f, -1f)); MaterialInterior.Origen(frenteFijo, Vector3.zero, 0f); }
            Frente n = new Frente { F = f, Pos = pos, Rumbo = rumbo, Local = local, G = new GameObject("Frente " + id) }; n.G.transform.SetParent(raiz, false); n.G.transform.position = pos; n.G.transform.rotation = Ejes.Giro(rumbo); if (ms[0] != null) MaterialInterior.Poner(ms[0], "Letreros", n.G.transform, frenteFijo); if (ms[1] != null && frenteAire != null) MaterialInterior.Poner(ms[1], "Aire", n.G.transform, frenteAire);
            if (AgregarLuz != null) foreach (Pz.LuzA l in f.Luces) n.Luces.Add(AgregarLuz(n.G.transform.TransformPoint(new Vector3(-l.X, l.Y, l.Z)), Ejes.Hex(l.Color.ToString("x6"), Color.white), l.Alcance, l.Fuerza)); n.G.SetActive(false); frentes.Add(n);
        }
        void QuitarFrente(string id) { for (int i = frentes.Count - 1; i >= 0; i--) if (frentes[i].F.Id == id) { Botar(frentes[i]); frentes.RemoveAt(i); } }
        void Botar(Frente f) { if (QuitarLuz != null) foreach (int i in f.Luces) QuitarLuz(i); if (f.G != null) UnityEngine.Object.Destroy(f.G); tieneFijos = tieneFijos && (f.F.Id == "after" || f.F.Id == "plaza"); }
    }
}
