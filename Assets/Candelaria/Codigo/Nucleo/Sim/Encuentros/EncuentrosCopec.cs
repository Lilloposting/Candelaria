using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Cornetes en la Copec: siempre están. Lo buscas tú o te busca él; la gente hace la ronda, se apuesta y se pelea. También sirve para arreglar cuentas entre amigos.</summary>
    public sealed class EncCornetes : Encuentro
    {
        public static readonly string[] Copecs = { "copec_dehesa", "copec_trapenses", "copec_pronto" };
        static readonly string[] FBusca = { "¿Qué mirai? No, en serio, ¿qué mirai?", "Te vi en la fila. Te vi colarte", "Aquí los turnos los doy yo", "Sin tocar la polera, que es prestada" }, FPierde = { "Ya, si era una talla", "Mi primo es más grande" }, FAmigos = { "¡En la pera! ¡En la pera!", "¿Alguien vio mi completo?", "Falta 1 pal cornete" };
        static readonly string[,] Retos = { { "Buscarle el odio (por el honor)", "Buscarle el odio (1 luca)", "Buscarle el odio (2 lucas)" }, { "Pedir otra: viene el primo", "Pedir otra: viene el primo (1 luca)", "Pedir otra: viene el primo (2 lucas)" }, { "Pedir la última: viene el tío", "Pedir la última: viene el tío (1 luca)", "Pedir la última: viene el tío (2 lucas)" } };
        static readonly int[] Premio = { 2, 4, 6 };
        /// <summary>Segundos que tienen que pasar para que la misma pareja se pueda pelear de nuevo.</summary>
        public const float Descanso = 90f; readonly Dictionary<long, float> pelearon = new Dictionary<long, float>();
        static long Pareja(Monito a, Monito b) { return (long)Math.Min(a.Id, b.Id) << 32 | (uint)Math.Max(a.Id, b.Id); }
        bool Descansan(Monito a, Monito b) { float t; return pelearon.TryGetValue(Pareja(a, b), out t) && S.Tiempo < t; }
        enum Fase { Libre, Ronda, Pelea }
        Fase fase; Npc choro; int peleas, pozo; Monito peleador, retado, reta, contra; float tFase, tReto, tAcepta, tGrito, tPacos = -1f, tLlegan = -1f;
        readonly Dictionary<int, int> apuestas = new Dictionary<int, int>(); readonly HashSet<int> buscados = new HashSet<int>(); readonly Dictionary<int, string> nombres = new Dictionary<int, string>(), acepta = new Dictionary<int, string>();
        protected override string[] Donde { get { return Copecs; } }
        protected override string Aviso { get { return "En la Copec hay uno buscando cornete"; } }
        public override bool Movil { get { return false; } }
        public override bool Ocupado { get { return fase != Fase.Libre || base.Ocupado; } }
        public int Peleas { get { return peleas; } }
        public override bool ElegirLugar()
        {
            if (M.Ubicar(this, Copecs, 150f)) return true; float r = M.Respeto; M.Respeto = 25f; bool si = M.Ubicar(this, Copecs, 1e6f); M.Respeto = r; if (si) return true;          // siempre tiene que haber: si la única cerca está pegada a la casa, va igual
            List<string> l = new List<string>(); foreach (Lugar x in S.Mundo.Lugares) if (x.Tipo == "bencinera") l.Add(x.Id);
            return M.Ubicar(this, l.ToArray(), 1e6f) || M.EnLaCalle(this, false);
        }
        protected override void Armar()
        {
            choro = Crear("choro_copec", Pos, Rumbo); Curados(3, Al(0f, 0f), 3.5f, Rumbo + 1.9f, 2.5f); Objeto caja = Poner(Utileria.Congelador, Al(-1f, 3.2f), Rumbo);
            if (choro != null) Tecla("cornetes", choro.Pos, 2.3f, 0f, TextoReto, m => { if (m == retado || !M.Perseguido(m)) Retar(m); }, choro);
            Tecla("apuesta_ronda", caja.Pos, 1.8f, 0f, m => fase == Fase.Ronda && pozo < 6 && m != peleador ? m.Plata > 0 ? "Apostar 1 luca" : "Apostar (no te queda nada)" : null, Apostar);
            foreach (Monito a in S.Monitos) if (!a.Fantasma) ConAmigo(a);
        }
        string TextoReto(Monito m) { if (fase != Fase.Libre || peleas >= 3 || tLlegan >= 0f) return null; return m == retado ? "Dale" : Retos[peleas, Math.Min(2, m.Plata)]; }

        // ---------- la ronda ----------
        void Retar(Monito m)
        {
            Participa(m); retado = null; peleador = m; fase = Fase.Ronda; tFase = 5f; Anotar(m, Cobrar(m, 2)); Di(choro, FBusca, true); if (tPacos < 0f) tPacos = 60f; S.Toast(m, "5 segundos para apostar en el cooler", 0);
            foreach (Monito a in S.Monitos) if (a.Jugador < 0 && a.EnPie && V3.Dist(a.Pos, m.Pos) < 12f && a.Plata > 0 && (M.Solo || Papeles.De(a.Ficha.Id) == Papel.Apuesta)) { S.Pagar(a, 1); Anotar(a, 1); }
            if (peleas == 2 && tLlegan < 0f) Sirena();
        }
        void Anotar(Monito m, int lucas) { if (lucas <= 0) return; int ya; apuestas.TryGetValue(m.Id, out ya); apuestas[m.Id] = ya + lucas; pozo += lucas; }
        void Apostar(Monito m) { if (pozo >= 6 || !S.Pagar(m, 1)) return; Anotar(m, 1); Participa(m); }
        /// <summary>Devuelve a cada uno lo que puso, por tantas veces.</summary>
        void Devolver(int veces) { foreach (KeyValuePair<int, int> a in apuestas) { Monito m = S.Buscar(a.Key) as Monito; if (m != null && veces > 0) S.DarPlata(m, a.Value * veces); } apuestas.Clear(); pozo = 0; }

        protected override void Pasar(float dt)
        {
            if ((tGrito += dt) > 6f) { tGrito = 0f; if (fase == Fase.Libre && choro != null) S.Decir(choro, "¡¿QUIÉN?!", 45f); }
            switch (fase)
            {
                case Fase.Ronda:
                    if (!M.Libre(peleador) || D(peleador, Pos) > 8f) { Devolver(1); fase = Fase.Libre; break; } peleador.Poner("quieto", 0.2f); if ((tFase -= dt) > 0f) break;
                    fase = Fase.Pelea; tFase = 0f; float extra = 0.15f * peleas + (M.AmigoLlamado("tala", Pos, 14f) != null ? -0.1f : 0f); int fuerza = Fuerza(peleador);
                    if (M.Abrir(this, peleador, Minis.Cornetes(choro != null ? choro.Ficha.Id : "choro_copec", 6 + peleas, fuerza), extra) == null) { Devolver(1); fase = Fase.Libre; } break;
                case Fase.Pelea: if ((tFase += dt) > 1.3f) { tFase = 0f; Cuerpo c = S.Azar.Prob(0.5f) || choro == null ? (Cuerpo)peleador : choro; S.Sonido("golpe", c.Pos); S.Visual("estrellas", c.Pos + new V3(0, 1.7f, 0), 1f, c.Id); } break;
            }
            if (retado != null && (tReto -= dt) <= 0f) { if (M.Libre(retado)) { Botar(retado, retado.Pos.XZ - Pos, 4f, 0.9f); Di(choro, "Eso pensé"); } retado = null; }
            if (reta != null && ((tAcepta -= dt) <= 0f || !M.Libre(reta) || !contra.EnPie)) reta = contra = null;
            if (tPacos > 0f && (tPacos -= dt) <= 0f && tLlegan < 0f) Sirena(); if (tLlegan >= 0f && fase == Fase.Libre && (tLlegan -= dt) < 0f) Redada();
        }
        static int Fuerza(Monito m) { return m.Curadera >= 60f || m.Ficha.Id == "lillo" && m.Es(Marca.Furiosa) ? 2 : 1; }
        void Sirena() { tLlegan = 6f; S.Sonido("sirena", Pos.Con(0f), 1f, 60f); foreach (Monito m in S.Monitos) if (D(m, Pos) < 40f) S.Toast(m, "¡Los pacos! Arranquen de la Copec", 2); }
        void Redada()
        {
            tLlegan = -1f; int queda = 6; bool donuts = false; foreach (Monito m in S.Monitos) if (!donuts && m.Jugador >= 0 && m.EnPie && D(m, Pos) < 20f && S.Quitar(m, "donuts")) { donuts = true; S.Toast(m, "Les convidaste las donuts. Aquí no pasó nada", 1); }
            foreach (Monito m in S.Monitos) if (!donuts && m.Jugador >= 0 && m.EnPie && queda > 0 && D(m, Pos) < 20f) { int n = Cobrar(m, Math.Min(2, queda)); queda -= n; S.Toast(m, n > 0 ? "Parte por pelear: −" + n + (n == 1 ? " luca" : " lucas") : "Te retaron los pacos. Al menos no tenías plata", 2); }
            Cerrar();
        }

        public override void AlTerminarMini(Sesion s)
        {
            Monito m = s.M; fase = Fase.Libre; peleador = null; if (s.Interrumpida) { Devolver(1); return; }
            int mia; apuestas.TryGetValue(m.Id, out mia); int nivel = Math.Min(2, peleas); peleas++; S.Despabilar(m, 20f); V2 fuera = m.Pos.XZ - Pos;
            if (s.Gano)
            {
                s.Lucas = Premiar(m, Premio[nivel]) + mia; Devolver(2); if (choro != null) { S.Flop(choro, (fuera * -1f).Normal.Con(2f), 2f); Di(choro, FPierde, true); } m.Poner("respeto_copec", 9999f); S.Visual("confeti", m.Pos);
                Monito b = M.AmigoLlamado("beals", m.Pos.XZ, 4f); if (b != null && S.Azar.Prob(0.5f)) { S.Decir(b, "¿Alguien vio mi completo?"); S.Toast(m, "Beals se comió el completo del premio", 2); } else Regalar(m, "completo");
                S.Toast(m, "¡Ganaste los cornetes!", 1);
            }
            else if (s.Resultado > 0f) { Devolver(1); Botar(m, fuera, 2f, 1.5f); if (choro != null) S.Flop(choro, new V3(0, 2f, 0), 1.5f); S.Toast(m, "Doble KO. Nadie paga", 0); }
            else
            {
                s.Lucas = -mia; Castigar(m, 15f, "le llegó un cornete en la Copec"); Botar(m, fuera, 4f, 3f); Monito p = M.AmigoLlamado("prato", m.Pos.XZ, 15f); int vuelve = (mia + 1) / 2;
                if (p != null && choro != null) { S.Decir(p, "¡Con mi amigo no!"); S.Flop(choro, new V3(0, 2.5f, 0), 2f); if (vuelve > 0) { S.DarPlata(m, vuelve); s.Lucas += vuelve; } }
                Monito a = M.AmigoLlamado("abdo", m.Pos.XZ, 15f); if (a != null) S.DecirUna(a, a.Ficha.FrasesBotado); Devolver(0);
            }
            Monito g = M.Amigo(m.Pos.XZ, 12f); if (g != null) S.DecirUna(g, FAmigos); if (peleas >= 3 && tLlegan < 0f) Sirena();
        }
        public override void AlAviso(string clave, Monito m, string txt)
        {
            if (clave != "compro" || m.Jugador < 0 || fase != Fase.Libre || retado != null || peleas >= 3 || tLlegan >= 0f || choro == null || m.Tiene("respeto_copec") || D(m, Pos) > 14f || !buscados.Add(m.Id) || !S.Azar.Prob(0.35f)) return;
            retado = m; tReto = 5f; Di(choro, "Oye. ¿Te colaste?"); S.Toast(m, "El choro te anda buscando: E para decirle \"dale\"", 2);
        }
        protected override void AlCerrar() { Devolver(1); fase = Fase.Libre; reta = contra = retado = null; }
        protected override void AlGuardar() { AlCerrar(); }

        // ---------- mano a mano con un amigo ----------
        void ConAmigo(Monito a)
        {
            nombres[a.Id] = "Cornetes con " + a.Ficha.Nombre; acepta[a.Id] = "Aceptar los cornetes de " + a.Ficha.Nombre;
            Tecla("mano_a_mano", a.Pos, 1.7f, 0f, m => m == a || fase != Fase.Libre || tLlegan >= 0f || !ModuloEncuentros.Disponible(a) || D(a, Pos) > 12f || Descansan(a, m) ? null : reta == a && contra == m ? acepta[a.Id] : reta == null ? nombres[a.Id] : null, m => Desafiar(m, a), a).Prioridad = 0;
        }
        void Desafiar(Monito m, Monito a)
        {
            if (reta == a && contra == m) { reta = contra = null; Duelo(a, m); return; } if (M.Perseguido(m)) return;
            if (a.Jugador >= 0) { reta = m; contra = a; tAcepta = 6f; S.Toast(a, m.Ficha.Nombre + " te busca pelea: E para aceptar", 0); return; }
            if (a.Ficha.Id == "tfer") { S.Decir(a, "Cornetes no. Cachipún"); bool gana = S.Azar.Prob(0.5f); Participa(m); Zanjar(gana ? m : a, gana ? a : m); return; } Duelo(m, a);
        }
        void Duelo(Monito a, Monito b)
        {
            Partida p = new Partida(); int semilla = M.NuevaSemilla(); Participa(a); Participa(b);
            Lado(p, a, b, semilla); Lado(p, b, a, semilla);
        }
        void Lado(Partida p, Monito m, Monito rival, int semilla)
        { if (m.Jugador >= 0 && M.Abrir(this, m, Minis.Cornetes(rival.Ficha.Id, 6, Fuerza(m)), 0f, semilla, 0, 0, p) != null) return; p.Maquina.Add(m); p.Puntos.Add(M.PuntajeMaquina(m) + (m.Ficha.Id == "pablo" ? 8 : 0)); }
        public override void AlTerminarPartida(Partida p)
        {
            if (p.Todas.Count == 0 || p.Todas.Count + p.Maquina.Count < 2) { foreach (Sesion s in p.Todas) s.Resultado = -1f; return; }
            Sesion x = p.Todas[0]; Monito otro = p.Todas.Count > 1 ? p.Todas[1].M : p.Maquina[0]; int suyo = p.Todas.Count > 1 ? p.Todas[1].Puntaje : p.Puntos[0], dif = x.Puntaje - suyo; if (Math.Abs(dif) < 6) dif = 0;
            x.Resultado = dif > 0 ? 1f : dif == 0 ? 0.5f : 0f; if (p.Todas.Count > 1) p.Todas[1].Resultado = 1f - x.Resultado;
            if (dif == 0) { pelearon[Pareja(x.M, otro)] = S.Tiempo + Descanso; V2 d = x.M.Pos.XZ - otro.Pos.XZ; Botar(x.M, d, 2f, 1.5f); Botar(otro, d * -1f, 2f, 1.5f); S.Toast(x.M, "Doble KO", 0); S.Toast(otro, "Doble KO", 0); } else if (dif > 0) Zanjar(x.M, otro); else Zanjar(otro, x.M);
        }
        void Zanjar(Monito gana, Monito pierde)
        {
            pelearon[Pareja(gana, pierde)] = S.Tiempo + Descanso; if (!gana.Tiene("campeon")) CargarPoder(gana); gana.Poner("campeon", 90f); S.Despabilar(pierde, 20f); Castigar(pierde, 8f, "perdió los cornetes con " + gana.Ficha.Nombre); Botar(pierde, pierde.Pos.XZ - gana.Pos.XZ, 4f, 2f); S.Sonido("golpe", pierde.Pos);
            S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = gana.Ficha.Nombre + " es Campeón de la Copec", N = 1, Pos = gana.Pos, Para = -1, Radio = 40f });
        }
    }

    /// <summary>Las empanadas de Bils: cuidarle la bandeja a la señora un ratito. Si alguien maneja a Beals puede robarlas de verdad.</summary>
    public sealed class EncEmpanadas : Encuentro
    {
        static readonly string[] Lugares = { "copec_dehesa", "copec_trapenses", "copec_pronto", "la_petro" }, FSra = { "Un ratito no más, mijo", "¡Esa era MI mano!", "¿Y las que faltan?", "Usted tiene cara de hambre" }, FAmigos = { "Mira cómo las observa", "No fui yo, fue el quiltro", "¿Son de queso?" };
        readonly Junta junta = new Junta(); Npc sra; Objeto bandeja; int robadas; float tRobo; bool jugando;
        public override bool Movil { get { return false; } }
        public override int Personajes { get { return 1; } }
        protected override string Aviso { get { return "La señora necesita que le cuiden las empanadas"; } }
        public override bool Ocupado { get { return junta.Abierta || base.Ocupado; } }
        public override bool ElegirLugar()
        {
            List<string> l = new List<string>(Lugares); string usada = null; foreach (Encuentro e in M.Noche) if (e is EncCornetes && l.Remove(e.LugarId)) usada = e.LugarId; if (M.Ubicar(this, l.ToArray(), 150f)) return true;
            Lugar x = S.Mundo.BuscarLugar(usada ?? ""); if (x == null) return false; V2 d = Mate.Dir(x.RumboEntrada); Pos = S.Mundo.Caminable(x.Entrada + d * 14f + d.Derecha * 10f); Rumbo = x.RumboEntrada + Mate.PI; LugarId = x.Id; return !S.Mundo.EnRio(Pos.X, Pos.Z);        // en la vereda del frente
        }
        protected override void Armar()
        {
            sra = Crear("tia_completo", Al(-0.9f, 0f), Rumbo); bandeja = Poner(Utileria.Bandeja, Al(0.6f, 0f), Rumbo); bandeja.Marcar(Marca.Brillo, true);
            Tecla("empanadas", bandeja.Pos, 2f, 0f, m => jugando ? m.Ficha.Id == "beals" && robadas < 4 && tRobo <= 0f ? "Sacar una empanada" : null : junta.Abierta ? junta.Puede(m) ? "Ayudar a cuidar" : null : "Cuidar la bandeja (un ratito)", m =>
            {
                if (jugando) { Robar(m); return; } if (M.Perseguido(m)) return; if (junta.Abierta) junta.Sumar(m); else { junta.Partir(m, 4f, 2); Di(sra, FSra, true); } Participa(m);
            });
        }
        void Robar(Monito m) { robadas++; tRobo = 1.5f; S.Curar(m, 8f); S.Sonido("comer", m.Pos); S.Decir(m, "No fui yo, fue el quiltro"); }
        protected override void Pasar(float dt)
        {
            if (tRobo > 0f) tRobo -= dt; if (!junta.Abierta || !junta.Lista(dt, m => M.Libre(m) && D(m, Pos) < 6f)) return;
            Partida p = new Partida(); int sem = M.NuevaSemilla(); bool beals = false; foreach (Monito m in junta.Quienes) beals |= m.Ficha.Id == "beals"; JuegoMini j = Minis.Empanadas(beals ? "quiltro" : "beals"); foreach (Monito m in junta.Quienes) M.Abrir(this, m, j, 0f, sem, 0, 0, p);
            junta.Vaciar(); jugando = p.Todas.Count > 0; robadas = 0;
        }
        public override void AlTerminarPartida(Partida p)
        {
            jugando = false; if (p.Todas.Count == 0) return; int mejor = 0; foreach (Sesion s in p.Todas) mejor = Math.Max(mejor, s.Puntaje); int quedan = Math.Max(0, mejor / 10 - robadas); Monito a = p.Todas[0].M; float r = quedan >= 6 ? 1f : quedan >= 3 ? 0.5f : 0f;
            foreach (Sesion s in p.Todas) s.Resultado = r; Monito g = M.Amigo(Pos, 12f); if (g != null) S.DecirUna(g, FAmigos);
            if (r > 0f)
            {
                int n = r >= 1f ? 3 : 2; Monito pica = M.Amigo(Pos, 5f, x => Papeles.De(x.Ficha.Id) == Papel.Picotea); if (pica != null) { n--; S.Decir(pica, "¿Te vai a comer eso?"); S.Curar(pica, 20f); }
                for (int i = 0; i < n; i++) Regalar(p.Todas[i % p.Todas.Count].M, "empanada"); if (r >= 1f) Anotar(p, Premiar(a, 3)); S.Toast(a, "Quedaron " + quedan + ". Te ganaste " + (n == 1 ? "una empanada" : n + " empanadas"), 1);
            }
            else { Anotar(p, -Cobrar(a, 3, sra)); S.Toast(a, "Quedaron " + quedan + ". Te las cobraron", 2); }
            Cerrar();
        }
        static void Anotar(Partida p, int n) { p.Todas[0].Lucas = n; }
        protected override void AlCerrar() { junta.Vaciar(); jugando = false; }
        protected override void AlGuardar() { AlCerrar(); }
    }

    /// <summary>El único que lleva hielo: una bolsa de dos kilos que se derrite hasta la previa. Corriendo gotea más y resbala; en el aire no se derrite.</summary>
    public sealed class EncHielo : Encuentro
    {
        static readonly string[] Lugares = { "la_petro", "copec_dehesa", "copec_trapenses", "copec_pronto", "shell_trapenses", "shell_pie_andino", "jumbo_portal", "lider", "liquidos", "botilleria" }, FPrevia = { "Traigan hielo pls", "¿Nadie más pudo traer?", "Ya no me cabe más hielo" };
        Objeto bolsa, letrero; Monito lleva, tira, atrapa; V2 previa, ultimo; V3 vDe, vA; float queda, tVuelo, dVuelo, tMano; bool volando, vista; int sacadas; Npc anfitrion;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "La previa pide hielo. Nadie lleva nunca"; } }
        protected override void AlAvisar(Monito m) { M.Telefono(m, "WhatsApp", "La previa", "traigan hielo pls"); }
        public override bool Ocupado { get { return bolsa != null; } }
        public float Queda { get { return bolsa != null ? queda : 0f; } }
        public V2 Previa { get { return previa; } }
        public Monito Lleva { get { return lleva; } }
        protected override void Armar()
        {
            Objeto cong = Poner(Utileria.Congelador, Pos, Rumbo); cong.Marcar(Marca.Brillo, true); float metros; int k = T.MasCerca(Pos, out metros); V2 d; float a = Math.Min(metros + S.Azar.Entre(120f, 180f), T.Largos[k] - 72f); if (a < metros + 60f) a = Math.Max(20f, metros - 130f);
            previa = S.Mundo.Caminable(T.Punto(k, a, out d) + d.Derecha * 3f); letrero = Poner(Utileria.Letrero, previa, Mate.Rumbo(-d)); letrero.Marcar(Marca.Brillo, true); anfitrion = Crear("colado", previa + d * 1.5f, Mate.Rumbo(-d)); Curados(2, previa, 2.6f, Mate.Rumbo(d), 2f);
            Tecla("hielo", cong.Pos, 2.2f, 0f, m => bolsa == null && sacadas < 2 ? m.Plata >= 2 ? "Sacar la bolsa de 2 kilos (2 lucas)" : "Sacar la bolsa de 2 kilos (paga lo que tengas)" : null, m => { if (M.Perseguido(m)) return; Participa(m); Cobrar(m, 2, anfitrion); sacadas++; queda = 100f; bolsa = Poner(Utileria.Hielo, m.Pos.XZ); Tomar(m); S.Toast(m, "Llévala a la previa: está " + (int)V2.Dist(Pos, previa) + " m más allá. Corriendo se derrite", 0); });
        }
        void Tomar(Monito m) { lleva = m; volando = false; ultimo = m.Pos.XZ; tMano = 0f; Quitar(suelo); suelo = null; }
        Interactuable suelo;
        void AlPiso(V2 p) { lleva = null; volando = false; bolsa.Pos = Piso(p); Quitar(suelo); suelo = Tecla("tomar_hielo", bolsa.Pos, 1.8f, 0f, m => bolsa != null && lleva == null && !volando ? "Tomar la bolsa de hielo" : null, Tomar, bolsa); }
        protected override void Pasar(float dt)
        {
            if (bolsa == null) return; float lluvia = (S.Run.Mods & Modificador.Lluvia) != 0 ? 0.5f : 1f; if (!vista && M.JugadorCerca(previa, 40f) != null) { vista = true; Di(anfitrion, FPrevia, true); }
            if (volando) { Volar(dt); return; }
            if (lleva == null) { queda -= 1.1f * lluvia * dt; if (queda <= 0f) Agua(null); return; }
            Monito m = lleva; if (!m.EnPie || m.Mini != "" || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) { AlPiso(m.Pos.XZ); return; }
            bolsa.Pos = m.Pos + new V3(0, 1.9f, 0); bolsa.Rumbo = m.Rumbo; m.Poner("manos", 0.2f); m.EsperaGolpe = Math.Max(m.EsperaGolpe, 0.2f); bool corre = m.Vel.XZ.Largo > 4.6f; queda -= (corre ? 2f : 1.1f) * lluvia * dt;
            if (V2.Dist(ultimo, m.Pos.XZ) > 10f) { ultimo = m.Pos.XZ; Objeto c = S.CrearObjeto(TipoObjeto.Charco, Piso(ultimo - Mate.Dir(m.Rumbo) * 0.6f), 6f, m.Id, "hielo"); c.Radio = 0.8f; }
            if (queda <= 0f) { Agua(m); return; } if (V2.Dist(m.Pos.XZ, previa) < 4f) { Entregar(m); return; }
            if (corre && S.Azar.Prob(0.03f * dt)) { queda -= 10f; S.Decir(m, "¡Se me congela la mano!"); S.Flop(m, (m.Vel.XZ * 0.5f).Con(2f), 1.2f); AlPiso(m.Pos.XZ); return; }
            if (m.Jugador < 0) { if ((tMano += dt) > 2.5f) { Monito h = M.JugadorCerca(m.Pos.XZ, 12f); if (h != null && M.Libre(h)) Tirar(m, h); else AlPiso(m.Pos.XZ); } return; }
            if (m.Apreto(Boton.Lanzar)) { m.EntAntes.Botones |= Boton.Lanzar; Tirar(m, Receptor(m)); } else if (m.Apreto(Boton.Botar)) { m.EntAntes.Botones |= Boton.Botar; AlPiso(m.Pos.XZ + Mate.Dir(m.Rumbo) * 0.8f); }
        }
        /// <summary>El amigo que esté al frente a menos de 10 m; mejor un jugador que la máquina.</summary>
        Monito Receptor(Monito m) { Monito r = null; float mv = 0f; V2 d = Mate.Dir(m.Ent.Rumbo); foreach (Monito o in S.Monitos) { if (o == m || !o.EnPie || o.Fantasma || o.Mini != "" || o.Cargando != 0) continue; V2 v = o.Pos.XZ - m.Pos.XZ; float l = v.Largo; if (l > 10f || l < 0.5f || V2.Punto(v.Normal, d) < 0.6f) continue; float n = 12f - l + (o.Jugador >= 0 ? 10f : 0f); if (n > mv) { mv = n; r = o; } } return r; }
        void Tirar(Monito m, Monito a) { tira = m; atrapa = a; lleva = null; volando = true; vDe = bolsa.Pos; vA = a != null ? a.Pos + new V3(0, 1.2f, 0) : Piso(S.Mundo.Caminable(m.Pos.XZ + Mate.Dir(m.Ent.Rumbo) * 8f)); dVuelo = Math.Max(0.35f, V3.Dist(vDe, vA) / 11f); tVuelo = 0f; m.Sacar("manos"); S.Decir(m, "¡Pásala!"); }
        void Volar(float dt)
        {
            tVuelo += dt; float t = Mate.Uno(tVuelo / dVuelo); bolsa.Pos = V3.Mezcla(vDe, vA, t) + new V3(0, 1.6f * 4f * t * (1f - t), 0); if (t < 1f) return;
            Monito a = atrapa; if (a != null && a.EnPie && a.Mini == "" && V3.Dist(a.Pos, vA) < 3.2f && (a.Jugador >= 0 || S.Azar.Prob(0.8f))) { Tomar(a); S.Sonido("golpe", a.Pos, 0.4f, 12f); Participa(a); } else { AlPiso(vA.XZ); S.Sonido("vidrio", bolsa.Pos, 0.5f); queda -= 5f; }
        }
        void Agua(Monito m) { if (m != null) { S.Decir(m, "Esto era hielo cuando salí"); Regalar(m, "agua"); } Soltar(); if (sacadas >= 2) Cerrar(); }
        void Soltar() { if (bolsa != null) bolsa.Borrar = true; cosas.Remove(bolsa); bolsa = null; if (lleva != null) lleva.Sacar("manos"); lleva = null; volando = false; Quitar(suelo); suelo = null; }
        void Entregar(Monito m)
        {
            float q = queda; Soltar(); Di(anfitrion, FPrevia, true); Participa(m);
            if (S.Azar.Prob(0.2f)) { Di(anfitrion, "No traigan más, no me cabe"); Premiar(m, 2); Regalar(m, "hielo", 2); S.Toast(m, "No les cabía. Te quedaste con la bolsa", 0); }
            else if (q >= 50f) { Premiar(m, 7); Regalar(m, S.Azar.Prob(0.5f) ? "piscola" : "bebida"); S.CrearObjeto(TipoObjeto.Vela, Piso(previa), 10f).Radio = 5f; S.Visual("confeti", m.Pos); S.Toast(m, "¡El único que llevó hielo!", 1); }
            else if (q >= 20f) { Premiar(m, 3); S.Toast(m, "Llegó medio derretido, pero llegó", 1); } else { Di(anfitrion, "Trajiste agua"); Regalar(m, "agua"); } Cerrar();
        }
        protected override void AlCerrar() { Soltar(); }
        protected override void AlGuardar() { Soltar(); }
    }
}
