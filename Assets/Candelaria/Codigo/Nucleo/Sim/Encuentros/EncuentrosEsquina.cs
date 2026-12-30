using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>El vago de la esquina de la disco: vende algo que a veces es orégano, cuenta un cuento con un dato y, si lo convidas, te presta tres lucas. No se cierra nunca.</summary>
    public sealed class EncVago : Encuentro
    {
        static readonly string[] FVago = { "Es de mi cosecha, y no te voy a decir de qué", "No duermo. Descanso parado", "Dale, que la noche es joven y tú no tanto", "Tengo una historia corta. Dura seis segundos" };
        Npc vago; int ventas; bool conto, convidado; float tPsst;
        protected override string Aviso { get { return "Pssst. Amigo. Amigo. Amiguito"; } }
        protected override float RadioAviso { get { return 25f; } }
        public override bool Movil { get { return false; } }
        public override int Personajes { get { return 1; } }
        public override bool ElegirLugar()
        {
            V2 dir; if (ModuloEncuentros.Puntos.ContainsKey("vago_esquina")) { Pos = S.Mundo.Caminable(ModuloEncuentros.Puntos["vago_esquina"]); T.Punto(0, 20f, out dir); } else { V2 p = T.Punto(S.Azar.Entre(0, T.Rutas.Count), S.Azar.Entre(20f, 35f), out dir); Pos = S.Mundo.Caminable(p + dir.Derecha * 3f); }
            Rumbo = Mate.Rumbo(-dir); return true;
        }
        protected override void Armar()
        {
            vago = Crear("vago_disco", Pos, Rumbo); Poner(Utileria.Tarro, Al(0.4f, 1.6f), Rumbo).Marcar(Marca.Brillo, true); Poner(TipoObjeto.Reposera, Al(-0.8f, -0.6f), 0, Rumbo); V3 p = Piso(Pos); V2 d = Mate.Dir(Rumbo).Derecha;
            Tecla("vago_compra", p + (d * 0.9f).Con(0f), 2f, 0f, m => ventas >= 3 || m.Plata < 1 ? null : V2.Dist(Pablo(m), Pos) < 10f ? "Comprar orégano (Pablo cachó)" : "Comprar mota (1 luca)", Vender);
            Tecla("vago_cuento", p, 2f, 6f, m => conto ? null : "Escucharle el cuento", m => { conto = true; Participa(m); Dato(m, 0.8f); });
            Tecla("vago_convida", p - (d * 0.9f).Con(0f), 2f, 0f, m => convidado || !(EsComida(m.ItemActual) || EsTrago(m.ItemActual)) ? null : "Convidarle algo", m => { string it = m.ItemActual; if (!S.Quitar(m, it)) return; convidado = true; Participa(m); S.Sonido("comer", vago != null ? vago.Pos : m.Pos); Di(vago, "¿Te presto? Devuélvemela mañana, aquí mismo"); S.DarPlata(m, 3); Dato(m, 1f); });
        }
        V2 Pablo(Monito yo) { foreach (Monito m in S.Monitos) if (m.Ficha.Id == "pablo" && m.EnPie && !m.Fantasma && D(m, Pos) < 10f) return m.Pos.XZ; return new V2(1e6f, 0); }
        void Vender(Monito m)
        {
            string it = S.Azar.Prob(0.6f) ? "mota" : "oregano"; if (!S.Pagar(m, 1)) return; ventas++; Participa(m); Regalar(m, it); Di(vago, FVago); S.Toast(m, "Te pasó un puchito verde. O algo", 0); Monito p = M.AmigoLlamado("pablo", Pos, 12f); if (p != null) S.Decir(p, it == "mota" ? "Ya, esa sí es" : "Eso es orégano. Guárdame para la carne");
        }
        /// <summary>Dónde hay un encuentro que todavía no ven. A veces manda para el otro lado.</summary>
        void Dato(Monito m, float verdad)
        {
            Encuentro e = null; float md = 1e9f; foreach (Encuentro x in M.Noche) if (x != this && x.Paso == Paso.Guardado && !x.Jugado) { float d = V2.Dist(x.Pos, m.Pos.XZ); if (d < md) { md = d; e = x; } } if (e == null) { Di(vago, "Hoy está todo tranquilo. Eso es lo raro"); return; }
            V2 a = e.Pos; bool cierto = S.Azar.Prob(verdad); if (!cierto) a = m.Pos.XZ * 2f - a; string t = Que(e.Id) + " " + Rumbos.Hacia(m.Pos.XZ, a); Di(vago, "El Mods anda por allá, no le compres nada");
            foreach (Monito o in S.Monitos) if (o.Jugador >= 0 && o.EnPie && D(o, Pos) < 6f) { M.Telefono(o, "WhatsApp", "El vago de la esquina", t); S.Toast(o, "El vago dice: " + t, 0); }
        }
        static string Que(string id)
        {
            switch (id)
            {
                case "cornetes_copec": return "Hay cornetes en la Copec,"; case "mods_mcdo": return "El Mods está"; case "banquita": return "La banquita de Abdo está"; case "after": return "Hay un after"; case "cobs": return "Los del COBS andan"; case "mano": return "Se hace mano"; case "alcotest": return "Hay control de pacos";
                case "timbre": return "Hay una previa"; case "erminio": return "Un Uber espera a alguien"; case "karting": return "Corren en carritos"; case "mesa": return "Botaron una mesa de beerpong"; case "himno": return "Van a poner el himno"; case "hielo": return "Una previa pide hielo"; case "empanadas": return "Una señora tiene empanadas";
                case "lista": return "Hay una vereda VIP"; case "tarima": return "Hay una tarima sola"; case "furgon": return "Sale un furgón"; default: return "Algo pasa";
            }
        }
        protected override void Pasar(float dt) { if ((tPsst += dt) > 9f) { tPsst = 0f; if (M.JugadorCerca(Pos, 25f) != null) { S.Sonido("silbato", Pos.Con(1f), 0.3f, 25f); Di(vago, FVago); } } }
    }

    /// <summary>Para decir dónde queda algo: "al norte, a 120 m".</summary>
    public static class Rumbos
    {
        static readonly string[] Puntos = { "al norte", "al nororiente", "al oriente", "al suroriente", "al sur", "al surponiente", "al poniente", "al norponiente" };
        public static string Hacia(V2 de, V2 a) { int k = (int)Math.Round(Mate.Rumbo(a - de) / (Mate.PI / 4f)); return Puntos[(k + 8) & 7] + ", a " + (int)V2.Dist(de, a) + " m"; }
    }

    /// <summary>Hacer mano: estirar la mano cuando el segurito mira para otro lado y copiar un saludo rarísimo. Vende un personaje inventado; el Tuto está ahí webeando y después se suma al grupo.</summary>
    public sealed class EncMano : Encuentro
    {
        static readonly string[] Lugares = { "callejon_candelaria", "callejon_portal", "callejon_zoco", "pasadizo_corral", "zoco" }, FVende = { "No me mirís, mira pa allá", "La mano, wn, la MANO. No así", "Era con giro. Siempre es con giro", "¿Tú soi amigo del Tuto?" }, FTuto = { "Definitivo", "Excelente mi perro, felicitaciones", "Yo solo vine a saludar" };
        Npc vende, seguro; Monito tuto; readonly Dictionary<int, int> veces = new Dictionary<int, int>(); float tDistrae, tSigue, tTuto, giro; Monito sigue; bool papelito; const int Corto = 1;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "Ahí se hace mano"; } }
        public override int Personajes { get { return 2; } }
        public Monito Tuto { get { return tuto; } }
        public override bool ElegirLugar()
        {
            V2 p; if (ModuloEncuentros.Puntos.TryGetValue("vende_mota", out p) && T.Dist(p) < 150f && M.Cabe(p, this)) { Pos = S.Mundo.Caminable(p); Rumbo = Mate.Rumbo(T.Inicio - p); return true; }
            if (M.Ubicar(this, Lugares, 150f)) return true; List<string> l = new List<string>(); foreach (Lugar x in S.Mundo.Lugares) if (x.Tipo == "callejon" || x.Tipo == "parque" || x.Tipo == "plaza") l.Add(x.Id); return M.Ubicar(this, l.ToArray(), 150f) || M.EnLaCalle(this, false);
        }
        int Precio { get { Monito t = M.DelGrupo("tuto"); return t != null && t.Jugador >= 0 ? 2 : 4; } }
        protected override void Armar()
        {
            vende = Crear("vende_mota", Pos, Rumbo); if (vende != null) vende.Marcar(Marca.Brillo, true); seguro = Crear("segurito", Al(6f, 3f), Rumbo); if (seguro != null) seguro.EstadoIA = Propio; TraerTuto();
            Tecla("mano", Piso(Pos), 2f, 0f, m => M.Jugandolo(this) > 0 || Van(m) >= 2 ? null : m.Plata < Precio ? "Hacer mano (paga lo que tengas: sale una)" : Precio == 2 ? "Hacer mano (2 lucas)" : "Hacer mano (4 lucas)", Hacer, vende);
            if (seguro != null) Tecla("segurito", seguro.Pos, 2.2f, 1f, m => tDistrae > 0f || sigue != null ? null : "Preguntarle la hora", m => { tDistrae = 20f; Participa(m); S.Decir(seguro, "Las cuatro y tanto, joven. ¿Todo bien?"); }, seguro);
        }
        int Van(Monito m) { int n; return veces.TryGetValue(m.Id, out n) ? n : 0; }
        void TraerTuto()
        {
            if (tuto != null) return; foreach (Monito m in S.Monitos) if (m.Ficha.Id == "tuto") return; int n = 0; foreach (Monito m in S.Monitos) if (!m.Fantasma) n++; FichaJugable f = S.Fichas.Jugable("tuto"); if (f == null || n >= Reglas.MaxGrupo) return;
            tTuto = 0f; tuto = S.NuevoMonito(f); S.Mandar(tuto, Al(0.5f, -2f)); S.Run.Total++; for (int i = S.Run.Caidos.Count - 1; i >= 0; i--) if (S.Run.Caidos[i].StartsWith("tuto|", StringComparison.Ordinal)) { S.Run.Caidos.RemoveAt(i); S.Toast(-1, "Tuto no murió: estaba acá", 1); }
        }
        void Hacer(Monito m)
        {
            int p = Precio; bool corto = m.Plata < p; if (corto) p = m.Plata; if (M.Perseguido(m) || p > 0 && !S.Pagar(m, p)) return; if (M.Solo && tDistrae <= 0f && M.AmigoLlamado("tuto", Pos, 12f) != null && S.Azar.Prob(0.5f)) { tDistrae = 20f; S.Decir(M.AmigoLlamado("tuto", Pos, 12f), "Tío, ¿tiene hora?"); }
            float extra = (tDistrae > 0f ? -0.2f : 0f) + (M.AmigoLlamado("maluk", Pos, 14f) != null ? -0.05f : 0f) + (M.AmigoLlamado("pedro", Pos, 14f) != null ? -0.05f : 0f) + (M.AmigoLlamado("palacios", Pos, 14f) != null ? 0.05f : 0f) + (corto ? 0.1f : 0f);
            if (M.Abrir(this, m, Minis.Mano(seguro != null ? seguro.Ficha.Id : "segurito"), extra, 0, p, corto ? Corto : 0) == null) { if (p > 0) S.DarPlata(m, p); return; } veces[m.Id] = Van(m) + 1; Participa(m); if (corto) Di(vende, p > 0 ? "Con eso te doy una no más" : "¿Nada? Ya, una. Y me debes"); else Di(vende, FVende, true);
        }
        public override void AlTerminarMini(Sesion s)
        {
            Monito m = s.M; if (s.Interrumpida) { veces[m.Id] = Van(m) - 1; return; } s.Lucas = -s.Apuesta; if (tuto != null) S.DecirUna(tuto, FTuto); tuto = null;
            if (s.Gano) { Regalar(m, "mota", s.Etiqueta == Corto ? 1 : 2); S.Toast(m, "Una mano limpia. Ni el segurito cachó", 1); } else if (s.Resultado > 0f) { Regalar(m, "mota"); sigue = m; tSigue = 10f; papelito = false; S.Toast(m, "Te pasó la mitad y el segurito sospecha", 0); } else { sigue = m; tSigue = 12f; papelito = true; Ruido(m, "25"); if (seguro != null) S.Decir(seguro, "¿Todo bien por aquí, jóvenes?"); S.Toast(m, s.Apuesta > 0 ? "Te pillaron. Y el de la mano se fue con la plata" : "Te pillaron. Y sin nada en la mano", 2); }
        }
        protected override void Pasar(float dt)
        {
            if (tDistrae > 0f) tDistrae -= dt; if (tuto != null) EsperaTuto(dt); if (!Vivo(seguro)) return;
            if (sigue != null)
            {
                tSigue -= dt; if (tSigue <= 0f || !sigue.EnPie) { sigue = null; return; } if (!Ir(seguro, sigue.Pos.XZ, papelito ? 5.5f : 3f, 1.6f) || !papelito) return;
                S.Toast(sigue, "\"Le recomendamos cerrar bien sus puertas\"", 0); if (sigue.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "papelito", Pos = sigue.Pos, N = 8f, A = sigue.Id, Para = sigue.Jugador }); sigue = null; return;
            }
            if (tDistrae > 0f) { S.MoverNpc(seguro, new V2(0, 0), 0f); return; } giro += dt * 0.35f; Ir(seguro, Pos + Mate.Dir(giro) * 8f, 2.2f, 0.4f);
        }
        /// <summary>Webea parado hasta que alguien haga la mano (o 90 s sin que nadie la haga) y después sigue con el grupo. Esperar así no le da sueño.</summary>
        void EsperaTuto(float dt)
        {
            if (tuto.Jugador >= 0 || !tuto.EnPie) { tuto = null; return; } if (!Ocupado && (tTuto += dt) > 90f) { S.Decir(tuto, "Yo solo vine a saludar"); tuto = null; return; }
            tuto.Poner("quieto", 0.3f); tuto.Quieto = 0f; tuto.Sueno = Math.Min(tuto.Sueno, 30f);
        }
        protected override void AlCerrar() { tuto = null; sigue = null; }
        protected override void AlGuardar() { AlCerrar(); }
    }
}
