# Objetivo, hub, finales y recuerdos

Pedido del dueño: "Dame el objetivo del juego y como se completa, dame el HUB, la idea es hacer un lobby, cada uno elije un playable character, mis amigos usualmente elijen a su propia persona, ojala que los personajes estén balanceado. Como se gana el juego y que puede pasar. cuando terminas algunos finales ganas algunos items que puedes usar en otros runs."

## Objetivo
Volver vivo de Candelaria a la casa que toca esta noche, antes de las 7:00, con la mayor cantidad de amigos.

**Se completa así:** salir de la disco → cruzar el pueblo → encontrar las llaves si se perdieron → llegar a la reja → abrirla mientras el resto aguanta a la jefa → entrar.
- **Se gana** si al menos uno entra vivo. ★ entró alguien · ★★ entró la mitad o más · ★★★ entraron todos los que salieron.
- **Se pierde** si no llega nadie: murieron todos o los pilló el sol.
- La run termina cuando no queda nadie vivo en la calle.

## El hub: adentro de Candelaria
El lobby se juega. Todos aparecen adentro de la disco y se mueven con las mismas teclas; nadie se muere ni pierde nada aquí.
- **Guardarropía**: elegir personaje entre los 24 (tarjeta con poder, mini poder, atributos y casa). No se repiten; el juego recuerda el último que usaste, para que cada uno entre siendo él mismo. Si dos quieren el mismo, es del que llegó primero, y se puede jugar cachipún por él.
- **Casilleros**: equipar **un** recuerdo para la run.
- **Muro de fotos**: los finales que has conseguido y los que faltan, con una pista.
- **Pista de baile** y **DJ**: bailar, cambiar la música.
- **Barra**: practicar los minijuegos (cornetes, beerpong, la reja) sin apostar.
- **VIP**: el anfitrión elige opciones: noche normal, tranquila o brava; modificadores fijos o al azar; amigos de la máquina sí o no.
- **Puerta**: cuando todos están parados ahí o marcaron listo, el anfitrión abre y parte la run. Quien entra tarde aparece en el hub o tomando a un amigo de la máquina.
- El código de la sala está escrito en un letrero de neón.
Al terminar una run se vuelve al hub.

## Balance
Los 24 suman 15 puntos de atributos, con un poder, un mini poder y una debilidad. Como cada uno va a querer jugar consigo mismo, ninguno puede ser la mala elección: en simulación, el porcentaje de llegada de cada amigo tiene que quedar a menos de 8 puntos del promedio, tanto solo como en grupo de 4. Se ajusta con recargas y números, sin borrar lo que lo hace ser él.

## Finales y recuerdos
Cada run entrega un final al grupo y, además, los personales que cada uno cumplió. La primera vez que consigues uno te llevas su **recuerdo**: un item que queda guardado en tu computador y puedes equipar en otra run (uno por persona). Ayudan poco y distinto; no hacen el juego más fácil, lo cambian.

| id | Final | Cómo se consigue | Recuerdo | Qué hace en otra run |
|---|---|---|---|---|
| todos | Llegamos todos | entran todos los que salieron | Llave de repuesto | la reja pide un acierto menos |
| mi_casa | Me fui a mi casa | entrar a tu propia casa | Crocs de repuesto | no te resbalas en nada |
| el_unico | El único | llega uno solo de cuatro o más | Vela de la velatón | una vez, te levantas solo con 20 de vida |
| cana_mortal | Caña mortal | el sol pilla al último | Lentes de sol | 60 s más de aguante cuando amanece |
| after | Nos quedamos en el after | seguir en el after a las 7:00 | Parlante | pone a bailar a todos 5 s, una vez |
| noche_afuera | ¿Dónde dormiste? | pasar la noche afuera y llegar igual | Cepillo de dientes | inmune a la primera peste |
| patrulla | Vuelta en patrulla | que te lleven los pacos | Donuts del turno | los pacos te dejan pasar una vez |
| una_chela | 1 chela 1 km | irte de waja 3 veces y llegar | Bolsa de mareo | la primera waja no te bota |
| intocable | Ni un rasguño | llegar sin que te boten nunca | Cono | aguanta los dos primeros golpes |
| vaca_gorda | La vaca gorda | llegar con 40 lucas o más | Alcancía | la vaca parte con 6 lucas más |
| skip | Skip cutscene | dormirte en una banca y aparecer a menos de 80 m de la casa | Banquita plegable | una banca portátil, un uso |
| jefa | La jefa se fue llorando | botar a la Hartmann o a la Rena y entrar | Taco de la jefa | tus tres primeros empujones pegan doble |
| mapocho | Se los llevó el Mapocho | que la última muerte sea en el río | Alitas inflables | el río no te hace daño |
| temprano | Nunca salimos | todos muertos antes de las 5:00 | Chela de consuelo | partes con dos chelas |
| completo | Los 24 | llegar una vez con cada amigo | Corona de Candelaria | solo se ve linda |

## Técnica
- `ModuloHub : Modulo` (Fase.Lobby jugable) y `MundoConHub : IMundo`: envuelve al mundo real y agrega el interior de la disco bajo tierra, en y ≈ −50, en el mismo x/z de Candelaria (la red solo manda ±655 m). `ModuloFinales : Modulo` decide finales y aplica recuerdos; tablas estáticas `Finales` y `Recuerdos`.
- El perfil vive en cada computador (`Perfil`, JSON en PlayerPrefs): finales conseguidos, recuerdo equipado, último personaje, amigos con los que llegó. El cliente manda `recuerdo` (Txt id) en el lobby; la sala valida que exista.
- La sala avisa con `TipoEvento.Final` (Txt = "id|título|recuerdo_id|estrellas", Para = slot o −1).
- Vista: `SistemaHub : Sistema` (interior de la disco) en Vista/Hub; pantallas de guardarropía, casilleros, muro y VIP.
