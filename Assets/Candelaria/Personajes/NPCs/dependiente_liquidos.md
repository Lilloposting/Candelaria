---
id: dependiente_liquidos
nombre: "El de Líquidos"
apodos:
  - "El Sommelier"
  - "Bolsa Doble"
tipo: npc
clase: ambiente
titulo: "¿con bebida, con hielo o con consejo?"
donde:
  - "Botillería Líquidos"
hora: "toda la partida"
color_pelaje: "#3FA7A3"
color_secundario: "#F2B134"
accesorio: "lápiz en la oreja, pechera con bolsillos y un termo de mate al lado de la caja"
voz_tono: 0.98
vida: 110
velocidad: 1.6
vision: 8
dano: 0
efecto: "vende copete y consejos por la ventanilla; el copete se cobra"
efecto_duracion: 13
probabilidad: 1
da:
  - "chela: +12 de curadera, +10 de vida y 24% más rápido por 13 s"
  - "six_pack: seis chelas para repartir con E"
  - "piscola: +25 de curadera y valentía por 20 s"
  - "tropical_gin: +10 de curadera y +40 de aguante"
  - "promo: ron, bebida y hielo; salen cuatro vasos"
  - "ron: dos tragos de +20 de curadera"
  - "hielo: bolsa que se bota y deja el piso resbaloso"
  - "bebida: aguante +40"
  - "papas: vida +18"
quita:
  - "lucas: entre 1 y 9 de la vaca"
  - "tiempo: 3 s por pedido, más si son varios y nadie se decide"
como_se_vence: "saber lo que quieres antes de llegar a la ventanilla"
frases:
  - "¿Con bebida, con hielo o con consejo?"
  - "La promo trae todo, menos el amigo que la cargue"
  - "¿Cuántos son? Entonces lleve el doble"
  - "Ese combina con papas. Todo combina con papas"
  - "Tengo notas de roble, de vainilla y de vuelto"
  - "Llevan veinte minutos decidiendo. Yo espero, es mi pega"
  - "Hielo queda. Una bolsa. Bueno, media."
  - "El six pack es para compartir, caballero"
  - "Usted ya va bien servido. Le ofrezco un agua"
  - "¿Boleta? Qué elegante"
  - "Bolsa doble, que las de aquí se rompen en la esquina"
  - "La Tropical Gin no la juzgo. La cobro."
frases_ataque:
  - "¡La ventanilla no se empuja!"
  - "¡Esa bolsa no está pagada!"
  - "¡Uno a la vez, que se me enredan los pisquitos!"
frases_derrota:
  - "Vaya nomás, me la paga a la vuelta. Mentira, ahora"
  - "Se me acabó el hielo y la paciencia, en ese orden"
---
# El de Líquidos — ¿con bebida, con hielo o con consejo?

## Quién es
El hombre más sobrio del pueblo atiende la botillería. Ha visto pasar a todos los grupos de amigos de La Dehesa contando monedas en la misma ventanilla, y sabe cuánto les va a durar cada bolsa y en qué esquina se les va a romper.
Recomienda como si fuera un restorán caro. Con la Tropical Gin también.

## Cómo se ve
Monito turquesa detrás de una ventanilla con reja, iluminado por un letrero que parpadea justo en la L. Tiene un lápiz en la oreja que usa para sumar en la palma de la mano y un mate siempre a la mitad. Atrás se ven repisas ordenadas por color, porque por precio le daba pena.

## Qué hace
1. **En la ventanilla** (inicial): espera. El letrero se ve desde 60 m.
2. **Atiende (8 m)**: E abre la carta. Se paga con la vaca y cada pedido demora 3 s.

| Qué | Lucas | Efecto |
|---|---|---|
| Chela | 2 | +12 de curadera, +10 de vida y el empujón de velocidad |
| Six pack | 9 | seis chelas; con E se le pasa una a cada amigo |
| Piscola | 3 | +25 de curadera, valentía por 20 s |
| Tropical Gin | 2 | +10 de curadera, +40 de aguante |
| Ron | 6 | dos tragos de +20 de curadera |
| Promo | 9 | ron, bebida y hielo: salen cuatro vasos de +15 para repartir |
| Bolsa de hielo | 1 | se bota al suelo y resbala el que la pise |
| Bebida | 2 | +40 de aguante |
| Papas | 2 | +18 de vida, se comparten |

3. **El consejo**: al que llega con más de 70 de curadera le ofrece un agua por 1 luca antes que nada (−25 de curadera). Si insiste, le vende igual, pero le pone la bolsa doble.
4. **La bolsa**: si llevas six pack o promo y te botan, 30% de que se rompa y queden dos chelas rodando por el suelo.
5. **Nadie se decide**: si hay 3 o más en la ventanilla sin comprar por 20 s, elige él por ustedes. Siempre es la promo.
6. **Lo empujan**: baja la cortina 15 s y sigue atendiendo por una rendija, un poco más caro.

**Números para programar**
- `efecto_id: botilleria` · `pedido: 3` · `prob_rompe: 0.3` · `cortina: 15` · `recargo_cortina: 1`
- Todo copete pasa por la misma regla de curadera: empujón de velocidad de 24% por 13 s y, sobre 86, te vas de waja.

## Cómo zafar
- Que uno compre y los demás vigilen. La luz del letrero avisa a medio pueblo que están ahí.
- El six pack rinde más que seis chelas sueltas, si el que lo lleva no se cae.
- Alternar un agua no es de gallina: es de llegar a la casa.

## Qué te da o te quita
Velocidad en botella. Cada trago te apura un rato y te cobra después: sobre 78 te tropiezas, sobre 86 te vas de waja. Él te lo advirtió.

## Guiños
- Beals pide Tropical Gin sin mirar la carta. Camilo pregunta si hay piscolas baratas y Pascal contesta "?".
- El dependiente es inventado.
