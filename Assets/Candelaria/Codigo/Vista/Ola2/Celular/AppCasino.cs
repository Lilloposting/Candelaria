using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista.Ola2
{
    /// <summary>
    /// CasiNO: avioncito, ruleta y tragamonedas en dólares que no sirven para nada. La sala decide todo; aquí solo se anima lo que contesta.
    /// Los resultados llegan como Telefono "casino|juego|dato" (ver OLA2_MENSAJES.md).
    /// </summary>
    internal sealed class AppCasino
    {
        public readonly VisualElement Vista; readonly SistemaCelularExtra S; readonly VisualElement portada, mesa, retiro, prestar; readonly Label saldoT, inutil, cinta, tituloMesa, resultado, resultadoSub, apuestaT, numeroT, autoT, falta, avisoRetiro, sinPlata; readonly Dibujo tablero, letrero, barraRetiro; readonly Toca jugar, pedir; readonly VisualElement opciones, historia, listaPrestar, filaApuesta, cajaRes; readonly List<Toca> jugadas = new List<Toca>();
        /// <summary>Dólares que tengo; -1 = todavía no se sabe.</summary>
        public int Saldo = -1; float visto, t, tCinta, tEspera, tGana = 99f, tMalo = 99f; float tJugue = 99f; int iCinta, premio; string juego = "", espera = ""; bool gano;
        static readonly int[] montos = { 10, 50, 100, 250, 500, 1000, 2500, 5000, 10000, 25000, 50000 }; int apuesta = 4;
        const int Minimo = 1000000; const float Entre = 1.6f;          // la sala acepta una apuesta cada 1,5 s
        static readonly string[] cintas = { "Retiro mínimo: US$ 1.000.000", "El Uber no recibe dólares", "La Copec tampoco", "Con esto te alcanza para 0 completos", "Juega con responsabilidad. O no, igual no sirve", "Valor en lucas de tus ganancias: 0", "Bono de bienvenida: más dólares inútiles", "El McDo pregunta si estás bien", "Soporte: no hay soporte" };
        static readonly string[] nadas = { "Que no sirven para nada", "Equivale a cero lucas", "Cuéntaselo al del Uber", "No se aceptan en ninguna parte", "Felicitaciones, supongo", "Rico. Inútil, pero rico" };
        static readonly string[] ayes = { "Tranquilo, no valían nada", "Perdiste algo que no tenías", "Da lo mismo, literalmente", "La casa agradece", "Casi" };

        public AppCasino(SistemaCelularExtra s)
        {
            S = s; saldoT = Kit.Texto("US$ …", "o2-ca-s tt"); inutil = Kit.Texto("no canjeables", "o2-ca-in"); letrero = new Dibujo(PintarLetrero, "o2-todo"); VisualElement marca = Kit.Caja("o2-fila", Kit.Texto("Casi", "o2-ca-m tt"), Kit.Texto("NO", "o2-ca-m o2-ca-m2 tt"));
            VisualElement cabeza = Kit.Caja("o2-ca-h", letrero, Kit.Caja("", marca, Kit.Texto("donde casi ganas", "o2-ca-l")), Kit.Caja("o2-ca-d", saldoT, inutil)); cinta = Kit.Texto(cintas[0], "o2-ca-ci");
            // portada
            VisualElement juegos = Kit.Caja("", Ficha("avion", "Avioncito", "Bájate antes de que se vaya", new Tono(0x24408a), new Tono(0x101c4a)), Ficha("ruleta", "Ruleta", "Le tengo fe al 28", new Tono(0x1f6b41), new Tono(0x0d3420)), Ficha("siete", "Tragamonedas", "Tres coronas y eres leyenda", new Tono(0x7a2a78), new Tono(0x35103e)));
            Toca re = new Toca("Retirar", () => Ver("retirar"), "o2-ca-x"), pr = new Toca("Prestarle a alguien", () => Ver("prestar"), "o2-ca-x"); sinPlata = Kit.Texto("Aquí solo corren dólares y tú no tienes. El único es Pablo.", "o2-ca-sp"); pedir = new Toca("Pedirle dólares a Pablo", () => { S.Mandar("casino", 0, 0f, "pedir"); pedir.SetEnabled(false); }, "o2-ca-pe"); portada = Kit.Caja("o2-crece", juegos, sinPlata, pedir, Kit.Caja("o2-fila o2-ca-xs", re, pr));
            // mesa
            tituloMesa = Kit.Texto("", "o2-ca-tm tt"); historia = Kit.Caja("o2-fila o2-ca-hi"); tablero = new Dibujo(PintarTablero, "o2-ca-ta"); resultado = Kit.Texto("", "o2-ca-r tt"); resultadoSub = Kit.Texto("", "o2-ca-rs"); opciones = Kit.Caja("o2-ca-op"); apuestaT = Kit.Texto("", "o2-ca-ap tt"); numeroT = Kit.Texto("28", "o2-ca-nu tt"); autoT = Kit.Texto("", "o2-ca-au");
            jugar = new Toca("", Jugar, "o2-ca-j tt"); filaApuesta = Kit.Caja("o2-fila o2-ca-fa", new Toca("−", () => Apostar(-1), "o2-ca-mm"), Kit.Caja("o2-crece o2-ca-apc", Kit.Texto("apuesta", "o2-ca-apl"), apuestaT), new Toca("+", () => Apostar(1), "o2-ca-mm"), new Toca("Todo", () => { apuesta = montos.Length; Apostar(0); }, "o2-ca-mm o2-ca-todo"));
            mesa = Kit.Caja("o2-crece", Kit.Caja("o2-fila o2-ca-hm", Volver(), tituloMesa, historia), Kit.Caja("o2-ca-tc", tablero, cajaRes = Kit.Caja("o2-ca-rc", resultado, resultadoSub)), opciones, filaApuesta, jugar);
            // retiro
            falta = Kit.Texto("", "o2-ca-f tt"); avisoRetiro = Kit.Texto("", "o2-ca-av"); barraRetiro = new Dibujo((p, w, h) => { p.Rect(0f, 0f, w, h, new Tono(0x120a1c), h * 0.5f); float k = Mathf.Clamp01(Saldo / (float)Minimo); p.Rect(3f, 3f, Mathf.Max(h - 6f, (w - 6f) * k), h - 6f, Tono.Ambar, new Tono(0xe08e22), h * 0.5f); }, "o2-ca-br");
            retiro = Kit.Caja("o2-crece o2-ca-re", Kit.Caja("o2-fila o2-ca-hm", Volver(), Kit.Texto("Retirar", "o2-ca-tm tt")), Kit.Icono("dolar", 104f), Kit.Texto("Retiro mínimo", "o2-ca-apl"), Kit.Texto("US$ 1.000.000", "o2-ca-mi tt"), barraRetiro, falta, avisoRetiro, new Toca("Retirar igual", () => { S.Mandar("casino", Mathf.Max(0, Saldo), 0f, "retirar"); avisoRetiro.text = "Procesando…"; }, "o2-ca-j tt"));
            listaPrestar = Kit.Rollo("o2-crece"); prestar = Kit.Caja("o2-crece", Kit.Caja("o2-fila o2-ca-hm", Volver(), Kit.Texto("Prestar dólares", "o2-ca-tm tt")), Kit.Texto("Para que apuesten contigo. A ellos tampoco les sirven.", "o2-ca-sp"), listaPrestar);
            Vista = Kit.Vestir(Kit.Caja("o2-ca", cabeza, portada, mesa, retiro, prestar, cinta)); Ver("");
        }
        VisualElement Ficha(string id, string nombre, string lema, Tono a, Tono b)
        { Toca f = new Toca("", () => Ver(id == "siete" ? "tragamonedas" : id), "o2-ca-g"); f.Add(new Dibujo((p, w, h) => { p.Rect(0f, 0f, w, h, a, b, 18f); for (int i = 0; i < 9; i++) p.Circulo(w * (0.42f + i % 5 * 0.14f), h * (0.2f + i * 37 % 60 / 100f), 1.6f + i % 3, new Tono(255, 255, 255, 40)); p.Halo(62f, h * 0.5f, 74f, 60f, a.Claro(0.4f).Con(0.55f)); Dibujos.Pintar(p, id, 62f, h * 0.5f, 74f); }, "o2-todo")); f.Add(Kit.Caja("o2-ca-gt", Kit.Texto(nombre, "o2-ca-gn tt"), Kit.Texto(lema, "o2-ca-gl"))); return f; }
        Toca Volver() { Toca b = new Toca("", () => Ver(""), "o2-ca-v"); b.Add(new Dibujo((p, w, h) => { p.Linea(w * 0.62f, h * 0.28f, w * 0.38f, h * 0.5f, 4.5f, Tono.Crema); p.Linea(w * 0.38f, h * 0.5f, w * 0.62f, h * 0.72f, 4.5f, Tono.Crema); }, "o2-todo")); return b; }

        // ---------- navegación ----------
        void Ver(string cual)
        {
            if (vuela || espera != "") return; juego = cual; bool enMesa = cual == "avion" || cual == "ruleta" || cual == "tragamonedas"; Kit.Ver(portada, cual == ""); Kit.Ver(mesa, enMesa); Kit.Ver(retiro, cual == "retirar"); Kit.Ver(prestar, cual == "prestar"); resultado.text = resultadoSub.text = ""; tGana = tMalo = 99f; historia.Clear(); if (cual == "retirar") avisoRetiro.text = ""; if (cual == "prestar") LlenarPrestar(); Kit.Clase(mesa, "o2-ca-rul", cual == "ruleta"); if (enMesa) { tituloMesa.text = cual == "avion" ? "Avioncito" : cual == "ruleta" ? "Ruleta" : "Tragamonedas"; Opciones(); Apostar(0); tablero.Repintar(); } Botones();
        }
        public void Abrir() { S.Mandar("casino", 0, 0f, "saldo"); pedir.SetEnabled(true); Botones(); }
        void Apostar(int d) { apuesta = Mathf.Clamp(apuesta + d, 0, montos.Length); if (d != 0 && apuesta == montos.Length) apuesta = montos.Length - 1; apuestaT.text = Kit.Dolares(Monto()); Botones(); }
        int Monto() { int tope = Mathf.Min(50000, Mathf.Max(0, Saldo)); return apuesta >= montos.Length ? tope : montos[apuesta]; }
        void Opciones()
        {
            opciones.Clear(); jugadas.Clear(); if (juego == "ruleta")
            {
                string[] n = { "Rojo", "Negro", "Par", "Impar", "1–18", "19–36" }; int[] v = { 100, 101, 102, 103, 104, 105 }; VisualElement f = Kit.Caja("o2-ca-ju"); for (int i = 0; i < n.Length; i++) { int k = v[i]; Toca b = new Toca(n[i], () => Elegir(k), "o2-ca-jb" + (i == 0 ? " o2-ca-rojo" : i == 1 ? " o2-ca-negro" : "")); b.userData = k; jugadas.Add(b); f.Add(b); }
                Toca un = new Toca("", () => Elegir(numero), "o2-ca-jb o2-ca-jn"); un.userData = -1; un.Add(Kit.Texto("Número", "o2-ca-apl")); un.Add(numeroT); jugadas.Add(un); opciones.Add(f); opciones.Add(Kit.Caja("o2-fila", new Toca("−", () => Numero(-1), "o2-ca-mm"), un, new Toca("+", () => Numero(1), "o2-ca-mm"))); Elegir(jugada);
            }
            else if (juego == "avion") { Toca a = new Toca("", () => { auto = (auto + 1) % autos.Length; Auto(); }, "o2-ca-aub"); a.Add(autoT); opciones.Add(a); Auto(); }
            else opciones.Add(Kit.Texto("Tres iguales paga. Tres coronas paga muchísimo, igual da lo mismo.", "o2-ca-sp")); Kit.Titulos(opciones);
        }
        void Botones()
        {
            bool cero = Saldo == 0; Kit.Ver(sinPlata, cero && !S.SoyPablo); Kit.Ver(pedir, cero && !S.SoyPablo); if (espera != "" && !vuela) { Kit.Poner(jugar, juego == "avion" ? "Despegando…" : juego == "ruleta" ? "No va más" : "Girando…"); jugar.SetEnabled(false); return; }
            if (vuela) { jugar.SetEnabled(!cobrando); Kit.Clase(jugar, "o2-ca-jv", true); return; } Kit.Clase(jugar, "o2-ca-jv", false); bool alcanza = Saldo >= Monto() && Monto() >= 10; jugar.SetEnabled(alcanza && tJugue >= Entre); Kit.Poner(jugar, Saldo < 10 && Saldo >= 0 ? "Sin dólares" : !alcanza ? "No te alcanza" : juego == "avion" ? "Despegar" : juego == "ruleta" ? "Girar la ruleta" : "Tirar la palanca");
        }
        void Jugar()
        {
            if (vuela) { if (!cobrando) { cobrando = true; S.Mandar("casino", 0, 1f, "avion"); Botones(); } return; } if (espera != "" || Saldo < 10 || tJugue < Entre) return; tJugue = 0f; espera = juego; tEspera = 0f; tGana = tMalo = 99f; resultado.text = resultadoSub.text = ""; llego = false; tGiro = 0f; enJuego = Monto(); saldoDespues = Saldo; Kit.Suena("clic");
            if (juego == "avion") S.Mandar("casino", enJuego, autos[auto], "avion"); else { S.Mandar("casino", enJuego, juego == "ruleta" ? jugada == -1 ? numero : jugada : 0f, juego); Saldo -= enJuego; } Botones();
        }

        // ---------- lo que contesta la sala ----------
        public void Llega(string que, string dato, int dolares, float n)
        {
            if (que != "aviso" || dolares > 0) { if (espera == "" || que == "saldo" || juego == "avion") Saldo = dolares; else saldoDespues = dolares; } switch (que)
            {
                case "saldo": Saldo = dolares; if (vuela && cobrando) { vuela = cobrando = false; espera = ""; Pierde("Ya se había ido"); } Botones(); break;          // la sala no tenía ningún avión mío
                case "aviso": if (vuela) { resultadoSub.text = dato; break; } if (espera != "" && juego != "avion") Saldo = saldoDespues; espera = ""; avisoRetiro.text = dato; if (juego != "retirar") { resultadoSub.text = dato; tMalo = 0f; } Botones(); break;
                case "avion":
                    if (dato == "sube") { vuela = true; cobrando = false; tVuelo = 0f; espera = "avion"; caido = false; tGana = tMalo = 99f; Kit.Suena("abrir"); }
                    else { float x = Mult(dato); if (dato.StartsWith("cobro", StringComparison.Ordinal)) { Gana((int)n, "Te bajaste en " + Kit.Veces(x)); xFin = x; Historia(Kit.Veces(x), Tono.Verde); } else { Pierde("Se fue en " + Kit.Veces(x)); xFin = x; caido = true; Historia(Kit.Veces(x), Tono.Rojo); } vuela = false; espera = ""; }
                    Botones(); break;
                case "ruleta": int k; if (int.TryParse(dato, out k)) { salio = k; llego = true; ganoN = (int)n; tLlego = tGiro; } break;
                case "tragamonedas": { string[] s = dato.Split(','); for (int i = 0; i < 3; i++) meta[i] = Mathf.Max(0, Array.IndexOf(Dibujos.Rodillo, i < s.Length ? s[i].Trim() : "")); llego = true; ganoN = (int)n; tLlego = Mathf.Max(0.9f, tGiro); break; }
            }
        }
        /// <summary>Noche nueva, o se me acabó la mía: nada de lo que estaba en el aire vuelve.</summary>
        public void Vaciar() { Saldo = -1; vuela = cobrando = caido = llego = gano = false; espera = ""; tJugue = 99f; tGana = tMalo = 99f; Ver(""); }
        int saldoDespues, ganoN, enJuego; bool llego; float tLlego;
        static float Mult(string d) { int k = d.IndexOf(':'); float x; return k >= 0 && float.TryParse(d.Substring(k + 1), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out x) ? x : 1f; }
        void Gana(int cuanto, string que) { gano = true; premio = cuanto; tGana = 0f; tMalo = 99f; resultado.text = "+" + Kit.Dolares(cuanto); resultadoSub.text = (que != "" ? que + ". " : "") + nadas[UnityEngine.Random.Range(0, nadas.Length)]; Kit.Clase(resultado, "o2-ca-mal", false); Kit.Suena("gano"); }
        void Pierde(string que) { gano = false; tMalo = 0f; tGana = 99f; resultado.text = que; resultadoSub.text = ayes[UnityEngine.Random.Range(0, ayes.Length)]; Kit.Clase(resultado, "o2-ca-mal", true); Kit.Suena("fallo"); }
        void Historia(string s, Tono c) { Label l = Kit.Texto(s, "o2-ca-hp"); l.style.color = Kit.C(c); historia.Insert(0, l); while (historia.childCount > 4) historia.RemoveAt(4); }

        // ---------- cada cuadro ----------
        public void Cuadro(float dt)
        {
            if (tJugue < Entre) { tJugue += dt; if (tJugue >= Entre) Botones(); } t += dt; tCinta += dt; tGana += dt; tMalo += dt; if (tCinta > 4.2f) { tCinta = 0f; iCinta = (iCinta + 1) % cintas.Length; cinta.text = cintas[iCinta]; } Kit.Alfa(cinta, Mathf.Min(tCinta * 4f, (4.2f - tCinta) * 4f)); if (((int)(t * 30f) & 1) == 0) letrero.Repintar();
            if (Saldo >= 0) { float d = Saldo - visto; visto = Mathf.Abs(d) < 1.5f ? Saldo : visto + d * Mathf.Clamp01(dt * 7f); Kit.Poner(saldoT, Kit.Dolares(Mathf.RoundToInt(visto))); Kit.Escala(saldoT, 1f + 0.14f * Mathf.Clamp01(1f - tGana * 2f)); }
            if (juego == "retirar") { Kit.Poner(falta, Saldo >= Minimo ? "¡Llegaste! Aprieta retirar" : "Te faltan " + Kit.Dolares(Minimo - Mathf.Max(0, Saldo))); barraRetiro.Repintar(); return; } if (juego != "avion" && juego != "ruleta" && juego != "tragamonedas") return;
            if (espera != "" && !vuela) { tEspera += dt; if (tEspera > 7f && !llego) { espera = ""; S.Mandar("casino", 0, 0f, "saldo"); resultado.text = ""; resultadoSub.text = "Se cayó la señal"; Botones(); } } if (vuela) { tVuelo += dt; float x = Mathf.Exp(0.13f * tVuelo); Kit.Poner(jugar, cobrando ? "Bajándote…" : "Bajarse con " + Kit.Dolares((int)(enJuego * x))); Kit.Poner(resultado, Kit.Veces(x)); Kit.Clase(resultado, "o2-ca-mal", false); Kit.Escala(resultado, 1f + 0.03f * Mathf.Sin(t * 9f)); } else Kit.Escala(resultado, Mathf.Lerp(1.5f, 1f, Kit.Rebote(Mathf.Min(tGana, tMalo) * 4f)));
            Kit.Clase(cajaRes, "o2-ca-rcf", juego != "avion" && resultado.text != "");
            if (juego == "ruleta") CuadroRuleta(dt); else if (juego == "tragamonedas") CuadroRodillos(dt); tablero.Repintar();
        }

        // ---------- avioncito ----------
        static readonly float[] autos = { 0f, 1.5f, 2f, 3f, 5f, 10f }; int auto; bool vuela, cobrando, caido; float tVuelo, xFin = 1f; readonly float[] curva = new float[64];
        void Auto() { autoT.text = auto == 0 ? "Bajarme solo: no" : "Bajarme solo en " + Kit.Veces(autos[auto]); }
        void PintarAvion(Pluma p, float w, float h)
        {
            float x = vuela ? Mathf.Exp(0.13f * tVuelo) : caido || gano && tGana < 90f ? xFin : 1f, tv = Mathf.Log(Mathf.Max(1f, x)) / 0.13f, corre = vuela ? t * 60f : t * 8f; p.Rect(0f, 0f, w, h, Tono.Mezcla(new Tono(0x1b2f78), new Tono(0x3b1a5e), Mathf.Clamp01(tv / 18f)), new Tono(0x0c1230), 16f);
            for (int i = 0; i < 26; i++) { float sx = Mathf.Repeat(i * 71f - corre * (0.3f + i % 4 * 0.25f), w), sy = i * 47 % (int)Mathf.Max(1f, h - 34f) + 6f; p.Circulo(sx, sy, 0.9f + i % 3 * 0.5f, new Tono(255, 255, 255, 90 + i % 4 * 30)); } for (int i = 0; i < 5; i++) { float bx = Mathf.Repeat(i * 97f - corre * 0.7f, w + 90f) - 45f; p.Elipse(bx, h - 12f - i % 2 * 9f, 40f, 11f, new Tono(120, 130, 210, 46), new Tono(120, 130, 210, 20)); }
            float ancho = Mathf.Min(1f, tv / 7f), px = 22f + (w - 96f) * (0.12f + 0.88f * ancho), py = h - 26f - (h - 92f) * Mathf.Clamp01(Mathf.Pow(Mathf.Clamp01(tv / 11f), 0.9f)); if (vuela) { px += Mathf.Sin(t * 2.1f) * 4f; py += Mathf.Sin(t * 3.4f) * 5f; } Tono c = caido ? Tono.Rojo : vuela ? Tono.Ambar : Tono.Verde; if (tv > 0.05f) { for (int i = 0; i < 24; i++) { float k = i / 23f; curva[i * 2] = Mathf.Lerp(20f, px, k); curva[i * 2 + 1] = Mathf.Lerp(h - 22f, py, k * k * (1.6f - 0.6f * k)); } for (int i = 0; i < 23; i++) p.Bajo(curva[i * 2], curva[i * 2 + 1], curva[i * 2 + 2], curva[i * 2 + 3], h - 18f, c.Con(0.34f), c.Con(0f)); p.Quebrada(curva, 24, 5f, c); }
            if (caido) { float k = Mathf.Clamp01(tMalo * 2.2f); p.Alfa = 1f - k; for (int i = 0; i < 9; i++) { float a = i * 0.7f; p.Circulo(px + Mathf.Cos(a) * 46f * k, py + Mathf.Sin(a) * 46f * k, 11f * (1f - k * 0.5f), i % 2 == 0 ? Tono.Rojo : Tono.Ambar); } p.Alfa = 1f; return; }
            if (vuela) for (int i = 0; i < 4; i++) p.Circulo(px - 38f - i * 11f - Mathf.Repeat(t * 40f, 11f), py + 13f + i * 4f, 5f - i, new Tono(255, 255, 255, 110 - i * 25)); p.Guardar(); p.Mover(px, py); p.Girar(vuela ? Mathf.Sin(t * 3.4f) * 5f : 12f); Dibujos.Pintar(p, "avion", 0f, 0f, 64f); p.Volver();
        }

        // ---------- ruleta ----------
        static readonly int[] rueda = { 0, 32, 15, 19, 4, 21, 2, 25, 17, 34, 6, 27, 13, 36, 11, 30, 8, 23, 10, 5, 24, 16, 33, 1, 20, 14, 31, 9, 22, 18, 29, 7, 28, 12, 35, 3, 26 }; static readonly HashSet<int> rojos = new HashSet<int> { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };
        int jugada = 100, numero = 28, salio = -1; float tGiro, gRueda, gBola = 90f, desde;
        static Tono ColorNumero(int n) { return n == 0 ? new Tono(0x3f9a56) : rojos.Contains(n) ? new Tono(0xd13f38) : new Tono(0x24202a); }
        void Elegir(int k) { jugada = k <= 36 ? -1 : k; foreach (Toca b in jugadas) Kit.Clase(b, "o2-ca-si", (int)b.userData == jugada); }
        void Numero(int d) { numero = (numero + d + 37) % 37; numeroT.text = numero.ToString(); Elegir(numero); }
        void CuadroRuleta(float dt)
        {
            gRueda = Mathf.Repeat(gRueda + dt * (espera != "" ? 70f : 14f), 360f); if (espera == "") { if (salio >= 0) gBola = GradoDe(salio) + gRueda; return; } tGiro += dt; if (!llego || tGiro < 1.4f) { gBola -= dt * 620f; desde = gBola; tLlego = tGiro; return; }
            float k = Mathf.Clamp01((tGiro - tLlego) / 2.1f), meta_ = GradoDe(salio) + gRueda, falta_ = Mathf.Repeat(desde - meta_, 360f) + 720f; gBola = meta_ + falta_ * (1f - Kit.Frena(k)); if (k < 1f) return;
            espera = ""; llego = false; Saldo = saldoDespues; string n = salio + (salio == 0 ? " verde" : rojos.Contains(salio) ? " rojo" : " negro"); if (ganoN > 0) Gana(ganoN, "Salió el " + n); else Pierde("Salió " + n); Historia(salio.ToString(), salio == 0 ? Tono.Verde : rojos.Contains(salio) ? Tono.Rojo : Tono.Crema); Botones();
        }
        static float GradoDe(int n) { return Array.IndexOf(rueda, n) * (360f / 37f); }
        void PintarRuleta(Pluma p, float w, float h)
        {
            p.Rect(0f, 0f, w, h, new Tono(0x1f6b41), new Tono(0x0b2c1b), 16f); float x = w * 0.5f, y = h * 0.5f, r = h * 0.46f, g = 360f / 37f; p.Halo(x, y, r * 1.5f, r * 1.25f, new Tono(0, 0, 0, 120)); p.Circulo(x, y + 3f, r + 4f, new Tono(0x4a2a14)); p.Circulo(x, y, r + 1f, new Tono(0x9a6230)); p.Arco(x, y, r - 4f, 3f, 0f, 360f, Tono.Ambar);
            for (int i = 0; i < 37; i++) p.Porcion(x, y, r - 9f, gRueda + (i - 0.5f) * g, gRueda + (i + 0.5f) * g, ColorNumero(rueda[i])); for (int i = 0; i < 37; i++) { float a = (gRueda + (i + 0.5f) * g) * Mathf.Deg2Rad; p.Linea(x + Mathf.Cos(a) * r * 0.60f, y + Mathf.Sin(a) * r * 0.60f, x + Mathf.Cos(a) * (r - 9f), y + Mathf.Sin(a) * (r - 9f), 1.4f, new Tono(0xe8c070)); }
            p.Circulo(x, y, r * 0.60f, new Tono(0x7a4a22)); p.Elipse(x, y, r * 0.55f, r * 0.55f, new Tono(0xb87a40), new Tono(0x6a3e1a)); for (int i = 0; i < 4; i++) { float a = (gRueda + i * 90f) * Mathf.Deg2Rad; p.Linea(x, y, x + Mathf.Cos(a) * r * 0.36f, y + Mathf.Sin(a) * r * 0.36f, 6f, Tono.Ambar); p.Circulo(x + Mathf.Cos(a) * r * 0.36f, y + Mathf.Sin(a) * r * 0.36f, 6f, Tono.Ambar.Claro(0.3f)); } p.Circulo(x, y, r * 0.13f, Tono.Ambar.Claro(0.25f));
            float q = espera != "" && !llego ? 0.93f : espera != "" ? Mathf.Lerp(0.93f, 0.76f, Mathf.Clamp01((tGiro - tLlego) / 1.9f)) + 0.05f * Mathf.Abs(Mathf.Sin(tGiro * 14f)) * Mathf.Clamp01(1f - (tGiro - tLlego) / 2f) : 0.76f, b = gBola * Mathf.Deg2Rad; if (salio >= 0 || espera != "") { p.Circulo(x + Mathf.Cos(b) * r * q + 2f, y + Mathf.Sin(b) * r * q + 3f, 6.5f, new Tono(0, 0, 0, 110)); p.Circulo(x + Mathf.Cos(b) * r * q, y + Mathf.Sin(b) * r * q, 6.5f, new Tono(0xffffff)); }
        }

        // ---------- tragamonedas ----------
        readonly int[] meta = { 5, 0, 1 }; readonly float[] pos = { 5f, 0f, 1f };
        void CuadroRodillos(float dt)
        {
            if (espera == "") return; tGiro += dt; bool todos = true; int n = Dibujos.Rodillo.Length; for (int i = 0; i < 3; i++)
            {
                float para = tLlego + 0.35f + i * 0.55f; if (!llego || tGiro < para) { pos[i] = Mathf.Repeat(pos[i] - dt * (15f + i * 2f), n); todos = false; continue; }
                float k = (tGiro - para) / 0.42f; if (k >= 1f) { if (pos[i] != meta[i]) { pos[i] = meta[i]; Kit.Suena("tic"); } continue; } pos[i] = meta[i] + (1f - Kit.Rebote(k)) * 1.6f; todos = false;
            }
            if (!todos) return; espera = ""; llego = false; Saldo = saldoDespues; if (ganoN > 0) Gana(ganoN, meta[0] == 5 && meta[1] == 5 && meta[2] == 5 ? "TRES CORONAS" : ""); else Pierde("Nada"); Botones();
        }
        void PintarRodillos(Pluma p, float w, float h)
        {
            Tono caja = new Tono(0x8a2c74); p.Rect(0f, 0f, w, h, new Tono(0x9a3a86), new Tono(0x4a1450), 16f); for (int i = 0; i < 22; i++) { float k = i / 22f * (w * 2f + h * 2f), x = k < w ? k : k < w + h ? w : k < w * 2f + h ? w * 2f + h - k : 0f, y = k < w ? 0f : k < w + h ? k - w : k < w * 2f + h ? h : w * 2f + h * 2f - k; bool on = ((int)(t * (tGana < 3f ? 10f : 3f)) + i) % 2 == 0; p.Circulo(Mathf.Clamp(x, 9f, w - 9f), Mathf.Clamp(y, 9f, h - 9f), 4f, on ? new Tono(0xffe48a) : new Tono(0x6a3a5a)); }
            float an = (w - 74f) / 3f, al = h - 44f, y0 = 22f, paso = al * 0.62f; int n = Dibujos.Rodillo.Length; for (int i = 0; i < 3; i++)
            {
                float x0 = 27f + i * (an + 10f); p.Rect(x0, y0, an, al, new Tono(0xfff9e6), new Tono(0xe6d8b4), 8f); p.Recortar(x0, y0, an, al); float f = pos[i]; int b = Mathf.FloorToInt(f); bool rapido = espera != "" && (!llego || tGiro < tLlego + 0.35f + i * 0.55f); p.Alfa = rapido ? 0.72f : 1f; for (int k = -1; k <= 2; k++) { int s = ((b + k) % n + n) % n; float y = y0 + al * 0.5f + (b + k - f) * paso; Dibujos.Pintar(p, Dibujos.Rodillo[s], x0 + an * 0.5f, y, Mathf.Min(an * 0.86f, paso * 0.86f)); } p.Alfa = 1f; p.SinRecorte();
                p.Degradado(x0, y0, an, al * 0.26f, new Tono(60, 20, 50, 190), new Tono(60, 20, 50, 190), new Tono(60, 20, 50, 0), new Tono(60, 20, 50, 0)); p.Degradado(x0, y0 + al * 0.74f, an, al * 0.26f, new Tono(60, 20, 50, 0), new Tono(60, 20, 50, 0), new Tono(60, 20, 50, 190), new Tono(60, 20, 50, 190)); p.Marco(x0 - 4f, y0 - 4f, an + 8f, al + 8f, 12f, 5f, Tono.Ambar);
            }
            p.Linea(14f, h * 0.5f, 22f, h * 0.5f, 5f, Tono.Rojo); p.Linea(w - 22f, h * 0.5f, w - 14f, h * 0.5f, 5f, Tono.Rojo); if (tGana < 2.5f && (int)(tGana * 8f) % 2 == 0) p.Marco(20f, h * 0.5f - paso * 0.5f, w - 40f, paso, 12f, 6f, Tono.Verde);
        }

        // ---------- dibujos comunes ----------
        void PintarTablero(Pluma p, float w, float h)
        {
            if (juego == "avion") PintarAvion(p, w, h); else if (juego == "ruleta") PintarRuleta(p, w, h); else if (juego == "tragamonedas") PintarRodillos(p, w, h); if (tGana > 2.4f) return;
            for (int i = 0; i < 26; i++) { float a = -90f + (i * 53 % 110 - 55f), v = 210f + i * 37 % 170, k = tGana - i % 5 * 0.05f; if (k < 0f) continue; float x = w * 0.5f + Mathf.Cos(a * Mathf.Deg2Rad) * v * k, y = h * 0.75f + Mathf.Sin(a * Mathf.Deg2Rad) * v * k + 330f * k * k, g = Mathf.Abs(Mathf.Sin(k * 9f + i)); if (y > h + 10f) continue; p.Elipse(x, y, 9f * Mathf.Max(0.15f, g), 9f, new Tono(0x8fe39a), new Tono(0x3f9a56)); p.Elipse(x, y, 5f * Mathf.Max(0.1f, g), 5f, new Tono(0x3f9a56), new Tono(0x3f9a56)); }
        }
        void PintarLetrero(Pluma p, float w, float h)
        {
            p.Rect(0f, 0f, w, h, new Tono(0x5b1f6e), new Tono(0x2a0f3e), 0f); p.Halo(w * 0.22f, h * 0.45f, w * 0.4f, h * 0.9f, new Tono(255, 95, 162, 90)); int n = 19; for (int i = 0; i < n; i++) { bool on = ((int)(t * 5f) + i) % 3 != 0; float x = 10f + i * (w - 20f) / (n - 1); p.Circulo(x, h - 6f, 3.2f, on ? new Tono(0xffd86a) : new Tono(0x7a4a6a)); if (on) p.Halo(x, h - 6f, 9f, 9f, new Tono(255, 210, 100, 90)); }
        }
        void LlenarPrestar()
        {
            listaPrestar.Clear(); int n = 0; foreach (JugadorRun j in S.OtrosJugadores()) { JugadorRun q = j; n++; Toca b = new Toca("US$ 500", null, "o2-ca-mm o2-ca-todo"); b.clicked += () => { S.Mandar("casino", 500, q.Slot, "prestar"); b.text = "Ya"; b.SetEnabled(false); }; b.SetEnabled(Saldo >= 500); listaPrestar.Add(Kit.Caja("o2-fila o2-ll-f", Kit.Cara(S.Ficha(q.Ficha), 48f), Kit.Caja("o2-crece o2-ll-n", Kit.Texto(q.Nombre, "o2-ll-n1 tt"), Kit.Texto("Le van a quedar inútiles", "o2-ll-n2")), b)); }
            if (n == 0) listaPrestar.Add(Kit.Texto("No hay a quién prestarle. Mejor.", "o2-ca-sp")); Kit.Titulos(listaPrestar);
        }
    }
}
