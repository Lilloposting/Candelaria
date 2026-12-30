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
            if (!PuedeMoverse(m) || m.Mini != "") { b.Pasar(Tarea.Nada); return; }
            Poder(m, b); b.Agacha = false; b.Segura = false; b.Trepa = false;
            if (Peligro(m, b)) return;                                   // arranca sin ruta: DirHuida
            if (!(Rescatar(m, b) || Defender(m, b) || EnLaReja(m, b) || Cuidarse(m, b) || Subirse(m, b) || Pajarear(m, b))) Acompanar(m, b);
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
            if (b.Sigue != null && b.Sigue.Vel.XZ.Largo > 1.2f) b.RumboG = Mate.MezclaAngulo(b.RumboG, Mate.Rumbo(b.Sigue.Vel.XZ), 0.25f);
        }

        /// <summary>A quién acompaña. Se reparten entre los jugadores; seguir a otro amigo solo vale si ese ya va con alguien.</summary>
        void ElegirSigue(Monito m, Mente b)
        {
            if (AndaSolo(m)) { b.Sigue = guia == m ? null : guia; return; }
            Monito mejor = null; float mc = 1e9f;
            for (int i = 0; i < humanos.Count; i++)
            {
                Monito h = humanos[i]; float c = V3.Dist(h.Pos, m.Pos) - (h == b.Sigue ? 12f : 0f) + (h.Ficha.Id == "ian" ? 25f : 0f);     // Ian no tiene amigos
                for (int k = 0; k < S.Monitos.Count; k++) { Mente o = S.Monitos[k].Mente as Mente; if (o != null && S.Monitos[k] != m && o.Sigue == h) c += 5f; }
                if (c < mc) { mc = c; mejor = h; }
            }
            if (b.C.Sigue != "cercano" && mejor != null)
            {
                Monito otro = null; float mo = 0f; V2 meta = hayCasa ? casa.Reja : mejor.Pos.XZ + Mate.Dir(b.RumboG) * 50f;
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
            if (m.Id == abre && m.Vida > m.VidaMax * 0.25f || b.Tarea == Tarea.Entrar || abierta && V2.Dist(m.Pos.XZ, casa.Reja) < 14f) return false;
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
            Monito a = b.Rescata != 0 ? S.Buscar(b.Rescata) as Monito : null; if (a == null || a.Mov.Estado != Estado.Caido) return false;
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

        // ---------- la reja ----------
        bool EnLaReja(Monito m, Mente b)
        {
            if (!hayCasa) return false; V2 yo = m.Pos.XZ; float d = V2.Dist(yo, casa.Reja); if (d > (b.C.Directo ? 50f : 22f)) return false;
            V2 afuera = Mate.Dir(casa.RumboReja); bool dentro = V2.Punto(yo - casa.Reja, afuera) < -0.3f;
            if (!abierta && !dentro)
            {
                if (b.Sigue != null && !AndaSolo(m) && V2.Dist(b.Sigue.Pos.XZ, casa.Reja) > 24f && !b.C.Directo) return false;
                if (m.Id == abre || m.Id == ayuda) return Abrir(m, b, m.Id == ayuda, afuera);
                // el resto hace guardia en medialuna, sin tapar la entrada
                b.Pasar(Tarea.Cuidar); float ang = casa.RumboReja + (b.Lado > 0f ? 1f : -1f) * (0.65f + Math.Abs(Mate.Sen(b.Angulo)) * 0.75f);
                V2 q = casa.Reja + Mate.Dir(ang) * (4f + Math.Abs(b.Lado) * 0.5f); Ir(b, q, 1.4f, d > 14f);
                if (b.TMira <= 0f) { b.TMira = S.Azar.Entre(1.5f, 4f); b.MiraA = b.Enemiga != null && b.DEnemiga < 25f ? b.Enemiga.Pos.XZ : casa.Reja + Mate.Dir(casa.RumboReja + S.Azar.Entre(-1.2f, 1.2f)) * 15f; }
                return true;
            }
            return Entrar(m, b, afuera);
        }
        bool Abrir(Monito m, Mente b, bool ayudante, V2 afuera)
        {
            b.Pasar(Tarea.Reja); Interactuable mejor = null; float md = 1e9f;
            for (int i = 0; i < enReja.Count; i++) { Interactuable x = enReja[i]; if (b.Ignora(x.Id, S.Tiempo) || x.Texto != null && x.Texto(m) == null) continue; float d = V2.Dist(x.Pos.XZ, casa.Reja) + (x.Tipo == "reja" ? 0f : 2f); if (d < md) { md = d; mejor = x; } }
            if (mejor != null && !b.Trepa && b.Fallos < 6) { Usar(m, b, mejor, true); return true; }
            if (ayudante) return false;
            // no hay cómo abrirla (o ya falló harto): a trepar por encima
            b.Trepa = tEnReja > 6f; Ir(b, casa.Reja + afuera * (b.Trepa ? -2f : 1.2f), 0.8f, false, true); return true;
        }
        bool Entrar(Monito m, Mente b, V2 afuera)
        {
            V2 yo = m.Pos.XZ; bool dentro = V2.Punto(yo - casa.Reja, afuera) < -0.3f; bool guardia = b.C.EntraUltimo || EsElMasValiente(m), apurado = guardia ? m.Vida < m.VidaMax * 0.3f && b.DEnemiga < 9f : b.DEnemiga < 9f || b.C.Directo;
            if (!dentro && !apurado && b.TTarea < (guardia ? 40f : 4f + b.C.Valentia * 10f) && QuedanAfuera(m, b.C.EntraUltimo))
            {
                b.Pasar(Tarea.Entrar); Ir(b, casa.Reja + (afuera + afuera.Derecha * (b.Lado > 0f ? 1f : -1f)) * 2.2f, 1f, false); b.MiraA = casa.Reja + afuera * 12f; b.TMira = 0.5f; return true;
            }
            b.Pasar(Tarea.Entrar); bool pasillo = !dentro && V2.Dist(yo, casa.Reja) > 1.6f && Math.Abs(V2.Punto(yo - casa.Reja, afuera.Derecha)) > 0.8f;
            Ir(b, pasillo ? casa.Reja + afuera * 1.2f : casa.Entrada, pasillo ? 0.8f : 0.7f, true, true);
            if (puerta != null && !puerta.Borrar) { b.IdAviso = puerta.Id; b.Segundos = puerta.Segundos; }
            return true;
        }
        /// <summary>De los que quedan en la calle, el que aguanta la puerta hasta que entren los jugadores.</summary>
        bool EsElMasValiente(Monito m)
        {
            float v = De(m).C.Valentia; V2 afuera = Mate.Dir(casa.RumboReja);
            for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a == m || !a.EnPie || !LoManejaLaIA(a) || V2.Punto(a.Pos.XZ - casa.Reja, afuera) < 0f || V2.Dist(a.Pos.XZ, casa.Reja) > 20f) continue; float w = De(a).C.Valentia; if (w > v || w == v && a.Id < m.Id) return false; }
            return true;
        }
        bool QuedanAfuera(Monito m, bool todos)
        {
            V2 afuera = Mate.Dir(casa.RumboReja);
            for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a == m || !a.Vivo || a.Llego || !todos && LoManejaLaIA(a)) continue; V2 v = a.Pos.XZ - casa.Reja; if (v.Largo < 45f && V2.Punto(v, afuera) > -0.3f && !(LoManejaLaIA(a) && De(a).C.EntraUltimo)) return true; }
            return false;
        }

        // ---------- hambre, sed y cosas del suelo ----------
        bool Cuidarse(Monito m, Mente b)
        {
            bool tranquilo = b.DEnemiga > 12f;
            if (b.TComer < 0f && b.TItem <= 0f)
            {
                b.TItem = 0.7f; int k = MejorItem(m, true);
                if (k >= 0) { b.Casilla = (byte)k; b.TComer = b.C.DemoraComer; b.TItem = b.TComer + 3f; b.Pasar(Tarea.Comer); }
            }
            if (b.TComer >= 0f)
            {
                // se para, mira la comida y recién ahí se la come
                b.TComer -= CadaPensar * Reglas.Dt; if (b.TComer <= 0f) { b.TComer = -1f; b.Aprieta |= Boton.Item; }
                Quedarse(m, b, m.Pos.XZ + Mate.Dir(m.Mov.Rumbo)); return true;
            }
            if (b.Tarea == Tarea.Banca) return false; if (!tranquilo || Lejos(m, b) > 32f) { b.Cosa = null; return false; }
            if (b.Cosa != null && (b.Cosa.Borrar || b.TTarea > (b.Cosa == llaves ? 30f : 14f) && (b.Tarea == Tarea.Buscar || b.Tarea == Tarea.Comprar))) { b.Ignorar(b.Cosa.Id, S.Tiempo + 45f); b.Cosa = null; }
            if (b.Cosa == null && b.TCompra <= 0f) { b.TCompra = S.Azar.Entre(1f, 2f); b.Cosa = AlgoQueQuiera(m, b); }
            if (b.Cosa == null) return false;
            if (b.Cosa.Texto != null && b.Tarea != Tarea.Buscar && b.Tarea != Tarea.Comprar && b.Cosa.Texto(m) == null) { b.Ignorar(b.Cosa.Id, S.Tiempo + 20f); b.Cosa = null; return false; }
            bool tienda = tiendas.Contains(b.Cosa); b.Pasar(tienda ? Tarea.Comprar : Tarea.Buscar); Usar(m, b, b.Cosa, b.Cosa == llaves); return true;
        }
        float Lejos(Monito m, Mente b) { return b.Sigue != null ? V3.Dist(b.Sigue.Pos, m.Pos) : 0f; }

        /// <summary>Casilla del item que más conviene ahora, o -1.</summary>
        int MejorItem(Monito m, bool tranquilo)
        {
            int r = -1; float mv = 0.35f;
            for (int i = 0; i < m.Items.Length; i++) { if (string.IsNullOrEmpty(m.Items[i]) || m.Cantidad[i] <= 0) continue; float v = Valor(m, m.Mente as Mente, m.Items[i], tranquilo); if (v > mv) { mv = v; r = i; } }
            return r;
        }
        /// <summary>Ganas de usar un item, 0 a 1, según cómo anda. Lo que no conoce vale 0: se lo guarda.</summary>
        static float Valor(Monito m, Mente b, string item, bool tranquilo)
        {
            float falta = 1f - m.Vida / m.VidaMax, cura = m.Curadera / 100f, sed = 1f - m.Mov.Pila / Reglas.PilaMax;
            if (!tranquilo)
            {
                if (b == null) return 0f; bool encima = b.MePersigue && b.DEnemiga < 8f;
                switch (item)
                {
                    case "bocina": case "petardo": case "hielo": case "parlante": case "celular_robado": case "pelota_rugby": return encima ? 1f : 0f;
                    case "aire_comprimido": case "excusas": case "guion_abejas": case "notebook": return b.MePersigue && b.DEnemiga < 5f ? 1f : 0f;
                    case "cono": case "cabezal_usado": return b.DEnemiga < 14f ? 0.8f : 0f;
                    case "monster": case "chela": return b.MePersigue && m.Curadera < 70f && sed > 0.5f ? 0.9f : 0f;
                    default: return 0f;
                }
            }
            switch (item)
            {
                case "completo": case "hamburguesa": case "curita": case "calamar_frito": case "papas_mayo": return falta * 1.5f;
                case "papas": case "helado": case "pan_con_queso": case "mayo_casera": case "snack_gringo": case "barrita_proteina": return falta * 1.8f;
                case "agua": case "agua_litro_medio": return cura > 0.6f || cura > 0.4f && b != null && b.C.Directo ? cura : 0f;
                case "cafe": return cura > 0.7f ? cura * 0.9f : sed > 0.7f ? 0.6f : 0f;
                case "bebida": return sed > 0.6f ? sed : 0f;
                case "tropical_gin": case "piscola_hora_media": case "chelas_comunitarias": return cura < 0.6f && sed > 0.6f ? sed : 0f;
                case "antibiotico": return m.Peste != "" ? 1f : 0f;
                case "cargador": return m.Bateria < 15f ? 0.8f : 0f;
                case "chela": return cura < 0.4f ? 0.5f : 0f;             // para ponerse a tono, nunca hasta irse de waja
                case "piscola": return cura < 0.3f ? 0.5f : 0f;
            }
            return 0f;
        }
        /// <summary>Un amigo cerca anda mal y uno tiene justo lo que le sirve: se lo pasa.</summary>
        Interactuable AlgoParaUnAmigo(Monito m, Mente b)
        {
            for (int k = 0; k < S.Monitos.Count; k++)
            {
                Monito a = S.Monitos[k]; if (a == m || !a.EnPie || V3.Dist(a.Pos, m.Pos) > 11f || a.Vida01 > m.Vida01 - 0.1f && a.Peste == "") continue;
                for (int i = 0; i < m.Items.Length; i++)
                {
                    if (string.IsNullOrEmpty(m.Items[i]) || m.Cantidad[i] <= 0 || Valor(a, null, m.Items[i], true) < 0.6f) continue;
                    Interactuable x = InterDe(a.Id, "pasar"); if (x == null || b.Ignora(x.Id, S.Tiempo)) break; b.Casilla = (byte)i; m.Casilla = i; return x;
                }
            }
            return null;
        }

        /// <summary>Algo cercano que valga el desvío: llaves, cosas del suelo o una tienda si hay hambre y vaca.</summary>
        Interactuable AlgoQueQuiera(Monito m, Mente b)
        {
            if (llaves != null && !llaves.Borrar && !b.Ignora(llaves.Id, S.Tiempo) && V3.Dist(llaves.Pos, m.Pos) < (AndaSolo(m) ? 40f : 14f) && !HumanoMasCerca(llaves.Pos, V3.Dist(llaves.Pos, m.Pos)) && !YaVaOtro(m, llaves)) return llaves;
            Interactuable x = AlgoParaUnAmigo(m, b); if (x != null) return x;
            bool espacio = false; for (int i = 0; i < m.Items.Length; i++) espacio |= string.IsNullOrEmpty(m.Items[i]);
            float hambre = 1f - m.Vida / m.VidaMax, radio = b.C.Comida * (0.6f + hambre); if (AndaSolo(m)) radio *= 0.6f;
            if (espacio)
            {
                Objeto mejor = null; float md = Math.Min(radio, 18f);
                for (int i = 0; i < S.Objetos.Count; i++)
                {
                    Objeto o = S.Objetos[i]; if (o.Borrar || o.Dueno == m.Id || o.Tipo != TipoObjeto.Item && o.Tipo != TipoObjeto.Donuts && o.Tipo != TipoObjeto.Paquete) continue;
                    float d = V3.Dist(o.Pos, m.Pos); if (d < md && !HumanoMasCerca(o.Pos, d)) { md = d; mejor = o; }
                }
                x = mejor != null ? InterDe(mejor.Id) : null; if (x != null && !b.Ignora(x.Id, S.Tiempo) && !YaVaOtro(m, x)) return x;
                if (S.Run.Vaca >= 4 && (hambre > 0.25f || m.Peste != "" || S.Azar.Prob(0.04f * b.C.Comida / 20f)))
                {
                    Interactuable t = null; md = radio * 1.4f; for (int i = 0; i < tiendas.Count; i++) { float d = V3.Dist(tiendas[i].Pos, m.Pos); if (d < md && !b.Ignora(tiendas[i].Id, S.Tiempo)) { md = d; t = tiendas[i]; } }
                    if (t != null) return t;
                }
            }
            return null;
        }
        /// <summary>No le quita las cosas de las manos a un jugador.</summary>
        bool HumanoMasCerca(V3 p, float d) { for (int i = 0; i < humanos.Count; i++) if (V3.Dist(humanos[i].Pos, p) < Math.Min(d, 5f)) return true; return false; }

        bool YaVaOtro(Monito m, Interactuable x) { for (int i = 0; i < S.Monitos.Count; i++) { Mente o = S.Monitos[i].Mente as Mente; if (o != null && S.Monitos[i] != m && o.Cosa == x) return true; } return false; }

        /// <summary>Camina hasta algo y lo usa con la E. En la tienda primero mira la carta; la sala le vende sola lo que le hace falta.</summary>
        void Usar(Monito m, Mente b, Interactuable x, bool corre)
        {
            float d = V2.Dist(m.Pos.XZ, x.Pos.XZ), r = Math.Max(0.5f, x.Radio * 0.55f); Ir(b, x.Pos.XZ, r, corre);
            if (d > x.Radio) { b.TCerca = 0f; return; } b.TCerca += CadaPensar * Reglas.Dt;
            if (b.Tarea == Tarea.Comprar)
            {
                if (b.TCerca < 1.2f + b.C.DemoraComer) return;
                if (m.AvisoId == x.Id && b.Ultima.Tiene(Boton.Usar) || b.TCerca > 5f) { b.Ignorar(x.Id, S.Tiempo + 60f); b.Cosa = null; b.IdAviso = 0; b.TCompra = S.Azar.Entre(15f, 40f); return; }
            }
            b.IdAviso = x.Id; b.Segundos = x.Segundos;
            if (b.TCerca > 3f && m.AvisoId != x.Id && m.Usando != x.Id || b.TCerca > 4f + x.Segundos && x.Segundos < 30f || b.Tarea == Tarea.Banca && m.Mov.Estado == Estado.Sentado) { b.TPega = S.Azar.Entre(5f, 9f); b.Ignorar(x.Id, S.Tiempo + 30f); b.Cosa = null; b.IdAviso = 0; b.TCompra = 2f; }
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
            if (b.TPajareo > 0f || m.ConLlaves && !solo || g != null && g.Vel.XZ.Largo > 5f || hayCasa && V2.Dist(m.Pos.XZ, casa.Reja) < 25f) return false;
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
            Monito g = b.Sigue; Caracter c = b.C; if (g == null) { Guiar(m, b); return; }
            V2 yo = m.Pos.XZ, pg = g.Pos.XZ; float d = V2.Dist(yo, pg), vg = g.Vel.XZ.Largo; bool quieto = vg < 0.9f;
            if (g.Ent.Tiene(Boton.Agachar) && d < 14f) b.Agacha = true;                  // si el jugador va agachado, por algo será
            if (d > 26f + Math.Max(0f, c.Adelanto))
            {
                b.Pasar(Tarea.Alcanzar); b.Parado = false; b.Segura = true; Ir(b, pg, 4f, true, true);
                if (b.TTarea > 3f && d > 34f && b.TCallado <= 0f) Di(m, b, c.Lejos != "" ? c.Lejos : S.Azar.Uno(Esperen), false); return;
            }
            b.Pasar(Tarea.Seguir);
            if (b.TVaiven <= 0f) { b.TVaiven = S.Azar.Entre(3f, 7f); b.VaivenV = S.Azar.EnCirculo(1.6f); if (quieto && S.Azar.Prob(0.3f)) { b.Angulo += S.Azar.Entre(0.5f, 1.5f) * (S.Azar.Prob(0.5f) ? 1f : -1f); b.Parado = false; } }
            V2 lugar;
            if (quieto)
            {
                if (c.Vueltas && b.DEnemiga > 25f && S.Tiempo % 20f < 6f) b.Angulo += 0.35f;         // trota en círculos mientras esperan
                lugar = pg + Mate.Dir(b.Angulo) * c.Cerca + b.VaivenV * 0.4f;
            }
            // en formación suelta: cada uno a su distancia y a su lado; el de las llaves no se separa
            else { V2 f = Mate.Dir(b.RumboG); float a = m.ConLlaves ? 0f : c.Adelanto > 0f && vg > 5f ? c.Adelanto * 0.5f : c.Adelanto; lugar = pg + f * a + f.Derecha * b.Lado + b.VaivenV; }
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
            if (hayCasa && V2.Dist2(casa.Reja, p) < r * r) return Correr(p, casa.Reja, Mate.Dir(casa.RumboReja).Derecha, r);
            return p;
        }
        static V2 Correr(V2 p, V2 puerta, V2 costado, float r) { float s = V2.Punto(p - puerta, costado) >= 0f ? 1f : -1f; return puerta + costado * (s * (r + 0.4f)) + (p - puerta) * 0.3f; }

        // ---------- sin jugador cerca: el guía lleva al grupo ----------
        void Guiar(Monito m, Mente b)
        {
            b.Pasar(Tarea.Guiar); b.Segura = true; b.Parado = false; V2 yo = m.Pos.XZ;
            if (!hayCasa) { if (b.Llego || V2.Dist(yo, b.Destino) < 3f || b.TTarea < 0.3f) Ir(b, S.Mundo.PuntoCalle(S.Azar, yo, 15f, 40f), 2f); return; }
            // las llaves valen el desvío si no alargan mucho la vuelta
            V2 meta = casa.Reja + Mate.Dir(casa.RumboReja) * 1.6f; bool porLlaves = false;
            if (llaves != null && !llaves.Borrar && !AlguienConLlaves() && !b.Ignora(llaves.Id, S.Tiempo))
            {
                V2 k = llaves.Pos.XZ; float directo = V2.Dist(yo, meta), rodeo = V2.Dist(yo, k) + V2.Dist(k, meta);
                if (rodeo < directo * 1.7f + 160f && S.Run.Hora < Reglas.HoraSol - 0.8f) { meta = k; porLlaves = true; }
            }
            // espera a los que se quedaron atrás, pero no toda la noche
            float atras = 0f; V2 lento = yo; for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a == m || !a.EnPie) continue; Mente o = a.Mente as Mente; if (o == null || o.Sigue != m) continue; float q = V3.Dist(a.Pos, m.Pos); if (q < 90f && q > atras) { atras = q; lento = a.Pos.XZ; } }
            if (atras > 24f && b.TEspera < 7f && b.DEnemiga > 15f) { b.TEspera += CadaPensar * Reglas.Dt; if (b.TEspera >= 7f) b.TEspera = 12f; Quedarse(m, b, lento); return; }
            b.TEspera = atras < 14f ? 0f : Math.Max(0f, b.TEspera - CadaPensar * Reglas.Dt * 0.4f);
            if (porLlaves && V2.Dist(yo, meta) < 6f) { b.Cosa = llaves; Usar(m, b, llaves, true); return; }
            Ir(b, meta, 1.4f, m.Mov.Pila > 60f || b.Corre && m.Mov.Pila > 25f);
        }
        bool AlguienConLlaves() { for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Vivo && S.Monitos[i].ConLlaves) return true; return false; }
    }
}
