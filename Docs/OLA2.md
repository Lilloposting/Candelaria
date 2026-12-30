# Ola 2: plan, celular y más cosas en el camino

Pedido del dueño (30-12): "un boton de listo, una animacion de todos borrachos saliendo de la disco y sale el objetivo de volver a tu casa y todos votan a donde quieren ir, pueden ir al macdo y asi hasta cumplir el final ... en el camino si alguno ve el maco dice que va a ir y marca con un waypoint y los demas lo ven". "agrega mas eventos items y minigames en el camino, cosas de nosotros del chat. Mas formas de despertar si te duermes, que si te quedas sentado mucho tiempo quieto te quedas dormido y un amigo te tiene que despertar." "pablo tiene caleta de plata pero toda en dolares y solo sirven para apostar en un casino del celular pero con eso no puedes pagar un uber es plata inutil nomás." "te pueden despertar con un beso de la vieja o con una chela."

Reglas en `DISENO.md` (Sueño, Noqueado y fantasma, Celular) y `FINALES.md` (Antes de salir, El plan y los puntos en el mapa).

## Sala (`Nucleo/Sim/Ola2`)
- `ModuloPlan`: votación al salir (15 s) y durante la noche, el plan, puntos de cada uno, respuestas "voy"/"paso", sugerencia al ver un lugar conocido, los amigos de la máquina también votan y marcan.
- `ModuloCelular`: casino en dólares (avioncito, ruleta, tragamonedas; todo se decide en la sala), prestar dólares, llamar para despertar, Instagram y Tinder con invitación de una mina, batería.
- `ModuloDespertar`: todas las maneras de despertar de `DISENO.md` que no sean de otro módulo.
- Personajes nuevos con conducta propia: `el_regador` (en `ModuloExtras`) y `el_wajeado` (en el hub).
- `ModuloExtras`: 12 o más eventos y encuentros nuevos sacados del chat que no estén en `ENCUENTROS.md`, y 10 o más items nuevos con efecto.
## Vista (`Vista/Ola2`)
- `SistemaPlan`: puntos en el mundo (columna de luz con nombre, icono y distancia), brújula, votación, respuestas rápidas.
- `SistemaCelularExtra`: apps Casino, Instagram, Tinder y Llamar, enchufadas al celular de la interfaz.
- `SistemaSalida`: la animación de todos borrachos saliendo de la disco y el objetivo.
