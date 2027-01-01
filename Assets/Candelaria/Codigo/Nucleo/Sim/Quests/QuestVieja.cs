using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Son las cuatro de la mañana (COLA punto 2: la quest de la Vieja del Pepo). Esta noche el Pepo no contesta y la Vieja salió en bata a buscarlo. Solo chanclazos, retos y desayuno: nada más.
    /// 1 la chancla: se la tiró a un gato y quedó por ahí · 2 ¿y el Pepo?: el interrogatorio (o que aparezca el Pepo y se gane su reto) · 3 el pan: marraquetas calientitas del panadero de las cinco
    /// · 4 shhh: que no despierte la cuadra mientras pone la mesa · 5 ¿se quedan?: desayuno con reto (final propio); al Pepo se lo lleva a la casa.
    /// Con ella cerca no se corre: al que corre a menos de 13 m le llega un chanclazo (9 de vida, un empujón y estrellitas) y la chancla vuelve sola. Caminando no pasa nada.
    /// Es la misma de la esquina: mientras dura la quest no se pone otra (y si aparece otra cerca, se va).
    /// </summary>
    public sealed class QuestVieja : Quest
    {
        public const float Patio = 13f, Recarga = 2.2f, Dano = 9f, VelChancla = 14f, Tibio = 75f, Silencio = 20f, RadioShh = 30f, Desayuno = 75f;
        public const int Ruidos = 4;
        static readonly string[] Retos = { "¡Son las cuatro de la mañana, cabros!", "¿Ustedes creen que están en su casa?", "¡Bájenle al volumen a esa cara!", "¡El pasto no es baño!", "Esa risa la escucho todos los viernes", "Tengo dos chanclas y todo el tiempo del mundo", "¿Comieron algo? No me importa, igual los voy a chanclear" };
        static readonly string[] AlCorrer = { "¡Chanclazo!", "¡No te corras, que te toca igual!", "¡Aquí no se corre!", "¡Y esta es por el ruido de ayer!" }, AlPepo = { "¡PEPO!", "¡Esta es por no contestar, Pepo!", "¡Y esta por la hora!" };
        static readonly Minis.Pregunta[] Preguntas =
        {
            new Minis.Pregunta("¿Dónde está el Pepo?", "0", "Ya viene llegando, tía", "Se borró, como siempre", "¿Qué Pepo?"),
            new Minis.Pregunta("¿Tomaron?", "0", "Nada. Una bebida", "Unas poquitas", "Hasta las patas"),
            new Minis.Pregunta("¿Y por qué hablan tan fuerte?", "0", "Es la emoción de verla", "Es el copete", "¿QUÉ?"),
            new Minis.Pregunta("¿A qué hora es esto?", "0", "Recién son las cuatro", "Las cinco y algo", "Temprano pa nosotros"),
            new Minis.Pregunta("¿Y esa cara?", "0", "Es sueño, tía", "Es la de siempre", "Es la Tulita"),
        };
        static readonly Minis.Pregunta Comieron = new Minis.Pregunta("¿Comieron algo?", "*", "Sí, un completo", "No, nada", "¿Hay?");

        sealed class Vuelo { public Objeto O; public Monito A; public V2 Dir; public float T; public bool Vuelve; }
        Npc vieja, panadero; Monito foco, conChancla, conPan, pepo; V3 esquina; Objeto chancla; readonly List<Vuelo> vuelos = new List<Vuelo>();
        bool dijo, enMini, tibio, silencio, pepoVino, pepoSeFue; int ruidos, quedaron; float tRecarga, tDice, tPan, tShh, tAdios, tLuz;
        Interactuable tGancho;

        public Npc Vieja { get { return vieja; } }
        public Npc Panadero { get { return panadero; } }
        public Objeto Chancla { get { return chancla; } }
        public Monito ConPan { get { return conPan; } }
        public int Chanclazos { get; private set; }
        public int Ruido { get { return ruidos; } }
        public bool Tibias { get { return tibio; } }

        public QuestVieja() : base("vieja", "Son las cuatro de la mañana", "La chancla", "¿Y el Pepo?", "El pan", "Shhh", "¿Se quedan?") { }
        public override float Espera { get { return 55f; } }

        // ---------- el gancho ----------
        public override bool Buscar(out V3 donde)
        {
            donde = default(V3); if (Anda("vieja_en_bata") || !HayCupo()) return false; foco = null; int n = 0;
            foreach (Monito m in S.Monitos) if (Persona(m) && AyudaOla2.Libre(m) && AyudaOla2.Afuera(m) && Q.LejosDeLaDisco(m.Pos.XZ) && S.Azar.Prob(1f / ++n)) foco = m;
            if (foco == null) return false; V2 p; if (!Sitio(foco.Pos.XZ, 22f, 38f, out p)) return false;
            CasaAmigo c = S.Mundo.BuscarCasa("pepo"); if (c != null && !Q.SinReglas && V2.Dist(c.Reja, p) < 150f) return false;          // lejos de su esquina de siempre: ahí la pone el director
            esquina = Suelo(p); donde = esquina; return true;
        }
        protected override void AlOfrecer(V3 donde)
        {
            vieja = Poner("vieja_en_bata", donde.XZ, S.Azar.Entre(0f, Mate.DosPI)); if (vieja == null) { Cerrar(EstadoQuest.Dejada, ""); return; } vieja.Vida = vieja.VidaMax = 999f;
            dijo = enMini = tibio = silencio = pepoVino = pepoSeFue = false; ruidos = quedaron = 0; Chanclazos = 0; tLuz = tRecarga = tDice = 0f; conChancla = conPan = pepo = null; chancla = null; panadero = null; vuelos.Clear();
            tGancho = Tecla(vieja.Pos, 3f, 0f, m => dijo && Etapa == EstadoQuest.Ofrecida ? "Escuchar a la Vieja del Pepo" : null, Empezar, 3); tGancho.Sigue = vieja.Id; Toca("Una señora en bata grita en la esquina", donde);
        }
        protected override void Esperar(float dt)
        {
            if (vieja == null) return; Chanclear(dt); Monito c = JugadorCerca(vieja.Pos, 30f); if (c == null) return; Mirar(vieja, c.Pos);
            if (!dijo) { dijo = true; S.Decir(vieja, "¿Dónde está el Pepo? ¡PEPO! ¿Ustedes andan con el Pepo?"); S.Sonido("grito", vieja.Pos, 0.6f, 30f); S.Toast(c, "La Vieja del Pepo salió en bata a buscarlo. E para escucharla (caminando)", 1); Toca("La Vieja del Pepo salió a buscarlo: escúchala. No corras cerca", vieja.Pos); }
            else Charla(vieja, Retos, ref tDice, dt, 8f);
        }

        // ---------- chanclazos ----------
        /// <summary>Al que corre cerca le llega una chancla. La chancla va, pega y vuelve sola a su mano.</summary>
        void Chanclear(float dt)
        {
            for (int i = vuelos.Count - 1; i >= 0; i--) Volar(vuelos[i], i, dt);
            if ((tRecarga -= dt) > 0f || vuelos.Count > 0) return; Monito b = null; float md = Patio;
            foreach (Monito m in S.Monitos) if (!m.Fantasma && m.EnPie && AyudaOla2.Afuera(m) && m.Mov.Vel.XZ.Largo > Reglas.Caminar * 1.3f) { float d = V3.Dist(m.Pos, vieja.Pos) - (m.Ficha.Id == "pepo" ? 6f : 0f); if (d < md) { md = d; b = m; } }
            if (b != null) Lanzar(b);
        }
        void Lanzar(Monito b)
        {
            tRecarga = Recarga; Mirar(vieja, b.Pos); float t = V3.Dist(b.Pos, vieja.Pos) / VelChancla; V2 a = b.Pos.XZ + b.Mov.Vel.XZ * (t * 0.7f), dir = (a - vieja.Mov.Pos.XZ).Normal; if (dir.Largo2 < 0.5f) dir = Mate.Dir(vieja.Mov.Rumbo);
            Objeto o = Dejar(TipoObjeto.Proyectil, vieja.Pos + (dir * 0.6f).Con(1.25f), "chancla"); o.Rumbo = Mate.Rumbo(dir); vuelos.Add(new Vuelo { O = o, A = b, Dir = dir }); S.Sonido("chancleta", o.Pos, 1f, 30f);
            S.DecirUna(vieja, b.Ficha.Id == "pepo" ? AlPepo : AlCorrer);
        }
        void Volar(Vuelo v, int i, float dt)
        {
            Objeto o = v.O; v.T += dt; o.Rumbo = Mate.Angulo(o.Rumbo + 18f * dt); if (o.Borrar) { vuelos.RemoveAt(i); return; }
            if (!v.Vuelve)
            {
                o.Pos = o.Pos + (v.Dir * (VelChancla * dt)).Con(0f); Monito m = v.A;
                if (m.EnPie && !m.Fantasma && V3.Dist(o.Pos, m.Pos + new V3(0, 1f, 0)) < 1.3f) { Pegar(m, v.Dir); v.Vuelve = true; } else if (v.T * VelChancla > Patio + 3f) v.Vuelve = true; return;
            }
            V3 h = vieja.Pos + new V3(0, 1.25f, 0) - o.Pos; float l = h.Largo; if (l < 0.9f || v.T > 4f) { o.Borrar = true; vuelos.RemoveAt(i); return; } o.Pos = o.Pos + h * (Math.Min(l, VelChancla * dt) / l);
        }
        void Pegar(Monito m, V2 dir)
        {
            Chanclazos++; S.Danar(m, vieja, Dano, "un chancletazo de la Vieja del Pepo"); S.Sonido("golpe", m.Pos, 0.7f, 20f); S.Visual("estrellas", m.Pos + new V3(0, 1.8f, 0), 1f, m.Id);
            if (!m.Llego && m.EnPie) { S.Empujar(m, (dir * 4f).Con(1.5f)); S.Aturdir(m, 0.4f); } if (m.Jugador >= 0) S.Toast(m, m.Ficha.Id == "pepo" ? "Chanclazo. Te lo ganaste" : "Chanclazo. Con ella cerca se camina", 2);
        }

        // ---------- 1. la chancla ----------
        protected override void AlEmpezar(Monito m)
        {
            tGancho.Borrar = true; S.Decir(vieja, "Me falta una chancla. Se la tiré a un gato y el gato se la llevó. ¡Tráiganmela! Caminando");
            V2 p; if (!Sitio(vieja.Mov.Pos.XZ, 45f, 90f, out p)) p = S.Mundo.Caminable(vieja.Mov.Pos.XZ + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 25f);
            chancla = Dejar(TipoObjeto.Item, Suelo(p) + new V3(0, 0.05f, 0), "chancla"); chancla.Marcar(Marca.Brillo, true); Objeto o = chancla;
            Tecla(o.Pos, 2.2f, 0f, x => !o.Borrar && Paso == 0 && conChancla == null ? "Recoger la chancla de la Vieja" : null, x => { if (o.Borrar || conChancla != null) return; o.Borrar = true; conChancla = x; Meter(x); S.Toast(x, "Tienes la chancla. Llévasela caminando", 1); Toca("Llévale la chancla a la Vieja. Caminando, que corriendo te llega la otra", vieja.Pos); }, 4);
            Tecla(vieja.Pos, 2.8f, 0f, x => Paso == 0 && (x == conChancla || x.TieneItem("chancla")) ? "Devolverle la chancla" : null, Devolver, 3).Sigue = vieja.Id;
            Toca("A la Vieja le falta una chancla: está por ahí (brilla)", chancla.Pos); Guino("maluk", vieja.Pos, 10f, "Buenas, colega. Entre sapos nos respetamos");
        }
        void Devolver(Monito m)
        {
            if (Paso != 0) return; int k = m.CasillaDe("chancla"); if (k >= 0) Sacarle(m, k); else if (m != conChancla) return; Meter(m); conChancla = null;
            S.Decir(vieja, "¡Mi chancla! Ahora tengo dos. Pórtense bien, que ahora tengo dos"); S.Sonido("chancleta", vieja.Pos, 0.6f, 15f); Premiar(m, vieja, "vida:20+item:cafe"); Avanzar("La Vieja tiene sus dos chanclas"); Interrogar();
        }

        // ---------- 2. ¿y el Pepo? ----------
        void Interrogar()
        {
            pepo = Amigo("pepo"); S.Decir(vieja, pepo != null ? "Ya. Ahora, ¿y el Pepo? Lo vi con ustedes. Tráiganmelo" : "Ya. Ahora me van a contestar. ¿Y el Pepo?");
            if (pepo != null) { Toca("La Vieja quiere ver al Pepo: que venga (le toca reto), o contéstenle ustedes", vieja.Pos); S.Decir(pepo, "fact. me van a retar"); }
            else Toca("La Vieja te va a interrogar: contéstale bien", vieja.Pos);
            Tecla(vieja.Pos, 2.8f, 0f, x => Paso == 1 && !enMini && x.Ficha.Id != "pepo" ? "Contestarle a la Vieja (¿y el Pepo?)" : null, Contestar, 3).Sigue = vieja.Id;
        }
        void Contestar(Monito m)
        {
            if (Paso != 1 || enMini) return; Meter(m); List<Minis.Pregunta> l = new List<Minis.Pregunta>(Preguntas); S.Azar.Barajar(l); l.RemoveRange(3, l.Count - 3); l.Insert(S.Azar.Entre(1, 3), Comieron);
            JuegoMini j = Minis.Preguntas("¿Y el Pepo?", 4f, 0f, "", l, S.Azar); S.Decir(vieja, "Mírame a los ojos");
            enMini = Q.Minis.Abrir(m, new PedidoMini { Juego = j, Base = 0.1f }, (q, pts) =>
            {
                enMini = false; if (Paso != 1 || Etapa != EstadoQuest.Activa) return; float r = MinisParadas.Resultado(j, pts); if (r < 0f) return;
                if (r >= 0.5f) { S.Decir(vieja, r >= 1f ? "Ya. Les creo. La mitad" : "Mmm. Les creo un cuarto. Igual"); Premiar(q, vieja, r >= 1f ? "vida:15" : "vida:5"); Avanzar("La Vieja les creyó (la mitad)"); Pan(); return; }
                S.Decir(vieja, "¡Mentiroso! Igual que el Pepo"); tRecarga = 0f; Lanzar(q); S.Toast(q, "No te creyó. Inténtalo otra vez, pero mejor", 2);
            });
            if (!enMini) S.Toast(m, "Ahora no se puede: termina lo que estás haciendo", 2);
        }
        /// <summary>El Pepo llegó donde ella: chanclazo, reto y alivio.</summary>
        void LlegoElPepo()
        {
            pepoVino = true; Meter(pepo); tRecarga = 0f; Lanzar(pepo); S.Decir(vieja, "¡PEPO! ¿Y esta es la hora? ¿Por qué no contestabai? Ya. Estás vivo. Eso es lo importante. Igual te toca");
            S.Decir(pepo, S.Azar.Prob(0.5f) ? "según yo sí contesté" : "pta. los quiero igual"); Premiar(pepo, vieja, "vida:20"); Avanzar("Apareció el Pepo. Le llegó"); Pan();
        }

        // ---------- 3. el pan ----------
        void Pan()
        {
            S.Decir(vieja, "Ya que andan despiertos, hagan algo útil: tráiganme pan pal desayuno. Marraqueta. No esa cosa de molde"); V2 p; bool hay = false;
            for (int i = 0; i < 4 && !hay && HayCupo(); i++) if (Sitio(vieja.Mov.Pos.XZ, i < 2 ? 90f : 45f, i < 2 ? 160f : 90f, out p)) { panadero = Poner("panadero", p, S.Azar.Entre(0f, Mate.DosPI)); hay = panadero != null; }
            if (!hay) { S.Decir(vieja, "Ah, no. Tenía pan en el bolsillo de la bata. ¿Quién me trajo hasta aquí?"); Avanzar("La Vieja tenía pan en la bata"); Shh(); return; }
            panadero.Vida = panadero.VidaMax = 999f; S.Decir(panadero, "¡Marraquetas calientes! La primera es mía. La segunda también");
            Tecla(panadero.Pos, 2.8f, 0f, x => Paso == 2 && conPan == null && x.Plata >= 1 ? "Comprarle marraquetas al panadero (1 luca)" : null, x => { if (conPan != null || !S.Pagar(x, 1)) return; Tener(x, "Marraquetas, una luca. Calientitas"); }, 2).Sigue = panadero.Id;
            Tecla(panadero.Pos, 2.8f, 3f, x => Paso == 2 && conPan == null ? "Ayudarle a cargar el saco (y le regala unas)" : null, x => { if (conPan != null) return; S.Decir(panadero, "Gracias, mijo. Tome, pa la señora de la bata"); Tener(x, "El panadero te regaló marraquetas"); }, 1).Sigue = panadero.Id;
            Toca("Busca al panadero de las cinco: marraquetas calientitas", panadero.Pos);
        }
        void Tener(Monito m, string porQue)
        {
            conPan = m; Meter(m); tibio = true; tPan = Tibio; Reloj = Tibio; S.Sonido("compra", m.Pos, 0.6f, 15f); S.Visual("vapor", m.Pos + new V3(0, 1.2f, 0), 1f, m.Id); S.Toast(-1, porQue + ". Llévaselas a la Vieja antes de que se enfríen", 1);
            Toca("Llévale las marraquetas a la Vieja antes de que se enfríen. Cerca de ella, caminando", vieja.Pos);
            Tecla(vieja.Pos, 2.8f, 0f, x => Paso == 2 && x == conPan ? "Darle las marraquetas" + (tPan > 0f ? " (calientitas)" : "") : null, Entregar, 3).Sigue = vieja.Id;
        }
        void Entregar(Monito m)
        {
            if (Paso != 2 || m != conPan) return; Meter(m); tibio = tPan > 0f; Reloj = 0f;
            if (tibio) { S.Decir(vieja, "¡Calientitas! Así se hace. Ve que cuando quieren pueden"); Premiar(m, vieja, "vida:25+pila"); } else { S.Decir(vieja, "Frías. Igual sirven. Igual les toca reto"); Premiar(m, vieja, "vida:10"); }
            if (panadero != null) { panadero.Caduca = 6f; } Avanzar(tibio ? "Llegaron calientitas" : "Llegaron frías, pero llegaron"); Shh();
        }

        // ---------- 4. shhh ----------
        void Shh()
        {
            silencio = false; tShh = Silencio; Reloj = Silencio; ruidos = 0; V2 f = Mate.Dir(vieja.Mov.Rumbo); Dejar(TipoObjeto.Mesa, Suelo(vieja.Mov.Pos.XZ + f * 1.8f));
            S.Decir(vieja, "Shhh. Voy a poner la mesa. Que nadie corra, ni grite, ni pelee: la cuadra entera está durmiendo"); Toca("¡Shhh! " + (int)Silencio + " segundos sin correr, gritar ni pelear cerca de la Vieja", vieja.Pos); Guino("tala", vieja.Pos, 12f, "¿Y si me quedo aquí parado?");
        }
        /// <summary>¿Alguien anda haciendo ruido cerca? Correr, pegar o gritar. Las personas reinician la cuenta; a la máquina igual le llega la chancla.</summary>
        Monito Ruidoso()
        {
            foreach (Monito m in S.Monitos) if (Persona(m) && m.EnPie && AyudaOla2.Afuera(m) && V3.Dist(m.Pos, vieja.Pos) < RadioShh && (m.Mov.Vel.XZ.Largo > Reglas.Caminar * 1.3f || m.Apreto(Boton.Golpe) || m.Apreto(Boton.Poder))) return m;
            return null;
        }
        void Callados(float dt)
        {
            if (silencio) return; tShh -= dt; Reloj = Math.Max(0f, tShh); Monito r = Ruidoso();
            if (r != null && tShh < Silencio - 0.5f)
            {
                ruidos++; tShh = Silencio; Reloj = Silencio; V2 c = vieja.Mov.Pos.XZ + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * S.Azar.Entre(10f, 22f); S.Visual("luz", Suelo(c) + new V3(0, 3.5f, 0), 6f); S.Sonido("perro", Suelo(c), 0.6f, 40f);
                if (ruidos >= Ruidos) { S.Decir(vieja, "Ya. Da lo mismo. Ya despertaron a todos. Siéntense"); Servir(false); return; }
                S.Decir(vieja, "¡SHHH! Se prendió la luz del vecino. Otra vez desde cero"); S.Toast(-1, "Se prendió la luz de un vecino: " + (int)Silencio + " segundos más de silencio (" + ruidos + " de " + Ruidos + ")", 2);
            }
            if (tShh <= 0f) Servir(true);
        }
        void Servir(bool callados)
        {
            silencio = true; Reloj = 0f; V2 f = Mate.Dir(vieja.Mov.Rumbo); V3 mesa = Suelo(vieja.Mov.Pos.XZ + f * 1.8f); S.Visual("vapor", mesa + new V3(0, 1f, 0), 2f); int n = 0;
            foreach (Monito m in S.Monitos) if (!m.Fantasma && m.EnPie && V3.Dist(m.Pos, vieja.Pos) < 22f) { Meter(m); S.Curar(m, callados ? 30f : 15f); S.Parada(m, "desayuno_vieja"); if (callados && n++ < 4) { Objeto o = S.CrearObjeto(TipoObjeto.Item, mesa + new V3(S.Azar.Entre(-0.5f, 0.5f), 0.85f, S.Azar.Entre(-0.3f, 0.3f)), 120f, 0, n % 2 == 0 ? "cafe" : "pan_con_queso"); o.Marcar(Marca.Brillo, true); } }
            S.Decir(vieja, callados ? "Ya. A tomar desayuno. Pan con palta, café, y después reto" : "Desayuno igual hay. Reto también. Doble"); Avanzar(callados ? "La cuadra sigue durmiendo: hay desayuno" : "Despertó la cuadra, pero hay desayuno"); Quedarse();
        }

        // ---------- 5. ¿se quedan? ----------
        void Quedarse()
        {
            tAdios = Desayuno; Reloj = Desayuno; S.Decir(vieja, "¿Y se van a ir así? Pa dentro. Hay sillón, frazada y desayuno. Y mañana, reto");
            Toca("Los que tengan sueño se pueden quedar donde la Vieja (desayuno con reto)" + (pepo != null ? ". Al Pepo se lo lleva a la casa" : ""), vieja.Pos);
            Tecla(vieja.Pos, 3f, 1.2f, x => Paso == 4 ? x.Ficha.Id == "pepo" ? "Irse a la casa con la Vieja (con reto)" : "Quedarse donde la Vieja del Pepo" : null, Acostar, 3).Sigue = vieja.Id;
        }
        void Acostar(Monito m)
        {
            if (Paso != 4) return; bool esPepo = m.Ficha.Id == "pepo"; CasaAmigo c = esPepo ? S.Mundo.BuscarCasa("pepo") : null;
            if (!Dormir(m, esPepo && c != null ? "casa:" + c.Id : "desayuno", esPepo ? "La Vieja se llevó al Pepo a la casa" : "Te quedaste donde la Vieja del Pepo", esPepo ? "Con chanclazos, pero llegó" : "Mañana hay desayuno. Y reto")) return;
            Meter(m); quedaron++; S.Decir(vieja, esPepo ? "Vamos, Pepo. Camina. Mañana hablamos" : "Sin zapatos en el sillón. Buenas noches, mijo"); if (!esPepo || pepoSeFue) return;
            pepoSeFue = true; tAdios = Math.Min(tAdios, 8f); S.Toast(-1, "La Vieja se lleva al Pepo a la casa. Los que quieran quedarse, ahora", 1);          // se va con él: a los demás les quedan 8 s
        }

        // ---------- cada tick ----------
        protected override void Jugar(float dt)
        {
            if (vieja == null || vieja.Borrar || S.Buscar(vieja.Id) != vieja) { Cerrar(EstadoQuest.Dejada, "La Vieja del Pepo se fue a acostar"); return; }
            Chanclear(dt); Echar();
            Monito c = JugadorCerca(vieja.Pos, 14f); if (c != null && vuelos.Count == 0) Mirar(vieja, c.Pos); if (Paso != 3) Charla(vieja, Retos, ref tDice, dt, 12f);
            Tala(dt);
            switch (Paso)
            {
                case 0:
                    if (S.Tick % 30 == 0) { if (conChancla == null) foreach (Monito m in S.Monitos) if (!m.Fantasma && m.EnPie && m.TieneItem("chancla")) conChancla = m; if (conChancla != null && (conChancla.Llego || !conChancla.Vivo)) conChancla = null; Ir(conChancla != null || chancla == null || chancla.Borrar ? vieja.Pos : chancla.Pos); }
                    if (S.Tick % 75 == 0) Antojo(vieja, "chancla", 0f, 3f); break;
                case 1: if (pepo != null && S.Tick % 15 == 0) { if (pepo.Llego || pepo.Fantasma) pepo = null; else { Ir(vieja.Pos); if (pepo.EnPie && V3.Dist(pepo.Pos, vieja.Pos) < 5f) LlegoElPepo(); } } break;
                case 2:
                    if (conPan != null) { tPan -= dt; Reloj = Math.Max(0f, tPan); if (tibio && tPan <= 0f) { tibio = false; S.Toast(-1, "Se enfriaron las marraquetas. Igual sirven", 0); } if (conPan.Llego || !conPan.Vivo || conPan.Fantasma) { Monito o = JugadorCerca(conPan.Pos, 60f); S.Toast(-1, conPan.Ficha.Nombre + " se quedó con el pan" + (o != null ? ": lo tiene " + o.Ficha.Nombre : ""), 0); conPan = o; if (o != null) Meter(o); } if (S.Tick % 30 == 0) Ir(vieja.Pos); }
                    else if (S.Tick % 30 == 0 && panadero != null && !panadero.Borrar) Ir(panadero.Pos); if (S.Tick % 75 == 0) Antojo(vieja, "pan_con_queso", 0f, 3f); break;
                case 3: Callados(dt); break;
                case 4: tAdios -= dt; Reloj = Math.Max(0f, tAdios); if (tAdios <= 0f || S.Tick % 30 == 0 && !GenteCerca(vieja.Pos, 45f) && quedaron > 0) { S.Decir(vieja, "Me voy a acostar. Pero con un ojo abierto"); Cerrar(EstadoQuest.Lista, quedaron > 0 ? "Son las cuatro de la mañana: hay desayuno con reto" : "Son las cuatro de la mañana: la Vieja se fue a acostar"); } break;
            }
        }
        /// <summary>"Tala, córrete." "No." Una vez por quest, si Tala se le pone al lado.</summary>
        void Tala(float dt)
        {
            if (tLuz > 0f) { if ((tLuz -= dt) <= 0f) { tLuz = -1f; Guino("tala", vieja.Pos, 12f, "No.", "tala_no"); } return; }
            if (tLuz < -0.5f || S.Tick % 30 != 7) return; Monito t = Amigo("tala"); if (t == null || !t.EnPie || V3.Dist(t.Pos, vieja.Pos) > 6f) return; tLuz = 1.6f; S.Decir(vieja, "Tala, córrete");
        }
        /// <summary>Es una sola: si aparece otra Vieja cerca (la de la esquina, la del timbre), esa se va.</summary>
        void Echar() { if (S.Tick % 15 != 3) return; foreach (Npc n in S.Npcs) if (!n.Borrar && n != vieja && n.Dueno == 0 && n.Ficha.Id == "vieja_en_bata" && V3.Dist(n.Pos, vieja.Pos) < 160f) { S.Visual("humo", n.Pos, 1f, n.Id); n.Borrar = true; } }
        internal override void Golpe(Monito m, Cuerpo a)
        {
            if (a == vieja && vieja != null) { S.Decir(vieja, "¿Me empujaste? ¿A MÍ? ¡A una señora en bata!"); tRecarga = 0f; if (vuelos.Count == 0) Lanzar(m); return; }
            if (a == panadero && panadero != null) S.Decir(panadero, "¡Oiga! ¡El pan no tiene la culpa!");
        }
        protected override void AlCerrar(EstadoQuest fin) { vuelos.Clear(); enMini = false; }
    }
}
