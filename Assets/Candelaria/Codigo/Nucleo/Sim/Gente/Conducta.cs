using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Nombres de los estados que comparten las conductas (van en Npc.EstadoIA).</summary>
    public static class Ia
    {
        public const string Patrulla = "patrulla", Sospecha = "sospecha", Persigue = "persigue", Avisa = "avisa", Ataca = "ataca", Cansada = "cansada", Vuelve = "vuelve",
            Conversa = "conversa", Huye = "huye", Vencida = "vencida", Espera = "espera", SeVa = "se_va",
            Come = "come", Asustada = "asustada", Encantada = "encantada", Confusa = "confusa", Baila = "baila";
    }

    /// <summary>
    /// El cerebro de un npc. Cada tick el modulo llama a Vivir, que resuelve lo que le pasa a cualquiera (botada, encantada, asustada, con hambre)
    /// y si no pasa nada llama a Pensar. Pensar no mueve: deja en Dir y Vel lo que quiere y el modulo la mueve con separacion y choques.
    /// </summary>
    public abstract class Conducta
    {
        protected const float dt = Reglas.Dt;
        public Npc N; protected ModuloGente G; protected Sala S;
        public V2 Dir; public float Vel;
        /// <summary>Ultimo punto donde vio u oyo a alguien.</summary>
        protected V2 Visto; protected float SinVer = 99f; protected bool LoVeo;
        internal V2 MiedoA; internal float SinChoque;             // SinChoque: espera entre tropezones con otras
        V2 metaRuta, posAtasco; float esperaRuta, tAtasco, sinDirecto, sinResbalar; int atascos, comi, comiendo; bool botada;

        /// <summary>Gente comun: le tiene miedo a petardos y bocinas, respeta velas y controles.</summary>
        public virtual bool Comun { get { return true; } }
        /// <summary>La torta y compania le hacen efecto.</summary>
        protected virtual bool Encantable { get { return true; } }
        /// <summary>No se mueve ni la mueven.</summary>
        public virtual bool Mueble { get { return false; } }
        public virtual float Peso { get { return 1f; } }
        /// <summary>Radio donde no entra gente comun (0 = no tiene).</summary>
        public virtual float ZonaSegura { get { return 0f; } }
        protected virtual bool LeGusta(Objeto o) { return N.Hostil && (o.Tipo == TipoObjeto.Queso && !N.Tiene("harto") || o.Tipo == TipoObjeto.Torta); }
        protected virtual ModoRuta Modo { get { return N.EstadoIA == Ia.Patrulla ? ModoRuta.Calle : ModoRuta.Libre; } }

        internal void Nacer(Npc n, ModuloGente g, Sala s) { N = n; G = g; S = s; n.Mente = this; posAtasco = n.Mov.Pos.XZ; N.TFrase = S.Azar.Entre(2f, 9f); Iniciar(); }
        protected virtual void Iniciar() { Pasar(Ia.Patrulla); }
        protected abstract void Pensar();
        protected virtual void Retomar() { Pasar(Ia.Patrulla); }
        /// <summary>Le pegaron un empujon.</summary>
        public virtual void AlGolpe(Monito m) { N.Sacar("encantada"); if (N.Hostil) { S.Danar(N, m, 12f, "empujon"); if (!N.Borrar && N.Vida > 0f) S.Aturdir(N, 0.45f); } }
        /// <summary>Recien quedo aturdida o en el suelo.</summary>
        protected virtual void AlAturdir() { if (N.EstadoIA == Ia.Avisa || N.EstadoIA == Ia.Ataca) Pasar(Ia.Persigue); }
        public virtual void AlOir(V2 p, float fuerza, Entidad quien) { }
        /// <summary>Un monito uso su poder.</summary>
        public virtual void AlPoder(Monito m) { }
        /// <summary>Lo vio robarse un cono o pasar con uno (aviso cono_robado de ModuloConos). Los pacos y los seguritos lo persiguen; el resto no se mete.</summary>
        public virtual void AlCono(Monito m) { }
        /// <summary>Alguien compro algo a menos de 5 m.</summary>
        public virtual void AlComprar(Monito m, string item) { }
        /// <summary>Cuanto dano le entra de verdad.</summary>
        public virtual float AlDano(Entidad quien, float dano) { return N.EstadoIA == Ia.Vencida || N.EstadoIA == Ia.SeVa ? 0f : N.Hostil ? dano : 0f; }
        /// <summary>Se quedo sin vida.</summary>
        public virtual void AlVencer(Entidad quien) { S.Visual("estrellas", N.Pos, 1.5f, N.Id); if (quien is Monito) BotarLucas(1); Irse(); }
        /// <summary>Se le caen lucas al suelo: las agarra el que pase.</summary>
        protected void BotarLucas(int n) { V2 p = S.Mundo.Caminable(Yo + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 0.8f); S.CrearObjeto(TipoObjeto.Item, p.Con(S.Mundo.Suelo(p.X, p.Z, N.Mov.Pos.Y + 0.5f) + 0.05f), 240f, 0, Cosas.Lucas).Cantidad = n; S.Visual("billetes", N.Pos, n, N.Id); S.Sonido("plata", N.Pos, 0.8f, 20f); }
        /// <summary>Termino de comerse lo que la distraia.</summary>
        protected virtual void AlComer(Objeto o) { }
        /// <summary>El npc ya no esta en la sala: devolver lo que tenga y sacar lo que trajo.</summary>
        public virtual void AlSalir() { for (int i = 0; i < propios.Count; i++) propios[i].Borrar = true; propios.Clear(); }

        // ---------- cada tick ----------
        internal void Vivir()
        {
            N.TEstado += dt; if (N.TFrase > 0f) N.TFrase -= dt; if (SinChoque > 0f) SinChoque -= dt; Dir = new V2(0, 0); Vel = 0f;
            bool ahora = N.Mov.Estado == Estado.Flop || N.Tiene("aturdido");
            if (ahora && !botada) AlAturdir(); botada = ahora; if (ahora) return;
            if (!Mueble && Reaccionar()) return;
            if (N.EstadoIA == Ia.SeVa) Yendose(Math.Max(4.5f, N.Ficha.Velocidad)); else Pensar();
        }

        bool Reaccionar()
        {
            string e = N.EstadoIA; if (sinResbalar > 0f) sinResbalar -= dt;
            if (e == Ia.Vencida || e == Ia.SeVa) return false;
            if (Encantable && N.Tiene("encantada"))
            {
                if (e != Ia.Encantada) { Pasar(Ia.Encantada); S.Visual("corazones", N.Pos, 2f, N.Id); }
                Entidad d = S.Buscar(Quien("encantada")); if (d != null) { Mirar(d.Pos.XZ); IrA(d.Pos.XZ, Math.Min(4.6f, N.Ficha.Velocidad + 1f), 1.9f); } return true;
            }
            if (Comun && N.Tiene("susto")) { if (e != Ia.Asustada) { Pasar(Ia.Asustada); S.Visual("grito", N.Pos, 1f, N.Id); } Huir(MiedoA, Math.Max(5f, N.Ficha.Velocidad)); return true; }
            if (N.Tiene("confuso")) { if (e != Ia.Confusa) Pasar(Ia.Confusa); Dir = Mate.Dir(N.TEstado * 2.3f + N.Id); Vel = 1.6f; return true; }
            if (N.Tiene("bailando")) { if (e != Ia.Baila) { Pasar(Ia.Baila); N.Mov.Estado = Estado.Bailando; } if (Toca(45)) S.Visual("notas", N.Pos, 1f, N.Id); return true; }
            if (e == Ia.Baila && N.Mov.Estado == Estado.Bailando) N.Mov.Estado = Estado.DePie;
            if (Toca(3) && sinResbalar <= 0f && N.Mov.EnSuelo && N.Mov.Vel.XZ.Largo2 > 2f && Resbaladero()) return true;
            if (Comer()) return true;
            e = N.EstadoIA; if (e == Ia.Encantada || e == Ia.Asustada || e == Ia.Confusa || e == Ia.Come || e == Ia.Baila) { N.Ruta.Clear(); Retomar(); }
            return false;
        }
        bool Resbaladero()
        {
            List<Objeto> l = S.Objetos;
            for (int i = 0; i < l.Count; i++)
            {
                Objeto o = l[i]; if (o.Borrar || o.Tipo == TipoObjeto.Aceite && N.Tiene("aceitada") || o.Tipo != TipoObjeto.Aceite && o.Tipo != TipoObjeto.Charco && o.Tipo != TipoObjeto.Helado && o.Tipo != TipoObjeto.Vomito) continue;
                if (V2.Dist2(o.Pos.XZ, N.Mov.Pos.XZ) > (o.Radio + 0.35f) * (o.Radio + 0.35f) || Math.Abs(o.Pos.Y - N.Mov.Pos.Y) > 1f) continue;
                sinResbalar = 4f; V2 v = N.Mov.Vel.XZ; S.Flop(N, (v.Normal * 3.5f).Con(3f), Peso > 2f ? 1f : 1.7f); S.Sonido("tropiezo", N.Pos); S.Visual("estrellas", N.Pos, 1f, N.Id); if (N.Hostil) Frase(N.Ficha.FrasesDerrota, 4f); return true;
            }
            return false;
        }
        bool Comer()
        {
            if (comiendo != 0 && N.EstadoIA != Ia.Come) { comi = comiendo; comiendo = 0; }       // la sacaron del plato: ya no vuelve a ese
            Objeto o = comiendo != 0 ? S.Buscar(comiendo) as Objeto : null;
            if (o == null || o.Borrar) { comiendo = 0; if (!Toca(8)) return false; o = null; float md = Comun ? 12f : 9f; List<Objeto> l = S.Objetos; for (int i = 0; i < l.Count; i++) if (l[i].Id != comi && !l[i].Borrar && LeGusta(l[i])) { float d = Dist(l[i]); if (d < md) { md = d; o = l[i]; } } if (o == null) return false; comiendo = o.Id; Pasar(Ia.Come); }
            if (N.TEstado > (Comun ? 11f : 6f)) { comi = o.Id; comiendo = 0; AlComer(o); return false; }
            if (IrA(o.Pos.XZ, Math.Max(2.5f, N.Ficha.Velocidad), 1f + N.Radio)) { Mirar(o.Pos.XZ); if (Toca(36)) S.Sonido("comer", N.Pos, 0.7f, 18f); }
            return true;
        }

        // ---------- estado ----------
        protected void Pasar(string e)
        {
            N.EstadoIA = e; N.TEstado = 0f; N.Extra = (byte)(e == Ia.Avisa ? 1 : e == Ia.Ataca ? 2 : e == Ia.Cansada || e == Ia.Vencida ? 3 : 0);
            N.Marcar(Marca.Persiguiendo, e == Ia.Persigue || e == Ia.Avisa || e == Ia.Ataca); if (e == Ia.Patrulla || e == Ia.Vuelve || e == Ia.SeVa || e == Ia.Vencida) N.Objetivo = 0;
        }
        protected bool En(string e) { return N.EstadoIA == e; }
        /// <summary>Una vez cada tantos ticks, repartido entre todos los npcs.</summary>
        protected bool Toca(int ticks) { return (S.Tick + N.Id) % ticks == 0; }
        protected int Quien(string efecto) { List<Efecto> l = N.Efectos; for (int i = 0; i < l.Count; i++) if (l[i].Clave == efecto) return l[i].De; return 0; }
        protected float Dist(Entidad e) { return V2.Dist(N.Mov.Pos.XZ, e.Pos.XZ); }
        protected V2 Yo { get { return N.Mov.Pos.XZ; } }
        protected Cuerpo Obj { get { return N.Objetivo != 0 ? S.Buscar(N.Objetivo) as Cuerpo : null; } }
        protected Monito ObjM { get { return N.Objetivo != 0 ? S.Buscar(N.Objetivo) as Monito : null; } }
        protected void Frase(IList<string> l, float cada) { if (N.TFrase > 0f) return; N.TFrase = cada * S.Azar.Entre(0.8f, 1.3f); S.DecirUna(N, l); }
        protected void Di(string t) { S.Decir(N, t); N.TFrase = 4f; }
        /// <summary>Charla suelta cuando hay alguien cerca. Recién salidos de la disco (Reglas.SalidaCalma) habla a un tercio y deja pasar unos segundos antes de la primera.</summary>
        protected void Charla(float cada = 14f) { bool salida = S.TFase < Reglas.SalidaCalma; if (N.TFrase <= 0f && Toca(15) && !(salida && S.TFase < 4f)) { if (G.MasCerca(Yo, 14f) != null) Frase(N.Ficha.Frases, salida ? cada * 3f : cada); else N.TFrase = 3f; } }
        /// <summary>Se despide y desaparece cuando nadie la mira (o a los 12 s).</summary>
        protected void Irse() { N.Objetivo = 0; N.Hostil = false; N.Ruta.Clear(); Pasar(Ia.SeVa); }
        void Yendose(float vel)
        {
            Monito m = G.MasCerca(Yo, 60f); Huir(m != null ? m.Pos.XZ : Yo + new V2(0, 1), vel);
            if (N.TEstado > 12f || Toca(10) && N.TEstado > 1.5f && !G.LaMiran(N.Mov.Pos, 45f)) N.Borrar = true;
        }

        // ---------- moverse ----------
        protected void Mirar(V2 p, float vel = 9f) { V2 d = p - Yo; if (d.Largo2 > 0.01f) N.Mov.Rumbo = Mate.GirarHacia(N.Mov.Rumbo, Mate.Rumbo(d), vel * dt); }
        /// <summary>Camina hacia un punto con la ruta del mundo. True cuando llego.</summary>
        protected bool IrA(V2 meta, float vel, float llega = 0.9f)
        {
            V2 yo = Yo; float d = V2.Dist(yo, meta); if (d <= llega) { Vel = 0f; Dir = new V2(0, 0); return true; }
            V2 paso = meta; esperaRuta -= dt; if (sinDirecto > 0f) sinDirecto -= dt;
            bool directo = sinDirecto <= 0f && (d < 2.5f || LoVeo && d < 14f);
            if (!directo)
            {
                bool vieja = N.IRuta >= N.Ruta.Count || V2.Dist2(metaRuta, meta) > Math.Max(2.5f, d * d * 0.05f);
                if (vieja && esperaRuta <= 0f && G.PedirRuta()) { metaRuta = meta; N.IRuta = 0; if (!S.Mundo.Ruta(yo, meta, N.Ruta, Modo)) N.Ruta.Clear(); esperaRuta = N.Ruta.Count == 0 ? 2f : 0.6f; }
                while (N.IRuta < N.Ruta.Count && V2.Dist2(yo, N.Ruta[N.IRuta]) < 0.8f) N.IRuta++;
                if (N.IRuta < N.Ruta.Count) paso = N.Ruta[N.IRuta];
            }
            Dir = (paso - yo).Normal; Vel = vel; tAtasco += dt;
            if (tAtasco >= 0.8f)
            {
                bool quieta = V2.Dist(posAtasco, yo) < vel * 0.2f; posAtasco = yo; tAtasco = 0f;
                if (!quieta) atascos = 0;
                else if (vel > 0.5f) { atascos++; sinDirecto = 3f; esperaRuta = 0f; N.Ruta.Clear(); N.IRuta = 0; if (atascos >= 4) { atascos = 0; if (!G.LaMiran(N.Mov.Pos, 40f)) S.Mandar(N, S.Mundo.PuntoCalle(S.Azar, yo, 2f, 9f)); return true; } }
            }
            return false;
        }
        protected void Huir(V2 de, float vel)
        {
            if (V2.Dist2(N.Meta, Yo) < 4f || V2.Dist2(N.Meta, de) < 100f || N.TEstado <= dt) { V2 lejos = Yo + (Yo - de).Normal * 26f; N.Meta = S.Mundo.PuntoCalle(S.Azar, lejos, 0f, 12f); }
            LoVeo = false; IrA(N.Meta, vel, 1.5f);
        }
        protected void Pasear(float vel, float radio)
        {
            if (N.Espera > 0f) { N.Espera -= dt; return; }
            LoVeo = false; if (IrA(N.Meta, vel, 1.2f)) { N.Espera = S.Azar.Entre(1f, 4f); N.Meta = S.Mundo.PuntoCalle(S.Azar, N.Casa, 2f, radio); }
        }

        // ---------- ver ----------
        /// <summary>Lo noquearon y quedo botado en la calle.</summary>
        protected static bool Noqueado(Monito m) { return m.Mov.Estado == Estado.Muerto && !m.Fantasma; }
        public static bool Blanco(Monito m) { return m.EnPie && !m.Es(Marca.Fantasma) && m.Mov.Estado != Estado.Adentro && m.Mov.Estado != Estado.EnAuto && m.Mov.Estado != Estado.Cargado; }
        protected bool SigueSirviendo(Cuerpo c) { if (c == null || c.Borrar) return false; Monito m = c as Monito; return m == null || Blanco(m); }
        /// <summary>La ve de verdad: distancia, cono (semiangulo), agachado, linterna, niebla y muros. Con labial se ve igual a 40 m.</summary>
        protected bool Ve(Cuerpo c, float alcance, float semi)
        {
            Monito m = c as Monito; bool marcado = false; alcance *= G.Luz;
            if (m != null)
            {
                if (!Blanco(m) || m.Tiene("invisible")) return false;
                alcance *= m.Visible; if (m.Es(Marca.Agachado)) alcance *= 0.55f; if (m.Linterna) alcance *= 1.25f; if (m.Tiene("volado")) alcance *= 0.65f; if (m.Peste == "sifilis") alcance *= 1.5f;
                marcado = m.Tiene("marcada"); if (marcado) alcance = Math.Max(alcance, 40f);
            }
            V2 d = c.Pos.XZ - Yo; float l2 = d.Largo2; if (l2 > alcance * alcance) return false; if (marcado) return true;
            if (l2 > 6f && Math.Abs(Mate.DifAngulo(N.Mov.Rumbo, Mate.Rumbo(d))) > semi) return false;
            return S.Mundo.Ve(N.Mov.Pos + new V3(0, 1.5f, 0), c.Pos + new V3(0, 1.2f, 0));
        }
        /// <summary>El mejor blanco a la vista: cerca, sin tanta gente encima; los aliados invocados llaman mas la atencion.</summary>
        protected Cuerpo Buscar(float alcance, float semi)
        {
            Cuerpo r = null; float mejor = 1e9f;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!Ve(m, alcance, semi)) continue; float p = Dist(m) + 4f * G.Encima(m.Id, N.Id) - (m.Id == N.Objetivo ? 3f : 0f); if (p < mejor) { mejor = p; r = m; } }
            for (int i = 0; i < S.Npcs.Count; i++) { Npc a = S.Npcs[i]; if (a.Dueno == 0 || a == N || a.Borrar || a.Hostil) continue; float d = Dist(a); if (d < alcance && d - 8f < mejor) { mejor = d - 8f; r = a; } }
            return r;
        }

        // ---------- pegar ----------
        /// <summary>Golpe con empujon. Si la victima tiene escudo, la que sale volando es ella.</summary>
        protected bool Pegar(Cuerpo v, float dano, V2 dir, float empuje, float alza, float flop, string causa)
        {
            if (v.Tiene("escudo")) { S.Sonido("golpe", v.Pos); S.Visual("chispas", v.Pos, 1f, v.Id); S.Flop(N, (dir * -5f).Con(3f), 1.4f); return false; }
            Monito m = v as Monito; if (m != null && m.SinDano > 0f) return false;
            S.Sonido("golpe", v.Pos); S.Visual("estrellas", v.Pos, 1f, v.Id); S.Danar(v, N, dano * G.Dureza, causa);
            if (flop > 0f) S.Flop(v, (dir * empuje).Con(alza), flop); else S.Empujar(v, (dir * empuje).Con(alza));
            if (m != null && m.EnPie) m.SinDano = Math.Max(m.SinDano, 0.9f);
            return true;
        }
        protected Interactuable Ofrecer(string tipo, float radio, float segundos, Func<Monito, string> texto, Action<Monito> hacer, int prioridad = 1)
        { Interactuable i = S.Interactua(tipo, N.Pos, radio, segundos, Vetado(texto), Vetado(hacer)); i.Sigue = N.Id; i.Prioridad = prioridad; return i; }
        /// <summary>Lo mismo pero en un punto fijo a su lado, para no tapar lo que venda el modulo de los lugares.</summary>
        protected Interactuable OfrecerEn(V3 p, string tipo, float radio, float segundos, Func<Monito, string> texto, Action<Monito> hacer) { Interactuable i = S.Interactua(tipo, p, radio, segundos, Vetado(texto), Vetado(hacer)); propios.Add(i); return i; }
        /// <summary>Al que lo vio wajear (Sala.NoAtiende) no le ofrece nada: la persona lo lee, la maquina ni se acerca.</summary>
        Func<Monito, string> Vetado(Func<Monito, string> texto) { string no = N.Ficha.Nombre + " no te pesca: te vio wajear"; return m => { string t = texto(m); return t == null || !S.NoAtiende(m, N) ? t : m.Jugador >= 0 ? no : null; }; }
        Action<Monito> Vetado(Action<Monito> hacer) { return m => { if (S.NoAtiende(m, N)) { if (N.TFrase <= 0f) Di("No. Después de lo que vi, no."); return; } hacer(m); }; }
        readonly List<Interactuable> propios = new List<Interactuable>();
    }
}
