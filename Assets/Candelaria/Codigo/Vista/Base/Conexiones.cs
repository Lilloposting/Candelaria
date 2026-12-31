using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>
    /// Los cables entre sistemas que no se conocen: luces de la ciudad y de las paradas con el ambiente, sonidos de los minijuegos y del amanecer, y quién mueve la cámara. Los de la interfaz están en EnchufesUI, los de la disco en EnchufesHub y los de la ola 2 en EnchufesOla2.
    /// No tiene reglas ni dibuja nada: si un sistema no está, se borra su línea.
    /// </summary>
    public sealed class Conexiones : Sistema
    {
        protected override void Crear()
        {
            SistemaAtmosfera.Faroles = Faroles;
            SistemaMinis.Sonar += SonidoMini;
            // cámara: mareo y campo del ambiente, remezones de los efectos, altura de cada cuerpo y la portada, que se la queda en el menú
            SistemaCamara.Vaiven = () => SistemaAtmosfera.Vaiven; SistemaCamara.CampoExtra = () => SistemaAtmosfera.CampoExtra; SistemaCamara.Temblor = () => SistemaEfectos.Temblor;
            SistemaCamara.Cabeza = id => SistemaMonitos.Yo != null && SistemaMonitos.Yo.SeVe(id) ? SistemaMonitos.Yo.Cabeza(id) : (Vector3?)null;
            SistemaCamara.Disco = () => SistemaPortada.Yo != null && SistemaPortada.Yo.Disco != null ? SistemaPortada.Yo.Disco() : null;
            SistemaCamara.Ceder(() => SistemaPortada.Yo != null && SistemaPortada.Yo.Activa); SistemaCamara.Ceder(() => SistemaSalida.Yo != null && SistemaSalida.Yo.Activa); SistemaCamara.Ceder(() => SistemaHub.Yo != null && SistemaHub.Yo.CamaraMia); SistemaCamara.Ceder(Amanece);
            // el amanecer tapa todo: Esc lo salta y no abre la pausa
            if (SistemaUI.Yo != null) SistemaUI.Yo.Ocupa(Amanece); if (SistemaAmanecer.Yo != null) SistemaAmanecer.Yo.Sonar = k => SistemaAudio.Tocar(k);
            // los letreros de las paradas alumbran la vereda
            SistemaInteriores.AgregarLuz = (p, c, alcance, fuerza) => SistemaAtmosfera.AgregarLuz(TipoLuz.Letrero, p, c, alcance, fuerza); SistemaInteriores.QuitarLuz = SistemaAtmosfera.QuitarLuz;
            // botones del mando que abren pantallas o marcan lo que se mira
            SistemaEntrada.Pedir = que => { if (que == "marcar") { if (SistemaPlan.Yo != null && J.Partida != null && J.Partida.Run != null && J.Partida.Run.Fase == Fase.Run) SistemaPlan.Yo.MarcarMirada(); } else if (SistemaUI.Yo != null) SistemaUI.Yo.Pedir(que); };
        }

        static bool Amanece() { return SistemaAmanecer.Yo != null && SistemaAmanecer.Yo.Mostrando; }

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

        // ---------- mini poderes ----------
        struct Pinta { public string Clave; public float N; public Pinta(string k, float n) { Clave = k; N = n; } }
        /// <summary>Lo que avisan los mini poderes ("mini_…", contrato) → efectos que ya existen, para que se note cuándo están pasando. Los que no salen aquí ya mandan además uno normal o son solo de la tarjeta (mini_carga).</summary>
        static readonly Dictionary<string, Pinta> pintas = new Dictionary<string, Pinta>
        {
            { "mini_bola", new Pinta("polvo", 1.6f) }, { "mini_palos", new Pinta("estrellas", 1f) }, { "mini_rabia", new Pinta("enojo", 0f) }, { "mini_regador", new Pinta("salpicon", 3f) }, { "mini_lata", new Pinta("notas", 0f) }, { "mini_rebote", new Pinta("onda", 1.6f) },
            { "mini_llanto", new Pinta("salpicon", 1.5f) }, { "mini_pena", new Pinta("mareo", 0f) }, { "mini_stickers", new Pinta("confeti", 0f) }, { "mini_cerro", new Pinta("polvo", 1f) }, { "mini_touch", new Pinta("susto", 0f) }, { "mini_compas", new Pinta("notas", 0f) },
            { "mini_tren", new Pinta("humo", 0.5f) }, { "mini_linea", new Pinta("polvo", 0.8f) }, { "mini_costra", new Pinta("escudo", 0.9f) }, { "mini_nel", new Pinta("escudo", 1.2f) }, { "mini_vaso", new Pinta("burbujas", 0f) }, { "mini_gancho", new Pinta("golpe", 0f) },
            { "mini_punteado", new Pinta("humo", 0.5f) }, { "mini_aparece", new Pinta("teleport", 0f) }, { "mini_pez", new Pinta("susto", 0f) }, { "mini_solo", new Pinta("duda", 0f) }
        };
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Efecto || e.Txt == null || !e.Txt.StartsWith("mini_", System.StringComparison.Ordinal) || J.Partida == null) return; EntidadVista v = J.Partida.Buscar(e.A); Vector3 p = v != null ? v.Pos.U() : e.Pos.U();
            if (e.Txt == "mini_costra" && e.N < 0f) { SistemaEfectos.Lanzar("vidrio", p, 1f, e.A); return; } if (e.N <= 0f && e.Txt != "mini_pez") return;        // 0 = se acabó; en mini_pez es un rumbo
            if (e.Txt == "mini_chorro") { Vector3 d = v != null ? Mate.Dir(v.Rumbo).U() : Vector3.forward; for (float m = 1.2f; m <= e.N; m += 1.1f) SistemaEfectos.Lanzar("salpicon", p + d * m, 1.5f); return; }
            Pinta x; if (pintas.TryGetValue(e.Txt, out x)) SistemaEfectos.Lanzar(x.Clave, p, x.N, e.A);
        }

        /// <summary>Terminó una noche: se deja armando el pueblo de la siguiente.</summary>
        public override void PartidaCerrada() { Arranque.AdelantarMundo(); }
    }
}
