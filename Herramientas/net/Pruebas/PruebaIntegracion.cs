using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Lo que solo se puede probar con todos los módulos juntos en el pueblo de verdad.</summary>
    static class PruebaIntegracion
    {
        static MapaPueblo pueblo;
        /// <summary>Una noche con todos los módulos, ya en la calle, y sin nadie más que los jugadores pedidos (y sin gente alrededor, salvo que se pida).</summary>
        static Sala Noche(int jugadores, int semilla, bool conGente = false, params string[] fichas)
        {
            if (pueblo == null) pueblo = Simulador.Pueblo(); Sala s = FabricaSala.Nueva(pueblo, Simulador.Fichas(), semilla); for (int i = 0; i < jugadores; i++) { s.Entrar("J" + i); if (i < fichas.Length) s.Asientos[i].Ficha = fichas[i]; }
            if (!conGente) s.Mod<ModuloDirector>().Mios.Clear(); s.Mod<ModuloDirector>().Fijos = Modificador.Nada; s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); s.Monitos.RemoveAll(m => m.Jugador < 0); foreach (Monito m in s.Monitos) m.Curadera = 20f; return s;
        }
        static void Apretar(Sala s, int slot, float seg, Boton b = Boton.Usar) { s.Entrada(slot, new Entrada()); s.Avanzar(); Armar.Correr(s, seg, () => s.Entrada(slot, new Entrada { Botones = b })); s.Entrada(slot, new Entrada()); s.Avanzar(); }
        static Interactuable Punto(Sala s, string tipo, string lugar = null) { return s.Interactuables.Find(i => i.Tipo == tipo && (lugar == null || i.LugarId == lugar)); }

        [Prueba] static void EstanTodosLosModulosYEnOrden()
        {
            Sala s = Noche(1, 3); Ver.Si(s.Mod<ModuloReja>() != null && s.Mod<ModuloDirector>() != null && s.Mod<ModuloLugares>() != null && s.Mod<ModuloItems>() != null && s.Mod<ModuloPestes>() != null && s.Mod<ModuloUber>() != null && s.Mod<ModuloPoderes>() != null && s.Mod<ModuloGente>() != null && s.Mod<ModuloAmigos>() != null, "todos");
            Ver.Si(s.Mod<IAsesorPoder>() is ModuloPoderes && s.Mod<ModuloAmigos>().Asesor is ModuloPoderes, "los poderes le soplan a la IA cuándo usarlos"); Ver.Si(s.Termino == null && s.Run.CasaDestino == -1, "sin destino común y el fin lo decide la sala");
        }
        [Prueba] static void EnTodoLugarHayAlgoQueHacer()
        {
            Sala s = Noche(1, 3); Monito m = s.MonitoDe(0); List<V2> r = new List<V2>(); foreach (Lugar l in s.Mundo.Lugares) { Interactuable i = s.Interactuables.Find(x => x.LugarId == l.Id && x.Tipo != "banca" && x.Tipo != "apuesta"); Ver.Si(i != null, l.Id + " no tiene nada"); Ver.Si(s.Mundo.Ruta(m.Pos.XZ, i.Pos.XZ, r, ModoRuta.Calle), l.Id + ": no se llega a su " + i.Tipo); }
            Interactuable t = Punto(s, "visita", "teclados"); s.Mandar(m, t.Pos.XZ); m.Sueno = 50f; Apretar(s, 0, 3.4f); Ver.Si(m.Paradas.Contains("teclados") && m.Sueno < 45f, "cuenta como parada y despierta: " + m.Sueno); int n = m.Paradas.Count; m.Sueno = 50f; Apretar(s, 0, 3.4f); Ver.Si(m.Paradas.Count == n && m.Sueno > 49f, "la segunda vez no");
        }
        [Prueba] static void FraseYBaileSeVen()
        {
            Sala s = Noche(2, 5); Monito m = s.MonitoDe(0); s.Mensaje(0, new MensajeCliente { Tipo = "frase", A = 2 }); Ver.Si(s.Eventos.Exists(e => e.Tipo == TipoEvento.Decir && e.A == m.Id && e.Txt == m.Ficha.Frases[2]), "dice la que eligió"); int n = s.Eventos.Count; s.Mensaje(0, new MensajeCliente { Tipo = "frase", A = 1 }); Ver.Si(s.Eventos.Count == n, "sin spam");
            Armar.Correr(s, 1.5f); s.Mensaje(0, new MensajeCliente { Tipo = "baile", A = 3 }); Ver.Si(m.Mov.Estado == Estado.Bailando && s.Eventos.Exists(e => e.Tipo == TipoEvento.Baile && e.N == 3f), "baila"); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada { Mover = new V2(1, 0) })); Ver.Si(m.Mov.Estado == Estado.DePie, "moverse lo corta"); Armar.Correr(s, 1f);
            s.Mensaje(0, new MensajeCliente { Tipo = "baile" }); s.Entrada(0, new Entrada()); Armar.Correr(s, 14f); Ver.Si(m.Mov.Estado == Estado.DePie && m.Quieto < 6f, "y se acaba solo: " + m.Mov.Estado + m.Quieto);
        }
        [Prueba] static void ConversarEnElUberQuitaElSueno()
        {
            float[] sueno = new float[2]; for (int k = 0; k < 2; k++)
            {
                Sala s = Noche(1, 11, false, "vicho"); Monito m = s.MonitoDe(0); m.Sueno = 10f; s.DarPlata(m, 9); s.Mensaje(0, new MensajeCliente { Tipo = "uber", Txt = "" }); bool subio = false; int hablo = 0;
                Armar.Correr(s, 130f, () => { Interactuable u = Punto(s, "uber"); if (u != null && !subio && u.Texto(m) != null) { if (V3.Dist(m.Pos, u.Pos) > 3f) s.Mandar(m, u.Pos.XZ + new V2(1.5f, 1.5f)); s.Entrada(0, new Entrada { Botones = s.Tick % 60 < 50 ? Boton.Usar : Boton.Nada }); } else if (!m.Llego) s.Entrada(0, new Entrada { Mover = subio ? new V2(0, 0) : Mate.Dir(s.TFase) }); if (m.Mov.Estado == Estado.EnAuto) { subio = true; if (k == 0 && ++hablo % 240 == 0) s.Mensaje(0, new MensajeCliente { Tipo = "chat", Txt = "qué interesante" }); sueno[k] = m.Sueno; } });
                Ver.Si(subio, "se subió"); if (k == 0) Ver.Si(sueno[0] < 60f, "el que conversa no se duerme: " + sueno[0]);
            }
            Ver.Si(sueno[1] > sueno[0] + 20f, "el callado se duerme: " + sueno[1] + " contra " + sueno[0]);
        }
        [Prueba] static void ElMonjeSueltaElUber()
        {
            Sala s = Noche(1, 6); Monito m = s.MonitoDe(0); m.Mov.Rumbo = 0f; Npc n = s.CrearNpc("el_monje", m.Pos.XZ + new V2(0, 1.4f)); int avisos = 0; s.AlAviso += (c, q, t) => { if (c == "monje") avisos++; };
            Armar.Correr(s, 1.5f, () => s.Entrada(0, new Entrada { Rumbo = Mate.Rumbo(n.Pos.XZ - m.Pos.XZ), Botones = s.Tick % 6 == 0 ? Boton.Golpe : Boton.Nada })); Ver.Si(avisos == 1 && n.EstadoIA == Ia.Huye, "arranca, y paga una sola vez: " + avisos + n.EstadoIA);
            Objeto o = s.Objetos.Find(x => x.Item == Cosas.Lucas && x.Cantidad == 5); if (o != null) { s.Mandar(m, o.Pos.XZ); Armar.Correr(s, 1f); } Ver.Si(m.Plata >= 5, "cinco lucas que se recogen al pasar: " + m.Plata);
        }
        [Prueba] static void LaPochaHospedaYDespiertaDeUnBeso()
        {
            Sala s = Noche(2, 8); Monito m = s.MonitoDe(0), a = s.MonitoDe(1); V2 p = s.Mundo.PuntoCalle(s.Azar, s.Mundo.BuscarCasa("pepo").Acceso, 5f, 12f); Npc v = s.CrearNpc("tia_pocha", p); s.Mandar(m, v.Pos.XZ + new V2(0.8f, 0)); s.Mandar(a, v.Pos.XZ + new V2(1.6f, 0)); m.Sueno = 20f; Armar.Correr(s, 0.2f); Ver.Si(m.Aviso != "Aceptarle el sofá", "sin sueño no ofrece");
            s.Matar(a, null, "x"); a.Curadera = 20f; Ver.Si(s.Cargar(m, a), "lo carga"); s.Entrada(0, new Entrada()); s.Avanzar(); s.Mandar(m, v.Pos.XZ + new V2(0.9f, 0)); Armar.Correr(s, 0.1f); Ver.Si(m.Aviso.Contains("beso"), "ofrece el beso: " + m.Aviso); Apretar(s, 0, 2.2f); Ver.Si(a.EnPie && a.Vida == a.VidaMax && a.Peste == "sifilis" && a.Jugador == 1, "despierta entero y apestado: " + a.Vida + a.Peste);
            s.Mandar(m, v.Pos.XZ + new V2(0.8f, 0)); s.Mandar(a, new V2(0, 0)); m.Sueno = 80f; Apretar(s, 0, 1.4f); Armar.Correr(s, 4f); Ver.Si(m.Llego && m.Donde == "vieja" && m.Peste == "sifilis", "amanece en el sofá: " + m.Donde + m.Aviso);
        }
        [Prueba] static void LaViejaDelPepoYaNoHospeda()
        {
            Sala s = Noche(1, 8); Monito m = s.MonitoDe(0); Npc v = s.CrearNpc("vieja_en_bata", s.Mundo.PuntoCalle(s.Azar, s.Mundo.BuscarCasa("pepo").Acceso, 5f, 12f)); s.Mandar(m, v.Pos.XZ + new V2(0.8f, 0)); m.Sueno = 80f; Armar.Correr(s, 0.3f); Ver.Si(!s.Interactuables.Exists(i => i.Tipo == "sofa" || i.Tipo == "beso"), "solo reparte chanclazos");
        }
        [Prueba] static void LosPoderesCalladosNoMetenRuido()
        {
            float[] oyo = new float[2]; for (int k = 0; k < 2; k++) { Sala s = Noche(1, 8); Monito m = s.MonitoDe(0); Npc v = s.CrearNpc("vieja_en_bata", m.Pos.XZ + new V2(0, 12f)); Armar.Correr(s, 4f, () => { m.Quieto = 0f; s.Entrada(0, new Entrada()); }); s.Aviso("poder", m, k == 0 ? "stealth_puke" : "aceite"); oyo[k] = v.EstadoIA == "duerme" ? 0f : 1f; }
            Ver.Si(oyo[0] == 0f && oyo[1] == 1f, "la vieja despierta con el aceite y no con el vómito piola: " + oyo[0] + oyo[1]);
        }
        [Prueba] static void LaMotaEsCana()
        {
            Sala s = Noche(1, 9); Monito m = s.MonitoDe(0); V2 p = m.Pos.XZ; m.Items[Reglas.ManoDer] = null; Ver.Si(s.Dar(m, "mota"), "la lleva"); s.CrearNpc("pacos", p + new V2(0, 5)); s.CrearNpc("pacos", p + new V2(2, 5)); Armar.Correr(s, 25f, () => s.Entrada(0, new Entrada { Rumbo = m.Mov.Rumbo })); Ver.Si(m.Donde == "preso", "preso: " + m.Donde);
        }
        [Prueba] static void Falta1DespiertaAUnDormido()
        {
            Sala s = Noche(2, 4, false, "lillo", "abdo"); Monito l = s.MonitoDe(0), a = s.MonitoDe(1); s.Mandar(l, new V2(0, 0)); s.Cabecear(a); Armar.Correr(s, 16f, () => { l.Quieto = 0f; s.Entrada(0, new Entrada()); }); Ver.Si(a.Llego && s.MonitoDe(1).Fantasma, "se durmió del todo");
            s.Mandar(l, a.Pos.XZ + new V2(60f, 0)); l.Recarga = 0f; Apretar(s, 0, 0.1f, Boton.Poder); Armar.Correr(s, l.Ficha.PoderDuracion + 1f, () => { l.Quieto = 0f; s.Entrada(0, new Entrada()); }); Ver.Si(a.EnPie && !a.Llego && s.MonitoDe(1) == a && V3.Dist(a.Pos, l.Pos) < 4f, "vuelve a su cuerpo al lado de Lillo");
        }
        [Prueba] static void AlQueSeVaDeFantasmaSeLeBorraElFantasma()
        {
            Sala s = Noche(2, 4); Monito a = s.MonitoDe(1); s.Matar(a, null, "x"); Ver.Si(s.MonitoDe(1).Fantasma && s.CuerpoDe(1) == a, "fantasma y cuerpo"); s.Salir(1); Ver.Si(!s.Monitos.Exists(m => m.Fantasma) && s.Monitos.Contains(a) && a.SlotDueno == -1, "queda solo el cuerpo");
        }
        [Prueba] static void LosAmigosNoQuedanEncerradosEnUnPatio()
        {
            Sala s = FabricaSala.Nueva(pueblo ?? (pueblo = Simulador.Pueblo()), Simulador.Fichas(), 12); s.Mod<ModuloDirector>().Mios.Clear(); s.Entrar("J"); s.Empezar(12); while (s.Fase == Fase.Intro) s.Avanzar(); s.Monitos.RemoveAll(m => m.Jugador < 0 && m != s.Monitos.Find(x => x.Jugador < 0));
            Monito j = s.MonitoDe(0), a = s.Monitos.Find(x => x.Jugador < 0); CasaAmigo c = s.Mundo.BuscarCasa("pepo"); s.Mandar(j, c.Acceso + Mate.Dir(c.RumboReja) * 4f); V2 q = MapaDatos.Junto(c.Reja, c.RumboReja, 3f, -3f); a.Poner(q.Con(s.Mundo.Suelo(q.X, q.Z, 1f))); a.Curadera = 14f; a.Sueno = 5f;
            Armar.Correr(s, 25f, () => { j.Quieto = 0f; s.Entrada(0, new Entrada()); }); Ver.Si(V2.Punto(a.Pos.XZ - c.Reja, Mate.Dir(c.RumboReja)) > 0f, a.Ficha.Id + " salió: " + a.Pos + " la reja está en " + c.Reja);
        }
    }
}
