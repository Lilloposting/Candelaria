using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cande.Vista
{
    /// <summary>Un monito 3D suelto, fuera de la partida. Lo presta el sistema de monitos (SistemaMonitos.CrearMuestra). Raiz y Quitar son obligatorios.</summary>
    public sealed class Modelo3D
    {
        public Transform Raiz; /// <summary>Punto del mundo justo encima de su cabeza.</summary>
        public Func<Vector3> Cabeza;
        /// <summary>Posición y giro en grados (0 = mira hacia +Z).</summary>
        public Action<Vector3, float> Poner; public Action<Estado> Pose; public Action<int> Bailar; public Action<string> Gesto; public Action Quitar;
        internal void Mover(Vector3 p, float giro) { if (Poner != null) Poner(p, giro); else if (Raiz != null) Raiz.SetPositionAndRotation(p, Quaternion.Euler(0f, giro, 0f)); }
        internal Vector3 Punta { get { return Cabeza != null ? Cabeza() : Raiz.position + Vector3.up * 1.95f; } }
        /// <summary>El cuerpo se arma en otro hilo: recién se ve cuando su malla está puesta.</summary>
        internal bool Listo { get { if (Raiz == null) return false; foreach (SkinnedMeshRenderer s in Raiz.GetComponentsInChildren<SkinnedMeshRenderer>()) if (s.enabled && s.sharedMesh != null) return true; return false; } }
    }

    /// <summary>
    /// El estudio de fotos: pone el modelo 3D de cada amigo muy por debajo del pueblo, con sus propias luces, y le saca un retrato a una textura. Así la cara
    /// de la interfaz es la misma del monito que anda en la calle. Una foto por personaje y por sesión, de a dos a la vez; mientras tanto se ve el dibujo de Retrato.
    /// Aparte hay un retrato vivo (uno solo) para el lobby.
    /// </summary>
    internal sealed class Fotos
    {
        const int Lado = 256, LadoVivo = 512, NumeroVivo = 1000, Juntos = 2, Espera = 4; const float Hondo = -3000f;
        sealed class Toma { public string Id; public Tinta Fondo; public RenderTexture T; public bool Lista, Mala; public int Veces; }
        sealed class Posando { public Toma T; public Modelo3D M; public int Cuadros; public float Edad; }
        readonly SistemaUI u; readonly List<Toma> tomas = new List<Toma>(); readonly Dictionary<string, int> cual = new Dictionary<string, int>(); readonly Posando[] pose = new Posando[Juntos]; int sigue; bool fallo;
        GameObject estudio; Camera cam; Light sol, relleno; Texture2D lupa;
        Modelo3D vivo; FichaJugable vivoDe, vivoPide; RenderTexture vivoT; int vivoVisto = -999, vivoCuadros; float vivoQuieto, vivoEdad; bool vivoListo;

        public Fotos(SistemaUI ui) { u = ui; Lienzo.OlvidarFotos(); Lienzo.TexturaDe = Textura; Retrato.FotoDe = Numero; Retrato.VivoDe = Vivo; }
        bool Hay { get { return u.ModeloDe != null && !fallo; } }
        Texture Textura(int n) { return n == NumeroVivo ? vivoT : n >= 0 && n < tomas.Count ? tomas[n].T : null; }
        /// <summary>Se llama mientras se dibuja: solo anota el pedido.</summary>
        int Numero(FichaJugable f)
        {
            if (!Hay || f == null || f.Id == "") return -2; int i; if (!cual.TryGetValue(f.Id, out i)) { i = tomas.Count; cual[f.Id] = i; tomas.Add(new Toma { Id = f.Id, Fondo = Retrato.Fondo(f) }); } Toma t = tomas[i]; return t.Lista ? i : t.Mala ? -2 : -1;
        }
        int Vivo(FichaJugable f) { if (!Hay || f == null) return -1; if (f != vivoPide) { vivoPide = f; vivoQuieto = 0f; } vivoVisto = Time.frameCount; return vivoListo && vivoDe == f ? NumeroVivo : -1; }
        /// <summary>Deja pedidas las de todos los amigos, para que el lobby se abra con las caras listas.</summary>
        public void Precargar() { if (Hay && u.Juego.Fichas != null) foreach (FichaJugable f in u.Juego.Fichas.Jugables) Numero(f); }

        public void Cuadro(float dt)
        {
            if (!Hay) { if (fallo) Desarmar(); return; } if (estudio == null) { bool algo = vivoPide != null; for (int i = 0; i < tomas.Count && !algo; i++) algo = !tomas[i].Mala; if (!algo) return; Armar(); }
            for (int i = 0; i < tomas.Count; i++) if (tomas[i].Lista && !tomas[i].T.IsCreated()) tomas[i].Lista = false;        // la gráfica botó la textura (cambio de pantalla completa, suspensión)
            for (int i = 0; i < Juntos; i++)
            {
                Posando p = pose[i]; if (p == null) { Toma t = Siguiente(); if (t == null) continue; Modelo3D m = u.ModeloDe(t.Id, SistemaUI.CapaFotos); if (m == null) { t.Mala = true; Lienzo.LlegoFoto(); continue; } m.Mover(new Vector3(8f + i * 8f, Hondo, 0f), 0f); pose[i] = new Posando { T = t, M = m }; continue; }
                p.Edad += dt; if (p.M.Listo) p.Cuadros++; if (p.Cuadros < Espera && p.Edad < 20f) continue; if (p.Cuadros >= Espera) { if (p.T.T == null) p.T.T = Nueva(Lado, p.T.Id); Disparar(p.M, p.T.T, p.T.Fondo, 0.98f, 0.40f, 0.30f); p.T.Lista = Salio(p.T.T); }
                if (!p.T.Lista && ++p.T.Veces >= 3) { p.T.Mala = true; if (!AlgunaSalio()) { fallo = true; Debug.LogWarning("Las fotos 3D de los amigos salen vacías: la interfaz usa las caras dibujadas"); } } Quitar(p.M); pose[i] = null; if (p.T.Lista || p.T.Mala) Lienzo.LlegoFoto();
            }
            CuadroVivo(dt);
        }
        Toma Siguiente() { for (int k = 0; k < tomas.Count; k++) { sigue = (sigue + 1) % tomas.Count; Toma t = tomas[sigue]; if (t.Lista || t.Mala) continue; bool ya = false; foreach (Posando p in pose) if (p != null && p.T == t) ya = true; if (!ya) return t; } return null; }
        bool AlgunaSalio() { foreach (Toma t in tomas) if (t.Lista) return true; return false; }
        void CuadroVivo(float dt)
        {
            bool piden = Time.frameCount - vivoVisto < 12 && vivoPide != null; vivoQuieto += dt; if (!piden) { if (vivo != null && Time.frameCount - vivoVisto > 40) SoltarVivo(); return; }
            if (vivoDe != vivoPide) { if (vivoQuieto < 0.12f) return; SoltarVivo(); vivoDe = vivoPide; vivo = u.ModeloDe(vivoDe.Id, SistemaUI.CapaFotos); vivoEdad = 0f; vivoCuadros = 0; } if (vivo == null) return; vivoEdad += dt; vivo.Mover(new Vector3(-8f, Hondo, 0f), Mathf.Sin(vivoEdad * 0.55f) * 24f);
            if (!vivo.Listo) return; if (++vivoCuadros < Espera) return; if (vivoCuadros == Espera && vivo.Gesto != null) vivo.Gesto("saludar"); if (vivoListo && (Time.frameCount & 1) == 1) return; if (vivoT == null || !vivoT.IsCreated()) vivoT = Nueva(LadoVivo, "vivo"); Disparar(vivo, vivoT, Retrato.Fondo(vivoDe), 1.72f, 0.40f, 0f); vivoListo = true;
        }
        void SoltarVivo() { if (vivo != null) Quitar(vivo); vivo = null; vivoDe = null; vivoListo = false; }
        void Desarmar() { for (int i = 0; i < Juntos; i++) if (pose[i] != null) { Quitar(pose[i].M); pose[i] = null; } SoltarVivo(); }
        static void Quitar(Modelo3D m) { if (m.Quitar != null) m.Quitar(); else if (m.Raiz != null) UnityEngine.Object.Destroy(m.Raiz.gameObject); }

        // ---------- la cámara ----------
        void Armar()
        {
            estudio = new GameObject("Estudio de fotos"); UnityEngine.Object.DontDestroyOnLoad(estudio); estudio.transform.position = new Vector3(0f, Hondo, 0f); GameObject c = new GameObject("camara"); c.transform.SetParent(estudio.transform, false); cam = c.AddComponent<Camera>(); cam.enabled = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.cullingMask = 1 << SistemaUI.CapaFotos; cam.nearClipPlane = 0.1f; cam.farClipPlane = 12f; cam.allowHDR = false; cam.allowMSAA = false; cam.depth = -90f;
            sol = Luz("sol", new Vector3(34f, 152f, 0f), new Color(1f, 0.95f, 0.86f), 1.35f); relleno = Luz("relleno", new Vector3(12f, 214f, 0f), new Color(0.62f, 0.72f, 1f), 0.55f); lupa = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        }
        Light Luz(string n, Vector3 giro, Color c, float fuerza) { GameObject g = new GameObject(n); g.transform.SetParent(estudio.transform, false); g.transform.rotation = Quaternion.Euler(giro); Light l = g.AddComponent<Light>(); l.type = LightType.Directional; l.color = c; l.intensity = fuerza; l.shadows = LightShadows.None; l.enabled = false; return l; }
        static RenderTexture Nueva(int lado, string n) { RenderTexture t = new RenderTexture(lado, lado, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); t.name = "Foto " + n; t.useMipMap = true; t.autoGenerateMips = true; t.filterMode = FilterMode.Trilinear; t.wrapMode = TextureWrapMode.Clamp; t.Create(); return t; }
        /// <summary>alto: metros que entran en el cuadro. baja: cuánto bajo la punta de la cabeza queda el centro. lado: cuánto se corre la cámara, para que no salga tan de frente.</summary>
        void Disparar(Modelo3D m, RenderTexture t, Tinta fondo, float alto, float baja, float lado)
        {
            const float lejos = 2.6f; Vector3 q = m.Punta + Vector3.down * baja; cam.transform.position = q + new Vector3(lado, 0.05f, lejos); cam.transform.LookAt(q); cam.fieldOfView = 2f * Mathf.Atan(alto * 0.5f / lejos) * Mathf.Rad2Deg; cam.backgroundColor = Ui.C(fondo);
            // las luces del estudio existen solo mientras se saca la foto: al pueblo no le llega nada
            Light antes = RenderSettings.sun; AmbientMode modo = RenderSettings.ambientMode; Color amb = RenderSettings.ambientLight;
            try { sol.enabled = relleno.enabled = true; RenderSettings.sun = sol; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.52f, 0.52f, 0.60f); cam.targetTexture = t; cam.Render(); }
            finally { cam.targetTexture = null; sol.enabled = relleno.enabled = false; RenderSettings.sun = antes; RenderSettings.ambientMode = modo; RenderSettings.ambientLight = amb; }
        }
        /// <summary>Mira unos puntos del medio: si ninguno es distinto del fondo, no salió nadie. Son 24 fotos por sesión, el tirón no se nota.</summary>
        bool Salio(RenderTexture t)
        {
            RenderTexture antes = RenderTexture.active; int distintos = 0; try { RenderTexture.active = t; Color f = Color.black; for (int i = 0; i < 6; i++) { lupa.ReadPixels(i == 0 ? new Rect(3f, t.height - 4f, 1f, 1f) : new Rect(t.width * (0.36f + 0.07f * i), t.height * 0.5f, 1f, 1f), 0, 0, false); Color c = lupa.GetPixel(0, 0); if (i == 0) f = c; else if (Mathf.Abs(c.r - f.r) + Mathf.Abs(c.g - f.g) + Mathf.Abs(c.b - f.b) > 0.06f) distintos++; } }
            finally { RenderTexture.active = antes; } return distintos >= 3;
        }
    }
}
