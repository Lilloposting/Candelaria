namespace Cande.Pruebas
{
    static class PruebaSalida
    {
        static Sala Armada(int jugadores) { Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 5); s.Con(new ModuloSalida()); for (int i = 0; i < jugadores; i++) s.Entrar("J" + i); s.Empezar(5); return s; }
        static void Apretar(Sala s, int slot) { s.Mensaje(slot, new MensajeCliente { Tipo = "saltar", A = 1 }); }
        static float Hasta(Sala s, System.Action<float> hacer = null) { float t = 0f; while (s.Fase == Fase.Intro && t < 20f) { if (hacer != null) hacer(t); s.Avanzar(); t += Reglas.Dt; } return t; }
        [Prueba] static void DuraLoQueLaAnimacion() { Ver.Cerca(Hasta(Armada(2)), ModuloSalida.Duracion, 0.1f, "sin saltar"); }
        [Prueba] static void LaSaltanEntreTodos()
        {
            Sala s = Armada(3); float t = Hasta(s, x => { if (x > 1f) { Apretar(s, 0); Apretar(s, 0); Apretar(s, 1); } if (x > 3f) Apretar(s, 2); }); Ver.Cerca(t, 3.1f, 0.15f, "se corta cuando aprieta el último, aunque uno apriete dos veces");
            s.Terminar(); s.Mensaje(0, new MensajeCliente { Tipo = "empezar", A = 9 }); Ver.Si(s.Fase == Fase.Intro, "otra noche"); Ver.Cerca(Hasta(s), ModuloSalida.Duracion, 0.1f, "la noche siguiente parte de nuevo");
        }
        [Prueba] static void CadaUnoLlevaSuCuradera() { Sala s = Armada(1); foreach (Monito m in s.Monitos) Ver.Cerca(m.Extra, m.Curadera, 1f, "curadera de " + m.Ficha.Id); }
    }
}
