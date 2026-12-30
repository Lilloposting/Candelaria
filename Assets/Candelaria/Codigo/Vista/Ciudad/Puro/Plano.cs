using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    public sealed class CalleP { public string Id = "", Nombre = "", Tipo = "calle"; public float Ancho = 8.5f, Vereda = 2.5f; public bool Rodada = true; public List<V2> Pts = new List<V2>(); public bool Avenida { get { return Tipo == "avenida"; } } }
    public sealed class RotondaP { public V2 Pos; public float Radio, Isla; }
    public sealed class AguaP { public AguaMapa Mapa; public string Id = "", Tipo = "rio"; public float Ancho, Hondo; public List<V2> Pts = new List<V2>(), Contorno; }
    public sealed class PuenteP { public string Id = ""; public V2 Pos; public float Rot, Ancho, Largo, Alto, Baranda, LargoBaranda; public bool Rio, SeCorta; }
    public sealed class CerroP { public CerroMapa Mapa; public Caja2 Caja; public string Id = "", Nombre = ""; public float Alto; public List<V2> Contorno; public V2 Mirador; public bool ConMirador; }
    public sealed class AreaP { public string Id = "", Tipo = ""; public List<V2> Contorno; }
    /// <summary>Todo lo que tiene techo o fachada: edificios de relleno, lugares y casas de amigos.</summary>
    public sealed class ObraP
    {
        public string Id = "", Tipo = "", Nombre = "", Estilo = "", Techo = "plano", Apodo = "", Forma = ""; public V2 Pos, Tam, Entrada, Reja, LotePos, LoteTam; public float Rot, Alto, LoteRot; public int Pisos = 1, Indice = -1; public uint Color, ColorTecho, Toldo; public bool Construccion = true, ConLote, Local, EnObra;
        public List<string> Locales = new List<string>(); public string Antes = "";
    }
    public sealed class MuroP { public string Tipo = "muro", De = ""; public float Alto = 2f; public uint Color; public List<V2> Pts = new List<V2>(); }
    public sealed class AutoP { public V2 Pos; public float Rot; public uint Color; public bool Camioneta; }
    public sealed class ArbolP { public string Tipo = "redondo"; public V2 Pos; public float Alto, Radio; }
    public sealed class MuebleP { public string Id = "", Tipo = "", Texto = ""; public V2 Pos; public float Rot, Radio; public bool Luz; }
    public sealed class EstacionP { public V2 Pos, Tam; public float Rot; }
    /// <summary>Entrada a un sector donde solo pasan autos: barrera cruzada en la calle (Pos, Rot hacia afuera) y caseta al lado.</summary>
    public sealed class AccesoP { public string Sector = ""; public V2 Pos, Caseta, CasetaTam; public float Rot, Largo, CasetaRot, CasetaAlto; }
    public sealed class BarrioP { public string Estilo = "centro"; public List<V2> Anclas = new List<V2>(); }

    /// <summary>Lo que se dibuja, en ejes de Unity (Z norte, rumbos en radianes). Se arma con MapaDatos, así la vista y los choques parten de lo mismo.</summary>
    public sealed class Plano
    {
        public V2 Min = new V2(-200, -200), Max = new V2(200, 200);
        public readonly List<CalleP> Calles = new List<CalleP>(); public readonly List<RotondaP> Rotondas = new List<RotondaP>(); public readonly List<AguaP> Aguas = new List<AguaP>(); public readonly List<PuenteP> Puentes = new List<PuenteP>();
        public readonly List<CerroP> Cerros = new List<CerroP>(); public readonly List<AreaP> Parques = new List<AreaP>(); public readonly List<ObraP> Obras = new List<ObraP>(); public readonly List<MuroP> Muros = new List<MuroP>(); public readonly List<AutoP> Autos = new List<AutoP>();
        public readonly List<ArbolP> Arboles = new List<ArbolP>(); public readonly List<MuebleP> Muebles = new List<MuebleP>(); public readonly List<EstacionP> Estacionamientos = new List<EstacionP>(); public readonly List<BarrioP> Barrios = new List<BarrioP>();
        public readonly List<V2> Cruces = new List<V2>(); public readonly List<List<V2>> Bandejones = new List<List<V2>>(), Patios = new List<List<V2>>(); public readonly List<AccesoP> Accesos = new List<AccesoP>();

        static V2 P(Json j) { return new V2(j[0].F(), -j[1].F()); }
        static V2 T(Json j) { return new V2(j[0].F(), j[1].F()); }
        static List<V2> Ps(Json j) { List<V2> r = new List<V2>(); foreach (Json x in j.Lista) { V2 p = P(x); if (r.Count == 0 || V2.Dist2(r[r.Count - 1], p) > 0.0004f) r.Add(p); } return r; }
        static float R(Json j) { return j.F() * Mate.PI / 180f; }

        /// <summary>El mapa completo. Los datos salen de MapaDatos (el mismo cargador de los choques); de json solo se toma lo que MapaDatos todavía no trae y no choca: bandejones, patios, accesos de los sectores y textos de letreros. relleno = agrega los muebles y autos de Relleno.</summary>
        public static Plano Leer(string json, bool relleno = true) { MapaDatos d = MapaDatos.Leer(json); if (relleno) Relleno.Completar(d); return De(d, Json.Leer(json)); }
        /// <summary>De datos ya leídos, por ejemplo MapaPueblo.Datos. json puede ser null.</summary>
        public static Plano De(MapaDatos d, Json j)
        {
            Plano o = new Plano { Min = d.Min, Max = d.Max };
            foreach (CalleMapa c in d.Calles) if (c.Puntos.Count > 1) o.Calles.Add(new CalleP { Id = c.Id, Nombre = c.Nombre, Tipo = c.Tipo == TipoCalle.Avenida ? "avenida" : c.Tipo == TipoCalle.Pasaje ? "pasaje" : c.Tipo == TipoCalle.Callejon ? "callejon" : c.Tipo == TipoCalle.Sendero ? "sendero" : "calle", Ancho = c.Ancho, Vereda = c.Vereda, Rodada = c.Rodada, Pts = c.Puntos });
            foreach (RotondaMapa r in d.Rotondas) o.Rotondas.Add(new RotondaP { Pos = r.Pos, Radio = r.Radio, Isla = r.Isla });
            foreach (CruceMapa c in d.Cruces) o.Cruces.Add(c.Pos);
            foreach (AguaMapa a in d.Aguas) if (a.Puntos.Count > 1 || a.Contorno.Count > 2) o.Aguas.Add(new AguaP { Mapa = a, Id = a.Id, Tipo = a.Tipo == TipoAgua.Canal ? "canal" : a.Tipo == TipoAgua.Laguna ? "laguna" : "rio", Ancho = a.Ancho, Hondo = a.Hondo, Pts = a.Puntos, Contorno = a.Contorno.Count > 2 ? a.Contorno : null });
            foreach (PuenteMapa p in d.Puentes) { AguaMapa a = d.Aguas.Find(x => x.Id == p.AguaId); o.Puentes.Add(new PuenteP { Id = p.Id, Pos = p.Pos, Rot = p.Rot, Ancho = p.Ancho, Largo = p.Largo, Alto = p.Lomo, Baranda = p.Baranda, LargoBaranda = p.LargoBaranda, Rio = a != null && a.Tipo == TipoAgua.Rio, SeCorta = p.SeCorta }); }
            foreach (CerroMapa c in d.Cerros) if (c.Contorno.Count > 2) o.Cerros.Add(new CerroP { Mapa = c, Id = c.Id, Nombre = c.Nombre, Alto = c.Alto, Contorno = c.Contorno, Mirador = c.Mirador, ConMirador = c.ConMirador });
            foreach (ParqueMapa a in d.Parques) if (a.Contorno.Count > 2) o.Parques.Add(new AreaP { Id = a.Id, Tipo = a.Tipo == "" ? "parque" : a.Tipo, Contorno = a.Contorno });
            foreach (BarrioMapa b in d.Barrios) o.Barrios.Add(new BarrioP { Estilo = b.Estilo == "" ? "barrio" : b.Estilo, Anclas = b.Anclas });
            foreach (Lugar l in d.Lugares) o.Obras.Add(new ObraP { Id = l.Id, Nombre = l.Nombre, Tipo = l.Tipo, Estilo = "lugar", Pos = l.Pos, Tam = l.Tam, Rot = l.Rot, Alto = l.Alto, Color = Tinta.Leer(l.Color, Tinta.H(0xc0876d)), ColorTecho = Tinta.H(0x7a8288), Construccion = l.Construccion, Entrada = l.Entrada, Antes = l.Antes, Locales = l.Locales });
            foreach (CasaAmigo c in d.Casas)
            {
                if (c.Afuera || c.Tam.X < 1f || c.Tam.Z < 1f) continue; ObraP e = new ObraP { Id = c.Id, Nombre = c.Apodo, Apodo = c.Apodo, Tipo = "casa_amigo", Estilo = "casa", Forma = c.Forma, Techo = c.Forma == "torre" ? "plano" : "cuatro_aguas", Pos = c.Pos, Tam = c.Tam, Rot = c.Rot, Alto = c.Alto, Pisos = Math.Max(1, (int)((c.Alto - 1f) / 3f)), Color = Tinta.Leer(c.Color, Tinta.H(0xe9d8b8)), ColorTecho = Tinta.H(0x7a8288), Entrada = c.Entrada, Reja = c.Reja, Indice = c.Indice };
                Lote(e, c.Lote); o.Obras.Add(e);
            }
            foreach (EdificioMapa x in d.Edificios) { ObraP e = new ObraP { Id = x.Id, Tipo = x.Tipo == "" ? "casa" : x.Tipo, Estilo = "relleno", Pos = x.Pos, Tam = x.Tam, Rot = x.Rot, Alto = x.Alto, Pisos = Math.Max(1, x.Pisos), Techo = x.Techo == "" ? "plano" : x.Techo, Local = x.Local, Color = Tinta.Leer(x.Color, Tinta.H(0xe6dcc3)), ColorTecho = Tinta.Leer(x.ColorTecho, Tinta.H(0x7a8288)), Toldo = Tinta.Leer(x.Toldo, 0u) }; Lote(e, x.Lote); o.Obras.Add(e); }
            foreach (MuroMapa m in d.Muros) if (m.Puntos.Count > 1) o.Muros.Add(new MuroP { Tipo = m.Tipo, De = m.De, Alto = m.Alto, Color = Tinta.Leer(m.Color, Tinta.H(0xd9cfbb)), Pts = m.Puntos });
            foreach (AutoMapa a in d.Autos) o.Autos.Add(new AutoP { Pos = a.Pos, Rot = a.Rot, Color = Tinta.Leer(a.Color, Tinta.H(0xb9bcc0)), Camioneta = a.Tipo == "camioneta" });
            foreach (ArbolMapa a in d.Arboles) o.Arboles.Add(new ArbolP { Tipo = a.Tipo == "" ? "redondo" : a.Tipo, Pos = a.Pos, Alto = a.Alto, Radio = a.Radio });
            foreach (ObjetoMapa x in d.Objetos) o.Muebles.Add(new MuebleP { Id = x.Id, Tipo = x.Tipo, Pos = x.Pos, Rot = x.Rot, Luz = x.Luz, Texto = x.Calle });
            foreach (BancaMapa b in d.Bancas) o.Muebles.Add(new MuebleP { Tipo = "banca", Pos = b.Pos, Rot = b.Rot, Texto = b.Nombre });
            foreach (AficheMapa a in d.Afiches) o.Muebles.Add(new MuebleP { Tipo = "afiche", Pos = a.Pos, Texto = a.Texto });
            foreach (SalidaMapa s in d.Salidas) o.Muebles.Add(new MuebleP { Tipo = "salida", Pos = s.Pos, Texto = s.Nombre });
            foreach (PuntoMapa e in d.Puntos) o.Muebles.Add(new MuebleP { Tipo = "evento_" + e.Tipo, Pos = e.Pos, Rot = e.Rot, Texto = e.Id, Radio = e.Radio });
            foreach (EstacionamientoMapa e in d.Estacionamientos) o.Estacionamientos.Add(new EstacionP { Pos = e.Pos, Tam = e.Tam, Rot = e.Rot });
            if (j != null) Extras(o, j); return o;
        }
        /// <summary>Lo que solo está en el json. Si falta, no pasa nada.</summary>
        static void Extras(Plano o, Json j)
        {
            Dictionary<string, string> textos = new Dictionary<string, string>(); foreach (Json x in j["objetos"].Lista) if (x["texto"].Existe) textos[x["id"].S()] = x["texto"].S(); foreach (MuebleP m in o.Muebles) { string t; if (m.Id != "" && textos.TryGetValue(m.Id, out t)) m.Texto = t; }
            HashSet<string> obras = new HashSet<string>(); foreach (Json x in j["edificios"].Lista) if (x["en_obra"].B()) obras.Add(x["id"].S()); if (obras.Count > 0) foreach (ObraP e in o.Obras) if (e.Estilo == "relleno" && obras.Contains(e.Id)) e.EnObra = true;
            foreach (Json x in j["bandejones"].Lista) { List<V2> p = Ps(x["contorno"]); if (p.Count > 2) o.Bandejones.Add(p); }
            foreach (Json x in j["patios"].Lista) foreach (Json c in x["contornos"].Lista) { List<V2> p = Ps(c); if (p.Count > 2) o.Patios.Add(p); }
            foreach (Json z in j["zonas_uber"].Lista) foreach (Json a in z["accesos"].Lista) { Json k = a["caseta"], b = a["barrera"]; o.Accesos.Add(new AccesoP { Sector = z["nombre"].S(), Pos = P(b["pos"]), Rot = R(b["rot"]), Largo = b["largo"].F(11f), Caseta = P(k["pos"]), CasetaTam = T(k["tam"]), CasetaRot = R(k["rot"]), CasetaAlto = k["alto"].F(2.8f) }); }
        }
        static void Lote(ObraP e, LoteMapa l) { if (l == null) return; e.ConLote = true; e.LotePos = l.Pos; e.LoteTam = l.Tam; e.LoteRot = l.Rot; }
        /// <summary>Sin mapa.json: un pueblo mínimo con lo que diga el mundo del juego, para que igual se vea algo.</summary>
        public static Plano DeMundo(IMundo m)
        {
            Plano o = new Plano { Min = m.Min, Max = m.Max }; o.Calles.Add(new CalleP { Id = "a", Nombre = "Av. La Dehesa", Tipo = "avenida", Ancho = 13f, Vereda = 3f, Pts = new List<V2> { new V2(-14f, m.Min.Z), new V2(-14f, m.Max.Z) } });
            foreach (Lugar l in m.Lugares) o.Obras.Add(new ObraP { Id = l.Id, Nombre = l.Nombre, Tipo = l.Tipo, Estilo = "lugar", Pos = l.Pos, Tam = l.Tam, Rot = l.Rot, Alto = l.Alto, Color = Tinta.Leer(l.Color, Tinta.H(0xc0876d)), Entrada = l.Entrada });
            foreach (CasaAmigo c in m.Casas) o.Obras.Add(new ObraP { Id = c.Id, Apodo = c.Apodo, Tipo = "casa_amigo", Estilo = "casa", Forma = "casa", Techo = "cuatro_aguas", Pos = c.Pos, Tam = c.Tam, Rot = c.Rot, Alto = c.Alto, Pisos = 2, Color = Tinta.Leer(c.Color, Tinta.H(0xe9d8b8)), ColorTecho = Tinta.H(0x8a5a48), Entrada = c.Entrada, Reja = c.Reja, Indice = c.Indice, ConLote = true, LotePos = c.Pos, LoteTam = new V2(22, 23), LoteRot = c.Rot });
            return o;
        }
        /// <summary>Negativo donde manda un barrio pavimentado (centro, pueblo), positivo donde hay pasto.</summary>
        public float Dureza(V2 p) { float d = 1e4f, b = 1e4f; foreach (BarrioP k in Barrios) { bool duro = k.Estilo == "centro" || k.Estilo == "pueblo"; foreach (V2 a in k.Anclas) { float r = V2.Dist2(a, p); if (duro) { if (r < d * d) d = (float)Math.Sqrt(r); } else if (r < b * b) b = (float)Math.Sqrt(r); } } return Mate.Limitar(d - b, -40f, 40f); }
        /// <summary>Estilo del barrio más cercano: centro, pueblo, barrio, parcelas, deptos.</summary>
        public string EstiloEn(V2 p) { string e = "barrio"; float m = 1e9f; foreach (BarrioP b in Barrios) foreach (V2 a in b.Anclas) { float d = V2.Dist2(a, p); if (d < m) { m = d; e = b.Estilo; } } return e; }
    }
}
