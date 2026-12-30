---
id: la_que_jotea
nombre: "La Que Te Jotea"
apodos:
  - "La del Número Falso"
  - "Ojitos"
tipo: npc
clase: mina
titulo: "¿tú eres de aquí o te soñé en la fila del baño?"
donde:
  - "Candelaria"
  - "Uncle Fletch"
  - "Paseo Los Trapenses"
  - "Mall Vivo"
hora: "desde el minuto 1"
color_pelaje: "#F29CB7"
color_secundario: "#6C5CE7"
accesorio: "chaqueta con lentejuelas, un lápiz para anotar números en la mano ajena y tacos en la cartera, porque anda en zapatillas"
voz_tono: 1.2
vida: 70
velocidad: 4.6
vision: 13
dano: 0
efecto: "te ofrece el brazo y piropos malos; si le sigues el juego 6 s te da un premio o te deja sin una luca"
efecto_duracion: 12
probabilidad: 0.55
da:
  - "poder: cargado al tiro, 35% de las veces"
  - "lucas: 3 que encontró en la chaqueta, 25%"
  - "numero_falso: un ítem que suena cuando menos conviene, 25%"
quita:
  - "lucas: 2 de la vaca, 15% de las veces, para un taxi que nunca toma"
  - "foco: caminas 15% más lento mientras te conversa"
como_se_vence: "contestarle con un piropo peor que el de ella; se ríe, te da la razón y se va"
frases:
  - "¿Tienes un mapa? Es que me perdí en esta conversación"
  - "Te vi bajar la escalera. Bueno, te vi caer."
  - "Eres igual a un amigo mío, pero con más suerte"
  - "Oye, ¿te peinaste o te peinó el viento?"
  - "Anota mi número: es el mismo que el tuyo, pero en otro teléfono"
  - "Caminas como si el piso te debiera plata. Me encanta."
  - "¿Me prestas tu chaleco? Es para siempre"
  - "Si fueras completo, serías italiano y con extra palta"
  - "No digas nada. En serio, no digas nada, lo estás haciendo bien"
  - "Tu amigo no está mal. Tú tampoco. Estoy pensando."
  - "Adivina mi signo. No. No. Tampoco."
  - "Te voy a poner en el celular como Vereda"
frases_ataque:
  - "¿Me estás ignorando? ¿A mí? ¿Con esta chaqueta?"
  - "Ah, con él sí te ríes"
  - "Me voy con tu amigo, el que camina derecho"
frases_derrota:
  - "Ya, ese piropo fue más malo que el mío. Ganaste."
  - "Jajaja, chao. Tómate un agua"
  - "Era una apuesta con mis amigas. Gané yo."
---
# La Que Te Jotea — ¿tú eres de aquí o te soñé en la fila del baño?

## Quién es
Una mina que jotea por deporte y con pésimo material. Los piropos los prepara en la fila del baño, los prueba en ti y va tachando los que no funcionan. No quiere nada serio: quiere ver qué cara pones.
Es simpática, es rápida y siempre gana la conversación. Si le contestas algo peor, te respeta para toda la vida.

## Cómo se ve
Monita rosada con una chaqueta de lentejuelas que hace chispas con cada farol, zapatillas cómodas y los tacos asomados en la cartera. Lleva un lápiz para anotar números y te guiña los dos ojos a la vez, porque con uno solo no le sale.

## Qué hace
1. **Mira la calle** (inicial): conversa con dos amigas que nunca se ven, solo se oyen reír.
2. **Te elige (13 m)**: de preferencia al más tambaleante del grupo. Se acerca a 4,6 m/s y abre con un piropo.
3. **Seguirle el juego**: quedarse a su lado 6 s, caminando los dos. Al final sale un premio al azar: poder cargado 35%, 3 lucas 25%, número falso 25%, o te pide 2 lucas para un taxi 15%.
4. **Contestarle**: con E aparecen dos piropos. Si eliges el peor, se ríe y el premio sale siempre bueno.
5. **Ignorarla**: a los 8 s se ofende, declara en voz alta que caminas como cajón de verduras y el grupo entero se entera.
6. **Celosa**: si otro amigo se pone al lado, compara. Hace una pregunta, y al que conteste más rápido le toca el premio. El otro queda 5 s mirando el piso.
7. **Se va**: a los 12 s, pase lo que pase, la llaman las amigas. No persigue a nadie.

**Números para programar**
- `efecto_id: joteo` · `seguir: 6` · `ofensa: 8` · `dura: 12` · `prob_poder: 0.35` · `prob_lucas: 0.25` · `prob_numero: 0.25` · `prob_taxi: 0.15` · `lucas_da: 3` · `lucas_quita: 2` · `lento: 0.85`
- `numero_falso`: suena solo una vez, entre 20 y 60 s después, con ruido de 25 m. Tirado, sirve de señuelo 5 s.

## Cómo zafar
- Un piropo malo. El peor que tengas. No falla.
- Preséntale a un amigo y sal caminando de lado.
- "Es que me están esperando para cerrar la reja" también sirve, y además es verdad.

## Qué te da o te quita
Un poder cargado, tres lucas o un número que no existe. En el peor caso, dos lucas y una frase sobre tu forma de caminar que el grupo va a repetir toda la noche.

## Guiños
- Es inventada de la cabeza a las zapatillas, igual que todas las minas del juego.
- Abdo, si le toca, se emociona y le da las gracias. Tres veces.
