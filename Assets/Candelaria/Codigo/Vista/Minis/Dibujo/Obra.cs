using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>Una tecla dibujada bajo el marco. Ahora = brilla y salta: es el momento de apretarla.</summary>
    public struct Tecla { public string T, Que; public bool Baja, Ahora; }

    /// <summary>
    /// Un minijuego de principio a fin: 1 s de título, el juego, 0,8 s de resultado y la espera a que la sala cierre. Junta la lógica (MiniJuego), el dibujo (Escena), las chispas y el sacudón.
    /// No conoce Unity: SistemaMinis le pasa teclas, sube los triángulos y manda el mensaje.
    /// </summary>
    public sealed class Obra
    {
        public enum Acto : byte { Entrada, Juego, Salida, Espera, Despedida, Cerrada }
        public const float DuraEntrada = 1f, DuraSalida = 0.8f, SoltarE = 1.2f, EsperaMaxima = 5f;
        public readonly MiniJuego J; public readonly Escena E; public Acto Q; public float TQ, Reloj, Curadera, Arranque;
        /// <summary>Movimiento del marco entero, para el sacudón y el rebote.</summary>
        public float CorreX, CorreY, Zoom = 0.8f, Gira, Velo; public bool Interrumpido, Practica; public int Lucas; public float ResultadoSala = -9f;
        /// <summary>puntaje 0..100, resultado 1 / 0.5 / 0. Se llama una sola vez.</summary>
        public Action<int, float> AlTerminar; public Action<string> Sonar; float sacude, golpe, late, tictac = 9f; int leidas; bool mando;
        public readonly Traje Yo; readonly Func<string, Traje> trajes; readonly List<Tecla> teclas = new List<Tecla>();

        // chispas y gritos
        struct Chispa { public float X, Y, VX, VY, G, T, Vida, R, Giro, VG; public int Tipo; public Tono C; }
        struct Grito { public string S; public float X, Y, T, Vida, Tam; public Tono C; }
        readonly List<Chispa> chispas = new List<Chispa>(); readonly List<Grito> gritos = new List<Grito>(); uint az = 12345u;

        public Obra(MiniJuego j, Func<string, Traje> trajes, string yo) { J = j; this.trajes = trajes; Yo = De(yo); E = Escena.De(j.Tipo); E.Abrir(this); }
        public Traje De(string id) { if (id == null) id = ""; Traje t = trajes != null ? trajes(id) : null; return t ?? Traje.Repuesto(id); }
        readonly Dictionary<string, Traje> sombras = new Dictionary<string, Traje>();
        /// <summary>El mismo personaje a contraluz, para el público del fondo.</summary>
        public Traje EnSombra(string id, float k) { Traje t; if (sombras.TryGetValue(id, out t)) return t; t = De(id); if (k > 0f) t = new Traje { Id = t.Id, Pelaje = t.Pelaje.Sombra(k), Segundo = t.Segundo.Sombra(k), Pelo = t.Pelo.Sombra(k), Cabeza = t.Cabeza, Ropa = t.Ropa, Lentes = t.Lentes }; sombras[id] = t; return t; }
        public float Al() { az ^= az << 13; az ^= az >> 17; az ^= az << 5; return (az & 0xFFFF) / 65535f; }
        public float Al(float a, float b) { return a + (b - a) * Al(); }
        public void Suena(string k) { if (Sonar != null) Sonar(k); }
        public void Sacudir(float n) { sacude = Math.Max(sacude, n); }
        public bool Jugando { get { return Q == Acto.Juego; } }
        /// <summary>El jugador todavía está metido en el minijuego (no se puede mover).</summary>
        public bool Ocupa { get { return Q < Acto.Despedida; } }

        // ---------- lo que tiran las escenas ----------
        public enum Tipo { Estrella, Gota, Confeti, Humo, Corazon, Pelo, Polvo, Nota }
        public void Tirar(Tipo tipo, float x, float y, int cuantas, float fuerza, Tono c, float r = 14f, float haciaX = 0f, float haciaY = -0.5f)
        {
            for (int i = 0; i < cuantas && chispas.Count < 160; i++)
            {
                float a = Al(0f, Mate.DosPI), v = fuerza * Al(0.35f, 1f); Tono q = tipo == Tipo.Confeti ? Colores[(int)(Al() * 5.99f)] : c;
                chispas.Add(new Chispa { X = x, Y = y, VX = Mate.Cos(a) * v + haciaX * fuerza, VY = Mate.Sen(a) * v + haciaY * fuerza, G = tipo == Tipo.Humo || tipo == Tipo.Nota || tipo == Tipo.Corazon ? -60f : tipo == Tipo.Polvo ? 60f : 900f, Vida = tipo == Tipo.Confeti ? Al(1.1f, 1.9f) : Al(0.45f, 0.9f), R = r * Al(0.6f, 1.15f), Giro = a, VG = Al(-7f, 7f), Tipo = (int)tipo, C = q });
            }
        }
        static readonly Tono[] Colores = { Pal.Ambar, Pal.Rojo, Pal.Turquesa, Pal.Verde, Pal.Rosa, Pal.Crema };
        public void Gritar(string s, float x, float y, Tono c, float tam = 58f, float vida = 0.75f) { if (gritos.Count > 5) gritos.RemoveAt(0); gritos.Add(new Grito { S = s, X = x, Y = y, C = c, Tam = tam, Vida = vida }); }

        // ---------- lo que pasa afuera ----------
        public void Empujon() { if (Q == Acto.Juego && !J.Termino) J.Empujon(); golpe = 0.6f; sacude = Math.Max(sacude, 1f); Gritar("¡Te empujaron!", 600f, 120f, Pal.Crema, 40f); Suena("golpe"); }
        /// <summary>Esc o E mantenida: se pierde con 0.</summary>
        public void Arrancar() { if (Q > Acto.Juego) return; J.Arrancar(); Mandar(); Ir(Acto.Espera); }
        /// <summary>La sala dice que se acabó. n: 1, 0.5, 0 o -1 (interrumpido).</summary>
        public void Cerrar(float n, int lucas)
        {
            if (Q >= Acto.Despedida) return; Interrumpido = n < 0f; ResultadoSala = n; Lucas = lucas; mando = true; if (!J.Termino) J.Arrancar(); Ir(Acto.Despedida); if (Interrumpido) return; Suena(n >= 0.75f ? "mini_gano" : n > 0.25f ? "mini_medias" : "mini_perdio"); if (n >= 0.75f) Tirar(Tipo.Confeti, 600f, 300f, 36, 620f, Pal.Ambar, 13f);
        }
        void Ir(Acto a) { Q = a; TQ = 0f; }
        void Mandar() { if (mando) return; mando = true; if (AlTerminar != null) AlTerminar(J.Puntaje, J.Resultado); }

        public void Cuadro(in Mando m, bool e, float dt)
        {
            Reloj += dt; TQ += dt; sacude = Math.Max(0f, sacude - dt * 2.6f); golpe = Math.Max(0f, golpe - dt); late = Math.Max(0f, late - dt * 3f); Mando ver = m;
            Arranque = e && Ocupa && Q < Acto.Salida ? Arranque + dt : 0f; if (Arranque >= SoltarE) Arrancar();
            switch (Q)
            {
                case Acto.Entrada: if (TQ >= DuraEntrada) { Ir(Acto.Juego); Gritar("¡YA!", 600f, 330f, Pal.Miel, 120f, 0.5f); Suena("mini_ya"); } break;
                case Acto.Juego:
                    J.Avanzar(m, dt); float q = J.Queda; if (q >= 0f && q < 5f && J.Dura > 7f) { float s = (float)Math.Ceiling(q); if (s != tictac) { tictac = s; late = 1f; Suena("mini_tic"); } }
                    if (J.Termino) { Ir(Acto.Salida); float r = J.Resultado; Suena(r == 1f ? "mini_bien" : r > 0f ? "mini_medias" : "mini_mal"); if (r == 1f) { Tirar(Tipo.Confeti, 340f, 260f, 26, 760f, Pal.Ambar, 13f); Tirar(Tipo.Confeti, 860f, 260f, 26, 760f, Pal.Ambar, 13f); } else if (r == 0f) sacude = Math.Max(sacude, 0.8f); }
                    break;
                case Acto.Salida: if (TQ >= DuraSalida) { Mandar(); Ir(Acto.Espera); } break;
                case Acto.Espera: if (TQ > EsperaMaxima) Ir(Acto.Despedida); break;
                case Acto.Despedida: if (TQ > (Lucas != 0 ? 1.1f : 0.35f)) Ir(Acto.Cerrada); break;
            }
            if (J.Termino && Q != Acto.Juego) J.Reposar(dt); for (; leidas < J.Notas.Count; leidas++) E.AlNota(J.Notas[leidas]); E.Cuadro(ver, dt);
            for (int i = chispas.Count - 1; i >= 0; i--) { Chispa c = chispas[i]; c.T += dt; if (c.T >= c.Vida) { chispas.RemoveAt(i); continue; } c.VY += c.G * dt; c.X += c.VX * dt; c.Y += c.VY * dt; c.VX *= 1f - 1.4f * dt; c.Giro += c.VG * dt; chispas[i] = c; }
            for (int i = gritos.Count - 1; i >= 0; i--) { Grito g = gritos[i]; g.T += dt; if (g.T >= g.Vida) gritos.RemoveAt(i); else gritos[i] = g; }
            float en = Mate.Uno(Reloj * 4.2f), re = 1f + 0.35f * Mate.Sen(en * Mate.PI) * (1f - en) * 1.6f, sale = Q == Acto.Despedida ? Mate.Uno((TQ - (Lucas != 0 ? 0.8f : 0.05f)) * 3.6f) : Q == Acto.Cerrada ? 1f : 0f; Zoom = Mate.Mezcla(0.55f, 1f, Mate.Suave(en)) * re * (1f - 0.35f * sale); Velo = Mate.Uno(Reloj * 5f) * (1f - sale);
            float s2 = sacude * sacude * 20f + (golpe > 0f ? 16f * golpe : 0f); CorreX = Mate.Sen(Reloj * 73f) * s2 + (golpe > 0f ? 70f * Mate.Sen(golpe / 0.6f * Mate.PI) : 0f); CorreY = Mate.Cos(Reloj * 61f) * s2 * 0.7f; Gira = Mate.Sen(Reloj * 47f) * s2 * 0.0011f + (golpe > 0f ? 0.06f * Mate.Sen(golpe / 0.6f * Mate.PI) : 0f);
        }

        // ---------- dibujo ----------
        public void Dibujar(Pincel p)
        {
            p.Limpiar(); p.Meter(); float cu = Mate.Uno((Curadera - 60f) / 40f); if (cu > 0f) { p.Mover(600f, 330f); p.Girar(0.028f * cu * Mate.Sen(Reloj * 0.9f)); p.Escalar(1f + 0.045f * cu); p.Mover(-600f + 16f * cu * Mate.Sen(Reloj * 1.3f), -330f + 9f * cu * Mate.Cos(Reloj * 1.1f)); }
            p.EcoX = (10f + 12f * cu) * Mate.Sen(Reloj * 0.8f + 1f); p.EcoAlfa = 0.42f * cu; E.Pintar(p); p.Nivel(0); p.Sacar();
            p.Nivel(1); p.Borde(0f, 6f, 1200f, 660f, 34f, 20f, Pal.Negro.Con(0.45f)); p.Borde(0f, 0f, 1200f, 660f, 34f, 18f, Pal.Crema); p.Borde(0f, 0f, 1200f, 660f, 34f, 4f, Pal.Ambar);
            if (E.ConTermometro) Termometro(p); if (J.Queda >= 0f && Q <= Acto.Salida) RelojDe(p); Titulo(p); Teclas(p);
            p.Nivel(2); Chispas(p); if (Q == Acto.Entrada) Entrada(p); else if (Q == Acto.Salida || Q == Acto.Espera) Timbre_(p); else if (Q == Acto.Despedida) Despedida(p);
        }
        void Titulo(Pincel p)
        {
            string s = J.Titulo.ToUpperInvariant(); float w = Math.Min(860f, Pincel.Mide(s, 42f) + 90f); p.Meter(); p.Mover(600f, -20f); p.Girar(-0.018f + 0.006f * Mate.Sen(Reloj * 1.7f)); p.Caja(-w * 0.5f, -36f + 7f, w, 74f, 22f, Pal.Negro.Con(0.5f)); p.Caja(-w * 0.5f, -36f, w, 74f, 22f, Pal.Ambar.Luz(0.18f), Pal.Ambar.Sombra(0.1f)); p.Texto(s, 0f, 1f, 42f, Pal.Tinta, 0, Math.Min(1f, 770f / Math.Max(1f, Pincel.Mide(s, 42f)))); p.Sacar();
        }
        /// <summary>A la izquierda: cómo vas. Rojo pierdes, amarillo a medias, verde ganas.</summary>
        void Termometro(Pincel p)
        {
            float x = -92f, y0 = 70f, y1 = 590f, h = y1 - y0, g = J.R.Gana / 100f, m = J.R.Medias / 100f, v = marca = Mate.Amort(marca, J.Termino ? J.Puntaje : J.Marcador, 9f, 1f / 60f), yv = y1 - h * v / 100f;
            p.Caja(x - 25f, y0 - 9f, 50f, h + 24f, 25f, Pal.Negro.Con(0.5f)); p.Caja(x - 25f, y0 - 14f, 50f, h + 28f, 25f, Pal.Crema); p.Caja(x - 17f, y0 - 6f, 34f, h + 12f, 17f, Pal.Verde.Luz(0.1f), Pal.Verde); p.Caja(x - 17f, y1 - h * g, 34f, h * g + 6f, g < 0.04f ? 17f : 4f, Pal.Miel, Pal.Ambar); p.Caja(x - 17f, y1 - h * m, 34f, h * m - 11f, 4f, Pal.Rojo.Luz(0.05f), Pal.Rojo.Sombra(0.15f)); p.Caja(x - 17f, y1 - 34f, 34f, 40f, 17f, Pal.Rojo.Sombra(0.15f));
            p.Linea(x - 17f, y1 - h * g, x + 17f, y1 - h * g, 5f, Pal.Crema); p.Linea(x - 17f, y1 - h * m, x + 17f, y1 - h * m, 5f, Pal.Crema); p.Texto("GANAS", x, y0 - 40f, 22f, v >= J.R.Gana ? Pal.Verde.Luz(0.3f) : Pal.Crema, 0, 1f, Pal.Negro); p.Texto("PIERDES", x, y1 + 40f, 22f, v < J.R.Medias ? Pal.Rojo.Luz(0.3f) : Pal.Crema, 0, 1f, Pal.Negro);
            float vf = J.Termino ? J.Puntaje : v; bool gana = vf >= J.R.Gana, medias = vf >= J.R.Medias; Cara c = Cara.Curada(Reloj, 3); c.Boca = gana ? Boca.Feliz : medias ? Boca.Recta : Boca.Ondulada; c.Ceja = gana ? 0f : medias ? 0.4f : 1f; c.Ojo = gana ? 0.7f : 0.5f; p.Circulo(x, yv + 3f, 41f, Pal.Negro.Con(0.4f)); p.Circulo(x, yv, 40f, gana ? Pal.Verde : medias ? Pal.Miel : Pal.Rojo); p.Circulo(x, yv, 34f, Pal.Ciruela); Muneco.Cabeza(p, Yo, x, yv + 1f, 30f, c);
        }
        float marca = 50f;
        void RelojDe(Pincel p)
        {
            float q = Mate.Uno(J.Queda / Math.Max(0.1f, J.Dura)), x = 1290f, y = 92f; bool ap = q < 0.3f; float z = 1f + 0.16f * late * (ap ? 1f : 0f); p.Meter(); p.Mover(x, y); p.Escalar(z); p.Circulo(0f, 5f, 57f, Pal.Negro.Con(0.45f)); p.Circulo(0f, 0f, 56f, Pal.Crema); p.Circulo(0f, 0f, 46f, Pal.Ciruela); p.Anillo(0f, 0f, 36f, 15f, ap ? Pal.Rojo : Pal.Ambar, -Mate.PI * 0.5f, -Mate.PI * 0.5f + Mate.DosPI * Math.Max(0.002f, q)); p.Texto(((int)Math.Ceiling(J.Queda)).ToString(), 0f, 1f, 38f, ap ? Pal.Rojo.Luz(0.35f) : Pal.Crema, 0, 1f, Pal.Negro); p.Sacar();
        }
        void Teclas(Pincel p)
        {
            teclas.Clear(); E.Teclas(teclas); float tot = 0f; foreach (Tecla t in teclas) tot += Paso(t); float x = 600f - tot * 0.5f + 18f, y = 722f; if (tot > 0f) { p.Caja(x - 38f, y - 40f + 6f, tot + 26f, 80f, 26f, Pal.Negro.Con(0.4f)); p.Caja(x - 38f, y - 40f, tot + 26f, 80f, 26f, Pal.Noche.Luz(0.05f).Con(0.94f), Pal.Noche.Con(0.94f)); }
            foreach (Tecla t in teclas) { float w = Largo(t.T); Teclon(p, t.T, x + w * 0.5f, y, w, 58f, t.Baja, t.Ahora && Q == Acto.Juego, Reloj); p.Texto(t.Que, x + w + 19f, y, 27f, t.Ahora && Q == Acto.Juego ? Pal.Miel : Pal.Crema, -1); x += Paso(t); }
            if (Q <= Acto.Juego) { float ex = 1290f, ey = 640f; Teclon(p, "Esc", ex, ey, 66f, 42f, false, false, Reloj); p.Texto("o mantén E:", ex, ey + 40f, 19f, Pal.Crema.Con(0.8f), 0, 1f, Pal.Negro); p.Texto("te arrancas", ex, ey + 62f, 19f, Pal.Crema.Con(0.8f), 0, 1f, Pal.Negro); if (Arranque > 0.1f) p.Anillo(ex, ey, 50f, 10f, Pal.Rojo, -Mate.PI * 0.5f, -Mate.PI * 0.5f + Mate.DosPI * Mate.Uno(Arranque / SoltarE)); }
        }
        static float Paso(in Tecla t) { return Largo(t.T) + (t.Que == "" ? 22f : Pincel.Mide(t.Que, 27f) + 58f); }
        static float Largo(string s) { return s.Length <= 1 ? 58f : Math.Max(74f, Pincel.Mide(s, 25f) + 34f); }
        /// <summary>Una tecla de verdad: con canto, se hunde al apretarla y salta cuando toca.</summary>
        public static void Teclon(Pincel p, string s, float x, float y, float w, float h, bool baja, bool ahora, float reloj)
        {
            p.Meter(); p.Mover(x, y); if (ahora) { float l = 0.5f + 0.5f * Mate.Sen(reloj * 16f); p.Escalar(1.1f + 0.08f * l); p.Caja(-w * 0.5f - 9f, -h * 0.5f - 8f, w + 18f, h + 22f, 20f, Pal.Ambar.Con(0.45f + 0.3f * l)); } float u = baja ? 5f : 0f; Tono c = ahora ? Pal.Miel : baja ? Pal.Ambar : Pal.Crema;
            p.Caja(-w * 0.5f, -h * 0.5f + 7f, w, h, 13f, c.Sombra(0.45f)); p.Caja(-w * 0.5f, -h * 0.5f + u, w, h, 13f, c.Luz(0.3f), c.Sombra(0.06f)); string f = s == "←" || s == "→" || s == "↑" || s == "↓" ? s : ""; if (f != "") p.Flecha(0f, u, h * 0.3f, f == "←" ? 0 : f == "↓" ? 1 : f == "↑" ? 2 : 3, Pal.Tinta); else p.Texto(s, 0f, u, s.Length <= 1 ? h * 0.58f : h * 0.43f, Pal.Tinta); p.Sacar();
        }
        void Chispas(Pincel p)
        {
            foreach (Chispa c in chispas)
            {
                float v = c.T / c.Vida, r = c.R * (c.Tipo == (int)Tipo.Humo ? 1f + v : 1f - v * 0.5f); Tono t = c.C.Con(1f - v * v * v);
                switch ((Tipo)c.Tipo) { case Tipo.Estrella: p.Estrella(c.X, c.Y, r, 5, 0.48f, c.Giro, t); break; case Tipo.Gota: p.Elipse(c.X, c.Y, r * 0.55f, r * 0.8f, t.Luz(0.25f), t); break; case Tipo.Confeti: p.Meter(); p.Mover(c.X, c.Y); p.Girar(c.Giro); p.Escalar(1f, Mate.Cos(c.T * 9f + c.R)); p.Caja(-r * 0.7f, -r * 0.4f, r * 1.4f, r * 0.8f, 2f, t); p.Sacar(); break; case Tipo.Corazon: p.Corazon(c.X, c.Y, r, t); break; case Tipo.Pelo: p.Linea(c.X, c.Y, c.X + Mate.Cos(c.Giro) * r, c.Y + Mate.Sen(c.Giro) * r, 4f, t); break; case Tipo.Nota: p.Elipse(c.X, c.Y, r * 0.5f, r * 0.38f, t, -0.3f); p.Linea(c.X + r * 0.45f, c.Y, c.X + r * 0.45f, c.Y - r * 1.4f, 3f, t); break; default: p.Halo(c.X, c.Y, r * 1.5f, r * 1.5f, t.Con(0.6f)); break; }
            }
            if (Q <= Acto.Juego) foreach (Grito g in gritos) { float v = g.T / g.Vida, z = g.T < 0.12f ? 0.4f + 0.85f * g.T / 0.12f : 1.25f - 0.25f * Mate.Uno((g.T - 0.12f) * 9f); p.Meter(); p.Mover(g.X, g.Y - 34f * v); p.Girar(0.05f * Mate.Sen(g.X + g.S.Length)); p.Alfa = v > 0.72f ? (1f - v) / 0.28f : 1f; p.Texto(g.S, 0f, 0f, g.Tam, g.C, 0, z, Pal.Negro); p.Sacar(); }
        }
        void Entrada(Pincel p)
        {
            float v = TQ / DuraEntrada, a = v > 0.86f ? (1f - v) / 0.14f : 1f, z = 1f + 0.6f * (1f - Mate.Uno(v * 5f)); p.Alfa = a; p.Caja(0f, 0f, 1200f, 660f, 34f, Pal.Negro.Con(0.62f)); string s = J.Titulo.ToUpperInvariant(); float w = Pincel.Mide(s, 92f); p.Meter(); p.Mover(600f, 262f); p.Girar(-0.03f); p.Texto(s, 0f, 0f, 92f, Pal.Miel, 0, z * Math.Min(1f, 1080f / Math.Max(1f, w)), Pal.Negro); p.Sacar();
            float li = Pincel.Mide(J.Instruccion, 44f), nr = (float)Math.Ceiling(li / 1020f); List<string> l = Pincel.Partir(J.Instruccion, 44f, nr > 1f ? Math.Min(1040f, li / nr * 1.16f) : 1100f); for (int i = 0; i < l.Count; i++) p.Texto(l[i], 600f, 376f + i * 56f, 44f, Pal.Crema, 0, 1f, Pal.Negro); p.Alfa = 1f;
        }
        void Timbre_(Pincel p)
        {
            float r = J.Resultado, t = Q == Acto.Espera ? 9f : TQ, z = t < 0.14f ? 2.2f - 1.35f * t / 0.14f : 0.85f + 0.15f * Mate.Uno((t - 0.14f) * 8f); bool sin = J.Resultado == 0.5f && !E.ConTermometro && J.R.Gana > 100 && !E.Decide; string s = J.Arranco ? "¡PIES PARA QUÉ!" : sin ? "¡BUENA MANO!" : r == 1f ? "¡GANASTE!" : r > 0f ? "A MEDIAS" : "PERDISTE"; Tono c = sin ? Pal.Miel : r == 1f ? Pal.Verde : r > 0f ? Pal.Ambar : Pal.Rojo; float w = Pincel.Mide(s, 92f) + 110f;
            p.Alfa = 0.45f * Mate.Uno(t * 6f); p.Caja(0f, 0f, 1200f, 660f, 34f, Pal.Negro); p.Alfa = 1f; p.Meter(); p.Mover(600f, 300f); p.Girar(-0.07f); p.Escalar(z); p.Caja(-w * 0.5f, -78f + 10f, w, 200f, 30f, Pal.Negro.Con(0.5f)); p.Caja(-w * 0.5f, -78f, w, 200f, 30f, Pal.Crema); p.Borde(-w * 0.5f + 13f, -65f, w - 26f, 174f, 21f, 8f, c.Sombra(0.12f)); p.Texto(s, 0f, 2f, 92f, c.Sombra(0.28f)); string sub = J.Como; p.Texto(sub, 0f, 72f, 36f, Pal.Tinta, 0, Math.Min(1f, (w - 70f) / Math.Max(1f, Pincel.Mide(sub, 36f)))); p.Sacar();
        }
        void Despedida(Pincel p)
        {
            if (Interrumpido) { p.Alfa = 1f - Mate.Uno(TQ * 3f); p.Texto("¡Se cortó!", 600f, 300f, 80f, Pal.Crema, 0, 1f, Pal.Negro); p.Alfa = 1f; return; } if (Lucas == 0) return; bool mas = Lucas > 0; float z = TQ < 0.15f ? TQ / 0.15f * 1.2f : 1.2f - 0.2f * Mate.Uno((TQ - 0.15f) * 8f); string s = (mas ? "+" : "−") + Math.Abs(Lucas) + (Math.Abs(Lucas) == 1 ? " luca" : " lucas"); p.Meter(); p.Mover(600f, 300f - 20f * TQ); p.Escalar(z); float w = Pincel.Mide(s, 84f) + 90f; p.Caja(-w * 0.5f, -66f + 8f, w, 132f, 40f, Pal.Negro.Con(0.5f)); p.Caja(-w * 0.5f, -66f, w, 132f, 40f, mas ? Pal.Verde.Luz(0.1f) : Pal.Rojo.Luz(0.05f), mas ? Pal.Verde.Sombra(0.2f) : Pal.Rojo.Sombra(0.2f)); p.Texto(s, 0f, 2f, 84f, Pal.Crema, 0, 1f, Pal.Negro); p.Sacar();
        }
    }

    /// <summary>El dibujo de un minijuego. Lee la lógica, nunca la cambia.</summary>
    public abstract class Escena
    {
        protected Obra O; protected float T { get { return O.Reloj; } } protected Traje Yo { get { return O.Yo; } } protected Mando M;
        public virtual bool ConTermometro { get { return true; } }
        /// <summary>false si solo la sala sabe quién ganó (se comparan los puntajes de dos jugadores).</summary>
        public virtual bool Decide { get { return true; } }
        public static Escena De(string tipo)
        {
            switch (tipo)
            {
                case "cornetes": return new ECornetes(); case "mods": return new EMods(); case "banquita": return new EBanquita(); case "beerpong": return new EBeerpong(); case "baile": return new EBaile(); case "scrum": return new EScrum();
                case "fondo_blanco": return new EFondo(); case "mano": return new EMano(); case "derecho": return new EDerecho(); case "timbre": return new ETimbre(); case "preguntas": return new EPreguntas(); default: return new EEmpanadas();
            }
        }
        internal void Abrir(Obra o) { O = o; Preparar(); }
        protected virtual void Preparar() { }
        public void Cuadro(in Mando m, float dt) { M = m; Mover(dt); }
        protected virtual void Mover(float dt) { }
        public abstract void Pintar(Pincel p);
        public abstract void Teclas(List<Tecla> l);
        public virtual void AlNota(in Nota n) { }
        protected static Tecla K(string t, string que, bool baja, bool ahora = false) { return new Tecla { T = t, Que = que, Baja = baja, Ahora = ahora }; }

        // ---------- pedazos de decorado que se repiten ----------
        protected void Cielo(Pincel p, float hasta, Tono arriba, Tono abajo) { p.Fondo(-60f, -60f, 1320f, hasta + 60f, arriba, abajo); for (int i = 0; i < 26; i++) { float x = i * 197 % 1200, y = i * 83 % (int)Math.Max(40f, hasta * 0.62f), b = 0.35f + 0.35f * Mate.Sen(T * 1.3f + i * 2.1f); p.Circulo(x, y, 1.6f + i % 3 * 0.7f, Pal.Miel.Con(b)); } }
        /// <summary>Cerros de La Dehesa con casas prendidas.</summary>
        protected void Cerros(Pincel p, float y, Tono c)
        {
            for (int k = 0; k < 2; k++) { Tono t = k == 0 ? c.Luz(0.07f) : c; for (int i = 0; i < 9; i++) { float x0 = -80f + i * 160f, h = 60f + 46f * Mate.Sen(i * 1.9f + k * 2f) + (k == 0 ? 50f : 0f); p.Cuatro(x0 - 110f, y + 6f, x0 - 20f, y - h, x0 + 50f, y - h * 0.86f, x0 + 190f, y + 6f, t); } }
            for (int i = 0; i < 16; i++) { float x = 30f + i * 173 % 1160, h = 12f + i * 37 % 34; p.Caja(x, y - h, 7f, 8f, 1f, i % 4 == 0 ? Pal.Turquesa.Con(0.6f) : Pal.Ambar.Con(0.75f)); }
        }
        protected void Farol(Pincel p, float x, float y, float alto, bool prendido) { p.Linea(x, y, x, y - alto, 9f, Pal.Noche.Luz(0.12f)); p.Curva(x, y - alto, x + 4f, y - alto - 26f, x + 42f, y - alto - 24f, 8f, Pal.Noche.Luz(0.12f)); p.Elipse(x + 48f, y - alto - 18f, 20f, 9f, Pal.Noche.Luz(0.2f)); if (prendido) { p.Foco(x + 48f, y - alto - 14f, 14f, x + 48f, y + 10f, 150f, Pal.Miel.Con(0.34f)); p.Halo(x + 48f, y - alto - 12f, 90f, 70f, Pal.Miel.Con(0.8f)); p.Elipse(x + 48f, y - alto - 12f, 15f, 6f, Pal.Crema); } }
        /// <summary>Globo de historieta con la cola hacia (cx, cy).</summary>
        protected void Globo(Pincel p, string s, float x, float y, float tam, float ancho, float cx, float cy, bool grita = false)
        {
            List<string> l = Pincel.Partir(s, tam, ancho); float w = 0f; foreach (string q in l) w = Math.Max(w, Pincel.Mide(q, tam)); w += 46f; float h = l.Count * tam * 1.18f + 28f; p.Tres(x - 16f + (cx - x) * 0.12f, y, x + 16f + (cx - x) * 0.12f, y, cx, cy, Pal.Negro.Con(0.3f)); p.Caja(x - w * 0.5f, y - h * 0.5f + 6f, w, h, 24f, Pal.Negro.Con(0.3f)); p.Tres(x - 17f + (cx - x) * 0.12f, y, x + 17f + (cx - x) * 0.12f, y, cx, cy - 4f, grita ? Pal.Miel : Pal.Crema); p.Caja(x - w * 0.5f, y - h * 0.5f, w, h, 24f, grita ? Pal.Miel : Pal.Crema); for (int i = 0; i < l.Count; i++) p.Texto(l[i], x, y + (i - (l.Count - 1) * 0.5f) * tam * 1.18f, tam, Pal.Tinta);
        }
        protected void Sombra(Pincel p, float x, float y, float rx, float ry) { p.Halo(x, y, rx, ry, Pal.Negro.Con(0.6f)); }
        /// <summary>Público: cabezas asomadas que saltan.</summary>
        protected void Publico(Pincel p, string[] ids, float x0, float x1, float y, float r, float salto, float oscuro)
        {
            for (int i = 0; i < ids.Length; i++) { float u = ids.Length == 1 ? 0.5f : i / (ids.Length - 1f), x = Mate.Mezcla(x0, x1, u), b = Math.Abs(Mate.Sen(T * 4.2f + i * 1.7f)) * salto; Traje t = O.EnSombra(ids[i], oscuro); Cara c = Cara.Curada(T, i); c.Boca = i % 2 == 0 ? Boca.Abierta : Boca.Feliz; c.Abre = 0.5f + 0.5f * Mate.Sen(T * 7f + i); c.Rubor = 0f; p.Elipse(x, y + r * 1.75f - b * 0.4f, r * 0.82f, r * 1.1f, t.Pelaje, t.Pelaje.Sombra(0.4f)); if (i % 2 == 0) p.Curva(x - r * 0.6f, y + r * 1.3f, x - r * 1.5f, y + r * 0.4f, x - r * 1.1f, y - r * 0.9f - b, r * 0.42f, r * 0.34f, t.Pelaje.Sombra(0.15f)); Muneco.Cabeza(p, t, x, y - b, r, c); }
        }
    }
}
