namespace Cande
{
    /// <summary>Arma la sala con todas las reglas del juego. Es el unico lugar que conoce a todos los modulos y su orden.</summary>
    public static class FabricaSala
    {
        /// <summary>Personajes de modulos que todavia no estan en la sala (encuentros, ola 2): mientras tanto los coloca el director con su conducta basica. Al agregar su modulo, sacarlos de aqui.</summary>
        static readonly string[] Prestados = { "anfitrion_after", "choro_copec", "curao_bandejon", "el_pegote", "el_regador", "funado_cobs", "la_que_jotea", "vago_disco", "vende_mota" };

        /// <summary>El orden importa: primero lo que prepara la noche, despues lo que la mueve y al final los amigos, que miran como quedo todo.</summary>
        public static Sala Nueva(IMundo mundo, Catalogo fichas, int semilla)
        {
            ModuloDirector director = new ModuloDirector(); foreach (string id in Prestados) director.Mios.Add(id);
            ModuloPoderes poderes = new ModuloPoderes();
            return new Sala(mundo, fichas, semilla)
                .Con(new ModuloHub()).Con(new ModuloReja()).Con(director)
                .Con(new ModuloLugares()).Con(new ModuloItems()).Con(new ModuloPestes()).Con(new ModuloUber())
                .Con(new ModuloMiniPoderes()).Con(poderes).Con(new ModuloGente()).Con(new ModuloAmigos { Asesor = poderes }).Con(new ModuloFinales());
        }
    }
}
