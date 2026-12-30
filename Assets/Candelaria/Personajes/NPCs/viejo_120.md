---
id: viejo_120
nombre: El Viejo de 120
apodos:
  - Don Centenario
  - El del Bastón
  - Don Eterno
tipo: npc
clase: enemiga
titulo: nació antes que La Dehesa y te quiere pegar
donde:
  - Copec Trapenses
  - Rotonda Los Trapenses
  - Av. La Dehesa
hora: desde el minuto 2
color_pelaje: "#D9D9D9"
color_secundario: "#7A1F2B"
accesorio: boina, bastón de roble, medalla del Centenario y guantes de box de cuero café
voz_tono: 0.75
vida: 120
velocidad: 1.1
vision: 12
dano: 40
efecto: Te reta a duelo y tira tres combos lentísimos que te mandan a volar 6 m; pegarle no sirve, lo mejora
efecto_duracion: 2
probabilidad: 0.35
da:
  - "medalla del Centenario: el próximo paco, segurito o guardia te deja pasar"
  - "respeto: 10% menos de daño por el resto de la partida"
quita:
  - 40 de vida por combo
  - 15% de velocidad por 10 s, de pura vergüenza, si le pegas
como_se_vence: No le pegues; esquiva los tres combos y se queda dormido parado
frases:
  - ¿Dónde ibai?
  - Ponte en guardia, mocoso
  - Tengo ciento veinte años y me sobran dientes. Dos.
  - Cuando yo llegué, esto era puro cerro
  - En mis tiempos se peleaba de corbata
  - Mi bastón es más viejo que tu calle
  - A mí me enseñó a pelear uno que peleaba con sable
  - No me ayudes a cruzar. Crúzate tú.
  - En mis tiempos la disco era una fogata
  - Estoy calentando. Llevo desde 1912 calentando.
  - Yo a La Rotonda la conocí derecha
  - Tú tienes cara de que te acuestas tarde
frases_ataque:
  - ¡Este se llama Rancagua!
  - Ahí te va... ahí te va... ahí te va...
  - ¡El segundo es más rápido!
  - ¡Por el Centenario!
frases_derrota:
  - Buen juego de piernas. Mejor que el de tu bisabuelo.
  - Voy a cerrar los ojos un ratito...
  - Zzzz... y no te vayas... zzzz
---

# El Viejo de 120 — nació antes que La Dehesa y te quiere pegar

## Quién es
Nadie sabe la edad exacta, porque el que la anotó ya no está. Son como ciento veinte. Anda de boina, camina a un kilómetro por hora y está buscando con quién pelear desde el Centenario.
Es un caballero: te reta, te espera, te avisa cada combo. El asunto es que si uno te llega, aterrizas en la otra cuadra. Y arrancar no sirve mucho, porque uno corre, dobla, mira para atrás, no hay nadie, y cuando mira para adelante está él.

## Cómo se ve
- Monito gris chico y encorvado, pelaje ralo con remolinos, cejas que le tapan los ojos y que se levantan solo para pelear.
- Bastón de roble que cambia por los guantes en una animación de 1.5 s. Lo cuelga del aire. No se cae.
- Medalla del Centenario que brilla antes de cada combo: el destello es el aviso.
- Le suenan todas las articulaciones. "Crac, crac" a 12 m a la redonda. Cuando el crac para, preocúpate.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Pasea | parte la noche | da la vuelta al estacionamiento. Se demora 6 minutos | 1.1 | jugador a 12 m |
| Desafío | jugador a 12 m | apunta con el bastón, dice la frase y dibuja un círculo de 5 m de radio en el suelo | 0 | el jugador entra al círculo, o se aleja a más de 15 m |
| ¿Dónde ibai? | el jugador se arrancó y lleva 8 s sin verlo | aparece parado 9 m delante de él, de espaldas, y se da vuelta despacio. Máximo 2 veces por partida | 0 | pasa 1 s y vuelve a Desafío |
| Duelo | jugador dentro del círculo | se pone los guantes 1.5 s y tira tres combos: avisos de 2.0, 1.6 y 1.2 s, con 1.5 s entre cada uno | 0 | tiró los tres, o el jugador salió del círculo |
| Combo | se acabó el aviso | golpe en un cono de 2.2 m y 90 grados: 40 de daño, lanza 6 m, aturde 2 s | 0 | altiro |
| Siesta | falló los tres combos | se queda dormido de pie, roncando. Se le puede sacar la medalla del pecho (interactuar 1.5 s) | 0 | pasan 20 s, o alguien corre a menos de 5 m |
| Mal despertar | lo despertaron corriendo | un solo combo sin destello, con 0.8 s de aviso, y se vuelve a dormir | 0 | altiro |
| Cosquillas | recibe cualquier golpe o poder | no le hace nada: recupera 20 de vida y el próximo combo pega 10 más (máximo 60). Al que le pegó le da vergüenza: 15 % menos de velocidad por 10 s | 0 | altiro |

**Números para programar**
- `efecto_id: combo_centenario` · `combo_dano: 40` · `combo_max: 60` · `combo_avisos: 2.0 / 1.6 / 1.2` · `circulo_radio: 5`
- Es inmune a todo el daño. Su vida de 120 es la edad, no una barra: solo sube.
- Si entran varios al círculo, elige al más alto.
- La medalla del Centenario se usa una vez: con los pacos vale como pase de 90 s, con el segurito como seña correcta y con el guardia de Candelaria como timbre. El que la recibe la mira, te mira, la mira y dice "pase, don".
- Se duerme una vez por partida. Después despierta contento y saluda, ya no pelea.

## Cómo zafar
1. No le pegues. De verdad: cada golpe lo deja mejor.
2. Quédate en el círculo y córrete para el lado cuando brille la medalla. Son tres.
3. Cuando ronque, saca la medalla **caminando**.
4. Si no quieres pelear, camina hacia él y pasa por el lado sin entrar al círculo. Si corres, te va a esperar más adelante.

## Qué te da o te quita
- **Te da:** la medalla del Centenario y respeto (10 % menos de daño toda la partida).
- **Te quita:** 40 de vida por combo y la frente en alto si le pegas.

## Guiños
- El combo se llama Rancagua porque le gusta el rodeo.
- Si gana, no celebra. Te ayuda a pararte y te vuelve a retar.
