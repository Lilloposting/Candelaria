using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>La gente que camina por las veredas (ModuloPeatones): tope propio, fuera de vista, lejos de la disco, se borran lejos, el robo de los 100 pesos y los pacos.</summary>
    static class PruebaPeatones
    {
        static IMundo pueblo;
        static IMundo Pueblo() { return pueblo ?? (pueblo = Simulador.Mundo()); }
        static Sala Nueva(IMundo mundo, int jugadores, int semilla, params Modulo[] mods)
        {
            Sala s = new Sala(mundo, Simulador.Fichas(), semilla); foreach (Modulo m in mods) s.Con(m); for (int i = 0; i < jugadores; i++) s.Entrar("J" + i);
            s.DuracionIntro = 0f; s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); return s;
        }
        /// <summary>Que no se acabe la noche: ni sueño, ni curadera, ni golpes.</summary>
        static void Cuidar(Sala s) { foreach (Monito m in s.Monitos) { m.Sueno = 0f; m.Quieto = 0f; m.Curadera = Math.Min(m.Curadera, 20f); m.Waja = 0f; if (m.Vida < 50f) m.Vida = 100f; } }
        static V2 Disco(Sala s) { return s.Mundo.BuscarLugar("candelaria").Entrada; }
        /// <summary>Un lugar del pueblo entre 250 y 450 m de la disco, para pasear lejos de la salida.</summary>
        static V2 Lejos(Sala s) { V2 d = Disco(s); foreach (Lugar l in s.Mundo.Lugares) { float x = V2.Dist(l.Acceso, d); if (x > 250f && x < 450f) return l.Acceso; } throw new Exception("no hay lugar lejos"); }
        /// <summary>Camina por la ruta de a hacia b y vuelve; mira hacia donde va.</summary>
        sealed class Paseo
        {
            readonly Sala s; readonly List<V2> r = new List<V2>(); int i; V2 a, b; bool vuelta;
            public Paseo(Sala s, V2 a, V2 b) { this.s = s; this.a = a; this.b = b; s.Mundo.Ruta(a, b, r, ModoRuta.Calle); }
            public Entrada Paso(Monito m)
            {
                while (i < r.Count && V2.Dist(m.Pos.XZ, r[i]) < 1.5f) i++;
                if (i >= r.Count) { vuelta = !vuelta; s.Mundo.Ruta(m.Pos.XZ, vuelta ? a : b, r, ModoRuta.Calle); i = 0; if (r.Count == 0) return new Entrada { Rumbo = m.Mov.Rumbo }; }
                return Armar.Ent((r[i] - m.Pos.XZ).Normal);
            }
        }

        // ---------- aparecer, tope y borrarse ----------
        [Prueba] static void NiEnLaSalidaNiElPrimerMinuto()
        {
            for (int sem = 1; sem <= 3; sem++)
            {
                ModuloPeatones p = new ModuloPeatones(); Sala s = Nueva(Pueblo(), 2, sem, p); int max = 0;
                Armar.Correr(s, 58f, () => { Cuidar(s); max = Math.Max(max, p.Gente.Count); }); Ver.Si(max == 0, "nadie el primer minuto: " + max);
                V2 d = Disco(s); float cerca = 1e9f; Armar.Correr(s, 60f, () => { Cuidar(s); foreach (ModuloPeatones.Peaton q in p.Gente) cerca = Math.Min(cerca, V2.Dist(q.N.Pos.XZ, d)); });
                Ver.Si(cerca > ModuloPeatones.LejosDisco - 6f, "quedándose en la puerta de la disco no aparece nadie cerca: " + cerca);
            }
        }
        [Prueba] static void AparecenFueraDeVistaConTopeYSeVan()
        {
            int nuevos = 0, peor = 0; float cercaDisco = 1e9f;
            for (int sem = 1; sem <= 3; sem++)
            {
                ModuloPeatones p = new ModuloPeatones(); Sala s = Nueva(Pueblo(), 1, sem, p); Monito m = s.MonitoDe(0); V2 a = Lejos(s); s.Mandar(m, a);
                Paseo paseo = new Paseo(s, m.Pos.XZ, s.Mundo.PuntoCalle(new Azar(sem), a, 120f, 200f)); HashSet<int> ya = new HashSet<int>(); V2 d = Disco(s); HashSet<string> haciendo = new HashSet<string>();
                Armar.Correr(s, 200f, () =>
                {
                    Cuidar(s); s.Entrada(0, paseo.Paso(m)); peor = Math.Max(peor, p.Gente.Count); Ver.Si(p.Gente.Count <= p.Tope(), "tope " + p.Tope() + ": " + p.Gente.Count);
                    foreach (ModuloPeatones.Peaton q in p.Gente)
                    {
                        cercaDisco = Math.Min(cercaDisco, V2.Dist(q.N.Pos.XZ, d)); haciendo.Add(q.Hace); if (!ya.Add(q.N.Id)) continue; nuevos++;
                        Ver.Si(s.TFase >= ModuloPeatones.Desde, "no antes del minuto"); float l = V2.Dist(q.N.Pos.XZ, m.Pos.XZ); Ver.Si(l >= ModuloPeatones.MinAparece - 1f, "aparece lejos: " + l);
                        V2 v = q.N.Pos.XZ - m.Pos.XZ; bool enLaMira = l < ModuloPeatones.Mira && Math.Abs(Mate.DifAngulo(m.Ent.Rumbo, Mate.Rumbo(v))) < 0.9f && s.Mundo.Ve(m.Pos + new V3(0, 1.5f, 0), q.N.Pos + new V3(0, 1.2f, 0)); Ver.Si(!enLaMira, "aparece fuera de vista a " + l + " m, " + Mate.DifAngulo(m.Ent.Rumbo, Mate.Rumbo(v)) + " rad del centro de la mirada");
                    }
                });
                Ver.Si(haciendo.Count >= 3, "hacen distintas cosas: " + string.Join(",", haciendo));
                int antes = p.Gente.Count; Ver.Si(antes > 0, "hay gente caminando"); s.Mandar(m, s.Mundo.PuntoCalle(new Azar(9), a, 400f, 600f)); Armar.Correr(s, 3f, () => Cuidar(s));
                foreach (ModuloPeatones.Peaton q in p.Gente) Ver.Si(V2.Dist(q.N.Pos.XZ, m.Pos.XZ) < ModuloPeatones.SeBorra, "los de lejos se borran");
            }
            Console.WriteLine("       " + nuevos + " aparecieron en 3 paseos de 200 s, hasta " + peor + " a la vez; el más cerca de la disco a " + cercaDisco.ToString("0") + " m");
            Ver.Si(nuevos >= 12 && peor >= 4, "aparece gente: " + nuevos + ", a la vez " + peor); Ver.Si(cercaDisco > ModuloPeatones.LejosDisco - 6f, "nunca en la salida de la disco: " + cercaDisco);
        }
        [Prueba] static void NoCuentanParaElDirector()
        {
            ModuloDirector d = new ModuloDirector { Fijos = Modificador.Nada }; d.Mios.Clear(); ModuloPeatones p = new ModuloPeatones(); Sala s = Nueva(new MundoPlano(), 1, 3, d, new ModuloGente(), p);
            Monito m = s.MonitoDe(0); s.Mandar(m, new V2(120, 120)); foreach (Npc n in s.Npcs) n.Borrar = true; Armar.Correr(s, 61f, () => Cuidar(s));
            for (int i = 0; i < ModuloDirector.MaxNpcs; i++) s.CrearNpc("heladero", new V2(100 + i * 2f, 100));
            Armar.Correr(s, 40f, () => Cuidar(s)); int relleno = 0, otros = 0; foreach (Npc n in s.Npcs) if (n.Ficha.Relleno) relleno++; else otros++;
            Ver.Si(otros == ModuloDirector.MaxNpcs && relleno >= 4, "con el director lleno igual camina gente: " + otros + " + " + relleno);
            Npc lejano = s.CrearNpc("peaton_pan", new V2(-190, -190)); s.CrearNpc("heladero", new V2(130, 100)); Armar.Correr(s, 1f, () => Cuidar(s)); otros = 0; foreach (Npc n in s.Npcs) if (!n.Ficha.Relleno) otros++;
            Ver.Si(otros == ModuloDirector.MaxNpcs && s.Buscar(lejano.Id) == lejano, "si sobra gente, el director saca a uno de los suyos y no al que camina: " + otros);
        }

        // ---------- el robo ----------
        static Sala Calle(out ModuloPeatones p, out Monito m, params Modulo[] mas)
        {
            p = new ModuloPeatones(); List<Modulo> l = new List<Modulo>(mas) { p }; Sala s = Nueva(new MundoPlano(), 1, 5, l.ToArray()); m = s.MonitoDe(0);
            foreach (Monito o in s.Monitos) if (o != m) s.Mandar(o, new V2(-150, -150)); s.Mandar(m, new V2(100, 100)); m.Mov.Rumbo = 0f; Cuidar(s); return s;
        }
        /// <summary>Uno parado justo adelante, de espaldas: E y devuelve el evento que abre la barra.</summary>
        static Evento Abrir(Sala s, ModuloPeatones p, Monito m, out ModuloPeatones.Peaton q, string ficha = "peaton_micro")
        {
            q = p.Poner(ficha, m.Pos.XZ + new V2(0, 1.2f), 0f, ModuloPeatones.Espera); s.Avanzar(); s.Entrada(0, new Entrada { Rumbo = 0f }); s.Avanzar();
            Ver.Si(m.Aviso.StartsWith("Robarle"), "aviso de la E: " + m.Aviso); Evento ev = new Evento(); bool hay = false; s.Entrada(0, new Entrada { Rumbo = 0f, Botones = Boton.Usar }); s.Avanzar();
            foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Mini && e.Txt.StartsWith(MiniRobo.Tipo + "|")) { ev = e; hay = true; }
            Ver.Si(hay && ev.Para == 0 && ev.A == q.N.Id && m.Mini == MiniRobo.Tipo, "se abre la barra"); Ver.Si(ev.Txt.EndsWith("|0"), "de espaldas no te ve: " + ev.Txt); return ev;
        }
        static void Contestar(Sala s, float t, float n) { s.Mensaje(0, new MensajeCliente { Tipo = "mini", Txt = MiniRobo.Tipo, A = (int)Math.Round(t * 1000f), N = n }); }
        [Prueba] static void RobarBienSon100PesosYDiezSonUnaLuca()
        {
            ModuloPeatones p; Monito m; Sala s = Calle(out p, out m); int plata = m.Plata; Ver.Si(plata == 0, "sale sin plata");
            for (int k = 1; k <= 10; k++)
            {
                ModuloPeatones.Peaton q; Evento ev = Abrir(s, p, m, out q); float t = MiniRobo.PrimerAcierto(ev.B, ev.N); Ver.Si(t >= 0f, "hay verde");
                Armar.Correr(s, MiniRobo.Previa + t + 0.1f, () => { s.Entrada(0, new Entrada { Rumbo = 0f }); Cuidar(s); }); Contestar(s, t, 1f); bool fin = false, pesos = false;
                foreach (Evento e in s.Eventos) { fin |= e.Tipo == TipoEvento.MiniFin && e.Txt == MiniRobo.Tipo && e.N == 1f && e.Para == 0; pesos |= e.Tipo == TipoEvento.Efecto && e.Txt == "pesos" && e.A == m.Id && e.B == 100 && e.Para == 0; }
                Ver.Si(fin && pesos && m.Mini == "", "ganó y lo ve en el HUD (" + k + ")"); Ver.Si(q.Hace != ModuloPeatones.Persigue && !m.Tiene("fichado"), "ni se entera");
                if (k < 10) Ver.Si(m.Pesos == 100 * k && m.Plata == plata, "van " + m.Pesos + " pesos y ninguna luca todavía"); s.Avanzar(); s.Avanzar();
                Ver.Si(m.Aviso == "", "al mismo no se le roba dos veces: " + m.Aviso); q.N.Borrar = true; s.Avanzar();
            }
            Ver.Si(m.Pesos == 0 && m.Plata == plata + 1, "diez robos, una luca: " + m.Pesos + " pesos, " + m.Plata + " lucas");
        }
        [Prueba] static void RobarMalGritaCorreteaYTeFichan()
        {
            ModuloPeatones p; Monito m; Sala s = Calle(out p, out m); ModuloPeatones.Peaton q; Evento ev = Abrir(s, p, m, out q); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada { Rumbo = 0f }));
            Contestar(s, 0.3f, 0f); bool grito = false, fin = false; foreach (Evento e in s.Eventos) { grito |= e.Tipo == TipoEvento.Sonido && e.Txt == "grito"; fin |= e.Tipo == TipoEvento.MiniFin && e.N == 0f; }
            Ver.Si(grito && fin && m.Mini == "", "grita y se cierra la barra"); Ver.Si(m.Tiene("fichado") && m.Pesos == 0, "quedó fichado y sin nada");
            Ver.Si(q.Hace == ModuloPeatones.Persigue && q.N.Objetivo == m.Id && q.N.Hostil && q.N.Es(Marca.Persiguiendo), "te corretea: " + q.Hace);
            float vida = m.Vida; bool boto = false; Armar.Correr(s, 3f, () => { s.Entrada(0, new Entrada { Rumbo = 0f }); boto |= m.Mov.Estado == Estado.Flop; }); Ver.Si(boto && m.Vida < vida, "quieto, te alcanza y te bota");
            Ver.Si(q.Hace == ModuloPeatones.Ofendido && !q.N.Hostil, "y se va ofendido: " + q.Hace);

            // corriendo apenas se zafa
            s = Calle(out p, out m); ev = Abrir(s, p, m, out q); Contestar(s, 0.3f, 0f); Armar.Correr(s, 0.2f, () => s.Entrada(0, new Entrada { Rumbo = Mate.PI }));
            vida = m.Vida; m.Mov.Pila = Reglas.PilaMax; float peor = 1e9f; Armar.Correr(s, ModuloPeatones.Corretea + 1f, () => { s.Entrada(0, Armar.Ent(new V2(0, -1), Boton.Correr)); m.Sueno = 0f; m.Curadera = 20f; if (q.Hace == ModuloPeatones.Persigue) peor = Math.Min(peor, V2.Dist(m.Pos.XZ, q.N.Pos.XZ)); });
            Ver.Si(m.Vida == vida && q.Hace != ModuloPeatones.Persigue, "corriendo derecho te zafas: vida " + m.Vida + " de " + vida + ", " + q.Hace + ", lo más cerca que llegó " + peor + " m");
        }
        [Prueba] static void ElQueHaceTrampaNoCobra()
        {
            ModuloPeatones p; Monito m; Sala s = Calle(out p, out m); ModuloPeatones.Peaton q; Evento ev = Abrir(s, p, m, out q);
            float t = 0f; while (t < MiniRobo.Largo && MiniRobo.Acierta(ev.B, ev.N, t)) t += 0.01f; while (t < MiniRobo.Largo && !(!MiniRobo.Acierta(ev.B, ev.N, t) && !MiniRobo.Acierta(ev.B, ev.N, t + 0.05f))) t += 0.01f;
            Armar.Correr(s, MiniRobo.Previa + t + 0.1f, () => s.Entrada(0, new Entrada { Rumbo = 0f })); Contestar(s, t, 1f); Ver.Si(m.Pesos == 0 && q.Hace == ModuloPeatones.Persigue, "dice que ganó fuera de lo verde: no cobra");
            s = Calle(out p, out m); ev = Abrir(s, p, m, out q); t = MiniRobo.PrimerAcierto(ev.B, ev.N); Contestar(s, t, 1f); Ver.Si(m.Pesos == 0 && q.Hace == ModuloPeatones.Persigue, "contesta antes de que alcance a pasar la aguja: no cobra");
            s = Calle(out p, out m); ev = Abrir(s, p, m, out q); Armar.Correr(s, 0.5f, () => s.Entrada(0, new Entrada { Rumbo = 0f })); Contestar(s, 0f, -1f); Ver.Si(m.Mini == "" && !m.Tiene("fichado") && q.Hace != ModuloPeatones.Persigue, "si la suelta, no pasa nada");
            s = Calle(out p, out m); ev = Abrir(s, p, m, out q); Armar.Correr(s, MiniRobo.Previa + MiniRobo.Largo + 2f, () => s.Entrada(0, new Entrada { Rumbo = 0f })); Ver.Si(m.Mini == "" && m.Tiene("fichado"), "si se demora, se da cuenta solo");
        }
        [Prueba] static void DeFrenteCuestaMasYLosAmigosNoRoban()
        {
            ModuloPeatones p; Monito m; Sala s = Calle(out p, out m); ModuloPeatones.Peaton q = p.Poner("peaton_pucho", m.Pos.XZ + new V2(0, 1.2f), Mate.PI, ModuloPeatones.Fuma); s.Avanzar();
            Evento ev = new Evento(); s.Entrada(0, new Entrada { Rumbo = 0f, Botones = Boton.Usar }); s.Avanzar(); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Mini) ev = e;
            Ver.Si(ev.Txt != null && ev.Txt.EndsWith("|1") && ev.N > MiniRobo.Dificultad(m.Curadera, m.Ficha.Suerte, false) + 0.05f, "de frente te ve venir: " + ev.Txt + " " + ev.N);
            Ver.Si(MiniRobo.Zona(0.9f) < MiniRobo.Zona(0.2f) && MiniRobo.Vel(0.9f) > MiniRobo.Vel(0.2f), "más difícil = verde más chico y aguja más rápida");
            Monito ia = null; foreach (Monito o in s.Monitos) if (o.Jugador < 0) ia = o; if (ia != null) { s.Mandar(ia, m.Pos.XZ + new V2(30, 0)); ModuloPeatones.Peaton r = p.Poner("peaton_pan", ia.Pos.XZ + new V2(0, 1f), 0f, ModuloPeatones.Espera); bool texto = false; foreach (Interactuable i in s.Interactuables) if (i.Sigue == r.N.Id && i.Texto(ia) != null) texto = true; Ver.Si(!texto, "a los amigos de la máquina no se les ofrece robar"); }
        }
        [Prueba] static void LosPacosTeTienenFichado()
        {
            for (int f = 0; f < 2; f++)
            {
                Sala s = Nueva(new MundoPlano(), 1, 6, new ModuloGente()); Monito m = s.MonitoDe(0); foreach (Monito o in s.Monitos) if (o != m) s.Mandar(o, new V2(150, 150)); foreach (Npc n in s.Npcs) n.Borrar = true;
                s.Mandar(m, new V2(0, -100)); s.DarPlata(m, 3); s.CrearNpc("pacos", new V2(0, -94)); s.CrearNpc("pacos", new V2(3, -94)); if (f == 1) m.Poner("fichado", ModuloPeatones.Fichado);
                Armar.Correr(s, 16f, () => { s.Entrada(0, new Entrada { Rumbo = 0f }); m.Sueno = 0f; m.Curadera = 20f; });
                if (f == 0) Ver.Si(m.Plata == 3, "sobrio y sin ficha, los pacos ni lo miran: " + m.Plata); else Ver.Si(m.Plata == 0 && !m.Tiene("fichado"), "fichado: lo paran y le pasan un parte aunque esté sobrio: " + m.Plata);
            }
        }
        [Prueba] static void PesosSueltosSeVuelvenLuca()
        {
            Sala s = Nueva(new MundoPlano(), 1, 2); Monito m = s.MonitoDe(0); s.Avanzar(); s.Eventos.Clear();
            for (int i = 0; i < 9; i++) Pesos.Dar(s, m, 100); Ver.Si(m.Pesos == 900 && m.Plata == 0, "900 pesos no alcanzan: " + m.Pesos);
            Pesos.Dar(s, m, 250); Ver.Si(m.Pesos == 150 && m.Plata == 1, "con mil, una luca y sobra el vuelto: " + m.Pesos + " / " + m.Plata);
            Pesos.Dar(s, m, 2000); Ver.Si(m.Pesos == 150 && m.Plata == 3, "dos mil, dos lucas: " + m.Plata);
            bool ve = false; foreach (Evento e in s.Eventos) ve |= e.Tipo == TipoEvento.Efecto && e.Txt == "pesos" && e.Para == 0 && e.N == 150f; Ver.Si(ve, "el HUD sabe cuánto lleva");
        }

        // ---------- lo que cuesta ----------
        [Prueba] static void CuestaPocoEnLaRedYEnLaSala()
        {
            float[] kb = new float[2]; int[] vistos = new int[2]; double[] ms = new double[2];
            for (int con = 0; con < 2; con++)
            {
                TransporteMemoria red = new TransporteMemoria(5); Sala s = new Sala(new MundoPlano(), Simulador.Fichas(), 7); if (con == 1) s.Con(new ModuloPeatones()); ServidorPartida srv = new ServidorPartida(s, red);
                int c; ClientePartida cli = new ClientePartida(red.NuevoCliente(out c), new MundoPlano(), Simulador.Fichas(), "J", "abdo", 1); Entrada e = new Entrada();
                for (int i = 0; i < 90; i++) { red.Avanzar(1f / 60f); srv.Actualizar(1f / 60f); cli.Actualizar(1f / 60f, e); Evento ev; while (cli.SacarEvento(out ev)) { } }
                cli.Mensaje("empezar", 11); s.DuracionIntro = 0f; Monito m = null; float t = 0f; long b0 = 0, x, y, z, w; int muestras = 0; System.Diagnostics.Stopwatch reloj = new System.Diagnostics.Stopwatch();
                for (int i = 0; i < 60 * 130; i++)
                {
                    red.Avanzar(1f / 60f); if (m == null && s.Fase == Fase.Run) { m = s.MonitoDe(0); foreach (Monito o in s.Monitos) if (o != m) s.Mandar(o, new V2(-190, -190)); s.Mandar(m, new V2(120, 120)); }
                    if (m != null) { m.Sueno = 0f; m.Quieto = 0f; m.Curadera = 20f; t += 1f / 60f; e = Armar.Ent(Mate.Dir(t * 0.15f) * 0.6f); }
                    reloj.Start(); srv.Actualizar(1f / 60f); reloj.Stop(); cli.Actualizar(1f / 60f, e); Evento ev; while (cli.SacarEvento(out ev)) { }
                    if (s.Fase == Fase.Run && s.TFase > 70f) { if (b0 == 0) { red.Medir(c, out x, out y, out z, out w); b0 = x + y * 40; reloj.Reset(); } if (i % 60 == 0) { int n = 0; foreach (Npc q in s.Npcs) if (q.Ficha.Relleno && V3.Dist(q.Pos, m.Pos) < Reglas.RangoRelevante) n++; vistos[con] += n; muestras++; } }
                }
                red.Medir(c, out x, out y, out z, out w); float seg = muestras; kb[con] = (x + y * 40 - b0) / Math.Max(1f, seg) / 1024f; vistos[con] /= Math.Max(1, muestras); ms[con] = reloj.Elapsed.TotalMilliseconds / Math.Max(1f, seg * Reglas.Hz);
            }
            float porFoto = (kb[1] - kb[0]) * 1024f / (Reglas.Hz / (float)Reglas.TicksPorFoto);
            Console.WriteLine("       sin gente " + kb[0].ToString("0.00") + " KB/s, con " + vistos[1] + " caminando a la vista " + kb[1].ToString("0.00") + " KB/s: " + porFoto.ToString("0") + " bytes más por foto; tick " + ms[0].ToString("0.000") + " → " + ms[1].ToString("0.000") + " ms");
            Ver.Si(vistos[1] >= 3, "se ve gente: " + vistos[1]); Ver.Si(porFoto < 90f, "liviano: " + porFoto + " bytes por foto");
        }
    }
}
