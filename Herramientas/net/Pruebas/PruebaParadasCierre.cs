using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    // Lo que encontró la revisión: que todos entiendan qué hacer, que la plata no se regale, que nadie quede afuera y que nada termine tu noche sin avisar.
    static partial class PruebaParadas
    {
        static ushort seqE = 100;
        /// <summary>Se para en el punto y aprieta E con entradas de verdad, como una persona.</summary>
        static bool AprietaE(Mesa z, int k, string texto, float seg = -1f)
        {
            Monito m = z.S.MonitoDe(k); Interactuable v = null; foreach (Interactuable i in z.S.Interactuables) { if (i.Borrar || z.W.En(i.Pos) != z.W.En(m.Mov.Pos)) continue; string x = i.Texto(m); if (x != null && x.StartsWith(texto)) { v = i; break; } } if (v == null) return false;
            m.Poner(v.Pos); m.Mov.Estado = Estado.DePie; z.S.Entrada(k, new Entrada { Seq = seqE++ }); z.Paso(); z.S.Entrada(k, new Entrada { Seq = seqE++, Botones = Boton.Usar }); z.Paso(); if (v.Segundos > 0f) z.Correr(seg >= 0f ? seg : v.Segundos + 0.2f); z.S.Entrada(k, new Entrada { Seq = seqE++ }); z.Paso(); return true;
        }
        /// <summary>La última tarjeta de ese jugador, o null.</summary>
        static Evento? Ultima(Mesa z, int slot, int desde = 0) { for (int i = z.Vistos.Count - 1; i >= desde; i--) if (z.Vistos[i].Para == slot && AvisosParada.Es(z.Vistos[i], AvisosParada.Mision)) return z.Vistos[i]; return null; }
        static bool Avisado(Mesa z, int slot, string empieza) { return z.Vistos.Exists(e => e.Tipo == TipoEvento.Toast && e.Para == slot && e.Txt.StartsWith(empieza)); }
        static void Despiertos(Mesa z) { foreach (Monito m in z.J) { m.Quieto = 0f; m.Sueno = Math.Min(m.Sueno, 30f); } }
        static LocalInterior LocalDe(Mesa z, string par) { return par == "plaza" ? null : par == "after" ? z.P.LocalAfter : z.W.Local(par); }
        static void Traer(Mesa z, int k, MisionParada mi) { if (mi.L != null) { z.S.Mandar(z.J[k], mi.L.Afuera); z.P.Entrar(z.J[k], mi.L); } else z.S.Mandar(z.J[k], mi.Centro.XZ + new V2(3f, 1f + k * 0.5f)); }
        static readonly string[][] Partidas = { new[] { "mcdonalds", "Pedir el bajón" }, new[] { "copec_dehesa", "Hacer la fila" }, new[] { "liquidos", "Sacar el hielo" }, new[] { "plaza", "Hacer mano" }, new[] { "after", "Meterse al after" }, new[] { "farmacia", "Sacar número" } };

        // ---------- la tarjeta ----------
        [Prueba] static void TodosVenLaTarjeta()
        {
            foreach (string[] q in Partidas)
            {
                Mesa z = new Mesa(4, 5); z.P.Autopiloto = null; z.Contesta = false; LocalInterior l = LocalDe(z, q[0]); MisionParada mi = l != null ? z.P.MisionDe(l) : z.P.Mision("plaza"); for (int k = 2; k < 4; k++) z.S.Mandar(z.J[k], new V2(-150f, 0f)); Traer(z, 0, mi); Traer(z, 1, mi); z.Correr(0.5f);
                Ver.Si(AprietaE(z, 0, q[1]) && mi.Jugando, q[0] + " parte"); z.Correr(4f, () => { Despiertos(z); return false; }); int d = z.Vistos.Count; Traer(z, 2, mi); Traer(z, 3, mi); z.Correr(6f, () => { Despiertos(z); return false; }); Ver.Si(mi.Jugando, q[0] + " sigue");
                for (int k = 0; k < 4; k++)
                {
                    Evento? e = Ultima(z, k, k > 1 ? d : 0); Ver.Si(e.HasValue && e.Value.A == (int)EstadoMision.EnCurso, q[0] + ": al jugador " + k + " no le llegó la tarjeta"); Ver.Si(AvisosParada.Parte(e.Value.Txt, 2) == mi.QueToca && e.Value.N > 5f, q[0] + ": qué toca y cuánto queda: " + e.Value.Txt); Ver.Si(Avisado(z, k, mi.Nombre + ": "), q[0] + ": al jugador " + k + " no le explicaron de qué se trata");
                }
                Ver.Si(z.Vistos.FindAll(e => AvisosParada.Es(e, AvisosParada.Mision)).Count < 90, q[0] + ": no satura la red");
                // el que se va guarda la tarjeta; el final lo ven todos
                if (l != null) z.P.Salir(z.J[3]); else z.S.Mandar(z.J[3], new V2(-150f, 0f)); z.Correr(0.3f); Ver.Si(Ultima(z, 3).Value.A == (int)EstadoMision.Afuera, q[0] + ": al que se va se le cierra"); z.S.Terminar();
            }
        }
        [Prueba] static void AlEntrarSeSabeQueHacer()
        {
            string dice = ""; foreach (string[] q in Partidas)
            {
                Mesa z = new Mesa(1, 5); z.P.Autopiloto = null; z.Contesta = false; LocalInterior l = LocalDe(z, q[0]); MisionParada mi = l != null ? z.P.MisionDe(l) : z.P.Mision("plaza"); Monito m = z.J[0]; Traer(z, 0, mi); int d = z.Vistos.Count; z.Paso(); z.Paso();
                Evento? e = Ultima(z, 0); Ver.Si(e.HasValue && e.Value.A == (int)EstadoMision.PorPartir && AvisosParada.Parte(e.Value.Txt, 2) != "", q[0] + ": no dice qué hacer"); Ver.Si(AvisosParada.Parte(e.Value.Txt, 5) == "1", q[0] + ": no marca dónde");
                Interactuable i = z.S.Interactuables.Find(x => !x.Borrar && V3.Dist(x.Pos, e.Value.Pos) < 0.1f && (x.Texto(m) ?? "").StartsWith(q[0] == "liquidos" ? "Sacar " : q[1])); Ver.Si(i != null, q[0] + ": la marca no lleva adonde se parte"); dice += "\n          " + q[0] + ": \"" + AvisosParada.Parte(e.Value.Txt, 2) + "\" a " + V3.Dist(e.Value.Pos, m.Pos).ToString("0.0") + " m";
                if (l == null) continue; Ver.Si(m.Aviso == "", q[0] + ": recién entrado no ofrece salir: " + m.Aviso); z.Correr(ModuloParadas.SinSalir + 0.2f); Ver.Si(m.Aviso.StartsWith("Salir"), q[0] + ": después sí se puede salir: " + m.Aviso);
            }
            Dice(dice);
        }
        [Prueba] static void LaMarcaVaPasoAPaso()
        {
            Mesa z = new Mesa(1, 20); z.P.Autopiloto = null; z.Contesta = true; z.Puntaje = 100f; z.Demora = 6f; z.Entrar("mcdonalds"); MisionMcdo mi = z.Mision<MisionMcdo>("mcdo"); Monito m = z.J[0]; PuntoInterior p; Func<string, bool> en = id => { Evento? e = Ultima(z, 0); mi.L.Plano.Punto(id, out p); return AvisosParada.Parte(e.Value.Txt, 5) == "1" && V3.Dist(e.Value.Pos, mi.L.AMundo(p.Pos)) < 0.2f; };
            Ver.Si(AprietaE(z, 0, "Pedir el bajón"), "parte"); z.Correr(8f, () => { Despiertos(z); return false; }); Ver.Si(en("caja"), "a la caja"); AprietaE(z, 0, "Hacer el pedido"); z.Correr(8f, () => { Despiertos(z); return m.Mini == "" && mi.Aciertos > 0; }); z.Correr(0.5f); Ver.Si(en("pelotero"), "sin plata, al pelotero: " + mi.QueToca);
            for (int k = 0; k < 4; k++) AprietaE(z, 0, "Buscar lucas"); z.Correr(0.5f); Ver.Si(en("mesa_grupo"), "mientras sale, a guardar la mesa: " + mi.QueToca); z.Correr(7f, () => { Despiertos(z); return false; }); AprietaE(z, 0, "Pedirle que se corra"); z.Correr(0.3f); Ver.Si(en("retiro"), "a buscar la bandeja: " + mi.QueToca); AprietaE(z, 0, "Tomar la bandeja"); z.Correr(0.4f); Ver.Si(en("mesa_grupo"), "y a la mesa"); AprietaE(z, 0, "Dejar la bandeja"); Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, "listo: " + mi.Ultima);
        }

        // ---------- la plata ----------
        [Prueba] static void SinPlataSeSabeDeDondeSacarla()
        {
            string dice = ""; foreach (string par in new[] { "mcdonalds", "plaza", "liquidos" })
            {
                Mesa z = new Mesa(4, 5); z.P.Autopiloto = null; z.Puntaje = 100f; z.Demora = 6f; LocalInterior l = LocalDe(z, par); MisionParada mi = l != null ? z.P.MisionDe(l) : z.P.Mision("plaza"); for (int k = 0; k < 4; k++) Traer(z, k, mi); foreach (Monito m in z.J) while (m.Plata > 0) z.S.Pagar(m, 1); z.Correr(0.5f);
                if (par == "mcdonalds") { AprietaE(z, 0, "Pedir el bajón"); z.Correr(7f); AprietaE(z, 0, "Hacer el pedido"); z.Correr(20f, () => z.J[0].Mini == ""); } else if (par == "plaza") AprietaE(z, 0, "Hacer mano"); else for (int v = 0; v < 8; v++) { AprietaE(z, 0, "Sacar "); AprietaE(z, 0, "Dejar en la caja"); }
                z.Correr(0.5f); string donde = par == "mcdonalds" ? "pelotero" : par == "plaza" ? "pasto" : "cajones"; Ver.Si(mi.QueToca.StartsWith("Falta") && mi.QueToca.Contains(donde), par + ": la tarjeta dice \"" + mi.QueToca + "\""); for (int k = 0; k < 4; k++) Ver.Si(AvisosParada.Parte(Ultima(z, k).Value.Txt, 5) == "1", par + ": se marca dónde"); Ver.Si(z.Vistos.Exists(e => e.Tipo == TipoEvento.Decir && e.Txt.Contains(donde)), par + ": alguien lo dice"); z.Correr(2f); Ver.Si(z.Vistos.Exists(e => e.Tipo == TipoEvento.Efecto && e.Txt == "luz"), par + ": brilla"); dice += "\n          " + par + ": \"" + mi.QueToca + "\"";
                // con plata en el grupo ya no manda a buscar
                z.S.DarPlata(z.J[1], 9); z.Correr(0.3f); Ver.Si(!mi.QueToca.StartsWith("Falta"), par + ": si alcanza, a pagar: " + mi.QueToca); z.S.Terminar();
            }
            Dice(dice);
        }
        [Prueba] static void NoHayPlataGratis()
        {
            // buscar, arrancar y volver a partir, toda la noche: nadie sale con una luca más
            foreach (string par in new[] { "plaza", "mcdonalds" })
            {
                Mesa z = new Mesa(4, 30); z.P.Autopiloto = null; z.Puntaje = 100f; z.Demora = 6f; LocalInterior l = LocalDe(z, par); MisionParada mi = l != null ? z.P.MisionDe(l) : z.P.Mision("plaza"); int partidas = 0, busca = 0; Func<int> tot = () => { int n = 0; foreach (Monito m in z.J) n += m.Plata; return n; };
                for (int v = 0; v < 8; v++)
                {
                    for (int k = 0; k < 4; k++) Traer(z, k, mi); z.Correr(0.4f); Despiertos(z); if (AprietaE(z, 0, l == null ? "Hacer mano" : "Pedir el bajón")) partidas++; if (l != null) { z.Correr(7f); AprietaE(z, 0, "Hacer el pedido"); z.Correr(20f, () => z.J[0].Mini == ""); } for (int k = 0; k < 4; k++) if (AprietaE(z, k, "Buscar lucas")) busca++;
                    foreach (Monito m in z.J) if (l != null) z.P.Salir(m); else z.S.Mandar(m, mi.Centro.XZ + new V2(30f, 0f)); z.Correr(16f, () => { Despiertos(z); return false; });
                }
                Ver.Si(partidas >= 6 && busca >= 6, par + ": partidas " + partidas + ", búsquedas " + busca); Ver.Si(tot() == 0, par + ": salieron con " + tot() + " lucas"); Dice(par + ": " + partidas + " intentos y " + busca + " búsquedas, plata que se llevan: " + tot());
            }
            // con lo que aparece alcanza justo para pagar
            Mesa y = new Mesa(1, 31); y.P.Autopiloto = null; MisionPlaza mp = y.Mision<MisionPlaza>("plaza"); Traer(y, 0, mp); y.Correr(1f); AprietaE(y, 0, "Hacer mano"); int n2 = 0; while (AprietaE(y, 0, "Buscar lucas") && n2++ < 9) { } Ver.Si(mp.QueToca.StartsWith("Pásala") && y.J[0].Plata == 0, "pagada con el pasto: " + mp.QueToca + " en " + n2);
        }

        // ---------- mirar no castiga ----------
        [Prueba] static void HacerBarraNoDaSueno()
        {
            foreach (string[] q in new[] { Partidas[0], Partidas[1], Partidas[3] })
            {
                Mesa z = new Mesa(4, 5); z.P.Autopiloto = null; z.Contesta = false; LocalInterior l = LocalDe(z, q[0]); MisionParada mi = l != null ? z.P.MisionDe(l) : z.P.Mision("plaza"); for (int k = 0; k < 4; k++) Traer(z, k, mi); foreach (Monito m in z.J) m.Sueno = 40f; z.Correr(0.3f); AprietaE(z, 0, q[1]);
                z.Correr(45f, () => !mi.Jugando); Ver.Si(mi.Jugando || mi.T > 40f, q[0] + " siguió"); for (int k = 0; k < 4; k++) Ver.Si(z.J[k].EnPie && z.J[k].Sueno < 58f, q[0] + ": al jugador " + k + " mirando le dio sueño: " + z.J[k].Sueno);
            }
        }

        // ---------- Líquidos ----------
        [Prueba] static void LiquidosEsperaAlSegundoGrupo()
        {
            Mesa z = new Mesa(4, 5); z.P.Autopiloto = null; z.Contesta = false; LocalInterior l = z.W.Local("liquidos"); MisionLiquidos mi = z.Mision<MisionLiquidos>("liquidos"); Traer(z, 0, mi); z.Correr(3f); z.P.Salir(z.J[0]); z.Correr(81f, () => { Despiertos(z); return false; }); Ver.Si(!mi.Cerrada && z.P.Entrar(z.J[1], l), "mirar 3 s no lo cierra");
            // el primer grupo la parte y se va: cierra, se ve desde la vereda y vuelve a abrir para el que no alcanzó
            AprietaE(z, 1, "Sacar el pisco"); Ver.Si(mi.Jugando, "parte"); z.P.Salir(z.J[1]); z.S.Mandar(z.J[2], l.Afuera); int d = z.Vistos.Count; z.Correr(85f, () => { Despiertos(z); return mi.Cerrada; }); Ver.Si(mi.Cerrada, "cerró"); z.Correr(0.2f);
            Func<Evento, bool> vereda = e => AvisosParada.Es(e, AvisosParada.Cortina) && e.Pos.Y > -10f && V3.Dist(e.Pos, z.J[2].Pos) < e.Radio; Ver.Si(z.Vistos.FindAll(e => vereda(e) && e.N > 0f && e.N < 1f).Count > 20, "desde la vereda se ve bajar"); Ver.Si(z.Vistos.Exists(e => vereda(e) && e.N == 0f), "y se ve cerrado");
            Interactuable puerta = z.S.Interactuables.Find(i => i.LugarId == "liquidos" && i.Tipo == "tienda" && i.Prioridad == 1); Ver.Si(puerta.Texto(z.J[2]).StartsWith("Cerrado. Abre en 1"), "la puerta dice cuánto falta: " + puerta.Texto(z.J[2])); z.Correr(MisionLiquidos.Descanso + 1f, () => { Despiertos(z); return false; });
            Ver.Si(!mi.Cerrada && z.Vistos[z.Vistos.Count - 1].N >= 0f && z.Vistos.Exists(e => vereda(e) && e.N == 1f), "abre de nuevo"); Traer(z, 2, mi); Traer(z, 3, mi); z.Correr(0.3f); z.S.DarPlata(z.J[2], 5); int van = 0; while (AprietaE(z, 2, "Sacar ") && van++ < 12) AprietaE(z, 2, "Dejar en la caja"); Ver.Si(mi.Completa, "juntan la promo: " + mi.EnCaja + " de " + mi.Piden); van = 0; while (mi.Jugando && van++ < 12) { AprietaE(z, 2, "Mostrar el carnet"); AprietaE(z, 2, "Poner una luca"); } Ver.Si(mi.Ultima == EstadoMision.Ganada || mi.Ultima == EstadoMision.Perfecta, "ganan: " + mi.Ultima + " " + mi.QueToca); Ver.Si(z.J[2].Tiene("maletin") && z.J[3].Tiene("maletin"), "y cobran los dos");
        }
        [Prueba] static void AlPerderSeSabeCuandoVuelve()
        {
            Mesa z = new Mesa(1); z.P.Autopiloto = null; z.Contesta = false; Traer(z, 0, z.P.Mision("copec")); z.Correr(0.2f); AprietaE(z, 0, "Hacer la fila"); MisionParada mi = z.P.Mision("copec"); z.Correr(95f, () => { Despiertos(z); return !mi.Jugando; }); Evento e = Ultima(z, 0).Value; Ver.Si(mi.Ultima == EstadoMision.Perdida && e.A == (int)EstadoMision.Perdida && e.N > 20f, "la tarjeta trae cuánto falta: " + e.N);
            PuntoInterior q; mi.L.Plano.Punto("completos", out q); z.J[0].Poner(mi.L.AMundo(q.Pos)); z.Correr(1f); Ver.Si(z.J[0].Aviso.StartsWith("En 2") && z.J[0].Aviso.EndsWith("se puede de nuevo"), "el mesón lo dice: " + z.J[0].Aviso); z.Correr(25f, () => { Despiertos(z); return false; }); Ver.Si(z.J[0].Aviso.StartsWith("Hacer la fila") && Ultima(z, 0).Value.A == (int)EstadoMision.PorPartir, "y después se puede: " + z.J[0].Aviso);
            Mesa y = new Mesa(1); y.P.Autopiloto = null; MisionLiquidos ml = y.Mision<MisionLiquidos>("liquidos"); Traer(y, 0, ml); y.Correr(0.2f); AprietaE(y, 0, "Sacar el pisco"); y.Correr(85f, () => { Despiertos(y); return ml.Cerrada; }); e = Ultima(y, 0).Value; Ver.Si(e.A == (int)EstadoMision.Perdida && e.N > 140f, "Líquidos dice que abre en un rato: " + e.A + " " + e.N);
        }
        [Prueba] static void ElRiesgoSeAvisa()
        {
            Mesa z = new Mesa(2, 71); z.P.Autopiloto = null; MisionLiquidos mi = z.Mision<MisionLiquidos>("liquidos"); Traer(z, 0, mi); z.Correr(0.2f); foreach (string q in new[] { "Sacar el pisco", "Sacar la bebida", "Sacar el hielo", "Sacar los vasos" }) { AprietaE(z, 0, q); AprietaE(z, 0, "Dejar en la caja"); } Ver.Si(mi.Completa && mi.Falta > 0, "completa y sin pagar"); z.Correr(80f, () => { Despiertos(z); return mi.Cortina < 0.34f; }); Monito a = z.J[0]; PuntoInterior p; mi.L.Plano.Punto("puerta", out p); Ver.Si(!mi.QueToca.Contains("rod") && !mi.QueToca.Contains("ruede"), "la tarjeta no manda a robar: " + mi.QueToca);
            a.Poner(mi.L.AMundo(p.Pos)); z.Paso(); Ver.Si(a.Aviso == "Salir sin la promo", "en la puerta, salir es gratis: " + a.Aviso); a.Poner(mi.L.AMundo(p.Pos + new V3(1.7f, 0f, 0f))); z.Paso(); Ver.Si(a.Aviso.Contains("% de ir preso"), "al lado, el riesgo con todas sus letras: " + a.Aviso); z.S.Entrada(0, new Entrada { Seq = seqE++, Botones = Boton.Usar }); z.Correr(0.5f); z.S.Entrada(0, new Entrada { Seq = seqE++ }); z.Paso(); Ver.Si(z.P.LocalDe(a) == mi.L && a.Donde == "", "un toque no basta");
            Traer(z, 1, mi); z.J[1].Poner(mi.L.AMundo(new V3(5f, 0f, -3.6f))); z.Paso(); Ver.Si(a.Aviso.Contains("15%"), "con un amigo en la caja baja: " + a.Aviso); int d = z.S.Tick; AprietaE(z, 0, "Salir sin la promo"); Ver.Si(z.P.LocalDe(a) == null && a.Donde == "", "salió gratis");
            Mesa y = new Mesa(1, 20); y.P.Autopiloto = null; y.Puntaje = 100f; Traer(y, 0, y.P.Mision("mcdo")); y.Correr(0.2f); AprietaE(y, 0, "Pedir el bajón"); y.Correr(7f); AprietaE(y, 0, "Hacer el pedido"); y.Correr(20f, () => y.J[0].Mini == ""); y.J[0].Curadera = 80f; Interactuable c = y.S.Interactuables.Find(i => (i.Texto(y.J[0]) ?? "").StartsWith("Sacar la bandeja")); Ver.Si(c != null && c.Texto(y.J[0]).Contains("50% de ir preso") && c.Segundos >= 2f, "la cocina también avisa: " + (c != null ? c.Texto(y.J[0]) : "nada"));
        }

        // ---------- premios ----------
        [Prueba] static void LaNocheHistoricaAvisaACadaUno()
        {
            Mesa z = new Mesa(3, 11, true, new[] { "abdo", "risv", "lillo" }); z.Puntaje = 95f; z.P.Autopiloto = m => m.Jugador >= 0 && m.EnPie; Dictionary<int, int> avisos = new Dictionary<int, int>(); int sinNadie = 0; z.S.AlAviso += (c, q, t) => { if (c != "noche_historica") return; if (q == null) sinNadie++; else { int n; avisos.TryGetValue(q.Id, out n); avisos[q.Id] = n + 1; } };
            Monito dormido = z.J[2]; z.S.Mandar(dormido, new V2(-200f, 0f)); int van = 0; foreach (string id in new[] { "farmacia", "pronto", "cerro", "kfc", "streat" }) { MisionParada mi = z.P.Mision(id); for (int k = 0; k < 2; k++) { z.J[k].Sueno = 40f; if (z.P.LocalDe(z.J[k]) != null) z.P.Salir(z.J[k]); Traer(z, k, mi); if (mi.L == null) z.J[k].Poner(mi.Centro); } if (van == 3) z.S.Llegar(dormido, "casa:lillo"); z.Correr(0.3f); Interactuable ini = z.S.Interactuables.Find(i => !i.Borrar && mi.Disponible(z.J[0]) && i.Tipo != "tienda" && i.Texto(z.J[0]) != null && V2.Dist(i.Pos.XZ, mi.L != null ? i.Pos.XZ : mi.Centro.XZ) < 0.1f && z.W.En(i.Pos) == mi.L && !i.Texto(z.J[0]).StartsWith("Salir")); Ver.Si(ini != null, id + " no se puede partir"); ini.Hacer(z.J[0]); z.Correr(50f, () => !mi.Jugando); Ver.Si(z.P.TieneSello(id), id + " da su sello: " + mi.Ultima); van++; }
            z.Correr(0.5f); Ver.Si(z.P.NocheHistorica, "5 sellos"); Ver.Si(sinNadie == 0, "nunca sale sin monito"); foreach (Monito m in z.J) { int n; avisos.TryGetValue(m.Id, out n); Ver.Si(n == 1, m.Ficha.Id + (m.Llego ? " (ya dormido)" : "") + ": " + n + " avisos"); }
        }
        [Prueba] static void ElSelloDiceLoQuePago()
        {
            foreach (string id in new[] { "after", "cda", "banquita" }) foreach (float pun in new[] { 95f, 10f })
                {
                    Mesa z = new Mesa(2, 7); z.Puntaje = pun; z.Demora = 15f; MisionParada mi = z.P.Mision(id); z.P.Autopiloto = null; Traer(z, 0, mi); if (mi.L == null) z.J[0].Poner(mi.Centro); z.J[0].Sueno = 60f; z.Correr(0.2f); Ver.Si(AprietaE(z, 0, id == "after" ? "Meterse al after" : id == "cda" ? "Meterse al tercer" : "Aguantar"), id + " parte"); if (id == "after") Ver.Si(AprietaE(z, 0, "Jugar beerpong"), "juega"); z.Correr(50f, () => !mi.Jugando); Evento? s = null; foreach (Evento e in z.Vistos) if (AvisosParada.Es(e, AvisosParada.Sello)) s = e;
                    if (pun < 50f) { Ver.Si(mi.Ultima == EstadoMision.Perdida && !s.HasValue && !z.P.TieneSello(id) && z.J[0].Plata == 0, id + " perdido no sella: " + mi.Ultima); Ver.Si(z.J[0].Sueno < 58f, "pero algo despierta: " + z.J[0].Sueno); continue; }
                    Ver.Si(s.HasValue, id + " ganado sella"); bool dice = s.Value.Txt.Contains("lucas"); Ver.Si(dice == z.J[0].Plata > 0 && (!dice || s.Value.Txt.Contains(z.J[0].Plata + " lucas")), id + ": \"" + s.Value.Txt + "\" y tiene " + z.J[0].Plata);
                }
            // en el after basta con que a uno le vaya bien, y los que miran también cobran
            Mesa y = new Mesa(3, 7); y.P.Autopiloto = null; y.Contesta = false; MisionParada af = y.P.Mision("after"); for (int k = 0; k < 3; k++) Traer(y, k, af); y.Correr(0.3f); AprietaE(y, 0, "Meterse al after"); AprietaE(y, 0, "Jugar beerpong"); AprietaE(y, 1, "Tirarse a la pista"); y.Correr(12f); y.Mensaje(0, "beerpong", 5); y.Correr(0.2f); Ver.Si(af.Jugando, "espera al otro"); y.Mensaje(1, "baile", 90); y.Correr(0.2f); Ver.Si(af.Ultima == EstadoMision.Ganada, "uno perdió y otro ganó: " + af.Ultima); foreach (Monito m in y.J) Ver.Si(!y.P.LeFalta(m, "after"), "cobran los tres");
        }
        [Prueba] static void UnaParadaHechaNoSigueLlamando()
        {
            Mesa z = new Mesa(2, 5); z.Puntaje = 100f; MisionParada mi = z.P.Mision("mcdo"); z.P.Autopiloto = m => m == z.J[0]; z.Entrar("mcdonalds", 1); z.S.Mandar(z.J[1], new V2(-200f, -200f)); z.Usar(z.J[0], "Pedir el bajón"); z.Correr(92f, () => { Despiertos(z); return !mi.Jugando; }); z.P.Autopiloto = null; z.P.Salir(z.J[0]); z.S.Mandar(z.J[0], mi.L.Afuera); Func<int> suena = () => { int d = z.Vistos.Count, n = 0; z.Correr(30f, () => { Despiertos(z); return false; }); for (int i = d; i < z.Vistos.Count; i++) if (z.Vistos[i].Tipo == TipoEvento.Sonido && z.Vistos[i].Txt == "comer" && z.Vistos[i].Pos.Y > -5f) n++; return n; };
            Ver.Si(z.P.TieneSello("mcdo"), "ganado: " + mi.Ultima); Ver.Si(suena() == 0, "al que ya lo hizo no lo llama"); z.S.Mandar(z.J[1], mi.L.Afuera + new V2(20f, 0f)); Ver.Si(suena() >= 4, "si anda cerca uno al que le falta, sí");
        }

        // ---------- lo que se cruza con otros módulos ----------
        [Prueba] static void ElEmpujonNoCortaElMinijuego()
        {
            Mesa z = new Mesa(2); z.P.Autopiloto = null; z.Contesta = false; Traer(z, 0, z.P.Mision("copec")); Traer(z, 1, z.P.Mision("copec")); z.Correr(0.2f); AprietaE(z, 0, "Hacer la fila"); AprietaE(z, 0, "Buscarle el odio"); z.Correr(2f); Ver.Si(z.J[0].Mini == "cornetes", "jugando"); z.J[1].Poner(z.J[0].Pos + new V3(0f, 0f, -1f)); int d = z.Vistos.Count; z.S.Entrada(1, new Entrada { Seq = seqE++, Rumbo = 0f, Botones = Boton.Golpe }); z.Correr(1f);
            Ver.Si(z.J[0].Mini == "cornetes" && z.J[0].Mov.Estado == Estado.DePie, "sigue jugando: " + z.J[0].Mini + " " + z.J[0].Mov.Estado); Ver.Si(z.Vistos.FindIndex(d, e => e.Tipo == TipoEvento.Golpe && e.B == z.J[0].Id) >= 0, "y le llega el golpe para mover la pantalla"); Ver.Si(!z.J[0].Tiene("escudo"), "el escudo dura un parpadeo"); z.S.Flop(z.J[0], new V3(0f, 2f, 0f), 1f); z.Correr(1f); Ver.Si(z.J[0].Mini == "", "un golpe de verdad sí lo corta");
        }
        [Prueba] static void ElAfterNoTapaLaReja()
        {
            Mesa z = new Mesa(1, 5); z.P.Autopiloto = null; CasaAmigo c = z.P.LocalAfter.Casa; Monito m = z.J[0]; z.S.Interactua("reja", c.Reja.Con(0f), 2.2f, 0.5f, x => "Forzar la reja", x => { }); int reja = 0, tot = 0; for (float a = 0.4f; a <= 2f; a += 0.2f) for (float b = -1.4f; b <= 1.4f; b += 0.2f) { V2 q = c.Reja + Mate.Dir(c.RumboReja) * a + Mate.Dir(c.RumboReja).Derecha * b; if (V2.Dist(q, c.Reja) > 2.1f) continue; m.Poner(q.Con(0f)); Despiertos(z); z.Paso(); tot++; if (m.Aviso == "Forzar la reja") reja++; }
            Ver.Si(reja == tot, "frente a la reja sale la reja en " + reja + " de " + tot); m.Poner(z.P.LocalAfter.Afuera.Con(0f)); z.Paso(); Ver.Si(m.Aviso.StartsWith("Entrar al after"), "al lado, el after: " + m.Aviso); float lejos = V2.Dist(z.P.LocalAfter.Afuera, c.Reja); Ver.Si(lejos > 2.8f && lejos < 5f, "a " + lejos + " m de la reja");
            // si el grupo vota dormir ahí, la fiesta se cambia de casa; si la puso encuentros, no
            z.S.Aviso("plan", null, "casa:" + c.Apodo); Ver.Si(z.P.LocalAfter.Casa != c && z.P.Mision("after").L == z.P.LocalAfter, "se cambió: " + z.P.LocalAfter.Casa.Apodo); int puertas = 0; z.Paso(); foreach (Interactuable i in z.S.Interactuables) if (!i.Borrar && i.Tipo == "tienda" && i.LugarId.StartsWith("casa_")) puertas++; Ver.Si(puertas == 1, "una sola puerta: " + puertas);
            int suya = z.P.LocalAfter.Casa.Indice; z.S.Aviso("after_en", null, suya.ToString()); Ver.Si(z.P.LocalAfter.Casa.Indice == suya, "la de encuentros manda"); z.S.Aviso("plan", null, "casa:" + z.P.LocalAfter.Casa.Apodo); Ver.Si(z.P.LocalAfter.Casa.Indice == suya, "y no se mueve"); Mesa y = new Mesa(1, 6); string supo = ""; y.S.AlAviso += (k, q, t) => { if (k == "after_en") supo += t; }; y.S.Empezar(6); while (y.S.Fase == Fase.Intro) y.S.Avanzar(); y.S.Avanzar(); Ver.Si(supo == y.P.LocalAfter.Casa.Indice.ToString(), "avisa una vez dónde es, para votarlo: " + supo);
        }
        [Prueba] static void ElAfterDeEncuentrosMandaDesdeElPrincipio()
        {
            MundoConInteriores w = new MundoConInteriores(new MundoAvenida()); Sala s = new Sala(w, Fichas(), 3); int casa = 2; ModuloParadas p = new ModuloParadas { AfterDe = x => casa }; s.Con(p); s.Entrar("a"); for (int v = 0; v < 2; v++)
            {
                casa = 2 - v; s.Empezar(3 + v); while (s.Fase == Fase.Intro) s.Avanzar(); s.Avanzar(); Ver.Si(p.LocalAfter != null && p.LocalAfter.Casa.Indice == casa, "la casa que dijo encuentros"); CasaAmigo c = p.LocalAfter.Casa; Interactuable i = s.Interactuables.Find(x => x.Tipo == "tienda" && x.LugarId == c.Id); Ver.Si(V2.Dist(i.Pos.XZ, c.Entrada) < 2f, "se entra por la puerta de la casa, desde el patio"); Ver.Si(s.Interactuables.FindAll(x => x.Tipo == "tienda" && x.LugarId.StartsWith("casa_")).Count == 1, "y por ninguna otra");
            }
        }
        /// <summary>Hace lo mismo que los poderes que ponen algo en el suelo: usa Caminable y Suelo sin saber que hay locales abajo.</summary>
        sealed class PoderDeMentira : Modulo
        {
            public Npc N; public V3 Caja; public override bool UsarPoder(Monito m) { N = S.CrearNpc("quiltro", m.Pos.XZ + new V2(1f, 0f)); N.Dueno = m.Id; V2 p = S.Mundo.Caminable(m.Pos.XZ + Mate.Dir(m.Mov.Rumbo) * 2.5f); Caja = p.Con(S.Mundo.Suelo(p.X, p.Z, m.Pos.Y + 0.6f)); return true; }
        }
        [Prueba] static void LosPoderesDeAdentroCaenAdentro()
        {
            Mesa z = new Mesa(2, 5); z.P.Autopiloto = null; PoderDeMentira f = new PoderDeMentira(); z.S.Con(f); z.Entrar("mcdonalds", 1); LocalInterior l = z.W.Local("mcdonalds"); Monito m = z.J[0]; foreach (V3 q in new[] { new V3(0f, 0f, 1.8f), new V3(0f, 0f, -7.3f), new V3(-11f, 0f, -2f) })
            {
                m.Poner(l.AMundo(q)); m.Mov.Rumbo = Mate.PI; m.Recarga = 0f; z.S.Entrada(0, new Entrada { Seq = seqE++, Rumbo = Mate.PI }); z.Paso(); z.S.Entrada(0, new Entrada { Seq = seqE++, Rumbo = Mate.PI, Botones = Boton.Poder }); z.Paso(); Ver.Si(f.N != null && z.W.En(f.N.Pos) == l && V3.Dist(f.N.Pos, m.Pos) < 4f, "el soldadito queda al lado: " + f.N.Pos); Ver.Si(z.W.En(f.Caja) == l && V3.Dist(f.Caja, m.Pos) < 5f, "el paquete cae adentro: " + f.Caja); Ver.Si(z.W.Apurados.Count == 0, "y se olvida");
            }
            z.P.Salir(m); z.Correr(0.2f); Ver.Si(z.W.En(f.N.Pos) == null, "si el dueño sale, él también"); V2 calle = l.Afuera; Ver.Cerca(V2.Dist(z.W.Caminable(calle), calle), 0f, 0.01f, "en la calle Caminable no cambia");
            // la torre de latas no se atraviesa caminando, y las plantas chocan
            foreach (PlanoInterior p in MedidasInteriores.Todos) { LocalInterior k = z.W.Locales.Find(x => x.Plano == p); Ver.Si(p.Estorbos.Length > 0, p.Id + " tiene plantas"); foreach (CajaInterior c in p.Estorbos) Ver.Si(!z.W.Libre(k.AMundo(new V3(c.Centro.X, 0f, c.Centro.Z)), Reglas.Radio, Reglas.Alto), p.Id + ": se atraviesa " + c.Id); }
            Mesa y = new Mesa(1, 9); y.P.Autopiloto = null; MisionLiquidos ml = y.Mision<MisionLiquidos>("liquidos"); Traer(y, 0, ml); y.Correr(0.2f); AprietaE(y, 0, "Sacar el pisco"); ml.Provocar("torre_latas"); y.J[0].Poner(ml.L.AMundo(new V3(-1.6f, 0f, -4.2f))); int d = y.Vistos.Count; y.S.Entrada(0, new Entrada { Seq = seqE++, Mover = new V2(0f, 1f) }); y.Correr(1.2f); Ver.Si(y.Vistos.FindIndex(d, e => e.Txt != null && e.Txt.Contains("botó la torre")) >= 0, "caminando también se cae");
        }
    }
}
