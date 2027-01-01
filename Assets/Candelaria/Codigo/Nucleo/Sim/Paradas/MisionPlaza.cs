using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// "Hacer mano": en la plaza está el Tuto con uno que vende. Hay que juntar la plata, pasarla en el saludo cuando el segurito mira para otro lado (minijuego mano) y recoger el encargo en el macetero, sin que los pille.
    /// En caricatura y al aire libre. El Tuto no vende ni compra: está ahí webeando, y si no venía en el grupo se suma. Si encuentros ya puso a su vendedor cerca, se usa el suyo.
    /// </summary>
    public sealed class MisionPlaza : MisionParada
    {
        enum Paso { Plata, Saludo, Espera, Macetero }
        const float Segundos = 85f, Ronda = 8f, Terco = 15f; const int Aguanta = 3;
        Paso paso; int costo, puesto, sospecha, intentos; float tVisto, distraido, angulo, tMira, congelado, tEspera; bool enMano, tutoVenia, avisado; string quieto = ""; V3 macetero, pasto; readonly Dictionary<int, float> preguntaron = new Dictionary<int, float>();
        ModuloParadas.Actor vende, segurito, perro, vago; Npc vendeAjeno, seguritoAjeno; Auto patrulla; V2 patrullaDir; Interactuable aSegurito;
        /// <summary>El Tuto mientras espera en la plaza (lo sujeta este módulo). Null si ya anda con el grupo o no hay cupo.</summary>
        public Monito Tuto { get; private set; }
        public int Sospecha { get { return sospecha; } }
        public Npc Segurito { get { return segurito != null ? segurito.N : seguritoAjeno != null && !seguritoAjeno.Borrar ? seguritoAjeno : null; } }
        public bool Mirando { get { Npc n = Segurito; return distraido <= 0f && n != null && (segurito != null ? tMira > 0f : Math.Abs(Mate.DifAngulo(n.Mov.Rumbo, Mate.Rumbo(Centro.XZ - n.Mov.Pos.XZ))) < 0.8f); } }

        public MisionPlaza() : base("plaza", "Hacer mano") { Radio = 22f; }
        V3 Cerca(float rumbo, float d) { V2 p = S.Mundo.Caminable(Centro.XZ + Mate.Dir(rumbo) * d); return p.Con(S.Mundo.Suelo(p.X, p.Z, 2f)); }
        Npc Vende { get { return vendeAjeno != null && !vendeAjeno.Borrar ? vendeAjeno : vende != null ? vende.N : null; } }

        protected override void Preparar()
        {
            macetero = Cerca(2.1f, 7f); pasto = Cerca(4.4f, 6f);
            Invita = "Hagan mano con el que está al medio"; Interactuable i = Partida(Centro, 2.4f, 0f, m => vendeAjeno != null ? "Hacer mano entre todos" : "Hacer mano", m => Empezar(m, Segundos, "junten la plata, pásenla en el saludo y que no los cache el segurito")); i.LugarId = "plaza"; i.Tipo = "pega";      // "pega": los amigos de la máquina la cuentan entre sus paradas
            Marcar(EnPunto(Centro, 2.4f, 0f, m => Jugando && paso == Paso.Plata && m.Plata > 0 ? "Poner una luca (faltan " + (costo - puesto) + ")" : null, m => { if (paso == Paso.Plata && S.Pagar(m, 1)) { puesto++; Pagado(); } }, varios: true, prioridad: 2));
            Marcar(EnPunto(pasto, 1.8f, 3f, m => Jugando && paso == Paso.Plata && m.Plata == 0 && (puesto + PlataAqui < costo || T > Terco) ? "Buscar lucas en el pasto" : null, Pasto, varios: true));
            Marcar(EnPunto(Centro, 2.4f, 0f, m => Jugando && paso == Paso.Saludo && !enMano ? "Estirar la mano" + (Mirando ? " (está mirando)" : "") : null, Saludar, prioridad: 2, cede: 14f));
            Marcar(EnPunto(macetero, 1.8f, 1.2f, m => Jugando && paso == Paso.Macetero ? "Recoger el encargo" + (Mirando ? " (está mirando)" : "") : null, Recoger, prioridad: 2, cede: 6f));
        }
        public override void Poblar(bool si)
        {
            base.Poblar(si); if (!si) { vende = segurito = perro = vago = null; vendeAjeno = seguritoAjeno = null; if (Tuto != null && !Tuto.Llego) Soltar(false); return; }
            vende = P.Poner(this, "", Centro + (Mate.Dir(0.4f) * 1.1f).Con(0f), Mate.PI, "vende_mota"); if (vende != null) vende.Fijo = true; angulo = S.Azar.Entre(0f, Mate.DosPI); segurito = P.Poner(this, "", Cerca(angulo, Ronda), 0f, "segurito", "guardia_candelaria"); tMira = 2f;
            if (segurito != null) { segurito.N.Marcar(Marca.Linterna, true); aSegurito = EnPunto(segurito.N.Pos, 2f, 1f, m => Jugando && distraido <= 0f && !Pregunto(m) ? "Preguntarle la hora" : null, Preguntar, cede: 5f); aSegurito.Sigue = segurito.N.Id; }
            TraerTuto();
        }
        bool Pregunto(Monito m) { float t; return preguntaron.TryGetValue(m.Id, out t) && S.Tiempo < t; }

        // ---------- el Tuto ----------
        Monito BuscarTuto() { foreach (Monito m in S.Monitos) if (!m.Fantasma && m.Ficha.Id == "tuto") return m; return null; }
        void TraerTuto()
        {
            if (avisado) return; FichaJugable f = S.Fichas.Jugable("tuto"); int n = 0; foreach (Monito m in S.Monitos) if (!m.Fantasma) n++; if (f == null || BuscarTuto() != null || n >= Reglas.MaxGrupo || !P.LeFaltaAAlguien(Id)) return; avisado = true;
            Tuto = S.NuevoMonito(f); V3 p = Cerca(-0.7f, 1.7f); Tuto.Poner(p); Tuto.Mov.EnSuelo = true; Tuto.Mov.Rumbo = Tuto.Rumbo = Mate.Rumbo(Centro.XZ - p.XZ); Tuto.Sueno = 0f; Tuto.Curadera = 48f; S.Run.Total++; bool murio = S.Run.Caidos.RemoveAll(x => x.StartsWith("tuto|", StringComparison.Ordinal)) > 0;
            S.Decir(Tuto, S.Azar.Uno(Saluda), 60f); S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = murio ? "Tuto no murió: estaba en la plaza" : "El Tuto está en la plaza", N = 1, Para = -1 });
        }
        static readonly string[] Saluda = { "¡Mis perros! ¿Q se juega hoy?", "Yo solo vine a saludar", "Definitivo. Llegaron", "Aquí toy, webeando" };
        void Soltar(bool seSuma) { Monito t = Tuto; if (t == null) return; Tuto = null; if (t.Jugador < 0) t.Mente = null; if (seSuma) { S.Decir(t, "Ya, voy con ustedes. Ánimo mis perros"); S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "Tuto se sumó al grupo", N = 1, Para = -1 }); S.Aviso("se_sumo", t, "tuto"); } }
        public override void Siempre(float dt)
        {
            if (Tuto != null && (Tuto.Jugador >= 0 || Tuto.Llego)) Tuto = null; if (Tuto != null) { Tuto.Sueno = 0f; Tuto.Quieto = 0f; if (S.Tick % 330 == 0) S.DecirUna(Tuto, Tuto.Ficha.Frases); }
            if (vendeAjeno == null && S.Tick % 30 == 0) { Npc n = S.NpcCerca(Centro, 40f, x => x.Ficha.Id == "vende_mota" && (vende == null || x != vende.N)); if (n != null && !Jugando) { vendeAjeno = n; P.Sacar(vende); vende = null; seguritoAjeno = S.NpcCerca(Centro, 22f, x => x.Ficha.Id == "segurito" && (segurito == null || x != segurito.N)); if (seguritoAjeno != null) { P.Sacar(segurito); segurito = null; } } }      // encuentros ya puso a los suyos
            Rondar(dt);
        }

        // ---------- el segurito ----------
        void Rondar(float dt)
        {
            Npc n = Segurito; if (n == null) return; if (distraido > 0f) { distraido -= dt; if (segurito != null) segurito.Fijo = true; return; }
            if (segurito != null) Pasear(n, dt); if (!Jugando) return; tVisto -= dt; if (tVisto > 0f || !Mirando) return;
            foreach (Monito m in S.Monitos)
            {
                if (!m.EnPie || !Aqui(m)) continue; bool raro = P.Minis.Abierto(m) || m.Mov.Vel.XZ.Largo > 4.6f || m.Usando != 0 && paso == Paso.Macetero && V3.Dist(m.Mov.Pos, macetero) < 2f; if (!raro) continue; V2 v = m.Mov.Pos.XZ - n.Mov.Pos.XZ; if (v.Largo > 11f || Math.Abs(Mate.DifAngulo(n.Mov.Rumbo, Mate.Rumbo(v))) > 0.7f) continue;
                Sospechar(1, "\"¿Todo bien por aquí, jóvenes?\""); break;
            }
        }
        /// <summary>Camina un trecho del círculo, se para, mira un rato y sigue.</summary>
        void Pasear(Npc n, float dt)
        {
            segurito.Fijo = false; tMira -= dt;
            if (tMira > 0f) { if (segurito.Llego) n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, Mate.Rumbo(Centro.XZ - n.Mov.Pos.XZ) + 0.5f * Mate.Sen(S.Tiempo * 1.4f), 3f * dt); }
            else if (segurito.Llego) { if (tMira < -3.6f) { tMira = S.Azar.Entre(2.6f, 4.2f); if (S.Azar.Prob(0.4f)) S.DecirUna(n, n.Ficha.Frases, 25f); } else if (tMira < -0.4f) { angulo += S.Azar.Entre(0.5f, 1f); segurito.Ir(Cerca(angulo, Ronda), 1.9f); segurito.Rumbo = angulo; } }
        }
        void Sospechar(int n, string porque)
        {
            if (!Jugando) return; tVisto = 5f; sospecha += n; Limpia = false; if (Segurito != null) { S.Decir(Segurito, "¿Todo bien por aquí, jóvenes?"); S.Visual("enojo", Segurito.Pos + new V3(0, 2f, 0), 1f, Segurito.Id); } ATodos(porque + " (sospecha " + sospecha + " de " + Aguanta + ")", 2); if (sospecha < Aguanta) return;
            foreach (Monito m in Gente) if (P.Minis.Abierto(m)) P.Minis.Cerrar(m); S.Aviso("ruido", Gente.Count > 0 ? Gente[0] : null, "25"); S.Sonido("silbato", Centro, 1f, 45f); Perder("Los cachó el segurito: se queda con la plata y con el encargo");
        }
        /// <summary>El Tuto que espera en la plaza no cuenta: si se van todos, él no sigue haciendo mano solo.</summary>
        protected override bool Sostiene(Monito m) { return m != Tuto && base.Sostiene(m); }
        void Preguntar(Monito m) { preguntaron[m.Id] = S.Tiempo + 22f; distraido = 12f; tMira = 0f; if (segurito != null) { segurito.Anda = false; segurito.Puesto = segurito.N.Mov.Pos; segurito.N.Mov.Rumbo = Mate.Rumbo(segurito.N.Mov.Pos.XZ - Centro.XZ); S.Decir(segurito.N, S.Azar.Uno(Hora)); } ATodos(m.Ficha.Nombre + " tiene entretenido al segurito: 12 segundos", 1); }
        static readonly string[] Hora = { "¿La hora? Las cuatro y media. Joven, las cuatro y media", "Tengo reloj, pero no anda. Es de mi cuñado", "A ver, espérese que lo busco en el celular" };

        // ---------- misión ----------
        protected override void AlEmpezar(Monito m)
        {
            paso = Paso.Plata; puesto = sospecha = intentos = 0; distraido = 0f; tVisto = 3f; enMano = false; quieto = ""; congelado = 0f; preguntaron.Clear(); Monito t = BuscarTuto(); tutoVenia = t != null && t != Tuto && t.EnPie && Aqui(t); int base4 = tutoVenia ? 2 : 4; costo = Presentes - (Tuto != null ? 1 : 0) <= 1 ? 2 : base4;
            bool primos = false; foreach (Monito o in S.Monitos) primos |= o.EnPie && Aqui(o) && o.Tiene("precio_amigo"); if (primos) costo = Math.Max(1, costo / 2);          // le hicieron el favor (quest de la Tulita): a mitad
            if (primos) S.Toast(m, "Precio de amigo: a mitad", 1); else if (tutoVenia) S.Toast(m, "Precio de amigo: viene el Tuto", 1); if (Vende != null) S.DecirUna(Vende, Vende.Ficha.Frases); Junten(); Monito q = Tuto ?? t; if (q != null && q.EnPie && PlataAqui < costo) S.Decir(q, "¿Andan cortos? En el pasto siempre hay monedas, mi perro");
        }
        void Junten() { TocaPagar("Pásenle la plata al de la mano", "busquen en el pasto", puesto, costo); }
        /// <summary>Lo del pasto va derecho al pozo y nunca más de lo que falta: paga la mano, no el Uber.</summary>
        void Pasto(Monito m) { int n = Math.Min(costo - puesto, S.Azar.Entre(1, 3)); if (n <= 0 || paso != Paso.Plata) return; puesto += n; S.Sonido("plata", m.Pos); ATodos(m.Ficha.Nombre + " encontró " + Lucas(n) + " en el pasto: al pozo", 1); Pagado(); }
        protected override void Brilla() { S.Visual("luz", pasto + new V3(0f, 0.8f, 0f), 2f); }
        void Pagado() { if (puesto < costo) { Junten(); return; } paso = Paso.Saludo; Toca("Pásala en el saludo cuando no mire el segurito"); }
        protected override void Jugar(float dt)
        {
            if (quieto != "") { congelado -= dt; foreach (Monito m in Gente) if (m.EnPie && Aqui(m) && m.Mov.Vel.XZ.Largo > 1.2f && congelado > 0f && congelado < 4.2f && tVisto <= 0f) { Sospechar(1, quieto + ": " + m.Ficha.Nombre + " se movió"); break; } if (congelado <= 0f) quieto = ""; }
            if (paso == Paso.Plata) Junten(); if (patrulla != null) MoverPatrulla(dt); if (paso == Paso.Espera) { tEspera -= dt; if (tEspera <= 0f) { paso = Paso.Macetero; if (Vende != null) S.Decir(Vende, "Listo. Está en el macetero. Yo no te conozco"); Toca("Recoge el encargo en el macetero cuando no mire"); } }
        }
        /// <summary>El de la mano va a buscarlo: unos segundos caminando piola, sin correr.</summary>
        void Esperar() { paso = Paso.Espera; tEspera = 9f; if (Vende != null) S.Decir(Vende, "Espérense. Háganse los locos"); Toca("Háganse los locos un ratito. Sin correr"); }
        void Saludar(Monito m)
        {
            float extra = distraido > 0f ? -0.20f : 0f; foreach (Monito o in S.Monitos) if (o != m && o.EnPie && Aqui(o)) extra += o.Ficha.Id == "maluk" || o.Ficha.Id == "pedro" ? -0.05f : o.Ficha.Id == "palacios" ? 0.05f : 0f;
            if (Vende != null) S.DecirUna(Vende, Vende.Ficha.FrasesAtaque); intentos++;
            JuegoMini mano = Minis.Mano("segurito"); enMano = P.Minis.Abrir(m, new PedidoMini { Juego = mano, Base = 0.35f, Extra = extra }, (q, p) =>
            {
                enMano = false; if (!Jugando) return; float r = MinisParadas.Resultado(mano, p); if (r < 0f) return; P.AvisarMini(q, r >= 1f, "mano");
                if (r < 1f) Limpia = false; if (r <= 0f) { Sospechar(1, "La mano, wn, la MANO. No así"); if (Jugando && intentos >= 3) Esperar(); return; }
                if (r < 1f && intentos < 2) { if (Vende != null) S.Decir(Vende, "Era con giro. Siempre es con giro. De nuevo"); return; }
                Esperar();
            });
        }
        /// <summary>Le salió la mano con el vendedor de encuentros: si estaban en esto, avanza; si andaba solo, el premio es suyo igual.</summary>
        internal override void DeEncuentro(Monito m, string tipo, bool gano)
        {
            if (!gano || tipo != "mano" || V3.Dist(m.Mov.Pos, Centro) > 45f) return; if (Jugando) { Participa(m); if (paso == Paso.Plata || paso == Paso.Saludo) Esperar(); return; }
            if (P.LeFalta(m, Id)) { S.Parada(m, LugarId); P.PremiarSolo(this, m); Soltar(true); }
        }
        void Recoger(Monito m)
        {
            bool oregano = !oreganoPagado && S.Azar.Prob(0.25f); if (oregano && !Cambiar(m)) { Limpia = false; } foreach (Monito o in S.Monitos) if (Aqui(o)) Participa(o); Ganar(Limpia ? "Mano perfecta. Ni se enteró el segurito" : "En la dura");
        }
        /// <summary>A veces sale orégano: el que recoge alega. Con labia lo cambian; si no, Pablo lo agradece para la carne.</summary>
        bool oreganoPagado; bool Cambiar(Monito m) { oreganoPagado = true; if (S.Azar.Prob(0.3f + 0.12f * m.Ficha.Labia)) { ATodos("Era orégano, pero " + m.Ficha.Nombre + " alegó y se lo cambiaron", 1); return true; } ATodos("La mitad es orégano. Pablo lo pide para la carne", 0); return false; }
        protected override void AlTerminar(EstadoMision fin)
        {
            if (patrulla != null) { patrulla.Borrar = true; patrulla = null; } quieto = ""; enMano = false; bool gano = fin == EstadoMision.Ganada || fin == EstadoMision.Perfecta; if (gano) Soltar(true); else if (fin == EstadoMision.Perdida) Soltar(false);
            if (fin == EstadoMision.Perdida && segurito != null) { Monito m = S.MonitoCerca(segurito.N.Pos, 25f); if (m != null) { segurito.Fijo = false; segurito.Ir(m.Mov.Pos, 4.2f); } }
        }
        public override V3 PuestoDe(Monito m, int i) { if (m == Tuto) return Cerca(-0.7f, 1.7f); return Centro + (Mate.Dir(i * 0.85f + 1f) * 3.4f).Con(0f); }
        public override bool Guiar(Monito m, out Interactuable usar, out V3 ir)
        {
            usar = null; ir = m.Mov.Pos; if (quieto != "" && congelado < 4.8f) return true; if (m == Tuto) { ir = PuestoDe(m, 0); if (Jugando && paso == Paso.Saludo && distraido <= 0f && !Pregunto(m) && aSegurito != null && segurito != null && T > 8f) usar = aSegurito; return true; }
            // la mano y el macetero, solo cuando no miran
            if ((paso == Paso.Saludo || paso == Paso.Macetero) && Mirando && V3.Dist(m.Mov.Pos, paso == Paso.Saludo ? Centro : macetero) < 2.2f) return true; if (perro != null && Suceso == "perro_huele" && Barra(m, perro.N.Mov.Pos, 2f) == 0) { foreach (Tarea t in Tareas) if (t.I.Sigue == perro.N.Id && t.I.Texto(m) != null) { usar = t.I; return true; } }
            return false;
        }

        // ---------- cosas que pasan ----------
        static readonly string[] Todos = { "patrulla", "perro_huele", "vecino", "tuto_canta", "vago", "regadores" };
        public override string[] Sucesos { get { return Todos; } }
        void Quietos(string porque, float s) { quieto = porque; congelado = s; }
        protected override float Pasa(string id)
        {
            switch (id)
            {
                case "patrulla": { float r; V2 p = S.Mundo.PuntoAuto(Centro.XZ, out r); patrullaDir = Mate.Dir(r); patrulla = S.CrearAuto(TipoAuto.Paco, p - patrullaDir * 32f, r); Quietos("Pasa la patrulla", 6f); ATodos("¡Pasa la patrulla! Todos quietos, mirando el celular", 2); S.Sonido("motor", patrulla.Pos, 0.8f, 50f); return 7f; }
                case "perro_huele":
                    perro = P.Poner(this, id, Cerca(3.3f, 9f), 0f, "quiltro"); if (perro == null) return 0f; perro.Ir(Centro + new V3(0.8f, 0f, -0.9f), 3.6f); ATodos("Un quiltro lo huele todo. Háganle cariño antes que ladre", 2);
                    { Interactuable i = null; i = EnPunto(perro.N.Pos, 1.8f, 1.5f, m => { if (Suceso != "perro_huele") { i.Borrar = true; return null; } return "Rascarle la guata"; }, m => { Resuelto = true; S.Toast(m, "Se durmió panza arriba. Buen perro", 1); }, prioridad: 3); i.Sigue = perro.N.Id; } return 11f;
                case "vecino": Quietos("Alega un vecino", 6f); ATodos("\"¡Son las cuatro de la mañana!\" Un vecino. Quietos y callados", 2); S.Sonido("grito", Centro + new V3(9f, 3f, 0f), 0.8f, 35f); return 7f;
                case "tuto_canta": { Monito t = Tuto ?? BuscarTuto(); if (t == null || !t.EnPie || !Aqui(t)) return 0f; S.Decir(t, "¡LA NOCHE ES JOVEN, LA NOCHE ES NUEEESTRA!"); S.Visual("notas", t.Pos + new V3(0, 1.8f, 0), 3f, t.Id); ATodos("El Tuto se puso a cantar. Que alguien lo haga callar", 2); Interactuable i = null; i = EnPunto(t.Pos, 2f, 1f, m => { if (Suceso != "tuto_canta") { i.Borrar = true; return null; } return m != t ? "Hacer callar al Tuto" : null; }, m => { Resuelto = true; S.Decir(t, "Ya, ya. Definitivo. Me callo"); }, prioridad: 3); i.Sigue = t.Id; return 9f; }
                case "vago": vago = P.Poner(this, id, Cerca(5f, 8f), 0f, "vago_disco"); if (vago == null) return 0f; vago.Ir(Centro + new V3(-1.6f, 0f, -1.4f), 2.4f); S.Decir(vago.N, "Pssst. Una luca y les distraigo al jefe"); { Interactuable i = null; i = EnPunto(vago.N.Pos, 1.8f, 0f, m => { if (Suceso != "vago") { i.Borrar = true; return null; } return m.Plata > 0 ? "Pasarle una luca al vago" : null; }, m => { if (!S.Pagar(m, 1)) return; Resuelto = true; distraido = Math.Max(distraido, 18f); tMira = 0f; ATodos("El vago le está contando su vida al segurito: 18 segundos", 1); }, tarea: false, prioridad: 3); i.Sigue = vago.N.Id; } return 20f;
                case "regadores": ATodos("Se prendieron los regadores. Patina todo", 0); S.Sonido("agua", Centro, 1f, 30f); return 12f;
            }
            return 0f;
        }
        protected override void MientrasPasa(string id, float dt) { if (id == "regadores" && S.Tick % 10 == 0) foreach (Monito m in S.Monitos) if (Aqui(m) && m.EnPie) { m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - 0.4f); S.Despabilar(m, 0.4f); if (m.Mov.Vel.XZ.Largo > 4.2f) m.Poner("resbala", 0.4f); } }
        protected override void DejaDePasar(string id, bool solo) { if (solo && Jugando && id == "perro_huele") Sospechar(1, "El quiltro ladró"); if (solo && Jugando && id == "tuto_canta") Sospechar(1, "Se escuchó al Tuto en toda la cuadra"); if (id == "perro_huele") perro = null; if (id == "vago") vago = null; }
        void MoverPatrulla(float dt) { V2 p = patrulla.Pos.XZ + patrullaDir * (9f * dt); patrulla.Vel = (patrullaDir * 9f).Con(0f); patrulla.Rapidez = 9f; patrulla.T += dt; patrulla.Pos = p.Con(S.Mundo.Suelo(p.X, p.Z, 3f)); if (patrulla.T > 7.5f) { patrulla.Borrar = true; patrulla = null; } }
    }
}
