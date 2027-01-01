using System;
using System.Collections.Generic;

namespace Cande
{
    // Cómo llegar: rutas, esquivar, no quedarse pegado, y convertir todo eso en botones.
    public sealed partial class ModuloAmigos
    {
        List<V2> rutaTmp = new List<V2>(64), rutaTmp2 = new List<V2>(64); int turnoRuta;

        // ---------- rutas: a lo más un amigo por tick ----------
        void Rutear()
        {
            int n = S.Monitos.Count;
            for (int k = 0; k < n; k++)
            {
                turnoRuta = (turnoRuta + 1) % n; Monito m = S.Monitos[turnoRuta]; Mente b = m.Mente as Mente;
                if (b == null || !b.PideRuta && !b.PideDesvio || !m.EnPie || !LoManejaLaIA(m)) continue; if (b.PideRuta) CalcularRuta(m, b); else Desviar(m, b); return;
            }
        }
        void CalcularRuta(Monito m, Mente b)
        {
            V2 yo = m.Mov.Pos.XZ; ModoRuta modo = b.Urgente || b.C.Directo ? ModoRuta.Libre : ModoRuta.Calle;
            b.PideRuta = b.PideDesvio = false; b.TRuta = 0f; b.MetaRuta = b.Destino; b.MejorFalta = 1e9f; b.TSinAvance = 0f;
            bool ok = S.Mundo.Ruta(yo, b.Destino, rutaTmp, modo) && rutaTmp.Count > 0 || S.Mundo.Ruta(S.Mundo.Caminable(yo), S.Mundo.Caminable(b.Destino), rutaTmp, modo) && rutaTmp.Count > 0;
            b.SinRuta = !ok; b.IRuta = 0; if (!ok) { b.Ruta.Clear(); return; }
            List<V2> t = b.Ruta; b.Ruta = rutaTmp; rutaTmp = t; float l; b.PideDesvio = b.Segura && EnElCamino(yo, b.Ruta, 60f, out l) != null;      // la vuelta larga se calcula en otro tick
        }
        /// <summary>Si en la próxima cuadra hay una enemiga, prueba dar la vuelta por un costado (uno por intento).</summary>
        void Desviar(Monito m, Mente b)
        {
            b.PideDesvio = false; V2 yo = m.Mov.Pos.XZ; ModoRuta modo = b.Urgente || b.C.Directo ? ModoRuta.Libre : ModoRuta.Calle; float largo; Npc n = EnElCamino(yo, b.Ruta, 60f, out largo); if (n == null) return;
            float lado = b.LadoDesvio, l1, l2; b.LadoDesvio = -lado; V2 via = S.Mundo.Caminable(n.Pos.XZ + (n.Pos.XZ - yo).Normal.Derecha * (lado * 38f));      // si resulta, la próxima vez insiste por el mismo lado
            if (V2.Dist(via, n.Pos.XZ) < 14f || !S.Mundo.Ruta(yo, via, rutaTmp, modo) || !S.Mundo.Ruta(via, b.Destino, rutaTmp2, modo)) return;
            if (EnElCamino(yo, rutaTmp, 90f, out l1) != null || EnElCamino(via, rutaTmp2, 40f, out l2) != null || l1 + l2 > largo * (b.Tarea == Tarea.Guiar || b.Tarea == Tarea.Dormir ? 1.55f : 1.3f) + 30f) return;
            for (int i = 0; i < rutaTmp2.Count; i++) rutaTmp.Add(rutaTmp2[i]);
            List<V2> t = b.Ruta; b.Ruta = rutaTmp; rutaTmp = t; b.IRuta = 0; b.LadoDesvio = lado;
        }
        /// <summary>Primera enemiga suelta a menos de 9 m de los primeros metros de la ruta. Devuelve también el largo total.</summary>
        Npc EnElCamino(V2 yo, List<V2> r, float hasta, out float largo)
        {
            largo = 0f; Npc q = null; V2 a = yo; float t;
            for (int i = 0; i < r.Count; i++)
            {
                if (q == null && largo < hasta) for (int k = 0; k < amenazas.Count; k++) { Npc n = amenazas[k]; if (n.Objetivo == 0 && Mate.DistSegmento(n.Pos.XZ, a, r[i], out t) < 9f && V2.Dist(a, n.Pos.XZ) < hasta) { q = n; break; } }
                largo += V2.Dist(a, r[i]); a = r[i];
            }
            return q;
        }

        /// <summary>Decide si va derecho o si necesita (otra) ruta.</summary>
        void Encaminar(Monito m, Mente b)
        {
            V2 yo = m.Pos.XZ; float d = V2.Dist(yo, b.Destino);
            b.Recto = b.Trepa || d < 1.2f || d < 14f && b.Atasco == 0 && Despejado(m.Pos, b.Destino); if (b.Recto) { b.PideRuta = false; return; }
            float cambio = V2.Dist(b.Destino, b.MetaRuta), t; bool vacia = b.IRuta >= b.Ruta.Count;
            bool perdido = !vacia && b.IRuta > 0 && b.TRuta > 1f && Mate.DistSegmento(yo, b.Ruta[b.IRuta - 1], b.Ruta[b.IRuta], out t) > 6f;
            if (vacia && b.TRuta > (b.SinRuta ? 2f : 0.3f) || perdido || cambio > Math.Max(2f, d * 0.15f) && b.TRuta > 0.6f || b.Segura && b.TRuta > 5f) b.PideRuta = true;
        }

        /// <summary>Se puede caminar en línea recta: sin muros, sin desniveles bruscos y sin agua.</summary>
        bool Despejado(V3 de, V2 a)
        {
            V2 d = a - de.XZ; float l = d.Largo; int n = (int)(l / 1.1f) + 1; float y = de.Y; V2 paso = d * (1f / n), p = de.XZ;
            for (int i = 0; i < n; i++)
            {
                p = p + paso; float s = S.Mundo.Suelo(p.X, p.Z, y); if (Math.Abs(s - y) > Reglas.Escalon + 0.1f) return false; y = s;
                if (!S.Mundo.Libre(p.Con(y + 0.05f), Reglas.Radio, Reglas.Alto - 0.1f)) return false;
            }
            return true;
        }
        /// <summary>Dar un paso ahí es irse al río o caer de muy alto.</summary>
        bool SeCae(Monito m, V2 q) { float y = m.Mov.Pos.Y; return S.Mundo.Suelo(q.X, q.Z, y) < y - (S.Mundo.EnRio(q.X, q.Z) ? 0.9f : 3f); }

        // ---------- arrancar ----------
        /// <summary>De ocho direcciones, la que más aleja de la enemiga sin meterse en un muro, al río o a otra enemiga; de yapa, la que lleva hacia los amigos.</summary>
        V2 MejorSalida(Monito m, Mente b, Npc n)
        {
            V2 yo = m.Mov.Pos.XZ, lejos = (yo - n.Pos.XZ).Normal, meta = b.Sigue != null ? b.Sigue.Pos.XZ : b.IRuta < b.Ruta.Count ? b.Ruta[b.IRuta] : yo + b.DirHuida; meta = (meta - yo).Normal;
            float r0 = Mate.Rumbo(lejos), mejor = -99f, y = m.Mov.Pos.Y; V2 r = lejos;
            for (int k = 0; k < 8; k++)
            {
                V2 d = Mate.Dir(r0 + k * Mate.PI / 4f), q = yo + d * 1.5f, q2 = yo + d * 4f; float v = V2.Punto(d, lejos) * 1.3f + V2.Punto(d, meta) * 0.6f + V2.Punto(d, b.DirHuida) * 0.35f;
                if (!S.Mundo.Libre(q.Con(S.Mundo.Suelo(q.X, q.Z, y) + 0.05f), Reglas.Radio, 1.6f)) v -= 1.7f; else if (!S.Mundo.Libre(q2.Con(S.Mundo.Suelo(q2.X, q2.Z, y) + 0.05f), Reglas.Radio, 1.6f)) v -= 0.7f;
                if (SeCae(m, q) || SeCae(m, q2)) v -= 3f;
                for (int i = 0; i < amenazas.Count; i++) if (amenazas[i] != n) { V2 h = amenazas[i].Pos.XZ - yo; float dh = h.Largo; if (dh < 9f) v -= Math.Max(0f, V2.Punto(d, h.Normal)) * (1.2f - dh / 9f); }
                if (v > mejor) { mejor = v; r = d; }
            }
            return r;
        }

        // ---------- cada tick ----------
        Entrada Actuar(Monito m, Mente b, float dt)
        {
            Entrada e = new Entrada { Seq = ++b.Seq, Rumbo = m.Mov.Rumbo, Casilla = b.Casilla };
            switch (m.Mov.Estado)
            {
                case Estado.Caido: Arrastrarse(m, b, ref e); return e;
                case Estado.Trepando: e.Mover = Mate.Dir(m.Mov.Rumbo); e.Botones = Boton.Saltar; return e;
                case Estado.Sentado: if (b.TPega <= 0f || b.DEnemiga < 14f || b.Rescata != 0) { e.Mover = Mate.Dir(m.Mov.Rumbo); Tocar(b, ref e, Boton.Saltar); } return e;
                case Estado.Cargado: if (b.TTarea > 9f) Tocar(b, ref e, Boton.Saltar); return e;                        // "ya, bájame"
                case Estado.EnAuto:
                    if (m.Quieto > 9f && S.Tick % 30 == 0 && S.Azar.Prob(0.1f + 0.12f * m.Ficha.Labia)) S.Mensaje(Sala.SlotDe(m), new MensajeCliente { Tipo = "frase", A = S.Azar.Entre(0, 32), Txt = "" });      // le sigue la conversa al chofer: así no se duerme y llegan más
                    if (b.Sigue != null && b.Sigue.Mov.Estado != Estado.EnAuto && V3.Dist(b.Sigue.Pos, m.Pos) < 30f) Tocar(b, ref e, Boton.Usar); return e;
                case Estado.Adentro: if (m.Mov.T > 7f && b.DEnemiga > 12f) e.Mover = Mate.Dir(m.Mov.Rumbo); return e;      // ya descansó en el refugio
                case Estado.DePie: case Estado.Aire: break;
                default: return e;
            }
            if (m.Mini != "") { ResolverMini(m, b, dt); return e; } b.Mini = "";
            if (b.Aprieta != Boton.Nada) { if ((b.Ultima.Botones & b.Aprieta) == 0) { if ((b.Aprieta & Boton.Poder) != 0) e.Rumbo = Asesor.RumboPoder(m); else if (b.Enemiga != null && b.DEnemiga < 20f) e.Rumbo = Mate.Rumbo(b.Enemiga.Pos.XZ - m.Pos.XZ); e.Botones |= b.Aprieta; b.Aprieta = Boton.Nada; } }
            if (!Empujon(m, b, ref e, dt) && ApretarE(m, b, ref e)) return e;
            if (b.Agacha) e.Botones |= Boton.Agachar;
            Caminar(m, b, ref e, dt); return e;
        }
        /// <summary>Aprieta y suelta, una vez cada medio segundo.</summary>
        static void Tocar(Mente b, ref Entrada e, Boton q) { if (b.TApretar <= 0f) { b.TApretar = 0.5f; e.Botones |= q; } }

        bool ApretarE(Monito m, Mente b, ref Entrada e)
        {
            if (b.IdAviso == 0 || m.AvisoId != b.IdAviso || m.Mov.Estado != Estado.DePie) return false; V2 donde = b.IdAviso < 0 ? S.Buscar(-b.IdAviso) is Monito a ? a.Pos.XZ : b.Destino : b.Destino;
            e.Rumbo = Mate.Rumbo(donde - m.Pos.XZ);
            if (b.Segundos > 0f) { if (b.IdAviso < 0 || m.Usando == b.IdAviso || !b.Ultima.Tiene(Boton.Usar)) e.Botones |= Boton.Usar; return true; }
            if (b.TApretar <= 0f) { b.TApretar = 0.7f; e.Botones |= Boton.Usar; } return true;
        }

        /// <summary>Si una enemiga está al alcance la empuja, con reflejos de persona. A veces se cobra un empujón de un amigo.</summary>
        bool Empujon(Monito m, Mente b, ref Entrada e, float dt)
        {
            if (m.EsperaGolpe > 0f || m.Cargando != 0 || m.Mov.Pila < Reglas.EmpujonPila) return false; Cuerpo n = null;
            if (b.Objetivo != null && AlAlcance(m, b.Objetivo)) n = b.Objetivo; else if (b.Presa != null && AlAlcance(m, b.Presa)) n = b.Presa; else if (b.Enemiga != null && (b.MePersigue || b.C.Valentia > 0.5f && b.Enemiga.Objetivo != 0) && AlAlcance(m, b.Enemiga)) n = b.Enemiga;
            else if (b.Venganza != 0 && b.TVenganza > 0f) { Monito a = S.Buscar(b.Venganza) as Monito; if (a != null && a.EnPie && a.Mini == "" && a.Usando == 0 && b.DEnemiga > 20f && AlAlcance(m, a)) { n = a; b.Venganza = 0; } }
            if (n == null) { b.TReflejo = 0f; return false; }
            b.TReflejo += dt; if (b.TReflejo < 0.12f + b.C.Reaccion * 0.3f) return false;
            b.TReflejo = 0f; e.Rumbo = Mate.Rumbo(n.Mov.Pos.XZ - m.Mov.Pos.XZ); e.Botones |= Boton.Golpe; return true;
        }
        static bool AlAlcance(Monito m, Cuerpo c) { return V3.Dist(m.Mov.Pos, c.Mov.Pos) - c.Radio < Reglas.EmpujonAlcance - 0.15f; }

        void Arrastrarse(Monito m, Mente b, ref Entrada e)
        {
            CasaAmigo casa = CasaDe(b); if (casa != null && S.Mundo.RejaAbierta(b.Casa) && V2.Dist(m.Pos.XZ, casa.Entrada) < 20f) { V2 r = casa.Reja - m.Pos.XZ; bool afuera = V2.Punto(r, Mate.Dir(casa.RumboReja)) < 0f; e.Mover = afuera && r.Largo > 0.8f ? r.Normal : (casa.Entrada - m.Pos.XZ).Normal; return; }      // a la rastra, pero llega
            Monito mejor = null; float md = 40f; for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a == m || !a.EnPie) continue; float d = V3.Dist(a.Pos, m.Pos); if (d < md) { md = d; mejor = a; } }
            if (mejor != null && md > 1.4f) e.Mover = (mejor.Pos.XZ - m.Pos.XZ).Normal; if (SeCae(m, m.Pos.XZ + e.Mover * 0.8f)) e.Mover = new V2(0, 0);
            if (b.TCallado <= 0f && m.Mov.T > 4f && S.Azar.Prob(0.02f)) Di(m, b, UnaDe(m.Ficha.FrasesBotado, b), true);
        }

        void Caminar(Monito m, Mente b, ref Entrada e, float dt)
        {
            V2 yo = m.Mov.Pos.XZ, dir; float falta, mag = 1f;
            if (b.TDesvio > 0f) { b.TDesvio -= dt; dir = b.Desvio; falta = 3f; }
            else if (b.Tarea == Tarea.Huir) { dir = b.DirHuida; falta = 4f; }
            else
            {
                falta = V2.Dist(yo, b.Destino); b.Llego = falta <= b.Radio + (b.Llego ? 0.5f : 0f);
                if (b.Llego) { Esperar(m, b, ref e, yo); return; }
                dir = (Siguiente(b, yo) - yo).Normal; if (falta < 2.5f) mag = Mate.Limitar((falta - b.Radio) * 0.9f + 0.35f, 0.4f, 1f);
            }
            dir = Orilla(m, yo, Esquivar(m, b, yo, dir)); if (dir.Largo2 < 0.01f) { Esperar(m, b, ref e, yo); return; }
            // corre hasta que le queda un poco (para arrancar si aparece una) y suelta el botón: para volver a correr hay que juntar PilaMinCorrer caminando
            if (b.Corriendo) { if (m.Mov.Pila < 15f) b.Corriendo = false; } else if (m.Mov.Pila > (b.Tarea == Tarea.Huir ? 28f : b.Urgente ? 40f : 55f)) b.Corriendo = true;
            bool corre = (b.Corre || b.TCoraje > 0f) && b.Corriendo && mag > 0.8f && !b.Agacha && (b.Urgente || m.Curadera < Reglas.CuraderaTropieza) && (b.Tarea == Tarea.Huir || m.Vida > b.C.CansadoBajo && !(m.Curadera > 35f && (S.Mundo.EnRio(yo.X, yo.Z) || S.Mundo.EnRio(yo.X + dir.X * 4f, yo.Z + dir.Z * 4f))));     // curado, el puente se cruza caminando derechito (y se llega a él caminando)
            // curado se va para un lado: se da cuenta a medias y corrige
            V2 v = m.Mov.Vel.XZ; if (v.Largo2 > 4f && b.Ultima.Mover.Largo2 > 0.1f && m.Mov.EnSuelo) b.Chueco = Mate.Mezcla(b.Chueco, Mate.Limitar(Mate.DifAngulo(Mate.Rumbo(b.Ultima.Mover), Mate.Rumbo(v)), -1.1f, 1.1f), 0.18f);
            if (Math.Abs(b.Chueco) > 0.05f) dir = Mate.Dir(Mate.Rumbo(dir) - b.Chueco * (S.Mundo.EnRio(yo.X, yo.Z) ? 0.95f : 0.7f));
            e.Mover = dir * mag; if ((e.Botones & (Boton.Golpe | Boton.Poder)) == 0) e.Rumbo = Mate.Rumbo(dir); if (corre) e.Botones |= Boton.Correr;
            Atascos(m, b, ref e, yo, dir, falta, (corre ? Reglas.Correr : Reglas.Caminar) * mag, dt);
        }

        V2 Siguiente(Mente b, V2 yo)
        {
            if (b.Recto) return b.Destino;
            while (b.IRuta < b.Ruta.Count)
            {
                V2 p = b.Ruta[b.IRuta]; float d = V2.Dist(p, yo); bool ultimo = b.IRuta == b.Ruta.Count - 1;
                if (d < (ultimo ? 0.6f : 1.1f) || !ultimo && d < 2.5f && V2.Punto(yo - p, (b.Ruta[b.IRuta + 1] - p).Normal) > 0.2f) { b.IRuta++; continue; }
                return p;
            }
            return b.Destino;
        }

        /// <summary>Abre paso a los amigos (más al jugador) y rodea a las enemigas que todavía no lo pescan.</summary>
        V2 Esquivar(Monito m, Mente b, V2 yo, V2 dir)
        {
            V2 x = new V2(0, 0);
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito a = S.Monitos[i]; if (a == m || !a.EnPie || a.Id == b.Rescata || a.Mov.Estado == Estado.Adentro || a.Mov.Estado == Estado.EnAuto || m.Cargando != 0 && a.Cargando == m.Cargando) continue;
                V2 v = yo - a.Mov.Pos.XZ; float l = v.Largo; if (l < 1.2f && l > 0.01f) x = x + v * ((1.2f - l) / l * (a.Jugador >= 0 ? 1.8f : 1f));
            }
            if (b.Evita != null && b.Tarea != Tarea.Huir && b.Tarea != Tarea.Defender && b.Tarea != Tarea.Entrar)
            {
                V2 v = b.Evita.Pos.XZ - yo; float l = v.Largo;
                if (l < 11f && V2.Punto(dir, v) > 0f) { V2 c = dir.Derecha; x = x + c * ((V2.Punto(v, c) > 0f ? -1f : 1f) * (1f - l / 11f) * 1.7f); }
            }
            return x.Largo2 < 1e-6f ? dir : (dir + x).Normal;
        }
        /// <summary>Se separa del borde y gira si el próximo paso, o el envión que trae, lo lleva al río.</summary>
        V2 Orilla(Monito m, V2 yo, V2 dir)
        {
            V2 v = m.Mov.Vel.XZ, c = dir.Derecha; bool der = SeCae(m, yo + c * 1.2f); if (der != SeCae(m, yo - c * 1.2f)) dir = (dir + c * (der ? -0.7f : 0.7f)).Normal;
            if (!m.Mov.EnSuelo || !SeCae(m, yo + dir * 1.3f) && (v.Largo2 < 4f || !SeCae(m, yo + v * 0.27f))) return dir; float r = Mate.Rumbo(dir);
            for (int k = 0; k <= 4; k++) for (int s = -1; s <= 1; s += 2) { V2 d = Mate.Dir(r + s * k * 0.6f); if (!SeCae(m, yo + d * 1.4f) && !SeCae(m, yo + d * 0.6f + v * 0.1f)) return d; }
            return -dir;
        }

        /// <summary>Ya llegó: mira algo, y si alguien viene encima o le están pisando los pies se corre.</summary>
        void Esperar(Monito m, Mente b, ref Entrada e, V2 yo)
        {
            b.TFrenado = 0f; b.Atasco = 0; b.TSinAvance = 0f; b.PosMuestra = yo; b.TMuestra = 0f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito a = S.Monitos[i]; if (a == m || !a.EnPie || a.Mov.Estado == Estado.Adentro) continue; V2 v = yo - a.Mov.Pos.XZ; float l = v.Largo; if (l > 2.3f) continue; V2 va = a.Mov.Vel.XZ;
                V2 d; if (va.Largo > 1f && V2.Punto(va.Normal, v.Normal) > 0.75f) d = V2.Punto(v, va.Derecha) >= 0f ? va.Derecha.Normal : -va.Derecha.Normal; else if (l < 0.85f && m.Id > a.Id) d = l > 0.01f ? v.Normal : Mate.Dir(m.Id); else continue;
                d = Orilla(m, yo, d); e.Mover = d * 0.8f; e.Rumbo = Mate.Rumbo(d); return;
            }
            if (m.Quieto > 8f + m.Id % 3) { b.TDesvio = 0.45f; b.Desvio = Orilla(m, yo, Mate.Dir(S.Azar.Entre(0f, Mate.DosPI))); return; }      // quedarse quieto da sueño: estira las piernas
            V2 mira = b.MiraA - yo; if (b.TMira <= 0f || mira.Largo2 < 0.3f) return; float r = Mate.Rumbo(mira); e.Rumbo = r;
            if (Math.Abs(Mate.DifAngulo(m.Mov.Rumbo, r)) > 0.3f) e.Mover = Mate.Dir(r) * 0.16f;        // un pasito para darse vuelta
        }

        /// <summary>Quiere caminar y no avanza: salta, trepa, se va de lado, busca otra ruta y al final se aleja y parte de nuevo.</summary>
        void Atascos(Monito m, Mente b, ref Entrada e, V2 yo, V2 dir, float falta, float esperada, float dt)
        {
            bool frenado = V2.Punto(m.Mov.Vel.XZ, dir) < esperada * 0.3f && !m.Tiene("quieto") && !m.Tiene("resbala"); b.TFrenado = frenado ? b.TFrenado + dt : Math.Max(0f, b.TFrenado - dt * 2f);
            bool trepa = b.Atasco > 0 || b.Trepa;          // trepar gasta harto: con poca pila no lo intenta (cada salto frena la recarga); se corre de lado y junta
            if (b.TFrenado > 0.3f && b.TPausaSalto <= 0f && m.Mov.Pila > (trepa ? Reglas.PilaMinCorrer : Reglas.PilaSalto) && !SeCae(m, yo + dir * 2.6f)) { b.TSaltar = trepa ? 0.9f : 0.1f; b.TPausaSalto = b.TSaltar + 0.5f; }
            if (b.TSaltar > 0f && m.Mov.Estado != Estado.Trepando) e.Botones |= Boton.Saltar;

            b.TMuestra += dt; if (b.TMuestra < 1.2f) return;
            bool quieto = V2.Dist(yo, b.PosMuestra) < esperada * 0.25f; b.PosMuestra = yo; b.TMuestra = 0f;
            float queda = Queda(b, yo); if (queda < b.MejorFalta - 1.5f || b.Tarea == Tarea.Huir) { b.MejorFalta = queda; b.TSinAvance = 0f; } else b.TSinAvance += 1.2f;
            bool enRonda = b.TSinAvance > 7f && b.Tarea != Tarea.Seguir && b.Tarea != Tarea.Defender && b.Tarea != Tarea.Cargar;
            if (!quieto && !enRonda) { if (b.Atasco > 0) b.Atasco--; return; }
            b.Atasco++; b.TSinAvance = 0f; b.MejorFalta = 1e9f; b.PideRuta = b.Tarea != Tarea.Huir && !b.Trepa;
            if (b.Atasco == 2) { b.Desvio = (S.Azar.Prob(0.5f) ? dir.Derecha : -dir.Derecha); b.TDesvio = 0.8f; }
            else if (b.Atasco == 4) { b.Desvio = -dir; b.TDesvio = 1.1f; b.IRuta = Math.Min(b.IRuta + 1, b.Ruta.Count); }
            else if (b.Atasco >= 6)
            {
                V2 q = S.Mundo.PuntoCalle(S.Azar, yo, 5f, 18f); b.Desvio = (q - yo).Normal; b.TDesvio = 2.5f; b.Atasco = 1;
                if (b.Cosa != null) { b.Ignorar(b.Cosa.Id, S.Tiempo + 40f); b.Cosa = null; } if (b.Tarea == Tarea.Pajarear) b.TPega = 0f;
            }
        }
        static float Queda(Mente b, V2 yo) { if (b.Recto || b.IRuta >= b.Ruta.Count) return V2.Dist(yo, b.Destino); float l = 0f; V2 a = yo; for (int i = b.IRuta; i < b.Ruta.Count; i++) { l += V2.Dist(a, b.Ruta[i]); a = b.Ruta[i]; } return l; }

        // ---------- minijuegos ----------
        bool HayLlaves(CasaAmigo c) { for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].EnPie && V2.Dist(S.Monitos[i].Pos.XZ, c.Reja) < 7f && TieneLlaves(S.Monitos[i], c)) return true; return false; }
        /// <summary>Juega como una persona: se demora, a veces le achunta y curado le cuesta más. Manda los mismos mensajes que la interfaz.</summary>
        void ResolverMini(Monito m, Mente b, float dt)
        {
            bool reja = m.Mini == "reja"; if (b.Mini != m.Mini) { b.Mini = m.Mini; b.Rondas = 0; b.TMini = reja ? S.Azar.Entre(1f, 2f) : S.Azar.Entre(5f, 9f); }
            b.TMini -= dt; if (b.TMini > 0f) return; float mano = b.C.Mano - Math.Max(0f, m.Curadera - 40f) * 0.003f; int slot = Sala.SlotDe(m);
            if (!reja)
            {
                // los demás se juegan enteros y se manda el puntaje
                float p = Mate.Uno(mano - 0.15f + S.Azar.Entre(-0.35f, 0.3f)); b.TMini = 3f; S.Mensaje(slot, new MensajeCliente { Tipo = "mini", Txt = m.Mini, A = (int)(p * 100f), N = p > 0.66f ? 1f : p > 0.4f ? 0.5f : 0f }); return;
            }
            b.TMini = S.Azar.Entre(1f, 2.2f); CasaAmigo c = CasaDe(b); bool llaves = c != null && HayLlaves(c), acierta = S.Azar.Prob(mano + (llaves ? 0.08f : 0f)); if (acierta) b.Rondas++; else { b.Fallos++; Di(m, b, S.Azar.Uno(Falle), false); }
            float n = !acierta ? 0f : b.Rondas >= (llaves ? 3 : 5) ? 1f : 0.5f; int r = b.Rondas; if (n != 0.5f) b.Rondas = 0; if (n == 1f) b.Fallos = 0;
            S.Mensaje(slot, new MensajeCliente { Tipo = "mini", Txt = m.Mini, A = r, N = n });
        }
    }
}
