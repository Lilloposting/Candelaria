using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>El vago de la esquina de la disco: vende algo que a veces es orégano, cuenta un cuento con un dato y, si lo convidas, te presta tres lucas. No se cierra nunca.</summary>
    public sealed class EncVago : Encuentro
    {
        static readonly string[] FVago = { "Es de mi cosecha, y no te voy a decir de qué", "No duermo. Descanso parado", "Dale, que la noche es joven y tú no tanto", "Tengo una historia corta. Dura seis segundos" };
        Npc vago; int ventas; bool conto, convidado; float tPsst;
        protected override string Aviso { get { return "Pssst. Amigo. Amigo. Amiguito"; } }
        protected override float RadioAviso { get { return 25f; } }
        public override bool Movil { get { return false; } }
        public override int Personajes { get { return 1; } }
        public override bool ElegirLugar()
        {
            V2 dir; if (M.Puntos.ContainsKey("vago_esquina")) { Pos = S.Mundo.Caminable(M.Puntos["vago_esquina"]); T.Punto(0, 20f, out dir); } else { V2 p = T.Punto(S.Azar.Entre(0, T.Rutas.Count), S.Azar.Entre(20f, 35f), out dir); Pos = S.Mundo.Caminable(p + dir.Derecha * 3f); }
            Rumbo = Mate.Rumbo(-dir); return true;
        }
        protected override void Armar()
        {
            vago = Crear("vago_disco", Pos, Rumbo); Poner(Utileria.Tarro, Al(0.4f, 1.6f), Rumbo).Marcar(Marca.Brillo, true); Poner(TipoObjeto.Reposera, Al(-0.8f, -0.6f), 0, Rumbo); V3 p = Piso(Pos); V2 d = Mate.Dir(Rumbo).Derecha;
            Tecla("vago_compra", p + (d * 0.9f).Con(0f), 2f, 0f, m => ventas >= 3 || m.Plata < 1 ? null : V2.Dist(Pablo(m), Pos) < 10f ? "Comprar orégano (Pablo cachó)" : "Comprar mota (1 luca)", Vender);
            Tecla("vago_cuento", p, 2f, 6f, m => conto ? null : "Escucharle el cuento", m => { conto = true; Participa(m); Dato(m, 0.8f); });
            Tecla("vago_convida", p - (d * 0.9f).Con(0f), 2f, 0f, m => convidado || !(EsComida(m.ItemActual) || EsTrago(m.ItemActual)) ? null : "Convidarle algo", m => { string it = m.ItemActual; if (!S.Quitar(m, it)) return; convidado = true; Participa(m); S.Sonido("comer", vago != null ? vago.Pos : m.Pos); Di(vago, "¿Te presto? Devuélvemela mañana, aquí mismo"); S.DarPlata(m, 3); Dato(m, 1f); });
        }
        V2 Pablo(Monito yo) { foreach (Monito m in S.Monitos) if (m.Ficha.Id == "pablo" && m.EnPie && !m.Fantasma && D(m, Pos) < 10f) return m.Pos.XZ; return new V2(1e6f, 0); }
        void Vender(Monito m)
        {
            string it = S.Azar.Prob(0.6f) ? "mota" : "oregano"; if (!S.Pagar(m, 1)) return; ventas++; Participa(m); Regalar(m, it); Di(vago, FVago); S.Toast(m, "Te pasó un puchito verde. O algo", 0); Monito p = M.AmigoLlamado("pablo", Pos, 12f); if (p != null) S.Decir(p, it == "mota" ? "Ya, esa sí es" : "Eso es orégano. Guárdame para la carne");
        }
        /// <summary>Dónde hay un encuentro que todavía no ven. A veces manda para el otro lado.</summary>
        void Dato(Monito m, float verdad)
        {
            Encuentro e = null; float md = 1e9f; foreach (Encuentro x in M.Noche) if (x != this && x.Paso == Paso.Guardado && !x.Jugado) { float d = V2.Dist(x.Pos, m.Pos.XZ); if (d < md) { md = d; e = x; } } if (e == null) { Di(vago, "Hoy está todo tranquilo. Eso es lo raro"); return; }
            V2 a = e.Pos; bool cierto = S.Azar.Prob(verdad); if (!cierto) a = m.Pos.XZ * 2f - a; string t = Que(e.Id) + " " + Rumbos.Hacia(m.Pos.XZ, a); Di(vago, "El Mods anda por allá, no le compres nada");
            foreach (Monito o in S.Monitos) if (o.Jugador >= 0 && o.EnPie && D(o, Pos) < 6f) { M.Telefono(o, "WhatsApp", "El vago de la esquina", t); S.Toast(o, "El vago dice: " + t, 0); }
        }
        static string Que(string id)
        {
            switch (id)
            {
                case "cornetes_copec": return "Hay cornetes en la Copec,"; case "mods_mcdo": return "El Mods está"; case "banquita": return "La banquita de Abdo está"; case "after": return "Hay un after"; case "cobs": return "Los del COBS andan"; case "alcotest": return "Hay control de pacos";
                case "timbre": return "Hay una previa"; case "erminio": return "Un Uber espera a alguien"; case "karting": return "Corren en carritos"; case "mesa": return "Botaron una mesa de beerpong"; case "himno": return "Van a poner el himno"; case "hielo": return "Una previa pide hielo"; case "empanadas": return "Una señora tiene empanadas";
                case "lista": return "Hay una vereda VIP"; case "tarima": return "Hay una tarima sola"; case "furgon": return "Sale un furgón"; default: return "Algo pasa";
            }
        }
        protected override void Pasar(float dt) { if ((tPsst += dt) > 9f) { tPsst = 0f; if (M.JugadorCerca(Pos, 25f) != null) { S.Sonido("silbato", Pos.Con(1f), 0.3f, 25f); Di(vago, FVago); } } }
    }

    /// <summary>Para decir dónde queda algo: "al norte, a 120 m".</summary>
    public static class Rumbos
    {
        static readonly string[] Puntos = { "al norte", "al nororiente", "al oriente", "al suroriente", "al sur", "al surponiente", "al poniente", "al norponiente" };
        public static string Hacia(V2 de, V2 a) { int k = (int)Math.Round(Mate.Rumbo(a - de) / (Mate.PI / 4f)); return Puntos[(k + 8) & 7] + ", a " + (int)V2.Dist(de, a) + " m"; }
    }
}
