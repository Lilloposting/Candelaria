using System;
using System.Collections.Generic;

namespace Cande
{
    // Poderes que pasan en el momento (o que solo eligen a quién y parten una Accion).
    public sealed partial class ModuloPoderes
    {
        /// <summary>Palacios: onda que aturde a las que alcanzan a escuchar la talla y sube el ánimo a los amigos. No atraviesa casas.</summary>
        bool Risa(Monito m, FichaJugable f)
        {
            float r = f.PoderRadio; S.Sonido("risa", m.Pos, 1f, 60f); S.Visual("onda", m.Pos, r, m.Id);
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (EsEnemiga(n) && V3.Dist(n.Pos, m.Pos) <= r && Ve(m, n)) { Aturdir(n, EsJefa(n) ? f.PoderDuracion * 0.5f : f.PoderDuracion); S.Visual("ja", n.Pos + Cabeza, 1f, n.Id); } }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !o.EnPie || V3.Dist(o.Pos, m.Pos) > r || !Ve(m, o)) continue; S.Curar(o, 5f);
                if (Tapado(o)) { Destapar(o); S.Toast(o, "La risa de " + m.Ficha.Nombre + " te delató", 2); }
            }
            return true;
        }

        /// <summary>Pablo: charco a sus pies. Lo que hace al pisarlo está en TickAceite.</summary>
        bool Aceite(Monito m, FichaJugable f)
        {
            Objeto o = S.CrearObjeto(TipoObjeto.Aceite, m.Pos, f.PoderDuracion, m.Id); o.Radio = f.PoderRadio;
            S.Sonido("agua", m.Pos); S.Visual("aceite", m.Pos, o.Radio, o.Id); return true;
        }

        /// <summary>Maluk: marca a todas y le pasa a otro las que lo venían siguiendo.</summary>
        bool Malukear(Monito m, FichaJugable f)
        {
            float r = f.PoderRadio; Monito otro = null; float mejor = 1e9f; V2 mira = Mira(m); int marcadas = 0, pasadas = 0;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !o.EnPie || o.Mov.Estado == Estado.Adentro) continue; V2 d = o.Pos.XZ - m.Pos.XZ; float l = d.Largo; if (l > r) continue;
                if (V2.Punto(d.Normal, mira) > 0.9f) l -= 1000f; if (l < mejor) { mejor = l; otro = o; }          // el que mira le gana al más cercano
            }
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!EsEnemiga(n) || V3.Dist(n.Pos, m.Pos) > r) continue; n.Poner("marcada", f.PoderDuracion, 1f, m.Id); marcadas++;
                if (n.Objetivo == m.Id && otro != null) { n.Objetivo = otro.Id; n.Ruta.Clear(); n.IRuta = 0; pasadas++; }
            }
            S.Sonido("mensaje", m.Pos); S.Visual("onda", m.Pos, r, m.Id); S.Toast(m, marcadas == 0 ? "Nadie a quien sapear" : pasadas > 0 ? "Se la pasaste a " + otro.Ficha.Nombre : "Marcadas: " + marcadas, 1);
            if (pasadas > 0) { otro.Poner("rapido_sapo", 2f, 1.25f); S.Toast(otro, "Te fuiste malukiado", 2); S.Sonido("celular", otro.Pos); S.Visual("enojo", otro.Pos + Cabeza, 1f, otro.Id); }
            return true;
        }

        /// <summary>Facuse: palmada a una sola. Por la espalda no falla; de frente falla una de cada cuatro.</summary>
        bool Tuf(Monito m, FichaJugable f)
        {
            Npc n = Enemiga(m.Pos, f.PoderRadio); if (n == null) return Nada(m, "Nadie a mano para el tuf");
            V2 d = (n.Pos.XZ - m.Pos.XZ).Normal; m.Mov.Rumbo = Mate.Rumbo(d);
            if (V2.Punto(Mate.Dir(n.Mov.Rumbo), d) < 0.2f && !n.Tiene("aturdido") && !n.Tiene("encantada") && S.Azar.Prob(0.25f)) { m.Poner("quieto", 0.5f); n.Objetivo = m.Id; S.Decir(n, "¿Qué onda?"); S.Visual("enojo", n.Pos + Cabeza, 1f, n.Id); S.Toast(m, "Te cachó de frente", 2); return true; }
            S.Sonido("tuf", n.Pos); S.Sonido("golpe", n.Pos); S.Visual("chispas", n.Pos + Cabeza, 1f, n.Id); Aturdir(n, EsJefa(n) ? f.PoderDuracion * 0.5f : f.PoderDuracion); return true;
        }

        public const float AnimoVida = 30f;
        /// <summary>Tuto: 30 de vida al más herido. A un botado se los guarda para cuando lo levanten.</summary>
        bool Animo(Monito m, FichaJugable f)
        {
            float r = f.PoderRadio; Monito peor = null; float v = 0.995f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !o.Vivo || o.Llego || V3.Dist(o.Pos, m.Pos) > r || o.Mov.Estado == Estado.Caido && animados.Contains(o.Id)) continue;
                if (o.Vida01 < v) { v = o.Vida01; peor = o; }
            }
            S.Sonido("grito", m.Pos, 0.8f); if (peor == null) return EnFalso(m, "ÁNIMO MI PERRO");
            if (peor.Mov.Estado == Estado.Caido) { animados.Add(peor.Id); S.Toast(peor, "Ánimo: te levantas con más vida", 1); } else S.Curar(peor, AnimoVida);
            S.Visual("corazones", peor.Pos + Cabeza, 1.5f, peor.Id); S.Visual("grito", m.Pos + Cabeza, r, m.Id); return true;
        }

        const float GritoEmpuje = 8f, GritoPila = 25f, GritoSeEscucha = 25f;
        /// <summary>Oriol: botón de pánico. Todas para atrás y ánimo para los amigos, pero lo escucha medio barrio.</summary>
        bool Grito(Monito m, FichaJugable f)
        {
            float r = f.PoderRadio; S.Sonido("grito", m.Pos, 1f, 80f); S.Visual("grito", m.Pos + Cabeza, r, m.Id); S.Visual("onda", m.Pos, r, m.Id);
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!EsEnemiga(n) || V3.Dist(n.Pos, m.Pos) > r) continue; V2 d = (n.Pos.XZ - m.Pos.XZ).Normal; if (d.Largo2 < 0.5f) d = Mira(m);
                Botar(n, d, GritoEmpuje, 0.9f, 0f, m, GritoEmpuje * 0.4f, f.PoderDuracion); if (!EsJefa(n)) n.Poner("aturdido", 1.2f + f.PoderDuracion);
            }
            for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o.EnPie && V3.Dist(o.Pos, m.Pos) <= r) { o.Mov.Pila = Math.Min(Reglas.PilaMax, o.Mov.Pila + GritoPila); S.Visual("notas", o.Pos + Cabeza, 1f, o.Id); } }
            Ruido(m, GritoSeEscucha); return true;
        }

        /// <summary>Pepo: se la lleva embobada detrás de él. Si alguien le pega, se enoja con el Pepo.</summary>
        bool Torta(Monito m, FichaJugable f)
        {
            Npc mejor = null; float md = 1e9f, r = f.PoderRadio; V2 mira = Mira(m);
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!EsEnemiga(n) || n.Tiene("encantada")) continue; V2 d = n.Pos.XZ - m.Pos.XZ; float l = d.Largo; if (l > r || !Ve(m, n)) continue;
                if (V2.Punto(d.Normal, mira) < 0.3f) l += r; if (l < md) { md = l; mejor = n; }                // prefiere a la que tiene al frente
            }
            return mejor == null ? Nada(m, "Nadie quiere torta") : Partir(new TortaVasca { N = mejor }, m, f.PoderDuracion);
        }

        /// <summary>Tfer: duelo de honor. Con la boca llena de queso no hay duelo.</summary>
        bool Cachipun(Monito m, FichaJugable f)
        {
            Npc n = Enemiga(m.Pos, f.PoderRadio); if (n == null) return Nada(m, "Nadie con quien jugar cachipún");
            if (n.Tiene("encantada")) return Nada(m, "Con la boca llena no hay duelo");
            return Partir(new Duelo { N = n, Plantada = f.PoderDuracion }, m, 1.5f);
        }

        /// <summary>Lillo: vuelve el que lleva más rato noqueado, o alguien que se quedó dormido en la calle. Si no hay, uno de los que se quedaron en la disco.</summary>
        bool Falta1(Monito m, FichaJugable f)
        {
            if (HayMuerto() == null && !HayPegado()) return EnFalso(m, "somos " + Presentes());
            return Partir(new FaltaUno(), m, f.PoderDuracion);
        }
        Monito HayMuerto() { for (int i = 0; i < muertos.Count; i++) { Monito o = S.Buscar(muertos[i]) as Monito; if (o != null && !o.Vivo && PuedeVolver(o)) return o; }
            for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o.Llego && !o.Fantasma && o.Mov.Estado == Estado.Durmiendo && PuedeVolver(o)) return o; } return null; }
        static bool PuedeVolver(Monito o) { return o.Despertadas < Reglas.DespertadasMax; }
        int Presentes() { int n = 0; for (int i = 0; i < S.Monitos.Count; i++) if (!S.Monitos[i].Fantasma) n++; return n; }
        bool HayPegado() { return S.Run.Caidos.Count > 0 && Presentes() < Reglas.MaxGrupo; }
        /// <summary>Lo trae al lado de quien lo llamó, con media vida y su poder sin cargar.</summary>
        Monito Traer(Monito quien)
        {
            Monito o = HayMuerto();
            if (o == null)
            {
                if (!HayPegado()) return null; string c = S.Run.Caidos[0]; int k = c.IndexOf('|'); FichaJugable f = S.Fichas.Jugable(k < 0 ? c : c.Substring(0, k)); S.Run.Caidos.RemoveAt(0); if (f == null) return null;
                o = S.NuevoMonito(f); S.Run.Total++; o.Mov.Estado = Estado.Muerto; S.Revivir(o, quien, o.VidaMax * 0.5f);
            }
            else if (!S.Espabilar(o, quien, "falta_1", o.VidaMax * 0.5f)) return null;
            S.Mandar(o, quien.Pos.XZ + Mira(quien) * 1.2f); o.Mov.Rumbo = quien.Mov.Rumbo; o.Mov.Pila = Reglas.PilaMax;
            o.Recarga = o.Ficha.PoderId == "paquete_usa" ? 0f : o.Ficha.PoderRecarga; return o;     // Kevin llega con el paquete listo
        }

        /// <summary>Vicho: salta donde el que está peor. Botados primero, después los que tienen una encima y al final el de menos vida.</summary>
        bool YoApano(Monito m, FichaJugable f)
        {
            Monito o = EnPeligro(m, f.PoderRadio); if (o == null) return EnFalso(m, "¿Quién apaña?");
            return Partir(new SaltoApano { A = o, Escudo = f.PoderDuracion }, m, 0f);
        }
        Monito EnPeligro(Monito m, float radio)
        {
            Monito r = null; float peor = 0f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !o.Vivo || o.Llego || o.CargadoPor != 0 || o.Mov.Estado == Estado.Adentro || V3.Dist(o.Pos, m.Pos) > radio) continue;
                float p = o.Mov.Estado == Estado.Caido ? 3f : Enemiga(o.Pos, 3.5f) != null ? 2f : o.Vida01 < 0.6f ? 1f : 0f; if (p > 0f) p += 1f - o.Vida01; if (p > peor) { peor = p; r = o; }
            }
            return r;
        }

        /// <summary>Pascal: agarra al amigo más cercano, aunque esté botado, y lo tira donde apunta.</summary>
        bool Lanzar(Monito m, FichaJugable f)
        {
            Monito a = Lanzable(m, f.PoderRadio); if (a == null) return Nada(m, "No hay a quién lanzar. A ti mismo no se puede");
            return Partir(new Lanzado { A = a, Dir = Mira(m), Aturde = f.PoderDuracion }, m, 0f);
        }
        Monito Lanzable(Monito m, float radio)
        {
            Monito r = null; float md = radio;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !o.Vivo || o.Llego || o.Mov.Estado == Estado.Adentro || o.Mov.Estado == Estado.EnAuto || o.CargadoPor != 0 && o.CargadoPor != m.Id) continue;
                float d = o.CargadoPor == m.Id ? 0f : V3.Dist(o.Pos, m.Pos); if (d <= md) { md = d; r = o; }
            }
            return r;
        }

        /// <summary>El botado más cercano que nadie lleva en brazos.</summary>
        Monito Botado(Monito m, float radio) { Monito r = null; float md = radio; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o == m || o.Mov.Estado != Estado.Caido || o.CargadoPor != 0) continue; float d = V3.Dist(o.Pos, m.Pos); if (d < md) { md = d; r = o; } } return r; }

        /// <summary>Pedro: el más cercano al que le sirva. Si está solo, se cura él, pero su recarga no se la salta nadie.</summary>
        bool Contacto(Monito m, FichaJugable f)
        {
            if (Contactable(m, f.PoderRadio) == null) return Nada(m, "Nadie necesita un contacto");
            return Partir(new Llamada { Radio = f.PoderRadio }, m, f.PoderDuracion);
        }
        Monito Contactable(Monito m, float radio)
        {
            Monito r = null; float md = radio + 1f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !o.Vivo || o.Llego || o.Peste == "" && o.Recarga <= 0f) continue; float d = V3.Dist(o.Pos, m.Pos); if (d > radio) continue;
                if (o.Ficha.Id == m.Ficha.Rivalidad) d += 0.6f; if (d < md) { md = d; r = o; }                  // a igual distancia, el rival espera
            }
            return r ?? (m.Peste != "" ? m : null);
        }

        // ---------- items al azar ----------
        static readonly string[] Comida = { "completo", "hamburguesa", "papas", "pan_con_queso" }, Aguante = { "bebida", "cafe", "monster", "agua" }, Ruidosos = { "bocina", "petardo", "parlante" }, Raros = { "antibiotico", "cono", "donuts", "celular_robado", "cargador" };
        string ItemAlAzar()
        {
            float p = S.Azar.F(); if (p < 0.10f) return S.Azar.Uno(Raros); if (p < 0.45f) return S.Azar.Uno(Comida); if (p < 0.75f) return S.Azar.Uno(Aguante);
            return p < 0.85f ? "linterna_buena" : p < 0.93f ? "curita" : S.Azar.Uno(Ruidosos);
        }
        void BotarItem(V3 p, string item, float segundos = 120f) { V2 q = S.Mundo.Caminable(p.XZ + Mate.Dir(S.Azar.Entre(0f, Mate.DosPI)) * 0.9f); Objeto o = S.CrearObjeto(TipoObjeto.Item, q.Con(S.Mundo.Suelo(q.X, q.Z, p.Y + 1f) + 0.1f), segundos, 0, item); o.Radio = 0.4f; }
    }
}
