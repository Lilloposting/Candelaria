---
id: micrero
nombre: "El Micrero"
apodos:
  - "La Última Micro"
  - "Parada Técnica"
tipo: npc
clase: transporte
titulo: "una paradita en la farmacia y seguimos"
donde:
  - "Av. Las Condes"
  - "Av. La Dehesa"
  - "Farmacia"
  - "Camino El Huinganal"
hora: "una vez, entre el minuto 3 y el 7"
color_pelaje: "#D9D2C5"
color_secundario: "#D32F2F"
accesorio: "camisa abierta, palanca de cambios con una calavera transparente y un ramo de flores plásticas"
voz_tono: 0.78
vida: 180
velocidad: 10
vision: 25
dano: 12
efecto: "te lleva por 1 luca, pero para en la farmacia; si te quedas dormido, amaneces en el Huinganal"
efecto_duracion: 45
probabilidad: 0.6
da:
  - "viaje: hasta 10 personas por 1 luca cada una"
  - "asiento: aguante se recupera al doble mientras vas sentado"
quita:
  - "tiempo: 15 s de parada en la farmacia"
  - "ubicación: el que se duerme aparece en la banca del Huinganal"
como_se_vence: "hacerla parar con la mano arriba y tocar el timbre a tiempo"
frases:
  - "Súbale, súbale, que me voy"
  - "Al fondo hay lugar"
  - "Una paradita en la farmacia y seguimos"
  - "Es un perfume, es para la shorty"
  - "¿Huele bien este o el otro?"
  - "Afírmense"
  - "El timbre está malo, griten"
  - "Gracias, chofer, se dice"
  - "Esta es la última. La última última."
  - "¿Alguien va hasta el Huinganal? ¿No? Vamos igual"
  - "La carrocería es firme, los pasajeros no tanto"
frases_ataque:
  - "¡Córrase, peludo!"
  - "¡Yo tengo horario!"
  - "¡Ya pasé! ¡Haberse parado antes!"
frases_derrota:
  - "Hasta aquí llega el recorrido"
  - "Se me fue la shorty..."
  - "Quedamos en pana, todos abajo"
---
# El Micrero — una paradita en la farmacia y seguimos

## Quién es
Pasa una sola vez en la noche, la micro va medio vacía y él va enamorado. Te lleva por una luca, pero antes tiene que comprar un perfume. No es negociable.
Los de los últimos asientos van todos durmiendo. Llevan rato durmiendo. No les preguntes en qué parada se bajan.

## Cómo se ve
Monito crema de bigote, camisa abierta, antebrazo gigante. La micro es blanca y roja, con luz de tubo que tirita y flores plásticas en el espejo. Atrás van cuatro monitos grises con capucha que nunca muestran la cara y se mecen todos al mismo tiempo.

## Qué hace
1. **Recorrido** (inicial): aparece una vez, entre el minuto 3 y el 7, por Av. Las Condes. Pasa a 10 m/s por Av. La Dehesa, para en la farmacia y termina en el Huinganal. El motor se escucha a 50 m.
2. **La hacen parar**: hay que estar a menos de 4 m de la calle con la mano arriba (mantener interactuar 1 s) cuando está a menos de 25 m. Para 5 s. Si nadie levanta la mano, sigue de largo. Si estás parado en mitad de la calle, 12 de daño y te vas para la cuneta.
3. **Arriba**: 1 luca por persona. Las enemigas comunes no suben. Una jefa la puede correr, no abordar.
4. **Parada técnica**: 15 s detenida en la farmacia mientras elige un perfume. Es el momento de curarse la peste. También es el momento en que alcanzan a la micro.
   - Si un jugador le ayuda a elegir (interactuar con él, 3 s), la parada baja a 7 s.
5. **Timbre**: para bajarse hay que tocarlo a menos de 60 m del lugar. 70% funciona. Si no, hay que gritar (usar un poder o una frase) y frena altiro, con ruido de 20 m.
6. **Te quedas dormido**: después de 25 s sentado sin moverte, la pantalla se va cerrando. Moverse la abre. Si se cierra entera (5 s), despiertas en la banca del Huinganal, con vida +20 y sin saber cómo llegaste.
7. **Final**: en el Huinganal todos abajo. Los cuatro de atrás no se bajan.

**Números para programar**
- `efecto_id: viaje_micro` · `precio: 1` · `cupos: 10` · `para: 5` · `farmacia: 15` · `farmacia_ayuda: 7` · `prob_timbre: 0.70` · `timbre_rango: 60`
- `sueno_desde: 25` · `sueno_cierra: 5` · `sueno_vida: 20` · `atropello_dano: 12` · `una_vez_por_partida: 1`
- En el control de los pacos se detiene 10 s, igual que el Uber.

## Cómo zafar
- Escucha el motor y ponte en la vereda antes de levantar la mano.
- Si vas a la Rotonda o a Pedro Lira, bájate en la farmacia y camina: el Huinganal queda para el otro lado.
- Uno del grupo tiene que ir despierto. Que no sea el más curado.

## Qué te da o te quita
Te da el viaje más barato y la única parada justo en la farmacia. Te quita 15 s y, si te duermes, la noche entera de un tirón.

## Guiños
- "Valde lore: el micrero me pidió parar en la farmacia pa comprarle un perfume a la shorty", abril de 2026. La ficha entera cabe en ese mensaje. Si Valde está arriba, elige el perfume altiro y la parada dura 4 s.
- "¡Corriendo a la casa! La micro va muy lento", Tuto, mayo de 2025. Por eso va a 10 m/s y no a 13 como el Uber.
