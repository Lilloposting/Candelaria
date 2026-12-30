using System;
using System.Collections.Generic;

namespace Cande
{
    // Poderes que duran. Cada uso crea una Accion; el módulo la avanza hasta que termina.
    public sealed partial class ModuloPoderes
    {
        /// <summary>Un poder que dura. Si M deja de estar en pie se termina solo, salvo que sea Suelta (el auto, la caja, el soldadito).</summary>
        abstract class Accion
        {
            public ModuloPoderes P; public Sala S; public Monito M; public float T, Dura; public bool Fin, Completa;
            public virtual bool Suelta { get { return false; } }
            public virtual void Partir() { }
            /// <summary>Antes de mover los cuerpos.</summary>
            public virtual void Tick(float dt) { }
            /// <summary>Después de mover los cuerpos.</summary>
            public virtual void Despues(float dt) { }
            /// <summary>Le hicieron daño a M.</summary>
            public virtual void Herido() { }
            /// <summary>Una sola vez, al terminar (Completa) o cortarse.</summary>
            public virtual void Acabar() { }
            }

        // ---------------------------------------------------------------- mi propio cuerpo

        /// <summary>Abdo: a negro y aparece a 45–90 m. 85% queda más cerca de la casa; 15% sale mal.</summary>
        sealed class Skip : Accion
        {
            const float Min = 45f, Max = 90f, Mal = 0.15f;
            public override void Partir()
            {
                M.Poner("quieto", Dura); M.Poner("invisible", Dura); M.SinDano = Math.Max(M.SinDano, Dura + 0.8f); P.Perder(M);
                S.Sonido("magia", M.Pos); S.Visual("teleport", M.Pos, 1f, M.Id); if (M.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Cine, Txt = "skip", A = M.Id, N = Dura, Pos = M.Pos, Para = M.Jugador });
            }
            public override void Acabar()
            {
                M.Sacar("quieto"); if (!Completa || !M.EnPie) return; bool mal = S.Azar.Prob(Mal);
                S.Mandar(M, mal ? DestinoMalo() : Destino()); if (M.Mov.Estado == Estado.Aire) M.Mov.Estado = Estado.DePie; P.Perder(M);   // si llevaba a alguien en brazos, se va con él
                S.Sonido("magia", M.Pos); S.Visual("teleport", M.Pos, 1f, M.Id); S.Toast(M, mal ? "Salió mal el skip. ¿Dónde estoy?" : "Skip. Más cerca de la casa", mal ? 2 : 1);
            }
            V2 Destino()
            {
                V2 yo = M.Pos.XZ, mejor = yo, casa; bool hay = P.Casa(out casa); float md = 1e9f;
                for (int i = 0; i < 16; i++)
                {
                    V2 p = S.Mundo.PuntoCalle(S.Azar, yo, Min, Max); float l = V2.Dist(p, yo); if (l < Min * 0.9f || l > Max * 1.05f) continue;
                    float d = hay ? V2.Dist(p, casa) : 0f; if (d < md) { md = d; mejor = p; } if (md < (hay ? V2.Dist(yo, casa) : 1f) && i >= 3) break;
                }
                return md < 1e9f ? mejor : S.Mundo.PuntoCalle(S.Azar, yo, Min, Max);
            }
            /// <summary>Una banca del Huinganal, o al lado de la enemiga que esté más cerca de los 90 m.</summary>
            V2 DestinoMalo()
            {
                Npc n = null; float md = 1e9f; if (S.Azar.Prob(0.5f)) for (int i = 0; i < S.Npcs.Count; i++) { Npc x = S.Npcs[i]; float d = Math.Abs(V3.Dist(x.Pos, M.Pos) - Max); if (EsEnemiga(x) && d < Max - 30f && d < md) { md = d; n = x; } }
                if (n != null) return S.Mundo.PuntoCalle(S.Azar, n.Pos.XZ, 5f, 9f);
                IList<V3> b = S.Mundo.Bancas; if (b.Count == 0) return S.Mundo.PuntoCalle(S.Azar, M.Pos.XZ, Min, Max);
                Lugar h = null; foreach (Lugar l in S.Mundo.Lugares) if (l.Id.IndexOf("huinganal", StringComparison.OrdinalIgnoreCase) >= 0 || l.Calle.IndexOf("huinganal", StringComparison.OrdinalIgnoreCase) >= 0) { h = l; break; }
                if (h == null) return S.Azar.Uno(b).XZ;
                V3 r = b[0]; for (int i = 1; i < b.Count; i++) if (V2.Dist2(b[i].XZ, h.Pos) < V2.Dist2(r.XZ, h.Pos)) r = b[i]; return r.XZ;
            }
        }

        /// <summary>Beals: invisible y sin un ruido. Se corta si empuja, levanta a alguien o agarra un item.</summary>
        sealed class Puke : Accion
        {
            int items;
            public override void Partir()
            {
                items = Cuenta(); M.Poner("invisible", Dura); P.Perder(M); V2 atras = M.Pos.XZ - Mate.Dir(M.Mov.Rumbo) * 0.7f; S.CrearObjeto(TipoObjeto.Vomito, atras.Con(M.Pos.Y), 25f, M.Id).Radio = 0.8f; S.Visual("vapor", M.Pos, 1f, M.Id);
            }
            int Cuenta() { int k = 0; for (int i = 0; i < M.Cantidad.Length; i++) k += M.Cantidad[i]; return k; }
            public override void Tick(float dt) { P.Perder(M); int k = Cuenta(); if (k > items) Fin = true; items = k; }
            public override void Acabar() { M.Sacar("invisible"); S.Toast(M, "Ya te ven de nuevo", 0); }
        }

        /// <summary>Tala: "correte". "No". Seis segundos sin moverse, sin daño y sin dejar pasar a ninguna.</summary>
        sealed class Plantado : Accion
        {
            public float Radio;
            public override void Partir() { M.Poner("escudo", Dura); S.Sonido("poder", M.Pos); S.Visual("escudo", M.Pos, Radio, M.Id); }
            public override void Tick(float dt) { M.Poner("quieto", 0.05f); }
            public override void Despues(float dt)
            {
                for (int i = 0; i < S.Npcs.Count; i++)
                {
                    Npc n = S.Npcs[i]; if (!EsEnemiga(n) || Math.Abs(n.Mov.Pos.Y - M.Mov.Pos.Y) > 1.5f) continue; V2 d = n.Mov.Pos.XZ - M.Mov.Pos.XZ; float l = d.Largo; if (l >= Radio) continue;
                    V2 dir = l > 0.05f ? d.Normal : Mate.Dir(M.Mov.Rumbo); Choque c; V3 p = S.Mundo.Mover(n.Mov.Pos, (dir * (Radio - l)).Con(0f), n.Radio, Reglas.Alto, out c); p.Y = S.Mundo.Suelo(p.X, p.Z, p.Y); n.Mov.Pos = p; n.SincPos();
                }
            }
            public override void Acabar() { M.Sacar("escudo"); M.Sacar("quieto"); }
        }

        /// <summary>Jadre: ×1.9 y sin frenos. Una muralla o una enemiga lo cortan.</summary>
        sealed class Speedrun : Accion
        {
            const float Veces = 1.9f, Mareo = 1.5f; float antes;
            public override void Partir() { M.Poner("sin_frenos", Dura, Veces); S.Sonido("motor", M.Pos); S.Visual("humo", M.Pos, 1f, M.Id); }
            public override void Despues(float dt)
            {
                if (M.Mov.Estado != Estado.DePie && M.Mov.Estado != Estado.Aire) { Fin = true; return; }
                float v = M.Mov.Vel.XZ.Largo; V2 dir = v > 0.5f ? M.Mov.Vel.XZ.Normal : Mate.Dir(M.Mov.Rumbo); bool choco = antes > 6f && v < antes * 0.5f; antes = v;
                if (choco) { Fin = true; S.Aturdir(M, Mareo); S.Sonido("golpe", M.Pos); S.Visual("estrellas", M.Pos + Cabeza, Mareo, M.Id); return; }
                Npc n = P.Enemiga(M.Mov.Pos, 1.2f); if (n != null) { P.Botar(n, dir, 3f, 1f, 8f, M, 1.5f, 0.8f); Fin = true; return; }
                for (int i = 0; i < S.Monitos.Count; i++)         // a los amigos los despeina y sigue
                {
                    Monito o = S.Monitos[i]; if (o == M || !o.EnPie || o.Tiene("despeinado") || V3.Dist(o.Mov.Pos, M.Mov.Pos) > 1f) continue;
                    V2 lado = dir.Derecha; if (V2.Punto(o.Mov.Pos.XZ - M.Mov.Pos.XZ, lado) < 0f) lado = -lado; S.Empujar(o, (lado * 4f).Con(1.5f)); o.Poner("despeinado", 0.8f); S.Visual("polvo", o.Pos, 1f, o.Id);
                }
            }
            public override void Acabar() { M.Sacar("sin_frenos"); }
        }

        /// <summary>Camilo: pila infinita, no resbala, no tropieza y carga a un botado sin ponerse lento. Al final, dos segundos de jadeo.</summary>
        sealed class Maquina : Accion
        {
            public override void Partir()
            {
                M.Poner("maquina", Dura); M.Poner("pila_infinita", Dura); M.Mov.Pila = Reglas.PilaMax; S.Sonido("poder", M.Pos); S.Visual("vapor", M.Pos + Cabeza, Dura, M.Id);
                Monito caco = M.Cargando == 0 ? P.Botado(M, 2.2f) : null; if (caco != null) S.Cargar(M, caco);
            }
            public override void Tick(float dt)
            {
                for (int i = M.Efectos.Count - 1; i >= 0; i--) if (M.Efectos[i].Clave == "resbala" || M.Efectos[i].Clave.StartsWith("lento", StringComparison.Ordinal)) M.Efectos.RemoveAt(i);
                if (M.Cargando != 0) M.Poner("rapido_carga", 0.05f, 1f / 0.62f);
            }
            public override void Acabar()
            {
                M.Sacar("maquina"); M.Sacar("pila_infinita"); if (!M.EnPie) return;
                M.Poner("lento_jadeo", 2f, 0.65f); S.Decir(M, "me falta gym"); S.Visual("vapor", M.Pos + Cabeza, 1f, M.Id);
            }
        }

        /// <summary>Prato: siete metros derecho. La primera que toca queda en el piso; si no le achunta a nadie, el piso es para él.</summary>
        sealed class Tackle : Accion
        {
            public float Metros, Piso; V2 dir; float lleva; V3 antes; const float Rapidez = 7f / 0.6f;
            public override void Partir()
            {
                dir = Mira(M); antes = M.Mov.Pos; if (M.Tiene("rapido_aceite") || P.EnAceite(M)) Metros *= 1.5f;      // desde el aceite llega más lejos
                S.Sonido("grito", M.Pos, 0.7f); S.Visual("polvo", M.Pos, 1f, M.Id);
            }
            public override void Tick(float dt) { M.Poner("quieto", 0.05f); M.Mov.Rumbo = Mate.Rumbo(dir); V2 v = dir * (Rapidez + Reglas.Freno * dt); M.Mov.Vel = new V3(v.X, M.Mov.Vel.Y, v.Z); }
            public override void Despues(float dt)
            {
                if (M.Mov.Estado != Estado.DePie && M.Mov.Estado != Estado.Aire) { Fin = true; return; }
                float paso = V2.Dist(M.Mov.Pos.XZ, antes.XZ); lleva += paso; antes = M.Mov.Pos;
                Npc n = P.Enemiga(M.Mov.Pos + (dir * 0.4f).Con(0f), 1.2f);
                if (n != null)
                {
                    Fin = true; bool jefa = EsJefa(n); P.Botar(n, dir, 3f, Piso, 15f, M, 0.8f, 1f); if (jefa) { S.Flop(M, (-dir * 4f).Con(2.5f), 1f); return; }
                    Npc otra = P.Enemiga(n.Mov.Pos + (dir * 1.5f).Con(0f), 1.8f, n); if (otra != null) { P.Botar(otra, dir, 2f, Piso, 8f, M, 0.5f, 1f); S.Decir(M, "¡Try!"); S.Visual("confeti", otra.Pos, 1f); }
                    M.Mov.Vel = (dir * 2f).Con(0f); return;
                }
                if (lleva >= Metros || T > 1.5f || paso < Rapidez * dt * 0.4f && T > 0.05f) { Fin = true; S.Sonido("caida", M.Pos); S.Flop(M, (dir * 2.5f).Con(2f), 1f); }
            }
            public override void Acabar() { M.Sacar("quieto"); }
        }

        /// <summary>Ilabaca: habla y todas las que alcanzan a oír se quedan lentas tratando de seguir el argumento. La zona camina con él.</summary>
        sealed class Teoria : Accion
        {
            public float Radio; float habla = 1.6f;
            public override void Partir() { S.Sonido("mensaje", M.Pos); S.Visual("onda", M.Pos, Radio, M.Id); }
            public override void Tick(float dt)
            {
                if (M.Ent.Tiene(Boton.Correr)) M.Poner("lento_teoria", 0.05f, Reglas.Caminar / Reglas.Correr);     // puede caminar, no correr
                for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (EsEnemiga(n) && V3.Dist(n.Pos, M.Pos) <= Radio) n.Poner("lento_teoria", 0.2f, EsJefa(n) ? 0.7f : 0.4f); }
                habla -= dt; if (habla > 0f) return; habla = 1.9f; S.DecirUna(M, M.Ficha.FrasesPoder); S.Visual("notas", M.Pos + Cabeza, Radio, M.Id);
            }
            public override void Acabar() { if (Completa) M.Poner("quieto", 1.5f); }                              // se queda rematando con el lore
        }

        /// <summary>Cleme: zona de descanso. Quietos adentro recuperan vida y pila; él no se para, y si le pegan se cierra.</summary>
        sealed class Reposera : Accion
        {
            const float VidaPorSeg = 2f, VecesPila = 3f; public float Radio; Objeto o; bool cerrada;
            public override void Partir() { o = S.CrearObjeto(TipoObjeto.Reposera, M.Pos, -1f, M.Id); o.Rumbo = M.Mov.Rumbo; o.Radio = Radio; M.Mov.Vel = new V3(0f, 0f, 0f); M.Mov.Estado = Estado.Sentado; M.Mov.T = 0f; S.Sonido("golpe", M.Pos, 0.6f); S.Visual("onda", M.Pos, Radio, o.Id); }
            public override void Herido() { cerrada = true; Fin = true; }
            public override void Tick(float dt)
            {
                if (M.Mov.Estado != Estado.Sentado || o.Borrar) { cerrada = o.Borrar; Fin = true; return; }
                float k = VidaPorSeg;
                for (int i = 0; i < S.Monitos.Count; i++) { Monito x = S.Monitos[i]; if (x.Ficha.Id == M.Ficha.Rivalidad && x.EnPie && V3.Dist(x.Pos, o.Pos) <= Radio && x.Ent.Tiene(Boton.Correr) && x.Vel.XZ.Largo > 4f) k = VidaPorSeg * 0.5f; }
                for (int i = 0; i < S.Monitos.Count; i++)
                {
                    Monito x = S.Monitos[i]; if (!x.EnPie || V3.Dist(x.Pos, o.Pos) > Radio || x != M && (x.Ent.Mover.Largo2 > 0.01f || x.Vel.XZ.Largo > 0.4f)) continue;
                    x.Poner("regenera", 0.05f, k); x.Mov.Pila = Math.Min(Reglas.PilaMax, x.Mov.Pila + Reglas.PilaSube * (x == M ? VecesPila : VecesPila - 1f) * dt);
                }
            }
            public override void Acabar()
            {
                o.Borrar = true; if (M.Mov.Estado == Estado.Sentado) { M.Mov.Estado = Estado.DePie; M.Mov.T = 0f; }
                if (cerrada && M.EnPie) { S.Sonido("golpe", M.Pos); S.Flop(M, new V3(0f, 2.5f, 0f), 1f); S.Toast(M, "Se te cerró la reposera", 2); }
            }
        }

        // ---------------------------------------------------------------- con otro amigo

        /// <summary>Lillo: tres segundos gritando. Si le pegan se corta y pierde solo 30 s.</summary>
        sealed class FaltaUno : Accion
        {
            const float Castigo = 30f;
            public override void Partir() { S.Sonido("grito", M.Pos, 1f, 70f); S.Visual("grito", M.Pos + Cabeza, Dura, M.Id); }
            public override void Herido() { Fin = true; }
            public override void Tick(float dt) { if (M.Mov.Estado != Estado.DePie && M.Mov.Estado != Estado.Aire) { Fin = true; return; } M.Poner("quieto", 0.05f); }
            public override void Acabar()
            {
                M.Sacar("quieto"); Monito o = Completa ? P.Traer(M) : null;
                if (o == null) { M.Recarga = Math.Min(M.Recarga, Castigo); S.Toast(M, "Te cortaron el grito", 2); return; }
                S.Toast(-1, "Volvió " + o.Ficha.Nombre, 1); S.Sonido("victoria", o.Pos); S.Visual("teleport", o.Pos, 1f, o.Id); S.Visual("confeti", o.Pos, 1f, o.Id);
            }
        }

        /// <summary>Pedro: una llamada en voz baja. Peste curada y poder listo.</summary>
        sealed class Llamada : Accion
        {
            public float Radio;
            public override void Partir() { S.Sonido("celular", M.Pos, 0.4f, 12f); S.Visual("notas", M.Pos + Cabeza, Dura, M.Id); }
            public override void Acabar()
            {
                Monito o = Completa ? P.Contactable(M, Radio) : null; if (o == null) { if (M.EnPie) S.Toast(M, "Nadie contestó", 2); return; }
                if (o.Peste != "") S.Aviso("curar_peste", o); if (o.Peste != "") { string p = o.Peste; o.Peste = ""; o.PesteT = 0f; S.Emitir(new Evento { Tipo = TipoEvento.Peste, A = o.Id, Txt = p, N = 0f, Pos = o.Pos, Para = -1 }); }
                if (o != M) o.Recarga = 0f;
                S.Sonido("magia", o.Pos, 0.6f, 15f); S.Visual("billetes", o.Pos + Cabeza, 1f, o.Id); S.Toast(o, o != M ? "Vas de parte de " + M.Ficha.Nombre + ": poder listo" : "Quedaste sano", 1); if (o != M) S.Toast(M, "Quedó. Es para " + o.Ficha.Nombre, 1);
            }
        }

        /// <summary>Pascal: 16 m por el aire. Pasa rejas; si le cae a una, ella queda viendo pajaritos.</summary>
        sealed class Lanzado : Accion
        {
            const float Metros = 16f, Sube = 10.2f; public Monito A; public V2 Dir; public float Aturde; float rapidez; bool bola;
            public override bool Suelta { get { return true; } }
            public override void Partir()
            {
                S.Soltar(A); if (A.Mov.Estado != Estado.Caido) { A.Mov.Estado = Estado.Flop; A.Mov.T = -5f; }
                rapidez = Metros / (2f * Sube / Reglas.Gravedad); bola = A.Tiene("escudo"); A.Mov.Pos = M.Mov.Pos + new V3(0f, 0.6f, 0f); A.Mov.EnSuelo = false; A.Mov.Vel = (Dir * rapidez).Con(Sube); A.SinDano = Math.Max(A.SinDano, 1.4f); A.Usando = 0; A.TUsando = 0f;
                M.Mov.Rumbo = Mate.Rumbo(Dir); S.Sonido("grito", M.Pos, 0.7f); S.Visual("polvo", M.Pos, 1f, M.Id); S.DecirUna(A, A.Ficha.FrasesBotado);
            }
            public override void Tick(float dt) { if (!A.Vivo || A.Llego) { Fin = true; return; } A.Mov.Vel = new V3(Dir.X * rapidez, A.Mov.Vel.Y, Dir.Z * rapidez); }
            public override void Despues(float dt)
            {
                bool cayo = A.Mov.EnSuelo || T > 4f; if (!cayo && A.Mov.Vel.XZ.Largo < rapidez * 0.5f) { rapidez = 0f; S.Sonido("golpe", A.Pos); }      // pilló una muralla: cae ahí mismo
                for (int i = 0; i < S.Npcs.Count; i++)
                {
                    Npc n = S.Npcs[i]; if (!EsEnemiga(n) || n.Tiene("pelotazo") || V2.Dist(n.Mov.Pos.XZ, A.Mov.Pos.XZ) > (cayo ? 1.8f : 1.1f) || Math.Abs(n.Mov.Pos.Y - A.Mov.Pos.Y) > 1.5f) continue;
                    n.Poner("pelotazo", 1f); S.Sonido("golpe", n.Pos); if (bola) { P.Botar(n, Dir, 3f, Aturde, 12f, M, 1f, Aturde * 0.5f); continue; }
                    P.Aturdir(n, EsJefa(n) ? Aturde * 0.5f : Aturde); if (!EsJefa(n)) S.Danar(n, M, 12f, "le cayó un amigo encima");
                }
                if (!cayo) return; Fin = true; A.Mov.Vel = new V3(Dir.X * rapidez * 0.2f, 0f, Dir.Z * rapidez * 0.2f); if (A.Mov.Estado == Estado.Flop) { A.Mov.Estado = Estado.DePie; A.Mov.T = 0f; }
                S.Sonido("caida", A.Pos); S.Visual("polvo", A.Pos, 1.5f, A.Id);
            }
        }

        /// <summary>Vicho, primera parte: vuela en arco hasta el amigo en peligro.</summary>
        sealed class SaltoApano : Accion
        {
            public Monito A; public float Escudo; V3 de, a; float dura;
            public override void Partir()
            {
                de = M.Mov.Pos; V2 d = (de.XZ - A.Mov.Pos.XZ).Normal; if (d.Largo2 < 0.5f) d = Mate.Dir(A.Mov.Rumbo); V2 p = S.Mundo.Caminable(A.Mov.Pos.XZ + d * 1.1f); a = p.Con(S.Mundo.Suelo(p.X, p.Z, A.Mov.Pos.Y + 0.5f));
                dura = 0.45f + V3.Dist(de, a) * 0.018f; M.SinDano = Math.Max(M.SinDano, dura + 0.2f); S.Sonido("grito", M.Pos); S.Visual("humo", M.Pos, 1f, M.Id);
            }
            public override void Tick(float dt) { M.Poner("quieto", 0.05f); }
            public override void Despues(float dt)
            {
                float k = Mate.Uno(T / dura); V3 p = V3.Mezcla(de, a, k); p.Y += (2f + V3.Dist(de, a) * 0.2f) * 4f * k * (1f - k); M.Mov.Pos = p; M.Mov.Vel = new V3(0f, 0f, 0f); M.Mov.EnSuelo = false; M.Mov.Estado = Estado.Aire; M.Mov.Rumbo = Mate.Rumbo(a.XZ - de.XZ);
                if (k >= 1f) Fin = Completa = true;
            }
            public override void Acabar()
            {
                M.Sacar("quieto"); if (!Completa || !M.EnPie) return; M.Mov.Pos = a; M.Mov.EnSuelo = true; M.Mov.Estado = Estado.DePie; M.Mov.T = 0f;
                P.Seguir(new Apano(), M, Escudo);
            }
        }

        /// <summary>Vicho, segunda parte: escudo de 2 m que camina con él. Levantar a alguien adentro toma la mitad.</summary>
        sealed class Apano : Accion
        {
            const float Radio = 2f;
            public override void Partir()
            {
                S.Sonido("caida", M.Pos); S.Visual("escudo", M.Pos, Radio, M.Id); S.Visual("onda", M.Pos, 2.5f, M.Id); M.Poner("escudo", Dura);
                for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (!EsEnemiga(n) || V3.Dist(n.Pos, M.Mov.Pos) > 2.6f) continue; V2 d = (n.Pos.XZ - M.Mov.Pos.XZ).Normal; P.Botar(n, d.Largo2 > 0.5f ? d : Mate.Dir(M.Mov.Rumbo), 3f, 1f, 0f, M, 1.5f, 0.8f); }
            }
            public override void Tick(float dt)
            {
                for (int i = 0; i < S.Monitos.Count; i++)
                {
                    Monito o = S.Monitos[i]; if (o == M || !o.Vivo || V3.Dist(o.Pos, M.Pos) > Radio) continue; o.Poner("escudo", 0.05f);
                    if (o.Mov.Estado == Estado.Caido && o.Reviviendo > 0f && P.LoLevantan(o)) o.Reviviendo += dt;
                }
            }
            public override void Acabar() { M.Sacar("escudo"); }
        }

        // ---------------------------------------------------------------- contra una

        /// <summary>Pepo: la enemiga lo sigue con el plato en la mano.</summary>
        sealed class TortaVasca : Accion
        {
            public Npc N;
            public override void Partir() { P.Encantar(N, M, Dura); S.Sonido("magia", N.Pos); S.Visual("torta", N.Pos + Cabeza, Dura, N.Id); S.Visual("corazones", N.Pos + Cabeza, 1.5f, N.Id); S.Toast(M, "Está contigo. Llévatela lejos", 1); }
            public override void Tick(float dt) { if (N.Borrar || Encanto(N) != M.Id) Fin = true; }
            public override void Acabar() { if (Encanto(N) == M.Id) { N.Sacar("encantada"); N.Sacar("quieto"); } }
        }

        /// <summary>Tfer: segundo y medio cara a cara. Gana 2 de 3 (1 de 2 contra una jefa); si ella llega aturdida, casi siempre.</summary>
        sealed class Duelo : Accion
        {
            static readonly string[] Mano = { "¡Piedra!", "¡Papel!", "¡Tijera!" }; public Npc N; public float Plantada; bool aturdida;
            public override void Partir()
            {
                aturdida = N.Tiene("aturdido"); V2 d = N.Pos.XZ - M.Pos.XZ; M.Mov.Rumbo = Mate.Rumbo(d); N.Mov.Rumbo = Mate.Rumbo(-d); M.Poner("duelo", Dura); N.Poner("duelo", Dura); M.SinDano = Math.Max(M.SinDano, Dura + 0.1f); P.Encantar(N, M, Dura + 0.1f);          // se le para al frente y no le pega
                S.Sonido("cachipun", M.Pos); S.Sonido("silbato", M.Pos, 0.5f); S.Decir(M, "Ca... chi..."); S.Visual("notas", M.Pos + Cabeza, Dura, M.Id);
            }
            public override void Tick(float dt) { if (N.Borrar) { Fin = true; return; } M.Poner("quieto", 0.05f); }
            public override void Acabar()
            {
                M.Sacar("quieto"); M.Sacar("duelo"); N.Sacar("quieto"); N.Sacar("duelo"); if (Encanto(N) == M.Id) N.Sacar("encantada"); if (!Completa || N.Borrar) return;
                bool jefa = EsJefa(N), gana = S.Azar.Prob(aturdida ? 0.9f : jefa ? 0.5f : 2f / 3f); int mia = S.Azar.Entre(0, 3), suya = (mia + (gana ? 2 : 1)) % 3;      // piedra 0 < papel 1 < tijera 2 < piedra
                S.Decir(M, Mano[mia]); S.Decir(N, Mano[suya]); S.Visual("manos", M.Pos + Cabeza, mia, M.Id); S.Visual("manos", N.Pos + Cabeza, suya, N.Id);
                if (gana)
                {
                    P.Aturdir(N, jefa ? Plantada * 0.5f : Plantada); S.Sonido("victoria", M.Pos, 0.6f); S.Visual("confeti", M.Pos + Cabeza, 1f, M.Id); P.BotarItem(N.Pos, P.ItemAlAzar()); S.Toast(M, "Ganaste: soltó algo", 1);
                }
                else { S.Aturdir(M, 2f); N.Objetivo = M.Id; S.Sonido("risa", N.Pos); S.Visual("estrellas", M.Pos + Cabeza, 2f, M.Id); S.Toast(M, "Perdiste el cachipún", 2); }
            }
        }

        // ---------------------------------------------------------------- cosas que quedan sueltas

        /// <summary>Ian: tira el queso hasta 8 m. Cuando cae empieza a oler (ver TickQueso).</summary>
        sealed class Queso : Accion
        {
            const float Lejos = 8f, Vuelo = 0.55f; public float Radio, Dura2; Objeto o; V3 de, a;
            public override bool Suelta { get { return true; } }
            public override void Partir()
            {
                V2 d = Mira(M); de = M.Pos + new V3(0f, 1.2f, 0f); float l = Lejos; while (l > 1f && !S.Mundo.Ve(de, (M.Pos.XZ + d * l).Con(M.Pos.Y + 1.2f))) l -= 1f;
                V2 p = M.Pos.XZ + d * l; a = p.Con(S.Mundo.Suelo(p.X, p.Z, M.Pos.Y + 0.6f)); o = S.CrearObjeto(TipoObjeto.Queso, de, -1f, M.Id); o.Radio = 0.3f; S.Sonido("poder", M.Pos, 0.6f);
            }
            public override void Despues(float dt)
            {
                if (o.Borrar) { Fin = true; return; } float k = Mate.Uno(T / Vuelo); V3 p = V3.Mezcla(de, a, k); p.Y += 6f * k * (1f - k); o.Pos = p; o.Rumbo = T * 9f; if (k < 1f) return;
                Fin = true; o.Radio = Radio; o.Queda = Dura2; o.T = 0f; S.Sonido("caida", a, 0.6f); S.Visual("queso", a, Radio, o.Id);
            }
        }

        /// <summary>Kevin: cae una caja con 3 items. La abre cualquiera; si la pisa una enemiga, se lleva uno.</summary>
        sealed class Paquete : Accion
        {
            const float Caida = 0.9f, Alto = 14f; public float Radio; Objeto o; V3 suelo; bool llego; Interactuable inter; readonly List<string> items = new List<string>();
            public override bool Suelta { get { return true; } }
            public override void Partir()
            {
                Dura += Caida; V2 p = S.Mundo.Caminable(M.Pos.XZ + Mira(M) * Math.Min(Radio, 2.5f)); suelo = p.Con(S.Mundo.Suelo(p.X, p.Z, M.Pos.Y + 0.6f)); o = S.CrearObjeto(TipoObjeto.Paquete, suelo + new V3(0f, Alto, 0f), -1f, M.Id); o.Radio = 0.6f; o.Extra = 3;
                for (int i = 0; i < 3; i++) items.Add(P.ItemAlAzar()); S.Sonido("silbato", M.Pos, 0.6f); S.Visual("luz", suelo, Caida, o.Id);
            }
            public override void Despues(float dt)
            {
                if (o.Borrar) { Fin = true; return; }
                if (!llego)
                {
                    float k = Mate.Uno(T / Caida); o.Pos = suelo + new V3(0f, Alto * (1f - k * k), 0f); if (k < 1f) return;
                    llego = true; S.Sonido("caida", suelo); S.Visual("polvo", suelo, 1.5f); for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (EsEnemiga(n) && V3.Dist(n.Pos, suelo) < 1.4f) { P.Aturdir(n, EsJefa(n) ? 1f : 2f); n.Poner("saco_item", 3f); if (!EsJefa(n)) S.Danar(n, M, 8f, "le cayó una encomienda"); } }
                    inter = S.Interactua("paquete", suelo, 2f, 0.6f, m => "Abrir el paquete de USA", Abrir); inter.Prioridad = 1; return;
                }
                for (int i = 0; i < S.Npcs.Count && items.Count > 0; i++)
                {
                    Npc n = S.Npcs[i]; if (!EsEnemiga(n) || n.Tiene("saco_item") || n.Tiene("aturdido") || V3.Dist(n.Pos, suelo) > 1.1f) continue;
                    n.Poner("saco_item", 3f); items.RemoveAt(items.Count - 1); o.Extra = (byte)items.Count; S.Sonido("compra", suelo); S.Decir(n, "¡Mío!"); if (items.Count == 0) Fin = true;
                }
            }
            void Abrir(Monito m)
            {
                if (Fin) return; Fin = true; S.Sonido("compra", suelo); S.Visual("confeti", suelo + Cabeza, 1f, o.Id);
                for (int i = 0; i < items.Count; i++) if (i > 0 || !S.Dar(m, items[i])) P.BotarItem(suelo, items[i]); items.Clear();        // uno para el que abre, el resto al suelo para el grupo
            }
            public override void Acabar() { o.Borrar = true; if (inter != null) inter.Borrar = true; if (items.Count > 0) { S.Visual("humo", suelo, 1f); S.Toast(M, "La aduana se llevó el paquete", 2); } }
        }

        /// <summary>Valde: el Impreza sin chofer barre 30 m derecho. Las enemigas ruedan; a los amigos solo los despeina.</summary>
        sealed class Impreza : Accion
        {
            const float Linea = 30f, Atras = 6f; public float Ancho; Auto auto; V2 dir; float largo = Linea + Atras, lleva, rapidez; bool salto;
            public override bool Suelta { get { return true; } }
            public override void Partir()
            {
                dir = Mira(M); V2 yo = M.Pos.XZ; float k = Atras; while (k > 0.5f && !S.Mundo.Ve(M.Pos + Cabeza, (yo - dir * k).Con(M.Pos.Y) + Cabeza)) k -= 0.5f;
                largo = Linea + k; rapidez = largo / Dura; Dura = 0f; auto = S.CrearAuto(TipoAuto.Impreza, yo - dir * k, Mate.Rumbo(dir)); auto.EstadoAuto = "barre"; auto.Rapidez = rapidez; auto.Asientos[0] = 0;
                S.Sonido("motor", auto.Pos, 1f, 80f); S.Sonido("frenazo", auto.Pos); S.Visual("humo", auto.Pos, 1.5f, auto.Id); P.Ruido(M, 30f);
            }
            public override void Despues(float dt)
            {
                if (auto.Borrar) { Fin = true; return; } Choque c; float paso = rapidez * dt; V3 p = S.Mundo.Mover(auto.Pos, (dir * paso).Con(0f), 0.9f, 1.4f, out c); float hizo = V2.Punto(p.XZ - auto.Pos.XZ, dir); p.Y = S.Mundo.Suelo(p.X, p.Z, p.Y) + (salto && T < 0.5f ? 1f : 0f); auto.Pos = p; auto.Vel = (dir * rapidez).Con(0f); lleva += paso;
                float medio = Ancho * 0.5f + (P.SobreAceite(p) ? 1.5f : 0f);                                             // sobre el aceite no frena: barre
                for (int i = 0; i < S.Npcs.Count; i++)
                {
                    Npc n = S.Npcs[i]; if (n.Borrar || Math.Abs(n.Pos.Y - p.Y) > 2f) continue; V2 d = n.Pos.XZ - p.XZ; float ade = V2.Punto(d, dir), lado = V2.Punto(d, dir.Derecha); if (Math.Abs(ade) > 2.2f || Math.Abs(lado) > medio + n.Radio) continue;
                    if (n.Ficha.Id == "lomo_de_toro" && !salto) { salto = true; T = 0f; largo -= 5f; S.Sonido("golpe", p); S.Visual("chispas", p, 1f, auto.Id); continue; }
                    if (!EsEnemiga(n) || n.Tiene("atropellada")) continue; n.Poner("atropellada", 2f); V2 sale = (dir * 0.6f + dir.Derecha * (lado >= 0f ? 1f : -1f)).Normal;
                    P.Botar(n, EsJefa(n) ? dir : sale, 4f, 5f, 25f, M, 4f, 2f); S.Visual("polvo", n.Pos, 1.5f, n.Id);
                }
                for (int i = 0; i < S.Monitos.Count; i++)
                {
                    Monito o = S.Monitos[i]; if (!o.EnPie || o.Tiene("despeinado")) continue; V2 d = o.Pos.XZ - p.XZ; float lado = V2.Punto(d, dir.Derecha); if (Math.Abs(V2.Punto(d, dir)) > 2.2f || Math.Abs(lado) > medio) continue;
                    o.Poner("despeinado", 1f); if (o != M) S.Empujar(o, (dir.Derecha * (lado >= 0f ? 2.5f : -2.5f)).Con(0f)); S.Visual("polvo", o.Pos, 1f, o.Id);
                }
                if (lleva >= largo || hizo < paso * 0.3f) { Fin = true; S.Visual("humo", p, 2f); if (hizo < paso * 0.3f) { S.Sonido("golpe", p); S.Visual("chispas", p, 1f); } else S.Sonido("frenazo", p, 0.6f); }
            }
            public override void Acabar() { auto.Borrar = true; }
        }

        /// <summary>Risv: un soldadito de 40 cm que pelea y se lleva toda la atención. Aguanta tres golpes.</summary>
        sealed class Maximini : Accion
        {
            const float Paso = 3f, CadaPuntazo = 1f, CadaGolpe = 2f, Marcha = 2.5f; public float Radio; Npc n; float puntazo, golpe = 1f, yendose = -1f;
            public override bool Suelta { get { return true; } }
            public override void Partir()
            {
                V2 d = Mira(M); n = S.CrearNpc("maximini", M.Pos.XZ + d * 1.2f, Mate.Rumbo(d)); if (n == null) { Fin = true; return; }
                n.Dueno = M.Id; n.Hostil = false; n.Radio = 0.2f; n.EstadoIA = "marcha"; n.Caduca = Dura + Marcha + 1f; Dura = 0f; hasta = n.Caduca - Marcha - 1f;
                S.Sonido("silbato", n.Pos); S.Sonido("poder", n.Pos); S.Visual("humo", n.Pos, 0.6f, n.Id); S.Decir(n, "Attenti! Sono arrivato io");
            }
            float hasta;
            bool Queda { get { return n != null && !n.Borrar && n.Vida > 0f && S.Buscar(n.Id) == n; } }
            public override void Tick(float dt)
            {
                if (!Queda) { Fin = true; return; } n.Poner("quieto", 0.05f); if (yendose >= 0f) return;
                for (int i = 0; i < S.Npcs.Count; i++)
                {
                    Npc x = S.Npcs[i]; if (!EsEnemiga(x) || x.Tiene("aturdido") || V3.Dist(x.Pos, n.Pos) > Radio) continue; int de = Encanto(x);
                    if (de == n.Id) x.Poner("encantada", 0.2f, 1f, n.Id); else if (!x.Tiene("encantada")) P.Encantar(x, n, 0.2f);
                }
            }
            public override void Despues(float dt)
            {
                if (!Queda) return;
                if (T >= hasta && yendose < 0f) { yendose = 0f; n.EstadoIA = "saluda"; S.Decir(n, "Arrivederci, ragazzi!"); S.Sonido("silbato", n.Pos, 0.6f); }
                if (yendose >= 0f) { yendose += dt; P.Llevar(n, n.Mov.Pos + (Mate.Dir(n.Mov.Rumbo) * 3f).Con(0f), Paso, 0f, dt); if (yendose >= Marcha) { S.Visual("humo", n.Pos, 0.6f); Fin = true; } return; }
                Npc x = P.Enemiga(n.Mov.Pos, n.Ficha.Vision); if (x == null) { P.Llevar(n, M.Mov.Pos, Paso, 2.5f, dt); return; }
                P.Llevar(n, x.Mov.Pos, Paso, 1f, dt); if (V3.Dist(x.Mov.Pos, n.Mov.Pos) > 1.5f) return;
                puntazo -= dt; if (puntazo <= 0f)
                {
                    puntazo = CadaPuntazo; S.Emitir(new Evento { Tipo = TipoEvento.Golpe, A = n.Id, B = x.Id, Pos = n.Pos, Para = -1, Radio = Reglas.RangoRelevante }); S.Sonido("golpe", x.Pos, 0.5f); S.DecirUna(n, n.Ficha.FrasesAtaque, 20f); if (!EsJefa(x)) S.Danar(x, n, n.Ficha.Dano, "lo pinchó un soldadito");
                }
                if (x.Borrar || x.Tiene("aturdido") || x.Mov.Estado != Estado.DePie) return; golpe -= dt; if (golpe > 0f) return;
                golpe = CadaGolpe; S.Emitir(new Evento { Tipo = TipoEvento.Golpe, A = x.Id, B = n.Id, Pos = x.Pos, Para = -1, Radio = Reglas.RangoRelevante }); n.Vida -= 1f; S.Emitir(new Evento { Tipo = TipoEvento.Dano, A = n.Id, B = x.Id, N = 1f, Pos = n.Pos, Para = -1, Radio = Reglas.RangoRelevante });
                if (n.Vida <= 0f) { S.DecirUna(n, n.Ficha.FrasesDerrota); S.Sonido("caida", n.Pos); S.Visual("estrellas", n.Pos, 1f); Fin = true; }
            }
            public override void Acabar() { if (n != null) n.Borrar = true; }
        }
    }
}
