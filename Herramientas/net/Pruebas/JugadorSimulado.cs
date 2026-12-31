using System;
using System.Collections.Generic;
using Cande.Minijuegos;

namespace Cande.Pruebas
{
    /// <summary>
    /// Una persona cualquiera, con los mismos límites en los doce juegos. No conoce la semilla: reacciona tarde a lo que ya se ve, se equivoca de tecla y a veces se distrae.
    /// Tiempos de referencia: reacción simple 0,27 s; elegir entre teclas 0,43 s; puntería en el tiempo ±0,045 s; 5 a 6 toques por segundo. "Pulso" (0,75 a 1,3) la hace mejor o peor en todo.
    /// </summary>
    public sealed class Persona
    {
        public readonly Azar A; public readonly float Pulso; public readonly bool Novata; public readonly float Corrida;
        public Persona(int semilla) { A = new Azar(semilla * 7 + 3); Pulso = Mate.Limitar(1f + 0.16f * G(), 0.75f, 1.35f); Novata = A.Prob(0.35f); Corrida = 0.018f * G(); }
        /// <summary>Campana de media 0 y desvío 1, sin colas largas.</summary>
        public float G() { float s = 0f; for (int i = 0; i < 6; i++) s += A.F(); return (s - 3f) * 1.414f; }
        public float Simple() { return Math.Max(0.17f, 0.27f * Pulso + 0.045f * G()); }
        public float Elegir() { return Math.Max(0.24f, 0.43f * Pulso + 0.07f * G()); }
        public float Tino(float desvio) { return desvio * Pulso * G(); }
        public bool Falla(float p) { return A.Prob(p * Pulso); }
    }

    /// <summary>Convierte decisiones en teclas apretadas cuadro a cuadro (60 por segundo).</summary>
    public abstract class Jugador
    {
        protected Persona P; protected MiniJuego Base; protected float T; float hA, hD, hW, hS, hE; protected bool TA, TD, TW, TS, TE; Mando antes; protected Mando M; int leidas;
        public static Jugador De(MiniJuego j, Persona p)
        {
            Jugador q; switch (j.Tipo)
            {
                case "cornetes": q = new JCornetes(); break; case "mods": q = new JMods(); break; case "banquita": q = new JBanquita(); break; case "beerpong": q = new JBeerpong(); break; case "baile": q = new JBaile(); break; case "scrum": q = new JScrum(); break;
                case "fondo_blanco": q = new JFondo(); break; case "mano": q = new JMano(); break; case "derecho": q = new JDerecho(); break; case "timbre": q = new JTimbre(); break; case "preguntas": q = new JPreguntas(); break; default: q = new JEmpanadas(); break;
            }
            q.P = p; q.Base = j; return q;
        }
        protected void Toque(char c, float s = 0.06f) { float h = T + s; if (c == 'A') hA = h; else if (c == 'D') hD = h; else if (c == 'W') hW = h; else if (c == 'S') hS = h; else hE = h; }
        protected abstract void Pensar(float dt);
        protected virtual void AlOir(in Nota n) { }
        public Mando Cuadro(float dt)
        {
            T += dt; for (; leidas < Base.Notas.Count; leidas++) AlOir(Base.Notas[leidas]); M = new Mando(); TA = TD = TW = TS = TE = false; Pensar(dt);
            M.A = TA || T < hA; M.D = TD || T < hD; M.W = TW || T < hW; M.S = TS || T < hS; M.Accion = TE || T < hE; M.ABaja = M.A && !antes.A; M.DBaja = M.D && !antes.D; M.WBaja = M.W && !antes.W; M.SBaja = M.S && !antes.S; M.AccionBaja = M.Accion && !antes.Accion || M.Clic; M.AccionSube = !M.Accion && antes.Accion; antes = M; return M;
        }
        /// <summary>Recuerda un valor y lo devuelve como estaba hace un rato: nadie ve en el instante.</summary>
        protected sealed class Atraso { readonly Queue<float> q = new Queue<float>(); readonly int n; float u; bool ya; public Atraso(float s) { n = Math.Max(1, (int)(s * 60f)); } public float Ver(float v) { if (!ya) { ya = true; u = v; } q.Enqueue(v); if (q.Count > n) u = q.Dequeue(); return u; } }
    }

    sealed class JCornetes : Jugador
    {
        float tq = -1f, tp = -1f, tp2 = -1f; char k; int vistos;
        protected override void AlOir(in Nota n)
        {
            Cornetes c = (Cornetes)Base; if (n.Clave == "aviso") { vistos++; if (P.Falla(0.05f)) { tq = -1f; return; } k = c.Viene == 0 ? 'S' : c.Viene < 0 ? 'D' : 'A'; if (P.Falla(0.08f)) k = k == 'A' ? 'D' : k == 'D' ? 'A' : P.A.Prob(0.5f) ? 'A' : 'D'; float r = P.Elegir(); if (!P.Novata || vistos > 3) r = Math.Max(r, c.Aviso - 0.26f + P.Tino(0.07f)); tq = T + r; }
            else if (n.Clave == "amague") { if (tq > T + P.Simple()) tq = -1f; } else if (n.Clave == "esquivo") { tp = T + P.Simple(); tp2 = tp + Math.Max(0.12f, 0.19f * P.Pulso + 0.03f * P.G()); }
        }
        protected override void Pensar(float dt) { if (tq > 0f && T >= tq) { Toque(k); tq = -1f; } if (tp > 0f && T >= tp) { Toque('E'); tp = -1f; } if (tp2 > 0f && T >= tp2) { Toque('E'); tp2 = -1f; } }
    }
    sealed class JMods : Jugador
    {
        float plan = -1f, ant; bool hay; protected override void AlOir(in Nota n) { if (n.Clave == "salto" && plan > T + 0.2f) plan = -1f; }
        protected override void Pensar(float dt)
        {
            Mods m = (Mods)Base; float v = m.Aguja - ant; ant = m.Aguja; if (plan > 0f) { if (T >= plan) { Toque('E'); plan = -1f; hay = true; } return; } if (hay && m.Bloqueo > 0f) return; hay = false;
            if (m.Cargando || m.TSalto < 0.32f || m.TAcierto < 0.35f || m.Titila) return; float d = m.Zona - m.Aguja, t; if (d * v > 0f) t = Math.Abs(d) / m.Velocidad; else { float b = v > 0f ? 1f - m.Aguja + 1f - m.Zona : m.Aguja + m.Zona; t = b / m.Velocidad; }
            if (t > 0.25f && t < 0.6f) plan = T + t + P.Corrida + P.Tino(0.042f);
        }
    }
    sealed class JBanquita : Jugador
    {
        readonly Atraso ve = new Atraso(0.22f); float sig, tc = -1f, meta = 0.55f; int lado;
        protected override void AlOir(in Nota n) { if (n.Clave == "cabeza" && !P.Falla(0.12f)) { lado = (int)n.N; tc = T + P.Elegir() + 0.08f; if (P.Falla(0.08f)) lado = -lado; } }
        protected override void Pensar(float dt)
        {
            Banquita b = (Banquita)Base; float a = ve.Ver(b.Abre); if (tc > 0f && T >= tc) { Toque(lado > 0 ? 'A' : 'D'); tc = -1f; sig = Math.Max(sig, T + 0.16f); }
            if (T < sig) return; if (a < meta) { Toque('E', 0.05f); float ap = Mate.Limitar((meta - a) * 2.4f, 0f, 1f); sig = T + Mate.Mezcla(0.30f, 0.165f, ap) * P.Pulso + Math.Abs(P.Tino(0.03f)); if (P.Falla(0.04f)) sig += 0.4f; meta = 0.56f + 0.06f * P.G(); }
        }
    }
    sealed class JBeerpong : Jugador
    {
        int meta = -1, tiro = -1; float err, soltar = -1f, espera;
        protected override void Pensar(float dt)
        {
            Beerpong b = (Beerpong)Base; if (b.Q != Beerpong.Turno.Apunta) { meta = -1; soltar = -1f; return; }
            if (meta < 0) { for (int f = 0; f < 3 && meta < 0; f++) for (int i = 0; i < b.Vasos.Count; i++) if (!b.Vasos[i].Fuera && b.Vasos[i].Fila == f) { meta = i; break; } if (meta < 0) return; tiro++; err = P.Tino(0.10f); espera = T + 0.7f + 0.4f * P.A.F(); }
            Beerpong.Vaso v = b.Vasos[meta]; float x = v.X + err - b.Mira; if (Math.Abs(x) > 0.06f) { if (x > 0f) TD = true; else TA = true; }
            if (soltar > 0f) { if (T < soltar) TE = true; else soltar = -1f; return; }
            if (T < espera) return; float tt = Beerpong.Fuerzas[v.Fila] * Beerpong.Sube; if (Math.Abs(x) < 0.12f)
            {
                // calcula a ojo dónde va a estar la mano cuando la fuerza llegue: por eso el ruido grande
                float fut = Mate.Mezcla(b.Vaiven, 0f, 0.5f) + P.Tino(0.17f); if (Math.Abs(fut + b.Mira - v.X) < 0.3f || b.TQ > 3.6f) { soltar = T + tt + P.Corrida + P.Tino(0.045f); TE = true; }
                else espera = T + 0.15f;
            }
        }
    }
    sealed class JBaile : Jugador
    {
        readonly List<float> t = new List<float>(); readonly List<char> k = new List<char>(); bool listo; static readonly char[] tec = { 'A', 'S', 'W', 'D' };
        protected override void Pensar(float dt)
        {
            Baile b = (Baile)Base; if (!listo)
            {
                listo = true; float ant = -9f; foreach (Baile.Flecha f in b.Flechas) { float g = f.T - ant; ant = f.T; bool ap = g < 0.32f; if (P.Falla((ap ? 0.13f : 0.045f) + (f.T < 4f ? 0.06f : 0f))) continue; int c = f.Carril; if (P.Falla((ap ? 0.09f : 0.035f) + (b.Cruce > 0f && f.T > b.Cruce && f.T < b.Cruce + 2.5f ? 0.16f : 0f))) c = (c + P.A.Entre(1, 4)) % 4; t.Add(f.T + P.Corrida * 1.4f + P.Tino(ap ? 0.058f : 0.047f)); k.Add(tec[c]); }
            }
            for (int i = 0; i < t.Count; i++) if (t[i] > 0f && Base.T >= t[i]) { Toque(k[i], 0.05f); t[i] = -1f; }
        }
    }
    sealed class JScrum : Jugador
    {
        float sig = -1f, hold = -1f, suelta; bool izq; protected override void AlOir(in Nota n)
        {
            if (n.Clave == "ya") sig = T + P.Simple(); else if (n.Clave == "toquen" && P.Falla(0.10f)) sig = T + 0.3f; else if (n.Clave == "infla" && !P.Falla(0.08f)) { hold = T + P.Elegir(); } else if (n.Clave == "aguanto" || n.Clave == "cedio") { suelta = T + P.Simple(); }
        }
        protected override void Pensar(float dt)
        {
            if (hold > 0f && T >= hold) { TE = true; if (suelta > hold && T >= suelta) { hold = -1f; sig = T + 0.05f; } else if (T > hold + 1.8f) hold = -1f; return; }
            if (sig > 0f && T >= sig) { izq = !izq; Toque(izq ? 'A' : 'D', 0.07f); sig = T + Math.Max(0.09f, 0.205f * P.Pulso + 0.036f * P.G()); }
        }
    }
    sealed class JFondo : Jugador
    {
        readonly Atraso ve = new Atraso(0.20f); float sig, hasta; protected override void Pensar(float dt)
        {
            // a pulsos: mira cómo está y decide cuánto rato apretar, con el atraso de la vista
            FondoBlanco f = (FondoBlanco)Base; float d = ve.Ver(f.Ideal - f.Inclina); if (T < hasta) TE = true; if (T < sig) return;
            float quiero = d + 0.02f + P.Tino(0.035f); if (quiero > 0.25f) { hasta = T + Math.Max(0.05f, (quiero - 0.1f) / 0.9f * 0.9f); sig = hasta + 0.05f; } else { float ciclo = 0.26f * P.Pulso, sube = Mate.Limitar((quiero * 0.8f + (FondoBlanco.Baja + 0.115f) * ciclo) / (FondoBlanco.Sube + FondoBlanco.Baja), 0f, ciclo); hasta = T + sube; sig = T + ciclo; } if (P.Falla(0.02f)) sig += 0.25f;
        }
    }
    sealed class JMano : Jugador
    {
        float ini = 0.3f, fin = 99f, sg = -1f; protected override void AlOir(in Nota n)
        {
            if (n.Clave == "nomira") { ini = T + P.Simple(); fin = 99f; } else if (n.Clave == "silba") { fin = T + P.Simple() + (P.Falla(0.07f) ? 0.25f : 0f); } else if (n.Clave == "tomada") sg = T + P.Elegir() + 0.15f;
        }
        protected override void Pensar(float dt)
        {
            Mano m = (Mano)Base; if (m.Saludando) { if (sg > 0f && T >= sg && m.Indice < 3) { int k = m.Saludo[m.Indice]; if (P.Falla(0.07f)) k = (k + 1) % 4; Toque("ASWD"[k]); sg = T + P.Elegir() + 0.06f; } return; }
            if (T >= ini && T < fin) TE = true; else if (T >= fin) { fin = 99f; ini = 999f; }
        }
    }
    sealed class JDerecho : Jugador
    {
        readonly Atraso vi = new Atraso(0.20f), vv = new Atraso(0.20f); float sig; int lado; protected override void Pensar(float dt)
        {
            Derecho d = (Derecho)Base; float i = vi.Ver(d.Incl), v = vv.Ver(d.Vel); if (T >= sig) { float q = i + 0.42f * v + P.Tino(0.10f); int l = Math.Abs(q) < 0.10f ? 0 : q > 0f ? -1 : 1; if (l != lado && P.Falla(0.03f)) sig = T + 0.25f; else { lado = l; sig = T + 0.09f; } } if (lado < 0) TA = true; else if (lado > 0) TD = true;
        }
    }
    sealed class JTimbre : Jugador
    {
        readonly Atraso vx = new Atraso(0.24f), vy = new Atraso(0.24f); float sig; int kx, ky; protected override void Pensar(float dt)
        {
            Timbre t = (Timbre)Base; float x = vx.Ver(t.X), y = vy.Ver(t.Y); if (T >= sig) { sig = T + 0.16f * P.Pulso; if (P.Falla(0.05f)) sig += 0.35f; float r = (float)Math.Sqrt(x * x + y * y) + 0.001f; if (r > 0.86f) { kx = ky = 0; } else { float a = (float)Math.Atan2(y, x) + P.Tino(0.30f); int o = (int)Math.Round(a / (Mate.PI / 4f)); a = o * Mate.PI / 4f; float c = Mate.Cos(a), s = Mate.Sen(a); kx = c > 0.3f ? 1 : c < -0.3f ? -1 : 0; ky = s > 0.3f ? 1 : s < -0.3f ? -1 : 0; } }
            if (kx < 0) TA = true; if (kx > 0) TD = true; if (ky < 0) TW = true; if (ky > 0) TS = true;
        }
    }
    sealed class JPreguntas : Jugador
    {
        int vista = -1; float t = -1f; int r; static int Palabras(string s) { return s.Split(' ').Length; }
        protected override void Pensar(float dt)
        {
            Preguntas p = (Preguntas)Base; if (p.T < p.Memoria + 0.36f || p.Mostrando || p.Actual == null) return; if (p.I != vista)
            {
                vista = p.I; Preguntas.Una u = p.Actual; int w = Palabras(u.Texto); for (int k = 0; k < 3; k++) w += Palabras(u.R[k]); float lee = 0.55f + w / 5.2f * P.Pulso * (p.N > 0.5f ? 1.15f : 1f) + 0.35f * Math.Abs(P.G()) + (p.I == 0 ? 0.3f : 0f); t = T + lee; bool mem = u.Correcta[0] == '=' || p.Memoria > 0f && p.I == 0; bool sabe = !P.Falla(mem ? 0.17f : 0.13f);
                r = P.A.Entre(0, 3); if (sabe) for (int k = 0; k < 3; k++) if (p.EsCorrecta(p.I, k)) { r = k; break; }
            }
            if (T >= t && t > 0f) { t = -1f; Toque("ASD"[r]); }
        }
    }
    sealed class JEmpanadas : Jugador
    {
        int obj = -1; float llega; float px = 600f, py = 345f; readonly HashSet<int> vistas = new HashSet<int>(); protected override void Pensar(float dt)
        {
            Empanadas e = (Empanadas)Base; if (obj < 0)
            {
                for (int i = 0; i < e.Garras.Count && e.Garras[i].T <= e.T; i++)
                {
                    Empanadas.Garra g = e.Garras[i]; if (g.Q != 1 || vistas.Contains(i) || g.TQ < 0.16f) continue; if (g.Amague && g.TQ > 0.28f) continue; vistas.Add(i); if (P.Falla(0.05f)) continue; if (g.Senora && !P.Falla(0.12f)) { llega = T + 0.10f; obj = 999; break; }
                    float x = Empanadas.X(g.Lugar), y = Empanadas.Y(g.Lugar), d = (float)Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py)); llega = T + Math.Max(0.2f, 0.18f * P.Pulso + (0.20f + d / 2600f) * P.Pulso + 0.06f * P.G()) + 0.08f; obj = i; px = x + P.Tino(32f); py = y + P.Tino(32f); break;
                }
            }
            else if (T >= llega) { if (obj != 999) { M.HayPuntero = true; M.PunX = px; M.PunY = py; M.Clic = true; } obj = -1; }
        }
    }
}
