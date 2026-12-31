using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cande.Vista
{
    /// <summary>El simulador no arma el juego entero: cada escena pone los sistemas que quiere mirar y su propia partida.</summary>
    public static class Arranque
    {
        public static IEnumerable<Sistema> Sistemas() { yield break; }
        public static Task<IMundo> AdelantarMundo() { return Task.FromResult<IMundo>(new MundoPlano()); }
        public static IPartida Solo(Catalogo f, Opciones o) { return null; }
        public static IPartida Anfitrion(Catalogo f, Opciones o, ITransporteServidor t, string codigo) { return null; }
        public static IPartida Invitado(Catalogo f, Opciones o, ITransporteCliente t) { return null; }
    }
}
