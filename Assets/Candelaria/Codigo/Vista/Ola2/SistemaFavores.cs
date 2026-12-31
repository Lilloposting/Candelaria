using System;
using System.Collections.Generic;
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Lo que piden los personajes del camino: globo con el dibujo de lo que quieren (Efecto "antojo:clave", A = npc, N = segundos que vale, 0 = ya no, B = avance 0..100) y los premios que saltan al cumplir (Efecto "favor:npc|premios", A = monito).
    /// La sala repite el antojo mientras haya alguien cerca, así que el que llega tarde también lo ve. Va después de SistemaMonitos y SistemaUI.
    /// </summary>
    public sealed class SistemaFavores : Sistema
    {
        public static SistemaFavores Yo { get; private set; }
        VisualElement capa, tarjeta, premios; Label txtQuien; Flotantes globos; float tiempo, tTarjeta; readonly Dictionary<int, Dibujo> aros = new Dictionary<int, Dibujo>(); readonly Dictionary<int, float> avance = new Dictionary<int, float>(); readonly List<VisualElement> saltan = new List<VisualElement>();
        protected override void Crear() { Yo = this; }
        public override void PartidaNueva(IPartida p) { Vaciar(); }
        public override void PartidaCerrada() { Vaciar(); if (capa != null) capa.RemoveFromHierarchy(); }
        public override void FaseNueva(Fase f) { if (f != Fase.Run) Vaciar(); }
        void Vaciar() { if (globos != null) globos.Vaciar(); aros.Clear(); avance.Clear(); saltan.Clear(); tTarjeta = 0f; if (tarjeta != null) Kit.Ver(tarjeta, false); }
        void Armar()
        {
            capa = Kit.Capa("Favores"); globos = new Flotantes(capa); txtQuien = Kit.Texto("", "o2-fa-q tt"); premios = Kit.Caja("o2-fila o2-fa-ps"); tarjeta = Kit.Caja("o2-fa-t", Kit.Texto("Favor cumplido", "o2-fa-h"), txtQuien, premios); Kit.EnSitio("medio", capa, "o2-fa-caja", tarjeta); Kit.Ver(tarjeta, false); Kit.Titulos(capa);
        }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Efecto || e.Txt == null || J.Partida == null) return; if (e.Txt.StartsWith("antojo:", StringComparison.Ordinal)) Antojo(e, e.Txt.Substring(7)); else if (e.Txt.StartsWith("favor:", StringComparison.Ordinal)) Premio(e);
        }
        void Antojo(in Evento e, string clave)
        {
            if (capa == null) Armar(); Flotante f = globos.Buscar(e.A, "antojo"); if (e.N <= 0f) { if (f != null) f.Queda = 0f; return; } avance[e.A] = e.B / 100f; if (f != null) { f.Queda = e.N; Dibujo d; if (aros.TryGetValue(e.A, out d)) d.Repintar(); return; }
            int id = e.A; f = globos.Nuevo(id, "antojo", "o2-fa-g", e.N); f.Late = true; f.Sobre = 0.62f; Dibujo aro = new Dibujo((p, w, h) =>
            {
                float c = w * 0.5f, k; avance.TryGetValue(id, out k); p.Convexo(new Tono(0xfdf6e2), c - 11f, h - 18f, c + 11f, h - 18f, c, h - 1f); p.Circulo(c, c, c - 5f, new Tono(0xfdf6e2)); p.Arco(c, c, c - 5f, 5f, 0f, 360f, Tono.Ambar); if (k > 0f) p.Arco(c, c, c - 5f, 7f, -90f, -90f + 360f * k, Tono.Verde);
            }, "o2-todo"); aros[id] = aro; f.Caja.Add(aro); f.Caja.Add(Kit.Item(clave, 46f, Tono.Cafe)); f.Caja.Add(Kit.Texto(TextosFavores.Clave(clave), "o2-fa-n")); Kit.Suena("tic");
        }
        void Premio(in Evento e)
        {
            if (capa == null) Armar(); string[] x = Kit.Partes(e.Txt.Substring(6), 2); EntidadVista mia = J.Partida.Mia; bool yo = mia != null && mia.Id == e.A; if (!yo)
            {
                Flotante f = globos.Nuevo(e.A, "premio" + tiempo, "o2-fila o2-fa-o", 2.6f); f.Sobre = 1.05f; foreach (string d in x[1].Split('+')) f.Caja.Add(Pieza(d, 34f)); Kit.Titulos(f.Caja); return;
            }
            FichaNpc n = J.Fichas != null ? J.Fichas.Npc(x[0]) : null; txtQuien.text = n != null ? n.Nombre : ""; premios.Clear(); saltan.Clear(); foreach (string d in x[1].Split('+')) { VisualElement v = Kit.Caja("o2-fa-p", Pieza(d, 58f), Kit.Texto(TextosFavores.Premios(d), "o2-fa-pt")); premios.Add(v); saltan.Add(v); } tTarjeta = 3.6f; Kit.Ver(tarjeta, true); Kit.Suena("gano");
        }
        /// <summary>"item:cafe*2", "lucas:3", "poder"… → su dibujo.</summary>
        static VisualElement Pieza(string d, float tam) { int i = d.IndexOf(':'); string q = i < 0 ? d : d.Substring(0, i); if (q == "item") { q = d.Substring(i + 1); int k = q.IndexOf('*'); if (k > 0) q = q.Substring(0, k); } return Kit.Item(q, tam); }
        public override void Cuadro(float dt)
        {
            tiempo += dt; if (capa == null || J.Partida == null) return; Kit.Colgar(capa); if (tTarjeta <= 0f) return; tTarjeta -= dt; if (tTarjeta <= 0f) { Kit.Ver(tarjeta, false); return; }
            float t = 3.6f - tTarjeta; Kit.Alfa(tarjeta, Mathf.Min(t * 6f, tTarjeta * 3f)); Kit.Mover(tarjeta, 0f, (1f - Kit.Rebote(t * 3.2f)) * 60f); for (int i = 0; i < saltan.Count; i++) { float k = Mathf.Clamp01((t - 0.18f - i * 0.13f) * 3.4f); Kit.Escala(saltan[i], Kit.Rebote(k)); Kit.Mover(saltan[i], 0f, -34f * Mathf.Sin(k * Mathf.PI)); }
        }
        public override void CuadroTarde(float dt) { if (globos != null && J.Partida != null && J.Camara != null && J.Partida.Run != null && J.Partida.Run.Fase == Fase.Run) globos.Cuadro(J.Partida, J.Camara, dt, tiempo); }
    }
}
