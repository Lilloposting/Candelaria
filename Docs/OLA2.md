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


Lo que se mandan la sala y la vista está en `OLA2_MENSAJES.md`.
