using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Único lugar donde se arma el juego: qué sistemas lleva la vista y en qué orden, y con qué mundo parte cada noche. Los módulos de la sala van en FabricaSala.
    /// Para agregar una parte nueva: su Sistema en Sistemas(), su envoltura del pueblo en Envolver() y sus enchufes en Conexiones (o en EnchufesUI si son de la interfaz).
    /// </summary>
    public static class Arranque
    {
        /// <summary>
        /// Juego llama Cuadro y después CuadroTarde de todos, siempre en este orden:
        /// la cámara va primero para que nombres, halos y lluvia de ese mismo cuadro la vean donde quedó; la entrada va al final, cuando ya se sabe qué pantallas están abiertas.
        /// </summary>
        public static IEnumerable<Sistema> Sistemas()
        {
            AdelantarMundo();
            // mod/control: aquí va SistemaCamara
            yield return new SistemaCiudad();
            yield return new SistemaUI();
            yield return new SistemaMonitos();
            yield return new SistemaPortada();                      // después de la cámara: en el menú manda ella
            // mod/hub: SistemaHub · mod/paradas: SistemaInteriores · mod/ola2: SistemaPlan, SistemaCelularExtra, SistemaSalida, SistemaFavores
            yield return new SistemaAtmosfera();
            yield return new SistemaEfectos();
            yield return new SistemaAudio();
            SistemaMinis minis = new SistemaMinis(); EnchufesUI.Minis = minis; yield return minis;
            // mod/control: aquí va SistemaEntrada
            yield return new Conexiones();
            yield return new EnchufesUI();
            // mod/ola2: EnchufesOla2, al final
        }

        // ---------- el mundo ----------
        static Task<IMundo> listo;
        /// <summary>Deja armándose en otro hilo el pueblo de la próxima noche, para que partir no pegue un tirón. Desde el hilo de Unity.</summary>
        public static Task<IMundo> AdelantarMundo()
        {
            if (listo != null) return listo; TextAsset t = Resources.Load<TextAsset>("Datos/mapa"); if (t == null) { Debug.LogError("Falta Resources/Datos/mapa.json"); return listo = Task.FromResult<IMundo>(new MundoPlano()); }
            string json = t.text; return listo = Task.Run(() => Envolver(SistemaCiudad.LeerMundo(json)));
        }
        /// <summary>Lo que se le agrega al pueblo antes de jugar. Sala y cliente usan el mismo.</summary>
        static IMundo Envolver(MapaPueblo m)
        {
            // mod/hub: new MundoConHub(m) · mod/paradas: new MundoConInteriores(...)
            return m;
        }
        /// <summary>Cada partida se queda con su propio pueblo: las rejas y los puentes son de esa sala. Si el adelantado todavía no está, lo espera.</summary>
        public static IMundo CargarMundo()
        {
            Task<IMundo> t = AdelantarMundo(); listo = null; try { return t.Result; } catch (Exception e) { Debug.LogException(e); return new MundoPlano(); }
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
