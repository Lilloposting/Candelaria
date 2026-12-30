// Imitaciones mínimas para compilar Cande.RedUnity sin el editor. No van al juego.
// Firmas copiadas de com.unity.transport 2.7.5 y com.unity.collections 2.7.1.
using System;
using Unity.Collections;
using Unity.Jobs;

namespace Unity.Collections
{
    public struct DataStreamWriter { public bool WriteBytes(Span<byte> value) { throw new NotImplementedException(); } public readonly int Capacity { get { return 0; } } public int Length { get { return 0; } } }
    public struct DataStreamReader { public readonly int Length { get { return 0; } } public void ReadBytes(Span<byte> span) { throw new NotImplementedException(); } public byte ReadByte() { throw new NotImplementedException(); } }
}

namespace Unity.Networking.Transport
{
    public interface INetworkParameter { bool Validate(); }
    public interface INetworkPipelineStage { }
    public struct FragmentationPipelineStage : INetworkPipelineStage { }
    public struct ReliableSequencedPipelineStage : INetworkPipelineStage { }
    public struct NetworkPipeline : IEquatable<NetworkPipeline> { public static NetworkPipeline Null { get { return default(NetworkPipeline); } } public bool Equals(NetworkPipeline connection) { return true; } }
    public struct NetworkSettings : IDisposable { public NetworkSettings(Allocator allocator) { } public void Dispose() { } }
    public struct NetworkParameterConstants { public const int ConnectTimeoutMS = 1000, MaxConnectAttempts = 60, DisconnectTimeoutMS = 30 * 1000, HeartbeatTimeoutMS = 500, ReconnectionTimeoutMS = 2000, ReceiveQueueCapacity = 512, SendQueueCapacity = 512, MaxMessageSize = 1400; }
    public static class CommonNetworkParametersExtensions
    {
        public static ref NetworkSettings WithNetworkConfigParameters(ref this NetworkSettings settings, int connectTimeoutMS = NetworkParameterConstants.ConnectTimeoutMS, int maxConnectAttempts = NetworkParameterConstants.MaxConnectAttempts, int disconnectTimeoutMS = NetworkParameterConstants.DisconnectTimeoutMS, int heartbeatTimeoutMS = NetworkParameterConstants.HeartbeatTimeoutMS, int reconnectionTimeoutMS = NetworkParameterConstants.ReconnectionTimeoutMS, int maxFrameTimeMS = 0, int fixedFrameTimeMS = 0, int receiveQueueCapacity = NetworkParameterConstants.ReceiveQueueCapacity, int sendQueueCapacity = NetworkParameterConstants.SendQueueCapacity, int maxMessageSize = NetworkParameterConstants.MaxMessageSize, bool performPathMtuDiscovery = false) { return ref settings; }
        public static ref NetworkSettings WithNetworkConfigParameters(ref this NetworkSettings settings, int connectTimeoutMS, int maxConnectAttempts, int disconnectTimeoutMS, int heartbeatTimeoutMS, int reconnectionTimeoutMS, int maxFrameTimeMS, int fixedFrameTimeMS, int receiveQueueCapacity, int sendQueueCapacity, bool performPathMtuDiscovery) { return ref settings; }
    }
    public enum NetworkFamily { Invalid = 0, Ipv4 = 2, Ipv6 = 23, Custom = 24 }
    public struct NetworkEndpoint : IEquatable<NetworkEndpoint>
    {
        public static NetworkEndpoint AnyIpv4 { get { return default(NetworkEndpoint); } }
        public NetworkEndpoint WithPort(ushort port) { return this; }
        public static bool TryParse(string address, ushort port, out NetworkEndpoint endpoint, NetworkFamily family = NetworkFamily.Invalid) { throw new NotImplementedException(); }
        public bool Equals(NetworkEndpoint other) { return true; }
    }
    public struct NetworkEvent { public enum Type : short { Empty = 0, Data, Connect, Disconnect } }
    public struct NetworkConnection : IEquatable<NetworkConnection>
    {
        public enum State { Disconnected, Disconnecting, Connecting, Connected }
        public bool IsCreated { get { return false; } }
        public static bool operator ==(NetworkConnection lhs, NetworkConnection rhs) { return true; }
        public static bool operator !=(NetworkConnection lhs, NetworkConnection rhs) { return false; }
        public override bool Equals(object o) { return true; } public bool Equals(NetworkConnection o) { return true; } public override int GetHashCode() { return 0; }
    }
    public struct NetworkDriver : IDisposable
    {
        public static NetworkDriver Create(NetworkSettings settings) { throw new NotImplementedException(); }
        public static NetworkDriver Create() { throw new NotImplementedException(); }
        public void Dispose() { }
        public bool IsCreated { get { return false; } }
        public JobHandle ScheduleUpdate(JobHandle dependency = default) { throw new NotImplementedException(); }
        public JobHandle ScheduleFlushSend(JobHandle dependency = default) { throw new NotImplementedException(); }
        public NetworkPipeline CreatePipeline(params Type[] stages) { throw new NotImplementedException(); }
        public int Bind(NetworkEndpoint endpoint) { throw new NotImplementedException(); }
        public int Listen() { throw new NotImplementedException(); }
        public NetworkConnection Accept() { throw new NotImplementedException(); }
        public NetworkConnection Connect(NetworkEndpoint endpoint) { throw new NotImplementedException(); }
        public int Disconnect(NetworkConnection connection) { throw new NotImplementedException(); }
        public NetworkConnection.State GetConnectionState(NetworkConnection connection) { throw new NotImplementedException(); }
        public int BeginSend(NetworkPipeline pipe, NetworkConnection connection, out DataStreamWriter writer, int requiredPayloadSize = 0) { throw new NotImplementedException(); }
        public int EndSend(DataStreamWriter writer) { throw new NotImplementedException(); }
        public NetworkEvent.Type PopEventForConnection(NetworkConnection connection, out DataStreamReader reader) { throw new NotImplementedException(); }
    }
}

namespace Unity.Networking.Transport.Error
{
    public enum DisconnectReason : byte { Default = 0, Timeout = 1, MaxConnectionAttempts = 2, ClosedByRemote = 3, AuthenticationFailure = 6, ProtocolError = 7, HostNotFound = 9 }
    public enum StatusCode { Success = 0, NetworkIdMismatch = -1, NetworkVersionMismatch = -2, NetworkStateMismatch = -3, NetworkPacketOverflow = -4, NetworkSendQueueFull = -5, NetworkDriverParallelForErr = -7, NetworkSendHandleInvalid = -8, NetworkReceiveQueueFull = -10, NetworkSocketError = -11 }
}

namespace Unity.Networking.Transport.Utilities
{
    public static class FragmentationStageParameterExtensions { public static ref NetworkSettings WithFragmentationStageParameters(ref this NetworkSettings settings, int payloadCapacity = 4 * 1024) { return ref settings; } }
    public static class ReliableStageParameterExtensions { public static ref NetworkSettings WithReliableStageParameters(ref this NetworkSettings settings, int windowSize = 32, int minimumResendTime = 64, int maximumResendTime = 200) { return ref settings; } }
}

namespace Unity.Networking.Transport.Relay
{
    public struct RelayServerData { public NetworkEndpoint Endpoint; }
    public enum RelayConnectionStatus { NotEstablished = 0, Established, AllocationInvalid, NotUsingRelay }
    public static class RelayParameterExtensions { public static ref NetworkSettings WithRelayParameters(ref this NetworkSettings settings, ref RelayServerData serverData, int relayConnectionTimeMS = 3000) { return ref settings; } }
    public static class NetworkDriverRelayExtensions
    {
        public static RelayConnectionStatus GetRelayConnectionStatus(this NetworkDriver driver) { throw new NotImplementedException(); }
        public static NetworkConnection Connect(this NetworkDriver driver) { throw new NotImplementedException(); }
    }
}
