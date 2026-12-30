# Ola 2: plan, celular y más cosas en el camino

Pedido del dueño (30-12): "un boton de listo, una animacion de todos borrachos saliendo de la disco y sale el objetivo de volver a tu casa y todos votan a donde quieren ir, pueden ir al macdo y asi hasta cumplir el final ... en el camino si alguno ve el maco dice que va a ir y marca con un waypoint y los demas lo ven". "agrega mas eventos items y minigames en el camino, cosas de nosotros del chat. Mas formas de despertar si te duermes, que si te quedas sentado mucho tiempo quieto te quedas dormido y un amigo te tiene que despertar." "pablo tiene caleta de plata pero toda en dolares y solo sirven para apostar en un casino del celular pero con eso no puedes pagar un uber es plata inutil nomás." "te pueden despertar con un beso de la vieja o con una chela."

Reglas en `DISENO.md` (Sueño, Noqueado y fantasma, Celular) y `FINALES.md` (Antes de salir, El plan y los puntos en el mapa).

## Sala (`Nucleo/Sim/Ola2`)
- `ModuloPlan`: votación al salir (15 s) y durante la noche, el plan, puntos de cada uno, respuestas "voy"/"paso", sugerencia al ver un lugar conocido, los amigos de la máquina también votan y marcan.
- `ModuloCelular`: casino en dólares (avioncito, ruleta, tragamonedas; todo se decide en la sala), prestar dólares, llamar para despertar, Instagram y Tinder con invitación de una mina, batería.
- `ModuloDespertar`: todas las maneras de despertar de `DISENO.md` que no sean de otro módulo.
- `ModuloFavores`: los personajes del camino **te piden cosas y si se las das te dan algo**. Pedido del dueño: "los npc te pueden pedir cosas y si se las das te dan beneficios, items o bonificaciones".
  - En cada run 5 a 7 personajes tienen un antojo (globo con el dibujo de lo que quieren): una chela, un completo, fuego, agua, lucas, batería, una firma, que le lleves algo a otro, que le aguantes el bolso, que le saques una foto, que le digas la hora.
  - Se cumple con E y el objeto en la mano (o llevando el encargo). Nadie obliga: si los ignoras, sigues tu camino y a lo más te tiran una frase.
  - A cambio dan algo de su estilo: un item, lucas, vida, menos sueño, el poder cargado, un dato (dónde hay lucas o qué casa está abierta), un atajo, que te acompañen un rato, que distraigan a los pacos o que te despierten una vez si te duermes. Siempre vale más que lo que pidieron.
  - Los que ya son enemigos también pueden pedir: si cumples, te dejan tranquilo toda la noche (el choro de la Copec por un completo, la vieja en bata por sus chanclas, el Funado porque lo escuches 10 s sin grabarlo, el Monje porque le digas que su viejo es choro).
  - Hay cadenas cortas: el guardia quiere un café, el del café quiere sencillo, y así. Máximo 3 pasos.
  - Los amigos de la máquina avisan: "ese quiere una chela". Cuenta como parada.
  - Tabla `Favores` por id de npc: qué pide, frase, qué da, frase de gracias. Mínimo 24 personajes con favor propio, sacados de sus fichas.
- Personajes nuevos con conducta propia: `el_regador` (en `ModuloExtras`) y `el_wajeado` (en el hub).
- `ModuloExtras`: 12 o más eventos y encuentros nuevos sacados del chat que no estén en `ENCUENTROS.md`, y 10 o más items nuevos con efecto.
## Vista (`Vista/Ola2`)
- `SistemaFavores`: globo con el dibujo de lo que pide cada personaje y el premio que salta cuando cumples.
- `SistemaPlan`: puntos en el mundo (columna de luz con nombre, icono y distancia), brújula, votación, respuestas rápidas.
- `SistemaCelularExtra`: apps Casino, Instagram, Tinder y Llamar, enchufadas al celular de la interfaz.
- `SistemaSalida`: la animación de todos borrachos saliendo de la disco y el objetivo.


---

# Lo que viaja entre la sala y la pantalla (fijo: la vista se puede apoyar en esto)

**Clave de persona** (`A` en `Punto`, `Votos`, `responder`, `llamar`, `despertar`, préstamos): 0 a 7 = slot del jugador (aunque ande de fantasma) · **1000 + id del monito** = amigo de la máquina · 900 + slot = la casa de la mina que lo invitó (solo la ve él) · −1 = el plan.

## Mensajes nuevos o precisados
| Mensaje | Campos | Qué hace |
|---|---|---|
| `votar` | Txt `lugar:<id>` o `casa:<apodo>` | con votación abierta, vota o cambia el voto. Sin votación, la abre (pide celular y 40 s desde la anterior) |
| `punto` | Txt `texto\|x\|z` | pone mi punto. Con el texto vacío (`\|x\|z`) la sala le pone el nombre del lugar que haya a 30 m. Txt vacío = borrarlo |
| `responder` | A clave del punto, N 1 voy / 0 paso | contesta el punto de otro (o el plan, −1) |
| `casino` | Txt `ruleta`, A apuesta, N jugada | jugada: 0 a 36 al número, 37 = 00, 100 rojo, 101 negro, 102 par, 103 impar, 104 del 1 al 18, 105 del 19 al 36, 110, 111 y 112 docenas |
| | Txt `tragamonedas`, A apuesta | |
| | Txt `avioncito`, A apuesta, N retiro automático (2 = sacar en 2x; 0 = a mano) | despega |
| | Txt `sacar` | saca la plata del avioncito que va volando |
| | Txt `prestar`, A dólares, N clave de quien recibe | |
| | Txt `pedir` | le pide dólares a Pablo |
| | Txt `retirar` · `saldo` | intentar el retiro · que mande el saldo de nuevo |
| `llamar` | A clave | llama a ese celular |
| `like` · `swipe` | A 1 / 0, Txt id de la foto | |
| `charla` | A 0, 1 o 2 | contesta la pregunta de la mina (el mismo mensaje que usa la disco) |
| `telefono` | Txt app, vacío = lo cerró | la app abierta gasta batería |
| `despertar` | Txt `himno`, `line`, `alarmas`, `arrobar`, `ian` o `quorum`; A clave del dormido (−1 = el más cercano) | empieza esa manera de despertar o se suma a la que ya partió. En `arrobar`, cada mensaje es una arroba |
| `posponer` | | el dormido aplaza las ocho alarmas (una vez) |

## Eventos
- `Punto`: `B` 1 puesta (N = segundos, 0 = no vence, Txt = "Lillo va al McDo") · 0 borrada · 2 alguien contestó "voy" · 3 "paso" (en 2 y 3, `N` = clave de quien contestó y Txt = su nombre) · **4 sugerencia** solo para uno (Txt = "Vi el McDo", N = segundos que dura; apretar V manda `punto` con `|x|z` de ese evento).
- `Votos`: Txt = `clave=voto;clave=voto`, N = segundos que quedan. Con `N = 0` se cerró; el plan ganador llega por `Punto` con A = −1.
- `Telefono`, Txt = `app|título|texto` y siempre se lee bien tal cual. Además:
  - `Casino`: `A` = saldo en dólares, `B` = cuánto ganó o perdió, `N` = resultado. Títulos: `Saldo` · `Ruleta` (N = número, 37 = 00) · `Tragamonedas` (N = r1 × 100 + r2 × 10 + r3; figuras 0 chela, 1 completo, 2 piscola, 3 mayonesa) · `Avioncito` (B = 0 y N = 0: despegó; B menor que 0: explotó en N; B mayor que 0: sacó en N; el multiplicador que se dibuja es `e^(0.15 × segundos)`) · `Préstamo` · `Retiro`.
  - `Instagram` / `Tinder` con `B` mayor que 0: pregunta con tres respuestas, texto `pregunta (1) a (2) b (3) c`, `N` = segundos para contestar con `charla`. Con `B = 0` es un mensaje suelto.
- La casa de la mina llega como `Punto` A = 900 + slot (para uno) y se borra con `B = 0`.
- `Efecto` nuevos: `riega` (rociada del Regador: A = npc, N = largo del cono) · `viento` (N = segundos, B... el rumbo va en `Pos` como vector) · `temblor` (N = segundos) · `lance:<id>` (N 1 partió, 0 terminó, Pos = dónde) · `polera:<cuál>` (A = monito) · `regla:<cuál>` (N = segundos, A = quien la puso) · `sombra` (Pos, N = segundos para que caiga) · `antorcha`, `disfraz` (A = monito, N = segundos).
- `Sonido` nuevos: `trombon`, `viento`, `temblor`, `fuegos`, `tarareo`, `regadera`, `pelotazo`.
