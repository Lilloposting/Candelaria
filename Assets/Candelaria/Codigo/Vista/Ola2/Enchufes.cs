#if CANDE_ENCHUFES_OLA2 || CANDE_SIMULADOR
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Conecta la ola 2 con la interfaz y los monitos. Va ULTIMO en Arranque.Sistemas(), cuando los demas ya se crearon.
    /// Quien integra: cuando esten unidas mod/ui, mod/monitos y mod/atmosfera, borrar el #if de este archivo (y su #endif).
    /// Orden: SistemaUI, SistemaSalida, SistemaDisfraz, SistemaMonitos, ambiente y efectos, SistemaPlan, SistemaCelularExtra, SistemaFavores, SistemaEfectosOla2 y al final este.
    /// </summary>
    public sealed class EnchufesOla2 : Sistema
    {
        protected override void Crear()
        {
            SistemaUI ui = SistemaUI.Yo; if (ui != null)
            {
                Kit.CapaDe = () => SistemaUI.Yo != null ? SistemaUI.Yo.CapaAjena : null; Kit.Sonar = Ui.Sonar; ui.IntroAjena = SistemaSalida.Yo != null;
                Kit.CaraDe = (id, tam) => { FichaJugable f = J.Fichas.Jugable(id); if (f == null) f = ui.CaraNpc(J.Fichas.Npc(id)); return f == null ? null : Ui.Cara(() => f, tam, null, null, "", false); };
                Kit.ItemDe = (clave, tam) => { string k = Iconos.Clave(clave); if (!Iconos.Existe(k)) return null; Lienzo l = new Lienzo((t, w, h) => Iconos.Dibujar(t, k, w * 0.5f, h * 0.5f, Mathf.Min(w, h))); l.style.width = tam; l.style.height = tam; return l; };
                System.Func<bool> antes = ui.OtroOcupa; ui.OtroOcupa = () => antes != null && antes() || SistemaPlan.Yo != null && SistemaPlan.Yo.Ocupa;
                if (SistemaPlan.Yo != null) SistemaPlan.Yo.Callado = () => Campo.Escribiendo || J.Ocupado && !SistemaPlan.Yo.Ocupa;
                if (SistemaCelularExtra.Yo != null) { foreach (AppExtra a in SistemaCelularExtra.Yo.Apps) ui.Celular.AgregarApp(a.Id, a.Nombre, a.Icono, a.Vista, a.AlAbrir, a.Cuadro); SistemaCelularExtra.Yo.Avisos = ui.Celular.Avisos; SistemaCelularExtra.Yo.CerrarCelular = ui.Celular.Cerrar; }
            }
#if !CANDE_SIMULADOR
            Kit.CabezaDe = id => SistemaMonitos.Yo != null ? SistemaMonitos.Yo.Cabeza(id) : Vector3.one * 9999f; SistemaEfectosOla2.Sacudir = SistemaEfectos.Sacudir; SistemaEfectosOla2.Lanzar = SistemaEfectos.Lanzar; SistemaEfectosOla2.Alumbrar = SistemaAtmosfera.Destello;
            SistemaSalida sa = SistemaSalida.Yo; SistemaMonitos mo = SistemaMonitos.Yo; if (sa != null && mo != null)
            {
                sa.RaizDe = mo.Raiz; sa.Repartir = Repartir;
                sa.CrearMuneco = ficha => { Muestra m = mo.CrearMuestra(ficha, null); if (m == null) return null; return new MunecoSalida { Raiz = m.Raiz, Poner = (p, g) => { m.Posicion = p; m.Giro = g; }, Pose = e => m.Pose = e, Gesto = m.Gesto, Quitar = m.Quitar }; };
            }
#endif
        }
#if !CANDE_SIMULADOR
        static void Repartir(Evento e)
        {
            SistemaMonitos.Yo.AlEvento(e); if (e.Tipo == TipoEvento.Sonido) SistemaAudio.TocarEn(e.Txt, e.Pos.U(), e.N); else if (e.Tipo == TipoEvento.Efecto) SistemaEfectos.Lanzar(e.Txt, e.Pos.U(), e.N, e.A);
        }
#endif
    }
}
#endif
