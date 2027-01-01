using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>La salida de la disco en el pueblo de verdad: poca gente, pocas teclas y poco texto los primeros 30 s; lo que se encuentra, más allá.</summary>
    static class PruebaSalidaTranquila
    {
        /// <summary>Una noche de verdad con tres en la mesa, ya jugándose (pasada la escena de la salida).</summary>
        static Sala Noche(int semilla)
        {
            Sala s = SimuladorBalance.Nueva(Simulador.Mundo(), semilla); List<string> ids = new List<string>(); foreach (FichaJugable f in EnHub.Fichas().Jugables) ids.Add(f.Id); new Azar(semilla).Barajar(ids);
            for (int i = 0; i < 3; i++) { s.Entrar(ids[i], true); s.Asientos[i].Ficha = ids[i]; } s.Empezar(semilla); while (s.Fase != Fase.Run) s.Avanzar(); s.Avanzar(); return s;
        }
        static V3 Puerta(Sala s) { V2 p = s.Mundo.BuscarLugar("candelaria").Entrada; return p.Con(s.Mundo.Suelo(p.X, p.Z, 2f)); }

        [Prueba] static void LaSalidaDeLaDiscoEsTranquila()
        {
            MedidorCaos.Tramo[] t = MedidorCaos.Correr(24, 3, 7000, 30f);          // las mismas noches que "caos 24 3": si algo nuevo se amontona en la salida, salta aquí
            for (int i = 0; i < 2; i++)
            {
                MedidorCaos.Tramo x = t[i]; double seg = Math.Max(0.1, x.Seg), gente = x.Gente / seg, teclas = x.Pidiendo / seg, globos = x.Dichos / seg * 60; string tramo = i == 0 ? "0-15 s" : "15-30 s";
                Console.WriteLine("       " + tramo + ": " + gente.ToString("0.0") + " personas, " + teclas.ToString("0.0") + " teclas, " + globos.ToString("0.0") + " globos por minuto");
                Ver.Si(gente <= 2.0, tramo + ": como mucho dos personas cerca: " + gente); Ver.Si(teclas <= 2.0, tramo + ": como mucho dos teclas a la vez: " + teclas); Ver.Si(globos < 12.0, tramo + ": menos de 12 globos por minuto: " + globos);
            }
        }
        [Prueba] static void EnLaPuertaElGuardiaYUnoMas()
        {   // los que atienden adentro de un local no están en la vereda: no cuentan
            HashSet<string> vistos = new HashSet<string>();
            for (int k = 1; k <= 8; k++)
            {
                Sala s = Noche(40 + k); V3 p = Puerta(s); ModuloDirector d = s.Mod<ModuloDirector>(); bool guardia = false; List<string> otros = new List<string>();
                MundoConInteriores w = s.Mundo as MundoConInteriores; foreach (Npc n in s.Npcs) { if (n.Borrar || V3.Dist(n.Pos, p) > Reglas.SalidaRadio || w != null && w.En(n.Pos) != null) continue; if (n.Ficha.Id == "guardia_candelaria") guardia = true; else otros.Add(n.Ficha.Id + " a " + V3.Dist(n.Pos, p).ToString("0") + " m"); }
                Ver.Si(guardia, "el guardia está en la puerta, semilla " + k); Ver.Si(otros.Count <= 1 && (otros.Count == 0 || otros[0].StartsWith(d.Puerta + " ")), "a 80 m de la puerta solo uno más (" + d.Puerta + "): " + string.Join(", ", otros)); if (d.Puerta != "") vistos.Add(d.Puerta);
            }
            Ver.Si(vistos.Count >= 3, "cada noche le toca a otro: " + string.Join(", ", vistos));
        }
        [Prueba] static void NadaBotadoEnLaSalida()
        {
            for (int k = 1; k <= 6; k++)
            {
                Sala s = Noche(60 + k); V3 p = Puerta(s); List<string> cerca = new List<string>();
                foreach (Objeto o in s.Objetos) if (!o.Borrar && o.Dueno == 0 && (o.Tipo == TipoObjeto.Item || o.Tipo == TipoObjeto.Paquete) && V3.Dist(o.Pos, p) < Reglas.SalidaCosas) cerca.Add(o.Item + " a " + V3.Dist(o.Pos, p).ToString("0") + " m");
                Ver.Si(cerca.Count == 0, "nada botado a menos de " + Reglas.SalidaCosas + " m de la puerta, semilla " + k + ": " + string.Join(", ", cerca));
                int lucas = 0; foreach (Objeto o in s.Objetos) if (o.Item == Cosas.Lucas) lucas += o.Cantidad; Ver.Si(lucas >= 10, "las lucas siguen en la calle, más allá: " + lucas);
            }
        }
        [Prueba] static void RecienSalidosNoHayPegasAlLadoNiVisitaALaDisco()
        {
            Sala s = Noche(5); Monito m = s.Buscar(s.Asientos[0].MonitoId) as Monito; Lugar liq = s.Mundo.BuscarLugar("liquidos"); Interactuable pega = s.Interactuables.Find(i => i.Tipo == "pega" && i.LugarId == "liquidos"), visita = s.Interactuables.Find(i => i.Tipo == "visita" && i.LugarId == "candelaria");
            Ver.Si(liq != null && pega != null && visita != null, "Líquidos tiene su pega y la disco su visita");
            Ver.Si(pega.Texto(m) == null && visita.Texto(m) == null, "recién salidos: ni la pega de al lado ni volver a entrar"); Interactuable compra = s.Interactuables.Find(i => (i.Tipo == "tienda" || i.Tipo == "caja") && i.LugarId == "liquidos" && i.Texto != null && i.Texto(m) != null); Ver.Si(compra != null, "Líquidos atiende desde el principio");
            while (s.TFase < Reglas.SalidaQuieta + 1f) { s.Avanzar(); m.Sueno = 0f; }
            Monito o = s.Monitos.Find(x => x.EnPie && !x.Fantasma && x.Mov.Estado == Estado.DePie && x.Mini == "" && x.Cargando == 0 && !x.Paradas.Contains("candelaria"));
            Ver.Si(o != null && visita.Texto(o) != null, "al rato se puede tratar de entrar de nuevo"); Ver.Si(o != null && (pega.Texto(o) != null || pega.Borrar), "y la pega de Líquidos ya está");
        }
        [Prueba] static void LosAmigosHablanMenosAlSalir()
        {
            int antes = 0, despues = 0;
            for (int k = 1; k <= 6; k++)
            {
                Sala s = Noche(80 + k); int[] n = new int[2];
                while (s.TFase < Reglas.SalidaCalma * 2f) { s.Avanzar(); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir && s.Buscar(e.A) is Monito) n[s.TFase < Reglas.SalidaCalma ? 0 : 1]++; }
                antes += n[0]; despues += n[1];
            }
            Console.WriteLine("       globos de amigos: " + antes + " recién salidos, " + despues + " después"); Ver.Si(antes < despues, "recién salidos hablan menos que después: " + antes + " contra " + despues);
        }
    }
}
