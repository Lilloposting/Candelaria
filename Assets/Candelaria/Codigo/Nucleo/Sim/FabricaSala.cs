using System.Collections.Generic;

namespace Cande
{
    /// <summary>Arma la sala con todas las reglas del juego. Es el unico lugar que conoce a todos los modulos, su orden y lo poco que se preguntan entre ellos.</summary>
    public static class FabricaSala
    {
        /// <summary>
        /// El orden importa: primero lo que prepara la noche (la disco, las rejas, quien anda en la calle, los encuentros), despues lo que la mueve, y al final los amigos, que miran como quedo todo.
        /// Encuentros y ola 2 van antes de Items porque sus items los usan ellos; Conos tambien (el cono en la mano es suyo). Paradas va despues de Amigos: adentro de un local los mueve ella. Quests va despues de Amigos (sujeta a los que esperan) y antes de Finales (dice donde se durmio cada uno). Finales cierra.
        /// Waja va justo antes de Gente: los pacos que trae y a los que les dice dónde buscar los mueve ConductaPaco en ese mismo tick.
        /// </summary>
        public static Sala Nueva(IMundo mundo, Catalogo fichas, int semilla)
        {
            ModuloDirector director = new ModuloDirector(); foreach (string id in ModuloParadas.DeAdentro) director.Mios.Remove(id);          // atienden adentro del local
            director.Mios.Remove("la_del_after");                                                                                             // la pone su quest (ModuloQuests), no la calle
            MapaPueblo pueblo = Pueblo(mundo); PuntoMapa plaza = null; ModuloEncuentros encuentros = new ModuloEncuentros(); ModuloPoderes poderes = new ModuloPoderes();
            if (pueblo != null) foreach (PuntoMapa p in pueblo.Datos.Puntos) { encuentros.Puntos[p.Id] = p.Pos; if (p.Id == "vende_mota") plaza = p; }
            ModuloParadas paradas = new ModuloParadas
            {
                Plaza = s => plaza == null ? (V2?)null : Uno(s, plaza),                                                       // cada noche en otra parte
                AfterDe = s => { EncAfter a = encuentros.Buscar("after") as EncAfter; return a != null ? a.Casa : -1; }       // la fiesta del patio y la de adentro son la misma
            };
            return new Sala(mundo, fichas, semilla)
                .Con(new ModuloHub()).Con(new ModuloReja()).Con(director).Con(encuentros)
                .Con(new ModuloSalida()).Con(new ModuloPlan()).Con(new ModuloCelular()).Con(new ModuloDespertar()).Con(new ModuloExtras()).Con(new ModuloFavores())
                .Con(new ModuloConos()).Con(new ModuloClinica()).Con(new ModuloLugares()).Con(new ModuloItems()).Con(new ModuloPestes()).Con(new ModuloUber())
                .Con(new ModuloMiniPoderes()).Con(poderes).Con(new ModuloWaja()).Con(new ModuloGente()).Con(new ModuloPeatones()).Con(new ModuloAmigos { Asesor = poderes }).Con(paradas).Con(new ModuloQuests()).Con(new ModuloFinales());
        }
        static V2 Uno(Sala s, PuntoMapa p) { int k = s.Azar.Entre(0, p.Otros.Count + 1); return k == 0 ? p.Pos : p.Otros[k - 1]; }

        /// <summary>El pueblo con lo que se le agrega adentro: la disco y los locales. La sala y cada cliente usan la misma envoltura.</summary>
        public static IMundo Envolver(IMundo pueblo) { return new MundoConInteriores(new MundoConHub(pueblo)); }
        /// <summary>El mapa de verdad detras de las envolturas, o null si es un mundo de prueba.</summary>
        public static MapaPueblo Pueblo(IMundo m)
        {
            while (true) { MundoConInteriores a = m as MundoConInteriores; if (a != null) { m = a.Base; continue; } MundoConHub b = m as MundoConHub; if (b != null) { m = b.Pueblo; continue; } return m as MapaPueblo; }
        }
    }
}
