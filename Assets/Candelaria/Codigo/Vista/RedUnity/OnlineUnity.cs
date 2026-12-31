using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using INetworkHandler = Unity.Services.Multiplayer.INetworkHandler;              // Authentication tiene tipos internos con los mismos nombres
using NetworkConfiguration = Unity.Services.Multiplayer.NetworkConfiguration;

namespace Cande.Vista
{
    /// <summary>
    /// Salas con código por Unity Gaming Services: sesión privada (Multiplayer Services) y tráfico por Relay, sin abrir puertos.
    /// De respaldo, conexión directa por IP en la misma red. El código de una sala LAN es la IP del anfitrión.
    /// </summary>
    public sealed class OnlineUnity : IOnline
    {
        public const ushort PuertoLan = 7777; const float Paciencia = 40f;      // segundos antes de rendirse
        ISession sesion; Task saliendo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Registrar() { Juego.FabricaOnline = () => new OnlineUnity(); }

        public string Codigo { get; private set; } = "";
        public string Problema
        {
            get
            {
                if (string.IsNullOrEmpty(Application.cloudProjectId)) return "Falta enlazar el proyecto a Unity Cloud: Edit > Project Settings > Services. Mientras tanto se puede jugar en la misma red.";
                return Application.internetReachability == NetworkReachability.NotReachable ? "No hay internet" : "";
            }
        }

        // ---------- por código ----------
        public async Task<ITransporteServidor> CrearSala(int cupos)
        {
            EnchufeRelevo x = new EnchufeRelevo();
            try
            {
                await Preparar(); using (CancellationTokenSource fin = new CancellationTokenSource(TimeSpan.FromSeconds(Paciencia)))
                {
                    SessionOptions o = new SessionOptions { Name = "Candelaria", MaxPlayers = cupos, IsPrivate = true }.WithRelayNetwork("southamerica-east1").WithNetworkHandler(x);
                    IHostSession s = await Esperar(MultiplayerService.Instance.CreateSessionAsync(o, fin.Token), x); sesion = s; if (x.Sala == null) throw new InvalidOperationException("Unity no entregó la red"); Codigo = s.Code; return x.Sala;
                }
            }
            catch (Exception e) { x.Cerrar(); Salir(); throw new Exception(Explicar(e), e); }
        }
        public async Task<ITransporteCliente> Entrar(string codigo)
        {
            codigo = (codigo ?? "").Trim().ToUpperInvariant(); if (EsIp(codigo)) return await EntrarLan(codigo); if (codigo == "") throw new Exception("falta el código"); if (!SirveCodigo(codigo)) throw new Exception("ese código no se entiende: son puras letras y números, sin espacios"); EnchufeRelevo x = new EnchufeRelevo();
            try
            {
                await Preparar(); using (CancellationTokenSource fin = new CancellationTokenSource(TimeSpan.FromSeconds(Paciencia)))
                {
                    try { sesion = await Esperar(MultiplayerService.Instance.JoinSessionByCodeAsync(codigo, new JoinSessionOptions().WithNetworkHandler(x), fin.Token), x); }
                    catch (SessionException e) when (e.Error == SessionError.SessionConflict) { sesion = await Volver(codigo, x, fin.Token); }      // se cayó sin despedirse: Unity todavía lo cuenta adentro
                    if (x.Invitado == null) throw new InvalidOperationException("la sala existe, pero su anfitrión no está conectado"); Codigo = codigo; return x.Invitado;
                }
            }
            catch (Exception e) { x.Cerrar(); Salir(); throw new Exception(Explicar(e), e); }
        }
        /// <summary>Recupera el puesto que Unity le guarda en esa sala. Si lo que quedó abierto era otra sala, la deja y entra de nuevo con el código.</summary>
        static async Task<ISession> Volver(string codigo, EnchufeRelevo x, CancellationToken corte)
        {
            foreach (string id in await MultiplayerService.Instance.GetJoinedSessionIdsAsync())
            {
                ISession s = await Esperar(MultiplayerService.Instance.ReconnectToSessionAsync(id, new ReconnectSessionOptions().WithNetworkHandler(x), corte), x);
                if (string.Equals(s.Code, codigo, StringComparison.OrdinalIgnoreCase)) return s; x.Cerrar(); await Dejar(s);
            }
            return await Esperar(MultiplayerService.Instance.JoinSessionByCodeAsync(codigo, new JoinSessionOptions().WithNetworkHandler(x), corte), x);
        }
        static bool SirveCodigo(string c) { if (c.Length < 4 || c.Length > 12) return false; foreach (char k in c) if (!(k >= 'A' && k <= 'Z' || k >= '0' && k <= '9')) return false; return true; }
        public void Salir() { Codigo = ""; ISession s = sesion; sesion = null; if (s != null) saliendo = Dejar(s); }
        static async Task Dejar(ISession s)
        {
            try { if (s.IsHost) await s.AsHost().DeleteAsync(); else await s.LeaveAsync(); } catch (Exception e) { Debug.LogWarning("Al salir de la sala online: " + e.Message); }
        }
        async Task Preparar()
        {
            string p = Problema; if (p != "") throw new InvalidOperationException(p); if (saliendo != null) { await saliendo; saliendo = null; }
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync(new InitializationOptions().SetProfile(Perfil()));
            IAuthenticationService a = AuthenticationService.Instance; if (!a.IsSignedIn || a.IsExpired) await a.SignInAnonymouslyAsync();
        }
        /// <summary>Dos juegos abiertos en el mismo computador necesitan perfiles distintos para no ser el mismo jugador: -perfil 2.</summary>
        static string Perfil() { string[] a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-perfil"); return Application.isEditor ? "editor" : i >= 0 && i + 1 < a.Length ? "p" + a[i + 1] : "default"; }
        /// <summary>Mantiene viva la red mientras Unity termina: si nadie la mueve, el relevo la da por muerta.</summary>
        static async Task<T> Esperar<T>(Task<T> t, EnchufeRelevo x) { while (!t.IsCompleted) { x.Latir(); await Task.Yield(); } return await t; }

        // ---------- misma red ----------
        public Task<ITransporteServidor> CrearLan() { ushort puerto; SalaUnity s = SalaUnity.PorLan(PuertoLan, out puerto); Codigo = MiIp() + (puerto == PuertoLan ? "" : ":" + puerto); return Task.FromResult<ITransporteServidor>(s); }
        public async Task<ITransporteCliente> EntrarLan(string ip)
        {
            string[] p = (ip ?? "").Trim().Split(':'); ushort puerto = PuertoLan; NetworkEndpoint e;
            if (p.Length > 2 || p.Length == 2 && !ushort.TryParse(p[1], out puerto) || !NetworkEndpoint.TryParse(p[0], puerto, out e, NetworkFamily.Ipv4)) throw new Exception("esa IP no se entiende");
            InvitadoUnity c = InvitadoUnity.PorLan(e); try { await EnchufeRelevo.Conectar(c, CancellationToken.None); } catch { c.Cerrar(); throw; } return c;
        }
        static bool EsIp(string s) { int c = s.IndexOf(':'); IPAddress ip; return s.IndexOf('.') > 0 && IPAddress.TryParse(c > 0 ? s.Substring(0, c) : s, out ip); }
        /// <summary>La IP con que este computador sale a la red. Conectar un socket UDP no manda nada: solo pregunta por la ruta.</summary>
        static string MiIp()
        {
            try { using (Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp)) { s.Connect("10.255.255.255", 1); return ((IPEndPoint)s.LocalEndPoint).Address.ToString(); } } catch (Exception) { return "127.0.0.1"; }
        }

        static string Explicar(Exception e)
        {
            Debug.LogWarning("Online: " + e); if (e is OperationCanceledException || e is TimeoutException) return "se demoró demasiado, prueba de nuevo";
            SessionException s = e as SessionException; string m = (e.Message ?? "").ToLowerInvariant();
            if (s != null && s.Error == SessionError.SessionNotFound || m.Contains("join code") || m.Contains("not found")) return "no hay ninguna sala con ese código"; if (m.Contains("full")) return "la sala está llena";
            if (s != null && s.Error == SessionError.RateLimitExceeded) return "muchos intentos seguidos, espera unos segundos"; if (s != null && s.Error == SessionError.SessionConflict) return "Unity todavía te cuenta adentro de la sala: espera un minuto y prueba de nuevo";
            RequestFailedException r = e as RequestFailedException; if (r != null && (r.ErrorCode == CommonErrorCodes.TransportError || r.ErrorCode == CommonErrorCodes.Timeout)) return "no se pudo llegar a Unity, revisa internet"; return e.Message;
        }
    }

    /// <summary>Recibe de la sesión los datos del relevo y levanta con ellos nuestro propio transporte, en vez de Netcode.</summary>
    sealed class EnchufeRelevo : INetworkHandler
    {
        const float Paciencia = 15f; public SalaUnity Sala; public InvitadoUnity Invitado;

        public Task StartAsync(NetworkConfiguration c) { return StartAsync(c, CancellationToken.None); }
        public async Task StartAsync(NetworkConfiguration c, CancellationToken corte)
        {
            if (c.Type != NetworkType.Relay) throw new InvalidOperationException("la sala no usa Relay"); Cerrar();
            // RelayServerData sirve para los dos papeles; RelayClientData solo viene lleno si está instalado Netcode for Entities
            if (c.Role == NetworkRole.Client) { Invitado = InvitadoUnity.PorRelevo(c.RelayServerData); await Conectar(Invitado, corte); return; }
            Sala = SalaUnity.PorRelevo(c.RelayServerData); float fin = Time.realtimeSinceStartup + Paciencia;
            while (!Sala.Lista) { corte.ThrowIfCancellationRequested(); Sala.Actualizar(); if (Sala.Caida) throw new InvalidOperationException("el relevo de Unity rechazó la sala"); if (Time.realtimeSinceStartup > fin) throw new TimeoutException(); await Task.Yield(); }
        }
        public Task StopAsync() { Cerrar(); return Task.CompletedTask; }
        public static async Task Conectar(InvitadoUnity i, CancellationToken corte)
        {
            float fin = Time.realtimeSinceStartup + Paciencia; while (!i.Conectado) { corte.ThrowIfCancellationRequested(); i.Actualizar(); if (i.Error != "") throw new InvalidOperationException(i.Error); if (Time.realtimeSinceStartup > fin) throw new TimeoutException(); await Task.Yield(); }
        }
        public void Latir() { if (Sala != null) Sala.Actualizar(); if (Invitado != null) Invitado.Actualizar(); }
        public void Cerrar() { if (Sala != null) Sala.Cerrar(); if (Invitado != null) Invitado.Cerrar(); Sala = null; Invitado = null; }
    }
}
