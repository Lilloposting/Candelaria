using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Preferencias del jugador, guardadas en PlayerPrefs.</summary>
    public sealed class Opciones
    {
        public string Nombre = "", Ficha = "lillo", UltimoCodigo = ""; public float Volumen = 0.8f, VolumenMusica = 0.6f, Sensibilidad = 1f, Curadera = 1f, Fov = 62f; public int Calidad = 2; public bool InvertirY, PantallaCompleta = true;
        public static Opciones Leer()
        {
            Opciones o = new Opciones(); o.Nombre = PlayerPrefs.GetString("nombre", ""); o.Ficha = PlayerPrefs.GetString("ficha", "lillo"); o.UltimoCodigo = PlayerPrefs.GetString("codigo", ""); o.Volumen = PlayerPrefs.GetFloat("volumen", 0.8f); o.VolumenMusica = PlayerPrefs.GetFloat("musica", 0.6f);
            o.Sensibilidad = PlayerPrefs.GetFloat("sensibilidad", 1f); o.Curadera = PlayerPrefs.GetFloat("curadera", 1f); o.Fov = PlayerPrefs.GetFloat("fov", 62f); o.Calidad = PlayerPrefs.GetInt("calidad", 2); o.InvertirY = PlayerPrefs.GetInt("invertir", 0) == 1; o.PantallaCompleta = PlayerPrefs.GetInt("completa", 1) == 1; return o;
        }
        public void Guardar()
        {
            PlayerPrefs.SetString("nombre", Nombre); PlayerPrefs.SetString("ficha", Ficha); PlayerPrefs.SetString("codigo", UltimoCodigo); PlayerPrefs.SetFloat("volumen", Volumen); PlayerPrefs.SetFloat("musica", VolumenMusica); PlayerPrefs.SetFloat("sensibilidad", Sensibilidad); PlayerPrefs.SetFloat("curadera", Curadera);
            PlayerPrefs.SetFloat("fov", Fov); PlayerPrefs.SetInt("calidad", Calidad); PlayerPrefs.SetInt("invertir", InvertirY ? 1 : 0); PlayerPrefs.SetInt("completa", PantallaCompleta ? 1 : 0); PlayerPrefs.Save();
        }
    }
}
