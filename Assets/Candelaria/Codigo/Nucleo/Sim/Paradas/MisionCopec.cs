using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// "La previa del completo": la fila no avanza porque el choro se cuela. Hay que hacerse respetar a cornetes, distraerlo o convencerlo, mientras alguien cuida el puesto.
    /// </summary>
    public sealed class MisionCopec : MisionParada
    {
        const float Segundos = 90f, Pasa1 = 8f, PasaRapido = 6f;
        int fila; float tFila, tCuela, tSolo, distraido, tQuiltro; bool respetado, peleando, quiltroConCompleto, cajeroLento; int respetoDe = -1; float respetoDesde = -999f; int cafes;
        readonly HashSet<int> yaPeleo = new HashSet<int>(), yaVideo = new HashSet<int>(), yaHablo = new HashSet<int>(); readonly Dictionary<Monito, int> apuestas = new Dictionary<Monito, int>();
        ModuloParadas.Actor choro, quiltro; readonly ModuloParadas.Actor[] cola = new ModuloParadas.Actor[4];

        public MisionCopec(LocalInterior l) : base("copec", "La previa del completo") { }
        public int Fila { get { return fila; } }
        public bool Respetado { get { return respetado; } }
        bool Pacos { get { return Suceso == "pacos_compran"; } }

        V3 En(string punto) { PuntoInterior p; if (!L.Plano.Punto(punto, out p)) L.Plano.Sitio(punto, out p); return L.AMundo(p.Pos); }
        protected override void Preparar()
        {
            Invita = "Háganse un lugar en la fila de los completos"; Partida("completos", m => "Hacer la fila de los completos", m => Empezar(m, Segundos, "el choro se cuela. A cornetes, a videos o a palabras, pero que avance la fila"));
            Marcar(Punto("completos", 1f, m => Jugando && fila <= 0 ? "Pedir los completos" : null, m => { S.Sonido("comer", m.Pos, 1f, 25f); Ganar(Limpia ? "Completos para todos y respeto en toda la Copec" : "Completos conseguidos"); }, prioridad: 2, cede: 6f), 2);
            Marcar(Punto("ruedo", 0f, m => Jugando && !respetado && !peleando && !Pacos && distraido <= 0f && !yaPeleo.Contains(m.Id) ? "Buscarle el odio (cornetes)" : null, Pelear, prioridad: 1, cede: 14f));
            Marcar(Punto("completos", 3f, m => Jugando && fila > 0 && !respetado && !peleando && distraido <= 0f && !yaHablo.Contains(m.Id) ? "Convencerlo por las buenas" : null, Hablar, prioridad: 1, cede: 12f));
            Marcar(Punto("cooler", 2.5f, m => Jugando && !respetado && !peleando && distraido <= 0f && !yaVideo.Contains(m.Id) && m.TieneCelular && m.Bateria > 6f ? "Mostrarle un video al choro" : null, m => { yaVideo.Add(m.Id); m.Bateria -= 5f; distraido = 14f; if (choro != null) { S.Decir(choro.N, "Jajaja, mándamelo"); choro.Ir(En("cooler") + new V3(-1f, 0f, 0f), 3f); } Toca("El choro está pegado al celular: que avance la fila", 0, 0); }, prioridad: 2, cede: 9f));
            Punto("cooler", 0f, m => peleando && Jugando && Apostado() < 6 && !yaPeleo.Contains(m.Id) && m.Plata > 0 ? "Apostarle una luca a tu amigo" : null, m => { if (S.Pagar(m, 1)) { int n; apuestas.TryGetValue(m, out n); apuestas[m] = n + 1; } }, tarea: false, varios: true, prioridad: 3);
            Marcar(Punto("caja", 2f, m => cajeroLento ? "Ayudarle con el sencillo" : null, m => { cajeroLento = false; Resuelto = true; fila = Math.Max(0, fila - 1); S.Toast(m, "\"Me salvó, joven\". Pasó uno más", 1); }), 2);
            Punto("vidrio", 4f, m => Suceso == "cafe_gratis" && cafes < 2 ? "Limpiar el vidrio de un auto (café gratis)" : null, m => { cafes++; S.Despabilar(m, 12f); m.Mov.Pila = Reglas.PilaMax; S.Sonido("tomar", m.Pos); S.Toast(m, "Café gratis: −12 de sueño", 1); if (cafes >= 2) Resuelto = true; });
            Punto("cargador", 3f, m => Suceso == "cargador_disputa" && m.TieneCelular && m.Bateria < 95f ? "Colarse en el enchufe" : null, m => { Resuelto = true; m.Bateria = Math.Min(100f, m.Bateria + 45f); S.Toast(m, "+45 de batería. Los otros dos siguen discutiendo", 1); }, prioridad: 2);
            Punto("puerta", 2f, m => Suceso == "uber_espera" ? "\"Ya sale don Erminio\"" : null, m => { Resuelto = true; if (PrimeraVez("uber")) { S.Toast(m, "El chofer te dio propina por el dato", 1); P.Plata(m, 1); } else S.Toast(m, "\"Gracias, compadre\". Y siguió hablando", 0); }, prioridad: 2);
            Punto("completos", 2f, m => Suceso == "cobs_fila" ? "Cantar con los del COBS" : null, m => { Resuelto = true; fila = Math.Max(0, fila - 2); ATodos("\"¡Pase, perro, pase!\" Los dejaron pasar", 1); }, prioridad: 3);
        }
        public override void Poblar(bool si)
        {
            base.Poblar(si); choro = quiltro = null; Array.Clear(cola, 0, cola.Length); if (!si) return; P.PonerEn(this, "", "cajero", "cajero_pronto", "cajera_mcdo");
            choro = P.PonerEn(this, "", "choro", "choro_copec"); Formar(3);
        }
        /// <summary>El choro ya peleó (en un encuentro de la vereda) y te conoce: la próxima misión parte con respeto.</summary>
        internal override void DeEncuentro(Monito m, string tipo, bool gano) { if (!gano || tipo != "cornetes" || V2.Dist(m.Mov.Pos.XZ, L.Afuera) > 35f) return; respetoDe = m.Id; respetoDesde = S.Tiempo; if (Jugando) { Participa(m); Respetar("Lo que pasó afuera se supo adentro"); } }

        protected override void AlEmpezar(Monito m)
        {
            fila = Presentes <= 1 ? 3 : 5; tFila = Pasa1 * 0.6f; tCuela = 5f; distraido = tSolo = 0f; respetado = peleando = quiltroConCompleto = cajeroLento = false; cafes = 0; yaPeleo.Clear(); yaVideo.Clear(); yaHablo.Clear(); apuestas.Clear(); Formar(fila); if (choro != null) S.DecirUna(choro.N, choro.N.Ficha.Frases, 30f);
            if (S.Tiempo - respetoDesde < 300f && S.Buscar(respetoDe) != null) Respetar("El choro se acuerda de la última vez"); else Toca("El choro no deja avanzar la fila", 0, fila);
        }
        protected override void Jugar(float dt)
        {
            if (distraido > 0f && !peleando) { distraido -= dt; if (distraido <= 0f && !respetado && choro != null) choro.Ir(En("choro"), 3f); }
            // alguien tiene que cuidar el puesto
            bool puesto = false; foreach (Monito m in S.Monitos) if (Aqui(m) && m.EnPie && V3.Dist(m.Mov.Pos, En("completos")) < 5f) { puesto = true; break; } tSolo = puesto || peleando ? 0f : tSolo + dt; if (tSolo > 9f) { tSolo = 0f; if (fila < 7) { fila++; ATodos("Perdieron el puesto: uno más adelante", 2); Formar(fila); } }
            if (!cajeroLento && fila > 0) { tFila -= dt; if (tFila <= 0f) { fila--; tFila = respetado ? PasaRapido : Pasa1; S.Sonido("compra", En("completos"), 0.6f, 20f); Formar(fila); } }
            if (!respetado && !peleando && !Pacos && distraido <= 0f) { tCuela -= dt; if (tCuela <= 0f) { tCuela = 8.5f; if (fila < 6) fila++; if (choro != null) { S.Decir(choro.N, S.Azar.Uno(Cuela)); choro.Ir(En("fila1") + new V3(0.9f, 0f, 0.2f), 3.4f); } Formar(fila); } }
            Toca(fila <= 0 ? "¡Les toca! Pide los completos" : respetado ? "La fila avanza" : distraido > 0f ? "Avanza la fila mientras el choro mira el celular" : "Haz que el choro respete la fila", 0, Math.Max(0, fila));
        }
        static readonly string[] Cuela = { "Yo estaba antes", "Permiso, permiso, voy apurado", "Aquí los turnos los doy yo", "Me estaban guardando el puesto" };
        void Formar(int n)
        {
            for (int i = 0; i < cola.Length; i++)
            {
                if (i < n) { if (cola[i] == null || !cola[i].Vive) cola[i] = P.PonerEn(this, "", "fila" + (i + 1), i % 2 == 0 ? "el_pegote" : "vago_disco", "curao_bandejon", "colado"); if (cola[i] != null) cola[i].Fijo = true; }
                else if (cola[i] != null) { cola[i].Fijo = false; P.Sacar(cola[i]); cola[i] = null; }
            }
        }
        protected override void SeAcabo() { Perder("Se acabaron los completos. Quedó un pan"); }
        protected override void AlTerminar(EstadoMision fin) { Devolver(); peleando = false; if (choro != null) choro.Ir(En("choro"), 3f); }
        int Apostado() { int n = 0; foreach (KeyValuePair<Monito, int> k in apuestas) n += k.Value; return n; }
        void Devolver() { foreach (KeyValuePair<Monito, int> k in apuestas) if (k.Key.Vivo && !k.Key.Llego) P.Plata(k.Key, k.Value); apuestas.Clear(); }

        void Respetar(string porque) { if (respetado) return; respetado = true; distraido = 0f; tFila = Math.Min(tFila, PasaRapido); ATodos(porque + ". La fila avanza rápido", 1); if (choro != null) { S.DecirUna(choro.N, choro.N.Ficha.FrasesDerrota, 30f); choro.Ir(En("fila4") + new V3(0f, 0f, -1f), 2.4f); } }
        void Pelear(Monito m)
        {
            int barra = Math.Min(4, Barra(m, m.Mov.Pos, 6f)); peleando = P.Minis.Abrir(m, new PedidoMini { Tipo = "cornetes", Titulo = "¡CORNETES!", Instruccion = "A y D esquivan, S se agacha, Espacio pega", Dato = "choro_copec;6;" + (m.Curadera >= 60f || m.Ficha.Id == "pablo" ? 2 : 1), Base = 0.30f, Extra = -0.04f * barra }, (q, p) =>
            {
                peleando = false; if (!Jugando) return; float r = MinisParadas.Resultado("cornetes", p); if (r < 0f) { Devolver(); return; } yaPeleo.Add(q.Id); P.AvisarMini(q, r >= 1f, "cornetes");
                if (r >= 1f) { int n = Apostado(); foreach (KeyValuePair<Monito, int> k in apuestas) P.Plata(k.Key, k.Value * 2); apuestas.Clear(); S.Visual("estrellas", En("choro"), 1.5f); respetoDe = q.Id; respetoDesde = S.Tiempo; Respetar(q.Ficha.Nombre + " se hizo respetar" + (n > 0 ? " y la barra cobró doble" : "")); return; }
                Limpia = false; if (r > 0f) { Devolver(); distraido = 12f; S.Flop(q, new V3(0f, 2f, -2f), 1.2f); ATodos("Doble KO. El choro queda viendo estrellas un rato", 0); return; }
                apuestas.Clear(); P.Pegarle(q, choro != null ? choro.N : null, 15f, "el choro de la Copec"); S.Flop(q, new V3(0f, 3f, -4f), 2.5f); S.Sonido("golpe", q.Pos); S.Visual("estrellas", q.Pos, 1.5f, q.Id); ATodos("Le dieron a " + q.Ficha.Nombre + ". Que pruebe otro, o por las buenas", 2);
            });
            if (!peleando) return; S.Decir(m, "¡Dale!"); ATodos("¡Ronda! Hagan barra" + (Barra(m, m.Mov.Pos, 12f) > 0 ? " y apuesten en el cooler" : ""), 1); if (choro != null) { choro.Ir(En("ruedo") + new V3(0f, 0f, 1.1f), 4f); S.DecirUna(choro.N, choro.N.Ficha.FrasesAtaque, 30f); } S.Aviso("ruido", m, "20");
        }
        void Hablar(Monito m)
        {
            yaHablo.Add(m.Id); if (S.Azar.Prob(0.2f + 0.12f * m.Ficha.Labia + 0.05f * Math.Min(3, Barra(m, m.Mov.Pos, 6f)))) { Respetar(m.Ficha.Nombre + " lo convenció: \"tení razón, wn, qué me pasa\""); return; }
            Limpia = false; S.Flop(m, new V3(0f, 2.4f, -3f), 1.1f); S.Toast(m, "\"¿Me estai retando?\"", 2);
        }
        public override void AlGolpe(Monito quien, Cuerpo a)
        {
            if (quiltro != null && a == quiltro.N && quiltroConCompleto) { Atrapar(quien); return; } if (!Jugando || choro == null || a != choro.N || respetado || peleando) return; Participa(quien);
            if (Pacos) { S.Toast(quien, "Los pacos te vieron: −2 lucas", 2); S.Pagar(quien, Math.Min(2, quien.Plata)); return; } if (S.Azar.Prob(0.35f)) { S.Flop(quien, (Mate.Dir(quien.Mov.Rumbo) * -4f).Con(3f), 1.4f); S.Decir(choro.N, "¿Qué mirai? No, en serio, ¿qué mirai?"); }
        }
        /// <summary>En la pelea, a hacer barra; con la fila avanzando, a cuidar el puesto.</summary>
        protected override bool DondeEsperar(Monito m, out V3 donde) { donde = En(peleando ? "ruedo" : "completos"); return !P.Minis.Abierto(m); }
        public override V3 PuestoDe(Monito m, int i)
        {
            if (peleando) return En("ruedo") + (Mate.Dir(i * 0.8f + 0.4f) * 2.6f).Con(0f); return Jugando ? En("fila1") + new V3(1.3f + (i % 3) * 0.8f, 0f, 0.4f - (i / 3) * 0.9f) : L.AMundo(new V3(-1.8f + (i % 4) * 1.2f, 0f, -2.4f - (i / 4) * 0.8f));
        }
        /// <summary>Uno pelea y los demás cuidan el puesto o hacen barra: que no partan todos al ruedo.</summary>
        public override bool Guiar(Monito m, out Interactuable usar, out V3 ir)
        {
            usar = null; ir = PuestoDe(m, S.Monitos.IndexOf(m)); if (quiltroConCompleto && quiltro != null && Barra(m, quiltro.N.Mov.Pos, 3f) == 0) { ir = quiltro.N.Mov.Pos; if (V3.Dist(ir, m.Mov.Pos) < 1.4f) Atrapar(m); return true; }
            return false;
        }

        // ---------- cosas que pasan ----------
        static readonly string[] Todos = { "uber_espera", "cajero_lento", "cafe_gratis", "cargador_disputa", "pacos_compran", "quiltro_ladron", "cobs_fila" };
        public override string[] Sucesos { get { return Todos; } }
        protected override float Pasa(string id)
        {
            ModuloParadas.Actor a;
            switch (id)
            {
                case "uber_espera": a = P.PonerEn(this, id, "chofer", "chofer_uber", "micrero"); if (a != null) S.Decir(a.N, "¿Don Erminio? Llevo diez minutos afuera, y el taxímetro es mental"); return 25f;
                case "cajero_lento": if (fila <= 0) return 0f; cajeroLento = true; ATodos("El cajero está contando monedas de a diez. No avanza la fila", 2); return 15f;
                case "cafe_gratis": ATodos("Café gratis para el que limpie un vidrio"); return 30f;
                case "cargador_disputa": a = P.Poner(this, id, En("cargador") + new V3(-0.9f, 0f, 0.8f), 2f, "vago_disco", "el_pegote"); if (a != null) S.Decir(a.N, "Yo lo enchufé primero"); a = P.Poner(this, id, En("cargador") + new V3(-0.6f, 0f, -0.9f), 0.5f, "curao_bandejon", "el_pegote"); if (a != null) S.Decir(a.N, "Estoy en 2%, hermano"); ATodos("Se pelean el único enchufe"); return 25f;
                case "pacos_compran": foreach (string s in new[] { "paco1", "paco2" }) { a = P.PonerEn(this, id, s, "pacos", "segurito"); if (a != null && s == "paco1") S.Decir(a.N, "Dos italianos, sin escándalo"); } if (peleando) { foreach (Monito m in Gente) if (P.Minis.Abierto(m)) { P.Minis.Cerrar(m); S.Pagar(m, Math.Min(2, m.Plata)); S.Toast(m, "Los pacos separaron la pelea: −2 lucas", 2); } peleando = false; } ATodos("Entraron los pacos. Todos piolas, hasta el choro", 0); return 15f;
                case "quiltro_ladron": if (fila <= 0) return 0f; quiltro = P.Poner(this, id, L.AMundo(L.Plano.Puerta), 0f, "quiltro"); if (quiltro == null) return 0f; quiltroConCompleto = false; quiltro.Ir(En("completos"), 6f); S.Sonido("perro", En("puerta"), 1f, 25f); return 16f;
                case "cobs_fila": fila = Math.Min(7, fila + 2); for (int i = 0; i < 2; i++) { a = P.Poner(this, id, En("fila4") + new V3(1f + i, 0f, -0.6f), 0f, "del_cobs"); if (a != null && i == 0) S.Decir(a.N, "¡Dos completos para el tercer tiempo!"); } ATodos("Los del COBS se metieron a la fila: dos más adelante", 2); return 22f;
            }
            return 0f;
        }
        protected override void MientrasPasa(string id, float dt)
        {
            if (id != "quiltro_ladron" || quiltro == null || !quiltro.Vive) return;
            if (!quiltroConCompleto) { if (quiltro.Llego) { quiltroConCompleto = true; tQuiltro = 0f; ATodos("¡El quiltro se robó un completo! Que alguien lo agarre", 2); S.Sonido("perro", quiltro.N.Pos, 1f, 25f); } return; }
            tQuiltro -= dt; if (tQuiltro <= 0f || quiltro.Llego) { tQuiltro = 2.5f; quiltro.Ir(Suelto(), 5.4f); }
        }
        V3 Suelto() { return L.AMundo(new V3(S.Azar.Entre(-5.5f, 6f), 0f, S.Azar.Entre(-5f, 1.5f))); }
        void Atrapar(Monito m) { if (!quiltroConCompleto) return; quiltroConCompleto = false; Resuelto = true; Participa(m); fila = Math.Max(0, fila - 1); ATodos(m.Ficha.Nombre + " recuperó el completo. Por la hazaña, uno menos en la fila", 1); }
        protected override void DejaDePasar(string id, bool solo)
        {
            if (id == "cajero_lento") cajeroLento = false; if (id == "quiltro_ladron") { if (solo && quiltroConCompleto) { fila = Math.Min(7, fila + 1); ATodos("El quiltro se fue feliz. Hay que esperar otro", 0); Formar(fila); } quiltroConCompleto = false; quiltro = null; } if (id == "cobs_fila" && solo) fila = Math.Max(0, fila - 1);
        }
    }
}
