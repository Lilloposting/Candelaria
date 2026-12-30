using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Comprar. Evento Tienda: Txt = id del lugar o del vendedor, A = interactuable. También acepta "id|Título|item:precio,item:precio" y entonces manda esa lista.
    /// Cada compra es el mensaje tienda(Txt item, A interactuable); robar es lo mismo con Txt = "robar:item". La sala decide.
    /// </summary>
    public sealed class Tienda : Pantalla
    {
        sealed class Fila { public FichaItem F; public Boton B; public Label Precio; }
        Label titulo, vaca, pie; VisualElement grilla, caja; Lienzo icono; string claveIcono = "compra"; FichaJugable vendedor; bool roba; Boton robar; readonly List<Fila> filas = new List<Fila>(); readonly List<FichaItem> carta = new List<FichaItem>(); int inter, plata = -1; float rebaja = 1f; bool conSueno; V3 donde; float tAbre, salto; readonly VisualElement[] cas = new VisualElement[Reglas.Casillas]; readonly string[] ic = new string[Reglas.Casillas], idc = new string[Reglas.Casillas];
        public override bool Ocupa { get { return true; } }
        protected override void Armar()
        {
            icono = new Lienzo((t, w, h) => { if (vendedor != null) Retrato.Dibujar(t, vendedor, w * 0.5f, h * 0.54f, h * 0.42f, 0f, Retrato.Gesto.Normal, false); else Iconos.Dibujar(t, claveIcono, w * 0.5f, h * 0.5f, 46f, new Tinta(253, 180, 58)); }, "ti-ic"); titulo = Ui.Texto("", "ti-t tt"); vaca = Ui.Texto("", "ti-v tt"); grilla = Ui.Caja("ti-g"); pie = Ui.Texto("Con los números compras al tiro · " + Textos.Tecla("pausa") + " para salir", "ti-p"); VisualElement mis = Ui.Caja("fila ti-m"); robar = new Boton("", () => Robar(!roba), "b-m ti-ro");
            for (int i = 0; i < cas.Length; i++) { int k = i; ic[k] = ""; cas[k] = Ui.Caja("cas cas-c2", new Lienzo((t, w, h) => { if (ic[k] != "") Iconos.Dibujar(t, ic[k], w * 0.5f, h * 0.5f, 38f); }, "todo")); mis.Add(cas[k]); }
            Boton x = new Boton("", Cerrar, "cierra"); x.Add(Ui.Icono("equis", 20f)); caja = Ui.Panel("panel tienda", Ui.Caja("fila ti-c", icono, titulo, Ui.Caja("ti-va", Ui.Icono("lucas", 34f), vaca), x), grilla, Ui.Caja("fila ti-b", Ui.Texto("Llevas", "ti-ll"), mis, robar), pie); Raiz.Add(Ui.Panel("velo centro", caja));
        }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Tienda) return; string[] p = Textos.Partes(e.Txt, 3); string id = p[0]; inter = e.A; donde = e.Pos; IMundo m = U.P != null ? U.P.Mundo : null; Lugar l = m != null ? m.BuscarLugar(id) : null; carta.Clear();
            if (p[2] != "") foreach (string s in p[2].Split(',')) { string q = s.Trim(); if (q == "") continue; int k = q.LastIndexOf(':'), n; FichaItem f = U.Item(k > 0 ? q.Substring(0, k) : q); if (k > 0 && int.TryParse(q.Substring(k + 1), out n)) f.Precio = n; f.Id = k > 0 ? q.Substring(0, k) : q; carta.Add(f); }
            if (carta.Count == 0 && U.CartaDe != null) { List<FichaItem> c = U.CartaDe(id); if (c != null) foreach (FichaItem f in c) carta.Add(SistemaUI.Completar(f)); } if (carta.Count == 0) Textos.Carta(id, l, carta);
            FichaNpc npc = J.Fichas != null ? J.Fichas.Npc(id) : null; vendedor = l == null ? U.CaraNpc(npc) : null; Robar(false); titulo.text = p[1] != "" ? p[1] : l != null ? l.Nombre : npc != null ? npc.Nombre : Textos.Primera(id.Replace('_', ' ')); claveIcono = l != null ? Iconos.DeLugar(l) : "compra"; if (claveIcono == "pin") claveIcono = "compra"; icono.Repintar(); Llenar(); if (Abierta) AlAbrir(); else Abrir();
        }
        void Llenar()
        {
            grilla.Clear(); filas.Clear(); for (int i = 0; i < carta.Count && i < 12; i++) { int k = i; Fila f = new Fila { F = carta[i] }; f.Precio = Ui.Texto(f.F.Precio <= 0 ? "Gratis" : f.F.Precio.ToString(), "ti-pr tt"); f.B = new Boton("", () => Comprar(k), "ti-f"); f.B.Add(Ui.Caja("ti-i", Ui.Icono(f.F.Icono, 44f))); f.B.Add(Ui.Caja("crece ti-n", Ui.Texto(f.F.Nombre, "ti-n1 tt"), Ui.Texto(f.F.Descripcion, "ti-n2"))); f.B.Add(Ui.Caja("ti-pc", f.F.Precio > 0 ? Ui.Icono("lucas", 24f) : null, f.Precio)); if (i < 9) f.B.Add(Ui.Texto((i + 1).ToString(), "ti-num tt")); grilla.Add(f.B); filas.Add(f); } U.Titulos(grilla); plata = -1; rebaja = 1f; conSueno = false; Pie();
        }
        void Robar(bool si) { roba = si; robar.text = si ? "Mejor pago (R)" : "Echarse algo a la mano (R)"; Ui.Clase(robar, "b-rojo", si); Ui.Clase(caja, "ti-roba", si); Pie(); plata = -1; }
        void Pie() { pie.text = roba ? "Si te pillan, amaneces en cana" : (conSueno ? "Andas muerto de sueño: lo celeste te despierta · " : rebaja < 1f ? "Le caíste bien: 15% menos · " : "") + "Con los números compras al tiro · " + Textos.Tecla("pausa") + " para salir"; }
        protected override void AlAbrir() { tAbre = 0f; plata = -1; Ui.Sonar("abrir"); }
        protected override void AlCerrar() { U.SoltarFoco(); Ui.Sonar("cerrar"); }
        void Comprar(int i) { if (i < 0 || i >= filas.Count) return; U.Mandar("tienda", inter, 0f, roba ? "robar:" + filas[i].F.Id : filas[i].F.Id); salto = 1f; }
        public override void Cuadro(float dt)
        {
            tAbre += dt; Ui.Escala(caja, Mathf.SmoothStep(0.92f, 1f, Mathf.Clamp01(tAbre * 7f))); EstadoRun r = U.Run; EstadoPropio y = U.Mio; if (r == null || y == null) return; EntidadVista m = U.P.Mia;
            if (tAbre > 0.4f && (y.Mov.Estado == Estado.Caido || y.Mov.Estado == Estado.Muerto || y.Mov.Estado == Estado.Flop || m != null && donde.Largo > 0.1f && V3.Dist(m.Pos, donde) > 6.5f)) { Cerrar(); return; }
            // al entonado le cobran menos, y al que se está durmiendo se le marca lo que lo despierta
            float re = Copete.Descuento(y.Curadera); if (re != rebaja) { rebaja = re; plata = -1; foreach (Fila f in filas) if (f.F.Precio > 0) f.Precio.text = Textos.Precio(f.F.Precio, y.Curadera).ToString(); Pie(); } bool so = y.Sueno > 60f; if (so != conSueno) { conSueno = so; foreach (Fila f in filas) Ui.Clase(f.B, "ti-sue", so && Textos.QuitaSueno(f.F.Id) >= 15); Pie(); }
            if (y.Plata != plata) { plata = y.Plata; vaca.text = U.Tengo(Cosas.Billetera) || plata > 0 ? Textos.Lucas(plata) : "Sin billetera"; foreach (Fila f in filas) Ui.Clase(f.B, "ti-no", !roba && Textos.Precio(f.F.Precio, y.Curadera) > plata); } salto = Mathf.Max(0f, salto - dt * 4f); Ui.Escala(vaca, 1f + salto * 0.12f);
            for (int i = 0; i < cas.Length; i++) { string it = y.Cantidad[i] > 0 ? y.Items[i] ?? "" : ""; if (idc[i] != it) { idc[i] = it; ic[i] = it == "" ? "" : U.Item(it).Icono; cas[i][0].MarkDirtyRepaint(); } }
            int n = SistemaUI.Numero(); if (n > 0) Comprar(n - 1); else if (tAbre > 0.3f && SistemaUI.Bajo(Key.E)) Cerrar(); else if (SistemaUI.Bajo(Key.R)) Robar(!roba);
        }
    }
}
