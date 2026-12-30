using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Una parte de lo que se ve o se oye. Juego los crea y los llama en orden. Un sistema no decide reglas: lee J.Partida y manda mensajes.</summary>
    public abstract class Sistema
    {
        protected Juego J { get; private set; }
        internal void Conectar(Juego j) { J = j; Crear(); }
        /// <summary>Una vez al abrir el juego. No hay partida todavía.</summary>
        protected virtual void Crear() { }
        /// <summary>Hay partida (solo, anfitrión o invitado). El mundo ya está cargado.</summary>
        public virtual void PartidaNueva(IPartida p) { }
        /// <summary>Cambió la fase (Lobby, Intro, Run, Final).</summary>
        public virtual void FaseNueva(Fase f) { }
        /// <summary>Cada evento que llega de la sala, en orden, antes de Cuadro.</summary>
        public virtual void AlEvento(in Evento e) { }
        /// <summary>Una vez por cuadro. En el menú J.Partida es null.</summary>
        public virtual void Cuadro(float dt) { }
        /// <summary>Después de todos los Cuadro (cámara, etiquetas).</summary>
        public virtual void CuadroTarde(float dt) { }
        public virtual void PartidaCerrada() { }
    }

    public static class Ejes
    {
        public static Vector3 U(this V3 v) { return new Vector3(v.X, v.Y, v.Z); }
        public static Vector3 U(this V2 v, float y = 0f) { return new Vector3(v.X, y, v.Z); }
        public static V3 C(this Vector3 v) { return new V3(v.x, v.y, v.z); }
        public static Quaternion Giro(float rumbo) { return Quaternion.Euler(0f, rumbo * Mathf.Rad2Deg, 0f); }
        public static Color Hex(string h, Color def) { Color c; return !string.IsNullOrEmpty(h) && ColorUtility.TryParseHtmlString(h[0] == '#' ? h : "#" + h, out c) ? c : def; }
        public static Color Hex(string h) { return Hex(h, Color.magenta); }
    }
}
