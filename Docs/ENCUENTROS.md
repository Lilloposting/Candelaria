# Encuentros del camino

Pedido del dueño: "agrega minigames en el camino, como encontrarte con el mods en el mcdo. la banca (la banquita) de abdo. un after en una casa. cosas asi que agreguen dinamica, agrega objetos que puedes comprar como en el mcdo, en la copec, agarrarte a cornetes en la copec, encontrarte a los wnes del COBS. y mas busca."

## Cómo funcionan
- En cada run salen 5 a 8 encuentros de una lista más larga, repartidos por el pueblo según el destino, para que siempre haya uno a menos de 150 m de la ruta y nunca dos runs iguales.
- Ninguno es obligatorio. Cada uno da algo que sirve (plata, items, vida, un poder cargado, un atajo, un aliado) y arriesga algo (vida, curadera, plata, tiempo, ruido).
- Se ven de lejos: luz, humo, gente gritando, música. Un aviso corto dice qué es.
- Los amigos participan: apostar, hacer barra, meterse, estorbar. Si entra más de uno, es mejor.
- Duran 15 a 60 s. Si no pasa nada en 90 s, el director acerca uno.

## Base (completar y mejorar con lo que salga del chat)
| Encuentro | Dónde | Qué pasa | Minijuego |
|---|---|---|---|
| Rive Mods en el McDo | mesa del fondo o estacionamiento del McDo | te ofrece instalar un mod; si la instalación sale bien, te llevas el efecto; si no, sale malo | `mods`: la barra se pega en 99% y hay que clavarla |
| La banquita de Abdo | Camino del Yunque con Huinganal | te sientas y se te cierran los ojos; aguantar despierto recupera todo, dormirse es skip cutscene | `banquita`: mantener los párpados arriba |
| El after | una casa distinta cada noche, con luces y música | beerpong, baile, gente, refugio; mientras más te quedas, más curado y más tarde | `beerpong`, `baile` |
| Cornetes en la Copec | bajo el techo de la Copec | un choro te busca pelea en la fila de los completos; el grupo apuesta | `cornetes`: leer, esquivar y pegar |
| Los del COBS | CDA, Copec o caminando en patota | rugbistas de tercer tiempo; te hacen scrum o fondo blanco; si les ganas te escoltan, si les caes mal te taclean | `scrum`, `fondo_blanco` |
| El vago de la esquina | esquina de Candelaria, apenas sales | te ofrece mota barata. A veces es buena, a veces es puro orégano (Pablo lo cacha altiro) | elección rápida, sin pantalla |
| Hacer mano | una plaza o callejón, cambia cada noche | comprarle mota al vende mota, que está con el Tuto webeando. Hay que pasar la plata en el saludo sin que te vea el segurito | `mano`: estirar la mano justo cuando mira para otro lado |
| Alcotest a pata | control de pacos | caminar derecho por la línea | `derecho` |
| Patada a los palos | cancha del CDA | convertir por plata | `palos` |
| El pedido | McDo o Streat | acordarse del pedido de todos sin equivocarse | `pedido` |
| 100 metros planos | recta de Av. La Dehesa | revancha de la carrera contra un amigo | en el mundo, sin pantalla |
| La mesa de beerpong | botada en la calle | llevarla entre dos al after por recompensa | en el mundo |

## Cosas para comprar
Cada lugar tiene su carta propia con precios en lucas. Base: McDo (hamburguesa, papas, piscina de cheddar, turbo tasty, helado), Copec y Pronto (completo, café, monster, agua, aceite de oliva, cargador, hielo, donuts), Streat (burgas), farmacia (curita, antibiótico, suero), botillería (piscola, chela, Tropical Gin), carrito de la tía (completo italiano).

## Copete (ya está en la base: `Sala.Tomar`, `Sala.IrseDeWaja`)
- Chela (+12 de curadera) y piscola (+25) se compran y se siguen tomando en el camino. Cada trago da 24% más de velocidad por 13 s.
- Todos se tambalean siempre, más mientras más copeteados. Nadie baja de 14 de curadera.
- Sobre 86 se empieza a llenar la waja: si no paras, vomitas ahí mismo, te caes, dejas el piso resbaloso y quedas lento un rato. "1 chela 1 km, hasta wajear".
- Todo copete nuevo llama a `S.Tomar(m, grados, item)`.

## Mota
- Item `mota` (3 a 5 lucas en la mano; 1 luca donde el vago). Usarla deja *volado* 40 s: las enemigas te ven a 35% menos de distancia y la comida cura 60% más (bajón), pero caminas 8% más lento, te ríes solo (se te escapan frases) y todo se ve más blando.
- Con más de 75 de curadera encima te da *la pálida*: 7 s casi sin moverte.
- Los pacos y el segurito la huelen a 10 m si la llevas o la estás usando: control.
- El vago: 60% buena, 40% orégano (no hace nada, sirve para condimentar la comida: +8 de vida). Con Pablo en el grupo se sabe antes de comprar.
- El vende mota es un personaje inventado. **El Tuto está ahí webeando con él, no vende ni compra.** Si Tuto no viene en el grupo, aparece ahí y después de la mano se suma como amigo de la máquina. Si alguien maneja a Tuto, hay precio de amigo.
- Tono de caricatura: un puchito verde con humo, sin instrucciones ni detalles reales.

## Reglas de contenido
Los del COBS son rivales deportivos de broma, inventados: nadie real, ningún nombre, nada clasista ni violento de verdad. Los cornetes son de caricatura: estrellitas, mareo y a otra cosa. Valen todas las reglas de CONTRATO.md.
