using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Da la vuelta a su ruta y vende helados. La musiquita es un radar: mas lenta mientras mas cerca viene la jefa. Con una jefa encima se esconde bajo el quitasol.</summary>
    public sealed class ConductaHeladero : ConductaFija
    {
        float musica; int gritos;
        protected override void Iniciar()
        { base.Iniciar(); Ofrecer("helado", 2.3f, 0f, m => gritos < 3 ? "Comprar un helado (2 lucas)" : null, m => { if (m.TieneItem("helado")) { S.Toast(m, "Un helado por mano", 0); return; } if (!Cobra(m, 2)) return; if (S.Dar(m, "helado")) { N.TFrase = 0f; Frase(N.Ficha.Frases, 8f); } else { S.Run.Vaca += 2; S.Toast(m, "No tienes dónde llevarlo", 2); } }); }
        public override void AlGolpe(Monito m) { gritos++; Di("¡Oiga, los helados no!"); if (gritos == 3) { S.Toast(m, "El heladero ya no te vende", 2); musica = 0f; } }
        protected override void Pensar()
        {
            Monito c = G.MasCerca(Yo, 3f); Npc j = Toca(10) ? Jefa() : null; if (j != null) lenta = Mate.Uno((Dist(j) - 30f) / 50f); else if (Toca(10)) lenta = 1f;
            musica -= dt; if (musica <= 0f) { musica = Mate.Mezcla(6f, 2.2f, lenta); S.Emitir(new Evento { Tipo = TipoEvento.Sonido, Txt = "musiquita", Pos = N.Pos, N = Mate.Mezcla(0.35f, 1f, lenta), A = N.Id, Para = -1, Radio = 45 }); }
            if (j != null && Dist(j) < 12f) { N.Marcar(Marca.Agachado, true); return; } N.Marcar(Marca.Agachado, false);
            if (c != null) { Mirar(c.Pos.XZ); Charla(9f); } else Pasear(Math.Max(1f, N.Ficha.Velocidad), 40f);
        }
        float lenta = 1f;
        Npc Jefa() { Npc r = null; float md = 80f; for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Ficha.Clase == "jefa") { float d = Dist(S.Npcs[i]); if (d < md) { md = d; r = S.Npcs[i]; } } return r; }
    }

    /// <summary>Completos a precio de noche (cambia cada minuto). Si piden tres, sobra un italiano: alguien se hace responsable o entra en modo pinza.</summary>
    public sealed class ConductaTia : ConductaFija
    {
        const string Pinza = "pinza", Italiano = "italiano"; int precio, vendidos, ultimo; string cartel = ""; float cambia; bool contenta;
        protected override void Iniciar()
        {
            base.Iniciar(); Cambiar();
            Ofrecer("completo", 2.4f, 1.2f, m => En(Ia.Espera) ? cartel : null, m =>
            {
                if (!Cobra(m, precio)) return; if (!S.Dar(m, "completo")) { S.Run.Vaca += precio; S.Toast(m, "No tienes dónde llevarlo", 2); return; }
                ultimo = m.Id; S.Sonido("comer", N.Pos, 0.6f, 15f); if (S.Azar.Prob(0.15f + 0.07f * m.Ficha.Labia)) { Di("Es un completo. Correcto. Va con yapa."); S.Dar(m, "papas"); } else Di("Ahí tiene, mi amor");
                if (++vendidos % 3 == 0) { Di("¿Quién se hace responsable por el italiano?"); Pasar(Italiano); }
            });
            Ofrecer("italiano", 3.5f, 0f, m => En(Italiano) ? "Hacerse responsable del italiano (4 lucas)" : null, m => { if (!Cobra(m, 4)) return; S.Dar(m, "completo"); contenta = true; Cambiar(); Di("Ese es mi niño. Una luca menos para ustedes."); Pasar(Ia.Espera); }, 1);
        }
        void Cambiar() { precio = Math.Max(2, S.Azar.Entre(3, 7) + (S.Azar.Prob(0.25f) ? 4 : 0) - (contenta ? 1 : 0)); cartel = "Comprar un completo (" + precio + " lucas)"; cambia = 60f; }
        protected override void Pensar()
        {
            cambia -= dt; if (cambia <= 0f) Cambiar(); Monito o = S.Buscar(ultimo) as Monito;
            if (En(Italiano)) { Atender(); if (N.TEstado > 15f) { S.DecirUna(N, N.Ficha.FrasesAtaque); Pasar(Pinza); } return; }
            if (!En(Pinza)) { base.Pensar(); return; }
            N.Marcar(Marca.Furiosa, true); if (o == null || !Blanco(o) || N.TEstado > 12f) { N.Marcar(Marca.Furiosa, false); Di("Ya, mi amor, se me pasó"); Pasar(Ia.Espera); return; }
            LoVeo = Dist(o) < 14f; N.Extra = (byte)(Dist(o) < 2.6f ? 1 : 0); if (IrA(o.Pos.XZ, 5f, 1.5f) && Toca(45)) { N.Extra = 2; Pegar(o, N.Ficha.Dano, (o.Pos.XZ - Yo).Normal, 3f, 1.5f, 0f, "un pinzazo de la tía"); }
        }
    }

    /// <summary>
    /// Full vanilla, compa. Vende un mod sin decir cual: sale bueno o sale malo (la labia ayuda). Tiene una caja de donuts en el asiento del copiloto:
    /// si uno lo distrae comprando, otro se la puede llevar. Con pacos o jefas cerca cierra el maletero; cada tanto se cambia de lugar.
    /// </summary>
    public sealed class ConductaRive : ConductaFija
    {
        const string Instala = "instala"; Monito cliente; Auto auto; float baneado, estadia; bool donuts = true; int precio = 7;
        protected override void Iniciar()
        {
            base.Iniciar(); float r; V2 p = S.Mundo.PuntoAuto(Yo, out r); if (V2.Dist(p, Yo) > 9f || V2.Dist(p, Yo) < 1.5f) { p = Yo + Mate.Dir(N.Mov.Rumbo).Derecha * 2.2f; r = N.Mov.Rumbo; } auto = S.CrearAuto(TipoAuto.RiveMods, p, r);
            Ofrecer("mod", 2.4f, 0.8f, m => baneado > 0f ? null : En(Ia.Espera) ? "Comprar un mod misterioso (7 lucas)" : null, m => { if (Nervioso()) { Di("Estoy esperando a un primo"); return; } if (!Cobra(m, precio)) return; cliente = m; Di("Instalando... noventa y nueve por ciento..."); Pasar(Instala); });
            Interactuable i = S.Interactua("donuts", auto.Pos, 2.2f, 3f, m => donuts && baneado <= 0f && m != cliente ? "Sacarle la caja de donuts" : null, Robar); i.Sigue = auto.Id; i.Prioridad = 0;
        }
        void Robar(Monito m)
        {
            if (!donuts) return; donuts = false; if (S.Azar.Prob(En(Instala) ? 0.75f : 0.2f)) { S.Dar(m, "donuts"); S.Toast(m, "¡La caja de donuts es de ustedes! A los pacos les encantan", 1); return; }
            baneado = 120f; Di("¡Mis donuts! ¡Baneado, compa, baneado!"); S.Sonido("bocina", N.Pos, 1f, 60f); Pegar(m, N.Ficha.Dano, (m.Pos.XZ - Yo).Normal, 4f, 2f, 0.9f, "un portazo de Rive Mods");
        }
        bool Nervioso() { return G.HostilCerca(Yo, 18f, N) != null || G.Otra<ConductaPaco>(this, 30f) != null; }
        protected override void Pensar()
        {
            if (baneado > 0f) baneado -= dt; estadia += dt;
            if (En(Instala))
            {
                if (cliente == null || !cliente.EnPie || Dist(cliente) > 4f) { if (cliente != null) S.Toast(cliente, "Te alejaste: perdiste el mod y la plata", 2); cliente = null; Pasar(Ia.Espera); return; }
                Mirar(cliente.Pos.XZ); if (N.TEstado > 3.5f) { Monito m = cliente; cliente = null; Pasar(Ia.Espera); Instalar(m); } return;
            }
            Atender(); if (estadia > 150f && Toca(30) && G.MasCerca(Yo, 45f) == null) { estadia = 0f; N.Casa = S.Mundo.PuntoCalle(S.Azar, Yo, 40f, 120f); S.Mandar(N, N.Casa); if (auto != null) { float r; V2 p = S.Mundo.PuntoAuto(N.Casa, out r); auto.Pos = p.Con(S.Mundo.Suelo(p.X, p.Z, 3f)); auto.Rumbo = r; } }
        }
        void Instalar(Monito m)
        {
            bool malo = S.Azar.Prob(Mate.Limitar(0.33f - 0.03f * m.Ficha.Labia, 0.05f, 0.7f)); S.Sonido(malo ? "vidrio" : "poder", m.Pos, 0.7f, 20f); S.Visual("magia", m.Pos, 1f, m.Id); string t;
            switch (S.Azar.Entre(0, 7))
            {
                case 0: if (malo) { m.Poner("marcada", 8f); t = "Ojitos salió malo: ellas te ven a ti"; } else { for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Hostil && Dist(S.Npcs[i]) < 45f) S.Npcs[i].Poner("marcada", 12f); t = "Ojitos: las ves a través de los muros"; } break;
                case 1: if (malo) { m.Poner("lento", 6f, 0.6f); t = "Pata de fibra salió mala: pata de palo"; } else { m.Poner("rapido", 8f, 1.5f); t = "Pata de fibra: ¡corre!"; } break;
                case 2: if (malo) { m.Recarga += 20f; t = "RAM europea salió mala: +20 s de recarga"; } else { m.Recarga = 0f; t = "RAM europea: poder listo"; } break;
                case 3: if (malo) { m.Curadera = Math.Min(100f, m.Curadera + 20f); t = "Parche raro: ves todo doble"; } else { m.Poner("pila_infinita", 10f); t = "God mode de pila por 10 s"; } break;
                case 4: if (malo) { m.Poner("resbala", 8f); t = "Físicas rotas: resbalas en todo"; } else { m.Poner("escudo", 5f); t = "Cachitos de rena: escudo por 5 s"; } break;
                case 5: Monito r = null; for (int i = 0; i < S.Monitos.Count; i++) if (!S.Monitos[i].Vivo) { r = S.Monitos[i]; break; } if (r != null && !malo) { S.Revivir(r, m, 40f); S.Mandar(r, m.Pos.XZ + Mate.Dir(m.Rumbo) * 1.5f); t = "Late compa: volvió " + r.Ficha.Nombre; } else t = "Full vanilla: no hace nada. Nadie tiene plata para reembolso"; break;
                default: S.Dar(m, "cargador"); t = "Full vanilla... pero te regaló un cargador"; break;
            }
            if (malo) { Di("Obviamente es fake, compa"); G.Ruido(Yo, 18f, N); } S.Toast(m, t, malo ? 2 : 1);
        }
        public override void AlGolpe(Monito m) { baneado = Math.Max(baneado, 20f); Di("Ey, el auto no, compa"); }
        public override void AlSalir() { if (auto != null) auto.Borrar = true; }
    }

    /// <summary>La micro por una luca: una paradita en la farmacia y seguimos. Un tercio de las veces te quedas dormido y amaneces en el Huinganal.</summary>
    public sealed class ConductaMicrero : ConductaFija
    {
        struct Viaje { public Monito M; public float Queda; public V2 A; public bool Durmio; }
        readonly List<Viaje> viajes = new List<Viaje>(); int cupos = 10;
        protected override void Iniciar()
        {
            base.Iniciar(); Ofrecer("micro", 3f, 1f, m => cupos > 0 && !m.Tiene("quieto") ? "Subirse a la micro (1 luca)" : null, m =>
            {
                if (G.HostilCerca(m.Pos.XZ, 6f, N) != null) { Di("Con ese personaje atrás no abro la puerta"); return; } if (!Cobra(m, 1)) return; cupos--; bool dormido = S.Azar.Prob(0.33f);
                Viaje v = new Viaje { M = m, Queda = 4f, Durmio = dormido, A = Destino(dormido) }; viajes.Add(v); m.Poner("quieto", 4f); m.SinDano = Math.Max(m.SinDano, 6f); if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Cine, Txt = "skip", A = m.Id, N = 4f, Para = m.Jugador }); S.Sonido("motor", N.Pos); Di("Una paradita en la farmacia y seguimos");
            });
        }
        V2 Destino(bool dormido)
        {
            Lugar f = null; IList<Lugar> l = S.Mundo.Lugares; for (int i = 0; i < l.Count; i++) if (l[i].Hace("farmacia")) { f = l[i]; break; }
            if (!dormido && f != null) return f.Entrada; V2 p = Yo; float mejor = -1f; for (int i = 0; i < S.Mundo.Bancas.Count; i++) { V2 b = S.Mundo.Bancas[i].XZ; float d = V2.Dist(b, Yo) * S.Azar.Entre(0.5f, 1f); if (d > mejor) { mejor = d; p = b; } }
            return p;
        }
        protected override void Pensar()
        {
            for (int i = viajes.Count - 1; i >= 0; i--) { Viaje v = viajes[i]; v.Queda -= dt; viajes[i] = v; if (v.Queda > 0f) continue; viajes.RemoveAt(i); if (!v.M.EnPie) continue; S.Mandar(v.M, S.Mundo.PuntoCalle(S.Azar, v.A, 1f, 5f)); if (v.Durmio) S.Curar(v.M, 20f); S.Toast(v.M, v.Durmio ? "Te quedaste dormido en la micro. ¿Dónde estás?" : "Te bajaste en la farmacia", 0); }
            base.Pensar();
        }
        public override void AlGolpe(Monito m) { Di("¡Al conductor no se le habla!"); }
    }

    /// <summary>Cuida las velas de la rotonda. Una vela en el suelo es un circulo de 4 m donde no entra gente comun. Tres amigos quietos 12 s a su lado hacen una velaton y vuelve un muerto (una vez).</summary>
    public sealed class ConductaVelero : ConductaFija
    {
        const string Velaton = "velaton"; float silencio; Monito muerto; int intentos;
        protected override void Iniciar()
        {
            base.Iniciar();
            Ofrecer("vela", 2.4f, 0f, m => En(Ia.Espera) ? "Comprar una vela (1 luca): refugio de 25 s" : null, m => { if (!Cobra(m, 1)) return; Objeto o = S.CrearObjeto(TipoObjeto.Vela, m.Pos, 25f, m.Id); o.Radio = 4f; S.Visual("luz", m.Pos, 4f, 0); });
            Ofrecer("velaton", 2.4f, 1.5f, m => En(Ia.Espera) && intentos < 3 && !G.Paso(Hecho.Velaton, 0) && Muerto() != null ? "Hacer una velatón (3 amigos quietos 12 s)" : null, m => { muerto = Muerto(); silencio = 0f; Di("Doce segundos de silencio, por favor"); Pasar(Velaton); }, 1);
        }
        Monito Muerto() { for (int i = 0; i < S.Monitos.Count; i++) if (!S.Monitos[i].Vivo) return S.Monitos[i]; return null; }
        protected override void Pensar()
        {
            if (!En(Velaton)) { base.Pensar(); return; } int quietos = 0, vivos = 0;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!m.EnPie || m.Llego) continue; vivos++; if (Dist(m) < 6f && m.Mov.Vel.XZ.Largo2 < 0.3f) quietos++; }
            bool va = quietos >= Math.Min(3, Math.Max(1, vivos)); silencio = va ? silencio + dt : Math.Max(0f, silencio - dt * 0.7f); if (Toca(30)) S.Visual("luz", N.Pos, 5f * silencio / 12f, N.Id);
            if (va && silencio > 6f && silencio - dt <= 6f) { S.Sonido("campana", N.Pos, 1f, 60f); G.Ruido(Yo, 60f, N); }
            if (muerto == null || muerto.Vivo) { Pasar(Ia.Espera); return; }
            if (silencio >= 12f) { G.Anotar(Hecho.Velaton, 0); Monito m = muerto; muerto = null; S.Revivir(m, null, 50f); S.Mandar(m, Yo + Mate.Dir(N.Mov.Rumbo) * 2f); m.SinDano = 5f; S.Toast(-1, "La velatón trajo de vuelta a " + m.Ficha.Nombre, 1); S.Visual("confeti", N.Pos, 3f, N.Id); S.Sonido("magia", N.Pos); Pasar(Ia.Espera); }
            else if (N.TEstado > 45f) { intentos++; Di("Otro día será"); Pasar(Ia.Espera); }
        }
    }
}
