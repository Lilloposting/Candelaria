using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cande.Minijuegos
{
    /// <summary>Contestar rápido y sin contradecirse. dato: segundos;memoria;texto de memoria / pregunta;correcta;r1;r2;r3 / ...</summary>
    public sealed class Preguntas : MiniJuego
    {
        public sealed class Una { public string Texto = "", Correcta = "*"; public string[] R = { "", "", "" }; public string[] Visto = { "", "", "" }; public int Elegida = -1; public bool Bien; }
        public readonly List<Una> Lista = new List<Una>(); public float PorPregunta = 4f, Memoria, TP; public string TextoMemoria = ""; public int I, Aciertos, Fallas;
        /// <summary>Segundos desde que se contestó la última; mientras tanto se muestra si estuvo bien.</summary>
        public float TContesto = 9f; public int Marcada = -1; const float Pausa = 0.55f; bool espera; Azar azar2;
        /// <summary>El viaje en el Uber ajeno: contesta la familia entera y la sala promedia.</summary>
        public bool DeErminio { get { return Titulo.IndexOf("Erminio", StringComparison.OrdinalIgnoreCase) >= 0; } }
        public bool Memorizando { get { return T < Memoria; } }
        public bool Tapando { get { return Memoria > 0f && T >= Memoria && T < Memoria + 0.35f; } }
        public Una Actual { get { return I < Lista.Count ? Lista[I] : null; } }
        public bool Mostrando { get { return espera; } }
        protected override void Partir()
        {
            string[] b = Crudo.Split('/'); string[] p = b[0].Split(';'); float v; if (p.Length > 0 && float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out v)) PorPregunta = Mate.Limitar(v * M(0.88f, 0.92f), 1.5f, 8f); if (p.Length > 1 && float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out v)) Memoria = Mate.Limitar(v, 0f, 6f); if (p.Length > 2) TextoMemoria = p[2];
            for (int i = 1; i < b.Length; i++)
            {
                string[] q = b[i].Split(';'); if (q.Length < 5) continue; Una u = new Una { Texto = q[0], Correcta = q[1].Trim() == "" ? "*" : q[1].Trim() }; for (int k = 0; k < 3; k++) { u.R[k] = q[2 + k]; u.Visto[k] = N > 0.5f ? Revolver(u.R[k]) : u.R[k]; } Lista.Add(u);
            }
            if (Lista.Count == 0) Lista.Add(new Una { Texto = "¿Todo bien?", R = new[] { "Sí", "Más o menos", "¿Quién pregunta?" }, Visto = new[] { "Sí", "Más o menos", "¿Quién pregunta?" } }); azar2 = Az.Hijo(77);
        }
        /// <summary>Baila dos letras del medio de la palabra más larga: "chela" queda "cehla". Las de menos de cinco letras no se tocan: "otro" quedaba en garabato.</summary>
        string Revolver(string s)
        {
            int a = -1, l = 0; for (int i = 0; i < s.Length;) { if (!char.IsLetter(s[i])) { i++; continue; } int j = i; while (j < s.Length && char.IsLetter(s[j])) j++; if (j - i > l) { l = j - i; a = i; } i = j; } if (l < 5) return s;
            char[] c = s.ToCharArray(); int x = a + 1 + Az.Entre(0, l - 3); char t = c[x]; c[x] = c[x + 1]; c[x + 1] = t; return new string(c);
        }
        public override float Dura { get { return Memorizando ? Memoria : PorPregunta; } }
        public override float Queda { get { return Memorizando ? Memoria - T : espera || Tapando ? -1f : PorPregunta - TP; } }
        public override float Marcador { get { int h = Aciertos + Fallas; return h == 0 ? 50f : 100f * (Aciertos + 0.5f * (Lista.Count - h)) / Lista.Count; } }
        public bool EsCorrecta(int pregunta, int r)
        {
            Una u = Lista[pregunta]; string c = u.Correcta; if (c == "*") return true; if (r < 0) return false;
            if (c[0] == '=') { int k; if (!int.TryParse(c.Substring(1), out k) || k < 1 || k > pregunta) return true; Una o = Lista[k - 1]; return o.Elegida < 0 || o.R[o.Elegida] == u.R[r]; }
            foreach (string s in c.Split(',')) { int k; if (int.TryParse(s, out k) && k == r + 1) return true; } return false;
        }
        /// <summary>Tarjeta que hay bajo el puntero, o -1. Las tres van abajo, de 360 de ancho.</summary>
        public static int Tarjeta(float x, float y) { if (y < 440f || y > 640f) return -1; for (int i = 0; i < 3; i++) if (Math.Abs(x - Centro(i)) < 184f) return i; return -1; }
        public static float Centro(int i) { return 218f + 382f * i; }
        protected override void Tick(in Mando m, float dt)
        {
            TContesto += dt; if (T < Memoria + (Memoria > 0f ? 0.35f : 0f)) return;
            if (espera) { if (TContesto < Pausa) return; espera = false; I++; TP = 0f; Marcada = -1; if (I >= Lista.Count) { Acabar(100f * Aciertos / Lista.Count, Aciertos == Lista.Count ? "Ni un titubeo" : Aciertos * 10 >= Lista.Count * 7 ? "Se la creyó" : Aciertos * 2 >= Lista.Count ? "Medio pillado" : "No te creyó nada"); return; } Anotar("pregunta", 600f, 150f); }
            TP += dt; int r = m.ABaja ? 0 : m.SBaja ? 1 : m.DBaja ? 2 : m.Clic && m.HayPuntero ? Tarjeta(m.PunX, m.PunY) : -1; if (r >= 0) Contestar(r); else if (TP >= PorPregunta) Contestar(-1);
        }
        void Contestar(int r)
        {
            Una u = Lista[I]; u.Elegida = r; Marcada = r; u.Bien = r >= 0 && EsCorrecta(I, r); espera = true; TContesto = 0f; if (u.Bien) Aciertos++; else Fallas++;
            Anotar(u.Bien ? "biendicho" : r < 0 ? "callado" : "maldicho", r < 0 ? 600f : Centro(r), 520f, I);
        }
        public override void Reposar(float dt) { TContesto += dt; }
        public override void Empujon() { if (!espera && !Memorizando && I < Lista.Count) Contestar(azar2.Entre(0, 3)); }
    }
}
