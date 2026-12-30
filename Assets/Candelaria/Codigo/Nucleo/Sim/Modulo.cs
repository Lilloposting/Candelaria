namespace Cande
{
    /// <summary>Un pedazo de reglas del juego. La sala los llama en orden. Un módulo guarda su propio estado y NO llama a otros módulos: se hablan por la Sala (eventos internos, efectos, entidades).</summary>
    public abstract class Modulo
    {
        protected Sala S;
        internal void Conectar(Sala s) { S = s; AlConectar(); }
        /// <summary>Una vez, al crear la sala: suscribirse a S.AlMensaje, S.AlMorir, etc.</summary>
        protected virtual void AlConectar() { }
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
    }
}
