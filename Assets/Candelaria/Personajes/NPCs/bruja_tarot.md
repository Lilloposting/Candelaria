---
id: bruja_tarot
nombre: La Bruja del Tarot
apodos:
  - Madame Cuarto Rey
  - La Que Ya Sabía
tipo: npc
clase: mina
titulo: todo estaba planeado
donde:
  - Camino El Huinganal
  - Paseo Los Trapenses
  - Rotonda Los Trapenses
hora: desde el minuto 3; cambia de lugar hasta 4 veces
color_pelaje: "#4B2E83"
color_secundario: "#F2C14E"
accesorio: turbante con una estrella torcida, mesita con mantel y tres cartas boca abajo
voz_tono: 0.85
vida: 100
velocidad: 0
vision: 9
dano: 0
efecto: Eliges una de tres cartas y tu poder se cambia por el de otro jugador
efecto_duracion: 60
probabilidad: 0.3
da:
  - el poder de otro jugador, listo para usar
  - "profecía: el lugar exacto de la jefa y la enemiga más cercana por 6 s"
quita:
  - tu poder por 60 s
  - un ítem como pago
como_se_vence: No se pelea con ella; termina la lectura y a los 60 s cada poder vuelve a su dueño
frases:
  - Te estaba esperando. Llegas tarde.
  - Todo estaba planeado
  - No me digas tu nombre. Ya me lo dijo tu amigo.
  - Veo una casa. Veo una reja. No te veo a ti adentro.
  - Esta carta es muy buena. Para el otro.
  - Alguien te va a pedir que le hagas la segunda. Di que no.
  - Mercurio está curado
  - Veo agua, harta agua. Es para que te la tomes.
  - Son tres cartas y ninguna es la que tú quieres
  - IAN lo sabe
  - Veo un helado. Veo el suelo. Lo siento mucho.
  - Pagas con lo que tengas en el bolsillo de la izquierda
frases_ataque:
  - El destino no hace devoluciones
  - Lo tuyo era de él y lo de él era tuyo
  - Salió el Cuarto Rey. Sujétense.
  - ¿Te paras a la mitad? Mala cuea entonces.
frases_derrota:
  - Esto no lo vi venir
  - Se me voló una carta. Era la tuya.
  - Ya estaba escrito que me iban a botar la mesa
---

# La Bruja del Tarot — todo estaba planeado

## Quién es
Tiene una mesa plegable, tres cartas y cero ganas de explicarte nada. Pasas por una esquina y no está. Pasas de nuevo y está, con la vela prendida y tu silla corrida.
No predice el futuro: lo reparte. Te sientas con tu poder y te paras con el de otro, y el otro, a tres cuadras, se queda mirándose las manos en la mitad de una persecución.

## Cómo se ve
- Monita morada redonda, ojos dorados que no pestañean. Turbante demasiado grande con una estrella torcida.
- Mesa plegable de camping con mantel hasta el suelo. Abajo del mantel se ven dos zapatillas que no son de ella.
- Vela que se apaga cuando te acercas a 9 m y se prende cuando te sientas.
- La silla vacía siempre apunta a donde está el jugador más cercano, aunque nadie la vea moverse.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Espera | parte la noche | sentada, quieta. La silla gira hacia el jugador más cercano | 0 | un jugador llega a 9 m, o nadie la ve por 30 s |
| Se cambia de lugar | nadie la tiene en cámara por 30 s, o terminó una lectura | aparece 25 m más adelante en el camino del jugador más adelantado, siempre fuera de cámara. Máximo 4 veces por partida | 0 | altiro |
| Llama | jugador a 9 m | se apaga la vela y dice algo que ya pasó: la última caída, el último ítem o el último muerto | 0 | el jugador se sienta (interactuar) o se aleja a 12 m |
| Lectura | el jugador se sentó | cobra un ítem (el primero del inventario; si no tiene, la lectura es fiada) y pone tres cartas. Hay 6 s para elegir; si no eliges, elige ella | 0 | carta elegida, o el jugador se para |
| Destino | carta elegida | da vuelta la carta, cambia los poderes por 60 s y suelta la profecía | 0 | pasan 3 s |
| Mala cuea | te paraste a la mitad | te deja la nube encima: 20 s tropezándote cada 5 s (0.6 s en el suelo) | 0 | altiro |

**Las cartas** (el orden se revuelve en cada lectura)
| Carta | Probabilidad | Qué hace |
|---|---|---|
| El Espejo | 50 % | cambias tu poder con el jugador vivo más cercano. Los dos lo sienten |
| El Botado | 35 % | te llevas el poder de un jugador botado o muerto, y el tuyo queda guardado. Si no hay ninguno, vale como El Espejo |
| El Cuarto Rey | 15 % | todos los vivos pasan su poder al de la derecha, ordenados por como entraron a la sala. Suena un gong en todo el mapa |

**Números para programar**
- `efecto_id: cambio_poder` · `cambio_duracion: 60` · `elegir_tiempo: 6` · `profecia_duracion: 6`
- El poder que recibes llega con la recarga lista y, cuando vuelve a su dueño, conserva la recarga que le quedaba.
- Si alguno de los dos muere, el poder vuelve altiro a su dueño.
- No se apilan los cambios: si otro se lee y te toca a ti, primero se deshace el cambio anterior.
- La profecía marca en el mapa a la jefa que tocó y a la enemiga más cercana por 6 s, solo al que se sentó. Tiene que gritarlo.
- Con el perfume de la farmacia queda encantada 5 s y se le dan vuelta las tres cartas: las ves antes de elegir.
- Una lectura por jugador por partida, y el Cuarto Rey sale máximo una vez.

## Cómo zafar
1. Si no te sientas, no pasa nada. Aléjate a 12 m y no la mires de vuelta.
2. Si te sentaste, termina. Pararse a la mitad es peor que cualquier carta.
3. Antes de elegir, avisa. Al que esté más cerca le puede cambiar el poder en plena pelea.
4. Con el equipo entero cerca es buen negocio: cambias un poder malo para la reja por uno bueno.

## Qué te da o te quita
- **Te da:** el poder de otro ya cargado y la ubicación de la jefa.
- **Te quita:** el tuyo por 60 s y un ítem.

## Guiños
- El mazo sale del "Cuarto Rey, modo Ian Supremo", las reglas que mandó Beals una noche de febrero de 2025. "Todo estaba planeado" y "IAN lo sabe" son de ahí.
- Si Ian está en la partida, El Cuarto Rey trae su cara y la bruja aplaude y dice "IAN APRUEBA ESTO".
- Si el que se sienta es Prato, la profecía parte siempre con "veo un 1v1 en tu futuro cercano", que es como lo leyó Kevin (marzo de 2024).
- Si Tala se sienta en la silla y le dicen que se corra, dice que no. La lectura igual cuenta.
