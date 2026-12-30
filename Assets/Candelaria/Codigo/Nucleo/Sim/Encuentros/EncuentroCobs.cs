using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Los del COBS en tercer tiempo: cuatro monitos anchos que te cierran el paso. Scrum en grupo, fondo blanco uno contra uno, o esquivar dos embestidas. Rivales de broma: al final es abrazo.</summary>
    public sealed class EncCobs : Encuentro
    {
        enum Modo { Pasean, Esperan, Juegan, Embisten, SeVan }
        static readonly string[] Lugares = { "cda", "cancha_cda" };
        static readonly string[] FPatota = { "Esto se queda en la cancha", "¿Tú juegas o miras?", "El tercer tiempo es sagrado", "Fondo blanco, sin respirar" }, FPierden = { "Bien jugado, perro. ¿Vai al asado?" }, FAmigos = { "¡Bancobs!", "¡Odio cobs!" };
        const float RapidezCarga = 9f; readonly Npc[] patota = new Npc[4]; readonly Junta scrum = new Junta(); Npc funado; Modo modo; float tEspera, tCarga, tEscolta, tGolpe, tCanto; V2 avance, carga; Npc embiste; bool leDio; int cargas; Monito duenoEscolta, blanco;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "Vienen los del COBS. Es tercer tiempo"; } }
        public override int Personajes { get { return 4; } }
        public override bool Ocupado { get { return scrum.Abierta || modo == Modo.Embisten || tEscolta > 0f || base.Ocupado; } }
        public string Etapa { get { return modo.ToString(); } }
        protected override void Armar()
        {
            modo = Modo.Pasean; avance = Mate.Dir(Rumbo); for (int i = 0; i < 4; i++) { patota[i] = Crear("del_cobs", Al(0f, (i - 1.5f) * 1.1f), Rumbo); if (patota[i] != null) { patota[i].EstadoIA = Propio; patota[i].Radio = 0.5f; } }
            if (S.Azar.Prob(0.35f)) funado = Crear("funado_cobs", Al(3f, 25f), Rumbo); if (funado != null) funado.EstadoIA = Propio;
            if (patota[0] != null) Tecla("scrum", patota[0].Pos, 2.8f, 0f, m => modo == Modo.SeVan || modo == Modo.Embisten || M.Jugandolo(this) > 0 ? null : scrum.Abierta ? scrum.Puede(m) ? "Sumarse al scrum" : null : "Aceptar el scrum", m => { if (M.Perseguido(m)) return; if (scrum.Abierta) scrum.Sumar(m); else { scrum.Partir(m); modo = Modo.Juegan; S.Decir(patota[0], "¡Agáchense... toquen..."); } Participa(m); }, patota[0]);
            if (patota[1] != null) Tecla("fondo_blanco", patota[1].Pos, 2f, 0f, m => modo == Modo.SeVan || modo == Modo.Embisten || scrum.Abierta || M.Jugandolo(this) > 0 ? null : "Fondo blanco contra el COBS", m => { if (M.Perseguido(m)) return; float n = M.Dificultad(m, "fondo_blanco"); if (M.Abrir(this, m, Minis.FondoBlanco(n, patota[1].Ficha.Id), 0f, 0, 0, 1) == null) return; modo = Modo.Juegan; Participa(m); Di(patota[1], "Fondo blanco, sin respirar"); }, patota[1]);
        }
        V2 Centro { get { return patota[0] != null ? patota[0].Mov.Pos.XZ : Pos; } }
        void Formar(float rapidez) { V2 c = Pos, d = avance.Derecha; for (int i = 0; i < 4; i++) if (Vivo(patota[i]) && patota[i] != embiste) Ir(patota[i], c + d * ((i - 1.5f) * 1.1f), rapidez, 0.3f); }
        void QueMiren(Monito m) { foreach (Npc n in patota) if (Vivo(n) && n != embiste) { S.MoverNpc(n, new V2(0, 0), 0f); if (S.Tick % 6 == 0) Mirar(n, m); } }

        protected override void Pasar(float dt)
        {
            if (patota[0] == null) { Cerrar(); return; } if (tEscolta > 0f) { Escoltar(dt); return; }
            if ((tCanto += dt) > 7f) { tCanto = 0f; Di(patota[S.Azar.Entre(0, 4)], FPatota); } Funado();
            switch (modo)
            {
                case Modo.Pasean:
                    if (LugarId == "" && V2.Dist(Pos, Centro) < 3f) { float m; V2 dir; int k = T.MasCerca(Pos, out m); if (m > 50f) { Pos = Pos + (T.Punto(k, m - 6f, out dir) - Pos).Normal * (2.2f * dt); avance = -dir; } } Formar(2.6f);
                    Monito cerca = M.JugadorCerca(Centro, 12f); if (cerca != null) { modo = Modo.Esperan; tEspera = 10f; blanco = cerca; Pos = Centro; S.Decir(patota[0], "¿Tú juegas o miras?"); } break;
                case Modo.Esperan: QueMiren(blanco); tEspera -= dt; if (tEspera <= 0f) { Monito b = M.JugadorCerca(Centro, 18f); if (b == null) { modo = Modo.Pasean; break; } Embestir(b); } break;
                case Modo.Juegan:
                    QueMiren(blanco); if (scrum.Abierta) { if (scrum.Lista(dt, m => M.Libre(m) && D(m, Centro) < 9f)) Scrum(); } else if (!base.Ocupado) { modo = Modo.Esperan; tEspera = 8f; } break;
                case Modo.Embisten: Cargar(dt); break;
                case Modo.SeVan: Cerrar(); break;
            }
        }
        // ---------- scrum ----------
        static float Extra(Monito m) { return m.Ficha.Id == "prato" ? 0.5f : m.Ficha.Id == "pablo" ? 0.25f : 0f; }
        void Scrum()
        {
            foreach (Monito m in S.Monitos) if (scrum.Quienes.Count < 4 && M.Libre(m) && D(m, Centro) < 3f) scrum.Sumar(m);             // todos los que estén encima se suman
            Partida p = new Partida(); for (int i = 0; i < 2 && scrum.Quienes.Count + p.Maquina.Count < 4; i++) { Monito a = M.Amigo(Centro, 15f, x => !p.Maquina.Contains(x) && x.Ficha.Id != "pepo"); if (a == null) break; p.Maquina.Add(a); M.Llamar(a, 18f, 1.2f, patota[0]); }
            int todos = scrum.Quienes.Count + p.Maquina.Count, sem = M.NuevaSemilla(); if (todos == 1) { todos = 2; S.Decir(patota[2] ?? patota[0], "Yo voy con ustedes, para que sea justo"); } foreach (Monito a in p.Maquina) p.Puntos.Add(Mate.Limitar(M.PuntajeMaquina(a) + (int)(Extra(a) * 20f), 0, 100));
            foreach (Monito m in scrum.Quienes) { Participa(m); M.Abrir(this, m, Minis.Scrum(1f + 0.25f * (todos - 1) + Extra(m), patota[0].Ficha.Id), 0f, sem, 0, 0, p); } scrum.Vaciar(); if (p.Todas.Count == 0) { modo = Modo.Esperan; tEspera = 6f; return; } S.Decir(patota[0], "¡YA!"); S.Sonido("silbato", patota[0].Pos);
        }
        public override void AlTerminarPartida(Partida p)
        {
            modo = Modo.Esperan; tEspera = 10f; if (p.Todas.Count == 0) return; int prom = p.Promedio; float r = prom >= 55 ? 1f : prom >= 43 ? 0.5f : 0f; bool prato = false; List<Monito> l = new List<Monito>(); foreach (Sesion s in p.Todas) { s.Resultado = r; l.Add(s.M); prato |= s.M.Ficha.Id == "prato"; } foreach (Monito a in p.Maquina) prato |= a.Ficha.Id == "prato"; int k = prato ? 2 : 1;
            Monito g = M.Amigo(Centro, 14f); if (g != null) S.DecirUna(g, FAmigos);
            if (r >= 1f) { int n = Repartir(l, (6 + l.Count - 1) * k), c = n / l.Count; foreach (Sesion s in p.Todas) s.Lucas = c; Di(patota[0], FPierden, true); tEscolta = 45f; duenoEscolta = l[0]; tGolpe = 0f; foreach (Monito m in l) S.Toast(m, "¡Ganaron el scrum! Dos del COBS los escoltan 45 segundos", 1); S.Visual("confeti", patota[0].Pos); }
            else if (r > 0f) { foreach (Monito m in l) { S.Curar(m, 10f); S.Toast(m, "Empate y abrazo colectivo", 0); } S.Visual("corazones", patota[0].Pos); modo = Modo.SeVan; }
            else { foreach (Sesion s in p.Todas) Pierde(s, 2 * k); modo = Modo.SeVan; }
        }
        void Pierde(Sesion s, int multa) { Monito m = s.M; int n = Cobrar(m, multa); s.Lucas = -n; Castigar(m, 10f, "un scrum del COBS"); Botar(m, m.Pos.XZ - Centro, 4f, 2f); Di(patota[0], FPierden, true); S.Toast(m, n > 0 ? "Perdiste: −" + n + (n == 1 ? " luca" : " lucas") + " para el asado" : "Perdiste. El asado te lo perdonan", 2); }
        // ---------- fondo blanco ----------
        public override void AlTerminarMini(Sesion s)
        {
            modo = Modo.Esperan; tEspera = 10f; if (s.Interrumpida) return; Monito m = s.M, b = M.AmigoLlamado("beals", m.Pos.XZ, 8f); if (b != null) { S.Decir(b, "¿Se va a tomar eso?"); S.Tomar(b, 12f, "jarra"); } S.Tomar(m, 20f, "jarra");
            if (s.Gano) { s.Lucas = Premiar(m, 4); m.Poner("pila_infinita", 12f); S.Toast(m, "¡Fondo blanco! 12 segundos sin cansarte", 1); modo = Modo.SeVan; } else if (s.Resultado > 0f) { S.Curar(m, 10f); S.Visual("corazones", m.Pos); S.Toast(m, "Casi. Igual te abrazaron", 0); modo = Modo.SeVan; } else { Pierde(s, 2); modo = Modo.SeVan; }
        }
        // ---------- embestida ----------
        void Embestir(Monito a) { modo = Modo.Embisten; embiste = null; foreach (Npc n in patota) if (Vivo(n) && (embiste == null || S.Azar.Prob(0.4f))) embiste = n; blanco = a; tCarga = -0.7f; leDio = false; if (embiste != null) { embiste.Extra = 1; S.Decir(embiste, "¡Vamos, wn!"); S.Sonido("silbato", embiste.Pos, 0.6f); } }
        void Cargar(float dt)
        {
            Npc n = embiste; if (!Vivo(n)) { modo = Modo.SeVan; return; } tCarga += dt; QueMiren(blanco);
            if (tCarga < 0f) { if (tCarga < -0.15f) { carga = (blanco.Pos.XZ - n.Mov.Pos.XZ).Normal; n.Mov.Rumbo = Mate.Rumbo(carga); } S.MoverNpc(n, new V2(0, 0), 0f); return; }
            n.Extra = 2; V2 antes = n.Mov.Pos.XZ; if (tCarga < 1.6f && n.Mov.Estado != Estado.Flop && !n.Tiene("aturdido")) S.MoverNpc(n, carga, RapidezCarga); else S.MoverNpc(n, new V2(0, 0), 0f); bool muro = tCarga > 0.3f && tCarga < 1.6f && V2.Dist(antes, n.Mov.Pos.XZ) < RapidezCarga * dt * 0.3f;
            if (!leDio && tCarga < 1.6f) foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && m.Mov.Estado != Estado.Adentro && m.Mov.Estado != Estado.EnAuto && m.Mov.Estado != Estado.Flop && D(m, n.Mov.Pos.XZ) < 1.2f) { leDio = true; Castigar(m, 8f, "lo embistió uno del COBS"); S.Flop(m, (carga * 7f).Con(2.5f), 1.6f); S.Sonido("golpe", m.Pos); break; }
            if (muro && !leDio) { S.Aturdir(n, 2.5f); S.Visual("estrellas", n.Pos + new V3(0, 1.8f, 0), 2.5f, n.Id); S.Sonido("golpe", n.Pos); leDio = true; tCarga = 1.6f; }
            if (tCarga < 2.6f) return; n.Extra = 0; embiste = null; if (++cargas >= 2) { Di(patota[0], FPierden, true); modo = Modo.SeVan; } else { modo = Modo.Esperan; tEspera = 4f; }
        }
        // ---------- premio: escolta ----------
        void Escoltar(float dt)
        {
            tEscolta -= dt; tGolpe -= dt; Monito d = duenoEscolta; if (tEscolta <= 0f || !d.EnPie) { tEscolta = 0f; Di(patota[0], "Ya, nosotros hasta aquí. ¡Vayan al asado!"); Cerrar(); return; } Pos = d.Pos.XZ;
            for (int i = 0; i < 4; i++) if (Vivo(patota[i])) { if (i > 1) { Ir(patota[i], patota[i].Meta, 2f, 1f); continue; } V2 a = d.Pos.XZ - Mate.Dir(d.Rumbo) * 1.6f + Mate.Dir(d.Rumbo).Derecha * (i == 0 ? 1.5f : -1.5f); float l = V2.Dist(a, patota[i].Mov.Pos.XZ); if (l > 40f) S.Mandar(patota[i], a); Ir(patota[i], a, l > 4f ? 7f : 3.4f, 0.8f); }
            if (tGolpe > 0f) return; foreach (Npc n in S.Npcs) if (n.Hostil && n.Ficha.Clase != "jefa" && !(n.Mente is Encuentro) && V3.Dist(n.Pos, d.Pos) < 6f) { tGolpe = 6f; S.Flop(n, ((n.Pos - d.Pos).XZ.Normal * 7f).Con(3f), 2f); S.Aturdir(n, 2f); S.Sonido("golpe", n.Pos); if (Vivo(patota[0])) S.Decir(patota[0], "¡Eso se queda en la cancha!"); break; }
        }
        // ---------- el funado ----------
        /// <summary>Anda solo y sigue al que se le acerque. Si llega donde la patota, ellos se cambian de vereda y se acabó.</summary>
        void Funado()
        {
            if (!Vivo(funado)) return; Monito m = M.JugadorCerca(funado.Mov.Pos.XZ, 11f); if (m != null) { Ir(funado, m.Pos.XZ, 3.4f, 2f); if (S.Tick % 150 == 0) S.DecirUna(funado, funado.Ficha.Frases); } else S.MoverNpc(funado, new V2(0, 0), 0f);
            if (modo == Modo.Juegan || modo == Modo.Embisten || V2.Dist(funado.Mov.Pos.XZ, Centro) > 8f) return; S.Decir(patota[0], "Uh, viene el funado. Crucen, crucen"); S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "Los del COBS vieron al Funado y se cambiaron de vereda", N = 1, Pos = patota[0].Pos, Para = -1, Radio = 40f }); Monito q = M.JugadorCerca(Centro, 14f); if (q != null) Participa(q); modo = Modo.SeVan;
        }
        protected override void AlCerrar() { scrum.Vaciar(); tEscolta = 0f; embiste = null; V2 lado = avance.Derecha * 14f; for (int i = 0; i < 4; i++) if (Vivo(patota[i])) { patota[i].EstadoIA = Quieto; patota[i].Meta = S.Mundo.Caminable(patota[i].Mov.Pos.XZ + lado); } }
        protected override void AlGuardar() { scrum.Vaciar(); tEscolta = 0f; embiste = null; modo = Modo.Pasean; }
    }
}
