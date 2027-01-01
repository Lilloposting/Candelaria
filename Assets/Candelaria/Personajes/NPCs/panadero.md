---
id: panadero
nombre: "El Panadero de las Cinco"
apodos:
  - "El de las Marraquetas"
  - "Don Miga"
tipo: npc
clase: tienda
titulo: "la primera marraqueta es mía, la segunda también"
donde:
  - "cualquier calle"
hora: "solo en la quest de la Vieja del Pepo"
color_pelaje: "#E8C79A"
color_secundario: "#F6F1E7"
accesorio: "delantal blanco con harina hasta las cejas, gorro de papel y un saco de marraquetas al hombro"
voz_tono: 0.84
vida: 110
velocidad: 2.4
vision: 10
dano: 0
efecto: "marraquetas calientitas: duran tibias 75 s"
efecto_duracion: 75
probabilidad: 0.0
da:
  - "marraquetas: por 1 luca, o gratis si le ayudas con el saco"
  - "harina: te quedas blanco hasta el codo, gratis"
quita:
  - "lucas: 1 por las marraquetas"
  - "tiempo: 3 s cargando el saco"
como_se_vence: "no se vence: se le compra o se le ayuda con el saco"
frases:
  - "¡Marraquetas calientes! La primera es mía"
  - "Yo me levanto a la hora que ustedes se acuestan"
  - "Esta salió con cachito. Es de las buenas"
  - "Sin harina no hay pan. Sin pan no hay desayuno. Sin desayuno, reto"
  - "¿De molde? Aquí no se dice esa palabra"
  - "Cuatro marraquetas son ocho pancitos. Matemática de panadero"
  - "Huele, huele. Gratis. Lo que se cobra es comer"
  - "Llévelas tapaditas, que el frío las mata"
  - "Yo no duermo. Fermento"
  - "Usted tiene cara de hallulla"
frases_ataque:
  - "¡Oiga! ¡El pan no tiene la culpa!"
  - "¡Con la harina no se juega!"
  - "¡Me va a desinflar la masa!"
frases_derrota:
  - "Ya, llévese una. Pero tapadita."
  - "Me voy a hornear. Hornear calma."
---
# El Panadero de las Cinco — la primera marraqueta es mía, la segunda también

## Quién es
Un panadero inventado que se levanta a la hora en que el grupo se va a acostar. Anda con el saco de marraquetas al hombro repartiendo a las casas antes de que amanezca. No le importa de dónde vienen ni cómo vienen: le importa que el pan llegue tibio.
Solo aparece en la quest de la Vieja del Pepo (*Son las cuatro de la mañana*), cuando ella pide pan para el desayuno.

## Cómo se ve
Monito color masa cruda, enharinado entero, con delantal blanco y gorro de papel. Lleva un saco de tela lleno de marraquetas que deja una estela de olor. Camina inclinado para un lado por el peso del saco y cada tanto se sacude la harina, que hace una nubecita.

## Qué hace
1. **Repartiendo** (inicial): parado en una esquina con el saco, grita "¡marraquetas calientes!" cada tanto.
2. **Te ve (10 m)**: te ofrece. Dos maneras: pagarle 1 luca, o ayudarle a cargar el saco 3 s (mantener E) y te regala unas.
3. **Te las pasa**: quedan calientitas 75 s. Si llegan tibias donde la Vieja, el desayuno sale mejor.
4. **Se aburre**: cuando ya repartió, sigue su ruta y se va.
5. **Lo empujan**: no pelea; reclama por el pan y se sacude la harina.

**Números para programar**
- `precio: 1` · `cargar_saco: 3` · `tibias: 75` · Lo pone la quest `vieja` (ModuloQuests), nunca el director.

## Cómo zafar
- No hay nada de qué zafar: es el único de la noche que te da algo calientito sin pedirte nada raro.

## Qué te da o te quita
Una luca por pan tibio, o tres segundos de espalda por pan gratis. Y harina en la ropa.

## Guiños
- Es inventado. El chiste es el horario: él empieza su día cuando el grupo termina la noche.
