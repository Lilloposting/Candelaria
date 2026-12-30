---
id: rena
nombre: La Rena
apodos:
  - Tac Tac
  - La del Labial
  - La Que Llega Igual
tipo: npc
clase: jefa
titulo: no corre, no se cansa, no se le pasa
donde:
  - la reja de la casa
  - cualquier calle del mapa
hora: cuando el primer jugador vivo queda a 60 m de la reja
color_pelaje: "#8A5A34"
color_secundario: "#FF2E7E"
accesorio: tacos aguja rojos, labial corrido, pestañas gigantes y nariz roja que alumbra
voz_tono: 0.72
vida: 300
velocidad: 3.1
vision: 40
dano: 35
efecto: Cabezazo que te lanza 7 m; si estás botado te da un beso y quedas marcado con labial para todas las enemigas
efecto_duracion: 25
probabilidad: 0.5
da:
  - "taco roto: arma de un uso, 30 de daño y aturde 2 s"
  - 40 s de reja libre cuando se va a retocar
quita:
  - 35 de vida por cabezazo
  - "el escondite: con labial te ven a 40 m por 25 s"
  - la mitad de la velocidad para abrir la reja si está a menos de 10 m
como_se_vence: Llévala al pasto para que se le entierren los tacos; cinco enterradas la dejan descalza y con dos aturdidas más se va a retocar
frases:
  - Tac. Tac. Tac.
  - Tranquilo, mi rey, si yo no tengo apuro
  - Corre no más, yo llego igual
  - ¿Te gusta el labial? Se llama Rojo Reja
  - Vengo caminando desde el Polo con estos tacos
  - Esta nariz no es alergia, es puntería
  - Nunca me invitan a jugar a nada
  - Yo no transpiro, yo brillo
  - Te vi desde la rotonda, mi amor
  - Qué lindo el pasto... que no se me vaya a enterrar nada
  - ¿Te cansaste? Yo no.
  - Ahí en la reja nos vemos
frases_ataque:
  - ¡Permisooooo!
  - ¡Agáchate, que voy con cachos!
  - ¡Un besito en la frente!
  - ¡Esa zapatilla con ese polerón NO!
frases_derrota:
  - El taco no. EL TACO NO.
  - Sin tacos no sueno, te aviso
  - Me voy a retocar y vuelvo
---

# La Rena — no corre, no se cansa, no se le pasa

## Quién es
Es una rena. Literal: cachos, nariz roja, dos metros y medio, tacos aguja. Se arregló para salir, nadie la pasó a buscar y se vino caminando. Lleva horas caminando. Va a seguir caminando.
Es la jefa lenta. La Hartmann te asusta con ruido y pique; la Rena te asusta porque le sacaste dos cuadras de ventaja, paraste a respirar y de nuevo se escucha el tac, tac, tac. Te eligió a ti y no hay apuro.
No es mala. Solo quiere saludar, tiene cachos de un metro veinte y no sabe frenar.

## Cómo se ve
- Rena enorme y gorda de pelo (2.5 m sin contar los cachos), parada en dos patas, pelaje café chocolate muy esponjoso.
- Pestañas postizas del porte de una mano, una siempre medio despegada. Labial rosado fuerte pasado de los bordes.
- Tacos aguja rojos número 58. Cada paso deja un hoyito en el cemento que dura 30 s: sirve para saber por dónde pasó.
- La nariz es un foco rojo de verdad: cono de 14 m y 50 grados. Si ves tu sombra roja en la muralla, es a ti.
- De los cachos cuelga lo que se llevó por delante: una rama, un cono, un letrero de "Se arrienda", la polera de alguien.
- Sonido: un tac cada 0.9 s, se oye hasta 45 m. La música baja sola mientras se acerca y a 8 m queda solo el taco.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Se arregla | parte la pelea | parada al lado de la reja, se mira en un espejito 5 s | 0 | pasan 5 s, o le pegan |
| Elige | termina de arreglarse, pasaron 25 s, o su elegido entró a la casa o murió | elige al jugador vivo que más corrió en los últimos 20 s; el empate lo gana el más cercano. Un foco rojo lo marca 2 s | 0 | pasan 2 s |
| Camina | ya eligió | va derecho al elegido, sin rodeos: atraviesa ligustrinas, corre los autos 2 m y bota basureros. Gira máximo 60 grados por segundo | 3.1 | elegido a 6 m y al frente (cono de 30 grados) |
| Apaga la nariz | elegido a 6 m y al frente | se apaga el foco, silencio total, raspa el suelo con el taco | 0 | pasan 1.2 s |
| Cabezazo | termina el aviso | embiste en línea recta 9 m sin poder doblar: 35 de daño, lanza 7 m, aturde 1.5 s a todos los que toque | 9.0 | recorre 9 m o choca con muralla |
| Se acomoda | terminó el Cabezazo | se arregla el flequillo, no ataca. Si chocó con muralla queda aquí el doble | 0 | pasan 2 s |
| Besito | hay un jugador botado a 2 m o menos | beso en la frente en vez de rematarlo: no hace daño, deja labial 25 s y elige a otro | 0 | pasa 1 s |
| Enterrada | pisa pasto, barro o una rejilla | se le entierra el taco: atrapada, pierde 50 de vida | 0 | pasan 3.5 s |
| Descalza | su vida baja de 100 | se saca los tacos y ya no suena. Más rápida y en silencio total; solo la delata la nariz | 4.4 | su vida llega a 0 |
| Se va a retocar | su vida llega a 0 | se retira a la esquina más lejana de la reja | 5.0 | pasan 40 s; vuelve con tacos nuevos y 150 de vida |
| Se aburre | nunca | no se aburre | 3.1 | nunca |

**Los tacos según su vida**
| Vida | Tacos | Cómo suena | Velocidad |
|---|---|---|---|
| 300 a 200 | los dos | tac, tac, tac | 3.1 |
| 199 a 100 | uno roto, cojea | tac... tac... | 2.6 |
| 99 a 1 | descalza | nada | 4.4 |

**Números para programar**
- `efecto_id: labial` · `labial_duracion: 25` · `labial_visible_a: 40`. Se saca antes pasando por agua: la Laguna de los Patos o el canal.
- `enterrada_dano: 50` · `enterrada_tiempo: 3.5` · después queda 8 s inmune al pasto y evita ese punto (radio 5 m) por 30 s. No sirve quedarse parado en el mismo jardín.
- Descalza ya no se entierra: ahí le quedan 50 de vida, o sea dos aturdidas o un taco por la cabeza y otra más.
- Presión sobre la chapa: con ella a menos de 10 m, abrir la reja va a la mitad de velocidad porque tiembla todo.
- Cada 25 s vuelve a Elegir. Cada vez que repite al mismo, suma 0.15 m/s, hasta 3.7.
- Control (aturdir, botar, encantar, señuelo): si la ficha del poder trae número para jefas, vale ese. Si no, dura la mitad, máximo 4 s. Después queda 5 s inmune a todo control. Le baja 25 de vida y nada la mueve más de 1 m, ni el Impreza ni el Grito. Ítem lanzado que no aturde: 10. Su propio taco: 30.
- Bota un `taco_roto` al bajar de 200 y otro al bajar de 100 de vida.
- Si pisa el control de los pacos queda 8 s quieta buscando el carnet en la cartera. Una vez por partida.
- Sale ella o sale la Hartmann: un solo sorteo al armar la partida, 50 y 50. Nunca las dos.

## Cómo zafar
1. Camina a 3.1 y tú a 3.4, pero si te elige varias veces seguidas se apura hasta 3.7. Túrnense: ella va por el que más corrió, así que mientras uno camina, que otro corra un rato.
2. Cuando se apaga la nariz tienes 1.2 s. Córrete para el lado, nunca para atrás: no dobla.
3. Crúzala por los jardines. Cinco enterradas y queda descalza, pero cada una tiene que ser en un pasto distinto.
4. Que el elegido la pasee por la cuadra mientras los otros abren. El elegido no debería ser el que abre.
5. Si dejó de sonar, no se fue. Se sacó los tacos.

## Qué te da o te quita
- **Te da:** dos tacos rotos por ronda y 40 s de reja libre cuando se va a retocar.
- **Te quita:** 35 de vida por cabezazo, el escondite por 25 s si te besa y la mitad de la velocidad para abrir si la tienes encima.

## Guiños
- "Nunca me invitan a jugar a nada" es el reclamo eterno de toda rena de nariz roja, y también el del que se entera de la junta al otro día por el grupo.
- El empate de "elige al que más corrió" es para que el que se arranca y deja botado al resto pague primero.
- Si el elegido se queda quieto mirándola, dice "al fin alguien con educación" y demora 1 s más en atacar.
- Si alcanza a Lillo en la reja, dice "¿y vo no cerrabai a las 9:89?".
