using System.Collections.Generic;

namespace Cande.Pruebas
{
    static class PruebaBase
    {
        [Prueba] static void Binario()
        {
            Escritor e = new Escritor(4); e.Pos(new V3(-123.46f, 2.5f, 600f)); e.Angulo16(2.1f); e.Texto("ñandú"); e.F32(3.25f); e.I16(-5); e.SByte(-100);
            Lector l = new Lector(e.Copia()); V3 p = l.Pos(); Ver.Cerca(p.X, -123.46f, 0.02f, "x"); Ver.Cerca(p.Z, 600f, 0.02f, "z"); Ver.Cerca(l.Angulo16(), 2.1f, 0.001f, "ángulo"); Ver.Si(l.Texto() == "ñandú", "texto"); Ver.Cerca(l.F32(), 3.25f, 0f, "f32"); Ver.Si(l.I16() == -5, "i16"); Ver.Si(l.SByte() == -100, "sbyte"); Ver.Si(!l.Error && l.Quedan == 0, "justo"); l.I32(); Ver.Si(l.Error, "marca error al pasarse");
        }
        [Prueba] static void JsonLee() { Json j = Json.Leer("{\"a\":[1,2.5,-3e1],\"b\":{\"c\":\"h\\u00f1\\n\"},\"d\":true,\"e\":null}"); Ver.Cerca(j["a"][2].F(), -30f, 0f, "num"); Ver.Si(j["b"]["c"].S() == "hñ\n", "cadena"); Ver.Si(j["d"].B() && !j["e"].Existe && j["zz"]["y"].S("no") == "no", "tolerante"); }
        [Prueba] static void AzarParejo() { Azar a = new Azar(3), b = new Azar(3); float s = 0; for (int i = 0; i < 20000; i++) { float x = a.F(); Ver.Si(x == b.F() && x >= 0 && x < 1, "igual y en rango"); s += x; } Ver.Cerca(s / 20000f, 0.5f, 0.02f, "promedio"); }
        [Prueba] static void CaminaCorreYSeCansa()
        {
            Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); m.Curadera = 0; V3 p = m.Pos;
            Armar.Correr(s, 2f, () => s.Entrada(0, Armar.Ent(new V2(1, 0)))); float d = m.Pos.X - p.X; Ver.Si(d > 5.5f && d < 7.5f, "camina 2 s ~6.6 m, salió " + d);
            Armar.Correr(s, 12f, () => s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr))); Ver.Si(m.Mov.Pila < 30f, "se cansa: " + m.Mov.Pila); Armar.Correr(s, 8f, () => s.Entrada(0, Armar.Ent(new V2(0, 0)))); Ver.Cerca(m.Mov.Pila, 100f, 1f, "recupera");
        }
        [Prueba] static void Salta()
        {
            Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); float max = 0; bool aire = false; int k = 0;
            Armar.Correr(s, 1.5f, () => { s.Entrada(0, Armar.Ent(new V2(0, 0), k++ < 3 ? Boton.Saltar : Boton.Nada)); if (m.Pos.Y > max) max = m.Pos.Y; aire |= m.Mov.Estado == Estado.Aire; });
            Ver.Si(max > 1f && max < 1.5f && aire, "altura del salto " + max); Ver.Si(m.Mov.EnSuelo && m.Mov.Estado == Estado.DePie, "aterriza");
        }
        [Prueba] static void CuraderaDesvia() { Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); m.Curadera = 75f; float x0 = m.Pos.X, mx = 0; ushort q = 0; Armar.Correr(s, 4f, () => { Entrada e = Armar.Ent(new V2(0, 1)); e.Seq = q++; s.Entrada(0, e); mx = System.Math.Max(mx, System.Math.Abs(m.Pos.X - x0)); }); Ver.Si(mx > 0.4f, "se va de lado " + mx); }
        [Prueba] static void TodosSeTambalean()
        {
            float antes = 0f; foreach (float c in new float[] { 14f, 45f, 90f })
            {
                Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); float lado = 0f, x0 = m.Pos.X; ushort q = 0;
                Armar.Correr(s, 6f, () => { m.Curadera = c; m.Waja = 0f; Entrada e = Armar.Ent(new V2(0, 1)); e.Seq = q++; s.Entrada(0, e); lado = System.Math.Max(lado, System.Math.Abs(m.Pos.X - x0)); });
                Ver.Si(lado > antes + 0.1f, "con curadera " + c + " se va de lado " + lado); antes = lado;
            }
        }
        [Prueba] static void UnTragoDaVelocidadYPasarseEsWaja()
        {
            Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); m.Curadera = 30f; float v0 = s.Param(m).Velocidad; s.Tomar(m, 12f, "chela"); Ver.Si(s.Param(m).Velocidad > v0 * 1.2f, "la chela da velocidad"); Ver.Si(m.Curadera > 40f, "sube la curadera");
            Armar.Correr(s, 15f); Ver.Si(s.Param(m).Velocidad < v0 * 1.1f, "se pasa el empujón"); int tragos = 0; while (m.Wajas == 0 && tragos < 12) { s.Tomar(m, 12f, "chela"); tragos++; Armar.Correr(s, 4f); }
            Ver.Si(m.Wajas == 1 && tragos >= 3 && tragos <= 9, "se va de waja a los " + tragos + " tragos"); Ver.Si(s.Objetos.Exists(o => o.Tipo == TipoObjeto.Vomito), "deja la waja en el piso"); Armar.Correr(s, 6f); Ver.Si(m.Mov.Estado == Estado.DePie && m.Curadera < 75f, "se para y sigue: " + m.Mov.Estado + " " + m.Curadera);
        }
        [Prueba] static void NadieQuedaSobrio() { Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); m.Curadera = 20f; Armar.Correr(s, 200f); Ver.Cerca(m.Curadera, Reglas.CuraderaPiso, 0.5f, "piso de curadera"); }
        [Prueba] static void EmpujaCaeReviveYMuere()
        {
            Sala s = Armar.Sala(2); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); foreach (Monito o in s.Monitos) if (o != a && o != b) s.Matar(o, null, "x");
            a.Curadera = b.Curadera = 0; s.Mandar(a, new V2(0, 50)); s.Mandar(b, new V2(0, 51.2f)); int k = 0;
            Armar.Correr(s, 0.3f, () => s.Entrada(0, new Entrada { Rumbo = 0f, Botones = k++ == 2 ? Boton.Golpe : Boton.Nada })); Ver.Si(b.Mov.Estado == Estado.Flop && b.Pos.Z > 51.5f, "sale volando: " + b.Mov.Estado + b.Pos); Armar.Correr(s, 3f); Ver.Si(b.Mov.Estado == Estado.DePie, "se para solo: " + b.Mov.Estado);
            s.Danar(b, null, 500, "prueba"); Ver.Si(b.Mov.Estado == Estado.Caido, "cae"); s.Mandar(a, b.Pos.XZ + new V2(0, -1)); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada { Botones = Boton.Usar })); Ver.Si(b.Mov.Estado == Estado.DePie && a.Rescates == 1, "lo revive: " + b.Mov.Estado);
            b.SinDano = 0; s.Danar(b, null, 500, "prueba"); s.Mandar(a, new V2(100, 0)); Armar.Correr(s, Reglas.TiempoCaido + 1f, () => s.Entrada(0, new Entrada())); Ver.Si(b.Mov.Estado == Estado.Muerto, "muere si nadie llega: " + b.Mov.Estado);
            s.Matar(a, null, "x"); s.Avanzar(); Ver.Si(s.Fase == Fase.Final, "sin nadie vivo se acaba: " + s.Fase);
        }
        [Prueba] static void AlMorirTomaUnAmigo() { Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); int solos = s.Monitos.Count - 1; Ver.Si(solos >= 2, "hay amigos de la IA: " + solos); s.Matar(m, null, "x"); Monito n = s.MonitoDe(0); Ver.Si(n != null && n != m && n.Vivo, "maneja a otro"); }
        [Prueba] static void CadaRunDistinta()
        {
            HashSet<string> v = new HashSet<string>(); for (int i = 1; i <= 12; i++) { Sala s = Armar.Sala(1, i); string k = ""; foreach (Monito m in s.Monitos) k += m.Ficha.Id + ","; foreach (string c in s.Run.Caidos) k += c; v.Add(k); Ver.Si(s.Run.Caidos.Count >= 3, "algunos murieron en el proceso"); } Ver.Si(v.Count >= 11, "runs distintas " + v.Count);
        }
        [Prueba] static void Rapida() { Sala s = Armar.Sala(8); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); Armar.Correr(s, 60f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, Armar.Ent(new V2(1, 1), Boton.Correr)); }); Ver.Si(w.ElapsedMilliseconds < 1500, "60 s de partida en " + w.ElapsedMilliseconds + " ms"); }
    }
}
