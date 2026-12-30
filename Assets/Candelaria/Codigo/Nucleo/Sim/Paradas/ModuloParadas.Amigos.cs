using System;
using System.Collections.Generic;

namespace Cande
{
    // Qué hacen los amigos de la máquina adentro de un local o en una misión: entran con el jugador, ayudan en lo que falte y salen con él.
    // Afuera, y si no hay misión, los mueve ModuloAmigos: aquí solo se pisa Monito.Ent cuando corresponde.
    public sealed partial class ModuloParadas
    {
        /// <summary>No tiene a una persona manejándolo.</summary>
        public bool EsMaquina(Monito m) { if (m.Jugador < 0) return true; Asiento a = m.Jugador < S.Asientos.Length ? S.Asientos[m.Jugador] : null; return a == null || a.EsBot || !a.Conectado; }
        internal bool Manejado(Monito m) { return EsMaquina(m) || Autopiloto != null && Autopiloto(m); }
        /// <summary>Le pone algo de la misión en la mano. Si no le cabe, guarda lo que lleva; la máquina además bota lo que sobre. False si sigue sin caberle.</summary>
        internal bool ALaMano(Monito m, string item)
        {
            if (S.Dar(m, item)) return true; for (int i = Reglas.Bolsillos; i < m.Items.Length; i++) if (S.Guardar(m, i)) return S.Dar(m, item);
            if (Manejado(m)) { S.AlSuelo(m, Cosas.Personal(m.Items[Reglas.ManoDer]) ? Reglas.ManoIzq : Reglas.ManoDer); return S.Dar(m, item); } S.Toast(m, "Necesitas una mano libre (G suelta lo que llevas)", 2); return false;
        }
        internal bool TomadaPorOtro(Monito m, Interactuable i) { foreach (KeyValuePair<int, Persona> k in personas) { Persona o = k.Value; if (o.M != m && o.Tarea == i.Id && S.Tick - o.TickTarea < 20 && o.M.EnPie) return true; } return false; }
        bool HayGente(LocalInterior l, out bool enPie) { bool r = false; enPie = false; foreach (Monito m in S.Monitos) if (m.EnPie && !EsMaquina(m)) { enPie = true; if (l != null && LocalDe(m) == l) r = true; } return r; }

        /// <summary>Le escribe la entrada a uno de la máquina si está en lo de este módulo.</summary>
        void Manejar(Monito m, Persona p, float dt)
        {
            LocalInterior l = p.En; bool personasEnPie; if (l == null && Seguir(m, p, dt)) return;
            MisionParada mi = l != null ? MisionDe(l) : AlAire(m); if (l == null && mi == null && !Retenido(m)) return;
            Entrada e = new Entrada { Seq = ++p.Seq, Rumbo = m.Mov.Rumbo, Casilla = (byte)m.Casilla };
            if (m.EnPie && m.Mov.Estado != Estado.Flop && m.Mov.Estado != Estado.Aturdido && m.Mini == "" && !Minis.Abierto(m)) Decidir(m, p, l, mi, ref e, dt, HayGente(l, out personasEnPie), personasEnPie);
            m.EntAntes = p.Ultimo; m.Ent = e; p.Ultimo = e;
        }
        /// <summary>Un jugador entró y él venía al lado: se mete atrás suyo.</summary>
        bool Seguir(Monito m, Persona p, float dt)
        {
            if (mundo == null || !m.EnPie || m.Cargando != 0 || m.CargadoPor != 0 || m.Mov.Estado != Estado.DePie || !EsMaquina(m)) return false; LocalInterior a = null; float md = 26f;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito h = S.Monitos[i]; if (h == m || !h.EnPie || EsMaquina(h)) continue; LocalInterior l = LocalDe(h); if (l == null) continue; float d = V2.Dist(l.Afuera, m.Mov.Pos.XZ); if (d < md) { md = d; a = l; } }
            if (a == null || Retenido(m)) { p.TPuerta = 0f; return false; } p.TPuerta += dt; if (p.TPuerta < p.Demora + md * 0.12f) return false; p.Compro = false; Entrar(m, a); return true;
        }
        /// <summary>La misión al aire libre en que anda: ya participa, o están los jugadores en eso al lado suyo.</summary>
        MisionParada AlAire(Monito m)
        {
            for (int i = 0; i < misiones.Count; i++)
            {
                MisionParada x = misiones[i]; if (x.L != null || !x.Jugando || !x.Aqui(m)) continue; if (x.Gente.Contains(m)) return x; for (int k = 0; k < x.Gente.Count; k++) if (!EsMaquina(x.Gente[k]) || V3.Dist(x.Gente[k].Mov.Pos, m.Mov.Pos) < 9f) return x;
            }
            return null;
        }
        /// <summary>El Tuto, que espera en la plaza a que lo pasen a buscar.</summary>
        bool Retenido(Monito m) { for (int i = 0; i < misiones.Count; i++) { MisionPlaza z = misiones[i] as MisionPlaza; if (z != null && z.Tuto == m) return true; } return false; }

        void Decidir(Monito m, Persona p, LocalInterior l, MisionParada mi, ref Entrada e, float dt, bool conGente, bool gentePorAhi)
        {
            // 1. un amigo dormido o botado al lado
            Monito caido = null; float md = l != null ? 40f : 9f; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o == m || o.Fantasma || o.Llego || o.CargadoPor != 0 || LocalDe(o) != l || o.Mov.Estado != Estado.Caido && o.Mov.Estado != Estado.Durmiendo) continue; float d = V3.Dist(o.Mov.Pos, m.Mov.Pos); if (d < md && !OtroMasCerca(m, o, d)) { md = d; caido = o; } }
            if (caido != null && m.Cargando == 0) { p.Tarea = 0; if (V3.Dist(caido.Mov.Pos, m.Mov.Pos) < 1.4f) e.Botones |= Boton.Usar; else Andar(m, p, caido.Mov.Pos, 1f, true, ref e, dt); return; }
            if (m.Cargando != 0) { if (l != null) IrASalir(m, p, l, ref e, dt); return; }
            // 2. la misión
            if (mi != null && mi.Jugando)
            {
                Interactuable usar; V3 ir; if (mi.Guiar(m, out usar, out ir)) { if (usar != null) Usar(m, p, usar, mi, ref e, dt); else { p.Tarea = 0; Andar(m, p, ir, 0.4f, false, ref e, dt); } return; }
                Interactuable t = mi.TareaPara(m); if (t != null) { Usar(m, p, t, mi, ref e, dt); return; }
                p.Tarea = 0; Andar(m, p, mi.PuestoDe(m, S.Monitos.IndexOf(m)), 0.7f, false, ref e, dt); return;
            }
            p.Tarea = 0; if (l == null) { if (mi != null) Andar(m, p, mi.PuestoDe(m, S.Monitos.IndexOf(m)), 0.7f, false, ref e, dt); else e.Rumbo = m.Mov.Rumbo; return; }
            // 3. solos: parten la misión ellos. Con jugadores adentro, esperan a que la pida uno
            if (!conGente && mi != null && mi.Disponible(m) && LeFalta(m, mi.Id) && p.TEn < 60f) { Interactuable t = mi.TareaPara(m); if (t != null) { Usar(m, p, t, mi, ref e, dt); return; } }
            if (conGente) { Andar(m, p, mi != null ? mi.PuestoDe(m, S.Monitos.IndexOf(m)) : l.AMundo(new V3(0, 0, 0)), 0.8f, false, ref e, dt); return; }
            // 4. compran algo y se van
            if (!p.Compro && !gentePorAhi && p.TEn < 25f) { Interactuable c = Caja(l, m); if (c != null) { if (m.AvisoId == c.Id && V3.Dist(c.Pos, m.Mov.Pos) < c.Radio) { c.Hacer(m); p.Compro = true; } else Andar(m, p, c.Pos, 0.6f, false, ref e, dt); return; } }
            IrASalir(m, p, l, ref e, dt); if (p.TEn > 6f && gentePorAhi && Lejos(m, l)) Salir(m);
        }
        bool OtroMasCerca(Monito m, Monito a, float d) { for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o != a && o.EnPie && Manejado(o) && LocalDe(o) == LocalDe(m) && V3.Dist(o.Mov.Pos, a.Mov.Pos) < d - 0.05f) return true; } return false; }
        /// <summary>Todos los jugadores andan a más de 45 m de esa puerta: hora de alcanzarlos.</summary>
        bool Lejos(Monito m, LocalInterior l) { for (int i = 0; i < S.Monitos.Count; i++) { Monito h = S.Monitos[i]; if (h.EnPie && !EsMaquina(h) && V2.Dist(h.Mov.Pos.XZ, l.Afuera) < 45f) return false; } return true; }
        Interactuable Caja(LocalInterior l, Monito m) { for (int i = 0; i < S.Interactuables.Count; i++) { Interactuable x = S.Interactuables[i]; if (x.Tipo == "caja" && !x.Borrar && x.LugarId == l.Id && x.Texto(m) != null) return x; } return null; }
        void IrASalir(Monito m, Persona p, LocalInterior l, ref Entrada e, float dt) { V3 q = l.AMundo(l.Plano.Puerta); if (V3.Dist(q, m.Mov.Pos) < 1.2f && m.Cargando == 0 || V3.Dist(q, m.Mov.Pos) < 1.6f) Salir(m); else Andar(m, p, q, 0.6f, true, ref e, dt); }

        /// <summary>Va hasta ese punto y aprieta (o mantiene) E, como cualquiera.</summary>
        void Usar(Monito m, Persona p, Interactuable i, MisionParada mi, ref Entrada e, float dt)
        {
            p.Tarea = i.Id; p.TickTarea = S.Tick; float d = V3.Dist(i.Pos, m.Mov.Pos); bool listo = m.AvisoId == i.Id && d < i.Radio;
            if (!listo || d > i.Radio * 0.9f) { Andar(m, p, i.Pos, listo ? i.Radio * 0.7f : 0.3f, mi.Queda < 22f, ref e, dt); if (!listo) return; }
            else e.Rumbo = Mate.Rumbo(i.Pos.XZ - m.Mov.Pos.XZ);
            if (i.Segundos > 0f && m.Usando == i.Id) e.Botones |= Boton.Usar; else if (!p.Ultimo.Tiene(Boton.Usar) && S.Tick % 6 == 0) e.Botones |= Boton.Usar;
        }
        /// <summary>Camina hacia un punto esquivando los muebles. Corrige el tambaleo en cada tick, igual que una persona.</summary>
        void Andar(Monito m, Persona p, V3 meta, float llega, bool corre, ref Entrada e, float dt)
        {
            V2 yo = m.Mov.Pos.XZ, fin = meta.XZ; float d = V2.Dist(yo, fin); if (d <= llega) { p.TQuieto = 0f; if (d > 0.05f) e.Rumbo = Mate.Rumbo(fin - yo); return; }
            p.TRuta -= dt; if (V3.Dist(p.Meta, meta) > 0.6f || p.TRuta <= 0f || p.IRuta >= p.Ruta.Count)
            {
                p.Meta = meta; p.TRuta = 1.2f; p.IRuta = 0; p.Ruta.Clear(); if (p.En != null) mundo.RutaEn(m.Mov.Pos, meta, p.Ruta); else if (d > 6f) S.Mundo.Ruta(yo, fin, p.Ruta, ModoRuta.Libre); if (p.Ruta.Count == 0) p.Ruta.Add(fin);
            }
            while (p.IRuta < p.Ruta.Count - 1 && V2.Dist(p.Ruta[p.IRuta], yo) < 0.45f) p.IRuta++;
            V2 dir = (p.Ruta[Math.Min(p.IRuta, p.Ruta.Count - 1)] - yo).Normal;
            // si no avanza, un paso al lado
            p.TQuieto += dt; if (p.TQuieto > 1.2f) { if (V2.Dist(p.Muestra, yo) < 0.25f) { p.TChueco = 0.5f; p.Chueco = Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)); p.TRuta = 0f; } p.Muestra = yo; p.TQuieto = 0f; } if (p.TChueco > 0f) { p.TChueco -= dt; dir = (dir * 0.3f + p.Chueco).Normal; }
            for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o == m || o.Fantasma || Math.Abs(o.Mov.Pos.Y - m.Mov.Pos.Y) > 1.5f) continue; V2 v = yo - o.Mov.Pos.XZ; float x = v.Largo; if (x < 0.75f && x > 0.01f) dir = dir + v * ((0.75f - x) * 1.1f / x); }
            e.Mover = d < 1f ? dir.Normal * Math.Max(0.45f, d) : dir.Normal; e.Rumbo = Mate.Rumbo(e.Mover); if (corre && d > 2.5f && m.Mov.Pila > 15f) e.Botones |= Boton.Correr;
        }
    }
}
