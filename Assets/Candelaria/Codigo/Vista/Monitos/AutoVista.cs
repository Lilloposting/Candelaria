using System;
using Cande.Puro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cande.Vista
{
    /// <summary>Un auto: carroceria, cuatro ruedas que giran y doblan, vidrios, y un balanceo de resorte para que se sienta blando.</summary>
    internal sealed class AutoVista
    {
        public readonly GameObject Go; public readonly Transform Raiz, Caja; public int Id, Vista, Tipo, Color, Ocupantes; public bool Usado; public float Dist; public CuerpoVista Chofer; readonly TallerMonitos t; readonly MeshFilter cuerpo, vidrio; readonly MeshRenderer rc, rv; readonly Transform[] rueda = new Transform[4]; readonly MeshFilter[] rf = new MeshFilter[4]; Resorte cabeceo, ladeo, salto; float giro, vira, velAntes, rumboAntes, reloj; Transform haz; bool primera;
        public AutoVista(TallerMonitos taller, Transform padre, int numero)
        {
            t = taller; Go = new GameObject("Auto" + numero); Raiz = Go.transform; Raiz.SetParent(padre, false); GameObject c = new GameObject("caja"); Caja = c.transform; Caja.SetParent(Raiz, false); cuerpo = c.AddComponent<MeshFilter>(); rc = c.AddComponent<MeshRenderer>(); rc.sharedMaterial = t.Solido; rc.reflectionProbeUsage = ReflectionProbeUsage.Off;
            GameObject v = new GameObject("vidrios"); v.transform.SetParent(Caja, false); vidrio = v.AddComponent<MeshFilter>(); rv = v.AddComponent<MeshRenderer>(); rv.sharedMaterial = t.Haz; rv.shadowCastingMode = ShadowCastingMode.Off; rv.receiveShadows = false; rv.enabled = t.Haz != null;
            for (int i = 0; i < 4; i++) { GameObject g = new GameObject("rueda" + i); rueda[i] = g.transform; rueda[i].SetParent(Raiz, false); rf[i] = g.AddComponent<MeshFilter>(); MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = t.Solido; r.reflectionProbeUsage = ReflectionProbeUsage.Off; }
            GameObject so = new GameObject("sombra en el suelo"); so.transform.SetParent(Raiz, false); so.transform.localPosition = new Vector3(0f, 0.022f, 0f); so.transform.localScale = new Vector3(1.25f, 1f, 2.75f); so.AddComponent<MeshFilter>().sharedMesh = t.MallaSombra(); MeshRenderer rs = so.AddComponent<MeshRenderer>(); rs.sharedMaterial = t.Haz; rs.shadowCastingMode = ShadowCastingMode.Off; rs.receiveShadows = false; rs.reflectionProbeUsage = ReflectionProbeUsage.Off; rs.enabled = t.Haz != null;
        }
        public void Tomar(int id, int tipo)
        {
            Id = id; Tipo = Mathf.Clamp(tipo, 0, Coches.Tipos - 1); Color = Tipo == (int)TipoAuto.Transito ? id & 15 : 0; Usado = true; primera = true; giro = 0f; cuerpo.sharedMesh = t.MallaAuto(Tipo, Color); vidrio.sharedMesh = t.MallaVidrio(Tipo); Mesh r = t.MallaRueda(Tipo); for (int i = 0; i < 4; i++) rf[i].sharedMesh = r; Go.name = ((TipoAuto)Tipo) + " " + id; if (!Go.activeSelf) Go.SetActive(true);
        }
        public void Soltar() { Usado = false; Id = 0; Go.SetActive(false); }
        public Vector3 PuntoAsiento(int i) { V3 a = Coches.Asiento(Tipo, i); return Caja.TransformPoint(new Vector3(a.X, a.Y, a.Z)); }

        public void Cuadro(EntidadVista e, float dt, LucesMonitos luces, bool noche)
        {
            Vector3 v = e.Vel.U(); Quaternion q = Ejes.Giro(e.Rumbo); Vector3 f = q * Vector3.forward; float vel = Vector3.Dot(v, f); if (primera) { velAntes = vel; rumboAntes = e.Rumbo; primera = false; } float ac = dt > 0f ? Mathf.Clamp((vel - velAntes) / dt, -30f, 30f) : 0f, dg = dt > 0f ? Mathf.Clamp(Mate.DifAngulo(rumboAntes, e.Rumbo) / dt, -4f, 4f) : 0f; velAntes = vel; rumboAntes = e.Rumbo; reloj += dt;
            cabeceo.Paso(-ac * 0.0045f, 70f, 6f, dt); ladeo.Paso(Mathf.Clamp(dg * vel * 0.006f, -0.12f, 0.12f), 70f, 6f, dt); bool bajo = Tipo == (int)TipoAuto.RiveMods; salto.Paso(bajo ? Mathf.Max(0f, Mathf.Sin(reloj * 12.5f)) * 0.030f : 0.004f * Mathf.Sin(reloj * 31f), 260f, 14f, dt); Raiz.SetPositionAndRotation(e.Pos.U(), q);
            Caja.localPosition = new Vector3(0f, salto.X, 0f); bool roto = e.Extra == 3; Caja.localRotation = Quaternion.Euler(cabeceo.X * Mathf.Rad2Deg + (roto ? 3.5f : 0f), 0f, ladeo.X * Mathf.Rad2Deg + (roto ? 4f : 0f));   // Extra 3: chocado, queda chueco y con los focos tiritando
            giro += vel / Coches.RadioRueda * Mathf.Rad2Deg * dt; if (giro > 36000f || giro < -36000f) giro %= 360f; float meta = Mathf.Clamp(dg * 30f / Mathf.Max(1f, Mathf.Abs(vel) * 0.25f), -32f, 32f); vira = Mathf.Lerp(vira, meta, 1f - Mathf.Exp(-8f * dt));
            for (int i = 0; i < 4; i++) { V3 p = Coches.PosRueda(Tipo, i); rueda[i].localPosition = new Vector3(p.X, p.Y, p.Z); rueda[i].localRotation = Quaternion.Euler(0f, i < 2 ? vira : 0f, 0f) * Quaternion.Euler(giro, 0f, 0f); }
            // focos y balizas
            if (Dist < 70f)
            {
                V3 a = Coches.Foco(Tipo, 1), b = Coches.Foco(Tipo, -1); Vector3 fo = Caja.TransformPoint(new Vector3((a.X + b.X) * 0.5f, a.Y, a.Z + 0.1f)); if (noche && SistemaMonitos.LucesDeAutoYLinterna) luces.Pedir(fo, q * Quaternion.Euler(9f, 0f, 0f), new UnityEngine.Color(1f, 0.95f, 0.78f), 26f, 74f, 60f, Dist, 1.2f);
                if (Tipo == (int)TipoAuto.Paco) { V3 z = Coches.Baliza; bool on = Mathf.Repeat(reloj * 2.2f, 1f) < 0.5f; luces.Pedir(Caja.TransformPoint(new Vector3(on ? 0.35f : -0.35f, z.Y + 0.25f, z.Z)), Quaternion.identity, new UnityEngine.Color(0.25f, 1f, 0.45f), 13f, 0f, 9f, Dist, 0.9f); }
                else if (bajo) luces.Pedir(Raiz.position + Vector3.up * 0.12f, Quaternion.identity, new UnityEngine.Color(0f, 1f, 0.72f), 6f, 0f, 5f, Dist, 0.8f);
            }
            bool conHaz = noche && Dist < 60f && t.Cono != null && (!roto || Mathf.PerlinNoise(reloj * 9f, Id) > 0.55f); if (conHaz && haz == null) { GameObject g = new GameObject("focos"); haz = g.transform; haz.SetParent(Caja, false); g.AddComponent<MeshFilter>().sharedMesh = t.Forma("focosauto", m => { for (int s = -1; s <= 1; s += 2) { m.Base(new V3(0.60f * s, 0f, 0f), Q4.Euler(0.07f, 0.03f * s, 0f)); MarcasVista.ConoLuz(m, 7f, 0.10f, 1.5f, new Tinte(0.30f, 0.27f, 0.17f)); } m.SinBase(); }); MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = t.Cono; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; }
            if (haz != null) { V3 a = Coches.Foco(Tipo, 1); haz.localPosition = new Vector3(0f, a.Y, a.Z + 0.04f); if (haz.gameObject.activeSelf != conHaz) haz.gameObject.SetActive(conHaz); }
        }
    }

    /// <summary>Un objeto del suelo: item, charco, torta, proyectil...</summary>
    internal sealed class ObjetoVista
    {
        public readonly GameObject Go; public readonly Transform Raiz; public int Id, Vista, Tipo, Variante = -1; public bool Usado; readonly TallerMonitos t; readonly MeshFilter mf; readonly MeshRenderer mr; readonly Transform dibujo, luz; float reloj, tam, giroP;
        public ObjetoVista(TallerMonitos taller, Transform padre, int numero)
        {
            t = taller; Go = new GameObject("Objeto" + numero); Raiz = Go.transform; Raiz.SetParent(padre, false); GameObject d = new GameObject("dibujo"); dibujo = d.transform; dibujo.SetParent(Raiz, false); mf = d.AddComponent<MeshFilter>(); mr = d.AddComponent<MeshRenderer>(); mr.sharedMaterial = t.Solido; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            GameObject l = new GameObject("destello"); luz = l.transform; luz.SetParent(Raiz, false); l.AddComponent<MeshFilter>().sharedMesh = t.Forma("destello", m => { m.Liza(new Tinte(1f, 0.85f, 0.45f), 0, 0f); m.Pintar = (p, n) => { float k = 0.30f * Mate.Uno(1f - p.Y / 1.1f); return new Tinte(k, 0.85f * k, 0.42f * k, 0f); }; m.Torno(20, 0.34f, 0.01f, 0.30f, 0.35f, 0.24f, 0.75f, 0.20f, 1.1f); }); MeshRenderer r = l.AddComponent<MeshRenderer>(); r.sharedMaterial = t.Cono != null ? t.Cono : t.Solido; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.enabled = t.Cono != null; l.SetActive(false);
        }
        public void Tomar(int id, int tipo, int variante) { Id = id; Tipo = tipo; Variante = variante; Usado = true; tam = 0f; reloj = G.Azar(id) * 6f; giroP = 0f; mf.sharedMesh = t.MallaObjeto(tipo, variante); TipoObjeto o = (TipoObjeto)tipo; bool plano = o == TipoObjeto.Aceite || o == TipoObjeto.Vomito || o == TipoObjeto.Charco; mr.shadowCastingMode = plano ? ShadowCastingMode.Off : ShadowCastingMode.On; Go.name = o + " " + id; if (!Go.activeSelf) Go.SetActive(true); }
        public void Soltar() { Usado = false; Id = 0; Go.SetActive(false); }
        public void Cuadro(EntidadVista e, float dt, LucesMonitos luces, float dist)
        {
            if (Variante != e.Extra || Tipo != e.Modelo) Tomar(e.Id, e.Modelo, e.Extra); reloj += dt; tam = Mathf.Min(1f, tam + dt * 4.5f); float s = tam < 1f ? 1f - Mathf.Pow(1f - tam, 3f) + 0.25f * Mathf.Sin(tam * Mathf.PI) : 1f; TipoObjeto o = (TipoObjeto)Tipo; bool brilla = o == TipoObjeto.Item || o == TipoObjeto.Llaves || e.Es(Marca.Brillo); if (luz.gameObject.activeSelf != brilla) luz.gameObject.SetActive(brilla); Raiz.SetPositionAndRotation(e.Pos.U(), Ejes.Giro(e.Rumbo)); dibujo.localScale = Vector3.one * s;
            if (o == TipoObjeto.Item || o == TipoObjeto.Llaves) { dibujo.localPosition = new Vector3(0f, 0.10f + 0.05f * Mathf.Sin(reloj * 2.6f), 0f); dibujo.localRotation = Quaternion.Euler(0f, reloj * 55f, 0f); if (o == TipoObjeto.Llaves) luces.Pedir(e.Pos.U() + Vector3.up * 0.6f, Quaternion.identity, new Color(1f, 0.80f, 0.35f), 5f, 0f, 3f, dist, 0.9f); }
            else if (Tipo == Utiles.OUtileria && Variante == 11) { dibujo.localPosition = Vector3.zero; dibujo.localRotation = Quaternion.identity; luces.Pedir(e.Pos.U() + Vector3.up * 1.15f, Quaternion.identity, new Color(1f, 0.55f, 0.20f), 7f, 0f, 4f + Mathf.Sin(reloj * 15f) + 0.6f * Mathf.Sin(reloj * 23f), dist, 1.2f); }   // el tarro con fuego
            else if (Tipo == Utiles.OUtileria && Variante == 19) { dibujo.localPosition = Vector3.zero; dibujo.localRotation = Quaternion.identity; luces.Pedir(Raiz.position + Raiz.forward * 0.45f + Vector3.up * 1.45f, Quaternion.identity, new Color(0.62f, 0.88f, 1f), 6f, 0f, 2.4f + 0.3f * Mathf.Sin(reloj * 3.1f), dist, 1.1f); }   // la radiografía de Abdo, prendida
            else if (o == TipoObjeto.Proyectil) { giroP += dt * 900f; dibujo.localPosition = Vector3.zero; dibujo.localRotation = Quaternion.Euler(0f, giroP, 12f); }
            else if (o == TipoObjeto.Vela) { dibujo.localPosition = Vector3.zero; dibujo.localRotation = Quaternion.Euler(1.5f * Mathf.Sin(reloj * 3f), 0f, 1.5f * Mathf.Sin(reloj * 2.3f)); if (Variante != 1) luces.Pedir(e.Pos.U() + Vector3.up * 0.4f, Quaternion.identity, new Color(1f, 0.62f, 0.25f), 4.5f, 0f, 1.8f + 0.4f * Mathf.Sin(reloj * 13f), dist, 0.6f); }
            else { dibujo.localPosition = Vector3.zero; dibujo.localRotation = Quaternion.identity; }
        }
    }
}
