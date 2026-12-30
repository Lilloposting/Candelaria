using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande
{
    /// <summary>Atajos que comparten los módulos de la ola 2.</summary>
    static class AyudaOla2
    {
        /// <summary>Claves de persona en los mensajes: 0..7 = slot del jugador; 100 + id = amigo de la máquina.</summary>
        public const int Maquina = 100;
        public static int Clave(Monito m) { return m.Jugador >= 0 ? m.Jugador : m.SlotDueno >= 0 ? m.SlotDueno : Maquina + m.Id; }
        /// <summary>El cuerpo de esa persona (nunca su fantasma), o null.</summary>
        public static Monito DeClave(Sala s, int clave)
        {
            for (int i = 0; i < s.Monitos.Count; i++) { Monito m = s.Monitos[i]; if (m.Fantasma) continue; if (clave >= Maquina ? m.Id == clave - Maquina : clave >= 0 && (m.Jugador == clave || m.SlotDueno == clave)) return m; }
            return null;
        }
        public static bool EsJugador(Monito m) { return m.Jugador >= 0 || m.SlotDueno >= 0; }

        /// <summary>Notificación en el celular de un jugador: "app|título|texto" y lo que haga falta.</summary>
        public static void Telefono(Sala s, Monito m, string txt, int a = 0, float n = 0f, V3 pos = default(V3))
        { if (m != null && m.Jugador >= 0) s.Emitir(new Evento { Tipo = TipoEvento.Telefono, Txt = txt, A = a, N = n, Pos = pos, Para = m.Jugador }); }
        /// <summary>El mismo mensaje en el grupo de WhatsApp de todos los jugadores.</summary>
        public static void AlGrupo(Sala s, string quien, string txt) { s.Emitir(new Evento { Tipo = TipoEvento.Telefono, Txt = "WhatsApp|Vuelta de Cande|" + quien + ": " + txt, Para = -1 }); }

        /// <summary>De pie, afuera y con el cuerpo libre para empezar algo.</summary>
        public static bool Libre(Monito m) { return m.EnPie && !m.Fantasma && m.CargadoPor == 0 && m.Cargando == 0 && m.Mini == "" && (m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Aire); }
        /// <summary>Caminando por el pueblo: ni adentro, ni en auto, ni en un interior bajo tierra.</summary>
        public static bool Afuera(Monito m) { return m.EnPie && !m.Fantasma && m.Mov.Estado != Estado.Adentro && m.Mov.Estado != Estado.EnAuto && m.Mov.Pos.Y > -20f; }
        /// <summary>Dormido del todo, cabeceando o noqueado, y a mano (no adentro de una casa).</summary>
        public static bool Raja(Monito m) { return !m.Fantasma && (m.Mov.Estado == Estado.Durmiendo || m.Mov.Estado == Estado.Muerto); }
        public static bool Cabecea(Monito m) { return m.Mov.Estado == Estado.Durmiendo && !m.Llego; }
        public static bool ConCelular(Monito m, float bateria = 0.5f) { return m.TieneCelular && m.Bateria >= bateria; }

        public static float Dist(Entidad a, V2 p) { return V2.Dist(a.Pos.XZ, p); }
        public static V3 Suelo(Sala s, V2 p, float y = 3f) { p = s.Mundo.Caminable(p); return p.Con(s.Mundo.Suelo(p.X, p.Z, y)); }
        /// <summary>El camino del primer jugador a su casa (si vive afuera, a cualquier parte). Devuelve de dónde parte; r puede quedar vacío.</summary>
        public static V2 Camino(Sala s, List<V2> r)
        {
            r.Clear(); if (s.Monitos.Count == 0) return new V2(0, 0); Monito m = s.Monitos[0]; foreach (Monito x in s.Monitos) if (x.Jugador >= 0) { m = x; break; }
            V2 de = m.Pos.XZ; CasaAmigo c = s.Mundo.BuscarCasa(m.Ficha.Id); V2 a = c != null && !c.Afuera ? c.Reja : s.Mundo.PuntoCalle(s.Azar, de, 200f, 300f); if (!s.Mundo.Ruta(de, a, r, ModoRuta.Calle)) r.Clear(); return de;
        }
        /// <summary>Un punto a esos metros por el camino; si no hay camino, uno de la calle cerca de ahí.</summary>
        public static V2 EnRuta(Sala s, V2 de, List<V2> r, float metros)
        { float def = metros; V2 p = de; for (int i = 0; i < r.Count; i++) { float l = V2.Dist(p, r[i]); if (l >= metros) return p + (r[i] - p).Normal * metros; metros -= l; p = r[i]; } return r.Count > 0 ? p : s.Mundo.PuntoCalle(s.Azar, de, def * 0.7f, def); }
        public static V2 Desde(V3 de, V3 a) { V2 d = a.XZ - de.XZ; return d.Largo2 < 0.01f ? new V2(0, 1) : d.Normal; }
        public static bool Numero(string t, out float v) { return float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !float.IsNaN(v) && !float.IsInfinity(v); }
        /// <summary>Texto de un jugador, listo para viajar: sin barras ni saltos y corto.</summary>
        public static string Limpio(string t, int max)
        {
            if (string.IsNullOrEmpty(t)) return ""; char[] c = null; for (int i = 0; i < t.Length; i++) if (t[i] == '|' || t[i] == ';' || t[i] == '=' || t[i] < ' ') { if (c == null) c = t.ToCharArray(); c[i] = ' '; }
            if (c != null) t = new string(c); t = t.Trim(); return t.Length > max ? t.Substring(0, max) : t;
        }
        static readonly string[] Puntos = { "al norte", "al nororiente", "al oriente", "al suroriente", "al sur", "al surponiente", "al poniente", "al norponiente" };
        public static string Hacia(V3 de, V3 a) { int k = (int)Math.Round(Mate.Rumbo(a.XZ - de.XZ) / (Mate.PI / 4f)); return Puntos[(k + 8) & 7] + ", a " + (int)V2.Dist(de.XZ, a.XZ) + " m"; }
        public static string Dolares(int n) { return "US$ " + n.ToString("N0", Punteado); }
        static readonly NumberFormatInfo Punteado = new NumberFormatInfo { NumberGroupSeparator = ".", NumberDecimalSeparator = ",", NumberGroupSizes = new[] { 3 } };
        /// <summary>Multiplicador con punto, para que lo lean las máquinas.</summary>
        public static string Mult(float x) { return x.ToString("0.00", CultureInfo.InvariantCulture); }
    }

    /// <summary>Un destino se escribe "lugar:id" o "casa:apodo". Aquí se busca, se ubica y se nombra.</summary>
    static class Destinos
    {
        /// <summary>Lugares que cualquiera reconoce de lejos, con el nombre que les dice el grupo.</summary>
        static readonly string[,] Conocidos =
        {
            { "mcdonalds", "el McDo" }, { "copec_trapenses", "LA Copec" }, { "copec_dehesa", "la Copec" }, { "copec_pronto", "la Pronto" }, { "liquidos", "Líquidos" }, { "botilleria", "la botillería" }, { "farmacia", "la farmacia" }, { "cerro", "el cerro" }, { "cda", "el CDA" }, { "streat", "el Streat" }, { "wendys", "el KFC" },
            { "burger_king", "el Burger" }, { "portal", "el Portal" }, { "jumbo_portal", "el Jumbo" }, { "lider", "el Líder" }, { "vivo", "el Vivo" }, { "flannerys", "el Flannery's" }, { "uncle_fletch", "el Uncle Fletch" }, { "brunapoli", "el Brunapoli" }, { "pumptrack", "el pumptrack" }, { "la_petro", "la petro" }, { "shell_trapenses", "la Shell" },
            { "shell_pie_andino", "la Shell de Pie Andino" }, { "paseo_trapenses", "el Paseo" }, { "pie_andino_mall", "el Pie Andino" }, { "rotonda", "la rotonda" }, { "plaza_mano", "la plaza" }, { "selvatik", "el Selvatik" }, { "sportlife", "el Sportlife" }
        };
        /// <summary>El after de esta noche. No es un lugar del mapa: lo ubica ModuloPlan cuando el módulo de encuentros cuenta dónde es.</summary>
        public const string After = "lugar:after";
        static int Cual(string id) { for (int i = 0; i < Conocidos.GetLength(0); i++) if (Conocidos[i, 0] == id) return i; return -1; }
        public static bool Conocido(Lugar l) { return l.Id != "candelaria" && (Cual(l.Id) >= 0 || l.Hace("compra") || l.Hace("cura") || l.Hace("farmacia") || l.Hace("mirador")); }
        public static string DeLugar(Lugar l) { int i = Cual(l.Id); return i >= 0 ? Conocidos[i, 1] : l.Nombre; }
        public static bool Existe(IMundo w, string d) { V2 p; return Ubicar(w, d, out p); }
        public static bool Ubicar(IMundo w, string d, out V2 p)
        {
            p = new V2(0, 0); if (string.IsNullOrEmpty(d)) return false;
            if (d.StartsWith("lugar:", StringComparison.Ordinal)) { Lugar l = w.BuscarLugar(d.Substring(6)); if (l == null) return false; p = l.Entrada; return true; }
            if (d.StartsWith("casa:", StringComparison.Ordinal)) { CasaAmigo c = w.BuscarCasa(d.Substring(5)); if (c == null) return false; p = c.Reja; return true; }
            return false;
        }
        /// <summary>"el McDo", "la casa de Abdo". Con dueño = "su casa" si es la suya.</summary>
        public static string Nombre(Sala s, string d, string dueno = null)
        {
            if (string.IsNullOrEmpty(d)) return "ninguna parte";
            if (d.StartsWith("lugar:", StringComparison.Ordinal)) { Lugar l = s.Mundo.BuscarLugar(d.Substring(6)); return l != null ? DeLugar(l) : d == After ? "el after" : d.Substring(6); }
            string a = d.Substring(d.IndexOf(':') + 1); FichaJugable f = s.Fichas.Jugable(a.ToLowerInvariant()); return f != null && f.Id == dueno ? "su casa" : "la casa de " + (f != null ? f.Nombre : a);
        }
        /// <summary>"al McDo", "a la Copec", "donde Abdo".</summary>
        public static string A(string nombre) { return nombre.StartsWith("el ", StringComparison.Ordinal) ? "al " + nombre.Substring(3) : nombre.StartsWith("la casa de ", StringComparison.Ordinal) ? "donde " + nombre.Substring(11) : "a " + nombre; }
        /// <summary>Lo que hay en ese punto: una casa a 30 m de la reja o un lugar a 30 m de la puerta. Vacío si nada.</summary>
        public static string En(IMundo w, V2 p, float radio = 30f)
        {
            string r = ""; float md = radio; for (int i = 0; i < w.Lugares.Count; i++) { Lugar l = w.Lugares[i]; float d = Math.Min(V2.Dist(l.Entrada, p), V2.Dist(l.Pos, p)); if (d < md) { md = d; r = "lugar:" + l.Id; } }
            for (int i = 0; i < w.Casas.Count; i++) { CasaAmigo c = w.Casas[i]; float d = Math.Min(V2.Dist(c.Reja, p), V2.Dist(c.Pos, p)); if (d < md) { md = d; r = "casa:" + c.Apodo.ToLowerInvariant(); } }
            return r;
        }
        public static Lugar Cerca(Sala s, V2 p, float min, float max, Func<Lugar, bool> si)
        { Lugar r = null; float md = max; for (int i = 0; i < s.Mundo.Lugares.Count; i++) { Lugar l = s.Mundo.Lugares[i]; if (!Conocido(l)) continue; float d = V2.Dist(l.Entrada, p); if (d >= min && d < md && (si == null || si(l))) { md = d; r = l; } } return r; }
    }
}
