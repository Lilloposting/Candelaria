using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Cande.Vista;

namespace Cande.Pruebas
{
    /// <summary>El cielo de noche: estrellas, vía láctea, fugaces y cómo se apaga todo al amanecer. Lo que se ve se mira con "Atmosfera.csproj -- visor" y sacar.js.</summary>
    static class PruebaCielo
    {
        const float Grado = Mate.PI / 180f;

        [Prueba] static void FugacesDeVezEnCuando()
        {
            // una noche entera: 13 minutos de 4:07 a 7:00
            float noche = (Reglas.HoraSol - Reglas.HoraInicio) / Reglas.HorasPorSegundo; int[] semillas = { 1, 7, 42, 1234, -99 }; int total = 0;
            foreach (int s in semillas)
            {
                int n = 0; float fin = -99f, primera = -1f; Fugaz antes = new Fugaz();
                for (float t = 0f; t < noche; t += 1f / 30f)
                {
                    Fugaz f = CieloNocturno.En(t, s, 1f); if (f.Brillo <= 0f) { antes = f; continue; }
                    if (antes.Brillo <= 0f) { n++; if (primera < 0f) primera = t; Ver.Si(t - fin > 7.5f, "dos fugaces seguidas a los " + t + " s"); }
                    Ver.Si(t >= 60f, "nada en el primer minuto de la noche: " + t); Ver.Si(f.Avance >= 0f && f.Avance <= 1f, "avance de 0 a 1");
                    float de = CieloNocturno.Altura(f.Desde), a = CieloNocturno.Altura(f.Hasta), largo = (float)Math.Acos(Mate.Limitar(f.Desde.X * f.Hasta.X + f.Desde.Y * f.Hasta.Y + f.Desde.Z * f.Hasta.Z, -1f, 1f)) / Grado;
                    Ver.Si(de >= 19.9f && de <= 52.1f, "parte entre 20 y 52 grados: " + de); Ver.Si(a > 5f, "no se mete bajo el horizonte: " + a); Ver.Si(a < de, "cae, no sube"); Ver.Si(largo > 3f && largo < 34f, "largo de " + largo + " grados");
                    Ver.Si(f.Dura >= 0.5f && f.Dura <= 1.9f, "dura " + f.Dura + " s"); Ver.Si(Math.Abs(f.Desde.Largo - 1f) < 1e-3f && Math.Abs(f.Hasta.Largo - 1f) < 1e-3f, "direcciones unitarias");
                    Fugaz g = CieloNocturno.En(t, s, 1f); Ver.Si(g.Desde.X == f.Desde.X && g.Avance == f.Avance, "la misma en todos los clientes"); fin = t; antes = f;
                }
                Ver.Si(n >= 8 && n <= 26, "semilla " + s + ": " + n + " fugaces en la noche"); Ver.Si(primera >= 65f, "la primera después del minuto: " + primera); total += n;
            }
            Console.WriteLine("       " + total / semillas.Length + " fugaces por noche en promedio");
            // otra semilla, otra noche
            int iguales = 0; for (float t = 70f; t < 700f; t += 0.5f) { Fugaz a = CieloNocturno.En(t, 1, 1f), b = CieloNocturno.En(t, 2, 1f); if (a.Brillo > 0f && b.Brillo > 0f && Math.Abs(a.Desde.X - b.Desde.X) < 1e-4f) iguales++; } Ver.Si(iguales == 0, "cada noche las suyas");
        }

        [Prueba] static void SinFugazConNieblaLluviaNiAlba()
        {
            float noche = (Reglas.HoraSol - Reglas.HoraInicio) / Reglas.HorasPorSegundo;
            foreach (float[] c in new[] { new[] { 4.5f, 0f, 1f }, new[] { 4.5f, 1f, 0f }, new[] { 6.4f, 0f, 0f }, new[] { 6.9f, 0f, 0f } })
            {
                float vis = Clima.En(c[0], c[1], c[2], 0f, 0f).Estrellas; int n = 0; for (float t = 0f; t < noche; t += 0.1f) if (CieloNocturno.En(t, 3, vis).Brillo > 0f) n++;
                Ver.Si(n == 0, "hora " + c[0] + " lluvia " + c[1] + " niebla " + c[2] + ": estrellas " + vis + ", fugaces " + n);
            }
            Ver.Si(Clima.En(4.5f, 0f, 0f, 0f, 0f).Estrellas > 0.9f, "de noche se ven");
        }

        [Prueba] static void ViaLacteaAlSur()
        {
            V3 p = CieloNocturno.ViaPolo, c = CieloNocturno.ViaCentro; Ver.Si(Math.Abs(p.Largo - 1f) < 1e-4f && Math.Abs(c.Largo - 1f) < 1e-4f, "unitarios"); Ver.Si(Math.Abs(p.X * c.X + p.Y * c.Y + p.Z * c.Z) < 1e-4f, "el centro está en la banda");
            float rumbo = (float)Math.Atan2(c.X, c.Z) / Grado, alto = CieloNocturno.Altura(c); Ver.Si(rumbo > 95f && rumbo < 160f, "el centro al sureste, por la cordillera: " + rumbo); Ver.Si(alto > 11.5f && alto < 25f, "y encima de los cerros (tapan hasta 11): " + alto);
            float cima = 90f - (float)Math.Asin(p.Y) / Grado; Ver.Si(cima > 25f && cima < 60f, "la banda sube a " + cima + " grados: se ve sin mirar para arriba");
            // brilla con la noche cerrada, se va antes que las estrellas, casi no está con niebla o lluvia y luce con el corte de luz
            Clima n = Clima.En(4.2f, 0, 0, 0, 0); Ver.Si(n.Via > 0.95f, "noche cerrada " + n.Via); Ver.Si(Clima.En(6.05f, 0, 0, 0, 0).Via < 0.25f && Clima.En(6.62f, 0, 0, 0, 0).Via < 0.01f && Clima.En(7.1f, 0, 0, 0, 0).Via == 0f, "se va al aclarar");
            Ver.Si(Clima.En(4.2f, 0, 1f, 0, 0).Via < 0.06f && Clima.En(4.2f, 1f, 0, 0, 0).Via < 0.04f, "niebla y lluvia la tapan"); Ver.Si(Clima.En(4.2f, 0, 0, 1f, 0).Via > n.Via * 1.5f, "con el corte se ve más");
            float a = 2f; for (float h = 4.1f; h < 7.5f; h += 0.01f) { float v = Clima.En(h, 0, 0, 0, 0).Via, e = Clima.En(h, 0, 0, 0, 0).Estrellas; Ver.Si(v <= a + 1e-5f, "nunca vuelve a subir: " + h); Ver.Si(v <= e + 1e-5f, "nunca más que las estrellas"); a = v; }
        }

        // ---- espejo en C# del reparto de estrellas de CandeCielo.shader (Cara y Capa), para contar cuántas hay y dónde ----
        static float Frac(float x) { return x - (float)Math.Floor(x); }
        static void Azar3(float x, float y, float z, out float a, out float b, out float c)
        {
            x = Frac(x * 0.1031f); y = Frac(y * 0.1030f); z = Frac(z * 0.0973f); float d = x * (y + 33.33f) + y * (x + 33.33f) + z * (z + 33.33f); x += d; y += d; z += d;
            a = Frac((x + y) * z); b = Frac((x + x) * y); c = Frac((y + x) * x);
        }
        static readonly float[][] capas = { new[] { 172f, 0.08f }, new[] { 118f, 0.045f }, new[] { 41f, 0.085f } };
        /// <summary>Recorre cada celda de cada cara: devuelve las estrellas de una capa (sin la vía láctea) sobre el horizonte, y cuántas caen en el centro y en las orillas de las caras.</summary>
        static int Contar(int capa, out int centro, out float celdasCentro, out int orilla, out float celdasOrilla)
        {
            float n = capas[capa][0], p = capas[capa][1]; int total = 0; centro = orilla = 0; celdasCentro = celdasOrilla = 0f;
            for (int cara = 0; cara < 6; cara++)
                for (int j = 0; j < (int)n; j++) for (int i = 0; i < (int)n; i++)
                    {
                        int eje = cara / 2; float signo = cara % 2 == 0 ? -1f : 1f, id = 1.5f + 2f * eje + signo * 0.5f, wx = (i + 0.5f) / n * 2f - 1f, wy = (j + 0.5f) / n * 2f - 1f, ux = (float)Math.Tan(wx * Mate.PI / 4f), uy = (float)Math.Tan(wy * Mate.PI / 4f);
                        V3 d = eje == 0 ? new V3(signo, ux, uy) : eje == 1 ? new V3(ux, signo, uy) : new V3(ux, uy, signo); d = d.Normal; if (d.Y < 0.05f) continue;
                        // ángulo sólido de la celda: en el centro de la cara y cerca de las esquinas no puede variar mucho
                        float r2 = 1f + ux * ux + uy * uy, sol = (float)Math.Pow(r2, -1.5) * (1f + ux * ux) * (1f + uy * uy); bool enCentro = Math.Abs(wx) < 0.3f && Math.Abs(wy) < 0.3f, enOrilla = Math.Abs(wx) > 0.8f && Math.Abs(wy) > 0.8f;
                        if (enCentro) celdasCentro += sol; if (enOrilla) celdasOrilla += sol;
                        float a, b, c; Azar3(i, j, id * 7.31f + n, out a, out b, out c); if (a > p) continue; total++; if (enCentro) centro++; if (enOrilla) orilla++;
                    }
            return total;
        }

        [Prueba] static void CieloLlenoYParejo()
        {
            int todas = 0; for (int k = 0; k < 3; k++)
            {
                int c, o; float sc, so; int n = Contar(k, out c, out sc, out o, out so); todas += n; float dc = c / sc, dor = o / so;
                Ver.Si(Math.Abs(dc / dor - 1f) < (k == 2 ? 0.9f : 0.45f), "capa " + k + ": igual de densa en el centro y en las esquinas de las caras (" + dc + " y " + dor + ")"); Console.WriteLine("       capa " + k + ": " + n + " estrellas sobre el horizonte");
            }
            Ver.Si(todas > 6000 && todas < 20000, "miles de estrellas: " + todas); int g, x; float y, z; int grandes = Contar(2, out g, out y, out x, out z); Ver.Si(grandes > 200 && grandes < 800, "pocas grandes: " + grandes);
        }

        static string Archivo(string cual) { DirectoryInfo d = new DirectoryInfo(Directory.GetCurrentDirectory()); while (d != null && !File.Exists(Path.Combine(d.FullName, cual))) d = d.Parent; if (d == null) d = new DirectoryInfo(AppContext.BaseDirectory); while (d != null && !File.Exists(Path.Combine(d.FullName, cual))) d = d.Parent; Ver.Si(d != null, "no encuentro " + cual); return File.ReadAllText(Path.Combine(d.FullName, cual)); }

        [Prueba] static void ShaderConectado()
        {
            string s = Archivo("Assets/Candelaria/Resources/Shaders/CandeCielo.shader"), sis = Archivo("Assets/Candelaria/Codigo/Vista/Atmosfera/SistemaAtmosfera.cs"), vis = Archivo("Herramientas/net/ExportarAtmosfera/ExportarVisor.cs");
            int a = s.IndexOf("//@puro", StringComparison.Ordinal), b = s.IndexOf("//@fin", StringComparison.Ordinal); Ver.Si(a > 0 && b > a, "marcas del visor"); string puro = s.Substring(a, b - a);
            // el visor pasa ese pedazo a GLSL con unos #define: nada que exista solo en HLSL
            foreach (string malo in new[] { "rcp(", "mul(", "half", "any(", "all(", "fmod(", "static const", "[unroll]", "[branch]", "#if" }) Ver.Si(!puro.Contains(malo), "el visor no entiende " + malo);
            Ver.Si(!Regex.IsMatch(puro, @"\b(float[234])\s*\(\s*[-0-9.]+\s*\)"), "sin float3(x) de un solo número: GLSL lo acepta, pero mejor explícito");
            foreach (string u in new[] { "_Via", "_ViaCentro", "_Fugaz", "_FugazFin", "_Croma", "_Lente1", "_Lente2" })
            {
                Ver.Si(Regex.IsMatch(s, @"\n\s*" + u + @"\s*\("), u + " en Properties"); Ver.Si(Regex.IsMatch(s, @"float4[^;]*\b" + u + @"\b[^;]*;"), u + " en el CBUFFER"); Ver.Si(sis.Contains("\"" + u + "\""), "SistemaAtmosfera pone " + u); Ver.Si(vis.Contains("\\\"" + u + "\\\""), "el visor recibe " + u);
            }
            Ver.Si(Archivo("Assets/Candelaria/Resources/Shaders/CandeDoble.shader").Contains("SampleSceneDepth"), "la doble visión no dobla el cielo");
        }

        // DistortUV de URP con los números de Mareo.ParaUrp
        static void Urp(float[] p, ref float u, ref float v)
        {
            if (p[7] == 0f) return; u = (u - 0.5f) * p[6] + 0.5f; v = (v - 0.5f) * p[6] + 0.5f; float rx = p[2] * (u - 0.5f - p[0]), ry = p[3] * (v - 0.5f - p[1]), ru = (float)Math.Sqrt(rx * rx + ry * ry); if (ru < 1e-6f) return;
            float k = p[7] > 0f ? (float)Math.Tan(ru * p[4]) / (ru * p[5]) : p[4] * (float)Math.Atan(ru * p[5]) / ru; u += rx * (k - 1f); v += ry * (k - 1f);
        }
        [Prueba] static void LenteComoUrp()
        {
            // los mismos números que arma URP (UberPostProcessPass.CalcLensDistortionParams) a mano para un caso
            float[] p = new float[8]; Mareo.ParaUrp(true, -0.25f, 0.55f, 0.45f, 1f, 0.85f, 1.06f, p); float th = 40f * Grado;
            Ver.Cerca(p[0], 0.1f, 1e-5f, "centro x"); Ver.Cerca(p[1], -0.1f, 1e-5f, "centro y"); Ver.Cerca(p[3], 0.85f, 1e-6f, "eje y"); Ver.Cerca(p[4], 1f / th, 1e-4f, "theta al revés si es negativa"); Ver.Cerca(p[5], 2f * (float)Math.Tan(th / 2f), 1e-5f, "sigma"); Ver.Cerca(p[6], 1f / 1.06f, 1e-6f, "escala"); Ver.Cerca(p[7], -25f, 1e-4f, "intensidad");
            Mareo.ParaUrp(false, -0.25f, 0.5f, 0.5f, 1f, 0.85f, 1f, p); float u = 0.3f, v = 0.8f; Urp(p, ref u, ref v); Ver.Si(u == 0.3f && v == 0.8f, "apagada no mueve nada");
            // con la curadera fuerte, la pantalla doblada no muestra el borde (lo mismo que mide PruebaAmbiente.MareoSano)
            for (float t = 0f; t < 30f; t += 0.37f) { Mareo m = Mareo.En(95f, 1f, t); Mareo.ParaUrp(true, m.Lente, m.CentroX, m.CentroY, 1f, 0.85f, m.Escala, p); for (int i = 0; i <= 8; i++) { float a = i / 8f, b = 0f; Urp(p, ref a, ref b); Ver.Si(a > -0.02f && a < 1.02f && b > -0.02f, "borde de abajo a los " + t + ": " + a + ", " + b); } }
        }
    }
}
