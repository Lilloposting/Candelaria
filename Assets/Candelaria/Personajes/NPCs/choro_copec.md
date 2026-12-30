---
id: choro_copec
nombre: "El Choro de la Copec"
apodos:
  - "El de la Fila"
  - "Kid Mostaza"
tipo: npc
clase: enemiga
titulo: "la fila empieza donde yo diga"
donde:
  - "Copec Trapenses"
  - "Copec Av. La Dehesa"
  - "Pronto Copec"
hora: "toda la partida"
color_pelaje: "#C98A2B"
color_secundario: "#2E2E38"
accesorio: "servilletero de guantera, mostaza en la nariz como pintura de guerra y bata de boxeador hecha con una toalla de playa"
voz_tono: 0.85
vida: 100
velocidad: 4.2
vision: 7
dano: 9
efecto: "te arma la ronda: cornetes mano a mano bajo el techo de la Copec, con apuesta"
efecto_duracion: 45
probabilidad: 1
da:
  - "lucas: el doble de lo que apostó el grupo"
  - "completo: gratis, y te lo entrega él mismo"
  - "respeto: el choro no molesta más y te guarda el puesto en la fila"
quita:
  - "lucas: la apuesta completa"
  - "vida: 9 por cornete que te entra"
  - "dignidad: 4 s botado con estrellitas dando vueltas"
como_se_vence: "leerle el golpe, esquivar para el lado y pegar cuando se abre; o cederle el puesto en la fila y verlo quedar sin argumento"
frases:
  - "¿Tú estabas antes? Yo estaba antes de que hubiera fila"
  - "Me miraste el completo"
  - "¿Qué te creís, el dueño de la bencina?"
  - "Aquí se pelea con reglas: una, y se me olvidó"
  - "Agárrenme, que lo mato. Agárrenme. ¿Nadie me va a agarrar?"
  - "Yo hacía karate. Una clase. La de prueba."
  - "¿Con palta o sin dientes?"
  - "Cuida mi servilletero, vuelvo altiro"
  - "Hoy ando invicto, porque recién llegué"
  - "A la cuenta de tres. ¿Es en el tres o después del tres?"
  - "Me enojé en la bomba dos y vine a cobrarlo en la seis"
  - "Mi vieja dice que tengo manos de pianista"
frases_ataque:
  - "¡Toma tu número de atención!"
  - "¡Con esta te echo a la super!"
  - "¡Combo agrandado!"
  - "¡Pa la casa sin mayo!"
frases_derrota:
  - "Me resbalé en mostaza. Vale todo menos mostaza."
  - "Ya, tómate el completo. Te lo ganaste, campeón"
  - "Qué buena mano tenís, wn. ¿Hacís clases?"
---
# El Choro de la Copec — la fila empieza donde yo diga

## Quién es
Lleva toda la noche en la fila de los completos y no ha comprado ninguno. No quiere un completo: quiere que alguien se le cole. Si nadie se cuela, se cuela él solo y se reta.
Es puro ruido y harto show. Cuando pierde te abraza, te compra el completo y le cuenta a todos que eres su yunta.

## Cómo se ve
Monito color mostaza, chico y muy parado, con una toalla de playa amarrada como bata y dos rayas de mostaza en la nariz. Hace sombra contra el dispensador de servilletas y a veces el dispensador le gana. Cuando se enoja le sale vapor de las orejas, igual que al hervidor del Pronto.

## Qué hace
1. **En la fila** (inicial): da saltitos bajo el techo, tira combos al aire y mira feo a las servilletas.
2. **Te reta**: si pasas a menos de 7 m de la fila, o le aprietas E, te apunta con un completo imaginario. Tienes 8 s para aceptar, cederle el puesto o seguir caminando.
3. **La ronda**: se juntan los que estén a menos de 15 m, el grupo apuesta de la vaca y empieza la barra. Dura hasta 45 s o hasta que uno queda sentado.
4. **Pelea**: avisa cada golpe con el hombro 0,6 s antes. Izquierda, derecha y uno lento que promete mucho. Si esquivas, queda abierto 0,8 s. Al tercer fallo se tropieza con la toalla.
5. **Pierde**: queda sentado con estrellitas, paga y entrega el completo. No molesta más en toda la noche y saluda al grupo por su nombre.
6. **Gana**: levanta los brazos, da una vuelta olímpica a los surtidores y se queda con la apuesta. Se le puede pedir revancha a los 60 s.
7. **Se demoran**: a los 60 s de ronda alguien avisa y llegan los pacos. Todos vuelven a la fila mirando el techo, él primero.

**Números para programar**
- `efecto_id: cornetes` · `minijuego: cornetes` · `aviso: 0.6` · `abierto: 0.8` · `dano: 9` · `ronda_max: 45` · `pacos: 60` · `revancha: 60` · `apuesta_min: 2` · `apuesta_max: 10` · `paga: 2`
- Curadera: por cada 10 puntos sobre 30, reaccionas 0,03 s más tarde y tus cornetes pegan 8% más fuerte.
- También sirve para un mano a mano amistoso: E frente a un amigo bajo el techo de la Copec arma la misma ronda, sin choro y sin daño de verdad.

## Cómo zafar
- Dile "pasa tú". Nunca se lo han dicho. Queda 10 s pensando y pierde el turno.
- Espera el golpe lento: es el más grande y el que más se abre.
- Si estás muy copeteado, pega primero y esquiva menos. Lento, pero con convicción.

## Qué te da o te quita
Plata, un completo y un amigo raro. O una siesta corta bajo un surtidor, con todo el grupo grabando.

## Guiños
- La Copec es el punto de encuentro del grupo desde siempre. Faltaba que alguien defendiera la fila.
- Es inventado y las peleas son de monitos: estrellitas, mareo y a otra cosa.
