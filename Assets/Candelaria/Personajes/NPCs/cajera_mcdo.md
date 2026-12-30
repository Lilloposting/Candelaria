---
id: cajera_mcdo
nombre: "La Cajera del McDo"
apodos:
  - "Pase por la Pantalla"
  - "Número Cuarenta y Siete"
tipo: npc
clase: tienda
titulo: "ya no existe la piscina de cheddar"
donde:
  - "McDo"
hora: "toda la partida"
color_pelaje: "#C8453A"
color_secundario: "#FFD23F"
accesorio: "visera, cintillo con micrófono y una pantalla con tu número que nunca avanza"
voz_tono: 1.2
vida: 100
velocidad: 2.0
vision: 10
dano: 0
efecto: "local iluminado: refugio de 30 s mientras esperas el pedido"
efecto_duracion: 30
probabilidad: 1.0
da:
  - "bigmac: vida +40"
  - "papas: vida +18 o distraen al quiltro 8 s"
  - "piscina_de_cheddar: charco pegajoso de 3 m que deja lentas a las enemigas por 12 s"
  - "cajita: juguete al azar"
quita:
  - "lucas: entre 2 y 6 según el pedido"
  - "tiempo: 10 a 20 s de espera"
como_se_vence: "tener el número correcto y paciencia; si le gritas te manda al final"
frases:
  - "Buenas noches, ¿para servir o para llevar?"
  - "Número cuarenta y siete"
  - "¿Usted es el cuarenta y siete? Ah, no."
  - "Pase por la pantalla, por favor"
  - "La pantalla está mala, pase por la caja"
  - "Ya no existe la piscina de cheddar"
  - "Existe el vasito. El vasito es otra cosa."
  - "La máquina de helados está en limpieza"
  - "¿Agranda su combo por una luca?"
  - "¿Ese pelito es suyo o venía en la bandeja?"
  - "Estamos cerrando el salón, joven"
  - "Llevo tres turnos seguidos y ninguno es mío"
frases_ataque:
  - "¡Al final de la fila!"
  - "¡Número cuarenta y OCHO!"
  - "Si quiere un Wendy's, está al lado"
  - "Voy a trapear justo donde está parado"
frases_derrota:
  - "Ya, tome, su piscina. No la vio nadie."
  - "Se equivocó la cocina, llévese las dos"
  - "Me quedan cuatro horas de turno..."
---
# La Cajera del McDo — ya no existe la piscina de cheddar

## Quién es
La única persona sobria del mapa. Tranquila, amable, cansada. Vio de todo y nada le importa. Adentro hay luz, calor y olor a papas; afuera hay una jefa mirando por el vidrio, y ella igual te pregunta si agrandas el combo.

## Cómo se ve
Monita roja con visera, ojeras y una sonrisa de turno de noche. El local es la caja de luz más fuerte del centro: se ve desde 80 m. Las pantallas de pedidos parpadean y a veces muestran el nombre de alguien que ya se murió en la partida.

## Qué hace
1. **Caja abierta** (inicial): el local es refugio. Las enemigas no entran, pero se quedan pegadas al vidrio.
2. **Pedido**: elegir demora 2 s. Te da un número. El pedido sale entre 10 y 20 s después.

| Pedido | Precio | Qué hace |
|---|---|---|
| Bigmac | 5 lucas | vida +40, se come en 3 s quieto |
| Papas | 2 lucas | vida +18, o se le dan al quiltro y se distrae 8 s |
| Vasito de cheddar | 2 lucas | se le agrega al bigmac o a las papas: +10 de vida extra |
| Cajita | 4 lucas | papas chicas (+10) y un juguete al azar: linterna 30 s, pito que hace ruido a 25 m, o capa que no sirve para nada |
| Piscina de cheddar | 6 lucas | casi nunca hay. Ver abajo |

3. **Llamado**: grita un número. 70% es el tuyo. 30% grita el de al lado; si lo tomas igual, te llevas el pedido de otro y ese jugador lo ve.
4. **La piscina**: al pedirla contesta "ya no existe". Si insistes 3 veces con calma (una cada 4 s), 25% de que la saque de debajo del mesón. Una por partida. Se tira al suelo: charco de 3 m de radio, 12 s, enemigas al 50% de velocidad, jefas al 75%.
5. **Reto**: interactuar más de 5 veces en 3 s cuenta como gritar: al final de la fila y +10 s.
6. **Salón cerrado**: el refugio dura 30 s por jugador. Después trapea a tus pies hasta sacarte. Si llevas más de 30 s, una jefa puede romper la regla y entrar.
7. **Turno**: cada 90 s cierra 30 s para limpiar y la luz se apaga de un golpe. Ese es el momento feo.

**Números para programar**
- `efecto_id: refugio_mcdo` · `refugio: 30` · `turno: 90` · `limpieza: 30` · `espera_min: 10` · `espera_max: 20` · `prob_numero_bueno: 0.70`
- `piscina_insistir: 3` · `piscina_prob: 0.25` · `piscina_radio: 3` · `piscina_dura: 12` · `piscina_lento: 0.5` · `piscina_lento_jefa: 0.75`
- El reloj del turno se ve en la pantalla de pedidos.

## Cómo zafar
- Pide y espera al fondo: por el vidrio de adelante te ven.
- Que entre uno solo con la plata de todos. Si entran seis, el refugio se les acaba a los seis juntos.
- Si la luz parpadea dos veces, quedan 5 s de turno. Sal altiro.

## Qué te da o te quita
Te da la mejor comida del mapa, 30 s de paz y, si te portas bien, la piscina. Te quita plata y tiempo.

## Guiños
- Diciembre de 2023, Jadre: "pedimos la piscina de cheddar del mcdo pa untar los bordes". Mayo de 2025, Abdo, de luto: "ya no existe la piscina de cheddar". El tercer intento existe por ellos.
- Octubre de 2023, Tuto: "¡quiero mi vasito cheddar, weon!". Si Tuto pide el vasito, es gratis.
- Abril de 2025, Beals: "quiero bajonear cajita feliz de minecraft". A él la cajita siempre le sale con linterna.
- Mayo de 2025, Abdo, 1:20 AM: "bigmac porfavor". Lo de siempre.
- Si Ilabaca está en el local dice que va a comprarse un Wendy's y la cajera le cobra 1 luca más.
