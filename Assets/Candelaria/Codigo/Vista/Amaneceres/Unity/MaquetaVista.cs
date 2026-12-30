using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Am = Cande.Amanecer;

namespace Cande.Vista
{
    /// <summary>Una Escena puesta en Unity: mallas, piezas que se mueven y las variables de luz del shader. Se arma y se bota entera.</summary>
    internal sealed class MaquetaVista
    {
        static readonly VertexAttributeDescriptor[] Forma =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4)
        };
        static readonly int IdBase = Shader.PropertyToID("_AmaBase"), IdSolDir = Shader.PropertyToID("_AmaSolDir"), IdSolCol = Shader.PropertyToID("_AmaSolCol"), IdVen = Shader.PropertyToID("_AmaVen"), IdVenB = Shader.PropertyToID("_AmaVenB"), IdVenC = Shader.PropertyToID("_AmaVenC"), IdCielo = Shader.PropertyToID("_AmaCielo"), IdPiso = Shader.PropertyToID("_AmaPiso"), IdReloj = Shader.PropertyToID("_AmaReloj");
        static readonly int[] IdLuz = { Shader.PropertyToID("_AmaLuz0"), Shader.PropertyToID("_AmaLuz1"), Shader.PropertyToID("_AmaLuz2") }, IdLuzC = { Shader.PropertyToID("_AmaLuzC0"), Shader.PropertyToID("_AmaLuzC1"), Shader.PropertyToID("_AmaLuzC2") };

        public readonly Am.Escena E; readonly GameObject raiz; readonly Vector3 donde; readonly List<Mesh> mallas = new List<Mesh>(); readonly List<Transform> piezas = new List<Transform>(); readonly List<MeshRenderer> dibujos = new List<MeshRenderer>();

        public MaquetaVista(Am.Escena e, Vector3 sitio, int capa, Material solido, Material haz, Transform padre)
        {
            E = e; donde = sitio; raiz = new GameObject("Maqueta " + e.De.Id); raiz.layer = capa; raiz.transform.SetParent(padre, false); raiz.transform.position = sitio;
            Pieza("Fondo", e.Fondo, solido, capa, true); Pieza("Fijo", e.Fijo, solido, capa, true); foreach (Am.Pieza p in e.Fijo.Piezas) { MeshRenderer r = Pieza(p.Anim, p.Malla, solido, capa, false); dibujos.Add(r); piezas.Add(r.transform); } Pieza("Haz", e.Haz, haz, capa, true);
            Am.LuzEscena z = e.Luz; Shader.SetGlobalVector(IdBase, sitio); Pon(IdSolDir, z.SolDir); Pon(IdSolCol, z.SolCol); Pon(IdVen, z.Ven); Pon(IdVenB, z.VenB); Pon(IdVenC, z.VenC); Pon(IdCielo, z.Cielo); Pon(IdPiso, z.Piso); for (int i = 0; i < 3; i++) { Pon(IdLuz[i], z.Luz[i]); Pon(IdLuzC[i], z.LuzC[i]); }
        }
        static void Pon(int id, float[] f) { Shader.SetGlobalVector(id, new Vector4(f[0], f.Length > 1 ? f[1] : 0f, f.Length > 2 ? f[2] : 0f, f.Length > 3 ? f[3] : 0f)); }

        MeshRenderer Pieza(string nombre, Am.Barro b, Material m, int capa, bool quieta)
        {
            GameObject g = new GameObject(nombre); g.layer = capa; g.transform.SetParent(raiz.transform, false); MeshFilter f = g.AddComponent<MeshFilter>(); MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
            if (b.Nv == 0 || b.Ni == 0) { r.enabled = false; return r; } const MeshUpdateFlags nada = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
            Mesh k = new Mesh { name = nombre }; k.hideFlags = HideFlags.DontSave; k.SetVertexBufferParams(b.Nv, Forma); k.SetVertexBufferData(b.V, 0, 0, b.Nv, 0, nada); k.SetIndexBufferParams(b.Ni, IndexFormat.UInt32); k.SetIndexBufferData(b.I, 0, 0, b.Ni, nada); k.subMeshCount = 1; k.SetSubMesh(0, new SubMeshDescriptor(0, b.Ni), nada);
            k.bounds = new Bounds(Vector3.zero, Vector3.one * (quieta ? 110f : 6f)); k.UploadMeshData(true); f.sharedMesh = k; mallas.Add(k); return r;
        }

        /// <summary>t: segundos de escena. k: 0..1.</summary>
        public void Mover(float t, float k)
        {
            float giro = E.Giro(k); List<Am.Pieza> l = E.Fijo.Piezas; for (int i = 0; i < l.Count; i++)
            {
                bool ve = l[i].Visible(k); if (dibujos[i].enabled != ve) dibujos[i].enabled = ve; if (!ve) continue;
                Am.Marco m = l[i].En(t, giro); Vector3 x = m.X.U(), y = m.Y.U(), z = m.Z.U(); Transform a = piezas[i]; a.localPosition = m.O.U(); if (z.sqrMagnitude > 1e-12f && y.sqrMagnitude > 1e-12f) a.localRotation = Quaternion.LookRotation(z, y); a.localScale = new Vector3(x.magnitude, y.magnitude, z.magnitude);
            }
            Shader.SetGlobalVector(IdReloj, new Vector4(t, k, 1f, 0f));
        }
        /// <summary>Pone la cámara. corre: metros que se corre la maqueta a la derecha para dejarle espacio al título.</summary>
        public void Camara(Camera c, float k, float corre)
        {
            V3 ojo, meta; float fov; E.Camara(k, corre, out ojo, out meta, out fov); c.transform.position = donde + ojo.U(); c.transform.rotation = Quaternion.LookRotation(meta.U() - ojo.U(), Vector3.up);
            // en pantallas más cuadradas se abre el campo para que la maqueta quepa igual a lo ancho
            float angosto = Mathf.Max(1f, 16f / 9f / Mathf.Max(0.5f, c.aspect)); c.fieldOfView = 2f * Mathf.Atan(Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * angosto) * Mathf.Rad2Deg;
        }
        public void Botar() { if (raiz != null) Object.Destroy(raiz); foreach (Mesh m in mallas) if (m != null) Object.Destroy(m); mallas.Clear(); }
    }
}
