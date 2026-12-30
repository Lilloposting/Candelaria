using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Cande.Vista;

namespace Cande.Pruebas
{
    /// <summary>dotnet run --project Atmosfera.csproj -- audio carpeta | visor carpeta | ciudad carpeta mapa.json | pruebas [filtro]</summary>
    public static partial class ExportarAtmosfera
    {
        public static int Main(string[] a)
        {
            string que = a.Length > 0 ? a[0] : "pruebas", dir = a.Length > 1 ? a[1] : ".";
            if (que == "pruebas") return Programa.Main(a.Length > 1 ? new[] { a[1] } : new string[0]);
            Directory.CreateDirectory(dir); if (que == "audio") Audio(dir, a.Length > 2 ? a[2] : ""); else if (que == "visor") Visor(dir);
#if CON_CIUDAD
            else if (que == "ciudad") ConCiudad(dir, a[2]);
#endif
            return 0;
        }
        static void Wav(string archivo, float[] b, int canales)
        {
            using (BinaryWriter w = new BinaryWriter(File.Create(archivo)))
            {
                int bytes = b.Length * 2; w.Write(new[] { 'R', 'I', 'F', 'F' }); w.Write(36 + bytes); w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' }); w.Write(16); w.Write((short)1); w.Write((short)canales); w.Write(Sinte.Hz); w.Write(Sinte.Hz * canales * 2); w.Write((short)(canales * 2)); w.Write((short)16); w.Write(new[] { 'd', 'a', 't', 'a' }); w.Write(bytes);
                foreach (float x in b) w.Write((short)Math.Round(Mate.Limitar(x, -1f, 1f) * 32767f));
            }
        }
        static void Audio(string dir, string filtro)
        {
            Stopwatch t = Stopwatch.StartNew(); long mu = 0; Action<string, Func<float[]>, int> uno = (n, f, c) => { if (filtro != "" && !n.Contains(filtro)) return; long a = t.ElapsedMilliseconds; float[] b = f(); mu += b.Length; long d = t.ElapsedMilliseconds - a; if (d > 60) Console.WriteLine(n + " " + d + " ms"); Wav(Path.Combine(dir, n + ".wav"), b, c); };
            foreach (InfoSonido i in BancoSonidos.Lista) for (int v = 0; v < i.Variantes; v++) { int k = v; uno("s_" + i.Clave + (i.Variantes > 1 ? "_" + v : ""), () => BancoSonidos.Crear(i.Clave, k), 1); }
            foreach (string s in BancoSonidos.Ambientes) uno("a_" + s, () => BancoSonidos.CrearAmbiente(s), 1); foreach (string s in Musica.Capas) uno("m_" + s, () => Musica.Crear(s), 2);
            List<float> v0 = new List<float>(); for (int i = 0; i < BancoVoz.Total; i++) { v0.AddRange(BancoVoz.Crear(i)); } uno("v_todas", () => v0.ToArray(), 1);
            Console.WriteLine("total " + t.ElapsedMilliseconds + " ms, " + mu * 4 / 1048576f + " MB");
        }
    }
}
