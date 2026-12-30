using System;
using UnityEngine;
using UnityEngine.Rendering;
using Pz = Cande.Interiores; // piezas puras; con alias para no chocar con nombres de otros módulos

namespace Cande.Vista
{
    /// <summary>Texturas compartidas, un material por local y la subida de mallas. Si los shaders propios no están, cae a URP/Lit de un color.</summary>
    public sealed class MaterialInterior
    {
        public bool Propio { get; private set; } readonly Shader fijo, aire; Texture2DArray detalle, laminas;
        static readonly int PDet = Shader.PropertyToID("_Detalle"), PLam = Shader.PropertyToID("_Laminas"), PMapa = Shader.PropertyToID("_MapaLuz"), POri = Shader.PropertyToID("_Origen"), PTin = Shader.PropertyToID("_Tinte"), PB = Shader.PropertyToID("_ColorB"), PMoj = Shader.PropertyToID("_Mojado"), PBri = Shader.PropertyToID("_Brillos"), PPan = Shader.PropertyToID("_Paneles"), PPanC = Shader.PropertyToID("_PanelesColor");
        public MaterialInterior()
        {
            fijo = Resources.Load<Shader>("Shaders/CandeInterior"); if (fijo == null) fijo = Shader.Find("Cande/Interior"); aire = Resources.Load<Shader>("Shaders/CandeInteriorAire"); if (aire == null) aire = Shader.Find("Cande/InteriorAire"); Propio = fijo != null && fijo.isSupported && SystemInfo.supports2DArrayTextures;
            if (!Propio) { Debug.LogWarning("Cande/Interior no está soportado: los locales usan URP/Lit"); fijo = Shader.Find("Universal Render Pipeline/Lit"); if (fijo == null) fijo = Shader.Find("Universal Render Pipeline/Simple Lit"); if (fijo == null) fijo = Shader.Find("Standard"); }
        }
        /// <summary>En el hilo principal, con los bytes que armó el otro hilo.</summary>
        public void Texturas(byte[][] capas, byte[][] hojas, int calidad)
        {
            if (!Propio) return; detalle = Arreglo(capas, Pz.CapaI.Lado, true, calidad, "Detalle interiores", TextureWrapMode.Repeat); laminas = Arreglo(hojas, Pz.LaminasI.Lado, false, calidad, "Laminas interiores", TextureWrapMode.Clamp);
        }
        static Texture2DArray Arreglo(byte[][] b, int lado, bool lineal, int calidad, string n, TextureWrapMode modo)
        { Texture2DArray t = new Texture2DArray(lado, lado, b.Length, TextureFormat.RGBA32, true, lineal) { name = n, wrapMode = modo, filterMode = FilterMode.Trilinear, anisoLevel = calidad >= 2 ? 8 : calidad == 1 ? 4 : 1 }; for (int i = 0; i < b.Length; i++) t.SetPixelData(b[i], 0, i); t.Apply(true, true); return t; }

        public Material Fijo(Pz.DecoradoI d, Texture2D mapa) { Material m = new Material(fijo) { name = "Interior " + d.Pl.Id }; if (!Propio) { m.color = Color.gray; return m; } m.SetTexture(PDet, detalle); m.SetTexture(PLam, laminas); m.SetTexture(PMapa, mapa); Datos(m, d); return m; }
        public Material Aire(Pz.DecoradoI d) { if (aire == null || !aire.isSupported) return null; Material m = new Material(aire) { name = "Aire", renderQueue = (int)RenderQueue.Transparent + 5 }; if (d != null) Datos(m, d); return m; }
        void Datos(Material m, Pz.DecoradoI d)
        {
            Color c = Lin(d.Tinte) * d.Exposicion; c.a = 1f; m.SetVector(PTin, c); m.SetVector(PB, Lin(d.ColorB) * d.FuerzaB); m.SetVector(PBri, new Vector4(2.4f * d.Brillo, 1.5f, 0f, 0f)); ZonaInterior z; m.SetVector(PMoj, d.Pl.Zona("trapeado", out z) ? new Vector4(z.X0, z.Z0, z.X1, z.Z1) : new Vector4(1f, 1f, -1f, -1f));
            Vector4[] a = new Vector4[16], b = new Vector4[16]; for (int i = 0; i < 16; i++) { a[i] = new Vector4(0f, 0f, -9f, -9f); if (i >= d.Reflejos.Count) continue; float[] r = d.Reflejos[i]; a[i] = new Vector4(r[0], r[1], r[2], r[3]); b[i] = new Vector4(r[4], r[5], r[6], 0f); } m.SetVectorArray(PPan, a); m.SetVectorArray(PPanC, b);
        }
        public static Color Lin(uint rgb) { float r, g, b; Pz.FocoI.Lineal(rgb, out r, out g, out b); return new Color(r, g, b, 1f); }
        public static void Origen(Material m, Vector3 p, float alto) { if (m != null) m.SetVector(POri, new Vector4(p.x, p.y, p.z, alto)); }
        public static void ColorB(Material m, Color lineal) { if (m != null) m.SetVector(PB, lineal); }
        public static void Mojado(Material m, Vector4 r) { if (m != null) m.SetVector(PMoj, r); }
        public static Texture2D Mapa(Pz.LuzGuardada l) { Texture2D t = new Texture2D(l.Ancho, l.Alto, TextureFormat.RGBA32, false, true) { name = "Luz cocinada", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; t.LoadRawTextureData(l.Mapa); t.Apply(false, true); return t; }

        static readonly VertexAttributeDescriptor[] Formato =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm16, 2), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float16, 4)
        };
        const MeshUpdateFlags Calla = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        public static Mesh Subir(Pz.MallaI m, string nombre)
        {
            if (m == null || m.Ni == 0) return null; Mesh r = new Mesh { name = nombre }; Vector3 a = Vector3.one * 1e9f, b = -a; for (int i = 0; i < m.Nv; i++) { Vector3 p = new Vector3(m.V[i].X, m.V[i].Y, m.V[i].Z); a = Vector3.Min(a, p); b = Vector3.Max(b, p); } Bounds caja = new Bounds((a + b) * 0.5f, b - a + Vector3.one * 2f);
            r.SetVertexBufferParams(m.Nv, Formato); r.SetVertexBufferData(m.V, 0, 0, m.Nv, 0, Calla); r.SetIndexBufferParams(m.Ni, IndexFormat.UInt32); r.SetIndexBufferData(m.I, 0, 0, m.Ni, Calla); r.subMeshCount = 1; r.SetSubMesh(0, new SubMeshDescriptor(0, m.Ni, MeshTopology.Triangles) { firstVertex = 0, vertexCount = m.Nv, bounds = caja }, Calla); r.bounds = caja; r.UploadMeshData(true); return r;
        }
        public static MeshRenderer Poner(Mesh malla, string nombre, Transform padre, Material mat)
        { GameObject g = new GameObject(nombre); g.transform.SetParent(padre, false); g.AddComponent<MeshFilter>().sharedMesh = malla; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; r.allowOcclusionWhenDynamic = false; return r; }
    }
}
