using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Lo que se puede hacer en cada lugar: comprar, sacar plata, trabajar un rato, apostar, cargar el celular, prender velas. La gente que vende caminando se atiende sola (módulo gente). Descansar, dormir y cargar amigos están en ModuloLugares.Descanso.cs.
    /// Interactuable.Tipo: tienda, cajero, pega, reparto, apuesta, cargador, refugio, velaton, banca, despertar.
    /// </summary>
    public sealed partial class ModuloLugares : Modulo
    {
        /// <summary>Un lugar que vende.</summary>
        sealed class Venta { public Interactuable I; public string Id; }
        sealed class Reparto { public Monito M; public Lugar A; public int Paga; public float Queda; }

        readonly List<Venta> ventas = new List<Venta>(); readonly List<Reparto> repartos = new List<Reparto>();
        readonly Dictionary<long, float> usos = new Dictionary<long, float>();      // (interactuable, monito) → desde cuándo se puede usar de nuevo
        bool descuento, velas;

        protected override void AlConectar()
        {
            S.AlMensaje += (slot, m) => { if (m.Tipo == "tienda" && S.Fase == Fase.Run) { Monito x = S.MonitoDe(slot); if (x != null) Comprar(x, m.Txt, m.A); } };
            S.AlAviso += (clave, quien, txt) => { if (clave == "descuento") descuento = true; else if (clave == "invita_noche" && quien is Monito) Invitar((Monito)quien); };
            S.AlHerir += (c, quien, dano, causa) => { Monito m = c as Monito; if (m != null && quien != null) Despabilar(m); };
        }
        public override void TerminarRun()
        {
            ventas.Clear(); repartos.Clear(); usos.Clear(); descansos.Clear(); noches.Clear(); yaFueron.Clear(); textos.Clear(); descuento = velas = false;
        }
        public override void IniciarRun()
        {
            if (S.Run.Vaca == 0) for (int i = 0; i < S.Monitos.Count; i++) S.Run.Vaca += S.Azar.Entre(4, 10);
            foreach (Lugar l in S.Mundo.Lugares) Abrir(l);
            for (int i = 0; i < S.Mundo.Bancas.Count; i++) PonerBanca(S.Mundo.Bancas[i]);
            TirarPlata();
        }
        void TirarPlata()
        {
            IList<Lugar> l = S.Mundo.Lugares; if (l.Count == 0) return;
            for (int i = 0; i < 18; i++) { V2 p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, S.Azar.Uno(l).Entrada, 6f, 60f)); S.CrearObjeto(TipoObjeto.Item, p.Con(S.Mundo.Suelo(p.X, p.Z, 2f) + 0.05f), -1f, 0, "lucas").Cantidad = S.Azar.Prob(0.15f) ? 5 : S.Azar.Entre(1, 4); }
        }

        // ---------- qué hay en cada lugar ----------
        static bool Tiene(Lugar l, params string[] funciones) { foreach (string f in funciones) if (l.Hace(f)) return true; return false; }
        /// <summary>Punto caminable frente al lugar; k corre el puesto hacia un lado para que no se pisen los carteles.</summary>
        V3 Puesto(Lugar l, int k) { V2 d = Mate.Dir(l.RumboEntrada), p = S.Mundo.Caminable(l.Entrada + d.Derecha * (((k & 1) == 1 ? 1f : -1f) * ((k + 1) / 2) * 2.8f)); return p.Con(S.Mundo.Suelo(p.X, p.Z, 2f)); }
        void Abrir(Lugar l)
        {
            string q = CatalogoItems.Normal(l.Id + " " + l.Tipo + " " + l.Nombre); bool farmacia = Tiene(l, "farmacia"), vende = farmacia || Tiene(l, "compra", "cura", "tienda"); int k = 0;
            bool copec = CatalogoItems.Algo(q, "copec", "shell", "petro", "bencin");
            if (vende) PonerVenta(l.Id, l.Nombre, Puesto(l, k++));
            if (Tiene(l, "cajero") || CatalogoItems.Algo(q, "pronto", "portal", "vivo", "lider", "jumbo")) PonerCajero(Puesto(l, k++));
            if (copec) PonerCargador(Puesto(l, k++));
            if (Tiene(l, "apuesta") || l.Tipo == "bar" || l.Tipo == "deporte" && Tiene(l, "evento")) PonerApuesta(l, Puesto(l, k++));
            if (Tiene(l, "refugio")) PonerRefugio(l, Puesto(l, k++));
            if (Tiene(l, "pega") || vende && !farmacia) PonerPega(l, q, copec, Puesto(l, k++));
            if (Tiene(l, "banca") && !HayBanca(l.Entrada)) PonerBanca(Puesto(l, k++));
        }

        /// <summary>true si ese monito ya puede usar ese puesto otra vez.</summary>
        bool Libre(Interactuable i, Monito m) { float t; return !usos.TryGetValue(Clave(i, m), out t) || S.Tiempo >= t; }
        void Ocupar(Interactuable i, Monito m, float segundos) { usos[Clave(i, m)] = S.Tiempo + segundos; }
        static long Clave(Interactuable i, Monito m) { return (long)i.Id << 32 | (uint)(m != null ? m.Id : 0); }

        // ---------- comprar ----------
        void PonerVenta(string id, string nombre, V3 p)
        {
            Venta v = new Venta { Id = id }; string txt = "Comprar en " + nombre;
            v.I = S.Interactua("tienda", p, 2.2f, 0f, m => m.Disponible() && m.Cargando == 0 ? txt : null, m => Atender(m, v)); v.I.LugarId = id; ventas.Add(v);
        }
        void Atender(Monito m, Venta v)
        {
            if (m.Jugador < 0) { ComprarSolo(m, v); return; }
            S.Emitir(new Evento { Tipo = TipoEvento.Tienda, Txt = v.Id, A = v.I.Id, Pos = v.I.Pos, Para = m.Jugador });
        }
        /// <summary>Los amigos de la IA compran lo que les hace falta, y solo si queda harta plata.</summary>
        void ComprarSolo(Monito m, Venta v)
        {
            if (!Libre(v.I, m)) return; Ocupar(v.I, m, 20f); string quiere = null; int precio = 0;
            foreach (Oferta o in CatalogoItems.Ofertas(v.Id, S.Mundo))
            {
                string t = o.Item.Tipo; if (o.Precio * 2 > S.Run.Vaca || quiere != null) continue;
                if (o.Item.Id == "cura_peste" && m.Peste != "" || t == "comida" && m.Vida01 < 0.75f || t == "salud" && m.Vida01 < 0.6f && o.Item.Id == "curita" || o.Item.Id == "agua" && m.Curadera > 60f) { quiere = o.Item.Id; precio = o.Precio; }
            }
            if (quiere != null) Vender(m, v, quiere, precio);
        }
        /// <summary>Mensaje "tienda" del cliente: compra una unidad. La sala revisa que esté ahí, que se venda y que alcance.</summary>
        void Comprar(Monito m, string item, int inter)
        {
            Venta v = null; foreach (Venta x in ventas) if (x.I.Id == inter && !x.I.Borrar) v = x; if (v == null || !m.EnPie || V3.Dist(v.I.Pos, m.Pos) > v.I.Radio + 2.5f) { S.Toast(m, "Acércate a la caja", 2); return; }
            item = CatalogoItems.Normal(item); foreach (Oferta o in CatalogoItems.Ofertas(v.Id, S.Mundo)) if (o.Item.Id == item) { Vender(m, v, item, o.Precio); return; }
            S.Toast(m, "De eso no queda", 2);
        }
        void Vender(Monito m, Venta v, string item, int precio)
        {
            bool mitad = descuento && precio > 1; if (mitad) precio = (precio + 1) / 2;
            if (item == "cura_peste") { if (m.Peste == "") { S.Toast(m, "No tienes nada. Todavía", 0); return; } }
            else if (!HayEspacio(m, item)) { S.Toast(m, "No te cabe nada más", 2); return; }
            if (!S.Gastar(precio)) { S.Toast(m, "No alcanza: vale " + precio + " y hay " + S.Run.Vaca, 2); S.Sonido("reja_falla", v.I.Pos, 0.4f, 10f); return; }
            if (mitad) descuento = false; m.Compras++; S.Sonido("compra", v.I.Pos, 0.8f, 20f); ItemInfo i = CatalogoItems.Buscar(item);
            if (item == "cura_peste") { S.Parlante(v.I.Pos, "¡" + ModuloPestes.Nombre(m.Peste).ToUpperInvariant() + ", NÚMERO " + S.Azar.Entre(12, 90) + "!", 40f); S.Aviso("ruido", m, "40"); S.Aviso("curar_peste", m); }
            else { S.Dar(m, item, i.Usos); S.Toast(m, i.Nombre + ": −" + precio + (precio == 1 ? " luca" : " lucas"), 1); }
            S.Aviso("compro", m, item);
        }
        static bool HayEspacio(Monito m, string item) { for (int i = 0; i < m.Items.Length; i++) if (string.IsNullOrEmpty(m.Items[i]) || m.Items[i] == item && m.Cantidad[i] < 3) return true; return false; }
        // ---------- plata ----------
        void PonerCajero(V3 p)
        {
            int quedan = 3; Interactuable i = null; i = S.Interactua("cajero", p, 1.8f, 3f, m => quedan > 0 && (S.Run.Mods & Modificador.CorteDeLuz) == 0 && m.Disponible() && m.Cargando == 0 && Libre(i, m) ? "Sacar plata del cajero" : null, m =>
            {
                Ocupar(i, m, 9999f); quedan--; S.Aviso("ruido", m, "12");
                if (S.Azar.Prob(0.2f)) { S.Toast(m, "El cajero se tragó la tarjeta", 2); S.Sonido("reja_falla", p, 0.6f, 15f); return; }
                Pagar(m, S.Azar.Entre(3, 7), "Sacaste");
            });
        }
        void Pagar(Monito m, int lucas, string porQue) { S.Run.Vaca += lucas; S.Sonido("plata", m.Pos); S.Visual("billetes", m.Pos, lucas); S.Toast(m, porQue + " " + lucas + (lucas == 1 ? " luca" : " lucas"), 1); }

        void PonerApuesta(Lugar l, V3 p)
        {
            bool partido = l.Tipo == "deporte"; string txt = partido ? "Apostarle 2 lucas al partido" : "Cachipún por 2 lucas", pobre = txt + " (no alcanza)";
            int caja = 14; Interactuable i = null; i = S.Interactua("apuesta", p, 2f, 1.5f, m => m.Disponible() && m.Cargando == 0 && Libre(i, m) ? caja <= 0 ? "Se quedaron sin plata" : S.Run.Vaca < 2 ? pobre : txt : null, m =>
            {
                if (caja <= 0 || !S.Gastar(2)) return; Ocupar(i, m, 3f);
                float gana = 0.42f + 0.03f * m.Ficha.Suerte + (m.Ficha.Id == "tfer" && !partido ? 0.12f : 0f);
                if (S.Azar.Prob(gana)) { caja -= 2; Pagar(m, 4, partido ? "Ganó tu equipo:" : "Le ganaste al cachipún:"); S.Visual("confeti", m.Pos); } else { S.Sonido("risa", p, 0.8f, 20f); S.Toast(m, partido ? "Gol del otro equipo en el 90" : "Papel. Él sacó tijera", 2); }
            });
        }
        /// <summary>Trabajos cortos: mantener apretado un rato por unas lucas. Además, un pedido para llevar a otro lugar.</summary>
        void PonerPega(Lugar l, string q, bool copec, V3 p)
        {
            bool bar = l.Tipo == "bar" || l.Tipo == "disco", super = CatalogoItems.Algo(q, "jumbo", "lider", "super", "mall");
            string txt = copec ? "Limpiar un parabrisas" : bar ? "Lavar unos vasos" : super ? "Juntar los carros" : "Barrer la entrada"; float dura = copec ? 4f : super ? 7f : 5.5f; int paga = copec ? 1 : super ? 3 : 2, quedan = 3;
            txt += " (" + paga + (paga == 1 ? " luca)" : " lucas)"); Interactuable i = null;
            i = S.Interactua("pega", p, 1.8f, dura, m => quedan > 0 && m.Disponible() && m.Cargando == 0 && Libre(i, null) ? txt : null, m => { quedan--; Ocupar(i, null, 40f); Pagar(m, paga, "Te pagaron"); });
            if (copec || bar || super) return;
            Lugar a = Destino(l); if (a == null) return; bool tomado = false; int premio = 3 + (int)(V2.Dist(l.Entrada, a.Entrada) / 90f); string pide = "Llevar un pedido a " + a.Nombre + " (" + premio + " lucas)";
            S.Interactua("reparto", p + (Mate.Dir(l.RumboEntrada) * 2.4f).Con(0f), 1.6f, 0.8f, m => !tomado && m.Jugador >= 0 && m.Disponible() && m.Cargando == 0 && !LlevaPedido(m) ? pide : null, m =>
            { tomado = true; repartos.Add(new Reparto { M = m, A = a, Paga = premio, Queda = 150f }); S.Telefono(m, "Reparto", a.Nombre, "Está " + AyudaLugares.Hacia(m.Pos, a.Entrada.Con(0f)) + ". Tienes 2 minutos y medio"); });
        }
        bool LlevaPedido(Monito m) { for (int i = 0; i < repartos.Count; i++) if (repartos[i].M == m) return true; return false; }
        Lugar Destino(Lugar de) { Lugar r = null; int n = 0; foreach (Lugar l in S.Mundo.Lugares) { float d = V2.Dist(l.Entrada, de.Entrada); if (l != de && d > 60f && d < 320f && S.Azar.Entre(0, ++n) == 0) r = l; } return r; }
        void TickRepartos(float dt)
        {
            for (int i = repartos.Count - 1; i >= 0; i--)
            {
                Reparto r = repartos[i]; r.Queda -= dt;
                if (r.M.EnPie && V2.Dist(r.M.Pos.XZ, r.A.Entrada) < 6f) { Pagar(r.M, r.Paga, "Pedido entregado:"); repartos.RemoveAt(i); }
                else if (r.Queda <= 0f || !r.M.Vivo || r.M.Llego) { if (r.Queda <= 0f) S.Toast(r.M, "Te comiste el pedido. No hay paga", 2); repartos.RemoveAt(i); }
            }
        }

        void PonerCargador(V3 p)
        {
            Interactuable i = null; i = S.Interactua("cargador", p, 1.8f, 4f, m => m.Disponible() && m.Cargando == 0 && m.Bateria < 95f && Libre(i, m) ? "Enchufar el celular" : null, m =>
            { Ocupar(i, m, 15f); m.Bateria = Math.Min(100f, m.Bateria + 45f); S.Sonido("mensaje", m.Pos, 0.6f, 10f); S.Toast(m, "+45 de batería", 1); });
        }

        // ---------- velatón ----------
        /// <summary>La Rotonda Los Trapenses se llena de velas por los que murieron en el proceso. Prender una hace bien.</summary>
        void PonerVelas()
        {
            velas = true; if ((S.Run.Mods & Modificador.Velaton) == 0) return; Lugar l = null;
            foreach (Lugar x in S.Mundo.Lugares) if (Tiene(x, "velaton") || x.Id.Contains("rotonda") && (l == null || x.Id.Contains("trapenses"))) l = x; if (l == null) return;
            V2 c = l.Entrada; int ya = 0; foreach (Objeto o in S.Objetos) if (o.Tipo == TipoObjeto.Vela && V2.Dist(o.Pos.XZ, c) < 25f) ya++; for (int i = ya; i < 14; i++) { V2 q = S.Mundo.Caminable(c + Mate.Dir(i * Mate.DosPI / 14f) * 3.2f); S.CrearObjeto(TipoObjeto.Vela, q.Con(S.Mundo.Suelo(q.X, q.Z, 2f)), -1f); }
            c = S.Mundo.Caminable(c); V3 p = c.Con(S.Mundo.Suelo(c.X, c.Z, 2f)); int k = 0; Interactuable v = null; v = S.Interactua("velaton", p, 4.5f, 1.5f, m => m.Disponible() && m.Cargando == 0 && Libre(v, m) ? "Prender una vela" : null, m =>
            {
                Ocupar(v, m, 9999f); m.Poner("regenera", 12f, 3f); m.Curar(-15f); m.DarPila(50f); m.Recarga = 0f; S.CrearObjeto(TipoObjeto.Vela, m.Pos, -1f, m.Id); S.Visual("luz", m.Pos, 3f); S.Sonido("magia", m.Pos);
                string id = S.Run.Caidos.Count > 0 ? S.Run.Caidos[k++ % S.Run.Caidos.Count].Split('|')[0] : ""; FichaJugable f = S.Fichas.Jugable(id); S.Toast(m, f != null ? "Una vela por " + f.Nombre + ". Volviste con todo" : "Volviste con todo", 1);
            });
        }

        public override void Tick(float dt)
        {
            if (!velas) PonerVelas();
            TickRepartos(dt); TickNoches(dt); TickDescansos(dt); TickCargar();
        }
        public override void Despues(float dt) { DespuesCargar(); }
    }
}
