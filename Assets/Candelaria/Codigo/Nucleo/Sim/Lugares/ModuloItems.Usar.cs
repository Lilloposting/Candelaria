using System;

namespace Cande
{
    public sealed partial class ModuloItems
    {
        /// <summary>Usar el item de la mano. Si no sirve de nada en ese momento avisa y no se gasta: nunca se pierde un item por apurado.</summary>
        public override bool UsarItem(Monito m, string item, ref bool gasta)
        {
            item = CatalogoItems.Normal(item); Monito a; Npc n; int mano = Math.Max(m.Casilla, Reglas.ManoIzq);
            switch (item)
            {
                // comida y bebida
                case "completo": Comer(m, 30f, -12f, 0f); return true;
                case "hamburguesa": Comer(m, 40f, 0f, 0f); return true;
                case "papas": Comer(m, 18f, 0f, 0f); a = Amigo(m, 4f); if (a != null) { Comer(a, 18f, 0f, 0f); S.Toast(a, m.Ficha.Nombre + " te convidó papas", 1); } return true;
                case "pan_con_queso": Comer(m, 15f, 0f, 15f); return true;
                case "turbo_tasty": Comer(m, 60f, 0f, 0f); m.Poner("lento", 5f, 0.8f); return true;
                case "helado": Comer(m, 12f, 0f, 0f); return true;
                case "agua": case "agua_litro_medio": Tomar(m, 0f, -25f, 0f); return true;
                case "bebida": Tomar(m, 0f, 0f, 40f); S.Despabilar(m, 8f); return true;
                case "cafe": Tomar(m, 0f, -10f, 60f); S.Despabilar(m, 30f); return true;
                case "piscola": S.Tomar(m, 25f, item); m.Poner("valiente", 20f); S.Visual("estrellas", m.Pos, 1f, m.Id); S.Toast(m, "Te crees la muerte (20 s)", 1); return true;
                case "ron": S.Tomar(m, 32f, item); m.Poner("valiente", 12f); return true;
                case "chela": S.Tomar(m, 12f, item); S.Curar(m, 10f); S.Sonido("eructo", m.Pos, 0.6f, 12f); return true;
                case "six_pack": foreach (Monito o in S.Monitos) if (o.EnPie && V3.Dist(o.Pos, m.Pos) < 7f) { DarOBotar(o, "chela", 1); if (o != m) S.Toast(o, m.Ficha.Nombre + " repartió chelas", 1); } return true;
                case "promo": S.Quitar(m, item); gasta = false; DarOBotar(m, "piscola", 2); DarOBotar(m, "bebida", 1); DarOBotar(m, "hielo", 1); return true;
                case "monster": Tomar(m, 0f, 0f, 100f); S.Despabilar(m, 35f); m.Poner("pila_infinita", 8f); m.Poner("rapido", 8f, 1.12f); luego.Add(new Luego { T = 8f, Quien = m.Id, Que = "fundido" }); return true;

                // salud y aparatos
                case "suero": Tomar(m, 25f, -40f, 0f); return true;
                case "curita": a = m.Vida < m.VidaMax ? m : Amigo(m, 2.5f, true); if (a == null) return Nada(m, ref gasta, "Nadie necesita una curita"); S.Curar(a, 25f); S.Sonido("magia", a.Pos, 0.5f, 12f); return true;
                case "antibiotico": if (m.Peste == "") return Nada(m, ref gasta, "No tienes nada. Todavía"); Tomar(m, 0f, 0f, 0f); S.Aviso("curar_peste", m); return true;
                case "cargador": if (!m.TieneCelular) return Nada(m, ref gasta, "¿Y qué vas a cargar? No tienes celular"); if (m.Bateria > 99f) return Nada(m, ref gasta, "Ya estás a tope"); m.Bateria = Math.Min(100f, m.Bateria + 45f); S.Sonido("mensaje", m.Pos, 0.5f, 10f); return true;
                case Cosas.Llaves: return Nada(m, ref gasta, "Guárdalas para la reja");
                case Cosas.Billetera: return Nada(m, ref gasta, m.Plata == 0 ? "No queda ni una luca" : "Tienes " + m.Plata + (m.Plata == 1 ? " luca" : " lucas"));
                case Cosas.Celular: gasta = false; return false;                                       // lo abre la interfaz
                case "linterna_buena":
                    if (m.Tiene("encandilo")) return Nada(m, ref gasta, "Se está enfriando la ampolleta"); if (m.Bateria < 3f) return Nada(m, ref gasta, "Sin batería no alumbra");
                    gasta = false; m.Bateria -= 3f; m.Poner("encandilo", 10f); S.Visual("luz", m.Pos + (Mate.Dir(m.Ent.Rumbo) * 2f).Con(1.2f), 8f, m.Id); n = Enfrente(m, 9f); if (n != null) Frenar(n, 1.8f); return true;
                case "bocina": Tocar(m); return true;
                case "pano": Limpiar(m.Pos, 5f); foreach (Monito o in S.Monitos) if (o.EnPie && V3.Dist(o.Pos, m.Pos) < 5f) { o.Sacar("resbala"); o.Curar(-8f); } return true;
                case "cono": if (m.Tiene("cono")) return Nada(m, ref gasta, "Ya andas con uno puesto"); m.Poner("cono", 900f, 1f); S.Sonido("golpe", m.Pos, 0.4f, 10f); return true;
                case "petardo": case "hielo": case "celular_robado": case "parlante": case "donuts": case "piscina_cheddar": case "aceite_oliva": gasta = false; Lanzar(m, mano, 0.3f); return true;      // lo deja a sus pies
                case "pelota_rugby": gasta = false; Lanzar(m, mano, 1f); return true;

                // el item inicial de cada amigo
                case "aire_comprimido": n = Enfrente(m, 5f) ?? S.NpcCerca(m.Pos, 3.5f, Mala); if (n == null) return Nada(m, ref gasta, "No hay a quién echarle aire"); S.Empujar(n, Lejos(m.Pos, n.Pos, n.Ficha.Clase == "jefa" ? 6f : 11f, 2f)); S.Visual("vapor", n.Pos); S.Sonido("golpe", n.Pos, 0.6f); return true;
                case "tropical_gin": S.Tomar(m, 10f, item); m.DarPila(40f); return true;
                case "cabezal_usado": return Nada(m, ref gasta, "Se usa solo, al primer golpe");
                case "papas_mayo": m.Poner("quieto", 3f); m.Poner("regenera", 3f, 11.7f); S.Sonido("comer", m.Pos, 0.7f, 12f); if (HayObjeto(TipoObjeto.Reposera, m.Pos, 3f) && (a = Amigo(m, 4f)) != null) S.Curar(a, 35f); return true;
                case "link_reu": m.Poner("reu", 30f); m.Poner("marcada", 30f); foreach (Monito o in S.Monitos) if (o != m && o.EnPie) S.Telefono(o, "WhatsApp", m.Ficha.Nombre, "Link de la reu: estoy " + AyudaLugares.Hacia(o.Pos, m.Pos)); return true;
                case "chelas_comunitarias": S.Tomar(m, 8f, item); m.DarPila(20f); a = Amigo(m, 3f); if (a != null) { S.Tomar(a, 8f, item); a.DarPila(20f); S.Quitar(m, item); if (m.TieneItem(item)) return true; gasta = false; } return true;
                case "boleta": case "plumon": return Papeles(m, item, ref gasta);
                case "snack_gringo": Comer(m, 15f, 0f, 0f); a = Amigo(m, 4f); if (a != null) Comer(a, 15f, 0f, 0f); return true;
                case "barrita_proteina": Comer(m, m.Ficha.Id == "maluk" ? 10f : 15f, 0f, 25f); return true;
                case "pinganillo": case "audifonos": return Soplar(m, item, ref gasta);
                case "mayo_casera": Comer(m, 20f, 0f, 0f); if (S.Azar.Prob(0.25f)) { m.Poner("lento", 4f, 0.7f); S.Decir(m, "hip"); S.Sonido("eructo", m.Pos); } return true;
                case "piscola_hora_media": a = Amigo(m, 3f); if (a != null) { S.Tomar(m, 5f, item); S.Tomar(a, 5f, item); m.DarPila(20f); a.DarPila(20f); } else { S.Tomar(m, 14f, item); m.DarPila(40f); } return true;
                case "servilleta_dato": S.Aviso("descuento", m); S.Toast(m, "La próxima compra sale a mitad de precio", 1); return true;
                case "excusas": return Excusa(m, ref gasta);
                case "live_location": foreach (Monito o in S.Monitos) if (o != m && o.Vivo && !o.Llego) { o.Poner("marcada", 12f); S.Toast(m, o.Ficha.Nombre + " está " + AyudaLugares.Hacia(m.Pos, o.Pos)); } return true;
                case "guion_abejas": n = S.NpcCerca(m.Pos, 6f, Mala); if (n == null) return Nada(m, ref gasta, "Nadie quiere escuchar el guion"); Frenar(n, 4f); S.Visual("zzz", n.Pos, 4f, n.Id); S.Decir(m, "Según todas las leyes de la aviación..."); return true;
                case "calamar_frito": a = MasHerido(m, 3f); if (a == null) return Nada(m, ref gasta, "Nadie tiene hambre"); Comer(a, 35f, 0f, 0f); return true;
                case "cables": a = Amigo(m, 3f); if (a == null || a.Recarga <= 0f) return Nada(m, ref gasta, "No hay a quién hacerle puente"); a.Recarga = Math.Max(0f, a.Recarga - 20f); S.Visual("chispas", a.Pos); S.Toast(a, m.Ficha.Nombre + " te hizo puente: −20 s", 1); return true;
                case "notebook": { V2 d = Mate.Dir(m.Ent.Rumbo); m.Mov.Vel = (d * 15f).Con(9.5f); m.Mov.EnSuelo = false; m.Mov.Estado = Estado.Aire; m.Poner("escudo", 1f); S.Sonido("motor", m.Pos); S.Visual("vapor", m.Pos); Ruido(m, "20"); return true; }
            }
            return false;
        }

        // ---------- piezas ----------
        /// <summary>No hizo nada: avisa por qué. Devuelve false, así la sala no lo gasta ni avisa que se usó.</summary>
        bool Nada(Monito m, ref bool gasta, string porQue) { gasta = false; S.Toast(m, porQue, 2); return false; }
        /// <summary>Volado, la comida cura 60% más. Con la guata llena además se pasa un poco el sueño.</summary>
        void Comer(Monito m, float vida, float curadera, float pila) { S.Despabilar(m, vida * 0.25f); S.Curar(m, m.Tiene("volado") ? vida * 1.6f : vida); m.Curar(curadera); m.DarPila(pila); S.Sonido("comer", m.Pos, 0.7f, 12f); }
        void Tomar(Monito m, float vida, float curadera, float pila) { S.Curar(m, vida); m.Curar(curadera); m.DarPila(pila); S.Sonido("tomar", m.Pos, 0.7f, 12f); }
        /// <summary>Lo que no cabe queda a sus pies.</summary>
        void DarOBotar(Monito m, string item, int cuantos) { if (!S.Dar(m, item, cuantos)) AlSuelo(item, m.Pos, m.Id, cuantos); }
        Monito Amigo(Monito m, float radio, bool herido = false) { return S.MonitoCerca(m.Pos, radio, o => o != m && o.Mov.Estado != Estado.EnAuto && (!herido || o.Vida < o.VidaMax)); }
        Monito MasHerido(Monito m, float radio) { Monito r = m.Vida < m.VidaMax ? m : null; foreach (Monito o in S.Monitos) if (o.EnPie && o.Vida < o.VidaMax && V3.Dist(o.Pos, m.Pos) < radio && (r == null || o.Vida01 < r.Vida01)) r = o; return r; }
        /// <summary>La enemiga más cercana dentro de un cono de unos 100 grados.</summary>
        Npc Enfrente(Monito m, float radio) { V2 d = Mate.Dir(m.Ent.Rumbo); Npc r = null; float md = radio; foreach (Npc n in S.Npcs) if (Mala(n)) { V2 v = n.Pos.XZ - m.Pos.XZ; if (v.Largo < md && (v.Largo < 1f || V2.Punto(v.Normal, d) > 0.6f)) { md = v.Largo; r = n; } } return r; }
        void Frenar(Npc n, float segundos) { if (n.Ficha.Clase == "jefa") n.Poner("lento", segundos, 0.6f); else S.Aturdir(n, segundos); }
        bool HayObjeto(TipoObjeto t, V3 p, float radio) { foreach (Objeto o in S.Objetos) if (o.Tipo == t && !o.Borrar && V3.Dist(o.Pos, p) < radio) return true; return false; }

        void Tocar(Monito m)
        {
            S.Sonido("bocina", m.Pos, 1f, 60f); S.Visual("onda", m.Pos, 12f); Ruido(m, "40");
            foreach (Npc n in S.Npcs) if (Mala(n) && V3.Dist(n.Pos, m.Pos) < 12f) { bool jefa = n.Ficha.Clase == "jefa"; S.Empujar(n, Lejos(m.Pos, n.Pos, jefa ? 3f : 9f, 1.5f)); if (!jefa) S.Aturdir(n, 0.8f); n.Poner("lento", 3f, jefa ? 0.8f : 0.5f); }
        }
        void Limpiar(V3 p, float radio)
        {
            foreach (Objeto o in S.Objetos) if ((o.Tipo == TipoObjeto.Aceite || o.Tipo == TipoObjeto.Charco || o.Tipo == TipoObjeto.Vomito || o.Tipo == TipoObjeto.Helado) && V3.Dist(o.Pos, p) < radio + o.Radio) o.Borrar = true;
            S.Visual("salpicon", p, radio); S.Sonido("agua", p, 0.5f, 15f);
        }
        /// <summary>Papeles falsos: el efecto "pase" es el que miran los pacos y guardias.</summary>
        bool Papeles(Monito m, string item, ref bool gasta)
        {
            Npc p = S.NpcCerca(m.Pos, 7f, Paco); if (p == null && item == "boleta") return Nada(m, ref gasta, "Falta un guardia a quien mostrársela");
            m.Poner("pase", item == "plumon" && (S.Run.Mods & Modificador.Lluvia) == 0 ? 90f : 20f); if (p != null) S.DecirUna(p, p.Ficha.FrasesDerrota); S.Toast(m, "Papeles al día. Más o menos", 1); return true;
        }
        bool Soplar(Monito m, string item, ref bool gasta)
        {
            Npc n = S.NpcCerca(m.Pos, item == "audifonos" ? 25f : 60f, Mala); if (n == null) return Nada(m, ref gasta, "No se escucha a nadie cerca");
            if (item == "pinganillo" && S.Azar.Prob(0.2f)) { S.Toast(m, "Viene " + AyudaLugares.Hacia(m.Pos, m.Pos + (m.Pos - n.Pos)), 0); return true; }     // lo están vacilando: dice justo al revés
            n.Poner("marcada", item == "audifonos" ? 20f : 12f); S.Toast(m, n.Ficha.Nombre + " viene " + AyudaLugares.Hacia(m.Pos, n.Pos), 0); return true;
        }
        bool Excusa(Monito m, ref bool gasta)
        {
            Npc n = S.NpcCerca(m.Pos, 4f, Mala); if (n == null) return Nada(m, ref gasta, "Guarda la excusa para cuando la necesites");
            n.Poner("encantada", 4f); if (n.Ficha.Clase == "jefa") n.Poner("lento", 4f, 0.5f); else S.Aturdir(n, 4f); m.Sacar("quieto"); m.Sacar("lento"); S.Empujar(n, Lejos(m.Pos, n.Pos, 4f, 1f)); S.Decir(m, "No es lo que parece, déjame explicarte"); return true;
        }
    }
}
