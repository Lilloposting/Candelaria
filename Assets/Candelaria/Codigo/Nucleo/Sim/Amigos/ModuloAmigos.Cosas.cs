using System;
using System.Collections.Generic;

namespace Cande
{
    // Hambre, sed, sueño, plata y cosas del suelo.
    public sealed partial class ModuloAmigos
    {
        bool Cuidarse(Monito m, Mente b)
        {
            bool tranquilo = b.DEnemiga > 12f;
            if (b.TComer < 0f && b.TItem <= 0f)
            {
                b.TItem = 0.7f; int k = MejorItem(m, true);
                if (k >= 0) { b.Casilla = (byte)k; if (k < Reglas.Bolsillos) b.Aprieta |= Boton.Item; else { b.TComer = b.C.DemoraComer; b.TItem = b.TComer + 3f; b.Pasar(Tarea.Comer); } }      // del bolsillo primero pasa a la mano
            }
            if (b.TComer >= 0f)
            {
                // se para, mira la comida y recién ahí se la come
                b.TComer -= CadaPensar * Reglas.Dt; if (b.TComer <= 0f) { b.TComer = -1f; b.Aprieta |= Boton.Item; }
                Quedarse(m, b, m.Pos.XZ + Mate.Dir(m.Mov.Rumbo)); return true;
            }
            if (b.Tarea == Tarea.Banca) return false; if (!tranquilo || Lejos(m, b) > 32f) { if (b.Cosa != null) b.Ignorar(b.Cosa.Id, S.Tiempo + 40f); b.Cosa = null; return false; }
            if (b.Cosa != null && (b.Cosa.Borrar || b.TTarea > 16f + b.Cosa.Segundos && (b.Tarea == Tarea.Buscar || b.Tarea == Tarea.Comprar))) { b.Ignorar(b.Cosa.Id, S.Tiempo + 45f); b.Cosa = null; }
            if (b.Cosa == null && b.TCompra <= 0f) { b.TCompra = S.Azar.Entre(1f, 2f); b.Cosa = AlgoQueQuiera(m, b); }
            if (b.Cosa == null) return false;
            if (b.Cosa.Texto != null && b.Tarea != Tarea.Buscar && b.Tarea != Tarea.Comprar && b.Cosa.Texto(m) == null) { b.Ignorar(b.Cosa.Id, S.Tiempo + 20f); b.Cosa = null; return false; }
            bool tienda = tiendas.Contains(b.Cosa); b.Pasar(tienda ? Tarea.Comprar : Tarea.Buscar); Usar(m, b, b.Cosa, false); return true;
        }
        float Lejos(Monito m, Mente b) { return b.Sigue != null ? V3.Dist(b.Sigue.Pos, m.Pos) : 0f; }

        /// <summary>Casilla del item que más conviene ahora, o -1.</summary>
        int MejorItem(Monito m, bool tranquilo)
        {
            int r = -1; float mv = 0.35f;
            for (int i = 0; i < m.Items.Length; i++) { if (string.IsNullOrEmpty(m.Items[i]) || m.Cantidad[i] <= 0) continue; float v = Math.Max(Valor(m, m.Mente as Mente, m.Items[i], tranquilo), Especial(m, m.Mente as Mente, m.Items[i], tranquilo)); if (v > mv) { mv = v; r = i; } }
            return r;
        }
        /// <summary>Lo que depende de quién anda cerca: casi todo lo que cada uno trae de su casa.</summary>
        float Especial(Monito m, Mente b, string item, bool tranquilo)
        {
            if (b == null) return 0f; bool lejos = tranquilo && (b.Sigue == null || V3.Dist(b.Sigue.Pos, m.Pos) > 24f);
            switch (item)
            {
                case "boleta": case "plumon": return tranquilo && !m.Tiene("pase") && S.NpcCerca(m.Pos, 7f, Uniforme) != null ? 0.8f : 0f;
                case "pinganillo": case "audifonos": return b.DEnemiga > 9f && b.DEnemiga < 24f ? 0.6f : 0f;
                case "servilleta_dato": return tranquilo && m.Plata >= 2 && MasCerca(m, b, tiendas, 14f, false) != null ? 0.7f : 0f;
                case "live_location": case "link_reu": return lejos && b.TTarea > 5f ? 0.5f : 0f;
                case "cables": { if (!tranquilo) return 0f; Monito a = S.MonitoCerca(m.Pos, 3f, o => o != m && o.Recarga > 12f); return a != null ? 0.7f : 0f; }
                case "pano": return m.Tiene("resbala") ? 0.7f : 0f;
                case "six_pack": case "promo": return tranquilo && m.Curadera < 70f && !lejos ? 0.5f : 0f;
            }
            return 0f;
        }
        static readonly Func<Npc, bool> Uniforme = n => n.Ficha.Clase == "autoridad";
        /// <summary>Ganas de usar un item, 0 a 1, según cómo anda. Lo que no conoce vale 0: se lo guarda.</summary>
        static float Valor(Monito m, Mente b, string item, bool tranquilo)
        {
            float falta = 1f - m.Vida / m.VidaMax, cura = m.Curadera / 100f, sed = 1f - m.Mov.Pila / Reglas.PilaMax, sueno = Mate.Uno((m.Sueno - 55f) / 35f); if (item == "" || Cosas.Personal(item)) return 0f;
            if (!tranquilo)
            {
                if (b == null) return 0f; bool encima = b.MePersigue && b.DEnemiga < 8f;
                switch (item)
                {
                    case "bocina": case "petardo": case "hielo": case "parlante": case "celular_robado": case "pelota_rugby": case "donuts": case "piscina_cheddar": case "aceite_oliva": case "linterna_buena": return encima ? 1f : 0f;
                    case "aire_comprimido": case "excusas": case "guion_abejas": case "notebook": return b.MePersigue && b.DEnemiga < 5f ? 1f : 0f;
                    case "cono": case "cabezal_usado": return b.DEnemiga < 14f ? 0.8f : 0f;
                    case "piscola": case "ron": return b.DEnemiga < 12f && m.Curadera < 60f ? 0.5f : 0f;
                    case "monster": case "chela": return b.MePersigue && m.Curadera < 70f && sed > 0.5f ? 0.9f : 0f;
                    default: return 0f;
                }
            }
            switch (item)
            {
                case "completo": case "hamburguesa": case "curita": case "calamar_frito": case "papas_mayo": case "turbo_tasty": return falta * 1.5f;
                case "suero": return Math.Max(falta * 1.3f, cura > 0.7f ? cura : 0f);
                case "papas": case "helado": case "pan_con_queso": case "mayo_casera": case "snack_gringo": case "barrita_proteina": return falta * 1.8f;
                case "agua": case "agua_litro_medio": return cura > 0.6f || cura > 0.4f && b != null && b.C.Directo ? cura : 0f;
                case "cafe": return Math.Max(sueno, cura > 0.7f ? cura * 0.9f : sed > 0.7f ? 0.6f : 0f);
                case "monster": return sueno;
                case "bebida": return sed > 0.6f ? sed : 0f;
                case "tropical_gin": case "piscola_hora_media": case "chelas_comunitarias": return cura < 0.6f && sed > 0.6f ? sed : 0f;
                case "antibiotico": return m.Peste != "" ? 1f : 0f;
                case "cargador": return m.Bateria < 30f ? 0.8f : 0f;
                case "chela": return cura < 0.4f ? 0.5f : 0f;             // para ponerse a tono, nunca hasta irse de waja
                case "piscola": return cura < 0.3f ? 0.5f : 0f;
            }
            return 0f;
        }
        /// <summary>Un amigo cerca anda mal y uno tiene justo lo que le sirve, o encontró algo suyo: se lo pasa.</summary>
        Interactuable AlgoParaUnAmigo(Monito m, Mente b)
        {
            for (int k = 0; k < S.Monitos.Count; k++)
            {
                Monito a = S.Monitos[k]; if (a == m || !a.EnPie || V3.Dist(a.Pos, m.Pos) > 11f || !a.Vivo) continue; bool mal = a.Vida01 < m.Vida01 - 0.1f || a.Peste != "";
                for (int i = 0; i < m.Items.Length; i++)
                {
                    string it = m.Items[i]; if (string.IsNullOrEmpty(it) || m.Cantidad[i] <= 0) continue; bool suyo = Cosas.Personal(it) && Cosas.De(it) == a.Ficha.Id;
                    if (!suyo && (!mal || Valor(a, null, it, true) < 0.6f)) continue;
                    Interactuable x = InterDe(a.Id, "pasar"); if (x == null || b.Ignora(x.Id, S.Tiempo)) break; b.Casilla = (byte)i; m.Casilla = i; return x;
                }
            }
            return null;
        }

        /// <summary>Algo cercano que valga el desvío: lo que se le cayó a alguien, lucas, comida, una tienda si hay hambre y plata, o una parada que le falte.</summary>
        Interactuable AlgoQueQuiera(Monito m, Mente b)
        {
            Interactuable x = AlgoParaUnAmigo(m, b); if (x != null) return x; bool solo = AndaSolo(m);
            float hambre = 1f - m.Vida / m.VidaMax, radio = Math.Min(18f, b.C.Comida * (solo ? 0.4f : 0.6f) + b.C.Comida * hambre), mejor = 1e9f;
            for (int i = 0; i < S.Objetos.Count; i++)
            {
                Objeto o = S.Objetos[i]; if (o.Borrar || o.Tipo != TipoObjeto.Item && o.Tipo != TipoObjeto.Paquete || o.Dueno == m.Id && o.T < 1.5f) continue;
                string t = Cosas.Tipo(o.Item); bool mio = Cosas.Personal(o.Item) && Cosas.De(o.Item) == m.Ficha.Id; float r = mio ? 32f : t == Cosas.Lucas ? (Ahorra(m, b) ? 32f : solo ? 24f : 11f) : Cosas.Personal(o.Item) ? 12f : radio; if (b.ADormir && !mio) r = Math.Min(r, 8f);      // ya va camino a acostarse
                float d = V3.Dist(o.Pos, m.Pos); if (d > r || d - r * 0.5f > mejor || !LeCabe(m, o.Item) || !mio && HumanoMasCerca(o.Pos, d) || Cerca(o.Pos, 13f) != null) continue;
                Interactuable y = InterDe(o.Id); if (y == null || b.Ignora(y.Id, S.Tiempo) || YaVaOtro(m, y)) continue; mejor = d - r * 0.5f; x = y;
            }
            if (x != null) return x;
            if (m.Plata >= 2 && (hambre > 0.25f || m.Peste != "" || m.Sueno > 65f || S.Azar.Prob(0.04f * b.C.Comida / 20f))) x = MasCerca(m, b, tiendas, Math.Max(radio * 1.4f, m.Sueno > 65f ? 20f : 0f), false);
            // paradas: solos las buscan, y camino a la casa también si no van cayéndose de sueño
            if (x == null && m.Paradas.Count <= b.C.Paradas && (solo ? !b.ADormir || m.Cargando == 0 && m.Sueno + SuenoDelViaje(m, b) < 78f : S.Azar.Prob(0.2f))) x = MasCerca(m, b, paradas, solo ? 24f : 9f, true);
            return x;
        }
        Interactuable MasCerca(Monito m, Mente b, List<Interactuable> l, float r, bool nueva)
        {
            Interactuable q = null; for (int i = 0; i < l.Count; i++) { Interactuable x = l[i]; float d = V3.Dist(x.Pos, m.Pos); if (d < r && !x.Borrar && !b.Ignora(x.Id, S.Tiempo) && (!nueva || SirveDeParada(m, b, x)) && !YaVaOtro(m, x) && Cerca(x.Pos, 13f) == null) { r = d; q = x; } } return q;
        }
        static bool LeCabe(Monito m, string cosa)
        {
            for (int i = Reglas.Bolsillos; i < m.Items.Length; i++) if (string.IsNullOrEmpty(m.Items[i])) return true;
            if (Cosas.Tipo(cosa) == Cosas.Lucas && (m.TieneBilletera || m.TieneItem(Cosas.Lucas))) return true;
            if (Cosas.Cabe(cosa)) for (int i = 0; i < Reglas.Bolsillos; i++) if (string.IsNullOrEmpty(m.Items[i])) return true; return false;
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
            bool sentado = m.Mov.Estado == Estado.Sentado; if (sentado) b.TPega = S.Azar.Entre(4f, 8f);       // poco rato: sentado da más sueño
            if (sentado || b.TCerca > 3f && m.AvisoId != x.Id && m.Usando != x.Id || b.TCerca > 4f + x.Segundos && x.Segundos < 30f) { b.Ignorar(x.Id, S.Tiempo + (sentado ? 240f : 45f)); b.Cosa = null; b.IdAviso = 0; b.TCompra = 2f; }
        }
    }
}
