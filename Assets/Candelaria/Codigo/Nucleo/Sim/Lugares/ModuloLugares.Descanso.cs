using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Bancas, refugios, la noche del after y cargar amigos. Todo lo que deja a un monito sin control tiene aquí su salida: apretar algo, un amigo, un golpe o el tiempo.</summary>
    public sealed partial class ModuloLugares
    {
        const float HastaDormirse = 12f, Siesta = 5f, MaxRefugio = 25f, NocheTotal = 6f, CuradoParaCargar = 70f;
        sealed class Descanso { public Monito M; public Interactuable I; public Estado Modo; public float T, Pulso; public V3 Vuelve; public int Lado; }
        sealed class Noche { public Monito M; public float T; public bool Amanecio, Peste; }
        readonly List<Descanso> descansos = new List<Descanso>(); readonly List<Noche> noches = new List<Noche>(); readonly HashSet<int> yaFueron = new HashSet<int>(); readonly Dictionary<int, string> textos = new Dictionary<int, string>();

        string Texto(int cual, string antes, Monito de, string despues = "") { int k = cual << 16 | de.Id; string t; if (!textos.TryGetValue(k, out t)) textos[k] = t = antes + de.Ficha.Nombre + despues; return t; }
        Descanso DescansoDe(Monito m) { for (int i = 0; i < descansos.Count; i++) if (descansos[i].M == m) return descansos[i]; return null; }
        void Despabilar(Monito m) { Descanso d = DescansoDe(m); if (d != null && d.Modo != Estado.Adentro) Levantar(d); }

        // ---------- bancas ----------
        bool HayBanca(V2 p) { foreach (V3 b in S.Mundo.Bancas) if (V2.Dist(b.XZ, p) < 30f) return true; return false; }
        Descanso EnBanca(Interactuable i, int lado) { for (int k = 0; k < descansos.Count; k++) if (descansos[k].I == i && (lado == 0 || descansos[k].Lado == lado)) return descansos[k]; return null; }
        Descanso Dormido(Interactuable i) { for (int k = 0; k < descansos.Count; k++) if (descansos[k].I == i && descansos[k].Modo == Estado.Durmiendo) return descansos[k]; return null; }
        void PonerBanca(V3 b)
        {
            Interactuable i = null; i = S.Interactua("banca", b, 1.9f, 0f, m =>
            {
                Descanso d = DescansoDe(m); if (d != null) return d.I == i && d.Modo == Estado.Sentado ? "Pararse" : null; if (!m.Disponible() || m.Cargando != 0) return null;
                d = Dormido(i); if (d != null) return Texto(1, "Despertar a ", d.M); return EnBanca(i, 1) == null || EnBanca(i, -1) == null ? "Sentarse un rato" : null;
            }, m =>
            {
                Descanso d = DescansoDe(m) ?? Dormido(i); if (d != null) { if (d.M != m) S.Toast(d.M, m.Ficha.Nombre + " te despertó", 0); Levantar(d); return; }
                int lado = EnBanca(i, 1) == null ? 1 : EnBanca(i, -1) == null ? -1 : 0; if (lado != 0) Sentar(m, i, b, lado);
            });
        }
        void Sentar(Monito m, Interactuable i, V3 b, int lado)
        {
            V2 frente = m.Pos.XZ - b.XZ; frente = frente.Largo2 > 0.04f ? frente.Normal : Mate.Dir(m.Rumbo); S.Soltar(m); descansos.Add(new Descanso { M = m, I = i, Modo = Estado.Sentado, Vuelve = m.Pos, Lado = lado });
            m.Poner(b + (frente.Derecha * (0.45f * lado)).Con(0f)); m.Mov.Rumbo = m.Rumbo = Mate.Rumbo(frente); m.Mov.Estado = Estado.Sentado; m.Mov.T = 0f;
        }
        void Levantar(Descanso d) { descansos.Remove(d); if (d.M.Mov.Estado != d.Modo) return; if (d.Modo == Estado.Adentro) { d.M.Parar(); Ocupar(d.I, d.M, 30f); } else S.Dejar(d.M, d.Vuelve.XZ, d.Vuelve.Y); }

        void TickDescansos(float dt)
        {
            for (int i = descansos.Count - 1; i >= 0; i--)
            {
                Descanso d = descansos[i]; Monito m = d.M; if (m.Mov.Estado != d.Modo || m.Llego) { descansos.RemoveAt(i); continue; }     // lo botaron, lo cargaron o se fue
                d.T += dt; bool quiereSalir = d.T > 0.6f && (m.Ent.Mover.Largo2 > 0.2f || m.Apreto(Boton.Saltar));
                switch (d.Modo)
                {
                    case Estado.Sentado:
                        m.DarPila(30f * dt); m.Curar(-1.2f * dt); m.Vida = Math.Min(m.VidaMax, m.Vida + 1.5f * dt);
                        if (quiereSalir) Levantar(d); else if (d.T > HastaDormirse) { d.Modo = m.Mov.Estado = Estado.Durmiendo; d.T = d.Pulso = m.Mov.T = 0f; S.Toast(m, "Te quedaste dormido", 0); }
                        break;
                    case Estado.Durmiendo:
                        d.Pulso -= dt; if (d.Pulso <= 0f) { d.Pulso = 1.5f; S.Visual("zzz", m.Pos, 1.5f, m.Id); } if (d.T > Siesta) Despertar(d);
                        break;
                    case Estado.Adentro:
                        m.DarPila(20f * dt); if (quiereSalir) Levantar(d); else if (d.T > MaxRefugio) { Levantar(d); S.Toast(m, "Van a cerrar: te echaron", 2); }
                        break;
                }
            }
        }
        /// <summary>70% despierta mejor, 30% skip cutscene. La de Abdo (la primera de la lista en mapa.json) falla más, y a él lo devuelve ahí.</summary>
        void Despertar(Descanso d)
        {
            Monito m = d.M; m.Mov.Pila = Reglas.PilaMax; Levantar(d);
            bool deAbdo = S.Mundo.Bancas.Count > 0 && V3.Dist(d.I.Pos, S.Mundo.Bancas[0]) < 0.5f;
            if (S.Azar.Prob(deAbdo ? 0.4f : 0.7f)) { S.Curar(m, 25f); m.Curar(-25f); S.Toast(m, "Dormiste como guagua", 1); S.Aviso("durmio", m, "banca"); return; }
            S.Cine(m, "skip", 3f); V3 antes = m.Pos; V2 p = !deAbdo && m.Ficha.Id == "abdo" && S.Azar.Prob(0.5f) ? S.Mundo.Bancas[0].XZ : S.Mundo.PuntoCalle(S.Azar, antes.XZ, 60f, 380f);
            S.Visual("teleport", antes); S.Dejar(m, p, 40f); m.SinDano = Math.Max(m.SinDano, 3f); S.Visual("teleport", m.Pos); S.Toast(m, "Skip cutscene. ¿Dónde estoy?", 0); S.Aviso("durmio", m, "skip");
        }

        // ---------- refugio ----------
        void PonerRefugio(Lugar l, V3 p)
        {
            string txt = "Esconderse en " + l.Nombre; Interactuable i = null; i = S.Interactua("refugio", p, 1.8f, 0f, m =>
            { Descanso d = DescansoDe(m); if (d != null) return d.I == i ? "Salir" : null; return m.Disponible() && m.Cargando == 0 && Libre(i, m) ? txt : null; }, m =>
            {
                Descanso d = DescansoDe(m); if (d != null) { Levantar(d); return; }
                descansos.Add(new Descanso { M = m, I = i, Modo = Estado.Adentro, Vuelve = m.Pos }); m.Mov.Vel = new V3(0, 0, 0); m.Mov.Estado = Estado.Adentro; m.Mov.T = 0f; S.Toast(m, "Muévete para salir", 0);
            });
        }

        // ---------- la noche donde una mina ----------
        /// <summary>Llega con el aviso "invita_noche" cuando ya aceptó. Una por amigo por run.</summary>
        void Invitar(Monito m)
        {
            Despabilar(m); Estado e = m.Mov.Estado; if (!m.EnPie || m.CargadoPor != 0 || e == Estado.EnAuto || e == Estado.Adentro || e == Estado.Trepando) return;
            if (!yaFueron.Add(m.Id)) { S.Toast(m, "Hoy ya fuiste. Con una basta", 0); return; }
            S.Soltar(m); m.Mini = ""; noches.Add(new Noche { M = m, Peste = S.Azar.Prob(0.65f) }); m.Mov.Vel = new V3(0, 0, 0); m.Mov.Estado = Estado.Adentro; m.Mov.T = 0f; S.Cine(m, "noche", NocheTotal);
        }
        void TickNoches(float dt)
        {
            for (int i = noches.Count - 1; i >= 0; i--)
            {
                Noche n = noches[i]; Monito m = n.M; n.T += dt; if (m.Mov.Estado != Estado.Adentro || m.Llego) { noches.RemoveAt(i); continue; }
                if (!n.Amanecio && n.T > NocheTotal * 0.5f)
                {
                    // con la pantalla en negro: pasa la hora y despierta mejor (o casi). El salto nunca llega más allá de las 6:50, para no regalar la caña mortal
                    n.Amanecio = true; S.Run.Hora = Math.Max(S.Run.Hora, Math.Min(S.Run.Hora + S.Azar.Entre(35f, 60f) / 60f, Reglas.HoraSol - 10f / 60f));
                    m.Vida = m.VidaMax; m.Curadera = Math.Min(m.Curadera, Reglas.CuraderaPiso); m.Waja = 0f; m.Recarga = 0f; m.Mov.Pila = Reglas.PilaMax; Lugar f = n.Peste ? FarmaciaCerca(m.Pos.XZ) : null;
                    S.Dejar(m, f != null ? f.Entrada + S.Azar.EnCirculo(3f) + Mate.Dir(f.RumboEntrada) * 4f : S.Mundo.PuntoCalle(S.Azar, m.Pos.XZ, 5f, 40f), 40f); m.Mov.Estado = Estado.Adentro;
                }
                if (n.T < NocheTotal) continue;
                noches.RemoveAt(i); m.Parar(); m.SinDano = 3f; S.Aviso("durmio", m, "noche"); S.Toast(m, "Despertaste como nuevo" + (n.Peste ? ". Casi" : ""), 1); if (n.Peste) S.Aviso("pegar_peste", m);
            }
        }
        Lugar FarmaciaCerca(V2 p) { Lugar r = null; float md = 1e9f; foreach (Lugar l in S.Mundo.Lugares) if (l.Hace("farmacia")) { float d = V2.Dist(l.Entrada, p); if (d < md) { md = d; r = l; } } return r; }

        // ---------- cargar a un amigo ----------
        /// <summary>Agachado + E sobre un caído o un curado se lo echa al hombro. Corre antes que la sala para ganarle a "revivir".</summary>
        void TickCargar()
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Cargando != 0 || !m.Ent.Tiene(Boton.Agachar) || !m.Apreto(Boton.Usar) || !m.Disponible()) continue; Monito a = Cargable(m); if (a == null) continue;
                m.Gastar(Boton.Usar); S.Cargar(m, a); S.Toast(a, m.Ficha.Nombre + " te lleva", 0);
            }
        }
        Monito Cargable(Monito m)
        {
            Monito r = null; float md = 1.8f; foreach (Monito o in S.Monitos)
            {
                if (o == m || o.CargadoPor != 0 || o.Cargando != 0 || o.Llego) continue; Estado e = o.Mov.Estado;
                if (e != Estado.Caido && (o.Curadera <= CuradoParaCargar || e != Estado.DePie && e != Estado.Flop && e != Estado.Aturdido && e != Estado.Durmiendo)) continue;
                float d = V3.Dist(o.Pos, m.Pos); if (e == Estado.Caido) d -= 2f; if (d < md) { md = d; r = o; }
            }
            return r;
        }
        void DespuesCargar()
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.Vivo || m.Llego) continue;
                if (m.CargadoPor != 0)
                {
                    if (m.Mov.Estado != Estado.Caido && m.Mov.Estado != Estado.Cargado) { S.Soltar(m); continue; }                // lo revivieron en el hombro: camina solo
                    m.AvisoId = 0; m.Aviso = m.Mov.Estado == Estado.Cargado ? "Saltar para bajarte" : ""; continue;
                }
                if (m.Cargando != 0)
                {
                    Monito a = S.Buscar(m.Cargando) as Monito; if (a == null) { m.Cargando = 0; continue; }
                    if (m.Apreto(Boton.Lanzar)) { V2 d = Mate.Dir(m.Ent.Rumbo); S.Soltar(m); if (a.Mov.Estado == Estado.Caido) S.Empujar(a, (d * 4f).Con(2f)); else S.Flop(a, (d * 6f).Con(3f), 1f); continue; }
                    if (m.AvisoId != 0) continue; if (m.Apreto(Boton.Usar)) S.Soltar(m); else m.Aviso = Texto(2, "Soltar a ", a);
                }
                else if (m.AvisoId < 0) { Monito a = S.Buscar(-m.AvisoId) as Monito; if (a != null) m.Aviso = Texto(3, "Revivir a ", a, " (agachado: cargarlo)"); }
                else if (m.AvisoId == 0 && m.EnPie && m.Ent.Tiene(Boton.Agachar) && m.Disponible()) { Monito a = Cargable(m); if (a != null) m.Aviso = Texto(4, "Cargar a ", a); }
            }
        }
    }
}
