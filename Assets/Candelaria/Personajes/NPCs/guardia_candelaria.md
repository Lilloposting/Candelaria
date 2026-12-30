---
id: guardia_candelaria
nombre: "El Guardia de Candelaria"
apodos:
  - "El Primero"
  - "El Segundo"
tipo: npc
clase: autoridad
titulo: "siempre han sido dos"
donde:
  - "Candelaria"
hora: "del minuto 0 al 3"
color_pelaje: "#23232B"
color_secundario: "#E6E6E6"
accesorio: "audífono con cable enrollado, lista de invitados y un cordón rojo que no separa nada"
voz_tono: 0.7
vida: 220
velocidad: 4.4
vision: 12
dano: 8
efecto: "te devuelve a la fila: 6 m para atrás y a esperar"
efecto_duracion: 4
probabilidad: 1.0
da:
  - "vaso_de_la_disco: lanzable, 5 de daño y aturde 1.5 s"
  - "timbre: marca de la mano que te deja reentrar una vez"
quita:
  - "vaso: te lo pide a la salida aunque lo pagaste"
  - "tiempo: 4 s por cada vez que te manda a la fila"
como_se_vence: "decirle que no con seguridad (labia), aparecer en la lista o salir por el callejón de atrás"
frases:
  - "El vaso, joven"
  - "¿Está en lista?"
  - "Aquí me sale Jadre"
  - "Y aquí Jadre. Y Jadre. Y Jadre."
  - "Carnet"
  - "El otro carnet"
  - "Es más veintiocho hoy"
  - "Ya le pregunté yo, ahora le pregunta mi colega"
  - "¿Usted no había salido ya?"
  - "Está cerrado, pero está lleno"
  - "Con esas zapatillas, no"
  - "Hable con el de adentro. El de adentro soy yo."
frases_ataque:
  - "A la fila"
  - "Más atrás. Más atrás. Ahí."
  - "Joven, no me haga usar el cordón"
  - "Colega, acompáñelo"
frases_derrota:
  - "...bueno"
  - "Ya, lléveselo. Pero escóndalo."
  - "El que manda es el otro"
---
# El Guardia de Candelaria — siempre han sido dos

## Quién es
El primer personaje de la partida: el que te pide el vaso cuando ya quieres irte. Enorme, educado y convencido de que es la ley. Cuando logras pasarlo, hay otro igual cuatro metros más allá que te pregunta lo mismo.
Lo que da miedo es que no haya llegado el segundo. Porque a veces no llega de adelante.

## Cómo se ve
Dos monitos negros idénticos, cuadrados, de 2 m, lentes oscuros a las cuatro de la mañana. Audífono con un cable que no va conectado a nada. La lista de invitados llega hasta el piso. El Segundo aparece siempre fuera de cámara: te das vuelta y estaba ahí.

## Qué hace
1. **Puerta** (inicial): el Primero está en la salida. Al partir, cada jugador lleva su vaso en la mano.
2. **El vaso**: al pasar a menos de 3 m, levanta la palma. Hay 5 s para elegir:
   - **Pasárselo**: sales altiro, sin vaso.
   - **"Nicagando"**: probabilidad de 40% más 10% por punto de labia. Si resulta, dice "bueno" y te quedas el vaso. Si falla, a la fila (6 m atrás, 4 s sin moverte) y se puede intentar otra vez.
   - **Correr**: te persigue a 4.4 m/s hasta 15 m de la puerta. Si te alcanza, 8 de daño y a la fila.
3. **El Segundo**: cuatro metros después, 60% de las veces, otro guardia igual repite la pregunta con 20 puntos menos de probabilidad para ti. Con vaso escondido (agachado) no pregunta.
4. **La lista**: si alguien vuelve a la puerta, revisa la lista. Con timbre entra: Candelaria sirve de refugio 20 s y las enemigas no pasan. Cuando se acaban los 20 s te saca, porque están cerrando.
5. **Se aburre**: al minuto 3 cierra la puerta con el cordón rojo y se queda mirando a la calle, quieto. Desde ahí solo gira la cabeza cuando pasas.

**Números para programar**
- `efecto_id: a_la_fila` · `retroceso: 6` · `espera: 4` · `prob_base: 0.40` · `prob_por_labia: 0.10` · `castigo_segundo: 0.20` · `prob_segundo: 0.60`
- `persigue_max: 15` · `refugio: 20` · `vaso_dano: 5` · `vaso_aturde: 1.5` · `vaso_alcance: 14`
- Ruido (para la Hartmann): el vaso que cae suena a 22 m, como cualquier ítem lanzado.

## Cómo zafar
- El callejón de atrás de Candelaria no tiene guardia, pero ahí duerme el quiltro.
- Que le discuta el de más labia y el resto pasa por el lado: mientras discute con uno no mira a los demás.
- El vaso parece una tontera hasta que lo necesitas para hacer ruido lejos de la reja.

## Qué te da o te quita
Te da el vaso (si te la juegas) y un refugio de 20 s al principio. Te quita el vaso y la paciencia.

## Guiños
- Mayo de 2025, Jadre: "¿es legal que te pidan el vaso a la salida, siendo que uno paga por la wea?". Le dijo que nicagando se lo pasaba, y el guardia respondió: "weno". Con Jadre, el "nicagando" resulta siempre.
- Abril de 2025: Beals manda la lista de nombres para el guardia. Del 1 al 11, todos se llaman Jadre. Si el monito es Jadre, siempre está en lista.
- "Siempre han habido 2 guardias, no pasa naipe", Risv, agosto de 2024, cuando avisaron de doble control. Por eso son dos y son iguales.
- "El poder corrompe. Como guardia de disco", Palacios, 2024. "Me cargan los guardias de discos que se creen pacos", Jadre, 2025.
- El cartel de la puerta dice +28 por una fiesta de junio de 2024: Prato mandó el dato y Pablo contestó "cero chance".
