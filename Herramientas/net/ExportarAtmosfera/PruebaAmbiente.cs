using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cande.Vista;

namespace Cande.Pruebas
{
    static class PruebaAmbiente
    {
        [Prueba] static void RelojContinuo()
        {
            Clima a = Clima.En(4f, 0, 0, 0, 0); V3 d = a.DeDonde; for (float h = 4f; h < 9f; h += 0.004f)
            {
                Clima b = Clima.En(h, 0, 0, 0, 0); Ver.Si(Math.Abs(b.L.Cenit.B - a.L.Cenit.B) < 0.02f && Math.Abs(b.Arriba.R - a.Arriba.R) < 0.02f && Math.Abs(b.FuerzaLuz - a.FuerzaLuz) < 0.06f && Math.Abs(b.Densidad - a.Densidad) < 0.001f, "sin saltos a las " + h);
                if (V3.Dist(b.DeDonde, d) > 0.05f) Ver.Si(b.FuerzaLuz < 0.05f, "la luz solo salta apagada, a las " + h + " fuerza " + b.FuerzaLuz); d = b.DeDonde; Ver.Si(b.DeDonde.Y > 0.25f, "sombras con sentido a las " + h); a = b;
            }
            Ver.Si(Clima.En(4.12f, 0, 0, 0, 0).L.Noche > 0.99f && Clima.En(7.1f, 0, 0, 0, 0).L.Noche < 0.01f, "de noche a día"); Ver.Si(CicloCielo.Sol(6.8f).Y < 0f && CicloCielo.Sol(7.1f).Y > 0.05f, "el sol sale a las siete"); Ver.Si(CicloCielo.Sol(7.1f).X > 0.8f, "por el este"); Ver.Si(Clima.En(4.12f, 0, 0, 1f, 0).LuzPueblo < 0.01f, "corte de luz");
        }
        static PresupuestoLuces Pueblo(int n) { PresupuestoLuces l = new PresupuestoLuces(24); Azar a = new Azar(3); for (int i = 0; i < n; i++) l.Agregar(new FuenteLuz { Tipo = i % 5 == 0 ? TipoLuz.Letrero : TipoLuz.Foco, Pos = new V3(a.Entre(-400f, 400f), 6f, a.Entre(-400f, 400f)), Color = new TinteAire(1, 1, 1), Alcance = 18f }); return l; }
        [Prueba] static void ReparteSinSaltos()
        {
            PresupuestoLuces l = Pueblo(900); float[] antes = new float[24]; FuenteLuz[] quien = new FuenteLuz[24]; int max = 0; Stopwatch w = Stopwatch.StartNew(); int cuadros = 0;
            for (float t = 0; t < 30f; t += 1f / 60f)
            {
                V3 c = new V3(-190f + t * 12f, 1.6f, 30f * Mate.Sen(t * 0.3f)); l.Actualizar(1f / 60f, c, new V3(1, 0, 0), c); cuadros++; int n = 0; HashSet<FuenteLuz> v = new HashSet<FuenteLuz>();
                for (int k = 0; k < 24; k++) { FuenteLuz f = l.Casillas[k]; if (f != null) { n++; Ver.Si(v.Add(f), "una fuente en una sola casilla"); Ver.Si(f.Casilla == k, "casilla coincide"); } if (quien[k] == f) Ver.Si(Math.Abs(l.Peso[k] - antes[k]) < 0.08f, "sube y baja de a poco"); else Ver.Si(l.Peso[k] < 0.08f && antes[k] < 0.08f, "cambia de dueño apagada: " + antes[k] + " a " + l.Peso[k]); quien[k] = f; antes[k] = l.Peso[k]; }
                max = Math.Max(max, n);
            }
            Ver.Si(max >= 8 && max <= 24, "usa las casillas: " + max); Ver.Si(w.Elapsed.TotalMilliseconds / cuadros < 0.25, "barato: " + w.Elapsed.TotalMilliseconds / cuadros + " ms por cuadro"); 
        }
        [Prueba] static void FogonazoAlTiro() { PresupuestoLuces l = Pueblo(4000); V3 c = new V3(0, 2, 0); for (int i = 0; i < 90; i++) l.Actualizar(1f / 60f, c, new V3(0, 0, 1), c); int n = 0; foreach (FuenteLuz x in l.Casillas) if (x != null) n++; Ver.Si(n == 22, "quedan dos libres: " + n); FuenteLuz f = new FuenteLuz { Tipo = TipoLuz.Destello, Pos = new V3(3, 1, 4), Alcance = 16f }; l.Agregar(f); l.Actualizar(1f / 60f, c, new V3(0, 0, 1), c); l.Actualizar(1f / 60f, c, new V3(0, 0, 1), c); Ver.Si(f.Real > 0.9f, "prende en dos cuadros: " + f.Real); }
        [Prueba] static void LaMasCercanaSiempreAlumbra() { PresupuestoLuces l = Pueblo(900); V3 c = l.Fuentes[17].Pos - new V3(2f, 4f, 0f); for (int i = 0; i < 60; i++) l.Actualizar(1f / 60f, c, new V3(1, 0, 0), c); Ver.Si(l.Fuentes[17].Real > 0.95f, "prendida: " + l.Fuentes[17].Real); FuenteLuz f = l.Fuentes[17]; l.Quitar(f.Id); for (int i = 0; i < 60; i++) l.Actualizar(1f / 60f, c, new V3(1, 0, 0), c); Ver.Si(f.Casilla == -1 && Array.IndexOf(l.Casillas, f) < 0, "suelta la casilla al irse"); l.Cupo = 4; for (int i = 0; i < 90; i++) l.Actualizar(1f / 60f, c, new V3(1, 0, 0), c); int n = 0; foreach (FuenteLuz x in l.Casillas) if (x != null) n++; Ver.Si(n <= 4, "respeta el cupo bajo: " + n); }
        // la misma cuenta que hace el shader de URP (UberPost, DistortUV), para que la curadera no muestre el borde de la pantalla
        static void Doblar(ref float u, ref float v, in Mareo m) { float am = 1.6f * Math.Max(Math.Abs(m.Lente * 100f), 1f), th = Math.Min(160f, am) * Mate.PI / 180f, sg = 2f * (float)Math.Tan(th * 0.5f); u = (u - 0.5f) / m.Escala + 0.5f; v = (v - 0.5f) / m.Escala + 0.5f; float rx = u - 0.5f - (m.CentroX * 2f - 1f), ry = 0.85f * (v - 0.5f - (m.CentroY * 2f - 1f)), ru = (float)Math.Sqrt(rx * rx + ry * ry); if (ru < 1e-5f) return; float k = (float)Math.Atan(ru * sg) / (ru * th); u += rx * (k - 1f); v += ry * (k - 1f); }
        [Prueba] static void MareoSano()
        {
            Mareo n = Mareo.En(100f, 0f, 3f); Ver.Si(n.Lente == 0f && n.Croma == 0f && n.DobleAlfa == 0f && n.Alabeo == 0f && n.Escala == 1f, "opción en cero lo apaga"); n = Mareo.En(15f, 1f, 3f); Ver.Si(n.Nivel == 0f, "sobrio se ve normal"); float peor = 0f, corr = 0f; Mareo a = Mareo.En(100f, 1f, 0f);
            for (float t = 0; t < 60f; t += 1f / 30f) for (int c = 30; c <= 100; c += 35)
                {
                    Mareo m = Mareo.En(c, 1f, t); if (c == 100) { corr = Math.Max(corr, Math.Abs(m.Alabeo - a.Alabeo)); a = m; } Ver.Si(m.Croma <= 0.5f && m.DobleAlfa <= 0.8f && Math.Abs(m.Alabeo) < 4f, "con mesura");
                    for (int i = 0; i <= 8; i++) for (int s = 0; s < 4; s++) { float u = s < 2 ? i / 8f : s - 2, v = s < 2 ? s : i / 8f; Doblar(ref u, ref v, m); peor = Math.Max(peor, Math.Max(Math.Max(-u, u - 1f), Math.Max(-v, v - 1f))); }
                }
            Ver.Si(peor < 0.012f, "no se ve el borde: se pasa " + peor); Ver.Si(corr < 0.12f, "se mece suave " + corr);
        }
        [Prueba] static void EfectosDelContrato()
        {
            string[] contrato = "polvo, estrellas, corazones, onda, aceite, humo, chispas, teleport, pelos, notas, billetes, vapor, salpicon, confeti, grito, enojo, zzz, luz, explosion".Split(new[] { ", " }, StringSplitOptions.None); MotorParticulas m = new MotorParticulas(1400);
            foreach (string c in contrato) { m.Limpiar(); RecetasEfectos.Emitir(m, c, new V3(3, 0, 5), 0f); Ver.Si(m.N > 0, c + " saca partículas"); Ver.Si(Array.IndexOf(RecetasEfectos.Claves, c) >= 0, c + " en la lista"); for (int i = 0; i < 400; i++) m.Avanzar(1f / 60f); Ver.Si(m.N == 0, c + " se acaba"); }
            for (int i = 0; i < 300; i++) RecetasEfectos.Emitir(m, "confeti", new V3(i % 10, 0, 5), 0f); Ver.Si(m.N <= 1400, "no se pasa del tope"); m.Armar(new V3(0, 2, -5), new V3(1, 0, 0), new V3(0, 1, 0), new V3(0, 0, 1)); Ver.Si(m.Malla.N <= m.Malla.Max && m.Malla.N > 500, "malla llena " + m.Malla.N); for (int i = 0; i < m.Malla.N * 4; i++) { VerticeQuad v = m.Malla.Vs[i]; Ver.Si(!float.IsNaN(v.X + v.Y + v.Z + v.U) && v.U >= 0f && v.U <= 1f && v.V >= 0f && v.V <= 1f, "vértice sano"); }
            RecetasEfectos.Emitir(m, "no_existe", new V3(0, 0, 0), 0f);
        }
        [Prueba] static void SinBasura()
        {
            MotorParticulas m = new MotorParticulas(1400); Lluvia l = new Lluvia(1200); CapaHalos h = new CapaHalos(900) { Niebla = 1f }; PresupuestoLuces p = Pueblo(900); V3 c = new V3(0, 2, 0), x = new V3(1, 0, 0), y = new V3(0, 1, 0), z = new V3(0, 0, 1); Action paso = () => { RecetasEfectos.Emitir(m, "polvo", c, 0f); RecetasEfectos.Emitir(m, "chispas", c, 0f); m.Avanzar(1f / 60f); m.Armar(c, x, y, z); l.Armar(1f / 60f, 1f, new V2(1, 0), new TinteAire(1, 1, 1), 1f, c, x, y, z); p.Actualizar(1f / 60f, c, z, c); h.Armar(p, c, x, y, z); };
            for (int i = 0; i < 200; i++) paso(); long a = GC.GetAllocatedBytesForCurrentThread(); Stopwatch w = Stopwatch.StartNew(); for (int i = 0; i < 300; i++) paso(); long b = GC.GetAllocatedBytesForCurrentThread() - a; Ver.Si(b < 20000, "asigna " + b + " bytes en 300 cuadros"); Ver.Si(w.Elapsed.TotalMilliseconds / 300 < 2.5, "tarda " + w.Elapsed.TotalMilliseconds / 300 + " ms por cuadro"); Console.WriteLine("       " + m.N + " partículas, " + (w.Elapsed.TotalMilliseconds / 300).ToString("0.00") + " ms por cuadro, " + b + " bytes");
        }
        [Prueba] static void TexturasRapidas()
        {
            Stopwatch w = Stopwatch.StartNew(); byte[] a = AtlasEfectos.Crear(); long t1 = w.ElapsedMilliseconds; byte[] n = TexturasCielo.Nubes(256); long t2 = w.ElapsedMilliseconds; byte[] c = TexturasCielo.Cerros(4096, 128); long t3 = w.ElapsedMilliseconds; Console.WriteLine("       atlas " + t1 + ", nubes " + (t2 - t1) + ", cerros " + (t3 - t2) + " ms");
            int L = AtlasEfectos.Lado * AtlasEfectos.Pixeles; for (int f = 0; f <= AtlasEfectos.Menos; f++) { long s = 0; for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { int k = (((f / 8) * 64 + y) * L + (f % 8) * 64 + x) * 4 + 3; s += a[k]; if (x == 0 || y == 0 || x == 63 || y == 63) Ver.Si(a[k] == 0, "figura " + f + " no toca el borde"); } Ver.Si(s > 60 * 255, "figura " + f + " dibujada: " + s / 255); }
            for (int y = 0; y < 256; y++) Ver.Si(Math.Abs(n[y * 1024 + 255 * 4 + 2] - n[y * 1024 + 2]) < 60, "nubes calzan"); int alto = 0; for (int x = 0; x < 4096; x++) for (int y = 0; y < 128; y++) if (c[(y * 4096 + x) * 4 + 3] >= 128) alto = Math.Max(alto, y); Ver.Si(alto > 60 && alto < 126, "la cordillera cabe en la textura: " + alto);
        }
    }
}
