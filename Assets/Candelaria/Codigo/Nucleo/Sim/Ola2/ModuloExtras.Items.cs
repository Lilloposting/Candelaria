using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Qué hace cada item de la ola 2 (los últimos de CatalogoItems). El trombón está en ModuloDespertar. Si no sirve de nada en ese momento, avisa y no se gasta.</summary>
    public sealed partial class ModuloExtras
    {
        public const float ReglaRadio = 15f, ReglaDura = 20f, ReglaGracia = 1.5f, ReglaSentado = 2.5f, KickAlcance = 12f, PasadorAlcance = 6f, ChaquetaDura = 90f, ChaquetaPare = 4f, PaletaMas = 1.2f, PaletaVentana = 0.35f, NerfAlcance = 9f, CancionRadio = 8f, CancionCada = 40f, CancionSueno = 4f, MufaAlcance = 14f, MufaDura = 20f, MufaRebote = 0.2f, TuboAturde = 1.2f, CaidaParaguas = -3.4f;
        public static readonly string[] Reglas4 = { "nadie_corre", "agachados", "nadie_habla", "ultimo" }; static readonly string[] ReglasTxt = { "Regla: nadie corre", "Regla: todos agachados", "Regla: nadie habla", "Regla: el último en agacharse toma" };
        public static readonly string[] Poleras = { "bulla", "colo", "seleccion", "arquero", "nino", "firmada" }; static readonly float[] PolerasPeso = { 25f, 25f, 20f, 15f, 10f, 5f };

        /// <summary>Lo que alguien lleva puesto o le está durando.</summary>
        sealed class Puesto { public string Polera = ""; public int Compras, Atajadas, Botadas; public float Chaqueta, TGolpe = -9f, TRuido, TCancion = -99f; public bool Paraguas, KickAmigo; public readonly HashSet<int> Pararon = new HashSet<int>(); }
        sealed class Regla { public int Cual; public Monito De; public V2 P; public float Queda = ReglaDura, T; public readonly Dictionary<int, float> Espera = new Dictionary<int, float>(); public readonly Dictionary<int, int> Faltas = new Dictionary<int, int>(); public Monito Ultimo; }
        struct Atajo { public Monito M; public Objeto O; }
        readonly Dictionary<int, Puesto> puestos = new Dictionary<int, Puesto>(); readonly List<Atajo> atajos = new List<Atajo>(); Regla regla;
        void LimpiarItems() { puestos.Clear(); atajos.Clear(); regla = null; }
        Puesto De(Monito m) { Puesto p; if (!puestos.TryGetValue(m.Id, out p)) puestos[m.Id] = p = new Puesto(); return p; }
        public string PoleraDe(Monito m) { Puesto p; return puestos.TryGetValue(m.Id, out p) ? p.Polera : ""; }
        public string ReglaActual { get { return regla != null ? Reglas4[regla.Cual] : ""; } }

        /// <summary>El trombón y otros cuatro, botados cerca del camino.</summary>
        void PonerItems()
        {
            if (S.Monitos.Count == 0) return; List<string> l = new List<string>(); foreach (ItemInfo i in CatalogoItems.Todos) if (i.Botado && i.Id != "trombon") l.Add(i.Id); S.Azar.Barajar(l); l.Insert(0, "trombon"); V2 de = S.Monitos[0].Pos.XZ;
            for (int i = 0; i < 5 && i < l.Count; i++) { V2 p = S.Mundo.PuntoCalle(S.Azar, de, Reglas.SalidaCosas + i * 45f, Reglas.SalidaCosas + 50f + i * 60f); Dejar(l[i], AyudaOla2.Suelo(S, p), -1f); }          // el primero ya lejos de la puerta
        }
        internal Objeto Dejar(string item, V3 p, float dura, int cantidad = 0) { ItemInfo i = CatalogoItems.Buscar(item); Objeto o = S.CrearObjeto(TipoObjeto.Item, p + new V3(0, 0.1f, 0), dura, 0, item); o.Cantidad = cantidad > 0 ? cantidad : i != null ? i.Usos : 1; return o; }
        static bool EnMano(Monito m, string tipo) { return Cosas.Tipo(m.Items[Reglas.ManoDer]) == tipo && m.Cantidad[Reglas.ManoDer] > 0 || Cosas.Tipo(m.Items[Reglas.ManoIzq]) == tipo && m.Cantidad[Reglas.ManoIzq] > 0; }
        internal bool ConParaguas(Monito m) { Puesto p; return puestos.TryGetValue(m.Id, out p) && p.Paraguas && EnMano(m, "paraguas"); }
        /// <summary>No hizo nada: dice por qué y no se gasta.</summary>
        bool Nada(Monito m, ref bool gasta, string porQue) { gasta = false; S.Toast(m, porQue, 2); return false; }
        /// <summary>El cuerpo más cercano dentro de un cono al frente.</summary>
        Npc Frente(Monito m, float alcance, float semi, Func<Npc, bool> si) { V2 yo = m.Pos.XZ; Npc r = null; float md = alcance; foreach (Npc n in S.Npcs) { if (n.Borrar || !si(n)) continue; float d = V2.Dist(n.Pos.XZ, yo); if (d < md && (d < 1f || Math.Abs(Mate.DifAngulo(m.Ent.Rumbo, Mate.Rumbo(n.Pos.XZ - yo))) < semi)) { md = d; r = n; } } return r; }
        Monito AmigoAlFrente(Monito m, float alcance, float semi, bool dormidos) { V2 yo = m.Pos.XZ; Monito r = null; float md = alcance; foreach (Monito o in S.Monitos) { if (o == m || o.Fantasma || !(AyudaOla2.Afuera(o) || dormidos && AyudaOla2.Raja(o))) continue; float d = V2.Dist(o.Pos.XZ, yo); if (d < md && (d < 1f || Math.Abs(Mate.DifAngulo(m.Ent.Rumbo, Mate.Rumbo(o.Pos.XZ - yo))) < semi)) { md = d; r = o; } } return r; }
        static readonly Func<Npc, bool> Mala = n => n.Hostil && n.Vida > 0f; static bool EsJefa(Npc n) { return n.Ficha.Clase == "jefa"; }

        // ---------- usar ----------
        public override bool UsarItem(Monito m, string item, ref bool gasta)
        {
            Npc n; Monito a; Puesto p;
            switch (Cosas.Tipo(item))
            {
                case "nueve_regla":
                    if (regla != null) return Nada(m, ref gasta, "Ya hay una regla puesta"); regla = new Regla { Cual = S.Azar.Entre(0, Reglas4.Length), De = m, P = m.Pos.XZ }; if (regla.Cual == 3) regla.Queda = 4.5f; S.Toast(-1, ReglasTxt[regla.Cual] + ". La puso " + m.Ficha.Nombre, 0); S.Decir(m, "Regla es regla");
                    S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "regla:" + Reglas4[regla.Cual], A = m.Id, N = regla.Queda, Pos = m.Pos, Para = -1 }); return true;
                case "vote_kick": return VoteKick(m, ref gasta);
                case "pasador":
                    n = Frente(m, PasadorAlcance, 0.9f, x => x.Mente is Regador && ((Regador)x.Mente).Hace != "pasea" || Mala(x)); if (n == null) return Nada(m, ref gasta, "No hay nadie a quien cambiarle la lámina"); S.Decir(m, "Siguiente, porfa"); S.Decir(n, "¿Preguntas?"); S.Sonido("aguja", n.Pos, 0.6f, 20f);
                    if (Callar(n)) return true; if (EsJefa(n)) S.Aturdir(n, 0.35f); else { S.Aturdir(n, 0.3f); n.Poner("confuso", 1.8f); } S.Aviso("pasador", m, n.Id.ToString()); return true;
                case "chaqueta_puerto": p = De(m); if (p.Chaqueta > 0f) return Nada(m, ref gasta, "Ya andas de operador portuario"); p.Chaqueta = m.Ficha.Id == "prato" ? 60f : ChaquetaDura; p.Botadas = m.Botadas; p.Pararon.Clear(); m.Poner("chaqueta", p.Chaqueta); S.Toast(m, p.Chaqueta < 70f ? "Te queda chica, pero sirve" : "Todos creen que estás trabajando", 1); return true;
                case "paraguas": gasta = false; p = De(m); p.Paraguas = !p.Paraguas; S.Toast(m, p.Paraguas ? "Paraguas abierto" : "Paraguas cerrado", 0); S.Sonido("paso", m.Pos, 0.5f, 10f); return true;
                case "caja_polera": return Polera(m, ref gasta);
                case "paleta": return Nada(m, ref gasta, "Se usa pegando: alarga el empujón y devuelve lo que te tiren"); case "tubo_carton": return Nada(m, ref gasta, "Es para pegar. Unlimited power");
                case "nerf_agua": return Nerf(m, item, ref gasta);
                case "siete_canciones":
                    p = De(m); if (!AyudaOla2.ConCelular(m, 2f)) return Nada(m, ref gasta, "Falta un celular para poner la música"); if (S.Tiempo - p.TCancion < CancionCada) return Nada(m, ref gasta, "Todavía suena la anterior"); p.TCancion = S.Tiempo; m.Bateria -= 1f; S.Sonido("cumbia", m.Pos, 0.8f, 30f); S.Aviso("ruido", m, "20"); S.Aviso("aux", m);
                    foreach (Monito o in S.Monitos) if (o.EnPie && !o.Fantasma && V3.Dist(o.Pos, m.Pos) < CancionRadio && (o == m || S.Tiempo - De(o).TCancion >= CancionCada)) { De(o).TCancion = S.Tiempo; S.Despabilar(o, CancionSueno); o.Mov.Pila = Reglas.PilaMax; o.Quieto = 0f; S.Visual("notas", o.Pos + new V3(0, 1.8f, 0), 2f, o.Id); }
                    int van = m.Cantidad[Math.Max(m.Casilla, Reglas.ManoIzq)]; if (van <= 1) { if (Hay("risv")) S.Toast(m, "¿Una canción en loop?", 0); else S.Toast(m, "Se acabaron. Partió de nuevo la primera y se bajaron todos", 2); } return true;
                case "cartilla_mufa":
                    n = Frente(m, MufaAlcance, 0.5f, Mala); if (n == null) return Nada(m, ref gasta, "No hay a quién mufar"); S.Decir(m, "Esta no falla nunca"); if (m.Ficha.Id != "maluk" && S.Azar.Prob(MufaRebote)) { S.Flop(m, new V3(0, 2.5f, 0), 1.2f); S.Toast(m, "Rebotó la mufa: no se mufa así", 2); return true; }
                    n.Poner("mufada", MufaDura, EsJefa(n) ? 1f : 2f, m.Id); S.Visual("chispas", n.Pos, 2f, n.Id); S.Toast(m, n.Ficha.Nombre + " quedó mufada", 1); if (m.Ficha.Id == "maluk") { a = S.MonitoCerca(m.Pos, 4f, o => o != m); if (a != null) { S.Flop(a, new V3(0, 2f, 0), 0.9f); S.Toast(a, "Te salpicó la mufa de Maluk", 2); } } return true;
                case "chocolate_dubai": S.Curar(m, 25f); foreach (Monito o in S.Monitos) if (o != m && o.EnPie && V3.Dist(o.Pos, m.Pos) < 3f) S.Curar(o, 8f); S.Sonido("comer", m.Pos, 0.7f, 12f); S.Decir(m, "Lo comí sin buscarlo"); return true;
                case "malvavisco": S.Curar(m, 15f); m.Curadera = Math.Max(Math.Min(m.Curadera, Reglas.CuraderaPiso), m.Curadera - 8f); S.Sonido("comer", m.Pos, 0.6f, 12f); return true;
            }
            return false;
        }
        bool Hay(string ficha) { foreach (Monito m in S.Monitos) if (m.Ficha.Id == ficha && m.EnPie && !m.Fantasma) return true; return false; }

        bool VoteKick(Monito m, ref bool gasta)
        {
            Npc n = Frente(m, KickAlcance, 0.6f, Mala); Monito a = n == null && !De(m).KickAmigo ? AmigoAlFrente(m, 6f, 0.5f, false) : null; if (n == null && a == null) return Nada(m, ref gasta, "Apunta a alguien");
            Npc otra = null; if (n != null && m.Ficha.Id == "kevin") foreach (Npc x in S.Npcs) if (x != n && !x.Borrar && Mala(x) && !EsJefa(x) && V3.Dist(x.Pos, m.Pos) < KickAlcance) otra = x; Monito doble = null; foreach (Monito o in S.Monitos) if (o.Ficha.Id == "palacios") doble = o;
            string quien = n != null ? n.Ficha.Nombre : a.Ficha.Nombre; if (!Preguntar("Vote kick: " + quien, "E: votar SÍ", 5f, 0.6f, null, (si, son) => { if (son <= 1 ? S.Azar.Prob(0.7f) : si * 2 > son) { if (n != null) Expulsar(n); else if (a.EnPie) { S.Flop(a, (AyudaOla2.Desde(m.Pos, a.Pos) * 8f).Con(4f), 1.2f); S.Toast(-1, a.Ficha.Nombre + " fue expulsado un ratito", 0); } if (otra != null) Expulsar(otra); } else { if (m.EnPie) S.Flop(m, (Mate.Dir(m.Rumbo) * -6f).Con(3.5f), 1.5f); S.Toast(-1, "Ganó el no. El expulsado es " + m.Ficha.Nombre + ", por ponerla difícil", 2); } }, doble)) return Nada(m, ref gasta, "Espera, hay otra encuesta abierta");
            if (a != null) De(m).KickAmigo = true; return true;
        }
        void Expulsar(Npc n)
        {
            if (n.Borrar || n.Vida <= 0f) return; bool j = EsJefa(n); S.Visual("humo", n.Pos, 2f); S.Mandar(n, S.Mundo.PuntoCalle(S.Azar, n.Pos.XZ, j ? 22f : 70f, j ? 30f : 100f)); n.Objetivo = 0; n.Ruta.Clear(); n.IRuta = 0; if (j) n.Poner("lento", 6f, 0.5f); else { n.Casa = n.Mov.Pos.XZ; S.Aturdir(n, 3f); n.Poner("confuso", 20f); } S.Visual("teleport", n.Mov.Pos, 2f); S.Toast(-1, n.Ficha.Nombre + " fue expulsada por votación", 1);
        }
        bool Polera(Monito m, ref bool gasta)
        {
            Puesto p = De(m); if (p.Polera != "") return Nada(m, ref gasta, "Ya tienes una puesta. Una por noche"); int k = S.Azar.Peso(PolerasPeso); p.Polera = Poleras[k]; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "polera:" + p.Polera, A = m.Id, N = 1f, Pos = m.Pos, Para = -1 }); S.Visual("confeti", m.Pos + new V3(0, 1.5f, 0), 1f, m.Id);
            string[] t = { "Te salió la de la Bulla: empujas más fuerte", "Te salió la del Colo: los curados te hacen barra (+pila)", "La de la selección: 1 luca de vuelta en cada compra", "La de arquero: no se te cae nada de las manos, dos veces", "Talla niño. Rápido y con la guata al aire", "¡Está firmada! La vendiste altiro en 6 lucas" }; S.Toast(m, t[k], 1); if (k == 5) S.DarPlata(m, 6); if (k == 0 && Hay("jadre") || k == 1 && Hay("pepo")) foreach (Monito o in S.Monitos) if (o != m && o.EnPie && (o.Ficha.Id == "jadre" || o.Ficha.Id == "pepo") && !AyudaOla2.EsJugador(o)) S.Decir(o, k == 0 ? "¡Grande la Bulla!" : "No me hables"); return true;
        }
        bool Nerf(Monito m, string item, ref bool gasta)
        {
            int mano = Math.Max(m.Casilla, Reglas.ManoIzq), otra = mano == Reglas.ManoDer ? Reglas.ManoIzq : Reglas.ManoDer; string carga = Cosas.De(item), l = m.Items[otra] ?? "";
            if ((l == "agua" || l == "chela" || l == "piscola") && (m.Cantidad[mano] <= 1 || (carga == "" ? "agua" : carga) != l))
            { gasta = false; m.Cantidad[otra]--; if (m.Cantidad[otra] <= 0) { m.Items[otra] = null; m.Cantidad[otra] = 0; } m.Items[mano] = l == "agua" ? "nerf_agua" : "nerf_agua:" + l; m.Cantidad[mano] = l == "agua" ? m.Ficha.Id == "abdo" ? 7 : 5 : 3; S.Sonido("agua", m.Pos, 0.5f, 12f); S.Toast(m, "Cargada con " + l, 1); return true; }
            m.Mov.Rumbo = m.Ent.Rumbo; V2 d = Mate.Dir(m.Ent.Rumbo); S.Sonido("agua", m.Pos, 0.6f, 20f); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "salpicon", Pos = m.Pos + (d * 3f).Con(1.2f), N = 1f, A = m.Id, Para = -1, Radio = 50f });
            Npc n = Frente(m, NerfAlcance, 0.22f, x => Mala(x) || x.Mente is Regador); Monito a = AmigoAlFrente(m, NerfAlcance, 0.22f, true); if (n != null && a != null) { if (V3.Dist(n.Pos, m.Pos) < V3.Dist(a.Pos, m.Pos)) a = null; else n = null; }
            if (n != null && S.Mundo.Ve(m.Pos + new V3(0, 1.3f, 0), n.Pos + new V3(0, 1.2f, 0))) { S.Visual("salpicon", n.Pos + new V3(0, 1.2f, 0), 1f, n.Id); if (n.Mente is Regador) Mojar(n); else if (n.Tiene("mojada2") && !EsJefa(n)) { n.Sacar("mojada2"); n.Objetivo = 0; S.Decir(n, "Me voy a secar"); n.Poner("confuso", 8f); } else { if (n.Tiene("mojada1")) n.Poner("mojada2", 12f); n.Poner("mojada1", 12f); n.Poner("lento", 3f, EsJefa(n) ? 0.9f : 0.75f); } return true; }
            if (a == null) return true; S.Visual("salpicon", a.Pos + new V3(0, 1.2f, 0), 1f, a.Id);
            if (AyudaOla2.Raja(a)) { if (AyudaOla2.Cabecea(a)) { S.Despertar(a, m); a.Quieto = 0f; S.Aviso("espabilo", a, "nerf"); } else if (carga == "chela" && S.Espabilar(a, m, "chela", Reglas.VidaConChela)) S.Tomar(a, 6f, "chela"); else S.Toast(m, "Con agua no basta. Cárgala con chela", 2); return true; }
            if (carga == "") { a.Curadera = Math.Max(Math.Min(a.Curadera, Reglas.CuraderaPiso), a.Curadera - 8f); a.Poner("mojado", 6f); S.Toast(a, m.Ficha.Nombre + " te mojó: −8 de curadera", 0); } else { S.Tomar(a, carga == "chela" ? 6f : 10f, carga); S.Toast(a, m.Ficha.Nombre + " te dio de tomar a distancia", 0); } return true;
        }

        // ---------- la regla ----------
        void TickRegla(float dt)
        {
            Regla r = regla; if (r == null) return; r.T += dt; r.Queda -= dt; bool fin = r.Queda <= 0f; if (r.T >= ReglaGracia && S.Tick % 3 == 0 || fin)
            {
                foreach (Monito m in S.Monitos) if (AyudaOla2.Afuera(m) && V2.Dist(m.Pos.XZ, r.P) < ReglaRadio && !m.Tiene("aturdido") && m.Mov.Estado == Estado.DePie) { bool baja = m.Ent.Tiene(Boton.Agachar); if (r.Cual == 0 && m.Mov.Vel.XZ.Largo > 4.2f || r.Cual == 1 && !baja) Falta(r, m); else if (r.Cual == 3) { if (fin && !baja) Falta(r, m); else if (!baja) r.Ultimo = m; } }
                foreach (Npc n in S.Npcs) if (!n.Borrar && Mala(n) && V2.Dist(n.Pos.XZ, r.P) < ReglaRadio && !n.Tiene("aturdido") && (r.Cual == 0 && n.Mov.Vel.XZ.Largo > 3.6f || r.Cual == 1 || r.Cual == 3 && fin)) FaltaNpc(r, n);
            }
            if (!fin) return; if (r.Cual == 3 && r.Ultimo != null && AyudaOla2.Afuera(r.Ultimo) && !r.Faltas.ContainsKey(r.Ultimo.Id)) Falta(r, r.Ultimo); regla = null; S.Toast(-1, "Se acabó la regla", 0);
        }
        void Falta(Regla r, Monito m)
        {
            float t; if (r.Espera.TryGetValue(m.Id, out t) && S.Tiempo < t || r.T < ReglaGracia) return; r.Espera[m.Id] = S.Tiempo + 6f; int f; r.Faltas.TryGetValue(m.Id, out f); r.Faltas[m.Id] = f + 1; float s = ReglaSentado * (m == r.De ? 2f : 1f); m.Poner("aturdido", s); m.Curadera = Math.Min(100f, m.Curadera + 5f); S.Sonido("tomar", m.Pos, 0.6f, 15f); S.Toast(m, m == r.De ? "Rompiste tu propia regla. Doble" : "Rompiste la regla: toma", 2);
        }
        void FaltaNpc(Regla r, Npc n) { int f; r.Faltas.TryGetValue(n.Id, out f); if (f >= (EsJefa(n) ? 1 : 2)) return; r.Faltas[n.Id] = f + 1; S.Aturdir(n, EsJefa(n) ? 1f : 3f); S.Decir(n, "¿Qué regla?"); }
        void ReglaHablo(Monito m) { if (regla != null && regla.Cual == 2 && V2.Dist(m.Pos.XZ, regla.P) < ReglaRadio) Falta(regla, m); }

        // ---------- cada tick ----------
        void TickItems(float dt)
        {
            for (int i = atajos.Count - 1; i >= 0; i--) { Atajo a = atajos[i]; atajos.RemoveAt(i); if (!a.O.Borrar && !a.M.Fantasma && a.M.Vivo && S.Recoger(a.M, a.O)) S.Toast(a.M, "¡Atajada de arquero!", 1); }
            if (regla != null) { if (regla.Cual == 2) for (int i = 0, k = S.Eventos.Count; i < k; i++) if (S.Eventos[i].Tipo == TipoEvento.Decir) { Npc n = S.Buscar(S.Eventos[i].A) as Npc; if (n != null && Mala(n) && V2.Dist(n.Pos.XZ, regla.P) < ReglaRadio && regla.T > ReglaGracia) FaltaNpc(regla, n); } TickRegla(dt); }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Fantasma) continue; bool golpe = m.Apreto(Boton.Golpe); Puesto p; puestos.TryGetValue(m.Id, out p);
                if (EnMano(m, "paleta") && m.EnPie) { if (p == null) p = De(m); if (golpe) { p.TGolpe = S.Tiempo; if (m.EsperaGolpe <= 0f && AyudaOla2.Libre(m)) Paletazo(m); } Devolver(m, p); }
                if (p == null) continue; if (p.Chaqueta > 0f) Chaqueta(m, p, dt); if (p.Paraguas && !m.Mov.EnSuelo && m.Mov.Vel.Y < CaidaParaguas && ConParaguas(m)) m.Mov.Vel.Y = CaidaParaguas;
                if (p.Polera == "colo" && m.EnPie) m.Mov.Pila = Math.Min(Reglas.PilaMax, m.Mov.Pila + 1.7f * dt); else if (p.Polera == "nino" && m.EnPie && !m.Tiene("rapido")) m.Poner("rapido", 1f, 1.04f);
            }
        }
        void Chaqueta(Monito m, Puesto p, float dt)
        {
            p.Chaqueta -= dt; if (p.Chaqueta <= 0f || m.Botadas >= p.Botadas + 2 || !m.EnPie) { p.Chaqueta = 0f; m.Sacar("chaqueta"); S.Toast(m, "Se te salió la chaqueta. Terminó el turno", 0); return; } m.Poner("pase", 0.5f); m.Marcar(Marca.Brillo, true); p.TRuido -= dt; if (p.TRuido <= 0f) { p.TRuido = 4f; S.Aviso("ruido", m, "14"); }
            if (S.Tick % 4 != 0 || !AyudaOla2.Afuera(m)) return; foreach (Npc n in S.Npcs) if (!n.Borrar && Mala(n) && !EsJefa(n) && V3.Dist(n.Pos, m.Pos) < ChaquetaPare && p.Pararon.Add(n.Id)) { S.Aturdir(n, 2f); S.Decir(m, "¡Pare! Maniobra de carga"); S.Sonido("silbato", m.Pos, 0.7f, 25f); }
        }
        void Gastar(Monito m, string tipo) { for (int i = Reglas.ManoDer; i >= Reglas.ManoIzq; i--) if (Cosas.Tipo(m.Items[i]) == tipo) { S.Quitar(m, m.Items[i]); if (!EnMano(m, tipo)) { S.Sonido("vidrio", m.Pos, 0.4f, 12f); S.Toast(m, tipo == "paleta" ? "Se quebró la paleta" : tipo == "paraguas" ? "El paraguas quedó dado vuelta" : "Se dobló el tubo", 2); } return; } }
        /// <summary>El empujón llega 1,2 m más lejos. Tala la agita y a veces le pega, y cuando pega manda todo al doble.</summary>
        void Paletazo(Monito m)
        {
            V2 yo = m.Pos.XZ, d = Mate.Dir(m.Ent.Rumbo); Cuerpo r = null; float md = Reglas.EmpujonAlcance + PaletaMas; foreach (Npc n in S.Npcs) { if (n.Borrar) continue; V2 v = n.Pos.XZ - yo; float l = v.Largo - n.Radio; if (l < Reglas.EmpujonAlcance && V2.Punto(v.Normal, d) > 0.35f) return; if (l < md && V2.Punto(v.Normal, d) > 0.6f) { md = l; r = n; } }
            foreach (Monito o in S.Monitos) if (o != m && AyudaOla2.Afuera(o)) { V2 v = o.Pos.XZ - yo; float l = v.Largo - o.Radio; if (l < Reglas.EmpujonAlcance && V2.Punto(v.Normal, d) > 0.35f) return; if (l < md && V2.Punto(v.Normal, d) > 0.6f) { md = l; r = o; } } if (r == null) return;
            float k = 1.15f; if (m.Ficha.Id == "tala") { if (S.Azar.Prob(0.5f)) return; k = 2f; } S.Sonido("pelotazo", r.Pos); V3 imp = (d * (Reglas.EmpujonFuerza * k)).Con(2.2f); if (r is Monito) S.Flop(r, imp, 0.8f); else { S.Empujar(r, imp); Npc n = (Npc)r; if (Mala(n)) S.Aturdir(n, EsJefa(n) ? 0.2f : 0.5f); } Gastar(m, "paleta");
        }
        /// <summary>Lo que viene volando se devuelve si pegaste justo antes. Con Tala no hay ventana: mitad y mitad.</summary>
        void Devolver(Monito m, Puesto p)
        {
            bool tala = m.Ficha.Id == "tala"; if (!tala && S.Tiempo - p.TGolpe > PaletaVentana) return;
            for (int i = 0; i < S.Objetos.Count; i++) { Objeto o = S.Objetos[i]; if (o.Borrar || o.Tipo != TipoObjeto.Proyectil || o.Dueno == m.Id || o.Dueno == 0 || V3.Dist(o.Pos, m.Pos + new V3(0, 1f, 0)) > 1.9f || V2.Punto(o.Vel.XZ, m.Pos.XZ - o.Pos.XZ) <= 0f) continue; if (tala && !S.Azar.Prob(0.5f)) { o.Dueno = 0; continue; } Entidad de = S.Buscar(o.Dueno); V2 v = de != null ? AyudaOla2.Desde(o.Pos, de.Pos) * Math.Max(9f, o.Vel.XZ.Largo * (tala ? 1.8f : 1.2f)) : o.Vel.XZ * -1.2f; o.Vel = v.Con(3.5f); o.Dueno = m.Id; S.Sonido("pelotazo", o.Pos); S.Toast(m, "¡Punto!", 1); Gastar(m, "paleta"); return; }
        }
        void GolpeConItem(Monito m, Cuerpo c)
        {
            Puesto p; if (puestos.TryGetValue(m.Id, out p) && p.Polera == "bulla") { S.Empujar(c, (Mate.Dir(m.Ent.Rumbo) * (Reglas.EmpujonFuerza * 0.2f)).Con(0f)); S.Aviso("ruido", m, "14"); } Npc n = c as Npc;
            if (EnMano(m, "paleta")) { float k = 0.15f; if (m.Ficha.Id == "tala" && S.Azar.Prob(0.5f)) k = 1f; S.Empujar(c, (Mate.Dir(m.Ent.Rumbo) * (Reglas.EmpujonFuerza * k)).Con(0f)); S.Sonido("pelotazo", c.Pos); Gastar(m, "paleta"); }
            else if (EnMano(m, "tubo_carton") && !(actual is LanceEspadas)) { if (n != null && Mala(n) && !EsJefa(n)) S.Aturdir(n, TuboAturde); Gastar(m, "tubo_carton"); }
        }
        float DanoConItem(Monito m, Entidad quien, float dano)
        {
            Npc n = quien as Npc; if (n != null && n.Tiene("mufada")) { float q = n.Fuerza("mufada", 1f) - 1f; n.Sacar("mufada"); if (q >= 1f) n.Poner("mufada", MufaDura * 0.6f, q); if (EsJefa(n)) S.Aturdir(n, 0.8f); else S.Flop(n, (Mate.Dir(n.Mov.Rumbo) * 3f).Con(2.5f), 1.5f); S.Decir(n, "¡Si iba justo!"); S.Visual("chispas", n.Pos, 1f, n.Id); return 0f; }
            if (quien != null && ConParaguas(m)) { De(m).Paraguas = false; Gastar(m, "paraguas"); return 0f; } return dano;
        }
        void AvisoItems(string clave, Entidad quien, string txt)
        {
            Monito m = quien as Monito; Puesto p; if (m == null || !puestos.TryGetValue(m.Id, out p)) return;
            if (clave == "compro" && p.Polera == "seleccion" && p.Compras < 4) { p.Compras++; S.DarPlata(m, 1); }
            else if (clave == "se_cayo" && p.Polera == "arquero" && p.Atajadas < 2) for (int i = S.Objetos.Count - 1; i >= 0; i--) if (S.Objetos[i].Dueno == m.Id && S.Objetos[i].Item == txt && !S.Objetos[i].Borrar) { p.Atajadas++; atajos.Add(new Atajo { M = m, O = S.Objetos[i] }); break; }
        }
    }
}
