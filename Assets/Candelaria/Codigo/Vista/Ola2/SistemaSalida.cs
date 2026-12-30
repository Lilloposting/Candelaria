using System;
using System.Collections.Generic;
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Un muñeco suelto (guardia, El Wajeado) que presta el sistema de monitos. Solo Raiz es obligatoria.</summary>
    public sealed class MunecoSalida { public Transform Raiz; public Action<Vector3, float> Poner; public Action<Estado> Pose; public Action<string> Gesto; public Action Quitar; }

    /// <summary>
    /// La salida de Candelaria (Fase.Intro): todos los monitos saliendo curados, uno se cae y otro lo para, El Wajeado saluda desde el suelo, el guardia mira la hora
    /// y aparece el objetivo. Va ANTES de SistemaMonitos en Arranque: le cambia posición, velocidad y pose a las entidades y el sistema de monitos las anima solo.
    /// Mientras Activa sea true la cámara es de este sistema.
    /// </summary>
    public sealed class SistemaSalida : Sistema
    {
        public static SistemaSalida Yo { get; private set; }

        // ---------- enchufes (todos opcionales) ----------
        /// <summary>Id de entidad → raíz de su cuerpo dibujado. Con esto la salida funciona aunque este sistema corra después del de monitos, y los globos siguen la cabeza.</summary>
        public Func<int, Transform> RaizDe;
        /// <summary>Crea un muñeco de esa ficha ("guardia_candelaria", "el_wajeado") que no es parte de la partida. Sin esto esos dos no aparecen.</summary>
        public Func<string, MunecoSalida> CrearMuneco;
        /// <summary>Reparte un evento inventado aquí (Decir, Sonido, Efecto) a monitos, audio y efectos.</summary>
        public Action<Evento> Repartir;
        /// <summary>Hace un gesto con un monito de la partida: id y nombre ("Reir", "Recoger", "Usar", "Empujar").</summary>
        public Action<int, string> Gesto;

        /// <summary>true mientras dura la salida: la cámara de juego no debe moverse.</summary>
        public bool Activa { get; private set; }
        /// <summary>Segundos desde que se abrió la puerta.</summary>
        public float T { get; private set; }
        public Coreografia Baile { get; private set; }

        EscenarioSalida escenario; MunecoSalida guardia, wajeado; readonly List<PasoSalida> pasos = new List<PasoSalida>(); readonly Dictionary<int, int> cual = new Dictionary<int, int>(); int momento, van, son = 1; bool apreto, sello; float tArma;
        VisualElement capa, caidos, objetivo, modos, saltar, puntosSaltar; Label lugar, hora, titulo, casa, consejo; Dibujo barras, estallido; readonly List<VisualElement> tarjetas = new List<VisualElement>(); readonly GloboSalida[] globos = new GloboSalida[5]; int sigGlobo;
        sealed class GloboSalida { public VisualElement Raiz; public Label Txt; public int De; public float Queda, Edad; }

        protected override void Crear() { Yo = this; }
        public override void PartidaNueva(IPartida p) { Terminar(); }
        public override void PartidaCerrada() { Terminar(); }
        public override void FaseNueva(Fase f) { if (f == Fase.Intro) Partir(); else Terminar(); }

        void Partir()
        {
            Terminar(); Activa = true; T = 0f; tArma = 0f; momento = 0; van = 0; son = 1; apreto = false; sello = false; pasos.Clear(); cual.Clear(); tarjetas.Clear(); if (capa == null) Armar(); foreach (GloboSalida g in globos) { g.Queda = 0f; Kit.Ver(g.Raiz, false); }
            Kit.Colgar(capa); Kit.Ver(capa, true); caidos.Clear(); modos.Clear(); Kit.Ver(objetivo, false); Kit.Ver(modos, false); Kit.Clase(saltar, "o2-sa-ya", false);
        }
        void Terminar()
        {
            if (!Activa) return; Activa = false; Baile = null; if (escenario != null) escenario.Quitar(); escenario = null; if (guardia != null && guardia.Quitar != null) guardia.Quitar(); if (wajeado != null && wajeado.Quitar != null) wajeado.Quitar(); guardia = wajeado = null; if (capa != null) { Kit.Ver(capa, false); capa.RemoveFromHierarchy(); }
        }

        // ---------- armar la escena cuando ya llegaron todos ----------
        bool Preparar(float dt)
        {
            if (Baile != null) return true; IPartida p = J.Partida; if (p == null || p.Run == null || p.Mundo == null) return false; tArma += dt; List<QuienSale> l = new List<QuienSale>(); IList<EntidadVista> es = p.Entidades;
            for (int i = 0; i < es.Count; i++) { EntidadVista e = es[i]; if (e.Clase != Clase.Monito || e.Es(Marca.Fantasma)) continue; FichaJugable f = e.Modelo >= 0 && e.Modelo < p.Fichas.Jugables.Count ? p.Fichas.Jugables[e.Modelo] : null; l.Add(new QuienSale { Id = e.Id, Meta = e.Pos, Curadera = e.Extra > 0 ? e.Extra : e.EsMia && p.Yo != null && p.Yo.Curadera > 0f ? p.Yo.Curadera : 45f + (e.Id * 37 + Math.Abs(p.Run.Semilla % 97)) % 33, Frase = f != null && f.Frases.Count > 0 ? f.Frases[(Math.Abs(p.Run.Semilla) + e.Id) % f.Frases.Count] : "" }); }
            if (l.Count == 0 || l.Count < p.Run.Total && tArma < 0.7f) return false; l.Sort((a, b) => a.Id.CompareTo(b.Id));        // mismo orden en todos los computadores
            Lugar c = p.Mundo.BuscarLugar("candelaria"); V2 puerta = c != null ? c.Entrada : l[0].Meta.XZ; float rumbo = c != null ? c.RumboEntrada : 0f; IMundo mundo = p.Mundo; Baile = new Coreografia(l, puerta, rumbo, p.Run.Semilla, (x, z) => mundo.Suelo(x, z, 3f));
            pasos.Clear(); for (int i = 0; i < l.Count; i++) { cual[l[i].Id] = i; pasos.Add(new PasoSalida()); } V3 pie = Baile.Local(0f, 0f, 0f); escenario = new EscenarioSalida(pie.U(), rumbo, Baile.PosWajeado.U());
            guardia = Muneco("guardia_candelaria", Baile.PosGuardia, Baile.RumboGuardia, Estado.DePie); wajeado = Muneco("el_wajeado", Baile.PosWajeado, Baile.RumboWajeado, Estado.Durmiendo); Llenar(p); return true;
        }
        MunecoSalida Muneco(string ficha, V3 pos, float rumbo, Estado pose)
        {
            if (CrearMuneco == null) return null; MunecoSalida m = CrearMuneco(ficha); if (m == null) return null; if (m.Poner != null) m.Poner(pos.U(), rumbo * Mathf.Rad2Deg); else if (m.Raiz != null) m.Raiz.SetPositionAndRotation(pos.U(), Ejes.Giro(rumbo)); if (m.Pose != null) m.Pose(pose); return m;
        }

        // ---------- cada cuadro ----------
        public override void AlEvento(in Evento e)
        {
            if (!Activa || e.Tipo != TipoEvento.Efecto || e.Txt == null || !e.Txt.StartsWith("salida|", StringComparison.Ordinal)) return; string[] p = Kit.Partes(e.Txt, 3); int a, b; if (int.TryParse(p[1], out a)) van = a; if (int.TryParse(p[2], out b)) son = Mathf.Max(1, b); PintarSaltar(); Kit.Suena("tic");
        }
        public override void Cuadro(float dt)
        {
            if (!Activa) return; IPartida p = J.Partida; if (p == null || p.Run == null) return; Kit.Colgar(capa); if (!Preparar(dt)) return; T += dt; float real = p.Run.TFase; if (real > 0f && real < 30f && Mathf.Abs(real - T) > 0.8f) T = real;
            IList<EntidadVista> es = p.Entidades; for (int i = 0; i < Baile.Gente.Count; i++) pasos[i] = Baile.Paso(Baile.Gente[i], T);
            for (int i = 0; i < es.Count; i++)
            {
                EntidadVista e = es[i]; int k; if (!cual.TryGetValue(e.Id, out k)) continue; PasoSalida s = pasos[k]; e.Pos = s.Pos; e.Vel = s.Vel; e.Rumbo = s.Rumbo; e.Pose = s.Afuera ? s.Pose : Estado.Adentro; e.TPose = s.TPose; e.Extra = (byte)Mathf.Clamp(Baile.Gente[k].Curadera, 0f, 100f); e.Nueva = false; e.EsMia = false; e.Marcas &= ~Marca.Linterna;        // EsMia: si no, el propio daría vuelta la cabeza hacia donde mira la cámara
            }
            while (momento < Baile.Momentos.Count && Baile.Momentos[momento].T <= T) { if (T - Baile.Momentos[momento].T < 0.6f) Hacer(Baile.Momentos[momento]); momento++; }
            escenario.Cuadro(T); Pantalla(p, dt); Teclas(p);
        }
        void Hacer(Momento m)
        {
            Evento e = new Evento { Pos = m.Pos, Txt = m.Txt, N = 1f, Para = -1, A = m.Quien > 0 ? m.Quien : 0 }; MunecoSalida mu = m.Quien == Coreografia.Guardia ? guardia : m.Quien == Coreografia.Wajeado ? wajeado : null;
            switch (m.Que)
            {
                case "sonido": e.Tipo = TipoEvento.Sonido; if (Repartir != null) Repartir(e); break;
                case "efecto": e.Tipo = TipoEvento.Efecto; if (Repartir != null) Repartir(e); break;
                case "gesto": if (mu != null) { if (mu.Gesto != null) mu.Gesto(m.Txt); } else if (Gesto != null && m.Quien > 0) Gesto(m.Quien, m.Txt); break;
                case "decir": if (m.Quien < 0 && mu == null) break; if (m.Quien > 0 && Repartir != null) { e.Tipo = TipoEvento.Decir; Repartir(e); } Globo(m.Quien, m.Txt); break;
            }
        }
        void Teclas(IPartida p)
        {
            if (apreto || T < 0.4f || J.EnPausa) return; Keyboard k = Keyboard.current; Mouse r = Mouse.current; if (k != null && (k[Key.Space].wasPressedThisFrame || k[Key.Enter].wasPressedThisFrame || k[Key.E].wasPressedThisFrame) || r != null && r.leftButton.wasPressedThisFrame) { apreto = true; van = Mathf.Max(1, van); p.Mensaje("saltar", 1); Kit.Clase(saltar, "o2-sa-ya", true); PintarSaltar(); Kit.Suena("clic"); }
        }
        public override void CuadroTarde(float dt)
        {
            if (!Activa || Baile == null) return; IPartida p = J.Partida; if (p == null) return;
            if (RaizDe != null) for (int i = 0; i < Baile.Gente.Count; i++) { Transform r = RaizDe(Baile.Gente[i].Id); if (r != null) r.position = pasos[i].Pos.U(); }
            Camera c = J.Camara; if (c == null) return; V3 de, a; float fov; Baile.Camara(T, out de, out a, out fov); c.transform.position = de.U(); c.transform.rotation = Quaternion.LookRotation(a.U() - de.U(), Vector3.up); c.fieldOfView = fov; Globos(c, dt);
        }

        // ---------- pantalla ----------
        void Armar()
        {
            barras = new Dibujo((q, w, h) => { float k = Kit.Frena(T * 1.8f) * h * 0.095f; q.Rect(0f, 0f, w, k, new Tono(0x06050a)); q.Rect(0f, h - k, w, k, new Tono(0x06050a)); if (T > Coreografia.TTitulo - 0.4f) { float o = Mathf.Clamp01((T - Coreografia.TTitulo + 0.4f) * 2f); q.Degradado(0f, h * 0.42f, w, h * 0.58f, new Tono(6, 5, 14, 0), new Tono(6, 5, 14, 0), new Tono(6, 5, 14, (int)(225 * o)), new Tono(6, 5, 14, (int)(225 * o))); } }, "o2-todo");
            hora = Kit.Texto("4:07 AM", "o2-sa-h tt"); lugar = Kit.Texto("Candelaria cerró", "o2-sa-l"); caidos = Kit.Caja("o2-sa-c"); titulo = Kit.Texto("VUELVE A TU CASA", "o2-sa-t tt"); casa = Kit.Texto("", "o2-sa-ca tt"); consejo = Kit.Texto("Donde te duermas, ese es tu final", "o2-sa-co");
            estallido = new Dibujo((q, w, h) => { float k = T - Coreografia.TTitulo; if (k < 0f || k > 0.7f) return; float a = 1f - k / 0.7f; for (int i = 0; i < 22; i++) { float g = i * 16.4f + 4f, r0 = 220f + k * 520f, l = 60f * a; float co = Mathf.Cos(g * Mathf.Deg2Rad), se = Mathf.Sin(g * Mathf.Deg2Rad) * 0.42f; q.Linea(w * 0.5f + co * r0, h * 0.5f + se * r0, w * 0.5f + co * (r0 + l), h * 0.5f + se * (r0 + l), 6f * a + 1f, (i % 3 == 0 ? Tono.Rosa : i % 3 == 1 ? Tono.Ambar : Tono.Crema).Con(a)); } }, "o2-todo");
            objetivo = Kit.Caja("o2-sa-o", estallido, titulo, casa, consejo); modos = Kit.Caja("o2-sa-m"); puntosSaltar = Kit.Caja("o2-fila"); saltar = Kit.Caja("o2-sa-s", Kit.Tecla("Espacio"), Kit.Texto("Saltar", "o2-sa-st"), puntosSaltar);
            capa = Kit.Capa("Salida"); capa.Add(barras); capa.Add(caidos); capa.Add(objetivo); capa.Add(modos); capa.Add(Kit.Caja("o2-sa-r", hora, lugar)); capa.Add(saltar); for (int i = 0; i < globos.Length; i++) { GloboSalida g = globos[i] = new GloboSalida(); g.Txt = Kit.Texto("", "o2-gl-t"); g.Raiz = Kit.Movil(Kit.Caja("o2-gl", Kit.Caja("o2-gl-c", Kit.Caja("o2-gl-b", g.Txt), new Dibujo((q, w, h) => q.Convexo(new Tono(0xfdf6e2), 0f, 0f, w, 0f, w * 0.42f, h), "o2-gl-k")))); capa.Add(g.Raiz); }
            Kit.Titulos(capa);
        }
        void Llenar(IPartida p)
        {
            EstadoRun r = p.Run; caidos.Clear(); tarjetas.Clear(); caidos.Add(Kit.Texto(r.Caidos.Count == 0 ? "Hoy salieron todos" : r.Caidos.Count == 1 ? "Murió en el proceso" : "Murieron en el proceso", "o2-sa-ct tt")); tarjetas.Add(caidos[0]); Kit.Alfa(caidos[0], 0f);
            for (int i = 0; i < r.Caidos.Count && i < 6; i++) { string[] x = Kit.Partes(r.Caidos[i], 2); FichaJugable f = p.Fichas.Jugable(x[0]); VisualElement v = Kit.Caja("o2-sa-cc", Kit.Caja("o2-sa-cf", Kit.Cara(f, 52f)), Kit.Caja("o2-crece", Kit.Texto(f != null ? f.Nombre : Kit.Primera(x[0]), "o2-sa-cn tt"), Kit.Texto(x[1], "o2-sa-cx"))); Kit.Alfa(v, 0f); caidos.Add(v); tarjetas.Add(v); }
            Kit.Titulos(caidos); EntidadVista yo = p.Mia; FichaJugable mia = yo != null && yo.Modelo >= 0 && yo.Modelo < p.Fichas.Jugables.Count ? p.Fichas.Jugables[yo.Modelo] : null; CasaAmigo c = mia != null ? p.Mundo.BuscarCasa(mia.Id) ?? p.Mundo.BuscarCasa(mia.Nombre) : null;
            if (c == null) { casa.text = mia != null && mia.CasaCalle != "" ? mia.CasaCalle : "Nadie sabe bien dónde queda"; consejo.text = "La tuya queda fuera del mapa: duerme donde un amigo. Donde te duermas, ese es tu final"; }
            else { float d = V2.Dist(Baile.PosCaida.XZ, c.Reja); casa.text = (c.Calle != "" ? c.Calle : Kit.Primera(c.Apodo)) + (c.Afuera ? "" : "  ·  " + Kit.Metros(d)); consejo.text = c.Lejos || c.Afuera ? "Ahí solo se llega en Uber y nadie tiene plata. Donde te duermas, ese es tu final" : "Haz paradas o te duermes en el camino. Donde te duermas, ese es tu final"; }
            modos.Clear(); if (r.Mods != Modificador.Nada) foreach (KeyValuePair<Modificador, string> m in Mods) if ((r.Mods & m.Key) != 0) modos.Add(Kit.Texto(m.Value, "o2-sa-mo tt")); Kit.Titulos(modos); PintarSaltar();
        }
        static readonly Dictionary<Modificador, string> Mods = new Dictionary<Modificador, string> { { Modificador.CorteDeLuz, "Corte de luz" }, { Modificador.Lluvia, "Lluvia" }, { Modificador.Niebla, "Niebla" }, { Modificador.PartidoCDA, "Partido en el CDA" }, { Modificador.ControlPacos, "Control de pacos" }, { Modificador.PuenteCortado, "Puente cortado" }, { Modificador.NocheDeMinas, "Noche de minas" }, { Modificador.UberCaro, "Uber caro" }, { Modificador.Quiltros, "Quiltros sueltos" }, { Modificador.Velaton, "Velatón" } };
        void PintarSaltar()
        {
            int n = son; if (son <= 1 && J.Partida != null && J.Partida.Run != null) { n = 0; foreach (JugadorRun j in J.Partida.Run.Jugadores) if (!j.EsBot) n++; } puntosSaltar.Clear(); if (n < 2) return; for (int i = 0; i < n && i < 8; i++) puntosSaltar.Add(Kit.Caja(i < van ? "o2-sa-p o2-sa-pi" : "o2-sa-p"));
        }
        void Pantalla(IPartida p, float dt)
        {
            if (T < 0.8f || T > Coreografia.TTitulo - 0.5f && T < Coreografia.TTitulo + 0.4f) barras.Repintar(); float a = Mathf.Clamp01((T - 0.3f) * 3f) * Mathf.Clamp01((3.4f - T) * 3f); Kit.Alfa(hora, a); Kit.Alfa(lugar, a);
            float sale = Mathf.Clamp01((5.9f - T) * 4f); for (int i = 0; i < tarjetas.Count; i++) { float k = Mathf.Clamp01((T - 0.75f - i * 0.36f) * 4.5f); Kit.Alfa(tarjetas[i], k * sale); Kit.Mover(tarjetas[i], (1f - Kit.Rebote(k)) * 70f + (1f - sale) * 60f, 0f); }
            float t = T - Coreografia.TTitulo; if (t >= 0f)
            {
                if (!sello) { sello = true; Kit.Ver(objetivo, true); Kit.Ver(modos, modos.childCount > 0); Kit.Suena("destino"); } if (t < 0.8f) estallido.Repintar(); float k = Mathf.Clamp01(t * 5f), golpe = t > 0.2f ? Mathf.Exp(-(t - 0.2f) * 7f) * Mathf.Sin(t * 60f) : 0f;
                Kit.Escala(titulo, Mathf.Lerp(2.1f, 1f, k * k)); Kit.Alfa(titulo, t * 9f); Kit.Mover(titulo, golpe * 7f, 0f); Kit.Giro(titulo, -1.6f + Mathf.Sin(T * 1.3f) * 0.7f); float q = Mathf.Clamp01((t - 0.55f) * 4f); Kit.Alfa(casa, q); Kit.Mover(casa, 0f, (1f - Kit.Rebote(q)) * 26f); Kit.Alfa(consejo, (t - 0.95f) * 3f); Kit.Alfa(modos, (t - 1.2f) * 3f);
            }
            Kit.Alfa(saltar, Mathf.Clamp01((T - 1f) * 2f) * (T > Coreografia.Dura - 0.5f ? 0f : 1f));
        }
        void Globo(int de, string txt) { GloboSalida g = globos[sigGlobo]; sigGlobo = (sigGlobo + 1) % globos.Length; g.De = de; g.Txt.text = txt; g.Edad = 0f; g.Queda = 1.5f + txt.Length * 0.035f; Kit.Ver(g.Raiz, true); g.Raiz.BringToFront(); }
        void Globos(Camera c, float dt)
        {
            for (int i = 0; i < globos.Length; i++)
            {
                GloboSalida g = globos[i]; if (g.Queda <= 0f) { if (Kit.SeVe(g.Raiz)) Kit.Ver(g.Raiz, false); continue; } g.Queda -= dt; g.Edad += dt; Vector3 m; if (g.De == Coreografia.Guardia) m = Baile.PosGuardia.U() + Vector3.up * 2.35f; else if (g.De == Coreografia.Wajeado) m = Baile.PosWajeado.U() + Vector3.up * 0.95f; else { int k; if (!cual.TryGetValue(g.De, out k)) { g.Queda = 0f; continue; } m = pasos[k].Pos.U() + Vector3.up * (pasos[k].Pose == Estado.Flop ? 0.95f : 2.05f); }
                Vector2 q; bool ver = Kit.APantalla(c, m, out q); Kit.Mover(g.Raiz, Mathf.Clamp(q.x, 170f, Kit.Ancho - (T < 5.6f ? 590f : 170f)), Mathf.Clamp(q.y, 170f, Kit.Alto - 150f)); Kit.Escala(g.Raiz, Mathf.Lerp(0.4f, 1f, Kit.Rebote(g.Edad * 5f))); Kit.Alfa(g.Raiz, ver ? Mathf.Clamp01(g.Queda * 5f) : 0f);
            }
        }
    }
}
