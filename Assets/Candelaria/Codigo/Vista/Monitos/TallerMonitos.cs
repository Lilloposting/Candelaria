using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cande.Puro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cande.Vista
{
    /// <summary>Pasa las mallas puras a Unity, arma los materiales y guarda todo para no repetirlo.</summary>
    internal sealed class TallerMonitos
    {
        public enum Aspecto { Normal = 0, Invisible = 1, Fantasma = 2, Mojado = 3 }
        
        /// <summary>false si los shaders propios no corren en esta maquina: se usa URP/Lit con una paleta de los mismos colores.</summary>
        public bool Propio { get; private set; }
        public Material Haz, Burbuja, Cono;
        Shader sLiso, sPelo, sHaz; Texture2D atlas, mechones; readonly Dictionary<int, Material[]> juegos = new Dictionary<int, Material[]>(); Material reserva; Paleta paleta;
        static readonly int PTinte = Shader.PropertyToID("_Tinte"), PCapa = Shader.PropertyToID("_Capa"), PInflar = Shader.PropertyToID("_Inflar"), PMojado = Shader.PropertyToID("_Mojado"), PFresnel = Shader.PropertyToID("_Fresnel"), PBrillo = Shader.PropertyToID("_Brillo"), PLargo = Shader.PropertyToID("_LargoPelo"), PAtlas = Shader.PropertyToID("_AtlasMonitos"), PMechones = Shader.PropertyToID("_Mechones");
        public static readonly int PInercia = Shader.PropertyToID("_Inercia");

        public TallerMonitos()
        {
            sLiso = Resources.Load<Shader>("Shaders/CandeMonitoLiso"); sPelo = Resources.Load<Shader>("Shaders/CandeMonitoPelo"); sHaz = Resources.Load<Shader>("Shaders/CandeMonitoHaz");
            Propio = sLiso != null && sPelo != null && sLiso.isSupported && sPelo.isSupported; if (!Propio) Debug.LogWarning("Monitos: los shaders propios no corren aqui, se usa URP/Lit sin pelaje");
            atlas = Textura("AtlasMonitos", Atlas.Pintar(), Atlas.Lado, false, false); mechones = Textura("Mechones", TexturaPelo.Pintar(), TexturaPelo.Lado, true, true);
            if (sHaz != null && sHaz.isSupported) { Haz = new Material(sHaz) { name = "Haz" }; Burbuja = new Material(sHaz) { name = "Burbuja" }; Burbuja.SetFloat(PFresnel, 1f); Cono = new Material(sHaz) { name = "ConoLuz" }; Cono.SetFloat(PFresnel, -1f); }
            if (!Propio) { paleta = new Paleta(); Shader lit = Shader.Find("Universal Render Pipeline/Lit"); if (lit == null) lit = Shader.Find("Universal Render Pipeline/Simple Lit"); if (lit == null) lit = Shader.Find("Sprites/Default"); reserva = new Material(lit) { name = "MonitoReserva" }; if (reserva.HasProperty("_BaseMap")) reserva.SetTexture("_BaseMap", paleta.Textura); else reserva.mainTexture = paleta.Textura; if (reserva.HasProperty("_Smoothness")) reserva.SetFloat("_Smoothness", 0.05f); }
        }
        static Texture2D Textura(string nombre, byte[] px, int lado, bool repite, bool lineal)
        {
            Texture2D t = new Texture2D(lado, lado, TextureFormat.RGBA32, true, lineal) { name = nombre, wrapMode = repite ? TextureWrapMode.Repeat : TextureWrapMode.Clamp, filterMode = repite ? FilterMode.Bilinear : FilterMode.Trilinear, anisoLevel = 2 };
            Color32[] c = new Color32[lado * lado]; for (int i = 0; i < c.Length; i++) c[i] = new Color32(px[i * 4], px[i * 4 + 1], px[i * 4 + 2], px[i * 4 + 3]); t.SetPixels32(c); t.Apply(true, true); return t;
        }

        // ---------- materiales ----------
        /// <summary>[liso, piel, capa 1 .. capa n]. Compartidos entre todos los cuerpos con el mismo aspecto y cantidad de capas.</summary>
        public Material[] Juego(Aspecto a, int capas)
        {
            if (!Propio) capas = 0; int k = (int)a * 100 + capas; Material[] m; if (juegos.TryGetValue(k, out m)) return m;
            m = Propio ? NuevoJuego(a, capas) : new[] { reserva, reserva }; juegos[k] = m; return m;
        }
        public Material[] NuevoJuego(Aspecto a, int capas)
        {
            Material[] m = new Material[2 + capas]; m[0] = new Material(sLiso) { name = "Liso" }; m[0].SetTexture(PAtlas, atlas); for (int i = 0; i <= capas; i++)
            {
                Material p = new Material(sPelo) { name = "Pelo" + i }; p.SetTexture(PMechones, mechones); p.SetFloat(PCapa, capas == 0 ? 0f : i / (float)capas); p.SetFloat(PInflar, capas == 0 ? 0.55f : 0f); p.SetFloat(PLargo, Cuerpo3.PeloMax); p.renderQueue = 2450; if (i > 0) p.SetShaderPassEnabled("ShadowCaster", false); m[1 + i] = p;
            }
            for (int i = 0; i < m.Length; i++) { m[i].SetColor(PTinte, a == Aspecto.Invisible ? new Color(0.75f, 0.9f, 1f, 0.30f) : a == Aspecto.Fantasma ? new Color(0.80f, 0.95f, 1.15f, 0.50f) : Color.white); m[i].SetFloat(PMojado, a == Aspecto.Mojado ? 1f : 0f); m[i].SetFloat(PBrillo, a == Aspecto.Fantasma ? 1.6f : 1f); m[i].SetVector(PInercia, new Vector4(0f, 0f, 0f, 0.012f)); }
            return m;
        }
        public Material Solido { get { return Juego(Aspecto.Normal, 0)[0]; } }

        // ---------- mallas ----------
        static readonly List<Vector3> v3 = new List<Vector3>(16384), n3 = new List<Vector3>(16384); static readonly List<Vector4> t4 = new List<Vector4>(16384), u4 = new List<Vector4>(16384); static readonly List<Color32> c4 = new List<Color32>(16384);
        static byte B(float v) { return (byte)Mathf.Clamp((int)(v * 255f + 0.5f), 0, 255); }

        /// <summary>Sube la malla. Con huesos queda lista para SkinnedMeshRenderer y siempre con dos submallas, [liso, pelo].
        /// Las capas no necesitan submallas propias: a los materiales que sobran Unity les dibuja otra vez la ultima, o sea el pelo. (Con indices compartidos entre submallas 6000.7 avisa que lo va a prohibir.)</summary>
        public Mesh Subir(Malla m, string nombre, V3[] huesos)
        {
            Mesh me = new Mesh { name = nombre }; int n = m.Vertices; v3.Clear(); n3.Clear(); t4.Clear(); u4.Clear(); c4.Clear(); bool pal = paleta != null;
            for (int i = 0; i < n; i++)
            {
                V3 p = m.P[i], q = m.N[i], t = m.Tan[i]; Tinte c = m.C[i]; UV4 u = m.U[i]; v3.Add(new Vector3(p.X, p.Y, p.Z)); n3.Add(new Vector3(q.X, q.Y, q.Z)); t4.Add(new Vector4(t.X, t.Y, t.Z, 1f)); c4.Add(new Color32(B(c.R), B(c.G), B(c.B), B(c.A)));
                if (pal) { Vector2 w = paleta.Celda(c); u4.Add(new Vector4(w.x, w.y, 0f, 0f)); } else u4.Add(new Vector4(u.U, u.V, u.S, u.T));
            }
            me.SetVertices(v3); me.SetNormals(n3); me.SetTangents(t4); me.SetColors(c4); me.SetUVs(0, u4); if (pal) paleta.Aplicar();
            if (huesos != null)
            {
                BoneWeight[] bw = new BoneWeight[n]; for (int i = 0; i < n; i++) { float c = m.W2[i], a = m.W[i] * (1f - c); Ordenar(m.B0[i], a, m.B1[i], 1f - c - a, m.B2[i], c, ref bw[i]); } me.boneWeights = bw;
                Matrix4x4[] bp = new Matrix4x4[huesos.Length]; for (int i = 0; i < bp.Length; i++) bp[i] = Matrix4x4.Translate(new Vector3(-huesos[i].X, -huesos[i].Y, -huesos[i].Z)); me.bindposes = bp;
            }
            int nl = m.Liso.Count, np = m.Pelo.Count; int[] idx = new int[nl + np]; m.Liso.CopyTo(idx, 0); m.Pelo.CopyTo(idx, nl); bool chico = n < 65000; me.SetIndexBufferParams(idx.Length, chico ? IndexFormat.UInt16 : IndexFormat.UInt32);
            if (chico) { ushort[] s = new ushort[idx.Length]; for (int i = 0; i < s.Length; i++) s[i] = (ushort)idx[i]; me.SetIndexBufferData(s, 0, 0, s.Length); } else me.SetIndexBufferData(idx, 0, 0, idx.Length);
            bool dos = np > 0 || huesos != null; me.subMeshCount = dos ? 2 : 1; me.SetSubMesh(0, new SubMeshDescriptor(0, nl)); if (dos) me.SetSubMesh(1, new SubMeshDescriptor(nl, np)); me.RecalculateBounds(); return me;
        }
        /// <summary>Unity espera los pesos de mayor a menor.</summary>
        static void Ordenar(int a, float wa, int b, float wb, int c, float wc, ref BoneWeight w)
        {
            if (wb > wa) { int i = a; a = b; b = i; float f = wa; wa = wb; wb = f; } if (wc > wa) { int i = a; a = c; c = i; float f = wa; wa = wc; wc = f; } if (wc > wb) { int i = b; b = c; c = i; float f = wb; wb = wc; wc = f; }
            float s = wa + wb + wc; if (s < 1e-5f) { wa = 1f; s = 1f; } w.boneIndex0 = a; w.weight0 = wa / s; w.boneIndex1 = b; w.weight1 = wb / s; w.boneIndex2 = c; w.weight2 = wc / s; w.boneIndex3 = 0; w.weight3 = 0f;
        }

        readonly Dictionary<long, Mesh> sueltas = new Dictionary<long, Mesh>();
        public Mesh MallaItem(string clave) { return Suelta(1000 + (long)(uint)G.Semilla(clave) * 100000L, clave, () => { Malla m = new Malla(); Utiles.Dibujar(m, clave); return m; }); }
        public Mesh MallaObjeto(int tipo, int variante)
        {   // solo algunos cambian de forma con la variante; los demas comparten malla
            TipoObjeto o = (TipoObjeto)tipo; bool cosa = o == TipoObjeto.Item || o == TipoObjeto.Proyectil && variante > 1; if (!cosa) variante = o == TipoObjeto.Torta ? Mathf.Clamp(variante, 0, 3) : o == TipoObjeto.Vela ? Mathf.Min(variante, 1) : tipo == Utiles.OMesa ? variante % 4 : tipo == Utiles.OUtileria ? Mathf.Min(variante, Utiles.Utilerias) : 0; string id = cosa && SistemaMonitos.ItemDeVariante != null ? SistemaMonitos.ItemDeVariante(variante) : null; return Suelta(tipo * 256 + variante, "objeto" + tipo, () => Utiles.Objeto(tipo, variante, string.IsNullOrEmpty(id) ? null : id));
        }
        public Mesh MallaAuto(int tipo, int v) { return Suelta(50000 + tipo * 64 + (v & 63), "auto" + tipo, () => { Malla m = new Malla(); Coches.Carroceria(m, tipo, v & 63); return m; }); }
        public Mesh MallaRueda(int tipo) { return Suelta(60000 + tipo, "rueda" + tipo, () => { Malla m = new Malla(); Coches.Rueda(m, tipo, new V3(0f, 0f, 0f)); return m; }); }
        public Mesh MallaVidrio(int tipo) { return Suelta(61000 + tipo, "vidrio" + tipo, () => { Malla m = new Malla(); Coches.Vidrios(m, tipo); return m; }); }
        /// <summary>Mancha redonda y suave que va en el suelo debajo de cuerpos y autos. Los faroles del pueblo no son luces de verdad y no botan sombra: sin esto parece que flotan.</summary>
        public Mesh MallaSombra() { return Forma("sombra", m => { m.Liza(new Tinte(0f, 0f, 0f), 0); m.Pintar = (p, n) => { float q = Mate.Uno(1f - (p.X * p.X + p.Z * p.Z)); return new Tinte(0f, 0f, 0f, 0.62f * q * q); }; m.Torno(20, 0.001f, 0f, 0.25f, 0f, 0.45f, 0f, 0.65f, 0f, 0.85f, 0f, 1f, 0f); }); }
        public Mesh Forma(string nombre, Action<Malla> dibujar) { return Suelta(70000 + (long)(uint)G.Semilla(nombre) * 100000L, nombre, () => { Malla m = new Malla(); dibujar(m); return m; }); }
        Mesh Suelta(long k, string nombre, Func<Malla> f)
        {
            Mesh me; if (sueltas.TryGetValue(k, out me)) return me; Malla m; try { m = f(); if (m.Vertices == 0) { m = new Malla(); Utiles.Paquete(m, 0.3f, 0.3f, 0.3f); } } catch (Exception e) { Debug.LogException(e); m = new Malla(); Utiles.Paquete(m, 0.3f, 0.3f, 0.3f); }
            me = Subir(m, nombre, null); sueltas[k] = me; return me;
        }

        // ---------- moldes de cuerpos ----------
        readonly Dictionary<long, MoldeCuerpo> moldes = new Dictionary<long, MoldeCuerpo>();
        /// <summary>El molde se arma en otro hilo; la primera vez puede tardar unos cuadros en tener malla.</summary>
        public MoldeCuerpo Molde(Clase clase, int modelo, Catalogo f, Tinte prenda, int mio)
        {
            FichaNpc fn = clase == Clase.Npc && modelo >= 0 && modelo < f.Npcs.Count ? f.Npcs[modelo] : null; bool ex = fn != null && fn.Id == "la_ex"; long k = (long)clase * 100000L + modelo + (ex ? 1000000L * (mio + 2) : 0L);
            MoldeCuerpo m; if (moldes.TryGetValue(k, out m)) return m; Rasgos r;
            try { r = clase == Clase.Monito && modelo >= 0 && modelo < f.Jugables.Count ? Rasgos.De(f.Jugables[modelo]) : fn != null ? Rasgos.De(fn) : Rasgos.Cualquiera(modelo); } catch (Exception e) { Debug.LogException(e); r = Rasgos.Cualquiera(modelo); }
            if (ex) r.Prenda = prenda; m = new MoldeCuerpo(this, r); moldes[k] = m; return m;
        }
        public MoldeCuerpo Molde(Rasgos r, long clave) { MoldeCuerpo m; if (!moldes.TryGetValue(clave, out m)) { m = new MoldeCuerpo(this, r); moldes[clave] = m; } return m; }

        /// <summary>Colores planos en una textura, para el plan B con URP/Lit (que no lee color por vertice).</summary>
        sealed class Paleta
        {
            const int N = 64; public readonly Texture2D Textura; readonly Dictionary<int, int> celdas = new Dictionary<int, int>(); bool sucia;
            public Paleta() { Textura = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = "PaletaMonitos", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; }
            public Vector2 Celda(Tinte c) { int r = B(c.R) >> 3, g = B(c.G) >> 3, b = B(c.B) >> 3, k = r << 10 | g << 5 | b, i; if (!celdas.TryGetValue(k, out i)) { i = celdas.Count < N * N ? celdas.Count : k % (N * N); celdas[k] = i; Textura.SetPixel(i % N, i / N, new Color((r + 0.5f) / 32f, (g + 0.5f) / 32f, (b + 0.5f) / 32f, 1f)); sucia = true; } return new Vector2((i % N + 0.5f) / N, (i / N + 0.5f) / N); }
            public void Aplicar() { if (sucia) { Textura.Apply(false); sucia = false; } }
        }
    }

    /// <summary>Un modelo (Lillo, la Rena...) con sus tres niveles de detalle, compartido por todos los cuerpos que lo usan.</summary>
    internal sealed class MoldeCuerpo
    {
        static readonly float[] Detalles = { 0.85f, 0.55f, 0.34f }; public const int Niveles = 3;
        readonly TallerMonitos t; public readonly Rasgos R; public Cuerpo3 Cuerpo { get; private set; }
        readonly Mesh[] malla = new Mesh[Niveles]; readonly Task<Cuerpo3>[] tarea = new Task<Cuerpo3>[Niveles];
        public MoldeCuerpo(TallerMonitos taller, Rasgos r) { t = taller; R = r; Pedir(2); }
        public void Pedir(int nivel) { if (malla[nivel] != null || tarea[nivel] != null) return; float d = Detalles[nivel]; Rasgos r = R; tarea[nivel] = Task.Run(() => Cuerpo3.Armar(r, d)); }
        /// <summary>La malla de ese nivel, o la mas parecida que ya este lista. null si todavia no hay ninguna.</summary>
        public Mesh Malla(int nivel)
        {
            Pedir(nivel); for (int i = 0; i < Niveles; i++) Recibir(i); if (malla[nivel] != null) return malla[nivel]; for (int d = 1; d < Niveles; d++) { if (nivel + d < Niveles && malla[nivel + d] != null) return malla[nivel + d]; if (nivel - d >= 0 && malla[nivel - d] != null) return malla[nivel - d]; } return null;
        }
        void Recibir(int i)
        {
            Task<Cuerpo3> x = tarea[i]; if (x == null || !x.IsCompleted || malla[i] != null) return; Cuerpo3 c;
            if (x.IsFaulted || x.IsCanceled) { Debug.LogException(x.Exception != null ? (Exception)x.Exception : new Exception("se corto " + R.Id)); c = Cuerpo3.Armar(Rasgos.Cualquiera(i + 7), Detalles[i]); } else c = x.Result;
            malla[i] = t.Subir(c.M, R.Id + i, c.Abs); c.Soltar(); if (Cuerpo == null) Cuerpo = c; tarea[i] = null;
        }
        public bool Listo { get { if (Cuerpo == null) Malla(2); return Cuerpo != null; } }
    }
}
