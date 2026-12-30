---
id: don_comedia
nombre: "Don Comedia"
apodos:
  - "El Don Chiste"
  - "El Chistes"
tipo: npc
clase: broma
titulo: "la misma talla, otra vez"
donde:
  - "Zoco"
  - "Paseo Los Trapenses"
  - "Plaza San Enrique"
hora: "desde el minuto 1"
color_pelaje: "#E8B44A"
color_secundario: "#7A1F2B"
accesorio: "micrófono de karaoke sin cable y corbata humita que gira sola"
voz_tono: 0.85
vida: 60
velocidad: 3.8
vision: 14
dano: 4
efecto: "público cautivo: te pega al piso mientras dura la talla y te marca para las enemigas"
efecto_duracion: 9
probabilidad: 0.6
da:
  - "aplauso: aguante +25 si le achuntas al remate"
  - "talla_en_lata: objeto lanzable, aturde 3 s a enemigas en 5 m"
quita:
  - "tiempo: 9 s por talla, máximo 3 tallas"
  - "vida: 4 por cada remate que no pescas"
como_se_vence: "aplaudir justo en el remate, o que otro amigo le grite FOME a menos de 6 m"
frases:
  - "¡Buenas noches, Trapenses! ¿Hay alguien?"
  - "¿Qué le dijo un semáforo al otro? No me mires, que me estoy cambiando"
  - "¿Qué hace una abeja en el gimnasio? ¡Zumba!"
  - "¿Cómo se despiden los químicos? Ácido un placer"
  - "Tenía un perro que se llamaba Chiste. Se perdió el Chiste."
  - "Esta es buena, esta es buena..."
  - "¿Y si te la cuento de nuevo?"
  - "No, espera, la conté mal. Parto de cero."
  - "Va un compadre y... no, eran dos compadres"
  - "Se dice Don Comedia, no Don Chiste. Respeto."
  - "¿Cachan el del ascensor? Es largo, pero sube"
  - "No te vayas, si ya viene lo chistoso"
frases_ataque:
  - "¡Tú, el de los ojos chicos, primera fila!"
  - "¿De dónde nos visitan?"
  - "¡Nadie se va antes del remate!"
  - "¡Siéntate, que esto recién empieza!"
frases_derrota:
  - "Público difícil..."
  - "En mi cabeza sonaba espectacular"
  - "Ya, me voy. Pero era buena la talla."
---
# Don Comedia — la misma talla, otra vez

## Quién es
Un señor que hace stand up en la calle a las cuatro de la mañana sin que nadie se lo pida. No es malo: es peor, es fome. No te corretea para pegarte, te corretea para terminar el chiste.
Lo que da miedo es el silencio después del remate. Lo que da risa es que nunca es el chiste.

## Cómo se ve
Monito amarillo mostaza, guatoncito, con chaqueta burdeo de lentejuelas y una humita que da vueltas cuando se pone nervioso. Siempre hay un farol encima suyo que lo alumbra como foco, aunque el farol esté quemado. A lo lejos se escuchan risas grabadas donde no hay nadie.

## Qué hace
1. **Escenario** (inicial): parado bajo su farol. Cada 180 s se cambia al lugar siguiente de su lista. Cada 12 s dice una frase al aire. Radio del foco: 3 m.
2. **Detecta**: jugador a menos de 14 m con línea de vista. Espera 1 s, apunta con el micrófono y lo elige a él. Prefiere al que va solo; si hay varios, al más cercano.
3. **Persigue**: camina a 3.8 m/s (más rápido que caminando, más lento que corriendo). Abandona si queda a más de 22 m o pasan 15 s.
4. **Talla**: a 2.5 m aparece un foco sobre los dos. El jugador se mueve al 30% durante 9 s y queda marcado (las enemigas a menos de 25 m lo ven a través de paredes). El remate llega en el segundo 8 y el globo tiembla 0.8 s.
   - Interactuar dentro de esos 0.8 s = aplauso. Te suelta, te da 25 de aguante y 50% de las veces una talla en lata.
   - Interactuar antes = "la conté mal, parto de cero": la talla vuelve a empezar.
   - No hacer nada = 4 de daño de vergüenza ajena y repite la misma talla. Máximo 3 repeticiones.
5. **Ovación**: si hay 3 o más jugadores en su foco y todos aplauden, risa general: aturde 4 s a toda enemiga en 10 m. Una vez por partida.
6. **Se aburre**: tras 3 tallas al mismo jugador, o si le gritan FOME, se va con la cabeza gacha a 2 m/s y no vuelve a elegir a ese jugador en 120 s.

**Números para programar**
- `efecto_id: publico_cautivo` · `foco_radio: 3` · `mult_velocidad: 0.3` · `talla_largo: 9` · `remate_en: 8` · `ventana_aplauso: 0.8`
- `max_tallas: 3` · `ovacion_min: 3` jugadores · `ovacion_radio: 10` · `ovacion_aturde: 4`
- Ruido (para la Hartmann): la talla suena a 15 m, el aplauso a 12 m, FOME a 18 m.

## Cómo zafar
- Correr: a 6.4 m/s no te alcanza nunca. El problema es cuando te quedas sin aguante.
- Un amigo a menos de 6 m usa interactuar sobre él: globo "FOME" y termina la talla al tiro.
- Pasar por fuera de su foco si anda ocupado con otro. Sí, es dejar botado a un amigo. Sí, todos lo van a hacer.
- Vida 60. Si lo golpean hasta 0, hace una reverencia, cae el telón y desaparece 90 s.

## Qué te da o te quita
Te da aguante y la talla en lata (se lanza hasta 12 m y aturde 3 s en un radio de 5 m). Te quita tiempo, algo de vida y las ganas de vivir la noche.

## Guiños
- El nombre salió de una corrección en el grupo (noviembre de 2026): Pepo dijo "el Don Chiste le dicen" y Abdo lo paró en seco: "se dice don comedia". Por eso el NPC se ofende igual.
- "Doncomedias" ya lo había usado Palacios en junio de 2023, cuando pidió datos de un computador barato y Beals le mandó uno carísimo.
- "En su cabeza sonaba espectacular" es de Oriol (agosto de 2024).
- La abeja del gimnasio está dedicada a Tala, que mandó el guion de Bee Movie entero: si el monito es Tala, el remate llega 2 s antes.
