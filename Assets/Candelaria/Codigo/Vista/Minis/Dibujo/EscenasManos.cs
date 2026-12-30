using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>La pantalla del notebook del Mods.</summary>
    sealed class EMods : Escena
    {
        Traje mods; string frase = "Noventa y nueve por ciento... ya casi..."; float tf; Mods D { get { return (Mods)O.J; } } readonly List<string> ventanas = new List<string>();
        protected override void Preparar() { mods = O.De("rive_mods"); }
        protected override void Mover(float dt) { tf += dt; }
        void Dice(string s) { frase = s; tf = 0f; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "clavada": O.Suena("mini_bien"); O.Suena("magia"); O.Gritar("¡CLAVADA!", n.X, 250f, Pal.Verde.Luz(0.3f), 66f, 0.6f); O.Tirar(Obra.Tipo.Estrella, n.X, 330f, 16, 480f, Pal.Verde, 18f); O.Sacudir(0.3f); Dice(D.Faltan > 0 ? "Es fake, pero fake del bueno" : "Key europea, no necesitas VPN"); break;
                case "fallo": O.Suena("mini_mal"); O.Suena("vidrio"); O.Sacudir(0.8f); ventanas.Add(n.Txt); O.Tirar(Obra.Tipo.Humo, n.X, 330f, 8, 120f, Pal.Crema.Con(0.5f), 26f); Dice("¿Reembolso? Reinicia y me cuentas"); break; case "salto": O.Suena("aguja"); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Mods d = D; l.Add(K("Espacio", "cuando la aguja pase por lo verde", M.Accion, !d.Cargando && d.Bloqueo <= 0f && Math.Abs(d.Aguja - d.Zona) < d.AnchoZona * 0.5f)); }
        public override void Pintar(Pincel p)
        {
            Mods d = D; p.Nivel(0); p.Fondo(-60f, -60f, 1320f, 780f, new Tono(44, 24, 66), new Tono(98, 40, 72)); for (int i = 0; i < 9; i++) p.Halo(80f + i * 137f, 40f + i * 211 % 560, 150f, 130f, (i % 2 == 0 ? Pal.Turquesa : Pal.Rosa).Con(0.10f)); for (int i = 0; i < 12; i++) p.Fondo(-60f, (i * 60f + T * 24f) % 720f - 30f, 1320f, 3f, Pal.Crema.Con(0.05f), Pal.Crema.Con(0.05f));
            // ventana de instalación de los noventa
            float x = 110f, y = 96f, w = 980f, h = 452f; p.Caja(x + 10f, y + 16f, w, h, 12f, Pal.Negro.Con(0.45f)); p.Caja(x, y, w, h, 12f, new Tono(232, 214, 200), new Tono(206, 182, 176)); p.Caja(x + 6f, y + 6f, w - 12f, 46f, 8f, new Tono(0, 150, 128), new Tono(60, 60, 130)); p.Texto("Instalador Rive Mods 0.99 (original trucho)", x + 26f, y + 30f, 25f, Pal.Crema, -1); for (int i = 0; i < 3; i++) { p.Caja(x + w - 48f - i * 42f, y + 13f, 34f, 32f, 6f, i == 0 ? Pal.Rojo : new Tono(214, 196, 188)); } p.Texto("x", x + w - 31f, y + 27f, 25f, Pal.Crema);
            string nombre = d.Titulo.StartsWith("Instalando ", StringComparison.Ordinal) ? d.Titulo.Substring(11) : d.Titulo; p.Texto(d.Cargando ? "Copiando archivos que no son tuyos..." : "Se pegó en 99%. Clávala en el 100%", x + 44f, y + 92f, 30f, Pal.Tinta, -1); float car = d.Cargando ? Mate.Uno(d.T / Mods.Carga) : 1f; p.Texto((int)(99f * car) + "%", x + w - 44f, y + 92f, 40f, d.Cargando ? Pal.Tinta : Pal.Rojo.Sombra(0.1f), 1);
            // la barra con la zona y la aguja
            float bx = Mods.X(0f), bw = Mods.X(1f) - bx, by = 262f, bh = 104f; p.Caja(bx - 14f, by - 12f, bw + 28f, bh + 24f, 20f, new Tono(120, 92, 104)); p.Caja(bx - 8f, by - 6f, bw + 16f, bh + 12f, 14f, new Tono(58, 38, 62)); int blo = 26; for (int i = 0; i < blo * car; i++) p.Caja(bx + i * bw / blo + 3f, by + 6f, bw / blo - 6f, bh - 12f, 5f, new Tono(120, 90, 190).Luz(i % 2 * 0.06f), new Tono(84, 58, 150));
            if (!d.Cargando)
            {
                float zx = Mods.X(d.Zona), zw = bw * d.AnchoZona, no = d.TSalto < 0.2f ? 1.35f - 0.35f * d.TSalto / 0.2f : 1f; bool ve = !d.Titila || (int)(T * 24f) % 2 == 0; if (ve) { p.Halo(zx, by + bh * 0.5f, zw * 1.5f, 130f, Pal.Verde.Con(0.55f)); p.Caja(zx - zw * 0.5f, by + bh * 0.5f - bh * 0.62f * no, zw, bh * 1.24f * no, 10f, Pal.Verde.Luz(0.25f), Pal.Verde.Sombra(0.12f)); p.Texto("100%", zx, by - 34f, 30f, Pal.Verde.Sombra(0.45f)); }
                float ax = Mods.X(d.Aguja); Tono ac = d.Bloqueo > 0f ? new Tono(150, 130, 140) : Pal.Rojo; p.Caja(ax - 6f, by - 20f, 12f, bh + 40f, 6f, Pal.Crema); p.Caja(ax - 3.5f, by - 18f, 7f, bh + 36f, 3f, ac); p.Tres(ax - 21f, by - 42f, ax + 21f, by - 42f, ax, by - 8f, ac); p.Tres(ax - 21f, by + bh + 42f, ax + 21f, by + bh + 42f, ax, by + bh + 8f, ac);
            }
            // clavadas y errores
            int tot = d.Clavadas + d.Faltan; for (int i = 0; i < tot; i++) { float cx = x + 74f + i * 74f, cy = y + 356f; bool si = i < d.Clavadas; float z = si && i == d.Clavadas - 1 && d.TAcierto < 0.3f ? 1f + (0.3f - d.TAcierto) * 2f : 1f; p.Circulo(cx, cy, 29f * z, si ? Pal.Verde.Sombra(0.15f) : new Tono(150, 122, 128)); if (si) { p.Linea(cx - 13f, cy, cx - 3f, cy + 11f, 8f, Pal.Crema); p.Linea(cx - 3f, cy + 11f, cx + 14f, cy - 11f, 8f, Pal.Crema); } else p.Texto((i + 1).ToString(), cx, cy, 28f, Pal.Crema); }
            for (int i = 0; i < d.MaxFallos; i++) { float cx = x + 470f + i * 64f, cy = y + 356f; bool ma = i < d.Fallos; p.Caja(cx - 26f, cy - 26f, 52f, 52f, 10f, ma ? Pal.Rojo : new Tono(186, 160, 160)); if (ma) { p.Linea(cx - 12f, cy - 12f, cx + 12f, cy + 12f, 8f, Pal.Crema); p.Linea(cx + 12f, cy - 12f, cx - 12f, cy + 12f, 8f, Pal.Crema); } } p.Texto(d.MaxFallos == 1 ? "un error y se cae" : "a los " + d.MaxFallos + " errores se cae", x + 444f, y + 412f, 22f, Pal.Tinta.Con(0.7f), -1); p.Texto(nombre, x + 44f, y + 412f, 24f, new Tono(0, 110, 94), -1);
            // el Mods asomado
            p.Nivel(1); Pose q = Pose.Parado(1096f, 742f, 1.75f); q.IX = -58f; q.IY = -104f; q.DX = 40f; q.DY = -96f; q.C = new Cara { Ojo = 0.5f, MiraX = -0.8f, Boca = d.Fallos > d.Clavadas ? Boca.Chueca : Boca.Feliz, Ceja = -0.3f, Rubor = 0.3f }; q.Sube = 2f * Mate.Sen(T * 5f); p.Meter(); p.Halo(1096f, 440f, 170f, 170f, Pal.Turquesa.Con(0.35f)); Muneco.Cabeza(p, mods, 1096f, 440f + 5f * Mate.Sen(T * 2.4f), 86f, q.C); p.Sacar(); if (tf < 2.6f) Globo(p, frase, 880f, 596f, 27f, 330f, 1040f, 492f);
            for (int i = Math.Max(0, ventanas.Count - 3); i < ventanas.Count; i++) { bool ult = i == ventanas.Count - 1; float z = ult && d.TFallo < 0.16f ? 0.6f + 0.4f * d.TFallo / 0.16f + 0.1f : 1f; p.Meter(); p.Mover(292f + (i - Math.Max(0, ventanas.Count - 3)) * 40f, 452f + (i - Math.Max(0, ventanas.Count - 3)) * 34f); p.Escalar(z); p.Caja(-210f, -52f + 8f, 420f, 112f, 10f, Pal.Negro.Con(0.4f)); p.Caja(-210f, -52f, 420f, 112f, 10f, new Tono(240, 226, 214)); p.Caja(-206f, -48f, 412f, 32f, 7f, Pal.Rojo.Sombra(0.1f)); p.Texto("Error", -192f, -32f, 21f, Pal.Crema, -1); p.Circulo(-168f, 22f, 23f, Pal.Rojo); if (ult) p.Texto("!", -168f, 22f, 32f, Pal.Crema); if (ult) p.Texto(ventanas[i], -130f, 22f, 25f, Pal.Tinta, -1); p.Sacar(); } p.Nivel(0);
        }
    }

    /// <summary>Mesa en perspectiva con seis vasos; el anfitrión al otro lado.</summary>
    sealed class EBeerpong : Escena
    {
        Traje riv; float festeja = 9f, tMio = 9f; Beerpong B { get { return (Beerpong)O.J; } } public override bool ConTermometro { get { return false; } } public override bool Decide { get { return B.RivalSeVe; } }
        protected override void Preparar() { riv = O.De(B.Rival); }
        protected override void Mover(float dt) { festeja += dt; tMio += dt; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "tiro": O.Suena("pelota"); break; case "adentro": tMio = 0f; O.Suena("mini_bien"); O.Suena("agua"); O.Sacudir(0.35f); Beerpong.Vaso v = B.Vasos[B.UltVaso]; float x = Vx(v.X, v.Fila), y = Vy(v.Fila); O.Gritar("¡ADENTRO!", 600f, 210f, Pal.Verde.Luz(0.3f), 92f); O.Tirar(Obra.Tipo.Gota, x, y - 50f, 18, 480f, Pal.Miel, 14f, 0f, -1f); O.Tirar(Obra.Tipo.Estrella, x, y - 50f, 10, 420f, Pal.Miel, 16f); break;
                case "corto": O.Suena("pelota"); O.Gritar("Corto", 600f, 250f, Pal.Ambar, 68f); break; case "largo": O.Suena("pelota"); O.Suena("risa"); O.Gritar("¡En la frente!", 600f, 210f, Pal.Ambar, 68f); break; case "borde": O.Suena("pelota"); O.Gritar("¡Por un pelo!", 600f, 250f, Pal.Ambar, 68f); break; case "rival": festeja = 0f; O.Suena("mini_mal"); O.Suena("agua"); O.Gritar("Metió él", 260f, 380f, Pal.Rojo.Luz(0.2f), 48f); O.Tirar(Obra.Tipo.Gota, 170f, 590f, 12, 360f, Pal.Miel, 12f, 0f, -1f); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Beerpong b = B; l.Add(K("A", "", M.A)); l.Add(K("D", "o mouse: apunta", M.D)); bool ya = b.Q == Beerpong.Turno.Apunta && b.Carga && b.VasoDe(b.X, b.Fuerza) >= 0; l.Add(K("Espacio", b.Carga ? "¡suelta en lo que brilla!" : "mantén y suelta", M.Accion, ya || b.Q == Beerpong.Turno.Apunta && !b.Carga && b.TQ > 1.6f)); }
        // la mesa: fila 0 cerca, 2 lejos
        static float Prof(float fila) { return 1f - fila * 0.155f; } static float Vy(float fila) { return 420f - fila * 62f; } static float Vx(float x, float fila) { return 600f + x * 132f * Prof(fila); }
        public override void Pintar(Pincel p)
        {
            Beerpong b = B; p.Nivel(0); p.Fondo(-60f, -60f, 1320f, 400f, new Tono(52, 26, 58), new Tono(134, 60, 66)); p.Fondo(-60f, 330f, 1320f, 400f, new Tono(94, 48, 60), new Tono(52, 26, 48)); // patio con guirnaldas
            for (int k = 0; k < 2; k++) for (int i = 0; i <= 12; i++) { float u = i / 12f, x = 1200f * u, y = 40f + k * 34f + 60f * 4f * u * (1f - u); if (i > 0) { float u0 = (i - 1) / 12f; p.Linea(1200f * u0, 40f + k * 34f + 240f * u0 * (1f - u0), x, y, 3f, Pal.Noche); } Tono c = i % 3 == 0 ? Pal.Ambar : i % 3 == 1 ? Pal.Rosa : Pal.Turquesa; float br = 0.55f + 0.45f * Mate.Sen(T * 3f + i * 2f + k); p.Halo(x, y + 12f, 44f, 44f, c.Con(0.6f * br)); p.Circulo(x, y + 12f, 9f, c.Luz(0.3f)); }
            Publico(p, new[] { "colado1", "tuto", "colado2" }, 100f, 330f, 226f, 40f, 14f, 0.3f); Publico(p, new[] { "beals", "colado5", "risv" }, 870f, 1100f, 226f, 40f, 14f, 0.3f);
            Pose q = Pose.Parado(600f, 372f, 1.28f); bool fe = festeja < 0.9f, tira = b.Q == Beerpong.Turno.Rival; q.C = new Cara { Ojo = 0.6f, Boca = fe ? Boca.Abierta : tMio < 0.9f ? Boca.Ondulada : Boca.Chueca, Abre = 0.8f, Ceja = tMio < 0.9f ? 1f : -0.4f, Rubor = 0.7f, MiraY = 0.4f }; q.IX = -64f; q.IY = fe ? -190f : -64f; q.DX = tira ? 70f : 64f; q.DY = tira ? -150f - 40f * Mate.Sen(Mate.Uno(b.TQ * 2f) * Mate.PI) : fe ? -190f : -64f; q.Sube = fe ? 12f * Math.Abs(Mate.Sen(T * 14f)) : 0f; Muneco.Cuerpo(p, riv, q);
            // mesa
            p.Cuatro(300f, 262f, 900f, 262f, 1130f, 690f, 70f, 690f, new Tono(60, 26, 40), new Tono(40, 18, 34)); p.Cuatro(312f, 250f, 888f, 250f, 1108f, 672f, 92f, 672f, new Tono(196, 74, 62), new Tono(150, 46, 56)); p.Cuatro(330f, 260f, 870f, 260f, 1082f, 664f, 118f, 664f, new Tono(214, 92, 70), new Tono(174, 60, 60)); p.Cuatro(596f, 260f, 604f, 260f, 608f, 664f, 592f, 664f, Pal.Crema.Con(0.35f));
            int fila = b.Carga ? b.FilaDe(b.Fuerza) : -1, blanco = b.Carga ? b.VasoDe(b.X, b.Fuerza) : -1; for (int f = 2; f >= 0; f--) for (int i = 0; i < b.Vasos.Count; i++) { Beerpong.Vaso v = b.Vasos[i]; if (v.Fila != f) continue; if (v.Fuera) { p.Elipse(Vx(v.X, f), Vy(f) + 4f, 42f * Prof(f), 13f * Prof(f), Pal.Negro.Con(0.25f)); continue; } VasoP(p, Vx(v.X, f), Vy(f), Prof(f), f == fila, i == blanco); }
            // mira: línea punteada hasta donde caería
            if (b.Q == Beerpong.Turno.Apunta) { float x1 = Vx(b.X, 1f), al = b.Carga ? Mate.Mezcla(-1.4f, 3.2f, b.Fuerza / 1f) : 1f; for (int i = 1; i <= 9; i++) { float u = i / 9.5f, x = Mate.Mezcla(600f + b.X * 60f, x1, u), y = Mate.Mezcla(606f, 380f, u) - 190f * u * (1f - u) * 2f; p.Circulo(x, y, 6.5f - 3f * u, Pal.Crema.Con(0.75f)); } p.Anillo(x1, 360f, 30f, 6f, Pal.Crema.Con(0.9f)); p.Circulo(x1, 360f, 6f, Pal.Crema); }
            // mano con la pelota
            float mx = 600f + b.X * 92f, my = 640f; if (b.Q == Beerpong.Turno.Apunta) { my += b.Fuerza * 26f; p.Curva(mx + 150f, 760f, mx + 70f, 700f, mx + 16f, my + 10f, 64f, 46f, Yo.Pelaje.Sombra(0.1f)); Muneco.Puno(p, mx + 8f, my, 42f, Yo.Segundo); Pelota(p, mx - 6f, my - 42f, 23f); }
            else if (b.Q == Beerpong.Turno.Vuela) { float u = b.TQ / Beerpong.Vuelo, fi = Mate.Limitar((b.UltF - 0.50f) / 0.16f, -1.6f, 3.4f), fx = b.UltDentro ? Vx(b.Vasos[b.UltVaso].X, b.Vasos[b.UltVaso].Fila) : Vx(b.UltX, fi), fy = b.UltDentro ? Vy(b.Vasos[b.UltVaso].Fila) - 58f : fi > 2.4f ? 170f : Vy(fi) - 8f; Pelota(p, Mate.Mezcla(600f + b.UltX * 92f, fx, u), Mate.Mezcla(600f, fy, u) - 330f * u * (1f - u) * 1.6f, 23f * (1f - 0.45f * u)); }
            else if (b.Q == Beerpong.Turno.Rival && b.TQ < 0.7f && b.RivalSeVe) { float u = b.TQ / 0.7f; Pelota(p, Mate.Mezcla(690f, 190f, u), Mate.Mezcla(180f, 560f, u) - 240f * u * (1f - u) * 2f, 12f + 12f * u); }
            // fuerza
            p.Nivel(1); float bx = 1096f, y0 = 600f, h = 420f; p.Caja(bx - 34f, y0 - h - 14f, 68f, h + 28f, 30f, Pal.Negro.Con(0.6f)); p.Caja(bx - 24f, y0 - h - 4f, 48f, h + 8f, 22f, new Tono(92, 52, 74)); string[] fs = { "3", "2", "1" }; for (int f = 0; f < 3; f++) { bool que = false; foreach (Beerpong.Vaso v in b.Vasos) if (!v.Fuera && v.Fila == f) que = true; float yc = y0 - h * Beerpong.Fuerzas[f], hh = h * b.ErrorFuerza; p.Caja(bx - 24f, yc - hh, 48f, hh * 2f, 6f, que ? f == fila ? Pal.Verde.Luz(0.4f) : Pal.Verde : new Tono(120, 86, 104)); if (que) VasoP(p, bx + 58f, yc + 16f, 0.36f, f == fila, false); }
            float yf = y0 - h * b.Fuerza; p.Caja(bx - 33f, yf - 7f, 66f, 14f, 7f, Pal.Tinta); p.Caja(bx - 29f, yf - 4f, 58f, 8f, 4f, b.Carga ? Pal.Miel : Pal.Crema); p.Texto("FUERZA", bx, y0 - h - 34f, 21f, Pal.Crema, 0, 1f, Pal.Negro);
            // marcador grande: cómo vas
            p.Caja(30f, 470f, 250f, 162f, 28f, Pal.Negro.Con(0.62f)); p.Texto("TÚ", 88f, 498f, 25f, Pal.Miel); p.Texto(b.Metidos.ToString(), 88f, 548f, 66f, Pal.Crema); p.Texto(b.RivalSeVe ? "ÉL" : "FALTAN", 212f, 498f, 25f, b.RivalSeVe ? Pal.Rosa : Pal.Miel); p.Texto(b.RivalSeVe ? b.MetioRival.ToString() : (b.Tiros - b.Hechos).ToString(), 212f, 548f, 66f, Pal.Crema); for (int i = 0; i < b.Tiros; i++) p.Circulo(155f + (i - (b.Tiros - 1) * 0.5f) * 34f, 604f, 10f, i < b.Hechos ? Pal.Crema.Con(0.25f) : Pal.Ambar); p.Nivel(0);
        }
        static void Pelota(Pincel p, float x, float y, float r) { p.Circulo(x, y, r, new Tono(240, 214, 196)); p.Elipse(x - r * 0.12f, y - r * 0.14f, r * 0.82f, r * 0.8f, Pal.Blanco); }
        static void VasoP(Pincel p, float x, float y, float e, bool prende, bool blanco)
        {
            if (prende) p.Halo(x, y - 40f * e, 84f * e, 84f * e, (blanco ? Pal.Verde : Pal.Miel).Con(0.9f)); float r = 43f * e, h = 82f * e; Tono c = blanco ? Pal.Verde : new Tono(232, 66, 58); p.Elipse(x, y, r * 0.78f, r * 0.26f, Pal.Negro.Con(0.35f)); p.Cuatro(x - r, y - h, x + r, y - h, x + r * 0.74f, y, x - r * 0.74f, y, c.Luz(0.12f), c.Sombra(0.25f)); p.Elipse(x, y, r * 0.74f, r * 0.24f, c.Sombra(0.25f)); p.Cuatro(x - r * 0.93f, y - h * 0.72f, x + r * 0.93f, y - h * 0.72f, x + r * 0.89f, y - h * 0.55f, x - r * 0.89f, y - h * 0.55f, Pal.Crema.Con(0.85f)); p.Elipse(x, y - h, r * 1.04f, r * 0.36f, Pal.Crema); p.Elipse(x, y - h, r * 0.9f, r * 0.29f, new Tono(230, 164, 60), new Tono(190, 116, 44));
        }
    }

    /// <summary>Dos manos que casi se juntan y un segurito que gira la cabeza.</summary>
    sealed class EMano : Escena
    {
        Traje vig, ven; float giro = Mate.PI; string frase = "No me mirís, mira pa allá"; float tf; Mano D { get { return (Mano)O.J; } } static readonly string[] flecha = { "A", "S", "W", "D" };
        protected override void Preparar() { vig = O.De(D.Vigila); ven = O.De("vende_mota"); }
        protected override void Mover(float dt) { tf += dt; Mano d = D; giro = Mate.Amort(giro, d.O == Mano.Ojo.Mira ? 0f : d.O == Mano.Ojo.Avisa ? 2.0f : Mate.PI, d.O == Mano.Ojo.Mira ? 26f : 12f, dt); }
        void Dice(string s) { frase = s; tf = 0f; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "silba": O.Suena("silbato"); O.Tirar(Obra.Tipo.Nota, 640f, 120f, 3, 90f, Pal.Miel, 22f); break; case "mira": O.Suena("mini_aviso"); break; case "sospecha": O.Suena("mini_mal"); O.Sacudir(0.9f); O.Gritar("¿TODO BIEN POR AQUÍ?", 600f, 250f, Pal.Rojo.Luz(0.2f), 58f); Dice("La mano, wn, la MANO"); break;
                case "tomada": O.Suena("golpe"); O.Sacudir(0.4f); O.Gritar("¡El saludo!", 600f, 160f, Pal.Miel, 80f); O.Tirar(Obra.Tipo.Estrella, 600f, 420f, 12, 420f, Pal.Miel, 18f); break; case "saludo": O.Suena("mini_bien"); O.Tirar(Obra.Tipo.Estrella, 600f, 430f, 8, 380f, Pal.Verde, 16f); break; case "malsaludo": O.Suena("mini_mal"); O.Sacudir(0.4f); Dice("Era con giro"); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Mano d = D; if (d.Saludando) { for (int i = 0; i < 4; i++) l.Add(K(flecha[i], i == 0 ? "palma" : i == 1 ? "abajo" : i == 2 ? "puño" : "giro", i == 0 ? M.A : i == 1 ? M.S : i == 2 ? M.W : M.D, d.Indice < 3 && d.Saludo[d.Indice] == i)); return; } l.Add(K("Espacio", d.O == Mano.Ojo.Mira ? "¡suelta, que mira!" : d.O == Mano.Ojo.Avisa ? "¡suelta ya!" : "mantén: estira la mano", M.Accion, d.O == Mano.Ojo.Fuera && !M.Accion)); }
        public override void Pintar(Pincel p)
        {
            Mano d = D; bool mira = d.O == Mano.Ojo.Mira && !d.Saludando, avisa = d.O == Mano.Ojo.Avisa && !d.Saludando; p.Nivel(0); p.Fondo(-60f, -60f, 1320f, 780f, new Tono(34, 22, 50), new Tono(74, 38, 62)); // callejón
            for (int f = 0; f < 9; f++) for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 4; i++) { float x = s < 0 ? -40f + i * 92f + f % 2 * 46f : 900f + i * 92f + f % 2 * 46f; p.Caja(x, 20f + f * 62f, 86f, 56f, 6f, new Tono(110, 56, 62).Sombra(0.12f * ((f + i) % 3)), new Tono(78, 40, 56)); } p.Cuatro(330f, -20f, 870f, -20f, 760f, 330f, 440f, 330f, new Tono(56, 34, 74), new Tono(150, 72, 76)); p.Cuatro(440f, 330f, 760f, 330f, 1060f, 700f, 140f, 700f, new Tono(108, 66, 78), new Tono(62, 38, 58)); Farol(p, 452f, 330f, 230f, true);
            // el segurito al fondo
            Pose q = Pose.Parado(620f, 336f, 1.02f); q.C = new Cara { Ojo = mira ? 1f : 0.5f, Ceja = mira ? -1f : 0f, Boca = avisa ? Boca.Chica : mira ? Boca.Recta : Boca.Chica }; q.IX = -44f; q.IY = -70f; q.DX = mira ? 40f : 52f; q.DY = mira ? -112f : -70f; bool atras = Mate.Cos(giro) < 0f; q.Espalda = Mate.Cos(giro) < -0.2f; q.C.Giro = q.Espalda ? giro - Mate.PI : giro; if (avisa) q.Sube = 3f * Mate.Sen(T * 30f); Sombra(p, 620f, 338f, 64f, 12f); Muneco.Cuerpo(p, vig, q);
            if (mira) { p.Foco(660f, 222f, 10f, 600f, 700f, 520f, Pal.Miel.Con(0.55f)); p.Halo(660f, 222f, 60f, 60f, Pal.Crema); }
            // el letrero que se entiende al tiro: verde estira, amarillo guarda, rojo quieto
            p.Nivel(1); if (!d.Saludando) { Tono lc = mira ? Pal.Rojo : avisa ? Pal.Ambar : Pal.Verde; float z = mira || avisa ? 1f + 0.05f * Mate.Sen(T * 28f) : 1f; p.Meter(); p.Mover(810f, 120f); p.Escalar(z); p.Circulo(0f, 6f, 63f, Pal.Negro.Con(0.45f)); p.Circulo(0f, 0f, 62f, Pal.Crema); p.Circulo(0f, 0f, 53f, lc); float ap = mira ? 1f : avisa ? 0.5f : 0f; if (ap > 0f) { p.Elipse(0f, 0f, 36f, 25f * ap, Pal.Blanco); p.Circulo(0f, 0f, 13f * (0.5f + 0.5f * ap), Pal.Tinta); } else p.Curva(-36f, -3f, 0f, 22f, 36f, -3f, 8f, Pal.Tinta); p.Texto(mira ? "¡MIRA!" : avisa ? "¡OJO!" : "DALE", 0f, 88f, 36f, lc.Luz(0.25f), 0, 1f, Pal.Negro); p.Sacar(); } p.Nivel(0);
            // las manos: se juntan al medio
            float av = d.Saludando ? 1f : d.Avance, sal = d.Saludando ? 1f : d.Afuera, l = Mate.Mezcla(170f, 545f, 0.25f * sal + 0.75f * av * (0.35f + 0.65f * sal)), y = 470f, cr = d.Saludando ? 18f * Mate.Sen(Mate.Uno(d.TGesto * 4f) * Mate.PI) : 0f; float tem = mira && d.Afuera > 0.05f ? 5f * Mate.Sen(T * 60f) : 0f;
            for (int i = 0; i < 9; i++) p.Circulo(250f + i * 88f, y + 96f, 5f, Pal.Crema.Con(0.2f)); p.Curva(-80f, 640f, 40f, 520f, l - 60f, y + tem, 104f, 76f, Yo.Pelaje.Sombra(0.08f)); ManoAbierta(p, l, y + tem + cr, 1f, Yo.Segundo, d.Saludando && d.Indice > 1); float r = Mate.Mezcla(1040f, 655f, d.Saludando ? 1f : 0.30f + 0.70f * av); p.Curva(1280f, 640f, 1160f, 520f, r + 60f, y + 4f, 104f, 76f, ven.Pelaje.Sombra(0.4f)); ManoAbierta(p, r, y + 4f - cr, -1f, ven.Segundo, d.Saludando && d.Indice > 1); if (!d.Saludando) { p.Caja(r - 40f, y - 34f, 40f, 24f, 5f, new Tono(240, 232, 214)); p.Halo(r - 20f, y - 40f, 60f, 40f, Pal.Verde.Con(0.4f)); }
            Cara cv = new Cara { Ojo = 0.4f, Giro = mira ? 0.9f : -0.7f, Boca = mira ? Boca.Chica : Boca.Chueca }; Muneco.Cabeza(p, ven, 1088f, 330f, 78f, cv); Cara cy = new Cara { Ojo = mira ? 0.9f : 0.5f, MiraX = mira ? -1f : 0.7f, Giro = mira ? -0.9f : 0.7f, Boca = mira ? Boca.Chica : Boca.Chueca, Ceja = mira ? 1f : 0f, Rubor = 0.6f }; Muneco.Cabeza(p, Yo, 112f, 330f, 78f, cy); if (mira) { p.Texto("fiu fiu", 220f, 262f + 8f * Mate.Sen(T * 5f), 32f, Pal.Miel, 0, 1f, Pal.Negro); if (tf >= 2.2f) p.Texto("fiu fiu", 978f, 262f - 8f * Mate.Sen(T * 5f), 32f, Pal.Miel, 0, 1f, Pal.Negro); }
            // avance y sospechas
            p.Nivel(1); if (!d.Saludando) { p.Caja(350f, 590f, 500f, 42f, 21f, Pal.Negro.Con(0.6f)); p.Caja(357f, 597f, Math.Max(28f, 486f * Mate.Uno(d.Avance)), 28f, 14f, Pal.Verde.Luz(0.15f), Pal.Verde.Sombra(0.15f)); p.Texto("la mano", 600f, 612f, 24f, Pal.Crema, 0, 1f, Pal.Negro); } for (int i = 0; i < d.MaxSospechas; i++) { float x = 1156f - i * 58f; p.Circulo(x, 52f, 25f, Pal.Negro.Con(0.6f)); p.Elipse(x, 52f, 17f, 11f, i < d.Sospechas ? Pal.Rojo : Pal.Crema.Con(0.3f)); if (i < d.Sospechas) p.Circulo(x, 52f, 6f, Pal.Tinta); }
            if (d.Saludando) for (int i = 0; i < 3; i++) { float x = 600f + (i - 1) * 190f, z = i == d.Indice ? 1.16f + 0.05f * Mate.Sen(T * 18f) : 0.92f; p.Meter(); p.Mover(x, 224f); p.Escalar(z); bool ya = i < d.Indice; p.Caja(-74f, -74f + 9f, 148f, 148f, 28f, Pal.Negro.Con(0.5f)); p.Caja(-74f, -74f, 148f, 148f, 28f, ya ? Pal.Verde : i == d.Indice ? Pal.Miel : Pal.Crema); p.Flecha(0f, -10f, 44f, d.Saludo[i], Pal.Tinta); p.Texto(flecha[d.Saludo[i]], 0f, 52f, 26f, Pal.Tinta); p.Sacar(); }
            if (tf < 2.2f && !d.Saludando) Globo(p, frase, 1010f, 196f, 28f, 250f, 1070f, 260f); p.Nivel(0);
        }
        static void ManoAbierta(Pincel p, float x, float y, float s, Tono t, bool puno)
        {
            if (puno) { Muneco.Puno(p, x, y, 54f, t); for (int i = 0; i < 4; i++) p.Curva(x + s * 22f, y - 34f + i * 21f, x + s * 52f, y - 34f + i * 21f, x + s * 46f, y - 18f + i * 21f, 6f, t.Sombra(0.35f)); return; }
            for (int i = 0; i < 4; i++) p.Curva(x + s * 10f, y - 26f + i * 17f, x + s * 56f, y - 38f + i * 20f, x + s * (88f - Math.Abs(i - 1.4f) * 9f), y - 34f + i * 21f, 24f, 19f, i % 2 == 0 ? t : t.Sombra(0.07f)); p.Curva(x - s * 6f, y - 22f, x + s * 10f, y - 66f, x + s * 38f, y - 70f, 25f, 19f, t.Luz(0.08f)); Muneco.Puno(p, x, y, 45f, t);
        }
    }

    /// <summary>La bandeja, las manos que se asoman y la tuya con ganas de pegar.</summary>
    sealed class EEmpanadas : Escena
    {
        static readonly Tono[] mangas = { new Tono(74, 120, 196), new Tono(186, 74, 88), new Tono(112, 160, 86), new Tono(142, 92, 170), new Tono(206, 126, 56) }; Traje estrella; Empanadas D { get { return (Empanadas)O.J; } } string frase = "Un ratito no más, mijo"; float tf;
        protected override void Preparar() { estrella = O.De(D.Estrella); }
        protected override void Mover(float dt) { tf += dt; }
        void Dice(string s) { frase = s; tf = 0f; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "palmada": O.Suena("palmada"); O.Sacudir(0.32f); O.Gritar("¡PLAF!", n.X, n.Y - 60f, Pal.Miel, 66f, 0.45f); O.Tirar(Obra.Tipo.Estrella, n.X, n.Y, 9, 420f, Pal.Miel, 17f); break; case "mesa": O.Suena("paso"); O.Tirar(Obra.Tipo.Polvo, n.X, n.Y, 4, 160f, Pal.Crema, 18f); break; case "robo": O.Suena("comer"); O.Gritar("¡Se la llevó!", n.X, n.Y - 40f, Pal.Rojo.Luz(0.2f), 42f, 0.6f); break;
                case "chancla": O.Suena("chancleta"); O.Suena("mini_mal"); O.Sacudir(1f); Dice("¡Esa era MI mano!"); break; case "senora": O.Suena("mini_aviso"); break;
            }
        }
        public override void Teclas(List<Tecla> l) { l.Add(K("Clic", "palmada en la mano", false)); l.Add(K("WASD", "o elige y", M.A || M.D || M.W || M.S)); l.Add(K("Espacio", "pega", M.Accion)); }
        public override void Pintar(Pincel p)
        {
            Empanadas d = D; p.Nivel(0); p.Fondo(-60f, -60f, 1320f, 780f, new Tono(120, 52, 58), new Tono(64, 28, 52)); for (int i = 0; i < 14; i++) for (int j = 0; j < 8; j++) if ((i + j) % 2 == 0) p.Fondo(i * 90f - 30f, j * 90f - 20f, 90f, 90f, new Tono(236, 214, 188, 46), new Tono(236, 214, 188, 30));
            // el ladrón estrella mira desde el borde
            float mi = d.Mirando; if (mi >= 0f) { float su = Mate.Sen(Mate.Uno(mi / 0.6f) * Mate.PI), z = 98f; Cara c = new Cara { Ojo = 1f, MiraX = Mate.Sen(T * 9f), MiraY = 0.8f, Boca = Boca.Traga, Ceja = 0.5f }; Muneco.Cabeza(p, estrella, 600f, -70f + 128f * su, z, c); }
            p.Halo(600f, 346f, 560f, 340f, Pal.Miel.Con(0.5f)); p.Caja(172f, 118f, 856f, 470f, 60f, Pal.Negro.Con(0.4f)); p.Caja(170f, 102f, 860f, 470f, 60f, new Tono(255, 214, 120), new Tono(206, 134, 58)); p.Caja(194f, 124f, 812f, 426f, 46f, new Tono(186, 112, 52), new Tono(232, 168, 84));
            for (int l = 0; l < Empanadas.Lugares; l++) { float x = Empanadas.X(l), y = Empanadas.Y(l); p.Elipse(x, y + 8f, 118f, 90f, Pal.Crema.Sombra(0.16f)); p.Elipse(x, y, 116f, 88f, Pal.Crema, Pal.Crema.Sombra(0.08f)); bool el = l == d.Elegido; if (el) { float w = 8f + 2f * Mate.Sen(T * 9f); p.Elipse(x, y, 128f, 100f, Pal.Turquesa.Con(0.28f)); for (int k = 0; k < 40; k++) p.P(x + Mate.Cos(Mate.DosPI * k / 40f) * 122f, y + Mate.Sen(Mate.DosPI * k / 40f) * 94f); p.Trazo(w, Pal.Turquesa, true); } }
            int q = Math.Max(0, d.Quedan); for (int i = 0; i < q; i++) { int l = i % 6, k = i / 6; Empanada(p, Empanadas.X(l) + (k == 0 ? -20f : 34f), Empanadas.Y(l) + (k == 0 ? 10f : -14f), k == 0 ? 1f : 0.92f, -0.2f + 0.4f * (l % 2)); }
            for (int i = 0; i < d.Garras.Count; i++) { Empanadas.Garra g = d.Garras[i]; if (g.T > d.T + 0.02f) break; if (g.Q == 0 || g.Q > 1 && g.TQ > 0.45f) continue; Garra(p, g); }
            // mi mano
            float gol = d.TPalmada < 0.22f ? Mate.Sen(Mate.Uno(d.TPalmada / 0.22f) * Mate.PI) : 0f; int m = d.TPalmada < 0.22f && d.UltimoLugar >= 0 ? d.UltimoLugar : d.Elegido; float hx = Empanadas.X(m) + 66f * (1f - gol), hy = Empanadas.Y(m) + 74f * (1f - gol) + 10f; p.Nivel(1); Palma(p, hx + 14f * (1f - gol), hy + 12f * (1f - gol), 0.78f + 0.5f * gol, Yo.Segundo);
            p.Caja(506f, 596f, 188f, 58f, 29f, Pal.Negro.Con(0.62f)); Empanada(p, 552f, 626f, 0.5f, 0f); p.Texto("x " + q, 628f, 626f, 40f, q >= 6 ? Pal.Verde.Luz(0.3f) : q >= 3 ? Pal.Miel : Pal.Rojo.Luz(0.2f), 0, 1f, Pal.Negro);
            // la señora vigila la suya
            Cara cs = new Cara { Ojo = 0.6f, MiraX = -0.6f, Boca = d.TChancla < 1.4f ? Boca.Dientes : Boca.Feliz, Ceja = d.TChancla < 1.4f ? -1f : 0.2f, Rubor = 0.8f }; Traje sra = O.De("tia_completo"); Muneco.Cabeza(p, sra, 1112f, 118f, 62f, cs); if (tf < 2f) Globo(p, frase, 900f, 46f, 28f, 330f, 1052f, 104f, d.TChancla < 1.4f);
            if (d.TChancla < 0.5f) { p.Nivel(2); float u = d.TChancla / 0.5f, x = Mate.Mezcla(1300f, 600f, Mate.Uno(u * 4f)), y = 330f + 500f * Mate.Uno((u - 0.6f) * 2.5f); p.Meter(); p.Mover(x, y); p.Girar(-0.5f + u * 0.4f); p.Escalar(3.7f); p.Caja(-86f, -38f, 172f, 76f, 38f, new Tono(110, 34, 60)); p.Caja(-82f, -42f, 164f, 74f, 37f, Pal.Rosa.Luz(0.1f), Pal.Rosa.Sombra(0.15f)); p.Curva(20f, -40f, 66f, -4f, 20f, 34f, 17f, Pal.Turquesa); p.Texto("38", -48f, -4f, 26f, Pal.Vino); p.Sacar(); p.Texto("¡CHANCLETAZO!", 600f, 330f, 110f, Pal.Crema, 0, 1f, Pal.Negro); } p.Nivel(0);
        }
        void Garra(Pincel p, in Empanadas.Garra g)
        {
            float x = Empanadas.X(g.Lugar), y = Empanadas.Y(g.Lugar), sale = g.Q == 1 ? Mate.Suave(g.TQ / 0.16f) : 1f - Mate.Suave(g.TQ / 0.3f), dir = g.Lugar < 3 ? -1f : 1f; if (g.Amague && g.Q == 1) sale *= 0.72f; float ap = g.Q == 1 ? Mate.Uno((g.TQ - g.Dura + 0.35f) / 0.35f) : 0f, tem = ap * 5f * Mate.Sen(T * 55f), lx = (g.Lugar % 3 - 1) * 90f, bx = x + lx, by = y + dir * 420f, hx = Mate.Mezcla(bx, x, sale) + tem, hy = Mate.Mezcla(by, y + dir * 18f, sale); Tono piel = g.Senora ? O.De("tia_completo").Pelaje : g.Estrella ? estrella.Segundo : new Tono(238, 178, 132).Sombra(0.07f * g.Color), man = g.Senora ? Pal.Rosa.Luz(0.15f) : g.Estrella ? estrella.Pelaje : mangas[g.Color % 5];
            if (g.Q == 2) piel = Pal.Rojo.Luz(0.2f); if (g.Q == 1 && !g.Senora && ap > 0f) p.Halo(x, y, 130f, 110f, Pal.Rojo.Con(0.6f * ap)); p.Linea(bx, by, hx, hy + dir * 62f, 66f, man); if (g.Senora) { for (int i = 0; i < 5; i++) { float u = i / 5f, fx = Mate.Mezcla(hx, bx, u * 0.8f) + (i % 2 == 0 ? -14f : 14f), fy = Mate.Mezcla(hy + dir * 80f, by, u * 0.8f); for (int k = 0; k < 5; k++) p.Circulo(fx + Mate.Cos(k * 1.257f) * 9f, fy + Mate.Sen(k * 1.257f) * 9f, 6.5f, Pal.Crema); p.Circulo(fx, fy, 6f, Pal.Ambar); } } p.Caja(hx - 40f, hy + dir * 62f - 13f, 80f, 26f, 12f, man.Luz(0.25f));
            for (int i = 0; i < 4; i++) { float o = (i - 1.5f) * 21f; p.Curva(hx + o * 0.8f, hy + dir * 6f, hx + o * 1.25f, hy - dir * 30f, hx + o * 1.1f, hy - dir * (48f - Math.Abs(i - 1.5f) * 6f), 22f, 18f, piel.Sombra(i % 2 * 0.06f)); } p.Curva(hx + 30f, hy + dir * 18f, hx + 64f, hy + dir * 2f, hx + 58f, hy - dir * 22f, 23f, 18f, piel); p.Elipse(hx, hy + dir * 18f, 43f, 38f, piel.Luz(0.1f), piel.Sombra(0.12f));
            if (g.Senora) { p.Anillo(hx - 9f, hy - dir * 22f, 12f, 6f, Pal.Ambar); p.Circulo(hx - 9f, hy - dir * 22f - 12f, 8f, Pal.Turquesa.Luz(0.3f)); p.Texto("NO", hx, hy + dir * 20f, 34f, Pal.Vino); } if (g.Q == 3) Empanada(p, hx, hy - dir * 34f, 0.9f, 0f); if (g.Q == 2) for (int i = 0; i < 3; i++) p.Estrella(hx + (i - 1) * 40f, hy - 60f - 14f * Mate.Sen(T * 12f + i), 13f, 5, 0.5f, T * 4f, Pal.Miel);
        }
        static void Palma(Pincel p, float x, float y, float e, Tono t) { p.Meter(); p.Mover(x, y); p.Girar(-0.5f); p.Escalar(e); for (int i = 0; i < 4; i++) p.Curva((i - 1.5f) * 17f, -8f, (i - 1.5f) * 24f, -44f, (i - 1.5f) * 27f, -72f + Math.Abs(i - 1.5f) * 7f, 24f, 19f, t.Sombra(i % 2 * 0.06f)); p.Curva(-30f, 14f, -64f, 0f, -62f, -22f, 24f, 19f, t); Muneco.Puno(p, 0f, 12f, 42f, t); p.Linea(12f, 44f, 60f, 150f, 46f, new Tono(0, 0, 0, 0)); p.Sacar(); }
        public static void Empanada(Pincel p, float x, float y, float e, float g)
        {
            p.Meter(); p.Mover(x, y); p.Girar(g); p.Escalar(e); Tono c = new Tono(246, 190, 96), b = new Tono(196, 112, 48); p.Elipse(0f, 24f, 60f, 12f, Pal.Negro.Con(0.22f)); for (int i = 0; i <= 16; i++) { float a = Mate.PI * i / 16f; p.P(Mate.Cos(a) * 58f, 20f - Mate.Sen(a) * 58f); } p.Relleno(c, b); for (int i = 0; i < 8; i++) p.Circulo(-49f + i * 14f, 21f, 9f, i % 2 == 0 ? c.Luz(0.1f) : c.Sombra(0.08f)); p.Halo(-14f, -14f, 26f, 18f, Pal.Crema.Con(0.7f)); p.Circulo(12f, -8f, 3f, b); p.Circulo(24f, 4f, 3f, b); p.Sacar();
        }
    }
}
