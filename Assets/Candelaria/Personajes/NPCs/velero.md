---
id: velero
nombre: "El Velero"
apodos:
  - "El de la Velatón"
  - "Minuto de Silencio"
tipo: npc
clase: ambiente
titulo: "esta es para ti, por si acaso"
donde:
  - "Rotonda Los Trapenses"
hora: "toda la partida"
color_pelaje: "#5A4632"
color_secundario: "#FFB347"
accesorio: "poncho lleno de cera y una caja de velas con nombres ya escritos"
voz_tono: 0.72
vida: 100
velocidad: 1.6
vision: 20
dano: 0
efecto: "velatón: entre tres vivos traen de vuelta a un amigo caído"
efecto_duracion: 12
probabilidad: 1.0
da:
  - "vela: círculo de 4 m donde no entran enemigas comunes, 25 s"
  - "velaton: revive a un muerto con 50 de vida, una vez por partida"
  - "presagio: sabe quién es el próximo que persigue la jefa"
quita:
  - "lucas: 1 por vela"
  - "escondite: la velatón se ve y se escucha a 60 m"
como_se_vence: "no se vence; si le apagas todas las velas se queda a oscuras 60 s y deja de ayudar"
frases:
  - "Una luca la vela"
  - "Esta es para ti, por si acaso"
  - "No la soples. En serio, no la soples."
  - "¿Traes a alguien o vienes por alguien?"
  - "Un minuto de silencio, por favor"
  - "Dije silencio"
  - "Falta uno para la velatón"
  - "Le escribí mal el nombre, perdón"
  - "La rotonda se ve bonita así"
  - "Se apagó la tuya. Qué raro."
  - "No es nada personal, es el viento"
  - "Aquí nadie se queda botado del todo"
frases_ataque:
  - "¡Cuiden la llama!"
  - "¡No corran, que se apagan!"
  - "Viene por el de la vela del medio"
  - "¿Quién la sopló?"
frases_derrota:
  - "Me quedé sin fósforos"
  - "A oscuras no puedo hacer nada, cabros"
  - "Se fueron todas. Todas."
---
# El Velero — esta es para ti, por si acaso

## Quién es
En la Rotonda Los Trapenses siempre hay velas prendidas y siempre está él. Las prende por los que se quedaron en el camino esa noche: los que "murieron en el proceso". También tiene lista la tuya. Te la muestra. Tiene escrito tu apodo, con una falta de ortografía.
Es el único que sabe traer gente de vuelta, y para eso necesita que se queden quietos, en círculo, alumbrados, con una jefa suelta. Ahí se acaban las risas.

## Cómo se ve
Monito café oscuro con poncho, patas cortas, cera derretida hasta los codos y una vela prendida en la cabeza que nunca se consume. La rotonda tiene tantas velas como amigos en la partida: prendidas los vivos, apagadas los muertos. Las llamas se inclinan hacia donde está la jefa.

## Qué hace
1. **Cuida la rotonda** (inicial): camina en círculo a 1.6 m/s. Cada jugador tiene una vela con su apodo. Cuando alguien muere, la suya se apaga y suena una campanada que escuchan todos.
2. **Vende velas**: 1 luca, máximo 2 por jugador. Se deja en el suelo: círculo de 4 m, 25 s, las enemigas comunes no entran. Si alguien pasa corriendo a menos de 2 m, 50% de que se apague. Las jefas no la respetan.
3. **Presagio**: si hay una jefa a menos de 80 m de la rotonda, la vela del jugador que ella está persiguiendo (o del que está más cerca) tirita. Él lo avisa sin decir nombre: "viene por el de la vela del medio".
4. **Velatón**: necesita 3 jugadores vivos (los que maneja la máquina cuentan; el Velero reemplaza a uno si solo quedan 2) y un muerto.
   - Cada uno pone una vela a menos de 5 m del centro y se queda quieto.
   - 12 s de silencio: si alguien corre, usa un poder o se sale, el contador vuelve 4 s atrás.
   - Se ve desde 60 m y cuenta como ruido de 60 m al segundo 6 (la campanada).
   - Si se completa, el muerto vuelve en el centro con 50 de vida y 5 s de invulnerabilidad.
   - Una vez por partida. Si fracasa 3 veces, se queda sin fósforos.
5. **Se aburre**: no. Si las velas quedan todas apagadas (lluvia, resbalón, una jefa que pasó corriendo) se sienta a oscuras 60 s.

**Números para programar**
- `efecto_id: velaton` · `vivos_min: 3` · `radio: 5` · `silencio: 12` · `castigo: 4` · `ruido_en: 6` · `ruido_radio: 60` · `revive_vida: 50` · `invulnerable: 5` · `intentos: 3`
- `vela_radio: 4` · `vela_dura: 25` · `vela_prob_apagar: 0.50` · `presagio_radio: 80` · `a_oscuras: 60`
- No reemplaza el ¡Falta 1! de Lillo: son dos vueltas distintas y se pueden usar las dos.

## Cómo zafar
- La velatón se hace temprano: antes de que alguien llegue cerca de la reja y despierte a la jefa, casi no hay riesgo.
- La campanada del segundo 6 le gana a casi cualquier otro ruido: si la Rena anda a menos de 60 m, viene. Caminando, pero viene. Antes de partir decidan para dónde corre cada uno.
- Si tu vela tirita, sepárate del grupo. O no digas nada y párate detrás de Tala.

## Qué te da o te quita
Te da la forma más confiable de revivir a alguien sin Lillo (el mod Late Compa puede salir malo), zonas seguras a 1 luca y un aviso de a quién le toca. Te quita 12 s de quedarte quieto en el lugar más iluminado del mapa.

## Guiños
- "Su velatón Rotonda Los Trapenses?", Jadre, noviembre de 2026. Tuto: "démosle". Así de fácil se organiza una.
- En el grupo no hay evento sin infografía. La caja del Velero tiene una pegada: es el tutorial de la mecánica.
- Agosto de 2024, corte de luz: Pablo le dice a Tala "ponte una vela" y después "compra velas, no linternas, más romántico". Tala prende la vela en la mitad del tiempo.
- La rotonda es la misma del lomo de toro que lo dejó todo tapado en marzo de 2024. Si pasas corriendo por ahí, ya sabes.
