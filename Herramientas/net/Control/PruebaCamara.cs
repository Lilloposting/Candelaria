using System;
using System.Collections.Generic;
using System.IO;
using Cande.Puro;

namespace Cande.Pruebas
{
    /// <summary>La cámara no atraviesa, no tirita, no se mete en el monito y respeta sus topes. Todo con la misma Orbita que usa el juego.</summary>
    static class PruebaCamara
    {
        const float Dt = 1f / 60f; static readonly V3 nada = new V3(0, 0, 0);
        static Mirado En(V3 p, Estado e = Estado.DePie, float rumbo = 0f, float rapidez = 0f) { return new Mirado { Pos = p, Pose = e, Rumbo = rumbo, Rapidez = rapidez }; }
        static void Quieta(Orbita o, in Mirado m, IMundo w, float s) { for (int i = 0; i < s / Dt; i++) o.Paso(Dt, m, w, 62f, nada, 0f); }
        static float Azar(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

        /// <summary>Lo que siempre tiene que ser verdad: fuera de los muros, sobre el suelo, a la vista del monito y sin meterse en su cuerpo.</summary>
        static void Sana(Orbita o, in Mirado m, MundoCajas w, string donde)
        {
            Ver.Si(!float.IsNaN(o.Ojo.X + o.Ojo.Y + o.Ojo.Z + o.Campo), "número roto " + donde); Ver.Si(!Corta(o, w), "cámara metida en un muro " + donde + ": ojo " + o.Ojo + " monito " + m.Pos + " g " + o.Guinada + " c " + o.Cabeceo + " brazo " + o.Brazo + " foco " + o.Foco); Ver.Si(o.Ojo.Y > w.Suelo(o.Ojo.X, o.Ojo.Z, m.Pos.Y) + 0.12f, "bajo el suelo " + donde + " " + o.Ojo);
            Ver.Si(w.Ve(o.Foco + new V3(0, 1.2f, 0), o.Ojo) || w.Ve(o.Foco + new V3(0, 1.75f, 0), o.Ojo) || w.Ve(m.Pos + new V3(0, 1.5f, 0), o.Ojo), "hay un muro entre la cámara y el monito " + donde + ": ojo " + o.Ojo + " foco " + o.Foco);
        }
        /// <summary>El ojo o una esquina del plano cercano (0,1 m, pantalla 21:9) cayó dentro de algo: se vería el muro por dentro. Rozar un canto con 2 cm no se nota.</summary>
        static bool Corta(Orbita o, MundoCajas w)
        {
            if (w.Metida(o.Ojo, 0.01f)) return true; V3 f = Orbita.Frente(o.Guinada, o.Cabeceo), d = Mate.Dir(o.Guinada).Derecha.Con(0f), u = new V3(f.Y * d.Z - f.Z * d.Y, f.Z * d.X - f.X * d.Z, f.X * d.Y - f.Y * d.X); float h = 0.1f * (float)Math.Tan(o.Campo * 0.5f * Mate.PI / 180f), a = h * 2.37f;
            for (int i = 0; i < 4; i++) if (w.Metida(o.Ojo + f * 0.1f + d * (i < 2 ? a : -a) + u * (i % 2 == 0 ? h : -h), -0.025f)) return true; return false;
        }
        static float Afuera(Orbita o, V3 p, float alto) { return o.Ojo.Y > p.Y + alto ? 9f : (o.Ojo.XZ - p.XZ).Largo; }

        static MundoCajas Barrio()
        {
            MundoCajas w = new MundoCajas(); System.Random r = new System.Random(4);
            for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++) { if (i == 0 && j == 0) continue; float x = i * 9f + Azar(r, -1.5f, 1.5f), z = j * 9f + Azar(r, -1.5f, 1.5f), a = Azar(r, 1f, 3.9f), b = Azar(r, 1f, 3.9f), h = r.Next(4) == 0 ? 1.4f : r.Next(3) == 0 ? 2.2f : 6f; w.Con(x - a, -3f, z - b, x + a, h, z + b); }
            w.Con(-8f, 2.6f, -8f, 8f, 3f, -4f); w.Con(-4f, 0f, 2.5f, -3.7f, 6f, 9f); w.Con(-2.4f, 0f, 2.5f, -2.1f, 6f, 9f); return w;     // un techo bajo y un pasadizo de 1,3 m
        }
        [Prueba] static void NoAtraviesaNada()
        {
            MundoCajas w = Barrio(); System.Random r = new System.Random(11); float cerca = 9f; string peor = "";
            for (int vuelta = 0; vuelta < 60; vuelta++)
            {
                Orbita o = new Orbita(); V3 p = nada; float rumbo = 0f, gd = 0f, gc = 0f, vy = 0f; Choque c;
                for (int i = 0; i < 1500; i++)
                {
                    float dt = Azar(r, 0.004f, 0.034f); if (i % 40 == 0) { rumbo = Azar(r, -3f, 3f); gd = Azar(r, -220f, 220f); gc = Azar(r, -90f, 90f); }
                    if (p.Y <= w.Suelo(p.X, p.Z, p.Y) + 0.001f && r.Next(90) == 0) vy = 6.6f; vy -= 18f * dt; p = w.Mover(p, Mate.Dir(rumbo).Con(0f) * (5.9f * dt), 0.38f, 1.75f, out c); float s = w.Suelo(p.X, p.Z, p.Y); p.Y = Math.Max(s, p.Y + vy * dt); if (p.Y <= s) vy = 0f; p.X = Mate.Limitar(p.X, -40f, 40f); p.Z = Mate.Limitar(p.Z, -40f, 40f);
                    o.Girar(gd * dt, gc * dt); Mirado m = En(p, vy != 0f ? Estado.Aire : Estado.DePie, rumbo, 5.9f); o.Paso(dt, m, w, 62f, nada, 0f); Sana(o, m, w, "vuelta " + vuelta + " cuadro " + i); bool techito = Math.Abs(p.X) < 9f && p.Z > -9f && p.Z < -3f; float a = Afuera(o, p, 1.75f); if (!techito && a < cerca) { cerca = a; peor = "vuelta " + vuelta + " cuadro " + i + " ojo " + o.Ojo + " monito " + p; }
                }
            }
            Ver.Si(cerca > 0.4f, "se metió al cuerpo: llegó a " + cerca + " m del eje, " + peor);
        }
        [Prueba] static void EnUnRincon()
        {
            // espalda y los dos lados contra el muro: no queda más que mirar por arriba de la cabeza
            MundoCajas w = new MundoCajas().Con(-3f, 0f, -3f, 3f, 5f, -0.4f).Con(0.4f, 0f, -3f, 3f, 5f, 3f).Con(-3f, 0f, -3f, -0.4f, 5f, 3f); Orbita o = new Orbita(); Mirado m = En(nada); Quieta(o, m, w, 2f); Sana(o, m, w, "rincón"); Ver.Si(Afuera(o, m.Pos, 1.75f) > 0.6f, "metida en el monito: " + o.Ojo);
            for (float g = -180f; g < 180f; g += 7f) { o.Girar(7f, 0f); Quieta(o, m, w, 0.5f); Sana(o, m, w, "rincón girando " + g); Ver.Si(Afuera(o, m.Pos, 1.75f) > 0.55f, "metida en el monito a los " + g + " grados: " + o.Ojo); }
        }
        [Prueba] static void TechoBajo() { MundoCajas w = new MundoCajas().Con(-9f, 2.4f, -9f, 9f, 3f, 9f); Orbita o = new Orbita(); Mirado m = En(nada); for (int c = -8; c < 9; c++) { o.Girar(20f, c * 3f); Quieta(o, m, w, 0.4f); Sana(o, m, w, "techo bajo " + c); Ver.Si(o.Ojo.Y < 2.3f, "asoma por el techo " + o.Ojo); } }
        [Prueba] static void MirarParaArribaNoCruzaElSuelo() { MundoCajas w = new MundoCajas(); Orbita o = new Orbita(); Mirado m = En(nada); Quieta(o, m, w, 0.5f); o.Girar(0f, -500f); Quieta(o, m, w, 1f); Ver.Cerca(o.Cabeceo * 180f / Mate.PI, -48f, 0.1f, "tope de arriba"); Sana(o, m, w, "mirando arriba"); o.Girar(0f, 900f); Quieta(o, m, w, 1f); Ver.Cerca(o.Cabeceo * 180f / Mate.PI, 72f, 0.1f, "tope de abajo"); Sana(o, m, w, "mirando abajo"); }

        // ---------- que no maree ----------
        [Prueba] static void ElMonitoNoTiritaEnPantalla()
        {
            // corre parejo con cuadros disparejos: visto desde la cámara tiene que quedarse clavado
            MundoCajas w = new MundoCajas(); System.Random r = new System.Random(3); Orbita o = new Orbita(); V3 p = nada, rel = nada; float peor = 0f;
            for (int i = 0; i < 1200; i++) { float dt = Azar(r, 0.004f, 0.034f); p = p + new V3(3.1f, 0f, 5f) * dt; o.Paso(dt, En(p, Estado.DePie, 0.5f, 5.9f), w, 62f, nada, 0f); V3 d = o.Ojo - p; if (i > 400) peor = Math.Max(peor, V3.Dist(d, rel)); rel = d; }
            Ver.Si(peor < 0.002f, "tirita " + peor * 1000f + " mm por cuadro"); Ver.Si(V3.Dist(o.Foco, p) < 0.5f, "se queda atrás " + V3.Dist(o.Foco, p));
        }
        [Prueba] static void PasandoJuntoAUnMuroNoTirita()
        {
            // camina a lo largo de un muro chueco con la cámara topando en él
            MundoCajas w = new MundoCajas(); for (int i = 0; i < 160; i++) w.Con(-3f - 0.0f, 0f, i * 0.5f, -1.2f - 0.4f * Mate.Sen(i * 0.05f), 5f, i * 0.5f + 0.5f); Orbita o = new Orbita(); V3 p = new V3(0f, 0f, 2f); o.Paso(Dt, En(p, Estado.DePie, 1.2f), w, 62f, nada, 0f); float antes = 0f, av = 0f; int vueltas = 0; float peor = 0f;
            for (int i = 0; i < 1100; i++) { p = p + new V3(0f, 0f, 3.2f * Dt); o.Paso(Dt, En(p, Estado.DePie, 1.2f, 3.2f), w, 62f, nada, 0f); float v = o.Brazo - antes; if (i > 120) { if (v * av < 0f && Math.Abs(v - av) > 0.012f) vueltas++; peor = Math.Max(peor, Math.Abs(v)); } av = v; antes = o.Brazo; }
            Ver.Si(vueltas < 4, "va y vuelve " + vueltas + " veces"); Ver.Si(peor < 0.2f, "pega un tirón de " + peor + " m");
        }
        [Prueba] static void SeAcortaAlTiroYVuelveDeAPoco()
        {
            MundoCajas w = new MundoCajas(), con = new MundoCajas().Con(-9f, 0f, -2f, 9f, 5f, -1.5f); Orbita o = new Orbita(); Mirado m = En(nada); Quieta(o, m, w, 2f); float largo = o.Brazo; o.Paso(Dt, m, con, 62f, nada, 0f); Sana(o, m, con, "aparece un muro"); Ver.Si(o.Brazo < 1.6f, "se acorta en el mismo cuadro " + o.Brazo);
            Quieta(o, m, con, 1f); float corto = o.Brazo, antes = corto, peor = 0f, t = 0f; while (o.Brazo < largo * 0.95f && t < 4f) { o.Paso(Dt, m, w, 62f, nada, 0f); peor = Math.Max(peor, o.Brazo - antes); antes = o.Brazo; t += Dt; } Ver.Si(t > 0.5f && t < 2.2f, "vuelve en " + t + " s"); Ver.Si(peor < 0.12f, "vuelve a tirones " + peor);
        }
        [Prueba] static void SeAcercaEnCallejones()
        {
            Mirado m = En(new V3(0f, 0f, 20f)); Orbita a = new Orbita(), b = new Orbita(); Quieta(a, m, new MundoCajas(), 3f); Quieta(b, m, new MundoCajas().Con(-4f, 0f, 0f, -1.1f, 6f, 40f).Con(1.1f, 0f, 0f, 4f, 6f, 40f), 3f); Ver.Si(b.Brazo < a.Brazo * 0.9f && b.Brazo > 1.6f, "calle " + a.Brazo + ", callejón " + b.Brazo);
        }
        [Prueba] static void DaLoMismoCuantosCuadros()
        {
            V3[] fin = new V3[2]; float[] campo = new float[2], tasa = { 30f, 144f }; for (int k = 0; k < 2; k++) { Orbita o = new Orbita(); V3 p = nada; MundoCajas w = new MundoCajas(); float dt = 1f / tasa[k]; int n = (int)(3f * tasa[k]); for (int i = 0; i < n; i++) { p = p + new V3(0f, 0f, 5.9f * dt); o.Girar(30f * dt, 0f); o.Paso(dt, En(p, Estado.DePie, 0f, 5.9f), w, 62f, nada, 0f); } fin[k] = o.Ojo - p; campo[k] = o.Campo; }
            Ver.Si(V3.Dist(fin[0], fin[1]) < 0.05f, "a 30 queda en " + fin[0] + " y a 144 en " + fin[1]); Ver.Cerca(campo[0], campo[1], 0.2f, "campo de visión"); Ver.Si(campo[0] > 66f && campo[0] < 69f, "corriendo se abre " + campo[0]);
        }
        [Prueba] static void SaltarNoSacudeLaCamara()
        {
            MundoCajas w = new MundoCajas(); Orbita o = new Orbita(); Mirado m = En(nada); Quieta(o, m, w, 1f); float y0 = o.Ojo.Y, max = 0f, vy = 6.6f, y = 0f, topa = 0f; for (int i = 0; i < 60 && y >= 0f; i++) { vy -= 18f * Dt; y += vy * Dt; topa = Math.Max(topa, y); o.Paso(Dt, En(new V3(0f, Math.Max(0f, y), 0f), Estado.Aire), w, 62f, nada, 0f); max = Math.Max(max, o.Ojo.Y - y0); } Ver.Si(topa > 1.1f && max < topa * 0.75f, "salta " + topa + " y la cámara sube " + max);
        }

        // ---------- teletransportes y poses ----------
        [Prueba] static void TeletransporteLejosCortaDetras()
        {
            MundoCajas w = new MundoCajas(); Orbita o = new Orbita(); Quieta(o, En(nada), w, 1f); o.Girar(100f, 20f); Quieta(o, En(nada), w, 0.2f); Mirado m = En(new V3(80f, 0f, 30f), Estado.DePie, 1.5f); o.Paso(Dt, m, w, 62f, nada, 0f); Ver.Si(o.Corto, "corta"); Ver.Cerca(o.Guinada, 1.5f, 0.01f, "queda detrás"); Sana(o, m, w, "recién llegado"); float primero = o.Campo; o.Paso(Dt, m, w, 62f, nada, 0f); Ver.Si(!o.Corto, "corta una sola vez"); Quieta(o, m, w, 1.5f); Ver.Si(primero < 56f && Math.Abs(o.Campo - 62f) < 0.3f, "se asienta: parte en " + primero + " y termina en " + o.Campo);
        }
        [Prueba] static void TeletransporteCercaLlegaVolando()
        {
            MundoCajas w = new MundoCajas(); Orbita o = new Orbita(); Quieta(o, En(nada), w, 1f); o.Girar(40f, 0f); Quieta(o, En(nada), w, 1f); float g = o.Guinada; Mirado m = En(new V3(6f, 0f, 5f), Estado.DePie, 2f); float t = 0f; V3 antes = o.Ojo; float peor = 0f; while (V3.Dist(o.Foco, m.Pos) > 0.05f && t < 3f) { o.Paso(Dt, m, w, 62f, nada, 0f); Ver.Si(!o.Corto, "no corta"); peor = Math.Max(peor, V3.Dist(o.Ojo, antes)); antes = o.Ojo; t += Dt; } Ver.Si(t > 0.2f && t < 1.2f, "llega en " + t); Ver.Cerca(o.Guinada, g, 0.001f, "sigue mirando para donde mismo"); Ver.Si(peor < 1.3f, "salto de " + peor);
            MundoCajas muro = new MundoCajas().Con(-20f, 0f, 2f, 20f, 6f, 2.5f); o = new Orbita(); Quieta(o, En(nada), muro, 1f); m = En(new V3(0f, 0f, 6f)); o.Paso(Dt, m, muro, 62f, nada, 0f); Ver.Si(o.Corto, "con un muro entremedio, corta"); Sana(o, m, muro, "al otro lado del muro");
        }
        [Prueba] static void EsperaAfueraDeLaCasa()
        {
            MundoCajas w = new MundoCajas().Con(-5f, 0f, 2f, 5f, 5f, 12f); Orbita o = new Orbita(); Mirado m = En(nada); Quieta(o, m, w, 1f); m = En(new V3(0f, 0f, 7f), Estado.Adentro); for (int i = 0; i < 600; i++) { o.Paso(Dt, m, w, 62f, nada, 0f); Ver.Si(!o.Corto && !w.Metida(o.Ojo, 0.14f), "se metió a la casa " + o.Ojo); }
            Ver.Si(Math.Abs(o.Guinada) > 0.1f, "da vueltas despacio"); m = En(nada); o.Paso(Dt, m, w, 62f, nada, 0f); Ver.Si(!o.Corto, "sale por la misma puerta sin cortar");
        }
        [Prueba] static void ElFantasmaVuelaPorDondeQuiera()
        {
            MundoCajas w = Barrio(); System.Random r = new System.Random(5); Orbita o = new Orbita(); V3 p = new V3(0f, 1.5f, 0f), rel = nada; for (int i = 0; i < 4000; i++) { float a = i * 0.004f; p = new V3(30f * Mate.Sen(a), 2f + 1.4f * Mate.Sen(a * 5f), 30f * Mate.Cos(a * 1.3f)); o.Girar(1f, 3f * Mate.Sen(i * 0.02f)); Mirado m = En(p, Estado.Muerto, 0f, 7f); m.Fantasma = true; o.Paso(Dt, m, w, 62f, nada, 0f); V3 d = o.Ojo - p; Ver.Si(o.Ojo.Y > 0.2f, "bajo el suelo"); if (i > 60) Ver.Si(V3.Dist(d, rel) < 0.35f, "pega saltos con los muros: " + V3.Dist(d, rel) + " en " + i); rel = d; }
        }
        [Prueba] static void EnAutoSeAcomodaAtras() { MundoCajas w = new MundoCajas(); Orbita o = new Orbita(); V3 p = nada; Quieta(o, En(p), w, 0.5f); o.Girar(120f, 0f); for (int i = 0; i < 360; i++) { p = p + new V3(12f * Dt, 0f, 0f); o.Paso(Dt, En(p, Estado.EnAuto, 0f, 12f), w, 62f, nada, 0f); } Ver.Cerca(o.Guinada, Mate.PI * 0.5f, 0.12f, "mira para donde va el auto"); Ver.Si(o.Brazo > 5.5f, "más lejos en auto " + o.Brazo); }
        [Prueba] static void EnElSueloSeMiraDesdeArriba()
        {
            foreach (Estado e in new[] { Estado.Caido, Estado.Durmiendo, Estado.Muerto, Estado.Flop, Estado.Cargado, Estado.Sentado }) { MundoCajas w = new MundoCajas(); Orbita o = new Orbita(); Quieta(o, En(nada), w, 0.5f); o.Girar(0f, -90f); Mirado m = En(nada, e); Quieta(o, m, w, 2f); Sana(o, m, w, e.ToString()); Ver.Si(Afuera(o, nada, 1f) > 0.7f, e + " muy encima " + o.Ojo); Ver.Si(e == Estado.Flop || e == Estado.Sentado || o.Cabeceo > -0.02f, e + " mira desde abajo"); }
        }
        [Prueba] static void ElTemblorNoLaSacaDelMundo() { MundoCajas w = new MundoCajas().Con(-9f, 0f, -2f, 9f, 5f, -1.5f); Orbita o = new Orbita(); Mirado m = En(nada); Quieta(o, m, w, 1f); V3 base0 = o.Ojo; float mas = 0f, giro = 0f; for (int i = 0; i < 600; i++) { o.Paso(Dt, m, w, 62f, nada, 1f); mas = Math.Max(mas, V3.Dist(o.Ojo, base0)); giro = Math.Max(giro, Math.Abs(o.MasCabeceo) + Math.Abs(o.Alabeo)); Sana(o, m, w, "temblando"); } Ver.Si(mas > 0.03f && mas < 0.12f, "se mueve " + mas); Ver.Si(giro > 1f && giro < 4.5f, "gira " + giro); o.Paso(Dt, m, w, 62f, nada, 0f); Ver.Cerca(o.Alabeo, 0f, 0f, "sin temblor queda derecha"); }
        [Prueba] static void ElMareoSeApaga() { float m = 0f; for (int i = 0; i < 2000; i++) { V3 a = Orbita.Balanceo(100f, 0f, i * 0.05f), b = Orbita.Balanceo(100f, 1f, i * 0.05f), c = Orbita.Balanceo(14f, 1f, i * 0.05f); Ver.Si(a.Largo == 0f && c.Largo == 0f, "apagado o casi sobrio no se mueve"); m = Math.Max(m, b.Largo); } Ver.Si(m > 2f && m < 5f, "curado al borde se balancea " + m + " grados"); }
        [Prueba] static void AtrapadaAdentroDeAlgoNoRevienta() { MundoCajas w = new MundoCajas().Con(-2f, 0f, -2f, 2f, 4f, 2f); Orbita o = new Orbita(); Mirado m = En(nada, Estado.Sentado); Quieta(o, m, w, 1f); Ver.Si(!float.IsNaN(o.Ojo.X) && V3.Dist(o.Ojo, nada) < 6f && o.Brazo > 1.5f, "sigue mirándolo desde afuera " + o.Ojo); }
        [Prueba] static void TomasDelMenu()
        {
            Lugar l = new MundoPlano().BuscarLugar("candelaria"); V3 a, b, antes = nada; for (int i = 0; i < 9000; i++) { TomasLentas.Frente(l, i * Dt, out a, out b); if (i > 0) Ver.Si(V3.Dist(a, antes) < 0.01f, "se mueve lento"); antes = a; Ver.Si((a.XZ - l.Entrada).Largo > 15f && a.Y > 1.4f, "frente a la disco " + a); }
            for (int i = 0; i < 9000; i++) { TomasLentas.Pista(new V2(0, 0), -50f, i * Dt, out a, out b); Ver.Si(Math.Abs(a.X) < 3f && a.Z > -8.6f && a.Z < -4.4f && a.Y > -48.2f && a.Y < -45.5f, "adentro de la disco " + a); }
        }
    }

    static class PruebaControles
    {
        [Prueba] static void CaminaParaDondeSeMira()
        {
            V2 v = Controles.Mover(0f, 1f, 0f); Ver.Cerca(v.Z, 1f, 1e-4f, "W al norte"); v = Controles.Mover(1f, 0f, 0f); Ver.Cerca(v.X, 1f, 1e-4f, "D al este"); v = Controles.Mover(0f, 1f, Mate.PI * 0.5f); Ver.Cerca(v.X, 1f, 1e-4f, "mirando al este, W va al este"); v = Controles.Mover(1f, 0f, Mate.PI * 0.5f); Ver.Cerca(v.Z, -1f, 1e-4f, "y D al sur");
            Ver.Cerca(Controles.Mover(1f, 1f, 0.7f).Largo, 1f, 1e-4f, "en diagonal no corre más"); Ver.Cerca(Controles.Mover(0.3f, 0f, 2f).Largo, 0.3f, 1e-4f, "palanca a medias, a medias");
        }
        [Prueba] static void PalancaConZonaMuerta() { Ver.Si(Controles.Palanca(0.1f, 0.1f, 0.18f, 1f).Largo == 0f, "centro quieto"); Ver.Cerca(Controles.Palanca(1f, 0f, 0.18f, 1.8f).X, 1f, 1e-4f, "al fondo es 1"); Ver.Si(Controles.Palanca(0.5f, 0f, 0.14f, 1.8f).X < 0.4f, "curva fina"); Ver.Cerca(Controles.Palanca(0.7f, 0.7f, 0.18f, 1f).Largo, 1f, 1e-3f, "esquina"); }
        [Prueba] static void LaRuedaDaLaVuelta() { Ver.Si(Controles.Pasar(3, 1) == 0 && Controles.Pasar(0, -1) == 3 && Controles.Pasar(1, 1) == 2, "0..3 en círculo"); }
        [Prueba] static void LaCasillaSigueALasCosas()
        {
            string[] a = { "celular:pepo", "", "", "" }, b = { "", "", "", "celular:pepo" }; Ver.Si(Controles.Seguir(0, a, b, true) == 3, "lo sacado queda elegido en la mano"); Ver.Si(Controles.Seguir(0, a, b, false) == 0, "si no fui yo, no se mueve");
            Ver.Si(Controles.Seguir(1, new[] { "x", "chela", "", "llaves:pepo" }, new[] { "x", "", "chela", "llaves:pepo" }, true) == 2, "mano izquierda"); Ver.Si(Controles.Seguir(3, new[] { "x", "", "", "" }, new[] { "x", "", "chela", "" }, false) == 2, "recogí algo con la mano elegida vacía"); Ver.Si(Controles.Seguir(3, new[] { "x", "", "", "completo" }, new[] { "x", "", "chela", "completo" }, false) == 3, "con algo elegido no cambia sola");
            Ver.Si(Controles.Seguir(0, new string[4], new string[4], true) == 0, "sin nada no revienta");
        }
        [Prueba] static void ElClicQueCerroElMenuNoPega()
        {
            Trabas t = new Trabas(); Ver.Si(t.Filtrar(Boton.Golpe, false) == Boton.Nada, "con menú nada"); Ver.Si(t.Filtrar(Boton.Golpe | Boton.Correr, true) == Boton.Correr, "sigue corriendo, no pega"); Ver.Si(t.Filtrar(Boton.Golpe, true) == Boton.Nada, "sigue apretado"); Ver.Si(t.Filtrar(Boton.Nada, true) == Boton.Nada, "lo soltó"); Ver.Si(t.Filtrar(Boton.Golpe, true) == Boton.Golpe, "ahora sí"); Ver.Si(t.Filtrar(Boton.Golpe | Boton.Usar, true) == (Boton.Golpe | Boton.Usar), "otro botón pasa");
        }
    }
}
