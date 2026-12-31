using System;

namespace Cande.Minijuegos
{
    /// <summary>El dedo se va solo al timbre; hay que tenerlo lejos hasta que contesten. dato: segundos;sujeto;dueño de casa.</summary>
    public sealed class Timbre : MiniJuego
    {
        public const float Boton_ = 0.12f, Borde = 0.96f, MaxMano = 1.6f;
        public float Segundos, X, Y, Cansancio, Antojo, TAntojo = 9f, TCansado = 9f, Cerca; public bool Sujeto; public string Casa = ""; float gx, gy, prox, giro, metaGiro, tGiro, tira;
        public float Dist { get { return (float)Math.Sqrt(X * X + Y * Y); } }
        protected override void Partir() { Segundos = Mate.Limitar(Numero(0, 15f), 4f, 19f); Sujeto = Numero(1, 0f) > 0.5f; Casa = Texto(2, "el dueño"); float a = Az.F() * Mate.DosPI; X = Mate.Cos(a) * 0.8f; Y = Mate.Sen(a) * 0.8f; prox = Az.Entre(2.2f, 3.6f); tira = M(0.565f, 0.665f); }
        public override float Dura { get { return Segundos; } }
        public override float Queda { get { return Segundos - T; } }
        public override float Marcador { get { return Mate.Limitar(40f + 65f * (Dist - 0.12f) / 0.7f, 0f, 100f); } }
        protected override void Tick(in Mando m, float dt)
        {
            TCansado += dt; TAntojo += dt; float r = Math.Max(0.001f, Dist), nx = X / r, ny = Y / r;
            if (T >= prox) { Antojo = 0.8f; prox = T + Az.Entre(2.6f, 4.4f); TAntojo = 0f; Anotar("antojo", 600f, 200f); } Antojo = Math.Max(0f, Antojo - dt);
            // el dedo no se va derecho: da vueltas, y no siempre para el mismo lado
            tGiro -= dt; if (tGiro <= 0f) { tGiro = Az.Entre(0.7f, 1.5f); metaGiro = (Az.Prob(0.5f) ? 1f : -1f) * Az.Entre(0.55f, 1f) * M(0.80f, 1.1f); } giro = Mate.Amort(giro, metaGiro, 5f, dt);
            float f = tira * (1f + 0.5f * T / Segundos) * (Antojo > 0f ? 2.1f : 1f) * (Sujeto ? 0.5f : 1f) * Mate.Uno(0.15f + T / 1.4f), vx = -nx * f - ny * giro, vy = -ny * f + nx * giro;
            // teclas, o mouse: el mouse deja una deuda que se paga a la velocidad máxima del brazo
            float ix = m.Lado, iy = -m.Alto, l = (float)Math.Sqrt(ix * ix + iy * iy); if (l > 1f) { ix /= l; iy /= l; } gx = Mate.Limitar(gx + m.MovX * 4f, -0.22f, 0.22f); gy = Mate.Limitar(gy - m.MovY * 4f, -0.22f, 0.22f);
            if (l < 0.1f) { float g = (float)Math.Sqrt(gx * gx + gy * gy), p = Math.Min(g, MaxMano * dt); if (g > 1e-4f) { ix = gx / g * p / (MaxMano * dt); iy = gy / g * p / (MaxMano * dt); gx -= gx / g * p; gy -= gy / g * p; } } else gx = gy = 0f;
            if (TCansado < 0.45f) { ix = iy = 0f; vx -= nx * 0.9f; vy -= ny * 0.9f; }
            X += (vx + ix * MaxMano) * dt; Y += (vy + iy * MaxMano) * dt; r = Dist; if (r > 1f) { X /= r; Y /= r; r = 1f; }
            if (r > Borde) { Cansancio += dt / 2f; if (Cansancio >= 1f) { Cansancio = 0f; TCansado = 0f; Anotar("cansado", 600f + X * 250f, 330f + Y * 250f); } } else Cansancio = Math.Max(0f, Cansancio - dt * 0.35f);
            if (r < Boton_ + 0.05f) { Cerca += dt; if (Cerca > 0.15f) { Anotar("timbre", 600f, 330f); Acabar(Math.Min(79f, 60f * T / Segundos), "¡Sonó el timbre!"); return; } } else Cerca = 0f;
            if (T >= Segundos) { Anotar("contestan", 960f, 300f); Acabar(100f, "¡Contestaron!"); }
        }
        public override void Reposar(float dt) { TCansado += dt; TAntojo += dt; Antojo = 0f; }
        public override void Empujon() { float r = Math.Max(0.001f, Dist), k = Math.Max(0.02f, r - 0.25f) / r; X *= k; Y *= k; }
    }
}
