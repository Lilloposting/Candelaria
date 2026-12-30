---
id: dj
nombre: DJ Temón
apodos:
  - La DJ
  - Cero Reggaetón
tipo: npc
clase: mina
titulo: una más y nos vamos, desde las cuatro
donde:
  - Paseo Los Trapenses
  - Rotonda Los Trapenses
  - Portal La Dehesa
hora: desde el minuto 2; se cambia de cuadra cada 90 s
color_pelaje: "#2B2B2B"
color_secundario: "#00E5FF"
accesorio: audífonos gigantes con luces y un parlante con ruedas del que tira con una cuerda
voz_tono: 0.95
vida: 110
velocidad: 1.6
vision: 20
dano: 0
efecto: Samplea tu poder y su parlante lo dispara solo cada 8 s; mientras tanto tú te quedas sin él
efecto_duracion: 32
probabilidad: 0.35
da:
  - tu poder disparado cuatro veces desde el parlante y devuelto con la recarga lista
  - "Temón: +20% de velocidad dentro de su zona"
  - "Lento: 3 de vida por segundo dentro de su zona"
quita:
  - tu poder por 32 s si te lo samplea
  - los poderes de todos mientras suena Cero Reggaetón
como_se_vence: No se le gana, se le pide un tema; si le desenchufan el parlante 2 s se va a otra cuadra
frases:
  - Una más y nos vamos
  - Cero reggaetón, este es un estacionamiento serio
  - ¿Escuchas ese bajo? Es una alarma, pero está a tempo
  - Eso que gritaste, ¿lo puedo usar?
  - Este tema no ha salido. Ni va a salir.
  - No pongo canciones, construyo un viaje
  - El que pide un tema paga un tema
  - Los vecinos me piden que baje. Yo les bajo el agudo.
  - Tremenda pista. Son cuatro, pero tremenda.
  - ¿Quién puso esa canción? Ah, fui yo. Qué raro, me disculpo.
  - El cover era para mí y alguien se lo tomó
  - Manos arriba los que no encuentran su casa
frases_ataque:
  - Te lo sampleo
  - ¡Y AHORA SE CAEEEE!
  - Tu poder suena mejor sin ti
frases_derrota:
  - ¿Quién desenchufó?
  - Ya, el último. El último de verdad.
  - Me voy a otra cuadra donde sí entiendan
---

# DJ Temón — una más y nos vamos, desde las cuatro

## Quién es
La fiesta se acabó a las cuatro y a ella no le avisaron. Arrastró el parlante hasta el estacionamiento, lo enchufó en un poste y siguió. Desde entonces dice "una más y nos vamos".
Donde ella toca, todo el mundo baila: ustedes, los perros y las enemigas. Si te sabes mover con sus temas es la mejor zona del mapa para respirar. Si le gusta cómo suena tu poder, te lo quita para el próximo drop.

## Cómo se ve
- Monita chascona de pelaje oscuro con mechas celestes que laten al ritmo. Audífonos del porte de dos platos, una oreja siempre afuera.
- Ojos cerrados casi todo el rato. Los abre solo cuando alguien hace algo que suena bien, y ahí da susto.
- El parlante mide 1.2 m, tiene ruedas de maleta y pestañea con el bajo.
- La zona se marca en el suelo con un círculo de luz de 14 m del color del tema que está sonando.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Mezcla | llega a un lugar | zona de 14 m alrededor del parlante. Rota los tres temas, 16 s cada uno, siempre en el mismo orden | 0 | pasan 90 s, o le piden un tema, o le desenchufan |
| Escucha | un jugador usa su poder dentro de la zona | abre los ojos y lo apunta 1 s: es el aviso de que le gustó | 0 | 40 % lo samplea; si no, vuelve a Mezcla |
| Le piden un tema | un jugador interactúa a 1.5 m, una vez por jugador | "Caballera, ¿me deja poner una canción, por favor?". Tira una moneda | 0 | cara: el jugador elige el tema y se le recarga el poder. Sello: lo samplea |
| Sampleo | ganó el sello o le gustó tu poder | se queda con el poder 32 s. El parlante lo dispara cada 8 s, 4 veces, con 60 % del radio y centrado en el parlante | 0 | cuarto disparo: te lo devuelve listo para usar |
| Desenchufada | un jugador interactúa 2 s seguidos con el poste | silencio total; devuelve altiro el poder que tenga guardado | 0 | pasan 3 s |
| Se cambia de cuadra | la desenchufaron o pasaron 90 s | arrastra el parlante a otro punto a 60 m o más. Las ruedas suenan y se escuchan a 25 m | 1.6 | llega y enchufa |

**Los temas**
| Tema | Luz | Jugadores en la zona | Enemigas en la zona |
|---|---|---|---|
| Temón | celeste | +20 % de velocidad | bailan: van al 60 % de velocidad |
| Cero Reggaetón | blanca, sin parpadeo | nadie puede usar poderes | +15 % de velocidad, se motivan |
| El Lento | morada | van al 50 %, recuperan 3 de vida por segundo | van al 50 %, y con una enemiga a menos de 1.5 m no se pegan: bailan |

**Números para programar**
- `efecto_id: sampleo` · `sampleo_duracion: 32` · `sampleo_disparos: 4` · `sampleo_cada: 8` · `sampleo_radio_mult: 0.6`
- `zona_radio: 14` · `tema_duracion: 16` · `moneda: 0.5` · `escucha_prob: 0.4`
- Hace un drop 1 s antes de cambiar de tema. Con eso alcanzas a salir de la zona.
- Los poderes que necesitan objetivo eligen a la enemiga más cercana al parlante. Los que mueven al jugador (teletransporte, speedrun, salto) mueven al que esté más cerca del parlante, sea quien sea.
- ¡Falta 1! y Contacto se disparan una sola vez. Los otros tres golpes suenan pero no hacen nada, y el poder vuelve con la mitad de la recarga.
- Con el perfume de la farmacia queda encantada 5 s y pone El Lento por ese rato.
- A la Rena los temas la frenan igual: es de las pocas cosas que la sacan de su paso.
- El ruido de la zona se oye a 35 m. La Hartmann llega, y llega bailando.

## Cómo zafar
1. Espera el celeste para correr y el morado para curarte. En el blanco, sal.
2. No uses tu poder dentro de la zona si lo vas a necesitar altiro.
3. Si te lo sampleó, no te pelees con ella: lleva a las enemigas al parlante y que tu poder haga la pega.
4. Dos segundos en el enchufe y te lo devuelve. Lo malo es que se acaba la música y se escucha todo lo demás.

## Qué te da o te quita
- **Te da:** velocidad, vida, o tu propio poder cuatro veces gratis si sabes dónde pararte.
- **Te quita:** el poder por 32 s, y los de todos mientras suena Cero Reggaetón.

## Guiños
- "¿Me deja poner una canción, por favor?" es de Pablo (abril de 2026), dicho con toda la educación del mundo.
- "Cero reggaetón" es el aviso que Risv mandó antes de una noche de techno (abril de 2025).
- "Qué raro, me disculpo" es la defensa de Pedro cuando lo acusaron de meter un tema en la playlist (julio de 2025).
- "El cover era para mí y alguien se lo tomó" va por la vez que Risv quedó de guardarle el cover a un DJ y se lo tomó él (diciembre de 2023). Si Risv le habla, la moneda le sale siempre sello.
- "Temón" lo dijo primero Palacios (septiembre de 2022) y después se le pegó a Risv, Facuse, Ian y Prato.
