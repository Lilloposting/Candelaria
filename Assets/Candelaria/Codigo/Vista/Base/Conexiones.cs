using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Los cables entre sistemas que no se conocen: luces de la ciudad con el ambiente, items de la sala con los monitos y sonidos de los minijuegos. Los de la interfaz están en EnchufesUI.
    /// No tiene reglas ni dibuja nada: si un sistema no está, se borra su línea.
    /// </summary>
    public sealed class Conexiones : Sistema
    {
        protected override void Crear()
        {
            SistemaAtmosfera.Faroles = Faroles;
            SistemaMonitos.ItemDeVariante = x => { ItemInfo i = CatalogoItems.DeVariante((byte)x); return i != null ? i.Id : null; };
            SistemaMinis.Sonar += SonidoMini;
            // la cámara lee sola SistemaEfectos.Temblor, SistemaAtmosfera.Vaiven y CampoExtra
        }

        /// <summary>
        /// La ciudad ya pinta la luz de sus faroles en el suelo: el ambiente solo les pone el halo. Se le pregunta hasta que estén armados.
        /// El corte deja afuera letreros y reflectores: los faroles son los altos, anchos y anaranjados.
        /// </summary>
        static bool Faroles()
        {
            SistemaCiudad c = SistemaCiudad.Yo; if (c == null || c.Focos.Count == 0) return false;
            foreach (Cande.Ciudad.FocoC f in c.Focos)
            {
                float r = Cande.Ciudad.Tinta.R(f.Color), g = Cande.Ciudad.Tinta.G(f.Color), b = Cande.Ciudad.Tinta.B(f.Color);
                if (f.Pos.Y > 6.1f && f.Radio >= 14f && b < g) SistemaAtmosfera.AgregarHalo(TipoLuz.Foco, f.Pos.U(), new Color(r, g, b));
            }
            return true;
        }

        struct Eco { public string Clave; public float Vol; public Eco(string k, float v) { Clave = k; Vol = v; } }
        /// <summary>Claves propias de los minijuegos → banco de sonidos. Las que no están aquí ya tienen el mismo nombre.</summary>
        static readonly Dictionary<string, Eco> ecos = new Dictionary<string, Eco>
        {
            { "mini_abre", new Eco("item", 0.9f) }, { "mini_ya", new Eco("silbato", 0.55f) }, { "mini_cierra", new Eco("clic", 0.6f) }, { "mini_aviso", new Eco("aviso", 0.7f) }, { "mini_toque", new Eco("mover", 0.6f) },
            { "mini_bien", new Eco("reja_acierto", 0.9f) }, { "mini_mal", new Eco("reja_falla", 0.8f) }, { "mini_tic", new Eco("cuenta", 0.7f) }, { "mini_medias", new Eco("aviso", 0.9f) }, { "mini_gano", new Eco("victoria", 1f) }, { "mini_perdio", new Eco("trombon", 0.8f) },
            { "pulso", new Eco("bombo", 0.5f) }, { "medio", new Eco("mover", 0.4f) }, { "barra", new Eco("compra", 0.6f) }, { "bostezo", new Eco("mareo", 0.6f) }, { "palmada", new Eco("manotazo", 1f) }
        };
        static void SonidoMini(string k) { Eco e; if (ecos.TryGetValue(k, out e)) SistemaAudio.Tocar(e.Clave, e.Vol); else SistemaAudio.Tocar(k); }

        /// <summary>Terminó una noche: se deja armando el pueblo de la siguiente.</summary>
        public override void PartidaCerrada() { Arranque.AdelantarMundo(); }
    }
}
