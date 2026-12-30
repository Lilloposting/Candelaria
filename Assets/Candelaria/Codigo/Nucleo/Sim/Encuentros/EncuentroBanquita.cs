using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>La banquita de Abdo: 15 segundos sin quedarse dormido. Despierto, quedas como nuevo; dormido, skip cutscene y amaneces en cualquier parte (a veces más cerca).</summary>
    public sealed class EncBanquita : Encuentro
    {
        sealed class Dormido { public Monito M; public float T; }
        static readonly string[] FSe = { "Un ratito no más", "Si cierro un ojo no es dormir" }, FDesp = { "Spawnié en el wingwangnal", "Había una micro directa, les juro" }, FAmigos = { "Abdo, we need an explanation", "¿Quién banca?" };
        readonly HashSet<int> usaron = new HashSet<int>(); readonly Dictionary<int, int> lados = new Dictionary<int, int>(); readonly List<Dormido> duermen = new List<Dormido>(); V3 banca; bool abdoYa, talaYa;
        protected override string Aviso { get { return "Esa es la banquita de Abdo"; } }
        public override int Personajes { get { return 0; } }
        public override bool Ocupado { get { return duermen.Count > 0 || Agarrados > 0 || base.Ocupado; } }
        /// <summary>La de verdad es la primera de la lista. Si queda lejos, esa noche también apretó skip cutscene y amaneció en otra parte.</summary>
        public override bool ElegirLugar()
        {
            IList<V3> b = S.Mundo.Bancas; int mejor = -1; float md = 150f; for (int i = 0; i < b.Count; i++) { float d = T.Dist(b[i].XZ); if (d < md && M.Cabe(b[i].XZ, this)) { mejor = i; if (i == 0) break; md = d; } }
            if (mejor < 0) return M.EnLaCalle(this, false); Pos = b[mejor].XZ; float m; V2 dir; int k = T.MasCerca(Pos, out m); V2 p = T.Punto(k, m, out dir); Rumbo = V2.Dist(p, Pos) > 0.5f ? Mate.Rumbo(p - Pos) : Mate.Rumbo(dir.Derecha); return true;
        }
        protected override void Armar()
        {
            bool hay = false; foreach (V3 b in S.Mundo.Bancas) if (V2.Dist(b.XZ, Pos) < 1f) { hay = true; banca = b; } if (!hay) { banca = Piso(Pos); Poner(Utileria.Banca, Pos, Rumbo); }
            Objeto l = Poner(Utileria.Letrero, Pos + Mate.Dir(Rumbo).Derecha * 1.6f, Rumbo); l.Marcar(Marca.Brillo, true);          // "Abdo durmió aquí"
            Tecla("banquita", banca, 2f, 0f, m => usaron.Contains(m.Id) || Lado() == 0 ? null : "Sentarse un ratito (peligroso)", Sentarse);
            Tecla("despertar", banca, 2.4f, 1f, m => AQuien(m) != null ? "Despertarlo (agachado: pintarle bigotes)" : null, m => { Dormido d = AQuien(m); if (d != null) { duermen.Remove(d); Listo(d.M, 0.5f); S.Toast(d.M, m.Ficha.Nombre + " te despertó", 0); m.Rescates++; } }).Prioridad = 3;
            TeclaBigotes();
        }
        void TeclaBigotes() { Tecla("bigotes", banca + new V3(0, 0.6f, 0), 2.4f, 2f, m => AQuien(m) != null && m.Ent.Tiene(Boton.Agachar) ? "Pintarle bigotes" : null, m => { Dormido d = AQuien(m); if (d == null) return; d.M.Poner("bigotes", 9999f); S.Visual("bigotes", d.M.Pos, 9999f, d.M.Id); S.Toast(d.M, "¿Quién me pintó esto?", 2); S.Sonido("risa", d.M.Pos); }).Prioridad = 4; }
        Dormido AQuien(Monito m) { foreach (Dormido d in duermen) if (d.M != m) return d; return null; }
        /// <summary>Puesto libre: 1 derecha, -1 izquierda, 0 llena. Con Tala cerca cabe uno solo: se queda con el resto.</summary>
        int Lado() { bool izq = false, der = false; foreach (KeyValuePair<int, int> k in lados) { if (k.Value < 0) izq = true; else der = true; } if (talaYa) return izq || der ? 0 : 1; return !der ? 1 : !izq ? -1 : 0; }
        void Sentarse(Monito m)
        {
            if (M.Perseguido(m)) return; int lado = Lado(); if (lado == 0) return; bool codazos = lados.Count > 0 || M.Amigo(Pos, 6f, a => a.Ficha.Id != "cleme") != null; if (M.AmigoLlamado("tala", Pos, 5f) != null) talaYa = true;       // Tala ocupa la banca entera
            V2 f = Mate.Dir(Rumbo); usaron.Add(m.Id); Agarrar(m, Estado.Sentado, banca + (f.Derecha * (0.45f * lado)).Con(0f), Rumbo); lados[m.Id] = lado;
            if (M.Abrir(this, m, Minis.Banquita(codazos), 0f, Semilla()) == null) { Pararse(m); return; } Participa(m); S.DecirUna(m, FSe);
        }
        int semilla; int Semilla() { if (M.Jugandolo(this) == 0 || semilla == 0) semilla = M.NuevaSemilla(); return semilla; }
        void Pararse(Monito m, V2? donde = null) { lados.Remove(m.Id); Largar(m, donde); }
        public override void AlTerminarMini(Sesion s)
        {
            if (s.Interrumpida) { Pararse(s.M); return; } if (s.Resultado > 0f) { Listo(s.M, s.Resultado); return; }
            Dormido d = new Dormido { M = s.M, T = 3f }; duermen.Add(d); M.Cine(s.M, "skip", 3f); S.Visual("zzz", s.M.Pos + new V3(0, 1.4f, 0), 3f, s.M.Id);
        }
        void Listo(Monito m, float r)
        {
            Pararse(m); if (r >= 1f) { S.Curar(m, 40f); m.Mov.Pila = Reglas.PilaMax; Curadera(m, -25f); CargarPoder(m); S.Despabilar(m, 20f); S.Toast(m, "Cerraste un ojo y no te dormiste. Como nuevo", 1); }
            else { S.Curar(m, 20f); Curadera(m, -15f); S.Despabilar(m, 10f); S.Toast(m, "Cabeceaste, pero algo sirvió", 0); }
        }
        protected override void Pasar(float dt)
        {
            for (int i = duermen.Count - 1; i >= 0; i--) { Dormido d = duermen[i]; if (d.M.Mov.Estado != Estado.Sentado) { duermen.RemoveAt(i); lados.Remove(d.M.Id); continue; } if ((d.T -= dt) > 0f) continue; duermen.RemoveAt(i); Skip(d.M); }
            if (lados.Count > Agarrados) { int k = -1; foreach (KeyValuePair<int, int> x in lados) { Monito m = S.Buscar(x.Key) as Monito; if (m == null || m.Mov.Estado != Estado.Sentado) k = x.Key; } lados.Remove(k); }
            if (S.Tick % 20 == 0 && !abdoYa) { Monito a = M.AmigoLlamado("abdo", Pos, 12f); if (a != null && Lado() != 0) { abdoYa = true; int l = Lado(); Agarrar(a, Estado.Sentado, banca + (Mate.Dir(Rumbo).Derecha * (0.45f * l)).Con(0f), Rumbo); lados[a.Id] = l; S.Decir(a, "Un ratito no más"); M.En(4f, this, () => { V2 dir, p = M.Hacia(Pos, M.JugadorCerca(Pos, 60f), 60f, out dir); S.Visual("teleport", a.Pos); Pararse(a, p); S.Decir(a, "Spawnié en el wingwangnal"); }); } }
        }
        /// <summary>Se durmió: 12 minutos de reloj y aparece en otra parte. Es un taxi con mala suerte.</summary>
        void Skip(Monito m)
        {
            S.Run.Hora = Math.Max(S.Run.Hora, Math.Min(S.Run.Hora + 0.2f, Reglas.HoraSol - 10f / 60f)); float r = S.Azar.F(); V2 yo = Pos, casa = M.Meta(m), p, dir; string donde; float falta = V2.Dist(yo, casa); Lugar c = S.Mundo.BuscarLugar("candelaria");
            if (r < 0.45f && falta > 150f) { p = M.Hacia(yo, m, Math.Min(S.Azar.Entre(120f, 200f), falta - 60f), out dir); donde = "Había una micro directa: quedaste más cerca"; }
            else if (r < 0.80f || c == null) { p = Girado(yo, casa, S.Azar.Entre(0.5f, 1.1f) * (S.Azar.Prob(0.5f) ? 1f : -1f)); donde = "¿Qué calle es esta?"; }
            else if (r < 0.95f) { p = S.Mundo.Caminable(yo + (yo - casa).Normal * S.Azar.Entre(80f, 150f)); donde = "Te pasaste. Quedaste más lejos"; }
            else { p = c.Entrada; donde = "Amaneciste en la puerta de Candelaria. De nuevo"; }
            S.Visual("teleport", m.Pos); Pararse(m, S.Mundo.EnRio(p.X, p.Z) || S.Mundo.SoloAuto(p.X, p.Z) ? T.Inicio : p); S.Curar(m, 25f); S.Despabilar(m, 25f); m.SinDano = Math.Max(m.SinDano, 3f); S.Visual("teleport", m.Pos); S.Toast(m, donde, 0); S.DecirUna(m, FDesp); S.Aviso("skip", m);
            Monito a = M.Amigo(Pos, 20f); if (a != null) S.DecirUna(a, FAmigos);
        }
        /// <summary>A la misma distancia de la casa, pero en otra calle.</summary>
        V2 Girado(V2 yo, V2 casa, float angulo) { V2 v = yo - casa; float l = Math.Min(v.Largo, 260f), a = Mate.Rumbo(v); V2 p = v.Largo <= 260f ? casa + Mate.Dir(a + angulo) * l : yo + Mate.Dir(a + Mate.PI * 0.5f * Math.Sign(angulo)) * S.Azar.Entre(90f, 160f); return S.Mundo.PuntoCalle(S.Azar, S.Mundo.Caminable(p), 0f, 12f); }
        protected override void AlCerrar() { duermen.Clear(); lados.Clear(); }
        protected override void AlGuardar() { AlCerrar(); }
    }
}
