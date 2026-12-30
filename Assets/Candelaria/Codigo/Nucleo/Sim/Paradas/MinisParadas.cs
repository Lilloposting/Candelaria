using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Un minijuego pedido por una parada. Tipo y Dato: los de ENCUENTROS.md, parte 3 (los dibuja SistemaMinis).</summary>
    public struct PedidoMini
    {
        public string Tipo, Titulo, Instruccion, Dato;
        /// <summary>Dificultad base y extra; la curadera la suma quien lo abre.</summary>
        public float Base, Extra;
    }

    /// <summary>Quien sabe abrir minijuegos. ModuloParadas trae uno propio (MinisParadas); para usar el de encuentros basta implementar esto ahí y poner ModuloParadas.Minis.</summary>
    public interface IMinijuegos
    {
        /// <summary>Le abre el minijuego. Al terminar llama una sola vez a listo(monito, puntaje): 0..100, o −1 si lo interrumpieron. False si ya tenía uno abierto o no se puede.</summary>
        bool Abrir(Monito m, PedidoMini p, Action<Monito, float> listo);
        bool Abierto(Monito m);
        /// <summary>Lo cierra sin ganador.</summary>
        void Cerrar(Monito m);
    }

    /// <summary>
    /// Versión simple que funciona sola: manda el evento Mini de siempre (con A = 100 o más para no chocar con los encuentros), espera el mensaje "mini", revisa los tiempos y cierra con MiniFin.
    /// A la máquina no le abre pantalla: le calcula el puntaje de ENCUENTROS.md.
    /// </summary>
    public sealed class MinisParadas : IMinijuegos
    {
        sealed class Juego { public Monito M; public int Slot, Id; public string Tipo; public float T, Min, Max; public bool Pantalla; public Action<Monito, float> Listo; }
        struct Tabla { public string Tipo; public float Min, Max, Gana, Medias; }
        static readonly Tabla[] Tipos =
        {
            new Tabla { Tipo = "cornetes", Min = 3, Max = 35, Gana = 56, Medias = 45 }, new Tabla { Tipo = "preguntas", Min = 3, Max = 26, Gana = 70, Medias = 50 }, new Tabla { Tipo = "mano", Min = 4, Max = 20, Gana = 60, Medias = 25 },
            new Tabla { Tipo = "beerpong", Min = 4, Max = 32, Gana = 50, Medias = 25 }, new Tabla { Tipo = "baile", Min = 10, Max = 26, Gana = 65, Medias = 45 }, new Tabla { Tipo = "scrum", Min = 2, Max = 18, Gana = 58, Medias = 43 },
            new Tabla { Tipo = "banquita", Min = 1, Max = 17, Gana = 60, Medias = 36 }, new Tabla { Tipo = "fondo_blanco", Min = 5, Max = 14, Gana = 80, Medias = 55 }
        };
        static Tabla De(string tipo) { foreach (Tabla t in Tipos) if (t.Tipo == tipo) return t; return new Tabla { Tipo = tipo, Min = 1, Max = 25, Gana = 60, Medias = 40 }; }
        /// <summary>1 ganó, 0,5 a medias, 0 perdió, −1 interrumpido.</summary>
        public static float Resultado(string tipo, float puntaje) { Tabla t = De(tipo); return puntaje < 0f ? -1f : puntaje >= t.Gana ? 1f : puntaje >= t.Medias ? 0.5f : 0f; }
        public static float DeMaquina(Monito m, Azar az) { return Mate.Limitar(60f + 8f * (m.Ficha.Suerte - 3) - 0.35f * Math.Max(0f, m.Curadera - 50f) + az.Entre(-18f, 18f), 0f, 100f); }

        /// <summary>Lo que se demora la pantalla en abrir y cerrar, más la red.</summary>
        const float Margen = 6f;
        readonly Sala S; readonly Func<Monito, bool> maquina; readonly List<Juego> juegos = new List<Juego>(); int sig = 100;
        public MinisParadas(Sala s, Func<Monito, bool> esMaquina) { S = s; maquina = esMaquina; S.AlMensaje += AlMensaje; }
        public void Limpiar() { juegos.Clear(); sig = 100; }

        public bool Abierto(Monito m) { foreach (Juego j in juegos) if (j.M == m) return true; return false; }
        public bool Abrir(Monito m, PedidoMini p, Action<Monito, float> listo)
        {
            if (!m.EnPie || m.Mini != "" || Abierto(m)) return false; Tabla t = De(p.Tipo); int humanos = 0; foreach (Asiento a in S.Asientos) if (a != null && !a.EsBot) humanos++;
            Juego j = new Juego { M = m, Slot = m.Jugador, Id = sig++, Tipo = p.Tipo, Min = t.Min, Max = t.Max, Listo = listo, Pantalla = !maquina(m) }; juegos.Add(j); if (sig > 30000) sig = 100;
            float n = Mate.Limitar(p.Base + 0.35f * Mate.Uno((m.Curadera - 40f) / 60f) + p.Extra - (humanos <= 1 ? 0.1f : 0f), 0.05f, 0.95f);
            if (j.Pantalla) { m.Mini = p.Tipo; S.Emitir(new Evento { Tipo = TipoEvento.Mini, Para = j.Slot, A = j.Id, N = n, B = S.Azar.Entre(1, int.MaxValue), Pos = m.Pos, Txt = p.Tipo + "|" + p.Titulo + "|" + p.Instruccion + "|" + p.Dato }); }
            return true;
        }
        public void Cerrar(Monito m) { for (int i = 0; i < juegos.Count; i++) if (juegos[i].M == m) { Fin(juegos[i], -1f); return; } }
        void AlMensaje(int slot, MensajeCliente e)
        {
            if (e.Tipo != "mini" || S.Fase != Fase.Run) return;
            for (int i = 0; i < juegos.Count; i++) { Juego j = juegos[i]; if (j.Pantalla && j.Slot == slot && j.Tipo == e.Txt) { Fin(j, j.T < j.Min || j.T > j.Max + Margen ? 0f : Mate.Limitar(e.A, 0, 100)); return; } }
        }
        /// <summary>El empujón de un amigo no saca del minijuego: le mueve la pantalla (el evento Golpe llega igual). Se cubre solo el tick del golpe, como en encuentros.</summary>
        void Atajar()
        {
            if (juegos.Count == 0) return; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (!o.EnPie || !o.Apreto(Boton.Golpe) || o.EsperaGolpe > Reglas.Dt) continue; for (int k = 0; k < juegos.Count; k++) if (juegos[k].M != o && V3.Dist(juegos[k].M.Mov.Pos, o.Mov.Pos) < 3f) juegos[k].M.Poner("escudo", Reglas.Dt * 2.5f); }
        }
        public void Tick(float dt)
        {
            Atajar();
            for (int i = juegos.Count - 1; i >= 0; i--)
            {
                if (i >= juegos.Count) continue; Juego j = juegos[i]; j.T += dt; Monito m = j.M;
                if (!m.EnPie || m.Mov.Estado == Estado.Flop && j.T > 0.2f || m.Jugador != j.Slot || j.Pantalla && maquina(m)) { Fin(j, -1f); continue; }
                m.Quieto = 0f; if (!j.Pantalla) { m.Poner("quieto", 0.1f); if (j.T >= Math.Max(2f, j.Min)) Fin(j, DeMaquina(m, S.Azar)); } else if (j.T > j.Max + Margen) Fin(j, 0f);
            }
        }
        void Fin(Juego j, float puntaje)
        {
            juegos.Remove(j); float r = Resultado(j.Tipo, puntaje);
            if (j.Pantalla) { if (j.M.Mini == j.Tipo) j.M.Mini = ""; if (j.Slot >= 0) S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Para = j.Slot, Txt = j.Tipo, N = r }); }
            if (j.Listo != null) j.Listo(j.M, puntaje);
        }
    }
}
