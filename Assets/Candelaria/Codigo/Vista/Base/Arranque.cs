using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Único lugar donde se arma el juego: qué módulos lleva la sala y qué sistemas lleva la vista. Lo completa quien integra.</summary>
    public static class Arranque
    {
        public static IEnumerable<Sistema> Sistemas() { yield break; }
        public static IMundo CargarMundo() { return new MundoPlano(); }
        public static Sala NuevaSala(Catalogo f, IMundo m) { return new Sala(m, f, System.Environment.TickCount); }
        public static IPartida Solo(Catalogo f, Opciones o) { throw new System.NotImplementedException(); }
        public static IPartida Anfitrion(Catalogo f, Opciones o, ITransporteServidor t, string codigo) { throw new System.NotImplementedException(); }
        public static IPartida Invitado(Catalogo f, Opciones o, ITransporteCliente t) { throw new System.NotImplementedException(); }
    }
}
