using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Abdo y los medios cocos (COLA punto 4). Si Abdo pasa por la clínica, la enfermera de turno (ficha enfermera_turno, inventada) le saca una radiografía: en la pantalla salen dos cocos gigantes
    /// y saltan dos más al suelo. Queda impactada, lo jotea de lejos y no pasa nada más. Premio: vida llena y el apodo "Medios Cocos" sobre la cabeza por el resto de la noche. Una vez por noche;
    /// después lo saluda cada vez que pasa. Solo existe si Abdo anda esta noche (lo maneje quien lo maneje); la enfermera y su pantalla aparecen cuando alguien se acerca a la clínica, lejos de la disco.
    /// Eventos: Efecto "apodo:Medios Cocos" (A = Abdo, N = 1; se repite cada 5 s para que lo vea el que llega). La pantalla es Utileria.Radiografia y pasa a Utileria.Cocos; los que saltan, Utileria.Coco.
    /// </summary>
    public sealed class ModuloClinica : Modulo
    {
        public const string Ficha = "enfermera_turno", Quien = "abdo", Apodo = "Medios Cocos", LugarId = "clinica";
        public const float Aparece = 70f, Desaparece = 115f, Llama = 40f, Empieza = 6.5f, Saluda = 9f, Olvida = 15f, EsperaSaludo = 12f, DuraCocos = 30f;

        sealed class Coco { public Objeto O; public int Botes; }
        static readonly float[] Pasos = { 0f, 1.2f, 1.8f, 2.3f, 3.1f, 5.1f, 6.3f, 7.3f, 8.3f };
        static readonly string[] Dice = { "Siempre lo supe", "¿Me lo puede imprimir?", "Esto va directo al grupo", "¿Eso sale en el bitcoin?" };
        static readonly string[] Saludos = { "¡Medios Cocos! ¿Cómo está?", "Adiós, Medios Cocos", "Pase cuando quiera, Medios Cocos", "Ahí va el de los medios cocos", "Muak. Cuídese, Medios Cocos" };
        static readonly string[] Besos = { "Muak. Muak.", "Ay, perdón. Muak.", "Le tiro un besito de turno" };

        readonly List<Coco> cocos = new List<Coco>(); Lugar clinica; Npc enfermera; Objeto pantalla; Monito abdo; Azar az = new Azar(1);
        int paso = -1; float t, tSaludo, tCharla; bool hecho, llamado, lejos = true;

        /// <summary>Ya le tomaron la radiografía esta noche.</summary>
        public bool Hecho { get { return hecho; } }
        public Npc Enfermera { get { return enfermera; } }

        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { cocos.Clear(); clinica = null; enfermera = null; pantalla = null; abdo = null; paso = -1; t = tSaludo = tCharla = 0f; hecho = llamado = false; lejos = true; }
        public override void IniciarRun()
        {
            Limpiar(); az = new Azar(S.Run.Semilla ^ 0x0C0C05); clinica = S.Mundo.BuscarLugar(LugarId); if (S.Fichas.Npc(Ficha) == null) clinica = null;
            foreach (Monito m in S.Monitos) if (m.Ficha.Id == Quien) abdo = m;
        }

        public override void Tick(float dt)
        {
            if (clinica == null || abdo == null) return;
            if (hecho && S.Tick % 150 == 0) Apodar();
            if (S.Tick % 15 == 0) Puesto();
            if (enfermera == null) return; if (enfermera.Borrar || S.Buscar(enfermera.Id) != enfermera) { Quitar(); return; }
            Saltar(dt); Quieta();
            if (paso >= 0) { Escena(dt); return; }
            float d = V2.Dist(abdo.Pos.XZ, enfermera.Pos.XZ);
            if (!hecho) { if (!llamado && d < Llama && Libre(abdo)) Llamar(); if (d < Empieza && Libre(abdo) && abdo.Mov.Estado == Estado.DePie) Empezar(); }
            else if (d > Olvida) lejos = true; else if (lejos && d < Saluda && Libre(abdo) && S.Tiempo >= tSaludo) Saludar();
            if (paso < 0) Charla();
        }
        static bool Libre(Monito m) { return m.EnPie && !m.Fantasma && m.Mini == "" && m.Mov.Estado != Estado.Adentro && m.Mov.Estado != Estado.EnAuto && m.CargadoPor == 0; }

        // ---------- la enfermera y su pantalla ----------
        /// <summary>Aparecen cuando alguien se acerca a la clínica (si hay cupo de gente) y se van cuando no queda nadie cerca.</summary>
        void Puesto()
        {
            bool cerca = false, hay = false;
            foreach (Monito m in S.Monitos) { if (!m.Vivo || m.Llego || m.Fantasma) continue; float d = V2.Dist(m.Pos.XZ, clinica.Entrada); if (d < Aparece) cerca = true; if (d < Desaparece) hay = true; }
            if (enfermera == null) { if (cerca && ModuloDirector.Gente(S) < ModuloDirector.MaxNpcs - 1) Poner(); } else if (!hay && paso < 0) Quitar();          // con ella no se pasa del tope
        }
        void Poner()
        {
            V2 f = Mate.Dir(clinica.RumboEntrada), b = clinica.Entrada, pe = S.Mundo.Caminable(b - f.Derecha * 3.6f + f * 0.6f), pp = S.Mundo.Caminable(b - f.Derecha * 5.8f + f * 0.2f);
            enfermera = S.CrearNpc(Ficha, pe, clinica.RumboEntrada); if (enfermera == null) return; enfermera.Mente = this; enfermera.Hostil = false;
            pantalla = S.CrearObjeto(TipoObjeto.Utileria, pp.Con(S.Mundo.Suelo(pp.X, pp.Z, 2f))); pantalla.Extra = (byte)(hecho ? Utileria.Cocos : Utileria.Radiografia); pantalla.Rumbo = clinica.RumboEntrada; pantalla.Radio = 0.6f;
            lejos = true; tCharla = S.Tiempo + 4f;
        }
        void Quitar()
        {
            if (enfermera != null) enfermera.Borrar = true; if (pantalla != null) pantalla.Borrar = true; enfermera = null; pantalla = null;
            if (paso >= 0) { paso = -1; abdo.Sacar("quieto"); }          // se cortó a medias: queda para otra pasada
        }
        /// <summary>No camina: si la empujan vuelve a su puesto. Igual se le da un paso por tick, para que caiga y se pare como cualquiera.</summary>
        void Quieta() { V2 v = enfermera.Casa - enfermera.Mov.Pos.XZ; bool vuelve = paso < 0 && v.Largo > 0.6f; S.MoverNpc(enfermera, vuelve ? v.Normal : new V2(0, 0), vuelve ? 1.6f : 0f); }
        void Mirar(Entidad a) { V2 d = a.Pos.XZ - enfermera.Pos.XZ; if (d.Largo2 > 0.01f) enfermera.Mov.Rumbo = Mate.GirarHacia(enfermera.Mov.Rumbo, Mate.Rumbo(d), 0.25f); }
        void Llamar() { llamado = true; S.Decir(enfermera, "¡" + abdo.Ficha.Nombre + "! ¡Le toca su control!", 55f); S.Toast(abdo, "Te llaman de la clínica", 0); }
        void Saludar() { lejos = false; tSaludo = S.Tiempo + EsperaSaludo; tCharla = S.Tiempo + 10f; Mirar(abdo); S.Decir(enfermera, az.Uno(Saludos), 30f); S.Visual("corazones", enfermera.Pos + new V3(0, 1.9f, 0), 1.5f, enfermera.Id); }
        /// <summary>Al resto le conversa de vez en cuando, si pasan cerca.</summary>
        void Charla()
        {
            if (S.Tiempo < tCharla) return; tCharla = S.Tiempo + az.Entre(11f, 17f); Monito c = S.MonitoCerca(enfermera.Pos, 8f); if (c == null) return;
            Mirar(c); S.DecirUna(enfermera, enfermera.Ficha.Frases, 25f);
        }

        // ---------- la radiografía ----------
        void Empezar()
        {
            paso = 1; t = 0f; abdo.Poner("quieto", Pasos[Pasos.Length - 1] + 0.4f); abdo.Mov.Vel = new V3(0, 0, 0); Mirar(abdo);
            S.Decir(enfermera, "¡Joven! Radiografía de turno, gratis. Quietito ahí", 30f); S.Toast(abdo, "La enfermera te va a sacar una radiografía", 0);
        }
        void Escena(float dt)
        {
            t += dt; Mirar(abdo); if (!abdo.Vivo || abdo.Llego) { Quitar(); return; }
            while (paso >= 0 && paso < Pasos.Length && t >= Pasos[paso])
            {
                V3 arriba = new V3(0, 1.9f, 0);
                switch (paso)
                {
                    case 1: S.Sonido("foto", abdo.Pos, 1f, 30f); S.Visual("luz", pantalla.Pos + new V3(0, 1.4f, 0), 3f); S.Visual("flash", abdo.Pos, 0.35f, abdo.Id); break;
                    case 2: pantalla.Extra = (byte)Utileria.Cocos; S.Sonido("magia", pantalla.Pos, 1f, 30f); break;          // queda prendida con los cocos toda la noche
                    case 3: for (int i = 0; i < 2; i++) Lanzar(i); S.Sonido("tuf", pantalla.Pos, 0.8f, 25f); break;
                    case 4: S.Decir(enfermera, "Usted... usted tiene los medios cocos", 35f); S.Visual("susto", enfermera.Pos + arriba, 1f, enfermera.Id); break;
                    case 5: if (abdo.EnPie) S.Decir(abdo, az.Uno(Dice), 30f); break;
                    case 6: S.Decir(enfermera, "Pase cuando quiera, ah... cuando quiera", 30f); S.Visual("corazones", enfermera.Pos + arriba, 3f, enfermera.Id); break;
                    case 7: S.Decir(enfermera, az.Uno(Besos), 30f); S.Visual("corazones", abdo.Pos + arriba, 2f, abdo.Id); S.Sonido("magia", abdo.Pos, 0.5f, 15f); break;
                    case 8: Premio(); break;
                }
                paso++;
            }
            if (paso >= Pasos.Length) paso = -1;
        }
        /// <summary>Vida llena, el apodo para toda la noche y cuenta como parada.</summary>
        void Premio()
        {
            hecho = true; lejos = false; tSaludo = S.Tiempo + EsperaSaludo; tCharla = S.Tiempo + 12f; abdo.Sacar("quieto");
            if (abdo.EnPie) { S.Curar(abdo, abdo.VidaMax); S.Parada(abdo, LugarId); } S.Toast(abdo, "Vida llena. Desde hoy te dicen Medios Cocos", 1);
            foreach (Monito m in S.Monitos) if (m != abdo && m.Jugador >= 0) S.Toast(m, abdo.Ficha.Nombre + " ahora es Medios Cocos. Lo dice la radiografía", 0);
            Apodar();
        }
        void Apodar() { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "apodo:" + Apodo, A = abdo.Id, N = 1f, Pos = abdo.Pos, Para = -1 }); }

        // ---------- los cocos que saltan ----------
        void Lanzar(int i)
        {
            V2 f = Mate.Dir(pantalla.Rumbo), lado = f.Derecha * (i == 0 ? 0.55f : -0.55f); V3 p = pantalla.Pos + (f * 0.3f + lado).Con(1.5f);
            Objeto o = S.CrearObjeto(TipoObjeto.Utileria, p, DuraCocos); o.Extra = (byte)Utileria.Coco; o.Radio = 0.45f; o.Rumbo = az.Entre(0f, Mate.DosPI); o.Vel = (f * az.Entre(2.4f, 3.2f) + lado * 1.6f).Con(3.6f); cocos.Add(new Coco { O = o });
        }
        void Saltar(float dt)
        {
            for (int i = cocos.Count - 1; i >= 0; i--)
            {
                Coco c = cocos[i]; Objeto o = c.O; if (o.Borrar) { cocos.RemoveAt(i); continue; }
                o.Vel.Y -= 14f * dt; Choque ch; V3 p = S.Mundo.Mover(o.Pos, new V3(o.Vel.X * dt, 0f, o.Vel.Z * dt), 0.4f, 0.8f, out ch); p.Y = o.Pos.Y + o.Vel.Y * dt; o.Rumbo = Mate.Angulo(o.Rumbo + V2.Dist(p.XZ, o.Pos.XZ) * 1.6f);
                float suelo = S.Mundo.Suelo(p.X, p.Z, o.Pos.Y + 0.5f); if (ch.Muro) { o.Vel.X *= -0.3f; o.Vel.Z *= -0.3f; }
                if (p.Y <= suelo) { p.Y = suelo; if (++c.Botes >= 3 || Math.Abs(o.Vel.Y) < 1.2f) { o.Pos = p; o.Vel = new V3(0, 0, 0); cocos.RemoveAt(i); continue; } o.Vel = new V3(o.Vel.X * 0.55f, -o.Vel.Y * 0.38f, o.Vel.Z * 0.55f); if (c.Botes == 1) { S.Sonido("tuf", p, 0.7f, 20f); S.Visual("polvo", p, 1f); } }
                o.Pos = p;
            }
        }
    }
}
