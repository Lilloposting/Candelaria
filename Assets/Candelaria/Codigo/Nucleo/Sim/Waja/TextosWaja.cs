using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Lo que se dice cuando alguien waja a propósito. Personajes inventados; la Vieja del Pepo solo reta.</summary>
    public static class TextosWaja
    {
        /// <summary>Andan igual o peor: no sapean, celebran.</summary>
        public static readonly string[] Curados = { "curao_bandejon", "del_cobs", "el_pegote", "vago_disco", "colado", "anfitrion_after" };

        static readonly string[] DeTienda = { "¡Joven! ¡En mi vereda no!", "Ya, a usted no le vendo más", "¿Y quién limpia esto? ¿Usted?", "Se acabó la atención para usted", "Aló, ¿carabineros? Otro más" };
        static readonly string[] DeMina = { "Qué asco. Bórrame el número", "Ni me hables, por favor", "Ok, no. Chao.", "Y yo que te iba a dar mi Instagram...", "Me arruinaste la noche" };
        static readonly string[] DeAutoridad = { "¡Central, tengo un vómito en la vía pública!", "Eso es falta, joven. Falta grave.", "Lo vi todo. Todo." };
        static readonly string[] DeOtro = { "¡Puaj! ¡Voy a llamar a los pacos!", "¡Qué asco, cabro!", "¡Mi vereda recién barrida!", "¡Señor! ¡Aquí no!" };
        public static string[] Reaccion(string clase) { return clase == "tienda" ? DeTienda : clase == "mina" ? DeMina : clase == "autoridad" ? DeAutoridad : DeOtro; }

        public static readonly string[] Aplauso = { "¡Eso, campeón! ¡Afuera lo malo!", "¡Uuuuh! ¡Otra, otra!", "Respeto. Mucho respeto.", "¡Así se hace, compadre!" };
        public static readonly string[] Telefono = { "Aló, ¿carabineros? Hay un joven vomitando", "Sí, peludito. No, todos son peludos", "Le mando la ubicación, un segundo", "No, herido no está. Está asqueroso", "¿Cuánto se demoran? Ya, espero" };
        public static readonly string[] Llegan = { "Nos llamaron por un vómito en la vía pública", "¿Quién es el del vómito?", "Buenas noches. Veníamos por una denuncia" };
        public static readonly string[] Pillan = { "¡Ahí está el del vómito!", "¡Joven! ¡Usted, el de la mancha!", "¡Alto ahí, el del charco!" };
        public static readonly string[] Sapeo = { "¡Se fue para allá!", "¡Es ese, el de la mancha!", "¡Ahí va, ahí va!" };
        public static readonly string[] Rinden = { "Se nos perdió. Ya, a la patrulla", "Nada. Debe haber sido un quiltro", "Ya, cerremos el parte. Vámonos" };
        /// <summary>La Vieja del Pepo no resbala ni se ensucia: reta.</summary>
        public static readonly string[] Reto = { "¡Cochino! ¡Anda a vomitar a tu casa!", "¡Qué es eso, mocoso! ¡Te voy a acusar!", "¡Esto no lo limpio yo!" };
        public static readonly string[] Encima = { "¡Oye! ¡Mi polerón!", "¡En las zapatillas no!", "¡Te pasaste, compadre!" };

        /// <summary>"La Cajera del McDo" → "la Cajera del McDo".</summary>
        public static string Quien(Npc n)
        {
            string s = n.Ficha.Nombre ?? ""; foreach (string a in Articulos) if (s.StartsWith(a, StringComparison.Ordinal)) return a.ToLowerInvariant() + s.Substring(a.Length);
            return s;
        }
        static readonly string[] Articulos = { "El ", "La ", "Los ", "Las " };
        public static string Consecuencia(Npc n, bool vende) { string c = n.Ficha.Clase; return vende ? "ya no te vende" : c == "mina" ? "ya no te pesca" : c == "transporte" ? "ya no te lleva" : "ya no te atiende"; }
        /// <summary>El aviso para el que wajeó: quién lo vio y qué le pasa. llaman = recién empiezan a llamar a los pacos (si no, ya venían).</summary>
        public static string Visto(List<Npc> l, Func<Npc, bool> vende, bool llaman)
        {
            string fin = llaman ? " y llama a los pacos" : ". Los pacos ya saben dónde estás";
            if (l.Count == 1) { Npc n = l[0]; return "Te vio " + Quien(n) + (n.Ficha.Clase == "autoridad" ? ": está llamando a los pacos" : ": " + Consecuencia(n, vende(n)) + fin); }
            string q = Quien(l[0]) + (l.Count > 2 ? ", " + Quien(l[1]) + " y más" : " y " + Quien(l[1]));
            return "Te vieron " + l.Count + " (" + q + "): no te atienden" + (llaman ? " y llaman a los pacos" : fin);
        }
    }
}
