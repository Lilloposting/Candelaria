using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Items: qué hace cada uno, recogerlos, pasarlos, lanzarlos y lo que queda funcionando en el suelo. El helado caído está en ModuloItems.Helado.cs.</summary>
    public sealed partial class ModuloItems : Modulo
    {
        /// <summary>Algo que sigue haciendo efecto en el suelo.</summary>
        sealed class Activo { public Objeto O; public string Que; public float Queda, Pulso; }
        /// <summary>Algo que le pasa a un monito dentro de un rato.</summary>
        struct Luego { public float T; public int Quien; public string Que; }

        readonly List<Objeto> vuelos = new List<Objeto>(); readonly List<Activo> activos = new List<Activo>(); readonly List<Luego> luego = new List<Luego>();
        readonly HashSet<int> vistos = new HashSet<int>(), pasables = new HashSet<int>(); readonly Dictionary<int, string> textos = new Dictionary<int, string>();
        static readonly string[] Botin = { "agua", "bebida", "chela", "papas", "cono", "cono", "petardo", "hielo", "curita", "monster", "celular_robado", "bocina", "pan_con_queso", "donuts" };
        static readonly Func<Npc, bool> Mala = n => n.Hostil && n.Vida > 0f, Paco = n => n.Ficha.Clase == "autoridad" || n.Ficha.Id == "pacos" || n.Ficha.Id == "segurito";

        protected override void AlConectar()
        {
            S.AlMensaje += (slot, m) => { if (m.Tipo != "guardar" || S.Fase != Fase.Run) return; Monito x = S.MonitoDe(slot); if (x != null && x.EnPie) S.Guardar(x, Mate.Limitar(m.A, Reglas.ManoIzq, Reglas.ManoDer)); };
            S.AlAviso += (clave, quien, txt) => { if (clave == "se_cayo" && txt == "helado" && quien is Monito) HeladoAlSuelo((Monito)quien); };
        }
        public override void TerminarRun() { vuelos.Clear(); activos.Clear(); luego.Clear(); vistos.Clear(); pasables.Clear(); textos.Clear(); reacciones.Clear(); }
        public override void IniciarRun()
        {
            foreach (Monito m in S.Monitos) { ItemInfo i = CatalogoItems.Inicial(m.Ficha.Id); if (i != null && string.IsNullOrEmpty(m.Items[Reglas.ManoDer])) { m.Items[Reglas.ManoDer] = i.Id; m.Cantidad[Reglas.ManoDer] = i.Usos; } }      // cada uno sale con lo suyo en la mano libre
            IList<Lugar> l = S.Mundo.Lugares; if (l.Count == 0) return;
            Lugar c = S.Mundo.BuscarLugar("candelaria");          // nada botado en la misma salida de la disco: lo de la puerta se encuentra caminando
            for (int i = 0; i < 14; i++) { V2 p = new V2(0, 0); for (int k = 0; k < 6 && (k == 0 || c != null && V2.Dist(p, c.Entrada) < Reglas.SalidaCosas); k++) p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, S.Azar.Uno(l).Entrada, 8f, 40f)); if (c != null && V2.Dist(p, c.Entrada) < Reglas.SalidaCosas) continue; S.CrearObjeto(TipoObjeto.Item, p.Con(S.Mundo.Suelo(p.X, p.Z, 2f) + 0.1f), -1f, 0, S.Azar.Uno(Botin)); }
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            Registrar();
            for (int i = 0; i < S.Monitos.Count; i++) TickMonito(S.Monitos[i], dt);
            for (int i = vuelos.Count - 1; i >= 0; i--) if (vuelos[i].Borrar || Volar(vuelos[i], dt)) vuelos.RemoveAt(i);
            for (int i = activos.Count - 1; i >= 0; i--) if (TickActivo(activos[i], dt)) activos.RemoveAt(i);
            for (int i = luego.Count - 1; i >= 0; i--) { Luego x = luego[i]; x.T -= dt; if (x.T > 0f) { luego[i] = x; continue; } luego.RemoveAt(i); Cumplir(x); }
            TickHelado(dt); Patinar(dt); if (S.Tick % Reglas.Hz == 0) SeLoLlevan();
        }

        /// <summary>Todo Objeto de tipo Item que aparezca, lo haya creado quien sea, se puede recoger.</summary>
        void Registrar()
        {
            for (int i = 0; i < S.Objetos.Count; i++)
            {
                Objeto o = S.Objetos[i]; if (o.Tipo != TipoObjeto.Item || o.Borrar) continue;
                if (o.Item == Cosas.Lucas)
                {
                    if (o.Extra == 0) o.Extra = CatalogoItems.Variante(Cosas.Lucas); if (o.T < 0.7f) continue; Monito m = S.MonitoCerca(o.Pos, 1.2f); if (m != null && m.Cabe(Cosas.Lucas) && S.Recoger(m, o)) S.Visual("billetes", o.Pos);      // al pasar por encima
                    continue;
                }
                if (vistos.Add(o.Id)) Recogible(o);
            }
            for (int i = 0; i < S.Monitos.Count; i++) if (pasables.Add(S.Monitos[i].Id)) Pasable(S.Monitos[i]);
        }
        void Recogible(Objeto o)
        {
            if (!Cosas.Personal(o.Item)) o.Item = CatalogoItems.Normal(o.Item); else o.Marcar(Marca.Brillo, true); o.Extra = CatalogoItems.Variante(o.Item); string txt = "Recoger " + Nombre(o.Item) + (Cosas.Tipo(o.Item) == Cosas.Billetera && o.Cantidad > 1 ? " (" + (o.Cantidad - 1) + " lucas)" : "");
            S.Interactua("recoger", o.Pos, 1.6f, 0f, m => !o.Borrar && m.Disponible() && m.Cargando == 0 ? txt : null, m => Recoger(m, o)).Sigue = o.Id;
        }
        void Pasable(Monito a)
        {
            Interactuable x = S.Interactua("pasar", a.Pos, 1.5f, 0f, m => m != a && S.TFase >= Reglas.SalidaCalma && m.Disponible() && m.Cargando == 0 && a.Disponible() && m.ItemActual != "" && a.Cabe(m.ItemActual) ? TextoPasar(m, a) : null, m => Pasar(m, a)); x.Sigue = a.Id; x.Prioridad = -1;
        }
        string Nombre(string cosa) { string n = CatalogoItems.Nombre(cosa, S.Fichas); return n.Length > 0 ? char.ToLowerInvariant(n[0]) + n.Substring(1) : n; }
        string TextoPasar(Monito m, Monito a) { int k = CatalogoItems.Variante(m.ItemActual) << 16 | a.Id; string t; if (!textos.TryGetValue(k, out t)) textos[k] = t = "Pasarle " + CatalogoItems.Nombre(Cosas.Tipo(m.ItemActual)).ToLowerInvariant() + " a " + a.Ficha.Nombre; return t; }
        /// <summary>A la mano libre (o al bolsillo si es chico). Con las manos llenas cambia lo que tiene elegido en una mano, si no es algo personal.</summary>
        void Recoger(Monito m, Objeto o)
        {
            if (o.Borrar) return; if (!m.Cabe(o.Item) && m.Casilla >= Reglas.Bolsillos && !Cosas.Personal(m.ItemActual)) S.AlSuelo(m, m.Casilla);
            if (!Cosas.Personal(o.Item) && m.TieneItem(o.Item) ? S.Dar(m, o.Item, o.Cantidad) : S.Recoger(m, o)) { o.Borrar = true; S.Toast(m, CatalogoItems.Nombre(o.Item, S.Fichas), 1); }
        }
        Objeto AlSuelo(string item, V3 p, int dueno, int cantidad = 1) { Objeto o = S.CrearObjeto(TipoObjeto.Item, p + new V3(0, 0.1f, 0), Cosas.Personal(item) ? -1f : 180f, dueno, item); o.Cantidad = cantidad; return o; }
        /// <summary>Saca uno de esa casilla (o la cosa entera, si es personal: la billetera va con su plata). Devuelve cuánto salió.</summary>
        static int Sacar(Monito m, int casilla) { int n = Cosas.Personal(m.Items[casilla]) ? m.Cantidad[casilla] : 1; m.Cantidad[casilla] -= n; if (m.Cantidad[casilla] <= 0) { m.Items[casilla] = null; m.Cantidad[casilla] = 0; } return n; }
        void Pasar(Monito m, Monito a)
        {
            string it = m.ItemActual; if (it == "" || !a.Cabe(it)) return;
            S.Dar(a, it, Sacar(m, m.Casilla)); S.Toast(a, m.Ficha.Nombre + " te pasó " + Nombre(it), 1); S.Sonido("compra", a.Pos, 0.4f, 12f);
        }
        /// <summary>Un celular, billetera o llaves que lleva más de un minuto botado se lo puede llevar el primero que pase.</summary>
        void SeLoLlevan()
        {
            for (int i = 0; i < S.Objetos.Count; i++)
            {
                Objeto o = S.Objetos[i]; if (o.Borrar || o.Tipo != TipoObjeto.Item || o.T < 60f || !Cosas.Personal(o.Item) || !S.Azar.Prob(0.25f)) continue; Npc n = S.NpcCerca(o.Pos, 2f, Ladron); if (n == null) continue;
                o.Borrar = true; Monito d = S.Buscar(o.Dueno) as Monito; if (d != null) S.Toast(d, n.Ficha.Nombre + " se llevó " + Nombre(o.Item), 2); S.Aviso("se_robaron", n, o.Item);
            }
        }
        static readonly Func<Npc, bool> Ladron = n => n.Ficha.Clase != "jefa" && n.Ficha.Clase != "tienda" && n.Ficha.Velocidad > 0f;

        void TickMonito(Monito m, float dt)
        {
            if (!m.EnPie) return;
            for (int i = 0; i < m.Items.Length; i++) if (m.Items[i] != null && m.Items[i].IndexOf(':') < 0 && CatalogoItems.Variante(m.Items[i]) != 0) m.Items[i] = CatalogoItems.Normal(m.Items[i]);
            if (m.Linterna && m.TieneItem("linterna_buena")) m.Bateria = Math.Min(100f, m.Bateria + Reglas.BateriaLinterna * dt);
            if (m.Tiene("reu")) Reunir(m);
            if (m.Apreto(Boton.Lanzar) && m.ItemActual != "" && m.Cargando == 0 && m.Disponible()) { m.Tragar(Boton.Lanzar); if (m.Casilla >= Reglas.Bolsillos || S.Sacar(m, m.Casilla)) Lanzar(m, Math.Max(m.Casilla, Reglas.ManoIzq), 1f); }
        }
        void Reunir(Monito centro) { foreach (Monito o in S.Monitos) if (o != centro && o.EnPie && V2.Punto(o.Vel.XZ, centro.Pos.XZ - o.Pos.XZ) > 0f && V3.Dist(o.Pos, centro.Pos) > 4f && !o.Tiene("rapido")) o.Poner("rapido", 0.5f, 1.15f); }
        void Cumplir(Luego x)
        {
            Monito m = S.Buscar(x.Quien) as Monito; if (m == null || !m.EnPie) return;
            switch (x.Que)
            {
                case "fundido": m.Mov.Pila = 0f; m.Mov.EsperaPila = 2f; m.Poner("lento", 6f, 0.75f); S.Toast(m, "Se te pasó la energética", 2); break;
                case "helado_usa": if (S.Dar(m, "helado")) S.Toast(m, "Llegó el helado de USA", 1); break;
            }
        }

        // ---------- lanzar ----------
        /// <summary>Lo tira hacia donde mira. fuerza 1 = lanzamiento normal; menos, lo deja caer cerca.</summary>
        void Lanzar(Monito m, int mano, float fuerza)
        {
            string item = m.Items[mano]; if (string.IsNullOrEmpty(item)) return; int cantidad = Sacar(m, mano);
            V2 d = Mate.Dir(m.Ent.Rumbo); m.Mov.Rumbo = m.Ent.Rumbo; m.DarPila(-4f); float v = (item == "pelota_rugby" ? 15f : 11.5f) * fuerza;
            Objeto o = S.CrearObjeto(TipoObjeto.Proyectil, m.Pos + (d * 0.6f).Con(1.3f), -1f, m.Id, item); o.Cantidad = cantidad; o.Vel = (d * v).Con(4.2f * fuerza); o.Rumbo = m.Rumbo; o.Extra = CatalogoItems.Variante(item); o.Radio = 0.3f;
            vuelos.Add(o); if (item == "petardo") { activos.Add(new Activo { O = o, Que = "petardo", Queda = 2.2f }); o.Marcar(Marca.Brillo, true); }
            S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = item, N = 3, Pos = m.Pos, Para = -1, Radio = 40 });
        }
        /// <summary>Un tick de vuelo. true = ya terminó.</summary>
        bool Volar(Objeto o, float dt)
        {
            o.Vel.Y -= 14f * dt; Choque c; V3 p = S.Mundo.Mover(o.Pos, new V3(o.Vel.X * dt, Math.Max(0f, o.Vel.Y * dt), o.Vel.Z * dt), 0.15f, 0.3f, out c);
            if (c.Muro) { V2 v = o.Vel.XZ; v = (v - c.Normal * (2f * V2.Punto(v, c.Normal))) * 0.3f; o.Vel = v.Con(o.Vel.Y); }
            float suelo = S.Mundo.Suelo(p.X, p.Z, o.Pos.Y); if (o.Vel.Y < 0f) p.Y = o.Pos.Y + o.Vel.Y * dt; bool cae = p.Y <= suelo + 0.05f; if (cae) p.Y = suelo; o.Pos = p;
            if (!cae && o.T < 6f)
            {
                foreach (Npc n in S.Npcs) if (!n.Borrar && n.Vida > 0f && Toca(o, n)) { LePega(o, n); return true; }
                foreach (Monito m in S.Monitos) if (m.EnPie && (m.Id != o.Dueno || o.T > 0.5f) && m.Mov.Estado != Estado.Adentro && m.Mov.Estado != Estado.EnAuto && Toca(o, m)) { LoCacha(o, m); return true; }
                return false;
            }
            Caer(o); return true;
        }
        static bool Toca(Objeto o, Cuerpo c) { float y = o.Pos.Y - c.Pos.Y; return y > -0.3f && y < 1.9f && V2.Dist(o.Pos.XZ, c.Pos.XZ) < c.Radio + 0.45f; }
        void LePega(Objeto o, Npc n)
        {
            ItemInfo i = CatalogoItems.Buscar(o.Item); float dano = i == null ? 4f : i.Tipo == "trago" ? 10f : o.Item == "parlante" || o.Item == "cono" ? 9f : 5f; bool jefa = n.Ficha.Clase == "jefa";
            S.Sonido("golpe", o.Pos); S.Visual("estrellas", o.Pos); if (n.Hostil) { S.Danar(n, S.Buscar(o.Dueno), dano, "le llegó " + CatalogoItems.Nombre(o.Item)); if (jefa) n.Poner("lento", 1.2f, 0.8f); else S.Aturdir(n, 0.9f); } Caer(o);
        }
        void LoCacha(Objeto o, Monito m)
        {
            if (o.Item != "petardo" && m.Cabe(o.Item) && S.Dar(m, o.Item, o.Cantidad)) { o.Borrar = true; S.Toast(m, "Cachaste " + Nombre(o.Item), 1); return; }
            S.Flop(m, (o.Vel.XZ * 0.2f).Con(1.5f), 0.6f); S.Sonido("golpe", m.Pos); Caer(o);
        }
        /// <summary>Tocó el suelo (o a alguien): cada cosa hace lo suyo.</summary>
        void Caer(Objeto o)
        {
            if (o.Item == "petardo") { o.Vel = new V3(0, 0, 0); o.Pos.Y = S.Mundo.Suelo(o.Pos.X, o.Pos.Z, o.Pos.Y); return; }      // sigue con la mecha prendida
            o.Borrar = true; ItemInfo i = CatalogoItems.Buscar(o.Item); V3 p = o.Pos; p.Y = S.Mundo.Suelo(p.X, p.Z, p.Y);
            if (i != null && i.Tipo == "trago") { S.Sonido("vidrio", p); S.Visual("salpicon", p); Ruido(o, "15"); return; }
            switch (o.Item)
            {
                case "hielo": Charco(TipoObjeto.Charco, o, p, 16f, 2.2f); S.Sonido("vidrio", p, 0.6f); break;
                case "piscina_cheddar": Charco(TipoObjeto.Charco, o, p, 14f, 3f); break;
                case "aceite_oliva": Charco(TipoObjeto.Aceite, o, p, 12f, 2f); S.Sonido("vidrio", p, 0.6f); break;
                case "donuts": Charco(TipoObjeto.Donuts, o, p, 25f, 0.6f); break;
                case "celular_robado": Prender(S.CrearObjeto(TipoObjeto.Celular, p, 12f, o.Dueno, o.Item), o.Item, 12f, 0.4f); break;
                case "parlante": Prender(S.CrearObjeto(TipoObjeto.Proyectil, p, 14f, o.Dueno, o.Item), o.Item, 14f, 0.5f); break;
                case "helado": Aplastar(p, o.Dueno); break;
                case "pelota_rugby": Prender(AlSuelo(o.Item, p, o.Dueno), o.Item, 4f, 0.4f); break;
                default: AlSuelo(o.Item, p, o.Dueno, o.Cantidad); S.Sonido("caida", p, 0.4f, 15f); break;
            }
        }
        void Charco(TipoObjeto t, Objeto de, V3 p, float dura, float radio) { Objeto o = S.CrearObjeto(t, p, dura, de.Dueno, de.Item); o.Radio = radio; o.Extra = CatalogoItems.Variante(de.Item); S.Visual("salpicon", p, radio); }
        void Prender(Objeto o, string que, float dura, float radio) { o.Radio = radio; o.Extra = CatalogoItems.Variante(que); o.Marcar(Marca.Brillo, true); activos.Add(new Activo { O = o, Que = que, Queda = dura }); }
        void Ruido(Entidad de, string radio) { S.Aviso("ruido", de, radio); }

        /// <summary>true = ya se acabó.</summary>
        bool TickActivo(Activo a, float dt)
        {
            Objeto o = a.O; if (o.Borrar) return true; a.Queda -= dt; a.Pulso -= dt; bool pulso = a.Pulso <= 0f; if (pulso) a.Pulso = 1f;
            switch (a.Que)
            {
                case "petardo": if (a.Queda <= 0f) { Explotar(o); return true; } if (pulso) S.Visual("chispas", o.Pos); return false;
                case "celular_robado": if (pulso) { S.Sonido("celular", o.Pos, 1f, 30f); S.Visual("notas", o.Pos); Ruido(o, "30"); } break;
                case "parlante": if (pulso) { S.Sonido("cumbia", o.Pos, 1f, 35f); S.Visual("notas", o.Pos); Ruido(o, "35"); foreach (Npc n in S.Npcs) if (n.Hostil && V3.Dist(n.Pos, o.Pos) < 6f) { if (n.Ficha.Clase == "jefa") n.Poner("lento", 1.3f, 0.6f); else n.Poner("bailando", 1.3f); } } break;
                case "pelota_rugby": if (pulso) Ruido(o, "15"); break;
            }
            return a.Queda <= 0f;
        }
        void Explotar(Objeto o)
        {
            o.Borrar = true; S.Sonido("petardo", o.Pos, 1f, 80f); S.Visual("explosion", o.Pos, 3f); Ruido(o, "50"); Entidad quien = S.Buscar(o.Dueno);
            for (int i = 0, k = S.Npcs.Count; i < k; i++) { Npc n = S.Npcs[i]; float d = V3.Dist(n.Pos, o.Pos); if (d > 5.5f || !n.Hostil) continue; if (n.Ficha.Clase == "jefa") n.Poner("lento", 2f, 0.6f); else S.Aturdir(n, 2.5f); S.Empujar(n, Lejos(o.Pos, n.Pos, 5f, 2f)); S.Danar(n, quien, 8f, "le reventó un petardo"); }
            foreach (Monito m in S.Monitos) if (V3.Dist(m.Pos, o.Pos) < 3f) S.Flop(m, Lejos(o.Pos, m.Pos, 5f, 4f), 1.2f);
        }
        static V3 Lejos(V3 de, V3 a, float fuerza, float arriba) { V2 d = (a - de).XZ; return ((d.Largo2 < 0.01f ? new V2(0, 1) : d.Normal) * fuerza).Con(arriba); }
        /// <summary>Correr sobre hielo, un charco, helado o waja bota a los monitos. El aceite lo ven los poderes, y a la gente del pueblo la bota su propio módulo.</summary>
        void Patinar(float dt)
        {
            for (int i = 0; i < S.Objetos.Count; i++)
            {
                Objeto o = S.Objetos[i]; if (o.Borrar || o.Tipo != TipoObjeto.Charco && o.Tipo != TipoObjeto.Vomito && o.Tipo != TipoObjeto.Helado) continue; bool pegajoso = o.Item == "piscina_cheddar";
                foreach (Monito m in S.Monitos)
                {
                    if (m.Mov.Estado != Estado.DePie || V3.Dist(m.Pos, o.Pos) > o.Radio || m.Id == o.Dueno && o.T < 3f || m.Tiene("escudo") || m.Tiene("no_resbala")) continue; if (pegajoso) { m.Poner("lento", 0.4f, 0.6f); continue; }
                    m.Poner("resbala", 0.3f); if (m.Vel.XZ.Largo < 3.8f || !S.Azar.Prob(2.2f * dt)) continue; S.Flop(m, (m.Vel.XZ * 0.5f).Con(2.2f), 1.2f, Reglas.SueltaTropiezo, "tropiezo"); S.Sonido("tropiezo", m.Pos); if (o.Tipo == TipoObjeto.Helado) o.Borrar = true;
                }
            }
        }

        // ---------- golpes ----------
        public override float AlDanar(Cuerpo victima, Entidad quien, float dano, string causa)
        {
            Monito m = victima as Monito; if (m == null || quien == null) return dano;            // caídas, río y sol no se aguantan con un cono
            if (m.Tiene("valiente")) dano *= 0.75f;
            bool cono = m.Tiene("cono");
            if (cono || m.TieneItem("cabezal_usado"))
            {
                float quedan = m.Fuerza("cono", 1f) - 1f; if (cono) { m.Sacar("cono"); if (quedan >= 1f) m.Poner("cono", 900f, quedan); } else { S.Quitar(m, "cabezal_usado"); S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = "cabezal_usado", N = 2, Pos = m.Pos, Para = -1, Radio = 40 }); }
                m.Poner("escudo", 0.6f); S.Sonido("golpe", m.Pos); S.Visual("chispas", m.Pos); S.Toast(m, cono ? "El cono te salvó" : "El cabezal aguantó. Era el último", 1); return 0f;
            }
            return dano;
        }
    }
}
