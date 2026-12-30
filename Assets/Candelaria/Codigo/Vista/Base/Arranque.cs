using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Único lugar donde se arma el juego: qué módulos lleva la sala y qué sistemas lleva la vista. Lo completa quien integra.</summary>
    public static class Arranque
    {
        public static IEnumerable<Sistema> Sistemas() { yield break; }
        /// <summary>Cada partida lee su propio pueblo: las rejas y los puentes son de esa sala.</summary>
        public static IMundo CargarMundo() { TextAsset t = Resources.Load<TextAsset>("Datos/mapa"); if (t != null) return MapaPueblo.Leer(t.text); Debug.LogError("Falta Resources/Datos/mapa.json"); return new MundoPlano(); }
        public static Sala NuevaSala(Catalogo f, IMundo m) { return FabricaSala.Nueva(m, f, System.Environment.TickCount); }
        public static IPartida Solo(Catalogo f, Opciones o) { return Local(f, o, null, ""); }
        public static IPartida Anfitrion(Catalogo f, Opciones o, ITransporteServidor t, string codigo) { return Local(f, o, t, codigo); }
        public static IPartida Invitado(Catalogo f, Opciones o, ITransporteCliente t) { return new ClientePartida(t, CargarMundo(), f, o.Nombre, o.Ficha, Identidad()); }
        /// <summary>La falla de un módulo queda en la consola y la noche sigue.</summary>
        static IPartida Local(Catalogo f, Opciones o, ITransporteServidor t, string codigo) { PartidaLocal p = new PartidaLocal(NuevaSala(f, CargarMundo()), o.Nombre, o.Ficha, t, codigo); p.Servidor.AlFallar = Debug.LogException; return p; }
        /// <summary>Con el mismo número, el que se cae y vuelve recupera a su amigo.</summary>
        static long Identidad() { long n; if (long.TryParse(PlayerPrefs.GetString("identidad", ""), out n) && n != 0) return n; n = ClientePartida.NuevaIdentidad(); PlayerPrefs.SetString("identidad", n.ToString()); PlayerPrefs.Save(); return n; }
    }
}
