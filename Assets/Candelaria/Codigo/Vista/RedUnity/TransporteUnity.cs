using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Error;
using Unity.Networking.Transport.Relay;
using Unity.Networking.Transport.Utilities;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Un NetworkDriver con los dos canales del juego: fiable en orden y rápido sin garantía. Ambos parten los mensajes largos.</summary>
    sealed class CableRed
    {
        const int MensajeMax = 17 * 1024, EsperaMax = 2000;          // un poco más que Protocolo.MaxDeSala; mensajes fiables en fila antes de soltar a alguien
        public NetworkDriver Driver; readonly NetworkPipeline fiable, rapido; public bool Abierto { get; private set; }

        /// <summary>relevo null = conexión directa. Los dos lados deben usar exactamente los mismos ajustes.</summary>
        public CableRed(bool sala, RelayServerData? relevo)
        {
            NetworkSettings a = new NetworkSettings(Allocator.Temp); int cola = sala ? 1024 : 256;
            a.WithNetworkConfigParameters(connectTimeoutMS: 1000, maxConnectAttempts: 12, disconnectTimeoutMS: 20000, receiveQueueCapacity: cola, sendQueueCapacity: cola);
            a.WithFragmentationStageParameters(payloadCapacity: MensajeMax); a.WithReliableStageParameters(windowSize: 64, maximumResendTime: 400);
            if (relevo.HasValue) { RelayServerData r = relevo.Value; a.WithRelayParameters(ref r); }
            Driver = NetworkDriver.Create(a); Abierto = true;
            fiable = Driver.CreatePipeline(typeof(FragmentationPipelineStage), typeof(ReliableSequencedPipelineStage)); rapido = Driver.CreatePipeline(typeof(FragmentationPipelineStage));
        }
        public void Latir() { if (Abierto) Driver.ScheduleUpdate().Complete(); }
        public bool RelevoCaido { get { return Abierto && Driver.GetRelayConnectionStatus() == RelayConnectionStatus.AllocationInvalid; } }
        /// <summary>Manda lo que quede, cuelga y libera la memoria nativa.</summary>
        public void Cerrar(List<PuntaRed> puntas)
        {
            if (!Abierto) return; Latir(); foreach (PuntaRed p in puntas) Driver.Disconnect(p.C); Latir(); Abierto = false; Driver.Dispose();
        }

        // ---------- mandar ----------
        /// <summary>False solo si hay que reintentar después: la ventana del canal fiable está llena.</summary>
        bool Mandar(NetworkConnection c, byte[] d, int largo, bool seguro)
        {
            DataStreamWriter w; int r = Driver.BeginSend(seguro ? fiable : rapido, c, out w, largo);
            if (r == (int)StatusCode.Success) { w.WriteBytes(new Span<byte>(d, 0, largo)); r = Driver.EndSend(w); }
            return r != (int)StatusCode.NetworkSendQueueFull;
        }
        public void Enviar(PuntaRed p, byte[] d, int largo, bool seguro)
        {
            if (!Abierto || largo <= 0 || largo > MensajeMax - 64) return; if (!seguro) { Mandar(p.C, d, largo, false); return; }
            if (p.Fila.Count == 0 && Mandar(p.C, d, largo, true)) return; byte[] x = new byte[largo]; Buffer.BlockCopy(d, 0, x, 0, largo); p.Fila.Enqueue(x);      // en fila, para no perder el orden
            if (p.Fila.Count > EsperaMax) { p.Fila.Clear(); Driver.Disconnect(p.C); }
        }
        public void Vaciar(PuntaRed p) { while (p.Fila.Count > 0 && Mandar(p.C, p.Fila.Peek(), p.Fila.Peek().Length, true)) p.Fila.Dequeue(); }
    }

    sealed class PuntaRed { public NetworkConnection C; public int Id; public readonly Queue<byte[]> Fila = new Queue<byte[]>(); }

    /// <summary>Lo recibido, ya copiado a memoria de C#: el driver borra lo suyo en cada Latir. Recicla los arreglos.</summary>
    sealed class BuzonRed
    {
        struct Carta { public int De; public AvisoRed Aviso; public byte[] Datos; public int Largo; }
        readonly Queue<Carta> cartas = new Queue<Carta>(); readonly Stack<byte[]> libres = new Stack<byte[]>(); byte[] prestado;
        public void Avisar(int de, AvisoRed a) { cartas.Enqueue(new Carta { De = de, Aviso = a }); }
        public void Guardar(int de, ref DataStreamReader r)
        {
            int n = r.Length; byte[] d = libres.Count > 0 ? libres.Pop() : new byte[1500]; if (d.Length < n) d = new byte[n];
            r.ReadBytes(new Span<byte>(d, 0, n)); cartas.Enqueue(new Carta { De = de, Aviso = AvisoRed.Datos, Datos = d, Largo = n });
        }
        public bool Sacar(out int de, out AvisoRed aviso, out byte[] datos, out int largo)
        {
            if (prestado != null) { libres.Push(prestado); prestado = null; } if (cartas.Count == 0) { de = -1; aviso = AvisoRed.Datos; datos = null; largo = 0; return false; }
            Carta c = cartas.Dequeue(); de = c.De; aviso = c.Aviso; datos = prestado = c.Datos; largo = c.Largo; return true;
        }
    }

    /// <summary>El lado del anfitrión, por relevo de Unity o directo en la red local.</summary>
    public sealed class SalaUnity : ITransporteServidor
    {
        const int ConexionesMax = 16;
        readonly CableRed cable; readonly List<PuntaRed> puntas = new List<PuntaRed>(); readonly BuzonRed buzon = new BuzonRed(); int sig = 1;
        public string Error { get; private set; } = "";
        SalaUnity(CableRed c) { cable = c; }

        internal static SalaUnity PorRelevo(RelayServerData datos) { CableRed c = new CableRed(true, datos); return Escuchar(c, NetworkEndpoint.AnyIpv4) ? new SalaUnity(c) : throw new InvalidOperationException("no se pudo abrir la red"); }
        /// <summary>Red local. Si el puerto está ocupado prueba los cuatro siguientes.</summary>
        internal static SalaUnity PorLan(ushort puerto, out ushort usado)
        {
            for (usado = puerto; usado < puerto + 5; usado++) { CableRed c = new CableRed(true, null); if (Escuchar(c, NetworkEndpoint.AnyIpv4.WithPort(usado))) return new SalaUnity(c); } throw new InvalidOperationException("el puerto " + puerto + " está ocupado");
        }
        static bool Escuchar(CableRed c, NetworkEndpoint e) { if (c.Driver.Bind(e) == 0 && c.Driver.Listen() == 0) return true; c.Cerrar(new List<PuntaRed>()); return false; }
        internal bool Lista { get { return cable.Abierto && cable.Driver.GetRelayConnectionStatus() == RelayConnectionStatus.Established; } }
        internal bool Caida { get { return !cable.Abierto || cable.RelevoCaido; } }

        public void Actualizar()
        {
            if (!cable.Abierto) return; cable.Latir(); if (Error == "" && cable.RelevoCaido) { Error = "Se cortó el relevo de Unity"; Debug.LogWarning(Error + ": los invitados se van a caer, la partida del anfitrión sigue."); }
            NetworkConnection n; while ((n = cable.Driver.Accept()) != default(NetworkConnection)) { if (puntas.Count >= ConexionesMax) { cable.Driver.Disconnect(n); continue; } PuntaRed p = new PuntaRed { C = n, Id = sig++ }; puntas.Add(p); buzon.Avisar(p.Id, AvisoRed.Conecto); }
            for (int i = puntas.Count - 1; i >= 0; i--)
            {
                PuntaRed p = puntas[i]; DataStreamReader r; NetworkEvent.Type t; bool fuera = cable.Driver.GetConnectionState(p.C) == NetworkConnection.State.Disconnected;
                while ((t = cable.Driver.PopEventForConnection(p.C, out r)) != NetworkEvent.Type.Empty) if (t == NetworkEvent.Type.Data) buzon.Guardar(p.Id, ref r); else if (t == NetworkEvent.Type.Disconnect) { fuera = true; break; }
                if (fuera) { puntas.RemoveAt(i); buzon.Avisar(p.Id, AvisoRed.Desconecto); } else cable.Vaciar(p);
            }
        }
        public bool Recibir(out int conexion, out AvisoRed aviso, out byte[] datos, out int largo) { return buzon.Sacar(out conexion, out aviso, out datos, out largo); }
        public void Enviar(int conexion, byte[] datos, int largo, bool fiable) { PuntaRed p = De(conexion); if (p != null) cable.Enviar(p, datos, largo, fiable); }
        public void Echar(int conexion) { PuntaRed p = De(conexion); if (p == null) return; puntas.Remove(p); if (cable.Abierto) cable.Driver.Disconnect(p.C); }
        public void Cerrar() { cable.Cerrar(puntas); puntas.Clear(); }
        PuntaRed De(int id) { foreach (PuntaRed p in puntas) if (p.Id == id) return p; return null; }
    }

    /// <summary>El lado del invitado.</summary>
    public sealed class InvitadoUnity : ITransporteCliente
    {
        readonly CableRed cable; readonly PuntaRed punta = new PuntaRed(); readonly BuzonRed buzon = new BuzonRed(); bool conectado; string error = "";
        InvitadoUnity(CableRed c, NetworkConnection n) { cable = c; punta.C = n; if (!n.IsCreated) error = "no se pudo abrir la red"; }
        internal static InvitadoUnity PorRelevo(RelayServerData datos) { CableRed c = new CableRed(false, datos); return new InvitadoUnity(c, c.Driver.Connect()); }
        internal static InvitadoUnity PorLan(NetworkEndpoint sala) { CableRed c = new CableRed(false, null); return new InvitadoUnity(c, c.Driver.Connect(sala)); }

        public bool Conectado { get { return conectado && error == "" && cable.Abierto; } }
        public string Error { get { return error; } }
        public void Actualizar()
        {
            if (!cable.Abierto || error != "") return; cable.Latir(); DataStreamReader r; NetworkEvent.Type t;
            while ((t = cable.Driver.PopEventForConnection(punta.C, out r)) != NetworkEvent.Type.Empty)
            {
                if (t == NetworkEvent.Type.Connect) conectado = true; else if (t == NetworkEvent.Type.Data) buzon.Guardar(0, ref r);
                else if (t == NetworkEvent.Type.Disconnect) { error = Motivo(r.Length > 0 ? (DisconnectReason)r.ReadByte() : DisconnectReason.Default); return; }
            }
            if (cable.RelevoCaido) error = "Se cortó la conexión con el relevo"; else cable.Vaciar(punta);
        }
        string Motivo(DisconnectReason m)
        {
            if (!conectado || m == DisconnectReason.MaxConnectionAttempts) return "La sala no responde"; return m == DisconnectReason.Timeout ? "Se perdió la conexión con la sala" : "La sala se cerró";
        }
        public bool Recibir(out byte[] datos, out int largo) { int de; AvisoRed a; return buzon.Sacar(out de, out a, out datos, out largo); }
        public void Enviar(byte[] datos, int largo, bool fiable) { if (Conectado) cable.Enviar(punta, datos, largo, fiable); }
        public void Cerrar() { cable.Cerrar(new List<PuntaRed> { punta }); if (error == "") error = "La sala se cerró"; }
    }
}
