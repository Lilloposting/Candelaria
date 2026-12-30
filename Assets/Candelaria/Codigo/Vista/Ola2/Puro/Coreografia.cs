using System;
using System.Collections.Generic;

namespace Cande.Vista.Ola2
{
    /// <summary>Cómo está un cuerpo en un instante de la salida.</summary>
    public struct PasoSalida { public V3 Pos, Vel; public float Rumbo, TPose; public Estado Pose; public bool Afuera; }

    /// <summary>Uno de los que sale. Meta = donde lo dejó la sala: ahí termina parado, así no salta al empezar la noche.</summary>
    public sealed class QuienSale { public int Id; public float Curadera; public V3 Meta; public string Frase = ""; internal float Sale, Llega, Fase, Largo; internal readonly V2[] Curva = new V2[Puntos]; internal readonly float[] Metros = new float[Puntos]; internal const int Puntos = 40; }

    /// <summary>Algo que pasa una vez. Quien: id de entidad, Coreografia.Guardia, Coreografia.Wajeado o 0.</summary>
    public struct Momento { public float T; public string Que, Txt; public int Quien; public V3 Pos; }

    /// <summary>
    /// La salida de Candelaria: 9,5 s con los monitos saliendo por la puerta, cada uno tambaleándose según su curadera, uno que se cae y otro que lo para.
    /// Todo es función del tiempo y de la semilla de la run: cada computador muestra exactamente lo mismo sin mandar nada por la red. C# puro.
    /// Ejes locales: "lado" hacia la derecha de quien sale, "afuera" alejándose de la fachada.
    /// </summary>
    public sealed class Coreografia
    {
        public const float Dura = 9.5f, TCaida = 3.35f, TAyuda = 4.45f, TParada = 5.35f, TTitulo = 6.3f; public const int Guardia = -1, Wajeado = -2;
        public readonly List<QuienSale> Gente; public readonly List<Momento> Momentos = new List<Momento>(); public readonly QuienSale Cae, Ayuda;
        public readonly V3 PosGuardia, PosWajeado, PosCaida; public readonly float RumboGuardia, RumboWajeado, Rumbo; readonly V2 puerta, fuera, lado; readonly Func<float, float, float> suelo; V2 caida, alLado;
        // por dónde se pierde cada uno antes de volver con el grupo: lado, afuera
        static readonly float[] Vueltas = { -2.6f, 4.6f, 2.5f, 5.2f, -0.9f, 3.7f, 3.3f, 5.0f, -3.3f, 5.0f, 1.9f, 5.7f, -1.9f, 3.9f, 2.9f, 5.9f };

        public Coreografia(List<QuienSale> gente, V2 puerta, float rumbo, int semilla, Func<float, float, float> suelo)
        {
            Gente = gente; this.puerta = puerta; Rumbo = rumbo; fuera = Mate.Dir(rumbo); lado = fuera.Derecha; this.suelo = suelo; Azar az = new Azar(semilla ^ 0x51DA); int n = gente.Count;
            PosGuardia = En(-3.35f, 2.15f); RumboGuardia = rumbo + 0.75f; PosWajeado = En(3.75f, 3.3f); RumboWajeado = rumbo - 0.5f; caida = Plano(0.95f, 4.15f); PosCaida = En(caida); alLado = caida + lado * -0.85f + fuera * 0.1f;
            // se cae el más curado y lo para el menos curado que venga con él
            QuienSale peor = null, mejor = null; foreach (QuienSale q in gente) if (peor == null || q.Curadera > peor.Curadera) peor = q; foreach (QuienSale q in gente) if (q != peor && (mejor == null || q.Curadera < mejor.Curadera)) mejor = q; Cae = peor; Ayuda = mejor;
            List<QuienSale> orden = new List<QuienSale>(gente); az.Barajar(orden); if (peor != null) { orden.Remove(peor); orden.Insert(Math.Min(1, orden.Count), peor); } if (mejor != null) { orden.Remove(mejor); orden.Insert(Math.Min(2, orden.Count), mejor); }
            float cada = n > 1 ? Math.Min(0.5f, 2.5f / (n - 1)) : 0f;
            for (int i = 0; i < orden.Count; i++)
            {
                QuienSale q = orden[i]; q.Sale = 0.5f + i * cada; q.Fase = az.Entre(0f, 6.28f); float l0 = i % 2 == 0 ? -0.62f : 0.62f; int v = (i % 8) * 2;
                V2 p0 = Plano(l0, -1.1f), p1 = Plano(l0 * 1.2f, 0.7f), p2 = q == Cae ? caida : q == Ayuda ? alLado : Plano(Vueltas[v] + az.Entre(-0.25f, 0.25f), Vueltas[v + 1]), p3 = q.Meta.XZ; Trazar(q, p0, p1, p2, p3); q.Llega = Math.Min(6.75f, q.Sale + q.Largo / az.Entre(1.55f, 1.95f));
            }
            Libreto(az, orden);
        }
        V2 Plano(float l, float f) { return puerta + lado * l + fuera * f; }
        V3 En(float l, float f) { return En(Plano(l, f)); }
        // la altura se promedia alrededor: bajar la cuneta no da un salto
        V3 En(V2 p) { if (suelo == null) return p.Con(0f); const float d = 0.22f; return p.Con((suelo(p.X, p.Z) * 2f + suelo(p.X + d, p.Z) + suelo(p.X - d, p.Z) + suelo(p.X, p.Z + d) + suelo(p.X, p.Z - d)) / 6f); }
        /// <summary>Punto del mundo desde los ejes de la puerta.</summary>
        public V3 Local(float l, float alto, float f) { V3 p = En(l, 1f); V2 q = Plano(l, f); return new V3(q.X, p.Y + alto, q.Z); }

        static void Trazar(QuienSale q, V2 a, V2 b, V2 c, V2 d)
        {
            q.Largo = 0f; for (int i = 0; i < QuienSale.Puntos; i++)
            {
                float t = i / (float)(QuienSale.Puntos - 1) * 3f; int k = Math.Min(2, (int)t); t -= k; V2 p0 = k == 0 ? a : k == 1 ? a : b, p1 = k == 0 ? a : k == 1 ? b : c, p2 = k == 0 ? b : k == 1 ? c : d, p3 = k == 0 ? c : d;
                float t2 = t * t, t3 = t2 * t; q.Curva[i] = (p1 * 2f + (p2 - p0) * t + (p0 * 2f - p1 * 5f + p2 * 4f - p3) * t2 + (p1 * 3f - p0 - p2 * 3f + p3) * t3) * 0.5f; if (i > 0) q.Largo += V2.Dist(q.Curva[i], q.Curva[i - 1]); q.Metros[i] = q.Largo;
            }
        }
        static V2 Punto(QuienSale q, float metros) { metros = Mate.Limitar(metros, 0f, q.Largo); int i = 1; while (i < QuienSale.Puntos - 1 && q.Metros[i] < metros) i++; float a = q.Metros[i - 1], l = q.Metros[i] - a; return V2.Mezcla(q.Curva[i - 1], q.Curva[i], l > 1e-4f ? (metros - a) / l : 0f); }
        static float MetrosEn(QuienSale q, V2 p) { float md = 1e9f, r = 0f; for (int i = 0; i < QuienSale.Puntos; i++) { float d = V2.Dist2(q.Curva[i], p); if (d < md) { md = d; r = q.Metros[i]; } } return r; }

        /// <summary>Cuántos metros lleva caminados: parejo y frenando al llegar. El que se cae y el que ayuda se detienen en el medio.</summary>
        float Avance(QuienSale q, float t)
        {
            if (t <= q.Sale) return 0f; if (q == Cae || q == Ayuda && Cae != null)
            {
                float medio = MetrosEn(q, q == Cae ? caida : alLado), hasta = q == Cae ? TCaida : TAyuda - 0.15f, sigue = q == Cae ? TParada + 0.35f : TParada + 0.15f; if (t < hasta) return medio * Mate.Uno((t - q.Sale) / Math.Max(0.4f, hasta - q.Sale)); if (t < sigue) return medio; return medio + (q.Largo - medio) * Mate.Suave((t - sigue) / 1.4f);
            }
            float k = Mate.Uno((t - q.Sale) / Math.Max(0.5f, q.Llega - q.Sale)); return q.Largo * (k < 0.8f ? k * 1.09f : 1f - (1f - k) * (1f - k) * 3.2f);
        }
        float Fin(QuienSale q) { return q == Cae ? TParada + 1.75f : q == Ayuda ? TParada + 1.55f : q.Llega; }
        V2 Donde(QuienSale q, float t)
        {
            float m = Avance(q, t), k = Movimiento.Tambaleo(q.Curadera); V2 p = Punto(q, m); float s = t + q.Fase;
            // se va de lado: la misma mezcla de ondas del movimiento de verdad; empieza al pasar la puerta y se apaga al llegar
            float ola = Mate.Sen(s * 1.5f) * 0.62f + Mate.Sen(s * 3.4f + 1f) * 0.3f, abre = Mate.Uno((m - 1.6f) / 1.5f), cierra = Mate.Uno((q.Largo - m) / 1.6f), centro = q == Cae || q == Ayuda ? Mate.Uno(Math.Abs(m - MetrosEn(q, q == Cae ? caida : alLado)) / 1.2f) : 1f;
            p = p + lado * (ola * k * 0.75f * abre * cierra * centro) + fuera * (Mate.Sen(s * 2.7f) * k * 0.2f * abre * cierra * centro);
            float quieto = Mate.Uno((t - Fin(q)) / 0.6f) * Mate.Uno((Dura - 0.3f - t) / 1.2f); if (quieto > 0f) p = p + lado * (Mate.Sen(s * 1.25f) * 0.13f * k * quieto) + fuera * (Mate.Sen(s * 0.95f + 1f) * 0.1f * k * quieto); return p;
        }
        /// <summary>Donde, pero sin pasar por encima de los demás: a menos de 85 cm se empujan.</summary>
        V2 Libre(QuienSale q, float t)
        {
            V2 p = Donde(q, t), e = new V2(0, 0); if (t <= q.Sale) return p; for (int i = 0; i < Gente.Count; i++) { QuienSale o = Gente[i]; if (o == q || t <= o.Sale) continue; V2 v = p - Donde(o, t); float l = v.Largo; if (l < 0.85f) e = e + v * (1f / Math.Max(0.6f, l) * (0.85f - l) * 0.34f * Mate.Uno((t - Math.Max(q.Sale, o.Sale)) * 2f)); }
            if (q == Cae || q == Ayuda) e = e * (1f - Mate.Suave((t - TCaida + 0.7f) / 0.6f) * (1f - Mate.Suave((t - TParada - 0.4f) / 0.8f)));
            return p + e;
        }
        public PasoSalida Paso(QuienSale q, float t)
        {
            PasoSalida r = new PasoSalida { Pose = Estado.DePie, TPose = t, Afuera = t > q.Sale - 0.05f }; const float d = 0.05f; V2 a = Libre(q, t - d), b = Libre(q, t + d), p = Libre(q, t), v = (b - a) * (0.5f / d);
            r.Pos = En(p); r.Vel = v.Con(0f); V2 ancho = Donde(q, t + 0.22f) - Donde(q, t - 0.22f); float r0 = ancho.Largo > 0.12f ? Mate.Rumbo(ancho) : Rumbo;
            if (q == Ayuda && Cae != null && t > TAyuda - 0.5f && t < TParada + 0.35f) r0 = Mate.MezclaAngulo(r0, Mate.Rumbo(caida - alLado), Mate.Uno((t - TAyuda + 0.5f) * 3f)); r.Rumbo = Mate.MezclaAngulo(r0, Rumbo, Mate.Suave((t - Fin(q) + 0.55f) / 0.6f));
            if (q == Cae)
            {
                float c = t - TCaida; if (c >= 0f && t < TParada) { V2 al = fuera * 0.75f + lado * 0.2f; r.Pose = Estado.Flop; r.TPose = c; r.Pos = En(caida + al * (1f - (float)Math.Exp(-c * 4f))); r.Vel = (al * (4f * (float)Math.Exp(-c * 4f))).Con(0f); r.Rumbo = Rumbo; }
                else if (t >= TParada) { V2 al = fuera * 0.75f + lado * 0.2f; r.Pos = En(p + al * (1f - Mate.Suave((t - TParada) / 1.6f))); r.TPose = t - TParada; if (t < TParada + 0.35f) { r.Vel = new V3(0, 0, 0); r.Rumbo = Rumbo; } }
            }
            return r;
        }

        // ---------- libreto ----------
        void Pasa(float t, string que, int quien, string txt, V3 pos) { Momentos.Add(new Momento { T = t, Que = que, Quien = quien, Txt = txt, Pos = pos }); }
        void Libreto(Azar az, List<QuienSale> orden)
        {
            V3 p = Local(0f, 1.5f, 0.4f); Pasa(0.12f, "sonido", 0, "reja_abre", p); Pasa(0.2f, "sonido", 0, "cumbia", p); Pasa(0.35f, "efecto", 0, "humo", Local(0f, 0.4f, 0.8f));
            Pasa(1.15f, "gesto", Guardia, "Usar", PosGuardia); Pasa(1.35f, "decir", Guardia, az.Uno(new[] { "Las cuatro y siete. Buenas noches, jóvenes", "4:07. El vaso, joven", "Las cuatro y siete. Ya fue, cabros" }), PosGuardia);
            Pasa(TCaida, "sonido", 0, "tropiezo", PosCaida); Pasa(TCaida + 0.12f, "sonido", 0, "caida", PosCaida); Pasa(TCaida + 0.12f, "efecto", 0, "polvo", PosCaida); Pasa(TCaida + 0.3f, "efecto", 0, "estrellas", PosCaida + new V3(0, 0.6f, 0)); Pasa(TCaida + 0.4f, "sonido", 0, "risa", PosCaida);
            Pasa(3.95f, "gesto", Wajeado, "Saludar", PosWajeado); Pasa(4.0f, "decir", Wajeado, az.Uno(new[] { "Estoy bien. Estoy impecable", "¿Ya cerraron?", "Vayan ustedes, yo los alcanzo" }), PosWajeado); Pasa(7.4f, "gesto", Wajeado, "Saludar", PosWajeado); Pasa(7.0f, "gesto", Guardia, "Usar", PosGuardia);
            if (Ayuda != null) { Pasa(TAyuda + 0.1f, "gesto", Ayuda.Id, "Recoger", PosCaida); Pasa(TAyuda + 0.15f, "decir", Ayuda.Id, az.Uno(new[] { "Arriba, arriba, arriba", "Párate, weón, párate", "Ya, dame la mano" }), PosCaida); Pasa(TParada - 0.1f, "gesto", Ayuda.Id, "Empujar", PosCaida); }
            if (Cae != null) Pasa(TParada + 0.35f, "decir", Cae.Id, az.Uno(new[] { "No me caí, me senté", "Vengo bien, vengo bien", "Fue el piso" }), PosCaida); int dicen = 0;
            for (int i = 0; i < orden.Count; i++) { QuienSale q = orden[i]; if (q == Cae || q == Ayuda) continue; if (i % 2 == 0) Pasa(TCaida + 0.55f + i * 0.07f, "gesto", q.Id, "Reir", PosCaida); if (q.Frase != "" && dicen < 2) { Pasa(dicen == 0 ? 2.35f : 6.9f, "decir", q.Id, q.Frase, PosCaida); dicen++; } }
            Momentos.Sort((x, y) => x.T.CompareTo(y.T));
        }

        // ---------- cámara: tres tomas ----------
        /// <summary>0: la puerta y el letrero. 1: de cerca, el que se cae. 2: la foto del grupo; la vereda queda abajo para el objetivo.</summary>
        public static int Toma(float t) { return t < 2.75f ? 0 : t < 5.95f ? 1 : 2; }
        public void Camara(float t, out V3 pos, out V3 mira, out float fov)
        {
            float mano = 0.02f, x = Mate.Sen(t * 1.9f) * mano, y = Mate.Sen(t * 2.6f + 1f) * mano; switch (Toma(t))
            {
                case 0: { float k = Mate.Suave(t / 1.5f), l = Mate.Suave(t / 2.9f); pos = Local(Mate.Mezcla(-3.4f, -2.5f, l) + x, Mate.Mezcla(1.0f, 1.35f, l) + y, Mate.Mezcla(11.6f, 9.6f, l)); mira = Local(0.1f, Mate.Mezcla(5.6f, 1.55f, k), 0.8f); fov = Mate.Mezcla(58f, 46f, k); break; }
                case 1: { float k = Mate.Uno((t - 2.75f) / 3.2f), golpe = t > TCaida + 0.1f ? (float)Math.Exp(-(t - TCaida - 0.1f) * 6f) * Mate.Sen((t - TCaida) * 55f) * 0.05f : 0f; pos = Local(-1.9f + k * 0.5f + x, 0.8f + y + golpe, 8.2f - k * 0.5f); mira = Local(1.35f, 0.92f + golpe, 3.9f); fov = Mate.Mezcla(43f, 37f, Mate.Suave(k)); break; }
                default: { float k = Mate.Suave((t - 5.95f) / 3.4f); pos = Local(Mate.Mezcla(1.3f, 0.25f, k) + x, Mate.Mezcla(1.5f, 2.3f, k) + y, Mate.Mezcla(8.6f, 9.9f, k)); mira = Local(0f, Mate.Mezcla(0.95f, 0.62f, k), 2.6f); fov = Mate.Mezcla(43f, 46f, k); break; }
            }
        }
    }
}
