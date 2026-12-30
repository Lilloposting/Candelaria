using System;

namespace Cande.Puro
{
    public enum Gesto : byte { Nada, Empujar, Usar, Comer, Tomar, Gritar, Reir, Dolor, Poder, Lanzar, Saludar, Rascarse, Recoger, Tropezar, Pisoton, Bostezar, Asustar, Vomitar }

    public struct EntradaAnim
    {
        public V3 Vel; public float Rumbo; public Estado Pose; public float TPose; public Marca Marcas; public float Curadera; public byte Extra; public int Baile;
        /// <summary>Hacia donde mira, en radianes respecto al cuerpo (derecha y arriba positivos).</summary>
        public float MiraX, MiraY; public bool Mirando, ConItemD, ConItemI, Chofer, EnBanca;
        /// <summary>Se quedo dormido sentado en un auto.</summary>
        public bool Dormido;
        /// <summary>El que carga: 0 en brazos por delante, -1 o 1 el cuerpo va a ese lado, 2 lo arrastra atras. Solo cuenta con Marca.Cargando.</summary>
        public int LadoCarga;
        /// <summary>El cargado: 0 no, 1 arrastrado por uno, 2 entre dos.</summary>
        public int Llevado;
        public bool Es(Marca m) { return (Marcas & m) != 0; }
    }

    /// <summary>Animacion por codigo: cada estado propone angulos, todo llega con suavidad y las partes blandas cuelgan de resortes. No usa Unity, asi se puede mirar en el visor.</summary>
    public sealed partial class Animador
    {
        public readonly V3[] Pos = new V3[H.Total], Esc = new V3[H.Total]; public readonly Q4[] Rot = new Q4[H.Total];
        readonly Cuerpo3 C; readonly Rasgos R; readonly V3[] ang = new V3[H.Total], meta = new V3[H.Total]; readonly int semilla; readonly bool tela, crocs, aroIa, baliza;
        const float G90 = Mate.PI * 0.5f, Rad = G.Rad;
        float t, fase, ruedaAng, lx, ly, lz, mx, my, mz, rapido = 14f; V3 velAntes, velLocal; float rumboAntes, giro; bool primera = true;
        Resorte aplasta, cabX, cabZ, guaY, guaX, oreX, oreZ, pelX, pelZ, colX, colZ, cuerpoX, cuerpoY, altura; Estado antes; float tEstado, bobAntes, bobVel, ladoFlop = 1f, giroFlop;
        Gesto gesto; float gT, gDur; float ocio = 3f;

        public Animador(Cuerpo3 c) { C = c; R = c.R; semilla = G.Semilla(R.Id) % 1000; tela = R.Lleva("capa") || R.Lleva("bufanda"); crocs = R.Lleva("crocs"); aroIa = R.Lleva("aro_ia"); baliza = R.Lleva("mono_baliza"); t = G.Azar(semilla) * 20f; for (int i = 0; i < H.Total; i++) { Pos[i] = c.Local[i]; Rot[i] = Q4.Id; Esc[i] = new V3(1f, 1f, 1f); } altura.X = 0f; pestanea = 1f + G.Azar(semilla + 5) * 3f; }
        /// <summary>Para reutilizar el muñeco con otra entidad.</summary>
        public void Reiniciar(int s) { primera = true; gesto = Gesto.Nada; habla = null; t = G.Azar(s) * 30f; fase = G.Azar(s + 3) * 6f; for (int i = 0; i < H.Total; i++) ang[i] = new V3(0f, 0f, 0f); aplasta.X = 0f; aplasta.V = 0f; }

        public Gesto GestoActual { get { return gesto; } }
        public void Hacer(Gesto g, float dur = 0f)
        {
            if (dur <= 0f) switch (g) { case Gesto.Empujar: dur = 0.42f; break; case Gesto.Usar: case Gesto.Recoger: dur = 0.55f; break; case Gesto.Comer: dur = 1.7f; break; case Gesto.Tomar: dur = 1.6f; break; case Gesto.Gritar: dur = 1.3f; break; case Gesto.Reir: dur = 1.8f; break; case Gesto.Dolor: dur = 0.45f; break; case Gesto.Poder: dur = 1.1f; break; case Gesto.Lanzar: dur = 0.5f; break; case Gesto.Tropezar: dur = 0.7f; break; case Gesto.Pisoton: dur = 0.9f; break; case Gesto.Vomitar: dur = 1.7f; break; default: dur = 1.4f; break; }
            gesto = g; gT = 0f; gDur = dur; if (g == Gesto.Dolor || g == Gesto.Pisoton) aplasta.V -= 3.2f; else if (g == Gesto.Empujar || g == Gesto.Poder) aplasta.V += 2.2f;
        }
        /// <summary>Sacudon desde afuera (un golpe, un frenazo). Direccion en ejes del cuerpo.</summary>
        public void Sacudir(float x, float z) { cabX.V += z * 9f; cabZ.V -= x * 9f; guaX.V += x * 0.5f; aplasta.V -= 2.5f; }

        void Pon(int h, float x, float y = 0f, float z = 0f) { meta[h] = new V3(x, y, z); }
        void Mas(int h, float x, float y = 0f, float z = 0f) { meta[h] = meta[h] + new V3(x, y, z); }
        /// <summary>s: -1 izquierdo, +1 derecho. x negativo levanta hacia adelante, abre separa del cuerpo, codo negativo dobla.</summary>
        void Brazo(int s, float x, float abre, float codo, float tuerce = 0f, float mano = 0f) { int h = s < 0 ? H.HombroI : H.HombroD; meta[h] = new V3(x, tuerce * -s, abre * s); meta[h + 1] = new V3(codo, 0f, 0f); meta[h + 2] = new V3(mano, 0f, 0f); }
        void MezclaBrazo(int s, float w, float x, float abre, float codo, float tuerce = 0f, float mano = 0f) { int h = s < 0 ? H.HombroI : H.HombroD; meta[h] = V3.Mezcla(meta[h], new V3(x, tuerce * -s, abre * s), w); meta[h + 1] = V3.Mezcla(meta[h + 1], new V3(codo, 0f, 0f), w); meta[h + 2] = V3.Mezcla(meta[h + 2], new V3(mano, 0f, 0f), w); }
        void Pierna(int s, float x, float abre, float rodilla, float pie = 0f) { int h = s < 0 ? H.MusloI : H.MusloD; meta[h] = new V3(x, 0f, abre * s); meta[h + 1] = new V3(rodilla, 0f, 0f); meta[h + 2] = new V3(pie, 0f, 0f); }
        float N(float vel, int k) { return G.Ruido(t * vel, semilla + k); }
        float Onda(float vel, float desf = 0f) { return Mate.Sen(t * vel + desf); }

        public void Paso(in EntradaAnim e, float dt)
        {
            if (dt <= 0f) return; if (dt > 0.1f) dt = 0.1f; t += dt; if (primera) { velAntes = e.Vel; rumboAntes = e.Rumbo; antes = e.Pose; tEstado = e.TPose; cuerpoX.X = 0f; }
            // en ejes del cuerpo
            float se = Mate.Sen(e.Rumbo), co = Mate.Cos(e.Rumbo), ie = 1f / Math.Max(0.3f, R.Escala); V3 a = (e.Vel - velAntes) * (1f / dt); velAntes = e.Vel; float dg = Mate.DifAngulo(rumboAntes, e.Rumbo) / dt; rumboAntes = e.Rumbo; giro = Mate.Amort(giro, Mate.Limitar(dg, -9f, 9f), 10f, dt);
            velLocal = new V3((e.Vel.X * co - e.Vel.Z * se) * ie, e.Vel.Y * ie, (e.Vel.X * se + e.Vel.Z * co) * ie); float ax = Mate.Limitar((a.X * co - a.Z * se) * ie, -40f, 40f), az = Mate.Limitar((a.X * se + a.Z * co) * ie, -40f, 40f), ay = Mate.Limitar(a.Y * ie, -40f, 40f);
            if (e.Pose != antes) { Cambio(antes, e.Pose); antes = e.Pose; tEstado = 0f; } tEstado += dt;
            for (int i = 0; i < H.Total; i++) meta[i] = new V3(0f, 0f, 0f); mx = my = mz = 0f; rapido = 14f; vuelo = 0f;

            if (R.Molde == Molde.Lomo) { Lomo(e); }
            else if (R.Molde == Molde.Perro) AnimarPerro(e, dt);
            else { Cuerpo(e, dt); if (R.Molde == Molde.Celular) Vibrar(e); if (gesto != Gesto.Nada) Gestos(e, dt); }

            // llegar con suavidad
            float k = primera ? 1f : 1f - (float)Math.Exp(-rapido * dt); for (int i = 1; i < H.OrejaI; i++) ang[i] = V3.Mezcla(ang[i], meta[i], k);
            float kp = primera ? 1f : 1f - (float)Math.Exp(-12f * dt); lx += (mx - lx) * kp; ly += (my - ly) * kp; lz += (mz - lz) * kp;
            float y = ly; bobVel = Mate.Limitar((y - bobAntes) / dt, -6f, 6f); bobAntes = y; float vert = ay * 0.5f - (bobVel - velY) / dt * 0.12f; velY = bobVel; vert = Mate.Limitar(vert, -30f, 30f);

            // lo blando
            aplasta.Paso(0f, 190f, 13f, dt); aplasta.X = Mate.Limitar(aplasta.X, -0.32f, 0.32f);
            cabX.Paso(Mate.Limitar(-az * 0.020f, -0.5f, 0.5f), 120f, 10f, dt); cabZ.Paso(Mate.Limitar(ax * 0.020f, -0.5f, 0.5f), 120f, 10f, dt);
            guaY.Paso(Mate.Limitar(vert * 0.0016f, -0.035f, 0.035f), 260f, 12f, dt); guaX.Paso(Mate.Limitar(-ax * 0.0010f - giro * 0.004f, -0.03f, 0.03f), 200f, 10f, dt);
            oreX.Paso(Mate.Limitar(-az * 0.022f - velLocal.Z * 0.035f + vert * 0.010f, -0.9f, 0.9f), 150f, 9f, dt); oreZ.Paso(Mate.Limitar(ax * 0.018f + vert * 0.014f, -0.7f, 0.7f), 150f, 9f, dt);
            pelX.Paso(Mate.Limitar(-az * 0.018f - velLocal.Z * 0.022f + vert * 0.006f, -0.6f, 0.6f), 110f, 7.5f, dt); pelZ.Paso(Mate.Limitar(ax * 0.018f + giro * 0.05f, -0.6f, 0.6f), 110f, 7.5f, dt);
            float arr = Mate.Uno(velLocal.Z / 6.4f); colX.Paso(tela ? Mate.Limitar(arr * 1.15f + az * 0.01f - velLocal.Y * 0.08f, -0.1f, 1.7f) : Mate.Limitar(az * 0.012f + vert * 0.012f, -0.25f, 0.35f), tela ? 60f : 160f, tela ? 7f : 9f, dt); colZ.Paso(Mate.Limitar(ax * 0.016f + giro * 0.06f, -0.5f, 0.5f), 90f, 7f, dt);

            Aplicar(e, dt); Cara(e, dt); primera = false;
        }
        float velY, piernaAuto = 1f, vuelo; static readonly V3 Uno3 = new V3(1f, 1f, 1f), Nada3 = new V3(0.001f, 0.001f, 0.001f);

        void Cambio(Estado de, Estado a)
        {
            if (de == Estado.Aire && (a == Estado.DePie || a == Estado.Flop)) aplasta.V -= 4.5f;
            if (a == Estado.Aire && de == Estado.DePie) aplasta.V += 3.2f;
            if (a == Estado.Flop) { ladoFlop = velLocal.Z >= -0.3f ? 1f : -1f; giroFlop = (G.Azar((int)(t * 60f) + semilla) - 0.5f) * 2.2f; aplasta.V -= 5f; cuerpoX.V = ladoFlop * 9f; gesto = Gesto.Nada; }
            if (a == Estado.Caido) { cuerpoX.V = 6f; aplasta.V -= 4f; gesto = Gesto.Nada; }
            if (a == Estado.Muerto) { cuerpoX.V = -5f; aplasta.V -= 4f; gesto = Gesto.Nada; }
            if (a == Estado.Sentado || a == Estado.EnAuto) aplasta.V -= 3f; if (de == Estado.Flop && a == Estado.DePie) aplasta.V += 2.5f;
        }

        // ---------- estados ----------
        void Cuerpo(in EntradaAnim e, float dt)
        {
            float metaX = 0f, metaY = 0f, metaAlt = 0f; float v = G.Raiz(velLocal.X * velLocal.X + velLocal.Z * velLocal.Z), c = G.Pot(Movimiento.Tambaleo(e.Curadera), 1.3f); bool bola = false;
            if (e.Llevado != 0) { metaX = -G90 * (e.Llevado == 1 ? 0.86f : 0.97f); metaY = e.Llevado == 1 ? Mate.PI : 0f; metaAlt = e.Llevado == 1 ? 1f : 2f; Colgando(e.Llevado); }
            else switch (e.Pose)
            {
                case Estado.Aire: Aire(e, c); break;
                case Estado.Trepando: Trepar(); break;
                case Estado.Flop: metaX = G90 * ladoFlop; metaY = giroFlop; metaAlt = 1f; Flop(v); break;
                case Estado.Caido: metaX = G90 * 0.93f; metaAlt = 1f; Arrastrarse(v); break;
                case Estado.Muerto: metaX = -G90; metaAlt = 1f; Pon(H.Cabeza, 0.1f, 0.35f, 0.2f); Brazo(-1, -0.25f, 1.45f, -0.35f); Brazo(1, 0.1f, 1.75f, -0.6f); Pierna(-1, -0.1f, 0.35f, 0.15f, 0.5f); Pierna(1, -0.35f, 0.22f, 0.75f, 0.4f); rapido = 8f; break;
                case Estado.Sentado: Sentado(e, false); break;
                case Estado.Durmiendo: if (e.EnBanca) Sentado(e, true); else { metaX = -G90 * 0.98f; metaY = 0.35f; metaAlt = 1f; Tirado(); } break;
                case Estado.EnAuto: EnAuto(e); break;
                case Estado.Cargado: EnBrazos(); metaX = -G90 * 0.92f; metaY = G90; metaAlt = 2f; break;
                case Estado.Aturdido: DePie(e, v, c, dt); Mas(H.Cadera, 0.10f * Onda(5f), 0f, 0.16f * Onda(3.1f)); Mas(H.Cabeza, 0.30f * Onda(5.2f), 0f, 0.35f * Onda(5.2f, 1.57f)); Brazo(-1, -0.2f, 0.45f + 0.2f * Onda(4f), -0.4f); Brazo(1, -0.1f, 0.45f + 0.2f * Onda(4.4f), -0.5f); break;
                case Estado.Bailando: Bailar(e); break;
                default: bola = R.Id == "valde" && e.Es(Marca.Agachado) && v > 3.6f; if (bola) { Bolita(); metaAlt = 1f; ruedaAng += v / 0.42f * dt; } else DePie(e, v, c, dt); break;
            }
            if (bola) { cuerpoX.X = Mate.Angulo(ruedaAng); cuerpoX.V = 0f; altura.X = 1f; cuerpoY.X = 0f; return; } ruedaAng = 0f;
            // acostarse y pararse: el cuerpo gira entero alrededor de la cadera, con rebote al caer
            cuerpoX.Paso(metaX, metaX == 0f ? 90f : 75f, metaX == 0f ? 15f : 7.5f, dt); if (metaX != 0f && e.Llevado == 0 && (metaX > 0f && cuerpoX.X > metaX || metaX < 0f && cuerpoX.X < metaX)) { cuerpoX.X = metaX; cuerpoX.V *= -0.32f; }
            cuerpoY.Paso(metaY, 60f, 12f, dt); altura.Paso(metaAlt, 80f, 12f, dt);
        }

        void DePie(in EntradaAnim e, float v, float c, float dt)
        {
            Rasgos r = R; bool agachado = e.Es(Marca.Agachado); float pierna = r.Pierna, w = Mate.Uno(v / 0.9f), corre = G.Paso(4.1f, 5.6f, v), adelante = velLocal.Z >= -0.2f ? 1f : -1f;
            float zancada = Mate.Limitar((0.55f + 0.21f * v) * (pierna / 0.5f), 0.4f, 3.2f); if (r.Andar == Andar.Nervioso) zancada *= 0.72f; if (crocs && corre < 0.5f) zancada *= 0.86f; fase += adelante * v / zancada * Mate.DosPI * dt; if (fase > 1000f) fase -= Mate.DosPI * 100f;
            float A = Mate.Limitar((float)Math.Asin(Mate.Limitar(zancada * 0.25f / pierna, 0f, 0.86f)), 0f, 1.02f) * w; float s1 = Mate.Sen(fase), c1 = Mate.Cos(fase); float lado = w > 0.1f ? Mate.Limitar(velLocal.X / Math.Max(1f, v), -1f, 1f) : 0f;
            float agacha = agachado ? 0.62f : 0f; if (r.Andar == Andar.Encorvado) agacha += 0.10f; float ebrio = c * (1f - 0.30f * corre);
            for (int s = -1; s <= 1; s += 2)
            {
                float f = s < 0 ? s1 : -s1, g = s < 0 ? c1 : -c1, sube = Math.Max(0f, g * adelante) * w; float x = -A * f - 0.35f * corre * sube - agacha * 1.35f, rod = 0.06f + sube * (0.75f + 0.75f * corre) + agacha * 2.35f; float abre = 0.05f + (r.Andar == Andar.Compas ? 0.10f : 0f) + 0.05f * ebrio + (r.Andar == Andar.Pesado ? 0.10f : 0f) + ebrio * 0.14f * N(1.7f, s + 3) * w;
                Pierna(s, x, abre, rod, -(x + rod) * 0.75f + (f > 0.6f ? -0.25f * w : 0f));
            }
            // cadera: sube y baja, se menea
            float baja = pierna * (1f - Mate.Cos(A * s1)) * 0.85f; vuelo = corre * 0.055f * G.Abs(c1); my = -baja + vuelo - agacha * pierna * 0.62f - 0.012f; mx = s1 * (0.014f + 0.018f * w + 0.020f * ebrio) * w; float quieto = 1f - w;
            float vaiven = ebrio * (0.13f * Onda(1.15f) + 0.10f * N(0.6f, 1)), punta = ebrio * (0.10f * Onda(0.83f, 1f) + 0.08f * N(0.5f, 2)); my += quieto * 0.004f * Onda(1.9f); mx += quieto * vaiven * -0.25f;
            float inc = r.Inclina * (r.Inclina > 0f ? 1f + 0.4f * corre : 1f - 0.8f * corre) + corre * 0.24f + w * 0.05f * adelante + agacha * 0.95f; Pon(H.Cadera, inc * 0.45f + punta * 0.6f, s1 * 0.16f * w + lado * 0.35f, s1 * (0.06f + 0.05f * ebrio) * w + vaiven - giro * 0.022f * w);
            Pon(H.Pecho, inc * 0.55f + punta + 0.018f * Onda(1.9f), -s1 * 0.30f * w - lado * 0.15f, -s1 * 0.07f * w + vaiven * 0.7f); Pon(H.Cabeza, -inc * 0.80f - punta * 0.4f + 0.05f * G.Abs(s1) * w, s1 * 0.10f * w, vaiven * -0.9f + 0.10f * ebrio * N(0.9f, 4));
            // brazos de fideo
            float flojo = 0.20f + 0.10f * Onda(1.9f, 0.6f) * quieto; for (int s = -1; s <= 1; s += 2)
            {
                float f = s < 0 ? s1 : -s1; float x = f * (0.55f + 0.55f * corre) * w, codo = -0.22f - 0.20f * w - 0.75f * corre + 0.20f * f * w, abre = 0.16f + flojo * 0.35f + 0.38f * ebrio * (0.6f + 0.4f * N(1.1f, s + 8)) + 0.06f * w;
                if (corre > 0.1f && (r.Andar == Andar.Estirado)) { x = Mate.Mezcla(x, 1.05f + 0.12f * f, corre); codo = Mate.Mezcla(codo, -0.15f, corre); abre = Mate.Mezcla(abre, 0.38f, corre); }                        // brazos para atras
                else if (corre > 0.1f && (ebrio > 0.45f || r.Id == "oriol" || r.Id == "palacios")) { x = Mate.Mezcla(x, -2.2f + 0.5f * Mate.Sen(fase + s), corre); codo = Mate.Mezcla(codo, -0.5f - 0.4f * Mate.Cos(fase + s * 2f), corre); abre = Mate.Mezcla(abre, 0.45f + 0.25f * Mate.Sen(fase * 0.5f + s), corre); }   // aleteando
                if (r.Andar == Andar.Echado && corre < 0.5f) { x += 0.12f; } Brazo(s, x, abre, codo, 0.10f, -0.15f);
            }
            switch (r.Andar)
            {
                case Andar.Trote: if (v < 4.5f) { float bota = 0.026f * G.Abs(Mate.Sen(w > 0.4f ? fase : t * 7.5f)); my += bota; vuelo += bota; if (w < 0.4f) { float q = Mate.Sen(t * 7.5f); Mas(H.MusloI, -0.22f * Math.Max(0f, q)); Mas(H.RodillaI, 0.5f * Math.Max(0f, q)); Mas(H.MusloD, -0.22f * Math.Max(0f, -q)); Mas(H.RodillaD, 0.5f * Math.Max(0f, -q)); Brazo(-1, -0.2f - 0.35f * q, 0.25f, -1.5f); Brazo(1, -0.2f + 0.35f * q, 0.25f, -1.5f); } } break;
                case Andar.Nervioso: { float q = 0.03f + 0.05f * (e.Extra == 1 ? 1f : 0f); mx += q * 0.35f * Onda(61f); mz += q * 0.35f * Onda(53f, 1f); Mas(H.Cabeza, 0.03f * Onda(47f), 0.10f * N(6f, 21), 0.04f * Onda(39f)); if (v > 2f) { Brazo(-1, -1.45f + 0.35f * s1, 0.35f, -0.35f, 0f, 0.4f); Brazo(1, -1.55f - 0.35f * s1, 0.35f, -0.30f, 0f, 0.4f); } break; }
                case Andar.Pesado: Mas(H.Cadera, 0f, s1 * 0.10f * w, s1 * 0.10f * w); Mas(H.Cabeza, 0.05f, 0f, -s1 * 0.10f * w); for (int s = -1; s <= 1; s += 2) Mas(s < 0 ? H.HombroI : H.HombroD, 0f, 0f, 0.20f * s); break;
                case Andar.Culebra: Mas(H.Cadera, 0f, 0.25f * Onda(3.2f), 0.13f * Onda(3.2f)); Mas(H.Pecho, 0f, 0.25f * Onda(3.2f, -1f), -0.20f * Onda(3.2f, -0.9f)); Mas(H.Cabeza, 0f, 0.15f * Onda(3.2f, -2f), 0.20f * Onda(3.2f, -1.9f)); break;
                case Andar.Compas: my += 0.02f * G.Abs(c1) * w; Mas(H.Cadera, 0f, s1 * 0.18f * w); break;
            }
            if (e.ConItemD) MezclaBrazo(1, 0.85f - 0.4f * corre, -0.30f, 0.16f, -1.15f); else Sujetar(r.AgarreD, 1, corre); if (e.ConItemI) MezclaBrazo(-1, 0.85f - 0.4f * corre, -0.30f, 0.16f, -1.15f); else Sujetar(r.AgarreI, -1, corre);
            Intencion(e, v, corre, s1); if (e.Es(Marca.Cargando)) ConCarga(e.LadoCarga);
            if (e.Es(Marca.Linterna) && !e.Es(Marca.Cargando)) MezclaBrazo(1, 1f, -0.95f, 0.10f, -0.62f, 0f);
            if (e.Es(Marca.Peste) && w < 0.5f && Onda(0.9f) > 0.55f) { MezclaBrazo(1, 1f, -0.35f, 0.10f, -0.75f + 0.25f * Onda(26f), 0.35f); mx += 0.006f * Onda(26f); }
            if (e.Es(Marca.Encantada)) { Mas(H.Cabeza, -0.10f, 0f, 0.16f * Onda(2.2f)); MezclaBrazo(-1, 0.8f, -0.85f, 0.05f, -1.9f, 0.55f); MezclaBrazo(1, 0.8f, -0.85f, 0.05f, -1.9f, 0.55f); Mas(H.Cadera, 0f, 0f, 0.08f * Onda(2.2f)); }
            if (e.Es(Marca.Fantasma)) { for (int s = -1; s <= 1; s += 2) { Pierna(s, 0.35f + 0.10f * Onda(2.1f, s), 0.05f, 0.55f, 0.7f); Brazo(s, -1.25f + 0.12f * Onda(1.7f, s), 0.12f, -0.35f, 0f, 0.8f); } my = 0.22f + 0.06f * Onda(1.8f); }
            if (e.Es(Marca.Mojado) && w < 0.6f) { MezclaBrazo(-1, 0.8f, -0.55f, 0.02f, -1.75f, 0.75f); MezclaBrazo(1, 0.8f, -0.55f, 0.02f, -1.75f, 0.75f); mx += 0.004f * Onda(48f); }
            // aburrimiento: cada tanto hace algo
            if (gesto == Gesto.Nada && w < 0.15f && !agachado) { ocio -= dt; if (ocio <= 0f) { ocio = 4f + 6f * G.Azar((int)(t * 13f)); float q = G.Azar((int)(t * 17f) + 9); if ((r.AgarreD == "" || e.ConItemD) && !e.ConItemD) Hacer(q < 0.40f ? Gesto.Rascarse : q < 0.7f && c > 0.3f ? Gesto.Bostezar : Gesto.Saludar, 1.7f); } }
            // mirar: la cabeza acompaña a los ojos
            Mas(H.Cabeza, -e.MiraY * 0.55f, Mate.Limitar(e.MiraX, -1.25f, 1.25f) * 0.62f); Mas(H.Pecho, 0f, Mate.Limitar(e.MiraX, -1.2f, 1.2f) * 0.18f);
        }

        /// <summary>Las dos manos ocupadas en un amigo: por delante, a un lado entre dos, o a tirones hacia atras.</summary>
        void ConCarga(int lado)
        {
            float jadeo = 0.04f * Onda(7f); if (lado == 2) { Brazo(-1, 0.95f, 0.10f, -0.30f); Brazo(1, 0.95f, 0.10f, -0.30f); Mas(H.Cadera, 0.30f); Mas(H.Pecho, 0.35f + jadeo); Mas(H.Cabeza, -0.35f); }
            else if (lado == 0) { Brazo(-1, -1.05f, 0.10f, -0.75f, -0.15f); Brazo(1, -1.05f, 0.10f, -0.75f, -0.15f); Mas(H.Cadera, -0.10f); Mas(H.Pecho, -0.12f + jadeo); Mas(H.Cabeza, 0.15f); }
            else { Brazo(lado, -0.55f, 0.85f, -0.75f); Brazo(-lado, -1.0f, -0.35f, -0.85f); Mas(H.Pecho, -0.06f + jadeo, 0.35f * lado, 0.14f * lado); Mas(H.Cadera, 0f, 0f, 0.08f * lado); Mas(H.Cabeza, 0.05f, 0.15f * lado); }
        }
        void Colgando(int como)
        {
            float q = Onda(5.5f), vv = G.Raiz(velLocal.X * velLocal.X + velLocal.Z * velLocal.Z); rapido = 9f; Pon(H.Cadera, como == 2 ? -0.05f : 0f); Pon(H.Pecho, como == 2 ? 0.30f : 0.25f, 0.05f * q); Pon(H.Cabeza, como == 2 ? -0.55f + 0.08f * q : 0.35f, 0.25f, 0.20f + 0.10f * q);
            if (como == 1) { Brazo(-1, -2.85f, 0.18f, -0.15f); Brazo(1, -2.85f, 0.18f, -0.15f); Pierna(-1, 0.05f + 0.06f * q * vv, 0.12f, 0.12f, 0.5f); Pierna(1, 0.02f - 0.06f * q * vv, 0.16f, 0.20f, 0.5f); }
            else { Brazo(-1, 0.55f + 0.18f * q, 0.35f, -0.15f); Brazo(1, 0.45f - 0.18f * q, 0.65f, -0.35f); Pierna(-1, -0.50f, 0.06f, 0.75f + 0.12f * q, 0.6f); Pierna(1, -0.42f, 0.08f, 0.90f - 0.12f * q, 0.6f); my = 0.02f * q; }
        }
        /// <summary>Dormido en el suelo: de espaldas, una mano en la guata y roncando.</summary>
        void Tirado() { float r = Onda(1.3f); rapido = 6f; Pon(H.Pecho, 0.06f + 0.04f * r); Pon(H.Cabeza, 0.22f, 0.45f, 0.15f); Brazo(1, -0.55f, 0.10f, -1.35f, 0.65f); Brazo(-1, -2.3f, 0.75f, -1.0f); Pierna(-1, -0.05f, 0.16f, 0.10f, 0.5f); Pierna(1, -0.75f, 0.30f, 1.35f, 0.3f); }
        void Bolita() { rapido = 22f; Pon(H.Cadera, 0f); Pon(H.Pecho, 0.95f); Pon(H.Cabeza, 0.85f); for (int s = -1; s <= 1; s += 2) { Brazo(s, -1.35f, 0.12f, -1.55f, 0.4f); Pierna(s, -2.05f, 0.10f, 2.25f, 0.4f); } my = 0.16f; }
        void Sujetar(string como, int s, float corre)
        {
            switch (como)
            {
                case "frente": MezclaBrazo(s, 1f - 0.45f * corre, -0.38f + 0.03f * Onda(2.1f, s), 0.14f, -1.20f); break;
                case "alto": MezclaBrazo(s, 1f - 0.25f * corre, -2.15f + 0.05f * Onda(1.7f), 0.30f, -0.55f); break;
                case "boca": MezclaBrazo(s, 1f - 0.4f * corre, -0.88f, 0.10f, -1.92f + 0.03f * Onda(2.3f), 0.42f); break;
                case "costado": MezclaBrazo(s, 1f, 0.10f, 0.34f, -1.05f, 0.20f); break;
                case "puno": MezclaBrazo(s, 1f - 0.6f * corre, -0.25f, 0.18f, -1.75f + 0.05f * Onda(2f)); break;
                case "saludo": MezclaBrazo(s, 1f - 0.5f * corre, -1.05f + 0.10f * Math.Max(0f, Onda(5f)), 0.12f, -0.55f); break;
                case "apoyo": MezclaBrazo(s, 1f - 0.5f * corre, -0.42f + 0.10f * Mate.Sen(fase), 0.16f, -0.38f); break;
                case "arrastra": MezclaBrazo(s, 1f, 0.42f, 0.30f, -0.18f); break;
            }
        }

        /// <summary>Personajes que quieren algo: persiguen, avisan el ataque, pegan, quedan cansados.</summary>
        void Intencion(in EntradaAnim e, float v, float corre, float s1)
        {
            string id = R.Id; bool sigue = e.Es(Marca.Persiguiendo); byte x = e.Extra; if (!sigue && x == 0) return;
            if (x == 3) { Mas(H.Cadera, 0.35f); Mas(H.Pecho, 0.35f + 0.10f * Onda(6f)); Mas(H.Cabeza, 0.25f); for (int s = -1; s <= 1; s += 2) MezclaBrazo(s, 0.9f, -0.55f, 0.15f, -0.45f, 0.1f); my -= 0.05f; return; }
            switch (id)
            {
                case "hartmann": if (x == 1) { Mas(H.Cadera, 0.45f); Mas(H.Pecho, 0.30f); Mas(H.Cabeza, -0.55f); Brazo(-1, 0.75f, 0.5f, -0.6f); Brazo(1, 0.75f, 0.5f, -0.6f); my -= 0.10f; } else if (x == 2) { Mas(H.Cadera, 0.55f); Mas(H.Cabeza, 0.15f); Brazo(-1, 1.0f, 0.6f, -0.2f); Brazo(1, 1.0f, 0.6f, -0.2f); } break;
                case "rena": if (x == 1) { Mas(H.Cadera, 0.30f); Mas(H.Pecho, 0.42f); Mas(H.Cabeza, 0.55f); Brazo(-1, 0.35f, 0.65f, -0.8f); Brazo(1, 0.35f, 0.65f, -0.8f); float q = Math.Max(0f, Onda(9f)); Mas(H.MusloD, 0.55f * q); Mas(H.RodillaD, 0.6f * q); my -= 0.05f; } else if (x == 2) { Mas(H.Cadera, 0.55f); Mas(H.Pecho, 0.45f); Mas(H.Cabeza, 0.62f); Brazo(-1, 0.95f, 0.75f, -0.3f); Brazo(1, 0.95f, 0.75f, -0.3f); } else { MezclaBrazo(-1, 0.75f, -0.35f + 0.15f * s1, 0.42f, -1.15f, 0f, 0.9f); MezclaBrazo(1, 0.75f, -0.35f - 0.15f * s1, 0.42f, -1.15f, 0f, 0.9f); } break;
                case "vieja_en_bata": if (x == 1) { Mas(H.Pecho, -0.22f, 0.35f); Brazo(1, -2.75f + 0.08f * Onda(30f), 0.25f, -0.75f); Brazo(-1, -1.35f, 0.15f, -0.15f); } else if (x == 2) { Mas(H.Pecho, 0.40f, -0.35f); Brazo(1, -0.75f, 0.10f, -0.05f); rapido = 26f; } else { Brazo(1, -2.35f + 0.2f * Onda(9f), 0.25f, -0.85f); } break;
                case "viejo_120": case "camilo": Brazo(-1, -1.25f + 0.12f * Onda(6f), 0.10f, -1.65f, 0.30f); Brazo(1, -1.15f + 0.12f * Onda(6f, 2f), 0.10f, -1.75f, 0.30f); if (x == 2) { float q = Onda(24f); Brazo(q > 0f ? 1 : -1, -1.55f, 0.0f, -0.05f); rapido = 30f; Mas(H.Pecho, 0.1f, 0.4f * q); } Mas(H.Cadera, -R.Inclina * 0.5f); break;
                case "ninja_pudahuel": if (x == 1) { Brazo(-1, -2.4f, 0.75f, -1.1f, 0f, 0.9f); Brazo(1, -2.4f, 0.75f, -1.1f, 0f, 0.9f); Pierna(1, -1.35f, 0.1f, 1.8f, 0.5f); } else if (x == 2) { Mas(H.Cadera, -0.45f); Pierna(1, -1.75f, 0.1f, 0.05f, -0.4f); Brazo(-1, -1.3f, 0.6f, -1.4f); Brazo(1, 0.4f, 0.7f, -1.2f); rapido = 26f; } break;
                case "pacos": case "segurito": case "guardia_candelaria": if (x == 1) { Brazo(1, -1.55f, 0.05f, -0.05f); Mas(H.Cabeza, 0.05f); } else if (x == 2) { Brazo(-1, -1.6f, 0.05f, -0.1f, 0f, -0.9f); Mas(H.Pecho, -0.1f); } break;
                case "influencer": case "promotora": case "la_ex": case "la_del_after": case "la_cobra": case "dj": case "bruja_tarot": default:
                    if (x == 1) { Brazo(-1, -0.75f, 0.10f, -1.7f, 0.45f); if (R.AgarreD != "alto") Brazo(1, -0.75f, 0.10f, -1.7f, 0.45f); Mas(H.Cabeza, -0.05f, 0f, 0.22f * Onda(6f)); my += 0.02f * G.Abs(Onda(8f)); }
                    else { float q = x == 2 ? 0.25f : 0f; Brazo(-1, -1.45f - q + 0.12f * Onda(7f), 0.22f, -0.25f, 0f, 0.5f); if (R.AgarreD != "alto" && R.AgarreD != "boca") Brazo(1, -1.45f - q + 0.12f * Onda(7f, 2f), 0.22f, -0.25f, 0f, 0.5f); Mas(H.Pecho, 0.12f); }
                    break;
            }
        }

        void Aire(in EntradaAnim e, float c)
        {
            float sube = Mate.Limitar(velLocal.Y / 5f, -1f, 1f), k = 0.5f + 0.5f * sube; Pon(H.Cadera, 0.10f + 0.18f * k); Pon(H.Pecho, 0.05f); Pon(H.Cabeza, -0.25f * k + 0.25f * (1f - k)); Pierna(-1, -0.95f * k - 0.15f, 0.12f, 1.35f * k + 0.25f, 0.4f); Pierna(1, 0.30f * k - 0.25f, 0.12f, 0.65f * k + 0.30f, 0.4f);
            float al = 0.35f * Onda(22f) * (1f - k); for (int s = -1; s <= 1; s += 2) Brazo(s, -0.55f - 0.6f * k, 0.95f + 0.95f * (1f - k) + al * s, -0.45f); rapido = 16f; if (R.Id == "vicho") { Brazo(1, -2.9f, 0.1f, 0f); Brazo(-1, 0.4f, 0.4f, -1.2f); }
        }
        void Trepar()
        {
            float q = t * 7f, s1 = Mate.Sen(q); Pon(H.Cadera, 0.10f, 0.12f * s1, 0.10f * s1); Pon(H.Pecho, -0.05f, -0.15f * s1, -0.12f * s1); Pon(H.Cabeza, -0.55f, 0.15f * s1); mz = 0.02f; my = 0.03f * Mate.Cos(q * 2f);
            for (int s = -1; s <= 1; s += 2) { float f = s1 * s; Brazo(s, -2.45f - 0.45f * f, 0.22f, -0.55f + 0.50f * f, 0f, 0.6f); Pierna(s, -0.75f + 0.60f * f, 0.30f, 1.25f - 0.60f * f, 0.3f); }
        }
        void Flop(float v)
        {   // desparramado: brazos y piernas van a cualquier lado y tiritan con la velocidad del resbalon
            float a = Mate.Uno(v / 4f), vivo = (float)Math.Exp(-tEstado * 1.6f), f = 0.25f + a; rapido = 9f; int k = semilla + (int)giroFlop;
            Pon(H.Pecho, -0.12f * ladoFlop + 0.15f * f * N(5f, 31), 0.25f * f * N(4f, 32), 0.25f * f * N(4.5f, 33)); Pon(H.Cabeza, -0.35f * ladoFlop + 0.35f * f * N(6f, 34), 0.5f * N(1.2f, 35), 0.4f * f * N(5.5f, 36));
            for (int s = -1; s <= 1; s += 2) { Brazo(s, -0.3f * ladoFlop + 0.9f * f * N(5f, 40 + s), 1.55f + 0.55f * N(0.7f, 44 + s) + 0.7f * f * N(6f, 48 + s), -0.35f + 0.55f * f * N(7f, 52 + s)); Pierna(s, 0.30f * N(0.5f, 56 + s) + 0.55f * f * N(5.5f, 60 + s), 0.42f + 0.18f * N(0.6f, 64 + s), 0.35f + 0.45f * (0.5f + 0.5f * N(0.8f, 68 + s)) + 0.5f * f * Math.Max(0f, N(6f, 72 + s)), 0.6f); }
            my = 0.10f * vivo * G.Abs(Mate.Sen(tEstado * 11f)) * a;
        }
        void Arrastrarse(float v)
        {
            float w = Mate.Uno(v / 0.35f), q = t * 5.2f, s1 = Mate.Sen(q); rapido = 10f; Pon(H.Pecho, -0.42f, 0.18f * s1 * w, 0.12f * s1 * w); Pon(H.Cabeza, -0.75f + 0.06f * Onda(2f), 0.2f * N(0.6f, 80) - 0.10f * s1 * w, 0.12f * N(0.7f, 81));
            for (int s = -1; s <= 1; s += 2) { float f = s1 * s; Brazo(s, -2.35f - 0.55f * f * w, 0.42f, -0.85f + 0.65f * f * w); Pierna(s, 0.10f + 0.10f * f * w, 0.18f, 0.12f + 0.15f * w * Math.Max(0f, f), 0.9f); }
            if (w < 0.4f) { float pide = 0.5f + 0.5f * Onda(1.1f); Brazo(1, -2.75f - 0.25f * pide, 0.25f, -0.15f - 0.3f * pide, 0f, 0.3f * Onda(9f)); }                                                                                     // pide ayuda con la mano
        }
        void Sentado(in EntradaAnim e, bool duerme)
        {
            my = 0.46f - R.YCadera; mz = -0.05f; float res = Onda(duerme ? 1.3f : 1.9f); Pon(H.Cadera, duerme ? -0.22f : -0.10f, 0f, duerme ? 0.10f : 0.03f * Onda(0.7f)); Pon(H.Pecho, (duerme ? 0.22f : 0.08f) + 0.035f * res, 0f, duerme ? 0.12f : 0f); Pon(H.Cabeza, duerme ? 0.62f + 0.05f * res : 0.05f, 0f, duerme ? 0.42f + 0.03f * res : 0f); if (!duerme) Mas(H.Cabeza, -e.MiraY * 0.5f, Mate.Limitar(e.MiraX, -1.2f, 1.2f) * 0.7f);
            float dob = Mate.Limitar(G90 + (R.Pierna - 0.5f) * 0.9f, 1.3f, 2.2f); for (int s = -1; s <= 1; s += 2) { Pierna(s, -G90 * 0.96f - 0.05f, 0.14f, dob * 0.95f + 0.10f * Onda(3f, s) * (duerme ? 0f : 1f), 0.05f); Brazo(s, duerme ? -0.15f : -0.62f, 0.16f, duerme ? -0.15f : -0.62f, 0.15f); } if (!duerme) { Sujetar(R.AgarreD, 1, 0f); Sujetar(R.AgarreI == "arrastra" ? "" : R.AgarreI, -1, 0f); }
        }
        void EnAuto(in EntradaAnim e)
        {   // la altura la pone el asiento: aqui la cadera queda en el origen
            my = -R.YCadera; Pon(H.Cadera, -0.16f); Pon(H.Pecho, 0.06f + 0.02f * Onda(1.9f), 0f, 0.05f * N(0.9f, 90)); Pon(H.Cabeza, 0.06f, 0.35f * N(0.35f, 91), 0.10f * N(0.8f, 92)); for (int s = -1; s <= 1; s += 2) { Pierna(s, -G90 * 0.98f, 0.10f, 0.55f, 0.1f); if (e.Chofer) Brazo(s, -1.12f + 0.12f * s * N(0.8f, 93), 0.02f, -0.42f, 0.12f); else Brazo(s, -0.62f, 0.10f, -0.85f, 0.25f); }
            if (e.Dormido) { float r = Onda(1.3f); Pon(H.Pecho, 0.24f + 0.03f * r, 0f, 0.10f); Pon(H.Cabeza, 0.52f + 0.05f * r, 0f, 0.46f); Brazo(-1, -0.25f, 0.06f, -0.55f, 0.15f); Brazo(1, -0.30f, 0.06f, -0.50f, 0.15f); }
        }
        void EnBrazos() { float q = Onda(5.5f); Pon(H.Pecho, 0.28f); Pon(H.Cabeza, -0.25f + 0.06f * q, 0f, 0.25f); Brazo(-1, 0.45f + 0.12f * q, 0.6f, -0.2f); Brazo(1, -0.55f, 0.15f, -0.9f, 0.3f); Pierna(-1, -0.75f, 0.06f, 1.05f + 0.15f * q, 0.6f); Pierna(1, -0.62f, 0.06f, 1.20f - 0.15f * q, 0.6f); rapido = 9f; }

        void Bailar(in EntradaAnim e)
        {
            float b = t * Mate.DosPI * 1.65f, s1 = Mate.Sen(b), c1 = Mate.Cos(b), m = Mate.Sen(b * 0.5f), cm = Mate.Cos(b * 0.5f); int cual = ((e.Baile % 6) + 6) % 6; my = -0.035f + 0.035f * c1; rapido = 18f; Pierna(-1, -0.10f, 0.12f, 0.20f - 0.10f * c1); Pierna(1, -0.10f, 0.12f, 0.20f - 0.10f * c1);
            switch (cual)
            {
                case 0: // manos arriba y cadera de lado a lado
                    mx = 0.05f * m; Pon(H.Cadera, 0f, 0.15f * m, 0.22f * m); Pon(H.Pecho, 0f, 0f, -0.30f * m); Pon(H.Cabeza, 0.12f * c1, 0f, 0.18f * m); Brazo(-1, -2.75f, 0.35f + 0.25f * m, -0.45f + 0.3f * s1); Brazo(1, -2.75f, 0.35f - 0.25f * m, -0.45f - 0.3f * s1); Mas(H.MusloI, -0.35f * Math.Max(0f, m)); Mas(H.RodillaI, 0.6f * Math.Max(0f, m)); Mas(H.MusloD, -0.35f * Math.Max(0f, -m)); Mas(H.RodillaD, 0.6f * Math.Max(0f, -m)); break;
                case 1: // robot
                    { float q = (float)Math.Floor(t * 3.3f), z = G.Azar((int)q + semilla) > 0.5f ? 1f : -1f; rapido = 30f; Pon(H.Pecho, 0f, 0.45f * z); Pon(H.Cabeza, 0f, -0.55f * z); Brazo(-1, z > 0f ? -1.55f : 0f, 0.35f, z > 0f ? -1.55f : -1.55f); Brazo(1, z < 0f ? -1.55f : 0f, 0.35f, -1.55f); my = -0.03f * G.Azar((int)q * 3); break; }
                case 2: // cumbia: pasito corto y manos adelante
                    mx = 0.09f * m; mz = 0.03f * s1; Pon(H.Cadera, 0.05f, 0.35f * m, 0.14f * m); Pon(H.Pecho, 0.02f, -0.30f * m, -0.10f * m); Pon(H.Cabeza, 0.05f, 0.1f * m, 0.12f * m); Brazo(-1, -0.65f + 0.30f * m, 0.35f, -1.25f); Brazo(1, -0.65f - 0.30f * m, 0.35f, -1.25f); Mas(H.MusloI, -0.45f * Math.Max(0f, cm), 0f, -0.10f); Mas(H.RodillaI, 0.75f * Math.Max(0f, cm)); Mas(H.MusloD, -0.45f * Math.Max(0f, -cm), 0f, 0.10f); Mas(H.RodillaD, 0.75f * Math.Max(0f, -cm)); break;
                case 3: // molino con los dos brazos
                    Pon(H.Cadera, 0.08f, 0f, 0.10f * s1); Pon(H.Pecho, 0.10f * c1); Pon(H.Cabeza, 0.25f * c1); Brazo(-1, -1.35f + 0.55f * s1, 0.05f, -1.15f + 0.55f * c1, 0.35f); Brazo(1, -1.35f - 0.55f * s1, 0.05f, -1.15f - 0.55f * c1, 0.35f); break;
                case 4: // salto con puño
                    my = 0.10f * Math.Max(0f, s1) - 0.03f; Pon(H.Cadera, 0.05f); Pon(H.Cabeza, -0.2f + 0.2f * c1); Brazo(1, -2.7f + 0.45f * s1, 0.12f, -0.55f - 0.4f * c1); Brazo(-1, -0.3f, 0.35f, -1.4f); Mas(H.RodillaI, 0.5f * Math.Max(0f, s1)); Mas(H.RodillaD, 0.5f * Math.Max(0f, s1)); break;
                default: // barrido de brazos rectos, uno por delante y otro por atras
                    { float z = G.Paso(-0.4f, 0.4f, m) * 2f - 1f; mx = -0.06f * z; Pon(H.Cadera, 0f, 0f, -0.18f * z); Pon(H.Pecho, 0f, 0f, 0.12f * z); Brazo(-1, z * 0.35f, 0.15f - 0.75f * z, 0f); Brazo(1, z * 0.35f, 0.15f + 0.75f * z, 0f); break; }
            }
        }

        void Vibrar(in EntradaAnim e) { float q = Math.Max(0f, Mate.Sen(t * 2.4f)); mx += 0.012f * Onda(70f) * q; my += 0.03f * q * G.Abs(Onda(20f)); Mas(H.Cadera, 0f, 0f, 0.06f * Onda(20f) * q); }
        void Lomo(in EntradaAnim e) { aplasta.V += 0.0f; my = 0f; }

        // ---------- gestos sueltos encima de lo que este haciendo ----------
        void Gestos(in EntradaAnim e, float dt)
        {
            gT += dt; if (gT >= gDur) { gesto = Gesto.Nada; return; } float p = gT / gDur, w = Mate.Uno(p / 0.18f) * Mate.Uno((1f - p) / 0.22f); if (e.Pose == Estado.Flop || e.Pose == Estado.Caido || e.Pose == Estado.Muerto) return;
            switch (gesto)
            {
                case Gesto.Empujar: { float q = p < 0.28f ? -p / 0.28f : 1f; rapido = 30f; if (q < 0f) { MezclaBrazo(-1, 1f, -0.35f, 0.15f, -1.9f); MezclaBrazo(1, 1f, -0.35f, 0.15f, -1.9f); Mas(H.Pecho, -0.15f); } else { MezclaBrazo(-1, w, -1.55f, 0.02f, -0.02f, 0.05f, -1.1f); MezclaBrazo(1, w, -1.55f, 0.02f, -0.02f, 0.05f, -1.1f); Mas(H.Cadera, 0.22f * w); Mas(H.Pecho, 0.30f * w); mz += 0.10f * w; } break; }
                case Gesto.Usar: rapido = 18f; MezclaBrazo(1, w, -1.35f, 0.05f, -0.30f); Mas(H.Pecho, 0.18f * w, -0.25f * w); break;
                case Gesto.Recoger: rapido = 18f; MezclaBrazo(1, w, -1.0f, 0.10f, -0.10f); Mas(H.Cadera, 0.75f * w); Mas(H.Pecho, 0.35f * w); my -= 0.16f * w; Mas(H.RodillaI, 0.75f * w); Mas(H.RodillaD, 0.75f * w); Mas(H.MusloI, -0.95f * w); Mas(H.MusloD, -0.95f * w); break;
                case Gesto.Comer: { float q = Onda(15f); MezclaBrazo(1, w, -0.95f + 0.06f * q, 0.05f, -1.95f, 0.50f); Mas(H.Cabeza, 0.12f * w + 0.05f * q * w); break; }
                case Gesto.Tomar: MezclaBrazo(1, w, -1.55f, 0.08f, -1.70f, 0.42f); Mas(H.Cabeza, -0.55f * w); Mas(H.Pecho, -0.18f * w); break;
                case Gesto.Gritar: MezclaBrazo(-1, w, -1.20f, 0.12f, -2.0f, 0.35f); MezclaBrazo(1, w, -1.20f, 0.12f, -2.0f, 0.35f); Mas(H.Pecho, -0.22f * w + 0.03f * Onda(34f)); Mas(H.Cabeza, -0.22f * w + 0.03f * Onda(31f)); break;
                case Gesto.Reir: { float q = Onda(21f); MezclaBrazo(-1, w, -0.55f, 0.05f, -1.55f, 0.75f); if (R.AgarreD == "") MezclaBrazo(1, w, -0.55f, 0.05f, -1.55f, 0.75f); Mas(H.Pecho, (0.10f + 0.09f * q) * w); Mas(H.Cabeza, (-0.22f + 0.10f * q) * w, 0f, 0.10f * Onda(6f) * w); my += 0.012f * q * w; guaY.V += q * 0.05f; break; }
                case Gesto.Dolor: rapido = 24f; Mas(H.Cadera, -0.15f * w); Mas(H.Pecho, -0.28f * w, 0.3f * w); Mas(H.Cabeza, -0.30f * w, 0.2f * w, 0.2f * w); MezclaBrazo(-1, w * 0.8f, -0.9f, 0.9f, -0.9f); MezclaBrazo(1, w * 0.8f, -0.6f, 0.9f, -1.1f); break;
                case Gesto.Asustar: rapido = 22f; MezclaBrazo(-1, w, -1.6f, 0.45f, -2.05f, 0.1f); MezclaBrazo(1, w, -1.6f, 0.45f, -2.05f, 0.1f); Mas(H.Pecho, -0.20f * w); mx += 0.008f * Onda(55f); break;
                case Gesto.Poder: { float q = p < 0.3f ? 0f : 1f; rapido = 20f; if (q < 0.5f) { MezclaBrazo(-1, w, 0.3f, 0.15f, -1.7f); MezclaBrazo(1, w, 0.3f, 0.15f, -1.7f); my -= 0.10f * w; Mas(H.RodillaI, 0.45f * w); Mas(H.RodillaD, 0.45f * w); Mas(H.MusloI, -0.3f * w); Mas(H.MusloD, -0.3f * w); } else { MezclaBrazo(-1, w, -2.5f, 0.55f, -0.15f); MezclaBrazo(1, w, -2.5f, 0.55f, -0.15f); Mas(H.Pecho, -0.22f * w); Mas(H.Cabeza, -0.28f * w); my += 0.03f * w; } break; }
                case Gesto.Lanzar: rapido = 28f; if (p < 0.4f) { MezclaBrazo(1, 1f, -2.6f, 0.25f, -1.35f); Mas(H.Pecho, -0.15f, 0.35f); } else { MezclaBrazo(1, w, -1.0f, 0.05f, 0f); Mas(H.Pecho, 0.30f * w, -0.35f * w); } break;
                case Gesto.Saludar: MezclaBrazo(1, w, -2.55f, 0.45f, -0.55f + 0.45f * Onda(13f)); Mas(H.Cabeza, 0f, 0f, 0.12f * w); break;
                case Gesto.Rascarse: MezclaBrazo(1, w, -2.35f, 0.42f, -1.85f + 0.12f * Onda(24f), 0.15f); Mas(H.Cabeza, 0.10f * w, 0f, -0.20f * w); break;
                case Gesto.Bostezar: MezclaBrazo(-1, w, -1.9f, 1.25f, -1.5f); MezclaBrazo(1, w, -2.2f, 1.15f, -1.2f); Mas(H.Pecho, -0.25f * w); Mas(H.Cabeza, -0.30f * w); break;
                case Gesto.Tropezar: { float q = Mate.Sen(p * Mate.PI); rapido = 22f; Mas(H.Cadera, 0.35f * q); Mas(H.Pecho, 0.45f * q); Mas(H.Cabeza, -0.35f * q); for (int s = -1; s <= 1; s += 2) MezclaBrazo(s, q, -1.6f + 0.9f * Mate.Sen(t * 24f + s), 0.95f, -0.3f); my -= 0.05f * q; break; }
                case Gesto.Vomitar: Mas(H.Cadera, 0.45f * w); Mas(H.Pecho, (0.55f + 0.10f * Onda(15f)) * w); Mas(H.Cabeza, 0.15f * w); MezclaBrazo(-1, w, -0.95f, 0.18f, -0.55f); MezclaBrazo(1, w, -0.95f, 0.18f, -0.55f); Mas(H.RodillaI, 0.35f * w); Mas(H.RodillaD, 0.35f * w); Mas(H.MusloI, -0.35f * w); Mas(H.MusloD, -0.35f * w); my -= 0.05f * w; break;
                case Gesto.Pisoton: rapido = 24f; if (p < 0.45f) { Mas(H.MusloD, -1.25f); Mas(H.RodillaD, 1.35f); MezclaBrazo(-1, 1f, -2.3f, 0.7f, -0.4f); MezclaBrazo(1, 1f, -2.3f, 0.7f, -0.4f); my += 0.04f; } else { my -= 0.07f * w; Mas(H.Pecho, 0.35f * w); MezclaBrazo(-1, w, 0.2f, 0.9f, -0.2f); MezclaBrazo(1, w, 0.2f, 0.9f, -0.2f); } break;
            }
        }

        // ---------- quiltro ----------
        void AnimarPerro(in EntradaAnim e, float dt)
        {
            float v = G.Raiz(velLocal.X * velLocal.X + velLocal.Z * velLocal.Z), w = Mate.Uno(v / 0.6f), corre = G.Paso(3.2f, 5f, v), zancada = 0.45f + 0.16f * v; fase += v / zancada * Mate.DosPI * dt; float s1 = Mate.Sen(fase), c1 = Mate.Cos(fase), A = (0.42f + 0.35f * corre) * w; bool botado = e.Pose == Estado.Flop || e.Pose == Estado.Muerto || e.Pose == Estado.Caido || e.Pose == Estado.Aturdido, sentado = e.Pose == Estado.Sentado || e.Pose == Estado.Durmiendo;
            for (int s = -1; s <= 1; s += 2) for (int d = 0; d < 2; d++) { int h = d == 0 ? (s < 0 ? H.HombroI : H.HombroD) : (s < 0 ? H.MusloI : H.MusloD); float q = Mate.Mezcla(s * (d == 0 ? 1f : -1f) * s1, d == 0 ? s1 : Mate.Sen(fase + 2.4f), corre), g = Mate.Mezcla(s * (d == 0 ? 1f : -1f) * c1, d == 0 ? c1 : Mate.Cos(fase + 2.4f), corre); meta[h] = new V3(-A * q, 0f, 0.03f * s); meta[h + 1] = new V3((d == 0 ? -1f : 1f) * Math.Max(0f, g) * 0.8f * w + (d == 1 ? 0.12f : 0f), 0f, 0f); }
            my = 0.02f * G.Abs(c1) * w + 0.05f * corre * Math.Max(0f, c1); Pon(H.Cadera, 0.12f * corre * s1, 0.10f * s1 * w); Pon(H.Pecho, -0.12f * corre * s1, -0.10f * s1 * w); Pon(H.Cabeza, 0.05f * Onda(1.9f) - e.MiraY * 0.5f, Mate.Limitar(e.MiraX, -1.2f, 1.2f) * 0.7f, 0.18f * N(0.4f, 5) * (1f - w));
            float metaZ = 0f; if (e.Extra == 1) { Mas(H.Pecho, 0.22f); Mas(H.Cabeza, -0.10f); my -= 0.03f; } else if (e.Extra == 2) { float q = Math.Max(0f, Onda(17f)); Mas(H.Pecho, -0.25f * q); Mas(H.Cabeza, -0.35f * q); my += 0.02f * q; }
            if (sentado) { Mas(H.Cadera, -0.75f); Mas(H.Pecho, 0.55f); Pon(H.MusloI, -0.9f, 0f, -0.2f); Pon(H.RodillaI, 1.3f); Pon(H.MusloD, -0.9f, 0f, 0.2f); Pon(H.RodillaD, 1.3f); my -= 0.13f; Mas(H.HombroI, 0.2f); Mas(H.HombroD, 0.2f); } if (botado) { metaZ = 1.75f; for (int s = -1; s <= 1; s += 2) { Pon(s < 0 ? H.HombroI : H.HombroD, -0.4f + 0.3f * Onda(6f, s), 0f, 0.3f * s); Pon(s < 0 ? H.MusloI : H.MusloD, 0.5f + 0.3f * Onda(6f, s + 2), 0f, 0.3f * s); } }
            cuerpoX.Paso(0f, 90f, 14f, dt); cuerpoY.Paso(metaZ, 70f, 9f, dt); altura.Paso(botado ? 3f : 0f, 80f, 13f, dt);
        }

        // ---------- del plan a los huesos ----------
        float Tobillo(int muslo) { V3 p = Rot[muslo + 1].Rotar(C.Local[muslo + 2]) + C.Local[muslo + 1]; p = Rot[muslo].Rotar(new V3(p.X, p.Y * piernaAuto, p.Z)) + C.Local[muslo]; return (Pos[H.Cadera] + Rot[H.Cadera].Rotar(p)).Y; }
        void Aplicar(in EntradaAnim e, float dt)
        {
            for (int i = 1; i < H.OrejaI; i++) { V3 g = ang[i]; if (i == H.Cabeza) { g.X += cabX.X; g.Z += cabZ.X; } Rot[i] = Q4.Euler(g.X, g.Y, g.Z); }
            float s = aplasta.X, sy = 1f + s, sx = 1f / G.Raiz(Math.Max(0.4f, sy)), k = R.Escala; Esc[H.Raiz] = new V3(sx * k, sy * k, sx * k); Rot[H.Raiz] = Q4.Id; Pos[H.Raiz] = new V3(0f, 0f, 0f);
            V3 cad = C.Local[H.Cadera]; float yc = cad.Y + ly; Q4 rc = Rot[H.Cadera];
            if (R.Molde == Molde.Perro) { float a = Mate.Uno(altura.X / 3f); yc = Mate.Mezcla(yc, 0.16f, a); rc = Q4.RZ(cuerpoY.X) * rc; }
            else if (R.Molde != Molde.Lomo)
            {
                float a = Mate.Uno(altura.X), bajo = R.Fondo + 0.045f + (cuerpoX.X > 0f ? R.Guata * 0.6f : 0f); float yb = altura.X > 1f ? Mate.Mezcla(bajo, 0f, Mate.Uno(altura.X - 1f)) : bajo; yc = Mate.Mezcla(cad.Y, yb, a) + ly; if (G.Abs(cuerpoX.X) > 0.001f || G.Abs(cuerpoY.X) > 0.001f) rc = Q4.Euler(cuerpoX.X, cuerpoY.X, 0f) * rc;
            }
            Pos[H.Cadera] = new V3(cad.X + lx, yc, cad.Z + lz); Rot[H.Cadera] = rc;
            // de pie, el pie mas bajo toca el suelo siempre, sea cual sea el largo de las piernas y lo que hagan las rodillas
            if ((e.Pose == Estado.DePie || e.Pose == Estado.Aturdido) && R.Molde != Molde.Perro && R.Molde != Molde.Lomo && !e.Es(Marca.Fantasma) && altura.X < 0.98f) { float falta = 0.07f + vuelo - Math.Min(Tobillo(H.MusloI), Tobillo(H.MusloD)), k2 = Mate.Uno(1f - altura.X) * Mate.Uno(1f - G.Abs(cuerpoX.X) * 1.5f); Pos[H.Cadera] = Pos[H.Cadera] + new V3(0f, falta * k2, 0f); }
            float resp = 1f + 0.012f * Onda(1.9f); Esc[H.Pecho] = new V3(resp, 1f, resp);
            Pos[H.Guata] = C.Local[H.Guata] + new V3(guaX.X, guaY.X, 0f); float gs = 1f + guaY.X * -2.5f; Esc[H.Guata] = new V3(1f / G.Raiz(gs), gs, 1f);
            Rot[H.OrejaI] = Q4.Euler(oreX.X, 0f, -oreZ.X + 0.05f * Onda(2.3f)); Rot[H.OrejaD] = Q4.Euler(oreX.X, 0f, oreZ.X * 1f - 0.05f * Onda(2.1f)); if (R.Molde == Molde.Perro && e.Extra != 0) { Rot[H.OrejaD] = Q4.Euler(0.35f, 0f, 0f) * Rot[H.OrejaD]; }
            Rot[H.Pelo] = aroIa ? Q4.RY(t * 1.6f) : baliza ? Q4.Euler(pelX.X, t * 7f, pelZ.X) : Q4.Euler(pelX.X, 0f, pelZ.X);
            if (R.Molde == Molde.Perro) { float feliz = e.Extra == 1 ? 0f : e.Extra == 2 ? 0.25f : 1f; Rot[H.Cuelga] = Q4.Euler(e.Extra == 1 ? 0.25f : -0.05f, 0.75f * feliz * Onda(15f), 0f); Rot[H.Cuelga2] = Q4.Euler(0f, 0.65f * feliz * Onda(15f, -0.9f), 0f); }
            else { float fl = tela ? Mate.Uno(velLocal.Z / 5f) : 0f; Rot[H.Cuelga] = Q4.Euler(colX.X + 0.05f * fl * Onda(17f), 0f, colZ.X); Rot[H.Cuelga2] = tela ? Q4.Euler(colX.X * 0.35f + (0.05f + 0.20f * fl) * Onda(13f, -0.8f), 0f, colZ.X * 0.8f + 0.10f * fl * Onda(9f)) : Q4.Euler(colX.X * 0.8f, 0f, colZ.X + (R.Molde == Molde.Celular ? 0.25f * Onda(6f) : 0f)); }
            piernaAuto = Mate.Amort(piernaAuto, e.Pose == Estado.EnAuto ? Mate.Uno(0.30f / (R.Pierna * Math.Max(1f, R.Escala))) : 1f, 16f, dt); Esc[H.MusloI] = Esc[H.MusloD] = new V3(1f, piernaAuto, 1f);   // en el auto se encogen para no salir por el piso
            Pos[H.Aparte] = new V3(0f, e.Pose == Estado.Aire ? 0f : 0.004f * G.Abs(Onda(9f)) * Mate.Uno(G.Abs(velLocal.Z)), 0f); bool parado = e.Pose == Estado.DePie || e.Pose == Estado.Aire || e.Pose == Estado.Bailando || e.Pose == Estado.Aturdido || e.Pose == Estado.Trepando; Esc[H.CosaD] = e.ConItemD || e.Es(Marca.Cargando) ? Nada3 : Uno3; Esc[H.CosaI] = e.ConItemI || e.Es(Marca.Cargando) ? Nada3 : Uno3; Pos[H.CosaD] = Pos[H.CosaI] = new V3(0f, 0f, 0f); if (e.Llevado != 0 || e.Pose == Estado.Durmiendo) Esc[H.Cuelga] = C.R.Lleva("reposera") ? Nada3 : Uno3; else Esc[H.Cuelga] = Uno3; Esc[H.Aparte] = parado ? Uno3 : Nada3;
        }
    }
}
