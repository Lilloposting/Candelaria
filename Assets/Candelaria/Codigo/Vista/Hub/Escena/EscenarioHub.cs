using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>
    /// Candelaria por dentro en pantalla: mallas, luces que se mueven, bola disco, puerta, neón con el código y muro de fotos. No sabe de reglas: SistemaHub le dice qué pasa.
    /// La sala se alumbra sola en su shader; las luces de Unity que pone aquí son para los monitos y las cosas, que usan las de URP.
    /// </summary>
    internal sealed class EscenarioHub
    {
        /// <summary>Todo lo del otro hilo ya está en la GPU.</summary>
        public bool Listo { get; private set; }
        public Texture2D Atlas { get { return mat.Atlas; } }
        public bool Visible { get { return raiz.gameObject.activeSelf; } }
        /// <summary>0..1: qué tan prendida está la pista.</summary>
        public float Animo = 0.35f;
        /// <summary>0..1: cuánto se abre la puerta. La lleva SistemaHub con la cuenta para salir.</summary>
        public float Puerta;
        public float Tiempo { get { return t; } }
        public Transform Raiz { get { return raiz; } }

        readonly Transform raiz; readonly MaterialHub mat; readonly int calidad; Task<bool> obra; Task<byte[]> revelado; Pv.DecoradoHub deco; byte[][] capas; string falla;
        Material fijo; Transform bola, saco, hojaO, hojaE; readonly Transform[] vinilos = new Transform[2], cabezales = new Transform[Pv.LucesHub.Movedizas], haces = new Transform[Pv.LucesHub.Movedizas]; readonly Material[] mCab = new Material[Pv.LucesHub.Movedizas], mHaz = new Material[Pv.LucesHub.Movedizas]; Mesh mCodigo, mFotos; GameObject corona; readonly Light[] luces = new Light[Pv.LucesHub.Total];
        string codigo = "?"; Func<string, bool> tiene; bool fotosPuestas, conCorona; float t, animo = 0.35f, puerta, golpeSaco; readonly Pv.LuzDisco[] l = new Pv.LuzDisco[Pv.LucesHub.Total]; readonly Vector4[] lp = new Vector4[Pv.LucesHub.Total], lc = new Vector4[Pv.LucesHub.Total], ld = new Vector4[Pv.LucesHub.Total], gente = new Vector4[24];
        static readonly int GP = Shader.PropertyToID("_HubLuzP"), GC = Shader.PropertyToID("_HubLuzC"), GD = Shader.PropertyToID("_HubLuzD"), GGente = Shader.PropertyToID("_HubGente"), GBola = Shader.PropertyToID("_HubBola"), GT = Shader.PropertyToID("_HubTiempo"), GG = Shader.PropertyToID("_HubGolpe"), GA = Shader.PropertyToID("_HubAnimo"), GPu = Shader.PropertyToID("_HubPuerta"), GO = Shader.PropertyToID("_HubOrigen"), GTele = Shader.PropertyToID("_HubTele");

        public EscenarioHub(Transform padre, int calidad)
        {
            this.calidad = calidad; raiz = new GameObject("Candelaria por dentro").transform; raiz.SetParent(padre, false); raiz.gameObject.SetActive(false); mat = new MaterialHub();
            obra = Task.Run(() => { try { deco = new Pv.DecoradoHub(); byte[][] c = new byte[Pv.CapaHub.Total][]; for (int i = 0; i < c.Length; i++) c[i] = Pv.TexturasHub.Capa(i); capas = c; return true; } catch (Exception e) { falla = e.ToString(); return false; } });
            revelado = obra.ContinueWith(x => { try { return x.Result ? Pv.AtlasHub.Pintar(capas) : null; } catch (Exception e) { falla = e.ToString(); return null; } }, TaskScheduler.Default);
        }
        /// <summary>Llamar en cada cuadro hasta que Listo sea true. Devuelve true justo cuando termina.</summary>
        public bool Revisar()
        {
            if (Listo && revelado != null && revelado.IsCompleted) { byte[] f = revelado.Result; revelado = null; capas = null; if (f != null) mat.Fotos(f, calidad); else Debug.LogError("Las fotos del muro no salieron: " + falla); }
            if (Listo || obra == null || !obra.IsCompleted) return false; bool bien = obra.Result; obra = null; if (!bien) { Debug.LogError("La disco no se pudo armar: " + falla); return false; }
            mat.Texturas(capas, calidad); fijo = mat.Fijo("Disco"); MaterialHub.Poner(MaterialHub.Subir(deco.Fijo, "disco"), "Todo", raiz, fijo, Vector3.zero);
            bola = MaterialHub.Poner(MaterialHub.Subir(deco.Bola, "bola"), "Bola disco", raiz, fijo, MedidasHub.Bola.U()).transform; Mesh v = MaterialHub.Subir(deco.Vinilo, "vinilo"), ca = MaterialHub.Subir(deco.Cabezal, "cabezal"), ha = MaterialHub.Subir(deco.Haz, "haz"), ho = MaterialHub.Subir(deco.Hoja, "hoja"); for (int i = 0; i < 2; i++) vinilos[i] = MaterialHub.Poner(v, "Vinilo", raiz, fijo, Pv.DecoradoHub.Vinilos[i].U()).transform;
            saco = MaterialHub.Poner(MaterialHub.Subir(deco.Saco, "saco"), "Saco de combos", raiz, fijo, Pv.DecoradoHub.SacoPos.U()).transform; hojaO = MaterialHub.Poner(ho, "Hoja oeste", raiz, fijo, Pv.DecoradoHub.HojaO.U()).transform; hojaE = MaterialHub.Poner(ho, "Hoja este", raiz, fijo, Pv.DecoradoHub.HojaE.U()).transform;
            for (int i = 0; i < cabezales.Length; i++) { mCab[i] = mat.Fijo("Cabezal " + i); cabezales[i] = MaterialHub.Poner(ca, "Cabezal", raiz, mCab[i], Pv.DecoradoHub.Cabezales[i].U()).transform; mHaz[i] = mat.Haz(); if (mHaz[i] != null) { haces[i] = MaterialHub.Poner(ha, "Haz", raiz, mHaz[i], Vector3.zero).transform; haces[i].localScale = new Vector3(1.35f, 1.35f, 5.2f); } }
            mCodigo = MaterialHub.Subir(null, "codigo"); MaterialHub.Poner(mCodigo, "Neón del código", raiz, fijo, Vector3.zero); mFotos = MaterialHub.Subir(null, "fotos"); MaterialHub.Poner(mFotos, "Fotos de los finales", raiz, fijo, Vector3.zero); corona = MaterialHub.Poner(MaterialHub.Subir(Pv.DecoradoHub.Corona(), "corona"), "Corona", raiz, fijo, Vector3.zero).gameObject; corona.SetActive(conCorona);
            for (int i = 0; i < luces.Length; i++) { GameObject g = new GameObject("Luz " + i); g.transform.SetParent(raiz, false); Light x = g.AddComponent<Light>(); x.type = i < Pv.LucesHub.Fijas ? LightType.Point : LightType.Spot; x.shadows = LightShadows.None; x.spotAngle = 35f; x.innerSpotAngle = 20f; luces[i] = x; }
            deco = null; Listo = true; string k = codigo; codigo = "?"; Codigo(k == "?" ? "" : k); if (tiene != null) Fotos(tiene); return true;
        }

        public void Ver(bool si, Vector3 origen) { if (raiz.position != origen) raiz.position = origen; if (raiz.gameObject.activeSelf != si) raiz.gameObject.SetActive(si); }
        /// <summary>El código de la sala en neón; vacío lo apaga.</summary>
        public void Codigo(string c) { c = c ?? ""; if (c == codigo) return; codigo = c; if (Listo) MaterialHub.Subir(Pv.DecoradoHub.Codigo(c), "codigo", mCodigo); }
        /// <summary>Rehace el muro: a color los que tiene, en gris los que faltan.</summary>
        public void Fotos(Func<string, bool> si) { tiene = si; if (Listo) { MaterialHub.Subir(Pv.DecoradoHub.Fotos(si), "fotos", mFotos); fotosPuestas = true; } }
        public bool ConFotos { get { return fotosPuestas; } }
        public void Corona(bool si) { conCorona = si; if (corona != null && corona.activeSelf != si) corona.SetActive(si); }
        /// <summary>Alguien le pegó al saco.</summary>
        public void Pegar() { golpeSaco = 1f; }

        /// <summary>personas: todas las entidades; se sombrea a las que estén adentro. centro: el de la sala en el mundo.</summary>
        public void Cuadro(float dt, IList<EntidadVista> personas, V2 centro)
        {
            if (!Listo || !Visible) return; t += dt; animo = Mathf.MoveTowards(animo, Animo, dt * 0.7f); puerta = Mathf.MoveTowards(puerta, Puerta, dt * 0.55f); Pv.LucesHub.Llenar(t, animo, l); float g = Pv.LucesHub.Golpe(t);
            for (int i = 0; i < l.Length; i++) { Pv.LuzDisco x = l[i]; lp[i] = new Vector4(x.Pos.X, x.Pos.Y, x.Pos.Z, x.Alcance); lc[i] = new Vector4(x.Color.X, x.Color.Y, x.Color.Z, 0f); ld[i] = new Vector4(x.Dir.X, x.Dir.Y, x.Dir.Z, x.Abre); Alumbrar(luces[i], x, i >= Pv.LucesHub.Fijas); }
            for (int i = 0; i < cabezales.Length; i++) { Pv.LuzDisco x = l[Pv.LucesHub.Fijas + i]; Quaternion q = Quaternion.LookRotation(x.Dir.U()); cabezales[i].localRotation = q; V3 c = x.Color * (1f / 12f); MaterialHub.Cabezal(mCab[i], c); if (haces[i] != null) { haces[i].localRotation = q; haces[i].localPosition = x.Pos.U() + x.Dir.U() * 0.16f; MaterialHub.Cabezal(mHaz[i], c); } }
            bola.localRotation = Quaternion.Euler(0f, t * 0.35f * Mathf.Rad2Deg, 0f); for (int i = 0; i < 2; i++) vinilos[i].localRotation = Quaternion.Euler(0f, (t * 3.4f + i) * Mathf.Rad2Deg, 0f); golpeSaco = Mathf.Max(0f, golpeSaco - dt * 0.35f); saco.localRotation = Quaternion.Euler(Mathf.Sin(t * 5.2f) * (2f + 38f * golpeSaco), 0f, Mathf.Sin(t * 1.3f) * 1.5f);
            float ab = Mathf.SmoothStep(0f, 1f, puerta) * 86f; hojaO.localRotation = Quaternion.Euler(0f, -ab, 0f); hojaE.localRotation = Quaternion.Euler(0f, 180f + ab, 0f);
            int n = 0; if (personas != null) for (int i = 0; i < personas.Count && n < gente.Length; i++) { EntidadVista e = personas[i]; if (e.Clase != Clase.Monito && e.Clase != Clase.Npc || e.Es(Marca.Fantasma) || e.Es(Marca.Invisible) || !MedidasHub.Adentro(centro, e.Pos)) continue; V3 p = MedidasHub.ALocal(centro, e.Pos); bool echado = e.Pose == Estado.Durmiendo || e.Pose == Estado.Flop || e.Pose == Estado.Caido; gente[n++] = new Vector4(p.X, p.Y, p.Z, echado ? 0.72f : 0.45f); }
            for (int i = 0; i < extras.Count && n < gente.Length; i++) gente[n++] = new Vector4(extras[i].x, extras[i].y, extras[i].z, 0.45f); for (; n < gente.Length; n++) gente[n] = new Vector4(0f, -99f, 0f, 0.1f);
            Shader.SetGlobalVectorArray(GP, lp); Shader.SetGlobalVectorArray(GC, lc); Shader.SetGlobalVectorArray(GD, ld); Shader.SetGlobalVectorArray(GGente, gente); Vector3 o = raiz.position; Shader.SetGlobalVector(GO, new Vector4(o.x, o.y, o.z, 0f)); V3 b = MedidasHub.Bola; Shader.SetGlobalVector(GBola, new Vector4(b.X, b.Y, b.Z, t * 0.35f)); Shader.SetGlobalFloat(GT, t); Shader.SetGlobalFloat(GG, g); Shader.SetGlobalFloat(GA, animo); Shader.SetGlobalFloat(GPu, Puerta > 0f ? 1f : 0f); Shader.SetGlobalVector(GTele, new Vector4(Mathf.Repeat(t * 7f, 1f) < 0.5f ? 0f : Pv.AtlasHub.PasoTele, 0f, 0f, 0f));
        }
        /// <summary>Pies de los muñecos de vitrina (metros locales), para que también tengan su sombra.</summary>
        public readonly List<Vector3> extras = new List<Vector3>();
        /// <summary>La misma luz, para los monitos. URP cae con 1/d²: se sube un poco el foco y se corrige la fuerza para que a dos o tres metros alumbre igual que en el shader.</summary>
        static void Alumbrar(Light u, Pv.LuzDisco x, bool foco)
        {
            Transform q = u.transform; float f = Mathf.Max(x.Color.X, Mathf.Max(x.Color.Y, x.Color.Z)); if (f < 1e-4f) { if (u.enabled) u.enabled = false; return; } if (!u.enabled) u.enabled = true; q.localPosition = x.Pos.U() + (foco ? Vector3.zero : Vector3.up * 0.55f); if (foco) q.localRotation = Quaternion.LookRotation(x.Dir.U());
            u.color = new Color(x.Color.X / f, x.Color.Y / f, x.Color.Z / f, 1f).gamma; u.range = x.Alcance; u.intensity = f * (foco ? 1.8f : 1.5f);
        }

        // ---------- lo que se le pisa al ambiente ----------
        bool pisado; float lejos, niebla; Color cielo, medio, suelo, colorNiebla, colorSol; AmbientMode modo; Light sol; LightShadows sombra; Quaternion giroSol; float fuerzaSol;
        /// <summary>Después de todos: aquí adentro no hay luna, neblina ni noche. pista 0..1: cuánto le llega de las baldosas a quien mira.</summary>
        public void Ambiente(Camera c, float pista)
        {
            if (!Visible) { Soltar(); return; } Light s = RenderSettings.sun; if (!pisado)
            { pisado = true; lejos = c != null ? c.farClipPlane : 0f; niebla = RenderSettings.fogDensity; colorNiebla = RenderSettings.fogColor; modo = RenderSettings.ambientMode; cielo = RenderSettings.ambientSkyColor; medio = RenderSettings.ambientEquatorColor; suelo = RenderSettings.ambientGroundColor; sol = s; if (sol != null) { sombra = sol.shadows; giroSol = sol.transform.rotation; colorSol = sol.color; fuerzaSol = sol.intensity; } }
            if (c != null) c.farClipPlane = 45f; RenderSettings.fogDensity = 0.0004f; RenderSettings.fogColor = Color.black; V3 r = l[0].Color * 0.05f; Color baldosa = new Color(r.X, r.Y, r.Z) * (0.35f + 0.65f * pista);
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Gama(new Color(0.10f, 0.075f, 0.14f)); RenderSettings.ambientEquatorColor = Gama(new Color(0.12f, 0.085f, 0.15f) + baldosa * 0.6f); RenderSettings.ambientGroundColor = Gama(new Color(0.055f, 0.04f, 0.075f) + baldosa);
            if (s != null) { s.shadows = LightShadows.None; s.transform.rotation = c != null ? Quaternion.Euler(38f, c.transform.eulerAngles.y + 32f, 0f) : Quaternion.Euler(50f, 30f, 0f); s.color = new Color(1f, 0.88f, 0.92f); s.intensity = 0.42f; }          // un relleno suave que sigue a la cámara: a nadie se le pierde la cara
        }
        static Color Gama(Color c) { Color g = c.gamma; g.a = 1f; return g; }
        public void Soltar()
        {
            if (!pisado) return; pisado = false; Camera c = Juego.Yo != null ? Juego.Yo.Camara : null; if (c != null && lejos > 0f) c.farClipPlane = lejos; RenderSettings.fogDensity = niebla; RenderSettings.fogColor = colorNiebla; RenderSettings.ambientMode = modo; RenderSettings.ambientSkyColor = cielo; RenderSettings.ambientEquatorColor = medio; RenderSettings.ambientGroundColor = suelo;
            if (sol != null) { sol.shadows = sombra; sol.transform.rotation = giroSol; sol.color = colorSol; sol.intensity = fuerzaSol; } sol = null;
        }
    }
}
