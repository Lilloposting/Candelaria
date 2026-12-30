---
id: lomo_de_toro
nombre: "El Lomo de Toro"
apodos:
  - "Lomotoro"
  - "El de los Trapenses"
tipo: npc
clase: broma
titulo: "volvió, y ahora es más grande"
donde:
  - "Av. Camino Los Trapenses"
  - "Rotonda Los Trapenses"
  - "Av. Pedro Lira"
  - "Av. La Dehesa"
hora: "toda la partida"
color_pelaje: "#3A3A40"
color_secundario: "#F6C915"
accesorio: "franjas amarillas pintadas a medias y dos ojos que solo se abren cuando no miras"
voz_tono: 0.7
vida: 160
velocidad: 1.2
vision: 10
dano: 6
efecto: "el que le pasa corriendo por encima se saca la mugre: botado y sin zapatilla"
efecto_duracion: 2
probabilidad: 0.8
da:
  - "impulso: si lo saltas justo, sales a 8.5 m/s por 2 s"
  - "trampa: también bota a la jefa rápida, una vez cada 30 s"
quita:
  - "vida: 6 por caída"
  - "ritmo: 2 s en el suelo y todo lo que llevas en la mano"
como_se_vence: "pasarle caminando por encima, saltarlo justo o pintarlo para que se vea"
frases:
  - "..."
  - "Yo no estaba aquí ayer"
  - "Despacito"
  - "Volví"
  - "Y ahora soy más grande"
  - "Todavía no me pintan"
  - "Mañana inauguran a mi hermano"
  - "Reduzca la velocidad, peludo"
  - "Donde hay un semáforo, pongo dos lomos"
  - "Me instalaron a la hora del taco"
frases_ataque:
  - "¡PAF!"
  - "Te lo dije: despacito"
  - "¿Buscabas la zapatilla?"
frases_derrota:
  - "Ya me vieron..."
  - "Me sacan hoy y vuelvo el jueves"
  - "Me pintaron, qué vergüenza"
---
# El Lomo de Toro — volvió, y ahora es más grande

## Quién es
Un lomo de toro con vida propia, y no hay forma de que lo saquen de los Trapenses. Lo sacan y vuelve. Cada vez un poco más alto y nunca pintado.
De día es un reclamo vecinal. De noche es un bulto negro en mitad de la calle que antes no estaba. Y respira.

## Cómo se ve
Un monito acostado a lo ancho de la calle, 4 m de largo y 35 cm de alto, pelaje color asfalto, dos franjas amarillas a medio pintar. Cuando nadie lo mira abre dos ojos amarillos y se corre unos metros. Si lo alumbras de frente, se hace el lomo de toro.

## Qué hace
1. **Acostado** (inicial): atravesado en su calle, casi invisible. Sin linterna se distingue recién a 6 m; con linterna, a 20 m.
2. **Se corre**: si ningún jugador lo mira, se arrastra a 1.2 m/s hacia la calle por donde va el grupo. Suena un roce bajito a 8 m. Nunca se mueve si lo están mirando.
3. **Zancadilla**: el que le pasa por encima a más de 5 m/s se cae: 6 de daño, 2 s botado y suelta lo que lleva en la mano hasta a 3 m. Caminando no pasa nada.
4. **Salto justo**: saltar cuando estás entre 0.3 y 1.0 m de él te da impulso: 8.5 m/s por 2 s.
5. **Bota a cualquiera**: la Hartmann también se cae (2 s, y se le caen las llaves). La Rena no: le pasa por arriba y se le entierra un taco. El auto de Rive Mods y el Uber dan un salto y pierden 1 s.
6. **Crece**: cada vez que bota a alguien crece 5 cm, hasta 60 cm. Desde los 50 cm hay que saltarlo sí o sí.
7. **Pintado**: mantener interactuar 4 s (con mayo, aceite de oliva o crema sirve) lo deja pintado y visible desde 40 m toda la partida. Se avergüenza y ya no se corre.
8. **Se aburre**: tras 90 s sin botar a nadie, desaparece y vuelve 60 s después en otra calle. A todos les llega "alerta de lomo de toro nuevo".

**Números para programar**
- `efecto_id: zancadilla` · `vel_caida: 5.0` · `botado: 2` · `alto_inicial: 0.35` · `crece: 0.05` · `alto_max: 0.60` · `alto_salto_obligado: 0.50`
- `ve_sin_linterna: 6` · `ve_con_linterna: 20` · `ve_pintado: 40` · `impulso_vel: 8.5` · `impulso_dura: 2` · `pintar: 4`
- Una enemiga botada no se vuelve a caer con él por 30 s. Ruido de la caída: 16 m.

## Cómo zafar
- Camina en las avenidas oscuras o corre por la vereda: solo ocupa la calle.
- El que va primero avisa. Si nadie avisa, el que va segundo se ríe.
- Con la Hartmann atrás, llévala derecho hacia él y salta tú.

## Qué te da o te quita
Te da un impulso o una trampa gratis. Te quita 6 de vida, 2 s y el completo que llevabas en la mano.

## Guiños
- La saga del lomo de toro de los Trapenses va de 2022 a 2025 y nunca se resolvió. Septiembre de 2022: Valde cuenta "paso de cebra, doble lomotoro y semáforo".
- Mayo de 2024, Palacios, como noticia de última hora: "pésimas noticias: volvió el lomo de toro de los Trapenses, y ahora es más grande".
- Junio de 2024, Abdo a las 7 de la mañana: "alerta de lomo de toro nuevo". No lo habían pintado y no se veía. Pablo confirmó que él también lo había probado.
- Marzo de 2024: "¿por qué no lo hacen de noche como todos los otros? O mejor: no los pongan", Abdo. Agosto de 2025, Risv: "chantaron un lomotoro nuevo".
