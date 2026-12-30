using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>La vereda VIP: un cordón, un portero y un sillón en medio de la nada. Se entra contestando de memoria la lista o colándose cuando el portero mira para otro lado.</summary>
    public sealed class EncLista : Encuentro
    {
        static readonly string[] Lugares = { "selvatik", "salvaje", "one", "teatro_alicia" }, FPortero = { "¿Nombre?", "¿Tú eres el 3 o el 3?", "Aquí hay nueve treses", "Ambiente seleccionado", "La vereda está llena, caballero" }, FAmigos = { "Tengo lista", "Yo vengo con él" };
        Npc portero; readonly Npc[] grupo = new Npc[3]; int intentos; float tGiro, mira, tHabla, tGrupo; V2 frente, cordon, sillon; readonly Dictionary<int, float> visto = new Dictionary<int, float>(); readonly HashSet<int> pases = new HashSet<int>(); bool beals;
        /// <summary>Una vez por noche cada uno: el premio de entrar y el rato en el sillón.</summary>
        readonly HashSet<int> premiados = new HashSet<int>(), sentados = new HashSet<int>();
        struct Echado { public Monito M; public float T; } readonly List<Echado> echados = new List<Echado>();
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "Vereda VIP. Solo con lista"; } }
        public override int Personajes { get { return 3; } }
        public override bool Ocupado { get { return echados.Count > 0 || base.Ocupado; } }
        public V2 Sillon { get { return sillon; } }
        public Npc Portero { get { return portero; } }
        protected override void Armar()
        {
            frente = Mate.Dir(Rumbo); cordon = Pos; sillon = S.Mundo.Caminable(Pos - frente * 6f); portero = Crear("guardia_candelaria", Pos + frente.Derecha * 1.4f, Rumbo); if (portero != null) portero.EstadoIA = Propio; mira = Rumbo; Poner(Utileria.Cordon, cordon, Rumbo, 1.5f); Objeto s = Poner(Utileria.Sillon, sillon, Rumbo); s.Marcar(Marca.Brillo, true);
            for (int i = 0; i < 3; i++) { grupo[i] = Crear("colado", Al(9f, (i - 1) * 0.9f), Rumbo + Mate.PI, true); if (grupo[i] != null) grupo[i].EstadoIA = Propio; }
            V3 p = Piso(Al(1.6f, 0f)); Tecla("lista", p, 2.4f, 0f, m => Cerrada(m) ? null : "Decir que estás en la lista", m => Hablar(m, false)); Tecla("lista_mirar", p + (frente.Derecha * -1.5f).Con(0f), 2f, 0f, m => Cerrada(m) || m.Plata < 1 ? null : "Mirar bien la lista (1 luca)", m => Hablar(m, true));
            if (portero != null) Tecla("portero", portero.Pos, 2.2f, 0f, m => tHabla <= 0f && (M.Jugandolo(this) > 0 || m.Ent.Tiene(Boton.Agachar)) ? "Meterle conversa al portero" : null, m => { tHabla = 4f; mira = Mate.Rumbo(m.Pos.XZ - portero.Mov.Pos.XZ); Participa(m); S.Decir(m, "¿Y a qué hora es la cosa?"); }, portero).Prioridad = 2;
            Tecla("sillon_vip", Piso(sillon), 1.8f, 0f, m => pases.Contains(m.Id) && !sentados.Contains(m.Id) && !Agarrado(m) ? "Sentarse en el sillón VIP" : null, m => { sentados.Add(m.Id); Agarrar(m, Estado.Sentado, Piso(sillon) + (frente.Derecha * (echados.Count * 0.7f - 0.7f)).Con(0.1f), Rumbo); echados.Add(new Echado { M = m, T = 15f }); m.Poner("regenera", 15f, 1f); });
        }
        bool Cerrada(Monito m) { return intentos >= 2 || M.Jugandolo(this) > 0 || pases.Contains(m.Id); }
        void Hablar(Monito m, bool paga)
        {
            if (M.Perseguido(m) || paga && !S.Pagar(m, 1)) return; bool risv = M.DelGrupo("risv") != null && !S.Azar.Prob(0.1f); if (risv) { Monito r = M.DelGrupo("risv"); S.Decir(r, "Tengo lista"); }
            if (M.Abrir(this, m, BancoPreguntas.Lista(S.Azar, paga ? 4f : 2.5f), risv ? -0.15f : 0f, 0, paga ? 1 : 0) == null) { if (paga) S.DarPlata(m, 1); return; } intentos++; Participa(m); Di(portero, FPortero, true);
        }
        public override void AlTerminarMini(Sesion s)
        {
            if (s.Interrumpida) { intentos--; return; } Monito m = s.M;
            if (s.Gano) { foreach (Monito o in S.Monitos) if (o.EnPie && !o.Fantasma && D(o, m.Pos.XZ) < 5f) { pases.Add(o.Id); if (o.Jugador >= 0) { Pasar(o); if (o != m) S.Decir(o, "Yo vengo con él"); } } Regalar(m, "piscola"); s.Lucas = Premiar(m, 3); S.Toast(m, "Estaban en la lista. Había 3 lucas entre los cojines", 1); }
            else if (s.Resultado > 0f) { pases.Add(m.Id); Pasar(m); S.Toast(m, "Pasa tú. Solo tú", 0); } else Afuera(m);
        }
        void Pasar(Monito m) { if (!premiados.Add(m.Id)) return; S.Curar(m, 30f); CargarPoder(m); }
        void Afuera(Monito m) { Di(portero, "La vereda está llena, caballero"); S.Flop(m, (frente * 8f).Con(3.5f), 1.2f); Ruido(m, "20"); S.Toast(m, "Afuera. De la vereda", 2); }
        bool Ve(Monito m) { if (portero == null) return false; V2 v = m.Pos.XZ - portero.Mov.Pos.XZ; return v.Largo < 8f && Math.Abs(Mate.DifAngulo(mira, Mate.Rumbo(v))) < 0.61f; }
        /// <summary>Detrás del cordón.</summary>
        bool Adentro(Monito m) { V2 v = m.Pos.XZ - cordon; return V2.Punto(v, frente) < -0.6f && v.Largo < 11f; }
        protected override void Pasar(float dt)
        {
            for (int i = echados.Count - 1; i >= 0; i--) { Echado e = echados[i]; e.T -= dt; Monito m = e.M; bool sale = e.T < 14.4f && (m.Ent.Mover.Largo2 > 0.2f || m.Apreto(Boton.Saltar)); echados[i] = e; if (Agarrado(m) && e.T > 0f && !sale) continue; if (Agarrado(m)) { Largar(m); m.Sacar("regenera"); } echados.RemoveAt(i); }
            if (Vivo(portero)) { if (tHabla > 0f) tHabla -= dt; else if ((tGiro -= dt) <= 0f) { tGiro = S.Azar.Entre(3f, 4f); mira = Rumbo + S.Azar.Entre(-2.4f, 2.4f); } portero.Mov.Rumbo = Mate.GirarHacia(portero.Mov.Rumbo, mira, 2.5f * dt); S.MoverNpc(portero, new V2(0, 0), 0f); }
            tGrupo += dt; if (tGrupo > 16f) tGrupo = 0f; for (int i = 0; i < 3; i++) if (Vivo(grupo[i])) Ir(grupo[i], tGrupo < 12f ? Pos + frente * 9f + frente.Derecha * (i - 1f) : sillon + frente.Derecha * (i * 0.9f + 2f), 2.6f, 0.4f);         // cada 12 s entra un lote de curados
            if (!beals && S.Tick % 90 == 0) { Monito b = M.AmigoLlamado("beals", Pos, 14f); if (b != null) { beals = true; S.Mandar(b, sillon + frente.Derecha * -1.2f); S.Decir(b, "¿Se va a comer eso?"); } }
            foreach (Monito m in S.Monitos)
            {
                if (!M.Libre(m) || pases.Contains(m.Id) || !Adentro(m)) continue; float v; visto.TryGetValue(m.Id, out v); bool mezclado = false; if (tGrupo >= 12f) foreach (Npc g in grupo) mezclado |= Vivo(g) && V2.Dist(g.Mov.Pos.XZ, m.Pos.XZ) < 1.2f;
                v = Ve(m) && !mezclado ? v + dt * (m.Es(Marca.Agachado) ? 1f : 1.6f) : Math.Max(0f, v - dt); visto[m.Id] = v; if (v > 0.5f) { visto[m.Id] = 0f; Participa(m); Afuera(m); continue; }
                if (V2.Dist(m.Pos.XZ, sillon) < 1.8f) { pases.Add(m.Id); Participa(m); Pasar(m); S.Toast(m, "Te colaste a la vereda VIP", 1); }
            }
            if (intentos >= 2 && !Ocupado && sentados.Count >= pases.Count && M.JugadorCerca(Pos, 25f) == null) Cerrar();
        }
        protected override void AlCerrar() { foreach (Echado e in echados) e.M.Sacar("regenera"); echados.Clear(); }
        protected override void AlGuardar() { AlCerrar(); }
    }

    /// <summary>Bájate que te van a echar: una tarima sola. Arriba se junta una luca por segundo mientras aguantas los tirones; el guardia viene cada vez más rápido y si te agarra no cobras.</summary>
    public sealed class EncTarima : Encuentro
    {
        static readonly string[] Lugares = { "selvatik", "domos", "terraza_arrayan", "salvaje" }, FPublico = { "¡Bájate!", "¡Otra!", "¿Ese no es el de la canción?" }, FGuardia = { "Caballero. Caballero. Caballero" };
        const float Ancho = 3f, Fondo = 1.5f, Parte = 20f; sealed class Arriba { public Monito M; public float T; } readonly List<Arriba> arriba = new List<Arriba>(); readonly HashSet<int> subieron = new HashSet<int>(), preguntaron = new HashSet<int>();
        Npc guardia; Objeto tarima; float tShow, tTiron, tPara, pozo, tVacia; bool paroSolo, risv; V2 frente, puesto;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "La tarima está sola"; } }
        public override int Personajes { get { return 3; } }
        public override bool Ocupado { get { return arriba.Count > 0 || base.Ocupado; } }
        public float Pozo { get { return pozo; } }
        protected override void Armar()
        {
            frente = Mate.Dir(Rumbo); tarima = Poner(Utileria.Tarima, Pos, Rumbo, Ancho * 0.5f); tarima.Marcar(Marca.Brillo, true); Curados(5, Pos + frente * 1f, 4.5f, Rumbo - 1.3f, 2.6f); puesto = S.Mundo.Caminable(Pos - frente * Parte); guardia = Crear("guardia_candelaria", puesto, Rumbo); if (guardia != null) guardia.EstadoIA = Propio;
            Tecla("tarima", Piso(Pos), 2.6f, 0f, m => arriba.Count >= 2 || subieron.Contains(m.Id) || Esta(m) ? null : "Subirse y ponerse en T", Subir);
            if (guardia != null) Tecla("guardia_lista", guardia.Pos, 2.6f, 0f, m => arriba.Count > 0 && !Esta(m) && tPara <= 0f && !preguntaron.Contains(m.Id) ? "Preguntarle por la lista" : null, m => { preguntaron.Add(m.Id); tPara = 4f; Participa(m); S.Decir(m, "Disculpe, ¿estoy en la lista?"); }, guardia);
        }
        bool Esta(Monito m) { foreach (Arriba a in arriba) if (a.M == m) return true; return false; }
        void Subir(Monito m) { if (M.Perseguido(m)) return; if (arriba.Count == 0) { tShow = tTiron = pozo = 0f; paroSolo = false; preguntaron.Clear(); } subieron.Add(m.Id); arriba.Add(new Arriba { M = m }); V3 p = Piso(Pos + frente.Derecha * (arriba.Count == 1 ? -0.4f : 0.6f)); m.Poner(p); m.Poner("pose_t", 60f); S.Visual("pose_t", m.Pos, 60f, m.Id); Participa(m); S.Toast(m, "1 luca por segundo. Camina para no caerte, salta para bajarte y cobrar", 0); S.Sonido("cumbia", tarima.Pos); }
        protected override void Pasar(float dt)
        {
            if (arriba.Count == 0) { if (Vivo(guardia)) Ir(guardia, puesto, 3f, 0.8f); Animar(dt); return; } tShow += dt; pozo = Math.Min(arriba.Count > 1 ? 20f : 14f, pozo + arriba.Count * dt);
            if (S.Tick % 75 == 0 && gente.Count > 0) { S.DecirUna(gente[S.Azar.Entre(0, gente.Count)], FPublico); S.Visual("notas", tarima.Pos); }
            tTiron += dt; bool tira = tTiron > 1.5f; if (tira) tTiron = 0f; float lado = S.Azar.Prob(0.5f) ? 1f : -1f, fuerza = S.Azar.Entre(4f, 6f);
            for (int i = arriba.Count - 1; i >= 0; i--)
            {
                Arriba a = arriba[i]; Monito m = a.M; a.T += dt; if (!m.EnPie || m.Mini != "") { Bajar(a); continue; } V2 v = m.Pos.XZ - Pos; float x = V2.Punto(v, frente.Derecha), z = V2.Punto(v, frente);
                if (m.Apreto(Boton.Saltar)) { Cobro(a, 1f, "Te bajaste a tiempo"); continue; }
                if (Math.Abs(x) > Ancho * 0.5f || Math.Abs(z) > Fondo * 0.5f + 0.3f || m.Mov.Estado == Estado.Flop) { Cobro(a, 0.5f, "Te caíste de la tarima: cobras la mitad"); if (m.Mov.Estado != Estado.Flop) S.Flop(m, v.Normal.Con(1.5f), 1f, 0.2f); continue; } if (tira) S.Empujar(m, (frente.Derecha * (lado * fuerza)).Con(0f));
            }
            if (Vivo(guardia)) Guardia(dt);
        }
        void Animar(float dt) { if (risv || (tVacia += dt) < 10f) return; Monito r = M.AmigoLlamado("risv", Pos, 14f); if (r != null && M.JugadorCerca(Pos, 18f) != null) { risv = true; S.Decir(r, "Nono, un minuto más"); S.Decir(gente.Count > 0 ? gente[0] : (Entidad)r, "¡Bájate!"); } }
        void Guardia(float dt)
        {
            if (tPara > 0f) { tPara -= dt; S.MoverNpc(guardia, new V2(0, 0), 0f); return; } if (!paroSolo && tShow > 5f) { paroSolo = true; Monito a = M.Amigo(guardia.Mov.Pos.XZ, 25f, x => Papeles.De(x.Ficha.Id) == Papel.SeMete || M.Solo); if (a != null) { tPara = 4f; S.Decir(a, "Bájate, te van a echar"); S.Decir(guardia, "¿Qué lista?"); return; } }
            Monito m = arriba.Count > 0 ? arriba[0].M : null; if (m == null) return; if (S.Tick % 90 == 0) Di(guardia, FGuardia); if (!Ir(guardia, m.Pos.XZ, 0.8f + 0.12f * tShow, 1.2f)) return;
            for (int i = arriba.Count - 1; i >= 0; i--) { Monito x = arriba[i].M; Bajar(arriba[i]); Castigar(x, 10f, "lo sacó el guardia de la tarima"); S.Flop(x, (frente * 8f).Con(3.5f), 1.5f); S.Toast(x, "Te agarró el guardia. No cobras", 2); } pozo = 0f; Fin();
        }
        void Bajar(Arriba a) { arriba.Remove(a); a.M.Sacar("pose_t"); S.Visual("pose_t", a.M.Pos, 0f, a.M.Id); if (arriba.Count == 0) Fin(); }
        void Cobro(Arriba a, float parte, string txt) { int n = (int)(pozo / arriba.Count * parte + 0.01f); pozo -= pozo / arriba.Count; float t = a.T; Monito m = a.M; Bajar(a); if (n > 0) Premiar(m, n); if (t >= 11f) CargarPoder(m); S.Toast(m, txt + (n > 0 ? "" : ". Nadie alcanzó a tirar plata"), n > 0 ? 1 : 0); S.Visual("confeti", m.Pos); }
        void Fin() { int quedan = 0; foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && m.EnPie && !subieron.Contains(m.Id)) quedan++; if (quedan == 0) Cerrar(); }
        protected override void AlCerrar() { foreach (Arriba a in arriba) { a.M.Sacar("pose_t"); S.Visual("pose_t", a.M.Pos, 0f, a.M.Id); } arriba.Clear(); }
        protected override void AlGuardar() { AlCerrar(); }
    }
}
