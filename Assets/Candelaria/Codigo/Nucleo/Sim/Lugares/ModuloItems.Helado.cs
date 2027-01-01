using System.Collections.Generic;

namespace Cande
{
    /// <summary>"Se te cae el helado": corriendo o de un golpe se cae, y cada amigo cerca hace lo de su ficha, uno por uno.</summary>
    public sealed partial class ModuloItems
    {
        struct Reaccion { public float T; public int Quien, Victima, Helado; }
        readonly List<Reaccion> reacciones = new List<Reaccion>();

        void TickHelado(float dt)
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Items[Reglas.ManoIzq] != "helado" && m.Items[Reglas.ManoDer] != "helado" || m.Tiene("mano_firme")) continue;
                if ((m.Mov.Estado == Estado.Flop || m.Mov.Estado == Estado.DePie && m.Vel.XZ.Largo > 5f && S.Azar.Prob((m.Ficha.Id == "prato" ? 0.4f : 0.16f) * dt)) && S.Quitar(m, "helado")) SeCae(m);
            }
            for (int i = reacciones.Count - 1; i >= 0; i--) { Reaccion r = reacciones[i]; r.T -= dt; if (r.T > 0f) { reacciones[i] = r; continue; } reacciones.RemoveAt(i); Reaccionar(r); }
        }
        Objeto Aplastar(V3 p, int dueno) { p.Y = S.Mundo.Suelo(p.X, p.Z, p.Y + 0.3f); Objeto o = S.CrearObjeto(TipoObjeto.Helado, p, 15f, dueno, "helado"); o.Radio = 0.7f; S.Visual("salpicon", p); return o; }

        /// <summary>Después queda 5 s con la mano firme: el que le regalen no se cae al tiro.</summary>
        void SeCae(Monito m)
        {
            m.Poner("mano_firme", 5f); Objeto o = Aplastar(m.Pos + (Mate.Dir(m.Rumbo) * 0.8f).Con(0f), m.Id); S.Toast(m, "Se te cayó el helado", 2); S.Sonido("caida", m.Pos, 0.6f); Ruido(o, "12"); S.Aviso("helado_caido", m);
            int k = 0; foreach (Monito a in S.Monitos) if (a != m && a.EnPie && a.Mov.Estado != Estado.Adentro && V3.Dist(a.Pos, m.Pos) < 14f) reacciones.Add(new Reaccion { T = 0.7f + 0.8f * k++, Quien = a.Id, Victima = m.Id, Helado = o.Id });
        }

        /// <summary>La sala ya se lo soltó de la mano (lo botaron o lo dejó caer): en el suelo un helado no se recoge, se aplasta.</summary>
        void HeladoAlSuelo(Monito m)
        {
            for (int i = S.Objetos.Count - 1; i >= 0; i--) { Objeto o = S.Objetos[i]; if (o.Tipo != TipoObjeto.Item || o.Item != "helado" || o.Dueno != m.Id || o.T > 0.1f || o.Borrar) continue; o.Borrar = true; SeCae(m); return; }
        }

        /// <summary>Lo que dice cada uno (de su ficha). El que no esté dice su ficha tal cual.</summary>
        static readonly Dictionary<string, string> Dichos = new Dictionary<string, string>
        {
            { "pablo", "Jajaja que perra. Al mío le faltaba orégano igual" }, { "tfer", "Toma el mío. Silencio, no digas nada" }, { "tuto", "Ya, quedamos iguales. Ánimo mi perro" }, { "vicho", "Devolví el mío, por si se cae también. Apaño" }, { "ian", "Me regalaron un año de helados. Y me eximí" },
            { "pepo", "Permiso, voy a wajear. Llego en 5" }, { "kevin", "Womp womp. I got you, te traigo uno de USA" }, { "pascal", "No puede ser, el mío también. Te mando audio" }, { "risv", "Me compro otro. Pa mí. Mbappé se va al Madrid" }, { "tala", "¿Alguien se va a comer ese? Nadie mire" },
            { "prato", "Te apuesto un pisco q a mí no se me cae" }, { "abdo", "Espera, cacho el bitcoin y te digo" }, { "beals", "game of throbes. Respect" }, { "lillo", "Nadie se mueva, traje el paño" }, { "palacios", "Hazlo de nuevo que no grabé. No me rio más" },
            { "maluk", "Cómetelo igual, necesitas las proteínas" }, { "pedro", "nice (se muteó)" }, { "ilabaca", "Jajjajaja según yo se te iba a caer igual" }, { "jadre", "Sonríe, va de ícono del grupo" }, { "camilo", "Pero cara la entrada. Voy por uno más barato" },
            { "cleme", "Ohhhh ctm jajsjsjsj. Siéntate un rato" }, { "facuse", "Un tuf en la nuca y se te pasa" }, { "valde", "¿Algn tiene un helado que preste? Lo devuelvo" }, { "oriol", "¡Gol del suelo, chavales! Un minuto de silencio" }
        };
        void Reaccionar(Reaccion r)
        {
            Monito a = S.Buscar(r.Quien) as Monito, v = S.Buscar(r.Victima) as Monito; if (a == null || v == null || !a.EnPie) return;
            Objeto h = S.Buscar(r.Helado) as Objeto; string d; S.Decir(a, Dichos.TryGetValue(a.Ficha.Id, out d) ? d : a.Ficha.Helado);
            switch (a.Ficha.Id)
            {
                case "tfer": S.Dar(v, "helado"); break;
                case "tuto": case "pascal": S.Quitar(a, "helado"); Aplastar(a.Pos + (Mate.Dir(a.Rumbo) * 0.8f).Con(0f), a.Id); break;
                case "prato": if (S.Azar.Prob(0.4f)) { S.Quitar(a, "helado"); Aplastar(a.Pos + (Mate.Dir(a.Rumbo) * 0.8f).Con(0f), a.Id); S.Decir(v, "Se te cayó"); } break;
                case "vicho": S.DarPlata(a, 1); break;
                case "ian": S.Dar(a, "helado"); break;
                case "risv": if (S.Pagar(a, 1)) S.Dar(a, "helado"); break;
                case "abdo": if (S.Azar.Prob(0.5f)) S.Dar(v, "helado"); else if (S.Pagar(v, 1)) { S.DarPlata(a, 1); S.Dar(v, "helado"); S.Decir(a, "Está bajo: te vendo el mío"); } break;
                case "kevin": luego.Add(new Luego { T = 25f, Quien = v.Id, Que = "helado_usa" }); break;
                case "tala": if (h != null && !h.Borrar) { h.Borrar = true; S.Curar(a, 15f); S.Sonido("comer", a.Pos, 0.7f, 12f); } break;
                case "lillo": Limpiar(h != null ? h.Pos : v.Pos, 5f); break;
                case "pepo": { S.Sonido("vomito", a.Pos); Objeto w = S.CrearObjeto(TipoObjeto.Vomito, a.Pos, 25f, a.Id); w.Radio = 0.7f; a.Poner("rapido", 4f, 1.3f); break; }
                case "maluk": case "facuse": case "cleme": S.Curar(v, 5f); v.DarPila(25f); break;
                case "pablo": case "ilabaca": S.Sonido("risa", a.Pos); break;
                case "palacios": case "jadre": S.Visual("luz", v.Pos, 1f, a.Id); break;
            }
        }
    }
}
