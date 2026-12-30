using System;
using System.Diagnostics;
using System.Reflection;

namespace Cande.Pruebas
{
    [AttributeUsage(AttributeTargets.Method)] public sealed class PruebaAttribute : Attribute { }
    public static class Ver
    {
        public static void Si(bool c, string que) { if (!c) throw new Exception("FALLA: " + que); }
        public static void Cerca(float a, float b, float tol, string que) { if (Math.Abs(a - b) > tol) throw new Exception("FALLA: " + que + " (esperaba " + b + ", salió " + a + ")"); }
    }
    /// <summary>Corre todo método estático con [Prueba] que calce con el filtro. Código 1 si algo falla.</summary>
    static class Correr
    {
        static int Main(string[] args)
        {
            string filtro = args.Length > 0 ? args[0].ToLowerInvariant() : ""; int ok = 0, mal = 0;
            foreach (Type t in Assembly.GetExecutingAssembly().GetTypes()) foreach (MethodInfo m in t.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
                {
                    if (m.GetCustomAttribute<PruebaAttribute>() == null) continue; string n = t.Name + "." + m.Name; if (filtro != "" && !n.ToLowerInvariant().Contains(filtro)) continue; Stopwatch w = Stopwatch.StartNew();
                    try { m.Invoke(null, null); ok++; Console.WriteLine("  ok   " + n + "  " + w.ElapsedMilliseconds + " ms"); } catch (TargetInvocationException e) { mal++; Console.WriteLine("  MAL  " + n + "  " + e.InnerException.Message + "\n" + e.InnerException.StackTrace); }
                }
            Console.WriteLine(ok + " bien, " + mal + " mal"); return mal == 0 && ok > 0 ? 0 : 1;
        }
    }
}
