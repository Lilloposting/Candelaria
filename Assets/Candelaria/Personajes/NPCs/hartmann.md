---
id: hartmann
nombre: La Hartmann
apodos:
  - La del Llavero
  - "La 9:89"
  - Chin Chin
tipo: npc
clase: jefa
titulo: la que cierra la reja antes de la hora
donde:
  - la reja de la casa
hora: cuando el primer jugador vivo queda a 40 m de la reja
color_pelaje: "#7FE0C3"
color_secundario: "#FF3B30"
accesorio: llavero con 40 llaves y un moño que es una baliza roja giratoria
voz_tono: 1.35
vida: 150
velocidad: 7.4
vision: 14
dano: 18
efecto: Llaverazo que te tira 3 m para atrás; si llega a la chapa, le baja 50 al avance de la reja
efecto_duracion: 1.2
probabilidad: 0.5
da:
  - "llave suelta: +10 al avance de la reja (máximo 5 por partida)"
  - 25 s de reja libre mientras hace el recuento
quita:
  - 18 de vida por llaverazo
  - 50 puntos del avance de la reja cada vez que la cierra
como_se_vence: Distráela con cualquier ruido más fuerte que tú, abre la reja mientras recoge las llaves y pégale 6 aturdidas para que se siente a contarlas
frases:
  - ¿Quién anda ahí? ¿Quién anda ahí? ¿QUIÉN ANDA AHÍ?
  - Esta no es. Esta tampoco. Esta menos.
  - "Es hasta las 9:99 y ya son las 9:89"
  - Escuché una zapatilla. La izquierda.
  - ¿Eso fue un hielo? Eso fue un hielo.
  - Voy voy voy voy voy
  - Yo no corro, yo reviso rápido
  - Nadie entra, nadie sale, nadie respira
  - Me tomé nueve cafés y el décimo viene en camino
  - ¿Trajeron hielo? Da lo mismo, está cerrado
  - Esta reja estaba pensando en abrirse, la conozco
  - Cuarenta llaves y ninguna con etiqueta, ctm
frases_ataque:
  - ¡TE VI TE VI TE VI!
  - ¡LLAVERAZO!
  - "¡Cierro la reja 9:89!"
  - ¡Se cerró, se cerró, se cerró!
frases_derrota:
  - Treinta y ocho, treinta y nueve... ya, me perdí
  - Se me cayeron TODAS
  - Cinco minutos. Pero cinco minutos de los míos.
---

# La Hartmann — la que cierra la reja antes de la hora

## Quién es
Nadie la contrató, nadie sabe de dónde salió y nadie se ha atrevido a preguntarle. Una noche apareció al lado de la reja con cuarenta llaves y la convicción de que ya era tarde. Siempre es tarde. Su reloj marca 9:89 y no hay cómo discutirle.
Es la jefa rápida: puro nervio, puro pique corto, puro "voy voy voy". No te gana por fuerza, te gana porque la abriste al 90 % y ella llegó primero a la chapa.
Es un monstruo inventado para el juego. No se parece a nadie y no se llama así por nadie.

## Cómo se ve
- Monito flaco y altísimo (2.1 m), patas de zancudo con zapatillas blancas gigantes, brazos que le llegan a las rodillas.
- Pelaje verde agua, corto y parado, como si la hubieran enchufado.
- El moño es una baliza roja que gira. Tiñe de rojo todo a 6 m: es lo primero que ves venir por la muralla.
- Un ojo te mira a ti y el otro mira la chapa. Pestañea por turnos.
- El llavero es del porte de una pelota y suena chin-chin-chin. El ritmo sube con su velocidad: 2 golpes por segundo patrullando, 7 por segundo corriendo. Se escucha a 30 m.
- Tiembla siempre: 0.03 m de vibración en el modelo, 0.08 m cuando está por salir corriendo.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Patrulla | parte la pelea o se aburrió | da vueltas a la reja en un radio de 12 m, cambia de sentido cada 3–5 s y prueba una llave al pasar por la chapa | 3.0 | escucha o ve algo |
| Alerta | ruido dentro de su oído, o jugador en el cono de vista | se queda tiesa 0.6 s, la baliza gira al doble y apunta la cabeza al ruido más fuerte | 0 | pasan 0.6 s |
| Pique | termina la Alerta | corre derecho al último punto donde te oyó o te vio; corrige rumbo cada 0.5 s solo si te está viendo | 7.4 | pasan 4 s, llega al punto o ataca |
| Llaverazo | jugador a 1.8 m o menos | amaga 0.35 s y pega un giro completo con el llavero: 18 de daño, empuja 3 m, aturde 1.2 s | 0 | termina el giro |
| Se le caen las llaves | terminó el Pique o el Llaverazo | se agacha a juntar las llaves; no ve ni ataca, pero sí escucha | 0 | pasan 2.5 s |
| Cierra la reja | el avance de la reja es mayor que 0 y lleva 3 s sin oír ni ver a nadie | camina a la chapa y tranca 3 s; si termina, el avance baja 50 (nunca de 0) | 4.5 | termina, la aturden o suena algo más fuerte |
| Recuento | su vida llega a 0 | se sienta a contar llaves en voz alta. Si alguien corre o usa un poder a menos de 8 m, pierde la cuenta y parte de nuevo: +8 s (máximo 2 veces) | 0 | pasan 25 s; vuelve con 75 de vida y Pique a 7.8 |
| Se aburre | 8 s sin ruido ni vista | dice una frase, prueba tres llaves y vuelve a Patrulla | 3.0 | altiro |

**Qué escucha.** Se queda siempre con el ruido más fuerte según su distancia (radio − distancia; el mayor gana).

| Ruido | Radio |
|---|---|
| caminar | 5 m |
| correr | 18 m |
| usar un poder | 35 m (Stealth Puke y Contacto: 0) |
| forcejear la chapa | 14 m, un pulso cada 2 s |
| ladrido del quiltro | 30 m |
| Celular Hackeado vibrando | 18 m |
| grito del celular | 30 m |
| ítem lanzado que cae | 22 m |
| parlante de la farmacia | 40 m |
| cualquier otro ruido | el radio que diga su ficha |

**Números para programar**
- `efecto_id: cerrar_reja` · `reja_baja: 50` · `cerrar_canal: 3` · `cerrar_rango: 2`
- `cono_vista: 90` grados, `vision: 14` m
- `pique_duracion: 4` · `pique_pausa: 2.5`. Contra un jugador que corre a 6.4 recorta 4 m por pique: si partió a más de 6 m, no te alcanza.
- Cada aturdida, empujón o tackle le baja 25 de vida (una chancla cuenta como aturdida, máximo una vez cada 6 s); un ítem lanzado que no aturde, 10.
- Con cada golpe de 25 bota una `llave_suelta` (máximo 5 por partida, duran 20 s en el suelo).
- Control (aturdir, botar, encantar, señuelo): si la ficha del poder trae número para jefas, vale ese. Si no, dura la mitad, máximo 4 s. Después queda 5 s inmune a todo control.
- No se aleja más de 45 m de la reja. Si oye un ruido de 40 m o más, sale hasta 120 m de la reja, revisa y vuelve.
- Sale ella o sale la Rena: un solo sorteo al armar la partida, 50 y 50. Nunca las dos.

## Cómo zafar
1. Cuenta hasta cuatro. El pique dura 4 s y después se le caen las llaves: ahí tienes 2.5 s para cambiar de escondite, caminando.
2. Caminar suena a 5 m, correr a 18. El que corre al lado de la reja está avisándole.
3. Uno hace ruido lejos y el resto abre. Una botella, el quiltro, el Celular Hackeado: todo sirve.
4. No dejes la chapa sola con avance puesto. Con uno que haga ruido cada 3 s ya no alcanza a trancarla.
5. Si la sentaron a contar, corre al lado de ella: pierde la cuenta y son 8 s más de reja libre. Resulta dos veces. A la tercera ya se sabe el truco.

## Qué te da o te quita
- **Te da:** llaves sueltas (+10 al avance cada una) y los 25 s del recuento, que es la mejor ventana para entrar.
- **Te quita:** 18 de vida por llaverazo y 50 puntos de avance cuando cierra.

## Guiños
- "Cierro la reja 9:89" es de Lillo (julio de 2026). Alguien preguntó hasta qué hora, Abdo dijo 9:50, Tala dijo que hasta las 9:99 y Lillo cerró la discusión. La Hartmann se lo tomó en serio.
- El reloj de la reja marca 9:89 toda la partida y salta a 9:99 cuando alguien logra entrar.
- Pregunta por el hielo porque en este grupo siempre falta alguien que vaya a comprar hielo.
- Cuando gana, la pantalla final dice "Es hasta las 9:50 sorry".
