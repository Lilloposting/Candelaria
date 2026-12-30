using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Los 9 segundos de la salida: quiénes murieron en el proceso, dónde queda tu casa y qué trae la noche.</summary>
    public sealed class Intro : Pantalla
    {
        VisualElement actoA, actoB, actoC, lista, mods; Label destino, calle, consejo, cortaT, lejos, queda; Lienzo dueno, barras; readonly List<VisualElement> caidos = new List<VisualElement>(); FichaJugable d; float t; int acto = -1; bool armada;
        protected override void Armar()
        {
            barras = new Lienzo((q, w, h) => { float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t * 2f)) * h * 0.1f; Tinta n = new Tinta(6, 5, 10); q.Rect(0f, 0f, w, k, n); q.Rect(0f, h - k, w, k, n); q.Degradado(0f, 0f, w, h * 0.5f, new Tinta(6, 5, 10, 200), new Tinta(6, 5, 10, 165)); q.Degradado(0f, h * 0.5f, w, h * 0.5f, new Tinta(6, 5, 10, 165), new Tinta(6, 5, 10, 214)); }, "todo"); Raiz.Add(barras);
            lista = Ui.Caja("in-l"); cortaT = Ui.Texto("", "in-t tt"); actoA = Ui.Caja("capa centro", cortaT, lista); dueno = Ui.Cara(() => d, 190f, () => Retrato.Gesto.Feliz, () => U.Tiempo); destino = Ui.Texto("", "in-d tt"); calle = Ui.Texto("", "in-c"); lejos = Ui.Texto("", "in-co"); actoB = Ui.Caja("capa centro", queda = Ui.Texto("", "in-h"), Ui.Caja("fila in-b", Ui.Caja("in-r", dueno), Ui.Caja("in-ds", destino, calle)), lejos);
            mods = Ui.Caja("fila in-m"); consejo = Ui.Texto("", "in-co"); actoC = Ui.Caja("capa centro", Ui.Texto("ESTA NOCHE", "in-t tt"), mods, consejo); Raiz.Add(actoA); Raiz.Add(actoB); Raiz.Add(actoC);
        }
        protected override void AlAbrir() { t = 0f; acto = -1; armada = false; Ui.Ver(actoA, false); Ui.Ver(actoB, false); Ui.Ver(actoC, false); }
        void Llenar()
        {
            EstadoRun r = U.Run; armada = true; lista.Clear(); caidos.Clear(); cortaT.text = r.Caidos.Count == 0 ? "Hoy no murió nadie en el proceso" : r.Caidos.Count == 1 ? "Murió en el proceso" : "Murieron en el proceso";
            foreach (string s in r.Caidos) { string[] p = Textos.Partes(s, 2); FichaJugable f = J.Fichas.Jugable(p[0]); VisualElement v = Ui.Caja("in-ca", Ui.Cara(() => f, 88f, () => Retrato.Gesto.Muerto, null, "", false), Ui.Caja("crece", Ui.Texto(f != null ? f.Nombre : p[0], "in-n tt"), Ui.Texto(p[1], "in-x"))); U.Titulos(v); Ui.Alfa(v, 0f); lista.Add(v); caidos.Add(v); }
            CasaAmigo c = U.Destino; d = U.MiFicha; bool mia = c == null || U.EsMiCasa(c); string dir = c != null ? U.Direccion(c) : d != null ? Textos.Calle(d.CasaCalle) : "";
            queda.text = !mia ? "Hoy duermes donde" : dir != "" ? "Tu casa queda en" : "Esta noche"; destino.text = !mia ? U.NombreDueno(c) : dir != "" ? dir : "Donde te reciban"; Ui.Clase(destino, "in-dl", destino.text.Length > 14); calle.text = !mia ? (dir != "" ? dir + ". " : "") + (d != null ? d.Nombre + " no tiene casa fija" : "") : d != null ? d.Nombre + " · " + d.Titulo : "";
            lejos.text = c != null && (c.Lejos || c.Afuera) ? "Queda lejos: ahí solo se llega en Uber. O duerme donde un amigo" : "Haz un par de paradas antes de acostarte. También sirve donde un amigo"; mods.Clear(); foreach (Textos.Mod m in Textos.Mods) if ((r.Mods & m.M) != 0) { VisualElement v = Ui.Caja("in-mo", Ui.Icono(m.Icono, 58f, "", new Tinta(253, 180, 58)), Ui.Texto(m.Nombre, "in-n tt"), Ui.Texto(m.Detalle, "in-x in-xc")); U.Titulos(v); mods.Add(v); }
            if (mods.childCount == 0) { VisualElement v = Ui.Caja("in-mo", Ui.Icono("luna", 58f, "", new Tinta(253, 180, 58)), Ui.Texto("Noche tranquila", "in-n tt"), Ui.Texto("Eso dicen siempre", "in-x in-xc")); U.Titulos(v); mods.Add(v); } consejo.text = Textos.Consejos[Mathf.Abs(r.Semilla) % Textos.Consejos.Length];
        }
        public override void Cuadro(float dt)
        {
            EstadoRun r = U.Run; if (r == null) return; t += dt; if (Mathf.Abs(r.TFase - t) > 1.2f && r.TFase > 0f && r.TFase < 30f) t = r.TFase; if (!armada) { if (r.Caidos.Count == 0 && t < 0.8f) return; Llenar(); } if (t < 0.7f) barras.Repintar();
            int a = t < 4f ? 0 : t < 6.7f ? 1 : 2; if (a != acto) { acto = a; Ui.Ver(actoA, a == 0); Ui.Ver(actoB, a == 1); Ui.Ver(actoC, a == 2); if (a == 1) Ui.Sonar("destino"); }
            if (a == 0) for (int i = 0; i < caidos.Count; i++) { float k = Mathf.Clamp01((t - 0.55f - i * 0.38f) * 5f); Ui.Alfa(caidos[i], k); Ui.Mover(caidos[i], (1f - k) * -40f, 0f); }
            else if (a == 1) { float k = Mathf.Clamp01((t - 4f) * 4f); Ui.Escala(actoB, 1.25f - 0.25f * Mathf.SmoothStep(0f, 1f, k)); Ui.Alfa(actoB, k * Mathf.Clamp01((6.7f - t) * 5f)); dueno.Repintar(); }
            else { float k = Mathf.Clamp01((t - 6.7f) * 4f); Ui.Alfa(actoC, k); Ui.Mover(actoC, 0f, (1f - k) * 30f); }
        }
    }

    /// <summary>Al otro día: titular, dónde amaneció cada uno, premios, recuerdo y otra noche.</summary>
    public sealed class Final : Pantalla
    {
        VisualElement hoja, llegaron, premios, numeros, cajaPremios; Label titular, bajada, cuenta, fecha; Boton otra, lobby; float t, tDatos; int vistos = -1; string ultimo = "?"; readonly List<string> sueltos = new List<string>(), causas = new List<string>(); readonly Dictionary<int, string> causaDe = new Dictionary<int, string>(); int danos, caidas, estrellas = -1, mias; string miFinal = "", miRecuerdo = ""; Lienzo luces; Label txtFinal, txtRec; VisualElement cajaMio; readonly List<VisualElement> tarjetas = new List<VisualElement>(); Lienzo confeti; int llegadosAntes = -1;
        protected override void Armar()
        {
            confeti = new Lienzo((q, w, h) => { for (int i = 0; i < 46; i++) { float v = 60f + i * 37 % 90, x = (i * 173 % 997) / 997f * w + Mathf.Sin(t * 1.4f + i) * 30f, y = Mathf.Repeat(t * v + i * 71f, h + 60f) - 30f; q.Guardar(); q.Mover(x, y); q.Girar(t * 120f + i * 40f); q.RectRedondo(-6f, -4f, 12f, 8f, 2f, i % 4 == 0 ? new Tinta(253, 180, 58) : i % 4 == 1 ? new Tinta(255, 95, 162) : i % 4 == 2 ? new Tinta(126, 208, 127) : new Tinta(120, 180, 250)); q.Volver(); } }, "todo");
            titular = Ui.Texto("", "fi-ti tt"); bajada = Ui.Texto("", "fi-ba"); fecha = Ui.Texto("", "fi-fe fi-hora"); llegaron = Ui.Caja("fi-ll"); numeros = Ui.Caja("fi-nu"); hoja = Ui.Caja("fi-h", Ui.Caja("fila fi-ca", Ui.Texto("Edición de la mañana", "fi-fe"), Ui.Texto("EL CAÑAZO", "fi-ma tt"), fecha), Ui.Caja("fi-ra"), titular, Ui.Caja("fila fi-es", luces = new Lienzo((q, w, h) => { for (int i = 0; i < 3; i++) Iconos.Dibujar(q, "estrella", 17f + i * 34f, h * 0.5f, 32f, i < estrellas ? new Tinta(224, 142, 34) : new Tinta(42, 34, 41, 50)); }, "fi-lu"), bajada), Ui.Caja("fi-ra"), llegaron, numeros);
            premios = Ui.Caja("fi-pr"); txtFinal = Ui.Texto("", "fin-1 tt"); txtRec = Ui.Texto("", "fin-2"); cajaMio = Ui.Caja("fin-g fi-mio", Ui.Texto("TU FINAL", "fi-mt tt"), txtFinal, txtRec); cajaPremios = Ui.Caja("fi-der", cajaMio, Ui.Texto("PREMIOS", "fi-pt tt"), premios); otra = new Boton("Otra noche", () => U.Mandar("empezar"), "b-g b-ambar fi-b"); lobby = new Boton("Volver al lobby", () => U.Mandar("lobby"), "b-g fi-b"); cuenta = Ui.Texto("", "fi-cu"); Raiz.Add(Ui.Panel("final", confeti, Ui.Caja("fi-c", hoja, cajaPremios), Ui.Caja("fila fi-bs", otra, lobby, new Boton("Salir al menú", () => J.CerrarPartida(), "b-g fi-b"), cuenta)));
        }
        public void Vaciar() { sueltos.Clear(); causaDe.Clear(); danos = caidas = 0; estrellas = -1; mias = 0; miFinal = miRecuerdo = ""; vistos = -1; ultimo = "?"; llegadosAntes = -1; }
        public override void AlEvento(in Evento e)
        {
            switch (e.Tipo) { case TipoEvento.Final: { string[] p = Textos.Partes(e.Txt, 4); int s; int.TryParse(p[3], out s); if (e.Para < 0) estrellas = s; else if (U.P == null || e.Para == U.P.MiSlot) { miFinal = p[1]; miRecuerdo = p[2]; mias = s; } ultimo = "?"; break; } case TipoEvento.Premio: sueltos.Add(e.A + "|" + e.Txt); break; case TipoEvento.Muerto: causaDe[e.A] = e.Txt ?? ""; break; case TipoEvento.Revivido: causaDe.Remove(e.A); break; case TipoEvento.Caido: caidas++; break; case TipoEvento.Flop: danos++; break; }
        }
        protected override void AlAbrir() { t = 0f; vistos = -1; ultimo = "?"; llegadosAntes = -1; Ui.Sonar("gano"); }
        void Llenar()
        {
            EstadoRun r = U.Run; if (r == null) return; IList<string> p = r.Premios.Count > 0 ? (IList<string>)r.Premios : sueltos; int ll = 0, ca; string ic; foreach (Recuerdo q in U.Orden) { Como(q, out ca, out ic); if (ca == 2) ll++; }
            if (p.Count != vistos) { vistos = p.Count; premios.Clear(); tarjetas.Clear(); for (int i = 0; i < p.Count && i < 8; i++) { string[] x = Textos.Partes(p[i], 3); int s; int.TryParse(x[0], out s); JugadorRun j = U.Jugador(s); FichaJugable f = Ganador(x[2], j); VisualElement v = Ui.Caja("fi-p", Ui.Cara(() => f, 72f, () => Retrato.Gesto.Feliz, null, "", false), Ui.Caja("crece", Ui.Texto(x[1], "fi-pn tt"), Ui.Texto(x[2], "fi-px"), j != null && x[2].IndexOf(j.Nombre, System.StringComparison.Ordinal) < 0 ? Ui.Texto(j.Nombre, "fi-pj") : null)); U.Titulos(v); premios.Add(v); tarjetas.Add(v); } Ui.Ver(cajaPremios, p.Count > 0); }
            string ti = string.IsNullOrEmpty(r.Titular) ? ll == 0 ? "Amanecieron repartidos por todo el pueblo" : ll == 1 ? "Uno solo durmió en cama" : ll + " durmieron en cama y nadie se explica cómo" : r.Titular; if (ti == ultimo && ll == llegadosAntes) return; ultimo = ti; llegadosAntes = ll; titular.text = ti; Ui.Clase(titular, "fi-largo", ti.Length > 64); int vivos = Mathf.Max(U.Orden.Count, r.Total); bajada.text = ll == vivos && ll > 0 ? "Todos en cama. Los vecinos piden silencio." : ll == 0 ? "Ninguno durmió en cama." : ll + " de " + vivos + " durmieron en cama."; Ui.Ver(luces, estrellas >= 0); luces.Repintar(); Ui.Ver(cajaMio, miFinal != ""); if (miFinal != "") { txtFinal.text = miFinal + (mias > 0 ? "  " + new string('★', Mathf.Min(mias, 3)) : ""); string[] re = miRecuerdo != "" && U.RecuerdoDe != null ? U.RecuerdoDe(miRecuerdo) : null; txtRec.text = miRecuerdo == "" ? "" : "Te llevas: " + (re != null && re.Length > 0 ? re[0] + (re.Length > 1 ? ". " + re[1] : "") : Textos.Primera(miRecuerdo.Replace('_', ' '))); } fecha.text = Textos.Hora(r.Hora) + " AM";
            llegaron.Clear(); foreach (Recuerdo q in U.Orden) { Recuerdo z = q; int cal; string ico, que = Como(z, out cal, out ico); VisualElement v = Ui.Caja("fi-g", Ui.Cara(() => z.Ficha, 58f, () => cal == 2 ? Retrato.Gesto.Feliz : cal == 1 ? Retrato.Gesto.Normal : ico == "calavera" ? Retrato.Gesto.Muerto : Retrato.Gesto.Dormido, null, "", false), Ui.Icono(ico, 24f, "fi-gi", cal == 2 ? new Tinta(52, 128, 70) : cal == 1 ? new Tinta(200, 124, 24) : new Tinta(178, 52, 44)), Ui.Caja("crece", Ui.Texto(Quien(z), "fi-gn tt"), Ui.Texto(que, "fi-gx"))); U.Titulos(v); llegaron.Add(v); }
            numeros.Clear(); Numero("Noche", "#" + r.Numero); if (U.Mio != null) Numero("Tus paradas", U.Mio.Paradas.ToString()); Numero("Costalazos", danos.ToString()); Numero("Caídos", caidas.ToString()); Numero("Sobraron", Textos.Lucas(r.Vaca)); U.Titulos(numeros);
        }
        /// <summary>El que ganó puede haber cambiado de monito: si el detalle parte con el nombre de un amigo, es ese.</summary>
        FichaJugable Ganador(string detalle, JugadorRun j) { if (J.Fichas != null) foreach (FichaJugable f in J.Fichas.Jugables) if (detalle.StartsWith(f.Nombre + " ", System.StringComparison.Ordinal) || detalle.StartsWith("A " + f.Nombre + " ", System.StringComparison.Ordinal)) return f; return j != null ? J.Fichas.Jugable(j.Ficha) : null; }
        /// <summary>Dónde amaneció; si no se sabe, la causa por la que cayó.</summary>
        string Como(Recuerdo z, out int calidad, out string icono)
        {
            string c; causaDe.TryGetValue(z.Id, out c); if (string.IsNullOrEmpty(c)) c = z.Causa; if (z.Donde == "noqueado" || z.Donde == "" && !z.Vivo) { string s = U.Amanecio("noqueado", z.Ficha, out calidad, out icono); return string.IsNullOrEmpty(c) ? s : c; }
            if (z.Donde == "" && !z.Llego) { calidad = 0; icono = "luna"; return "nadie sabe dónde quedó"; } return U.Amanecio(z.Donde, z.Ficha, out calidad, out icono);
        }
        string Quien(Recuerdo z) { string f = z.Ficha != null ? z.Ficha.Nombre : "", n = z.Slot >= 0 ? U.NombreSlot(z.Slot) : ""; return n == "" || n == f ? f : n + " (" + f + ")"; }
        void Numero(string a, string b) { numeros.Add(Ui.Caja("fi-nn", Ui.Texto(b, "fi-n1 tt"), Ui.Texto(a, "fi-n2"))); }
        public override void Cuadro(float dt)
        {
            t += dt; tDatos -= dt; if (tDatos <= 0f) { tDatos = 0.3f; Llenar(); EstadoRun r = U.Run; bool a = U.P != null && U.P.SoyAnfitrion; Ui.Ver(otra, a); Ui.Ver(lobby, a); if (r != null) { int q = Mathf.Max(0, Mathf.CeilToInt(45f - r.TFase)); Ui.Poner(cuenta, a ? "Al lobby en " + q + " s" : "Esperando al anfitrión · " + q + " s"); } }
            float k = Mathf.Clamp01(t * 2.2f); k = 1f - (1f - k) * (1f - k); hoja.style.rotate = new Rotate(new Angle(-1.2f + (1f - k) * -9f)); Ui.Escala(hoja, 0.55f + 0.45f * k); Ui.Alfa(hoja, Mathf.Clamp01(t * 5f)); for (int i = 0; i < tarjetas.Count; i++) { float z = Mathf.Clamp01((t - 0.7f - i * 0.28f) * 5f); Ui.Alfa(tarjetas[i], z); Ui.Mover(tarjetas[i], (1f - z) * 70f, 0f); } if ((Time.frameCount & 1) == 0) confeti.Repintar();
        }
    }
}
