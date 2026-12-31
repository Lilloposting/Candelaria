using System;
using System.Text;

namespace Cande
{
    /// <summary>Primer byte de cada paquete. Los del cliente van de 1 a 31; los de la sala, de 32 en adelante.</summary>
    public enum Msj : byte { Saludo = 1, Entradas, Orden, Adios, Bienvenida = 32, Rechazo, Foto, Run, Propio, Eventos, Chao }

    /// <summary>Cómo se escribe y se lee cada cosa que viaja. Escribir y Leer van siempre juntos aquí: si cambia el formato, sube Version.</summary>
    public static class Protocolo
    {
        public const int Version = 3, Magia = 0x4E43;                       // "CN"; magia y versión van primero y no se mueven nunca
        public const int MaxDelCliente = 1024, MaxDeSala = 16000;           // bytes por paquete
        public const int MaxTexto = 160, Redundancia = 3;

        /// <summary>Resume personajes y mapa: dos juegos con datos distintos no pueden jugar juntos (los modelos viajan como índice y la predicción choca con los mismos muros).</summary>
        public static int Huella(Catalogo f, IMundo m)
        {
            uint h = Sumar(Sumar(2166136261u, f.Huella), m.Huella); foreach (FichaJugable x in f.Jugables) { h = Sumar(Sumar(h, x.Id), x.PoderId); h = Sumar(h, x.Velocidad * 100000 + x.Aguante * 10000 + x.Suerte * 1000 + x.Higado * 100 + x.Labia); h = Sumar(h, Diez(x.PoderRecarga)); }
            foreach (FichaNpc x in f.Npcs) h = Sumar(Sumar(Sumar(h, x.Id), Diez(x.Vida)), Diez(x.Velocidad));
            foreach (CasaAmigo c in m.Casas) h = Sumar(Sumar(Sumar(h, c.Apodo), c.Reja), c.Entrada); foreach (Lugar l in m.Lugares) h = Sumar(Sumar(Sumar(h, l.Id), l.Pos), l.Entrada); return (int)Sumar(h, m.Puentes);
        }
        static uint Sumar(uint h, int v) { return (h ^ (uint)v) * 16777619u; }
        static uint Sumar(uint h, V2 p) { return Sumar(Sumar(h, Diez(p.X)), Diez(p.Z)); }
        static int Diez(float v) { return (int)Math.Round(v * 10f); }
        static uint Sumar(uint h, string s) { if (s != null) foreach (char c in s) h = (h ^ c) * 16777619u; return (h ^ '|') * 16777619u; }
        /// <summary>Huella de un archivo de datos, sin importar si las líneas terminan a la Windows o a la Mac.</summary>
        public static int DeTexto(string s) { uint h = 2166136261u; foreach (char c in s ?? "") if (c != '\r') h = (h ^ c) * 16777619u; return (int)h; }

        /// <summary>Saca controles y etiquetas de texto enriquecido y corta al máximo.</summary>
        public static string Limpio(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return ""; bool bien = s.Length <= max; for (int i = 0; bien && i < s.Length; i++) bien = Sirve(s[i]); if (bien) return s;
            StringBuilder b = new StringBuilder(); for (int i = 0; i < s.Length && b.Length < max; i++) if (Sirve(s[i])) b.Append(s[i]); return b.ToString();
        }
        static bool Sirve(char c) { return !char.IsControl(c) && c != '<' && c != '>'; }
        public static bool Iguales(Escritor a, Escritor b)
        { if (a.Largo != b.Largo) return false; byte[] x = a.Buffer, y = b.Buffer; for (int i = 0; i < a.Largo; i++) if (x[i] != y[i]) return false; return true; }
        /// <summary>a va después que b, aunque el contador de 16 bits haya dado la vuelta.</summary>
        public static bool Despues(ushort a, ushort b) { return (short)(a - b) > 0; }

        /// <summary>Entero con signo en 1 a 5 bytes.</summary>
        public static void Var(Escritor e, int v) { uint u = (uint)(v << 1 ^ v >> 31); while (u > 127) { e.Byte((int)(u & 127 | 128)); u >>= 7; } e.Byte((int)u); }
        public static int LeerVar(Lector l) { uint u = 0; for (int i = 0; i < 35; i += 7) { int b = l.Byte(); u |= (uint)(b & 127) << i; if (b < 128) break; } return (int)(u >> 1) ^ -(int)(u & 1); }

        // ---------- entradas ----------
        /// <summary>Deja la entrada tal como la va a ver la sala después de viajar, para que la predicción use exactamente lo mismo.</summary>
        public static Entrada Redondear(Entrada e)
        {
            float l = e.Mover.Largo; if (l > 1f) e.Mover = e.Mover * (1f / l);
            e.Mover = new V2(ASigno(e.Mover.X) / 127f, ASigno(e.Mover.Z) / 127f); e.Rumbo = AAngulo(e.Rumbo) / 65535f * Mate.DosPI - Mate.PI; e.Botones &= Todos; if (e.Casilla >= Reglas.Casillas) e.Casilla = 0; return e;
        }
        const Boton Todos = (Boton)1023;
        static int ASigno(float v) { return float.IsNaN(v) ? 0 : (int)Math.Round(Mate.Limitar(v, -1f, 1f) * 127f); }
        static int AAngulo(float r) { return float.IsNaN(r) || Math.Abs(r) > 1000f ? 32768 : (int)Math.Round((Mate.Angulo(r) + Mate.PI) / Mate.DosPI * 65535f) & 65535; }
        public static void Escribir(Escritor e, in Entrada x) { e.SByte(ASigno(x.Mover.X)); e.SByte(ASigno(x.Mover.Z)); e.U16(AAngulo(x.Rumbo)); e.U16((int)x.Botones | x.Casilla << 12); }
        public static Entrada LeerEntrada(Lector l, ushort seq)
        {
            float x = l.SByte() / 127f, z = l.SByte() / 127f, r = l.Angulo16(); int b = l.U16(), c = b >> 12;
            return new Entrada { Seq = seq, Mover = new V2(Math.Max(-1f, x), Math.Max(-1f, z)), Rumbo = r, Botones = (Boton)b & Todos, Casilla = (byte)(c < Reglas.Casillas ? c : 0) };
        }

        // ---------- eventos ----------
        public static void Escribir(Escritor e, in Evento v)
        {
            bool pos = v.Pos.X != 0f || v.Pos.Y != 0f || v.Pos.Z != 0f, txt = !string.IsNullOrEmpty(v.Txt);
            e.Byte((int)v.Tipo); e.Byte((v.A != 0 ? 1 : 0) | (v.B != 0 ? 2 : 0) | (v.N != 0f ? 4 : 0) | (pos ? 8 : 0) | (txt ? 16 : 0) | (v.Para >= 0 ? 32 : 0) | (v.Radio > 0f ? 64 : 0));
            if (v.A != 0) Var(e, v.A); if (v.B != 0) Var(e, v.B); if (v.N != 0f) e.F32(v.N); if (pos) e.Pos(v.Pos); if (txt) e.Texto(v.Txt); if (v.Radio > 0f) e.Byte((int)Mate.Limitar(v.Radio, 1f, 255f));
        }
        public static Evento LeerEvento(Lector l, int miSlot)
        {
            Evento v = new Evento { Tipo = (TipoEvento)l.Byte() }; int m = l.Byte(); if ((m & 1) != 0) v.A = LeerVar(l); if ((m & 2) != 0) v.B = LeerVar(l); if ((m & 4) != 0) v.N = l.F32();
            if ((m & 8) != 0) v.Pos = l.Pos(); if ((m & 16) != 0) v.Txt = l.Texto(); v.Para = (m & 32) != 0 ? miSlot : -1; if ((m & 64) != 0) v.Radio = l.Byte(); return v;
        }

        // ---------- lo propio ----------
        /// <summary>Lo que cambia siempre: va dentro de cada foto. Movimiento y parámetros con todos sus decimales para que la repetición calce exacta.</summary>
        public static void Escribir(Escritor e, in EstadoMov m, in ParamMov p)
        {
            e.F32(m.Pos.X); e.F32(m.Pos.Y); e.F32(m.Pos.Z); e.F32(m.Vel.X); e.F32(m.Vel.Y); e.F32(m.Vel.Z); e.F32(m.Rumbo); e.F32(m.Pila); e.F32(m.T); e.F32(m.EsperaPila); e.Byte((int)m.Estado | (m.EnSuelo ? 128 : 0)); e.U16((int)m.Antes);
            e.F32(p.Velocidad); e.F32(p.Aguante); e.F32(p.Curadera); e.Byte((p.SinFrenos ? 1 : 0) | (p.PilaInfinita ? 2 : 0) | (p.Resbala ? 4 : 0) | (p.Quieto ? 8 : 0)); e.Byte((int)p.Modo);
        }
        public static void Leer(Lector l, out EstadoMov m, out ParamMov p)
        {
            m = new EstadoMov(); p = new ParamMov(); float x = Real(l), y = Real(l), z = Real(l); m.Pos = new V3(x, y, z); x = Real(l); y = Real(l); z = Real(l); m.Vel = new V3(x, y, z); m.Rumbo = Mate.Limitar(l.F32(), -10f, 10f); m.Pila = l.F32(); m.T = l.F32(); m.EsperaPila = l.F32();
            int b = l.Byte(); m.Estado = (Estado)(b & 127); m.EnSuelo = b > 127; m.Antes = (Boton)l.U16();
            p.Velocidad = l.F32(); p.Aguante = l.F32(); p.Curadera = l.F32(); b = l.Byte(); p.SinFrenos = (b & 1) != 0; p.PilaInfinita = (b & 2) != 0; p.Resbala = (b & 4) != 0; p.Quieto = (b & 8) != 0; p.Modo = (ModoMov)l.Byte();
        }
        static float Real(Lector l) { return Mate.Limitar(l.F32(), -5000f, 5000f); }
        /// <summary>Lo que cambia poco: va fiable solo cuando cambia. m es null si el jugador no tiene monito.</summary>
        public static void EscribirPropio(Escritor e, Monito m)
        {
            e.Byte((m != null && m.ConLlaves ? 1 : 0) | (m == null || !m.Vivo ? 2 : 0) | (m != null && m.Llego ? 4 : 0)); e.Byte(m != null ? m.Casilla : 0); e.F32(m != null ? m.VidaMax : 100f);
            for (int i = 0; i < Reglas.Casillas; i++) { e.Texto(m != null ? m.Items[i] : ""); e.Byte(m != null ? m.Cantidad[i] : 0); }
            e.Texto(m != null ? m.Peste : ""); e.Texto(m != null ? m.Aviso : ""); e.Texto(m != null ? m.Mini : ""); e.Texto(m != null ? m.Ficha.PoderId : ""); e.U16(m != null ? Math.Min(65535, m.Plata) : 0); e.Byte(m != null ? Math.Min(255, m.Paradas.Count) : 0);
        }
        public static void LeerPropio(Lector l, EstadoPropio y)
        {
            int f = l.Byte(); y.ConLlaves = (f & 1) != 0; y.Muerto = (f & 2) != 0; y.Llego = (f & 4) != 0; y.Casilla = (byte)Mate.Limitar(l.Byte(), 0, Reglas.Casillas - 1); y.VidaMax = l.F32();
            for (int i = 0; i < Reglas.Casillas; i++) { y.Items[i] = l.Texto(); y.Cantidad[i] = l.Byte(); }
            y.Peste = l.Texto(); y.Aviso = l.Texto(); y.Mini = l.Texto(); y.Poder = l.Texto(); y.Plata = l.U16(); y.Paradas = l.Byte();
        }

        // ---------- estado de la run ----------
        public static void EscribirRun(Escritor e, Sala s, string codigo, byte[] rejas)
        {
            InfoRun r = s.Run; int vivos = 0; foreach (Monito m in s.Monitos) if (m.Vivo && !m.Llego && !m.Fantasma) vivos++;      // los que siguen con su noche
            e.Byte((int)s.Fase); e.U16(r.Numero); e.I32(r.Semilla); Var(e, r.CasaDestino); Var(e, r.Vaca); e.Byte(vivos); e.Byte(r.Total); e.U16((int)r.Mods); e.Texto(codigo); e.Texto(r.Titular);
            int host = s.Anfitrion(); e.Byte(s.Jugadores);
            foreach (Asiento a in s.Asientos)
            {
                if (a == null) continue; Monito m = s.MonitoDe(a.Slot), c = s.CuerpoDe(a.Slot); e.Byte(a.Slot); e.U16(m != null ? m.Id : 0); e.U16(a.Ping); e.Texto(a.Nombre); e.Texto(a.Ficha); e.Texto(a.Recuerdo); e.Texto(c != null && c.Llego ? c.Donde : "");
                e.Byte((a.Listo ? 1 : 0) | (m != null && m.Vivo ? 2 : 0) | (m != null && m.Llego ? 4 : 0) | (a.EsBot ? 8 : 0) | (a.Slot == host ? 16 : 0));
            }
            Lista(e, r.Caidos); Lista(e, r.Premios);
            int n = Math.Min(255, s.Mundo.Casas.Count); e.Byte(n); for (int i = 0; i < n; i++) e.Byte(s.Mundo.RejaAbierta(i) ? 2 : i < rejas.Length && rejas[i] == 1 ? 1 : 0);
            n = Math.Min(255, s.Mundo.Puentes); e.Byte(n); for (int i = 0; i < n; i++) e.Bool(s.Mundo.PuenteCortado(i));
        }
        static void Lista(Escritor e, System.Collections.Generic.List<string> l) { int n = Math.Min(255, l.Count); e.Byte(n); for (int i = 0; i < n; i++) e.Texto(l[i]); }
        static void LeerLista(Lector l, System.Collections.Generic.List<string> r) { r.Clear(); int n = l.Byte(); for (int i = 0; i < n && !l.Error; i++) r.Add(l.Texto()); }
        /// <summary>mundo: a quién aplicarle rejas y puentes; null si es el mismo de la sala.</summary>
        public static void LeerRun(Lector l, EstadoRun r, IMundo mundo)
        {
            r.Fase = (Fase)l.Byte(); r.Numero = l.U16(); r.Semilla = l.I32(); r.CasaDestino = LeerVar(l); r.Vaca = LeerVar(l); r.Vivos = l.Byte(); r.Total = l.Byte(); r.Mods = (Modificador)l.U16(); r.Codigo = l.Texto(); r.Titular = l.Texto();
            int n = Math.Min(l.Byte(), Reglas.MaxJugadores); while (r.Jugadores.Count > n) r.Jugadores.RemoveAt(r.Jugadores.Count - 1); while (r.Jugadores.Count < n) r.Jugadores.Add(new JugadorRun());
            for (int i = 0; i < n; i++)
            {
                JugadorRun j = r.Jugadores[i]; j.Slot = l.Byte(); j.MonitoId = l.U16(); j.Ping = l.U16(); j.Nombre = l.Texto(); j.Ficha = l.Texto(); j.Recuerdo = l.Texto(); j.Donde = l.Texto(); int f = l.Byte();
                j.Listo = (f & 1) != 0; j.Vivo = (f & 2) != 0; j.Llego = (f & 4) != 0; j.EsBot = (f & 8) != 0; j.Anfitrion = (f & 16) != 0;
            }
            LeerLista(l, r.Caidos); LeerLista(l, r.Premios);
            n = l.Byte(); if (r.Rejas.Length != n) r.Rejas = new byte[n];
            for (int i = 0; i < n; i++) { byte v = (byte)l.Byte(); r.Rejas[i] = v; if (mundo != null && !l.Error && i < mundo.Casas.Count && mundo.RejaAbierta(i) != (v == 2)) mundo.AbrirReja(i, v == 2); }
            n = l.Byte(); for (int i = 0; i < n; i++) { bool c = l.Bool(); if (mundo != null && !l.Error && i < mundo.Puentes && mundo.PuenteCortado(i) != c) mundo.CortarPuente(i, c); }
        }
    }
}
