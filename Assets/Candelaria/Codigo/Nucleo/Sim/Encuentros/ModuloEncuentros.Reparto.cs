using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Por dónde va a pasar el grupo: las rutas a pie desde la disco hasta la casa de cada jugador (o hasta Run.CasaDestino, si la run tiene una sola).</summary>
    public sealed class Trazado
    {
        public V2 Inicio; public readonly List<List<V2>> Rutas = new List<List<V2>>(); public readonly List<float> Largos = new List<float>(); public readonly List<int> Casas = new List<int>();
        public void Agregar(List<V2> r, int casa) { float l = 0f; for (int i = 1; i < r.Count; i++) l += V2.Dist(r[i - 1], r[i]); Rutas.Add(r); Largos.Add(l); Casas.Add(casa); }
        public float Dist(V2 p) { float md = 1e9f, t; foreach (List<V2> r in Rutas) for (int i = 1; i < r.Count; i++) md = Math.Min(md, Mate.DistSegmento(p, r[i - 1], r[i], out t)); return md; }
        /// <summary>Punto a tantos metros de la partida, y hacia dónde va la ruta ahí.</summary>
        public static V2 A(List<V2> r, float metros, out V2 dir)
        {
            dir = new V2(0, 1); if (r.Count == 0) return new V2(0, 0); float l = Math.Max(0f, metros);
            for (int i = 1; i < r.Count; i++) { float s = V2.Dist(r[i - 1], r[i]); if (s < 0.01f) continue; dir = (r[i] - r[i - 1]) * (1f / s); if (l <= s) return r[i - 1] + dir * l; l -= s; }
            return r[r.Count - 1];
        }
        public V2 Punto(int ruta, float metros, out V2 dir) { return A(Rutas[ruta], metros, out dir); }
        /// <summary>La ruta que pasa más cerca de p y a cuántos metros de la partida.</summary>
        public int MasCerca(V2 p, out float metros)
        {
            int mejor = 0; float md = 1e9f; metros = 0f;
            for (int k = 0; k < Rutas.Count; k++) { float l = 0f; List<V2> r = Rutas[k]; for (int i = 1; i < r.Count; i++) { float t, d = Mate.DistSegmento(p, r[i - 1], r[i], out t), s = V2.Dist(r[i - 1], r[i]); if (d < md) { md = d; mejor = k; metros = l + s * t; } l += s; } } return mejor;
        }
    }

    public sealed partial class ModuloEncuentros
    {
        /// <summary>Puntos con nombre del mapa que no son lugares (eventos "vago_esquina", "vende_mota"…). Los puede llenar quien carga el mapa; si faltan, no pasa nada.</summary>
        public static readonly Dictionary<string, V2> Puntos = new Dictionary<string, V2>();
        public Trazado T { get; private set; } = new Trazado();
        static readonly string[] DelDueno = { "mods_mcdo", "after", "banquita", "cobs", "mano" };
        struct Resto { public string Id; public float Peso; }
        static readonly Resto[] Restos =
        {
            new Resto { Id = "alcotest", Peso = 1f }, new Resto { Id = "timbre", Peso = 1f }, new Resto { Id = "erminio", Peso = 1f }, new Resto { Id = "karting", Peso = 1.2f }, new Resto { Id = "mesa", Peso = 1f }, new Resto { Id = "himno", Peso = 1f },
            new Resto { Id = "hielo", Peso = 1f }, new Resto { Id = "empanadas", Peso = 1f }, new Resto { Id = "lista", Peso = 0.8f }, new Resto { Id = "tarima", Peso = 0.8f }, new Resto { Id = "furgon", Peso = 0.7f }
        };
        /// <summary>Lo que se acuerda entre runs: los del dueño que quedaron afuera, y los del resto que ya salieron.</summary>
        readonly List<string> debe = new List<string>(), salieron = new List<string>(); bool primera = true;
        EncAlcotest control;
        readonly List<V2> tmpRuta = new List<V2>();

        /// <summary>Todos los ids, en el orden de ENCUENTROS.md (el número es el A del evento Mini).</summary>
        public static readonly string[] Ids = { "cornetes_copec", "mods_mcdo", "banquita", "after", "cobs", "vago_esquina", "mano", "alcotest", "timbre", "erminio", "karting", "mesa", "himno", "hielo", "empanadas", "lista", "tarima", "furgon" };
        static Encuentro Nuevo(string id)
        {
            switch (id)
            {
                case "cornetes_copec": return new EncCornetes(); case "mods_mcdo": return new EncMods(); case "banquita": return new EncBanquita(); case "after": return new EncAfter(); case "cobs": return new EncCobs(); case "vago_esquina": return new EncVago();
                case "mano": return new EncMano(); case "alcotest": return new EncAlcotest(); case "timbre": return new EncTimbre(); case "erminio": return new EncErminio(); case "karting": return new EncKarting(); case "mesa": return new EncMesa();
                case "himno": return new EncHimno(); case "hielo": return new EncHielo(); case "empanadas": return new EncEmpanadas(); case "lista": return new EncLista(); case "tarima": return new EncTarima(); case "furgon": return new EncFurgon();
            }
            return null;
        }
        Encuentro Hacer(string id) { Encuentro e = Nuevo(id); if (e == null) return null; e.Id = id; e.Num = Array.IndexOf(Ids, id) + 1; e.Conectar(this, S, T); return e; }
        /// <summary>El que está esta noche con ese id, o null.</summary>
        public Encuentro Buscar(string id) { foreach (Encuentro e in Noche) if (e.Id == id) return e; return null; }
        /// <summary>Pone uno a mano en un punto (pruebas, comandos del anfitrión). Saca el que hubiera con ese id.</summary>
        public Encuentro Forzar(string id, V2 p)
        {
            Encuentro ya = Buscar(id); if (ya != null) { ya.Desarmar(); Noche.Remove(ya); } Encuentro e = Hacer(id); if (e == null) return null;
            e.Pos = S.Mundo.Caminable(p); float m; V2 d; int k = T.MasCerca(p, out m); if (T.Rutas.Count > 0) { T.Punto(k, m, out d); e.Rumbo = Mate.Rumbo(-d); } Noche.Add(e); return e;
        }

        // ---------- la ruta ----------
        void Trazar()
        {
            T = new Trazado(); Lugar c = S.Mundo.BuscarLugar("candelaria"); T.Inicio = c != null ? c.Entrada : S.Monitos.Count > 0 ? S.Monitos[0].Pos.XZ : new V2(0, 0); IList<CasaAmigo> casas = S.Mundo.Casas;
            if (S.Run.CasaDestino >= 0 && S.Run.CasaDestino < casas.Count) Hasta(S.Run.CasaDestino);
            else
            {
                foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && T.Rutas.Count < 4) Hasta(CasaDe(m.Ficha.Id));
                foreach (Monito m in S.Monitos) if (T.Rutas.Count == 0) Hasta(CasaDe(m.Ficha.Id));
                if (T.Rutas.Count == 0) { int k = CasaCerca(T.Inicio, 120f); if (k >= 0) Hasta(k); }          // todos viven lejos: caminan hacia donde un amigo
            }
            if (T.Rutas.Count == 0) T.Agregar(new List<V2> { T.Inicio, S.Mundo.Caminable(T.Inicio + new V2(0, 200f)) }, -1);
        }
        void Hasta(int casa)
        {
            if (casa < 0 || T.Casas.Contains(casa)) return; CasaAmigo c = S.Mundo.Casas[casa]; if ((c.Lejos || c.Afuera) && casa != S.Run.CasaDestino) return;
            List<V2> r = new List<V2>(); if (!S.Mundo.Ruta(T.Inicio, c.Reja, r, ModoRuta.Calle) || r.Count == 0) return; r.Insert(0, T.Inicio); T.Agregar(r, casa);
        }
        /// <summary>Un solo punto para saber de quién es una casa (con el mapa definitivo puede vivir más de uno: CasaAmigo.EsDe).</summary>
        static bool EsDe(CasaAmigo c, string ficha) { return string.Equals(c.Apodo, ficha, StringComparison.OrdinalIgnoreCase); }
        internal int CasaDe(string ficha) { IList<CasaAmigo> l = S.Mundo.Casas; for (int i = 0; i < l.Count; i++) if (EsDe(l[i], ficha)) return i; return -1; }
        int CasaCerca(V2 p, float minimo) { int r = -1; float md = 1e9f; IList<CasaAmigo> l = S.Mundo.Casas; for (int i = 0; i < l.Count; i++) { float d = V2.Dist(l[i].Reja, p); if (!l[i].Lejos && !l[i].Afuera && d > minimo && d < md) { md = d; r = i; } } return r; }
        /// <summary>Hacia dónde va este: su casa si llega a pie, y si no la del trazado que tenga más cerca.</summary>
        internal V2 Meta(Monito m)
        {
            int k = S.Run.CasaDestino >= 0 ? S.Run.CasaDestino : m != null ? CasaDe(m.Ficha.Id) : -1; if (k >= 0 && k < S.Mundo.Casas.Count && !S.Mundo.Casas[k].Lejos && !S.Mundo.Casas[k].Afuera) return S.Mundo.Casas[k].Reja;
            float x; int r = T.MasCerca(m != null ? m.Pos.XZ : T.Inicio, out x); return T.Casas.Count > 0 && T.Casas[r] >= 0 ? S.Mundo.Casas[T.Casas[r]].Reja : T.Rutas[r][T.Rutas[r].Count - 1];
        }
        /// <summary>Punto a tantos metros de p por la calle hacia la casa de m. Sin camino, derecho.</summary>
        internal V2 Hacia(V2 p, Monito m, float metros, out V2 dir)
        {
            V2 a = Meta(m); if (S.Mundo.Ruta(p, a, tmpRuta, ModoRuta.Calle) && tmpRuta.Count > 0) { tmpRuta.Insert(0, p); return S.Mundo.Caminable(Trazado.A(tmpRuta, metros, out dir)); }
            dir = (a - p).Normal; return S.Mundo.Caminable(p + dir * Math.Min(metros, V2.Dist(a, p)));
        }

        // ---------- dónde ----------
        float separacion = 60f; internal float Respeto = 70f;
        /// <summary>Respeta las distancias: 60 m entre encuentros, 70 m de las casas a las que van, nada en el río ni donde solo entran autos.</summary>
        internal bool Cabe(V2 p, Encuentro e)
        {
            if (S.Mundo.SoloAuto(p.X, p.Z) || S.Mundo.EnRio(p.X, p.Z)) return false; foreach (int c in T.Casas) if (c >= 0 && V2.Dist(S.Mundo.Casas[c].Reja, p) < 70f) return false;
            if (e.Id == "vago_esquina" || e.Id == "empanadas") return true; foreach (Encuentro o in Noche) if (o != e && o.Id != "vago_esquina" && o.Id != "empanadas" && V2.Dist(o.Pos, p) < separacion) return false; return true;
        }
        /// <summary>El lugar de la lista más cercano a las rutas, a menos de tope. Los ids que no existan se saltan.</summary>
        internal bool Ubicar(Encuentro e, string[] ids, float tope)
        {
            Lugar mejor = null; float md = tope; foreach (string id in ids) { Lugar l = S.Mundo.BuscarLugar(id); if (l == null || !Cabe(l.Entrada, e)) continue; float d = T.Dist(l.Entrada); if (d < md) { md = d; mejor = l; } }
            if (mejor == null) return false; e.LugarId = mejor.Id; e.Rumbo = mejor.RumboEntrada; e.Pos = S.Mundo.Caminable(mejor.Entrada + Mate.Dir(mejor.RumboEntrada) * 3.5f); return true;
        }
        /// <summary>En plena ruta, entre el 25% y el 80% (de a poco más ancho si no cabe). Con auto = true queda sobre el pavimento.</summary>
        internal bool EnLaCalle(Encuentro e, bool auto, float desde = 0.25f, float hasta = 0.8f)
        {
            for (int i = 0; i < 34; i++)
            {
                int k = S.Azar.Entre(0, T.Rutas.Count); float a = i < 14 ? desde : 0.12f, b = i < 14 ? hasta : 0.92f; V2 d, p = T.Punto(k, T.Largos[k] * S.Azar.Entre(a, b), out d); float r = Mate.Rumbo(-d); if (i >= 20) p = S.Mundo.PuntoCalle(S.Azar, p, 20f, 95f);          // no cabe en la ruta: en una calle de al lado
                if (auto) p = S.Mundo.PuntoAuto(p, out r); else p = S.Mundo.Caminable(p); if (!Cabe(p, e)) continue; e.LugarId = ""; e.Pos = p; e.Rumbo = r; return true;
            }
            return false;
        }

        // ---------- cuáles ----------
        void RepartirNoche()
        {
            Noche.Clear(); unJugador = Jugadores() <= 1; Trazar(); control = (EncAlcotest)Hacer("alcotest"); control.Suelto();
            int resto = Jugadores() <= 2 ? 2 : 3;
            for (int vuelta = 0; vuelta < 3; vuelta++) { Apretar(vuelta); Sumar("cornetes_copec"); Sumar("vago_esquina"); if (primera) { Sumar("mods_mcdo"); Sumar("after"); } foreach (string id in debe) Sumar(id); }         // primero los que van sí o sí
            for (int vuelta = 0; vuelta < 3; vuelta++) { Apretar(vuelta); Sortear(resto); if (Noche.Count >= 5) break; }
            debe.Clear(); foreach (string id in DelDueno) if (Buscar(id) == null) debe.Add(id); salieron.Clear(); foreach (Encuentro e in Noche) if (Array.IndexOf(DelDueno, e.Id) < 0 && e.Num != 1 && e.Num != 6) salieron.Add(e.Id); primera = false;
            Lugar otra = null; EncCornetes una = Buscar("cornetes_copec") as EncCornetes; if (una != null) foreach (string id in EncCornetes.Copecs) { Lugar l = S.Mundo.BuscarLugar(id); if (l != null && id != una.LugarId && T.Dist(l.Entrada) < 60f && V2.Dist(l.Entrada, una.Pos) > 60f) otra = l; }
            if (otra != null && S.Azar.Prob(0.5f)) { separacion = 30f; Encuentro e = Hacer("cornetes_copec"); if (Cabe(otra.Entrada, e)) { e.LugarId = otra.Id; e.Rumbo = otra.RumboEntrada; e.Pos = S.Mundo.Caminable(otra.Entrada + Mate.Dir(otra.RumboEntrada) * 3.5f); Noche.Add(e); } }      // segunda ronda de cornetes: no cuenta como otro encuentro
            separacion = 60f; Respeto = 70f;
        }
        /// <summary>Casa muy cerca de la disco: las distancias se aflojan de a poco antes de dejar una noche corta.</summary>
        void Apretar(int vuelta) { separacion = vuelta == 0 ? 60f : vuelta == 1 ? 38f : 20f; Respeto = vuelta == 0 ? 70f : vuelta == 1 ? 45f : 30f; }
        bool Sumar(string id) { if (Buscar(id) != null) return true; Encuentro e = Hacer(id); if (e == null || !e.ElegirLugar()) return false; Noche.Add(e); return true; }
        void Sortear(int resto)
        {
            List<string> l = new List<string>(DelDueno); S.Azar.Barajar(l); int n = 0; foreach (string id in l) if (Buscar(id) != null) n++; foreach (string id in l) if (n < 3 && Buscar(id) == null && Sumar(id)) n++;
            n = 0; foreach (Resto r in Restos) if (Buscar(r.Id) != null) n++; List<string> ids = new List<string>(); List<float> pesos = new List<float>();
            if ((S.Run.Mods & Modificador.ControlPacos) != 0 && Buscar("alcotest") == null && Sumar("alcotest")) n++;
            foreach (Resto r in Restos) if (!salieron.Contains(r.Id) && Buscar(r.Id) == null) { ids.Add(r.Id); pesos.Add(r.Id == "mesa" && Buscar("after") != null ? 2f : r.Peso); }
            while (n < resto && ids.Count > 0) { int k = S.Azar.Peso(pesos); if (Sumar(ids[k])) n++; ids.RemoveAt(k); pesos.RemoveAt(k); }
            foreach (string id in salieron) if (Noche.Count < 5) Sumar(id);           // mapa muy chico: se repite antes de quedar corto
        }

        // ---------- que no se aburran ----------
        /// <summary>Llevan 90 s sin que pase nada: el próximo que se pueda mover se instala 50 a 70 m más adelante.</summary>
        void Adelantar()
        {
            sinNada = 60f; Monito m = null; int n = 0; foreach (Monito x in S.Monitos) if (x.Jugador >= 0 && x.EnPie && x.Mov.Estado != Estado.EnAuto && S.Azar.Entre(0, ++n) == 0) m = x; if (m == null) return;
            foreach (Encuentro e in Noche)
            {
                if (e.Paso != Paso.Guardado || e.Jugado || !e.Movil || JugadorCerca(e.Pos, 100f) != null) continue; V2 dir, p = Hacia(m.Pos.XZ, m, S.Azar.Entre(50f, 70f), out dir); if (!Cabe(p, e) || V2.Dist(p, m.Pos.XZ) < 25f) return;
                e.Mudar(p, Mate.Rumbo(-dir)); sinNada = 0f; return;
            }
        }
    }
}
