using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Abrir, revisar y cerrar minijuegos. Todo el que se abre se cierra: contestado, vencido, golpeado, arrancado o desconectado.</summary>
    public sealed partial class ModuloEncuentros
    {
        public Sesion SesionDe(Monito m) { for (int i = 0; i < Sesiones.Count; i++) if (Sesiones[i].M == m) return Sesiones[i]; return null; }
        internal bool Jugando(Encuentro e) { for (int i = 0; i < Sesiones.Count; i++) if (Sesiones[i].E == e) return true; for (int i = 0; i < partidas.Count; i++) if (partidas[i].E == e) return true; return false; }
        internal int Jugandolo(Encuentro e) { int n = 0; for (int i = 0; i < Sesiones.Count; i++) if (Sesiones[i].E == e) n++; return n; }
        internal float Dificultad(Monito m, string tipo, float extra = 0f) { return Minis.Dificultad(tipo, m.Curadera, Jugadores() <= 1, extra); }

        /// <summary>Le abre la pantalla. Null si no puede jugar ahora. semilla 0 = nueva; igual semilla = ven lo mismo.</summary>
        internal Sesion Abrir(Encuentro e, Monito m, JuegoMini j, float extra = 0f, int semilla = 0, int apuesta = 0, int etiqueta = 0, Partida junto = null)
        {
            if (m.Jugador < 0 || !m.EnPie || m.Mini != "") return null;
            Sesion s = new Sesion { E = e, M = m, Slot = m.Jugador, Num = e != null ? e.Num : 0, J = j, N = Dificultad(m, j.Tipo, extra), Semilla = semilla != 0 ? semilla : NuevaSemilla(), Apuesta = apuesta, Etiqueta = etiqueta, Junto = junto };
            m.Mini = j.Tipo; m.Usando = 0; m.TUsando = 0f; Sesiones.Add(s); if (junto != null) { junto.E = e; junto.Todas.Add(s); if (!partidas.Contains(junto)) partidas.Add(junto); }
            S.Emitir(new Evento { Tipo = TipoEvento.Mini, A = s.Num, B = s.Semilla, N = s.N, Txt = j.Txt, Pos = m.Pos, Para = s.Slot }); Actividad(); if (e != null) Publico(s); return s;
        }
        internal int NuevaSemilla() { return S.Azar.Entre(1, 1 << 30); }
        /// <summary>Lo que sacaría un amigo de la máquina: nunca se le abre pantalla.</summary>
        internal int PuntajeMaquina(Monito m) { return Mate.Limitar((int)(60f + 8f * (m.Ficha.Suerte - 3) - 0.35f * Math.Max(0f, m.Curadera - 50f) + S.Azar.Entre(-18f, 18f)), 0, 100); }

        void AlMensaje(int slot, MensajeCliente x)
        {
            if (x.Tipo != "mini") return;
            for (int i = 0; i < Sesiones.Count; i++) { Sesion s = Sesiones[i]; if (s.Slot == slot && s.J.Tipo == x.Txt && !s.Contestada) { Contestar(s, Minis.Aceptar(s.J, x.A, s.T)); return; } }
            Practica p; if (practicas.TryGetValue(slot, out p) && p.J.Tipo == x.Txt) { practicas.Remove(slot); FinPractica(slot, p.J.Tipo, Minis.Resultado(p.J, Minis.Aceptar(p.J, x.A, (S.Tick - p.Desde) * Reglas.Dt))); }
        }
        void Contestar(Sesion s, int puntaje)
        {
            s.Contestada = true; s.Puntaje = puntaje; s.Resultado = Minis.Resultado(s.J.Tipo, puntaje); if (s.Junto != null) return;          // la partida se resuelve en el tick, cuando estén todos
            s.Resolviendo = true; s.M.Mini = ""; if (s.E != null) s.E.AlTerminarMini(s); Fin(s);
        }
        internal void Interrumpir(Sesion s)
        {
            if (s.Cerrada || s.Resolviendo) return; s.Resolviendo = true; if (s.M.Mini == s.J.Tipo) s.M.Mini = ""; s.Resultado = -1f; if (s.Apuesta > 0) { S.DarPlata(s.M, s.Apuesta); s.Apuesta = 0; } if (s.Junto != null) s.Junto.Todas.Remove(s); else if (s.E != null) s.E.AlTerminarMini(s); Fin(s);
        }
        void Fin(Sesion s)
        {
            if (s.Cerrada) return; s.Cerrada = true; Sesiones.Remove(s); if (s.M.Mini == s.J.Tipo) s.M.Mini = ""; if (s.E != null && (s.Resultado == 0f || s.Resultado >= 1f)) Cruzar(s);
            S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Txt = s.J.Tipo, N = s.Resultado, A = s.Lucas, Para = s.Slot });
            if (s.Resultado >= 1f) S.Aviso("gano_mini", s.M, s.J.Tipo); else if (s.Resultado == 0f) S.Aviso("perdio_mini", s.M, s.J.Tipo);
        }
        /// <summary>El apostador de la máquina puso una luca de las suyas: si ganas, los dos se llevan una; si no, la pierde él.</summary>
        void Cruzar(Sesion s)
        {
            Monito a = Amigo(s.M.Pos.XZ, 12f, x => Papeles.De(x.Ficha.Id) == Papel.Apuesta && x.Plata > 0); if (a == null || s.E is EncCornetes) return; if (s.Resultado == 0f) { S.Pagar(a, 1); S.Decir(a, "Esto está pa arbitrar"); return; } S.DarPlata(a, 1); if (S.DarPlata(s.M, 1)) s.Lucas++; S.Decir(a, "Pongo una luca y salen dos");
        }
        internal void CortarMinis(Encuentro e) { for (int i = Sesiones.Count - 1; i >= 0; i--) if (i < Sesiones.Count && Sesiones[i].E == e) Interrumpir(Sesiones[i]); for (int i = partidas.Count - 1; i >= 0; i--) if (partidas[i].E == e) partidas.RemoveAt(i); }

        void TickMinis(float dt)
        {
            for (int i = Sesiones.Count - 1; i >= 0; i--)
            {
                if (i >= Sesiones.Count) continue; Sesion s = Sesiones[i]; Monito m = s.M; s.T += dt; Minis.Regla r = Minis.Buscar(s.J.Tipo); Estado e = m.Mov.Estado;
                if (m.Jugador != s.Slot || !m.EnPie || m.Mini != s.J.Tipo || e != Estado.DePie && e != Estado.Aire && e != Estado.Sentado && e != Estado.EnAuto || (S.Tick + i) % 6 == 0 && JefaEncima(m)) { Interrumpir(s); continue; }
                if (s.Contestada) continue;
                if (s.T > r.Max + Minis.Entrada + Minis.Salida + Minis.Gracia) { Contestar(s, 0); continue; }
                if (!m.Ent.Tiene(Boton.Usar)) { s.SoltoE = true; s.TArranca = 0f; } else if (s.SoltoE && (s.TArranca += dt) >= Minis.Arranca) { Contestar(s, 0); continue; }
                if (s.E != null) Mirones(s);
            }
            for (int i = partidas.Count - 1; i >= 0; i--)
            {
                if (i >= partidas.Count) continue; Partida p = partidas[i]; if (p.Vivas < p.Todas.Count) continue;
                partidas.RemoveAt(i); foreach (Sesion s in p.Todas) { s.Resolviendo = true; s.M.Mini = ""; } if (p.E != null) p.E.AlTerminarPartida(p); for (int k = 0; k < p.Todas.Count; k++) Fin(p.Todas[k]);
            }
        }
        internal bool JefaEncima(Monito m, float radio = 5f) { foreach (Npc n in S.Npcs) if (n.Ficha.Clase == "jefa" && !n.Borrar && V3.Dist(n.Pos, m.Pos) < radio) return true; return false; }
        /// <summary>Empujar al que está jugando no lo saca: le mueve la pantalla (el evento Golpe llega igual). Se cubre justo el tick del empujón, para que los golpes de las enemigas sí lo interrumpan.</summary>
        void AtajarEmpujones()
        {
            if (Sesiones.Count == 0) return;
            foreach (Monito o in S.Monitos) if (o.Apreto(Boton.Golpe) && o.EsperaGolpe <= Reglas.Dt && o.EnPie) for (int i = 0; i < Sesiones.Count; i++) if (Sesiones[i].M != o && V3.Dist(Sesiones[i].M.Pos, o.Pos) < 3f) Sesiones[i].M.Poner("escudo", Reglas.Dt * 2.5f);
        }

        // ---------- la barra de la disco ----------
        /// <summary>Aviso "practicar" (txt = tipo) desde el hub: sin apuesta ni premio. En el lobby no corre Tick, así que solo depende de los mensajes. No toca Monito.Mini.</summary>
        void Practicar(Monito m, string tipo)
        {
            if (m == null || m.Jugador < 0) return; JuegoMini j = Minis.DePractica(tipo, new Azar(S.Tick + m.Jugador * 131)); if (j == null) return;
            Practica antes; if (practicas.TryGetValue(m.Jugador, out antes)) FinPractica(m.Jugador, antes.J.Tipo, -1f);
            practicas[m.Jugador] = new Practica { J = j, Desde = S.Tick }; S.Emitir(new Evento { Tipo = TipoEvento.Mini, A = 0, N = 0.3f, B = 1 + (S.Tick * 7919 + m.Jugador * 131 & 0xFFFFFF), Txt = j.Txt, Pos = m.Pos, Para = m.Jugador });
        }
        void FinPractica(int slot, string tipo, float n) { S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Txt = tipo, N = n, Para = slot }); }

        // ---------- los amigos de la máquina que miran ----------
        static readonly string[] FBarra = { "¡Dale mi perro!", "¡Máquina!" }, FMete = { "Yo apaño", "Córrete, déjame a mí" }, FApuesta = { "Pongo una luca", "Esto está pa arbitrar" }, FGraba = { "Esto va directo al grupo", "Vale, tremendo lo de este chaval" },
            FVigila = { "Ojo, viene una" }, FEstorba = { "No", "Según yo eso no se hace así" }, FPicotea = { "¿Te vai a comer eso?" }, FPasa = { "Soy pepo" };
        /// <summary>Al abrirse una pantalla, los que andan cerca toman su papel.</summary>
        void Publico(Sesion s)
        {
            foreach (Monito a in S.Monitos) if (a.Jugador < 0 && a.EnPie && !a.Fantasma && V3.Dist(a.Pos, s.M.Pos) < 14f)
                {
                    Papel p = Papeles.De(a.Ficha.Id); Llamar(a, Minis.Buscar(s.J.Tipo).Max * 0.5f, p == Papel.Vigila ? 8f : p == Papel.Pasa ? 5f : 3f, s.M);
                    if (p == Papel.Graba) S.Aviso("ruido", a, "12");
                }
        }
        /// <summary>Gritos, estorbos y avisos mientras juega.</summary>
        void Mirones(Sesion s)
        {
            int t = (int)(s.T * Reglas.Hz + 0.5f); if (t % 90 == 45)
            {
                Monito a = Amigo(s.M.Pos.XZ, 12f, x => S.Azar.Prob(0.5f)); if (a != null) { S.DecirUna(a, FrasesDe(Papeles.De(a.Ficha.Id)), 25f); if (Papeles.De(a.Ficha.Id) == Papel.Barra) S.Sonido("barra", a.Pos, 0.7f, 30f); }
                foreach (Npc n in S.Npcs) if (n.Hostil && n.Ficha.Clase != "jefa" && !(n.Mente is Encuentro) && V3.Dist(n.Pos, s.M.Pos) < 22f) { Monito v = Amigo(s.M.Pos.XZ, 14f, x => Papeles.De(x.Ficha.Id) == Papel.Vigila); if (v != null) { S.Decir(v, FVigila[0], 25f); S.Toast(s.M, FVigila[0], 2); } break; }
            }
            if (!s.Estorbada && t == 150) { s.Estorbada = true; Monito a = Amigo(s.M.Pos.XZ, 6f, x => Papeles.De(x.Ficha.Id) == Papel.Estorba); if (a != null) { S.DecirUna(a, FEstorba); S.Emitir(new Evento { Tipo = TipoEvento.Golpe, A = a.Id, B = s.M.Id, Pos = s.M.Pos, Para = s.Slot }); } }
            if (t % 9 == 0) foreach (Npc n in S.Npcs) if (n.Hostil && n.Ficha.Clase != "jefa" && !(n.Mente is Encuentro) && V3.Dist(n.Pos, s.M.Pos) < 10f) n.Poner("encantada", 0.6f);        // las comunes se quedan mirando
        }
        static string[] FrasesDe(Papel p) { switch (p) { case Papel.Barra: return FBarra; case Papel.SeMete: return FMete; case Papel.Apuesta: return FApuesta; case Papel.Graba: return FGraba; case Papel.Vigila: return FBarra; case Papel.Estorba: return FEstorba; case Papel.Picotea: return FPicotea; default: return FPasa; } }
    }

    /// <summary>Qué hace cada amigo de la máquina mientras otro juega.</summary>
    public enum Papel : byte { Barra, SeMete, Apuesta, Graba, Vigila, Estorba, Picotea, Pasa }
    public static class Papeles
    {
        public static Papel De(string ficha)
        {
            switch (ficha)
            {
                case "prato": case "lillo": case "vicho": case "jadre": case "pascal": return Papel.SeMete;
                case "risv": case "pablo": case "tfer": return Papel.Apuesta;
                case "palacios": case "oriol": return Papel.Graba;
                case "maluk": case "ian": case "pedro": return Papel.Vigila;
                case "tala": case "ilabaca": case "facuse": return Papel.Estorba;
                case "beals": case "valde": return Papel.Picotea;
                case "pepo": case "cleme": return Papel.Pasa;
                default: return Papel.Barra;
            }
        }
    }
}
