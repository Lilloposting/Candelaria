---
id: heladero
nombre: "El Heladero"
apodos:
  - "El de la Musiquita"
  - "Helado de las Cuatro"
tipo: npc
clase: tienda
titulo: "mientras más lenta la musiquita, más cerca viene"
donde:
  - "Laguna de los Patos"
  - "Av. La Dehesa"
  - "Camino El Huinganal"
hora: "toda la partida"
color_pelaje: "#F7C6D9"
color_secundario: "#7ED6DF"
accesorio: "carrito con quitasol a las cuatro de la mañana y una corneta triste"
voz_tono: 1.35
vida: 80
velocidad: 2.4
vision: 12
dano: 0
efecto: "helado en mano: el aguante se recupera al doble, hasta que se te cae"
efecto_duracion: 25
probabilidad: 0.95
da:
  - "helado: vida +12, y el aguante se recupera al doble mientras lo tengas"
  - "radar: la velocidad de la musiquita te dice qué tan cerca está la jefa"
quita:
  - "lucas: 2 por helado"
  - "helado: se te cae el 20% de las veces por cada segundo corriendo"
como_se_vence: "no se vence, se le compra; si le gritas se tapa los oídos y sube la música"
frases:
  - "¡Heeeeelado! ¡Heladito!"
  - "¿Barquillo o vasito?"
  - "No corra con el helado"
  - "Le dije que no corriera con el helado"
  - "¿Se le cayó? Uuuuh"
  - "El reposo es parte del sabor"
  - "Me quedan de piña, de piña y de piña"
  - "No sé apagar la música"
  - "Yo no elijo la canción, ella me elige"
  - "¿Escucha que va más lenta? Yo me iría"
  - "A ese caballero no le cobro, tiene un año gratis"
  - "Hace frío, por eso no se derrite"
frases_ataque:
  - "Shhh. Escuche."
  - "Se... puso... leeeenta..."
  - "No mire para atrás, joven"
  - "¡Suelte el helado y corra!"
frases_derrota:
  - "Se me dio vuelta el carrito..."
  - "Quedó piña por todos lados"
  - "Mañana no trabajo"
---
# El Heladero — mientras más lenta la musiquita, más cerca viene

## Quién es
Nadie vende helados a las cuatro de la mañana en invierno. Él sí. No sabe por qué, no sabe apagar la música y tampoco sabe quién le compra tanto helado de piña en calles donde no vive nadie.
Es bueno. Solo que donde anda él, a veces anda otra cosa detrás.

## Cómo se ve
Monito rosado pálido con gorro de papel, carrito con ruedas que chillan y un quitasol abierto en plena noche. El carrito no tiene luces: lo escuchas antes de verlo. Una musiquita de cajita musical que sube y baja de velocidad.

## Qué hace
1. **Recorrido** (inicial): da la vuelta a su ruta a 2.4 m/s. La música se escucha a 45 m.
2. **La musiquita es un radar**: la velocidad depende de la distancia entre él y la jefa más cercana.
   - Más de 80 m: normal (100%).
   - Entre 80 y 30 m: baja parejo hasta 50%.
   - Menos de 30 m: 35%, y suena al revés.
   - Si la jefa todavía no aparece, usa a la enemiga común más cercana con la mitad de esas distancias.
3. **Vende**: interactuar a menos de 2 m lo detiene. 2 lucas, 2 s. Máximo un helado por mano.
4. **Helado en mano**: dura 25 s. El aguante se recupera al doble. No puedes abrir rejas, empujar ni recoger cosas.
5. **Se te cae el helado**: por cada segundo corriendo a más de 5 m/s, 20% de que se caiga. También se cae si te pegan. Al caer:
   - Se dispara el evento `helado_caido` con 12 m de radio: cada amigo que esté cerca hace lo de su ficha (campo `helado`), uno por uno, cada 0.6 s.
   - Queda en el suelo 15 s. La enemiga que lo pisa se resbala 2 s. Si lo recoge Tala, se lo come: vida +15.
   - Suena un "uuuuh" (ruido de 12 m).
6. **Se esconde**: con la jefa a menos de 12 m, se mete debajo del quitasol. El carrito queda quieto y sirve de escondite para uno: 10 s sin que te vean.
7. **Si le gritas**: interactuar 4 veces en 2 s lo asusta. Se tapa los oídos 10 s, no vende y la música se escucha a 70 m.
8. **Se aburre**: nunca. Es lo más triste.

**Números para programar**
- `efecto_id: helado_en_mano` · `aguante_regen: 2.0` · `helado_dura: 25` · `prob_caida_por_seg: 0.20` · `vel_caida: 5.0`
- `evento: helado_caido` · `evento_radio: 12` · `turno_reaccion: 0.6` · `suelo_dura: 15` · `resbala: 2`
- Un helado que cae por reacción no dispara otro evento.
- `musica_radio: 45` · `dist_normal: 80` · `dist_lenta: 30` · `musica_min: 0.35` · `escondite: 10` · `escondite_radio: 12`

## Cómo zafar
- No corras con el helado. Si tienes que correr, tíralo para atrás: es una trampa de 2 s.
- Caminar cerca de él es la forma más segura de saber qué viene. Su ruta pasa por el Huinganal, donde no hay locales.
- La música también la escucha la Hartmann (45 m): no te quedes pegado a él cerca de la reja.

## Qué te da o te quita
Te da aguante, un radar musical y la mejor escena grupal del juego. Te quita 2 lucas y, casi siempre, el helado.

## Guiños
- "Se te cae el helado V2" es de Abdo, 9 de julio de 2024: una lista de qué haría cada uno si se te cae el helado. Quedó fijada en el grupo. El evento `helado_caido` es esa lista jugable.
- Ian tiene helados gratis por un año, así que a Ian no le cobra nunca y lo saluda antes de verlo.
- Kevin ofrece uno de USA, Pascal bota el suyo también y Tala se come el del piso: las tres cosas pasan de verdad en el juego.
- Si Prato está cerca apuesta que a él no se le cae. Se le cae 40% por segundo.
- Todo es de piña porque una fiesta de enero de 2024 se llamaba así y Risv resumió el plan completo en una palabra: "piña".
