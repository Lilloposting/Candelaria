---
id: vende_mota
nombre: "El de la Mano"
apodos:
  - "Manito"
  - "El del Saludo"
tipo: npc
clase: tienda
titulo: "salúdame normal, wn, normal"
donde:
  - "Plaza del Corral"
  - "Parque Las Pataguas"
  - "Callejón del Zoco"
  - "Callejón del Portal"
hora: "desde el minuto 1"
color_pelaje: "#4F9D69"
color_secundario: "#E4D9F0"
accesorio: "polerón con el gorro puesto, lentes de sol de noche y una mano enorme lista para saludar"
voz_tono: 1.15
vida: 80
velocidad: 6
vision: 22
dano: 0
efecto: "volado: las enemigas te ven a 35% menos distancia y la comida cura 60% más, pero caminas 8% más lento"
efecto_duracion: 40
probabilidad: 0.7
da:
  - "mota: un puchito verde de caricatura, volado por 40 s"
  - "precio de amigo: 1 luca menos si alguien maneja a Tuto"
quita:
  - "lucas: entre 3 y 5 de la vaca, según lo nervioso que ande"
  - "discreción: los pacos y el segurito huelen la mota a 10 m"
como_se_vence: "darle la mano justo cuando nadie mira; si te apuras, se asusta y arranca"
frases:
  - "Salúdame normal, wn, normal"
  - "No mires. Miraste. No importa. No mires."
  - "¿Quién es ese? Ah, es un poste"
  - "Hagamos como que somos primos"
  - "Hoy la clave es paltita. ¿O era ayer?"
  - "Yo estoy paseando al perro. No tengo perro. Ese es el problema"
  - "La otra mano. La otra. La mía es la otra."
  - "Más lento, que parece que estamos bailando"
  - "¿Escuchaste eso? Era yo"
  - "Tuto, wn, baja la voz, te escuchan en Chicureo"
  - "Ya, uno, dos y me cuentas de tu familia"
  - "Si preguntan, estábamos hablando de plantas. De otras plantas."
frases_ataque:
  - "¡Aborten, aborten la mano!"
  - "¡SEGURITO! Digo, ¡qué linda noche!"
  - "¡No la agites, wn, no la agites!"
frases_derrota:
  - "Me puse nervioso y te saludé de verdad"
  - "Ya, quédatela. Y nunca nos vimos, primo"
  - "Se me cayó. Haz como que se te cayó a ti."
---
# El de la Mano — salúdame normal, wn, normal

## Quién es
El hombre más nervioso del pueblo eligió el oficio que exige más calma. Hacer mano con él es pasarle la plata en un saludo y que la mota vuelva en el mismo apretón. Suena fácil hasta que ves cómo saluda: tres palmadas, dos puños, un giro y se le olvida en qué iba.
Cada noche está en una plaza o un callejón distinto, y siempre está el Tuto al lado, conversando de cualquier otra cosa a todo volumen.

## Cómo se ve
Monito verde con el gorro puesto y lentes oscuros a las cuatro de la mañana, así que choca con los postes y les pide disculpas. La mano derecha es el doble de grande que la otra, de tanto ensayar el saludo. Cuando se asusta se queda quieto con los brazos abiertos, convencido de que parece un árbol.

## Qué hace
1. **Disimula** (inicial): silba, mira el cielo y riega una planta que no existe. Tuto le cuenta algo y él dice "más bajito".
2. **Te cacha (22 m)**: levanta las cejas. Si te acercas corriendo, se pone árbol 5 s; si llegas caminando, estira la mano.
3. **La mano**: hay que darla justo cuando el segurito mira para otro lado. Perfecta: 3 lucas. Más o menos: 5 lucas y un apretón eterno. Mala: se le cae todo y hay que recogerlo haciéndose el tonto.
4. **Precio de amigo**: si alguien maneja a Tuto, 1 luca menos y el saludo es más corto. Si Tuto no viene en el grupo, está ahí webeando y después de la mano se suma como amigo de la máquina. Tuto no vende ni compra: solo conversa.
5. **La Tulita de Tala** (quest, `Docs/QUESTS.md`): si le haces un favor (algo pa la garganta), te hace precio de amigo y te ofrece *otra* mano: la Tulita, "mucho más poderosa, según él". Nunca explica por qué se llama así.
6. **Lo pillan**: si un paco o un segurito se acerca a 10 m, abandona la mano y arranca a 6 m/s. Reaparece en otro punto de la lista a los 60 s.
6. **Se aburre**: después de tres ventas dice que era la última y se va caminando para atrás, por si acaso.

**Volado, los números** (valen también para la mota del vago)
- `efecto_id: volado` · `duracion: 40` · `vision_enemigas: 0.65` · `comida: 1.6` · `velocidad: 0.92` · se te escapan frases y risas cada 6 a 10 s
- *La pálida*: si usas mota con más de 75 de curadera, 7 s casi sin moverte y mirando un punto fijo. Se pasa sola, y antes si un amigo te da agua.
- Pacos y segurito huelen a 10 m al que la lleva o al que anda volado.
- `minijuego: mano` · `precio_min: 3` · `precio_max: 5` · `descuento_tuto: 1`

## Cómo zafar
- Camina, no corras. Correr hacia él es lo mismo que gritarle.
- Que un amigo le haga conversa al segurito mientras tú das la mano.
- No mezcles: con la curadera alta la noche se pone en pausa siete segundos, y las enemigas no.

## Qué te da o te quita
Un rato en que casi no te ven y todo lo que comes sabe a gloria. A cambio vas más lento, te ríes solo y hueles a problema con los pacos.

## Guiños
- El Tuto está ahí porque desbloquea personajes nuevos en todas partes, y este era imposible no desbloquearlo.
- Es inventado, y la mota también: es un puchito verde con humo de dibujo animado.
