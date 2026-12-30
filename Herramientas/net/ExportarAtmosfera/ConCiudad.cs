#if CON_CIUDAD
using System;
using System.Collections.Generic;
using System.IO;
using Cande.Ciudad;
using Cande.Vista;

namespace Cande.Pruebas
{
    /// <summary>El pueblo de verdad con el cielo, los faroles y la lluvia de este módulo. Las mallas las exporta VerCiudad; aquí salen las luces y las tomas.</summary>
    public static partial class ExportarAtmosfera
    {
        /// <summary>Qué focos de la ciudad son faroles: los altos, anchos y cálidos. Los demás son vitrinas, letreros o reflectores que ya brillan solos.</summary>
        static bool EsFarol(in FocoC f) { return f.Pos.Y > 6.1f && f.Radio >= 14f && Tinta.B(f.Color) < Tinta.G(f.Color); }
        static void ConCiudad(string dir, string mapa)
        {
            Constructor c = new Constructor(Plano.Leer(File.ReadAllText(mapa))); c.Todo(); List<FocoC> faroles = c.Focos.FindAll(f => EsFarol(f)); Console.WriteLine("faroles " + faroles.Count + " de " + c.Focos.Count + " focos");
            Func<Toma, PresupuestoLuces> luces = t =>
            {
                PresupuestoLuces l = new PresupuestoLuces(24); foreach (FocoC f in faroles) l.Agregar(new FuenteLuz { Tipo = TipoLuz.Foco, Pos = f.Pos, Color = new TinteAire(Tinta.R(f.Color), Tinta.G(f.Color), Tinta.B(f.Color)), Alcance = 18f, Fuerza = 34f, Suelo = f.Pos.Y - 6.2f, SoloHalo = !t.Nombre.Contains("doble") });
                return l;
            };
            Texturas(dir); Escribir(dir, new List<Toma>
            {
                new Toma { Nombre = "p_noche", Ciudad = true, Calle = false, Cam = new V3(-3.4f, 1.9f, -40f), Mira = new V3(4.5f, 2.6f, -70f) }, new Toma { Nombre = "p_noche_doble", Ciudad = true, Calle = false, Cam = new V3(-3.4f, 1.9f, -40f), Mira = new V3(4.5f, 2.6f, -70f) },
                new Toma { Nombre = "p_avenida", Ciudad = true, Calle = false, Cam = new V3(4.6f, 1.9f, 74f), Mira = new V3(-1.5f, 2.9f, 110f) }, new Toma { Nombre = "p_lluvia", Ciudad = true, Calle = false, Llueve = 1f, Cam = new V3(4.6f, 1.9f, 74f), Mira = new V3(-1.5f, 2.9f, 110f) }, new Toma { Nombre = "p_niebla", Ciudad = true, Calle = false, Niebla = 1f, Cam = new V3(4.6f, 1.9f, 74f), Mira = new V3(-1.5f, 2.9f, 110f) },
                new Toma { Nombre = "p_corte", Ciudad = true, Calle = false, Corte = 1f, Cam = new V3(4.6f, 1.9f, 74f), Mira = new V3(-1.5f, 2.9f, 110f) }, new Toma { Nombre = "p_farol", Ciudad = true, Calle = false, Cam = new V3(-2f, 1.8f, 6f), Mira = new V3(-7f, 4.6f, 16f) },
                new Toma { Nombre = "p_curado", Ciudad = true, Calle = false, Curadera = 95f, T = 5f, Cam = new V3(4.6f, 1.9f, 74f), Mira = new V3(-1.5f, 2.9f, 110f) }, new Toma { Nombre = "p_alba", Ciudad = true, Calle = false, Hora = 6.55f, Cam = new V3(-4.6f, 2.2f, 30f), Mira = new V3(6f, 4f, 50f) }, new Toma { Nombre = "p_sol", Ciudad = true, Calle = false, Hora = 7.12f, Cam = new V3(-4.6f, 2.2f, 30f), Mira = new V3(6f, 4f, 50f) },
                new Toma { Nombre = "p_cerro", Ciudad = true, Calle = false, Cam = new V3(-196f, 34f, 40f), Mira = new V3(-60f, 4f, 40f) }, new Toma { Nombre = "p_cerro_sol", Ciudad = true, Calle = false, Hora = 7.3f, Cam = new V3(-196f, 34f, 40f), Mira = new V3(-60f, 14f, 40f) },
            }, luces);
        }
    }
}
#endif
