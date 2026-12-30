using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Los recuerdos y el VIP enchufados a los módulos que cobran.</summary>
    static class PruebaEnchufes
    {
        static Sala Noche(string recuerdo, string ficha = "ian") { Sala s = SimuladorBalance.Nueva(new MundoConHub(SimuladorBalance.Mundo()), 9); s.Entrar("J"); s.Asientos[0].Ficha = ficha; s.Asientos[0].Recuerdo = recuerdo; s.Run.Opciones["amigos"] = 0f; s.Run.Opciones["mods"] = (int)Modificador.Niebla; s.Empezar(9); while (s.Fase == Fase.Intro) s.Avanzar(); s.Avanzar(); return s; }
        [Prueba] static void UberGratisYSeguro()
        {
            int llego = 0, subio = 0; for (int i = 0; i < 6; i++)
            {
                Sala s = Noche("cinco_estrellas", "lillo"); s.Azar = new Azar(100 + i); Monito m = s.MonitoDe(0); m.Bateria = 90f; EnHub.Msg(s, 0, "uber"); Ver.Si(m.Tiene("uber_seguro") && m.Plata == 0, "lo pide sin plata"); bool arriba = false; V2 casa = s.Mundo.BuscarCasa("lillo").Reja;
                for (int t = 0; t < 30 * 170 && !m.Llego; t++)
                {
                    Interactuable u = s.Interactuables.Find(x => x.Tipo == "uber"); Boton b = Boton.Nada; V2 v = new V2(0, 0); m.Sueno = 40f; m.Vida = m.VidaMax; m.SinDano = 1f; arriba |= m.Mov.Estado == Estado.EnAuto; if (u != null && m.Mov.Estado != Estado.EnAuto) { v = (u.Pos.XZ - m.Mov.Pos.XZ).Normal; if (V3.Dist(u.Pos, m.Mov.Pos) < 3f) b = t % 3 == 0 ? Boton.Usar : Boton.Nada; }
                    s.Entrada(0, new Entrada { Seq = (ushort)t, Mover = v, Rumbo = Mate.Rumbo(v), Botones = b }); s.Avanzar(); if (arriba && m.Mov.Estado != Estado.EnAuto && V2.Dist(m.Mov.Pos.XZ, casa) < 45f) { llego++; break; }
                }
                if (arriba) subio++;
            }
            Ver.Si(subio >= 4 && llego == subio, "si se sube, llega: " + llego + " de " + subio);
        }
        [Prueba] static void OpcionesYLlave() { Sala s = Noche("llave_repuesto"); Ver.Si(s.Run.Mods == Modificador.Niebla, "la noche que eligió el anfitrión"); Monito m = s.MonitoDe(0); CasaAmigo c = s.Mundo.BuscarCasa("ian"); s.Mandar(m, c.Reja + Mate.Dir(c.RumboReja) * 1.2f); List<Evento> l = EnHub.Pasar(s, 0.2f, () => s.Entrada(0, new Entrada())); l.AddRange(EnHub.Pasar(s, 1.5f, () => s.Entrada(0, new Entrada { Botones = Boton.Usar }))); Evento e = l.Find(x => x.Tipo == TipoEvento.Mini); Ver.Si(e.Txt == "reja" && (e.B & 7) == 2, "dos aciertos con llaves: " + e.Txt + " " + (e.B & 7)); }
    }
}
