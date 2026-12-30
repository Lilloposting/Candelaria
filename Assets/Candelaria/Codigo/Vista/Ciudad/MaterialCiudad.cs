using System;
using UnityEngine;
using UnityEngine.Rendering;
using Pz = Cande.Ciudad; // piezas puras del pueblo; con alias para no chocar con nombres iguales de otros modulos

namespace Cande.Vista
{
    /// <summary>Material único del pueblo, su arreglo de texturas y la subida de mallas a la GPU. Si el shader propio no está soportado cae a URP/Lit con una paleta de color.</summary>
    public sealed class MaterialCiudad
    {
        public Material Pueblo { get; private set; }
        /// <summary>El mismo shader con menos niebla, para los cerros del horizonte.</summary>
        public Material Horizonte { get; private set; }
        public bool Propio { get; private set; }
        static readonly int PDetalle = Shader.PropertyToID("_Detalle"), PNiebla = Shader.PropertyToID("_NieblaMax"), PBase = Shader.PropertyToID("_BaseMap"), PLiso = Shader.PropertyToID("_Smoothness");

        public MaterialCiudad()
        {
            Shader s = Resources.Load<Shader>("Shaders/CandeCiudad"); if (s == null) s = Shader.Find("Cande/Ciudad"); Propio = s != null && s.isSupported && SystemInfo.supports2DArrayTextures;
            if (!Propio) { Debug.LogWarning("Cande/Ciudad no está soportado: el pueblo usa URP/Lit"); s = Shader.Find("Universal Render Pipeline/Lit"); if (s == null) s = Shader.Find("Universal Render Pipeline/Simple Lit"); if (s == null) s = Shader.Find("Standard"); }
            Pueblo = new Material(s) { name = "Ciudad" }; Horizonte = new Material(s) { name = "Ciudad horizonte" };
            if (Propio) Horizonte.SetFloat(PNiebla, 0.62f); else { Texture2D p = Paleta(); foreach (Material m in new[] { Pueblo, Horizonte }) { if (m.HasProperty(PBase)) m.SetTexture(PBase, p); m.mainTexture = p; if (m.HasProperty(PLiso)) m.SetFloat(PLiso, 0.05f); } }
        }
        /// <summary>Pz.Capas en bytes RGBA, una por elemento. Llamar en el hilo principal.</summary>
        public void Texturas(byte[][] capas, int calidad)
        {
            if (!Propio || capas == null) return; int l = Pz.Texturas.Lado; Texture2DArray t = new Texture2DArray(l, l, capas.Length, TextureFormat.RGBA32, true, true) { name = "Detalle ciudad", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = calidad >= 2 ? 8 : calidad == 1 ? 4 : 1 };
            for (int i = 0; i < capas.Length; i++) t.SetPixelData(capas[i], 0, i); t.Apply(true, true); Pueblo.SetTexture(PDetalle, t); Horizonte.SetTexture(PDetalle, t);
        }

        static readonly VertexAttributeDescriptor[] Formato = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.SNorm16, 4) };
        const MeshUpdateFlags Calla = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers; static ushort[] cortos = new ushort[0];
        /// <summary>Sube la malla y suelta la copia en memoria. La malla de origen queda vacía si suelta es true.</summary>
        public Mesh Subir(Pz.Malla m, string nombre, bool suelta = true)
        {
            if (m == null || m.NI == 0) return null; if (!Propio) APaleta(m); Mesh r = new Mesh { name = nombre }; Vector3 a = new Vector3(m.Min.X, m.Min.Y, m.Min.Z), b = new Vector3(m.Max.X, m.Max.Y, m.Max.Z); Bounds caja = new Bounds((a + b) * 0.5f, b - a + Vector3.one * 0.6f);
            r.SetVertexBufferParams(m.NV, Formato); r.SetVertexBufferData(m.V, 0, 0, m.NV, 0, Calla);
            if (m.NV < 65536) { if (cortos.Length < m.NI) cortos = new ushort[Mathf.NextPowerOfTwo(m.NI)]; for (int i = 0; i < m.NI; i++) cortos[i] = (ushort)m.I[i]; r.SetIndexBufferParams(m.NI, IndexFormat.UInt16); r.SetIndexBufferData(cortos, 0, 0, m.NI, Calla); }
            else { r.SetIndexBufferParams(m.NI, IndexFormat.UInt32); r.SetIndexBufferData(m.I, 0, 0, m.NI, Calla); }
            r.subMeshCount = 1; r.SetSubMesh(0, new SubMeshDescriptor(0, m.NI, MeshTopology.Triangles) { firstVertex = 0, vertexCount = m.NV, bounds = caja }, Calla); r.bounds = caja; r.UploadMeshData(true); if (suelta) { m.V = new Pz.Vert[0]; m.I = new int[0]; } return r;
        }
        public MeshRenderer Poner(Mesh malla, string nombre, Transform padre, Material mat, ShadowCastingMode sombra)
        {
            GameObject g = new GameObject(nombre); g.transform.SetParent(padre, false); g.AddComponent<MeshFilter>().sharedMesh = malla; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = sombra; r.receiveShadows = true; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; r.allowOcclusionWhenDynamic = false; return r;
        }

        // ---------- reemplazo URP/Lit: la uv apunta al color del vértice en una paleta de 32768 colores ----------
        static void APaleta(Pz.Malla m) { for (int i = 0; i < m.NV; i++) { uint c = m.V[i].C; int r = (int)(c >> 3 & 31), g = (int)(c >> 11 & 31), b = (int)(c >> 19 & 31); m.V[i].U = (short)((r + (g & 7) * 32 + 0.5f) / 256f * 32767f); m.V[i].V = (short)(((g >> 3) + b * 4 + 0.5f) / 128f * 32767f); } }
        static Texture2D Paleta() { Texture2D t = new Texture2D(256, 128, TextureFormat.RGBA32, false, false) { name = "Paleta ciudad", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; Color32[] p = new Color32[256 * 128]; for (int g = 0; g < 32; g++) for (int b = 0; b < 32; b++) for (int r = 0; r < 32; r++) p[((g >> 3) + b * 4) * 256 + r + (g & 7) * 32] = new Color32((byte)(r * 255 / 31), (byte)(g * 255 / 31), (byte)(b * 255 / 31), 255); t.SetPixels32(p); t.Apply(false, true); return t; }
    }
}
