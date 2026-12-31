using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Cande.Editor
{
    /// <summary>
    /// Entra en Play sin ventana para que juegue el jugador automático (Vista/Prueba/Probador.cs, variable CANDE_PROBAR). Ver Herramientas/unity/probar.sh.
    /// Aquí solo se entra y se vigila que no quede colgado: el que juega, saca fotos y cierra es Probador.
    /// </summary>
    public static class Probar
    {
        static double limite; static bool puesto;
        public static void Entrar()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CANDE_PROBAR"))) { Debug.LogError("Falta la variable CANDE_PROBAR"); EditorApplication.Exit(2); return; }
            Construir.Preparar(); EditorSceneManager.OpenScene(Construir.Escena); Vigilar(); EditorApplication.EnterPlaymode();
        }
        static void Vigilar() { if (puesto) return; puesto = true; limite = EditorApplication.timeSinceStartup + 300; EditorApplication.update += () => { if (EditorApplication.isPlaying) limite = double.MaxValue; else if (EditorApplication.timeSinceStartup > limite) { Debug.LogError("[PRUEBA] nunca entró en Play"); EditorApplication.Exit(3); } }; }
    }
}
