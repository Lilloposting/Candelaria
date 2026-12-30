namespace Cande
{
    /// <summary>Un pedazo de reglas del juego. La sala los llama en orden. Un módulo guarda su propio estado y NO llama a otros módulos: se hablan por la Sala (eventos internos, efectos, entidades).</summary>
    public abstract class Modulo
    {
        protected Sala S;
        internal void Conectar(Sala s) { S = s; AlConectar(); }
        /// <summary>Una vez, al crear la sala: suscribirse a S.AlMensaje, S.AlMorir, etc.</summary>
        protected virtual void AlConectar() { }

        // La disco (Fase.Lobby): los monitos existen y caminan, pero la noche no ha partido. Los demás módulos no se enteran de nada:
        // en el lobby la sala no llama a Tick, no manda AlAviso ni AlGolpear, y AlMensaje solo trae los mensajes de menú (Sala.DeMenu).
        /// <summary>Cada tick en la disco, antes de mover los cuerpos.</summary>
        public virtual void TickLobby(float dt) { }
        /// <summary>En la disco, después de mover los cuerpos.</summary>
        public virtual void DespuesLobby(float dt) { }
        /// <summary>Todo mensaje que llegue estando en la disco.</summary>
        public virtual void MensajeLobby(int slot, MensajeCliente m) { }
        /// <summary>Lo que en la noche saldría por Sala.AlAviso.</summary>
        public virtual void AvisoLobby(string clave, Entidad quien, string txt) { }

        // La noche
        /// <summary>Al partir cada run, después de crear el grupo: poblar, registrar interactuables, limpiar estado.</summary>
        public virtual void IniciarRun() { }
        /// <summary>Cada tick de la run (30 por segundo), antes de mover los cuerpos. Aquí la IA escribe Monito.Ent.</summary>
        public virtual void Tick(float dt) { }
        /// <summary>Después de mover los cuerpos.</summary>
        public virtual void Despues(float dt) { }
        public virtual void TerminarRun() { }
        /// <summary>Aprieta el botón de poder con la recarga lista. Devuelve true si este módulo lo ejecutó; la sala pone la recarga y la frase, salvo que el módulo ya haya dejado Recarga en más de 0 (salió en falso o al revés).</summary>
        public virtual bool UsarPoder(Monito m) { return false; }
        /// <summary>Usa el item de la casilla actual. Devuelve true si lo manejó; la sala descuenta uno si gasta queda en true.</summary>
        public virtual bool UsarItem(Monito m, string item, ref bool gasta) { return false; }
        /// <summary>Permite cambiar un daño antes de aplicarlo.</summary>
        public virtual float AlDanar(Cuerpo victima, Entidad quien, float dano, string causa) { return dano; }
        /// <summary>Último toque a cómo se mueve un monito: Sala.Param lo llama al final. La red manda el resultado al cliente, que predice con él: tiene que ser una lectura pura (sin azar, sin cambiar estado), y puede llamarse varias veces por tick. No tocar Curadera: la interfaz la lee de aquí; para tambalear menos, ModoMov.</summary>
        public virtual void AlMover(Monito m, ref ParamMov p) { }
        /// <summary>Están por botarlo. false = no se cae. Se puede cambiar el impulso, cuánto queda en el suelo y la probabilidad de que suelte lo de cada mano. causa: "empujon" (un amigo), "tropiezo", "waja", "caida", o "" si fue otro módulo.</summary>
        public virtual bool AlFlop(Cuerpo c, string causa, ref V3 impulso, ref float segundos, ref float suelta) { return true; }
        /// <summary>Le van a sumar un impulso sin botarlo. false = ni se inmuta.</summary>
        public virtual bool AlEmpujar(Cuerpo c, ref V3 impulso) { return true; }
        /// <summary>Lo van a dejar viendo estrellas. false = no lo aturden.</summary>
        public virtual bool AlAturdir(Cuerpo c, ref float segundos) { return true; }
        /// <summary>El empujón de ese monito, antes de buscar a quién le llega. true = este módulo lo hizo a su manera (ya se gastó la pila y la espera).</summary>
        public virtual bool Golpe(Monito m, V2 dir) { return false; }
        /// <summary>Empujón conectado, antes de aplicarlo. flop = segundos que queda en el suelo; 0 = solo lo corre.</summary>
        public virtual void AlPegar(Monito quien, Cuerpo a, ref V3 impulso, ref float flop) { }
    }
}
