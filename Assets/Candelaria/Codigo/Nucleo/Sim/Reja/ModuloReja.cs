using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande
{
    /// <summary>
    /// Las casas: rejas, llaves, muros, acostarse, amanecer, fantasmas y los premios del final. Cada uno vuelve a la casa que quiera; no hay un destino comun.
    /// Este archivo: armar la run, el sol, el termino y los premios. Las rejas estan en ModuloReja.Puertas y los sin cuerpo en ModuloReja.Fantasmas.
    /// </summary>
    public sealed partial class ModuloReja : Modulo
    {
        const float CorteRun = 1200f, EsperaTodosBotados = 8f;

        byte[] rejas = new byte[0];
        /// <summary>Estado de cada reja, por indice de casa: 0 cerrada, 1 abriendo, 2 abierta. Va tal cual en EstadoRun.Rejas.</summary>
        public byte[] Rejas { get { return rejas; } }
        public readonly List<Cuenta> Cuentas = new List<Cuenta>();
        bool solAfuera, cerrada; float tBotados, tSol, tLento; int avisoHora, llegados, muertos;

        protected override void AlConectar()
        {
            rejas = new byte[S.Mundo.Casas.Count];
            S.AlMensaje += Recibir; S.AlAviso += Anotar; S.AlTerminar += Termino;
            S.AlMorir += (m, q, c) => { if (m.Fantasma) return; Cuenta k = De(m); k.OrdenMuerte = ++muertos; k.CausaMuerte = c ?? ""; };
            S.AlHerir += (v, q, d, c) => { Monito m = v as Monito; if (m != null && c != null && c.Contains("Mapocho")) De(m).Chapuzones++; };
        }

        public override void TerminarRun()
        {
            Cuentas.Clear(); puertas.Clear(); Array.Clear(rejas, 0, rejas.Length); Array.Clear(esperaSusto, 0, esperaSusto.Length); Array.Clear(esperaFrase, 0, esperaFrase.Length);
            solAfuera = cerrada = false; tBotados = tSol = tLento = 0f; avisoHora = llegados = muertos = 0;
        }

        public override void IniciarRun()
        {
            foreach (Monito m in S.Monitos) Cuentas.Add(new Cuenta { M = m, Slot = m.Jugador });
            for (int i = 0; i < S.Mundo.Casas.Count; i++) if (!S.Mundo.Casas[i].Afuera) Registrar(i);
        }

        // ---------- tick ----------
        public override void Tick(float dt)
        {
            Sol(dt);
            for (int i = 0; i < puertas.Count; i++) TickPuerta(puertas[i], dt);
            TickFantasmas(dt);
            for (int i = 0; i < Cuentas.Count; i++) { Cuenta c = Cuentas[i]; int s = c.M.Jugador >= 0 ? c.M.Jugador : c.M.SlotDueno; if (s >= 0) c.Slot = s; else if (c.Slot >= 0 && S.Asientos[c.Slot] == null) c.Slot = -1;      // ese jugador se fue: sus premios no son de quien ocupe el puesto
                if (c.M.Cargando != 0) c.TCargando += dt; }
            tLento += dt; if (tLento >= 0.25f) { tLento -= 0.25f; Lento(0.25f); }
        }
        /// <summary>Lo que no necesita revisarse 30 veces por segundo.</summary>
        void Lento(float dt)
        {
            bool enPie = false, cercaDeUnaPuerta = false;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Fantasma || !m.Vivo || m.Llego) continue; if (m.EnPie) { enPie = true; continue; } if (m.Mov.Estado != Estado.Caido || m.CargadoPor != 0) continue;
                for (int k = 0; k < puertas.Count; k++)
                {
                    float d = V2.Dist(m.Pos.XZ, puertas[k].Casa.Entrada); if (d > 14f) continue;
                    if (d < 1.6f) { m.Vida = 1f; S.Llegar(m, puertas[k].Donde); break; }       // el que alcanza la puerta arrastrandose tambien se salva
                    if (Dentro(puertas[k], m.Pos.XZ)) cercaDeUnaPuerta = true;
                }
            }
            // todos en el suelo y nadie que los levante: no se hace esperar 35 segundos
            tBotados = enPie || cercaDeUnaPuerta || S.NadieEnLaCalle() ? 0f : tBotados + dt; if (tBotados > EsperaTodosBotados) Rematar(null);
        }
        /// <summary>Se acabo la noche de todos los que quedan, ahi donde esten; primero la de los amigos de la IA.</summary>
        void Rematar(string causa)
        {
            for (int vuelta = 0; vuelta < 2; vuelta++) for (int i = 0; i < S.Monitos.Count; i++)
                { Monito m = S.Monitos[i]; if (m.Fantasma || !m.Vivo || m.Llego || vuelta == 0 && m.Jugador >= 0) continue; if (m.Mov.Estado == Estado.Caido) S.Matar(m, null, causa ?? m.Causa); else S.Terminar(m, ""); }
        }

        /// <summary>El sol no mata: da sueño (lo cobra la sala). Aca se avisa y se saca a los que seguian escondidos.</summary>
        void Sol(float dt)
        {
            float h = S.Run.Hora;
            if (avisoHora == 0 && h >= 6.5f) { avisoHora = 1; if (h < Reglas.HoraSol) S.Toast(-1, "Son las 6:30: ya cantan los pájaros", 2); }
            if (avisoHora == 1 && h >= Reglas.HoraSol - 0.2f) { avisoHora = 2; if (h < Reglas.HoraSol) S.Toast(-1, "Está aclarando. Con sol da el triple de sueño", 2); }
            if (S.TFase > CorteRun) { Rematar("se quedó pegado en la vereda"); return; }
            if (h < Reglas.HoraSol) return;
            if (!solAfuera) { solAfuera = true; S.Toast(-1, "Salió el sol: caña mortal", 2); S.Aviso("sol", null); }
            tSol += dt; if (tSol < 8f || S.Tick % 30 != 0) return;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (m.Fantasma || !m.Vivo || m.Llego || m.Mov.Estado != Estado.Adentro) continue; m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; S.Toast(m, "Amaneció: se acabó el refugio", 2); }
        }

        public override void Despues(float dt)
        {
            for (int i = 0; i < Cuentas.Count; i++) Trepar(Cuentas[i]);
            if (!cerrada && S.NadieEnLaCalle()) { cerrada = true; Cerrar(); }                 // la sala pasa al final en este mismo tick
        }

        // ---------- final ----------
        /// <summary>Durmio bajo techo y con permiso: una casa o donde lo invitaron.</summary>
        public static bool Bien(Monito m) { return m.Llego && (m.Donde == "mina" || m.Donde.StartsWith("casa:", StringComparison.Ordinal)); }
        void Termino(Monito m)
        {
            if (m.Fantasma) return; Cuenta c = De(m); if (S.Run.Hora >= Reglas.HoraSol && !Bien(m)) c.Sol = 1;
            if (Bien(m)) { if (c.Orden == 0) c.Orden = ++llegados; CasaAmigo d = m.Donde != "mina" ? S.Mundo.BuscarCasa(Cosas.De(m.Donde)) : null; if (d != null && d.EsDe(m.Ficha.Id)) c.SuCasa = 1; S.Sonido("victoria", m.Pos, 0.8f); }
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
            int n = 0, t = 0, sol = 0, juntos = 0; Monito unico = null; string casa = ""; bool forzada = false;
            foreach (Cuenta c in Cuentas)
            {
                if (!c.Tarde || c.M.Llego) t++; if (c.Sol > 0) sol++; if (c.Forzo > 0) forzada = true; if (!Bien(c.M)) continue; n++; unico = c.M;
                int k = 0; foreach (Cuenta o in Cuentas) if (Bien(o.M) && o.M.Donde == c.M.Donde) k++; if (k > juntos && c.M.Donde != "mina") { juntos = k; casa = c.M.Donde; }
            }
            CasaAmigo d = casa != "" ? S.Mundo.BuscarCasa(Cosas.De(casa)) : null; List<string> op = new List<string>(n == 0 ? TextosReja.Nadie : n == 1 ? TextosReja.Uno : juntos == t ? TextosReja.Todos : n == t ? TextosReja.CadaUno : TextosReja.Varios);
            if (n > 1 && juntos >= 3 && juntos < t) op.AddRange(TextosReja.Juntos); if (sol >= 2) op.AddRange(TextosReja.Sol); if (n > 1 && forzada && d != null) op.AddRange(TextosReja.SinLlaves);
            return S.Azar.Uno(op).Replace("{c}", d != null ? "la casa de " + NombreDueno(d) : "una casa ajena").Replace("{n}", n.ToString()).Replace("{j}", juntos.ToString()).Replace("{t}", t.ToString()).Replace("{k}", sol.ToString()).Replace("{q}", unico != null ? unico.Ficha.Nombre : "Nadie");
        }
        string NombreDueno(CasaAmigo c) { foreach (FichaJugable f in S.Fichas.Jugables) if (string.Equals(c.Apodo, f.Id, StringComparison.OrdinalIgnoreCase)) return f.Nombre; return c.Apodo; }

        // ---------- estadisticas ----------
        public Cuenta De(Monito m)
        {
            for (int i = 0; i < Cuentas.Count; i++) if (Cuentas[i].M == m || m.Fantasma && Cuentas[i].Slot == m.Jugador) return Cuentas[i];      // lo que hace el fantasma cuenta para su dueño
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
                case "abrele": { int i; if (int.TryParse(txt, out i)) foreach (Puerta p in puertas) if (p.I == i && rejas[i] != 2) Abrir(p, m); break; }          // la Vieja del Pepo le abre a los que traen al Pepo dormido
                case "poder": De(m).Poderes++; break;
                case "subio_uber": De(m).Ubers++; break;
                case "durmio": De(m).Siestas++; break;
            }
        }
        static bool Numero(string t, out float n) { return float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out n); }
    }
}
