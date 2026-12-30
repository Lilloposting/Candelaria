using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Cosas chicas entremedio de los encuentros: sin pantalla ni aviso, cada 40 a 90 s, 3 a 6 por run, cerca de alguien y nunca con la jefa encima.</summary>
    public sealed partial class ModuloEncuentros
    {
        public static readonly string[] IdsSucesos = { "choque_bandejon", "jotea", "pegote", "el_monje", "funado_cobs", "confundido", "quiltro_ladron", "foto", "regadores", "alarma", "scooter", "cumpleanera", "karaoke", "lata", "carrera", "prestame", "soy_pepo" };
        const int Pedidos = 5;             // los cinco primeros los pidió el dueño: al menos dos por run
        readonly List<Suceso> sucesos = new List<Suceso>(); readonly List<string> cola = new List<string>(); float tSuceso; int quedanSucesos;
        public IList<Suceso> Sucesos { get { return sucesos; } }
        /// <summary>Los que pueden salir en lo que queda de noche, en orden.</summary>
        public IList<string> Cola { get { return cola; } }
        static Suceso NuevoSuceso(string id)
        {
            switch (id)
            {
                case "choque_bandejon": return new SucChoque(); case "jotea": return new SucJotea(); case "pegote": return new SucPegote("el_pegote", 0.85f, 20f, null); case "el_monje": return new SucPegote("el_monje", 0.80f, 25f, "monje"); case "funado_cobs": return new SucFunado(); case "confundido": return new SucConfundido();
                case "quiltro_ladron": return new SucQuiltro(); case "foto": return new SucFoto(); case "regadores": return new SucRegadores(); case "alarma": return new SucAlarma(); case "scooter": return new SucScooter(); case "cumpleanera": return new SucCanto(true); case "karaoke": return new SucCanto(false);
                case "lata": return new SucLata(); case "carrera": return new SucCarrera(); case "prestame": return new SucPrestame(); case "soy_pepo": return new SucPepo();
            }
            return null;
        }
        void PartirSucesos()
        {
            cola.Clear(); List<string> a = new List<string>(), b = new List<string>(); for (int i = 0; i < IdsSucesos.Length; i++) (i < Pedidos ? a : b).Add(IdsSucesos[i]); S.Azar.Barajar(a); S.Azar.Barajar(b);
            quedanSucesos = S.Azar.Entre(3, 7); cola.Add(a[0]); cola.Add(a[1]); a.RemoveRange(0, 2); b.AddRange(a); S.Azar.Barajar(b); int k = S.Azar.Entre(0, 2); cola.InsertRange(S.Azar.Entre(0, 2), b.GetRange(0, k)); cola.AddRange(b.GetRange(k, b.Count - k)); tSuceso = S.Azar.Entre(35f, 60f);
        }
        void LimpiarSucesos() { foreach (Suceso s in sucesos) if (s.Paso == Paso.ALaVista) s.Desarmar(); sucesos.Clear(); cola.Clear(); }
        void TickSucesos(float dt)
        {
            for (int i = sucesos.Count - 1; i >= 0; i--) { Suceso s = sucesos[i]; s.Vivir(dt); if (s.Paso == Paso.Guardado || s.Paso == Paso.Cerrado && s.Gente.Count == 0) sucesos.RemoveAt(i); }
            if (quedanSucesos <= 0 || cola.Count == 0) return; tSuceso -= dt; if (tSuceso > 0f || S.Tick % 30 != 0) return; if (Sesiones.Count > 0 || GenteViva > MaxGente - 3) { tSuceso = 5f; return; } foreach (Encuentro e in Noche) if (e.Paso == Paso.ALaVista && e.Ocupado) { tSuceso = 5f; return; } foreach (Suceso s in sucesos) if (s.Paso == Paso.ALaVista) { tSuceso = 5f; return; }
            Monito m = null; int n = 0; foreach (Monito x in S.Monitos) if (Libre(x) && S.Azar.Entre(0, ++n) == 0) m = x; if (m == null) return; foreach (Npc x in S.Npcs) if (x.Ficha.Clase == "jefa" && !x.Borrar && V3.Dist(x.Pos, m.Pos) < 40f) { tSuceso = 8f; return; }
            for (int i = 0; i < cola.Count; i++) { string id = cola[i]; if (Soltar(id, m) == null) continue; cola.Remove(id); quedanSucesos--; tSuceso = S.Azar.Entre(40f, 90f); Actividad(); return; } tSuceso = 10f;
        }
        /// <summary>Hace que pase ahora, cerca de m. Null si no se puede (no lleva comida, no hay amigo que rete…).</summary>
        public Suceso Soltar(string id, Monito m)
        {
            Suceso s = NuevoSuceso(id); if (s == null) return null; s.Id = id; s.Num = 0; s.Conectar(this, S, T); s.Quien = m; if (!s.Puede()) return null; V2 p = m.Pos.XZ; bool ok = false; for (int i = 0; i < 8 && !ok; i++) { p = S.Mundo.PuntoCalle(S.Azar, m.Pos.XZ, 10f, s.Lejos); ok = !S.Mundo.EnRio(p.X, p.Z) && !S.Mundo.SoloAuto(p.X, p.Z); } if (!ok) return null;
            s.Pos = p; s.Rumbo = Mate.Rumbo(m.Pos.XZ - p); s.ElegirLugar(); s.Aparecer(); sucesos.Add(s); return s;
        }
    }

    /// <summary>Un suceso: igual que un encuentro, pero aparece altiro cerca de alguien y se va solo.</summary>
    public abstract class Suceso : Encuentro
    {
        internal Monito Quien; public float Edad; protected float Dura = 45f; protected float tFrase2;
        internal virtual float Lejos { get { return 26f; } }
        internal virtual bool Puede() { return true; }
        public override bool ElegirLugar() { return true; }
        public override int Personajes { get { return 1; } }
        protected sealed override void Pasar(float dt) { Edad += dt; tFrase2 += dt; if (Edad > Dura) { Cerrar(); return; } Suceder(dt); }
        protected virtual void Suceder(float dt) { }
        protected bool CadaCuanto(float s) { if (tFrase2 < s) return false; tFrase2 = 0f; return true; }
        protected void Rato(Monito m, string txt, int tono) { S.Toast(m, txt, tono); M.Actividad(); }
        protected bool Seguir(Npc n, Monito m, float rapidez, float radio) { bool llego = Ir(n, m.Pos.XZ, rapidez, radio); if (llego && S.Tick % 10 == 0) Mirar(n, m); return llego; }
        /// <summary>ModuloGente ya lo tomó: aquí no se mueve.</summary>
        protected bool LoMueveOtro(Npc n) { return n.Mente != null && n.Mente != this; }
        /// <summary>Lo crea para ModuloGente (sin Mente); si al rato nadie lo toma, lo mueve el suceso.</summary>
        protected Npc CrearSuelto(string ficha, V2 p) { FichaNpc f = S.Fichas.Npc(ficha); if (f == null) return Crear(ficha, p, Rumbo); Npc n = S.CrearNpc(ficha, p, Rumbo); n.EstadoIA = "patrulla"; n.Caduca = Dura + 20f; gente.Add(n); return n; }
        protected void Adoptar(Npc n) { if (n.Mente == null && Edad > 0.7f) { n.Mente = this; n.Dueno = -1; n.EstadoIA = Propio; } }
    }

    sealed class SucChoque : Suceso
    {
        Npc curao; Auto auto; Interactuable empuja; float t; bool sentado, sacado, pacos; public SucChoque() { Dura = 90f; }
        protected override void Armar()
        {
            Lugar mc = S.Mundo.BuscarLugar("mcdonalds"); float r; V2 b; if (ModuloEncuentros.Puntos.TryGetValue("choque_bandejon", out b) && V2.Dist(b, Pos) < 90f) Pos = b; else if (mc != null && V2.Dist(mc.Entrada, Pos) < 90f) Pos = mc.Entrada + Mate.Dir(mc.RumboEntrada) * 9f; Pos = S.Mundo.PuntoAuto(Pos, out r); auto = PonerAuto(TipoAuto.Transito, Pos, r + 0.7f); auto.Extra = 3; auto.EstadoAuto = "chocado"; curao = Crear("curao_bandejon", Pos + Mate.Dir(r).Derecha * 2.4f, r); S.Sonido("frenazo", auto.Pos); S.Visual("humo", auto.Pos, 20f);
            empuja = Tecla("empujar_auto", auto.Pos - (Mate.Dir(auto.Rumbo) * 1.8f).Con(0f), 2.4f, 9f, m => sacado ? null : "Empujarle el auto (entre dos es más rápido)", m => Sacar(m, null));
            if (curao != null) Tecla("sentar_curao", curao.Pos, 1.7f, 1f, m => sentado ? null : "Sentarlo en la vereda", m => { sentado = true; Participa(m); curao.Mov.Estado = Estado.Sentado; curao.EstadoIA = Propio; S.Curar(m, 20f); S.Decir(curao, "¿Quién puso esto aquí?"); }, curao);
        }
        void Sacar(Monito a, Monito b)
        {
            sacado = true; auto.Rumbo -= 0.7f; float r; auto.Pos = Piso(S.Mundo.PuntoAuto(auto.Pos.XZ + Mate.Dir(auto.Rumbo) * 6f, out r)); auto.Extra = 0; S.Sonido("motor", auto.Pos); Participa(a); if (b != null && b.Jugador >= 0) { Participa(b); Repartir(new[] { a, b }, 5); S.Toast(b, "Entre dos: 5 lucas", 1); } else Premiar(a, b != null ? 5 : 3); Di(curao, "Quedó perfecto. Tomen, pa la bencina"); Dura = Edad + 6f;
        }
        protected override void Suceder(float dt)
        {
            if (!sacado) { Monito a = null, b = null; foreach (Monito m in S.Monitos) if (m.Usando == empuja.Id) { if (a == null) a = m; else b = m; } if (a != null && b == null) b = M.Amigo(auto.Pos.XZ, 6f, x => Papeles.De(x.Ficha.Id) == Papel.SeMete); t = a != null && b != null ? t + dt : Math.Max(0f, t - dt); if (t >= 4f) Sacar(a, b); if (CadaCuanto(6f)) S.Sonido("bocina", auto.Pos, 0.5f, 40f); }
            if (Edad > 30f && !pacos) { pacos = true; S.Sonido("sirena", Piso(Pos)); foreach (Monito m in S.Monitos) if (D(m, Pos) < 40f) S.Toast(m, "Llegan los pacos a ver el choque. Ojo si llevas algo", 2); for (int i = 0; i < 2; i++) CrearSuelto("pacos", Pos + Mate.Dir(i * 2f) * 7f); }
        }
    }

    sealed class SucJotea : Suceso
    {
        static readonly string[] F = { "¿Te caíste del cielo o del bandejón?", "¿Tú eres de aquí o te soñé en la fila del baño?", "Con esa curadera me caso" }; Npc ella; bool listo; public SucJotea() { Dura = 35f; }
        protected override void Armar()
        {
            ella = Crear("la_que_jotea", Pos, Rumbo); if (ella == null) return; ella.EstadoIA = Propio; Monito o = null; foreach (Monito x in S.Monitos) if (x != Quien && x.EnPie && !x.Fantasma && V3.Dist(x.Pos, Quien.Pos) < 3f) o = x; if (o != null && S.Azar.Prob(0.5f)) Quien = o;
            Tecla("jotea", ella.Pos, 2.2f, 6f, m => listo || m != Quien ? null : "Seguirle el juego", m =>
            {
                listo = true; Participa(m); float r = S.Azar.F(); if (r < 0.4f) { CargarPoder(m); Rato(m, "Te dejó inspirado: poder cargado", 1); } else if (r < 0.7f) { Premiar(m, 3); Rato(m, "Apostó con las amigas que le ibas a hablar: 3 lucas", 1); } else { Cobrar(m, 1); M.Telefono(m, "WhatsApp", "Número nuevo", "El número no existe"); Rato(m, "Número falso. Y te sacó una luca", 2); } S.Visual("corazones", m.Pos); Dura = Edad + 4f; ella.EstadoIA = Quieto; ella.Meta = ella.Mov.Pos.XZ;
            }, ella);
        }
        protected override void Suceder(float dt)
        {
            if (!Vivo(ella) || !Quien.EnPie) { Cerrar(); return; } if (listo) return; if (CadaCuanto(4f)) S.DecirUna(ella, F);
            if (Edad > 4f && D(Quien, ella.Mov.Pos.XZ) > 13f) { listo = true; S.Decir(ella, "¡Ah, qué pesado!"); S.Sonido("grito", ella.Pos, 0.7f); Ruido(ella, "20"); Dura = Edad + 3f; ella.EstadoIA = Quieto; ella.Meta = ella.Mov.Pos.XZ; return; } Seguir(ella, Quien, Quien.Usando != 0 ? 0f : 3.2f, 1.6f);
        }
    }

    /// <summary>El Pegote y el Monje: se te pegan, no dejan correr y no paran de hablar. Se le pasan a otro amigo si te acercas; con Tala se quedan conversando para siempre.</summary>
    sealed class SucPegote : Suceso
    {
        static readonly string[] FPeg = { "Y ahí le dije... no, espérate, antes de eso...", "Te lo hago cortito", "Me falta un detalle" }, FMonje = { "Eso también es de mi viejo", "¿Cachai quién es mi viejo?", "Mi viejo compró Chile, pero en cuotas" };
        readonly string ficha, efecto; readonly float lento, dura; Npc n; float pegado; public SucPegote(string f, float l, float d, string e) { ficha = f; lento = l; dura = d; efecto = e; Dura = d + 25f; }
        protected override void Armar()
        {
            n = efecto == null ? Crear(ficha, Pos, Rumbo) : CrearSuelto(ficha, Pos); if (n == null) return; if (n.Mente == this) n.EstadoIA = Propio;
            if (efecto != null) Tecla("monje", n.Pos, 2f, 0f, m => n.Tiene("aturdido") ? null : "Decirle \"el viejo de otro es más dueño\"", m => { Participa(m); S.Aturdir(n, 8f); m.Sacar(efecto); S.Decir(n, "¿Cómo... más dueño?"); S.Visual("grito", n.Pos, 1f, n.Id); }, n);
        }
        protected override void Suceder(float dt)
        {
            if (!Vivo(n)) { Cerrar(); return; } if (efecto != null) Adoptar(n);
            if (LoMueveOtro(n)) { Monito o = S.Buscar(n.Objetivo) as Monito; if (o != null && !n.Tiene("aturdido") && V3.Dist(o.Pos, n.Pos) < 3f) o.Poner(efecto, 0.5f); return; } if (n.Mente != this) return;
            if (!Quien.EnPie || pegado > dura) { S.Decir(n, "Pucha, me llaman. Después te cuento"); Cerrar(); return; } if (n.Tiene("aturdido")) { S.MoverNpc(n, new V2(0, 0), 0f); return; } if (!Seguir(n, Quien, 6.2f, 1.5f) && V3.Dist(n.Pos, Quien.Pos) > 4f) return;
            pegado += dt; if (!Quien.Tiene("lento") || Quien.Fuerza("lento", 1f) >= lento) Quien.Poner("lento", 0.2f, lento); if (efecto != null) Quien.Poner(efecto, 0.5f); if (CadaCuanto(2f)) S.DecirUna(n, S.Azar.Prob(0.5f) && n.Ficha.Frases.Count > 0 ? (IList<string>)n.Ficha.Frases : efecto != null ? FMonje : FPeg);
            if (pegado > 2f && S.Tick % 10 == 0) foreach (Monito m in S.Monitos) if (m != Quien && m.EnPie && !m.Fantasma && V3.Dist(m.Pos, n.Pos) < 2f) { if (m.Ficha.Id == "tala") { S.Decir(m, "¿Y tú cachai Cálculo 3?"); Rato(Quien, "Se quedó conversando con Tala. Quedaste libre", 1); Participa(Quien); Cerrar(); return; } Rato(Quien, "Se le pegó a " + m.Ficha.Nombre, 1); Quien = m; pegado = 0f; break; }
        }
    }

    sealed class SucFunado : Suceso
    {
        Npc n; readonly Dictionary<int, float> juntos = new Dictionary<int, float>(); public SucFunado() { Dura = 70f; }
        protected override void Armar() { n = CrearSuelto("funado_cobs", Pos); }
        protected override void Suceder(float dt)
        {
            if (!Vivo(n)) { Cerrar(); return; } Adoptar(n); if (n.Mente == this) { if (!Quien.EnPie) { Cerrar(); return; } foreach (Monito m in S.Monitos) if (m.Linterna && V3.Dist(m.Pos, n.Pos) < 8f && Math.Abs(Mate.DifAngulo(m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo, Mate.Rumbo(n.Pos.XZ - m.Pos.XZ))) < 0.45f) { S.Decir(n, "¡No me grabí, wn!"); Cerrar(); return; } Seguir(n, Quien, 3f, 2f); if (CadaCuanto(5f)) S.DecirUna(n, n.Ficha.Frases); }
            foreach (Monito m in S.Monitos) { if (!m.EnPie || m.Fantasma) continue; float t; juntos.TryGetValue(m.Id, out t); t = V3.Dist(m.Pos, n.Pos) < 6f ? t + dt : Math.Max(0f, t - dt * 0.5f); if (t > 10f) { t = 0f; if (!m.Tiene("funado")) Rato(m, "Funado por asociación: 30 s sin que nadie te venda", 2); m.Poner("funado", 30f); } juntos[m.Id] = t; }
        }
    }

    sealed class SucConfundido : Suceso
    {
        Npc n; bool listo; public SucConfundido() { Dura = 22f; }
        protected override void Armar()
        {
            n = Crear("colado", Pos, Rumbo); if (n == null) return; n.EstadoIA = Propio;
            Tecla("marcelo", n.Pos, 2f, 0f, m => listo ? null : "\"Sí, soy Marcelo\"", m => { listo = true; Participa(m); S.Visual("corazones", m.Pos); if (S.Azar.Prob(0.6f)) { S.Decir(n, "¡Toma, lo que te debía!"); Premiar(m, 3); } else { S.Decir(n, "¡Entonces me debes dos lucas!"); Cobrar(m, 2); Rato(m, "Marcelo debía plata", 2); } n.EstadoIA = Quieto; n.Meta = n.Mov.Pos.XZ; Dura = Edad + 3f; }, n);
        }
        protected override void Suceder(float dt) { if (!Vivo(n) || !Quien.EnPie) { Cerrar(); return; } if (listo) return; Seguir(n, Quien, 4.5f, 1.3f); if (CadaCuanto(3f)) S.Decir(n, "¡Marcelo! ¡MARCELO!"); }
    }

    sealed class SucQuiltro : Suceso
    {
        Npc n; string item; float tRobo = -1f; bool amigo; V2 huye; float tLadra; public SucQuiltro() { Dura = 25f; }
        static int Mano(Monito m) { for (int i = Reglas.Bolsillos; i < m.Items.Length; i++) if (EsComida(Cosas.Tipo(m.Items[i]))) return i; return -1; }
        internal override bool Puede() { return Mano(Quien) >= 0; }
        protected override void Armar() { n = Crear("quiltro", Pos, Rumbo); if (n != null) n.EstadoIA = Propio; }
        protected override void Suceder(float dt)
        {
            if (!Vivo(n) || !Quien.EnPie) { Cerrar(); return; }
            if (amigo) { Seguir(n, Quien, 5f, 2f); if ((tLadra -= dt) <= 0f) foreach (Npc x in S.Npcs) if (x.Hostil && x.Ficha.Clase != "jefa" && !(x.Mente is Encuentro) && V3.Dist(x.Pos, n.Pos) < 8f) { tLadra = 4f; S.Sonido("perro", n.Pos); x.Poner("lento", 2f, 0.5f); S.Empujar(x, ((x.Pos - n.Pos).XZ.Normal * 4f).Con(1f)); break; } return; }
            if (item == null) { int k = Mano(Quien); if (k < 0) { Cerrar(); return; } if (!Seguir(n, Quien, 6.5f, 1.2f)) return; item = Quien.Items[k]; if (!S.Quitar(Quien, item)) { Cerrar(); return; } tRobo = 12f; huye = S.Mundo.Caminable(n.Mov.Pos.XZ + (n.Mov.Pos.XZ - Quien.Pos.XZ).Normal * 25f); S.Sonido("perro", n.Pos); Rato(Quien, "¡Un quiltro te sacó la comida! Alcánzalo", 2); return; }
            tRobo -= dt; Ir(n, huye, 5.4f, 1f); if (12f - tRobo > 0.8f && D(Quien, n.Mov.Pos.XZ) < 1.3f) { Regalar(Quien, item); Participa(Quien); Rato(Quien, "La recuperaste. Un poco mordida", 1); Cerrar(); return; } if (tRobo <= 0f) { amigo = true; Participa(Quien); Dura = Edad + 40f; S.Visual("corazones", n.Pos); Rato(Quien, "Se la comió. Ahora te acompaña", 1); }
        }
    }

    sealed class SucFoto : Suceso
    {
        Monito posa; float t; int veces; public override int Personajes { get { return 3; } }
        protected override void Armar() { Curados(3, Pos, 1.8f, Rumbo + 1.6f, 3.1f); Tecla("foto", Piso(Pos), 2.6f, 0f, m => posa != null || veces >= 3 ? null : "Sacarse la foto (quieto 3 segundos)", m => { posa = m; t = 3f; veces++; Participa(m); }); if (gente.Count > 0) S.Decir(gente[0], "¡Amigo, una foto! ¡Los tres con el tres!"); }
        protected override void Suceder(float dt)
        {
            if (posa == null) return; if (!M.Libre(posa) || t < 2.7f && posa.Mov.Vel.XZ.Largo > 0.4f) { Rato(posa, "Salió movida. Otra vez", 2); posa = null; return; } if ((t -= dt) > 0f) return;
            Premiar(posa, 2); S.Visual("luz", Piso(Pos), 8f); foreach (Npc n in S.Npcs) if (n.Hostil && n.Ficha.Clase != "jefa" && !(n.Mente is Encuentro) && V2.Dist(n.Pos.XZ, Pos) < 8f) S.Aturdir(n, 2f); Rato(posa, "Salieron todos con los ojos cerrados. 2 lucas", 1); posa = null; Cerrar();
        }
    }

    sealed class SucRegadores : Suceso
    {
        readonly HashSet<int> mojados = new HashSet<int>(); public SucRegadores() { Dura = 15f; } internal override float Lejos { get { return 14f; } } public override int Personajes { get { return 0; } }
        protected override void Armar() { Objeto c = Poner(TipoObjeto.Charco, Pos, 0, 0f, 4f); c.Item = "regadores"; S.Sonido("agua", c.Pos); foreach (Monito m in S.Monitos) if (D(m, Pos) < 25f) S.Toast(m, "Se prendieron los regadores", 0); }
        protected override void Suceder(float dt)
        {
            if (CadaCuanto(1f)) S.Visual("salpicon", Piso(Pos), 4f); foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && D(m, Pos) < 4.5f) { if (m.Mov.EnSuelo) m.Poner("resbala", 0.3f); if (mojados.Add(m.Id)) { Curadera(m, -10f); m.Bateria = Math.Max(0f, m.Bateria - 5f); m.Poner("mojado", 20f); S.Despabilar(m, 8f); S.Toast(m, "Quedaste mojado. Y más despierto", 0); } }
        }
    }

    sealed class SucAlarma : Suceso
    {
        Auto auto; float suena = -1f, pulso; bool abierto, usada; public SucAlarma() { Dura = 80f; } public override int Personajes { get { return 0; } }
        protected override void Armar()
        {
            float r; V2 p = S.Mundo.PuntoAuto(Pos, out r); auto = PonerAuto(TipoAuto.Transito, p + Mate.Dir(r).Derecha * 2.4f, r); auto.EstadoAuto = "estacionado"; auto.Extra = 1; V3 puerta = auto.Pos + (Mate.Dir(r).Derecha * 1.2f).Con(0f);
            Tecla("alarma", puerta, 2f, 2f, m => suena > 0f ? "Apagar la alarma" : null, m => { suena = -1f; Participa(m); Rato(m, "Apagada. Como si nada", 1); if (S.Azar.Prob(0.2f)) { abierto = true; S.Toast(m, "Quedó abierto: hay algo en el cenicero", 1); } else Dura = Edad + 4f; }); Tecla("cenicero", puerta, 2f, 0f, m => abierto ? "Sacar las lucas del cenicero" : null, m => { abierto = false; S.DarPlata(m, 2); Dura = Edad + 3f; });
        }
        public override void AlGolpear(Monito quien, Cuerpo a) { if (V3.Dist(quien.Pos, auto.Pos) < 4f) Sonar(quien); }
        void Sonar(Monito m) { if (usada) return; usada = true; suena = 8f; pulso = 0f; S.Toast(m, "Le pegaste a un auto. ¡La alarma!", 2); }
        protected override void Suceder(float dt)
        {
            if (suena > 0f) { suena -= dt; if ((pulso -= dt) <= 0f) { pulso = 1.5f; S.Sonido("bocina", auto.Pos, 0.9f, 60f); S.Visual("luz", auto.Pos, 3f); Ruido(auto, "35"); } if (suena <= 0f && !abierto) Dura = Edad + 3f; return; }
            if (usada) return; V2 d = Mate.Dir(auto.Rumbo); foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && m.Mov.Vel.XZ.Largo > 4.5f) { V2 v = m.Pos.XZ - auto.Pos.XZ; if (Math.Abs(V2.Punto(v, d)) < 2.6f && Math.Abs(V2.Punto(v, d.Derecha)) < 1.5f) { Sonar(m); break; } }
        }
    }

    sealed class SucScooter : Suceso
    {
        Objeto o; Monito va; float metros; V2 antes; Interactuable baja; public SucScooter() { Dura = 60f; } public override int Personajes { get { return 0; } } public override bool Ocupado { get { return va != null; } }
        protected override void Armar() { o = Poner(Utileria.Scooter, Pos, Rumbo); o.Marcar(Marca.Brillo, true); Tecla("scooter", o.Pos, 2f, 0f, m => va == null && metros < 200f ? "Subirse al scooter" : null, m => { va = m; antes = m.Pos.XZ; Participa(m); Dura = Edad + 60f; S.Toast(m, "200 metros gratis. E para bajarte", 0); }, o); baja = TeclaPara("bajar_scooter", o.Pos, 3f, m => m == va && metros > 3f ? "Bajarse del scooter" : null, m => Bajar()); baja.Sigue = o.Id; }
        void Bajar() { if (va != null) { va.Sacar("sin_frenos"); o.Pos = Piso(va.Pos.XZ); va = null; } }
        protected override void Suceder(float dt)
        {
            if (va == null) { if (metros >= 200f) Cerrar(); return; } Monito m = va; if (!m.EnPie || m.Mini != "" || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) { Bajar(); return; } metros += V2.Dist(antes, m.Pos.XZ); antes = m.Pos.XZ; Pos = antes; o.Pos = m.Pos; o.Rumbo = m.Rumbo;
            Rodar(m, m.Ficha.Id == "lillo" ? 6.3f : 9f); if (metros >= 200f) { S.Toast(m, "Se le acabó la batería al scooter", 0); Bajar(); return; } if (m.Curadera > 70f && S.Azar.Prob(0.10f * dt)) { Bajar(); Castigar(m, 10f, "se fue a los arbustos en scooter"); S.Flop(m, (Mate.Dir(m.Rumbo) * 5f).Con(3f), 1.6f); S.Toast(m, "A los arbustos", 2); }
        }
        protected override void AlCerrar() { Bajar(); } protected override void AlGuardar() { Bajar(); }
    }

    /// <summary>La cumpleañera sola y el del balcón: mantener E cantando o aplaudiendo.</summary>
    sealed class SucCanto : Suceso
    {
        readonly bool cumple; Npc n; bool listo; public SucCanto(bool c) { cumple = c; Dura = 50f; }
        protected override void Armar()
        {
            n = Crear("colado", Pos, Rumbo); if (cumple) Poner(Utileria.Torta, Al(0.9f, 0f), Rumbo).Marcar(Marca.Brillo, true); else Poner(Utileria.Parlante, Al(0f, 1.2f), Rumbo); V3 p = Piso(Pos);
            if (cumple) Tecla("cantar", p, 3f, 4f, m => listo ? null : "Cantarle cumpleaños", m =>
            {
                listo = true; Participa(m); int k = 0; foreach (Monito o in S.Monitos) if (o != m && o.EnPie && !o.Fantasma && D(o, Pos) < 6f) k++; foreach (Monito o in S.Monitos) if (o.EnPie && !o.Fantasma && D(o, Pos) < 6f) S.Curar(o, k == 0 ? 5f : 10f * k); if (k > 0) Regalar(m, "torta", 2); S.Visual("confeti", p); S.Decir(n, k > 0 ? "¡Son los mejores amigos que conocí hoy!" : "Gracias... igual"); Rato(m, k == 0 ? "Uno solo da un poco de pena" : "Hasta torta hubo", 1); Dura = Edad + 4f;
            });
            else Tecla("aplaudir", p, 6f, 5f, m => listo ? null : "Aplaudirle al del balcón", m => { listo = true; Participa(m); if (S.Azar.Prob(0.5f)) { Premiar(m, 2); Rato(m, "Te tiró 2 lucas de propina", 1); } else { Castigar(m, 3f, "un zapato volador"); S.Sonido("golpe", m.Pos); Rato(m, "Te tiró un zapato", 2); } Dura = Edad + 4f; });
        }
        protected override void Suceder(float dt) { if (!listo && CadaCuanto(6f)) { if (n != null) S.Decir(n, cumple ? "Cumpleaños feliz... me deseo a mí..." : "¡Y ESTA VA PARA EL CONSERJE!"); if (!cumple) S.Visual("notas", Piso(Pos)); } }
    }

    sealed class SucLata : Suceso
    {
        Objeto lata; V2 vel, arco; int goles; Monito ultimo; public SucLata() { Dura = 75f; } public override int Personajes { get { return 0; } } public int Goles { get { return goles; } } public Objeto Lata { get { return lata; } } public V2 Arco { get { return arco; } }
        protected override void Armar() { V2 d = Mate.Dir(Rumbo); arco = S.Mundo.Caminable(Pos - d * 8f); Poner(Utileria.Cono, arco + d.Derecha * 1.4f); Poner(Utileria.Cono, arco - d.Derecha * 1.4f); lata = Poner(Utileria.Lata, Pos, 0f, 0.2f); lata.Marcar(Marca.Brillo, true); foreach (Monito m in S.Monitos) if (D(m, Pos) < 30f) S.Toast(m, "Pichanga con una lata: hazla pasar entre los conos", 0); }
        protected override void Suceder(float dt)
        {
            foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && m.Mov.Vel.XZ.Largo > 0.8f && V2.Dist(m.Pos.XZ, lata.Pos.XZ) < 0.75f) { V2 d = (lata.Pos.XZ - m.Pos.XZ).Normal; vel = (d * 0.6f + m.Mov.Vel.XZ.Normal * 0.6f) * (m.Mov.Vel.XZ.Largo * 1.5f + 1f); ultimo = m; S.Sonido("pelota", lata.Pos, 0.5f, 20f); Participa(m); }
            float l = vel.Largo; if (l < 0.05f) return; V2 antes = lata.Pos.XZ; Choque c; V3 p = S.Mundo.Mover(lata.Pos, (vel * dt).Con(0f), 0.15f, 0.2f, out c); if (c.Muro) vel = vel - c.Normal * (1.6f * V2.Punto(vel, c.Normal)); lata.Pos = p.XZ.Con(S.Mundo.Suelo(p.X, p.Z, p.Y)); lata.Rumbo += l * dt * 4f; vel = vel * Math.Max(0f, 1f - 1.1f * dt);
            V2 f = Mate.Dir(Rumbo); float a = V2.Punto(antes - arco, f), b = V2.Punto(lata.Pos.XZ - arco, f); if (a <= 0f == b <= 0f || Math.Abs(V2.Punto(lata.Pos.XZ - arco, f.Derecha)) > 1.4f || ultimo == null) return;
            goles++; vel = new V2(0, 0); lata.Pos = Piso(Pos); S.Visual("confeti", Piso(arco)); S.Sonido("silbato", lata.Pos, 0.6f); if (ultimo.Jugador >= 0) { Premiar(ultimo, goles >= 3 ? 7 : 2); Rato(ultimo, goles >= 3 ? "¡Tercer gol! Se acabó la pichanga" : "¡Gol de lata!", 1); } if (goles >= 3) Cerrar(); else Dura = Edad + 40f;
        }
    }

    sealed class SucCarrera : Suceso
    {
        Monito rival; Objeto poste; Monito corre; float t, suTiempo; public SucCarrera() { Dura = 30f; } public override int Personajes { get { return 0; } } public override bool Ocupado { get { return corre != null; } }
        internal override bool Puede() { rival = M.Amigo(Quien.Pos.XZ, 14f, x => Papeles.De(x.Ficha.Id) != Papel.Pasa); return rival != null; }
        protected override void Armar()
        {
            V2 dir, p = M.Hacia(Quien.Pos.XZ, Quien, 80f, out dir); poste = Poner(Utileria.Meta, p, Mate.Rumbo(dir)); poste.Marcar(Marca.Brillo, true); S.Decir(rival, "Te apuesto que llego antes al poste"); S.Toast(Quien, rival.Ficha.Nombre + " te reta a una carrera: E para aceptar", 0); string txt = "Correrle a " + rival.Ficha.Nombre;
            Tecla("carrera", rival.Pos, 4f, 0f, m => corre == null && rival.EnPie ? txt : null, m => { corre = m; Participa(m); t = 0f; suTiempo = V2.Dist(rival.Pos.XZ, poste.Pos.XZ) / (Reglas.Correr * FichaJugable.Mult(rival.Ficha.Velocidad, 0.045f) * S.Azar.Entre(0.80f, 0.98f)); Dura = Edad + 40f; M.Llamar(rival, suTiempo, 1f, poste); rival.Poner("rapido", suTiempo, 1.1f); S.Sonido("silbato", m.Pos); S.Toast(m, "¡Hasta el poste que brilla!", 1); }, rival);
        }
        protected override void Suceder(float dt)
        {
            if (corre == null) { if (!rival.EnPie) Cerrar(); return; } t += dt; if (!corre.EnPie) { Cerrar(); return; } if (D(corre, poste.Pos.XZ) < 3f) { Premiar(corre, 3); Rato(corre, "Le ganaste a " + rival.Ficha.Nombre, 1); S.Visual("confeti", poste.Pos); Cerrar(); } else if (t > suTiempo) { Cobrar(corre, 1); Rato(corre, rival.Ficha.Nombre + " llegó antes: −1 luca", 2); S.DecirUna(rival, rival.Ficha.FrasesPoder); Cerrar(); }
        }
    }

    sealed class SucPrestame : Suceso
    {
        static readonly string[] Cosa = { "un horno eléctrico", "una túnica", "una escalera", "un gorro de pirata" }; Objeto cosa, letrero; Monito lleva; float t; string que, txt; Interactuable suelta; public SucPrestame() { Dura = 75f; } internal override float Lejos { get { return 18f; } } public override int Personajes { get { return 0; } } public override bool Ocupado { get { return lleva != null; } }
        protected override void Armar()
        {
            que = S.Azar.Uno(Cosa); txt = "Llevarse " + que; letrero = Poner(Utileria.Letrero, Pos, Rumbo); letrero.Marcar(Marca.Brillo, true); V2 p = S.Mundo.PuntoCalle(S.Azar, Pos, 40f, 70f); cosa = Poner(Utileria.Prestado, p); cosa.Marcar(Marca.Brillo, true); foreach (Monito m in S.Monitos) if (m.Jugador >= 0) M.Telefono(m, "WhatsApp", "El grupo", "¿Alguien tiene " + que + " que me preste hasta las 10? Hay 5 lucas. Vi uno botado " + Rumbos.Hacia(m.Pos.XZ, p));
            Tecla("prestado", cosa.Pos, 2f, 0f, m => lleva == null ? txt : null, m => { lleva = m; Participa(m); if (t <= 0f) t = 45f; S.Toast(m, "Llévalo al letrero: " + Rumbos.Hacia(m.Pos.XZ, Pos) + ". 45 segundos", 0); }, cosa); suelta = TeclaPara("soltar", cosa.Pos, 3f, m => m == lleva ? "Dejarlo en el suelo" : null, m => Soltar()); suelta.Sigue = cosa.Id;
        }
        void Soltar() { if (lleva != null) { lleva.Sacar("manos"); cosa.Pos = Piso(lleva.Pos.XZ); } lleva = null; }
        protected override void Suceder(float dt)
        {
            if (t > 0f && (t -= dt) <= 0f) { if (lleva != null) S.Toast(lleva, "Ya consiguió otro. Llegaste tarde", 2); Cerrar(); return; } if (lleva == null) return; Monito m = lleva; if (!m.EnPie || m.Mini != "" || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) { Soltar(); return; } Dura = Edad + 30f;
            cosa.Pos = m.Pos + (Mate.Dir(m.Rumbo) * 0.5f).Con(0.9f); m.Poner("manos", 0.2f); m.Poner("lento", 0.2f, 0.7f); m.EsperaGolpe = Math.Max(m.EsperaGolpe, 0.2f); if (D(m, Pos) < 3f) { Soltar(); Premiar(m, 5); Rato(m, "\"Te pasaste. Te lo devuelvo mañana\" (no)", 1); Cerrar(); }
        }
        protected override void AlCerrar() { Soltar(); } protected override void AlGuardar() { Soltar(); }
    }

    /// <summary>WhatsApp a todos: ¿corremos hasta la esquina? E = Voy; quedarse callado = Soy pepo.</summary>
    sealed class SucPepo : Suceso
    {
        readonly HashSet<int> van = new HashSet<int>(), son = new HashSet<int>(); readonly Dictionary<int, Interactuable> tecla = new Dictionary<int, Interactuable>(); public SucPepo() { Dura = 30f; } public override int Personajes { get { return 0; } }
        protected override void Armar() { foreach (Monito x in S.Monitos) { Monito m = x; if (m.Jugador < 0 || !m.EnPie) continue; son.Add(m.Id); M.Telefono(m, "WhatsApp", "El grupo", "¿Corremos hasta la esquina?"); S.Toast(m, "E: Voy. Nada: Soy pepo (8 segundos)", 0); Interactuable i = TeclaPara("voy", m.Pos, 1.5f, y => y == m && !van.Contains(m.Id) ? "Voy" : null, y => { van.Add(m.Id); S.Decir(m, "Voy"); }); i.Sigue = m.Id; } }
        protected override void Suceder(float dt)
        {
            if (Edad < 8f) return; bool todos = son.Count > 0 && van.Count >= son.Count, pepo = van.Count * 2 <= son.Count; foreach (Monito m in S.Monitos)
            {
                if (!m.EnPie || m.Fantasma) continue; if (todos) { m.Poner("rapido", 20f, 1.15f); S.Toast(m, "¡Van todos! 20 segundos más rápido", 1); } else { if (pepo) m.Mov.Pila = Math.Min(Reglas.PilaMax, m.Mov.Pila + 40f); if (van.Contains(m.Id)) { m.Poner("rapido", 10f, 1.25f); S.Toast(m, "Corres tú solo", 0); } else { S.Toast(m, pepo ? "Ganó soy pepo: a descansar" : "Soy pepo", 0); if (m.Jugador >= 0) S.Decir(m, "Soy pepo"); } }
            }
            Cerrar();
        }
    }
}
