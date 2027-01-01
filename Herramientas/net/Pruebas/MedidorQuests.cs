using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cande.Pruebas
{
    /// <summary>
    /// Las quests largas en noches con personas de verdad (el caos normal juega solo con bots, y a los bots no se les ofrecen). Las personas caminan a su casa por la calle;
    /// si hay una quest ofrecida a menos de 70 m se desvían a escucharla y la aceptan, y después siguen a su casa (o van a la marca la mitad de las veces). Mide cuándo y dónde salen, si alguna vez hay dos y cuánta gente traen.
    ///   dotnet Cande.Pruebas.dll quests [noches] [personas]
    /// </summary>
    public static class MedidorQuests
    {
        sealed class Cuenta { public int Ofrecidas, MaxConQuest, Aceptadas, Listas, Dejadas, Perdidas, Cerca, Temprano, Dobles, MaxNpcs, Noches, ConQuest; public double Primera, Dura, GenteQuest, GenteCerca, Muestras; public float MinDisco = 1e9f, MinEntre = 1e9f; public readonly Dictionary<string, int> Por = new Dictionary<string, int>(); public string Pico = ""; public readonly List<float> Entre = new List<float>(); }

        public static void Mostrar(int noches, int personas)
        {
            Cuenta c = new Cuenta(); List<string> ids = new List<string>(); foreach (FichaJugable f in EnHub.Fichas().Jugables) ids.Add(f.Id);
            Parallel.For(0, noches, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Math.Min(3, Environment.ProcessorCount - 1)) }, n =>
            {
                Cuenta mia = Noche(ids, 9100 + n, personas); lock (c)
                {
                    c.Ofrecidas += mia.Ofrecidas; c.Aceptadas += mia.Aceptadas; c.Listas += mia.Listas; c.Dejadas += mia.Dejadas; c.Perdidas += mia.Perdidas; c.Cerca += mia.Cerca; c.Temprano += mia.Temprano; c.Dobles += mia.Dobles; c.MaxNpcs = Math.Max(c.MaxNpcs, mia.MaxNpcs); if (mia.MaxConQuest > c.MaxConQuest) c.Pico = mia.Pico; c.MaxConQuest = Math.Max(c.MaxConQuest, mia.MaxConQuest); c.Dura += mia.Dura;
                    c.Noches++; if (mia.ConQuest > 0) { c.ConQuest++; c.Primera += mia.Primera; } c.GenteQuest += mia.GenteQuest; c.GenteCerca += mia.GenteCerca; c.Muestras += mia.Muestras; c.MinDisco = Math.Min(c.MinDisco, mia.MinDisco); c.Entre.AddRange(mia.Entre);
                    foreach (KeyValuePair<string, int> k in mia.Por) { int v; c.Por.TryGetValue(k.Key, out v); c.Por[k.Key] = v + k.Value; }
                }
            });
            c.Entre.Sort(); string por = ""; foreach (KeyValuePair<string, int> k in c.Por) por += k.Key + " " + k.Value + "  ";
            Console.WriteLine(noches + " noches, " + personas + " personas caminando a su casa (se desvían a las quests que les salen cerca):");
            Console.WriteLine("  ofrecidas " + c.Ofrecidas + " (" + (c.Ofrecidas / (float)Math.Max(1, noches)).ToString("0.0") + " por noche), aceptadas " + c.Aceptadas + ", listas " + c.Listas + ", a medias " + c.Dejadas + ", perdidas " + c.Perdidas);
            Console.WriteLine("  por quest: " + por);
            Console.WriteLine("  la primera sale a los " + (c.Primera / Math.Max(1, c.ConQuest)).ToString("0") + " s (en " + c.ConQuest + " de " + noches + " noches); antes del minuto y medio: " + c.Temprano + "; a menos de 80 m de la disco: " + c.Cerca + " (la más cerca, a " + c.MinDisco.ToString("0") + " m)");
            Console.WriteLine("  entre una y otra: mínimo " + (c.Entre.Count > 0 ? c.Entre[0].ToString("0") : "-") + " s, mediana " + (c.Entre.Count > 0 ? c.Entre[c.Entre.Count / 2].ToString("0") : "-") + " s; veces con dos a la vez: " + c.Dobles);
            Console.WriteLine("  gente de la quest viva en promedio " + (c.GenteQuest / Math.Max(1, c.Muestras)).ToString("0.00") + "; gente a 30 m de la primera persona " + (c.GenteCerca / Math.Max(1, c.Muestras)).ToString("0.00") + "; máximo de npcs en la sala " + c.MaxNpcs + ", con una quest viva " + c.MaxConQuest + " (tope del director " + ModuloDirector.MaxNpcs + "); el pico: " + c.Pico + "; la noche dura " + (c.Dura / Math.Max(1, noches)).ToString("0") + " s");
        }

        static Cuenta Noche(List<string> ids, int semilla, int personas)
        {
            Cuenta c = new Cuenta(); Sala s = SimuladorBalance.Nueva(Simulador.Mundo(), semilla); List<string> g = new List<string>(ids); Azar az = new Azar(semilla * 13 + 1); az.Barajar(g);
            for (int i = 0; i < personas; i++) { s.Entrar("P" + i); s.Asientos[i].Ficha = g[i]; } s.DuracionIntro = 0f; s.Empezar(semilla); ModuloQuests mq = s.Mod<ModuloQuests>(); Lugar d = s.Mundo.BuscarLugar("candelaria"); V2 disco = d != null ? d.Entrada : new V2(0, 0);
            List<V2>[] rutas = new List<V2>[personas]; int[] ir = new int[personas]; V2[] metas = new V2[personas]; bool[] alaMarca = new bool[personas]; for (int i = 0; i < personas; i++) { rutas[i] = new List<V2>(); alaMarca[i] = az.Prob(0.5f); }
            Quest antes = null; float tFin = -1f; HashSet<Quest> aceptadas = new HashSet<Quest>();
            while (s.Fase != Fase.Final && s.TFase < 660f)
            {
                bool alguien = false; Quest q = mq.Actual;
                for (int i = 0; i < personas; i++)
                {
                    Monito m = s.MonitoDe(i); if (m == null || m.Fantasma || !m.EnPie) { s.Entrada(i, new Entrada()); continue; } alguien = true;
                    V2 meta; CasaAmigo casa = s.Mundo.BuscarCasa(m.Ficha.Id); V2 aCasa = casa != null && !casa.Afuera ? casa.Reja : m.Pos.XZ;
                    if (q != null && q.Etapa == EstadoQuest.Ofrecida && V3.Dist(q.Gancho, m.Pos) < 70f) meta = q.Gancho.XZ; else if (q != null && q.Etapa == EstadoQuest.Activa && q.ConMarca && alaMarca[i]) meta = q.Donde.XZ; else meta = aCasa;
                    if (V2.Dist(meta, metas[i]) > 4f || s.Tick % 60 == i * 7 || ir[i] >= rutas[i].Count) { metas[i] = meta; ir[i] = 0; if (!s.Mundo.Ruta(m.Pos.XZ, meta, rutas[i], ModoRuta.Calle) || rutas[i].Count == 0) { rutas[i].Clear(); rutas[i].Add(meta); } }
                    while (ir[i] < rutas[i].Count - 1 && V2.Dist(m.Pos.XZ, rutas[i][ir[i]]) < 1.6f) ir[i]++; V2 dir = rutas[i][Math.Min(ir[i], rutas[i].Count - 1)] - m.Pos.XZ; if (dir.Largo < 1.2f) dir = new V2(0, 0); else dir = dir.Normal;
                    Interactuable t = m.AvisoId > 0 ? s.Interactuables.Find(x => x.Id == m.AvisoId) : null; bool usar = t != null && t.Tipo == "quest" && (t.Segundos > 0f || s.Tick % 2 == 0);
                    s.Entrada(i, new Entrada { Mover = usar ? new V2(0, 0) : dir, Rumbo = dir.Largo2 > 0.1f ? Mate.Rumbo(dir) : m.Mov.Rumbo, Botones = usar ? Boton.Usar : Boton.Nada });
                }
                if (!alguien) break; s.Avanzar(); q = mq.Actual;
                if (q != null && q != antes)
                {
                    c.Ofrecidas++; int v; c.Por.TryGetValue(q.Id, out v); c.Por[q.Id] = v + 1; float dd = V2.Dist(q.Gancho.XZ, disco); c.MinDisco = Math.Min(c.MinDisco, dd); if (dd < ModuloQuests.LejosDisco) c.Cerca++; if (s.TFase < ModuloQuests.Primera) c.Temprano++;
                    if (c.ConQuest++ == 0) c.Primera = s.TFase; if (tFin >= 0f) c.Entre.Add(s.TFase - tFin);
                }
                if (antes != null && antes != q) { tFin = s.TFase; if (antes.Etapa == EstadoQuest.Lista) c.Listas++; else if (antes.Etapa == EstadoQuest.Perdida) c.Perdidas++; else if (antes.Jugada) c.Dejadas++; }
                if (q != null && q.Jugada && aceptadas.Add(q)) c.Aceptadas++;
                int vivas = 0; foreach (Quest x in mq.Noche) if (x.Etapa == EstadoQuest.Ofrecida || x.Etapa == EstadoQuest.Activa) vivas++; if (vivas > 1) c.Dobles++;
                antes = q;
                if (s.Tick % 15 == 0)
                {
                    int npcs = 0, deQuest = 0, cerca = 0; Monito p = s.MonitoDe(0); foreach (Npc n in s.Npcs) { if (n.Borrar) continue; if (!n.Ficha.Relleno) npcs++; if (n.Mente is Quest) deQuest++; if (p != null && V3.Dist(n.Pos, p.Pos) < 30f) cerca++; }
                    c.MaxNpcs = Math.Max(c.MaxNpcs, npcs); if (deQuest > 0 && npcs > c.MaxConQuest) { c.MaxConQuest = npcs; Dictionary<string, int> k = new Dictionary<string, int>(); foreach (Npc n in s.Npcs) if (!n.Borrar) { string t = n.Mente == null ? "nada" : n.Mente.GetType().Name; int v; k.TryGetValue(t, out v); k[t] = v + 1; } c.Pico = (q != null ? q.Id + " paso " + q.Paso + ": " : "") + string.Join(", ", new List<string>(k.Keys).ConvertAll(x => x + " " + k[x])); } c.GenteQuest += deQuest; c.GenteCerca += cerca; c.Muestras++;
                }
            }
            c.ConQuest = c.Ofrecidas; c.Dura = s.TFase; return c;
        }
    }
}
