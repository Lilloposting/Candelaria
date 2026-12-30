---
id: quiltro
nombre: El Quiltro
apodos:
  - Perrosky
  - Mitad y Mitad
  - El Cuico Pobre
tipo: npc
clase: ambiente
titulo: ladra tanto que no alcanza a morder
donde:
  - Callejón de Candelaria
  - Rotonda Los Trapenses
  - Copec Trapenses
  - Camino El Huinganal
hora: toda la partida
color_pelaje: "#C68642"
color_secundario: "#2E2A25"
accesorio: collar de cordel, una oreja parada y otra no, y una dentadura impecable
voz_tono: 1.15
vida: 60
velocidad: 7
vision: 18
dano: 0
efecto: Te ladra y le avisa a todas las enemigas a 30 m dónde estás; si le das comida se pone de tu lado
efecto_duracion: 12
probabilidad: 0.7
da:
  - "perro amigo entre 30 y 90 s: avisa si viene una enemiga por la espalda"
  - un ítem desenterrado al azar cuando se despide
quita:
  - la comida que lleves en la mano
  - el silencio
como_se_vence: Dale comida o quédate quieto 3 s y hazle cariño
frases:
  - Guau
  - Guau guau
  - "GUAU (traducción: buena)"
  - "Guau (traducción: ¿ese completo es para mí?)"
  - "Grrr (traducción: es mi rotonda)"
  - "Guau (traducción: ¿te vai a comer eso?)"
  - "Snif snif (traducción: Candelaria, piscola, empanada)"
  - "Auuuu (traducción: viene la del llavero)"
  - "Guau (traducción: yo vivo en Los Trapenses, ¿y tú?)"
  - "Guau guau (traducción: no muerdo, es que no me da el tiempo)"
frases_ataque:
  - ¡GUAUGUAUGUAUGUAU!
  - "GUAU (traducción: ¡AQUÍ ESTÁN, AQUÍ ESTÁN!)"
  - "Ñam (traducción: gracias)"
frases_derrota:
  - "Mmm (traducción: ahí, ahí, detrás de la oreja)"
  - "Guau (traducción: ya, somos amigos)"
---

# El Quiltro — ladra tanto que no alcanza a morder

## Quién es
Mitad pastor, mitad quiltro. Vive en la calle, pero la calle queda en Los Trapenses, así que técnicamente vive mejor que todos. Los vecinos lo reportan cada semana y cada semana sigue ahí, con mejor dentadura que cualquiera del grupo.
No le hace daño a nadie. Tiene un solo ataque, que es avisarle al mapa entero dónde estás. El mismo ladrido que te condena cuando no te conoce te salva cuando te quiere.

## Cómo se ve
- Perro mediano color miel, lomo oscuro, muy esponjoso y muy despeinado. Una oreja parada y la otra pensándolo.
- Dientes blanquísimos: en la oscuridad se ve primero la sonrisa.
- La cola dice todo. Baja: te está oliendo. Tiesa: va a ladrar en 1 s. Hélice: ya eres su amigo.
- Los globos de texto salen en idioma perro con la traducción entre paréntesis y letra más chica.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Vaga | parte la noche | trota de basurero en basurero, 4 s en cada uno | 2.0 | jugador a 18 m |
| Olfatea | jugador a 18 m | lo sigue a 4 m con la cola baja | 3.4 | pasan 4 s, o el jugador corre |
| Ladra | el jugador corrió, o terminó de olfatear y el jugador no lleva comida ni se quedó quieto | cola tiesa 1 s y después ladra cada 1.5 s a 3 m de distancia. Cada ladrido se oye a 30 m | 7.0 | pasan 12 s, le dan comida o le hacen cariño |
| Se lleva la comida | el jugador tiene comida en la mano y está a 2 m | se la saca de un salto y se arranca | 7.0 | 8 s; la entierra y vuelve a Vagar |
| Amigo | le dieron comida (interactuar), o el jugador se quedó quieto 3 s y lo acarició 2 s | lo sigue a 2 m por el tiempo de la tabla. Ladra una vez, sin que lo oiga nadie más, cuando hay una enemiga a 20 m a la espalda | 6.8 | se acaba el tiempo; desentierra un ítem al azar y se va |
| Se asusta | explota algo, cae una chancla a menos de 5 m o suena el grito del celular | cola entre las patas, se esconde bajo el auto más cercano | 7.0 | pasan 10 s |
| Se aburre | 15 s sin jugadores cerca | se da tres vueltas y se echa | 0 | jugador a 18 m |

**Qué le das**
| Qué | Qué pasa |
|---|---|
| completo, empanada o torta vasca | amigo 90 s |
| cariño (5 s en total, gratis) | amigo 45 s |
| vienesa sola | amigo 30 s |
| pan con queso | 15 s de paz: ni ladra ni te sigue |
| papas | se distrae 8 s |
| mayo o migas en las patas | te sigue el rastro desde 30 m, sin preguntar |

**Ronda de perros** (10 % por partida, una sola vez, después del minuto 6)
| Paso | Qué pasa |
|---|---|
| 1 | baja neblina en 40 m y se apagan los faroles por 3 s |
| 2 | se oyen cuatro ladridos, uno de cada lado |
| 3 | llegan cuatro quiltros corriendo a 7.0 hacia los jugadores |
| 4 | al que corre lo rodean y le ladran 12 s; al que se queda quieto 3 s lo huelen y siguen de largo |
| 5 | se van a los 25 s y queda un ítem en el suelo donde estaba la neblina |

**Números para programar**
- `efecto_id: ladrido` · `ladrido_radio: 30` · `ladrido_cada: 1.5` · `ladrido_duracion: 12` · `amigo_duracion: 90 / 45 / 30`
- Daño siempre 0. Si alguien le pega, no pierde vida: llora, y al que fue ningún perro le hace caso en toda la partida.
- El helado también se lo lleva, pero no se hace amigo por eso: se arranca feliz.
- El ladrido manda sobre los pasos: la Hartmann corre donde él ladra, no donde estás tú. Amárralo a tu plan.
- La Rena se detiene 2.5 s a saludarlo cada vez que se cruzan. Entre los dos se entienden.
- Despierta a la Vieja en Bata si ladra a menos de 16 m de su puerta.

## Cómo zafar
1. No corras cuando te esté oliendo. Quédate quieto y hazle cariño: son 5 s y ganas un perro.
2. Si vas con un completo en la mano, o se lo das o te lo saca. Dáselo.
3. Si ya está ladrando, córrete del lugar: las enemigas llegan al ladrido, no a ti.
4. En la reja vale oro: alguien lo hace ladrar en la otra esquina y la Hartmann parte para allá.

## Qué te da o te quita
- **Te da:** ojos en la espalda entre 30 y 90 s y un regalo con tierra.
- **Te quita:** la comida y la calma.

## Guiños
- "Perro que ladra no muerde. Y este perro no muerde de tanto ladrar": Palacios a Abdo, octubre de 2023. Es la ficha entera en dos líneas.
- "Mitad pastor, mitad quiltro" y "cuico pobre de Los Trapenses" son de Jadre presentando a un perro (septiembre de 2024). Agregó que también era mitad Risv, y nadie revisó la suma. Si Risv está cerca, el quiltro parte directo como Amigo.
- "Cuidado con la ronda de perros" es la advertencia de Vicho jugando zombies (mayo de 2023). Aquí también hay que hacerle caso. Si Vicho está vivo, lo dice en un globo 5 s antes de que baje la neblina.
