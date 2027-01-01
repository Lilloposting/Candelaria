using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// ¿Y la hielera? (COLA punto 2: la quest de los del COBS). La patota perdió la hielera, "la capitana", y sin hielera no hay tercer tiempo. Se la llevó el ocho: el Funado.
    /// 1 el scrum de entrada (o el fondo blanco, si eres de backs) · 2 ¿y el ocho?: el Funado está sentado arriba de la hielera; se le escucha su versión, se le alumbra con la linterna o se le empuja
    /// · 3 la capitana: se carga entre dos (solo, a 60%) hasta el asado, que queda en otra cuadra · 4 el grito: nadie se lo sabe entero (minijuego de memoria) · 5 la escolta: te acompañan botando a lo que se acerque.
    /// Rivales de broma, todos inventados: al final es abrazo. Si al Funado le escucharon su versión, viene a pedir disculpas y le hacen un pasillo.
    /// </summary>
    public sealed class QuestCobs : Quest
    {
        public const float Escolta = 50f, EscoltaPrato = 70f, Solo = 0.6f, Ayuda = 3.4f, Funa = 10f, Asado = 9f, Linterna = 8f;
        public const int Patota = 3;
        static readonly string[] FPatota = { "Sin hielera no hay tercer tiempo", "Era la capitana", "Perdimos por cuarenta, pero ganamos el tercer tiempo", "El árbitro era del CDA, siempre es del CDA", "¿Alguien ha visto al ocho?", "Eso no fue knock on y lo voy a discutir hasta que amanezca" };
        static readonly string[] Palabras = { "¡Barro!", "¡Hielera!", "¡Tercer tiempo!", "¡Scrum!", "¡Asado!", "¡Line!" };

        readonly Npc[] patota = new Npc[Patota]; Npc funado; Objeto hielera; Monito foco, carga, dueno; V2 asado, enMesa; bool dijo, perdonado, viene, huye, solo, pasillo; int empujones; float tDice, tEscolta, tGolpe, tHuye;
        readonly HashSet<Monito> jugando = new HashSet<Monito>(); Interactuable tGancho;

        public Npc[] Gente { get { return patota; } }
        public Npc Funado { get { return funado; } }
        public Objeto Hielera { get { return hielera; } }
        public Monito Carga { get { return carga; } }
        public V2 DondeAsado { get { return asado; } }
        public bool Perdonado { get { return perdonado; } }
        public float QuedaEscolta { get { return tEscolta; } }

        public QuestCobs() : base("cobs", "¿Y la hielera?", "El scrum de entrada", "¿Y el ocho?", "La capitana", "El grito", "La escolta") { }

        // ---------- el gancho ----------
        public override bool Buscar(out V3 donde)
        {
            donde = default(V3); if (Anda("funado_cobs") || !HayCupo(Patota)) return false; foco = null; int n = 0;
            foreach (Monito m in S.Monitos) if (Persona(m) && AyudaOla2.Libre(m) && AyudaOla2.Afuera(m) && Q.LejosDeLaDisco(m.Pos.XZ) && S.Azar.Prob(1f / ++n)) foco = m;
            if (foco == null) return false; V2 p; if (!Sitio(foco.Pos.XZ, 20f, 36f, out p) || Anda("del_cobs", Suelo(p), 150f)) return false; donde = Suelo(p); return true;          // si anda el encuentro del COBS cerca, no sale otra patota
        }
        protected override void AlOfrecer(V3 donde)
        {
            V2 d = (foco != null ? foco.Pos.XZ - donde.XZ : new V2(1, 0)).Normal; if (d.Largo2 < 0.5f) d = new V2(1, 0); float r = Mate.Rumbo(d);
            for (int i = 0; i < Patota; i++) { patota[i] = Poner("del_cobs", donde.XZ + d.Derecha * ((i - 1) * 1.4f), r); if (patota[i] != null) patota[i].Vida = patota[i].VidaMax = 999f; }
            if (patota[0] == null) { Cerrar(EstadoQuest.Dejada, ""); return; } dijo = perdonado = viene = huye = solo = pasillo = false; empujones = 0; carga = dueno = null; funado = null; hielera = null; jugando.Clear();
            tGancho = Tecla(patota[0].Pos, 3f, 0f, m => dijo && Etapa == EstadoQuest.Ofrecida ? "Preguntarles qué pasa" : null, Empezar, 3); tGancho.Sigue = patota[0].Id; Toca("Una patota de rugbistas busca algo", donde);
        }
        protected override void Esperar(float dt)
        {
            if (patota[0] == null) return; Monito c = JugadorCerca(patota[0].Pos, 26f); if (c == null) return; foreach (Npc n in patota) if (n != null) Mirar(n, c.Pos);
            if (!dijo) { dijo = true; S.Decir(patota[0], "¿Y la hielera? ¿Alguien ha visto la hielera?"); if (patota[1] != null) S.Decir(patota[1], "Era la capitana"); S.Toast(c, "Los del COBS perdieron algo. E para preguntarles", 1); Toca("Los del COBS perdieron la hielera: pregúntales", patota[0].Pos); }
            else Charla(patota[S.Azar.Entre(0, Patota)] ?? patota[0], FPatota, ref tDice, dt, 7f);
        }
        Npc Capitan { get { foreach (Npc n in patota) if (n != null && !n.Borrar) return n; return null; } }
        void Di(string frase) { Npc c = Capitan; if (c != null) S.Decir(c, frase); }

        // ---------- 1. el scrum de entrada ----------
        protected override void AlEmpezar(Monito m)
        {
            tGancho.Borrar = true; Di("Te ayudamos si eres de confianza. Primero un scrum. O un fondo blanco, si eres de backs");
            Toca("Gánate la confianza del COBS: un scrum o un fondo blanco", patota[0].Pos);
            Tecla(patota[0].Pos, 2.8f, 0f, x => Paso == 0 && !jugando.Contains(x) ? "Scrum contra el COBS" : null, x => Retar(x, true), 3).Sigue = patota[0].Id;
            Npc b = patota[1] ?? patota[0]; Tecla(b.Pos, 2.4f, 0f, x => Paso == 0 && !jugando.Contains(x) ? "Fondo blanco contra el COBS" : null, x => Retar(x, false), 3).Sigue = b.Id;
            if (!Guino("prato", patota[0].Pos, 14f, "¿Scrum? Yo juego de lo que sea")) Guino("pablo", patota[0].Pos, 14f, "Yo hago gimnasio. Siabe");
        }
        void Retar(Monito m, bool scrum)
        {
            if (Paso != 0 || jugando.Contains(m)) return; Meter(m); JuegoMini j;
            if (scrum) { int n = 0; foreach (Monito o in S.Monitos) if (o != m && !o.Fantasma && o.EnPie && V3.Dist(o.Pos, m.Pos) < 4f) n++; float f = 1f + 0.25f * Math.Min(3, n) + (m.Ficha.Id == "prato" ? 0.5f : m.Ficha.Id == "pablo" ? 0.25f : 0f); j = Minis.Scrum(f, "del_cobs"); Di("¡Agáchense... toquen... YA!"); S.Sonido("silbato", m.Pos, 0.6f, 30f); }
            else { j = Minis.FondoBlanco(0.3f, "del_cobs"); Di("Fondo blanco, sin respirar"); Guino("beals", m.Pos, 10f, "¿Se va a tomar eso?"); }
            JuegoMini juego = j; if (!Q.Minis.Abrir(m, new PedidoMini { Juego = juego, Base = 0.1f }, (q, pts) => Resultado(q, juego, pts))) { S.Toast(m, "Ahora no se puede: termina lo que estás haciendo", 2); return; } jugando.Add(m);
        }
        void Resultado(Monito q, JuegoMini j, float pts)
        {
            jugando.Remove(q); if (Paso != 0 || Etapa != EstadoQuest.Activa) return; float r = MinisParadas.Resultado(j, pts); if (r < 0f) return; bool fb = j.Tipo == "fondo_blanco"; if (fb) S.Tomar(q, 12f, "jarra");
            if (r >= 1f) { Di(fb ? "¡FONDO BLANCO! Este es de los nuestros" : "Buen scrum, perro. Eres de confianza"); Premiar(q, Capitan, fb ? "item:chela+pila" : "vida:15+pila"); S.Visual("confeti", q.Pos + new V3(0, 1.8f, 0), 2f, q.Id); Avanzar("El COBS confía en " + q.Ficha.Nombre); Ocho(); return; }
            if (r >= 0.5f) { S.Curar(q, 10f); S.Visual("corazones", q.Pos + new V3(0, 1.8f, 0), 1.5f, q.Id); Di("Empate y abrazo colectivo. Sirve"); Avanzar("Empate y abrazo colectivo"); Ocho(); return; }
            Di(fb ? "Se le cayó la mitad. Otra" : "Perdiste. Bien jugado igual. Otra"); S.Danar(q, null, 8f, "un scrum del COBS"); V2 d = (q.Pos.XZ - Capitan.Mov.Pos.XZ).Normal; if (q.EnPie) S.Flop(q, (d * 4f).Con(2f), 1.4f); S.Toast(q, "Te taclearon con cariño. Inténtalo de nuevo", 2);
        }

        // ---------- 2. ¿y el ocho? ----------
        void Ocho()
        {
            Di("La hielera la tenía el ocho. El ocho se fue. Está funado, pero la hielera no"); V2 c = Capitan.Mov.Pos.XZ, p; bool hay = false;
            for (int i = 0; i < 4 && !hay && HayCupo(); i++) if (Sitio(c, i < 2 ? 80f : 45f, i < 2 ? 140f : 90f, out p)) { funado = Poner("funado_cobs", p, S.Azar.Entre(0f, Mate.DosPI)); hay = funado != null; if (hay) { hielera = Dejar(TipoObjeto.Utileria, Suelo(p + Mate.Dir(funado.Mov.Rumbo) * 1.4f), "", (byte)Utileria.Congelador); hielera.Marcar(Marca.Brillo, true); } }
            if (!hay) { Di("Ah, no. La hielera estaba aquí atrás. ¿Quién la escondió?"); V2 q = S.Mundo.Caminable(c + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 12f); hielera = Dejar(TipoObjeto.Utileria, Suelo(q), "", (byte)Utileria.Congelador); hielera.Marcar(Marca.Brillo, true); Avanzar("La hielera estaba atrás de un auto"); Capitana(); return; }
            funado.Vida = funado.VidaMax = 999f; S.Decir(funado, "Me sacaron todo de contexto"); Toca("El ocho, el Funado, está sentado arriba de la hielera", funado.Pos);
            Npc f = funado; Tecla(f.Pos, 2.6f, Funa, x => Paso == 1 && funado == f && !huye ? "Escucharle su versión (" + (int)Funa + " s)" : null, Escuchar, 3).Sigue = f.Id;
        }
        void Escuchar(Monito m)
        {
            if (Paso != 1 || funado == null) return; Meter(m); perdonado = viene = true; S.Decir(funado, "Gracias. Nadie me había dejado terminar. Llévense la hielera. ¿Me acompañan? Quiero pedir disculpas. En persona, no en historia");
            Premiar(m, funado, "vida:20"); Avanzar(m.Ficha.Nombre + " le escuchó su versión al Funado"); Capitana();
        }
        /// <summary>Lo alumbraron con la linterna: cree que lo están grabando, se tapa la cara y arranca. La hielera queda.</summary>
        void Alumbrado(Monito m) { Meter(m); huye = true; tHuye = 12f; S.Decir(funado, "¿ME ESTÁS GRABANDO? ¡No me grabí, wn!"); funado.Poner("susto", 6f); Avanzar("El Funado se fue tapándose la cara"); Capitana(); }
        internal override void Golpe(Monito m, Cuerpo a)
        {
            if (a == funado && funado != null && Paso == 1 && !huye)
            {
                Meter(m); if (++empujones == 1) { S.Decir(funado, "¡Partido es partido!"); S.Danar(m, null, 8f, "un tackle del Funado"); V2 d = (m.Pos.XZ - funado.Mov.Pos.XZ).Normal; if (m.EnPie) S.Flop(m, (d * 6f).Con(2.5f), 1.4f); S.Sonido("golpe", m.Pos, 0.8f, 25f); return; }
                S.Decir(funado, "¡Ya, ya! Quédensela. Voy a hacer un comunicado"); huye = true; tHuye = 10f; Avanzar("El Funado soltó la hielera"); Capitana(); return;
            }
            Npc n = a as Npc; if (n != null && Array.IndexOf(patota, n) >= 0) S.Decir(n, "Esto se queda en la cancha. Igual: ¡auch!");
        }

        // ---------- 3. la capitana ----------
        void Capitana()
        {
            V2 de = hielera != null ? hielera.Pos.XZ : Capitan.Mov.Pos.XZ, p; asado = S.Mundo.Caminable(Capitan.Mov.Pos.XZ);
            for (int i = 0; i < 4; i++) if (Sitio(de, 80f, 140f, out p) && V2.Dist(p, Capitan.Mov.Pos.XZ) > 40f) { asado = p; break; }
            for (int i = 0; i < Patota; i++) if (patota[i] != null && !patota[i].Borrar) { S.Mandar(patota[i], asado + Mate.Dir(i * 2.1f) * 2.2f); }
            enMesa = S.Mundo.Caminable(asado + new V2(1.5f, 1.5f)); Dejar(TipoObjeto.Utileria, Suelo(asado + new V2(-2f, 1f)), "", (byte)Utileria.Parlante); Dejar(TipoObjeto.Utileria, Suelo(asado + new V2(2.2f, -1.2f)), "", (byte)Utileria.Banca);
            Toca("Lleven la capitana (la hielera) al asado del COBS. Se carga entre dos", Suelo(asado));
            Objeto h = hielera; Tecla(h.Pos, 2.4f, 0.6f, x => Paso != 2 ? null : carga == null ? "Cargar la hielera (la capitana)" : x == carga ? "Dejar la capitana en el suelo" : null, x => { if (x == carga) Soltar(); else Cargar(x); }, 4).Sigue = h.Id;
            if (perdonado) Toast("El Funado los acompaña al asado: quiere pedir disculpas");
        }
        void Toast(string t) { S.Toast(-1, t, 0); }
        void Cargar(Monito m)
        {
            if (Paso != 2 || carga != null || !AyudaOla2.Libre(m)) return; Meter(m); carga = m; solo = false; S.Sonido("golpe", m.Pos, 0.5f, 12f);
            if (m.Jugador >= 0) S.Toast(m, "Pesa. Entre dos se carga más rápido: que alguien te acompañe", 0); Guino("prato", m.Pos, 12f, "Pásamela, yo la llevo con un hombro");
        }
        void Llevar(float dt)
        {
            Monito m = carga; if (m == null) return;
            if (!m.EnPie || m.Fantasma || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire || m.Mini != "" || m.CargadoPor != 0) { Soltar(); return; }
            V2 f = Mate.Dir(m.Mov.Rumbo); hielera.Pos = m.Pos + (f * 0.8f).Con(0.3f); hielera.Rumbo = m.Mov.Rumbo; m.Poner("manos", 0.2f); m.EsperaGolpe = Math.Max(m.EsperaGolpe, 0.2f);
            bool ayuda = false; foreach (Monito o in S.Monitos) if (o != m && !o.Fantasma && o.EnPie && V3.Dist(o.Pos, m.Pos) < Ayuda) ayuda = true; if (!ayuda) m.Poner("lento_hielera", 0.2f, Solo);
            if (ayuda != !solo) { solo = !ayuda; if (m.Jugador >= 0) S.Toast(m, ayuda ? "Entre dos: la capitana pesa la mitad" : "Solo: la capitana pesa el doble", 0); }
            if (S.Tick % 30 == 0) Toca("Lleven la capitana al asado (" + (int)V2.Dist(m.Pos.XZ, asado) + " m). Entre dos se carga más rápido", Suelo(asado));
            if (V2.Dist(m.Pos.XZ, asado) < Asado) Entregar(m);
        }
        void Soltar() { if (carga == null) return; carga.Sacar("manos"); carga.Sacar("lento_hielera"); hielera.Pos = Suelo(carga.Pos.XZ + Mate.Dir(carga.Mov.Rumbo) * 0.9f); hielera.Rumbo = carga.Mov.Rumbo; S.Toast(-1, carga.Ficha.Nombre + " soltó la capitana. Recójanla", 0); carga = null; }
        void Entregar(Monito m)
        {
            m.Sacar("manos"); m.Sacar("lento_hielera"); carga = null; hielera.Pos = Suelo(enMesa); Di("¡LA CAPITANA! Volvió la capitana"); S.Visual("confeti", hielera.Pos + new V3(0, 1.5f, 0), 3f); S.Sonido("barra", hielera.Pos, 1f, 40f);
            Premiar(m, Capitan, "item:chela+vida:20"); foreach (Monito o in S.Monitos) if (o != m && !o.Fantasma && o.EnPie && V3.Dist(o.Pos, m.Pos) < 15f) { Meter(o); S.Curar(o, 15f); S.Parada(o, "tercer_tiempo"); } S.Parada(m, "tercer_tiempo");
            Avanzar("Volvió la capitana: hay tercer tiempo"); Grito();
        }

        // ---------- 4. el grito ----------
        void Grito()
        {
            Di("Ya, ahora el grito. Uno, dos, tres... ¿cuál era el grito?"); Toca("Nadie se sabe el grito del COBS entero. Apréndetelo y grítalo", Suelo(asado));
            Tecla(Suelo(asado), 4f, 0f, x => Paso == 3 && !jugando.Contains(x) ? "Aprenderse el grito del COBS" : null, Gritar, 3);
        }
        void Gritar(Monito m)
        {
            if (Paso != 3 || jugando.Contains(m)) return; Meter(m); List<string> l = new List<string>(Palabras); S.Azar.Barajar(l); string[] g = { l[0], l[1], l[2], "¡COBS!" };
            Minis.Pregunta[] ps =
            {
                new Minis.Pregunta("¿Cómo parte el grito?", "0", g[0], g[1], "¡Odio cobs!"),
                new Minis.Pregunta("¿Y después?", "0", g[1], g[2], "¡Bancobs!"),
                new Minis.Pregunta("¿Y antes del final?", "0", g[2], g[0], "¿Cuál era el grito?"),
                new Minis.Pregunta("¿Cómo termina?", "0", "¡COBS!", "¡CDA!", "¡Revancha el sábado!"),
            };
            JuegoMini j = Minis.Preguntas("El grito del COBS", 4f, 5f, string.Join(", ", g), ps, S.Azar); Di("Escucha bien, que lo digo una vez: " + string.Join(" ", g));
            if (!Q.Minis.Abrir(m, new PedidoMini { Juego = j, Base = 0.1f }, (q, pts) =>
            {
                jugando.Remove(q); if (Paso != 3 || Etapa != EstadoQuest.Activa) return; float r = MinisParadas.Resultado(j, pts); if (r < 0f) return;
                if (r < 0.5f) { Di("Ese no era. Otra vez, más fuerte"); S.Toast(q, "Te equivocaste en el grito. Otra vez", 2); return; }
                foreach (Npc n in patota) if (n != null && !n.Borrar) S.Decir(n, string.Join(" ", g)); S.Sonido("barra", q.Pos, 1f, 50f); S.Visual("confeti", q.Pos + new V3(0, 2f, 0), 4f, q.Id);
                Premiar(q, Capitan, r >= 1f ? "pacos+poder" : "poder"); dueno = q; Avanzar(r >= 1f ? "¡Les salió el grito por primera vez en la historia del club!" : "Más o menos, pero es el mejor grito que han tenido"); Pasillo(); Escoltar();
            })) { S.Toast(m, "Ahora no se puede: termina lo que estás haciendo", 2); return; }
            jugando.Add(m);
        }
        /// <summary>Si al Funado lo escucharon y vino, la patota le hace un pasillo: está perdonado (por esta noche).</summary>
        void Pasillo()
        {
            if (!viene || funado == null || funado.Borrar || V2.Dist(funado.Mov.Pos.XZ, asado) > 20f) return; pasillo = true; Di("Ya, ocho. Te perdonamos. Hagámosle un pasillo"); S.Decir(funado, "Voy a hacer un comunicado. Uno bueno. Letra negra, fondo blanco");
            S.Visual("corazones", funado.Pos + new V3(0, 1.9f, 0), 2f, funado.Id); S.Sonido("barra", funado.Pos, 0.8f, 40f); S.Toast(-1, "Le hicieron un pasillo al Funado. Está perdonado (por esta noche)", 1);
        }

        // ---------- 5. la escolta ----------
        void Escoltar()
        {
            bool prato = Amigo("prato") != null; tEscolta = prato ? EscoltaPrato : Escolta; Reloj = tEscolta; tGolpe = 0f; Di(prato ? "Con esos hombros te escoltamos más rato" : "Ya, te escoltamos. Lo que se acerque, sale volando");
            Toca("La patota te escolta: lo que se te acerque, sale volando"); SinMarca();
        }
        void Escoltando(float dt)
        {
            tEscolta -= dt; tGolpe -= dt; Reloj = Math.Max(0f, tEscolta); Monito d = dueno;
            if (d == null || !d.EnPie || d.Fantasma) { d = dueno = JugadorCerca(Suelo(asado), 200f); if (d == null) { Cerrar(EstadoQuest.Lista, "¿Y la hielera?: lista. La patota volvió al asado"); return; } }
            if (tEscolta <= 0f) { Di("Ya, nosotros hasta aquí. ¡Revancha el sábado! Lleva hielo"); Cerrar(EstadoQuest.Lista, "¿Y la hielera?: lista"); return; }
            V2 f = Mate.Dir(d.Rumbo); SinMarca(); int k = 0;
            foreach (Npc n in patota)
            {
                if (n == null || n.Borrar) continue; V2 a = k == 2 ? d.Pos.XZ - f * 2.4f : d.Pos.XZ - f * 1.2f + f.Derecha * (k == 0 ? 1.6f : -1.6f); float l = V2.Dist(a, n.Mov.Pos.XZ); if (l > 40f) S.Mandar(n, a); Caminar(n, a, l > 4f ? 7f : 3.4f, 0.8f); k++;
            }
            if (funado != null && pasillo && !funado.Borrar) Caminar(funado, d.Pos.XZ - f * 3.6f, 3.6f, 1.2f);
            if (tGolpe > 0f) return;
            foreach (Npc n in S.Npcs) if (n.Hostil && !n.Borrar && n.Ficha.Clase != "jefa" && !(n.Mente is Quest) && !(n.Mente is Encuentro) && V3.Dist(n.Pos, d.Pos) < 6f)
            { tGolpe = 5f; S.Flop(n, ((n.Pos - d.Pos).XZ.Normal * 7f).Con(3f), 2f); S.Aturdir(n, 2f); S.Sonido("golpe", n.Pos, 1f, 30f); Di("¡Eso se queda en la cancha!"); break; }
        }

        // ---------- cada tick ----------
        protected override void Jugar(float dt)
        {
            if (Capitan == null) { Cerrar(EstadoQuest.Dejada, "Los del COBS se fueron a buscar la hielera solos"); return; }
            switch (Paso)
            {
                case 0: { Monito c = JugadorCerca(patota[0].Pos, 14f); if (c != null) foreach (Npc n in patota) if (n != null) Mirar(n, c.Pos); Charla(Capitan, FPatota, ref tDice, dt, 9f); break; }
                case 1:
                    if (funado == null || funado.Borrar) { Avanzar("La hielera quedó sola"); Capitana(); break; }
                    if (S.Tick % 90 == 0) S.DecirUna(funado, funado.Ficha.Frases); Monito j = JugadorCerca(funado.Pos, 14f); if (j != null) Mirar(funado, j.Pos);
                    foreach (Monito m in S.Monitos) if (Persona(m) && m.EnPie && m.Linterna && V3.Dist(m.Pos, funado.Pos) < Linterna && Math.Abs(Mate.DifAngulo(m.Mov.Rumbo, Mate.Rumbo(funado.Pos.XZ - m.Pos.XZ))) < 0.7f) { Alumbrado(m); break; }
                    break;
                case 2:
                    Llevar(dt); if (S.Tick % 30 == 0 && carga == null) Ir(hielera.Pos); Huir(dt);
                    if (viene && funado != null && !funado.Borrar) { Monito a = carga ?? JugadorCerca(funado.Pos, 60f); if (a != null) { if (V3.Dist(a.Pos, funado.Pos) > 35f) S.Mandar(funado, a.Pos.XZ - Mate.Dir(a.Mov.Rumbo) * 8f); Caminar(funado, a.Pos.XZ, 3.6f, 3f); } }
                    break;
                case 3: Huir(dt); if (funado != null && viene && !funado.Borrar) Caminar(funado, asado + new V2(3f, 0f), 3f, 1.5f); Charla(Capitan, FPatota, ref tDice, dt, 10f); break;
                case 4: Escoltando(dt); break;
            }
        }
        /// <summary>El Funado que arrancó: corre lejos del que lo alumbró o lo empujó y se va.</summary>
        void Huir(float dt)
        {
            if (!huye || funado == null || funado.Borrar) return; tHuye -= dt; Monito m = JugadorCerca(funado.Pos, 40f); V2 d = m != null ? (funado.Mov.Pos.XZ - m.Pos.XZ).Normal : Mate.Dir(funado.Mov.Rumbo);
            if (d.Largo2 < 0.5f) d = Mate.Dir(funado.Mov.Rumbo); Caminar(funado, funado.Mov.Pos.XZ + d * 6f, 5.6f, 0.5f); if (tHuye <= 0f) { funado.Caduca = 2f; funado = null; }
        }
        protected override void AlCerrar(EstadoQuest fin) { if (carga != null) { carga.Sacar("manos"); carga.Sacar("lento_hielera"); } carga = null; jugando.Clear(); }
    }
}
