using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Cande.Vista
{
    /// <summary>
    /// Cielo, sol y luna, neblina, lluvia, corte de luz, reparto de luces reales, posproceso y curadera.
    /// Los demás sistemas le pasan sus luces con AgregarLuz y leen Noche, LuzPueblo, Mojado, Vaiven y CampoExtra.
    /// También deja variables globales de shader: _CandeNeblina (rgb lineal, densidad), _CandeNoche, _CandeLuzPueblo, _CandeMojado, _CandeAmbiente.
    /// </summary>
    public sealed class SistemaAtmosfera : Sistema
    {
        // ---------- lo que pueden usar los demás ----------
        /// <summary>1 de noche, 0 con sol.</summary>
        public static float Noche { get; private set; }
        /// <summary>1 si el pueblo tiene electricidad y es de noche; 0 con corte o de día. Multiplica la emisión de ventanas, letreros y focos.</summary>
        public static float LuzPueblo { get; private set; }
        /// <summary>0 seco, 1 mojado: súbele el brillo al asfalto.</summary>
        public static float Mojado { get; private set; }
        /// <summary>Luz de relleno en sRGB, para cosas sin iluminación.</summary>
        public static Color LuzAmbiente { get; private set; }
        /// <summary>Vaivén de la curadera en grados: x cabeceo, y guiñada, z alabeo. La cámara lo suma al final.</summary>
        public static Vector3 Vaiven { get; private set; }
        /// <summary>Grados que se le suman al campo de visión por la curadera.</summary>
        public static float CampoExtra { get; private set; }
        /// <summary>Curadera que se ve en pantalla, 0..1, ya con la opción aplicada.</summary>
        public static float NivelMareo { get; private set; }
        /// <summary>La cámara está en un local por dentro o en la disco: los interiores viven bajo tierra, en el mismo x/z de su lugar (y cerca de -50 y -60). Ahí no hay lluvia, halos, relámpagos ni neblina de la calle.</summary>
        public static bool Interior { get; private set; }
        /// <summary>Más abajo que esto es un interior; el fondo del canal y del río no llega ni a -5.</summary>
        public const float PisoInterior = -20f;
        public static readonly PresupuestoLuces Luces = new PresupuestoLuces(24);

        /// <summary>Registra una luz del pueblo y devuelve su número. Con alcance o fuerza en 0 usa lo normal de su tipo. En los focos, pos es la ampolleta. La altura del suelo se busca sola al partir la partida.</summary>
        public static int AgregarLuz(TipoLuz tipo, Vector3 pos, Color color, float alcance = 0f, float fuerza = 0f, Vector3 dir = default(Vector3))
        {
            FuenteLuz f = new FuenteLuz { Tipo = tipo, Pos = pos.C(), Color = RecursosAmbiente.T(color), Alcance = alcance, Fuerza = fuerza, Suelo = pos.y - (tipo == TipoLuz.Foco ? 6f : 1f) }; if (dir.sqrMagnitude > 0.01f) f.Dir = dir.normalized.C();
            if (alcance <= 0f) switch (tipo) { case TipoLuz.Foco: f.Alcance = 18f; break; case TipoLuz.Auto: f.Alcance = 26f; break; case TipoLuz.Linterna: f.Alcance = 20f; break; case TipoLuz.Ventana: f.Alcance = 7f; break; case TipoLuz.Vela: f.Alcance = 4.5f; break; case TipoLuz.Semaforo: f.Alcance = 3f; break; default: f.Alcance = 11f; break; }
            if (fuerza <= 0f) switch (tipo) { case TipoLuz.Foco: f.Fuerza = 34f; break; case TipoLuz.Auto: f.Fuerza = 70f; break; case TipoLuz.Linterna: f.Fuerza = 38f; break; case TipoLuz.Ventana: f.Fuerza = 2.2f; break; case TipoLuz.Vela: f.Fuerza = 1.6f; break; case TipoLuz.Semaforo: f.Fuerza = 1f; break; default: f.Fuerza = 6.5f; break; }
            return Luces.Agregar(f);
        }
        /// <summary>Solo el brillo de una luz (halo, cono, polillas), cuando otro ya pone la luz sobre las cosas. Así van los faroles que la ciudad pinta en su mapa de luz: si se registran con AgregarLuz, el suelo se alumbra dos veces.</summary>
        public static int AgregarHalo(TipoLuz tipo, Vector3 pos, Color color, Vector3 dir = default(Vector3)) { int id = AgregarLuz(tipo, pos, color, 0f, 0f, dir); Luces.Buscar(id).SoloHalo = true; return id; }
        /// <summary>Enchufe: registra los faroles de la ciudad con AgregarHalo apenas estén armados y contesta true. Se le pregunta dos veces por segundo hasta entonces. Con enchufe puesto no se inventan luces de respaldo.</summary>
        public static System.Func<bool> Faroles;
        public static void QuitarLuz(int id) { Luces.Quitar(id); }
        public static void MoverLuz(int id, Vector3 pos, Vector3 dir) { FuenteLuz f = Luces.Buscar(id); if (f != null) { f.Pos = pos.C(); if (dir.sqrMagnitude > 0.01f) f.Dir = dir.normalized.C(); } }
        /// <summary>Al rearmar la ciudad.</summary>
        public static void LimpiarLuces() { Luces.Limpiar(); limpieza++; }
        /// <summary>Un fogonazo que se apaga solo.</summary>
        public static void Destello(Vector3 pos, Color color, float alcance, float fuerza, float dura) { FuenteLuz f = new FuenteLuz { Tipo = TipoLuz.Destello, Pos = pos.C(), Color = RecursosAmbiente.T(color), Alcance = alcance, Fuerza = fuerza, Suelo = pos.y - 0.5f, Vence = Time.time + dura }; Luces.Agregar(f); }
        /// <summary>Color cálido de un poste cualquiera.</summary>
        public static readonly Color FocoCalido = new Color(1f, 0.71f, 0.34f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Limpio() { LimpiarLuces(); Noche = 1f; LuzPueblo = 1f; Mojado = 0f; Vaiven = Vector3.zero; CampoExtra = 0f; NivelMareo = 0f; Interior = false; LuzAmbiente = new Color(0.2f, 0.22f, 0.33f); }

        // ---------- partes ----------
        sealed class Movil { public FuenteLuz F; public int Visto; } static int limpieza;
        static readonly int GNeblina = Shader.PropertyToID("_CandeNeblina"), GNoche = Shader.PropertyToID("_CandeNoche"), GPueblo = Shader.PropertyToID("_CandeLuzPueblo"), GMojado = Shader.PropertyToID("_CandeMojado"), GAmbiente = Shader.PropertyToID("_CandeAmbiente"), GCorre = Shader.PropertyToID("_Corre"), GSuave = Shader.PropertyToID("_CandeSuave"),
            SCenit = Shader.PropertyToID("_Cenit"), SMedio = Shader.PropertyToID("_Medio"), SHor = Shader.PropertyToID("_Horizonte"), SLado = Shader.PropertyToID("_LadoSol"), SBruma = Shader.PropertyToID("_Bruma"), SNubeL = Shader.PropertyToID("_NubeLuz"), SNubeS = Shader.PropertyToID("_NubeSombra"), SLejos = Shader.PropertyToID("_CerroLejos"), SCerca = Shader.PropertyToID("_CerroCerca"), SSol = Shader.PropertyToID("_SolDir"), SLuna = Shader.PropertyToID("_LunaDir"), SSolC = Shader.PropertyToID("_SolColor"), SAjuste = Shader.PropertyToID("_Ajuste"), SExtra = Shader.PropertyToID("_Extra"),
            SVia = Shader.PropertyToID("_Via"), SViaCentro = Shader.PropertyToID("_ViaCentro"), SFugaz = Shader.PropertyToID("_Fugaz"), SFugazFin = Shader.PropertyToID("_FugazFin"), SCroma = Shader.PropertyToID("_Croma"), SLente1 = Shader.PropertyToID("_Lente1"), SLente2 = Shader.PropertyToID("_Lente2");
        static readonly float[] urp = new float[8];
        Transform raiz; Light astro; Material cielo; Light[] luces; readonly Dictionary<int, Movil> moviles = new Dictionary<int, Movil>(); readonly List<int> fuera = new List<int>(), propias = new List<int>(); readonly Dictionary<int, int> temas = new Dictionary<int, int>();
        CapaHalos halos; MallaViva mallaHalos, mallaLluvia; Lluvia lluvia; Material doble; GameObject lamina; Volume volumen; UniversalAdditionalCameraData datosCam; RuidoSinte az = new RuidoSinte(91);
        Bloom bloom; ColorAdjustments ajuste; Vignette vineta; LensDistortion lente; ChromaticAberration croma; Tonemapping tono;
        float hora = 4.12f, tiempo, tCielo, corte, llueve, niebla, mojado, relampago, tRelampago = 14f, tPulso, curado, golpe, caido, dormido, poder, ciego, tFuentes, tFaroles; int pulsos, cuadro, calidad = -1, visto = -1, fijas; bool faroles, suave; Luminosidad lum; Clima clima;
        // segundos de noche para las fugaces: siguen a la hora de la sala, pero corren lisos entre una foto de la red y la otra
        float reloj; Fugaz fugaz;

        protected override void Crear()
        {
            raiz = new GameObject("Atmosfera").transform; raiz.SetParent(J.transform, false);
            // la escena de fábrica trae su propio sol: se apaga
            Scene esc = SceneManager.GetActiveScene(); if (esc.IsValid()) foreach (GameObject g in esc.GetRootGameObjects()) foreach (Light l in g.GetComponentsInChildren<Light>(true)) if (l.type == LightType.Directional) l.enabled = false;
            GameObject s = new GameObject("Sol y luna"); s.transform.SetParent(raiz, false); astro = s.AddComponent<Light>(); astro.type = LightType.Directional; astro.shadows = LightShadows.Soft; astro.shadowBias = 0.05f; astro.shadowNormalBias = 0.4f; astro.shadowStrength = 0.92f; RenderSettings.sun = astro;
            luces = new Light[Luces.Casillas.Length]; for (int i = 0; i < luces.Length; i++) { GameObject g = new GameObject("Luz " + i); g.transform.SetParent(raiz, false); Light l = g.AddComponent<Light>(); l.type = LightType.Point; l.shadows = LightShadows.None; l.enabled = false; luces[i] = l; }
            Shader sc = RecursosAmbiente.Buscar("CandeCielo", "Cande/Cielo");
            if (sc != null) { cielo = new Material(sc) { name = "Cielo" }; Texture2D cerros = RecursosAmbiente.Textura("Cerros", TexturasCielo.Cerros(4096, 128), 4096, 128, false, TextureWrapMode.Repeat); cerros.wrapModeV = TextureWrapMode.Clamp; cielo.SetTexture("_NubesTex", RecursosAmbiente.Textura("Nubes", TexturasCielo.Nubes(256), 256, 256, false, TextureWrapMode.Repeat)); cielo.SetTexture("_CerrosTex", cerros); RenderSettings.skybox = cielo; }
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            halos = new CapaHalos(900); mallaHalos = new MallaViva("Halos", raiz, halos.Malla, 0); lluvia = new Lluvia(1200); mallaLluvia = new MallaViva("Lluvia", raiz, lluvia.Malla, 1);
            Posproceso(); Doble(); Pintar();
        }

        void Posproceso()
        {
            GameObject g = new GameObject("Posproceso"); g.transform.SetParent(raiz, false); g.layer = 0; VolumeProfile p = ScriptableObject.CreateInstance<VolumeProfile>(); p.name = "Candelaria";
            tono = p.Add<Tonemapping>(false); tono.mode.Override(TonemappingMode.Neutral);
            bloom = p.Add<Bloom>(false); bloom.threshold.Override(0.95f); bloom.intensity.Override(0.6f); bloom.scatter.Override(0.62f); bloom.clamp.Override(24f); bloom.tint.Override(Color.white); bloom.highQualityFiltering.Override(false);
            ajuste = p.Add<ColorAdjustments>(false); ajuste.postExposure.Override(0f); ajuste.contrast.Override(8f); ajuste.colorFilter.Override(Color.white); ajuste.hueShift.Override(0f); ajuste.saturation.Override(10f);
            vineta = p.Add<Vignette>(false); vineta.color.Override(Color.black); vineta.center.Override(new Vector2(0.5f, 0.5f)); vineta.intensity.Override(0.25f); vineta.smoothness.Override(0.42f); vineta.rounded.Override(false);
            lente = p.Add<LensDistortion>(false); lente.intensity.Override(0f); lente.xMultiplier.Override(1f); lente.yMultiplier.Override(0.85f); lente.center.Override(new Vector2(0.5f, 0.5f)); lente.scale.Override(1f); croma = p.Add<ChromaticAberration>(false); croma.intensity.Override(0f);
            volumen = g.AddComponent<Volume>(); volumen.isGlobal = true; volumen.priority = 50f; volumen.weight = 1f; volumen.sharedProfile = p;
        }
        void Doble()
        {
            Shader s = RecursosAmbiente.Buscar("CandeDoble", "Cande/Doble"); if (s == null) return; doble = new Material(s) { name = "Doble vision" }; lamina = new GameObject("Doble vision"); lamina.transform.SetParent(raiz, false);
            Mesh m = new Mesh { name = "Lamina", vertices = new[] { new Vector3(-1f, -1f, 0f), new Vector3(1f, -1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(-1f, 1f, 0f) }, triangles = new[] { 0, 2, 1, 0, 3, 2 } }; m.bounds = new Bounds(Vector3.zero, Vector3.one * 20000f); lamina.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer r = lamina.AddComponent<MeshRenderer>(); r.sharedMaterial = doble; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; lamina.SetActive(false);
        }
        void Calidad()
        {
            int c = Mathf.Clamp(J.Opciones.Calidad, 0, 3); if (datosCam == null && J.Camara != null) { J.Camara.allowHDR = true; J.Camara.clearFlags = cielo != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; datosCam = J.Camara.GetUniversalAdditionalCameraData(); if (datosCam != null) { datosCam.renderPostProcessing = true; datosCam.dithering = true; datosCam.volumeLayerMask = datosCam.volumeLayerMask | 1; } calidad = -1; }
            if (c == calidad) return; calidad = c; Luces.Cupo = c == 0 ? 8 : c == 1 ? 16 : 24; Luces.Lejos = c == 0 ? 40f : c == 1 ? 60f : 80f; suave = c >= 1 && datosCam != null; Profundidad(); Shader.SetGlobalFloat(GSuave, suave ? 1f : 0f); if (datosCam != null) { datosCam.antialiasing = c >= 2 ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.FastApproximateAntialiasing; datosCam.antialiasingQuality = c >= 3 ? AntialiasingQuality.High : AntialiasingQuality.Medium; }
        }

        /// <summary>La profundidad la piden las partículas suaves y la doble visión (para no doblar el cielo).</summary>
        void Profundidad() { if (datosCam != null) datosCam.requiresDepthOption = suave || (lamina != null && lamina.activeSelf) ? CameraOverrideOption.On : CameraOverrideOption.UsePipelineSettings; }
        bool Mods(Modificador m) { return J.Partida != null && J.Partida.Run != null && (J.Partida.Run.Mods & m) != 0; }

        public override void PartidaNueva(IPartida p) { hora = p.Run != null && p.Run.Hora > 0.1f ? p.Run.Hora : Reglas.HoraInicio; tFuentes = 1.2f; fijas = -1; curado = golpe = caido = dormido = poder = ciego = 0f; tCielo = 0f; }
        public override void PartidaCerrada() { foreach (KeyValuePair<int, Movil> k in moviles) Luces.Quitar(k.Value.F.Id); moviles.Clear(); QuitarPropias(); foreach (KeyValuePair<int, int> k in temas) Luces.Quitar(k.Value); temas.Clear(); }
        public override void AlEvento(in Evento e)
        {
            int mio = J.Partida != null && J.Partida.Mia != null ? J.Partida.Mia.Id : -1;
            if (e.Tipo == TipoEvento.Dano && e.A == mio) golpe = Mathf.Min(1f, golpe + 0.25f + e.N / 40f); else if (e.Tipo == TipoEvento.Poder && e.A == mio) poder = 1f; else if (e.Tipo == TipoEvento.Efecto) { if (e.Txt == "explosion" || e.Txt == "petardo") Destello(e.Pos.U() + Vector3.up * 0.8f, new Color(1f, 0.72f, 0.35f), 16f, 60f, 0.18f); else if (e.Txt == "luz") Destello(e.Pos.U() + Vector3.up * 1.4f, new Color(1f, 0.95f, 0.8f), 12f, 18f, 0.5f); else if (e.Txt == "flash") { Destello(e.Pos.U() + Vector3.up * 1.5f, Color.white, 14f, 45f, 0.22f); if (e.A == mio) { ciego = Mathf.Clamp(e.N, 0.4f, 4f); } } else if (e.Txt == "tema") Tema(e); else if (e.Txt == "teleport" || e.Txt == "magia") Destello(e.Pos.U() + Vector3.up * 1f, new Color(0.6f, 0.6f, 1f), 9f, 14f, 0.35f); }
        }

        /// <summary>El foco de color del DJ: 0 celeste, 1 blanco, 2 morado. Dura hasta el tema siguiente.</summary>
        void Tema(in Evento e)
        {
            int id; if (temas.TryGetValue(e.A, out id)) Luces.Quitar(id); int n = Mathf.RoundToInt(e.N); Color c = n == 0 ? new Color(0.35f, 0.80f, 1f) : n == 1 ? new Color(1f, 0.97f, 0.90f) : new Color(0.62f, 0.32f, 1f);
            id = AgregarLuz(TipoLuz.Fija, e.Pos.U() + Vector3.up * 2.7f, c, 13f, 11f); Luces.Buscar(id).Vence = Time.time + 17f; temas[e.A] = id;
        }

        // ---------- cada cuadro ----------
        public override void Cuadro(float dt)
        {
            cuadro++; tiempo += dt; Calidad(); bool antes = Interior; Interior = J.Camara != null && J.Camara.transform.position.y < PisoInterior; if (Interior != antes) tCielo = 0f; IPartida p = J.Partida; EstadoRun run = p != null ? p.Run : null;
            // reloj: sigue a la sala; al final deja amanecer, porque se lo ganaron
            float meta = run != null && run.Fase != Fase.Lobby ? run.Hora : 4.12f; if (run != null && run.Fase == Fase.Final) meta = Mathf.Max(meta, 6.9f); float paso = run != null && run.Fase == Fase.Final ? dt * 0.35f : dt * 0.2f; hora = Mathf.Abs(meta - hora) > 1f && !(run != null && run.Fase == Fase.Final) ? meta : Mathf.MoveTowards(hora, meta, paso);
            corte = Mathf.MoveTowards(corte, Mods(Modificador.CorteDeLuz) ? 1f : 0f, dt * 0.7f); llueve = Mathf.MoveTowards(llueve, Mods(Modificador.Lluvia) ? 1f : 0f, dt * 0.5f); niebla = Mathf.MoveTowards(niebla, Mods(Modificador.Niebla) ? 1f : 0f, dt * 0.4f); mojado = Mathf.MoveTowards(mojado, llueve, dt * 0.15f);
            Relampagos(dt); Fugaces(dt, run); tCielo -= dt; if (tCielo <= 0f || relampago > 0.01f) { tCielo = 0.1f; Pintar(); } else Extra();
        }

        /// <summary>Estrellas fugaces: salen de la hora de la sala y su semilla, así todos ven la misma. En el menú corren con el reloj propio.</summary>
        void Fugaces(float dt, EstadoRun run)
        {
            bool enRun = run != null && run.Fase == Fase.Run; float meta = enRun ? (run.Hora - Reglas.HoraInicio) / Reglas.HorasPorSegundo : tiempo; reloj += dt; reloj = Mathf.Abs(meta - reloj) > 3f ? meta : reloj + (meta - reloj) * (1f - Mathf.Exp(-2f * dt));
            fugaz = Interior ? new Fugaz() : CieloNocturno.En(reloj, enRun ? run.Semilla : 0, clima.Estrellas);
        }
        void Relampagos(float dt)
        {
            if (llueve < 0.8f) { relampago = 0f; tRelampago = 9f; return; } tRelampago -= dt; tPulso -= dt; relampago = Mathf.MoveTowards(relampago, 0f, dt * 5.5f);
            if (tRelampago <= 0f) { tRelampago = az.Entre(16f, 46f); pulsos = 2 + (int)(az.U() * 2.9f); tPulso = 0f; float lejos = az.Entre(0.6f, 2.8f); SistemaAudio.Tocar("trueno", (1.05f - lejos * 0.22f) * (Interior ? 0.3f : 1f), lejos); }
            if (pulsos > 0 && tPulso <= 0f) { pulsos--; tPulso = az.Entre(0.07f, 0.22f); relampago = az.Entre(0.45f, 1f); } if (Interior) relampago = 0f;
        }

        /// <summary>Pasa la hora y el clima a la luz, la neblina, el cielo y los globales.</summary>
        void Pintar()
        {
            clima = Clima.En(hora, llueve, niebla, corte, relampago); lum = clima.L; Noche = lum.Noche; LuzPueblo = clima.LuzPueblo; Mojado = mojado;
            Color a1 = RecursosAmbiente.C(clima.Arriba), a2 = RecursosAmbiente.C(clima.Medio); RenderSettings.ambientSkyColor = a1; RenderSettings.ambientEquatorColor = a2; RenderSettings.ambientGroundColor = RecursosAmbiente.C(clima.Abajo); RenderSettings.reflectionIntensity = clima.Reflejo; LuzAmbiente = Color.Lerp(a1, a2, 0.4f);
            RenderSettings.fogColor = RecursosAmbiente.C(clima.Bruma); RenderSettings.fogDensity = clima.Densidad; if (!RenderSettings.fog) RenderSettings.fog = true;
            astro.transform.rotation = Quaternion.LookRotation(-clima.DeDonde.U(), Vector3.up); astro.color = RecursosAmbiente.C(clima.ColorLuz); astro.intensity = clima.FuerzaLuz; astro.shadowStrength = clima.Sombra;
            Shader.SetGlobalVector(GNeblina, Interior ? new Vector4(0f, 0f, 0f, 0.0008f) : RecursosAmbiente.Lin(clima.Bruma, clima.Densidad)); Shader.SetGlobalFloat(GNoche, lum.Noche); Shader.SetGlobalFloat(GPueblo, LuzPueblo); Shader.SetGlobalFloat(GMojado, mojado); Shader.SetGlobalVector(GAmbiente, RecursosAmbiente.Lin(RecursosAmbiente.T(LuzAmbiente)));
            if (cielo == null) { if (J.Camara != null) J.Camara.backgroundColor = RecursosAmbiente.C(TinteAire.Mezcla(lum.Medio, clima.Bruma, clima.Tapado)); return; }
            cielo.SetVector(SCenit, RecursosAmbiente.Lin(lum.Cenit)); cielo.SetVector(SMedio, RecursosAmbiente.Lin(lum.Medio)); cielo.SetVector(SHor, RecursosAmbiente.Lin(lum.Horizonte)); cielo.SetVector(SLado, RecursosAmbiente.Lin(lum.LadoSol)); cielo.SetVector(SBruma, RecursosAmbiente.Lin(clima.Bruma)); cielo.SetVector(SNubeL, RecursosAmbiente.Lin(lum.NubeLuz)); cielo.SetVector(SNubeS, RecursosAmbiente.Lin(lum.NubeSombra)); cielo.SetVector(SLejos, RecursosAmbiente.Lin(lum.CerroLejos)); cielo.SetVector(SCerca, RecursosAmbiente.Lin(lum.CerroCerca));
            V3 s = clima.Sol, l = clima.Luna; cielo.SetVector(SSol, new Vector4(s.X, s.Y, s.Z, 0f)); cielo.SetVector(SLuna, new Vector4(l.X, l.Y, l.Z, clima.FuerzaLuna)); cielo.SetVector(SSolC, RecursosAmbiente.Lin(lum.Luz, clima.FuerzaSol)); cielo.SetVector(SAjuste, new Vector4(clima.Estrellas, clima.Resplandor, clima.Nubes, lum.Nieve));
            V3 vp = CieloNocturno.ViaPolo, vc = CieloNocturno.ViaCentro; cielo.SetVector(SVia, new Vector4(vp.X, vp.Y, vp.Z, clima.Via)); cielo.SetVector(SViaCentro, new Vector4(vc.X, vc.Y, vc.Z, 0f)); Extra();
        }
        void Extra()
        {
            if (cielo == null) return; cielo.SetVector(SExtra, new Vector4(tiempo, relampago, clima.LuzPueblo, clima.Tapado));
            cielo.SetVector(SFugaz, new Vector4(fugaz.Desde.X, fugaz.Desde.Y, fugaz.Desde.Z, fugaz.Avance)); cielo.SetVector(SFugazFin, new Vector4(fugaz.Hasta.X, fugaz.Hasta.Y, fugaz.Hasta.Z, fugaz.Brillo));
        }

        public override void CuadroTarde(float dt)
        {
            if (J.Camara == null) return; Transform c = J.Camara.transform; V3 cam = c.position.C(), der = c.right.C(), arr = c.up.C(), fre = c.forward.C(); V3 centro = J.Partida != null && J.Partida.Mia != null ? J.Partida.Mia.Pos : cam;
            RevisarLuces(dt); Moviles(); Encender(); Luces.Actualizar(dt, cam, fre, centro); Aplicar(cam); halos.Tiempo = tiempo; halos.Niebla = niebla; halos.Llueve = llueve; halos.Calidad = calidad; halos.Bruma = TinteAire.Mezcla(lum.Neblina, lum.AmbArriba, 0.55f); if (Interior) mallaHalos.Apagar(); else { halos.Armar(Luces, cam, der, arr, fre); mallaHalos.Subir(); }
            if (llueve > 0.02f && !BajoTecho(centro)) { float n = calidad <= 0 ? 0.22f : calidad == 1 ? 0.45f : calidad == 2 ? 0.75f : 1f; Color k = LuzAmbiente * 2.4f; lluvia.Armar(dt, llueve * n, new V2(1.6f + 0.8f * Mathf.Sin(tiempo * 0.3f), -0.9f), new TinteAire(0.35f + k.r, 0.40f + k.g, 0.50f + k.b), 0.34f, cam, der, arr, fre); mallaLluvia.Subir(); } else mallaLluvia.Apagar();
            Marear(dt);
        }
        bool BajoTecho(V3 p) { if (Interior) return true; if (J.Partida == null) return false; EntidadVista m = J.Partida.Mia; if (m != null && m.Pose == Estado.Adentro) return true; return J.Partida.Mundo != null && J.Partida.Mundo.Tipo(p.X, p.Z) == TipoSuelo.Adentro; }

        // ---------- luces ----------
        /// <summary>
        /// Pide los faroles a la ciudad, apoya las luces en el suelo de verdad cuando llega el mundo o aparecen luces nuevas y, si nadie registró ninguna, le pone una a cada local y a cada casa.
        /// Ese respaldo se va solo si después alguien registra las suyas.
        /// </summary>
        void RevisarLuces(float dt)
        {
            if (visto != limpieza) { visto = limpieza; moviles.Clear(); propias.Clear(); temas.Clear(); faroles = false; fijas = -1; }
            if (!faroles && Faroles != null) { tFaroles -= dt; if (tFaroles <= 0f) { tFaroles = 0.5f; faroles = Faroles(); } }
            if (J.Partida == null || J.Partida.Mundo == null) return; tFuentes -= dt; if (tFuentes > 0f) return; tFuentes = 0.5f;
            int hay = 0; List<FuenteLuz> l = Luces.Fuentes; for (int i = 0; i < l.Count; i++) if (l[i].Electrica) hay++; if (hay == fijas) return;
            if (propias.Count > 0 && hay > propias.Count) { hay -= propias.Count; QuitarPropias(); } else if (hay == 0 && Faroles == null) { Respaldo(J.Partida.Mundo); hay = propias.Count; }
            fijas = hay; IMundo w = J.Partida.Mundo; for (int i = 0; i < l.Count; i++) { FuenteLuz f = l[i]; if (!f.Electrica || f.Tipo == TipoLuz.Semaforo) continue; float s = w.Suelo(f.Pos.X, f.Pos.Z, f.Pos.Y - 1.2f), alto = f.Pos.Y - s; if (alto > 0.5f && alto < 14f) f.Suelo = s; }
        }
        void QuitarPropias() { for (int i = 0; i < propias.Count; i++) Luces.Quitar(propias[i]); propias.Clear(); }
        void Respaldo(IMundo w)
        {
            foreach (Lugar l in w.Lugares) { V3 e = l.Entrada.Con(w.Suelo(l.Entrada.X, l.Entrada.Z, 3f) + 3.1f); Color c; if (!ColorUtility.TryParseHtmlString(l.Color, out c)) c = FocoCalido; propias.Add(AgregarLuz(TipoLuz.Letrero, e.U(), Color.Lerp(c, FocoCalido, 0.5f))); }
            foreach (CasaAmigo h in w.Casas) { V3 e = h.Reja.Con(w.Suelo(h.Reja.X, h.Reja.Z, 3f) + 2.6f); propias.Add(AgregarLuz(TipoLuz.Letrero, e.U(), FocoCalido, 9f, 5f)); }
        }
        /// <summary>Autos y linternas: aparecen y se mueven con sus entidades.</summary>
        void Moviles()
        {
            IList<EntidadVista> l = J.Partida != null ? J.Partida.Entidades : null;
            if (l != null) for (int i = 0; i < l.Count; i++)
                {
                    EntidadVista v = l[i]; bool auto = v.Clase == Clase.Auto, lin = v.Clase == Clase.Monito && v.Es(Marca.Linterna) && v.Pose != Estado.Adentro && v.Pose != Estado.Muerto; if (!auto && !lin) continue;
                    Movil m; if (!moviles.TryGetValue(v.Id, out m)) { int id = AgregarLuz(auto ? TipoLuz.Auto : TipoLuz.Linterna, v.Pos.U(), auto ? new Color(1f, 0.98f, 0.84f) : new Color(1f, 0.96f, 0.86f)); moviles[v.Id] = m = new Movil { F = Luces.Buscar(id) }; }
                    m.Visto = cuadro; V2 d = Mate.Dir(v.Rumbo); if (auto) { m.F.Pos = v.Pos + new V3(d.X * 2.15f, 0.72f, d.Z * 2.15f); m.F.Dir = new V3(d.X, -0.10f, d.Z).Normal; m.F.Suelo = v.Pos.Y; } else { m.F.Pos = v.Pos + new V3(d.X * 0.45f, v.Pose == Estado.Caido ? 0.4f : 1.15f, d.Z * 0.45f); m.F.Dir = new V3(d.X, -0.17f, d.Z).Normal; m.F.Suelo = v.Pos.Y; float a = Largo(J.Partida.Mundo, m.F.Pos, m.F.Dir); m.F.Encima = Mathf.MoveTowards(m.F.Encima, a, Time.deltaTime * 4f); }
                }
            fuera.Clear(); foreach (KeyValuePair<int, Movil> k in moviles) if (k.Value.Visto != cuadro) fuera.Add(k.Key); for (int i = 0; i < fuera.Count; i++) { Luces.Quitar(moviles[fuera[i]].F.Id); moviles.Remove(fuera[i]); }
        }
        static readonly float[] pasos = { 0.7f, 1.3f, 2f, 3f, 4.5f, 6.5f };
        /// <summary>Cuánta fuerza le toca a una linterna según a cuántos metros tiene un muro adelante: la luz real crece con el cuadrado de lo cerca.</summary>
        static float Largo(IMundo w, V3 de, V3 hacia) { if (w == null) return 1f; for (int i = 0; i < pasos.Length; i++) if (!w.Ve(de, de + hacia * pasos[i])) { float k = pasos[i] / 7.5f; return Mathf.Clamp(k * k * 1.15f, 0.018f, 1f); } return 1f; }
        /// <summary>Qué tan prendida está cada fuente: hora, corte de luz y parpadeos.</summary>
        void Encender()
        {
            List<FuenteLuz> l = Luces.Fuentes; float red = LuzPueblo;
            for (int i = l.Count - 1; i >= 0; i--)
            {
                FuenteLuz f = l[i]; switch (f.Tipo)
                {
                    case TipoLuz.Foco: { float x = red; if (x > 0.01f && f.Fase < 45) { float s = tiempo * 0.9f + f.Fase; x *= Mathf.PerlinNoise(s * 2.1f, f.Fase) > 0.36f ? 1f : 0.12f + 0.3f * Mathf.Abs(Mathf.Sin(s * 23f)); } if (corte > 0.02f && corte < 0.98f) x *= Mathf.PerlinNoise(tiempo * 9f, f.Fase) > corte ? 1f : 0f; f.Prendida = x; break; }
                    case TipoLuz.Letrero: f.Prendida = red > 0.01f ? red * (f.Fase % 13 == 0 ? 0.75f + 0.25f * Mathf.Sin(tiempo * 11f + f.Fase) : 1f) : 0f; break;
                    case TipoLuz.Ventana: case TipoLuz.Semaforo: f.Prendida = f.Tipo == TipoLuz.Semaforo ? 1f - corte : red; break;
                    case TipoLuz.Vela: f.Prendida = 0.72f + 0.38f * Mathf.PerlinNoise(tiempo * 3.6f, f.Fase); break;
                    case TipoLuz.Auto: case TipoLuz.Linterna: f.Prendida = Mathf.Lerp(0.15f, 1f, Mathf.Max(Noche, niebla * 0.7f)); break;
                    case TipoLuz.Destello: { float q = f.Vence - Time.time; if (q <= 0f) { Luces.Quitar(f.Id); break; } f.Prendida = Mathf.Clamp01(q / 0.16f); break; }
                    default: if (f.Vence > 0f) { float q = f.Vence - Time.time; if (q <= 0f) { Luces.Quitar(f.Id); break; } f.Prendida = Mathf.Clamp01(q) * (0.55f + 0.45f * Mathf.Abs(Mathf.Sin(tiempo * 5.2f))); } else f.Prendida = 1f; break;
                }
            }
        }
        void Aplicar(V3 cam)
        {
            int conSombra = calidad >= 3 ? 2 : calidad == 2 ? 1 : 0, s1 = -1, s2 = -1; float d1 = 900f, d2 = 900f;
            if (conSombra > 0) for (int i = 0; i < luces.Length; i++) { FuenteLuz f = Luces.Casillas[i]; if (f == null || f.Tipo != TipoLuz.Foco && f.Tipo != TipoLuz.Auto) continue; float d = (f.Pos - cam).Largo - (luces[i].shadows != LightShadows.None ? 5f : 0f); if (d < d1) { d2 = d1; s2 = s1; d1 = d; s1 = i; } else if (d < d2) { d2 = d; s2 = i; } }
            for (int i = 0; i < luces.Length; i++)
            {
                FuenteLuz f = Luces.Casillas[i]; Light l = luces[i]; float w = Luces.Peso[i]; if (f == null || w <= 0.001f || f.Prendida <= 0.01f) { if (l.enabled) l.enabled = false; continue; }
                bool haz = f.Tipo == TipoLuz.Foco || f.Tipo == TipoLuz.Auto || f.Tipo == TipoLuz.Linterna; LightType t = haz ? LightType.Spot : LightType.Point; if (l.type != t) l.type = t; l.transform.position = f.Pos.U(); l.color = RecursosAmbiente.C(f.Color); l.range = f.Alcance; l.intensity = f.Fuerza * f.Prendida * f.Encima * w * (1f + 0.25f * niebla);
                if (haz) { Vector3 d = f.Dir.U(); l.transform.rotation = Quaternion.LookRotation(d, Mathf.Abs(d.y) > 0.95f ? Vector3.forward : Vector3.up); if (f.Tipo == TipoLuz.Foco) { l.spotAngle = 128f; l.innerSpotAngle = 40f; } else if (f.Tipo == TipoLuz.Auto) { l.spotAngle = 66f; l.innerSpotAngle = 26f; } else { l.spotAngle = 50f; l.innerSpotAngle = 18f; } }
                LightShadows q = i == s1 || i == s2 && conSombra > 1 ? LightShadows.Soft : LightShadows.None; if (l.shadows != q) l.shadows = q; if (q != LightShadows.None) { l.shadowStrength = 0.85f * w; l.shadowBias = 0.06f; l.shadowNormalBias = 0.5f; l.shadowNearPlane = 0.3f; } if (!l.enabled) l.enabled = true;
            }
        }

        // ---------- posproceso y curadera ----------
        void Marear(float dt)
        {
            IPartida p = J.Partida; EstadoPropio y = p != null ? p.Yo : null; EntidadVista mia = p != null ? p.Mia : null; bool enRun = p != null && p.Run != null && p.Run.Fase == Fase.Run && y != null && !y.Muerto && !y.Llego;
            curado = Mathf.Lerp(curado, enRun ? y.Curadera : 0f, 1f - Mathf.Exp(-1.6f * dt)); golpe = Mathf.MoveTowards(golpe, 0f, dt * 2.6f); poder = Mathf.MoveTowards(poder, 0f, dt * 2f); caido = Mathf.MoveTowards(caido, enRun && mia != null && mia.Pose == Estado.Caido ? 1f : 0f, dt * 1.5f); dormido = Mathf.MoveTowards(dormido, enRun && mia != null && mia.Pose == Estado.Durmiendo ? 1f : 0f, dt * 0.8f);
            float op = Mathf.Clamp(J.Opciones.Curadera, 0f, 1.5f); Mareo m = Mareo.En(curado, op, tiempo); NivelMareo = m.Nivel; Vaiven = new Vector3(m.Cabeceo, m.Guinada, m.Alabeo); CampoExtra = m.Campo; float pulso = golpe * Mathf.Clamp01(op * 1.2f);
            lente.intensity.value = m.Lente - 0.10f * pulso; lente.center.value = new Vector2(m.Nivel > 0f ? m.CentroX : 0.5f, m.Nivel > 0f ? m.CentroY : 0.5f); lente.scale.value = m.Escala + 0.02f * pulso; bool conLente = Mathf.Abs(lente.intensity.value) > 0.004f; if (lente.active != conLente) lente.active = conLente;
            croma.intensity.value = Mathf.Clamp01(m.Croma + 0.5f * pulso + 0.3f * poder * op); bool conCroma = croma.intensity.value > 0.01f; if (croma.active != conCroma) croma.active = conCroma;
            // el cielo corre sus estrellas al revés de la aberración de URP (intensidad por 0.05), pasada por la misma lente
            if (cielo != null) { cielo.SetVector(SCroma, new Vector4(conCroma ? croma.intensity.value * 0.05f : 0f, calidad >= 2 ? 2f : calidad == 1 ? 1f : 0f, 0f, 0f)); Mareo.ParaUrp(conLente, lente.intensity.value, lente.center.value.x, lente.center.value.y, lente.xMultiplier.value, lente.yMultiplier.value, lente.scale.value, urp); cielo.SetVector(SLente1, new Vector4(urp[0], urp[1], urp[2], urp[3])); cielo.SetVector(SLente2, new Vector4(urp[4], urp[5], urp[6], urp[7])); }
            float vida = enRun && y.VidaMax > 0f ? y.Vida / y.VidaMax : 1f, peligro = Mathf.Clamp01((0.35f - vida) / 0.35f) * (0.75f + 0.25f * Mathf.Sin(tiempo * 5.5f)); if (!enRun) peligro = 0f; float rojo = Mathf.Clamp01(golpe * 0.9f + peligro * 0.7f);
            vineta.color.value = Color.Lerp(Color.black, new Color(0.42f, 0.02f, 0.03f), rojo); vineta.intensity.value = Mathf.Clamp01(lum.Vineta + m.Vineta + 0.16f * rojo + 0.16f * caido + 0.22f * dormido);
            ajuste.postExposure.value = lum.Exposicion - 1.4f * dormido + 0.18f * poder + 0.10f * corte * lum.Noche; ajuste.contrast.value = lum.Contraste; ajuste.saturation.value = Mathf.Clamp(lum.Saturacion + 10f * m.Nivel - 62f * caido - 14f * llueve * (1f - lum.Noche), -100f, 100f); ajuste.hueShift.value = m.Matiz; bloom.intensity.value = lum.Resplandece * (1f + 0.55f * m.Nivel + 0.35f * niebla) + 0.35f * poder;
            // encandilado por un flash: la pantalla se va a blanco y vuelve de a poco
            if (ciego > 0f) { ciego = enRun ? Mathf.MoveTowards(ciego, 0f, dt) : 0f; float k = Mathf.Clamp01(ciego / 1.1f); ajuste.postExposure.value += 3.4f * k * k; ajuste.saturation.value = Mathf.Max(-100f, ajuste.saturation.value - 70f * k); bloom.intensity.value += 1.2f * k; }
            if (lamina != null)
            {
                bool ve = m.DobleAlfa > 0.015f && J.Camara != null; if (lamina.activeSelf != ve) { lamina.SetActive(ve); if (datosCam != null) datosCam.requiresColorOption = ve ? CameraOverrideOption.On : CameraOverrideOption.UsePipelineSettings; Profundidad(); }
                if (ve) doble.SetVector(GCorre, new Vector4(m.DobleX, m.DobleY, m.DobleAlfa, tiempo * 1.3f));
            }
        }
    }
}
