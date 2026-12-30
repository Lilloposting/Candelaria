using UnityEngine;
using UnityEngine.Rendering;

namespace Cande.Vista
{
    /// <summary>Sube a la tarjeta lo que arma LoteQuads en cada cuadro. Una malla, un material, una llamada de dibujo.</summary>
    internal sealed class MallaViva
    {
        const MeshUpdateFlags Rapido = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
        readonly Mesh malla; readonly LoteQuads q; readonly MeshRenderer r; static readonly Bounds Todo = new Bounds(Vector3.zero, Vector3.one * 20000f);
        public MallaViva(string nombre, Transform padre, LoteQuads quads, int orden)
        {
            q = quads; GameObject g = new GameObject(nombre); g.transform.SetParent(padre, false); malla = new Mesh { name = nombre }; malla.MarkDynamic();
            malla.SetVertexBufferParams(q.Max * 4, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4));
            malla.SetIndexBufferParams(q.Max * 6, IndexFormat.UInt16); malla.SetIndexBufferData(LoteQuads.Indices(q.Max), 0, 0, q.Max * 6, Rapido); malla.subMeshCount = 1; Tramo(0); malla.bounds = Todo;
            g.AddComponent<MeshFilter>().sharedMesh = malla; r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = RecursosAmbiente.Particulas; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; r.sortingOrder = orden; r.enabled = false;
        }
        void Tramo(int n) { SubMeshDescriptor d = new SubMeshDescriptor(0, n * 6, MeshTopology.Triangles); d.bounds = Todo; d.firstVertex = 0; d.vertexCount = n * 4; malla.SetSubMesh(0, d, Rapido); }
        public void Subir() { bool hay = q.N > 0; if (r.enabled != hay) r.enabled = hay; if (!hay) return; malla.SetVertexBufferData(q.Vs, 0, 0, q.N * 4, 0, Rapido); Tramo(q.N); }
        public void Apagar() { if (r.enabled) r.enabled = false; }
    }

    /// <summary>Shaders, texturas y materiales del ambiente. Todo sale de Resources/Shaders o se genera; si algo no está soportado hay un reemplazo.</summary>
    internal static class RecursosAmbiente
    {
        static Material particulas; static Texture2D atlas;
        public static Shader Buscar(string archivo, string nombre) { Shader s = Resources.Load<Shader>("Shaders/" + archivo); if (s == null) s = Shader.Find(nombre); return s != null && s.isSupported ? s : null; }
        public static Texture2D Textura(string nombre, byte[] datos, int ancho, int alto, bool mips, TextureWrapMode borde) { Texture2D t = new Texture2D(ancho, alto, TextureFormat.RGBA32, mips, true) { name = nombre, wrapMode = borde, filterMode = FilterMode.Bilinear }; t.SetPixelData(datos, 0); t.Apply(mips, true); return t; }
        public static Material Particulas
        {
            get
            {
                if (particulas != null) return particulas; if (atlas == null) atlas = Textura("Atlas efectos", AtlasEfectos.Crear(), AtlasEfectos.Lado * AtlasEfectos.Pixeles, AtlasEfectos.Lado * AtlasEfectos.Pixeles, true, TextureWrapMode.Clamp);
                Shader s = Buscar("CandeParticula", "Cande/Particula"); if (s != null) { particulas = new Material(s) { name = "Efectos" }; particulas.SetTexture("_Atlas", atlas); }
                else { Debug.LogWarning("Cande/Particula no está soportado; se usa Sprites/Default"); particulas = new Material(Shader.Find("Sprites/Default")) { name = "Efectos", mainTexture = atlas }; }
                return particulas;
            }
        }
        public static Vector4 Lin(TinteAire t, float w = 1f) { TinteAire l = t.Lineal; return new Vector4(l.R, l.G, l.B, w); }
        public static Color C(TinteAire t) { return new Color(t.R, t.G, t.B, 1f); }
        public static TinteAire T(Color c) { return new TinteAire(c.r, c.g, c.b); }
    }
}
