---
id: bartender
nombre: "El Bartender"
apodos:
  - "El de la Barra"
  - "Setenta Treinta"
tipo: npc
clase: tienda
titulo: "la última, y la jugamos al cachipún"
donde:
  - "Candelaria"
  - "Flannery's"
hora: "del minuto 0 al 3 en Candelaria, desde el 4 en Flannery's"
color_pelaje: "#6B4A86"
color_secundario: "#F4C542"
accesorio: "coctelera, paño al hombro y una moneda que nunca lanza"
voz_tono: 1.0
vida: 100
velocidad: 1.8
vision: 8
dano: 0
efecto: "piscola setenta treinta: 6 s de aguante infinito y después +35 de curadera de un viaje"
efecto_duracion: 6
probabilidad: 1.0
da:
  - "piscola: +25 de curadera y valentía por 20 s"
  - "piscola_70_30: aguante infinito 6 s, luego +35 de curadera"
  - "hielo: lanzable, hace resbalar a una enemiga 2 s"
quita:
  - "lucas: 6 si pierdes el cachipún"
  - "tiempo: 8 s de fila por persona"
como_se_vence: "ganarle al cachipún; si le ganas 3 veces seguidas cierra la barra"
frases:
  - "Voy, voy, un segundo"
  - "Ese estaba antes"
  - "¿Con hielo o con mucho hielo?"
  - "Son seis lucas la piscola"
  - "Dos por doce, está barato"
  - "¿La jugamos?"
  - "Cachi... pún"
  - "¿Muy cargada? El vaso venía así."
  - "Es la última. Esta sí."
  - "La promo era hasta las doce"
  - "El vaso es aparte"
  - "¿Quieres más pisco o más problemas?"
frases_ataque:
  - "¡Papel! Siempre saco papel. Menos ahora."
  - "Doble o nada, peludo"
  - "Me la estabas mirando"
  - "Paga no más"
frases_derrota:
  - "Ya, setenta treinta. No digas que fui yo."
  - "Me ganaste tres. Se cierra la barra."
  - "¿Quién le dio copete a este?"
---
# El Bartender — la última, y la jugamos al cachipún

## Quién es
Lento con todos, simpático con el que le conversa. No te hace descuento: te lo juega. Ganarle es la mejor noticia de la noche y también el comienzo de todos tus problemas.
Da risa hasta que te das cuenta de que lleva rato sirviéndole a alguien que no está.

## Cómo se ve
Monito morado con chaleco, cuatro mechones parados por el vapor y manos larguísimas. La barra lo alumbra desde abajo con luz violeta. Siempre está secando el mismo vaso. Hay un piso vacío al final de la barra con una piscola llena al frente: esa no se toca.

## Qué hace
1. **Secando** (inicial): no te pesca los primeros 3 s, aunque seas el único.
2. **Fila**: atiende de a uno, 8 s por persona. El que tenga más labia puede saltarse un puesto (una vez).
3. **Pedido**:
   - **Piscola normal**: 6 lucas de la vaca. +25 de curadera y valentía por 20 s.
   - **Hielo**: 1 luca. Se lanza a 10 m y deja un charco de 1.5 m por 6 s: la enemiga que pisa se cae 2 s.
   - **La jugamos**: cachipún al mejor de uno. Los dos eligen en 3 s; si no eliges, sacas piedra.
4. **Cachipún**: saca papel 45%, piedra 30%, tijera 25%. Empate: se repite.
   - Ganas: piscola setenta treinta gratis.
   - Pierdes: pagas las 6 lucas y te dan la normal. Sin plata, lavas vasos 10 s (quieto, pero nadie te ataca en la barra).
5. **Racha**: tres victorias seguidas del mismo jugador y se cierra la barra 90 s para todos. El grupo te lo va a sacar en cara.
6. **Setenta treinta**: 6 s de aguante infinito corriendo a 7.0 m/s; después sube 35 de curadera de golpe. Sobre 55 el monito se va para los lados, sobre 78 se tropieza y sobre 86 se va de waja.
7. **Se aburre**: al minuto 3 cierra Candelaria. Reaparece en Flannery's 60 s después.

**Números para programar**
- `efecto_id: setenta_treinta` · `aguante_inf: 6` · `vel_corriendo: 7.0` · `curadera: 35` · `curadera_normal: 25`
- `cachipun_papel: 0.45` · `cachipun_piedra: 0.30` · `cachipun_tijera: 0.25` · `racha_cierra: 3` · `cierre: 90`
- Dos setenta treinta en menos de 30 s: se suma la curadera y no el aguante.

## Cómo zafar
- Saca tijera. No siempre, pero más que otras cosas.
- El hielo cuesta 1 luca y salva vidas: siempre alguien tiene que comprar hielo.
- No te tomes la setenta treinta antes del control de los pacos.

## Qué te da o te quita
Te da aguante, hielo y una carrera gloriosa de 6 s. Te quita 6 lucas, 8 s de fila y la línea recta.

## Guiños
- Noviembre de 2023, Tfer: "hice cachipún con el bartender por más pisco. Gané". Es la escena entera. Si el monito es Tfer, el bartender no saca nunca piedra.
- Según Jadre, ese vaso ya venía cargado y terminó como en 70/30. De ahí sale el nombre de la especialidad.
- Mayo de 2025: Risv dice que 2 piscolas por 12 está barato y Prato lo baja a tierra: "6 lucas la piscola". Ese es el precio.
- "Eco, por la fila alcanzai 1 piscola", Risv, 2024. "Weones lentos los de la barra", Abdo, misma época.
- Camilo ("quiero piscolas baratas") paga 3. Pascal, el de las piscolas caras, paga 9 y le ponen paragüita.
