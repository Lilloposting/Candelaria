using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Cande.Previa
{
    /// <summary>
    /// Lo que se guarda de un jugador en su computador, como JSON. Tolerante: lo que falta toma su valor de fábrica, lo que no se entiende se salta y los ids que ya no
    /// existen se conservan (así volver a una versión nueva no pierde nada). Sin Unity, para probarlo aparte; quien lee y escribe el disco es Cande.Vista.Perfil.
    /// </summary>
    public sealed class PerfilDatos
    {
        public const int Version = 2;
        /// <summary>Versión que traía el texto leído (0 = no había nada o venía roto).</summary>
        public int Leida;
        /// <summary>Final → cuántas veces.</summary>
        public readonly Dictionary<string, int> Finales = new Dictionary<string, int>();
        /// <summary>Recuerdo equipado ("" = ninguno) y último amigo elegido.</summary>
        public string Recuerdo = "", Ficha = "";
        /// <summary>Amigos con los que ya tuvo un final bueno, y amigos con los que ha salido.</summary>
        public readonly List<string> Buenos = new List<string>(), Salidas = new List<string>();
        /// <summary>Easter eggs de la disco, por id.</summary>
        public readonly List<string> Huevos = new List<string>();
        /// <summary>Quedó con sífilis: se pega sola la próxima noche hasta que se cure.</summary>
        public bool Sifilis;
        /// <summary>Qué va en el bolsillo 1, el bolsillo 2 y la mano.</summary>
        public readonly string[] Bolsillos = { Cosas_.Billetera, Cosas_.Llaves, Cosas_.Celular };
        public int Noches, MejorNoche;

        static class Cosas_ { public const string Billetera = "billetera", Llaves = "llaves", Celular = "celular"; }

        public static PerfilDatos Leer(string texto)
        {
            PerfilDatos p = new PerfilDatos(); if (string.IsNullOrEmpty(texto)) return p; Json j; try { j = Json.Leer(texto); } catch (FormatException) { return p; } catch (OverflowException) { return p; } if (!j.EsObjeto) return p;
            p.Leida = Math.Max(1, j["v"].I(1)); Json f = j["finales"]; if (f.EsObjeto) foreach (string k in f.Claves) p.Sumar(k, Math.Max(1, f[k].I(1))); else foreach (string k in f.Textos()) p.Sumar(k, 1);          // la versión 1 guardaba una lista
            p.Recuerdo = j["recuerdo"].S(); p.Ficha = j["ficha"].S(); Copiar(j["buenos"], p.Buenos); Copiar(j["salidas"], p.Salidas); Copiar(j["huevos"], p.Huevos); foreach (string s in p.Buenos) Agregar(p.Salidas, s); p.Sifilis = j["sifilis"].B(); p.Noches = Math.Max(0, j["noches"].I()); p.MejorNoche = Mate.Limitar(j["mejor"].I(), 0, 3); p.Ordenar(j["bolsillos"].Textos()); return p;
        }
        static void Copiar(Json j, List<string> l) { foreach (string s in j.Textos()) Agregar(l, s); }
        static bool Agregar(List<string> l, string s) { if (string.IsNullOrEmpty(s) || l.Contains(s)) return false; l.Add(s); return true; }
        void Sumar(string id, int n) { if (string.IsNullOrEmpty(id)) return; int v; Finales.TryGetValue(id, out v); Finales[id] = v + n; }
        /// <summary>Solo si vienen las tres cosas, una vez cada una.</summary>
        public bool Ordenar(IList<string> l) { if (l == null || l.Count != 3) return false; foreach (string c in new[] { Cosas_.Billetera, Cosas_.Llaves, Cosas_.Celular }) if (l.IndexOf(c) < 0) return false; for (int i = 0; i < 3; i++) Bolsillos[i] = l[i]; return true; }

        public string Escribir()
        {
            StringBuilder s = new StringBuilder("{\"v\":").Append(Version); s.Append(",\"finales\":{"); bool c = false; foreach (KeyValuePair<string, int> f in Finales) { if (c) s.Append(','); c = true; Txt(s, f.Key); s.Append(':').Append(f.Value.ToString(CultureInfo.InvariantCulture)); } s.Append('}');
            Campo(s, "recuerdo", Recuerdo); Campo(s, "ficha", Ficha); Lista(s, "buenos", Buenos); Lista(s, "salidas", Salidas); Lista(s, "huevos", Huevos); Lista(s, "bolsillos", Bolsillos); s.Append(",\"sifilis\":").Append(Sifilis ? "true" : "false"); s.Append(",\"noches\":").Append(Noches.ToString(CultureInfo.InvariantCulture)); s.Append(",\"mejor\":").Append(MejorNoche.ToString(CultureInfo.InvariantCulture)); return s.Append('}').ToString();
        }
        static void Campo(StringBuilder s, string k, string v) { s.Append(','); Txt(s, k); s.Append(':'); Txt(s, v); }
        static void Lista(StringBuilder s, string k, IList<string> l) { s.Append(','); Txt(s, k); s.Append(":["); for (int i = 0; i < l.Count; i++) { if (i > 0) s.Append(','); Txt(s, l[i]); } s.Append(']'); }
        static void Txt(StringBuilder s, string t) { s.Append('"'); foreach (char c in t ?? "") if (c == '"' || c == '\\') s.Append('\\').Append(c); else if (c < ' ') s.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture)); else s.Append(c); s.Append('"'); }

        // ---------- lo que pasa ----------
        public bool Tiene(string final) { return final != null && Finales.ContainsKey(final); }
        /// <summary>Anota un final definitivo. true si es la primera vez: te llevas su recuerdo.</summary>
        public bool Final(string id, bool bueno, string ficha)
        {
            bool nuevo = !Tiene(id); Sumar(id, 1); if (bueno) Agregar(Buenos, ficha); Agregar(Salidas, ficha); if (id == "vieja") Sifilis = true; return nuevo;
        }
        public bool Huevo(string id) { return Agregar(Huevos, id); }
        public bool Salio(string ficha) { return Agregar(Salidas, ficha); }
        /// <summary>Máscara para el mensaje "perfil": bit i = orden[i].</summary>
        public int Mascara(IList<string> orden) { int m = 0; for (int i = 0; i < orden.Count && i < 31; i++) if (Huevos.Contains(orden[i])) m |= 1 << i; return m; }
    }
}
