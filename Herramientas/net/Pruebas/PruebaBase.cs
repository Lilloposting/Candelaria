using System.Collections.Generic;

namespace Cande.Pruebas
{
    static class PruebaBase
    {
        [Prueba] static void Binario()
        {
            Escritor e = new Escritor(4); e.Pos(new V3(-123.46f, 2.5f, 800f)); e.Angulo16(2.1f); e.Texto("ñandú"); e.F32(3.25f); e.I16(-5); e.SByte(-100);
            Lector l = new Lector(e.Copia()); V3 p = l.Pos(); Ver.Cerca(p.X, -123.46f, 0.02f, "x"); Ver.Cerca(p.Z, 800f, 0.02f, "z"); Ver.Cerca(l.Angulo16(), 2.1f, 0.001f, "ángulo"); Ver.Si(l.Texto() == "ñandú", "texto"); Ver.Cerca(l.F32(), 3.25f, 0f, "f32"); Ver.Si(l.I16() == -5, "i16"); Ver.Si(l.SByte() == -100, "sbyte"); Ver.Si(!l.Error && l.Quedan == 0, "justo"); l.I32(); Ver.Si(l.Error, "marca error al pasarse");
        }
        [Prueba] static void JsonLee() { Json j = Json.Leer("{\"a\":[1,2.5,-3e1],\"b\":{\"c\":\"h\\u00f1\\n\"},\"d\":true,\"e\":null}"); Ver.Cerca(j["a"][2].F(), -30f, 0f, "num"); Ver.Si(j["b"]["c"].S() == "hñ\n", "cadena"); Ver.Si(j["d"].B() && !j["e"].Existe && j["zz"]["y"].S("no") == "no", "tolerante"); }
        [Prueba] static void AzarParejo() { Azar a = new Azar(3), b = new Azar(3); float s = 0; for (int i = 0; i < 20000; i++) { float x = a.F(); Ver.Si(x == b.F() && x >= 0 && x < 1, "igual y en rango"); s += x; } Ver.Cerca(s / 20000f, 0.5f, 0.02f, "promedio"); }
        [Prueba] static void CaminaCorreYSeCansa()
        {
            Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); m.Curadera = 0; V3 p = m.Pos;
            Armar.Correr(s, 2f, () => s.Entrada(0, Armar.Ent(new V2(1, 0)))); float d = m.Pos.X - p.X; Ver.Si(d > 5f && d < 7f, "camina 2 s ~6.2 m, salió " + d);
            Armar.Correr(s, 12f, () => s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr))); Ver.Si(m.Mov.Pila < 30f, "se cansa: " + m.Mov.Pila); Armar.Correr(s, Reglas.PilaEspera + Reglas.PilaMax / Reglas.PilaSube + 0.3f, () => s.Entrada(0, Armar.Ent(new V2(0, 0)))); Ver.Cerca(m.Mov.Pila, 100f, 1f, "recupera");
        }
        [Prueba] static void LaPilaDeCorrer()
        {   // de un tirón aguanta hasta vaciarla; con el botón apretado igual se recupera y vuelve a correr al juntar PilaMinCorrer
            Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); m.Curadera = 0; float corrio = 0f, t = 0f, vuelve = -1f; bool paro = false;
            Armar.Correr(s, 14f, () => { s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr)); t += Reglas.Dt; bool corre = m.Vel.XZ.Largo > Reglas.Caminar + 0.5f; if (!paro) { if (corre) corrio += Reglas.Dt; else if (t > 1f) paro = true; } else if (corre && vuelve < 0f) vuelve = t; });
            float dura = Reglas.PilaMax / Reglas.PilaCorrer, espera = Reglas.PilaEspera + Reglas.PilaMinCorrer / Reglas.PilaSube; Ver.Cerca(corrio, dura, 0.4f, "corre de un tirón lo que dura la pila");
            Ver.Si(vuelve > 0f && System.Math.Abs(vuelve - corrio - espera) < 0.6f, "con el botón apretado se recupera y vuelve a correr: a los " + (vuelve - corrio) + " s, esperaba " + espera);
            s = Armar.Sala(1); m = s.MonitoDe(0); m.Curadera = 0; m.Mov.Pila = Reglas.PilaMinCorrer - 8f; Armar.Correr(s, 0.6f, () => s.Entrada(0, Armar.Ent(new V2(0, 1), Boton.Correr))); Ver.Si(m.Vel.XZ.Largo < Reglas.Caminar + 0.3f, "con menos de " + Reglas.PilaMinCorrer + " de pila no arranca: " + m.Vel.XZ.Largo);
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
        [Prueba] static void NadieQuedaSobrio() { Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); m.Curadera = 20f; Armar.Correr(s, 200f, () => m.Quieto = 0f); Ver.Cerca(m.Curadera, Reglas.CuraderaPiso, 0.5f, "piso de curadera"); }
        [Prueba] static void EmpujaCaeReviveYMuere()
        {
            Sala s = Armar.Sala(2); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); foreach (Monito o in s.Monitos) if (o != a && o != b) s.Matar(o, null, "x");
            a.Curadera = b.Curadera = 0; s.Mandar(a, new V2(0, 50)); s.Mandar(b, new V2(0, 51.2f)); int k = 0;
            Armar.Correr(s, 0.3f, () => s.Entrada(0, new Entrada { Rumbo = 0f, Botones = k++ == 2 ? Boton.Golpe : Boton.Nada })); Ver.Si(b.Mov.Estado == Estado.Flop && b.Pos.Z > 51.5f, "sale volando: " + b.Mov.Estado + b.Pos); Armar.Correr(s, 3f); Ver.Si(b.Mov.Estado == Estado.DePie, "se para solo: " + b.Mov.Estado);
            s.Danar(b, null, 500, "prueba"); Ver.Si(b.Mov.Estado == Estado.Caido, "cae"); s.Mandar(a, b.Pos.XZ + new V2(0, -1)); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada { Botones = Boton.Usar })); Ver.Si(b.Mov.Estado == Estado.DePie && a.Rescates == 1, "lo revive: " + b.Mov.Estado);
            b.SinDano = 0; s.Danar(b, null, 500, "prueba"); s.Mandar(a, new V2(100, 0)); Armar.Correr(s, Reglas.TiempoCaido + 1f, () => s.Entrada(0, new Entrada())); Ver.Si(b.Mov.Estado == Estado.Muerto, "muere si nadie llega: " + b.Mov.Estado);
            s.Matar(a, null, "x"); s.Avanzar(); Ver.Si(s.Fase == Fase.Final, "sin nadie en pie se acaba: " + s.Fase);
        }
        [Prueba] static void NoqueadoQuedaDeFantasmaYSuCuerpoAhi()
        {
            Sala s = Armar.Sala(2); Monito m = s.MonitoDe(0); s.Mandar(m, new V2(0, 40)); s.Matar(m, null, "x"); Monito f = s.MonitoDe(0);
            Ver.Si(f != null && f != m && f.Fantasma, "anda de fantasma"); Ver.Si(m.Llego && m.Donde == "noqueado" && m.SlotDueno == 0 && s.Monitos.Contains(m), "el cuerpo queda ahí"); s.Avanzar(); Ver.Si(s.Fase == Fase.Run, "los demás siguen");
            s.Revivir(m, null, 50f); Ver.Si(s.MonitoDe(0) == m && !m.Llego && !s.Monitos.Contains(f), "si lo reviven vuelve a su cuerpo");
        }
        [Prueba] static void CosasBolsillosYManos()
        {
            Sala s = Armar.Sala(1); Monito m = s.MonitoDe(0); string id = m.Ficha.Id;
            Ver.Si(m.TieneCelular && m.TieneBilletera && m.ConLlaves && m.Plata == 0, "sale con las tres cosas y sin plata"); Ver.Si(m.Items[Reglas.ManoIzq] == "celular:" + id && m.Items[Reglas.ManoDer] == null, "una va en la mano y la otra queda libre");
            Ver.Si(!s.Pagar(m, 1), "sin lucas no paga"); s.DarPlata(m, 7); Ver.Si(m.Plata == 7 && s.Pagar(m, 5) && m.Plata == 2, "paga el uber: " + m.Plata);
            Ver.Si(s.Dar(m, "completo"), "completo a la mano libre"); Ver.Si(!s.Dar(m, "papas"), "ya no le cabe nada más"); Ver.Si(s.Sacar(m, 0) && m.Items[0] == "celular:" + id && m.Items[Reglas.ManoIzq] == "billetera:" + id && m.Items[Reglas.ManoDer] == "completo", "saca la billetera y guarda el celular; el completo no cabe en el bolsillo"); Ver.Si(s.Sacar(m, 0) && m.Items[Reglas.ManoIzq] == "celular:" + id, "y de vuelta");
            s.Soltarse(m, 1f); Ver.Si(!m.TieneCelular && m.TieneBilletera && m.ConLlaves, "se cae lo de las manos, no lo de los bolsillos"); Objeto o = s.Objetos.Find(x => x.Item == "celular:" + id); Ver.Si(o != null, "queda en el suelo"); Ver.Si(s.Recoger(m, o) && m.TieneCelular && o.Borrar, "lo recoge");
            m.Items[0] = null; m.Cantidad[0] = 0; Ver.Si(!m.TieneBilletera && m.Plata == 0, "sin billetera se queda sin plata"); s.DarPlata(m, 3); Ver.Si(m.Plata == 3 && m.CasillaDe("lucas") >= 0, "lucas sueltas en la mano");
        }
        [Prueba] static void ElSuenoLoVence()
        {
            Sala s = Armar.Sala(2); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); s.Mandar(a, new V2(0, 50)); s.Mandar(b, new V2(0, 51)); a.Sueno = 99.9f; a.Curadera = b.Curadera = 20f; b.Sueno = 0f; Armar.Correr(s, 1f); Ver.Si(a.Mov.Estado == Estado.Durmiendo && !a.Llego, "cabecea");
            Armar.Correr(s, 3f, () => s.Entrada(1, new Entrada { Botones = Boton.Usar })); Ver.Si(a.Mov.Estado == Estado.DePie && a.Sueno < 75f, "el amigo lo despierta: " + a.Mov.Estado);
            s.Entrada(1, new Entrada()); a.Sueno = 99.9f; s.Mandar(b, new V2(60, 0)); Armar.Correr(s, Reglas.TiempoDespertar + 2f, () => s.Entrada(1, new Entrada())); Ver.Si(a.Llego && a.Mov.Estado == Estado.Durmiendo && s.MonitoDe(0).Fantasma, "nadie lo despertó: ahí terminó");
            Sala t = Armar.Sala(1); Monito m = t.MonitoDe(0); m.Curadera = 20f; m.Sueno = 0f; float seg = 0f; while (m.Mov.Estado != Estado.Durmiendo && seg < 900f) { m.Curadera = 20f; float gira = seg; Armar.Correr(t, 1f, () => t.Entrada(0, Armar.Ent(Mate.Dir(gira)))); seg += 1f; } Ver.Cerca(seg, 420f, 25f, "caminando se duerme cerca de los 7 minutos si no para en ninguna parte");
            Sala q = Armar.Sala(1); Monito n = q.MonitoDe(0); n.Curadera = 20f; n.Sueno = 0f; seg = 0f; while (n.Mov.Estado != Estado.Durmiendo && seg < 900f) { n.Curadera = 20f; Armar.Correr(q, 1f, () => q.Entrada(0, new Entrada())); seg += 1f; } Ver.Si(seg > 38f && seg < 100f, "quieto se duerme mucho antes: " + seg + " s");
        }
        [Prueba] static void UnaChelaLoDespierta()
        {
            Sala s = Armar.Sala(2); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); s.Matar(a, null, "x"); Ver.Si(a.Llego && s.MonitoDe(0).Fantasma, "noqueado"); Ver.Si(s.Espabilar(a, b, "chela", Reglas.VidaConChela) && a.EnPie && s.MonitoDe(0) == a, "despierta y vuelve a manejarlo"); Ver.Cerca(a.Vida, 40f, 0.1f, "vida");
            a.SinDano = 0f; s.Matar(a, null, "x"); Ver.Si(s.Espabilar(a, b, "beso", 100f), "segunda vez"); s.Matar(a, null, "x"); Ver.Si(!s.Espabilar(a, b, "chela", 40f) && a.Llego, "a la tercera no hay caso");
        }
        [Prueba] static void EntreDosLoLlevanACaballito()
        {
            Sala s = Armar.Sala(3); Monito a = s.MonitoDe(0), b = s.MonitoDe(1), c = s.MonitoDe(2); foreach (Monito o in s.Monitos) o.Curadera = 0f; s.Mandar(a, new V2(0, 50)); s.Mandar(b, new V2(-0.9f, 50)); s.Mandar(c, new V2(0.9f, 50)); s.Dar(b, "completo");
            s.Matar(a, null, "x"); Ver.Si(a.Llego && a.Donde == "noqueado", "noqueado"); Armar.Correr(s, 1.3f, () => { s.Entrada(1, new Entrada { Botones = Boton.Usar }); s.Entrada(2, new Entrada { Botones = Boton.Usar }); });
            Ver.Si(s.Cargadores(a) == 2, "lo llevan los dos: " + s.Cargadores(a)); Ver.Si(string.IsNullOrEmpty(b.Items[2]) && string.IsNullOrEmpty(b.Items[3]), "las dos manos ocupadas"); Ver.Si(s.Objetos.Exists(o => o.Item == "completo") && !b.TieneItem("completo"), "el completo quedó en el suelo"); Ver.Si(!b.TieneCelular, "y el celular también, porque los bolsillos iban llenos");
            float z = a.Pos.Z; Armar.Correr(s, 4f, () => { s.Entrada(1, Armar.Ent(new V2(0, 1))); s.Entrada(2, Armar.Ent(new V2(0, 1))); }); float av = a.Pos.Z - z; Ver.Si(av > 8f && av < 12.5f, "avanzan entre dos " + av);
            s.Llegar(b, "casa:lillo"); Ver.Si(a.Donde == "casa:lillo" && a.Mov.Estado == Estado.Adentro, "le salvaron la noche: " + a.Donde);
        }
        [Prueba] static void CadaRunDistinta()
        {
            HashSet<string> v = new HashSet<string>(); for (int i = 1; i <= 12; i++) { Sala s = Armar.Sala(1, i); string k = ""; foreach (Monito m in s.Monitos) k += m.Ficha.Id + ","; foreach (string c in s.Run.Caidos) k += c; v.Add(k); Ver.Si(s.Run.Caidos.Count >= 3, "algunos murieron en el proceso"); } Ver.Si(v.Count >= 11, "runs distintas " + v.Count);
        }
        [Prueba] static void Rapida() { Sala s = Armar.Sala(8); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); Armar.Correr(s, 60f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, Armar.Ent(new V2(1, 1), Boton.Correr)); }); Ver.Si(w.ElapsedMilliseconds < 1500, "60 s de partida en " + w.ElapsedMilliseconds + " ms"); }
    }
}
