using UnityEngine;

namespace Cande.Vista.Ola2
{
    // lo 3D no se simula: aqui solo se mira la interfaz
    public sealed class HazPunto { public HazPunto(Transform padre) { } public void Cuadro(Vector3 pos, Vector3 camara, Color c, float vida, bool fuerte, float t, float dt) { } public void Quitar() { } }
    public sealed class EscenarioSalida { public EscenarioSalida(Vector3 puerta, float rumbo, Vector3 charco) { } public void Cuadro(float t) { } public void Quitar() { } }
}
