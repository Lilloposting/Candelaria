---
id: ninja_pudahuel
nombre: "El Ninja del Buzo"
apodos:
  - "El Ninja"
  - "Personaje Nuevo"
tipo: npc
clase: enemiga
titulo: "rapidísimo, en cámara lenta"
donde:
  - "Pumptrack"
  - "Estero Las Gualtatas"
  - "El cerro"
  - "Parque Las Pataguas"
hora: "desde el minuto 3"
color_pelaje: "#1E1E28"
color_secundario: "#D7263D"
accesorio: "cintillo rojo y buzo negro con un hoyo en la rodilla"
voz_tono: 0.75
vida: 120
velocidad: 8.5
vision: 30
dano: 18
efecto: "patada voladora en cámara lenta: te bota y te manda 5 m para atrás"
efecto_duracion: 2.5
probabilidad: 0.5
da:
  - "cintillo_ninja: velocidad por 1.25 durante 15 s"
  - "alianza: pelea 20 s contra la enemiga más cercana"
quita:
  - "vida: 18 por patada"
  - "nervios: cada vez que pestañeas está más cerca"
como_se_vence: "mirarlo fijo entre dos personas por 5 s, o hacerle una reverencia a 3 m sin dejar de mirarlo"
frases:
  - "..."
  - "Hiaaaaaaaaaaaaaaaa"
  - "Estoy yendo rápido"
  - "No parpadees, hermano"
  - "Vine caminando. No preguntes desde dónde."
  - "Técnica secreta: la patada que llega mañana"
  - "Lo que viste fue el tráiler"
  - "La sombra no paga micro"
  - "Respeta el buzo"
  - "Entrené en el patio"
frases_ataque:
  - "Ya... casi... llego..."
  - "¡Personaje desbloqueado!"
  - "Esto te va a doler el jueves"
  - "HIAAA (en cámara lenta)"
frases_derrota:
  - "Se me cortó el buzo, wn"
  - "Me estaban mirando, así no vale"
  - "Bien peleado. Te ganaste el cintillo."
---
# El Ninja del Buzo — rapidísimo, en cámara lenta

## Quién es
Leyenda urbana que llegó caminando, solo, de noche y con buzo. Si lo miras, está suspendido en el aire tirando una patada voladora lentísima, y te cagas de la risa. Si dejas de mirarlo, está al lado tuyo.
Es el mejor peleador del mapa y él lo sabe. Con respeto se pone de tu lado.

## Cómo se ve
Monito negro flaco y largo, cintillo rojo con las puntas flotando como si hubiera viento (nunca hay viento). Cuando lo miran queda congelado en poses de película: patada, grulla, agachado detrás de un poste que no lo tapa. Ojos blancos, sin pupila, lo único que se ve en lo oscuro.

## Qué hace
Regla madre: el juego revisa 10 veces por segundo si **algún** jugador vivo lo está mirando (dentro de 35 grados del centro de su vista, a menos de 40 m y sin pared de por medio).
1. **Acecha** (inicial): quieto en una zona oscura. Elige víctima a menos de 30 m, de preferencia la que va última del grupo.
2. **Mirado**: se mueve a 0.2 m/s, en cámara lenta, con música épica bajita. No puede hacer daño.
3. **No mirado**: avanza a 8.5 m/s directo a la víctima, sin sonido de pasos. Se detiene siempre a 1.8 m.
4. **Patada**: si llega a 1.8 m, espera 0.7 s (suena un "hiaaa" al oído de la víctima). Si en ese rato alguien lo mira, queda congelado en el aire. Si no, 18 de daño, la víctima vuela 5 m y queda botada 2.5 s.
5. **Pose**: después de pegar hace una pose 3 s y no se mueve, aunque nadie lo mire. Es la ventana para arrancar.
6. **Se aburre**: si pasan 40 s sin conectar una patada, o la víctima entra a una zona con luz de local, se va y reaparece a los 60 s en otro lugar de su lista.

**Números para programar**
- `efecto_id: patada_lenta` · `mirada_angulo: 35` · `mirada_rango: 40` · `vel_mirado: 0.2` · `vel_no_mirado: 8.5` · `alcance: 1.8` · `aviso: 0.7`
- `empuje: 5` · `botado: 2.5` · `pose: 3` · `aburrimiento: 40` · `reaparece: 60`
- Los jugadores que maneja la máquina también cuentan como mirada. Los muertos no.

## Cómo zafar
- **Turno de vigilancia**: uno mira para atrás mientras el otro avanza. Solo, camina de espaldas (3.4 m/s): llegas, pero lento.
- **Vergüenza**: dos jugadores mirándolo a la vez 5 s seguidos y se tropieza. Suelta el cintillo y se va el resto de la partida.
- **Reverencia**: mirándolo, a menos de 3 m, mantener interactuar 2 s. La acepta el 70% de las veces (100% si nadie del grupo le ha pegado). Aceptada = aliado: pelea 20 s con la enemiga más cercana, 18 de daño por patada, y contra una jefa la frena 6 s en vez de hacerle daño.
- La luz de los locales y del control de los pacos no la pisa.

## Qué te da o te quita
Te da el cintillo (velocidad por 1.25 durante 15 s, un uso) o una pelea a tu favor. Te quita 18 de vida por patada y la capacidad de caminar mirando para adelante.

## Guiños
- "Desbloqueé personaje nuevo" es como Tuto presenta a cualquiera que conoce. La cámara lenta es un chiste del grupo.
- Primera vez que alguien lo ve en la partida, sale el aviso "Personaje nuevo desbloqueado".
