using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// La del After ya no te invita en 8 segundos: ahora es una quest con challa (pedido del dueño). Antes la ponía el director y con un sí se acababa tu noche.
    /// 1 faltan papas (hielo y papas, el favor de siempre) · 2 acompañarla a su casa sin que la ex ni su ex le arruinen la noche · 3 el after en la vereda: lucirse con sus amigas (baile o beerpong) · 4 quedarse a dormir (¿Dónde dormiste?).
    /// Los demás pueden quedarse en el after (Nos quedamos en el after). Nada explícito: el fundido a negro es el de siempre (ModuloLugares, aviso "invita_noche").
    /// </summary>
    public sealed class QuestAfter : Quest
    {
        public const float Desde = 180f, Acerca = 3.6f, Camina = 2.7f, Junto = 9f, Sola = 40f, Fiesta = 180f, Entre = 4f;
        public const int Traer = 2, Animo = 3;
        static readonly string[] Sirve = { "hielo", "papas", "chela", "six_pack" };

        Npc mina, ex; Monito foco; V2 casa; readonly List<V2> ruta = new List<V2>(); int iRuta, traidos, exes, seQuedaron; bool dijo, enMini, quedo; float tDice, tSola, tFiesta, tTema; V3 tienda; bool hayTienda; Interactuable tGancho, tDar, tBaile, tBeer, tDormir, tQuedar, tEscuchar;
        readonly List<Npc> amigas = new List<Npc>();
        /// <summary>Corazones que le quedan: la ex, dejarla sola o perder en la fiesta se los bajan. En cero se va sola.</summary>
        public int Corazones { get; private set; }
        public Npc Mina { get { return mina; } }
        public Npc Ex { get { return ex; } }
        public V2 Casa { get { return casa; } }
        public Monito Lucido { get; private set; }
        public int Traidos { get { return traidos; } }

        public QuestAfter() : base("after", "La última y nos vamos", "Faltan papas", "Acompáñala", "El after", "¿Te quedái?") { }
        public override float Espera { get { return 50f; } }

        // ---------- el gancho ----------
        public override bool Buscar(out V3 donde)
        {
            donde = default(V3); if (S.TFase < Desde && !Q.SinReglas || ModuloDirector.Gente(S) >= ModuloDirector.MaxNpcs + 2) return false; foco = null; int n = 0; foreach (Monito m in S.Monitos) if (Persona(m) && AyudaOla2.Libre(m) && AyudaOla2.Afuera(m) && Q.LejosDeLaDisco(m.Pos.XZ) && S.Azar.Prob(1f / ++n)) foco = m;
            if (foco == null) return false; V2 p; if (!Sitio(foco.Pos.XZ, 20f, 34f, out p)) return false; donde = Suelo(p); return true;
        }
        protected override void AlOfrecer(V3 donde)
        {
            mina = Poner("la_del_after", donde.XZ, S.Azar.Entre(0f, Mate.DosPI)); if (mina == null) { Cerrar(EstadoQuest.Dejada, ""); return; } mina.Vida = mina.VidaMax = 999f; Corazones = Animo; dijo = false; traidos = exes = seQuedaron = 0; Lucido = null; quedo = false;
            tGancho = Tecla(mina.Pos, 2.8f, 0f, m => dijo && Etapa == EstadoQuest.Ofrecida ? "Escuchar a la del After" : null, Empezar, 3); tGancho.Sigue = mina.Id; Toca("La del After te anda buscando", donde);
        }
        protected override void Esperar(float dt)
        {
            if (mina == null) return; if (foco == null || !foco.EnPie || foco.Fantasma) foco = JugadorCerca(mina.Pos, 80f); if (foco == null) return; Ir(mina.Pos);
            if (V3.Dist(mina.Pos, foco.Pos) > Acerca) { Caminar(mina, foco.Pos.XZ, 3.6f, Acerca); return; } Mirar(mina, foco.Pos);
            if (!dijo) { dijo = true; S.Decir(mina, "¿Y si seguimos en mi casa? Pero faltan papas"); S.Sonido("mensaje", mina.Pos, 0.6f, 14f); S.Toast(foco, "La del After te invita a seguirla. E para escucharla", 1); Toca("La del After te invita a seguirla: escúchala", mina.Pos); }
            else if ((tDice += dt) > 8f) { tDice = 0f; S.DecirUna(mina, mina.Ficha.Frases); }
        }

        // ---------- 1. faltan papas ----------
        protected override void AlEmpezar(Monito m)
        {
            tGancho.Borrar = true; S.Decir(mina, "Hay papas, pero faltan papas. Y hielo. Tráeme y seguimos en mi casa"); Corazones = Animo; BuscarTienda(m);
            tDar = Tecla(mina.Pos, 2.8f, 0f, x => Paso == 0 && Lleva(x) >= 0 ? "Darle " + TextosFavores.Cosa(x.Items[Lleva(x)]) + " a la del After" : null, Dar, 3); tDar.Sigue = mina.Id; Contar();
        }
        static int Lleva(Monito m) { for (int i = m.Items.Length - 1; i >= 0; i--) if (m.Cantidad[i] > 0 && m.Items[i] != null && Array.IndexOf(Sirve, Cosas.Tipo(m.Items[i])) >= 0) return i; return -1; }
        void Contar() { Toca("Tráele hielo y papas (o chelas) a la del After: " + traidos + " de " + Traer + (hayTienda ? ". Hay en el local marcado" : "")); }
        /// <summary>El local abierto más cercano que venda algo de lo que pide.</summary>
        void BuscarTienda(Monito m)
        {
            hayTienda = false; float md = 260f; foreach (Lugar l in S.Mundo.Lugares)
            {
                float d = V2.Dist(l.Entrada, m.Pos.XZ); if (d >= md || l.Id == "candelaria") continue; bool vende = false;
                foreach (Oferta o in CartaLugares.Ofertas(l.Id, S.Mundo, S.Run.Semilla, S.Run.Hora)) if (o.Item != null && Array.IndexOf(Sirve, o.Item.Id) >= 0) { vende = true; break; }
                if (vende) { md = d; tienda = Suelo(l.Entrada); hayTienda = true; }
            }
        }
        void Dar(Monito m)
        {
            int k = Lleva(m); if (Paso != 0 || k < 0) return; string c = m.Items[k]; m.Cantidad[k]--; if (m.Cantidad[k] <= 0) { m.Items[k] = null; m.Cantidad[k] = 0; } S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = c, N = 0, Pos = m.Pos, Para = -1, Radio = 40 });
            Meter(m); traidos++; S.Visual("corazones", mina.Pos + new V3(0, 1.9f, 0), 1.2f, mina.Id); S.Sonido("comer", mina.Pos, 0.6f, 15f);
            if (traidos < Traer) { S.Decir(mina, Cosas.Tipo(c) == "hielo" ? "¡Hielo! Ahora faltan las papas. Bueno, más papas" : "Eso. Ahora falta el hielo, o algo frío"); S.Curar(m, 15f); Contar(); return; }
            S.Decir(mina, "Eres un amor. Ya, vamos. Es aquí mismo. Son dos cuadras. Son nueve"); Premiar(m, mina, "vida:50+pila"); Avanzar("Hay papas, y hielo"); Camino();
        }

        // ---------- 2. acompáñala ----------
        void Camino()
        {
            bool hay = false; for (int i = 0; i < 4 && !hay; i++) { V2 p; if (Sitio(mina.Mov.Pos.XZ, 120f, 200f, out p) && S.Mundo.Ruta(mina.Mov.Pos.XZ, p, ruta, ModoRuta.Calle) && ruta.Count > 0) { casa = p; hay = true; } }
            if (!hay) { casa = S.Mundo.Caminable(mina.Mov.Pos.XZ + Mate.Dir(mina.Mov.Rumbo) * 60f); ruta.Clear(); ruta.Add(casa); } iRuta = 0; tSola = 0f; exes = 0;
            Toca("Acompáñala a su casa. Que nadie le arruine la noche", Suelo(casa));
        }
        float Largo() { float l = 0f; V2 a = mina.Mov.Pos.XZ; for (int i = iRuta; i < ruta.Count; i++) { l += V2.Dist(a, ruta[i]); a = ruta[i]; } return l; }
        float total, tPegada; V2 dondeAntes;
        void Acompanar(float dt)
        {
            if (total <= 0f) total = Math.Max(1f, Largo()); Monito cerca = JugadorCerca(mina.Pos, Junto); float falta = Largo(), van = 1f - falta / total;
            if (ex != null) Drama(dt);
            if (cerca == null) { tSola += dt; S.MoverNpc(mina, new V2(0, 0), 0f); mina.TEstado = S.Tiempo; if ((tDice += dt) > 7f) { tDice = 0f; S.Decir(mina, tSola > 20f ? "¿Me van a dejar sola? Qué fome" : "Espérenme, que con estos tacos..."); } if (tSola > Sola) { tSola = 0f; Bajar("La dejaron sola"); } return; }
            tSola = 0f; Meter(cerca); if (Seguir(mina, ruta, ref iRuta, ex != null ? Camina * 0.6f : Camina)) { Llegar(); return; }
            if ((tPegada += dt) > 5f) { if (V2.Dist(mina.Mov.Pos.XZ, dondeAntes) < 1f && iRuta < ruta.Count) { S.Mandar(mina, ruta[iRuta]); S.Visual("polvo", mina.Pos, 1f, mina.Id); } tPegada = 0f; dondeAntes = mina.Mov.Pos.XZ; }          // si se pegó en una esquina, salta al punto que sigue
            if ((tDice += dt) > 9f) { tDice = 0f; S.DecirUna(mina, mina.Ficha.Frases); }
            if (ex == null && (exes == 0 && van > 0.28f || exes == 1 && van > 0.62f)) Llamar();
            if (S.Tick % 30 == 0 && ex == null) Toca("Acompáñala a su casa (" + (int)falta + " m). Que nadie le arruine la noche", Suelo(casa));
        }
        /// <summary>Aparece la ex de alguien, y después el ex de ella: los dos quieren hablar con ella. Un empujón los espanta; al ex también se le puede escuchar su versión.</summary>
        void Llamar()
        {
            exes++; if (ModuloDirector.Gente(S) >= ModuloDirector.MaxNpcs) return; string f = exes == 1 ? "la_ex" : "funado_cobs"; if (S.Fichas.Npc(f) == null) return;
            V2 d = (mina.Mov.Pos.XZ - (iRuta < ruta.Count ? ruta[iRuta] : casa)).Normal; V2 p = S.Mundo.Caminable(mina.Mov.Pos.XZ + (d.Largo2 > 0.1f ? d : Mate.Dir(mina.Mov.Rumbo)) * -16f + d.Derecha * 6f);
            ex = Poner(f, p); if (ex == null) return; ex.Hostil = true; ex.Vida = ex.VidaMax = 999f; tDice = 0f;
            if (exes == 1) { S.Decir(ex, "¿Y esta quién es? Tenemos que hablar"); Toca("¡Viene la ex de alguien a arruinarle la noche! Empújala antes que llegue", ex.Pos); S.Decir(mina, "¿Quién es esa? ¿Es tu ex?"); }
            else { S.Decir(ex, "Escúchame diez segundos. Sin grabar"); Toca("¡Viene su ex, el funado! Empújalo o escúchale su versión", ex.Pos); S.Decir(mina, "No. Ese es mi ex. Qué vergüenza"); Npc e = ex; tEscuchar = Tecla(e.Pos, 2.6f, 4f, x => ex == e ? "Escucharle su versión al funado" : null, x => Ahuyentar(x, "Gracias. Nadie me había dejado terminar"), 3); tEscuchar.Sigue = e.Id; }
            S.Sonido("mensaje", ex.Pos, 0.8f, 25f);
        }
        void Drama(float dt)
        {
            Npc e = ex; if (e.Borrar || S.Buscar(e.Id) != e) { ex = null; return; } if (e.Mov.Estado == Estado.Flop) { e.TEstado = S.Tiempo; return; } Ir(e.Pos);
            if (!Caminar(e, mina.Mov.Pos.XZ, exes == 1 ? 3.3f : 2.9f, 1.7f)) { if (S.Tick % 90 == 0) S.DecirUna(e, e.Ficha.Frases); return; }
            S.Decir(e, exes == 1 ? "Ya. Que lo pasen bien. Bien mal" : "Ya, no te molesto más. Pero acuérdate de mí"); S.Decir(mina, "Ya, se me están quitando las ganas"); S.Visual("enojo", mina.Pos + new V3(0, 2f, 0), 1.5f, mina.Id); Irse(e); Bajar("Le arruinaron un poco la noche");
        }
        void Ahuyentar(Monito m, string dice)
        {
            Npc e = ex; if (e == null) return; Meter(m); S.Decir(e, dice); Irse(e); S.Decir(mina, "Gracias. Eres el mejor guardaespaldas que he tenido. El único"); S.Visual("corazones", mina.Pos + new V3(0, 1.9f, 0), 1.2f, mina.Id); S.Toast(-1, m.Ficha.Nombre + " espantó al que venía a molestar", 1);
            Toca("Sigan: acompáñala a su casa", Suelo(casa));
        }
        void Irse(Npc e) { if (tEscuchar != null && tEscuchar.Sigue == e.Id) { tEscuchar.Borrar = true; tEscuchar = null; } e.Hostil = false; e.Caduca = 4f; ex = null; S.Visual("humo", e.Pos, 1f, e.Id); }
        internal override void Golpe(Monito m, Cuerpo a)
        {
            if (a == ex && ex != null) { Ahuyentar(m, ex.Ficha.Id == "la_ex" ? "¡Ya, me voy! Pero esto no se queda así" : "¡Oye! Ya, me voy. Sin grabar"); return; }
            if (a == mina && Etapa == EstadoQuest.Activa) { S.Decir(mina, "¡Oye, córtala! Qué ordinario"); Bajar(m.Ficha.Nombre + " le pegó a la del After"); return; }
            Npc n = a as Npc; if (n != null && amigas.Contains(n)) S.Decir(n, "¡Oye! Con las amigas no");
        }
        void Bajar(string porQue)
        {
            Corazones--; S.Toast(-1, porQue + ". Ánimo de la del After: " + Math.Max(0, Corazones) + " de " + Animo, 2);
            if (Corazones > 0) return; S.Decir(mina, "Ya, buena. Me voy sola en el taxi. Escríbanme si se arrepienten"); Cerrar(EstadoQuest.Perdida, "La del After se fue sola. Más papas para ella");
        }

        // ---------- 3. el after ----------
        void Llegar()
        {
            if (ex != null) Irse(ex); S.Decir(mina, "¡Llegamos! Chiquillas, traje gente"); Avanzar("Llegaron a su casa: hay after"); Armar(); tFiesta = Fiesta; Reloj = Fiesta;
            foreach (Monito m in S.Monitos) if (!m.Fantasma && m.EnPie && V2.Dist(m.Pos.XZ, casa) < 25f) { Meter(m); S.Parada(m, "after_de_ella"); }
            Toca("¡El after! Lúcete con sus amigas: baile o beerpong", Suelo(casa));
        }
        void Armar()
        {
            V2 f = (casa - mina.Mov.Pos.XZ).Normal; if (f.Largo2 < 0.1f) f = Mate.Dir(mina.Mov.Rumbo); V2 l = f.Derecha;
            Dejar(TipoObjeto.Utileria, Suelo(casa + f * 2.4f + l * 2.2f), "", (byte)Utileria.Parlante); Dejar(TipoObjeto.Utileria, Suelo(casa + f * 2.6f - l * 1.6f), "", (byte)Utileria.Sillon); Dejar(TipoObjeto.Mesa, Suelo(casa - l * 3f), "", 0);
            string[] cuales = { "influencer", "promotora", "la_que_jotea" }; amigas.Clear();
            foreach (string c in cuales) { if (amigas.Count >= 2 || ModuloDirector.Gente(S) >= ModuloDirector.MaxNpcs || S.Fichas.Npc(c) == null) continue; Npc a = Poner(c, casa + l * (amigas.Count == 0 ? 1.8f : -0.4f) + f * 1.2f, Mate.Rumbo(-f)); if (a == null) continue; a.Mov.Estado = Estado.Bailando; amigas.Add(a); }
            Npc amiga = amigas.Count > 0 ? amigas[0] : mina, otra = amigas.Count > 1 ? amigas[1] : mina;
            tBaile = Tecla(amiga.Pos, 3f, 0f, x => Paso == 2 && !enMini ? "Bailar con sus amigas (baile)" : null, x => Lucirse(x, true), 3); tBaile.Sigue = amiga.Id;
            tBeer = Tecla(Suelo(casa - l * 3f), 3f, 0f, x => Paso == 2 && !enMini ? "Beerpong contra sus amigas" : null, x => Lucirse(x, false), 3);
            tDormir = Tecla(mina.Pos, 2.8f, 1.2f, x => Paso == 3 && x == Lucido ? "Quedarse a dormir donde ella" : null, Dormir, 4); tDormir.Sigue = mina.Id;
            tQuedar = Tecla(otra.Pos, 3f, 1.2f, x => Paso == 3 && x != Lucido ? "Quedarse en el after" : null, Quedarse, 3); tQuedar.Sigue = otra.Id;
            S.Sonido("cumbia", Suelo(casa), 1f, 45f); S.Visual("confeti", Suelo(casa) + new V3(0, 2f, 0), 4f);
        }
        void Lucirse(Monito m, bool baile)
        {
            if (Paso != 2 || enMini) return; Meter(m); JuegoMini j; if (baile) j = Minis.Baile(S.Azar.Uno(new[] { "t", "helicoptero", "gusano" })); else { int mete = 0; for (int k = 0; k < 4; k++) if (S.Azar.Prob(0.42f)) mete++; j = Minis.Beerpong(mete, amigas.Count > 0 ? amigas[0].Ficha.Id : "la_del_after"); }
            JuegoMini juego = j; enMini = Q.Minis.Abrir(m, new PedidoMini { Juego = juego, Base = 0.15f }, (q, pts) =>
            {
                enMini = false; if (Paso != 2 || Etapa != EstadoQuest.Activa) return; float r = MinisParadas.Resultado(juego, pts); if (r < 0f) return;
                if (r >= 1f) { Lucido = q; foreach (Npc a in amigas) S.Decir(a, "¡ESAAA!"); S.Decir(mina, "¡Viste que eran buenos! Te quedái, ¿cierto?"); S.Visual("confeti", q.Pos + new V3(0, 2f, 0), 4f, q.Id); S.Sonido("victoria", q.Pos, 1f, 30f); Premiar(q, mina, "poder+pila+sueno:15"); Avanzar("¡" + q.Ficha.Nombre + " se lució! Las amigas aprueban"); Toca("Se lució " + q.Ficha.Nombre + ": E a la del After para quedarse a dormir. Los demás, quedarse en el after", Suelo(casa)); return; }
                if (r >= 0.5f) { if (amigas.Count > 0) S.Decir(amigas[0], "Más o menos. Otra"); S.Toast(q, "Más o menos. Las amigas piden otra", 0); return; }
                foreach (Npc a in amigas) S.Decir(a, "JAJAJA"); Bajar("Las amigas se rieron de " + q.Ficha.Nombre);
            });
            if (!enMini) S.Toast(m, "Ahora no se puede: termina lo que estás haciendo", 2);
        }
        void Fiestear(float dt)
        {
            tFiesta -= dt; Reloj = Math.Max(0f, tFiesta); Mirar(mina, Suelo(casa)); if (mina.Mov.Estado != Estado.Bailando && S.Tick % 90 == 0) mina.Mov.Estado = Estado.Bailando;
            foreach (Npc a in amigas) if (!a.Borrar && a.Mov.Estado != Estado.Bailando) a.Mov.Estado = Estado.Bailando;
            if ((tTema -= dt) <= 0f) { tTema = Entre; V3 c = Suelo(casa); S.Sonido("cumbia", c, 1f, 45f); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "tema", Pos = c + new V3(0, 2.5f, 0), N = S.Azar.Entre(0, 3), A = mina.Id, Para = -1, Radio = 60 }); S.Visual(S.Azar.Prob(0.5f) ? "confeti" : "notas", c + new V3(S.Azar.Entre(-2f, 2f), 2.2f, S.Azar.Entre(-2f, 2f)), 3f); if (S.Azar.Prob(0.4f)) S.DecirUna(amigas.Count > 0 ? amigas[S.Azar.Entre(0, amigas.Count)] : mina, Gritos); }
            if (tFiesta <= 0f) { S.Decir(mina, "zzz... una más y nos... zzz"); Cerrar(Lucido != null || seQuedaron > 0 ? EstadoQuest.Lista : EstadoQuest.Dejada, "La del After se quedó dormida en el sillón. Se acabó el after"); }
        }
        static readonly string[] Gritos = { "¡Una más y nos vamos!", "¡Esta es la última! La penúltima", "¡Suban el volumen!", "¿Quién trajo a estos? Me caen bien", "¡Las papas, wn, las papas!", "¡Que baile el nuevo!" };

        // ---------- 4. ¿te quedái? ----------
        void Dormir(Monito m)
        {
            if (Paso != 3 || m != Lucido || quedo) return; if (!S.PuedeDormir(m)) { S.Toast(m, "Todavía no tienes sueño. Baila otro rato", 2); return; }
            S.Decir(mina, "Hay sillón. Y un gato. El gato es mío"); S.Aviso("invita_noche", m, mina.Id.ToString()); quedo = m.Mov.Estado == Estado.Adentro || m.Llego; if (quedo) Cerrar(EstadoQuest.Lista, "¿Dónde dormiste? Donde la del After");
        }
        void Quedarse(Monito m)
        {
            if (Paso != 3 || m == Lucido) return; if (!S.PuedeDormir(m)) { S.Toast(m, "Todavía no tienes sueño", 2); return; } Meter(m); S.Decir(m, "Una más y nos vamos"); S.Aviso("invita_noche", m, "after"); if (m.Mov.Estado == Estado.Adentro || m.Llego) seQuedaron++;
        }

        // ---------- cada tick ----------
        protected override void Jugar(float dt)
        {
            if (mina == null || mina.Borrar || S.Buscar(mina.Id) != mina) { Cerrar(EstadoQuest.Dejada, "La del After se fue"); return; }
            switch (Paso)
            {
                case 0:
                    if (S.Tick % 30 == 0) { bool lleva = false; foreach (Monito m in S.Monitos) if (Persona(m) && Lleva(m) >= 0) lleva = true; if (lleva || !hayTienda) Ir(mina.Pos); else Ir(tienda); }
                    if (S.Tick % 75 == 0) Antojo(mina, traidos == 0 ? "papas" : "hielo", traidos / (float)Traer, 3f); Monito c = JugadorCerca(mina.Pos, 12f); if (c != null) Mirar(mina, c.Pos);
                    if ((tDice += dt) > 14f) { tDice = 0f; if (c != null) S.Decir(mina, traidos == 0 ? "Hay papas. Pero faltan papas" : "¿Y el hielo? Las papas solas son tristes"); } break;
                case 1: Acompanar(dt); break;
                case 2: case 3: Fiestear(dt); break;
            }
        }
        internal override void Termino(Monito m) { if (m == Lucido && Paso == 3 && m.Donde == "mina" && Etapa == EstadoQuest.Activa) Cerrar(EstadoQuest.Lista, "¿Dónde dormiste? Donde la del After"); }
        protected override void AlCerrar(EstadoQuest fin) { if (ex != null && !ex.Borrar) Irse(ex); amigas.Clear(); ruta.Clear(); total = 0f; enMini = false; }
    }
}
