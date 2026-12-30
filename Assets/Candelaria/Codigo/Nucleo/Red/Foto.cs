using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Una entidad ya redondeada como viaja. Slot va corrido en uno para que "nadie" sea cero.</summary>
    public struct EntidadRed
    {
        public ushort Id, Modelo, Marcas; public short X, Y, Z; public byte Cuerpo, Rumbo, Vida, Extra, Slot;
        public const float Paso = 0.025f;      // 2,5 cm: alcanza para mapas de +-819 m
       
        public Clase Clase { get { return (Clase)(Cuerpo >> 4); } }
        public Estado Pose { get { return (Estado)(Cuerpo & 15); } }
        public V3 Pos { get { return new V3(X * Paso, Y * Paso, Z * Paso); } }
        public float Angulo { get { return Rumbo / 256f * Mate.DosPI; } }
        public EntidadRed(Entidad e)
        {
            Monito m = e as Monito; Id = (ushort)e.Id; Modelo = (ushort)e.Modelo; Marcas = (ushort)e.Marcas; X = Corto(e.Pos.X); Y = Corto(e.Pos.Y); Z = Corto(e.Pos.Z);
            Cuerpo = (byte)((int)e.Clase << 4 | (int)e.Pose & 15); Rumbo = (byte)(int)Math.Round(Mate.Angulo(e.Rumbo) / Mate.DosPI * 256f); Vida = (byte)(Mate.Uno(e.Vida01) * 255f + 0.5f); Extra = e.Extra; Slot = (byte)(m != null ? m.Jugador + 1 : 0);
        }
        static short Corto(float v) { return (short)Mate.Limitar((int)Math.Round(v / Paso), -32768, 32767); }

        /// <summary>Qué grupos de campos cambiaron: 1 XZ, 2 Y, 4 rumbo, 8 clase y pose, 16 marcas, 32 vida, 64 lo que casi nunca cambia.</summary>
        static int Cambios(in EntidadRed a, in EntidadRed b)
        {
            return (a.X != b.X || a.Z != b.Z ? 1 : 0) | (a.Y != b.Y ? 2 : 0) | (a.Rumbo != b.Rumbo ? 4 : 0) | (a.Cuerpo != b.Cuerpo ? 8 : 0) | (a.Marcas != b.Marcas ? 16 : 0) | (a.Vida != b.Vida ? 32 : 0) | (a.Modelo != b.Modelo || a.Extra != b.Extra || a.Slot != b.Slot ? 64 : 0);
        }
        internal static void Escribir(Escritor e, in EntidadRed antes, in EntidadRed n, bool nueva)
        {
            int c = Cambios(antes, n); if (c == 0 && !nueva) return; e.U16(n.Id); e.Byte(c);
            if ((c & 1) != 0) { e.I16(n.X); e.I16(n.Z); } if ((c & 2) != 0) e.I16(n.Y); if ((c & 4) != 0) e.Byte(n.Rumbo); if ((c & 8) != 0) e.Byte(n.Cuerpo); if ((c & 16) != 0) e.U16(n.Marcas); if ((c & 32) != 0) e.Byte(n.Vida);
            if ((c & 64) != 0) { e.U16(n.Modelo); e.Byte(n.Extra); e.Byte(n.Slot); }
        }
        internal void Aplicar(Lector l, int c)
        {
            if ((c & 1) != 0) { X = (short)l.I16(); Z = (short)l.I16(); } if ((c & 2) != 0) Y = (short)l.I16(); if ((c & 4) != 0) Rumbo = (byte)l.Byte(); if ((c & 8) != 0) Cuerpo = (byte)l.Byte(); if ((c & 16) != 0) Marcas = (ushort)l.U16(); if ((c & 32) != 0) Vida = (byte)l.Byte();
            if ((c & 64) != 0) { Modelo = (ushort)l.U16(); Extra = (byte)l.Byte(); Slot = (byte)l.Byte(); }
        }
    }

    /// <summary>
    /// Todo lo que un jugador ve en un tick, ordenado por id. Viaja como diferencia contra la última foto que el cliente confirmó:
    /// lo que no cambió no se manda, y si se pierde una foto la siguiente igual se entiende.
    /// </summary>
    public sealed class Foto
    {
        public const int Max = 200; const int Fin = 0, Quitada = 128;
        public int Tick = -1; public byte Run; public Fase Fase; public float Hora, TFase;
        public EntidadRed[] E = new EntidadRed[32]; public int N;
        public float Tiempo { get { return Tick * Reglas.Dt; } }
        public void Agregar(in EntidadRed x) { if (N == E.Length) Array.Resize(ref E, N * 2); E[N++] = x; }
        /// <summary>Posición en la lista o -1.</summary>
        public int Indice(int id) { int a = 0, b = N - 1; while (a <= b) { int m = (a + b) >> 1, v = E[m].Id; if (v == id) return m; if (v < id) a = m + 1; else b = m - 1; } return -1; }
        static readonly Foto Vacia = new Foto();

        public void Escribir(Escritor e, Foto antes)
        {
            antes = antes ?? Vacia; int i = 0, j = 0;
            while (i < antes.N || j < N)
            {
                int a = i < antes.N ? antes.E[i].Id : int.MaxValue, b = j < N ? E[j].Id : int.MaxValue;
                if (a < b) { e.U16(a); e.Byte(Quitada); i++; }
                else if (a == b) EntidadRed.Escribir(e, antes.E[i++], E[j++], false);
                else EntidadRed.Escribir(e, new EntidadRed(), E[j++], true);
            }
            e.U16(Fin);
        }
        /// <summary>Reconstruye sobre la foto base. Devuelve false si viene mala.</summary>
        public bool Leer(Lector l, Foto antes)
        {
            antes = antes ?? Vacia; N = 0; int i = 0, previo = 0;
            while (true)
            {
                int id = l.U16(); if (l.Error || id != Fin && id <= previo || N > Max) return false;
                while (i < antes.N && (id == Fin || antes.E[i].Id < id)) Agregar(antes.E[i++]);
                if (id == Fin) return true; previo = id;
                bool estaba = i < antes.N && antes.E[i].Id == id; int c = l.Byte(); if (c == Quitada) { if (estaba) i++; continue; }
                EntidadRed x = estaba ? antes.E[i++] : new EntidadRed(); x.Id = (ushort)id; x.Aplicar(l, c); Agregar(x);
            }
        }
    }

    /// <summary>Las últimas fotos, para usarlas de base. Recicla los objetos.</summary>
    public sealed class Album
    {
        readonly Foto[] f; int sig;
        public Album(int cuantas) { f = new Foto[cuantas]; for (int i = 0; i < f.Length; i++) f[i] = new Foto(); }
        /// <summary>La más vieja, lista para llenarla de nuevo.</summary>
        public Foto Nueva() { Foto x = f[sig]; sig = (sig + 1) % f.Length; x.Tick = -1; x.N = 0; return x; }
        public Foto De(int tick) { if (tick < 0) return null; foreach (Foto x in f) if (x.Tick == tick) return x; return null; }
    }

    internal sealed class PorId : IComparer<EntidadRed> { public static readonly PorId Yo = new PorId(); public int Compare(EntidadRed a, EntidadRed b) { return a.Id - b.Id; } }
}
