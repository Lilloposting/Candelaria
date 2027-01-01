using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Cande.Pruebas
{
    /// <summary>La pasada de roast (COLA 5): los textos de los 24 tienen que caber donde se muestran y no traer lo que no va (marcas, gente de afuera, lo de Risv en Candelaria, la Vieja del Pepo con cosas de la Tía Pocha).</summary>
    static class PruebaRoast
    {
        // marcas, tiendas y gente de afuera que no pueden salir en los textos de los amigos
        static readonly Regex NoVa = new Regex(@"\b(wendy|starlink|falabella|tiktok|nike|samsung|iphone|polola|pololo|mamá|papá|hermana|abuela)\b", RegexOptions.IgnoreCase);
        static readonly Regex Marcadores = new Regex(@"\{[a-z]\}");

        static IEnumerable<string> Textos(FichaJugable f)
        {
            yield return f.Titulo; yield return f.Debilidad; yield return f.Helado; yield return f.Descripcion;
            foreach (List<string> l in new[] { f.Frases, f.FrasesPoder, f.FrasesBotado, f.FrasesRescate, f.FrasesReja }) foreach (string s in l) yield return s;
        }

        [Prueba] static void LasFichasCabenYNoTraenLoQueNoVa()
        {
            Catalogo c = Simulador.Fichas(); Ver.Si(c.Jugables.Count == 24, "son 24: " + c.Jugables.Count);
            foreach (FichaJugable f in c.Jugables)
            {
                Ver.Si(f.Titulo != "" && f.Titulo.Length <= 42, f.Id + ": título corto para la pantalla de elegir: " + f.Titulo);
                Ver.Si(f.Debilidad != "" && f.Helado != "" && f.Descripcion != "", f.Id + ": debilidad, helado y quién es");
                Ver.Si(f.Frases.Count >= 12 && f.Frases.Count <= 16, f.Id + ": 12 a 16 frases");
                HashSet<string> vistas = new HashSet<string>(); foreach (string s in f.Frases) { Ver.Si(s.Length <= 70, f.Id + ": frase que no cabe en la rueda: " + s); Ver.Si(vistas.Add(s.ToLowerInvariant()), f.Id + ": frase repetida: " + s); }
                foreach (string s in Textos(f)) { Ver.Si(!NoVa.IsMatch(s), f.Id + ": no va: " + s); Ver.Si(s.IndexOf('\n') < 0, f.Id + ": texto con salto de línea"); }
            }
            foreach (string s in Textos(c.Jugable("risv"))) Ver.Si(s.IndexOf("cande", StringComparison.OrdinalIgnoreCase) < 0, "Risv no va con Candelaria: " + s);
            foreach (FichaJugable f in c.Jugables) foreach (string s in Textos(f)) if (Regex.IsMatch(s, @"\bvieja\b", RegexOptions.IgnoreCase)) Ver.Si(!Regex.IsMatch(s, @"s[ií]filis|puta", RegexOptions.IgnoreCase), f.Id + ": la Vieja del Pepo es solo chanclas, retos y desayuno: " + s);
        }

        [Prueba] static void CadaUnoTieneLoSuyoCuandoSeCaeElHelado()
        {
            FieldInfo d = typeof(ModuloItems).GetField("Dichos", BindingFlags.NonPublic | BindingFlags.Static); Ver.Si(d != null, "están los dichos del helado");
            Dictionary<string, string> dichos = (Dictionary<string, string>)d.GetValue(null);
            foreach (FichaJugable f in Simulador.Fichas().Jugables)
            {
                string s; Ver.Si(dichos.TryGetValue(f.Id, out s), f.Id + " dice algo cuando se cae el helado");
                Ver.Si(s.Length <= 60, f.Id + ": globo del helado muy largo: " + s); Ver.Si(!NoVa.IsMatch(s), f.Id + ": no va: " + s);
            }
        }

        [Prueba] static void TitularesDelDiarioCaben()
        {
            Type t = typeof(Sala).Assembly.GetType("Cande.TextosReja"); Ver.Si(t != null, "están los titulares"); int n = 0;
            foreach (FieldInfo f in t.GetFields(BindingFlags.Public | BindingFlags.Static))
                foreach (string s in (string[])f.GetValue(null))
                {
                    n++; foreach (Match m in Marcadores.Matches(s)) Ver.Si("{c}{q}{n}{j}{t}{k}".Contains(m.Value), "marcador que nadie llena: " + m.Value + " en " + s);
                    string lleno = s.Replace("{c}", "la casa de Palacios").Replace("{q}", "Palacios").Replace("{n}", "3").Replace("{j}", "4").Replace("{t}", "8").Replace("{k}", "2");
                    Ver.Si(lleno.Length <= 95, "titular muy largo: " + lleno); Ver.Si(!NoVa.IsMatch(s), "no va: " + s);
                }
            Ver.Si(n >= 25, "hay de dónde elegir: " + n);
        }

        [Prueba] static void PistasDeLosFinalesCortas()
        {
            foreach (FichaFinal f in Finales.Todos) { Ver.Si(f.Pista.Length <= 70, f.Id + ": pista muy larga: " + f.Pista); Ver.Si(f.Titulo.Length <= 30, f.Id + ": título muy largo"); }
        }

        [Prueba] static void AmaneceresCabenEnLaPantalla()
        {
            string[] l = Simulador.Archivo("Assets/Candelaria/Resources/Datos/amaneceres.txt").Split('\n'); string cual = ""; int n = 0;
            foreach (string x in l)
            {
                string s = x.TrimEnd('\r'); if (s.StartsWith("[")) { cual = s; continue; }
                int k = s.IndexOf(": ", StringComparison.Ordinal); if (k < 0) continue; string c = s.Substring(0, k), v = s.Substring(k + 2);
                if (c == "titulo") { n++; Ver.Si(v.Length <= 27, cual + ": título muy largo: " + v); }
                else if (c == "bajada") Ver.Si(v.Length <= 88, cual + ": bajada muy larga: " + v);
                else if (c == "visita") Ver.Si(v.Length <= 108 && v.IndexOf('|') > 0, cual + ": visita es título | bajada y cabe: " + v);
                if (cual == "[risv]") Ver.Si(s.IndexOf("CANDE", StringComparison.Ordinal) < 0, "Risv no va con Candelaria: " + s);
            }
            Ver.Si(n >= 30, "están todos los amaneceres: " + n);
        }
    }
}
