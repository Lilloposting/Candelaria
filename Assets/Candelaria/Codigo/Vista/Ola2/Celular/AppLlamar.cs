using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista.Ola2
{
    /// <summary>Llamar: el plan del grupo arriba, y la lista de amigos con su estado. Llamar a uno que se quedó dormido lo despierta; si no contesta, hay otras maneras.</summary>
    internal sealed class AppLlamar
    {
        sealed class Contacto { public int Quien; public FichaJugable Ficha; public string Nombre = "", Donde = ""; public Estado Pose; public bool Termino, Jugador; public V3 Pos; public float TVisto = 99f; public VisualElement Raiz, Mas; public Label Est; public Toca Boton; public int Dibujado = -1; public bool Duerme { get { return Pose == Estado.Durmiendo; } }
            /// <summary>Dormido o noqueado y a mano (no adentro de una casa): sirven las otras maneras de despertarlo.</summary>
            public bool Botado { get { return (Pose == Estado.Durmiendo || Pose == Estado.Muerto) && !Donde.StartsWith("casa", StringComparison.Ordinal) && Donde != "mina" && Donde != "preso" && Donde != "after" && Donde != "vieja"; } } }
        public readonly VisualElement Vista; readonly SistemaCelularExtra S; readonly ScrollView lista; readonly VisualElement planCaja, llamada, llamadaCara; readonly Label planT, planS, llamadaN, llamadaE; readonly Dibujo ondas; readonly List<Contacto> gente = new List<Contacto>(); float t, tLlamada, tLista; int llamando = -99; string estado = "";
        static readonly string[] maneras = { "arrobar", "Arrobarlo", "Insiste", "alarmas", "8 alarmas", "Una tras otra", "line", "LINE", "De a dos", "himno", "El himno", "Con todo" };

        public AppLlamar(SistemaCelularExtra s)
        {
            S = s; planT = Kit.Texto("", "o2-ll-pt tt"); planS = Kit.Texto("", "o2-ll-ps"); planCaja = Kit.Caja("o2-ll-p", Kit.Caja("o2-ll-pi", Kit.Icono("pin", 34f, Tono.Cafe)), Kit.Caja("o2-crece", planT, planS), new Toca("Cambiar", () => { if (S.CerrarCelular != null) S.CerrarCelular(); if (SistemaPlan.Yo != null) SistemaPlan.Yo.Proponer(); }, "o2-ca-mm o2-ca-todo"));
            lista = Kit.Rollo("o2-crece"); llamadaCara = Kit.Caja("o2-ll-lc"); llamadaN = Kit.Texto("", "o2-ll-ln tt"); llamadaE = Kit.Texto("", "o2-ll-le"); ondas = new Dibujo((p, w, h) => { bool suena = estado == "suena" || estado == ""; Tono c = estado == "desperto" || estado == "contesta" ? Tono.Verde : suena ? Tono.Celeste : Tono.Rojo; p.Rect(0f, 0f, w, h, new Tono(0x241f3a), new Tono(0x141218)); for (int i = 0; i < 4; i++) { float k = suena ? Mathf.Repeat(t * 0.6f + i * 0.25f, 1f) : 0.35f + i * 0.12f; p.Arco(w * 0.5f, 196f, 74f + k * 120f, 5f * (1f - k) + 1f, 0f, 360f, c.Con((1f - k) * 0.6f)); } }, "o2-todo");
            llamada = Kit.Panel("o2-ll-l", ondas, llamadaCara, llamadaN, llamadaE, new Toca("Cortar", Cortar, "o2-ll-co tt")); Kit.Ver(llamada, false); Vista = Kit.Vestir(Kit.Caja("o2-ca", planCaja, lista, llamada));
        }
        public void Vaciar() { gente.Clear(); lista.Clear(); Cortar(); }
        public void Abrir() { tLista = 0f; Cuadro(0f); }
        void Cortar() { llamando = -99; estado = ""; Kit.Ver(llamada, false); }

        // ---------- quiénes hay ----------
        Contacto De(int quien, FichaJugable f, string nombre, bool jugador)
        { Contacto c = null; for (int i = 0; i < gente.Count; i++) if (gente[i].Quien == quien) c = gente[i]; if (c == null) { c = new Contacto { Quien = quien, Jugador = jugador }; gente.Add(c); tLista = 0f; } if (c.Ficha != f) c.Dibujado = -1; c.Ficha = f; c.Nombre = nombre; return c; }
        /// <summary>Se llama siempre, aunque el celular esté guardado: anota cómo está cada uno.</summary>
        public void Seguir(float dt)
        {
            IPartida p = S.P; if (p == null || p.Run == null || p.Run.Fase != Fase.Run) return; for (int i = 0; i < gente.Count; i++) gente[i].TVisto += dt;
            for (int i = 0; i < p.Run.Jugadores.Count; i++) { JugadorRun j = p.Run.Jugadores[i]; if (j.Slot == p.MiSlot || j.EsBot) continue; Contacto c = De(j.Slot, S.Ficha(j.Ficha), j.Nombre, true); c.Termino = j.Llego; c.Donde = j.Donde; }
            IList<EntidadVista> es = p.Entidades; for (int i = 0; i < es.Count; i++)
            {
                EntidadVista e = es[i]; if (e.Clase != Clase.Monito || e.EsMia || e.Es(Marca.Fantasma) || e.Modelo < 0 || e.Modelo >= p.Fichas.Jugables.Count) continue; FichaJugable f = p.Fichas.Jugables[e.Modelo]; Contacto c = null;
                if (e.Slot >= 0) { for (int k = 0; k < gente.Count; k++) if (gente[k].Quien == e.Slot) c = gente[k]; if (c == null) continue; } else { bool cuerpo = false; for (int k = 0; k < gente.Count; k++) if (gente[k].Jugador && gente[k].Ficha == f) { c = gente[k]; cuerpo = true; } if (!cuerpo) { if (S.MiFicha == f) continue; c = De(100 + e.Id, f, f.Nombre, false); } }
                c.Pose = e.Pose; c.Pos = e.Pos; c.TVisto = 0f;
            }
        }
        public void AlEvento(in Evento e)
        {
            if (e.Tipo == TipoEvento.Dormido || e.Tipo == TipoEvento.Revivido || e.Tipo == TipoEvento.Muerto) for (int i = 0; i < gente.Count; i++) if (gente[i].Quien == e.A + 100 || S.P != null && gente[i].Jugador && MonitoDe(gente[i].Quien) == e.A) { if (e.Tipo == TipoEvento.Revivido) { gente[i].Pose = Estado.DePie; gente[i].Termino = false; } else if (e.Tipo == TipoEvento.Muerto) gente[i].Pose = Estado.Muerto; else { gente[i].Pose = Estado.Durmiendo; if (e.N > 1.5f) { gente[i].Termino = true; gente[i].Donde = e.Txt ?? ""; } } }
        }
        int MonitoDe(int slot) { foreach (JugadorRun j in S.P.Run.Jugadores) if (j.Slot == slot) return j.MonitoId; return 0; }

        // ---------- la llamada ----------
        void Llamar(Contacto c) { llamando = c.Quien; estado = ""; tLlamada = 0f; llamadaCara.Clear(); llamadaCara.Add(Kit.Cara(c.Ficha, 118f)); llamadaN.text = c.Nombre; llamadaE.text = "Llamando…"; Kit.Ver(llamada, true); S.Mandar("llamar", c.Quien); Kit.Suena("abrir"); }
        public void Llega(string nombre, string que, int quien)
        {
            if (que == "entra") { llamando = quien; estado = "contesta"; tLlamada = 0f; Contacto c = null; foreach (Contacto x in gente) if (x.Quien == quien) c = x; llamadaCara.Clear(); llamadaCara.Add(Kit.Cara(c != null ? c.Ficha : null, 118f)); llamadaN.text = nombre; llamadaE.text = "Te está llamando"; Kit.Ver(llamada, true); return; }
            if (llamando == -99) return; estado = que; tLlamada = 0f; switch (que)
            {
                case "suena": llamadaE.text = "Suena…"; break; case "desperto": llamadaE.text = "¡Despertó! No sabe dónde está"; Kit.Suena("gano"); break; case "contesta": llamadaE.text = "“¿Aló? ¿Dónde andan?”"; Kit.Suena("acierto"); break;
                case "no_contesta": llamadaE.text = "No contesta. Duerme como tronco"; Kit.Suena("fallo"); break; case "sin_celular": llamadaE.text = "No lleva el celular encima"; Kit.Suena("fallo"); break; case "sin_bateria": llamadaE.text = "Apagado o fuera del área de servicio"; Kit.Suena("fallo"); break; case "ocupado": llamadaE.text = "Da ocupado. Dale un segundo"; Kit.Suena("tic"); break; case "no_puedes": llamadaE.text = "No tienes con qué llamar"; Kit.Suena("fallo"); break;
                default: llamadaE.text = Kit.Primera(que.Replace('_', ' ')); break;
            }
        }

        // ---------- pantalla ----------
        string Como(Contacto c)
        {
            if (c.Termino) { string d = c.Donde ?? ""; if (d == "preso") return "En cana"; if (d == "noqueado") return "Noqueado"; if (d.StartsWith("casa:", StringComparison.Ordinal)) return "Durmiendo " + Destino.De(d, S.P.Mundo, S.P.Fichas).Hacia; if (d.StartsWith("lugar:", StringComparison.Ordinal)) return "Se durmió en " + Destino.De(d, S.P.Mundo, S.P.Fichas).Nombre; return d == "mina" ? "Donde una mina" : d == "after" ? "En el after" : "Se quedó dormido"; }
            if (c.Pose == Estado.Durmiendo) return "¡Se está quedando dormido!"; if (c.Pose == Estado.Caido) return "En el suelo, necesita ayuda"; if (c.Pose == Estado.Muerto) return "Noqueado"; if (c.Pose == Estado.EnAuto) return "Arriba de un auto"; if (c.TVisto > 4f) return c.Jugador ? "Por ahí" : "Lejos, por ahí";
            V3 yo = S.P.Mia != null ? S.P.Mia.Pos : c.Pos; return "A " + Kit.Metros(V3.Dist(yo, c.Pos));
        }
        void Armar(Contacto c)
        {
            c.Est = Kit.Texto("", "o2-ll-n2"); c.Boton = new Toca("", () => Llamar(c), "o2-ll-b"); c.Boton.Add(Kit.Icono("auricular", 26f, new Tono(0x12301a))); c.Mas = Kit.Caja("o2-fila o2-ll-m"); for (int i = 0; i < maneras.Length; i += 3) { string cual = maneras[i]; Toca b = new Toca("", () => S.Mandar("despertar", c.Quien, 0f, cual), "o2-ll-mb"); b.Add(Kit.Texto(maneras[i + 1], "o2-ll-m1 tt")); b.Add(Kit.Texto(maneras[i + 2], "o2-ll-m2")); c.Mas.Add(b); }
            c.Raiz = Kit.Caja("o2-ll-x", Kit.Caja("o2-fila o2-ll-f", Kit.Cara(c.Ficha, 50f), Kit.Caja("o2-crece o2-ll-n", Kit.Texto(c.Nombre, "o2-ll-n1 tt"), c.Est), c.Boton), c.Mas); Kit.Titulos(c.Raiz); c.Dibujado = 0;
        }
        public void Cuadro(float dt)
        {
            t += dt; IPartida p = S.P; if (p == null || p.Run == null) return; tLista -= dt; if (tLista <= 0f)
            {
                tLista = 0.4f; PuntoMarcado plan = SistemaPlan.Yo != null ? SistemaPlan.Yo.Plan : null; Kit.Poner(planT, plan != null ? "El plan: " + plan.A.Nombre : "No hay plan"); Kit.Poner(planS, plan != null ? plan.Van.Count == 0 ? "Nadie está obligado" : plan.Van.Count == 1 ? "Va 1 más" : "Van " + plan.Van.Count + " más" : "Propón uno y que voten");
                gente.Sort((a, b) => Orden(a) != Orden(b) ? Orden(a).CompareTo(Orden(b)) : a.Quien.CompareTo(b.Quien)); for (int i = 0; i < gente.Count; i++) { Contacto c = gente[i]; if (c.Dibujado < 0) { if (c.Raiz != null) c.Raiz.RemoveFromHierarchy(); Armar(c); } if (c.Raiz.parent == null || lista.IndexOf(c.Raiz) != i) { c.Raiz.RemoveFromHierarchy(); lista.Insert(Mathf.Min(i, lista.childCount), c.Raiz); } Kit.Poner(c.Est, Como(c)); Kit.Clase(c.Raiz, "o2-ll-du", c.Duerme); Kit.Ver(c.Mas, c.Botado); }
                if (gente.Count == 0 && lista.childCount == 0) lista.Add(Kit.Texto("No tienes a nadie. Ian te entiende", "o2-ca-sp"));
            }
            if (llamando != -99) { tLlamada += dt; ondas.Repintar(); bool suena = estado == "" || estado == "suena"; llamadaCara.style.rotate = new Rotate(new Angle(suena ? Mathf.Sin(t * 26f) * 5f * Mathf.Clamp01(Mathf.Sin(t * 3f)) : 0f)); if (tLlamada > (suena ? 9f : 2.8f)) Cortar(); }
        }
        static int Orden(Contacto c) { return c.Duerme && !c.Termino ? 0 : c.Pose == Estado.Caido ? 1 : c.Botado ? 2 : c.Termino ? 4 : 3; }
    }
}
