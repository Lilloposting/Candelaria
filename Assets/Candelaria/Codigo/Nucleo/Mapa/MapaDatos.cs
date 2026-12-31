using System;
using System.Collections.Generic;

namespace Cande
{
    public enum TipoCalle : byte { Avenida, Calle, Pasaje, Callejon, Sendero }
    public enum TipoAgua : byte { Rio, Canal, Laguna }

    /// <summary>Calle, callejón o sendero. Los puntos van por el eje; la calzada mide Ancho y a cada lado hay una vereda de Vereda metros.</summary>
    public sealed class CalleMapa
    {
        public int Indice; public string Id = "", Nombre = ""; public TipoCalle Tipo; public float Ancho, Vereda;
        /// <summary>Pasan autos.</summary>
        public bool Rodada; public List<V2> Puntos = new List<V2>();
        public float Medio { get { return Ancho * 0.5f; } }
    }
    public sealed class RotondaMapa { public string Id = "", Nombre = ""; public V2 Pos; public float Radio, Isla; }
    public sealed class CruceMapa { public V2 Pos; public List<string> Calles = new List<string>(); }

    /// <summary>Río y canal: eje (Puntos) con Ancho. Laguna: Contorno. El fondo está a -Hondo.</summary>
    public sealed class AguaMapa
    {
        public string Id = "", Nombre = ""; public TipoAgua Tipo; public float Ancho, Hondo; public List<V2> Puntos = new List<V2>(), Contorno = new List<V2>();
        /// <summary>Metros horizontales que ocupa el talud de cada lado.</summary>
        public float Talud { get { return Tipo == TipoAgua.Canal ? 1.5f : 4f; } }
        /// <summary>Altura del suelo a d metros del borde hacia adentro del agua.</summary>
        public float Perfil(float d) { return -Hondo * Mate.Uno(d / Talud); }
        /// <summary>Altura a la que se dibuja la superficie del agua.</summary>
        public float Nivel { get { return Tipo == TipoAgua.Rio ? -1.8f : Tipo == TipoAgua.Canal ? -Hondo + 0.18f : -0.25f; } }
    }
    /// <summary>Rampa que baja al canal. Pos = medio del borde de arriba (altura 0); desde ahí baja Largo metros hacia Rumbo hasta el fondo. No viene en el json: la pone el cargador.</summary>
    public sealed class RampaMapa { public V2 Pos; public float Rumbo, Ancho = 4f, Largo = 5.2f, Hondo; }

    /// <summary>Puente recto y con lomo: la calzada sube hasta Lomo en el medio. Grosor = del tablero, hacia abajo desde 0.</summary>
    public sealed class PuenteMapa
    {
        public string Id = "", Nombre = "", CalleId = "", AguaId = ""; public V2 Pos; public float Rot, Ancho, Largo, Lomo, Baranda, Grosor = 0.5f; public bool SeCorta;
        /// <summary>Largo de las barandas, centradas en Pos: solo cubren el agua.</summary>
        public float LargoBaranda;
        /// <summary>Altura de la calzada a lz metros del centro, medido a lo largo.</summary>
        public float Altura(float lz) { float k = lz / (Largo * 0.5f); return Lomo * Math.Max(0f, 1f - k * k); }
    }
    public sealed class CerroMapa
    {
        public string Id = "", Nombre = ""; public float Alto; public List<V2> Contorno = new List<V2>(); public bool ConMirador; public V2 Mirador;
        /// <summary>Metros que sube por metro. La vista usa el mismo número.</summary>
        public const float Pendiente = 0.6f;
        /// <summary>Altura a d metros del contorno hacia adentro: parte suave y sigue con pendiente pareja.</summary>
        public float Altura(float d) { return d <= 0f ? 0f : Math.Min(Alto, d < 3f ? d * d * Pendiente / 6f : Pendiente * (d - 1.5f)); }
    }
    public sealed class ParqueMapa { public string Id = "", Nombre = "", Tipo = ""; public List<V2> Contorno = new List<V2>(); }
    public sealed class BarrioMapa { public string Id = "", Nombre = "", Estilo = ""; public V2 Pos; public List<V2> Anclas = new List<V2>(); }
    public sealed class LoteMapa { public V2 Pos, Tam; public float Rot; }
    /// <summary>Barrio cerrado de las casas lejos: solo entran autos. En cada caseta una calle cruza el borde y hay barrera (Rumbo mira hacia afuera).</summary>
    public sealed class SectorMapa
    {
        public string Id = "", Nombre = "", Gag = ""; public List<V2> Contorno = new List<V2>(); public V2 Min, Max; public List<CasetaMapa> Casetas = new List<CasetaMapa>();
        public bool Dentro(float x, float z)
        {
            if (x <= Min.X || x >= Max.X || z <= Min.Z || z >= Max.Z) return false; bool r = false;
            for (int i = 0, k = Contorno.Count - 1; i < Contorno.Count; k = i++) { V2 a = Contorno[i], b = Contorno[k]; if (a.Z > z != b.Z > z && x < (b.X - a.X) * (z - a.Z) / (b.Z - a.Z) + a.X) r = !r; } return r;
        }
        /// <summary>El punto del borde mas cercano.</summary>
        public V2 Borde(V2 p) { V2 r = p; float md = 1e18f, t; for (int i = 0, k = Contorno.Count - 1; i < Contorno.Count; k = i++) { float d = Mate.DistSegmento(p, Contorno[k], Contorno[i], out t); if (d < md) { md = d; r = V2.Mezcla(Contorno[k], Contorno[i], t); } } return r; }
    }
    /// <summary>Garita con su barrera. Pos = donde la calle cruza el borde; Garita = centro de la casucha.</summary>
    public sealed class CasetaMapa { public string Calle = ""; public V2 Pos, Garita, TamGarita; public float Rumbo, Ancho, RotGarita, AltoGarita = 2.8f; }
    public sealed class EdificioMapa { public string Id = "", Barrio = "", Tipo = "", Color = "", Techo = "", ColorTecho = "", Toldo = ""; public V2 Pos, Tam; public float Rot, Alto; public int Pisos = 1; public bool Local; public LoteMapa Lote; }
    /// <summary>Muro, reja o seto por una polilínea. Los de lote parten y terminan en el portón: si el dueño es una casa amiga ese hueco lo cierra su reja; en las demás está siempre abierto.</summary>
    public sealed class MuroMapa { public string Id = "", Tipo = "muro", Color = "", De = ""; public float Alto = 2f; public List<V2> Puntos = new List<V2>(); public float Grosor { get { return Tipo == "reja" ? 0.12f : Tipo == "seto" ? 0.7f : 0.25f; } } }
    public sealed class ArbolMapa { public string Tipo = ""; public V2 Pos; public float Alto, Radio; public float Tronco { get { return Tipo == "pino" ? 0.28f : Tipo == "palmera" ? 0.2f : 0.24f; } } }
    public sealed class AutoMapa { public string Id = "", Color = "", Tipo = "auto", Donde = ""; public V2 Pos; public float Rot; public V2 Tam { get { return Tipo == "camioneta" ? new V2(1.95f, 5f) : new V2(1.8f, 4.3f); } } public float Alto { get { return Tipo == "camioneta" ? 1.75f : 1.45f; } } }
    /// <summary>poste, semaforo, paradero, basurero, contenedor.</summary>
    public sealed class ObjetoMapa { public string Id = "", Tipo = "", Calle = ""; public V2 Pos; public float Rot; public bool Luz; }
    public sealed class BancaMapa { public string Id = "", Nombre = "", Gag = ""; public V2 Pos; public float Rot; public bool OtroLado; }
    public sealed class SalidaMapa { public string Id = "", Nombre = "", Calle = "", Amigo = "", Gag = ""; public V2 Pos; }
    /// <summary>Punto con gracia: lomo_de_toro, camara, pacos, npc, corte, pendiente, uber, broma, animales, evento. Modificador = nombre del enum Modificador, o vacío si está siempre.</summary>
    public sealed class PuntoMapa { public string Id = "", Nombre = "", Tipo = "", Calle = "", Modificador = "", Gag = ""; public V2 Pos; public float Rot, Radio;
        /// <summary>Otras partes donde puede pasar: cambia cada noche.</summary>
        public List<V2> Otros = new List<V2>(); }
    public sealed class AficheMapa { public string Id = "", Texto = ""; public V2 Pos; }
    public sealed class EstacionamientoMapa { public string Id = "", Calle = ""; public V2 Pos, Tam, Acceso; public float Rot; public int Cupos; }
    /// <summary>Pedazo duro de un lugar: cuerpo, marquesina, pilar, surtidor, domo. Es lo que choca, entre Base y Alto; la vista debería dibujar esto mismo.</summary>
    public sealed class BloqueMapa { public string Lugar = "", Parte = "cuerpo"; public V2 Pos, Tam; public float Rot, Base, Alto; public bool Redondo; }

    /// <summary>Todo lo que hay en el pueblo, ya en ejes de Unity (Z norte), metros y radianes. Lo usan los choques, las rutas y la vista.</summary>
    public sealed class MapaDatos
    {
        public V2 Min, Max;
        public readonly List<CalleMapa> Calles = new List<CalleMapa>(); public readonly List<RotondaMapa> Rotondas = new List<RotondaMapa>(); public readonly List<CruceMapa> Cruces = new List<CruceMapa>();
        public readonly List<AguaMapa> Aguas = new List<AguaMapa>(); public readonly List<RampaMapa> Rampas = new List<RampaMapa>();
        /// <summary>Primero los que se pueden cortar: el índice es el mismo de IMundo.CortarPuente.</summary>
        public readonly List<PuenteMapa> Puentes = new List<PuenteMapa>();
        public readonly List<CerroMapa> Cerros = new List<CerroMapa>(); public readonly List<ParqueMapa> Parques = new List<ParqueMapa>(); public readonly List<BarrioMapa> Barrios = new List<BarrioMapa>();
        public readonly List<EdificioMapa> Edificios = new List<EdificioMapa>(); public readonly List<MuroMapa> Muros = new List<MuroMapa>(); public readonly List<ArbolMapa> Arboles = new List<ArbolMapa>(); public readonly List<AutoMapa> Autos = new List<AutoMapa>(); public readonly List<ObjetoMapa> Objetos = new List<ObjetoMapa>();
        public readonly List<BancaMapa> Bancas = new List<BancaMapa>(); public readonly List<SalidaMapa> Salidas = new List<SalidaMapa>(); public readonly List<PuntoMapa> Puntos = new List<PuntoMapa>(); public readonly List<AficheMapa> Afiches = new List<AficheMapa>(); public readonly List<EstacionamientoMapa> Estacionamientos = new List<EstacionamientoMapa>();
        public readonly List<Lugar> Lugares = new List<Lugar>(); public readonly List<CasaAmigo> Casas = new List<CasaAmigo>(); public readonly List<BloqueMapa> Bloques = new List<BloqueMapa>();
        public List<string> CasasPorConfirmar = new List<string>();
        /// <summary>Donde solo entran autos (casas lejos). La vista dibuja la garita, la barrera y el cierre.</summary>
        public readonly List<SectorMapa> Sectores = new List<SectorMapa>();
        /// <summary>Red de rutas: nodos en los cruces y quiebres; cada arista es {nodo, nodo, índice de calle}.</summary>
        public readonly List<V2> Nodos = new List<V2>(); public readonly List<int[]> Aristas = new List<int[]>();

        // ---------- lectura ----------
        // mapa.json: x = este, z = SUR, rumbos en grados con 0 = norte y 90 = este. En Unity: (x, z) -> (x, -z) y el rumbo queda igual, en radianes.
        // La esquina delantera derecha de una caja (medio ancho a, medio fondo b) en json es (x + a·cos r + b·sen r, z + a·sen r - b·cos r); al cambiarle el signo a z es Pos + Derecha·a + Dir(r)·b.
        static V2 P(Json j) { return new V2(j[0].F(), -j[1].F()); }
        static V2 T(Json j) { return new V2(j[0].F(), j[1].F()); }
        static float R(Json j) { return Mate.Angulo(j.F() * (Mate.PI / 180f)); }
        static List<V2> Ps(Json j) { List<V2> r = new List<V2>(j.Cuenta); foreach (Json x in j.Lista) { V2 p = P(x); if (r.Count == 0 || V2.Dist2(r[r.Count - 1], p) > 1e-4f) r.Add(p); } return r; }

        public static MapaDatos Leer(string json)
        {
            Json d = Json.Leer(json); MapaDatos o = new MapaDatos(); V2 a = P(d["limites"]["min"]), b = P(d["limites"]["max"]); o.Min = new V2(Math.Min(a.X, b.X), Math.Min(a.Z, b.Z)); o.Max = new V2(Math.Max(a.X, b.X), Math.Max(a.Z, b.Z));
            foreach (Json x in d["calles"].Lista)
            {
                CalleMapa c = new CalleMapa { Indice = o.Calles.Count, Id = x["id"].S(), Nombre = x["nombre"].S(), Ancho = x["ancho"].F(8.5f), Vereda = x["vereda"].F(), Puntos = Ps(x["puntos"]) }; string t = x["tipo"].S();
                c.Tipo = t == "avenida" ? TipoCalle.Avenida : t == "pasaje" ? TipoCalle.Pasaje : t == "callejon" ? TipoCalle.Callejon : t == "sendero" ? TipoCalle.Sendero : TipoCalle.Calle; c.Rodada = x["rodada"].B(c.Tipo < TipoCalle.Callejon); o.Calles.Add(c);
            }
            foreach (Json x in d["rotondas"].Lista) o.Rotondas.Add(new RotondaMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Pos = P(x["pos"]), Radio = x["radio"].F(14f), Isla = x["isla"].F(6f) });
            foreach (Json x in d["cruces"].Lista) o.Cruces.Add(new CruceMapa { Pos = P(x["pos"]), Calles = x["calles"].Textos() });
            foreach (Json x in d["agua"].Lista)
            {
                string t = x["tipo"].S(); AguaMapa w = new AguaMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Tipo = t == "rio" ? TipoAgua.Rio : t == "canal" ? TipoAgua.Canal : TipoAgua.Laguna, Ancho = x["ancho"].F(), Hondo = x["profundidad"].F(2.5f), Puntos = Ps(x["puntos"]), Contorno = Ps(x["contorno"]) };
                o.Aguas.Add(w);
            }
            for (int v = 0; v < 2; v++) foreach (Json x in d["puentes"].Lista) if (x["se_corta"].B() == (v == 0))
                    {
                        PuenteMapa p = new PuenteMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), CalleId = x["calle_id"].S(), AguaId = x["agua_id"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), Ancho = x["ancho"].F(13.5f), Largo = x["largo"].F(20f), Lomo = x["alto"].F(), Baranda = x["baranda"].F(1f), SeCorta = v == 0 };
                        p.LargoBaranda = Math.Max(4f, p.Largo - 2.6f); o.Puentes.Add(p);
                    }
            foreach (Json x in d["cerros"].Lista) o.Cerros.Add(new CerroMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Alto = x["alto"].F(20f), Contorno = Ps(x["contorno"]), ConMirador = x["mirador"].EsLista, Mirador = P(x["mirador"]) });
            foreach (Json x in d["parques"].Lista) o.Parques.Add(new ParqueMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Tipo = x["tipo"].S(), Contorno = Ps(x["contorno"]) });
            foreach (Json x in d["barrios"].Lista) o.Barrios.Add(new BarrioMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Estilo = x["estilo"].S(), Pos = P(x["pos"]), Anclas = Ps(x["anclas"]) });
            foreach (Json x in d["edificios"].Lista)
                o.Edificios.Add(new EdificioMapa { Id = x["id"].S(), Barrio = x["barrio"].S(), Tipo = x["tipo"].S(), Pos = P(x["pos"]), Tam = T(x["tam"]), Rot = R(x["rot"]), Pisos = x["pisos"].I(1), Alto = x["alto"].F(4f), Color = x["color"].S("#cccccc"), Techo = x["techo"].S("plano"), ColorTecho = x["color_techo"].S(), Toldo = x["toldo"].S(), Local = x["local"].B(), Lote = Lote(x["lote"]) });
            foreach (Json x in d["muros"].Lista) o.Muros.Add(new MuroMapa { Id = x["id"].S(), Tipo = x["tipo"].S("muro"), Alto = x["alto"].F(2f), Color = x["color"].S(), De = x["de"].S(), Puntos = Ps(x["puntos"]) });
            foreach (Json x in d["arboles"].Lista) o.Arboles.Add(new ArbolMapa { Tipo = x["tipo"].S(), Pos = P(x["pos"]), Alto = x["alto"].F(5f), Radio = x["radio"].F(1.5f) });
            foreach (Json x in d["autos"].Lista) o.Autos.Add(new AutoMapa { Id = x["id"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), Color = x["color"].S(), Tipo = x["tipo"].S("auto"), Donde = x["donde"].S() });
            foreach (Json x in d["objetos"].Lista) o.Objetos.Add(new ObjetoMapa { Id = x["id"].S(), Tipo = x["tipo"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), Luz = x["luz"].B(), Calle = x["calle"].S() });
            foreach (Json x in d["bancas"].Lista) o.Bancas.Add(new BancaMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), OtroLado = x["despierta_en_otro_lado"].B(), Gag = x["gag"].S() });
            foreach (Json x in d["salidas"].Lista) o.Salidas.Add(new SalidaMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Calle = x["calle"].S(), Amigo = x["amigo"].S(), Gag = x["gag"].S(), Pos = P(x["pos"]) });
            foreach (Json x in d["eventos"].Lista) o.Puntos.Add(new PuntoMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Tipo = x["tipo"].S(), Calle = x["calle"].S(), Modificador = x["modificador"].S(), Gag = x["gag"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), Radio = x["radio"].F(8f), Otros = Ps(x["otros_puntos"]) });
            foreach (Json x in d["afiches"].Lista) o.Afiches.Add(new AficheMapa { Id = x["id"].S(), Texto = x["texto"].S(), Pos = P(x["pos"]) });
            foreach (Json x in d["estacionamientos"].Lista) o.Estacionamientos.Add(new EstacionamientoMapa { Id = x["id"].S(), Calle = x["calle"].S(), Pos = P(x["pos"]), Tam = T(x["tam"]), Rot = R(x["rot"]), Acceso = P(x["acceso"]), Cupos = x["cupos"].I() });
            foreach (Json x in d["lugares"].Lista)
            {
                Lugar l = new Lugar { Indice = o.Lugares.Count, Id = x["id"].S(), Nombre = x["nombre"].S(), Tipo = x["tipo"].S(), Calle = x["calle"].S(), Barrio = x["barrio"].S(), Funcion = x["funcion"].S(), Funciones = x["funciones"].Textos(), Gag = x["gag"].S(), Color = x["color"].S("#c0876d"), Antes = x["antes"].S(), Pos = P(x["pos"]), Tam = T(x["tam"]), Rot = R(x["rot"]), Alto = x["alto"].F(5f), Entrada = P(x["entrada"]), Acceso = P(x["acceso"]), Construccion = x["construccion"].B(true) };
                l.RumboEntrada = l.Rot; foreach (Json n in x["locales"].Lista) l.Locales.Add(n.EsObjeto ? n["nombre"].S() : n.S()); o.Lugares.Add(l); o.Armar(l);
            }
            foreach (Json x in d["casas"].Lista)
            {
                CasaAmigo c = new CasaAmigo { Indice = o.Casas.Count, Id = x["id"].S(), Apodo = x["apodo"].S(), Calle = x["calle"].S(), Barrio = x["barrio"].S(), Forma = x["forma"].S("casa"), Gag = x["gag"].S(), Color = x["color"].S("#e9d8b8"), Pos = P(x["pos"]), Tam = T(x["tam"]), Rot = R(x["rot"]), Alto = x["alto"].F(7f), Entrada = P(x["entrada"]), Reja = P(x["reja"]), Acceso = P(x["acceso"]), Lote = Lote(x["lote"]), Lejos = x["lejos"].B(), Afuera = x["afuera"].B(), PorConfirmar = x["por_confirmar"].B(), Amigos = x["amigos"].Textos() };
                c.RumboReja = c.Lote != null ? c.Lote.Rot : c.Rot; o.Casas.Add(c);
            }
            o.CasasPorConfirmar = d["casas_por_confirmar"].Textos();
            foreach (Json x in d["zonas_uber"].Lista)
            {
                SectorMapa s = new SectorMapa { Id = x["id"].S(), Nombre = x["nombre"].S(), Gag = x["gag"].S(), Contorno = Ps(x["contorno"]) }; if (s.Contorno.Count < 3) continue; Terreno.Caja(s.Contorno, out s.Min, out s.Max); o.Sectores.Add(s);
                foreach (Json y in x["accesos"].Lista) s.Casetas.Add(new CasetaMapa { Calle = y["calle"].S(), Pos = P(y["pos"]), Rumbo = R(y["rot"]), Ancho = y["ancho"].F(8.5f), Garita = P(y["caseta"]["pos"]), TamGarita = T(y["caseta"]["tam"]), RotGarita = R(y["caseta"]["rot"]), AltoGarita = y["caseta"]["alto"].F(2.8f) });
            }
            foreach (Json x in d["red"]["nodos"].Lista) o.Nodos.Add(P(x));
            foreach (Json x in d["red"]["aristas"].Lista) o.Aristas.Add(new[] { x[0].I(), x[1].I(), x[2].I() });
            return o;
        }
        /// <summary>Tramo t0..t1 de la recta a + v·t (0..1) que pasa por el sector. False si no lo toca. Si parte o termina adentro, se pasa un poco de 0 o de 1.</summary>
        internal static bool Cruza(SectorMapa s, V2 a, V2 v, out float t0, out float t1)
        {
            t0 = 2f; t1 = -1f; for (int i = 0, k = s.Contorno.Count - 1; i < s.Contorno.Count; k = i++)
            {
                V2 p = s.Contorno[k], w = s.Contorno[i] - p; float c = V2.Cruz(v, w); if (Math.Abs(c) < 1e-6f) continue; float t = V2.Cruz(p - a, w) / c, u = V2.Cruz(p - a, v) / c;
                if (t < 0f || t > 1f || u < 0f || u > 1f) continue; t0 = Math.Min(t0, t); t1 = Math.Max(t1, t);
            }
            V2 b = a + v; if (s.Dentro(a.X, a.Z)) { t0 = -0.01f; t1 = Math.Max(t1, 0f); } if (s.Dentro(b.X, b.Z)) { t1 = 1.01f; t0 = Math.Min(t0, 1f); } return t1 >= t0;
        }
        static LoteMapa Lote(Json x) { return x.Existe ? new LoteMapa { Pos = P(x["pos"]), Tam = T(x["tam"]), Rot = R(x["rot"]) } : null; }

        /// <summary>Punto a la derecha y adelante de otro, según un rumbo.</summary>
        public static V2 Junto(V2 p, float rumbo, float derecha, float adelante) { V2 f = Mate.Dir(rumbo); return p + f.Derecha * derecha + f * adelante; }

        /// <summary>Los pedazos duros de un lugar. La bencinera es una tienda al fondo y una marquesina con surtidores adelante: se puede cruzar corriendo.</summary>
        void Armar(Lugar l)
        {
            float w = l.Tam.X, f = l.Tam.Z;
            if (l.Tipo == "bencinera" && l.Construccion)
            {
                float tienda = f * 0.4f, patio = f - tienda, z0 = -f * 0.5f; Bloque(l, "cuerpo", 0f, z0 + tienda * 0.5f, w * 0.9f, tienda, 0f, 4f);
                float cz = z0 + tienda + patio * 0.55f, mw = w * 0.72f, mf = patio * 0.7f; Bloque(l, "marquesina", 0f, cz, mw, mf, l.Alto - 0.6f, l.Alto);
                for (int i = -1; i <= 1; i += 2) { for (int j = -1; j <= 1; j += 2) Bloque(l, "pilar", i * (mw * 0.5f - 0.5f), cz + j * (mf * 0.5f - 0.5f), 0.5f, 0.5f, 0f, l.Alto - 0.6f); Bloque(l, "surtidor", i * mw * 0.22f, cz, 0.9f, 2.6f, 0f, 1.6f); }
                l.Entrada = Junto(l.Pos, l.Rot, 0f, z0 + tienda);
            }
            else if (l.Id == "domos") for (int i = 0; i < 3; i++) { BloqueMapa b = Bloque(l, "domo", i == 0 ? 0f : (i == 1 ? -1f : 1f) * w * 0.27f, i == 0 ? -f * 0.22f : f * 0.17f, i == 0 ? 17f : 12f, i == 0 ? 17f : 12f, 0f, i == 0 ? l.Alto : l.Alto * 0.7f); b.Redondo = true; }
            else if (l.Construccion) Bloque(l, "cuerpo", 0f, 0f, w, f, 0f, l.Alto);
        }
        BloqueMapa Bloque(Lugar l, string parte, float derecha, float adelante, float w, float f, float b, float alto)
        { BloqueMapa x = new BloqueMapa { Lugar = l.Id, Parte = parte, Pos = Junto(l.Pos, l.Rot, derecha, adelante), Tam = new V2(w, f), Rot = l.Rot, Base = b, Alto = alto }; Bloques.Add(x); return x; }
    }
}
