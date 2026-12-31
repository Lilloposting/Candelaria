using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Sala online: la implementa Cande.RedUnity cuando el paquete Multiplayer Services está instalado.</summary>
    public interface IOnline
    {
        /// <summary>"" si está listo; si no, qué falta (por ejemplo, enlazar el proyecto a Unity Cloud).</summary>
        string Problema { get; }
        Task<ITransporteServidor> CrearSala(int cupos);
        /// <summary>Sala en la misma red, sin internet ni Unity Cloud: sirve aunque haya Problema. Codigo queda con la IP.</summary>
        Task<ITransporteServidor> CrearLan();
        /// <summary>Código para compartir, después de CrearSala o CrearLan.</summary>
        string Codigo { get; }
        /// <summary>Con el código o, en la misma red, con la IP del anfitrión.</summary>
        Task<ITransporteCliente> Entrar(string codigo);
        void Salir();
    }

    /// <summary>Raíz del juego. Se crea sola al darle Play en cualquier escena.</summary>
    public sealed class Juego : MonoBehaviour
    {
        public static Juego Yo { get; private set; }
        /// <summary>Lo registra Cande.RedUnity al cargar.</summary>
        public static Func<IOnline> FabricaOnline;

        public Opciones Opciones { get; private set; }
        public Camera Camara { get; private set; }
        public IPartida Partida { get; private set; }
        public Catalogo Fichas { get; private set; }
        public IOnline Online { get; private set; }
        /// <summary>La escribe SistemaEntrada en cada cuadro.</summary>
        public Entrada Entrada;
        /// <summary>Hay un menú, chat o minijuego abierto: el monito no se mueve y el mouse queda libre.</summary>
        public bool Ocupado;
        public bool EnPausa;
        public string Aviso = "";
        public bool Conectando { get; private set; }
        readonly List<Sistema> sistemas = new List<Sistema>(); Fase fase = (Fase)255;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Partir() { if (Yo != null) return; GameObject g = new GameObject("Candelaria"); DontDestroyOnLoad(g); g.AddComponent<Juego>(); }

        void Awake()
        {
            if (Yo != null && Yo != this) { Destroy(gameObject); return; }
            Yo = this; Application.runInBackground = true; Opciones = Opciones.Leer();
            TextAsset t = Resources.Load<TextAsset>("Datos/personajes"); if (t == null) { Debug.LogError("Falta Resources/Datos/personajes.json"); enabled = false; return; }
            Fichas = Catalogo.Leer(t.text); Online = FabricaOnline != null ? FabricaOnline() : null;
            Camara = Camera.main; if (Camara == null) { GameObject c = new GameObject("Camara"); c.tag = "MainCamera"; Camara = c.AddComponent<Camera>(); c.AddComponent<AudioListener>(); }
            foreach (Sistema s in Arranque.Sistemas()) { sistemas.Add(s); Proteger(s, () => s.Conectar(this)); }
        }

        // ---------- lo que piden los menús ----------
        public async void JugarSolo()
        {
            if (Conectando) return; Conectando = true; Aviso = "Preparando la noche…";
            try { await Arranque.AdelantarMundo(); Aviso = ""; Abrir(Arranque.Solo(Fichas, Opciones)); } catch (Exception e) { Debug.LogException(e); Aviso = "No se pudo partir: " + e.Message; }
            Conectando = false;
        }
        /// <summary>lan = en la misma red, por IP. No necesita internet.</summary>
        public async void CrearSala(bool lan = false)
        {
            if (Conectando) return; if (Online == null || !lan && Online.Problema != "") { Aviso = Online == null ? "El online no está instalado todavía" : Online.Problema; return; }
            Conectando = true; CerrarPartida(); Aviso = "Creando sala…";
            try { await Arranque.AdelantarMundo(); ITransporteServidor t = lan ? await Online.CrearLan() : await Online.CrearSala(Reglas.MaxJugadores); Aviso = ""; Abrir(Arranque.Anfitrion(Fichas, Opciones, t, Online.Codigo)); }
            catch (Exception e) { Debug.LogException(e); Aviso = "No se pudo crear la sala: " + e.Message; }
            Conectando = false;
        }
        public async void EntrarSala(string codigo)
        {
            if (Conectando) return; bool lan = codigo.IndexOf('.') > 0; if (Online == null || !lan && Online.Problema != "") { Aviso = Online == null ? "El online no está instalado todavía" : Online.Problema; return; }
            Conectando = true; CerrarPartida(); Aviso = "Entrando…";
            try { await Arranque.AdelantarMundo(); ITransporteCliente t = await Online.Entrar(codigo.Trim().ToUpperInvariant()); Aviso = ""; Opciones.UltimoCodigo = codigo; Opciones.Guardar(); Abrir(Arranque.Invitado(Fichas, Opciones, t)); }
            catch (Exception e) { Debug.LogException(e); Aviso = "No se pudo entrar: " + e.Message; }
            Conectando = false;
        }
        void Abrir(IPartida p) { CerrarPartida(); Partida = p; fase = (Fase)255; foreach (Sistema s in sistemas) Proteger(s, () => s.PartidaNueva(p)); }
        public void CerrarPartida()
        {
            if (Partida == null) return; foreach (Sistema s in sistemas) Proteger(s, s.PartidaCerrada);
            try { Partida.Cerrar(); } catch (Exception e) { Debug.LogException(e); }
            Partida = null; Ocupado = false; EnPausa = false; if (Online != null) Online.Salir();
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            if (Partida != null)
            {
                PartidaLocal local = Partida as PartidaLocal; if (local != null) local.Pausa = EnPausa;        // en solitario la pausa detiene la noche; con invitados no
#if UNITY_EDITOR || CANDE_PRUEBA
                long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Partida.Actualizar(dt, Entrada); Cronometro.Sumar("Partida", System.Diagnostics.Stopwatch.GetTimestamp() - t0);
#else
                Partida.Actualizar(dt, Entrada);
#endif
                if (Partida.Error != null && Partida.Error != "") { Aviso = Partida.Error; CerrarPartida(); }
                else
                {
                    Evento e; int n = 0; while (n++ < 400 && Partida.SacarEvento(out e)) { Evento ev = e; foreach (Sistema s in sistemas) Proteger(s, () => s.AlEvento(ev)); }
                    if (Partida.Run != null && Partida.Run.Fase != fase) { fase = Partida.Run.Fase; Fase f = fase; foreach (Sistema s in sistemas) Proteger(s, () => s.FaseNueva(f)); }
                }
            }
            foreach (Sistema s in sistemas) { Sistema x = s; Proteger(x, () => x.Cuadro(dt)); }
        }
        void LateUpdate() { float dt = Mathf.Min(Time.deltaTime, 0.1f); foreach (Sistema s in sistemas) { Sistema x = s; Proteger(x, () => x.CuadroTarde(dt)); } }
        void OnApplicationQuit() { CerrarPartida(); }

        readonly Dictionary<Sistema, int> fallas = new Dictionary<Sistema, int>();
        /// <summary>Si un sistema falla, los demás siguen y el error queda en la consola (máximo 5 veces por sistema).</summary>
        void Proteger(Sistema s, Action a)
        {
#if UNITY_EDITOR || CANDE_PRUEBA
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
#endif
            try { a(); } catch (Exception e) { int n; fallas.TryGetValue(s, out n); fallas[s] = n + 1; if (n < 5) Debug.LogException(e); }
#if UNITY_EDITOR || CANDE_PRUEBA
            Cronometro.Sumar(s.GetType().Name, System.Diagnostics.Stopwatch.GetTimestamp() - t0);
#endif
        }
#if UNITY_EDITOR || CANDE_PRUEBA
        /// <summary>Solo para el jugador automático: salas en memoria en vez de Unity Cloud.</summary>
        internal void CambiarOnline(IOnline o) { Online = o; }
#endif
    }
}
