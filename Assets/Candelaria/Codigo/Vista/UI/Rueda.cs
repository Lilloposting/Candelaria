using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Rueda de frases (C) y de bailes (B). La V es de SistemaPlan: marca lo que se mira. Se elige con el mouse o con los números; soltar la tecla sobre una también la manda.</summary>
    public sealed class Rueda : Pantalla
    {
        const int N = 8; readonly Boton[] botones = new Boton[N]; readonly Label[] txt = new Label[N]; Label titulo, pie; Lienzo fondo; bool bailes; int pagina, sobre = -1; float tAbre, tTecla; bool suelta; readonly List<string> frases = new List<string>();
        public override bool Ocupa { get { return true; } }
        protected override void Armar()
        {
            fondo = new Lienzo(Pintar, "rueda-f"); VisualElement r = Ui.Panel("rueda", fondo); titulo = Ui.Texto("", "rueda-t tt"); pie = Ui.Texto("", "rueda-p"); r.Add(Ui.Caja("rueda-m", titulo, pie));
            for (int i = 0; i < N; i++) { int k = i; txt[k] = Ui.Texto("", "rueda-b-t"); botones[k] = new Boton("", () => Elegir(k), "rueda-b"); botones[k].Add(Ui.Texto((k + 1).ToString(), "rueda-b-n tt")); botones[k].Add(txt[k]); float a = (k * 45f - 90f) * Mathf.Deg2Rad; botones[k].style.left = 330f + Mathf.Cos(a) * 262f - 95f; botones[k].style.top = 330f + Mathf.Sin(a) * 232f - 40f; botones[k].RegisterCallback<PointerEnterEvent>(e => { sobre = k; fondo.Repintar(); }); botones[k].RegisterCallback<PointerLeaveEvent>(e => { if (sobre == k) { sobre = -1; fondo.Repintar(); } }); r.Add(botones[k]); }
            Raiz.Add(Ui.Panel("velo centro", r));
        }
        public void Tecla(bool deBailes) { if (Abierta && bailes == deBailes) { if (!bailes && frases.Count > (pagina + 1) * N) { pagina++; Llenar(); return; } Cerrar(); return; } bailes = deBailes; pagina = 0; suelta = false; tTecla = 0f; if (Abierta) Llenar(); else Abrir(); }
        protected override void AlAbrir() { sobre = -1; tAbre = 0f; frases.Clear(); FichaJugable f = U.MiFicha; if (f != null) frases.AddRange(f.Frases); if (frases.Count == 0) frases.Add("..."); Llenar(); Ui.Sonar("abrir"); }
        protected override void AlCerrar() { U.SoltarFoco(); }
        void Llenar()
        {
            titulo.text = bailes ? "BAILAR" : "DECIR"; int total = bailes ? Textos.Bailes.Length : frases.Count, pags = Mathf.Max(1, (total + N - 1) / N); pie.text = pags > 1 ? (pagina + 1) + " de " + pags + " · " + Textos.Tecla("frases") + " pasa" : "";
            for (int i = 0; i < N; i++) { int k = pagina * N + i; bool hay = k < total; Ui.Ver(botones[i], hay); if (hay) txt[i].text = bailes ? Textos.Bailes[k] : frases[k]; } fondo.Repintar();
        }
        void Elegir(int i) { int k = pagina * N + i; if (k >= (bailes ? Textos.Bailes.Length : frases.Count)) return; U.Mandar(bailes ? "baile" : "frase", k); Cerrar(); }
        public override void Cuadro(float dt)
        {
            tAbre += dt; Ui.Escala(Raiz[0][0], Mathf.SmoothStep(0.86f, 1f, Mathf.Clamp01(tAbre * 7f))); int n = SistemaUI.Numero(); if (n > 0 && n <= N) { Elegir(n - 1); return; }
            tTecla += dt; bool ap = SistemaUI.Apretada(bailes ? Key.B : Key.C); if (!ap && !suelta) { suelta = true; if (tTecla > 0.25f && sobre >= 0) Elegir(sobre); }
        }
        void Pintar(Trazos t, float w, float h)
        {
            float c = w * 0.5f; t.Halo(c, c, c * 1.05f, c * 1.05f, new Tinta(10, 8, 14, 200)); t.Circulo(c, c, 104f, new Tinta(31, 28, 34, 245)); t.Anillo(c, c, 104f, 5f, new Tinta(253, 180, 58)); for (int i = 0; i < 8; i++) { float a = (i * 45f - 67.5f) * Mathf.Deg2Rad; t.Linea(c + Mathf.Cos(a) * 118f, c + Mathf.Sin(a) * 118f, c + Mathf.Cos(a) * 178f, c + Mathf.Sin(a) * 178f, 2.5f, new Tinta(253, 243, 214, 36)); }
            if (sobre >= 0) t.Arco(c, c, 113f, 11f, sobre * 45f - 90f - 21f, sobre * 45f - 90f + 21f, new Tinta(255, 95, 162)); if (!bailes) { FichaJugable f = U.MiFicha; Retrato.Dibujar(t, f, c, c + 24f, 44f, U.Tiempo, Retrato.Gesto.Hablando, false); } else Iconos.Dibujar(t, "nota", c, c + 26f, 62f, new Tinta(255, 95, 162));
        }
    }
}
