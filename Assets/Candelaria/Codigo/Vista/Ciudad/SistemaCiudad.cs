using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using Pz = Cande.Ciudad; // piezas puras del pueblo; con alias para no chocar con nombres iguales de otros modulos
using Debug = UnityEngine.Debug;

namespace Cande.Vista
{
    /// <summary>
    /// El pueblo en 3D. Lee Resources/Datos/mapa.json, arma todo en otro hilo y sube las mallas de a poco. Después solo prende y apaga celdas por distancia,
    /// mueve las rejas y maneja la luz: Noche, cortes por zona, semáforos y neones. No usa luces de verdad: los pozos de luz van en un mapa que lee el shader.
    /// </summary>
    public sealed class SistemaCiudad : Sistema
    {
        public static SistemaCiudad Yo { get; private set; }
        /// <summary>El pueblo ya está completo en pantalla.</summary>
        public bool Lista { get { return fase == 2; } }
        /// <summary>0..1, para una barra de carga.</summary>
        public float Avance { get { return fase == 2 ? 1f : fase == 1 ? 0.5f + 0.5f * subidas / Mathf.Max(1, total) : obra != null ? 0.5f * obra.Avance : 0f; } }
        /// <summary>0 = día, 1 = noche: prende ventanas, letreros y pozos de luz. Si nadie la escribe sigue a SistemaAtmosfera (global _CandeNoche) y, si no está, al reloj de la run.</summary>
        public float Noche { get { return noche; } set { noche = Mathf.Clamp01(value); manual = true; } }
        /// <summary>Vuelve a seguir la hora sola.</summary>
        public void NocheAutomatica() { manual = false; }
        /// <summary>Focos, letreros y puertas que alumbran: por si otro sistema quiere halos o luces de verdad.</summary>
        public IList<Pz.FocoC> Focos { get { return obra != null && fase > 0 ? (IList<Pz.FocoC>)obra.Focos : new Pz.FocoC[0]; } }
        public Material Material { get { return mat != null ? mat.Pueblo : null; } }
        public const int Zonas = Pz.Constructor.Zonas;

        /// <summary>El mapa de choques con los mismos autos y muebles de vereda que se dibujan. Arranque.CargarMundo debería devolver esto (o envolverlo): con MapaPueblo.Leer a secas los autos de las avenidas se ven pero se atraviesan.</summary>
        public static MapaPueblo CargarMundo() { TextAsset t = Resources.Load<TextAsset>(Archivo); if (t == null) { Debug.LogError("Falta Resources/" + Archivo + ".json"); return null; } return LeerMundo(t.text); }
        /// <summary>Lo mismo desde el texto ya leído: no usa nada de Unity, se puede llamar en otro hilo.</summary>
        public static MapaPueblo LeerMundo(string json) { MapaDatos d = MapaDatos.Leer(json); Pz.Relleno.Completar(d); return new MapaPueblo(d); }
        const string Archivo = "Datos/mapa";

        // ---------- luz ----------
        /// <summary>Corta o devuelve la luz de una zona (0..15, el pueblo partido en 4x4 desde el suroeste).</summary>
        public void CortarLuz(int zona, bool cortada) { if (zona < 0 || zona >= Zonas || cortadas[zona] == cortada) return; cortadas[zona] = cortada; tZona[zona] = 0f; repintar = true; }
        /// <summary>Corta la luz de las zonas que toca un círculo.</summary>
        public void CortarLuz(Vector3 centro, float radio, bool cortada) { for (int i = 0; i < 8; i++) { V2 d = Mate.Dir(i * Mate.PI * 0.25f) * radio; CortarLuz(Zona(centro + new Vector3(d.X, 0, d.Z)), cortada); } CortarLuz(Zona(centro), cortada); }
        public void CortarTodo(bool cortada) { if (general == !cortada) return; general = !cortada; tGeneral = 0f; }
        public int Zona(Vector3 p) { return obra != null ? obra.ZonaLuz(new V2(p.x, p.z)) : 0; }
        public bool HayLuz(Vector3 p) { return general && !cortadas[Zona(p)]; }
        /// <summary>Luz de calle (lineal) que llega a un punto del suelo, para materiales que no leen CandeLuz.hlsl.</summary>
        public static Color LuzEn(Vector3 p) { SistemaCiudad s = Yo; if (s == null || s.fase == 0 || s.obra.Luz == null) return Color.black; float r, g, b; s.obra.Luz.En(new V2(p.x, p.z), out r, out g, out b); float k = p.y < -10f ? 0f : s.fuerzaCalle * Mathf.Clamp01((9f - p.y) / 6.5f); return new Color(r * k, g * k, b * k, 1f); }

        static readonly int GMapa = Shader.PropertyToID("_CandeLuzMapa"), GRect = Shader.PropertyToID("_CandeLuzRect"), GCiudad = Shader.PropertyToID("_CandeCiudad"), GZona = Shader.PropertyToID("_CandeZona"), GNoche = Shader.PropertyToID("_CandeNoche");
        float noche = 1f, fuerzaCalle, tiempo, tGeneral = 9f; bool manual, atmosfera, general = true, repintar; readonly bool[] cortadas = new bool[Zonas]; readonly float[] tZona = new float[Zonas], potencia = new float[32]; readonly Vector4[] paquete = new Vector4[8]; Texture2D texLuz; Task pintando; int zonaNeon, zonaCruz;

        // ---------- mallas ----------
        sealed class CeldaV { public V2 Centro; public readonly MeshRenderer[] R = new MeshRenderer[Pz.CeldaC.Niveles]; }
        struct Pendiente { public Pz.Malla M; public int Celda, Nivel; public float D; }
        sealed class RejaV { public Transform Raiz, Izq, Der; public float Giro, Vel, Meta, Sacude; }
        sealed class PuenteV { public int Indice; public GameObject Vallas; }
        MaterialCiudad mat; Transform raiz; Pz.Constructor obra; Task armando; byte[][] capas; volatile string falla; int fase, subidas, total, ronda; Stopwatch reloj = new Stopwatch();
        readonly List<Pendiente> cola = new List<Pendiente>(); CeldaV[] celdas = new CeldaV[0]; RejaV[] rejas = new RejaV[0]; readonly List<PuenteV> puentes = new List<PuenteV>(); float tPuentes; bool conRampas; IMundo mundoRampas;
        // metros a los que se ve cada nivel según Opciones.Calidad
        static readonly float[] DCuerpo = { 170f, 300f, 560f, 1600f }, DDetalle = { 42f, 62f, 88f, 130f }, DArbol = { 45f, 65f, 95f, 150f }, DSuelo = { 420f, 700f, 1600f, 1600f };

        protected override void Crear()
        {
            Yo = this; raiz = new GameObject("Ciudad").transform; raiz.SetParent(J.transform, false); mat = new MaterialCiudad(); for (int i = 0; i < potencia.Length; i++) potencia[i] = 1f; for (int i = 0; i < Zonas; i++) tZona[i] = 9f; Globales(0f);
            TextAsset t = Resources.Load<TextAsset>(Archivo); string json = t != null ? t.text : null; if (json == null) Debug.LogWarning("Falta Resources/" + Archivo + ".json: se arma un pueblo mínimo");
            Armar(() => json != null ? Pz.Plano.Leer(json) : Pz.Plano.DeMundo(new MundoPlano())); if (J.Camara != null && J.Camara.farClipPlane < 2400f) J.Camara.farClipPlane = 2400f;
        }
        void Armar(Func<Pz.Plano> leer)
        {
            Action a = () => { try { byte[][] c = new byte[Pz.Capas.Total][]; Task dibujo = Task.Run(() => { for (int i = 0; i < c.Length; i++) c[i] = Pz.Texturas.Capa(i); }); Pz.Constructor k = new Pz.Constructor(leer()); obra = k; k.Todo(); dibujo.Wait(); capas = c; } catch (Exception e) { falla = e.ToString(); } };
            armando = Task.Run(a);
        }

        public override void PartidaNueva(IPartida p)
        {
            foreach (RejaV r in rejas) if (r != null) { r.Meta = r.Giro = r.Vel = 0f; Girar(r); } for (int i = 0; i < Zonas; i++) CortarLuz(i, false); mundoRampas = p.Mundo; if (fase == 2) Rampas();
        }
        public override void PartidaCerrada() { corteRun = false; CortarTodo(false); foreach (PuenteV u in puentes) if (u.Vallas != null) u.Vallas.SetActive(false); }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Reja) MoverReja(e.A, (int)e.N); else if (e.Tipo == TipoEvento.Sonido && e.Txt == "reja_falla") { RejaV r = Cercana(e.Pos.U()); if (r != null) r.Sacude = 0.5f; }
        }
        RejaV Cercana(Vector3 p) { RejaV m = null; float d = 100f; foreach (RejaV r in rejas) if (r != null && (r.Raiz.position - p).sqrMagnitude < d) { d = (r.Raiz.position - p).sqrMagnitude; m = r; } return m; }
        /// <summary>0 cerrada, 1 forcejeando, 2 abierta.</summary>
        public void MoverReja(int casa, int estado) { if (casa < 0 || casa >= rejas.Length || rejas[casa] == null) return; RejaV r = rejas[casa]; r.Meta = estado == 2 ? 104f : 0f; if (estado == 1) r.Sacude = Mathf.Max(r.Sacude, 0.25f); }

        public override void Cuadro(float dt)
        {
            tiempo += dt; Hora(); Globales(dt); if (fase < 2) { Subir(); return; }
            Distancias(); if (J.Partida == null) return; EstadoRun run = J.Partida.Run; if (run != null) { bool corte = (run.Mods & Modificador.CorteDeLuz) != 0 && run.Fase != Fase.Lobby; if (corte != corteRun) { corteRun = corte; CortarTodo(corte); } byte[] b = run.Rejas; for (int i = 0; b != null && i < b.Length && i < rejas.Length; i++) if (rejas[i] != null) { rejas[i].Meta = b[i] == 2 ? 104f : 0f; if (b[i] == 1) rejas[i].Sacude = Mathf.Max(rejas[i].Sacude, 0.12f); } Cortes(dt); }
            for (int i = 0; i < rejas.Length; i++) Animar(rejas[i], dt);
        }

        // ---------- subida por partes ----------
        void Subir()
        {
            if (fase == 0)
            {
                if (armando == null || !armando.IsCompleted) return; armando = null; if (falla != null) { Debug.LogError("No se pudo armar el pueblo: " + falla); string f = falla; falla = null; if (!conPlano) { conPlano = true; Armar(() => Pz.Plano.DeMundo(new MundoPlano())); } else fase = 2; return; }
                mat.Texturas(capas, J.Opciones.Calidad); capas = null; celdas = new CeldaV[obra.Celdas.Count]; V2 ini = new V2(12, -50); foreach (Pz.ObraP o in obra.Pl.Obras) if (o.Id == "candelaria") ini = o.Entrada; zonaNeon = obra.ZonaLuz(ini); foreach (Pz.ObraP o in obra.Pl.Obras) if (o.Id == "farmacia") zonaCruz = obra.ZonaLuz(o.Pos);
                for (int i = 0; i < celdas.Length; i++) { Pz.CeldaC c = obra.Celdas[i]; celdas[i] = new CeldaV { Centro = c.Min + new V2(Pz.Constructor.LadoCelda * 0.5f, Pz.Constructor.LadoCelda * 0.5f) }; for (int n = 0; n < Pz.CeldaC.Niveles; n++) if (c.M[n].NI > 0) cola.Add(new Pendiente { M = c.M[n], Celda = i, Nivel = n, D = V2.Dist(celdas[i].Centro, ini) + (n == (int)Pz.Nivel.Suelo ? -200f : n == (int)Pz.Nivel.Lejos ? 60f : 0f) }); }
                cola.Sort((a, b) => b.D.CompareTo(a.D)); total = cola.Count; subidas = 0; TexturaLuz(); PonerRejas(); PonerPuentes(); if (obra.Fondo.NI > 0) mat.Poner(mat.Subir(obra.Fondo, "Horizonte"), "Horizonte", raiz, mat.Horizonte, ShadowCastingMode.Off).receiveShadows = false; fase = 1; return;
            }
            reloj.Restart(); float ms = J.Partida != null ? 9f : 5f; // con partida andando urge más que cuidar los cuadros del menú
            while (cola.Count > 0 && reloj.Elapsed.TotalMilliseconds < ms)
            {
                Pendiente p = cola[cola.Count - 1]; cola.RemoveAt(cola.Count - 1); subidas++; Pz.Nivel n = (Pz.Nivel)p.Nivel; ShadowCastingMode s = n == Pz.Nivel.Cuerpo || n == Pz.Nivel.Arbol || n == Pz.Nivel.Detalle ? ShadowCastingMode.On : ShadowCastingMode.Off;
                celdas[p.Celda].R[p.Nivel] = mat.Poner(mat.Subir(p.M, "Celda"), n.ToString() + " " + p.Celda, raiz, mat.Pueblo, s); Prender(celdas[p.Celda], Camara());
            }
            if (cola.Count > 0) return; cola.TrimExcess(); fase = 2; if (mundoRampas != null) Rampas();
        }
        bool conPlano, corteRun;
        V2 Camara() { if (J.Camara == null) return new V2(0, 0); Vector3 p = J.Camara.transform.position; return new V2(p.x, p.z); }
        bool sotano;
        /// <summary>La disco por dentro y los interiores están a 50 m o más bajo la calle: desde ahí no se ve el pueblo, así que se apaga entero.</summary>
        void Distancias()
        {
            bool abajo = J.Camara != null && J.Camara.transform.position.y < -20f; if (abajo != sotano) { sotano = abajo; raiz.gameObject.SetActive(!abajo); if (!abajo) { V2 o = Camara(); foreach (CeldaV k in celdas) Prender(k, o); } }
            if (abajo) return; V2 c = Camara(); int n = celdas.Length, paso = Mathf.Max(1, n / 12); for (int k = 0; k < paso; k++) { ronda = (ronda + 1) % Mathf.Max(1, n); if (n > 0) Prender(celdas[ronda], c); }
        }
        void Prender(CeldaV c, V2 ojo)
        {
            int q = Mathf.Clamp(J.Opciones.Calidad, 0, 3); const float m = Pz.Constructor.LadoCelda * 0.5f; float dx = Mathf.Max(0f, Mathf.Abs(c.Centro.X - ojo.X) - m), dz = Mathf.Max(0f, Mathf.Abs(c.Centro.Z - ojo.Z) - m), d = Mathf.Sqrt(dx * dx + dz * dz);
            Ver(c.R[0], d < DSuelo[q]); Ver(c.R[1], d < DCuerpo[q]); Ver(c.R[2], d < DDetalle[q]); bool cerca = d < DArbol[q]; Ver(c.R[3], cerca); Ver(c.R[4], !cerca && d < DSuelo[q]);
            MeshRenderer det = c.R[2]; if (det != null) { ShadowCastingMode s = q >= 1 && d < 26f ? ShadowCastingMode.On : ShadowCastingMode.Off; if (det.shadowCastingMode != s) det.shadowCastingMode = s; }
        }
        static void Ver(MeshRenderer r, bool si) { if (r != null && r.enabled != si) r.enabled = si; }

        // ---------- rejas, puentes y rampas ----------
        void PonerRejas()
        {
            int n = 0; foreach (Pz.RejaC r in obra.Rejas) n = Mathf.Max(n, r.Casa + 1); rejas = new RejaV[n];
            foreach (Pz.RejaC r in obra.Rejas) { if (r.Casa < 0) continue; RejaV v = new RejaV { Raiz = new GameObject("Reja " + r.Casa).transform }; v.Raiz.SetParent(raiz, false); v.Raiz.SetPositionAndRotation(r.Pos.U(), Ejes.Giro(r.Rumbo)); v.Der = Hoja(v.Raiz, r.Der, r.Hoja); v.Izq = Hoja(v.Raiz, r.Izq, -r.Hoja); rejas[r.Casa] = v; }
        }
        Transform Hoja(Transform padre, Pz.Malla m, float x) { Mesh k = mat.Subir(m, "Hoja"); if (k == null) return null; Transform t = mat.Poner(k, "Hoja", padre, mat.Pueblo, ShadowCastingMode.On).transform; t.localPosition = new Vector3(x, 0f, 0f); return t; }
        static void Animar(RejaV r, float dt)
        {
            if (r == null || Mathf.Abs(r.Meta - r.Giro) < 0.05f && Mathf.Abs(r.Vel) < 0.05f && r.Sacude <= 0f) return; float k = r.Meta > r.Giro ? 26f : 40f; r.Vel += ((r.Meta - r.Giro) * k - r.Vel * 5.2f) * dt; r.Giro += r.Vel * dt; if (r.Giro < 0f) { r.Giro = 0f; r.Vel *= -0.3f; } if (r.Giro > 112f) { r.Giro = 112f; r.Vel *= -0.35f; } r.Sacude = Mathf.Max(0f, r.Sacude - dt); Girar(r); // rebota al topar
        }
        static void Girar(RejaV r) { float s = r.Sacude > 0f ? Mathf.Sin(r.Sacude * 70f) * 2.2f * Mathf.Min(1f, r.Sacude * 4f) : 0f; if (r.Izq != null) r.Izq.localRotation = Quaternion.Euler(0f, r.Giro + s, 0f); if (r.Der != null) r.Der.localRotation = Quaternion.Euler(0f, -r.Giro + s, 0f); }
        void PonerPuentes()
        {
            for (int i = 0; i < obra.Pl.Puentes.Count; i++)
            {
                Pz.PuenteP p = obra.Pl.Puentes[i]; if (!p.SeCorta) continue; Pz.Malla m = new Pz.Taller(obra).Vallas(p); Mesh k = mat.Subir(m, "Vallas"); if (k == null) continue; MeshRenderer r = mat.Poner(k, "Vallas " + p.Id, raiz, mat.Pueblo, ShadowCastingMode.On); r.transform.SetPositionAndRotation(p.Pos.U(), Ejes.Giro(p.Rot)); r.gameObject.SetActive(false); puentes.Add(new PuenteV { Indice = i, Vallas = r.gameObject });
            }
        }
        /// <summary>Los puentes vienen en el orden de MapaDatos: el mismo índice de IMundo.PuenteCortado.</summary>
        void Cortes(float dt) { tPuentes -= dt; if (tPuentes > 0f) return; tPuentes = 1.5f; IMundo m = J.Partida.Mundo; for (int i = 0; i < puentes.Count; i++) { bool si = m != null && m.PuenteCortado(puentes[i].Indice); if (puentes[i].Vallas.activeSelf != si) puentes[i].Vallas.SetActive(si); } }
        /// <summary>Las rampas para salir del canal las pone el cargador del mapa: se encuentran midiendo el suelo del mundo.</summary>
        void Rampas()
        {
            if (conRampas || mundoRampas == null || obra == null) return; conRampas = true; int na = obra.Pl.Autos.Count; if (na > 0 && !(mundoRampas is MundoPlano) && mundoRampas.Libre(obra.Pl.Autos[na - 1].Pos.Con(0f), 0.3f, 1f)) Debug.LogWarning("Los autos de las avenidas no chocan: Arranque.CargarMundo tiene que usar SistemaCiudad.CargarMundo()");
            Pz.Malla m = new Pz.Taller(obra).RampasCanal(mundoRampas); Mesh k = mat.Subir(m, "Rampas"); if (k != null) mat.Poner(k, "Rampas", raiz, mat.Pueblo, ShadowCastingMode.Off);
        }

        // ---------- noche ----------
        void Hora()
        {
            if (manual) return; float g = Shader.GetGlobalFloat(GNoche); if (g > 0.001f) atmosfera = true; if (atmosfera) { noche = Mathf.Clamp01(g); return; }
            float h = J.Partida != null && J.Partida.Run != null && J.Partida.Run.Hora > 0.1f ? J.Partida.Run.Hora : Reglas.HoraInicio; noche = h > 12f ? Mathf.InverseLerp(19.2f, 20.6f, h) : 1f - Mathf.InverseLerp(6.1f, 7.1f, h);
        }
        /// <summary>Luz que se va o vuelve: tirita un poco antes de quedarse.</summary>
        static float Cambio(bool hay, float t) { if (t >= 1.1f) return hay ? 1f : 0f; float s = Mathf.PerlinNoise(t * 17f, 0.37f); return hay ? (s > 0.62f - t * 0.6f ? 0.4f + 0.6f * t : 0.05f) : (s > 0.25f + t * 0.6f ? 0.85f : 0f); }
        void Globales(float dt)
        {
            tGeneral += dt; float gen = Cambio(general, tGeneral); for (int i = 0; i < Zonas; i++) { tZona[i] += dt; potencia[i] = gen * Cambio(!cortadas[i], tZona[i]); }
            float zumba = Mathf.PerlinNoise(tiempo * 9f, 4.2f); potencia[Pz.Taller.CanalNeon] = potencia[zonaNeon] * (zumba < 0.17f ? 0.35f : 1f); float c = Mathf.Repeat(tiempo, 24f), d = Mathf.Repeat(tiempo + 12f, 24f);
            potencia[Pz.Taller.CanalVerdeA] = c < 9.5f ? gen : 0.04f; potencia[Pz.Taller.CanalAmarilloA] = c >= 9.5f && c < 11.6f ? gen : 0.04f; potencia[Pz.Taller.CanalRojoA] = c >= 11.6f ? gen : 0.04f; potencia[Pz.Taller.CanalVerdeB] = d < 9.5f ? gen : 0.04f; potencia[Pz.Taller.CanalAmarilloB] = d >= 9.5f && d < 11.6f ? gen : 0.04f; potencia[Pz.Taller.CanalRojoB] = d >= 11.6f ? gen : 0.04f;
            potencia[Pz.Taller.CanalCruz] = potencia[zonaCruz] * (Mathf.Repeat(tiempo, 2.4f) < 1.7f ? 1f : 0.25f); potencia[Pz.Taller.CanalFuego] = 0.75f + 0.35f * Mathf.PerlinNoise(tiempo * 6f, 1.7f); potencia[Pz.Taller.CanalTitila] = Mathf.Repeat(tiempo, 1.2f) < 0.6f ? 1f : 0.12f;
            for (int i = 0; i < 8; i++) paquete[i] = new Vector4(potencia[i * 4], potencia[i * 4 + 1], potencia[i * 4 + 2], potencia[i * 4 + 3]); Shader.SetGlobalVectorArray(GZona, paquete);
            fuerzaCalle = Mathf.SmoothStep(0f, 1f, noche) * gen; Shader.SetGlobalVector(GCiudad, new Vector4(noche, fuerzaCalle, tiempo, 0f)); if (repintar && fase > 0) Repintar();
        }
        void TexturaLuz()
        {
            Pz.MapaLuz l = obra.Luz; texLuz = new Texture2D(l.Ancho, l.Alto, TextureFormat.RGBA32, false, true) { name = "Luz de calle", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; texLuz.SetPixelData(l.Rgba, 0); texLuz.Apply(false, false); Shader.SetGlobalTexture(GMapa, texLuz); Shader.SetGlobalVector(GRect, new Vector4(l.Min.X, l.Min.Z, 1f / (l.Ancho * l.Paso), 1f / (l.Alto * l.Paso)));
        }
        /// <summary>Cambió una zona: se vuelve a pintar el mapa de luz en otro hilo y se sube cuando termina.</summary>
        void Repintar()
        {
            if (pintando != null) { if (!pintando.IsCompleted) return; if (pintando.IsFaulted) Debug.LogException(pintando.Exception); pintando = null; repintar = false; texLuz.SetPixelData(obra.Luz.Rgba, 0); texLuz.Apply(false, false); return; }
            bool[] hay = new bool[32]; for (int i = 0; i < hay.Length; i++) hay[i] = i >= Zonas || !cortadas[i]; Pz.MapaLuz l = obra.Luz; pintando = Task.Run(() => l.Pintar(hay));
        }
    }
}
