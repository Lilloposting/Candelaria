using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Lo que encontró la revisión de la red: fallas de un módulo, clics perdidos, entradas tarde, reconexiones y tirones.</summary>
    static class PruebaRedCierre
    {
        /// <summary>Cuenta lo que manda la sala por tipo de mensaje, y puede decir que se cortó.</summary>
        sealed class Contador : ITransporteServidor
        {
            readonly ITransporteServidor t; public readonly long[] N = new long[64]; public string Corte = ""; public Contador(ITransporteServidor t) { this.t = t; } public string Error { get { return Corte; } }
            public void Actualizar() { t.Actualizar(); } public bool Recibir(out int c, out AvisoRed a, out byte[] d, out int n) { return t.Recibir(out c, out a, out d, out n); } public void Echar(int c) { t.Echar(c); } public void Cerrar() { t.Cerrar(); }
            public void Enviar(int c, byte[] d, int n, bool f) { N[d[0]]++; t.Enviar(c, d, n, f); }
        }
        sealed class Rompe : Modulo { public bool EnTick, EnMensaje, AlPartir; protected override void AlConectar() { S.AlMensaje += (s, m) => { if (EnMensaje && m.Tipo == "frase") throw new InvalidOperationException("falla de mentira"); }; } public override void IniciarRun() { if (AlPartir) throw new InvalidOperationException("falla de mentira"); } public override void Tick(float dt) { if (EnTick) throw new InvalidOperationException("falla de mentira"); } }

        [Prueba] static void UnModuloQueFallaNoCongelaLaNoche()
        {
            Rompe r = new Rompe { AlPartir = true }; Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3).Con(r); PartidaLocal p = new PartidaLocal(s, "Yo", "abdo"); int fallas = 0; p.Servidor.AlFallar = e => fallas++; s.DuracionIntro = 0.5f; p.Mensaje("empezar", 5); Entrada anda = new Entrada { Mover = new V2(1, 0) }; for (int i = 0; i < 60; i++) p.Actualizar(1f / 60f, new Entrada()); Ver.Si(s.Fase == Fase.Run && fallas == 1, "parte igual, y avisa: " + s.Fase + " " + fallas);
            r.EnTick = true; float x = s.MonitoDe(0).Pos.X; for (int i = 0; i < 600; i++) p.Actualizar(1f / 60f, anda); Ver.Si(s.MonitoDe(0).Pos.X - x > 20f, "con un módulo roto el jugador igual camina: " + (s.MonitoDe(0).Pos.X - x) + " m"); Ver.Si(fallas == 3, "avisa pocas veces, no 30 por segundo: " + fallas);
            s = new Sala(new MundoPlano(), Armar.Fichas(), 3).Con(new Rompe { EnTick = true }); s.Entrar("A"); s.DuracionIntro = 0f; bool salto = false; s.Empezar(1); try { for (int i = 0; i < 5; i++) s.Avanzar(); } catch (InvalidOperationException) { salto = true; } Ver.Si(salto, "sin AlFallar la falla se ve en las pruebas");
        }
        [Prueba] static void ElAnfitrionNoSeEchaSolo()
        {
            Rompe r = new Rompe { EnMensaje = true }; Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3).Con(r); PartidaLocal p = new PartidaLocal(s, "Yo", "abdo"); p.Servidor.AlFallar = e => { };
            for (int i = 0; i < 60 * 15 && p.Error == ""; i++) { if (i % 12 == 0) p.Mensaje("frase", 1); p.Mensaje("opcion", 0, i, "volumen"); p.Actualizar(1f / 60f, new Entrada()); } Ver.Si(p.Error == "", "ni por una falla de la sala ni por mandar 60 órdenes por segundo: " + p.Error);
        }
        [Prueba] static void ElPingNoReenviaElEstado()
        {
            TransporteMemoria red = new TransporteMemoria(4) { Latencia = 0.05f, Variacion = 0.03f, Perdida = 0.01f }; Contador c = new Contador(red); Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 5); ServidorPartida sv = new ServidorPartida(s, c); List<ClientePartida> p = new List<ClientePartida>(); for (int i = 0; i < 8; i++) p.Add(new ClientePartida(red.NuevoCliente(), new MundoPlano(), s.Fichas, "Jugador " + i, "", i + 1));
            Action<float> correr = seg => { for (int i = 0; i < seg * 60; i++) { red.Avanzar(1f / 60f); sv.Actualizar(1f / 60f); foreach (ClientePartida x in p) { x.Actualizar(1f / 60f, new Entrada()); Evento e; while (x.SacarEvento(out e)) { } } } }; correr(1f); s.DuracionIntro = 1f; p[0].Mensaje("empezar", 5); correr(4f);
            Array.Clear(c.N, 0, 64); correr(8f); float porSeg = c.N[(int)Msj.Run] / 8f / 8f; Ver.Si(porSeg < 1f, "todos quietos, el estado se manda " + porSeg + " veces por segundo a cada uno"); foreach (JugadorRun j in p[0].Run.Jugadores) Ver.Si(j.Ping > 60 && j.Ping < 220, "igual se sabe el ping: " + j.Ping);
        }
        [Prueba] static void ElQueCargaLentoIgualEntra()
        {
            Banco b = new Banco(0.05f); b.Entra("A"); b.Correr(0.5f); int con; ITransporteCliente t = b.Red.NuevoCliente(out con); b.Correr(15f); ClientePartida p = new ClientePartida(t, new MundoPlano(), b.Fichas, "Lento"); b.Js.Add(new Banco.Jugador { Con = con, P = p, Cuadro = 1f / 60f, Az = new Azar(1) }); b.Correr(2f); Ver.Si(p.Conectada, "se demoró 15 s en cargar el pueblo: " + p.Error);
        }

        // ---------- clics ----------
        /// <summary>Empujones de un solo cuadro que llegan, de 20, cuando el anfitrión se pega ese rato o cuando la red del invitado suelta todo junto.</summary>
        static int Clics(float rato, bool anfitrion)
        {
            int llegaron = 0; for (int v = 0; v < 20; v++)
            {
                TransporteMemoria red = new TransporteMemoria(4 + v) { Latencia = 0.03f }; Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3); ServidorPartida sv = new ServidorPartida(s, red); Pegada g = new Pegada(red.NuevoCliente()); ClientePartida p = new ClientePartida(g, new MundoPlano(), s.Fichas, "A"); int cuadro = 0, clic = -1; bool parado = false; float junta = 0f;
                Action<float> correr = seg => { for (int i = 0; i < seg * 60; i++, cuadro++) { red.Avanzar(1f / 60f); if (!parado) { sv.Actualizar(1f / 60f + Math.Min(junta, 0.1f)); junta = 0f; } else junta += 1f / 60f; p.Actualizar(1f / 60f, new Entrada { Botones = cuadro == clic ? Boton.Golpe : Boton.Nada }); Evento e; while (p.SacarEvento(out e)) { } } };
                correr(0.5f); s.DuracionIntro = 0.3f; p.Mensaje("empezar", 5); correr(1.5f); Monito m = s.MonitoDe(0); m.Curadera = 0f; clic = cuadro + 1 + (int)(v / 20f * rato * 60f); if (anfitrion) parado = true; else g.Tapada = true; correr(rato); parado = g.Tapada = false; bool pego = false; for (int i = 0; i < 40; i++) { correr(1f / 60f + 0.0001f); pego |= m.EsperaGolpe > 0f; } if (pego) llegaron++;
            }
            return llegaron;
        }
        sealed class Pegada : ITransporteCliente
        {
            readonly ITransporteCliente t; public bool Tapada; readonly List<KeyValuePair<byte[], bool>> cola = new List<KeyValuePair<byte[], bool>>(); public Pegada(ITransporteCliente t) { this.t = t; }
            public bool Conectado { get { return t.Conectado; } } public string Error { get { return t.Error; } } public bool Recibir(out byte[] d, out int n) { return t.Recibir(out d, out n); } public void Cerrar() { t.Cerrar(); }
            public void Actualizar() { if (!Tapada) { foreach (KeyValuePair<byte[], bool> k in cola) t.Enviar(k.Key, k.Key.Length, k.Value); cola.Clear(); } t.Actualizar(); }
            public void Enviar(byte[] d, int n, bool f) { if (!Tapada) { t.Enviar(d, n, f); return; } byte[] x = new byte[n]; Array.Copy(d, x, n); cola.Add(new KeyValuePair<byte[], bool>(x, f)); }
        }
        [Prueba] static void NingunClicSePierde() { foreach (float t in new[] { 0.2f, 0.3f, 0.5f }) Ver.Si(Clics(t, true) == 20, "con el anfitrión pegado " + t + " s llegan " + Clics(t, true) + " de 20"); foreach (float t in new[] { 0.2f, 0.4f }) Ver.Si(Clics(t, false) == 20, "con la red pegada " + t + " s llegan " + Clics(t, false) + " de 20"); }

        // ---------- entrar tarde y volver ----------
        [Prueba] static void ReconectarseNoRevive()
        {
            Banco b = new Banco(0.02f, 0f, 0f, 0f, 0f, new ModuloReja()); b.Partir(3); b.Correr(0.5f, b.Inmortales); Banco.Jugador j = b.Js[2]; Monito m = b.Sala.MonitoDe(j.P.MiSlot); b.Sala.Matar(m, null, "x"); b.Correr(0.5f, b.Inmortales); Ver.Si(j.P.Mia.Es(Marca.Fantasma), "anda de fantasma"); j.P.Cerrar(); b.Js.Remove(j); b.Correr(0.3f, b.Inmortales);
            j = b.Entra("J2", 1002); b.Correr(1f, b.Inmortales); Monito n = b.Sala.MonitoDe(j.P.MiSlot); Ver.Si(n != null && n.Fantasma && b.Sala.CuerpoDe(j.P.MiSlot) == m, "vuelve de fantasma y con su cuerpo, no con otro amigo"); int fantasmas = 0; foreach (Monito x in b.Sala.Monitos) if (x.Fantasma) fantasmas++; Ver.Si(fantasmas == 1, "un solo fantasma: " + fantasmas);
            JugadorRun r = b.Js[0].P.Run.Jugadores.Find(x => x.Slot == j.P.MiSlot); Ver.Si(r.Ficha == m.Ficha.Id && r.Donde == "noqueado", "la lista lo sabe: " + r.Ficha + " " + r.Donde); Ver.Si(b.Sala.Espabilar(m, null, "chela", 40f), "todavía lo pueden despertar"); b.Correr(0.3f, b.Inmortales); Ver.Si(b.Sala.MonitoDe(j.P.MiSlot) == m && m.EnPie, "y vuelve a manejarlo");
        }
        [Prueba] static void ElQueEntraTardeTomaAlMejorParado()
        {
            for (int k = 0; k < 6; k++)
            {
                Banco b = new Banco(0.02f); b.Partir(1); b.Correr(0.3f, b.Inmortales); List<Monito> libres = b.Sala.Monitos.FindAll(m => m.Jugador < 0); Monito bueno = libres[libres.Count - 1]; foreach (Monito m in libres) if (m != bueno) { if (m == libres[0]) { b.Sala.Tumbar(m, null, "x"); m.TCaido = 20f; } else m.Sueno = 85f; } bueno.Sueno = 60f;
                Banco.Jugador t = b.Entra("Tarde", 70 + k); b.Correr(1f); Monito n = b.Sala.MonitoDe(t.P.MiSlot); Ver.Si(n == bueno, "le toca el que está mejor: " + n.Ficha.Id + " " + n.Mov.Estado + " con sueño " + n.Sueno); Ver.Si(n.Sueno < Reglas.SuenoAlEntrar + 1f && n.SinDano > 0.5f, "y con un respiro: " + n.Sueno);
                JugadorRun r = b.Js[0].P.Run.Jugadores.Find(x => x.Slot == t.P.MiSlot); Ver.Si(r.Ficha == n.Ficha.Id, "maneja a " + n.Ficha.Id + " y la lista dice " + r.Ficha);
            }
            Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3); s.Entrar("A"); for (int i = 0; i < 6; i++) s.Entrar("Bot", true); s.DuracionIntro = 0f; s.Empezar(4); s.Avanzar(); s.Avanzar(); s.Entrar("B"); s.Terminar(); s.Empezar(5); HashSet<string> ids = new HashSet<string>(); foreach (Monito m in s.Monitos) Ver.Si(ids.Add(m.Ficha.Id), "al relevar a un bot no quedan dos iguales en la siguiente: " + m.Ficha.Id);
        }
        [Prueba] static void ElPremioEsDelQueLoHizo()
        {
            Banco b = new Banco(0f, 0f, 0f, 0f, 0f, new ModuloReja()); b.Partir(2); b.Correr(0.5f, b.Inmortales); Banco.Jugador j = b.Js[1]; int slot = j.P.MiSlot; Monito suyo = b.Sala.MonitoDe(slot); suyo.Tragos = 30; suyo.Wajas = 9; suyo.Botadas = 40; suyo.Golpes = 60; b.Sala.Matar(suyo, null, "x"); b.Correr(0.3f, b.Inmortales); j.P.Cerrar(); b.Js.Remove(j); b.Correr(0.3f, b.Inmortales);
            Banco.Jugador c = b.Entra("Otro", 500); b.Correr(1f, b.Inmortales); Ver.Si(c.P.MiSlot == slot && b.Sala.MonitoDe(slot) != suyo, "mismo puesto, otro amigo"); foreach (Monito m in new List<Monito>(b.Sala.Monitos)) if (!m.Fantasma) b.Sala.Terminar(m, "x"); b.Correr(0.5f); Ver.Si(b.Sala.Run.Premios.Count > 2, "hay premios"); foreach (string x in b.Sala.Run.Premios) Ver.Si(!(x.StartsWith(slot + "|", StringComparison.Ordinal) && x.Contains(suyo.Ficha.Nombre)), "el premio de " + suyo.Ficha.Nombre + " no es del que ocupó su puesto: " + x);
        }
        [Prueba] static void ElQueEntraTardeSabeLoQuePasa()
        {
            Banco b = new Banco(0.02f); b.Partir(1); Npc n = b.Sala.CrearNpc("vieja_en_bata", new V2(5, 20)); b.Sala.Emitir(new Evento { Tipo = TipoEvento.Jefa, A = n.Id, N = 1f, Txt = "hartmann", Para = -1 }); b.Sala.Emitir(new Evento { Tipo = TipoEvento.Punto, A = 0, B = 1, N = 90f, Txt = "al McDo", Pos = new V3(4, 0, 9), Para = -1 }); b.Sala.Emitir(new Evento { Tipo = TipoEvento.Punto, A = 3, B = 1, N = 90f, Txt = "borrado", Para = -1 }); b.Correr(1f, b.Inmortales); b.Sala.Emitir(new Evento { Tipo = TipoEvento.Punto, A = 3, B = 0, Para = -1 }); b.Correr(4f, b.Inmortales);
            Banco.Jugador t = b.Entra("Tarde", 7); b.Correr(1.5f, b.Inmortales); Ver.Si(t.Ev.FindAll(e => e.Tipo == TipoEvento.Jefa && e.N == 1f && e.A == n.Id).Count == 1, "le llega la jefa que ya andaba suelta"); List<Evento> p = t.Ev.FindAll(e => e.Tipo == TipoEvento.Punto); Ver.Si(p.Count == 1 && p[0].Txt == "al McDo" && p[0].N > 80f && p[0].N < 86f, "y el punto que sigue puesto, con lo que le queda");
            b.Sala.Emitir(new Evento { Tipo = TipoEvento.Jefa, A = n.Id, N = 0f, Para = -1 }); b.Correr(0.3f, b.Inmortales); t = b.Entra("Otro", 8); b.Correr(1f, b.Inmortales); Ver.Si(!t.Ev.Exists(e => e.Tipo == TipoEvento.Jefa), "cuando se va, ya no");
        }

        // ---------- lo que se ve ----------
        [Prueba] static void DejarDeBailarEsAlTiro()
        {
            Banco b = new Banco(0.075f); b.Partir(1); b.Correr(0.5f, b.Inmortales); Banco.Jugador j = b.Js[0]; Monito m = b.Sala.MonitoDe(0); m.Curadera = 0f; j.P.Mensaje("baile", 1); b.Correr(1f, b.Inmortales); Ver.Si(j.P.Mia.Pose == Estado.Bailando, "baila"); j.Corr.Clear(); j.Juega = q => new Entrada { Mover = new V2(1, 0), Botones = Boton.Correr }; float x = j.P.Mia.Pos.X; b.Correr(0.1f, b.Inmortales); float anduvo = j.P.Mia.Pos.X - x; b.Correr(0.6f, b.Inmortales); float max = 0f; foreach (float c in j.Corr) max = Math.Max(max, c); Ver.Si(anduvo > 0.05f && max < 0.1f, "en 0,1 s anduvo " + anduvo + " m y después corrige " + max);
        }
        [Prueba] static void DespuesDeUnTironSePoneAlDia()
        {
            foreach (float tiron in new[] { 0.5f, 1f, 2f }) for (int s = 0; s < 10; s++)
            {
                TransporteMemoria red = new TransporteMemoria(100 + s) { Latencia = 0.06f, Variacion = 0.03f, Perdida = 0.05f, Duplicados = 0.02f, Desorden = 0.05f }; Andan andan = new Andan { Rapidez = 4f }; Sala sala = new Sala(new MundoPlano(), Armar.Fichas(), 7).Con(andan); ServidorPartida sv = new ServidorPartida(sala, red); ClientePartida p = new ClientePartida(red.NuevoCliente(), new MundoPlano(), sala.Fichas, "A"); float falta = 0f;
                Action<float> correr = seg => { for (int i = 0; i < seg * 60; i++) { red.Avanzar(1f / 60f); sv.Actualizar(1f / 60f); if (falta > 0f) { falta -= 1f / 60f; if (falta <= 0f) p.Actualizar(Math.Min(tiron, 0.1f), new Entrada()); continue; } p.Actualizar(1f / 60f, new Entrada()); Evento e; while (p.SacarEvento(out e)) { } } };
                correr(1f); sala.DuracionIntro = 0.5f; p.Mensaje("empezar", 3); correr(1.5f); Npc n = sala.CrearNpc("vieja_en_bata", new V2(-60, 5)); andan.Hacia = x => new V2(1, 0); correr(4f); float normal = (n.Pos.X - p.Buscar(n.Id).Pos.X) / 4f; falta = tiron; correr(tiron + 0.02f); correr(1.2f); float atraso = (n.Pos.X - p.Buscar(n.Id).Pos.X) / 4f; Ver.Si(atraso < Math.Max(0.37f, normal + 0.12f), "tras un tirón de " + tiron + " s, a los 1,2 s se ve " + atraso + " s en el pasado (lo normal es " + normal + ")");
            }
        }
        [Prueba] static void LaHuellaDistingueVersiones()
        {
            Catalogo a = Armar.Fichas(), b = Armar.Fichas(); MundoPlano m = new MundoPlano(), n = new MundoPlano(); int igual = Protocolo.Huella(a, m); Ver.Si(igual == Protocolo.Huella(b, n), "lo mismo da lo mismo"); b.Jugables[0].PoderRecarga = 1f; Ver.Si(igual != Protocolo.Huella(b, m), "fichas con otros números"); n.Casas[0].Reja = new V2(30, 90); Ver.Si(igual != Protocolo.Huella(a, n), "casas corridas");
            string datos = "Assets/Candelaria/Resources/Datos/", mapa = Simulador.Archivo(datos + "mapa.json"), gente = Simulador.Archivo(datos + "personajes.json"); MapaPueblo p = Simulador.Pueblo(); igual = Protocolo.Huella(Simulador.Fichas(), p); int muro = mapa.LastIndexOf("\"alto\": 2.", StringComparison.Ordinal); if (muro < 0) muro = mapa.LastIndexOf("\"alto\":2.", StringComparison.Ordinal); Ver.Si(muro > 0, "hay un muro que mover");
            Ver.Si(igual != Protocolo.Huella(Simulador.Fichas(), MapaPueblo.Leer(mapa.Substring(0, muro) + mapa.Substring(muro).Replace("2.", "3."))), "un muro más alto"); Ver.Si(igual == Protocolo.Huella(Catalogo.Leer(gente.Replace("\r", "").Replace("\n", "\r\n")), p), "las líneas a la Windows no cambian nada");
        }
        [Prueba] static void SiSeCortaElRelevoElAnfitrionSeEntera()
        {
            TransporteMemoria red = new TransporteMemoria(3); Contador c = new Contador(red); Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3); PartidaLocal h = new PartidaLocal(s, "Dueño", "lillo", c, "ABC123"); Evento e; List<string> avisos = new List<string>(); Action correr = () => { for (int i = 0; i < 30; i++) { red.Avanzar(1f / 60f); h.Actualizar(1f / 60f, new Entrada()); while (h.SacarEvento(out e)) if (e.Tipo == TipoEvento.Toast) avisos.Add(e.Txt); } };
            correr(); Ver.Si(h.Run.Codigo == "ABC123" && avisos.Count == 0 && h.ProblemaSala == "", "todo bien"); c.Corte = "se cortó"; correr(); correr(); Ver.Si(avisos.Count == 1 && avisos[0].Contains("sala online"), "un aviso, uno solo: " + avisos.Count); Ver.Si(h.Run.Codigo == "" && h.ProblemaSala != "" && h.Error == "", "el código que ya no sirve se deja de mostrar y la partida sigue");
        }
    }
}
