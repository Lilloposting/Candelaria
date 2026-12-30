using System;
using System.Collections.Generic;
using System.Text;

namespace Cande
{
    /// <summary>
    /// "El bajón": memorizar qué quiere cada uno, pedirlo en la caja (minijuego preguntas), pagarlo entre todos o sacarlo por la cocina, y llevar la bandeja hasta la mesa sin botarla.
    /// </summary>
    public sealed class MisionMcdo : MisionParada
    {
        enum Paso { Pedir, Pagar, Preparar, Llevar }
        const float Segundos = 90f, Terco = 15f;
        /// <summary>Lo que pide siempre cada uno. Sale de su ficha.</summary>
        static readonly Dictionary<string, string> Pedidos = new Dictionary<string, string>
        {
            { "abdo", "la de siempre" }, { "beals", "lo que deje el resto" }, { "camilo", "la más barata" }, { "cleme", "papas mayo" }, { "facuse", "nuggets sin lag" }, { "ian", "agua de litro y medio" }, { "ilabaca", "una de la competencia" }, { "jadre", "un vaso con puro hielo" },
            { "kevin", "el combo gringo" }, { "lillo", "un completo" }, { "maluk", "puro pollo sin pan" }, { "oriol", "una burga, chaval" }, { "pablo", "papas con aceite de oliva" }, { "palacios", "un helado para el video" }, { "pascal", "uno de dos sabores" }, { "pedro", "algo fuera de la carta" },
            { "pepo", "nada, ya comió" }, { "prato", "la triple" }, { "risv", "lo más caro" }, { "tala", "mayonesa sola" }, { "tfer", "algo para compartir" }, { "tuto", "la con más salsa" }, { "valde", "cuarenta nuggets" }, { "vicho", "lo mismo que tú" }
        };
        public static string PedidoDe(string ficha) { string r; return Pedidos.TryGetValue(ficha, out r) ? r : "un bajón cualquiera"; }

        Paso paso; float tPaso, vuelco, tVuelco, rumboAntes, tDecir; int costo, puesto, malas, caidas, iDecir, lleva; bool pidiendo, mesaTomada, mal, guardiaListo; readonly List<Monito> piden = new List<Monito>(); readonly HashSet<int> yaPidio = new HashSet<int>();
        ModuloParadas.Actor cajera, colado, guardia; string[] cobs = { "cobs1", "cobs2", "cobs3" }; float tCobs; bool brindaron;

        public MisionMcdo(LocalInterior l) : base("mcdo", "El bajón") { }
        public int Aciertos { get; private set; }
        /// <summary>0 derecha … 1 se cae.</summary>
        public float Vuelco { get { return vuelco; } }

        V3 En(string punto) { PuntoInterior p; if (!L.Plano.Punto(punto, out p)) L.Plano.Sitio(punto, out p); return L.AMundo(p.Pos); }
        bool EnZona(Monito m, string zona) { ZonaInterior z; return L.Plano.Zona(zona, out z) && z.Tiene(L.ALocal(m.Mov.Pos)); }

        protected override void Preparar()
        {
            Invita = "Pidan el bajón en la caja"; Partida("caja", m => "Pedir el bajón del grupo", m => Empezar(m, Segundos, "memoriza qué quiere cada uno, págalo y lleva la bandeja a la mesa"));
            Marcar(Punto("caja", 0f, m => Jugando && paso == Paso.Pedir && !pidiendo && iDecir >= piden.Count ? "Hacer el pedido" : null, Pedir, prioridad: 2, cede: 12f));
            Marcar(Punto("caja", 1.5f, m => Jugando && mal ? "Eso no era: corregir el pedido" : null, m => { mal = false; Resuelto = true; S.Toast(m, "Ahora sí. Lo anotó en la mano", 1); }, prioridad: 3), 2);
            Marcar(Punto("retiro", 0.4f, m => Jugando && paso == Paso.Llevar && Quien() == null ? "Tomar la bandeja" : null, Tomar, prioridad: 2, cede: 6f));
            Marcar(Punto("mesa_grupo", 1.6f, m => Jugando && mesaTomada ? "Pedirle que se corra" : null, m => Liberar(m), prioridad: 3), 2);
            Marcar(Punto("mesa_grupo", 0.4f, m => Jugando && paso == Paso.Llevar && !mesaTomada && m.TieneItem("bandeja") ? "Dejar la bandeja" : null, Servir, tarea: false, prioridad: 2));
            Marcar(Punto("caja2", 0f, m => Jugando && paso == Paso.Pagar && puesto < costo && m.Plata > 0 ? "Poner una luca (faltan " + (costo - puesto) + ")" : null, m => { if (S.Pagar(m, 1)) puesto++; }, varios: true, prioridad: 2));
            Marcar(Punto("pelotero", 3f, m => Jugando && paso == Paso.Pagar && m.Plata == 0 && (puesto + PlataAqui < costo || tPaso > Terco && puesto < costo) ? "Buscar lucas en el pelotero" : null, Pelotero, varios: true));
            Punto("cocina", 3f, m => Jugando && paso == Paso.Pagar ? "Sacar la bandeja sin pagar" + Avisa(m, En("caja"), Curado) : null, Robar, tarea: false);
            // cosas que pasan
            Punto("mesa_fondo", 1.5f, m => Suceso == "rive_mods" && !yaPidio.Contains(m.Id) ? "Instalar un mod de prueba" : null, Mod);
            Punto("helados", 2.5f, m => Suceso == "maquina_helados" && !yaPidio.Contains(m.Id) ? "Sacarse un helado" : null, m => { yaPidio.Add(m.Id); if (S.Azar.Prob(0.35f)) { P.Regalo(m, "helado"); S.Curar(m, 12f); S.Toast(m, "¡Funcionó! Que nadie se entere", 1); Resuelto = true; } else { S.Sonido("reja_falla", m.Pos, 0.6f, 15f); S.Toast(m, "La máquina no funciona. Nunca ha funcionado", 2); } }, tarea: false);
            Punto("mesa_cobs", 1.5f, m => Suceso == "mesa_cobs" && !brindaron ? "Brindar con los del COBS" : null, m => { brindaron = Resuelto = true; S.Tomar(m, 8f, "brindis"); ATodos("Los del COBS los adoptaron por hoy", 1); });
            Punto("pelotero", 2f, m => Suceso == "dormido_juegos" ? "Despertar al del pelotero" : null, m => { Resuelto = true; if (S.Azar.Prob(0.6f)) { S.Toast(m, "\"Gracias, compadre. ¿Qué día es?\"", 1); if (PrimeraVez("dormido")) P.Plata(m, 2); } else { S.Toast(m, "Despertó de malas", 2); S.Flop(m, new V3(0f, 2.5f, -3f), 1f); } });
            Punto("puerta", 2f, m => Suceso == "guardia_cierra" && !guardiaListo ? "Un minuto más, jefe" : null, m => { guardiaListo = Resuelto = true; Queda += 5f; if (guardia != null) S.Decir(guardia.N, "Ya. Uno. Lo estoy contando"); }, prioridad: 2);
            Punto("caja2", 1.5f, m => Suceso == "piscina_cheddar" && !yaPidio.Contains(m.Id) ? "Preguntar por la piscina" : null, m => { yaPidio.Add(m.Id); if (S.Azar.Prob(0.25f)) { Resuelto = true; ATodos("¡Salió la piscina de cheddar! +25 de vida a todos. Esta tampoco existe", 1); foreach (Monito o in S.Monitos) if (Aqui(o)) S.Curar(o, 25f); } else S.Toast(m, "\"Eso ya no existe, joven\"", 2); }, tarea: false);
        }
        public override void Poblar(bool si) { base.Poblar(si); if (si) cajera = P.PonerEn(this, "", "cajera", "cajera_mcdo", "bartender"); else cajera = colado = guardia = null; }

        protected override void AlEmpezar(Monito m)
        {
            paso = Paso.Pedir; tPaso = 0f; vuelco = 0f; puesto = malas = caidas = iDecir = lleva = 0; pidiendo = mesaTomada = mal = brindaron = guardiaListo = false; tDecir = 0.6f; yaPidio.Clear(); piden.Clear(); Aciertos = 0;
            for (int v = 0; v < 2; v++) foreach (Monito o in S.Monitos) if (piden.Count < 4 && !piden.Contains(o) && !o.Fantasma && o.Vivo && !o.Llego && Aqui(o) == (v == 0)) piden.Add(o);      // primero los que están; si faltan, piden por WhatsApp
            S.Azar.Barajar(piden); int n = Math.Max(1, Presentes); costo = n <= 2 ? 2 : n <= 5 ? 3 : 4; Toca("Escucha qué quiere cada uno", 0, piden.Count);
        }
        protected override void Jugar(float dt)
        {
            tPaso += dt; Mojado(dt);
            switch (paso)
            {
                case Paso.Pedir:
                    if (iDecir < piden.Count) { tDecir -= dt; if (tDecir <= 0f) { Monito o = piden[iDecir++]; tDecir = 1.3f; string que = PedidoDe(o.Ficha.Id); if (Aqui(o)) S.Decir(o, "Yo quiero " + que); ATodos(o.Ficha.Nombre + (Aqui(o) ? " quiere " : " pide por WhatsApp: ") + que); Toca("Escucha qué quiere cada uno", iDecir, piden.Count); if (iDecir == piden.Count) Toca("Haz el pedido en la caja"); } }
                    break;
                case Paso.Pagar: if (puesto < costo) TocaPagar("Junten la plata en la caja", "busquen en el pelotero", puesto, costo); else { if (cajera != null) S.Decir(cajera.N, "Su número es el 43. El otro 43 ya se fue"); Pasar(Paso.Preparar); Toca("Guarden la mesa mientras sale el pedido"); } break;
                case Paso.Preparar:
                    if (tPaso < 6f) break; Pasar(Paso.Llevar); S.Sonido("mensaje", En("retiro"), 1f, 25f); if (cajera != null) S.Decir(cajera.N, "¡Cuarenta y tres!"); Toca("Lleva la bandeja a la mesa. Despacito");
                    if (Barra(null, En("mesa_grupo"), 3f) == 0) { mesaTomada = true; colado = P.PonerEn(this, "", "colado", "curao_bandejon", "el_pegote"); ATodos("Se les sentaron en la mesa. Alguien que lo corra", 2); }
                    break;
                case Paso.Llevar: Bandeja(dt); break;
            }
        }
        void Pasar(Paso p) { paso = p; tPaso = 0f; }
        protected override void SeAcabo() { ATodos("\"Vamos a cerrar\". Se les enfrió el bajón", 2); Perder("No alcanzaron a comer. Algo picotearon"); }
        protected override void AlTerminar(EstadoMision fin) { foreach (Monito m in S.Monitos) while (S.Quitar(m, "bandeja")) { } P.BotarSueltos("bandeja"); P.Sacar(colado); colado = null; mesaTomada = false; }

        // ---------- pedir ----------
        void Pedir(Monito m)
        {
            int n = piden.Count; StringBuilder d = new StringBuilder("6;0;"); List<string> otras = new List<string>(Pedidos.Values);
            foreach (Monito o in piden)
            {
                string bien = PedidoDe(o.Ficha.Id), a, b; do a = S.Azar.Uno(piden.Count > 2 && S.Azar.Prob(0.6f) ? DeLosQuePiden() : otras); while (a == bien); do b = S.Azar.Uno(otras); while (b == bien || b == a);
                string[] r = { bien, a, b }; S.Azar.Barajar(r); d.Append("/¿Qué quería ").Append(o.Ficha.Nombre).Append("?;").Append(Array.IndexOf(r, bien) + 1).Append(';').Append(r[0]).Append(';').Append(r[1]).Append(';').Append(r[2]);
            }
            pidiendo = P.Minis.Abrir(m, new PedidoMini { Tipo = "preguntas", Titulo = "El pedido del grupo", Instruccion = "Contesta con A, S o D", Dato = d.ToString(), Base = 0.30f }, (q, puntaje) =>
            {
                pidiendo = false; if (!Jugando || paso != Paso.Pedir || puntaje < 0f) return; Aciertos = (int)Math.Round(puntaje / 100f * n);
                if (puntaje < 34f && malas == 0) { malas++; Limpia = false; if (cajera != null) S.Decir(cajera.N, "No le entendí nada, joven. De nuevo"); return; }
                if (Aciertos < n) { Limpia = false; ATodos("Pedido hecho: " + Aciertos + " de " + n + " bien. El resto, sorpresa", 0); } else ATodos("¡Pedido perfecto!", 1);
                S.Sonido("compra", En("caja"), 0.8f, 20f); Pasar(Paso.Pagar); TocaPagar("Junten la plata en la caja", "busquen en el pelotero", 0, costo); if (PlataAqui < costo && cajera != null) S.Decir(cajera.N, Aciertos < n ? "¿Y la plata, joven? En el pelotero siempre se cae algo" : "Son " + Lucas(costo) + ". Si no tienen, en el pelotero siempre se cae algo");
            });
        }
        List<string> DeLosQuePiden() { List<string> l = new List<string>(); foreach (Monito o in piden) l.Add(PedidoDe(o.Ficha.Id)); if (l.Count < 2 || l.TrueForAll(x => x == l[0])) return new List<string>(Pedidos.Values); return l; }
        /// <summary>Lo que aparece entre las pelotas va derecho a la cuenta, y nunca más de lo que falta: así el pelotero paga el bajón pero no el Uber.</summary>
        void Pelotero(Monito m) { int n = Math.Min(costo - puesto, S.Azar.Entre(1, 3)); if (n <= 0) return; puesto += n; S.Sonido("plata", m.Pos); ATodos(m.Ficha.Nombre + " encontró " + Lucas(n) + " entre las pelotas: a la cuenta", 1); }
        protected override void Brilla() { S.Visual("luz", En("pelotero") + new V3(0f, 1f, 0f), 2f); }
        const float Curado = 0.15f;
        void Robar(Monito m)
        {
            float r = Riesgo(m, En("caja"), Curado); Limpia = false; if (S.Azar.Prob(r)) { ATodos("Pillaron a " + m.Ficha.Nombre + " en la cocina", 2); S.Aviso("pillado", m, LugarId); S.Preso(m); return; }
            S.Aviso("robo", m, "bandeja"); ATodos("Nadie vio nada. La bandeja ya viene", 1); puesto = costo;
        }

        // ---------- la bandeja ----------
        /// <summary>Quien lleva la bandeja, o null.</summary>
        public Monito Quien() { Monito m = lleva != 0 ? S.Buscar(lleva) as Monito : null; return m != null && m.TieneItem("bandeja") ? m : null; }
        void Tomar(Monito m)
        {
            if (!P.ALaMano(m, "bandeja")) return; lleva = m.Id; vuelco = 0f; rumboAntes = m.Mov.Rumbo; Interactuable i = null; i = S.Interactua("parada", m.Pos, 1.5f, 0.6f, o => { if (!Jugando || Quien() != m) { i.Borrar = true; return null; } return o != m && o.Mini == "" && !P.EsMaquina(o) ? "Tomar la bandeja" : null; }, o => { if (!S.Quitar(m, "bandeja")) return; Participa(o); i.Borrar = true; Tomar(o); if (Quien() == null) Tomar(m); }); i.Sigue = m.Id; i.Prioridad = 1;
        }
        void Bandeja(float dt)
        {
            Monito m = Quien(); if (m == null) { lleva = 0; return; } if (!m.EnPie || !Aqui(m)) { Volver(m); return; }
            float v = m.Mov.Vel.XZ.Largo, giro = Math.Abs(Mate.DifAngulo(rumboAntes, m.Mov.Rumbo)) / dt; rumboAntes = m.Mov.Rumbo; bool agachado = m.Ent.Tiene(Boton.Agachar), afirma = false; float a = v < 0.3f ? -0.45f : v > 3.9f ? 0.8f : 0.05f + 0.26f * Movimiento.Tambaleo(m.Curadera);
            if (giro > 2.5f && v > 0.5f) a += 0.3f; if (agachado && v > 0.3f) a = 0.02f; if (EnZona(m, "trapeado") && Suceso == "piso_trapeado" && v > 1f) a += 0.3f; if (Suceso == "guerra_papas") a += 0.12f;
            foreach (Monito o in S.Monitos) if (o != m && Aqui(o) && o.EnPie) { float d = V2.Dist(o.Mov.Pos.XZ, m.Mov.Pos.XZ); if (d < 0.85f && v > 1f && (o.Mov.Vel - m.Mov.Vel).Largo > 1.5f) a += 0.6f; else if (d < 2f && d > 0.8f) afirma = true; }
            if (afirma && a > 0f) a *= 0.6f; vuelco = Mate.Limitar(vuelco + a * dt, 0f, 1f); tVuelco -= dt; if (tVuelco <= 0f) { tVuelco = 0.25f; S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Bandeja + "|", A = m.Id, N = vuelco, Pos = m.Pos, Para = -1, Radio = 30f }); }
            if (vuelco < 1f && m.Mov.Estado != Estado.Flop) return; while (S.Quitar(m, "bandeja")) { } SeCayo(m);
        }
        public override void AlCaerse(Monito m, string item, Objeto o) { if (item != "bandeja") return; o.Borrar = true; SeCayo(m); }
        void SeCayo(Monito m)
        {
            lleva = 0; vuelco = 0f; caidas++; Limpia = false; Objeto o = S.CrearObjeto(TipoObjeto.Charco, m.Mov.Pos + new V3(0f, 0.03f, 0f), 30f, m.Id); o.Radio = 1f; S.Sonido("vidrio", m.Pos, 0.8f, 25f); S.Visual("salpicon", m.Pos, 1.5f, m.Id); S.Aviso("ruido", m, "15"); S.DecirUna(m, m.Ficha.FrasesBotado, 25f);
            if (caidas >= 3) { Perder("Botaron la tercera bandeja. Ya no les venden más"); return; } ATodos("Se cayó la bandeja. Ya están preparando otra", 2); Pasar(Paso.Preparar); Toca("Se cayó. Esperen la otra bandeja", caidas, 3);
        }
        /// <summary>Se durmió, lo botaron o quiso irse con ella: la bandeja vuelve al retiro.</summary>
        void Volver(Monito m) { while (S.Quitar(m, "bandeja")) { } lleva = 0; vuelco = 0f; ATodos("La bandeja volvió al mesón. Que la tome otro", 0); }
        public override bool AlSalir(Monito m) { if (m.TieneItem("bandeja")) Volver(m); return true; }
        void Servir(Monito m) { if (!S.Quitar(m, "bandeja")) return; lleva = 0; S.Sonido("comer", m.Pos, 1f, 25f); foreach (Monito o in S.Monitos) if (Aqui(o) && V3.Dist(o.Mov.Pos, En("mesa_grupo")) < 7f) Participa(o); if (mal) Limpia = false; Ganar(Limpia ? "¡El bajón perfecto!" : "Guata llena, corazón contento"); }
        void Liberar(Monito m) { mesaTomada = false; if (colado != null) { S.Decir(colado.N, m.Ficha.Labia >= 3 ? "Ya, ya. Estaba guardándotela" : "Qué mala onda"); colado.Ir(En("puerta"), 2.4f); colado = null; } }
        public override void AlGolpe(Monito quien, Cuerpo a) { if (colado != null && a == colado.N && mesaTomada) { Participa(quien); Liberar(quien); } }

        // ---------- la máquina ----------
        public override bool Guiar(Monito m, out Interactuable usar, out V3 ir)
        {
            usar = null; ir = m.Mov.Pos; if (Quien() == m) { if (vuelco > 0.6f && m.Mov.Vel.XZ.Largo > 0.3f || vuelco > 0.25f && m.Mov.Vel.XZ.Largo < 0.3f) return true; ir = En("mesa_grupo"); if (V3.Dist(ir, m.Mov.Pos) < 1.2f) usar = Mesa(m); return true; }
            return false;
        }
        Interactuable Mesa(Monito m) { foreach (Interactuable i in S.Interactuables) if (i.Tipo == "parada" && V3.Dist(i.Pos, En("mesa_grupo")) < 0.1f && i.Texto(m) != null) return i; return null; }
        /// <summary>Mientras sale el pedido, o si la bandeja la lleva otro: a guardar la mesa.</summary>
        protected override bool DondeEsperar(Monito m, out V3 donde) { donde = En("mesa_grupo"); return paso == Paso.Preparar || paso == Paso.Llevar; }
        public override V3 PuestoDe(Monito m, int i)
        {
            if (Jugando && paso != Paso.Pedir && i % 2 == 0) return En("mesa_grupo") + (Mate.Dir(i * 1.1f) * 1.2f).Con(0f) + new V3(0.6f, 0f, 0f); return L.AMundo(new V3(-4.6f + (i % 4) * 1.5f, 0f, 2.2f - (i / 4) * 0.4f));
        }

        // ---------- cosas que pasan ----------
        static readonly string[] Todos = { "rive_mods", "piso_trapeado", "maquina_helados", "mesa_cobs", "dormido_juegos", "guardia_cierra", "entendio_mal", "guerra_papas", "piscina_cheddar" };
        public override string[] Sucesos { get { return Todos; } }
        protected override float Pasa(string id)
        {
            yaPidio.Clear(); ModuloParadas.Actor a;
            switch (id)
            {
                case "rive_mods": a = P.PonerEn(this, id, "rive", "rive_mods"); if (a != null) S.Decir(a.N, "Epa, compa. Mesa del fondo. Trae plata o trae pilas"); return 22f;
                case "piso_trapeado": ATodos("Recién trapearon el medio. Se resbala", 2); S.Sonido("agua", En("caja"), 0.6f, 25f); return 25f;
                case "maquina_helados": ATodos("Dicen que hoy la máquina de helados sí funciona", 0); return 25f;
                case "mesa_cobs": brindaron = false; tCobs = 0f; foreach (string s in cobs) { a = P.PonerEn(this, id, s, "del_cobs"); if (a != null) a.Fijo = true; } ATodos("Llegaron los del COBS. Si pasas corriendo al lado, te tacklean", 2); S.Sonido("grito", En("mesa_cobs"), 0.8f, 30f); return 25f;
                case "dormido_juegos": a = P.PonerEn(this, id, "dormido", "curao_bandejon"); if (a != null) { a.Fijo = true; S.Decir(a.N, "zzz"); S.Visual("zzz", a.N.Pos + new V3(0, 1f, 0), 20f, a.N.Id); } ATodos("Hay alguien durmiendo en el pelotero"); return 30f;
                case "guardia_cierra": guardiaListo = false; guardia = P.PonerEn(this, id, "guardia", "guardia_candelaria", "segurito"); if (guardia != null) { guardia.N.Mente = this; S.Decir(guardia.N, "Jóvenes, estamos cerrando"); } ATodos("El guardia quiere cerrar. Que alguien le converse", 2); return 11f;
                case "entendio_mal": if (paso != Paso.Pagar && paso != Paso.Preparar) return 0f; mal = true; if (cajera != null) S.Decir(cajera.N, "Listo: cuarenta y tres mayonesas"); ATodos("En la caja entendieron cualquier cosa. Hay que corregirlo", 2); return 24f;
                case "guerra_papas": ATodos("¡GUERRA DE PAPAS!", 1); S.Sonido("risa", Centro, 1f, 30f); return 12f;
                case "piscina_cheddar": a = P.PonerEn(this, id, "cliente", "el_pegote", "curao_bandejon"); if (a != null) S.Decir(a.N, "¡¿LES QUEDA PISCINA DE CHEDDAR?!"); return 18f;
            }
            return 0f;
        }
        protected override void MientrasPasa(string id, float dt)
        {
            if (id == "guerra_papas" && S.Tick % 20 == 0) { foreach (Monito m in S.Monitos) if (Aqui(m) && m.EnPie) { S.Despabilar(m, 1f); if (S.Azar.Prob(0.3f)) S.Visual("salpicon", m.Pos + new V3(0, 1.4f, 0), 0.5f, m.Id); } }
            if (id == "mesa_cobs" && !brindaron)
            {
                tCobs -= dt; if (tCobs > 0f) return; V3 c = En("mesa_cobs"); foreach (Monito m in S.Monitos) if (Aqui(m) && m.EnPie && m.Mov.Vel.XZ.Largo > 4f && V3.Dist(m.Mov.Pos, L.AMundo(new V3(-1.8f, 0f, 0.7f))) < 3f) { tCobs = 4f; S.Flop(m, (m.Mov.Vel.XZ.Normal * -4f).Con(3f), 1f); S.Sonido("golpe", m.Pos); S.Toast(m, "\"¡TACKLE!\"", 2); break; }
            }
        }
        protected override void DejaDePasar(string id, bool solo)
        {
            if (id == "guardia_cierra") { if (solo && !guardiaListo) { Queda = Math.Max(6f, Queda - 15f); ATodos("Apagó la mitad de las luces: 15 segundos menos", 2); } guardia = null; }
            if (id == "entendio_mal" && solo && mal) { mal = false; Limpia = false; ATodos("Vienen puras mayonesas. Tala, feliz", 0); }
        }
        void Mod(Monito m)
        {
            yaPidio.Add(m.Id); float r = S.Azar.F(); if (r < 0.45f) { m.Poner("rapido", 12f, 1.25f); S.Toast(m, "Pata de fibra: 12 segundos volando bajo", 1); } else if (r < 0.75f) S.Toast(m, "Se pegó en 99%. Full vanilla, compa", 0); else { m.Poner("lento", 6f, 0.8f); S.Toast(m, "Venía malo: quedaste con lag", 2); }
        }
        /// <summary>El piso recién trapeado: corriendo te vas al suelo, caminando patinas, agachado no pasa nada.</summary>
        void Mojado(float dt)
        {
            if (Suceso != "piso_trapeado") return; foreach (Monito m in S.Monitos) { if (!m.EnPie || !Aqui(m) || !m.Mov.EnSuelo || !EnZona(m, "trapeado") || m.Ent.Tiene(Boton.Agachar)) continue; float v = m.Mov.Vel.XZ.Largo; if (v > 4.2f && S.Azar.Prob(1.2f * dt)) { S.Flop(m, (m.Mov.Vel.XZ * 0.7f).Con(2.6f), 1.1f); S.Sonido("tropiezo", m.Pos); } else if (v > 2.4f) m.Poner("resbala", 0.2f); }
        }
    }
}
