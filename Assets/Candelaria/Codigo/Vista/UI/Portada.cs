using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Lo que hay detrás del menú (y del lobby, si no se juega adentro de la disco): la vereda de Candelaria en 3D, con una cámara lenta y cuatro amigos bailando.
    /// Va después de SistemaUI, SistemaMonitos y la cámara de juego: mientras Activa sea true, la cámara es de aquí. Sin Disco o sin Avance no hace nada.
    /// </summary>
    public sealed class SistemaPortada : Sistema
    {
        public static SistemaPortada Yo { get; private set; }
        /// <summary>El lugar "candelaria" del mapa, o null mientras se lee.</summary>
        public Func<Lugar> Disco;
        /// <summary>0..1: cuánto falta para que el pueblo esté completo en pantalla (SistemaCiudad.Avance).</summary>
        public Func<float> Avance;
        /// <summary>Altura del suelo en un punto; sin esto, 0.</summary>
        public Func<float, float, float> Suelo;
        /// <summary>La portada tiene la cámara.</summary>
        public bool Activa { get; private set; }
        /// <summary>Hay pueblo 3D que mostrar detrás de los menús.</summary>
        public bool Lista { get { return Disco != null && Disco() != null && (Avance == null || Avance() >= 1f); } }

        readonly List<Modelo3D> gente = new List<Modelo3D>(); int semilla; float t, tBaile, campo;
        protected override void Crear() { Yo = this; semilla = Environment.TickCount & 0xFFFF; }
        bool Toca { get { if (J.Partida == null) return true; EstadoRun r = J.Partida.Run; return r != null && r.Fase == Fase.Lobby && (SistemaUI.Yo == null || !SistemaUI.Yo.HubJugable); } }

        public override void Cuadro(float dt)
        {
            bool a = Toca && Lista; if (a != Activa) { Activa = a; if (a) Entrar(); else Salir(); } if (!Activa) return; t += dt; tBaile += dt; if (gente.Count > 0 && tBaile > 9f) { tBaile = 0f; Modelo3D m = gente[(int)(t / 9f) % gente.Count]; if (m.Bailar != null) m.Bailar(semilla++ % 8); }
        }
        void Entrar()
        {
            t = 0f; if (J.Camara != null) campo = J.Camara.fieldOfView; SistemaUI u = SistemaUI.Yo; if (u == null || u.ModeloDe == null || J.Fichas == null || J.Fichas.Jugables.Count == 0) return; int n = J.Fichas.Jugables.Count; semilla += 5;
            for (int i = 0; i < 4; i++) { Modelo3D m = u.ModeloDe(J.Fichas.Jugables[(semilla + i * 7) % n].Id, 0); if (m == null) continue; Vector3 p = Punto(14.4f + (i % 2) * 1.5f, 6.4f - i * 1.6f, 0f); if (Suelo != null) p.y = Suelo(p.x, p.z); Vector3 v = Ojo(0f) - p; m.Mover(p, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg + (i % 2 == 0 ? 14f : -18f)); if (m.Bailar != null) m.Bailar((semilla + i * 3) % 8); gente.Add(m); }
        }
        void Salir() { foreach (Modelo3D m in gente) if (m.Quitar != null) m.Quitar(); gente.Clear(); if (J.Camara != null && campo > 1f) J.Camara.fieldOfView = campo; }
        public override void PartidaNueva(IPartida p) { if (Activa && !Toca) { Activa = false; Salir(); } }

        /// <summary>Metros desde la puerta: hacia la calle y hacia la derecha del que sale.</summary>
        Vector3 Punto(float afuera, float derecha, float alto) { Lugar l = Disco(); V2 f = Mate.Dir(l.RumboEntrada), p = l.Entrada + f * afuera + f.Derecha * derecha; return new Vector3(p.X, alto, p.Z); }
        Vector3 Ojo(float k) { return Punto(22.6f, 5f + k, 1.7f); }
        public override void CuadroTarde(float dt)
        {
            if (!Activa || J.Camara == null) return; Vector3 o = Ojo(Mathf.Sin(t * 0.11f) * 1.5f); if (Suelo != null) o.y += Suelo(o.x, o.z); o.y += Mathf.Sin(t * 0.23f) * 0.12f; Vector3 m = Punto(0.6f, 10f + Mathf.Sin(t * 0.09f) * 0.8f, 4.6f); if (Suelo != null) m.y += Suelo(m.x, m.z);
            Transform c = J.Camara.transform; c.position = o; c.LookAt(m); c.rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.31f) * 0.5f); J.Camara.fieldOfView = 62f;
        }
    }
}
