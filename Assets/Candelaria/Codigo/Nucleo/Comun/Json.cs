using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Cande
{
    /// <summary>JSON mínimo de solo lectura para mapa.json y personajes.json. Acceso tolerante: lo que no existe devuelve el valor por defecto.</summary>
    public sealed class Json
    {
        readonly object v;
        static readonly Json Nada = new Json(null);
        Json(object o) { v = o; }

        public bool Existe { get { return v != null; } }
        public bool EsLista { get { return v is List<Json>; } }
        public bool EsObjeto { get { return v is Dictionary<string, Json>; } }
        public Json this[string k] { get { Dictionary<string, Json> d = v as Dictionary<string, Json>; Json r; return d != null && d.TryGetValue(k, out r) ? r : Nada; } }
        public Json this[int i] { get { List<Json> l = v as List<Json>; return l != null && i >= 0 && i < l.Count ? l[i] : Nada; } }
        public int Cuenta { get { List<Json> l = v as List<Json>; if (l != null) return l.Count; Dictionary<string, Json> d = v as Dictionary<string, Json>; return d != null ? d.Count : 0; } }
        static readonly List<Json> Vacia = new List<Json>();
        public List<Json> Lista { get { return v as List<Json> ?? Vacia; } }
        public IEnumerable<string> Claves { get { Dictionary<string, Json> d = v as Dictionary<string, Json>; return d != null ? (IEnumerable<string>)d.Keys : new string[0]; } }
        public string S(string def = "") { if (v is string) return (string)v; if (v is double) return ((double)v).ToString(CultureInfo.InvariantCulture); if (v is bool) return (bool)v ? "true" : "false"; return def; }
        public float F(float def = 0f)
        {
            if (v is double) return (float)(double)v;
            double d; return v is string && double.TryParse((string)v, NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? (float)d : def;
        }
        public int I(int def = 0) { return v is double || v is string ? (int)Math.Round(F(def)) : def; }
        public bool B(bool def = false) { return v is bool ? (bool)v : v is string ? (string)v == "true" : def; }
        public List<string> Textos() { List<string> r = new List<string>(); foreach (Json j in Lista) r.Add(j.S()); return r; }

        public static Json Leer(string t)
        {
            int i = 0; Json r = Valor(t, ref i); Blancos(t, ref i);
            if (i != t.Length) throw new FormatException("JSON: sobra texto en " + i);
            return r;
        }
        static void Blancos(string t, ref int i) { while (i < t.Length && (t[i] <= ' ' || t[i] == '\uFEFF')) i++; }
        static Exception Mal(string t, int i) { return new FormatException("JSON inválido en " + i + ": " + t.Substring(Math.Max(0, i - 20), Math.Min(40, t.Length - Math.Max(0, i - 20)))); }
        static Json Valor(string t, ref int i)
        {
            Blancos(t, ref i); if (i >= t.Length) throw Mal(t, i);
            char c = t[i];
            if (c == '{')
            {
                Dictionary<string, Json> d = new Dictionary<string, Json>(); i++; Blancos(t, ref i);
                if (i < t.Length && t[i] == '}') { i++; return new Json(d); }
                while (true)
                {
                    Blancos(t, ref i); if (i >= t.Length || t[i] != '"') throw Mal(t, i);
                    string k = Cadena(t, ref i); Blancos(t, ref i); if (i >= t.Length || t[i++] != ':') throw Mal(t, i);
                    d[k] = Valor(t, ref i); Blancos(t, ref i); if (i >= t.Length) throw Mal(t, i);
                    if (t[i] == ',') { i++; continue; }
                    if (t[i] == '}') { i++; return new Json(d); }
                    throw Mal(t, i);
                }
            }
            if (c == '[')
            {
                List<Json> l = new List<Json>(); i++; Blancos(t, ref i);
                if (i < t.Length && t[i] == ']') { i++; return new Json(l); }
                while (true)
                {
                    l.Add(Valor(t, ref i)); Blancos(t, ref i); if (i >= t.Length) throw Mal(t, i);
                    if (t[i] == ',') { i++; continue; }
                    if (t[i] == ']') { i++; return new Json(l); }
                    throw Mal(t, i);
                }
            }
            if (c == '"') return new Json(Cadena(t, ref i));
            if (string.CompareOrdinal(t, i, "true", 0, 4) == 0) { i += 4; return new Json(true); }
            if (string.CompareOrdinal(t, i, "false", 0, 5) == 0) { i += 5; return new Json(false); }
            if (string.CompareOrdinal(t, i, "null", 0, 4) == 0) { i += 4; return Nada; }
            int a = i; while (i < t.Length && "+-0123456789.eE".IndexOf(t[i]) >= 0) i++;
            double n; if (a == i || !double.TryParse(t.Substring(a, i - a), NumberStyles.Float, CultureInfo.InvariantCulture, out n)) throw Mal(t, a);
            return new Json(n);
        }
        static string Cadena(string t, ref int i)
        {
            StringBuilder s = new StringBuilder(); i++;
            while (i < t.Length)
            {
                char c = t[i++];
                if (c == '"') return s.ToString();
                if (c != '\\') { s.Append(c); continue; }
                if (i >= t.Length) break;
                c = t[i++];
                switch (c)
                {
                    case 'n': s.Append('\n'); break;
                    case 't': s.Append('\t'); break;
                    case 'r': s.Append('\r'); break;
                    case 'b': s.Append('\b'); break;
                    case 'f': s.Append('\f'); break;
                    case 'u': if (i + 4 > t.Length) throw Mal(t, i); s.Append((char)int.Parse(t.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture)); i += 4; break;
                    default: s.Append(c); break;
                }
            }
            throw Mal(t, i);
        }
    }
}
