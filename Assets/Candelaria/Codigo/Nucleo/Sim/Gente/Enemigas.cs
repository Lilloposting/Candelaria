using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// La enemiga comun: patrulla, sospecha con el ruido, persigue mientras le da el aire, avisa el golpe, pega y queda cansada.
    /// Sirve tal cual para cualquier ficha de clase enemiga que no tenga conducta propia.
    /// </summary>
    public class ConductaEnemiga : Conducta
    {
        protected float Aire = 4.5f, Alcance = 1.55f, TAviso = 0.6f, TGolpe = 0.28f, TCansada = 1.7f, Empuje = 5f, TFlop = 1f, aire; V2 dirGolpe; bool pego;
        // Aire = segundos que persigue de un tirón: apenas más que lo que dura la pila de correr (~4 s), así el que arranca a tiempo se escapa
        protected virtual float Rapidez { get { return Math.Min(5.7f, N.Ficha.Velocidad); } }
        protected virtual string Causa { get { return "lo pilló " + N.Ficha.Nombre; } }
        protected override void Iniciar() { aire = Aire; Pasar(Ia.Patrulla); }
        public override void AlOir(V2 p, float fuerza, Entidad quien)
        { if (V2.Dist2(p, Yo) < 2f) return; if (En(Ia.Patrulla) || En(Ia.Vuelve)) { Visto = p; N.Espera = 0f; Pasar(Ia.Sospecha); } else if (En(Ia.Sospecha)) { Visto = p; N.Espera = 0f; N.TEstado = Math.Min(N.TEstado, 3f); } else if (En(Ia.Persigue) && !LoVeo) { Visto = p; SinVer = Math.Min(SinVer, 1.5f); } }
        public override void AlGolpe(Monito m) { base.AlGolpe(m); if (N.Vida > 0f && !En(Ia.SeVa)) { N.Objetivo = m.Id; Visto = m.Pos.XZ; SinVer = 0f; if (!En(Ia.Cansada)) Pasar(Ia.Persigue); } }

        protected override void Pensar()
        {
            if (!En(Ia.Persigue) && !(En(Ia.Cansada) && aire <= 0f)) aire = Math.Min(Aire, aire + dt * 1.6f);          // la que se quedó sin aire descansa entera antes de juntar de nuevo
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(N.Ficha.Velocidad * 0.35f + 0.6f, 14f); Charla(); Notar(N.Ficha.Vision, 0.95f); break;
                case Ia.Sospecha:
                    if (N.TEstado < 0.7f) Mirar(Visto); else if (IrA(Visto, Rapidez * 0.6f, 1.6f)) { N.Mov.Rumbo = Mate.Angulo(N.Mov.Rumbo + 1.5f * dt); N.Espera += dt; }
                    if (!Notar(N.Ficha.Vision, 1.2f) && (N.Espera > 2.5f || N.TEstado > 11f)) { N.Espera = 0f; Pasar(Ia.Vuelve); }
                    break;
                case Ia.Persigue: Perseguir(); break;
                case Ia.Avisa:
                    { Cuerpo o = Obj; if (o != null && N.TEstado < TAviso * 0.65f) { Mirar(o.Pos.XZ, 14f); dirGolpe = Mate.Dir(N.Mov.Rumbo); } if (N.TEstado >= TAviso) { pego = false; Pasar(Ia.Ataca); } break; }
                case Ia.Ataca:
                    Dir = dirGolpe; Vel = 5f; if (!pego) pego = Barrer(dirGolpe, Alcance + 0.15f, 0.9f, N.Ficha.Dano, Empuje, 2.4f, TFlop);
                    if (N.TEstado >= TGolpe) Pasar(Ia.Cansada); break;
                case Ia.Cansada: if (N.TEstado > (aire <= 0f ? 3.2f : TCansada)) { aire = Math.Max(aire, Aire * 0.6f); Pasar(SigueSirviendo(Obj) && Dist(Obj) < N.Ficha.Vision ? Ia.Persigue : Ia.Vuelve); } break;
                case Ia.Vuelve: LoVeo = false; if (IrA(N.Casa, N.Ficha.Velocidad * 0.35f + 0.8f, 2f) || N.TEstado > 25f) Pasar(Ia.Patrulla); Notar(N.Ficha.Vision * 0.8f, 0.9f); break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        /// <summary>Mira si hay alguien; si lo ve, parte.</summary>
        protected bool Notar(float vision, float semi)
        {
            if (!Toca(6)) return false; Cuerpo o = Buscar(vision, semi); if (o == null || G.EnZona(o.Pos.XZ)) return false;
            N.Objetivo = o.Id; Visto = o.Pos.XZ; SinVer = 0f; LoVeo = true; N.Espera = 0f; if (N.TFrase < 6f) N.TFrase = 0f; Frase(N.Ficha.Frases, 7f); Pasar(Ia.Persigue); return true;
        }
        protected void Perseguir()
        {
            Cuerpo o = Obj; aire -= dt; if (!SigueSirviendo(o)) { LoVeo = false; Pasar(Ia.Sospecha); return; }
            if (Toca(5)) { LoVeo = Ve(o, N.Ficha.Vision * 1.35f, 2.2f); if (Toca(45)) { Cuerpo c = Buscar(N.Ficha.Vision, 1.6f); if (c != null) { N.Objetivo = c.Id; o = c; } } }
            if (LoVeo) { Visto = o.Pos.XZ; SinVer = 0f; } else SinVer += dt;
            if (SinVer > 3.5f || G.EnZona(o.Pos.XZ) && N.TEstado > 4f) { Di("Ya, me aburrí"); N.Objetivo = 0; LoVeo = false; Pasar(Ia.Vuelve); return; }
            if (aire <= 0f) { Frase(N.Ficha.FrasesDerrota, 5f); S.Visual("vapor", N.Pos, 1f, N.Id); Pasar(Ia.Cansada); return; }
            float d = Dist(o); if (d < Alcance + o.Radio && LoVeo && Math.Abs(o.Pos.Y - N.Pos.Y) < 1.4f) { if (G.Pegandole(o.Id, N.Id) < 2) { Frase(N.Ficha.FrasesAtaque, 3f); Pasar(Ia.Avisa); } else Mirar(o.Pos.XZ); return; }
            IrA(Visto, Rapidez, LoVeo ? 0.6f : 1.4f);
        }
        /// <summary>Golpe en cono hacia adelante. Pega al primero que alcance.</summary>
        protected bool Barrer(V2 dir, float alcance, float semi, float dano, float empuje, float alza, float flop)
        {
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (Blanco(m) && EnCono(m, dir, alcance, semi)) { Pegar(m, dano, dir, empuje, alza, flop, Causa); return true; } }
            Npc a = Obj as Npc; if (a != null && EnCono(a, dir, alcance, semi)) { Pegar(a, dano, dir, empuje, alza, 0f, Causa); return true; } return false;
        }
        bool EnCono(Cuerpo c, V2 dir, float alcance, float semi) { V2 d = c.Pos.XZ - Yo; return d.Largo2 < (alcance + c.Radio) * (alcance + c.Radio) && Math.Abs(c.Pos.Y - N.Mov.Pos.Y) < 1.4f && (d.Largo2 < 0.3f || V2.Punto(d.Normal, dir) > Mate.Cos(semi)); }
    }

    /// <summary>
    /// Duerme en su esquina. Caminando no despierta; corriendo, siempre. Prende la luz, sapea y tira chanclas que vuelven solas.
    /// No sale de su antejardin (14 m). Quedarse tieso la despista, y a las seis chanclas se cansa.
    /// </summary>
    public sealed class ConductaVieja : ConductaEnemiga
    {
        const string Duerme = "duerme", Luz = "luz", Sapea = "sapea", Reporta = "reporta", Descalza = "descalza", Recibe = "recibe"; const float Patio = 14f;
        int chanclas = 2, atrapadas, dados, tiros; bool atendio; float recarga, sinRuido, viendo, reporte, ventana; V2 punteria;
        public override float Peso { get { return 1.5f; } }
        protected override string Causa { get { return "un chancletazo de la Vieja del Pepo"; } }
        protected override void Iniciar() { Pasar(Duerme); N.TEstado = 5f; }
        protected override void Retomar() { Pasar(Sapea); }
        public override void AlOir(V2 p, float fuerza, Entidad quien) { if (En(Duerme) && N.TEstado > 3f) { if (V2.Dist(p, N.Casa) < 17f) { Visto = p; Di("¿Quién anda?"); S.Visual("luz", N.Pos, Patio, N.Id); Pasar(Luz); } } else sinRuido = 0f; }
        public override void AlGolpe(Monito m) { base.AlGolpe(m); if (N.Vida > 0f) { sinRuido = 0f; Pasar(Sapea); N.Objetivo = m.Id; } }
        public override void AlVencer(Entidad quien) { N.Vida = N.VidaMax; Di("Me voy a acostar. Pero con un ojo abierto."); if (quien is Monito) BotarLucas(1); sinRuido = -60f; Pasar(Duerme); }
        public void ConChancla() { chanclas = Math.Min(2, chanclas + 1); }
        public void SinChancla() { atrapadas++; if (chanclas == 0 && atrapadas >= 2 && !En(Descalza)) { atrapadas = 0; S.DecirUna(N, N.Ficha.FrasesDerrota); Pasar(Descalza); } }
        /// <summary>Tres chancletazos en 6 s y quedas sentado viendo estrellas.</summary>
        public void Le_di(Monito m) { if (ventana <= 0f) dados = 0; ventana = 6f; if (++dados >= 3) { dados = 0; S.Aturdir(m, 1.8f); S.Visual("estrellas", m.Pos, 2f, m.Id); } }

        protected override void Pensar()
        {
            sinRuido += dt; if (recarga > 0f) recarga -= dt; if (reporte > 0f) reporte -= dt; if (ventana > 0f) ventana -= dt; if (!atendio && Toca(10)) BuscarAlPepo();
            switch (N.EstadoIA)
            {
                case Duerme: if (V2.Dist2(Yo, N.Casa) > 2f) IrA(N.Casa, 1.6f, 1f); else if (Toca(90) && G.MasCerca(Yo, 20f) != null) S.Visual("zzz", N.Pos, 1f, N.Id); break;
                case Luz: Mirar(Visto); if (N.TEstado > 1.2f) { sinRuido = 0f; Pasar(Sapea); } break;
                case Sapea: Vigilar(); break;
                case Ia.Avisa:
                    { Cuerpo o = Obj; if (o != null && N.TEstado < 0.4f) { float t = Dist(o) / 14f; punteria = o.Pos.XZ + o.Mov.Vel.XZ * (t * 0.75f); Mirar(punteria, 14f); }
                        if (N.TEstado >= 0.55f) { Pasar(Ia.Ataca); chanclas--; tiros++; recarga = 2.2f; G.Lanzar(N, (punteria - Yo).Normal, 14f, 12f, EsPepo(o) ? N.Ficha.Dano * 1.5f : N.Ficha.Dano); } break; }
                case Ia.Ataca: if (N.TEstado > 0.4f) { if (tiros < 6) Pasar(Sapea); else { tiros = 0; Di("Me cansé. Mañana hablamos con la directiva."); Pasar(Ia.Cansada); } } break;
                case Ia.Cansada: if (N.TEstado > 14f) Pasar(Duerme); break;
                case Reporta: if (N.TEstado > 2f) { reporte = 60f; ConductaSegurito g = G.Primera<ConductaSegurito>(); if (g != null) g.Acudir(Visto); else Di("...la grabadora. ¡La grabadora!"); G.Ruido(Yo, 30f, N); Pasar(Sapea); } break;
                case Recibe: LoVeo = false; Mirar(Visto); if (N.TEstado > 14f) Pasar(Duerme); break;
                case Descalza: Dir = Mate.Dir(N.TEstado * 3f); Vel = 1.2f; Charla(5f); if (N.TEstado > 20f) { chanclas = 2; Pasar(Duerme); } break;
                default: Pasar(Sapea); break;
            }
        }
        void Vigilar()
        {
            Charla(7f); if (Toca(5)) Elegir(); Cuerpo o = Obj;
            if (o == null) { viendo = 0f; if (V2.Dist2(Yo, N.Casa) > 2f) IrA(N.Casa, 2f, 1f); if (sinRuido > 12f) { Di("Un día voy a dormir"); Pasar(Duerme); } return; }
            sinRuido = 0f; viendo += dt; Visto = o.Pos.XZ; Mirar(Visto); float d = Dist(o);
            if (viendo > 6f && reporte <= 0f) { viendo = 0f; Di("¡Aló, vecinos! ¡Los estoy viendo!"); Pasar(Reporta); return; }
            if (d < 13f && chanclas > 0 && recarga <= 0f) { Frase(N.Ficha.FrasesAtaque, 3f); Pasar(Ia.Avisa); return; }
            if (d < 4.5f && V2.Dist(Visto, N.Casa) < Patio && V2.Dist(Yo, N.Casa) < 5f) { LoVeo = true; IrA(Visto, N.Ficha.Velocidad, 1.4f); }
        }
        static bool EsPepo(Cuerpo c) { Monito m = c as Monito; return m != null && m.Ficha.Id == "pepo"; }
        /// <summary>El Pepo llegó dormido (o lo traen a caballito): no le pega a nadie, abre la reja, reta en voz baja y deja desayuno. Una vez por noche.</summary>
        void BuscarAlPepo()
        {
            if (N.Vida <= 0f) return; for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!EsPepo(m) || m.Fantasma || m.Mov.Estado != Estado.Durmiendo && m.Mov.Estado != Estado.Caido && m.Mov.Estado != Estado.Muerto || V2.Dist2(m.Pos.XZ, N.Casa) > Patio * Patio) continue;
                atendio = true; N.Objetivo = 0; Visto = m.Pos.XZ; Pasar(Recibe); Monito q = S.Buscar(m.CargadoPor) as Monito ?? S.MonitoCerca(m.Pos, 12f); Di("Shhh. ¿Y esta es la hora? Pasen, sin hacer ruido"); CasaAmigo c = S.Mundo.BuscarCasa("pepo"); if (c != null && q != null) S.Aviso("abrele", q, c.Indice.ToString());
                V2 d = Mate.Dir(N.Mov.Rumbo).Derecha; for (int k = 0; k < 2; k++) { V2 p = S.Mundo.Caminable(Yo + d * (k * 1.6f - 0.8f)); S.CrearObjeto(TipoObjeto.Item, p.Con(S.Mundo.Suelo(p.X, p.Z, 2f) + 0.1f), 180f, 0, k == 0 ? "cafe" : "pan_con_queso"); }
                if (q != null) S.Toast(q, "La Vieja del Pepo abrió la reja y dejó desayuno", 1); return;
            }
        }
        /// <summary>Le interesa el que se mueve, y si anda el Pepo, primero el Pepo; el que lleva rato tieso dentro de la luz pasa piola.</summary>
        void Elegir()
        {
            Cuerpo r = null; float mejor = 1e9f;
            for (int i = 0; i < S.Monitos.Count; i++)
            { Monito m = S.Monitos[i]; if (V2.Dist2(m.Pos.XZ, N.Casa) > Patio * Patio || !Ve(m, N.Ficha.Vision, 4f)) continue; float v = m.Mov.Vel.XZ.Largo; if (v < 0.4f) continue; float p = Dist(m) - v * 1.5f - (EsPepo(m) ? 50f : 0f); if (p < mejor) { mejor = p; r = m; } }
            if (r != null) { N.Objetivo = r.Id; SinVer = 0f; } else { SinVer += dt * 5f; if (SinVer > 0.8f) N.Objetivo = 0; }
        }
    }

    /// <summary>Ciento veinte anos. Te reta a duelo: tres combos lentisimos y enormes, ni uno mas. Pegarle lo mejora. Si los esquivas, se duerme parado y le puedes sacar el carnet.</summary>
    public sealed class ConductaViejo : ConductaEnemiga
    {
        const string Reta = "reta", Duelo = "duelo", Siesta = "siesta", Contento = "contento"; static readonly float[] Avisos = { 2f, 1.6f, 1.2f };
        const float Circulo = 5f; int combo, apariciones; float extra, sinVerlo, aviso; V2 centro; bool durmio, despertado, carnet = true;
        public override float Peso { get { return 3f; } }
        protected override string Causa { get { return "un combo del Viejo de 120"; } }
        public override float AlDano(Entidad quien, float dano) { return 0f; }
        protected override void Iniciar()
        {
            N.Hostil = false; Pasar(Ia.Patrulla);          // solo es enemigo mientras pelea
            Ofrecer("carnet", 1.8f, 1.5f, m => En(Siesta) && carnet ? "Sacarle el carnet número uno" : null, m =>
            { carnet = false; m.Poner("pase", 600f); m.Poner("respeto", 900f); S.Toast(m, "Carnet número uno: los pacos te dicen \"pase, don\"", 1); S.Sonido("magia", N.Pos); });
        }
        public override void AlGolpe(Monito m)
        { N.Sacar("encantada"); extra = Math.Min(20f, extra + 10f); m.Poner("lento", 10f, 0.85f); S.Visual("enojo", N.Pos, 1f, N.Id); S.Toast(m, "Qué vergüenza: le pegaste a un caballero de 120 años", 2); Di("¡Cosquillas!"); if (En(Siesta)) Despertar(); else if (!En(Contento) && !En(Ia.Avisa) && !En(Duelo)) { N.Objetivo = m.Id; Desafiar(); } }
        public override void AlOir(V2 p, float fuerza, Entidad quien) { Monito m = quien as Monito; if (En(Siesta) && m != null && N.TEstado > 1f && m.Mov.Vel.XZ.Largo > 4.6f && Dist(m) < 5f) { N.Objetivo = m.Id; Despertar(); } }
        void Despertar() { if (despertado) return; despertado = true; aviso = 0.8f; combo = 3; Pasar(Ia.Avisa); }
        void Desafiar() { centro = Yo; Frase(N.Ficha.Frases, 6f); S.Visual("onda", N.Pos, Circulo, N.Id); sinVerlo = 0f; Pasar(Reta); }

        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(N.Ficha.Velocidad, 10f); Charla(); if (!durmio && Toca(6)) { Cuerpo c = Buscar(N.Ficha.Vision, 1.4f); if (c is Monito) { N.Objetivo = c.Id; Desafiar(); } } break;
                case Reta:
                    if (o == null || !Blanco(o)) { N.Objetivo = 0; Pasar(Ia.Patrulla); break; } Mirar(o.Pos.XZ, 3f);
                    if (V2.Dist(o.Pos.XZ, centro) < Circulo) { S.Sonido("silbato", N.Pos, 0.6f); N.Hostil = true; Di("Los guantes. Un segundo."); Pasar(Duelo); break; }
                    if (Dist(o) > 15f) { sinVerlo += dt; if (sinVerlo > 8f) { if (apariciones < 2) Aparecer(o); else { N.Objetivo = 0; Pasar(Ia.Patrulla); } } } else if (N.TEstado > 20f) { N.Objetivo = 0; Pasar(Ia.Patrulla); }
                    break;
                case Duelo:
                    if (o != null) Mirar(o.Pos.XZ, 3f); if (o == null || !Blanco(o) || V2.Dist(o.Pos.XZ, centro) > Circulo + 1f) { if (N.TEstado > 2f) { N.Hostil = false; Pasar(Reta); } break; }
                    if (N.TEstado > 1.5f) { if (combo >= 3) { Dormir(); break; } aviso = Avisos[combo]; S.DecirUna(N, N.Ficha.FrasesAtaque); Pasar(Ia.Avisa); } break;
                case Ia.Avisa:
                    if (o != null && N.TEstado < aviso * 0.7f) Mirar(o.Pos.XZ, 2.2f); if (N.TEstado < aviso) break;
                    combo++; bool dio = Barrer(Mate.Dir(N.Mov.Rumbo), 2.2f, 0.78f, N.Ficha.Dano + extra, 8f, 4.5f, 2f); if (dio) extra = 0f; S.Visual("polvo", N.Pos, 2f, N.Id); Pasar(Ia.Ataca); break;
                case Ia.Ataca: if (N.TEstado > 0.4f) { if (despertado && combo > 3) Dormir(); else Pasar(Duelo); } break;
                case Siesta: if (Toca(50)) S.Visual("zzz", N.Pos, 1f, N.Id); if (N.TEstado > 20f) { Di("Buen juego de piernas"); Pasar(Contento); } break;
                case Contento: Pasear(N.Ficha.Velocidad, 10f); Charla(10f); break;
                default: Pasar(durmio ? Contento : Ia.Patrulla); break;
            }
        }
        void Dormir() { durmio = true; N.Hostil = false; N.Objetivo = 0; S.DecirUna(N, N.Ficha.FrasesDerrota); Pasar(Siesta); }
        /// <summary>¿Donde ibai? Te espera mas adelante.</summary>
        void Aparecer(Monito o)
        { apariciones++; V2 v = o.Mov.Vel.XZ; V2 d = v.Largo2 > 1f ? v.Normal : Mate.Dir(o.Mov.Rumbo); S.Mandar(N, o.Pos.XZ + d * 9f); N.Mov.Rumbo = Mate.Rumbo(d); S.Visual("humo", N.Pos, 1.5f, N.Id); Di("¿Dónde ibai?"); centro = Yo; sinVerlo = 0f; Pasar(Reta); }
        protected override void Retomar() { Pasar(durmio ? Contento : Ia.Patrulla); }
        protected override void AlAturdir() { }
    }

    /// <summary>Solo avanza cuando nadie lo mira. Si lo miran se mueve en camara lenta. Dos mirandolo 5 s lo averguenzan; una reverencia lo hace aliado.</summary>
    public sealed class ConductaNinja : ConductaEnemiga
    {
        const string Acecha = "acecha", Pose = "pose", Aliado = "aliado"; float mirado, sinPegar; bool loMiran, golpeado;
        protected override string Causa { get { return "una patada en cámara lenta"; } }
        protected override void Iniciar()
        {
            Pasar(Acecha);
            Ofrecer("reverencia", 3f, 2f, m => En(Acecha) && loMiran ? "Hacerle una reverencia" : null, m =>
            { if (golpeado && !S.Azar.Prob(0.7f)) { S.Toast(m, "No te aceptó la reverencia", 2); return; } Di("Honor, compadre"); N.Hostil = false; N.Dueno = m.Id; S.Visual("corazones", N.Pos, 1f, N.Id); Pasar(Aliado); });
        }
        protected override void Retomar() { Pasar(N.Dueno != 0 ? Aliado : Acecha); }
        public override void AlGolpe(Monito m) { golpeado = true; base.AlGolpe(m); if (N.Vida > 0f && N.Hostil) Pasar(Pose); }
        public override void AlOir(V2 p, float fuerza, Entidad quien) { }
        protected override void Pensar()
        {
            if (En(Aliado)) { Pelear(); return; }
            if (Toca(3)) loMiran = G.LaMiran(N.Mov.Pos, 40f); sinPegar += dt;
            if (loMiran && Toca(10)) { mirado = Mirones() >= 2 ? mirado + dt * 10f : 0f; if (mirado > 5f) { S.DecirUna(N, N.Ficha.FrasesDerrota); Monito c = G.MasCerca(Yo, 40f); if (c != null) { c.Poner("rapido", 15f, 1.25f); S.Toast(c, "Se le cayó el cintillo ninja: corres más", 1); } Irse(); return; } }
            Monito o = ObjM; if (Toca(15)) { Monito u = Ultimo(); if (u != null) { o = u; N.Objetivo = u.Id; } } if (o != null && !Blanco(o)) o = null;
            if (sinPegar > 40f && !loMiran) { Irse(); return; }
            switch (N.EstadoIA)
            {
                case Acecha:
                    if (o == null) break; Mirar(o.Pos.XZ); bool lejos = Dist(o) > 1.8f; LoVeo = Dist(o) < 14f && !loMiran;
                    if (loMiran || o.Tiene("invisible")) { if (lejos) IrA(o.Pos.XZ, 0.2f, 1.7f); } else if (lejos) IrA(o.Pos.XZ, Math.Min(N.Ficha.Velocidad, 2f + (Dist(o) - 1.7f) * 4f), 1.7f); else { S.Sonido("grito", N.Pos, 0.3f, 8f); S.DecirUna(N, N.Ficha.FrasesAtaque, 12f); Pasar(Ia.Avisa); }
                    break;
                case Ia.Avisa: if (o == null || loMiran || Dist(o) > 2.8f) { Pasar(Acecha); break; } Mirar(o.Pos.XZ); if (N.TEstado > 0.7f) { V2 d = (o.Pos.XZ - Yo).Normal; Pasar(Ia.Ataca); if (Pegar(o, N.Ficha.Dano, d, 6f, 3.2f, 2.3f, Causa)) sinPegar = 0f; } break;
                case Ia.Ataca: if (N.TEstado > 0.3f) Pasar(Pose); break;
                case Pose: N.Extra = 3; Charla(3f); if (N.TEstado > 3f) Pasar(Acecha); break;
                default: Pasar(Acecha); break;
            }
        }
        int Mirones() { int n = 0; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.EnPie && Dist(m) < 40f && Math.Abs(Mate.DifAngulo(m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo, Mate.Rumbo(Yo - m.Pos.XZ))) < 0.61f) n++; } return n; }
        /// <summary>El que va mas atras del grupo.</summary>
        Monito Ultimo()
        {
            Monito r = null; float peor = -1f; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!Blanco(m) || Dist(m) > 32f * G.Luz + 8f || G.EnZona(m.Pos.XZ)) continue; float solo = 40f; for (int j = 0; j < S.Monitos.Count; j++) if (j != i && S.Monitos[j].EnPie) solo = Math.Min(solo, V2.Dist(m.Pos.XZ, S.Monitos[j].Pos.XZ)); solo -= Dist(m) * 0.3f; if (solo > peor || r == null) { peor = solo; r = m; } }
            return r;
        }
        void Pelear()
        {
            Npc e = G.HostilCerca(Yo, 22f, N); Monito d = S.Buscar(N.Dueno) as Monito; if (N.TEstado > 20f) { Di("Mi deuda está pagada"); Irse(); N.Dueno = 0; return; }
            if (e == null) { if (d != null) { LoVeo = true; IrA(d.Pos.XZ, 6f, 2.2f); } return; }
            LoVeo = true; if (IrA(e.Mov.Pos.XZ, N.Ficha.Velocidad, 1.6f + e.Radio) && Toca(45)) { V2 f = (e.Mov.Pos.XZ - Yo).Normal; Mirar(e.Mov.Pos.XZ, 60f); S.Sonido("golpe", e.Pos); S.Danar(e, N, N.Ficha.Dano, "patada"); S.Aturdir(e, 1.2f); S.Empujar(e, (f * 4f).Con(1f)); }
        }
    }

    /// <summary>Los del tercer tiempo: bajan la cabeza, avisan 0,7 s y se tiran en linea recta. Si los esquivas se comen el piso. Al Funado lo espanta la linterna del celular: cree que lo grabas.</summary>
    public sealed class ConductaRugby : ConductaEnemiga
    {
        const string Piso = "piso", Mira = "mira"; int fallados; float entre; V2 carga; bool dio, picado;
        protected override string Causa { get { return "un tackle del COBS"; } }
        public override float Peso { get { return 2f; } }
        bool Funado { get { return N.Hostil; } }
        /// <summary>La patota no ataca hasta que la empujas.</summary>
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); picado = true; N.Hostil = true; base.AlGolpe(m); }
        protected override void Pensar()
        {
            if (entre > 0f) entre -= dt; Monito o = ObjM; if (!Funado && !picado) { Pasear(2.5f, 18f); Charla(8f); return; }
            if (N.Ficha.Id == "funado_cobs" && Toca(6) && Alumbrado()) { Di("¡No me grabí, wn!"); MiedoA = o != null ? o.Pos.XZ : Yo; N.Poner("susto", 6f); return; }
            switch (N.EstadoIA)
            {
                case Ia.Persigue: if (entre <= 0f && o != null && LoVeo && Dist(o) > 3f && Dist(o) < 9f) { Frase(N.Ficha.FrasesAtaque, 3f); Pasar(Mira); N.Extra = 1; break; } base.Pensar(); break;
                case Mira: if (o != null && N.TEstado < 0.5f) { Mirar(o.Pos.XZ, 14f); carga = Mate.Dir(N.Mov.Rumbo); } if (N.TEstado > 0.7f) { dio = false; entre = 7f; Pasar(Ia.Ataca); } break;
                case Ia.Ataca: Dir = carga; Vel = 9f; if (!dio && Barrer(carga, 1f, 1.2f, N.Ficha.Dano, 5f, 2.5f, 1.6f)) dio = true; if (N.TEstado > 1f || dio) { if (dio) { fallados = 0; Pasar(Ia.Cansada); } else { S.Flop(N, (carga * 3f).Con(2f), 1.5f); S.Visual("polvo", N.Pos, 1.5f, N.Id); Pasar(Piso); } } break;
                case Piso: N.Extra = 3; if (N.TEstado > 2.5f) { if (++fallados >= 3) { fallados = 0; Di("Voy a leer los comentarios"); aire = 0f; Pasar(Ia.Cansada); } else Pasar(Ia.Persigue); } break;
                default: base.Pensar(); break;
            }
        }
        bool Alumbrado() { for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!m.EnPie || !m.Linterna || Dist(m) > 10f) continue; if (Math.Abs(Mate.DifAngulo(m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo, Mate.Rumbo(Yo - m.Pos.XZ))) < 0.45f) return true; } return false; }
    }
}
