using System;
using System.Collections.Generic;
using UnityEngine;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>El mismo EscenarioHub, sin 3D: solo guarda lo que le piden y presta el atlas.</summary>
    internal sealed class EscenarioHub
    {
        public bool Listo = true, Visible; public Texture Atlas; public float Animo, Puerta, Tiempo; public Transform Raiz = new GameObject("disco").transform; public readonly List<Vector3> extras = new List<Vector3>(); public static byte[] Pintado; public string Cod = ""; public bool ConFotos;
        public EscenarioHub(Transform padre, int calidad) { if (Pintado == null) { byte[][] c = new byte[Pv.CapaHub.Total][]; for (int i = 0; i < c.Length; i++) c[i] = Pv.TexturasHub.Capa(i); Pintado = Pv.AtlasHub.Pintar(c); } RenderTexture t = new RenderTexture(Pv.AtlasHub.Ancho, Pv.AtlasHub.Alto, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); for (int i = 0; i < t.datos.Length; i++) t.datos[i] = new Color32(Pintado[i * 4], Pintado[i * 4 + 1], Pintado[i * 4 + 2], 255); Atlas = t; }
        public bool Revisar() { return false; } public void Ver(bool si, Vector3 o) { Visible = si; } public void Codigo(string c) { Cod = c; } public void Fotos(Func<string, bool> f) { ConFotos = true; } public void Corona(bool si) { } public void Pegar() { } public void Cuadro(float dt, IList<EntidadVista> l, V2 c) { Tiempo += dt; } public void Ambiente(Camera c, float p) { } public void Soltar() { }
    }
}
