using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>
    /// Relleno grande del pueblo: casas sin interior donde había pasto vacío (frente a la calle y en las filas de atrás), tiendas abiertas a las 4 AM, árboles en la orilla de la vereda y en los patios,
    /// autos en las entradas, paraderos, carteles y cajas. Va a MapaDatos como edificios, árboles, autos y objetos que ya chocan en MapaPueblo, así la sala y el dibujo ven lo mismo.
    /// Lo llama Relleno.Completar antes de todo lo demás y sale siempre igual para el mismo mapa. Nada queda a menos de LejosDisco metros de la disco: la salida tiene que quedar despejada.
    /// </summary>
    public static class Poblado
    {
        public const float LejosDisco = 80f;
        /// <summary>Con esto parte el Id de lo que pone Poblado.</summary>
        public const string Marca = Relleno.Marca + "p_";
        /// <summary>Tiendas abiertas a las 4 AM: id del rubro y nombres inventados del letrero. Las cinco primeras salen siempre (las pidió el dueño).</summary>
        public static readonly string[][] Rubros =
        {
            new[] { "peluqueria", "PELUQUERÍA EL CHASCÓN", "BARBERÍA LA PATILLA" }, new[] { "ferreteria", "FERRETERÍA EL TORNILLO", "FERRETERÍA LA TUERCA LOCA" }, new[] { "colchones", "COLCHONES DON SUEÑO", "COLCHONES EL ÚLTIMO SUEÑO" },
            new[] { "optica", "ÓPTICA DOBLE VISIÓN", "ÓPTICA VISTA CANSADA" }, new[] { "sushi", "SUSHI MADRUGÓN", "SUSHI LA ÚLTIMA PIEZA" }, new[] { "lavanderia", "LAVASECO LA MANCHA" }, new[] { "cerrajeria", "CERRAJERÍA LA LLAVE PERDIDA" },
            new[] { "relojeria", "RELOJERÍA LAS 4:07" }, new[] { "floreria", "FLORES PERDÓN AMOR" }, new[] { "tatuajes", "TATUAJES SIN PENSARLO" }, new[] { "mascotas", "VETERINARIA EL QUILTRO" }, new[] { "bazar", "BAZAR TODO A LUCA" },
        };
        /// <summary>Tipo de edificio de una tienda abierta: "tienda_" + rubro + "_" + nombre.</summary>
        public static bool EsTienda(string tipo) { return tipo.StartsWith("tienda_", StringComparison.Ordinal); }
        public static string Rubro(string tipo) { int k = tipo.LastIndexOf('_'); return k > 7 ? tipo.Substring(7, k - 7) : "bazar"; }
        public static string Nombre(string tipo)
        {
            string r = Rubro(tipo); int n; if (!int.TryParse(tipo.Substring(tipo.LastIndexOf('_') + 1), out n)) n = 0;
            foreach (string[] x in Rubros) if (x[0] == r) return x[1 + Math.Abs(n) % (x.Length - 1)]; return "ABIERTO";
        }
        /// <summary>Avisos de los carteles grandes de las avenidas. Todo inventado.</summary>
        static readonly string[] Avisos =
        {
            "COLCHONES DON SUEÑO: DUERMA DONDE CAIGA", "PERDISTE LAS LLAVES? CERRAJERÍA LA LLAVE PERDIDA", "SUSHI MADRUGÓN: ABIERTO CUANDO TODO CIERRA", "ÓPTICA DOBLE VISIÓN: SI VES DOS, VEN", "SE ARRIENDA ESTE ESPACIO",
            "ESCUELA DE CONDUCTORES EL CHOQUE", "AGUA EN BIDÓN: PARA LA CAÑA", "VOTA POR NADIE", "PELUQUERÍA EL CHASCÓN: CORTE DE MADRUGADA", "CAFÉ CARGADO: PARA LOS QUE NO DUERMEN", "SEGUROS EL PORSIACASO", "TU AVISO AQUÍ (O NO)",
        };

        /// <summary>Lo ya puesto, en celdas: círculos, cajas giradas y tramos con grosor.</summary>
        sealed class Ocupado
        {
            struct F { public byte T; public V2 C, U; public float A, B; }   // T 0 círculo (A radio) · 1 caja (U frente, A medio ancho, B medio fondo) · 2 tramo de C a U (A radio)
            const float L = 24f; readonly Dictionary<long, List<int>> g = new Dictionary<long, List<int>>(); readonly List<F> f = new List<F>(); int[] marca = new int[64]; int vuelta;
            readonly List<List<V2>> poligonos = new List<List<V2>>(); readonly List<V2> pmin = new List<V2>(), pmax = new List<V2>();
            static long K(int x, int z) { return ((long)x + 100000) * 200000 + z + 100000; }
            static int I(float v) { return (int)Math.Floor(v / L); }
            void Meter(F x, float x0, float z0, float x1, float z1)
            {
                int k = f.Count; f.Add(x); if (marca.Length < f.Count) Array.Resize(ref marca, f.Count * 2);
                for (int cz = I(z0); cz <= I(z1); cz++) for (int cx = I(x0); cx <= I(x1); cx++) { List<int> l; long c = K(cx, cz); if (!g.TryGetValue(c, out l)) g[c] = l = new List<int>(); l.Add(k); }
            }
            public void Circulo(V2 c, float r) { Meter(new F { T = 0, C = c, A = r }, c.X - r, c.Z - r, c.X + r, c.Z + r); }
            public void Caja(V2 c, V2 tam, float rot, float margen = 0f) { float a = tam.X * 0.5f + margen, b = tam.Z * 0.5f + margen, e = (float)Math.Sqrt(a * a + b * b); Meter(new F { T = 1, C = c, U = Mate.Dir(rot), A = a, B = b }, c.X - e, c.Z - e, c.X + e, c.Z + e); }
            public void Tramo(V2 a, V2 b, float r) { Meter(new F { T = 2, C = a, U = b, A = r }, Math.Min(a.X, b.X) - r, Math.Min(a.Z, b.Z) - r, Math.Max(a.X, b.X) + r, Math.Max(a.Z, b.Z) + r); }
            /// <summary>Polígono donde no va nada (cerros, parques, lagunas). El borde se pone aparte, como tramos.</summary>
            public void Prohibido(List<V2> p, float borde)
            {
                if (p.Count < 3) return; V2 a = p[0], b = p[0]; foreach (V2 q in p) { a = new V2(Math.Min(a.X, q.X), Math.Min(a.Z, q.Z)); b = new V2(Math.Max(b.X, q.X), Math.Max(b.Z, q.Z)); } poligonos.Add(p); pmin.Add(a); pmax.Add(b);
                if (borde > 0f) for (int i = 0; i < p.Count; i++) Tramo(p[i], p[(i + 1) % p.Count], borde);
            }
            bool EnPoligono(V2 q) { for (int i = 0; i < poligonos.Count; i++) if (q.X > pmin[i].X && q.X < pmax[i].X && q.Z > pmin[i].Z && q.Z < pmax[i].Z && Geo.Dentro(poligonos[i], q)) return true; return false; }

            public bool LibreCaja(V2 c, V2 tam, float rot)
            {
                float a = tam.X * 0.5f, b = tam.Z * 0.5f, e = (float)Math.Sqrt(a * a + b * b); V2 u = Mate.Dir(rot), r = u.Derecha; if (EnPoligono(c) || EnPoligono(c + u * b + r * a) || EnPoligono(c + u * b - r * a) || EnPoligono(c - u * b + r * a) || EnPoligono(c - u * b - r * a)) return false;
                vuelta++; for (int cz = I(c.Z - e); cz <= I(c.Z + e); cz++) for (int cx = I(c.X - e); cx <= I(c.X + e); cx++)
                    {
                        List<int> l; if (!g.TryGetValue(K(cx, cz), out l)) continue;
                        for (int i = 0; i < l.Count; i++) { int k = l[i]; if (marca[k] == vuelta) continue; marca[k] = vuelta; if (Toca(f[k], c, u, r, a, b)) return false; }
                    }
                return true;
            }
            public bool LibreCirculo(V2 c, float rr)
            {
                if (EnPoligono(c)) return false; vuelta++; for (int cz = I(c.Z - rr); cz <= I(c.Z + rr); cz++) for (int cx = I(c.X - rr); cx <= I(c.X + rr); cx++)
                    {
                        List<int> l; if (!g.TryGetValue(K(cx, cz), out l)) continue;
                        for (int i = 0; i < l.Count; i++) { int k = l[i]; if (marca[k] == vuelta) continue; marca[k] = vuelta; if (TocaCirculo(f[k], c, rr)) return false; }
                    }
                return true;
            }
            static bool Toca(in F x, V2 c, V2 u, V2 r, float a, float b)
            {
                if (x.T == 0) return DistCaja(x.C, c, u, r, a, b) < x.A;
                if (x.T == 2) return DistTramoCaja(x.C, x.U, c, u, r, a, b) < x.A;
                V2 u2 = x.U, r2 = u2.Derecha, d = x.C - c; // ejes separadores de las dos cajas
                for (int i = 0; i < 4; i++) { V2 n = i == 0 ? r : i == 1 ? u : i == 2 ? r2 : u2; float pa = a * Math.Abs(V2.Punto(r, n)) + b * Math.Abs(V2.Punto(u, n)), pb = x.A * Math.Abs(V2.Punto(r2, n)) + x.B * Math.Abs(V2.Punto(u2, n)); if (Math.Abs(V2.Punto(d, n)) > pa + pb) return false; }
                return true;
            }
            static bool TocaCirculo(in F x, V2 c, float rr)
            {
                if (x.T == 0) return V2.Dist2(x.C, c) < (x.A + rr) * (x.A + rr);
                if (x.T == 1) return DistCaja(c, x.C, x.U, x.U.Derecha, x.A, x.B) < rr;
                float t; return Mate.DistSegmento(c, x.C, x.U, out t) < x.A + rr;
            }
            static float DistCaja(V2 p, V2 c, V2 u, V2 r, float a, float b) { V2 d = p - c; float x = Math.Max(0f, Math.Abs(V2.Punto(d, r)) - a), z = Math.Max(0f, Math.Abs(V2.Punto(d, u)) - b); return (float)Math.Sqrt(x * x + z * z); }
            static float DistTramoCaja(V2 p, V2 q, V2 c, V2 u, V2 r, float a, float b)
            {
                V2 d0 = p - c, d1 = q - c, A = new V2(V2.Punto(d0, r), V2.Punto(d0, u)), B = new V2(V2.Punto(d1, r), V2.Punto(d1, u)); float t0 = 0f, t1 = 1f, dx = B.X - A.X, dz = B.Z - A.Z, t;
                if (Recorta(-dx, A.X + a, ref t0, ref t1) && Recorta(dx, a - A.X, ref t0, ref t1) && Recorta(-dz, A.Z + b, ref t0, ref t1) && Recorta(dz, b - A.Z, ref t0, ref t1)) return 0f;
                float m = Math.Min(Local(A, a, b), Local(B, a, b)); for (int i = 0; i < 4; i++) m = Math.Min(m, Mate.DistSegmento(new V2((i & 1) == 0 ? -a : a, (i & 2) == 0 ? -b : b), A, B, out t)); return m;
            }
            static float Local(V2 p, float a, float b) { float x = Math.Max(0f, Math.Abs(p.X) - a), z = Math.Max(0f, Math.Abs(p.Z) - b); return (float)Math.Sqrt(x * x + z * z); }
            static bool Recorta(float p, float q, ref float t0, ref float t1) { if (Math.Abs(p) < 1e-9f) return q >= 0f; float t = q / p; if (p < 0f) { if (t > t1) return false; if (t > t0) t0 = t; } else { if (t < t0) return false; if (t < t1) t1 = t; } return true; }
        }

        /// <summary>Cuánto lleva puesto cada cosa: para las pruebas y VerCiudad.</summary>
        public sealed class Cuenta { public int Casas, Tiendas, Convertidas, Arboles, Arbustos, Autos, Paraderos, Carteles, Cajas, Bodegas, Sacados; public override string ToString() { return "casas " + Casas + ", tiendas " + Tiendas + " (" + Convertidas + " en locales), árboles " + Arboles + ", arbustos " + Arbustos + ", autos " + Autos + ", paraderos " + Paraderos + ", carteles " + Carteles + ", cajas " + Cajas + ", bodegas " + Bodegas + "; árboles del mapa que quedaban adentro de una casa nueva: " + Sacados; } }
        public static Cuenta Ultima { get; private set; }

        public static void Agregar(MapaDatos d)
        {
            Cuenta n = new Cuenta(); Ultima = n; Lugar disco = null; foreach (Lugar l in d.Lugares) if (l.Id == "candelaria") disco = l; if (disco == null || d.Calles.Count == 0) return;
            Ocupado duro = new Ocupado(), calle = new Ocupado(); Armar(d, disco, duro, calle); Blandos viejos = new Blandos(d.Arboles);
            try { List<V2> tiendas = Tiendas(d, disco, duro, calle, n); Avenidas(d, duro, calle, viejos, n); Casas(d, duro, calle, viejos, tiendas, n); Patios(d, duro, calle, viejos, n); viejos.Cerrar(d.Arboles); n.Sacados = viejos.Sacados; Parques(d, duro, n); Bosquecitos(d, duro, calle, n); }
            finally { estilos = null; deEstilos = null; } // que el hilo no se quede con el mapa
        }

        // ---------- lo que ya hay ----------
        static void Armar(MapaDatos d, Lugar disco, Ocupado duro, Ocupado calle)
        {
            duro.Caja(disco.Pos, disco.Tam + new V2(LejosDisco * 2f, LejosDisco * 2f), disco.Rot); // la salida queda despejada
            foreach (EdificioMapa e in d.Edificios) { duro.Caja(e.Pos, e.Tam, e.Rot, 1.2f); if (e.Lote != null) duro.Caja(e.Lote.Pos, e.Lote.Tam, e.Lote.Rot, 0.4f); }
            foreach (Lugar l in d.Lugares) { duro.Caja(l.Pos, l.Tam, l.Rot, l.Construccion ? 4f : 3f); duro.Circulo(l.Entrada, 6f); duro.Circulo(l.Acceso, 6f); }
            foreach (BloqueMapa b in d.Bloques) duro.Caja(b.Pos, b.Tam, b.Rot, 2f);
            foreach (CasaAmigo c in d.Casas) { duro.Caja(c.Pos, c.Tam, c.Rot, 2.5f); if (c.Lote != null) duro.Caja(c.Lote.Pos, c.Lote.Tam, c.Lote.Rot, 2.5f); duro.Circulo(c.Acceso, 7f); duro.Circulo(c.Reja, 6f); duro.Circulo(c.Entrada, 4f); }
            foreach (EstacionamientoMapa e in d.Estacionamientos) { duro.Caja(e.Pos, e.Tam, e.Rot, 2f); duro.Circulo(e.Acceso, 7f); }
            foreach (MuroMapa m in d.Muros) for (int i = 1; i < m.Puntos.Count; i++) duro.Tramo(m.Puntos[i - 1], m.Puntos[i], m.Grosor * 0.5f + 1.2f);
            foreach (AutoMapa a in d.Autos) duro.Caja(a.Pos, a.Tam, a.Rot, 0.8f);
            foreach (ObjetoMapa o in d.Objetos) duro.Circulo(o.Pos, o.Tipo == "paradero" ? 3.6f : o.Tipo == "contenedor" || o.Tipo == "quiosco" ? 1.8f : 1.1f);
            foreach (BancaMapa b in d.Bancas) duro.Circulo(b.Pos, 3f); foreach (AficheMapa a in d.Afiches) duro.Circulo(a.Pos, 2.5f); foreach (SalidaMapa s in d.Salidas) duro.Circulo(s.Pos, 18f);
            foreach (PuntoMapa p in d.Puntos) { float r = Math.Min(Math.Max(p.Radio, 6f), 35f); duro.Circulo(p.Pos, r); foreach (V2 q in p.Otros) duro.Circulo(q, r); }
            foreach (PuenteMapa p in d.Puentes) calle.Caja(p.Pos, new V2(p.Ancho, p.Largo), p.Rot, 7f);
            foreach (CalleMapa c in d.Calles) for (int i = 1; i < c.Puntos.Count; i++) calle.Tramo(c.Puntos[i - 1], c.Puntos[i], c.Medio + c.Vereda + (c.Rodada ? 0.6f : 1.6f));
            foreach (RotondaMapa r in d.Rotondas) calle.Circulo(r.Pos, r.Radio + 6f);
            foreach (AguaMapa a in d.Aguas) { if (a.Tipo == TipoAgua.Laguna) calle.Prohibido(a.Contorno, 5f); else for (int i = 1; i < a.Puntos.Count; i++) calle.Tramo(a.Puntos[i - 1], a.Puntos[i], a.Ancho * 0.5f + a.Talud + 3f); }
            foreach (CerroMapa c in d.Cerros) calle.Prohibido(c.Contorno, 4f); foreach (ParqueMapa p in d.Parques) calle.Prohibido(p.Contorno, 1.5f);
            foreach (SectorMapa s in d.Sectores) { for (int i = 0; i < s.Contorno.Count; i++) calle.Tramo(s.Contorno[i], s.Contorno[(i + 1) % s.Contorno.Count], 3f); foreach (CasetaMapa k in s.Casetas) { calle.Circulo(k.Pos, 22f); calle.Circulo(k.Garita, 6f); } }
            V2 m0 = d.Min + new V2(14f, 14f), m1 = d.Max - new V2(14f, 14f); // el borde del mundo
            calle.Tramo(new V2(m0.X, m0.Z), new V2(m1.X, m0.Z), 0.5f); calle.Tramo(new V2(m1.X, m0.Z), new V2(m1.X, m1.Z), 0.5f); calle.Tramo(new V2(m1.X, m1.Z), new V2(m0.X, m1.Z), 0.5f); calle.Tramo(new V2(m0.X, m1.Z), new V2(m0.X, m0.Z), 0.5f);
            calle.Prohibido(new List<V2> { new V2(d.Min.X - 500f, d.Min.Z - 500f), new V2(d.Min.X - 500f, d.Max.Z + 500f), new V2(m0.X, d.Max.Z + 500f), new V2(m0.X, d.Min.Z - 500f) }, 0f);
            calle.Prohibido(new List<V2> { new V2(m1.X, d.Min.Z - 500f), new V2(m1.X, d.Max.Z + 500f), new V2(d.Max.X + 500f, d.Max.Z + 500f), new V2(d.Max.X + 500f, d.Min.Z - 500f) }, 0f);
            calle.Prohibido(new List<V2> { new V2(d.Min.X - 500f, d.Min.Z - 500f), new V2(d.Max.X + 500f, d.Min.Z - 500f), new V2(d.Max.X + 500f, m0.Z), new V2(d.Min.X - 500f, m0.Z) }, 0f);
            calle.Prohibido(new List<V2> { new V2(d.Min.X - 500f, m1.Z), new V2(d.Max.X + 500f, m1.Z), new V2(d.Max.X + 500f, d.Max.Z + 500f), new V2(d.Min.X - 500f, d.Max.Z + 500f) }, 0f);
        }

        /// <summary>La caja con aire alrededor no toca nada, y sin el aire de adelante y atrás no pisa ninguna calle (las calles ya traen su orilla).</summary>
        static bool Libre(Ocupado duro, Ocupado calle, V2 c, V2 tam, float aire, float rot) { return duro.LibreCaja(c, tam + new V2(aire * 2f, aire * 2f), rot) && calle.LibreCaja(c, tam + new V2(aire * 2f, Math.Min(aire, 0.4f) * 2f), rot); }
        [ThreadStatic] static Dictionary<long, KeyValuePair<string, string>> estilos; [ThreadStatic] static MapaDatos deEstilos;
        /// <summary>Estilo y barrio del ancla más cercana, guardado por celdas de 8 m (se pregunta mucho).</summary>
        static string Estilo(MapaDatos d, V2 p, out string barrio)
        {
            if (deEstilos != d || estilos == null) { deEstilos = d; estilos = new Dictionary<long, KeyValuePair<string, string>>(); } long k = ((long)Math.Floor(p.X / 8f) + 100000) * 200000 + (long)Math.Floor(p.Z / 8f) + 100000; KeyValuePair<string, string> v;
            if (estilos.TryGetValue(k, out v)) { barrio = v.Value; return v.Key; } string e = EstiloAncla(d, new V2(((float)Math.Floor(p.X / 8f) + 0.5f) * 8f, ((float)Math.Floor(p.Z / 8f) + 0.5f) * 8f), out barrio); estilos[k] = new KeyValuePair<string, string>(e, barrio); return e;
        }
        static string EstiloAncla(MapaDatos d, V2 p, out string barrio)
        {
            string e = "barrio"; barrio = ""; float m = 1e18f; foreach (BarrioMapa b in d.Barrios) foreach (V2 a in b.Anclas) { float x = V2.Dist2(a, p); if (x < m) { m = x; e = b.Estilo == "" ? "barrio" : b.Estilo; barrio = b.Id; } }
            return e;
        }
        static float DistDisco(Lugar disco, V2 p) { V2 v = p - disco.Pos, f = Mate.Dir(disco.Rot); float x = Math.Max(0f, Math.Abs(V2.Punto(v, f.Derecha)) - disco.Tam.X * 0.5f), z = Math.Max(0f, Math.Abs(V2.Punto(v, f)) - disco.Tam.Z * 0.5f); return (float)Math.Sqrt(x * x + z * z); }

        // ---------- tiendas abiertas a las 4 AM ----------
        /// <summary>Locales del centro que ya existen y se quedan abiertos (las tiendas nuevas de barrio las pone Casas, en el frente cerca de una esquina). Lejos de la disco y lejos entre ellas. Devuelve dónde quedaron.</summary>
        static List<V2> Tiendas(MapaDatos d, Lugar disco, Ocupado duro, Ocupado calle, Cuenta n)
        {
            List<V2> hay = new List<V2>(); int rubro = 0; Azar az = new Azar(4107 * 3 + 1);
            // locales del centro que miran a una calle con vereda
            List<EdificioMapa> locales = new List<EdificioMapa>(); foreach (EdificioMapa e in d.Edificios) if (e.Tipo == "local" && e.Local && DistDisco(disco, e.Pos) > LejosDisco + Math.Max(e.Tam.X, e.Tam.Z) * 0.5f && Mira(d, e)) locales.Add(e);
            locales.Sort((a, b) => Orden(a.Pos).CompareTo(Orden(b.Pos)));
            foreach (EdificioMapa e in locales)
            {
                if (n.Convertidas >= 9) break; if (!Lejos(hay, e.Pos, EntreTiendas)) continue; hay.Add(e.Pos); e.Tipo = TipoTienda(rubro); rubro++; n.Convertidas++; n.Tiendas++;
                Cajas(d, duro, calle, e, az, n);
            }
            return hay;
        }
        static string TipoTienda(int k) { return "tienda_" + Rubros[k % Rubros.Length][0] + "_" + k / Rubros.Length; }
        /// <summary>Tope de tiendas abiertas: más que eso ya no tiene gracia.</summary>
        public const int MaxTiendas = 22;
        /// <summary>Separación entre tiendas abiertas: que se encuentren caminando, no amontonadas.</summary>
        const float EntreTiendas = 75f;
        static readonly string[] Fachadas = { "#d8c7a3", "#8a9a86", "#c97f5e", "#e3cf8a", "#7f9bb5", "#b7675f", "#dcd6cb", "#9fb77f" }, Toldos = { "#b93a3f", "#2f6f5a", "#e0702c", "#e9dfc6", "#3b6fa0" };
        /// <summary>De qué lado del frente queda la puerta de una tienda (1 derecha, -1 izquierda): lo usan el dibujo y las cajas de la vereda, que van al otro lado.</summary>
        public static float Puerta(V2 pos) { return Orden(pos + new V2(3.1f, 1.7f)) < 0.5f ? 1f : -1f; }
        /// <summary>Orden fijo que reparte por el pueblo (no de norte a sur).</summary>
        static float Orden(V2 p) { float h = (float)Math.Sin(p.X * 12.9898f + p.Z * 78.233f) * 43758.547f; return h - (float)Math.Floor(h); }
        static bool Lejos(List<V2> l, V2 p, float m) { foreach (V2 q in l) if (V2.Dist2(q, p) < m * m) return false; return true; }
        /// <summary>El frente del edificio da a una calle con vereda.</summary>
        static bool Mira(MapaDatos d, EdificioMapa e) { V2 q = MapaDatos.Junto(e.Pos, e.Rot, 0f, e.Tam.Z * 0.5f + 2f); float t; foreach (CalleMapa c in d.Calles) if (c.Rodada && c.Vereda >= 2f) for (int i = 1; i < c.Puntos.Count; i++) if (Mate.DistSegmento(q, c.Puntos[i - 1], c.Puntos[i], out t) < c.Medio + c.Vereda + 0.5f) return true; return false; }
        /// <summary>Cajas de cartón en la vereda, al lado de la puerta de algunas tiendas.</summary>
        static void Cajas(MapaDatos d, Ocupado duro, Ocupado calle, EdificioMapa e, Azar az, Cuenta n)
        {
            string r = Rubro(e.Tipo); if (!(r == "ferreteria" || r == "colchones" || r == "bazar" || r == "floreria" || az.Prob(0.3f))) return;
            V2 p = MapaDatos.Junto(e.Pos, e.Rot, -Puerta(e.Pos) * (e.Tam.X * 0.5f - 1.1f), e.Tam.Z * 0.5f + 0.7f); foreach (ObjetoMapa o in d.Objetos) if (V2.Dist2(o.Pos, p) < 2.4f * 2.4f) return; if (EnCalzada(d, p, 0.9f)) return; // va pegada a la tienda: solo se mira que no pise otra cosa de la vereda ni la calle
            d.Objetos.Add(new ObjetoMapa { Id = Marca + "cajas_" + n.Cajas, Tipo = "cajas", Pos = p, Rot = e.Rot }); duro.Circulo(p, 0.8f); n.Cajas++;
        }

        // ---------- casas ----------
        /// <summary>Los árboles que ya traía el mapa: no frenan una casa nueva, pero si quedan adentro de ella se sacan.</summary>
        sealed class Blandos
        {
            const float L = 16f; readonly Dictionary<long, List<int>> g = new Dictionary<long, List<int>>(); readonly List<ArbolMapa> a; public readonly bool[] Fuera; public int Sacados;
            static long K(int x, int z) { return ((long)x + 100000) * 200000 + z + 100000; }
            public Blandos(List<ArbolMapa> l) { a = l; Fuera = new bool[l.Count]; for (int i = 0; i < l.Count; i++) { long k = K((int)Math.Floor(l[i].Pos.X / L), (int)Math.Floor(l[i].Pos.Z / L)); List<int> x; if (!g.TryGetValue(k, out x)) g[k] = x = new List<int>(); x.Add(i); } }
            /// <summary>Saca los que caen en la caja con margen.</summary>
            public void Sacar(V2 c, V2 tam, float rot, float m)
            {
                V2 u = Mate.Dir(rot), r = u.Derecha; float ha = tam.X * 0.5f + m, hb = tam.Z * 0.5f + m, e = (float)Math.Sqrt(ha * ha + hb * hb);
                for (int z = (int)Math.Floor((c.Z - e) / L); z <= (int)Math.Floor((c.Z + e) / L); z++) for (int x = (int)Math.Floor((c.X - e) / L); x <= (int)Math.Floor((c.X + e) / L); x++)
                    {
                        List<int> l; if (!g.TryGetValue(K(x, z), out l)) continue;
                        foreach (int i in l) { if (Fuera[i]) continue; V2 v = a[i].Pos - c; float rr = a[i].Tipo == "arbusto" ? a[i].Radio * 0.8f : 0.4f; if (Math.Abs(V2.Punto(v, r)) < ha + rr && Math.Abs(V2.Punto(v, u)) < hb + rr) { Fuera[i] = true; Sacados++; } }
                    }
            }
            public bool Cerca(V2 p, float m)
            {
                for (int z = (int)Math.Floor((p.Z - m) / L); z <= (int)Math.Floor((p.Z + m) / L); z++) for (int x = (int)Math.Floor((p.X - m) / L); x <= (int)Math.Floor((p.X + m) / L); x++) { List<int> l; if (g.TryGetValue(K(x, z), out l)) foreach (int i in l) if (!Fuera[i] && V2.Dist2(a[i].Pos, p) < m * m) return true; }
                return false;
            }
            /// <summary>Deja en el mapa los que no se sacaron, en el mismo orden.</summary>
            public void Cerrar(List<ArbolMapa> todos) { if (Sacados == 0) return; List<ArbolMapa> r = new List<ArbolMapa>(todos.Count); for (int i = 0; i < todos.Count; i++) if (i >= Fuera.Length || !Fuera[i]) r.Add(todos[i]); todos.Clear(); todos.AddRange(r); }
        }
        /// <summary>Tramos de calle con auto, por celdas: para saber a qué calle mira cada pedazo de pasto. Busca en anillos de celdas hasta que ya no puede haber uno más cerca.</summary>
        sealed class Tramos
        {
            const float L = 16f; readonly Dictionary<long, List<int>> g = new Dictionary<long, List<int>>(); readonly List<V2> a = new List<V2>(), b = new List<V2>(); readonly List<CalleMapa> c = new List<CalleMapa>();
            static long K(int x, int z) { return ((long)x + 100000) * 200000 + z + 100000; }
            public Tramos(MapaDatos d)
            {
                foreach (CalleMapa k in d.Calles) if (k.Rodada) for (int i = 1; i < k.Puntos.Count; i++)
                        {
                            int n = a.Count; V2 p = k.Puntos[i - 1], q = k.Puntos[i]; a.Add(p); b.Add(q); c.Add(k); float l = V2.Dist(p, q);
                            for (float s = 0f; s <= l + L * 0.5f; s += L * 0.5f) { V2 e = V2.Mezcla(p, q, Math.Min(1f, s / Math.Max(l, 1e-3f))); long kk = K((int)Math.Floor(e.X / L), (int)Math.Floor(e.Z / L)); List<int> x; if (!g.TryGetValue(kk, out x)) g[kk] = x = new List<int>(); if (x.Count == 0 || x[x.Count - 1] != n) x.Add(n); }
                        }
            }
            /// <summary>La calle más cercana a menos de max metros: distancia al eje, el punto del eje y la calle.</summary>
            public float Cerca(V2 p, float max, out V2 pie, out CalleMapa calle)
            {
                pie = p; calle = null; float m = 1e9f, t; int cx = (int)Math.Floor(p.X / L), cz = (int)Math.Floor(p.Z / L);
                for (int r = 0; r * L - L < Math.Min(m, max); r++)
                    for (int z = cz - r; z <= cz + r; z++) for (int x = cx - r; x <= cx + r; x++)
                        {
                            if (Math.Max(Math.Abs(x - cx), Math.Abs(z - cz)) != r) continue; List<int> l; if (!g.TryGetValue(K(x, z), out l)) continue;
                            foreach (int i in l) { float q = Mate.DistSegmento(p, a[i], b[i], out t); if (q < m) { m = q; pie = V2.Mezcla(a[i], b[i], t); calle = c[i]; } }
                        }
                return m;
            }
        }
        /// <summary>
        /// Casas en el pasto vacío. Se prueba un punto cada pocos metros, del más cercano a una calle al más lejano: así primero se llena el frente de las calles (con antejardín, entrada de auto y camino a la vereda)
        /// y después el fondo de las manzanas. Cada casa mira a su calle y copia tamaño, colores y techo de una vecina del mismo barrio para no desentonar. Entre casa y casa queda pasada.
        /// </summary>
        static void Casas(MapaDatos d, Ocupado duro, Ocupado calle, Blandos viejos, List<V2> tiendas, Cuenta n)
        {
            List<EdificioMapa> modelos = new List<EdificioMapa>(); foreach (EdificioMapa e in d.Edificios) if ((e.Tipo == "casa" || e.Tipo == "casa_continua" || e.Tipo == "departamentos") && !e.Id.StartsWith(Marca, StringComparison.Ordinal)) modelos.Add(e);
            Azar az = new Azar(4107 * 5 + 3), azt = new Azar(4107 * 13 + 1); Tramos tramos = new Tramos(d); List<EdificioMapa> vecinas = new List<EdificioMapa>();
            ArbolesDeVereda(d, duro, calle, viejos, az, n); // primero: las casas les hacen el quite
            // candidatos: puntos de pasto con una calle a menos de 90 m, ordenados por distancia a su calle
            const float Paso = 3.5f; List<Punto> puntos = new List<Punto>();
            for (float z = d.Min.Z + 20f; z < d.Max.Z - 20f; z += Paso) for (float x = d.Min.X + 20f; x < d.Max.X - 20f; x += Paso)
                {
                    V2 p = new V2(x, z), pie; CalleMapa c; float l = tramos.Cerca(p, 90f, out pie, out c); if (c == null || l > 90f) continue; float hondo = l - c.Medio - c.Vereda; if (hondo < 6f) continue;
                    puntos.Add(new Punto { Orden = hondo + Orden(p) * 0.5f, P = p, Pie = pie, C = c });
                }
            puntos.Sort((x, y) => x.Orden.CompareTo(y.Orden));
            Dictionary<long, List<EdificioMapa>> cache = new Dictionary<long, List<EdificioMapa>>();
            foreach (Punto par in puntos)
            {
                if (n.Casas >= MaxCasas) break; V2 q = par.P, pie = par.Pie; CalleMapa c = par.C; string barrio, est = Estilo(d, q, out barrio); if (est == "centro" || az.Prob(0.04f)) continue;
                long ck = ((long)Math.Floor(q.X / 40f) + 100000) * 200000 + (long)Math.Floor(q.Z / 40f) + 100000; if (!cache.TryGetValue(ck, out vecinas)) { vecinas = new List<EdificioMapa>(); Vecinas(modelos, q, barrio, vecinas); cache[ck] = vecinas; } if (vecinas.Count == 0) continue;
                V2 fuera = (q - pie).Normal; float rot = Mate.Rumbo(-fuera), orilla = c.Medio + c.Vereda, hondo = V2.Dist(q, pie) - orilla; EdificioMapa m = vecinas[az.Entre(0, vecinas.Count)];
                float k = az.Entre(0.9f, 1.06f), w = Math.Min(m.Tam.X * k, m.Tipo == "departamentos" ? 22f : 15f), f = Math.Min(m.Tam.Z * k, m.Tipo == "departamentos" ? 15f : 11.5f);
                bool frente = hondo < f * 0.5f + 9f, continua = m.Tipo == "casa_continua" && frente, deptos = m.Tipo == "departamentos"; float aire = continua ? 1.0f : est == "parcelas" ? 3.2f : frente ? 2.0f : 1.6f, ret = 0f; V2 p = q;
                if (frente) { ret = continua ? az.Entre(1.2f, 2.2f) : deptos ? az.Entre(3.5f, 5f) : az.Entre(4.6f, 6.8f); p = pie + fuera * (orilla + ret + f * 0.5f); }
                // cerca de una esquina, a veces una tienda de barrio abierta a las 4 AM en vez de casa
                if (frente && n.Tiendas < MaxTiendas && est != "parcelas" && c.Vereda >= 2f && Lejos(tiendas, q, EntreTiendas) && CercaCruce(d, pie, 48f) && azt.Prob(0.5f) && Tienda(d, duro, calle, viejos, pie, fuera, orilla, barrio, tiendas, azt, n)) continue;
                if (!Libre(duro, calle, p, new V2(w, f), aire, rot)) continue;
                int pisos = Math.Max(1, deptos ? Math.Min(m.Pisos, frente ? 5 : 4) : m.Pisos); EdificioMapa x = new EdificioMapa { Id = Marca + "casa_" + n.Casas, Barrio = barrio, Tipo = m.Tipo, Pos = p, Tam = new V2(w, f), Rot = rot, Pisos = pisos, Alto = deptos ? pisos * 3.1f + 1.2f : m.Alto, Color = Vecino(vecinas, az).Color, Techo = m.Techo, ColorTecho = Vecino(vecinas, az).ColorTecho };
                if (m.Tipo == "casa_continua" && !frente) { x.Tipo = "casa"; x.Pisos = Math.Min(2, pisos); x.Alto = x.Pisos * 3f + 1.6f; x.Techo = "dos_aguas"; }
                if (frente && !continua) { float z0 = orilla + 0.3f, z1 = orilla + ret + f + 4f; x.Lote = new LoteMapa { Pos = pie + fuera * ((z0 + z1) * 0.5f), Tam = new V2(w + 3f, z1 - z0), Rot = rot }; } // el dibujo le hace el camino a la puerta
                d.Edificios.Add(x); n.Casas++; duro.Caja(p, x.Tam, rot, 0.6f); viejos.Sacar(p, x.Tam, rot, 0.9f); Patio(d, duro, calle, viejos, x, frente, ret, orilla, pie, fuera, barrio, az, n);
                if (!continua) { float pa = frente ? 4.2f : 2.6f; duro.Caja(MapaDatos.Junto(p, rot, 0f, -f * 0.5f - pa * 0.5f), new V2(w, pa), rot); } // el patio de atrás queda para esta casa
            }
            // lo que sobró al fondo de las manzanas: bodegas y garajes chicos donde no cupo una casa
            int bodegas = 0; foreach (Punto par in puntos)
            {
                if (bodegas >= MaxBodegas) break; V2 q = par.P; string barrio, est = Estilo(d, q, out barrio); if (est == "centro" || est == "deptos" || !az.Prob(0.5f)) continue;
                float hondo = V2.Dist(q, par.Pie) - par.C.Medio - par.C.Vereda, rot = Mate.Rumbo(par.Pie - q), w = az.Entre(4f, 6.5f), f = az.Entre(4f, 5.5f); if (hondo < 14f || !Libre(duro, calle, q, new V2(w, f), 1.4f, rot)) continue;
                long ck = ((long)Math.Floor(q.X / 40f) + 100000) * 200000 + (long)Math.Floor(q.Z / 40f) + 100000; List<EdificioMapa> v; if (!cache.TryGetValue(ck, out v) || v.Count == 0) continue;
                EdificioMapa x = new EdificioMapa { Id = Marca + "bodega_" + n.Bodegas, Barrio = barrio, Tipo = "galpon", Pos = q, Tam = new V2(w, f), Rot = rot, Pisos = 1, Alto = 3.2f, Color = Vecino(v, az).Color, Techo = "dos_aguas", ColorTecho = Vecino(v, az).ColorTecho };
                d.Edificios.Add(x); duro.Caja(q, x.Tam, rot, 0.6f); viejos.Sacar(q, x.Tam, rot, 0.9f); n.Bodegas++; bodegas++;
            }
        }
        /// <summary>Tope de bodegas sueltas al fondo de las manzanas.</summary>
        public const int MaxBodegas = 220;
        struct Punto { public float Orden; public V2 P, Pie; public CalleMapa C; }
        /// <summary>Tienda chica de uno o dos pisos pegada a la vereda, en el frente de una calle de barrio.</summary>
        static bool Tienda(MapaDatos d, Ocupado duro, Ocupado calle, Blandos viejos, V2 pie, V2 fuera, float orilla, string barrio, List<V2> tiendas, Azar az, Cuenta n)
        {
            float w = az.Entre(9f, 12.5f), f = az.Entre(9.5f, 12.5f), rot = Mate.Rumbo(-fuera); V2 p = pie + fuera * (orilla + 1.3f + f * 0.5f); if (!Libre(duro, calle, p, new V2(w, f), 1.5f, rot)) return false; int pisos = az.Prob(0.45f) ? 2 : 1;
            EdificioMapa e = new EdificioMapa { Id = Marca + "tienda_" + n.Tiendas, Barrio = barrio, Tipo = TipoTienda(n.Tiendas), Pos = p, Tam = new V2(w, f), Rot = rot, Pisos = pisos, Alto = pisos == 1 ? 4.6f : 7.6f, Color = Fachadas[az.Entre(0, Fachadas.Length)], Techo = "plano", ColorTecho = "#9aa0a3", Toldo = Toldos[az.Entre(0, Toldos.Length)], Local = true };
            d.Edificios.Add(e); duro.Caja(p, e.Tam, rot, 2f); viejos.Sacar(p, e.Tam, rot, 1f); tiendas.Add(p); n.Tiendas++; Cajas(d, duro, calle, e, az, n); return true;
        }
        /// <summary>Tope de casas nuevas: cuida los vértices del Cuerpo, que se ve hasta lejos.</summary>
        public const int MaxCasas = 1100;
        static EdificioMapa Vecino(List<EdificioMapa> l, Azar az) { return l[az.Entre(0, l.Count)]; }
        /// <summary>Las tres casas de muestra más cercanas, prefiriendo las del mismo barrio. A más de 220 m no hay muestra y ahí no se construye.</summary>
        static void Vecinas(List<EdificioMapa> modelos, V2 p, string barrio, List<EdificioMapa> r)
        {
            r.Clear(); float[] d = new float[3]; for (int i = 0; i < 3; i++) d[i] = 220f * 220f;
            EdificioMapa[] m = new EdificioMapa[3]; foreach (EdificioMapa e in modelos)
            {
                float x = V2.Dist2(e.Pos, p) * (e.Barrio == barrio ? 1f : 2.2f); if (x >= d[2]) continue; int k = 2; while (k > 0 && x < d[k - 1]) { d[k] = d[k - 1]; m[k] = m[k - 1]; k--; } d[k] = x; m[k] = e;
            }
            foreach (EdificioMapa e in m) if (e != null) r.Add(e);
        }
        static readonly string[] AutoColor = { "#d9d9d6", "#2f3640", "#8b2f35", "#38618c", "#b9bcc0", "#e2c044", "#4d6b57", "#f1efe9", "#6e737a" };
        /// <summary>Lo de alrededor de una casa nueva: auto en la entrada, un arbusto adelante y un árbol atrás.</summary>
        static void Patio(MapaDatos d, Ocupado duro, Ocupado calle, Blandos viejos, EdificioMapa x, bool frente, float ret, float orilla, V2 pie, V2 fuera, string barrio, Azar az, Cuenta n)
        {
            float w = x.Tam.X, f = x.Tam.Z, rot = x.Rot; V2 u = fuera.Derecha, centro = pie + u * V2.Punto(x.Pos - pie, u); string[] tipos = Arboles(barrio);
            if (frente && ret > 5.4f && w > 8f && az.Prob(0.42f))
            {
                bool cam = az.Prob(0.3f); float largo = cam ? 5f : 4.3f, lado = az.Prob(0.5f) ? 1f : -1f; V2 p = centro + u * (lado * (w * 0.5f - 1.6f)) + fuera * (orilla + 0.5f + largo * 0.5f + az.Entre(0f, Math.Max(0f, ret - largo - 1.7f)));
                AutoMapa a = new AutoMapa { Id = Marca + "auto_" + n.Autos, Pos = p, Rot = Mate.Rumbo(az.Prob(0.5f) ? fuera : -fuera), Color = AutoColor[az.Entre(0, AutoColor.Length)], Tipo = cam ? "camioneta" : "auto", Donde = "casa" };
                if (duro.LibreCaja(p, a.Tam + new V2(0.6f, 0.4f), a.Rot)) { d.Autos.Add(a); duro.Caja(p, a.Tam, a.Rot, 0.4f); viejos.Sacar(p, a.Tam, a.Rot, 0.5f); n.Autos++; }
            }
            else if (!frente && w > 8f && az.Prob(0.35f)) // auto al costado de la casa del fondo, si cabe con pasada
            {
                bool cam = az.Prob(0.3f); float lado = az.Prob(0.5f) ? 1f : -1f; V2 p = MapaDatos.Junto(x.Pos, rot, lado * (w * 0.5f + 2.3f), az.Entre(-f * 0.15f, f * 0.15f));
                AutoMapa a = new AutoMapa { Id = Marca + "auto_" + n.Autos, Pos = p, Rot = az.Prob(0.5f) ? rot : Mate.Angulo(rot + Mate.PI), Color = AutoColor[az.Entre(0, AutoColor.Length)], Tipo = cam ? "camioneta" : "auto", Donde = "casa" };
                if (duro.LibreCaja(p, a.Tam + new V2(1.3f, 1.0f), a.Rot) && calle.LibreCaja(p, a.Tam, a.Rot)) { d.Autos.Add(a); duro.Caja(p, a.Tam, a.Rot, 0.4f); viejos.Sacar(p, a.Tam, a.Rot, 0.5f); n.Autos++; }
            }
            if (frente && ret > 3.5f && az.Prob(0.6f)) { float r = az.Entre(0.7f, 1.1f); V2 p = centro + u * (az.Prob(0.5f) ? 1f : -1f) * (w * 0.5f + r * 0.95f) + fuera * (orilla + ret - r * 0.5f); Planta(d, duro, calle, viejos, p, "arbusto", az.Entre(1.1f, 1.8f), r, n, true); }
            if (az.Prob(0.65f)) { V2 p = MapaDatos.Junto(x.Pos, rot, az.Entre(-w * 0.35f, w * 0.35f), -f * 0.5f - az.Entre(2.2f, 3.4f)); string t = tipos[az.Entre(0, tipos.Length)]; if (t == "arbusto") t = "redondo"; Planta(d, duro, calle, viejos, p, t, Alto(t, az), Radio(t, az), n, true); }
        }
        static string[] Arboles(string barrio)
        {
            switch (barrio.Replace("barrio_", "")) { case "trapenses": case "santa_blanca": return new[] { "redondo", "redondo", "arbusto" }; case "rotonda_norte": return new[] { "arbusto", "alamo" }; case "alcala": case "manquehue": return new[] { "redondo", "palmera" }; case "cda": return new[] { "pino", "redondo" }; case "san_carlos": return new[] { "redondo", "alamo" }; }
            return new[] { "redondo", "redondo", "arbusto", "palmera", "alamo" };
        }
        static float Alto(string t, Azar az) { return t == "pino" ? az.Entre(6f, 10f) : t == "alamo" ? az.Entre(8f, 12f) : t == "palmera" ? az.Entre(5f, 8f) : az.Entre(3.6f, 6.5f); }
        static float Radio(string t, Azar az) { return t == "pino" ? az.Entre(1.6f, 2.4f) : t == "alamo" ? az.Entre(1.0f, 1.5f) : t == "palmera" ? az.Entre(1.4f, 2f) : az.Entre(1.4f, 2.4f); }
        /// <summary>Un árbol o arbusto donde no estorbe ni pise otro. El arbusto no choca (solo tapa la vista), el árbol choca en el tronco.</summary>
        static bool Planta(MapaDatos d, Ocupado duro, Ocupado calle, Blandos viejos, V2 p, string tipo, float alto, float radio, Cuenta n, bool patio = false)
        {
            float r = tipo == "arbusto" ? (patio ? 0.15f : radio * 0.8f) : patio ? 0.6f : 0.7f; if (!duro.LibreCirculo(p, r) || calle != null && !calle.LibreCirculo(p, tipo == "arbusto" ? radio * 0.6f : 0.5f) || viejos != null && viejos.Cerca(p, tipo == "arbusto" ? 1.2f : 2.2f)) return false;
            d.Arboles.Add(new ArbolMapa { Tipo = tipo, Pos = p, Alto = alto, Radio = radio }); duro.Circulo(p, tipo == "arbusto" ? radio * 0.5f : 0.6f); if (tipo == "arbusto") n.Arbustos++; else n.Arboles++; return true;
        }
        /// <summary>Árboles en la franja de pasto entre la vereda y las casas, cada tanto, en los barrios de casas.</summary>
        static void ArbolesDeVereda(MapaDatos d, Ocupado duro, Ocupado calle, Blandos viejos, Azar az, Cuenta n)
        {
            foreach (CalleMapa c in d.Calles)
            {
                if (!c.Rodada || c.Vereda < 2f) continue; for (int j = 1; j < c.Puntos.Count; j++)
                {
                    V2 a = c.Puntos[j - 1], u = (c.Puntos[j] - a).Normal; float l = V2.Dist(a, c.Puntos[j]); for (int lado = -1; lado <= 1; lado += 2)
                    {
                        V2 fuera = u.Derecha * lado; for (float s = az.Entre(6f, 14f); s < l - 6f; s += az.Entre(10f, 19f))
                        {
                            V2 e = a + u * s, p = e + fuera * (c.Medio + c.Vereda + 1.25f); string barrio, est = Estilo(d, p, out barrio); if (est == "centro" || est == "pueblo" || az.Prob(0.25f)) continue;
                            string[] t = Arboles(barrio); string tipo = t[az.Entre(0, t.Length)]; if (tipo == "pino" && az.Prob(0.5f)) tipo = "redondo"; Planta(d, duro, calle, viejos, p, tipo, tipo == "arbusto" ? az.Entre(1.2f, 1.8f) : Alto(tipo, az) * 0.85f, tipo == "arbusto" ? az.Entre(0.8f, 1.1f) : Math.Min(Radio(tipo, az), 1.9f), n);
                        }
                    }
                }
            }
        }

        // ---------- avenidas: paraderos y carteles ----------
        static void Avenidas(MapaDatos d, Ocupado duro, Ocupado calle, Blandos viejos, Cuenta n)
        {
            Azar az = new Azar(4107 * 7 + 5); List<V2> paraderos = new List<V2>(), carteles = new List<V2>(); foreach (ObjetoMapa o in d.Objetos) if (o.Tipo == "paradero") paraderos.Add(o.Pos);
            foreach (CalleMapa c in d.Calles)
            {
                if (!c.Rodada || c.Vereda < 2f || c.Tipo == TipoCalle.Pasaje) continue; bool av = c.Tipo == TipoCalle.Avenida;
                for (int j = 1; j < c.Puntos.Count; j++)
                {
                    V2 a = c.Puntos[j - 1], u = (c.Puntos[j] - a).Normal; float l = V2.Dist(a, c.Puntos[j]); for (int lado = -1; lado <= 1; lado += 2)
                    {
                        V2 fuera = u.Derecha * lado; float rot = Mate.Rumbo(-fuera);
                        for (float s = az.Entre(20f, 40f); s < l - 20f; s += az.Entre(12f, 20f))
                        {
                            V2 e = a + u * s; if (CercaCruce(d, e, 20f) || CercaPuente(d, e, 14f)) continue;
                            // paradero sobre la vereda, con el techo hacia la calle
                            V2 p = e + fuera * (c.Medio + c.Vereda - 0.9f); if (Lejos(paraderos, p, av ? 150f : 230f) && duro.LibreCirculo(p, 1.5f) && !viejos.Cerca(p, 2.4f) && LibreDeAutos(d, p, 6f)) { d.Objetos.Add(new ObjetoMapa { Id = Marca + "paradero_" + n.Paraderos, Tipo = "paradero", Pos = p, Rot = rot, Calle = c.Nombre }); paraderos.Add(p); duro.Circulo(p, 3.6f); n.Paraderos++; continue; }
                            // cartel grande en el pasto, mirando a la calle
                            if (!av) continue; V2 q = e + fuera * (c.Medio + c.Vereda + 3.2f); if (!Lejos(carteles, q, 240f) || !duro.LibreCaja(q, new V2(7f, 2.2f), rot) || !calle.LibreCaja(q, new V2(6.4f, 0.8f), rot)) continue;
                            d.Objetos.Add(new ObjetoMapa { Id = Marca + "cartel_" + n.Carteles, Tipo = "cartel", Pos = q, Rot = rot, Calle = Avisos[n.Carteles % Avisos.Length] }); carteles.Add(q); duro.Caja(q, new V2(6.6f, 1.2f), rot); viejos.Sacar(q, new V2(6.6f, 1.2f), rot, 1f); n.Carteles++;
                        }
                    }
                }
            }
        }
        static bool CercaCruce(MapaDatos d, V2 p, float r) { foreach (CruceMapa x in d.Cruces) if (V2.Dist2(x.Pos, p) < r * r) return true; foreach (RotondaMapa x in d.Rotondas) if (V2.Dist(x.Pos, p) < x.Radio + r) return true; return false; }
        static bool EnCalzada(MapaDatos d, V2 p, float m) { float t; foreach (CalleMapa c in d.Calles) for (int i = 1; i < c.Puntos.Count; i++) if (Mate.DistSegmento(p, c.Puntos[i - 1], c.Puntos[i], out t) < c.Medio + m) return true; return false; }
        static bool CercaPuente(MapaDatos d, V2 p, float r) { foreach (PuenteMapa x in d.Puentes) if (V2.Dist(x.Pos, p) < x.Largo * 0.5f + r) return true; return false; }
        static bool LibreDeAutos(MapaDatos d, V2 p, float r) { foreach (AutoMapa a in d.Autos) if (V2.Dist2(a.Pos, p) < r * r) return false; return true; }

        // ---------- patios de las casas que ya estaban ----------
        /// <summary>En el patio de atrás de las casas de relleno del mapa: un árbol y a veces una bodeguita. El lote entero está ocupado en duro, así que aquí se mira a mano: dentro del lote, lejos de la reja y de la casa. Las casas de los amigos no se tocan.</summary>
        static void Patios(MapaDatos d, Ocupado duro, Ocupado calle, Blandos viejos, Cuenta n)
        {
            Azar az = new Azar(4107 * 19 + 11); int k = d.Edificios.Count; for (int i = 0; i < k; i++)
            {
                EdificioMapa e = d.Edificios[i]; if (e.Lote == null || e.Tipo != "casa" || e.Id.StartsWith(Marca, StringComparison.Ordinal)) continue; V2 f = Mate.Dir(e.Rot), r = f.Derecha;
                float zb = V2.Punto(e.Lote.Pos - e.Pos, f) - e.Lote.Tam.Z * 0.5f, fondo = -e.Tam.Z * 0.5f - zb, ancho = e.Lote.Tam.X * 0.5f - 2.2f, xl = V2.Punto(e.Lote.Pos - e.Pos, r); if (ancho < 1f || fondo < 4.4f) continue;
                string barrio; Estilo(d, e.Pos, out barrio); string[] tipos = Arboles(barrio);
                if (az.Prob(0.6f))
                {
                    string t = tipos[az.Entre(0, tipos.Length)]; V2 p = e.Pos + r * (xl + az.Entre(-ancho, ancho)) + f * (-e.Tam.Z * 0.5f - fondo * 0.55f); float ra = t == "arbusto" ? az.Entre(0.8f, 1.1f) : Math.Min(Radio(t, az), fondo * 0.45f);
                    if (!viejos.Cerca(p, 2.6f) && calle.LibreCirculo(p, 0.5f)) { d.Arboles.Add(new ArbolMapa { Tipo = t, Pos = p, Alto = t == "arbusto" ? az.Entre(1.2f, 1.8f) : Alto(t, az), Radio = ra }); duro.Circulo(p, 0.6f); if (t == "arbusto") n.Arbustos++; else n.Arboles++; }
                }
                if (fondo >= 6.8f && az.Prob(0.25f))
                {
                    float w = az.Entre(2.4f, 3.2f), g = az.Entre(2.1f, 2.6f), lado = az.Prob(0.5f) ? 1f : -1f; if (e.Lote.Tam.X * 0.5f - 1.5f - w < 1f) continue; V2 p = e.Pos + r * (xl + lado * (e.Lote.Tam.X * 0.5f - 1.5f - w * 0.5f)) + f * (zb + 1.5f + g * 0.5f);
                    if (viejos.Cerca(p, Math.Max(w, g) * 0.5f + 0.8f) || -e.Tam.Z * 0.5f - (zb + 1.5f + g) < 1.6f) continue;
                    EdificioMapa x = new EdificioMapa { Id = Marca + "bodega_" + n.Bodegas, Barrio = e.Barrio, Tipo = "galpon", Pos = p, Tam = new V2(w, g), Rot = e.Rot, Pisos = 1, Alto = 2.7f, Color = e.Color, Techo = "dos_aguas", ColorTecho = e.ColorTecho };
                    d.Edificios.Add(x); duro.Caja(p, x.Tam, e.Rot, 0.4f); n.Bodegas++;
                }
            }
        }

        // ---------- plazas y parques ----------
        /// <summary>Más árboles en los parques y plazas, lejos de los senderos y de lo que pasa ahí (los puntos del mapa ya están en duro).</summary>
        static void Parques(MapaDatos d, Ocupado duro, Cuenta n)
        {
            Azar az = new Azar(4107 * 17 + 9); Blandos viejos = new Blandos(d.Arboles);
            foreach (ParqueMapa pq in d.Parques)
            {
                List<V2> c = pq.Contorno; if (c.Count < 3) continue; V2 a = c[0], b = c[0]; foreach (V2 q in c) { a = new V2(Math.Min(a.X, q.X), Math.Min(a.Z, q.Z)); b = new V2(Math.Max(b.X, q.X), Math.Max(b.Z, q.Z)); }
                int meta = (int)(Math.Abs(Geo.Area(c)) / (pq.Tipo == "golf" ? 2200f : pq.Tipo == "plaza" ? 180f : 300f)), puestos = 0; string[] tipos = pq.Tipo == "plaza" ? new[] { "redondo", "palmera", "arbusto" } : new[] { "redondo", "redondo", "alamo", "arbusto", "pino" };
                for (int i = 0; i < meta * 8 && puestos < meta; i++)
                {
                    V2 p = new V2(az.Entre(a.X, b.X), az.Entre(a.Z, b.Z)); if (-Geo.DistPoligono(c, p) < 3f || !duro.LibreCirculo(p, 1.6f) || viejos.Cerca(p, 3.4f) || CercaDeCalle(d, p, 2.2f)) continue;
                    string t = tipos[az.Entre(0, tipos.Length)]; if (Planta(d, duro, null, null, p, t, t == "arbusto" ? az.Entre(1.2f, 2f) : Alto(t, az), t == "arbusto" ? az.Entre(0.9f, 1.4f) : Radio(t, az), n)) puestos++;
                }
            }
        }
        static bool CercaDeCalle(MapaDatos d, V2 p, float m) { float t; foreach (CalleMapa c in d.Calles) for (int i = 1; i < c.Puntos.Count; i++) if (Mate.DistSegmento(p, c.Puntos[i - 1], c.Puntos[i], out t) < c.Medio + c.Vereda + m) return true; return false; }

        // ---------- lo que sobra de pasto ----------
        /// <summary>Grupitos de árboles en el pasto que quedó sin casas, lejos de las calles.</summary>
        static void Bosquecitos(MapaDatos d, Ocupado duro, Ocupado calle, Cuenta n)
        {
            Azar az = new Azar(4107 * 11 + 7); int puestos = 0; Blandos viejos = new Blandos(d.Arboles);
            for (int i = 0; i < 6000 && puestos < 220; i++)
            {
                V2 c = new V2(az.Entre(d.Min.X + 20f, d.Max.X - 20f), az.Entre(d.Min.Z + 20f, d.Max.Z - 20f)); string barrio, est = Estilo(d, c, out barrio); if (est == "centro" || !duro.LibreCirculo(c, 7f) || !calle.LibreCirculo(c, 6f) || viejos.Cerca(c, 6f)) continue;
                string[] t = Arboles(barrio); int k = az.Entre(2, 6); puestos++;
                for (int j = 0; j < k; j++) { string tipo = t[az.Entre(0, t.Length)]; V2 p = c + az.EnCirculo(5f); Planta(d, duro, calle, null, p, tipo, tipo == "arbusto" ? az.Entre(1.2f, 2f) : Alto(tipo, az), tipo == "arbusto" ? az.Entre(0.8f, 1.3f) : Radio(tipo, az), n); }
            }
        }
    }
}
