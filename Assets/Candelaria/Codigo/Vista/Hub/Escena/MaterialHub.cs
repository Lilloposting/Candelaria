using System;
using UnityEngine;
using UnityEngine.Rendering;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>Shaders, texturas y subida de mallas de la disco. Si los shaders propios no andan, cae a URP/Lit de un color: se ve feo pero se ve.</summary>
    internal sealed class MaterialHub
    {
        public readonly bool Propio; public Texture2D Atlas { get; private set; } Texture2DArray capas; readonly Shader fijo, haz; static readonly int PCapas = Shader.PropertyToID("_Capas"), PAtlas = Shader.PropertyToID("_Atlas"), PCab = Shader.PropertyToID("_HubCabezal");
        public MaterialHub()
        {
            fijo = Resources.Load<Shader>("Shaders/CandeHub"); if (fijo == null) fijo = Shader.Find("Cande/Hub"); haz = Resources.Load<Shader>("Shaders/CandeHubHaz"); if (haz == null) haz = Shader.Find("Cande/HubHaz"); Propio = fijo != null && fijo.isSupported && SystemInfo.supports2DArrayTextures; if (haz != null && !haz.isSupported) haz = null;
            if (!Propio) { Debug.LogWarning("Cande/Hub no está soportado: la disco usa URP/Lit"); fijo = Shader.Find("Universal Render Pipeline/Lit"); if (fijo == null) fijo = Shader.Find("Universal Render Pipeline/Simple Lit"); if (fijo == null) fijo = Shader.Find("Standard"); }
        }
        readonly System.Collections.Generic.List<Material> conAtlas = new System.Collections.Generic.List<Material>();
        /// <summary>En el hilo principal, con los bytes que pintó el otro hilo. Las fotos demoran más que lo demás: llegan aparte y se ponen en los materiales ya hechos.</summary>
        public void Fotos(byte[] atlas, int calidad)
        {
            Atlas = new Texture2D(Pv.AtlasHub.Ancho, Pv.AtlasHub.Alto, TextureFormat.RGBA32, true, false) { name = "Fotos de la disco", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = calidad >= 2 ? 8 : calidad == 1 ? 4 : 1 }; Atlas.SetPixelData(atlas, 0); Atlas.Apply(true, true); foreach (Material m in conAtlas) if (m != null) m.SetTexture(PAtlas, Atlas);
        }
        public void Texturas(byte[][] detalle, int calidad)
        {
            int lado = Pv.TexturasHub.Lado; if (!Propio) return; capas = new Texture2DArray(lado, lado, detalle.Length, TextureFormat.RGBA32, true, true) { name = "Detalle de la disco", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = calidad >= 2 ? 8 : calidad == 1 ? 4 : 1 }; for (int i = 0; i < detalle.Length; i++) capas.SetPixelData(detalle[i], 0, i); capas.Apply(true, true);
        }
        public Material Fijo(string nombre) { Material m = new Material(fijo) { name = nombre }; if (!Propio) { m.color = new Color(0.4f, 0.36f, 0.45f); return m; } m.SetTexture(PCapas, capas); if (Atlas != null) m.SetTexture(PAtlas, Atlas); conAtlas.Add(m); return m; }
        public Material Haz() { return haz != null ? new Material(haz) { name = "Haz", renderQueue = (int)RenderQueue.Transparent + 6 } : null; }
        public static void Cabezal(Material m, V3 lineal) { if (m != null) m.SetVector(PCab, new Vector4(lineal.X, lineal.Y, lineal.Z, 1f)); }

        static readonly VertexAttributeDescriptor[] Formato = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4) };
        const MeshUpdateFlags Calla = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        /// <summary>Sube la malla. cual = la que ya existe, para cambiarle el contenido (neón del código, fotos).</summary>
        public static Mesh Subir(Pv.MallaHub m, string nombre, Mesh cual = null)
        {
            Mesh r = cual != null ? cual : new Mesh { name = nombre }; r.Clear(); if (m == null || m.Ni == 0) return r; Vector3 a = Vector3.one * 1e9f, b = -a; for (int i = 0; i < m.Nv; i++) { Vector3 p = new Vector3(m.V[i].X, m.V[i].Y, m.V[i].Z); a = Vector3.Min(a, p); b = Vector3.Max(b, p); } Bounds caja = new Bounds((a + b) * 0.5f, b - a + Vector3.one * 0.2f);
            r.SetVertexBufferParams(m.Nv, Formato); r.SetVertexBufferData(m.V, 0, 0, m.Nv, 0, Calla); r.SetIndexBufferParams(m.Ni, IndexFormat.UInt32); r.SetIndexBufferData(m.I, 0, 0, m.Ni, Calla); r.subMeshCount = 1; r.SetSubMesh(0, new SubMeshDescriptor(0, m.Ni, MeshTopology.Triangles) { firstVertex = 0, vertexCount = m.Nv, bounds = caja }, Calla); r.bounds = caja; return r;
        }
        public static MeshRenderer Poner(Mesh malla, string nombre, Transform padre, Material mat, Vector3 donde)
        { GameObject g = new GameObject(nombre); g.transform.SetParent(padre, false); g.transform.localPosition = donde; g.AddComponent<MeshFilter>().sharedMesh = malla; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; return r; }
    }
}
