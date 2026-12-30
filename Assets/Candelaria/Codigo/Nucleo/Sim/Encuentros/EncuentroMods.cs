using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Rive Mods en el McDo: tres pendrives en el capó, cada uno con un mod. Se paga, se instala (99%…) y hace algo buenísimo o sale malo. Mientras uno lo distrae, otro le puede sacar la caja de donuts.</summary>
    public sealed class EncMods : Encuentro
    {
        struct Mod { public string Id, Nombre; public int Precio; public Mod(string i, string n, int p) { Id = i; Nombre = n; Precio = p; } }
        static readonly Mod[] Todos = { new Mod("full_vanilla", "Full vanilla", 1), new Mod("ojitos", "Ojitos", 3), new Mod("pata_de_fibra", "Pata de fibra", 4), new Mod("cachitos", "Cachitos", 5), new Mod("ram_europea", "Ram europea", 6), new Mod("late_compa", "Late compa", 8) };
        const int Late = 5; static readonly string[] Otros = { "portal", "copec_trapenses", "shell_trapenses" };
        static readonly string[] FMods = { "Noventa y nueve por ciento... ya casi...", "Es fake, pero fake del bueno", "Key europea, no necesitas VPN", "¿Reembolso? Reinicia y me cuentas" }, FAmigos = { "Sí o sí fue el mods", "¿Metiste otro mod full vanilla?", "Por favor no rive slang" };
        readonly int[] mesa = { -1, -1, -1 }; readonly bool[] vendido = new bool[3]; readonly string[] texto = new string[3], corto = new string[3]; readonly Dictionary<int, int> compras = new Dictionary<int, int>();
        Npc riv; Auto auto; bool saluda; bool rebaja, baneado, donuts = true, lateUsado; int ganados;
        protected override string Aviso { get { return M.DelGrupo("risv") != null ? "El Risv Mods está en el McDo" : LugarId == "mcdonalds" ? "El Mods está en el McDo" : "Anda el Mods por aquí"; } }
        public override int Personajes { get { return 1; } }
        public override bool ElegirLugar() { return M.Ubicar(this, McDo, 150f) || M.Ubicar(this, Otros, 150f) || M.EnLaCalle(this, true); }
        static readonly string[] McDo = { "mcdonalds" };
        public string ModDe(int i) { return mesa[i] < 0 ? "" : Todos[mesa[i]].Id; }
        /// <summary>Elige qué hay en un pendrive (pruebas).</summary>
        public void PonerMod(int i, string id) { mesa[i] = Array.FindIndex(Todos, m => m.Id == id); Letreros(); }
        Monito Muerto() { foreach (Monito m in S.Monitos) if (!m.Fantasma && m.Mov.Estado == Estado.Muerto) return m; return null; }
        int Precio(int i) { return Math.Max(1, Todos[mesa[i]].Precio - (rebaja ? 1 : 0) - (M.DelGrupo("risv") != null ? 1 : 0)); }
        void Letreros() { for (int i = 0; i < 3; i++) { if (mesa[i] < 0) continue; int p = Precio(i); corto[i] = Todos[mesa[i]].Nombre + " (" + p + (p == 1 ? " luca" : " lucas"); texto[i] = "Instalar " + corto[i] + ")"; corto[i] += ", no te alcanza)"; } }

        protected override void Armar()
        {
            if (mesa[0] < 0) { List<int> l = new List<int> { 0, 1, 2, 3, 4 }; S.Azar.Barajar(l); for (int i = 0; i < 3; i++) mesa[i] = l[i]; }
            riv = Crear("rive_mods", Al(-0.6f, 0f), Rumbo); auto = PonerAuto(TipoAuto.RiveMods, Al(1.6f, 3.4f), Rumbo + 0.5f * Mate.PI); auto.Marcar(Marca.Brillo, true); auto.Extra = 1; V2 d = Mate.Dir(auto.Rumbo), capo = auto.Pos.XZ + d * 2.5f; Letreros();
            for (int k = 0; k < 3; k++)
            {
                int i = k; V2 p = capo + d.Derecha * ((i - 1) * 0.9f); Objeto o = vendido[i] ? null : Poner(Utileria.Pendrive, p, auto.Rumbo, 0.2f); if (o != null) o.Pos.Y += 0.9f;
                Tecla("mod", Piso(p), 1.9f, 0f, m => baneado || vendido[i] || Compras(m) >= 2 ? null : m.Plata >= Precio(i) ? texto[i] : corto[i], m => Instalar(m, i, o));
            }
            Tecla("rebaja", auto.Pos - (d * 1.6f).Con(0f), 1.6f, 1.5f, m => rebaja || baneado ? null : "Pedirle rebaja", m => { rebaja = true; Letreros(); Di(riv, "Ya, pero sale con ventanitas"); Participa(m); });
            Tecla("donuts", auto.Pos + (d.Derecha * 1.3f).Con(0f), 1.6f, 3f, m => donuts && !baneado ? M.Jugandolo(this) > 0 ? "Sacarle la caja de donuts (está distraído)" : "Sacarle la caja de donuts" : null, m => { Participa(m); Sacar(m, M.Jugandolo(this) > 0); });
        }
        int Compras(Monito m) { int n; return compras.TryGetValue(m.Id, out n) ? n : 0; }
        void Instalar(Monito m, int i, Objeto o)
        {
            int p = Precio(i); if (m.Plata < p) { S.Toast(m, "No alcanza: vale " + p + " y tienes " + m.Plata, 2); Di(riv, "Sin plata no hay key"); return; } if (M.Perseguido(m) || vendido[i] || !S.Pagar(m, p)) return;
            Sesion s = M.Abrir(this, m, Minis.Mods(Todos[mesa[i]].Id, Todos[mesa[i]].Nombre), rebaja ? 0.1f : 0f, 0, p, i); if (s == null) { S.DarPlata(m, p); return; }
            vendido[i] = true; if (o != null) o.Borrar = true; compras[m.Id] = Compras(m) + 1; Participa(m); Di(riv, FMods, true);
            if (M.Solo && donuts && S.Azar.Prob(0.5f)) M.En(4f, this, () => { Monito a = M.Amigo(auto.Pos.XZ, 14f); if (a != null && donuts && !baneado) Sacar(a, true); });
        }
        public override void AlTerminarMini(Sesion s)
        {
            int i = s.Etiqueta; Monito m = s.M; if (s.Interrumpida) { vendido[i] = false; compras[m.Id] = Compras(m) - 1; return; } s.Lucas = -s.Apuesta; int mod = mesa[i]; bool gana = s.Gano; if (gana) ganados++;
            Hacer(m, mod, s.Resultado); if (mod == Late) lateUsado = true; Di(riv, FMods); Monito g = M.Amigo(m.Pos.XZ, 12f); if (g != null) S.DecirUna(g, FAmigos);
            if (gana && mod == 0 && S.Azar.Prob(0.1f)) { S.Toast(m, "No era full vanilla: venían los otros dos adentro", 1); for (int k = 0; k < 3; k++) if (k != i) Hacer(m, mesa[k], 1f); }
            if (gana && ganados == 3) { foreach (Monito a in S.Monitos) if (a.EnPie && D(a, Pos) < 40f) { a.Poner("rapido", 10f, 1.2f); S.Toast(a, "¡All the mods!", 1); } S.Visual("confeti", m.Pos); }
        }
        void Hacer(Monito m, int mod, float r)
        {
            bool gana = r >= 1f;
            switch (Todos[mod].Id)
            {
                case "full_vanilla": S.Toast(m, "Instalado. No pasó nada. Garantizado", 0); break;
                case "ojitos":
                    if (r > 0f) { foreach (Npc n in S.Npcs) if (n.Ficha.Hostil && !(n.Mente is Encuentro) && V3.Dist(n.Pos, m.Pos) < 45f) n.Poner("marcada", gana ? 15f : 8f); S.Toast(m, "Ahora las ves a todas", 1); } else { m.Poner("marcada", 10f); S.Toast(m, "Salió al revés: te ven a ti", 2); } break;
                case "pata_de_fibra": if (r > 0f) { S.Toast(m, "Pata de fibra lista. Arranca", 1); Correr(m, m.Pos.XZ, S.Tiempo + 5f, gana ? 1.5f : 1.25f, gana ? 10f : 8f); } else { S.Toast(m, "Laggeas", 2); for (int k = 1; k <= 3; k++) M.En(2f * k, null, () => Tiron(m)); } break;
                case "cachitos": if (r > 0f) { m.Poner("invisible", gana ? 14f : 7f); S.Visual("teleport", m.Pos); S.Toast(m, "Con cachitos no te reconoce nadie", 1); } else { S.Sonido("bocina", m.Pos, 1f, 60f); Ruido(m, "40"); S.Toast(m, "Se te pegó la bocina en la cabeza", 2); } break;
                case "ram_europea": if (gana) CargarPoder(m); if (r > 0f) { m.Poner("ram", 600f); S.Toast(m, "La próxima recarga del poder sale a la mitad", 1); } else { m.Recarga += 20f; S.Toast(m, "La ram venía mala: +20 s de recarga", 2); } break;
                case "late_compa":
                    Monito a = Muerto(); if (a == null) { S.Toast(m, "Late compa: no hay nadie a quien traer", 0); break; } S.Revivir(a, m, gana ? 40f : 20f); S.Mandar(a, m.Pos.XZ + Mate.Dir(m.Rumbo) * 1.4f); if (r <= 0f) a.Curadera = 85f; S.Visual("teleport", a.Pos); S.Toast(-1, a.Ficha.Nombre + " volvió. Fue el mods", 1); break;
            }
        }
        /// <summary>El efecto de velocidad parte al alejarse 6 m del auto o a los 5 s.</summary>
        void Correr(Monito m, V2 desde, float hasta, float fuerza, float dura) { if (S.Tiempo >= hasta || V2.Dist(m.Pos.XZ, desde) > 6f) { m.Poner("rapido", dura, fuerza); S.Visual("vapor", m.Pos); return; } M.En(0.2f, null, () => Correr(m, desde, hasta, fuerza, dura)); }
        void Tiron(Monito m)
        {
            if (!m.EnPie || m.Mini != "" || m.CargadoPor != 0 || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) return; Choque c; V3 p = S.Mundo.Mover(m.Mov.Pos, (Mate.Dir(m.Mov.Rumbo) * -3f).Con(0f), Reglas.Radio, Reglas.Alto, out c); p.Y = S.Mundo.Suelo(p.X, p.Z, m.Mov.Pos.Y);
            m.Mov.Pos = m.Pos = p; S.Visual("teleport", p, 1f, m.Id);
        }
        /// <summary>La caja de donuts: solo lo pillan una de cada cuatro si hay alguien instalando.</summary>
        void Sacar(Monito m, bool distraido)
        {
            if (!donuts || baneado) return; float pillan = m.Ficha.Id == "beals" ? 1f : m.Ficha.Id == "abdo" ? 0.1f : distraido ? 0.25f : 0.8f;
            if (!S.Azar.Prob(pillan)) { donuts = false; Regalar(m, "donuts", 2); S.Curar(m, 10f); foreach (Sesion s in M.Sesiones) if (s.E == this && s.M != m) S.Curar(s.M, 10f); S.Toast(-1, m.Ficha.Nombre + " le sacó las donuts al Mods", 1); return; }
            donuts = false; baneado = true; Di(riv, "¡La caja NO, compa! ¡Baneados!"); S.Sonido("bocina", auto.Pos, 1f, 60f); Ruido(m, "40"); Castigar(m, 6f, "un portazo de Rive Mods"); Botar(m, m.Pos.XZ - auto.Pos.XZ, 4f, 0.9f);
        }
        protected override void Pasar(float dt)
        {
            if (!saluda && S.Tick % 15 == 0 && M.JugadorCerca(Pos, 25f) != null) { saluda = true; S.Visual("luz", auto.Pos + (Mate.Dir(auto.Rumbo) * 2f).Con(0.7f), 5f); M.En(0.4f, this, () => S.Visual("luz", auto.Pos + (Mate.Dir(auto.Rumbo) * 2f).Con(0.7f), 5f)); }        // dos cambios de luces
            if (S.Tick % 60 == 0 && !lateUsado && !baneado && mesa[0] != Late && mesa[1] != Late && mesa[2] != Late && Muerto() != null) for (int i = 0; i < 3; i++) if (!vendido[i]) { mesa[i] = Late; Letreros(); break; }        // solo aparece si ya cayó alguien
            if (!Ocupado && (baneado || vendido[0] && vendido[1] && vendido[2] && !donuts)) Cerrar();
        }
    }
}
