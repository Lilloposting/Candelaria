using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Lo que se puede hacer en cada lugar: comprar o robar, juntar lucas, trabajar un rato, apostar, cargar el celular, prender velas. Los que venden caminando llevan su caja con ellos. Bancas, refugios y dormir afuera están en ModuloLugares.Descanso.cs.
    /// Interactuable.Tipo: tienda, cajero, pega, reparto, apuesta, cargador, refugio, velaton, banca, visita.
    /// </summary>
    public sealed partial class ModuloLugares : Modulo
    {
        /// <summary>Un lugar que vende.</summary>
        sealed class Venta { public Interactuable I; public string Id; public int Robos; }
        sealed class Reparto { public Monito M; public Lugar A; public int Paga; public float Queda; }

        readonly List<Venta> ventas = new List<Venta>(); readonly List<Reparto> repartos = new List<Reparto>();
        readonly Dictionary<long, float> usos = new Dictionary<long, float>();      // (interactuable, monito) → desde cuándo se puede usar de nuevo
        bool descuento, velas; readonly List<V2> ruta = new List<V2>();

        protected override void AlConectar()
        {
            S.AlMensaje += (slot, m) =>
            {
                if (S.Fase != Fase.Run || m.Tipo != "tienda" && m.Tipo != "pasar_plata") return; Monito x = S.MonitoDe(slot); if (x == null || !x.EnPie) return;
                if (m.Tipo == "tienda") Comprar(x, m.Txt, m.A); else PasarPlata(x, S.Buscar(m.A) as Monito, (int)m.N);
            };
            S.AlAviso += (clave, quien, txt) => { if (clave == "descuento") descuento = true; else if (clave == "invita_noche" && quien is Monito) Invitar((Monito)quien, txt); };
            S.AlHerir += (c, quien, dano, causa) => { Monito m = c as Monito; if (m != null && quien != null) Pararse(m); };
            S.AlTerminar += m => { if (m.Donde == "" && EnBanca(m)) m.Donde = "banca"; };
        }
        public override void TerminarRun()
        {
            ventas.Clear(); repartos.Clear(); usos.Clear(); descansos.Clear(); noches.Clear(); descuento = velas = false;
        }
        public override void IniciarRun()
        {
            foreach (Lugar l in S.Mundo.Lugares) { int n = S.Interactuables.Count; Abrir(l); for (; n < S.Interactuables.Count; n++) S.Interactuables[n].LugarId = l.Id; }
            for (int i = 0; i < S.Mundo.Bancas.Count; i++) PonerBanca(S.Mundo.Bancas[i], i == 0);
            TirarPlata();
        }
        /// <summary>10 a 16 lucas botadas en montoncitos de 1 a 3, a los lados del camino de cada uno a su casa (así siempre hay alguna a mano), nunca en la misma salida de la disco.</summary>
        void TirarPlata()
        {
            Lugar c = S.Mundo.BuscarLugar("candelaria"); V2 de = c != null ? c.Entrada : new V2(0, 0); int quedan = S.Azar.Entre(10, 17);
            while (quedan > 0)
            {
                CasaAmigo a = S.Monitos.Count > 0 ? S.Mundo.BuscarCasa(S.Azar.Uno(S.Monitos).Ficha.Id) : null; if (a == null && S.Mundo.Casas.Count > 0) a = S.Azar.Uno(S.Mundo.Casas); ruta.Clear();
                bool hay = a != null && S.Mundo.Ruta(de, a.Reja, ruta, ModoRuta.Calle) && ruta.Count > 0; V2 p = de;
                for (int k = 0; k < 5 && (k == 0 || c != null && V2.Dist(p, de) < Reglas.SalidaCosas); k++) { p = hay ? DelCamino(de, S.Azar.Entre(0.05f, 0.95f)) : de; p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, p, 3f, 30f)); }
                if (S.Mundo.SoloAuto(p.X, p.Z) || c != null && V2.Dist(p, de) < Reglas.SalidaCosas) p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, de, Reglas.SalidaCosas + 10f, Reglas.SalidaCosas + 80f));
                int n = Math.Min(quedan, S.Azar.Entre(1, 4)); quedan -= n; S.CrearObjeto(TipoObjeto.Item, p.Con(S.Mundo.Suelo(p.X, p.Z, 2f) + 0.05f), -1f, 0, Cosas.Lucas).Cantidad = n;
            }
        }
        V2 DelCamino(V2 de, float t)
        {
            float l = 0f; V2 p = de; for (int i = 0; i < ruta.Count; i++) { l += V2.Dist(p, ruta[i]); p = ruta[i]; } l *= t; p = de;
            for (int i = 0; i < ruta.Count; i++) { float d = V2.Dist(p, ruta[i]); if (d >= l) return V2.Mezcla(p, ruta[i], l / Math.Max(0.01f, d)); l -= d; p = ruta[i]; } return p;
        }

        // ---------- qué hay en cada lugar ----------
        static bool Tiene(Lugar l, params string[] funciones) { foreach (string f in funciones) if (l.Hace(f)) return true; return false; }
        /// <summary>Punto caminable frente al lugar; k corre el puesto hacia un lado para que no se pisen los carteles.</summary>
        V3 Puesto(Lugar l, int k) { V2 d = Mate.Dir(l.RumboEntrada), p = S.Mundo.Caminable(l.Entrada + d.Derecha * (((k & 1) == 1 ? 1f : -1f) * ((k + 1) / 2) * 2.8f)); return p.Con(S.Mundo.Suelo(p.X, p.Z, 2f)); }
        void Abrir(Lugar l)
        {
            string q = CatalogoItems.Normal(l.Id + " " + l.Tipo + " " + l.Nombre); bool farmacia = Tiene(l, "farmacia"), vende = farmacia || Tiene(l, "compra", "cura", "tienda"); int k = 0;
            bool copec = CatalogoItems.Algo(q, "copec", "shell", "petro", "bencin"), hay = vende;
            if (vende) PonerVenta(l.Id, l.Nombre, Puesto(l, k++));
            if (Tiene(l, "cajero") || CatalogoItems.Algo(q, "pronto", "portal", "vivo", "lider", "jumbo")) PonerCajero(Puesto(l, k++));
            if (copec) PonerCargador(Puesto(l, k++));
            if (Tiene(l, "apuesta") || l.Tipo == "bar" || l.Tipo == "deporte" && Tiene(l, "evento")) PonerApuesta(l, Puesto(l, k++));
            if (Tiene(l, "refugio")) PonerRefugio(l, Puesto(l, k++));
            if (Tiene(l, "pega") || vende && !farmacia) PonerPega(l, q, copec, Puesto(l, k++));
            if (Tiene(l, "banca") && !HayBanca(l.Entrada)) PonerBanca(Puesto(l, k++), false);
            if (!hay && !Tiene(l, "refugio", "pega")) PonerVisita(l, Puesto(l, k));       // sin plata no se puede apostar: que igual haya algo que hacer
        }
        /// <summary>Lo que no vende ni presta nada igual sirve para pasar el rato: una vez por persona. Donde es peligroso, a veces te sacan.</summary>
        void PonerVisita(Lugar l, V3 p)
        {
            bool feo = Tiene(l, "peligro"), inicio = Tiene(l, "inicio"); string txt = Tiene(l, "mirador") ? "Mirar el pueblo desde arriba" : inicio ? "Tratar de entrar de nuevo" : feo ? "Colarse en " + l.Nombre : Tiene(l, "evento") ? "Ver qué pasa en " + l.Nombre : Tiene(l, "hito") ? "Sacarse una foto" : "Dar una vuelta por " + l.Nombre;
            Interactuable i = null; i = S.Interactua("visita", p, 2.4f, 3f, m => m.Disponible() && m.Cargando == 0 && Libre(i, m) && !(inicio && S.TFase < Reglas.SalidaQuieta) ? txt : null, m =>          // volver a la disco tiene gracia cuando uno ya se fue, no recién salido
            {
                Ocupar(i, m, 9999f); S.Parada(m, l.Id); m.DarPila(40f); if (l.Gag != "") S.Toast(m, l.Gag, 0);
                if (feo && S.Azar.Prob(0.3f)) { S.Sonido("grito", p, 0.8f); S.Danar(m, null, 12f, "lo sacaron de " + l.Nombre); S.Flop(m, (Mate.Dir(l.RumboEntrada) * 6f).Con(3f), 1.4f); S.Toast(m, "Te sacaron volando", 2); } else if (S.Azar.Prob(0.25f)) Pagar(m, 1, "Encontraste una luca tirada");
            });
        }

        /// <summary>true si ese monito ya puede usar ese puesto otra vez.</summary>
        bool Libre(Interactuable i, Monito m) { float t; return !usos.TryGetValue(Clave(i, m), out t) || S.Tiempo >= t; }
        void Ocupar(Interactuable i, Monito m, float segundos) { usos[Clave(i, m)] = S.Tiempo + segundos; }
        static long Clave(Interactuable i, Monito m) { return (long)i.Id << 32 | (uint)(m != null ? m.Id : 0); }

        // ---------- comprar ----------
        void PonerVenta(string id, string nombre, V3 p)
        {
            Venta v = new Venta { Id = id }; string txt = "Comprar en " + nombre;
            v.I = S.Interactua("tienda", p, 2.2f, 0f, m => m.Disponible() && m.Cargando == 0 ? Vetado(m, v) ? m.Jugador >= 0 ? NoTeAtienden : null : txt : null, m => Atender(m, v)); v.I.LugarId = id; ventas.Add(v);
        }
        /// <summary>Los que venden caminando (la tía de los completos y el heladero) llevan su caja con ellos. Los que trae un encuentro no venden.</summary>
        void CajasAPie()
        {
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (n.Borrar || n.Dueno != 0 || n.Ficha.Id != "tia_completo" && n.Ficha.Id != "heladero") continue; bool ya = false; foreach (Venta v in ventas) ya |= v.I.Sigue == n.Id && !v.I.Borrar; if (ya) continue;
                PonerVenta(n.Ficha.Id, n.Ficha.Nombre, n.Pos); Interactuable c = ventas[ventas.Count - 1].I; c.Sigue = n.Id; c.Texto = Comprarle(n, c.Texto);
            }
        }
        static Func<Monito, string> Comprarle(Npc n, Func<Monito, string> t) { string txt = "Comprarle a " + n.Ficha.Nombre; return m => { string r = t(m); return n.Hostil || n.Es(Marca.Furiosa) || r == null ? null : r == NoTeAtienden ? r : txt; }; }
        const string NoTeAtienden = "No te atienden: te vieron wajear";
        /// <summary>Lo vieron wajear ahí, o lo vio el que vende caminando (ModuloWaja).</summary>
        bool Vetado(Monito m, Venta v) { return S.NoAtiende(m, v.I.Sigue != 0 ? S.Buscar(v.I.Sigue) as Npc : null, v.Id); }
        void Atender(Monito m, Venta v)
        {
            if (Vetado(m, v)) { S.Toast(m, NoTeAtienden, 2); S.Sonido("reja_falla", v.I.Pos, 0.4f, 10f); return; }
            if (m.Jugador < 0) { ComprarSolo(m, v); return; } if (Carta(v).Count == 0) { S.Toast(m, "Ya cerraron la caja", 0); return; }
            S.Emitir(new Evento { Tipo = TipoEvento.Tienda, Txt = v.Id, A = v.I.Id, Pos = v.I.Pos, Para = m.Jugador });
        }
        /// <summary>Los amigos de la IA compran lo que les hace falta. El que entra sin plata, a veces se lo echa a la mano.</summary>
        void ComprarSolo(Monito m, Venta v)
        {
            if (!Libre(v.I, m)) return; Ocupar(v.I, m, 20f); string quiere = null; int precio = 0;
            List<Oferta> l = Carta(v); foreach (Oferta o in l)
            {
                string t = o.Item.Tipo; if (CatalogoItems.PrecioPara(o.Precio, m.Curadera) > m.Plata || quiere != null) continue;
                if (o.Item.Id == "cura_peste" && m.Peste != "" || t == "comida" && m.Vida01 < 0.75f || t == "salud" && m.Vida01 < 0.6f && o.Item.Id == "curita" || o.Item.Id == "agua" && m.Curadera > 70f || o.Item.Id == "cafe" && m.Sueno > 60f) { quiere = o.Item.Id; precio = o.Precio; }
            }
            if (quiere == null && m.Plata >= 2 && l.Count > 0 && S.Azar.Prob(0.4f)) { Oferta o = S.Azar.Uno(l); if (o.Item.Tipo != "servicio" && CatalogoItems.PrecioPara(o.Precio, m.Curadera) <= m.Plata) { quiere = o.Item.Id; precio = o.Precio; } }      // un gustito
            if (quiere != null) Vender(m, v, quiere, precio); else if (m.Plata == 0 && l.Count > 0 && S.Azar.Prob(0.6f)) Robar(m, v, S.Azar.Uno(l).Item);
        }
        /// <summary>Mensaje "tienda" del cliente: compra una unidad, o se la echa a la mano si viene como "robar:item". La sala revisa que esté ahí y que se venda.</summary>
        void Comprar(Monito m, string item, int inter)
        {
            Venta v = null; foreach (Venta x in ventas) if (x.I.Id == inter && !x.I.Borrar) v = x; if (v == null || V3.Dist(v.I.Pos, m.Pos) > v.I.Radio + 2.5f) { S.Toast(m, "Acércate a la caja", 2); return; }
            if (Vetado(m, v)) { S.Toast(m, NoTeAtienden, 2); return; }
            bool roba = item.StartsWith("robar:", StringComparison.Ordinal); item = CatalogoItems.Normal(roba ? item.Substring(6) : item);
            foreach (Oferta o in Carta(v)) if (o.Item.Id == item) { if (roba) Robar(m, v, o.Item); else Vender(m, v, item, o.Precio); return; }
            S.Toast(m, "De eso no queda", 2);
        }
        List<Oferta> Carta(Venta v) { return CartaLugares.Ofertas(v.Id, S.Mundo, S.Run.Semilla, S.Run.Hora); }
        void Vender(Monito m, Venta v, string item, int precio)
        {
            if (m.Tiene("funado")) { S.Toast(m, "Te funaron por asociación: no te atienden", 2); return; }
            precio = CatalogoItems.PrecioPara(precio, m.Curadera); bool mitad = descuento && precio > 1; if (mitad) precio = (precio + 1) / 2;
            if (m.Tiene("monje")) precio = S.Azar.Prob(0.3f) ? 0 : precio * 2;                       // "esto es de mi viejo": a veces gratis, casi siempre el doble
            if (item == "vasito_cheddar" && m.Ficha.Id == "tuto") precio = 0;
            if (item == "cura_peste") { if (m.Peste == "") { S.Toast(m, "No tienes nada. Todavía", 0); return; } }
            else if (!m.Cabe(item)) { S.Toast(m, "Manos llenas: usa algo o bótalo con G", 2); return; }
            if (precio > 0 && S.Gratis(m, "tienda:" + v.Id)) precio = 0;
            if (!S.Pagar(m, precio)) { S.Toast(m, m.TieneBilletera ? "No alcanza: vale " + precio + " y tienes " + m.Plata : "Sin billetera no puedes pagar", 2); S.Sonido("reja_falla", v.I.Pos, 0.4f, 10f); return; }
            if (mitad) descuento = false; m.Compras++; S.Sonido("compra", v.I.Pos, 0.8f, 20f); ItemInfo i = CatalogoItems.Buscar(item);
            if (item == "cura_peste") { S.Parlante(v.I.Pos, "¡" + ModuloPestes.Nombre(m.Peste).ToUpperInvariant() + ", NÚMERO " + S.Azar.Entre(12, 90) + "!", 40f); S.Aviso("ruido", m, "40"); S.Aviso("curar_peste", m); }
            else { S.Dar(m, item, i.Usos); S.Toast(m, i.Nombre + (precio == 0 ? ": gratis" : ": −" + precio + (precio == 1 ? " luca" : " lucas")), 1); }
            S.Parada(m, v.Id); S.Aviso("compro", m, item);
        }
        /// <summary>Chance de que lo pillen: 35% base; menos si un amigo distrae al de la caja o nadie mira, más si ya robaron ahí, si va muy curado o si hay pacos.</summary>
        float Riesgo(Monito m, Venta v)
        {
            float r = 0.35f + 0.2f * v.Robos + (m.Curadera >= 75f ? 0.15f : 0f) - 0.02f * (m.Ficha.Suerte - 3); if (S.MonitoCerca(v.I.Pos, 4f, o => o != m) != null) r -= 0.15f;
            if (S.NpcCerca(v.I.Pos, 25f, n => n.Ficha.Clase == "autoridad") != null) r += 0.25f; else if (S.NpcCerca(v.I.Pos, 14f, n => n.Ficha.Clase != "tienda") == null) r -= 0.08f; return Mate.Limitar(r, 0.05f, 0.95f);
        }
        void Robar(Monito m, Venta v, ItemInfo i)
        {
            if (i.Tipo == "servicio") { S.Toast(m, "Eso no se puede robar", 2); return; } if (!m.Cabe(i.Id)) { S.Toast(m, "Manos llenas: usa algo o bótalo con G", 2); return; }
            float riesgo = Riesgo(m, v); v.Robos++; S.Parada(m, v.Id); if (S.Azar.Prob(riesgo)) { S.Aviso("pillado", m, v.Id); S.Preso(m); return; }
            S.Dar(m, i.Id); S.Toast(m, "Nadie vio nada: " + i.Nombre.ToLowerInvariant(), 1); S.Aviso("robo", m, i.Id);
        }
        /// <summary>Mensaje "pasar_plata": le pasa lucas de la mano a un amigo que esté al lado.</summary>
        void PasarPlata(Monito m, Monito a, int lucas)
        {
            if (a == null || a == m || !a.EnPie || lucas <= 0 || V3.Dist(a.Pos, m.Pos) > 3f) return; if (!a.Cabe(Cosas.Lucas)) { S.Toast(m, a.Ficha.Nombre + " no tiene dónde guardarla", 2); return; }
            lucas = Math.Min(lucas, m.Plata); if (lucas <= 0 || !S.Pagar(m, lucas)) { S.Toast(m, "No tienes ni una luca", 2); return; } S.DarPlata(a, lucas); S.Toast(a, "Te las pasó " + m.Ficha.Nombre, 1);
        }

        // ---------- plata ----------
        /// <summary>Paga a la billetera. Si no tiene dónde guardarla, queda en el suelo.</summary>
        void Pagar(Monito m, int lucas, string porQue)
        {
            S.Toast(m, porQue, 1); S.Visual("billetes", m.Pos, lucas); if (m.Cabe(Cosas.Lucas) && S.DarPlata(m, lucas)) return;
            S.CrearObjeto(TipoObjeto.Item, m.Pos + (Mate.Dir(m.Rumbo) * 1.4f).Con(0.05f), -1f, m.Id, Cosas.Lucas).Cantidad = lucas;
        }
        /// <summary>Nadie tiene saldo, pero a veces a alguien se le quedó algo en la bandeja.</summary>
        void PonerCajero(V3 p)
        {
            int quedan = 2; Interactuable i = null; i = S.Interactua("cajero", p, 1.8f, 2.5f, m => (S.Run.Mods & Modificador.CorteDeLuz) == 0 && m.Disponible() && m.Cargando == 0 && Libre(i, m) ? "Revisar el cajero" : null, m =>
            {
                Ocupar(i, m, 9999f); S.Aviso("ruido", m, "10"); if (quedan <= 0 || S.Azar.Prob(0.5f)) { S.Toast(m, "Saldo insuficiente. Se fue todo en la disco", 2); S.Sonido("reja_falla", p, 0.6f, 15f); return; }
                quedan--; Pagar(m, S.Azar.Entre(1, 4), "A alguien se le quedó la plata en la bandeja");
            });
        }

        void PonerApuesta(Lugar l, V3 p)
        {
            bool partido = l.Tipo == "deporte"; string txt = partido ? "Apostarle 2 lucas al partido" : "Cachipún por 2 lucas", pobre = txt + " (no alcanza)";
            int caja = 14; Interactuable i = null; i = S.Interactua("apuesta", p, 2f, 1.5f, m => m.Disponible() && m.Cargando == 0 && Libre(i, m) ? caja <= 0 ? "Se quedaron sin plata" : m.Plata < 2 ? pobre : txt : null, m =>
            {
                if (caja <= 0 || !S.Pagar(m, 2)) return; Ocupar(i, m, 3f); S.Parada(m, l.Id);
                float gana = 0.42f + 0.03f * m.Ficha.Suerte + (m.Ficha.Id == "tfer" && !partido ? 0.12f : 0f);
                if (S.Azar.Prob(gana)) { caja -= 2; Pagar(m, 4, partido ? "¡Ganó tu equipo!" : "Le ganaste al cachipún"); S.Visual("confeti", m.Pos); } else { S.Sonido("risa", p, 0.8f, 20f); S.Toast(m, partido ? "Gol del otro equipo en el 90" : "Papel. Él sacó tijera", 2); }
            });
        }
        /// <summary>Trabajos cortos: mantener apretado un rato por una luca o dos. Además, un pedido para llevar a otro lugar.</summary>
        /// <summary>Un local a pasos de la disco (Líquidos, la Petro): sus pegas esperan a que el grupo se haya ido un rato, para que la salida no sea un tablero de botones.</summary>
        bool AlLadoDeLaDisco(Lugar l) { Lugar c = S.Mundo.BuscarLugar("candelaria"); return c != null && c != l && V2.Dist(c.Entrada, l.Entrada) < Reglas.SalidaRadio; }
        void PonerPega(Lugar l, string q, bool copec, V3 p)
        {
            bool bar = l.Tipo == "bar" || l.Tipo == "disco", super = CatalogoItems.Algo(q, "jumbo", "lider", "super", "mall"), lado = AlLadoDeLaDisco(l);
            string txt = copec ? "Limpiar un parabrisas" : bar ? "Lavar unos vasos" : super ? "Juntar los carros" : "Barrer la entrada"; float dura = copec ? 5f : super ? 8f : 6f; int paga = super ? 2 : 1, quedan = 2;
            txt += " (" + paga + (paga == 1 ? " luca)" : " lucas)"); Interactuable i = null;
            i = S.Interactua("pega", p, 1.8f, dura, m => quedan > 0 && m.Disponible() && m.Cargando == 0 && Libre(i, null) && !(lado && S.TFase < Reglas.SalidaQuieta) ? txt : null, m => { quedan--; Ocupar(i, null, 40f); S.Parada(m, l.Id); Pagar(m, paga, "Buena pega"); });
            if (copec || bar || super) return;
            Lugar a = Destino(l); if (a == null) return; bool tomado = false; int premio = 2 + (int)(V2.Dist(l.Entrada, a.Entrada) / 150f); string pide = "Llevar un pedido a " + a.Nombre + " (" + premio + " lucas)";
            S.Interactua("reparto", p + (Mate.Dir(l.RumboEntrada) * 2.4f).Con(0f), 1.6f, 0.8f, m => !tomado && m.Jugador >= 0 && m.Disponible() && m.Cargando == 0 && !LlevaPedido(m) && !(lado && S.TFase < Reglas.SalidaQuieta) ? pide : null, m =>
            { tomado = true; repartos.Add(new Reparto { M = m, A = a, Paga = premio, Queda = 150f }); S.Telefono(m, "Reparto", a.Nombre, "Está " + AyudaLugares.Hacia(m.Pos, a.Entrada.Con(0f)) + ". Tienes 2 minutos y medio"); });
        }
        bool LlevaPedido(Monito m) { for (int i = 0; i < repartos.Count; i++) if (repartos[i].M == m) return true; return false; }
        Lugar Destino(Lugar de) { Lugar r = null; int n = 0; foreach (Lugar l in S.Mundo.Lugares) { float d = V2.Dist(l.Entrada, de.Entrada); if (l != de && d > 60f && d < 320f && S.Azar.Entre(0, ++n) == 0) r = l; } return r; }
        void TickRepartos(float dt)
        {
            for (int i = repartos.Count - 1; i >= 0; i--)
            {
                Reparto r = repartos[i]; r.Queda -= dt;
                if (r.M.EnPie && V2.Dist(r.M.Pos.XZ, r.A.Entrada) < 6f) { S.Parada(r.M, r.A.Id); Pagar(r.M, r.Paga, "Pedido entregado"); repartos.RemoveAt(i); }
                else if (r.Queda <= 0f || !r.M.Vivo || r.M.Llego) { if (r.Queda <= 0f) S.Toast(r.M, "Te comiste el pedido. No hay paga", 2); repartos.RemoveAt(i); }
            }
        }

        void PonerCargador(V3 p)
        {
            Interactuable i = null; i = S.Interactua("cargador", p, 1.8f, 4f, m => m.Disponible() && m.Cargando == 0 && m.TieneCelular && m.Bateria < 95f && Libre(i, m) ? "Enchufar el celular" : null, m =>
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
                Ocupar(v, m, 9999f); m.Poner("regenera", 12f, 3f); m.Curar(-15f); m.DarPila(50f); m.Recarga = 0f; S.Parada(m, l.Id); S.CrearObjeto(TipoObjeto.Vela, m.Pos, -1f, m.Id); S.Visual("luz", m.Pos, 3f); S.Sonido("magia", m.Pos);
                string id = S.Run.Caidos.Count > 0 ? S.Run.Caidos[k++ % S.Run.Caidos.Count].Split('|')[0] : ""; FichaJugable f = S.Fichas.Jugable(id); S.Toast(m, f != null ? "Una vela por " + f.Nombre + ". Volviste con todo" : "Volviste con todo", 1);
            }); v.Prioridad = 1; v.LugarId = l.Id;
        }

        public override void Tick(float dt)
        {
            if (!velas) PonerVelas(); if (S.Tick % 30 == 11) CajasAPie();
            TickRepartos(dt); TickNoches(dt); TickDescansos(dt);
        }
    }
}
