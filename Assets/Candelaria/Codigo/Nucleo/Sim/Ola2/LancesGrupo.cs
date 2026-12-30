using System;
using System.Collections.Generic;

namespace Cande
{
    // Lances que le pasan a todo el grupo a la vez: no hay que ir a ninguna parte.

    /// <summary>Temblor: aviso al celular, 8 s de quedarse agachado, y a veces réplica. Los muy curados no lo sienten.</summary>
    sealed class LanceTemblor : Lance
    {
        public const float Avisa = 1.5f, Dura = 8f, DuraReplica = 4f, CaeCorriendo = 0.45f, CaeCaminando = 0.08f, Inmune = 70f, Sueno = 12f;
        float parte = Avisa, hasta; bool sacude; int va;
        public LanceTemblor() : base("temblor") { }
        public override bool Puede() { return S.TFase > 60f; }
        public override void Partir() { foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && !m.Fantasma && AyudaOla2.ConCelular(m)) { S.Toast(m, "ALERTA SÍSMICA: agáchate", 2); AyudaOla2.Telefono(S, m, "Alerta|Sismo|Quédate quieto y agachado"); S.Sonido("celular", m.Pos, 1f, 10f); } }
        void Empieza(float dura)
        {
            sacude = true; hasta = T + dura; va++; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "temblor", N = dura, Pos = Foco.Pos, Para = -1 }); S.Emitir(new Evento { Tipo = TipoEvento.Sonido, Txt = "temblor", N = 1f, Pos = Foco.Pos, Para = -1 }); if (va == 1) S.Toast(-1, "¡Está temblando! Agachados", 2);
            foreach (Npc n in S.Npcs) if (Comun(n)) S.Aturdir(n, dura); else if (Jefa(n)) n.Poner("lento", dura, 0.6f);
            if (va == 1) for (int i = S.Monitos.Count - 1; i >= 0; i--) { Monito m = S.Monitos[i]; if (m.Fantasma) continue; if (AyudaOla2.Cabecea(m)) { S.Despertar(m, null); m.Quieto = 0f; S.Toast(m, "Te despertó el temblor", 1); } if (m.EnPie) S.Despabilar(m, Sueno); }
        }
        public override void Tick(float dt)
        {
            if (!sacude) { if (T >= parte) { if (va == 1) S.Toast(-1, "¡Réplica!", 2); Empieza(va == 0 ? Dura : DuraReplica); } return; }
            foreach (Monito m in S.Monitos)
            {
                if (!AyudaOla2.Afuera(m) || !m.Mov.EnSuelo || m.Curadera >= Inmune || m.Ent.Tiene(Boton.Agachar)) continue; float v = m.Mov.Vel.XZ.Largo, p = v > 4f ? CaeCorriendo : v > 0.6f ? CaeCaminando : 0.02f; Monito al = S.MonitoCerca(m.Pos, 1f, o => o != m); if (al != null) p *= 0.5f;
                if (S.Azar.Prob(p * dt)) { S.Flop(m, new V3(S.Azar.Entre(-2f, 2f), 2.2f, S.Azar.Entre(-2f, 2f)), 1f, 0.25f); S.Sonido("tropiezo", m.Pos); }
            }
            if (T < hasta) return; sacude = false; if (va == 1 && S.Azar.Prob(0.35f)) { parte = T + S.Azar.Entre(15f, 30f); return; } Monito q = Maquina(1e5f); if (q != null) S.Decir(q, q.Ficha.Id == "tala" ? "Yo no fui" : "¿Fue Tala?"); Fin = true;
        }
    }

    /// <summary>Ventolera: cinco ráfagas que empujan a todos para el mismo lado, con billetes volando. Agacharse, abrazarse o ponerse detrás de Prato o Tala.</summary>
    sealed class LanceVentolera : Lance
    {
        public const float Dura = 25f, Cada = 5f, Silba = 0.7f, Sopla = 1.2f, Fuerza = 4.5f, KAgachado = 0.4f, KAbrazado = 0.5f, KMuro = 0.3f; V2 dir; readonly List<Objeto> plata = new List<Objeto>(); int van;
        public V2 Dir { get { return dir; } }
        public LanceVentolera() : base("ventolera") { }
        public override void Partir()
        {
            dir = Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)); S.Toast(-1, "Se largó una ventolera. Agáchate o abrázate a alguien", 2);
            for (int i = 0; i < 3; i++) { V2 p = S.Mundo.Caminable(P - dir * S.Azar.Entre(4f, 12f) + dir.Derecha * S.Azar.Entre(-7f, 7f)); Objeto o = S.CrearObjeto(TipoObjeto.Item, AyudaOla2.Suelo(S, p) + new V3(0, 0.3f, 0), 60f, 0, Cosas.Lucas); o.Marcar(Marca.Brillo, true); plata.Add(o); }
        }
        public static float Aguanta(Sala s, Monito m, V2 dir)
        {
            float k = 1f; if (m.Ficha.Id == "prato" || m.Ficha.Id == "tala") k = KMuro; if (m.Ent.Tiene(Boton.Agachar)) k = Math.Min(k, KAgachado);
            foreach (Monito o in s.Monitos) { if (o == m || !AyudaOla2.Afuera(o)) continue; V2 d = o.Mov.Pos.XZ - m.Mov.Pos.XZ; float l = d.Largo; if (l < 1f) k = Math.Min(k, KAbrazado); if (l < 1.6f && (o.Ficha.Id == "prato" || o.Ficha.Id == "tala") && V2.Punto(d.Normal, dir) < -0.5f) k = Math.Min(k, KMuro); } return k;
        }
        public override void Tick(float dt)
        {
            if (T >= Dura) { Fin = true; return; } float f = T % Cada; int r = (int)(T / Cada); if (r >= van && f < 0.2f) { van = r + 1; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "viento", N = Silba + Sopla, Pos = dir.Con(0f), Para = -1 }); S.Emitir(new Evento { Tipo = TipoEvento.Sonido, Txt = "viento", N = 1f, Pos = Foco.Pos, Para = -1 }); }
            if (f < Silba || f > Silba + Sopla) return; Choque c;
            foreach (Monito m in S.Monitos) { if (!AyudaOla2.Afuera(m) || m.Mov.Estado == Estado.Trepando || m.Mov.Estado == Estado.Sentado || m.CargadoPor != 0) continue; V2 v = dir * (Fuerza * Aguanta(S, m, dir) * dt); m.Mov.Pos = S.Mundo.Mover(m.Mov.Pos, v.Con(0f), Reglas.Radio, Reglas.Alto, out c); }
            foreach (Npc n in S.Npcs) if (Comun(n)) n.Mov.Pos = S.Mundo.Mover(n.Mov.Pos, (dir * (Fuerza * 0.8f * dt)).Con(0f), Reglas.Radio, Reglas.Alto, out c);
            foreach (Objeto o in plata) if (!o.Borrar) { V2 q = o.Pos.XZ + dir * (3f * dt); if (S.Mundo.Libre(q.Con(o.Pos.Y + 0.2f), 0.2f, 0.3f)) o.Pos = q.Con(S.Mundo.Suelo(q.X, q.Z, o.Pos.Y) + 0.3f); }
        }
    }

    /// <summary>"¿Tengo luz?": la encuesta de Ian, y la calle le hace caso al resultado.</summary>
    sealed class LanceTengoLuz : Lance
    {
        public const float Vota = 10f, Dura = 40f, Radio = 80f; int salio = -1; float desde;            // 1 hay luz, 0 a oscuras, 2 parpadea
        public int Salio { get { return salio; } }
        public LanceTengoLuz() : base("tengo_luz") { }
        public override float Peso() { return (S.Run.Mods & Modificador.CorteDeLuz) != 0 ? 0f : 1f; }
        public override bool Puede() { return X.Preguntar("Encuesta de Ian: ¿Tengo luz?", "E: Sí, tienes luz", Vota, 0.6f, null, Resultado); }
        public override void Partir() { AyudaOla2.AlGrupo(S, "Ian", "¿Tengo luz? Sí / No"); }
        void Resultado(int si, int son)
        {
            if (Fin) return; desde = T; salio = si * 2 > son ? 1 : si * 2 == son ? 2 : 0; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "barrio", N = salio, A = (int)(salio == 2 ? 10f : Dura), Pos = Foco.Pos, Para = -1 }); S.Toast(-1, salio == 1 ? "Ganó el Sí: se prendió todo el barrio y nadie bosteza" : salio == 0 ? "Ganó el No: se apagó el barrio. Agachado no te ve nadie" : "Empate: la luz no sabe qué hacer", salio == 1 ? 1 : 0); P = Foco.Pos.XZ;
        }
        public override void Tick(float dt)
        {
            if (salio < 0) { if (T > Vota + 2f) Fin = true; return; } if (T > desde + (salio == 2 ? 10f : Dura)) { Fin = true; return; }
            foreach (Monito m in S.Monitos)
            {
                if (!m.EnPie || m.Fantasma || D(m) > Radio) continue; bool oscuro = salio == 0 || salio == 2 && (int)(T * 3f) % 2 == 0;
                if (salio == 1) m.Sueno = Math.Max(0f, m.Sueno - Reglas.SuenoPorSeg * dt); else if (salio == 0 && m.Ent.Tiene(Boton.Agachar) && AyudaOla2.Afuera(m)) m.Poner("invisible", 0.3f);
                if (oscuro && !m.Linterna && AyudaOla2.Afuera(m) && m.Mov.EnSuelo && m.Mov.Vel.XZ.Largo > 4.4f && S.Azar.Prob((salio == 2 ? 0.1f : 0.06f) * dt)) { S.Flop(m, (m.Mov.Vel.XZ * 0.5f).Con(2.3f), 1f, Reglas.SueltaTropiezo); S.Toast(m, "No viste la cuneta. Prende la linterna", 2); }
            }
            if (salio == 1 && S.Tick % 30 == 0) foreach (Objeto o in S.Objetos) if (o.Tipo == TipoObjeto.Item && o.Item == Cosas.Lucas && S.MonitoCerca(o.Pos, 25f) != null) o.Marcar(Marca.Brillo, true);
        }
    }

    /// <summary>/kick: el grupo vota si echa a uno por un rato. Al echado no lo reconoce nadie, tampoco las enemigas.</summary>
    sealed class LanceKick : Lance
    {
        public const float Vota = 10f, Afuera15 = 15f, Rebota = 8f; Monito a, partio; bool resuelto; float vuelve;
        public LanceKick() : base("kick") { }
        public override bool Puede()
        {
            List<Monito> l = new List<Monito>(); foreach (Monito m in S.Monitos) { if (AyudaOla2.Raja(m) || m.Mov.Estado == Estado.Caido || m.CargadoPor != 0) return false; if (AyudaOla2.Afuera(m)) l.Add(m); } if (l.Count < 3) return false; S.Azar.Barajar(l); a = l[0]; foreach (Monito m in l) if (m.Ficha.Id == "tala" && S.Azar.Prob(0.5f)) a = m; partio = l[0] == a ? l[1] : l[0];
            return X.Preguntar("/kick " + a.Ficha.Nombre, "E: que se vaya", Vota, a.Ficha.Id == "tala" ? 0.6f : 0.35f, m => m != a, Resultado);
        }
        public override void Partir() { AyudaOla2.AlGrupo(S, partio.Ficha.Nombre, "/kick " + a.Ficha.Nombre); }
        void Resultado(int si, int son)
        {
            if (Fin) return; resuelto = true; bool sale = si >= son / 2 + 1; Monito m = sale ? a : partio; a = m; vuelve = T + (sale ? Afuera15 : Rebota); if (!m.EnPie) return; m.Poner("invisible", vuelve - T); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "disfraz:nadie", A = m.Id, N = vuelve - T, Pos = m.Pos, Para = -1 });
            S.Toast(-1, sale ? "Echaron a " + m.Ficha.Nombre + " del grupo" : "No alcanzó. El echado es " + m.Ficha.Nombre + ", por partir la votación", 0); S.Toast(m, "Te echaron: por un rato nadie te reconoce, ellas tampoco", 1);
        }
        public override void Tick(float dt) { if (!resuelto) { if (T > Vota + 2f) Fin = true; return; } if (T < vuelve) return; if (a.EnPie) { S.Curar(a, 10f); S.Toast(-1, "Agregaron a " + a.Ficha.Nombre + " al grupo", 0); S.Decir(a, "¿Qué hice?"); } Fin = true; }
    }

    /// <summary>Todos son Abdo: las que persiguen se confunden, uno queda de Abdo −1 y si le pegan a cualquiera lloran todos.</summary>
    sealed class LanceTodosAbdo : Lance
    {
        public const float Dura = 20f, Piensan = 2f, AlReves = 6f; Monito menosUno; float tLlanto;
        public LanceTodosAbdo() : base("todos_abdo") { }
        public override bool Puede() { int n = 0; foreach (Monito m in S.Monitos) if (AyudaOla2.Afuera(m)) n++; if (n < 2) return false; foreach (Npc e in S.Npcs) if (Comun(e) && e.Es(Marca.Persiguiendo)) return true; return S.TFase > 240f; }
        public override void Partir()
        {
            AyudaOla2.AlGrupo(S, "Palacios", "1. Abdo 2. Abdo 3. Abdo 4. Abdo -1"); S.Toast(-1, "Esta noche todos son Abdo", 0); List<Monito> l = new List<Monito>(); foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma) { l.Add(m); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "disfraz:abdo", A = m.Id, N = Dura, Pos = m.Pos, Para = -1 }); if (m.Ficha.Id == "abdo") { m.Recarga = 0f; S.Toast(m, "Tú eres el de verdad: poder cargado", 1); } }
            menosUno = S.Azar.Uno(l); menosUno.Poner("al_reves", AlReves); S.Toast(menosUno, "Eres Abdo −1: caminas al revés un ratito", 2);
            foreach (Npc n in S.Npcs) if (Comun(n)) { S.Aturdir(n, Piensan); n.Objetivo = S.Azar.Uno(l).Id; if (S.Azar.Prob(0.4f)) S.Decir(n, "¿Cuál era?"); }
        }
        public override void Tick(float dt)
        {
            if (menosUno.Tiene("al_reves") && menosUno.EnPie) menosUno.Ent.Mover = -menosUno.Ent.Mover; if (tLlanto > 0f) tLlanto -= dt; if (T >= Dura) Fin = true;
        }
        public override float AlDanar(Monito m, Entidad quien, float dano)
        {
            if (quien == null || tLlanto > 0f) return dano; tLlanto = 5f; S.Toast(-1, "Le pegaron a un Abdo: lloran todos", 0);
            foreach (Monito o in S.Monitos) if (AyudaOla2.Afuera(o)) { Objeto c = S.CrearObjeto(TipoObjeto.Charco, o.Pos + new V3(0, 0.03f, 0), 4f, o.Id, "llanto"); c.Radio = 0.8f; } return dano;
        }
    }

    /// <summary>"Señores, ¿alguien banca cerro ahora?" Se contesta con E, se sube y arriba hay que quedarse mirando.</summary>
    sealed class LanceCerro : Lance
    {
        public const float Vota = 10f, Sube = 75f, Mira = 5f, Radio = 12f, Max = 260f, Sueno = 15f, Revela = 150f; readonly Dictionary<int, float> miran = new Dictionary<int, float>(); readonly HashSet<int> van = new HashSet<int>(), listos = new HashSet<int>(); int vez; float desde = -1f, repite; string nombre;
        static readonly string[] Husos = { "Señores, ¿alguien banca cerro ahora?", "¿Cerro ahora? Acá son las 9 de la mañana", "Último llamado: cerro ahora. Escribo desde otro huso horario" };
        public LanceCerro() : base("cerro_ahora") { }
        public override float Peso() { return 1.4f; }
        public override bool Puede()
        { Lugar l = null; float md = Max; foreach (Lugar x in S.Mundo.Lugares) if (x.Id.StartsWith("cerro", StringComparison.Ordinal) || x.Hace("mirador")) { float d = V2.Dist(x.Entrada, Foco.Pos.XZ); if (d < md && d > 25f) { md = d; l = x; } } if (l == null || !Encuestar(0)) return false; P = l.Entrada; nombre = l.Nombre; return true; }
        bool Encuestar(int n) { return X.Preguntar(Husos[n], "E: voy", Vota, 0.35f, null, (si, son) => { if (Fin) return; if (si == 0) { repite = T + 4f; vez++; return; } desde = T; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "luz", N = Sube, Pos = Piso(P) + new V3(0, 6f, 0), Para = -1 }); S.Toast(-1, "Se prendió una luz arriba: " + nombre, 1); foreach (Monito m in S.Monitos) if (!AyudaOla2.EsJugador(m) && m.EnPie && D(m) < 90f && S.Azar.Prob(0.6f)) { van.Add(m.Id); S.Aviso("voy", m, AyudaOla2.Mult(P.X) + "|" + AyudaOla2.Mult(P.Z)); } }); }
        public override void Partir() { AyudaOla2.AlGrupo(S, "Risv", Husos[0]); }
        public override void Tick(float dt)
        {
            if (desde < 0f) { if (repite <= 0f || T < repite) { if (T > 60f) Fin = true; return; } repite = 0f; if (vez >= Husos.Length || !Encuestar(vez)) { S.Toast(-1, "Risv subió solo", 0); Fin = true; return; } AyudaOla2.AlGrupo(S, "Risv", Husos[vez]); foreach (Monito m in S.Monitos) m.Bateria = Math.Max(0f, m.Bateria - 2f); return; }
            foreach (Monito m in S.Monitos)
            {
                if (!AyudaOla2.Afuera(m) || listos.Contains(m.Id)) continue; float t; miran.TryGetValue(m.Id, out t); if (D(m) > Radio) { if (t > 0f) miran[m.Id] = 0f; continue; } if (t == 0f && miran.Count == 0) { AyudaOla2.AlGrupo(S, m.Ficha.Nombre, "Estoy arriba, ¿los espero?"); S.DarPlata(m, 1); }
                if (m.Mov.Vel.XZ.Largo > 0.6f) { miran[m.Id] = 0.01f; continue; } miran[m.Id] = t += dt; if (t < Mira) continue; listos.Add(m.Id); m.Mov.Pila = Reglas.PilaMax; m.Quieto = 0f; S.Despabilar(m, Sueno); S.Parada(m, "cerro"); S.Toast(m, "Se ve todo el pueblo. Valió la pena", 1); S.Visual("estrellas", m.Pos + new V3(0, 2f, 0), 2f, m.Id);
                if (listos.Count == 1) { foreach (Objeto o in S.Objetos) if (o.Tipo == TipoObjeto.Item && o.Item == Cosas.Lucas && V2.Dist(o.Pos.XZ, P) < Revela) o.Marcar(Marca.Brillo, true); foreach (Npc n in S.Npcs) if (n.Hostil && V2.Dist(n.Pos.XZ, P) < Revela) n.Poner("marcada", 40f); }
                if (listos.Count == 3) foreach (Monito o in S.Monitos) if (listos.Contains(o.Id)) o.Poner("rapido", 10f, 1.25f);
            }
            if (T > desde + Sube) { if (listos.Count == 0) AyudaOla2.AlGrupo(S, "Risv", "Bueno, bajé"); Fin = true; }
        }
    }
}
