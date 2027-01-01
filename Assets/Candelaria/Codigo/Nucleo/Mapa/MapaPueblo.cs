using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>El pueblo de verdad, leído de mapa.json. Junta choques, terreno y rutas detrás de IMundo. Cada máquina tiene el suyo; lo único que cambia en la run son las rejas y los puentes cortados.</summary>
    public sealed class MapaPueblo : IMundo
    {
        const Rasgo Duro = Rasgo.Pisable | Rasgo.Rodear, Trepa = Duro | Rasgo.Trepable;
        public MapaDatos Datos { get; private set; }
        readonly Terreno terreno; readonly Choques choques; readonly Navegacion nav; readonly Rutas rutas;
        readonly List<V3> bancas = new List<V3>(); readonly bool[] abierta, cortado; readonly Dictionary<int, short> celdaReja = new Dictionary<int, short>();
        readonly List<V2> muestra = new List<V2>(); readonly List<V2> cerroMin = new List<V2>(), cerroMax = new List<V2>(); readonly V2 min, max;

        public static MapaPueblo Leer(string json) { return new MapaPueblo(MapaDatos.Leer(json)) { Huella = Protocolo.DeTexto(json) }; }
        public int Huella { get; private set; }

        public MapaPueblo(MapaDatos d)
        {
            Datos = d; min = d.Min + new V2(1f, 1f); max = d.Max - new V2(1f, 1f); int cortables = 0; while (cortables < d.Puentes.Count && d.Puentes[cortables].SeCorta) cortables++;
            abierta = new bool[d.Casas.Count]; cortado = new bool[cortables]; choques = new Choques(d.Min, d.Max); nav = new Navegacion(d.Min, d.Max, choques) { Cerrada = c => false };
            foreach (CerroMapa c in d.Cerros) { V2 a, b; Terreno.Caja(c.Contorno, out a, out b); cerroMin.Add(a); cerroMax.Add(b); }
            PintarSuelo(); Solidos(); Lugar ini = BuscarLugar("candelaria"); V2 semilla = ini != null ? ini.Acceso : d.Calles.Count > 0 ? d.Calles[0].Puntos[0] : (min + max) * 0.5f; nav.Conectar(semilla);
            PonerRampas(); nav.Conectar(semilla); nav.Cercar(d.Sectores, semilla); rutas = new Rutas(d, nav, cortado); rutas.BorrarCiegas(); nav.PrepararSalidas();
            terreno = new Terreno(d); choques.T = terreno; choques.Cerrar(abierta.Length + cortables); for (int i = 0; i < cortables; i++) choques.Llaves[abierta.Length + i] = false;
            nav.Cerrada = RejaCerrada;
            foreach (BancaMapa b in d.Bancas) bancas.Add(b.Pos.Con(terreno.Altura(b.Pos.X, b.Pos.Z)));
            foreach (CalleMapa c in d.Calles) for (int i = 0; i + 1 < c.Puntos.Count; i++) { V2 v = c.Puntos[i + 1] - c.Puntos[i]; for (float s = 4f; s < v.Largo; s += 9f) { V2 p = c.Puntos[i] + v.Normal * s; if (nav.Sirve(nav.Celda(p))) muestra.Add(p); } }
        }

        // ---------- armado ----------
        void PintarSuelo()
        {
            const int clase = 7 << 4; MapaDatos d = Datos;
            foreach (AguaMapa a in d.Aguas)
            {
                if (a.Tipo == TipoAgua.Laguna) { nav.Poligono(a.Contorno, 0, Navegacion.Barrera); continue; }
                nav.Linea(a.Puntos, a.Ancho * 0.5f + 0.25f, 0, Navegacion.Barrera); if (a.Tipo == TipoAgua.Canal) nav.Linea(a.Puntos, a.Ancho * 0.5f - 1f, clase | Navegacion.Barrera, Navegacion.Canal << 4);
            }
            foreach (AguaMapa a in d.Aguas) if (a.Tipo == TipoAgua.Rio) nav.Linea(a.Puntos, a.Ancho * 0.5f + 0.25f, clase, Navegacion.Barrera);     // la desembocadura del canal es río
            foreach (CerroMapa c in d.Cerros) nav.Poligono(c.Contorno, clase, Navegacion.Cerro << 4);
            foreach (EstacionamientoMapa e in d.Estacionamientos) nav.Caja(e.Pos, e.Rot, e.Tam.X * 0.5f, e.Tam.Z * 0.5f, clase, Navegacion.Patio << 4);
            foreach (CalleMapa c in d.Calles) if (c.Vereda > 0f) nav.Linea(c.Puntos, c.Medio + c.Vereda, clase, Navegacion.Vereda << 4);
            foreach (RotondaMapa r in d.Rotondas) { nav.Disco(r.Pos, r.Radio + 3f, clase, Navegacion.Vereda << 4); nav.Disco(r.Pos, r.Radio, clase, Navegacion.Calzada << 4); }
            foreach (CalleMapa c in d.Calles) nav.Linea(c.Puntos, c.Medio, clase, (c.Rodada ? Navegacion.Calzada : Navegacion.Paso) << 4);
            foreach (PuenteMapa p in d.Puentes) nav.Caja(p.Pos, p.Rot, p.Ancho * 0.5f, p.Largo * 0.5f, Navegacion.Barrera, 0);
            V2 m = (d.Min + d.Max) * 0.5f, t = (d.Max - d.Min) * 0.5f; const float orilla = 1.6f;     // el borde del mundo
            for (int i = -1; i <= 1; i += 2) { nav.Caja(m + new V2(i * t.X, 0f), 0f, orilla, t.Z, 0, Navegacion.Barrera); nav.Caja(m + new V2(0f, i * t.Z), 0f, t.X, orilla, 0, Navegacion.Barrera); }
        }
        void Solidos()
        {
            MapaDatos d = Datos;
            foreach (EdificioMapa e in d.Edificios) Obra(e.Pos, e.Tam, e.Rot, 0f, e.Alto, Duro);
            foreach (CasaAmigo c in d.Casas) if (!c.Afuera) Obra(c.Pos, c.Tam, c.Rot, 0f, c.Alto, Duro);
            foreach (SectorMapa s in d.Sectores) foreach (CasetaMapa k in s.Casetas) if (k.TamGarita.X > 0f) Obra(k.Garita, k.TamGarita, k.RotGarita, 0f, k.AltoGarita, Duro);
            foreach (BloqueMapa b in d.Bloques)
            {
                Rasgo r = b.Base > Reglas.Alto ? Rasgo.Pisable : b.Alto <= Reglas.TreparMax ? Trepa : Duro; if (b.Parte == "pilar") r |= Rasgo.Transparente;
                if (b.Redondo) Poner(Solido.Redondo(b.Pos, b.Tam.X * 0.5f, -3f, b.Alto, r)); else Obra(b.Pos, b.Tam, b.Rot, b.Base, b.Alto, r);
            }
            foreach (MuroMapa m in d.Muros)
            {
                Rasgo r = Trepa | (m.Tipo == "reja" ? Rasgo.Transparente : 0); float g = m.Grosor * 0.5f; int n = m.Puntos.Count; bool cerrado = n > 2 && V2.Dist2(m.Puntos[0], m.Puntos[n - 1]) < 0.01f;
                for (int i = 0; i + 1 < n; i++) { V2 a = m.Puntos[i], b = m.Puntos[i + 1], u = (b - a).Normal; if (i > 0 || cerrado) a = a - u * g; if (i + 2 < n || cerrado) b = b + u * g; Poner(Solido.Muro(a, b, m.Grosor, -3f, m.Alto, r)); }
            }
            foreach (ArbolMapa a in d.Arboles)
            {
                float y = AltoCerro(a.Pos);
                if (a.Tipo == "arbusto") Poner(Solido.Redondo(a.Pos, a.Radio * 0.7f, y - 1f, y + Math.Min(1.5f, a.Alto * 0.5f), Rasgo.SoloVista)); else Poner(Solido.Redondo(a.Pos, a.Tronco, y - 3f, y + a.Alto, Rasgo.Transparente | Rasgo.Rodear));
            }
            foreach (AutoMapa a in d.Autos) Obra(a.Pos, a.Tam, a.Rot, 0f, a.Alto, Trepa);
            foreach (BancaMapa b in d.Bancas) { float y = AltoCerro(b.Pos); Poner(Solido.Caja(b.Pos, b.Rot, 0.9f, 0.28f, y - 1f, y + 0.45f, Rasgo.Pisable)); }
            foreach (ObjetoMapa o in d.Objetos) switch (o.Tipo)
                {
                    case "poste": case "semaforo": Poner(Solido.Redondo(o.Pos, 0.13f, -1f, 6f, Rasgo.Transparente | Rasgo.Rodear)); break;
                    case "basurero": Poner(Solido.Redondo(o.Pos, 0.32f, -1f, 1f, Trepa)); break;
                    case "contenedor": Obra(o.Pos, new V2(1.1f, 1.9f), o.Rot, 0f, 1.35f, Trepa); break;
                    case "grifo": Poner(Solido.Redondo(o.Pos, 0.17f, -1f, 0.8f, Trepa)); break;
                    case "macetero": Obra(o.Pos, new V2(1.7f, 0.75f), o.Rot, 0f, 0.75f, Trepa); break;
                    case "caja_luz": Obra(o.Pos, new V2(0.8f, 0.4f), o.Rot, 0f, 1.3f, Trepa); break;
                    case "quiosco": Obra(o.Pos, new V2(2.4f, 1.6f), o.Rot, 0f, 2.35f, Duro); break;
                    case "paradero": Obra(MapaDatos.Junto(o.Pos, o.Rot, 0f, -0.72f), new V2(4f, 0.12f), o.Rot, 0f, 2.4f, Duro | Rasgo.Transparente); Obra(MapaDatos.Junto(o.Pos, o.Rot, 1.95f, -0.1f), new V2(0.12f, 1.0f), o.Rot, 0f, 2.2f, Duro | Rasgo.Transparente); break;
                    case "cajas": Obra(o.Pos, new V2(1.1f, 0.8f), o.Rot, 0f, 0.85f, Trepa); break;
                    case "cartel": for (int s = -1; s <= 1; s += 2) Poner(Solido.Redondo(MapaDatos.Junto(o.Pos, o.Rot, s * 2.2f, 0f), 0.16f, -1f, 5.6f, Rasgo.Transparente | Rasgo.Rodear)); break;
                }
            for (int i = 0; i < d.Casas.Count; i++) { CasaAmigo c = d.Casas[i]; if (!c.Afuera) Llave(Solido.Caja(MapaDatos.Junto(c.Reja, c.RumboReja, 0f, -0.15f), c.RumboReja, 1.7f, 0.08f, -3f, 2.2f, Trepa | Rasgo.Transparente, i)); }
            for (int i = 0; i < d.Puentes.Count; i++)
            {
                PuenteMapa p = d.Puentes[i]; Solido t = Solido.Caja(p.Pos, p.Rot, p.Ancho * 0.5f, p.Largo * 0.5f, -p.Grosor, 0f, Rasgo.Pisable | Rasgo.Tablero); t.Lomo = p.Lomo; Poner(t);
                const int trozos = 7; float l = p.LargoBaranda / trozos;
                for (int k = 0; k < trozos; k++) { float z = (k + 0.5f - trozos * 0.5f) * l; for (int s = -1; s <= 1; s += 2) Poner(Solido.Caja(MapaDatos.Junto(p.Pos, p.Rot, s * (p.Ancho * 0.5f - 0.08f), z), p.Rot, 0.08f, l * 0.5f, -p.Grosor, p.Altura(z) + p.Baranda, Trepa | Rasgo.Transparente)); }
                if (i < cortado.Length) for (int s = -1; s <= 1; s += 2) Llave(Solido.Caja(MapaDatos.Junto(p.Pos, p.Rot, 0f, s * (p.Largo * 0.5f - 0.7f)), p.Rot, p.Ancho * 0.5f, 0.15f, -p.Grosor, 2.2f, Trepa | Rasgo.Transparente, abierta.Length + i));
            }
        }
        void Obra(V2 p, V2 tam, float rot, float b, float alto, Rasgo r) { Poner(Solido.Caja(p, rot, tam.X * 0.5f, tam.Z * 0.5f, b > 0f ? b : -3f, alto, r)); }
        void Poner(Solido s)
        {
            choques.Agregar(s); if (!s.Es(Rasgo.Rodear)) return;
            if (s.Es(Rasgo.Circulo)) nav.Disco(new V2(s.X, s.Z), s.Mx + Navegacion.Holgura, 0, Navegacion.Dura); else nav.Caja(new V2(s.X, s.Z), (float)Math.Atan2(s.Sen, s.Cos), s.Mx + Navegacion.Holgura, s.Mz + Navegacion.Holgura, 0, Navegacion.Dura);
        }
        /// <summary>Algo que se abre y se cierra: marca sus celdas para preguntar por él recién al buscar camino.</summary>
        void Llave(Solido s)
        {
            choques.Agregar(s); float r = (float)Math.Atan2(s.Sen, s.Cos), mx = s.Mx, mz = s.Mz + Navegacion.Holgura; nav.Caja(new V2(s.X, s.Z), r, mx, mz, 0, Navegacion.Reja);
            for (float a = -mx; a <= mx; a += 0.2f) for (float b = -mz; b <= mz; b += 0.2f) celdaReja[nav.Celda(MapaDatos.Junto(new V2(s.X, s.Z), r, a, b))] = s.Llave;
        }
        bool RejaCerrada(int celda) { short k; return celdaReja.TryGetValue(celda, out k) && choques.Llaves[k]; }
        float AltoCerro(V2 p)
        {
            float y = 0f; for (int i = 0; i < cerroMin.Count; i++) if (p.X >= cerroMin[i].X && p.X <= cerroMax[i].X && p.Z >= cerroMin[i].Z && p.Z <= cerroMax[i].Z) y = Math.Max(y, Datos.Cerros[i].Altura(Terreno.AlBorde(Datos.Cerros[i].Contorno, p.X, p.Z)));
            return y;
        }

        /// <summary>Rampas del canal: alternando orillas, una cada 36 m, y al menos una entre puente y puente. Solo donde arriba hay salida a la calle.</summary>
        void PonerRampas()
        {
            Datos.Rampas.Clear();
            foreach (AguaMapa a in Datos.Aguas)
            {
                if (a.Tipo != TipoAgua.Canal) continue; float falta = 0f; int lado = 1;
                for (int i = 0; i + 1 < a.Puntos.Count; i++)
                {
                    V2 v = a.Puntos[i + 1] - a.Puntos[i], u = v.Normal; float l = v.Largo;
                    for (float s = 0f; s < l; s += 1f, falta -= 1f)
                    {
                        V2 c = a.Puntos[i] + u * s; if (Navegacion.Clase(nav.C[nav.Celda(c)]) != Navegacion.Canal) { falta = 0f; continue; }     // bajo un puente: el próximo trecho parte de nuevo
                        if (falta > 0f) continue;
                        for (int k = 0; k < 2; k++) if (Cabe(c, u.Derecha * (k == 0 ? lado : -lado), a))
                            {
                                V2 n = u.Derecha * (k == 0 ? lado : -lado); RampaMapa r = new RampaMapa { Pos = c + n * (a.Ancho * 0.5f), Rumbo = Mate.Rumbo(-n), Hondo = a.Hondo }; Datos.Rampas.Add(r); Rampa(r); falta = 36f; lado = k == 0 ? -lado : lado; break;
                            }
                    }
                }
            }
        }
        /// <summary>El corte de la rampa cabe entero en el canal y arriba hay por dónde salir.</summary>
        bool Cabe(V2 c, V2 n, AguaMapa a)
        {
            V2 t = n.Derecha; float m = a.Ancho * 0.5f; bool dentro = c.X > min.X + 4f && c.X < max.X - 4f && c.Z > min.Z + 4f && c.Z < max.Z - 4f; if (!dentro) return false;
            for (float v = -4.5f; v <= 4.5f; v += 0.5f) { for (float s = m - 6.4f; s < m - 1.2f; s += 0.5f) if (Navegacion.Clase(nav.C[nav.Celda(c + n * s + t * v)]) != Navegacion.Canal) return false; if (Math.Abs(v) <= 1.5f) for (float s = m + 0.5f; s <= m + 1.2f; s += 0.35f) if (!nav.Sirve(nav.Celda(c + n * s + t * v))) return false; }
            return true;
        }
        void Rampa(RampaMapa r)
        {
            V2 f = Mate.Dir(r.Rumbo); const int trozos = 9; float l = r.Largo / trozos;
            for (int k = 0; k < trozos; k++) choques.Agregar(Solido.Caja(r.Pos + f * ((k + 0.5f) * l), r.Rumbo, r.Ancho * 0.5f, l * 0.5f, -r.Hondo - 2f, -r.Hondo * (k + 1f) / trozos, 0));
            nav.Caja(r.Pos + f * (r.Largo * 0.5f + 0.2f), r.Rumbo, r.Ancho * 0.5f + 0.65f, r.Largo * 0.5f + 0.2f, 0, Navegacion.Dura);     // los costados no se suben: hay que entrar de frente
            nav.Caja(r.Pos + f * (r.Largo * 0.5f - 0.1f), r.Rumbo, r.Ancho * 0.5f - 0.35f, r.Largo * 0.5f + 0.6f, Navegacion.NoPasa | 7 << 4, Navegacion.Canal << 4);
        }

        // ---------- IMundo ----------
        public IList<Lugar> Lugares { get { return Datos.Lugares; } }
        public IList<CasaAmigo> Casas { get { return Datos.Casas; } }
        public IList<V3> Bancas { get { return bancas; } }
        public V2 Min { get { return Datos.Min; } }
        public V2 Max { get { return Datos.Max; } }
        public Lugar BuscarLugar(string id) { foreach (Lugar l in Datos.Lugares) if (l.Id == id) return l; return null; }
        /// <summary>Por apodo o por id de ficha, sin importar mayúsculas.</summary>
        public CasaAmigo BuscarCasa(string apodo) { foreach (CasaAmigo c in Datos.Casas) if (string.Equals(c.Apodo, apodo, StringComparison.OrdinalIgnoreCase) || c.Id == apodo) return c; foreach (CasaAmigo c in Datos.Casas) if (c.EsDe(apodo)) return c; return null; }

        /// <summary>Altura del suelo sin puentes ni cosas encima. Sirve para hacer la malla de cerros, canal, rampas y río.</summary>
        public float AlturaTerreno(float x, float z) { return terreno.Altura(x, z); }
        public float Suelo(float x, float z, float y)
        {
            Suelito s; terreno.Mirar(x, z, out s); bool tablero; float p = choques.Piso(x, z, y + Reglas.Escalon, out tablero); if (tablero) p += s.Calle; return Math.Max(s.Alto, p);
        }
        public V3 Mover(V3 pos, V3 delta, float radio, float alto, out Choque c)
        {
            V3 p = choques.Mover(pos, delta, radio, alto, out c); Barrera(pos, ref p, radio, alto, ref c); float x = Mate.Limitar(p.X, min.X, max.X), z = Mate.Limitar(p.Z, min.Z, max.Z);
            if (x != p.X || z != p.Z) { if (!c.Muro) { c.Muro = true; c.Tope = 1000f; c.Trepable = false; c.Normal = new V2(x - p.X, z - p.Z).Normal; } p.X = x; p.Z = z; }
            return p;
        }
        /// <summary>De afuera hacia adentro de un sector no se pasa a pie: se resbala por el borde. Salir sí se puede.</summary>
        void Barrera(V3 de, ref V3 p, float radio, float alto, ref Choque c)
        {
            foreach (SectorMapa s in Datos.Sectores)
            {
                if (!s.Dentro(p.X, p.Z) || s.Dentro(de.X, de.Z)) continue; V2 b = s.Borde(p.XZ), n = (b - p.XZ).Normal, q = b + n * 0.01f;
                if (choques.Hundido(q.X, q.Z, p.Y, radio, alto) > choques.Hundido(de.X, de.Z, de.Y, radio, alto) + 0.01f) q = de.XZ; p.X = q.X; p.Z = q.Z; c.Muro = true; c.Tope = 1000f; c.Trepable = false; c.Normal = n;
            }
        }
        public bool SoloAuto(float x, float z) { return EnSector(new V2(x, z)) != null; }
        SectorMapa EnSector(V2 p) { foreach (SectorMapa s in Datos.Sectores) if (s.Dentro(p.X, p.Z)) return s; return null; }
        public bool Libre(V3 p, float radio, float alto) { return p.X >= min.X && p.X <= max.X && p.Z >= min.Z && p.Z <= max.Z && choques.Hundido(p.X, p.Z, p.Y, radio, alto) <= 0.005f && Suelo(p.X, p.Z, p.Y) <= p.Y + Reglas.Escalon; }
        public bool Ve(V3 a, V3 b) { return choques.Ve(a, b) && VeTerreno(a, b); }
        /// <summary>El borde del canal y los cerros también tapan.</summary>
        bool VeTerreno(V3 a, V3 b)
        {
            bool mira = a.Y < -0.3f || b.Y < -0.3f;
            for (int i = 0; i < cerroMin.Count && !mira; i++) mira = Math.Max(a.X, b.X) > cerroMin[i].X && Math.Min(a.X, b.X) < cerroMax[i].X && Math.Max(a.Z, b.Z) > cerroMin[i].Z && Math.Min(a.Z, b.Z) < cerroMax[i].Z;
            if (!mira) return true; V3 d = b - a; int n = (int)(d.XZ.Largo / 1.2f) + 1;
            for (int i = 1; i < n; i++) { V3 p = a + d * ((float)i / n); if (terreno.Altura(p.X, p.Z) > p.Y + 0.05f) return false; }
            return true;
        }
        /// <summary>Casa con la reja cerrada en cuyo lote cae el punto, o -1.</summary>
        int Encerrado(V2 p)
        {
            for (int i = 0; i < abierta.Length; i++) { LoteMapa l = Datos.Casas[i].Lote; if (abierta[i] || l == null) continue; V2 v = p - l.Pos, f = Mate.Dir(l.Rot); if (Math.Abs(V2.Punto(v, f)) < l.Tam.Z * 0.5f - 0.1f && Math.Abs(V2.Punto(v, f.Derecha)) < l.Tam.X * 0.5f) return i; }
            return -1;
        }
        /// <summary>Con una reja cerrada de por medio devuelve false y deja la ruta hasta esa reja, por el lado en que uno está.</summary>
        public bool Ruta(V2 de, V2 a, List<V2> puntos, ModoRuta modo)
        {
            SectorMapa sd = EnSector(de), sa = EnSector(a); nav.Abierto = sd; try
            {
                if (sa != null && sa != sd)       // a pata no se entra: hasta la caseta más cercana
                { V2 p = sa.Borde(de); float md = 1e9f; foreach (CasetaMapa k in sa.Casetas) { float x = V2.Dist2(k.Pos, de); if (x < md) { md = x; p = k.Pos + Mate.Dir(k.Rumbo) * 1.5f; } } rutas.APie(de, p, puntos, modo); return false; }
                int dd = Encerrado(de); for (int i = 0; i < abierta.Length; i++) { CasaAmigo x = Datos.Casas[i]; if (!abierta[i] && !x.Afuera && V2.Dist2(a, x.Reja) < 0.8f) a = MapaDatos.Junto(x.Reja, x.RumboReja, 0f, dd == i ? -0.7f : 0.7f); }      // el medio del portón cerrado: se queda de su lado
                int da = Encerrado(a); if (dd == da) return rutas.APie(de, a, puntos, modo);
                CasaAmigo c = Datos.Casas[dd >= 0 ? dd : da]; rutas.APie(de, dd >= 0 ? MapaDatos.Junto(c.Reja, c.RumboReja, 0f, -1f) : c.Acceso, puntos, modo); return false;
            }
            finally { nav.Abierto = null; }
        }
        /// <summary>El punto mismo si sirve, o el más cercano desde donde se llega a todo el pueblo. Un patio con la reja cerrada no cuenta: devuelve la vereda de afuera.</summary>
        public V2 Caminable(V2 p) { nav.Abierto = EnSector(p); V2 r = Bueno(p); nav.Abierto = null; return r; }
        V2 Bueno(V2 p)
        {
            int casa = Encerrado(p); if (casa >= 0) p = Datos.Casas[casa].Acceso;
            int c = nav.Celda(p); if (nav.Sirve(c)) return p.X > min.X && p.X < max.X && p.Z > min.Z && p.Z < max.Z && choques.Hundido(p.X, p.Z, Math.Max(0f, terreno.Altura(p.X, p.Z)), Reglas.Radio, Reglas.Alto) <= 0f ? p : nav.Centro(c);
            c = nav.Cercana(p, 90f); return c >= 0 ? nav.Centro(c) : muestra.Count > 0 ? muestra[0] : p;
        }
        public V2 PuntoCalle(Azar az, V2 centro, float min, float max)
        {
            for (int i = 0; i < 30; i++) { V2 p = centro + Mate.Dir(az.Entre(0f, Mate.DosPI)) * (float)Math.Sqrt(az.Entre(min * min, max * max)); if (p.X < this.min.X || p.X > this.max.X || p.Z < this.min.Z || p.Z > this.max.Z) continue; int c = nav.Celda(p); if (nav.Sirve(c) && Navegacion.EsCalle(nav.C[c])) return nav.Centro(c); }
            int hay = 0; V2 r = new V2(0, 0); float cerca = 1e18f, medio = (min + max) * 0.5f; bool justo = false;      // zona rara: una muestra de calle dentro del anillo, o la más parecida
            foreach (V2 p in muestra) { float l = V2.Dist(p, centro); if (l >= min && l <= max) { if (az.Entre(0, ++hay) == 0) r = p; justo = true; } else if (!justo && Math.Abs(l - medio) < cerca) { cerca = Math.Abs(l - medio); r = p; } }
            return muestra.Count > 0 ? r : Caminable(centro);
        }
        public V2 PuntoAuto(V2 p, out float rumbo) { return rutas.PuntoAuto(p, out rumbo); }
        public bool RutaAuto(V2 de, V2 a, List<V2> puntos) { return rutas.EnAuto(de, a, puntos); }
        public TipoSuelo Tipo(float x, float z)
        {
            Suelito s; terreno.Mirar(x, z, out s); bool tablero; float p = choques.Piso(x, z, 1000f, out tablero); return tablero ? s.TipoCalle : p > s.Alto + 0.6f ? TipoSuelo.Techo : s.Tipo;
        }
        public bool EnRio(float x, float z) { Suelito s; terreno.Mirar(x, z, out s); return s.Rio; }
        public void AbrirReja(int casa, bool si) { if (casa < 0 || casa >= abierta.Length || abierta[casa] == si) return; abierta[casa] = si; choques.Llaves[casa] = !si; rutas.Olvidar(); }
        public bool RejaAbierta(int casa) { return casa >= 0 && casa < abierta.Length && abierta[casa]; }
        /// <summary>Le pone vallas trepables en las dos puntas y lo saca de las rutas.</summary>
        public void CortarPuente(int i, bool si) { if (i < 0 || i >= cortado.Length || cortado[i] == si) return; cortado[i] = si; choques.Llaves[abierta.Length + i] = si; rutas.Olvidar(); }
        public bool PuenteCortado(int i) { return i >= 0 && i < cortado.Length && cortado[i]; }
        /// <summary>Solo los que se pueden cortar (los del río): Datos.Puentes[0..Puentes-1].</summary>
        public int Puentes { get { return cortado.Length; } }
    }
}
