using System;
using System.Collections.Generic;
using System.Linq;
using Cande;
using Cande.Vista;
using UnityEngine.UIElements;

namespace Simulador
{
    /// <summary>Una partida de verdad (Sala con ModuloHub y ModuloFinales) vista por un jugador, sin red: sirve para comprobar que la sala y las pantallas se entienden.</summary>
    sealed class PartidaSala : IPartida
    {
        public readonly Sala S; readonly Queue<Evento> q = new Queue<Evento>(); readonly List<EntidadVista> l = new List<EntidadVista>(); float junta; int vistos; public readonly List<string> Mandados = new List<string>();
        public PartidaSala(Sala s, int slot) { S = s; MiSlot = slot; Foto(); }
        public bool Conectada { get { return true; } } public string Error { get { return ""; } } public bool SoyAnfitrion { get { return S.Anfitrion() == MiSlot; } } public int MiSlot { get; } public float PingMs { get { return 0f; } } public EstadoRun Run { get; } = new EstadoRun(); public EstadoPropio Yo { get; } = new EstadoPropio(); public IMundo Mundo { get { return S.Mundo; } } public Catalogo Fichas { get { return S.Fichas; } }
        public IList<EntidadVista> Entidades { get { return l; } } public EntidadVista Buscar(int id) { return l.Find(e => e.Id == id); } public EntidadVista Mia { get { return Buscar(Yo.MonitoId); } }
        public void Actualizar(float dt, in Entrada e) { for (junta += dt; junta >= Reglas.Dt; junta -= Reglas.Dt) { Sacar(); S.Avanzar(); vistos = 0; } Sacar(); Foto(); }
        void Sacar() { for (; vistos < S.Eventos.Count; vistos++) { Evento x = S.Eventos[vistos]; if (x.Para < 0 || x.Para == MiSlot) q.Enqueue(x); } }
        public bool SacarEvento(out Evento e) { if (q.Count > 0) { e = q.Dequeue(); return true; } e = new Evento(); return false; }
        public void Mensaje(string t, int a = 0, float n = 0f, string x = "") { Mandados.Add(t + ":" + a + ":" + x); S.Mensaje(MiSlot, new MensajeCliente { Tipo = t, A = a, N = n, Txt = x }); } public void Cerrar() { }
        void Foto()
        {
            Run.Fase = S.Fase; Run.TFase = S.TFase; Run.Numero = S.Run.Numero; Run.Titular = S.Run.Titular; Run.Total = S.Run.Total; Run.Premios.Clear(); Run.Premios.AddRange(S.Run.Premios); Run.Jugadores.Clear(); foreach (Asiento a in S.Asientos) if (a != null) { Monito m = S.Buscar(a.MonitoId) as Monito; Run.Jugadores.Add(new JugadorRun { Slot = a.Slot, Nombre = a.Nombre, Ficha = a.Ficha, Listo = a.Listo, EsBot = a.EsBot, MonitoId = a.MonitoId, Recuerdo = a.Recuerdo, Donde = m != null && m.Llego ? m.Donde : "", Anfitrion = a.Slot == S.Anfitrion() }); }
            Asiento yo = S.Asientos[MiSlot]; Monito mi = S.MonitoDe(MiSlot); Yo.MonitoId = yo != null ? yo.MonitoId : 0; if (mi != null) { Yo.Paradas = mi.Paradas.Count; Yo.Curadera = mi.Curadera; Yo.Aviso = mi.Aviso; Yo.Mini = mi.Mini; } l.Clear(); foreach (Monito m in S.Monitos) l.Add(V(m, m.Jugador)); foreach (Npc n in S.Npcs) l.Add(V(n, -1));
        }
        static EntidadVista V(Cuerpo c, int slot) { return new EntidadVista { Id = c.Id, Clase = c.Clase, Modelo = c.Modelo, Pos = c.Pos, Rumbo = c.Rumbo, Pose = c.Pose, Marcas = c.Marcas, Slot = slot, Vida01 = c.Vida01 }; }
    }

    static partial class Programa
    {
        static int malas; static void Exige(bool si, string que) { if (si) return; malas++; Console.WriteLine("MAL " + que); }
        static T Pant<T>() where T : class { foreach (PantallaHub p in Priv<List<PantallaHub>>(H, "todas")) if (p is T) return p as T; return null; }
        static List<string> Textos(VisualElement v, List<string> r = null) { r = r ?? new List<string>(); if (v.style.display == DisplayStyle.None) return r; TextElement t = v as TextElement; if (t != null && t.text != "") r.Add(t.text); ScrollView s = v as ScrollView; foreach (VisualElement h in s != null ? s.Contenido.hijos : v.hijos) Textos(h, r); return r; }
        static BotonHub Boton(PantallaHub p, string texto) { BotonHub r = null; Action<VisualElement> f = null; f = v => { if (v.style.display == DisplayStyle.None) return; BotonHub b = v as BotonHub; if (b != null && r == null && Textos(b).Contains(texto)) r = b; ScrollView s = v as ScrollView; foreach (VisualElement h in (s != null ? s.Contenido.hijos : v.hijos).ToArray()) f(h); }; f(p.Raiz); return r; }

        /// <summary>De la pantalla de elegir al resumen, apretando los botones de verdad.</summary>
        static int Prueba()
        {
            Sala s = new Sala(new MundoConHub(new MundoPlano()), F, 7).Con(new ModuloHub()).Con(new ModuloFinales()); s.Entrar("Lillo"); s.Entrar("Kuch"); s.Mensaje(1, new MensajeCliente { Tipo = "elegir", Txt = "prato" }); PartidaSala p = new PartidaSala(s, 0); J.Opciones.Ficha = "lillo";
            typeof(Juego).GetMethod("Abrir", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(J, new object[] { p }); PantallaElegir el = Pant<PantallaElegir>(); PantallaPrevia pr = Pant<PantallaPrevia>(); PantallaCharla ch = Pant<PantallaCharla>(); Segundos(0.6f);
            Exige(el.Abierta && !pr.Abierta, "parte en la pantalla de elegir"); Exige(s.Asientos[0].Ficha == "lillo", "vuelve el último amigo: " + s.Asientos[0].Ficha); Exige(s.Asientos[0].Recuerdo == "mayonesa", "llega el recuerdo: " + s.Asientos[0].Recuerdo); Exige(s.Mod<ModuloHub>().HuevosDe(0) == Perfil.Yo.MascaraHuevos && Perfil.Yo.MascaraHuevos != 0, "llegan los secretos"); Exige(el.Mirando == "lillo", "muestra a lillo: " + el.Mirando);
            Boton(el, "Pepo").Clic(); Segundos(0.4f); Exige(s.Asientos[0].Ficha == "pepo" && Perfil.Yo.D.Ficha == "pepo", "elige a Pepo"); Boton(el, "Prato").Clic(); Segundos(0.3f); Exige(ch.Abierta, "pedir uno ocupado abre el cachipún"); Tecla(UnityEngine.InputSystem.Key.Digit1); s.Mensaje(1, new MensajeCliente { Tipo = "charla", A = 2 }); Segundos(1.2f); Exige(!ch.Abierta, "se cierra al contestar los dos"); Exige(s.Asientos[0].Ficha == "prato" && s.Asientos[1].Ficha == "pepo", "piedra le gana a tijera: " + s.Asientos[0].Ficha + "/" + s.Asientos[1].Ficha);
            string[] antes = (string[])Perfil.Yo.D.Bolsillos.Clone(); Boton(el, "Billetera").Clic(); Segundos(0.2f); Exige(Perfil.Yo.D.Bolsillos[2] == "billetera", "la billetera pasó a la mano"); Boton(el, "CAER").Clic(); Segundos(2.4f); Monito yo = s.MonitoDe(0); Exige(yo != null && !el.Abierta && pr.Abierta, "cayó"); Exige(yo != null && Cosas.Tipo(yo.Items[Reglas.ManoIzq]) == "billetera", "cae con la billetera en la mano"); Exige(Textos(pr.Raiz).Exists(x => x.Contains("secretos")), "se ve el contador"); if (yo == null) return malas;
            Action<string> usar = tipo => { Interactuable i = s.Interactuables.Find(x => x.Tipo == tipo); Exige(i != null, "hay " + tipo); if (i != null) { i.Hacer(yo); Segundos(0.3f); } };
            usar("casilleros"); PantallaCasilleros ca = Pant<PantallaCasilleros>(); Exige(ca.Abierta && J.Ocupado, "casilleros abiertos y el monito quieto"); Boton(ca, "Cono").Clic(); Segundos(0.2f); Exige(s.Asientos[0].Recuerdo == "cono", "cambia el recuerdo: " + s.Asientos[0].Recuerdo); Boton(ca, "Corona de Candelaria").Clic(); Segundos(0.1f); Exige(s.Asientos[0].Recuerdo == "cono", "los que no tienes no se equipan"); Tecla(UnityEngine.InputSystem.Key.Escape); Exige(!ca.Abierta, "Esc cierra"); Segundos(0.2f); Exige(!J.Ocupado, "vuelve a caminar");
            usar("muro"); Exige(Pant<PantallaMuro>().Abierta && Textos(Pant<PantallaMuro>().Raiz).Exists(x => x.StartsWith("12 de 25")), "muro"); Boton(Pant<PantallaMuro>(), "Cerrar").Clic(); usar("vip"); PantallaVip v = Pant<PantallaVip>(); Exige(v.Abierta, "vip"); Boton(v, "Brava").Clic(); Boton(v, "Lluvia").Clic(); Boton(v, "Uber caro").Clic(); Boton(v, "3").Clic(); Segundos(0.2f); Exige(s.Run.Opcion("bravura", 1f) == 2f && s.Run.Opcion("mods", -1f) == 130f && s.Run.Opcion("amigos", -1f) == 3f, "opciones: " + s.Run.Opcion("bravura", 1f) + " " + s.Run.Opcion("mods", -1f) + " " + s.Run.Opcion("amigos", -1f)); Boton(v, "Cerrar").Clic();
            usar("guardarropia"); Exige(el.Abierta && el.Guardarropia, "guardarropía"); Boton(el, "Tala").Clic(); Segundos(0.4f); Exige(s.MonitoDe(0) != null && s.MonitoDe(0).Ficha.Id == "tala", "se cambia de cuerpo"); Boton(el, "LISTO").Clic(); Segundos(0.2f); Exige(!el.Abierta && pr.Abierta, "vuelve a la pista"); yo = s.MonitoDe(0);
            Interactuable mina = s.Interactuables.Find(x => x.Tipo == "mina"); yo.Poner(mina.Pos); mina.Hacer(yo); Segundos(0.6f); Exige(ch.Abierta, "conversa con una mina"); Exige(Textos(ch.Raiz).Count >= 6, "trae frase y tres respuestas: " + string.Join("|", Textos(ch.Raiz))); Tecla(UnityEngine.InputSystem.Key.Digit2); Segundos(1.5f); Exige(ch.Abierta, "segunda pregunta"); Tecla(UnityEngine.InputSystem.Key.Digit1); Segundos(1.5f); Exige(!ch.Abierta, "termina la conversación");
            Interactuable hu = s.Interactuables.Find(x => x.Tipo == "huevo" && x.Texto(yo) != null); int h0 = Perfil.Yo.CuantosHuevos; hu.Hacer(yo); Segundos(0.6f); Exige(Perfil.Yo.CuantosHuevos == h0 + 1, "secreto nuevo guardado"); Exige(Textos(pr.Raiz).Exists(x => x.StartsWith("SECRETO")), "y anunciado");
            s.Mensaje(1, new MensajeCliente { Tipo = "caer" }); Segundos(0.3f); Tecla(UnityEngine.InputSystem.Key.L); Segundos(0.4f); Exige(s.Asientos[0].Listo, "L = listo"); Exige(Textos(pr.Raiz).Contains("Falta Kuch"), "dice quién falta: " + string.Join("|", Textos(pr.Raiz))); s.Mensaje(1, new MensajeCliente { Tipo = "listo", A = 1 }); Segundos(1f); Exige(Textos(pr.Raiz).Exists(x => x == "3" || x == "2"), "cuenta atrás"); Segundos(3f); Exige(s.Fase == Fase.Intro && !pr.Abierta && !H.Ocupa, "sale: " + s.Fase);
            Segundos(10f); Exige(s.Fase == Fase.Run, "la noche"); yo = s.MonitoDe(0); yo.Sueno = 90f; s.Llegar(yo, "casa:lillo"); foreach (Monito m in s.Monitos.ToArray()) if (m != yo && !m.Fantasma && !m.Llego) { m.Sueno = 90f; s.Llegar(m, "casa:lillo"); } Segundos(3.5f); PantallaResumen re = Pant<PantallaResumen>(); Exige(s.Fase == Fase.Final, "se acaba: " + s.Fase); Exige(re.Abierta, "resumen"); List<string> t = Textos(re.Raiz); Exige(t.Exists(x => x == "Todos en Playa de Aro"), "tu final: " + string.Join("|", t)); Exige(t.Exists(x => x.StartsWith("donde Lillo")), "dónde amaneció cada uno"); Exige(Perfil.Yo.D.Tiene("playa_de_aro") && Perfil.Yo.D.Buenos.Contains("tala"), "queda en el perfil"); Exige(Perfil.Yo.Estrellas > 0, "estrellas " + Perfil.Yo.Estrellas); Exige(t.Exists(x => x.StartsWith("RECUERDO NUEVO")), "recuerdo nuevo");
            Boton(re, "Volver a la disco").Clic(); Segundos(0.6f); Exige(s.Fase == Fase.Lobby && el.Abierta && !re.Abierta, "de vuelta a elegir"); Exige(s.Asientos[0].Ficha == "tala", "con el mismo amigo"); Console.WriteLine(malas == 0 ? "la sala y las pantallas se entienden" : malas + " cosas MAL"); return malas;
        }
    }
}
