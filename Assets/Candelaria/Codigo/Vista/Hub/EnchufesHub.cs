namespace Cande.Vista
{
    /// <summary>Conecta la disco con la interfaz, los monitos y el amanecer. Va al final en Arranque.Sistemas().</summary>
    public sealed class EnchufesHub : Sistema
    {
        protected override void Crear()
        {
            SistemaUI ui = SistemaUI.Yo; if (SistemaHub.Yo == null) return; if (ui != null)
            {
                ui.Ocupa(() => SistemaHub.Yo.Ocupa); SistemaHub.Sonar = Ui.Sonar; SistemaHub.Escribiendo = () => Campo.Escribiendo; SistemaHub.AlTapar = ui.Tapar; SistemaHub.MiniPoderDe = SistemaUI.MiniPoder;
                // los retratos son los del estudio de la interfaz: fotos del monito en 3D
                SistemaHub.RetratoDe = id => { FichaJugable f = J.Fichas.Jugable(id); if (f == null) f = ui.CaraNpc(J.Fichas.Npc(id)); if (f == null || Retrato.FotoDe == null || Lienzo.TexturaDe == null) return null; int n = Retrato.FotoDe(f); return n >= 0 ? Lienzo.TexturaDe(n) : null; };
            }
            SistemaHub.Amaneciendo = () => SistemaAmanecer.Yo != null && SistemaAmanecer.Yo.Mostrando; SistemaHub.CortarAmanecer = () => { if (SistemaAmanecer.Yo != null) SistemaAmanecer.Yo.Cerrar(); };
            SistemaMonitos mo = SistemaMonitos.Yo; if (mo != null) SistemaHub.CrearMuneco = (ficha, padre) => { Muestra m = mo.CrearMuestra(ficha, padre); if (m == null) return null; return new MunecoHub { Raiz = m.Raiz, Poner = (p, g) => { m.Posicion = p; m.Giro = g; }, Pose = e => m.Pose = e, Bailar = m.Bailar, Gesto = m.Gesto, Quitar = m.Quitar }; };
        }
    }
}
