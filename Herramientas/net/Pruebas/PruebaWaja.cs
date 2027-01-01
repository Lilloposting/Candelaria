using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Wajear a propósito (COLA 1): de pie, con o sin testigos, la escoba en tiendas, minas y favores, los pacos que llegan y el charco que bota.</summary>
    static class PruebaWaja
    {
        // id, clase, vida, velocidad, vision
        static readonly string[] Tabla =
        {
            "pacos|autoridad|200|5.6|25", "segurito|autoridad|90|4.6|16", "cajera_mcdo|tienda|100|2|10", "cajero_pronto|tienda|100|1.2|7", "farmaceutica|tienda|100|0|6", "tia_completo|tienda|130|1.5|9",
            "la_ex|mina|80|5.2|18", "matona|enemiga|80|5.4|16", "rena|jefa|300|3.1|40", "vieja_en_bata|enemiga|100|2.6|16", "del_cobs|ambiente|130|5.6|18", "quiltro|ambiente|60|7|18"
        };
        static Catalogo Fichas()
        {
            Catalogo c = Armar.Fichas(), r = new Catalogo(); foreach (FichaJugable f in c.Jugables) r.Agregar(f);
            foreach (string t in Tabla)
            {
                string[] p = t.Split('|'); float F(int i) { return float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture); }
                r.Agregar(new FichaNpc { Id = p[0], Nombre = "La " + p[0], Clase = p[1], Vida = F(2), Velocidad = F(3), Vision = F(4), Dano = 8f, Probabilidad = 1f, Frases = new List<string> { "hola" }, FrasesAtaque = new List<string> { "¡toma!" }, FrasesDerrota = new List<string> { "ay" } });
            }
            return r;
        }
        /// <summary>Sala con waja y gente (y lo que se pida), solo con los jugadores y sin que se cansen ni se duerman.</summary>
        static Sala Nueva(int jugadores, IMundo mundo = null, params Modulo[] mas)
        {
            Sala s = new Sala(mundo ?? new MundoPlano(), Fichas(), 7); s.Termino = () => false; s.Con(new ModuloWaja()); foreach (Modulo m in mas) s.Con(m); s.Con(new ModuloGente());
            for (int i = 0; i < jugadores; i++) s.Entrar("J" + i); s.Empezar(7); while (s.Fase == Fase.Intro) s.Avanzar();
            for (int i = s.Monitos.Count - 1; i >= 0; i--) if (s.Monitos[i].Jugador < 0) s.Monitos.RemoveAt(i); foreach (Monito m in s.Monitos) m.Curadera = 20f; return s;
        }
        static Monito En(Sala s, int slot, V2 p) { Monito m = s.MonitoDe(slot); s.Mandar(m, p); return m; }
        /// <summary>Corre esos segundos con todos quietos mirando hacia rumbo; nadie se duerme ni se le pasa el copete si se pide.</summary>
        static void Esperar(Sala s, float seg, float rumbo = 0f, Action antes = null)
        {
            Armar.Correr(s, seg, () => { foreach (Monito m in s.Monitos) { m.Sueno = 0f; m.Quieto = 0f; } for (int i = 0; i < 4; i++) if (s.MonitoDe(i) != null) s.Entrada(i, new Entrada { Rumbo = rumbo }); if (antes != null) antes(); });
        }
        /// <summary>Aprieta X: manda "wajear" y avanza un tick.</summary>
        static void Wajear(Sala s, int slot, float rumbo) { s.Mensaje(slot, new MensajeCliente { Tipo = "wajear" }); s.Entrada(slot, new Entrada { Rumbo = rumbo }); s.Avanzar(); }
        static bool Toast(Sala s, string parte) { foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Toast && e.Txt != null && e.Txt.Contains(parte)) return true; return false; }
        static Npc Testigo(Sala s, string id, V2 p, float rumbo) { Npc n = s.CrearNpc(id, p, rumbo); s.Avanzar(); return n; }
        /// <summary>Pasa el primer minuto: antes no llegan pacos.</summary>
        static void Minuto(Sala s) { Esperar(s, ModuloWaja.PrimerMinuto + 1f); }

        [Prueba] static void SinTestigosSeWajeaDePie()
        {
            Sala s = Nueva(1); ModuloWaja w = s.Mod<ModuloWaja>(); Monito m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; s.Avanzar(); int botadas = m.Botadas;
            Wajear(s, 0, Mate.PI * 0.5f); Ver.Si(m.Wajas == 1 && m.Botadas == botadas && m.Mov.Estado != Estado.Flop, "wajea sin caerse: " + m.Wajas + " " + m.Mov.Estado);
            Ver.Si(m.Curadera < 95f - Reglas.WajaBaja + 1f, "baja la curadera: " + m.Curadera); Ver.Si(Toast(s, "Nadie te vio"), "avisa que nadie lo vio");
            Objeto c = s.Objetos.Find(o => o.Tipo == TipoObjeto.Vomito && o.Dueno == m.Id); Ver.Si(c != null && c.Pos.X > m.Pos.X + 0.5f, "deja el charco hacia donde mira");
            int etapa; Ver.Si(w.Llamado(m, out etapa) < 0f && etapa == -1, "nadie llama a los pacos"); Esperar(s, 2f); Ver.Si(m.Mov.Estado == Estado.DePie && m.Botadas == botadas, "sigue de pie");
        }
        [Prueba] static void SinCopeteNoSePuede()
        {
            Sala s = Nueva(1); Monito m = En(s, 0, new V2(0, -100)); m.Curadera = 85f; Wajear(s, 0, 0f); Ver.Si(m.Wajas == 0 && Toast(s, "Todavía no"), "con 85 no: " + m.Wajas);
            m.Curadera = 95f; s.Mandar(m, new V2(0, -100)); m.Mov.Estado = Estado.EnAuto; Wajear(s, 0, 0f); Ver.Si(m.Wajas == 0, "arriba de un auto no"); m.Mov.Estado = Estado.DePie;
            Ver.Si(ModuloWaja.Puede(m), "de pie y con 95 sí se puede");
        }
        [Prueba] static void ConTestigoLaTiendaNoVende()
        {
            Sala s = Nueva(1, null, new ModuloLugares()); Monito m = En(s, 0, new V2(60, 26)); s.DarPlata(m, 10); m.Curadera = 95f;
            Npc cajero = Testigo(s, "cajero_pronto", new V2(60, 30), Mate.PI); Interactuable copec = s.Interactuables.Find(i => i.Tipo == "tienda" && i.LugarId == "copec_pronto"), farmacia = s.Interactuables.Find(i => i.Tipo == "tienda" && i.LugarId == "farmacia");
            Ver.Si(copec != null && farmacia != null, "hay dos tiendas"); Ver.Si(copec.Texto(m) == "Comprar en Pronto Copec", "antes vende: " + copec.Texto(m));
            Wajear(s, 0, 0f); Ver.Si(m.Wajas == 1, "wajeó"); Ver.Si(Toast(s, "Te vio la cajero_pronto") && Toast(s, "ya no te vende"), "avisa quién lo vio y qué pasa");
            Ver.Si(s.NoAtiende(m, cajero) && s.NoAtiende(m, null, "copec_pronto"), "el cajero y su caja quedan con la escoba"); Ver.Si(!s.NoAtiende(m, null, "farmacia"), "la farmacia no lo vio");
            Esperar(s, 1f); Ver.Si(copec.Texto(m) == "No te atienden: te vieron wajear", "la caja lo dice: " + copec.Texto(m));
            s.Eventos.Clear(); copec.Hacer(m); Ver.Si(!s.Eventos.Exists(e => e.Tipo == TipoEvento.Tienda) && Toast(s, "No te atienden"), "no le abre la tienda");
            s.Mensaje(0, new MensajeCliente { Tipo = "tienda", Txt = "agua", A = copec.Id }); Ver.Si(Toast(s, "No te atienden") && m.Plata == 10, "ni comprando a la mala");
            s.Mandar(m, new V2(-50, 25)); s.Eventos.Clear(); farmacia.Hacer(m); Ver.Si(s.Eventos.Exists(e => e.Tipo == TipoEvento.Tienda), "en la farmacia sí le venden");
        }
        [Prueba] static void EscondidoNoTraeProblemas()
        {
            MundoMuros muro = new MundoMuros(); muro.Muro(-6, -97, 6, -95.5f); Sala s = Nueva(1, muro); ModuloWaja w = s.Mod<ModuloWaja>(); Monito m = En(s, 0, new V2(0, -100)); m.Curadera = 95f;
            Npc n = Testigo(s, "cajera_mcdo", new V2(0, -92), Mate.PI); Wajear(s, 0, Mate.PI); int etapa;
            Ver.Si(m.Wajas == 1 && !s.NoAtiende(m, n) && w.Llamado(m, out etapa) < 0f && Toast(s, "Nadie te vio"), "detrás del muro nadie lo ve");
            s = Nueva(1); w = s.Mod<ModuloWaja>(); m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; n = Testigo(s, "cajera_mcdo", new V2(0, -92), Mate.PI); Wajear(s, 0, Mate.PI);
            Ver.Si(s.NoAtiende(m, n) && w.Llamado(m, out etapa) >= 0f && etapa == ModuloWaja.Llamando, "a la vista, sí: escoba y llamada");
            s = Nueva(1); m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; n = Testigo(s, "cajera_mcdo", new V2(0, -60), Mate.PI); Wajear(s, 0, Mate.PI); Ver.Si(!s.NoAtiende(m, n), "a 40 m no alcanza a ver");
            s = Nueva(1); m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; n = Testigo(s, "del_cobs", new V2(0, -95), Mate.PI); Wajear(s, 0, Mate.PI); Ver.Si(!s.NoAtiende(m, n) && Toast(s, "aplaudieron"), "los curados celebran");
        }
        [Prueba] static void LosPacosLleganYTeParan()
        {
            Sala s = Nueva(1); ModuloWaja w = s.Mod<ModuloWaja>(); Monito m = En(s, 0, new V2(0, -100)); s.DarPlata(m, 10); Minuto(s); m.Curadera = 95f;
            Npc n = Testigo(s, "cajera_mcdo", new V2(0, -94), Mate.PI); Wajear(s, 0, Mate.PI); int etapa; float t = 0f; Npc paco = null;
            Esperar(s, 70f, Mate.PI, () => { if (paco == null) { t += Reglas.Dt; paco = w.PacoDe(m); } });
            Ver.Si(paco != null && t > ModuloWaja.Llamada - 2f && t < ModuloWaja.Llamada + 3f, "con un testigo llegan a los ~40 s: " + t);
            Ver.Si(V2.Dist(paco.Pos.XZ, m.Pos.XZ) > 20f || m.Tiene("pase"), "aparecen a la vuelta, no encima");
            bool paro = false; Esperar(s, 40f, Mate.PI, () => { paro |= m.Tiene("pase") || m.Plata < 10 || s.Eventos.Exists(e => e.Txt == "linea"); });
            Ver.Si(paro, "lo encuentran y lo paran: pase " + m.Tiene("pase") + " plata " + m.Plata + " " + paco.EstadoIA); Esperar(s, 25f, Mate.PI); w.Llamado(m, out etapa);
            Ver.Si(etapa == -1 || etapa == ModuloWaja.SeVan, "y se van: " + etapa); Ver.Si(s.NoAtiende(m, n), "la cajera sigue enojada");
        }
        [Prueba] static void SiTeEscondesSeRinden()
        {
            MundoMuros caja = new MundoMuros(); caja.Muro(36, -104, 44, -103.5f).Muro(36, -96.5f, 44, -96).Muro(36, -104, 36.5f, -96).Muro(43.5f, -104, 44, -96);
            Sala s = Nueva(1, caja); ModuloWaja w = s.Mod<ModuloWaja>(); Monito m = En(s, 0, new V2(0, -100)); s.DarPlata(m, 10); Minuto(s); m.Curadera = 95f; Testigo(s, "cajera_mcdo", new V2(0, -94), Mate.PI); Wajear(s, 0, Mate.PI);
            s.Mandar(m, new V2(40, -100)); bool llegaron = false, perdieron = false; int etapa;
            Esperar(s, 80f, Mate.PI, () => { llegaron |= w.PacoDe(m) != null; perdieron |= Toast(s, "te perdieron la pista"); });
            w.Llamado(m, out etapa); Ver.Si(llegaron && perdieron && !m.Tiene("pase") && m.Plata == 10 && etapa == -1, "llegan, no lo encuentran y se van: " + llegaron + " " + perdieron + " " + etapa);
        }
        [Prueba] static void MasTestigosLleganMasRapido()
        {
            float[] t = new float[2]; string[][] quienes = { new[] { "cajera_mcdo" }, new[] { "cajera_mcdo", "tia_completo", "farmaceutica" } };
            for (int k = 0; k < 2; k++)
            {
                Sala s = Nueva(1); ModuloWaja w = s.Mod<ModuloWaja>(); Monito m = En(s, 0, new V2(0, -100)); Minuto(s); m.Curadera = 95f;
                for (int i = 0; i < quienes[k].Length; i++) Testigo(s, quienes[k][i], new V2(-4 + i * 4, -94), Mate.PI);
                Wajear(s, 0, Mate.PI); bool llego = false; Esperar(s, 60f, Mate.PI, () => { if (!llego) { t[k] += Reglas.Dt; llego = w.PacoDe(m) != null; } });
                Ver.Si(llego, quienes[k].Length + " testigos: llegan");
            }
            Ver.Si(t[1] < t[0] * 0.5f, "con tres llegan mucho antes: " + t[0] + " contra " + t[1]);
            Sala q = Nueva(1); ModuloWaja z = q.Mod<ModuloWaja>(); Monito y = En(q, 0, new V2(0, -100)); Minuto(q); y.Curadera = 95f; Npc seg = Testigo(q, "segurito", new V2(0, -97.6f), Mate.PI); Wajear(q, 0, Mate.PI);
            float tp = 0f; bool ya = false; Esperar(q, 40f, Mate.PI, () => { if (!ya) { tp += Reglas.Dt; ya = z.PacoDe(y) != null; } });
            Ver.Si(!q.NoAtiende(y, seg) && ya && tp < ModuloWaja.Llamada / 2f, "el segurito no vende nada, pero llama al tiro: " + tp);
        }
        [Prueba] static void NiEnElPrimerMinutoNiEnLaDisco()
        {
            Sala s = Nueva(1); ModuloWaja w = s.Mod<ModuloWaja>(); Monito m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; Testigo(s, "cajera_mcdo", new V2(0, -94), Mate.PI); Testigo(s, "tia_completo", new V2(3, -94), Mate.PI); Wajear(s, 0, Mate.PI);
            bool antes = false; Esperar(s, ModuloWaja.PrimerMinuto - 2f - s.TFase, Mate.PI, () => antes |= w.PacoDe(m) != null); Ver.Si(!antes, "en el primer minuto no llegan");
            Esperar(s, 4f, Mate.PI); Ver.Si(w.PacoDe(m) != null, "pasado el minuto, sí");
            s = Nueva(1); w = s.Mod<ModuloWaja>(); m = En(s, 0, new V2(0, 40)); Minuto(s); m.Curadera = 95f; Testigo(s, "cajera_mcdo", new V2(0, 46), Mate.PI); Wajear(s, 0, Mate.PI);
            bool cerca = false; Esperar(s, 70f, Mate.PI, () => cerca |= w.PacoDe(m) != null); Ver.Si(!cerca && s.Npcs.FindAll(x => x.Ficha.Id == "pacos").Count == 0, "a 30 m de la disco no vienen"); int etapa; Esperar(s, 70f, Mate.PI); Ver.Si(w.Llamado(m, out etapa) < 0f, "y al rato cortan la llamada: " + etapa);
        }
        [Prueba] static void ElCharcoBotaALaEnemiga()
        {
            Sala s = Nueva(1); Monito m = En(s, 0, new V2(0, -100)); m.VidaMax = m.Vida = 900f; m.Curadera = 95f; Npc a = Testigo(s, "matona", new V2(0, -98.4f), Mate.PI);
            Wajear(s, 0, 0f); Ver.Si(a.Mov.Estado == Estado.Flop || a.Tiene("aturdido"), "la que está al frente resbala: " + a.Mov.Estado); Ver.Si(Toast(s, "se resbaló en tu waja"), "y se avisa");
            Objeto c = s.Objetos.Find(o => o.Tipo == TipoObjeto.Vomito && o.Dueno == m.Id); a.Borrar = true; s.Mandar(m, new V2(0, -104)); Npc b = Testigo(s, "matona", new V2(0, -91), Mate.PI); bool cayo = false;
            Esperar(s, 8f, 0f, () => cayo |= b.Mov.Estado == Estado.Flop && V2.Dist(b.Pos.XZ, c.Pos.XZ) < 4f); Ver.Si(cayo, "la que viene después se resbala en el charco");
            s = Nueva(1); m = En(s, 0, new V2(0, -100)); m.VidaMax = m.Vida = 900f; m.Curadera = 95f; Npc j = Testigo(s, "rena", new V2(0, -98), Mate.PI); Wajear(s, 0, 0f); Ver.Si(j.Tiene("aturdido"), "a la jefa la marea");
            s = Nueva(1); m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; Npc v = Testigo(s, "vieja_en_bata", new V2(0, -98.5f), Mate.PI); Wajear(s, 0, 0f); Ver.Si(v.Mov.Estado != Estado.Flop && !v.Tiene("aturdido") && s.Eventos.Exists(e => e.Tipo == TipoEvento.Decir && e.A == v.Id), "la Vieja del Pepo no se ensucia: reta");
        }
        [Prueba] static void AlAmigoDeAlFrenteLeCaeEncima()
        {
            Sala s = Nueva(2); Monito a = En(s, 0, new V2(0, -100)), b = En(s, 1, new V2(0, -98.8f)); a.Curadera = 95f; b.Curadera = 20f; s.Avanzar(); Wajear(s, 0, 0f);
            Ver.Si(b.Mov.Estado == Estado.Flop && Toast(s, "te wajeó encima"), "al de al frente lo bota: " + b.Mov.Estado);
        }
        [Prueba] static void LaMinaNoTePesca()
        {
            for (int k = 0; k < 2; k++)
            {
                Sala s = Nueva(1); Monito m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; Npc ex = Testigo(s, "la_ex", new V2(0, -97.6f), Mate.PI); if (k == 1) Wajear(s, 0, Mate.PI);
                bool pesco = false; Esperar(s, 25f, 0f, () => { pesco |= ex.Objetivo == m.Id && (ex.EstadoIA == Ia.Persigue || ex.EstadoIA == Ia.Conversa); if (m.Curadera > 80f) m.Curadera = 80f; });
                Ver.Si(k == 0 ? pesco : !pesco && s.NoAtiende(m, ex), k == 0 ? "sin wajear la ex lo busca" : "después de verlo wajear, no lo pesca");
            }
            Sala q = Nueva(1); Monito y = En(q, 0, new V2(0, -100)); y.Curadera = 95f; Npc e2 = Testigo(q, "la_ex", new V2(0, -91), Mate.PI); bool tras = false;
            Esperar(q, 25f, 0f, () => { if (!tras && e2.Objetivo == y.Id && (e2.EstadoIA == Ia.Persigue || e2.EstadoIA == Ia.Conversa)) { tras = true; q.Mensaje(0, new MensajeCliente { Tipo = "wajear" }); } y.Curadera = Math.Max(y.Curadera, tras ? 0f : 95f); });
            Ver.Si(tras && e2.Objetivo != y.Id && (e2.EstadoIA == Ia.SeVa || e2.Borrar), "la que venía detrás de él se va: " + e2.EstadoIA);
        }
        [Prueba] static void LaTiaNoTeVendeNiTeOfrece()
        {
            Sala s = Nueva(1, null, new ModuloLugares()); Monito m = En(s, 0, new V2(0, -100)); s.DarPlata(m, 10); m.Curadera = 95f; Npc t = Testigo(s, "tia_completo", new V2(0, -98), Mate.PI); Esperar(s, 1.5f, Mate.PI);
            Interactuable caja = s.Interactuables.Find(i => i.Tipo == "tienda" && i.Sigue == t.Id); Ver.Si(caja != null && caja.Texto(m) == "Comprarle a La tia_completo", "antes le vende: " + (caja != null ? caja.Texto(m) : "sin caja"));
            Wajear(s, 0, 0f); Esperar(s, 1f, Mate.PI); Ver.Si(caja.Texto(m) == "No te atienden: te vieron wajear", "después no: " + caja.Texto(m));
        }
        [Prueba] static void ElFavorNoSeHace()
        {
            Sala s = Nueva(1, null, new ModuloFavores()); Monito m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; Npc n = Testigo(s, "cajera_mcdo", new V2(0, -98), Mate.PI);
            Ver.Si(s.Mod<ModuloFavores>().Forzar(n), "la cajera pide su firma"); Interactuable f = s.Interactuables.Find(i => i.Tipo == "favor" && i.Sigue == n.Id); string antes = f != null ? f.Texto(m) : null;
            Ver.Si(antes != null && !antes.Contains("wajear"), "antes se puede: " + antes); Wajear(s, 0, 0f); Ver.Si(f.Texto(m) == "No te pesca: te vio wajear", "después no te pesca: " + f.Texto(m));
            s.Eventos.Clear(); f.Hacer(m); Ver.Si(Toast(s, "No te pesca") && s.Mod<ModuloFavores>().Hechos == 0, "y apretar no sirve");
        }
        [Prueba] static void AdentroDelMcDoLaCajeraTeVe()
        {
            MundoConInteriores w = new MundoConInteriores(new MundoAvenida()); Sala s = new Sala(w, Simulador.Fichas(), 5); s.Termino = () => false; ModuloParadas p = new ModuloParadas { Autopiloto = x => false };
            s.Con(new ModuloLugares()).Con(new ModuloWaja()).Con(new ModuloGente()).Con(p); s.Entrar("J"); s.Empezar(5); while (s.Fase == Fase.Intro) s.Avanzar(); foreach (Monito x in s.Monitos) if (x.Jugador < 0) { x.Llego = true; x.Mov.Estado = Estado.Adentro; }
            Monito m = s.MonitoDe(0); LocalInterior l = w.Local("mcdonalds"); s.Mandar(m, l.Afuera); Ver.Si(p.Entrar(m, l), "entra al McDo"); Esperar(s, 1.5f);
            Npc cajera = s.Npcs.Find(n => n.Ficha.Id == "cajera_mcdo" && !n.Borrar); Interactuable caja = s.Interactuables.Find(i => i.Tipo == "caja" && i.LugarId == l.Lugar.Id && !i.Borrar); MisionParada mi = p.Mision("mcdo");
            Ver.Si(cajera != null && caja != null && mi != null, "hay cajera, caja y misión"); Ver.Si(caja.Texto(m) != null && !caja.Texto(m).Contains("wajear") && mi.Disponible(m), "antes atienden: " + caja.Texto(m));
            V2 h = (m.Pos.XZ - cajera.Pos.XZ).Normal; m.Poner(w.CaminableEn(cajera.Pos + (h * 2.2f).Con(0f))); m.Mov.EnSuelo = true; m.Curadera = 95f; s.Avanzar(); Wajear(s, 0, Mate.Rumbo(cajera.Pos.XZ - m.Pos.XZ));
            Ver.Si(m.Wajas == 1 && s.NoAtiende(m, cajera) && s.NoAtiende(m, null, l.Lugar.Id), "la cajera lo vio y el McDo no lo atiende");
            Ver.Si(caja.Texto(m) == "No te atienden: te vieron wajear" && !mi.Disponible(m), "ni la caja ni la misión: " + caja.Texto(m));
            Ver.Si(s.Interactuables.Exists(i => !i.Borrar && i.Tipo == "parada" && i.Texto(m) == "No te atienden: te vieron wajear"), "la misión lo dice donde se parte");
        }
        [Prueba] static void ElDeLaMaquinaWajeaCuandoNadieMira()
        {
            Sala s = Nueva(1); En(s, 0, new V2(-60, -100)); Monito ia = s.NuevoMonito(s.Fichas.Jugables[5]); s.Mandar(ia, new V2(40, -100)); ia.Curadera = 95f; ia.Waja = 0.5f; int b = ia.Botadas;
            Esperar(s, 1f); Ver.Si(ia.Wajas == 1 && ia.Botadas == b, "solo y al borde, waja de pie: " + ia.Wajas + " " + ia.Botadas);
            s = Nueva(1); En(s, 0, new V2(-60, -100)); ia = s.NuevoMonito(s.Fichas.Jugables[5]); s.Mandar(ia, new V2(40, -100)); Testigo(s, "cajera_mcdo", new V2(40, -96), Mate.PI); ia.Curadera = 95f; ia.Waja = 0.5f; b = ia.Botadas;
            Esperar(s, 4f); Ver.Si(ia.Wajas >= 1 && ia.Botadas > b, "con gente mirando se aguanta (y se le sale igual): " + ia.Wajas + " " + ia.Botadas);
        }
        [Prueba] static void LaHudSabeQuienTeVe()
        {
            Sala s = Nueva(1); Monito m = En(s, 0, new V2(0, -100)); m.Curadera = 95f; float ojos = -1f;
            Esperar(s, 1f, 0f, () => { foreach (Evento e in s.Eventos) if (e.Txt == "waja_ojos" && e.Para == 0) ojos = e.N; }); Ver.Si(ojos == 0f, "nadie: " + ojos);
            Testigo(s, "cajera_mcdo", new V2(0, -94), Mate.PI); Testigo(s, "quiltro", new V2(2, -96), Mate.PI); Esperar(s, 1f, 0f, () => { foreach (Evento e in s.Eventos) if (e.Txt == "waja_ojos" && e.Para == 0) ojos = e.N; }); Ver.Si(ojos == 1f, "la cajera sí, el quiltro no: " + ojos);
            bool pacos = false; m.Curadera = 95f; Wajear(s, 0, 0f); Esperar(s, 2f, 0f, () => { foreach (Evento e in s.Eventos) pacos |= e.Txt == "waja_pacos" && e.Para == 0 && e.B == ModuloWaja.Llamando; }); Ver.Si(pacos, "y cómo va la llamada");
        }
        [Prueba] static void EnElPuebloDeVerdad()
        {
            foreach (int sem in new[] { 1, 5 })
            {
                Sala s = FabricaSala.Nueva(Simulador.Mundo(), Simulador.Fichas(), sem); List<Exception> fallas = new List<Exception>(); s.AlFallar = x => fallas.Add(x); s.Entrar("J"); s.Empezar(sem); while (s.Fase == Fase.Intro) s.Avanzar();
                ModuloWaja w = s.Mod<ModuloWaja>(); Monito m = s.MonitoDe(0); m.VidaMax = m.Vida = 99999f; s.DarPlata(m, 10); Lugar c = s.Mundo.BuscarLugar("candelaria"); V2 p = s.Mundo.Caminable(s.Mundo.PuntoCalle(s.Azar, c.Entrada, 220f, 300f));
                Armar.Correr(s, ModuloWaja.PrimerMinuto + 1f, () => { m.Sueno = 0f; m.Quieto = 0f; m.Vida = m.VidaMax; s.Mandar(m, p); s.Entrada(0, new Entrada()); });
                Npc t = s.CrearNpc("cajera_mcdo", s.Mundo.Caminable(p + new V2(0f, 3f)), Mate.PI); t.Mente = new object(); t.Dueno = -1; m.Curadera = 95f; s.Avanzar(); Wajear(s, 0, 0f);
                Ver.Si(m.Wajas == 1 && s.NoAtiende(m, t), sem + ": la cajera lo vio en " + p); int partes = 0; bool llegaron = false;
                Armar.Correr(s, 90f, () => { m.Sueno = 0f; m.Quieto = 0f; m.Vida = m.VidaMax; s.Entrada(0, new Entrada()); llegaron |= w.PacoDe(m) != null; foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Toast && e.Para == 0 && e.Txt.StartsWith("Parte de")) partes++; });
                int etapa; w.Llamado(m, out etapa); Ver.Si(llegaron && m.Tiene("pase") && partes == 1 && etapa == -1, sem + ": llegan por las calles, lo paran una vez y se van: " + llegaron + " " + partes + " " + etapa); Ver.Si(fallas.Count == 0, sem + ": sin fallas " + (fallas.Count > 0 ? fallas[0].ToString() : ""));
            }
        }
        [Prueba] static void ArmadaEnLaFabrica()
        {
            Sala s = FabricaSala.Nueva(new MundoPlano(), Armar.Fichas(), 3); Ver.Si(s.Mod<ModuloWaja>() != null && s.Escoba != null, "la fábrica la trae y la sala pregunta por la escoba");
        }
    }
}
