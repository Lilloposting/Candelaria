---
id: vago_disco
nombre: "El Vago de la Esquina"
apodos:
  - "El Poeta de la Esquina"
  - "Don Dato"
tipo: npc
clase: ambiente
titulo: "tengo una buena y una historia, la historia es gratis"
donde:
  - "Candelaria"
  - "Callejón de Candelaria"
hora: "toda la partida"
color_pelaje: "#7C8F4E"
color_secundario: "#D98E4A"
accesorio: "abrigo largo con más bolsillos que abrigo, bufanda tejida a rayas y una silla de playa instalada en la esquina"
voz_tono: 0.88
vida: 90
velocidad: 2.6
vision: 11
dano: 0
efecto: "mota a una luca: 60% es buena y 40% es puro orégano"
efecto_duracion: 40
probabilidad: 0.95
da:
  - "mota: volado por 40 s, si es que era mota"
  - "oregano: condimenta la comida, +8 de vida"
  - "dato: a veces te dice para dónde anda la jefa"
quita:
  - "lucas: 1 de la vaca"
  - "tiempo: los cuentos duran, y son buenos"
como_se_vence: "no se vence: se le compra, se le dice que no gracias o se le escucha el cuento entero"
frases:
  - "Joven, tengo una buena. O sea, tengo una."
  - "Huela. No, así no. Con respeto."
  - "Esta es de la cosecha de mi balcón, cuando tenga balcón"
  - "El cuento es gratis, el final se paga"
  - "Yo vi cerrar todas las discos de esta cuadra, menos la que falta"
  - "¿Verde? Verde es. De qué, eso ya es filosofía"
  - "Una luca. Y si me cae bien, una luca"
  - "Le tengo un dato: por ahí no"
  - "Yo no vivo en la esquina, la esquina me visita"
  - "A usted lo conozco. Usted es el que dijo que era la última"
  - "Si sale orégano, busque una pizza y me lo agradece"
  - "Vaya con cuidado, que la noche está con ganas"
frases_ataque:
  - "¡Oiga, la silla no!"
  - "Se acabaron los datos para usted"
  - "¡Orégano le voy a dar, y del seco!"
frases_derrota:
  - "Ya, me pilló. Es orégano. Pero del bueno."
  - "Lléveselo, y mándele saludos al de los condimentos"
---
# El Vago de la Esquina — tengo una buena y una historia, la historia es gratis

## Quién es
Lo primero que ves al salir de Candelaria: una silla de playa, una bufanda a rayas y un señor que te recibe como si fuera el dueño de la cuadra. Le dicen el vago porque lo ha intentado todo menos apurarse.
Vende mota barata que a veces es puro orégano. No es estafa, dice él: es una sorpresa. Es el más tranquilo de toda la noche y el único que siempre se acuerda de tu nombre.

## Cómo se ve
Monito verde oliva con abrigo hasta el suelo. De los bolsillos le salen un termo, un ajedrez de viaje y unas bolsitas verdes todas iguales. Tiene su rincón ordenado: silla, radio chica y una planta en un tarro que resultó ser de plástico. Habla con las manos y las pausas las hace mirando el semáforo.

## Qué hace
1. **Sentado** (inicial): saluda al que pase a menos de 11 m. Si ya hablaste con él, te retoma el cuento donde quedó.
2. **Ofrece**: E para mirar la bolsita. Hay 6 s para elegir: comprar por 1 luca, decir que no gracias o pedir el cuento.
3. **Compra**: 60% buena, 40% orégano. No se sabe hasta que la usas, salvo que esté Pablo, que la cacha altiro de puro oler.
4. **El cuento**: dura 15 s sentado a su lado. Recuperas aguante el doble de rápido y, al final, 50% de que marque a la jefa en el mapa por 20 s.
5. **No gracias**: te desea buena noche. Es literalmente el único que acepta un no.
6. **Lo empujan**: no pelea. Corre la silla dos metros, te baja el saludo y sube el precio a 2 lucas.

**Números para programar**
- `efecto_id: mota_vago` · `precio: 1` · `prob_buena: 0.6` · `oregano_vida: 8` · `volado: 40` · `cuento: 15` · `prob_dato: 0.5`
- *Volado*: ver los números en la ficha de `vende_mota`. La bolsita buena y la mala se ven iguales en la mano.

## Cómo zafar
- No hay de qué zafar. Si estás apurado, "a la vuelta, maestro" y sigues con su bendición.
- Si llevas la bolsita, guárdala lejos de los pacos: la huelen a 10 m, y con el orégano también se confunden.

## Qué te da o te quita
Una luca por una sorpresa verde. Si sale orégano, sobre un completo o una pizza da +8 de vida y queda mejor que antes.

## Guiños
- Pablo reconoce el orégano a tres metros. Es el amigo de los condimentos: ajo, pimienta, sal y orégano.
- Es un personaje inventado, y el chiste nunca es él: es el orégano.
