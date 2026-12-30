using System;

namespace Cande.Puro
{
    /// <summary>Lo que la cámara necesita saber de a quién sigue, en cada cuadro.</summary>
    public struct Mirado
    {
        public V3 Pos; public float Rumbo, Rapidez;
        /// <summary>Altura de la cabeza sobre los pies, 0 si no se sabe.</summary>
        public float Talla;
        public Estado Pose; public bool Agachado, Fantasma;
        /// <summary>Ya no se juega (pantalla final): la cámara da vueltas sola.</summary>
        public bool Calma;
    }

    /// <summary>Cómo se encuadra a alguien según lo que le está pasando. Metros y grados.</summary>
    public struct Encuadre
    {
        /// <summary>Altura del punto que se sigue, desde los pies. Tope: hasta dónde llega el cuerpo; más arriba la cámara no lo toca.</summary>
        public float Alto, Tope;
        public float Dist, Hombro, Campo;
        /// <summary>Hasta dónde se puede mirar hacia arriba (negativo) y hacia abajo.</summary>
        public float CabMin, CabMax;
        /// <summary>Grados por segundo que gira sola cuando nadie toca el mouse.</summary>
        public float Gira;
        /// <summary>Se acomoda detrás de lo que avanza (auto). Libre: atraviesa todo menos el suelo (fantasma). Afuera: el cuerpo está dentro de una casa, se espera donde entró.</summary>
        public bool Detras, Libre, Afuera;

        public static Encuadre De(in Mirado m)
        {
            float t = m.Talla > 0f ? Mate.Limitar(m.Talla, 1.35f, 2.5f) : Reglas.Alto;
            Encuadre e = new Encuadre { Alto = t * 0.86f, Tope = t + 0.12f, Dist = 1.55f + t * 1.02f, Hombro = 0.55f, CabMin = -48f, CabMax = 72f };
            if (m.Fantasma) { e.Alto = 1.1f; e.Tope = 1.7f; e.Dist = 3.6f; e.Hombro = 0f; e.CabMin = -75f; e.CabMax = 82f; e.Libre = true; }
            else switch (m.Pose)
                {
                    case Estado.Trepando: e.Dist += 0.5f; break;
                    case Estado.Flop: case Estado.Aturdido: e.Alto = 0.85f; e.Dist = 3.7f; e.Hombro = 0.25f; e.CabMin = -25f; break;
                    // en el suelo se apunta más arriba del cuerpo: el cartel con la cuenta va al medio de la pantalla y él queda abajo, a la vista
                    case Estado.Caido: e.Alto = 1.25f; e.Tope = 0.95f; e.Dist = 3.5f; e.Hombro = 0f; e.CabMin = 6f; break;
                    case Estado.Durmiendo: e.Alto = 1.3f; e.Tope = 0.95f; e.Dist = 3.9f; e.Hombro = 0f; e.CabMin = 12f; e.Gira = 5f; break;
                    case Estado.Muerto: e.Alto = 1f; e.Tope = 0.95f; e.Dist = 4.6f; e.Hombro = 0f; e.CabMin = 16f; e.Gira = 7f; break;
                    case Estado.Sentado: e.Alto = 1.05f; e.Dist = 3.1f; e.Hombro = 0.4f; break;
                    case Estado.EnAuto: e.Alto = 1.75f; e.Tope = 2f; e.Dist = 6.4f; e.Hombro = 0f; e.CabMin = -12f; e.CabMax = 60f; e.Detras = true; break;
                    case Estado.Cargado: e.Alto = 0.9f; e.Tope = 1.3f; e.Dist = 3.9f; e.Hombro = 0.2f; e.CabMin = 0f; break;
                    case Estado.Adentro: e.Alto = 1.7f; e.Tope = 0f; e.Dist = 4.6f; e.Hombro = 0f; e.CabMin = 8f; e.Gira = 4f; e.Afuera = true; break;
                    default: if (m.Agachado) { e.Alto = t * 0.62f; e.Tope = t * 0.8f; e.Dist -= 0.6f; } break;
                }
            if (m.Calma) { e.Dist = Math.Max(e.Dist, 4.8f); e.Hombro = 0f; e.Gira = 6f; e.CabMin = Math.Max(e.CabMin, 8f); }
            return e;
        }
    }

    /// <summary>
    /// La cámara al hombro, sin Unity: gira con el mouse alrededor del monito, se acorta contra los muros y vuelve de a poco. Cada Paso deja listos Ojo, los ángulos y el campo.
    /// Se choca con el mundo de las reglas (IMundo), el mismo que frena a los cuerpos: no hacen falta colliders.
    /// </summary>
    public sealed class Orbita
    {
        /// <summary>Gordo: medio ancho del tubo por donde se va la cámara hacia atrás; tapa las esquinas del plano cercano (0,1 m). Radio: aire que se le deja al hombro y sobre el suelo.</summary>
        public const float Gordo = 0.2f, Radio = 0.26f;
        /// <summary>De este porte para arriba, un cambio de lugar es teletransporte. Más cerca que Vuelo y a la vista, la cámara llega volando; si no, corta.</summary>
        public const float Salto = 3f, Vuelo = 14f;
        /// <summary>Todo lo que está bajo esta altura es un interior (disco, locales).</summary>
        public const float BajoTierra = -20f;
        const float Cuerpo = 0.72f, Asomo = 0.34f, Delante = 0.28f, Rad = Mate.PI / 180f;
        static readonly float[] bigote = { 0.26f, -0.26f, 0.55f, -0.55f }, peso = { 0.55f, 0.55f, 0.28f, 0.28f };

        /// <summary>Hacia dónde mira, en radianes: Guinada igual que el rumbo de los monitos, Cabeceo positivo hacia abajo. Sin mareo ni temblor.</summary>
        public float Guinada, Cabeceo = 12f * Rad;
        /// <summary>Resultado: dónde está la cámara, cuánto se le suma a los ángulos por mareo y temblor (grados) y el campo de visión.</summary>
        public V3 Ojo; public float MasCabeceo, MasGuinada, Alabeo, Campo = 62f;
        /// <summary>Largo del brazo en este cuadro y si el último Paso cortó por un teletransporte.</summary>
        public float Brazo { get; private set; }
        public bool Corto { get; private set; }
        /// <summary>El punto que sigue, suavizado: los pies del monito.</summary>
        public V3 Foco { get { return foco; } }

        bool hay, conEncuadre; V3 foco, metaAntes, avance; Encuadre act = new Encuadre { CabMin = -48f, CabMax = 72f }; float brazo, hombro, vBrazo, sube, espera, vuela, quieta = 9f, carrera, asienta, reloj, giro, guinadaAntes, tAncho, ancho = 5f; int cual; readonly float[] anchos = { 5f, 5f, 5f, 5f, 5f, 5f, 5f, 5f };

        /// <summary>Mueve la mirada. Grados: a la derecha y hacia abajo.</summary>
        public void Girar(float derecha, float abajo)
        {
            if (float.IsNaN(derecha) || float.IsNaN(abajo) || derecha == 0f && abajo == 0f) return; quieta = 0f;
            Guinada = Mate.Angulo(Guinada + derecha * Rad); float lo = Math.Min(Cabeceo, act.CabMin * Rad), hi = Math.Max(Cabeceo, act.CabMax * Rad); Cabeceo = Mate.Limitar(Cabeceo + abajo * Rad, lo, hi);      // si cambió el tope mientras miraba más allá, Paso lo devuelve de a poco
        }
        /// <summary>Se olvida de todo: el próximo Paso aparece detrás del monito.</summary>
        public void Olvidar() { hay = false; }

        public void Paso(float dt, in Mirado m, IMundo mundo, float campo, V3 mareo, float temblor)
        {
            if (dt < 1e-5f) dt = 1e-5f; reloj += dt; quieta += dt; Corto = false; Encuadre q = Encuadre.De(m); V3 p = m.Pos;
            // ---- a quién sigue ----
            if (q.Afuera && hay && V3.Dist(p, foco) < 40f) p = metaAntes;                       // entró a una casa: se queda mirando la puerta
            if (!hay) Cortar(p, m.Rumbo, q);
            else if (V3.Dist(p, metaAntes) > Salto)
            {
                V3 alza = new V3(0f, 1.2f, 0f); if (V3.Dist(p, foco) < Vuelo && !Encierra(mundo, foco + alza) && mundo.Ve(foco + alza, p + alza)) { metaAntes = p; avance = new V3(0, 0, 0); vuela = 0.5f; } else Cortar(p, m.Rumbo, q);
            }
            V3 v = (p - metaAntes) * (1f / dt); avance = V3.Mezcla(avance, v, 1f - (float)Math.Exp(-6f * dt));
            if (vuela > 0f) vuela -= dt; float k = vuela > 0f ? 7f : q.Detras || m.Pose == Estado.Cargado ? 9f : q.Libre ? 10f : 14f, ky = m.Pose == Estado.Aire ? Mate.Mezcla(2.2f, 10f, Mate.Uno((Math.Abs(p.Y - foco.Y) - 0.8f) / 0.7f)) : 10f;       // un salto casi no la mueve; una caída, sí
            foco = new V3(Seguir(foco.X, metaAntes.X, p.X, k, dt), Mate.Limitar(Seguir(foco.Y, metaAntes.Y, p.Y, ky, dt), p.Y - 1.8f, p.Y + 1.8f), Seguir(foco.Z, metaAntes.Z, p.Z, k, dt)); metaAntes = p;

            // ---- encuadre: cambia de a poco ----
            float s = conEncuadre ? 1f - (float)Math.Exp(-5.5f * dt) : 1f; conEncuadre = true;
            act.Alto = Mate.Mezcla(act.Alto, q.Alto, s); act.Tope = Mate.Mezcla(act.Tope, q.Tope, s); act.Dist = Mate.Mezcla(act.Dist, q.Dist, s); act.Hombro = Mate.Mezcla(act.Hombro, q.Hombro, s); act.CabMin = q.CabMin; act.CabMax = q.CabMax;
            float min = q.CabMin * Rad, max = q.CabMax * Rad; if (Cabeceo < min) Cabeceo = Mate.Amort(Cabeceo, min, 6f, dt); else if (Cabeceo > max) Cabeceo = Mate.Amort(Cabeceo, max, 6f, dt);
            if (q.Gira > 0f && quieta > 1.6f) Guinada = Mate.Angulo(Guinada + q.Gira * Rad * dt * Mate.Uno((quieta - 1.6f) * 0.5f));
            if (q.Detras && quieta > 1f && avance.XZ.Largo > 2f) Guinada = Mate.Angulo(Guinada + Mate.DifAngulo(Guinada, Mate.Rumbo(avance.XZ)) * (1f - (float)Math.Exp(-1.9f * Mate.Uno(quieta - 1f) * dt)));

            // ---- dónde cabe ----
            V3 ojos = foco + new V3(0f, act.Alto, 0f), frente = Frente(Guinada, Cabeceo), lado = Mate.Dir(Guinada).Derecha.Con(0f); bool choca = !q.Libre && !Encierra(mundo, ojos); float piso = foco.Y;
            Anchos(dt, mundo, ojos, choca, piso); float corta = Mate.Mezcla(0.66f, 1f, Mate.Suave((ancho - 1.5f) / 2f)); if (foco.Y < BajoTierra && !q.Libre) corta *= 0.86f;
            float arriba = Mate.Uno(-Cabeceo / (48f * Rad)), dist = act.Dist * corta * (1f - 0.4f * arriba) * (1f - 0.35f * asienta);

            float hm = Mate.Limitar(act.Hombro, 0f, 1.5f) * Mate.Mezcla(0.7f, 1f, corta), hd = Largo(mundo, ojos, lado, hm, choca, piso, Radio + 0.04f, Radio, ojos); hombro = hd < hombro ? hd : Mate.Amort(hombro, hd, 5f, dt); V3 h = ojos + lado * hombro;
            float duro = Largo(mundo, h, frente * -1f, dist, choca, piso, Gordo, 0.16f, ojos), quiere = Math.Min(dist, duro);
            if (choca) for (int i = 0; i < bigote.Length; i++)       // tantea a los lados para irse acercando antes de topar
                { float l = Rayo(mundo, h, Frente(Guinada + bigote[i], Cabeceo) * -1f, dist, piso); if (l < dist) quiere = Math.Min(quiere, Mate.Mezcla(dist, Math.Max(l, 0.8f), peso[i])); }
            if (choca && !Corto)
            {   // y mira dónde va a estar en un cuarto de segundo: así al doblar una esquina ya viene corta, en vez de pegar el tirón
                float gira = Mate.DifAngulo(guinadaAntes, Guinada) / dt; giro = Mate.Amort(giro, Mate.Limitar(gira, -4f, 4f), 8f, dt); V3 paso = avance * Delante; float l = paso.Largo; if (l > 2.5f) { paso = paso * (2.5f / l); l = 2.5f; }
                if (l > 0.15f || Math.Abs(giro) > 0.3f) { V3 g2 = h + paso, f2 = Frente(Guinada + giro * Delante, Cabeceo); if (l < 0.01f || mundo.Ve(h, g2) && g2.Y > mundo.Suelo(g2.X, g2.Z, piso) + Radio) quiere = Math.Min(quiere, Math.Max(0.7f, Largo(mundo, g2, f2 * -1f, dist, true, piso, Gordo, 0.16f, g2))); }
            }
            guinadaAntes = Guinada; bool entra = quiere < brazo - 0.01f; if (entra) espera = 0.14f; else if (espera > 0f) { espera -= dt; quiere = Math.Min(quiere, brazo); }
            Resorte(ref brazo, ref vBrazo, quiere, entra ? 17f : 6.5f, dt);
            if (brazo > duro) { brazo = duro; vBrazo = Math.Min(vBrazo, 0f); espera = 0.14f; } Brazo = brazo; V3 o = h - frente * brazo;

            // ---- muy encima del cuerpo: se asoma por arriba de la cabeza en vez de meterse adentro ----
            // (sobre el cuerpo siempre hay sitio: lo único que lo tapa es un techo bajo)
            float techo = (q.Afuera ? foco.Y : m.Pos.Y) + act.Tope + Asomo, falta = techo - o.Y, cerca = q.Afuera || q.Libre ? 0f : Mate.Suave((Cuerpo + 0.45f - (o.XZ - m.Pos.XZ).Largo) / 0.45f) * Mate.Uno(falta / 0.35f); sube = cerca > sube ? cerca : Mate.Amort(sube, cerca, 6f, dt);
            if (sube > 0.002f)
            {
                V3 nuca = new V3(m.Pos.X, m.Pos.Y + act.Alto, m.Pos.Z), cima = nuca + new V3(0f, Largo(mundo, nuca, new V3(0f, 1f, 0f), Math.Max(0f, techo - nuca.Y), choca, piso, Gordo, 0.2f, nuca), 0f);
                float al = sube * sube; V3 x = new V3(Mate.Mezcla(o.X, cima.X, al), Mate.Mezcla(o.Y, cima.Y, 1f - (1f - sube) * (1f - sube)), Mate.Mezcla(o.Z, cima.Z, al)); if (choca && !Pasa(mundo, ojos, x, lado, piso)) { x = cima; sube = 1f; } o = x;       // primero sube y después se corre
            }
            float bajo = mundo.Suelo(o.X, o.Z, q.Libre ? -5f : piso) + Radio; if (o.Y < bajo && bajo - o.Y < 3f) o.Y = bajo;

            // ---- mareo, temblor y campo ----
            float g = Mate.Uno(temblor); g *= 0.35f + 0.65f * g; float a1 = Mate.Sen(reloj * 71f) + Mate.Sen(reloj * 43f + 1.3f), a2 = Mate.Sen(reloj * 59f + 2.1f) + Mate.Sen(reloj * 83f + 0.4f), a3 = Mate.Sen(reloj * 37f + 0.7f);
            MasCabeceo = mareo.X + a1 * 1.1f * g; MasGuinada = mareo.Y + a2 * 0.9f * g; Alabeo = mareo.Z + a3 * 1.6f * g; Ojo = o + lado * (a2 * 0.035f * g) + new V3(0f, a1 * 0.035f * g, 0f);
            float c = m.Fantasma || q.Afuera ? 0f : q.Detras ? Mate.Uno(m.Rapidez / 16f) : m.Pose == Estado.DePie || m.Pose == Estado.Aire ? Mate.Uno((m.Rapidez - 3.9f) / 2.4f) : 0f; carrera = Mate.Amort(carrera, c, c > carrera ? 3.2f : 5f, dt); asienta = asienta < 0.003f ? 0f : Mate.Amort(asienta, 0f, 5.5f, dt);
            Campo = Mate.Limitar(campo + 6.5f * carrera - 9f * asienta, 35f, 105f);
        }

        void Cortar(V3 p, float rumbo, in Encuadre q)
        {
            hay = true; Corto = true; foco = metaAntes = p; avance = new V3(0, 0, 0); Guinada = Mate.Angulo(rumbo); Cabeceo = Mate.Limitar(12f, q.CabMin, q.CabMax) * Rad; conEncuadre = false; act = q; brazo = q.Dist * 0.65f; vuela = 0f; hombro = q.Hombro; vBrazo = 0f; sube = 0f; espera = 0f; carrera = 0f; giro = 0f; guinadaAntes = Guinada; asienta = 1f;
            ancho = 3f; for (int i = 0; i < anchos.Length; i++) anchos[i] = 3f;
        }
        /// <summary>
        /// Persigue algo que se mueve parejo entre antes y ahora. Da lo mismo cuántos cuadros por segundo haya: el atraso es siempre rapidez / k. Con el acercamiento
        /// exponencial de siempre, el atraso cambia con cada dt y el monito tirita en pantalla.
        /// </summary>
        public static float Seguir(float x, float antes, float ahora, float k, float dt) { float at = (ahora - antes) / (dt * k); return ahora - at + (x - antes + at) * (float)Math.Exp(-k * dt); }

        /// <summary>Resorte que no rebota: parte suave y llega suave. fuerza en 1/s.</summary>
        static void Resorte(ref float x, ref float v, float meta, float fuerza, float dt) { float e = (float)Math.Exp(-fuerza * dt), d = x - meta, t = (v + fuerza * d) * dt; v = (v - fuerza * t) * e; x = meta + (d + t) * e; }

        public static V3 Frente(float guinada, float cabeceo) { float c = Mate.Cos(cabeceo); return new V3(Mate.Sen(guinada) * c, -Mate.Sen(cabeceo), Mate.Cos(guinada) * c); }

        /// <summary>El punto que se mira quedó metido en algo (lo empujaron, va en un auto): por este cuadro no se puede tantear nada desde ahí.</summary>
        static bool Encierra(IMundo w, V3 p) { return !w.Ve(p, p + new V3(0f, 0.02f, 0f)); }
        static bool Cabe(IMundo w, V3 de, V3 a, float piso) { return a.Y >= w.Suelo(a.X, a.Z, piso) + Radio && w.Ve(de, a) && (a.Y > BajoTierra || w.Libre(new V3(a.X, a.Y - 0.24f, a.Z), 0.24f, 0.48f)); }
        /// <summary>Hasta dónde llega una cámara de gordura r desde un punto: un rayo al medio, que mira un poco más allá, y cuatro paralelos por las orillas. ojos: de ahí también se tiene que ver, para que nunca quede un muro entre la cámara y el monito.</summary>
        static float Largo(IMundo w, V3 de, V3 dir, float max, bool choca, float piso, float r, float mas, V3 ojos)
        {
            if (max <= 0f) return 0f; if (!choca) return max; V3 a = Math.Abs(dir.Y) > 0.95f ? new V3(1f, 0f, 0f) : new V3(dir.Z, 0f, -dir.X).Normal, b = new V3(dir.Y * a.Z - dir.Z * a.Y, dir.Z * a.X - dir.X * a.Z, dir.X * a.Y - dir.Y * a.X); float lo = 0f, hi = max; a = a * r; b = b * r; V3 z = dir * mas; if (Entra(w, de, de + dir * max, a, b, z, piso, ojos)) return max;
            for (int i = 0; i < 11; i++) { float t = (lo + hi) * 0.5f; if (Entra(w, de, de + dir * t, a, b, z, piso, ojos)) lo = t; else hi = t; }
            return lo;
        }
        static bool Entra(IMundo w, V3 de, V3 x, V3 a, V3 b, V3 z, float piso, V3 ojos)
        {
            V3 f = x + z, c = b * 0.6f; if (!Cabe(w, de, x, piso) || !w.Ve(ojos, x) || !w.Ve(de, f) || !w.Ve(de + a, x + a) || !w.Ve(de - a, x - a) || !w.Ve(de + b, x + b) || !w.Ve(de - b, x - b)) return false;
            return w.Ve(f, x + a) && w.Ve(f, x - a) && w.Ve(f, x + b) && w.Ve(f, x - b) && w.Ve(x - a - c, x + a + c) && w.Ve(x - a + c, x + a - c);       // y que ninguna esquina se cuele entre los rayos
        }
        /// <summary>Ahí mismo cabe la cámara: se ve desde los ojos y nada le corta la pantalla.</summary>
        static bool Pasa(IMundo w, V3 ojos, V3 x, V3 lado, float piso) { V3 a = lado * Gordo, c = new V3(0f, Gordo * 0.6f, 0f), b = new V3(-a.Z, 0f, a.X); return Cabe(w, ojos, x, piso) && w.Ve(x - a - c, x + a + c) && w.Ve(x - a + c, x + a - c) && w.Ve(x - b, x + b) && w.Ve(x - b, x + a) && w.Ve(x - b, x - a) && w.Ve(x + b, x + a) && w.Ve(x + b, x - a); }
        static float Rayo(IMundo w, V3 de, V3 dir, float max, float piso) { if (Cabe(w, de, de + dir * max, piso)) return max; float lo = 0f, hi = max; for (int i = 0; i < 5; i++) { float t = (lo + hi) * 0.5f; if (Cabe(w, de, de + dir * t, piso)) lo = t; else hi = t; } return lo; }
        /// <summary>Cuánto aire hay alrededor, mirando una de ocho direcciones cada vez: en callejones y piezas chicas la cámara anda más cerca.</summary>
        void Anchos(float dt, IMundo w, V3 de, bool choca, float piso)
        {
            tAncho += dt; int n = 0; while (tAncho >= 0.03f && n++ < 4) { tAncho -= 0.03f; cual = (cual + 1) & 7; anchos[cual] = choca ? Rayo(w, de, Mate.Dir(cual * Mate.PI * 0.25f).Con(0f), 5f, piso) : 5f; }
            if (n >= 4) tAncho = 0f; float t = 0f; for (int i = 0; i < 8; i++) t += anchos[i]; ancho = Mate.Amort(ancho, t * 0.125f, 3f, dt);
        }

        /// <summary>Balanceo leve por copete, en grados: cabeceo, guiñada, alabeo. opcion = Opciones.Curadera (0 lo apaga).</summary>
        public static V3 Balanceo(float curadera, float opcion, float t)
        {
            float k = Mate.Uno((curadera - 22f) / 78f); k *= (0.45f + 0.55f * k) * Mate.Limitar(opcion, 0f, 1.5f); if (k <= 0f) return new V3(0, 0, 0);
            return new V3(1.4f * Mate.Sen(t * 0.43f + 1.7f), 1.8f * Mate.Sen(t * 0.51f + 0.9f), 2.6f * Mate.Sen(t * 0.62f) + 0.9f * Mate.Sen(t * 1.07f + 0.6f)) * k;
        }
    }

    /// <summary>Tomas lentas para cuando no se maneja a nadie: el menú, el lobby y la salida.</summary>
    public static class TomasLentas
    {
        /// <summary>La vereda del frente de Candelaria: va y viene de lado, respirando.</summary>
        public static void Frente(Lugar l, float t, out V3 ojo, out V3 mira)
        {
            V2 f = Mate.Dir(l.RumboEntrada), d = f.Derecha; ojo = (l.Entrada + f * (21.5f + 1.6f * Mate.Sen(t * 0.09f)) + d * (4f + 3.2f * Mate.Sen(t * 0.071f))).Con(1.75f + 0.15f * Mate.Sen(t * 0.23f)); mira = (l.Entrada + f * 0.6f + d * (6.5f + 1.2f * Mate.Sen(t * 0.053f + 1f))).Con(4.1f);
        }
        /// <summary>Adentro de la disco, desde la puerta hacia la pista y el DJ. centro = Candelaria, piso = altura del suelo de la disco.</summary>
        public static void Pista(V2 centro, float piso, float t, out V3 ojo, out V3 mira)
        { ojo = new V3(centro.X + 2.3f * Mate.Sen(t * 0.11f), piso + 2.25f + 0.18f * Mate.Sen(t * 0.19f), centro.Z - 6.3f + 0.5f * Mate.Sen(t * 0.083f)); mira = new V3(centro.X + 0.9f * Mate.Sen(t * 0.07f + 0.5f), piso + 1.35f, centro.Z + 1.2f); }
        /// <summary>El grupo saliendo, visto desde la calle, acercándose.</summary>
        public static void Salida(V3 grupo, float rumbo, float t, out V3 ojo, out V3 mira)
        { V2 f = Mate.Dir(rumbo), p = grupo.XZ + f * (7.5f - 2.2f * Mate.Suave(t / 8f)) + f.Derecha * (1.8f * Mate.Sen(t * 0.21f)); ojo = p.Con(grupo.Y + 1.7f); mira = grupo + new V3(0f, 1.05f, 0f); }
    }
}
