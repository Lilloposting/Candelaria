using System;
using System.Collections.Generic;
using System.Text;

namespace Cande.Vista
{
    /// <summary>Un item tal como lo muestra la interfaz.</summary>
    public struct FichaItem { public string Id, Nombre, Descripcion, Icono; public int Precio; }

    /// <summary>Todo lo que se escribe en pantalla y cómo se da formato. C# puro.</summary>
    public static class Textos
    {
        static readonly StringBuilder sb = new StringBuilder(64);
        /// <summary>Minúsculas y sin tildes, para comparar.</summary>
        public static string Plano(string s)
        {
            if (string.IsNullOrEmpty(s)) return ""; sb.Length = 0;
            foreach (char o in s) { char c = char.ToLowerInvariant(o); switch (c) { case 'á': c = 'a'; break; case 'é': c = 'e'; break; case 'í': c = 'i'; break; case 'ó': c = 'o'; break; case 'ú': case 'ü': c = 'u'; break; case 'ñ': c = 'n'; break; case '_': case '-': c = ' '; break; } sb.Append(c); }
            return sb.ToString();
        }
        /// <summary>Corta en una palabra entera si se pasa del largo.</summary>
        public static string Corto(string s, int max) { if (string.IsNullOrEmpty(s) || s.Length <= max) return s ?? ""; int k = s.LastIndexOf(' ', max - 1); while (k > 0 && k > max - 14) { int a = s.LastIndexOf(' ', k - 1); if (k - a > 4 || a < 0) break; k = a; } return s.Substring(0, k > 6 ? k : max - 1).TrimEnd(',', ' ') + "…"; }
        public static string Mayus(string s) { return string.IsNullOrEmpty(s) ? "" : s.ToUpperInvariant(); }
        public static string Primera(string s) { return string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1); }
        public static string Hora(float h) { int m = (int)(h * 60f + 0.0001f), hh = m / 60 % 24, mm = m % 60; return hh + (mm < 10 ? ":0" : ":") + mm; }
        public static string Lucas(int n) { return n == 1 ? "1 luca" : n + " lucas"; }
        public static string Metros(float m) { return m >= 995f ? (m / 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " km" : ((int)(m / 5f + 0.5f) * 5) + " m"; }
        /// <summary>Parte "a|b|c" en hasta n pedazos; los que falten quedan vacíos y el último se queda con lo que sobre.</summary>
        public static string[] Partes(string s, int n)
        {
            string[] r = new string[n]; for (int i = 0; i < n; i++) r[i] = ""; if (s == null) return r; int a = 0;
            for (int i = 0; i < n; i++) { int b = i == n - 1 ? -1 : s.IndexOf('|', a); if (b < 0) { r[i] = s.Substring(a).Trim(); break; } r[i] = s.Substring(a, b - a).Trim(); a = b + 1; }
            return r;
        }

        // ---------- items ----------
        static readonly string[] items = {
            "completo", "Completo", "+30 de vida y baja un poco la curadera", "4", "hamburguesa", "Hamburguesa", "+40 de vida", "5", "papas", "Papas", "+18 de vida para ti y el de al lado", "2", "agua", "Agua", "−25 de curadera", "1",
            "bebida", "Bebida", "+40 de pila", "2", "cafe", "Café", "+60 de pila, −10 de curadera", "2", "piscola", "Piscola", "Valentía por 20 s, pero +25 de curadera", "3", "chela", "Chela", "+10 de vida, +12 de curadera", "2",
            "monster", "Energética", "Corres sin cansarte 8 s. Después, fundido", "3", "helado", "Helado", "+12 de vida. No corras con él", "2", "pan_queso", "Pan con queso", "+15 de vida y +15 de pila", "1", "cargador", "Cargador", "+45 de batería", "3",
            "curita", "Curita", "+25 de vida", "2", "antibiotico", "Antibiótico", "Cura la peste, sin parlante", "6", "llaves", "Llaves", "Las de tu casa. No las pierdas", "0", "billetera", "Billetera", "Sin ella no puedes pagar", "0", "linterna", "Linterna buena", "No gasta batería y encandila", "5",
            "bocina", "Bocina", "Espanta a las que estén cerca", "3", "petardo", "Petardo", "Ruido y susto", "2", "hielo", "Bolsa de hielo", "Deja el piso resbaloso", "2", "pano", "Paño de cocina", "Limpia charcos y despeja un poco", "2",
            "cono", "Cono", "De casco: aguanta un golpe", "3", "celular", "Celular", "Uber, mapa y WhatsApp. Cuida la batería", "0", "celular_robado", "Celular robado", "Déjalo sonando: todas van para allá", "3", "parlante", "Parlante", "Atrae a todas y las pone a bailar", "6", "donuts", "Caja de donuts", "Los pacos no pueden con esto", "3",
            "cura_peste", "Tratamiento", "Cura la peste. Lo anuncian por parlante", "4", "lucas", "Lucas", "Plata suelta, sin billetera", "1", "mota", "Mota", "Quedas volado: te ven menos, comes más, andas lento", "3" };
        /// <summary>Ficha del item con la tabla propia; sirve para cualquier texto aunque no esté en la tabla.</summary>
        public static FichaItem Item(string id)
        {
            FichaItem f = new FichaItem { Id = id ?? "", Descripcion = "", Precio = 2 }; string k = Iconos.Clave(id); f.Icono = k; string limpio = id == null ? "" : id.Trim();
            for (int i = 0; i < items.Length; i += 4) if (items[i] == limpio || items[i] == k) { f.Nombre = items[i + 1]; f.Descripcion = items[i + 2]; f.Precio = int.Parse(items[i + 3]); if (items[i] == limpio) break; }
            if (string.IsNullOrEmpty(f.Nombre) || limpio.IndexOf(' ') > 0) f.Nombre = Primera(limpio.Replace('_', ' ')); return f;
        }
        /// <summary>Carta de respaldo si el integrador no conecta SistemaUI.CartaDe.</summary>
        public static void Carta(string id, Lugar l, List<FichaItem> r)
        {
            string q = Plano(id + " " + (l != null ? l.Tipo + " " + l.Nombre + " " + l.Funcion : "")); string c;
            if (q.Contains("heladero")) c = "helado agua"; else if (q.Contains("tia completo")) c = "completo papas bebida cafe"; else if (q.Contains("rive")) c = "celular parlante petardo monster cono donuts"; else if (q.Contains("farmacia")) c = "cura_peste antibiotico curita agua";
            else if (q.Contains("copec") || q.Contains("shell") || q.Contains("petro") || q.Contains("bencin") || q.Contains("pronto")) c = "completo cafe bebida agua pan_queso monster cargador hielo donuts linterna"; else if (q.Contains("mcdo") || q.Contains("burger") || q.Contains("wendy") || q.Contains("kfc") || q.Contains("streat")) c = "hamburguesa papas bebida cafe helado agua";
            else if (q.Contains("bar") || q.Contains("disco") || q.Contains("candelaria") || q.Contains("liquid") || q.Contains("botiller")) c = "piscola chela agua hielo papas"; else if (q.Contains("jumbo") || q.Contains("lider") || q.Contains("mall") || q.Contains("super") || q.Contains("portal") || q.Contains("vivo") || q.Contains("zoco")) c = "agua chela monster helado donuts pano petardo bocina cargador"; else c = "completo papas bebida agua helado";
            foreach (string s in c.Split(' ')) r.Add(Item(s));
        }

        // ---------- noche ----------
        public struct Mod { public Modificador M; public string Nombre, Detalle, Icono; }
        public static readonly Mod[] Mods = {
            new Mod { M = Modificador.CorteDeLuz, Nombre = "Corte de luz", Detalle = "Sin focos ni semáforos", Icono = "linterna" }, new Mod { M = Modificador.Lluvia, Nombre = "Lluvia", Detalle = "Todo resbala. A Lillo no lo dejan salir", Icono = "agua" }, new Mod { M = Modificador.Niebla, Nombre = "Niebla", Detalle = "No se ve ni la esquina", Icono = "fantasma" },
            new Mod { M = Modificador.PartidoCDA, Nombre = "Partido en el CDA", Detalle = "Hinchas y tercer tiempo", Icono = "pelota" }, new Mod { M = Modificador.ControlPacos, Nombre = "Control de pacos", Detalle = "Alcalde Délano cortado", Icono = "paco" }, new Mod { M = Modificador.PuenteCortado, Nombre = "Puente cortado", Detalle = "Hay que dar la vuelta", Icono = "peligro" },
            new Mod { M = Modificador.NocheDeMinas, Nombre = "Noche de minas", Detalle = "Andan el doble", Icono = "corazon" }, new Mod { M = Modificador.UberCaro, Nombre = "Uber caro", Detalle = "Tarifa dinámica", Icono = "auto" }, new Mod { M = Modificador.Quiltros, Nombre = "Quiltros", Detalle = "Andan en patota", Icono = "peligro" }, new Mod { M = Modificador.Velaton, Nombre = "Velatón", Detalle = "Velas en la Rotonda Los Trapenses", Icono = "vela" } };
        public static string Peste(string p) { string q = Plano(p); return q == "" ? "" : q.Contains("ladilla") ? "Ladillas" : q.Contains("gonorrea") ? "Gonorrea" : q.Contains("sifilis") ? "Sífilis" : Primera(p); }
        public static string PesteDetalle(string p) { string q = Plano(p); return q.Contains("ladilla") ? "Te rascas y se te caen las cosas" : q.Contains("gonorrea") ? "Te cansas antes" : q.Contains("sifilis") ? "El poder te puede salir al revés" : "Se cura en la farmacia"; }

        public static readonly string[] Bailes = { "Perreo suave", "El paso del pingüino", "Cumbia de matrimonio", "Gusano", "Robot curado", "Cueca con vaso", "Molinillo", "Baile del celular" };
        public static readonly string[] Atributos = { "Velocidad", "Aguante", "Suerte", "Hígado", "Labia" };
        public static int Atributo(FichaJugable f, int i) { return i == 0 ? f.Velocidad : i == 1 ? f.Aguante : i == 2 ? f.Suerte : i == 3 ? f.Higado : f.Labia; }

        /// <summary>Tecla de cada acción, para los textos. SistemaEntrada manda: si cambia una, se cambia aquí.</summary>
        public static readonly Dictionary<string, string> Teclas = new Dictionary<string, string> {
            { "mover", "WASD" }, { "correr", "Shift" }, { "saltar", "Espacio" }, { "agachar", "Ctrl" }, { "usar", "E" }, { "golpe", "Clic" }, { "item", "Clic der." }, { "botar", "G" }, { "lanzar", "R" }, { "poder", "Q" }, { "linterna", "F" }, { "casillas", "1 2 3 4" }, { "celular", "Tab" }, { "mapa", "M" }, { "chat", "Enter" }, { "frases", "V" }, { "bailes", "B" }, { "pausa", "Esc" }, { "guardar", "H" }, { "plata", "P" } };
        public static string Tecla(string accion) { string s; return Teclas.TryGetValue(accion, out s) ? s : accion; }
        /// <summary>Pares icono, título, texto.</summary>
        public static readonly string[] ComoSeJuega = {
            "casa", "A dormir donde se pueda", "Son las 4:07 y cerró Candelaria. Donde te duermes, ese es tu final. Lo ideal es tu casa o la de un amigo. En la Copec, una banca o la calle también se duerme, pero mal.",
            "pin", "Haz paradas", "McDo, Copec, el after, el cerro. Con dos paradas, o con harto sueño, ya te puedes acostar. Las casas lejos solo se alcanzan en Uber.",
            "persona", "Nadie queda botado", "Mantén {usar} para parar o despertar a un amigo. Dormido, se lleva entre dos a una casa. {botar} lo suelta.",
            "zzz", "Curadera y sueño", "Un poco de copete apura; mucho te manda de waja. El sueño sube solo: café, bajón y un cornete despiertan. En 100 te duermes donde estés.",
            "reja", "La reja", "Con las llaves de esa casa, clava la aguja tres veces. Forzada son cinco. Mientras uno abre, el resto aguanta a la jefa.",
            "billetera", "Bolsillos y manos", "Celular, billetera y llaves: dos en los bolsillos y una en la mano. Si te botan, lo de las manos se cae. Partes sin plata: búscala en el suelo." };
        /// <summary>Lo que se dice en la caja del Uber: tarifa plana.</summary>
        public static int Tarifa(Modificador m) { return (m & Modificador.UberCaro) != 0 ? 8 : Reglas.UberLucas; }
        public static string ConTeclas(string s) { foreach (KeyValuePair<string, string> k in Teclas) { string q = "{" + k.Key + "}"; if (s.IndexOf(q, StringComparison.Ordinal) >= 0) s = s.Replace(q, k.Value); } return s; }

        public static readonly string[] Consejos = { "El río no perdona: −22 de vida y quedas empapado.", "Agachado haces menos ruido.", "En las bancas descansas. Más de 12 segundos y te quedas dormido.", "La reja también se puede trepar, si te da la pila.", "Con las llaves de otro abres su casa. Él no.", "Sin billetera no pagas, aunque tengas plata.", "Robar en la caja a veces resulta. Si te pillan, amaneces en cana.", "Entre dos se lleva a un dormido. Uno solo apenas lo arrastra.", "Un café o un cornete bajan el sueño.", "La Hartmann embiste derecho: que se estrelle.", "Un petardo lejos vale más que correr.", "El Uber te deja en la Copec. Casi siempre.", "Caben cuatro en el Uber. El quinto se queda abajo." };
        /// <summary>Cuadros de dirección para la brújula, partiendo del norte hacia el este.</summary>
        public static readonly string[] Rumbos = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };
    }
}
