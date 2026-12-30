# Paradas grandes

Pedido del dueño: "que igual sea dificil caminar en linea recta y que las casas queden lejos, que pasar por el macdo sea algo que quieras hacer, que sea un buen objetivo de hacer, sea entretenido y pasen cosas. lo mismo el maco, el liquidos, hacer mano en la plaza del wn que vende marihuana con el tuto."

## Qué hace buena a una parada
1. **Se ve y se oye de lejos**: letrero encendido, olor (humo), música, gente afuera. Al verla, el juego ofrece marcarla.
2. **Se entra**. Tiene un interior propio donde caminar, con gente y cosas que tocar. Adentro no entran las jefas, pero pasan otras cosas.
3. **Tiene una misión** de 45 a 90 s, distinta en cada parada, que se hace mejor entre varios. Se explica en una frase.
4. **Pasan cosas**: 5 o más sucesos posibles, salen 1 o 2 por visita, para que nunca sea igual.
5. **Da un premio** que dura toda la noche o varios minutos y que se nota. Cada persona lo recibe si participó. Repetir la misma parada no da de nuevo el premio.
6. **Baja el sueño** mucho (30 a 50). Es lo que permite llegar lejos.

## Las cuatro principales
### McDo — "El bajón"
- **Misión**: juntar el bajón para el grupo. Hay que memorizar el pedido de cada amigo (sale de su ficha), pedirlo en la caja sin equivocarse, pagarlo (o robarlo) y llevar la bandeja a la mesa sin botarla, con todos tambaleándose. Entre varios: uno pide, otro consigue lucas, otro guarda mesa.
- **Pasan cosas**: Rive Mods en la mesa del fondo instalando mods; piso recién trapeado; la máquina de helados "no funciona"; una mesa de los del COBS; alguien que se quedó dormido en los juegos; el guardia que cierra; el de la caja que entendió todo mal; guerra de papas fritas; alguien pide "piscina de cheddar".
- **Premio, guata llena**: −50 de sueño, 20% más de vida máxima y no se te cae la mano al primer golpe, por 4 minutos. Si el pedido sale perfecto, además un juguete de la cajita para todos.
### Copec — "La previa del completo"
- **Misión**: ganarse el completo. La fila de los completos es eterna y el choro se cuela: hay que hacerse respetar a cornetes, distraerlo, o convencerlo (ver encuentro `cornetes_copec`). El grupo hace barra y apuesta.
- **Pasan cosas**: Uber que espera afuera, cajero lentísimo, café gratis si limpias el vidrio de un auto, cargador para el celular en disputa, pacos que llegan a comprar, un quiltro ladrón de completos, los del COBS haciendo fila.
- **Premio, respeto**: −40 de sueño, tus empujones pegan 25% más fuerte y las enemigas comunes dudan 1 s antes de atacarte, por 4 minutos. Celular cargado.
### Líquidos — "Cierra en un minuto"
- **Misión**: la cortina metálica va bajando y hay que salir con la promo completa (pisco, bebida, hielo y vasos), que está repartida por los pasillos. Se corre entre botellas que se tambalean igual que tú: cada una que se quiebra la cobran. Hay que pagar en la caja antes de que toque el suelo o salir rodando por debajo.
- **Pasan cosas**: otro grupo que quiere la última bolsa de hielo, el dependiente que pide carnet, oferta relámpago, una torre de latas que se cae, se corta la luz, el Monje diciendo que la botillería es de su viejo.
- **Premio, el maletín**: cada uno sale con 2 tragos que no ocupan mano (cuelgan del cuello) y el copete da su empujón de velocidad 50% más de tiempo por el resto de la noche. −30 de sueño.
### La plaza — "Hacer mano"
- **Misión**: comprarle mota al que está con el Tuto sin que los pille el segurito que da vueltas con linterna. Uno distrae, otro pasa la plata en el saludo, el Tuto conversa fuerte en el peor momento (ver encuentro `mano`).
- **Pasan cosas**: pasa la patrulla y todos se hacen los que miran el celular, el perro que huele todo, el vecino que reclama por el ruido, sale orégano, el Tuto se pone a cantar, llega el vago de la esquina.
- **Premio, en la dura**: −35 de sueño, 40 s volado cuando quieras (enemigas te ven menos, la comida cura más) y **el Tuto se suma al grupo** si no estaba. Si lo maneja alguien, le hacen precio de amigo.

## También son paradas (misión más corta)
El after (beerpong y baile), el cerro (llegar al mirador: se ve todo el mapa y muestra dónde hay lucas), el CDA (palos y tercer tiempo), la farmacia (curar pestes), el Portal (esconderse y vitrinear), la banquita de Abdo, KFC, Streat, Pronto, el pumptrack.

## Reglas
- El premio de cada parada se ve como un sello en la pantalla. Con 3 sellos distintos el grupo gana *en racha* (5% más rápido toda la noche); con 5, *noche histórica* (el final bueno vale 1 punto más).
- Ninguna es obligatoria. Con una o dos bien hechas se llega a una casa cercana; para las lejanas hacen falta tres o plata para el Uber.
- Los amigos de la máquina participan y opinan ("vamos al McDo po").

## Técnica
- `MundoConInteriores : IMundo` envuelve al mundo (igual que `MundoConHub`): cada interior vive bajo tierra, en y ≈ −60, en el mismo x/z de su lugar; se entra y sale por la puerta con un fundido corto. Medidas en `MedidasInteriores` compartidas con la vista.
- `ModuloParadas : Modulo` en `Nucleo/Sim/Paradas`; se apoya en `ModuloEncuentros` (cornetes, mods, mano) y `ModuloLugares` (cajas) sin duplicarlos.
- `SistemaInteriores : Sistema` en `Vista/Interiores`: McDo, Líquidos, tienda de la Copec, farmacia y la casa del after por dentro.

## Cómo quedó en la sala (para quien une)
**Enchufar.** Mundo: `new MundoConInteriores(new MundoConHub(mapa))`, el mismo en la sala y en cada cliente. Módulo: `new ModuloParadas()` **después de Amigos y antes de Finales** (adentro de un local o en una misión, a los amigos de la máquina los mueve él). Si el envoltorio de más afuera es otro, `ModuloParadas.Locales = ...`.
- `Plaza = s => punto`: el evento `vende_mota` del mapa (el mismo de `ModuloEncuentros.Puntos`). Sin eso usa la plaza o parque más cercano.
- `Minis`: por defecto `MinisParadas`, que manda el evento `Mini` y espera el mensaje `mini` de siempre (con `A` ≥ 100). Para usar otro, implementar `IMinijuegos`.
- `PonerAfter(casa, true)` si encuentros armó su after: se entra por la puerta de la casa, desde el patio, y es la misma fiesta. Sin eso elige una casa sola y la puerta queda en la vereda.
- Las cajas y el enchufe de `ModuloLugares` se mudan solos adentro (tipos `caja` y `enchufe`); en la vereda queda la puerta con tipo `tienda`, para que los amigos de la máquina la cuenten como parada.
- El director no pone en la vereda a los de `ModuloParadas.DeAdentro`.

**Mensaje nuevo:** `premio(Txt "maletin" | "dura" | "")`: gasta un trago del maletín o los 40 s en la dura. También sirve usar con la mano vacía.
**Avisos internos:** `mision` / `mision_ganada` / `mision_perdida` / `mision_abandonada` (txt = parada) · `entro` / `salio` (txt = local) · `en_racha` · `noche_historica` · `propone_parada` · `se_sumo`. Escucha `gano_mini`, `after_en` (txt = índice de casa), `parada`, `se_cayo` y `tomo`.
**Efectos en el monito:** `guata_llena`, `respeto`, `maletin`, `en_la_dura` (Fuerza = cargas), `rapido_racha` (1,05) y `noche_historica`.
**Eventos para la vista:** en `AvisosParada` (misión, sello, premio, racha, suceso, cortina, bandeja y el fundido de la puerta). Sonido nuevo: `puerta`.
**Items que solo viven en una misión:** `bandeja`, `pisco`, `vasos` (faltan en `CatalogoItems`, solo para que tengan nombre y dibujo).
**Guata vacía:** a los 150 s sin parar en ninguna parte el sueño sube 1,5 veces más rápido y a los 240 s, 2,1. Cualquier parada lo borra. En la simulación (solo caminar, sin enemigas), 1.230 m directo no llega nadie; con una parada, cerca de 9 de 10; con dos, casi todos.

## Cómo quedó en la vista (para quien une)
**Enchufar.** `new SistemaInteriores()` en `Arranque.Sistemas`, **después** de Atmosfera, Ciudad y Camara (adentro pisa la luz ambiente, la neblina, la luna y el largo de la cámara en `CuadroTarde`, y al salir los suelta). Si el mundo de más afuera no es `MundoConInteriores`: `SistemaInteriores.Yo.MundoDe = m => ...`.
- `SistemaInteriores.Adentro`: que Atmosfera no dibuje lluvia, halos ni relámpagos y Audio baje la calle mientras sea true.
- Luces de verdad en las fachadas (opcional): `SistemaInteriores.AgregarLuz = (p, c, alcance, fuerza) => SistemaAtmosfera.AgregarLuz(TipoLuz.Letrero, p, c, alcance, fuerza)` y `QuitarLuz`.
- `DibujarAfuera = false` si Ciudad prefiere poner los letreros a su manera: los datos (letreros, luces, humo, gente, sonido, frase gancho) están en `Cande.Interiores.FachadasI`, en metros desde la puerta.
**La luz viene cocinada** en `Resources/Interiores/<id>.bytes`. Si se tocan `MedidasInteriores` o los `Deco*`, hay que cocinar de nuevo: `dotnet run -c Release --project Herramientas/net/VerInteriores -- guardar Assets/Candelaria/Resources/Interiores` (un minuto por local) y `-- revisar <carpeta>` dice si calza. Si no calza, el juego la rehace solo en otro hilo, en baja calidad y con un aviso en la consola.
**Mirarlos sin Unity:** `-- ver <carpeta>` exporta y `fotos.js` saca las capturas de `tomas.json` con three.js.
**Un interior nuevo:** plano en `MedidasInteriores`, una clase `Deco*` que dibuja cada mueble dentro de su caja, y sumarlo a `DecoradoI.De`.
