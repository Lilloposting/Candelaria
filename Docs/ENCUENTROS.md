# Encuentros del camino (versión final)

Pedido del dueño: "agrega minigames en el camino, como encontrarte con el mods en el mcdo. la banca (la banquita) de abdo. un after en una casa. cosas asi que agreguen dinamica, agrega objetos que puedes comprar como en el mcdo, en la copec, agarrarte a cornetes en la copec, encontrarte a los wnes del COBS. y mas busca."

Lo leen dos programadores: **encuentros** (la sala: `ModuloEncuentros`, `CartaLugares`) y **minis** (la pantalla: `SistemaMinis`). Si este documento y una ficha de personaje dicen números distintos, manda este; la ficha manda en las frases.

Partes: 1 Reglas comunes · 2 Los 18 encuentros · 3 Los 12 minijuegos · 4 Eventos al azar · 5 La carta · 6 Copete y mota · 7 Calce con otros módulos · 8 Contenido.

---

# 1. Reglas comunes

## Cuáles salen
- **Fijos, en todas las runs (2):** `cornetes_copec` y `vago_esquina`.
- **Del dueño (3 de 5):** `mods_mcdo`, `after`, `banquita`, `cobs`, `mano`. Los 2 que quedan afuera entran fijos en la run siguiente: ninguno falta dos veces seguidas. En la primera run de la sesión van fijos `mods_mcdo` y `after`.
- **Del resto:** 2 si juegan 1 o 2 personas, 3 si juegan más. Al azar por peso, sin repetir los de la run anterior.
- Total: 7 u 8 por run.

## Dónde quedan
1. Al partir se calcula la ruta de la disco a la reja (`Mundo.Ruta`, modo Calle).
2. Cada encuentro toma el lugar de su lista más cercano a la ruta, si está a **menos de 150 m** (casas de amigos: 200 m).
3. Si ninguno cumple y el encuentro es *móvil*, se instala en la ruta misma, entre el 25% y el 80% del largo (`PuntoCalle`, o `PuntoAuto` si lleva auto). Si no es móvil, no sale y entra el siguiente.
4. Entre dos encuentros, al menos 60 m (salvo `vago_esquina` y `empanadas`). Nada a menos de 70 m de la reja de destino.
5. Si pasan **90 s** sin eventos ni encuentros, el siguiente móvil sin jugar se muda a 50–70 m delante del grupo. El after y el timbre que ya tienen casa no se mudan.

## Cómo avanza cualquiera
`guardado` → `a la vista` (un jugador a menos de 95 m: se crean personajes y objetos) → `junta` (alguien apretó E: **4 s** para que otros se sumen con E) → `jugando` → `pago` → `cerrado`. Si no hay nadie a menos de 130 m por 10 s y no se está jugando, se borran sus personajes.
- **Aviso de lejos:** una vez por jugador, a menos de 40 m, un `Toast` con el texto indicado.
- **No parte** si te viene siguiendo una enemiga a menos de 12 m: "Ahora no, te vienen siguiendo".
- **Con un minijuego abierto**, las enemigas comunes que lleguen a 10 m se quedan mirando (`encantada`, se renueva). Las jefas no respetan.
- **Interrumpido:** si te pegan, caes o la jefa llega a 5 m, se cierra sin ganador y **se devuelve la apuesta**.
- **Arrancar:** mantener E 1,2 s cierra el minijuego como perdido, con puntaje 0.
- **Empujar al que está jugando** no lo saca: le mueve la pantalla 0,6 s (ver 3). Es la forma oficial de webear.

## Dificultad
`N = limitar(base + 0.35 × c + extra, 0.05, 0.95)`, con `c = limitar((curadera − 40) / 60, 0, 1)`.
`extra`: −0.10 si hay un solo jugador en la sala, más lo que diga cada encuentro. N ya trae la curadera: la pantalla no la vuelve a sumar.

Base: 0.30 en `cornetes`, `banquita`, `baile`, `derecho` y `preguntas`; 0.35 en `mods`, `beerpong`, `scrum`, `fondo_blanco`, `mano`, `timbre` y `empanadas`.

## Premios
- Todas las lucas van a la vaca. **Barra:** cada amigo que esté a menos de 5 m al terminar (jugador o máquina) suma 10% a las lucas ganadas, hasta 30%, redondeado hacia abajo (mínimo 1).
- "Poder cargado" = `Recarga = 0`. "Ruido 20 m" = `S.Aviso("ruido", quien, "20")`.
- Ningún castigo baja la vida de 10: aquí no se muere nadie.
- Sin plata suficiente se paga lo que haya y el personaje se ríe.

## Los amigos de la máquina
Nunca se les abre pantalla. Si les toca jugar, la sala calcula su puntaje al cumplirse el tiempo mínimo:
`puntaje = limitar(60 + 8 × (suerte − 3) − 0.35 × max(0, curadera − 50) + azar(−18, 18), 0, 100)`. Gana con 60 o más; a medias, de 45 a 59.

Cada uno tiene un **papel** que vale en todos los encuentros; las excepciones salen en cada ficha.

| Papel | Quiénes | Qué hacen |
|---|---|---|
| barra | abdo, tuto, camilo, kevin (parte 1 s tarde) | saltan y gritan a 3 m: suman el 10% |
| se mete | prato, lillo, vicho, jadre, pascal | toman solos el puesto que falte: cargar, empujar, scrum, sujetar |
| apuesta | risv, pablo, tfer | con 6 lucas o más en la vaca, ponen 1 a tu favor: ganas +2, pierdes −1 |
| graba | palacios, oriol | tiktok o relato: ruido 12 m, y +1 luca de propina si ganas |
| vigila | maluk, ian, pedro | se quedan a 8 m mirando para afuera; avisan si viene una enemiga a 22 m |
| estorba | tala, ilabaca, facuse | una vez por encuentro se cruzan y mueven la pantalla 0,6 s |
| picotea | beals, valde | se comen 1 unidad si el premio es comida; si no, hacen barra |
| pasa | pepo, cleme | "soy pepo": se sientan cerca y recuperan. No suman ni restan |

Frases por papel, además de las de su ficha. Barra: "¡Dale mi perro!", "¡Máquina!". Se mete: "Yo apaño", "Córrete, déjame a mí". Apuesta: "Pongo una luca", "Esto está pa arbitrar". Graba: "Esto va directo al grupo", "Vale, tremendo lo de este chaval". Vigila: "Ojo, viene una". Estorba: "No", "Según yo eso no se hace así". Picotea: "¿Te vai a comer eso?". Pasa: "Soy pepo".

---

# 2. Los encuentros

La probabilidad del resto depende del peso; se muestra la de 1–2 jugadores / 3 o más.

| # | id | Modo | Verbo | Sale | Móvil |
|---|---|---|---|---|---|
| 1 | cornetes_copec | pantalla | pelear | 100% | no |
| 2 | mods_mcdo | pantalla + robo entre dos | instalar | 60% | sí |
| 3 | banquita | pantalla | aguantar el sueño | 60% | sí |
| 4 | after | lugar completo, 2 pantallas | carretear | 60% | sí |
| 5 | cobs | pantalla en grupo + mundo | empujar, tomar | 60% | sí |
| 6 | vago_esquina | mundo | elegir | 100% | no |
| 7 | mano | pantalla | disimular | 60% | sí |
| 8 | alcotest | pantalla + mundo | equilibrio o esconderse | peso 1.0: 19 / 29% (100% con Control de pacos) | sí |
| 9 | timbre | pantalla | aguantarse | 1.0: 19 / 29% | sí |
| 10 | erminio | pantalla + viaje | mentir | 1.0: 19 / 29% | sí |
| 11 | karting | mundo | carrera en pareja | 1.2: 23 / 34% | sí |
| 12 | mesa | mundo | cargar entre dos | 1.0 (2.0 si hay after) | sí |
| 13 | himno | mundo | quedarse quieto | 1.0: 19 / 29% | sí |
| 14 | hielo | mundo | correr con algo que se gasta | 1.0: 19 / 29% | sí |
| 15 | empanadas | pantalla | manotear | 1.0: 19 / 29% | no |
| 16 | lista | pantalla o mundo | memoria o colarse | 0.8: 15 / 23% | sí |
| 17 | tarima | mundo | jugársela | 0.8: 15 / 23% | sí |
| 18 | furgon | mundo | reunir a todos | 0.7: 13 / 20% | sí |

Orden de programación: 1 a 7, después 8 a 15, al final 16 a 18. Si falta tiempo se corta desde abajo.

## 1. cornetes_copec — Cornetes en la Copec
- **Dónde:** bajo el techo de la Copec más cercana a la ruta (`copec_dehesa`, `copec_trapenses`, `copec_pronto`; siempre hay una a menos de 100 m). Si hay otra a menos de 60 m de la ruta, 50% de que también tenga ronda.
- **De lejos:** techo encendido, fila de 3 curados frente a los completos y un choro boxeando solo que grita cada 6 s ("¡¿QUIÉN?!", se oye a 45 m).
- **Aviso:** "En la Copec hay uno buscando cornete". E al choro: "Buscarle el odio (2 lucas)". E a un amigo a menos de 12 m del techo: "Cornetes con <Amigo>".
- **Pasos:**
  1. Lo buscas tú, o te busca él: al comprar bajo ese techo, 35% de que diga "¿te colaste?". Tienes 5 s para apretar E ("Dale"); si no, te bota de un empujón y nada más. Una vez por jugador.
  2. **Ronda:** la gente cierra un círculo de 3,5 m. Son 5 s para apostar con E en el cooler, 1 luca por apretón, hasta 6 entre todos.
  3. Minijuego `cornetes`. Afuera, la sala hace sonar `golpe` y pone `estrellas` cada 1,3 s sobre uno y otro.
  4. Pago. Después puedes pedir otra: viene el primo y después el tío. Tres peleas por Copec.
- **Números:** aguante del rival 6 / 7 / 8 y `extra` 0 / +0.15 / +0.30. **Ganar:** 2 / 4 / 6 lucas (el primer triunfo no puede pagar el Uber solo), el doble de lo apostado, un `completo` y *respeto*: el choro no molesta más y te saluda. **A medias:** se devuelve la plata y los dos al suelo 1,5 s. **Perder:** −15 de vida, 3 s botado con estrellitas y se va la apuesta. Con 60 o más de curadera pegas con fuerza 2 (y reaccionas peor, porque sube N).
- **Pacos:** a los 60 s del primer reto, o al empezar la tercera pelea, suena la sirena. A los 6 s, quien siga a menos de 20 m paga 2 lucas (máximo 6 entre todos). Las `donuts` los frenan.
- **Mano a mano con un amigo:** gratis. El otro acepta con E en 6 s; si es de la máquina, acepta siempre. Los dos juegan con la misma semilla y se comparan puntajes; con menos de 6 de diferencia, doble KO. El que gana queda *Campeón de la Copec* 90 s (marca `Brillo`) con el poder cargado (se carga al ganar el título, no al defenderlo); el que pierde, −8 de vida y 2 s botado. La misma pareja descansa 90 s, y al que está en el suelo no se le desafía.
- **Amigos:** Prato, si pierdes, tacklea al choro una vez y recupera la mitad de la apuesta. Tala le conversa al choro antes: `extra` −0.10. Pablo, como rival, pega con fuerza 2. Lillo pega con fuerza 2 si va furioso o con más de 70 de curadera. Tfer ofrece cachipún en vez de cornetes: 50/50, sin pantalla. Beals a menos de 4 m se come el completo del premio la mitad de las veces. Abdo llora si pierdes.
- **1 jugador:** la ronda la hacen 3 curados (`colado`) y los amigos de la máquina apuestan 1 luca cada uno. **Varios:** todos apuestan y hacen barra; el que empuja al que pelea le mueve la pantalla.
- **Frases:** choro: "¿Qué mirai? No, en serio, ¿qué mirai?", "Te vi en la fila. Te vi colarte", "Aquí los turnos los doy yo", "Sin tocar la polera, que es prestada". Al perder: "Ya, si era una talla", "Mi primo es más grande". Amigos: "¡En la pera! ¡En la pera!", "¿Alguien vio mi completo?", "Falta 1 pal cornete".

## 2. mods_mcdo — Rive Mods en el McDo
- **Dónde:** la mesa de afuera del `mcdonalds`, con el auto negro (`TipoAuto.RiveMods`) al lado. Si el McDo queda a más de 150 m de la ruta: estacionamiento del `portal`, `copec_trapenses` o `shell_trapenses`; si no, sobre la ruta, igual con la bolsa del McDo en el capó.
- **De lejos:** neón verde agua a 50 m, bajo a 35 m, y dos cambios de luces cuando entras a 25 m.
- **Aviso:** "El Mods está en el McDo"; si quedó en otra parte, "El Mods anda por aquí". E al pendrive: "Instalar <mod>: <qué hace> (<precio>)".
- **Pasos:**
  1. En el capó hay **3 pendrives** (3 interactuables a 0,9 m uno del otro) con mods al azar. Pueden instalar varios a la vez.
  2. Pagas y se abre `mods`: 99%... y hay que clavarla. La tecla dice qué hace cada mod: "Instalar Ojitos: ves a las enemigas (3 lucas)".
  3. **Siempre hay un full vanilla y es gratis** ("ese te lo regalo, es vanilla"): uno por persona, no se acaba y no cuenta entre las dos compras. Al que no le alcanza se le ofrece ese primero.
  4. El efecto parte altiro; si es de velocidad, al alejarse 6 m del auto o a los 5 s.
- **Ojo:** el Mods de siempre (el que vende "un mod misterioso") lo maneja `ModuloGente`; este encuentro lo reemplaza (ver 7).
- **Números:** cada pendrive se vende una vez; dos compras por jugador. Pedir rebaja (E mantenida 1,5 s en el auto, una vez por grupo): −1 luca y `extra` +0.10.

| mod | precio | ganó | a medias | perdió |
|---|---|---|---|---|
| full_vanilla | gratis | nada; 10%: los otros dos mods de la mesa | nada | nada |
| ojitos | 3 | enemigas a 45 m `marcada` 15 s | 8 s | el marcado eres tú, 10 s |
| pata_de_fibra | 4 | `rapido` 1.5 por 10 s | 1.25 por 8 s | *laggeas*: 3 tirones de 3 m para atrás, uno cada 2 s |
| cachitos | 5 | disfraz: las comunes te ignoran 14 s (`invisible`) | 7 s | bocina pegada en la cabeza: ruido 40 m |
| ram_europea | 6 | poder cargado, y la próxima recarga a la mitad | recarga a la mitad | +20 s de recarga |
| late_compa | 8 | un amigo muerto vuelve a tu lado con 40 de vida (1 por run, solo aparece si murió alguien) | con 20 | vuelve con 85 de curadera |

- **La reja está parchada:** ningún mod la abre ni la atraviesa.
- **La caja de donuts (entre dos):** mientras uno tiene abierto el minijuego, otro mantiene E 3 s en la puerta del copiloto. Los pilla 25% de las veces; sin nadie que lo distraiga, 80%; con Abdo, 10%; con Beals, siempre. Resulta: 2 `donuts` y +10 de vida a cada uno. Los pilla: portazo de −6, el grupo queda baneado (no vende más) y bocina de 40 m.
- **Amigos:** Palacios contesta "por favor no rive slang" cuando el Mods habla. Con Risv en el grupo el aviso dice "El Risv Mods" y todo sale 1 luca menos. Tuto recomienda la ram_europea. Valde pregunta si tiene un mod pal Impreza. Ian instala full_vanilla solo y queda feliz. Beals va directo a las donuts.
- **1 jugador:** un amigo de la máquina intenta las donuts la mitad de las veces. **Varios:** cada uno en su pendrive; si 3 ganan, sale *all the mods*: a todos `rapido` 1.2 por 10 s.
- **Frases:** "Noventa y nueve por ciento... ya casi...", "Es fake, pero fake del bueno", "Key europea, no necesitas VPN", "¿Reembolso? Reinicia y me cuentas", "¡La caja NO, compa!", "¿Donut? ¿Qué donut?". Amigos: "Sí o sí fue el mods", "¿Metiste otro mod full vanilla?".

## 3. banquita — La banquita de Abdo
- **Dónde:** `banca_abdo` (Camino del Yunque con Huinganal). Si queda a más de 150 m de la ruta, esa noche **la banca también apretó skip cutscene** y amaneció en otra parte: la banca del mapa más cercana a la ruta o una nueva en la vereda, con la misma plaquita.
- **De lejos:** un farol que parpadea solo sobre una banca vacía, zzz flotando y una plaquita: "Abdo durmió aquí".
- **Aviso:** "Esa es la banquita de Abdo". E: "Sentarse un ratito (peligroso)". Va con `Prioridad = 1` para ganarle a la banca normal; ya usada por ese jugador, vuelve a ser banca normal.
- **Pasos:** te sientas (`Estado.Sentado`) → `banquita` por 15 s → resultado. Caben 2 sentados.
- **Números:**
  - **Despierto (ganó):** +40 de vida, pila llena, −25 de curadera y poder cargado.
  - **Cabeceaste (a medias):** +20 de vida y −15 de curadera.
  - **Dormido (perdió) = skip cutscene:** `Cine "skip"` 3 s, el reloj avanza 12 minutos, +25 de vida, y apareces: 45% entre 120 y 200 m más cerca de la casa ("había una micro directa"), 35% a la misma distancia pero en otra calle, 15% entre 80 y 150 m más lejos, 5% en la puerta de Candelaria. Dormirse a propósito vale: es un taxi con mala suerte.
- **Con amigos:** el que se sienta al lado te pega un codazo cada 5 s (dato `codazos = 1`). Durante los 3 s del corte, un amigo puede "Despertarlo" (E 1 s: queda a medias) o "Pintarle bigotes" (E 2 s: bigotes toda la run).
- **Amigos:** si Abdo es de la máquina y llega a 12 m, se sienta solo, desaparece a los 4 s y reaparece 60 m más adelante. Tala ocupa la banca entera y no se corre: queda un puesto. Cleme se duerme al lado y nadie lo despierta por 8 s. Beals dice "toy frito". Kevin exige una explicación.
- **1 jugador:** igual; el codazo te lo da un amigo de la máquina si está a menos de 6 m. **Varios:** dos con la misma semilla; si uno se duerme y el otro no, el despierto lo ve desaparecer.
- **Frases:** "Un ratito no más", "Si cierro un ojo no es dormir", "Spawnié en el wingwangnal", "¿Quién me pintó esto?", "Abdo, we need an explanation", "Había una micro directa, les juro", "¿Quién banca?".

## 4. after — Un after en una casa
- **Dónde:** el patio de la casa de un amigo que **no** viene en el grupo ni es el destino, a menos de 200 m de la ruta (`Mundo.Casas`; la sala le abre la reja con `AbrirReja` y emite `Reja` N=2). Si no hay ninguna, un antejardín prestado sobre la ruta. Casa distinta cada noche.
- **De lejos:** luces de colores en el cielo a 90 m, `cumbia` a 60 m, gente en la vereda discutiendo de quién es la casa.
- **Aviso:** "After donde <Amigo>. <Amigo> no sabe". Si ese amigo murió en el proceso: "After donde <Amigo>. Por eso estaba la casa sola".
- **Entrada:** 2 lucas por grupo, o gratis si alguien trae copete, `hielo`, `donuts` o la mesa. E: "Entrar al after".
- **Adentro (todo a la vez, cada uno en lo suyo):**
  - **Mesa:** E, `beerpong` contra el anfitrión o contra un amigo. Ganar: 5 lucas. Por cada vaso que te meten, `S.Tomar(m, 8, "beerpong")`. Dos partidos por jugador. Si salió el encuentro `mesa`, aquí no hay mesa hasta que la traigan.
  - **Pista:** E, `baile` por 24 s. Se suman todos los que quieran, misma canción y semilla. Ganar: 3 lucas y poder cargado. Si bailan 3 o más y el promedio pasa de 70, **la casa entera baila**: +20 de vida a los del patio y las enemigas a 25 m de la reja bailan 6 s.
  - **Cooler:** una chela gratis por persona.
  - **Sillón:** 10 s sentado, +15 de vida. Después alguien se te sienta encima.
  - **"No se apoyen en la pared":** 3 s a menos de 0,6 m del muro de la casa es un grito y 1 luca. Dos multas por run.
- **Tiempo:** las enemigas comunes no entran (la sala pone un objeto `Vela` con el radio del patio). Con alguien adentro el reloj corre **al doble**, y a los que están adentro les sube 1 punto de curadera cada 10 s.
- **¡LOS PACOS!:** a los 60 s de que entró el primero (90 s si trajeron la mesa) se corta la música. Si justo hay un baile o un partido andando, esperan a que termine, pero ya no se puede partir otro ("Última canción"). El que no alcanzó a terminar recupera el turno. Hay 8 s para salir del patio o **esconderse en el clóset** (E en la puerta, caben 3, `Adentro` 10 s). El que queda parado: 2 s botado y −2 lucas (máximo 6). Los que salieron no vuelven a entrar; para los del clóset la fiesta sigue hasta las 7:00. Eso permite el final "Nos quedamos en el after": la sala renueva el efecto `en_after` a quien esté en el patio.
- **Amigos:** Tfer juega cachipún con el del cooler y te trae una `piscola`. Lillo limpia el piso con un paño. Valde y Beals vacían las papas. Cleme se queda con el sillón. Jadre baila corriendo en círculos. Risv dice que el after es suyo. Ilabaca explica las reglas del beerpong, todas malas.
- **1 jugador:** el anfitrión y 4 curados hacen de público. **Varios:** beerpong uno contra uno con la misma semilla; gana el que mete más.
- **Frases:** anfitrión: "Pasen, pero no se apoyen en la pared", "¿Quién trajo hielo? ¿Nadie? ¿En serio?", "El baño es la segunda. No, la otra", "Bajen la voz, que la vieja de al lado...", "Yo tampoco vivo aquí". Amigos: "¿De quién es esta casa?", "Una y nos vamos", "Con amigos como estos...".

## 5. cobs — Los del COBS
- **Dónde:** `cda`, `cancha_cda` o la calle El Puente; si no, caminando en patota por la ruta a 2,2 m/s, en sentido contrario al grupo. No se ponen en la Copec que ya tiene ronda.
- **De lejos:** cuatro monitos anchos (`del_cobs`) abrazados, cantando desafinado a 40 m, uno con una jarra.
- **Aviso:** "Vienen los del COBS. Es tercer tiempo". E al más grande: "Aceptar el scrum". E al de la jarra: "Fondo blanco contra el COBS".
- **Pasos:** te cierran el paso a 12 m y esperan 10 s.
  - **Scrum (en grupo):** se suman hasta 4 en la junta. Cada jugador juega `scrum` con fuerza `1 + 0.25 × (los demás que empujan)`; los de la máquina aportan su puntaje. Se gana con **promedio 55 o más**; de 43 a 54, a medias.
  - **Fondo blanco (uno):** `fondo_blanco`. Gane o pierda, `S.Tomar(m, 20, "jarra")`.
  - **Ignorarlos:** pasados los 10 s, uno embiste en línea recta a 9 m/s, avisando 0,7 s con la cabeza abajo. Si te da: −8 de vida y 1,6 s botado. Dos embestidas y se aburren. Si lo esquivas contra un muro, se come el muro 2,5 s.
- **Números:** **ganar el scrum:** 6 lucas, +1 por cada jugador extra, y **escolta**: dos del COBS te siguen 45 s y botan a la enemiga común que llegue a 6 m (cada 6 s). **Ganar el fondo blanco:** 4 lucas y `pila_infinita` 12 s. **A medias:** abrazo colectivo, +10 de vida a todos. **Perder:** 2 s botados, −10 de vida y 2 lucas "para el asado".
- **El Funado** (`funado_cobs`, 35%): anda solo a 25 m. Si llega a 8 m de la patota, ellos se cambian de vereda y el encuentro se acaba: sirve para librarse sin jugar.
- **Amigos:** Prato es del CDA y lo reconocen: suma +0.50 de fuerza, y tanto el premio como la multa se doblan. Pablo pregunta cuánto levantan y suma +0.25. Lillo entra al scrum en crocs. Beals se toma la jarra sin que lo inviten y se va callado. Maluk lo hace competencia. Pepo vota que no.
- **1 jugador:** entran al scrum los 2 amigos de la máquina más cercanos; sin amigos, la patota presta a uno "para que sea justo". **Varios:** todos los que estén a 3 m se suman.
- **Frases:** "¡Agáchense... toquen... YA!", "Esto se queda en la cancha", "¿Tú juegas o miras?", "El tercer tiempo es sagrado", "Fondo blanco, sin respirar". Al perder: "Bien jugado, perro. ¿Vai al asado?". Amigos: "¡Bancobs!", "¡Odio cobs!".

## 6. vago_esquina — El vago de la esquina
- **Dónde:** la esquina de Candelaria, a 20–35 m de la puerta, hacia el lado de la ruta (evento `vago_esquina` del mapa si existe). Sin pantalla.
- **De lejos:** un tarro con fuego, una silla de playa y silbidos a 25 m.
- **Aviso:** "Pssst. Amigo. Amigo. Amiguito". Tres opciones, tres interactuables:
  1. **"Comprar mota (1 luca)":** hasta 3 por run. 60% `mota`, 40% `oregano`. Con Pablo a menos de 10 m el texto dice la verdad: "Comprar orégano (Pablo cachó)".
  2. **"Escucharle el cuento"** (E 6 s, una vez por grupo): te manda al celular dónde está un encuentro que no has visto. 80% es verdad; 20% te manda al revés.
  3. **"Convidarle algo"** (con comida o trago en la mano, una vez por run): se lo toma y **él te presta 3 lucas**, más un dato seguro.
- **Amigos:** Pablo huele, dice "eso es orégano" y pide que le guarden para la carne. Tuto lo saluda como a un viejo amigo. Valde le celebra el fuego. Oriol le cree todo.
- **1 jugador:** igual. **Varios:** el dato llega a todos los que estén a 6 m.
- **Frases:** "Es de mi cosecha, y no te voy a decir de qué", "¿Te presto? Devuélvemela mañana, aquí mismo", "El Mods anda por allá, no le compres nada", "No duermo. Descanso parado", "Dale, que la noche es joven y tú no tanto", "Tengo una historia corta. Dura seis segundos".

## 7. mano — Hacer mano
- **Dónde:** evento `vende_mota` del mapa; si no, el callejón (`callejon_candelaria`, `callejon_portal`, `callejon_zoco`, `pasadizo_corral`) o parque más cercano a la ruta; si no, un punto oscuro sobre ella. Cambia cada noche.
- **De lejos:** una brasa verde en lo oscuro, risas del Tuto y la linterna de un segurito que da vueltas a 8 m.
- **Aviso:** "Ahí se hace mano". E: "Hacer mano (4 lucas)"; con Tuto manejado por alguien del grupo, 2 lucas. Si no te alcanza, pagas lo que tengas: sale una sola `mota` y `extra` +0.10.
- **Pasos:** opcional: antes de empezar, otro amigo entretiene al segurito ("Preguntarle la hora", E 1 s: `extra` −0.20). Después `mano`: estirar la mano cuando mira para otro lado y copiar el saludo rarísimo.
- **Números:** **ganó:** 2 `mota`. **A medias:** 1 `mota` y el segurito te sigue 10 s. **Perdió:** se va la plata, ruido 25 m y el segurito te alcanza con su papelito. Dos veces por run.
- **El Tuto:** está ahí webeando; no vende ni compra. Si no vino en el grupo, se crea como amigo de la máquina (si son menos de 8), sale de la lista de los que murieron en el proceso ("Tuto no murió: estaba acá") y **se suma al grupo** después de la mano, o a los 90 s si nadie la hace. Mientras espera no le da sueño.
- **Amigos:** Maluk y Pedro se quedan de loros: `extra` −0.05 cada uno. Palacios se ríe: +0.05. Tala pregunta fuerte "¿qué están haciendo?": un estorbo seguro. Ian se va a 10 m y dice que no conoce a nadie.
- **1 jugador:** Tuto distrae al segurito la mitad de las veces. **Varios:** cada uno puede hacer su mano, de a uno.
- **Frases:** vendedor: "No me mirís, mira pa allá", "La mano, wn, la MANO. No así", "Era con giro. Siempre es con giro", "¿Tú soi amigo del Tuto?". Tuto: "Definitivo", "Excelente mi perro, felicitaciones", "Yo solo vine a saludar". Segurito: "¿Todo bien por aquí, jóvenes?".

## 8. alcotest — Alcotest a pata
- **Dónde:** si el director ya puso un control a menos de 150 m de la ruta, ese. Si no, se crean dos `pacos` cruzados en la ruta y `ModuloGente` les da su conducta de siempre: pistolear, perseguir y parar gente ya está hecho. Lo nuevo es la pantalla, esconderse y las tretas.
- **De lejos:** baliza verde a 60 m, conos, dos `pacos` y una línea de tiza de 6 m.
- **Aviso:** "Control más adelante. Pa que tengan ojo". E: "Caminar derechito".
- **Pasos:** el paco elige a quien se acerque a 7,5 m con cara de curado, o a quien huela a mota a 10 m. Al que viene arrancando de una enemiga lo deja pasar y lo mira de nuevo a los 3 s. Tres salidas: hacer la prueba (`derecho`, 10 s), rodear a más de 14 m, o **pasar escondido**: agachado y pegado (1,5 m) al furgón o a los conos. Escondido no te eligen; si te paras o corres, sí.
- **Números:** **ganó:** `pase` 90 s para todos los que estén a 15 m y un `agua`. **A medias:** "sople de nuevo", 4 s quieto y `pase` 45 s solo para ti. **Perdió:** parte de 4 lucas; sin plata, 7 s en el furgón y el aviso `patrulla` (final "Vuelta en patrulla"). Si te trajeron corriendo, la prueba va con `extra` +0.15.
- **Con mota encima** te la quitan y repruebas, aunque camines derecho. Con `aliento` (`chicles` o `perfume`) no la huelen. Con `donuts`, control libre.
- **Amigos:** Palacios explica que su patente está bien pintada. Beals pasa vomitando en silencio y nadie lo ve. Valde pasa rodando. Tala camina derecho, pero no se corre cuando le toca a otro. Vicho pasa dos veces por si acaso.
- **1 jugador:** igual. **Varios:** controlan a 2 como máximo; el que no fue elegido puede "Correrles la línea" (E, una vez, 60%): los pacos pierden 4 s y la prueba va con `extra` −0.15.
- **Frases:** "¿Venía apurado?", "Una cerveza, dicen todos", "Ese no es el cono", "Sople. No, sople. No aspire", "¿Anda a pie y aun así venía rápido?", "Dio negativo. Se echó a perder la máquina".

## 9. timbre — El que toca el timbre pierde
- **Dónde:** reja de la casa de un amigo que no viene en el grupo, no es el destino y no es la del after; si no, una reja cualquiera sobre la ruta.
- **De lejos:** ventana encendida, risas adentro y un cartón colgado: "El q toca el timbre pierde. Llamar por teléfono".
- **Aviso:** "Hay previa donde <Amigo>. No toques el timbre". E: "Llamar (−5 de batería)".
- **Pasos:** durante la junta otro puede "Sujetarle el brazo" (dato `sujeto = 1`). Suena el celular entre 12 y 18 s mientras el dedo se va solo al botón: `timbre`.
- **Números:** **contestan (ganó):** entran todos los que estén a 5 m: `Adentro` 8 s, +25 de vida, el **item inicial del dueño de casa** (`CatalogoItems.Inicial`) para el que llamó, y salida por el patio de atrás, 70 m más adelante en la ruta. **A medias** (sonó cuando ya contestaban): +10 de vida, sin salida trasera. **Sonó el timbre:** luces, ruido 40 m, sale un `quiltro` o un vecino (`colado`), mitad y mitad, y la casa queda cerrada. Donde el Pepo sale `vieja_en_bata`, La Vieja del Pepo, si no anda ya en su esquina: es una sola. Con menos de 5 de batería solo queda tocar: 30% de que abran igual.
- **Casa de Valde:** él dice que toquen con confianza. Tocar ahí gana altiro.
- **Amigos:** Tuto amenaza con tocarlo: si nadie lo empuja en 6 s, 25% de que lo haga. Vicho sujeta el brazo solo. Tala pregunta si son niños pidiendo dulces. Facuse se pega con lag en el botón (estorbo).
- **1 jugador:** sujeta un amigo del papel "se mete", si hay. **Varios:** un empujón a quien llama le tira el dedo hacia el timbre.
- **Frases:** "No tocar timbre. Llamar por teléfono", "Voy a tocar el timbre", "Me abren plz", "¿Quién tocó? ¿QUIÉN TOCÓ?", "El q toca el timbre pierde", "Ya bajo" (no baja).

## 10. erminio — El Uber de don Erminio
- **Dónde:** `flannerys`, `clinica`, `vivo`, o sobre la ruta. Solo si quedan 300 m o más hasta la casa.
- **De lejos:** un auto con intermitentes y un chofer mirando el celular, la calle y el celular.
- **Aviso:** "Ese auto espera a un tal don Erminio". E: "Ser don Erminio". Otros: "Subirse de familiar" (4 en total).
- **Pasos:** el auto parte a 3,5 m/s ("voy lento por usted") y se abre `preguntas` (4 preguntas, 4 s cada una) a cada jugador que va arriba. La cuarta pide repetir lo que dijiste antes. En la familia se promedian los puntajes: `aciertos = redondear(promedio / 25)`. Con el resultado acelera a 12 m/s hasta completar el viaje.
- **Números:** el viaje mide `80 + 65 × aciertos` metros por la ruta de autos, nunca a menos de 70 m de la reja: con 4 de 4 son 340 m gratis; con 3, 275; con 2, 210 y el chofer se despide dudando; con 0 o 1, frenazo y 1 s botados, sin daño. Propina antes de partir (E en la ventana, 1 luca): `extra` −0.15.
- **El verdadero:** con 4 de 4, 25% de que al bajar esté don Erminio (`viejo_120`) reclamando su auto: un bastonazo de −8 si te alcanza, y camina a 1,1 m/s.
- **Preguntas** (la 1 va siempre, después 2 al azar y al final la de memoria):
  1. "¿Cuántos nietos tiene, don Erminio?" (vale cualquiera): "Siete" · "Ninguno que llame" · "Perdí la cuenta"
  2. "¿Y la rodilla?": "Ahí, con el frío" ✔ · "¿Qué rodilla?" · "Tengo un after"
  3. "¿Lo dejo en la bajada, como siempre?": "Como siempre, mijo" ✔ · "En la Copec" · "¿Hay cover?"
  4. "¿Se tomó los remedios?": "Con agüita" ✔ · "Con piscola" · "Setenta treinta"
  5. "¿Le pongo su música?": "Un tanguito" ✔ · "Algo pa perrear" · "¿Tiene aux?"
  6. "¿Por qué huele a completo?": "Es la colonia" ✔ · "¿Quiere?" · "Fue Beals"
  7. "¿Y el bastón?": "En el taller" ✔ · "¿Cuál?" · "Lo cambié por una chela"
  8. "¿A qué hora se acuesta usted?": "A las ocho" ✔ · "Mañana" · "Cuando cierren"
  - De memoria: "¿Cuántos nietos me dijo?" (correcta `=1`).
- **Amigos:** de familiares contestan con su puntaje. Beals dice que él es don Erminio de nacimiento: +10. Palacios se tienta de risa: −15. Oriol se hace amigo del chofer: −5 y una frase más. Si hay cinco, el quinto queda abajo, como en todo Uber.
- **1 jugador:** igual. **Varios:** el que contesta distinto a la mayoría recibe un codazo.
- **Frases:** chofer: "¿Don Erminio?", "En la foto sale más peladito", "Se ve bien para sus ochenta", "¿Y esos jóvenes son todos nietos?", "Usted no es don Erminio". Grupo: "Tatita, abróchese".

## 11. karting — Karting de carritos
- **Dónde:** `jumbo_portal`, `portal`, `lider`, `pie_andino_mall`, `pumptrack`, o una avenida de la ruta.
- **De lejos:** conos, un semáforo de juguete y tres curados con casco sentados en carritos de supermercado, muy serios.
- **Aviso:** "Carrera de carritos. Cobran inscripción". E: "Inscribirse (2 lucas)". Otro: "Subirse al carrito".
- **Pasos:** el que se inscribe empuja, el que se sube va sentado adelante. Tres, dos, uno: 5 conos (radio 4 m) en un circuito de ida y vuelta de unos 130 m, **dos vueltas**, unos 35 s.
- **Números:**
  - El que empuja lleva `sin_frenos` con fuerza 1.35 (gira apenas, no se cansa). Sin pasajero, 1.25.
  - **Inclinarse:** si doblas a más de 1,6 rad/s por 0,5 s, el pasajero tiene que cargar A o D hacia ese lado. Si no: 35% por segundo de volcarse (−12 de vida, 2 s botados y de vuelta al último cono). Sin pasajero, 15%.
  - Chocar a otro carrito de lado a menos de 1,2 m lo manda 1,5 s al suelo; de frente, los dos.
  - Rivales a 7.4, 7.9 y 8.3 m/s, con 10% por cono de volcarse solos.
  - **1°:** 8 lucas y te quedas el carrito 90 s (llevar a un amigo, curado o caído, sin ir lento). **2°:** 4 lucas. **3°:** un `monster`. **Último:** "Diploma de noveno" y risas. Más de 60 s: descalificado.
- **Amigos:** Jadre entra con su propio carrito como rival, a 8.6 m/s y 25% de volcarse. Valde de pasajero: 10% más rápido en bajada y 10% más lento en subida. Tala, si corre, sale noveno aunque corran cuatro. Pablo reclama la cuota.
- **1 jugador:** se sube solo un amigo del papel "se mete" y se inclina bien 70% de las veces. **Varios:** hasta 4 carritos del grupo; cada pareja paga.
- **Frases:** "¡Me llevai muy rápido!", "¡Dobla! ¡DOBLA!", "Los raritos de la F1 me van a pasear", "Mi cuota de karting está sobrepasada", "Salí noveno", "¡El carro tiene una rueda mala!".

## 12. mesa — La mesa de beerpong
- **Dónde:** botada en la vereda, 100 a 160 m antes del after por la ruta. Sin after esa noche: antes de "un carrete en la vereda" (3 curados y un parlante).
- **De lejos:** una mesa plegable en medio de la calle con un foco encima y un cartel: "Se busca. Hay recompensa".
- **Aviso:** "Falta la mesa pal beerpong". E en una punta: "Tomar esta punta"; en la otra: "Tomar la otra punta".
- **Pasos:** la mesa va siempre al medio entre los dos. No hay amarre: hay que caminar parejo.
- **Números:** entre dos, velocidad 0.75. Uno solo la arrastra a 0.50 con ruido 12 m cada 2 s. Más de 2,8 m de separación o menos de 1 m por 0,6 s, o que boten a uno: se cae, ruido 20 m y **pierde una pata**. Tiene 4; con 0 se acabó. La mesa empuja a la enemiga común que se cruce a 0,8 m. Entrega: 4 lucas más 1 por pata, entrada gratis al after y 30 s extra de fiesta.
- **Amigos:** Prato y Vicho toman una punta solos. Lillo dice "falta 1". Tala se sienta arriba: velocidad 0.60 hasta que lo empujen. Cleme pone la reposera encima. Ilabaca dirige: "a la izquierda, según yo".
- **1 jugador:** un amigo de la máquina toma la otra punta y mantiene 1,9 m (mientras la lleva lo mueve el encuentro, no su IA; si queda a más de 4 m por 3 s, la suelta); 8% cada 10 s de soltarla porque vio un completo. **Varios:** se relevan apretando E sobre el que carga.
- **Frases:** "¡A la cuenta de tres! ¿A la de tres o después de tres?", "¡Pivotea! ¡PIVOTEA!", "Se me resbala", "Ya pesa menos, tiene tres patas", "Yo miro que no venga nadie".

## 13. himno — Pusieron el himno
- **Dónde:** cruce de la ruta, `medialuna` o Plaza del Corral.
- **De lejos:** un parlante enorme sobre un auto y una banda desafinada a 60 m. Es un himno inventado, el de la Rotonda.
- **Aviso:** "Pusieron el himno. FIRMES". Parte solo cuando un jugador **a pie** entra a 18 m: pasar en auto no cuenta. Es parada desde que completas la primera vuelta; si se van todos antes, queda para después.
- **Pasos:** 6 vueltas, unos 32 s. **Suena** 2,2 a 4 s: todos firmes, mano en el pecho (pose automática). **Se corta** 1,6 a 2,6 s: ahí se camina. Cada corte avisa 0,3 s con un rasguño del parlante, y dos de los seis son en falso (0,5 s de silencio).
- **Números:** mientras suena, toda la gente y las enemigas comunes a 35 m quedan tiesas. Al volver la música hay un respiro de `mezcla(0.70, 0.35, c)` s; moverse a más de 0,6 m/s después de eso es falta. Una falta: un tieso te grita y ruido 25 m. Dos: al terminar, las comunes a 35 m te siguen 10 s. **Empujar a alguien mientras suena: la falta es del que empujó.** Al final: sin faltas, 3 lucas por jugador y +10 de vida; con una, 1 luca. Quien se aleja a más de 35 m queda fuera.
- **Amigos:** Maluk avisa "pusieron el himno". Risv lo canta con otra letra: una falta segura. Tuto se emociona de verdad. Tala no se mueve, ni cuando hay que moverse. Los demás se equivocan 8% de las veces.
- **1 jugador:** igual. **Varios:** el último en pararse firme en cada vuelta queda de abanderado (solo la frase).
- **Frases:** "¡Firmes, wn!", "¡Respete!", "Yo me lo sé en inglés", "Favor salir de la disco", "¿Cuántas estrofas tiene esta wea?".

## 14. hielo — El único que lleva hielo
- **Dónde:** parte en el congelador de la bencinera, súper o Líquidos más cercano a la ruta y termina en una previa 120 a 180 m más adelante.
- **De lejos:** congelador con luz azul. Al entrar a 40 m llega un WhatsApp: "traigan hielo pls".
- **Aviso:** "La previa pide hielo. Nadie lleva nunca". E: "Sacar la bolsa de 2 kilos (2 lucas)".
- **Pasos:** se lleva con las dos manos (sin empujar ni trepar), con la barra de hielo sobre la cabeza. Se puede **tirar a un amigo** (Lanzar, hasta 10 m): en el aire no se derrite.
- **Números:** parte en 100. Parado o caminando, −1,1 por segundo; corriendo, −2 y 3% por segundo de que se resbale (−10 y al suelo). Con lluvia se derrite a la mitad. Cada 10 m deja un charquito de 0,8 m por 6 s donde patinan enemigas y amigos. Entrega con 50 o más: 7 lucas, una `piscola` o `bebida` y refugio 10 s. De 20 a 49: 3 lucas. Menos de 20: "trajiste agua", y te la devuelven como `agua`. 20% de las veces, llegue como llegue: "no traigan más, no me cabe": 2 lucas y te quedas con 2 `hielo`.
- **Amigos:** los del papel "se mete" se ponen 8 m adelante para recibir el pase (atajan 80%). Abdo dice que él lleva dos kilos, pero no son premium. Beals le saca un cubo: −3.
- **1 jugador:** los pases los recibe la máquina. **Varios:** en relevo se llega casi sin perder nada.
- **Frases:** "Traigan hielo pls", "¿Nadie más pudo traer?", "¡Pásala, que se me congela la mano!", "Ya no me cabe más hielo", "Esto era hielo cuando salí".

## 15. empanadas — Las empanadas de Bils
- **Dónde:** `copec_dehesa`, `copec_trapenses`, `copec_pronto` o `la_petro`, la que no tenga ronda de cornetes; si solo hay una a mano, en la vereda del frente.
- **De lejos:** humo rico, una bandeja con luz dorada y una señora (`tia_completo`) buscando a quién dejársela.
- **Aviso:** "La señora necesita que le cuiden las empanadas". E: "Cuidar la bandeja (un ratito)".
- **Pasos:** `empanadas` por 22 s: palmada a las manos ladronas, menos a la de la señora. Una vez por run.
- **Números:** 10 empanadas en la bandeja. Quedan 6 o más: 3 `empanada` y 3 lucas. De 3 a 5: 2 `empanada`. Menos de 3: pagas 3 lucas. Un segundo jugador puede cuidar con la misma semilla: vale el mejor puntaje.
- **Si alguien maneja a Beals:** puede robar de verdad: E en la bandeja mientras otro cuida (cada 1,5 s, hasta 4). +8 de vida cada una, y se le restan al cuidador al final.
- **Amigos:** Beals de la máquina es el ladrón estrella de la pantalla: primero las observa y después ataca. Valde pregunta de qué son. Lillo ofrece las 50 que tiene en la casa. Jadre saca la foto.
- **1 jugador:** igual. **Varios:** los que miran gritan de qué lado viene la mano.
- **Frases:** señora: "Un ratito no más, mijo", "¡Esa era MI mano!", "¿Y las que faltan?", "Usted tiene cara de hambre". Amigos: "Mira cómo las observa", "No fui yo, fue el quiltro", "¿Son de queso?".

## 16. lista — Solo con lista
- **Dónde:** `selvatik`, `salvaje`, `one`, `teatro_alicia` o, casi siempre, **la vereda VIP**: un cordón, un portero y un sillón en medio de una calle vacía de la ruta. No hay nada más. Igual piden lista.
- **De lejos:** cordón rojo, un foco, una estufa y un portero (`guardia_candelaria`) muy serio cuidando la nada.
- **Aviso:** "Vereda VIP. Solo con lista". E: "Decir que estás en la lista".
- **Pasos, a elección:**
  - **Hablar:** `preguntas` con memoria: la lista se ve 2,5 s (4 s si pagas 1 luca) y después 3 preguntas de 5 s.
  - **Colarse (mundo):** pasar agachado mientras el portero mira a otro lado (cono de 8 m y 70°, gira cada 3 a 4 s), o caminar pegado a menos de 1,2 m del grupo de curados que entra cada 12 s. Medio segundo dentro del cono y te pillan.
- **Números:** **ganar:** pasa todo el que esté a 5 m: 15 s de sillón, +30 de vida, una `piscola` y 3 lucas entre los cojines, más poder cargado. **A medias o colado:** pasas solo tú, sin piscola. La vida, el poder y el sillón son una vez por noche para cada uno. **Perder:** sales volando 5 m, sin daño, ruido 20 m. Dos intentos por grupo.
- **La lista:** 5 apodos del juego, todos con el número 3, uno tachado y un "+1 de Risv". Preguntas: "¿Nombre?" (uno sin tachar ✔, el tachado, uno que no está) · "¿Qué número eres?" ("El 3" ✔ · "El otro 3" ✔ · "El 4": van dos correctas, `1,2`) · "¿Con quién vienes?" ("Con el 3" ✔ · "Solo, como Ian" · "¿Aquí hay cover?").
- **Amigos:** Risv "tiene lista": `extra` −0.15, y 10% de que no la tenga. Beals se cuela solo y aparece en el sillón. Pepo prefiere quedarse afuera. Vicho pregunta a qué hora era la cosa.
- **1 jugador:** igual. **Varios:** uno le habla al portero (E: lo deja mirando 4 s) y los demás se cuelan.
- **Frases:** "¿Nombre?", "¿Tú eres el 3 o el 3?", "Aquí hay nueve treses", "Ambiente seleccionado", "La vereda está llena, caballero". Amigos: "Tengo lista", "Yo vengo con él".

## 17. tarima — Bájate que te van a echar
- **Dónde:** `selvatik`, `domos`, `terraza_arrayan`, `salvaje`, o un camión con parlantes sobre la ruta.
- **De lejos:** focos, una tarima vacía de 3 × 1,5 m y 5 curados esperando que suba alguien.
- **Aviso:** "La tarima está sola". E: "Subirse y ponerse en T".
- **Pasos:** arriba quedas en pose de T y juntas plata mientras aguantas. Te bajas cuando quieras con Saltar y **cobras lo juntado**. Si te agarra el guardia, nada.
- **Números:** 1 luca por segundo, tope 14. La tarima se mueve: cada 1,5 s un tirón al lado de 4 a 6 m/s que se corrige caminando; si te sales, caes y cobras la mitad. El guardia parte a 20 m, a 0,8 m/s, y acelera 0,12 por segundo: llega a los 12 s. Agarrado: −10 de vida y vuelo de 5 m. Con 11 s o más arriba, además poder cargado. Caben 2: juntan 2 lucas por segundo (tope 20) y se botan entre ellos.
- **Demorar al guardia:** E, "Preguntarle por la lista": lo para 4 s, una vez cada amigo. Los de la máquina con papel "se mete" lo hacen solos; los de "barra" gritan "¡bájate!" cuando está a 6 m.
- **Amigos:** Risv se sube si nadie lo hace en 10 s y aguanta 9. Beals sube con un Tropical Gin en la mano. Abdo pide que no pongan su canción.
- **1 jugador:** con un amigo de la máquina cerca, el guardia para una vez. **Varios:** todos demoran al guardia y uno se lleva los aplausos.
- **Frases:** público: "¡Bájate!", "¡Otra!", "¿Ese no es el de la canción?". Amigos: "Bájate, te van a echar", "PONGAN LA CANCIÓN DE ABDO", "Nono, un minuto más". Guardia: "Caballero. Caballero. Caballero".

## 18. furgon — El furgón de las 3:30
- **Dónde:** `selvatik`, `terraza_arrayan`, `one`, o parado en la ruta. Solo si la bencinera más cercana a la casa acorta 120 m o más.
- **De lejos:** un furgón blanco con la puerta abierta y bocinazos cada 10 s a 60 m. Es el de las 3:30. Viene atrasado.
- **Aviso:** "El furgón de las 3:30 sale en 45 s". E: "Subirse (1 luca por cabeza)". E en la ventana: "Ya, vámonos".
- **Pasos:** 10 asientos. El chofer pasa lista y **falta uno**: un amigo de la máquina (o un curado que nadie conoce) quedó tirado a 35–50 m. Hay que ir a buscarlo y traerlo cargado o a gritos (E a 6 m: camina solo a 2 m/s).
- **Números:** sale a los 45 s, o 3 s después de "ya, vámonos" (se cancela si alguien aprieta E en la puerta). Viaje de 8 s, el reloj avanza 5 minutos y deja a todos en la bencinera más cercana a la casa. Completo: devuelven la mitad y +15 de vida a todos. El que se queda abajo los ve pasar saludando y recibe un WhatsApp con la foto.
- **Amigos:** Pepo se baja antes de partir la mitad de las veces. Tala se queda en la puerta y no se corre: hay que empujarlo. Abdo cuenta a todos dos veces y le da distinto. El que falta es Cleme o Pepo si están; si no, el de menos velocidad.
- **1 jugador:** igual; el que falta es de la máquina. **Varios:** cualquiera puede decir "vámonos". Ahí se ve quién es amigo de quién.
- **Frases:** chofer: "¿Están todos? ¿Seguro?", "Yo salgo a las tres y media, sean las que sean", "Falta uno". Grupo: "El que no está se queda", "Bye bye", "¿Alguien ha visto al que falta?", "Copié la lista y borré a tres".

---

# 3. Los minijuegos

Doce tipos, todos de `SistemaMinis`. `reja` es aparte.

## Reglas para todos
- **Abre:** evento `Mini` con `Para` = slot, `A` = número del encuentro (1 a 18; 0 = práctica), `N` = dificultad, `B` = semilla, `Txt` = `tipo|título|instrucción|dato`. `dato` separa con `;` y, en `preguntas`, los bloques con `/`. Ningún texto trae `|`, `;` ni `/`. Decimales con punto.
- **Responde:** mensaje `mini` con `Txt` = tipo, `A` = puntaje 0..100, `N` = 1, 0.5 o 0. Uno solo, al final.
- **Cierra:** la sala manda `MiniFin` (`Txt` = tipo, `N` = resultado, −1 si fue interrumpido; `A` = lucas ganadas o perdidas). La pantalla se cierra siempre con ese evento, llegue cuando llegue.
- **La tabla manda:** la sala saca el resultado del puntaje, no de `N`. Antes del mínimo, o 3 s después del máximo, es 0.
- **Teclas:** solo WASD o flechas, Espacio, E y mouse. Click izquierdo vale lo mismo que Espacio. E mantenida 1,2 s arranca (se ve un arito).
- **Todo sale de la semilla** (`Azar` con `B`): dos jugadores con la misma semilla ven lo mismo.
- **Entrada:** 1 s de título e instrucción que no cuenta en los tiempos. **Salida:** 0,8 s de resultado antes de mandar el mensaje.
- **Empujón:** si llega un evento `Golpe` con `B` = mi monito, la pantalla salta 0,6 s y pasa lo que dice cada uno.
- **Curadera (solo se ve):** sobre 60 el fondo se mece y sale doble visión suave. No cambia las reglas.
- `m(a, b)` = `Mate.Mezcla(a, b, N)`. Tiempos en segundos.

| tipo | mín | máx | gana desde | a medias desde | con quién |
|---|---|---|---|---|---|
| cornetes | 3 | 35 | 56 | 45 | choro o amigo |
| mods | 3 | 22 | 60 | 40 | solo |
| banquita | 1 | 17 | 60 | 36 | solo o con el de al lado |
| beerpong | 4 | 32 | compara la sala | igual al rival | anfitrión o amigo |
| baile | 20 | 26 | 65 | 45 | todos los que quieran |
| scrum | 2 | 18 | 58 (en grupo, promedio 55) | 43 | hasta 4 juntos |
| fondo_blanco | 5 | 14 | 80 | 55 | COBS o amigo |
| mano | 4 | 20 | 60 | 25 | solo |
| derecho | 5 | 14 | 50 | 30 | solo |
| timbre | 1 | 20 | 80 | 50 | solo |
| preguntas | 3 | 26 | 70 | 50 | solo o en familia |
| empanadas | 20 | 24 | 60 | 30 | solo o el mejor de dos |

### cornetes
Rival de frente, de cuerpo entero. Tira una lista de golpes según la semilla: izquierda, derecha o recto, con 0,6 s entre uno y otro.
- **Teclas:** A y D esquivar, S agacharse, Espacio pegar.
- **Leer:** sube el hombro del lado del golpe (el recto baja las dos manos) y avisa `m(0.85, 0.48)`. El que viene por la izquierda se esquiva con D, el de la derecha con A, el recto con S. El quite dura 0,40 y hay que tenerlo puesto justo cuando llega: apurarse también es fallar.
- **Amague:** probabilidad `m(0, 0.30)`: el hombro baja a la mitad del aviso. Si te moviste, quedas vendido 0,35 y viene otro golpe altiro.
- **Pegar:** después de un buen quite el rival queda abierto `m(0.80, 0.45)`: entran hasta 2 cornetes y cada uno le quita `fuerza` de aguante. Pegarle cerrado choca con la guardia y te atrasa 0,3.
- **Fin:** su aguante en 0 (KO), 4 golpes en tu cara, o la campana a los 35 s.
- **Puntaje:** `50 + 50 × daño/aguante − 12.5 × recibidos`, entre 0 y 100. Con KO tuyo, mínimo 60; si te botan a ti, máximo 40.
- **Empujón:** se pierde el quite. **Se ve:** estrellitas, pelos volando, cachete que rebota. Nada de sangre.
- **Txt:** `cornetes|¡CORNETES!|A y D esquivan, S se agacha, Espacio pega|choro_copec;6;1` → rival (id de ficha); aguante; fuerza.

### mods
Ventana de instalación vieja. La barra sube en 2 s y se pega en 99%.
- **Teclas:** Espacio.
- **Regla:** una aguja va y viene cada `m(1.9, 1.1)`; la zona verde "100%" mide `m(0.16, 0.07)` de la barra. Hay que clavarla `clavadas` veces. Cada acierto achica la zona 15% y apura la aguja 15%. La zona salta de lugar cada 1,2 a 2,5 s, con 0,25 de parpadeo antes.
- **Fallo:** ventana de error y 1 s bloqueado. Al llegar a `fallos` se cae la instalación.
- **Puntaje:** `100 − 22 × fallos − (segundos sobre 10)`; si se cae o pasan 22 s, máximo 39.
- **Empujón:** la aguja salta 0.2. **Errores:** "Falta donut.dll", "¿Reiniciar ahora? Sí o sí", "No es un bug", "Buscando key europea".
- **Txt:** `mods|Instalando Pata de fibra|Espacio justo en el 100%|pata_de_fibra;3;3` → mod; clavadas; fallos que lo botan.

### banquita
Los párpados del monito por dentro; al medio se ve la calle, cada vez más borrosa.
- **Teclas:** Espacio de a toquecitos; A y D para la cabeza.
- **Regla:** apertura de 0 a 1, parte en 0.7. Cae `m(0.22, 0.42)` por segundo y 4% más rápido cada segundo. Cada toque sube 0.11 (uno cada 0,12 s como máximo). Sobre 0.92 se te seca el ojo: por 1,5 s cae al doble. Cada 4 a 7 s se te va la cabeza para un lado: tecla contraria en 0,9 s o pierdes 0.25. Con `codazos = 1`, +0.3 cada 5 s.
- **Fin:** cumplir los segundos, o apertura 0 = dormido.
- **Puntaje:** despierto, `60 + 40 × (tiempo entre 0.25 y 0.92) / total`; dormido, `59 × t / total`.
- **Empujón:** +0.2, te despabila. **Se ve:** sueños que se asoman al cerrar (un completo, la micro directa, la reja).
- **Txt:** `banquita|La banquita de Abdo|Espacio de a poquito, sin pelar el ojo|15;1` → segundos; codazos.

### beerpong
Mesa en perspectiva, 6 vasos en triángulo (3, 2, 1).
- **Teclas:** mouse o A y D para apuntar; mantener Espacio carga, soltar tira.
- **Regla:** la mano se mece `m(0.35, 1.2)` vasos de ancho. La fuerza sube a tope en 0,9 s y vuelve a bajar. Cada fila pide la suya: 0.50, 0.62 y 0.74, con error de ± `m(0.055, 0.030)`. Cae en el vaso libre más cercano a la mira si está a menos de medio vaso. 7 s por tiro, o tira solo.
- **Rival:** entre tiro y tiro lanza él (1 s) y mete según `aciertos`. Contra un amigo, `aciertos` vale −1: no se muestran y compara la sala.
- **Puntaje:** `100 × metidos / tiros`.
- **Empujón:** suelta el tiro que esté cargando. **Se ve:** la pelota rebota en la frente del público.
- **Txt:** `beerpong|Beerpong|Apunta, mantén Espacio y suelta|6;4;2;anfitrion_after` → vasos; tiros; aciertos del rival (la sala tira 4 veces con 0.45); rival.

### baile
Cuatro carriles de flechas que caen; al fondo, el monito baila lo que aprietas.
- **Teclas:** WASD o flechas.
- **Regla:** `m(100, 132)` golpes por minuto durante `segundos`. Una flecha por golpe; en 25% de los golpes, media más; dobles solo si N pasa de 0.6. Perfecto ±0,07, bien ±0,14. Ocho seguidas prenden las luces. Los carriles se cruzan una vez por canción si N pasa de 0.5, con 1 s de aviso.
- **Puntaje:** `100 × (perfectos + 0.6 × bien) / flechas`.
- **Empujón:** se pierden las flechas de 0,6 s. **Final:** pose según `pose` (`t`, `helicoptero`, `gusano`).
- **Txt:** `baile|La pista|Flechas al ritmo|cumbia;24;t` → sonido; segundos; pose.

### scrum
Dos montones de monitos empujándose, vistos de lado, y un pito.
- **Teclas:** A y D alternadas; Espacio para aguantar.
- **Regla:** "Agáchense... toquen... ¡YA!": apretar antes del YA parte con −0.15. Posición de −1 a 1, parte en 0. Cada cambio entre A y D hecho 0,16 a 0,40 s después del anterior empuja `0.04 × fuerza`; más rápido patina (0), más lento da la mitad. El rival empuja `m(0.10, 0.22)` por segundo. Cada 3 a 4 s su montón se infla (aviso 0,5): mantener Espacio 0,8 s o pierdes 0.12.
- **Fin:** llegar a 1 o a −1, o 18 s.
- **Puntaje:** `50 + 50 × posición`.
- **Empujón:** suma 0.05 a tu favor: el único caso en que ayuda.
- **Txt:** `scrum|Scrum contra el COBS|A y D alternadas, sin patinar. Espacio aguanta|1.50;del_cobs` → fuerza; rival.

### fondo_blanco
Una jarra y tu cara de perfil.
- **Teclas:** mantener Espacio empina, soltar baja.
- **Regla:** inclinación de 0 a 1: sube 0.9 por segundo, baja 0.7. La ideal es `0.25 + 0.70 × (1 − lleno)` y se corre a medida que tomas. Dentro de ± `m(0.13, 0.07)` la jarra baja 0.14 por segundo. Pasado, se te cae en la polera al mismo ritmo (chorreado). Corto, no baja nada. Dos o tres hipos por jarra mueven 0.12 de golpe, con 0,3 de aviso en la guata.
- **Rival:** termina en `segundos` (la sala manda `m(11, 8.8)`); se ve su jarra al lado.
- **Fin:** jarra vacía, o 2 s después del rival.
- **Puntaje:** `100 × tomado − 60 × chorreado − 15 × (segundos después del rival)`, entre 0 y 100.
- **Empujón:** +0.15 de inclinación.
- **Txt:** `fondo_blanco|Fondo blanco|Mantén Espacio para empinar, suelta para bajar|9.5;del_cobs` → segundos del rival; rival.

### mano
Dos manos a los lados; al fondo, la cabeza del segurito gira.
- **Teclas:** mantener Espacio estira la mano; al final, WASD.
- **Regla:** el segurito mira para otro lado `m(1.8, 1.0)`, avisa `m(0.50, 0.28)` (silba y mueve la oreja) y mira 0,8 a 1,4 s. Estirando avanzas 0.28 por segundo; soltar guarda la mano en 0,1 s sin perder lo avanzado. Tenerla afuera más de 0,12 s mientras mira es una sospecha. Con `sospechas` te pillan.
- **Saludo:** al llegar a 1 salen 3 flechas para copiar en 3 s (palma, puño, giro).
- **Puntaje:** `100 − 25 × sospechas − 10 × errores del saludo`; pillado o 20 s, 0.
- **Empujón:** si está mirando, cuenta como sospecha. **Se ve:** cuando mira, los dos silban y se rascan la cabeza.
- **Txt:** `mano|Hacer mano|Mantén Espacio cuando no mire. Después copia el saludo|segurito;3` → quién vigila; sospechas que te pillan.

### derecho
Tu monito de espalda sobre una línea de tiza que se arranca.
- **Teclas:** A y D.
- **Regla:** camina solo. La inclinación se va sola hacia el lado al que ya caíste: `aceleración = m(1.2, 2.8) × inclinación + ruido de m(0.15, 0.60)`. A y D empujan 2.4 al lado contrario. Pasar de `ancho` es pisar afuera: vuelves al centro y pierdes 0,6 s. Sin salidas disponibles, reprobado.
- **Puntaje:** `100 × (1 − promedio de |inclinación| / ancho) − 15 × salidas`; reprobado, 0.
- **Empujón:** 0.4 de inclinación de golpe. **Se ve:** la línea hace curvas que no existen y el paco mueve el cono.
- **Txt:** `derecho|Camine derechito|A y D para no salirte|10;3;pacos;1.25` → segundos; salidas que te reprueban; quién mira; ancho (1.0 normal, 1.25 con chicle).

### timbre
El botón al centro, enorme y brillante. Tu dedo.
- **Teclas:** mouse, o WASD.
- **Regla:** el dedo se mueve en un círculo de radio 1, parte en 0.8. El timbre lo atrae `m(0.35, 0.95)` por segundo, y 50% más al final. Tú lo mueves a 1.6 por segundo como máximo. Más de 2 s pegado al borde se te cansa el brazo y vuelve a 0.65. Cada 3 a 5 s viene un antojo ("¿y si lo toco poquito?"): 0,8 s con 1.8 veces la fuerza. Con `sujeto = 1`, la mitad de la atracción.
- **Fin:** contestan a los `segundos`, o el dedo pasa 0,15 s a menos de 0.12 del botón.
- **Puntaje:** 100 si contestan; si suena, `60 × t / segundos`.
- **Empujón:** 0.25 hacia el timbre. **Se ve:** en el celular, "Ya bajo", "voy", "5 min".
- **Txt:** `timbre|El que toca el timbre pierde|Aleja el dedo con el mouse o WASD|15;0;Lillo` → segundos; sujeto; dueño de casa.

### preguntas
Una cara grande te mira y espera. Tres respuestas.
- **Teclas:** A izquierda, S centro, D derecha, o click.
- **Regla:** si hay memoria, el texto se muestra esos segundos y se tapa con una mano. Después, una pregunta tras otra con su reloj; no contestar es fallar. Con N sobre 0.5, en cada respuesta bailan las letras del medio de una palabra ("cehla"). La cara cambia con cada fallo.
- **Correcta:** número 1 a 3; varias con coma (`1,2`); `*` = vale cualquiera; `=k` = la misma respuesta que diste en la pregunta k (se compara el texto).
- **Puntaje:** `100 × aciertos / preguntas`.
- **Empujón:** marca al azar.
- **Txt:** `preguntas|¿Don Erminio?|Contesta con A, S o D|4;0;/¿Cuántos nietos tiene?;*;Siete;Ninguno que llame;Perdí la cuenta/¿Y la rodilla?;2;¿Qué rodilla?;Ahí, con el frío;Tengo un after/¿Cuántos nietos me dijo?;=1;Perdí la cuenta;Siete;Ninguno que llame` → primer bloque: segundos por pregunta; segundos de memoria; texto de memoria (renglones separados por coma; **el que parte con `-` va tachado**: `Risv 3, -Ian 3, Tala 3, …`). Después un bloque por pregunta: texto; correcta; tres respuestas, que la sala ya mandó revueltas.

### empanadas
Bandeja al centro con 6 lugares (3 × 2) por donde se asoman manos.
- **Teclas:** click en la mano, o WASD para elegir el lugar y Espacio.
- **Regla:** sale una mano cada `m(0.95, 0.60)` y se queda `m(1.25, 0.75)`. 18% son de la señora (manga floreada y anillo): esas no. 12% amagan y salen por el lugar de al lado. El ladrón estrella mira 0,6 s con los ojos asomados y después saca de a dos. Mano ladrona sin palmada: −1 empanada. Palmada a la señora: −1 y un chancletazo que tapa la pantalla 0,5 s. Dos manos a la vez solo si N pasa de 0.5.
- **Fin:** a los `segundos`, o cuando no quede ninguna.
- **Puntaje:** `10 × empanadas que quedan`.
- **Empujón:** palmada al aire en el lugar elegido.
- **Txt:** `empanadas|Las empanadas de Bils|Palmada a las manos, menos a la de la señora|10;22;beals` → empanadas; segundos; ladrón estrella (id de ficha; `quiltro` si Beals es el que juega).

---

# 4. Eventos al azar

Cosas chicas, sin pantalla ni aviso previo. Cada 40 a 90 s, 3 a 6 por run, sin repetir, a 10–30 m de un jugador y nunca durante un encuentro o con la jefa a menos de 40 m. Los cinco primeros los pidió el dueño: al menos dos de esos por run.

| id | Qué pasa y números |
|---|---|
| choque_bandejon | Un `curao_bandejon` se sube con el auto al bandejón entre el McDo y la calle (si no, a la mediana más cercana): frenazo, bocina pegada, humo. Entre dos, con E 4 s, le empujan el auto: 5 lucas (solo, 9 s y 3 lucas). Sacarlo y sentarlo en la vereda: +20 de vida. Sirve de escondite. A los 30 s llegan los pacos: ojo si llevas mota. "¿Quién puso esto aquí?" |
| jotea | `la_que_jotea` se te pega con piropos tontos. Seguirle el juego 6 s: 40% poder cargado, 30% 3 lucas, 30% un número falso y −1 luca. Alejarse la ofende: grito, ruido 20 m. Con otro amigo a 3 m, la mitad de las veces se cambia a él. "¿Te caíste del cielo o del bandejón?" |
| pegote | `el_pegote` no para de hablar: te sigue a 1,5 m, `lento` 0.85 y un globo cada 2 s. Se va a los 20 s, o si pasas a menos de 2 m de otro amigo (se le pega a él), o con Tala: se quedan los dos y quedas libre. "Y ahí le dije... no, espérate, antes de eso..." |
| el_monje | Se te pega hasta 25 s: todo lo que pasan es de su viejo, `lento` 0.80 y efecto `monje`: si compras, 30% sale gratis y 70% el doble. E, "el viejo de otro es más dueño": queda pensando 8 s. |
| funado_cobs | Te busca pelea a 20 m: embiste (14 de daño, avisa 0,7 s). Más de 10 s a su lado: **funado por asociación** 30 s (efecto `funado`: nadie te vende). Se va si le apuntas con la linterna a menos de 8 m. |
| confundido | Uno te abraza: "¡Marcelo!". E, "Sí, soy Marcelo": 60% te devuelve 3 lucas que te debía, 40% te cobra 2. |
| quiltro_ladron | Un quiltro te saca la comida de la mano y corre 25 m. Si lo alcanzas en 12 s la recuperas; si se la dejas, te acompaña 40 s ladrando a las enemigas. |
| foto | Tres curados piden una foto: E y quedarte quieto 3 s. 2 lucas y un flash que aturde 2 s a las comunes a 8 m. Si te mueves: "salió movida", otra vez. |
| regadores | Se prenden los regadores del pasto 15 s: los que cruzan quedan mojados, −10 de curadera, −5 de batería, y todos patinan. |
| alarma | Empujar o chocar un auto estacionado prende la alarma: ruido 35 m por 8 s. E 2 s en la puerta la apaga; 20% de que quede abierto con 2 lucas en el cenicero. |
| scooter | Scooter botado: E y va, solo o de a dos, 200 m a 9 m/s sin ruido. Con más de 70 de curadera, 10% por segundo de irse a los arbustos (−10). Si maneja Lillo se demora 47 minutos (0.7 de velocidad). |
| cumpleanera | Una cumpleañera sin nadie que le cante. E 4 s para cantar: +10 de vida a todos por cada amigo que se suma, y torta. Uno solo da pena: +5. |
| karaoke | Alguien canta en un balcón. Aplaudir 5 s (E): te tira 2 lucas o un zapato (−3), mitad y mitad. |
| lata | Pichanga con una lata entre dos conos: se patea empujándola. Gol: 2 lucas. Tres del grupo: 5 más y se acaba. |
| carrera | Un amigo de la máquina te reta: "te apuesto que llego antes al poste", 80 m. E acepta. Ganas 3 lucas; pierdes 1. |
| prestame | WhatsApp: "¿alguien tiene un horno eléctrico que me preste hasta las 10?" (o túnica, escalera, gorro de pirata). El objeto brilla a 40–80 m y pesa (0.7): llevarlo al letrero en 45 s son 5 lucas. |
| soy_pepo | WhatsApp a todos: "¿Corremos hasta la esquina?". 8 s para apretar E (**Voy**); no apretar es **Soy pepo**. Todos Voy: `rapido` 1.15 por 20 s al grupo. Si gana pepo: +40 de pila a todos, y el que votó Voy corre solo (`rapido` 1.25 por 10 s). |

---

# 5. La carta

36 items con ficha: 19 por programar (**N**), 6 nuevos que el módulo de lugares ya hizo (**L**: aquí va su número real) y 11 de siempre. Los demás del `CatalogoItems` (linterna, bocina, petardo, parlante, cono, ron, curita, antibiótico…) siguen igual y se venden donde diga la tabla de lugares. Precios en lucas. Ícono: clave de `Iconos` y, entre paréntesis, lo que cambia.

## Comida
| id | nombre | precio | dónde | efecto exacto | descripción en pantalla | ícono |
|---|---|---|---|---|---|---|
| completo | Completo | 4 | las tres Copec, la tía | vida +30, curadera −12 | "El bajón oficial. No lo dejes solo cerca de Beals" | completo |
| hamburguesa | Hamburguesa | 5 | McDo, Streat, Burger King, Uncle Fletch | vida +40 | "Bigmac porfavor. Lo de siempre" | hamburguesa |
| papas | Papas | 2 | McDo, KFC, Streat, bares | vida +18 a ti y al amigo a 4 m | "Se comparten. Es la ley" | papas |
| turbo_tasty **L** | Turbo Tasty | 7 | McDo | vida +60 y `lento` 0.8 por 5 s | "Vegetales no, más salsa sí. Quedas turbo pesado" | hamburguesa (salsa naranja) |
| vasito_cheddar **N** | Vasito de cheddar | 2 | McDo | `bajon` 1.4 por 60 s: la próxima comida cura 40% más | "No es la piscina. Nunca más va a ser la piscina" | cafe (amarillo) |
| piscina_cheddar **L** | Piscina de cheddar | 6 | McDo, no sale en la pantalla | **por programar:** se consigue insistiendo: E 1,5 s en "Preguntar por la piscina", una vez cada 4 s; desde la tercera, 25%. Una por run. **Usar:** untan todos, vida +25 a los que estén a 3 m. **Lanzar** (ya está): charco pegajoso de 3 m por 14 s | "Ya no existe. Esta tampoco" | caja (dorada) |
| cajita_feliz **N** | Cajita feliz de bloques | 4 | McDo | vida +10 y juguete: 40% `bocina`, 30% `linterna_buena`, 30% `cono`. A Beals siempre linterna | "Trae juguete. No es pa niños, es pa Beals" | caja (roja) |
| empanada **N** | Empanada | 3 | LA Copec, Copec Av. La Dehesa | vida +20. Lanzada a un quiltro: te sigue 40 s | "Cómprala antes de que la vea Bils" | empanada |
| siete_carnes **N** | Burga de 7 carnes y 5 tocinos | 11 | Streat | con 1 a 3 amigos a 3 m: vida +30 a cada uno y `lento` 0.9 por 8 s. Solo: vida +80, `lento` 0.7 por 15 s | "Solo es una hazaña. Con amigos es una comida" | hamburguesa (alta) |
| balde_champions **N** | Balde Champions | 9 | KFC | 8 usos. Con un amigo a 8 m, vida +8; solo, +4 y frase triste. Al acabarse queda de casco (`cono`) | "Comer KFC solo es lo más triste que hay" | caja (a rayas) |
| picante **N** | La picante moderada | 4 | KFC | vida +15 y `rapido` 1.3 por 8 s; la común a menos de 3 m queda aturdida 1,5 s (una vez cada una). Sin tomar nada en los 12 s siguientes: −10 y grito de 25 m | "Pica, pero no se va en volá. A veces sí" | papas (con llama) |
| combo_499 **N** | Combo de las 4:99 | 5 | Burger King | vida +35, pila +20. **Gratis entre 4:57 y 5:00.** A las 5:00 el local cierra | "Cierran a las cinco. Corre" | hamburguesa (con reloj) |
| pizza **N** | Pizza de bordes quemados | 5 | Brunapoli | 4 usos: vida +10 y curadera −8. 25% sale quemada: vida +4 por uso, a Tfer +20 | "Nadie cuida el horno. Suerte" | torta (roja) |
| miguelayo **N** | Miguelayo | 6 | la tía | al comerlo: 40% vida +50; 25% vida +30 y huella de mayo (`marcada` 10 s); 20% te dieron una burga, vida +25; 15% es de oro: +9 lucas | "¿Qué es un miguelayo?" | completo (dorado) |
| torta **N** | Torta topada | 8 | Paseo Los Trapenses | 4 usos: vida +12 a todos en 3 m. Con Valde a 3 m, cada corte gasta dos | "Hay que llevarla con cuidado. Y lejos de Valde" | torta |
| trencito **N** | Trencito chico | 1 | Jumbo, Líder, malls | `regenera` 1.5 por 8 s, se come corriendo; al amigo a 2 m también le toca | "¿Qué es un trencito chico? Una barra de chocolate, wn" | barrita |

## Copete y para seguir
| id | nombre | precio | dónde | efecto exacto | descripción en pantalla | ícono |
|---|---|---|---|---|---|---|
| chela | Chela | 2 | Líquidos, bares, Streat | `Tomar` 12, vida +10 | "1 chela, 1 km" | chela |
| six_pack **L** | Six pack | 8 | Líquidos | una `chela` para ti y para cada amigo a 7 m | "Alcanza pa todos si no viene Tala" | chela (caja) |
| piscola | Piscola | 3 | Líquidos, bares | `Tomar` 25, `valiente` 20 s | "Setenta treinta. Setenta de pisco" | piscola |
| promo **L** | La promo con hielo y bebida | 7 | Líquidos | se abre y salen 2 `piscola`, 1 `bebida` y 1 `hielo`; lo que no te cabe queda en el suelo | "¿Te alcanza pa la promo? Pa media sí" | piscola (botella) |
| tropical_gin | Tropical Gin al tiempo | 3 | Líquidos | `Tomar` 10 y pila +40 | "El trago oficial de Beals" | piscola (rosada) |
| tequila **N** | Tequila (que puede o no ser de chocolate) | 6 | Líquidos, Flannery's | 50%: `Tomar` 30, grito de 25 m y las comunes a 6 m aturdidas 1,5 s. 50% chocolate: `Tomar` 8 y vida +15. Cerrado, paga la entrada del after | "No se sabe hasta que se abre" | agua (dorada) |
| pipeno **N** | Bidón de pipeño | 3 | Líquidos, Jumbo, Líder | 4 usos: `Tomar` 15. Con un `helado` en el bolsillo se gastan los dos y sale un **terremoto**: `Tomar` 35, comunes a 5 m al suelo 2 s, jefas `lento` 0.6 por 2 s, ruido 30 m | "Con helado de piña es otra cosa. Es un temblor" | agua (blanca) |
| fanta **N** | Cantidad sideral de fanta | 2 | Líquidos, La petro, Jumbo | 3 usos: pila +40. Con una `chela` en el bolsillo la gasta y hace **fanschop**: `Tomar` 6, vida +15, pila +30 | "Comprar una fanta PLS" | bebida (naranja) |

## Para despertar y salvarse
| id | nombre | precio | dónde | efecto exacto | descripción en pantalla | ícono |
|---|---|---|---|---|---|---|
| agua | Agüita | 1 | casi todas partes | curadera −25 | "La opción triste. Y la inteligente" | agua |
| cafe | Café sin azúcar, con 2 de amargor | 2 | las Copec, McDo, la tía, Paseo | pila +60, curadera −10 | "Despierta. No mejora el ánimo" | cafe |
| monster | Monster | 3 | bencineras | `pila_infinita` 8 s, después 6 s `lento` 0.75 | "Mango loco, como Ian llegando a Europa" | monster |
| suero **L** | Suero pa la caña | 5 | Farmacia | curadera −40, vida +25 | "Manito de electrolitos, porfavor" | antibiotico (azul) |
| chicles **N** | Chicles para todo el año | 1 | LA Copec, La petro, Farmacia | 4 usos (Tala 5: los guarda y los repite). `aliento` 60 s: no te huelen la mota y el alcotest va con ancho 1.25 | "Revisa que no sean los que ya masticó Tala" | caja (verde) |
| perfume **N** | Perfume pa la shorty | 3 | Farmacia, Mall Vivo | 3 usos: la mina a menos de 4 m `encantada` 5 s y `aliento` 30 s para ti. Dos seguidos: los amigos tosen, ruido 10 m | "Lo andaba buscando el micrero" | antibiotico (rosado) |
| bolsa_waja **N** | Bolsa pa la waja | 1 | Pronto Copec, La petro | funciona sola: si te vas de waja no te caes, no hay charco y quedas `lento` 0.85 solo 3 s. Te deja una `bolsa_llena` | "Duerme afuera, pero con bolsa" | caja (blanca) |

## Para el camino
| id | nombre | precio | dónde | efecto exacto | descripción en pantalla | ícono |
|---|---|---|---|---|---|---|
| hielo | Bolsa de hielo | 2 | Líquidos, La petro, LA Copec, Jumbo | lanzado: piso resbaloso 2,2 m por 16 s. Paga la entrada del after | "Todos piden. Nadie lleva" | hielo |
| donuts | Caja de donuts | 3 | Pronto Copec, Shell y Upa | lanzada o convidada: los pacos y el segurito se olvidan de ti (25 s en el suelo; convidada, 40 s) | "Esa caja ya estaba abierta" | donuts |
| aceite_oliva **L** | Aceite de oliva | 3 a 8 | todas las bencineras, cada una con su pizarra | usar o lanzar (ya está): charco de 2 m por 12 s. **Por programar: se vende** en cualquier bencinera a su precio menos 1; 4 ventas por run | "Está pa arbitrar. Buy high, sell low" | agua (verde) |
| velas **N** | Velas, no linternas | 3 | Jumbo, Líder | 3 usos: vela de 4 m por 25 s; las comunes no entran y alumbra | "Más romántico. Y no gasta batería" | vela |
| mota **N** | Mota | 1 el vago, 4 la mano (sale de a dos) | no se vende en locales | ver 6 | "Puede ser orégano" | papel (verde, con humo) |

`oregano` y `bolsa_llena` no se venden, pero son items. `oregano`: la próxima comida cura +8 ("Pablo lo agradece"). `bolsa_llena`: se lanza a 8 m, las comunes a 5 m arrancan (`Aviso "susto"`), las jefas dudan 1,5 s; llevarla más de 30 s hace que los amigos comenten.

**Pizarra del aceite:** `tramo = piso((Hora − 4.1167) / 0.4)` (cambia cada 91 s reales); `azar = Azar(semilla ^ (índice del lugar × 7919) ^ (tramo × 104729))`; `precio = 3 + azar.Entre(0, 6)`; después, con probabilidad 0.10, "−32%": `max(2, redondear(precio × 0.68))`. Es una función pura: la pantalla y la sala calculan lo mismo.

## Qué vende cada lugar
| lugar (id) | carta |
|---|---|
| liquidos, botilleria | chela, six_pack, piscola, promo, tropical_gin, tequila, pipeno, fanta, ron, hielo |
| mcdonalds | hamburguesa, turbo_tasty, papas, vasito_cheddar, cajita_feliz, cafe, agua, helado |
| copec_trapenses | completo, empanada, aceite_oliva, cafe, monster, chicles, hielo, cargador, agua |
| copec_pronto | completo, donuts, cafe, monster, bolsa_waja, aceite_oliva, cargador, agua |
| copec_dehesa | completo, empanada, aceite_oliva, cafe, monster, agua |
| la_petro | hielo, fanta, monster, bolsa_waja, chicles, aceite_oliva, linterna_buena, agua |
| shell_trapenses | cargador, aceite_oliva, monster, linterna_buena, bocina, agua |
| shell_pie_andino | donuts, cargador, aceite_oliva, monster, petardo, agua |
| streat | siete_carnes, hamburguesa, papas, chela, bebida |
| wendys (KFC) | balde_champions, picante, papas, bebida, agua |
| burger_king (hasta las 5:00) | combo_499, hamburguesa, papas, bebida |
| brunapoli | pizza, chela, bebida, agua |
| uncle_fletch | hamburguesa, papas, chela, piscola, agua |
| flannerys | chela, piscola, tequila, papas, agua |
| farmacia | cura_peste, suero, perfume, chicles, curita, antibiotico, agua |
| jumbo_portal, lider, pie_andino_mall | trencito, velas, pipeno, fanta, hielo, petardo, parlante, pano, cargador |
| portal | trencito, cono, bocina, cargador, helado |
| vivo | trencito, perfume, cargador, bocina, helado |
| paseo_trapenses | torta, trencito, cafe, helado |
| tia_completo (personaje) | completo, miguelayo, papas, bebida, cafe |
| heladero (personaje) | helado, agua |
| teclados, borderio | cerrados, con cartel: "cerró" |

---

# 6. Copete y mota

## Copete (ya está en la base: `Sala.Tomar`, `Sala.IrseDeWaja`)
- Todo trago pasa por `S.Tomar(m, grados, item)`. Cada uno da 24% más de velocidad por 13 s.
- Todos se tambalean siempre, más mientras más copeteados. Nadie baja de 14 de curadera, tampoco con agua, suero o siestas.
- Sobre 86 se llena la waja: si no paras, vomitas ahí mismo, te caes, dejas el piso resbaloso y quedas lento un rato. "1 chela 1 km, hasta wajear".

## Mota
- Usarla deja `volado` 40 s: las enemigas te ven a 35% menos de distancia y la comida cura 60% más (`bajon` 1.6), pero caminas 8% más lento, se te escapan frases y todo se ve más blando.
- Con más de 75 de curadera encima te da *la pálida* (`palida`): 7 s casi sin moverte.
- Los pacos y el segurito la huelen a 10 m si la llevas o la estás usando, salvo con `aliento`.
- El que vende es un personaje inventado. El Tuto está ahí webeando con él, no vende ni compra. Ningún amigo vende.
- Tono de caricatura: un puchito verde con humo, sin instrucciones ni detalles reales.

---

# 7. Calce con otros módulos

**Encuentros**
- Archivos en `Nucleo/Sim/Encuentros/`: `ModuloEncuentros.cs` (selección, ciclo, minijuegos), un archivo por grupo de encuentros, `Eventos.cs`, `Items.cs` y `CartaLugares.cs`.
- Personajes: `S.CrearNpc`, **`Mente` propia y `Dueno = −1`**: así `ModuloGente` no los maneja y el director no los borra cuando hay más de 26. Se mueven con `S.MoverNpc`. Parten con `Hostil = false` (el choro y el funado son enemigas en su ficha: solo se enojan cuando corresponde). Al cerrar, `Caduca = 20`. No más de 12 personajes de encuentros a la vez.
- `rive_mods` sale de `ModuloDirector.Mios` en `AlConectar`: siempre lo maneja Encuentros (si no hay `mods_mcdo` esa noche, no aparece). `dependiente_liquidos`, `pacos`, `guardia_candelaria` y `tia_completo` siguen siendo del director; las copias que usa un encuentro llevan `Mente` propia, salvo los `pacos` del alcotest.
- Cada interactuable lleva `Prioridad = 1` y su `Texto` devuelve `null` cuando no corresponde: al terminar reaparece la tienda o la banca de siempre.
- Entre runs el módulo recuerda qué encuentros quedaron afuera: eso no se borra en `TerminarRun`.
- `UsarItem` de los items nuevos vive aquí (Encuentros corre antes que Items). Para lanzarlos se mira `Boton.Lanzar` en `Tick`, antes de que lo haga Items.
- `bolsa_waja`: al llegar el aviso `waja` se borra el `Vomito` recién creado de ese monito, se saca `lento`, se pone `lento` 0.85 por 3 s y se lo deja `DePie`.
- Avisos que emite para finales, premios y audio: `gano_mini` / `perdio_mini` (txt = tipo), `skip` (se durmió en la banquita), `encuentro` (txt = id, al partir) y, en la redada del after, `patrulla` para el que no tiene con qué pagar.

**Hub:** la barra de la disco practica minijuegos con el aviso `practicar` (txt = tipo): `ModuloEncuentros` abre el `Mini` con `A` = 0, N 0.30, sin apuesta ni premio. Si el hub prefiere abrirlo él (para bloquear el movimiento), que mande `Txt = Minis.DePractica(tipo, S.Azar).Txt`, nunca un texto propio. Tiene que funcionar en `Fase.Lobby`, donde no corre `Tick`: basta con escuchar `AlAviso` y `AlMensaje`.

**Lugares e Items** (contra lo que hay en `mod/lugares`, commit 62257d4)
- El enchufe ya existe: `CatalogoItems.Carta = CartaLugares.Ofertas`. Devuelve `null` para un lugar que no está en la tabla (usa la lista de siempre) y **lista vacía** si está cerrado. Como solo recibe id y mundo, `CartaLugares` guarda `Semilla` y `Hora`: la sala las pone en cada `Tick` y el cliente, desde `EstadoRun`, antes de abrir la tienda.
- Los 19 items por programar, `oregano` y `bolsa_llena` se agregan **al final** de `CatalogoItems.Todos` (quedan 77).
- `ModuloLugares.Vender`, tres líneas: no vende a quien tenga `funado`; con `monje`, 30% gratis y si no, el doble; `vasito_cheddar` gratis para Tuto.
- `ModuloItems.Comer`: multiplica la vida por `m.Fuerza("bajon", 1)`; el del vasito se gasta en una comida, el de `volado` dura lo que dura.
- Hoy nadie les compra a los personajes que caminan. Hay que ponerles caja a `tia_completo` y `heladero` (un `PonerVenta` con `Sigue` = id del personaje); si no, el miguelayo no se consigue.
- `liquidos` tiene que existir en el mapa, a menos de 120 m de la disco. Mientras no esté, sirve `botilleria`, que queda lejos.

**Gente**
- `ConductaPaco`: al elegir a un jugador emite el aviso `prueba_paco` y espera `prueba_lista` (txt `1`, `0.5` o `0`) hasta 16 s; con eso aprueba o pasa el parte. Si nadie contesta, sigue con su prueba caminando en la calle. A los amigos de la máquina los despacha como ahora.
- `Huele`: no cuenta a quien tenga `aliento`.

**Amigos**
- Efecto **`puesto`** en un monito de la máquina: `Poner("puesto", segundos, radio, idEntidad)` = "anda a esa entidad y quédate a ese radio, mirándola". Así los encuentros los llaman a la ronda, a la punta de la mesa o al carrito. Se suelta solo si hay una enemiga a 8 m o un caído.
- A los amigos de la máquina nunca se les escribe `Monito.Mini`: la sala resuelve su parte.

**Fichas que faltan** (si no están en `personajes.json`, se agregan en `Catalogo.AgregarInvocados`, como hizo poderes): `choro_copec`, `del_cobs`, `anfitrion_after`, `vago_disco`, `vende_mota`, `curao_bandejon`, `la_que_jotea`, `el_pegote`, `dependiente_liquidos` y una nueva, **`colado`**: "El Colado", clase ambiente, el curado genérico de rondas, fiestas y carreras. Vida 60, velocidad 3.6. Frases: "¿Tú conocí al dueño?", "Yo venía con otro grupo", "¿Queda hielo?", "¡Uuuuh!", "Esto en mi época era distinto".

**Nuevos en los enumerados:** `TipoObjeto.Mesa = 15`, `Carrito = 16`, `Utileria = 17` (con `Extra`: 0 puerta del after, 1 parlante, 2 tarima, 3 cordón, 4 sillón, 5 bandeja, 6 meta, 7 cono, 8 congelador, 9 letrero, 10 pendrive, 11 tarro con fuego, 12 lata, 13 torta, 14 objeto prestado, 15 bolsa de hielo); `TipoAuto.Furgon = 5`.
**Efectos nuevos:** `puesto`, `bajon`, `aliento`, `funado`, `monje`, `en_after`, `respeto_copec`. Se reusa `pase`, de Gente.
**Sonidos nuevos:** `timbre`, `himno`, `barra`, `aguja` (mods), `pelota`. Se reusa `campana`, de Gente.

**Pruebas mínimas:** en 200 semillas y para cada destino salen 7 u 8 encuentros, siempre con cornetes y vago, ninguno a más de 200 m de la ruta; ningún encuentro del dueño falta dos runs seguidas; todo minijuego abierto se cierra (contestado, vencido, golpeado o desconectado); una apuesta interrumpida se devuelve entera; cada puntaje cae en el resultado que dice la tabla.

---

# 8. Reglas de contenido
Los del COBS son rivales deportivos de broma, inventados: nadie real, ningún nombre, nada clasista ni violento de verdad. Los cornetes son de caricatura: estrellitas, mareo y a otra cosa. Las casas del after y del timbre se nombran solo por el apodo del amigo, nunca con dirección. Valen todas las reglas de CONTRATO.md.
