// Imitaciones mínimas para compilar Cande.RedUnity sin el editor. No van al juego.
// Firmas copiadas de com.unity.services.core 1.19.1, com.unity.services.authentication 3.9.1 y com.unity.services.multiplayer 2.6.0.
using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Networking.Transport.Relay;

namespace Unity.Services.Core
{
    public enum ServicesInitializationState { Uninitialized, Initializing, Initialized }
    public class InitializationOptions { }
    public static class UnityServices
    {
        public static ServicesInitializationState State { get { throw new NotImplementedException(); } }
        public static Task InitializeAsync(InitializationOptions options) { throw new NotImplementedException(); }
    }
    public class RequestFailedException : Exception { public int ErrorCode { get; } public RequestFailedException(int errorCode, string message) : base(message) { ErrorCode = errorCode; } }
    public static class CommonErrorCodes { public const int Unknown = 0, TransportError = 1, Timeout = 2; }
}

namespace Unity.Services.Authentication
{
    using Unity.Services.Core;
    public class SignInOptions { }
    public interface IAuthenticationService { bool IsSignedIn { get; } bool IsAuthorized { get; } bool IsExpired { get; } string PlayerId { get; } Task SignInAnonymouslyAsync(SignInOptions options = null); }
    public static class AuthenticationService { public static IAuthenticationService Instance { get { throw new NotImplementedException(); } } }
    public static class AuthenticationExtensions { public static InitializationOptions SetProfile(this InitializationOptions options, string profile) { return options; } }
}

namespace Unity.Services.Multiplayer
{
    public enum NetworkRole { Client, Server, Host }
    public enum NetworkType { Direct, Relay, DistributedAuthority }
    public class NetworkConfiguration { internal NetworkConfiguration() { } public NetworkRole Role { get; } public NetworkType Type { get; } public RelayServerData RelayServerData { get; } public RelayServerData RelayClientData { get; } }
    public interface INetworkHandler
    {
        public Task StartAsync(NetworkConfiguration configuration);
        public Task StartAsync(NetworkConfiguration configuration, CancellationToken cancellationToken) => StartAsync(configuration);
        public Task StopAsync();
    }
    public abstract class BaseSessionOptions { public string Type { get; set; } }
    public class SessionOptions : BaseSessionOptions { public string Name { get; set; } public int MaxPlayers { get; set; } public bool IsLocked { get; set; } public bool IsPrivate { get; set; } public string Password { get; set; } }
    public class JoinSessionOptions : BaseSessionOptions { public string Password { get; set; } }
    public class ReconnectSessionOptions { public string Type { get; set; } public ReconnectSessionOptions WithNetworkHandler(INetworkHandler networkHandler) { return this; } }
    public static partial class SessionOptionsExtensions
    {
        public static T WithRelayNetwork<T>(this T options, string region = null) where T : SessionOptions { return options; }
        public static T WithNetworkHandler<T>(this T options, INetworkHandler networkHandler) where T : BaseSessionOptions { return options; }
    }
    public interface ISession { public string Id { get; } public string Code { get; } public bool IsHost { get; } public Task LeaveAsync(); public IHostSession AsHost(); }
    public interface IHostSession : ISession { public Task DeleteAsync(); }
    public enum SessionError { None = 0, Unknown = 1, SessionNotFound = 6, RateLimitExceeded = 11, SessionConflict = 45 }
    public class SessionException : Exception { public SessionError Error { get; } public SessionException(string message, SessionError error, Exception innerException) : base(message, innerException) { Error = error; } }
    public interface IMultiplayerService
    {
        public Task<IHostSession> CreateSessionAsync(SessionOptions sessionOptions);
        public Task<IHostSession> CreateSessionAsync(SessionOptions sessionOptions, CancellationToken cancellationToken);
        public Task<ISession> JoinSessionByCodeAsync(string sessionCode, JoinSessionOptions sessionOptions);
        public Task<ISession> JoinSessionByCodeAsync(string sessionCode, JoinSessionOptions sessionOptions, CancellationToken cancellationToken) { return JoinSessionByCodeAsync(sessionCode, sessionOptions); }
        public Task<System.Collections.Generic.List<string>> GetJoinedSessionIdsAsync();
        public Task<ISession> ReconnectToSessionAsync(string sessionId, ReconnectSessionOptions options);
        public Task<ISession> ReconnectToSessionAsync(string sessionId, ReconnectSessionOptions options, CancellationToken cancellationToken) { return ReconnectToSessionAsync(sessionId, options); }
    }
    public static class MultiplayerService { public static IMultiplayerService Instance { get; set; } }
}
