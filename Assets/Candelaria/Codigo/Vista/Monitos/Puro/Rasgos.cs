using System;
using System.Collections.Generic;

namespace Cande.Puro
{
    /// <summary>Huesos de todo cuerpo. D = derecha del monito (+X), I = izquierda.</summary>
    public static class H
    {
        public const int Raiz = 0, Cadera = 1, Pecho = 2, Cabeza = 3, Guata = 4, HombroI = 5, CodoI = 6, ManoI = 7, HombroD = 8, CodoD = 9, ManoD = 10, MusloI = 11, RodillaI = 12, PieI = 13, MusloD = 14, RodillaD = 15, PieD = 16,
            OrejaI = 17, OrejaD = 18, Pelo = 19, OjoI = 20, OjoD = 21, ParpI = 22, ParpD = 23, BajoI = 24, BajoD = 25, CejaI = 26, CejaD = 27, BocaSup = 28, BocaInf = 29, BocaIzq = 30, BocaDer = 31, Cuelga = 32, Cuelga2 = 33, Aparte = 34, CosaI = 35, CosaD = 36, Total = 37;
        public static readonly int[] Padre = { -1, Raiz, Cadera, Pecho, Cadera, Pecho, HombroI, CodoI, Pecho, HombroD, CodoD, Cadera, MusloI, RodillaI, Cadera, MusloD, RodillaD,
            Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Cabeza, Pecho, Cuelga, Raiz, ManoI, ManoD };
        public static readonly string[] Nombre = { "raiz", "cadera", "pecho", "cabeza", "guata", "hombroI", "codoI", "manoI", "hombroD", "codoD", "manoD", "musloI", "rodillaI", "pieI", "musloD", "rodillaD", "pieD", "orejaI", "orejaD", "pelo", "ojoI", "ojoD", "parpI", "parpD", "bajoI", "bajoD", "cejaI", "cejaD", "bocaSup", "bocaInf", "bocaIzq", "bocaDer", "cuelga", "cuelga2", "aparte", "cosaI", "cosaD" };
    }

    public enum Molde : byte { Monito, Perro, Lomo, Celular }
    public enum PeloCabeza : byte { Nada, Corto, Chascon, Aplastado, Parado, Atras, Bowl, Mullet, Remolino, Antenas, Mechas, Tubos, Enchufado, Peinado, Ralo }
    public enum Oreja : byte { Redonda, Raton, Doblada, Atras, Chica, Rena, Nada }
    public enum Andar : byte { Normal, Compas, Trote, Estirado, Echado, Pesado, Nervioso, Encorvado, Culebra, Zancudo }

    /// <summary>Como es un cuerpo: medidas (metros, antes de Escala), colores y la lista de cosas que lleva puestas.</summary>
    public sealed class Rasgos
    {
        public string Id = ""; public Molde Molde;
        public float Escala = 1f, Pierna = 0.50f, PiernaR = 0.047f, TorsoAlto = 0.31f, Hombros = 0.150f, Cintura = 0.185f, Fondo = 0.155f, Guata = 0.02f, Brazo = 0.46f, BrazoR = 0.031f, Mano = 1f, Pie = 1f;
        public float CabezaX = 0.232f, CabezaY = 0.300f, CabezaZ = 0.215f, Huevo = 0.20f, Mandibula, Cachetes = 0.02f, Hocico = 0.030f, Boca = 1f, OjoR = 0.076f, OjoSep = 0.090f, OjoY = 0.036f, OrejaTam = 1f, LargoPelo = 1f, Inclina;
        public float Curado = 0.5f, Desvio = 0.10f, CejaAlta, Disparejo = 0.12f; public bool SinPupila, SinParpados, OjosDorados, Sobrio;
        /// <summary>Boca en reposo: sonrisa de -1 (puchero) a 1, cuanto queda abierta, que tan ancha y para que lado se va la comisura.</summary>
        public float Sonrisa = 0.10f, Abre = 0.02f, AnchoBoca = 1f, Chueca;
        /// <summary>Color del poleron prestado de La Ex: el del amigo que la esta mirando.</summary>
        public Tinte Prenda = Tinte.De(0xE58A3C);
        public Tinte Pelaje, Segundo, Pelo, Manos, Pies, Guatita, Cara, OrejaPunta; public PeloCabeza Peinado = PeloCabeza.Corto; public Oreja Orejas = Oreja.Redonda; public Andar Andar;
        /// <summary>Prendas y cosas, separadas por espacio. Las dibuja Accesorios.</summary>
        public string Cosas = ""; public string AgarreD = "", AgarreI = "";   // pose fija del brazo que sostiene algo: "", "alto", "boca", "frente", "costado", "apoyo"
        public bool Lleva(string c)
        {   // sin crear textos: se pregunta seguido
            for (int i = Cosas.IndexOf(c, StringComparison.Ordinal); i >= 0; i = Cosas.IndexOf(c, i + 1, StringComparison.Ordinal)) { int f = i + c.Length; if ((i == 0 || Cosas[i - 1] == ' ') && (f == Cosas.Length || Cosas[f] == ' ')) return true; if (i + 1 >= Cosas.Length) break; } return false;
        }
        public Tinte Color(string que) { return que == "segundo" ? Segundo : Pelaje; }

        // alturas del esqueleto en reposo
        public float YCadera { get { return 0.07f + Pierna; } }
        public float YCuello { get { return YCadera + TorsoAlto * 1.50f; } }
        public float YCabeza { get { return YCuello + CabezaY * 0.90f; } }
        public float Alto { get { return (YCabeza + CabezaY) * Escala; } }

        static readonly Tinte Negro = Tinte.De(0x2A211C), Castano = Tinte.De(0x6B4527), Claro = Tinte.De(0xC9A262);

        public static Rasgos De(FichaJugable f)
        {
            Rasgos r = new Rasgos { Id = f.Id, Pelaje = Tinte.Hex(f.ColorPelaje), Segundo = Tinte.Hex(f.ColorSecundario, 0xE8D2B0) };
            r.Base(); r.Leer(f.Silueta, f.Pelo, f.Accesorio); r.Amigo(f.Id); r.CaraDeSiempre(f.Id); r.Azaroso(); return r;
        }
        public static Rasgos De(FichaNpc f)
        {
            Rasgos r = new Rasgos { Id = f.Id, Pelaje = Tinte.Hex(f.ColorPelaje, 0x8A6F5A), Segundo = Tinte.Hex(f.ColorSecundario, 0xD8C0A0) };
            r.Base(); r.Leer(f.Titulo + " " + f.Descripcion, f.Accesorio, f.Accesorio); r.Curado = f.Clase == "autoridad" ? 0.25f : 0.38f; if (r.Segundo.Luz < 0.62f || r.Segundo.Luz < r.Pelaje.Luz) r.Guatita = Tinte.Mezcla(r.Pelaje.Por(1.30f), r.Segundo, 0.08f); r.Npc(f.Id); r.Sobrio = r.Curado < 0.36f; r.Sonrisa += (G.Azar(G.Semilla(f.Id) + 11) - 0.5f) * 0.7f; r.Chueca += (G.Azar(G.Semilla(f.Id) + 12) - 0.5f) * 0.8f; r.Azaroso(); return r;
        }
        /// <summary>Cuando el modelo no esta en el catalogo: un monito cualquiera, pero que se vea.</summary>
        public static Rasgos Cualquiera(int n) { Rasgos r = new Rasgos { Id = "x" + n, Pelaje = Tinte.Mezcla(Tinte.De(0xC98F5A), Tinte.De(0x4F7FA8), G.Azar(n)), Segundo = Tinte.De(0xE8D2B0) }; r.Base(); r.Azaroso(); return r; }

        void Base()
        {
            Manos = Tinte.Mezcla(Pelaje, Segundo, 0.35f).Por(0.92f); Pies = Pelaje.Por(0.74f); Guatita = Segundo; Pelo = Pelaje.Luz > 0.3f ? Pelaje.Por(0.48f) : Pelaje.Por(1.25f); OrejaPunta = Pelaje;
            Cara = Tinte.Mezcla(Pelaje.Por(1.26f), Segundo.Luz > Pelaje.Luz ? Segundo : Tinte.De(0xF3E2C8), 0.14f);
        }
        void Azaroso()
        {
            if (Molde == Molde.Monito) Estirar(); int s = G.Semilla(Id); Desvio *= 0.7f + 0.8f * G.Azar(s); Disparejo *= G.Azar(s + 1) > 0.5f ? 1f : -1f; if (G.Azar(s + 2) > 0.5f) Desvio = -Desvio;
        }
        /// <summary>Silueta final: cabeza de huevo mas chica sobre un cuerpo largo y piernas flacas. El alto total no cambia, asi que choques, nombres y camara siguen igual.</summary>
        void Estirar()
        {
            float antes = Alto; bool largo = Pierna > 0.70f || Id == "rena"; Pierna *= largo ? 1.10f : 1.32f; PiernaR *= largo ? 0.94f : 0.88f; float k = largo ? 0.94f : 0.87f; CabezaX *= k; CabezaY *= k; CabezaZ *= k; Huevo += 0.05f; OjoSep *= k + 0.02f; OjoR *= k + 0.10f; OjoY *= 0.9f; Brazo *= largo ? 1.04f : 1.14f; BrazoR *= 0.95f; Escala *= antes / Alto;
        }
        static bool Tiene(string s, string p) { return s != null && s.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0; }

        /// <summary>Lectura gruesa de las palabras de la ficha: si mañana aparece un personaje nuevo, igual sale parecido a su descripcion.</summary>
        void Leer(string sil, string pelo, string acc)
        {
            if (Tiene(sil, "alto") || Tiene(sil, "largo")) { Escala *= 1.06f; Pierna += 0.05f; }
            if (Tiene(sil, "bajito") || Tiene(sil, "chico")) { Escala *= 0.92f; Pierna -= 0.05f; }
            if (Tiene(sil, "grandote") || Tiene(sil, "cuadrad")) { Escala *= 1.05f; Hombros += 0.035f; Cintura += 0.025f; }
            if (Tiene(sil, "redond") || Tiene(sil, "guat")) { Cintura += 0.035f; Guata += 0.035f; Pierna -= 0.03f; }
            if (Tiene(sil, "macizo") || Tiene(sil, "compacto") || Tiene(sil, "ancho")) { Hombros += 0.02f; Cintura += 0.012f; BrazoR += 0.006f; PiernaR += 0.006f; }
            if (Tiene(sil, "flaco")) { Cintura -= 0.03f; Hombros -= 0.015f; Fondo -= 0.02f; PiernaR -= 0.010f; }
            if (Tiene(pelo, "mullet")) Peinado = PeloCabeza.Mullet; else if (Tiene(pelo, "bowl")) Peinado = PeloCabeza.Bowl; else if (Tiene(pelo, "remolino")) Peinado = PeloCabeza.Remolino; else if (Tiene(pelo, "tubos")) Peinado = PeloCabeza.Tubos;
            else if (Tiene(pelo, "chasc") || Tiene(pelo, "desorden") || Tiene(pelo, "despein")) Peinado = PeloCabeza.Chascon; else if (Tiene(pelo, "antenas")) Peinado = PeloCabeza.Antenas; else if (Tiene(pelo, "aplastado")) Peinado = PeloCabeza.Aplastado; else if (Tiene(pelo, "parado") || Tiene(pelo, "tieso")) Peinado = PeloCabeza.Parado;
            else if (Tiene(pelo, "atrás") || Tiene(pelo, "atras")) Peinado = PeloCabeza.Atras; else if (Tiene(pelo, "ordenado") || Tiene(pelo, "peinado")) Peinado = PeloCabeza.Peinado;
            if (Tiene(pelo, "negro") || Tiene(pelo, "oscuro")) Pelo = Negro; else if (Tiene(pelo, "castaño claro") || Tiene(pelo, "claro")) Pelo = Claro; else if (Tiene(pelo, "castaño")) Pelo = Castano;
            string c = "";
            string[] claves = { "crocs", "crocs", "paño", "pano", "jockey", "jockey", "audífonos", "audifonos", "corbata", "corbata", "mochila", "mochila", "capa ", "capa", "bufanda", "bufanda", "delantal", "delantal", "visera", "visera", "lentes", "lentes", "polerón", "poleron", "chaleco", "chaleco", "gorro", "gorro", "credencial", "credencial", "poncho", "poncho", "bata", "bata", "micrófono", "microfono", "corona", "corona" };
            for (int i = 0; i < claves.Length; i += 2) if (Tiene(acc, claves[i])) c += claves[i + 1] + " "; Cosas = c.Trim();
        }

        void Amigo(string id)
        {
            switch (id)
            {
                case "lillo": Cosas = "crocs pano espatula"; Manos = Segundo; Peinado = PeloCabeza.Chascon; Pelo = Tinte.De(0x7A3F1B); Curado = 0.42f; break;
                case "abdo": Cosas = "control marca_banca"; OrejaPunta = Segundo; Manos = Segundo.Por(0.95f); Peinado = PeloCabeza.Aplastado; Curado = 0.72f; Desvio = 0.30f; Andar = Andar.Echado; break;
                case "beals": Cosas = "billetera pulsera"; OrejaPunta = Segundo; Peinado = PeloCabeza.Aplastado; Curado = 0.62f; Disparejo = 0.34f; Inclina = 0.10f; AgarreI = "frente"; break;
                case "camilo": Cosas = "cabezal mochila humito"; Pelo = Claro; Peinado = PeloCabeza.Corto; Andar = Andar.Trote; Hombros += 0.03f; BrazoR += 0.010f; Curado = 0.30f; break;
                case "cleme": Cosas = "reposera"; Escala = 1.08f; Pierna = 0.56f; Inclina = -0.20f; Andar = Andar.Echado; Peinado = PeloCabeza.Chascon; Pelo = Tinte.De(0xE8D9A8); Curado = 0.60f; break;
                case "facuse": Cosas = "corbata credencial"; Escala = 0.90f; Manos = Segundo; Pies = Segundo; Mano = 1.75f; Peinado = PeloCabeza.Parado; Pelo = Negro; Curado = 0.78f; Cintura += 0.02f; Guata = 0.05f; break;
                case "ian": Cosas = "corona_queso buzo hoyitos botella_agua"; Orejas = Oreja.Raton; Cintura += 0.02f; Guata = 0.04f; Peinado = PeloCabeza.Peinado; Pelo = Castano; Disparejo = 0.30f; break;
                case "ilabaca": Cosas = "poleron capucha celular"; Orejas = Oreja.Doblada; Escala = 1.07f; Pierna = 0.57f; Inclina = -0.10f; Peinado = PeloCabeza.Nada; AgarreD = "alto"; Disparejo = 0.40f; CejaAlta = 0.5f; Andar = Andar.Echado; break;
                case "jadre": Cosas = "bufanda celular"; Orejas = Oreja.Atras; OrejaPunta = Segundo; Manos = Segundo; Pies = Segundo; Guatita = Pelaje.Por(1.35f); Cintura = 0.150f; Hombros = 0.130f; Fondo = 0.13f; Inclina = 0.22f; Peinado = PeloCabeza.Atras; Pelo = Tinte.De(0x16254A); AgarreD = "frente"; Curado = 0.55f; Andar = Andar.Estirado; break;
                case "kevin": Cosas = "poleron_uni mochila caja_carton"; OrejaPunta = Segundo; Peinado = PeloCabeza.Mullet; Pelo = Tinte.De(0x8A5A2B); Desvio = 0.22f; Curado = 0.5f; AgarreI = "costado"; break;
                case "maluk": Cosas = "jockey_antena audifonos_luz mochila_cables ribete"; Hombros += 0.02f; Peinado = PeloCabeza.Corto; Pelo = Negro; Guatita = Pelaje.Por(1.28f); Cara = Tinte.Mezcla(Pelaje, Tinte.De(0xBFC6CC), 0.34f); break;
                case "oriol": Cosas = "chaleco pinganillo"; Escala = 1.10f; Pierna = 0.58f; Pie = 1.75f; Peinado = PeloCabeza.Atras; Pelo = Castano; Inclina = -0.06f; Curado = 0.40f; break;
                case "pablo": Cosas = "botella_aceite mechon_verde"; Escala = 1.08f; Pierna = 0.78f; TorsoAlto = 0.265f; Hombros = 0.215f; Cintura = 0.160f; Brazo = 0.50f; BrazoR = 0.056f; Mano = 1.2f; Peinado = PeloCabeza.Corto; Pelo = Tinte.De(0x3B2A1C); Andar = Andar.Compas; Guatita = Pelaje.Por(1.22f); Cara = Tinte.Mezcla(Pelaje, Tinte.De(0xF3E2C8), 0.35f); Manos = Segundo; break;
                case "palacios": Cosas = "plumon patente_carton"; Pelo = Segundo; Peinado = PeloCabeza.Bowl; Boca = 1.75f; Cachetes = 0.055f; Pierna = 0.38f; Cintura += 0.03f; Guata = 0.05f; Curado = 0.45f; break;
                case "pascal": Cosas = "celular_rec vaso"; Escala = 1.07f; Pierna = 0.40f; Hombros = 0.215f; Cintura = 0.215f; Fondo = 0.18f; Peinado = PeloCabeza.Aplastado; Pelo = Tinte.De(0x8A5A30); LargoPelo = 1.35f; Disparejo = 0.26f; Curado = 0.60f; AgarreD = "boca"; AgarreI = "frente"; break;
                case "pedro": Cosas = "audifonos_mic"; Escala = 0.90f; Peinado = PeloCabeza.Aplastado; Pelo = Tinte.De(0x222A3A); Curado = 0.60f; break;
                case "pepo": Cosas = "jockey_rojo maleta"; Cintura += 0.035f; Guata = 0.055f; Peinado = PeloCabeza.Corto; Pelo = Negro; Desvio = 0.34f; Curado = 0.5f; AgarreI = "arrastra"; break;
                case "prato": Cosas = "pelota franjas_rugby calcetas"; Escala = 1.22f; Hombros = 0.250f; Cintura = 0.225f; Fondo = 0.185f; BrazoR = 0.046f; PiernaR = 0.062f; Mano = 1.25f; Pie = 1.3f; Mandibula = 0.075f; CabezaY = 0.275f; TorsoAlto = 0.32f; Peinado = PeloCabeza.Parado; Pelo = Segundo; Guatita = Pelaje; Cara = Pelaje.Por(0.97f); Andar = Andar.Trote; AgarreD = "costado"; Manos = Segundo; break;
                case "risv": Cosas = "patente"; Peinado = PeloCabeza.Remolino; Pelo = Pelaje.Por(0.62f); Hombros += 0.025f; Inclina = -0.05f; CejaAlta = 0.4f; Andar = Andar.Trote; Curado = 0.5f; break;
                case "tala": Cosas = "audifonos_cuello naipes franjas_abeja"; Peinado = PeloCabeza.Antenas; Pelo = Segundo; Escala = 1.0f; Cintura = 0.305f; Hombros = 0.205f; Fondo = 0.250f; Guata = 0.085f; TorsoAlto = 0.33f; Pierna = 0.42f; PiernaR = 0.064f; Cachetes = 0.050f; Guatita = Pelaje.Por(1.3f); Cara = Pelaje.Por(1.25f); AgarreD = "frente"; Curado = 0.45f; break;
                case "tfer": Cosas = "colador se_vende"; Escala = 1.09f; Pierna = 0.57f; OrejaPunta = Tinte.De(0xD8963A); Peinado = PeloCabeza.Peinado; Pelo = Segundo; Manos = Tinte.De(0xD8963A); Pies = Tinte.De(0xC07E2C); AgarreD = "puno"; Curado = 0.48f; break;
                case "tuto": Cosas = "audifonos_cuello baqueta"; Escala = 1.07f; Hombros = 0.205f; Cintura = 0.215f; Guata = 0.045f; Peinado = PeloCabeza.Chascon; Pelo = Tinte.De(0x3E4A2C); Desvio = 0.30f; LargoPelo = 1.2f; Curado = 0.5f; break;
                case "valde": Cosas = "delantal_parrilla antena_plato tenazas"; Escala = 0.98f; Hombros = 0.205f; Cintura = 0.275f; Fondo = 0.235f; Guata = 0.075f; Pierna = 0.42f; PiernaR = 0.060f; Cachetes = 0.040f; Manos = Segundo; Peinado = PeloCabeza.Remolino; Pelo = Tinte.De(0x10224C); Cara = Tinte.Mezcla(Pelaje, Tinte.De(0xE9C98A), 0.34f); AgarreD = "frente"; break;
                case "vicho": Cosas = "capa humita zapatillas"; Orejas = Oreja.Atras; Cintura = 0.165f; Peinado = PeloCabeza.Peinado; Pelo = Negro; Curado = 0.42f; Andar = Andar.Estirado; break;
            }
        }

        /// <summary>La cara que pone cada amigo cuando no le pasa nada.</summary>
        void CaraDeSiempre(string id)
        {
            switch (id)
            {
                case "lillo": Cara4(0.35f, 0.08f, 1.05f); break; case "abdo": Cara4(-0.45f, 0.02f, 1.10f); break; case "beals": Cara4(0.20f, 0.18f, 0.85f, 0.7f); break; case "camilo": Cara4(0.80f, 0.12f, 1.15f); break;
                case "cleme": Cara4(0.50f, 0.03f, 1.20f, 0.5f); break; case "facuse": Cara4(-0.20f, 0.01f, 0.70f); break; case "ian": Cara4(0.75f, 0.03f, 1.05f); break; case "ilabaca": Cara4(0.35f, 0.02f, 1.10f, 1.0f); break;
                case "jadre": Cara4(0.60f, 0.24f, 1.10f); break; case "kevin": Cara4(0.15f, 0.14f, 0.75f); break; case "maluk": Cara4(0.05f, 0.02f, 0.85f, -0.4f); break; case "oriol": Cara4(0.30f, 0.34f, 0.72f); break;
                case "pablo": Cara4(0.65f, 0.02f, 1.25f); break; case "palacios": Cara4(0.55f, 0.26f, 1f); Boca = 2.4f; break; case "pascal": Cara4(-0.30f, 0.12f, 0.90f); break; case "pedro": Cara4(-0.40f, 0.02f, 0.75f); break;
                case "pepo": Cara4(-0.05f, 0.16f, 0.95f, -0.9f); break; case "prato": Cara4(-0.18f, 0.03f, 1.45f); break; case "risv": Cara4(0.60f, 0.02f, 1.10f, 0.8f); break; case "tala": Cara4(0.70f, 0.02f, 0.90f); break;
                case "tfer": Cara4(-0.15f, 0.02f, 1.0f, 0.9f); break; case "tuto": Cara4(-0.40f, 0.05f, 0.95f); break; case "valde": Cara4(0.55f, 0.06f, 1.30f); break; case "vicho": Cara4(0.40f, 0.18f, 0.95f); break;
            }
        }
        void Cara4(float sonrisa, float abre, float ancho, float chueca = 0f) { Sonrisa = sonrisa; Abre = abre; AnchoBoca = ancho; Chueca = chueca; }

        void Npc(string id)
        {
            Tinte negro = Tinte.De(0x1C1C22);
            switch (id)
            {
                case "acomodador": Cosas = "jockey_reves pano_mano pito"; Cintura = 0.15f; AgarreD = "frente"; Peinado = PeloCabeza.Corto; break;
                case "bartender": Cosas = "chaleco pano coctelera"; Peinado = PeloCabeza.Mechas; Pelo = negro; Mano = 1.45f; Brazo = 0.52f; AgarreD = "frente"; AgarreI = "frente"; break;
                case "bruja_tarot": Cosas = "turbante mesa_tarot faldon"; Cintura = 0.235f; Guata = 0.05f; OjosDorados = true; SinParpados = true; OjoR = 0.084f; Peinado = PeloCabeza.Nada; AgarreD = "frente"; AgarreI = "frente"; break;
                case "cajera_mcdo": Cosas = "visera cintillo_mic uniforme pestanas"; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x3A1C14); Curado = 0.55f; break;
                case "cajero_pronto": Cosas = "poleron lapiz lector"; Curado = 0.70f; AgarreD = "frente"; break;
                case "chofer_uber": Cosas = "chaleco lentes_nariz"; Guata = 0.05f; Cintura += 0.02f; break;
                case "choma_hackeado": Molde = Molde.Celular; Cosas = "cable"; Pierna = 0.20f; TorsoAlto = 0.10f; PiernaR = 0.030f; BrazoR = 0.018f; Brazo = 0.40f; CabezaX = 0.24f; CabezaY = 0.36f; CabezaZ = 0.07f; OjoY = 0.09f; OjoSep = 0.095f; OjoR = 0.072f; SinParpados = true; Orejas = Oreja.Nada; Peinado = PeloCabeza.Nada; Hocico = 0f; Cachetes = 0f; Boca = 1.3f; break;
                case "dj": Cosas = "audifonos_luz parlante faldon pestanas"; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x00C4E0); Curado = 1.0f; Pelaje = Tinte.De(0x35333A); Cara = Tinte.De(0x6A6672); break;
                case "don_comedia": Cosas = "chaqueta humita_roja microfono"; Cintura += 0.05f; Guata = 0.07f; AgarreD = "boca"; Peinado = PeloCabeza.Atras; Pelo = negro; break;
                case "enfermera_turno": Cosas = "bata_blanca cofia lentes_nariz pestanas labial"; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x5A3426); Curado = 0.12f; OjoR = 0.084f; CejaAlta = 0.5f; Cachetes = 0.035f; break;
                case "farmaceutica": Cosas = "bata_blanca lentes_nariz guante microfono pestanas"; OjoR = 0.092f; OjoSep = 0.100f; Curado = 0.15f; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0xC9CEC9); AgarreI = "boca"; break;
                case "guardia_candelaria": Cosas = "terno lentes_negros audifono_cable lista"; Escala = 1.15f; Hombros = 0.245f; Cintura = 0.215f; Fondo = 0.17f; Pelaje = Tinte.De(0x34343E); Cara = Tinte.De(0x6B6B76); Peinado = PeloCabeza.Corto; Pelo = negro; Mandibula = 0.045f; AgarreI = "frente"; Andar = Andar.Pesado; break;
                case "hartmann": Cosas = "mono_baliza llavero zapatillas_blancas pestanas"; Escala = 1.09f; Pierna = 0.86f; PiernaR = 0.036f; Brazo = 0.78f; BrazoR = 0.026f; Cintura = 0.145f; Hombros = 0.125f; Fondo = 0.12f; Pie = 1.75f; CabezaX = 0.205f; CabezaY = 0.315f; OjoR = 0.084f; Curado = 0.12f; Disparejo = 0.22f; Desvio = 0.42f; CejaAlta = -0.5f; Peinado = PeloCabeza.Enchufado; Pelo = Pelaje.Por(0.8f); Andar = Andar.Nervioso; AgarreI = "frente"; LargoPelo = 0.8f; break;
                case "heladero": Cosas = "gorro_papel carrito corneta delantal"; Peinado = PeloCabeza.Corto; Pelo = Tinte.De(0xB57A92); AgarreD = "frente"; AgarreI = "frente"; break;
                case "influencer": Cosas = "aro_luz palo_selfie pestanas faldon labial"; Peinado = PeloCabeza.Mechas; Pelo = Segundo; Curado = 0.20f; OjoR = 0.082f; AgarreD = "alto"; Cintura = 0.15f; Hombros = 0.125f; break;
                case "la_cobra": Cosas = "capucha_boletas calculadora lentes_nariz pestanas"; Escala = 1.07f; Pierna = 0.56f; Cintura = 0.140f; Hombros = 0.120f; Peinado = PeloCabeza.Nada; Orejas = Oreja.Nada; LargoPelo = 0.55f; Andar = Andar.Culebra; Curado = 0.45f; CejaAlta = -0.4f; break;
                case "la_del_after": Cosas = "lentes_negros bolsa_papas faldon labial"; Peinado = PeloCabeza.Mechas; Pelo = Segundo; AgarreI = "frente"; Curado = 0.7f; break;
                case "la_ex": Cosas = "poleron_grande celular pestanas"; OjoR = 0.090f; OjoSep = 0.098f; Curado = 0.10f; Peinado = PeloCabeza.Mechas; Pelo = Segundo; AgarreD = "frente"; CejaAlta = 0.5f; break;
                case "lomo_de_toro": Molde = Molde.Lomo; Peinado = PeloCabeza.Nada; Orejas = Oreja.Nada; Curado = 0.5f; OjosDorados = true; break;
                case "meta_ai": Cosas = "cara_pantalla aro_ia"; Peinado = PeloCabeza.Nada; LargoPelo = 0.45f; SinParpados = true; Guatita = Pelaje.Por(1.3f); Hocico = 0f; Cachetes = 0f; break;
                case "micrero": Cosas = "bigote camisa_abierta palanca flores"; Guata = 0.07f; Cintura += 0.04f; BrazoR = 0.054f; Peinado = PeloCabeza.Ralo; Pelo = Tinte.De(0x4A4038); AgarreD = "frente"; break;
                case "ninja_pudahuel": Cosas = "cintillo_rojo buzo_negro"; Escala = 1.05f; Pierna = 0.60f; Cintura = 0.145f; Hombros = 0.135f; SinPupila = true; Curado = 0.40f; Cara = Tinte.De(0x35353F); Pelaje = Tinte.De(0x2A2A34); Peinado = PeloCabeza.Nada; CejaAlta = -0.7f; break;
                case "pacos": Cosas = "uniforme_paco chaleco_reflectante gorra_paco radar"; AgarreD = "frente"; Hombros += 0.02f; Curado = 0.25f; break;
                case "promotora": Cosas = "visera_reves chaqueta tabla banano pestanas labial"; AgarreI = "frente"; Curado = 0.08f; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x4A2410); Boca = 1.3f; break;
                case "quiltro": Molde = Molde.Perro; Cosas = "collar"; Escala = 0.92f; Peinado = PeloCabeza.Nada; LargoPelo = 1.5f; Curado = 0.30f; Orejas = Oreja.Nada; CabezaX = 0.15f; CabezaY = 0.145f; CabezaZ = 0.155f; Huevo = 0.05f; OjoR = 0.042f; OjoSep = 0.060f; OjoY = 0.050f; Hocico = 0.135f; Boca = 1.05f; Cara = Pelaje.Por(1.12f); break;
                case "rena": Cosas = "astas tacos nariz_roja labial_corrido pestanas_gigantes colgajos"; Escala = 1.34f; Pierna = 0.52f; PiernaR = 0.080f; Cintura = 0.30f; Hombros = 0.225f; Fondo = 0.24f; Guata = 0.07f; TorsoAlto = 0.36f; BrazoR = 0.058f; Brazo = 0.54f; Mano = 1.3f; CabezaX = 0.245f; CabezaY = 0.32f; CabezaZ = 0.235f; Hocico = 0.085f; Boca = 1.5f; OjoR = 0.086f; OjoSep = 0.098f; Orejas = Oreja.Rena; Guatita = Tinte.De(0xC79A6B); Cara = Tinte.De(0xB07E50); OrejaPunta = Pelaje; Manos = Tinte.De(0x4A2E1C); Pies = Tinte.De(0xE01B2F); LargoPelo = 1.6f; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x5A3820); Curado = 0.50f; Desvio = 0.05f; Andar = Andar.Pesado; break;
                case "rive_mods": Cosas = "poleron capucha notebook migas"; Cintura += 0.05f; Guata = 0.07f; Peinado = PeloCabeza.Nada; Curado = 0.62f; Cara = Tinte.De(0x5C4F78); Pelaje = Tinte.De(0x3A2C58); AgarreI = "frente"; AgarreD = "frente"; break;
                case "segurito": Cosas = "gorro_chico chaleco_reflectante linterna_colores radio papelitos"; Cintura += 0.05f; Guata = 0.07f; Escala = 0.96f; Pierna = 0.42f; AgarreD = "frente"; break;
                case "tia_completo": Cosas = "delantal_mancha pinza cofia pestanas"; Cintura = 0.255f; Hombros = 0.185f; Fondo = 0.205f; Guata = 0.05f; Escala = 1.05f; AgarreD = "alto"; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x5A2A1A); break;
                case "velero": Cosas = "poncho caja_velas vela_cabeza"; Pierna = 0.40f; AgarreI = "frente"; Peinado = PeloCabeza.Ralo; Pelo = Tinte.De(0x8F7A5A); break;
                case "tia_pocha": Cosas = "bata tacos labial_corrido pestanas collar vaso"; Escala = 0.96f; Pierna = 0.42f; Cintura = 0.225f; Guata = 0.045f; Cachetes = 0.040f; Peinado = PeloCabeza.Tubos; Pelo = Tinte.De(0x9A4A2A); Curado = 0.46f; CejaAlta = 0.6f; AgarreD = "frente"; break;
                case "vieja_en_bata": Cosas = "bata chanclas chancla_mano lentes_nariz labial"; Escala = 0.90f; Pierna = 0.40f; Cintura = 0.21f; Guata = 0.03f; Peinado = PeloCabeza.Tubos; Pelo = Tinte.De(0xE8E2DC); Curado = 0.30f; CejaAlta = -0.8f; Inclina = 0.10f; AgarreD = "alto"; Andar = Andar.Encorvado; break;
                case "anfitrion_after": Cosas = "camisa delantal toalla_papel posavasos"; Cintura = 0.150f; Hombros = 0.135f; Escala = 1.03f; AgarreD = "frente"; Peinado = PeloCabeza.Peinado; Pelo = Tinte.De(0x33302C); Curado = 0.20f; CejaAlta = 0.4f; break;
                case "choro_copec": Cosas = "toalla mostaza servilletero guantes_box"; Escala = 0.93f; Hombros += 0.02f; Peinado = PeloCabeza.Parado; Pelo = Segundo; Manos = Tinte.De(0xC0272D); CejaAlta = -0.8f; Curado = 0.30f; Andar = Andar.Trote; break;
                case "curao_bandejon": Cosas = "camisa_abierta manubrio flor_oreja"; Curado = 0.80f; Desvio = 0.34f; AgarreD = "frente"; AgarreI = "frente"; Peinado = PeloCabeza.Aplastado; Pelo = Tinte.De(0x4A2A24); Andar = Andar.Echado; break;
                case "del_cobs": Cosas = "polera_rugby barro vincha pelota_mano calcetas"; Escala = 1.12f; Hombros = 0.245f; Cintura = 0.215f; Fondo = 0.18f; Mandibula = 0.05f; BrazoR = 0.044f; PiernaR = 0.060f; Peinado = PeloCabeza.Corto; Pelo = Tinte.De(0x4A2A1A); AgarreD = "costado"; Curado = 0.6f; break;
                case "funado_cobs": Cosas = "polera_rugby oreja_vendada bucal calcetas"; Escala = 1.14f; Hombros = 0.255f; Cintura = 0.210f; Fondo = 0.18f; Mandibula = 0.06f; BrazoR = 0.050f; PiernaR = 0.062f; Peinado = PeloCabeza.Corto; Pelo = Tinte.De(0x2A1A12); CejaAlta = -0.9f; Curado = 0.28f; Andar = Andar.Pesado; break;
                case "dependiente_liquidos": Cosas = "pechera lapiz mate"; AgarreI = "frente"; Peinado = PeloCabeza.Peinado; Pelo = Tinte.De(0x2C3A3A); Curado = 0.42f; break;
                case "el_monje": Cosas = "chaleco_inflable mocasines llavero"; Peinado = PeloCabeza.Peinado; Pelo = Tinte.De(0xC79A4E); Curado = 0.55f; CejaAlta = 0.6f; Inclina = -0.10f; AgarreI = "frente"; break;
                case "el_pegote": Cosas = "vaso_vacio camisa"; Inclina = 0.30f; AgarreD = "frente"; Curado = 0.48f; Peinado = PeloCabeza.Atras; Pelo = Tinte.De(0x5A4326); break;
                case "el_regador": Cosas = "polera_mojada servilleta"; Cachetes = 0.065f; Boca = 1.7f; AgarreD = "frente"; Curado = 0.40f; Peinado = PeloCabeza.Aplastado; Pelo = Tinte.De(0x2F4152); break;
                case "el_wajeado": Cosas = "waja zapato_uno letrero_mojado"; Curado = 0.95f; Desvio = 0.36f; Peinado = PeloCabeza.Aplastado; Pelo = Tinte.De(0x4A5230); Andar = Andar.Echado; break;
                case "la_que_jotea": Cosas = "chaqueta_lentejuelas cartera zapatillas lapiz_mano pestanas labial faldon"; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x5B2A3A); Curado = 0.28f; OjoR = 0.082f; Cintura = 0.155f; Hombros = 0.130f; AgarreD = "frente"; break;
                case "vago_disco": Cosas = "abrigo bufanda_rayas reposera_lado"; Escala = 1.02f; Peinado = PeloCabeza.Chascon; Pelo = Tinte.De(0x5A4A32); Curado = 0.62f; LargoPelo = 1.2f; Inclina = 0.08f; Andar = Andar.Echado; break;
                case "vende_mota": Cosas = "poleron capucha lentes_negros"; Mano = 1.9f; Manos = Tinte.Mezcla(Pelaje, Tinte.De(0xF3E2C8), 0.35f); Peinado = PeloCabeza.Nada; Andar = Andar.Normal; Curado = 0.75f; AgarreD = "saludo"; Inclina = 0.06f; break;
                // la gente que camina (ModuloPeatones): pintas distintas, que se lean de lejos
                case "peaton_micro": Cosas = "gorro bufanda cartera"; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x4A2A1A); Escala = 0.96f; Cintura += 0.02f; Curado = 0.22f; CejaAlta = 0.3f; break;
                case "peaton_pucho": Cosas = "chaqueta jockey pucho"; AgarreD = "boca"; Peinado = PeloCabeza.Corto; Pelo = Tinte.De(0x2E2A24); Curado = 0.40f; Inclina = 0.06f; Andar = Andar.Echado; break;
                case "peaton_celular": Cosas = "abrigo celular"; AgarreD = "boca"; Peinado = PeloCabeza.Peinado; Pelo = Tinte.De(0x3A2C22); Escala = 1.04f; Pierna = 0.54f; Curado = 0.25f; Boca = 1.3f; break;
                case "peaton_curado": Cosas = "camisa_abierta vaso pulsera"; Curado = 0.86f; Desvio = 0.34f; Disparejo = 0.30f; Peinado = PeloCabeza.Chascon; Pelo = Tinte.De(0x6B3A22); Andar = Andar.Echado; Inclina = 0.12f; break;
                case "peaton_turno": Cosas = "chaleco_reflectante mochila gorro_chico"; Peinado = PeloCabeza.Corto; Pelo = Tinte.De(0x23201C); Hombros += 0.02f; Curado = 0.48f; Andar = Andar.Compas; break;
                case "peaton_trote": Cosas = "visera audifonos zapatillas"; Peinado = PeloCabeza.Mechas; Pelo = Tinte.De(0x2A1A14); Cintura = 0.15f; Hombros = 0.13f; Pierna = 0.56f; Curado = 0.10f; Andar = Andar.Trote; break;
                case "peaton_pan": Cosas = "boina chaleco bolsa_pan"; AgarreI = "frente"; Escala = 0.93f; Pierna = 0.44f; Inclina = 0.14f; Peinado = PeloCabeza.Ralo; Pelo = Tinte.De(0xDAD6CE); LargoPelo = 0.8f; Curado = 0.20f; Andar = Andar.Encorvado; break;
                case "viejo_120": Cosas = "boina baston medalla guantes_box cejas_viejo"; Escala = 0.92f; Pierna = 0.42f; Inclina = 0.30f; Cintura = 0.165f; Peinado = PeloCabeza.Ralo; Pelo = Tinte.De(0xF2F2F2); LargoPelo = 0.7f; Curado = 0.60f; AgarreD = "apoyo"; Andar = Andar.Encorvado; Manos = Tinte.De(0x7A4A2A); break;
            }
        }
    }
}
