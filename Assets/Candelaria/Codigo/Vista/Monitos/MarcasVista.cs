using Cande.Puro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cande.Vista
{
    /// <summary>Lo que se ve alrededor de un cuerpo segun sus marcas: burbuja, moscas, corazones, aro, estela, cono de linterna. Cada pieza se crea la primera vez que hace falta.</summary>
    internal sealed class MarcasVista
    {
        readonly TallerMonitos t; readonly CuerpoVista c; Transform burbuja, aro, halo, cono, nariz; readonly Transform[] moscas = new Transform[4], corazones = new Transform[3], rayas = new Transform[5], gotas = new Transform[4], humo = new Transform[3]; float reloj, tam; bool algo;
        public MarcasVista(TallerMonitos taller, CuerpoVista cuerpo) { t = taller; c = cuerpo; reloj = Random.value * 10f; }

        Transform Pieza(string n, Mesh m, Material mat) { GameObject g = new GameObject(n); g.layer = c.Go.layer; g.transform.SetParent(c.Raiz, false); g.AddComponent<MeshFilter>().sharedMesh = m; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.enabled = mat != null; g.SetActive(false); return g.transform; }
        static void Ver(Transform x, bool si) { if (x != null && x.gameObject.activeSelf != si) x.gameObject.SetActive(si); }
        static void Ver(Transform[] v, bool si) { for (int i = 0; i < v.Length; i++) Ver(v[i], si); }
        public void Apagar() { if (!algo) return; algo = false; Ver(burbuja, false); Ver(aro, false); Ver(halo, false); Ver(cono, false); Ver(nariz, false); Ver(moscas, false); Ver(corazones, false); Ver(rayas, false); Ver(gotas, false); Ver(humo, false); }

        public void Cuadro(in EntradaAnim e, float dt, float vida, bool cerca, bool esMia)
        {
            if (!cerca) { Apagar(); return; } bool rena = c.Molde.R.Id == "rena"; const Marca visibles = Marca.Escudo | Marca.Peste | Marca.Marcada | Marca.Turbo | Marca.Encantada | Marca.Mojado | Marca.Furiosa | Marca.Brillo | Marca.Linterna; if ((e.Marcas & visibles) == 0 && !rena) { Apagar(); return; }
            reloj += dt; algo = true; float alto = c.Molde.R.Alto; Quaternion inv = Quaternion.Inverse(c.Raiz.rotation); bool acostado = e.Pose == Estado.Flop || e.Pose == Estado.Caido || e.Pose == Estado.Muerto; float yc = acostado ? 0.35f : alto * 0.52f;

            bool si = e.Es(Marca.Escudo); if (si) { if (burbuja == null) burbuja = Pieza("escudo", t.Forma("burbuja", m => { m.Liza(new Tinte(0.35f, 0.80f, 1f), 0, 0.10f); m.Bola(9, 1f); }), t.Burbuja); tam = Mathf.MoveTowards(tam, 1f, dt * 4f); float s = alto * 0.66f * tam * (1f + 0.025f * Mathf.Sin(reloj * 5f)); burbuja.localScale = new Vector3(s, s, s); burbuja.localPosition = new Vector3(0f, yc, 0f); } else tam = 0f; Ver(burbuja, si);
            // sin marca para Marca.ConLlaves: todos salen con las suyas; quién las tiene se ve en la lista de amigos
            si = e.Es(Marca.Marcada); if (si) { if (aro == null) aro = Pieza("marcada", t.Forma("aro", m => { m.Liza(new Tinte(1f, 0.10f, 0.12f), 0, 0f); m.Toro(4, 32, 0.62f, 0.028f); m.Toro(4, 32, 0.44f, 0.016f); for (int i = 0; i < 4; i++) { float a = i * Mate.PI * 0.5f; m.En(Mate.Sen(a) * 0.62f, 0f, Mate.Cos(a) * 0.62f).Girada(0f, a * 57.3f, 0f); m.Bloque(0.05f, 0.02f, 0.20f); } }), t.Haz); aro.localPosition = new Vector3(0f, 0.04f, 0f); aro.localRotation = Quaternion.Euler(0f, reloj * 70f, 0f); float s = 1f + 0.12f * Mathf.Sin(reloj * 6f); aro.localScale = new Vector3(s, 1f, s); } Ver(aro, si);
            si = e.Es(Marca.Brillo); if (si) { if (halo == null) halo = Pieza("brillo", t.Forma("halo", m => { m.Liza(new Tinte(1f, 0.80f, 0.25f), 0, 0f); m.Bola(8, 1f); }), t.Burbuja); float s = 0.55f + 0.04f * Mathf.Sin(reloj * 4f); halo.localScale = new Vector3(s, alto * 0.62f, s); halo.localPosition = new Vector3(0f, yc, 0f); } Ver(halo, si);

            si = e.Es(Marca.Peste); for (int i = 0; i < moscas.Length; i++) { if (si) { if (moscas[i] == null) moscas[i] = Pieza("mosca", t.Forma("mosca", m => { m.Liza(Tinte.De(0x20301A), 0); m.Bola(3, 0.022f, 0.018f, 0.028f); m.Liza(Tinte.De(0x8FE04A), 0, 0.6f); m.En(0f, 0f, 0.022f); m.Bola(2, 0.012f); for (int s = -1; s <= 1; s += 2) { m.Liza(Tinte.De(0xDDEEDD), 0).En(0.022f * s, 0.016f, -0.006f).Girada(0f, 0f, 24f * s); m.Bola(2, 0.020f, 0.003f, 0.010f); } }), t.Solido); float a = reloj * (2.4f + 0.5f * i) + i * 1.7f; moscas[i].localPosition = new Vector3(Mathf.Sin(a) * 0.36f, alto * 0.86f + 0.16f * Mathf.Sin(a * 1.7f + i), Mathf.Cos(a) * 0.36f); moscas[i].localRotation = Quaternion.Euler(0f, a * Mathf.Rad2Deg + 90f, 0f); } Ver(moscas[i], si); }
            si = e.Es(Marca.Encantada); for (int i = 0; i < corazones.Length; i++) { if (si) { if (corazones[i] == null) corazones[i] = Pieza("corazon", t.Forma("corazon", Corazon), t.Solido); float a = reloj * 2.1f + i * 2.09f, s = 0.85f + 0.2f * Mathf.Sin(reloj * 7f + i); corazones[i].position = c.Cabeza() + new Vector3(Mathf.Sin(a) * 0.30f, -0.06f + 0.05f * Mathf.Sin(reloj * 3f + i), Mathf.Cos(a) * 0.30f); corazones[i].localScale = Vector3.one * s; corazones[i].localRotation = inv * Quaternion.Euler(0f, a * 57.3f, 0f); } Ver(corazones[i], si); }
            float v = new Vector2(e.Vel.X, e.Vel.Z).magnitude; si = e.Es(Marca.Turbo) && v > 2f && !acostado; for (int i = 0; i < rayas.Length; i++) { if (si) { if (rayas[i] == null) rayas[i] = Pieza("estela", t.Forma("estela", m => { m.Liza(new Tinte(0.75f, 0.90f, 1f), 0, 0.05f); m.Pintar = (p, n) => new Tinte(0.75f * (1f + p.Z), 0.9f * (1f + p.Z), 1f + p.Z, 0f); m.Tubo(4, new V3(0f, 0f, 0f), new V3(0f, 0f, -1f), 0.014f, 0.003f, false, 4); }), t.Haz); float f = Mathf.Repeat(reloj * 2.6f + i * 0.37f, 1f); rayas[i].localPosition = new Vector3((G.Azar(i) - 0.5f) * 0.6f, alto * (0.2f + 0.7f * G.Azar(i + 9)), -0.15f - f * 0.8f); rayas[i].localScale = new Vector3(1f, 1f, 0.7f * (1f - f) + 0.05f); } Ver(rayas[i], si); }
            si = e.Es(Marca.Mojado); for (int i = 0; i < gotas.Length; i++) { if (si) { if (gotas[i] == null) gotas[i] = Pieza("gota", t.Forma("gota", m => { m.Liza(Tinte.De(0x9FD8F2), 0, 0.15f, 1f); m.Superficie(3, d => new V3(d.X * 0.013f * (1f - d.Y * 0.6f), d.Y * 0.024f, d.Z * 0.013f * (1f - d.Y * 0.6f)), 0.03f); }), t.Solido); float f = Mathf.Repeat(reloj * 1.3f + i * 0.27f, 1f); gotas[i].localPosition = new Vector3((G.Azar(i + 3) - 0.5f) * 0.5f, alto * 0.62f * (1f - f * f), (G.Azar(i + 13) - 0.5f) * 0.4f); } Ver(gotas[i], si); }
            si = e.Es(Marca.Furiosa); for (int i = 0; i < humo.Length; i++) { if (si) { if (humo[i] == null) humo[i] = Pieza("humo", t.Forma("humo", m => { m.Liza(new Tinte(0.85f, 0.18f, 0.12f), 0, 0.25f); m.Bola(4, 0.07f, 0.06f, 0.07f); m.En(0.05f, 0.03f, 0f); m.Bola(3, 0.045f); }), t.Haz); float f = Mathf.Repeat(reloj * 1.5f + i / 3f, 1f); humo[i].position = c.Cabeza() + new Vector3((i - 1) * 0.14f, -0.10f + 0.35f * f, 0f); humo[i].localScale = Vector3.one * (0.4f + 1.1f * f) * (f > 0.8f ? (1f - f) * 5f : 1f); } Ver(humo[i], si); }

            // haz de la linterna, y el de la nariz de la Rena (se apaga cuando esta por embestir)
            si = e.Es(Marca.Linterna) && !acostado; if (si) { if (cono == null) cono = Pieza("haz", t.Forma("cono", m => ConoLuz(m, 5.5f, 0.05f, 1.15f, new Tinte(0.34f, 0.31f, 0.20f))), t.Cono); cono.position = c.Hueso[H.ManoD].position; cono.rotation = Linterna(c, e); } Ver(cono, si);
            si = rena && e.Extra != 1 && !acostado; if (si) { if (nariz == null) nariz = Pieza("nariz", t.Forma("cononariz", m => ConoLuz(m, 7f, 0.06f, 2.4f, new Tinte(0.36f, 0.03f, 0.03f))), t.Cono); nariz.position = Nariz(c); nariz.rotation = c.Raiz.rotation * Quaternion.Euler(12f, 0f, 0f); } Ver(nariz, si);
        }
        public static Quaternion Linterna(CuerpoVista c, in EntradaAnim e) { return c.Raiz.rotation * Quaternion.Euler(6f - e.MiraY * 40f, e.MiraX * 35f, 0f); }
        public static Vector3 Nariz(CuerpoVista c) { return c.Ojos() + c.Raiz.forward * (0.16f * c.Molde.R.Escala) - Vector3.up * (0.07f * c.Molde.R.Escala); }
        static void Corazon(Malla m) { m.Liza(Tinte.De(0xFF3B6B), 0, 0.6f, 0.4f); float[] p = new float[48]; for (int i = 0; i < 24; i++) { float a = i / 24f * Mate.DosPI, s = Mate.Sen(a); p[i * 2] = 0.0052f * 16f * s * s * s; p[i * 2 + 1] = 0.0052f * (13f * Mate.Cos(a) - 5f * Mate.Cos(2f * a) - 2f * Mate.Cos(3f * a) - Mate.Cos(4f * a)); } m.Perfil(0.035f, p); }
        /// <summary>Cono abierto hacia +Z que se apaga con la distancia.</summary>
        public static void ConoLuz(Malla m, float largo, float r0, float r1, Tinte c) { m.Liza(c, 0, 0f); m.Pintar = (p, n) => { float k = Mate.Uno(1f - p.Z / largo); k *= k; return new Tinte(c.R * k, c.G * k, c.B * k, 0f); }; m.Tubo(18, new V3(0f, 0f, 0f), new V3(0f, 0f, largo), r0, r1, false, 9); }
    }
}
