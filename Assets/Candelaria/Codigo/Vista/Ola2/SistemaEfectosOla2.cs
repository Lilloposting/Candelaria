using System;
using System.Collections.Generic;
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Los efectos propios de la ola 2: la rociada del Regador, viento, temblor, el barrio a oscuras, la regla, la antorcha, el lugar de cada lance, la polera que salió, "¿quién es ese?" y cuánto falta para despertar a alguien.
    /// Las claves están en OLA2_MENSAJES.md. Va después de SistemaMonitos, SistemaUI y SistemaEfectos. Sin enchufes anda solo: mueve él mismo la cámara y no manda humo ni luces.
    /// </summary>
    public sealed class SistemaEfectosOla2 : Sistema
    {
        public static SistemaEfectosOla2 Yo { get; private set; }
        /// <summary>Remezón de cámara en un punto, con fuerza 0..1. Sin enchufe la mueve este sistema.</summary>
        public static Action<Vector3, float> Sacudir;
        /// <summary>Un efecto de los de siempre: clave, posición, tamaño, entidad.</summary>
        public static Action<string, Vector3, float, int> Lanzar;
        /// <summary>Destello de luz: posición, color, alcance, fuerza, segundos.</summary>
        public static Action<Vector3, Color, float, float, float> Alumbrar;

        const float Boca_ = 1.27f, PorSegundo = 260f;          // altura de la boca y gotas por segundo
        struct Boca { public int De; public float Largo, T; public Vector3 Pos; public Vector3 Ade; }
        struct Llama { public int De; public float Queda, TLuz; }
        sealed class Lugar_ { public HazPunto Haz; public Vector3 Pos; public float Queda; public Color C; }
        Gotera agua, fuego; Transform padre; readonly List<Boca> bocas = new List<Boca>(); readonly List<Llama> llamas = new List<Llama>(); readonly List<Lugar_> lugares = new List<Lugar_>(); Flotantes carteles;
        VisualElement capa, regla, sueno; Label txtRegla, txtReglaT; Dibujo lente; AroPiso aro; Velo oscuro, tibio;
        float t, tViento, tTemblor, tRemezon, tBarrio, totalBarrio, tRegla, tLente, sobra, tDormido; int barrio, cuerpo; Vector3 viento, centroRegla; uint semilla = 77u; readonly float[] gotas = new float[16 * 4]; readonly Dictionary<int, Dibujo> barras = new Dictionary<int, Dibujo>(); readonly Dictionary<int, float> avance = new Dictionary<int, float>();

        protected override void Crear() { Yo = this; }
        public override void PartidaNueva(IPartida p) { Vaciar(); }
        public override void PartidaCerrada() { Vaciar(); if (capa != null) capa.RemoveFromHierarchy(); }
        public override void FaseNueva(Fase f) { if (f != Fase.Run) Vaciar(); }
        void Vaciar()
        {
            bocas.Clear(); llamas.Clear(); foreach (Lugar_ l in lugares) l.Haz.Quitar(); lugares.Clear(); if (agua != null) { agua.Vaciar(); fuego.Vaciar(); } if (carteles != null) carteles.Vaciar(); barras.Clear(); avance.Clear(); tViento = tTemblor = tBarrio = tRegla = tLente = tDormido = 0f; cuerpo = 0; if (aro != null) { aro.Cuadro(Vector3.zero, 0f, Color.magenta); if (J.Camara != null) { oscuro.Cuadro(J.Camara, Color.magenta, 0f); tibio.Cuadro(J.Camara, Color.magenta, 0f); } }
            if (capa != null) { Kit.Ver(regla, false); Kit.Ver(sueno, false); Kit.Ver(lente, false); }
        }
        float Az() { semilla ^= semilla << 13; semilla ^= semilla >> 17; semilla ^= semilla << 5; return (semilla & 0xFFFFFF) / 16777216f; }
        float Az(float a, float b) { return a + (b - a) * Az(); }
        void Armar()
        {
            GameObject g = new GameObject("Efectos ola 2"); UnityEngine.Object.DontDestroyOnLoad(g); padre = g.transform; agua = new Gotera("Gotas", padre, false, 1.15f); fuego = new Gotera("Llamas", padre, true, 2.4f); aro = new AroPiso(padre); oscuro = new Velo(padre, false); tibio = new Velo(padre, true);
            capa = Kit.Capa("Efectos"); lente = new Dibujo(PintarLente, "o2-todo"); capa.Add(lente); carteles = new Flotantes(capa); txtRegla = Kit.Texto("", "o2-re-n tt"); txtReglaT = Kit.Texto("", "o2-re-t tt"); regla = Kit.Caja("o2-re", Kit.Icono("ficha", 34f), txtRegla, txtReglaT); Kit.EnSitio("arriba", capa, "o2-re-caja", regla);
            sueno = Kit.Caja("o2-do", Kit.Texto("Suenan ocho alarmas", "o2-do-t tt"), Kit.Tecla("E"), Kit.Texto("cinco minutitos más", "o2-do-k")); Kit.EnSitio("abajo", capa, "o2-do-caja", sueno); Kit.Titulos(capa); Kit.Ver(regla, false); Kit.Ver(sueno, false); Kit.Ver(lente, false);
        }

        // ---------- lo que avisa la sala ----------
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Efecto || e.Txt == null || J.Partida == null || J.Partida.Run == null || J.Partida.Run.Fase != Fase.Run) return; int i = e.Txt.IndexOf(':'); string que = i < 0 ? e.Txt : e.Txt.Substring(0, i), dato = i < 0 ? "" : e.Txt.Substring(i + 1);
            switch (que)
            {
                case "riega": case "viento": case "temblor": case "barrio": case "regla": case "antorcha": case "lance": case "polera": case "disfraz": case "despertar": if (capa == null) Armar(); break; default: return;
            }
            switch (que)
            {
                case "riega": { EntidadVista n = J.Partida.Buscar(e.A); Vector3 d = n != null ? Mate.Dir(n.Rumbo).U() : Vector3.forward; if (n != null) { Vector3 v = e.Pos.U() - n.Pos.U(); v.y = 0f; if (v.sqrMagnitude > 0.2f) d = v.normalized; } bocas.Add(new Boca { De = e.A, Largo = Mathf.Max(1.2f, e.N), Pos = e.Pos.U(), Ade = d }); Mojar(e.Pos.U(), d, e.N); break; }
                case "viento": viento = e.Pos.U(); viento.y = 0f; viento = viento.sqrMagnitude > 0.01f ? viento.normalized : Vector3.right; tViento = Mathf.Max(0.5f, e.N); break;
                case "temblor": tTemblor = Mathf.Max(1f, e.N); tRemezon = 0f; break;
                case "barrio": barrio = Mathf.RoundToInt(e.N); totalBarrio = tBarrio = Mathf.Max(3f, e.A); break;
                case "regla": tRegla = Mathf.Max(1f, e.N); centroRegla = e.Pos.U(); txtRegla.text = Regla(dato); Kit.Ver(regla, true); Kit.Titulos(regla); break;
                case "antorcha": if (e.N > 0f) llamas.Add(new Llama { De = e.A, Queda = e.N }); break;
                case "lance": Lance(dato, e); break;
                case "polera": { Flotante f = carteles.Nuevo(e.A, "polera", "o2-fila o2-fl-n", 4.5f); f.Sobre = 1.05f; f.Caja.Add(Kit.Icono("polera", 34f, ColorPolera(dato))); f.Caja.Add(Kit.Texto(NombrePolera(dato), "o2-fl-t o2-fl-t2 tt")); Kit.Titulos(f.Caja); break; }
                case "disfraz":
                    if (dato == "abdo") { FichaJugable a = J.Fichas != null ? J.Fichas.Jugable("abdo") : null; if (a != null && SistemaDisfraz.Yo != null) SistemaDisfraz.Yo.Poner(e.A, a.Indice, e.N); Humo(e.Pos.U(), e.A); }
                    else { carteles.Quitar(e.A, "nadie"); Flotante f = carteles.Nuevo(e.A, "nadie", "o2-fl-n", e.N); f.Sobre = 1.05f; f.Caja.Add(Kit.Texto("¿Y ese quién es?", "o2-fl-t tt")); Kit.Titulos(f.Caja); Humo(e.Pos.U(), e.A); } break;
                case "despertar": Despertar(dato, e); break;
            }
        }
        static void Humo(Vector3 p, int de) { if (Lanzar != null) Lanzar("teleport", p, 1.5f, de); }
        static string Regla(string k) { switch (k) { case "nadie_corre": return "Nadie corre"; case "agachados": return "Todos agachados"; case "nadie_habla": return "Nadie habla"; default: return "El último en agacharse toma"; } }
        static string NombrePolera(string k) { switch (k) { case "bulla": return "La de la Bulla"; case "colo": return "La del Colo"; case "seleccion": return "La de la selección"; case "arquero": return "La de arquero"; case "nino": return "Talla niño"; default: return "¡Está firmada!"; } }
        static Tono ColorPolera(string k) { switch (k) { case "bulla": return new Tono(0x3f6fe0); case "colo": return new Tono(0xf4f4f4); case "seleccion": return new Tono(0xe0402f); case "arquero": return new Tono(0x9be33a); case "nino": return new Tono(0xff8fc0); default: return new Tono(0xffd24f); } }
        /// <summary>Los que pasan en un lugar se marcan con una columna rosada; los que les pasan a todos, no.</summary>
        void Lance(string id, in Evento e)
        {
            if (e.N < 0.5f) { for (int i = 0; i < lugares.Count; i++) lugares[i].Queda = Mathf.Min(lugares[i].Queda, 0f); return; } switch (id) { case "temblor": case "ventolera": case "tengo_luz": case "kick": case "todos_abdo": case "cerro_ahora": case "medusa": return; }
            lugares.Add(new Lugar_ { Haz = new HazPunto(padre), Pos = e.Pos.U(), Queda = 14f, C = Kit.C(Tono.Rosa.Claro(0.15f)) });
        }
        static readonly string[] Maneras = { "himno", "El himno", "line", "¡LINE!", "alarmas", "Ocho alarmas", "arrobar", "Arrobas", "ian", "Ian ha despertado", "quorum", "Quórum" };
        void Despertar(string que, in Evento e)
        {
            if (que == "alarmas" && e.A == cuerpo && e.N >= 0f && e.N < 1f) tDormido = 3f; Flotante f = carteles.Buscar(e.A, "despertar"); if (e.N < 0f || e.N > 1.5f) { if (f != null) f.Queda = 0.2f; if (e.A == cuerpo) tDormido = 0f; return; }
            string nombre = null; for (int i = 0; i < Maneras.Length; i += 2) if (Maneras[i] == que) nombre = Maneras[i + 1]; if (nombre == null) return; int id = e.A; avance[id] = e.N;
            if (f == null) { f = carteles.Nuevo(id, "despertar", "o2-fl-n", 6f); f.Sobre = 0.95f; Dibujo d = new Dibujo((p, w, h) => { float k; avance.TryGetValue(id, out k); p.Rect(0f, 0f, w, h, new Tono(0x120f16), h * 0.5f); if (k > 0.02f) p.Rect(2f, 2f, Mathf.Max(h - 4f, (w - 4f) * Mathf.Clamp01(k)), h - 4f, Tono.Verde, h * 0.5f); }, "o2-fl-b"); barras[id] = d; f.Caja.Add(Kit.Texto(nombre, "o2-fl-t tt")); f.Caja.Add(d); Kit.Titulos(f.Caja); }
            f.Queda = 6f; Dibujo b; if (barras.TryGetValue(id, out b)) b.Repintar();
        }
        /// <summary>Si me hablaba a mí en la cara, quedan gotas en la pantalla.</summary>
        void Mojar(Vector3 boca, Vector3 ade, float largo)
        {
            Vector3 v = J.Partida.Mia != null ? J.Partida.Mia.Pos.U() - boca : Vector3.one * 99f; v.y = 0f; float d = v.magnitude; if (d > largo || d > 0.5f && Vector3.Dot(v / d, ade) < 0.8f) return; tLente = 2.6f; for (int i = 0; i < 16; i++) { gotas[i * 4] = Az(0.06f, 0.94f); gotas[i * 4 + 1] = Az(0.05f, 0.85f); gotas[i * 4 + 2] = Az(9f, 30f); gotas[i * 4 + 3] = Az(4f, 46f); } Kit.Ver(lente, true);
        }

        // ---------- cada cuadro ----------
        public override void Cuadro(float dt)
        {
            if (SistemaDisfraz.Yo != null) SistemaDisfraz.Yo.Devolver(); IPartida p = J.Partida; if (p == null || p.Run == null || p.Run.Fase != Fase.Run) return; if (p.Mia != null && !p.Mia.Es(Marca.Fantasma)) cuerpo = p.Mia.Id; if (capa == null) return; t += dt; Kit.Colgar(capa);
            Hablar(dt); Soplar(dt); Arder(p, dt);
            if (tBarrio > 0f) { tBarrio -= dt; } if (tLente > 0f) { tLente -= dt; lente.Repintar(); if (tLente <= 0f) Kit.Ver(lente, false); }
            if (tRegla > 0f) { tRegla -= dt; Kit.Poner(txtReglaT, Mathf.CeilToInt(Mathf.Max(0f, tRegla)).ToString()); Color c = Kit.C(Tono.Rojo); c.a = 0.65f + 0.35f * Mathf.Sin(t * 5f); aro.Cuadro(centroRegla, tRegla > 0f ? 15f : 0f, c); if (tRegla <= 0f) Kit.Ver(regla, false); }
            bool duermo = tDormido > 0f && p.Mia != null && (p.Mia.Es(Marca.Fantasma) || p.Mia.Pose == Estado.Durmiendo); if (tDormido > 0f) tDormido -= dt; Kit.Ver(sueno, duermo); if (duermo) { Kit.Alfa(sueno, tDormido * 3f); Keyboard k = Keyboard.current; if (k != null && k[Key.E].wasPressedThisFrame) { p.Mensaje("posponer"); tDormido = 0f; Kit.Suena("tic"); } }
        }
        /// <summary>Medio segundo de rociada por frase: un cono de gotas que caen donde la sala deja mojado el piso.</summary>
        void Hablar(float dt)
        {
            for (int i = bocas.Count - 1; i >= 0; i--)
            {
                Boca b = bocas[i]; EntidadVista n = J.Partida.Buscar(b.De); float antes = b.T; b.T += dt; if (b.T > 0.5f) { bocas.RemoveAt(i); continue; } bocas[i] = b; Vector3 o = b.Pos; if (n != null) o = n.Pos.U() + b.Ade * 0.3f + Vector3.up * Boca_; float piso = n != null ? n.Pos.Y : b.Pos.y - 1.4f; Vector3 lado = Vector3.Cross(Vector3.up, b.Ade);
                int van = Mathf.RoundToInt(b.T * PorSegundo) - Mathf.RoundToInt(antes * PorSegundo); for (int k = 0; k < van; k++)
                {
                    float ang = Az(-0.62f, 0.62f), l = b.Largo * Mathf.Sqrt(Az(0.06f, 1f)), sube = Az(0.4f, 2.1f), alto = Mathf.Max(0.5f, o.y - piso), vuela = (sube + Mathf.Sqrt(sube * sube + 2f * 9.8f * alto)) / 9.8f; Vector3 d = b.Ade * Mathf.Cos(ang) + lado * Mathf.Sin(ang);
                    agua.Agregar(new Gota { Pos = o + d * 0.08f, Vel = d * (l / vuela) + Vector3.up * sube, Color = Az() < 0.3f ? new Color32(255, 255, 255, 235) : new Color32(178, 222, 246, 215), Dura = vuela + 0.6f, Tam0 = Az(0.018f, 0.042f), Tam1 = Az(0.022f, 0.045f), Cae = 9.8f, Estira = 0.42f, Piso = piso, Salpica = true });
                }
                if (Az() < dt * 26f) agua.Agregar(new Gota { Pos = o + b.Ade * 0.15f, Vel = b.Ade * Az(1.2f, 2.6f) + lado * Az(-0.6f, 0.6f), Color = new Color32(226, 242, 252, 70), Dura = 0.45f, Tam0 = 0.06f, Tam1 = Az(0.25f, 0.4f), Roce = 3f });
            }
        }
        /// <summary>Rayas de aire y hojas alrededor de la cámara, todas para el mismo lado.</summary>
        void Soplar(float dt)
        {
            if (tViento <= 0f || J.Camara == null) return; tViento -= dt; sobra += dt * 75f; Vector3 c = J.Camara.transform.position + J.Camara.transform.forward * 7f, lado = Vector3.Cross(Vector3.up, viento); float piso = J.Partida.Mia != null ? J.Partida.Mia.Pos.Y : c.y - 2.5f;
            while (sobra >= 1f)
            {
                sobra -= 1f; Vector3 o = c - viento * Az(3f, 13f) + lado * Az(-11f, 11f); o.y = piso + Az(0.15f, 4.2f);
                if (Az() < 0.3f) agua.Agregar(new Gota { Hoja = true, Pos = o, Vel = viento * Az(7f, 12f) + Vector3.up * Az(-0.4f, 1.6f) + lado * Az(-1f, 1f), Color = Az() < 0.5f ? new Color32(150, 108, 58, 255) : new Color32(112, 134, 62, 255), Dura = Az(1.1f, 2f), Tam0 = 0.09f, Tam1 = 0.09f, Cae = 0.7f, Giro = Az(0f, 6f), Gira = Az(-14f, 14f) });
                else agua.Agregar(new Gota { Pos = o, Vel = viento * Az(17f, 25f), Color = new Color32(235, 240, 250, 62), Dura = Az(0.35f, 0.7f), Tam0 = 0.02f, Tam1 = 0.014f, Estira = 1.6f });
            }
        }
        void Arder(IPartida p, float dt)
        {
            for (int i = llamas.Count - 1; i >= 0; i--)
            {
                Llama l = llamas[i]; l.Queda -= dt; l.TLuz -= dt; EntidadVista e = p.Buscar(l.De); if (l.Queda <= 0f) { llamas.RemoveAt(i); continue; } if (e == null) { llamas[i] = l; continue; } Vector3 c = Kit.Cabeza(e) + Vector3.up * 0.12f; if (l.TLuz <= 0f) { l.TLuz = 0.25f; if (Alumbrar != null) Alumbrar(c, new Color(1f, 0.62f, 0.25f), 7f, 1.6f + Az(0f, 0.7f), 0.34f); } llamas[i] = l;
                if (Az() < dt * 46f) fuego.Agregar(new Gota { Pos = c + new Vector3(Az(-0.14f, 0.14f), 0f, Az(-0.14f, 0.14f)), Vel = e.Vel.U() * 0.35f + Vector3.up * Az(1.1f, 2.2f), Color = Az() < 0.4f ? new Color32(255, 214, 96, 200) : new Color32(255, 128, 40, 200), Dura = Az(0.3f, 0.6f), Tam0 = Az(0.12f, 0.2f), Tam1 = 0.02f, Roce = 0.8f });
            }
        }
        public override void CuadroTarde(float dt)
        {
            IPartida p = J.Partida; Camera c = J.Camara; if (p == null || c == null || capa == null || p.Run == null || p.Run.Fase != Fase.Run) return; if (tTemblor > 0f) Temblar(c.transform, dt); Apagon(c);
            agua.Avanzar(dt); fuego.Avanzar(dt); agua.Dibujar(c.transform); fuego.Dibujar(c.transform); carteles.Cuadro(p, c, dt, t);
            for (int i = lugares.Count - 1; i >= 0; i--) { Lugar_ l = lugares[i]; l.Queda -= dt; l.Haz.Cuadro(l.Pos, c.transform.position, l.C, l.Queda > 0f ? 1f : 0f, false, t, dt); if (l.Queda < -1.5f) { l.Haz.Quitar(); lugares.RemoveAt(i); } }
        }
        /// <summary>Parte fuerte, se calma y vuelve un par de veces.</summary>
        void Temblar(Transform c, float dt)
        {
            tTemblor -= dt; tRemezon -= dt; float f = Mathf.Clamp01(tTemblor) * (0.55f + 0.45f * Mathf.Sin(t * 1.7f)); if (tRemezon <= 0f) { tRemezon = 0.12f; if (Sacudir != null) Sacudir(c.position, 0.16f + 0.34f * f); if (Lanzar != null && Az() < 0.3f) Lanzar("polvo", c.position + c.forward * Az(3f, 12f) + c.right * Az(-6f, 6f) - Vector3.up * 1.6f, 2f, 0); }
            if (Sacudir != null) return; c.position += new Vector3(Mathf.PerlinNoise(t * 17f, 0f) - 0.5f, Mathf.PerlinNoise(0f, t * 19f) - 0.5f, Mathf.PerlinNoise(t * 15f, 5f) - 0.5f) * (0.24f * f); c.rotation *= Quaternion.Euler(0f, 0f, (Mathf.PerlinNoise(9f, t * 13f) - 0.5f) * 3.4f * f);
        }

        /// <summary>"¿Tengo luz?": 1 se prendió todo (tibio), 0 a oscuras, 2 parpadea.</summary>
        void Apagon(Camera c)
        {
            float a = tBarrio <= 0f ? 0f : Mathf.Clamp01(tBarrio) * Mathf.Clamp01((totalBarrio - tBarrio) * 2f); bool noche = barrio == 0 || barrio == 2 && Mathf.PerlinNoise(t * 7f, 3f) > 0.5f;
            oscuro.Cuadro(c, new Color(0.008f, 0.01f, 0.03f), barrio == 1 || !noche ? 0f : 0.86f * a); tibio.Cuadro(c, new Color(1f, 0.72f, 0.36f), barrio == 1 ? 0.075f * a : 0f);
        }

        // ---------- encima de la pantalla ----------
        void PintarLente(Pluma p, float w, float h)
        {
            float e = 2.6f - tLente, a = Mathf.Clamp01(tLente * 0.8f) * Mathf.Clamp01(e * 12f); for (int i = 0; i < 16; i++) { float r = gotas[i * 4 + 2], x = gotas[i * 4] * w, y = gotas[i * 4 + 1] * h + gotas[i * 4 + 3] * e * e * 0.7f; Tono c = new Tono(206, 232, 248); p.Elipse(x, y, r, r * 1.18f, c.Con(0.1f * a), c.Con(0.27f * a)); p.Elipse(x - r * 0.3f, y - r * 0.45f, r * 0.24f, r * 0.17f, new Tono(255, 255, 255).Con(0.75f * a), new Tono(255, 255, 255).Con(0.4f * a), -30f); }
        }
    }
}
