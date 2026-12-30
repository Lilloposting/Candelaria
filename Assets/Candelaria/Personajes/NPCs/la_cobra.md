---
id: la_cobra
nombre: La Cobra
apodos:
  - Vaquita
  - Favor Transferir
tipo: npc
clase: mina
titulo: son doce lucas y falta uno
donde:
  - Copec Trapenses
  - Pronto Copec
  - Paseo Los Trapenses
  - Plaza San Enrique
hora: desde el minuto 1
color_pelaje: "#4CAF50"
color_secundario: "#F6F1D1"
accesorio: capucha de cobra hecha de boletas y una calculadora colgando del cuello
voz_tono: 1.05
vida: 100
velocidad: 5.6
vision: 20
dano: 0
efecto: "Te embarga el poder hasta que se pague la vaquita: 12 lucas de la vaca si estás solo, y menos mientras más se anoten"
efecto_duracion: 40
probabilidad: 0.45
da:
  - "vaquita completa: recarga el poder y cura 15 a cada anotado"
  - "ronda de chelas: si se anotan todos los vivos, cura 30 a cada uno"
quita:
  - entre 1 y 12 lucas de la vaca, según cuántos se anoten
  - el poder del que quedó sin pagar por 40 s
como_se_vence: Junta gente y paguen entre varios; solo sale caro
frases:
  - Sssson doce lucas
  - Falta uno. Siempre falta uno.
  - ¿Quién comió dos? Porque aquí alguien comió dos
  - Hagan una vaquita, rápido
  - Favor transferir, carita feliz
  - Yo ya puse. Puse la idea.
  - Mándame el comprobante. No, uno que se vea.
  - Confirma si vienes. Confirma si comes. Confirma.
  - Te anoté. Después vemos si querías.
  - Punto de encuentro, la Copec
  - Las chelas iban a sobrar y se acabaron
  - Acepto efectivo, transferencia y tu poder
frases_ataque:
  - ¿Cómo que mañana me transfieres?
  - Embargado, mi vida
  - Con interésssss
  - ¡Vuelve, que te toca el hielo!
frases_derrota:
  - Por fin cuadró la cuenta
  - Me falta una luca... no, estaba yo sin anotar
  - Ya, esta la pongo yo. Mentira.
---

# La Cobra — son doce lucas y falta uno

## Quién es
Compró hielo una vez, en 2023, y desde entonces está juntando la plata. Nadie recuerda qué se compró. Ella sí: tiene la lista.
Se desliza, no camina, y silba la ese. Tiene una regla simple y bien chilena: si pagan entre todos sale una nada; si pagas solo, te sale caro. El juego entero se trata de que nadie quede solo, y ella es la única que lo cobra.

## Cómo se ve
- Monita verde, larga y flexible, que se mueve en curvas. Pelaje cortito que brilla como escama, pero es peluche.
- La capucha se arma con boletas. Mientras más enojada, más se abre, hasta 1 m de ancho.
- Lentes de contadora en la punta de la nariz y calculadora con sonido. Cada tecla se oye a 8 m.
- Se anuncia con un "sssss" largo que se escucha a 15 m, siempre por el oído del lado donde viene.

## Qué hace
| Estado | Entra cuando | Qué hace | Velocidad | Sale cuando |
|---|---|---|---|---|
| Saca la cuenta | parte la noche | da vueltas en ocho sumando en voz alta | 2.2 | ve a un jugador a 20 m |
| Se desliza | vio a un jugador | va en zigzag hacia el que está más solo | 5.6 | llega a 2 m, o lo pierde por 10 s |
| Vaquita | llegó a 2 m | abre la lista con el nombre de ese jugador. Dura 12 s y se anota cualquiera que interactúe a menos de 8 m. De la vaca salen 12 lucas divididas por los anotados, redondeado para arriba | 0 | pasan 12 s, o se anotaron todos los vivos |
| Cobra | se cerró la lista | lo descuenta de la vaca. Si no alcanza, el dueño de la lista paga con un ítem; si no tiene nada, queda debiendo | 0 | pagaron todos, o faltó alguien |
| Mañana te transfiero | el jugador aprieta el botón "mañana te transfiero" durante la Vaquita | moneda: 50 % se la cree y se va; 50 % la capucha se abre entera y pasa a Embargo | 0 | altiro |
| Vuelve con interés | se creyó la excusa | 30 s después reaparece donde esté el mismo jugador, con 4 lucas más. Máximo dos vueltas y 20 lucas | 6.2 | llega a 2 m |
| Embargo | alguien quedó debiendo o la excusa falló | le cuelga una boleta en la espalda: sin poder por 40 s. Se levanta antes si cualquiera paga su parte tocándolo a 1.5 m | 0 | pasan 40 s o le pagan |
| Se aburre | nadie aparece en 60 s | se enrolla en un poste y repasa la lista desde 2023 | 0 | jugador a 20 m |

**Cuánto sale**
| Anotados | Sale de la vaca |
|---|---|
| 1 | 12 lucas |
| 2 | 6 |
| 3 | 4 |
| 4 | 3 |
| 6 | 2 |
| 12 o más | 1 |

**Números para programar**
- `efecto_id: embargo_poder` · `embargo_duracion: 40` · `vaquita_total: 12` · `vaquita_tiempo: 12` · `vaquita_radio: 8`
- `excusa_exito: 0.5` · suma 0.05 por cada punto de labia sobre 3 y resta 0.05 por cada punto bajo 3.
- `interes: 4` por vuelta · un ítem cualquiera vale 4 lucas.
- Vaquita completa: recarga entera y 15 de vida a cada anotado. Si se anotaron todos los vivos (mínimo 3), la curación es de 30.
- Una vaquita por jugador por partida.
- Con el perfume de la farmacia queda encantada 5 s y le rebaja 4 lucas a la vaquita que esté abierta.
- Las lucas son la plata de mentira de la vaca, la misma con que se paga el Pronto y el Uber. Por eso conviene que se anoten todos.

## Cómo zafar
1. Grita para que se anoten. Con cuatro anotados son 3 lucas y encima salen con el poder recargado.
2. Si estás solo, corre: ella va a 5.6 y tú a 6.4. El zigzag la demora más todavía.
3. La excusa sirve si tienes labia. Si tienes poca, es donar el poder por 40 s.
4. Si ves a un amigo con la boleta colgando, tócalo y paga. Te va a deber una, y eso también se cobra.

## Qué te da o te quita
- **Te da:** poder recargado y vida, siempre que alguien más se ponga.
- **Te quita:** lucas, un ítem o el poder por 40 s.

## Guiños
- La lista crece en pantalla igual que en el grupo: "Vaquita:" y abajo los nombres copiados y pegados con uno más cada vez (marzo de 2024). Los apodos salen en el orden en que se anotan.
- "Hagan una vaquita, rápido" es de Lillo y "Favor transferir :)" es de Abdo.
- Si Ian está a menos de 8 m y no se anota, ella le pregunta y él responde "Confirmo en breve".
- "Las chelas iban a sobrar y se acabaron": Abdo ya lo había dicho mejor ese mismo día.
- Si Pablo se anota, la lista la pasa a administrar él: los segundos de la Vaquita suben a 18 y la Cobra lo mira con respeto.
