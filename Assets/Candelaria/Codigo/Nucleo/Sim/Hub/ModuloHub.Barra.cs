using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Lo que se hace en la disco: pedir, jugarle al bartender, bailar, cambiar la música, wajear en el baño, practicar minijuegos, sentarse y encontrar easter eggs.</summary>
    public sealed partial class ModuloHub
    {
        const float Chela = 12f, Piscola = 25f, Setenta = 35f, MaxTrago = 94f, CierraBarra = 40f, ParaPrender = 5f;
        int cancion; float barraCerrada, tPista, tApaga; bool pistaPrendida; public bool PistaPrendida { get { return pistaPrendida; } } public int Cancion { get { return cancion; } }

        void Armar()
        {
            if (armada) return; armada = true; cancion = S.Azar.Entre(0, TextosHub.Canciones.Length); barraCerrada = tPista = tApaga = 0f; pistaPrendida = false;
            foreach (PuntoHub q in MedidasHub.Puntos) Poner(q);
            for (int i = 0; i < MedidasHub.Huevos.Length; i++) if (MedidasHub.Huevos[i].Como == "mirar") PonerHuevo(i);
            for (int i = 0; i < MedidasHub.Asientos.Length; i++) PonerAsiento(i);
            PonerGente(); Hub(-1, "musica|" + TextosHub.Canciones[cancion], cancion);
        }
        void Desarmar() { armada = false; SacarGente(); foreach (Puesto p in puestos) if (p != null) { p.C = null; p.Mini = ""; p.Sentado = -1; p.M = null; } }
        /// <summary>El puesto de quien maneja ese monito, si es un jugador.</summary>
        Puesto Mio(Monito m) { return m != null && m.Jugador >= 0 ? De(m.Jugador) : null; }
        static bool Suelto(Monito m) { return m.Mini == "" && (m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Bailando); }

        void Poner(PuntoHub q)
        {
            string id = q.Id, txt = q.Texto; float seg = id == "chela" || id == "piscola" || id == "agua" ? 0.8f : id == "bano" ? 1.5f : 0f;
            S.Interactua(id, M(q.Pos), q.Radio, seg, m => { Puesto p = Mio(m); return p == null || !Suelto(m) ? null : TextoDe(id, txt, p, m); }, m => { Puesto p = Mio(m); if (p != null) Usar(id, p, m); });
        }
        string TextoDe(string id, string txt, Puesto p, Monito m)
        {
            switch (id)
            {
                case "puerta": return p.A.Listo ? "Mejor me quedo otro rato" : txt;
                case "chela": case "piscola": case "cachipun": return barraCerrada > 0f ? "La barra está cerrada" : id != "cachipun" && m.Curadera >= MaxTrago ? "Que te sirvan algo (lo que sea)" : txt;
                case "bano": return m.Curadera > 35f ? "Wajear tranquilo en el baño" : "Lavarse la cara en el baño";
                case "vip": return p.Slot == S.Anfitrion() ? txt : "Mirar las opciones de la noche";
            }
            return txt;
        }
        void Usar(string id, Puesto p, Monito m)
        {
            switch (id)
            {
                case "guardarropia": case "casilleros": case "muro": case "vip": Hub(p.Slot, "pantalla|" + id); break;
                case "puerta": p.A.Listo = !p.A.Listo; AlListo(p); break;
                case "chela": Servir(p, m, Chela, "chela"); break;
                case "piscola": Servir(p, m, Piscola, "piscola"); break;
                case "agua": m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - Piscola); S.Sonido("tomar", m.Pos); DiceNpc(bartender, null, 0.4f); break;
                case "cachipun": Cachipun(p, m); break;
                case "dj": cancion = (cancion + 1) % TextosHub.Canciones.Length; Hub(-1, "musica|" + TextosHub.Canciones[cancion], cancion); S.Visual("notas", M(MedidasHub.Dj + new V3(0, 2f, 0)), 2f); DiceNpc(dj, null, 1f); break;
                case "bano": Bano(m); break;
                default: if (id.StartsWith("practica_", StringComparison.Ordinal)) AbrirMini(p, m, id.Substring(9)); break;
            }
        }

        // ---------- barra ----------
        void Servir(Puesto p, Monito m, float grados, string que)
        {
            if (barraCerrada > 0f) { DiceNpc(bartender, null, 1f); return; } if (p.EsperaTrago > 0f) { S.Toast(m, "Espera, que estás con uno en la mano", 0); return; }
            if (m.Curadera >= MaxTrago) { DiceNpc(bartender, TextosHub.Basta, 1f); m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - 12f); S.Sonido("tomar", m.Pos); return; }
            p.EsperaTrago = 3f; S.Tomar(m, grados, que); DiceNpc(bartender, null, 0.35f);
        }
        void Cachipun(Puesto p, Monito m)
        {
            if (barraCerrada > 0f) { DiceNpc(bartender, null, 1f); return; }
            Abrir(p, bartender != null ? bartender.Id : 0, "El Bartender", "¿La jugamos? Si ganas, setenta treinta. Si pierdes, lavas vasos", TextosHub.Manos, 8f, k => JugarBarra(p, m, k));
        }
        void JugarBarra(Puesto p, Monito m, int k)
        {
            if (p.M != m || !Suelto(m) || !Cerca(m, "cachipun", 2.5f)) return; if (k < 0) k = 0;                       // si no eliges, sacas piedra
            float r = S.Azar.F(); int el = r < 0.45f ? 1 : r < 0.75f && m.Ficha.Id != "tfer" ? 0 : 2; V3 b = M(MedidasHub.Bartender + new V3(0, 2f, 0));
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "manos", Pos = b, N = el, A = bartender != null ? bartender.Id : 0, Para = -1, Radio = 30f }); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "manos", Pos = m.Pos + new V3(0, 2f, 0), N = k, A = m.Id, Para = -1, Radio = 30f });
            if (k == el) { Cachipun(p, m); return; } string d = TextosHub.Manos[k] + " contra " + TextosHub.Manos[el].ToLowerInvariant() + ": ";
            if (!Gana(k, el)) { p.Racha = 0; S.Toast(m, d + "te tocó lavar vasos", 2); DiceNpc(bartender, TextosHub.Pierde, 1f); m.Poner("quieto", 4f); S.Sonido("vidrio", m.Pos, 0.4f, 15f); return; }
            S.Toast(m, d + "ganaste", 1); DiceNpc(bartender, TextosHub.Gana, 1f); S.Tomar(m, Setenta, "piscola_70_30"); m.Poner("pila_infinita", 6f);
            if (++p.Racha >= 3) { p.Racha = 0; barraCerrada = CierraBarra; Hub(-1, "barra", 0, 0f); S.Toast(-1, m.Ficha.Nombre + " le ganó tres seguidas al bartender: se cerró la barra", 2); }
        }
        bool Cerca(Monito m, string punto, float radio) { return V3.Dist(L(m.Mov.Pos), MedidasHub.Puntos[MedidasHub.Punto(punto)].Pos) <= radio; }
        void Bano(Monito m)
        {
            if (m.Curadera <= 35f) { S.Sonido("agua", m.Pos, 0.6f, 12f); S.Toast(m, "Agua fría. Sigues igual, pero mojado", 0); m.Poner("mojado", 10f); return; }
            m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - 30f); m.Waja = 0f; S.Sonido("vomito", m.Pos, 0.8f, 20f); S.Toast(m, "Listo. Como nuevo. Casi", 1);
        }
        void TickBarra(float dt)
        {
            if (barraCerrada > 0f && (barraCerrada -= dt) <= 0f) { barraCerrada = 0f; Hub(-1, "barra", 0, 1f); DiceNpc(bartender, null, 1f); }
            foreach (Puesto p in puestos) if (p != null && p.M != null) { if (p.Mini != "") TickMini(p, dt); if (p.Sentado >= 0) TickAsiento(p); }
            TickPista(dt);
        }

        // ---------- bailar ----------
        /// <summary>También sirve en la noche: baila hasta que se mueva.</summary>
        void Bailar(Monito m, int cual)
        {
            if (m == null || !m.EnPie || m.Mini != "" || m.Cargando != 0 || m.CargadoPor != 0 || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Bailando || !m.Mov.EnSuelo) return;
            m.Mov.Estado = Estado.Bailando; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); if (!bailando.Contains(m.Id)) bailando.Add(m.Id); S.Emitir(new Evento { Tipo = TipoEvento.Baile, A = m.Id, N = cual, Pos = m.Pos, Para = -1, Radio = Reglas.RangoRelevante });
            if (S.Fase == Fase.Lobby && MedidasHub.SobreBarra(L(m.Mov.Pos))) Encontrar(Mio(m), MedidasHub.Huevo("barra"));
        }
        void TickBaile()
        {
            for (int i = bailando.Count - 1; i >= 0; i--)
            {
                Monito m = S.Buscar(bailando[i]) as Monito; if (m == null || m.Mov.Estado != Estado.Bailando) { bailando.RemoveAt(i); continue; } m.Quieto = 0f;
                if (m.Mov.T > 0.3f && (m.Ent.Mover.Largo2 > 0.09f || m.Apreto(Boton.Saltar) || m.Apreto(Boton.Golpe)) || !m.EnPie) { if (m.EnPie) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; } bailando.RemoveAt(i); }
            }
        }
        /// <summary>Con tres bailando en la pista por un rato, se prende.</summary>
        void TickPista(float dt)
        {
            int n = 0; foreach (Monito m in S.Monitos) if (m.Mov.Estado == Estado.Bailando && MedidasHub.EnPista(L(m.Mov.Pos))) n++; foreach (Npc x in S.Npcs) if (x.Mov.Estado == Estado.Bailando && MedidasHub.EnPista(L(x.Mov.Pos))) n++;
            tPista = n >= 3 ? tPista + dt : 0f; tApaga = n >= 2 ? 0f : tApaga + dt;
            if (!pistaPrendida && tPista >= ParaPrender) { pistaPrendida = true; Hub(-1, "pista", 0, 1f); V3 c = M(new V3(0, 1f, 0.6f)); S.Visual("confeti", c, 4f); S.Sonido("cumbia", c, 1f, 60f); foreach (Monito m in S.Monitos) if (m.Mov.Estado == Estado.Bailando) S.Visual("notas", m.Pos + new V3(0, 1.8f, 0), 1f, m.Id); DiceNpc(dj, null, 1f); }
            else if (pistaPrendida && tApaga > 4f) { pistaPrendida = false; Hub(-1, "pista", 0, 0f); }
        }

        // ---------- sentarse ----------
        void PonerAsiento(int i)
        {
            V3 a = MedidasHub.Asientos[i]; V2 f = a.XZ + Mate.Dir(MedidasHub.AsientosRumbo[i]) * 0.75f; V3 p = f.Con(RutaHub.Piso(f));
            S.Interactua("sentarse", M(p), 1.1f, 0f, m => { Puesto q = Mio(m); if (q == null) return null; if (q.Sentado == i) return "Pararse"; return Suelto(m) && !Ocupado(i) ? "Sentarse" : null; }, m =>
            {
                Puesto q = Mio(m); if (q == null) return; if (q.Sentado >= 0) { Pararse(q); return; } if (Ocupado(i)) return;
                q.Sentado = i; q.Vuelve = m.Mov.Pos; m.Poner(M(a)); m.Mov.Rumbo = m.Rumbo = MedidasHub.AsientosRumbo[i]; m.Mov.Estado = Estado.Sentado; m.Mov.T = 0f;
            });
        }
        bool Ocupado(int i) { foreach (Puesto p in puestos) if (p != null && p.Sentado == i) return true; return false; }
        void Pararse(Puesto p) { p.Sentado = -1; Monito m = p.M; if (m == null || m.Mov.Estado != Estado.Sentado) return; m.Poner(p.Vuelve); m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; m.Mov.EnSuelo = true; }
        void TickAsiento(Puesto p) { Monito m = p.M; if (m.Mov.Estado != Estado.Sentado) { p.Sentado = -1; return; } m.Mov.T += Reglas.Dt; if (m.Mov.T > 0.6f && (m.Ent.Mover.Largo2 > 0.2f || m.Apreto(Boton.Saltar))) Pararse(p); }
        /// <summary>Lo deja suelto antes de cambiarle el cuerpo.</summary>
        void Soltarse(Puesto p) { if (p.Sentado >= 0) Pararse(p); if (p.Mini != "") CerrarMini(p, 0f); }

        // ---------- práctica ----------
        void AbrirMini(Puesto p, Monito m, string tipo)
        {
            p.Mini = m.Mini = tipo; p.TMini = 0f; p.Rondas = 0; int semilla = S.Azar.Entre(1, 1 << 27); bool reja = tipo == "reja"; p.Juego = reja ? null : Minis.DePractica(tipo, S.Azar); CasaAmigo c = S.Mundo.BuscarCasa(m.Ficha.Id);
            S.Emitir(new Evento { Tipo = TipoEvento.Mini, Txt = reja ? "reja" : p.Juego.Txt, A = reja && c != null ? c.Indice : 0, N = reja ? 0.1f : 0.3f, B = reja ? semilla << 3 | 3 : semilla, Para = p.Slot });
        }
        /// <summary>La reja contesta ronda por ronda; los demás, una vez al final.</summary>
        void RecibirMini(Puesto p, MensajeCliente m)
        {
            if (p.Mini == "" || m.Txt != p.Mini || float.IsNaN(m.N)) return; if (m.N < 0f) { CerrarMini(p, 0f); return; }
            if (p.Mini == "reja") { if (m.N < 0.25f) CerrarMini(p, 0f); else if (++p.Rondas >= 3 || m.N > 0.75f) CerrarMini(p, 1f); else S.Sonido("reja_acierto", p.M.Pos, 0.7f, 12f); return; }
            CerrarMini(p, Minis.Resultado(p.Juego, Mate.Limitar(m.A, 0, 100)));
        }
        void TickMini(Puesto p, float dt) { p.TMini += dt; if (p.TMini > 110f || p.M.Mov.Estado == Estado.Flop) CerrarMini(p, 0f); }
        void CerrarMini(Puesto p, float n)
        {
            string t = p.Mini; p.Mini = ""; if (p.M != null) p.M.Mini = ""; S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Txt = t, N = n, Para = p.Slot }); if (p.M == null) return;
            if (n >= 1f) { S.Visual("estrellas", p.M.Pos + new V3(0, 2f, 0), 1f, p.M.Id); S.Toast(p.M, "Bien ahí. En la noche es con sueño", 1); } else S.Toast(p.M, "Era práctica. Nadie vio nada", 0);
        }

        // ---------- easter eggs ----------
        void PonerHuevo(int i)
        {
            HuevoHub h = MedidasHub.Huevos[i]; V2 q = RutaHub.Cercano(h.Pos.XZ); if (V2.Dist(q, h.Pos.XZ) > h.Radio) q = h.Pos.XZ; bool ultimo = h.Id == "corona";
            Interactuable x = S.Interactua("huevo", M(h.Pos.XZ.Con(RutaHub.Piso(q))), h.Radio, 0f, m => { Puesto p = Mio(m); return p == null || (p.Huevos & 1 << i) != 0 || ultimo && p.Amigos < 24 || !Suelto(m) ? null : "¿Y esto?"; }, m => Encontrar(Mio(m), i)); x.Prioridad = 1; x.LugarId = h.Id;
        }
        void Encontrar(Puesto p, int i)
        {
            if (p == null || i < 0 || (p.Huevos & 1 << i) != 0) return; p.Huevos |= 1 << i; HuevoHub h = MedidasHub.Huevos[i]; int n = 0; for (int k = 0; k < MedidasHub.Huevos.Length; k++) if ((p.Huevos & 1 << k) != 0) n++;
            Hub(p.Slot, "huevo|" + h.Id + "|" + h.Titulo + "|" + h.Texto, n, MedidasHub.Huevos.Length); S.Sonido("magia", M(h.Pos), 0.8f, 15f); S.Visual("chispas", M(h.Pos), 1f);
            if (n == MedidasHub.Huevos.Length) { S.Toast(-1, p.A.Nombre + " encontró los " + n + " secretos de Candelaria", 1); S.Sonido("victoria", M(h.Pos), 1f, 60f); }
        }
    }
}
