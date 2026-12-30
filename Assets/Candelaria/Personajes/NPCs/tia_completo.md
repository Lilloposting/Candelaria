---
id: tia_completo
nombre: "La Tía del Completo"
apodos:
  - "La Tía"
  - "Completos de Oro"
tipo: npc
clase: tienda
titulo: "¿quién se hace responsable por el italiano?"
donde:
  - "Candelaria"
  - "Portal La Dehesa"
  - "Plaza San Enrique"
hora: "toda la partida"
color_pelaje: "#E98B5B"
color_secundario: "#6DBE45"
accesorio: "delantal con mayo, pinza larga y un cartel de precios que cambia solo"
voz_tono: 0.95
vida: 130
velocidad: 1.5
vision: 9
dano: 10
efecto: "completo: vida +30 en 6 s y -12 de curadera, pero chorreas mayo y dejas huella"
efecto_duracion: 10
probabilidad: 0.95
da:
  - "completo: vida +30 y curadera -12"
  - "italiano: vida +35 y aguante +20"
  - "vienesa_sola: 1 luca, comida para hacerse amigo del quiltro"
  - "yapa: papas chicas gratis si contestas bien la pregunta"
quita:
  - "lucas: entre 3 y 12, según el precio del momento"
  - "sigilo: huella de mayo de 10 s, el quiltro te huele desde 30 m"
como_se_vence: "contestar bien, pagar y que alguien se haga cargo del italiano que sobra"
frases:
  - "¿Con todo, mi amor?"
  - "¿Quién se hace responsable por este italiano?"
  - "Sobra uno. Siempre sobra uno."
  - "Hoy están a doce. Subió la palta."
  - "Hoy están a tres. No pregunte."
  - "¿El completo es un taco o es una hamburguesa?"
  - "Piénselo bien, mijito"
  - "Se me colapsó el carro"
  - "Ese ya lo pagó el otro. ¿No? Ah."
  - "Cómaselo con las dos manos"
  - "Está calentito, cuidado la mayo"
  - "Uno para cada uno, no se empujen"
frases_ataque:
  - "¡La pinza, la pinza!"
  - "¡Nadie se va sin pagar el italiano!"
  - "¿HAMBURGUESA me dijo?"
  - "¡Le voy a poner puro chucrut!"
frases_derrota:
  - "Ya, lléveselo. Pero no le cuente a los otros."
  - "Se me quemó la vienesa por su culpa"
  - "Me lo como yo entonces"
---
# La Tía del Completo — ¿quién se hace responsable por el italiano?

## Quién es
El corazón del bajón. Te trata mejor que nadie y te cobra lo que se le ocurre. Su carro echa vapor en mitad de una calle vacía y es lo más bonito que has visto en la noche.
Da miedo una sola cosa: que sobre un italiano y nadie lo pague. Ahí se le apaga la cara.

## Cómo se ve
Monita color vienesa, redonda y grande, con delantal manchado de verde, blanco y rojo. Carro con ampolleta amarilla, vapor que se ve desde 40 m y un cartel de precios con números que giran como reloj. La pinza mide un metro.

## Qué hace
1. **Carro abierto** (inicial): ofrece completos. El precio cambia cada 60 s, al azar entre 3 y 12 lucas (promedio 6). El cartel se ve desde 15 m.
2. **La pregunta**: antes de servir, 40% de las veces pregunta si el completo es un taco o una hamburguesa. Hay 5 s.
   - "Es un completo": la correcta. Yapa: papas chicas (+18).
   - "Taco": lo piensa 3 s, te cobra normal.
   - "Hamburguesa": se ofende. +2 lucas y viene con puro chucrut (+18 en vez de +30).
3. **Sirve**: 4 s por completo. Si hay más de 3 pedidos juntos, 30% de "se me colapsó el carro": 20 s sin atender y te ofrece hamburguesa.
4. **Comer**: 3 s quieto para +30 de vida, que sube en 6 s, y −12 de curadera. Queda mayo en las patas: huella de 10 s. Mientras dura, el quiltro te huele desde 30 m en vez de 18. Con el completo en la mano, te lo quita.
5. **El italiano que sobra**: cada vez que un grupo pide 3 o más, aparece uno extra que nadie pidió. La tía pregunta quién se hace responsable. Hay 15 s para que alguien interactúe y pague 4 lucas.
   - Alguien paga: se lo lleva (vida +35, aguante +20) y la tía lo recuerda: 1 luca menos toda la partida.
   - Nadie paga: **modo pinza**. Persigue a 5.0 m/s por 12 s al que pidió último, 10 de daño por pinzazo cada 1.5 s.
6. **Se aburre**: a los minutos 4 y 8 cierra el carro y lo empuja a otro lugar a 1.5 m/s. Se le puede comprar en el camino.

**Números para programar**
- `efecto_id: completo` · `precio_min: 3` · `precio_max: 12` · `precio_cada: 60` · `prob_pregunta: 0.40` · `servir: 4` · `comer: 3`
- `huella: 10` · `huella_olfato: 30` · `prob_colapso: 0.30` · `colapso: 20` · `italiano_desde: 3` · `italiano_precio: 4` · `italiano_espera: 15`
- `pinza_vel: 5.0` · `pinza_dura: 12` · `pinza_dano: 10` · `pinza_cada: 1.5`

## Cómo zafar
- Mirar el cartel antes de acercarse. A 12 lucas, mejor el Pronto.
- Pedir de a dos: con dos no sobra italiano.
- En modo pinza, un jugador corriendo (6.4 m/s) la deja atrás. A los 12 s se le pasa y te dice mi amor de nuevo.
- La vienesa sola (1 luca) no es para ti: es para el quiltro.

## Qué te da o te quita
Te da la mejor curación por plata cuando está barata. Te quita sigilo y, si te haces el loco con el italiano, 10 por pinzazo.

## Guiños
- Septiembre de 2023: Abdo hace una encuesta sobre si el completo está más cerca de ser taco o hamburguesa. Terminó en teoría del cubo, pizza tostada y Kevin preguntando si un burrito es sushi. Jadre cerró: "si un completo es una hamburguesa, entonces Lillo es una bicicleta". Si Lillo contesta "hamburguesa", le suena un timbre de bicicleta.
- Agosto de 2024, Abdo repartiendo la cuenta: "me falta que alguien se haga responsable por un italiano y un completo". Pepo: "yo soy un italiano".
- Mayo de 2024, Palacios al ver el precio: "¿qué wea, eran completos de oro?". Al final no llegó ninguno, porque se colapsó el local. Todo eso está en la ficha.
- Noviembre de 2023, Abdo: "Lillo me llevó a la Copec y nunca había disfrutado tanto los completos". Si Lillo le compra uno a Abdo, cura el doble.
