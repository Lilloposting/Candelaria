using System;
using System.Collections.Generic;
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

    /// <summary>dotnet run -- simular [noches] [semilla] [hilos]: juega noches completas y las resume. dotnet run -- [filtro]: corre todo método estático con [Prueba]. Código 1 si algo falla.</summary>
    public static class Programa
    {
        public static int Main(string[] args)
        {
#if !SIN_NOCHES
            if (args.Length > 0 && args[0] == "caos") { MedidorCaos.Mostrar(args.Length > 1 ? int.Parse(args[1]) : 24, args.Length > 2 ? int.Parse(args[2]) : 4, args.Length > 3 && args[3] == "d", args.Length > 4 ? int.Parse(args[4]) : 7000); return 0; }
            if (args.Length > 0 && args[0] == "simular") return Simulador.Consola(args);
            if (args.Length > 0 && args[0] == "quests") { MedidorQuests.Mostrar(args.Length > 1 ? int.Parse(args[1]) : 12, args.Length > 2 ? int.Parse(args[2]) : 2); return 0; }
#endif
            string filtro = args.Length > 0 ? args[0].ToLowerInvariant() : ""; int ok = 0, mal = 0;
            foreach (Type t in Assembly.GetExecutingAssembly().GetTypes()) foreach (MethodInfo m in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (m.GetCustomAttribute<PruebaAttribute>() == null) continue; string n = t.Name + "." + m.Name; if (filtro != "" && !n.ToLowerInvariant().Contains(filtro)) continue;
                    Stopwatch w = Stopwatch.StartNew();
                    try { m.Invoke(null, null); ok++; Console.WriteLine("  ok   " + n + "  " + w.ElapsedMilliseconds + " ms"); }
                    catch (TargetInvocationException e) { mal++; Console.WriteLine("  MAL  " + n + "  " + e.InnerException.Message + "\n" + e.InnerException.StackTrace); }
                }
            Console.WriteLine(ok + " bien, " + mal + " mal"); return mal == 0 && ok > 0 ? 0 : 1;
        }
    }

    /// <summary>Atajos para armar partidas de prueba.</summary>
    public static class Armar
    {
        public static Catalogo Fichas()
        {
            Catalogo c = new Catalogo(); string[] ids = { "lillo", "abdo", "risv", "pablo", "prato", "maluk", "beals", "tala", "jadre", "tfer", "palacios", "kevin", "tuto", "ian" };
            foreach (string i in ids) c.Agregar(new FichaJugable { Id = i, Nombre = i, PoderId = i });
            c.Agregar(new FichaNpc { Id = "vieja_en_bata", Nombre = "Vieja en bata", Clase = "enemiga" }); return c;
        }
        public static Sala Sala(int jugadores, int semilla = 7, IMundo mundo = null, params Modulo[] mods)
        {
            Sala s = new Sala(mundo ?? new MundoPlano(), Fichas(), semilla); foreach (Modulo m in mods) s.Con(m);
            for (int i = 0; i < jugadores; i++) s.Entrar("J" + i); s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); return s;
        }
        public static void Correr(Sala s, float segundos, Action antes = null) { int n = (int)(segundos * Reglas.Hz); for (int i = 0; i < n && s.Fase == Fase.Run; i++) { if (antes != null) antes(); s.Avanzar(); } }
        public static Entrada Ent(V2 mover, Boton b = Boton.Nada) { return new Entrada { Mover = mover, Rumbo = mover.Largo2 > 0 ? Mate.Rumbo(mover) : 0f, Botones = b }; }
    }
}
