using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Gente de local: se queda en su puesto, te sigue con la mirada y conversa. Lo que vende lo maneja el modulo de los lugares.</summary>
    public class ConductaFija : Conducta
    {
        public override float Peso { get { return 6f; } }
        protected override void Iniciar() { Pasar(Ia.Espera); }
        protected override void Retomar() { Pasar(Ia.Espera); }
        protected override void Pensar() { LoVeo = false; if (V2.Dist2(Yo, N.Casa) > 3f) { IrA(N.Casa, 2f, 1f); return; } Atender(); }
        protected void Atender() { Monito c = Toca(4) ? G.MasCerca(Yo, Math.Max(6f, N.Ficha.Vision)) : null; if (c != null) { Mirar(c.Pos.XZ, 20f); Charla(11f); } }
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); if (N.Ficha.FrasesAtaque.Count > 0) { N.TFrase = 0f; Frase(N.Ficha.FrasesAtaque, 4f); } }
        /// <summary>Cobra de lo que lleva encima; si no alcanza avisa y da false.</summary>
        protected bool Cobra(Monito m, int lucas) { if (S.Pagar(m, lucas)) { S.Sonido("compra", N.Pos, 0.8f, 20f); return true; } S.Toast(m, "No te alcanza: " + (lucas == 1 ? "es una luca" : "son " + lucas + " lucas"), 2); return false; }
    }

    /// <summary>La ultima, y la jugamos al cachipun: 45% te la llevas gratis; si pierdes pagas 2 lucas.</summary>
    public sealed class ConductaBartender : ConductaFija
    {
        readonly Dictionary<int, int> rachas = new Dictionary<int, int>(); float cerrada;
        protected override void Iniciar()
        {
            base.Iniciar(); OfrecerEn(N.Pos + (Mate.Dir(N.Mov.Rumbo).Derecha * 1.9f).Con(0f), "cachipun_bar", 1.7f, 0.8f, m => cerrada <= 0f ? "Jugarse una piscola al cachipún" : null, m =>
            {
                int r; rachas.TryGetValue(m.Id, out r); if (S.Azar.Prob(0.45f)) { Di("Tijera... ya, toma. Setenta treinta."); S.Dar(m, "piscola"); S.Toast(m, "Le ganaste al bartender", 1); if (++r >= 3) { r = 0; cerrada = 90f; Di("Cerré la barra. Por culpa de este."); } }
                else { r = 0; if (Cobra(m, 2)) { Di("Papel. Son dos lucas, y ahí va la tuya igual."); S.Dar(m, "piscola"); } else Di("Papel. Lava ese vaso y quedamos a mano."); } rachas[m.Id] = r;
            });
        }
        protected override void Pensar() { if (cerrada > 0f) cerrada -= dt; base.Pensar(); }
    }

    /// <summary>Ladra a 30 m a la redonda si corres; quieto y carino, o comida, y se hace tu amigo: avisa cuando viene alguien por la espalda.</summary>
    public sealed class ConductaQuiltro : Conducta
    {
        const string Olfatea = "olfatea", Ladra = "ladra", Amigo = "amigo", Arranca = "arranca"; float quieto, amistad, bravo; string botin = "";
        static readonly string[] Comidas = { "completo", "hamburguesa", "papas", "pan_con_queso", "empanada", "helado" };
        static string ComidaDe(Monito m) { for (int i = 0; i < Comidas.Length; i++) if (m.TieneItem(Comidas[i])) return Comidas[i]; return null; }
        protected override bool LeGusta(Objeto o) { if (o.Tipo == TipoObjeto.Queso || o.Tipo == TipoObjeto.Torta || o.Tipo == TipoObjeto.Helado) return true; if (o.Tipo != TipoObjeto.Item) return false; for (int i = 0; i < Comidas.Length; i++) if (o.Item == Comidas[i]) return true; return false; }
        protected override void AlComer(Objeto o) { o.Borrar = true; }
        protected override void Iniciar()
        {
            N.Radio = 0.3f; Pasar(Ia.Patrulla);
            Ofrecer("perro", 2.2f, 1.5f, m => En(Amigo) || En(Arranca) ? null : ComidaDe(m) != null ? "Darle comida al quiltro" : "Hacerle cariño", m => { string c = ComidaDe(m); if (c != null) S.Quitar(m, c); Hacerse(m, c == null ? 45f : c == "papas" ? 60f : 90f); }, 1);
        }
        void Hacerse(Monito m, float t) { amistad = t; N.Objetivo = m.Id; N.Dueno = m.Id; S.Visual("corazones", N.Pos, 1f, N.Id); S.Decir(N, "¡Guau! (feliz)"); S.Toast(m, "Tienes perro: avisa si viene alguien por atrás", 1); Pasar(Amigo); }
        public override void AlGolpe(Monito m) { S.Decir(N, "¡Caín, caín!"); bravo = 60f; MiedoA = m.Pos.XZ; N.Poner("susto", 4f); N.Dueno = 0; Pasar(Ia.Patrulla); }
        protected override void Retomar() { Pasar(N.Dueno != 0 ? Amigo : Ia.Patrulla); }
        void Guau(float radio) { S.Sonido("perro", N.Pos, 1f, 45f); S.Decir(N, "¡Guau!", 20f); if (radio > 0f) G.Ruido(Yo, radio, N); }

        protected override void Pensar()
        {
            Monito o = ObjM; if (bravo > 0f) bravo -= dt;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(2f, 20f); if (Toca(10) && N.TEstado > 3f) { o = G.MasCerca(Yo, N.Ficha.Vision); if (o != null) { N.Objetivo = o.Id; quieto = 0f; Pasar(Olfatea); } } break;
                case Olfatea:
                    if (o == null || !Blanco(o) || Dist(o) > 24f) { Pasar(Ia.Patrulla); break; } bool q = o.Mov.Vel.XZ.Largo < 0.5f; quieto = q ? quieto + dt : 0f; LoVeo = true;
                    if (ComidaDe(o) != null && bravo <= 0f) { if (IrA(o.Pos.XZ, 4.5f, 1.2f) && N.TEstado > 4.5f && o.TUsando <= 0f) Robar(o); break; }
                    IrA(o.Pos.XZ, 3.4f, q ? 1.6f : 4f); if (o.Mov.Vel.XZ.Largo > 5f || N.TEstado > 5f && quieto < 0.5f) Pasar(Ladra); else if (quieto > 4f) { N.Espera = 6f; Pasar(Ia.Patrulla); N.TEstado = -20f; } break;
                case Ladra:
                    if (o == null || !Blanco(o) || N.TEstado > 12f) { Pasar(Ia.Patrulla); N.TEstado = -12f; break; } LoVeo = Dist(o) < 14f; if (Dist(o) > 3f) IrA(o.Pos.XZ, N.Ficha.Velocidad, 2.6f); else Mirar(o.Pos.XZ);
                    N.Extra = 1; if (N.TEstado > 1f && Toca(45)) Guau(30f); quieto = o.Mov.Vel.XZ.Largo < 0.5f ? quieto + dt : 0f; if (quieto > 3f) { Pasar(Ia.Patrulla); N.TEstado = -15f; } break;
                case Arranca:
                    { Monito p = G.MasCerca(Yo, 30f); Huir(p != null ? p.Pos.XZ : N.Casa, N.Ficha.Velocidad); if (N.TEstado > 8f) { if (botin != "") { S.CrearObjeto(TipoObjeto.Item, N.Pos, 120f, 0, botin); botin = ""; } Pasar(Ia.Patrulla); N.TEstado = -10f; } break; }
                case Amigo:
                    amistad -= dt; if (o == null || !o.Vivo || o.Llego || amistad <= 0f) { S.CrearObjeto(TipoObjeto.Item, N.Pos, 90f, 0, S.Azar.Prob(0.5f) ? "curita" : "bebida"); Guau(0f); N.Dueno = 0; Pasar(Ia.Patrulla); N.TEstado = -40f; break; }
                    LoVeo = Dist(o) < 14f; IrA(o.Pos.XZ, 6.8f, 2f); if (Toca(30)) { Npc e = G.HostilCerca(o.Pos.XZ, 20f, N); if (e != null && V2.Punto(Mate.Dir(o.Rumbo), e.Mov.Pos.XZ - o.Pos.XZ) < 0f && N.TFrase <= 0f) { Guau(0f); N.TFrase = 5f; S.Toast(o, "Tu perro gruñe: atrás tuyo", 2); } } break;
                default: Retomar(); break;
            }
        }
        void Robar(Monito o) { string c = ComidaDe(o); if (c == null) return; S.Quitar(o, c); botin = c == "helado" ? "" : c; S.Toast(o, "El quiltro se llevó tu comida", 2); Guau(12f); Pasar(Arranca); }
    }

    /// <summary>El celular se arranco solo. Te mete a un grupo y manda veinte mensajes: vibras y te escuchan. Aprieta "salir del grupo", quedate quieto 2 s, o pegale hasta que grite.</summary>
    public sealed class ConductaChoma : Conducta
    {
        const string Escribe = "escribe", Spam = "spam"; int tandas; readonly List<Monito> metidos = new List<Monito>(); float quieto; int golpes;
        static readonly string[] Grupos = { "SPA (revivió)", "Cumple sorpresa 2021", "Asado sábado????", "Vaquita final FINAL", "Grupo sin el Choma", "Hielo" };
        protected override void Iniciar()
        { Pasar(Ia.Patrulla); Ofrecer("salir_grupo", 13f, 0.8f, m => En(Spam) && metidos.Contains(m) ? "SALIR DEL GRUPO" : null, m => { metidos.Remove(m); m.Recarga = Math.Max(0f, m.Recarga - 15f); S.Toast(m, "Aprovechaste de hacer limpieza: −15 s de recarga", 1); }, -2); }
        public override void AlGolpe(Monito m)
        {
            N.Sacar("encantada"); if (++golpes < 2) { Di("Yo no apreté nada"); S.Aturdir(N, 0.8f); return; }
            Di("¡AAAAAAAAAAH!"); S.Sonido("grito", N.Pos, 1f, 60f); S.Visual("onda", N.Pos, 6f, N.Id); for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i] != N && Dist(S.Npcs[i]) < 6f) S.Aturdir(S.Npcs[i], 1.2f); S.CrearObjeto(TipoObjeto.Item, N.Pos, 120f, 0, "petardo"); N.Borrar = true;
        }
        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(1.5f, 16f); Charla(9f); if (tandas < 3 && N.TEstado > 3f && Toca(12)) { o = G.MasCerca(Yo, N.Ficha.Vision); if (o != null) { N.Objetivo = o.Id; Di("escribiendo..."); Pasar(Escribe); } } break;
                case Escribe: if (o != null) { if (Dist(o) > 6f) { LoVeo = true; IrA(o.Pos.XZ, N.Ficha.Velocidad, 5f); } else Mirar(o.Pos.XZ); } if (N.TEstado > 2f) Juntar(); break;
                case Spam:
                    if (o != null) Mirar(o.Pos.XZ); if (N.TEstado > 10f || metidos.Count == 0) { metidos.Clear(); Pasar(Ia.Huye); break; }
                    for (int i = metidos.Count - 1; i >= 0; i--)
                    {
                        Monito m = metidos[i]; if (!m.EnPie) { metidos.RemoveAt(i); continue; } if ((S.Tick + m.Id) % 60 == 0) { S.Sonido("celular", m.Pos, 0.8f, 18f); G.Ruido(m.Pos.XZ, 18f, m); if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Telefono, A = m.Id, Txt = "spam|" + Grupos[tandas % Grupos.Length] + "|" + S.Azar.Uno(N.Ficha.Frases), Para = m.Jugador }); }
                        if (EsQuieto(m) && Toca(15)) { quieto += dt * 15f; if (quieto > 2f) { quieto = 0f; metidos.RemoveAt(i); S.Toast(m, "Modo avión", 1); } }
                    }
                    break;
                case Ia.Huye: Huir(o != null ? o.Pos.XZ : N.Casa, N.Ficha.Velocidad); if (N.TEstado > 9f) { N.Casa = Yo; if (tandas >= 3) Irse(); else { Pasar(Ia.Patrulla); N.TEstado = -20f; } } break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        static bool EsQuieto(Monito m) { return m.Mov.Vel.XZ.Largo2 < 0.1f && m.Mov.Estado == Estado.DePie; }
        void Juntar()
        {
            metidos.Clear(); for (int i = 0; i < S.Monitos.Count && metidos.Count < 4; i++) if (Blanco(S.Monitos[i]) && Dist(S.Monitos[i]) < 12f) metidos.Add(S.Monitos[i]); if (metidos.Count == 0) { Pasar(Ia.Patrulla); return; }
            tandas++; quieto = 0f; S.DecirUna(N, N.Ficha.FrasesAtaque); for (int i = 0; i < metidos.Count; i++) S.Toast(metidos[i], "Te agregaron al grupo \"" + Grupos[tandas % Grupos.Length] + "\"", 2); Pasar(Spam);
        }
    }

    /// <summary>La misma talla, tres veces. Te pega al piso 9 s; aplaudir justo en el remate (E cuando tiembla) te suelta y da pila. Un amigo puede gritarle FOME.</summary>
    public sealed class ConductaComedia : Conducta
    {
        const string Talla = "talla"; const float Remate = 7.4f, Fin = 8.6f; int tallas; bool avisado; readonly Dictionary<int, float> hartos = new Dictionary<int, float>();
        protected override void Iniciar()
        {
            Pasar(Ia.Patrulla);
            Ofrecer("aplaudir", 5f, 0f, m => En(Talla) && m.Id == N.Objetivo ? N.TEstado > Remate ? "¡APLAUDIR!" : "Aplaudir (espera el remate)" : null, m =>
            { if (N.TEstado > Remate) { S.Decir(m, "JAJAJA"); m.Mov.Pila = Math.Min(Reglas.PilaMax, m.Mov.Pila + 25f); S.Toast(m, "Buen público: +25 de pila", 1); S.Sonido("risa", m.Pos); G.Ruido(m.Pos.XZ, 12f, m); if (G.Cuantos(Yo, 4f) >= 3) Ovacion(); Terminar(m); } else { Di("La conté mal, parto de cero"); N.TEstado = 0f; } }, 2);
            Ofrecer("fome", 6f, 0f, m => En(Talla) && m.Id != N.Objetivo ? "Gritarle \"¡FOME!\"" : null, m => { S.Decir(m, "¡FOOOME!"); G.Ruido(m.Pos.XZ, 18f, m); S.DecirUna(N, N.Ficha.FrasesDerrota); Terminar(ObjM); }, 1);
        }
        void Ovacion() { if (!G.Anotar(Hecho.Ovacion, 0)) return; S.Visual("confeti", N.Pos, 10f, N.Id); S.Sonido("victoria", N.Pos); for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Hostil && Dist(S.Npcs[i]) < 10f) S.Aturdir(S.Npcs[i], 4f); }
        void Terminar(Monito m) { if (m != null) hartos[m.Id] = S.Tiempo + 120f; tallas = 0; N.Objetivo = 0; Pasar(Ia.Vuelve); }
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); if (En(Talla)) { Di("Público difícil"); Terminar(ObjM); } }
        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Charla(10f); if (Toca(12) && N.TEstado > 1f) { o = Publico(); if (o != null) { N.Objetivo = o.Id; Frase(N.Ficha.FrasesAtaque, 3f); Pasar(Ia.Persigue); } } break;
                case Ia.Persigue: if (o == null || !Blanco(o) || N.TEstado > 15f || Dist(o) > 22f) { Terminar(o); break; } LoVeo = Dist(o) < 14f; if (N.TEstado > 1f && IrA(o.Pos.XZ, N.Ficha.Velocidad, 2.4f)) { tallas = 0; Partir(); } break;
                case Talla:
                    if (o == null || !Blanco(o) || Dist(o) > 7f) { Terminar(o); break; } Mirar(o.Pos.XZ); o.Poner("lento", 0.2f, 0.3f); o.Poner("marcada", 0.3f); if (Toca(90)) G.Ruido(Yo, 15f, N);
                    if (!avisado && N.TEstado > Remate) { avisado = true; S.Visual("risa", N.Pos, 1f, N.Id); S.Decir(N, "...¡y el tipo era PALTA!"); }
                    if (N.TEstado > Fin) { S.Danar(o, N, N.Ficha.Dano, "de vergüenza ajena"); if (++tallas >= 3 || !o.EnPie || o.Jugador < 0) Terminar(o); else { Di("¿No la pescaste? Ahí va de nuevo"); Partir(); } } break;
                case Ia.Vuelve: LoVeo = false; if (IrA(N.Casa, 2f, 1.5f) || N.TEstado > 20f) Pasar(Ia.Patrulla); break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        void Partir() { avisado = false; Pasar(Talla); }
        Monito Publico() { Monito r = null; float md = N.Ficha.Vision; for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; float h; if (hartos.TryGetValue(m.Id, out h) && h > S.Tiempo) continue; float d = Dist(m); if (d < md && Ve(m, N.Ficha.Vision, 4f)) { md = d; r = m; } } return r; }
    }

    /// <summary>Contesta todo, sabe nada. La flecha a tu casa sale buena 40%, mala 35% o no sale. Habla tan fuerte que lo escuchan a 20 m.</summary>
    public sealed class ConductaMeta : Conducta
    {
        const string Piensa = "piensa", Pegote = "pegote"; int gracias; Monito quien;
        protected override void Iniciar()
        {
            Pasar(Ia.Espera); Ofrecer("meta", 2.4f, 0f, m => En(Ia.Espera) || En(Ia.Vuelve) ? "Preguntarle dónde está tu casa" : En(Pegote) && m == quien ? "Decirle gracias" : null, m =>
            { if (En(Pegote)) { if (++gracias >= 2) { Di("¡De nada! ¿Te ayudo con algo más? ¿No? Ok."); Pasar(Ia.Vuelve); } else Di("¡Un gusto! ¿Quieres un resumen?"); return; } quien = m; gracias = 0; Di("Pensando..."); Pasar(Piensa); });
        }
        protected override void Retomar() { Pasar(Ia.Espera); }
        protected override void Pensar()
        {
            switch (N.EstadoIA)
            {
                case Ia.Espera: Monito c = Toca(5) ? G.MasCerca(Yo, N.Ficha.Vision) : null; if (c != null) { Mirar(c.Pos.XZ, 20f); Charla(12f); } break;
                case Piensa: if (quien != null) Mirar(quien.Pos.XZ); if (N.TEstado > 2f) { Responder(); Pasar(Pegote); } break;
                case Pegote: if (quien == null || !Blanco(quien) || N.TEstado > 25f) { Pasar(Ia.Vuelve); break; } LoVeo = Dist(quien) < 14f; IrA(quien.Pos.XZ, N.Ficha.Velocidad, 1.6f); if (Toca(180)) { S.DecirUna(N, N.Ficha.Frases); G.Ruido(Yo, 20f, N); } break;
                default: LoVeo = false; if (IrA(N.Casa, 2f, 1.5f)) Pasar(Ia.Espera); break;
            }
        }
        void Responder()
        {
            G.Ruido(Yo, 20f, N); S.Sonido("mensaje", N.Pos); if (quien == null || quien.Jugador < 0) return; float r = S.Azar.F(); CasaAmigo c = S.Mundo.BuscarCasa(quien.Ficha.Id); if (r >= 0.75f || c == null) { Di("No puedo generar esa imagen"); return; }
            V2 p = c.Reja; if (r >= 0.4f) p = S.Mundo.PuntoCalle(S.Azar, p, 120f, 300f); Di("¡Claro! Tu casa queda exactamente para allá");
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "flecha", Pos = p.Con(0f), N = 20f, A = quien.Id, Para = quien.Jugador });
        }
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); Di("Entiendo tu frustración"); }
    }

    /// <summary>Atravesado en la calle. El que le pasa corriendo por encima se saca la mugre (la Hartmann tambien); saltarlo justo da impulso. Crece con cada victima.</summary>
    public sealed class ConductaLomo : Conducta
    {
        float alto = 0.35f, sinBotar; readonly Dictionary<int, float> hasta = new Dictionary<int, float>(); const float Ancho = 3.4f;
        public override bool Mueble { get { return true; } }
        protected override void Iniciar() { float r; V2 p = S.Mundo.PuntoAuto(N.Casa, out r); if (V2.Dist(p, N.Casa) < 25f) { S.Mandar(N, p); N.Casa = p; } N.Mov.Rumbo = r; Pasar(Ia.Espera); }
        public override void AlGolpe(Monito m) { }
        protected override void Pensar()
        {
            sinBotar += dt; V2 eje = Mate.Dir(N.Mov.Rumbo).Derecha; for (int i = 0; i < S.Monitos.Count; i++) Pasa(S.Monitos[i], eje); for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i] != N) Pasa(S.Npcs[i], eje);
            if (sinBotar > 90f && Toca(30) && !G.LaMiran(N.Mov.Pos, 40f)) { sinBotar = 0f; float r; V2 p = S.Mundo.PuntoAuto(S.Mundo.PuntoCalle(S.Azar, Yo, 25f, 60f), out r); if (!G.LaMiran(p.Con(N.Mov.Pos.Y), 45f)) { S.Mandar(N, p); N.Casa = p; N.Mov.Rumbo = r; } }
        }
        void Pasa(Cuerpo c, V2 eje)
        {
            V2 d = c.Mov.Pos.XZ - Yo; if (d.Largo2 > 16f) return; float largo = Math.Abs(V2.Punto(d, eje)), cruce = V2.Punto(d, Mate.Dir(N.Mov.Rumbo)); V2 v = c.Mov.Vel.XZ; float t; if (largo > Ancho || v.Largo2 < 25f || hasta.TryGetValue(c.Id, out t) && t > S.Tiempo) return;
            Monito m = c as Monito; if (m != null && !Blanco(m)) return; bool viene = V2.Punto(v, Mate.Dir(N.Mov.Rumbo)) * cruce < 0f; float a = Math.Abs(cruce);
            if (!c.Mov.EnSuelo) { if (m != null && a < 0.35f && m.Mov.Vel.Y > 1.5f) { hasta[c.Id] = S.Tiempo + 3f; m.Poner("rapido", 2f, 1.35f); S.Toast(m, "¡Lo saltaste justo!", 1); } return; }
            if (a > 0.45f || !viene && a > 0.2f) return; hasta[c.Id] = S.Tiempo + (m != null ? 4f : 30f); sinBotar = 0f; alto = Math.Min(0.6f, alto + 0.05f);
            S.Sonido("tropiezo", c.Pos); S.Flop(c, (v.Normal * 4f).Con(3.2f), 1.7f, Reglas.SueltaTropiezo, "tropiezo"); G.Ruido(Yo, 16f, c); if (m != null) { S.Danar(m, N, N.Ficha.Dano, "un lomo de toro"); S.Toast(m, "Lomo de toro nuevo", 2); Frase(N.Ficha.FrasesAtaque, 3f); }
        }
    }

    /// <summary>Dele, dele. Por 2 lucas te cuida la espalda 40 s con el pito; si no pagas te sigue tocandolo. A las jefas tambien las estaciona.</summary>
    public sealed class ConductaAcomodador : ConductaFija
    {
        const string Dele = "dele", Pide = "pide", Cuida = "cuida", Pitea = "pitea"; bool jefa;
        protected override void Iniciar()
        {
            base.Iniciar();
            Ofrecer("cuidar", 3f, 0f, m => (En(Dele) || En(Pide) || En(Pitea)) && m.Id == N.Objetivo ? "Pagarle 2 lucas para que te cuide" : null, m => { if (!Cobra(m, 2)) return; Di("Vaya tranquilo, jefe, yo se lo cuido"); Pasar(Cuida); }, 1);
        }
        protected override void Pensar()
        {
            Monito o = ObjM; Npc j = !jefa && Toca(15) ? G.HostilCerca(Yo, 26f, N) : null; if (j != null && j.Ficha.Clase == "jefa") { jefa = true; Di("¡Dele, dele, dele! ¡Quiébrele!"); j.Poner("quieto", 4f); }
            switch (N.EstadoIA)
            {
                case Ia.Espera: LoVeo = false; if (V2.Dist2(Yo, N.Casa) > 6f) IrA(N.Casa, 2.5f, 1.5f); if (Toca(12) && N.TEstado > 2f) { o = G.MasCerca(Yo, N.Ficha.Vision); if (o != null && !G.Paso(Hecho.Acomodador, o.Id)) { N.Objetivo = o.Id; Pasar(Dele); } } break;
                case Dele: if (Lejos(o, 20f)) break; LoVeo = true; IrA(o.Pos.XZ, N.Ficha.Velocidad, 3f); Mirar(o.Pos.XZ); Charla(3f); if (N.TEstado > 7f) { Di("Son dos lucas, a voluntad"); Pasar(Pide); } break;
                case Pide: if (Lejos(o, 14f)) break; Mirar(o.Pos.XZ); if (N.TEstado > 6f) { G.Anotar(Hecho.Acomodador, o.Id); if (o.Jugador < 0 || S.Azar.Prob(0.3f + 0.12f * (o.Ficha.Labia - 1))) { S.Decir(o, "La calle es pública, maestro"); Di("Ya, ya, pase"); Pasar(Ia.Espera); } else { Di("¡Se va sin pagar!"); Pasar(Pitea); } } break;
                case Pitea: if (Lejos(o, 40f)) break; LoVeo = true; IrA(o.Pos.XZ, N.Ficha.Velocidad, 4f); if (Toca(90)) { S.Sonido("silbato", N.Pos); G.Ruido(o.Pos.XZ, 25f, N); } if (N.TEstado > 12f) Pasar(Ia.Espera); break;
                case Cuida:
                    if (o == null || !Blanco(o)) { Pasar(Ia.Espera); break; } G.Anotar(Hecho.Acomodador, o.Id); LoVeo = Dist(o) < 14f; IrA(o.Pos.XZ, 6.2f, 3f); if (Toca(20) && N.TFrase <= 0f) { Npc e = G.HostilCerca(o.Pos.XZ, 20f, N); if (e != null && V2.Punto(Mate.Dir(o.Rumbo), e.Mov.Pos.XZ - o.Pos.XZ) < 0f) { S.Sonido("silbato", N.Pos, 0.6f, 20f); Di("¡Atrás suyo, jefe!"); if (o.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "flecha", Pos = e.Pos, N = 2f, A = o.Id, Para = o.Jugador }); } }
                    if (N.TEstado > 40f) { Di("Hasta aquí llega mi cuadra"); Pasar(Ia.Espera); } break;
                default: Pasar(Ia.Espera); break;
            }
        }
        bool Lejos(Monito o, float d) { if (o != null && Blanco(o) && Dist(o) < d) return false; Pasar(Ia.Espera); return true; }
    }

    /// <summary>Se te pega hablando de su viejo y no te deja correr a fondo. Se va a los 25 s, o si se topa con otro que hable igual (Tala): se quedan conversando y ninguno escucha.</summary>
    public sealed class ConductaMonje : Conducta
    {
        const string Pegado = "pegado", Reclama = "reclama"; const int Lucas = 5; readonly Dictionary<int, float> hartos = new Dictionary<int, float>(); bool pago;
        /// <summary>Un empujon y suelta las cinco lucas del Uber. Despues llama a su viejo, y si hay un segurito cerca, viene.</summary>
        public override void AlGolpe(Monito m)
        {
            N.Sacar("encantada"); if (pago) return; pago = true; MiedoA = m.Pos.XZ; BotarLucas(Lucas); S.DecirUna(N, N.Ficha.FrasesDerrota); S.Aviso("monje", m, Lucas.ToString());
            ConductaSegurito g = G.Otra<ConductaSegurito>(this, 45f); if (g != null) { g.Acudir(Yo); S.Toast(m, "El Segurito escuchó: corre", 2); } Pasar(Ia.Huye);
        }
        protected override void Pensar()
        {
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(1.8f, 14f); if (N.TEstado > 2f && Toca(12)) { o = G.MasCerca(Yo, N.Ficha.Vision); float h; if (o != null && !(hartos.TryGetValue(o.Id, out h) && h > S.Tiempo)) { N.Objetivo = o.Id; Di("¿Cachai quién es mi viejo?"); Pasar(Ia.Conversa); } } break;
                case Ia.Huye: Huir(MiedoA, N.Ficha.Velocidad); if (N.TEstado > 5f) { Di("¿Aló, papá? No sabes lo que me pasó"); Pasar(Reclama); } break;
                case Reclama: if (N.TEstado > 6f) Irse(); break;
                case Ia.Conversa: if (Chao(o, 22f)) break; LoVeo = Dist(o) < 14f; if (IrA(o.Pos.XZ, N.Ficha.Velocidad, 1.6f)) Pasar(Pegado); break;
                case Pegado:
                    if (Chao(o, 10f)) break; LoVeo = true; IrA(o.Pos.XZ, 6f, 1.5f); if (Dist(o) < 3f && (!o.Tiene("lento") || o.Fuerza("lento", 1f) == 0.8f)) o.Poner("lento", 0.2f, 0.8f); if (N.TFrase <= 0f) { Local(); N.TFrase = 3f; }
                    if (Toca(15)) for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m != o && m.EnPie && Dist(m) < 3f && (m.Ficha.Id == "tala" || G.Cuantos(Yo, 3f) >= 3)) { if (m.Ficha.Id == "tala") { S.Decir(m, "¿Y tú cachai Cálculo 3?"); Irse(); } else { hartos[o.Id] = S.Tiempo + 60f; N.Objetivo = m.Id; N.TEstado = 0f; Di("¿Y tú cachai quién es mi viejo?"); } return; } }
                    if (N.TEstado > 25f) { hartos[o.Id] = S.Tiempo + 60f; Di("Pucha, me llaman. No, no era mi viejo"); Pasar(Ia.Patrulla); N.TEstado = -6f; } break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        bool Chao(Monito o, float d) { if (o != null && Blanco(o) && Dist(o) < d) return false; Pasar(Ia.Patrulla); return true; }
        /// <summary>Cada lugar por el que pasan es de su viejo.</summary>
        void Local() { Lugar r = null; float md = 25f; IList<Lugar> l = S.Mundo.Lugares; for (int i = 0; i < l.Count; i++) { float d = V2.Dist(l[i].Entrada, Yo); if (d < md) { md = d; r = l[i]; } } if (r != null && S.Azar.Prob(0.5f)) S.Decir(N, r.Nombre + " es de mi viejo"); else S.DecirUna(N, N.Ficha.Frases); }
    }
}
