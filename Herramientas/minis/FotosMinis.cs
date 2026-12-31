using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Cande.Minijuegos;
using Cande.Pruebas;
using Cande.Vista;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Pruebas
{
    // lo poco de Programa.cs que usa PruebaMinis.cs
    [AttributeUsage(AttributeTargets.Method)] public sealed class PruebaAttribute : Attribute { }
    public static class Ver { public static void Si(bool c, string que) { if (!c) throw new Exception("FALLA: " + que); } public static void Cerca(float a, float b, float tol, string que) { Si(Math.Abs(a - b) <= tol, que); } }
}

namespace Cande.Editor
{
    /// <summary>
    /// Revisa los minijuegos dentro de Unity sin que nadie los juegue: los juega la persona simulada y se sacan fotos con las barras encima del escenario 3D. No va al juego: fotos.sh lo copia al proyecto y después lo saca.
    /// Variables: CANDE_FOTOS carpeta · CANDE_MINI tipos separados por coma (también lista, pedido, sujeto y duelo) · CANDE_CUADROS segundos · CANDE_N dificultad · CANDE_SEMILLA · CANDE_PERSONA · CANDE_CURADERA · CANDE_FIN=1 foto del cartel · CANDE_ESPERA=1 foto esperando a los demás.
    /// </summary>
    public static class FotosMinis
    {
        const string Clave = "cande_minis"; const int Ancho = 1280, Alto = 720; static bool ya;
        static readonly List<string> fallas = new List<string>(), tipos = new List<string>(), fotos = new List<string>(); static double reloj; static int ultimo = -1, juego = -1, foto, espera; static SistemaMinis sm; static Jugador jug; static List<float> cuando; static RenderTexture panel; static string pendiente; static bool cerrado;
        static string Var(string k, string si) { string v = Environment.GetEnvironmentVariable(k); return string.IsNullOrEmpty(v) ? si : v; }
        static float Num(string k, string si) { return float.Parse(Var(k, si), CultureInfo.InvariantCulture); }
        public static void Entrar() { Construir.Preparar(); SessionState.SetBool(Clave, true); EditorSceneManager.OpenScene(Construir.Escena); Enganchar(); EditorApplication.EnterPlaymode(); }
        [InitializeOnLoadMethod] static void Enganchar()
        {
            if (ya || !SessionState.GetBool(Clave, false)) return; ya = true; EditorApplication.update += Paso; reloj = EditorApplication.timeSinceStartup;
            Application.logMessageReceived += (q, p, t) => { if ((t == LogType.Error || t == LogType.Exception || t == LogType.Assert) && p.IndexOf("UnityEditor.Search", StringComparison.Ordinal) < 0 && fallas.Count < 60) fallas.Add(t + ": " + q + "\n" + p); };
        }
        static void Fin() { EditorApplication.update -= Paso; SessionState.SetBool(Clave, false); foreach (string f in fallas) Debug.Log("[MINIS] MAL " + f); Debug.Log("[MINIS] fin: " + fotos.Count + " fotos, " + fallas.Count + " errores"); EditorApplication.Exit(fallas.Count == 0 ? 0 : 1); }
        static object Dentro(object de, string campo) { return de.GetType().GetField(campo, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(de); }
        static Obra Obra { get { return (Obra)Dentro(sm, "obra"); } }

        static void Paso()
        {
            double ed = EditorApplication.timeSinceStartup - reloj; if (!EditorApplication.isPlaying || Juego.Yo == null) { if (ed > 300) Fin(); return; } if (Time.frameCount == ultimo) return; ultimo = Time.frameCount; if (ed > 1200) { Debug.LogError("se demoró mucho"); Fin(); return; }
            if (sm == null) { foreach (object s in (IEnumerable)Dentro(Juego.Yo, "sistemas")) if (s is SistemaMinis) sm = (SistemaMinis)s; if (sm == null) return; tipos.AddRange(Var("CANDE_MINI", "cornetes,mods,banquita,beerpong,baile,scrum,fondo_blanco,mano,derecho,timbre,preguntas,empanadas").Split(',')); Time.captureDeltaTime = 1f / 30f; Juego.Yo.Camara.enabled = false; SistemaMinis.Fotografiar = false; espera = 5; cerrado = true; juego = -1; }
            if (cerrado) { if (espera-- > 0) return; if (++juego >= tipos.Count) { Fin(); return; } Abrir(tipos[juego]); return; }
            if (pendiente != null) { if (--espera > 0) return; Guardar(pendiente); pendiente = null; SistemaMinis.Fotografiar = false; return; }
            Obra o = Obra; if (o == null) { cerrado = true; espera = 6; return; } bool fin = Var("CANDE_FIN", "") != "", esp = Var("CANDE_ESPERA", "") != ""; if (foto >= cuando.Count && !fin && !esp && o.Q <= Obra.Acto.Juego) { o.Cerrar(-1f, 0); return; }
            if (o.Q == Obra.Acto.Espera && o.TQ > 0.2f) { if (esp && foto <= cuando.Count + 1) { o.Retenido = true; if (o.TQ > 1f) { foto = cuando.Count + 2; Pedir("espera"); } } else o.Cerrar(o.J.Resultado, o.J.Resultado == 1f ? 4 : -2); }
            else if (foto < cuando.Count && o.Reloj >= cuando[foto] && o.Q <= Obra.Acto.Juego) { foto++; Pedir(foto.ToString()); } else if (fin && o.Q == Obra.Acto.Salida && o.TQ > 0.4f && foto <= cuando.Count) { foto = cuando.Count + 1; Pedir("fin"); }
        }
        static void Pedir(string n) { pendiente = tipos[juego] + "_" + n; SistemaMinis.Fotografiar = true; espera = 3; }
        static string Texto(string t, float n)
        {
            switch (t)
            {
                case "lista": return "preguntas|La lista|Contesta con A, S o D|5;2.5;Lillo 3,-Risv 3,Tala 3,Beals 3,Tuto 3,+1 de Risv/¿Nombre?;2;Risv 3;Lillo 3;Ian 3/¿Qué número eres?;1,2;El 3;El otro 3;El 4/¿Con quién vienes?;3;Solo, como Ian;¿Aquí hay cover?;Con el 3";
                case "pedido": return "preguntas|El pedido del grupo|Contesta con A, S o D|6;0;/¿Qué quería Tala?;1;Papas;Agüita;Completo/¿Qué quería Pepo?;2;Turbo Tasty;Hamburguesa;Helado/¿Qué quería Lillo?;3;Café;Papas;Completo";
                case "sujeto": return "timbre|El que toca el timbre pierde|Aleja el dedo con el mouse o WASD|15;1;Lillo"; case "duelo": return "cornetes|¡CORNETES!|A y D esquivan, S se agacha, Espacio pega|prato;6;1"; default: return PruebaMinis.Texto(t, n);
            }
        }
        static void Abrir(string t)
        {
            cerrado = false; foto = 0; cuando = new List<float>(); foreach (string s in Var("CANDE_CUADROS", "0.6,2.6,4.6,7.2").Split(',')) cuando.Add(float.Parse(s, CultureInfo.InvariantCulture)); float n = Num("CANDE_N", "0.35"); jug = null; SistemaMinis.Piloto = (j, dt) => { if (jug == null) jug = Jugador.De(j, new Persona((int)Num("CANDE_PERSONA", "4"))); return jug.Cuadro(dt); };
            sm.AlEvento(new Evento { Tipo = TipoEvento.Mini, A = 3, B = (int)Num("CANDE_SEMILLA", "5"), N = n, Txt = Texto(t, n), Para = -1 }); Obra.Curadera = Num("CANDE_CURADERA", "50"); if (panel != null) return;
            foreach (UIDocument d in UnityEngine.Object.FindObjectsByType<UIDocument>()) if (d.name == "Minijuegos") { panel = new RenderTexture(Ancho, Alto, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); panel.Create(); d.panelSettings.targetTexture = panel; d.panelSettings.clearColor = true; d.panelSettings.colorClearValue = new Color(0.16f, 0.2f, 0.28f, 1f); }
        }
        static void Guardar(string n)
        {
            RenderTexture antes = RenderTexture.active; RenderTexture.active = panel; Texture2D t = new Texture2D(Ancho, Alto, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0); t.Apply(); RenderTexture.active = antes; string dir = Var("CANDE_FOTOS", "FotosMinis"); Directory.CreateDirectory(dir); File.WriteAllBytes(Path.Combine(dir, n + ".png"), t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t); fotos.Add(n); Debug.Log("[MINIS] foto " + n);
        }
    }
}
