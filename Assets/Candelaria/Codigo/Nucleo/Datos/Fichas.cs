using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Amigo jugable. Sale de personajes.json (generado desde los .md).</summary>
    public sealed class FichaJugable
    {
        public int Indice;
        public string Id = "", Nombre = "", Titulo = "", CasaCalle = "", ColorPelaje = "#c98f5a", ColorSecundario = "#e8d2b0", Pelo = "", Accesorio = "", Silueta = "", Descripcion = "";
        public List<string> Apodos = new List<string>();
        public float VozTono = 1f;
        public int Velocidad = 3, Aguante = 3, Suerte = 3, Higado = 3, Labia = 3;
        public string PoderId = "", PoderNombre = "", PoderDescripcion = "", ItemInicial = "", ItemEfecto = "", Debilidad = "", Helado = "", NpcPrioridad = "seguir", Rivalidad = "", Socio = "";
        public float PoderRadio, PoderDuracion, PoderRecarga = 40f, NpcRareza = 0.5f;
        public List<string> Frases = new List<string>(), FrasesPoder = new List<string>(), FrasesBotado = new List<string>(), FrasesRescate = new List<string>(), FrasesReja = new List<string>();
        /// <summary>Multiplicador desde un atributo 1..5 (3 = neutro).</summary>
        public static float Mult(int atributo, float porPunto) { return 1f + (atributo - 3) * porPunto; }
        /// <summary>Copia para prestarle otro poder a un monito por un rato (mismo Id e Indice, listas compartidas).</summary>
        public FichaJugable Copia() { return (FichaJugable)MemberwiseClone(); }
    }

    /// <summary>Personaje no jugable. Sale de personajes.json.</summary>
    public sealed class FichaNpc
    {
        public int Indice;
        public string Id = "", Nombre = "", Clase = "ambiente", Titulo = "", Hora = "", ColorPelaje = "#8a6f5a", ColorSecundario = "#d8c0a0", Accesorio = "", Efecto = "", ComoSeVence = "", Descripcion = "";
        public List<string> Apodos = new List<string>(), Donde = new List<string>(), Da = new List<string>(), Quita = new List<string>();
        public float VozTono = 1f, Vida = 60f, Velocidad = 4f, Vision = 16f, Dano = 10f, EfectoDuracion = 5f, Probabilidad = 0.5f;
        public List<string> Frases = new List<string>(), FrasesAtaque = new List<string>(), FrasesDerrota = new List<string>();
        public bool Hostil { get { return Clase == "enemiga" || Clase == "jefa"; } }
        /// <summary>Gente de relleno que camina por la calle (fichas peaton_*): la maneja ModuloPeatones y no cuenta para el tope del director.</summary>
        public bool Relleno { get { return Id.StartsWith("peaton_", StringComparison.Ordinal); } }
    }

    public sealed class Catalogo
    {
        public readonly List<FichaJugable> Jugables = new List<FichaJugable>();
        public readonly List<FichaNpc> Npcs = new List<FichaNpc>();
        /// <summary>Resumen del archivo de donde salió. 0 = armado a mano.</summary>
        public int Huella { get; private set; }
        readonly Dictionary<string, FichaJugable> j = new Dictionary<string, FichaJugable>();
        readonly Dictionary<string, FichaNpc> n = new Dictionary<string, FichaNpc>();
        public FichaJugable Jugable(string id) { FichaJugable f; return id != null && j.TryGetValue(id, out f) ? f : null; }
        public FichaNpc Npc(string id) { FichaNpc f; return id != null && n.TryGetValue(id, out f) ? f : null; }
        public void Agregar(FichaJugable f) { f.Indice = Jugables.Count; Jugables.Add(f); j[f.Id] = f; }
        public void Agregar(FichaNpc f) { f.Indice = Npcs.Count; Npcs.Add(f); n[f.Id] = f; }

        public static Catalogo Leer(string json)
        {
            Json d = Json.Leer(json); Catalogo c = new Catalogo { Huella = Protocolo.DeTexto(json) };
            foreach (Json x in d["jugables"].Lista)
                c.Agregar(new FichaJugable
                {
                    Id = x["id"].S(), Nombre = x["nombre"].S(), Titulo = x["titulo"].S(), Apodos = x["apodos"].Textos(), CasaCalle = x["casa_calle"].S(),
                    ColorPelaje = x["color_pelaje"].S("#c98f5a"), ColorSecundario = x["color_secundario"].S("#e8d2b0"), Pelo = x["pelo"].S(), Accesorio = x["accesorio"].S(), Silueta = x["silueta"].S(),
                    VozTono = x["voz_tono"].F(1f), Velocidad = x["velocidad"].I(3), Aguante = x["aguante"].I(3), Suerte = x["suerte"].I(3), Higado = x["higado"].I(3), Labia = x["labia"].I(3),
                    PoderId = x["poder_id"].S(), PoderNombre = x["poder_nombre"].S(), PoderDescripcion = x["poder_descripcion"].S(), PoderRadio = x["poder_radio"].F(), PoderDuracion = x["poder_duracion"].F(), PoderRecarga = x["poder_recarga"].F(40f),
                    ItemInicial = x["item_inicial"].S(), ItemEfecto = x["item_efecto"].S(), Debilidad = x["debilidad"].S(), Helado = x["helado"].S(),
                    Frases = x["frases"].Textos(), FrasesPoder = x["frases_poder"].Textos(), FrasesBotado = x["frases_botado"].Textos(), FrasesRescate = x["frases_rescate"].Textos(), FrasesReja = x["frases_reja"].Textos(),
                    NpcPrioridad = x["npc_prioridad"].S("seguir"), NpcRareza = x["npc_rareza"].F(0.5f), Rivalidad = x["rivalidad"].S(), Socio = x["socio"].S(), Descripcion = x["descripcion"].S()
                });
            foreach (Json x in d["npcs"].Lista)
                c.Agregar(new FichaNpc
                {
                    Id = x["id"].S(), Nombre = x["nombre"].S(), Clase = x["clase"].S("ambiente"), Titulo = x["titulo"].S(), Apodos = x["apodos"].Textos(), Donde = Varios(x["donde"]), Hora = x["hora"].S(),
                    ColorPelaje = x["color_pelaje"].S("#8a6f5a"), ColorSecundario = x["color_secundario"].S("#d8c0a0"), Accesorio = x["accesorio"].S(), VozTono = x["voz_tono"].F(1f), Vida = x["vida"].F(60f), Velocidad = x["velocidad"].F(4f),
                    Vision = x["vision"].F(16f), Dano = x["dano"].F(10f), Efecto = x["efecto"].S(), EfectoDuracion = x["efecto_duracion"].F(5f), Probabilidad = x["probabilidad"].F(0.5f), Da = Varios(x["da"]), Quita = Varios(x["quita"]),
                    ComoSeVence = x["como_se_vence"].S(), Frases = x["frases"].Textos(), FrasesAtaque = x["frases_ataque"].Textos(), FrasesDerrota = x["frases_derrota"].Textos(), Descripcion = x["descripcion"].S()
                });
            c.AgregarInvocados(); return c;
        }
        /// <summary>Personajes que no están en personajes.json: el soldadito del poder de Risv y el curado genérico de rondas, fiestas y carreras. Van al final para no mover los índices, iguales en la sala y en el cliente.</summary>
        public void AgregarInvocados()
        {
            if (Npc("maximini") != null) return;
            Agregar(new FichaNpc
            {
                Id = "maximini", Nombre = "Maximini", Clase = "aliado", Titulo = "Soldadito italiano de 40 cm", ColorPelaje = "#3f6b46", ColorSecundario = "#e7d3a8", Accesorio = "casco y mostacho", VozTono = 1.4f, Vida = 3f, Velocidad = 3f, Vision = 25f, Dano = 5f, Probabilidad = 0f,
                Frases = new List<string> { "Avanti!", "Attenti!", "Ma che fai?", "Uno, due, uno, due!" }, FrasesAtaque = new List<string> { "Prendi questo!", "In guardia!" }, FrasesDerrota = new List<string> { "Mamma mia...", "Arrivederci, soldato" }
            });
            Agregar(new FichaNpc
            {
                Id = "colado", Nombre = "El Colado", Clase = "ambiente", Titulo = "yo venía con otro grupo", ColorPelaje = "#a9886a", ColorSecundario = "#7fb3a6", Accesorio = "vaso plástico y una pulsera de otra fiesta", Vida = 60f, Velocidad = 3.6f, Vision = 12f, Dano = 0f, Probabilidad = 0f,
                Descripcion = "El que está en todas y no conoce a nadie.", Frases = new List<string> { "¿Tú conocí al dueño?", "Yo venía con otro grupo", "¿Queda hielo?", "¡Uuuuh!", "Esto en mi época era distinto" }
            });
        }
        static List<string> Varios(Json x) { if (x.EsLista) return x.Textos(); List<string> r = new List<string>(); if (x.Existe && x.S() != "") foreach (string p in x.S().Split(',')) r.Add(p.Trim()); return r; }
    }
}
