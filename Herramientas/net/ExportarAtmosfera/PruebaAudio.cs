using System;
using Cande.Vista;

namespace Cande.Pruebas
{
    static class PruebaAudio
    {
        static void Sano(float[] b, string n, float picoMax) { Ver.Si(b != null && b.Length > 500, n + " existe"); double m = 0; float p = 0; for (int i = 0; i < b.Length; i++) { Ver.Si(!float.IsNaN(b[i]) && !float.IsInfinity(b[i]), n + " sin NaN en " + i); m += b[i]; p = Math.Max(p, Math.Abs(b[i])); } Ver.Si(p > 0.15f && p <= picoMax, n + " pico " + p); Ver.Si(Math.Abs(m / b.Length) < 0.01, n + " sin continua " + m / b.Length); }
        [Prueba] static void EstanTodasLasClaves()
        {
            string[] contrato = "paso, tropiezo, golpe, caida, agua, bocina, frenazo, motor, reja_abre, reja_falla, reja_acierto, compra, plata, comer, tomar, eructo, vomito, perro, grito, risa, chancleta, celular, mensaje, sirena, silbato, trueno, magia, poder, jefa, victoria, muerte, cumbia, petardo, vidrio, uber_llega, tuf, cachipun, pisoton, campana, musiquita, trepar, reja_cierra, pelotazo, pelota, tarareo, aguja, trombon, timbre, regadera, palitroques, llanto, himno, foto, bombo, puerta, temblor, viento, fuegos".Split(new[] { ", " }, StringSplitOptions.None);
            foreach (string c in contrato) Ver.Si(BancoSonidos.Info(c == "paso" ? "paso_asfalto" : c) != null, "falta " + c);
        }
        [Prueba] static void EfectosSanos() { foreach (InfoSonido i in BancoSonidos.Lista) for (int v = 0; v < i.Variantes; v++) { float[] b = BancoSonidos.Crear(i.Clave, v); Sano(b, i.Clave + v, 0.96f); Ver.Si(Math.Abs(b[0]) < 0.02f && Math.Abs(b[b.Length - 1]) < 0.02f, i.Clave + " parte y termina en cero"); } }
        [Prueba] static void SeRepiteIgual() { float[] a = BancoSonidos.Crear("golpe", 1), b = BancoSonidos.Crear("golpe", 1); for (int i = 0; i < a.Length; i++) Ver.Si(a[i] == b[i], "igual"); }
        static float SaltoTipico(float[] b, int c) { float m = 0; for (int i = c; i < b.Length; i++) m = Math.Max(m, Math.Abs(b[i] - b[i - c])); return m; }
        [Prueba] static void BuclesSinCostura() { foreach (string a in BancoSonidos.Ambientes) { float[] b = BancoSonidos.CrearAmbiente(a); Sano(b, a, 0.91f); Ver.Si(Math.Abs(b[0] - b[b.Length - 1]) <= SaltoTipico(b, 1), a + " no hace clic"); } }
        [Prueba] static void MusicaSana()
        {
            int largo = 0; foreach (string m in Musica.Capas) { float[] b = Musica.Crear(m); Sano(b, m, 0.95f); Ver.Si(Math.Abs(b[0] - b[b.Length - 2]) <= SaltoTipico(b, 2), m + " cierra"); if (m.StartsWith("persec")) { if (largo == 0) largo = b.Length; Ver.Si(b.Length == largo, "las capas duran lo mismo"); } }
        }
        [Prueba] static void VocesSanas() { for (int i = 0; i < BancoVoz.Total; i++) Sano(BancoVoz.Crear(i), "sílaba " + i, 1f); }
        [Prueba] static void PicaFrases()
        {
            Balbuceo b = new Balbuceo(); b.Partir("¿Alguien tiene las llaves?", 1f, 3); Ver.Si(b.N >= 7 && b.N <= 10, "sílabas " + b.N); Ver.Si(b.Tono[b.N - 1] > b.Tono[1], "la pregunta sube"); for (int i = 1; i < b.N; i++) Ver.Si(b.Cuando[i] > b.Cuando[i - 1] + 0.08f, "en orden");
            b.Partir("aeiou aeiou aeiou bla bla bla bla bla bla bla bla bla bla bla bla bla bla bla bla bla bla", 1f, 1); Ver.Si(b.N == Balbuceo.Max, "tope"); b.Partir("", 1f, 1); Ver.Si(b.N == 0, "vacía"); b.Partir("...", 1f, 1); Ver.Si(b.N == 0, "sin vocales");
        }
    }
}
