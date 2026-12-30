using System;

namespace Cande
{
    /// <summary>
    /// Las tres pestes de caricatura. Se pegan con S.Aviso("pegar_peste", monito, "" o cuál) y se curan con S.Aviso("curar_peste", monito); cualquier módulo puede avisar.
    /// Monito.PesteT = segundos que faltan para el próximo síntoma.
    /// </summary>
    public sealed class ModuloPestes : Modulo
    {
        public static readonly string[] Todas = { "ladillas", "gonorrea", "sifilis" };
        /// <summary>Chance de que con sífilis el poder salga al revés.</summary>
        public const float AlReves = 0.35f;
        const float PilaGonorrea = 65f;
        static readonly string[] Picazon = { "me pica", "me pica TODO", "no me mires, me estoy rascando", "¿quién más se rasca?" }, Ardor = { "¡AY!", "arde, arde, arde", "nunca más" };

        protected override void AlConectar()
        {
            S.AlAviso += (clave, quien, txt) => { Monito m = quien as Monito; if (m == null) return; if (clave == "pegar_peste") Pegar(m, txt); else if (clave == "curar_peste") Curar(m); };
        }
        public static string Nombre(string peste) { return peste == "ladillas" ? "Ladillas" : peste == "gonorrea" ? "Gonorrea" : peste == "sifilis" ? "Sífilis" : ""; }

        void Pegar(Monito m, string cual)
        {
            if (!m.Vivo || m.Llego || m.Peste != "") return; if (Array.IndexOf(Todas, cual) < 0) cual = S.Azar.Uno(Todas);
            m.Peste = cual; m.PesteT = S.Azar.Entre(5f, 9f); S.Emitir(new Evento { Tipo = TipoEvento.Peste, A = m.Id, Txt = cual, N = 1, Pos = m.Pos, Para = -1 });
            S.Toast(m, cual == "ladillas" ? "Ladillas: te vas a rascar y se te van a caer las cosas" : cual == "gonorrea" ? "Gonorrea: arde y te cansas antes" : "Sífilis: el poder te puede salir al revés", 2); S.Toast(m, "Se cura en la farmacia", 0);
        }
        void Curar(Monito m)
        {
            if (m.Peste == "") return; S.Emitir(new Evento { Tipo = TipoEvento.Peste, A = m.Id, Txt = m.Peste, N = 0, Pos = m.Pos, Para = -1 });
            m.Peste = ""; m.PesteT = 0f; S.Sonido("magia", m.Pos, 0.8f, 20f); S.Toast(m, "Quedaste sanito", 1);
        }

        public override void Tick(float dt)
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Peste == "" || !m.EnPie) continue;
                if (m.Peste == "gonorrea" && m.Mov.Pila > PilaGonorrea) m.Mov.Pila = PilaGonorrea;
                m.PesteT -= dt; if (m.PesteT > 0f || !m.Disponible()) continue;
                if (m.Peste == "ladillas") Rascarse(m); else if (m.Peste == "gonorrea") Arder(m); else { S.Visual("chispas", m.Pos, 1f, m.Id); m.PesteT = S.Azar.Entre(10f, 16f); }
            }
        }
        void Rascarse(Monito m)
        {
            m.PesteT = S.Azar.Entre(8f, 13f); m.Poner("quieto", 1f); S.Visual("pelos", m.Pos, 1f, m.Id); S.Decir(m, S.Azar.Uno(Picazon), 20f); string it = m.ItemActual;
            if (it == "" || it == "llaves" || !S.Azar.Prob(0.45f) || !S.Quitar(m, it)) return;
            V2 d = Mate.Dir(m.Rumbo + S.Azar.Entre(-1f, 1f)) * 1.1f; S.CrearObjeto(TipoObjeto.Item, m.Pos + d.Con(0.1f), 180f, m.Id, it); S.Toast(m, "Por rascarte se te cayó: " + CatalogoItems.Nombre(it).ToLowerInvariant(), 2);
        }
        void Arder(Monito m) { m.PesteT = S.Azar.Entre(13f, 19f); m.DarPila(-25f); S.Decir(m, S.Azar.Uno(Ardor), 25f); S.Sonido("grito", m.Pos, 0.8f, 25f); S.Visual("vapor", m.Pos, 1f, m.Id); S.Aviso("ruido", m, "18"); }

        /// <summary>Va antes que los poderes: con sífilis a veces se lo come y sale una tontera.</summary>
        public override bool UsarPoder(Monito m)
        {
            if (m.Peste != "sifilis" || !S.Azar.Prob(AlReves)) return false;
            switch (S.Azar.Entre(0, 4))
            {
                case 0: S.Flop(m, (Mate.Dir(m.Rumbo) * -4f).Con(3.5f), 1.2f); S.Toast(m, "Te salió al revés: te botaste solo", 2); break;
                case 1: S.Sonido("grito", m.Pos); S.Aviso("ruido", m, "45"); S.Toast(m, "Te salió al revés: ahora saben dónde estás", 2); break;
                case 2: m.Curar(20f); S.Toast(m, "Te salió al revés: quedaste más curado", 2); break;
                default: m.Poner("lento", 5f, 0.65f); S.Toast(m, "Te salió al revés: vas en cámara lenta", 2); break;
            }
            S.Visual("teleport", m.Pos, 1f, m.Id); m.Recarga = m.Ficha.PoderRecarga * 0.5f; return true;
        }
    }
}
