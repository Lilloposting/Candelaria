using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Alcotest a pata: caminar derechito, rodear, o pasar agachado pegado a los conos. Los pacos los mueve ModuloGente (nacen sin Mente); si ese módulo no está, aquí mismo eligen a quien controlar.
    /// También contesta por cualquier paco del pueblo: aviso "prueba_paco" → abre la pantalla → aviso "prueba_lista" con 1, 0.5 o 0 (vacío si lo interrumpieron).
    /// </summary>
    public sealed class EncAlcotest : Encuentro
    {
        static readonly string[] FPaco = { "¿Venía apurado?", "Una cerveza, dicen todos", "Ese no es el cono", "Sople. No, sople. No aspire", "¿Anda a pie y aun así venía rápido?" };
        readonly Npc[] pacos = new Npc[2]; readonly List<Objeto> conos = new List<Objeto>(); readonly HashSet<int> yaFue = new HashSet<int>(); readonly Dictionary<int, float> espera = new Dictionary<int, float>(); Auto furgon; int controles; bool corrida, propio, donuts; float tConfusos, tOjo; const int PorPaco = 1;
        protected override string Aviso { get { return "Control más adelante. Pa que tengan ojo"; } }
        public override int Personajes { get { return 2; } }
        /// <summary>La instancia que solo contesta a los pacos del pueblo.</summary>
        internal void Suelto() { Paso = Paso.ALaVista; }
        /// <summary>Donde el mapa ya tiene control (evento alcotest), si queda a mano; si no, cruzados en la ruta.</summary>
        public override bool ElegirLugar() { V2 p; if (ModuloEncuentros.Puntos.TryGetValue("alcotest", out p) && T.Dist(p) < 150f && M.Cabe(p, this)) { float r; Pos = S.Mundo.PuntoAuto(p, out r); Rumbo = r; return true; } return M.EnLaCalle(this, true); }
        protected override void Armar()
        {
            propio = false; tOjo = 0f; V2 l = Mate.Dir(Rumbo).Derecha; for (int i = 0; i < 2; i++) { FichaNpc f = S.Fichas.Npc("pacos"); Npc ya = S.NpcCerca(Pos.Con(0f), 30f, x => x.Ficha == f && x != pacos[0] && !(x.Mente is Encuentro)); if (f != null && ya != null) { pacos[i] = ya; continue; }           // el director ya puso un control aquí: se usa ese
                Npc n = f != null ? S.CrearNpc(f.Id, Pos + l * (i * 3f - 1.5f), Rumbo) : Crear("pacos", Pos + l * (i * 3f - 1.5f), Rumbo); pacos[i] = n; if (f != null) gente.Add(n); }
            conos.Clear(); for (int i = 0; i < 4; i++) conos.Add(Poner(Utileria.Cono, Al((i - 1.5f) * 2.4f, 3.4f), Rumbo, 0.4f)); Poner(Utileria.Meta, Al(6f, 0f), Rumbo);
            Tecla("alcotest", Piso(Pos), 3f, 0f, m => yaFue.Contains(m.Id) || donuts || tConfusos > 0f || M.Jugandolo(this) > 0 ? null : "Caminar derechito", m => Probar(m, 0f));
            Tecla("correr_linea", Piso(Al(2.5f, 0f)), 2.4f, 0f, m => corrida || M.Jugandolo(this) == 0 && !yaFue.Contains(m.Id) ? null : "Correrles la línea", m => { corrida = true; Participa(m); if (S.Azar.Prob(0.6f)) { tConfusos = 4f; S.Toast(m, "Los pacos andan buscando la línea", 1); Di(pacos[0], "Ese no es el cono"); } else { S.Toast(m, "Te vieron. Te miraron feo", 2); Ruido(m, "20"); } });
            Tecla("donuts_pacos", Piso(Pos), 3f, 0f, m => propio && !donuts && m.TieneItem("donuts") ? "Convidarles donuts" : null, m => { if (!S.Quitar(m, "donuts")) return; donuts = true; Participa(m); foreach (Monito o in S.Monitos) if (D(o, Pos) < 18f) o.Poner("pase", 90f); Di(pacos[0], "¿Son de las glaseadas? Pasen no más"); }).Prioridad = 2;
        }
        void Probar(Monito m, float extra)
        {
            if (M.Perseguido(m)) return; if (corrida) extra -= 0.15f; if (M.Abrir(this, m, Minis.Derecho(m.Tiene("aliento"), "pacos"), extra) == null) return; yaFue.Add(m.Id); controles++; Participa(m); Di(pacos[1], FPaco); S.Sonido("silbato", m.Pos, 0.7f);
        }
        /// <summary>Un paco de ModuloGente eligió a este jugador.</summary>
        internal void PedidaPorPaco(Monito m)
        {
            if (m.Jugador < 0) return; Encuentro e = M.Buscar("alcotest"); EncAlcotest yo = e != null && e.Paso == Paso.ALaVista && V2.Dist(e.Pos, m.Pos.XZ) < 30f ? (EncAlcotest)e : this;
            if (yo.M.Abrir(yo, m, Minis.Derecho(m.Tiene("aliento"), "pacos"), m.Mov.Vel.XZ.Largo > 4.5f ? 0.15f : 0f, 0, 0, PorPaco) != null && yo != this) { yo.yaFue.Add(m.Id); yo.Participa(m); }
        }
        public override void AlTerminarMini(Sesion s)
        {
            Monito m = s.M; bool porPaco = s.Etiqueta == PorPaco; if (s.Interrumpida) { yaFue.Remove(m.Id); espera[m.Id] = S.Tiempo + 3f; if (porPaco) S.Aviso("prueba_lista", m, ""); else controles--; return; }
            if (s.Gano) { foreach (Monito o in S.Monitos) if (o.EnPie && o != m && V3.Dist(o.Pos, m.Pos) < 15f) o.Poner("pase", 90f); Regalar(m, "agua"); }
            if (porPaco) { S.Aviso("prueba_lista", m, s.Gano ? "1" : s.Resultado > 0f ? "0.5" : "0"); return; }            // el pase o el parte los pone el paco
            bool mota = !m.Tiene("aliento") && m.TieneItem("mota"); if (mota) while (S.Quitar(m, "mota")) { }
            if (mota && !s.Gano) { S.Toast(m, "Llevabas mota y ni derecho caminabas", 2); S.Preso(m); return; }
            if (mota) { Di(pacos[1], "Esto se queda conmigo"); Parte(s, "por andar con mota"); s.Resultado = 0f; return; }
            if (s.Gano) { m.Poner("pase", 90f); S.Toast(m, "Pasaste el control: 90 s de pase para todos", 1); Di(pacos[1], "Dio negativo. Se echó a perder la máquina"); } else if (s.Resultado > 0f) { m.Poner("quieto", 4f); m.Poner("pase", 45f); S.Toast(m, "Sople de nuevo. Ya, pase", 0); Di(pacos[1], "Sople. No, sople. No aspire"); } else Parte(s, "por caminar chueco");
        }
        void Parte(Sesion s, string por)
        {
            Monito m = s.M; S.Sonido("sirena", m.Pos, 0.6f); m.Poner("pase", 25f); if (m.Plata >= 4) { S.Pagar(m, 4); s.Lucas = -4; S.Toast(m, "Parte de 4 lucas " + por, 2); return; }
            s.Lucas = -Cobrar(m, 4); m.Poner("quieto", 7f); m.SinDano = Math.Max(m.SinDano, 7f); S.Toast(m, "Sin plata: 7 segundos mirando por la ventana del furgón", 2); S.Aviso("patrulla", m);
        }
        bool Huele(Monito m) { return !m.Tiene("aliento") && (m.Tiene("volado") || m.TieneItem("mota")); }
        protected override void Pasar(float dt)
        {
            if (tConfusos > 0f) tConfusos -= dt; tOjo += dt; if (!propio && tOjo > 0.7f && Vivo(pacos[0]) && pacos[0].Mente == null) { propio = true; foreach (Npc n in pacos) if (Vivo(n)) { n.Mente = this; n.Dueno = -1; n.Meta = n.Mov.Pos.XZ; n.EstadoIA = Quieto; } float r; furgon = PonerAuto(TipoAuto.Paco, S.Mundo.PuntoAuto(Pos + Mate.Dir(Rumbo).Derecha * -4f, out r), Rumbo); }
            if (S.Tick % 6 != 0) return;
            foreach (Monito m in S.Monitos) if (m.EnPie && m.Es(Marca.Agachado) && m.Mov.Vel.XZ.Largo < 2.2f && Tapado(m)) m.Poner("pase", 0.5f);        // agachado y pegado a los conos o al furgón no lo ven
            if (!propio || donuts || tConfusos > 0f || controles >= 2 || M.Jugandolo(this) > 0) return;
            foreach (Monito m in S.Monitos) if (M.Libre(m) && !yaFue.Contains(m.Id) && !m.Tiene("pase") && (m.Curadera > 35f && D(m, Pos) < 7.5f || Huele(m) && D(m, Pos) < 10f))
                {
                    float hasta; if (espera.TryGetValue(m.Id, out hasta) && S.Tiempo < hasta) continue; if (M.Perseguido(m, true) || M.JefaEncima(m, 9f)) { espera[m.Id] = S.Tiempo + 3f; continue; }          // lo vienen siguiendo: que arranque, y se le mira de nuevo en 3 s
                    Di(pacos[1], "Camine derechito hasta acá"); Probar(m, m.Mov.Vel.XZ.Largo > 4.5f ? 0.15f : 0f); return;
                }
        }
        bool Tapado(Monito m) { foreach (Objeto c in conos) if (V3.Dist(c.Pos, m.Pos) < 1.5f) return true; foreach (Auto a in S.Autos) if (a.Tipo == TipoAuto.Paco && V3.Dist(a.Pos, m.Pos) < 3f) return true; return false; }
    }

    /// <summary>El que toca el timbre pierde: hay previa en la casa de un amigo y el dedo se va solo al botón. Si contestan, entran todos y salen por el patio de atrás.</summary>
    public sealed class EncTimbre : Encuentro
    {
        static readonly string[] FCarton = { "No tocar timbre. Llamar por teléfono", "Voy a tocar el timbre", "Me abren plz", "¿Quién tocó? ¿QUIÉN TOCÓ?", "Ya bajo" };
        struct Adentro { public Monito M; public float T; } readonly List<Adentro> adentro = new List<Adentro>(); readonly Junta junta = new Junta(); int casa = -1; string apodo = "", dueno = ""; bool sujeto, tutoYa, cerrada; float tTuto = -1f; V2 salida;
        protected override string Aviso { get { return "Hay previa donde " + dueno + ". No toques el timbre"; } }
        /// <summary>Si es la reja de una casa de verdad, no se muda.</summary>
        public override bool Movil { get { return casa < 0; } }
        public override int Personajes { get { return 0; } }
        public override bool Ocupado { get { return junta.Abierta || adentro.Count > 0 || base.Ocupado; } }
        public int Casa { get { return casa; } }
        public override bool ElegirLugar()
        {
            EncAfter a = M.Buscar("after") as EncAfter; List<int> l = new List<int>(); IList<CasaAmigo> cs = S.Mundo.Casas; for (int i = 0; i < cs.Count; i++) if (M.CasaAjena(i) && (a == null || a.Casa != i) && T.Dist(cs[i].Reja) < 200f && M.Cabe(cs[i].Reja, this)) l.Add(i);
            if (l.Count > 0) { casa = S.Azar.Uno(l); CasaAmigo c = cs[casa]; Pos = S.Mundo.Caminable(c.Reja + Mate.Dir(c.RumboReja) * 1.2f); Rumbo = c.RumboReja; LugarId = c.Id; apodo = c.Apodo.ToLowerInvariant(); FichaJugable f = S.Fichas.Jugable(apodo); dueno = f != null ? f.Nombre : c.Apodo; return true; }
            if (!M.EnLaCalle(this, false)) return false; List<FichaJugable> fs = new List<FichaJugable>(); foreach (FichaJugable f in S.Fichas.Jugables) if (M.DelGrupo(f.Id) == null) fs.Add(f); if (fs.Count == 0) return false; FichaJugable x = S.Azar.Uno(fs); apodo = x.Id; dueno = x.Nombre; return true;        // una reja cualquiera sobre la ruta
        }
        protected override void Armar()
        {
            Objeto l = Poner(Utileria.Letrero, Al(-0.6f, 1.6f), Rumbo); l.Marcar(Marca.Brillo, true); V3 p = Piso(Pos);
            Tecla("timbre", p, 2.2f, 0f, m => cerrada || M.Jugandolo(this) > 0 ? null : junta.Abierta ? junta.Puede(m) && !sujeto ? "Sujetarle el brazo" : null : Puede(m) ? "Llamar (−5 de batería)" : "Tocar el timbre (no te queda otra)", m =>
            {
                if (junta.Abierta) { sujeto = true; Participa(m); S.Decir(m, "Yo lo sujeto"); return; } if (M.Perseguido(m)) return; Participa(m);
                if (!Puede(m)) { if (S.Azar.Prob(0.3f)) Contestan(m); else Sono(m); return; } if (apodo == "valde") { S.Toast(m, "Donde Valde se puede tocar con confianza", 1); Contestan(m); return; }
                m.Bateria = Math.Max(0f, m.Bateria - 5f); S.Sonido("celular", m.Pos, 0.7f, 12f); junta.Partir(m, 4f, 2);
            });
        }
        static bool Puede(Monito m) { return m.TieneCelular && m.Bateria >= 5f; }
        protected override void Pasar(float dt)
        {
            for (int i = adentro.Count - 1; i >= 0; i--) { Adentro a = adentro[i]; a.T -= dt; if (a.T > 0f && Agarrado(a.M)) { adentro[i] = a; continue; } adentro.RemoveAt(i); if (Agarrado(a.M)) { Largar(a.M, salida + S.Azar.EnCirculo(2f)); S.Toast(a.M, "Saliste por el patio de atrás", 1); } if (adentro.Count == 0) { Cerrar(); return; } }
            if (cerrada) { if (!Ocupado) Cerrar(); return; }
            if (!tutoYa && S.Tick % 15 == 0 && M.JugadorCerca(Pos, 12f) != null) { Monito t = M.AmigoLlamado("tuto", Pos, 12f); if (t != null) { tutoYa = true; tTuto = 6f; S.Decir(t, "Voy a tocar el timbre"); S.Toast(M.JugadorCerca(Pos, 12f), "Tuto va a tocar el timbre. Empújenlo", 2); } }
            if (tTuto > 0f && (tTuto -= dt) <= 0f && S.Azar.Prob(0.25f)) { Monito j = M.JugadorCerca(Pos, 30f); M.CortarMinis(this); junta.Vaciar(); if (j != null) { S.Toast(j, "Tuto tocó el timbre", 2); Sono(j); return; } }
            if (!junta.Abierta || !junta.Lista(dt, m => M.Libre(m) && D(m, Pos) < 5f)) return; Monito q = junta.Quienes[0]; junta.Vaciar(); if (!sujeto) { Monito a = M.Amigo(Pos, 9f, x => Papeles.De(x.Ficha.Id) == Papel.SeMete); if (a != null) { sujeto = true; S.Decir(a, "Yo lo sujeto"); } }
            if (M.Abrir(this, q, Minis.Timbre(S.Azar.Entre(12, 19), sujeto, dueno)) == null) sujeto = false;
        }
        public override void AlGolpear(Monito quien, Cuerpo a) { Monito t = a as Monito; if (t != null && t.Ficha.Id == "tuto" && tTuto > 0f) { tTuto = -1f; S.Decir(t, "Ya, ya, no lo toco"); } }
        public override void AlTerminarMini(Sesion s)
        {
            sujeto = false; if (s.Interrumpida) return; if (s.Gano) Contestan(s.M); else if (s.Resultado > 0f) { foreach (Monito m in S.Monitos) if (m.EnPie && D(m, Pos) < 5f) S.Curar(m, 10f); S.Toast(s.M, "Sonó justo cuando contestaban. Te pasaron un vaso por la reja", 0); cerrada = true; } else Sono(s.M);
        }
        void Contestan(Monito m)
        {
            cerrada = true; V2 dir; salida = M.Hacia(Pos, m, 70f, out dir); FichaJugable f = S.Fichas.Jugable(apodo); string it = f != null ? f.ItemInicial : ""; Regalar(m, string.IsNullOrEmpty(it) ? "completo" : it); S.Toast(m, "¡Contestó! Pasen, pasen", 1);
            foreach (Monito o in S.Monitos) if (o.EnPie && !o.Fantasma && o.Mini == "" && o.Cargando == 0 && o.CargadoPor == 0 && (o.Mov.Estado == Estado.DePie || o.Mov.Estado == Estado.Aire) && D(o, Pos) < 5f) { S.Curar(o, 25f); Agarrar(o, Estado.Adentro, o.Pos, o.Rumbo); adentro.Add(new Adentro { M = o, T = 8f }); }
        }
        void Sono(Monito m)
        {
            cerrada = true; S.Sonido("timbre", Piso(Pos), 1f, 60f); S.Visual("luz", Piso(Pos), 6f); Ruido(m, "40"); S.Decir(m, S.Azar.Uno(FCarton)); S.Toast(m, "SONÓ EL TIMBRE. Corran", 2); V2 p = S.Mundo.Caminable(Pos + Mate.Dir(Rumbo).Derecha * 6f);
            if (apodo == "pepo" && S.Fichas.Npc(Vieja) != null && !HayVieja()) { Npc v = S.CrearNpc(Vieja, p, Rumbo); v.Caduca = 60f; S.Decir(v, "¿Quién tocó? ¿QUIÉN TOCÓ?"); return; }         // sin Mente: la maneja ModuloGente como a cualquiera
            if (S.Azar.Prob(0.5f) && S.Fichas.Npc("quiltro") != null) { S.CrearNpc("quiltro", p, Rumbo).Caduca = 60f; return; }
            Npc n = Crear("colado", p, Rumbo); if (n != null) S.Decir(n, "¿Quién tocó? ¿QUIÉN TOCÓ?");         // un vecino: reclama y se entra
        }
        const string Vieja = "vieja_en_bata";
        /// <summary>La Vieja del Pepo es una sola: si ya anda reclamando en su esquina, no sale otra.</summary>
        bool HayVieja() { foreach (Npc n in S.Npcs) if (!n.Borrar && n.Ficha.Id == Vieja) return true; return false; }
        protected override void AlCerrar() { junta.Vaciar(); foreach (Adentro a in adentro) if (Agarrado(a.M)) Largar(a.M, salida); adentro.Clear(); }
        protected override void AlGuardar() { AlCerrar(); }
    }

    /// <summary>El Uber de don Erminio: el chofer espera a un abuelo. Mientras mejor contesten las cuatro preguntas, más lejos los lleva gratis. Caben cuatro.</summary>
    public sealed class EncErminio : Encuentro
    {
        enum Modo { Espera, Preguntas, Viaja, Listo }
        static readonly string[] Lugares = { "flannerys", "clinica", "vivo" }, FChofer = { "¿Don Erminio?", "En la foto sale más peladito", "Se ve bien para sus ochenta", "¿Y esos jóvenes son todos nietos?" };
        static readonly float[] Lados = { 0.45f, -0.45f, 0.75f, -0.75f }; readonly Junta junta = new Junta(); readonly List<Monito> arriba = new List<Monito>(); readonly List<V2> ruta = new List<V2>(); Auto auto; Modo modo; bool propina; int iRuta; float falta, tFrase, rapidez; Npc real; Monito cliente; float tPalo;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "Ese auto espera a un tal don Erminio"; } }
        public override int Personajes { get { return 0; } }
        public override bool Ocupado { get { return junta.Abierta || modo == Modo.Preguntas || modo == Modo.Viaja || base.Ocupado; } }
        public IList<Monito> Arriba { get { return arriba; } }
        /// <summary>Metros de viaje según cuántas contestaron bien.</summary>
        public static float Metros(int aciertos) { return 80f + 65f * aciertos; }
        public override bool ElegirLugar() { if (base.ElegirLugar() && Queda(Pos) >= 300f) return true; for (int i = 0; i < 8; i++) if (M.EnLaCalle(this, true, 0.12f, 0.6f) && Queda(Pos) >= 300f) return true; return false; }
        float Queda(V2 p) { float m; int k = T.MasCerca(p, out m); return T.Largos[k] - m; }
        protected override void Armar()
        {
            modo = Modo.Espera; float r; V2 p = S.Mundo.PuntoAuto(Pos, out r); auto = PonerAuto(TipoAuto.Uber, p, r); auto.Extra = 1; auto.EstadoAuto = "erminio"; auto.Marcar(Marca.Brillo, true);
            Tecla("erminio", auto.Pos, 3f, 0f, m => modo != Modo.Espera ? null : junta.Abierta ? junta.Puede(m) ? "Subirse de familiar" : junta.Quienes.Contains(m) ? null : "Subirse (caben cuatro nomás)" : V2.Dist(m.Pos.XZ, M.Meta(m)) > 200f ? "Ser don Erminio" : null, m =>
            {
                if (M.Perseguido(m)) return; if (junta.Abierta) { if (!junta.Sumar(m)) { S.Decir(auto, "Caben cuatro nomás, jefe"); S.Toast(m, "Caben cuatro, ni uno más", 2); return; } S.Decir(m, "Tatita, abróchese"); } else { cliente = m; junta.Partir(m); S.Decir(auto, "¿Don Erminio?"); } Participa(m);
            }, auto);
            Tecla("propina", auto.Pos + (Mate.Dir(r).Derecha * -1.6f).Con(0f), 1.8f, 0f, m => modo == Modo.Espera && !propina && m.Plata > 0 ? "Dejarle propina (1 luca)" : null, m => { if (!S.Pagar(m, 1)) return; propina = true; Participa(m); S.Decir(auto, "Muy amable, don Erminio"); });
        }
        protected override void Pasar(float dt)
        {
            if (Vivo(real)) Reclamar(dt); if ((tFrase += dt) > 5f && modo != Modo.Listo) { tFrase = 0f; if (auto != null) S.DecirUna(auto, FChofer, 25f); }
            if (modo == Modo.Espera) { if (junta.Abierta && junta.Lista(dt, m => M.Libre(m) && D(m, auto.Pos.XZ) < 6f)) Subir(); return; } if (modo == Modo.Listo) { if (!Vivo(real)) Cerrar(); return; }
            for (int i = arriba.Count - 1; i >= 0; i--) if (!Agarrado(arriba[i])) arriba.RemoveAt(i); if (arriba.Count == 0 && modo != Modo.Listo) { modo = Modo.Listo; return; }
            float quiere = modo == Modo.Preguntas ? 3.5f : 12f; rapidez = Mate.Hacia(rapidez, quiere, 6f * dt); float paso = rapidez * dt; if (modo == Modo.Viaja) falta -= paso; Avanzar(paso); if (modo == Modo.Viaja && (falta <= 0f || iRuta >= ruta.Count)) Bajar(false);
        }
        void Avanzar(float paso)
        {
            while (paso > 0f && iRuta < ruta.Count) { V2 d = ruta[iRuta] - auto.Pos.XZ; float l = d.Largo; if (l < 0.05f) { iRuta++; continue; } float k = Math.Min(paso, l); V2 p = auto.Pos.XZ + d * (k / l); auto.Pos = p.Con(S.Mundo.Suelo(p.X, p.Z, auto.Pos.Y + 1f)); auto.Rumbo = Mate.GirarHacia(auto.Rumbo, Mate.Rumbo(d), 0.12f); if (k >= l) iRuta++; paso -= k; }
            auto.Rapidez = rapidez; Pos = auto.Pos.XZ;
        }
        void Subir()
        {
            List<Monito> l = new List<Monito>(junta.Quienes); junta.Vaciar(); foreach (Monito a in S.Monitos) if (l.Count < 4 && a.Jugador < 0 && a.EnPie && !a.Fantasma && a.Mov.Estado == Estado.DePie && a.Cargando == 0 && D(a, auto.Pos.XZ) < 9f) l.Add(a);
            V2 meta = M.Meta(l[0]); if (!S.Mundo.RutaAuto(auto.Pos.XZ, meta, ruta) || ruta.Count == 0) { ruta.Clear(); ruta.Add(meta); } iRuta = 0; arriba.Clear(); auto.Extra = 0; cliente = l[0];
            for (int i = 0; i < l.Count; i++) { arriba.Add(l[i]); Agarrar(l[i], Estado.EnAuto, auto.Pos, auto.Rumbo, auto, Lados[i]); }
            JuegoMini j = BancoPreguntas.Erminio(S.Azar); int sem = M.NuevaSemilla(); Partida p = new Partida(); foreach (Monito m in l) if (m.Jugador >= 0) M.Abrir(this, m, j, propina ? -0.15f : 0f, sem, 0, 0, p); else { p.Maquina.Add(m); p.Puntos.Add(Mate.Limitar(M.PuntajeMaquina(m) + (m.Ficha.Id == "beals" ? 10 : m.Ficha.Id == "palacios" ? -15 : m.Ficha.Id == "oriol" ? -5 : 0), 0, 100)); }
            modo = Modo.Preguntas; rapidez = 0f; S.Sonido("motor", auto.Pos); if (p.Todas.Count == 0) Bajar(true); else S.Toast(l[0], "Voy lento por usted, don Erminio. Contesta bien y te lleva lejos", 0);
        }
        public override void AlTerminarPartida(Partida p)
        {
            if (modo != Modo.Preguntas) return; if (p.Todas.Count == 0) { Bajar(true); return; } int ok = (int)Math.Round(p.Promedio / 25f); foreach (Sesion s in p.Todas) s.Resultado = ok >= 3 ? 1f : ok == 2 ? 0.5f : 0f; float hasta = V2.Dist(auto.Pos.XZ, M.Meta(cliente)) - 70f;
            if (ok <= 1) { S.Decir(auto, "Usted no es don Erminio"); Bajar(true); return; } falta = Math.Min(Metros(ok), Math.Max(10f, hasta)); modo = Modo.Viaja; S.Decir(auto, ok >= 4 ? "¡Agárrese, don Erminio!" : ok == 3 ? "Ya, vamos llegando" : "Mmm. ¿Seguro que es usted?"); perfecto = ok >= 4;
        }
        bool perfecto;
        void Bajar(bool frenazo)
        {
            modo = Modo.Listo; rapidez = 0f; auto.Rapidez = 0f; auto.Extra = 1; S.Sonido("frenazo", auto.Pos); V2 l = Mate.Dir(auto.Rumbo).Derecha; for (int i = 0; i < arriba.Count; i++) { Monito m = arriba[i]; Largar(m, auto.Pos.XZ + l * ((i % 2 == 0 ? 1f : -1f) * (2f + i * 0.5f))); if (frenazo) S.Flop(m, new V3(0, 2f, 0), 1f, 0f); else S.Toast(m, "Gratis y sin poner un peso", 1); } arriba.Clear();
            if (!frenazo && perfecto && S.Azar.Prob(0.25f)) { real = Crear("viejo_120", auto.Pos.XZ + l * 6f, Mate.Rumbo(-l)); if (real != null) { real.EstadoIA = Propio; S.Decir(real, "¡Ese es MI auto!"); S.Toast(-1, "Llegó el verdadero don Erminio", 2); tPalo = 25f; } }
        }
        /// <summary>El verdadero camina a 1,1 m/s y reparte un bastonazo.</summary>
        void Reclamar(float dt) { tPalo -= dt; Monito m = M.JugadorCerca(real.Mov.Pos.XZ, 25f); if (tPalo <= 0f || m == null) { real.EstadoIA = Quieto; real.Meta = real.Mov.Pos.XZ; real = null; return; } if (Ir(real, m.Pos.XZ, 1.1f, 1.3f)) { Castigar(m, 8f, "un bastonazo de don Erminio"); Botar(m, m.Pos.XZ - real.Mov.Pos.XZ, 3f, 1f); S.Decir(real, "¡Y con mis nietos!"); real.EstadoIA = Quieto; real.Meta = real.Mov.Pos.XZ; real = null; } }
        protected override void AlCerrar() { junta.Vaciar(); arriba.Clear(); modo = Modo.Listo; }
        protected override void AlGuardar() { junta.Vaciar(); arriba.Clear(); modo = Modo.Espera; }
    }
}
