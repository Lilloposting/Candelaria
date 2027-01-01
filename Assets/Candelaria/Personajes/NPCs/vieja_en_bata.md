---
id: vieja_en_bata
nombre: La Vieja del Pepo
apodos:
  - La Vieja en Bata
  - Chancla Certera
  - La de la Luz del Porche
tipo: npc
clase: enemiga
titulo: son las cuatro de la mañana, cabros
donde:
  - Av. Bernardo Larraín Cotapos
hora: toda la partida
color_pelaje: "#F4A6B8"
color_secundario: "#6EC5E9"
accesorio: bata acolchada, tubos en el pelo y dos chanclas de goma que vuelven solas
voz_tono: 0.9
vida: 100
velocidad: 2.6
vision: 16
dano: 9
efecto: Chancletazo que te empuja 1.5 m; con tres en 6 s quedas sentado, y si te ve 6 s te reporta y llega el segurito
efecto_duracion: 0.4
probabilidad: 0.6
da:
  - "chancla: ítem, 3 lanzamientos, 12 m, 15 de daño, aturde 1.2 s y vuelve"
quita:
  - 9 de vida por chancletazo
  - "el anonimato: te reporta a los vecinos"
como_se_vence: Pasa caminando y no se prende la luz; si ya despertó, atrápale las dos chanclas
frases:
  - ¡Son las cuatro de la mañana, cabros de miéchica!
  - ¿Ustedes creen que están en su casa?
  - ¿Dónde está el Pepo? ¡PEPO!
  - Los estoy viendo. A los cuatro. Al del arbusto también.
  - Ya los reporté. Los reporté antes de que llegaran.
  - Esa risa la escucho todos los viernes
  - ¡Bájenle al volumen a esa cara!
  - El Pepo no sale más con ustedes. Ya se lo dije el viernes pasado.
  - ¡El pasto no es baño!
  - Tengo dos chanclas y todo el tiempo del mundo
  - ¿Comieron algo? No me importa, igual los voy a chanclear.
  - En esta esquina no se grita ningún gol
frases_ataque:
  - ¡Chanclazo!
  - ¡Y esta es por el ruido de ayer!
  - ¡No te corras, que te toca igual!
  - ¡Vuelve, chancla!
frases_derrota:
  - Mis chanclas... eran de feria, pero eran mías
  - Me voy a acostar. Pero con un ojo abierto.
  - Mañana hablamos con la directiva
---

# La Vieja del Pepo — son las cuatro de la mañana, cabros

## Quién es
La vieja del Pepo, en bata, en la esquina de su casa, con el sueño más liviano de La Dehesa. Está esperando que llegue el Pepo, y mientras tanto le toca al que pase.
Nunca sale del antejardín. No le hace falta: tiene dos chanclas, brazo de olímpica y el teléfono de los vecinos en marcado rápido. Es el semáforo del barrio: caminando pasan todos, corriendo no pasa nadie.

## Cómo se ve
- Monita rosada bajita, bata celeste acolchada hasta el suelo, tubos en el pelo que tiritan cuando apunta.
- De noche se ve solo la silueta contra la luz del porche, quieta, con la chancla en alto. Es más chica de lo que parece por la sombra.
- Chanclas de goma con estela. En el aire giran y hacen "fuip, fuip, fuip". De vuelta suenan igual, pero por atrás tuyo.
- Los perros de la cuadra se callan cuando se prende su luz.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Duerme | parte la noche o pasaron 12 s sin ruido | luz apagada. No ve nada, pero escucha a 16 m a quien corra, grite o use un poder (menos Stealth Puke y Contacto) | 0 | escucha algo |
| Prende la luz | escuchó algo | se ilumina un círculo de 14 m desde la puerta. Se oye "¿quién anda?" | 0 | pasan 1.2 s |
| Sapea | la luz está prendida | parada en el porche, gira hacia el jugador que más se mueve. El que se queda tieso dentro de la luz no le interesa por 3 s | 0 | ve a alguien a 12 m |
| Chancletazo | jugador a 12 m, con chancla en la mano | levanta el brazo 0.5 s y lanza a 14 m/s, en curva suave. 9 de daño, empuja 1.5 m, aturde 0.4 s. La chancla vuelve a los 1.6 s y también pega de vuelta | 0 | recarga 2.2 s |
| Sale al antejardín | jugador a 4 m de la puerta | trota con la chancla en la mano: pega a 1.2 m, mismo daño | 2.6 | el jugador sale de los 14 m; ella no pasa del antejardín |
| Reporte | vio a alguien 6 s seguidos | habla 2 s por teléfono. A los 20 s el segurito corta su ronda y llega a ese punto; si en la partida no hay segurito, le contesta la grabadora. Un reporte cada 60 s | 0 | cuelga |
| Descalza | le atraparon las dos chanclas | grita, no puede atacar y salta en una pata por el frío del suelo | 1.2 | recupera una chancla o pasan 20 s, y se acuesta |
| Se aburre | 12 s sin ruido ni movimiento | apaga la luz y murmura | 0 | altiro |

**Números para programar**
- `efecto_id: chancletazo` · `chancla_alcance: 12` · `chancla_velocidad: 14` · `chancla_recarga: 2.2` · `chanclas: 2`
- Tres golpes en 6 s: quedas sentado 2 s, con estrellitas.
- **Atrapar la chancla:** interactuar en una ventana de 0.35 s cuando viene a menos de 1.2 m. También se puede recoger del suelo si chocó con muralla o auto (queda 4 s antes de volver).
- Caminar no la despierta nunca. Correr, gritar, usar un poder (menos Stealth Puke y Contacto) o que ladre el quiltro, siempre.
- Radio del que no sale: 14 m desde su puerta.
- Cada aturdida le baja 25 de vida; si llega a 0 se acuesta por 60 s.
- La chancla rebota en el escudo de Tala y vuelve a ella: cuenta como una aturdida.

## Cómo zafar
1. Camina. En serio. Es la única esquina del mapa donde el que corre pierde.
2. Si se prendió la luz, quédate tieso 3 s: le pega primero al que se arranca.
3. La chancla pega de ida y de vuelta. Agáchate dos veces.
4. Uno la distrae, el otro le atrapa las chanclas. Quedan con dos chanclas buenas para la reja, y a la Hartmann un chanclazo le hace soltar llaves.

## Qué te da o te quita
- **Te da:** hasta dos chanclas por partida, el mejor proyectil del juego porque vuelve.
- **Te quita:** 9 de vida por golpe y te manda al segurito encima.

## Guiños
- Si el Pepo viene en el grupo, los chanclazos son todos para él y le sale una frase especial cada vez. A los demás los deja pasar si van callados.
- Si el Pepo llega dormido o a caballito, no le pega a nadie: abre la reja, los reta en voz baja y deja desayuno servido.
- Lo de reportar viene de los avisos del barrio que cada cierto rato alguien manda al grupo. Ella escribe todos.
- "Tala, córrete." "No." Si el que está parado en la luz es Tala, ella le pide que se corra dos veces y a la tercera se rinde.
- Si Maluk está cerca, lo saluda de colega: entre sapos se respetan. A él demora 3 s más en reportarlo.
- **Quest** *Son las cuatro de la mañana* (`QuestVieja`, Docs/QUESTS.md): esta noche el Pepo no contesta y ella sale en bata a buscarlo. Solo chanclazos, retos y desayuno: buscarle la chancla, el interrogatorio, el pan del panadero, que no despierte la cuadra y, al final, sillón y desayuno con reto (final *Desayuno con reto*). Al Pepo se lo lleva a su casa. Al que corre cerca le llega la chancla.
