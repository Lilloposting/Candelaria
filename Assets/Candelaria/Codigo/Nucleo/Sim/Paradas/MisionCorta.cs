using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Las demás paradas: una sola cosa que hacer, de 10 a 45 s, y un premio más chico. O son puntos que hay que tocar antes de que se acabe el tiempo, o un minijuego.
    /// El after, el CDA y la banquita también valen si se ganaron en su encuentro (aviso gano_mini).
    /// </summary>
    public sealed class MisionCorta : MisionParada
    {
        struct Cosa { public string Punto, Texto; public float Lado, Frente, Segundos; }
        string invita = "", tarjeta = "", frase = "", titulo = "", detalle = "", gana = ""; float dura = 40f; Cosa[] cosas = new Cosa[0]; bool cadaUno, conMini; string[] minis = new string[0]; string encuentro = "", pierde = "Perdieron, pero lo pasaron bien"; float radioEncuentro = 30f; Lugar lugar; bool banca;
        float sueno = 18f, vida, pila, curadera; int lucas; Action<MisionCorta, Monito, bool> extra; string[] sucesos = { "nadie", "curado" }; readonly HashSet<long> hechas = new HashSet<long>(); readonly List<V3> lugares = new List<V3>(); int van; float mejor; string atiende = "", sitio = "";

        MisionCorta(string id, string nombre) : base(id, nombre) { Radio = 18f; }

        // ---------- la lista ----------
        static Cosa C(string texto, float lado, float frente, float segundos = 1.5f) { return new Cosa { Punto = "", Texto = texto, Lado = lado, Frente = frente, Segundos = segundos }; }
        static Cosa A(string punto, string texto, float segundos = 1.5f) { return new Cosa { Punto = punto, Texto = texto, Segundos = segundos }; }
        internal static MisionCorta Farmacia(LocalInterior l)
        {
            return new MisionCorta("farmacia", "La farmacia de turno") { invita = "Sacar número", tarjeta = "Saquen número en el dispensador", frase = "saca número, pésate y espera que griten el tuyo", titulo = "Al día", detalle = "Curado de pestes y sin caña", gana = "\"¡Número 43!\" Salieron como nuevos", dura = 45f, cadaUno = false, atiende = "farmaceutica", sitio = "farmaceutica",
                cosas = new[] { A("balanza", "Pesarse mientras esperan", 2f), A("sillas", "Leer la revista de 2009", 2.5f), A("caja", "\"¡Yo, yo soy el 43!\"") }, sueno = 15f, vida = 25f, curadera = 20f, extra = (x, m, p) => { if (m.Peste != "") x.S.Aviso("curar_peste", m); } };
        }
        internal static MisionCorta Pronto(LocalInterior l)
        {
            return new MisionCorta("pronto", "El café del Pronto") { invita = "Pedir un café para el camino", tarjeta = "Pidan un café en la caja", frase = "sírvelo, échale azúcar y paga con una sonrisa", titulo = "Café del Pronto", detalle = "Pila llena y menos sueño", gana = "Café en mano. Sin azúcar, con dos de amargor", dura = 40f, atiende = "cajero_pronto", sitio = "cajero",
                cosas = new[] { A("cafe", "Servir el café sin quemarse", 2.5f), A("cooler", "Buscar la tapa que calza", 1.5f), A("caja", "Pagar con una sonrisa", 1f) }, sueno = 25f, pila = 100f, curadera = 8f };
        }
        internal static MisionCorta After(LocalInterior l)
        {
            return new MisionCorta("after", "El after") { invita = "Meterse al after", tarjeta = "Métanse a la pista", frase = "un partido de beerpong o la pista. Y no se apoyen en la pared", titulo = "Alma de la fiesta", detalle = "Poder cargado", gana = "¡La casa entera los aplaude!", dura = 45f, atiende = "anfitrion_after", sitio = "anfitrion", conMini = true, minis = new[] { "beerpong", "baile" }, encuentro = "beerpong,baile", radioEncuentro = 45f,
                cosas = new[] { A("beerpong", "Jugar beerpong", 0f), A("pista", "Tirarse a la pista", 0f) }, sueno = 20f, vida = 15f, lucas = 3, extra = (x, m, p) => m.Recarga = 0f };
        }
        /// <summary>Las que no tienen interior. Cada una aparece solo si su lugar está en el mapa.</summary>
        internal static List<MisionCorta> AlAireLibre(IMundo w)
        {
            List<MisionCorta> r = new List<MisionCorta>();
            Poner(r, w, new MisionCorta("cerro", "El mirador") { invita = "Subir al mirador", frase = "lleguen arriba y miren un ratito", titulo = "Vista al valle", detalle = "Sabes dónde hay lucas botadas", gana = "Se ve todo. Hasta tu casa, allá lejos", dura = 45f, cadaUno = true, cosas = new[] { C("Mirar la vista", 0f, 3f, 3f) }, sueno = 20f, vida = 10f, extra = (x, m, p) => x.MostrarLucas(m) }, "cerro", "mirador");
            Poner(r, w, new MisionCorta("cda", "Tercer tiempo") { invita = "Meterse al tercer tiempo", frase = "un scrum contra los del COBS y todos amigos", titulo = "Tercer tiempo", detalle = "15 segundos sin cansarte", gana = "\"¡Esto se queda en la cancha!\"", conMini = true, minis = new[] { "scrum" }, encuentro = "scrum,fondo_blanco", cosas = new[] { C("Agacharse, tocar… ¡YA!", 3f, 3f, 0f) }, sueno = 18f, lucas = 4, atiende = "del_cobs", extra = (x, m, p) => m.Poner("pila_infinita", 15f) }, "cda", "cancha_cda");
            Poner(r, w, new MisionCorta("portal", "Vitrinear") { invita = "Vitrinear un rato", frase = "tres vitrinas y sin que los eche el guardia", titulo = "Vitrineados", detalle = "Nadie los vio por 20 segundos", gana = "No compraron nada. Tremenda salida", dura = 40f, cosas = new[] { C("Opinar de esa polera", -7f, 1.5f), C("Preguntar si hay en otra talla", 0f, 1.5f), C("Probarse el sombrero", 7f, 1.5f) }, sueno = 15f, extra = (x, m, p) => m.Poner("invisible", 20f) }, "portal", "vivo");
            Poner(r, w, new MisionCorta("kfc", "El balde") { invita = "Pedir el balde", frase = "todos sacan una presa: comer solo es lo más triste que hay", titulo = "Balde compartido", detalle = "Vida, y más mientras más sean", gana = "Quedó puro cartón", dura = 30f, cadaUno = true, cosas = new[] { C("Sacar una presa", 3.5f, 2f, 2f) }, sueno = 20f, vida = 25f, extra = (x, m, p) => x.S.Curar(m, 6f * Math.Min(4, x.Gente.Count - 1)) }, "wendys", "kfc");
            Poner(r, w, new MisionCorta("streat", "Siete carnes") { invita = "Pedir la burga de 7 carnes", frase = "tres mascos antes que se desarme", titulo = "Siete carnes", detalle = "Vida y guata pesada", gana = "Siete carnes, cinco tocinos y ningún arrepentimiento", dura = 30f, cosas = new[] { C("Primer masco", 3.5f, 2f, 1.5f), C("Segundo masco", 4.6f, 2.6f, 1.5f), C("El último masco", 5.6f, 2f, 2f) }, sueno = 20f, vida = 40f }, "streat");
            Poner(r, w, new MisionCorta("pumptrack", "Una vuelta") { invita = "Dar una vuelta al pumptrack", frase = "cuatro lomas en 28 segundos", titulo = "Rey del pumptrack", detalle = "Pila llena", gana = "Vuelta completa sin sacarse un diente", dura = 28f, cosas = new[] { C("Primera loma", -8f, 5f, 0f), C("Segunda loma", -3f, 9f, 0f), C("Tercera loma", 5f, 9f, 0f), C("La última", 9f, 4f, 0f) }, sueno = 18f, pila = 100f, lucas = 2 }, "pumptrack");
            if (w.Bancas.Count > 0) { MisionCorta b = new MisionCorta("banquita", "La banquita de Abdo") { invita = "Aguantar sentado en la banquita", frase = "un ratito no más, sin cerrar los ojos", titulo = "Banquero", detalle = "Vida, pila y la cabeza más clara", gana = "Aguantaste despierto donde Abdo no pudo", pierde = "Cerraste un ojo. Eso ya es dormir", conMini = true, minis = new[] { "banquita" }, encuentro = "banquita", banca = true, dura = 25f, Radio = 9f, cosas = new[] { C("Sentarse un ratito", 0f, 0f, 0f) }, sueno = 15f, vida = 30f, pila = 100f, curadera = 20f }; b.Centro = w.Bancas[0]; b.LugarId = "banquita"; r.Add(b); }
            return r;
        }
        static void Poner(List<MisionCorta> r, IMundo w, MisionCorta m, params string[] ids) { foreach (string id in ids) { Lugar l = w.BuscarLugar(id); if (l == null) continue; m.lugar = l; m.LugarId = l.Id; V2 d = Mate.Dir(l.RumboEntrada), p = w.Caminable(l.Entrada + d * 1.5f + d.Derecha * (id == "cerro" ? 0f : 4.5f)); m.Centro = p.Con(w.Suelo(p.X, p.Z, 2f)); r.Add(m); return; } }

        // ---------- reglas ----------
        protected override void Preparar()
        {
            string donde = L == null ? "" : Id == "farmacia" ? "numero" : Id == "pronto" ? "caja" : "pista"; float espera = conMini && L == null ? 0.4f : 0f;
            Invita = tarjeta != "" ? tarjeta : invita; Interactuable ini = L != null ? Partida(donde, m => invita, Partir) : Partida(Centro, 2f, espera, m => invita, Partir); if (L == null) { ini.LugarId = LugarId; ini.Tipo = "pega"; }
            lugares.Clear(); V2 d = lugar != null ? Mate.Dir(lugar.RumboEntrada) : new V2(0f, 1f);
            for (int k = 0; k < cosas.Length; k++)
            {
                int i = k; Cosa c = cosas[i]; Func<Monito, string> t = m => Puede(m, i) ? c.Texto : null;
                if (L != null) { PuntoInterior p; L.Plano.Punto(c.Punto, out p); lugares.Add(L.AMundo(p.Pos)); Marcar(Punto(c.Punto, c.Segundos, t, m => Hacer(m, i), varios: cadaUno || conMini, prioridad: 2)); }
                else { V2 q = banca || conMini ? Centro.XZ : S.Mundo.Caminable(lugar.Entrada + d * (1.5f + c.Frente) + d.Derecha * (4.5f + c.Lado)); V3 v = q.Con(S.Mundo.Suelo(q.X, q.Z, 2f)); lugares.Add(v); Marcar(EnPunto(v, 2.2f, c.Segundos, t, m => Hacer(m, i), varios: cadaUno || conMini, prioridad: 2)); }
            }
        }
        public override void Poblar(bool si) { base.Poblar(si); if (!si || atiende == "") return; if (L != null) { P.PonerEn(this, "", sitio, atiende, "bartender"); if (Id == "after") { P.PonerEn(this, "", "baila1", "la_que_jotea", "el_pegote"); P.PonerEn(this, "", "baila2", "vago_disco", "el_pegote"); P.PonerEn(this, "", "rival", "del_cobs", "curao_bandejon"); } } else P.Poner(this, "", Centro + new V3(1.6f, 0f, 1.2f), Mate.PI, atiende); }
        void Partir(Monito m) { Empezar(m, dura, frase); if (conMini && cosas.Length == 1) Hacer(m, 0); }
        protected override void AlEmpezar(Monito m) { hechas.Clear(); van = 0; mejor = 0f; Toca(cosas[0].Texto, 0, cosas.Length); }
        static long Clave(int persona, int i) { return (long)persona << 8 | (uint)i; }
        bool Puede(Monito m, int i) { if (!Jugando) return false; if (conMini || cadaUno) return !hechas.Contains(Clave(m.Id, conMini ? 0 : i)); return van == i; }
        void Hacer(Monito m, int i)
        {
            if (conMini) { Jugada(m, i); return; } hechas.Add(Clave(m.Id, i)); S.Sonido("compra", m.Pos, 0.4f, 12f); foreach (Monito o in S.Monitos) if (o.EnPie && Aqui(o) && V3.Dist(o.Mov.Pos, m.Mov.Pos) < 6f) Participa(o);
            if (!cadaUno) { van++; if (van >= cosas.Length) { Ganar(gana); return; } Toca(cosas[van].Texto, van, cosas.Length); return; }
            int faltan = 0; foreach (Monito o in S.Monitos) if (o.EnPie && Aqui(o) && !hechas.Contains(Clave(o.Id, i))) faltan++; if (faltan == 0) Ganar(gana); else Toca(cosas[0].Texto, hechas.Count, hechas.Count + faltan);
        }
        protected override void Jugar(float dt) { if (cadaUno && hechas.Count > 0 && T > dura * 0.6f) Ganar(gana); }       // los que no quisieron, no quisieron
        protected override void SeAcabo() { if (hechas.Count > 0 && (cadaUno || conMini && mejor > 0f)) { Limpia = false; Ganar(gana); } else Perder(conMini && hechas.Count > 0 ? pierde : "Se les fue el tiempo. Otra vez será"); }
        void Jugada(Monito m, int i)
        {
            string t = minis[Math.Min(i, minis.Length - 1)]; PedidoMini p = new PedidoMini { Tipo = t, Base = 0.32f };
            switch (t)
            {
                case "beerpong": p.Titulo = "Beerpong"; p.Instruccion = "Apunta, mantén Espacio y suelta"; { int mete = 0; for (int k = 0; k < 4; k++) if (S.Azar.Prob(0.45f)) mete++; p.Dato = "6;4;" + mete + ";anfitrion_after"; } break;
                case "baile": p.Titulo = "La pista"; p.Instruccion = "Flechas al ritmo"; p.Dato = "cumbia;20;t"; break;
                case "scrum": p.Titulo = "Scrum contra el COBS"; p.Instruccion = "A y D alternadas, sin patinar. Espacio aguanta"; p.Dato = (1f + 0.25f * Math.Min(3, Barra(m, m.Mov.Pos, 5f)) + (m.Ficha.Id == "prato" ? 0.5f : 0f)).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + ";del_cobs"; break;
                case "banquita": p.Titulo = "La banquita de Abdo"; p.Instruccion = "Espacio de a poquito, sin pelar el ojo"; p.Dato = "12;" + (Barra(m, m.Mov.Pos, 6f) > 0 ? 1 : 0); break;
            }
            if (!P.Minis.Abrir(m, p, (q, puntaje) =>
            {
                float r = MinisParadas.Resultado(t, puntaje); if (r < 0f || !Jugando) return; hechas.Add(Clave(q.Id, 0)); mejor = Math.Max(mejor, r); P.AvisarMini(q, r >= 1f, t); if (r < 1f) Limpia = false;
                if (!Jugando) return; foreach (Monito o in S.Monitos) if (Aqui(o) && P.Minis.Abierto(o)) return;      // cuando terminen todos: basta con que a uno le vaya bien
                if (mejor > 0f) Ganar(gana); else Perder(pierde);
            })) return;
            Toca("¡Ahora! " + (Barra(m, m.Mov.Pos, 8f) > 0 ? "Los demás, a la suya o a hacer barra" : ""), 0, 0);
        }
        /// <summary>Lo ganaron en el encuentro de siempre: el sello vale igual. Perder no sella nada, aquí ni allá.</summary>
        internal override void DeEncuentro(Monito m, string tipo, bool gano)
        {
            if (!gano || Jugando || encuentro == "" || !P.LeFalta(m, Id) || ("," + encuentro + ",").IndexOf("," + tipo + ",", StringComparison.Ordinal) < 0) return; V2 c = L != null ? L.Afuera : Centro.XZ; if (V2.Dist(c, m.Mov.Pos.XZ) > radioEncuentro) return; S.Parada(m, LugarId); P.PremiarSolo(this, m);
        }
        internal void Dar(Monito m, bool perfecta)
        {
            S.Despabilar(m, sueno); if (vida > 0f) S.Curar(m, vida); if (pila > 0f) m.Mov.Pila = Math.Min(Reglas.PilaMax, m.Mov.Pila + pila); if (curadera > 0f) m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - curadera);
            bool paga = lucas > 0 && perfecta; if (paga) P.Plata(m, lucas); if (extra != null) extra(this, m, perfecta); P.Sello(m, Id, titulo, detalle + (paga ? " y " + Lucas(lucas) + " de premio" : ""), 0f);
        }
        /// <summary>Marca en el mapa de ese jugador hasta 4 montoncitos de plata que se ven desde arriba.</summary>
        void MostrarLucas(Monito m)
        {
            int n = 0; foreach (Objeto o in S.Objetos) { if (n >= 4 || o.Borrar || o.Tipo != TipoObjeto.Item || o.Item != Cosas.Lucas) continue; n++; S.Visual("luz", o.Pos + new V3(0, 1f, 0), 30f); if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = 90 + n, B = 1, Pos = o.Pos, Txt = Lucas(o.Cantidad), N = 90f, Para = m.Jugador }); }
            S.Toast(m, n > 0 ? "Desde aquí brillan " + n + " montoncitos de plata" : "De plata, nada. Pero la vista es gratis", n > 0 ? 1 : 0);
        }
        public override V3 PuestoDe(Monito m, int i) { return L != null ? L.AMundo(new V3(-1.5f + (i % 4) * 1f, 0f, L.Plano.Id == "after" ? 0.4f : -1.2f - (i / 4) * 0.8f)) : base.PuestoDe(m, i); }

        // ---------- sucesos chicos, solo de ambiente ----------
        public override string[] Sucesos { get { return sucesos; } }
        protected override float Pasa(string id) { if (id == "nadie") return 0f; ATodos(S.Azar.Uno(Pasan)); S.Sonido("risa", Centro, 0.5f, 25f); return 5f; }
        static readonly string[] Pasan = { "Un curado los saluda como si los conociera", "Alguien pregunta si esta es la fila", "Pasa uno buscando a don Erminio", "Uno que no conocen les hace barra", "Suena la canción de Abdo. Nadie la pidió" };
    }
}
