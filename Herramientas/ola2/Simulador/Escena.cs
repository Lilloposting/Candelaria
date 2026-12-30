using UnityEngine;

namespace Cande.Vista.Ola2
{
    // lo 3D no se simula: aqui solo se mira la interfaz
    public sealed class HazPunto { public HazPunto(Transform padre) { } public void Cuadro(Vector3 pos, Vector3 camara, Color c, float vida, bool fuerte, float t, float dt) { } public void Quitar() { } }
    public struct Gota { public Vector3 Pos, Vel; public Color32 Color; public float Edad, Dura, Tam0, Tam1, Cae, Roce, Estira, Piso, Giro, Gira; public bool Hoja, Salpica; }
    public sealed class Gotera { public Gotera(string nombre, Transform padre, bool suma, float brillo) { } public void Agregar(in Gota x) { } public void Vaciar() { } public void Avanzar(float dt) { } public void Dibujar(Transform cam) { } }
    public sealed class Velo { public Velo(Transform padre, bool suma) { } public void Cuadro(Camera c, Color color, float alfa) { } }
    public sealed class AroPiso { public AroPiso(Transform padre) { } public void Cuadro(Vector3 pos, float radio, Color c) { } }
    public sealed class EscenarioSalida { public EscenarioSalida(Vector3 puerta, float rumbo, Vector3 charco) { } public void Cuadro(float t) { } public void Quitar() { } }
}
