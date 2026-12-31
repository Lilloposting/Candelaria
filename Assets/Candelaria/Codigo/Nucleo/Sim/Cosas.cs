using System;

namespace Cande
{
    /// <summary>Las cosas se nombran "tipo" o "tipo:dueño" (llaves:pepo, celular:abdo, billetera:lillo). En la billetera, Cantidad = lucas + 1. "lucas" suelto en la mano = plata sin billetera.</summary>
    public static class Cosas
    {
        public const string Celular = "celular", Billetera = "billetera", Llaves = "llaves", Lucas = "lucas";
        /// <summary>Sin el dueño. Las personales se miran en cada tick: no crean texto nuevo.</summary>
        public static string Tipo(string cosa)
        {
            if (string.IsNullOrEmpty(cosa)) return ""; int i = cosa.IndexOf(':'); if (i < 0) return cosa;
            for (int k = 0; k < 3; k++) if (Chicas[k].Length == i && string.CompareOrdinal(cosa, 0, Chicas[k], 0, i) == 0) return Chicas[k]; return cosa.Substring(0, i);
        }
        public static string De(string cosa) { if (string.IsNullOrEmpty(cosa)) return ""; int i = cosa.IndexOf(':'); return i < 0 ? "" : cosa.Substring(i + 1); }
        public static bool Personal(string cosa) { string t = Tipo(cosa); return t == Celular || t == Billetera || t == Llaves; }
        static readonly string[] Chicas = { Celular, Billetera, Llaves, Lucas, "curita", "antibiotico", "mota", "cargador", "petardo", "bocina", "oregano", "suero", "chicles", "perfume", "bolsa_waja", "trencito", "nueve_regla", "vote_kick", "pasador", "siete_canciones", "cartilla_mufa", "chocolate_dubai", "malvavisco" };
        /// <summary>Cabe en un bolsillo.</summary>
        public static bool Cabe(string cosa) { return Array.IndexOf(Chicas, Tipo(cosa)) >= 0; }
    }

    /// <summary>Ventajas y castigos según cuánto se ha tomado. Ver "Copete en la previa" en DISENO.md.</summary>
    public static class Copete
    {
        public static string Nombre(float c) { return c < 30f ? "Piola" : c < 55f ? "Entonado" : c < 75f ? "Prendido" : c < Reglas.CuraderaWaja ? "Raja" : "Al borde"; }
        public static float Empuje(float c) { return c < 55f ? 1f : c < 75f ? 1.25f : 1.45f; }
        public static float Dolor(float c) { return c < 55f ? 1f : c < 75f ? 0.8f : 0.7f; }
        public static float Recarga(float c) { return c < 75f ? 1f : 1.25f; }
        public static float Sueno(float c) { return c < 75f ? 1f : 1.4f; }
        public static float Descuento(float c) { return c >= 30f && c < 55f ? 0.85f : 1f; }
    }
}
