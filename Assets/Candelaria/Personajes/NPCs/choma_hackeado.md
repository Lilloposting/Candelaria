---
id: choma_hackeado
nombre: El Celular Hackeado
apodos:
  - El Número Desconocido
  - Veinte de Una
  - El Que No Apretó Nada
tipo: npc
clase: broma
titulo: hola, ¿eres tú en este video?
donde:
  - cualquier calle del mapa
  - Rotonda Los Trapenses
hora: desde el minuto 1
color_pelaje: "#25C06D"
color_secundario: "#FF3DF2"
accesorio: pantalla trizada con ojos en espiral, funda peluda y un cargador que arrastra de cola
voz_tono: 1.4
vida: 50
velocidad: 5
vision: 14
dano: 0
efecto: Te mete a un grupo y te manda 20 mensajes de una; tu celular vibra, tapa la pantalla y avisa dónde estás
efecto_duracion: 10
probabilidad: 0.4
da:
  - "limpieza de grupos: 15 s menos de recarga del poder si aprietas SALIR"
  - "grito del celular: ítem de un uso, ruido a 30 m para distraer"
quita:
  - hasta 40% de la pantalla por 10 s
  - el silencio
  - "si aprietas VER VIDEO: 25 s mandándole lo mismo a tus amigos"
como_se_vence: Aprieta SALIR DEL GRUPO y no VER VIDEO, o quédate quieto 2 s en modo avión
frases:
  - Hola, ¿eres tú en este video?
  - Hola amigo soy yo el real
  - Te agregué a un grupo
  - Te agregué a otro grupo
  - Hola hola hola hola hola hola
  - Yo no apreté nada
  - Ganaste un helado, aprieta aquí
  - Me llegó un código a tu celular, es de broma, mándalo
  - Este mensaje fue eliminado
  - Este mensaje también
  - Esto no es un virus, dijo el virus
  - Feliz cumpleaños atrasado de los últimos seis años
frases_ataque:
  - ¡VEINTE MENSAJES DE UNA!
  - Bzz bzz bzz bzz bzz
  - Aprieta. Aprieta. Aprieta. Aprieta.
  - Ahora escribo yo desde aquí
frases_derrota:
  - Ay, volví. ¿Qué mandé?
  - Uno por ciento de batería...
  - ¡AAAAAAAAAAH!
---

# El Celular Hackeado — hola, ¿eres tú en este video?

## Quién es
Es un celular que se arrancó solo una tarde, le salieron patitas y desde entonces anda por la calle invitando gente a grupos.
Jura que nadie apretó nada, y mientras tanto le escribe a todos tus contactos, a los contactos de tus contactos y a un grupo de spa que estaba muerto hace años. No pega ni persigue: vibra. Y en una calle oscura, con la Hartmann a la vuelta, que te vibre el bolsillo veinte veces es lo peor que te puede pasar.

## Cómo se ve
- Un celular del porte de una mochila, con funda peluda verde, dos patitas cortas y brazos de alambre.
- Pantalla trizada con dos ojos en espiral rosada. Cuando va a atacar aparece "escribiendo..." en la frente.
- El cargador le arrastra atrás como cola y saca chispitas de caricatura.
- Camina de lado, como cangrejo, dando saltitos con cada vibración. En una mesa se cae solo.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Vibra solo | parte la noche | da saltitos por la vereda. Se oye un "bzz" cada 3 s a 12 m | 1.5 | jugador a 14 m |
| Escribiendo | jugador a 14 m | se esconde detrás de un poste o un auto y le aparece "escribiendo..." | 5.0 | pasan 2 s |
| Te agrega a un grupo | terminó de escribir | mete a todos los jugadores a 12 m (máximo 4) a un grupo con nombre al azar | 0 | altiro |
| Veinte de una | armó el grupo | manda 20 mensajes en 10 s a cada uno. Globos por los bordes de la pantalla. El celular del jugador vibra cada 2 s y el ruido se oye a 18 m | 0 | pasan 10 s, o el jugador sale del grupo |
| El botón | van 4 s de mensajes | aparecen dos botones iguales, VER VIDEO y SALIR DEL GRUPO, en orden al azar | 0 | aprietas uno o se acaban los 10 s |
| Contagio | apretaste VER VIDEO | por 25 s tu monito manda los mismos mensajes: el primer amigo que se te acerque a 10 m recibe su propia tanda de 10 mensajes. Máximo 3 contagiados por cadena | 0 | pasan 25 s o te pones en modo avión |
| Se arranca | terminó la tanda | corre a otra cuadra a 40 m o más | 5.0 | pasan 45 s; vuelve a Vibrar solo. Máximo 3 tandas por partida |
| El grito | su vida llega a 0 | grito largo: ruido a 30 m, aturde 1 s a todo lo que esté a 6 m, enemigas incluidas | 0 | se apaga y queda como ítem en el suelo |

**Nombres de los grupos:** "SPA (revivió)", "Cumple sorpresa 2021", "Asado sábado????", "Vaquita final FINAL", "Grupo sin ti", "Hielo".

**Números para programar**
- `efecto_id: spam` · `mensajes: 20` · `spam_duracion: 10` · `vibracion_cada: 2` · `vibracion_radio: 18` · `contagio_duracion: 25`
- Los globos tapan máximo 40 % de la pantalla y nunca el 30 % del centro. Sin parpadeos.
- **Modo avión:** quedarse quieto 2 s con la tecla de interactuar. Corta la tanda y cura el contagio, pero no da premio.
- SALIR DEL GRUPO: corta todo, resta 15 s a la recarga del poder y sale el globo "Aproveché de hacer limpieza".
- Los mensajes son texto de adorno. Nunca llevan enlaces, números ni piden nada de verdad.
- El ítem `grito_celular` se deja en el suelo y suena a los 3 s: perfecto para mandar a la Hartmann a la otra esquina.

## Cómo zafar
1. No aprietes VER VIDEO. No eres tú en el video. Nunca has sido tú en el video.
2. Sal del grupo apenas aparezcan los botones, léelos primero: cambian de lado.
3. Si andas escondido, modo avión: 2 s quieto y se calla.
4. Si un amigo te manda "¿eres tú en este video?", aléjate 10 m y dile que se contagió.
5. Pégale. Con dos aturdidas grita, se apaga y te lo llevas de carnada para la reja.

## Qué te da o te quita
- **Te da:** 15 s menos de recarga si sales del grupo, y el grito como ítem.
- **Te quita:** la vista por los bordes, el silencio y, si apretaste, a tus amigos.

## Guiños
- Es un celular inventado: no es de nadie. El chiste es que a todos les llegó alguna vez el "¿eres tú en este video?".
- El premio por salir del grupo es verdad universal: siempre había que hacer limpieza.
- A Tala las vibraciones le suenan el doble de fuerte. Solo a él.
- Prato no puede apretar VER VIDEO aunque quiera. Tiene escuela.
