namespace Cande
{
    /// <summary>Arma la sala con todas las reglas del juego. Es el unico lugar que conoce a todos los modulos y su orden.</summary>
    public static class FabricaSala
    {
        /// <summary>El orden importa: primero lo que prepara la noche, despues lo que la mueve y al final los amigos, que miran como quedo todo.</summary>
        public static Sala Nueva(IMundo mundo, Catalogo fichas, int semilla)
        {
            ModuloPoderes poderes = new ModuloPoderes();
            return new Sala(mundo, fichas, semilla)
                .Con(new ModuloReja()).Con(new ModuloDirector())
                .Con(new ModuloLugares()).Con(new ModuloItems()).Con(new ModuloPestes()).Con(new ModuloUber())
                .Con(poderes).Con(new ModuloGente()).Con(new ModuloAmigos { Asesor = poderes });
        }
    }
}
