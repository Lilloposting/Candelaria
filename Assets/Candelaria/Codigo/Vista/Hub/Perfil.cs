using System;
using System.Collections.Generic;
using UnityEngine;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>
    /// El perfil de este computador (PlayerPrefs "perfil", JSON): finales, recuerdo equipado, último amigo, easter eggs, bolsillos y con quiénes ya hizo un final bueno.
    /// Escucha el evento Final: solo guarda los definitivos (N = 1) dirigidos a este jugador. SistemaHub le pasa los eventos.
    /// </summary>
    public sealed class Perfil
    {
        const string Clave = "perfil", Respaldo = "perfil_respaldo";
        static Perfil yo;
        /// <summary>El perfil de este computador. Se lee la primera vez que alguien lo pide.</summary>
        public static Perfil Yo { get { return yo ?? (yo = new Perfil()); } }
        /// <summary>Cambió algo: el muro, los casilleros y la pantalla de elegir se refrescan.</summary>
        public static event Action AlCambiar;
        /// <summary>Lo guardado, para leer. Para cambiarlo usar los métodos, que además lo guardan.</summary>
        public Pv.PerfilDatos D { get; private set; }
        /// <summary>Finales nuevos de esta noche, en orden. Se vacía con NocheNueva.</summary>
        public readonly List<string> Nuevos = new List<string>();
        /// <summary>El final principal de esta noche ("" si todavía no hay), aunque ya lo tuviera.</summary>
        public string Ultimo { get; private set; }
        public int Estrellas { get; private set; }
        string ficha = "";

        Perfil()
        {
            Ultimo = ""; Estrellas = -1; string t = PlayerPrefs.GetString(Clave, ""); D = Pv.PerfilDatos.Leer(t);
            if (t != "" && D.Leida != Pv.PerfilDatos.Version) PlayerPrefs.SetString(Respaldo, t);          // de otra versión o roto: queda copia de lo que había
            if (D.Ficha == "") D.Ficha = PlayerPrefs.GetString("ficha", "");
        }
        public void Guardar() { PlayerPrefs.SetString(Clave, D.Escribir()); PlayerPrefs.Save(); if (AlCambiar != null) AlCambiar(); }

        /// <summary>Lo que se le manda a la sala como recuerdo: el equipado, más la peste pendiente.</summary>
        public string RecuerdoParaLaSala { get { FichaRecuerdo r = Recuerdos.Buscar(D.Recuerdo); string id = r != null && Tiene(r) ? r.Id : ""; return D.Sifilis && id != "sifilis" ? id + "+sifilis" : id; } }
        /// <summary>true si ya se ganó ese recuerdo.</summary>
        public bool Tiene(FichaRecuerdo r) { return r != null && D.Tiene(r.Final); }
        public int CuantosFinales { get { int n = 0; foreach (FichaFinal f in Finales.Todos) if (D.Tiene(f.Id)) n++; return n; } }
        public int CuantosHuevos { get { int n = 0; foreach (HuevoHub h in MedidasHub.Huevos) if (D.Huevos.Contains(h.Id)) n++; return n; } }
        public int MascaraHuevos { get { string[] o = new string[MedidasHub.Huevos.Length]; for (int i = 0; i < o.Length; i++) o[i] = MedidasHub.Huevos[i].Id; return D.Mascara(o); } }

        public void Elegir(string f) { if (string.IsNullOrEmpty(f) || D.Ficha == f) return; D.Ficha = f; Guardar(); }
        public void Equipar(string recuerdo) { D.Recuerdo = recuerdo ?? ""; Guardar(); }
        /// <summary>Cambia lo que va en a con lo que va en b (0 y 1 bolsillos, 2 la mano).</summary>
        public void Cambiar(int a, int b) { string t = D.Bolsillos[a]; D.Bolsillos[a] = D.Bolsillos[b]; D.Bolsillos[b] = t; Guardar(); }

        /// <summary>Parte una noche con ese amigo.</summary>
        public void NocheNueva(string f) { Nuevos.Clear(); Ultimo = ""; Estrellas = -1; ficha = f ?? ""; if (ficha == "") return; D.Salio(ficha); D.Noches++; Guardar(); }
        /// <summary>Le pasa un evento de la partida. mio = mi asiento; f = el amigo que manejo ahora.</summary>
        public void AlEvento(in Evento e, int mio, string f)
        {
            if (e.Tipo == TipoEvento.Final && e.N >= 0.5f)
            {
                string[] p = (e.Txt ?? "").Split('|'); if (e.Para < 0 || p[0] == "noche") { int s; if (p.Length > 3 && int.TryParse(p[3], out s)) { Estrellas = s; if (s > D.MejorNoche) { D.MejorNoche = s; Guardar(); } } return; }
                if (e.Para != mio) return; FichaFinal q = Finales.Buscar(p[0]); if (q == null) return; if (string.IsNullOrEmpty(f)) f = ficha; if (D.Final(q.Id, q.Bueno, f)) Nuevos.Add(q.Id); if (q.Tipo != TipoFinal.Especial) Ultimo = q.Id; Guardar();
            }
            else if (e.Tipo == TipoEvento.Hub && e.Txt != null && (e.Para < 0 || e.Para == mio))
            {
                if (e.Txt.StartsWith("huevo|", StringComparison.Ordinal)) { if (D.Huevo(e.Txt.Split('|')[1])) Guardar(); } else if (e.Txt == "curado|sifilis" && D.Sifilis) { D.Sifilis = false; Guardar(); }
            }
        }
    }
}
