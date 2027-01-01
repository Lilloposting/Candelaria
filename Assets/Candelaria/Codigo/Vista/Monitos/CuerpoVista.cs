using System;
using Cande.Puro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cande.Vista
{
    /// <summary>Un cuerpo en pantalla: huesos, malla, cosa en la mano y marcas. Se recicla entre entidades.</summary>
    internal sealed class CuerpoVista
    {
        public readonly GameObject Go; public readonly Transform Raiz; public readonly Transform[] Hueso = new Transform[H.Total]; readonly SkinnedMeshRenderer smr; readonly TallerMonitos t;
        public MoldeCuerpo Molde; public Animador Anim; public int Id, Vista, Baile, Nivel = -1, Modelo = -1; public Clase Clase; public float Dist, Curadera = 55f; public bool Usado, Visible = true; public string ItemMano = "", ItemManoI = ""; public float TItem;
        public Vector3 Pos; public float Rumbo; public EntradaAnim Ent;
        Mesh puesta; int capas = -1; TallerMonitos.Aspecto aspecto = (TallerMonitos.Aspecto)99; Material[] traje; int trajeCapas = -1; Vector3 inercia, velPelo; float espera; int saltos; readonly MarcasVista marcas; readonly MeshRenderer pie; readonly MeshRenderer[] mano = new MeshRenderer[2]; readonly MeshFilter[] manoF = new MeshFilter[2]; readonly MeshRenderer casco; bool cascoPuesto; readonly string[] manoPuesta = { "", "" }, itemVisto = { "", "" }, claveVista = { "", "" };
        /// <summary>A quien mira y cuando vuelve a elegir.</summary>
        public int Mira; public float TMira;
        /// <summary>Esta metido en la camara: no se dibuja. Tapa: esta entre la camara y el monito propio, se dibuja a medias.</summary>
        public bool Encima, Tapa;
        /// <summary>De que lado lleva al amigo (ver EntradaAnim.LadoCarga). Se calcula al dibujar al cargado.</summary>
        public int LadoCarga;

        public CuerpoVista(TallerMonitos taller, Transform padre, int numero)
        {
            t = taller; Go = new GameObject("Cuerpo" + numero); Raiz = Go.transform; Raiz.SetParent(padre, false);
            for (int i = 0; i < H.Total; i++) { GameObject g = new GameObject(H.Nombre[i]); Hueso[i] = g.transform; Hueso[i].SetParent(H.Padre[i] < 0 ? Raiz : Hueso[H.Padre[i]], false); }
            GameObject m = new GameObject("malla"); m.transform.SetParent(Raiz, false); smr = m.AddComponent<SkinnedMeshRenderer>(); smr.bones = Hueso; smr.rootBone = Raiz; smr.localBounds = new Bounds(new Vector3(0f, 1f, 0f), new Vector3(4.4f, 4f, 4.4f)); smr.updateWhenOffscreen = false; smr.quality = SkinQuality.Bone4; smr.skinnedMotionVectors = false; smr.reflectionProbeUsage = ReflectionProbeUsage.Off; smr.receiveShadows = true;
            for (int i = 0; i < 2; i++) { GameObject o = new GameObject(i == 0 ? "en mano derecha" : "en mano izquierda"); o.transform.SetParent(Hueso[i == 0 ? H.ManoD : H.ManoI], false); manoF[i] = o.AddComponent<MeshFilter>(); mano[i] = o.AddComponent<MeshRenderer>(); mano[i].reflectionProbeUsage = ReflectionProbeUsage.Off; mano[i].enabled = false; } marcas = new MarcasVista(t, this);
            GameObject ca = new GameObject("cono de casco"); ca.transform.SetParent(Hueso[H.Cabeza], false); ca.AddComponent<MeshFilter>().sharedMesh = t.MallaItem("cono"); casco = ca.AddComponent<MeshRenderer>(); casco.reflectionProbeUsage = ReflectionProbeUsage.Off; casco.enabled = false;
            GameObject so = new GameObject("sombra en el suelo"); so.transform.SetParent(Raiz, false); so.AddComponent<MeshFilter>().sharedMesh = t.MallaSombra(); pie = so.AddComponent<MeshRenderer>(); pie.sharedMaterial = t.Haz; pie.shadowCastingMode = ShadowCastingMode.Off; pie.receiveShadows = false; pie.reflectionProbeUsage = ReflectionProbeUsage.Off; pie.enabled = false;
        }

        public void Tomar(int id, MoldeCuerpo molde)
        {
            Id = id; Molde = molde; Anim = null; Usado = true; Visible = true; Baile = Math.Abs(id); Curadera = 45f + 30f * G.Azar(id); ItemMano = ItemManoI = ""; TItem = 0f; puesta = null; smr.enabled = false; Nivel = -1; capas = -1; espera = 0f; Mira = 0; TMira = 0f; Encima = Tapa = false; cascoPuesto = false; casco.enabled = false; inercia = Vector3.zero; aspecto = (TallerMonitos.Aspecto)99; Go.name = molde.R.Id + " " + id; if (!Go.activeSelf) Go.SetActive(true);
        }
        public void Soltar() { Usado = false; Id = 0; marcas.Apagar(); pie.enabled = false; mano[0].enabled = mano[1].enabled = casco.enabled = cascoPuesto = false; Go.SetActive(false); }
        public void Capa(int capa) { foreach (Transform x in Go.GetComponentsInChildren<Transform>(true)) x.gameObject.layer = capa; }

        /// <summary>Decide malla y materiales. nivel 0 cerca .. 2 lejos; n = capas de pelo; propio = lleva pelo con inercia.</summary>
        public void Detalle(int nivel, int n, bool propio, TallerMonitos.Aspecto a, bool sombra)
        {
            Mesh m = Molde.Malla(nivel); if (m == null) { smr.enabled = false; pie.enabled = false; return; } if (m != puesta) { puesta = m; smr.sharedMesh = m; } if (!t.Propio) { n = 0; propio = false; } if (n == 0) propio = false;
            bool tieneTraje = capas < -1; int clave = propio ? -2 - n : n; if (clave != capas || a != aspecto || propio != tieneTraje)
            {
                capas = clave; aspecto = a; if (propio) { if (traje == null || trajeCapas != n * 10 + (int)a) { if (traje != null) for (int i = 0; i < traje.Length; i++) UnityEngine.Object.Destroy(traje[i]); traje = t.NuevoJuego(a, n); trajeCapas = n * 10 + (int)a; } smr.sharedMaterials = traje; } else smr.sharedMaterials = t.Juego(a, n);
                mano[0].sharedMaterial = mano[1].sharedMaterial = casco.sharedMaterial = t.Juego(a, 0)[0];
            }
            smr.shadowCastingMode = sombra && (a == TallerMonitos.Aspecto.Normal || a == TallerMonitos.Aspecto.Mojado) ? ShadowCastingMode.On : ShadowCastingMode.Off; smr.enabled = Visible && !Encima; Nivel = nivel;
        }

        /// <summary>Sombra de contacto. Solo con los pies (o la espalda) en el suelo.</summary>
        public void Pisar(bool cerca)
        {
            Estado p = Ent.Pose; Rasgos r = Molde.R; bool echado = p == Estado.Flop || p == Estado.Caido || p == Estado.Muerto || p == Estado.Durmiendo && !Ent.EnBanca, si = cerca && smr.enabled && t.Haz != null && r.Molde != Puro.Molde.Lomo && Ent.Llevado != 2 && p != Estado.Aire && p != Estado.Trepando && p != Estado.EnAuto && p != Estado.Cargado && (aspecto == TallerMonitos.Aspecto.Normal || aspecto == TallerMonitos.Aspecto.Mojado);
            if (pie.enabled != si) pie.enabled = si; if (!si) return; float a = (r.Molde == Puro.Molde.Perro ? 0.26f : r.Cintura + 0.16f) * r.Escala, l = echado ? r.Alto * 0.52f : r.Molde == Puro.Molde.Perro ? a * 1.7f : a * 0.92f; pie.transform.localScale = new Vector3(echado ? a * 1.25f : a, 1f, l); pie.transform.localPosition = new Vector3(0f, 0.022f, 0f);
        }

        public bool EnPantalla { get { return smr.isVisible; } }

        public void Animar(float dt, int cada)
        {
            Raiz.SetPositionAndRotation(Pos, Ejes.Giro(Rumbo)); if (!Molde.Listo) return; if (Anim == null) { Anim = new Animador(Molde.Cuerpo); Anim.Reiniciar(Id); }
            espera += dt; if (++saltos < cada && Nivel >= 0) return; saltos = 0; Anim.Paso(Ent, espera); espera = 0f; bool cara = Nivel < 2; int hasta = cara ? H.Total : H.OrejaI;
            for (int i = 0; i < H.Total; i++)
            {
                if (i >= hasta && i < H.Cuelga && i != H.Pelo) continue; V3 p = Anim.Pos[i]; Q4 q = Anim.Rot[i]; Hueso[i].localPosition = new Vector3(p.X, p.Y, p.Z); Hueso[i].localRotation = new Quaternion(q.X, q.Y, q.Z, q.W);
                if (i == H.Raiz || i == H.Guata || i == H.MusloI || i == H.MusloD || i == H.Pecho || i == H.OjoI || i == H.OjoD || i == H.BocaSup || i == H.BocaInf || i >= H.Aparte || i == H.Cuelga) { V3 s = Anim.Esc[i]; Hueso[i].localScale = new Vector3(s.X, s.Y, s.Z); }
            }
        }
        /// <summary>Las puntas del pelo se atrasan cuando el cuerpo acelera.</summary>
        public void MoverPelo(float dt)
        {
            if (capas >= -1 || traje == null || dt <= 0f) return; Vector3 v = new Vector3(Ent.Vel.X, Ent.Vel.Y, Ent.Vel.Z), meta = Vector3.ClampMagnitude(v * -0.0060f, 0.045f); velPelo += ((meta - inercia) * 130f - velPelo * 11f) * Mathf.Min(dt, 0.033f); inercia += velPelo * Mathf.Min(dt, 0.033f); inercia = Vector3.ClampMagnitude(inercia, 0.06f);
            Vector4 w = new Vector4(inercia.x, inercia.y, inercia.z, 0.012f); for (int i = 2; i < traje.Length; i++) traje[i].SetVector(TallerMonitos.PInercia, w);
        }
        public void Mostrar(bool si) { Visible = si; if (!si) { smr.enabled = false; pie.enabled = false; mano[0].enabled = mano[1].enabled = casco.enabled = false; marcas.Apagar(); } }
        /// <summary>El cono de casco (ModuloConos, evento casco_cono): parado sobre la coronilla, sigue a la cabeza.</summary>
        public void EnCabeza(bool si, bool cerca)
        {
            si = si && cerca && Visible && smr.enabled && Molde != null; if (si && !cascoPuesto) { Rasgos r = Molde.R; float e = r.Escala; Transform o = casco.transform; o.localRotation = Quaternion.identity; o.localPosition = new Vector3(0f, (1.82f * r.CabezaY - 0.03f) * e, -0.01f * e); o.localScale = Vector3.one * (0.85f * e); }
            cascoPuesto = si; if (casco.enabled != si) casco.enabled = si;
        }

        /// <summary>Objeto en una mano (0 derecha, 1 izquierda). "" lo esconde.</summary>
        public void EnMano(int lado, string item, bool cerca)
        {
            if (!ReferenceEquals(item, itemVisto[lado])) { itemVisto[lado] = item; claveVista[lado] = Utiles.Clave(item); } string k = cerca && Visible && smr.enabled ? claveVista[lado] : ""; if (k != manoPuesta[lado])
            {
                manoPuesta[lado] = k; if (k != "" && Molde.Cuerpo != null) { manoF[lado].sharedMesh = t.MallaItem(k); float e = k == "cono" || k == "parlante" || k == "pelota" || k == "donuts" || k == "promo" || k == "six_pack" ? 0.80f : 1.20f; V3 p = Molde.Cuerpo.Palma; Transform o = mano[lado].transform; o.localRotation = Quaternion.Euler(90f, 0f, 0f); o.localPosition = new Vector3(p.X, p.Y, p.Z) + o.localRotation * new Vector3(0f, -0.06f * e, 0f); o.localScale = Vector3.one * e; }
            }
            mano[lado].enabled = k != "";
        }
        public bool ManoOcupada(int lado) { return manoPuesta[lado] != ""; }
        public void Marcas(in EntradaAnim e, float dt, float vida, bool cerca, bool esMia) { marcas.Cuadro(e, dt, vida, cerca && smr.enabled, esMia); }

        public Vector3 Cabeza()
        {
            if (Molde == null) return Pos + Vector3.up * 1.9f; Rasgos r = Molde.R; float e = r.Escala; if (r.Molde == Puro.Molde.Lomo) return Pos + Vector3.up * 0.75f; if (r.Molde == Puro.Molde.Perro) return Hueso[H.Cabeza].position + Vector3.up * (0.42f * e);
            if (!Visible || Anim == null) return Pos + Vector3.up * (r.Alto + 0.2f); return Hueso[H.Cabeza].position + Vector3.up * ((r.CabezaY * 1.75f + (r.Lleva("astas") ? 0.55f : 0.16f)) * e);
        }
        /// <summary>Punto entre los ojos: de ahi sale la mirada y hacia ahi miran los demas.</summary>
        public Vector3 Ojos() { if (Molde == null || Anim == null) return Pos + Vector3.up * 1.4f; return (Hueso[H.OjoI].position + Hueso[H.OjoD].position) * 0.5f; }
    }
}
