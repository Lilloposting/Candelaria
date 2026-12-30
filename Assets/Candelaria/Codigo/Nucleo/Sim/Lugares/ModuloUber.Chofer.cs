namespace Cande
{
    /// <summary>El chofer no para de hablar puras weas: un globo cada 2 a 3 s, historias sin final. Si le contestan, habla más y maneja más lento.</summary>
    public sealed partial class ModuloUber
    {
        static readonly string[] Saludos = { "Voy llegando, joven", "La app dice que es aquí", "¿Me ayuda y se va adelante?", "¿Todo bien con la temperatura?", "Yo pensé que se iba a subir un caballero" };
        static readonly string[] Contentos = { "¡Eso! Usted sí que entiende", "Mire, justo de eso le quería hablar", "¿Vio? Por eso me gusta conversar", "Ya, se la cuento desde el principio entonces" };
        /// <summary>Cada historia son varias líneas y ninguna termina.</summary>
        static readonly string[][] Cuentos =
        {
            new[] { "Yo antes tenía un negocio de hielo", "Hielo artesanal, joven. Hecho a mano", "Y ahí conocí a un caballero que...", "Bueno, usted sabe cómo es la gente con el hielo" },
            new[] { "¿Sabe por qué ponen tantos lomos de toro?", "Yo sí sé. Pero no se lo puedo decir", "Le doy una pista: suspensiones", "Ya, no le digo más" },
            new[] { "Mi primo ganó un premio una vez", "Un premio grande, ¿ah?", "¿Y sabe lo que hizo? Lo que haría cualquiera", "Exactamente eso. Qué bruto mi primo" },
            new[] { "¿A usted le gusta el pan? A mí me gusta el pan", "Pero no cualquier pan", "Hay un pan que hacían antes...", "Ese pan ya no está. Nada está" },
            new[] { "Los semáforos me escuchan, joven", "Yo les hablo y cambian. No al tiro", "A veces se demoran dos minutos. Pero cambian", "¿Usted les habla? Debería" },
            new[] { "Consejo de vida, joven: nunca venda la bicicleta", "Yo vendí la mía en el noventa y ocho", "Todavía la veo pasar", "La maneja otro. Le cambió el timbre" },
            new[] { "Una vez llevé a un señor con un pato", "El pato pagó. No me pregunte cómo", "Cinco estrellas me puso", "El pato. El señor me puso tres" },
            new[] { "¿Usted cree en las señales? Yo creo en las señales", "El otro día vi una que decía \"PARE\"", "Y ahí me puse a pensar en mi vida", "Todavía no la he visto cambiar" },
            new[] { "Yo podría haber sido bailarín", "Tenía las piernas. Tengo las piernas", "Lo que me faltó fue la rodilla", "¿Usted cuántas rodillas tiene? Cuídelas" },
            new[] { "Fíjese que la luna está más cerca que antes", "No lo digo yo, lo dijo un pasajero", "Venía de una fiesta, igual que ustedes", "Se bajó en la Copec. Todos se bajan en la Copec" },
            new[] { "¿Sabe cuánto dura un pinito de estos?", "Tres semanas, dice el envase", "Este lleva desde el dos mil once", "Ya no huele a pino. Huele a experiencia" },
            new[] { "Mi cuñado inventó el paraguas para zapatos", "Se llaman botas, le dije yo", "No nos hablamos hace seis años", "Cada vez que llueve me acuerdo de él" },
            new[] { "¿Le cuento un secreto? El GPS no sabe", "Yo le hago caso para que no se sienta mal", "¿Doblar aquí? Doblo. ¿Está mal? Está mal", "Pero llegamos todos juntos, ¿ve?" },
            new[] { "Yo duermo tres horas y rindo como cinco", "¿Usted cuánto duerme? No me diga. Ocho", "Ocho duermen los gatos, joven", "Tuve un gato. Le iba mejor que a mí" }
        };

        /// <summary>Habla el auto, o el chofer si ya se bajó.</summary>
        void Decir(Viaje v, string que) { Entidad quien = v.Chofer != null && !v.Chofer.Borrar ? (Entidad)v.Chofer : v.A; S.Decir(quien, que, 22f); v.Habla = S.Azar.Entre(2f, 3f); }
        void Hablar(Viaje v, float dt)
        {
            if (v.A == null || v.En == Etapa.SeVa || v.En == Etapa.Viene || v.En == Etapa.Chocado && (v.Chofer == null || v.Chofer.Borrar)) return; bool conGente = Pasajeros(v) > 0 || v.En == Etapa.Chocado; if (!conGente) return;
            v.Habla -= dt * (v.Contesto > 0f ? 1.6f : 1f); if (v.Contesto > 0f) v.Contesto -= dt; v.Callado += dt; if (v.Habla > 0f) return;
            if (v.Callado > 8f) { v.Callado = -25f; Decir(v, "¿Les molesta la conversación? Ya, sigo"); return; }
            if (v.Cuento < 0 || v.Linea >= Cuentos[v.Cuento].Length) { v.Cuento = (v.Cuento < 0 ? S.Azar.Entre(0, Cuentos.Length) : v.Cuento + S.Azar.Entre(1, Cuentos.Length)) % Cuentos.Length; v.Linea = 0; }
            Decir(v, Cuentos[v.Cuento][v.Linea++]);
        }
        static readonly string[] Pesadeces = { "callat", "callese", "cállat", "cállese", "silencio", "shh", "aburrid", "latero", "qlo", "ctm", "chucha", "maneja no" };
        static readonly string[] Sentidos = { "Ya. Me quedó claro. Muy claro", "Una estrella le voy a poner yo", "Así no se puede trabajar, joven", "Mi señora me dijo que hoy no saliera" };
        /// <summary>Un pasajero le habló. Aguantarle la conversación (hasta tres respuestas) sube la chance de llegar; tratarlo mal la baja.</summary>
        void Contestar(Monito m, string txt)
        {
            foreach (Viaje v in viajes)
            {
                if (Asiento(v, m) < 0) continue; m.Quieto = 0f; /* el que conversa no se duerme */ if (v.En == Etapa.Chocado || v.Contesto > 6.5f) continue; string t = (txt ?? "").ToLowerInvariant(); bool pesado = false; foreach (string p in Pesadeces) pesado |= t.Contains(p);
                if (pesado) { v.Pesado = true; Decir(v, S.Azar.Uno(Sentidos)); v.Callado = 0f; return; } if (v.Contesto <= 0f) Decir(v, S.Azar.Uno(Contentos)); v.Amable++; v.Contesto = 9f; v.Callado = 0f; return;
            }
        }
        /// <summary>Alguien se fue de waja arriba: el chofer cobra la limpieza.</summary>
        void Vomitar(Monito m) { foreach (Viaje v in viajes) if (Asiento(v, m) >= 0) { Decir(v, "¡En el auto no se vomita! Son dos lucas de limpieza"); v.Pesado = true; S.Pagar(m, System.Math.Min(2, m.Plata)); return; } }
    }
}
