using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>Bajo el techo de la bencinera: el rival de frente y tú de espalda.</summary>
    sealed class ECornetes : Escena
    {
        static readonly string[] gente = { "tuto", "prato", "colado1", "beals", "colado3", "risv", "colado2" }; Traje riv; float corre, baja; string frase = ""; float tf = 9f;
        Cornetes C { get { return (Cornetes)O.J; } } int Vinieron;
        protected override void Preparar() { riv = O.De(C.Rival); }
        protected override void Mover(float dt) { tf += dt; Cornetes c = C; float mx = c.Quite == 2 ? 0f : c.Quite * 190f, my = c.Quite == 2 ? 120f : c.Quite != 0 ? 16f : 0f; corre = Mate.Amort(corre, mx, 22f, dt); baja = Mate.Amort(baja, my, 22f, dt); }
        void Dice(string s) { frase = s; tf = 0f; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "aviso": Vinieron++; O.Suena("mini_aviso"); break; case "quite": O.Suena("paso"); O.Tirar(Obra.Tipo.Polvo, n.X, 600f, 5, 200f, Pal.Miel.Con(0.5f), 20f); break; case "amague": Dice("¡Uuuh, caíste!"); break;
                case "esquivo": O.Gritar(n.N >= 3f ? "¡INTOCABLE!" : "¡PEGA!", 600f, 120f, Pal.Verde.Luz(0.3f), 66f, 0.6f); O.Suena("mini_bien"); break; case "vendido": O.Gritar("¡AMAGUE!", 600f, 400f, Pal.Ambar, 60f); O.Suena("risa"); break; case "choca": O.Gritar("¡GUARDIA!", 600f, 330f, Pal.Crema, 44f, 0.5f); O.Suena("mini_mal"); O.Sacudir(0.3f); break;
                case "pego": O.Suena("golpe"); O.Sacudir(0.55f); O.Gritar(n.N > 1f ? "¡POF!" : "¡PAF!", n.X + 110f * C.Mano, n.Y - 60f, Pal.Miel, 84f, 0.5f); O.Tirar(Obra.Tipo.Estrella, n.X, n.Y, 12, 520f, Pal.Miel, 20f); O.Tirar(Obra.Tipo.Pelo, n.X, n.Y, 8, 420f, riv.Pelaje, 14f); break;
                case "mepegan": O.Suena("golpe"); O.Suena("mini_mal"); O.Sacudir(1f); O.Gritar("¡PLOP!", 600f, 470f, Pal.Rojo.Luz(0.2f), 90f, 0.6f); O.Tirar(Obra.Tipo.Estrella, n.X, n.Y, 14, 560f, Pal.Crema, 20f); O.Tirar(Obra.Tipo.Pelo, n.X, n.Y, 10, 420f, Yo.Pelaje, 14f); Dice(C.Recibidos == 1 ? "¿Qué mirai?" : C.Recibidos == 2 ? "¿Te colaste?" : "Aquí los turnos los doy yo"); break;
                case "ko": O.Suena("campana"); O.Sacudir(1f); O.Gritar("¡K.O.!", 600f, 250f, Pal.Miel, 150f, 1.2f); O.Tirar(Obra.Tipo.Estrella, 600f, 230f, 30, 760f, Pal.Miel, 26f); Dice("Ya, si era una talla"); break;
            }
        }
        public override void Teclas(List<Tecla> l)
        {
            Cornetes c = C; bool ense = Vinieron <= 3 && c.F == Cornetes.Paso_.Avisa && c.Quite == 0, ab = c.F == Cornetes.Paso_.Abierto; l.Add(K("A", "esquiva", M.A, ense && c.Viene > 0)); l.Add(K("S", "agáchate", M.S, ense && c.Viene == 0)); l.Add(K("D", "esquiva", M.D, ense && c.Viene < 0)); l.Add(K("Espacio", "pega", M.Accion, ab));
        }
        public override void Pintar(Pincel p)
        {
            Cornetes c = C; p.Nivel(0); Cielo(p, 360f, new Tono(30, 18, 52), new Tono(150, 62, 70)); Cerros(p, 372f, new Tono(56, 28, 60));
            // techo de la bencinera, surtidores y piso
            p.Fondo(-60f, 360f, 1320f, 360f, new Tono(126, 74, 72), new Tono(70, 38, 58)); p.Caja(-80f, 26f, 1360f, 66f, 4f, new Tono(250, 236, 208), new Tono(214, 178, 150)); p.Caja(-80f, 78f, 1360f, 20f, 2f, Pal.Rojo); for (int i = 0; i < 5; i++) { float x = 120f + i * 240f; p.Caja(x - 56f, 95f, 112f, 9f, 4f, Pal.Blanco); p.Foco(x, 104f, 56f, x, 560f, 230f, new Tono(255, 236, 190, 62)); p.Halo(x, 102f, 130f, 46f, Pal.Miel.Con(0.55f)); }
            p.Caja(56f, 96f, 26f, 330f, 3f, new Tono(206, 176, 160), new Tono(150, 108, 112)); p.Caja(1118f, 96f, 26f, 330f, 3f, new Tono(206, 176, 160), new Tono(150, 108, 112)); foreach (float x in new[] { 180f, 1020f }) { p.Caja(x - 44f, 226f, 88f, 190f, 14f, Pal.Rojo.Luz(0.1f), Pal.Rojo.Sombra(0.25f)); p.Caja(x - 32f, 244f, 64f, 44f, 6f, Pal.Turquesa.Sombra(0.4f)); p.Texto("BENCINA", x, 266f, 13f, Pal.Crema); }
            Publico(p, gente, 250f, 950f, 330f, 34f, 16f, 0.38f); p.Halo(600f, 588f, 440f, 74f, Pal.Miel.Con(0.35f));
            Rival(p, c); Mio(p, c);
            // aguante del rival arriba y mis caras abajo
            for (int i = 0; i < c.Aguante; i++) { float x = 600f + (i - (c.Aguante - 1) * 0.5f) * 40f; bool va = i >= c.Aguante - c.Dano; p.Estrella(x, 58f, 19f, 5, 0.5f, 0f, Pal.Tinta); p.Estrella(x, 58f, 14f, 5, 0.5f, va ? T * 2f : 0f, va ? Pal.Tinta.Luz(0.2f) : Pal.Miel); }
            p.Caja(24f, 566f, 214f, 72f, 26f, Pal.Negro.Con(0.55f)); for (int i = 0; i < Cornetes.MaxRecibidos; i++) p.Corazon(56f + i * 50f, 604f, i < c.VidasMias ? 20f + (c.VidasMias == 1 ? 3f * Mate.Sen(T * 12f) : 0f) : 15f, i < c.VidasMias ? Pal.Rojo : Pal.Crema.Con(0.22f));
            if (tf < 1.5f) { p.Nivel(1); Globo(p, frase, 850f, 150f, 30f, 300f, 700f, 218f); p.Nivel(0); }
        }
        void Rival(Pincel p, Cornetes c)
        {
            float v = c.Viene, u = c.F == Cornetes.Paso_.Avisa ? Mate.Uno(c.TF / c.Aviso) : 0f, sube = c.F == Cornetes.Paso_.Avisa ? Mate.Suave(u * 3f) : c.F == Cornetes.Paso_.Amaga ? 1f - Mate.Uno(c.TF * 9f) : 0f, tira = c.TGolpe < 0.22f ? 1f - c.TGolpe / 0.22f : 0f; bool ab = c.F == Cornetes.Paso_.Abierto, ko = O.J.Termino && c.Dano >= c.Aguante; if (ab && c.TF < 0.2f) tira = 1f - c.TF / 0.2f;
            Pose q = Pose.Parado(600f + 6f * Mate.Sen(T * 6f), 560f, 2.05f); q.Sube = 3f * Math.Abs(Mate.Sen(T * 6f)); q.IX = -27f; q.IY = -128f; q.DX = 27f; q.DY = -128f; q.C = new Cara { Ojo = 0.55f, Ceja = -1f, Rubor = 0.8f, Boca = Boca.Dientes }; q.Inclina = -0.10f * v * sube; float rec = c.TPegue < 0.18f ? 1f - c.TPegue / 0.18f : 0f;
            // el hombro que sube es el golpe que viene; recto = las dos manos bajan
            if (v == 0f) { q.IX = Mate.Mezcla(q.IX, -40f, sube); q.DX = Mate.Mezcla(q.DX, 40f, sube); q.IY = Mate.Mezcla(q.IY, -56f, sube); q.DY = Mate.Mezcla(q.DY, -56f, sube); q.Sube -= 10f * sube; } else if (v < 0f) { q.IX = Mate.Mezcla(q.IX, -92f, sube); q.IY = Mate.Mezcla(q.IY, -196f, sube); } else { q.DX = Mate.Mezcla(q.DX, 92f, sube); q.DY = Mate.Mezcla(q.DY, -196f, sube); }
            if (sube > 0f) q.C.MiraX = v * 0.6f; if (tira > 0f && v != 0f) { q.Inclina = 0.16f * v * -1f * tira; }
            if (ab) { q.C = new Cara { Ojo = 0.9f, Ceja = 1f, Boca = Boca.Abierta, Abre = 0.7f, Mareado = c.TPegue < 0.4f, Rubor = 0.8f }; q.IX = -62f; q.IY = -66f; q.DX = 62f; q.DY = -66f; q.Inclina = 0.13f * Mate.Sen(T * 9f); q.X += 24f * (v == 0f ? 0f : -v); }
            if (rec > 0f) { q.GiroCabeza = 0.5f * c.Mano * rec; q.C.Cachete = -c.Mano * rec; q.Aplasta = -0.08f * rec; } if (ko) { q.C.Mareado = true; q.C.Boca = Boca.Abierta; q.C.Abre = 1f; q.Inclina = 0.3f * Mate.Sen(T * 5f); }
            Sombra(p, 600f, 566f, 170f, 30f); Muneco.Cuerpo(p, riv, q); p.Meter(); p.Mover(q.X, q.Y); p.Escalar(q.E); p.Girar(q.Inclina); Guante(p, q.IX, q.IY, 17f + (v < 0f ? 5f * sube : 0f)); Guante(p, q.DX, q.DY, 17f + (v > 0f ? 5f * sube : 0f)); p.Sacar();
            if (sube > 0.05f && c.F == Cornetes.Paso_.Avisa) { float x = 600f + v * 190f, y = v == 0f ? 470f : 178f; p.Halo(x, y, 90f, 90f, Pal.Rojo.Con(0.75f * sube)); float z = 0.8f + 0.25f * Mate.Sen(T * 30f); p.Estrella(x + v * 40f, y - 50f, 40f * z, 8, 0.6f, T * 3f, Pal.Rojo); p.Texto("!", x + v * 40f, y - 49f, 46f, Pal.Crema); }
            if (tira > 0f) { float x = v == 0f ? 600f : 600f + v * 150f * (1f - 0.5f * tira), y = 380f + 100f * tira, r = 46f + 34f * tira; if (v != 0f) p.Curva(600f + v * 70f, 330f, 600f + v * 260f, 330f, x, y, 44f, 56f, new Tono(176, 48, 60)); Guante(p, x, y, r); }
            if (ab || ko) for (int i = 0; i < 4; i++) { float a = T * 4f + i * Mate.PI * 0.5f; p.Estrella(q.X + Mate.Cos(a) * 118f, 112f + Mate.Sen(a) * 24f, 15f, 5, 0.5f, a, Pal.Miel); }
        }
        // guantes de cocina: se leen de lejos y duelen menos
        static void Guante(Pincel p, float x, float y, float r) { p.Elipse(x, y, r * 1.12f, r * 1.12f, Pal.Vino.Sombra(0.4f)); p.Elipse(x, y, r, r, Pal.Miel.Luz(0.25f), Pal.Ambar.Sombra(0.12f)); p.Curva(x - r * 0.45f, y - r * 0.2f, x, y - r * 0.45f, x + r * 0.45f, y - r * 0.2f, r * 0.14f, Pal.Ladrillo); }
        void Mio(Pincel p, Cornetes c)
        {
            float x = 600f + corre, y = 590f + baja, gol = c.TGolpe < 0.3f ? 1f - c.TGolpe / 0.3f : 0f, peg = c.TPegue < 0.16f ? Mate.Sen(c.TPegue / 0.16f * Mate.PI) : 0f, cho = c.TChoque < 0.16f ? Mate.Sen(c.TChoque / 0.16f * Mate.PI) : 0f; float gi = corre / 190f * 0.28f - gol * c.Viene * 0.35f; p.Meter(); p.Mover(x, y); p.Girar(gi); p.Escalar(1f, 1f - 0.12f * gol);
            float g0 = Math.Max(peg, cho); for (int s = -1; s <= 1; s += 2) { bool est = s == c.Mano; float k = est ? g0 : 0f, hx = s * Mate.Mezcla(128f, 30f, k), hy = Mate.Mezcla(-30f, cho > 0f ? -250f : -360f, k); p.Curva(s * 84f, 60f, s * 170f, 20f, hx, hy, 50f, 40f - 10f * k, Yo.Pelaje.Sombra(0.15f)); Muneco.Puno(p, hx, hy, 40f - 6f * k, Yo.Segundo); }
            p.Elipse(0f, 96f, 120f, 80f, Yo.Pelaje, Yo.Pelaje.Sombra(0.3f)); Cara q = new Cara { Ojo = 0.5f, Giro = Mate.PI + corre / 190f * 0.5f }; p.Halo(0f, -4f, 128f, 128f, Pal.Miel.Con(0.35f)); Muneco.Cabeza(p, Yo, 0f, 4f, 88f, q); if (c.Trabado > 0f) for (int i = 0; i < 3; i++) { float a = T * 6f + i * 2.1f; p.Estrella(Mate.Cos(a) * 90f, -92f + Mate.Sen(a) * 18f, 15f, 5, 0.5f, a, Pal.Crema); } p.Sacar();
        }
    }

    /// <summary>Tercer tiempo en la cancha: dos montones, de lado.</summary>
    sealed class EScrum : Escena
    {
        Traje riv; Traje[] mios; float tiempoPaso; Scrum S { get { return (Scrum)O.J; } } string orden = ""; float to = 9f, pos;
        protected override void Preparar() { riv = O.De(S.Rival); int n = Mate.Limitar(1 + (int)Math.Round((S.Fuerza - 1f) / 0.25f), 1, 4); string[] ids = { "", "prato", "lillo", "beals" }; mios = new Traje[n]; for (int i = 0; i < n; i++) mios[i] = i == 0 ? Yo : O.De(ids[i] == Yo.Id ? "tuto" : ids[i]); }
        protected override void Mover(float dt) { to += dt; tiempoPaso += dt; pos = Mate.Amort(pos, S.Pos, 14f, dt); }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "agachense": orden = "Agáchense..."; to = 0f; O.Suena("mini_aviso"); break; case "toquen": orden = "Toquen..."; to = 0f; O.Suena("mini_aviso"); break; case "ya": orden = "¡YA!"; to = 0f; O.Suena("silbato"); O.Sacudir(0.8f); O.Gritar("¡YA!", 600f, 250f, Pal.Miel, 130f, 0.6f); break; case "anticipado": O.Gritar("¡Antes no!", 600f, 330f, Pal.Rojo.Luz(0.2f), 60f); O.Suena("mini_mal"); break;
                case "paso": O.Suena("paso"); tiempoPaso = 0f; O.Tirar(Obra.Tipo.Polvo, 330f + pos * 230f, 560f, 5, 240f, new Tono(150, 104, 66), 24f, -0.8f, -0.3f); break; case "pasolento": O.Suena("paso"); O.Gritar("lento", 330f, 600f, Pal.Crema, 30f, 0.35f); break; case "resbala": O.Suena("tropiezo"); O.Gritar("¡patina!", 330f, 596f, Pal.Rojo.Luz(0.2f), 40f, 0.4f); break;
                case "infla": O.Suena("mini_aviso"); break; case "aguanto": O.Gritar("¡AGUANTÓ!", 600f, 230f, Pal.Verde.Luz(0.2f), 68f); O.Suena("mini_bien"); O.Sacudir(0.4f); break; case "cedio": O.Gritar("¡PARA ATRÁS!", 600f, 230f, Pal.Rojo.Luz(0.2f), 68f); O.Suena("golpe"); O.Sacudir(0.9f); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Scrum s = S; bool in_ = s.Infla > 0; l.Add(K("A", "", M.A, s.Vale && !in_ && s.Pie >= 0 && s.TPaso > 0.16f)); l.Add(K("D", "una y una, parejo", M.D, s.Vale && !in_ && s.Pie <= 0 && s.TPaso > 0.16f)); l.Add(K("Espacio", "aguanta el empujón", M.Accion, in_)); }
        public override void Pintar(Pincel p)
        {
            Scrum s = S; p.Nivel(0); Cielo(p, 340f, new Tono(26, 20, 54), new Tono(118, 58, 84)); Cerros(p, 336f, new Tono(52, 30, 66)); foreach (float x in new[] { 90f, 1110f }) { p.Linea(x, 340f, x, 70f, 9f, Pal.Noche.Luz(0.2f)); p.Caja(x - 52f, 44f, 104f, 34f, 6f, Pal.Noche.Luz(0.25f)); for (int i = 0; i < 3; i++) p.Circulo(x - 32f + i * 32f, 61f, 12f, Pal.Crema); p.Halo(x, 61f, 230f, 170f, Pal.Miel.Con(0.6f)); }
            // arco en H, pasto y líneas
            p.Fondo(-60f, 334f, 1320f, 400f, new Tono(76, 118, 62), new Tono(40, 66, 48)); for (int i = -1; i < 9; i++) if (i % 2 == 0) p.Cuatro(i * 160f - 20f, 336f, i * 160f + 120f, 336f, i * 190f + 30f, 700f, i * 190f - 160f, 700f, new Tono(94, 140, 72, 120), new Tono(60, 92, 56, 120)); foreach (float x in new[] { 176f, 1024f }) p.Linea(x < 600f ? x + 26f : x - 26f, 350f, x, 640f, 9f, Pal.Crema.Con(0.8f)); p.Linea(600f, 350f, 600f, 640f, 7f, Pal.Crema.Con(0.45f));
            Publico(p, new[] { "colado4", "tuto", "risv", "colado5", "beals", "colado6", "abdo", "colado7" }, 210f, 990f, 306f, 26f, 12f, 0.42f);
            float cx = 600f + pos * 330f, tie = s.Vale ? Mate.Sen(T * 20f) * 3f : 0f, inf = s.Infla == 1 ? Mate.Uno(s.TInfla / Scrum.AvisoInfla) : s.Infla == 2 ? 1f : 0f, junta = s.Vale ? 0f : Mate.Mezcla(70f, 26f, Mate.Uno(s.T / 1.2f)); Sombra(p, cx, 556f, 420f, 34f);
            if (inf > 0f) p.Halo(cx + 190f, 420f, 300f * inf, 240f * inf, Pal.Rojo.Con(0.6f)); Monton(p, mios, cx - junta + tie, -1f, 1f, s.Aguantando ? 0.16f : 0f, s.Pie, s.TResbalon < 0.25f); Traje[] ellos = { riv, riv, riv, riv }; Monton(p, ellos, cx + junta - tie, 1f, 1f + 0.2f * inf, 0f, (int)(T * 4f) % 2 == 0 ? 1 : -1, false);
            if (s.Vale && !O.J.Termino) O.Sacudir(0.05f);
            // barra de posición: el balón entre las dos líneas
            p.Caja(250f, 34f, 700f, 34f, 17f, Pal.Negro.Con(0.55f)); p.Caja(256f, 40f, 344f + 344f * pos, 22f, 11f, Pal.Verde); p.Caja(600f + 344f * pos, 40f, 344f - 344f * pos, 22f, 11f, Pal.Rojo); p.Meter(); p.Mover(600f + 344f * pos, 51f); p.Girar(pos * 6f); p.Elipse(0f, 0f, 33f, 22f, new Tono(170, 92, 52), new Tono(110, 52, 40)); p.Linea(-13f, 0f, 13f, 0f, 3f, Pal.Crema); for (int i = -1; i <= 1; i++) p.Linea(i * 7f, -5f, i * 7f, 5f, 3f, Pal.Crema); p.Sacar();
            // metrónomo: hay que pisar cuando el puntito está en lo verde
            if (s.Vale && inf <= 0f) { float x0 = 390f, w = 420f, k = w / 0.55f, u = Math.Min(0.55f, s.TPaso); p.Caja(x0 - 9f, 598f, w + 18f, 40f, 20f, Pal.Negro.Con(0.6f)); p.Caja(x0, 606f, w, 24f, 12f, Pal.Rojo.Sombra(0.2f)); p.Caja(x0 + Scrum.Rapido * k, 606f, w - Scrum.Rapido * k, 24f, 10f, Pal.Ambar); p.Caja(x0 + Scrum.Rapido * k, 606f, (Scrum.Lento - Scrum.Rapido) * k, 24f, 6f, Pal.Verde); p.Circulo(x0 + u * k, 618f, 19f, Pal.Tinta); p.Circulo(x0 + u * k, 618f, 14f, Pal.Crema); p.Texto(s.Pie <= 0 ? "D" : "A", x0 + u * k, 619f, 20f, Pal.Tinta); }
            if (inf > 0f) { p.Nivel(1); float z = 1f + 0.06f * Mate.Sen(T * 24f); p.Texto(s.Infla == 1 ? "¡SE INFLAN!" : "¡AGUANTA!", 600f, 170f, 74f, s.Infla == 1 ? Pal.Ambar : Pal.Rojo.Luz(0.15f), 0, z, Pal.Negro); Obra.Teclon(p, "Espacio", 600f, 596f, 190f, 62f, M.Accion, true, T); p.Nivel(0); }
            if (!s.Vale) { p.Nivel(1); Globo(p, orden == "" ? "A la cuenta..." : orden, 600f, 180f, 50f, 600f, 600f, 270f, orden == "Toquen..."); p.Nivel(0); }
        }
        void Monton(Pincel p, Traje[] g, float cx, float lado, float infla, float baja, int pie, bool resbala)
        {
            // de lado, agachados: cabeza al medio y patas para atrás. Los de atrás primero
            for (int i = g.Length - 1; i >= 0; i--)
            {
                Traje t = g[i]; float fx = cx + lado * (84f + (i / 2) * 118f), fy = 548f - (i % 2) * 42f, e = 1.12f * infla * (1f - 0.05f * (i % 2)), pa = tiempoPaso < 0.2f && lado < 0f ? 1f - tiempoPaso / 0.2f : 0f, sw = Mate.Sen(T * 11f + i) * 4f; p.Meter(); p.Mover(fx, fy); p.Escalar(-lado * e, e); Tono os = t.Pelaje.Sombra(0.22f);
                float p1 = pie < 0 ? 30f * pa : 0f, p2 = pie > 0 ? 30f * pa : 0f, res = resbala ? 26f : 0f; p.Curva(-62f, -52f + baja * 60f, -96f, -26f, -112f + p1 - res, -8f, 25f, 20f, os); p.Curva(-46f, -48f + baja * 60f, -66f, -18f, -78f + p2 - res, -8f, 25f, 20f, os); p.Elipse(-106f + p1 - res, -7f, 19f, 10f, t.Segundo.Sombra(0.1f)); p.Elipse(-72f + p2 - res, -7f, 19f, 10f, t.Segundo);
                p.Meter(); p.Mover(-34f, -74f + baja * 50f + sw * 0.4f); p.Girar(1.28f); p.Escalar(1.02f); TorsoLado(p, t); p.Sacar(); p.Curva(-4f, -86f + baja * 40f, 30f, -110f, 52f, -84f + baja * 30f, 20f, 16f, t.Ropa == Ropa.Rugby ? new Tono(122, 30, 44) : t.Pelaje.Sombra(0.1f)); Muneco.Puno(p, 52f, -84f + baja * 30f, 15f, t.Segundo);
                Cara c = new Cara { Ojo = 0.45f, Ceja = -1f, Boca = Boca.Dientes, Giro = 0.62f, Rubor = 1f, Cerrado = baja > 0f || infla > 1.1f }; Muneco.Cabeza(p, t, 14f, -92f + baja * 46f + sw * 0.5f, 40f, c); p.Sacar();
            }
        }
        static void TorsoLado(Pincel p, Traje t)
        {
            p.Pelusa(0f, 0f, 33f, 46f, 0.1f, 5f, 40, t.Semilla, t.Pelaje.Sombra(0.1f), t.Pelaje.Sombra(0.34f)); if (t.Ropa == Ropa.Rugby) { Tono r = new Tono(122, 30, 44), w = new Tono(240, 230, 210); p.Huevo(0f, 0f, 35f, 47f, 0.1f, r.Luz(0.1f), r.Sombra(0.2f)); for (int i = 0; i < 3; i++) p.Linea(-31f + i * 2f, -22f + i * 22f, 31f - i, -22f + i * 22f, 9f, w); } else p.Huevo(0f, 0f, 33f, 46f, 0.1f, t.Pelaje.Luz(0.08f), t.Pelaje.Sombra(0.22f));
        }
    }

    /// <summary>La línea de tiza y el paco al fondo.</summary>
    sealed class EDerecho : Escena
    {
        Traje paco; float cono; string frase = "Camine derechito"; float tf; Derecho D { get { return (Derecho)O.J; } }
        protected override void Preparar() { paco = O.De(D.Mira); }
        protected override void Mover(float dt) { tf += dt; cono += dt; }
        public override void AlNota(in Nota n) { if (n.Clave != "afuera") return; O.Suena("silbato"); O.Sacudir(0.8f); O.Gritar("¡PISÓ AFUERA!", 600f, 250f, Pal.Rojo.Luz(0.2f), 74f); O.Tirar(Obra.Tipo.Polvo, n.X, n.Y, 14, 320f, Pal.Crema, 26f); frase = D.Salidas == 1 ? "Una cerveza, ¿no?" : "Ese no es el cono"; tf = 0f; }
        public override void Teclas(List<Tecla> l) { Derecho d = D; float q = d.Incl + 0.4f * d.Vel; l.Add(K("A", "te endereza a la izquierda", M.A, q > 0.3f)); l.Add(K("D", "te endereza a la derecha", M.D, q < -0.3f)); }
        // el camino en perspectiva: u = 0 a los pies, 1 en el horizonte; la línea hace curvas que no existen
        float Cx(float u) { return 600f + (Mate.Sen(u * 5f + T * 1.1f) * 60f + Mate.Sen(u * 9f - T * 0.7f) * 24f) * u * (1f - u) * 2.2f * (0.4f + D.N); }
        static float Y(float u) { return 640f - 360f * (float)Math.Pow(u, 0.62f); }
        public override void Pintar(Pincel p)
        {
            Derecho d = D; p.Nivel(0); Cielo(p, 290f, new Tono(28, 20, 56), new Tono(142, 64, 82)); Cerros(p, 286f, new Tono(54, 28, 62)); p.Fondo(-60f, 280f, 1320f, 420f, new Tono(84, 66, 82), new Tono(56, 40, 60)); p.Cuatro(470f, 280f, 730f, 280f, 1330f, 700f, -130f, 700f, new Tono(104, 80, 92), new Tono(74, 54, 74));
            // patrulla con baliza
            float ba = Mate.Sen(T * 8f); p.Halo(955f, 230f, 260f, 180f, (ba > 0f ? new Tono(90, 230, 120) : Pal.Ambar).Con(0.5f)); p.Caja(846f, 258f, 230f, 72f, 18f, new Tono(236, 232, 214), new Tono(188, 176, 176)); p.Cuatro(888f, 258f, 916f, 212f, 1012f, 212f, 1044f, 258f, new Tono(70, 96, 104), new Tono(40, 52, 70)); p.Caja(846f, 288f, 230f, 17f, 2f, new Tono(48, 116, 70)); p.Caja(932f, 198f, 62f, 16f, 7f, ba > 0f ? new Tono(120, 255, 140) : Pal.Ambar); foreach (float x in new[] { 896f, 1026f }) { p.Circulo(x, 330f, 25f, Pal.Negro); p.Circulo(x, 330f, 11f, new Tono(170, 160, 160)); }
            // tiza por tramos, que se arranca
            float paso = (d.T * 0.5f) % 0.12f; for (int i = 0; i < 9; i++) { float u0 = i * 0.12f - paso, u1 = u0 + 0.082f; if (u1 < 0f || u0 > 0.95f) continue; u0 = Math.Max(0f, u0); u1 = Math.Min(0.96f, u1); float w0 = 13f * (1f - u0) + 1.5f, w1 = 13f * (1f - u1) + 1.5f; p.Cuatro(Cx(u0) - w0, Y(u0), Cx(u1) - w1, Y(u1), Cx(u1) + w1, Y(u1), Cx(u0) + w0, Y(u0), Pal.Crema); }
            for (int i = 0; i < 4; i++) for (int s = -1; s <= 1; s += 2) { float u = (i * 0.24f - d.T * 0.10f % 0.24f) + 0.05f; if (u < 0.02f) continue; Cono(p, Cx(u) + s * (420f * (1f - u) + 60f) * (s > 0 && i == 1 ? 1f - 0.12f * Mate.Uno(Mate.Sen(cono * 0.8f)) : 1f), Y(u), 1f - u * 0.75f); }
            // el paco toma nota
            Pose q = Pose.Parado(212f, 560f, 1.45f); q.IX = -18f; q.IY = -98f; q.DX = 34f; q.DY = -110f + 5f * Mate.Sen(T * 9f); q.C = new Cara { Ojo = 0.6f, Ceja = -0.6f, MiraX = 0.9f, Boca = d.Salidas > 0 ? Boca.Dientes : Boca.Recta }; Sombra(p, 212f, 564f, 96f, 18f); Muneco.Cuerpo(p, paco, q); p.Meter(); p.Mover(186f, 420f); p.Girar(-0.15f); p.Caja(-26f, -34f, 52f, 66f, 5f, new Tono(150, 96, 60)); p.Caja(-21f, -26f, 42f, 54f, 3f, Pal.Crema); for (int i = 0; i < 4; i++) p.Linea(-14f, -15f + i * 11f, 14f, -15f + i * 11f, 3f, i < d.Salidas ? Pal.Rojo : Pal.Tinta.Con(0.35f)); p.Sacar();
            // yo, de espalda
            float inc = d.Incl / Math.Max(0.6f, d.Limite), bra = Mate.Limitar(inc + d.Vel * 0.3f, -1.3f, 1.3f), an = Mate.Sen(T * 9f); Pose y = Pose.Parado(600f + inc * 118f, 618f, 1.55f); y.Espalda = true; y.Inclina = inc * 0.62f; y.GiroCabeza = -inc * 0.35f; y.Sube = Math.Abs(an) * 5f; y.PIX = -15f; y.PDX = 15f; y.PIY = Math.Max(0f, an) * -16f; y.PDY = Math.Max(0f, -an) * -16f; y.IX = -88f; y.DX = 88f; y.IY = -112f + bra * 52f; y.DY = -112f - bra * 52f; if (d.Afuera) { y.C.Ojo = 1f; y.IY = y.DY = -190f; } Sombra(p, 600f + inc * 90f, 624f, 110f, 20f); Muneco.Cuerpo(p, Yo, y);
            // nivel de equilibrio sobre la cabeza
            p.Nivel(1); float ox = 600f, oy = 222f, r = 150f; p.Anillo(ox, oy, r, 40f, Pal.Negro.Con(0.5f), Mate.PI * 1.14f, Mate.PI * 1.86f); p.Anillo(ox, oy, r, 28f, Pal.Rojo, Mate.PI * 1.16f, Mate.PI * 1.84f); p.Anillo(ox, oy, r, 28f, Pal.Ambar, Mate.PI * 1.25f, Mate.PI * 1.75f); p.Anillo(ox, oy, r, 28f, Pal.Verde, Mate.PI * 1.36f, Mate.PI * 1.64f); float a = Mate.PI * (1.5f + 0.33f * Mate.Limitar(inc, -1f, 1f)); p.Linea(ox + Mate.Cos(a) * 92f, oy + Mate.Sen(a) * 92f, ox + Mate.Cos(a) * 172f, oy + Mate.Sen(a) * 172f, 11f, Pal.Tinta); p.Linea(ox + Mate.Cos(a) * 92f, oy + Mate.Sen(a) * 92f, ox + Mate.Cos(a) * 172f, oy + Mate.Sen(a) * 172f, 5f, Pal.Crema);
            for (int i = 0; i < d.MaxSalidas; i++) { float x = 1010f + i * 56f; p.Circulo(x, 604f, 25f, Pal.Negro.Con(0.55f)); if (i < d.Salidas) { p.Linea(x - 11f, 593f, x + 11f, 615f, 8f, Pal.Rojo); p.Linea(x + 11f, 593f, x - 11f, 615f, 8f, Pal.Rojo); } else p.Circulo(x, 604f, 13f, Pal.Verde); }
            if (tf < 2.2f) Globo(p, frase, 236f, 178f, 30f, 260f, 214f, 262f); p.Nivel(0);
        }
        void Cono(Pincel p, float x, float y, float e) { p.Meter(); p.Mover(x, y); p.Escalar(e); p.Elipse(0f, 0f, 30f, 8f, new Tono(200, 74, 32)); p.Cuatro(-19f, -2f, -5f, -62f, 5f, -62f, 19f, -2f, new Tono(255, 132, 46), new Tono(222, 84, 34)); p.Cuatro(-13.5f, -25f, -9.5f, -42f, 9.5f, -42f, 13.5f, -25f, Pal.Crema); p.Sacar(); }
    }
}
