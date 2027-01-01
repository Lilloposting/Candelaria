#if UNITY_EDITOR || CANDE_PRUEBA
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Cande.Vista
{
    /// <summary>Lo que hace el jugador automático. Lo que juega entra por teclas y botones; la sala se toca directo solo para preparar la situación (plata, una enemiga cerca, el sueño) y ahí dice "trampa".</summary>
    public sealed partial class Probador
    {
        IEnumerator Guion(string g) { switch (g) { case "noche": return Noche(); case "red": return Red(); case "minis": return Minis(); case "poderes": return Poderes(); case "lugares": return Lugares(); case "gente": return Gente(); case "clima": return Clima(); case "autos": return Autos(); case "entero": return Entero(); case "tour": return Tour(); case "fantasma": return Fantasma(); case "internet": return Internet(); case "unirse": return Unirse(); case "amaneceres": return Amaneceres(); default: return null; } }

        // ---------- del menú a la calle ----------
        IEnumerator EsperarMenu() { float t0 = Time.realtimeSinceStartup; while (J == null || SistemaCiudad.Yo == null || !SistemaCiudad.Yo.Lista) { if (Time.realtimeSinceStartup - t0 > 180f) { Mal("el pueblo no se armó en 3 minutos"); yield break; } yield return null; } Decir("pueblo listo en " + (Time.realtimeSinceStartup - t0).ToString("0.0") + " s"); if (ConTextura) yield return Foto("menu_primer_cuadro"); yield return Segundos(6f); }
        IEnumerator AlLobby(string ficha)
        {
            yield return Apretar("Jugar solo"); yield return Hasta("la sala", () => P != null && P.Conectada && P.Run.Fase == Fase.Lobby, 60f); yield return Segundos(1.5f); FichaJugable f = J.Fichas.Jugable(ficha); P.Mensaje("elegir", 0, 0f, ficha); yield return Segundos(1f); JugadorRun yo = UI.Jugador(P.MiSlot); Bien("eligió a " + f.Nombre, yo != null && yo.Ficha == ficha);
        }
        /// <summary>Parte con la semilla pedida. El botón ¡Partir! manda la suya al azar, así que se prueba en la segunda noche.</summary>
        IEnumerator ALaCalle(int semilla) { P.Mensaje("empezar", semilla); yield return Hasta("la salida", () => P.Run.Fase == Fase.Intro, 5f); yield return Hasta("la calle", () => P.Run.Fase == Fase.Run && Mia != null, 20f); }
        IEnumerator Directo(string ficha) { yield return EsperarMenu(); yield return AlLobby(ficha); yield return ALaCalle(Semilla); yield return Segundos(1f); }

        // ---------- moverse ----------
        bool cuida; int atascos;
        /// <summary>Trampa: que no se muera ni se duerma mientras se revisa otra cosa.</summary>
        bool sinJefa;
        void LateUpdate() { if (sinJefa && S != null) foreach (Npc n in S.Npcs) if (n.Hostil) n.Borrar = true; if (!cuida || Yo == null || Yo.Llego) return; if (Yo.Vida < 45f) Yo.Vida = 45f; if (Yo.Sueno > 60f) Yo.Sueno = 60f; if (Yo.Curadera > 80f) Yo.Curadera = 80f; }
        bool Camina { get { return Mia != null && !J.Ocupado && (Mia.Pose == Estado.DePie || Mia.Pose == Estado.Aire); } }
        /// <summary>Camina con W mirando hacia donde va la ruta. Salta si se queda pegado; si no hay caso, trampa: aparece allá.</summary>
        IEnumerator Ir(Func<V2> meta, float cerca, float max, bool corre = true)
        {
            float t0 = Time.time, tRuta = 0f, tPega = Time.time; int k = 0; List<V2> r = new List<V2>(); V2 antes = new V2(1e6f, 0f); int pegas = 0;
            while (true)
            {
                if (P == null || P.Run.Fase != Fase.Run || Yo != null && Yo.Llego) { Soltar(); yield break; } if (!Camina) { Soltar(); tPega = Time.time; yield return null; if (Time.time - t0 > max) { Mal("no pudo caminar" + Estado_()); yield break; } continue; }
                V2 yo = Mia.Pos.XZ, m = meta(); if (V2.Dist(yo, m) < cerca) break;
                if (Time.time - t0 > max) { Mal("no llegó en " + max + " s: quedó a " + V2.Dist(yo, m).ToString("0") + " m" + Estado_()); if (Yo != null) S.Mandar(Yo, m); break; }
                if (Time.time > tRuta) { P.Mundo.Ruta(yo, m, r, ModoRuta.Calle); k = 0; tRuta = Time.time + 5f; }
                if (Time.time - tPega > 3f) { if (V2.Dist(yo, antes) < 1f) { pegas++; atascos++; abajo.Add(Key.Space); if (pegas == 4 && Yo != null) { Mal("pegado en " + yo + " yendo a " + m); S.Mandar(Yo, m); break; } } antes = yo; tPega = Time.time; }
                while (k < r.Count - 1 && V2.Dist(r[k], yo) < 1.7f) k++; V2 d = (k < r.Count ? r[k] : m) - yo; float falta = Mirar(Mate.Rumbo(d)); Tener(Key.W, falta < 1.1f); float pila = P.Yo.Mov.Pila; Tener(Key.LeftShift, corre && (pila > 45f || pila > 18f && abajo.Contains(Key.LeftShift))); yield return null; if (Time.time - tPega > 0.4f) abajo.Remove(Key.Space);
            }
            Soltar(); yield return Cuadros(3);
        }
        Interactuable Inter(string tipo, V2 cerca, string lugar = null) { Interactuable r = null; float md = 1e9f; if (S != null) foreach (Interactuable i in S.Interactuables) if (i.Tipo == tipo && !i.Borrar && (lugar == null || i.LugarId == lugar)) { float d = V2.Dist(i.Pos.XZ, cerca); if (d < md) { md = d; r = i; } } return r; }
        /// <summary>Se acerca y mantiene E hasta que pase lo que tiene que pasar.</summary>
        IEnumerator Usar(Interactuable i, Func<bool> ya, string que, float max = 8f)
        {
            if (i == null) { Mal("no existe con qué " + que); yield break; } yield return Ir(() => i.Pos.XZ, Mathf.Max(0.9f, i.Radio * 0.55f), 90f); float t = Time.time + max; int n = 0;
            while (!ya() && Time.time < t) { if (Mia == null) break; Mirar(Mate.Rumbo(i.Pos.XZ - Mia.Pos.XZ)); n++; Tener(Key.E, n % 60 > 4); yield return null; } Tener(Key.E, false); yield return Cuadros(4); Bien(que, ya());
        }

        // ---------- una noche entera ----------
        IEnumerator Noche()
        {
            string ficha = Var("CANDE_FICHA", "pepo"); yield return EsperarMenu(); yield return Foto("menu"); yield return Paso("menús", Menus(), 40f); yield return Paso("lobby", Elegir(ficha), 60f);
            P.Mensaje("empezar", Semilla); yield return Hasta("la salida", () => P.Run.Fase == Fase.Intro, 5f); yield return Segundos(2.6f); yield return Foto("salida_murieron"); yield return Segundos(2.6f); yield return Foto("salida_casa"); yield return Segundos(2.4f); yield return Foto("salida_noche"); yield return Hasta("la calle", () => P.Run.Fase == Fase.Run && Mia != null, 12f); yield return Cuadros(4); yield return Foto("primer_cuadro_calle"); yield return Segundos(1.2f); yield return Foto("afuera"); cuida = true; Tramo("menú y salida");
            yield return Paso("caminar y correr", Caminar(), 60f); yield return Paso("compra", Comprar(), 120f); yield return Paso("pelea", Pelear(), 60f); yield return Paso("poder", Poder(), 30f); yield return Paso("frases y baile", Ruedas(), 30f); yield return Paso("celular", Celu(), 60f); yield return Paso("caído y dormido", Suelos(), 60f); Tramo("calle");
            yield return Paso("uber", Uber(), 220f); Tramo("uber"); yield return Paso("minijuegos", Juegos(2), 120f); yield return Paso("a la casa", Casa(), 420f); Tramo("a la casa"); cuida = false; yield return Paso("final", Fin(), 60f); yield return Paso("otra noche y de vuelta", Vuelta(), 120f); Decir("atascos caminando: " + atascos);
        }
        IEnumerator Menus()
        {
            yield return Apretar("Opciones"); yield return Segundos(0.4f); Bien("se abren las opciones", UI.Pausa.Abierta); yield return Foto("opciones"); yield return Apretar("Listo"); Bien("se cierran las opciones", !UI.Pausa.Abierta);
            yield return Apretar("Cómo se juega"); yield return Segundos(0.4f); yield return Foto("como_se_juega"); yield return Toque(Key.Escape); Bien("Esc cierra la ayuda", !UI.Pausa.Abierta); yield return Apretar("Entrar con código"); yield return Segundos(0.3f); yield return Foto("menu_codigo"); yield return Toque(Key.Escape); yield return Segundos(0.2f);
        }
        IEnumerator Elegir(string ficha) { yield return AlLobby(ficha); yield return Segundos(2f); yield return Foto("lobby"); }
        IEnumerator Caminar()
        {
            Lugar c = P.Mundo.BuscarLugar("candelaria"); V2 f = Mate.Dir(c.RumboEntrada), m = P.Mundo.Caminable(c.Entrada + f * 7f + f.Derecha * 16f); V2 de = Mia.Pos.XZ; yield return Ir(() => m, 2.5f, 25f, false); Bien("caminó " + V2.Dist(de, Mia.Pos.XZ).ToString("0") + " m", V2.Dist(de, Mia.Pos.XZ) > 4f);
            m = P.Mundo.Caminable(c.Entrada + f * 9f - f.Derecha * 34f); float t = Time.time; IEnumerator q = Ir(() => m, 2.5f, 25f); bool foto = false; while (q.MoveNext()) { yield return null; if (!foto && Time.time - t > 2.2f) { foto = true; yield return Foto("corriendo"); } }
            float y0 = Mia.Pos.Y; abajo.Add(Key.Space); yield return Cuadros(9); abajo.Remove(Key.Space); Bien("salta " + (Mia.Pos.Y - y0).ToString("0.00") + " m", Mia.Pos.Y - y0 > 0.3f); yield return Segundos(1f); Tener(Key.LeftCtrl, true); yield return Segundos(0.5f); Bien("se agacha", Mia.Es(Marca.Agachado)); yield return Foto("agachado"); Soltar(); yield return Toque(Key.F); yield return Segundos(0.4f); Bien("prende la linterna", Mia.Es(Marca.Linterna)); yield return Foto("linterna"); yield return Toque(Key.F);
        }
        IEnumerator Comprar()
        {
            S.DarPlata(Yo, 14); Decir("trampa: 14 lucas"); Interactuable i = Inter("tienda", Mia.Pos.XZ, "liquidos") ?? Inter("tienda", Mia.Pos.XZ); int antes = Yo.Compras; yield return Usar(i, () => UI.Tienda.Abierta, "abrir la tienda " + (i != null ? i.LugarId : "")); if (!UI.Tienda.Abierta) yield break;
            yield return Segundos(0.5f); yield return Foto("tienda"); if (!string.IsNullOrEmpty(Yo.Items[2]) && !string.IsNullOrEmpty(Yo.Items[3])) { yield return Toque(Key.Digit1); yield return Segundos(0.4f); yield return Foto("tienda_manos_llenas"); Bien("con las manos llenas no compra", Yo.Compras == antes); yield return Toque(Key.Escape); yield return Segundos(0.8f); string deja = Yo.Items[3]; yield return Toque(Key.Digit4); yield return Toque(Key.G); yield return Segundos(0.3f); Bien("bota " + deja + " con G", string.IsNullOrEmpty(Yo.Items[3])); yield return Usar(i, () => UI.Tienda.Abierta, "abrir la tienda de nuevo"); yield return Segundos(0.4f); }
            yield return Toque(Key.Digit1); yield return Segundos(0.6f); Bien("compró", Yo.Compras > antes); yield return Foto("tienda_comprado"); yield return Toque(Key.R); yield return Segundos(0.3f); yield return Foto("tienda_robar"); yield return Toque(Key.R); yield return Toque(Key.Escape); yield return Segundos(0.8f); Bien("se cierra la tienda", !UI.Tienda.Abierta && !J.Ocupado);
            string cosa = ""; for (int k = 2; k < 4; k++) if (!string.IsNullOrEmpty(Yo.Items[k]) && !Cosas.Personal(Yo.Items[k])) { yield return Toque(Key.Digit1 + k); cosa = Yo.Items[k]; } yield return Segundos(0.3f); if (cosa == "") { Mal("no le quedó nada en las manos"); yield break; } yield return Foto("con_la_compra"); yield return Clic(true); yield return Segundos(0.5f); yield return Foto("usando_" + cosa); bool sigue = false; foreach (string x in Yo.Items) if (x == cosa) sigue = true; Decir("usó " + cosa + (sigue ? " (todavía le queda)" : ""));
        }
        static readonly string[] rivales = { "choro_copec", "ninja_pudahuel", "viejo_120", "funado_cobs", "vieja_en_bata" };
        IEnumerator Pelear()
        {
            V2 yo = Mia.Pos.XZ, f = Mate.Dir(SistemaCamara.Yo.Guinada); List<Npc> malas = new List<Npc>(); for (int i = 0; i < 3; i++) { Npc n = S.CrearNpc(rivales[(Semilla + i) % rivales.Length], P.Mundo.Caminable(yo + f * 6f + f.Derecha * ((i - 1) * 2.2f)), Mate.Rumbo(-f)); if (n != null) malas.Add(n); } Decir("trampa: tres enemigas al frente"); int golpes = Yo.Golpes; float t0 = Time.time; bool f1 = false, f2 = false; int n0 = 0;
            while (Time.time - t0 < 13f)
            {
                Npc cerca = null; float md = 1e9f; foreach (Npc n in malas) if (!n.Borrar && n.EstadoIA != "vencida") { float d = V3.Dist(n.Pos, Mia != null ? Mia.Pos : new V3()); if (d < md) { md = d; cerca = n; } } if (cerca == null || Mia == null) break;
                float falta = Mirar(Mate.Rumbo(cerca.Pos.XZ - Mia.Pos.XZ)); Tener(Key.W, md > 1.5f && falta < 0.8f); izq = md < 2f && ++n0 % 34 < 4; yield return null; if (!f1 && Yo.Golpes > golpes) { f1 = true; yield return Cuadros(3); yield return Foto("empujon"); } if (!f2 && Time.time - t0 > 6f) { f2 = true; yield return Foto("pelea"); }
            }
            Soltar(); Bien("pegó " + (Yo.Golpes - golpes) + " veces", Yo.Golpes > golpes); foreach (Npc n in malas) n.Borrar = true; yield return Segundos(1.5f);
        }
        IEnumerator Poder()
        {
            V2 f = Mate.Dir(SistemaCamara.Yo.Guinada); Npc n = S.CrearNpc(rivales[Semilla % rivales.Length], P.Mundo.Caminable(Mia.Pos.XZ + f * 4f), Mate.Rumbo(-f)); Yo.Recarga = 0f; yield return Segundos(0.3f); yield return Toque(Key.Q); yield return Cuadros(8); yield return Foto("poder_" + Yo.Ficha.PoderId); yield return Segundos(1.4f); yield return Foto("poder_despues"); Bien("gastó el poder", Yo.Recarga > 0f); if (n != null) n.Borrar = true; yield return Segundos(2f);
        }
        IEnumerator Ruedas()
        {
            yield return Toque(Key.C); yield return Segundos(0.3f); Bien("se abre la rueda de frases", UI.Rueda.Abierta); yield return Foto("frases"); yield return Toque(Key.Digit2); yield return Segundos(0.3f); Bien("se cierra la rueda", !UI.Rueda.Abierta); yield return Foto("frase_dicha"); yield return Segundos(1.3f); yield return Toque(Key.B); yield return Segundos(0.3f); yield return Toque(Key.Digit3); yield return Segundos(1.2f); Bien("baila", Mia != null && Mia.Pose == Estado.Bailando); yield return Foto("bailando");
            Tener(Key.W, true); yield return Segundos(0.5f); Soltar(); yield return Toque(Key.Enter); yield return Segundos(0.3f); Bien("Enter abre el chat", Campo.Escribiendo); yield return Foto("chat"); yield return Toque(Key.Escape); yield return Segundos(0.8f); Bien("Esc cierra el chat", !Campo.Escribiendo && !J.Ocupado);
        }
        /// <summary>Trampa: en la pelea se le pudo caer todo.</summary>
        void ConCelular() { if (!Yo.TieneCelular || !Yo.TieneBilletera || !Yo.ConLlaves) { S.RepartirCosas(Yo); Decir("trampa: sus cosas de vuelta"); } Yo.Bateria = Mathf.Max(Yo.Bateria, 60f); }
        IEnumerator Celu()
        {
            ConCelular(); yield return Toque(Key.Tab); yield return Segundos(0.6f); Bien("Tab abre el celular", UI.Celular.Abierta); string[] ap = { "mapa", "uber", "whatsapp", "instagram", "tinder", "grupo" }; for (int i = 0; i < ap.Length; i++) { yield return Toque(Key.Digit1 + i); yield return Segundos(i == 0 ? 3f : 0.8f); yield return Foto("cel_" + ap[i]); }
            yield return Toque(Key.Tab); yield return Segundos(0.8f); Bien("Tab lo guarda", !UI.Celular.Abierta && !J.Ocupado); yield return Toque(Key.M); yield return Segundos(0.4f); Bien("M abre el mapa", UI.Celular.EnMapa); yield return Toque(Key.M); yield return Segundos(0.7f); Bien("M lo cierra", !UI.Celular.Abierta);
            yield return Toque(Key.Escape); yield return Segundos(0.4f); Bien("Esc pausa", UI.Pausa.Abierta && J.EnPausa); yield return Foto("pausa"); float h = P.Run.Hora; yield return Segundos(0.5f); Bien("la pausa detiene la noche", P.Run.Hora == h); yield return Toque(Key.Escape); yield return Segundos(0.7f); Bien("Esc vuelve", !J.EnPausa && !J.Ocupado);
        }
        IEnumerator Suelos()
        {
            cuida = false; S.Tumbar(Yo, null, "se cayó de prueba"); yield return Segundos(1.5f); Bien("queda caído", Mia != null && Mia.Pose == Estado.Caido); yield return Foto("caido"); S.Revivir(Yo, null, 60f); yield return Segundos(1.5f); Bien("se para", Mia.Pose == Estado.DePie); Yo.Sueno = 99.9f; yield return Hasta("cabecea", () => Mia != null && Mia.Pose == Estado.Durmiendo, 8f); yield return Segundos(1.2f); yield return Foto("cabeceando"); S.Despertar(Yo, null); yield return Segundos(1f); Yo.Sueno = 20f; cuida = true; Yo.Curadera = 88f; cuida = false; yield return Segundos(0.6f); yield return Foto("muy_curado"); S.IrseDeWaja(Yo); yield return Segundos(0.7f); yield return Foto("waja"); yield return Segundos(2.5f); Yo.Curadera = 40f; cuida = true;
        }
        IEnumerator Uber()
        {
            ConCelular(); S.DarPlata(Yo, 12); yield return Toque(Key.Tab); yield return Segundos(0.4f); yield return Toque(Key.Digit2); yield return Segundos(0.6f); yield return Foto("uber_pidiendo"); int plata = Yo.Plata; yield return Toque(Key.Enter); yield return Segundos(0.6f); Bien("pagó el Uber", Yo.Plata < plata); yield return Foto("uber_pedido"); yield return Toque(Key.Tab); yield return Segundos(0.6f);
            float t = Time.time + 70f; Interactuable i = null; while (Time.time < t && i == null) { i = Inter("uber", Mia.Pos.XZ); yield return null; } if (i == null) { Mal("el Uber no llegó" + Estado_()); yield break; } yield return Foto("uber_llego"); yield return Usar(i, () => Mia != null && Mia.Pose == Estado.EnAuto, "subirse al Uber", 12f); if (Mia == null || Mia.Pose != Estado.EnAuto) yield break;
            yield return Segundos(2f); yield return Foto("uber_adentro"); float t0 = Time.time; yield return Segundos(9f); yield return Foto("uber_andando"); while (Mia != null && Mia.Pose == Estado.EnAuto && Time.time - t0 < 150f) yield return null; Bien("se bajó del Uber", Mia != null && Mia.Pose != Estado.EnAuto); yield return Segundos(0.8f); yield return Foto("uber_abajo");
        }
        CasaAmigo Alcanzable()
        {
            CasaAmigo mia = P.Mundo.BuscarCasa(Yo.Ficha.Id), r = null; V2 yo = Mia.Pos.XZ; if (mia != null && !mia.Afuera && (!mia.Lejos || V2.Dist(mia.Reja, yo) < 60f)) return mia; float md = 1e9f; foreach (CasaAmigo c in P.Mundo.Casas) if (!c.Lejos && !c.Afuera && V2.Dist(c.Reja, yo) < md) { md = V2.Dist(c.Reja, yo); r = c; } return r;
        }
        IEnumerator Casa()
        {
            CasaAmigo c = Alcanzable(); Decir("va a " + c.Id + ", a " + V2.Dist(c.Reja, Mia.Pos.XZ).ToString("0") + " m"); yield return Ir(() => c.Acceso, 3f, 330f); if (P.Run.Fase != Fase.Run || Yo.Llego) yield break; yield return Segundos(0.5f); yield return Foto("frente_a_la_casa"); Yo.Sueno = Mathf.Max(Yo.Sueno, 45f); Interactuable reja = Inter("reja", c.Reja, c.Id);
            for (int v = 0; v < 6 && !P.Mundo.RejaAbierta(c.Indice); v++)
            {
                yield return Usar(reja, () => UI.Mini.Abierta || P.Mundo.RejaAbierta(c.Indice), "tocar la reja", 10f); yield return Segundos(0.5f); if (v == 0) yield return Foto("reja"); float t = Time.time + 25f; int esp = 0; while (UI.Mini.Abierta && Time.time < t) { if (esp > 0) esp--; else if (UI.Mini.EnVerde) { yield return Toque(Key.Space); esp = 8; } yield return null; } yield return Segundos(1f);
            }
            Bien("abrió la reja", P.Mundo.RejaAbierta(c.Indice)); yield return Foto("reja_abierta"); Interactuable p = Inter("puerta", c.Entrada, c.Id); yield return Usar(p, () => Yo.Llego, "acostarse", 8f); if (!Yo.Llego) { Decir("trampa: a la puerta"); S.Mandar(Yo, c.Entrada); yield return Segundos(0.5f); yield return Usar(p, () => Yo.Llego, "acostarse a la segunda", 8f); }
        }
        IEnumerator Fin()
        {
            yield return Segundos(1.2f); yield return Foto("buenas_noches"); yield return Hasta("el diario", () => P != null && P.Run.Fase == Fase.Final, 20f); yield return Segundos(1f); yield return Foto("final_entrando"); yield return Segundos(3.5f); yield return Foto("final"); Bien("la noche quedó en el diario", P.Run.Titular != ""); Decir("titular: " + P.Run.Titular + "; donde: " + (UI.Jugador(P.MiSlot) != null ? UI.Jugador(P.MiSlot).Donde : "?"));
        }
        IEnumerator Vuelta()
        {
            yield return Apretar("Volver al lobby"); yield return Hasta("el lobby", () => P.Run.Fase == Fase.Lobby, 6f); yield return Segundos(2.5f); yield return Foto("lobby_otra_vez"); yield return Apretar("¡Partir!"); yield return Hasta("otra noche", () => P.Run.Fase == Fase.Run && Mia != null, 20f); yield return Segundos(2f); yield return Foto("otra_noche"); yield return Toque(Key.Escape); yield return Segundos(0.4f); yield return Apretar("Salir al menú"); yield return Segundos(3f); Bien("de vuelta en el menú", P == null && UI.Menu.Abierta && !J.EnPausa); yield return Foto("menu_otra_vez");
        }

        // ---------- la noche nueva: disco, salida, calle, locales y amanecer ----------
        IEnumerator Voltear(float rumbo, float seg) { float t = Time.time + seg; while (Time.time < t) { Mirar(rumbo); yield return null; } mirada = Vector2.zero; }
        IEnumerator Disco(string ficha)
        {
            yield return AlLobby(ficha); yield return Segundos(1.5f); yield return Foto("elegir"); P.Mensaje("caer"); yield return Hasta("cae a la disco", () => Mia != null, 10f); yield return Segundos(2.5f); yield return Foto("disco"); Decir("disco en " + Mia.Pos);
            V2 de = Mia.Pos.XZ; Tener(Key.W, true); yield return Segundos(1.6f); Soltar(); Bien("camina en la disco " + V2.Dist(de, Mia.Pos.XZ).ToString("0.0") + " m", V2.Dist(de, Mia.Pos.XZ) > 0.8f); yield return Segundos(0.5f); yield return Foto("disco_caminando"); yield return Voltear(SistemaCamara.Yo.Guinada + 2.4f, 1.2f); yield return Foto("disco_otro_lado"); P.Mensaje("baile", 1); yield return Segundos(1.2f); yield return Foto("disco_bailando");
        }
        IEnumerator Entero()
        {
            string ficha = Var("CANDE_FICHA", "pepo"); yield return EsperarMenu(); yield return Foto("menu"); yield return Paso("disco", Disco(ficha), 90f); Tramo("disco");
            P.Mensaje("listo", 1); yield return Hasta("la salida", () => P.Run.Fase == Fase.Intro, 12f); for (int i = 0; i < 5; i++) { yield return Segundos(2f); yield return Foto("salida_" + i); if (P.Run.Fase == Fase.Run) break; } yield return Hasta("la calle", () => P.Run.Fase == Fase.Run && Mia != null, 30f); yield return Segundos(1.5f); yield return Foto("afuera"); cuida = true; Tramo("salida");
            yield return Segundos(6f); yield return Foto("afuera_plan"); yield return Paso("caminar y correr", Caminar(), 60f); yield return Paso("celular", Celu(), 60f); Tramo("calle");
            yield return Paso("tour", Recorre(), 200f); Tramo("tour"); sinJefa = true; yield return Paso("a la casa", Casa(), 420f); sinJefa = cuida = false; Tramo("a la casa"); yield return Paso("amanecer", Fin(), 60f); yield return Segundos(6f); yield return Foto("amanecer_2"); yield return Segundos(6f); yield return Foto("amanecer_3"); Tramo("amanecer"); P.Mensaje("lobby"); yield return Hasta("de vuelta a la disco", () => P != null && P.Run.Fase == Fase.Lobby, 10f); yield return Segundos(2.5f); yield return Foto("lobby_otra_vez");
        }
        /// <summary>Cuánto se demora en preparar cada amanecer aquí adentro (segundos de verdad) y cómo se ve.</summary>
        IEnumerator Amaneceres()
        {
            yield return EsperarMenu(); yield return Apretar("Jugar solo"); yield return Hasta("la sala", () => P != null && P.Conectada && P.Run.Fase == Fase.Lobby, 60f); yield return Segundos(1f); string[][] q = { new[] { "mi_casa", "pepo", "pepo" }, new[] { "copec", "", "tala" }, new[] { "preso", "", "lillo" }, new[] { "calle", "", "ian" }, new[] { "casabdo", "abdo", "abdo" }, new[] { "vieja", "", "prato" } };
            foreach (string[] x in q)
            {
                SistemaAmanecer a = SistemaAmanecer.Yo; float t0 = Time.realtimeSinceStartup; bool fin = false; a.AlTerminar = () => fin = true; bool salio = false; a.Sonar = s => { salio = true; Decir("amanecer " + x[0] + " listo en " + (Time.realtimeSinceStartup - t0).ToString("0.00") + " s de verdad"); };
                a.Mostrar(x[0], x[1], new[] { J.Fichas.Jugable(x[2]).Indice }); float g = Time.realtimeSinceStartup; while (!salio && !fin && Time.realtimeSinceStartup - g < 40f) yield return null; if (!salio) { Mal("no salió el amanecer " + x[0]); continue; } yield return Segundos(3f); yield return Foto("amanecer_" + x[0]); a.Cerrar(); yield return Segundos(0.5f);
            }
        }
        /// <summary>Se muere, queda de fantasma, vuela a la altura de la gente hacia el McDo y lo tiene que ver por dentro; después sale por el techo.</summary>
        IEnumerator Fantasma()
        {
            yield return Directo(Var("CANDE_FICHA", "lillo")); MundoConInteriores w = P.Mundo as MundoConInteriores; LocalInterior l = w != null ? (w.Local("mcdonalds") ?? w.Locales[0]) : null; if (l == null) { Mal("no hay locales"); yield break; }
            S.Termino = () => false; Decir("trampa: la noche sigue aunque yo me muera (solo hay fantasma si quedan otros jugadores)"); S.Matar(Yo, null, "prueba"); yield return Hasta("anda de fantasma", () => Mia != null && Mia.Es(Marca.Fantasma), 8f); yield return Segundos(1.5f); yield return Foto("fantasma_calle");
            Monito f = S.MonitoDe(P.MiSlot); V2 de = l.Afuera + Mate.Dir(l.RumboAfuera) * 6f; f.Mov.Pos = de.Con(P.Mundo.Suelo(de.X, de.Z, 0.5f) + 1.4f); yield return Hasta("termina la votación de a dónde ir", () => !J.Ocupado, 30f); f.Mov.Pos = de.Con(P.Mundo.Suelo(de.X, de.Z, 0.5f) + 1.4f); yield return Segundos(0.8f); yield return Foto("fantasma_frente_al_local");
            float t = Time.time + 12f, tLog = 0f; Decir("local " + l.Id + " centro " + l.Centro + " planta " + l.Plano.MedioX + "x" + l.Plano.MedioZ + " fantasma en " + f.Mov.Pos); while (Time.time < t && w.En(Mia.Pos) == null) { Mirar(Mate.Rumbo(l.Centro - Mia.Pos.XZ)); Tener(Key.W, true); if (Time.time > tLog) { tLog = Time.time + 1f; Decir("vuela: vista " + Mia.Pos + " sala " + f.Mov.Pos + " mover " + f.Ent.Mover + " ocupado " + J.Ocupado + " maneja " + SistemaEntrada.Yo.Jugando); } yield return null; } Soltar(); Bien("el fantasma entra al local atravesando la pared", w.En(Mia.Pos) == l); yield return Segundos(1.5f); yield return Foto("fantasma_adentro"); yield return Voltear(SistemaCamara.Yo.Guinada + 2.6f, 1.5f); yield return Foto("fantasma_adentro_2");
            Tener(Key.Space, true); t = Time.time + 6f; while (Time.time < t && w.En(Mia.Pos) != null) yield return null; Soltar(); Bien("sube y sale por el techo", w.En(Mia.Pos) == null); yield return Segundos(1f); yield return Foto("fantasma_salio");
        }
        IEnumerator Tour() { yield return Directo(Var("CANDE_FICHA", "lillo")); cuida = true; yield return Recorre(); }
        /// <summary>Trampa: aparece en la puerta de cada lugar grande, mira para adentro, entra y saca fotos.</summary>
        IEnumerator Recorre()
        {
            HashSet<string> ya = new HashSet<string>(); foreach (Lugar l in P.Mundo.Lugares)
            {
                string c = l.Id; if (!(c.StartsWith("mcdo") || c.StartsWith("copec") || c.StartsWith("liquidos") || c.StartsWith("plaza") || c.StartsWith("cda") || c.StartsWith("clinica") || c.StartsWith("candelaria"))) continue; string g = c.Split('_')[0]; if (!ya.Add(g)) continue;
                V2 f = Mate.Dir(l.RumboEntrada); S.Mandar(Yo, P.Mundo.Caminable(l.Entrada + f * 5f)); yield return Segundos(0.6f); yield return Voltear(Mate.Rumbo(f * -1f), 1.4f); yield return Foto("lugar_" + c); Decir("lugar " + c + " " + l.Nombre);
                Tener(Key.W, true); yield return Segundos(2.6f); Soltar(); yield return Segundos(0.6f); yield return Foto("lugar_" + c + "_adentro");
            }
        }

        // ---------- minijuegos ----------
        static readonly string[] juegos =
        {
            "cornetes|¡CORNETES!|A y D esquivan, S se agacha, Espacio pega|choro_copec;6;1", "mods|Instalando Pata de fibra|Espacio justo en el 100%|pata_de_fibra;3;3", "banquita|La banquita de Abdo|Espacio de a poquito, sin pelar el ojo|15;1", "beerpong|Beerpong|Apunta, mantén Espacio y suelta|6;4;2;anfitrion_after", "baile|La pista|Flechas al ritmo|cumbia;24;t", "scrum|Scrum contra el COBS|A y D alternadas, sin patinar. Espacio aguanta|1.50;del_cobs",
            "fondo_blanco|Fondo blanco|Mantén Espacio para empinar, suelta para bajar|10.0;del_cobs", "mano|Hacer mano|Mantén Espacio cuando no mire. Después copia el saludo|segurito;3", "derecho|Camine derechito|A y D para no salirte|10;3;pacos;1.0", "timbre|El que toca el timbre pierde|Aleja el dedo con el mouse o WASD|15;0;Lillo", "preguntas|¿Don Erminio?|Contesta con A, S o D|4;0;/¿Cuántos nietos tiene, don Erminio?;*;Siete;Ninguno que llame;Perdí la cuenta/¿Y la rodilla?;2;¿Qué rodilla?;Ahí, con el frío;Tengo un after/¿Se tomó los remedios?;1;Con agüita;Con piscola;Setenta treinta/¿Cuántos nietos me dijo?;=1;Perdí la cuenta;Siete;Ninguno que llame", "empanadas|Las empanadas de Bils|Palmada a las manos, menos a la de la señora|10;22;beals"
        };
        IEnumerator Juego_(string txt)
        {
            string tipo = txt.Substring(0, txt.IndexOf('|')); bool contesto = false; Action<int, MensajeCliente> oye = (s, m) => { if (m.Tipo == "mini" && m.Txt == tipo) contesto = true; }; S.AlMensaje += oye; S.Emitir(new Evento { Tipo = TipoEvento.Mini, Txt = txt, A = 1, N = 0.4f, B = Semilla, Para = P.MiSlot }); yield return Cuadros(4); Bien("se abre " + tipo, SistemaMinis.Yo.Abierto == tipo && J.Ocupado);
            float t0 = Time.time; bool a = false, b = false; int n = 0; Key[] k = { Key.A, Key.Space, Key.D, Key.Space, Key.S, Key.W }; while (!contesto && Time.time - t0 < 45f) { n++; if (n % 14 == 0) { foreach (Key q in k) abajo.Remove(q); abajo.Add(k[n / 14 % k.Length]); } mirada = new Vector2(Mathf.Sin(n * 0.21f) * 5f, Mathf.Cos(n * 0.17f) * 4f); yield return null; if (!a && Time.time - t0 > 0.8f) { a = true; yield return Foto("mini_" + tipo + "_titulo"); } if (!b && Time.time - t0 > 4.5f) { b = true; yield return Foto("mini_" + tipo); } }
            Soltar(); S.AlMensaje -= oye; Bien(tipo + " contesta", contesto); S.Emitir(new Evento { Tipo = TipoEvento.MiniFin, Txt = tipo, N = 0.5f, A = 1, Para = P.MiSlot }); yield return Segundos(3f); Bien("se cierra " + tipo, SistemaMinis.Yo.Abierto == "" && !J.Ocupado);
        }
        IEnumerator Juegos(int cuantos) { for (int i = 0; i < cuantos; i++) yield return Juego_(juegos[(Semilla + i * 5) % juegos.Length]); }
        IEnumerator Minis() { yield return Directo("pablo"); cuida = true; foreach (string s in juegos) yield return Paso(s.Substring(0, s.IndexOf('|')), Juego_(s), 70f); }

        // ---------- los 24 poderes ----------
        IEnumerator Poderes()
        {
            yield return Directo("pepo"); cuida = true; Lugar c = P.Mundo.BuscarLugar("candelaria"); V2 f = Mate.Dir(c.RumboEntrada), aqui = P.Mundo.Caminable(c.Entrada + f * 8f); float r = c.RumboEntrada + 2.7f;
            foreach (FichaJugable x in J.Fichas.Jugables)
            {
                foreach (Npc n in S.Npcs) n.Borrar = true; Yo.Ficha = x; Yo.Mov.Estado = Estado.DePie; Yo.Efectos.Clear(); S.Mandar(Yo, aqui); for (int i = 0; i < 24; i++) { Mirar(r, 0.2f); yield return null; } V2 d = Mate.Dir(r); Npc a = S.CrearNpc("ninja_pudahuel", P.Mundo.Caminable(aqui + d * 4f + d.Derecha * 1.5f), r + 3f), b = S.CrearNpc("viejo_120", P.Mundo.Caminable(aqui + d * 5f - d.Derecha * 1.5f), r + 3f); yield return Segundos(0.5f); Yo.Recarga = 0f; yield return Toque(Key.Q);
                yield return Cuadros(12); yield return Foto("poder_" + x.Id + "_" + x.PoderId); yield return Segundos(1.6f); yield return Foto("poder_" + x.Id + "_2"); Decir(x.Id + " " + x.PoderId + ": recarga " + Yo.Recarga.ToString("0")); a.Borrar = b.Borrar = true; foreach (Objeto o in S.Objetos) if (o.Dueno == Yo.Id || V3.Dist(o.Pos, Yo.Pos) < 15f) o.Borrar = true; yield return Segundos(2.2f);
            }
            Tramo("poderes");
        }

        // ---------- recorrer el pueblo ----------
        /// <summary>Trampa: aparece ahí mirando hacia allá, y espera que el pueblo se acomode.</summary>
        IEnumerator Pararse(V2 donde, float rumbo, float cabeceo = 0.05f) { if (Yo.Mov.Estado != Estado.DePie) Yo.Mov.Estado = Estado.DePie; S.Mandar(Yo, donde); for (int i = 0; i < 34; i++) { Yo.Rumbo = Yo.Mov.Rumbo = rumbo; Mirar(rumbo, cabeceo); yield return null; } }
        IEnumerator Lugares()
        {
            yield return Directo("pepo"); cuida = true; string solo = Var("CANDE_LUGAR", "");
            foreach (Lugar l in P.Mundo.Lugares) { if (solo != "" && !solo.Contains(l.Id)) continue; float r = l.RumboEntrada, lejos = Mathf.Clamp(Mathf.Max(l.Tam.X, l.Tam.Z) * 0.35f, 7f, 15f); yield return Pararse(l.Entrada + Mate.Dir(r) * lejos, r + Mate.PI); yield return Foto("lugar_" + l.Id); } Tramo("lugares");
            foreach (CasaAmigo c in P.Mundo.Casas) { if (c.Afuera || solo != "" && !solo.Contains(c.Id)) continue; yield return Pararse(c.Acceso + (c.Acceso - c.Entrada).Normal * 4f, Mate.Rumbo(c.Entrada - c.Acceso)); yield return Foto(c.Id); } Tramo("casas");
        }
        IEnumerator Gente()
        {
            yield return Directo("prato"); cuida = true; Lugar c = P.Mundo.BuscarLugar("candelaria"); float r = c.RumboEntrada + Mate.PI, k = 0f; V2 aqui = c.Entrada + Mate.Dir(c.RumboEntrada) * 11f, d = Mate.Dir(r); List<Npc> hay = new List<Npc>(); IList<FichaNpc> l = J.Fichas.Npcs;
            for (int i = 0; i < l.Count; i += 4)
            {
                yield return Pararse(aqui, r); for (int j = i; j < i + 4 && j < l.Count; j++) { Npc n = S.CrearNpc(l[j].Id, P.Mundo.Caminable(aqui + d * 4.5f + d.Derecha * ((j - i - 1.5f) * 1.7f)), r + Mate.PI); if (n != null) { n.Poner("quieto", 20f); n.Poner("aturdido", 6f); hay.Add(n); } } yield return Segundos(0.7f); string s = ""; for (int j = i; j < i + 4 && j < l.Count; j++) s += (s == "" ? "" : "-") + l[j].Id; yield return Foto("gente_" + s); foreach (Npc n in hay) n.Borrar = true; hay.Clear(); k++;
            }
            yield return Wajear(aqui, r, d);
            Tramo("gente");
        }
        /// <summary>Waja a propósito (X) con la cajera mirando: de pie, con charco, la tecla en la HUD y la cajera con la escoba.</summary>
        IEnumerator Wajear(V2 aqui, float r, V2 d)
        {
            yield return Pararse(aqui, r); Npc t = S.CrearNpc("cajera_mcdo", P.Mundo.Caminable(aqui + d * 4f), r + Mate.PI); Yo.Curadera = 95f; yield return Segundos(1f); yield return Foto("waja_antes"); int w = Yo.Wajas, b = Yo.Botadas;
            yield return Toque(Key.X); yield return Cuadros(12); yield return Foto("waja"); Bien("waja de pie con X", Yo.Wajas == w + 1 && Yo.Botadas == b); Bien("la cajera queda con la escoba", t == null || S.NoAtiende(Yo, t)); if (t != null) t.Borrar = true; yield return Segundos(1f);
        }
        /// <summary>Cada tipo de auto de frente, de lado y de espaldas, con los focos prendidos.</summary>
        IEnumerator Autos()
        {
            yield return Directo("pepo"); cuida = true; Lugar c = P.Mundo.BuscarLugar("candelaria"); float r = c.RumboEntrada + 1.2f; V2 aqui = c.Entrada + Mate.Dir(c.RumboEntrada) * 9f, d = Mate.Dir(r); TipoAuto[] t = { TipoAuto.Uber, TipoAuto.Impreza, TipoAuto.Paco, TipoAuto.RiveMods, TipoAuto.Transito };
            foreach (TipoAuto x in t) for (int k = 0; k < 3; k++) { yield return Pararse(aqui, r); Auto a = S.CrearAuto(x, aqui + d * 8f + d.Derecha * 1.5f, r + Mate.PI * (1f - k * 0.5f)); yield return Segundos(1f); yield return Foto("auto_" + x + "_" + (k == 0 ? "frente" : k == 1 ? "lado" : "espalda")); a.Borrar = true; yield return Segundos(0.2f); }
        }
        IEnumerator Clima()
        {
            yield return Directo("ian"); cuida = true; Lugar c = P.Mundo.BuscarLugar("mcdonalds") ?? P.Mundo.Lugares[1]; V2 aqui = c.Entrada + Mate.Dir(c.RumboEntrada) * 12f; float r = c.RumboEntrada + 2.2f; Modificador[] m = { Modificador.Nada, Modificador.Lluvia, Modificador.Niebla, Modificador.CorteDeLuz, Modificador.Lluvia | Modificador.CorteDeLuz };
            foreach (Modificador x in m) { S.Run.Mods = x; yield return Pararse(aqui, r); yield return Segundos(6f); yield return Foto("clima_" + x.ToString().Replace(", ", "_")); }
            S.Run.Mods = Modificador.Nada; foreach (float h in new[] { 5.6f, 6.4f, 6.8f, 7.05f, 7.6f }) { S.Run.Hora = h; Yo.Sueno = 10f; yield return Pararse(aqui, r); yield return Segundos(4f); yield return Foto("hora_" + h.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); } S.Run.Hora = 4.2f; yield return Segundos(3f); yield return Pararse(aqui, r, -0.9f); yield return Foto("cielo"); Tramo("clima");
        }

        // ---------- anfitrión e invitado en el mismo proceso ----------
        /// <summary>Salas por TransporteMemoria con una red regular: 60 ms de ida, algo de pérdida y desorden.</summary>
        sealed class OnlinePrueba : IOnline
        {
            public TransporteMemoria Red; public PartidaLocal Fondo; public string Problema { get { return ""; } } public string Codigo { get { return "PRUEBA"; } }
            public OnlinePrueba() { Nueva(); } public void Nueva() { Red = new TransporteMemoria(7) { Latencia = 0.06f, Variacion = 0.02f, Perdida = 0.02f, Desorden = 0.02f }; }
            public Task<ITransporteServidor> CrearSala(int cupos) { Nueva(); return Task.FromResult<ITransporteServidor>(Red); } public Task<ITransporteServidor> CrearLan() { return CrearSala(8); } public Task<ITransporteCliente> Entrar(string c) { return Task.FromResult(Red.NuevoCliente()); } public void Salir() { }
        }
        // ---------- salas de verdad, por internet ----------
        /// <summary>Crea una sala con código en Unity Cloud, deja el código en CANDE_CODIGO (archivo) y espera a que entre alguien.</summary>
        IEnumerator Internet()
        {
            Time.captureDeltaTime = 0f; yield return EsperarMenu(); yield return Apretar("Crear sala"); float t = Time.realtimeSinceStartup + 60f; while ((P == null || P.Run == null || P.Run.Codigo == "") && (J.Aviso == "" || J.Aviso.EndsWith("…")) && Time.realtimeSinceStartup < t) yield return null; string c = P != null && P.Run != null ? P.Run.Codigo : ""; Bien("sala por internet, código \"" + c + "\" " + J.Aviso, c.Length >= 5 && c.IndexOf('.') < 0); if (c == "") yield break;
            yield return Segundos(1f); yield return Foto("sala_internet"); string f = Var("CANDE_CODIGO", ""); if (f == "") yield break; System.IO.File.WriteAllText(f, c); t = Time.realtimeSinceStartup + 90f; while (P != null && P.Run.Jugadores.Count < 2 && Time.realtimeSinceStartup < t) yield return null; Bien("entró un amigo por internet", P != null && P.Run.Jugadores.Count == 2); t = Time.realtimeSinceStartup + 12f; while (Time.realtimeSinceStartup < t) yield return null; yield return Foto("sala_internet_dos"); J.CerrarPartida(); t = Time.realtimeSinceStartup + 4f; while (Time.realtimeSinceStartup < t) yield return null;
        }
        /// <summary>Entra con el código que dejó el otro en el archivo CANDE_CODIGO.</summary>
        IEnumerator Unirse()
        {
            Time.captureDeltaTime = 0f; yield return EsperarMenu(); string f = Var("CANDE_CODIGO", ""), c = ""; float t = Time.realtimeSinceStartup + 90f; while (c == "" && Time.realtimeSinceStartup < t) { if (System.IO.File.Exists(f)) c = System.IO.File.ReadAllText(f).Trim(); yield return null; } if (c == "") { Mal("no apareció el código"); yield break; }
            yield return Apretar("Entrar con código"); foreach (UnityEngine.UIElements.VisualElement r in Raices()) foreach (Campo x in UnityEngine.UIElements.UQueryExtensions.Query<Campo>(r).ToList()) if (x.ClassListContains("menu-cod")) x.value = c; yield return Apretar("Entrar"); t = Time.realtimeSinceStartup + 60f; while ((P == null || !P.Conectada || P.Run.Jugadores.Count < 2) && (J.Aviso == "" || J.Aviso.EndsWith("…")) && Time.realtimeSinceStartup < t) yield return null; Bien("entró con el código " + c + " " + J.Aviso, P != null && P.Conectada && P.Run.Jugadores.Count == 2); yield return Segundos(2f); yield return Foto("adentro_con_codigo"); t = Time.realtimeSinceStartup + 5f; while (Time.realtimeSinceStartup < t) yield return null;
        }
        IEnumerator Red()
        {
            yield return EsperarMenu(); OnlinePrueba o = new OnlinePrueba(); J.CambiarOnline(o); yield return Apretar("Crear sala"); yield return Hasta("la sala", () => P != null && P.Conectada && P.Run.Codigo == "PRUEBA", 30f); yield return Segundos(1f); IPartida otro = Arranque.Invitado(J.Fichas, J.Opciones, o.Red.NuevoCliente()); bool vive = true; V2 va = new V2(); StartCoroutine(Mover(() => { o.Red.Avanzar(Time.deltaTime); if (vive) Paso_(otro, va); }, () => vive));
            yield return Hasta("entra el invitado", () => otro.Conectada && P.Run.Jugadores.Count == 2, 10f); otro.Mensaje("elegir", 0, 0f, "abdo"); yield return Segundos(1f); P.Mensaje("elegir", 0, 0f, "pepo"); otro.Mensaje("listo", 1); yield return Segundos(1f); yield return Foto("sala_dos"); P.Mensaje("empezar", Semilla); yield return Hasta("la calle", () => P.Run.Fase == Fase.Run && Mia != null, 20f); cuida = true; yield return Hasta("el invitado tiene cuerpo", () => otro.Mia != null && otro.Run.Fase == Fase.Run, 6f);
            Lugar c = P.Mundo.BuscarLugar("candelaria"); V2 f = Mate.Dir(c.RumboEntrada); va = f; V3 de = otro.Mia.Pos; yield return Segundos(2.2f); va = new V2(); yield return Segundos(0.6f); EntidadVista visto = P.Buscar(otro.Mia.Id); Bien("el invitado caminó " + V3.Dist(de, otro.Mia.Pos).ToString("0.0") + " m", V3.Dist(de, otro.Mia.Pos) > 3f); Bien("los dos lo ven en el mismo lugar" + (visto != null ? " (" + V3.Dist(visto.Pos, otro.Mia.Pos).ToString("0.00") + " m)" : ""), visto != null && V3.Dist(visto.Pos, otro.Mia.Pos) < 0.8f);
            yield return Ir(() => otro.Mia.Pos.XZ + f * 3f, 1.2f, 15f); for (int i = 0; i < 30; i++) { Mirar(Mate.Rumbo(otro.Mia.Pos.XZ - Mia.Pos.XZ), 0.1f); yield return null; } otro.Mensaje("frase", 1); yield return Segundos(0.5f); yield return Foto("anfitrion_ve_al_invitado"); Tramo("anfitrión"); vive = false; otro.Cerrar(); yield return Segundos(1f); yield return Toque(Key.Escape); yield return Segundos(0.4f); yield return Apretar("Salir al menú"); yield return Segundos(2f);

            // ahora al revés: la pantalla es la del invitado y la sala corre por detrás
            cuida = false; o.Nueva(); Task<IMundo> m = Arranque.AdelantarMundo(); yield return Hasta("otro pueblo", () => m.IsCompleted, 60f); PartidaLocal fondo = new PartidaLocal(Arranque.NuevaSala(J.Fichas, Arranque.CargarMundo()), "Anfitrión", "ian", o.Red, "PRUEBA"); bool anda = true; V2 fv = new V2(); StartCoroutine(Mover(() => { o.Red.Avanzar(Time.deltaTime); Paso_(fondo, fv); }, () => anda)); m = Arranque.AdelantarMundo(); yield return Hasta("mi pueblo", () => m.IsCompleted, 60f);
            yield return Apretar("Entrar con código"); foreach (UnityEngine.UIElements.VisualElement r in Raices()) foreach (Campo x in UnityEngine.UIElements.UQueryExtensions.Query<Campo>(r).ToList()) if (x.ClassListContains("menu-cod")) x.value = "PRUEBA"; yield return Apretar("Entrar"); yield return Hasta("entro a la sala", () => P != null && P.Conectada && P.Run.Jugadores.Count == 2, 20f); yield return Segundos(1.5f); yield return Apretar("Pablo"); yield return Segundos(0.5f); yield return Apretar("Estoy listo"); yield return Segundos(1f); yield return Foto("lobby_de_invitado"); fondo.Mensaje("empezar", Semilla); yield return Hasta("la calle de invitado", () => P.Run.Fase == Fase.Run && Mia != null, 20f);
            Lugar d = P.Mundo.BuscarLugar("liquidos") ?? c; de = Mia.Pos; float peor = 0f; IEnumerator q = Ir(() => d.Entrada, 3f, 40f); V3 antes = Mia.Pos; while (q.MoveNext()) { yield return null; if (Mia != null) { float s = V3.Dist(Mia.Pos, antes); if (s > peor) peor = s; antes = Mia.Pos; } } Bien("de invitado camina " + V3.Dist(de, Mia.Pos).ToString("0") + " m, salto mayor por cuadro " + peor.ToString("0.00") + " m", V3.Dist(de, Mia.Pos) > 5f && peor < 1.2f); Monito enSala = fondo.Sala.MonitoDe(P.MiSlot); Bien("la sala lo tiene en el mismo lugar" + (enSala != null ? " (" + V3.Dist(enSala.Pos, Mia.Pos).ToString("0.00") + " m)" : ""), enSala != null && V3.Dist(enSala.Pos, Mia.Pos) < 1.2f); yield return Foto("invitado_en_la_calle"); Tramo("invitado");
            anda = false; fondo.Cerrar(); o.Red.Avanzar(1f); yield return Segundos(2f); Bien("si el anfitrión se va, vuelve al menú con aviso: \"" + J.Aviso + "\"", P == null && UI.Menu.Abierta && J.Aviso != ""); yield return Foto("menu_se_corto");
        }
        static void Paso_(IPartida p, V2 va) { p.Actualizar(Mathf.Min(Time.deltaTime, 0.1f), new Entrada { Mover = va, Rumbo = Mate.Rumbo(va), Casilla = 3 }); Evento e; while (p.SacarEvento(out e)) { } }
        static IEnumerator Mover(Action que, Func<bool> sigue) { while (sigue()) { que(); yield return null; } }
    }
}
#endif
