using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Transporte dentro del mismo proceso. Sin configurar es instantáneo y perfecto (así juega el solitario y el anfitrión);
    /// con latencia, variación, pérdida, duplicados y desorden sirve para probar una red mala, siempre igual con la misma semilla.
    /// </summary>
    public sealed class TransporteMemoria : ITransporteServidor
    {
        /// <summary>Segundos de ida; de vuelta es lo mismo.</summary>
        public float Latencia;
        /// <summary>Segundos extra al azar, de 0 a esto, por paquete.</summary>
        public float Variacion;
        /// <summary>Probabilidad 0..1. Lo fiable no se pierde: llega más tarde.</summary>
        public float Perdida, Duplicados, Desorden;

        struct Paquete { public double Llega; public int Conexion; public AvisoRed Aviso; public byte[] Datos; public int Largo; }
        readonly List<Paquete> aSala = new List<Paquete>(); readonly List<Punta> puntas = new List<Punta>(); readonly Stack<byte[]> libres = new Stack<byte[]>(); readonly Azar az; double ahora; int sig = 1; byte[] prestado;
        public TransporteMemoria(int semilla = 1) { az = new Azar(semilla); }

        /// <summary>Hace correr el reloj de la red simulada. Sin latencia no hace falta.</summary>
        public void Avanzar(float dt) { ahora += dt; }
        public ITransporteCliente NuevoCliente() { int id; return NuevoCliente(out id); }
        public ITransporteCliente NuevoCliente(out int conexion)
        {
            Punta p = new Punta(this, sig++); conexion = p.Id; p.Desde = ahora + Latencia * 2f; puntas.Add(p); Meter(aSala, p.Id, AvisoRed.Conecto, null, 0, true, ref p.UltimaIda); return p;
        }
        /// <summary>Bytes y paquetes que la sala le ha mandado a esa conexión, y los que ella ha mandado.</summary>
        public void Medir(int conexion, out long baja, out long paquetesBaja, out long sube, out long paquetesSube) { foreach (Punta p in puntas) if (p.Id == conexion) { baja = p.Baja; paquetesBaja = p.NBaja; sube = p.Sube; paquetesSube = p.NSube; return; } baja = paquetesBaja = sube = paquetesSube = 0; }

        void Meter(List<Paquete> cola, int con, AvisoRed aviso, byte[] d, int largo, bool fiable, ref double ultimo)
        {
            if (!fiable && az.Prob(Perdida)) return; int copias = !fiable && az.Prob(Duplicados) ? 2 : 1;
            for (int k = 0; k < copias; k++)
            {
                double t = ahora + Latencia + az.F() * Variacion; if (!fiable && az.Prob(Desorden)) t += 0.02f + az.F() * (Variacion + 0.05f);
                if (fiable) { for (int i = 0; i < 8 && az.Prob(Perdida); i++) t += Latencia * 2f + 0.03f; t = Math.Max(t, ultimo); ultimo = t; }     // reenvío, y en orden
                Paquete p = new Paquete { Llega = t, Conexion = con, Aviso = aviso, Largo = largo }; if (d != null) { p.Datos = libres.Count > 0 ? libres.Pop() : new byte[1500]; if (p.Datos.Length < largo) p.Datos = new byte[largo]; Buffer.BlockCopy(d, 0, p.Datos, 0, largo); }
                int j = cola.Count; while (j > 0 && cola[j - 1].Llega > t) j--; cola.Insert(j, p);
            }
        }
        bool Sacar(List<Paquete> cola, out Paquete p)
        {
            if (prestado != null) { libres.Push(prestado); prestado = null; }
            if (cola.Count == 0 || cola[0].Llega > ahora) { p = new Paquete(); return false; } p = cola[0]; cola.RemoveAt(0); prestado = p.Datos; return true;
        }
        Punta De(int con) { foreach (Punta p in puntas) if (p.Id == con) return p; return null; }

        public void Actualizar() { }
        public bool Recibir(out int conexion, out AvisoRed aviso, out byte[] datos, out int largo)
        {
            Paquete p; while (Sacar(aSala, out p)) { Punta x = De(p.Conexion); if (x == null || x.Echada) continue; if (p.Aviso == AvisoRed.Desconecto) x.Echada = true; conexion = p.Conexion; aviso = p.Aviso; datos = p.Datos; largo = p.Largo; return true; }
            conexion = -1; aviso = AvisoRed.Datos; datos = null; largo = 0; return false;
        }
        public void Enviar(int conexion, byte[] datos, int largo, bool fiable) { Punta p = De(conexion); if (p == null || p.Echada) return; p.Baja += largo; p.NBaja++; Meter(p.Cola, conexion, AvisoRed.Datos, datos, largo, fiable, ref p.UltimaVuelta); }
        public void Echar(int conexion) { Punta p = De(conexion); if (p == null || p.Echada) return; p.Echada = true; Meter(p.Cola, conexion, AvisoRed.Desconecto, null, 0, true, ref p.UltimaVuelta); }
        public void Cerrar() { foreach (Punta p in puntas) Echar(p.Id); }

        sealed class Punta : ITransporteCliente
        {
            readonly TransporteMemoria red; public readonly int Id; public readonly List<Paquete> Cola = new List<Paquete>(); public double Desde, UltimaIda, UltimaVuelta; public bool Echada; bool fin; string error = ""; public long Baja, NBaja, Sube, NSube;
            public Punta(TransporteMemoria r, int id) { red = r; Id = id; }
            public bool Conectado { get { return !fin && red.ahora >= Desde; } }
            public string Error { get { return error; } }
            public void Actualizar() { }
            public bool Recibir(out byte[] datos, out int largo)
            {
                Paquete p; datos = null; largo = 0; if (fin || !red.Sacar(Cola, out p)) return false;
                if (p.Aviso == AvisoRed.Desconecto) { fin = true; error = "Se cortó la conexión"; return false; } datos = p.Datos; largo = p.Largo; return true;
            }
            public void Enviar(byte[] datos, int largo, bool fiable) { if (!Conectado || Echada) return; Sube += largo; NSube++; red.Meter(red.aSala, Id, AvisoRed.Datos, datos, largo, fiable, ref UltimaIda); }
            public void Cerrar() { if (fin) return; fin = true; red.Meter(red.aSala, Id, AvisoRed.Desconecto, null, 0, true, ref UltimaIda); }
        }
    }

    /// <summary>Dos transportes como si fueran uno: el del anfitrión en memoria y el de los invitados.</summary>
    public sealed class TransporteDoble : ITransporteServidor
    {
        readonly ITransporteServidor a, b;
        public TransporteDoble(ITransporteServidor propio, ITransporteServidor invitados) { a = propio; b = invitados; }
        /// <summary>Número de conexión visto desde afuera para una conexión del transporte propio.</summary>
        public static int DePropio(int conexion) { return conexion * 2; }
        public void Actualizar() { a.Actualizar(); b.Actualizar(); }
        public string Error { get { return b.Error; } }
        public bool Recibir(out int conexion, out AvisoRed aviso, out byte[] datos, out int largo)
        {
            if (a.Recibir(out conexion, out aviso, out datos, out largo)) { conexion *= 2; return true; }
            if (b.Recibir(out conexion, out aviso, out datos, out largo)) { conexion = conexion * 2 + 1; return true; } return false;
        }
        public void Enviar(int c, byte[] datos, int largo, bool fiable) { if ((c & 1) == 0) a.Enviar(c >> 1, datos, largo, fiable); else b.Enviar(c >> 1, datos, largo, fiable); }
        public void Echar(int c) { if ((c & 1) == 0) a.Echar(c >> 1); else b.Echar(c >> 1); }
        public void Cerrar() { a.Cerrar(); b.Cerrar(); }
    }
}
