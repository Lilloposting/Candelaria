using System;
using System.Collections.Generic;
using Cande.Puro;
using Apreton = Cande.Boton;        // la interfaz tiene otra clase Boton en este mismo espacio
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Dueña de J.Camara. Al hombro del monito propio; libre alrededor del fantasma; lenta frente a Candelaria en el menú y en el lobby. Las cuentas están en Cande.Puro.Orbita.
    /// Va antes que SistemaPortada, SistemaSalida, SistemaUI e SistemaInteriores en Arranque.Sistemas(): los demás leen la cámara, o la toman, en CuadroTarde.
    /// Quien quiera la cámara un rato: SistemaCamara.Ceder(() => estoyActivo). Mientras devuelva true aquí no se toca nada, y al soltarla se vuelve con una mezcla corta.
    /// </summary>
    public sealed class SistemaCamara : Sistema
    {
        public static SistemaCamara Yo { get; private set; }

        // ---------- enchufes (todos opcionales) ----------
        /// <summary>Mareo en grados (cabeceo, guiñada, alabeo), ya escalado por Opciones.Curadera. Sin esto se balancea sola.</summary>
        public static Func<Vector3> Vaiven;
        /// <summary>Grados que se le suman al campo de visión, y temblor 0..1.</summary>
        public static Func<float> CampoExtra, Temblor;
        /// <summary>Id de entidad → punto de la cabeza, para que a los altos se les vea la cabeza y a los chicos no les quede volando.</summary>
        public static Func<int, Vector3?> Cabeza;
        /// <summary>El lugar "candelaria", para la toma del menú cuando no hay partida.</summary>
        public static Func<Lugar> Disco;
        static readonly List<Func<bool>> ajenas = new List<Func<bool>>();
        public static void Ceder(Func<bool> cuando) { if (cuando != null) ajenas.Add(cuando); }

        /// <summary>Hacia dónde mira, en radianes como los rumbos (sin mareo): con esto se camina y se empuja.</summary>
        public float Guinada { get { return orbita.Guinada; } }
        /// <summary>Radianes, positivo hacia abajo.</summary>
        public float Cabeceo { get { return orbita.Cabeceo; } }
        /// <summary>Está siguiendo a un monito (y no en una toma lenta ni cedida).</summary>
        public bool Siguiendo { get; private set; }

        const float Lejos = 2400f, Cerca = 0.1f;
        readonly Orbita orbita = new Orbita(); int sigo; float t, talla, tMezcla, dMezcla = 1f; bool tuvo, hayUltimo; Vector3 deOjo; Quaternion deGiro; float deCampo; Mirado ultimo;

        protected override void Crear()
        {
            Yo = this; ajenas.Clear(); Camera c = J.Camara; if (c == null) return; c.nearClipPlane = Cerca; if (c.farClipPlane < Lejos) c.farClipPlane = Lejos; c.fieldOfView = J.Opciones.Fov;
        }
        public override void PartidaNueva(IPartida p) { orbita.Olvidar(); sigo = 0; talla = 0f; hayUltimo = false; }
        public override void PartidaCerrada() { orbita.Olvidar(); sigo = 0; hayUltimo = false; Siguiendo = false; }
        public override void FaseNueva(Fase f) { if (f == Fase.Run || f == Fase.Lobby) orbita.Olvidar(); t = 0f; }

        /// <summary>Grados a la derecha y hacia abajo. Lo llama SistemaEntrada.</summary>
        public void Girar(float derecha, float abajo) { orbita.Girar(derecha, abajo); }
        /// <summary>Corta y aparece detrás del monito.</summary>
        public void Reencuadrar() { orbita.Olvidar(); }

        static bool Cedida() { for (int i = 0; i < ajenas.Count; i++) if (ajenas[i]()) return true; return false; }

        public override void CuadroTarde(float dt)
        {
            Camera c = J.Camara; if (c == null) return; t += dt; if (Cedida()) { tuvo = false; Siguiendo = false; return; }
            if (!tuvo) { tuvo = true; deOjo = c.transform.position; deGiro = c.transform.rotation; deCampo = c.fieldOfView; tMezcla = 0f; dMezcla = 0.7f; }        // la tenía otro: se vuelve desde donde la dejó
            Vector3 ojo; Quaternion giro; float campo; bool antes = Siguiendo, corto; if (!Tomar(dt, out ojo, out giro, out campo, out corto)) return;
            if (Siguiendo != antes && dMezcla <= 0f) { deOjo = c.transform.position; deGiro = c.transform.rotation; deCampo = c.fieldOfView; tMezcla = 0f; dMezcla = 0.7f; }
            if (dMezcla > 0f)
            {
                if (corto && tMezcla > 0f || tMezcla == 0f && !SePuedeMezclar(deOjo, ojo)) dMezcla = 0f; else { tMezcla += dt; float k = Mathf.SmoothStep(0f, 1f, tMezcla / dMezcla); if (tMezcla >= dMezcla) dMezcla = 0f; ojo = Vector3.Lerp(deOjo, ojo, k); giro = Quaternion.Slerp(deGiro, giro, k); campo = Mathf.Lerp(deCampo, campo, k); }
            }
            c.transform.SetPositionAndRotation(ojo, giro); c.fieldOfView = campo;
        }
        /// <summary>De una toma a otra se pasa volando solo si es cerca y no hay nada entremedio.</summary>
        bool SePuedeMezclar(Vector3 a, Vector3 b) { IMundo w = J.Partida != null ? J.Partida.Mundo : null; float d = (a - b).magnitude; return d > 0.01f && d < 30f && (w == null || w.Ve(a.C(), b.C())); }

        bool Tomar(float dt, out Vector3 ojo, out Quaternion giro, out float campo, out bool corto)
        {
            IPartida p = J.Partida; EstadoRun run = p != null ? p.Run : null; EntidadVista mia = p != null ? p.Mia : null; Siguiendo = false; ojo = Vector3.zero; giro = Quaternion.identity; campo = 62f; corto = false;
            if (run != null && p.Mundo != null && (mia != null || hayUltimo) && run.Fase != Fase.Intro && !(run.Fase == Fase.Lobby && mia == null)) { Siguiendo = true; Seguir(p, run, mia, dt); corto = orbita.Corto; ojo = orbita.Ojo.U(); giro = Quaternion.Euler(orbita.Cabeceo * Mathf.Rad2Deg + orbita.MasCabeceo, orbita.Guinada * Mathf.Rad2Deg + orbita.MasGuinada, orbita.Alabeo); campo = orbita.Campo; return true; }
            V3 o, m; Lugar l = p != null && p.Mundo != null ? p.Mundo.BuscarLugar("candelaria") : Disco != null ? Disco() : null;
            if (run != null && run.Fase == Fase.Intro && mia != null) TomasLentas.Salida(mia.Pos, l != null ? l.RumboEntrada : mia.Rumbo, run.TFase > 0f ? run.TFase : t, out o, out m);
            else if (l == null) return false;
            else if (run != null && run.Fase == Fase.Lobby && HayPista(p.Mundo, l)) TomasLentas.Pista(l.Pos, p.Mundo.Suelo(l.Pos.X, l.Pos.Z, PisoDisco), t, out o, out m);
            else { TomasLentas.Frente(l, t, out o, out m); if (p != null && p.Mundo != null) { o.Y += p.Mundo.Suelo(o.X, o.Z, 0.5f); m.Y += p.Mundo.Suelo(m.X, m.Z, 0.5f); } }
            ojo = o.U(); giro = Quaternion.LookRotation(m.U() - ojo, Vector3.up); giro *= Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.31f) * 0.4f); campo = 60f; return true;
        }
        /// <summary>La disco se juega bajo tierra, en el mismo x/z (MundoConHub). Si nadie la puso, el suelo ahí es el de la calle.</summary>
        const float PisoDisco = -49.8f;
        static bool HayPista(IMundo w, Lugar l) { return w.Suelo(l.Pos.X, l.Pos.Z, PisoDisco) < Orbita.BajoTierra; }

        void Seguir(IPartida p, EstadoRun run, EntidadVista mia, float dt)
        {
            Mirado m = new Mirado { Calma = run.Fase == Fase.Final };
            if (mia != null)
            {
                bool fantasma = mia.Es(Marca.Fantasma); m.Pos = mia.Pos; m.Rumbo = mia.Rumbo; m.Rapidez = mia.Vel.XZ.Largo; m.Pose = mia.Pose; m.Fantasma = fantasma; m.Agachado = mia.Es(Marca.Agachado) || J.Entrada.Tiene(Apreton.Agachar);
                if (mia.Id != sigo) { sigo = mia.Id; talla = 0f; }
                if (!fantasma && Cabeza != null && mia.Pose == Estado.DePie && !m.Agachado) { Vector3? q = Cabeza(mia.Id); if (q.HasValue) { float a = q.Value.y - mia.Pos.Y; if (a > 1f && a < 3f) talla = talla <= 0f ? a : Mathf.Lerp(talla, a, 1f - Mathf.Exp(-1.2f * dt)); } }
                m.Talla = talla; ultimo = m; hayUltimo = true;
            }
            else { m = ultimo; m.Rapidez = 0f; m.Calma = run.Fase == Fase.Final; }        // no hay cuerpo por un momento (cambia a fantasma, llegó tarde): se queda donde estaba
            EstadoPropio y = p.Yo; bool sobrio = y == null || y.Muerto || y.Llego || m.Calma; Vector3 v = Vaiven != null ? Vaiven() : sobrio ? Vector3.zero : Orbita.Balanceo(y.Curadera, J.Opciones.Curadera, Time.time).U();
            orbita.Paso(dt, m, p.Mundo, Mathf.Clamp(J.Opciones.Fov, 40f, 95f) + (CampoExtra != null ? CampoExtra() : 0f), v.C(), Temblor != null ? Temblor() : 0f);
        }
    }
}
