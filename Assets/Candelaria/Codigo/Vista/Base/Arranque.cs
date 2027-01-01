using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Único lugar donde se arma el juego: qué sistemas lleva la vista y en qué orden, y con qué mundo parte cada noche. Los módulos de la sala van en FabricaSala.
    /// Para agregar una parte nueva: su Sistema en Sistemas(), su envoltura del pueblo en FabricaSala.Envolver (la usan la sala, el cliente y las pruebas) y sus enchufes en Conexiones (o en EnchufesUI si son de la interfaz).
    /// </summary>
    public static class Arranque
    {
        /// <summary>
        /// Juego llama Cuadro y después CuadroTarde de todos, siempre en este orden:
        /// la cámara va primero para que nombres, halos y lluvia de ese mismo cuadro la vean donde quedó, y después la toman los que la piden prestada (salida, portada, disco, amanecer);
        /// la salida y el disfraz van antes de los monitos porque cambian lo que ellos dibujan; la disco y los locales, después del ambiente porque adentro lo pisan; la entrada, cuando ya se sabe qué pantallas están abiertas; los enchufes, al final.
        /// </summary>
        public static IEnumerable<Sistema> Sistemas()
        {
            AdelantarMundo();
            yield return new SistemaCamara();
            yield return new SistemaCiudad();
            yield return new SistemaUI();
            yield return new SistemaSalida();
            yield return new SistemaDisfraz();
            yield return new SistemaMonitos();
            yield return new SistemaPortada();
            yield return new SistemaAtmosfera();
            yield return new SistemaEfectos();
            yield return new SistemaAudio();
            yield return new SistemaHub();
            yield return new SistemaInteriores();
            yield return new SistemaMinis();
            yield return new SistemaPlan();
            yield return new SistemaCelularExtra();
            yield return new SistemaFavores();
            yield return new SistemaQuests();
            yield return new SistemaEfectosOla2();
            yield return new SistemaAmanecer();
            yield return new SistemaEntrada();
            yield return new Conexiones();
            yield return new EnchufesUI();
            yield return new EnchufesHub();
            yield return new EnchufesOla2();
        }

        // ---------- el mundo ----------
        static Task<IMundo> listo;
        /// <summary>Deja armándose en otro hilo el pueblo de la próxima noche, para que partir no pegue un tirón. Desde el hilo de Unity.</summary>
        public static Task<IMundo> AdelantarMundo()
        {
            if (listo != null) return listo; TextAsset t = Resources.Load<TextAsset>("Datos/mapa"); if (t == null) { Debug.LogError("Falta Resources/Datos/mapa.json"); return listo = Task.FromResult(FabricaSala.Envolver(new MundoPlano())); }
            string json = t.text; return listo = Task.Run(() => FabricaSala.Envolver(SistemaCiudad.LeerMundo(json)));
        }
        /// <summary>Cada partida se queda con su propio pueblo: las rejas y los puentes son de esa sala. Si el adelantado todavía no está, lo espera.</summary>
        public static IMundo CargarMundo()
        {
            Task<IMundo> t = AdelantarMundo(); listo = null; try { return t.Result; } catch (Exception e) { Debug.LogException(e); return FabricaSala.Envolver(new MundoPlano()); }
        }

        // ---------- las tres maneras de jugar ----------
        public static Sala NuevaSala(Catalogo f, IMundo m) { return FabricaSala.Nueva(m, f, Environment.TickCount); }
        public static IPartida Solo(Catalogo f, Opciones o) { return Local(f, o, null, ""); }
        public static IPartida Anfitrion(Catalogo f, Opciones o, ITransporteServidor t, string codigo) { return Local(f, o, t, codigo); }
        public static IPartida Invitado(Catalogo f, Opciones o, ITransporteCliente t) { return new ClientePartida(t, CargarMundo(), f, o.Nombre, o.Ficha, Identidad()); }
        /// <summary>La falla de un módulo queda en la consola y la noche sigue.</summary>
        static IPartida Local(Catalogo f, Opciones o, ITransporteServidor t, string codigo) { PartidaLocal p = new PartidaLocal(NuevaSala(f, CargarMundo()), o.Nombre, o.Ficha, t, codigo); p.Servidor.AlFallar = Debug.LogException; return p; }
        /// <summary>Con el mismo número, el que se cae y vuelve recupera a su amigo.</summary>
        static long Identidad() { long n; if (long.TryParse(PlayerPrefs.GetString("identidad", ""), out n) && n != 0) return n; n = ClientePartida.NuevaIdentidad(); PlayerPrefs.SetString("identidad", n.ToString()); PlayerPrefs.Save(); return n; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Limpiar() { listo = null; }
    }
}
