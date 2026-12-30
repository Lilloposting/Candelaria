---
id: cajero_pronto
nombre: "El Cajero del Pronto"
apodos:
  - "Piiip Piiip Piiip"
  - "Voy en un Segundo"
tipo: npc
clase: tienda
titulo: "un ítem cada seis segundos"
donde:
  - "Copec Trapenses"
  - "Pronto Copec"
  - "Copec Av. La Dehesa"
hora: "toda la partida"
color_pelaje: "#2F6FB0"
color_secundario: "#F26B3A"
accesorio: "polar con el cierre malo y un lector de código de barras que hace piiip tres veces"
voz_tono: 0.9
vida: 100
velocidad: 1.2
vision: 7
dano: 0
efecto: "cobra lentísimo: 6 s por cada cosa, y la caja no se puede apurar"
efecto_duracion: 6
probabilidad: 1.0
da:
  - "pan_con_queso: vida +15 y aguante +15, o 15 s de paz con el quiltro"
  - "aceite_de_oliva: botella lanzable, charco resbaloso de 2 m por 8 s"
  - "empanada: vida +20"
  - "bebida: aguante +40"
  - "cargador: batería +45"
quita:
  - "tiempo: 6 s por producto"
  - "lucas: entre 1 y 6 por producto"
como_se_vence: "llevar una sola cosa, o que otro apague la luz mientras tú eliges"
frases:
  - "Voy en un segundo"
  - "¿Junta puntos?"
  - "¿Con boleta?"
  - "Espérese que no me lee el código"
  - "Eso ya lo abrió"
  - "¿Va a pagar lo que se está comiendo?"
  - "Me quedan sin mayo los completos"
  - "El baño es con llave. La llave la tiene otro."
  - "¿El aceite es para freír o para ustedes?"
  - "Se cayó el sistema"
  - "Volvió el sistema"
  - "¿Efectivo o tarjeta? Es que no hay efectivo ni tarjeta"
frases_ataque:
  - "¡Oiga! ¡Eso no está pasado!"
  - "Uno a la vez, por favor"
  - "Se me cortó la luz... ¿se cortó la luz?"
  - "Tengo que llamar al supervisor"
frases_derrota:
  - "Ya, lléveselo. Yo cierro la caja a mano."
  - "¿Hace cuánto que está oscuro?"
  - "Mi turno terminaba a las dos..."
---
# El Cajero del Pronto — un ítem cada seis segundos

## Quién es
La Copec es el punto de encuentro del universo y él es la única caja. No es flojo, es minucioso. Pasa cada producto tres veces y mira la pantalla como si fuera la primera vez.
Afuera la bencinera está sola y con los tubos blancos zumbando. Mientras te cobra, por el vidrio ves pasar algo alto. Él no levanta la vista.

## Cómo se ve
Monito azul con polar, medio dormido, una mano siempre buscando el lapicero que tiene en la oreja. El local tiene luz blanca fría y un tubo que parpadea. Hay un interruptor grande al lado de la máquina de café, sin tapa, con un cartel: "NO".

## Qué hace
1. **Caja** (inicial): espera. Las estanterías están abiertas, cada uno saca lo que quiere (máximo 3 productos por jugador).

| Producto | Precio | Qué hace |
|---|---|---|
| Pan con queso | 1 luca | vida +15 y aguante +15; o se le da al quiltro (15 s de paz) |
| Empanada | 3 lucas | vida +20 |
| Bebida | 2 lucas | aguante +40 |
| Cargador | 3 lucas | batería +45 |
| Aceite de oliva | 6 lucas | se lanza a 10 m: charco de 2 m, 8 s, al que corre encima se cae 2 s |

2. **Cobra**: 6 s por producto, sin excepción. Suena piiip, piiip, piiip (ruido de 10 m).
3. **Se cae el sistema**: 20% de las veces por compra, +8 s. Nadie sabe por qué. Sí o sí fue el mods.
4. **Lo abrió antes de pagar**: se puede consumir un producto antes de pasar por caja. Cada vez, 50% de que te cache. Si te cacha, te cobra doble y grita (ruido de 25 m). Si no, igual lo pagas al final, pero ya te lo comiste.
5. **El interruptor**: mantener interactuar 2 s apaga el local por 20 s. Él no se da cuenta. Con la luz apagada, las enemigas ven solo 4 m adentro y los productos no se pueden cobrar. Se puede una vez cada 60 s.
   - Si alguien le echó aceite de oliva al interruptor, la luz queda apagada 40 s y el próximo que lo toque se resbala.
6. **Cajero automático**: al lado de la puerta. Suma 5 lucas a la vaca por jugador, una sola vez por partida. Demora 6 s de espalda a la calle, que es justo lo feo.
7. **Se aburre**: a los 20 s sin clientes se queda dormido parado. Hay que tocar el timbre (ruido de 15 m).

**Números para programar**
- `efecto_id: caja_lenta` · `por_producto: 6` · `prob_sistema: 0.20` · `sistema: 8` · `prob_cachado: 0.50` · `max_productos: 3`
- `luz_apagada: 20` · `luz_con_aceite: 40` · `luz_recarga: 60` · `vision_oscuro: 4` · `se_duerme: 20`
- `cajero_lucas: 5` · `cajero_tiempo: 6`
- No es refugio: aquí las enemigas sí entran. Se demoran 3 s en la puerta automática.

## Cómo zafar
- Una cosa por persona y en filas distintas de estación: tres Copec, tres cajas.
- Si entra una enemiga, apagar la luz y agacharse detrás de las bebidas.
- Poder Aceite de Pablo sobre el interruptor cuenta como aceite.

## Qué te da o te quita
Te da lo básico y barato cerca de la llegada del Uber. Te quita segundos justo cuando no los tienes.

## Guiños
- El aceite de oliva es la inversión más comentada del grupo. El cajero es inventado.
