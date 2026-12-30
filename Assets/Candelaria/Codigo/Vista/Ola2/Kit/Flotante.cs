using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista.Ola2
{
    /// <summary>Un cartelito que sigue la cabeza de alguien: el globo de un antojo, la barra de "lo están despertando", "¿quién es ese?".</summary>
    public sealed class Flotante
    {
        public int Id; public string Clave = ""; public float Queda, Edad, Sobre = 0.55f, Lejos = 60f; public bool Late; public readonly VisualElement Raiz, Caja; float alfa;
        public Flotante(string clases) { Caja = Kit.Caja("o2-fl-c " + clases); Raiz = Kit.Movil(Kit.Caja("o2-fl", Kit.Caja("o2-fl-x", Caja))); }
        /// <summary>false cuando ya se fue del todo.</summary>
        public bool Cuadro(IPartida p, Camera c, float dt, float t)
        {
            Edad += dt; Queda -= dt; EntidadVista e = p.Buscar(Id); bool hay = Queda > 0f && e != null && e.Pose != Estado.Adentro; Vector2 q = Vector2.zero; float d = 0f; if (e != null) { Vector3 m = Kit.Cabeza(e) + Vector3.up * Sobre; d = Vector3.Distance(c.transform.position, m); hay &= Kit.APantalla(c, m, out q) && d < Lejos; }
            alfa = Mathf.MoveTowards(alfa, hay ? 1f : 0f, dt * 5f); if (alfa <= 0.01f && Queda <= 0f) return false; float a = alfa * Mathf.Clamp01((Lejos - d) / (Lejos * 0.2f)); Kit.Alfa(Raiz, a); if (e == null) return Queda > 0f || alfa > 0.01f;
            Kit.Mover(Raiz, q.x, q.y + (Late ? Mathf.Sin(t * 3.1f + Id) * 4f : 0f)); Kit.Escala(Raiz, Mathf.Lerp(1f, 0.5f, Mathf.Clamp01((d - 5f) / 45f)) * Mathf.Lerp(0.3f, 1f, Kit.Rebote(Edad * 3.5f))); return true;
        }
    }

    /// <summary>Los cartelitos que hay ahora.</summary>
    public sealed class Flotantes
    {
        readonly List<Flotante> l = new List<Flotante>(); readonly VisualElement capa;
        public Flotantes(VisualElement capa) { this.capa = capa; }
        public Flotante Buscar(int id, string clave) { for (int i = 0; i < l.Count; i++) if (l[i].Id == id && l[i].Clave == clave) return l[i]; return null; }
        public Flotante Nuevo(int id, string clave, string clases, float queda) { Flotante f = new Flotante(clases) { Id = id, Clave = clave, Queda = queda }; l.Add(f); capa.Add(f.Raiz); return f; }
        public void Quitar(int id, string clave) { Flotante f = Buscar(id, clave); if (f != null) f.Queda = Mathf.Min(f.Queda, 0f); }
        public void Vaciar() { for (int i = 0; i < l.Count; i++) l[i].Raiz.RemoveFromHierarchy(); l.Clear(); }
        public void Cuadro(IPartida p, Camera c, float dt, float t) { for (int i = l.Count - 1; i >= 0; i--) if (!l[i].Cuadro(p, c, dt, t)) { l[i].Raiz.RemoveFromHierarchy(); l.RemoveAt(i); } }
    }
}
