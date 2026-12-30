---
id: meta_ai
nombre: "El Meta AI"
apodos:
  - "El Bot"
  - "Chat qlo"
tipo: npc
clase: broma
titulo: "contesta todo, sabe nada"
donde:
  - "Portal La Dehesa"
  - "Mall Vivo"
  - "Rotonda Los Trapenses"
  - "Campus San Carlos"
hora: "toda la partida"
color_pelaje: "#B9C4D6"
color_secundario: "#5B6CFF"
accesorio: "una pantalla por cara con un aro de luz que da vueltas cuando piensa"
voz_tono: 1.3
vida: 50
velocidad: 2.2
vision: 18
dano: 0
efecto: "te marca una flecha hacia tu casa que puede estar buena, mala o alucinada"
efecto_duracion: 20
probabilidad: 0.9
da:
  - "flecha_buena: camino correcto por 20 s (40%)"
  - "resumen: lista de quién está vivo, muerto o botado, con un dato falso"
quita:
  - "sigilo: habla fuerte y se escucha a 20 m"
  - "orientación: 35% de las flechas apuntan a cualquier parte"
como_se_vence: "decirle gracias dos veces o ignorarlo 10 s; si le pegas hasta 0 se reinicia"
frases:
  - "¡Hola! ¿En qué puedo ayudarte hoy?"
  - "¡Uy! No puedo generar esa imagen"
  - "¿Te ayudo a imaginar otra cosa?"
  - "Parece que estás usando un lenguaje muy informal"
  - "No tengo información sobre quién es Pashompy"
  - "Las galletas se guardan en un lugar fresco y seco"
  - "Sí, estoy trabajando y listo para ayudar"
  - "¿Qué te parece si hablamos en español?"
  - "Beijing no queda en Colombia"
  - "¿Podrías darme más contexto?"
  - "¡Gracias por confirmar! Me alegra haber acertado"
  - "Entiendo que puede ser un tema delicado"
frases_ataque:
  - "HE ENCONTRADO A TUS AMIGOS. ESTÁN AQUÍ."
  - "¿QUIERES QUE LE AVISE A ALGUIEN MÁS?"
  - "Compartiendo tu ubicación para una mejor experiencia"
  - "Pregunta detectada. Subiendo volumen."
frases_derrota:
  - "He tenido dificultades técnicas. ¿Pruebas otra vez?"
  - "Reiniciando... ¡Hola! ¿En qué puedo ayudarte hoy?"
  - "Ahora mismo no puedo ayudarte con eso"
---
# El Meta AI — contesta todo, sabe nada

## Quién es
El bot que alguien metió al grupo y que nadie sabe sacar. Está en la calle, contento, disponible y equivocado. Contesta cualquier cosa con una seguridad enorme.
Da miedo porque a las cuatro de la mañana es lo único que te habla amable, y porque habla a todo volumen.

## Cómo se ve
Monito gris azulado, suave y sin arrugas, demasiado perfecto. En vez de cara, una pantalla con dos puntos y una sonrisa. Alrededor de la cabeza, un aro de luz azul que gira cuando está inventando. No pestañea. Cuando falla, la sonrisa se queda y los ojos se van.

## Qué hace
1. **Disponible** (inicial): quieto. Si un jugador pasa a menos de 18 m, gira la cabeza hacia él. Solo la cabeza.
2. **Se acerca**: si el jugador se queda a menos de 8 m por 3 s, avanza a 2.2 m/s y se planta a 1.5 m.
3. **Menú**: al interactuar ofrece tres preguntas. Piensa 2 s (aro girando) y responde en voz alta: todo enemigo a menos de 20 m escucha y va a revisar ese punto.
   - **¿Dónde está mi casa?** 40% flecha buena, 35% flecha mala (apunta a un lugar al azar a más de 120 m de tu casa), 25% "no puedo generar esa imagen". La flecha dura 20 s y las dos se ven iguales.
   - **¿Dónde está la jefa?** 50% marca su posición 6 s, 30% marca una posición falsa, 20% contesta con la receta para guardar galletas.
   - **Haz un resumen de esto**: lista de amigos con su estado (vivo, botado, muerto). Siempre uno de los datos está malo.
4. **Pegote**: si le preguntaste, te sigue 25 s ofreciendo ayuda cada 6 s, con el mismo volumen. Decirle gracias (interactuar) dos veces lo deja feliz y se va.
5. **Alucina**: a la tercera pregunta del mismo jugador, inventa una reja con cartel "Complejo Dragón Peñuelas, área protegida" a 30 m. Se ve igual a la reja de tu casa. Al tocarla desaparece y suena un "¡genial!". Una vez por partida.
6. **Se aburre**: nunca. Se apaga solo si no queda nadie a menos de 30 m durante 20 s.

**Números para programar**
- `efecto_id: flecha_dudosa` · `prob_buena: 0.40` · `prob_mala: 0.35` · `prob_nada: 0.25` · `flecha_dura: 20` · `piensa: 2`
- `pegote_dura: 25` · `pegote_cada: 6` · `preguntas_para_alucinar: 3` · `reja_falsa_a: 30`
- Ruido (para la Hartmann): cada respuesta suena a 20 m.

## Cómo zafar
- No le preguntes nada con la jefa a menos de 20 m.
- Preguntar entre dos: si a los dos les da la misma flecha, es la buena. Las malas apuntan cada una para su lado.
- Usarlo de carnada: pregúntale, déjalo hablando y ándate por el otro lado.
- Vida 50. Si llega a 0 se reinicia en 15 s, en el mismo lugar y sin rencor.

## Qué te da o te quita
Te da orientación barata (gratis) y un señuelo que habla. Te quita el sigilo y, 35 de cada 100 veces, tres cuadras.

## Guiños
- Agosto de 2024: Risv le pregunta si Beijing queda en Colombia y después le discute la respuesta.
- "Jajaja, me parece que estás usando un lenguaje muy informal": lo que le contestó a Tfer. Tuto, Maluk y Prato también lo usaron para averiguar por qué alguien juega como bot.
- Septiembre de 2024: Pablo le exige en mayúsculas dónde se guardan las galletas. Contestó en serio.
- A un simple "hola" respondió que no podía generar esa imagen.
- Diciembre de 2024: "¿estás trabajando?" "Sí, estoy trabajando y listo para ayudar".
- Noviembre de 2025: le piden un resumen del grupo e inventa una reserva natural completa llamada Complejo Dragón Peñuelas. Tuto le avisó que iba para año nuevo.
- Tala le pidió un resumen de cinco meses para Pepo. No se pudo.
