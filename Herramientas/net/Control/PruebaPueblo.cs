#if CON_MAPA
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Cande.Puro;

namespace Cande.Pruebas
{
    /// <summary>La cámara paseando por el pueblo de verdad, con el movimiento de verdad (Movimiento.Paso). Solo con el módulo mapa en el árbol.</summary>
    static class PruebaPueblo
    {
        const float Dt = 1f / 60f;
        static string Json() { string d = AppContext.BaseDirectory; for (int i = 0; i < 12 && d != null; i++, d = Path.GetDirectoryName(d)) { string f = Path.Combine(d, "Assets/Candelaria/Resources/Datos/mapa.json"); if (File.Exists(f)) return File.ReadAllText(f); } return File.ReadAllText(Environment.GetEnvironmentVariable("CANDE_MAPA") ?? "../../Assets/Candelaria/Resources/Datos/mapa.json"); }
        static MapaPueblo pueblo; static MapaPueblo Pueblo() { return pueblo ?? (pueblo = MapaPueblo.Leer(Json())); }

        /// <summary>Corre por la ruta de a hasta b mirando para todos lados. Devuelve los segundos que tomó.</summary>
        static float Pasear(IMundo w, V3 p, List<V2> ruta, System.Random r, Orbita o, Cuenta c, float giro)
        {
            EstadoMov m = new EstadoMov { Pos = p, Pila = 100f, EnSuelo = true, Estado = Estado.DePie }; ParamMov pm = ParamMov.Normal; pm.PilaInfinita = true; int k = 0; float acum = 0f, t = 0f, gd = 0f, gc = 0f, lejos = 0f; V3 antes = m.Pos, relAntes = new V3(0, 0, 0); ushort seq = 0;
            while (k < ruta.Count && t < 240f)
            {
                V2 d = ruta[k] - m.Pos.XZ; if (d.Largo < 1.2f) { k++; lejos = 0f; continue; } lejos += Dt; if (lejos > 12f) { k++; lejos = 0f; } acum += Dt; t += Dt;
                while (acum >= Reglas.Dt) { acum -= Reglas.Dt; antes = m.Pos; Entrada e = new Entrada { Seq = seq++, Mover = d.Normal, Botones = Boton.Correr | (m.Vel.XZ.Largo < 1f && seq % 40 < 20 ? Boton.Saltar : 0) }; Movimiento.Paso(ref m, e, pm, w); if (m.Estado == Estado.Flop) m.Estado = Estado.DePie; }
                V3 ve = V3.Mezcla(antes, m.Pos, acum / Reglas.Dt); if ((int)(t * 60f) % 50 == 0) { gd = ((float)r.NextDouble() - 0.5f) * giro; gc = ((float)r.NextDouble() - 0.5f) * giro * 0.3f; } o.Girar(gd * Dt, gc * Dt);
                if (giro == 0f) o.Guinada = Mate.Amort(o.Guinada, o.Guinada + Mate.DifAngulo(o.Guinada, m.Rumbo), 2f, Dt);
                c.Reloj.Start(); o.Paso(Dt, new Mirado { Pos = ve, Pose = m.Estado, Rumbo = m.Rumbo, Rapidez = m.Vel.XZ.Largo }, w, 62f, new V3(0, 0, 0), 0f); c.Reloj.Stop();
                c.Anotar(o, w, ve, giro != 0f || t < 0.5f ? 99f : V3.Dist(o.Ojo - ve, relAntes), t > Dt * 1.5f); relAntes = o.Ojo - ve;
            }
            return t;
        }
        sealed class Cuenta
        {
            public readonly Stopwatch Reloj = new Stopwatch(); public int N, Metida, Tapada, Bajo, Corta, Encima, Tirones; public string Donde = ""; double brazo;
            public void Anotar(Orbita o, IMundo w, V3 p, float dif, bool yaPartio = true)
            {
                N++; brazo += o.Brazo; V3 u = new V3(0f, 0.03f, 0f); if (!w.Ve(o.Ojo, o.Ojo + u)) { Metida++; Donde += " metida " + o.Ojo; } if (!w.Ve(o.Foco + new V3(0, 1.5f, 0), o.Ojo) && !w.Ve(p + new V3(0, 1.5f, 0), o.Ojo)) { Tapada++; if (Tapada < 4) Donde += " tapada ojo " + o.Ojo + " monito " + p; } if (o.Ojo.Y < w.Suelo(o.Ojo.X, o.Ojo.Z, o.Foco.Y) + 0.1f) { Bajo++; if (Bajo < 4) Donde += " bajo tierra " + o.Ojo; }
                if (o.Corto && yaPartio && N > 1) { Corta++; Donde += " corta en " + p; } if (o.Ojo.Y < p.Y + 1.7f && (o.Ojo.XZ - p.XZ).Largo < 0.45f) Encima++; if (dif < 50f && dif > 0.25f) { Tirones++; if (Tirones < 6) Donde += " tirón de " + dif.ToString("0.00") + " en " + p; }
            }
            public string Texto(string t) { return "       " + t + ": " + N + " cuadros, brazo medio " + (brazo / N).ToString("0.00") + " m, " + (Reloj.Elapsed.TotalMilliseconds * 1000.0 / N).ToString("0") + " us por cuadro, tirones " + Tirones + ", encima " + Encima + Donde; }
        }
        static void Bien(Cuenta c) { Ver.Si(c.Metida == 0, "dentro de un muro " + c.Metida + c.Donde); Ver.Si(c.Tapada <= c.N / 2000, "tapada " + c.Tapada + c.Donde); Ver.Si(c.Bajo == 0, "bajo tierra " + c.Bajo + c.Donde); Ver.Si(c.Encima <= c.N / 1000, "encima del monito " + c.Encima); Ver.Si(c.Corta == 0, "corta sin teletransporte " + c.Corta); }

        [Prueba] static void DeCandelariaALasCasas()
        {
            MapaPueblo w = Pueblo(); V2 ini = w.BuscarLugar("candelaria").Acceso; System.Random r = new System.Random(2); Cuenta calma = new Cuenta(), loca = new Cuenta(); List<V2> ruta = new List<V2>(); int n = 0;
            foreach (CasaAmigo c in w.Casas) { if (c.Lejos || c.Afuera || n++ > 9) continue; w.Ruta(ini, c.Acceso, ruta, ModoRuta.Calle); Orbita o = new Orbita(); Pasear(w, ini.Con(w.Suelo(ini.X, ini.Z, 2f)), ruta, r, o, n % 2 == 0 ? calma : loca, n % 2 == 0 ? 0f : 240f); }
            Console.WriteLine(calma.Texto("mirando adelante")); Console.WriteLine(loca.Texto("mirando a todos lados")); Bien(calma); Bien(loca);
        }
        [Prueba] static void PorDondeSea()
        {
            MapaPueblo w = Pueblo(); System.Random r = new System.Random(9); Cuenta c = new Cuenta(); List<V2> ruta = new List<V2>(); V2 a = w.BuscarLugar("candelaria").Acceso; for (int i = 0; i < 14; i++) { V2 b = w.Caminable(new V2(w.Min.X + (float)r.NextDouble() * (w.Max.X - w.Min.X), w.Min.Z + (float)r.NextDouble() * (w.Max.Z - w.Min.Z))); a = w.Caminable(a); w.Ruta(a, b, ruta, ModoRuta.Libre); Orbita o = new Orbita(); Pasear(w, a.Con(w.Suelo(a.X, a.Z, 2f)), ruta, r, o, c, i % 2 == 0 ? 0f : 300f); a = b; }
            Console.WriteLine(c.Texto("por patios, cerros y canal")); Bien(c);
        }
        static void Adentro(string que, IMundo w, V2 centro, float piso, float mx, float mz, float alto)
        {
            System.Random r = new System.Random(6); Orbita o = new Orbita(); Cuenta c = new Cuenta(); V3 p = new V3(centro.X, piso, centro.Z); while (!w.Libre(p, Reglas.Radio, Reglas.Alto)) p = new V3(centro.X + ((float)r.NextDouble() - 0.5f) * mx, piso, centro.Z + ((float)r.NextDouble() - 0.5f) * mz); V2 d = new V2(0, 1); float gd = 0f, gc = 0f; Choque ch;
            for (int i = 0; i < 12000; i++)
            {
                if (i % 45 == 0) { d = Mate.Dir((float)r.NextDouble() * 6.28f); gd = ((float)r.NextDouble() - 0.5f) * 260f; gc = ((float)r.NextDouble() - 0.5f) * 90f; } p = w.Mover(p, (d * (3.2f * Dt)).Con(0f), Reglas.Radio, Reglas.Alto, out ch); p.Y = w.Suelo(p.X, p.Z, p.Y); o.Girar(gd * Dt, gc * Dt); c.Reloj.Start(); o.Paso(Dt, new Mirado { Pos = p, Rapidez = 3.2f }, w, 62f, new V3(0, 0, 0), 0f); c.Reloj.Stop(); c.Anotar(o, w, p, 99f);
                Ver.Si(Math.Abs(o.Ojo.X - centro.X) < mx - 0.08f && Math.Abs(o.Ojo.Z - centro.Z) < mz - 0.08f && o.Ojo.Y < piso + alto - 0.08f, que + ": se salió de la pieza, ojo " + o.Ojo + " monito " + p);
            }
            Console.WriteLine(c.Texto(que)); Bien(c);
        }
#if CON_HUB
        [Prueba] static void AdentroDeLaDisco() { MundoConHub w = new MundoConHub(Pueblo()); Adentro("la disco", w, w.Centro, MedidasHub.Piso, MedidasHub.MedioX, MedidasHub.MedioZ, MedidasHub.Alto); V3 a, b; for (int i = 0; i < 900; i++) { TomasLentas.Pista(w.Centro, MedidasHub.Piso, i * 0.1f, out a, out b); Ver.Si(w.Libre(a, 0.25f, 0.3f) && w.Ve(a, b), "la toma de la disco choca con algo " + a); } }
#endif
#if CON_INTERIORES
        [Prueba] static void AdentroDeLosLocales()
        {
            MundoConInteriores w = new MundoConInteriores(Pueblo()); List<PlanoInterior> ya = new List<PlanoInterior>(); foreach (LocalInterior l in w.Locales) { if (ya.Contains(l.Plano)) continue; ya.Add(l.Plano); Adentro(l.Plano.Nombre, w, l.Centro, l.Piso, l.Plano.MedioX, l.Plano.MedioZ, l.Plano.Alto); }
        }
#endif
        [Prueba] static void ElMenuNoChocaConNada() { MapaPueblo w = Pueblo(); Lugar l = w.BuscarLugar("candelaria"); V3 a, b; int mal = 0; string donde = ""; for (int i = 0; i < 1800; i++) { TomasLentas.Frente(l, i * 0.1f, out a, out b); a.Y += w.Suelo(a.X, a.Z, 0.5f); if (!w.Libre(a, 0.3f, 0.3f)) { mal++; donde = a.ToString(); } } Ver.Si(mal == 0, "la toma del menú choca " + mal + " veces, por ejemplo en " + donde); }
    }
}
#endif
