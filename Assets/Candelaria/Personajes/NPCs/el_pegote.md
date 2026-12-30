---
id: el_pegote
nombre: "El Pegote"
apodos:
  - "El Cortito"
  - "Y Ahí Fue Cuando"
tipo: npc
clase: ambiente
titulo: "te lo hago cortito"
donde:
  - "Av. La Dehesa"
  - "Copec Trapenses"
  - "Portal La Dehesa"
  - "Paseo Los Trapenses"
hora: "toda la partida"
color_pelaje: "#E0A458"
color_secundario: "#4D7EA8"
accesorio: "vaso vacío que nunca suelta y un dedo índice siempre levantado, porque le falta un detalle"
voz_tono: 1.05
vida: 60
velocidad: 6.2
vision: 14
dano: 0
efecto: "se te pega a conversar: no puedes correr a fondo y te tapa la pantalla con globos"
efecto_duracion: 45
probabilidad: 0.6
da:
  - "compañía: si una enemiga ataca, 30% de las veces le habla a ella y la entretiene 5 s"
  - "dato: en uno de cada cinco cuentos viene la pista de las llaves"
quita:
  - "velocidad: corres 25% más lento con él al lado"
  - "vista: hasta 3 globos de texto encima"
  - "sigilo: su voz se oye a 15 m"
como_se_vence: "ignorarlo 20 s sin mirarlo, presentárselo a otro o cruzarse con Tala"
frases:
  - "Te lo hago cortito"
  - "Pero para entender eso hay que partir en 2014"
  - "Y yo le dije, y él me dijo, y yo le dije"
  - "No, espérate, me salté la parte buena"
  - "¿En qué iba? Ah, desde el principio"
  - "Tú me caes bien porque escuchas"
  - "Esto no se lo he contado a nadie desde la cuadra anterior"
  - "¿Vas apurado? Yo también, caminemos"
  - "Ojo que ahora viene lo importante. Después de esto otro."
  - "Era un martes. No, miércoles. Pongámosle martes"
  - "Tiene tres partes y un epílogo"
  - "Eso me recuerda otra cosa que no tiene nada que ver"
frases_ataque:
  - "¡No corras, que se me corta el hilo!"
  - "¡Me falta el final, wn!"
  - "Ya, la última. La penúltima."
frases_derrota:
  - "Oye, ¿y a ti ya te conté?"
  - "¡Tala! ¡Justo a ti te quería contar algo!"
  - "Bueno, mañana te la termino"
---
# El Pegote — te lo hago cortito

## Quién es
Lo conociste hace cuarenta segundos y ya te contó dos mudanzas. No es malo, no quiere nada y no se va. Dice "cortito" y levanta el dedo, y con ese dedo arriba no hay forma de despedirse.
Nadie ha escuchado un final. Hay una teoría de que no tiene.

## Cómo se ve
Monito amarillo tostado, inclinado hacia ti en 20 grados todo el tiempo, con un vaso vacío que usa de puntero. Camina de lado para no perderte la cara, así que choca con cada poste, le pide disculpas y sigue en la misma palabra. Los globos de texto se le amontonan como torre arriba de la cabeza.

## Qué hace
1. **Busca oreja** (inicial): da vueltas por la vereda ensayando la entrada. A 14 m te ve y levanta el dedo.
2. **Se pega**: te alcanza a 6,2 m/s y se queda a 1 m por hasta 45 s. Suelta un globo cada 2 s, hasta 3 en pantalla. Mientras esté, corres 25% más lento.
3. **Lo miras o le contestas**: se renueva. Cada respuesta le suma 10 s.
4. **Lo ignoras**: 20 s sin apuntarle con la cámara ni hablarle. Se va perdiendo, baja la voz y se queda contándole a un buzón.
5. **Le presentas a otro**: E cerca de un amigo a menos de 3 m, y se le pega a él. Es traición, pero es legal.
6. **Llega Tala**: se quedan los dos hablando al mismo tiempo 30 s, felices, y no vuelve a molestar. A Tala le recarga el poder.
7. **Se topa con una enemiga**: 30% de las veces la confunde con alguien que conoce y le cuenta todo a ella. 5 s de paz.

**Números para programar**
- `efecto_id: pegote` · `distancia: 1` · `dura: 45` · `globo_cada: 2` · `globos_max: 3` · `lento_correr: 0.75` · `ignorar: 20` · `suma_respuesta: 10` · `prob_entretiene: 0.3` · `entretiene: 5` · `tala: 30` · `descanso: 120`
- Con `el_monje` o `chofer_uber` a menos de 4 m hablan todos a la vez y te sueltan.

## Cómo zafar
- Mira para otro lado. Cuesta, porque igual da curiosidad.
- Preséntaselo a alguien. "Él sí que sabe de ese tema" sirve para cualquier tema.
- Úsalo: si viene una mina con mala cara, colócalo al medio.

## Qué te da o te quita
Te quita velocidad y la mitad de la pantalla. A veces, entre medio de tanta cosa, cuenta dónde vio unas llaves botadas. Hay que estar escuchando.

## Guiños
- La medida oficial de este personaje es "habla como Tala". Tala dice que exageran, y lo explicó durante cuarenta minutos.
- Con Palacios al lado pasa algo raro: el Pegote se calla y escucha.
- Es inventado.
