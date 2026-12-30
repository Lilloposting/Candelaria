using System;
using System.Collections.Generic;
using System.IO;
using Cande.Vista;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Editor
{
    /// <summary>
    /// Revisa el juego de verdad sin que nadie lo mire: abre, espera el pueblo, juega solo, parte la noche, camina un rato, vuelve al menú y mete a un invitado por la red local, sacando fotos con la interfaz encima.
    /// Se llama con -batchmode -executeMethod Cande.Editor.Recorrido.Entrar (ver Herramientas/unity/recorrido.sh). Termina con código 1 si hubo errores o algo no llegó a tiempo.
    /// Variables: CANDE_FOTOS = carpeta de las fotos, CANDE_FICHA = amigo que se maneja (pablo), CANDE_SEGUNDOS = cuánto camina (25).
    /// </summary>
    public static class Recorrido
    {
        const string Clave = "cande_recorrido";
        public static void Entrar() { Construir.Preparar(); SessionState.SetBool(Clave, true); EditorSceneManager.OpenScene(Construir.Escena); Enganchar(); EditorApplication.EnterPlaymode(); }

        /// <summary>El proyecto entra en Play sin recargar los scripts; si alguna vez recarga, se vuelve a enganchar solo.</summary>
        [InitializeOnLoadMethod]
        static void Enganchar() { if (puesto || !SessionState.GetBool(Clave, false)) return; puesto = true; Application.logMessageReceived += Anotar; EditorApplication.update += Paso; reloj = EditorApplication.timeSinceStartup; }

        static bool puesto; static double reloj; static int paso, cuadros, ultimo = -1; static float inicio; static readonly List<string> fallas = new List<string>();
        static void Anotar(string que, string pila, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { if (pila.Contains("UnityEditor.Search") || que.Contains("UnityEditor.Search")) return; if (fallas.Count < 40) fallas.Add(t + ": " + que + "\n" + pila); } }
        static void Decir(string s) { Debug.Log("[RECORRIDO] " + s); }
        static float Edad { get { return (float)(EditorApplication.timeSinceStartup - reloj); } }
        static void Seguir(string que) { Decir(que + " (" + Edad.ToString("0.0") + " s)"); reloj = EditorApplication.timeSinceStartup; paso++; cuadros = 0; }
        static void Fin(bool completo)
        {
            EditorApplication.update -= Paso; SessionState.SetBool(Clave, false); foreach (string f in fallas) Console.WriteLine("[RECORRIDO] MAL " + f); Decir((completo ? "completo" : "INCOMPLETO en el paso " + paso) + ", " + fallas.Count + " errores"); EditorApplication.Exit(completo && fallas.Count == 0 ? 0 : 1);
        }
        static string Var(string k, string si) { string v = Environment.GetEnvironmentVariable(k); return string.IsNullOrEmpty(v) ? si : v; }

        static void Paso()
        {
            if (!EditorApplication.isPlaying || Juego.Yo == null) { if (Edad > 300f) { Decir("nunca entró en Play"); Fin(false); } return; } if (Time.frameCount == ultimo) return; ultimo = Time.frameCount; cuadros++;
            Juego j = Juego.Yo; IPartida p = j.Partida; if (Edad > 240f) { Fin(false); return; } MoverInvitado();
            switch (paso)
            {
                case 0: PonerPaneles(); if (SistemaCiudad.Yo != null && SistemaCiudad.Yo.Lista) Seguir("pueblo listo"); break;
                case 1: if (cuadros > 150) { Foto("1_menu", false); j.JugarSolo(); Seguir("a jugar solo"); } break;
                case 2: if (p != null && p.Conectada && cuadros > 90) { p.Mensaje("elegir", 0, 0f, Var("CANDE_FICHA", "pablo")); Seguir("en el lobby, " + p.Run.Jugadores.Count + " en la sala"); } break;
                case 3: if (cuadros > 60) { Foto("2_lobby", false); p.Mensaje("empezar", 4107); Seguir("partir"); } break;
                case 4: if (p.Run.Fase == Fase.Intro && cuadros == 40) Foto("3_salida", false); if (p.Run.Fase == Fase.Run && p.Mia != null) { inicio = Time.time; Seguir("noche en la calle, " + p.Entidades.Count + " entidades cerca"); } break;
                case 5:
                    if (p.Mia == null) { Fin(false); return; } Mover(j, p); float t = Time.time - inicio, dura = float.Parse(Var("CANDE_SEGUNDOS", "25"), System.Globalization.CultureInfo.InvariantCulture);
                    if (cuadros == 30) Foto("4_partida", true); if (t > dura * 0.5f && !media) { media = true; Foto("5_calle", true); } if (t > dura) { Foto("6_mas_alla", true); Decir("caminó hasta " + p.Mia.Pos.X.ToString("0") + "," + p.Mia.Pos.Z.ToString("0") + "; sueño " + p.Yo.Sueno.ToString("0") + ", curadera " + p.Yo.Curadera.ToString("0") + ", " + p.Entidades.Count + " entidades"); j.CerrarPartida(); Seguir("de vuelta al menú"); } break;
                case 6: if (cuadros > 60) { Foto("7_menu_otra_vez", false); j.CrearSala(true); Seguir("creando sala en la misma red"); } break;
                case 7: if (p != null && p.Conectada && p.Run.Codigo != "") { Entrar(p.Run.Codigo); Seguir("sala " + p.Run.Codigo); } break;
                case 8: if (otro != null && otro.Conectada && p.Run.Jugadores.Count == 2 && cuadros > 30) { Foto("8_lobby_dos", false); p.Mensaje("empezar", 77); Seguir("el invitado ve " + otro.Run.Jugadores.Count + " en la sala"); } break;
                case 9: if (otro.Mia != null && otro.Run.Fase == Fase.Run) { inicio = Time.time; Seguir("el invitado ya tiene cuerpo, " + otro.Entidades.Count + " entidades"); } break;
                case 10: if (Time.time - inicio > 5f) { Decir("invitado: caminó " + V3.Dist(otro.Mia.Pos, desde).ToString("0.0") + " m, ping " + otro.PingMs.ToString("0") + " ms, error \"" + otro.Error + "\""); bool bien = otro.Error == "" && V3.Dist(otro.Mia.Pos, desde) > 3f; otro.Cerrar(); otro = null; j.CerrarPartida(); Seguir("red cerrada"); if (!bien) Fin(false); } break;
                case 11: if (cuadros > 30) Fin(true); break;
            }
        }
        static bool media;
        // ---------- un invitado en el mismo computador, por la red de verdad ----------
        static IPartida otro; static V3 desde;
        static async void Entrar(string codigo) { try { IOnline o = Juego.FabricaOnline(); ITransporteCliente t = await o.Entrar(codigo); otro = Arranque.Invitado(Juego.Yo.Fichas, Juego.Yo.Opciones, t); } catch (Exception e) { Debug.LogException(e); } }
        static void MoverInvitado()
        {
            if (otro == null) return; Entrada e = new Entrada(); if (otro.Mia != null && otro.Run.Fase == Fase.Run) { if (desde.Largo < 0.01f) desde = otro.Mia.Pos; V2 d = Mate.Dir(otro.Mundo.BuscarLugar("candelaria").RumboEntrada); e.Mover = d; e.Rumbo = Mate.Rumbo(d); } otro.Actualizar(Mathf.Min(Time.deltaTime, 0.1f), e); Evento v; while (otro.SacarEvento(out v)) { }
        }
        /// <summary>Hacia la casa propia por la ruta de verdad. Si SistemaEntrada está, manda él y esto no se nota.</summary>
        static void Mover(Juego j, IPartida p)
        {
            CasaAmigo c = p.Mundo.BuscarCasa(Var("CANDE_FICHA", "pablo")); if (c == null) return; if (cuadros % 30 == 1) p.Mundo.Ruta(p.Mia.Pos.XZ, c.Acceso, ruta, ModoRuta.Calle); V2 d = c.Acceso - p.Mia.Pos.XZ; foreach (V2 q in ruta) if (V2.Dist(q, p.Mia.Pos.XZ) > 2.5f) { d = q - p.Mia.Pos.XZ; break; }
            d = d.Normal; j.Entrada = new Entrada { Mover = d, Rumbo = Mate.Rumbo(d), Botones = Boton.Correr, Casilla = p.Yo.Casilla };
        }
        static readonly List<V2> ruta = new List<V2>();

        // ---------- fotos ----------
        const int Ancho = 1280, Alto = 720; static readonly List<RenderTexture> laminas = new List<RenderTexture>();
        /// <summary>Sin ventana la interfaz no se dibuja sola: se manda cada panel a una textura y después se pone encima de la cámara.</summary>
        static void PonerPaneles()
        {
            foreach (UIDocument d in UnityEngine.Object.FindObjectsByType<UIDocument>()) if (d.panelSettings != null && d.panelSettings.targetTexture == null) { RenderTexture r = new RenderTexture(Ancho, Alto, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); r.name = d.name; r.Create(); d.panelSettings.targetTexture = r; d.panelSettings.clearColor = true; d.panelSettings.colorClearValue = Color.clear; laminas.Add(r); }
        }
        static void Foto(string nombre, bool seguir)
        {
            try
            {
                PonerPaneles(); string dir = Var("CANDE_FOTOS", ""); if (dir == "") return; Directory.CreateDirectory(dir); Camera c = Juego.Yo.Camara; EntidadVista m = Juego.Yo.Partida != null ? Juego.Yo.Partida.Mia : null;
                if (seguir && m != null && !HayCamara) { V2 f = Mate.Dir(m.Rumbo); c.transform.position = m.Pos.U() - f.U() * 4.6f + Vector3.up * 2.5f + f.Derecha.U() * 0.6f; c.transform.LookAt(m.Pos.U() + Vector3.up * 1.4f + f.U() * 3f); }
                RenderTexture rt = new RenderTexture(Ancho, Alto, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB), antes = c.targetTexture; c.targetTexture = rt; c.Render(); c.targetTexture = antes; Color32[] base_ = Leer(rt);
                foreach (RenderTexture l in laminas) { Color32[] x = Leer(l); for (int i = 0; i < x.Length; i++) { int a = 255 - x[i].a; Color32 b = base_[i]; base_[i] = new Color32((byte)Mathf.Min(255, x[i].r + b.r * a / 255), (byte)Mathf.Min(255, x[i].g + b.g * a / 255), (byte)Mathf.Min(255, x[i].b + b.b * a / 255), 255); } }
                Texture2D t = new Texture2D(Ancho, Alto, TextureFormat.RGBA32, false); t.SetPixels32(base_); t.Apply(); File.WriteAllBytes(Path.Combine(dir, nombre + ".png"), t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t); rt.Release(); Decir("foto " + nombre);
            }
            catch (Exception e) { Debug.LogException(e); }
        }
        static bool HayCamara { get { return typeof(Juego).Assembly.GetType("Cande.Vista.SistemaCamara") != null; } }
        static Color32[] Leer(RenderTexture r) { RenderTexture antes = RenderTexture.active; RenderTexture.active = r; Texture2D t = new Texture2D(Ancho, Alto, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0); t.Apply(); RenderTexture.active = antes; Color32[] c = t.GetPixels32(); UnityEngine.Object.DestroyImmediate(t); return c; }
    }
}
