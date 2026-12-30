---
id: anfitrion_after
nombre: "El Dueño del After"
apodos:
  - "Don Posavasos"
  - "El Anfitrión"
tipo: npc
clase: ambiente
titulo: "pasen, pero no se apoyen en la pared"
donde:
  - "una casa distinta cada noche"
hora: "desde el minuto 1"
color_pelaje: "#5E8C9A"
color_secundario: "#FFD166"
accesorio: "delantal sobre la camisa, un rollo de papel absorbente en la mano y posavasos asomados en todos los bolsillos"
voz_tono: 1.12
vida: 90
velocidad: 4.4
vision: 12
dano: 0
efecto: "refugio con música, beerpong y baile; mientras más te quedas, más curado y más tarde"
efecto_duracion: 60
probabilidad: 0.65
da:
  - "refugio: ninguna enemiga entra mientras él esté en la puerta"
  - "lucas: el pozo del beerpong"
  - "vida: +20 si te sientas en el sillón con plástico"
  - "poder: queda cargado si ganas el baile"
quita:
  - "tiempo: el reloj corre al doble adentro"
  - "curadera: +6 cada 15 s, aunque no estés tomando"
  - "libertad: si manchas algo, limpias"
como_se_vence: "usar posavasos, sacarse los zapatos y decir que la casa está preciosa"
frases:
  - "Pasen, pasen. Zapatos no."
  - "No se apoyen en la pared, está recién pintada desde marzo"
  - "¿Quién invitó a ese? ¿Yo? Ah, qué lindo"
  - "El baño es arriba. El de abajo es para mirarlo"
  - "Posavasos. PO-SA-VA-SOS."
  - "La mesa era de ping pong hasta hoy"
  - "Bajen la música, pero que siga prendida"
  - "Eso no es un macetero, es una escultura. Ya da lo mismo."
  - "Yo pensaba invitar a seis"
  - "Bailen, pero parejito, que el piso es flotante"
  - "Si preguntan los vecinos, es un taller de lectura"
  - "¿Alguien ha visto mi casa? Digo, mis llaves"
frases_ataque:
  - "¡LA PARED!"
  - "¡Eso es mármol! Bueno, imitación, pero igual"
  - "¡Ya, tú, el trapero!"
frases_derrota:
  - "Quédense, si total ya está"
  - "Bueno. Yo también me apoyo en la pared."
  - "Fue una linda reunión de seis. Éramos cuarenta."
---
# El Dueño del After — pasen, pero no se apoyen en la pared

## Quién es
Dijo "vénganse un rato" y llegaron cuarenta. Desde entonces recorre su propia casa con papel absorbente, deslizando posavasos debajo de los vasos sin que nadie se dé cuenta. Sufre toda la noche y es el que mejor lo pasa.
Nadie sabe cómo se llama. Todos le dicen "dueño de casa", y él ya contesta.

## Cómo se ve
Monito azulado, delgado y rápido, con delantal arriba de la camisa planchada. Atrás de él, una casa con todas las luces prendidas, humo de parrilla, una mesa de ping pong llena de vasos y un sillón todavía con el plástico. Donde alguien se apoya en la pared, queda una mancha con forma de monito.

## Qué hace
1. **En la puerta** (inicial): saluda a cada uno y mira los zapatos. Con música y luces, la casa se nota desde 80 m.
2. **Te hace pasar**: adentro no entra ninguna enemiga. El reloj corre al doble y cada 15 s sube 6 de curadera, aunque andes con un vaso de agua.
3. **Ronda de posavasos**: pasa por cada vaso apoyado cada 10 s. Si te deja un posavasos a ti, lo puedes llevar: tirado como frisbee distrae 4 s.
4. **Beerpong**: el grupo contra los de la casa, por el pozo. Le pega más el que está medio curado que el sobrio y que el muy curado.
5. **Baile**: seguir el ritmo en la alfombra. Si ganas, sales con el poder cargado. Si pierdes, sales igual, pero con una lámpara de sombrero.
6. **Se apoyan en la pared**: aparece en 2 s estés donde estés y te pasa el trapero. Son 5 s limpiando.
7. **Se rinde**: con 5 manchas suelta el papel absorbente, pone su canción y ya no hay reglas. El refugio dura 30 s más y después amanece.

**Números para programar**
- `efecto_id: after_casa` · `minijuegos: beerpong, baile` · `reloj_mult: 2` · `curadera_cada: 15` · `curadera: 6` · `sillon_vida: 20` · `limpiar: 5` · `manchas_max: 5` · `refugio_max: 60`
- La casa se elige al azar entre las del mapa sin dueño del grupo. Nunca es la de un amigo.

## Cómo zafar
- Un posavasos en la mano te hace invisible para él.
- Si persiguen al grupo, tocar el timbre y decir "qué linda la casa" abre la puerta altiro.
- Salgan antes de la segunda canción. A la tercera ya son las seis.

## Qué te da o te quita
El único lugar tibio de la noche. Descansas, ganas plata y te ríes, y cuando miras el reloj se te fue media partida.

## Guiños
- "Un rato" en el grupo dura hasta que alguien pregunta quién cierra la reja.
- Con Valde adentro la parrilla se prende sola y hay choripán para todos: +10 de vida.
- La casa y el dueño son inventados.
