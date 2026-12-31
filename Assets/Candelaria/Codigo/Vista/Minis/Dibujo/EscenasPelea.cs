using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    // Aquí va solo lo que en 2D se permite: barras, teclas, iconos y textos. El lugar y los personajes son de Escenario/.

    /// <summary>Aguante del rival, tus caras y el aviso de por dónde viene.</summary>
    sealed class ECornetes : Escena
    {
        Traje riv; string frase = ""; float tf = 9f; Cornetes C { get { return (Cornetes)O.J; } } int Vinieron;
        protected override void Preparar() { riv = O.De(C.Rival); }
        protected override void Mover(float dt) { tf += dt; }
        void Dice(string s) { frase = s; tf = 0f; }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "aviso": Vinieron++; O.Suena("mini_aviso"); break; case "quite": O.Suena("paso"); O.Tirar(Obra.Tipo.Polvo, n.X, 600f, 5, 200f, Pal.Miel.Con(0.5f), 20f); break; case "amague": Dice("¡Uuuh, caíste!"); break;
                case "esquivo": O.Gritar(n.N >= 3f ? "¡INTOCABLE!" : "¡PEGA!", 600f, 120f, Pal.Verde.Luz(0.3f), 66f, 0.6f); O.Suena("mini_bien"); break; case "vendido": O.Gritar("¡AMAGUE!", 600f, 400f, Pal.Ambar, 60f); O.Suena("risa"); break; case "choca": O.Gritar("¡GUARDIA!", 600f, 330f, Pal.Crema, 44f, 0.5f); O.Suena("mini_mal"); O.Sacudir(0.3f); break;
                case "pego": Sitio g = O.Donde("rival", 600f, 235f); O.Suena("golpe"); O.Sacudir(0.55f); O.Gritar(n.N > 1f ? "¡POF!" : "¡PAF!", g.X + 170f * C.Mano, g.Y - 50f, Pal.Miel, 84f, 0.5f); O.Tirar(Obra.Tipo.Estrella, g.X, g.Y, 12, 520f, Pal.Miel, 20f); O.Tirar(Obra.Tipo.Pelo, g.X, g.Y, 8, 420f, riv.Pelaje, 14f); break;
                case "mepegan": O.Suena("golpe"); O.Suena("mini_mal"); O.Sacudir(1f); O.Gritar("¡PLOP!", 600f, 470f, Pal.Rojo.Luz(0.2f), 90f, 0.6f); O.Tirar(Obra.Tipo.Estrella, n.X, n.Y, 14, 560f, Pal.Crema, 20f); O.Tirar(Obra.Tipo.Pelo, n.X, n.Y, 10, 420f, Yo.Pelaje, 14f); Dice(O.Junto ? C.Recibidos == 1 ? "¡En la pera!" : C.Recibidos == 2 ? "Con cariño, perro" : "¿Te sirvo otro?" : C.Recibidos == 1 ? "¿Qué mirai?" : C.Recibidos == 2 ? "¿Te colaste?" : "Aquí los turnos los doy yo"); break;
                case "ko": O.Suena("campana"); O.Sacudir(1f); O.Gritar("¡K.O.!", 600f, 250f, Pal.Miel, 150f, 1.2f); O.Tirar(Obra.Tipo.Estrella, 600f, 230f, 30, 760f, Pal.Miel, 26f); Dice("Ya, si era una talla"); break;
            }
        }
        public override void Teclas(List<Tecla> l)
        {
            Cornetes c = C; bool ense = Vinieron <= 3 && c.F == Cornetes.Paso_.Avisa && c.Quite == 0, ab = c.F == Cornetes.Paso_.Abierto; l.Add(K("A", "esquiva", M.A, ense && c.Viene > 0)); l.Add(K("S", "agáchate", M.S, ense && c.Viene == 0)); l.Add(K("D", "esquiva", M.D, ense && c.Viene < 0)); l.Add(K("Espacio", "pega", M.Accion, ab));
        }
        public override void Pintar(Pincel p)
        {
            Cornetes c = C; p.Nivel(0); Sitio r = O.Donde("rival", 600f, 220f), g = O.Donde("golpe", 600f + c.Viene * 190f, c.Viene == 0 ? 400f : 170f); float an = c.Aguante * 40f + 26f;
            p.Caja(600f - an * 0.5f, 34f, an, 50f, 25f, Pal.Negro.Con(0.55f)); for (int i = 0; i < c.Aguante; i++) { float x = 600f + (i - (c.Aguante - 1) * 0.5f) * 40f; bool va = i >= c.Aguante - c.Dano; p.Estrella(x, 59f, 19f, 5, 0.5f, 0f, Pal.Tinta); p.Estrella(x, 59f, 14f, 5, 0.5f, va ? T * 2f : 0f, va ? Pal.Tinta.Luz(0.2f) : Pal.Miel); }
            p.Caja(24f, 566f, 214f, 72f, 26f, Pal.Negro.Con(0.55f)); for (int i = 0; i < Cornetes.MaxRecibidos; i++) p.Corazon(56f + i * 50f, 604f, i < c.VidasMias ? 20f + (c.VidasMias == 1 ? 3f * Mate.Sen(T * 12f) : 0f) : 15f, i < c.VidasMias ? Pal.Rojo : Pal.Crema.Con(0.22f));
            // el aviso, encima del puño que sube
            float sube = c.F == Cornetes.Paso_.Avisa ? Mate.Suave(Mate.Uno(c.TF / c.Aviso) * 3f) : 0f; if (sube > 0.05f) { float z = 0.8f + 0.25f * Mate.Sen(T * 30f), y = c.Viene == 0 ? g.Y + 20f : g.Y - 62f, x = g.X + c.Viene * 34f; p.Halo(g.X, g.Y, 84f, 84f, Pal.Rojo.Con(0.6f * sube)); p.Estrella(x, y, 40f * z, 8, 0.6f, T * 3f, Pal.Rojo); p.Texto("!", x, y + 1f, 46f, Pal.Crema); }
            if (tf < 1.5f) { p.Nivel(1); Globo(p, frase, Math.Min(990f, r.X + 380f), Math.Min(520f, r.Y + 250f), 30f, 300f, r.X + 84f, r.Y + 26f); p.Nivel(0); }
        }
    }

    /// <summary>Tercer tiempo: quién va ganando metros y el compás de los pasos.</summary>
    sealed class EScrum : Escena
    {
        Scrum S { get { return (Scrum)O.J; } } string orden = ""; float to = 9f, pos;
        protected override void Mover(float dt) { to += dt; pos = Mate.Amort(pos, S.Pos, 14f, dt); }
        public override void AlNota(in Nota n)
        {
            switch (n.Clave)
            {
                case "agachense": orden = "Agáchense..."; to = 0f; O.Suena("mini_aviso"); break; case "toquen": orden = "Toquen..."; to = 0f; O.Suena("mini_aviso"); break; case "ya": orden = "¡YA!"; to = 0f; O.Suena("silbato"); O.Sacudir(0.8f); O.Gritar("¡YA!", 600f, 250f, Pal.Miel, 130f, 0.6f); break; case "anticipado": O.Gritar("¡Antes no!", 600f, 330f, Pal.Rojo.Luz(0.2f), 60f); O.Suena("mini_mal"); break;
                case "paso": Sitio d = O.Donde("pies", 330f + pos * 230f, 560f); O.Suena("paso"); O.Tirar(Obra.Tipo.Polvo, d.X, d.Y, 5, 200f, new Tono(150, 104, 66), 20f, -0.8f, -0.3f); break; case "pasolento": O.Suena("paso"); O.Gritar("lento", 330f, 600f, Pal.Crema, 30f, 0.35f); break; case "resbala": O.Suena("tropiezo"); O.Gritar("¡patina!", 330f, 596f, Pal.Rojo.Luz(0.2f), 40f, 0.4f); break;
                case "infla": O.Suena("mini_aviso"); break; case "aguanto": O.Gritar("¡AGUANTÓ!", 600f, 230f, Pal.Verde.Luz(0.2f), 68f); O.Suena("mini_bien"); O.Sacudir(0.4f); break; case "cedio": O.Gritar("¡PARA ATRÁS!", 600f, 230f, Pal.Rojo.Luz(0.2f), 68f); O.Suena("golpe"); O.Sacudir(0.9f); break;
            }
        }
        public override void Teclas(List<Tecla> l) { Scrum s = S; bool in_ = s.Infla > 0; l.Add(K("A", "", M.A, s.Vale && !in_ && s.Pie >= 0 && s.TPaso > 0.16f)); l.Add(K("D", "una y una, parejo", M.D, s.Vale && !in_ && s.Pie <= 0 && s.TPaso > 0.16f)); l.Add(K("Espacio", "aguanta el empujón", M.Accion, in_)); }
        public override void Pintar(Pincel p)
        {
            Scrum s = S; p.Nivel(0); float inf = s.Infla == 1 ? Mate.Uno(s.TInfla / Scrum.AvisoInfla) : s.Infla == 2 ? 1f : 0f; if (inf > 0f) { Sitio e = O.Donde("ellos", 790f, 420f); p.Halo(e.X, e.Y, 260f * inf, 210f * inf, Pal.Rojo.Con(0.35f)); } if (s.Vale && !O.J.Termino) O.Sacudir(0.05f);
            // barra de posición: el balón entre las dos líneas
            p.Caja(250f, 34f, 700f, 34f, 17f, Pal.Negro.Con(0.55f)); p.Caja(256f, 40f, 344f + 344f * pos, 22f, 11f, Pal.Verde); p.Caja(600f + 344f * pos, 40f, 344f - 344f * pos, 22f, 11f, Pal.Rojo); p.Meter(); p.Mover(600f + 344f * pos, 51f); p.Girar(pos * 6f); p.Elipse(0f, 0f, 33f, 22f, new Tono(170, 92, 52), new Tono(110, 52, 40)); p.Linea(-13f, 0f, 13f, 0f, 3f, Pal.Crema); for (int i = -1; i <= 1; i++) p.Linea(i * 7f, -5f, i * 7f, 5f, 3f, Pal.Crema); p.Sacar();
            // metrónomo: hay que pisar cuando el puntito está en lo verde
            if (s.Vale && inf <= 0f) { float x0 = 390f, w = 420f, k = w / 0.55f, u = Math.Min(0.55f, s.TPaso); p.Caja(x0 - 9f, 598f, w + 18f, 40f, 20f, Pal.Negro.Con(0.6f)); p.Caja(x0, 606f, w, 24f, 12f, Pal.Rojo.Sombra(0.2f)); p.Caja(x0 + Scrum.Rapido * k, 606f, w - Scrum.Rapido * k, 24f, 10f, Pal.Ambar); p.Caja(x0 + Scrum.Rapido * k, 606f, (Scrum.Lento - Scrum.Rapido) * k, 24f, 6f, Pal.Verde); p.Circulo(x0 + u * k, 618f, 19f, Pal.Tinta); p.Circulo(x0 + u * k, 618f, 14f, Pal.Crema); p.Texto(s.Pie <= 0 ? "D" : "A", x0 + u * k, 619f, 20f, Pal.Tinta); }
            if (inf > 0f) { p.Nivel(1); float z = 1f + 0.06f * Mate.Sen(T * 24f); p.Texto(s.Infla == 1 ? "¡SE INFLAN!" : "¡AGUANTA!", 600f, 170f, 74f, s.Infla == 1 ? Pal.Ambar : Pal.Rojo.Luz(0.15f), 0, z, Pal.Negro); Obra.Teclon(p, "Espacio", 600f, 596f, 190f, 62f, M.Accion, true, T); p.Nivel(0); }
            if (!s.Vale) { p.Nivel(1); Globo(p, orden == "" ? "A la cuenta..." : orden, 600f, 180f, 50f, 600f, 600f, 270f, orden == "Toquen..."); p.Nivel(0); }
        }
    }

    /// <summary>El nivel de equilibrio y las salidas que te quedan.</summary>
    sealed class EDerecho : Escena
    {
        string frase = "Camine derechito"; float tf; Derecho D { get { return (Derecho)O.J; } }
        protected override void Mover(float dt) { tf += dt; }
        public override void AlNota(in Nota n) { if (n.Clave != "afuera") return; O.Suena("silbato"); O.Sacudir(0.8f); O.Gritar("¡PISÓ AFUERA!", 600f, 250f, Pal.Rojo.Luz(0.2f), 74f); O.Tirar(Obra.Tipo.Polvo, n.X, n.Y, 14, 320f, Pal.Crema, 26f); frase = D.Salidas == 1 ? "Una cerveza, ¿no?" : "Ese no es el cono"; tf = 0f; }
        public override void Teclas(List<Tecla> l) { Derecho d = D; float q = d.Incl + 0.4f * d.Vel; l.Add(K("A", "te endereza a la izquierda", M.A, q > 0.3f)); l.Add(K("D", "te endereza a la derecha", M.D, q < -0.3f)); }
        public override void Pintar(Pincel p)
        {
            Derecho d = D; float inc = d.Incl / Math.Max(0.6f, d.Limite); Sitio pa = O.Donde("paco", 214f, 240f);
            // nivel de equilibrio arriba al medio
            p.Nivel(1); float ox = 600f, oy = 206f, r = 138f; p.Anillo(ox, oy, r, 40f, Pal.Negro.Con(0.5f), Mate.PI * 1.14f, Mate.PI * 1.86f); p.Anillo(ox, oy, r, 28f, Pal.Rojo, Mate.PI * 1.16f, Mate.PI * 1.84f); p.Anillo(ox, oy, r, 28f, Pal.Ambar, Mate.PI * 1.25f, Mate.PI * 1.75f); p.Anillo(ox, oy, r, 28f, Pal.Verde, Mate.PI * 1.36f, Mate.PI * 1.64f); float a = Mate.PI * (1.5f + 0.33f * Mate.Limitar(inc, -1f, 1f)); p.Linea(ox + Mate.Cos(a) * 92f, oy + Mate.Sen(a) * 92f, ox + Mate.Cos(a) * 172f, oy + Mate.Sen(a) * 172f, 11f, Pal.Tinta); p.Linea(ox + Mate.Cos(a) * 92f, oy + Mate.Sen(a) * 92f, ox + Mate.Cos(a) * 172f, oy + Mate.Sen(a) * 172f, 5f, Pal.Crema);
            for (int i = 0; i < d.MaxSalidas; i++) { float x = 1010f + i * 56f; p.Circulo(x, 604f, 25f, Pal.Negro.Con(0.55f)); if (i < d.Salidas) { p.Linea(x - 11f, 593f, x + 11f, 615f, 8f, Pal.Rojo); p.Linea(x + 11f, 593f, x - 11f, 615f, 8f, Pal.Rojo); } else p.Circulo(x, 604f, 13f, Pal.Verde); }
            if (tf < 2.2f) Globo(p, frase, Math.Max(180f, pa.X - 20f), Math.Max(90f, pa.Y - 74f), 30f, 260f, pa.X, pa.Y); p.Nivel(0);
        }
    }
}
