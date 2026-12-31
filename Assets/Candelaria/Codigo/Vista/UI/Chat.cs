using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Chat del grupo. Las últimas líneas se ven un rato y se apagan; Enter lo abre.</summary>
    public sealed class Chat : Pantalla
    {
        sealed class Linea { public VisualElement Raiz; public Label Quien, Txt; public float Edad = 99f; }
        const int Max = 8; readonly List<Linea> lineas = new List<Linea>(); VisualElement lista, caja; Campo campo; bool escribe; int cuadro;
        /// <summary>Una línea del chat. El celular la muestra también en el grupo.</summary>
        public struct Dicho { public int Slot; public string Quien, Txt; public Tinta C; }
        public readonly List<Dicho> Historia = new List<Dicho>(); public event System.Action<Dicho> AlDecir;
        public bool Escribiendo { get { return escribe; } }
        public override bool Ocupa { get { return escribe; } }

        protected override void Armar()
        {
            lista = Ui.Caja("chat-l"); for (int i = 0; i < Max; i++) { Linea l = new Linea { Quien = Ui.Texto("", "chat-q tt"), Txt = Ui.Texto("", "chat-t") }; l.Raiz = Ui.Caja("chat-f", l.Quien, l.Txt); Ui.Ver(l.Raiz, false); lista.Add(l.Raiz); lineas.Add(l); }
            campo = new Campo(120, "chat-c"); caja = Ui.Panel("chat-e", campo, Ui.Texto("Enter manda · Esc cierra", "chat-ay")); Ui.Ver(caja, false); Raiz.Add(Ui.Caja("chat", lista, caja));
        }
        public void Vaciar() { Historia.Clear(); foreach (Linea l in lineas) { l.Edad = 99f; Ui.Ver(l.Raiz, false); } }
        public void Escribir() { if (escribe) return; escribe = true; cuadro = Time.frameCount; campo.SetValueWithoutNotify(""); Ui.Ver(caja, true); U.Foco(campo); foreach (Linea l in lineas) if (l.Txt.text != "") Ui.Ver(l.Raiz, true); Ui.Sonar("abrir"); }
        public void Dejar() { if (!escribe) return; escribe = false; U.SoltarFoco(); Ui.Ver(caja, false); }
        protected override void AlCerrar() { Dejar(); }
        /// <summary>Manda lo escrito en un campo cualquiera y lo limpia.</summary>
        public void Mandar(Campo c) { string s = (c.value ?? "").Trim(); c.SetValueWithoutNotify(""); if (s != "") U.Mandar("chat", 0, 0f, s); }

        public override void Cuadro(float dt)
        {
            if (escribe && Time.frameCount > cuadro + 1 && SistemaUI.Entrar) { Mandar(campo); Dejar(); }
            for (int i = 0; i < lineas.Count; i++) { Linea l = lineas[i]; if (l.Edad > 50f && !escribe) continue; l.Edad += dt; float a = escribe ? 1f : Mathf.Clamp01((9f - l.Edad) * 1.4f); if (l.Txt.text == "") continue; Ui.Alfa(l.Raiz, a); if (a <= 0f && !escribe) { l.Edad = 99f; Ui.Ver(l.Raiz, false); } }
        }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Chat) return; JugadorRun j = U.Jugador(e.A); FichaJugable f = j != null && J.Fichas != null ? J.Fichas.Jugable(j.Ficha) : null; Dicho d = new Dicho { Slot = e.A, Quien = U.NombreSlot(e.A), Txt = e.Txt ?? "", C = f != null ? Legible(Tinta.Hex(f.ColorPelaje)) : new Tinta(253, 180, 58) };
            Historia.Add(d); if (Historia.Count > 80) Historia.RemoveAt(0); Linea l = lineas[0]; lineas.RemoveAt(0); lineas.Add(l); l.Raiz.BringToFront(); l.Quien.text = d.Quien; l.Quien.style.color = Ui.C(d.C); l.Txt.text = d.Txt; l.Edad = 0f; Ui.Ver(l.Raiz, true); Ui.Alfa(l.Raiz, 1f); if (AlDecir != null) AlDecir(d); Ui.Sonar("mensaje");
        }
        /// <summary>Aclara los colores muy oscuros para que el nombre se lea sobre fondo negro.</summary>
        public static Tinta Legible(Tinta c) { for (int i = 0; i < 6 && c.Luz < 0.52f; i++) c = c.Claro(0.18f); return c; }
    }

    /// <summary>Avisos cortos que aparecen arriba y se van solos. Siempre está abierta: también muestra Juego.Aviso.</summary>
    public sealed class Toasts : Pantalla
    {
        sealed class T1 { public VisualElement Raiz; public float Edad, Dura; }
        readonly List<T1> vivos = new List<T1>(); VisualElement caja, lista; string ultimo = ""; float tUltimo = -9f;
        /// <summary>Lo de otros sistemas que va en la misma columna: antes y después de los avisos (SistemaUI.Sitio).</summary>
        internal VisualElement Antes, Despues;
        protected override void Armar() { caja = Ui.Caja("toasts", Antes = Ui.Caja("toasts-l"), lista = Ui.Caja("toasts-l"), Despues = Ui.Caja("toasts-m")); Raiz.Add(caja); }
        /// <summary>Hasta dónde bajan ahora los avisos del medio.</summary>
        internal float Fondo { get { return caja.layout.y + lista.layout.y + lista.layout.height; } }
        /// <param name="tono">0 info, 1 bueno, 2 malo.</param>
        public void Poner(string s, int tono)
        {
            if (string.IsNullOrEmpty(s) || s == ultimo && U.Tiempo - tUltimo < 1.2f) return; ultimo = s; tUltimo = U.Tiempo; while (vivos.Count >= 4) { vivos[0].Raiz.RemoveFromHierarchy(); vivos.RemoveAt(0); }
            VisualElement v = Ui.Caja("toast " + (tono == 1 ? "toast-bien" : tono == 2 ? "toast-mal" : "toast-info"), Ui.Icono(tono == 1 ? "listo" : tono == 2 ? "peligro" : "chat", 20f, "", tono == 1 ? new Tinta(126, 208, 127) : tono == 2 ? new Tinta(255, 138, 112) : new Tinta(253, 180, 58)), Ui.Texto(s, "toast-t")); lista.Add(v); vivos.Add(new T1 { Raiz = v, Dura = 2.6f + s.Length * 0.035f }); Ui.Sonar(tono == 1 ? "acierto" : tono == 2 ? "fallo" : "mensaje");
        }
        public override void AlEvento(in Evento e) { if (e.Tipo == TipoEvento.Toast) Poner(e.Txt, (int)e.N); }
        public override void Cuadro(float dt)
        {
            Ui.Clase(caja, "toasts-baja", U.Hud.Guiando); for (int i = vivos.Count - 1; i >= 0; i--) { T1 t = vivos[i]; t.Edad += dt; float q = t.Dura - t.Edad; if (q <= 0f) { t.Raiz.RemoveFromHierarchy(); vivos.RemoveAt(i); continue; } Ui.Alfa(t.Raiz, Mathf.Clamp01(Mathf.Min(t.Edad * 7f, q * 4f))); Ui.Mover(t.Raiz, 0f, -14f * Mathf.Clamp01(1f - t.Edad * 7f)); }
            if (U.P != null && J.Aviso != "") { Poner(J.Aviso, 0); J.Aviso = ""; }
        }
    }
}
