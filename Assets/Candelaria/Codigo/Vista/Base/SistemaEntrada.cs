using System;
using Cande.Puro;
using Apreton = Cande.Boton;        // la interfaz tiene otra clase Boton en este mismo espacio
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Cande.Vista
{
    /// <summary>
    /// Teclado, mouse y mando → J.Entrada. Va al FINAL de Arranque.Sistemas(): así ya sabe si alguna pantalla puso J.Ocupado en este mismo cuadro.
    /// Aquí solo está lo que mueve al monito. Las teclas que abren pantallas las atiende su dueño: T/Enter, Tab, M, B, H, P y Esc son de SistemaUI; V, Y y N, de SistemaPlan.
    /// El mando no tiene dueño en esas pantallas, así que sus botones salen por Pedir.
    /// </summary>
    public sealed class SistemaEntrada : Sistema
    {
        public static SistemaEntrada Yo { get; private set; }
        /// <summary>Botón del mando que abre algo: "pausa", "celular" o "marcar". Los dos primeros también llegan con una pantalla abierta, para cerrarla.</summary>
        public static Action<string> Pedir;
        /// <summary>Piloto automático para revisar el juego sin nadie al teclado (Recorrido, videos): lo que devuelva reemplaza a las teclas y la cámara se va acomodando atrás. null = juega la persona.</summary>
        public static Func<Entrada> Piloto;

        // ---------- teclas: se cambian aquí (y en Textos.Teclas, que es lo que se lee en pantalla) ----------
        public static readonly Key[] Adelante = { Key.W, Key.UpArrow }, Atras = { Key.S, Key.DownArrow }, Izquierda = { Key.A, Key.LeftArrow }, Derecha = { Key.D, Key.RightArrow };
        public static readonly Key[] Correr = { Key.LeftShift, Key.RightShift }, Saltar = { Key.Space }, Agachar = { Key.C, Key.LeftCtrl }, Usar = { Key.E }, Poder = { Key.Q }, Linterna = { Key.F }, Botar = { Key.G }, Lanzar = { Key.R };

        /// <summary>Grados que gira la cámara por cada punto del mouse con sensibilidad 1, y grados por segundo con la palanca a fondo.</summary>
        const float GradosPorPunto = 0.095f, GiroMando = 185f, CabeceoMando = 120f;

        /// <summary>El jugador está manejando a su monito (no hay pantalla, chat, pausa ni minijuego).</summary>
        public bool Jugando { get; private set; }
        /// <summary>Lo último que se movió fue el mando.</summary>
        public bool ConMando { get; private set; }
        public int Casilla { get; private set; }

        Trabas trabas; int ignorar; float tRueda, tSacando; ushort seq; readonly string[] tenia = new string[Reglas.Casillas], tiene = new string[Reglas.Casillas];

        protected override void Crear() { Yo = this; Piloto = null; Casilla = Reglas.ManoDer; Soltar(); }
        public override void PartidaNueva(IPartida p) { Casilla = Reglas.ManoDer; tSacando = 0f; Array.Clear(tenia, 0, tenia.Length); J.Entrada = new Entrada { Casilla = (byte)Casilla }; }
        public override void PartidaCerrada() { J.Entrada = new Entrada(); Soltar(); }

        bool Maneja()
        {
            IPartida p = J.Partida; if (p == null || p.Run == null || J.Ocupado || J.EnPausa || !Application.isFocused) return false;
            return p.Run.Fase == Fase.Run || p.Run.Fase == Fase.Intro || p.Run.Fase == Fase.Lobby && p.Yo != null && p.Yo.MonitoId != 0;       // en el lobby sin cuerpo se está eligiendo con el mouse
        }

        public override void Cuadro(float dt)
        {
            if (Piloto != null && J.Partida != null) { Pilotear(dt); return; }
            Gamepad g = Gamepad.current; if (g != null) Pantallas(g); bool antes = Jugando; Jugando = Maneja(); if (Jugando) Tomar(!antes); else Soltar();
            SeguirCosas(dt); Apreton b = Apreton.Nada; float x = 0f, y = 0f;
            if (Jugando)
            {
                Keyboard k = Keyboard.current; if (k != null) { Teclado(k, ref b, ref x, ref y); }
                Mouse m = Mouse.current; if (m != null) Raton(m, dt, ref b); if (g != null) Mando(g, dt, ref b, ref x, ref y);
            }
            float rumbo = SistemaCamara.Yo != null ? SistemaCamara.Yo.Guinada : 0f; b = trabas.Filtrar(b, Jugando);
            if ((b & Apreton.Item) != 0 && Casilla < Reglas.Bolsillos) tSacando = 1f;
            J.Entrada = new Entrada { Seq = ++seq, Mover = Controles.Mover(x, y, rumbo), Rumbo = rumbo, Botones = b, Casilla = (byte)Casilla };
        }

        void Pilotear(float dt)
        {
            Entrada e = Piloto(); e.Seq = ++seq; Casilla = Mathf.Clamp(e.Casilla, 0, Reglas.Casillas - 1); SistemaCamara c = SistemaCamara.Yo; if (c != null) c.Girar(Mate.DifAngulo(c.Guinada, e.Rumbo) * Mathf.Rad2Deg * (1f - Mathf.Exp(-2.2f * dt)), 0f); J.Entrada = e;
        }

        // ---------- el mouse, preso o suelto ----------
        void Tomar(bool recien) { if (recien) ignorar = 2; if (Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked; if (Cursor.visible) Cursor.visible = false; }      // al tomarlo Unity manda un salto falso: se botan dos cuadros
        static void Soltar() { if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None; if (!Cursor.visible) Cursor.visible = true; }

        // ---------- aparatos ----------
        static bool Esta(Keyboard k, Key[] t) { for (int i = 0; i < t.Length; i++) { KeyControl c = k[t[i]]; if (c.isPressed || c.wasPressedThisFrame) return true; } return false; }
        static void Poner(ref Apreton b, Apreton cual, bool si) { if (si) b |= cual; }
        static bool Esta(ButtonControl c) { return c.isPressed || c.wasPressedThisFrame; }       // un toque más corto que un cuadro también cuenta

        void Teclado(Keyboard k, ref Apreton b, ref float x, ref float y)
        {
            y += (Esta(k, Adelante) ? 1f : 0f) - (Esta(k, Atras) ? 1f : 0f); x += (Esta(k, Derecha) ? 1f : 0f) - (Esta(k, Izquierda) ? 1f : 0f); if (x != 0f || y != 0f) ConMando = false;
            Poner(ref b, Apreton.Correr, Esta(k, Correr)); Poner(ref b, Apreton.Saltar, Esta(k, Saltar)); Poner(ref b, Apreton.Agachar, Esta(k, Agachar)); Poner(ref b, Apreton.Usar, Esta(k, Usar));
            Poner(ref b, Apreton.Poder, Esta(k, Poder)); Poner(ref b, Apreton.Linterna, Esta(k, Linterna)); Poner(ref b, Apreton.Botar, Esta(k, Botar)); Poner(ref b, Apreton.Lanzar, Esta(k, Lanzar));
            for (int i = 0; i < Reglas.Casillas; i++) if (k[Key.Digit1 + i].wasPressedThisFrame) Casilla = i;
        }
        void Raton(Mouse m, float dt, ref Apreton b)
        {
            Poner(ref b, Apreton.Golpe, Esta(m.leftButton)); Poner(ref b, Apreton.Item, Esta(m.rightButton)); Vector2 d = m.delta.ReadValue(); if (ignorar > 0) { ignorar--; d = Vector2.zero; }
            if (d.sqrMagnitude > 0f) { ConMando = false; Mirar(d.x * GradosPorPunto, -d.y * GradosPorPunto); }
            float r = m.scroll.ReadValue().y; tRueda -= dt; if (tRueda <= 0f && Mathf.Abs(r) > 0.01f) { tRueda = 0.07f; Casilla = Controles.Pasar(Casilla, r > 0f ? -1 : 1); }
        }
        void Mirar(float derecha, float abajo) { SistemaCamara c = SistemaCamara.Yo; if (c == null) return; float s = Mathf.Clamp(J.Opciones.Sensibilidad, 0.05f, 6f); c.Girar(derecha * s, abajo * (J.Opciones.InvertirY ? -s : s)); }

        /// <summary>A saltar, B agacharse, X usar, Y poder, RT empujar, LT usar lo de la mano, RB lanzar, LB o palanca izquierda apretada correr, palanca derecha apretada linterna; cruz: casillas, botar y marcar.</summary>
        void Mando(Gamepad g, float dt, ref Apreton b, ref float x, ref float y)
        {
            Vector2 i = g.leftStick.ReadValue(), d = g.rightStick.ReadValue(); V2 a = Controles.Palanca(i.x, i.y, 0.18f, 1f), c = Controles.Palanca(d.x, d.y, 0.14f, 1.8f); if (a.Largo2 > 0f || c.Largo2 > 0f) ConMando = true;
            x += a.X; y += a.Z; if (c.Largo2 > 0f) Mirar(c.X * GiroMando * dt, -c.Z * CabeceoMando * dt);
            Poner(ref b, Apreton.Saltar, Esta(g.buttonSouth)); Poner(ref b, Apreton.Agachar, Esta(g.buttonEast)); Poner(ref b, Apreton.Usar, Esta(g.buttonWest)); Poner(ref b, Apreton.Poder, Esta(g.buttonNorth)); Poner(ref b, Apreton.Golpe, Esta(g.rightTrigger)); Poner(ref b, Apreton.Item, Esta(g.leftTrigger));
            Poner(ref b, Apreton.Lanzar, Esta(g.rightShoulder)); Poner(ref b, Apreton.Correr, Esta(g.leftShoulder) || Esta(g.leftStickButton)); Poner(ref b, Apreton.Linterna, Esta(g.rightStickButton)); Poner(ref b, Apreton.Botar, Esta(g.dpad.down));
            if (g.dpad.left.wasPressedThisFrame) Casilla = Controles.Pasar(Casilla, -1); if (g.dpad.right.wasPressedThisFrame) Casilla = Controles.Pasar(Casilla, 1); if (g.dpad.up.wasPressedThisFrame && Pedir != null) Pedir("marcar");
        }
        void Pantallas(Gamepad g)
        {
            if (Pedir == null || J.Partida == null) return; if (g.startButton.wasPressedThisFrame) Pedir("pausa"); if (g.selectButton.wasPressedThisFrame) Pedir("celular");
        }

        /// <summary>Lo que se saca del bolsillo queda en una mano: la casilla elegida se va con ello.</summary>
        void SeguirCosas(float dt)
        {
            EstadoPropio y = J.Partida != null ? J.Partida.Yo : null; if (y == null) return; if (tSacando > 0f) tSacando -= dt; bool cambio = false;
            for (int i = 0; i < tiene.Length; i++) { tiene[i] = y.Cantidad[i] > 0 ? y.Items[i] ?? "" : ""; if (tiene[i] != (tenia[i] ?? "")) cambio = true; }
            if (!cambio) return; int c = Controles.Seguir(Casilla, tenia, tiene, tSacando > 0f); if (c != Casilla) { Casilla = c; tSacando = 0f; } Array.Copy(tiene, tenia, tiene.Length);
        }
    }
}
