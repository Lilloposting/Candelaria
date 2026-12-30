---
id: segurito
nombre: "El Segurito"
apodos:
  - "Seguridad Ciudadana"
  - "El de la Linterna"
tipo: npc
clase: autoridad
titulo: "nadie cachó si había que parar"
donde:
  - "Av. Camino Los Trapenses"
  - "Av. Pedro Lira"
  - "Plaza del Corral"
hora: "toda la partida"
color_pelaje: "#F2D13C"
color_secundario: "#2B3A67"
accesorio: "linterna de tres colores, radio que solo mete ruido y un taco de papelitos"
voz_tono: 1.1
vida: 90
velocidad: 4.6
vision: 16
dano: 0
efecto: "te pega un papelito en la pantalla que te tapa un tercio de la vista"
efecto_duracion: 8
probabilidad: 0.8
da:
  - "aviso por radio: marca enemigas en 35 m durante 10 s"
  - "aventón: te deja subirte atrás de la camioneta 60 m si obedeciste la seña"
quita:
  - "vista: papelito de 8 s, se acumulan hasta 3"
  - "confianza: cuando hay peligro, arranca primero que tú"
como_se_vence: "hacerle caso a la seña correcta; con vida 0 deja la camioneta prendida y se va a pie"
frases:
  - "¿Todo bien por acá?"
  - "Pare. No, siga. No, pare."
  - "Eso no me corresponde a mí"
  - "Voy a dejar constancia"
  - "Le dejo un papelito"
  - "Central, aquí hay un peludo. Cambio."
  - "¿Usted vive en el sector?"
  - "Le recomiendo tener cuidado"
  - "Se ve sospechoso, pero todos se ven así"
  - "Yo aviso, no intervengo"
  - "¿Escuchó eso? Yo tampoco."
frases_ataque:
  - "¡Le hice una seña, joven!"
  - "¡Papelito!"
  - "¡Era la luz ROJA!"
  - "¡Eso va al informe!"
frases_derrota:
  - "¡Voy a dar aviso! ¡Voy a dar aviso lejos!"
  - "Central, me retiro. Cambio y fuera."
  - "La camioneta es suya. Con cuidado el embrague."
---
# El Segurito — nadie cachó si había que parar

## Quién es
Da vueltas en una camioneta con baliza amarilla y hace señas con una linterna que nadie entiende. Quiere ayudar. No puede. Deja un papelito.
Lo ves llegar y te relajas; después ves que él también se asusta, y ahí sí te da miedo.

## Cómo se ve
Monito amarillo chaleco, redondo, con gorro dos tallas más chico. Camioneta chica con baliza ámbar que se ve a 50 m. La linterna alumbra rojo, verde o los dos a la vez porque está medio mala. Los bolsillos llenos de papelitos.

## Qué hace
1. **Ronda** (inicial): maneja a 4.6 m/s por su calle. Pasa cada 100 s.
2. **Seña**: si un jugador está a menos de 16 m, frena y levanta la linterna 2.5 s. Hay tres señas al azar:
   - **Roja** (40%): hay que quedarse quieto 2 s.
   - **Verde** (40%): hay que seguir moviéndose 2 s.
   - **Roja y verde a la vez** (20%): cualquier cosa está mala, salvo que le hagas una seña de vuelta (interactuar).
3. **Conforme**: si le achuntaste, abre el pickup. Hasta 2 jugadores se suben y avanzan 60 m por su ruta a 9 m/s.
4. **Papelito**: si no, se baja, corre a 4.6 m/s hasta 12 m y te pega un papelito en la pantalla: tapa un tercio de la vista por 8 s. Dice "Le recomendamos cerrar bien sus puertas".
5. **Da aviso**: si aparece una enemiga o una jefa a menos de 15 m suyo, grita, la marca para todos los jugadores en 35 m durante 10 s y arranca al doble de velocidad (9.2 m/s) en la dirección contraria. No defiende a nadie, jamás.
6. **Se aburre**: a los 12 s sin nadie cerca, retoma la ronda.

**Números para programar**
- `efecto_id: papelito` · `papelito_tapa: 0.33` · `papelito_max: 3` · `sena_dura: 2.5` · `sena_cumplir: 2`
- `prob_roja: 0.40` · `prob_verde: 0.40` · `prob_ambas: 0.20` · `aventon_m: 60` · `aventon_cupos: 2`
- `marca_radio: 35` · `marca_dura: 10` · `miedo_radio: 15` · `vel_arranque: 9.2`
- Ruido (para la Hartmann): grito de aviso 25 m, camioneta 12 m.
- Huele la mota a 10 m. No detiene a nadie: se pone nervioso, deja tres papelitos juntos y avisa por radio.

## Cómo zafar
- Mira la linterna, no la mano. La mano hace cualquier cosa.
- Los papelitos se sacan altiro con interactuar mantenido 1.5 s, quieto.
- Úsalo de alarma: si el Segurito acelera de repente, date vuelta y corre para donde va él.

## Qué te da o te quita
Te da enemigas marcadas y, con suerte, 60 m gratis. Te quita la vista por ratos y la ilusión de que alguien está a cargo.

## Guiños
- "Pasó un segurito y dejó unos papeles. Gracias por nada", con pulgar para arriba: Ilabaca, octubre de 2024. Al sacarte el papelito, el botón dice "Gracias por nada".
