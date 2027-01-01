using System;
using System.Collections.Generic;
using Cande.Puro;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Dibuja todas las entidades de la partida: amigos, gente, objetos y autos. No decide nada: lee IPartida.Entidades y los eventos.</summary>
    public sealed class SistemaMonitos : Sistema
    {
        /// <summary>El sistema que esta corriendo (o null). Para que etiquetas, camara y efectos pregunten por Cabeza y Raiz.</summary>
        public static SistemaMonitos Yo { get; private set; }

        TallerMonitos t; Transform raiz; LucesMonitos luces; int cuadro; float reloj; int calidad = -1;
        readonly Dictionary<int, float> cascos = new Dictionary<int, float>();          // quién anda con un cono de casco y hasta cuándo (el evento se repite cada 2 s)
        readonly Dictionary<int, CuerpoVista> cuerpos = new Dictionary<int, CuerpoVista>(); readonly Dictionary<int, AutoVista> autos = new Dictionary<int, AutoVista>(); readonly Dictionary<int, ObjetoVista> objetos = new Dictionary<int, ObjetoVista>();
        readonly Stack<CuerpoVista> libresC = new Stack<CuerpoVista>(); readonly Stack<AutoVista> libresA = new Stack<AutoVista>(); readonly Stack<ObjetoVista> libresO = new Stack<ObjetoVista>(); readonly List<CuerpoVista> lista = new List<CuerpoVista>(64); readonly List<int> sobran = new List<int>(64); readonly List<Muestra> muestras = new List<Muestra>();
        int hechosC, hechosA, hechosO;

        /// <summary>true: este sistema pone ademas las luces reales de focos de auto y linternas. En false (lo normal) las pone la atmosfera y aqui solo va el haz que se ve.</summary>
        public static bool LucesDeAutoYLinterna;

        /// <summary>De noche se prenden focos y haces. Lo puede escribir la atmosfera; si nadie lo toca se calcula con la hora de la run.</summary>
        public bool? Noche;

        protected override void Crear() { Yo = this; t = new TallerMonitos(); GameObject g = new GameObject("Monitos"); UnityEngine.Object.DontDestroyOnLoad(g); raiz = g.transform; luces = new LucesMonitos(raiz, 8); }

        // ---------- lo que piden los demas ----------
        /// <summary>Punto justo sobre la cabeza, para el nombre y el globo. Sigue al cuerpo aunque este botado o en brazos.</summary>
        public Vector3 Cabeza(int id)
        {
            CuerpoVista c; if (cuerpos.TryGetValue(id, out c)) return c.Cabeza(); AutoVista a; if (autos.TryGetValue(id, out a)) return a.Raiz.position + Vector3.up * 2.1f; ObjetoVista o; if (objetos.TryGetValue(id, out o)) return o.Raiz.position + Vector3.up * 0.7f;
            EntidadVista e = J.Partida != null ? J.Partida.Buscar(id) : null; return e != null ? e.Pos.U() + Vector3.up * 1.9f : Vector3.zero;
        }
        /// <summary>Transform de la entidad (pies, mirando a +Z), o null si no esta dibujada.</summary>
        public Transform Raiz(int id) { CuerpoVista c; if (cuerpos.TryGetValue(id, out c)) return c.Raiz; AutoVista a; if (autos.TryGetValue(id, out a)) return a.Raiz; ObjetoVista o; return objetos.TryGetValue(id, out o) ? o.Raiz : null; }
        /// <summary>true si se esta dibujando ahora (no esta adentro de una casa ni fuera de alcance).</summary>
        public bool SeVe(int id) { CuerpoVista c; if (cuerpos.TryGetValue(id, out c)) return c.Visible; return autos.ContainsKey(id) || objetos.ContainsKey(id); }
        /// <summary>Hueso por nombre ("cabeza", "manoD", "pecho"...), para colgar efectos.</summary>
        public Transform Hueso(int id, string nombre) { CuerpoVista c; if (!cuerpos.TryGetValue(id, out c)) return null; int i = Array.IndexOf(H.Nombre, nombre); return i < 0 ? c.Raiz : c.Hueso[i]; }
        /// <summary>Curadera 0..100 de alguien, si se sabe. La propia sale sola de la partida.</summary>
        public void PonerCuradera(int id, float curadera) { CuerpoVista c; if (cuerpos.TryGetValue(id, out c)) c.Curadera = curadera; }
        /// <summary>Un muñeco fuera de la partida: vitrina del lobby, foto final, tarjeta. Se anima solo hasta que se llame Quitar.</summary>
        public Muestra CrearMuestra(string ficha, Transform padre, int capa = 0)
        {
            Catalogo f = J.Fichas; FichaJugable fj = f != null ? f.Jugable(ficha) : null; FichaNpc fn = f != null ? f.Npc(ficha) : null; if (fj == null && fn == null) return null; MoldeCuerpo m = fj != null ? t.Molde(Clase.Monito, fj.Indice, f, new Tinte(1f, 1f, 1f), 0) : t.Molde(Clase.Npc, fn.Indice, f, Tinte.De(0xE58A3C), 0);
            CuerpoVista c = NuevoCuerpo(); c.Tomar(-1000 - muestras.Count, m); c.Raiz.SetParent(padre != null ? padre : raiz, false); if (capa != 0) c.Capa(capa); Muestra x = new Muestra(this, c); muestras.Add(x); return x;
        }
        internal void Devolver(Muestra m, CuerpoVista c) { muestras.Remove(m); if (c.Raiz == null) return; c.Raiz.SetParent(raiz, false); c.Capa(0); c.Soltar(); libresC.Push(c); }

        // ---------- partida ----------
        public override void PartidaNueva(IPartida p) { Limpiar(); if (p.Run != null) foreach (JugadorRun j in p.Run.Jugadores) { FichaJugable f = p.Fichas.Jugable(j.Ficha); if (f != null) t.Molde(Clase.Monito, f.Indice, p.Fichas, new Tinte(1f, 1f, 1f), 0); } }
        public override void PartidaCerrada() { Limpiar(); }
        public override void FaseNueva(Fase f)
        {   // las jefas y los propios se dejan armados antes de que aparezcan
            if (J.Partida == null || f != Fase.Run && f != Fase.Intro) return; Catalogo c = J.Partida.Fichas; foreach (FichaNpc n in c.Npcs) if (n.Clase == "jefa") t.Molde(Clase.Npc, n.Indice, c, Tinte.De(0xE58A3C), 0).Pedir(0);
        }
        void Limpiar()
        {
            cascos.Clear(); foreach (KeyValuePair<int, CuerpoVista> x in cuerpos) { x.Value.Soltar(); libresC.Push(x.Value); } cuerpos.Clear(); foreach (KeyValuePair<int, AutoVista> x in autos) { SoltarAuto(x.Value); } autos.Clear(); foreach (KeyValuePair<int, ObjetoVista> x in objetos) { x.Value.Soltar(); libresO.Push(x.Value); } objetos.Clear(); luces.Apagar();
        }
        CuerpoVista NuevoCuerpo() { return libresC.Count > 0 ? libresC.Pop() : new CuerpoVista(t, raiz, hechosC++); }
        void SoltarAuto(AutoVista a) { if (a.Chofer != null) { a.Chofer.Soltar(); libresC.Push(a.Chofer); a.Chofer = null; } a.Soltar(); libresA.Push(a); }

        public override void Cuadro(float dt)
        {
            cuadro++; reloj += dt; if (J.Opciones != null && J.Opciones.Calidad != calidad) { calidad = J.Opciones.Calidad; luces.Tope(calidad <= 0 ? 3 : calidad == 1 ? 5 : 8); }
            Vector3 cam = J.Camara != null ? J.Camara.transform.position : Vector3.zero; float lupa = J.Camara != null ? Mathf.Clamp(J.Camara.fieldOfView / 62f, 0.5f, 1.4f) : 1f; IPartida p = J.Partida; if (p == null) { Muestras(dt, cam); luces.Repartir(); return; }
            float hora = p.Run != null && p.Run.Hora > 0f ? p.Run.Hora : 4f; bool noche = Noche ?? (hora < 6.75f || hora > 20f); IList<EntidadVista> es = p.Entidades; lista.Clear();

            // 1. autos y objetos; los cuerpos solo se anotan
            for (int i = 0; i < es.Count; i++)
            {
                EntidadVista e = es[i]; float d = Vector3.Distance(cam, e.Pos.U()) * lupa; switch (e.Clase)
                {
                    case Clase.Auto: { AutoVista a; if (autos.TryGetValue(e.Id, out a) && a.Tipo != e.Modelo) { autos.Remove(e.Id); SoltarAuto(a); a = null; } if (a == null) { a = libresA.Count > 0 ? libresA.Pop() : new AutoVista(t, raiz, hechosA++); a.Tomar(e.Id, e.Modelo); autos[e.Id] = a; } a.Vista = cuadro; a.Dist = d; a.Ocupantes = 0; a.Cuadro(e, dt, luces, noche); break; }
                    case Clase.Objeto: { ObjetoVista o; if (!objetos.TryGetValue(e.Id, out o)) { o = libresO.Count > 0 ? libresO.Pop() : new ObjetoVista(t, raiz, hechosO++); o.Tomar(e.Id, e.Modelo, e.Extra); objetos[e.Id] = o; } o.Vista = cuadro; o.Cuadro(e, dt, luces, d); break; }
                    default: { CuerpoVista c = Cuerpo(p, e); c.Vista = cuadro; c.Dist = e.EsMia ? 0.01f : d; lista.Add(c); break; }
                }
            }
            Barrer();

            // 2. del mas cercano al mas lejano: los primeros se llevan el pelo largo
            for (int i = 1; i < lista.Count; i++) { CuerpoVista x = lista[i]; int k = i - 1; while (k >= 0 && lista[k].Dist > x.Dist) { lista[k + 1] = lista[k]; k--; } lista[k + 1] = x; }
            for (int i = 0; i < lista.Count; i++) UnCuerpo(p, lista[i], i, dt, cam, noche);
            Choferes(dt, noche); Muestras(dt, cam); luces.Repartir();
        }
        CuerpoVista Cuerpo(IPartida p, EntidadVista e)
        {
            CuerpoVista c; if (cuerpos.TryGetValue(e.Id, out c)) { if (c.Clase == e.Clase && c.Modelo == e.Modelo) return c; cuerpos.Remove(e.Id); c.Soltar(); libresC.Push(c); }        // al salir de la disco la sala reparte los números de nuevo
            Tinte prenda = Tinte.De(0xE58A3C); int mio = -1; EntidadVista yo = p.Mia; if (yo != null && yo.Clase == Clase.Monito && yo.Modelo >= 0 && yo.Modelo < p.Fichas.Jugables.Count) { mio = yo.Modelo; prenda = Tinte.Hex(p.Fichas.Jugables[mio].ColorPelaje); }
            c = NuevoCuerpo(); c.Tomar(e.Id, t.Molde(e.Clase, e.Modelo, p.Fichas, prenda, mio)); if (e.Clase == Clase.Npc) c.Curadera = 35f; c.Clase = e.Clase; c.Modelo = e.Modelo; cuerpos[e.Id] = c; return c;
        }
        void Barrer()
        {
            sobran.Clear(); foreach (KeyValuePair<int, CuerpoVista> x in cuerpos) if (x.Value.Vista != cuadro) sobran.Add(x.Key); for (int i = 0; i < sobran.Count; i++) { CuerpoVista c = cuerpos[sobran[i]]; cuerpos.Remove(sobran[i]); c.Soltar(); libresC.Push(c); }
            sobran.Clear(); foreach (KeyValuePair<int, AutoVista> x in autos) if (x.Value.Vista != cuadro) sobran.Add(x.Key); for (int i = 0; i < sobran.Count; i++) { AutoVista a = autos[sobran[i]]; autos.Remove(sobran[i]); SoltarAuto(a); }
            sobran.Clear(); foreach (KeyValuePair<int, ObjetoVista> x in objetos) if (x.Value.Vista != cuadro) sobran.Add(x.Key); for (int i = 0; i < sobran.Count; i++) { ObjetoVista o = objetos[sobran[i]]; objetos.Remove(sobran[i]); o.Soltar(); libresO.Push(o); }
        }

        void UnCuerpo(IPartida p, CuerpoVista c, int puesto, float dt, Vector3 cam, bool noche)
        {
            EntidadVista e = p.Buscar(c.Id); if (e == null) return; bool adentro = e.Pose == Estado.Adentro; if (adentro) { if (c.Visible) c.Mostrar(false); c.Pos = e.Pos.U(); c.Raiz.position = c.Pos; return; } if (!c.Visible) c.Mostrar(true);
            bool monito = e.Clase == Clase.Monito; EntradaAnim x = new EntradaAnim { Vel = e.Vel, Rumbo = e.Rumbo, Pose = e.Pose, TPose = e.TPose, Marcas = e.Marcas, Extra = monito ? (byte)0 : e.Extra, Baile = c.Baile, ConItemD = c.ManoOcupada(0), ConItemI = c.ManoOcupada(1) }; if (e.Es(Marca.Fantasma)) x.Pose = Estado.DePie;
            // en Monito, Extra trae la curadera si la sala la manda (0 = no se sabe)
            if (e.EsMia && p.Yo != null) c.Curadera = p.Yo.Curadera; else if (monito && e.Extra > 0) c.Curadera = Mathf.Min(100f, e.Extra); x.Curadera = c.Curadera; c.Pos = e.Pos.U(); c.Rumbo = e.Rumbo;
            if (monito && x.Pose == Estado.Durmiendo && SuAuto(c.Pos) != null) { x.Pose = Estado.EnAuto; x.Dormido = true; } if (x.Pose == Estado.EnAuto) Sentar(c, ref x); else if (monito && !e.Es(Marca.Fantasma) && (x.Pose == Estado.Cargado || x.Pose == Estado.Durmiendo || x.Pose == Estado.Caido || x.Pose == Estado.Muerto)) Cargar(c, e, ref x); if (x.Pose == Estado.Durmiendo && x.Llevado == 0) x.EnBanca = HayBanca(p, c.Pos); if (e.Es(Marca.Cargando)) x.LadoCarga = c.LadoCarga; Mirar(p, c, e, ref x, dt, cam); c.Ent = x;

            Estorbar(p, c, e, cam);

            // detalle segun cercania, puesto en la fila y calidad
            float d = c.Dist; int antes = c.Nivel; float h = 1.12f; int nivel = d < 13f * (antes == 0 ? h : 1f) ? 0 : d < 34f * (antes >= 0 && antes <= 1 ? h : 1f) ? 1 : 2; if (calidad <= 0 && nivel == 0 && d > 7f) nivel = 1; int capas = 0; bool propio = false;
            if (calidad == 1) { if (puesto < 5 && d < 9f) { capas = 9; propio = puesto < 3; } else if (puesto < 10 && d < 17f) capas = 5; } else if (calidad >= 2) { if (puesto < 7 && d < 11f) { capas = calidad > 2 ? 14 : 12; propio = puesto < 5; } else if (puesto < 16 && d < 22f) capas = 6; }
            if (capas > 0 && nivel == 2) capas = 0; if (nivel == 1 && capas > 7) capas = 7; bool rena = c.Molde.R.Escala > 1.25f; if (rena && d < 45f && nivel == 2) nivel = 1;
            TallerMonitos.Aspecto a = e.Es(Marca.Fantasma) ? TallerMonitos.Aspecto.Fantasma : e.Es(Marca.Invisible) || c.Tapa ? TallerMonitos.Aspecto.Invisible : e.Es(Marca.Mojado) ? TallerMonitos.Aspecto.Mojado : TallerMonitos.Aspecto.Normal; bool sombra = calidad >= 2 ? d < 45f : calidad == 1 ? d < 26f : d < 9f;
            c.Detalle(nivel, capas, propio, a, sombra); bool lejos = d > 20f && !c.EnPantalla; c.Animar(dt, lejos ? 8 : nivel == 2 ? d > 60f ? 4 : 2 : 1); c.MoverPelo(dt);

            // lo que lleva en las manos: lo propio sale de EstadoPropio; lo de los demas, de los eventos Item
            if (c.TItem > 0f) { c.TItem -= dt; if (c.TItem <= 0f) c.ItemMano = ""; } string der = c.ItemMano, izq = c.ItemManoI; if (e.EsMia && p.Yo != null) { string[] it = p.Yo.Items; izq = it.Length > Reglas.ManoIzq ? it[Reglas.ManoIzq] ?? "" : ""; if (c.TItem <= 0f) der = it.Length > Reglas.ManoDer ? it[Reglas.ManoDer] ?? "" : ""; }
            if (e.Es(Marca.Linterna) && der != "linterna_buena") der = "celular"; if (!monito || e.Es(Marca.Cargando) || e.Es(Marca.Fantasma) || x.Pose == Estado.Flop || x.Pose == Estado.Trepando || x.Pose == Estado.Durmiendo || x.Pose == Estado.Muerto || x.Pose == Estado.Caido || x.Pose == Estado.Cargado) { der = ""; izq = ""; } c.EnMano(0, der, d < 28f); c.EnMano(1, izq, d < 28f); float hasta; c.EnCabeza(monito && !e.Es(Marca.Fantasma) && x.Pose != Estado.Adentro && cascos.TryGetValue(c.Id, out hasta) && hasta > Time.time, d < 40f); c.Marcas(x, dt, e.Vida01, d < 48f, e.EsMia); c.Pisar(d < (calidad <= 0 ? 16f : 34f));

            // luces de cuerpo
            if (d < 55f && c.Anim != null)
            {
                bool parado = x.Pose != Estado.Flop && x.Pose != Estado.Caido && x.Pose != Estado.Muerto; if (LucesDeAutoYLinterna && e.Es(Marca.Linterna) && parado) luces.Pedir(c.Hueso[H.ManoD].position + c.Raiz.forward * 0.12f, MarcasVista.Linterna(c, x), new Color(1f, 0.95f, 0.80f), 19f, 52f, 26f, d, e.EsMia ? 5f : 1.3f);
                string id = c.Molde.R.Id; if (id == "rena" && e.Extra != 1 && parado) luces.Pedir(MarcasVista.Nariz(c), c.Raiz.rotation * Quaternion.Euler(12f, 0f, 0f), new Color(1f, 0.10f, 0.10f), 15f, 50f, 34f, d, 3f);
                else if (id == "hartmann") { float g = reloj * 7f; luces.Pedir(c.Cabeza() + Vector3.down * 0.05f, Quaternion.Euler(14f, g * Mathf.Rad2Deg, 0f), new Color(1f, 0.10f, 0.06f), 11f, 95f, 26f, d, 3f); }
                else if (id == "la_ex" || id == "chofer_uber") luces.Pedir(c.Ojos() + c.Raiz.forward * 0.35f - Vector3.up * 0.25f, Quaternion.identity, new Color(0.65f, 0.85f, 1f), 2.6f, 0f, 1.6f, d, 0.5f); else if (id == "influencer") luces.Pedir(c.Cabeza() - c.Raiz.forward * 0.3f, Quaternion.identity, new Color(1f, 0.97f, 0.86f), 7f, 0f, 5f, d, 0.8f);
                else if (id == "velero") luces.Pedir(c.Cabeza(), Quaternion.identity, new Color(1f, 0.60f, 0.24f), 6f, 0f, 2.6f + 0.5f * Mathf.Sin(reloj * 14f), d, 0.8f); else if (id == "meta_ai") luces.Pedir(c.Cabeza(), Quaternion.identity, new Color(0.35f, 0.5f, 1f), 5f, 0f, 2.4f, d, 0.6f);
            }
        }

        /// <summary>El que se para entre la camara y el monito propio no deja ver nada: metido en la camara no se dibuja, y al medio queda transparente.</summary>
        void Estorbar(IPartida p, CuerpoVista c, EntidadVista e, Vector3 cam)
        {
            EntidadVista yo = p.Mia; if (e.EsMia || yo == null || c.Dist > 7f || SistemaCamara.Yo == null || !SistemaCamara.Yo.Siguiendo || e.Pose == Estado.EnAuto) { c.Encima = c.Tapa = false; return; }
            float k = Mathf.Max(1f, c.Molde.R.Escala), alto = c.Molde.R.Alto + 0.35f, ancho = c.Molde.R.Cintura * c.Molde.R.Escala; Vector2 aca = new Vector2(c.Pos.x - cam.x, c.Pos.z - cam.z);
            c.Encima = cam.y > c.Pos.y - 0.4f && cam.y < c.Pos.y + alto + 0.35f && aca.magnitude < ancho + (c.Encima ? 0.62f : 0.5f) * k;
            Vector3 meta = yo.Pos.U() + Vector3.up * 1.2f, d = meta - cam; Vector2 l = new Vector2(d.x, d.z); float t = Vector2.Dot(aca, l) / Mathf.Max(0.01f, l.sqrMagnitude), y = cam.y + d.y * t; c.Tapa = !c.Encima && t > 0.02f && t < 0.82f && y > c.Pos.y - 0.1f && y < c.Pos.y + alto && (aca - l * t).magnitude < ancho + (c.Tapa ? 0.20f : 0.10f) * k;
        }

        /// <summary>La sala lleva a cada pasajero pegado a su puesto: 0,45 m a un lado del auto, 0,4 adelante o 0,6 atras (ModuloUber). -1 si esa posicion no es la de un puesto.</summary>
        static int Puesto(AutoVista a, Vector3 pos, bool conChofer)
        {
            Vector3 l = a.Raiz.InverseTransformPoint(pos); float x = Mathf.Abs(l.x); if (x < 0.25f || x > 0.75f || l.z < -1f || l.z > 0.8f || l.y < -0.2f || l.y > 0.9f) return -1;
            return l.z < -0.1f ? l.x > 0f ? 2 : 3 : l.x > 0f ? 1 : conChofer ? 4 : 0;   // adelante a la izquierda maneja el chofer: a ese pasajero lo corremos al medio de atras
        }
        /// <summary>El auto donde va sentado el que esta en esa posicion, o null.</summary>
        AutoVista SuAuto(Vector3 pos) { foreach (KeyValuePair<int, AutoVista> k in autos) if ((k.Value.Raiz.position - pos).sqrMagnitude < 2.5f && Puesto(k.Value, pos, true) > 0) return k.Value; return null; }
        /// <summary>Va en el auto mas cercano: en el puesto que dice la sala o, si no se sabe, en el primero libre. Si hay personaje de chofer, el volante es de el.</summary>
        void Sentar(CuerpoVista c, ref EntradaAnim x)
        {
            AutoVista m = null; float mejor = 36f; foreach (KeyValuePair<int, AutoVista> k in autos) { float q = (k.Value.Raiz.position - c.Pos).sqrMagnitude; if (q < mejor) { mejor = q; m = k.Value; } } if (m == null) { x.Pose = Estado.Sentado; return; }
            bool npc = c.Id != 0 && c.Molde.R.Id == ModeloChofer(m.Tipo), sinChofer = m.Tipo == (int)TipoAuto.Impreza; int menores = 0, as_ = npc ? 0 : Puesto(m, c.Pos, !sinChofer); if (as_ < 0) for (int i = 0; i < lista.Count; i++) { CuerpoVista o = lista[i]; if (o == c || o.Id > c.Id || o.Molde.R.Id == ModeloChofer(m.Tipo)) continue; EntidadVista e = J.Partida.Buscar(o.Id); if (e != null && e.Pose == Estado.EnAuto && (e.Pos.U() - m.Raiz.position).sqrMagnitude < 36f) menores++; }
            if (as_ < 0) as_ = Mathf.Min(Coches.Puestos - 1, menores + (sinChofer ? 0 : 1)); if (npc) m.Ocupantes |= 1; c.Pos = m.PuntoAsiento(as_); c.Rumbo = m.Raiz.eulerAngles.y * Mathf.Deg2Rad; x.Rumbo = c.Rumbo; x.Chofer = as_ == 0; x.Vel = new V3(0f, 0f, 0f);
        }
        static string ModeloChofer(int tipo) { switch ((TipoAuto)tipo) { case TipoAuto.Uber: return "chofer_uber"; case TipoAuto.Paco: return "pacos"; case TipoAuto.RiveMods: return "rive_mods"; case TipoAuto.Transito: return "acomodador"; default: return ""; } }
        /// <summary>Un auto con ruedas andando y nadie al volante se ve raro: si la sala no manda chofer, se pone uno de adorno.</summary>
        void Choferes(float dt, bool noche)
        {
            foreach (KeyValuePair<int, AutoVista> k in autos)
            {
                AutoVista a = k.Value; bool quiere = a.Dist < 42f && a.Tipo != (int)TipoAuto.Impreza && (a.Ocupantes & 1) == 0 && !ChoferAfuera(a); if (!quiere) { if (a.Chofer != null) { a.Chofer.Soltar(); libresC.Push(a.Chofer); a.Chofer = null; } continue; }
                if (a.Chofer == null) { FichaNpc f = J.Partida.Fichas.Npc(ModeloChofer(a.Tipo)); MoldeCuerpo m = a.Tipo == (int)TipoAuto.Transito || f == null ? t.Molde(Rasgos.Cualquiera(a.Color + 20), 9000000L + a.Color) : t.Molde(Clase.Npc, f.Indice, J.Partida.Fichas, Tinte.De(0xE58A3C), 0); a.Chofer = NuevoCuerpo(); a.Chofer.Tomar(-a.Id, m); }
                CuerpoVista c = a.Chofer; c.Dist = a.Dist; c.Pos = a.PuntoAsiento(0); c.Rumbo = a.Raiz.eulerAngles.y * Mathf.Deg2Rad; c.Ent = new EntradaAnim { Pose = Estado.EnAuto, Rumbo = c.Rumbo, Chofer = true, Curadera = 30f }; c.Pisar(false); c.Detalle(a.Dist < 14f ? 1 : 2, a.Dist < 9f && calidad > 0 ? 5 : 0, false, TallerMonitos.Aspecto.Normal, false); c.Animar(dt, a.Dist < 20f ? 1 : 3);
            }
        }
        /// <summary>El chofer del Uber chocado, los pacos o Rive Mods parados al lado de su auto: no se repiten al volante.</summary>
        bool ChoferAfuera(AutoVista a) { string id = ModeloChofer(a.Tipo); for (int i = 0; i < lista.Count; i++) if (lista[i].Molde.R.Id == id && lista[i].Ent.Pose != Estado.EnAuto && (lista[i].Pos - a.Raiz.position).sqrMagnitude < 400f) return true; return false; }
        /// <summary>Lo llevan: en brazos (Estado.Cargado) o a caballito (dormido, caido o noqueado con uno o dos amigos con la marca Cargando al lado).</summary>
        void Cargar(CuerpoVista c, EntidadVista e, ref EntradaAnim x)
        {
            CuerpoVista p = null, q = null; float dp = 1e9f, dq = 1e9f; Vector3 aca = e.Pos.U(); for (int i = 0; i < lista.Count; i++)
            {
                CuerpoVista o = lista[i]; if (o == c) continue; EntidadVista v = J.Partida.Buscar(o.Id); if (v == null || v.Clase != Clase.Monito || !v.Es(Marca.Cargando)) continue; Vector3 z = v.Pos.U() - aca; z.y = 0f; float d = z.magnitude; if (d > 1.9f) continue; if (d < dp) { q = p; dq = dp; p = o; dp = d; } else if (d < dq) { q = o; dq = d; }
            }
            if (p == null) return; EntidadVista ep = J.Partida.Buscar(p.Id); Vector3 pp = ep.Pos.U(); Rasgos r = p.Molde.R;
            if (x.Pose == Estado.Cargado) { Quaternion g = Ejes.Giro(ep.Rumbo); c.Pos = pp + g * new Vector3(0.02f, (r.YCadera + r.TorsoAlto * 0.62f) * r.Escala, 0.40f * r.Escala); c.Rumbo = ep.Rumbo; p.LadoCarga = 0; }
            else if (q == null || e.Pos.Y - pp.y < 0.5f) { x.Llevado = 1; c.Rumbo = ep.Rumbo; p.LadoCarga = 2; }
            else
            {
                Vector3 pq = J.Partida.Buscar(q.Id).Pos.U(), l = pq - pp; l.y = 0f; if (l.sqrMagnitude < 0.01f) l = Ejes.Giro(ep.Rumbo) * Vector3.right; x.Llevado = 2; c.Pos = (pp + pq) * 0.5f + Vector3.up * 0.92f; c.Rumbo = Mathf.Atan2(l.x, l.z); p.LadoCarga = Lado(ep.Rumbo, l); q.LadoCarga = Lado(J.Partida.Buscar(q.Id).Rumbo, -l);
            }
            x.Rumbo = c.Rumbo; c.Dist = Mathf.Min(c.Dist, p.Dist + 0.01f);
        }
        static int Lado(float rumbo, Vector3 hacia) { return (Quaternion.Inverse(Ejes.Giro(rumbo)) * hacia).x >= 0f ? 1 : -1; }
        static bool HayBanca(IPartida p, Vector3 aca) { IList<V3> b = p.Mundo != null ? p.Mundo.Bancas : null; if (b == null) return false; for (int i = 0; i < b.Count; i++) { float x = b[i].X - aca.x, z = b[i].Z - aca.z; if (x * x + z * z < 1.7f) return true; } return false; }

        /// <summary>El propio mira donde apunta la camara; los demas, a quien habla, a quien los persigue o a lo que persiguen.</summary>
        void Mirar(IPartida p, CuerpoVista c, EntidadVista e, ref EntradaAnim x, float dt, Vector3 cam)
        {
            if (x.Pose == Estado.Muerto || x.Pose == Estado.Durmiendo) return; Vector3 punto;
            if (e.EsMia) { if (J.Camara == null) return; Vector3 f = J.Camara.transform.forward; punto = c.Ojos() + f * 12f; }
            else
            {
                c.TMira -= dt; if (c.TMira <= 0f) { c.TMira = 0.7f + 1.5f * G.Azar(cuadro + c.Id * 13); c.Mira = Interes(p, c, e); } CuerpoVista o; if (c.Mira == 0 || !cuerpos.TryGetValue(c.Mira, out o) || !o.Visible) return; punto = o.Ojos();
            }
            Vector3 d = Quaternion.Inverse(Ejes.Giro(c.Rumbo)) * (punto - c.Ojos()); float plano = Mathf.Sqrt(d.x * d.x + d.z * d.z); if (plano < 0.05f) return; float yaw = Mathf.Atan2(d.x, d.z); if (Mathf.Abs(yaw) > 2.1f) { if (e.EsMia) yaw = Mathf.Sign(yaw) * 1.1f * Mathf.Clamp01((Mathf.PI - Mathf.Abs(yaw)) / 0.9f); else return; } x.MiraX = Mathf.Clamp(yaw, -1.3f, 1.3f); x.MiraY = Mathf.Clamp(Mathf.Atan2(d.y, plano), -0.7f, 0.7f); x.Mirando = true;
        }
        int Interes(IPartida p, CuerpoVista c, EntidadVista e)
        {
            int mejor = 0; float nota = 0f; bool npc = e.Clase == Clase.Npc; for (int i = 0; i < lista.Count; i++)
            {
                CuerpoVista o = lista[i]; if (o == c || !o.Visible) continue; EntidadVista q = p.Buscar(o.Id); if (q == null) continue; float d = Vector3.Distance(q.Pos.U(), e.Pos.U()); if (d > 16f) continue; float s = 1.2f / (1f + d); bool persigue = q.Es(Marca.Persiguiendo); if (npc && e.Es(Marca.Persiguiendo)) s *= q.Clase == Clase.Monito ? 4f : 0.1f; else if (!npc && persigue) s *= 5f; if (o.Anim != null && o.Anim.Habla) s *= 3f; if (q.Pose == Estado.Bailando || q.Pose == Estado.Flop) s *= 1.8f; if (s > nota) { nota = s; mejor = o.Id; }
            }
            return nota > 0.16f ? mejor : 0;
        }

        // ---------- eventos ----------
        CuerpoVista De(int id) { CuerpoVista c; return id != 0 && cuerpos.TryGetValue(id, out c) && c.Anim != null ? c : null; }
        static bool Es(string item, string cuales) { return cuales.IndexOf("|" + item + "|", StringComparison.Ordinal) >= 0; }
        public override void AlEvento(in Evento e)
        {
            CuerpoVista c; switch (e.Tipo)
            {
                case TipoEvento.Decir: c = De(e.A); if (c != null) c.Anim.Decir(e.Txt); break;
                case TipoEvento.Chat: if (J.Partida.Run != null) foreach (JugadorRun j in J.Partida.Run.Jugadores) if (j.Slot == e.A) { c = De(j.MonitoId); if (c != null) c.Anim.Decir(e.Txt); break; } break;
                case TipoEvento.Golpe: c = De(e.A); if (c != null) c.Anim.Hacer(c.Molde.R.Id == "rena" ? Gesto.Pisoton : c.Molde.R.Id == "vieja_en_bata" ? Gesto.Lanzar : Gesto.Empujar); c = De(e.B); if (c != null) { Vector3 d = Quaternion.Inverse(c.Raiz.rotation) * (c.Raiz.position - e.Pos.U()); d.y = 0f; d = d.sqrMagnitude > 0.01f ? d.normalized : Vector3.back; c.Anim.Sacudir(d.x, d.z); } break;
                case TipoEvento.Dano: c = De(e.A); if (c != null && e.N >= 2f) c.Anim.Hacer(Gesto.Dolor); break;
                case TipoEvento.Curar: c = De(e.A); if (c != null) c.Anim.Sacudir(0f, 0f); break;
                case TipoEvento.Poder: c = De(e.A); if (c != null) c.Anim.Hacer(Gesto.Poder); break;
                case TipoEvento.Baile: c = De(e.A); if (c != null) c.Baile = (int)e.N; break;
                case TipoEvento.Revivido: c = De(e.A); if (c != null) c.Anim.Hacer(Gesto.Bostezar, 1.1f); break;
                case TipoEvento.Jefa: c = De(e.A); if (c != null && e.N > 0f) c.Anim.Hacer(Gesto.Gritar); break;
                case TipoEvento.Item: Item(e); break;
                case TipoEvento.Efecto: if (e.Txt == "casco_cono") { if (e.N > 0f) cascos[e.A] = Time.time + 4.5f; else cascos.Remove(e.A); } break;
                case TipoEvento.Dormido: c = De(e.A); if (c != null && e.N < 2f) c.Anim.Hacer(Gesto.Bostezar, 1.2f); break;
                case TipoEvento.Peste: c = De(e.A); if (c != null && e.N > 0f) c.Anim.Hacer(Gesto.Asustar); break;
                case TipoEvento.Mini: c = J.Partida.Mia != null ? De(J.Partida.Mia.Id) : null; if (c != null) c.Anim.Hacer(Gesto.Usar, 0.8f); break;
                case TipoEvento.Sonido: Gesto g = e.Txt == "tropiezo" ? Gesto.Tropezar : e.Txt == "risa" ? Gesto.Reir : e.Txt == "grito" ? Gesto.Gritar : e.Txt == "tomar" ? Gesto.Tomar : e.Txt == "comer" ? Gesto.Comer : Gesto.Nada; if (e.Txt == "vomito") { c = Cerca(e.Pos.U(), 1.8f); if (c != null && c.Anim != null) c.Anim.Wajear(); } if (g != Gesto.Nada) { c = Cerca(e.Pos.U(), 1.3f); if (c != null && c.Anim != null && c.Anim.GestoActual == Gesto.Nada) c.Anim.Hacer(g); } break;
            }
        }
        CuerpoVista Cerca(Vector3 p, float r) { CuerpoVista m = null; float mejor = r * r; foreach (KeyValuePair<int, CuerpoVista> k in cuerpos) { float d = (k.Value.Pos - p).sqrMagnitude; if (d < mejor) { mejor = d; m = k.Value; } } return m; }
        void Item(in Evento e)
        {
            CuerpoVista c = De(e.A); if (c == null) return; int n = (int)e.N; string k = Utiles.Clave(e.Txt);
            bool chica = Cosas.Cabe(e.Txt); if (n == 1) { c.Anim.Hacer(Gesto.Recoger); if (!chica) { if (c.ItemMano != "" && c.TItem <= 0f) c.ItemManoI = c.ItemMano; c.ItemMano = e.Txt; c.TItem = 0f; } }
            else if (n == 2) { Gesto g = Es(k, "|completo|hamburguesa|papas|helado|pan_con_queso|donuts|snack|calamar|antibiotico|piscina_cheddar|curita|") ? Gesto.Comer : Es(k, "|agua|bebida|cafe|piscola|chela|monster|aceite|ron|suero|") ? Gesto.Tomar : Es(k, "|petardo|hielo|taco|chancla|pelota|aerosol|") ? Gesto.Lanzar : Gesto.Usar; c.Anim.Hacer(g); if (c.ItemManoI == e.Txt) c.ItemManoI = ""; c.ItemMano = e.Txt; c.TItem = g == Gesto.Lanzar ? 0.2f : g == Gesto.Usar ? 0.9f : 1.6f; }
            else { if (n == 3 && c.Ent.Pose == Estado.DePie) c.Anim.Hacer(Gesto.Lanzar); if (c.ItemManoI == e.Txt) c.ItemManoI = ""; else if (c.ItemMano == e.Txt) { c.ItemMano = ""; c.TItem = 0f; } }
        }

        void Muestras(float dt, Vector3 cam) { for (int i = muestras.Count - 1; i >= 0; i--) if (!muestras[i].Cuadro(dt, calidad)) muestras.RemoveAt(i); }
    }

    /// <summary>Muñeco de vitrina. Mover o girar su Raiz no molesta a la animacion.</summary>
    public sealed class Muestra
    {
        readonly SistemaMonitos s; readonly CuerpoVista c; bool vivo = true; Estado pose = Estado.DePie; public bool PeloCompleto = true;
        internal Muestra(SistemaMonitos sis, CuerpoVista cuerpo) { s = sis; c = cuerpo; }
        /// <summary>Posicion y giro locales respecto al padre.</summary>
        public Vector3 Posicion; public float Giro;
        public Transform Raiz { get { return c.Raiz; } }
        public Vector3 Cabeza { get { return c.Cabeza(); } }
        public Estado Pose { get { return pose; } set { pose = value; } }
        public void Decir(string txt) { if (c.Anim != null) c.Anim.Decir(txt); }
        public void Bailar(int cual) { c.Baile = cual; pose = Estado.Bailando; }
        /// <summary>"saludar", "poder", "reir", "gritar", "asustar", "empujar", "bostezar".</summary>
        public void Gesto(string cual) { if (c.Anim == null) return; Puro.Gesto g; if (Enum.TryParse(cual, true, out g)) c.Anim.Hacer(g); }
        public void Quitar() { if (!vivo) return; vivo = false; s.Devolver(this, c); }
        internal bool Cuadro(float dt, int calidad)
        {
            if (c.Raiz == null) { vivo = false; return false; } c.Pos = c.Raiz.position; c.Ent = new EntradaAnim { Pose = pose, Curadera = 45f, Baile = c.Baile }; int capas = calidad <= 0 || !PeloCompleto ? 0 : calidad == 1 ? 9 : 12; c.Detalle(0, capas, false, TallerMonitos.Aspecto.Normal, true); c.Animar(dt, 1); c.Pisar(true); c.Raiz.localPosition = Posicion; c.Raiz.localRotation = Quaternion.Euler(0f, Giro, 0f); return true;
        }
    }
}
