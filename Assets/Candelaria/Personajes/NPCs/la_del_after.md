---
id: la_del_after
nombre: La del After
apodos:
  - La Última y Nos Vamos
  - Fundido a Negro
tipo: npc
clase: mina
titulo: ¿y si seguimos en mi casa?
donde:
  - Candelaria
  - Paseo Los Trapenses
  - Copec Trapenses
  - Camino El Huinganal
hora: desde el minuto 4
color_pelaje: "#E0457B"
color_secundario: "#20123A"
accesorio: lentes de sol a las cuatro de la mañana y una bolsa de papas que no convida
voz_tono: 0.9
vida: 90
velocidad: 3.6
vision: 16
dano: 0
efecto: "Te invita a su after, pero es una quest (La última y nos vamos): papas y hielo, acompañarla a su casa sin que la ex le arruine la noche, lucirse con sus amigas en el baile o el beerpong y recién ahí quedarse a dormir donde ella"
efecto_duracion: 720
probabilidad: 0.35
da:
  - 100 de vida, la curadera en el piso y el poder recargado
  - viaje gratis hasta la farmacia
quita:
  - un ítem que se te quedó allá
  - "la salud: 65% de salir con una peste hasta que te curen"
  - entre 35 y 60 minutos del reloj de la noche
como_se_vence: Dile que no dos veces; no insiste una tercera
frases:
  - ¿Y si seguimos en mi casa?
  - Es aquí mismo. Son dos cuadras. Son nueve.
  - Hay papas
  - Tengo un tecito y un sillón que se hunde
  - Vemos una película. La primera media hora.
  - El after es gratis, pero se paga
  - Tu casa está cerrada y la mía no
  - Todos se van temprano, qué lata
  - Mañana es domingo. Y si no es domingo, también.
  - Yo te despierto a las nueve. Nunca he despertado a nadie.
  - Tranquilo, si no quieres no pasa nada
  - Avísale a tus amigos que llegas tarde
frases_ataque:
  - Ya, vamos, que se enfrían las papas
  - Buenas noches
  - Se te quedó algo en el sillón
frases_derrota:
  - Ya, buena. Escríbeme si te arrepientes.
  - Más papas para mí
  - Qué responsable. Qué fome.
---

# La del After — ¿y si seguimos en mi casa?

## Quién es
Son las cuatro, no hay Uber, tu casa queda lejísimos y aparece ella diciendo que hay papas. Todo indica que es mala idea. Todo.
No obliga a nadie: pregunta, y si le dices que no, no hay drama. Si le dices que sí, la pantalla se va a negro. Lo que pasó entre el negro y la farmacia no lo sabe nadie, ni siquiera el juego. Lo único claro es que amaneciste mejor de vida y peor de salud.

## Cómo se ve
- Monita fucsia, pelaje aplastado de un solo lado como si ya se hubiera quedado dormida una vez hoy.
- Lentes de sol de noche. Si se los baja, abajo hay ojeras con otros lentes.
- Bolsa de papas que suena cada vez que piensa. Nunca convida. Nunca.
- Atrás suyo camina siempre un taxi con la luz apagada a 5 m, sin chofer visible. Nadie habla del taxi.

## Qué hace
Ya no la pone el director en la calle: la ofrece `ModuloQuests` (ver `Docs/QUESTS.md`), una sola quest a la vez, después de los 3 minutos y lejos de la disco. Aparece al lado del que anda a pie y dice "¿Y si seguimos en mi casa? Pero faltan papas".
1. **Faltan papas**: hielo y papas (o chelas), dos cosas. Te da +50 de vida y pila.
2. **Acompáñala**: camina hasta su casa (120 a 200 m) solo si alguien va al lado. En el camino aparece la ex de alguien y después su ex, el funado del COBS: un empujón los espanta. Tiene tres corazones: si la arruinan, la dejan sola o le pegan, pierde uno; sin corazones se va sola en el taxi.
3. **El after**: parlante, sillón, mesa de beerpong, cumbia y confeti en la vereda, con dos amigas bailando. Hay que lucirse en el baile o en el beerpong.
4. **¿Te quedái?**: el que se lució se queda a dormir donde ella (fundido a negro, final *¿Dónde dormiste?*). Los demás pueden quedarse en el after.

La tabla de abajo es la versión vieja (cuando se la topaba el director): queda como referencia de sus frases y del fundido.

| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Se está yendo | parte su hora | se despide de gente que no está | 2.0 | jugador a 16 m con menos de 60 de vida o solo a más de 12 m de los demás |
| Te acompaña | eligió a alguien | camina al lado conversando 4 s | 3.6 | pasan 4 s a menos de 3 m |
| Invita | terminó la conversa | pregunta y muestra dos botones del mismo porte, SÍ y NO, por 8 s. Aceptar es mantener 1.5 s; no contestar vale como no | 0 | contestaste |
| Última y nos vamos | primer NO | "ya, pero una": espera 6 s y pregunta otra vez | 3.6 | contestaste de nuevo |
| Fundido a negro | dijiste SÍ | la pantalla se va a negro 3 s: se oye una bolsa de papas, un ronquido y un gallo. Para los demás desapareces 10 s | 0 | pasan 10 s |
| Amaneciste | terminó el negro | apareces afuera de la farmacia, sentado en la cuneta, con 100 de vida, sin curadera, el poder listo, un ítem menos, un calcetín cambiado y, 65% de las veces, una peste | 0 | altiro |
| Se va | segundo NO | se despide bien y se sube al taxi | 3.6 | no vuelve a preguntarle al mismo jugador |

**Las pestes** (65% de probabilidad de salir con una; cuál toca es al azar, 1 de 3)
| Peste | Cómo se ve | Qué hace |
|---|---|---|
| Ladillas | bichitos de caricatura con maletas saltando en el pelaje | cada 8 s paras 1 s a rascarte y 1 de cada 3 veces se te cae el ítem de la mano. Si pasas 3 s a menos de 1 m de un amigo, uno se cambia de casa y se la pegas |
| Gonorrea | nubecita verde que hace "blup" | tu aguante máximo baja 30% y cada 15 s pegas un grito que se oye a 18 m |
| Sífilis | manchas de colores que brillan de noche | 1 de cada 3 veces tu poder sale al revés: el que cura pega, el que empuja atrae |

**Números para programar**
- `efecto_id: peste` · `prob_peste: 0.65` · `peste_duracion: 720` (toda la partida si no te curas) · `negro: 3` · `ausencia: 10` · `reloj_min: 35` · `reloj_max: 60` · `item_perdido: 1` al azar
- Los efectos son los mismos de la ficha de la farmacéutica, que cura por 4, 6 u 8 lucas; el Contacto de Pedro cura gratis.
- Las ladillas contagiadas duran 60 s y no se vuelven a contagiar.
- Una sola peste a la vez. Un after por jugador por partida.
- No se puede aceptar con una enemiga a menos de 8 m: ella dice "arregla eso primero".
- Mientras estás ausente nadie te puede pegar ni revivir. Si eras el último en pie, no se ofrece.
- Con el perfume de la farmacia queda encantada 5 s: se come las papas y se le olvida invitarte.
- El fundido es negro parejo. No se muestra ni se insinúa nada: solo los tres sonidos.

## Cómo zafar
1. Dile que no. Dos veces. De verdad se va.
2. Si andas con 10 de vida y la farmacia te queda de camino, dile que sí: es la curación más completa del mapa, con letra chica.
3. Guarda antes lo bueno: pásale el ítem que te importa a un amigo.
4. Si alguien vuelve rascándose, 1 m de distancia. Se le quiere igual, pero de lejos.

## Qué te da o te quita
- **Te da:** vida llena, poder cargado y un viaje a la farmacia.
- **Te quita:** un ítem y la dignidad, hasta que te atiendan por altoparlante.

## Guiños
- "El after es gratis, pero se paga" sale de una entrada con el after cobrado aparte (febrero de 2025). Maluk: "Cómo te van a cobrar el after".
- Si Tuto pasa a 5 m dice "Caigo" y ella lo anota para más rato.
