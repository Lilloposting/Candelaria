using System;
using System.Text;

namespace Cande
{
    /// <summary>Escribe binario compacto. Reutilizable: Limpiar() y volver a usar.</summary>
    public sealed class Escritor
    {
        byte[] b; int n;
        public Escritor(int cap = 1400) { b = new byte[cap]; }
        public int Largo { get { return n; } }
        public byte[] Buffer { get { return b; } }
        public void Limpiar() { n = 0; }
        void Cabe(int k) { if (n + k > b.Length) Array.Resize(ref b, Math.Max(b.Length * 2, n + k)); }
        public void Byte(int v) { Cabe(1); b[n++] = (byte)v; }
        public void Bool(bool v) { Byte(v ? 1 : 0); }
        public void SByte(int v) { Byte((byte)(sbyte)Mate.Limitar(v, -128, 127)); }
        public void U16(int v) { Cabe(2); b[n++] = (byte)v; b[n++] = (byte)(v >> 8); }
        public void I16(int v) { U16((ushort)(short)Mate.Limitar(v, -32768, 32767)); }
        public void I32(int v) { Cabe(4); b[n++] = (byte)v; b[n++] = (byte)(v >> 8); b[n++] = (byte)(v >> 16); b[n++] = (byte)(v >> 24); }
        public void F32(float v) { I32(BitConverter.SingleToInt32Bits(v)); }
        /// <summary>Metros con 2,5 cm de precisión, rango +-819.</summary>
        public void Metro(float v) { I16((int)Math.Round(v * 40f)); }
        public void Pos(V3 v) { Metro(v.X); Metro(v.Y); Metro(v.Z); }
        /// <summary>Ángulo en radianes en 1 byte.</summary>
        public void Angulo8(float r) { Byte((int)Math.Round((Mate.Angulo(r) + Mate.PI) / Mate.DosPI * 255f) & 255); }
        public void Angulo16(float r) { U16((int)Math.Round((Mate.Angulo(r) + Mate.PI) / Mate.DosPI * 65535f) & 65535); }
        /// <summary>0..1 en un byte.</summary>
        public void Uno8(float v) { Byte((int)Math.Round(Mate.Uno(v) * 255f)); }
        public void Texto(string s)
        {
            s = s ?? ""; if (s.Length > 20000) s = s.Substring(0, 20000);
            int k = Encoding.UTF8.GetByteCount(s); U16(k); Cabe(k); Encoding.UTF8.GetBytes(s, 0, s.Length, b, n); n += k;   // sin asignar memoria
        }
        public void Bytes(byte[] d, int de, int largo) { Cabe(largo); System.Buffer.BlockCopy(d, de, b, n, largo); n += largo; }
        public byte[] Copia() { byte[] r = new byte[n]; System.Buffer.BlockCopy(b, 0, r, 0, n); return r; }
    }

    /// <summary>Lee lo que escribe Escritor. Si faltan bytes marca Error y devuelve ceros: jamás lanza por datos de la red.</summary>
    public sealed class Lector
    {
        byte[] b; int i, fin;
        public bool Error { get; private set; }
        public Lector(byte[] d) { Poner(d, 0, d.Length); }
        public Lector(byte[] d, int de, int largo) { Poner(d, de, largo); }
        public void Poner(byte[] d, int de, int largo) { b = d; i = de; fin = de + largo; Error = false; }
        public int Quedan { get { return fin - i; } }
        bool Hay(int k) { if (i + k > fin) { Error = true; i = fin; return false; } return true; }
        public int Byte() { return Hay(1) ? b[i++] : 0; }
        public bool Bool() { return Byte() != 0; }
        public int SByte() { return (sbyte)(byte)Byte(); }
        public int U16() { if (!Hay(2)) return 0; int v = b[i] | b[i + 1] << 8; i += 2; return v; }
        public int I16() { return (short)U16(); }
        public int I32() { if (!Hay(4)) return 0; int v = b[i] | b[i + 1] << 8 | b[i + 2] << 16 | b[i + 3] << 24; i += 4; return v; }
        public float F32() { float f = BitConverter.Int32BitsToSingle(I32()); return float.IsNaN(f) || float.IsInfinity(f) ? 0f : f; }
        public float Metro() { return I16() / 40f; }
        public V3 Pos() { float x = Metro(), y = Metro(), z = Metro(); return new V3(x, y, z); }
        public float Angulo8() { return Byte() / 255f * Mate.DosPI - Mate.PI; }
        public float Angulo16() { return U16() / 65535f * Mate.DosPI - Mate.PI; }
        public float Uno8() { return Byte() / 255f; }
        public string Texto()
        {
            int k = U16(); if (!Hay(k)) return ""; string s = Encoding.UTF8.GetString(b, i, k); i += k; return s;
        }
        public byte[] Bytes(int k) { if (k < 0 || !Hay(k)) return new byte[0]; byte[] r = new byte[k]; System.Buffer.BlockCopy(b, i, r, 0, k); i += k; return r; }
    }
}
