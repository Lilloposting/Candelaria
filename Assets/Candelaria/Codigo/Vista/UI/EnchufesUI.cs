#if CANDE_ENCHUFES_UI
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Conecta la interfaz con los demás módulos. Quien integra: cuando estén unidas las ramas lugares, minipoderes, hub, mapa, minis, atmosfera, monitos y ciudad, borrar el #if de este
    /// archivo y poner en Arranque.Sistemas(), en este orden: SistemaUI, SistemaMonitos, SistemaPortada, …, EnchufesUI y al final EnchufesOla2. Si falta un módulo, se borra su línea y la interfaz sigue con lo suyo.
    /// </summary>
    public sealed class EnchufesUI : Sistema
    {
        /// <summary>SistemaMinis no guarda su instancia: Arranque la deja aquí.</summary>
        public static SistemaMinis Minis;
        Task<Lugar> leyendo;

        protected override void Crear()
        {
            SistemaUI u = SistemaUI.Yo; if (u == null) return;
            // items y tiendas (lugares)
            u.ItemDe = id => { ItemInfo i = CatalogoItems.Buscar(id); return i != null ? Ficha(i, i.Precio) : (FichaItem?)null; };
            u.CartaDe = id => { List<FichaItem> r = new List<FichaItem>(); IMundo w = J.Partida != null ? J.Partida.Mundo : null; foreach (Oferta o in CatalogoItems.Ofertas(id, w)) r.Add(Ficha(o.Item, o.Precio)); return r; };
            // tablas de texto (mini poderes, hub, mapa)
            u.MiniPoderDe = id => { MiniPoder m = MiniPoderes.De(id); return m.Nombre != "" ? new[] { m.Nombre, m.Descripcion } : null; };
            u.RecuerdoDe = id => { FichaRecuerdo r = Recuerdos.Buscar(id); return r != null ? new[] { r.Nombre, r.Que } : null; };
            u.BarrioDe = c => c.Barrio;
            // la disco: el lobby se juega adentro
            u.HubJugable = true;
            // minijuegos
            u.MiniAjeno = SistemaMinis.Dibuja; System.Func<bool> antes = u.OtroOcupa; u.OtroOcupa = () => antes != null && antes() || Minis != null && Minis.Jugando;
            // sonidos: las claves de la interfaz pasan a las del banco de audio. Volumen, música y calidad ya los lee cada sistema de Juego.Opciones
            Ui.AlSonar = k => { switch (k) { case "pasar": case "tic": SistemaAudio.Tocar("mover", 0.35f); break; case "clic": case "abrir": case "cerrar": SistemaAudio.Tocar("clic", k == "clic" ? 0.8f : 0.5f); break; case "acierto": SistemaAudio.Tocar("reja_acierto"); break; case "fallo": SistemaAudio.Tocar("reja_falla"); break; case "gano": SistemaAudio.Tocar("victoria"); break; case "poder_listo": SistemaAudio.Tocar("magia", 0.5f); break; case "destino": SistemaAudio.Tocar("aviso"); break; default: SistemaAudio.Tocar(k); break; } };
            // monitos: nombres sobre la cabeza y las caras en 3D
            SistemaMonitos mo = SistemaMonitos.Yo; if (mo != null) { u.CabezaDe = id => mo.Cabeza(id); u.ModeloDe = (id, capa) => Modelo(mo.CrearMuestra(id, null, capa)); }
            // el pueblo detrás del menú
            SistemaPortada po = SistemaPortada.Yo; SistemaCiudad ci = SistemaCiudad.Yo; if (po != null && ci != null) { po.Avance = () => ci.Avance; TextAsset t = Resources.Load<TextAsset>("Datos/mapa"); string json = t != null ? t.text : null; leyendo = Task.Run(() => json != null ? MapaDatos.Leer(json).Lugares.Find(l => l.Id == "candelaria") : null); po.Disco = () => leyendo.Status == TaskStatus.RanToCompletion ? leyendo.Result : null; }
        }
        /// <summary>La disco pide abrir la guardarropía: es la misma elección de amigo del lobby.</summary>
        public override void AlEvento(in Evento e) { if (e.Tipo == TipoEvento.Hub && e.Txt == "pantalla|guardarropia" && SistemaUI.Yo != null && !SistemaUI.Yo.ElegirAjeno) SistemaUI.Yo.AbrirGuardarropia(); }
        static FichaItem Ficha(ItemInfo i, int precio) { return new FichaItem { Id = i.Id, Nombre = i.Nombre, Descripcion = i.Descripcion, Icono = i.Icono, Precio = precio }; }
        static Modelo3D Modelo(Muestra m) { return m == null ? null : new Modelo3D { Raiz = m.Raiz, Cabeza = () => m.Cabeza, Poner = (p, g) => { m.Posicion = p; m.Giro = g; }, Pose = e => m.Pose = e, Bailar = m.Bailar, Gesto = m.Gesto, Quitar = m.Quitar }; }
    }
}
#endif
