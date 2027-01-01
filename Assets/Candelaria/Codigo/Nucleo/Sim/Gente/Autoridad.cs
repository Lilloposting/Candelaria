using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande
{
    /// <summary>
    /// Control de pacos: siempre son dos. El Uno barre la calle con la pistola (cono de 25 m) y persigue al que corre; el Dos hace caminar derecho.
    /// Su zona de luz (12 m) espanta a las comunes. Unas donuts los distraen y no se vencen.
    /// </summary>
    public sealed class ConductaPaco : Conducta
    {
        const string Control = "control", Prueba = "prueba", Trae = "trae", Donut = "donut"; const float Zona = 12f, Largo = 5f, Margen = 0.8f;
        ConductaPaco pareja; bool uno, porCono; float rapido, sinLinea, felices, barrido, base0; Monito probando; bool enPantalla; V2 ini, dirLinea; Auto auto;
        public override float Peso { get { return 3f; } }
        public override float ZonaSegura { get { return uno ? Zona : 0f; } }
        protected override bool LeGusta(Objeto o) { return o.Tipo == TipoObjeto.Donuts || o.Tipo == TipoObjeto.Item && o.Item == "donuts"; }
        public override bool Comun { get { return false; } }
        protected override bool Encantable { get { return false; } }
        protected override void Retomar() { Pasar(Control); }
        protected override void AlComer(Objeto o) { o.Borrar = true; Celebrar(); }
        protected override void Iniciar()
        {
            pareja = G.Otra<ConductaPaco>(this, 14f); uno = pareja == null || !pareja.uno; if (pareja != null) { pareja.pareja = this; N.Casa = pareja.N.Casa + Mate.Dir(pareja.base0).Derecha * 3f; } base0 = N.Mov.Rumbo; Pasar(Control);
            if (uno) { float r; V2 p = S.Mundo.PuntoAuto(N.Casa, out r); if (V2.Dist(p, N.Casa) < 14f) auto = S.CrearAuto(TipoAuto.Paco, p + Mate.Dir(r) * 4f, r); }
            Ofrecer("donuts", 2.4f, 0f, m => m.TieneItem("donuts") ? "Convidarles donuts" : null, m => { if (S.Quitar(m, "donuts")) Celebrar(); }, 2);
        }
        void Celebrar() { felices = 40f; if (pareja != null) pareja.felices = 40f; probando = null; Di("¿Son de las glaseadas? Pasen no más."); S.Visual("corazones", N.Pos, 1f, N.Id); for (int i = 0; i < S.Monitos.Count; i++) if (Dist(S.Monitos[i]) < 18f) S.Monitos[i].Poner("pase", 90f); }
        public override void AlSalir() { base.AlSalir(); if (auto != null) auto.Borrar = true; if (pareja != null) { pareja.pareja = null; if (uno) pareja.uno = true; } }
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); S.Sonido("silbato", N.Pos); Di("¿Me empujaste? ¿A mí?"); m.Sacar("pase"); Parte(m, "por empujar a la autoridad"); }
        /// <summary>Se robó un cono delante de ellos: lo corretean y, si lo pillan, se lo requisan con parte.</summary>
        public override void AlCono(Monito m) { if (felices > 0f || En(Prueba) || En(Ia.Persigue)) return; porCono = true; N.Objetivo = m.Id; S.Sonido("silbato", N.Pos); Di("¡Alto! ¡Ese cono es municipal!"); Pasar(Ia.Persigue); }
        protected override void AlAturdir() { }

        protected override void Pensar()
        {
            if (felices > 0f) { felices -= dt; Charla(6f); if (V2.Dist2(Yo, N.Casa) > 4f) IrA(N.Casa, 2f, 1.5f); return; }
            Monito o = ObjM;
            switch (N.EstadoIA)
            {
                case Control:
                    LoVeo = false; if (V2.Dist2(Yo, N.Casa) > 3f && !IrA(N.Casa, 3f, 1.2f)) break; Charla();
                    if (uno) Pistolear(); else if (Toca(9)) { Monito m = Nuevo(); if (m != null) Probar(m); } break;
                case Ia.Persigue:
                    if (o == null || !Blanco(o) || V2.Dist(Yo, N.Casa) > 30f) { Di(porCono ? "Ya... quédese con el cono... uf" : "Ya... anda no más... uf"); porCono = false; Pasar(Ia.Cansada); break; } if (o.Mov.Vel.XZ.Largo < 3.9f && Dist(o) < 9f && N.TEstado > 0.6f && Dist(o) > 2f) o.Poner("lento", 0.2f, 0.7f);
                    LoVeo = Dist(o) < 14f; Frase(N.Ficha.FrasesAtaque, 3f);
                    if (IrA(o.Pos.XZ, N.Ficha.Velocidad, 1.4f)) { if (porCono) { porCono = false; Di("Se lo requiso, joven"); S.Aviso("cono_requisado", o, N.Id.ToString(CultureInfo.InvariantCulture)); o.Sacar("pase"); Parte(o, "por robarse un cono"); } else if (pareja != null) pareja.Probar(o); else Probar(o); Pasar(Control); } break;
                case Ia.Cansada: if (N.TEstado > 2.5f) Pasar(Control); break;
                case Prueba: Linea(); break;
                default: Pasar(Control); break;
            }
        }
        bool TienePase(Monito m) { return m.Tiene("pase"); }
        void Pistolear()
        {
            barrido += dt; N.Mov.Rumbo = Mate.Angulo(base0 + Mate.Sen(barrido * Mate.PI / 3f) * 1.1f); if (!Toca(3)) return; Monito r = null;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; if (TienePase(m) || m.Mov.Vel.XZ.Largo < 5f) continue; if (Dist(m) < 10f ? Ve(m, 10f, 4f) : Ve(m, N.Ficha.Vision, 0.3f)) { r = m; break; } }
            if (r == null) { rapido = Math.Max(0f, rapido - dt); return; }
            if (rapido <= 0f) { S.Sonido("silbato", N.Pos); S.Toast(r, "Piiip: camina, camina", 2); } rapido += dt * 3f; if (rapido > 0.9f) { rapido = 0f; porCono = false; N.Objetivo = r.Id; Di("¡Alto ahí, maratonista!"); Pasar(Ia.Persigue); }
        }
        static bool Huele(Monito m) { return !m.Tiene("aliento") && (m.Tiene("volado") || m.TieneItem("mota")); }
        /// <summary>Alguien sin pase entro al control con cara de curado, o huele raro. Al fichado (le falló un robo a un peatón) lo ven desde más lejos.</summary>
        Monito Nuevo() { for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; bool ficha = m.Tiene("fichado"); if (Blanco(m) && !TienePase(m) && m.Mov.Estado == Estado.DePie && (m.Curadera > 35f && Dist(m) < 7.5f || Huele(m) && Dist(m) < 10f || ficha && Dist(m) < 15f) && Ve(m, ficha ? 15f : 10f, 4f)) return m; } return null; }
        void Probar(Monito m)
        {
            if (En(Prueba)) return; probando = m; enPantalla = false;
            // a las personas les abre la prueba en pantalla el módulo de encuentros; si no puede, se camina la raya en la calle
            if (m.Jugador >= 0) { S.Aviso("prueba_paco", m); if (m.Mini == "derecho") { enPantalla = true; Pasar(Prueba); N.Objetivo = m.Id; S.Sonido("silbato", N.Pos, 0.7f); Di("Camine derechito, joven"); return; } }
            ini = m.Pos.XZ; dirLinea = (Yo - ini).Normal; if (dirLinea.Largo2 < 0.5f) dirLinea = Mate.Dir(m.Mov.Rumbo); sinLinea = 0f; Pasar(Prueba); N.Objetivo = m.Id;
            S.Sonido("silbato", N.Pos, 0.7f); Di("Camine derechito hasta acá"); S.Toast(m, "Camina derecho hacia el paco, sin correr", 0);
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "linea", Pos = (ini + dirLinea * Largo).Con(m.Pos.Y), N = 9f, A = m.Id, Para = -1, Radio = 40 });
        }
        void Linea()
        {
            Monito m = probando; if (m == null || !m.EnPie) { probando = null; Pasar(Control); return; } if (enPantalla) { LoVeo = true; Mirar(m.Pos.XZ); if (N.TEstado > 22f || m.Mini != "derecho" && N.TEstado > 1f) { probando = null; Pasar(Control); } return; } V2 fin = ini + dirLinea * (Largo + 1.3f); LoVeo = true; if (IrA(fin, 3.4f, 0.4f)) Mirar(m.Pos.XZ);
            if (m.Jugador < 0) { m.Poner("quieto", 0.2f); if (N.TEstado > 2f) { probando = null; Aprobar(m, S.Azar.Prob(0.6f)); } return; }      // a los amigos de la IA los despacha rapido
            V2 d = m.Pos.XZ - ini; float avance = V2.Punto(d, dirLinea), lado = Math.Abs(V2.Cruz(d, dirLinea)); if (d.Largo > 16f) { probando = null; if (pareja != null) { pareja.porCono = false; pareja.N.Objetivo = m.Id; pareja.Pasar(Ia.Persigue); } Di("¡Se arrancó!"); Pasar(Control); return; }
            if (lado > Margen || m.Mov.Vel.XZ.Largo > 5f) { sinLinea += dt; if (N.TFrase <= 0f) Di("¡La raya, la raya!"); }
            if (avance >= Largo - 0.3f) { probando = null; Aprobar(m, sinLinea < 0.8f); } else if (N.TEstado > 9f || sinLinea > 1.6f) { probando = null; Aprobar(m, false); }
        }
        /// <summary>Aviso "prueba_lista": cómo salió la prueba en pantalla. 1 pasa, 0.5 pasa raspando, 0 parte, vacío = la interrumpieron.</summary>
        public void Contestada(Monito m, string txt)
        {
            if (probando != m || !enPantalla) return; probando = null; enPantalla = false; if (txt == "") { Pasar(Control); return; }
            if (txt == "0.5" && !(m.TieneItem("mota") && Huele(m))) { Pasar(Control); m.Poner("pase", 45f); Di("Sople de nuevo. Ya, pase"); S.Toast(m, "Pasaste raspando", 0); return; } Aprobar(m, txt != "0");
        }
        void Aprobar(Monito m, bool bien)
        {
            Pasar(Control); m.Poner("pase", 90f); if (m.TieneItem("mota") && Huele(m)) { m.Sacar("pase"); Di("¿Y esto? Acompáñeme"); S.Aviso("pillado", m, "mota"); S.Preso(m); return; }
            if (m.Tiene("fichado")) { m.Sacar("fichado"); Di("Usted es el de las monedas, ¿no?"); Parte(m, "por meterle la mano a un peatón"); return; }       // aunque camine derechito
            if (bien) { Di("Siga no más"); S.Toast(m, "Pasaste el control: 90 s de pase", 1); S.Sonido("reja_acierto", N.Pos, 0.6f); m.Curadera = Math.Max(0f, m.Curadera - 5f); } else { m.Sacar("pase"); Parte(m, "por caminar chueco"); }
        }
        void Parte(Monito m, string por)
        {
            S.Sonido("sirena", N.Pos, 0.6f); m.Poner("pase", 25f); if (m.Jugador < 0) { m.Poner("quieto", 3f); return; }          // los amigos de la IA no pagan parte: solo esperan
            int multa = Math.Min(4, m.Plata); if (multa > 0 && S.Pagar(m, multa)) { S.Toast(m, "Parte de " + multa + (multa == 1 ? " luca " : " lucas ") + por, 2); S.Visual("billetes", m.Pos, 1f, m.Id); return; }
            m.Poner("quieto", 7f); m.SinDano = Math.Max(m.SinDano, 7f); S.Toast(m, "Sin plata: 7 s mirando por la ventana del furgón", 2); S.Aviso("patrulla", m);
        }
    }

    /// <summary>Hace senas con la linterna: roja = quieto, verde = sigue, las dos = cualquier cosa esta mala. Si obedeces te avisa por radio de las enemigas; si no, papelito en la pantalla. Cuando hay peligro arranca primero.</summary>
    public sealed class ConductaSegurito : Conducta
    {
        const string Sena = "sena", Papel = "papel", Acude = "acude"; int sena; float bien, enfriar; V2 destino;
        protected override bool LeGusta(Objeto o) { return o.Tipo == TipoObjeto.Donuts; }
        /// <summary>La Vieja del Pepo reporto algo.</summary>
        public void Acudir(V2 p) { destino = p; Di("Copiado, voy, voy"); Pasar(Acude); }
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); Papelito(m); Di("¡Eso va en el informe!"); }
        /// <summary>Lo vio con un cono: corre detrás un rato y, si lo alcanza, se lo quita con papelito.</summary>
        public override void AlCono(Monito m) { if (En(Ia.Huye) || En(Ia.Persigue)) return; N.Objetivo = m.Id; Di("¡Oiga! ¡Ese cono es de la obra!"); S.Sonido("silbato", N.Pos, 0.8f, 30f); Pasar(Ia.Persigue); }
        protected override void Pensar()
        {
            if (enfriar > 0f) enfriar -= dt; Monito o = ObjM;
            if (Toca(8) && !En(Ia.Huye)) { Npc e = G.HostilCerca(Yo, 15f, N); if (e != null) { Di("¡Ahí viene! ¡Yo aviso, ustedes vean!"); Avisar(); G.Ruido(Yo, 25f, N); MiedoA = e.Mov.Pos.XZ; Pasar(Ia.Huye); return; } }
            switch (N.EstadoIA)
            {
                case Ia.Patrulla: Pasear(N.Ficha.Velocidad * 0.5f, 45f); Charla(); if (enfriar <= 0f && Toca(10)) { o = G.MasCerca(Yo, N.Ficha.Vision * 0.7f); if (o != null) Senalar(o); } break;
                case Acude: LoVeo = false; if (IrA(destino, N.Ficha.Velocidad, 3f) || N.TEstado > 40f) { N.Casa = destino; o = G.MasCerca(Yo, 14f); if (o != null) Senalar(o); else Pasar(Ia.Patrulla); } break;
                case Sena:
                    if (o == null || !Blanco(o) || Dist(o) > 20f) { Pasar(Ia.Patrulla); break; } Mirar(o.Pos.XZ); bool quieto = o.Mov.Vel.XZ.Largo < 0.6f; if (N.TEstado > 0.6f && (sena == 0 && quieto || sena == 1 && !quieto)) bien += dt;
                    if (N.TEstado > 2.8f) { enfriar = 25f; if (bien > 1.5f || o.Tiene("pase")) { Di("Conforme, siga"); Avisar(); S.Toast(o, "El Segurito marcó a las enemigas cercanas", 1); Pasar(Ia.Patrulla); } else { Di("¡Papelito!"); Pasar(Papel); } } break;
                case Papel: if (o == null || !Blanco(o) || N.TEstado > 7f) { Pasar(Ia.Patrulla); break; } LoVeo = true; if (IrA(o.Pos.XZ, N.Ficha.Velocidad, 1.5f)) { Papelito(o); Pasar(Ia.Patrulla); } break;
                case Ia.Persigue:
                    if (o == null || !Blanco(o) || N.TEstado > 9f || V2.Dist(Yo, N.Casa) > 35f) { Di("Ya, pero que no se repita"); Pasar(Ia.Patrulla); break; } LoVeo = true;
                    if (IrA(o.Pos.XZ, N.Ficha.Velocidad * 1.15f, 1.4f)) { Di("Esto va en el informe"); S.Aviso("cono_requisado", o, N.Id.ToString(CultureInfo.InvariantCulture)); Papelito(o); enfriar = 25f; Pasar(Ia.Patrulla); } break;
                case Ia.Huye: Huir(MiedoA, N.Ficha.Velocidad * 2f); if (N.TEstado > 5f) Pasar(Ia.Patrulla); break;
                default: Pasar(Ia.Patrulla); break;
            }
        }
        void Senalar(Monito o) { N.Objetivo = o.Id; float r = S.Azar.F(); sena = r < 0.42f ? 0 : r < 0.84f ? 1 : 2; bien = 0f; string t = sena == 0 ? "¡Alto! (luz roja)" : sena == 1 ? "¡Siga, siga! (luz verde)" : "¡Alto y siga! (las dos luces)"; Di(t); S.Toast(o, t, 0); S.Sonido("silbato", N.Pos, 0.6f, 25f); Pasar(Sena); }
        void Avisar() { for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Hostil && Dist(S.Npcs[i]) < 35f) S.Npcs[i].Poner("marcada", 10f); }
        void Papelito(Monito m) { S.Toast(m, "\"Le recomendamos cerrar bien sus puertas\"", 0); if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "papelito", Pos = m.Pos, N = 8f, A = m.Id, Para = m.Jugador }); }
    }

    /// <summary>A la salida te pide el vaso. Con labia te lo quedas (una piscola); si no, a la fila. A las jefas tambien les pide carnet. Si lo empujas te persigue 15 m.</summary>
    public sealed class ConductaGuardia : Conducta
    {
        public override float Peso { get { return 4f; } }
        public override bool Comun { get { return false; } }
        protected override void Iniciar()
        {
            Pasar(Ia.Espera);
            Ofrecer("vaso", 2.4f, 0f, m => En(Ia.Espera) && !G.Paso(Hecho.Vaso, m.Id) ? "Decirle \"nicagando\" y quedarte el vaso" : null, m =>
            {
                G.Anotar(Hecho.Vaso, m.Id); S.Decir(m, "Nicagando"); if (S.Azar.Prob(m.Tiene("pase") ? 1f : 0.4f + 0.1f * m.Ficha.Labia)) { Di("Bueno."); S.Dar(m, "piscola"); S.Toast(m, "Te quedaste con el vaso", 1); }
                else { Di("A la fila."); V2 d = (m.Pos.XZ - Yo).Normal; S.Flop(m, (d * 6f).Con(2.5f), 0.9f); m.Poner("quieto", 2.5f); }
            });
        }
        public override void AlGolpe(Monito m) { N.Sacar("encantada"); N.Objetivo = m.Id; Di("Ya. Perdiste."); Pasar(Ia.Persigue); }
        protected override void Retomar() { Pasar(Ia.Espera); }
        protected override void Pensar()
        {
            Monito o = ObjM;
            if (En(Ia.Persigue))
            {
                if (o == null || !Blanco(o) || V2.Dist(Yo, N.Casa) > 15f) { Di("Y no vuelvas"); Pasar(Ia.Espera); return; } LoVeo = true;
                if (IrA(o.Pos.XZ, N.Ficha.Velocidad, 1.4f)) { Pegar(o, N.Ficha.Dano, (o.Pos.XZ - Yo).Normal, 6f, 2.6f, 1f, "lo sacó el guardia"); Pasar(Ia.Espera); } return;
            }
            LoVeo = false; if (V2.Dist2(Yo, N.Casa) > 2f) { IrA(N.Casa, 2.5f, 1f); return; } if (!Toca(4)) return; Monito c = G.MasCerca(Yo, N.Ficha.Vision); if (c != null) { Mirar(c.Pos.XZ, 20f); Charla(16f); }          // en la puerta habla poco: la salida ya tiene harto
        }
    }
}
