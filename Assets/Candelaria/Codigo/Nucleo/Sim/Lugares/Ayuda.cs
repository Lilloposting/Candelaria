using System;

namespace Cande
{
    /// <summary>Atajos que comparten los módulos de esta carpeta.</summary>
    static class AyudaLugares
    {
        public static void Telefono(this Sala s, Monito m, string app, string titulo, string texto)
        { if (m.Jugador >= 0) s.Emitir(new Evento { Tipo = TipoEvento.Telefono, Txt = app + "|" + titulo + "|" + texto, A = m.Id, Para = m.Jugador }); s.Sonido("celular", m.Pos, 0.7f, 12f); }
        public static void Cine(this Sala s, Monito m, string clave, float segundos) { if (m.Jugador >= 0) s.Emitir(new Evento { Tipo = TipoEvento.Cine, Txt = clave, A = m.Id, N = segundos, Pos = m.Pos, Para = m.Jugador }); }
        /// <summary>Todos los que estén cerca lo leen en pantalla.</summary>
        public static void Parlante(this Sala s, V3 pos, string txt, float radio) { s.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = txt, Pos = pos, Para = -1, Radio = radio }); }

        /// <summary>De pie y con las manos libres para empezar algo.</summary>
        public static bool Disponible(this Monito m) { return m.EnPie && m.CargadoPor == 0 && m.Mini == "" && (m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Aire); }
        /// <summary>Se aprieta una sola vez aunque después lo mire la sala.</summary>
        public static void Tragar(this Monito m, Boton b) { m.EntAntes.Botones |= b; }
        /// <summary>Suma (o baja) curadera. Para tomar copete se usa Sala.Tomar. Nadie queda sobrio del todo.</summary>
        public static void Curar(this Monito m, float curadera) { m.Curadera = Mate.Limitar(m.Curadera + curadera, Math.Min(m.Curadera, Reglas.CuraderaPiso), 100f); }
        public static void DarPila(this Monito m, float n) { m.Mov.Pila = Mate.Limitar(m.Mov.Pila + n, 0f, Reglas.PilaMax); }

        /// <summary>Le cabe algo más de eso: amontonado con otro igual, en una mano o, si es chico, en un bolsillo. La plata cabe siempre que haya billetera.</summary>
        public static bool Cabe(this Monito m, string cosa)
        {
            if (cosa == Cosas.Lucas && (m.TieneBilletera || m.TieneItem(Cosas.Lucas))) return true;
            for (int i = 0; i < m.Items.Length; i++) if (string.IsNullOrEmpty(m.Items[i]) ? i >= Reglas.Bolsillos || Cosas.Cabe(cosa) : m.Items[i] == cosa && !Cosas.Personal(cosa) && m.Cantidad[i] < 3) return true; return false;
        }
        /// <summary>Lo deja en un punto caminable y libre cerca de p, a la altura y (para no terminar arriba de un techo). Queda de pie, salvo que sea un dormido o noqueado.</summary>
        public static void Dejar(this Sala s, Monito m, V2 p, float y)
        {
            V2 q = s.Mundo.Caminable(p);
            for (int i = 0; i < 12 && !s.Mundo.Libre(q.Con(s.Mundo.Suelo(q.X, q.Z, y + 1f)), Reglas.Radio, Reglas.Alto); i++) q = s.Mundo.Caminable(p + Mate.Dir(i * 2.4f) * (1f + i * 0.5f));
            m.Poner(q.Con(s.Mundo.Suelo(q.X, q.Z, y + 1f))); if (!m.Llego && m.Vivo) Parar(m); m.Mov.EnSuelo = true;
        }
        public static void Parar(this Monito m) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); }

        static readonly string[] Puntos = { "al norte", "al nororiente", "al oriente", "al suroriente", "al sur", "al surponiente", "al poniente", "al norponiente" };
        public static string Hacia(V3 de, V3 a) { int k = (int)Math.Round(Mate.Rumbo(a.XZ - de.XZ) / (Mate.PI / 4f)); return Puntos[(k + 8) & 7] + ", a " + (int)V3.Dist(de, a) + " m"; }
    }
}
