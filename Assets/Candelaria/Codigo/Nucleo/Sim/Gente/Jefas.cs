using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Lo comun de las dos jefas: cuidan una reja (N.Casa), se enfurecen si la reja falla, los pacos y el guardia les piden papeles una vez.</summary>
    public abstract class ConductaJefa : Conducta
    {
        protected const string Papeles = "papeles"; protected float furia, guardia; bool conPacos, conGuardia; float papeles; readonly List<int> tocados = new List<int>();
        public override bool Comun { get { return false; } }
        protected float Prisa { get { return furia > 0f ? 1.22f : 1f; } }
        protected override ModoRuta Modo { get { return ModoRuta.Libre; } }
        protected override void Iniciar()
        {
            N.VidaMax = N.Vida = N.Ficha.Vida * (0.8f + 0.07f * Math.Min(8, S.Run.Total));      // mas gente, mas aguante
            S.Sonido("jefa", N.Pos, 1f, 120f); S.Visual("humo", N.Pos, 3f, N.Id); S.Decir(N, N.Ficha.Frases.Count > 0 ? N.Ficha.Frases[0] : "¿Quién anda ahí?", 80f);
        }
        /// <summary>Alguien fallo la cerradura: 6 s mas rapida y sabe donde estas.</summary>
        public virtual void Enfurecer(V2 p) { furia = 6f; N.Marcar(Marca.Furiosa, true); S.Visual("enojo", N.Pos, 2f, N.Id); Visto = p; }
        /// <summary>Cosas de cada tick que valen en cualquier estado. True si ahora esta mostrando los papeles.</summary>
        protected bool Tramites()
        {
            if (guardia > 0f) guardia -= dt; if (furia > 0f) { furia -= dt; if (furia <= 0f) N.Marcar(Marca.Furiosa, false); }
            if (Toca(10) && !En(Ia.Vencida) && !En(Papeles))
            {
                if (!conPacos && G.Otra<ConductaPaco>(this, 11f) != null) { conPacos = true; papeles = 8f; Di("¿Papeles? ¿Qué papeles?"); Pasar(Papeles); }
                else if (!conGuardia && G.Otra<ConductaGuardia>(this, 5f) != null) { conGuardia = true; papeles = 5f; Di("¿Carnet? Búscalo tú."); Pasar(Papeles); }
            }
            if (!En(Papeles)) return false; if (N.TEstado > papeles) { Retomar(); return false; } return true;
        }
        public override float AlDano(Entidad quien, float dano) { if (En(Ia.Vencida)) return 0f; if (guardia > 0f) return dano * 0.35f; guardia = 1.1f; return Math.Min(dano, 40f); }
        protected void PartirCarga() { tocados.Clear(); }
        /// <summary>Bota a todo lo que toque, una vez por carga.</summary>
        protected void Arrollar(V2 dir, float ancho, float dano, float empuje, float alza, float flop, string causa)
        {
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (Blanco(m) && !tocados.Contains(m.Id) && Toca2(m, ancho)) { tocados.Add(m.Id); if (!Pegar(m, dano, dir, empuje, alza, flop, causa) && m.Tiene("escudo")) return; } }
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; Conducta c = n.Mente as Conducta; if (n == N || n.Borrar || c != null && c.Mueble || tocados.Contains(n.Id) || !Toca2(n, ancho)) continue; tocados.Add(n.Id); S.Danar(n, N, dano, causa); S.Flop(n, (dir * empuje).Con(alza), flop); }
        }
        bool Toca2(Cuerpo c, float ancho) { float r = ancho + c.Radio; return V2.Dist2(c.Mov.Pos.XZ, Yo) < r * r && Math.Abs(c.Mov.Pos.Y - N.Mov.Pos.Y) < 1.3f; }
        /// <summary>Venia embalada y de golpe quedo casi quieta: choco.</summary>
        protected bool Choco(ref float antes) { float v = N.Mov.Vel.XZ.Largo; bool r = antes - v > 3.2f || N.TEstado > 0.4f && v < 3f; antes = v; return r; }
        protected int Vivos() { int n = 0; for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Vivo && !S.Monitos[i].Llego) n++; return n; }
    }

    /// <summary>
    /// Rapida y nerviosa. Ronda la reja, escucha el ruido mas fuerte, se queda tiesa 0.6 s y parte. De cerca embiste en linea recta sin poder doblar:
    /// si la esquivas se estrella contra lo que haya atras. Despues siempre se le caen las llaves (2.5 s para arrancar).
    /// </summary>
    public sealed class ConductaHartmann : ConductaJefa
    {
        const string Aparece = "aparece", Estrellada = "estrellada", Cierra = "cierra"; const float VelCarga = 11f, Alcance = 7.5f;
        float vel = 7.4f, angulo, sentido = 1f, cambia, oido, rapidezAntes, sinNada, abriendo; int sumas; V2 carga, puesto;
        protected override void Iniciar() { base.Iniciar(); vel = Math.Max(6.8f, N.Ficha.Velocidad); N.Radio = 0.5f; angulo = Mate.Rumbo(Yo - N.Casa); Pasar(Aparece); }
        protected override void Retomar() { sinNada = 0f; Pasar(Ia.Patrulla); }
        public override void Enfurecer(V2 p) { base.Enfurecer(p); abriendo = 12f; if (En(Ia.Patrulla) || En(Cierra) || En(Ia.Cansada) && N.TEstado > 1f) { oido = 99f; Pasar(Ia.Sospecha); } }
        public override void AlOir(V2 p, float fuerza, Entidad quien)
        {
            if (V2.Dist2(p, Yo) < 2f || fuerza < 0.5f) return; sinNada = 0f; if (V2.Dist2(p, N.Casa) < 36f) abriendo = 10f;
            if (En(Ia.Vencida)) { if (N.TEstado > 1f && sumas < 2 && V2.Dist2(p, Yo) < 64f && fuerza > 5f) { sumas++; N.TEstado = Math.Max(0f, N.TEstado - 8f); Di("Me perdí. Una, dos, tres..."); } return; }
            if (!En(Ia.Patrulla) && !En(Cierra) && !En(Ia.Sospecha) && !(En(Ia.Persigue) && !LoVeo)) return;
            if (En(Ia.Sospecha) && fuerza <= oido) return; oido = fuerza; Visto = p; if (!En(Ia.Sospecha) && !En(Ia.Persigue)) Alertar();
        }
        void Alertar() { S.Visual("grito", N.Pos, 1f, N.Id); Frase(N.Ficha.Frases, 5f); Pasar(Ia.Sospecha); }
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); if (En(Ia.Vencida)) return; if (guardia <= 0f) { S.Danar(N, m, 25f, "empujon"); if (N.Vida > 0f && !En(Ia.Ataca)) { S.Aturdir(N, 0.7f); S.Visual("chispas", N.Pos, 1f, N.Id); } } else N.Mov.Vel = N.Mov.Vel * 0.4f; }
        protected override void AlAturdir() { if (En(Ia.Vencida) || En(Estrellada)) return; S.Danar(N, null, 25f, "aturdida"); if (N.Vida > 0f) Soltar(); }
        void Soltar() { S.Sonido("plata", N.Pos, 0.8f); Pasar(Ia.Cansada); }
        /// <summary>Se sienta a contar las cuarenta llaves: la mejor ventana para entrar.</summary>
        public override void AlVencer(Entidad quien) { sumas = 0; N.Sacar("aturdido"); N.Objetivo = 0; if (quien is Monito) BotarLucas(2); S.Toast(-1, "La Hartmann perdió la cuenta de las llaves", 1); S.Visual("estrellas", N.Pos, 2f, N.Id); Pasar(Ia.Vencida); }

        protected override void Pensar()
        {
            if (Tramites()) return; sinNada += dt; if (abriendo > 0f) abriendo -= dt;
            switch (N.EstadoIA)
            {
                case Aparece: if (N.TEstado > 1.2f) Pasar(Ia.Patrulla); break;
                case Ia.Patrulla:
                    cambia -= dt; if (cambia <= 0f) { cambia = S.Azar.Entre(3f, 5f); sentido = -sentido; if (S.Azar.Prob(0.5f)) angulo += S.Azar.Entre(2f, 4f); }      // a veces cruza por la chapa
                    angulo += sentido * dt * 0.3f; LoVeo = false; Charla(8f);
                    if (cambia > 0f && Toca(10) || puesto.Largo2 < 0.01f) puesto = S.Mundo.Caminable(N.Casa + Mate.Dir(angulo) * 9f); IrA(puesto, 3.4f, 1f); if (Mirona()) break;
                    if (abriendo > 0f && sinNada > 3f) Pasar(Cierra); break;
                case Ia.Sospecha: Mirar(Visto, 12f); if (N.TEstado > 0.6f) { oido = 0f; Frase(N.Ficha.FrasesAtaque, 3f); Pasar(Ia.Persigue); } break;
                case Ia.Persigue: Pique(); break;
                case Ia.Avisa:
                    { Cuerpo o = Obj; if (o != null && N.TEstado < 0.3f) { Mirar(o.Pos.XZ, 16f); carga = Mate.Dir(N.Mov.Rumbo); } if (N.TEstado > 0.5f) { PartirCarga(); rapidezAntes = 0f; S.Sonido("frenazo", N.Pos, 0.7f); Pasar(Ia.Ataca); } break; }
                case Ia.Ataca:
                    Dir = carga; Vel = VelCarga; Arrollar(carga, 0.65f, N.Ficha.Dano, 6f, 3.5f, 1.3f, "un llaverazo de la Hartmann");
                    if (Choco(ref rapidezAntes)) { Estrellarse(); break; } if (N.TEstado > 1.05f) Soltar(); break;
                case Estrellada: N.Extra = 3; if (N.TEstado > 3.2f) Pasar(Ia.Cansada); break;
                case Ia.Cansada: Charla(6f); if (N.TEstado > 2.5f) { if (!Mirona()) Pasar(sinNada < 1f && Visto.Largo2 > 0f ? Ia.Sospecha : Ia.Patrulla); } break;
                case Cierra:
                    if (sinNada < 0.2f) { Alertar(); break; } LoVeo = false; if (!IrA(N.Casa, 4.5f, 1.6f)) { if (!Mirona()) N.TEstado = Math.Min(N.TEstado, 1f); break; }
                    if (Mirona()) break; if (N.TEstado > 4f) { abriendo = 0f; Di("¡Cierro la reja 9:89!"); S.Sonido("reja_falla", N.Pos); S.Aviso("jefa_cierra", N, "50"); Pasar(Ia.Patrulla); } break;
                case Ia.Vencida:
                    if (N.Mov.EnSuelo) N.Mov.Estado = Estado.Sentado; if (Toca(75)) S.Decir(N, "..." + (12 + (int)N.TEstado) + "...", 25f);
                    if (N.TEstado > 25f) { N.Mov.Estado = Estado.DePie; N.Vida = N.VidaMax * 0.5f; vel = Math.Min(8f, vel + 0.4f); Retomar(); } break;
                default: Retomar(); break;
            }
        }
        bool Mirona() { if (!Toca(5)) return false; Cuerpo o = Buscar(N.Ficha.Vision, 0.8f); if (o == null) return false; N.Objetivo = o.Id; Visto = o.Pos.XZ; sinNada = 0f; Alertar(); return true; }
        /// <summary>Corre derecho al ultimo punto donde te oyo o te vio. Dura 4 s.</summary>
        void Pique()
        {
            Cuerpo o = Obj; if (Toca(5)) { Cuerpo v = Buscar(N.Ficha.Vision * 1.3f, 1.2f); LoVeo = v != null; if (v != null) { o = v; N.Objetivo = v.Id; } } if (!SigueSirviendo(o)) { o = null; LoVeo = false; }
            if (LoVeo && o != null) { Visto = o.Pos.XZ; sinNada = 0f; float d = Dist(o); if (d < Alcance && Math.Abs(Mate.DifAngulo(N.Mov.Rumbo, Mate.Rumbo(Visto - Yo))) < 0.6f && N.Mov.EnSuelo) { Frase(N.Ficha.FrasesAtaque, 2.5f); Pasar(Ia.Avisa); return; } }
            if (IrA(Visto, vel * Prisa, 1.2f) || N.TEstado > 4f) Soltar();
        }
        void Estrellarse()
        {
            S.Sonido("golpe", N.Pos); S.Sonido("vidrio", N.Pos, 0.6f, 30f); S.Visual("estrellas", N.Pos, 3f, N.Id); S.DecirUna(N, N.Ficha.FrasesDerrota); Pasar(Estrellada);
            S.Flop(N, (carga * -3f).Con(3f), 1.2f); guardia = 0f; S.Danar(N, null, 35f, "se estrello sola");
        }
    }

    /// <summary>
    /// Enorme y lenta. Elige a uno y va derecho; caminando no te pilla. Cuando se le apaga la nariz: cabezazo en linea recta, o pisoton si tiene gente pegada.
    /// El pisoton se esquiva saltando. En el pasto se le entierran los tacos.
    /// </summary>
    public sealed class ConductaRena : ConductaJefa
    {
        const string Arregla = "arregla", Elige = "elige", Acomoda = "acomoda", Besito = "besito", Enterrada = "enterrada"; const float RadioPisoton = 4.6f;
        float sinPasto, tac, rumbo, rapidezAntes, tarda; bool pisoton, retocada; int cacho; V2 carga; Monito besada;
        public override float Peso { get { return 5f; } }
        bool Descalza { get { return N.Vida < N.VidaMax * 0.34f; } }
        protected override bool LeGusta(Objeto o) { return o.Tipo == TipoObjeto.Torta; }
        protected override void Iniciar() { base.Iniciar(); N.Radio = 0.85f; rumbo = N.Mov.Rumbo; N.Marcar(Marca.Brillo, true); Pasar(Arregla); }
        protected override void Retomar() { Pasar(SigueSirviendo(Obj) ? Ia.Persigue : Elige); }
        public override void Enfurecer(V2 p) { base.Enfurecer(p); if (En(Arregla) || En(Acomoda)) N.TEstado += 1f; }
        public override void AlGolpe(Monito m) { N.Mov.Vel = N.Mov.Vel * 0.15f; if (En(Ia.Vencida)) return; S.Danar(N, m, 10f, "empujon"); if (S.Azar.Prob(0.3f)) Di("¿Se te ofrece algo, mi rey?"); }
        protected override void AlAturdir()
        {
            if (En(Ia.Vencida)) return; S.Danar(N, null, 25f, "aturdida"); if (N.Vida <= 0f) return;
            for (int i = 0; i < N.Efectos.Count; i++) if (N.Efectos[i].Clave == "aturdido") { Efecto e = N.Efectos[i]; e.Queda *= 0.5f; N.Efectos[i] = e; }        // le duran la mitad
            if (En(Ia.Avisa) || En(Ia.Ataca)) Pasar(Acomoda);
        }
        public override float AlDano(Entidad quien, float dano) { if (En(Arregla) && retocada) return 0f; return base.AlDano(quien, dano); }
        /// <summary>Se va a retocar: 40 s de reja libre.</summary>
        public override void AlVencer(Entidad quien) { N.Objetivo = 0; retocada = true; N.Meta = S.Mundo.PuntoCalle(S.Azar, N.Casa, 35f, 55f); if (quien is Monito) BotarLucas(3); S.Toast(-1, "La Rena se fue a retocar. ¡Ahora!", 1); Pasar(Ia.Vencida); }

        protected override void Pensar()
        {
            if (Tramites()) return; if (sinPasto > 0f) sinPasto -= dt; if (tarda > 0f) tarda -= dt;
            N.Marcar(Marca.Brillo, !En(Ia.Avisa) && !En(Ia.Vencida));          // la nariz
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Arregla: if (N.TEstado > 3f || G.MasCerca(Yo, 5f) != null && N.TEstado > 1f) Pasar(Elige); break;
                case Elige: if (N.TEstado <= dt * 1.5f) Elegir(); o = ObjM; if (o != null) Mirar(o.Pos.XZ, 3f); if (N.TEstado > 1.6f) Pasar(o != null ? Ia.Persigue : Arregla); break;
                case Ia.Persigue: Caminar(o); break;
                case Ia.Avisa:
                    if (o != null && !pisoton && N.TEstado < 0.7f) { Mirar(o.Pos.XZ, 2.2f); carga = Mate.Dir(N.Mov.Rumbo); } if (N.TEstado > (pisoton ? 1f : 1.2f)) { if (pisoton) Pisar(); else { PartirCarga(); rapidezAntes = 0f; Pasar(Ia.Ataca); } } break;
                case Ia.Ataca:
                    if (pisoton) { if (N.TEstado > 0.4f) Pasar(Acomoda); break; } Dir = carga; Vel = 9.5f * Prisa; Arrollar(carga, 1f, N.Ficha.Dano, 8.5f, 6.5f, 2f, "un cabezazo de la Rena"); rumbo = N.Mov.Rumbo;
                    if (Choco(ref rapidezAntes)) { S.Sonido("golpe", N.Pos); S.Visual("polvo", N.Pos, 3f, N.Id); Di("El flequillo. EL FLEQUILLO."); Pasar(Acomoda); N.TEstado = -2.2f; } else if (N.TEstado > 1f) Pasar(Acomoda); break;
                case Acomoda: N.Extra = 3; if (N.TEstado > 2.2f) Pasar(Buscar(4f, 4f) == null && !SigueSirviendo(o) ? Elige : Ia.Persigue); break;
                case Besito: if (besada != null) Mirar(besada.Pos.XZ, 5f); if (N.TEstado > 1f) { if (besada != null && Dist(besada) < 3f) { besada.Poner("marcada", 25f, 1f, N.Id); S.Visual("corazones", besada.Pos, 1.5f, besada.Id); Di("¡Un besito en la frente!"); } besada = null; Pasar(Elige); } break;
                case Enterrada: N.Extra = 3; if (N.TEstado > 3.5f) { sinPasto = 8f; Retomar(); } break;
                case Ia.Vencida:
                    if (N.TEstado < 14f) { LoVeo = false; IrA(N.Meta, 5f, 1.5f); } else if (Toca(40)) S.Visual("chispas", N.Pos, 1f, N.Id);
                    if (N.TEstado > 40f) { retocada = false; N.Vida = N.VidaMax * 0.5f; cacho = 0; Di("¿Me extrañaron?"); S.Sonido("jefa", N.Pos, 0.8f, 90f); Pasar(Elige); } break;
                default: Retomar(); break;
            }
        }
        /// <summary>El que mas corrio ultimamente paga primero; empate, el mas cerca.</summary>
        void Elegir()
        {
            Monito r = null; float mejor = -1e9f; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!Blanco(m)) continue; float p = -Dist(m) * 0.5f + (Reglas.PilaMax - m.Mov.Pila) * 0.12f + (m.Tiene("marcada") ? 12f : 0f) - (m.Id == cacho ? 10f : 0f) - (m.Tiene("invisible") ? 40f : 0f); if (p > mejor) { mejor = p; r = m; } }
            N.Objetivo = r != null ? r.Id : 0; if (r == null) return; cacho = r.Id; S.Toast(r, "La Rena te eligió a ti", 2); S.Visual("luz", r.Pos, 2f, r.Id); Frase(N.Ficha.Frases, 6f);
        }
        void Caminar(Monito o)
        {
            if (o == null || !Blanco(o) && o.Mov.Estado != Estado.Caido || N.TEstado > 45f) { Pasar(Elige); return; }
            if (Toca(4)) { Monito b = Botado(); if (b != null) { besada = b; Pasar(Besito); return; } }
            float v = Descalza ? 4.4f : N.Vida < N.VidaMax * 0.67f ? 2.6f : N.Ficha.Velocidad; v *= Prisa; V2 a = o.Pos.XZ; if (Toca(5)) LoVeo = !o.Tiene("invisible") && S.Mundo.Ve(N.Mov.Pos + new V3(0, 1.6f, 0), o.Pos + new V3(0, 1.2f, 0));
            if (o.Tiene("invisible")) { Pasar(Elige); return; }
            IrA(a, v, 1.2f); V2 quiere = Dir.Largo2 > 0f ? Dir : (a - Yo).Normal; float dif = Math.Abs(Mate.DifAngulo(rumbo, Mate.Rumbo(quiere)));
            rumbo = Mate.GirarHacia(rumbo, Mate.Rumbo(quiere), 1.9f * dt); Dir = Mate.Dir(rumbo); Vel = dif > 0.9f ? v * 0.35f : v;      // dobla como camion
            tac += dt * v / 2.8f; if (tac > 1f) { tac = 0f; if (!Descalza) S.Sonido("paso", N.Pos, 1f, 45f); }
            if (sinPasto <= 0f && !Descalza && N.Mov.EnSuelo && Toca(6)) { TipoSuelo t = S.Mundo.Tipo(Yo.X, Yo.Z); if (t == TipoSuelo.Pasto || t == TipoSuelo.Tierra) { Di("El taco no. EL TACO NO."); S.Visual("polvo", N.Pos, 1.5f, N.Id); Pasar(Enterrada); guardia = 0f; S.Danar(N, null, 40f, "se le enterro el taco"); return; } }
            if (tarda > 0f) return; float d = Dist(o); int pegados = G.Cuantos(Yo, 3.6f);
            if (d < 2.6f || pegados >= 2) { pisoton = true; Preparar(); }
            else if (LoVeo && d < 6.5f && Math.Abs(Mate.DifAngulo(rumbo, Mate.Rumbo(a - Yo))) < 0.4f) { pisoton = false; Preparar(); }
        }
        void Preparar() { tarda = 4f; S.Sonido("jefa", N.Pos, 0.5f, 25f); S.DecirUna(N, N.Ficha.FrasesAtaque); if (pisoton) S.Visual("onda", N.Pos, RadioPisoton, N.Id); Pasar(Ia.Avisa); }
        Monito Botado() { for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Mov.Estado == Estado.Caido && !m.Tiene("marcada") && Dist(m) < 2f) return m; } return null; }
        /// <summary>Todo el que este en el suelo cerca sale volando. El que salto justo, no.</summary>
        void Pisar()
        {
            Pasar(Ia.Ataca); S.Sonido("pisoton", N.Pos); S.Visual("polvo", N.Pos, RadioPisoton, N.Id); S.Visual("explosion", N.Pos, RadioPisoton, N.Id); G.Ruido(Yo, 30f, N);
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (Blanco(m) && Volar(m)) Pegar(m, N.Ficha.Dano * 0.5f, Afuera(m), 5f, 7.5f, 1.8f, "un pisotón de la Rena"); }
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; Conducta c = n.Mente as Conducta; if (n != N && !n.Borrar && (c == null || !c.Mueble) && Volar(n)) S.Flop(n, (Afuera(n) * 5f).Con(7f), 1.8f); }
        }
        bool Volar(Cuerpo c) { return Dist(c) < RadioPisoton + 0.3f && c.Mov.EnSuelo && Math.Abs(c.Mov.Pos.Y - N.Mov.Pos.Y) < 1f; }
        V2 Afuera(Cuerpo c) { V2 d = c.Mov.Pos.XZ - Yo; return d.Largo2 > 0.01f ? d.Normal : Mate.Dir(c.Id); }
    }
}
