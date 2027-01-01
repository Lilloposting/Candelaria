using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using Am = Cande.Amanecer;

namespace Cande.Vista
{
    /// <summary>
    /// El amanecer: una maqueta 3D del lugar donde quedó cada uno, con el monito durmiendo y sus cosas. Sale sola cuando termina mi noche y, en Fase.Final, una por cada lugar donde hubo gente.
    /// También se puede pedir con Mostrar. Usa su propia cámara, lejos del mapa, y tapa todo mientras está. Las maquetas están en Resources/Datos/amaneceres.txt.
    /// </summary>
    public sealed class SistemaAmanecer : Sistema
    {
        public static SistemaAmanecer Yo { get; private set; }
        /// <summary>Hay una escena en pantalla o por entrar. Conexiones lo pasa a SistemaUI.Ocupa y a SistemaCamara.Ceder.</summary>
        public bool Mostrando { get { return ahora != null || cola.Count > 0; } }
        /// <summary>false: solo aparece cuando alguien llama a Mostrar.</summary>
        public bool Automatico = true;
        /// <summary>Segundos: mi escena, cada una de la noche del grupo y lo que se espera desde que me duermo hasta que aparece.</summary>
        public float Dura = 9.5f, DuraGrupo = 5f, Espera = 2.6f;
        /// <summary>Máximo de escenas seguidas en Fase.Final (primero los lugares con más gente; el mío siempre va y es el último).</summary>
        public int Tope = 3;
        /// <summary>Para el audio: recibe "amanecer" al empezar cada escena.</summary>
        public Action<string> Sonar;
        /// <summary>Terminó la última escena de la fila (o la saltaron).</summary>
        public Action AlTerminar;

        sealed class Turno { public Am.Maqueta M; public List<int> Quien; public string Clave = "", Cuenta = ""; public float Dura; public bool Mio; public Task<Am.Escena> T; }
        enum Paso { Nada, Tapa, Espera, Ve, Sale, Destapa }

        static readonly Vector3 Sitio = new Vector3(0f, -3000f, 0f); const float Corre = 1.35f;
        Dictionary<string, Am.Maqueta> maquetas; readonly Queue<Turno> cola = new Queue<Turno>(); readonly HashSet<string> vistos = new HashSet<string>(); Turno ahora; Paso paso; float t; MaquetaVista vista; CartelAmanecer cartel; Camera camara; Transform raiz; Material solido, haz; bool camaraEra, apagada;
        readonly Dictionary<string, Task<Am.Escena>> hechas = new Dictionary<string, Task<Am.Escena>>(); readonly List<string> orden = new List<string>(); float tMio = -1f, tFinal = -1f; string mioFinal = "", mioDonde = "";

        protected override void Crear()
        {
            Yo = this; TextAsset a = Resources.Load<TextAsset>("Datos/amaneceres"); if (a == null) { Debug.LogError("Falta Resources/Datos/amaneceres.txt"); maquetas = new Dictionary<string, Am.Maqueta>(); return; }
            maquetas = Am.Amaneceres.Cargar(a.text, J.Fichas); Shader s = Resources.Load<Shader>("Shaders/CandeAmanecer"), h = Resources.Load<Shader>("Shaders/CandeAmanecerHaz"); if (s == null || h == null) { Debug.LogError("Faltan los shaders CandeAmanecer"); maquetas.Clear(); return; }
            solido = new Material(s) { name = "Amanecer", hideFlags = HideFlags.DontSave }; haz = new Material(h) { name = "Amanecer haz", hideFlags = HideFlags.DontSave };
        }

        // ---------- pedir ----------
        /// <summary>Pone una escena en la fila. finalId: id de Finales ("mi_casa", "copec", "preso"…) o "casa". casaApodo: de quién es la casa (id de ficha, nombre, apodo o CasaAmigo.Apodo); se ignora si el final tiene su propia maqueta. monitos: índices de Catalogo.Jugables, el primero es el protagonista.</summary>
        public void Mostrar(string finalId, string casaApodo, IList<int> monitos) { Turno x = Nuevo(finalId, casaApodo, monitos, Dura); if (x != null) cola.Enqueue(x); }
        /// <summary>Arma y hornea una escena en otro hilo para que después entre sin esperar.</summary>
        public void Preparar(string finalId, string casaApodo, IList<int> monitos) { Turno x = Nuevo(finalId, casaApodo, monitos, Dura); if (x != null) Hornear(x); }
        /// <summary>Corta todo ahora mismo y devuelve la cámara.</summary>
        public void Cerrar() { cola.Clear(); tMio = tFinal = -1f; bool habia = ahora != null; Desmontar(); ahora = null; paso = Paso.Nada; if (cartel != null) cartel.Ver(false); if (!habia) return; J.Ocupado = false; if (AlTerminar != null) AlTerminar(); }
        /// <summary>Hay una maqueta para esto.</summary>
        public bool Existe(string finalId, string casaApodo) { return maquetas != null && Am.Amaneceres.Elegir(maquetas, finalId, IdCasa(casaApodo), "") != null; }

        string IdCasa(string casa)
        {
            if (string.IsNullOrEmpty(casa)) return ""; if (casa.StartsWith("casa:", StringComparison.Ordinal)) casa = casa.Substring(5); string id = Am.Amaneceres.IdFicha(J.Fichas, casa); if (id != "") return id;
            CasaAmigo c = J.Partida != null && J.Partida.Mundo != null ? J.Partida.Mundo.BuscarCasa(casa) : null; return c != null ? Am.Amaneceres.IdFicha(J.Fichas, c.Apodo) : "";
        }
        Turno Nuevo(string final, string casa, IList<int> monitos, float dura)
        {
            if (maquetas == null || maquetas.Count == 0) return null; List<int> q = new List<int>(); if (monitos != null) foreach (int i in monitos) if (i >= 0 && i < J.Fichas.Jugables.Count && !q.Contains(i)) q.Add(i);
            Am.Maqueta m = Am.Amaneceres.Elegir(maquetas, final, IdCasa(casa), q.Count > 0 ? J.Fichas.Jugables[q[0]].Id : ""); if (m == null) { Debug.LogWarning("No hay amanecer para " + final + " / " + casa); return null; }
            StringBuilder s = new StringBuilder(m.Id); foreach (int i in q) s.Append(' ').Append(i); return new Turno { M = m, Quien = q, Dura = dura, Clave = s.ToString() };
        }
        void Hornear(Turno x)
        {
            if (x.T != null) return; if (hechas.TryGetValue(x.Clave, out x.T) && !x.T.IsFaulted) return; Am.Maqueta m = x.M; Catalogo c = J.Fichas; int[] q = x.Quien.ToArray(); int cal = J.Opciones != null ? J.Opciones.Calidad : 2, pelo = cal <= 0 ? 3 : cal == 1 ? 5 : 7;
            List<int> fuera = new List<int>(); if (J.Partida != null && J.Partida.Run != null) foreach (JugadorRun j in J.Partida.Run.Jugadores) { FichaJugable f = c.Jugable(j.Ficha); if (f != null && !x.Quien.Contains(f.Indice)) fuera.Add(f.Indice); }
            x.T = Task.Run(() => { Am.Escena e = Am.Amaneceres.Construir(m, c, q, true, fuera); e.Pelaje(pelo); return e; }); hechas[x.Clave] = x.T; orden.Remove(x.Clave); orden.Add(x.Clave); while (orden.Count > 6) { hechas.Remove(orden[0]); orden.RemoveAt(0); }
        }

        // ---------- partida ----------
        public override void PartidaNueva(IPartida p) { Cerrar(); Olvidar(); }
        public override void PartidaCerrada() { Cerrar(); Olvidar(); }
        void Olvidar() { vistos.Clear(); hechas.Clear(); orden.Clear(); mioFinal = mioDonde = ""; tMio = tFinal = -1f; }
        public override void FaseNueva(Fase f)
        {
            if (f == Fase.Lobby || f == Fase.Intro) { Cerrar(); Olvidar(); } else if (f == Fase.Final && Automatico) { tMio = -1f; tFinal = 0.4f; }
        }
        public override void AlEvento(in Evento e)
        {
            IPartida p = J.Partida; if (!Automatico || p == null || p.Run == null) return; bool jugando = p.Run.Fase == Fase.Run;
            if (e.Tipo == TipoEvento.Final && e.Para == p.MiSlot && e.Para >= 0)
            {
                string id = e.Txt ?? ""; int i = id.IndexOf('|'); if (i >= 0) id = id.Substring(0, i); FichaFinal f = Finales.Buscar(id); if (f == null || f.Tipo == TipoFinal.Especial && (maquetas == null || !maquetas.ContainsKey(id)) || id == "todos_juntos") return; mioFinal = id;          // un especial con maqueta propia (los conos) tapa a la casa if (!jugando || e.N > 0.5f) return; JugadorRun y = Mio(p); if (y != null && y.Donde != "") mioDonde = y.Donde; if (tMio < 0f) tMio = Espera; Adelantar(p);
            }
            else if (!jugando) return;
            else if (e.Tipo == TipoEvento.Dormido && e.N > 1.5f && p.Yo != null && e.A == p.Yo.MonitoId) { mioDonde = e.Txt ?? ""; if (tMio < 0f) tMio = Espera; Adelantar(p); }
            else if (e.Tipo == TipoEvento.Revivido && p.Yo != null && e.A == p.Yo.MonitoId) { tMio = -1f; mioFinal = mioDonde = ""; if (ahora != null && ahora.Mio) Cerrar(); }
        }
        static JugadorRun Mio(IPartida p) { foreach (JugadorRun j in p.Run.Jugadores) if (j.Slot == p.MiSlot) return j; return null; }
        /// <summary>Mi escena: donde quedé yo, con los que ya duermen en la misma parte.</summary>
        Turno DelMio(IPartida p)
        {
            JugadorRun y = Mio(p); if (y == null) return null; string donde = mioDonde != "" ? mioDonde : y.Donde, final = mioFinal; if (final == "") { FichaFinal f = Finales.De(donde, y.Ficha, p.Mundo); final = f != null ? f.Id : "calle"; }
            List<int> q = new List<int>(); Suma(q, y.Ficha); if (donde != "") foreach (JugadorRun j in p.Run.Jugadores) if (j != y && j.Donde == donde) Suma(q, j.Ficha); Turno x = Nuevo(final, Cosas.Tipo(donde) == "casa" ? Cosas.De(donde) : "", q, Dura); if (x != null) x.Mio = true; return x;
        }
        void Adelantar(IPartida p) { Turno x = DelMio(p); if (x != null) Hornear(x); }
        void Suma(List<int> q, string ficha) { FichaJugable f = J.Fichas.Jugable(ficha); if (f != null && !q.Contains(f.Indice)) q.Add(f.Indice); }

        /// <summary>Fase.Final: una escena por lugar.</summary>
        void NocheDelGrupo(IPartida p)
        {
            Dictionary<string, Turno> por = new Dictionary<string, Turno>(); List<Turno> l = new List<Turno>(); JugadorRun y = Mio(p); List<JugadorRun> js = new List<JugadorRun>(p.Run.Jugadores); if (y != null) { js.Remove(y); js.Insert(0, y); }
            foreach (JugadorRun j in js)
            {
                string donde = j.Donde ?? ""; if (donde == "" && j.Vivo && !j.Llego) continue; FichaFinal f = Finales.De(donde == "" ? "noqueado" : donde, j.Ficha, p.Mundo); FichaJugable d = J.Fichas.Jugable(j.Ficha); if (j == y && mioFinal != "") f = Finales.Buscar(mioFinal) ?? f; if (f == null || d == null) continue;
                Turno n = Nuevo(f.Id, Cosas.Tipo(donde) == "casa" ? Cosas.De(donde) : "", new[] { d.Indice }, DuraGrupo), x; if (n == null) continue; if (por.TryGetValue(n.M.Id, out x)) { if (!x.Quien.Contains(d.Indice)) x.Quien.Add(d.Indice); } else { por[n.M.Id] = x = n; l.Add(x); } if (j == y) x.Mio = true;
            }
            foreach (Turno x in l) { StringBuilder s = new StringBuilder(x.M.Id); foreach (int i in x.Quien) s.Append(' ').Append(i); x.Clave = s.ToString(); }
            l.RemoveAll(x => vistos.Contains(x.Clave) || ahora != null && ahora.Clave == x.Clave); List<Turno> mios = l.FindAll(x => x.Mio), otros = l.FindAll(x => !x.Mio); for (int i = 1; i < otros.Count; i++) { Turno x = otros[i]; int k = i - 1; while (k >= 0 && otros[k].Quien.Count < x.Quien.Count) { otros[k + 1] = otros[k]; k--; } otros[k + 1] = x; }
            while (otros.Count > 0 && otros.Count + mios.Count > Tope) otros.RemoveAt(otros.Count - 1); otros.AddRange(mios); for (int i = 0; i < otros.Count; i++) { otros[i].Cuenta = otros.Count > 1 ? (i + 1) + " de " + otros.Count : ""; cola.Enqueue(otros[i]); }
        }

        // ---------- cuadro ----------
        public override void Cuadro(float dt)
        {
            IPartida p = J.Partida; if (tMio >= 0f && p != null) { tMio -= dt; if (tMio < 0f) { Turno x = DelMio(p); if (x != null) cola.Enqueue(x); } }
            if (tFinal >= 0f && p != null && p.Run != null) { tFinal -= dt; if (tFinal < 0f) NocheDelGrupo(p); }
            if (ahora == null) { if (cola.Count == 0) return; ahora = cola.Dequeue(); Hornear(ahora); if (cola.Count > 0) Hornear(cola.Peek()); if (cartel == null) Armar(); cartel.Ver(true); paso = Paso.Tapa; t = 0f; }
            t += dt; J.Ocupado = true; bool salta = Salta(), todo = SaltaTodo(); switch (paso)
            {
                case Paso.Tapa: cartel.Cuadro(vista == null && !apagada ? t / 0.35f : 1f, -1f, 0f); if (t > 0.38f || apagada) { paso = Paso.Espera; t = 0f; } break;
                case Paso.Espera:
                    cartel.Cuadro(1f, -1f, 0f); if (!ahora.T.IsCompleted && t < 12f) break; if (!ahora.T.IsCompleted || ahora.T.IsFaulted) { if (ahora.T.Exception != null) Debug.LogException(ahora.T.Exception.GetBaseException()); Siguiente(); break; }
                    Montar(ahora.T.Result); paso = Paso.Ve; t = 0f; if (Sonar != null) Sonar("amanecer"); break;
                case Paso.Ve:
                    if (todo) cola.Clear(); Ponerse(t); cartel.Cuadro(1f - t / 0.8f, t, 0f); if (t > ahora.Dura || (salta || todo) && t > 0.7f) { paso = Paso.Sale; vistos.Add(ahora.Clave); tSale = t; t = 0f; } break;
                case Paso.Sale: Ponerse(tSale + t); cartel.Cuadro(t / 0.45f, tSale + t, Mathf.Clamp01(t / 0.35f)); if (t > 0.5f) Siguiente(); break;
                case Paso.Destapa: cartel.Cuadro(1f - t / 0.5f, -1f, 0f); if (t > 0.5f) { ahora = null; paso = Paso.Nada; cartel.Ver(false); J.Ocupado = false; if (AlTerminar != null) AlTerminar(); } break;
            }
        }
        float tSale;
        void Siguiente()
        {
            if (vista != null) { vista.Botar(); vista = null; } t = 0f; if (cola.Count > 0) { ahora = cola.Dequeue(); Hornear(ahora); if (cola.Count > 0) Hornear(cola.Peek()); paso = Paso.Tapa; return; } Desmontar(); paso = Paso.Destapa;
        }
        void Ponerse(float s) { float k = Mathf.Clamp01(s / (ahora.Dura + 0.4f)); vista.Mover(s, k); vista.Camara(camara, k, Corre * (1f - 0.25f * k)); }
        static bool Tecla(Key q) { Keyboard k = Keyboard.current; return k != null && k[q].wasPressedThisFrame; }
        static bool Salta() { Mouse m = Mouse.current; return m != null && m.leftButton.wasPressedThisFrame || Tecla(Key.Space) || Tecla(Key.Enter) || Tecla(Key.E); }
        static bool SaltaTodo() { return Tecla(Key.Escape); }

        // ---------- montaje ----------
        void Armar()
        {
            GameObject g = new GameObject("Amaneceres"); UnityEngine.Object.DontDestroyOnLoad(g); raiz = g.transform; cartel = new CartelAmanecer(raiz); GameObject c = new GameObject("Camara del amanecer"); c.transform.SetParent(raiz, false); camara = c.AddComponent<Camera>(); camara.enabled = false;
            camara.nearClipPlane = 0.5f; camara.farClipPlane = 80f; camara.depth = 60f; camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color32(0xf2, 0xb9, 0x8c, 255); camara.allowHDR = true; camara.allowMSAA = true;
            // sin volúmenes: ni el color de la noche ni la niebla de la ciudad llegan acá
            UniversalAdditionalCameraData d = camara.GetUniversalAdditionalCameraData(); d.renderShadows = false; d.requiresDepthOption = CameraOverrideOption.Off; d.requiresColorOption = CameraOverrideOption.Off; d.volumeLayerMask = 0; d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; d.antialiasingQuality = AntialiasingQuality.High;
        }
        void Montar(Am.Escena e)
        {
            if (vista != null) vista.Botar(); vista = new MaquetaVista(e, Sitio, 0, solido, haz, raiz); if (!apagada) { Camera c = J.Camara; camaraEra = c != null && c.enabled; if (c != null) c.enabled = false; apagada = true; } camara.enabled = true; Ponerse(0f);
            bool visita = true; string dueno = e.De.Id; if (J.Fichas.Jugable(dueno) == null) visita = false; else foreach (int i in ahora.Quien) if (J.Fichas.Jugables[i].Id == dueno) visita = false; cartel.Escribir(e.De.Hora, visita && e.De.TituloVisita != "" ? e.De.TituloVisita : e.De.Titulo, visita && e.De.BajadaVisita != "" ? e.De.BajadaVisita : e.De.Bajada, Nombres(ahora.Quien), ahora.Cuenta);
        }
        /// <summary>Quita la maqueta y le devuelve la pantalla a la cámara del juego.</summary>
        void Desmontar() { if (vista != null) { vista.Botar(); vista = null; } if (camara != null) camara.enabled = false; if (apagada) { if (J.Camara != null) J.Camara.enabled = camaraEra; apagada = false; } }
        string Nombres(List<int> q)
        {
            if (q.Count == 0) return ""; StringBuilder s = new StringBuilder(q.Count == 1 ? "Aquí amaneció " : "Aquí amanecieron "); int n = q.Count > 5 ? 4 : q.Count; for (int i = 0; i < n; i++) s.Append(i == 0 ? "" : i == q.Count - 1 ? " y " : ", ").Append(J.Fichas.Jugables[q[i]].Nombre); if (n < q.Count) s.Append(" y ").Append(q.Count - n).Append(" más"); return s.ToString();
        }
    }
}
