using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>En qué anda un amigo. ModuloAmigos.QueHace lo muestra como texto.</summary>
    enum Tarea : byte { Nada, Seguir, Alcanzar, Guiar, Huir, Revivir, Defender, Pajarear, Buscar, Comprar, Comer, Banca, Reja, Cuidar, Entrar, Subir, Cargar, Dormir }

    /// <summary>Lo que un amigo tiene en la cabeza. Vive en Monito.Mente y se bota si un jugador toma ese monito.</summary>
    sealed class Mente
    {
        public Caracter C; public Tarea Tarea; public float TTarea;     // cuánto lleva en esto

        // hacia dónde va. Lo decide Pensar (6 veces por segundo) y lo ejecuta Caminar en cada tick
        public V2 Destino; public float Radio = 1f; public bool Corre, Urgente, Recto, Llego, Agacha, Trepa;
        public List<V2> Ruta = new List<V2>(48); public int IRuta; public V2 MetaRuta; public bool PideRuta, PideDesvio, SinRuta; public float TRuta = 99f; public bool Segura;
        public V2 DirHuida, MiraA; public float TMira, TVaiven, Chueco; public V2 VaivenV;
        public bool Corriendo = true, Parado = true; public float TArranque;

        // atascos
        public float TFrenado, TMuestra, TSaltar, TPausaSalto, TDesvio, MejorFalta = 1e9f, TSinAvance; public V2 PosMuestra, Desvio; public int Atasco;

        // compañía
        public Monito Sigue; public float TElegir, RumboG, Angulo, Lado, TMiraLinterna;
        // peligro
        public Npc Enemiga, Evita, Objetivo, Presa; public float TPresa, DEnemiga = 1e9f, TPeligro, TReflejo, Sustos, TCoraje, TDefensa, TCalma, LadoDesvio = 1f; public bool MePersigue;      // Sustos: veces que arrancó hace poco; TCoraje: se aburrió de arrancar y pasa corriendo; TDefensa: rato que lleva peleando; TCalma: hace cuánto no ve a ninguna
        // rescate
        public int Rescata; public float TDemora;
        // dónde duerme: Casa es la que tiene entre manos (-1 = ninguna); ADormir: ya decidió irse a acostar ahí
        public bool ViveLejos, Ratero, Antojo, Terco; public float Tope = 84f; public int Casa = -1; public bool ADormir, PorUber, PidioUber, Subio, SinUber; public float TReja, TUber, TPlan, TPlantado;
        // paradas del camino, plata y a caballito
        public Interactuable Visita; public float TEstar, TRegalo; readonly V2[] vistos = new V2[6]; int nVistos; public int Carga; public float TCarga, TSolo;
        // usar cosas con la E
        public int IdAviso; public float Segundos, TApretar, TCerca;
        readonly int[] ignoraId = new int[6]; readonly float[] ignoraT = new float[6]; int iIgnora;
        // distracciones, comida, poder
        public float TPajareo, TItem, TPoder, TCompra, TBaile, TPega, TEspera, TComer = -1f; public V2 Curioso; public bool Comento; public Interactuable Cosa; public byte Casilla; public Boton Aprieta;
        // minijuegos
        public string Mini = ""; public int Rondas, Fallos; public float TMini;
        // habla
        public float TCallado; public string Ultima1 = "", Ultima2 = "", Responde = ""; public float TResponde;
        public int Venganza; public float TVenganza;
        public ushort Seq; public Entrada Ultima;

        public void Pasar(Tarea t) { if (t != Tarea) { if (Tarea == Tarea.Banca) Cosa = null; Tarea = t; TTarea = 0f; TCerca = 0f; IdAviso = 0; } }
        public void Ignorar(int id, float hasta) { ignoraId[iIgnora] = id; ignoraT[iIgnora] = hasta; iIgnora = (iIgnora + 1) % ignoraId.Length; }
        public bool Ignora(int id, float ahora) { for (int i = 0; i < ignoraId.Length; i++) if (ignoraId[i] == id && ignoraT[i] > ahora) return true; return false; }
        public void Visto(V2 p) { vistos[nVistos++ % vistos.Length] = p; }
        /// <summary>Ya anduvo paseando por ahí.</summary>
        public bool YaVio(V2 p) { for (int i = 0; i < nVistos && i < vistos.Length; i++) if (V2.Dist2(vistos[i], p) < 32f * 32f) return true; return false; }
        /// <summary>Descuenta todos los relojes.</summary>
        public void Pasa(float dt)
        {
            TTarea += dt; TRuta += dt; TMira -= dt; TVaiven -= dt; TPausaSalto -= dt; TSaltar -= dt; TElegir -= dt; TApretar -= dt; TPajareo -= dt; TItem -= dt; TPoder -= dt; TCompra -= dt; TBaile -= dt; TPega -= dt; TCallado -= dt; TVenganza -= dt; TPeligro -= dt; TMiraLinterna -= dt; TDemora -= dt; TUber -= dt; TPlan -= dt; TRegalo -= dt; TCoraje -= dt; if (Sustos > 0f) Sustos -= dt * 0.03f; TDefensa = Tarea == Tarea.Defender ? TDefensa + dt : Math.Max(0f, TDefensa - dt * 0.15f); TCalma = DEnemiga < 18f ? 0f : TCalma + dt;
        }
    }
}
