using System;
using System.Collections.Generic;

namespace Cande.Vista
{
    /// <summary>Foco: poste de calle, alumbra hacia abajo. Letrero: neón o vitrina. Ventana: luz de casa. Semaforo: solo brillo. Auto y Linterna: haz hacia adelante. Fija y Vela no dependen del corte de luz.</summary>
    public enum TipoLuz : byte { Foco, Letrero, Ventana, Semaforo, Auto, Linterna, Vela, Fija, Destello }

    public sealed class FuenteLuz
    {
        public int Id; public TipoLuz Tipo; public V3 Pos, Dir = new V3(0f, -1f, 0f); public TinteAire Color; public float Alcance = 12f, Fuerza = 8f, Suelo; public bool Viva = true;
        /// <summary>Qué tan prendida está ahora (0..1): la hora, el corte y el parpadeo.</summary>
        public float Prendida = 1f;
        /// <summary>Cuánta luz real tiene en este momento (0..1). Lo que falta se dibuja como poza de mentira.</summary>
        public float Real; public int Casilla = -1; public float Vence = -1f; internal float Nota; public int Fase;
        /// <summary>Solo se ve su brillo (halo, cono, polillas): la luz sobre las cosas ya la pone otro, por ejemplo el mapa de luz de la ciudad. No ocupa casilla ni pinta poza.</summary>
        public bool SoloHalo;
        /// <summary>1 normal; menos cuando el haz pega en algo muy cerca, para que un muro a un metro no quede blanco.</summary>
        public float Encima = 1f;
        public bool Electrica { get { return Tipo <= TipoLuz.Semaforo; } }
    }

    /// <summary>
    /// Reparte unas pocas luces reales entre cientos de fuentes: las más cercanas a la cámara se quedan con una casilla. Cada casilla sube y baja de a poco,
    /// así una luz nunca aparece ni desaparece de golpe. C# puro.
    /// </summary>
    public sealed class PresupuestoLuces
    {
        public readonly List<FuenteLuz> Fuentes = new List<FuenteLuz>(); readonly Dictionary<int, FuenteLuz> por = new Dictionary<int, FuenteLuz>(); int sig = 1; readonly List<FuenteLuz> elegidas = new List<FuenteLuz>();
        public readonly FuenteLuz[] Casillas; public readonly float[] Peso; public int Cupo; public float Lejos = 75f; float espera;
        public PresupuestoLuces(int max) { Casillas = new FuenteLuz[max]; Peso = new float[max]; Cupo = max; }
        public int Agregar(FuenteLuz f) { f.Id = sig++; f.Fase = f.Id * 7919 % 1000; f.Casilla = -1; f.Real = 0f; f.Viva = true; Fuentes.Add(f); por[f.Id] = f; espera = 0f; return f.Id; }
        public FuenteLuz Buscar(int id) { FuenteLuz f; return por.TryGetValue(id, out f) ? f : null; }
        public void Quitar(int id) { FuenteLuz f = Buscar(id); if (f == null) return; f.Viva = false; por.Remove(id); Fuentes.Remove(f); }
        public void Limpiar() { foreach (FuenteLuz f in Fuentes) f.Viva = false; Fuentes.Clear(); por.Clear(); for (int i = 0; i < Casillas.Length; i++) { Casillas[i] = null; Peso[i] = 0f; } }
        static float Urgencia(TipoLuz t) { switch (t) { case TipoLuz.Destello: return 0.25f; case TipoLuz.Linterna: return 0.5f; case TipoLuz.Auto: return 0.65f; case TipoLuz.Vela: return 1.1f; case TipoLuz.Letrero: return 1.15f; case TipoLuz.Ventana: return 1.7f; case TipoLuz.Semaforo: return 99f; default: return 1f; } }
        static readonly Comparison<FuenteLuz> Orden = (a, b) => a.Nota != b.Nota ? a.Nota.CompareTo(b.Nota) : a.Id.CompareTo(b.Id);

        /// <summary>cam y mira: dónde está la cámara y hacia dónde apunta. centro: dónde está el jugador.</summary>
        public void Actualizar(float dt, V3 cam, V3 mira, V3 centro)
        {
            espera -= dt; int cupo = Math.Min(Cupo, Casillas.Length);
            if (espera <= 0f)
            {
                espera = 0.12f; elegidas.Clear();
                for (int i = 0; i < Fuentes.Count; i++)
                {
                    FuenteLuz f = Fuentes[i]; if (f.SoloHalo || f.Prendida < 0.02f || f.Tipo == TipoLuz.Semaforo) continue; V3 d = f.Pos - centro; float l = d.Largo, l2 = (f.Pos - cam).Largo; if (Math.Min(l, l2) > Lejos + f.Alcance) continue;
                    // lo que queda detrás de la cámara y no alcanza a alumbrar nada a la vista vale menos
                    float frente = LoteQuads.Punto(f.Pos - cam, mira); float nota = Math.Min(l, l2) * Urgencia(f.Tipo); if (frente < -f.Alcance) nota = nota * 2f + 10f; else if (frente < 0f) nota *= 1.2f; if (f.Casilla >= 0) nota = nota * 0.82f - 2f; f.Nota = nota; elegidas.Add(f);
                }
                // las dos últimas casillas quedan para fogonazos, que no pueden esperar a que otra se apague
                elegidas.Sort(Orden); int fijas = cupo > 4 ? cupo - 2 : cupo, van = 0, rapidas = 0; for (int i = 0; i < elegidas.Count; i++) { bool rapida = elegidas[i].Tipo == TipoLuz.Destello; if (rapida ? rapidas++ < 2 : van++ < fijas) continue; elegidas.RemoveAt(i--); }
                for (int i = 0; i < elegidas.Count; i++)
                {
                    FuenteLuz f = elegidas[i]; if (f.Casilla >= 0) continue; bool rapida = f.Tipo == TipoLuz.Destello;
                    for (int j = 0; j < (rapida ? cupo : fijas); j++) { int k = rapida ? cupo - 1 - j : j; if (Casillas[k] != null) continue; Casillas[k] = f; f.Casilla = k; Peso[k] = 0f; break; }
                }
            }
            for (int k = 0; k < Casillas.Length; k++)
            {
                FuenteLuz f = Casillas[k]; if (f == null) continue; bool queda = f.Viva && !f.SoloHalo && k < cupo && elegidas.Contains(f); float paso = dt * (f.Tipo == TipoLuz.Destello ? 40f : queda ? 2.2f : 3.2f); Peso[k] = Mate.Hacia(Peso[k], queda ? 1f : 0f, paso); f.Real = Peso[k];
                if (!queda && Peso[k] <= 0f) { f.Casilla = -1; f.Real = 0f; Casillas[k] = null; }
            }
        }
    }

    /// <summary>
    /// La curadera en números: cuánto se dobla el lente, cuánto se separan los colores, cuánto se mece la cámara y cuánto se ve doble. Con opción 0 no hace nada. C# puro.
    /// </summary>
    public struct Mareo
    {
        public float Lente, CentroX, CentroY, Escala, Croma, DobleX, DobleY, DobleAlfa, Alabeo, Cabeceo, Guinada, Campo, Matiz, Vineta, Nivel;
        /// <summary>curadera 0..100, opcion 0..1 (o un poco más), t segundos.</summary>
        public static Mareo En(float curadera, float opcion, float t)
        {
            Mareo m = new Mareo { Escala = 1f }; float o = Mate.Limitar(opcion, 0f, 1.5f), k = Mate.Uno((curadera - 22f) / 78f); k = k * (0.45f + 0.55f * k) * o; m.Nivel = k; if (k <= 0.0005f) return m;
            float a = Mate.Sen(t * 0.62f), b = Mate.Sen(t * 0.43f + 1.7f), c = Mate.Sen(t * 1.07f + 0.6f), fuerte = Mate.Uno((k - 0.35f) / 0.65f);
            m.Alabeo = (a * 2.6f + c * 0.9f) * k; m.Cabeceo = (b * 1.5f + c * 0.5f) * k; m.Guinada = (Mate.Sen(t * 0.51f + 0.9f) * 2.0f) * k; m.Campo = (Mate.Sen(t * 0.37f) * 3.2f + 1.5f) * k;
            m.Lente = -(0.16f + 0.10f * Mate.Sen(t * 0.71f)) * k - 0.14f * fuerte; m.CentroX = 0.5f + 0.06f * a * k; m.CentroY = 0.5f + 0.045f * b * k; m.Escala = 1f + 0.05f * k + 0.03f * fuerte; m.Croma = Mate.Uno(0.08f * k + 0.38f * k * k); m.Matiz = 7f * Mate.Sen(t * 0.29f) * fuerte; m.Vineta = 0.13f * k;
            float s = 0.5f + 0.5f * Mate.Sen(t * 0.83f + 0.4f); m.DobleX = (0.007f + 0.019f * s) * k; m.DobleY = 0.007f * b * k; m.DobleAlfa = Mate.Uno((k - 0.16f) * 0.95f) * (0.6f + 0.4f * s) * 0.85f; return m;
        }
        /// <summary>
        /// Los mismos números que URP le pasa a su posproceso para doblar la pantalla (_Distortion_Params1 y 2 de DistortUV), en p[0..7]. El cielo los usa para saber dónde cae cada color
        /// con la aberración y correr sus estrellas al revés. Lente apagada: todo en cero menos la escala.
        /// </summary>
        public static void ParaUrp(bool prendida, float intensidad, float centroX, float centroY, float porX, float porY, float escala, float[] p)
        {
            float am = 1.6f * Math.Max(Math.Abs(intensidad * 100f), 1f), th = Math.Min(160f, am) * Mate.PI / 180f, sg = 2f * (float)Math.Tan(th * 0.5f);
            p[0] = centroX * 2f - 1f; p[1] = centroY * 2f - 1f; p[2] = Math.Max(porX, 1e-4f); p[3] = Math.Max(porY, 1e-4f); p[4] = intensidad >= 0f ? th : 1f / th; p[5] = sg; p[6] = 1f / escala; p[7] = prendida && intensidad != 0f ? intensidad * 100f : 0f;
        }
    }
}
