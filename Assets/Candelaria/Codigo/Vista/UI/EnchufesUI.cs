using System.Threading.Tasks;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Conecta la interfaz con los demás sistemas: minijuegos, sonidos, cabezas y caras 3D de los monitos y el pueblo detrás del menú. Lo de la disco va en EnchufesHub y lo de la ola 2 en EnchufesOla2.
    /// </summary>
    public sealed class EnchufesUI : Sistema
    {
        IMundo muestra; Lugar disco;

        protected override void Crear()
        {
            SistemaUI u = SistemaUI.Yo; if (u == null) return;
            u.Ocupa(() => SistemaMinis.Yo != null && SistemaMinis.Yo.Jugando);
            // sonidos: las claves de la interfaz pasan a las del banco de audio. Volumen, música y calidad ya los lee cada sistema de Juego.Opciones
            Ui.AlSonar = k => { switch (k) { case "pasar": case "tic": SistemaAudio.Tocar("mover", 0.35f); break; case "clic": case "abrir": case "cerrar": SistemaAudio.Tocar("clic", k == "clic" ? 0.8f : 0.5f); break; case "acierto": SistemaAudio.Tocar("reja_acierto"); break; case "fallo": SistemaAudio.Tocar("reja_falla"); break; case "gano": SistemaAudio.Tocar("victoria"); break; case "poder_listo": SistemaAudio.Tocar("magia", 0.5f); break; case "destino": SistemaAudio.Tocar("aviso"); break; default: SistemaAudio.Tocar(k); break; } };
            // monitos: nombres sobre la cabeza y las caras en 3D
            SistemaMonitos mo = SistemaMonitos.Yo; if (mo != null) { u.CabezaDe = id => mo.Cabeza(id); u.ModeloDe = (id, capa) => Modelo(mo.CrearMuestra(id, null, capa)); }
            if (mo != null) SistemaMinis.ActorDe = (id, padre, capa) => { Muestra m = mo.CrearMuestra(id, padre, capa); return m == null ? null : new ActorMini { Raiz = m.Raiz, Poner = (p, g) => { m.Posicion = p; m.Giro = g; }, Pose = e => m.Pose = e, Bailar = m.Bailar, Gesto = m.Gesto, Quitar = m.Quitar }; };
            // el pueblo detrás del menú
            SistemaPortada po = SistemaPortada.Yo; SistemaCiudad ci = SistemaCiudad.Yo; if (po != null && ci != null) { Task<IMundo> t = Arranque.AdelantarMundo(); po.Avance = () => ci.Avance; po.Disco = () => { if (muestra == null && t.Status == TaskStatus.RanToCompletion) { muestra = t.Result; disco = muestra.BuscarLugar("candelaria"); } return disco; }; po.Suelo = (x, z) => muestra != null ? muestra.Suelo(x, z, 2f) : 0f; }
        }
        static Modelo3D Modelo(Muestra m) { return m == null ? null : new Modelo3D { Raiz = m.Raiz, Cabeza = () => m.Cabeza, Poner = (p, g) => { m.Posicion = p; m.Giro = g; }, Pose = e => m.Pose = e, Bailar = m.Bailar, Gesto = m.Gesto, Quitar = m.Quitar }; }
    }
}
