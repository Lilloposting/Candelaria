using System;
using Cande.Minijuegos;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Cosas que se repiten en varios tablados: cielo, casas, faroles, vasos, jarras, manos sueltas.</summary>
    internal static class Decorado
    {
        public static Tono T(int r, int g, int b, int a = 255) { return new Tono(r, g, b, a); }
        public static void Noche(this Escenario s, Tono arriba, Tono horizonte, int estrellas = 220) { s.Pieza("cielo", new Masa().Boveda(70f, arriba, horizonte, estrellas, 11)); }
        public static void Piso(this Escenario s, Tono t, float w = 60f, float d = 60f, float y = 0f, float z = 0f) { s.Pieza("piso", new Masa().Con(t).Piso(w, d), 0f, y, z); }
        /// <summary>Charco de luz o sombra en el suelo.</summary>
        public static Transform Mancha(this Escenario s, float x, float z, float rx, float rz, Tono t, float brillo = 1f, float y = 0.012f) { return s.Pieza("mancha", new Masa().Con(t, brillo).Mancha(rx, rz), x, y, z, true); }
        /// <summary>Bola de luz con su halo mirando a la cámara.</summary>
        public static Transform Halo(this Escenario s, float x, float y, float z, float r, Tono t) { Transform h = s.Pieza("halo", new Masa().Con(t, 1f).Mancha(r, r), x, y, z, true); h.rotation = Quaternion.FromToRotation(Vector3.up, (s.Cam.transform.position - h.position).normalized); return h; }
        /// <summary>Cerros de La Dehesa con lucecitas.</summary>
        public static void Cerros(this Escenario s, float z, Tono t, int semilla = 3)
        {
            Azar a = new Azar(semilla); Masa m = new Masa(), l = new Masa(); for (int i = 0; i < 16; i++) { float x = -52f + i * 7f, h = 3.5f + 4.5f * a.F(), w = 7f + 5f * a.F(), q = z + 6f * a.F(); m.Con(t.Luz(0.05f * a.F())).En(x, -1f, q).Bola(w, h, 5f, 9); for (int k = 0; k < 5; k++) { float dx = (a.F() - 0.5f) * w, y = (h - 1f) * (0.15f + 0.5f * a.F()); l.Con(k % 4 == 0 ? Pal.Turquesa : Pal.Ambar, 1f).En(x + dx, y, q - 5.2f).Bola(0.07f, 0.09f, 0.05f, 4); } } s.Pieza("cerros", m); s.Pieza("lucecitas", l);
        }
        /// <summary>Casa con techo de dos aguas y ventanas prendidas, de frente a la cámara.</summary>
        public static void Casa(this Escenario s, float x, float z, Tono t, float giro = 0f, float e = 1f)
        {
            Masa m = new Masa().Con(t).En(0f, 1.3f, 0f).Caja(4.2f, 2.6f, 3f, 0.05f).Con(t.Sombra(0.45f)); m.En(0f, 2.95f, -0.75f, -38f).Caja(4.8f, 0.16f, 2.2f, 0.05f).En(0f, 2.95f, 0.75f, 38f).Caja(4.8f, 0.16f, 2.2f, 0.05f).Con(t.Sombra(0.25f)).En(0f, 0.95f, -1.52f).Caja(0.8f, 1.9f, 0.08f, 0.03f); for (int i = -1; i <= 1; i += 2) m.Con(Pal.Crema).En(1.35f * i, 1.5f, -1.52f).Caja(1.0f, 1.0f, 0.06f, 0.03f).Con(i < 0 ? Pal.Miel : Pal.Ambar, 1f).En(1.35f * i, 1.5f, -1.56f).Caja(0.84f, 0.84f, 0.05f, 0.02f).Con(Pal.Crema).En(1.35f * i, 1.5f, -1.60f).Caja(0.05f, 0.84f, 0.03f, 0.01f).En(1.35f * i, 1.5f, -1.60f).Caja(0.84f, 0.05f, 0.03f, 0.01f);
            Transform c = s.Pieza("casa", m, x, 0f, z); c.localRotation = Quaternion.Euler(0f, giro, 0f); c.localScale = Vector3.one * e;
        }
        public static Transform Farol(this Escenario s, float x, float z, float lado = 1f) { Tono f = Pal.Noche.Luz(0.14f); Transform q = s.Pieza("farol", new Masa().Con(f).Rodillo(0.10f, 0.25f).Tubo(Vector3.zero, new Vector3(0f, 3.4f, 0f), 0.05f, 0.04f).Tubo(new Vector3(0f, 3.4f, 0f), new Vector3(0.55f * lado, 3.65f, 0f), 0.035f, 0.035f).En(0.62f * lado, 3.60f, 0f).Bola(0.2f, 0.09f, 0.14f).Con(Pal.Miel, 1f).En(0.62f * lado, 3.54f, 0f).Bola(0.14f, 0.07f, 0.10f), x, 0f, z); return q; }
        public static Masa ConoCalle() { return new Masa().Con(T(222, 84, 34)).En(0f, 0.02f, 0f).Caja(0.36f, 0.04f, 0.36f, 0.015f).En(0f, 0f, 0f).Con(T(255, 126, 44)).Torno(18, 0.14f, 0.04f, 0.095f, 0.24f).Con(Pal.Crema).Torno(18, 0.096f, 0.24f, 0.066f, 0.37f).Con(T(255, 126, 44)).Torno(18, 0.066f, 0.37f, 0.03f, 0.55f, 0f, 0.56f); }
        public static Masa Vaso(Tono t) { return new Masa().Con(t.Sombra(0.1f)).Torno(20, 0f, 0f, 0.055f, 0f).Con(t).Torno(20, 0.055f, 0f, 0.083f, 0.19f).Con(Pal.Crema).Torno(20, 0.083f, 0.19f, 0.090f, 0.197f, 0.083f, 0.204f, 0.076f, 0.197f).Con(t.Sombra(0.25f)).Torno(20, 0.076f, 0.197f, 0.070f, 0.15f).Con(T(230, 164, 60), 0.25f).Torno(20, 0.071f, 0.158f, 0f, 0.158f); }
        /// <summary>Jarra de vidrio: el fondo en y = 0 y la boca en y = 0.30. Lo de adentro va aparte.</summary>
        public static Masa Jarra() { return new Masa().Con(T(236, 230, 226, 44), 0.35f).Torno(24, 0f, 0.012f, 0.10f, 0.012f, 0.105f, 0.03f, 0.105f, 0.29f).Con(T(255, 250, 240, 190), 0.5f).Torno(24, 0.105f, 0.285f, 0.112f, 0.295f, 0.105f, 0.305f, 0.096f, 0.297f).En(0.10f, 0.155f, 0f, 90f, 0f, 0f).Con(T(246, 240, 232, 170), 0.4f).Rosca(0.075f, 0.016f, 24, 360f); }
        public static Masa Trago() { return new Masa().Con(T(255, 166, 34), 0.55f).Torno(24, 0f, 0f, 0.092f, 0f, 0.092f, 1f).Con(Pal.Crema, 0.5f).Torno(24, 0.092f, 1f, 0.092f, 1.10f, 0f, 1.12f); }
        public static Masa Empanada() { Masa m = new Masa().Con(T(240, 178, 88)).En(0f, 0.045f, 0f).Bola(0.135f, 0.05f, 0.075f).Con(T(214, 138, 62)); for (int i = 0; i < 9; i++) { float a = Mathf.PI * (0.06f + 0.88f * i / 8f); m.En(Mathf.Cos(a) * 0.135f, 0.028f, -Mathf.Sin(a) * 0.078f).Bola(0.026f, 0.02f, 0.024f, 6); } return m.Con(T(186, 104, 44)).En(-0.03f, 0.092f, 0f).Bola(0.02f, 0.006f, 0.012f, 5).En(0.05f, 0.088f, 0.015f).Bola(0.014f, 0.006f, 0.01f, 5); }

        public enum Forma { Abierta, Indice, Puno, Garra }
        /// <summary>
        /// Mano suelta con su brazo, para lo que se ve en primera persona. El origen es la punta de los dedos (o el nudillo del puño), los dedos apuntan a +Z, el dorso a +Y y el brazo se va hacia -Z.
        /// </summary>
        public static Masa ManoSuelta(Tono piel, Tono manga, Forma f, float e = 1f, float brazo = 0.9f, bool izquierda = false)
        {
            Masa m = new Masa(); float s = izquierda ? -1f : 1f; Tono os = piel.Sombra(0.10f); Func<float, float, float, Vector3> P = (x, y, z) => new Vector3(x * s, y, z) * e; float zp = f == Forma.Puno ? -0.055f : f == Forma.Indice ? -0.185f : -0.155f;
            m.Con(piel).En(0f, 0f, zp * e).Bola(0.062f * e, 0.036f * e, 0.062f * e).En(0f, 0f, 0f);
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 0.030f, l = i == 0 || i == 3 ? 0.075f : 0.095f; if (f == Forma.Indice && i != 0 || f == Forma.Puno) { m.Con(i % 2 == 0 ? piel : os).Tubo(P(x, 0.010f, zp + 0.045f), P(x, -0.026f, zp + 0.052f), 0.019f * e, 0.018f * e).Tubo(P(x, -0.026f, zp + 0.052f), P(x, -0.036f, zp + 0.012f), 0.018f * e, 0.016f * e); continue; }
                if (f == Forma.Indice) { m.Con(piel).Tubo(P(0f, 0.004f, zp + 0.045f), P(0f, 0f, -0.018f), 0.021f * e, 0.017f * e).Con(piel.Luz(0.45f)).En(0f, 0.013f * e, -0.012f * e).Bola(0.011f * e, 0.006f * e, 0.013f * e, 6).En(0f, 0f, 0f); continue; }
                float baja = f == Forma.Garra ? -0.035f : -0.004f; m.Con(i % 2 == 0 ? piel : os).Tubo(P(x, 0f, zp + 0.045f), P(x * 1.25f, f == Forma.Garra ? 0.012f : 0.004f, zp + 0.045f + l * 0.55f), 0.018f * e, 0.017f * e).Tubo(P(x * 1.25f, f == Forma.Garra ? 0.012f : 0.004f, zp + 0.045f + l * 0.55f), P(x * 1.35f, baja, zp + 0.045f + l), 0.017f * e, 0.014f * e);
            }
            m.Con(piel).Tubo(P(-0.045f, 0f, zp - 0.01f), P(-0.088f, -0.004f, zp + 0.045f), 0.021f * e, 0.016f * e); m.Con(piel).Tubo(P(0f, 0f, zp - 0.04f), P(0f, 0f, zp - 0.10f), 0.040f * e, 0.042f * e); if (brazo > 0f) m.Con(manga).Tubo(P(0f, 0f, zp - 0.11f), P(0f, 0f, zp - 0.11f - brazo), 0.056f * e, (brazo < 0.3f ? 0.060f : 0.085f) * e, 14).Con(manga.Luz(0.18f)).En(0f, 0f, (zp - 0.115f) * e, 90f).Rosca(0.050f * e, 0.017f * e); return m;
        }
        public static float Pulso(float t, float dura) { return t < dura ? Mathf.Sin(t / dura * Mathf.PI) : 0f; }
    }
}
