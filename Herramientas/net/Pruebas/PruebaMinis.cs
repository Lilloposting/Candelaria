using System;
using System.Collections.Generic;
using System.Text;
using Cande.Minijuegos;

namespace Cande.Pruebas
{
    static class PruebaMinis
    {
        public static readonly string[] Tipos = { "cornetes", "mods", "banquita", "beerpong", "baile", "scrum", "fondo_blanco", "mano", "derecho", "timbre", "preguntas", "empanadas" };
        const string Erminio = "4;0;/¿Cuántos nietos tiene, don Erminio?;*;Siete;Ninguno que llame;Perdí la cuenta/¿Y la rodilla?;2;¿Qué rodilla?;Ahí, con el frío;Tengo un after/¿Se tomó los remedios?;1;Con agüita;Con piscola;Setenta treinta/¿Cuántos nietos me dijo?;=1;Perdí la cuenta;Siete;Ninguno que llame";
        /// <summary>El mismo texto que manda la sala, con los datos de ENCUENTROS.md.</summary>
        public static string Texto(string tipo, float n)
        {
            switch (tipo)
            {
                case "cornetes": return "cornetes|¡CORNETES!|A y D esquivan, S se agacha, Espacio pega|choro_copec;6;1";
                case "mods": return "mods|Instalando Pata de fibra|Espacio justo en el 100%|pata_de_fibra;3;3";
                case "banquita": return "banquita|La banquita de Abdo|Espacio de a poquito, sin pelar el ojo|15;1";
                case "beerpong": return "beerpong|Beerpong|Apunta, mantén Espacio y suelta|6;4;2;anfitrion_after";
                case "baile": return "baile|La pista|Flechas al ritmo|cumbia;24;t";
                case "scrum": return "scrum|Scrum contra el COBS|A y D alternadas, sin patinar. Espacio aguanta|1.50;del_cobs";
                case "fondo_blanco": return "fondo_blanco|Fondo blanco|Mantén Espacio para empinar, suelta para bajar|" + Mate.Mezcla(11f, 8.8f, n).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ";del_cobs";
                case "mano": return "mano|Hacer mano|Mantén Espacio cuando no mire. Después copia el saludo|segurito;3";
                case "derecho": return "derecho|Camine derechito|A y D para no salirte|10;3;pacos;1.0";
                case "timbre": return "timbre|El que toca el timbre pierde|Aleja el dedo con el mouse o WASD|15;0;Lillo";
                case "preguntas": return "preguntas|¿Don Erminio?|Contesta con A, S o D|" + Erminio;
                default: return "empanadas|Las empanadas de Bils|Palmada a las manos, menos a la de la señora|10;22;beals";
            }
        }
        public static MiniJuego Jugar(string tipo, float n, int semilla, int persona, Action<MiniJuego> cada = null)
        {
            string tx = Texto(tipo, n); if (tipo == "beerpong") { Azar a = new Azar(semilla + 5); int h = 0; for (int i = 0; i < 4; i++) if (a.Prob(0.45f)) h++; tx = "beerpong|Beerpong|x|6;4;" + h + ";anfitrion_after"; }
            MiniJuego j = MiniJuego.Leer(tx, n, semilla); Jugador q = Jugador.De(j, new Persona(persona)); int tope = 60 * 45; while (!j.Termino && tope-- > 0) { j.Avanzar(q.Cuadro(1f / 60f), 1f / 60f); if (cada != null) cada(j); } return j;
        }
        static readonly float[] Niveles = { 0.05f, 0.20f, 0.35f, 0.50f, 0.70f, 0.90f };

        [Prueba] static void TablaDeVictorias()
        {
            string mal = ""; int facil = 0; StringBuilder s = new StringBuilder("\n        gana / a medias, en % (400 personas)          "); foreach (float n in Niveles) s.Append(n.ToString("0.00").PadLeft(10)); s.Append("   dura\n");
            foreach (string t in Tipos)
            {
                s.Append("        " + t.PadRight(46)); float dura = 0f; foreach (float n in Niveles) { int g = 0, m = 0; for (int i = 0; i < 400; i++) { MiniJuego j = Jugar(t, n, i * 31 + 7, i + 1); if (j.Resultado == 1f) g++; else if (j.Resultado == 0.5f) m++; if (n == 0.35f) dura += j.T / 400f; } s.Append(((g / 4) + "/" + (m / 4)).PadLeft(10)); if (n >= 0.2f && n <= 0.7f && (g < 4 * 43 || g > 4 * 73)) mal += " " + t + "(" + n.ToString("0.00") + ")=" + g / 4; if (n == 0.20f) facil = g; if (n == 0.70f && g >= facil) mal += " " + t + " no se pone más difícil"; } s.Append("   " + dura.ToString("0.0") + " s\n");
            }
            Console.WriteLine(s); Ver.Si(mal == "", "entre 45% y 70% de victorias con dificultad 0.20 a 0.70:" + mal);
        }
        /// <summary>Alguien que no juega: aprieta todo, no aprieta nada o deja una tecla pegada.</summary>
        static MiniJuego Trampa(string tipo, int semilla, Func<int, Mando> hacer)
        {
            MiniJuego j = MiniJuego.Leer(Texto(tipo, 0.35f), 0.35f, semilla); Mando a = new Mando(); for (int k = 0; k < 60 * 45 && !j.Termino; k++) { Mando m = hacer(k); m.ABaja = m.A && !a.A; m.DBaja = m.D && !a.D; m.WBaja = m.W && !a.W; m.SBaja = m.S && !a.S; m.AccionBaja = m.Accion && !a.Accion; m.AccionSube = !m.Accion && a.Accion; a = m; j.Avanzar(m, 1f / 60f); } Ver.Si(j.Termino, tipo + " termina solo"); return j;
        }
        [Prueba] static void SinJugarNoSeGana()
        {
            string mal = ""; StringBuilder s = new StringBuilder(); foreach (string t in Tipos)
            {
                int[] g = new int[5]; for (int i = 0; i < 40; i++)
                {
                    if (Trampa(t, i, k => new Mando()).Resultado == 1f) g[0]++; if (Trampa(t, i, k => new Mando { Accion = k % 6 < 3 }).Resultado == 1f) g[1]++; if (Trampa(t, i, k => { int q = k % 8; return new Mando { A = q < 2, S = q >= 2 && q < 4, W = q >= 4 && q < 6, D = q >= 6, Accion = k % 6 < 3 }; }).Resultado == 1f) g[2]++;
                    if (Trampa(t, i, k => new Mando { Accion = true, W = true }).Resultado == 1f) g[3]++; if (Trampa(t, i, k => new Mando { A = k % 8 < 4, D = k % 8 >= 4 }).Resultado == 1f) g[4]++;
                }
                s.Append("\n        " + t.PadRight(14) + " nada " + g[0] + "  espacio " + g[1] + "  todo " + g[2] + "  pegado " + g[3] + "  ad " + g[4] + "  de 40"); foreach (int x in g) if (x > 8) mal += " " + t + " " + x;
            }
            Console.WriteLine(s); Ver.Si(mal == "", "alguien gana sin jugar:" + mal);
        }
        static string Firma(MiniJuego j)
        {
            StringBuilder s = new StringBuilder(); foreach (Nota n in j.Notas) s.Append(n.Clave).Append(((int)n.X)).Append(' '); Baile b = j as Baile; if (b != null) foreach (Baile.Flecha f in b.Flechas) s.Append(f.Carril).Append(f.T.ToString("0.00")); Empanadas e = j as Empanadas; if (e != null) foreach (Empanadas.Garra g in e.Garras) s.Append(g.Lugar).Append(g.Senora ? 'S' : 'L').Append(g.T.ToString("0.00")); return s + " " + j.Puntaje + " " + j.T.ToString("0.00");
        }
        [Prueba] static void MismaSemillaMismoJuego()
        {
            foreach (string t in Tipos)
            {
                HashSet<string> distintas = new HashSet<string>(); for (int sem = 1; sem < 12; sem++)
                {
                    string[] f = new string[3]; float[] dt = { 1f / 30f, 1f / 60f, 1f / 144f }; for (int i = 0; i < 3; i++) { MiniJuego j = MiniJuego.Leer(Texto(t, 0.7f), 0.7f, sem); for (int k = 0; k < 8000 && !j.Termino; k++) j.Avanzar(new Mando(), dt[i]); f[i] = Firma(j); }
                    Ver.Si(f[0] == f[1] && f[1] == f[2], t + ": con la misma semilla cambia según los cuadros por segundo"); distintas.Add(Firma(Jugar(t, 0.7f, sem, 3)));
                }
                Ver.Si(t == "preguntas" || distintas.Count >= 6, t + ": otra semilla es otro juego (" + distintas.Count + ")");
            }
        }
        [Prueba] static void TiemposYPuntajesDeLaTabla()
        {
            foreach (string t in Tipos) for (int i = 0; i < 120; i++)
                {
                    float n = i % 6 * 0.19f; MiniJuego j = Jugar(t, n, i + 900, i + 50); Ver.Si(j.Termino, t + ": termina"); Ver.Si(j.T <= j.R.Maximo + 0.01f, t + ": se pasó del máximo, " + j.T); Ver.Si(j.Puntaje >= 0 && j.Puntaje <= 100, t + ": puntaje " + j.Puntaje); Ver.Si(j.Como != "", t + ": dice cómo terminó"); Ver.Si(j.Resultado < 0.5f || j.T >= j.R.Minimo, t + ": ganó antes del mínimo, " + j.T);
                    if (t != "beerpong") Ver.Si(j.Resultado == (j.Puntaje >= j.R.Gana ? 1f : j.Puntaje >= j.R.Medias ? 0.5f : 0f), t + ": el resultado sale de la tabla"); Ver.Si(j.Marcador >= 0f && j.Marcador <= 100f, t + ": marcador en rango");
                }
        }
        [Prueba] static void EmpujarSeSienteYNoRompe()
        {
            foreach (string t in Tipos) { MiniJuego j = MiniJuego.Leer(Texto(t, 0.35f), 0.35f, 3); Jugador q = Jugador.De(j, new Persona(9)); for (int k = 0; k < 2700 && !j.Termino; k++) { j.Avanzar(q.Cuadro(1f / 60f), 1f / 60f); if (k % 40 == 39 && !j.Termino) j.Empujon(); } Ver.Si(j.Termino, t + ": termina aunque lo empujen"); }
            Scrum s = (Scrum)MiniJuego.Leer(Texto("scrum", 0.3f), 0.3f, 3); for (int k = 0; k < 200; k++) s.Avanzar(new Mando(), 1f / 60f); float p = s.Pos; s.Empujon(); Ver.Cerca(s.Pos, p + 0.05f, 0.001f, "en el scrum empujar ayuda");
        }
        [Prueba] static void ArrancarseSiempreSePuede()
        {
            foreach (string t in Tipos)
            {
                MiniJuego j = MiniJuego.Leer(Texto(t, 0.35f), 0.35f, 3); Obra o = new Obra(j, null, "lillo"); int n = 0, pun = -1; float res = -1f; o.AlTerminar = (a, b) => { n++; pun = a; res = b; }; for (int k = 0; k < 66; k++) o.Cuadro(new Mando(), false, 1f / 60f); Ver.Si(o.Jugando && o.Ocupa && n == 0, t + ": jugando"); for (int k = 0; k < 60; k++) o.Cuadro(new Mando(), true, 1f / 60f); Ver.Si(n == 0, t + ": un segundo de E no basta"); for (int k = 0; k < 15; k++) o.Cuadro(new Mando(), true, 1f / 60f); Ver.Si(n == 1 && pun == 0 && res == -1f, t + ": 1,2 s de E arranca con 0 y le avisa a la sala con -1");
                o.Arrancar(); for (int k = 0; k < 60 * 8 && o.Q != Obra.Acto.Cerrada; k++) o.Cuadro(new Mando(), false, 1f / 60f); Ver.Si(n == 1 && o.Q == Obra.Acto.Cerrada, t + ": se cierra solo si la sala no contesta");
                o = new Obra(MiniJuego.Leer(Texto(t, 0.35f), 0.35f, 3), null, "abdo"); n = 0; o.AlTerminar = (a, b) => n++; for (int k = 0; k < 90; k++) o.Cuadro(new Mando(), false, 1f / 60f); o.Cerrar(-1f, 0); Ver.Si(!o.Ocupa && o.Interrumpido, t + ": MiniFin suelta al tiro"); for (int k = 0; k < 120; k++) o.Cuadro(new Mando(), false, 1f / 60f); Ver.Si(n == 0 && o.Q == Obra.Acto.Cerrada, t + ": interrumpido no manda puntaje");
            }
        }
        /// <summary>Todo lo que se lee en pantalla en este cuadro.</summary>
        static string Leer(Obra o) { Pincel p = new Pincel(); o.Dibujar(p); StringBuilder s = new StringBuilder(); foreach (Capa c in p.Capas) foreach (Letrero l in c.Textos) if (l.Alfa > 0.05f) s.Append(l.S).Append(" / "); return s.ToString(); }
        static void Correr(Obra o, float s, bool retenido) { for (int k = 0; k < (int)(s * 60f); k++) { o.Retenido = retenido; o.Cuadro(new Mando(), false, 1f / 60f); } }
        static Obra HastaElFinal(string txt, int semilla, Action<Obra> antes = null) { MiniJuego j = MiniJuego.Leer(txt, 0.35f, semilla); Obra o = new Obra(j, null, "lillo"); if (antes != null) antes(o); Jugador q = Jugador.De(j, new Persona(semilla)); for (int k = 0; k < 60 * 45 && o.Q < Obra.Acto.Salida; k++) o.Cuadro(o.Jugando ? q.Cuadro(1f / 60f) : new Mando(), false, 1f / 60f); return o; }
        static bool Canta(string s) { return s.Contains("GANASTE") || s.Contains("PERDISTE") || s.Contains("A MEDIAS"); }

        [Prueba] static void MientrasLaSalaTeTieneLaPantallaNoSeCierra()
        {
            // terminó antes que el resto
            Obra o = HastaElFinal(Texto("scrum", 0.35f), 4); int n = 0; o.AlTerminar = (a, b) => n++; Correr(o, 38f, true); Ver.Si(n == 1 && o.Ocupa && o.Esperando, "a los 38 s sigue esperando a los demás"); Ver.Si(Leer(o).Contains("Esperando a los demás"), "lo dice en pantalla"); o.Cerrar(1f, 3); Ver.Si(!o.Ocupa, "MiniFin lo suelta al tiro"); Correr(o, 0.4f, false); string s = Leer(o); Ver.Si(s.Contains("GANASTE") && s.Contains("+3 lucas"), "y se ve el resultado: " + s); Correr(o, 2f, false); Ver.Si(o.Q == Obra.Acto.Cerrada && n == 1, "después se cierra");
            // se arrancó
            o = new Obra(MiniJuego.Leer(Texto("baile", 0.35f), 0.35f, 4), null, "lillo"); Correr(o, 3f, true); o.Arrancar(); Correr(o, 20f, true); Ver.Si(o.Ocupa && Leer(o).Contains("Esperando a los demás"), "el que se arrancó no queda congelado sin pantalla"); o.Cerrar(0f, 0); Correr(o, 1f, false); Ver.Si(o.Q == Obra.Acto.Cerrada, "y sale cuando la sala lo suelta");
            // se perdió MiniFin: la sala ya lo soltó
            o = HastaElFinal(Texto("mano", 0.35f), 4); Correr(o, 8f, false); Ver.Si(o.Q == Obra.Acto.Cerrada, "sin MiniFin y suelto, se cierra a los 5 s");
        }
        [Prueba] static void SoloLaSalaCantaCuandoSeCompara()
        {
            string lista = "preguntas|La lista|x|5;2.5;Lillo 3,-Risv 3/¿Nombre?;1;Lillo 3;Risv 3;Ian 3", duelo = "cornetes|¡CORNETES!|x|prato;6;1", amigo = "beerpong|Beerpong|x|6;4;-1;prato"; Func<string, bool> esAmigo = id => id == "prato";
            string[] entre = { Texto("scrum", 0.3f), Texto("baile", 0.3f), Texto("empanadas", 0.3f), Texto("preguntas", 0.3f), duelo, amigo, "mano|x|x|segurito;3;junto" }, solos = { Texto("cornetes", 0.3f), Texto("beerpong", 0.3f), Texto("mods", 0.3f), Texto("banquita", 0.3f), Texto("fondo_blanco", 0.3f), Texto("mano", 0.3f), Texto("derecho", 0.3f), Texto("timbre", 0.3f), lista, "preguntas|El pedido del grupo|x|6;0;/¿Qué quería Tala?;1;Papas;Agua;Completo/¿Qué quería Pepo?;2;Papas;Agua;Completo" };
            foreach (string t in entre) for (int i = 1; i < 6; i++) foreach (float n in new[] { 1f, 0.5f, 0f })
                    {
                        Obra o = HastaElFinal(t, i, x => x.Junto = x.J.Junto || x.J.Comparado(esAmigo)); Ver.Si(o.Junto, t + ": lo resuelve la sala"); Correr(o, 0.4f, true); Ver.Si(!Canta(Leer(o)) && Leer(o).Contains("LISTO"), t + ": no canta antes de tiempo: " + Leer(o)); Correr(o, 2f, true); Ver.Si(!Canta(Leer(o)), t + ": tampoco mientras espera"); o.Cerrar(n, 0); Correr(o, 0.5f, false); string s = Leer(o); Ver.Si(s.Contains(n == 1f ? "GANASTE" : n == 0.5f ? "A MEDIAS" : "PERDISTE"), t + ": muestra lo que dijo la sala (" + n + "): " + s);
                    }
            foreach (string t in solos) { Obra o = HastaElFinal(t, 3, x => x.Junto = x.J.Junto || x.J.Comparado(esAmigo)); Ver.Si(!o.Junto, t + ": es de uno solo"); Correr(o, 0.4f, true); Ver.Si(Canta(Leer(o)), t + ": canta al tiro"); float r = o.J.Resultado; Correr(o, 1f, true); o.Cerrar(r == 0f ? 1f : 0f, 0); Correr(o, 0.5f, false); Ver.Si(Leer(o).Contains(r == 0f ? "GANASTE" : "PERDISTE"), t + ": si la sala opina otra cosa, se corrige"); }
        }
        [Prueba] static void EnLaPracticaValeLoQueSeVio()
        {
            // la sala mide el beerpong con la tabla (2 de 4 = 50 = gana); en pantalla se ve el marcador contra el rival
            for (int i = 1; i < 60; i++) { Obra o = HastaElFinal(Texto("beerpong", 0.35f), i, x => x.Practica = true); Beerpong b = (Beerpong)o.J; if (b.Metidos != b.MetioRival) continue; Correr(o, 1f, false); o.Cerrar(1f, 0); Ver.Si(o.ResultadoSala == 0.5f && !o.Cantar, "empate es a medias aunque la sala diga 1"); return; } Ver.Si(false, "no salió ningún empate");
        }
        [Prueba] static void ElJuntoDelFinalNoMolesta()
        {
            Preguntas p = (Preguntas)MiniJuego.Leer(Texto("preguntas", 0.3f) + ";junto", 0.3f, 1); Ver.Si(p.Junto && p.Lista.Count == 4 && p.Lista[3].R[2] == "Ninguno que llame", "la última respuesta queda entera"); Empanadas e = (Empanadas)MiniJuego.Leer("empanadas|x|x|10;22;beals;junto", 0.3f, 1); Ver.Si(e.Junto && e.Estrella == "beals", "el ladrón también"); Ver.Si(!MiniJuego.Leer("mods|x|x|pata;3;3", 0.3f, 1).Junto, "sin la marca, solo");
        }
        [Prueba] static void TextosRaros()
        {
            Ver.Si(MiniJuego.Leer("reja|x|y|z", 0.3f, 1) == null && MiniJuego.Leer(null, 0.3f, 1) == null && MiniJuego.Leer("", 0f, 0) == null, "lo que no es de aquí da null");
            foreach (string t in Tipos) foreach (string d in new[] { "", ";;;", "x;y;z;w", "-5;-5;-5;-5", "999;999;999;999", "1.5;0;/;;;/¿A?;9;b;c;d/¿B?;=7;b;c;d/¿C?;=x;b;c;d" }) { MiniJuego j = MiniJuego.Leer(t + "|Título|Instrucción|" + d, 1.7f, -3); Obra o = new Obra(j, null, null); Pincel p = new Pincel(); Jugador q = Jugador.De(j, new Persona(2)); for (int k = 0; k < 60 * 45 && !j.Termino; k++) { o.Cuadro(o.Jugando ? q.Cuadro(1f / 60f) : new Mando(), false, 1f / 60f); if (k % 40 == 0) o.Dibujar(p); } Ver.Si(j.Termino && j.T <= j.R.Maximo + 0.05f, t + " con \"" + d + "\" termina a tiempo: " + j.T); }
        }
        [Prueba] static void LasPreguntasDeMemoriaSeAcuerdan()
        {
            Preguntas p = (Preguntas)MiniJuego.Leer(Texto("preguntas", 0.3f), 0.3f, 1); Ver.Si(p.Lista.Count == 4 && p.PorPregunta > 3f && p.PorPregunta < 4.01f, "lee cuatro"); Action<char> dec = c => { Mando m = new Mando { A = c == 'A', S = c == 'S', D = c == 'D', ABaja = c == 'A', SBaja = c == 'S', DBaja = c == 'D' }; p.Avanzar(m, 1f / 60f); for (int k = 0; k < 40; k++) p.Avanzar(new Mando(), 1f / 60f); };
            dec('S'); dec('S'); dec('A'); Ver.Si(p.Aciertos == 3, "tres bien: " + p.Aciertos); Ver.Si(p.EsCorrecta(3, 2) && !p.EsCorrecta(3, 0), "dijo 'Ninguno que llame': tiene que repetirlo"); dec('A'); Ver.Si(p.Termino && p.Puntaje == 75 && p.Resultado == 1f, "se contradijo una vez: " + p.Puntaje);
        }
    }
}
