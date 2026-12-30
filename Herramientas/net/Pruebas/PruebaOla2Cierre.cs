using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Lo que encontró la revisión de la ola 2, cada cosa con su prueba.</summary>
    static partial class PruebaOla2
    {
        /// <summary>Lo que muestra la pantalla: el primero de la lista es lo que va ganando.</summary>
        static string Primero(Mesa t) { Evento e = t.E.FindLast(x => x.Tipo == TipoEvento.Votos); string s = e.Txt ?? ""; int i = s.IndexOf('='), f = s.IndexOf(';'); return i < 0 ? "" : s.Substring(i + 1, (f < 0 ? s.Length : f) - i - 1); }
        static List<Evento> Desde(Mesa t, int k) { return t.E.GetRange(k, t.E.Count - k); }

        [Prueba] static void LaPantallaAnunciaElMismoPlanQueLaSala()
        {
            Mesa t = new Mesa("lillo,pablo"); t.Correr(0.5f); t.Msj(0, "votar", "lugar:mcdonalds"); t.Msj(1, "votar", "casa:abdo"); t.Msj(0, "votar", "lugar:cerro"); t.Correr(4f); Ver.Si(t.Plan.Plan == "casa:abdo" && Primero(t) == "casa:abdo", "empate con cambio de voto: " + t.Plan.Plan + " / " + Primero(t));
            for (int s = 1; s <= 120; s++)
            {
                Mesa q = new Mesa(s % 3 == 0 ? "lillo" : "lillo,pablo", s, true); q.Correr(3f); q.Msj(0, "votar", s % 2 == 0 ? "lugar:mcdonalds" : "casa:abdo"); q.Correr(1f); if (s % 3 != 0) q.Msj(1, "votar", "lugar:cerro"); q.Correr(14f); Ver.Si(Primero(q) == q.Plan.Plan, "semilla " + s + ": sala " + q.Plan.Plan + ", pantalla " + Primero(q));
                q.Correr(30f); q.Msj(0, "votar", "lugar:farmacia"); q.Correr(13f); Ver.Si(Primero(q) == q.Plan.Plan, "segunda votación, semilla " + s + ": sala " + q.Plan.Plan + ", pantalla " + Primero(q));
            }
        }
        [Prueba] static void ElQueSeVaSeLlevaSuVotoYSuPunto()
        {
            Mesa t = new Mesa("lillo,pablo"); t.Correr(0.5f); t.Msj(1, "votar", "casa:abdo"); t.Correr(0.2f); t.S.Salir(1); t.Msj(0, "votar", "lugar:mcdonalds"); t.Correr(3f); Ver.Si(t.Plan.Plan == "lugar:mcdonalds", "queda lo que votó el que sigue: " + t.Plan.Plan);
            Mesa n = new Mesa("lillo,pablo,abdo", 7, true); n.Correr(0.5f); n.Msj(2, "votar", "casa:abdo"); n.Correr(0.2f); n.S.Salir(2); int s = n.S.Entrar("Nuevo"); Ver.Si(s == 2, "entra en el mismo puesto"); n.Correr(1.2f); Ver.Si(!n.E.FindLast(x => x.Tipo == TipoEvento.Votos).Txt.Contains("2="), "el nuevo no hereda el voto"); n.Msj(0, "votar", "lugar:mcdonalds"); n.Msj(1, "votar", "lugar:mcdonalds"); n.Correr(1f); Ver.Si(n.Plan.Queda > 3f, "lo esperan: " + n.Plan.Queda); n.Msj(2, "votar", "lugar:mcdonalds"); n.Correr(0.2f); Ver.Si(n.Plan.Queda < 3f, "votó el que faltaba");
            Mesa u = new Mesa("lillo,pablo"); u.Correr(0.5f); u.Msj(0, "votar", "casa:abdo"); u.Correr(0.2f); u.S.Salir(1); u.Correr(0.6f); Ver.Si(u.Plan.Queda < 3f, "se fue el único que faltaba: cierra antes " + u.Plan.Queda);
            Mesa w = new Mesa("lillo,pablo,abdo", 7, true); w.Correr(16f); w.Msj(2, "punto", "|-80|85"); w.Correr(0.3f); w.S.Salir(2); w.S.Entrar("Nuevo"); int k = w.E.Count; w.Correr(0.3f); Ver.Si(Desde(w, k).Exists(e => e.Tipo == TipoEvento.Punto && e.A == 2 && e.B == 0) && !Desde(w, k).Exists(e => e.Tipo == TipoEvento.Punto && e.A == 2 && e.B == 1), "tampoco hereda el punto");
        }
        [Prueba] static void UnoSoloNoBotaElPlanDeTodos()
        {
            Mesa t = new Mesa("lillo,pablo,maluk,kevin"); t.Correr(0.5f); for (int i = 0; i < 4; i++) t.Msj(i, "votar", "casa:abdo"); t.Correr(45f); Ver.Si(t.Plan.Plan == "casa:abdo", "el plan de los cuatro"); t.Msj(3, "votar", "lugar:mcdonalds"); t.Correr(13f); Ver.Si(t.Plan.Plan == "casa:abdo" && t.Toast("Sigue el plan"), "nadie contestó: sigue el plan " + t.Plan.Plan);
            int v = t.Plan.Votaciones; t.Correr(60f, () => { if (t.S.Tick % 30 == 0) t.Msj(3, "votar", "lugar:mcdonalds"); }); Ver.Si(t.Plan.Votaciones == v, "no puede insistir altiro"); t.Msj(2, "votar", "lugar:mcdonalds"); Ver.Si(t.Plan.Votaciones == v + 1, "otro sí puede proponer"); t.Msj(3, "votar", "lugar:mcdonalds"); t.Msj(1, "votar", "lugar:mcdonalds"); t.Correr(13f); Ver.Si(t.Plan.Plan == "lugar:mcdonalds", "si la mayoría quiere, cambia: " + t.Plan.Plan);
            Mesa s = new Mesa("lillo"); s.Correr(1f); s.Msj(0, "votar", "casa:abdo"); s.Correr(45f); s.Msj(0, "votar", "lugar:mcdonalds"); s.Correr(3f); Ver.Si(s.Plan.Plan == "lugar:mcdonalds", "jugando solo cambia cuando quiere"); s.Correr(41f); s.Msj(0, "votar", "casa:abdo"); s.Correr(3f); Ver.Si(s.Plan.Plan == "casa:abdo", "y otra vez, sin esperar los dos minutos");
        }
        [Prueba] static void ElAfterSePuedeVotar()
        {
            Mesa t = new Mesa("lillo,pablo"); t.Correr(0.3f); t.Msj(0, "votar", "lugar:after"); Ver.Si(!t.Hubo(e => e.Tipo == TipoEvento.Votos && e.Txt.Contains("after")), "si no se sabe dónde es, no"); t.S.Aviso("after_en", null, "1"); t.Correr(0.1f); t.Msj(0, "votar", "lugar:after"); t.Msj(1, "votar", "lugar:after"); t.Correr(3f); Ver.Si(t.Plan.Plan == "lugar:after" && V2.Dist(t.Plan.PosPlan, new V2(-150, -86)) < 1f && t.Toast("El plan: el after"), "el after de esta noche: " + t.Plan.Plan); t.S.Entrar("Tarde"); int k = t.E.Count; t.Correr(0.2f); Ver.Si(Desde(t, k).Exists(e => e.Tipo == TipoEvento.Punto && e.B == 5 && e.Txt == "lugar:after" && e.Para == 2), "al que llega tarde también le cuentan");
        }
        [Prueba] static void AlMarcarSuCasaDiceMiCasa() { Mesa t = new Mesa("abdo"); t.Correr(16f); t.Msj(0, "punto", "|-150|-86"); t.Correr(0.1f); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Decir && e.Txt == "Voy a mi casa"), "voy a mi casa"); }

        [Prueba] static void ElCasinoSiempreContesta()
        {
            Mesa t = new Mesa("pablo"); Monito p = t.M(0); for (int i = 0; i < 60; i++) { p.Dolares = 5000; p.Bateria = 90f; int k = t.E.Count; t.Msj(0, "casino", new[] { "avion", "ruleta", "tragamonedas" }[i % 3], 100, i % 3 == 1 ? 100f : 0f); Ver.Si(Desde(t, k).Exists(e => e.Tipo == TipoEvento.Telefono && e.Txt.StartsWith("casino|")), "intento " + i); t.Correr(0.3f); }
            Ver.Si(t.Tel("casino|aviso|Tranquilo, espera un segundo"), "dice que esperes"); Mesa s = new Mesa("pablo"); s.Correr(0.2f); int n = s.E.Count; s.Msj(0, "casino", "avion", 0, 1f); Ver.Si(Desde(s, n).Exists(e => e.Tipo == TipoEvento.Telefono && e.Txt == "casino|saldo|"), "bajarse sin avión devuelve el saldo");
        }
        [Prueba] static void ElAvionSeCaeSiSeTeAcabaLaNoche()
        {
            int vuelos = 0; for (int s = 1; s <= 25; s++) { Mesa t = new Mesa("pablo,lillo", s); Monito p = t.M(0); t.Correr(0.2f); t.Msj(0, "casino", "avion", 100); if (!t.Tel("casino|avion|sube")) continue; t.Correr(0.1f); if (t.Tel("casino|avion|cayo")) continue; vuelos++; t.Hacer(() => { if (s % 2 == 0) t.S.Llegar(p, "casa:abdo"); else t.Dormir(p); }); t.Correr(0.1f); Ver.Si(t.Hubo(e => e.Tipo == TipoEvento.Telefono && e.Para == 0 && e.Txt.StartsWith("casino|avion|cayo")), "le avisa a su pantalla, semilla " + s); int k = t.E.Count; t.Correr(5f); Ver.Si(!Desde(t, k).Exists(e => e.Tipo == TipoEvento.Telefono && e.Txt.StartsWith("casino")), "y no sigue volando"); } Ver.Si(vuelos > 15, "vuelos " + vuelos);
        }
        [Prueba] static void SePuedeLlamarADosSeguidos()
        {
            Mesa t = new Mesa("lillo,pablo,abdo"); t.Correr(1f); t.Msj(0, "llamar", "", 1); t.Correr(2f); t.S.Cabecear(t.M(2)); int k = t.E.Count; t.Msj(0, "llamar", "", 2); Ver.Si(Desde(t, k).Exists(e => e.Txt == "llamada|" + t.M(2).Ficha.Nombre + "|suena"), "a otro se le puede llamar altiro"); t.Correr(3f, null, false); Ver.Si(t.M(2).EnPie, "y lo despierta"); k = t.E.Count; t.Msj(0, "llamar", "", 2); Ver.Si(Desde(t, k).Exists(e => e.Txt.EndsWith("|ocupado")), "al mismo, da ocupado"); k = t.E.Count; t.Msj(0, "llamar", "", 77); Ver.Si(Desde(t, k).Exists(e => e.Txt == "llamada||no_contesta"), "a nadie, no contesta");
            t.M(0).Bateria = 0f; k = t.E.Count; t.Correr(7f); t.Msj(0, "llamar", "", 1); Ver.Si(Desde(t, k).Exists(e => e.Txt.EndsWith("|no_puedes")), "sin batería lo dice");
        }
        [Prueba] static void LosDeLaMaquinaSeSumanAlLine()
        {
            int partio = 0, con = 0; for (int s = 1; s <= 20; s++) { Mesa q = new Mesa("lillo,pablo", s, true); q.Correr(0.2f); q.Pon(q.M(0), 0, 50); q.Pon(q.M(1), 0, 51.2f); q.Dormir(q.M(1)); q.Msj(0, "despertar", "line", 1); int j = 0; q.Correr(6f, () => { j = 0; foreach (Monito m in q.S.Monitos) if (!m.Fantasma && m.Jugador < 0 && m != q.M(1)) q.Pon(m, 0.4f * j++ - 0.6f, 50.4f); }); if (j == 0) continue; con++; if (q.Toast("¡Arriba!")) partio++; } Ver.Si(con >= 15 && partio >= con - 2, "se suman: " + partio + " de " + con);
        }
        [Prueba] static void LaTiaPochaEsperaEnSuPuerta()
        {
            int hay = 0; for (int s = 1; s <= 20; s++) { Mesa q = new Mesa("lillo", s); Npc n = q.S.Npcs.Find(x => x.Ficha.Id == "tia_pocha"); if (n == null) continue; hay++; V3 p = n.Pos; q.Correr(2f); Ver.Si(V3.Dist(p, n.Pos) < 0.5f && V3.Dist(p, q.M(0).Pos) > 30f, "no se mueve y no está encima de la disco"); } Ver.Si(hay == 20, "siempre está: " + hay);
            Mesa t = new Mesa("lillo"); Npc v = t.S.Npcs.Find(x => x.Ficha.Id == "tia_pocha"); Monito m = t.M(0); t.Pon(m, v.Pos.X + 1f, v.Pos.Z); t.Correr(0.2f); Ver.Si(!m.Aviso.Contains("sofá"), "despierto y con llaves no ofrece: " + m.Aviso); m.Sueno = 65f; m.Paradas.Add("a"); t.Correr(0.1f, null, false); Ver.Si(m.Aviso.Contains("sofá"), "con sueño sí: " + m.Aviso); t.Ent(0, new V2(0, 0), Boton.Usar); t.Correr(1.5f, null, false); Ver.Si(m.Donde == "vieja" && t.Avisos.Contains("pegar_peste:sifilis") && t.Avisos.Contains("invita_noche:vieja"), "termina en el sofá: " + m.Donde);
        }
    }
}
