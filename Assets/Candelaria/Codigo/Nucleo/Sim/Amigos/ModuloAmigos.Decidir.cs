using System;
using System.Collections.Generic;

namespace Cande
{
    // Qué hacer: se revisa en orden de urgencia y gana lo primero que aplique.
    public sealed partial class ModuloAmigos
    {
        void Pensar(Monito m, Mente b)
        {
            Percibir(m, b); Conversar(m, b);
            if (!PuedeMoverse(m) || m.Mini != "") { b.Pasar(Tarea.Nada); b.Subio |= m.Mov.Estado == Estado.EnAuto; return; }
            Poder(m, b); b.Agacha = false; b.Segura = false; b.Trepa = false;
            if (Peligro(m, b)) return;                                   // arranca sin ruta: DirHuida
            if (!(Rescatar(m, b) || Llevar(m, b) || Defender(m, b) || EnLaReja(m, b) || SalirDelPatio(m, b) || EnSuPuesto(m, b) || Cobrarle(m, b) || Cuidarse(m, b) || Subirse(m, b) || Pajarear(m, b))) Acompanar(m, b);
            Encaminar(m, b);
        }

        void Ir(Mente b, V2 a, float radio, bool corre = false, bool urgente = false) { b.Destino = a; b.Radio = radio; b.Corre = corre; b.Urgente = urgente; }
        void Quedarse(Monito m, Mente b, V2 mira) { Ir(b, m.Mov.Pos.XZ, 1f); b.MiraA = mira; b.TMira = 0.5f; }

        // ---------- lo que ve cada uno ----------
        void Percibir(Monito m, Mente b)
        {
            b.Enemiga = null; b.Evita = null; b.DEnemiga = 1e9f; b.MePersigue = false; float mejor = 1e9f, dEvita = 1e9f; bool oculto = m.Es(Marca.Invisible);
            for (int i = 0; i < amenazas.Count; i++)
            {
                Npc n = amenazas[i]; if (n.Borrar) continue; float d = V3.Dist(n.Pos, m.Pos); bool mia = n.Objetivo == m.Id;
                if (oculto && d > 2.5f) continue;
                float peso = d - (mia ? 8f : 0f); if (peso < mejor) { mejor = peso; b.Enemiga = n; b.DEnemiga = d; } if (mia && d < 20f) b.MePersigue = true;
                if ((!mia || b.TCoraje > 0f) && n != b.Objetivo && d < Math.Max(9f, n.Ficha.Vision * 0.75f) && d < dEvita) { dEvita = d; b.Evita = n; }
            }
            if (b.TElegir <= 0f || b.Sigue != null && (!b.Sigue.Vivo || b.Sigue.Llego)) { b.TElegir = 1f; ElegirSigue(m, b); }
            if (b.Sigue != null) b.TPlantado = b.Sigue.Vel.XZ.Largo < 0.6f ? b.TPlantado + Pensada : 0f; if (b.Sigue != null && b.Sigue.Vel.XZ.Largo > 1.2f) b.RumboG = Mate.MezclaAngulo(b.RumboG, Mate.Rumbo(b.Sigue.Vel.XZ), 0.25f);
        }

        /// <summary>A quién acompaña. Se reparten entre los jugadores; seguir a otro amigo solo vale si ese ya va con alguien.</summary>
        void ElegirSigue(Monito m, Mente b)
        {
            if (b.ADormir) { b.Sigue = null; return; } if (AndaSolo(m)) { b.Sigue = guia == m ? null : guia; return; }
            Monito mejor = null; float mc = 1e9f;
            for (int i = 0; i < humanos.Count; i++)
            {
                Monito h = humanos[i]; float c = V3.Dist(h.Pos, m.Pos) - (h == b.Sigue ? 12f : 0f) + (h.Ficha.Id == "ian" ? 25f : 0f);     // Ian no tiene amigos
                for (int k = 0; k < S.Monitos.Count; k++) { Mente o = S.Monitos[k].Mente as Mente; if (o != null && S.Monitos[k] != m && o.Sigue == h) c += 5f; }
                if (c < mc) { mc = c; mejor = h; }
            }
            if (b.C.Sigue != "cercano" && mejor != null)
            {
                Monito otro = null; float mo = 0f; V2 meta = mejor.Pos.XZ + Mate.Dir(b.RumboG) * 50f;
                for (int i = 0; i < S.Monitos.Count; i++)
                {
                    Monito a = S.Monitos[i]; if (a == m || !a.EnPie || V3.Dist(a.Pos, mejor.Pos) > 60f) continue; Mente o = a.Mente as Mente; bool ia = LoManejaLaIA(a);
                    if (ia && (o == null || o.Sigue == null || LoManejaLaIA(o.Sigue))) continue;         // sin cadenas ni ruedas
                    float v = 0f;
                    switch (b.C.Sigue)
                    {
                        case "ultimo": v = V2.Dist(a.Pos.XZ, meta) - V2.Dist(mejor.Pos.XZ, meta) - 4f; break;
                        case "primero": v = V2.Dist(mejor.Pos.XZ, meta) - V2.Dist(a.Pos.XZ, meta) - 4f; break;
                        case "perdido": v = V3.Dist(a.Pos, mejor.Pos) - 30f; break;
                        case "monton": for (int k = 0; k < S.Monitos.Count; k++) if (S.Monitos[k] != m && S.Monitos[k].EnPie && V3.Dist(S.Monitos[k].Pos, a.Pos) < 9f) v += 1f; v -= ia ? 1.5f : 0f; break;
                        default: v = a.Ficha.Id == b.C.Sigue ? 1f : 0f; break;
                    }
                    if (v > mo) { mo = v; otro = a; }
                }
                if (otro != null) mejor = otro;
            }
            b.Sigue = mejor;
        }

        // ---------- poder ----------
        void Poder(Monito m, Mente b)
        {
            if (b.TPoder > 0f || m.Recarga > 0f || m.Usando != 0 || m.Mov.Estado != Estado.DePie || m.Ficha.PoderId == "") return;
            if (!S.Azar.Prob(0.35f) || !Asesor.ConvieneUsar(m)) return;    // 0.35 por pensada: se demora medio segundo en pescar
            b.Aprieta |= Boton.Poder; b.TPoder = 2.5f;
        }

        // ---------- arrancar ----------
        bool Peligro(Monito m, Mente b)
        {
            Npc n = b.Enemiga; Caracter c = b.C;
            if (n != null && !m.Tiene("escudo"))
            {
                float limite = b.MePersigue ? 6f + c.Miedo * 0.6f : n.Objetivo != 0 ? 2.5f : c.Miedo * 0.35f;
                if (b.DEnemiga < limite)
                {
                    if (b.TPeligro <= 0f && b.TCoraje <= 0f)
                    {
                        // la tercera vez que lo corretean en el mismo rato se decide a pasar igual
                        b.Sustos += 1f; if (b.Sustos > 2.3f) { b.Sustos = 0f; b.TCoraje = 13f; Di(m, b, S.Azar.Uno(YaFue), true); } else if (S.Azar.Prob(0.5f)) Di(m, b, c.Peligro != "" ? c.Peligro : S.Azar.Uno(Arranca), true);
                    }
                    b.TPeligro = 1.1f;
                }
            }
            if (b.TPeligro <= 0f || n == null) return false;
            if (b.TCoraje > 0f && m.Vida > m.VidaMax * 0.25f) return TomaAire(m, b, n);
            if (b.Rescata != 0 && b.TDemora <= 0f && b.DEnemiga > 6f - 5f * c.Valentia) return false;
            if (b.Tarea == Tarea.Reja && m.Vida > m.VidaMax * 0.25f || b.Tarea == Tarea.Entrar || b.ADormir && b.Casa >= 0 && S.Mundo.RejaAbierta(b.Casa) && V2.Dist(m.Pos.XZ, S.Mundo.Casas[b.Casa].Reja) < 14f) return false;
            if (m.Cargando != 0) { if (b.DEnemiga > 3.5f) return false; DejarCarga(m, b); }
            if (b.Objetivo != null && !b.MePersigue) return false;
            if (b.TItem <= 0f) { b.TItem = 1f; int k = MejorItem(m, false); if (k >= 0) { b.Casilla = (byte)k; b.Aprieta |= Boton.Item; } }
            b.Pasar(Tarea.Huir); b.Cosa = null; b.TComer = -1f; b.PideRuta = false; b.Corre = b.Urgente = true; b.DirHuida = MejorSalida(m, b, n); return true;
        }

        /// <summary>Antes de pasar corriendo al lado de una enemiga recupera el aire, si ella no está encima.</summary>
        bool TomaAire(Monito m, Mente b, Npc n)
        {
            if (b.TCoraje < 9f || b.DEnemiga < 8f || m.Mov.Pila > 80f) return false;
            b.Pasar(Tarea.Cuidar); Quedarse(m, b, n.Pos.XZ); Encaminar(m, b); return true;
        }

        // ---------- los amigos ----------
        bool Rescatar(Monito m, Mente b)
        {
            Monito a = b.Rescata != 0 ? S.Buscar(b.Rescata) as Monito : null; if (a == null || !Botado(a)) return false;
            b.Pasar(Tarea.Revivir);
            if (b.TDemora > 0f) { Quedarse(m, b, a.Pos.XZ); return true; }
            Ir(b, a.Pos.XZ, 0.9f, true, true); b.IdAviso = -a.Id; b.Segundos = 1f; return true;
        }
        bool Defender(Monito m, Mente b)
        {
            Npc n = b.Objetivo; if (n == null || n.Borrar) return false;
            b.Pasar(Tarea.Defender); if (b.TDefensa > 8f) { b.TDefensa = 0f; b.Ignorar(-n.Id, S.Tiempo + 30f); b.Objetivo = null; return false; }      // no hubo caso: que se las arregle
            // por la espalda, para empujarla lejos de la víctima y no encima de ella
            Entidad f = S.Buscar(n.Objetivo); V2 q = n.Pos.XZ + n.Vel.XZ * 0.2f; if (f != null) q = q + (f.Pos.XZ - n.Pos.XZ).Normal * 0.4f;
            Ir(b, q, 0.6f + n.Radio, true, true); return true;
        }

        /// <summary>Un encuentro lo llamó a la ronda, a la pista o a hacer barra (efecto "puesto": quédate a Fuerza metros de la entidad De). Una enemiga a 8 m lo suelta; los caídos ya pasaron antes.</summary>
        bool EnSuPuesto(Monito m, Mente b)
        {
            for (int i = 0; i < m.Efectos.Count; i++)
            {
                Efecto f = m.Efectos[i]; if (f.Clave != "puesto") continue; Entidad e = S.Buscar(f.De); if (e == null || e.Borrar || b.DEnemiga < 8f || V3.Dist(e.Pos, m.Pos) > 45f) { m.Sacar("puesto"); return false; }
                b.Pasar(Tarea.Seguir); b.Parado = false; V2 p = e.Pos.XZ + Mate.Dir(b.Angulo) * Math.Max(1.2f, f.Fuerza); float d = V2.Dist(p, m.Pos.XZ); if (d < 1.4f) Quedarse(m, b, e.Pos.XZ); else Ir(b, p, 0.8f, d > 9f); return true;
            }
            return false;
        }

        // ---------- autos ----------
        /// <summary>Si el jugador que sigue se subió a un auto que está cerca y queda puesto, se sube también. Primero los jugadores: caben cuatro.</summary>
        bool Subirse(Monito m, Mente b)
        {
            Monito g = b.Sigue; if (g == null || S.Autos.Count == 0) return false;
            for (int i = 0; i < S.Autos.Count; i++)
            {
                Auto a = S.Autos[i]; if (a.Borrar || a.Tipo != TipoAuto.Uber || V3.Dist(a.Pos, m.Pos) > 28f || a.Vel.XZ.Largo > 2f) continue; bool va = false; int cabe = 0;
                for (int k = 0; k < a.Asientos.Length; k++) { va |= a.Asientos[k] == g.Id; if (a.Asientos[k] == 0) cabe++; }
                for (int k = 0; k < humanos.Count; k++) if (humanos[k].EnPie && humanos[k].Mov.Estado != Estado.EnAuto && V3.Dist(humanos[k].Pos, a.Pos) < 20f) cabe--;
                if (!va && V3.Dist(g.Pos, a.Pos) > 5f || va && cabe <= 0) continue;
                Interactuable x = InterDe(a.Id, "uber"); if (x == null || b.Ignora(x.Id, S.Tiempo)) continue;
                b.Pasar(Tarea.Subir); if (va) Usar(m, b, x, true); else Ir(b, a.Pos.XZ, 3f, true); return true;
            }
            return false;
        }

        // ---------- pajarear ----------
        bool Pajarear(Monito m, Mente b)
        {
            Monito g = b.Sigue; float d = Lejos(m, b); bool solo = AndaSolo(m);
            if (b.TCalma < 6f || d > b.C.Paseo + 8f || solo && guia == m && b.TTarea < 25f) { if (b.Tarea == Tarea.Pajarear || b.Tarea == Tarea.Banca) b.TPajareo = 8f; b.Curioso = new V2(0, 0); b.Cosa = null; return false; }
            if (b.Tarea == Tarea.Banca && b.Cosa != null) { if (b.TTarea > 12f) { b.Cosa = null; return false; } Usar(m, b, b.Cosa, false); return true; }
            if (b.Tarea == Tarea.Pajarear)
            {
                if (b.TPega <= 0f) { b.TPajareo = S.Azar.Entre(14f, 34f) / (0.35f + b.C.Pajareo) * (solo ? 1.6f : 1f); return false; }
                if (b.Llego) { if (!b.Comento) { b.Comento = true; if (S.Azar.Prob(0.55f)) Di(m, b, b.C.Pasea != "" && S.Azar.Prob(0.3f) ? b.C.Pasea : Frase(m, b), false); } b.MiraA = b.Curioso; b.TMira = 0.5f; }
                else if (b.TTarea < 9f) b.TPega = Math.Max(b.TPega, 1.5f);
                return true;
            }
            if (b.TPajareo > 0f || g != null && g.Vel.XZ.Largo > 5f || b.Casa >= 0) return false;
            b.TPajareo = 3f; if (!S.Azar.Prob(0.3f + b.C.Pajareo * 0.6f)) return false;
            bool quieto = g == null || g.Vel.XZ.Largo < 0.8f; float r = S.Azar.F();
            if (quieto && r < b.C.Banca && !solo)
            {
                Interactuable x = null; float md = 14f; for (int i = 0; i < bancas.Count; i++) { float q = V3.Dist(bancas[i].Pos, m.Pos); if (q < md && !b.Ignora(bancas[i].Id, S.Tiempo) && (bancas[i].Texto == null || bancas[i].Texto(m) != null)) { md = q; x = bancas[i]; } }
                if (x != null) { b.Pasar(Tarea.Banca); b.Cosa = x; Usar(m, b, x, false); return true; }
            }
            if (r < 0.55f && b.C.Pajareo > 0.3f)
            {
                // sacar plata del cajero, prender una vela, hacer una pega: lo mismo que haría cualquiera esperando
                for (int i = 0; i < juguetes.Count; i++) { Interactuable x = juguetes[i]; if (V3.Dist(x.Pos, m.Pos) > b.C.Paseo || b.Ignora(x.Id, S.Tiempo) || x.Tipo == "cargador" && m.Bateria > 45f || YaVaOtro(m, x) || x.Texto != null && x.Texto(m) == null) continue; b.Pasar(Tarea.Buscar); b.Cosa = x; Usar(m, b, x, false); return true; }
            }
            V2 cosa; b.Pasar(Tarea.Pajarear); b.TTarea = 0f; b.Comento = false; b.TPega = S.Azar.Entre(2f, 5f);
            if (r < 0.75f && AlgoQueMirar(m, b, g != null ? g.Pos.XZ : m.Pos.XZ, out cosa)) { b.Curioso = cosa; Ir(b, cosa, S.Azar.Entre(2.4f, 3.8f)); return true; }
            // se queda pegado mirando la nada
            Quedarse(m, b, m.Pos.XZ + Mate.Dir(m.Mov.Rumbo + S.Azar.Entre(-1.6f, 1.6f)) * 6f); b.Curioso = b.MiraA;
            if (quieto && b.TBaile <= 0f && S.Azar.Prob(0.25f)) { b.TBaile = 40f; S.Mensaje(Sala.SlotDe(m), new MensajeCliente { Tipo = "baile", A = S.Azar.Entre(0, 4), Txt = "" }); }
            return true;
        }
        /// <summary>Algo digno de quedarse mirando: gente rara, un local, un objeto.</summary>
        bool AlgoQueMirar(Monito m, Mente b, V2 centro, out V2 cosa)
        {
            cosa = new V2(0, 0); float radio = b.C.Paseo; int vistos = 0;
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Borrar || n.Hostil || n.Es(Marca.Persiguiendo) || V2.Dist(n.Pos.XZ, centro) > radio) continue; if (S.Azar.Entre(0, ++vistos) == 0) cosa = n.Pos.XZ; }
            for (int i = 0; i < S.Mundo.Lugares.Count; i++) { Lugar l = S.Mundo.Lugares[i]; if (V2.Dist(l.Entrada, centro) > radio || V2.Dist(l.Entrada, m.Pos.XZ) < 3f) continue; if (S.Azar.Entre(0, ++vistos) == 0) cosa = l.Entrada; }
            if (vistos == 0) { cosa = S.Mundo.PuntoCalle(S.Azar, centro, 3f, Math.Max(5f, radio * 0.6f)); return Despejado(m.Pos, cosa); }      // a dar una vuelta no más
            return true;
        }

        // ---------- acompañar ----------
        void Acompanar(Monito m, Mente b)
        {
            Monito g = b.Sigue; Caracter c = b.C; if (g == null) { Guiar(m, b); return; } bool solo = LoManejaLaIA(g) && AndaSolo(m);
            if (solo && HoraDeDormir(m, b) || !solo && m.Sueno > 82f && HayCasaCerca(m, 140f) && HoraDeDormir(m, b)) { ElegirCasa(m, b); if (b.ADormir) { IrADormir(m, b); return; } }
            V2 yo = m.Pos.XZ, pg = g.Pos.XZ; float d = V2.Dist(yo, pg), vg = g.Vel.XZ.Largo; bool quieto = vg < 0.9f;
            if (g.Ent.Tiene(Boton.Agachar) && d < 14f) b.Agacha = true;                  // si el jugador va agachado, por algo será
            if (d > 26f + Math.Max(0f, c.Adelanto))
            {
                b.Pasar(Tarea.Alcanzar); b.Parado = false; b.Segura = true; Ir(b, pg, 4f, true, true);
                if (b.TTarea > 3f && d > 34f && b.TCallado <= 0f) Di(m, b, c.Lejos != "" ? c.Lejos : S.Azar.Uno(Esperen), false); return;
            }
            b.Pasar(Tarea.Seguir); if (b.TRegalo <= 0f) Cooperar(m, b, solo ? null : g);
            if (b.TVaiven <= 0f) { b.TVaiven = S.Azar.Entre(3f, 7f); b.VaivenV = S.Azar.EnCirculo(1.6f); if (quieto && S.Azar.Prob(0.3f)) { b.Angulo += S.Azar.Entre(0.5f, 1.5f) * (S.Azar.Prob(0.5f) ? 1f : -1f); b.Parado = false; } }
            V2 lugar;
            if (quieto)
            {
                if (c.Vueltas && b.DEnemiga > 25f && S.Tiempo % 20f < 6f) b.Angulo += 0.35f;         // trota en círculos mientras esperan
                lugar = pg + Mate.Dir(b.Angulo) * c.Cerca + b.VaivenV * 0.4f;
            }
            // en formación suelta: cada uno a su distancia y a su lado
            else { V2 f = Mate.Dir(b.RumboG); float a = c.Adelanto > 0f && vg > 5f ? c.Adelanto * 0.5f : c.Adelanto; lugar = pg + f * a + f.Derecha * b.Lado + b.VaivenV; }
            lugar = SinEstorbar(lugar, pg); if (!Despejado(g.Pos, lugar)) { lugar = pg + (lugar - pg) * 0.45f; if (!Despejado(g.Pos, lugar)) lugar = pg; }
            float falta = V2.Dist(yo, lugar);
            if (b.Parado)
            {
                // no parte altiro: cada uno se demora distinto en pescar que el grupo se mueve
                if (falta < 2.2f + c.Cerca * 0.35f) b.TArranque = Math.Max(b.TArranque, c.Reaccion); else b.TArranque -= CadaPensar * Reglas.Dt;
                if (b.TArranque > 0f && d < 22f) { Quedarse(m, b, b.MiraA); if (b.TMira <= 0f) ElegirMirada(m, b, pg); if (b.TTarea > 7f && c.Quieto != "" && b.TCallado <= 0f && S.Azar.Prob(0.1f)) Di(m, b, c.Quieto, false); return; }
                b.Parado = false;
            }
            else if (b.Llego && quieto) { b.Parado = true; b.TArranque = c.Reaccion * S.Azar.Entre(0.7f, 1.6f); }
            Ir(b, lugar, lugar.Equals(pg) ? Math.Max(1.6f, c.Cerca * 0.6f) : quieto ? 0.9f : 0.5f, vg > 4.6f && falta > 1.5f || falta > 9f);
        }
        bool HayCasaCerca(Monito m, float r) { for (int i = 0; i < S.Mundo.Casas.Count; i++) { CasaAmigo c = S.Mundo.Casas[i]; if (!c.Lejos && !c.Afuera && V2.Dist(c.Reja, m.Pos.XZ) < r) return true; } return false; }
        /// <summary>Si con lo suyo al jugador le alcanza para el Uber, le pone la diferencia. Entre ellos, los que viven cerca le van pasando al que vive lejos.</summary>
        void Cooperar(Monito m, Mente b, Monito g)
        {
            b.TRegalo = 3f; if (b.ViveLejos && g == null) return; int tengo = m.Plata; if (tengo <= 0) return;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito a = S.Monitos[i]; if (a == m || g != null && a != g || !a.EnPie || V3.Dist(a.Pos, m.Pos) > 6f || !a.TieneBilletera) continue; int falta = Reglas.UberLucas - a.Plata; if (falta <= 0) continue;
                if (g != null ? tengo < falta : !(a.Mente is Mente o && Ahorra(a, o))) continue;
                b.TRegalo = 40f; Di(m, b, S.Azar.Uno(Toma), true); S.Mensaje(Sala.SlotDe(m), new MensajeCliente { Tipo = "pasar_plata", A = a.Id, N = Math.Min(falta, tengo), Txt = "" }); return;
            }
        }
        void ElegirMirada(Monito m, Mente b, V2 pg)
        {
            b.TMira = S.Azar.Entre(1.5f, 5f); float r = S.Azar.F();
            b.MiraA = r < 0.55f ? pg : r < 0.8f && S.Monitos.Count > 1 ? S.Monitos[S.Azar.Entre(0, S.Monitos.Count)].Pos.XZ : m.Pos.XZ + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 8f;
        }
        /// <summary>Corre el punto para no tapar puertas ni la reja.</summary>
        V2 SinEstorbar(V2 p, V2 amigo)
        {
            const float r = 2.6f;
            for (int i = 0; i < S.Mundo.Lugares.Count; i++) { Lugar l = S.Mundo.Lugares[i]; if (V2.Dist2(l.Entrada, p) < r * r) return Correr(p, l.Entrada, Mate.Dir(l.RumboEntrada).Derecha, r); }
            for (int i = 0; i < S.Mundo.Casas.Count; i++) { CasaAmigo c = S.Mundo.Casas[i]; if (V2.Dist2(c.Reja, p) < r * r) return Correr(p, c.Reja, Mate.Dir(c.RumboReja).Derecha, r); }
            return p;
        }
        static V2 Correr(V2 p, V2 puerta, V2 costado, float r) { float s = V2.Punto(p - puerta, costado) >= 0f ? 1f : -1f; return puerta + costado * (s * (r + 0.4f)) + (p - puerta) * 0.3f; }

    }
}
