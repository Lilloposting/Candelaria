using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// "Todos son Abdo": mientras dura, a cada uno se le ve el cuerpo de Abdo (Efecto "disfraz:abdo", A = monito, N = segundos). Va justo ANTES de SistemaMonitos y después de SistemaUI: así el cuerpo cambia y mi pantalla sigue siendo la mía.
    /// El sistema de monitos arma el cuerpo una sola vez por entidad. Para que lo arme de nuevo, por un cuadro se le muestra como un objeto cualquiera; SistemaEfectosOla2 lo devuelve en ese mismo cuadro y tapa el cambio con humo.
    /// </summary>
    public sealed class SistemaDisfraz : Sistema
    {
        public static SistemaDisfraz Yo { get; private set; }
        sealed class Disfraz { public int Id, Modelo, Suyo = -1; public float Queda; public int Cambia; }
        readonly List<Disfraz> l = new List<Disfraz>(); readonly List<EntidadVista> prestadas = new List<EntidadVista>(); readonly List<int> modelos = new List<int>();
        protected override void Crear() { Yo = this; }
        public override void PartidaNueva(IPartida p) { l.Clear(); prestadas.Clear(); modelos.Clear(); }
        public override void FaseNueva(Fase f) { if (f != Fase.Run) l.Clear(); }
        public void Poner(int id, int modelo, float seg)
        { if (seg <= 0f) return; for (int i = 0; i < l.Count; i++) if (l[i].Id == id) { l[i].Queda = seg; return; } l.Add(new Disfraz { Id = id, Modelo = modelo, Queda = seg, Cambia = 1 }); }
        public bool Disfrazado(int id) { for (int i = 0; i < l.Count; i++) if (l[i].Id == id) return true; return false; }
        public override void Cuadro(float dt)
        {
            IPartida p = J.Partida; prestadas.Clear(); modelos.Clear(); if (p == null) return;
            for (int i = l.Count - 1; i >= 0; i--)
            {
                Disfraz d = l[i]; EntidadVista e = p.Buscar(d.Id); if (e == null || e.Clase != Clase.Monito) { l.RemoveAt(i); continue; } if (d.Suyo < 0) d.Suyo = e.Modelo; if (d.Suyo == d.Modelo) { l.RemoveAt(i); continue; }          // Abdo no necesita disfraz
                bool antes = d.Queda > 0f; d.Queda -= dt; if (antes && d.Queda <= 0f) d.Cambia = 1; e.Modelo = d.Queda > 0f ? d.Modelo : d.Suyo;
                if (d.Cambia > 0) { d.Cambia--; prestadas.Add(e); modelos.Add(e.Modelo); e.Clase = Clase.Objeto; e.Modelo = (int)TipoObjeto.Proyectil; } else if (d.Queda <= 0f) l.RemoveAt(i);
            }
        }
        /// <summary>Devuelve los que este cuadro se mostraron como objeto. Lo llama SistemaEfectosOla2, que va después de los monitos.</summary>
        public void Devolver() { for (int i = 0; i < prestadas.Count; i++) { prestadas[i].Clase = Clase.Monito; prestadas[i].Modelo = modelos[i]; } prestadas.Clear(); modelos.Clear(); }
    }
}
