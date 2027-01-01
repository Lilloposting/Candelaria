---
id: funado_cobs
nombre: "El Funado del COBS"
apodos:
  - "El Funado"
  - "El 8"
tipo: npc
clase: enemiga
titulo: "me funaron por pura envidia"
donde:
  - "CDA (Alumni)"
  - "Copec Trapenses"
  - "El Puente"
  - "Av. José Alcalde Délano"
hora: "desde el minuto 3"
color_pelaje: "#8C5A3C"
color_secundario: "#7A1E2C"
accesorio: "polera de rugby una talla menos, oreja vendada, protector bucal puesto y un celular que no para de vibrar"
voz_tono: 0.78
vida: 120
velocidad: 5.9
vision: 20
dano: 14
efecto: "te taclea; y si pasa mucho rato al lado tuyo, te funan por juntarte con él"
efecto_duracion: 30
probabilidad: 0.55
da:
  - "respeto del COBS: si le ganas el scrum, la patota te saluda y no te molesta más"
  - "vendas: +20 de vida"
quita:
  - "vida: 14 por tackle"
  - "buena onda: funado por asociación 30 s, nadie te atiende"
como_se_vence: "saca el celular y apúntale con la linterna: cree que lo estás grabando, se tapa la cara y arranca"
frases:
  - "¿Me ibai a decir algo?"
  - "Me sacaron todo de contexto"
  - "Eso lo editaron"
  - "Yo pedí disculpas, en una historia, letra blanca fondo negro"
  - "Juego de 8, por si no se nota"
  - "En el COBS me adoran. En el grupo donde no estoy, dicen"
  - "¿Tú también lo compartiste? ¿TÚ TAMBIÉN?"
  - "Nada que ver, si fue por irme sin pagar la vaca"
  - "¿Cuánto levantai? No, en serio, ¿cuánto levantai?"
  - "No me mirís así, que después lo suben"
  - "El tercer tiempo lo gané yo solo"
  - "Mi abogado es mi primo, está en segundo año"
frases_ataque:
  - "¡TACKLE BAJO!"
  - "¡Partido es partido!"
  - "¡Ven a decírmelo en la cancha!"
  - "¡Este sí que lo subes!"
frases_derrota:
  - "¡No grabí! ¡No grabí!"
  - "Me lesioné. Anótalo, me lesioné"
  - "Voy a hacer un comunicado"
---
# El Funado del COBS — me funaron por pura envidia

## Quién es
Un rugbista del COBS, inventado, funado y pasado a pico. Ni los de su equipo se quieren sentar con él. Lo funaron por una lista de tonteras: irse sin pagar la vaca, comerse el asado antes del partido, dejar en visto al grupo entero. Él jura que fue envidia y te lo explica aunque no preguntes.
Es pesado de verdad, pero el chiste siempre lo pierde él.

## Cómo se ve
Ancho, cuello corto, polera granate de rugby que le queda chica y una oreja vendada. El celular le vibra en el bolsillo todo el rato y con cada vibración da un saltito. Camina con los brazos separados como si llevara dos sandías.

## Qué hace
- **Se pasea:** camina de un lado a otro hablando solo y practicando su comunicado.
- **Te ve (20 m):** "¿me ibai a decir algo?". Se acerca caminando y se te para al frente.
- **Se pega:** si te quedas a menos de 6 m por 10 s seguidos, te funan por asociación: por 30 s las tiendas no te atienden y te suena el celular a 8 m.
- **Tackle (de 4 a 10 m, cada 7 s):** baja la cabeza y avisa 0,7 s. Embiste en línea recta a 9 m/s. Si te da, 14 de daño y al suelo 1,6 s. Si lo esquivas se come el piso y queda 2,5 s botado.
- **Se cansa:** después de tres tackles fallados se sienta en la cuneta a leer comentarios.
- **Con la patota:** si los del COBS andan cerca, se cambian de vereda para que no los vean con él.

## Cómo zafar
- **Grábalo:** linterna del celular apuntándole a menos de 8 m. Se tapa la cara y arranca 12 s.
- Esquiva el tackle de lado, idealmente con un poste o un muro detrás.
- Gánale el scrum y te deja tranquilo toda la noche.
- Entre dos lo empujan sin problema; él solo contra uno se agranda.

## Qué te da o te quita
Ganarle da vendas y el respeto de la patota del COBS. Perder da un moretón y la funa pegada, que es peor.

## Guiños
Es un personaje inventado: no es nadie del club ni representa una funa real. En el CDA lo usan de ejemplo de lo que no hay que hacer.
- En la quest *¿Y la hielera?* (`QuestCobs`) es el ocho que se llevó la hielera. Si le escuchas su versión la suelta y viene a pedir disculpas: la patota le hace un pasillo. Con la linterna arranca; a empujones contesta con un tackle.
