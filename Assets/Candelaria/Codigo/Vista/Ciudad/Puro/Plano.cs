using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    public sealed class CalleP { public string Id = "", Nombre = "", Tipo = "calle"; public float Ancho = 8.5f, Vereda = 2.5f; public bool Rodada = true; public List<V2> Pts = new List<V2>(); public bool Avenida { get { return Tipo == "avenida"; } } }
    public sealed class RotondaP { public V2 Pos; public float Radio, Isla; }
    public sealed class AguaP { public string Id = "", Tipo = "rio"; public float Ancho, Hondo; public List<V2> Pts = new List<V2>(), Contorno; }
    public sealed class PuenteP { public string Id = ""; public V2 Pos; public float Rot, Ancho, Largo, Alto, Baranda; public bool Rio, SeCorta; }
    public sealed class CerroP { public Caja2 Caja; public string Id = "", Nombre = ""; public float Alto; public List<V2> Contorno; public List<float> Altos = new List<float>(); public List<List<V2>> Niveles = new List<List<V2>>(); public V2 Mirador; public bool ConMirador; }
    public sealed class AreaP { public string Id = "", Tipo = ""; public List<V2> Contorno; }
    /// <summary>Todo lo que tiene techo o fachada: edificios de relleno, lugares y casas de amigos.</summary>
    public sealed class ObraP
    {
        public string Id = "", Tipo = "", Nombre = "", Estilo = "", Techo = "plano", Apodo = "", Forma = ""; public V2 Pos, Tam, Entrada, Reja, LotePos, LoteTam; public float Rot, Alto, LoteRot; public int Pisos = 1, Indice = -1; public uint Color, ColorTecho, Toldo; public bool Construccion = true, ConLote, Local;
        public List<string> Locales = new List<string>(); public string Antes = "";
    }
    public sealed class MuroP { public string Tipo = "muro", De = ""; public float Alto = 2f; public uint Color; public List<V2> Pts = new List<V2>(); }
    public sealed class AutoP { public V2 Pos; public float Rot; public uint Color; public bool Camioneta; }
    public sealed class ArbolP { public string Tipo = "redondo"; public V2 Pos; public float Alto, Radio; }
    public sealed class MuebleP { public string Tipo = "", Texto = ""; public V2 Pos; public float Rot, Radio; public bool Luz; }
    public sealed class EstacionP { public V2 Pos, Tam; public float Rot; }
    public sealed class BarrioP { public string Estilo = "centro"; public List<V2> Anclas = new List<V2>(); }

    /// <summary>Datos del pueblo ya en ejes de Unity (Z norte, rumbos en radianes). Lector propio de mapa.json: tolera que falte cualquier cosa.</summary>
    public sealed class Plano
    {
        public V2 Min = new V2(-200, -200), Max = new V2(200, 200);
        public readonly List<CalleP> Calles = new List<CalleP>(); public readonly List<RotondaP> Rotondas = new List<RotondaP>(); public readonly List<AguaP> Aguas = new List<AguaP>(); public readonly List<PuenteP> Puentes = new List<PuenteP>();
        public readonly List<CerroP> Cerros = new List<CerroP>(); public readonly List<AreaP> Parques = new List<AreaP>(); public readonly List<ObraP> Obras = new List<ObraP>(); public readonly List<MuroP> Muros = new List<MuroP>(); public readonly List<AutoP> Autos = new List<AutoP>();
        public readonly List<ArbolP> Arboles = new List<ArbolP>(); public readonly List<MuebleP> Muebles = new List<MuebleP>(); public readonly List<EstacionP> Estacionamientos = new List<EstacionP>(); public readonly List<BarrioP> Barrios = new List<BarrioP>();
        public readonly List<V2> Cruces = new List<V2>();
        /// <summary>Altura del terreno (cerros) si la sabe el mundo del juego. Si es null se calcula de los niveles.</summary>
        public Func<float, float, float> Altura;

        static V2 P(Json j) { return new V2(j[0].F(), -j[1].F()); }
        static V2 T(Json j) { return new V2(j[0].F(), j[1].F()); }
        static List<V2> Ps(Json j) { List<V2> r = new List<V2>(); foreach (Json x in j.Lista) { V2 p = P(x); if (r.Count == 0 || V2.Dist2(r[r.Count - 1], p) > 0.0004f) r.Add(p); } return r; }
        static float R(Json j) { return j.F() * Mate.PI / 180f; }

        public static Plano Leer(string json)
        {
            Json d = Json.Leer(json); Plano o = new Plano(); Json lim = d["limites"]; if (lim.Existe) { V2 a = P(lim["min"]), b = P(lim["max"]); o.Min = new V2(a.X, b.Z); o.Max = new V2(b.X, a.Z); }
            foreach (Json x in d["calles"].Lista) { CalleP c = new CalleP { Id = x["id"].S(), Nombre = x["nombre"].S(), Tipo = x["tipo"].S("calle"), Ancho = x["ancho"].F(8.5f), Vereda = x["vereda"].F(), Pts = Ps(x["puntos"]) }; c.Rodada = x["rodada"].B(c.Vereda > 0f); if (c.Pts.Count > 1) o.Calles.Add(c); }
            foreach (Json x in d["rotondas"].Lista) o.Rotondas.Add(new RotondaP { Pos = P(x["pos"]), Radio = x["radio"].F(14f), Isla = x["isla"].F(6f) });
            foreach (Json x in d["cruces"].Lista) o.Cruces.Add(P(x["pos"]));
            foreach (Json x in d["agua"].Lista) { AguaP a = new AguaP { Id = x["id"].S(), Tipo = x["tipo"].S("rio"), Ancho = x["ancho"].F(14f), Hondo = x["profundidad"].F(3f), Pts = Ps(x["puntos"]) }; if (x["contorno"].EsLista) a.Contorno = Ps(x["contorno"]); if (a.Pts.Count > 1 || a.Contorno != null && a.Contorno.Count > 2) o.Aguas.Add(a); }
            foreach (Json x in d["puentes"].Lista) o.Puentes.Add(new PuenteP { Id = x["id"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), Ancho = x["ancho"].F(13.5f), Largo = x["largo"].F(20f), Alto = x["alto"].F(0f), Baranda = x["baranda"].F(1f), Rio = x["agua"].S() == "mapocho", SeCorta = x["se_corta"].B() });
            foreach (Json x in d["cerros"].Lista)
            {
                CerroP c = new CerroP { Id = x["id"].S(), Nombre = x["nombre"].S(), Alto = x["alto"].F(30f), Contorno = Ps(x["contorno"]) }; foreach (Json n in x["niveles"].Lista) { List<V2> p = Ps(n["contorno"]); if (p.Count > 2) { c.Altos.Add(n["alto"].F()); c.Niveles.Add(p); } }
                if (x["mirador"].EsLista) { c.Mirador = P(x["mirador"]); c.ConMirador = true; } if (c.Contorno.Count > 2) o.Cerros.Add(c);
            }
            foreach (Json x in d["parques"].Lista) { AreaP a = new AreaP { Id = x["id"].S(), Tipo = x["tipo"].S("parque"), Contorno = Ps(x["contorno"]) }; if (a.Contorno.Count > 2) o.Parques.Add(a); }
            foreach (Json x in d["barrios"].Lista) { BarrioP b = new BarrioP { Estilo = x["estilo"].S("barrio"), Anclas = Ps(x["anclas"]) }; o.Barrios.Add(b); }
            foreach (Json x in d["lugares"].Lista)
            {
                ObraP e = Obra(x); e.Estilo = "lugar"; e.Construccion = x["construccion"].B(true); e.Entrada = P(x["entrada"]); e.Antes = x["antes"].S(); foreach (Json l in x["locales"].Lista) e.Locales.Add(l["nombre"].S()); o.Obras.Add(e);
            }
            int ic = 0; foreach (Json x in d["casas"].Lista) { ObraP e = Obra(x); e.Tipo = "casa_amigo"; e.Estilo = "casa"; e.Apodo = x["apodo"].S(); e.Forma = x["forma"].S("casa"); e.Entrada = P(x["entrada"]); e.Reja = P(x["reja"]); e.Indice = ic++; e.Pisos = Math.Max(1, (int)((e.Alto - 1f) / 3f)); e.Techo = e.Forma == "torre" ? "plano" : "cuatro_aguas"; o.Obras.Add(e); }
            foreach (Json x in d["edificios"].Lista) { ObraP e = Obra(x); e.Estilo = "relleno"; o.Obras.Add(e); }
            foreach (Json x in d["muros"].Lista) { MuroP m = new MuroP { Tipo = x["tipo"].S("muro"), De = x["de"].S(), Alto = x["alto"].F(2f), Color = Tinta.Leer(x["color"].S(), Tinta.H(0xd9cfbb)), Pts = Ps(x["puntos"]) }; if (m.Pts.Count > 1) o.Muros.Add(m); }
            foreach (Json x in d["autos"].Lista) o.Autos.Add(new AutoP { Pos = P(x["pos"]), Rot = R(x["rot"]), Color = Tinta.Leer(x["color"].S(), Tinta.H(0xb9bcc0)), Camioneta = x["tipo"].S() == "camioneta" });
            foreach (Json x in d["arboles"].Lista) o.Arboles.Add(new ArbolP { Tipo = x["tipo"].S("redondo"), Pos = P(x["pos"]), Alto = x["alto"].F(5f), Radio = x["radio"].F(1.8f) });
            foreach (Json x in d["objetos"].Lista) o.Muebles.Add(new MuebleP { Tipo = x["tipo"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), Luz = x["luz"].B(), Texto = x["calle"].S() });
            foreach (Json x in d["bancas"].Lista) o.Muebles.Add(new MuebleP { Tipo = "banca", Pos = P(x["pos"]), Rot = R(x["rot"]), Texto = x["nombre"].S() });
            foreach (Json x in d["afiches"].Lista) o.Muebles.Add(new MuebleP { Tipo = "afiche", Pos = P(x["pos"]), Texto = x["texto"].S() });
            foreach (Json x in d["salidas"].Lista) o.Muebles.Add(new MuebleP { Tipo = "salida", Pos = P(x["pos"]), Texto = x["nombre"].S() });
            foreach (Json x in d["eventos"].Lista) o.Muebles.Add(new MuebleP { Tipo = "evento_" + x["tipo"].S(), Pos = P(x["pos"]), Rot = R(x["rot"]), Texto = x["id"].S(), Radio = x["radio"].F(6f) });
            foreach (Json x in d["estacionamientos"].Lista) o.Estacionamientos.Add(new EstacionP { Pos = P(x["pos"]), Tam = T(x["tam"]), Rot = R(x["rot"]) });
            return o;
        }
        static ObraP Obra(Json x)
        {
            ObraP e = new ObraP { Id = x["id"].S(), Tipo = x["tipo"].S("casa"), Nombre = x["nombre"].S(), Pos = P(x["pos"]), Tam = T(x["tam"]), Rot = R(x["rot"]), Pisos = Math.Max(1, x["pisos"].I(1)), Techo = x["techo"].S("plano"), Local = x["local"].B() };
            e.Alto = x["alto"].F(e.Pisos * 3.1f + 1f); e.Color = Tinta.Leer(x["color"].S(), Tinta.H(0xe6dcc3)); e.ColorTecho = Tinta.Leer(x["color_techo"].S(), Tinta.H(0x7a8288)); e.Toldo = Tinta.Leer(x["toldo"].S(), 0u);
            Json l = x["lote"]; if (l.Existe) { e.ConLote = true; e.LotePos = P(l["pos"]); e.LoteTam = T(l["tam"]); e.LoteRot = R(l["rot"]); }
            return e;
        }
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
