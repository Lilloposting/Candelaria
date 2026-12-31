using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>Cuánto tienes abierto el ojo y para dónde se te va la cabeza. Los párpados y la calle son 3D.</summary>
    sealed class EBanquita : Escena
    {
        float abre = 0.7f; Banquita B { get { return (Banquita)O.J; } }
        protected override void Mover(float dt) { abre = Mate.Amort(abre, B.Abre, 20f, dt); }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "toque": O.Suena("mini_toque"); break; case "seco": O.Suena("mini_mal"); O.Gritar("¡Ojo seco! Suelta", 600f, 220f, Pal.Rojo.Luz(0.2f), 62f, 1f); O.Sacudir(0.4f); break; case "cabeza": O.Suena("mini_aviso"); break; case "enderezo": O.Suena("mini_bien"); O.Gritar("¡Derecho!", 600f, 240f, Pal.Verde.Luz(0.3f), 54f, 0.5f); break; case "cabeceo": O.Suena("golpe"); O.Sacudir(0.9f); O.Gritar("¡Cabezazo!", 600f, 260f, Pal.Rojo.Luz(0.2f), 68f); break;
                case "malacabeza": O.Suena("tropiezo"); O.Sacudir(0.3f); O.Gritar("¡Para el otro lado!", 600f, 240f, Pal.Crema, 40f, 0.5f); break; case "codazo": O.Suena("golpe"); O.Sacudir(0.7f); Sitio c = O.Donde("codo", 960f, 440f); O.Gritar("¡Codazo!", Math.Min(980f, c.X - 40f), c.Y - 40f, Pal.Miel, 60f); O.Tirar(Obra.Tipo.Estrella, c.X, c.Y, 9, 420f, Pal.Miel, 18f); break; case "latido": O.Suena("latido"); break; case "pesado": O.Suena("bostezo"); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Banquita b = B; l.Add(K("Espacio", b.Sequedad > 0f ? "¡no toques, está seco!" : "de a poquito: abre el ojo", M.Accion, b.Abre < 0.42f && b.Sequedad <= 0f && b.Cabeza == 0)); l.Add(K("A", "", M.A, b.Cabeza > 0)); l.Add(K("D", "la cabeza", M.D, b.Cabeza < 0)); }
        public override void Pintar(Pincel p)
        {
            Banquita b = B; p.Nivel(0); float leo = Mate.Uno((abre - 0.4f) * 5f); Sitio pl = O.Donde("placa", 600f, 372f); if (leo > 0f) { p.Alfa = leo; p.Texto("Abdo durmió aquí", pl.X, pl.Y, 25f, Pal.Tinta); p.Alfa = 1f; }
            if (b.Pesado > 0f) for (int i = 0; i < 3; i++) p.Texto("z", 480f + i * 110f, 330f - 50f * i + 8f * Mate.Sen(T * 5f + i), 60f + i * 22f, Pal.Turquesa.Luz(0.4f), 0, 1f, Pal.Negro);
            // la franja buena: ni pelado ni cerrado
            p.Nivel(1); float x0 = 1120f, y0 = 120f, y1 = 560f, h = y1 - y0; p.Caja(x0 - 32f, y0 - 16f, 64f, h + 32f, 30f, Pal.Negro.Con(0.62f)); p.Caja(x0 - 21f, y0 - 6f, 42f, h + 12f, 20f, Pal.Rojo, Pal.Rojo.Sombra(0.2f)); p.Caja(x0 - 21f, y1 - h * Banquita.Seco, 42f, h * (Banquita.Seco - Banquita.Bajo), 5f, Pal.Verde.Luz(0.1f), Pal.Verde.Sombra(0.15f)); float ym = y1 - h * abre; p.Elipse(x0, ym, 42f, 27f, Pal.Tinta); p.Elipse(x0, ym, 36f, 21f * Mate.Limitar(0.25f + abre, 0f, 1f), Pal.Blanco); p.Circulo(x0, ym, 11f * Mate.Limitar(0.35f + abre, 0f, 1f), Pal.Tinta); p.Texto("PELADO", x0, y0 - 34f, 20f, Pal.Crema, 0, 1f, Pal.Negro); p.Texto("DORMIDO", x0, y1 + 34f, 20f, Pal.Crema, 0, 1f, Pal.Negro);
            if (b.Cabeza != 0) { float z = 1f + 0.07f * Mate.Sen(T * 26f); p.Meter(); p.Mover(600f, 210f); p.Escalar(z); p.Texto("¡Se te va la cabeza!", 0f, -70f, 50f, Pal.Ambar, 0, 1f, Pal.Negro); p.Flecha(-b.Cabeza * 120f, 14f, 58f, b.Cabeza > 0 ? 0 : 3, Pal.Miel); Obra.Teclon(p, b.Cabeza > 0 ? "A" : "D", b.Cabeza * 20f, 14f, 86f, 86f, false, true, T); p.Sacar(); } p.Nivel(0);
        }
    }

    /// <summary>Los carriles con sus flechas, a la derecha. La pista y el que baila son 3D, a la izquierda.</summary>
    sealed class EBaile : Escena
    {
        Baile B { get { return (Baile)O.J; } } float salto; static readonly Tono[] col = { new Tono(255, 128, 150), new Tono(255, 196, 70), new Tono(132, 214, 92), new Tono(84, 196, 220) }; static readonly string[] tec = { "A", "S", "W", "D" }; const float X0 = 706f, DX = 116f, YL = 540f;
        protected override void Mover(float dt) { salto = Math.Max(0f, salto - dt * 3f); }
        float Lx(int c) { return X0 + DX * B.Lugar[c]; }
        public override void AlNota(in Nota n)
        {
            int c = (int)n.N; switch (n.Clave)
            {
                case "pulso": O.Suena("pulso"); salto = 1f; break; case "medio": O.Suena("medio"); break; case "perfecto": O.Suena("mini_bien"); O.Tirar(Obra.Tipo.Estrella, Lx(c), YL, 8, 380f, col[c].Luz(0.3f), 16f); break; case "bien": O.Suena("mini_toque"); O.Tirar(Obra.Tipo.Estrella, Lx(c), YL, 3, 260f, col[c], 12f); break; case "aire": case "sepaso": if (n.Clave == "aire") O.Suena("mini_mal"); O.Sacudir(0.12f); break;
                case "racha": O.Suena("barra"); O.Gritar("¡" + c + " SEGUIDAS!", 340f, 230f, Pal.Miel, 60f, 1f); O.Tirar(Obra.Tipo.Confeti, 320f, 300f, 18, 560f, Pal.Miel, 12f); break; case "cruce": O.Suena("magia"); O.Gritar("¡Se cruzan!", 880f, 300f, Pal.Miel, 60f); break;
            }
        }
        public override void Teclas(List<Tecla> l) { bool[] b = { M.A, M.S, M.W, M.D }; Baile j = B; for (int i = 0; i < 4; i++) { bool ya = false; foreach (Baile.Flecha f in j.Flechas) if (f.Q == 0 && f.Carril == i && Math.Abs(f.T - j.T) < j.Bien) ya = true; l.Add(K(tec[i], i == 3 ? "cuando la flecha toque la raya" : "", b[i], ya)); } }
        public override void Pintar(Pincel p)
        {
            Baile b = B; float gol = (float)Math.Pow(1f - b.Pulso, 2f); p.Nivel(0);
            // carriles
            p.Caja(X0 - 72f, -40f, DX * 3f + 144f, 740f, 26f, Pal.Negro.Con(0.55f)); for (int c = 0; c < 4; c++) { float x = Lx(c), cr = b.PorCruzar && (c == b.CruceA || c == b.CruceB) ? 7f * Mate.Sen(T * 40f) : 0f, ap = Mate.Uno(1f - b.TCarril[c] * 5f); p.Fondo(x - 50f + cr, -60f, 100f, 740f, col[c].Con(0.05f), col[c].Con(0.26f + 0.4f * ap)); p.Circulo(x + cr, YL + 5f, 49f - 5f * ap, Pal.Negro.Con(0.6f)); p.Anillo(x + cr, YL, 43f - 5f * ap, 9f, col[c].Luz(ap * 0.6f)); p.Flecha(x + cr, YL, 25f - 4f * ap, c, col[c].Con(0.45f + 0.55f * ap)); }
            p.Caja(X0 - 60f, YL - 3f, DX * 3f + 120f, 6f, 3f, Pal.Crema.Con(0.5f + 0.5f * gol));
            for (int i = 0; i < b.Flechas.Count; i++) { Baile.Flecha f = b.Flechas[i]; float u = (f.T - b.T) / Baile.Vista; if (u > 1f) break; if (f.Q == 1 || f.Q == 2 || u < -0.14f) continue; float x = Lx(f.Carril), y = YL - u * (YL + 50f); bool med = Math.Abs(f.T / b.Golpe_ - (float)Math.Round(f.T / b.Golpe_)) > 0.2f; Tono t = f.Q == 3 ? new Tono(130, 110, 130) : col[f.Carril]; float r = med ? 33f : 39f; p.Circulo(x, y + 4f, r + 3f, Pal.Negro.Con(0.5f)); p.Circulo(x, y, r, Pal.Crema.Con(f.Q == 3 ? 0.3f : 1f)); p.Circulo(x, y, r - 5f, t.Luz(0.15f)); p.Flecha(x, y, r * 0.62f, f.Carril, Pal.Tinta); }
            p.Nivel(1); if (b.TJuicio < 0.45f) { float z = b.TJuicio < 0.08f ? 0.6f + 8f * b.TJuicio : 1.24f - 0.24f * Mate.Uno((b.TJuicio - 0.08f) * 10f); p.Texto(b.Juicio == 1 ? "¡PERFECTO!" : b.Juicio == 2 ? "Bien" : "Ups", X0 + DX * 1.5f, 440f, b.Juicio == 1 ? 58f : 46f, b.Juicio == 1 ? Pal.Miel : b.Juicio == 2 ? Pal.Crema : Pal.Rojo.Luz(0.2f), 0, z, Pal.Negro); } if (b.Racha > 2) { p.Texto(b.Racha.ToString(), 78f, 92f, 78f, b.Racha >= 8 ? Pal.Miel : Pal.Crema, 0, 1f + 0.1f * salto, Pal.Negro); p.Texto("seguidas", 78f, 142f, 23f, Pal.Crema, 0, 1f, Pal.Negro); }
            if (b.PorCruzar) p.Texto("¡ojo, se cruzan!", X0 + DX * 1.5f, 180f, 42f, Pal.Miel, 0, 1f + 0.06f * Mate.Sen(T * 25f), Pal.Negro); p.Nivel(0);
        }
    }

    /// <summary>El arco que dice cuánto empinar, alrededor de la jarra, y cómo van los dos.</summary>
    sealed class EFondo : Escena
    {
        Traje riv; FondoBlanco F { get { return (FondoBlanco)O.J; } } protected override void Preparar() { riv = O.De(F.Rival); }
        protected override void Mover(float dt) { if (O.Jugando && F.Zona > 0 && F.Lleno > 0f && O.Al() < 0.5f) { Sitio b = O.Donde("boca", 470f, 380f); O.Tirar(Obra.Tipo.Gota, b.X - 6f, b.Y + 14f, 1, 170f, Pal.Miel, 14f, 0f, 0.2f); } }
        public override void AlNota(in Nota n) { if (n.Clave == "trago") { O.Suena("tomar"); } else if (n.Clave == "chorro") { O.Suena("agua"); O.Gritar("¡a la polera!", 420f, 560f, Pal.Rojo.Luz(0.2f), 38f, 0.5f); } else if (n.Clave == "hipo") { O.Suena("eructo"); O.Sacudir(0.5f); O.Gritar("¡hip!", O.Donde("cabeza", 320f, 210f).X - 60f, O.Donde("cabeza", 320f, 210f).Y, Pal.Miel, 64f, 0.5f); } else if (n.Clave == "seco") { O.Suena("victoria"); O.Gritar("¡AL SECO!", 600f, 180f, Pal.Miel, 110f, 1f); O.Sacudir(0.4f); } }
        public override void Teclas(List<Tecla> l) { int z = F.Zona; l.Add(K("Espacio", z < 0 ? "mantén: empina" : z > 0 ? "¡suelta, se te cae!" : "así, justo ahí", M.Accion, z < 0 && !M.Accion)); }
        public override void Pintar(Pincel p)
        {
            FondoBlanco f = F;
            // arco de empinar alrededor de la jarra
            p.Nivel(1); Sitio bo = O.Donde("boca", 440f, 380f); float ox = bo.X + 20f, oy = bo.Y + 20f, r = 262f; float a0 = -1.42f, a1 = 0.62f; Func<float, float> A = v => Mate.Mezcla(a1, a0, v); p.Anillo(ox, oy, r, 46f, Pal.Negro.Con(0.6f), a0 - 0.05f, a1 + 0.05f); p.Anillo(ox, oy, r, 32f, new Tono(150, 120, 140), a0, a1); float id = Mate.Uno(f.Ideal), lo = Mate.Uno(id - f.Margen), hi = Mate.Uno(id + f.Margen); p.Anillo(ox, oy, r, 32f, Pal.Rojo, A(1f), A(hi)); p.Anillo(ox, oy, r, 38f, f.Zona == 0 ? Pal.Verde.Luz(0.25f) : Pal.Verde, A(hi), A(lo)); float an = A(f.Inclina), nx = Mate.Cos(an), ny = Mate.Sen(an), px = -ny, py = nx; p.Tres(ox + nx * (r + 34f), oy + ny * (r + 34f), ox + nx * (r + 74f) + px * 24f, oy + ny * (r + 74f) + py * 24f, ox + nx * (r + 74f) - px * 24f, oy + ny * (r + 74f) - py * 24f, Pal.Miel); p.Linea(ox + nx * (r - 24f), oy + ny * (r - 24f), ox + nx * (r + 40f), oy + ny * (r + 40f), 9f, Pal.Miel);
            p.Texto("se cae", ox + 26f, oy - r - 44f, 25f, Pal.Rojo.Luz(0.3f), 0, 1f, Pal.Negro); p.Texto("no baja", ox + 262f, oy + 196f, 23f, Pal.Crema, 0, 1f, Pal.Negro); if (f.AvisoHipo > 0f) p.Texto("¡viene un hipo!", 300f, 130f, 44f, Pal.Miel, 0, 1f + 0.1f * Mate.Sen(T * 40f), Pal.Negro);
            // las dos jarras, lado a lado: quién va ganando
            Barra(p, 818f, "TÚ", f.Lleno, Pal.Miel); Barra(p, 892f, "ÉL", f.LlenoRival, riv.Pelaje.Luz(0.15f)); p.Nivel(0);
        }
        static void Barra(Pincel p, float x, string s, float v, Tono c) { p.Caja(x - 32f, 380f, 64f, 230f, 18f, Pal.Negro.Con(0.6f)); p.Caja(x - 23f, 389f, 46f, 212f, 12f, Pal.Crema.Con(0.18f)); float h = 212f * Mate.Uno(v); if (h > 2f) { p.Caja(x - 23f, 601f - h, 46f, h, 12f, c.Luz(0.15f), c.Sombra(0.2f)); p.Caja(x - 23f, 601f - h - 7f, 46f, 15f, 7f, Pal.Crema); } p.Texto(s, x, 362f, 28f, Pal.Crema, 0, 1f, Pal.Negro); }
    }

    /// <summary>Los textos del cartón y del celular, y el aviso de cansancio.</summary>
    sealed class ETimbre : Escena
    {
        Timbre D { get { return (Timbre)O.J; } } static readonly string[] msj = { "Voy", "Ya bajo", "5 min", "Me estoy poniendo los crocs", "Ya ya ya", "No toquís" }; public const float CX = 520f, CY = 336f, R = 268f;
        public override void AlNota(in Nota n) { switch (n.Clave) { case "antojo": O.Suena("mini_aviso"); O.Gritar("¿Y si lo toco poquito?", CX, 120f, Pal.Miel, 48f, 0.9f); break; case "cansado": O.Suena("mini_mal"); O.Sacudir(0.5f); O.Gritar("¡Se te cansó el brazo!", CX, 560f, Pal.Rojo.Luz(0.2f), 46f); break; case "timbre": O.Suena("timbre"); O.Sacudir(1f); O.Gritar("¡DIIING DOOONG!", CX, 330f, Pal.Miel, 110f, 1.2f); break; case "contestan": O.Suena("mensaje"); O.Gritar("¿Aló?", 1000f, 220f, Pal.Verde.Luz(0.3f), 80f, 1f); break; } }
        public override void Teclas(List<Tecla> l) { Timbre d = D; bool ur = d.Dist < 0.45f; l.Add(K("WASD", "", M.A || M.D || M.W || M.S, ur)); l.Add(K("Mouse", "aleja el dedo del botón, sin quedarte en el borde", false)); }
        public override void Pintar(Pincel p)
        {
            Timbre d = D; p.Nivel(0); p.Texto("TIMBRE", CX, CY + R + 26f, 26f, Pal.Vino);
            p.Meter(); p.Mover(118f, 148f); p.Girar(-0.079f); string[] ca = { "El q toca", "el timbre", "PIERDE", "llamar x tel." }; for (int i = 0; i < 4; i++) p.Texto(ca[i], 2f, -54f + i * 38f, i == 2 ? 38f : 26f, i == 2 ? Pal.Rojo.Sombra(0.25f) : Pal.Tinta); p.Sacar();
            // la pantalla del celular
            p.Meter(); p.Mover(1022f, 344f); p.Circulo(0f, -176f, 34f, Pal.Miel); p.Texto(d.Casa.Length > 0 ? d.Casa.Substring(0, 1).ToUpperInvariant() : "?", 0f, -175f, 42f, Pal.Tinta); p.Texto(d.Casa, 0f, -116f, 32f, Pal.Crema); p.Texto((T % 1.5f) < 0.75f ? "Llamando..." : "Llamando", 0f, -86f, 21f, Pal.Turquesa.Luz(0.4f)); int nm = Math.Min(4, 1 + (int)(d.T / 2.8f)), pri = Math.Max(0, (int)(d.T / 2.8f) - 3); for (int i = 0; i < nm; i++) { string s = msj[(pri + i) % msj.Length]; float w = Math.Min(226f, Pincel.Mide(s, 21f) + 30f); p.Caja(-116f, -56f + i * 56f, w, 44f, 18f, Pal.Crema); p.Texto(s, -101f, -34f + i * 56f, 21f, Pal.Tinta, -1, Math.Min(1f, 200f / Math.Max(1f, Pincel.Mide(s, 21f)))); } float av = Mate.Uno(d.T / d.Segundos); p.Caja(-112f, 196f, 224f, 24f, 12f, Pal.Negro.Con(0.5f)); p.Caja(-108f, 200f, Math.Max(16f, 216f * av), 16f, 8f, Pal.Verde); p.Texto("ya casi contesta", 0f, 178f, 20f, Pal.Crema); p.Sacar(); p.Nivel(1);
            if (d.Cansancio > 0.45f) p.Texto("afloja, se cansa el brazo", CX, 570f, 30f, Pal.Rojo.Luz(0.3f), 0, 1f + 0.05f * Mate.Sen(T * 20f), Pal.Negro); p.Nivel(0);
        }
    }

    /// <summary>La pregunta con su reloj, tres tarjetas y la lista. El que pregunta es 3D.</summary>
    sealed class EPreguntas : Escena
    {
        Preguntas D { get { return (Preguntas)O.J; } } static readonly string[] tec = { "A", "S", "D" };
        public override void AlNota(in Nota n) { switch (n.Clave) { case "biendicho": O.Suena("mini_bien"); O.Tirar(Obra.Tipo.Estrella, n.X, n.Y, 12, 440f, Pal.Verde, 17f); O.Gritar(n.N % 2 == 0 ? "Ah, claro" : "Mmm, ya", 600f, 380f, Pal.Verde.Luz(0.3f), 54f, 0.6f); break; case "maldicho": O.Suena("mini_mal"); O.Sacudir(0.6f); O.Gritar("¿Cómo?", 600f, 380f, Pal.Rojo.Luz(0.2f), 66f, 0.6f); break; case "callado": O.Suena("mini_mal"); O.Sacudir(0.4f); O.Gritar("¿Se durmió?", 600f, 380f, Pal.Rojo.Luz(0.2f), 60f, 0.6f); break; case "pregunta": O.Suena("mini_aviso"); break; } }
        public override void Teclas(List<Tecla> l) { bool ya = !D.Memorizando && !D.Mostrando; l.Add(K("A", "", M.A)); l.Add(K("S", "", M.S)); l.Add(K("D", D.Memorizando ? "memoriza la lista..." : "o clic en la respuesta", M.D, ya && D.TP > D.PorPregunta * 0.65f)); }
        public override void Pintar(Pincel p)
        {
            Preguntas d = D; Preguntas.Una u = d.Actual ?? d.Lista[d.Lista.Count - 1]; p.Nivel(0);
            p.Nivel(1); if (d.Memorizando || d.Tapando) { Lista(p, d); p.Nivel(0); return; }
            // pregunta arriba, con su reloj
            float tam = 40f; Sitio ca = O.Donde("cara", 600f, 250f); Globo(p, u.Texto, 600f, 74f, tam, 900f, ca.X, Mate.Limitar(ca.Y, 126f, 200f)); float q = d.Mostrando ? 0f : Mate.Uno(1f - d.TP / d.PorPregunta); p.Nivel(0); p.Caja(300f, 414f, 600f, 16f, 8f, Pal.Negro.Con(0.6f)); if (q > 0f) p.Caja(302f, 416f, Math.Max(12f, 596f * q), 12f, 6f, q < 0.35f ? Pal.Rojo : Pal.Ambar);
            p.Nivel(0); for (int i = 0; i < 3; i++)
            {
                float x = Preguntas.Centro(i), y = 540f, w = 360f, h = 188f; bool mia = d.Mostrando && d.Marcada == i, buena = d.Mostrando && d.EsCorrecta(d.I, i), sobre = !d.Mostrando && M.HayPuntero && Preguntas.Tarjeta(M.PunX, M.PunY) == i; Tono f = mia ? u.Bien ? Pal.Verde : Pal.Rojo : d.Mostrando && buena && !u.Bien ? Pal.Verde.Sombra(0.2f) : sobre ? Pal.Miel : Pal.Crema; float e = mia ? 1.06f : sobre ? 1.03f : 1f, en = Mate.Suave((d.T - d.Memoria) * 3f - (d.I == 0 ? i * 0.3f : 0f)); p.Meter(); p.Mover(x, y + (1f - en) * 260f); p.Girar((i - 1) * 0.015f); p.Escalar(e); p.Caja(-w * 0.5f, -h * 0.5f + 10f, w, h, 28f, Pal.Negro.Con(0.5f)); p.Caja(-w * 0.5f, -h * 0.5f, w, h, 28f, f.Luz(0.2f), f); List<string> l = Pincel.Partir(u.Visto[i], 33f, w - 44f); for (int k = 0; k < l.Count; k++) p.Texto(l[k], 0f, 20f + (k - (l.Count - 1) * 0.5f) * 38f, 33f, mia ? Pal.Crema : Pal.Tinta); Obra.Teclon(p, tec[i], 0f, -h * 0.5f - 4f, 62f, 58f, false, false, T); p.Sacar();
            }
            p.Nivel(1); for (int i = 0; i < d.Lista.Count; i++) { float x = 1160f - (d.Lista.Count - 1 - i) * 46f; bool ya = d.Lista[i].Elegida >= 0 || i < d.I || i == d.I && d.Mostrando; p.Circulo(x, 48f, 20f, Pal.Negro.Con(0.6f)); p.Circulo(x, 48f, 14f, !ya ? i == d.I ? Pal.Miel : Pal.Crema.Con(0.3f) : d.Lista[i].Bien ? Pal.Verde : Pal.Rojo); } p.Nivel(0);
        }
        void Lista(Pincel p, Preguntas d)
        {
            float tapa = Mate.Uno((d.T - d.Memoria) / 0.3f); string[] l = d.TextoMemoria.Split(','); if (l.Length < 2) l = Pincel.Partir(d.TextoMemoria, 36f, 440f).ToArray(); p.Meter(); p.Mover(600f, 372f + 620f * tapa * tapa); p.Girar(-0.03f - 0.3f * tapa); float h = 130f + l.Length * 54f; p.Caja(-270f, -h * 0.5f + 12f, 540f, h, 14f, Pal.Negro.Con(0.5f)); p.Caja(-270f, -h * 0.5f, 540f, h, 14f, Pal.Crema, Pal.Crema.Sombra(0.08f)); p.Caja(-90f, -h * 0.5f - 18f, 180f, 38f, 12f, new Tono(150, 130, 150)); p.Texto("LA LISTA", 0f, -h * 0.5f + 52f, 38f, Pal.Vino); for (int i = 0; i < l.Length; i++) { float y = -h * 0.5f + 104f + i * 54f; string s = l[i].Trim(); bool ta = s.StartsWith("-", StringComparison.Ordinal) || s.StartsWith("~", StringComparison.Ordinal); if (ta) s = s.Substring(1).Trim(); int pt = s.IndexOf("(tachado)", StringComparison.OrdinalIgnoreCase); if (pt > 0) { ta = true; s = s.Substring(0, pt).Trim(); } p.Linea(-230f, y + 26f, 230f, y + 26f, 2f, Pal.Turquesa.Con(0.5f)); p.Texto(s, -214f, y, 36f, ta ? Pal.Tinta.Con(0.5f) : Pal.Tinta, -1); if (ta) p.Linea(-222f, y + 2f, -200f + Pincel.Mide(s, 36f), y - 3f, 6f, Pal.Rojo); } p.Sacar();
            p.Texto("¡Memoriza!", 600f, 74f, 62f, Pal.Miel, 0, 1f + 0.04f * Mate.Sen(T * 12f), Pal.Negro);
        }
    }
}
