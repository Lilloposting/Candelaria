using System;

namespace Cande
{
    /// <summary>Lo mínimo para simular el movimiento de un monito. Lo usan IGUAL la sala y la predicción del cliente: nada de azar ni de estado escondido aquí.</summary>
    public struct EstadoMov
    {
        public V3 Pos, Vel; public float Rumbo, Pila, T, EsperaPila; public Estado Estado; public bool EnSuelo;
        /// <summary>Botones del tick anterior, para detectar apretones.</summary>
        public Boton Antes;
    }

    /// <summary>Lo que cambia cómo se mueve: atributos, efectos y curadera. La sala lo calcula y lo manda en EstadoPropio.</summary>
    public struct ParamMov
    {
        public float Velocidad;   // multiplicador total (atributo, efectos, peste, hora)
        public float Aguante;     // multiplicador de gasto de pila (menos es mejor)
        public float Curadera;    // 0..100
        public bool SinFrenos;    // speedrun de Jadre: gira apenas y no puede parar
        public bool PilaInfinita;
        public bool Resbala;      // parado sobre aceite o hielo
        public bool Quieto;       // aturdido, en minijuego, usando algo
        public static ParamMov Normal { get { return new ParamMov { Velocidad = 1f, Aguante = 1f }; } }
    }

    public static class Movimiento
    {
        /// <summary>0..1: cuánto se tambalea con esa curadera. Todos se van un poco de lado siempre; la vista usa lo mismo para inclinar el cuerpo.</summary>
        public static float Tambaleo(float curadera) { float c = Mate.Uno(curadera / 100f); return c <= 0f ? 0f : 0.2f + 0.8f * c * (float)Math.Sqrt(Math.Sqrt(c)); }
        /// <summary>Un poco de copete da alas; pasado de copete, estorba.</summary>
        public static float Animo(float curadera)
        {
            if (curadera <= 0f) return 1f; if (curadera <= Reglas.CuraderaRica) return Mate.Mezcla(0.96f, 1.09f, curadera / Reglas.CuraderaRica);
            return Mate.Mezcla(1.09f, 0.9f, Mate.Uno((curadera - Reglas.CuraderaRica) / (100f - Reglas.CuraderaRica)));
        }
        /// <summary>Un tick de movimiento. Devuelve la rapidez de impacto si cayó fuerte (0 si no).</summary>
        public static float Paso(ref EstadoMov m, in Entrada e, in ParamMov p, IMundo mundo)
        {
            const float dt = Reglas.Dt;
            m.T += dt; float impacto = 0f;
            bool control = m.Estado == Estado.DePie || m.Estado == Estado.Aire;
            if (m.Estado == Estado.Muerto || m.Estado == Estado.Sentado || m.Estado == Estado.EnAuto || m.Estado == Estado.Cargado || m.Estado == Estado.Adentro || m.Estado == Estado.Durmiendo) { m.Vel = new V3(0, 0, 0); m.Antes = e.Botones; return 0f; }

            V2 quiere = e.Mover; float l = quiere.Largo; if (l > 1f) quiere = quiere * (1f / l);
            if (p.Quieto || !control && m.Estado != Estado.Caido && m.Estado != Estado.Trepando) quiere = new V2(0, 0);

            // la curadera desvía el rumbo deseado: determinista, depende solo del número de entrada
            if (p.Curadera > 0f && quiere.Largo2 > 0.01f)
            {
                float k = Tambaleo(p.Curadera), s = e.Seq * dt;
                float desvio = (Mate.Sen(s * 0.55f + 0.4f) * 0.62f + Mate.Sen(s * 1.7f) * 0.38f + Mate.Sen(s * 3.1f + 1.3f) * 0.18f) * k;       // la onda lenta te va llevando de lado: hay que corregir siempre
                float r = Mate.Rumbo(quiere) + desvio, traspie = 1f - 0.22f * k * Math.Max(0f, Mate.Sen(s * 2.3f + 0.7f)); quiere = Mate.Dir(r) * (quiere.Largo * traspie);
            }

            if (m.Estado == Estado.Trepando) return Trepar(ref m, e, p, mundo);

            bool agachado = e.Tiene(Boton.Agachar) && m.Estado == Estado.DePie && !p.SinFrenos;
            bool corre = (p.SinFrenos || e.Tiene(Boton.Correr) && !agachado && quiere.Largo2 > 0.1f) && m.Estado != Estado.Caido && (p.PilaInfinita || m.Pila > (m.EsperaPila > 0f ? Reglas.PilaMinCorrer : 0f));
            float tope = m.Estado == Estado.Caido ? 0.7f : agachado ? Reglas.Agachado : corre ? Reglas.Correr : Reglas.Caminar;
            tope *= p.Velocidad <= 0f ? 1f : p.Velocidad;

            V2 v = m.Vel.XZ;
            if (p.SinFrenos && control) { V2 dir = quiere.Largo2 > 0.05f ? quiere.Normal : (v.Largo2 > 0.5f ? v.Normal : Mate.Dir(m.Rumbo)); V2 act = v.Largo2 > 0.5f ? v.Normal : dir; float g = Mate.GirarHacia(Mate.Rumbo(act), Mate.Rumbo(dir), 2.2f * dt); v = Mate.Dir(g) * Math.Max(v.Largo, tope); if (v.Largo > tope) v = v.Normal * tope; }
            else
            {
                V2 meta = quiere * tope; float a;
                if (m.Estado == Estado.Flop || m.Estado == Estado.Aturdido) { meta = new V2(0, 0); a = m.EnSuelo ? Reglas.FrenoFlop : 0.4f; }
                else if (!m.EnSuelo) a = Reglas.AcelAire;
                else a = quiere.Largo2 > 0.01f ? Reglas.Acel : Reglas.Freno;
                if (p.Resbala) a *= 0.12f;
                V2 d = meta - v; float dl = d.Largo, paso = a * dt; v = dl <= paso ? meta : v + d * (paso / dl);
            }

            // pila
            if (corre && !p.PilaInfinita) { m.Pila = Math.Max(0f, m.Pila - Reglas.PilaCorrer * p.Aguante * dt); m.EsperaPila = Reglas.PilaEspera; }
            else if (m.EsperaPila > 0f) m.EsperaPila = Math.Max(0f, m.EsperaPila - dt);
            else m.Pila = Math.Min(Reglas.PilaMax, m.Pila + Reglas.PilaSube * dt);

            float vy = m.Vel.Y;
            bool apretoSalto = e.Tiene(Boton.Saltar) && (m.Antes & Boton.Saltar) == 0;
            if (apretoSalto && m.EnSuelo && m.Estado == Estado.DePie && !p.Quieto && (m.Pila > Reglas.PilaSalto * 0.5f || p.PilaInfinita))
            { vy = Reglas.Salto; m.EnSuelo = false; m.Estado = Estado.Aire; m.T = 0f; if (!p.PilaInfinita) m.Pila = Math.Max(0f, m.Pila - Reglas.PilaSalto); m.EsperaPila = Reglas.PilaEspera; }

            vy -= Reglas.Gravedad * dt; if (vy < -30f) vy = -30f;
            Choque c; V3 antes = m.Pos;
            V3 pos = mundo.Mover(m.Pos, new V3(v.X * dt, Math.Max(0f, vy * dt), v.Z * dt), Reglas.Radio, Reglas.Alto, out c);
            if (c.Techo && vy > 0f) vy = 0f;
            float suelo = mundo.Suelo(pos.X, pos.Z, Math.Max(antes.Y, pos.Y));
            if (vy <= 0f)
            {
                float ny = antes.Y + vy * dt;
                bool pegado = m.EnSuelo && suelo >= antes.Y - Reglas.Escalon;     // bajar escalones y cerros sin despegar
                if (ny <= suelo || pegado) { if (!m.EnSuelo && vy < -9f) impacto = -vy; pos.Y = suelo; vy = 0f; m.EnSuelo = true; if (m.Estado == Estado.Aire) { m.Estado = Estado.DePie; m.T = 0f; } }
                else { pos.Y = ny; m.EnSuelo = false; if (m.Estado == Estado.DePie) { m.Estado = Estado.Aire; m.T = 0f; } }
            }
            else m.EnSuelo = false;
            if (suelo > pos.Y) { pos.Y = suelo; }

            if (c.Muro)
            {
                float hacia = V2.Punto(v, c.Normal);
                if (hacia < 0f) v = v - c.Normal * hacia;                         // desliza
                float alto = c.Tope - pos.Y;
                if (c.Trepable && control && !p.Quieto && e.Tiene(Boton.Saltar) && alto > Reglas.Escalon && alto <= Reglas.TreparMax && V2.Punto(quiere, c.Normal) < -0.2f && (m.Pila > 8f || p.PilaInfinita))
                { m.Estado = Estado.Trepando; m.T = 0f; m.Rumbo = Mate.Rumbo(-c.Normal); v = new V2(0, 0); vy = 0f; m.EnSuelo = false; }
            }
            m.Pos = pos; m.Vel = new V3(v.X, vy, v.Z);
            if (control && !p.Quieto || m.Estado == Estado.Caido) m.Rumbo = quiere.Largo2 > 0.02f ? Mate.GirarHacia(m.Rumbo, Mate.Rumbo(quiere), 12f * dt) : m.Rumbo;
            m.Antes = e.Botones; return impacto;
        }

        static float Trepar(ref EstadoMov m, in Entrada e, in ParamMov p, IMundo mundo)
        {
            const float dt = Reglas.Dt; V2 frente = Mate.Dir(m.Rumbo); Choque c;
            if (!p.PilaInfinita) m.Pila = Math.Max(0f, m.Pila - Reglas.PilaTrepar * p.Aguante * dt); m.EsperaPila = Reglas.PilaEspera;
            V3 arriba = mundo.Mover(m.Pos, new V3(0, Reglas.TreparVel * dt, 0), Reglas.Radio, Reglas.Alto, out c);
            m.Pos = arriba;
            V3 q = mundo.Mover(m.Pos, new V3(frente.X * 0.12f, 0, frente.Z * 0.12f), Reglas.Radio, Reglas.Alto, out c);
            bool salio = !c.Muro;
            if (salio) { m.Pos = q; m.Vel = new V3(frente.X * 2.4f, 1.6f, frente.Z * 2.4f); m.Estado = Estado.Aire; m.T = 0f; }
            else if (m.T > 2.2f || m.Pila <= 0f && !p.PilaInfinita || p.Quieto || !e.Tiene(Boton.Saltar)) { m.Vel = new V3(-frente.X * 1.5f, 0f, -frente.Z * 1.5f); m.Estado = Estado.Aire; m.T = 0f; }
            else m.Vel = new V3(0, Reglas.TreparVel, 0);
            m.Antes = e.Botones; return 0f;
        }
    }
}
