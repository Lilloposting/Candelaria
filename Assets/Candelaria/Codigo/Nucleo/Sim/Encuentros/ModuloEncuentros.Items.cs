using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Los items nuevos de la carta: usarlos, los que se lanzan (solo los que ModuloItems no conoce) y los que funcionan solos. Encuentros corre antes que Items, así que estos no le llegan.</summary>
    public sealed partial class ModuloEncuentros
    {
        sealed class Tiro { public Objeto O; public V3 De, A; public float T, Dura; public Monito Quien; }
        sealed class Carrito { public Objeto O; public Monito M; public float Queda; }
        struct Picado { public Monito M; public float T; public bool Tomo; }
        readonly List<Tiro> tiros = new List<Tiro>(); readonly List<Carrito> carritos = new List<Carrito>(); readonly List<Picado> picados = new List<Picado>(); readonly Dictionary<int, float> recargas = new Dictionary<int, float>(), bolsas = new Dictionary<int, float>(), chicleDeTala = new Dictionary<int, float>(); readonly HashSet<int> brillan = new HashSet<int>(), quemadas = new HashSet<int>();
        readonly List<Npc> seguidores = new List<Npc>(); readonly HashSet<long> picadas = new HashSet<long>();
        int ventasAceite, pideCheddar; float tCheddar; bool hayPiscina;

        void LimpiarItems() { tiros.Clear(); carritos.Clear(); picados.Clear(); recargas.Clear(); bolsas.Clear(); chicleDeTala.Clear(); brillan.Clear(); quemadas.Clear(); seguidores.Clear(); picadas.Clear(); ventasAceite = pideCheddar = 0; tCheddar = 0f; hayPiscina = true; }
        void PartirItems()
        {
            LimpiarItems(); Lugar mc = S.Mundo.BuscarLugar("mcdonalds");
            if (mc != null) { V2 p = S.Mundo.Caminable(mc.Entrada - Mate.Dir(mc.RumboEntrada).Derecha * 2.2f); Interactuable i = S.Interactua("piscina_cheddar", p.Con(S.Mundo.Suelo(p.X, p.Z, 2f)), 1.8f, 1.5f, m => hayPiscina && S.Tiempo >= tCheddar && Libre(m) ? "Preguntar por la piscina de cheddar" : null, PedirCheddar); i.LugarId = mc.Id; }
            foreach (string id in CartaLugares.Bencineras)
            {
                Lugar l = S.Mundo.BuscarLugar(id); if (l == null) continue; int k = l.Indice; V2 p = S.Mundo.Caminable(l.Entrada + Mate.Dir(l.RumboEntrada).Derecha * 5.6f);
                Interactuable i = S.Interactua("vender_aceite", p.Con(S.Mundo.Suelo(p.X, p.Z, 2f)), 2.2f, 0.8f, m => ventasAceite < 4 && Libre(m) && m.TieneItem("aceite_oliva") ? Compran[Aceite(k)] : null, m => { int n = Aceite(k); if (ventasAceite >= 4 || !S.Quitar(m, "aceite_oliva")) return; ventasAceite++; S.DarPlata(m, n); S.Toast(m, "Buy high, sell low: vendiste a " + n, 1); S.Sonido("compra", m.Pos); }); i.LugarId = id;
            }
        }
        static readonly string[] Compran = Precios(); static string[] Precios() { string[] r = new string[12]; for (int i = 0; i < r.Length; i++) r[i] = "Vender el aceite de oliva (" + i + (i == 1 ? " luca)" : " lucas)"); return r; }
        int Aceite(int lugar) { return Math.Max(1, CartaLugares.PrecioAceite(S.Run.Semilla, S.Run.Hora, lugar) - 1); }
        /// <summary>No sale en la pantalla: hay que insistir. Desde la tercera vez, una de cada cuatro.</summary>
        void PedirCheddar(Monito m)
        {
            tCheddar = S.Tiempo + 4f; pideCheddar++; if (pideCheddar < 3 || !S.Azar.Prob(0.25f)) { S.Toast(m, pideCheddar == 1 ? "\"Ya no existe la piscina de cheddar\"" : pideCheddar == 2 ? "\"Le dije que ya no existe\"" : "\"...voy a preguntar atrás. No\"", 0); return; }
            if (!S.Pagar(m, 6)) { S.Toast(m, "\"...queda una. Son 6 lucas.\" Y no te alcanza", 2); return; } hayPiscina = false; DarOBotar(m, "piscina_cheddar"); S.Toast(m, "\"Queda una. Usted no la vio\"", 1); S.Aviso("compro", m, "piscina_cheddar");
        }

        // ---------- usar ----------
        static readonly string[] Pasan = { "agua", "agua_litro_medio", "bebida", "fanta", "cafe", "monster", "suero", "helado" };        // lo que quita la picante, además de todo trago
        public override bool UsarItem(Monito m, string item, ref bool gasta)
        {
            if (Array.IndexOf(Pasan, Cosas.Tipo(item)) >= 0) AlTomarAlgo(m); Monito a; switch (Cosas.Tipo(item))
            {
                case "vasito_cheddar": Comer(m, 0f, 0f, 0f); m.Poner("bajon", 60f, 1.4f); S.Toast(m, "La próxima comida cura 40% más", 1); return true;
                case "cajita_feliz": { Comer(m, 10f, 0f, 0f); float r = S.Azar.F(); string j = m.Ficha.Id == "beals" ? "linterna_buena" : r < 0.4f ? "bocina" : r < 0.7f ? "linterna_buena" : "cono"; S.Quitar(m, item); gasta = false; DarOBotar(m, j); S.Toast(m, j == "bocina" ? "Traía una bocina" : j == "cono" ? "Traía un cono" : "Traía una linterna", 1); return true; }
                case "empanada": Comer(m, 20f, 0f, 0f); return true;
                case "siete_carnes":
                    { int n = 0; foreach (Monito o in S.Monitos) if (o != m && o.EnPie && !o.Fantasma && n < 3 && V3.Dist(o.Pos, m.Pos) < 3f) { n++; Comer(o, 30f, 0f, 0f); o.Poner("lento", 8f, 0.9f); S.Toast(o, m.Ficha.Nombre + " te convidó de las 7 carnes", 1); } if (n > 0) { Comer(m, 30f, 0f, 0f); m.Poner("lento", 8f, 0.9f); } else { Comer(m, 80f, 0f, 0f); m.Poner("lento", 15f, 0.7f); S.Toast(m, "Una hazaña. No puedes ni caminar", 0); } return true; }
                case "balde_champions": a = Cerca(m, 8f); Comer(m, a != null ? 8f : 4f, 0f, 0f); if (a == null) S.Decir(m, "Comer KFC solo es lo más triste que hay"); if (Quedan(m) <= 1) { S.Quitar(m, item); gasta = false; DarOBotar(m, "cono"); S.Toast(m, "Se acabó. El balde queda de casco", 0); } return true;
                case "picante": Comer(m, 15f, 0f, 0f); m.Poner("rapido", 8f, 1.3f); m.Poner("picante", 8f); picados.Add(new Picado { M = m, T = 12f }); S.Visual("vapor", m.Pos, 8f, m.Id); S.Toast(m, "PICA. Toma algo en 12 segundos", 2); return true;
                case "combo_499": Comer(m, 35f, 0f, 20f); return true;
                case "pizza": { bool q = S.Azar.Prob(0.25f); Comer(m, q ? m.Ficha.Id == "tfer" ? 20f : 4f : 10f, -8f, 0f); if (q) S.Toast(m, "Esta salió quemada", 0); return true; }
                case "miguelayo":
                    { float r = S.Azar.F(); if (r < 0.40f) Comer(m, 50f, 0f, 0f); else if (r < 0.65f) { Comer(m, 30f, 0f, 0f); m.Poner("marcada", 10f); S.Toast(m, "Quedaste con mayo en la cara: te ven de lejos", 2); } else if (r < 0.85f) { Comer(m, 25f, 0f, 0f); S.Toast(m, "Esto no es un miguelayo. Es una burga", 0); } else { Comer(m, 0f, 0f, 0f); S.DarPlata(m, 9); S.Toast(m, "¡Miguelayo de oro! +9 lucas", 1); S.Visual("billetes", m.Pos); } return true; }
                case "torta": foreach (Monito o in S.Monitos) if (o.EnPie && !o.Fantasma && V3.Dist(o.Pos, m.Pos) < 3f) Comer(o, 12f, 0f, 0f); if (m.Ficha.Id != "valde") { a = Cerca(m, 3f, "valde"); if (a != null && Quedan(m) > 1) { S.Quitar(m, item); S.Decir(a, "Ese pedazo era mío"); } } return true;
                case "trencito": m.Poner("regenera", 8f, 1.5f); S.Sonido("comer", m.Pos, 0.5f, 12f); a = Cerca(m, 2f); if (a != null) a.Poner("regenera", 8f, 1.5f); return true;
                case "tequila": if (S.Azar.Prob(0.5f)) { S.Tomar(m, 30f, "tequila"); S.Sonido("grito", m.Pos); S.Aviso("ruido", m, "25"); Aturdir(m.Pos, 6f, 1.5f); S.Toast(m, "Era tequila tequila", 2); } else { S.Tomar(m, 8f, "tequila"); S.Curar(m, 15f); S.Toast(m, "Era de chocolate", 1); } return true;
                case "pipeno":
                    if (!m.TieneItem("helado")) { S.Tomar(m, 15f, "pipeno"); return true; } S.Quitar(m, m.Items[m.CasillaDe("helado")]); S.Tomar(m, 35f, "terremoto"); S.Sonido("trueno", m.Pos, 0.8f); S.Visual("onda", m.Pos, 5f); S.Aviso("ruido", m, "30"); S.Toast(m, "¡TERREMOTO!", 1);
                    foreach (Npc n in S.Npcs) if (Mala(n) && V3.Dist(n.Pos, m.Pos) < 5f) { if (n.Ficha.Clase == "jefa") n.Poner("lento", 2f, 0.6f); else S.Flop(n, new V3(0, 3f, 0), 2f); } return true;
                case "fanta": if (m.TieneItem("chela")) { S.Quitar(m, m.Items[m.CasillaDe("chela")]); S.Tomar(m, 6f, "fanschop"); Comer(m, 15f, 0f, 30f); S.Toast(m, "Fanschop. Un clásico", 1); } else Comer(m, 0f, 0f, 40f); S.Sonido("tomar", m.Pos, 0.6f, 12f); return true;
                case "chicles":
                    m.Poner("aliento", 60f); S.Sonido("comer", m.Pos, 0.4f, 10f); S.Toast(m, "Aliento de menta: 60 segundos sin oler a nada", 1); if (m.Ficha.Id == "tala" && !chicleDeTala.ContainsKey(m.Id)) { chicleDeTala[m.Id] = 1f; gasta = false; S.Decir(m, "Este ya lo había guardado"); } return true;       // Tala saca 5: el primero no se gasta
                case "perfume":
                    { bool otra = m.Tiene("perfumado"); m.Poner("aliento", 30f); m.Poner("perfumado", 6f); S.Visual("vapor", m.Pos); Npc mina = S.NpcCerca(m.Pos, 4f, n => n.Ficha.Clase == "mina"); if (mina != null) { mina.Poner("encantada", 5f); S.Visual("corazones", mina.Pos); S.Decir(mina, "¿Qué perfume es ese?"); } if (otra) { a = Cerca(m, 6f); if (a != null) S.Decir(a, "Cof, cof. ¿Te bañaste en eso?"); S.Aviso("ruido", m, "10"); } return true; }
                case "bolsa_waja": gasta = false; S.Toast(m, "Se usa sola cuando te vayas de waja", 0); return false;
                case "bolsa_llena": gasta = false; TirarA(m, item); return true;
                case "velas": S.CrearObjeto(TipoObjeto.Vela, m.Pos, 25f, m.Id, "velas").Radio = 4f; S.Visual("luz", m.Pos, 4f); S.Sonido("magia", m.Pos, 0.4f, 12f); return true;
                case "mota":
                    if (m.Curadera > 75f) { m.Poner("palida", 7f); S.Toast(m, "Te dio la pálida", 2); S.Decir(m, "Me siento raro. Me siento. Me senté"); } m.Poner("volado", 40f); m.Poner("bajon", 40f, 1.6f); S.Visual("humo", m.Pos + new V3(0, 1.6f, 0), 3f, m.Id); S.Toast(m, "Quedaste volado: todo más suave y con harta hambre", 1); S.Aviso("volado", m); return true;
                case "oregano": m.Poner("aderezo", 600f, 8f); S.Toast(m, "Era orégano. La próxima comida cura +8", 0); if (Cerca(m, 10f, "pablo") != null) S.Decir(Cerca(m, 10f, "pablo"), "¡Bota esa wea en la carne!"); return true;
                case "piscina_cheddar": foreach (Monito o in S.Monitos) if (o.EnPie && !o.Fantasma && V3.Dist(o.Pos, m.Pos) < 3f) { Comer(o, 25f, 0f, 0f); if (o != m) S.Toast(o, "Untaste en la piscina de " + m.Ficha.Nombre, 1); } return true;
            }
            return false;
        }
        /// <summary>Come: la vida se multiplica por el bajón (el vasito dura una comida, el de volado lo que dure) y el orégano suma 8.</summary>
        void Comer(Monito m, float vida, float curadera, float pila)
        {
            if (vida > 0f) { float k = m.Fuerza("bajon", 1f), extra = m.Fuerza("aderezo", 0f); if (k > 1f && k < 1.5f) m.Sacar("bajon"); if (extra > 0f) m.Sacar("aderezo"); S.Curar(m, vida * k + extra); S.Despabilar(m, vida * 0.25f); }
            if (curadera != 0f) m.Curadera = Mate.Limitar(m.Curadera + curadera, Math.Min(m.Curadera, Reglas.CuraderaPiso), 100f); m.Mov.Pila = Mate.Limitar(m.Mov.Pila + pila, 0f, Reglas.PilaMax); S.Sonido("comer", m.Pos, 0.7f, 12f);
        }
        static int Quedan(Monito m) { return m.Cantidad[m.Casilla]; }
        Monito Cerca(Monito m, float radio, string ficha = null) { Monito r = null; float md = radio; foreach (Monito o in S.Monitos) if (o != m && o.EnPie && !o.Fantasma && o.Mov.Estado != Estado.EnAuto && (ficha == null || o.Ficha.Id == ficha)) { float d = V3.Dist(o.Pos, m.Pos); if (d < md) { md = d; r = o; } } return r; }
        static bool Mala(Npc n) { return n.Hostil && !n.Borrar && !(n.Mente is Encuentro); }
        void Aturdir(V3 p, float radio, float seg) { foreach (Npc n in S.Npcs) if (Mala(n) && n.Ficha.Clase != "jefa" && V3.Dist(n.Pos, p) < radio) S.Aturdir(n, seg); }

        // ---------- lanzar ----------
        void TirarA(Monito m, string item)
        {
            if (!S.Quitar(m, item)) return; V2 d = Mate.Dir(m.Ent.Rumbo), p = m.Pos.XZ + d * 8f; Npc q = Cosas.Tipo(item) == "empanada" ? S.NpcCerca(m.Pos, 11f, n => n.Ficha.Id == "quiltro" && V2.Punto((n.Pos.XZ - m.Pos.XZ).Normal, d) > 0.5f) : null; if (q != null) p = q.Pos.XZ;
            Objeto o = S.CrearObjeto(TipoObjeto.Proyectil, m.Pos + new V3(0, 1.3f, 0), -1f, m.Id, item); Tiro t = new Tiro { O = o, De = o.Pos, A = p.Con(S.Mundo.Suelo(p.X, p.Z, m.Pos.Y + 1f)), Quien = m }; t.Dura = Math.Max(0.25f, V3.Dist(t.De, t.A) / 11f); tiros.Add(t); S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = item, N = 3, Pos = m.Pos, Para = -1, Radio = 40f });
        }
        void Aterriza(Tiro t)
        {
            Objeto o = t.O; string it = Cosas.Tipo(o.Item); V3 p = t.A;
            if (it == "bolsa_llena") { o.Borrar = true; S.Sonido("vomito", p); S.Visual("salpicon", p, 3f); o.Pos = p; S.Aviso("susto", o, "5"); foreach (Npc n in S.Npcs) if (Mala(n) && V3.Dist(n.Pos, p) < 5f) { if (n.Ficha.Clase == "jefa") { n.Poner("lento", 1.5f, 0.3f); continue; } n.Poner("encantada", 1f); S.Empujar(n, ((n.Pos - p).XZ.Normal * 6f).Con(1.5f)); } Objeto s = S.CrearObjeto(TipoObjeto.Vomito, p, 20f, t.Quien.Id); s.Radio = 1f; return; }
            Npc q = S.NpcCerca(p, 2.5f, n => n.Ficha.Id == "quiltro"); if (q == null) { o.Tipo = TipoObjeto.Item; o.Pos = p + new V3(0, 0.05f, 0); o.Queda = 120f; return; }
            o.Borrar = true; q.Mente = this; q.Dueno = t.Quien.Id; q.Hostil = false; q.Caduca = 40f; q.Objetivo = t.Quien.Id; if (!seguidores.Contains(q)) seguidores.Add(q); S.Visual("corazones", q.Pos); S.Toast(t.Quien, "El quiltro ahora es tuyo por 40 segundos", 1);
        }
        /// <summary>Tercero o no, el del primer lugar se queda con el carrito 90 s: carga a quien sea sin ir más lento.</summary>
        internal void PrestarCarrito(Monito m) { Objeto o = S.CrearObjeto(TipoObjeto.Carrito, m.Pos, 90f, m.Id); carritos.Add(new Carrito { O = o, M = m, Queda = 90f }); m.Poner("cargador", 90f, 1f); }

        // ---------- cada tick ----------
        void TickItems(float dt)
        {
            for (int i = tiros.Count - 1; i >= 0; i--) { Tiro t = tiros[i]; t.T += dt; float k = Mate.Uno(t.T / t.Dura); t.O.Pos = V3.Mezcla(t.De, t.A, k) + new V3(0, 5f * k * (1f - k), 0); if (k < 1f && !t.O.Borrar) continue; tiros.RemoveAt(i); if (!t.O.Borrar) Aterriza(t); }
            for (int i = carritos.Count - 1; i >= 0; i--) { Carrito c = carritos[i]; c.Queda -= dt; if (c.Queda <= 0f || !c.M.EnPie || c.O.Borrar) { c.O.Borrar = true; carritos.RemoveAt(i); continue; } V2 d = Mate.Dir(c.M.Rumbo); c.O.Pos = c.M.Pos + (d * 0.9f).Con(0f); c.O.Rumbo = c.M.Rumbo; Monito a = S.Buscar(c.M.Cargando) as Monito; if (a != null && a.Mov.Estado != Estado.Adentro) { a.Mov.Pos = c.O.Pos + new V3(0, 0.6f, 0); a.Pos = a.Mov.Pos; } }
            for (int i = picados.Count - 1; i >= 0; i--)
            {
                Picado p = picados[i]; p.T -= dt; if (!p.M.EnPie || p.Tomo) { picados.RemoveAt(i); continue; } picados[i] = p; if (p.M.Tiene("picante") && S.Tick % 5 == 0) foreach (Npc n in S.Npcs) if (Mala(n) && n.Ficha.Clase != "jefa" && V3.Dist(n.Pos, p.M.Pos) < 3f && picadas.Add((long)p.M.Id << 32 | (uint)n.Id)) { S.Aturdir(n, 1.5f); S.Visual("vapor", n.Pos); }
                if (p.T > 0f) continue; picados.RemoveAt(i); float d = Math.Min(10f, p.M.Vida - 10f); if (d > 0f) S.Danar(p.M, null, d, "la picante moderada"); S.Decir(p.M, "¡AGUA! ¡AGUA!"); S.Sonido("grito", p.M.Pos); S.Aviso("ruido", p.M, "25"); S.Toast(p.M, "No tomaste nada. Se fue en volá", 2);
            }
            for (int i = seguidores.Count - 1; i >= 0; i--) { Npc q = seguidores[i]; Monito d = S.Buscar(q.Dueno) as Monito; if (q.Borrar || d == null) { seguidores.RemoveAt(i); continue; } V2 v = d.Pos.XZ - q.Mov.Pos.XZ; float l = v.Largo; if (!Abajo(d) && (l > 22f || l > 5f && S.Tick % 45 == 0 && q.Mov.Vel.XZ.Largo < 2f)) { S.Mandar(q, d.Pos.XZ - Mate.Dir(d.Rumbo) * 2f); continue; } S.MoverNpc(q, l > 2f ? v.Normal : new V2(0, 0), l > 2f ? Math.Min(6.5f, l) : 0f); if (S.Tick % 90 == 0) foreach (Npc n in S.Npcs) if (Mala(n) && n.Ficha.Clase != "jefa" && V3.Dist(n.Pos, q.Pos) < 8f) { S.Sonido("perro", q.Pos); n.Poner("lento", 2f, 0.5f); S.Empujar(n, ((n.Pos - q.Pos).XZ.Normal * 4f).Con(1f)); break; } }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Fantasma) continue; float antes; if (m.Tiene("ram")) { if (recargas.TryGetValue(m.Id, out antes) && m.Recarga > antes + 2f) { m.Recarga *= 0.5f; m.Sacar("ram"); S.Toast(m, "La ram europea hizo lo suyo: recarga a la mitad", 1); } recargas[m.Id] = m.Recarga; }
                if (m.EnPie && m.Apreto(Boton.Lanzar) && m.Cargando == 0 && m.Mini == "" && m.Casilla >= Reglas.Bolsillos) { string it = Cosas.Tipo(m.ItemActual); if (it == "bolsa_llena" || it == "empanada") { m.EntAntes.Botones |= Boton.Lanzar; TirarA(m, m.ItemActual); } }
                if (S.Tick % 15 != 0) continue; bool c = m.Tiene("campeon"); if (c) { brillan.Add(m.Id); m.Marcar(Marca.Brillo, true); } else if (brillan.Remove(m.Id)) m.Marcar(Marca.Brillo, false);
                if (m.TieneItem("bolsa_llena")) { float t; bolsas.TryGetValue(m.Id, out t); bolsas[m.Id] = t += 0.5f; if (t > 30f) { bolsas[m.Id] = 0f; Monito a = Cerca(m, 6f); if (a != null) S.Decir(a, "Bota esa bolsa, por favor"); } } else bolsas.Remove(m.Id);
            }
        }
        /// <summary>Se fue de waja con una bolsa encima: no se cae, no hay charco y le queda la bolsa llena.</summary>
        void AlWajear(Monito m)
        {
            int k = m.CasillaDe("bolsa_waja"); Objeto bolsa = null; if (k < 0) foreach (Objeto o in S.Objetos) if (o.Tipo == TipoObjeto.Item && !o.Borrar && o.Item == "bolsa_waja" && o.Dueno == m.Id && o.T <= 0f) bolsa = o; if (k < 0 && bolsa == null) return;        // puede que recién se le haya caído de la mano
            if (bolsa != null) bolsa.Borrar = true; else S.Quitar(m, m.Items[k]); if (m.Mov.Estado == Estado.Flop) { m.Mov.Estado = Estado.DePie; for (int i = S.Objetos.Count - 1; i >= 0; i--) { Objeto o = S.Objetos[i]; if (o.Tipo == TipoObjeto.Item && !o.Borrar && o.Dueno == m.Id && o.T <= 0f) S.Recoger(m, o); } m.Mov.Estado = Estado.Flop; } for (int i = S.Objetos.Count - 1; i >= 0; i--) { Objeto o = S.Objetos[i]; if (o.Tipo == TipoObjeto.Vomito && o.Dueno == m.Id && o.T < 0.1f) { o.Borrar = true; break; } }
            m.Sacar("lento"); m.Poner("lento", 3f, 0.85f); if (m.Mov.Estado == Estado.Flop) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); m.Botadas = Math.Max(0, m.Botadas - 1); } DarOBotar(m, "bolsa_llena"); S.Toast(m, "La bolsa salvó la noche. Ahora hay que botarla", 1);
        }
        /// <summary>Tomó algo: se le pasa la picante.</summary>
        void AlTomarAlgo(Monito m) { for (int i = 0; i < picados.Count; i++) if (picados[i].M == m) { Picado p = picados[i]; p.Tomo = true; picados[i] = p; } }
    }
}
