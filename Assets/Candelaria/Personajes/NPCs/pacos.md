---
id: pacos
nombre: "Los Pacos"
apodos:
  - "El Control"
  - "Carabineros, con respeto"
tipo: npc
clase: autoridad
titulo: "parando al frente del Vivo"
donde:
  - "Av. José Alcalde Délano"
  - "Av. El Rodeo"
  - "Rotonda Los Trapenses"
hora: "desde el minuto 2"
color_pelaje: "#3F6B4A"
color_secundario: "#D8F000"
accesorio: "chaleco reflectante, conos naranjos y una pistola de velocidad más grande que él"
voz_tono: 0.8
vida: 200
velocidad: 5.6
vision: 25
dano: 0
efecto: "control: te hacen caminar derecho; si fallas, parte o vuelta en el furgón"
efecto_duracion: 12
probabilidad: 0.85
da:
  - "pase: 90 s sin que te vuelvan a parar"
  - "zona con luz: las enemigas comunes no entran a 12 m del control"
quita:
  - "lucas: parte de 4 por correr en zona pistoleada"
  - "tiempo: 12 s de furgón si no tienes con qué pagar"
como_se_vence: "no se vence: se pasa caminando, se rodea por un pasaje o se aprueba la prueba"
frases:
  - "Buenas noches, joven. ¿De dónde viene?"
  - "¿Cuánto tomó?"
  - "Una cerveza dicen todos"
  - "Carabineros, joven. Con respeto."
  - "¿Venía apurado?"
  - "Camine derechito hasta el cono"
  - "Ese no es el cono"
  - "¿Usted anda a pie y aun así venía rápido?"
  - "Sople. No, sople. No aspire."
  - "Circule, circule"
  - "¿Todos esos son amigos suyos?"
frases_ataque:
  - "¡A ver, a ver, el que va corriendo!"
  - "¡Joven! ¡El peludo!"
  - "Marcó veintitrés por hora, joven"
  - "Acompáñeme al furgón un ratito"
frases_derrota:
  - "Ya, siga no más. Con cuidado."
  - "Dio negativo... se echó a perder la máquina"
  - "Se nos fue por el pasaje"
---
# Los Pacos — parando al frente del Vivo

## Quién es
Una pareja de monitos con conos, furgón y mucha paciencia. No son malos ni buenos: son un trámite. El problema es hacer un trámite curado y con una jefa a media cuadra.
Lo que da miedo es la baliza al fondo de la calle cuando ya vienes corriendo.

## Cómo se ve
Dos monitos verdes del mismo porte, uno serio y uno que se ríe. Chaleco reflectante que alumbra cuando le llega luz, seis conos en la calle, un furgón con baliza verde que se ve desde 60 m. La pistola de velocidad hace "piiip" cuando te apunta.

## Qué hace
Son dos: el Uno (lleva la pistola) y el Dos (hace la prueba). Al armarse el control, a todos los jugadores les llega un aviso de chat: "pacos en el vivo" (o el lugar que sea).
1. **Control armado** (inicial): zona de 12 m de radio con luz. El Uno barre la calle con un cono de 25 m de largo y 30 grados, girando de lado a lado cada 6 s.
2. **Pistolea**: si alguien cruza el cono a más de 5 m/s suena el "piiip". Desde ahí hay 0.8 s para ponerse a caminar. Si no, detecta.
3. **Persigue**: el Uno corre a 5.6 m/s hasta 30 m del control. Más allá se devuelve resoplando. Si alcanza al jugador a 1.5 m, lo trae de vuelta.
4. **Prueba**: hay que caminar 5 m por una línea en menos de 8 s sin salirse más de 0.6 m. La línea se mueve en la pantalla según tu curadera (hasta 55 no se mueve; sobre 55 se corre 0.5 m para los lados).
   - Pasa: pase por 90 s y un "siga no más".
   - Falla: parte de 4 lucas de la vaca. Sin plata, 12 s dentro del furgón (invulnerable, pero mirando por la ventana cómo se van los amigos) y sale al lado de los conos.
5. **Le toca a la jefa**: si la Rena entra a la zona, también la controlan: 8 s quieta buscando el carnet en la cartera. Una vez por control.
6. **Se aburre**: a los 150 s levantan los conos y se van a otro punto de la lista. 45 s después llega el aviso nuevo.

**Números para programar**
- `efecto_id: control_policial` · `zona_radio: 12` · `cono_largo: 25` · `cono_angulo: 30` · `vel_limite: 5.0` · `gracia: 0.8`
- `persigue_max: 30` · `linea_largo: 5` · `linea_tiempo: 8` · `linea_margen: 0.6` · `parte: 4` · `furgon: 12` · `pase: 90` · `frena_jefa: 8`
- Los golpes no les hacen nada. Empujar a uno equivale a fallar la prueba.
- Si alguien lleva mota, o anda volado, la huelen a 10 m y lo mandan directo a la prueba.

## Cómo zafar
- Caminar. A 3.4 m/s la pistola ni se entera. El control se cruza en unos 7 s caminando.
- Rodear por un pasaje: el cono solo mira la calle.
- Con más de 55 de curadera, tómate un agua (−25) o el suero de la farmacia antes de la línea.
- Traer a la Rena al control a propósito es la mejor jugada de la partida. Hay que llegar caminando, eso sí.

## Qué te da o te quita
Te da 90 s de pase, una zona con luz donde no entran las enemigas comunes y 8 s de Rena detenida. Te quita 4 lucas o 12 s.

## Guiños
- "Pacos en el vivo" es el aviso más repetido del grupo: Maluk, Jadre, Lillo, Pablo y Prato lo mandaron entre 2023 y 2024, siempre el mismo lugar. Por eso el control parte ahí el 50% de las veces.
- Julio de 2023: Maluk avisa "pacos frente al vivo" y Risv lo corrige: "Carabineros*". De ahí sale la frase del Uno.
- Noviembre de 2023: Prato escribe "pacos en el vivo" y Abdo contesta "Pratos en el vivo". Si el que cae en el control es Prato, el aviso de chat dice eso.
- Marzo de 2024: Vicho avisa que están pistoleando y Abdo pregunta "¿piscoleando?". Uno de cada cinco avisos sale escrito así.
- Marzo de 2023, Jadre: "misión de hoy: decirle al paco, hoy no cometí un crimen". Si Jadre pasa la prueba, sale el logro "Hoy no cometí un crimen".
