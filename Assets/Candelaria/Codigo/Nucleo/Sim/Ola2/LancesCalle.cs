using System;
using System.Collections.Generic;

namespace Cande
{
    // Lances con alguien o algo en la calle.

    /// <summary>Piscoleando: control falso con un secador de pelo. Miden al revés: si vas muy sobrio, te multan con una piscola.</summary>
    sealed class LancePiscoleando : Lance
    {
        public const float Dura = 50f, Rapido = 4.8f, Alcance = 15f, Plazo = 4f; readonly HashSet<int> ya = new HashSet<int>(); Monito m; float t; Npc a;
        public LancePiscoleando() : base("piscoleando") { }
        public override float Peso() { return (S.Run.Mods & Modificador.ControlPacos) != 0 ? 0.4f : 1f; }
        public override bool Puede() { if (!Adelante(22f, 48f)) return false; foreach (Npc n in S.Npcs) if (n.Ficha.Id == "pacos" && !n.Borrar && V2.Dist(n.Pos.XZ, P) < 80f) return false; return true; }
        public override void Partir()
        {
            V2 r = (Foco.Pos.XZ - P).Normal; a = Traer("colado", P + r.Derecha * 1.3f, Mate.Rumbo(r)); Traer("colado", P - r.Derecha * 1.3f, Mate.Rumbo(r)); Cosa(TipoObjeto.Paquete, Piso(P), "cono_piscoleando", 0.4f); Aviso("Están piscoleando más adelante");
            Tecla(Piso(P), Alcance + 6f, 1.2f, x => x == m ? "Reclamar: \"soy el conductor designado\"" : null, x => { if (x != m) return; Monito y = m; m = null; if (S.Azar.Prob(0.3f + 0.1f * y.Ficha.Labia)) { Di("Siga no más, jefe"); S.Despabilar(y, 6f); S.Toast(y, "Te creyeron", 1); } else Multar(y); });
        }
        void Di(string s) { if (a != null) S.Decir(a, s); }
        void Multar(Monito x) { S.Parada(x, "piscoleando"); if (x.Curadera < 50f) { Di("Marcó cero. Está muy sobrio: una piscola"); S.Tomar(x, 25f, "piscola"); S.Toast(x, "Multa: una piscola", 0); } else { Di("Así me gusta. Una para el camino"); if (!S.Dar(x, "chela")) S.Curar(x, 10f); S.Toast(x, "Pasaste el control: una chela", 1); } }
        public override void Tick(float dt)
        {
            if (m != null) { t += dt; if (!m.EnPie || D(m) > Alcance + 8f) { m = null; Di("Ese se arrancó. Anótalo"); } else if (t > Plazo) { Monito x = m; m = null; Multar(x); } }
            else if (S.Tick % 5 == 0) foreach (Monito x in S.Monitos) if (AyudaOla2.Libre(x) && AyudaOla2.Afuera(x) && !ya.Contains(x.Id) && D(x) < Alcance && x.Mov.Vel.XZ.Largo > Rapido) { ya.Add(x.Id); if (!AyudaOla2.EsJugador(x)) { Multar(x); break; } m = x; t = 0f; Di("¡PIIIIP! A la orilla, joven"); S.Sonido("silbato", Piso(P), 1f, 45f); S.Toast(x, "Te piscolearon. Reclama (E) o paga", 2); break; }
            if (S.Tick % 15 == 0) foreach (Npc n in S.Npcs) if (n.Ficha.Id == "pacos" && !n.Borrar && V2.Dist(n.Pos.XZ, P) < 30f) { Di("¡LOS DE VERDAD!"); foreach (string s in new[] { "piscola", Cosas.Lucas }) S.CrearObjeto(TipoObjeto.Item, Piso(P + S.Azar.EnCirculo(1.5f)) + new V3(0, 0.1f, 0), 120f, 0, s); Fin = true; return; }
            if (T > Dura) Fin = true;
        }
    }

    /// <summary>Remate al revés: el caballero paga porque lo lleven y cada uno baja el precio. Se la gana el último, y hay que cumplir.</summary>
    sealed class LanceRemate : Lance
    {
        public const float Cierra = 6f, Plazo = 45f, Paso = 3f, Correa = 8f; const int Parte = 5; Npc v; int precio = Parte; Monito gana; float t = -1f, parado; bool camina; V2 meta; readonly List<V2> por = new List<V2>(); int i, bajasMaquina; readonly HashSet<int> saboteo = new HashSet<int>();
        public int Precio { get { return precio; } }
        public V2 Meta { get { return meta; } }
        public LanceRemate() : base("remate") { }
        public override bool Puede() { return Adelante(18f, 42f); }
        public override void Partir()
        {
            v = Traer("viejo_120", P, Mate.Rumbo(Foco.Pos.XZ - P)); if (v == null) { Fin = true; return; } Aviso("Un caballero de corbata chueca paga por que lo lleven a un matri"); S.Decir(v, "Pago cinco lucas al que me lleve. Es aquí al lado");
            Interactuable k = Tecla(v.Pos, 2.6f, 0f, m => camina ? m != gana && !saboteo.Contains(m.Id) ? "Preguntarle por la novia" : null : gana == m ? null : precio > 0 ? "Yo lo llevo por " + (precio - 1) : null, Apretar); k.Sigue = v.Id;
        }
        void Apretar(Monito m)
        {
            if (camina) { saboteo.Add(m.Id); parado = 3f; S.Decir(v, "Ah, la novia... espérate, que tengo una foto"); return; }
            precio--; gana = m; t = T; S.Decir(m, precio == 0 ? "Por amistad" : "Yo lo llevo por " + precio); S.Decir(v, precio == 0 ? "¡Vendido!" : "¿Quién da menos?"); if (precio == 0) t = T - Cierra;
        }
        public override void Tick(float dt)
        {
            if (v == null || v.Borrar) { Fin = true; return; }
            if (!camina)
            {
                if (t < 0f) { if (T > 45f) Fin = true; return; } if (S.Tick % 45 == 0 && precio > 1 && bajasMaquina < 2) { Monito a = Maquina(12f, m => m != gana); if (a != null && S.Azar.Prob(a.Ficha.Id == "risv" ? 0.9f : 0.4f)) { bajasMaquina++; Apretar(a); if (a.Ficha.Id == "risv") S.Decir(a, "En tu auto"); } }
                if (T - t < Cierra) return; if (!AyudaOla2.EsJugador(gana)) { S.DarPlata(gana, precio); S.Toast(-1, gana.Ficha.Nombre + " se ganó la pega por " + precio + " y se lo llevó en brazos", 0); Fin = true; return; }
                for (int k = 0; k < 8; k++) { meta = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, v.Mov.Pos.XZ, 55f, 80f)); if (S.Mundo.Ruta(v.Mov.Pos.XZ, meta, por, ModoRuta.Calle) && !S.Mundo.SoloAuto(meta.X, meta.Z) && Largo() < 105f) break; if (k == 7) { S.DarPlata(gana, Math.Max(1, precio)); S.Decir(v, "Mira, si era aquí mismo"); Fin = true; return; } }
                camina = true; t = T; i = 0; Cosa(TipoObjeto.Vela, Piso(meta), "auto_matri", 1f); S.Toast(gana, "Llévalo a su auto " + AyudaOla2.Hacia(v.Pos, meta.Con(v.Pos.Y)) + ". No te alejes: 45 s", 0); S.Decir(v, "Vamos, joven. Usted adelante"); return;
            }
            if (parado > 0f) parado -= dt; float d = V3.Dist(v.Mov.Pos, gana.Mov.Pos); if (!gana.EnPie || T - t > Plazo) { S.Decir(v, "Se me hizo tarde. Mejor me caso yo"); S.Toast(gana, "No alcanzaste a llevarlo", 2); Fin = true; return; }
            while (i < por.Count && V2.Dist(v.Mov.Pos.XZ, por[i]) < 1f) i++; if (V2.Dist(v.Mov.Pos.XZ, meta) < 3f || i >= por.Count) { S.Decir(v, "Aquí era. Se pasó, joven"); if (precio > 0) S.DarPlata(gana, precio); else if (!S.Dar(gana, "monster")) X.Dejar("monster", v.Pos, 60f); S.Parada(gana, "remate"); S.Despabilar(gana, 8f); S.Toast(gana, precio > 0 ? "Pega cumplida" : "Por amistad: te regaló un monster", 1); Fin = true; return; }
            if (parado <= 0f && d < Correa) Andar(v, por[i], Paso); else if (S.Tick % 90 == 0) S.Decir(v, d >= Correa ? "¡Espéreme, joven!" : "Y ahí nos conocimos");
        }
        float Largo() { V2 p = v.Mov.Pos.XZ; float l = 0f; foreach (V2 q in por) { l += V2.Dist(p, q); p = q; } return l; }
    }

    /// <summary>Un QR verde fosforescente en un poste: puede ser Max Ammo, el soldadito Maximini o una trampa.</summary>
    sealed class LanceMaxAmmo : Lance
    {
        public const float Dura = 30f, Bateria = 3f, Radio = 40f; int salio = -1; float t; Monito m; Npc max;
        public int Salio { get { return salio; } }
        public LanceMaxAmmo() : base("max_ammo") { }
        public override bool Puede() { return Adelante(10f, 28f); }
        public override void Partir()
        { Cosa(TipoObjeto.Paquete, Piso(P) + new V3(0, 1.2f, 0), "qr", 0.4f); Aviso("Hay un QR verde pegado ahí"); Tecla(Piso(P), 2f, 1.3f, x => salio < 0 ? AyudaOla2.ConCelular(x, Bateria) ? "Escanear el QR dudoso" : "Necesitas celular con batería" : null, Escanear); }
        void Escanear(Monito x)
        {
            if (salio >= 0 || !AyudaOla2.ConCelular(x, Bateria)) return; m = x; x.Bateria -= Bateria; t = 0f; float r = S.Azar.F(); bool risv = Hay("risv"); salio = r < (risv ? 0.7f : 0.5f) ? 0 : risv || r < 0.8f ? 1 : 2;
            if (salio == 0)
            {
                S.Toast(-1, "¡MAX AMMO!", 1); S.Sonido("poder", x.Pos, 1f, 60f); foreach (Monito o in S.Monitos) if (o.EnPie && !o.Fantasma && V3.Dist(o.Pos, x.Pos) < Radio) { o.Mov.Pila = Reglas.PilaMax; o.Recarga *= 0.5f; int k = Math.Max(o.Casilla, Reglas.ManoIzq); string it = o.Items[k]; if (!string.IsNullOrEmpty(it) && !Cosas.Personal(it) && it != Cosas.Lucas && o.Cantidad[k] < 3) o.Cantidad[k]++; S.Visual("luz", o.Pos + new V3(0, 1f, 0), 2f, o.Id); } Fin = true;
            }
            else if (salio == 1) { max = Traer("maximini", x.Pos.XZ + Mate.Dir(x.Rumbo) * -1.5f); S.Toast(-1, "Salió Maximini, el soldadito", 0); if (max != null) S.Decir(max, "¡RECARGA!"); else S.Decir(x, "¡RECARGA!"); }
            else { x.Bateria = Math.Max(0f, x.Bateria - 5f); S.Toast(x, "Era trampa: tu celular le pide plata prestada a todos", 2); AyudaOla2.AlGrupo(S, x.Ficha.Nombre, "hola soy yo de verdad, ¿me prestas 5 lucas?"); }
        }
        public override void Tick(float dt)
        {
            if (salio < 0) { if (T > Dura) Fin = true; return; } t += dt; bool pulso = S.Tick % 30 == 0;
            if (salio == 2) { if (pulso && t < 12f) { S.Sonido("celular", m.Pos, 1f, 30f); Ruido(m, 25); } if (t >= 12f) Fin = true; return; }
            if (max != null && m.EnPie) Andar(max, m.Mov.Pos.XZ + (max.Mov.Pos.XZ - m.Mov.Pos.XZ).Normal * 1.6f, 5f); if (S.Tick % 75 == 0 && max != null) S.Decir(max, "¡RECARGA! ¡RECARGA!");
            if (pulso) { V3 c = max != null ? max.Pos : m.Pos; foreach (Npc n in S.Npcs) if (Comun(n) && !n.Tiene("vio_max") && V3.Dist(n.Pos, c) < 12f) { n.Poner("vio_max", 30f); S.Aturdir(n, 5f); n.Objetivo = 0; } } if (t >= 15f) Fin = true;
        }
    }

    /// <summary>Los fuegos artificiales del Tuto: se juntan lucas, uno prende y arranca. Despiertan a todos los dormidos del sector, y también a la jefa.</summary>
    sealed class LanceFuegos : Lance
    {
        public const float Junta = 30f, Mecha = 3f, Lejos = 5f, Vida = 40f; static readonly float[] Show = { 0f, 5f, 5f, 8f, 8f, 12f }, Radio = { 0f, 30f, 30f, 45f, 45f, 60f }; int pozo; float t = -1f, dura; bool revienta; readonly Dictionary<int, int> puso = new Dictionary<int, int>(); Monito prende;
        public int Pozo { get { return pozo; } }
        public LanceFuegos() : base("fuegos") { }
        public override bool Puede()
        {
            Monito d = null; float md = 160f; foreach (Monito m in S.Monitos) if (AyudaOla2.Raja(m) && m.Mov.Pos.Y > -20f) { float x = V3.Dist(m.Mov.Pos, Foco.Pos); if (x < md) { md = x; d = m; } } if (d == null) return Adelante(18f, 42f);
            for (int i = 0; i < 10; i++) { P = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, d.Mov.Pos.XZ, 9f, 24f)); if (!S.Mundo.SoloAuto(P.X, P.Z) && S.Mundo.Ruta(Foco.Pos.XZ, P, ruta, ModoRuta.Libre)) return true; } return false;
        }
        public override void Partir()
        {
            Cosa(TipoObjeto.Paquete, Piso(P), "fuegos", 0.6f); if (Hay("tuto")) { pozo = 1; AyudaOla2.AlGrupo(S, "Tuto", "Tengo unos fuegos artificiales. Puse 1, nos faltan 4"); } else S.Toast(-1, "Hay una caja de fuegos artificiales con un cartel del Tuto: \"nos faltan 5\"", 0); Aviso("Vaquita para los fuegos artificiales: 1, 3 o 5 lucas");
            Tecla(Piso(P) + new V3(0.7f, 0, 0), 1.7f, 0f, m => t < 0f && pozo < 5 && m.Plata > 0 ? "Poner 1 luca para los fuegos (van " + pozo + " de 5)" : null, m => { if (pozo < 5 && S.Pagar(m, 1)) { pozo++; int n; puso.TryGetValue(m.Id, out n); puso[m.Id] = n + 1; } }, 2);
            Tecla(Piso(P) - new V3(0.7f, 0, 0), 1.7f, 1.5f, m => t < 0f && pozo > 0 ? "Prender la mecha y arrancar" : null, m => { if (t >= 0f || pozo == 0) return; prende = m; t = T; S.Toast(-1, "¡Mecha prendida! Lejos de la caja", 2); S.Sonido("aguja", Piso(P), 1f, 30f); S.Visual("chispas", Piso(P), Mecha); });
        }
        public override void Tick(float dt)
        {
            if (t < 0f) { if (T < Junta + (pozo > 0 ? 20f : 0f)) return; foreach (KeyValuePair<int, int> k in puso) { Monito m = S.Buscar(k.Key) as Monito; if (m != null && m.EnPie) S.DarPlata(m, k.Value); } Fin = true; return; }
            if (!revienta) { if (T - t < Mecha) return; revienta = true; t = T; dura = Show[pozo]; Reventar(); return; }
            if (S.Tick % 15 == 0) { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "explosion", N = 4f, Pos = Piso(P) + new V3(S.Azar.Entre(-9f, 9f), S.Azar.Entre(14f, 24f), S.Azar.Entre(-9f, 9f)), Para = -1 }); } if (T - t >= dura) Fin = true;
        }
        void Reventar()
        {
            float r = Radio[pozo]; V3 p = Piso(P); S.Emitir(new Evento { Tipo = TipoEvento.Sonido, Txt = "fuegos", N = 1f, Pos = p, Para = -1 }); S.Toast(-1, "¡Los fuegos del Tuto!", 1); Ruido(prende, 90);
            foreach (Monito m in S.Monitos) if (AyudaOla2.Afuera(m) && D(m) < Lejos) { m.Vida = Math.Max(10f, m.Vida - 6f); S.Flop(m, (AyudaOla2.Desde(p, m.Pos) * 5f).Con(3.5f), 1.5f, 0.25f); S.Toast(m, "Quedaste con los pelos parados", 2); }
            for (int i = S.Monitos.Count - 1; i >= 0; i--) if (i < S.Monitos.Count) { Monito b = S.Monitos[i]; if (!AyudaOla2.Raja(b) || AyudaOla2.Dist(b, P) > r) continue; if (S.Espabilar(b, prende, "fuegos", Vida)) S.Decir(b, "¿Ya es año nuevo?"); }
            foreach (Monito m in S.Monitos) if (AyudaOla2.Afuera(m) && D(m) < r) { S.Despabilar(m, 8f); m.Quieto = 0f; S.Parada(m, "fuegos"); }
            foreach (Npc n in S.Npcs) if (!n.Borrar && n.Ficha.Clase != "jefa" && V2.Dist(n.Pos.XZ, P) < r) { if (n.Ficha.Id == "quiltro") S.Aviso("susto", n, "3"); else if (n.Hostil || n.Ficha.Clase == "autoridad") { S.Aturdir(n, dura); n.Objetivo = 0; } }
        }
    }

    /// <summary>La limosina que paga Risv: pasa muy de vez en cuando, con dos botones ("Voy" y "Va"), y los deja 60 m más allá. A Risv se le cobra solo si se subió, y nunca más de 2 lucas.</summary>
    sealed class LanceLimosina : Lance
    {
        public const float Espera = 14f, Viaje = 20f, Junto = 9f; public const int Cupo = 8, Cuenta = 2; Auto auto; readonly List<Monito> van = new List<Monito>(); readonly List<V2> por = new List<V2>(); int i; float t = -1f, vel; bool si;
        public LanceLimosina() : base("limosina") { }
        public override float Peso() { bool risv = false; foreach (Monito m in S.Monitos) risv |= m.Ficha.Id == "risv"; return risv ? 0.9f : 0.35f; }
        public override bool Puede()
        {
            if (!Adelante(8f, 26f)) return false; float r; V2 q = S.Mundo.PuntoAuto(P, out r); if (V2.Dist(q, Foco.Pos.XZ) > 45f || S.Mundo.SoloAuto(q.X, q.Z)) return false; CasaAmigo c = S.Mundo.BuscarCasa(Foco.Ficha.Id); V2 a = c != null ? c.Reja : S.Mundo.PuntoCalle(S.Azar, q, 80f, 140f); if (!S.Mundo.RutaAuto(q, S.Mundo.PuntoAuto(a, out r), por) || por.Count == 0) return false; P = q; return true;
        }
        public override void Partir()
        {
            auto = S.CrearAuto(TipoAuto.Transito, P, por.Count > 0 ? Mate.Rumbo(por[0] - P) : 0f); auto.EstadoAuto = "limosina"; auto.Extra = 1; S.Sonido("bocina", auto.Pos, 0.8f, 60f); S.Toast(-1, "Pasó una limosina con luces de colores. Paga Risv", 0);
            for (int k = 0; k < 2; k++) { string op = k == 0 ? "Voy" : "Va"; Tecla(auto.Pos + (Mate.Dir(auto.Rumbo) * (k == 0 ? 0.8f : -0.8f)).Con(0f), 4f, 0f, m => t < 0f ? "¿Limosina? " + op : null, m => { si = true; T = Math.Max(T, Espera - 5f); S.Toast(m, "Ganaron las dos opciones", 0); }); }
        }
        public override void Tick(float dt)
        {
            if (auto.Borrar) { Fin = true; return; } if (t < 0f)
            {
                if (T < Espera) return; if (!si) { Fin = true; return; } foreach (Monito m in S.Monitos) if (van.Count < Cupo && AyudaOla2.Libre(m) && AyudaOla2.Dist(m, P) < Junto) { van.Add(m); m.Mov.Estado = Estado.EnAuto; m.Mov.Vel = new V3(0, 0, 0); m.Usando = 0; } if (van.Count == 0) { Fin = true; return; }
                t = T; auto.Extra = 2; float l = 0f; V2 p = P; foreach (V2 q in por) { l += V2.Dist(p, q); p = q; } vel = Math.Min(60f, l) / Viaje; S.Sonido("motor", auto.Pos); S.Decir(auto, "Buenas noches. ¿Cuál es Risv?"); return;
            }
            float paso = vel * dt; V2 yo = auto.Pos.XZ; while (i < por.Count && paso > 0f) { V2 d = por[i] - yo; float l = d.Largo; if (l <= paso) { yo = por[i++]; paso -= l; } else { yo = yo + d.Normal * paso; auto.Rumbo = Mate.Rumbo(d); paso = 0f; } } auto.Pos = yo.Con(S.Mundo.Suelo(yo.X, yo.Z, auto.Pos.Y + 1f)); P = yo;
            for (int k = van.Count - 1; k >= 0; k--) { Monito m = van[k]; if (m.Mov.Estado != Estado.EnAuto || !m.EnPie) { van.RemoveAt(k); continue; } m.Mov.Pos = m.Pos = auto.Pos + new V3(0, 0.4f, 0); m.Mov.Rumbo = auto.Rumbo; m.Quieto = 0f; if (m.Apreto(Boton.Saltar)) { Bajar(m); van.RemoveAt(k); } }
            if (T - t < Viaje && van.Count > 0) return; Monito risv = null; foreach (Monito m in van) if (m.Ficha.Id == "risv") risv = m; int cuenta = 0; if (risv != null && risv.Plata > 0) { cuenta = Math.Min(Cuenta, risv.Plata); S.Pagar(risv, cuenta); S.Toast(risv, "La limosina la pagaste tú: −" + cuenta, 2); } S.Decir(auto, cuenta > 0 ? "Muchas gracias, don Risv" : "Se la anoto a Risv, entonces");
            foreach (Monito m in van) { Bajar(m); S.Curar(m, 20f); m.Curadera = Math.Min(100f, m.Curadera + 10f); S.Despabilar(m, 15f); S.Parada(m, "limosina"); S.Toast(m, "Los dejó casi donde mismo, pero con copa", 1); } van.Clear(); Fin = true;
        }
        void Bajar(Monito m) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; S.Mandar(m, auto.Pos.XZ + Mate.Dir(auto.Rumbo).Derecha * 2.2f + S.Azar.EnCirculo(1f)); }
        protected override void AlLimpiar() { foreach (Monito m in van) if (m.Mov.Estado == Estado.EnAuto) Bajar(m); van.Clear(); if (auto != null) auto.Borrar = true; }
    }
}
