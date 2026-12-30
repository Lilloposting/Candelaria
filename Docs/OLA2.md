# Ola 2: plan, celular y más cosas en el camino

Pedido del dueño (30-12): "un boton de listo, una animacion de todos borrachos saliendo de la disco y sale el objetivo de volver a tu casa y todos votan a donde quieren ir, pueden ir al macdo y asi hasta cumplir el final ... en el camino si alguno ve el maco dice que va a ir y marca con un waypoint y los demas lo ven". "agrega mas eventos items y minigames en el camino, cosas de nosotros del chat. Mas formas de despertar si te duermes, que si te quedas sentado mucho tiempo quieto te quedas dormido y un amigo te tiene que despertar." "pablo tiene caleta de plata pero toda en dolares y solo sirven para apostar en un casino del celular pero con eso no puedes pagar un uber es plata inutil nomás." "te pueden despertar con un beso de la vieja o con una chela."

Reglas en `DISENO.md` (Sueño, Noqueado y fantasma, Celular) y `FINALES.md` (Antes de salir, El plan y los puntos en el mapa).

## Sala (`Nucleo/Sim/Ola2`)
- `ModuloPlan`: votación al salir (15 s) y durante la noche, el plan, puntos de cada uno, respuestas "voy"/"paso", sugerencia al ver un lugar conocido, los amigos de la máquina también votan y marcan.
- `ModuloCelular`: casino en dólares (avioncito, ruleta, tragamonedas; todo se decide en la sala), prestar dólares, llamar para despertar, Instagram y Tinder con invitación de una mina, batería.
- `ModuloDespertar`: todas las maneras de despertar de `DISENO.md` que no sean de otro módulo.
- `ModuloFavores`: los personajes del camino **te piden cosas y si se las das te dan algo**. Pedido del dueño: "los npc te pueden pedir cosas y si se las das te dan beneficios, items o bonificaciones".
  - En cada run 5 a 7 personajes tienen un antojo (globo con el dibujo de lo que quieren): una chela, un completo, fuego, agua, lucas, batería, una firma, que le lleves algo a otro, que le aguantes el bolso, que le saques una foto, que le digas la hora.
  - Se cumple con E y el objeto en la mano (o llevando el encargo). Nadie obliga: si los ignoras, sigues tu camino y a lo más te tiran una frase.
  - A cambio dan algo de su estilo: un item, lucas, vida, menos sueño, el poder cargado, un dato (dónde hay lucas o qué casa está abierta), un atajo, que te acompañen un rato, que distraigan a los pacos o que te despierten una vez si te duermes. Siempre vale más que lo que pidieron.
  - Los que ya son enemigos también pueden pedir: si cumples, te dejan tranquilo toda la noche (el choro de la Copec por un completo, la vieja en bata por sus chanclas, el Funado porque lo escuches 10 s sin grabarlo, el Monje porque le digas que su viejo es choro).
  - Hay cadenas cortas: el guardia quiere un café, el del café quiere sencillo, y así. Máximo 3 pasos.
  - Los amigos de la máquina avisan: "ese quiere una chela". Cuenta como parada.
  - Tabla `Favores` por id de npc: qué pide, frase, qué da, frase de gracias. Mínimo 24 personajes con favor propio, sacados de sus fichas.
- Personajes nuevos con conducta propia: `el_regador` (en `ModuloExtras`) y `el_wajeado` (en el hub).
- `ModuloExtras`: 12 o más eventos y encuentros nuevos sacados del chat que no estén en `ENCUENTROS.md`, y 10 o más items nuevos con efecto.
## Vista (`Vista/Ola2`)
- `SistemaFavores`: globo con el dibujo de lo que pide cada personaje y el premio que salta cuando cumples.
- `SistemaPlan`: puntos en el mundo (columna de luz con nombre, icono y distancia), brújula, votación, respuestas rápidas.
- `SistemaCelularExtra`: apps Casino, Instagram, Tinder y Llamar, enchufadas al celular de la interfaz.
- `SistemaSalida`: la animación de todos borrachos saliendo de la disco y el objetivo.


Lo que se mandan la sala y la vista está en `OLA2_MENSAJES.md`.

---

# Sala: detalle final con números
Hecho en `Nucleo/Sim/Ola2`, probado en `PruebaOla2.cs`. Los números viven como constantes al principio de cada módulo.

## ModuloPlan — ¿dónde vamos?
- Al partir la noche se abre una votación de **15 s**; las demás duran **12 s**. Si ya votaron todos los jugadores, cierra a los 2,5 s. El voto de un jugador vale 2 y el de un amigo de la máquina 1; empate, gana lo que pidió primero un jugador. Votar vacío es "cada uno a la suya".
- Durante la noche cualquiera propone otro destino (celular con batería, **40 s** desde la votación anterior).
- **Plan cumplido**: la mitad de los jugadores a menos de 22 m. Al que llegó y venía de más de 40 m le baja 10 el sueño, una vez por lugar y persona. Cuando se van (o a los 90 s) se vota "¿y ahora dónde?". Si el plan es una casa, sigue puesto hasta el final (el punto extra del grupo lo da `ModuloFinales` con el aviso `plan`).
- **Punto** de cada uno: 90 s o hasta llegar a 12 m; 45 s el de Tala. Uno cada 0,8 s como máximo. Los de la máquina contestan "voy" o "paso" (Vicho siempre, Ian y Pepo casi nunca) y marcan algo cada 45 a 90 s.
- **Sugerencia** al pasar a menos de 45 m de un lugar conocido: una vez por lugar y persona, cada 20 s como mucho. Al acercarse a tu casa te lo dice.

## ModuloCelular — casino, llamadas y citas
- **Casino** (dólares de mentira, nada se compra ni se vende): Pablo parte con **US$ 5.000**, el resto con 0. Apuesta de US$ 10 a US$ 50.000, una cada 1,5 s, 0,4 de batería cada una.
  | Juego | Devuelve en promedio |
  |---|---|
  | Avioncito: se cae en x con probabilidad de llegar 0,95 / x; tope 50x; a mano o con retiro automático | 95% en cualquier punto |
  | Ruleta de un cero: número paga 35, sencillas 1,95, docenas 2,93 (con la apuesta incluida) | 94,6 a 95% |
  | Tragamonedas: 5 completos, 6 chelas, 4 piscolas, 2 mayonesas, 2 aceites y 1 corona por rodillo. Tres iguales pagan 8, 5, 13, 50, 60 y 400; dos completos, chelas o piscolas devuelven la apuesta | 95% |
- Apostar quita 1,5 de sueño, una vez cada 20 s: menos de lo que sube solo.
- Prestar no crea dólares. A Pablo se le pueden pedir una vez por noche: si lo maneja la máquina, presta US$ 300. De vez en cuando apuesta solo.
- Retiro mínimo: un millón. Al que llega, el pueblo entero se entera, y el retiro (uno por noche) le deja **1 luca**.
- **Llamar**: 2 de batería, cada 6 s, suena 2,5 s con ruido de 14 m. Al que cabecea lo despierta, tres veces por noche; después "puso el celular en silencio". Al dormido del todo no. Si el celular está botado o lo tiene otro, suena ahí: sirve para encontrarlo.
- **Instagram y Tinder**: cada like o match puede traer respuesta (5% + 1,2% por labia; 8% + 2% por labia en Tinder; +10% si consiguió un contacto en la disco; la mitad con menos de 10 de batería). Más de 10 likes seguidos: bloqueado 25 s. Dos conversaciones por noche, de dos preguntas y 20 s cada una.
- La chance de que lo invite es 2% + 4% por labia + 8% por punto (buena 2, más o menos 1, mala 0), +20% con contacto, −10% con poca batería y −10% muy curado. La casa queda a 120–260 m y espera **4 minutos**. Se entra con E y con sueño: final `mina`. Una invitación por noche. Todas son personajes inventados.

## ModuloDespertar
Todo pasa por `S.Espabilar`: al que ya se durmió o quedó noqueado se le trae de vuelta **dos veces por noche** y a la tercera no se gasta nada. Al que recién cabecea no le cuenta.
| Manera | Cómo | Resultado |
|---|---|---|
| Chela, piscola, hielo | usar al lado (2 m) | 40, 45 y 30 de vida; el trago también cura |
| Completo bajo la nariz | usar al lado | 50%: 55 de vida; si no, se lo come dormido |
| Agua, café, monster | usar, solo si cabecea | despierta con 60 o 45 de sueño |
| Beso de la vieja en bata | llevarlo a caballito a 3 m de ella | vida llena y sífilis (beso en la frente) |
| Risa de Palacios, grito de Oriol, ánimo de Tuto | el poder, en su radio | 35 de vida |
| Sirena | a 25 m | 30 de vida |
| Bocina o petardo | ruido de 35 o más a 10 m | solo si cabecea |
| Quiltro | a 2 m, 20% por segundo | 35 de vida |
| Canal o río | meterlo al agua | 30 de vida, mojado |
| El Regador | si le habla en la cara | 45 de vida |
| Himno de Países Bajos | 5 s a menos de 5 m, a coro | 50% + 15% por voz extra; Abdo, Ian, Kevin, Pablo y Oriol siempre; cada 30 s |
| Line del CDA | dos con las manos libres y un tercero que le tire algo en 5 s | 55 de vida y se queda la cosa (35% pelota perdida); sin lanzador 60%, o los tres al suelo. Con Prato no falla |
| Las ocho alarmas | celulares al lado: 16 s entre los que sean, 5 de batería | 35 de vida y −30 de sueño. El dormido puede posponer una vez. Tfer se demora el doble y despierta con 60 |
| Arrobarlo | 80 arrobas en 10 s (60 si es Prato), 7 por segundo por persona, desde lejos | 30 de vida. Uno solo no alcanza |
| "Ian ha despertado" | desde lejos; dos contestan "Todo estaba planeado" en 8 s | 45 de vida y 25 s más rápido. Una por noche |
| LETHAL ALERT | cuatro (o todos los que queden) a 5 m en 12 s | 60 de vida y 10% más rápidos 15 s. Con Lillo falta uno menos, con Tuto son 20 s |
| Trombón de Pepo | mantener y soltar entre 1,2 y 2 s | todos los dormidos a 8 m con 40 de vida; aturde enemigas. Pepo le achunta siempre |

## El Regador
Siempre hay uno en el camino (35%: dos). Te ve a 14 m, trota, se te pone **al frente** y habla 10 s: cada 1,2 s riega un cono de 2,5 m delante de él que queda resbaloso 12 s. El que pasa corriendo se cae; caminando no. El que lo escucha de lado o por detrás no se moja. Si le contestas por chat o frase, se emociona y llega a 4 m. Las enemigas que vienen de frente también caen. Al terminar, la mitad de las veces sopla dónde hay lucas; si no, −5 de sueño. No repite con la misma persona por 80 s. Máximo 8 charcos. Paraguas abierto: no moja. Pasador de diapositivas: se despide al tiro. Nerf de agua: se emociona más.

## Los lances (16)
Hasta 6 por noche, de a uno: el primero a los 45–60 s y después cada 50–80 s, nunca con la jefa a 40 m, con una enemiga encima ni con alguien en un minijuego. Si hay alguien durmiendo, sale antes el de los fuegos. Los que son "de votar" se contestan con E desde cualquier parte.
| id | Qué pasa | Números |
|---|---|---|
| `temblor` | aviso al celular 1,5 s antes; agacharse o abrazarse | 8 s: corriendo 45% por segundo de caerse, agachado 0, con un amigo a 1 m la mitad; 70 de copete o más ni lo sienten; −12 de sueño, despierta al que cabecea; réplica 35% |
| `ventolera` | cinco ráfagas para el mismo lado y tres lucas volando | 4,5 m/s por 1,2 s; agachado 40%, abrazado 50%, Prato y Tala 30% (y tapan) |
| `tengo_luz` | la encuesta de Ian manda en la calle | 40 s. Sí: no sube el sueño. No: agachado no te ven, corriendo sin linterna te tropiezas. Empate: parpadea 10 s |
| `kick` | "/kick Tala" y todos votan | 15 s sin que nadie te reconozca (+10 de vida al volver); si no alcanza, 8 s para el que partió la votación |
| `todos_abdo` | todos se ven como Abdo | 20 s; las que persiguen piensan 2 s y sortean; uno camina al revés 6 s; Abdo queda cargado; si pegan a uno, lloran todos |
| `cerro_ahora` | "¿alguien banca cerro ahora?" | votar 10 s, 75 s para subir, 5 s mirando: pila llena, −15 de sueño, parada, 1 luca al primero y se ven lucas y enemigas a 150 m. Insiste dos veces (−2 de batería) |
| `medusa` | todos miran al suelo y a la cuenta de tres miran a alguien | 3 rondas; si se miran, de piedra 4 s y un trago; 2 lucas al que se salve (máximo 6), poder al único |
| `bus` | cuatro cartas en un capó: rojo, mayor, dentro, pinta | plantarse paga 1, 2, 3 u 8 lucas; perder es tomar 6 por carta; dos viajes por persona |
| `espadas` | tubos de cartón, todos contra todos | 25 s, tres toques y afuera, nadie pierde vida ni cosas; gana 2 lucas, poder y el tubo |
| `hoyo_en_uno` | pelota y banderín | las dos primeras fallan, la tercera entra siempre: 2 lucas |
| `fogon` | mantener E para tostar | dorado entre 5 y 7,5 s: +15 de vida, −8 de copete; quemado: antorcha 20 s; 3 por persona; desde los 15 s da sueño; con 3 juntos 20 s, poder |
| `piscoleando` | control falso al que corra a 15 m | menos de 50 de copete: una piscola; más: una chela para llevar; reclamar 30% + 10% por labia |
| `remate` | el caballero del matri: bajan el precio con E | parte en 5; el último cumple llevándolo 55–80 m en 45 s sin alejarse 8 m; gratis paga un monster; los demás lo distraen 3 s |
| `max_ammo` | QR dudoso, 3 de batería | 50% Max Ammo (pila, medio poder, +1 uso); 30% Max Ábalos distrae 15 s; 20% trampa. Con Risv, 70 / 30 / 0 |
| `fuegos` | vaquita de 1, 3 o 5 lucas y una mecha | despierta a 30, 45 o 60 m con 40 de vida, enemigas y pacos miran al cielo 5 a 12 s, ruido 90 m; a 5 m de la caja, −6 y al suelo; si nadie prende, se devuelve |
| `limosina` | "Voy" o "Va" | 20 s, unos 60 m, +20 de vida, +10 de copete, −15 de sueño; paga Risv hasta 5 lucas |

## Los items (14)
Tabla `ItemsOla2` (nombre, texto, precio, icono, usos, si cabe en el bolsillo y dónde se vende). El trombón y otros cuatro aparecen botados cada noche.
| id | Precio | Qué hace |
|---|---|---|
| `nueve_regla` | 2 | regla al azar 20 s en 15 m (nadie corre, agachados, nadie habla, el último en agacharse): el que la rompe se sienta 2,5 s y toma; el que la puso, el doble; las comunes 3 s, máximo dos veces |
| `vote_kick` | 4 | encuesta de 5 s: la común aparece a 70–100 m confundida, la jefa a 22–30 m; si pierde, vuelas tú. Solo, 70% |
| `pasador` | 3 (3 usos) | corta el ataque y la confunde; despide al Regador |
| `chaqueta_puerto` | 3 | 90 s: los pacos te dejan, cada común frena 2 s una vez; haces ruido de 14 m y brillas; se sale a la segunda caída |
| `paraguas` | 3 | abierto: no te moja El Regador, aguanta un golpe y caes flotando |
| `caja_polera` | 3 | una por noche: Bulla (empuja 20% más), Colo (pila), selección (1 luca de vuelta en 4 compras), arquero (no se te cae nada, 2 veces), niño (4% más rápido), firmada (6 lucas) |
| `paleta` | 3 (6 golpes) | empuja 1,2 m más lejos y devuelve lo que te tiran si pegas en los 0,35 s antes. Tala: mitad y mitad, pero al doble |
| `nerf_agua` | 3 (5 tiros) | 9 m: −8 de copete, despierta al que cabecea, moja enemigas. Con chela o piscola en la otra mano se carga con eso (3 tiros) y la chela despierta dormidos |
| `siete_canciones` | 2 (7 usos) | cada 40 s: pila llena y −4 de sueño a 8 m, ruido 20 m |
| `cartilla_mufa` | 2 (2 usos) | los dos próximos ataques de una fallan (jefa, uno); 20% rebota, a Maluk nunca |
| `chocolate_dubai` | 4 | +25 de vida y +8 al que mira; **vale por cualquier favor** (`ModuloFavores` lo acepta si quiere) |
| `trombon`, `tubo_carton`, `malvavisco` | | ver arriba |

## Para que no se abuse
Nada de esto entrega más de 8 lucas de una vez (El Bus completo, 6% de las veces) ni se repite sin límite: cada lance sale una vez, los premios son por persona y las lucas que vuelven (polera de la selección, fuegos) tienen tope. En las pruebas, mil mensajes al azar no crean plata, dólares ni despertadas de más.
