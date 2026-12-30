using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande
{
    /// <summary>
    /// El esqueleto de la run: a que casa se va, donde estan las llaves, la reja, la llegada, el sol, el final y los premios.
    /// Este archivo: armar la run, llaves, sol y termino. Las rejas estan en ModuloReja.Puertas y los sin cuerpo en ModuloReja.Fantasmas.
    /// </summary>
    public sealed partial class ModuloReja : Modulo
    {
        const float ProbPerdidas = 0.6f, LargoIdeal = 750f, LargoAncho = 250f, RadioJefa = 50f;
        const float DanoSol = 3f, CorteSol = 150f, CorteRun = 1200f, EsperaFinal = 2f, EsperaTodosBotados = 8f;

        byte[] rejas = new byte[0];
        /// <summary>Estado de cada reja, por indice de casa: 0 cerrada, 1 abriendo, 2 abierta. Va tal cual en EstadoRun.Rejas.</summary>
        public byte[] Rejas { get { return rejas; } }
        /// <summary>Si la run partio sin que nadie tuviera las llaves.</summary>
        public bool LlavesPerdidas { get; private set; }
        /// <summary>Donde quedaron, o null si alguien las tenia.</summary>
        public Lugar LugarLlaves { get; private set; }
        /// <summary>Las llaves botadas en el suelo, o null.</summary>
        public Objeto LlavesBotadas { get; private set; }
        /// <summary>Metros por calle desde Candelaria hasta la reja del destino.</summary>
        public float LargoVuelta { get; private set; }
        public readonly List<Cuenta> Cuentas = new List<Cuenta>();

        struct Mensaje { public float T; public string Txt; }
        readonly List<Mensaje> porMandar = new List<Mensaje>(); readonly List<V2> ruta = new List<V2>(); readonly List<float> pesos = new List<float>();
        readonly int[] ultimas = { -1, -1, -1 };          // destinos de las runs anteriores
        bool llavesAdentro, solAfuera, cerrada; float tFin, tBotados, tSol, tDano, tLento; int avisoHora, llegados, muertos;

        protected override void AlConectar()
        {
            rejas = new byte[S.Mundo.Casas.Count]; S.Termino = Fin;
            S.AlMensaje += Recibir; S.AlAviso += Anotar; S.AlLlegar += AlLlegar;
            S.AlCaer += (m, q, c) => { if (m.ConLlaves) BotarLlaves(m); };
            S.AlMorir += (m, q, c) => { if (m.ConLlaves) BotarLlaves(m); Cuenta k = De(m); k.OrdenMuerte = ++muertos; k.CausaMuerte = c ?? ""; if (c == CausaSol) k.Sol = 1; };
            S.AlHerir += (v, q, d, c) => { Monito m = v as Monito; if (m == null || c == null) return; if (c == CausaSol) De(m).DanoSol += d; else if (c.Contains("Mapocho")) De(m).Chapuzones++; };
        }

        public override void TerminarRun()
        {
            Cuentas.Clear(); puertas.Clear(); porMandar.Clear(); Array.Clear(rejas, 0, rejas.Length); Array.Clear(sinCuerpo, 0, sinCuerpo.Length); Array.Clear(esperaSusto, 0, esperaSusto.Length); Array.Clear(esperaFrase, 0, esperaFrase.Length);
            LugarLlaves = null; LlavesBotadas = null; LlavesPerdidas = llavesAdentro = solAfuera = cerrada = false; tFin = tBotados = tSol = tDano = tLento = 0f; avisoHora = llegados = muertos = 0; LargoVuelta = 0f;
        }

        public override void IniciarRun()
        {
            foreach (Monito m in S.Monitos) Cuentas.Add(new Cuenta { M = m, Slot = m.Jugador });
            int d = ElegirDestino(); S.Run.CasaDestino = d; if (d < 0) return;          // mapa sin casas: solo queda esperar el sol
            ultimas[2] = ultimas[1]; ultimas[1] = ultimas[0]; ultimas[0] = d;
            Registrar(d, true);
            foreach (Monito m in S.Monitos) { int i = CasaDe(m); if (i >= 0 && i != d) Registrar(i, false); }
            ElegirLlaves(S.Mundo.Casas[d]);
        }

        // ---------- destino ----------
        V2 Partida() { Lugar c = S.Mundo.BuscarLugar("candelaria"); return c != null ? c.Entrada : S.Monitos.Count > 0 ? S.Monitos[0].Pos.XZ : new V2(0, 0); }
        static bool EsCasaDe(CasaAmigo c, string ficha) { return string.Equals(c.Apodo, ficha, StringComparison.OrdinalIgnoreCase); }
        int CasaDe(Monito m) { IList<CasaAmigo> l = S.Mundo.Casas; for (int i = 0; i < l.Count; i++) if (EsCasaDe(l[i], m.Ficha.Id)) return i; return -1; }
        /// <summary>Metros por calle, o -1 si no hay como llegar.</summary>
        float Largo(V2 de, V2 a)
        {
            if (!S.Mundo.Ruta(de, a, ruta, ModoRuta.Calle)) return -1f;
            float l = 0f; V2 p = de; for (int i = 0; i < ruta.Count; i++) { l += V2.Dist(p, ruta[i]); p = ruta[i]; } return l;
        }
        /// <summary>Casa de alguien del grupo; si nadie tiene casa en el mapa, la de un caido en el proceso, y si no, cualquiera.</summary>
        int ElegirDestino()
        {
            IList<CasaAmigo> l = S.Mundo.Casas; if (l.Count == 0) return -1; V2 ini = Partida();
            for (int vuelta = 0; vuelta < 3; vuelta++)
            {
                pesos.Clear(); float suma = 0f;
                for (int i = 0; i < l.Count; i++)
                {
                    float w = vuelta == 0 ? DelGrupo(l[i]) : vuelta == 1 ? (Caido(l[i]) ? 1f : 0f) : 1f;
                    if (w > 0f)
                    {
                        float d = Largo(ini, l[i].Reja), x = (d - LargoIdeal) / LargoAncho; w *= d < 0f ? 0.001f : 0.05f + (float)Math.Exp(-x * x);
                        w *= i == ultimas[0] ? 0.06f : i == ultimas[1] ? 0.4f : i == ultimas[2] ? 0.7f : 1f;
                    }
                    pesos.Add(w); suma += w;
                }
                if (suma <= 0f) continue;
                int r = S.Azar.Peso(pesos); while (pesos[r] <= 0f) r = (r + 1) % l.Count;
                LargoVuelta = Math.Max(0f, Largo(ini, l[r].Reja)); return r;
            }
            return 0;
        }
        float DelGrupo(CasaAmigo c) { foreach (Monito m in S.Monitos) if (EsCasaDe(c, m.Ficha.Id)) return m.Jugador >= 0 ? 1.35f : 1f; return 0f; }
        bool Caido(CasaAmigo c) { foreach (string s in S.Run.Caidos) { int k = s.IndexOf('|'); if (EsCasaDe(c, k < 0 ? s : s.Substring(0, k))) return true; } return false; }

        // ---------- llaves ----------
        void ElegirLlaves(CasaAmigo casa)
        {
            LlavesPerdidas = S.Azar.Prob(ProbPerdidas); Lugar l = LlavesPerdidas ? BuscarDonde(casa) : null;
            if (l == null)
            {
                LlavesPerdidas = false; Monito m = null; foreach (Monito x in S.Monitos) if (EsCasaDe(casa, x.Ficha.Id)) m = x;
                if (m == null || S.Azar.Prob(0.3f)) m = S.Azar.Uno(S.Monitos);
                m.ConLlaves = true; Encolar(4f, m.Ficha.Nombre + ": " + S.Azar.Uno(TextosReja.LasTengo)); return;
            }
            LugarLlaves = l; V2 f = Mate.Dir(l.RumboEntrada), p = S.Mundo.Caminable(l.Entrada + f * 1.4f + f.Derecha * S.Azar.Entre(-1.2f, 1.2f));
            DejarLlaves(p.Con(S.Mundo.Suelo(p.X, p.Z, 3f)), l.Id); PlanearPistas(l);
        }
        /// <summary>Un lugar con funcion "llaves" que no obligue a cruzar todo el pueblo.</summary>
        Lugar BuscarDonde(CasaAmigo casa)
        {
            IList<Lugar> l = S.Mundo.Lugares; V2 ini = Partida(); float directo = V2.Dist(ini, casa.Reja);
            foreach (string f in new[] { "llaves", "compra", "" })
            {
                pesos.Clear(); float suma = 0f;
                for (int i = 0; i < l.Count; i++)
                {
                    float w = 0f, a = V2.Dist(ini, l[i].Entrada), b = V2.Dist(l[i].Entrada, casa.Reja);
                    if ((f == "" || l[i].Hace(f)) && a > 35f && b > 35f) { float x = (a + b - directo) / 260f; w = 0.02f + (float)Math.Exp(-x * x); }
                    pesos.Add(w); suma += w;
                }
                for (int intento = 0; intento < 6 && suma > 0.001f; intento++)
                {
                    int k = S.Azar.Peso(pesos); if (pesos[k] <= 0f) continue;
                    if (Largo(ini, l[k].Entrada) >= 0f) return l[k]; suma -= pesos[k]; pesos[k] = 0f;
                }
            }
            return null;
        }
        void DejarLlaves(V3 pos, string lugar)
        {
            Objeto o = S.CrearObjeto(TipoObjeto.Llaves, pos, -1f, 0, "llaves"); LlavesBotadas = o;
            Interactuable i = S.Interactua("llaves", pos, 1.8f, 0.5f, m => "Agarrar las llaves", m => Tomar(m, o)); i.Sigue = o.Id; i.LugarId = lugar; i.Prioridad = 1;
        }
        void Tomar(Monito m, Objeto o)
        {
            if (LlavesBotadas != o) return; LlavesBotadas = null; o.Borrar = true; m.ConLlaves = true; De(m).Llaves++;
            foreach (Interactuable i in S.Interactuables) if (i.Tipo == "llaves") i.Borrar = true;
            porMandar.Clear(); S.Sonido("magia", m.Pos); S.Visual("chispas", m.Pos, 1f, m.Id); S.Toast(-1, m.Ficha.Nombre + " encontró las llaves", 1); S.Aviso("encontro_llaves", m, S.Run.CasaDestino.ToString());
        }
        void BotarLlaves(Monito m)
        {
            m.ConLlaves = false; m.Marcar(Marca.ConLlaves, false); V2 p = S.Mundo.Caminable(m.Mov.Pos.XZ);
            DejarLlaves(p.Con(S.Mundo.Suelo(p.X, p.Z, m.Mov.Pos.Y + 1f)), ""); S.Toast(-1, "A " + m.Ficha.Nombre + " se le cayeron las llaves", 2);
        }

        // ---------- telefono ----------
        void Encolar(float t, string txt) { porMandar.Add(new Mensaje { T = t, Txt = "whatsapp|" + TextosReja.Grupo + "|" + txt }); }
        void PlanearPistas(Lugar l)
        {
            FichaJugable a = Pegado(null), b = Pegado(a); float t = 4f; Azar az = S.Azar;
            if (az.Prob(0.25f))                                                        // el primero que escribe no tiene idea
            {
                Lugar malo = null; foreach (Lugar x in S.Mundo.Lugares) if (x != l && x.Hace("compra") && (malo == null || az.Prob(0.4f))) malo = x;
                if (malo != null) { Encolar(t, a.Nombre + ": " + az.Uno(TextosReja.PistaMala).Replace("{l}", malo.Nombre)); t = 16f; Encolar(t, b.Nombre + ": " + az.Uno(TextosReja.Correccion).Replace("{l}", l.Nombre).Replace("{q}", a.Nombre)); }
            }
            if (t < 10f) { string cola = az.Prob(0.5f) && a.Frases.Count > 0 ? ". " + az.Uno(a.Frases) : ""; Encolar(t, a.Nombre + ": " + az.Uno(TextosReja.Pista).Replace("{l}", l.Nombre) + cola); }
            Encolar(170f, b.Nombre + ": " + az.Uno(TextosReja.Apuro).Replace("{l}", l.Nombre));
        }
        /// <summary>Alguien que se quedo en la disco y escribe por el grupo.</summary>
        FichaJugable Pegado(FichaJugable menos)
        {
            foreach (string s in S.Run.Caidos) { int k = s.IndexOf('|'); FichaJugable f = S.Fichas.Jugable(k < 0 ? s : s.Substring(0, k)); if (f != null && f != menos) return f; }
            foreach (Monito m in S.Monitos) if (m.Ficha != menos) return m.Ficha;
            return S.Fichas.Jugables[0];
        }
        void MandarMensajes()
        {
            if (porMandar.Count == 0 || S.TFase < porMandar[0].T) return; Mensaje x = porMandar[0]; porMandar.RemoveAt(0);
            for (int i = 0; i < S.Asientos.Length; i++)
            {
                Asiento a = S.Asientos[i]; if (a == null || a.EsBot) continue; Monito m = S.MonitoDe(i); if (m != null && m.Bateria <= 0f) continue;
                S.Emitir(new Evento { Tipo = TipoEvento.Telefono, Txt = x.Txt, Para = i }); if (m != null) S.Emitir(new Evento { Tipo = TipoEvento.Sonido, Txt = "mensaje", Pos = m.Pos, N = 1f, Para = i });
            }
        }

        // ---------- tick ----------
        public override void Tick(float dt)
        {
            MandarMensajes(); Sol(dt);
            for (int i = 0; i < puertas.Count; i++) TickPuerta(puertas[i], dt);
            TickFantasmas(dt);
            for (int i = 0; i < Cuentas.Count; i++) { Cuenta c = Cuentas[i]; if (c.M.Jugador >= 0) c.Slot = c.M.Jugador; if (c.M.Cargando != 0) c.TCargando += dt; }
            tLento += dt; if (tLento >= 0.25f) { tLento -= 0.25f; Lento(0.25f); }
        }
        /// <summary>Lo que no necesita revisarse 30 veces por segundo.</summary>
        void Lento(float dt)
        {
            bool enPie = false, cercaDeLaPuerta = false; Puerta d = puertas.Count > 0 ? puertas[0] : null;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.Vivo || m.Llego) continue;
                if (m.EnPie) { enPie = true; if (d != null && !d.Llamo && V2.Dist(m.Pos.XZ, d.Casa.Reja) < RadioJefa) LlamarJefa(d, m); }
                else if (Arrastrado(m)) continue;
                else if (d != null && V2.Dist(m.Pos.XZ, d.Casa.Entrada) < 14f && Dentro(d, m.Pos.XZ)) cercaDeLaPuerta = true;
            }
            // todos en el suelo y nadie que los levante: no se hace esperar 35 segundos
            tBotados = enPie || cercaDeLaPuerta || S.NadieEnLaCalle() ? 0f : tBotados + dt;
            if (tBotados > EsperaTodosBotados) Rematar(null);
        }
        /// <summary>Mata a todos los que quedan; primero a los de la IA, para que ningun jugador alcance a tomarlos.</summary>
        void Rematar(string causa)
        {
            for (int vuelta = 0; vuelta < 2; vuelta++) for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Vivo && !m.Llego && (vuelta == 1 || m.Jugador < 0)) S.Matar(m, null, causa ?? m.Causa); }
        }

        const string CausaSol = "caña mortal";
        void Sol(float dt)
        {
            float h = S.Run.Hora;
            if (avisoHora == 0 && h >= 6.5f) { avisoHora = 1; if (h < Reglas.HoraSol) S.Toast(-1, "Son las 6:30: ya cantan los pájaros", 2); }
            if (avisoHora == 1 && h >= Reglas.HoraSol - 0.2f) { avisoHora = 2; if (h < Reglas.HoraSol) S.Toast(-1, "Está aclarando. El sol mata", 2); }
            if (S.TFase > CorteRun) { Rematar("se quedó pegado en la vereda"); return; }
            if (h < Reglas.HoraSol) return;
            if (!solAfuera) { solAfuera = true; tDano = 1f; S.Toast(-1, "Salió el sol: caña mortal", 2); S.Aviso("sol", null); }
            tSol += dt; tDano += dt; if (tSol > CorteSol) { Rematar(CausaSol); return; }
            if (tDano < 1f) return; tDano -= 1f;
            float dano = DanoSol + Math.Max(0f, tSol - 60f) * 0.1f;                    // despues de un minuto pega mas fuerte: nadie se queda a vivir afuera
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.Vivo || m.Llego) continue;
                if (m.Mov.Estado == Estado.Adentro && tSol > 8f) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; S.Toast(m, "Amaneció: se acabó el refugio", 2); }      // de dia no se esconde nadie
                S.Danar(m, null, dano, CausaSol);
            }
        }

        public override void Despues(float dt) { for (int i = 0; i < Cuentas.Count; i++) Trepar(Cuentas[i]); }

        // ---------- final ----------
        /// <summary>Se acaba cuando no queda nadie en la calle, con un respiro para ver la ultima llegada.</summary>
        bool Fin()
        {
            if (!S.NadieEnLaCalle()) { tFin = 0f; return false; }
            tFin += Reglas.Dt; if (tFin < EsperaFinal) return false;
            if (!cerrada) { cerrada = true; Cerrar(); }
            return true;
        }
        void Cerrar()
        {
            InfoRun r = S.Run; r.Premios.Clear(); foreach (Cuenta c in Cuentas) if (c.Slot >= 0 && S.Asientos[c.Slot] == null) c.Slot = -1;      // ese jugador ya se fue
            Premios.Repartir(Cuentas, S.Azar, r.Premios); r.Titular = Titular();
            foreach (string p in r.Premios) { int k = p.IndexOf('|'); S.Emitir(new Evento { Tipo = TipoEvento.Premio, A = int.Parse(p.Substring(0, k), CultureInfo.InvariantCulture), Txt = p.Substring(k + 1), Para = -1 }); }
            S.Emitir(new Evento { Tipo = TipoEvento.Cine, Txt = "final", Para = -1 });
        }
        string Titular()
        {
            int n = 0, t = 0, sol = 0; Monito unico = null, suCasa = null; bool trajoLlaves = !LlavesPerdidas, abrio = false;
            foreach (Cuenta c in Cuentas) { if (!c.Tarde || c.M.Llego) t++; if (c.M.Llego) { n++; unico = c.M; } if (!c.M.Vivo && c.M.Causa == CausaSol) sol++; if (c.SuCasa > 0) suCasa = c.M; if (c.Llaves > 0) trajoLlaves = true; if (c.Abrio > 0 && c.SuCasa == 0) abrio = true; }
            int d = S.Run.CasaDestino; string casa = d < 0 ? "la casa" : "la casa de " + NombreDueno(S.Mundo.Casas[d]);
            List<string> op = new List<string>(n == 0 ? TextosReja.Nadie : n == t ? TextosReja.Todos : n == 1 ? TextosReja.Uno : TextosReja.Varios);
            if (suCasa != null) { op.Clear(); op.AddRange(TextosReja.SuCasa); unico = suCasa; }
            else if (sol >= 2) op.AddRange(TextosReja.Sol);
            else if (n > 1 && !trajoLlaves && abrio) op.AddRange(TextosReja.SinLlaves);
            return S.Azar.Uno(op).Replace("{c}", casa).Replace("{n}", n.ToString()).Replace("{t}", t.ToString()).Replace("{k}", sol.ToString()).Replace("{q}", unico != null ? unico.Ficha.Nombre : "Nadie");
        }
        string NombreDueno(CasaAmigo c) { foreach (FichaJugable f in S.Fichas.Jugables) if (EsCasaDe(c, f.Id)) return f.Nombre; return c.Apodo; }

        // ---------- estadisticas ----------
        public Cuenta De(Monito m)
        {
            for (int i = 0; i < Cuentas.Count; i++) if (Cuentas[i].M == m) return Cuentas[i];
            Cuenta c = new Cuenta { M = m, Slot = m.Jugador, Tarde = true }; Cuentas.Add(c); return c;
        }
        void Anotar(string clave, Entidad quien, string txt)
        {
            Monito m = quien as Monito;
            if (clave == "jefa_cierra" && quien != null) { PortazoDeJefa(quien, txt); return; }
            if (m == null) return;
            switch (clave)
            {
                case "ruido": { float r; if (Numero(txt, out r) && r >= 18f) De(m).Ruidos++; break; }
                case "poder": De(m).Poderes++; break;
                case "subio_uber": De(m).Ubers++; break;
                case "durmio": De(m).Siestas++; break;
            }
        }
        static bool Numero(string t, out float n) { return float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out n); }
        void AlLlegar(Monito m) { Cuenta c = De(m); c.Orden = ++llegados; S.Sonido("victoria", m.Pos, 0.8f); }
    }
}
