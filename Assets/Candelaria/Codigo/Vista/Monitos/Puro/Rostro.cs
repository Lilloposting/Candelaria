using System;

namespace Cande.Puro
{
    /// <summary>La cara: parpados curados, pestañeo a destiempo, pupilas que se van solas, cejas y boca que modula lo que dice.</summary>
    public sealed partial class Animador
    {
        float pestanea, cerrando = -1f, durP = 0.17f, cie = 0.5f, baj = 0.5f, abre, ancho = 1f, sonr, cejY, cejZ, pup = 1f, ojX, ojY, vomita; string habla; float hT; bool grita; const float LetrasPorSegundo = 15f;

        /// <summary>Se va de waja: la boca queda abierta aunque lo hayan botado al mismo tiempo.</summary>
        public void Wajear() { vomita = 1.7f; if (antes == Estado.DePie) Hacer(Gesto.Vomitar); aplasta.V -= 3f; }
        public bool Habla { get { return habla != null; } }
        /// <summary>Cuanto dura una frase en la boca. Sirve para globos y voces.</summary>
        public static float DuracionHabla(string txt) { return string.IsNullOrEmpty(txt) ? 0f : Mate.Limitar(txt.Length / LetrasPorSegundo + 0.15f, 0.4f, 7f); }
        public void Decir(string txt)
        {
            if (string.IsNullOrEmpty(txt)) return; habla = txt; hT = 0f; int may = 0, let = 0; for (int i = 0; i < txt.Length; i++) if (char.IsLetter(txt[i])) { let++; if (char.IsUpper(txt[i])) may++; } grita = txt.IndexOf('!') >= 0 || let > 3 && may > let * 0.7f;
            if (txt.IndexOf("jaja", StringComparison.OrdinalIgnoreCase) >= 0 || txt.IndexOf("jaha", StringComparison.OrdinalIgnoreCase) >= 0) Hacer(Gesto.Reir, Mate.Limitar(DuracionHabla(txt), 0.9f, 2.2f)); else if (grita && gesto == Gesto.Nada && txt.IndexOf('¡') >= 0 && antes == Estado.DePie) Hacer(Gesto.Gritar, Mate.Limitar(DuracionHabla(txt), 0.7f, 1.6f));
        }

        void Cara(in EntradaAnim e, float dt)
        {
            Rasgos r = R; float c = Movimiento.Tambaleo(e.Curadera), mA = r.Abre, mW = r.AnchoBoca, mS = r.Sonrisa, mC = Mate.Limitar(0.05f + r.Curado * 0.56f + c * 0.24f, 0f, 0.72f), mB = 0.38f + 0.22f * r.Curado, mY = r.CejaAlta * 0.012f, mZ = r.CejaAlta < 0f ? -r.CejaAlta * 0.45f : -0.10f * r.Curado, mP = 1f; bool cerrado = false, loco = false;
            switch (e.Pose)
            {
                case Estado.Aire: mC *= 0.35f; mB = 0.1f; mA = 0.35f; mW = 0.85f; mY = 0.02f; mP = 0.8f; break;
                case Estado.Flop: mC *= 0.6f; mA = 0.55f; mW = 0.9f; mS = -0.4f; mY = 0.015f; mZ = -0.35f; mP = 0.6f; loco = true; break;
                case Estado.Caido: if (e.Llevado != 0) { cerrado = true; mA = 0.2f; break; } mC = Math.Max(mC, 0.42f); mA = 0.22f + 0.12f * Onda(2.2f); mS = -0.8f; mY = 0.014f; mZ = -0.55f; break;
                case Estado.Muerto: cerrado = true; mA = 0.30f; mS = -0.2f; mZ = -0.2f; break;
                case Estado.EnAuto: if (e.Dormido) { cerrado = true; mA = 0.18f + 0.14f * Math.Max(0f, Onda(1.3f)); mW = 0.65f; mZ = -0.15f; } break;
                case Estado.Durmiendo: cerrado = true; mA = 0.16f + 0.16f * Math.Max(0f, Onda(1.3f)); mW = 0.65f; mZ = -0.15f; break;
                case Estado.Cargado: if (e.Llevado != 0) { cerrado = true; mA = 0.22f; mW = 0.7f; break; } mC = Math.Max(mC, 0.62f); mS = 0.55f; mA = 0.06f; break;
                case Estado.Aturdido: mC *= 0.5f; mA = 0.32f; mS = -0.3f + 0.4f * Onda(5f); mW = 0.8f; mP = 0.55f; loco = true; break;
                case Estado.Bailando: mS = 0.95f; mA = 0.22f + 0.10f * Onda(10.4f); mW = 1.15f; mY = 0.008f; break;
            }
            if (e.Es(Marca.Encantada)) { mS = 0.9f; mC = Math.Max(0.30f, mC); mA = 0.10f; mP = 1.35f; mY = 0.014f; mZ = -0.3f; } if (e.Es(Marca.Furiosa) || e.Es(Marca.Persiguiendo) && r.CejaAlta <= 0f) { mZ = 0.55f; mY = -0.010f; mC = Math.Min(mC, 0.32f); mS = -0.45f; mA = Math.Max(mA, 0.16f); } if (e.Es(Marca.Fantasma)) { mA = 0.35f; mW = 0.7f; }
            if (r.Id == "promotora" || r.Id == "don_comedia") { mS = 1f; mA = Math.Max(mA, 0.38f); mW = 1.2f; } if (r.Molde == Molde.Perro) { mS = 0.8f; mA = Math.Max(mA, e.Extra == 2 ? 0.2f + 0.6f * Math.Max(0f, Onda(17f)) : 0.30f + 0.06f * Onda(9f)); mW = 1.05f; }
            switch (gesto)
            {
                case Gesto.Comer: mA = 0.22f + 0.22f * Onda(15f); mW = 0.85f; mB = 0.7f; break; case Gesto.Tomar: mA = 0.25f; mW = 0.55f; cerrado = gT > 0.35f && gT < gDur - 0.25f; break; case Gesto.Gritar: mA = 0.95f; mW = 0.95f; mC = Math.Min(mC, 0.45f); mB = 0.75f; mZ = 0.25f; mY = 0.012f; break; case Gesto.Reir: mA = 0.62f + 0.22f * Onda(21f); mS = 1f; mW = 1.15f; mC = 0.80f; mB = 0.95f; mY = 0.012f; break;
                case Gesto.Dolor: mC = 0.85f; mB = 0.95f; mA = 0.35f; mS = -0.7f; mW = 1.1f; mZ = -0.4f; break; case Gesto.Asustar: mC = 0f; mB = 0f; mA = 0.65f; mS = -0.3f; mW = 0.8f; mP = 0.5f; mY = 0.03f; mZ = -0.3f; break; case Gesto.Poder: mC = 0.12f; mA = gT > gDur * 0.3f ? 0.8f : 0.1f; mS = 0.6f; mY = 0.015f; mZ = 0.3f; break; case Gesto.Bostezar: mA = 0.95f * Mate.Sen(Mate.Uno(gT / gDur) * Mate.PI); mW = 0.8f; mC = 0.85f; mY = 0.02f; break; case Gesto.Empujar: mA = 0.3f; mZ = 0.4f; mS = -0.2f; break; case Gesto.Tropezar: mC *= 0.3f; mA = 0.55f; mP = 0.7f; mY = 0.02f; break; case Gesto.Pisoton: mZ = 0.6f; mA = 0.4f; mS = -0.5f; break;
            }
            if (vomita > 0f || gesto == Gesto.Vomitar) { vomita -= dt; mA = 1f; mW = 1.05f; mS = -0.4f; mC = 0.70f; mB = 0.9f; mY = 0.02f; mZ = -0.6f; }
            // ---- hablar: cada letra pone una forma de boca ----
            if (habla != null)
            {
                hT += dt * (r.Id == "tala" ? 1.9f : 1f); int i = (int)(hT * LetrasPorSegundo); if (hT > DuracionHabla(habla)) habla = null;
                else { float a, w; Letra(i < habla.Length ? habla[i] : 'm', out a, out w); float k = grita ? 1.45f : 1f; mA = Math.Max(mA * 0.3f, Mate.Uno(a * k)); mW = w * (grita ? 1.1f : 1f); mY += 0.006f * N(4f, 60); if (grita) mC = Math.Min(mC, 0.45f); }
            }
            else if (e.Es(Marca.Hablando)) { float q = 0.5f + 0.5f * N(9f, 61); mA = Math.Max(mA, 0.55f * q); mW = 0.85f + 0.25f * N(5f, 62); }

            // ---- pestañeo: lento si esta curado, y un ojo antes que el otro ----
            pestanea -= dt; if (pestanea <= 0f) { cerrando = 0f; durP = 0.16f + 0.35f * c * G.Azar((int)(t * 31f)); pestanea = 1.6f + 4.5f * G.Azar((int)(t * 37f) + semilla); } if (cerrando >= 0f) { cerrando += dt; if (cerrando > durP + 0.12f) cerrando = -1f; }
            float k1 = 1f - (float)Math.Exp(-15f * dt), k2 = 1f - (float)Math.Exp(-(habla != null ? 26f : 16f) * dt); if (primera) { k1 = 1f; k2 = 1f; }
            cie += ((cerrado ? 1.02f : mC) - cie) * k1; baj += (mB - baj) * k1; abre += (mA - abre) * k2; ancho += (mW - ancho) * k2; sonr += (mS - sonr) * k1; cejY += (mY - cejY) * k1; cejZ += (mZ - cejZ) * k1; pup += (mP - pup) * k1;

            // ---- mirada ----
            float dx, dy; if (e.Mirando) { dx = Mate.Limitar(e.MiraX * 0.55f, -0.55f, 0.55f); dy = Mate.Limitar(e.MiraY * 0.6f, -0.4f, 0.4f); } else { dx = 0.42f * Escalon(0.55f, 70); dy = 0.18f * Escalon(0.48f, 71); } dx += 0.05f * c * N(1.5f, 72); if (loco) { dx = 0.38f * Mate.Cos(t * 9f); dy = 0.38f * Mate.Sen(t * 9f); }
            float ko = 1f - (float)Math.Exp(-(c > 0.6f ? 9f : 20f) * dt); ojX += (dx - ojX) * ko; ojY += (dy - ojY) * ko; float deriva = r.Desvio * (0.65f + 0.9f * c) * (loco ? -1f : 1f);
            for (int d = 0; d < 2; d++)
            {
                int s = d == 0 ? -1 : 1; float ci = cie + r.Disparejo * 0.5f * s * (cerrado ? 0f : 1f) * (cie > 0.12f ? 1f : 0f), tp = cerrando - (d == 0 ? 0f : 0.07f); if (cerrando >= 0f && tp > 0f && tp < durP) ci = Mate.Mezcla(ci, 1.02f, Mate.Sen(tp / durP * Mate.PI)); if (!cerrado && cerrando < 0f && gesto != Gesto.Reir && gesto != Gesto.Dolor) ci = Math.Min(ci, 0.74f); ci = Mate.Limitar(ci, 0f, 1.02f);
                Rot[H.ParpI + d] = Q4.Euler(Mate.Mezcla(-78f, 60f, ci) * Rad, 0f, (cejZ * 0.32f - 0.10f * r.Curado) * s); float bb = Mate.Mezcla(58f, 14f, baj); if (ci > 0.9f) bb = Mate.Mezcla(bb, 56f, (ci - 0.9f) * 8f); Rot[H.BajoI + d] = Q4.Euler(bb * Rad, 0f, 0f);
                float vz = r.Molde == Molde.Celular ? t * (e.Extra == 1 ? 9f : 3.5f) * s : 0f; Rot[H.OjoI + d] = r.Molde == Molde.Celular ? Q4.RZ(vz) : Q4.Euler(-ojY + deriva * 0.25f * s, ojX + deriva * s, 0f); float ps = Math.Max(0.3f, pup); Esc[H.OjoI + d] = r.Molde == Molde.Celular ? new V3(1f, 1f, 1f) : new V3(ps, ps, 1f);
                Pos[H.CejaI + d] = C.Local[H.CejaI + d] + new V3(0f, cejY + (d == 1 && r.CejaAlta > 0.3f ? 0.016f : 0f) + 0.004f * (habla != null ? N(3f, 75 + d) : 0f), 0f); Rot[H.CejaI + d] = Q4.RZ(cejZ * s);
            }
            // ---- boca ----
            float alto = 0.078f * abre * (r.Boca > 2f ? 1.55f : r.Boca > 1.4f ? 1.35f : 1f), ch = r.Chueca * 0.010f * (0.7f + 0.3f * r.Boca) * Mate.Uno(1f - abre * 1.6f), w0 = C.BocaAncho, an = w0 * (ancho - 1f) - w0 * 0.20f * abre, sm = sonr * 0.030f * (0.6f + 0.4f * r.Boca); V3 ab = C.BocaAbajo;
            Pos[H.BocaSup] = C.Local[H.BocaSup] + ab * (-0.16f * alto) + new V3(0f, -sm * 0.30f, 0f); Pos[H.BocaInf] = C.Local[H.BocaInf] + ab * (alto * 0.92f + Math.Max(0f, sm) * 0.55f) + new V3(0f, Math.Max(0f, -sm) * 0.40f, 0f);
            Pos[H.BocaDer] = C.Local[H.BocaDer] + C.BocaLado * an + ab * (alto * 0.26f) + new V3(0f, sm + ch, 0f); V3 li = new V3(-C.BocaLado.X, C.BocaLado.Y, C.BocaLado.Z); Pos[H.BocaIzq] = C.Local[H.BocaIzq] + li * an + ab * (alto * 0.26f) + new V3(0f, sm - ch * 0.5f + (r.Curado > 0.45f ? 0.004f : 0f), 0f);
            float ds = Mate.Uno((alto - 0.007f) / 0.024f + (sonr > 0.6f ? 0.15f : 0f)); Esc[H.BocaSup] = new V3(Mate.Limitar(ancho, 0.55f, 1.25f), Math.Max(0.02f, ds), 1f); Esc[H.BocaInf] = new V3(Mate.Limitar(ancho, 0.55f, 1.2f), Math.Max(0.02f, Mate.Uno((alto - 0.016f) / 0.030f)), 1f);
        }
        /// <summary>Miradas que saltan de un punto a otro, no que resbalan.</summary>
        float Escalon(float vel, int k) { int i = (int)Math.Floor(t * vel + G.Azar(k)); float v = G.Azar(i * 7 + semilla * 3 + k) * 2f - 1f; return G.Abs(v) < 0.35f ? 0f : v; }
        static void Letra(char ch, out float a, out float w)
        {
            switch (char.ToLowerInvariant(ch))
            {
                case 'a': case 'á': a = 0.72f; w = 1.0f; break; case 'e': case 'é': a = 0.42f; w = 1.18f; break; case 'i': case 'í': case 'y': a = 0.24f; w = 1.28f; break; case 'o': case 'ó': a = 0.60f; w = 0.66f; break; case 'u': case 'ú': case 'w': a = 0.32f; w = 0.50f; break;
                case 'm': case 'b': case 'p': case ' ': case '.': case ',': a = 0.02f; w = 0.95f; break; default: a = 0.16f; w = 1.02f; break;
            }
        }
    }
}
