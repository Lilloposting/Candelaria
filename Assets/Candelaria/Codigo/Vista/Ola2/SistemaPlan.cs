using System;
using System.Collections.Generic;
using Cande.Vista.Ola2;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Un punto marcado en el mapa, tal como se ve. Quien = slot, 100 + id del monito (amigo de la máquina) o -1 (el plan del grupo).</summary>
    public sealed class PuntoMarcado
    {
        public int Quien; public V3 Pos; public Destino A; public string Titulo = ""; public Tono Color; public FichaJugable Ficha; public float Queda = -1f, Edad; public readonly List<int> Van = new List<int>(), Pasan = new List<int>();
        internal HazPunto Haz; internal VisualElement Raiz, Cara, Fila; internal Label Txt, Dist; internal Dibujo Punta; internal bool Orilla; internal float Alfa, Giro; internal bool Muere;
    }

    /// <summary>
    /// El plan y los puntos: columna de luz con nombre, ícono y distancia; votación de "¿dónde vamos?"; responder "voy" o "paso" con un toque; y aceptar la sugerencia al ver un lugar conocido.
    /// La brújula y el mapa del celular los dibuja la interfaz con el mismo evento Punto; Puntos queda público por si alguien más los quiere.
    /// </summary>
    public sealed class SistemaPlan : Sistema
    {
        public static SistemaPlan Yo { get; private set; }
        /// <summary>Marca lo que estoy mirando. FINALES.md dice V.</summary>
        public Key Tecla = Key.V;
        public string NombreTecla = "V";
        /// <summary>true mientras otro sistema tiene la pantalla o el teclado tomados (chat, celular, tienda, minijuego).</summary>
        public Func<bool> Callado;
        /// <summary>La votación está abierta en grande: el mouse queda libre y el monito no se mueve.</summary>
        public bool Ocupa { get { return grande && raizVoto != null; } }
        public readonly List<PuntoMarcado> Puntos = new List<PuntoMarcado>();
        public PuntoMarcado Plan { get { return Buscar(-1); } }
        /// <summary>Cambió el plan, un punto o la votación.</summary>
        public event Action AlCambiar;

        readonly Dictionary<int, FichaJugable> fichas = new Dictionary<int, FichaJugable>(); readonly Dictionary<int, string> votos = new Dictionary<int, string>(); readonly List<PuntoMarcado> salen = new List<PuntoMarcado>(); Transform padre; VisualElement capa, capaPuntos, raizVoto, cajaCartas, tira, tiraFila, pregunta, preguntaCara, sugerencia; Label txtReloj, txtTira, txtTeclas, txtPreg, txtSug, txtPie; Dibujo aro;
        readonly List<Carta> cartas = new List<Carta>(); List<Destino> opciones = new List<Destino>(); bool grande, propia, abierta, primera = true; float quedaVoto, totalVoto = 15f, tVoto, tPreg, tSug, tFin, tiempo; int quienPreg; string miVoto; Destino sug, gano; V3 posSug; string ganando = ""; int vuelta; float tVisita; readonly HashSet<string> fui = new HashSet<string>();
        sealed class Carta { public Destino D; public Toca B; public VisualElement Caras; public Label Dist; public int N = -1; public float Salto; }

        protected override void Crear() { Yo = this; }
        public override void PartidaNueva(IPartida p) { Limpiar(); }
        public override void PartidaCerrada() { Limpiar(); if (capa != null) capa.RemoveFromHierarchy(); }
        public override void FaseNueva(Fase f) { if (f != Fase.Run) Limpiar(); else primera = true; }
        void Limpiar()
        {
            foreach (PuntoMarcado p in Puntos) Botar(p); foreach (PuntoMarcado p in salen) Botar(p); Puntos.Clear(); salen.Clear(); votos.Clear(); fichas.Clear(); opciones.Clear(); fui.Clear(); Destino.DeEstaNoche.Clear(); ganando = ""; vuelta = 0; grande = propia = abierta = false; quedaVoto = tPreg = tSug = tFin = 0f; miVoto = null; primera = true; if (capa != null) { Kit.Ver(raizVoto, false); Kit.Ver(tira, false); Kit.Ver(pregunta, false); Kit.Ver(sugerencia, false); }
        }
        static void Botar(PuntoMarcado p) { if (p.Haz != null) p.Haz.Quitar(); if (p.Raiz != null) p.Raiz.RemoveFromHierarchy(); }
        PuntoMarcado Buscar(int quien) { for (int i = 0; i < Puntos.Count; i++) if (Puntos[i].Quien == quien) return Puntos[i]; return null; }
        void Cambio() { if (AlCambiar != null) AlCambiar(); }

        // ---------- quién es quién ----------
        int MiClave { get { return J.Partida != null ? J.Partida.MiSlot : -9; } }
        FichaJugable MiFicha { get { IPartida p = J.Partida; EntidadVista m = p != null ? p.Mia : null; return m != null && m.Modelo >= 0 && m.Modelo < p.Fichas.Jugables.Count ? p.Fichas.Jugables[m.Modelo] : FichaDe(MiClave); } }
        /// <summary>Ficha de un slot o de un amigo de la máquina (100 + id), aunque ya no esté cerca.</summary>
        public FichaJugable FichaDe(int quien)
        {
            FichaJugable f; IPartida p = J.Partida; if (p == null || p.Run == null) return null;
            if (quien >= 0 && quien < 100) { for (int i = 0; i < p.Run.Jugadores.Count; i++) if (p.Run.Jugadores[i].Slot == quien) return p.Fichas.Jugable(p.Run.Jugadores[i].Ficha); return null; }
            if (quien >= 100) { EntidadVista e = p.Buscar(quien - 100); if (e != null && e.Clase == Clase.Monito && e.Modelo >= 0 && e.Modelo < p.Fichas.Jugables.Count) { f = p.Fichas.Jugables[e.Modelo]; fichas[quien] = f; return f; } return fichas.TryGetValue(quien, out f) ? f : null; } return null;
        }
        public string NombreDe(int quien) { FichaJugable f = FichaDe(quien); IPartida p = J.Partida; if (quien >= 0 && quien < 100 && p != null && p.Run != null) foreach (JugadorRun j in p.Run.Jugadores) if (j.Slot == quien && j.Nombre != "") return j.Nombre; return f != null ? f.Nombre : "Alguien"; }

        // ---------- lo que dice la sala ----------
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Votos) { Votos(e); return; } if (e.Tipo != TipoEvento.Punto || J.Partida == null) return; if (e.B == 5) { Destino.DeEstaNoche[e.Txt ?? ""] = e.Pos; return; } if (capa == null) Armar(); PuntoMarcado p = Buscar(e.A);
            switch (e.B)
            {
                case 0: if (p != null) { Puntos.Remove(p); p.Muere = true; salen.Add(p); if (quienPreg == p.Quien) tPreg = 0f; Cambio(); } break;
                case 1: Poner(e, p); break;
                case 2: case 3: { int quien = (int)e.N; if (p == null) break; p.Van.Remove(quien); p.Pasan.Remove(quien); (e.B == 2 ? p.Van : p.Pasan).Add(quien); LlenarFila(p); if (p.Quien == MiClave && quien != MiClave) Kit.Suena(e.B == 2 ? "acierto" : "tic"); Cambio(); break; }
                case 4: sug = Destino.De(e.Txt, J.Partida.Mundo, J.Partida.Fichas); posSug = e.Pos; tSug = e.N > 0f ? e.N : 7f; txtSug.text = sug.Casa ? sug.Dueno != null && sug.Dueno == MiFicha ? "Esa es tu casa" : "Vi la casa de " + (sug.Dueno != null ? sug.Dueno.Nombre : "alguien") : "Vi " + (sug.Nombre.StartsWith("El ", StringComparison.Ordinal) || sug.Nombre.StartsWith("La ", StringComparison.Ordinal) ? char.ToLowerInvariant(sug.Nombre[0]) + sug.Nombre.Substring(1) : sug.Hacia.StartsWith("al ", StringComparison.Ordinal) ? "el " + sug.Nombre : sug.Hacia.StartsWith("a la ", StringComparison.Ordinal) ? "la " + sug.Nombre : sug.Nombre); Kit.Ver(sugerencia, true); Kit.Suena("tic"); break;
            }
        }
        /// <summary>Entre los slots y los amigos de la máquina van las marcas del juego (un dato, un encargo, la misión de una parada): se leen tal cual y nadie las contesta.</summary>
        static bool EsDato(int quien) { return quien >= Reglas.MaxJugadores && quien < 100; }
        void Poner(in Evento e, PuntoMarcado p)
        {
            bool nuevo = p == null; if (nuevo) { p = new PuntoMarcado { Quien = e.A }; Puntos.Add(p); } p.Pos = e.Pos; p.Edad = 0f; p.Queda = e.N > 0f ? e.N : -1f; p.Van.Clear(); p.Pasan.Clear(); p.A = Destino.De(e.Txt, J.Partida.Mundo, J.Partida.Fichas); p.Ficha = FichaDe(e.A);
            bool plan = e.A < 0, mio = e.A == MiClave, dato = EsDato(e.A); p.Color = plan ? Tono.Ambar : p.Ficha != null ? Tono.Hex(p.Ficha.ColorPelaje).Legible : Tono.Verde; string quien = NombreDe(e.A), a = p.A.Casa && p.A.Dueno != null && p.A.Dueno == p.Ficha ? mio ? "a tu casa" : "a su casa" : p.A.Hacia; bool destino = e.Txt != null && e.Txt.IndexOf(':') > 0;
            p.Titulo = plan ? p.A.Casa && p.A.Dueno != null && p.A.Dueno == MiFicha ? "Todos a tu casa" : p.A.Nombre : dato ? e.Txt : !destino ? mio ? "Tu punto" : string.IsNullOrEmpty(e.Txt) ? quien + " va para allá" : e.Txt.Contains(quien) ? e.Txt : quien + ": " + e.Txt : mio ? "Vas " + a : quien + " va " + a;
            Etiqueta(p); if (!plan && !mio && !dato) { quienPreg = e.A; tPreg = 9f; preguntaCara.Clear(); preguntaCara.Add(Kit.Cara(p.Ficha, 46f)); txtPreg.text = p.Titulo; Kit.Ver(pregunta, true); } Kit.Suena(plan ? "gano" : "mensaje"); Cambio();
        }
        /// <summary>Manda "punto" con lo que estoy mirando; si ya lo tenía marcado, lo borra.</summary>
        public void MarcarMirada()
        {
            IPartida p = J.Partida; Camera c = J.Camara; if (p == null || p.Mundo == null || c == null || p.Mia == null || p.Mia.Es(Marca.Fantasma)) return; if (tSug > 0f) { Mandar("", posSug.XZ); tSug = 0f; return; }
            V3 ojo = c.transform.position.C(), d = c.transform.forward.C(); V2 dir = d.XZ.Normal, yo = p.Mia.Pos.XZ; string txt = ""; V2 donde = yo; float nota = 0.978f; bool hay = false;
            for (int i = 0; i < p.Mundo.Lugares.Count; i++) { Lugar l = p.Mundo.Lugares[i]; if (l.Id == "candelaria") continue; V2 v = l.Pos - ojo.XZ; float m = v.Largo, k = V2.Punto(v.Normal, dir) + Mathf.Min(0.02f, l.Tam.Largo / Mathf.Max(20f, m) * 0.05f) - m * 0.00004f; if (m < 260f && k > nota) { nota = k; txt = "lugar:" + l.Id; donde = l.Entrada; hay = true; } }
            for (int i = 0; i < p.Mundo.Casas.Count; i++) { CasaAmigo l = p.Mundo.Casas[i]; V2 v = l.Pos - ojo.XZ; float m = v.Largo, k = V2.Punto(v.Normal, dir) - m * 0.00004f; if (m < 160f && k > nota) { nota = k; txt = "casa:" + l.Apodo.ToLowerInvariant(); donde = l.Reja; hay = true; } }
            if (!hay || d.Y < -0.22f) { V3 q = ojo; bool toco = false; for (int i = 0; i < 90 && !toco; i++) { q = q + d * (0.6f + i * 0.045f); toco = q.Y <= p.Mundo.Suelo(q.X, q.Z, q.Y + 1.5f) + 0.05f; } if (toco) { donde = q.XZ; txt = ""; } else if (!hay) donde = yo + dir * 60f; }
            PuntoMarcado mio = Buscar(MiClave); if (mio != null && V2.Dist(mio.Pos.XZ, donde) < 9f) { p.Mensaje("punto"); return; } Mandar(txt == "" ? "por acá" : "", donde);
        }
        void Mandar(string txt, V2 a) { System.Globalization.CultureInfo i = System.Globalization.CultureInfo.InvariantCulture; J.Partida.Mensaje("punto", 0, 0f, txt + "|" + a.X.ToString("0.0", i) + "|" + a.Z.ToString("0.0", i)); }

        // ---------- votación ----------
        /// <summary>Abre la votación en grande para proponer un plan (la usa el celular). Recién al elegir le llega a los demás.</summary>
        public void Proponer() { if (J.Partida == null || J.Partida.Run == null || J.Partida.Run.Fase != Fase.Run) return; if (capa == null) Armar(); miVoto = null; propia = !abierta; AbrirGrande(8); }
        void Votos(in Evento e)
        {
            // el primero de la lista es lo que va ganando: lo decide la sala. "-1=destino" es el plan vigente
            if (capa == null) Armar(); bool estaba = abierta; votos.Clear(); ganando = ""; if (!string.IsNullOrEmpty(e.Txt)) { string[] l = e.Txt.Split(';'); for (int i = 0; i < l.Length; i++) { int k = l[i].IndexOf('='), q; if (k <= 0 || !int.TryParse(l[i].Substring(0, k), out q)) continue; string v = l[i].Substring(k + 1); votos[q] = v; if (i == 0) ganando = v; } }
            quedaVoto = e.N; abierta = e.N > 0f; if (abierta) { if (!estaba) { miVoto = null; tVoto = 0f; vuelta++; totalVoto = Mathf.Max(e.N, 3f); propia = false; if (primera && J.Partida.Run != null && (J.Partida.Run.Fase != Fase.Run || J.Partida.Run.TFase < 6f)) AbrirGrande(4); else if (!grande) Kit.Suena("abrir"); primera = false; } string v; if (votos.TryGetValue(MiClave, out v)) miVoto = v; tFin = 0f; }
            else if (estaba) { gano = Destino.De(ganando, J.Partida.Mundo, J.Partida.Fichas); tFin = 2.6f; grande = false; } LlenarVotos(); Cambio();
        }
        void AbrirGrande(int paradas)
        {
            IPartida p = J.Partida; if (p == null || p.Mundo == null) return; grande = true; tVoto = 0f; EntidadVista yo = p.Mia; opciones = Destino.Opciones(p.Mundo, p.Fichas, p.Run, MiFicha, yo != null ? yo.Pos.XZ : new V2(0, 0), paradas, vuelta, fui); cajaCartas.Clear(); cartas.Clear(); VisualElement f = null; bool casas = false;
            for (int i = 0; i < opciones.Count; i++)
            {
                Destino d = opciones[i]; if (f == null || d.Casa != casas || f.childCount >= 4) { bool otra = f == null || d.Casa != casas; casas = d.Casa; if (otra) cajaCartas.Add(Kit.Texto(casas ? "Irse a dormir" : "Hacer una parada", "o2-vo-g tt")); cajaCartas.Add(f = Kit.Caja(cajaCartas.childCount > 1 && !otra ? "o2-vo-f o2-vo-f2" : "o2-vo-f")); }
                int n = i; Carta c = new Carta { D = d }; c.B = new Toca("", () => Votar(n), "o2-vo-c"); c.Dist = Kit.Texto((yo != null ? Kit.Metros(V2.Dist(yo.Pos.XZ, d.Pos)) : "") + (d.Lejos ? "  ·  solo en Uber" : ""), "o2-vo-d"); c.Caras = Kit.Caja("o2-vo-ca");
                c.B.Add(Kit.Texto(i < 9 ? (i + 1).ToString() : "", "o2-vo-n tt")); c.B.Add(Kit.Caja("o2-vo-i" + (d.Casa ? " o2-vo-ic" : ""), d.Casa && d.Dueno != null ? Kit.Cara(d.Dueno, 62f) : Kit.Icono(d.Icono, 42f, Tono.Cafe))); c.B.Add(Kit.Texto(d.Nombre, "o2-vo-t tt")); c.B.Add(Kit.Texto(d.Pista, "o2-vo-p")); c.B.Add(c.Dist); c.B.Add(c.Caras); f.Add(c.B); cartas.Add(c);
            }
            Kit.Titulos(cajaCartas); LlenarVotos(); Kit.Ver(raizVoto, true); Kit.Ver(tira, false); Kit.Suena("abrir");
        }
        void Votar(int i)
        {
            if (i >= cartas.Count || J.Partida == null) return; string v = i < 0 ? "" : cartas[i].D.Clave; miVoto = v; J.Partida.Mensaje("votar", 0, 0f, v); if (i >= 0) cartas[i].Salto = 1f; votos[MiClave] = v; if (votos.Count == 1) ganando = v; LlenarVotos(); Kit.Suena("acierto"); tVoto = Mathf.Max(tVoto, 0.5f); tCerrar = 0.9f;
        }
        float tCerrar;
        void LlenarVotos()
        {
            string g = ganando; foreach (Carta c in cartas) { int n = 0; foreach (KeyValuePair<int, string> v in votos) if (v.Value == c.D.Clave) n++; Kit.Clase(c.B, "o2-vo-mia", miVoto == c.D.Clave); Kit.Clase(c.B, "o2-vo-gana", n > 0 && g == c.D.Clave); if (n == c.N) continue; if (n > c.N && c.N >= 0) c.Salto = 1f; c.N = n; c.Caras.Clear(); int k = 0; foreach (KeyValuePair<int, string> v in votos) if (v.Value == c.D.Clave && k++ < 6) c.Caras.Add(CaraVoto(v.Key, 30f)); }
            if (tira == null) return; tiraFila.Clear(); List<string> ya = new List<string>(); foreach (KeyValuePair<int, string> v in votos) if (v.Value != "" && !ya.Contains(v.Value)) ya.Add(v.Value); foreach (string s in ya) { Destino d = Destino.De(s, J.Partida.Mundo, J.Partida.Fichas); VisualElement x = Kit.Caja("o2-ti-o" + (s == g ? " o2-ti-g" : ""), Kit.Texto(d.Nombre, "o2-ti-n tt")); foreach (KeyValuePair<int, string> v in votos) if (v.Value == s) x.Add(CaraVoto(v.Key, 24f)); tiraFila.Add(x); } Kit.Titulos(tiraFila);
        }

        /// <summary>La cara del que votó; el plan vigente va con su pin.</summary>
        VisualElement CaraVoto(int quien, float tam) { return quien < 0 ? Kit.Icono("pin", tam, Tono.Ambar) : Kit.Cara(FichaDe(quien), tam); }

        // ---------- pantalla ----------
        void Armar()
        {
            capa = Kit.Capa("Plan"); capaPuntos = Kit.Caja("o2-capa"); capa.Add(capaPuntos);
            aro = new Dibujo((q, w, h) => { float c = w * 0.5f, k = Mathf.Clamp01(quedaVoto / totalVoto); q.Circulo(c, c, c - 1f, new Tono(0x17151b)); q.Arco(c, c, c - 7f, 7f, 0f, 360f, new Tono(255, 255, 255, 30)); if (k > 0f) q.Arco(c, c, c - 7f, 7f, -90f, -90f + 360f * k, quedaVoto < 4f ? Tono.Rojo : Tono.Ambar); }, "o2-todo"); txtReloj = Kit.Texto("", "o2-vo-r tt"); cajaCartas = Kit.Caja("o2-vo-cs"); txtPie = Kit.Texto("Nadie está obligado: lo más votado queda de plan", "o2-vo-pi");
            Toca nada = new Toca("", () => { if (propia) { propia = false; grande = false; Kit.Suena("cerrar"); } else Votar(-1); }, "o2-vo-na"); nada.Add(Kit.Tecla("0")); nada.Add(Kit.Texto("Cada uno a la suya", "o2-vo-nt")); raizVoto = Kit.Panel("o2-vo", Kit.Caja("o2-fila o2-vo-h", Kit.Caja("o2-vo-rl", aro, txtReloj), Kit.Caja("o2-crece", Kit.Texto("¿Dónde vamos?", "o2-vo-ti tt"), txtPie), nada), cajaCartas); capa.Add(Kit.Caja("o2-vo-caja", raizVoto)); Kit.Ver(raizVoto, false);
            txtTira = Kit.Texto("", "o2-ti-t tt"); tiraFila = Kit.Caja("o2-fila"); txtTeclas = Kit.Texto("", "o2-ti-k"); tira = Kit.Caja("o2-ti", txtTira, tiraFila, txtTeclas); Kit.EnSitio("arriba", capa, "o2-ti-caja", tira); Kit.Ver(tira, false);
            preguntaCara = Kit.Caja("o2-pr-c"); txtPreg = Kit.Texto("", "o2-pr-t tt"); pregunta = Kit.Caja("o2-pr", preguntaCara, Kit.Caja("", txtPreg, Kit.Caja("o2-fila", Kit.Tecla("Y"), Kit.Texto("Voy", "o2-pr-k"), Kit.Tecla("N"), Kit.Texto("Paso", "o2-pr-k")))); Kit.EnSitio("derecha", capa, "o2-pr-caja", pregunta); Kit.Ver(pregunta, false);
            txtSug = Kit.Texto("", "o2-su-t tt"); sugerencia = Kit.Caja("o2-su", Kit.Icono("pin", 26f, Tono.Ambar), txtSug, Kit.Tecla(NombreTecla), Kit.Texto("voy para allá", "o2-su-k")); Kit.EnSitio("abajo", capa, "o2-su-caja", sugerencia); Kit.Ver(sugerencia, false); Kit.Titulos(capa);
        }
        void Etiqueta(PuntoMarcado p)
        {
            bool plan = p.Quien < 0; if (p.Raiz == null)
            {
                p.Txt = Kit.Texto("", plan ? "o2-pu-t o2-pu-tp tt" : "o2-pu-t tt"); p.Dist = Kit.Texto("", "o2-pu-d"); p.Fila = Kit.Caja("o2-fila"); p.Cara = Kit.Caja("o2-pu-c"); PuntoMarcado q = p; p.Punta = new Dibujo((x, w, h) => { x.Mover(w * 0.5f, h * 0.5f); if (q.Orilla) { x.Girar(q.Giro); x.Convexo(q.Color, 0f, -11f, 10f, 8f, -10f, 8f); } else x.Convexo(q.Color, -9f, -8f, 9f, -8f, 0f, 8f); }, "o2-pu-p");
                p.Raiz = Kit.Movil(Kit.Caja("o2-pu", Kit.Caja(plan ? "o2-pu-x o2-pu-pl" : "o2-pu-x", Kit.Caja("o2-pu-ca", p.Cara, Kit.Caja("", p.Txt, Kit.Caja("o2-fila", p.Dist, p.Fila))), p.Punta))); capaPuntos.Add(p.Raiz); if (padre == null) { GameObject g = new GameObject("Puntos del mapa"); UnityEngine.Object.DontDestroyOnLoad(g); padre = g.transform; } p.Haz = new HazPunto(padre);
            }
            p.Txt.text = plan ? "El plan: " + p.Titulo : p.Titulo; p.Cara.Clear(); p.Cara.Add(plan ? Kit.Caja("o2-pu-i", Kit.Icono(p.A.Icono, 26f, Tono.Cafe)) : EsDato(p.Quien) ? Kit.Caja("o2-pu-i", Kit.Icono("pin", 26f, Tono.Cafe)) : Kit.Cara(p.Ficha, 40f)); p.Raiz[0][0].style.borderBottomColor = Kit.C(p.Color); LlenarFila(p); Kit.Titulos(p.Raiz); p.Punta.Repintar();
        }
        void LlenarFila(PuntoMarcado p) { if (p.Fila == null) return; p.Fila.Clear(); if (p.Van.Count == 0) return; p.Fila.Add(Kit.Texto(p.Van.Count == 1 ? "va" : "van", "o2-pu-v")); for (int i = 0; i < p.Van.Count && i < 5; i++) p.Fila.Add(Kit.Cara(FichaDe(p.Van[i]), 22f)); }

        public override void Cuadro(float dt)
        {
            IPartida p = J.Partida; tiempo += dt; if (p == null || p.Run == null || capa == null) return; Kit.Colgar(capa); if (p.Run.Fase != Fase.Run) return; for (int i = 0; i < p.Entidades.Count; i++) { EntidadVista e = p.Entidades[i]; if (e.Clase == Clase.Monito && e.Slot < 0 && !fichas.ContainsKey(100 + e.Id)) FichaDe(100 + e.Id); }
            tVisita -= dt; if (tVisita <= 0f && p.Mia != null && p.Mundo != null) { tVisita = 1f; V2 yo = p.Mia.Pos.XZ; foreach (Lugar l in p.Mundo.Lugares) if (l.Id != "candelaria" && V2.Dist(l.Entrada, yo) < 12f) fui.Add("lugar:" + l.Id); }
            if (quedaVoto > 0f) quedaVoto = Mathf.Max(0.01f, quedaVoto - dt); if (tCerrar > 0f) { tCerrar -= dt; if (tCerrar <= 0f) { grande = false; propia = false; } }
            Teclas(p); CuadroVoto(dt); if (tPreg > 0f) { tPreg -= dt; if (tPreg <= 0f) Kit.Ver(pregunta, false); else { Kit.Alfa(pregunta, Mathf.Min((9f - tPreg) * 6f, tPreg * 4f)); Kit.Mover(pregunta, (1f - Kit.Frena((9f - tPreg) * 4f)) * 90f, 0f); } } else if (Kit.SeVe(pregunta)) Kit.Ver(pregunta, false);
            if (tSug > 0f) { tSug -= dt; if (tSug <= 0f) Kit.Ver(sugerencia, false); else Kit.Alfa(sugerencia, tSug * 4f); } else if (Kit.SeVe(sugerencia)) Kit.Ver(sugerencia, false);
        }
        void Teclas(IPartida p)
        {
            Keyboard k = Keyboard.current; if (k == null || J.EnPausa || Callado != null && Callado()) return;
            if (grande) { for (int i = 0; i < cartas.Count && i < 9; i++) if (k[Key.Digit1 + i].wasPressedThisFrame) { Votar(i); return; } if (k[Key.Digit0].wasPressedThisFrame || k[Key.Escape].wasPressedThisFrame) { if (propia) { propia = false; grande = false; } else Votar(-1); } return; }
            if (k[Tecla].wasPressedThisFrame) { MarcarMirada(); return; } bool si = k[Key.Y].wasPressedThisFrame, no = k[Key.N].wasPressedThisFrame; if (!si && !no) return;
            if (abierta && miVoto == null) { string g = si ? ganando : ""; miVoto = g; p.Mensaje("votar", 0, 0f, g); Kit.Suena("acierto"); return; } if (tPreg > 0f) { p.Mensaje("responder", quienPreg, si ? 1f : 0f); tPreg = 0f; Kit.Suena(si ? "acierto" : "tic"); }
        }
        void CuadroVoto(float dt)
        {
            tVoto += dt; Kit.Ver(raizVoto, grande); if (grande) { float a = Mathf.Clamp01(tVoto * 5f); Kit.Mover(raizVoto, 0f, (1f - Kit.Rebote(a)) * 120f); Kit.Alfa(raizVoto, a); Kit.Poner(txtReloj, propia ? "?" : Mathf.CeilToInt(quedaVoto).ToString()); Kit.Poner(txtPie, propia ? "Elige y el resto vota. Si nadie te sigue, el plan no cambia" : "Nadie está obligado: lo más votado queda de plan"); aro.Repintar(); for (int i = 0; i < cartas.Count; i++) { Carta c = cartas[i]; if (c.Salto > 0f) c.Salto = Mathf.Max(0f, c.Salto - dt * 3.5f); Kit.Escala(c.B, 1f + 0.08f * Mathf.Sin(c.Salto * Mathf.PI)); } }
            if (tFin > 0f) tFin -= dt; bool ver = !grande && (abierta || tFin > 0f); Kit.Ver(tira, ver); if (!ver) return; Kit.Poner(txtTira, abierta ? "¿Dónde vamos?  " + Mathf.CeilToInt(quedaVoto) : gano.Clave == "" ? "Cada uno a la suya" : "El plan: " + gano.Nombre); Kit.Ver(tiraFila, abierta && tiraFila.childCount > 0); Kit.Poner(txtTeclas, abierta && miVoto == null ? votos.Count > 0 ? "Y  me sumo     N  a la mía" : "" : ""); Kit.Ver(txtTeclas, txtTeclas.text != ""); Kit.Clase(tira, "o2-ti-fin", !abierta);
        }

        // ---------- en el mundo ----------
        public override void CuadroTarde(float dt)
        {
            IPartida p = J.Partida; Camera c = J.Camara; if (p == null || c == null || capa == null || p.Run == null || p.Run.Fase != Fase.Run) return; Vector3 cam = c.transform.position, yo = p.Mia != null ? p.Mia.Pos.U() : cam;
            puestos.Clear(); PuntoMarcado plan = Plan; if (plan != null) Dibujar(plan, c, cam, yo, dt); for (int i = Puntos.Count - 1; i >= 0; i--) if (Puntos[i] != plan) Dibujar(Puntos[i], c, cam, yo, dt); for (int i = salen.Count - 1; i >= 0; i--) { Dibujar(salen[i], c, cam, yo, dt); if (salen[i].Alfa <= 0.01f) { Botar(salen[i]); salen.RemoveAt(i); } }
        }
        readonly List<Vector2> puestos = new List<Vector2>();
        void Dibujar(PuntoMarcado p, Camera c, Vector3 cam, Vector3 yo, float dt)
        {
            p.Edad += dt; if (p.Queda > 0f) { p.Queda -= dt; if (p.Queda <= 0f && !p.Muere) { p.Muere = true; Puntos.Remove(p); salen.Add(p); return; } } bool plan = p.Quien < 0; Vector3 pos = p.Pos.U(); float d = Vector3.Distance(new Vector3(yo.x, pos.y, yo.z), pos), vida = p.Muere ? 0f : 1f; p.Alfa = Mathf.MoveTowards(p.Alfa, vida, dt * 3f);
            float late = p.Edad < 1.2f ? 1f + (1.2f - p.Edad) * 0.8f : 1f; Color k = Kit.C(p.Color.Claro(0.15f)); p.Haz.Cuadro(pos, cam, k * late, vida, plan, tiempo + p.Quien * 0.37f, dt);
            Vector2 q; bool ver = Kit.APantalla(c, pos + Vector3.up * (3.2f + Mathf.Min(16f, d * 0.045f)), out q); float mx = 150f, ay = 150f, by = 250f, w = Kit.Ancho, h = Kit.Alto; bool fuera = !ver || q.x < mx || q.x > w - mx || q.y < ay || q.y > h - by, insiste = plan || p.Edad < 8f; float a = p.Alfa * Mathf.Clamp01((d - 6f) / 5f); if (Ocupa) a *= 0.25f; if (fuera && !insiste) a = 0f; Kit.Alfa(p.Raiz, a); if (a <= 0.01f) return;
            if (fuera) { Vector2 m = new Vector2(w * 0.5f, h * 0.45f), v = q - m; if (!ver) v.y = Mathf.Abs(v.y) + 60f; float s = Mathf.Min((w * 0.5f - mx) / Mathf.Max(1f, Mathf.Abs(v.x)), (v.y < 0f ? m.y - ay : h - by - m.y) / Mathf.Max(1f, Mathf.Abs(v.y))); q = m + v * s; p.Giro = Mathf.Atan2(v.x, -v.y) * Mathf.Rad2Deg; } if (fuera || p.Orilla) p.Punta.Repintar(); if (p.Orilla != fuera) { p.Orilla = fuera; Kit.Clase(p.Raiz, "o2-pu-or", fuera); }
            if (Kit.FondoDe != null && Mathf.Abs(q.x - w * 0.5f) < 440f) q.y = Mathf.Max(q.y, Kit.FondoDe() + 62f);        // los avisos del medio mandan
            for (int v = 0; v < 5; v++) { bool choca = false; for (int i = 0; i < puestos.Count; i++) if (Mathf.Abs(puestos[i].x - q.x) < 215f && Mathf.Abs(puestos[i].y - q.y) < 56f) { choca = true; q.y = puestos[i].y - 58f; } if (!choca) break; } puestos.Add(q); Kit.Mover(p.Raiz, q.x, q.y); Kit.Escala(p.Raiz, (plan ? 1f : 0.92f) * Mathf.Lerp(1f, 0.82f, Mathf.Clamp01((d - 40f) / 300f)) * Mathf.Lerp(0.5f, 1f, Kit.Rebote(p.Edad * 3f))); Kit.Poner(p.Dist, d < 14f ? "llegaste" : Kit.Metros(d));
        }
    }
}
