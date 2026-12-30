using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista.Ola2
{
    /// <summary>
    /// Instagram (fotos y corazones) y Tinder (cartas), con una segunda pestaña de mensajes: cuando una mina contesta hay unos segundos para elegir respuesta, y si le cae bien invita a su casa.
    /// Personajes ficticios; todo se queda en conversar.
    /// </summary>
    internal sealed class AppMinas
    {
        sealed class Dicho { public string Txt; public bool Mio; }
        sealed class Charla { public string Nombre = "", Id = ""; public FichaJugable Cara; public readonly List<Dicho> M = new List<Dicho>(); public string[] Respuestas = new string[0]; public float Queda, Total = 1f; public int Nuevos; public bool Invito; }
        public readonly VisualElement Vista; readonly SistemaCelularExtra S; readonly bool tinder; readonly string app; readonly Toca pes1, pes2; readonly VisualElement ver, mensajes, chat, cajaResp; readonly ScrollView rollo, listaChats, rolloMsg; readonly Label tituloChat, invitaT; readonly Dibujo reloj; readonly VisualElement invita, caraChat; readonly List<Charla> charlas = new List<Charla>(); Charla abierta; bool enMensajes, mirando; float tMira; int avisos = -1;
        // cartas
        readonly VisualElement carta; readonly VisualElement caraCarta; readonly Label cN, cT, cF; readonly Dibujo fondo; int mazo; float vuela, dir; FichaNpc enCarta; Tono colA, colB;
        static readonly string[] pies = { "sin filtro (mentira)", "último que llega paga", "domingo de flojera", "¿quién apaña?", "la noche es joven, yo no", "aquí, siendo un aporte", "0 planes, 100 actitud", "foto de hace 3 años", "no me busquen", "me dijeron que sonriera" };

        public AppMinas(SistemaCelularExtra s, bool tinder)
        {
            S = s; this.tinder = tinder; app = tinder ? "tinder" : "instagram"; pes1 = new Toca(tinder ? "Cartas" : "Fotos", () => Pestana(false), "o2-mi-p"); pes2 = new Toca("Mensajes", () => Pestana(true), "o2-mi-p"); rollo = Kit.Rollo("o2-crece"); listaChats = Kit.Rollo("o2-crece"); rolloMsg = Kit.Rollo("o2-crece o2-mi-r");
            if (tinder)
            {
                fondo = new Dibujo((p, w, h) => { p.Rect(0f, 0f, w, h, colB.Oscuro(0.1f), colA.Oscuro(0.55f), 22f); p.Halo(w * 0.32f, h * 0.24f, 170f, 110f, new Tono(255, 240, 210, 80)); }, "o2-todo"); caraCarta = Kit.Caja("o2-mi-cc"); cN = Kit.Texto("", "o2-mi-cn tt"); cT = Kit.Texto("", "o2-mi-ct"); cF = Kit.Texto("", "o2-mi-cf"); Dibujo sombra = new Dibujo((p, w, h) => { p.Degradado(0f, h * 0.55f, w, h * 0.45f, new Tono(10, 8, 14, 0), new Tono(10, 8, 14, 0), new Tono(10, 8, 14, 235), new Tono(10, 8, 14, 235)); if (dir != 0f) Dibujos.Pintar(p, dir > 0f ? "corazon" : "equis", w * 0.5f, h * 0.3f, 130f, dir > 0f ? Tono.Verde : Tono.Rojo); }, "o2-todo");
                carta = Kit.Movil(Kit.Caja("o2-mi-c", fondo, caraCarta, sombra, Kit.Caja("o2-mi-cx", cN, cT, cF))); Toca no = new Toca("", () => Pasar(false), "o2-mi-bo o2-mi-no"), si = new Toca("", () => Pasar(true), "o2-mi-bo o2-mi-si"); no.Add(Kit.Icono("equis", 32f, Tono.Rojo)); si.Add(Kit.Icono("corazon", 34f, Tono.Verde)); ver = Kit.Caja("o2-crece", Kit.Caja("o2-crece o2-mi-cs", carta), Kit.Caja("o2-fila o2-mi-bs", no, si));
            }
            else ver = Kit.Caja("o2-crece", rollo);
            reloj = new Dibujo((p, w, h) => { float k = abierta != null ? Mathf.Clamp01(abierta.Queda / abierta.Total) : 0f; p.Rect(0f, 0f, w, h, new Tono(255, 255, 255, 26), h * 0.5f); if (k > 0.01f) p.Rect(0f, 0f, Mathf.Max(h, w * k), h, k < 0.3f ? Tono.Rojo : Tono.Rosa, h * 0.5f); }, "o2-mi-re"); caraChat = Kit.Caja("o2-mi-ch"); tituloChat = Kit.Texto("", "o2-mi-ti tt"); cajaResp = Kit.Caja("o2-mi-rs"); invitaT = Kit.Texto("", "o2-mi-it tt"); invita = Kit.Caja("o2-fila o2-mi-in", Kit.Icono("casa", 30f, Tono.Crema), Kit.Caja("o2-crece", invitaT, Kit.Texto("Quedó marcada en el mapa. Dormir ahí es un buen final", "o2-mi-is")));
            Toca v = new Toca("‹", () => VerChat(null), "o2-ca-v o2-mi-v"); chat = Kit.Caja("o2-crece", Kit.Caja("o2-fila o2-ca-hm", v, caraChat, tituloChat), rolloMsg, invita, reloj, cajaResp); mensajes = Kit.Caja("o2-crece", listaChats, chat); Vista = Kit.Vestir(Kit.Caja("o2-ca", Kit.Caja("o2-fila o2-mi-ps", pes1, pes2), ver, mensajes)); Pestana(false);
        }
        public void Vaciar() { charlas.Clear(); abierta = null; rollo.Clear(); mazo = 0; avisos = -1; Pestana(false); }
        void Pestana(bool m) { enMensajes = m; Kit.Clase(pes1, "o2-mi-ps1", !m); Kit.Clase(pes2, "o2-mi-ps1", m); Kit.Ver(ver, !m); Kit.Ver(mensajes, m); if (m) VerChat(abierta); }
        public void Abrir() { if (tinder) { if (S.Juego.Fichas != null) Carta(); } else Fotos(); int n = 0; foreach (Charla c in charlas) if (c.Nuevos > 0 || c.Respuestas.Length > 0) { n++; if (abierta == null || c.Respuestas.Length > 0) abierta = c; } Pestana(n > 0); }

        // ---------- mensajes ----------
        public void Llega(string nombre, string txt, string respuestas, float n, V3 pos)
        {
            Charla c = charlas.Find(x => x.Nombre == nombre); if (c == null) { c = new Charla { Nombre = nombre }; if (S.Juego.Fichas != null) foreach (FichaNpc f in S.Juego.Fichas.Npcs) if (f.Nombre == nombre || f.Id == nombre) { c.Id = f.Id; c.Nombre = f.Nombre; c.Cara = S.CaraDe(f); break; } charlas.Insert(0, c); } else { charlas.Remove(c); charlas.Insert(0, c); }
            if (txt != "") c.M.Add(new Dicho { Txt = txt }); if (n < 0f) { c.Invito = false; c.Respuestas = new string[0]; } else if (pos.Largo > 0.5f && n > 0f && respuestas == "") { c.Invito = true; c.Respuestas = new string[0]; Kit.Suena("gano"); } else { c.Respuestas = respuestas == "" ? new string[0] : respuestas.Split('/'); c.Queda = c.Total = n > 1f ? n : 12f; }
            if (mirando && enMensajes && (abierta == c || abierta == null)) VerChat(c); else c.Nuevos++;
        }
        void Responder(Charla c, int i) { if (i >= c.Respuestas.Length) return; c.M.Add(new Dicho { Txt = c.Respuestas[i].Trim(), Mio = true }); c.Respuestas = new string[0]; S.Mandar("contestar", i, 0f, app + "|" + (c.Id != "" ? c.Id : c.Nombre)); VerChat(c); }
        void VerChat(Charla c)
        {
            abierta = c; Kit.Ver(listaChats, c == null); Kit.Ver(chat, c != null); if (c == null)
            {
                listaChats.Clear(); if (charlas.Count == 0) listaChats.Add(Kit.Texto(tinder ? "Todavía nadie te ha hablado. Pasa más cartas" : "Dale corazones a alguien, a ver si contesta", "o2-ca-sp")); foreach (Charla x in charlas) { Charla y = x; Toca b = new Toca("", () => VerChat(y), "o2-mi-f"); b.Add(Kit.Cara(y.Cara, 52f)); b.Add(Kit.Caja("o2-crece o2-ll-n", Kit.Texto(y.Nombre, "o2-ll-n1 tt"), Kit.Texto(y.Respuestas.Length > 0 ? "Está esperando que contestes" : y.M.Count > 0 ? y.M[y.M.Count - 1].Txt : "", "o2-ll-n2 o2-mi-u"))); if (y.Nuevos > 0) b.Add(Kit.Texto(y.Nuevos.ToString(), "o2-mi-g tt")); listaChats.Add(b); } Kit.Titulos(listaChats); return;
            }
            c.Nuevos = 0; tituloChat.text = c.Nombre; caraChat.Clear(); caraChat.Add(Kit.Cara(c.Cara, 40f)); rolloMsg.Clear(); foreach (Dicho d in c.M) rolloMsg.Add(Kit.Texto(d.Txt, d.Mio ? "o2-mi-b o2-mi-bm" : "o2-mi-b")); Kit.Ver(invita, c.Invito); invitaT.text = c.Nombre + " te invitó a su casa"; Kit.Ver(reloj, c.Respuestas.Length > 0); cajaResp.Clear(); for (int i = 0; i < c.Respuestas.Length && i < 3; i++) { int k = i; cajaResp.Add(new Toca(c.Respuestas[i].Trim(), () => Responder(c, k), "o2-mi-rb")); }
            Kit.Titulos(chat); rolloMsg.schedule.Execute(() => rolloMsg.scrollOffset = new Vector2(0f, 99999f)).ExecuteLater(40);
        }
        /// <summary>Corre siempre: el reloj de la respuesta no espera a que mires el celular.</summary>
        public void Seguir(float dt)
        {
            if (tMira > 0f) { tMira -= dt; if (tMira <= 0f) mirando = false; } int n = 0; for (int i = 0; i < charlas.Count; i++) { Charla c = charlas[i]; if (c.Respuestas.Length > 0) { c.Queda -= dt; if (c.Queda <= 0f) { c.Respuestas = new string[0]; c.M.Add(new Dicho { Txt = "Visto", Mio = true }); if (abierta == c && enMensajes) VerChat(c); } } if (c.Nuevos > 0 || c.Respuestas.Length > 0) n++; } if (n != avisos) { avisos = n; if (S.Avisos != null) S.Avisos(app, n); Kit.Poner(pes2, n > 0 ? "Mensajes (" + n + ")" : "Mensajes"); }
        }
        public void Cuadro(float dt) { mirando = true; tMira = 0.4f; if (enMensajes) { if (abierta != null && abierta.Respuestas.Length > 0) reloj.Repintar(); return; } if (tinder) Volar(dt); }

        // ---------- instagram ----------
        void Fotos()
        {
            if (rollo.childCount > 0 || S.Juego.Fichas == null) return; List<FichaNpc> m = S.Minas(); int s = S.Semilla, k = 0; for (int i = 0; i < 14; i++) { FichaJugable f; string id; if (m.Count > 0 && i % 3 != 2) { FichaNpc n = m[(s + k++) % m.Count]; f = S.CaraDe(n); id = n.Id; } else { f = S.Juego.Fichas.Jugables[(s / 3 + i * 5) % S.Juego.Fichas.Jugables.Count]; id = f.Id; } rollo.Add(Foto(f, id, pies[(s + i * 3) % pies.Length], 11 + (s + i * 37) % 420, i)); } Kit.Titulos(rollo);
        }
        VisualElement Foto(FichaJugable f, string id, string pie, int likes, int i)
        {
            Tono a = Tono.Hex(f.ColorPelaje), b = Tono.Hex(f.ColorSecundario); bool ya = false; Dibujo cielo = new Dibujo((p, w, h) => { p.Rect(0f, 0f, w, h, i % 2 == 0 ? b.Oscuro(0.2f) : a.Oscuro(0.45f), i % 2 == 0 ? a.Oscuro(0.5f) : b.Oscuro(0.45f), 14f); p.Halo(w * (0.2f + i % 4 * 0.2f), h * 0.25f, 120f, 80f, new Tono(255, 240, 200, 70)); }, "o2-todo"), cora = new Dibujo((p, w, h) => Dibujos.Pintar(p, "corazon", w * 0.5f, h * 0.5f, 28f, ya ? new Tono(0xf2485c) : new Tono(253, 243, 214, 120)), "o2-todo"); Label n = Kit.Texto(likes + " likes", "o2-mi-l");
            Toca t = new Toca("", null, "o2-mi-co"); t.Add(cora); t.clicked += () => { if (ya) return; ya = true; n.text = (likes + 1) + " likes"; cora.Repintar(); S.Mandar("like", 1, 0f, id); }; return Kit.Caja("o2-mi-fo", Kit.Texto(f.Nombre, "o2-ll-n1 tt"), Kit.Caja("o2-mi-fi", cielo, Kit.Cara(f, 176f)), Kit.Caja("o2-fila", t, n), Kit.Texto(pie, "o2-ll-n2"));
        }

        // ---------- tinder ----------
        void Carta()
        {
            List<FichaNpc> m = S.Minas(); dir = vuela = 0f; Kit.Ver(carta, m.Count > 0); if (m.Count == 0) return; int s = S.Semilla; enCarta = m[(s + mazo * 3 + mazo / m.Count) % m.Count]; colA = Tono.Hex(enCarta.ColorPelaje); colB = Tono.Hex(enCarta.ColorSecundario); cN.text = enCarta.Nombre; cT.text = enCarta.Titulo; cF.text = enCarta.Frases.Count > 0 ? "“" + enCarta.Frases[(s + mazo) % enCarta.Frases.Count] + "”" : ""; caraCarta.Clear(); caraCarta.Add(Kit.Cara(S.CaraDe(enCarta), 230f)); fondo.Repintar(); Kit.Mover(carta, 0f, 0f); Kit.Giro(carta, 0f); Kit.Alfa(carta, 1f); carta[2].MarkDirtyRepaint();
        }
        void Pasar(bool si) { if (enCarta == null || dir != 0f) return; dir = si ? 1f : -1f; vuela = 0f; carta[2].MarkDirtyRepaint(); S.Mandar("swipe", si ? 1 : 0, 0f, enCarta.Id); }
        void Volar(float dt) { if (dir == 0f) return; vuela += dt; float k = Mathf.Clamp01((vuela - 0.18f) * 3.2f); Kit.Mover(carta, dir * k * k * 460f, k * 30f); Kit.Giro(carta, dir * (4f + k * 18f)); Kit.Alfa(carta, 1f - k * 0.7f); if (k >= 1f) { mazo++; Carta(); } }
    }
}
