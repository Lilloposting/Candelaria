---
id: acomodador
nombre: "El Acomodador"
apodos:
  - "Dele Dele Dele"
  - "Esto es del Local"
tipo: npc
clase: ambiente
titulo: "te ayuda a estacionar, aunque andes a pie"
donde:
  - "Portal La Dehesa"
  - "Zoco"
  - "Streat Burger"
  - "Candelaria"
hora: "toda la partida"
color_pelaje: "#C9A66B"
color_secundario: "#E4312B"
accesorio: "paño rojo, jockey y un pito colgado al cuello"
voz_tono: 1.05
vida: 90
velocidad: 4.2
vision: 15
dano: 0
efecto: "te guía con el paño: si le haces caso avanzas seguro, si no, toca el pito"
efecto_duracion: 10
probabilidad: 0.7
da:
  - "cuidado: por 2 lucas te vigila la espalda 40 s y avisa con el pito"
  - "lugar: escondite entre dos autos, hasta 15 s"
quita:
  - "lucas: 2 por cuidarte algo que no tienes"
  - "sigilo: pitazos de 25 m si no pagas"
como_se_vence: "pagarle 2 lucas, o contestarle con labia que esa calle es pública"
frases:
  - "Dele, dele, dele, dele... ahí no más"
  - "¿Se lo cuido?"
  - "¿Dónde dejó el auto? ¿Anda a pie? Se lo cuido igual"
  - "Este lugar es del local"
  - "¿Qué local? El local"
  - "Quiébrelo todo, todo, todo"
  - "Su voluntad no más, jefe. Dos lucas."
  - "Quedó impecable, joven"
  - "Está todo vacío, así que apriétese bien ahí"
  - "Aquí no pasa nada. Bueno, a veces."
  - "Atrás suyo hay algo. Dele, dele."
frases_ataque:
  - "¡PIIIIIIT!"
  - "¡Ese no pagó!"
  - "¡Dele para atrás, para atrás, PARA ATRÁS!"
frases_derrota:
  - "Ya, si la calle es de todos"
  - "Se me trancó el pito"
  - "Su voluntad, entonces..."
---
# El Acomodador — te ayuda a estacionar, aunque andes a pie

## Quién es
Mueve el paño rojo como si te fuera la vida en ello. No importa que no tengas auto: te estaciona igual. Dice que el lugar es del local. No hay local.
Está solo en un estacionamiento gigante y vacío, haciéndole señas a algo que todavía no ves. Ahí se te pasa la risa.

## Cómo se ve
Monito color caramelo, flaco, con jockey al revés y un paño rojo que flamea sin viento. Los focos del estacionamiento se prenden de a uno por donde camina. Cuando hace "dele, dele", mira siempre por encima de tu hombro.

## Qué hace
1. **Espera** (inicial): parado al medio del estacionamiento, haciendo señas a nadie.
2. **Te vio**: jugador a menos de 15 m. Trota a 4.2 m/s hasta quedar a 3 m y empieza el "dele, dele".
3. **Te estaciona**: 10 s de señas en cuatro direcciones, una cada 2.5 s. Seguirlas (moverte hacia donde apunta) te deja en un espacio entre dos autos: escondite de 15 s donde las enemigas no te ven a más de 3 m.
4. **Cobra**: 2 lucas, 6 s para decidir.
   - **Pagar**: te cuida la espalda 40 s. Si algo se acerca a menos de 20 m por detrás, pitazo corto y flecha en esa dirección.
   - **"La calle es pública"**: 30% más 12% por punto de labia. Si resulta, te deja tranquilo toda la partida.
   - **Irse sin pagar**: te sigue 12 s tocando el pito cada 3 s (ruido de 25 m).
5. **Señas a otra cosa**: si hay una jefa a menos de 30 m, deja de mirarte y empieza a hacerle "dele, dele" a ella. La jefa le hace caso 4 s. Después ya no.
6. **Se aburre**: a los 30 s sin clientes vuelve al medio.

**Números para programar**
- `efecto_id: estacionado` · `senas: 4` · `sena_cada: 2.5` · `escondite: 15` · `escondite_vision: 3` · `precio: 2` · `cuida: 40` · `cuida_radio: 20`
- `prob_base: 0.30` · `prob_por_labia: 0.12` · `pitazo_radio: 25` · `pitazo_cada: 3` · `sigue: 12` · `estaciona_jefa: 4`

## Cómo zafar
- Pagar las 2 lucas es de los mejores negocios del mapa si vas solo.
- Si no vas a pagar, corre: a 4.2 m/s no te sigue, pero el pito te persigue 12 s.
- Los pitazos sirven de carnada: déjale la cuenta a un amigo y ándate por el otro lado. Con cariño.

## Qué te da o te quita
Te da un escondite, un par de ojos en la espalda y 4 s de jefa estacionada. Te quita 2 lucas o el silencio.

## Guiños
- Julio de 2024, Jadre: los que se ponen a cobrar en la calle, "¿están puro weando o no?". Le dijeron que el estacionamiento era del local. "Pero no le creo." Con Jadre, "la calle es pública" resulta siempre.
- Enero de 2024, Valde: los estacionamientos del Vivo son enanos, dos autos grandes quedan de línea a línea. El escondite entre autos es justo de ese ancho.
