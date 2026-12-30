using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// "Cierra en un minuto": la cortina baja y hay que juntar la promo (pisco, bebida, hielo y vasos), pagarla y salir. Correr entre las góndolas quiebra botellas y las cobran.
    /// Parte sola cuando entra el primero. Cuando la cortina toca el suelo, el local cierra por el resto de la noche y todos quedan en la vereda.
    /// </summary>
    public sealed class MisionLiquidos : MisionParada
    {
        static readonly string[] Piezas = { "pisco", "bebida", "hielo", "vasos" }, Ofrecen = { "Sacar el pisco", "Sacar la bebida", "Sacar el hielo", "Sacar los vasos" };
        readonly int[] enCaja = new int[4]; int promos = 1;          // una promo hasta 3 personas, dos desde 4: cada pieza se necesita ese número de veces
        float total, tAviso, tEntrada, cortina, tTorre; int costo, puesto, quebradas, descuentos; bool carnet, torre, monjePago, hieloTomado; ModuloParadas.Actor dependiente, otro, monje; Interactuable dejar;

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
            for (int k = 0; k < 4; k++) { int i = k; Punto(Piezas[i], 0.7f, m => Jugando && enCaja[i] + Llevan(i) < promos && !(i == 2 && hieloTomado) ? Ofrecen[i] : null, m => Sacar(m, i), cede: 6f); }
            Punto("hielo", 2f, m => Suceso == "ultimo_hielo" && hieloTomado ? "Negociar la última bolsa" : null, Negociar, prioridad: 2);
            dejar = Punto("caja", 0f, m => Jugando && Lleva(m) ? "Dejar en la caja" : null, Dejar, tarea: false, prioridad: 4);
            Punto("caja", 1.5f, m => Jugando && Suceso == "carnet" && !carnet && m.TieneBilletera ? "Mostrar el carnet" : null, m => { carnet = Resuelto = true; if (dependiente != null) S.Decir(dependiente.N, "Sale igualito. Más peinado"); }, prioridad: 3);
            Punto("caja", 0f, m => Jugando && Completa && Falta > 0 && (Suceso != "carnet" || carnet) && m.Plata > 0 ? "Poner una luca (faltan " + Falta + ")" : null, m => { if (S.Pagar(m, 1)) { puesto++; Revisar(m); } }, varios: true, prioridad: 2);
            Punto("cajones", 3.5f, m => Jugando && Falta > 0 && m.Plata == 0 ? "Ordenarle los cajones (−1 luca)" : null, m => { descuentos++; S.Toast(m, "\"Se agradece, joven\". Una luca menos", 1); Revisar(m); }, varios: true);
            Punto("oferta", 1f, m => Suceso == "oferta" ? "¡Oferta relámpago!" : null, m => { Resuelto = true; descuentos++; ATodos("Oferta agarrada: una luca menos", 1); Revisar(m); });
        }
        public override void Poblar(bool si) { base.Poblar(si); dependiente = otro = monje = null; if (si && !Cerrada) dependiente = P.PonerEn(this, "", "dependiente", "dependiente_liquidos", "cajero_pronto"); }

        public override void Siempre(float dt)
        {
            if (!Jugando && total > 0f && cortina > 15f && Enfria <= 0f && Ultima == EstadoMision.Abandonada) { foreach (Monito o in S.Monitos) if (Aqui(o) && Disponible(o)) { Empezar(o, cortina, "la cortina no los esperó. Apúrense"); break; } return; }      // volvieron
            if (total <= 0f && !Cerrada)
            {
                tEntrada += dt; if (tEntrada < 2.2f) return; Monito m = null; foreach (Monito o in S.Monitos) if (Aqui(o) && o.EnPie && (m == null || P.EsMaquina(m) && !P.EsMaquina(o))) m = o; if (m == null || !Disponible(m)) return;
                int n = Presentes; foreach (Monito o in S.Monitos) if (o.EnPie && P.LocalDe(o) == null && V2.Dist(o.Mov.Pos.XZ, L.Afuera) < 14f) n++;      // los que vienen entrando
                total = cortina = n <= 1 ? 80f : n <= 3 ? 68f : 60f; costo = n <= 1 ? 2 : n <= 3 ? 3 : 4; promos = n >= 4 ? 2 : 1; Empezar(m, total, "la promo completa a la caja antes de que baje la cortina");
            }
        }
        protected override void AlEmpezar(Monito m)
        {
            for (int i = 0; i < 4; i++) enCaja[i] = 0; puesto = quebradas = descuentos = 0; torre = true; carnet = monjePago = hieloTomado = false; foreach (Monito o in S.Monitos) if (Aqui(o)) Participa(o); if (dependiente != null) S.Decir(dependiente.N, "Estoy cerrando. Un minuto. Y lo que se quiebra se paga"); if (promos > 1) ATodos("Son hartos: hacen falta DOS promos", 0); Toca("Pisco, bebida, hielo y vasos a la caja", 0, Piden);
        }
        /// <summary>La cortina sigue bajando aunque ya hayan ganado o se hayan ido todos.</summary>
        public override void Fondo(float dt)
        {
            if (total <= 0f || Cerrada) return; cortina -= dt; tAviso -= dt; if (tAviso <= 0f) { tAviso = 1f; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Cortina + "|" + L.Id, A = L.Indice, N = Cortina, Pos = En("puerta"), Para = -1, Radio = 40f }); if (cortina < 11f && cortina > 0f) S.Sonido("reja_falla", En("puerta"), 0.5f, 25f); }
            if (cortina > 0f) return; Cerrada = true; S.Sonido("reja_abre", En("puerta"), 1f, 40f); if (Jugando) Perder("La cortina tocó el suelo. Se quedaron sin promo"); foreach (Monito m in S.Monitos) Vaciar(m); P.Desalojar(L);
        }
        protected override void Jugar(float dt)
        {
            Quebrar(dt); if (Suceso == "monje" && monje != null && !monjePago && S.Tick % 120 == 0) S.Decir(monje.N, S.Azar.Uno(Monje));
            Toca(!Completa ? "Pisco, bebida, hielo y vasos a la caja" : Falta > 0 ? "Paguen la promo" + (Cortina < 0.35f ? ", o rueden por debajo" : "") : "¡Listo!", !Completa ? EnCaja : puesto, !Completa ? Piden : puesto + Falta);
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
        void Dejar(Monito m) { for (int i = 0; i < 4; i++) if (enCaja[i] < promos && S.Quitar(m, Piezas[i])) { enCaja[i]++; S.Sonido("compra", m.Pos, 0.7f, 20f); } if (Completa) ATodos((promos > 1 ? "¡Están las dos promos! " : "¡Está la promo completa! ") + (Falta > 0 ? "Faltan " + Lucas(Falta) : ""), 1); Revisar(m); }
        void Revisar(Monito m) { if (Jugando && Completa && Falta <= 0) { if (cortina < 10f) Limpia = false; Ganar(Limpia ? "¡Promo entera, ni una botella quebrada y con tiempo de sobra!" : "¡Promo pagada! Salgan antes de que baje"); } }
        public override void AlCaerse(Monito m, string item, Objeto o)
        {
            int i = Array.IndexOf(Piezas, item); if (i < 0 || enCaja[i] >= promos) return; o.Borrar = true; if (i < 2) Quiebra(m, "Se quebró " + (i == 0 ? "el pisco" : "la bebida")); else ATodos(i == 2 ? "Se cayó el hielo. Saca otra bolsa" : "Rodaron los vasos. Hay más atrás", 0);
        }
        void Quiebra(Monito m, string que) { Limpia = false; if (quebradas < 2) { quebradas++; que += ": una luca más"; } ATodos(que, 2); S.Sonido("vidrio", m.Pos, 1f, 35f); Objeto c = S.CrearObjeto(TipoObjeto.Charco, m.Mov.Pos + new V3(0f, 0.03f, 0f), 25f, m.Id); c.Radio = 0.9f; S.Aviso("ruido", m, "20"); }
        /// <summary>Correr pegado a una góndola la hace tambalear. Con la luz cortada, el doble.</summary>
        void Quebrar(float dt)
        {
            tTorre -= dt; foreach (Monito m in S.Monitos)
            {
                if (!m.EnPie || !Aqui(m) || m.Ent.Tiene(Boton.Agachar)) continue; float v = m.Mov.Vel.XZ.Largo; if (v < 3.3f) continue; V3 q = L.ALocal(m.Mov.Pos); ZonaInterior z;
                if (torre && Suceso == "torre_latas" && L.Plano.Zona("torre", out z) && z.Tiene(q)) { torre = false; Resuelto = true; S.Flop(m, (m.Mov.Vel.XZ * 0.5f).Con(3f), 1.2f); S.Sonido("vidrio", m.Pos, 1f, 40f); S.Visual("polvo", m.Pos, 2f); S.Aviso("ruido", m, "30"); ATodos(m.Ficha.Nombre + " botó la torre de latas", 2); continue; }
                if (v < 4.4f || tTorre > 0f) continue; bool roza = false; foreach (CajaInterior c in L.Plano.Muebles) { if (c.Id != "gondola" && c.Id != "repisa") continue; float dx = Math.Max(Math.Max(c.X0 - q.X, 0f), q.X - c.X1), dz = Math.Max(Math.Max(c.Z0 - q.Z, 0f), q.Z - c.Z1); if (dx * dx + dz * dz < 0.66f * 0.66f) { roza = true; break; } }
                if (roza && S.Azar.Prob((Suceso == "corte_luz" ? 1.6f : 0.8f) * Movimiento.Tambaleo(m.Curadera) * dt)) { tTorre = 3f; Quiebra(m, m.Ficha.Nombre + " quebró una botella"); }
            }
        }

        // ---------- la puerta ----------
        bool PuedeRodar(Monito m) { return Jugando && Completa && Falta > 0 && Cortina < 0.35f; }
        public override string TextoSalir(Monito m) { return PuedeRodar(m) ? "Rodar por debajo con la promo, sin pagar" : Cortina < 0.35f && Bajando ? "Salir rodando" : null; }
        public override bool AlSalir(Monito m)
        {
            if (!PuedeRodar(m) || P.EsMaquina(m)) { if (Jugando) for (int i = 0; i < 4; i++) S.Quitar(m, Piezas[i]); return true; }
            float r = 0.35f - (Barra(m, En("caja"), 3f) > 0 ? 0.2f : 0f) + (m.Curadera >= 75f ? 0.1f : 0f); Limpia = false; if (S.Azar.Prob(r)) { ATodos("Pillaron a " + m.Ficha.Nombre + " rodando con la promo", 2); S.Aviso("pillado", m, L.Id); S.Preso(m); return false; }
            S.Aviso("robo", m, "promo"); Participa(m); Ganar(m.Ficha.Nombre + " rodó por debajo con la promo entera"); return true;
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
