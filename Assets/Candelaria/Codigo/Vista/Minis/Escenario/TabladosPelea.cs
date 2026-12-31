using System;
using System.Collections.Generic;
using Cande.Minijuegos;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Bajo el techo de la bencinera: el rival de frente, tú de espalda y la ronda alrededor.</summary>
    internal sealed class TCornetes : Tablado
    {
        Cornetes C { get { return (Cornetes)O.J; } } Actor riv, yo; readonly List<Actor> gente = new List<Actor>(); readonly Transform[] gr = new Transform[2], gm = new Transform[2]; Transform[] mareo; float corre, baja; const float Bajo = -0.42f, Frente = 0.12f;
        protected override void Armar()
        {
            S.Camara(0f, 2.28f, -2.50f, 0f, 1.20f, 0.10f, 37f); S.Ambiente(new Tono(118, 100, 136), new Tono(96, 66, 80), new Tono(255, 232, 196), new Vector3(-0.3f, 1f, -0.55f)); S.Noche(new Tono(30, 18, 52), new Tono(150, 62, 70)); S.Cerros(34f, new Tono(56, 28, 60)); S.Piso(new Tono(104, 74, 84));
            Masa m = new Masa().Con(new Tono(236, 214, 190)).En(0f, 4.3f, 2.4f).Caja(12f, 0.5f, 7f, 0.05f).Con(Pal.Rojo).En(0f, 4.02f, -1.12f).Caja(12.04f, 0.14f, 0.05f, 0.02f); for (int i = 0; i < 5; i++) m.Con(Pal.Blanco, 1f).En(-4.4f + i * 2.2f, 4.03f, 1.2f).Caja(1.3f, 0.05f, 0.22f, 0.02f).En(-4.4f + i * 2.2f, 4.03f, 3.6f).Caja(1.3f, 0.05f, 0.22f, 0.02f); foreach (float x in new[] { -4.6f, 4.6f }) m.Con(new Tono(206, 176, 160)).En(x, 2f, 2.4f).Caja(0.3f, 4.2f, 0.3f, 0.04f); S.Pieza("techo", m);
            foreach (float x in new[] { -2.75f, 2.75f }) S.Pieza("surtidor", new Masa().Con(new Tono(120, 104, 112)).En(0f, 0.08f, 0f).Caja(1.3f, 0.16f, 1.0f, 0.04f).Con(Pal.Rojo).En(0f, 0.95f, 0f).Caja(0.8f, 1.6f, 0.5f, 0.09f).Con(Pal.Turquesa.Sombra(0.35f), 0.7f).En(0f, 1.38f, -0.26f).Caja(0.56f, 0.34f, 0.04f, 0.03f).Con(Pal.Crema).En(0f, 0.82f, -0.26f).Caja(0.56f, 0.30f, 0.04f, 0.03f).Con(Pal.Tinta).Tubo(new Vector3(0.42f, 0.35f, -0.5f), new Vector3(0.42f, -0.25f, -0.62f), 0.03f, 0.03f), x, 0f, 2.75f);
            S.Mancha(0f, 0.3f, 3.2f, 2.4f, Pal.Miel.Con(0.45f), 0.8f); S.Foco(0, 0f, 3.0f, -0.9f, new Tono(255, 236, 200), 4.2f, 1.5f); S.Foco(1, -3.6f, 3.4f, 2.6f, new Tono(255, 190, 150), 6f, 0.6f); S.Foco(2, 3.6f, 3.4f, 2.6f, new Tono(255, 190, 150), 6f, 0.6f);
            string[] q = { "tuto", "prato", "risv", "abdo", "beals", "colado", "camilo", "palacios" }; int n = 0; foreach (string id in q) { if (id == C.Rival || id == O.Yo.Id || n >= 6) continue; float a = Mathf.Lerp(-64f, 64f, n / 5f) * Mathf.Deg2Rad; Actor g = S.Monito(id, Mathf.Sin(a) * 2.45f, 0f, 0.35f + Mathf.Cos(a) * 1.9f, 180f + a * Mathf.Rad2Deg); gente.Add(g); n++; }
            riv = S.Monito(C.Rival, 0f, 0f, Frente, 180f); yo = S.Monito(O.Yo.Id, 0f, Bajo, -1.20f, 0f); for (int i = 0; i < 2; i++) { gr[i] = Guante(O.De(C.Rival)); gm[i] = Guante(O.Yo); } mareo = new Transform[4]; for (int i = 0; i < 4; i++) { mareo[i] = S.Pieza("estrellita", new Masa().Con(Pal.Miel, 0.9f).Bola(0.045f, 0.045f, 0.045f, 5)); mareo[i].gameObject.SetActive(false); }
        }
        // guantes de cocina: se leen de lejos y duelen menos
        Transform Guante(Traje t) { return S.Pieza("guante", new Masa().Con(Pal.Ambar).Bola(0.125f, 0.115f, 0.135f).Con(Pal.Miel).En(-0.085f, 0.035f, 0.03f).Bola(0.05f, 0.045f, 0.07f).Con(Pal.Rojo).En(0f, 0f, -0.115f, 90f).Rosca(0.075f, 0.032f)); }
        protected override void Mover(float dt)
        {
            Cornetes c = C; corre = Mate.Amort(corre, c.Quite == 2 ? 0f : c.Quite * 0.52f, 22f, dt); baja = Mate.Amort(baja, c.Quite == 2 ? 0.42f : c.Quite != 0 ? 0.06f : 0f, 22f, dt); for (int i = 0; i < gente.Count; i++) { gente[i].Pos.y = 0.12f * Mathf.Abs(Mathf.Sin(T * 4.2f + i * 1.7f)); if (i % 2 == 0) { Vector3 p = gente[i].Lugar("cabeza", 0.42f); gente[i].Mano(1, p + new Vector3(-0.28f, 0.08f * Mathf.Sin(T * 9f + i), 0f)); } }
            Rival(c, dt); Mio(c);
        }
        void Rival(Cornetes c, float dt)
        {
            float v = c.Viene, u = c.F == Cornetes.Paso_.Avisa ? Mate.Uno(c.TF / c.Aviso) : 0f, sube = c.F == Cornetes.Paso_.Avisa ? Mate.Suave(u * 3f) : c.F == Cornetes.Paso_.Amaga ? 1f - Mate.Uno(c.TF * 9f) : 0f, tira = c.TGolpe < 0.22f ? 1f - c.TGolpe / 0.22f : 0f; bool ab = c.F == Cornetes.Paso_.Abierto, ko = O.J.Termino && c.Dano >= c.Aguante; if (ab && c.TF < 0.2f) tira = 1f - c.TF / 0.2f; float rec = c.TPegue < 0.18f ? 1f - c.TPegue / 0.18f : 0f, bot = 0.03f * Mathf.Abs(Mathf.Sin(T * 6f));
            riv.Pose(ko ? Estado.Muerto : ab ? Estado.Aturdido : Estado.DePie); riv.Pos = new Vector3(ab && v != 0f ? -v * 0.10f : 0f, ko ? 0f : bot, Frente + (ko ? 0.3f : 0.10f * rec)); riv.Ladeo = ko ? 0f : 5f * v * sube; riv.Giro = 180f + (ab ? 0f : 9f * v * sube); riv.Colocar(); if (ko) { foreach (Transform t in gr) t.gameObject.SetActive(false); Estrellitas(riv.Lugar("cabeza", 0.25f), true); return; }
            // el lado de la pantalla: su mano derecha queda a la izquierda. El hombro que sube es el golpe que viene; recto = las dos manos bajan
            Vector3 cab = riv.Lugar("cabeza"), pe = riv.Lugar("pecho"); Vector3[] m = new Vector3[2]; for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -1f : 1f; Vector3 g = cab + new Vector3(x * 0.20f, -0.06f, -0.34f); if (v == 0f) g = Vector3.Lerp(g, pe + new Vector3(x * 0.34f, -0.42f, -0.30f), sube); else if (v == x) g = Vector3.Lerp(g, cab + new Vector3(x * 0.66f, 0.42f, 0.02f), sube); if (ab) g = pe + new Vector3(x * 0.46f, -0.25f + 0.05f * Mathf.Sin(T * 9f + i), -0.12f);
                if (tira > 0f && (v == 0f || v == x)) g = Vector3.Lerp(g, new Vector3(v == 0f ? x * 0.10f : x * 0.10f, 1.25f, -0.92f), Mathf.Sin(Mate.Uno(tira) * Mathf.PI * 0.5f)); m[i] = g; riv.Mano(-(int)x, g, 1f); gr[i].localPosition = g; gr[i].localRotation = Quaternion.LookRotation(new Vector3(-x * 0.2f, tira > 0f ? -0.2f : 0.5f, -1f)); gr[i].localScale = Vector3.one * (1.1f + (v == x ? 0.35f * sube : 0f) + 0.5f * tira);
            }
            if (rec > 0f) { riv.Doblar("cabeza", -14f * rec, 42f * c.Mano * rec, 18f * c.Mano * rec); riv.Doblar("pecho", -10f * rec, 16f * c.Mano * rec); } else if (!ab) riv.Doblar("cabeza", 6f); Estrellitas(cab + Vector3.up * 0.42f, ab); Avisar("rival", cab); Avisar("golpe", v == 0f ? pe + new Vector3(0f, -0.35f, -0.3f) : m[v < 0f ? 0 : 1]);
        }
        void Estrellitas(Vector3 p, bool ver) { for (int i = 0; i < 4; i++) { mareo[i].gameObject.SetActive(ver); float a = T * 4f + i * Mathf.PI * 0.5f; mareo[i].localPosition = p + new Vector3(Mathf.Cos(a) * 0.36f, 0.03f * Mathf.Sin(a * 2f), Mathf.Sin(a) * 0.30f); mareo[i].localRotation = Quaternion.Euler(a * 80f, a * 60f, 0f); } }
        void Mio(Cornetes c)
        {
            float gol = c.TGolpe < 0.3f ? 1f - c.TGolpe / 0.3f : 0f, peg = Decorado.Pulso(c.TPegue, 0.16f), cho = Decorado.Pulso(c.TChoque, 0.16f), g0 = Mathf.Max(peg, cho); yo.Pos = new Vector3(corre, Bajo - baja, -1.20f - 0.10f * gol); yo.Ladeo = -corre * 26f + gol * c.Viene * 14f; yo.Colocar(); Vector3 cab = yo.Lugar("cabeza"), cr = riv.Lugar("cabeza");
            for (int i = 0; i < 2; i++) { int s = i == 0 ? -1 : 1; Vector3 g = cab + new Vector3(s * 0.40f, -0.10f + 0.02f * Mathf.Sin(T * 5f + i), 0.24f); if (s == c.Mano) g = Vector3.Lerp(g, peg > 0f ? cr + new Vector3(s * 0.05f, -0.02f, -0.24f) : cr + new Vector3(s * 0.04f, -0.30f, -0.45f), g0); yo.Mano(s, g); gm[i].localPosition = g; gm[i].localRotation = Quaternion.LookRotation(new Vector3(-s * 0.15f, 0.25f, 1f)); gm[i].localScale = Vector3.one * (1.05f + 0.35f * peg * (s == c.Mano ? 1f : 0f)); } Avisar("yo", cab);
        }
    }

    /// <summary>Tercer tiempo en la cancha: dos montones, de lado.</summary>
    internal sealed class TScrum : Tablado
    {
        Scrum C { get { return (Scrum)O.J; } } readonly List<Actor> mios = new List<Actor>(), ellos = new List<Actor>(), gente = new List<Actor>(); float pos, paso = 9f; int pie;
        protected override void Armar()
        {
            S.Camara(0f, 1.62f, -4.7f, 0f, 0.80f, 0f, 33f); S.Ambiente(new Tono(150, 140, 172), new Tono(92, 110, 84), new Tono(255, 240, 210), new Vector3(-0.4f, 1f, -0.5f)); S.Noche(new Tono(26, 20, 54), new Tono(118, 58, 84)); S.Cerros(36f, new Tono(52, 30, 66)); S.Piso(new Tono(66, 104, 58)); Masa m = new Masa(); for (int i = -8; i <= 8; i += 2) m.Con(new Tono(82, 126, 66)).En(i * 1.3f, 0.004f, 4f).Piso(1.3f, 22f); m.Con(Pal.Crema).En(0f, 0.008f, 4f).Piso(0.09f, 22f).En(-3.6f, 0.008f, 4f).Piso(0.09f, 22f).En(3.6f, 0.008f, 4f).Piso(0.09f, 22f); S.Pieza("cancha", m);
            Masa h = new Masa(); foreach (float x in new[] { -6.5f, 6.5f }) h.Con(Pal.Noche.Luz(0.22f)).En(0f, 0f, 0f).Tubo(new Vector3(x, 0f, 7f), new Vector3(x, 5.6f, 7f), 0.08f, 0.06f).En(x, 5.7f, 6.9f).Caja(1.7f, 0.6f, 0.25f, 0.05f).Con(Pal.Crema, 1f).En(x - 0.5f, 5.7f, 6.75f).Bola(0.2f, 0.2f, 0.08f).En(x, 5.7f, 6.75f).Bola(0.2f, 0.2f, 0.08f).En(x + 0.5f, 5.7f, 6.75f).Bola(0.2f, 0.2f, 0.08f); h.Con(Pal.Crema).En(0f, 0f, 0f).Tubo(new Vector3(-0.9f, 0f, 9f), new Vector3(-0.9f, 5f, 9f), 0.06f, 0.05f).Tubo(new Vector3(0.9f, 0f, 9f), new Vector3(0.9f, 5f, 9f), 0.06f, 0.05f).Tubo(new Vector3(-0.9f, 2.3f, 9f), new Vector3(0.9f, 2.3f, 9f), 0.05f, 0.05f); S.Pieza("focos", h); S.Halo(-6.5f, 5.7f, 6.6f, 2.4f, Pal.Miel.Con(0.75f)); S.Halo(6.5f, 5.7f, 6.6f, 2.4f, Pal.Miel.Con(0.75f));
            S.Foco(0, -3f, 3.4f, -1.6f, new Tono(255, 240, 210), 8f, 0.8f); S.Foco(1, 3f, 3.4f, -1.6f, new Tono(255, 226, 190), 8f, 0.8f); S.Mancha(0f, 0f, 3.4f, 1.2f, Pal.Negro.Con(0.4f), 0f);
            int n = Mate.Limitar(1 + (int)Math.Round((C.Fuerza - 1f) / 0.25f), 1, 4); string[] ids = { O.Yo.Id, "prato", "lillo", "vicho" }; for (int i = 0; i < n; i++) mios.Add(S.Monito(i > 0 && ids[i] == O.Yo.Id ? "tuto" : ids[i], 0f, 0f, 0f, 90f)); for (int i = 0; i < 4; i++) ellos.Add(S.Monito(C.Rival, 0f, 0f, 0f, 270f)); string[] pu = { "colado", "tuto", "risv", "beals", "abdo", "camilo" }; int k = 0; foreach (string id in pu) if (id != O.Yo.Id && k < 5) gente.Add(S.Monito(id, -2.6f + k++ * 1.3f, 0f, 3.3f, 180f));
        }
        protected override void Mover(float dt)
        {
            Scrum s = C; pos = Mate.Amort(pos, s.Pos, 14f, dt); paso += dt; if (s.Pie != pie) { pie = s.Pie; paso = 0f; } float cx = pos * 1.5f, tie = s.Vale ? 0.012f * Mathf.Sin(T * 40f) : 0f, inf = s.Infla == 1 ? Mate.Uno(s.TInfla / Scrum.AvisoInfla) : s.Infla == 2 ? 1f : 0f, junta = s.Vale ? 0f : Mathf.Lerp(0.42f, 0.14f, Mate.Uno(s.T / 1.2f)), em = s.Vale ? 1f : 0.8f; bool fin = O.J.Termino && !O.J.Arranco;
            for (int i = 0; i < mios.Count; i++) Uno(mios[i], i, cx - junta + tie, -1f, s.Aguantando ? 1f : 0f, em, 1f, s.TResbalon < 0.25f ? 1f : 0f, pie, paso, fin && s.Pos > 0.15f, fin && s.Pos <= -0.15f); for (int i = 0; i < ellos.Count; i++) Uno(ellos[i], i, cx + junta - tie, 1f, 0f, em, 1f + 0.16f * inf, 0f, (int)(T * 4f + i) % 2 == 0 ? 1 : -1, (T * 4f) % 1f * 0.25f, fin && s.Pos < -0.15f, fin && s.Pos >= 0.15f);
            for (int i = 0; i < gente.Count; i++) gente[i].Pos.y = 0.10f * Mathf.Abs(Mathf.Sin(T * 4.4f + i * 1.7f)); Avisar("choque", new Vector3(cx, 1.0f, -0.3f)); Avisar("pies", new Vector3(cx - 1.1f, 0.05f, -0.5f)); Avisar("ellos", new Vector3(cx + 0.9f, 1.3f, 0f));
        }
        /// <summary>De lado y agachado: cabeza al medio, manos en el de adelante y piernas empujando.</summary>
        void Uno(Actor a, int i, float cx, float lado, float aguanta, float em, float gordo, float resbala, int p, float tp, bool gano, bool perdio)
        {
            float fila = i / 2, col = i % 2; a.Pose(perdio ? Estado.Flop : Estado.DePie); if (gano || perdio) { a.Pos = new Vector3(cx + lado * (0.7f + fila * 0.75f), gano ? 0.16f * Mathf.Abs(Mathf.Sin(T * 7f + i)) : 0f, col * 0.55f - 0.2f); a.Colocar(); if (gano) for (int s = -1; s <= 1; s += 2) a.Mano(s, a.Lugar("cabeza", 0.5f) + new Vector3(0f, 0f, -lado * s * 0.3f)); return; }
            a.Pos = new Vector3(cx + lado * (0.62f + fila * 0.72f + 0.10f * resbala), -0.10f - 0.08f * aguanta, col * 0.42f - 0.18f); a.Giro = lado < 0f ? 90f : 270f; a.Colocar(); float bob = 3f * Mathf.Sin(T * 11f + i); a.Doblar("pecho", (62f + bob) * em, 0f, 0f); a.Doblar("cabeza", -44f * em); a.Inflar(gordo);
            for (int s = -1; s <= 1; s += 2) { string q = s < 0 ? "I" : "D"; float k = s == p ? Mate.Uno(1f - tp / 0.22f) : 0f; a.Doblar("muslo" + q, 26f + (s < 0 ? 10f : -4f) - 52f * k * em + 24f * resbala); a.Doblar("rodilla" + q, 12f + 40f * k); a.Mano(s, a.Lugar("cabeza") + new Vector3(-lado * (fila > 0f ? 0.5f : 0.34f), -0.10f, -lado * s * 0.24f)); }
        }
    }

    /// <summary>La línea de tiza, la patrulla y el paco que toma nota.</summary>
    internal sealed class TDerecho : Tablado
    {
        Derecho C { get { return (Derecho)O.J; } } Actor yo, paco; Transform luz, haloL, tabla; readonly List<Transform> tiza = new List<Transform>(), conos = new List<Transform>(); float anda;
        protected override void Armar()
        {
            S.Camara(0f, 2.05f, -3.05f, 0f, 1.0f, 0.55f, 46f); S.Noche(new Tono(28, 20, 56), new Tono(142, 64, 82)); S.Cerros(36f, new Tono(54, 28, 62)); S.Piso(new Tono(78, 82, 70)); S.Pieza("calle", new Masa().Con(new Tono(86, 68, 82)).Piso(7f, 60f), 0f, 0.004f, 20f); S.Pieza("solera", new Masa().Con(new Tono(168, 148, 144)).En(-3.6f, 0.05f, 20f).Caja(0.22f, 0.12f, 60f, 0.02f).En(3.6f, 0.05f, 20f).Caja(0.22f, 0.12f, 60f, 0.02f)); S.Casa(-6.8f, 11f, new Tono(196, 120, 92), -24f); S.Casa(7.4f, 13f, new Tono(168, 98, 110), 22f); S.Casa(-7.5f, 19f, new Tono(150, 110, 130), -20f); S.Farol(-4f, 5.2f); S.Farol(4f, 10f, -1f);
            Masa a = new Masa().Con(new Tono(236, 234, 220)).En(0f, 0.62f, 0f).Caja(1.7f, 0.55f, 4f, 0.16f).Con(new Tono(48, 116, 70)).En(0f, 0.62f, 0f).Caja(1.73f, 0.20f, 4.02f, 0.08f).Con(new Tono(236, 234, 220)).En(0f, 1.12f, 0.1f).Caja(1.45f, 0.62f, 2.1f, 0.20f).Con(new Tono(46, 56, 74)).En(0f, 1.13f, 0.1f).Caja(1.49f, 0.40f, 1.8f, 0.12f).En(0f, 1.13f, 0.1f).Caja(1.2f, 0.40f, 2.14f, 0.12f); for (int i = -1; i <= 1; i += 2) for (int k = -1; k <= 1; k += 2) a.Con(Pal.Tinta).En(0.80f * i, 0.34f, 1.25f * k, 0f, 0f, 90f).Rodillo(0.34f, 0.16f).Con(new Tono(170, 160, 160)).En(0.80f * i, 0.34f, 1.25f * k, 0f, 0f, 90f).Rodillo(0.16f, 0.17f); a.Con(Pal.Miel, 1f).En(-0.55f, 0.66f, -2.0f).Caja(0.34f, 0.16f, 0.06f, 0.03f).En(0.55f, 0.66f, -2.0f).Caja(0.34f, 0.16f, 0.06f, 0.03f); Transform au = S.Pieza("patrulla", a, 2.35f, 0f, 3.9f); au.localRotation = Quaternion.Euler(0f, 24f, 0f); luz = S.Pieza("baliza", new Masa().Con(Pal.Blanco, 1f).Caja(0.8f, 0.13f, 0.2f, 0.05f), 2.35f, 1.50f, 3.9f); haloL = S.Halo(2.35f, 1.55f, 3.6f, 1.5f, Pal.Blanco.Con(0.55f));
            for (int i = 0; i < 15; i++) tiza.Add(S.Pieza("tiza", new Masa().Con(Pal.Crema, 0.35f).Caja(0.11f, 0.012f, 0.52f, 0.005f))); Mesh co = S.Malla(Decorado.ConoCalle(), "cono"); for (int i = 0; i < 6; i++) conos.Add(S.Pieza("cono", co)); S.Foco(0, 2.3f, 1.8f, 3.2f, new Tono(120, 255, 140), 7f, 0.8f); S.Foco(1, -3.4f, 3.5f, 4.8f, new Tono(255, 212, 130), 8f, 0.9f); S.Foco(2, 0f, 3.2f, -1.8f, new Tono(255, 224, 190), 6f, 0.55f);
            yo = S.Monito(O.Yo.Id, 0f, 0f, 0f, 0f); paco = S.Monito(C.Mira, -1.42f, 0f, 1.0f, 158f); tabla = S.Pieza("libreta", new Masa().Con(new Tono(150, 96, 60)).Caja(0.24f, 0.32f, 0.02f, 0.008f).Con(Pal.Crema).En(0f, -0.01f, -0.013f).Caja(0.20f, 0.26f, 0.008f, 0.003f).Con(Pal.Tinta).En(0f, 0.06f, -0.019f).Caja(0.14f, 0.014f, 0.004f, 0f).En(0f, 0.01f, -0.019f).Caja(0.14f, 0.014f, 0.004f, 0f).En(0f, -0.04f, -0.019f).Caja(0.10f, 0.014f, 0.004f, 0f));
        }
        // la línea hace curvas que no existen
        float Cx(float z) { float u = Mate.Uno(z / 9f); return (Mathf.Sin(u * 5f + T * 1.1f) * 0.42f + Mathf.Sin(u * 9f - T * 0.7f) * 0.18f) * u * (0.4f + C.N) * 1.6f; }
        protected override void Mover(float dt)
        {
            Derecho d = C; bool va = O.Jugando && !d.Afuera; if (va) anda += dt; float inc = d.Incl / Mathf.Max(0.6f, d.Limite), av = anda * 0.95f; for (int i = 0; i < tiza.Count; i++) { float z = Mathf.Repeat(i * 0.78f - av, tiza.Count * 0.78f) - 1.6f, x = Cx(z), x1 = Cx(z + 0.3f); tiza[i].localPosition = new Vector3(x, 0.012f, z); tiza[i].localRotation = Quaternion.Euler(0f, Mathf.Atan2(x1 - x, 0.3f) * Mathf.Rad2Deg, 0f); } for (int i = 0; i < conos.Count; i++) { float z = Mathf.Repeat((i / 2) * 3.2f - av, 9.6f) - 1.2f; conos[i].localPosition = new Vector3(Cx(z) + (i % 2 == 0 ? -1.75f : 1.75f), 0f, z); }
            float ba = Mathf.Sin(T * 8f); Color c = Escenario.C(ba > 0f ? new Tono(110, 255, 140) : Pal.Ambar); S.Tintar(luz, c); S.Tintar(haloL, c); S.Foco(0, 2.3f, 1.8f, 3.2f, ba > 0f ? new Tono(110, 255, 140) : Pal.Ambar, 7f, 0.9f);
            yo.Pos = new Vector3(inc * 0.42f, 0.03f * Mathf.Abs(Mathf.Sin(anda * 6f)), 0f); yo.Ladeo = -inc * 27f; yo.Colocar(); if (va) yo.Caminar(anda * 6f, 0.8f); yo.Doblar("cabeza", 0f, 0f, inc * 16f); float bra = Mathf.Clamp(inc + d.Vel * 0.3f, -1.3f, 1.3f); Vector3 p = yo.Lugar("pecho"); for (int s = -1; s <= 1; s += 2) yo.Mano(s, d.Afuera ? p + new Vector3(s * 0.55f, 0.62f, 0f) : p + new Vector3(s * 0.72f, 0.10f + s * bra * 0.34f, 0.02f)); Avisar("yo", yo.Lugar("cabeza", 0.65f));
            Vector3 q = paco.Lugar("pecho") + new Vector3(0.16f, 0.02f, -0.36f); paco.Mano(-1, q + new Vector3(0.05f, -0.10f, 0.02f)); paco.Mano(1, q + new Vector3(-0.06f + 0.03f * Mathf.Sin(T * 9f), 0.02f + 0.02f * Mathf.Sin(T * 13f), -0.05f)); tabla.localPosition = q; tabla.localRotation = Quaternion.Euler(28f, 158f, 0f) * Quaternion.Euler(0f, 0f, 6f); paco.Mirar(yo.Lugar("cabeza"), 0.8f); Avisar("paco", paco.Lugar("cabeza", 0.45f));
        }
    }
}
