#if CANDE_ENCHUFES_HUB
using System;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Conecta la disco con la interfaz y los monitos. Va ÚLTIMO en Arranque.Sistemas(), después de SistemaHub, SistemaUI y SistemaMonitos.
    /// Quien integra: cuando estén unidas mod/ui y mod/monitos, borrar el #if de este archivo. El mini poder sale de SistemaUI.MiniPoderDe (tabla MiniPoderes).
    /// </summary>
    public sealed class EnchufesHub : Sistema
    {
        bool tapado;
        protected override void Crear()
        {
            SistemaUI ui = SistemaUI.Yo; SistemaHub hub = SistemaHub.Yo; if (hub == null) return; if (ui != null)
            {
                ui.HubJugable = true; SistemaHub.Sonar = Ui.Sonar; SistemaHub.Escribiendo = () => Campo.Escribiendo; SistemaHub.AlTapar = si => tapado = si; if (SistemaHub.MiniPoderDe == null) SistemaHub.MiniPoderDe = id => ui.MiniPoderDe != null ? ui.MiniPoderDe(id) : null;
                Func<bool> antes = ui.OtroOcupa; ui.OtroOcupa = () => antes != null && antes() || SistemaHub.Yo != null && SistemaHub.Yo.Ocupa;
                // los retratos son los del estudio de la interfaz: fotos del monito en 3D
                SistemaHub.RetratoDe = id => { FichaJugable f = J.Fichas.Jugable(id); if (f == null) f = ui.CaraNpc(J.Fichas.Npc(id)); if (f == null || Retrato.FotoDe == null || Lienzo.TexturaDe == null) return null; int n = Retrato.FotoDe(f); return n >= 0 ? Lienzo.TexturaDe(n) : null; };
            }
            SistemaHub.Amaneciendo = () => SistemaAmanecer.Yo != null && SistemaAmanecer.Yo.Mostrando; SistemaHub.CortarAmanecer = () => { if (SistemaAmanecer.Yo != null) SistemaAmanecer.Yo.Cerrar(); };
            SistemaMonitos mo = SistemaMonitos.Yo; if (mo != null) SistemaHub.CrearMuneco = (ficha, padre) => { Muestra m = mo.CrearMuestra(ficha, padre); if (m == null) return null; return new MunecoHub { Raiz = m.Raiz, Poner = (p, g) => { m.Posicion = p; m.Giro = g; }, Pose = e => m.Pose = e, Bailar = m.Bailar, Gesto = m.Gesto, Quitar = m.Quitar }; };
        }
        /// <summary>La disco trae su propia pantalla de elegir, su letrero con el código y su resumen: los de la interfaz no se muestran.</summary>
        public override void CuadroTarde(float dt)
        {
            SistemaUI ui = SistemaUI.Yo; EstadoRun r = J.Partida != null ? J.Partida.Run : null; if (ui == null || r == null || ui.Hud == null) return; bool lobby = r.Fase == Fase.Lobby; if (ui.Lobby.Abierta) Ui.Ver(ui.Lobby.Raiz, false); if (ui.Final.Abierta) Ui.Ver(ui.Final.Raiz, false);
            if (lobby) { if (ui.Hud.Abierta) Ui.Ver(ui.Hud.Raiz, !tapado); if (ui.Etiquetas.Abierta) Ui.Ver(ui.Etiquetas.Raiz, !tapado); if (ui.Chat.Abierta) Ui.Ver(ui.Chat.Raiz, !tapado); }
        }
    }
}
#endif
