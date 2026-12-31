using System;
using System.Collections.Generic;
using Cande.Minijuegos;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cande.Vista
{
    /// <summary>Un monito 3D prestado por el sistema de monitos. Raiz, Poner y Quitar son obligatorios. Los huesos se buscan por nombre bajo Raiz ("cabeza", "manoD", "cadera"...).</summary>
    public sealed class ActorMini
    {
        public Transform Raiz; /// <summary>Posición local respecto de su padre y giro en grados (0 = mira hacia +Z).</summary>
        public Action<Vector3, float> Poner; public Action<Estado> Pose; public Action<int> Bailar; public Action<string> Gesto; public Action Quitar;
    }

    /// <summary>
    /// El teatro 3D de los minijuegos: un escenario muy por debajo del pueblo, con sus luces, su cámara y monitos de verdad, que se fotografía en cada cuadro a la textura que va dentro del marco.
    /// Las luces existen solo mientras se saca la foto: al pueblo no le llega nada. Cada juego tiene su Tablado.
    /// </summary>
    internal sealed class Escenario
    {
        public const int Capa = 28; public static readonly Vector3 Hondo = new Vector3(60f, -3600f, 0f);
        public readonly Transform Raiz; public readonly Camera Cam; public RenderTexture Foto { get; private set; }
        /// <summary>Quién presta los monitos: (ficha, padre, capa). null = muñecos de repuesto.</summary>
        public Func<string, Transform, int, ActorMini> Actores; public Func<string, Traje> Trajes;
        /// <summary>Cuánto se ladea la cámara: curadera.</summary>
        public float Vaiven;
        readonly Shader sh; readonly Material solido, vidrio; readonly List<Mesh> mallas = new List<Mesh>(); readonly List<Actor> actores = new List<Actor>(); readonly Light sol; readonly Light[] focos = new Light[3]; Tablado tablado; Vector3 camPos, camMira; float camGiro;
        readonly Vector4[] luzPos = new Vector4[4], luzColor = new Vector4[4]; Color cielo, suelo, colorSol; Vector3 dirSol; readonly MaterialPropertyBlock bloque = new MaterialPropertyBlock();
        static readonly int PTinte = Shader.PropertyToID("_Tinte"), PPrende = Shader.PropertyToID("_Prende"), GSol = Shader.PropertyToID("_MiniSol"), GSolColor = Shader.PropertyToID("_MiniSolColor"), GCielo = Shader.PropertyToID("_MiniCielo"), GSuelo = Shader.PropertyToID("_MiniSuelo"), GLuzPos = Shader.PropertyToID("_MiniLuzPos"), GLuzColor = Shader.PropertyToID("_MiniLuzColor");

        public Escenario(Transform padre)
        {
            GameObject g = new GameObject("Escenario de minijuegos"); g.transform.SetParent(padre, false); g.transform.position = Hondo; Raiz = g.transform; GameObject c = new GameObject("camara"); c.layer = Capa; c.transform.SetParent(Raiz, false); Cam = c.AddComponent<Camera>(); Cam.enabled = false; Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = new Color(0.10f, 0.05f, 0.12f); Cam.cullingMask = 1 << Capa; Cam.nearClipPlane = 0.05f; Cam.farClipPlane = 90f; Cam.allowHDR = false; Cam.depth = -80f;
            sh = Resources.Load<Shader>("Shaders/CandeMini"); if (sh == null || !sh.isSupported) { Debug.LogWarning("Minijuegos: el shader del escenario no corre aquí"); sh = Shader.Find("Universal Render Pipeline/Unlit"); } solido = new Material(sh) { name = "Escenario" }; vidrio = new Material(sh) { name = "Escenario transparente", renderQueue = 3000 }; vidrio.SetFloat("_De", (float)BlendMode.SrcAlpha); vidrio.SetFloat("_A", (float)BlendMode.OneMinusSrcAlpha); vidrio.SetFloat("_Escribe", 0f); vidrio.SetOverrideTag("RenderType", "Transparent");
            sol = Luz("sol", LightType.Directional); for (int i = 0; i < focos.Length; i++) focos[i] = Luz("foco" + i, LightType.Point);
        }
        Light Luz(string n, LightType t) { GameObject g = new GameObject(n); g.transform.SetParent(Raiz, false); Light l = g.AddComponent<Light>(); l.type = t; l.shadows = LightShadows.None; l.enabled = false; return l; }

        // ---------- lo que usan los tablados ----------
        public Tablado Montar(Tablado t, Obra o) { Desmontar(); Ambiente(new Tono(120, 104, 150), new Tono(92, 60, 78), new Tono(255, 226, 184), new Vector3(-0.35f, 0.8f, -0.5f)); tablado = t; t.Subir(this, o); return t; }
        public void Desmontar()
        {
            tablado = null; foreach (Actor a in actores) a.Quitar(); actores.Clear(); for (int i = Raiz.childCount - 1; i >= 0; i--) { Transform h = Raiz.GetChild(i); if (h == Cam.transform || h.GetComponent<Light>() != null) continue; h.gameObject.SetActive(false); UnityEngine.Object.Destroy(h.gameObject); } foreach (Mesh m in mallas) UnityEngine.Object.Destroy(m); mallas.Clear(); for (int i = 0; i < 4; i++) { luzPos[i] = Vector4.zero; luzColor[i] = Vector4.zero; } for (int i = 0; i < focos.Length; i++) focos[i].intensity = 0f; Vaiven = 0f; camGiro = 0f;
        }
        public Mesh Malla(Masa m, string n) { Mesh me = m.Cuajar(n); mallas.Add(me); return me; }
        public Transform Pieza(string n, Masa m, float x = 0f, float y = 0f, float z = 0f, bool transparente = false, Transform padre = null) { return Pieza(n, Malla(m, n), x, y, z, transparente, padre); }
        public Transform Pieza(string n, Mesh m, float x = 0f, float y = 0f, float z = 0f, bool transparente = false, Transform padre = null)
        {
            GameObject g = new GameObject(n); g.layer = Capa; g.transform.SetParent(padre != null ? padre : Raiz, false); g.transform.localPosition = new Vector3(x, y, z); g.AddComponent<MeshFilter>().sharedMesh = m; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = transparente ? vidrio : solido; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; return g.transform;
        }
        public Transform Grupo(string n, float x = 0f, float y = 0f, float z = 0f) { GameObject g = new GameObject(n); g.transform.SetParent(Raiz, false); g.transform.localPosition = new Vector3(x, y, z); return g.transform; }
        /// <summary>Cambia el color de una pieza sin tocar su malla. prende suma brillo propio.</summary>
        public void Tintar(Transform t, Color c, float prende = 0f) { bloque.Clear(); bloque.SetColor(PTinte, c); bloque.SetFloat(PPrende, prende); t.GetComponent<MeshRenderer>().SetPropertyBlock(bloque); }
        public Actor Monito(string id, float x, float y, float z, float giro, Estado pose = Estado.DePie)
        {
            ActorMini a = null; if (Actores != null) try { a = Actores(id, Raiz, Capa); } catch (Exception e) { Debug.LogException(e); } Actor r = new Actor(this, a != null && a.Raiz != null ? a : Repuesto.Hacer(this, Trajes != null ? Trajes(id) : Traje.Repuesto(id)), id); r.Pos = new Vector3(x, y, z); r.Giro = giro; r.Pose(pose); r.Colocar(); actores.Add(r); return r;
        }
        /// <summary>Luz de relleno de arriba y de abajo, y el sol (una luna tibia). Les llega a las piezas y a los monitos.</summary>
        public void Ambiente(Tono arriba, Tono abajo, Tono elSol, Vector3 desde) { cielo = C(arriba); suelo = C(abajo); colorSol = C(elSol); dirSol = desde.normalized; }
        /// <summary>Hasta 3 focos que también tiñen a los monitos; el cuarto solo a las piezas.</summary>
        public void Foco(int i, float x, float y, float z, Tono c, float rango, float fuerza = 1f)
        {
            Vector3 w = Raiz.position + new Vector3(x, y, z); luzPos[i] = new Vector4(w.x, w.y, w.z, 1f / rango); Color l = C(c).linear * fuerza; luzColor[i] = new Vector4(l.r, l.g, l.b, 0f); if (i >= focos.Length) return; focos[i].transform.position = w; focos[i].range = rango; focos[i].color = C(c); focos[i].intensity = fuerza * rango * rango * 0.16f;
        }
        public static Color C(Tono t) { return new Color(t.R / 255f, t.G / 255f, t.B / 255f, t.A / 255f); }

        public void Camara(float x, float y, float z, float mx, float my, float mz, float fov, float giro = 0f) { camPos = new Vector3(x, y, z); camMira = new Vector3(mx, my, mz); camGiro = giro; Cam.fieldOfView = fov; Cam.aspect = MiniJuego.Ancho / MiniJuego.Alto; Apuntar(0f); }
        void Apuntar(float rolar) { Cam.transform.localPosition = camPos; Cam.transform.localRotation = Quaternion.LookRotation(camMira - camPos, Vector3.up) * Quaternion.Euler(0f, 0f, camGiro + rolar); }
        /// <summary>Dónde cae en el lienzo (1200 x 660) un punto del escenario.</summary>
        public Vector2 Punto(Vector3 local) { Vector3 v = Cam.WorldToViewportPoint(Raiz.TransformPoint(local)); return new Vector2(v.x * MiniJuego.Ancho, (1f - v.y) * MiniJuego.Alto); }
        /// <summary>Al revés: el punto del escenario que se ve en (x, y) del lienzo, sobre el plano que pasa por a con normal n.</summary>
        public Vector3 Desde(float x, float y, Vector3 a, Vector3 n) { Ray r = Cam.ViewportPointToRay(new Vector3(x / MiniJuego.Ancho, 1f - y / MiniJuego.Alto, 0f)); Vector3 o = Raiz.InverseTransformPoint(r.origin); float d = Vector3.Dot(a - o, n) / Vector3.Dot(r.direction, n); return o + r.direction * d; }
        public Vector3 EnMesa(float x, float y, float alto) { return Desde(x, y, new Vector3(0f, alto, 0f), Vector3.up); }
        public Vector3 EnMuro(float x, float y, float z) { return Desde(x, y, new Vector3(0f, 0f, z), Vector3.forward); }

        // ---------- cada cuadro ----------
        public void Cuadro(float dt)
        {
            if (tablado == null) return; foreach (Actor a in actores) { a.Colocar(); a.Reposar(); } tablado.Pasar(dt); Obra o = tablado.Obra; float cu = Mate.Uno((o.Curadera - 60f) / 40f); Apuntar(tablado.Quieto ? 0f : cu * 2.2f * Mathf.Sin(o.Reloj * 0.9f) + Vaiven);
        }
        /// <summary>Saca la foto. Las luces del pueblo se guardan y se devuelven.</summary>
        public void Disparar(int calidad)
        {
            if (tablado == null) return; int w = calidad <= 0 ? 900 : calidad == 1 ? 1200 : 1600, h = w * 11 / 20; if (Foto == null || Foto.width != w || !Foto.IsCreated()) { if (Foto != null) { Foto.Release(); UnityEngine.Object.Destroy(Foto); } Foto = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "Minijuego", antiAliasing = calidad <= 0 ? 1 : 4, wrapMode = TextureWrapMode.Clamp }; Foto.Create(); }
            for (int i = 0; i < actores.Count; i++) actores[i].Capear();
            Color ci = cielo.linear, su = suelo.linear, so = colorSol.linear; Shader.SetGlobalVector(GSol, new Vector4(dirSol.x, dirSol.y, dirSol.z, 0f)); Shader.SetGlobalVector(GSolColor, new Vector4(so.r, so.g, so.b, 0f) * 0.85f); Shader.SetGlobalVector(GCielo, new Vector4(ci.r, ci.g, ci.b, 0f) * 1.3f); Shader.SetGlobalVector(GSuelo, new Vector4(su.r, su.g, su.b, 0f) * 1.3f); Shader.SetGlobalVectorArray(GLuzPos, luzPos); Shader.SetGlobalVectorArray(GLuzColor, luzColor);
            Light antes = RenderSettings.sun; AmbientMode modo = RenderSettings.ambientMode; Color amb = RenderSettings.ambientLight; bool niebla = RenderSettings.fog;
            try
            {
                sol.transform.rotation = Quaternion.LookRotation(-dirSol); sol.color = colorSol; sol.intensity = 0.95f; sol.enabled = true; foreach (Light f in focos) f.enabled = f.intensity > 0f; RenderSettings.sun = sol; RenderSettings.fog = false; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.Lerp(suelo, cielo, 0.6f) * 1.1f; Cam.targetTexture = Foto; Cam.Render();
            }
            finally { Cam.targetTexture = null; sol.enabled = false; foreach (Light f in focos) f.enabled = false; RenderSettings.sun = antes; RenderSettings.ambientMode = modo; RenderSettings.ambientLight = amb; RenderSettings.fog = niebla; }
        }
    }

    /// <summary>El decorado, la cámara y los personajes de un minijuego. Lee la lógica, nunca la cambia.</summary>
    internal abstract class Tablado
    {
        protected Escenario S; protected Obra O; protected float T { get { return O.Reloj; } } public Obra Obra { get { return O; } }
        /// <summary>true = la cámara no se mece con la curadera, porque hay textos que calzan con las cosas.</summary>
        public virtual bool Quieto { get { return false; } }
        internal void Subir(Escenario s, Obra o) { S = s; O = o; Armar(); }
        internal void Pasar(float dt) { Mover(dt); }
        protected abstract void Armar(); protected abstract void Mover(float dt);
        /// <summary>Le dice al dibujo de encima dónde quedó algo.</summary>
        protected void Avisar(string que, Vector3 local) { Vector2 p = S.Punto(local); O.Sitios[que] = new Sitio { X = p.x, Y = p.y }; }
        public static Tablado De(string tipo)
        {
            switch (tipo)
            {
                case "cornetes": return new TCornetes(); case "mods": return new TMods(); case "banquita": return new TBanquita(); case "beerpong": return new TBeerpong(); case "baile": return new TBaile(); case "scrum": return new TScrum();
                case "fondo_blanco": return new TFondo(); case "mano": return new TMano(); case "derecho": return new TDerecho(); case "timbre": return new TTimbre(); case "preguntas": return new TPreguntas(); default: return new TEmpanadas();
            }
        }
    }

    /// <summary>Un monito en el escenario. Encima de su animación de siempre se le pueden mandar las manos a un punto, doblar el cuerpo y girar la cabeza.</summary>
    internal sealed class Actor
    {
        readonly ActorMini a; readonly Escenario s; public readonly string Id; readonly Dictionary<string, Transform> h = new Dictionary<string, Transform>(); readonly Dictionary<Transform, KeyValuePair<Vector3, Quaternion>> reposo; Estado pose = (Estado)255; int hijos; bool vivo = true;
        public Vector3 Pos; public float Giro, Ladeo, Volteo;
        public Actor(Escenario s, ActorMini a, string id) { this.s = s; this.a = a; Id = id; foreach (Transform t in a.Raiz.GetComponentsInChildren<Transform>(true)) if (!h.ContainsKey(t.name)) h[t.name] = t; if (a.Poner == null) { reposo = new Dictionary<Transform, KeyValuePair<Vector3, Quaternion>>(); foreach (KeyValuePair<string, Transform> k in h) if (k.Value != a.Raiz) reposo[k.Value] = new KeyValuePair<Vector3, Quaternion>(k.Value.localPosition, k.Value.localRotation); } }
        public Transform Hueso(string n) { Transform t; return h.TryGetValue(n, out t) ? t : a.Raiz; }
        /// <summary>En metros del escenario.</summary>
        public Vector3 Lugar(string hueso, float sube = 0f) { return s.Raiz.InverseTransformPoint(Hueso(hueso).position) + Vector3.up * sube; }
        public void Pose(Estado e) { if (pose == e) return; pose = e; if (a.Pose != null) a.Pose(e); }
        public void Bailar(int cual) { pose = Estado.Bailando; if (a.Bailar != null) a.Bailar(cual); }
        public void Gesto(string g) { if (a.Gesto != null) a.Gesto(g); }
        public void Quitar() { if (!vivo) return; vivo = false; if (h.ContainsKey("cabeza")) h["cabeza"].localScale = Vector3.one; if (a.Raiz != null) a.Raiz.localScale = Vector3.one; if (a.Quitar != null) a.Quitar(); else if (a.Raiz != null) UnityEngine.Object.Destroy(a.Raiz.gameObject); }
        public void Colocar() { if (a.Poner != null) a.Poner(Pos, Giro); a.Raiz.localPosition = Pos; a.Raiz.localRotation = Quaternion.Euler(Volteo, Giro, 0f) * Quaternion.Euler(0f, 0f, Ladeo); }
        internal void Reposar() { if (reposo != null) foreach (KeyValuePair<Transform, KeyValuePair<Vector3, Quaternion>> k in reposo) { k.Key.localPosition = k.Value.Key; k.Key.localRotation = k.Value.Value; } }
        /// <summary>Lo que el cuerpo agregue después (algo en la mano) también tiene que verse.</summary>
        internal void Capear() { int n = a.Raiz.childCount; if (n == hijos) return; hijos = n; foreach (Transform t in a.Raiz.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Escenario.Capa; }

        /// <summary>Suma un giro a un hueso, en los ejes del cuerpo: x inclina hacia adelante, y gira a su derecha, z ladea.</summary>
        public void Doblar(string hueso, float x, float y = 0f, float z = 0f) { Transform t = Hueso(hueso); Quaternion b = a.Raiz.rotation; t.rotation = b * Quaternion.Euler(x, y, z) * Quaternion.Inverse(b) * t.rotation; }
        /// <summary>Esconde la cabeza propia cuando la cámara va adentro.</summary>
        public void SinCabeza() { Hueso("cabeza").localScale = Vector3.one * 0.001f; }
        public void Inflar(float e) { a.Raiz.localScale = Vector3.one * e; }
        /// <summary>Lleva una mano (-1 izquierda, 1 derecha) a un punto del escenario. Si no alcanza, el brazo se estira como fideo. codo: hacia dónde apunta el codo.</summary>
        public void Mano(int lado, Vector3 meta, float peso = 1f, Vector3 codo = default(Vector3))
        {
            if (peso <= 0.001f) return; string q = lado < 0 ? "I" : "D"; Transform ho = Hueso("hombro" + q), co = Hueso("codo" + q), ma = Hueso("mano" + q); if (ho == a.Raiz || co == a.Raiz || ma == a.Raiz) return; Vector3 m = Vector3.Lerp(ma.position, s.Raiz.TransformPoint(meta), peso), o = ho.position, d = m - o; float l1 = Vector3.Distance(o, co.position), l2 = Vector3.Distance(co.position, ma.position), l = Mathf.Max(0.02f, d.magnitude); if (l1 < 0.03f || l2 < 0.03f) return;        // el cuerpo todavía se está armando en otro hilo
            float e = Mathf.Max(1f, l / ((l1 + l2) * 0.985f)); l1 *= e; l2 *= e;
            Vector3 u = d / l, k = codo == default(Vector3) ? a.Raiz.rotation * new Vector3(lado * 0.6f, -1f, -0.35f) : codo; k = k - u * Vector3.Dot(k, u); k = k.sqrMagnitude < 1e-4f ? Vector3.Cross(u, Vector3.up).normalized : k.normalized; float x = Mathf.Clamp((l1 * l1 - l2 * l2 + l * l) / (2f * l), -l1, l1), y = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - x * x)); Vector3 pc = o + u * x + k * y;
            ho.rotation = Quaternion.FromToRotation(co.position - o, pc - o) * ho.rotation; co.position = pc; co.rotation = Quaternion.FromToRotation(ma.position - pc, m - pc) * co.rotation; ma.position = m;
        }
        /// <summary>Pasos en el lugar: mueve muslos y rodillas.</summary>
        public void Caminar(float fase, float fuerza) { for (int i = -1; i <= 1; i += 2) { string q = i < 0 ? "I" : "D"; float f = Mathf.Sin(fase) * i, g = Mathf.Max(0f, Mathf.Cos(fase) * i); Doblar("muslo" + q, -30f * f * fuerza - 14f * g * fuerza); Doblar("rodilla" + q, 46f * g * fuerza); } }
        /// <summary>Gira la cabeza hacia un punto del escenario.</summary>
        public void Mirar(Vector3 punto, float peso = 1f) { Transform c = Hueso("cabeza"); Vector3 d = Quaternion.Inverse(a.Raiz.rotation) * (s.Raiz.TransformPoint(punto) - c.position); float y = Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -80f, 80f), x = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -40f, 40f); Doblar("cabeza", x * 0.8f * peso, y * peso); }
    }

    /// <summary>Muñeco 3D simple, con los mismos nombres de huesos, por si falta el sistema de monitos o la ficha.</summary>
    internal static class Repuesto
    {
        public static ActorMini Hacer(Escenario s, Traje t)
        {
            Transform raiz = s.Grupo("Repuesto " + t.Id), ca = Hueso("cadera", raiz, 0f, 0.78f, 0f), pe = Hueso("pecho", ca, 0f, 0.28f, 0f), cb = Hueso("cabeza", pe, 0f, 0.34f, 0f); Tono b = t.Pelaje, o = t.Pelaje.Sombra(0.18f);
            s.Pieza("panza", new Masa().Con(o).Bola(0.27f, 0.30f, 0.24f).Con(t.Segundo).En(0f, 0.02f, 0.10f).Bola(0.19f, 0.23f, 0.16f), 0f, 0f, 0f, false, ca); s.Pieza("torso", new Masa().Con(b).Bola(0.24f, 0.27f, 0.21f), 0f, 0f, 0f, false, pe);
            s.Pieza("cara", new Masa().Con(b).En(0f, 0.20f, 0f).Bola(0.27f, 0.25f, 0.25f, 16).Con(t.Pelo).En(0f, 0.32f, -0.05f).Bola(0.26f, 0.17f, 0.24f).Con(t.Segundo).En(0f, 0.11f, 0.17f).Bola(0.12f, 0.09f, 0.09f).Con(Pal.Blanco).En(-0.09f, 0.22f, 0.20f).Bola(0.065f).En(0.09f, 0.22f, 0.20f).Bola(0.065f).Con(Pal.Tinta).En(-0.085f, 0.205f, 0.253f).Bola(0.024f).En(0.085f, 0.205f, 0.253f).Bola(0.024f).Con(o).En(-0.09f, 0.245f, 0.203f).Bola(0.069f, 0.05f, 0.066f).En(0.09f, 0.245f, 0.203f).Bola(0.069f, 0.05f, 0.066f).Con(Pal.Tinta).En(0f, 0.075f, 0.25f).Bola(0.04f, 0.012f, 0.012f), 0f, 0f, 0f, false, cb);
            for (int i = -1; i <= 1; i += 2)
            {
                string q = i < 0 ? "I" : "D"; Transform ho = Hueso("hombro" + q, pe, 0.23f * i, 0.12f, 0f), co = Hueso("codo" + q, ho, 0.05f * i, -0.27f, 0f), ma = Hueso("mano" + q, co, 0f, -0.26f, 0.04f), mu = Hueso("muslo" + q, ca, 0.12f * i, -0.14f, 0f), ro = Hueso("rodilla" + q, mu, 0f, -0.30f, 0f), pi = Hueso("pie" + q, ro, 0f, -0.28f, 0f);
                s.Pieza("brazo", new Masa().Con(o).Tubo(Vector3.zero, new Vector3(0.05f * i, -0.27f, 0f), 0.075f, 0.065f), 0f, 0f, 0f, false, ho); s.Pieza("antebrazo", new Masa().Con(o).Tubo(Vector3.zero, new Vector3(0f, -0.26f, 0.04f), 0.065f, 0.055f), 0f, 0f, 0f, false, co); s.Pieza("mano_", new Masa().Con(t.Segundo).Bola(0.08f), 0f, 0f, 0f, false, ma); s.Pieza("pierna", new Masa().Con(o).Tubo(Vector3.zero, new Vector3(0f, -0.30f, 0f), 0.10f, 0.085f), 0f, 0f, 0f, false, mu); s.Pieza("canilla", new Masa().Con(o).Tubo(Vector3.zero, new Vector3(0f, -0.26f, 0f), 0.085f, 0.07f), 0f, 0f, 0f, false, ro); s.Pieza("zapato", new Masa().Con(t.Segundo.Sombra(0.2f)).En(0f, -0.01f, 0.05f).Bola(0.09f, 0.055f, 0.14f), 0f, 0f, 0f, false, pi);
            }
            return new ActorMini { Raiz = raiz };
        }
        static Transform Hueso(string n, Transform padre, float x, float y, float z) { Transform t = new GameObject(n).transform; t.SetParent(padre, false); t.localPosition = new Vector3(x, y, z); return t; }
    }
}
