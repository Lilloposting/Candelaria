using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Un minijuego pedido por una parada: el juego (armado con Minis) y qué tan difícil.</summary>
    public struct PedidoMini
    {
        public JuegoMini Juego;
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
    /// Los tiempos y los cortes son los de la tabla Minis. A la máquina no le abre pantalla: le calcula el puntaje.
    /// </summary>
    public sealed class MinisParadas : IMinijuegos
    {
        sealed class Juego { public Monito M; public int Slot, Id; public JuegoMini J; public float T, Min, Max; public bool Pantalla; public Action<Monito, float> Listo; }
        /// <summary>1 ganó, 0,5 a medias, 0 perdió, −1 interrumpido.</summary>
        public static float Resultado(JuegoMini j, float puntaje) { return puntaje < 0f ? -1f : Minis.Resultado(j, (int)puntaje); }

        /// <summary>Lo que se demora la pantalla en abrir y cerrar, más la red.</summary>
        const float Margen = 6f;
        readonly Sala S; readonly Func<Monito, bool> maquina; readonly List<Juego> juegos = new List<Juego>(); int sig = 100;
        public MinisParadas(Sala s, Func<Monito, bool> esMaquina) { S = s; maquina = esMaquina; S.AlMensaje += AlMensaje; }
        public void Limpiar() { juegos.Clear(); sig = 100; }

        public bool Abierto(Monito m) { foreach (Juego j in juegos) if (j.M == m) return true; return false; }
        public bool Abrir(Monito m, PedidoMini p, Action<Monito, float> listo)
        {
            if (!m.EnPie || m.Mini != "" || Abierto(m)) return false; Minis.Regla t = Minis.Buscar(p.Juego.Tipo); if (t == null) return false; int humanos = 0; foreach (Asiento a in S.Asientos) if (a != null && !a.EsBot) humanos++;
            Juego j = new Juego { M = m, Slot = m.Jugador, Id = sig++, J = p.Juego, Min = t.Min, Max = t.Max, Listo = listo, Pantalla = !maquina(m) }; juegos.Add(j); if (sig > 30000) sig = 100;
            float n = Mate.Limitar(p.Base + 0.35f * Minis.Curado(m.Curadera) + p.Extra - (humanos <= 1 ? 0.1f : 0f), 0.05f, 0.95f);
            if (j.Pantalla) { m.Mini = p.Juego.Tipo; S.Emitir(new Evento { Tipo = TipoEvento.Mini, Para = j.Slot, A = j.Id, N = n, B = S.Azar.Entre(1, int.MaxValue), Pos = m.Pos, Txt = p.Juego.Txt }); }
            return true;
        }
        public void Cerrar(Monito m) { for (int i = 0; i < juegos.Count; i++) if (juegos[i].M == m) { Fin(juegos[i], -1f); return; } }
        void AlMensaje(int slot, MensajeCliente e)
        {
            if (e.Tipo != "mini" || S.Fase != Fase.Run) return;
            for (int i = 0; i < juegos.Count; i++) { Juego j = juegos[i]; if (j.Pantalla && j.Slot == slot && j.J.Tipo == e.Txt) { Fin(j, j.T < j.Min || j.T > j.Max + Margen ? 0f : Mate.Limitar(e.A, 0, 100)); return; } }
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
                m.Quieto = 0f; if (!j.Pantalla) { m.Poner("quieto", 0.1f); if (j.T >= Math.Max(2f, j.Min)) Fin(j, Minis.DeMaquina(m, S.Azar)); } else if (j.T > j.Max + Margen) Fin(j, 0f);
            }
        }
        void Fin(Juego j, float puntaje)
        {
            juegos.Remove(j); float r = Resultado(j.J, puntaje);
            if (j.Pantalla) { if (j.M.Mini == j.J.Tipo) j.M.Mini = ""; if (j.Slot >= 0) S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Para = j.Slot, Txt = j.J.Tipo, N = r }); }
            if (j.Listo != null) j.Listo(j.M, puntaje);
        }
    }
}
