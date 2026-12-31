using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    /// <summary>La ventana del instalador: barra, aguja y errores. Ocupa la mitad de abajo; arriba se ve el capó del auto.</summary>
    sealed class EMods : Escena
    {
        string frase = "Noventa y nueve por ciento... ya casi..."; float tf; Mods D { get { return (Mods)O.J; } } readonly List<string> ventanas = new List<string>();
        protected override void Mover(float dt) { tf += dt; }
        void Dice(string s) { frase = s; tf = 0f; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "clavada": O.Suena("mini_bien"); O.Suena("magia"); O.Gritar("¡CLAVADA!", n.X, 330f, Pal.Verde.Luz(0.3f), 66f, 0.6f); O.Tirar(Obra.Tipo.Estrella, n.X, 452f, 16, 480f, Pal.Verde, 18f); O.Sacudir(0.3f); Dice(D.Faltan > 0 ? "Es fake, pero fake del bueno" : "Key europea, no necesitas VPN"); break;
                case "fallo": O.Suena("mini_mal"); O.Suena("vidrio"); O.Sacudir(0.8f); ventanas.Add(n.Txt); O.Tirar(Obra.Tipo.Humo, n.X, 452f, 8, 120f, Pal.Crema.Con(0.5f), 26f); Dice("¿Reembolso? Reinicia y me cuentas"); break; case "salto": O.Suena("aguja"); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Mods d = D; l.Add(K("Espacio", "cuando la aguja pase por lo verde", M.Accion, !d.Cargando && d.Bloqueo <= 0f && Math.Abs(d.Aguja - d.Zona) < d.AnchoZona * 0.5f)); }
        public override void Pintar(Pincel p)
        {
            Mods d = D; p.Nivel(0);
            // ventana de instalación de los noventa
            float x = 110f, y = 318f, w = 980f, h = 318f; p.Caja(x + 8f, y + 14f, w, h, 12f, Pal.Negro.Con(0.45f)); p.Caja(x, y, w, h, 12f, new Tono(232, 214, 200, 244), new Tono(206, 182, 176, 244)); p.Caja(x + 6f, y + 6f, w - 12f, 40f, 8f, new Tono(0, 150, 128), new Tono(60, 60, 130)); p.Texto("Instalador Rive Mods 0.99 (original trucho)", x + 26f, y + 27f, 23f, Pal.Crema, -1); for (int i = 0; i < 3; i++) p.Caja(x + w - 46f - i * 40f, y + 11f, 32f, 30f, 6f, i == 0 ? Pal.Rojo : new Tono(214, 196, 188)); p.Texto("x", x + w - 30f, y + 24f, 24f, Pal.Crema);
            string nombre = d.Titulo.StartsWith("Instalando ", StringComparison.Ordinal) ? d.Titulo.Substring(11) : d.Titulo; p.Texto(d.Cargando ? "Copiando archivos que no son tuyos..." : "Se pegó en 99%. Clávala en el 100%", x + 44f, y + 72f, 27f, Pal.Tinta, -1); float car = d.Cargando ? Mate.Uno(d.T / Mods.Carga) : 1f; p.Texto((int)(99f * car) + "%", x + w - 44f, y + 72f, 36f, d.Cargando ? Pal.Tinta : Pal.Rojo.Sombra(0.1f), 1);
            // la barra con la zona y la aguja
            float bx = Mods.X(0f), bw = Mods.X(1f) - bx, by = 424f, bh = 78f; p.Caja(bx - 14f, by - 12f, bw + 28f, bh + 24f, 20f, new Tono(120, 92, 104)); p.Caja(bx - 8f, by - 6f, bw + 16f, bh + 12f, 14f, new Tono(58, 38, 62)); int blo = 26; for (int i = 0; i < blo * car; i++) p.Caja(bx + i * bw / blo + 3f, by + 6f, bw / blo - 6f, bh - 12f, 5f, new Tono(120, 90, 190).Luz(i % 2 * 0.06f), new Tono(84, 58, 150));
            if (!d.Cargando)
            {
                float zx = Mods.X(d.Zona), zw = bw * d.AnchoZona, no = d.TSalto < 0.2f ? 1.35f - 0.35f * d.TSalto / 0.2f : 1f; bool ve = !d.Titila || (int)(T * 24f) % 2 == 0; if (ve) { p.Halo(zx, by + bh * 0.5f, zw * 1.5f, 130f, Pal.Verde.Con(0.55f)); p.Caja(zx - zw * 0.5f, by + bh * 0.5f - bh * 0.62f * no, zw, bh * 1.24f * no, 10f, Pal.Verde.Luz(0.25f), Pal.Verde.Sombra(0.12f)); p.Texto("100%", zx, by + bh + 32f, 26f, Pal.Verde.Sombra(0.45f)); }
                float ax = Mods.X(d.Aguja); Tono ac = d.Bloqueo > 0f ? new Tono(150, 130, 140) : Pal.Rojo; p.Caja(ax - 6f, by - 20f, 12f, bh + 40f, 6f, Pal.Crema); p.Caja(ax - 3.5f, by - 18f, 7f, bh + 36f, 3f, ac); p.Tres(ax - 20f, by - 34f, ax + 20f, by - 34f, ax, by - 5f, ac); p.Tres(ax - 20f, by + bh + 34f, ax + 20f, by + bh + 34f, ax, by + bh + 5f, ac);
            }
            // clavadas y errores
            int tot = d.Clavadas + d.Faltan; for (int i = 0; i < tot; i++) { float cx = x + 66f + i * 62f, cy = y + 262f; bool si = i < d.Clavadas; float z = si && i == d.Clavadas - 1 && d.TAcierto < 0.3f ? 1f + (0.3f - d.TAcierto) * 2f : 1f; p.Circulo(cx, cy, 25f * z, si ? Pal.Verde.Sombra(0.15f) : new Tono(150, 122, 128)); if (si) { p.Linea(cx - 13f, cy, cx - 3f, cy + 11f, 8f, Pal.Crema); p.Linea(cx - 3f, cy + 11f, cx + 14f, cy - 11f, 8f, Pal.Crema); } else p.Texto((i + 1).ToString(), cx, cy, 28f, Pal.Crema); }
            for (int i = 0; i < d.MaxFallos; i++) { float cx = x + 660f + i * 56f, cy = y + 262f; bool ma = i < d.Fallos; p.Caja(cx - 23f, cy - 23f, 46f, 46f, 10f, ma ? Pal.Rojo : new Tono(186, 160, 160)); if (ma) { p.Linea(cx - 12f, cy - 12f, cx + 12f, cy + 12f, 8f, Pal.Crema); p.Linea(cx + 12f, cy - 12f, cx - 12f, cy + 12f, 8f, Pal.Crema); } } p.Texto(d.MaxFallos == 1 ? "un error y se cae" : "a los " + d.MaxFallos + " errores se cae", x + w - 34f, y + 304f, 19f, Pal.Tinta.Con(0.7f), 1); p.Texto(nombre, x + 270f, y + 262f, 28f, new Tono(0, 110, 94), -1);
            p.Nivel(1); if (tf < 2.6f) { Sitio q = O.Donde("mods", 930f, 120f); Globo(p, frase, Math.Min(930f, q.X - 260f), Math.Max(84f, q.Y - 10f), 27f, 330f, q.X - 74f, q.Y + 34f); }
            for (int i = Math.Max(0, ventanas.Count - 3); i < ventanas.Count; i++) { bool ult = i == ventanas.Count - 1; float z = ult && d.TFallo < 0.16f ? 0.6f + 0.4f * d.TFallo / 0.16f + 0.1f : 1f; p.Meter(); p.Mover(262f + (i - Math.Max(0, ventanas.Count - 3)) * 40f, 120f + (i - Math.Max(0, ventanas.Count - 3)) * 44f); p.Escalar(z); p.Caja(-210f, -52f + 8f, 420f, 112f, 10f, Pal.Negro.Con(0.4f)); p.Caja(-210f, -52f, 420f, 112f, 10f, new Tono(240, 226, 214)); p.Caja(-206f, -48f, 412f, 32f, 7f, Pal.Rojo.Sombra(0.1f)); p.Texto("Error", -192f, -32f, 21f, Pal.Crema, -1); p.Circulo(-168f, 22f, 23f, Pal.Rojo); if (ult) p.Texto("!", -168f, 22f, 32f, Pal.Crema); if (ult) p.Texto(ventanas[i], -130f, 22f, 25f, Pal.Tinta, -1); p.Sacar(); } p.Nivel(0);
        }
    }

    /// <summary>La fuerza, el marcador y los gritos. La mesa, los vasos y la mira son 3D.</summary>
    sealed class EBeerpong : Escena
    {
        Beerpong B { get { return (Beerpong)O.J; } } public override bool ConTermometro { get { return false; } }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "tiro": O.Suena("pelota"); break; case "adentro": O.Suena("mini_bien"); O.Suena("agua"); O.Sacudir(0.35f); Sitio v = O.Donde("vaso", 600f, 330f); float x = v.X, y = v.Y + 40f; O.Gritar("¡ADENTRO!", 600f, 210f, Pal.Verde.Luz(0.3f), 92f); O.Tirar(Obra.Tipo.Gota, x, y - 50f, 18, 480f, Pal.Miel, 14f, 0f, -1f); O.Tirar(Obra.Tipo.Estrella, x, y - 50f, 10, 420f, Pal.Miel, 16f); break;
                case "corto": O.Suena("pelota"); O.Gritar("Corto", 600f, 250f, Pal.Ambar, 68f); break; case "largo": O.Suena("pelota"); O.Suena("risa"); O.Gritar("¡En la frente!", 600f, 210f, Pal.Ambar, 68f); break; case "borde": O.Suena("pelota"); O.Gritar("¡Por un pelo!", 600f, 250f, Pal.Ambar, 68f); break; case "rival": O.Suena("mini_mal"); O.Suena("agua"); O.Gritar("Metió él", 260f, 380f, Pal.Rojo.Luz(0.2f), 48f); O.Tirar(Obra.Tipo.Gota, 170f, 590f, 12, 360f, Pal.Miel, 12f, 0f, -1f); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Beerpong b = B; l.Add(K("A", "", M.A)); l.Add(K("D", "o mouse: apunta", M.D)); bool ya = b.Q == Beerpong.Turno.Apunta && b.Carga && b.VasoDe(b.X, b.Fuerza) >= 0; l.Add(K("Espacio", b.Carga ? "¡suelta en lo que brilla!" : "mantén y suelta", M.Accion, ya || b.Q == Beerpong.Turno.Apunta && !b.Carga && b.TQ > 1.6f)); }
        public override void Pintar(Pincel p)
        {
            Beerpong b = B; p.Nivel(0); int fila = b.Carga ? b.FilaDe(b.Fuerza) : -1;
            // fuerza: cada franja verde es una fila que todavía tiene vasos
            p.Nivel(1); float bx = 1096f, y0 = 600f, h = 420f; p.Caja(bx - 34f, y0 - h - 14f, 68f, h + 28f, 30f, Pal.Negro.Con(0.6f)); p.Caja(bx - 24f, y0 - h - 4f, 48f, h + 8f, 22f, new Tono(92, 52, 74)); string[] fs = { "3", "2", "1" }; for (int f = 0; f < 3; f++) { bool que = false; foreach (Beerpong.Vaso v in b.Vasos) if (!v.Fuera && v.Fila == f) que = true; float yc = y0 - h * Beerpong.Fuerzas[f], hh = h * b.ErrorFuerza; p.Caja(bx - 24f, yc - hh, 48f, hh * 2f, 6f, que ? f == fila ? Pal.Verde.Luz(0.4f) : Pal.Verde : new Tono(120, 86, 104)); if (que) { Icono(p, bx + 58f, yc + 16f, 0.36f, f == fila); p.Texto(fs[f], bx, yc + 1f, 22f, Pal.Tinta); } }
            float yf = y0 - h * b.Fuerza; p.Caja(bx - 33f, yf - 7f, 66f, 14f, 7f, Pal.Tinta); p.Caja(bx - 29f, yf - 4f, 58f, 8f, 4f, b.Carga ? Pal.Miel : Pal.Crema); p.Texto("FUERZA", bx, y0 - h - 34f, 21f, Pal.Crema, 0, 1f, Pal.Negro);
            // marcador grande: cómo vas
            p.Caja(30f, 470f, 250f, 162f, 28f, Pal.Negro.Con(0.62f)); p.Texto("TÚ", 88f, 498f, 25f, Pal.Miel); p.Texto(b.Metidos.ToString(), 88f, 548f, 66f, Pal.Crema); p.Texto(b.RivalSeVe ? "ÉL" : "FALTAN", 212f, 498f, 25f, b.RivalSeVe ? Pal.Rosa : Pal.Miel); p.Texto(b.RivalSeVe ? b.MetioRival.ToString() : (b.Tiros - b.Hechos).ToString(), 212f, 548f, 66f, Pal.Crema); for (int i = 0; i < b.Tiros; i++) p.Circulo(155f + (i - (b.Tiros - 1) * 0.5f) * 34f, 604f, 10f, i < b.Hechos ? Pal.Crema.Con(0.25f) : Pal.Ambar); p.Nivel(0);
        }
        static void Icono(Pincel p, float x, float y, float e, bool prende) { if (prende) p.Halo(x, y - 40f * e, 84f * e, 84f * e, Pal.Miel.Con(0.9f)); float r = 43f * e, h = 82f * e; Tono c = new Tono(232, 66, 58); p.Cuatro(x - r, y - h, x + r, y - h, x + r * 0.74f, y, x - r * 0.74f, y, c.Luz(0.12f), c.Sombra(0.25f)); p.Elipse(x, y - h, r * 1.04f, r * 0.36f, Pal.Crema); }
    }

    /// <summary>El letrero de si mira o no, el avance, las sospechas y el saludo.</summary>
    sealed class EMano : Escena
    {
        string frase = "No me mirís, mira pa allá"; float tf; Mano D { get { return (Mano)O.J; } } static readonly string[] flecha = { "A", "S", "W", "D" };
        protected override void Mover(float dt) { tf += dt; }
        void Dice(string s) { frase = s; tf = 0f; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "silba": O.Suena("silbato"); O.Tirar(Obra.Tipo.Nota, O.Donde("vigila", 640f, 120f).X + 50f, O.Donde("vigila", 640f, 120f).Y + 30f, 3, 90f, Pal.Miel, 22f); break; case "mira": O.Suena("mini_aviso"); break; case "sospecha": O.Suena("mini_mal"); O.Sacudir(0.9f); O.Gritar("¿TODO BIEN POR AQUÍ?", 600f, 250f, Pal.Rojo.Luz(0.2f), 58f); Dice("La mano, wn, la MANO"); break;
                case "tomada": O.Suena("golpe"); O.Sacudir(0.4f); O.Gritar("¡El saludo!", 600f, 160f, Pal.Miel, 80f); O.Tirar(Obra.Tipo.Estrella, 600f, 420f, 12, 420f, Pal.Miel, 18f); break; case "saludo": O.Suena("mini_bien"); O.Tirar(Obra.Tipo.Estrella, 600f, 430f, 8, 380f, Pal.Verde, 16f); break; case "malsaludo": O.Suena("mini_mal"); O.Sacudir(0.4f); Dice("Era con giro"); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Mano d = D; if (d.Saludando) { for (int i = 0; i < 4; i++) l.Add(K(flecha[i], i == 0 ? "palma" : i == 1 ? "abajo" : i == 2 ? "puño" : "giro", i == 0 ? M.A : i == 1 ? M.S : i == 2 ? M.W : M.D, d.Indice < 3 && d.Saludo[d.Indice] == i)); return; } l.Add(K("Espacio", d.O == Mano.Ojo.Mira ? "¡suelta, que mira!" : d.O == Mano.Ojo.Avisa ? "¡suelta ya!" : "mantén: estira la mano", M.Accion, d.O == Mano.Ojo.Fuera && !M.Accion)); }
        public override void Pintar(Pincel p)
        {
            Mano d = D; bool mira = d.O == Mano.Ojo.Mira && !d.Saludando, avisa = d.O == Mano.Ojo.Avisa && !d.Saludando; Sitio yo = O.Donde("yo", 220f, 262f), el = O.Donde("el", 978f, 262f);
            // el letrero que se entiende al tiro: verde estira, amarillo guarda, rojo quieto
            if (!d.Saludando) { Tono lc = mira ? Pal.Rojo : avisa ? Pal.Ambar : Pal.Verde; float z = mira || avisa ? 1f + 0.05f * Mate.Sen(T * 28f) : 1f; p.Meter(); p.Mover(600f, 96f); p.Escalar(z); p.Circulo(0f, 6f, 63f, Pal.Negro.Con(0.45f)); p.Circulo(0f, 0f, 62f, Pal.Crema); p.Circulo(0f, 0f, 53f, lc); float ap = mira ? 1f : avisa ? 0.5f : 0f; if (ap > 0f) { p.Elipse(0f, 0f, 36f, 25f * ap, Pal.Blanco); p.Circulo(0f, 0f, 13f * (0.5f + 0.5f * ap), Pal.Tinta); } else p.Curva(-36f, -3f, 0f, 22f, 36f, -3f, 8f, Pal.Tinta); p.Texto(mira ? "¡MIRA!" : avisa ? "¡OJO!" : "DALE", 0f, 88f, 36f, lc.Luz(0.25f), 0, 1f, Pal.Negro); p.Sacar(); }
            if (mira) { p.Texto("fiu fiu", yo.X, yo.Y + 8f * Mate.Sen(T * 5f), 32f, Pal.Miel, 0, 1f, Pal.Negro); if (tf >= 2.2f) p.Texto("fiu fiu", el.X, el.Y - 8f * Mate.Sen(T * 5f), 32f, Pal.Miel, 0, 1f, Pal.Negro); }
            // avance y sospechas
            p.Nivel(1); if (!d.Saludando) { p.Caja(350f, 590f, 500f, 42f, 21f, Pal.Negro.Con(0.6f)); p.Caja(357f, 597f, Math.Max(28f, 486f * Mate.Uno(d.Avance)), 28f, 14f, Pal.Verde.Luz(0.15f), Pal.Verde.Sombra(0.15f)); p.Texto("la mano", 600f, 612f, 24f, Pal.Crema, 0, 1f, Pal.Negro); } for (int i = 0; i < d.MaxSospechas; i++) { float x = 1156f - i * 58f; p.Circulo(x, 52f, 25f, Pal.Negro.Con(0.6f)); p.Elipse(x, 52f, 17f, 11f, i < d.Sospechas ? Pal.Rojo : Pal.Crema.Con(0.3f)); if (i < d.Sospechas) p.Circulo(x, 52f, 6f, Pal.Tinta); }
            if (d.Saludando) for (int i = 0; i < 3; i++) { float x = 600f + (i - 1) * 190f, z = i == d.Indice ? 1.16f + 0.05f * Mate.Sen(T * 18f) : 0.92f; p.Meter(); p.Mover(x, 224f); p.Escalar(z); bool ya = i < d.Indice; p.Caja(-74f, -74f + 9f, 148f, 148f, 28f, Pal.Negro.Con(0.5f)); p.Caja(-74f, -74f, 148f, 148f, 28f, ya ? Pal.Verde : i == d.Indice ? Pal.Miel : Pal.Crema); p.Flecha(0f, -10f, 44f, d.Saludo[i], Pal.Tinta); p.Texto(flecha[d.Saludo[i]], 0f, 52f, 26f, Pal.Tinta); p.Sacar(); }
            if (tf < 2.2f && !d.Saludando) Globo(p, frase, Math.Min(1040f, el.X + 40f), Math.Max(150f, el.Y - 50f), 28f, 250f, el.X, el.Y + 24f); p.Nivel(0);
        }
    }

    /// <summary>Cuántas quedan, qué mano es la de la señora y el chancletazo.</summary>
    sealed class EEmpanadas : Escena
    {
        Empanadas D { get { return (Empanadas)O.J; } } string frase = "Un ratito no más, mijo"; float tf;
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
            Empanadas d = D; p.Nivel(0); int q = Math.Max(0, d.Quedan); for (int i = 0; i < d.Garras.Count; i++) { Empanadas.Garra g = d.Garras[i]; if (g.T > d.T) break; if (g.Q != 1) continue; float x = Empanadas.X(g.Lugar), y = Empanadas.Y(g.Lugar), ap = Mate.Uno((g.TQ - g.Dura + 0.35f) / 0.35f); if (g.Senora) p.Texto("NO", x, y - 2f, 46f, Pal.Crema, 0, 1f, Pal.Vino); else if (ap > 0f) p.Texto("!", x, y - 84f, 60f, Pal.Rojo.Luz(0.2f), 0, 0.8f + 0.3f * ap, Pal.Negro); }
            p.Nivel(1);
            p.Caja(506f, 596f, 188f, 58f, 29f, Pal.Negro.Con(0.62f)); Empanada(p, 552f, 626f, 0.5f, 0f); p.Texto("x " + q, 628f, 626f, 40f, q >= 6 ? Pal.Verde.Luz(0.3f) : q >= 3 ? Pal.Miel : Pal.Rojo.Luz(0.2f), 0, 1f, Pal.Negro);
            if (tf < 2f) Globo(p, frase, 850f, 52f, 28f, 330f, 1040f, 66f, d.TChancla < 1.4f);
            if (d.TChancla < 0.5f) { p.Nivel(2); p.Texto("¡CHANCLETAZO!", 600f, 330f, 110f, Pal.Crema, 0, 1f, Pal.Negro); } p.Nivel(0);
        }
        // icono
        static void Empanada(Pincel p, float x, float y, float e, float g)
        {
            p.Meter(); p.Mover(x, y); p.Girar(g); p.Escalar(e); Tono c = new Tono(246, 190, 96), b = new Tono(196, 112, 48); p.Elipse(0f, 24f, 60f, 12f, Pal.Negro.Con(0.22f)); for (int i = 0; i <= 16; i++) { float a = Mate.PI * i / 16f; p.P(Mate.Cos(a) * 58f, 20f - Mate.Sen(a) * 58f); } p.Relleno(c, b); for (int i = 0; i < 8; i++) p.Circulo(-49f + i * 14f, 21f, 9f, i % 2 == 0 ? c.Luz(0.1f) : c.Sombra(0.08f)); p.Halo(-14f, -14f, 26f, 18f, Pal.Crema.Con(0.7f)); p.Circulo(12f, -8f, 3f, b); p.Circulo(24f, 4f, 3f, b); p.Sacar();
        }
    }
}
