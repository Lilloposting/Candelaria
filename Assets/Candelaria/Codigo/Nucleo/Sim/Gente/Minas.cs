using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Lo que comparten las minas: buscan a alguien, se acercan, hacen lo suyo y se van. No pegan. Un empujon las espanta un rato.</summary>
    public abstract class ConductaMina : Conducta
    {
        protected int empujones;
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); empujones++; Di(empujones > 2 ? "Ya, chao. Qué ordinario." : "¡Oye, córtala!"); if (empujones > 2) { Soltar(); Irse(); } }
        /// <summary>Antes de irse devuelve lo que tenga.</summary>
        protected virtual void Soltar() { }
        /// <summary>El vivo mas cerca a la vista que pase el filtro del que hereda.</summary>
        protected virtual bool Sirve(Monito m) { return true; }
        protected Monito Elegir(float radio)
        { Monito r = null; float md = radio; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (!Blanco(m) || m.Tiene("invisible") || !Sirve(m)) continue; float d = Dist(m); if (d < md && S.Mundo.Ve(N.Mov.Pos + new V3(0, 1.5f, 0), m.Pos + new V3(0, 1.2f, 0))) { md = d; r = m; } } return r; }
        /// <summary>Distancia al amigo mas cercano.</summary>
        protected float Solo(Monito m) { float r = 99f; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o.EnPie) r = Math.Min(r, V2.Dist(o.Pos.XZ, m.Pos.XZ)); } return r; }
        protected void UnaVez(Hecho que, Monito m) { G.Anotar(que, m.Id); }
        protected bool YaPaso(Hecho que, Monito m) { return G.Paso(que, m.Id); }
        /// <summary>Un efecto continuo que no pisa uno mas fuerte puesto por otro.</summary>
        protected static void Suave(Cuerpo c, string clave, float fuerza) { float f = c.Fuerza(clave, -1f); if (f < 0f || Math.Abs(f - fuerza) < 0.01f) c.Poner(clave, 0.25f, fuerza); }
        protected static int Labia(Monito m) { return m.Ficha.Labia; }
        protected bool EsBot(Monito m) { return m.Jugador < 0; }
    }

    /// <summary>Aparece detras del que anda solo y le escribe tres mensajes. Contestar (o usar el poder) = se lleva el poder y se arranca. Aguantar 7,5 s = lo recarga entero.</summary>
    public sealed class ConductaEx : ConductaMina
    {
        int mensajes; bool caera; Monito duena; static readonly string[] Msj = { "hola, ¿estás despierto?", "te vi en línea...", "ya, chao. ¿O no?" };
        protected override bool Sirve(Monito m) { return Solo(m) > 9f && !YaPaso(Hecho.Ex, m) && !G.SinPoder(m); }
        protected override void Iniciar()
        {
            base.Iniciar();
            Ofrecer("contestar", 4f, 0f, m => En(Ia.Conversa) && m.Id == N.Objetivo ? "CONTESTAR" : null, Contestar, 3);
            Ofrecer("nooo", 4.5f, 0.5f, m => En(Ia.Conversa) && m.Id != N.Objetivo ? "¡NOOO, WN! (quitarle el celular)" : null, m => { Monito o = ObjM; S.Decir(m, "¡NOOO, WN!"); if (o != null) EnVisto(o); m.Recarga = 0f; }, 2);
        }
        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(1.6f, 12f); if (Toca(20)) { o = Elegir(34f); if (o != null) { N.Objetivo = o.Id; S.Sonido("mensaje", o.Pos, 0.7f, 10f); Pasar(Ia.Persigue); } } break;
                case Ia.Persigue:
                    if (o == null || !Blanco(o) || Solo(o) < 4f || N.TEstado > 30f) { Irse(); break; } LoVeo = Dist(o) < 14f; Charla(6f);
                    if (IrA(o.Pos.XZ, Math.Max(3.6f, N.Ficha.Velocidad * 0.8f), 2.4f)) { mensajes = 0; caera = EsBot(o) && S.Azar.Prob(0.35f); Pasar(Ia.Conversa); N.TEstado = 2.4f; } break;
                case Ia.Conversa:
                    if (o == null || !Blanco(o) || Dist(o) > 9f) { Irse(); break; } Mirar(o.Pos.XZ); Suave(o, "lento", 0.55f);
                    if (N.TEstado >= 2.5f)
                    {
                        N.TEstado = 0f; if (caera && mensajes == 2) { Contestar(o); break; } if (mensajes >= 3) { EnVisto(o); break; }
                        S.Decir(N, Msj[mensajes], 14f); S.Sonido("mensaje", o.Pos, 1f, 12f); if (o.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Telefono, A = o.Id, Txt = "whatsapp|La Ex|" + Msj[mensajes], Para = o.Jugador }); mensajes++;
                    }
                    break;
                case Ia.Huye:
                    { Monito c = G.MasCerca(Yo, 1.7f); if (c != null && N.TEstado > 1f) { Di("Ya, toma. Ni era tan bueno."); Soltar(); Irse(); break; } Monito p = G.MasCerca(Yo, 40f); Huir(p != null ? p.Pos.XZ : N.Casa, N.Ficha.Velocidad); N.Marcar(Marca.Brillo, true); if (duena == null || !G.SinPoder(duena)) { duena = null; Irse(); } break; }
                case Ia.Espera: if (N.TEstado > 2f) N.Borrar = true; break;
                default: Irse(); break;
            }
        }
        void Contestar(Monito m) { if (!En(Ia.Conversa) || m.Id != N.Objetivo) return; UnaVez(Hecho.Ex, m); duena = m; G.QuitarPoder(m, 45f, N); S.Toast(m, "Contestaste. Se llevó tu poder: ¡tócala!", 2); S.DecirUna(N, N.Ficha.FrasesAtaque); Pasar(Ia.Huye); }
        void EnVisto(Monito m) { UnaVez(Hecho.Ex, m); m.Recarga = 0f; m.Poner("rapido", 20f, 1.1f); S.Toast(m, "La dejaste en visto: poder listo", 1); S.DecirUna(N, N.Ficha.FrasesDerrota); S.Visual("humo", N.Pos, 1f, N.Id); Pasar(Ia.Espera); }
        public override void AlPoder(Monito m) { Contestar(m); }
        protected override void Soltar() { if (duena != null) { G.DevolverPoder(duena, false); duena = null; } N.Marcar(Marca.Brillo, false); }
        protected override void Retomar() { Pasar(duena != null ? Ia.Huye : Ia.Patrulla); }
        public override void AlSalir() { base.AlSalir(); if (duena != null) G.DevolverPoder(duena, false); }
    }

    /// <summary>Te pide la toma. En vivo tu poder es 50% mas grande, pero le cuenta a todas donde estas. A los 100 seguidores recarga a todo el grupo. Arruinarle la toma cuesta el poder.</summary>
    public sealed class ConductaInfluencer : ConductaMina
    {
        const string Encuadra = "encuadra", EnVivo = "en_vivo", Edita = "edita"; float fuera, fome, baile; int fotos;
        protected override void Iniciar()
        {
            base.Iniciar(); Ofrecer("foto", 2f, 1.5f, m => En(Ia.Patrulla) || En(Edita) ? "Sacarle una foto" : null, m => { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "flash", Pos = N.Pos, N = 1f, A = N.Id, Para = -1, Radio = 40 }); if (fotos++ < 3) Suma(5); Di("No, otra. Otra. Esa no."); });
        }
        protected override void Pensar()
        {
            Monito o = ObjM; if (baile > 0f) baile -= dt;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(2.5f, 16f); Charla(); if (Toca(15) && N.TEstado > 3f) { o = Elegir(N.Ficha.Vision); if (o != null) { N.Objetivo = o.Id; Di("Oye, ¿sales en mi historia?"); Pasar(Encuadra); } } break;
                case Encuadra: if (o == null || !Blanco(o)) { Pasar(Ia.Patrulla); break; } Seguir(o); if (N.TEstado > 2f) { fuera = fome = 0f; S.Decir(N, "¡Estamos en vivo!"); G.Prestar(o, o.Ficha, 16f, 1.5f, -G.NuevoGrupo()); S.Toast(o, "En vivo: tu poder es 50% más grande, pero todas saben dónde estás", 0); Pasar(EnVivo); } break;
                case EnVivo:
                    if (o == null || !Blanco(o) || N.TEstado > 15f || fuera > 3f) { Cortar(); break; } Seguir(o); N.Marcar(Marca.Brillo, true); float d = Dist(o); fuera = d > 10f || !Ve(o, 11f, 0.6f) ? fuera + dt : 0f; if (Toca(60)) G.Sapear(o, 45f);
                    fome += dt; if (o.Mov.Estado == Estado.Flop && baile <= 0f) { baile = 4f; Suma(25); fome = 0f; } if (o.Vel.XZ.Largo < 0.2f && fome > 10f) { fome = 0f; Suma(-5); Di("Fome"); }
                    Npc e = Toca(30) ? G.HostilCerca(o.Pos.XZ, 12f, N) : null; if (e != null) { if (e.Ficha.Clase == "jefa" && baile <= 0f) { baile = 8f; Suma(40); } else if (V2.Punto(Mate.Dir(o.Rumbo), e.Pos.XZ - o.Pos.XZ) < 0f) S.Toast(o, "Comentarios: \"DETRÁS\" \"wn date vuelta\"", 2); }
                    break;
                case Edita: Charla(6f); if (N.TEstado > 20f) Pasar(Ia.Patrulla); break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        void Seguir(Monito o) { Mirar(o.Pos.XZ); float d = Dist(o); if (d > 6.5f) { LoVeo = true; IrA(o.Pos.XZ, N.Ficha.Velocidad, 6f); } else if (d < 3.5f) { Dir = (Yo - o.Pos.XZ).Normal; Vel = 2.5f; } }
        void Cortar() { Monito o = ObjM; if (o != null) G.Deshacer(o); N.Marcar(Marca.Brillo, false); N.Objetivo = 0; Pasar(Edita); }
        void Suma(int n)
        {
            int antes = G.Seguidores; G.Seguidores = Math.Max(0, G.Seguidores + n); S.Decir(N, G.Seguidores + " seguidores", 25f); if (antes >= 100 || G.Seguidores < 100) return;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.EnPie && Dist(m) < 12f) { m.Recarga = 0f; S.Toast(m, "¡Se verificó! Poder recargado para todos", 1); } } S.Visual("confeti", N.Pos, 4f, N.Id); S.Sonido("victoria", N.Pos); Cortar(); Irse();
        }
        public override void AlPoder(Monito m) { if (En(EnVivo) && m.Id == N.Objetivo) { Suma(15); fome = 0f; } }
        /// <summary>Funa: flash y contenido no disponible.</summary>
        public override void AlGolpe(Monito m) { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "flash", Pos = N.Pos, N = 2.5f, A = m.Id, Para = -1, Radio = 40 }); if (En(EnVivo) || En(Encuadra)) Cortar(); G.QuitarPoder(m, 30f, N); S.Toast(m, "Funado: contenido no disponible 30 s", 2); G.Seguidores = Math.Max(0, G.Seguidores - 20); base.AlGolpe(m); }
        public override void AlSalir() { base.AlSalir(); if (En(EnVivo)) { Monito o = ObjM; if (o != null) G.Deshacer(o); } }
    }

    /// <summary>Espera junto a su puerta con luz rosada. Presta el sofá al que ya puede dormir y anda con harto sueño o sin llaves, y despierta de un beso al que le lleven a caballito. De las dos maneras, sífilis.</summary>
    public sealed class ConductaPocha : ConductaMina
    {
        float llamo;
        protected override void Iniciar()
        {
            Pasar(Ia.Espera);
            Ofrecer("sofa", 2.8f, 1.2f, m => m.Cargando == 0 && Necesita(m) ? "Aceptarle el sofá" : null, Hospedar);
            Ofrecer("beso", 3f, 2f, m => m.Cargando != 0 ? "\"Déjenmelo a mí\": un beso para despertarlo" : null, m =>
            { Monito a = S.Buscar(m.Cargando) as Monito; if (a == null || !S.Espabilar(a, m, "beso", a.VidaMax)) return; S.Visual("corazones", a.Pos, 2f, a.Id); Di("¡MUA!"); S.Toast(a, "Te despertó un beso. Algo te pica", 2); S.Aviso("pegar_peste", a, "sifilis"); }, 2);
        }
        bool Necesita(Monito m) { return S.PuedeDormir(m) && (m.Sueno > 72f || !m.ConLlaves); }
        void Hospedar(Monito m) { Di("Pasa, si el sofá se hace cama"); S.Aviso("invita_noche", m, "vieja"); }
        protected override bool Sirve(Monito m) { return (m.Sueno > 60f || !m.ConLlaves) && Solo(m) > 8f; }
        protected override void Pensar()
        {
            llamo -= dt; if (V2.Dist2(Yo, N.Casa) > 2f) IrA(N.Casa, N.Ficha.Velocidad, 1f); if (Toca(45)) S.Visual("luz", N.Pos, 4f, N.Id);
            if (Toca(12)) { Monito o = Elegir(N.Ficha.Vision); if (o != null) { Mirar(o.Pos.XZ, 60f); if (llamo <= 0f) { llamo = 20f; Frase(N.Ficha.FrasesAtaque, 4f); } } else Charla(9f); }
            if (Toca(30)) { Monito r = G.MasCerca(Yo, 6f); if (r != null && EsBot(r) && r.Cargando == 0 && r.Sueno > 84f && S.PuedeDormir(r) && S.Azar.Prob(0.3f)) Hospedar(r); }
        }
    }

    /// <summary>Tres pulseras en toda la run: el poder recarga al doble por 60 s, pero hay que pegarle tres flyers a otros (con empujones).</summary>
    public sealed class ConductaPromotora : ConductaMina
    {
        const string Oferta = "oferta"; int cupos = 3;
        protected override bool Sirve(Monito m) { return !m.Tiene("embajador") && !YaPaso(Hecho.Promotora, m); }
        protected override void Iniciar()
        {
            base.Iniciar(); Ofrecer("pulsera", 2.6f, 0.6f, m => cupos > 0 && En(Oferta) && !m.Tiene("embajador") ? "Aceptar la pulsera de embajador" : null, m =>
            { cupos--; UnaVez(Hecho.Promotora, m); G.Embajador(m, 60f, 3); S.Toast(m, "Poder al doble de rápido. Pega 3 flyers a empujones en 60 s", 1); S.Sonido("poder", m.Pos); Di(cupos == 0 ? "Esos eran los últimos, ahora sí" : "¡Quedan " + cupos + "! Decía uno, pero quedan " + cupos); Pasar(Ia.Espera); });
        }
        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(2.8f, 14f); Charla(9f); if (cupos > 0 && Toca(12) && N.TEstado > 2f) { o = Elegir(N.Ficha.Vision); if (o != null) { N.Objetivo = o.Id; Pasar(Ia.Persigue); } } break;
                case Ia.Persigue:
                    if (o == null || !Blanco(o) || N.TEstado > 8f) { Pasar(Ia.Espera); break; } LoVeo = true; Charla(4f); if (!IrA(o.Pos.XZ, N.Ficha.Velocidad, 2f)) break;
                    UnaVez(Hecho.Promotora, o); if (S.Azar.Prob(0.25f)) { Di("Mmm... no calzas con el perfil"); Pasar(Ia.Espera); } else { Di("Te escribo personalmente: ¿pulsera?"); Pasar(Oferta); } break;
                case Oferta: if (o != null) { Mirar(o.Pos.XZ); if (EsBot(o) && N.TEstado > 1.5f && N.TEstado < 1.55f && S.Azar.Prob(0.4f)) { cupos--; G.Embajador(o, 60f, 1); } } if (N.TEstado > 5f) { Di("Bueno, tú te lo pierdes"); Pasar(Ia.Espera); } break;
                case Ia.Espera: Pasear(2.8f, 14f); if (N.TEstado > 12f) Pasar(Ia.Patrulla); break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
    }

    /// <summary>Su parlante hace bailar: celeste corre, blanco sin poderes, morado lento que cura. Pedir un tema es cara o sello; si te samplea, el parlante se queda con tu poder 32 s.</summary>
    public sealed class ConductaDj : ConductaMina
    {
        const string Mezcla = "mezcla"; const float Zona = 14f; int tema; float tTema, tLugar, tDrop; Monito sampleado; readonly Dictionary<int, float> quietos = new Dictionary<int, float>();
        static readonly string[] Temas = { "Temón: ¡corran!", "Cero Reggaetón: sin poderes", "El Lento: abrácense" };
        public override float Peso { get { return 3f; } }
        protected override void Retomar() { Pasar(Mezcla); }
        protected override void Iniciar()
        {
            Pasar(Mezcla); tema = S.Azar.Entre(0, 3); Anunciar();
            Ofrecer("tema", 2.2f, 0f, m => En(Mezcla) && sampleado == null && !YaPaso(Hecho.Dj, m) ? "Pedirle un tema" : null, m =>
            {
                UnaVez(Hecho.Dj, m); S.Decir(m, "¿Me deja poner una canción, por favor?");
                if (S.Azar.Prob(0.5f)) { tema = 0; tTema = 0f; m.Recarga = 0f; S.Toast(m, "Cara: puso tu tema y te recargó el poder", 1); Anunciar(); } else Samplear(m);
            });
            Ofrecer("enchufe", 2.2f, 2f, m => En(Mezcla) && (sampleado != null || YaPaso(Hecho.Dj, m)) ? "Desenchufar el parlante" : null, m => { Di("¡Noooo, el parlante!"); Soltar(); Mudarse(); });
        }
        void Anunciar() { S.Sonido("cumbia", N.Pos, 1f, 40f); S.Decir(N, Temas[tema], 25f); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "tema", Pos = N.Pos, N = tema, A = N.Id, Para = -1, Radio = 60 }); }
        void Samplear(Monito m) { sampleado = m; tDrop = 0f; G.QuitarPoder(m, 32f, N); S.Toast(m, "Sello: te sampleó el poder. Desenchúfala o espera 32 s", 2); }
        void Mudarse() { N.Casa = N.Meta = S.Mundo.PuntoCalle(S.Azar, N.Casa, 40f, 80f); Pasar(Ia.Vuelve); }
        public override void AlPoder(Monito m) { if (En(Mezcla) && sampleado == null && Dist(m) < Zona && S.Azar.Prob(0.4f)) { Di("Ese me gustó. Ese me lo llevo."); Samplear(m); } }
        protected override void Soltar() { if (sampleado != null) { G.DevolverPoder(sampleado, true); sampleado = null; } }
        public override void AlSalir() { base.AlSalir(); Soltar(); }
        protected override void Pensar()
        {
            if (sampleado != null && !G.SinPoder(sampleado)) sampleado = null;
            if (!En(Mezcla)) { LoVeo = false; if (IrA(N.Casa, Math.Max(1.6f, N.Ficha.Velocidad), 1.5f) || N.TEstado > 60f) { tLugar = 0f; Pasar(Mezcla); Anunciar(); } if (Toca(60)) G.Ruido(Yo, 25f, N); return; }
            tTema += dt; tLugar += dt; if (tTema > 16f) { tTema = 0f; tema = (tema + 1) % 3; Anunciar(); if (tLugar > 90f) { Mudarse(); return; } }
            if (Toca(60)) { G.Ruido(Yo, 35f, N); S.Visual("notas", N.Pos, 2f, N.Id); }
            if (sampleado != null) { tDrop += dt; if (tDrop > 8f) { tDrop = 0f; S.Visual("onda", N.Pos, 9f, N.Id); S.Sonido("magia", N.Pos); for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Hostil && Dist(S.Npcs[i]) < 9f) S.Aturdir(S.Npcs[i], 1.5f); } }
            if (!Toca(4)) return;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || Dist(m) > Zona) continue;
                if (tema == 0) Suave(m, "rapido", 1.2f); else if (tema == 2) { Suave(m, "lento", 0.5f); if (Toca(32)) S.Curar(m, 3.2f); } else if (m.Recarga < 1f && !G.SinPoder(m)) m.Recarga = 1f;
                float q; quietos.TryGetValue(m.Id, out q); q = m.Vel.XZ.Largo2 < 0.1f && tema != 1 ? q + dt * 4f : 0f; if (q > 2.5f) { q = -6f; S.Emitir(new Evento { Tipo = TipoEvento.Baile, A = m.Id, N = tema, Para = -1, Radio = 60 }); m.Mov.Pila = Reglas.PilaMax; } quietos[m.Id] = q;
            }
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Hostil && Dist(n) < Zona) { if (tema == 1) Suave(n, "rapido", 1.15f); else Suave(n, "lento", tema == 0 ? 0.6f : 0.5f); } }
        }
    }

    /// <summary>Una mesa que nunca esta donde la dejaste. Pagas un item, eliges una de tres cartas (parandote a la izquierda, al medio o a la derecha) y tu poder se cambia con el de otro por 60 s.</summary>
    public sealed class ConductaBruja : ConductaMina
    {
        const string Lee = "lee"; int mudanzas; float sola; readonly int[] cartas = { 0, 1, 2 }; Monito cliente; static bool EnJuego(Monito m) { return m.Vivo && !m.Llego; }
        public override bool Mueble { get { return true; } }
        protected override void Iniciar()
        {
            Pasar(Ia.Espera);
            Ofrecer("tarot", 2.4f, 1f, m => En(Ia.Espera) && !YaPaso(Hecho.Tarot, m) ? "Sentarse a que te lean las cartas (un item o una luca)" : null, m =>
            { UnaVez(Hecho.Tarot, m); bool pago = false; for (int i = 0; i < m.Items.Length && !pago; i++) if (!string.IsNullOrEmpty(m.Items[i]) && !Cosas.Personal(m.Items[i])) pago = S.Quitar(m, m.Items[i]); if (!pago && !S.Pagar(m, 1)) Di("Me lo pagas en otra vida"); cliente = m; S.Azar.Barajar(cartas); Di("Elige una. Todo estaba planeado."); S.Visual("magia", N.Pos, 1.5f, N.Id); Pasar(Lee); });
            Ofrecer("carta", 2.8f, 0f, m => En(Lee) && m == cliente && N.TEstado > 0.3f ? Lado(m) == 0 ? "Carta de la izquierda" : Lado(m) == 1 ? "Carta del medio" : "Carta de la derecha" : null, m => Destino(cartas[Lado(m)]), 2);
        }
        int Lado(Monito m) { float l = V2.Punto(m.Pos.XZ - Yo, Mate.Dir(N.Mov.Rumbo).Derecha); return l > 0.5f ? 0 : l < -0.5f ? 2 : 1; }
        protected override void Pensar()
        {
            if (En(Lee))
            {
                if (cliente == null || !cliente.EnPie || Dist(cliente) > 3.4f) { if (cliente != null) { S.Toast(cliente, "Mala cuea: te paraste a la mitad", 2); S.Flop(cliente, new V3(0, 3, 0), 1f); cliente.Poner("lento", 12f, 0.85f); S.Visual("humo", cliente.Pos, 1f, cliente.Id); } cliente = null; Pasar(Ia.Espera); return; }
                if (N.TEstado > 7f) Destino(cartas[S.Azar.Entre(0, 3)]); return;
            }
            Monito c = Toca(10) ? G.MasCerca(Yo, 9f) : null; if (c != null) { Mirar(c.Pos.XZ, 40f); Frase(N.Ficha.Frases, 9f); }
            if (Toca(15)) sola = G.LaMiran(N.Mov.Pos, 50f, 1f) || G.MasCerca(Yo, 14f) != null ? 0f : sola + dt * 15f;
            if (sola > 30f && mudanzas < 4) { sola = 0f; Monito m = G.MasCerca(Yo, 400f); if (m == null) return; V2 v = m.Mov.Vel.XZ; V2 p = S.Mundo.PuntoCalle(S.Azar, m.Pos.XZ + (v.Largo2 > 1f ? v.Normal : Mate.Dir(m.Mov.Rumbo)) * 34f, 0f, 10f); if (G.LaMiran(p.Con(m.Pos.Y), 32f)) return; mudanzas++; N.Casa = p; S.Mandar(N, p); }
        }
        /// <summary>0 el Espejo: con el mas cercano. 1 el Botado: con un caido o muerto. 2 el Cuarto Rey: todos pasan el suyo al de la derecha.</summary>
        void Destino(int carta)
        {
            Monito m = cliente; cliente = null; Pasar(Ia.Espera); if (m == null) return; S.Sonido("magia", N.Pos); int g = G.NuevoGrupo(); Monito o = null;
            if (carta == 2 && !G.Anotar(Hecho.CuartoRey, 0)) carta = 0;
            if (carta == 2)
            {
                List<Monito> l = new List<Monito>(); for (int i = 0; i < S.Monitos.Count; i++) if (EnJuego(S.Monitos[i])) { G.Deshacer(S.Monitos[i]); l.Add(S.Monitos[i]); } FichaJugable[] f = new FichaJugable[l.Count]; for (int i = 0; i < f.Length; i++) f[i] = l[i].Ficha;
                for (int i = 0; i < f.Length; i++) { G.Prestar(l[i], f[(i + 1) % f.Length], 60f, 1f, g); l[i].Recarga = 0f; } S.Toast(-1, "El Cuarto Rey: todos cambiaron de poder por 60 s", 0); S.Sonido("trueno", N.Pos, 1f, 200f); return;
            }
            if (carta == 1) for (int i = 0; i < S.Monitos.Count; i++) if (!S.Monitos[i].EnPie && !S.Monitos[i].Llego && S.Monitos[i] != m) { o = S.Monitos[i]; break; }
            if (o == null) { float md = 1e9f; for (int i = 0; i < S.Monitos.Count; i++) { Monito x = S.Monitos[i]; if (x != m && EnJuego(x) && V3.Dist(x.Pos, m.Pos) < md) { md = V3.Dist(x.Pos, m.Pos); o = x; } } }
            if (o == null) { S.Toast(m, "No hay con quién cambiar. Quédate con lo tuyo, y cargado", 1); m.Recarga = 0f; return; }
            G.Deshacer(m); G.Deshacer(o); FichaJugable a = m.Ficha, b = o.Ficha; G.Prestar(m, b, 60f, 1f, g); m.Recarga = 0f; S.Toast(m, "Ahora tienes el poder de " + b.Nombre + " por 60 s", 1);
            if (o.Vivo) { G.Prestar(o, a, 60f, 1f, g); o.Recarga = 0f; S.Toast(o, m.Ficha.Nombre + " te cambió el poder por 60 s", 0); }
            Npc e = G.HostilCerca(Yo, 150f); if (e != null && m.Jugador >= 0) { e.Poner("marcada", 6f); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "flecha", Pos = e.Pos, N = 6f, A = m.Id, Para = m.Jugador }); }
        }
    }

    /// <summary>Se desliza en zigzag y te cobra la vaquita: 6 lucas entre todos los que se anoten, menos una por cada amigo. Sin plata, o si no te cree el "manana te transfiero", te embarga el poder 40 s.</summary>
    public sealed class ConductaCobra : ConductaMina
    {
        const string Vaquita = "vaquita"; const int Total = 6; int interes, vueltas; readonly List<Monito> lista = new List<Monito>(); int volverA;
        protected override bool Sirve(Monito m) { return volverA != 0 ? m.Id == volverA : !YaPaso(Hecho.Cobra, m); }
        protected override void Iniciar()
        {
            base.Iniciar();
            Ofrecer("anotarse", 6f, 0f, m => En(Vaquita) && !lista.Contains(m) ? "Anotarse en la vaquita" : null, m => { lista.Add(m); S.Decir(m, "Ya, yo pongo"); }, 1);
            Ofrecer("transfiero", 6f, 0.6f, m => En(Vaquita) && m.Id == N.Objetivo ? "\"Mañana te transfiero\"" : null, Excusa, 1);
        }
        int Cuanto { get { return Math.Max(2, Total + interes - Math.Max(0, lista.Count - 1)); } }
        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(2.2f, 12f); Charla(10f); if (Toca(12) && N.TEstado > 1f) { o = Elegir(volverA != 0 ? 60f : N.Ficha.Vision); if (o != null) { N.Objetivo = o.Id; Pasar(Ia.Persigue); } } break;
                case Ia.Persigue:
                    if (o == null || !Blanco(o)) { Pasar(Ia.Patrulla); break; } LoVeo = Dist(o) < 14f; if (o.Tiene("invisible") || N.TEstado > 12f) { Di("Igual queda anotado"); N.Objetivo = 0; Pasar(Ia.Patrulla); N.TEstado = -8f; break; }
                    Charla(5f); if (IrA(o.Pos.XZ, volverA != 0 ? 6.1f : N.Ficha.Velocidad, 2.1f)) { UnaVez(Hecho.Cobra, o); lista.Clear(); lista.Add(o); S.Decir(N, "Son " + (Total + interes) + " lucas. ¿Quién se anota?"); S.Sonido("plata", N.Pos); Pasar(Vaquita); break; }
                    if (Dist(o) > 4f) { V2 l = Dir.Derecha * (Mate.Sen(N.TEstado * 5f) * 0.9f); Dir = (Dir + l).Normal; } break;
                case Vaquita:
                    if (o == null || !Blanco(o)) { Pasar(Ia.Patrulla); break; } Mirar(o.Pos.XZ); if (Dist(o) > 12f) { Di("¡Se arrancó! Anotado con interés."); Embargar(o); break; }
                    if (Toca(30)) for (int i = 0; i < S.Monitos.Count; i++) { Monito b = S.Monitos[i]; if (EsBot(b) && b.EnPie && !lista.Contains(b) && Dist(b) < 8f && S.Azar.Prob(0.12f)) { lista.Add(b); S.Decir(b, "Ya, pongo yo también"); } }
                    if (N.TEstado > 9f) Cobrar(o); break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        void Cobrar(Monito o)
        {
            int falta = Cuanto, hay = 0; for (int i = 0; i < lista.Count; i++) hay += lista[i].Plata; if (hay < falta) { S.DecirUna(N, N.Ficha.FrasesAtaque); Embargar(o); return; }
            for (int k = 0; falta > 0; k = (k + 1) % lista.Count) if (lista[k].Plata > 0 && S.Pagar(lista[k], 1)) falta--;          // de a una luca cada uno
            float cura = lista.Count >= 3 ? 30f : 15f; for (int i = 0; i < lista.Count; i++) { Monito m = lista[i]; if (!m.EnPie) continue; m.Recarga = 0f; S.Curar(m, cura); S.Toast(m, "Vaquita completa (" + Cuanto + " lucas): poder listo", 1); }
            S.Sonido("compra", N.Pos); S.Visual("billetes", N.Pos, 2f, N.Id); S.DecirUna(N, N.Ficha.FrasesDerrota); Irse();
        }
        void Embargar(Monito o) { G.QuitarPoder(o, 40f, N); S.Toast(o, "Poder embargado 40 s por no pagar", 2); S.Visual("billetes", o.Pos, 1f, o.Id); Irse(); }
        void Excusa(Monito m)
        {
            if (!S.Azar.Prob(0.5f + 0.05f * (Labia(m) - 3)) || vueltas >= 2) { Di("¿Mañana? Mañana es hoy."); Embargar(m); return; }
            Di("Ya... mañana. Lo anoto."); vueltas++; interes += 2; volverA = m.Id; N.Objetivo = 0; Pasar(Ia.Patrulla); N.TEstado = -30f; N.Casa = S.Mundo.PuntoCalle(S.Azar, Yo, 15f, 30f);
        }
    }

    /// <summary>¿Y si seguimos en mi casa? Invita a quien anda solo o a mal traer. Decir que si avisa "invita_noche": la noche entera la maneja el modulo de los lugares.</summary>
    public sealed class ConductaAfter : ConductaMina
    {
        const string Acompana = "acompana", Invita = "invita"; int noes;
        protected override bool Sirve(Monito m) { return (m.Vida < 60f || Solo(m) > 12f) && !YaPaso(Hecho.After, m); }
        protected override void Iniciar()
        {
            base.Iniciar(); Ofrecer("after", 2.6f, 1.5f, m => En(Invita) && m.Id == N.Objetivo ? "Ir al after en su casa" : null, m =>
            {
                if (G.HostilCerca(m.Pos.XZ, 8f) != null) { Di("Arregla eso primero"); return; } if (UltimoEnPie(m)) { Di("No, anda a cuidar tu casa. Eres el último."); Irse(); return; }
                Aceptar(m);
            }, 2);
        }
        void Aceptar(Monito m) { UnaVez(Hecho.After, m); S.Visual("corazones", m.Pos, 1.5f, m.Id); S.Aviso("invita_noche", m, N.Id.ToString()); N.Borrar = true; }
        bool UltimoEnPie(Monito m) { for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o.EnPie) return false; } return true; }
        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(2f, 14f); Charla(); if (Toca(15) && N.TEstado > 2f) { o = Elegir(N.Ficha.Vision + 4f); if (o != null) { N.Objetivo = o.Id; noes = 0; Pasar(Acompana); } } break;
                case Acompana: if (Perdio(o)) break; LoVeo = true; IrA(o.Pos.XZ, Math.Max(3.6f, N.Ficha.Velocidad), 1.8f); Charla(3f); if (Dist(o) > 3f) N.TEstado = Math.Max(0f, N.TEstado - dt * 1.2f); sinPillar = Dist(o) > 3f ? sinPillar + dt : 0f; if (sinPillar > 12f) { Pasar(Ia.Patrulla); N.TEstado = -20f; sinPillar = 0f; } else if (N.TEstado > 4f) { Di(noes == 0 ? "¿Y si seguimos en mi casa?" : "Ya, pero una y nos vamos"); Pasar(Invita); } break;
                case Invita: if (Perdio(o)) break; Mirar(o.Pos.XZ); if (EsBot(o) || N.TEstado > 8f || Dist(o) > 5f) { if (EsBot(o) && !UltimoEnPie(o) && S.PuedeDormir(o) && o.Sueno > 30f && S.Azar.Prob(0.45f)) { Aceptar(o); break; } if (++noes >= 2 || EsBot(o)) { UnaVez(Hecho.After, o); S.DecirUna(N, N.Ficha.FrasesDerrota); Irse(); } else Pasar(Acompana); } break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        float sinPillar;
        bool Perdio(Monito o) { if (o != null && Blanco(o)) return false; N.Objetivo = 0; Pasar(Ia.Patrulla); return true; }
    }
}
