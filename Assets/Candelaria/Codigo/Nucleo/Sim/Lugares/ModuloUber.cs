using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// El Uber. Mensaje "uber": Txt = id de lugar, apodo de una casa o vacío para la casa de esta noche; "cancelar" lo anula antes de que llegue. Se paga con la vaca al pedirlo.
    /// Auto.Extra: 0 anda, 1 espera, 2 lleva gente, 3 chocado y echando humo. Interactuable.Tipo: uber, escondite. Lo que habla el chofer está en ModuloUber.Chofer.cs.
    /// </summary>
    public sealed partial class ModuloUber : Modulo
    {
        public const int Cupos = 4, MaxAutos = 2; public const float Bateria = 5f, Paciencia = 14f, ViajeMax = 70f, DanoChoque = 12f, DuraChocado = 90f, MaxEscondido = 20f;
        public enum Final : byte { Copec = 0, Cerca = 1, Choque = 2, OtroBarrio = 3, SePasa = 4 }
        /// <summary>Chance de cada final, en el orden de Final.</summary>
        static readonly float[] Suerte = { 0.50f, 0.18f, 0.17f, 0.10f, 0.05f };
        static readonly string[] Clave = { "copec", "cerca", "choque", "otro_barrio", "se_paso" };
        enum Etapa : byte { Buscando, Viene, Espera, Viaja, SeVa, Chocado }
        sealed class Viaje
        {
            public Etapa En; public Auto A; public Interactuable Puerta; public int Pidio, Costo; public string Nombre; public V2 Recogida, Pedido, Destino; public Lugar Copec; public Final Como;
            public float T, Espera, Largo, Andado, Tope, Bocina, Lleno, DondeChoca; public bool Cerrado, Parte;
            public float Habla, Callado, Contesto; public int Cuento = -1, Linea; public Npc Chofer;
        }
        readonly List<Viaje> viajes = new List<Viaje>(); readonly List<V2> ruta = new List<V2>();

        protected override void AlConectar()
        {
            S.AlMensaje += (slot, m) =>
            {
                if (S.Fase != Fase.Run) return; Monito x = S.MonitoDe(slot); if (x == null) return;
                if (m.Tipo == "uber") Pedir(x, m.Txt); else if (m.Tipo == "chat" || m.Tipo == "frase") Contestar(x);
            };
            S.AlAviso += (clave, quien, txt) => { if (clave == "waja" && quien is Monito) Vomitar((Monito)quien); };
        }
        public override void IniciarRun() { viajes.Clear(); }
        public override void TerminarRun() { viajes.Clear(); }

        // ---------- pedir ----------
        /// <summary>2 lucas más 1 por cada 250 m en línea recta; con Uber caro, el doble. La interfaz la usa para mostrar el precio antes de pedir.</summary>
        public static int Tarifa(float metros, Modificador mods) { return (2 + (int)(metros / 250f)) * ((mods & Modificador.UberCaro) != 0 ? 2 : 1); }
        /// <summary>Punto y nombre de lo que se pide. Si no se reconoce, es la casa de esta noche.</summary>
        public static V2 Punto(IMundo w, string id, int casaDestino, out string nombre)
        {
            Lugar l = w.BuscarLugar(id); if (l != null) { nombre = l.Nombre; return l.Entrada; }
            CasaAmigo c = w.BuscarCasa(id); if (c == null && casaDestino >= 0 && casaDestino < w.Casas.Count) c = w.Casas[casaDestino]; if (c == null && w.Casas.Count > 0) c = w.Casas[0];
            if (c == null) { nombre = "por ahí"; return (w.Min + w.Max) * 0.5f; } nombre = c.Calle != "" ? c.Calle : c.Apodo; return c.Reja;
        }
        /// <summary>Lo llama el mensaje "uber"; también sirve para la IA y las pruebas. Devuelve false (y avisa por qué) si no se pudo.</summary>
        public bool Pedir(Monito m, string lugar)
        {
            Viaje mio = null; foreach (Viaje v in viajes) if (v.Pidio == m.Id && v.En <= Etapa.Espera) mio = v; if (lugar == "cancelar") return Cancelar(m, mio);
            string nombre; V2 p = Punto(S.Mundo, lugar ?? "", S.Run.CasaDestino, out nombre); int sale = Tarifa(V2.Dist(m.Pos.XZ, p), S.Run.Mods), andando = 0; foreach (Viaje v in viajes) if (v.En <= Etapa.Viaja) andando++;
            string no = !m.EnPie || m.Mov.Estado == Estado.EnAuto ? "Ahora no puedes" : mio != null ? "Ya viene uno en camino" : andando >= MaxAutos ? "No hay conductores cerca" : m.Bateria < Bateria ? "Sin batería no hay Uber" : S.Run.Vaca < sale ? "Sin plata no viene: sale " + sale + " y hay " + S.Run.Vaca : null;
            if (no != null) { S.Toast(m, no, 2); return false; }
            S.Gastar(sale); m.Bateria -= Bateria; float r;
            Viaje n = new Viaje { Pidio = m.Id, Costo = sale, Pedido = p, Nombre = nombre, Espera = S.Azar.Entre(15f, 40f) * (m.Ficha.Id == "ilabaca" ? 2f : 1f), Recogida = S.Mundo.PuntoAuto(m.Pos.XZ, out r), Cerrado = S.Azar.Prob(0.25f) };
            viajes.Add(n); S.Telefono(m, "Uber", "Tu conductor va en camino", "A " + nombre + ". Llega en " + (int)n.Espera + " s. −" + sale + " lucas"); return true;
        }
        bool Cancelar(Monito m, Viaje v)
        {
            if (v == null || Pasajeros(v) > 0) return false; S.Run.Vaca += Math.Max(0, v.Costo - 2); S.Toast(m, "Uber cancelado: se quedó con 2 lucas", 0); Irse(v); return true;
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            for (int i = viajes.Count - 1; i >= 0; i--)
            {
                Viaje v = viajes[i]; if (v.A != null && v.A.Borrar) { Bajar(v, false); viajes.RemoveAt(i); continue; }
                v.T += dt; if (v.Bocina > 0f) v.Bocina -= dt; Hablar(v, dt);
                switch (v.En)
                {
                    case Etapa.Buscando: if (v.T >= v.Espera - 9f) Aparecer(v); break;
                    case Etapa.Viene: if (Andar(v, dt) || v.T > v.Espera + 6f) Llegar(v); break;
                    case Etapa.Espera: Esperar(v, dt); break;
                    case Etapa.Viaja: Viajar(v, dt); break;
                    case Etapa.SeVa: if (v.A == null || Andar(v, dt) || v.T > 12f) { if (v.A != null) v.A.Borrar = true; viajes.RemoveAt(i); } break;
                    case Etapa.Chocado: if (v.Bocina <= 0f) { v.Bocina = 1.3f; S.Visual("humo", v.A.Pos + new V3(0, 1.1f, 0), 2f); } if (v.T > DuraChocado) { Bajar(v, false); v.Puerta.Borrar = v.A.Borrar = true; viajes.RemoveAt(i); } break;
                }
            }
        }
        /// <summary>El auto sale de una calle cercana, a una distancia que le tome lo que falta de la espera.</summary>
        void Aparecer(Viaje v)
        {
            float r; V2 de = S.Mundo.PuntoAuto(S.Mundo.PuntoCalle(S.Azar, v.Recogida, 60f, 110f), out r); v.A = S.CrearAuto(TipoAuto.Uber, de, r); v.A.EstadoAuto = "viene"; v.En = Etapa.Viene; v.Tope = 15f; Trazar(v, v.Recogida);
        }
        void Llegar(Viaje v)
        {
            Auto a = v.A; Estacionar(a, v.Recogida); a.Extra = 1; a.EstadoAuto = "espera"; v.En = Etapa.Espera; v.T = 0f; S.Sonido("uber_llega", a.Pos, 1f, 60f); Bocinazo(v); S.Decir(a, S.Azar.Uno(Saludos)); Monito m = S.Buscar(v.Pidio) as Monito;
            if (m != null) S.Telefono(m, "Uber", "Tu conductor llegó", AyudaLugares.Hacia(m.Pos, a.Pos) + ". Espera " + (int)Paciencia + " s");
            v.Puerta = S.Interactua("uber", a.Pos, 3.6f, 0f, x => TextoPuerta(v, x), x => Subir(v, x)); v.Puerta.Sigue = a.Id; v.Puerta.Prioridad = 1; if (v.Cerrado) { v.Puerta.Segundos = 1.2f; S.Decir(a, "Primero las cinco estrellas, ¿cierto?"); }
        }
        string TextoPuerta(Viaje v, Monito m)
        {
            if (v.En != Etapa.Espera) return null; if (Asiento(v, m) >= 0) return "Decirle que parta"; if (!m.Disponible()) return null; int n = Pasajeros(v);
            return n >= Cupos ? "Subirse al Uber (lleno)" : v.Cerrado ? "Darle cinco estrellas para que abra" : n == 0 ? "Subirse al Uber" : n == 1 ? "Subirse al Uber (1/4)" : n == 2 ? "Subirse al Uber (2/4)" : "Subirse al Uber (3/4)";
        }
        void Esperar(Viaje v, float dt)
        {
            int n = Pasajeros(v); v.Lleno = n >= Cupos ? v.Lleno + dt : 0f; if (v.Lleno > 2.5f || v.Parte && n > 0) { Partir(v); return; }
            if (v.T > Paciencia * 0.6f && v.Bocina <= 0f) Bocinazo(v); if (v.T < Paciencia) return; if (n > 0) { Partir(v); return; }
            S.Decir(v.A, "¿Me puede cancelar usted, joven?"); Monito m = S.Buscar(v.Pidio) as Monito; if (m != null) S.Toast(m, "Se fue el Uber. Y cobró igual", 2); Irse(v);
        }
        void Bocinazo(Viaje v) { v.Bocina = 4f; S.Sonido("bocina", v.A.Pos, 0.9f, 50f); S.Aviso("ruido", v.A, "30"); }

        // ---------- subir ----------
        static int Pasajeros(Viaje v) { int n = 0; if (v.A != null) for (int i = 0; i < v.A.Asientos.Length; i++) if (v.A.Asientos[i] != 0) n++; return n; }
        static int Asiento(Viaje v, Monito m) { if (v.A != null) for (int i = 0; i < v.A.Asientos.Length; i++) if (v.A.Asientos[i] == m.Id) return i; return -1; }
        /// <summary>Asientos por orden de llegada. Los amigos de la máquina ceden el suyo; al quinto jugador no lo dejan subir y parte.</summary>
        void Subir(Viaje v, Monito m)
        {
            if (Asiento(v, m) >= 0) { v.Parte = true; return; }
            if (Pasajeros(v) >= Cupos) { if (m.Jugador < 0 || !CederAsiento(v)) { S.Decir(v.A, "Caben cuatro nomás, jefe"); S.Sonido("golpe", v.A.Pos, 0.6f, 20f); Partir(v); return; } }
            else if (v.Cerrado) { v.Cerrado = false; v.Puerta.Segundos = 0f; v.T = Math.Min(v.T, Paciencia * 0.5f); S.Visual("estrellas", v.A.Pos + new V3(0, 1.6f, 0)); S.Decir(v.A, "Un cinco estrellas usted también"); return; }
            if (m.Jugador < 0 && Cupos - Pasajeros(v) <= JugadoresAPie(v)) { S.Decir(m, "Suban ustedes, yo camino"); return; }
            Monito a = S.Buscar(m.Cargando) as Monito; S.Soltar(m); if (!Sentar(v, m) || a == null) return;
            if (Pasajeros(v) >= Cupos) { S.Toast(m, "No quedó asiento para " + a.Ficha.Nombre, 2); return; }
            if (a.Mov.Estado == Estado.Caido) { S.Revivir(a, m, Reglas.VidaAlRevivir); S.Toast(a, "El aire acondicionado te revivió", 1); } Sentar(v, a);
        }
        int JugadoresAPie(Viaje v) { int n = 0; foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && m.EnPie && m.Mov.Estado != Estado.EnAuto && V3.Dist(m.Pos, v.A.Pos) < 18f) n++; return n; }
        bool CederAsiento(Viaje v)
        {
            for (int i = Cupos - 1; i >= 0; i--) { Monito a = S.Buscar(v.A.Asientos[i]) as Monito; if (a == null || a.Jugador >= 0) continue; v.A.Asientos[i] = 0; Sacar(v, i, a); S.Decir(a, "Sube tú, yo camino"); return true; }
            return false;
        }
        bool Sentar(Viaje v, Monito m)
        {
            for (int i = 0; i < Cupos; i++) if (v.A.Asientos[i] == 0) { v.A.Asientos[i] = m.Id; m.Mov.Estado = Estado.EnAuto; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); m.Usando = 0; m.TUsando = 0f; S.Sonido("golpe", v.A.Pos, 0.4f, 12f); S.Aviso("subio_uber", m); return true; }
            return false;
        }

        // ---------- el viaje ----------
        void Partir(Viaje v)
        {
            v.Como = (Final)S.Azar.Peso(Suerte); Elegir(v); v.Puerta.Borrar = true; v.En = Etapa.Viaja; v.T = v.Callado = 0f; v.A.Extra = 2; v.A.EstadoAuto = "viaja"; bool hay = Trazar(v, v.Destino); v.Tope = Mate.Limitar(v.Largo / 30f, 12f, 22f); v.DondeChoca = v.Largo * S.Azar.Entre(0.35f, 0.6f); S.Sonido("motor", v.A.Pos);
            foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && m.EnPie && m.Mov.Estado != Estado.EnAuto && (m.Id == v.Pidio || V3.Dist(m.Pos, v.A.Pos) < 25f)) S.Toast(m, "El Uber partió sin ti a " + v.Nombre + ", " + AyudaLugares.Hacia(m.Pos, v.Pedido.Con(m.Pos.Y)), 2);
            if (hay) return; foreach (int id in v.A.Asientos) { Monito m = S.Buscar(id) as Monito; if (m != null) S.Cine(m, "skip", 2f); } if (v.Como == Final.Choque) v.Como = Final.SePasa; Estacionar(v.A, v.Destino);      // sin calle hasta allá: se duermen en el camino
        }
        /// <summary>Traduce el final a un punto de la calle.</summary>
        void Elegir(Viaje v)
        {
            V2 p = v.Pedido; v.Copec = null; if (v.Como == Final.Copec && (v.Copec = CopecDelCamino(v.Recogida, p)) == null) v.Como = Final.Cerca;
            if (v.Como == Final.Copec) p = v.Copec.Entrada; else if (v.Como == Final.Cerca) p = S.Mundo.PuntoCalle(S.Azar, p, 10f, 45f); else if (v.Como == Final.SePasa) p = S.Mundo.PuntoCalle(S.Azar, p, 140f, 220f);
            else if (v.Como == Final.OtroBarrio)
            {
                V2 medio = (S.Mundo.Min + S.Mundo.Max) * 0.5f, q = p; float ancho = (S.Mundo.Max - S.Mundo.Min).Largo * 0.35f;
                for (int i = 0; i < 10; i++) { q = S.Mundo.PuntoCalle(S.Azar, medio, ancho * 0.2f, ancho); if (V2.Dist(q, p) > 220f && V2.Dist(q, v.Recogida) > 120f) break; } p = q;
            }
            float r; v.Destino = S.Mundo.PuntoAuto(p, out r); if (v.Como == Final.Choque && V2.Dist(v.Destino, v.Recogida) < 60f) v.Destino = S.Mundo.PuntoAuto(S.Mundo.PuntoCalle(S.Azar, v.Recogida, 90f, 160f), out r);
        }
        /// <summary>La Copec con menos desvío, salvo la que esté ahí mismo.</summary>
        Lugar CopecDelCamino(V2 de, V2 a)
        {
            Lugar r = null, pegada = null; float md = 1e9f, t;
            foreach (Lugar l in S.Mundo.Lugares) { if (!l.Id.Contains("copec")) continue; if (V2.Dist(l.Entrada, de) < 60f) { pegada = l; continue; } float d = Mate.DistSegmento(l.Entrada, de, a, out t) + 0.05f * V2.Dist(l.Entrada, de); if (d < md) { md = d; r = l; } }
            return r ?? pegada;
        }
        void Viajar(Viaje v, float dt)
        {
            if (v.T > ViajeMax) Estacionar(v.A, v.Destino); if (Andar(v, dt)) { Bajar(v, true); Irse(v); return; } if (Pasajeros(v) == 0) { Irse(v); return; }
            if (v.Como != Final.Choque || v.Andado < v.DondeChoca) return; V2 p = v.A.Pos.XZ, q = p + Mate.Dir(v.A.Rumbo) * 9f; if (!S.Mundo.EnRio(p.X, p.Z) && !S.Mundo.EnRio(q.X, q.Z)) Chocar(v);      // nunca arriba del puente
        }
        /// <summary>Frenazo, volantín y todos afuera. El auto queda botado: sirve de escondite, y el chofer se baja a seguir conversando.</summary>
        void Chocar(Viaje v)
        {
            Auto a = v.A; float rapidez = Math.Max(8f, a.Rapidez); V2 d = Mate.Dir(a.Rumbo); a.Rapidez = 0f; a.Vel = new V3(0, 0, 0); a.Ruta.Clear(); a.IRuta = 0; a.Rumbo = Mate.Angulo(a.Rumbo + S.Azar.Entre(0.5f, 1.1f) * (S.Azar.Prob(0.5f) ? 1f : -1f)); a.Extra = 3; a.EstadoAuto = "chocado"; v.En = Etapa.Chocado; v.T = v.Bocina = 0f;
            S.Sonido("frenazo", a.Pos, 1f, 70f); S.Sonido("vidrio", a.Pos, 1f, 60f); S.Visual("explosion", a.Pos, 2f); S.Aviso("ruido", a, "45");
            for (int i = 0; i < Cupos; i++)
            {
                Monito m = Vaciar(v, i); if (m == null) continue; V2 lado = d.Derecha * ((i & 1) == 0 ? 1f : -1f); S.Dejar(m, a.Pos.XZ + lado * 2.2f + d * (i < 2 ? 1f : -1f), a.Pos.Y); S.Aviso("bajo_uber", m, Clave[(int)Final.Choque]); m.SinDano = 0f; S.Danar(m, null, DanoChoque, "chocó arriba del Uber");
                S.Flop(m, (d * (rapidez * 0.35f) + lado * 3.5f).Con(4.5f), 1.7f); S.Toast(m, "Chocaron. El chofer dice que no fue nada", 2);
            }
            v.Puerta = S.Interactua("escondite", a.Pos, 2.8f, 0f, x => Asiento(v, x) >= 0 ? "Salir" : x.Disponible() && x.Cargando == 0 && Pasajeros(v) < Cupos && !x.Tiene("ya_se_escondio") ? "Esconderse en el auto chocado" : null, x => { int i = Asiento(v, x); if (i >= 0) { v.A.Asientos[i] = 0; Sacar(v, i, x); } else { Sentar(v, x); x.Poner("ya_se_escondio", MaxEscondido + 15f); } }); v.Puerta.Sigue = a.Id;
            v.Chofer = S.CrearNpc("chofer_uber", a.Pos.XZ + d.Derecha * 3f + d, a.Rumbo); if (v.Chofer != null) v.Chofer.Caduca = 45f; Decir(v, "Tranquilos, esto es plástico. ¿En qué iba?");
        }

        // ---------- bajar ----------
        Monito Vaciar(Viaje v, int i) { int id = v.A.Asientos[i]; v.A.Asientos[i] = 0; Monito m = id != 0 ? S.Buscar(id) as Monito : null; return m != null && m.Mov.Estado == Estado.EnAuto ? m : null; }
        void Sacar(Viaje v, int i, Monito m) { V2 d = Mate.Dir(v.A.Rumbo); S.Dejar(m, v.A.Pos.XZ + d.Derecha * ((i & 1) == 0 ? 2.4f : -2.4f) + d * (i < 2 ? 0.8f : -0.8f), v.A.Pos.Y); }
        /// <summary>Deja a todos parados en suelo caminable al lado del auto (o en la puerta de la Copec si la calle quedó lejos).</summary>
        void Bajar(Viaje v, bool llego)
        {
            if (v.A == null) return; bool puerta = llego && v.Copec != null && V2.Dist(v.A.Pos.XZ, v.Copec.Entrada) > 22f;
            for (int i = 0; i < Cupos; i++)
            {
                Monito m = Vaciar(v, i); if (m == null) continue; if (puerta) S.Dejar(m, v.Copec.Entrada + Mate.Dir(i * 1.6f) * 1.5f, S.Mundo.Suelo(v.Copec.Entrada.X, v.Copec.Entrada.Z, 2f)); else Sacar(v, i, m);
                m.SinDano = 1.5f; S.Aviso("bajo_uber", m, llego ? Clave[(int)v.Como] : ""); if (llego) S.Toast(m, v.Como == Final.Copec ? "La app dice que es aquí: la Copec" : v.Como == Final.Cerca ? "Milagro: te dejó cerca" : v.Como == Final.SePasa ? "Se pasó contando algo" : "Otro barrio. \"La aplicación decía\"", v.Como == Final.Cerca ? 1 : 0);
            }
            if (llego) { S.Sonido("frenazo", v.A.Pos, 0.8f); S.Decir(v.A, "Hasta acá nomás llego. Son cinco estrellas, ¿cierto?"); }
        }
        void Tirarse(Viaje v, int i, Monito m)
        {
            v.A.Asientos[i] = 0; Sacar(v, i, m); S.Aviso("bajo_uber", m); if (v.A.Rapidez < 3f) return; V2 d = Mate.Dir(v.A.Rumbo); S.Flop(m, (d.Derecha * ((i & 1) == 0 ? 3f : -3f) + d * (v.A.Rapidez * 0.4f)).Con(2.5f), 1.3f);
        }
        void Irse(Viaje v)
        {
            if (v.Puerta != null) v.Puerta.Borrar = true; Bajar(v, false); v.En = Etapa.SeVa; v.T = 0f; if (v.A == null) return;
            v.A.Extra = 0; v.A.EstadoAuto = "se_va"; float r; v.Tope = 14f; Trazar(v, S.Mundo.PuntoAuto(S.Mundo.PuntoCalle(S.Azar, v.A.Pos.XZ, 90f, 150f), out r));
        }
        /// <summary>Los pasajeros van pegados a su asiento, no les pasa nada y pueden tirarse con Saltar. En el auto chocado, además, salen caminando o cuando se aburren.</summary>
        public override void Despues(float dt)
        {
            for (int k = 0; k < viajes.Count; k++)
            {
                Viaje v = viajes[k]; if (v.A == null) continue; V2 d = Mate.Dir(v.A.Rumbo); bool roto = v.En == Etapa.Chocado;
                for (int i = 0; i < Cupos; i++)
                {
                    if (v.A.Asientos[i] == 0) continue; Monito m = S.Buscar(v.A.Asientos[i]) as Monito; if (m == null || m.Mov.Estado != Estado.EnAuto) { v.A.Asientos[i] = 0; continue; }
                    m.Mov.Pos = v.A.Pos + (d.Derecha * ((i & 1) == 0 ? 0.45f : -0.45f) + d * (i < 2 ? 0.4f : -0.6f)).Con(0.35f); m.Mov.Vel = v.A.Vel; m.Mov.Rumbo = v.A.Rumbo; m.SinDano = Math.Max(m.SinDano, 0.3f); m.DarPila(10f * dt);
                    if (v.En == Etapa.Viaja) { m.Aviso = "Saltar para tirarse"; m.AvisoId = 0; }
                    if (m.Mov.T > 0.5f && (m.Apreto(Boton.Saltar) || roto && (m.Ent.Mover.Largo2 > 0.2f || m.Mov.T > MaxEscondido))) Tirarse(v, i, m);
                }
            }
        }

        // ---------- manejar ----------
        void Estacionar(Auto a, V2 p) { a.Pos = p.Con(S.Mundo.Suelo(p.X, p.Z, a.Pos.Y + 1f)); a.Ruta.Clear(); a.IRuta = 0; a.Rapidez = 0f; a.Vel = new V3(0, 0, 0); }
        /// <summary>Calcula la ruta desde donde está el auto. false si no hay calle.</summary>
        bool Trazar(Viaje v, V2 a)
        {
            Auto x = v.A; bool hay = S.Mundo.RutaAuto(x.Pos.XZ, a, ruta) && ruta.Count > 0; x.Ruta.Clear(); x.IRuta = 0; v.Largo = v.Andado = 0f; if (!hay) return false;
            V2 p = x.Pos.XZ; for (int i = 0; i < ruta.Count; i++) { v.Largo += V2.Dist(p, ruta[i]); p = ruta[i]; x.Ruta.Add(p); } return true;
        }
        /// <summary>Un tick por la ruta: frena antes de las curvas, al llegar y cuando el chofer va conversando. true = llegó (o no hay ruta).</summary>
        bool Andar(Viaje v, float dt)
        {
            Auto a = v.A; if (a.IRuta >= a.Ruta.Count) return true; V2 p = a.Pos.XZ, dir = a.Ruta[a.IRuta] - p; float hasta = dir.Largo, giro = 0f;
            if (a.IRuta + 1 < a.Ruta.Count && hasta < 14f && hasta > 0.1f) giro = Math.Abs(Mate.DifAngulo(Mate.Rumbo(dir), Mate.Rumbo(a.Ruta[a.IRuta + 1] - a.Ruta[a.IRuta])));
            float meta = Math.Min(v.Tope * (v.Contesto > 0f ? 0.7f : 1f) * (1f - 0.55f * Mate.Uno(giro / 1.4f)), (float)Math.Sqrt(2f * 6f * Math.Max(0f, v.Largo - v.Andado)) + 1.5f); a.Rapidez = Mate.Hacia(a.Rapidez, meta, (meta < a.Rapidez ? 14f : 7f) * dt);
            float paso = a.Rapidez * dt; v.Andado += paso;
            while (a.IRuta < a.Ruta.Count) { V2 d = a.Ruta[a.IRuta] - p; float l = d.Largo; if (l > paso) { p = p + d * (paso / l); break; } p = a.Ruta[a.IRuta++]; paso -= l; }
            V2 iba = p - a.Pos.XZ; if (iba.Largo2 > 1e-6f) a.Rumbo = Mate.GirarHacia(a.Rumbo, Mate.Rumbo(iba), 4.5f * dt); a.Vel = (iba * (1f / dt)).Con(0f); a.Pos = p.Con(S.Mundo.Suelo(p.X, p.Z, a.Pos.Y + 0.6f)); Atropellar(v); return a.IRuta >= a.Ruta.Count;
        }
        /// <summary>Atropella suave: no quita vida, pero los desparrama hacia un lado. A los que esperan el auto no: llega frenando.</summary>
        void Atropellar(Viaje v)
        {
            Auto a = v.A; if (a.Rapidez < 3f || v.En == Etapa.Viene && v.Largo - v.Andado < 9f) return; V2 d = Mate.Dir(a.Rumbo);
            foreach (Monito m in S.Monitos) if (m.EnPie && Topa(a, m, d)) Botar(v, m, d);
            foreach (Npc n in S.Npcs) if (n.Ficha.Velocidad > 0f && Topa(a, n, d)) { if (n.Ficha.Clase == "jefa") { if (!n.Tiene("aturdido")) { S.Aturdir(n, 1f); Pitar(v); } } else Botar(v, n, d); }
        }
        static bool Topa(Auto a, Cuerpo c, V2 d)
        {
            Estado e = c.Mov.Estado; if (e != Estado.DePie && e != Estado.Aire && e != Estado.Aturdido && e != Estado.Bailando || Math.Abs(c.Pos.Y - a.Pos.Y) > 1.5f) return false;
            V2 v = c.Pos.XZ - a.Pos.XZ; float f = V2.Punto(v, d); return f > -1f && f < 2.9f && Math.Abs(V2.Punto(v, d.Derecha)) < 1.25f;
        }
        void Botar(Viaje v, Cuerpo c, V2 d) { float lado = V2.Punto(c.Pos.XZ - v.A.Pos.XZ, d.Derecha) >= 0f ? 1f : -1f; S.Flop(c, (d * (v.A.Rapidez * 0.45f) + d.Derecha * (4f * lado)).Con(3.5f), 1.2f); S.Sonido("golpe", c.Pos); Pitar(v); }
        void Pitar(Viaje v) { if (v.Bocina > 0f) return; v.Bocina = 1.5f; S.Sonido("bocina", v.A.Pos, 0.8f, 40f); }
    }
}
