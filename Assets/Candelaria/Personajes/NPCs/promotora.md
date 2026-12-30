---
id: promotora
nombre: La Promotora
apodos:
  - Últimos Cupos
  - Lista Gratis
tipo: npc
clase: mina
titulo: te escribo personalmente, igual que a todos
donde:
  - Candelaria
  - Rotonda Los Trapenses
  - Copec Trapenses
hora: desde el minuto 0 hasta que se le acaban los 3 cupos
color_pelaje: "#FF8A1F"
color_secundario: "#1B1B3A"
accesorio: visera fluorescente, tabla con la lista y un banano lleno de flyers y pulseras
voz_tono: 1.2
vida: 90
velocidad: 4.6
vision: 16
dano: 0
efecto: Te pone pulsera y tu poder recarga al doble de rápido, pero quedas de embajador y tienes 60 s para repartir 3 flyers
efecto_duracion: 60
probabilidad: 0.5
da:
  - "pulsera de embajador: el poder recarga al doble de rápido por 60 s"
  - "Embajador del mes: 60 s más de pulsera y el guardia de Candelaria te deja entrar una vez"
quita:
  - 15 s de poder bloqueado por cada flyer que no repartiste
como_se_vence: Pégale los tres flyers a otros antes de los 60 s; una enemiga también cuenta
frases:
  - Te escribo personalmente, como a los otros trescientos
  - Van quedando los ÚLTIMOS cupos
  - "Es gratis hasta las 23:30, y ya son las cuatro"
  - ¿Qué edad tienes? ¿Y tu amigo? ¿Y con zapatos?
  - Motiva a todos tus amigos, o quedas fuera
  - Tremenda fiesta, tremendo ambiente, tremenda fila
  - Me falta uno para cerrar la lista. Siempre me falta uno.
  - "Bar abierto de 22:00 a 22:05"
  - Tu perfil calza, el de él no
  - La pulsera no se saca. Nunca.
  - Estás en la lista, pero en otra lista
  - No te fallamos, este viernes de nuevo
frases_ataque:
  - ¡Felicitaciones, eres embajador!
  - Te faltan tres flyers, mi vida
  - Si no los repartes, te elimino del grupo
  - La letra chica estaba por atrás
frases_derrota:
  - Me quedé sin cupos. Esta vez de verdad.
  - Ya, los pongo en la lista de excepción
  - Voy a tener que escribirles personalmente
---

# La Promotora — te escribo personalmente, igual que a todos

## Quién es
Salió con trescientos flyers para una fiesta que terminó a las 23:30. Son las cuatro. Le quedan doscientos noventa y ocho.
Es simpatiquísima, se acuerda de tu nombre, te dice que quedan los últimos cupos y antes de que entiendas qué pasó tienes una pulsera y una meta de ventas. Es la única mina del mapa que te mejora el poder altiro. El detalle viene por atrás, en letra chica.

## Cómo se ve
- Monita naranja fluorescente, chaqueta azul oscuro, visera al revés. Rebota en los talones mientras habla.
- Tabla con una lista que llega hasta el suelo y se arrastra atrás de ella 1.5 m.
- Sonríe siempre con los mismos 32 dientes. No cambia la cara cuando te amenaza.
- Deja flyers tirados cada 10 m: sirven para seguirle la pista.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Reparte | parte la noche | camina entre dos puntos y le ofrece flyers a postes, autos y enemigas | 2.8 | jugador a 16 m |
| Te vio | jugador a 16 m, sin pulsera | trota al lado hablando sin parar. Va a tu ritmo, no te corta el paso | 4.6 | llega a 2 m, o pasan 8 s sin alcanzarte |
| Revisa el perfil | llega a 2 m | te mira de arriba abajo 1 s. 25 %: "no calzas con el perfil" y se va 60 s | 0 | pasa 1 s |
| Oferta | pasaste el perfil | muestra la pulsera 4 s. Aceptar es mantener interactuar 0.6 s. Le quedan 3 cupos para toda la partida | 0 | aceptas, dices que no o pasan 4 s |
| Embajador | aceptaste | recarga al doble de rápido por 60 s y 3 flyers en la mano, con cuenta regresiva a la vista de todos | 2.8 | repartes los 3 o se acaba el tiempo |
| Cobra la meta | se acabó el tiempo con flyers en la mano | aparece a 3 m con la tabla y te bloquea el poder 15 s por flyer | 6.0 | te cobró |
| Embajador del mes | repartiste los 3 | te saca una foto, 60 s más de pulsera y una entrada con el guardia de Candelaria (20 s de refugio) | 0 | pasan 2 s |
| Se aburre | se acabaron los 3 cupos | dice que ahora sí eran los últimos y se queda conversando con un poste | 0 | termina la partida |

**Qué pasa cuando pegas un flyer** (interactuar a 1.5 m)
| A quién | Qué pasa |
|---|---|
| otro jugador | el flyer pasa a ser problema de él, con el tiempo que quedaba. No recibe pulsera |
| otra mina, un servicio o el quiltro | cuenta como repartido y ya |
| enemiga | se queda leyendo 1.5 s, tiesa. Cuenta como repartido |
| Hartmann o Rena | se queda leyendo 1 s, dice "¿hasta las 23:30?" y sigue. Cuenta como dos |

**Números para programar**
- `efecto_id: embajador` · `pulsera_recarga_mult: 0.5` · `embajador_tiempo: 60` · `flyers: 3` · `castigo_por_flyer: 15` · `cupos_partida: 3`
- Con el perfume de la farmacia queda encantada 5 s sin ofrecer nada. Es su récord.
- No se puede devolver un flyer al mismo jugador que te lo pasó antes de 10 s.
- Un jugador puede juntar hasta 5 flyers ajenos. El castigo máximo es 60 s.
- Si te mueres con flyers en la mano, se caen al suelo y el primero que los pise se los lleva.

## Cómo zafar
1. Di que no. Se demora 4 s y no se enoja, solo te lo va a recordar.
2. Si aceptas, reparte altiro: un flyer a la tía de los completos, otro al chofer del Uber. Al poste no, que no cuenta.
3. Si te persiguen, guárdate uno. Un flyer en la cara vale 1.5 s de ventaja.
4. Cuidado con el amigo que se acerca muy simpático con la mano estirada.

## Qué te da o te quita
- **Te da:** poder a doble velocidad por 60 s, hasta 120 si cumples, y pase con el guardia de Candelaria.
- **Te quita:** hasta 45 s de poder por tus flyers (60 si además te enchufaron otros) y un par de amistades.

## Guiños
- Los mensajes de fiesta del grupo son siempre el mismo: te escriben personalmente, quedan los últimos cupos, es gratis hasta una hora que ya pasó y motiva a todos tus amigos.
- "Revisa el perfil" existe porque siempre hay un control más. Hubo hasta un embajador que quedó afuera de su propia fiesta.
- Si le pegas un flyer a Tfer responde "Favor no self promo en el grupo".
- Si Pablo la mira más de 3 s se ofrece de embajador solo y no gasta cupo.
