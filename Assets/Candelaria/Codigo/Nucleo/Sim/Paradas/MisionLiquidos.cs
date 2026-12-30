using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// "Cierra en un minuto": la cortina baja y hay que juntar la promo (pisco, bebida, hielo y vasos), pagarla y salir. Correr entre las góndolas quiebra botellas y las cobran.
    /// La cortina parte cuando alguien saca la primera cosa: entrar a mirar o a comprar no cuesta nada. Cuando toca el suelo, todos quedan en la vereda; a los dos minutos y medio abre de nuevo si a alguien le falta el premio.
    /// </summary>
    public sealed class MisionLiquidos : MisionParada
    {
        /// <summary>Segundos que queda cerrado.</summary>
        public const float Descanso = 150f; const float Curado = 0.1f;
        static readonly string[] Piezas = { "pisco", "bebida", "hielo", "vasos" }, Ofrecen = { "Sacar el pisco", "Sacar la bebida", "Sacar el hielo", "Sacar los vasos" };
        readonly int[] enCaja = new int[4]; int promos = 1;          // una promo hasta 3 personas, dos desde 4: cada pieza se necesita ese número de veces
        float total, tAviso, cortina, tTorre, abre; int costo, puesto, quebradas, descuentos; bool carnet, torre, monjePago, hieloTomado; ModuloParadas.Actor dependiente, otro, monje; Interactuable dejar;

        public MisionLiquidos(LocalInterior l) : base("liquidos", "Cierra en un minuto") { }
        /// <summary>1 = abierta, 0 = en el suelo.</summary>
        public float Cortina { get { return total <= 0f ? 1f : Mate.Uno(cortina / total); } }
        public int EnCaja { get { int n = 0; foreach (int d in enCaja) n += d; return n; } }
        public int Piden { get { return promos * 4; } }
        public bool Completa { get { return EnCaja >= Piden; } }
        public int Falta { get { return Math.Max(0, costo + quebradas - descuentos - puesto); } }
        bool Bajando { get { return total > 0f && cortina > 0f; } }

        V3 En(string punto) { PuntoInterior p; if (!L.Plano.Punto(punto, out p)) L.Plano.Sitio(punto, out p); return L.AMundo(p.Pos); }
        protected override void Preparar()
        {
            Invita = "Saquen pisco, bebida, hielo y vasos. A la primera, baja la cortina";
            for (int k = 0; k < 4; k++) { int i = k; Marcar(Punto(Piezas[i], 0.7f, m => Jugando ? enCaja[i] + Llevan(i) < promos && !(i == 2 && hieloTomado) ? Ofrecen[i] : null : PuedePartir(m) ? Ofrecen[i] : null, m => { if (!Jugando) Partir(m); if (Jugando) Sacar(m, i); }, cede: 6f), 1, m => !Lleva(m)); }
            Punto("hielo", 2f, m => Suceso == "ultimo_hielo" && hieloTomado ? "Negociar la última bolsa" : null, Negociar, prioridad: 2);
            dejar = Marcar(Punto("caja", 0f, m => Jugando && Lleva(m) ? "Dejar en la caja" : null, Dejar, tarea: false, prioridad: 4));
            Marcar(Punto("caja", 1.5f, m => Jugando && Suceso == "carnet" && !carnet && m.TieneBilletera ? "Mostrar el carnet" : null, m => { carnet = Resuelto = true; if (dependiente != null) S.Decir(dependiente.N, "Sale igualito. Más peinado"); }, prioridad: 3), 2, m => Completa);
            Marcar(Punto("caja", 0f, m => Jugando && Completa && Falta > 0 && (Suceso != "carnet" || carnet) && m.Plata > 0 ? "Poner una luca (faltan " + Falta + ")" : null, m => { if (S.Pagar(m, 1)) { puesto++; Revisar(m); } }, varios: true, prioridad: 2));
            Marcar(Punto("cajones", 3.5f, m => Jugando && Falta > 0 && m.Plata == 0 ? "Ordenarle los cajones (−1 luca)" : null, m => { descuentos++; S.Toast(m, "\"Se agradece, joven\". Una luca menos", 1); Revisar(m); }, varios: true), 1, m => Completa);
            { PuntoInterior p; L.Plano.Punto("puerta", out p); EnPunto(L.AMundo(p.Pos + new V3(1.7f, 0f, 0f)), 1.2f, 1.5f, m => PuedeRodar(m) ? "Rodar sin pagar" + Avisa(m, En("caja"), Curado) : null, Rodar, tarea: false, prioridad: 0); }      // al lado de la salida de siempre, que es gratis
            Punto("oferta", 1f, m => Suceso == "oferta" ? "¡Oferta relámpago!" : null, m => { Resuelto = true; descuentos++; ATodos("Oferta agarrada: una luca menos", 1); Revisar(m); });
        }
        public override void Poblar(bool si) { base.Poblar(si); dependiente = otro = monje = null; if (si && !Cerrada) dependiente = P.PonerEn(this, "", "dependiente", "dependiente_liquidos", "cajero_pronto"); }

        bool PuedePartir(Monito m) { return total <= 0f && Disponible(m); }
        protected override bool Ofrece(Monito m) { return PuedePartir(m); }
        void Partir(Monito m)
        {
            if (!PuedePartir(m)) return; int n = Presentes; foreach (Monito o in S.Monitos) if (o.EnPie && P.LocalDe(o) == null && V2.Dist(o.Mov.Pos.XZ, L.Afuera) < 14f) n++;      // los que vienen entrando
            total = cortina = n <= 1 ? 80f : n <= 3 ? 68f : 60f; costo = n <= 1 ? 2 : n <= 3 ? 3 : 4; promos = n >= 4 ? 2 : 1; Empezar(m, total, "la promo completa a la caja antes de que baje la cortina");
        }
        /// <summary>Se habían ido con la cortina bajando y volvieron: sigue con el tiempo que quedaba.</summary>
        public override void Siempre(float dt) { if (!Jugando && cortina > 15f && Enfria <= 0f && Ultima == EstadoMision.Abandonada) foreach (Monito o in S.Monitos) if (Aqui(o) && Disponible(o)) { Empezar(o, cortina, "la cortina no los esperó. Apúrense"); break; } }
        protected override float Vuelve { get { return Cerrada ? abre : base.Vuelve; } }
        protected override void AlEmpezar(Monito m)
        {
            for (int i = 0; i < 4; i++) enCaja[i] = 0; puesto = quebradas = descuentos = 0; torre = true; carnet = monjePago = hieloTomado = false; if (dependiente != null) S.Decir(dependiente.N, "Estoy cerrando. Un minuto. Y lo que se quiebra se paga"); if (promos > 1) ATodos("Son hartos: hacen falta DOS promos", 0); Toca("Pisco, bebida, hielo y vasos a la caja", 0, Piden);
        }
        /// <summary>La cortina sigue bajando aunque ya hayan ganado o se hayan ido todos.</summary>
        public override void Fondo(float dt)
        {
            tAviso -= dt; if (Cerrada) { abre -= dt; if (tAviso <= 0f) { tAviso = 3f; Contar(true); } if (abre <= 0f && P.LeFaltaAAlguien(Id)) Abrir(); return; }
            if (total <= 0f) return; cortina -= dt; if (tAviso <= 0f) { tAviso = 1f; Contar(false); Contar(true); if (cortina < 11f && cortina > 0f) S.Sonido("reja_falla", En("puerta"), 0.5f, 25f); }
            if (cortina > 0f) return; Cerrada = true; abre = Descanso; tAviso = 0f; S.Sonido("reja_abre", En("puerta"), 1f, 40f); if (Jugando) Perder("La cortina tocó el suelo. Se quedaron sin promo"); foreach (Monito m in S.Monitos) Vaciar(m); P.Desalojar(L);
        }
        /// <summary>Hay otro grupo que no alcanzó: el dependiente levanta la cortina de nuevo, y vuelve a bajar.</summary>
        void Abrir() { Cerrada = false; total = cortina = 0f; tAviso = 0f; Ultima = EstadoMision.Perdida; S.Sonido("reja_abre", L.Afuera.Con(1f), 0.8f, 45f); Contar(true); foreach (Monito m in S.Monitos) if (P.LeFalta(m, Id) && P.LocalDe(m) == null && V2.Dist(m.Mov.Pos.XZ, L.Afuera) < 45f) S.Toast(m, "Líquidos levantó la cortina: \"ya, los últimos\"", 1); }
        /// <summary>Cuánto le queda a la cortina: los de adentro y los de la vereda tienen que verla igual.</summary>
        void Contar(bool afuera) { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Cortina + "|" + L.Id, A = L.Indice, N = Cerrada ? 0f : Cortina, Pos = afuera ? L.Afuera.Con(1f) : En("puerta"), Para = -1, Radio = afuera ? 75f : 40f }); }
        /// <summary>Lo que dice la puerta desde la calle mientras está cerrado.</summary>
        public override string TextoCerrado { get { return abre > 0f ? "Cerrado. Abre en " + (int)Math.Ceiling(abre) + " s" : "Ya cerró"; } }
        protected override void Jugar(float dt)
        {
            Quebrar(dt); if (Suceso == "monje" && monje != null && !monjePago && S.Tick % 120 == 0) S.Decir(monje.N, S.Azar.Uno(Monje));
            if (!Completa) Toca("Pisco, bebida, hielo y vasos a la caja", EnCaja, Piden); else if (Falta <= 0) Toca("¡Listo!"); else TocaPagar(Cortina < 0.35f ? "¡Paguen ya en la caja!" : "Paguen la promo en la caja", "ordénenle los cajones", puesto, puesto + Falta);
        }
        static readonly string[] Monje = { "Esta botillería es de mi viejo", "Ese pisco lo trajo mi viejo", "Mi viejo conoce al dueño. Mi viejo ES el dueño" };
        protected override void SeAcabo() { }                       // el tiempo de esta lo lleva la cortina
        protected override void AlTerminar(EstadoMision fin) { foreach (Monito m in S.Monitos) Vaciar(m); P.BotarSueltos("pisco", "vasos"); }
        /// <summary>El pisco y los vasos solo existen aquí. La bebida y el hielo también se compran: si alguien los trae de afuera, sirven igual.</summary>
        void Vaciar(Monito m) { for (int i = 0; i < 4; i += 3) while (S.Quitar(m, Piezas[i])) { } }

        // ---------- la promo ----------
        /// <summary>Cuántos llevan esa pieza en las manos. Si el que la llevaba se durmió o se fue, vuelve a estar en su lugar.</summary>
        int Llevan(int i) { int n = 0; for (int k = 0; k < S.Monitos.Count; k++) { Monito m = S.Monitos[k]; if (m.EnPie && Aqui(m) && m.TieneItem(Piezas[i])) n++; } return n; }
        bool Lleva(Monito m) { for (int i = 0; i < 4; i++) if (enCaja[i] < promos && m.TieneItem(Piezas[i])) return true; return false; }
        void Sacar(Monito m, int i)
        {
            if (Lleva(m) ? !S.Dar(m, Piezas[i]) : !P.ALaMano(m, Piezas[i])) { if (Lleva(m)) S.Toast(m, "Tienes las manos llenas: lleva eso a la caja", 2); return; } S.Sonido("compra", m.Pos, 0.4f, 12f);
        }
        void Dejar(Monito m) { for (int i = 0; i < 4; i++) if (enCaja[i] < promos && S.Quitar(m, Piezas[i])) { enCaja[i]++; S.Sonido("compra", m.Pos, 0.7f, 20f); } if (Completa) ATodos((promos > 1 ? "¡Están las dos promos! " : "¡Está la promo completa! ") + (Falta > 0 ? "Son " + Lucas(Falta) : ""), 1); if (Completa && Falta > PlataAqui && dependiente != null) S.Decir(dependiente.N, "¿No les alcanza? Ordénenme los cajones y les descuento"); Revisar(m); }
        void Revisar(Monito m) { if (Jugando && Completa && Falta <= 0) { if (cortina < 10f) Limpia = false; Ganar(Limpia ? "¡Promo entera, ni una botella quebrada y con tiempo de sobra!" : "¡Promo pagada! Salgan antes de que baje"); } }
        public override void AlCaerse(Monito m, string item, Objeto o)
        {
            int i = Array.IndexOf(Piezas, item); if (i < 0 || enCaja[i] >= promos) return; o.Borrar = true; if (i < 2) Quiebra(m, "Se quebró " + (i == 0 ? "el pisco" : "la bebida")); else ATodos(i == 2 ? "Se cayó el hielo. Saca otra bolsa" : "Rodaron los vasos. Hay más atrás", 0);
        }
        protected override void Brilla() { S.Visual("luz", En("cajones") + new V3(0f, 1f, 0f), 2f); }
        void Quiebra(Monito m, string que) { Limpia = false; if (quebradas < 2) { quebradas++; que += ": una luca más"; } ATodos(que, 2); S.Sonido("vidrio", m.Pos, 1f, 35f); Objeto c = S.CrearObjeto(TipoObjeto.Charco, m.Mov.Pos + new V3(0f, 0.03f, 0f), 25f, m.Id); c.Radio = 0.9f; S.Aviso("ruido", m, "20"); }
        /// <summary>Correr pegado a una góndola la hace tambalear. Con la luz cortada, el doble.</summary>
        void Quebrar(float dt)
        {
            tTorre -= dt; foreach (Monito m in S.Monitos)
            {
                if (!m.EnPie || !Aqui(m)) continue; float v = m.Mov.Vel.XZ.Largo; V3 q = L.ALocal(m.Mov.Pos); ZonaInterior z;
                // la torre se cae con cualquiera que la pase a llevar; corriendo, además te vas al suelo
                if (torre && Suceso == "torre_latas" && L.Plano.Zona("torre", out z) && z.Tiene(q)) { torre = false; Resuelto = true; if (v > 3.6f) S.Flop(m, (m.Mov.Vel.XZ * 0.5f).Con(3f), 1.2f); S.Sonido("vidrio", m.Pos, 1f, 40f); S.Visual("polvo", m.Pos, 2f); S.Aviso("ruido", m, "30"); ATodos(m.Ficha.Nombre + " botó la torre de latas", 2); continue; }
                if (v < 4.4f || tTorre > 0f || m.Ent.Tiene(Boton.Agachar)) continue; bool roza = false; foreach (CajaInterior c in L.Plano.Muebles) { if (c.Id != "gondola" && c.Id != "repisa") continue; float dx = Math.Max(Math.Max(c.X0 - q.X, 0f), q.X - c.X1), dz = Math.Max(Math.Max(c.Z0 - q.Z, 0f), q.Z - c.Z1); if (dx * dx + dz * dz < 0.66f * 0.66f) { roza = true; break; } }
                if (roza && S.Azar.Prob((Suceso == "corte_luz" ? 1.6f : 0.8f) * Movimiento.Tambaleo(m.Curadera) * dt)) { tTorre = 3f; Quiebra(m, m.Ficha.Nombre + " quebró una botella"); }
            }
        }

        // ---------- la puerta ----------
        bool PuedeRodar(Monito m) { return Jugando && Completa && Falta > 0 && Cortina < 0.35f; }
        public override string TextoSalir(Monito m) { return PuedeRodar(m) ? "Salir sin la promo" : Cortina < 0.35f && Bajando ? "Salir agachado" : null; }
        /// <summary>Salir siempre es gratis: lo que lleves de la promo se queda. Arriesgarse es otro botón, y hay que mantenerlo.</summary>
        public override bool AlSalir(Monito m) { if (Jugando) for (int i = 0; i < 4; i++) S.Quitar(m, Piezas[i]); return true; }
        void Rodar(Monito m)
        {
            if (!PuedeRodar(m)) return; float r = Riesgo(m, En("caja"), Curado); Limpia = false; if (S.Azar.Prob(r)) { ATodos("Pillaron a " + m.Ficha.Nombre + " rodando con la promo", 2); S.Aviso("pillado", m, L.Id); S.Preso(m); return; }
            S.Aviso("robo", m, "promo"); Ganar(m.Ficha.Nombre + " rodó por debajo con la promo entera"); P.Salir(m);
        }
        public override V3 PuestoDe(Monito m, int i) { return L.AMundo(new V3(1.6f - (i % 4) * 0.9f, 0f, -4.6f + (i / 4) * 0.9f)); }
        public override bool Guiar(Monito m, out Interactuable usar, out V3 ir)
        {
            usar = dejar; ir = En("caja"); return Lleva(m);
        }

        // ---------- cosas que pasan ----------
        static readonly string[] Todos = { "ultimo_hielo", "carnet", "oferta", "torre_latas", "corte_luz", "monje" };
        public override string[] Sucesos { get { return Todos; } }
        protected override float Pasa(string id)
        {
            switch (id)
            {
                case "ultimo_hielo": if (enCaja[2] + Llevan(2) >= promos) return 0f; otro = P.PonerEn(this, id, "otro", "vago_disco", "el_pegote"); if (otro == null) return 0f; otro.Ir(En("hielo"), 2.6f); S.Decir(otro.N, "¡Queda UNA bolsa de hielo!"); ATodos("Otro grupo va por la última bolsa de hielo", 2); return 26f;
                case "carnet": if (Falta <= 0) return 0f; carnet = false; if (dependiente != null) S.Decir(dependiente.N, "Carnet"); ATodos("Piden carnet en la caja. Que vaya alguien con billetera"); return 40f;
                case "oferta": ATodos("¡OFERTA RELÁMPAGO en la repisa del fondo! 12 segundos", 1); S.Sonido("mensaje", En("oferta"), 1f, 30f); return 12f;
                case "torre_latas": if (!torre) return 0f; ATodos("Armaron una torre de latas al medio. Ojo", 0); return 45f;
                case "corte_luz": ATodos("Se cortó la luz. Las botellas siguen ahí, tú no sabes dónde", 2); S.Sonido("trueno", Centro, 0.5f, 30f); return 10f;
                case "monje": monje = P.PonerEn(this, id, "monje", "el_monje"); if (monje == null) return 0f; Interactuable i = null; i = S.Interactua("parada", monje.N.Pos, 1.7f, 1.5f, m => { if (!Jugando || monjePago || Suceso != "monje") { i.Borrar = true; return null; } return m.Mini == "" ? "\"Tu viejo es choro, compadre\"" : null; }, m => { monjePago = Resuelto = true; Participa(m); descuentos += 2; S.Decir(monje.N, "Al fin alguien lo dice. Yo pongo dos lucas"); ATodos("El Monje puso 2 lucas a la promo", 1); Revisar(m); }); i.Sigue = monje.N.Id; i.Prioridad = 2; S.DecirUna(monje.N, Monje); return 24f;
            }
            return 0f;
        }
        protected override void MientrasPasa(string id, float dt) { if (id == "ultimo_hielo" && otro != null && !hieloTomado) { if (enCaja[2] + Llevan(2) >= promos) { S.Decir(otro.N, "Nos ganaron. Agua no más"); otro.Ir(En("puerta"), 2.4f); Resuelto = true; } else if (otro.Llego) { hieloTomado = true; S.Decir(otro.N, "MÍA."); ATodos("El otro grupo tiene el hielo. Negocien, o un empujoncito", 2); } } }
        protected override void DejaDePasar(string id, bool solo) { if (id == "ultimo_hielo") { hieloTomado = false; otro = null; if (solo) ATodos("El dependiente encontró otra bolsa atrás", 0); } if (id == "monje") monje = null; }
        void Negociar(Monito m) { hieloTomado = false; Resuelto = true; if (otro != null) S.Decir(otro.N, "Ya. Pero me invitan"); S.Toast(m, "Hielo liberado", 1); }
        public override void AlGolpe(Monito quien, Cuerpo a) { if (otro != null && a == otro.N && hieloTomado) { Participa(quien); Negociar(quien); } }
    }
}
