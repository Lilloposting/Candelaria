---
id: la_ex
nombre: La Ex
apodos:
  - Escribiendo...
  - La Que Vuelve
tipo: npc
clase: mina
titulo: hola, ¿estás despierto?
donde:
  - cualquier calle del mapa
  - Av. La Dehesa
  - Plaza del Corral
hora: desde el minuto 2; vuelve una sola vez
color_pelaje: "#B79CED"
color_secundario: "#3D2C5E"
accesorio: tu polerón, el que nunca te devolvió, y un celular siempre en escribiendo
voz_tono: 1.1
vida: 80
velocidad: 5.2
vision: 18
dano: 0
efecto: Te escribe tres mensajes; si contestas uno solo se queda con tu poder, si la dejas en visto te lo recarga entero
efecto_duracion: 45
probabilidad: 0.35
da:
  - recarga completa del poder si la dejas en visto
  - "Soltero: +10% de velocidad por 20 s"
quita:
  - tu poder por 45 s si le contestas
como_se_vence: No contestes nada por 7.5 s, o que un amigo a menos de 3 m te quite el celular
frases:
  - Hola
  - ¿Estás despierto?
  - Era para otra persona, perdón. ¿Cómo estás?
  - Soñé contigo, nada que ver
  - Vi tu poder y me acordé de nosotros
  - Pasaba por tu calle. Tres veces.
  - Todavía tengo tu polerón
  - No, nada
  - Nada, olvídalo
  - Te iba a decir algo, pero da lo mismo
  - Estás en línea
  - ¿Con quién andas?
frases_ataque:
  - Sabía que ibas a contestar
  - Esto igual era mío
  - Te lo devuelvo cuando hablemos
  - Ahora sí tenemos que hablar
frases_derrota:
  - Me dejó en visto...
  - Ya, buenas noches
  - Igual te iba a bloquear yo
---

# La Ex — hola, ¿estás despierto?

## Quién es
Es la ex genérica. No es la ex de nadie: es la idea de una ex, a las cuatro de la mañana, con 4 % de batería. Se le aparece al que se quedó solo, porque acompañado no contesta nadie.
No pega, no corre y no grita. Lo único que hace es escribirte. Y ahí está el problema.

## Cómo se ve
- Monita mediana, pelaje lila, ojos enormes con brillito. De lejos da ternura. De cerca, también, y ese es el truco.
- Anda con un polerón dos tallas más grande **del color de pelaje del jugador al que se le apareció**: cada jugador ve el suyo.
- La cara la ilumina solo el celular. Arriba de la cabeza flotan los tres puntitos de "escribiendo...".
- Nunca la ves llegar. Se escucha una notificación a tu espalda y ya está ahí.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Escondida | parte la noche | no existe en el mapa (prefiere calles sin farol); revisa cada 1 s si hay alguien solo | 0 | un jugador pasa 10 s sin amigos a menos de 12 m |
| Aparece | encontró a su solo | sale 10 m detrás de él, fuera de cámara, con un sonido de notificación | 0 | pasa 1 s |
| Escribiendo | ya apareció | lo sigue con los tres puntitos prendidos | 3.6 | llega a 2.5 m, o el jugador junta a un amigo a menos de 5 m (se esconde 40 s) |
| Conversación | jugador a 2.5 m | le manda 3 mensajes, uno cada 2.5 s. En pantalla late un botón gigante de CONTESTAR que crece 20 % por mensaje. El jugador puede caminar, pero no correr | 0 | contesta, aguanta los 3 mensajes o un amigo lo salva |
| Se lo lleva | apretó CONTESTAR o usó su poder durante la conversación | le saca el poder, se lo pone de polerón y se arranca | 5.2 | pasan 45 s, o alguien del grupo la toca a 1.5 m y el poder vuelve altiro |
| En visto | aguantó 7.5 s sin tocar nada | se queda mirando el celular 2 s y se desvanece | 0 | pasan 2 s |
| Vuelve | pasaron 90 s desde que se fue | repite todo una vez más, con el mismo jugador, parta donde parta | 3.6 | una sola vez por partida |

**Números para programar**
- `efecto_id: robo_poder_ex` · `robo_duracion: 45` · `mensajes: 3` · `mensaje_cada: 2.5`
- El botón CONTESTAR usa la misma tecla que "recoger". Es a propósito.
- Rescate: un amigo a menos de 3 m mantiene la tecla de interactuar 0.5 s y sale el globo "¡NOOO, WN!". Cuenta como haberla dejado en visto para los dos.
- `soltero_velocidad: 1.10` por 20 s.
- Con el perfume de la farmacia queda encantada 5 s: dice "te pusiste el que me gustaba" y no escribe nada.
- Si el jugador es Tala y activa su escudo durante la conversación, recita la película de las abejas y ella se va en 2 s.
- Los pulgares del monito tiritan sobre el celular mientras dura la conversación (solo visual).

## Cómo zafar
1. No andes solo. Con alguien a menos de 12 m, ni aparece.
2. Si apareció, suelta el teclado. Son siete segundos y medio. Se puede.
3. Si contestaste, persíguela: va a 5.2 y tú corres a 6.4. Un toque y te devuelve lo tuyo.
4. Si ves a un amigo caminando lento con la cara iluminada, anda a salvarlo. Está a un mensaje de cagarla.

## Qué te da o te quita
- **Te da:** poder recargado entero y "Soltero" (+10 % de velocidad por 20 s, con brillito).
- **Te quita:** el poder por 45 s. No toca tu vida ni tus cosas. Bueno, el polerón.

## Guiños
- Al ganarle suena un locutor y sale el cartel "SOLTERO, HAGO LO QUE QUIERO".
- El tercer mensaje siempre es "No, nada" o "Nada, olvídalo". Va al final a propósito: es el más difícil de dejar en visto.
- Es genérica con ganas: no tiene nombre, ni historia, ni se parece a nadie. Si alguien dice "es igual a...", se le descuenta la suerte.
