using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>
    /// Lo que le falta a la vereda: basureros, grifos, maceteros, cajas de luz, bolsas, cajas y letreros de pie cada pocos metros, y autos junto a la solera en las avenidas. Antes, Poblado pone lo grande (casas, tiendas, árboles).
    /// Se agrega a MapaDatos y no solo al dibujo, para que lo que se ve también choque: quien carga el mundo debe llamar Completar antes de crear MapaPueblo (lo hace SistemaCiudad.CargarMundo).
    /// Sale siempre igual para el mismo mapa: las máquinas de una sala no tienen que mandarse nada.
    /// </summary>
    public static class Relleno
    {
        /// <summary>Con esto parte el Id de todo lo agregado.</summary>
        public const string Marca = "x_";
        static readonly string[] Pintura = { "#a53a32", "#d8d5cc", "#3f5f7a", "#2f3640", "#4d6b57", "#c9a13b", "#7a8288", "#6d3f4a", "#b9bcc0", "#e2dfd6" };

        public static bool Listo(MapaDatos d) { for (int i = d.Objetos.Count - 1; i >= 0; i--) if (d.Objetos[i].Id.StartsWith(Marca, StringComparison.Ordinal)) return true; return false; }

        sealed class Sitio
        {
            const float L = 16f; readonly Dictionary<int, List<V3>> g = new Dictionary<int, List<V3>>(); static int K(int x, int z) { return (x + 2048) * 4096 + z + 2048; }
            /// <summary>Marca un círculo que no se puede usar. Y guarda el radio.</summary>
            public void Poner(V2 p, float r) { int k = K((int)Math.Floor(p.X / L), (int)Math.Floor(p.Z / L)); List<V3> l; if (!g.TryGetValue(k, out l)) g[k] = l = new List<V3>(); l.Add(new V3(p.X, r, p.Z)); }
            public bool Libre(V2 p, float r)
            {
                int cx = (int)Math.Floor(p.X / L), cz = (int)Math.Floor(p.Z / L); for (int z = cz - 1; z <= cz + 1; z++) for (int x = cx - 1; x <= cx + 1; x++) { List<V3> l; if (!g.TryGetValue(K(x, z), out l)) continue; for (int i = 0; i < l.Count; i++) { float dx = l[i].X - p.X, dz = l[i].Z - p.Z, m = l[i].Y + r; if (dx * dx + dz * dz < m * m) return false; } }
                return true;
            }
        }

        public static void Completar(MapaDatos d)
        {
            if (d == null || Listo(d)) return; Poblado.Agregar(d); Plano pl = Plano.De(d, null); Campo c = new Campo(pl); Huellas k = new Huellas(pl.Obras); Azar az = new Azar(4107); Sitio chico = new Sitio(), auto = new Sitio(); int n = 0;
            // lo que ya está puesto (con lo grande de Poblado) y las pasadas que tienen que quedar libres
            foreach (ObjetoMapa o in d.Objetos) { chico.Poner(o.Pos, o.Tipo == "paradero" ? 3.2f : o.Tipo == "contenedor" || o.Tipo == "quiosco" ? 1.6f : 0.9f); if (o.Tipo == "paradero") auto.Poner(o.Pos, 11f); else if (o.Tipo == "semaforo") auto.Poner(o.Pos, 7f); }
            foreach (BancaMapa b in d.Bancas) chico.Poner(b.Pos, 1.8f); foreach (AficheMapa a in d.Afiches) chico.Poner(a.Pos, 1.8f);
            foreach (Lugar l in d.Lugares) { chico.Poner(l.Entrada, 3.4f); chico.Poner(l.Acceso, 3.4f); auto.Poner(l.Acceso, l.Id == "candelaria" ? 15f : 7f); }
            foreach (CasaAmigo h in d.Casas) { chico.Poner(h.Acceso, 4f); chico.Poner(h.Reja, 4f); auto.Poner(h.Acceso, 7f); }
            foreach (EstacionamientoMapa e in d.Estacionamientos) { chico.Poner(e.Acceso, 4.5f); auto.Poner(e.Acceso, 9f); }
            foreach (PuntoMapa e in d.Puntos) { chico.Poner(e.Pos, 3f); auto.Poner(e.Pos, 13f); } foreach (SalidaMapa e in d.Salidas) auto.Poner(e.Pos, 15f); foreach (CruceMapa e in d.Cruces) auto.Poner(e.Pos, 13f);
            foreach (AutoMapa a in d.Autos) auto.Poner(a.Pos, 3.4f); foreach (RampaMapa r in d.Rampas) chico.Poner(r.Pos, 3f); foreach (MuroMapa m in d.Muros) if (m.De.StartsWith("zona", StringComparison.Ordinal)) { chico.Poner(m.Puntos[0], 4f); chico.Poner(m.Puntos[m.Puntos.Count - 1], 4f); }
            for (int i = 0; i < pl.Calles.Count; i++)
            {
                CalleP q = pl.Calles[i]; if (!q.Rodada || q.Vereda < 2f) continue; for (int j = 1; j < q.Pts.Count; j++)
                {
                    V2 a = q.Pts[j - 1], u = (q.Pts[j] - a).Normal; float l = V2.Dist(q.Pts[j], a); for (int lado = -1; lado <= 1; lado += 2)
                    {
                        V2 fuera = u.Derecha * lado; float rum = Mate.Rumbo(fuera * -1f);
                        for (float s = az.Entre(5f, 12f); s < l - 4f;)
                        {
                            V2 e = a + u * s; string est = pl.EstiloEn(e); bool denso = est == "centro" || est == "pueblo"; s += denso ? az.Entre(6f, 12.5f) : est == "parcelas" ? az.Entre(26f, 46f) : az.Entre(13f, 26f); if (c.CercaPuente(e, 1f)) continue;
                            float t = az.F(); string tipo = denso ? (t < 0.20f ? "basurero" : t < 0.32f ? "grifo" : t < 0.52f ? "macetero" : t < 0.64f ? "caja_luz" : t < 0.76f ? "bolsas" : t < 0.87f ? "letrero_pie" : "") : t < 0.20f ? "basurero" : t < 0.40f ? "grifo" : t < 0.52f ? "caja_luz" : t < 0.70f ? "bolsas" : t < 0.82f ? "cajas" : "";
                            if (tipo == "") continue; float an = tipo == "macetero" ? 0.75f : tipo == "caja_luz" ? 0.62f : tipo == "cajas" ? 0.7f : 0.58f, r = tipo == "macetero" || tipo == "cajas" ? 1.0f : 0.6f; V2 p = e + fuera * (q.Ancho * 0.5f + an); float fa, fv; c.Calles(p, out fa, out fv); int cual; if (fa < 0.35f || fv > -1.4f || c.Otras(p, i) < 3.5f || c.Agua(p, out cual) < 1f || !chico.Libre(p, r) || k.Hay(p)) continue;
                            chico.Poner(p, r); d.Objetos.Add(new ObjetoMapa { Id = Marca + tipo + "_" + n++, Tipo = tipo, Pos = p, Rot = rum, Calle = q.Nombre });
                        }
                        if (!q.Avenida) continue; // en las calles angostas ya vienen en el mapa
                        for (float s = az.Entre(12f, 24f); s < l - 10f;)
                        {
                            V2 e = a + u * s; string est = pl.EstiloEn(e); bool denso = est == "centro" || est == "pueblo"; s += denso ? az.Entre(13f, 30f) : az.Entre(40f, 85f); if (c.CercaPuente(e, 5f)) continue; V2 p = e + fuera * (q.Ancho * 0.5f - 1.15f); float fa, fv; c.Calles(p, out fa, out fv); int cual;
                            if (fa > -0.95f || c.Otras(p, i) < 6f || c.Agua(p, out cual) < 4f || !auto.Libre(p, 3f)) continue; auto.Poner(p, 3f); V2 mira = lado > 0 ? u : u * -1f; // mira hacia donde anda el tránsito de su pista
                            d.Autos.Add(new AutoMapa { Id = Marca + "auto_" + n++, Pos = p, Rot = Mate.Rumbo(mira), Color = Pintura[az.Entre(0, Pintura.Length)], Tipo = az.Prob(0.28f) ? "camioneta" : "auto", Donde = "calle" });
                        }
                    }
                }
            }
        }
    }
}
