using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// La sala y quien juega en la misma máquina. Sola es la partida en solitario; con un transporte de invitados es la del anfitrión.
    /// En ambos casos el jugador local pasa por el mismo camino que un invitado, solo que sin demora.
    /// </summary>
    public sealed class PartidaLocal : IPartida
    {
        public readonly Sala Sala; public readonly ServidorPartida Servidor; readonly ClientePartida yo; readonly bool conInvitados;
        /// <summary>Congela todo. Solo sirve en solitario: con invitados el mundo sigue.</summary>
        public bool Pausa;

        public PartidaLocal(Sala sala, string nombre = "", string ficha = "", ITransporteServidor invitados = null, string codigo = "")
        {
            Sala = sala; conInvitados = invitados != null; TransporteMemoria mem = new TransporteMemoria(); int con; ITransporteCliente punta = mem.NuevoCliente(out con);
            Servidor = new ServidorPartida(sala, conInvitados ? (ITransporteServidor)new TransporteDoble(mem, invitados) : mem) { Codigo = codigo, ConexionLocal = conInvitados ? TransporteDoble.DePropio(con) : con };
            yo = new ClientePartida(punta, sala.Mundo, sala.Fichas, nombre, ficha, 0, true);
            for (int i = 0; i < 3 && !yo.Conectada; i++) { yo.Actualizar(0f, new Entrada()); Servidor.Actualizar(0f); } yo.Actualizar(0f, new Entrada());      // el saludo se hace aquí mismo: parte con todo listo y en el primer puesto
        }
        public void Actualizar(float dt, in Entrada entrada)
        {
            if (Pausa && !conInvitados) return; Servidor.Actualizar(dt); yo.Actualizar(dt, entrada);
        }
        public void Cerrar() { yo.Cerrar(); Servidor.Cerrar(); }

        public bool Conectada { get { return yo.Conectada; } }
        public string Error { get { return yo.Error; } }
        /// <summary>Con invitados: por qué se cortó la sala online; "" si anda bien. No termina la partida.</summary>
        public string ProblemaSala { get { return Servidor.Problema; } }
        public bool SoyAnfitrion { get { return true; } }
        public int MiSlot { get { return yo.MiSlot; } }
        public float PingMs { get { return 0f; } }
        public EstadoRun Run { get { return yo.Run; } }
        public EstadoPropio Yo { get { return yo.Yo; } }
        public IMundo Mundo { get { return Sala.Mundo; } }
        public Catalogo Fichas { get { return Sala.Fichas; } }
        public IList<EntidadVista> Entidades { get { return yo.Entidades; } }
        public EntidadVista Buscar(int id) { return yo.Buscar(id); }
        public EntidadVista Mia { get { return yo.Mia; } }
        public bool SacarEvento(out Evento e) { return yo.SacarEvento(out e); }
        public void Mensaje(string tipo, int a = 0, float n = 0f, string txt = "") { yo.Mensaje(tipo, a, n, txt); }
    }
}
