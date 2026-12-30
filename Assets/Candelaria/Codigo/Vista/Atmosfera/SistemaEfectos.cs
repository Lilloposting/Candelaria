using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Partículas de todo el juego: las claves de Efecto que manda la sala y las que se deducen de cómo se mueven los monitos (polvo, gotas, zetas, números).
    /// Otros sistemas pueden pedir una con SistemaEfectos.Lanzar. La cámara lee Temblor.
    /// </summary>
    public sealed class SistemaEfectos : Sistema
    {
        static SistemaEfectos yo;
        /// <summary>Sacudida de cámara, 0..1. La cámara la multiplica por lo que quiera mover (sugerido: 0.35 m y 2 grados, con ruido rápido).</summary>
        public static float Temblor { get; private set; }
        /// <summary>Remezón en un punto; llega menos si está lejos.</summary>
        public static void Sacudir(Vector3 pos, float fuerza) { if (yo == null || yo.J.Camara == null) return; float d = (pos - yo.Centro()).sqrMagnitude; Temblor = Mathf.Clamp01(Mathf.Max(Temblor, fuerza / (1f + d / 40f))); }
        /// <summary>Lanza un efecto por su clave (las del contrato y las de RecetasEfectos.Claves).</summary>
        public static void Lanzar(string clave, Vector3 pos, float n = 0f, int entidad = 0) { if (yo != null) yo.Visual(clave, pos, n, entidad); }
        /// <summary>Número flotante.</summary>
        public static void Numero(Vector3 pos, int valor, Color color, bool mas = false) { if (yo != null) RecetasEfectos.Numero(yo.motor, pos.C(), valor, RecursosAmbiente.T(color), 0.17f, mas); }

        sealed class Rastro { public Marca Marcas; public Estado Pose; public float Vy, Z, Camino, Alerta; public int Visto; }
        MotorParticulas motor; MallaViva malla; readonly Dictionary<int, Rastro> rastros = new Dictionary<int, Rastro>(); readonly List<int> viejos = new List<int>(); float reloj, tick, tLuz, hastaFlecha, tFlecha; V3 metaFlecha; int cuadro;
        static readonly TinteAire PolvoCalle = TinteAire.Hex(0xa8a6a4), PolvoTierra = TinteAire.Hex(0xb39670), PolvoPasto = TinteAire.Hex(0x97a07a), Rojo = TinteAire.Hex(0xff5a4a), Ambar = TinteAire.Hex(0xffe27a), Verde = TinteAire.Hex(0x86ec74);

        protected override void Crear() { yo = this; Temblor = 0f; motor = new MotorParticulas(1400) { Donde = DondeEsta }; malla = new MallaViva("Efectos", J.transform, motor.Malla, 2); }
        V3 DondeEsta(int id) { EntidadVista v = J.Partida != null ? J.Partida.Buscar(id) : null; return v != null ? v.Pos : new V3(0f, -500f, 0f); }
        Vector3 Centro() { return J.Partida != null && J.Partida.Mia != null ? J.Partida.Mia.Pos.U() : J.Camara.transform.position; }
        void Hacer(string clave, Vector3 pos, float n, int entidad) { if (string.IsNullOrEmpty(clave) || J.Camara == null || (pos - J.Camara.transform.position).sqrMagnitude > 90f * 90f) return; RecetasEfectos.Emitir(motor, clave, pos.C(), n, entidad); float r = RecetasEfectos.Remezon(clave, n); if (r > 0f) Sacudir(pos, r); }
        /// <summary>Una clave tal como la manda la sala. Los módulos dan la posición de los pies, de la cabeza o algo entremedio: aquí se dejan todas en los pies.</summary>
        void Visual(string clave, Vector3 pos, float n, int entidad)
        {
            if (string.IsNullOrEmpty(clave)) return; IPartida p = J.Partida; EntidadVista v = p != null && entidad != 0 ? p.Buscar(entidad) : null;
            if (clave == "flecha") { hastaFlecha = reloj + Mathf.Clamp(n, 1f, 12f); metaFlecha = pos.C(); tFlecha = 0f; return; }
            if (clave == "linea") { if (v != null) RecetasEfectos.Linea(motor, v.Pos, pos.C(), Mathf.Clamp(n, 2f, 20f)); return; }
            if (RecetasEfectos.EsDeCuerpo(clave)) pos = Pies(p, v, pos); Hacer(clave, pos, n, entidad);
        }
        static Vector3 Pies(IPartida p, EntidadVista v, Vector3 pos)
        {
            if (v != null && (v.Clase == Clase.Monito || v.Clase == Clase.Npc)) { float x = v.Pos.X - pos.x, z = v.Pos.Z - pos.z; if (x * x + z * z < 4f) return v.Pos.U(); }
            if (p == null || p.Mundo == null) return pos; float s = p.Mundo.Suelo(pos.x, pos.z, pos.y + 0.2f), alto = pos.y - s; return alto > 0.5f && alto < 2.6f ? new Vector3(pos.x, s, pos.z) : pos;
        }
        /// <summary>Mientras dure el dato, salen flechas del jugador hacia el lugar que le marcaron.</summary>
        void Flechas(float dt)
        {
            if (reloj >= hastaFlecha || J.Partida == null || J.Partida.Mia == null) return; tFlecha -= dt; if (tFlecha > 0f) return; tFlecha = 0.38f; V3 a = J.Partida.Mia.Pos; V2 d = metaFlecha.XZ - a.XZ; if (d.Largo2 > 6f) RecetasEfectos.Flecha(motor, a, Mate.Rumbo(d));
        }
        TinteAire Suelo(IMundo m, V3 p, out TipoSuelo t) { t = p.Y < SistemaAtmosfera.PisoInterior ? TipoSuelo.Adentro : m != null ? m.Tipo(p.X, p.Z) : TipoSuelo.Asfalto; return t == TipoSuelo.Pasto ? PolvoPasto : t == TipoSuelo.Tierra ? PolvoTierra : PolvoCalle; }

        public override void PartidaNueva(IPartida p) { motor.Limpiar(); rastros.Clear(); hastaFlecha = 0f; }
        public override void PartidaCerrada() { motor.Limpiar(); rastros.Clear(); Temblor = 0f; }
        public override void FaseNueva(Fase f) { if (f == Fase.Final && J.Partida != null && SistemaAudio.FinalBueno(J.Partida) && J.Camara != null) { Transform c = J.Camara.transform; Hacer("confeti", c.position + c.forward * 4f - Vector3.up, 0f, 0); } }

        // ---------- eventos ----------
        public override void AlEvento(in Evento e)
        {
            IPartida p = J.Partida; if (p == null) return; EntidadVista v = e.A != 0 ? p.Buscar(e.A) : null; Vector3 pos = v != null ? v.Pos.U() : e.Pos.U(); bool yoFui = p.Mia != null && e.A == p.Mia.Id;
            switch (e.Tipo)
            {
                case TipoEvento.Efecto: Visual(e.Txt, e.Pos.U(), e.N, e.A); break;
                case TipoEvento.Dano:
                    if (e.N >= 0.8f && (pos - Centro()).sqrMagnitude < 35f * 35f) RecetasEfectos.Numero(motor, (pos + Vector3.up * (yoFui ? 1.7f : 2f)).C(), Mathf.Max(1, Mathf.RoundToInt(e.N)), v != null && v.Clase == Clase.Monito ? Rojo : Ambar, Mathf.Clamp(0.12f + e.N * 0.003f, 0.12f, 0.24f), false);
                    if (e.N >= 4f) Hacer("golpe", pos, 0f, 0); if (yoFui) Sacudir(pos, Mathf.Clamp(0.12f + e.N / 45f, 0f, 0.75f)); break;
                case TipoEvento.Curar: if (e.N >= 2f) { Hacer("curar", pos, 0f, 0); RecetasEfectos.Numero(motor, (pos + Vector3.up * 1.8f).C(), Mathf.RoundToInt(e.N), Verde, 0.14f, true); } break;
                case TipoEvento.Golpe: { EntidadVista q = e.B != 0 ? p.Buscar(e.B) : null; if (q != null) { Hacer("golpe", (pos + q.Pos.U()) * 0.5f + Vector3.up * 0.1f, 0f, 0); if (yoFui) Sacudir(pos, 0.2f); } break; }
                case TipoEvento.Flop: { TipoSuelo t; TinteAire c = Suelo(p.Mundo, pos.C(), out t); RecetasEfectos.Polvo(motor, pos.C(), 8, 2f, c, 0.16f, 0.55f); Hacer("pelos", pos, 0f, 0); if (yoFui) Sacudir(pos, 0.45f); break; }
                case TipoEvento.Caido: Hacer("estrellas", pos - Vector3.up * 0.9f, 2.4f, 0); if (yoFui) Sacudir(pos, 0.6f); break;
                case TipoEvento.Revivido: Hacer("revivir", pos, 0f, 0); break;
                case TipoEvento.Muerto: Hacer("humo", pos, 1.4f, 0); break;
                case TipoEvento.Poder: Hacer("magia", pos, 0f, 0); break;
                case TipoEvento.Item: if (Mathf.RoundToInt(e.N) == 2) { if (e.Txt == "cafe" || e.Txt == "completo") Hacer("vapor", pos + Vector3.up * 1.2f, 0f, 0); else if (e.Txt == "petardo") { } else if (e.Txt == "curita" || e.Txt == "antibiotico") Hacer("curar", pos, 0f, 0); } break;
                case TipoEvento.Baile: Hacer("notas", pos, 0f, 0); break;
                case TipoEvento.Reja: if (e.N > 1.5f && p.Mundo != null && e.A >= 0 && e.A < p.Mundo.Casas.Count) { CasaAmigo h = p.Mundo.Casas[e.A]; Vector3 q = h.Reja.U(p.Mundo.Suelo(h.Reja.X, h.Reja.Z, 3f)); Hacer("chispas", q + Vector3.up, 0f, 0); Hacer("confeti", q, 0f, 0); } break;
                case TipoEvento.Jefa: if (e.N > 0.5f) { Hacer("onda", pos, 6f, 0); Sacudir(pos, 0.8f); } break;
            }
        }

        // ---------- cada cuadro ----------
        public override void Cuadro(float dt) { cuadro++; reloj += dt; Temblor = Temblor < 0.004f ? 0f : Temblor * Mathf.Exp(-4.6f * dt); motor.Cantidad = J.Opciones.Calidad <= 0 ? 0.5f : J.Opciones.Calidad == 1 ? 0.8f : 1f; }
        public override void CuadroTarde(float dt)
        {
            if (J.Camara == null) return; tick -= dt; if (tick <= 0f) { tick += 0.1f; if (tick < 0f) tick = 0f; Rastros(); Gotas(); } Flechas(dt); tLuz -= dt; if (tLuz <= 0f) { tLuz = 0.2f; Ambiente(); }
            motor.Avanzar(dt); Transform c = J.Camara.transform; motor.Armar(c.position.C(), c.right.C(), c.up.C(), c.forward.C()); malla.Subir();
        }
        /// <summary>Humo y polvo no brillan solos: toman la luz de relleno más las luces reales cercanas.</summary>
        void Ambiente()
        {
            Color a = SistemaAtmosfera.LuzAmbiente.linear; float r = a.r * 1.5f, g = a.g * 1.5f, b = a.b * 1.5f; Vector3 o = Centro() + Vector3.up; if (RenderSettings.sun != null && RenderSettings.sun.enabled) { Color s = RenderSettings.sun.color.linear * (RenderSettings.sun.intensity * 0.55f); r += s.r; g += s.g; b += s.b; }
            PresupuestoLuces l = SistemaAtmosfera.Luces; for (int i = 0; i < l.Casillas.Length; i++) { FuenteLuz f = l.Casillas[i]; if (f == null) continue; float d2 = Mathf.Max(2f, (f.Pos.U() - o).sqrMagnitude), q = d2 / (f.Alcance * f.Alcance); if (q >= 1f) continue; float k = f.Fuerza * f.Prendida * l.Peso[i] / d2 * (1f - q) * (1f - q) * 0.5f; TinteAire c = f.Color.Lineal; r += c.R * k; g += c.G * k; b += c.B * k; }
            // los faroles de la ciudad no son luces reales, pero igual alumbran el polvo
            List<FuenteLuz> h = l.Fuentes; for (int i = 0; i < h.Count; i++) { FuenteLuz f = h[i]; if (!f.SoloHalo || f.Prendida < 0.02f) continue; float dx = f.Pos.X - o.x, dz = f.Pos.Z - o.z, q = (dx * dx + dz * dz) / (f.Alcance * f.Alcance); if (q >= 1f) continue; float k = f.Prendida * (1f - q) * (1f - q) * 0.55f; TinteAire c = f.Color.Lineal; r += c.R * k; g += c.G * k; b += c.B * k; }
            motor.Ambiente = new TinteAire(Mathf.LinearToGammaSpace(Mathf.Clamp01(r)), Mathf.LinearToGammaSpace(Mathf.Clamp01(g)), Mathf.LinearToGammaSpace(Mathf.Clamp01(b)));
        }
        /// <summary>Diez veces por segundo: lo que deja cada cuerpo al moverse.</summary>
        void Rastros()
        {
            IPartida p = J.Partida; IList<EntidadVista> l = p != null ? p.Entidades : null; if (l == null) return; Vector3 cam = J.Camara.transform.position; bool llueve = !SistemaAtmosfera.Interior && p.Run != null && (p.Run.Mods & Modificador.Lluvia) != 0;
            for (int i = 0; i < l.Count; i++)
            {
                EntidadVista v = l[i]; if (v.Clase == Clase.Objeto) continue; Vector3 pos = v.Pos.U(); float d2 = (pos - cam).sqrMagnitude; if (d2 > 45f * 45f) continue; float rap = v.Vel.XZ.Largo; TipoSuelo t; TinteAire c = Suelo(p.Mundo, v.Pos, out t);
                Rastro s; bool nuevo = !rastros.TryGetValue(v.Id, out s); if (nuevo) rastros[v.Id] = s = new Rastro { Marcas = v.Marcas, Pose = v.Pose }; s.Visto = cuadro;
                if (v.Clase == Clase.Auto)
                {
                    V2 f = Mate.Dir(v.Rumbo); if (rap > 1.5f && (llueve || t == TipoSuelo.Tierra || t == TipoSuelo.Pasto)) { V3 q = v.Pos - f.Con(0f) * 1.6f; if (llueve) RecetasEfectos.Salpicon(motor, q, 2, 1.6f, 0.06f); else RecetasEfectos.Polvo(motor, q, 2, 1.4f, c, 0.26f, 0.45f); }
                    if (motor.Az.U() < 0.35f) { Particula h = new Particula { Pos = v.Pos - f.Con(0f) * 2.2f + new V3(0f, 0.35f, 0f), Vel = f.Con(0f) * -0.8f + new V3(0f, 0.35f, 0f), Forma = AtlasEfectos.Humo, Color = PolvoCalle, Dura = 0.9f, Tam0 = 0.08f, Tam1 = 0.32f, Alfa = 0.25f, Brillo = 1f, Opaca = true, Roce = 1.5f, Giro = motor.Az.U() * 6f }; motor.Agregar(h); }
                    continue;
                }
                if (v.Es(Marca.Invisible) || v.Es(Marca.Fantasma) || v.Pose == Estado.Adentro || v.Pose == Estado.EnAuto) { s.Marcas = v.Marcas; s.Pose = v.Pose; continue; }
                bool pisa = v.Pose == Estado.DePie; float az = motor.Az.U();
                if (pisa && rap > 4.3f) { s.Camino += rap * 0.1f; if (s.Camino > 1.5f) { s.Camino = 0f; V3 q = v.Pos - v.Vel.XZ.Normal.Con(0f) * 0.25f; if (t == TipoSuelo.Agua || llueve && az < 0.5f) RecetasEfectos.Salpicon(motor, q, 4, 1.4f, 0.05f); else { RecetasEfectos.Polvo(motor, q, v.Es(Marca.Turbo) ? 4 : 2, 0.6f, c, 0.10f, 0.42f); if (t == TipoSuelo.Pasto && az < 0.3f) RecetasEfectos.Emitir(motor, "hojas", q, 0f); } } }
                if (s.Pose == Estado.Aire && pisa && s.Vy < -3.5f) { if (t == TipoSuelo.Agua) RecetasEfectos.Salpicon(motor, v.Pos, 14, 2.6f, 0.08f); else RecetasEfectos.Polvo(motor, v.Pos, 6, 1.5f, c, 0.13f, 0.5f); if (v.EsMia) Sacudir(pos, Mathf.Clamp01((-s.Vy - 5f) / 14f)); }
                if (v.Es(Marca.Turbo) && rap > 3f) { Particula r = new Particula { Pos = v.Pos + new V3(motor.Az.S() * 0.3f, 0.4f + motor.Az.U() * 1.1f, motor.Az.S() * 0.3f), Vel = v.Vel * -0.35f, Forma = AtlasEfectos.Raya, Color = TinteAire.Hex(0xcfe8ff), Dura = 0.3f, Tam0 = 0.02f, Tam1 = 0.01f, Alto = 14f, Alfa = 0.7f, Brillo = 1.4f, Suma = 0.8f, Modo = ModoParticula.Estirada }; motor.Agregar(r); }
                if (v.Es(Marca.Mojado) && az < 0.4f) { Particula g = new Particula { Pos = v.Pos + new V3(motor.Az.S() * 0.3f, 0.5f + motor.Az.U() * 0.9f, motor.Az.S() * 0.3f), Vel = new V3(0f, -0.4f, 0f), Forma = AtlasEfectos.Gota, Color = TinteAire.Hex(0xa9d8f0), Dura = 0.45f, Tam0 = 0.035f, Tam1 = 0.03f, Alfa = 0.85f, Brillo = 1f, Peso = 8f, Opaca = true }; motor.Agregar(g); }
                if (v.Es(Marca.Encantada) && az < 0.18f) Uno("corazones", v.Pos, 1); if (v.Es(Marca.Peste) && az > 0.88f) RecetasEfectos.Emitir(motor, "burbujas", v.Pos, 0f); if (v.Es(Marca.Furiosa) && az > 0.94f) RecetasEfectos.Emitir(motor, "enojo", v.Pos, 0f, v.Id);
                s.Z -= 0.1f; if (s.Z <= 0f) { if (v.Pose == Estado.Durmiendo) { s.Z = 1.5f; RecetasEfectos.Emitir(motor, "zzz", v.Pos, 0f); } else if (v.Pose == Estado.Bailando) { s.Z = 0.9f; Uno("notas", v.Pos, 1); } else if (v.Pose == Estado.Aturdido) { s.Z = 1f; RecetasEfectos.Emitir(motor, "estrellas", v.Pos, 1f); } else if (v.EsMia && p.Yo != null && p.Yo.Curadera > Reglas.CuraderaTropieza) { s.Z = 1.3f; RecetasEfectos.Emitir(motor, "mareo", v.Pos, 0f); } }
                // te vieron: signo de exclamación y aviso
                s.Alerta -= 0.1f; if (!nuevo && v.Clase == Clase.Npc && v.Es(Marca.Persiguiendo) && (s.Marcas & Marca.Persiguiendo) == 0 && s.Alerta <= 0f) { s.Alerta = 6f; RecetasEfectos.Emitir(motor, "susto", v.Pos, 0f); SistemaAudio.TocarEn("alerta", pos + Vector3.up); }
                s.Marcas = v.Marcas; s.Pose = v.Pose; s.Vy = v.Vel.Y;
            }
            if (cuadro % 7 == 0) { viejos.Clear(); foreach (KeyValuePair<int, Rastro> k in rastros) if (cuadro - k.Value.Visto > 200) viejos.Add(k.Key); for (int i = 0; i < viejos.Count; i++) rastros.Remove(viejos[i]); }
        }
        /// <summary>Una sola pieza de una receta que normalmente bota varias.</summary>
        void Uno(string clave, V3 p, int n) { int antes = motor.N; RecetasEfectos.Emitir(motor, clave, p, 0f); if (motor.N > antes + n) motor.N = antes + n; }
        /// <summary>Gotas que revientan en el suelo cerca de la cámara.</summary>
        void Gotas()
        {
            IPartida p = J.Partida; if (p == null || p.Mundo == null || p.Run == null || (p.Run.Mods & Modificador.Lluvia) == 0) return; if (SistemaAtmosfera.Interior || p.Mia != null && p.Mia.Pose == Estado.Adentro) return; Vector3 o = Centro(); int n = J.Opciones.Calidad <= 0 ? 2 : J.Opciones.Calidad == 1 ? 5 : 9; Vector3 f = J.Camara.transform.forward; f.y = 0f; f = f.sqrMagnitude > 0.01f ? f.normalized * 4f : Vector3.zero;
            for (int i = 0; i < n; i++) { float a = motor.Az.U() * 6.283f, r = 9f * Mathf.Sqrt(motor.Az.U()), x = o.x + f.x + Mathf.Sin(a) * r, z = o.z + f.z + Mathf.Cos(a) * r; if (p.Mundo.Tipo(x, z) == TipoSuelo.Adentro) continue; RecetasEfectos.GotaPiso(motor, new V3(x, p.Mundo.Suelo(x, z, o.y + 3f), z)); }
        }
    }
}
