using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Todo esto es de mi viejo (COLA punto 2: la quest del Monje). Su viejo es dueño de todo Chile y él anda con plata: hoy quiere "vivir como gente normal" y lo paga todo. Inventado: el chiste es la plata y el viejo, no la religión.
    /// 1 ¿cachai quién es mi viejo?: caminar a su lado mientras declara cada cosa de su viejo · 2 el descuento: en un local, "a la cuenta de mi viejo" · 3 llamar al viejo: prestarle el celular
    /// · 4 los otros dos: su viejo tiene tres hijos iguales; juntarlos para la foto · 5 el chofer del viejo: acompañarlo a la esquina donde lo pasan a buscar; deja la plata del Uber.
    /// Si le pegas suelta plata (como siempre) pero se acaba la quest; a los hermanos también se les cae algo. Pegarles a los tres cuenta para "El viejo se va a enterar".
    /// </summary>
    public sealed class QuestMonje : Quest
    {
        public const float Escuchar = 22f, Junto = 6f, Bateria = 15f, Hablar = 6f, Lento = 0.8f, Lado = 1.6f;
        static readonly string[] FMonje = { "¿Cachai quién es mi viejo?", "Mi viejo es muy choro, muy pero muy choro", "Mi viejo es dueño de Chile, pero de perfil bajo", "Tenemos la cordillera a medias con un tío", "Yo igual soy súper normal, ando en micro dos veces al año", "Este semáforo lo donó mi abuelo, por eso se demora", "Atroz el frío, menos mal que el sol también es nuestro", "El Mapocho lo arrendamos en verano" };
        static readonly string[] FHermano = { "¿Cachai quién es mi viejo? El mismo que el de él", "Yo soy el del medio. Somos tres. Iguales", "Estoy tasando esta vereda", "Mi viejo también es choro" };

        Npc monje; Auto auto; Monito foco, cel; Lugar local; V2 esquina; readonly List<Npc> hermanos = new List<Npc>(); readonly List<Npc> vienen = new List<Npc>(); readonly Dictionary<Npc, List<V2>> rutasH = new Dictionary<Npc, List<V2>>(); readonly Dictionary<Npc, int> iH = new Dictionary<Npc, int>(); readonly HashSet<string> dichos = new HashSet<string>();
        readonly List<V2> ruta = new List<V2>(), camino = new List<V2>(); int iRuta, iCamino; bool dijo, verdad, llego, sube; float oido, tDice, tHabla, tChofer; Interactuable tGancho;

        public Npc Monje { get { return monje; } }
        public IList<Npc> Hermanos { get { return hermanos; } }
        public Lugar ElLocal { get { return local; } }
        public Auto AutoViejo { get { return auto; } }
        public float Oido { get { return oido; } }
        public V2 Esquina { get { return esquina; } }

        public QuestMonje() : base("monje", "Todo esto es de mi viejo", "¿Cachai quién es mi viejo?", "El descuento", "Llamar al viejo", "Los otros dos", "El chofer del viejo") { }

        // ---------- el gancho ----------
        public override bool Buscar(out V3 donde)
        {
            donde = default(V3); if (!HayCupo()) return false; foco = null; int n = 0;
            foreach (Monito m in S.Monitos) if (Persona(m) && AyudaOla2.Libre(m) && AyudaOla2.Afuera(m) && Q.LejosDeLaDisco(m.Pos.XZ) && S.Azar.Prob(1f / ++n)) foco = m;
            if (foco == null) return false; V2 p; if (!Sitio(foco.Pos.XZ, 20f, 34f, out p) || Anda("el_monje", Suelo(p), 60f)) return false; donde = Suelo(p); return true;
        }
        protected override void AlOfrecer(V3 donde)
        {
            monje = Poner("el_monje", donde.XZ, S.Azar.Entre(0f, Mate.DosPI)); if (monje == null) { Cerrar(EstadoQuest.Dejada, ""); return; } monje.Vida = monje.VidaMax = 999f;
            dijo = verdad = llego = sube = false; oido = 0f; cel = null; local = null; auto = null; hermanos.Clear(); vienen.Clear(); dichos.Clear();
            tGancho = Tecla(monje.Pos, 3f, 0f, m => dijo && Etapa == EstadoQuest.Ofrecida ? "Escuchar al Monje" : null, Empezar, 3); tGancho.Sigue = monje.Id; Toca("Alguien con chaleco inflable te levanta la mano", donde);
        }
        protected override void Esperar(float dt)
        {
            if (monje == null) return; if (foco == null || !foco.EnPie || foco.Fantasma) foco = JugadorCerca(monje.Pos, 60f); if (foco == null) return; Ir(monje.Pos);
            if (V3.Dist(monje.Pos, foco.Pos) > 3f) { Caminar(monje, foco.Pos.XZ, 5f, 3f); return; } Mirar(monje, foco.Pos);
            if (!dijo) { dijo = true; S.Decir(monje, "¿Cachai quién es mi viejo? Ven, que hoy quiero vivir como gente normal. Y pago yo. O sea, mi viejo"); S.Toast(foco, "El Monje quiere vivir como gente normal (y lo paga todo). E para escucharlo", 1); Toca("El Monje quiere vivir como gente normal: escúchalo", monje.Pos); }
            else Charla(monje, FMonje, ref tDice, dt, 6f);
        }

        // ---------- 1. ¿cachai quién es mi viejo? ----------
        protected override void AlEmpezar(Monito m) { tGancho.Borrar = true; S.Decir(monje, "Ya, caminemos. Te voy a mostrar lo que es de mi viejo. O sea, todo"); Toca("Camina al lado del Monje y aguántale la conversación"); SinMarca(); S.Toast(-1, "Ojo: si le pegas al Monje suelta plata, pero se acaba la quest", 0); }
        /// <summary>Se pega al que tenga más cerca: lo frena un poco y le declara cada lugar de su viejo. Con Tala al lado, se quedan hablando los dos y nadie escucha.</summary>
        void Escucha(float dt)
        {
            Monito c = JugadorCerca(monje.Pos, 30f); if (c == null) return; V2 a = c.Pos.XZ + Mate.Dir(c.Mov.Rumbo).Derecha * Lado; if (V2.Dist(monje.Mov.Pos.XZ, a) > 0.8f) Caminar(monje, a, V3.Dist(monje.Pos, c.Pos) > 4f ? 5f : 3.4f, 0.6f); else Mirar(monje, c.Pos + (Mate.Dir(c.Mov.Rumbo) * 4f).Con(0f));
            if (V3.Dist(c.Pos, monje.Pos) < Junto) { oido += dt; Meter(c); if (V3.Dist(c.Pos, monje.Pos) < 2.4f) c.Poner("lento_monje", 0.2f, Lento); }
            if ((tDice += dt) > 3f) { tDice = 0f; Lugar l = Cerca(); if (l != null) { dichos.Add(l.Id); S.Decir(monje, S.Azar.Uno(new[] { l.Nombre + " es de mi viejo. Bueno, la mitad", l.Nombre + ": de mi viejo. Lo compró por la vista", "Ese " + l.Nombre + " lo tiene mi viejo de inversión" })); } else S.DecirUna(monje, FMonje); }
            if (S.Tick % 30 == 0) { Toca("Aguántale la conversación al Monje: " + (int)Math.Max(0f, Escuchar - oido) + " s más"); SinMarca(); }
            Monito t = Amigo("tala"); if (t != null && t.EnPie && V3.Dist(t.Pos, monje.Pos) < 4f) { S.Decir(t, "Deja preguntar... ¿y tu viejo tiene Cálculo 3?"); S.Decir(monje, "¿Cálculo qué? Mi viejo tiene el cálculo entero"); S.Toast(-1, "Tala y el Monje se quedaron hablando los dos. Nadie escuchó a nadie", 1); Meter(t); oido = Escuchar; }
            if (oido < Escuchar) return; S.Decir(monje, "Toma, invita mi viejo. Por escucharme. Nadie me escucha. Mi viejo tampoco");
            Premiar(c, monje, "lucas:2"); foreach (Monito o in S.Monitos) if (o != c && !o.Fantasma && o.EnPie && V3.Dist(o.Pos, monje.Pos) < Junto) { Meter(o); S.DarPlata(o, 1); }
            Avanzar("Le aguantaron la conversación al Monje"); Descuento();
        }
        Lugar Cerca() { foreach (Lugar l in S.Mundo.Lugares) if (!dichos.Contains(l.Id) && l.Id != "candelaria" && V2.Dist(l.Entrada, monje.Mov.Pos.XZ) < 30f) return l; return null; }

        // ---------- 2. el descuento ----------
        void Descuento()
        {
            local = Local(monje.Mov.Pos.XZ, 25f, 240f, i => i.Tipo == "comida"); if (local == null) { S.Decir(monje, "No hay ningún local de mi viejo abierto. Raro. Saltémonos esa parte"); Avanzar("No había locales de su viejo abiertos"); Llamar(); return; }
            S.Decir(monje, "Vamos al " + local.Nombre + ". Es de mi viejo. Quiero comer como gente normal: con las manos"); if (!S.Mundo.Ruta(monje.Mov.Pos.XZ, local.Entrada, camino, ModoRuta.Calle) || camino.Count == 0) { camino.Clear(); camino.Add(local.Entrada); } iCamino = 0;
            Toca("Acompaña al Monje al " + local.Nombre + ": dice que es de su viejo", Suelo(local.Entrada));
            Tecla(Suelo(local.Entrada), 6f, 0f, x => Paso == 1 && V2.Dist(monje.Mov.Pos.XZ, local.Entrada) < 8f ? "Que pida \"a la cuenta de mi viejo\"" : null, Pedir, 3);
        }
        void Pedir(Monito m)
        {
            if (Paso != 1 || local == null) return; Meter(m); verdad = S.Azar.Prob(0.3f); string item = "completo"; foreach (Oferta o in CartaLugares.Ofertas(local.Id, S.Mundo, S.Run.Semilla, S.Run.Hora)) if (o.Item != null && o.Item.Tipo == "comida") { item = o.Item.Id; break; }
            if (verdad) { S.Decir(monje, "A la cuenta de mi viejo. ¿Ve? Me conocen. Es de mi viejo"); S.Toast(-1, "¡Era verdad! El " + local.Nombre + " es de su viejo: gratis para todos", 1); }
            else { S.Decir(monje, "¿Cómo que no conocen a mi viejo? Ya, pago yo. O sea, mi viejo. Doble"); S.Toast(-1, "El cajero no conoce a su viejo: le cobró el doble. Igual pagó el Monje", 0); }
            Premiar(m, monje, "item:" + item); int n = 0; foreach (Monito o in S.Monitos) if (o != m && !o.Fantasma && o.EnPie && V3.Dist(o.Pos, m.Pos) < 12f && n++ < 3) { Meter(o); if (!S.Dar(o, item)) { Objeto x = S.CrearObjeto(TipoObjeto.Item, AyudaOla2.Suelo(S, o.Pos.XZ + new V2(0.6f, 0f)) + new V3(0, 0.1f, 0), 120f, o.Id, item); x.Marcar(Marca.Brillo, true); } }
            S.Parada(m, local.Id); Avanzar(verdad ? "Era de su viejo de verdad" : "Comieron como gente normal, pagando doble"); Llamar();
        }

        // ---------- 3. llamar al viejo ----------
        void Llamar()
        {
            tHabla = 0f; S.Decir(monje, "Se me murió el celu. ¿Me prestai el tuyo? Le quiero contar a mi viejo que comí como gente normal"); Toca("Préstale el celular al Monje para que llame a su viejo", monje.Pos);
            Tecla(monje.Pos, 2.8f, 0f, x => Paso == 2 && cel == null ? AyudaOla2.ConCelular(x, Bateria + 3f) ? "Prestarle el celular (−" + (int)Bateria + " de batería)" : null : null, Prestar, 3).Sigue = monje.Id;
        }
        /// <summary>Nadie le presta: a los 50 s se aburre y sigue igual, sin premio.</summary>
        void SinCelu(float dt) { if (cel != null || (tHabla += dt) < 50f) return; S.Decir(monje, "Ya, nadie tiene batería. Le mando una paloma a mi viejo. Tiene palomas"); Avanzar("El Monje le mandó una paloma a su viejo"); Buscarlos(); }
        void Prestar(Monito m)
        {
            if (Paso != 2 || cel != null || !AyudaOla2.ConCelular(m, Bateria + 3f)) return; Meter(m); cel = m; m.Bateria -= Bateria; tHabla = Hablar; S.Sonido("celular", monje.Pos, 0.7f, 15f);
            S.Decir(monje, "¿Aló, papá? ... Ya. ... Ya. ... Ya, chao"); Guino("palacios", monje.Pos, 12f, "ESTE PAIS QLAO INUTIIIL");
        }
        void Hablando(float dt)
        {
            if (cel == null || (tHabla -= dt) > 0f) return; Monito m = cel; S.Decir(monje, "No era mi viejo. Era la secretaria. Mi viejo está en el campo. Dice que te devuelva el celu. Y esto");
            Premiar(m, monje, "lucas:3"); if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Telefono, Txt = "WhatsApp|La secretaria del viejo|Su papá le manda saludos. Y que no gaste", A = m.Id, Para = m.Jugador }); Avanzar("La secretaria del viejo mandó saludos (y plata)"); Buscarlos();
        }

        // ---------- 4. los otros dos ----------
        void Buscarlos()
        {
            S.Decir(monje, "Mi viejo tiene tres hijos iguales. Los otros dos andan por ahí, tasando cosas. Junténmelos pa la foto"); hermanos.Clear(); vienen.Clear();
            for (int i = 0; i < 2; i++) for (int k = 0; k < 5 && HayCupo(); k++)
            {
                V2 p; if (!Sitio(monje.Mov.Pos.XZ, 60f, 130f, out p)) continue; bool lejos = true; foreach (Npc h in hermanos) lejos &= V2.Dist(h.Mov.Pos.XZ, p) > 45f; if (!lejos) continue;
                Npc n = Poner("el_monje", p, S.Azar.Entre(0f, Mate.DosPI)); if (n == null) break; n.Vida = n.VidaMax = 999f; hermanos.Add(n); Npc x = n;
                Tecla(n.Pos, 2.8f, 0f, m => Paso == 3 && hermanos.Contains(x) && !vienen.Contains(x) ? "Avisarle que lo busca su hermano" : null, m => { if (!hermanos.Contains(x) || vienen.Contains(x)) return; Meter(m); vienen.Add(x); Trazar(x); S.Decir(x, "¿Mi hermano? ¿Cuál de los dos? Ya, voy"); }, 3).Sigue = n.Id; break;
            }
            if (hermanos.Count == 0) { S.Decir(monje, "Ah, no. Están en el campo con mi viejo. La foto sale conmigo solo. Igual salgo bien"); Avanzar("Los otros dos estaban en el campo"); Chofer(); return; }
            Toca("Junta al Monje con sus hermanos (" + hermanos.Count + "): son iguales a él", hermanos[0].Pos);
        }
        /// <summary>El hermano que viene va por la calle hasta donde está el Monje (y si se pega en una esquina, salta al punto que sigue).</summary>
        void Trazar(Npc h) { List<V2> r; if (!rutasH.TryGetValue(h, out r)) rutasH[h] = r = new List<V2>(); if (!S.Mundo.Ruta(h.Mov.Pos.XZ, monje.Mov.Pos.XZ, r, ModoRuta.Calle) || r.Count == 0) { r.Clear(); r.Add(monje.Mov.Pos.XZ); } iH[h] = 0; }
        void Venir(Npc h)
        {
            List<V2> r; if (!rutasH.TryGetValue(h, out r) || r.Count == 0 || V2.Dist(r[r.Count - 1], monje.Mov.Pos.XZ) > 10f) { Trazar(h); r = rutasH[h]; } int i = iH[h]; V2 antes = h.Mov.Pos.XZ;
            if (V3.Dist(h.Pos, monje.Pos) < Junto * 1.6f) Caminar(h, monje.Mov.Pos.XZ, 3.4f, Junto * 0.5f); else { Seguir(h, r, ref i, 4.2f); iH[h] = i; }
            if (S.Tick % 150 == h.Id % 150 && V2.Dist(antes, h.Mov.Pos.XZ) < 0.05f && i < r.Count) S.Mandar(h, r[i]);
        }
        void Juntar(float dt)
        {
            for (int i = hermanos.Count - 1; i >= 0; i--) { Npc h = hermanos[i]; if (h.Borrar || S.Buscar(h.Id) != h) { hermanos.RemoveAt(i); vienen.Remove(h); continue; } if (vienen.Contains(h)) { if (V3.Dist(h.Pos, monje.Pos) > Junto * 0.6f) Venir(h); else Mirar(h, monje.Pos); } else if (S.Tick % 120 == i * 30) S.DecirUna(h, FHermano); }
            if (hermanos.Count == 0) { S.Decir(monje, "Se arrancaron. La foto sale conmigo solo"); Avanzar("La foto salió con uno solo"); Chofer(); return; }
            bool todos = true; Npc falta = null; foreach (Npc h in hermanos) if (V3.Dist(h.Pos, monje.Pos) > Junto) { todos = false; if (falta == null && !vienen.Contains(h)) falta = h; }
            if (S.Tick % 30 == 0) { if (falta != null) Toca("Junta al Monje con sus hermanos: falta uno (" + vienen.Count + " de " + hermanos.Count + " vienen)", falta.Pos); else Toca("Ya vienen: júntalos con el Monje", monje.Pos); }
            if (!todos) return; S.Sonido("foto", monje.Pos, 1f, 25f); S.Visual("flash", monje.Pos + new V3(0, 1.6f, 0), 1f); foreach (Npc h in hermanos) S.Decir(h, "¡Whisky!"); S.Decir(monje, "Pa mi viejo. Va a decir que salimos iguales. Salimos iguales");
            Monito q = JugadorCerca(monje.Pos, 20f) ?? (Metidos.Count > 0 ? Metidos[0] : null); if (q != null) Premiar(q, monje, "poder+pila"); Avanzar("Foto de los tres hermanos iguales"); Chofer();
        }

        // ---------- 5. el chofer del viejo ----------
        void Chofer()
        {
            V2 p; if (!Sitio(monje.Mov.Pos.XZ, 50f, 100f, out p)) p = S.Mundo.Caminable(monje.Mov.Pos.XZ + Mate.Dir(monje.Mov.Rumbo) * 40f); float r; esquina = S.Mundo.PuntoAuto(p, out r); llego = sube = false; auto = null; tChofer = 0f;
            if (!S.Mundo.Ruta(monje.Mov.Pos.XZ, esquina, camino, ModoRuta.Calle) || camino.Count == 0) { camino.Clear(); camino.Add(esquina); } iCamino = 0;
            S.Decir(monje, "Me pasa a buscar el chofer de mi viejo en la esquina. Acompáñame, que solo me da miedo. La calle es de mi viejo, pero igual"); Toca("Acompaña al Monje a la esquina: lo pasa a buscar el chofer de su viejo", Suelo(esquina));
        }
        void Acompanar(float dt)
        {
            if (auto == null)
            {
                Monito c = JugadorCerca(monje.Pos, 9f); if (c == null) { S.MoverNpc(monje, new V2(0, 0), 0f); monje.TEstado = S.Tiempo; if ((tDice += dt) > 7f) { tDice = 0f; S.Decir(monje, "¿Me van a dejar solo? Mi viejo se va a enterar"); } return; }
                Meter(c); if (!Seguir(monje, camino, ref iCamino, 3f)) { if ((tDice += dt) > 4f) { tDice = 0f; S.DecirUna(monje, FMonje); } return; }
                Mirar(monje, Suelo(esquina)); V2 de; if (!Sitio(esquina, 55f, 90f, out de)) de = S.Mundo.Caminable(esquina + new V2(60f, 0f)); float r; V2 a = S.Mundo.PuntoAuto(de, out r);
                auto = PonerAuto(TipoAuto.Transito, a, r); auto.Marcar(Marca.Brillo, false); auto.EstadoAuto = "viejo"; auto.Extra = 6; if (!S.Mundo.RutaAuto(a, esquina, ruta) || ruta.Count == 0) { ruta.Clear(); ruta.Add(esquina); } iRuta = 0; S.Sonido("motor", auto.Pos, 0.8f, 40f);
                S.Decir(monje, "Ahí viene. Ese es el auto de mi viejo. Bueno, uno de los autos"); Toca("Viene el chofer del viejo", auto.Pos); return;
            }
            if (!llego) { llego = Manejar(auto, ruta, ref iRuta, 8f, dt, false); Ir(auto.Pos); if (llego) { S.Sonido("bocina", auto.Pos, 0.6f, 40f); S.Decir(auto, "¿Joven? Su papá dice que suba"); } return; }
            if (!sube) { if (Caminar(monje, auto.Pos.XZ + Mate.Dir(auto.Rumbo).Derecha * 1.6f, 3f, 1.2f)) { sube = true; tChofer = 2f; Pagar(); } return; }
            if ((tChofer -= dt) > 0f) return; Cerrar(EstadoQuest.Lista, "Todo esto es de mi viejo: lista. Hay plata pal Uber");
        }
        /// <summary>El viejo paga: lo que cuesta un Uber, para el que lo acompañó. Después el Monje se sube y se va.</summary>
        void Pagar()
        {
            int tarifa = ModuloUber.Tarifa(S.Run.Mods); Monito q = JugadorCerca(monje.Pos, 20f) ?? (Metidos.Count > 0 ? Metidos[0] : null);
            S.Decir(monje, "Mi viejo dice que los lleve. O sea, que les pague el Uber. Toma: " + tarifa + " lucas. Ni me digai gracias, dile gracias a mi viejo");
            if (q != null) Premiar(q, monje, "lucas:" + tarifa); S.Sonido("puerta", auto.Pos, 0.7f, 20f); S.Visual("humo", monje.Pos, 1f, monje.Id); monje.Borrar = true; monje = null;
        }

        // ---------- cada tick ----------
        protected override void Jugar(float dt)
        {
            if (monje == null || monje.Borrar || S.Buscar(monje.Id) != monje) { if (!sube) Cerrar(EstadoQuest.Dejada, "El Monje se fue a llamar a su viejo"); else if ((tChofer -= dt) <= 0f) Cerrar(EstadoQuest.Lista, "Todo esto es de mi viejo: lista. Hay plata pal Uber"); return; }
            switch (Paso)
            {
                case 0: Escucha(dt); break;
                case 1: { if (local == null) break; Monito c = JugadorCerca(monje.Pos, 12f); if (c != null && V2.Dist(monje.Mov.Pos.XZ, local.Entrada) > 3f) Seguir(monje, camino, ref iCamino, 3.4f); else if (c != null) Mirar(monje, c.Pos); Charla(monje, FMonje, ref tDice, dt, 8f); break; }
                case 2: { Monito c = JugadorCerca(monje.Pos, 12f); if (c != null) Mirar(monje, c.Pos); if (cel != null) Hablando(dt); else { Charla(monje, FMonje, ref tDice, dt, 9f); SinCelu(dt); } break; }
                case 3: Juntar(dt); break;
                case 4: Acompanar(dt); break;
            }
        }
        /// <summary>Si le pegas suelta la plata y se va llamando a su viejo: ahí se acabó la quest. A los hermanos se les cae algo y se arrancan.</summary>
        internal override void Golpe(Monito m, Cuerpo a)
        {
            Npc n = a as Npc; if (n == null) return;
            if (n == monje && !sube)
            {
                S.Decir(monje, "¡Toma, toma, es lo que ando trayendo! ¡Mi viejo se va a enterar!"); Botar(n, 5); S.Visual("humo", n.Pos, 1f, n.Id); monje.Caduca = 6f; monje = null;
                Cerrar(EstadoQuest.Perdida, m.Ficha.Nombre + " le pegó al Monje: soltó la plata y se fue llamando a su viejo"); return;
            }
            if (hermanos.Contains(n)) { S.Decir(n, "¡Mi viejo se va a enterar! Bueno, el de los tres"); Botar(n, 2); hermanos.Remove(n); vienen.Remove(n); n.Caduca = 4f; }
        }
        void Botar(Npc n, int lucas) { Objeto o = S.CrearObjeto(TipoObjeto.Item, AyudaOla2.Suelo(S, n.Mov.Pos.XZ + Mate.Dir(n.Mov.Rumbo) * 0.8f) + new V3(0, 0.1f, 0), 180f, 0, Cosas.Lucas); o.Cantidad = lucas; o.Marcar(Marca.Brillo, true); S.Sonido("plata", n.Pos, 0.7f, 20f); }
        protected override void AlCerrar(EstadoQuest fin) { hermanos.Clear(); vienen.Clear(); rutasH.Clear(); iH.Clear(); ruta.Clear(); camino.Clear(); cel = null; }
    }
}
