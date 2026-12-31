using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cande.Editor
{
    /// <summary>Menú Candelaria: deja lista la escena y arma el .exe. También se llama sin abrir ventanas: -executeMethod Cande.Editor.Construir.WindowsConsola</summary>
    public static class Construir
    {
        public const string Escena = "Assets/Candelaria/Escenas/Juego.unity", Salida = "Builds/Windows/Candelaria.exe";

        [MenuItem("Candelaria/Jugar", priority = 1)]
        static void Jugar() { if (EditorApplication.isPlaying) { EditorApplication.isPlaying = false; return; } if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; Preparar(); EditorSceneManager.OpenScene(Escena); EditorApplication.isPlaying = true; }

        [MenuItem("Candelaria/Crear el juego para Windows (.exe)", priority = 20)]
        static void Windows()
        {
            string e = Hacer(BuildTarget.StandaloneWindows64, Salida, BuildOptions.None);
            if (e == null) EditorUtility.RevealInFinder(Path.GetFullPath(Salida)); else EditorUtility.DisplayDialog("Candelaria", "No se pudo crear el juego:\n" + e, "Ya");
        }

        /// <summary>Deja la escena vacía del juego y los ajustes del proyecto como corresponde. Se puede repetir sin problema.</summary>
        [MenuItem("Candelaria/Preparar el proyecto", priority = 40)]
        public static void Preparar()
        {
            if (!File.Exists(Escena))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Escena));
                Scene s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); GameObject c = new GameObject("Camara", typeof(Camera), typeof(AudioListener)); c.tag = "MainCamera";
                EditorSceneManager.SaveScene(s, Escena); AssetDatabase.ImportAsset(Escena);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Escena, true) };
            PlayerSettings.companyName = "Complejo"; PlayerSettings.productName = "Candelaria"; PlayerSettings.runInBackground = true; PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.resizableWindow = true; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
            AssetDatabase.SaveAssets();
        }

        static string Hacer(BuildTarget t, string salida, BuildOptions op, params string[] simbolos)
        {
            Preparar(); Directory.CreateDirectory(Path.GetDirectoryName(salida));
            BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Escena }, locationPathName = salida, target = t, targetGroup = BuildTargetGroup.Standalone, options = op, extraScriptingDefines = simbolos });
            Debug.Log("[Candelaria] " + r.summary.result + " · " + r.summary.totalErrors + " errores · " + (r.summary.totalSize / 1048576) + " MB · " + salida);
            return r.summary.result == BuildResult.Succeeded ? null : r.summary.totalErrors + " errores, mira la Consola";
        }
        public static void WindowsConsola() { Consola(BuildTarget.StandaloneWindows64, Salida); }
        public static void LinuxConsola() { Consola(BuildTarget.StandaloneLinux64, "Builds/Linux/Candelaria.x86_64"); }
        /// <summary>El mismo juego con el jugador automático adentro (Vista/Prueba), para revisar aquí un ejecutable de verdad con Herramientas/unity/probar.sh. No es para repartir.</summary>
        public static void PruebaLinuxConsola() { Consola(BuildTarget.StandaloneLinux64, "Builds/Prueba/Candelaria.x86_64", "CANDE_PRUEBA"); }
        static void Consola(BuildTarget t, string salida, params string[] simbolos) { string e; try { e = Hacer(t, salida, BuildOptions.None, simbolos); } catch (Exception x) { Debug.LogException(x); e = x.Message; } EditorApplication.Exit(e == null ? 0 : 1); }
    }
}
