using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>La disco por la red: el invitado elige sin cuerpo, cae, camina con predicción y sale a la noche.</summary>
    static class PruebaHubRed
    {
        [Prueba] static void ElInvitadoCaeCaminaYSale()
        {
            IMundo m1 = new MundoConHub(EnHub.Plano()), m2 = new MundoConHub(EnHub.Plano()); Sala s = new Sala(m1, EnHub.Fichas(), 5); s.Con(new ModuloHub()).Con(new ModuloFinales()); TransporteMemoria mem = new TransporteMemoria(); PartidaLocal a = new PartidaLocal(s, "Uno", "ian", mem, "ABCD"); int con; ClientePartida b = new ClientePartida(mem.NuevoCliente(out con), m2, EnHub.Fichas(), "Dos", "pablo", 7);
            List<Evento> ev = new List<Evento>(); Entrada e = new Entrada(); Action<float> pasar = t => { for (int i = 0; i < t * 60f; i++) { a.Actualizar(1f / 60f, e); b.Actualizar(1f / 60f, e); Evento x; while (b.SacarEvento(out x)) ev.Add(x); while (a.SacarEvento(out x)) { } } };
            pasar(1f); Ver.Si(b.Conectada && b.Run.Fase == Fase.Lobby && b.Yo.MonitoId == 0 && b.Mia == null, "elige sin cuerpo"); b.Mensaje("caer"); a.Mensaje("caer"); pasar(2f); Ver.Si(b.Mia != null && b.Mia.Pos.Y < MedidasHub.Piso + 0.2f && b.Entidades.Count >= 9, "cae y ve a la gente: " + b.Entidades.Count);
            Ver.Si(ev.Exists(x => x.Tipo == TipoEvento.Hub && x.Txt.StartsWith("musica|")), "le cuentan qué suena"); V3 p = b.Mia.Pos; e = new Entrada { Mover = new V2(0, 1) }; b.Actualizar(1f / 60f, e); pasar(0.05f); float antes = V3.Dist(p, b.Mia.Pos); pasar(1f); e = new Entrada(); pasar(0.6f); V3 q = s.MonitoDe(1).Mov.Pos; Ver.Si(V3.Dist(p, q) > 2f && V3.Dist(q, b.Mia.Pos) < 0.15f, "camina y coincide con la sala: " + V3.Dist(p, q) + " " + V3.Dist(q, b.Mia.Pos)); Ver.Si(antes > 0.01f, "responde al tiro: " + antes);
            a.Mensaje("listo", 1); b.Mensaje("listo", 1); pasar(4f); Ver.Si(b.Run.Fase == Fase.Intro, "salen: " + b.Run.Fase); pasar(10f); Ver.Si(b.Run.Fase == Fase.Run && b.Mia != null && b.Mia.Pos.Y > -2f, "en la calle"); s.Llegar(s.MonitoDe(0), "casa:ian"); s.Llegar(s.MonitoDe(1), "casa:ian"); pasar(1f); Ver.Si(b.Run.Fase == Fase.Final && ev.Exists(x => x.Tipo == TipoEvento.Final && x.Para == 1 && x.N == 1f && x.Txt.StartsWith("donde_un_amigo|")), "le llega su final"); a.Mensaje("lobby"); pasar(0.5f); Ver.Si(b.Run.Fase == Fase.Lobby && b.Yo.MonitoId == 0 && b.Entidades.Count == 0, "de vuelta a elegir: " + b.Entidades.Count);
        }
    }
}
