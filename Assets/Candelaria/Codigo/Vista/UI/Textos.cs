using System;
using System.Collections.Generic;
using System.Text;

namespace Cande.Vista
{
    /// <summary>Un item tal como lo muestra la interfaz.</summary>
    public struct FichaItem
    {
        public string Id, Nombre, Efecto, Talla, Icono; public int Precio, Sueno;
        /// <summary>Lo que dice el catálogo de la sala; si no lo conoce, el nombre sale del id.</summary>
        public static FichaItem De(ItemInfo i, string id)
        {
            string k = Iconos.Clave(i != null ? i.Id : id); if (!Iconos.Existe(k)) k = Iconos.DeForma(i != null ? i.Icono : ""); if (i == null) return new FichaItem { Id = id ?? "", Nombre = Textos.Primera((id ?? "").Trim().Replace('_', ' ')), Efecto = "", Talla = "", Icono = k };
            return new FichaItem { Id = id ?? i.Id, Nombre = i.Nombre, Efecto = i.Efecto, Talla = i.Descripcion, Icono = k, Precio = i.Precio, Sueno = i.Sueno };
        }
    }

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

        // ---------- noche ----------
        public struct Mod { public Modificador M; public string Nombre, Detalle, Icono; }
        public static readonly Mod[] Mods = {
            new Mod { M = Modificador.CorteDeLuz, Nombre = "Corte de luz", Detalle = "Sin focos ni semáforos", Icono = "apagon" }, new Mod { M = Modificador.Lluvia, Nombre = "Lluvia", Detalle = "Todo resbala. A Lillo no lo dejan salir", Icono = "lluvia" }, new Mod { M = Modificador.Niebla, Nombre = "Niebla", Detalle = "No se ve ni la esquina", Icono = "niebla" },
            new Mod { M = Modificador.PartidoCDA, Nombre = "Partido en el CDA", Detalle = "Hinchas y tercer tiempo", Icono = "pelota" }, new Mod { M = Modificador.ControlPacos, Nombre = "Control de pacos", Detalle = "Alcalde Délano cortado", Icono = "paco" }, new Mod { M = Modificador.PuenteCortado, Nombre = "Puente cortado", Detalle = "Hay que dar la vuelta", Icono = "peligro" },
            new Mod { M = Modificador.NocheDeMinas, Nombre = "Noche de minas", Detalle = "Andan el doble", Icono = "corazon" }, new Mod { M = Modificador.UberCaro, Nombre = "Uber caro", Detalle = "Tarifa dinámica", Icono = "auto" }, new Mod { M = Modificador.Quiltros, Nombre = "Quiltros", Detalle = "Andan en patota", Icono = "perro" }, new Mod { M = Modificador.Velaton, Nombre = "Velatón", Detalle = "Velas en la Rotonda Los Trapenses", Icono = "vela" } };
        public static string Peste(string p) { string q = Plano(p); return q == "" ? "" : q.Contains("ladilla") ? "Ladillas" : q.Contains("gonorrea") ? "Gonorrea" : q.Contains("sifilis") ? "Sífilis" : Primera(p); }
        public static string PesteDetalle(string p) { string q = Plano(p); return q.Contains("ladilla") ? "Te rascas y se te caen las cosas" : q.Contains("gonorrea") ? "Te cansas antes" : q.Contains("sifilis") ? "El poder te puede salir al revés" : "Se cura en la farmacia"; }

        // ---------- casas ----------
        static readonly string[] barrios = { "barrio_centro", "Centro La Dehesa", "barrio_pueblo", "Pueblo Lo Barnechea", "barrio_trapenses", "Los Trapenses", "barrio_vivo", "El Vivo", "barrio_rotonda_norte", "Pie Andino", "barrio_alcala", "Pedro Lira", "barrio_cda", "El Puente", "barrio_santa_blanca", "Santa Blanca", "barrio_huinganal", "El Huinganal", "barrio_manquehue", "Santa María de Manquehue", "barrio_vitacura", "Vitacura", "barrio_las_condes", "Las Condes", "barrio_san_carlos", "San Carlos de Apoquindo", "barrio_arrayan", "El Arrayán" };
        /// <summary>Calle de verdad, o "" si todavía dice "por confirmar".</summary>
        public static string Calle(string calle) { return string.IsNullOrEmpty(calle) || Plano(calle).Contains("por confirmar") ? "" : calle; }
        /// <summary>"Los Trapenses" a partir de "barrio_trapenses".</summary>
        public static string Barrio(string id) { if (string.IsNullOrEmpty(id)) return ""; for (int i = 0; i < barrios.Length; i += 2) if (barrios[i] == id) return barrios[i + 1]; return Primera(id.Replace("barrio_", "").Replace('_', ' ')); }
        /// <summary>Lo que se muestra como dirección: la calle, y si no se sabe, el barrio.</summary>
        public static string Direccion(CasaAmigo c, string barrio) { if (c == null) return ""; string s = Calle(c.Calle); return s != "" ? s : Barrio(barrio); }

        // ---------- por qué te fuiste al suelo ----------
        // la sala las manda en tercera persona ("se lo llevó el Mapocho") o como golpe ("un pisotón de la Rena"): lo primero que calce, gana
        static readonly string[] mias = { "se lo llevó ", "Te llevó ", "se lo ", "Se te ", "se le ", "Se te ", "le cayó ", "Te cayó ", "se cayó ", "Te caíste ", "se quedó ", "Te quedaste ", "se durmió ", "Te dormiste ", "se fue ", "Te fuiste ", "se estrelló ", "Te estrellaste ", "chocó ", "Chocaste ", "le ", "Te ", "lo ", "Te ", "la ", "Fue la ", "el ", "Fue el ", "un ", "Fue un ", "una ", "Fue una ", "unos ", "Fueron unos ", "su propi", "Fue tu propi", "de ", "Te moriste de " };
        /// <summary>La causa dicha a quien le pasó. Solo para "Te noquearon"; el diario del final la deja en tercera persona.</summary>
        public static string CausaMia(string c) { if (string.IsNullOrEmpty(c)) return "Buenas noches"; for (int i = 0; i < mias.Length; i += 2) if (c.StartsWith(mias[i], StringComparison.OrdinalIgnoreCase)) return mias[i + 1] + c.Substring(mias[i].Length); return Primera(c); }

        public static readonly string[] Bailes = { "Perreo suave", "El paso del pingüino", "Cumbia de matrimonio", "Gusano", "Robot curado", "Cueca con vaso", "Molinillo", "Baile del celular" };

        /// <summary>Tecla de cada acción, para los textos. SistemaEntrada manda: si cambia una, se cambia aquí.</summary>
        public static readonly Dictionary<string, string> Teclas = new Dictionary<string, string> {
            { "mover", "WASD" }, { "correr", "Shift" }, { "saltar", "Espacio" }, { "agachar", "Ctrl" }, { "usar", "E" }, { "golpe", "Clic" }, { "item", "Clic der." }, { "botar", "G" }, { "lanzar", "R" }, { "poder", "Q" }, { "linterna", "F" }, { "casillas", "1 2 3 4" }, { "celular", "Tab" }, { "mapa", "M" }, { "chat", "Enter" }, { "frases", "C" }, { "bailes", "B" }, { "marcar", "V" }, { "voy", "Y" }, { "paso", "N" }, { "pausa", "Esc" }, { "guardar", "H" }, { "plata", "P" }, { "listo", "L" }, { "wajear", "X" } };
        public static string Tecla(string accion) { string s; return Teclas.TryGetValue(accion, out s) ? s : accion; }
        /// <summary>Pares icono, título, texto.</summary>
        public static readonly string[] ComoSeJuega = {
            "casa", "A dormir donde se pueda", "Son las 4:07 y cerró Candelaria. Donde te duermes, ese es tu final. Lo ideal es tu casa o la de un amigo. En la Copec, una banca o la calle también se duerme, pero mal.",
            "pin", "Haz paradas", "McDo, Copec, el after, el cerro. Con dos paradas, o con harto sueño, ya te puedes acostar. Las casas lejos solo se alcanzan en Uber.",
            "persona", "Nadie queda botado", "Mantén {usar} para parar o despertar a un amigo. Dormido, se lleva entre dos a una casa. {botar} lo suelta. Con {marcar} marcas adónde vas y todos lo ven.",
            "zzz", "Curadera y sueño", "Vida y pila sirven llenas; curadera y sueño, vacíos. El sueño sube solo y en 100 te duermes donde estés: café, energética o bajón lo bajan.",
            "reja", "La reja", "Con las llaves de esa casa, clava la aguja tres veces. Forzada son cinco. Mientras uno abre, el resto aguanta a la jefa.",
            "billetera", "Bolsillos y manos", "Celular, billetera y llaves: dos en los bolsillos y una en la mano. Si te botan, lo de las manos se cae. Partes sin plata: búscala en el suelo." };
        /// <summary>Lo que se dice en la caja del Uber: tarifa plana.</summary>
        public static int Tarifa(Modificador m) { return (m & Modificador.UberCaro) != 0 ? Reglas.UberLucasCaro : Reglas.UberLucas; }
        public static string ConTeclas(string s) { foreach (KeyValuePair<string, string> k in Teclas) { string q = "{" + k.Key + "}"; if (s.IndexOf(q, StringComparison.Ordinal) >= 0) s = s.Replace(q, k.Value); } return s; }

        public static readonly string[] Consejos = { "Los conos de las obras y los controles se roban con E: casco, megáfono o para trancar la calle. Que no te vea el paco.", "El río no perdona: −22 de vida y quedas empapado.", "Agachado haces menos ruido.", "En las bancas descansas. Más de 12 segundos y te quedas dormido.", "La reja también se puede trepar, si te da la pila.", "Con las llaves de otro abres su casa. Él no.", "Sin billetera no pagas, aunque tengas plata.", "Robar en la caja a veces resulta. Si te pillan, amaneces en cana.", "Entre dos se lleva a un dormido. Uno solo apenas lo arrastra.", "Café y energética son lo que más baja el sueño.", "La Hartmann embiste derecho: que se estrelle.", "Un petardo lejos vale más que correr.", "El Uber a veces te deja en la Copec. A veces choca.", "Caben cuatro en el Uber. El quinto se queda abajo.", "Con más de 90 de curadera, X te hace wajear de pie. Que no te vea nadie: el que te ve no te atiende más y llama a los pacos." };
        /// <summary>Cuadros de dirección para la brújula, partiendo del norte hacia el este.</summary>
        public static readonly string[] Rumbos = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };
    }
}
