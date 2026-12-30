---
id: influencer
nombre: La Influencer
apodos:
  - La del Aro
  - Veintitrés Seguidores
tipo: npc
clase: mina
titulo: ya casi llega a los 24 seguidores
donde:
  - Candelaria
  - Paseo Los Trapenses
  - Rotonda Los Trapenses
hora: desde el minuto 0 hasta que llega a 100 seguidores
color_pelaje: "#FFB3D1"
color_secundario: "#FFF4C2"
accesorio: aro de luz en la espalda como aureola y palo de selfie de dos metros
voz_tono: 1.3
vida: 70
velocidad: 4.2
vision: 22
dano: 0
efecto: Te graba en vivo; mientras te ilumina tu poder sale 50% más grande, pero todas las enemigas a 45 m saben dónde estás
efecto_duracion: 15
probabilidad: 0.4
da:
  - "En vivo: poder con 50% más de radio y duración mientras te graba"
  - "aro de luz: ítem, alumbra 12 m y encandila a una enemiga 2.5 s (3 usos)"
  - recarga completa a todos los que estén a 10 m cuando llega a 100 seguidores
quita:
  - el escondite mientras te graba
  - tu poder por 30 s si le arruinas la toma
como_se_vence: Dale contenido hasta los 100 seguidores, o apágale el aro con cualquier aturdida
frases:
  - Hola mis amores, somos veintitrés
  - ¿Me sacas una? Pero no esa. Otra. Otra.
  - Hazlo de nuevo, pero natural
  - Esto no es publicidad, pero gracias por la piscola
  - Digan hola a los que se van conectando, hola tía
  - La luz de este grifo está increíble
  - Aura más mil, pero sal del cuadro
  - Me dicen en los comentarios que mires para atrás
  - Yo vine invitada, tú no sé
  - Si te caes de nuevo me sirve
  - Cuéntales de qué disco vienes, sin garabatos
  - No es una caída, es contenido
frases_ataque:
  - ¡Me arruinaste la toma!
  - Te acabas de quedar sin aura
  - Funa. Funa pública.
  - ¡Sonríe!
frases_derrota:
  - Se me apagó el aro, se me apagó todo
  - Bajé a veintidós...
  - Ya, voy a cerrar el en vivo
---

# La Influencer — ya casi llega a los 24 seguidores

## Quién es
Salió de Candelaria a grabar "cinco minutos" y lleva cuatro horas. Tiene 23 seguidores, los trata como si fueran 23 mil y a ti te encontró potencial, porque te caíste solo.
No te quiere hacer daño: te quiere hacer famoso. El problema es que esta noche ser famoso significa que la Hartmann sabe en qué calle estás.

## Cómo se ve
- Monita rosada muy peinada, pelaje con brillo de comercial de champú. Pestañea solo cuando no está grabando.
- El aro de luz va en la espalda como aureola de santa. De noche se ve a 60 m.
- Palo de selfie de dos metros. Camina siempre de espaldas, mirándose, y por eso choca con los postes.
- Encima de la cabeza flota su contador de seguidores. Parte en 23.
- Mientras graba, en tu pantalla suben comentarios por el costado (máximo 4 a la vez, tapan menos de 15 %).

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Buscando luz | parte la noche | camina de espaldas entre faroles y prueba poses 3 s en cada uno | 2.5 | ve a un jugador a 22 m |
| Encuadra | vio a un jugador | se acomoda a 6 m de él y hace cuenta regresiva de 2 s | 4.2 | pasan 2 s |
| En vivo | terminó la cuenta | lo sigue con el cono de luz: 10 m de largo, 60 grados. Dentro del cono el poder sale con 1.5 de radio y duración. Todas las enemigas a 45 m reciben la posición cada 2 s | 4.2 | pasan 15 s, el jugador sale del cono 3 s o llega a 100 |
| Edita | terminó un en vivo | se sienta en la cuneta a mirar cómo quedó | 0 | pasan 20 s; busca a otro jugador si hay |
| Funa | le cruzaron la cámara a menos de 2 m del lente, o le pegaron | flash a 6 m: encandila 2.5 s al que fue y le deja el poder como "contenido no disponible" 30 s. Pierde 20 seguidores | 0 | pasa 1 s |
| Verificada | llega a 100 seguidores | le sale un tic al lado del nombre, llora, recarga el poder de todos a 10 m y deja su aro de luz | 0 | pasan 5 s y se va |
| Se aburre | 40 s grabando sin que suba el contador | dice "fome" y se va a otro farol | 4.2 | altiro |

**Cómo sube el contador**
| Lo que sale en cámara | Seguidores |
|---|---|
| alguien se cae o se tropieza | +25 |
| se te cae el helado | +25 |
| usas tu poder | +15 |
| haces un baile o gesto | +10, una vez cada 5 s |
| sale una jefa en el cuadro | +40 |
| nada, 10 s seguidos | -5 |

**Números para programar**
- `efecto_id: en_vivo` · `en_vivo_duracion: 15` · `poder_mult: 1.5` · `aviso_enemigas: 45`
- `seguidores_inicio: 23` · `seguidores_meta: 100` · el contador es uno solo para todos los jugadores.
- **Comentarios que avisan:** si hay una enemiga a menos de 12 m a la espalda del que está siendo grabado, los comentarios cambian a "DETRÁS", "wn date vuelta" y "jajaja chao". Siempre dicen la verdad.
- No toca el grito de ¡Falta 1!, la llamada de Contacto ni el Skip: a esos les descuenta 10 s de recarga.
- Se le puede sacar una foto a ella: interactuar 2 s da +5 y responde "no, otra". Suma máximo 3 veces por partida; después sigue pidiendo otra, pero gratis.
- Con el perfume de la farmacia queda encantada 5 s: se graba ella sola y se olvida de ti.
- El flash es un solo destello suave, sin parpadeo.

## Cómo zafar
1. Si andas escondido, sal del cono 3 s o ponte detrás de un auto. Sin toma, no hay en vivo.
2. No le pases por delante. Rodéala por atrás, que igual va a chocar sola.
3. Si el equipo está bien, úsala: poder grande, comentarios que te cuidan la espalda y a los 100 recarga para todos.
4. Déjala grabando a otro cerca de la reja y abre tú. No está bien. Funciona.

## Qué te da o te quita
- **Te da:** poder 50 % más grande, ojos en la espalda, el aro de luz y recarga grupal al llegar a 100.
- **Te quita:** el anonimato, y 30 s de poder si le arruinas la toma.

## Guiños
- Parte en 23 seguidores por Tfer: cuando Pablo ofreció cupos para ser embajador de fiestas (agosto de 2023), él respondió "Tengo 23 seguidores".
- "Yo vine invitada" va por la vez que a Prato lo invitaron por influencer (marzo de 2025). Si Prato está en cámara, el contador sube el doble y ella lo trata de colega.
- "Aura más mil" es de Palacios. También es suyo el "perdiste todo el aura del segundo mensaje en el primero".
- Si graba a Palacios, él graba también: quedan los dos grabándose, +5 cada segundo por 6 s, una vez por partida, y nadie mira la calle.
