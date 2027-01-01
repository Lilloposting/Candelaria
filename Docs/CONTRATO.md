# Contrato técnico

> Si unes o corriges módulos, lee antes `MIGRACION.md`: las reglas del juego cambiaron y la base ya trae lo nuevo.

## Reglas de oro
1. **La sala manda.** Toda regla vive en `Codigo/Nucleo` (C# puro, sin Unity) y corre solo en el anfitrión. La vista dibuja lo que ve en `IPartida` y manda `Entrada` y mensajes; nunca decide.
2. Un **módulo** no llama a otro módulo: se hablan por la `Sala` (eventos, efectos, entidades, `Aviso`).
3. `Nucleo` compila en C# 9 / netstandard2.1, sin LINQ en código por tick, sin asignar memoria por tick cuando se pueda evitar, sin `System.Random` ni reloj real: solo `S.Azar` y `Dt`.
4. La vista usa solo API de Unity que exista en 2021.3 y siga viva en 6000.7 (nada obsoleto: nada de `FindObjectOfType`, `WWW`, `OnGUI`). Todo lo que se dibuja se crea por código o desde `Resources`; no se requieren escenas ni prefabs armados a mano.
5. Ejes de Unity: X este, Y arriba, Z **norte**, metros. Rumbo en radianes, 0 = norte, crece al este. `mapa.json` tiene z = sur: solo el cargador lo sabe.
6. Nombres en español sin tildes en el código, comentarios solo donde ayudan. Textos que ve el jugador: español chileno, cortos.
7. Contenido: valen las reglas de siempre (solo apodos, sin datos personales, nada sexual explícito, racista ni homofóbico). Mota: solo la de ENCUENTROS.md, en caricatura y con vendedores inventados; ningún amigo vende.
8. **Todo el juego es 3D** (el dueño lo pidió expreso). Nada de fondos ni personajes dibujados en plano: el menú y el lobby muestran la ciudad o la disco en 3D con una cámara lenta, y los retratos salen de `SistemaMonitos.CrearMuestra` en una textura. En 2D quedan solo barras, botones, iconos y textos.
9. Nada de assets ajenos ni nombres o logos de Schedule I. Todo procedural.

## Carpetas
`Assets/Candelaria/Codigo/Nucleo/{Comun,Datos,Mapa,Sim,Red}` · `Codigo/Vista/{Base,Ciudad,Monitos,UI,Audio,Atmosfera,RedUnity}` · `Codigo/Editor` · `Resources/{Datos,Shaders,UI}` · `Herramientas/net` (compilar y probar sin Unity).

## Ambiente, efectos y audio
- Todo es `static` y se puede llamar antes de que haya partida. `SistemaAtmosfera`: `AgregarLuz` (luz real con halo), `AgregarHalo` (solo el brillo: para lo que ya está en el mapa de luz de la ciudad), `MoverLuz`, `QuitarLuz`, `Destello`, el enchufe `Faroles`, y de lectura `Noche`, `LuzPueblo`, `Mojado`, `Interior`, `Vaiven`, `CampoExtra`, `NivelMareo`. `SistemaEfectos`: `Lanzar`, `Numero`, `Sacudir`, `Temblor`. `SistemaAudio`: `Tocar`, `TocarEn`, `Persecucion`, `FinalBueno`.
- **Cielo de noche** (`CandeCielo.shader`, `CieloNocturno` en `Atmosfera/Puro/CicloCielo.cs`): unas 9 mil estrellas en tres capas, vía láctea y estrellas fugaces, todo calculado en el shader del cielo (sin mallas ni texturas de estrellas). Se apagan solas con la hora, la niebla y la lluvia (`Clima.Estrellas`, `Clima.Via`) y se ven más con el corte de luz. Las fugaces salen de la hora y la semilla de la sala: todos ven la misma al mismo tiempo, sin mensajes; nunca en el primer minuto de la noche. Con la curadera el cielo corre el verde y el azul al revés de la aberración de URP (`_Croma`, `_Lente1/2` = los números de `Mareo.ParaUrp`), y la doble visión (`CandeDoble`) no dobla el cielo: si alguien cambia la aberración o la lente del posproceso, que pase también por ahí o las estrellas vuelven a salir de a tres.
- `Interior` = la cámara está bajo y = -20 (la disco y los locales por dentro): se apagan lluvia, halos, relámpagos y ruido de calle.
- `Efecto`: la posición puede ser los pies, la cabeza o algo entremedio. Si `A` es un monito o npc, el efecto sale de su cuerpo a la altura que toca. La cámara tiembla sola con explosion, onda, petardo y grito.
- `Sonido`: N es el volumen, menos en `musiquita` (velocidad). Los largos (cumbia, celular, sirena, himno, musiquita, tarareo, timbre, temblor) no se pisan: se puede repetir el aviso cada segundo y suena una sola vez. `aguja` corta el `himno` que suene a menos de 10 m.
- La vista toca sola, y los módulos no tienen que mandar: pasos por superficie, saltos, caídas, daño, golpes al aire, items, avisos (`Toast`, `Telefono`, `Mini`), el final de cada uno, motores, truenos y ambiente.
- Sonidos propios de la vista: paso_asfalto, paso_pasto, paso_tierra, paso_agua, paso_techo, paso_adentro, salto, aterriza, manotazo, item, botar, curar, revivir, dano, alerta, trepar, clic, mover, error, aviso, latido, cuenta, mareo, lejos_perro, lejos_moto, lejos_alarma, lejos_grito.
- Sonidos ya hechos para otros módulos: tuf, cachipun, pisoton, campana, musiquita, reja_cierra, puerta, pelotazo, pelota, tarareo, aguja, trombon, timbre, regadera, palitroques, llanto, himno, foto, bombo, temblor, viento, fuegos.
- Efectos propios de la vista: golpe, revivir, curar, susto, duda, petardo, vidrio, magia, mareo, hojas, burbujas. También dibuja ja, risa, escudo, manos, queso, torta, flash, flecha, linea y tema. `papelito` y `antojo:` son de la interfaz.

## Compilar y probar
```bash
cd Herramientas/net && CANDE_OBJ=<carpeta propia> dotnet run --project Pruebas.csproj -v q -- <filtro>
CANDE_OBJ=<carpeta propia> dotnet build Vista.csproj -v q -nologo
```
Cada módulo trae su archivo `Herramientas/net/Pruebas/Prueba<Modulo>.cs` con métodos `[Prueba]`.

**Armar la sala**: siempre con `FabricaSala.Nueva(mundo, catalogo, semilla)`. Es el único lugar que conoce a todos los módulos y su orden; un módulo nuevo se agrega ahí (y se sacan de `Prestados` las fichas que ahora maneja él).
**Simulador**: `dotnet run -c Release --project Pruebas.csproj -- simular 200 1` juega 200 noches completas solo con amigos de la máquina en el pueblo real, en todos los núcleos (unos 30 s), e informa duración, finales, causas, uso de cada poder, item, lugar y npc, pegados y tiempo por tick. Correrlo después de cada cambio de números. Metas: mediana 8 a 12 min, duermen bien 45% a 75%, cero excepciones y cero colgadas, tick p99 bajo 6 ms.

## Mensajes del cliente (`Sala.Mensaje`)
elegir(Txt ficha) · listo(A) · empezar(A semilla) · lobby · caer · votar(Txt "lugar:<id>" o "casa:<apodo>") · punto(Txt "texto|x|z" en metros, ejes de Unity; vacío = borrar el mío) · responder(A slot del punto, N 1 voy / 0 paso) · casino(Txt juego, A apuesta en dólares, N jugada) · llamar(A slot) · chat(Txt) · casilla(A) · frase(A índice) · baile(A) · mini(Txt tipo, A rondas ganadas, N 1 ganó / 0 perdió / 0.5 acierto parcial) · tienda(Txt item, A interactuable) · uber(Txt lugar) · telefono(Txt app) · fantasma(Txt accion) · like / swipe(A 1 sí, 0 no) · pasar_plata(A entidad, N lucas) · guardar(A mano) · recuerdo(Txt id) · opcion(Txt clave, N valor) · bot(A 1 agrega / 0 saca, Txt ficha opcional; solo el anfitrión, en el lobby) · wajear (sin datos: tecla X; la sala ve si se puede y, si no, dice por qué)

Los amigos sin jugador mandan los mismos mensajes con su propio slot: `Sala.SlotDe(m)` (de -1000 para abajo). `S.MonitoDe(slot)` los encuentra igual, así que un módulo no necesita saber si contestó una persona o la IA. Los eventos `Mini` y `Tienda` con `Para = -1` se descartan: eran para uno de ellos, que no tiene pantalla.
La IA busca los `Interactuable` por `Tipo`: `llaves`, `reja`, `sostener`, `puerta`, `tienda`, `banca`, `uber`, `pasar`, `cajero`, `pega`, `velaton`, `cargador`, `visita`, `refugio`, `apuesta`, y las cosas del suelo por `Sigue`. Para el poder le pregunta al módulo que implemente `IAsesorPoder`.
`frase` y `baile` los atiende la sala: evento `Decir` y evento `Baile` con `Estado.Bailando`, que dura 9 s o hasta moverse; bailar no da sueño. Una por cada 1,2 s.

## Claves de sonido (Evento.Sonido) y visuales (Evento.Efecto)
Sonido: paso, tropiezo, golpe, caida, agua, bocina, frenazo, motor, reja_abre, reja_falla, reja_acierto, compra, plata, comer, tomar, eructo, vomito, perro, grito, risa, chancleta, celular, mensaje, sirena, silbato, trueno, magia, poder, jefa, victoria, muerte, cumbia, petardo, vidrio, uber_llega.
Efecto: polvo, estrellas, corazones, onda, aceite, humo, chispas, teleport, pelos, notas, billetes, vapor, salpicon, confeti, grito, enojo, zzz, luz, explosion.
Las paradas mandan sus `Efecto` con partes separadas por "|" (`mision`, `sello`, `premio`, `racha`, `suceso`, `cortina`, `bandeja`, `puerta`; ver `AvisosParada`), suman el sonido `puerta` y escuchan el mensaje `premio` (Txt = maletin, dura o vacío).
Minijuegos (evento estático `SistemaMinis.Sonar`, no pasan por la sala): mini_abre, mini_ya, mini_cierra, mini_aviso, mini_toque, mini_bien, mini_mal, mini_tic, mini_medias, mini_gano, mini_perdio, pulso, medio, latido, bostezo, palmada, timbre, barra, aguja, pelota, campana.
Pantalla de los minijuegos: el lugar y los personajes son 3D (`Vista/Minis/Escenario`, un tablado por juego, en la capa 28 y a 3600 m bajo el pueblo; los monitos los presta `SistemaMinis.ActorDe`) y encima van solo barras, teclas, iconos y textos. El que se arranca contesta `mini` con `A` = 0 y `N` = −1, como en la reja. Mientras `EstadoPropio.Mini` siga puesto la pantalla no se cierra: espera a los demás. Si la sala compara o promedia (baile, scrum, empanadas, don Erminio, cornetes contra un amigo, beerpong con aciertos −1), el "¡GANASTE!" sale recién con el `N` de `MiniFin`.
Un módulo puede agregar claves nuevas si las anota aquí.
Wajear a propósito (solo para ese jugador, `Para` = slot, `A` = su monito): `waja_ojos` (N = cuántos del pueblo lo están viendo ahora; se manda mientras tenga más de 90) y `waja_pacos` (B = etapa: 0 llamando, 1 lo buscan, 2 lo vieron, 3 control, 4 o −1 se acabó; N = 0..1 cómo va la llamada; Pos = los pacos). Los dibuja la HUD.
De los poderes. Sonido: tuf, cachipun. Efecto: ja (letras sobre cada una que se aturde), escudo (domo, N = radio), manos (N = 0 piedra, 1 papel, 2 tijera), queso (cayó, N = metros a los que se huele), torta (el plato en la mano de A por N segundos).

### Efectos de los poderes (`Cuerpo.Poner`)
`encantada` con `De` = id de lo que sigue (monito, soldadito o queso): no persigue ni pega; su daño a los amigos vale 0. Con `De` = 0 es de otro módulo y los poderes no la tocan. · `harto`: ya picó en ese queso, no vuelve. · `aceitada`: se acaba de resbalar en el aceite (inmune mientras dure). · `duelo`: en pleno cachipún, no recibe daño. · `maquina`: Camilo no resbala ni tropieza. · Toda clave que parta con `lento` o `rapido` multiplica la velocidad (`Cuerpo.Rapidez()`), así cada módulo usa la suya sin pisar la de otro.
El soldadito es un `Npc` de la ficha `maximini` (clase `aliado`, la agrega `Catalogo.AgregarInvocados`), con `Dueno`; aguanta 3 golpes sin importar el daño. El Impreza es un `Auto` con `EstadoAuto = "barre"`. El aceite y el queso los maneja solo ModuloPoderes. `Objeto.Extra`: Paquete = items que quedan, Queso = mordiscos (0 a 3).

### Mini poderes
`Conexiones` traduce los `mini_*` a efectos que ya existen (tabla `pintas`); si alguno merece dibujo propio, se saca de ahí.
Sonidos nuevos: `llanto`, `bombo`, `foto`, `palitroques`, `campana`.
Visuales nuevos (`A` = de quién es; `N` = segundos que dura y 0 = se acabó, salvo que diga otra cosa). Los que duran se repiten cada 2 s, así que no hay que contar con ver el primero:
| Clave | A | N |
|---|---|---|
| `mini_carga` | dueño, solo para ese jugador | 0..1: medidor de su tarjeta (1 = listo o lleno); es el aro alrededor de la cara en el HUD |
| `mini_bola` · `mini_palos` | Valde | segundos · palos que lleva en esta rodada |
| `mini_rabia` · `mini_regador` | Lillo | segundos imparable · segundos girando (el giro ya viene en su `Rumbo`; no girarlo otra vez) |
| `mini_chorro` | Lillo | alcance en metros; va hacia su `Rumbo` |
| `mini_lata` · `mini_rebote` | Tala | segundos hablando · una vez |
| `mini_solo` · `mini_cono` | Ian | 1 solo, 0 acompañado · 1 llega, 0 se va, −1 lo aplastaron |
| `mini_llanto` | Abdo | segundos |
| `mini_pena` · `mini_stickers` | la enemiga | segundos |
| `mini_cerro` · `mini_touch` · `mini_compas` · `mini_tren` · `mini_linea` | Risv · Maluk · Tuto · Vicho · Cleme | segundos |
| `mini_foto` | el que se cayó | segundos que flota la foto |
| `mini_costra` | Tfer | segundos; −1 se quebró |
| `mini_mullet` | Kevin | 1 latigazo a la derecha, −1 a la izquierda |
| `mini_nel` | Facuse | segundos hasta que se recarga |
| `mini_a50` | Ilabaca | id de la que golpea; 0 = volvió a la mano |
| `mini_vaso` | Pascal | segundos |
| `mini_ultima_hora` | el caído (`B` = Oriol), para todos | segundos |
| `mini_punteado` · `mini_aparece` | Pepo | segundos borrándose · 1 al lado, 0 en otra cuadra |
| `mini_pez` | Pedro | rumbo en radianes hacia la enemiga |
| `mini_gancho` | Camilo | 1, 2 o 3: cuántos lleva |

Los charcos de Abdo son `Objeto` `Charco` con `Item = "lagrimas"`; los de Lillo, `Vomito` con `Item` `regador` o `chorro`.

## Ganchos de `Modulo` (los estrenan los mini poderes, sirven para todos: recuerdos, items, poderes)
- `AlMover(m, ref ParamMov p)`: último toque a cómo se mueve. Solo lee estado: la red lo llama también para mandar el resultado al cliente, que predice con él. No tocar `p.Curadera`, porque la interfaz la lee de ahí.
- `ParamMov.Modo` (`ModoMov`, un byte entero, **viaja por la red**): rueda, cerro, trepador, caminante, pesado, firme, gira. Lo entiende `Movimiento.Paso`, igual en la sala y en el cliente.
- `AlFlop(c, causa, ref impulso, ref segundos, ref suelta)`: false = no se cae. `S.Flop(c, impulso, segundos, suelta, causa)` devuelve si se cayó. Causas: `empujon`, `tropiezo`, `waja`, `caida`, o vacía. Quien haga tropezar a alguien (charco, hielo, lomo de toro) pasa `causa: "tropiezo"`.
- `AlEmpujar(c, ref impulso)`: false = ni se inmuta. `AlPegar(quien, a, ref impulso, ref flop)`: el empujón ya conectado. `Golpe(m, dir)`: true = este módulo hizo el empujón a su manera.
- `AlAturdir(c, ref segundos)`: false = no queda viendo estrellas. Lo pregunta `S.Aturdir`; poner el efecto `aturdido` a mano se lo salta.
- El módulo que hace el empujón a su manera (`Golpe` = true) avisa con `S.Conecto(m, a)` por cada alcanzado, para que suene `AlGolpear`. `S.AlAlcance(m, dir)` dice a quién le llegaría el empujón normal.
- Evento `S.AlBotar(cuerpo, causa)`: alguien se cayó de verdad.
- Efecto `espera_uber`: lo pone `ModuloUber` al que pidió uno, mientras dure la espera. Pepo no se borra con eso puesto.
- `Monito.Visible`: multiplica la distancia a la que lo ven y lo pierden las enemigas. La sala lo deja en 1 en cada tick y cada módulo lo multiplica en su `Tick`.
- Todo efecto cuya clave parta con `lento` o `rapido` multiplica la velocidad (`Cuerpo.Rapidez`), así uno no pisa al otro.
Encuentros agrega. Sonido: timbre, himno, barra (gritos de los amigos), aguja (rasguño del parlante y mods), pelota, campana. Efecto: `bigotes` (A = monito, N = segundos) y `pose_t` (A = monito, N = segundos; 0 = ya no). Cine: `furgon` (N = 8 s).

## Quién hace cada cosa (nombres fijos: los demás los van a usar)
| Módulo | Clases públicas | Carpeta |
|---|---|---|
| mapa | `MapaPueblo : IMundo` con `static MapaPueblo Leer(string json)` y `MapaDatos Datos` (calles, agua, cerros, edificios, props, ya en ejes de Unity). Además: `AlturaTerreno(x, z)` para hacer mallas, `Datos.Rampas` (bajadas al canal, las pone el cargador), `Datos.Bloques` (lo que choca de cada lugar: bencineras y domos no son un cajón), `PuenteCortado(i)`; `Puentes` cuenta solo los que se cortan. `Datos.Sectores` = barrios de las casas lejos (contorno y casetas con su garita y barrera): a pata `Mover` no deja entrar, salir sí; `Ruta` hacia adentro devuelve false y llega hasta la caseta. `CasaAmigo.EsDe(ficha)` y `Amigos`: en una casa puede vivir más de uno. `Ruta` false = reja cerrada u otro corte, con los puntos hasta donde se llega | Nucleo/Mapa |
| red | `ServidorPartida(Sala, ITransporteServidor)` con `Actualizar(float dt)`; `ClientePartida(ITransporteCliente, IMundo, Catalogo) : IPartida`; `PartidaLocal : IPartida` (sala + cliente en memoria, y opcionalmente un transporte para invitados); `TransporteMemoria` (latencia, pérdida, desorden simulados); en Vista/RedUnity `OnlineUnity : IOnline` | Nucleo/Red, Vista/RedUnity |
| poderes | `ModuloPoderes : Modulo` (los 24, por `Ficha.PoderId`; `bool ConvieneUsar(Monito)` para la IA, que al apretar queda apuntada sola con `RumboPoder`) | Nucleo/Sim/Poderes |
| amigos | `ModuloAmigos : Modulo` (IA de los amigos: escribe `Monito.Ent`) | Nucleo/Sim/Amigos |
| gente | `ModuloGente : Modulo` (enemigas, minas, jefas, ambiente), `ModuloDirector : Modulo` (qué aparece, dónde y cuándo; modificadores) | Nucleo/Sim/Gente |
| lugares | `ModuloLugares : Modulo` (tiendas, bancas, noche, farmacia, plata), `ModuloItems : Modulo`, `ModuloPestes : Modulo`, `ModuloUber : Modulo` | Nucleo/Sim/Lugares |
| reja | `ModuloReja : Modulo` (rejas y llaves de todas las casas, minijuego de la reja, muros, acostarse, fantasmas, premios y titular, sol) | Nucleo/Sim/Reja |
| mini poderes | `ModuloMiniPoderes : Modulo` y la tabla estática `MiniPoderes` (por id de ficha: nombre, descripción, `EscalaAlto`, `EscalaAncho`, radio) que usa también la vista | Nucleo/Sim/MiniPoderes |
| hub y finales | `ModuloHub`, `MundoConHub`, `ModuloFinales`, tablas `Finales` y `Recuerdos`; en la vista `SistemaHub`, `Perfil` | Nucleo/Sim/Hub, Vista/Hub |
| paradas | `MundoConInteriores`, `MedidasInteriores`, `ModuloParadas`, `AvisosParada`, `IMinijuegos`; en la vista `SistemaInteriores` | Nucleo/Sim/Paradas, Vista/Interiores |
| ola 2 | `ModuloPlan`, `ModuloCelular`, `ModuloDespertar`, `ModuloFavores`, `ModuloExtras`; en la vista `SistemaPlan`, `SistemaCelularExtra`, `SistemaSalida`, `SistemaFavores` | Nucleo/Sim/Ola2, Vista/Ola2 |
| peatones | `ModuloPeatones : Modulo` (gente de relleno que camina; robarles 100 pesos), `MiniRobo` (cuentas de la barra), `Pesos` (monedas que se vuelven lucas); en la vista `MiniRobo : Pantalla` | Nucleo/Sim/Peatones, Vista/UI |
| quests | `ModuloQuests : Modulo` (una quest larga a la vez; `Catalogo`, `Forzar`, `Dormir`), la base `Quest`, `QuestTulita`, `QuestAfter`, `QuestMods`, `QuestVieja`, `QuestCobs`, `QuestMonje`, `AvisosQuest`; en la vista `SistemaQuests` y `PanelQuest` | Nucleo/Sim/Quests, Vista/Quests |
| encuentros | `ModuloEncuentros : Modulo` (lo que pasa en el camino: cornetes, COBS, mods, banquita, after…) y `CartaLugares` (qué vende cada lugar) | Nucleo/Sim/Encuentros |
| minis | `SistemaMinis : Sistema` (todos los minijuegos menos la reja) | Vista/Minis |
| ciudad | `SistemaCiudad : Sistema` | Vista/Ciudad |
| monitos | `SistemaMonitos : Sistema` (monitos, gente, objetos, autos) | Vista/Monitos |
| ui | `SistemaUI : Sistema` | Vista/UI |
| atmosfera | `SistemaAtmosfera`, `SistemaEfectos`, `SistemaAudio : Sistema` | Vista/Atmosfera, Vista/Audio |
| integración | `SistemaCamara`, `SistemaEntrada`, `Arranque`, `Codigo/Editor` | Vista/Base, Editor |
| waja | `ModuloWaja` (wajear a propósito, la escoba y los pacos que llegan), `TextosWaja` | Nucleo/Sim/Waja |

Orden de los módulos en la sala: Hub, Reja, Director, Encuentros, Lugares, Items, Pestes, Uber, MiniPoderes, Poderes, Gente, Amigos, Finales. (Hoy están todos menos Hub, Encuentros y Finales.)

## Cómo se arma el juego
- **Sala**: `FabricaSala.Nueva` (módulos y su orden). **Vista**: `Arranque.Sistemas()` (sistemas y su orden). **Cables**: `Conexiones` (luces de la ciudad → halos, `ItemDeVariante`, sonidos de los minijuegos, `mini_*` → efectos) y `EnchufesUI` (todo lo que la interfaz pide a otros). Ningún sistema conoce a otro por su cuenta.
- **Orden de la vista**: cámara, Ciudad, UI, Monitos, Portada, (hub, interiores, ola 2), Atmósfera, Efectos, Audio, Minis, entrada, Conexiones, EnchufesUI. La cámara va primero para que en `CuadroTarde` los nombres y halos la vean donde quedó; la entrada al final, cuando ya se sabe si hay una pantalla abierta.
- **Cámara**: quien quiera tomarla un rato llama `SistemaCamara.Ceder(() => estoyActivo)` (después de su `Crear`) y la mueve en su `CuadroTarde`; al soltarla vuelve sola. `SistemaCamara.Yo.Guinada` = hacia dónde mira.
- **Teclas**: las que mueven al monito son de `SistemaEntrada`; las que abren pantallas, de `SistemaUI` (Tab, M, Enter, T, C frases, B bailes, H, P, X wajear, Esc). Los botones del mando que abren pantallas llegan por `SistemaUI.Pedir`. `SistemaEntrada.Piloto` = piloto automático para pruebas y videos.
- **Mundo**: `Arranque.AdelantarMundo()` deja armándose el pueblo en otro hilo (al abrir y al cerrar cada partida) y `CargarMundo()` lo entrega. Lo que envuelve al pueblo (`MundoConHub`, `MundoConInteriores`) va en `Arranque.Envolver`, así lo usan igual la sala y el cliente. Siempre con `SistemaCiudad.LeerMundo`: es el que agrega el relleno de veredas y avenidas que se ve; con `MapaPueblo.Leer` a secas esas cosas se atraviesan.
- **Teclas**: las que mueven al monito son de `SistemaEntrada`; las que abren pantallas, de `SistemaUI` (Tab, M, Enter, T, C frases, B bailes, H, P, Esc). Los botones del mando que abren pantallas llegan por `SistemaUI.Pedir`. `SistemaEntrada.Piloto` = piloto automático para pruebas y videos.
- **Mundo**: `Arranque.AdelantarMundo()` deja armándose el pueblo en otro hilo (al abrir y al cerrar cada partida) y `CargarMundo()` lo entrega. Lo que envuelve al pueblo (`MundoConHub`, `MundoConInteriores`) va en `Arranque.Envolver`, así lo usan igual la sala y el cliente. Siempre con `SistemaCiudad.LeerMundo`: es el que agrega el relleno (`Ciudad.Relleno.Completar`) que se ve; con `MapaPueblo.Leer` a secas esas cosas se atraviesan.
- **Relleno del pueblo** (`Vista/Ciudad/Puro/Poblado.cs`, lo llama `Relleno.Completar` antes de los muebles de vereda): casas sin interior en el pasto vacío (copian tamaño, colores y techo de una vecina del barrio; las de adelante con antejardín, camino y a veces auto), tiendas abiertas a las 4 AM, árboles de vereda, de patio y de plaza, bodeguitas en los patios, autos en las entradas, paraderos, carteles de avenida y cajas. Todo va a `MapaDatos` como edificios, árboles, autos y objetos, así choca igual en la sala y en el dibujo, y sale siempre igual. Nada a menos de `Poblado.LejosDisco` (80 m) de la disco. Los árboles del mapa que caían dentro de una casa nueva se sacan. Ids con `Poblado.Marca` (`x_p_`).
  - Tiendas abiertas: edificios con tipo `tienda_<rubro>_<n>` (`Poblado.Rubros`: peluquería, ferretería, colchones, óptica, sushi y otros, nombres inventados; `Poblado.Nombre(tipo)`). Unas son locales del centro que ya estaban, otras nuevas en esquinas de barrio; hasta `Poblado.MaxTiendas`, a 75 m o más entre ellas. Las dibuja `Taller.Tienda`: vitrina abierta, local prendido por dentro y monitos quietos de adorno (malla de la ciudad, no son npcs).
  - Objetos nuevos que chocan: `cajas` (1,1 x 0,8, alto 0,85, trepables) y `cartel` (dos postes; el aviso va en `Calle`). El paradero choca también en su costado.
  - `Herramientas/net/VerCiudad`: cuenta lo que pone (`poblado: ...`), revisa choques y rutas, y con carpeta de salida deja `poblado.json` (lo nuevo, en ejes de mapa.json). `... VerCiudad tiempo mapa.json` mide la carga. El simulador (`simular`) usa el relleno con `CANDE_RELLENO=1`.
- **Para unir una rama**: su módulo en `FabricaSala` (y sus fichas fuera de `Prestados`), su sistema en `Arranque.Sistemas()`, su envoltura en `Envolver()`. Lo del hub en `EnchufesUI` ya está escrito entre `#if CANDE_HUB`: se borran los `#if` y el lobby pasa a jugarse adentro. Mientras tanto el lobby es la pantalla de elegir con el botón ¡Partir!
- **Pausa**: en solitario congela la noche (`PartidaLocal.Pausa`); con invitados sigue.
- La lógica de los minijuegos está en `Cande.Minijuegos` (no `Cande.Minis`: ese nombre es una clase de los encuentros).
- **Jugador automático**: `Herramientas/unity/probar.sh <guiones> <carpeta fotos> <registro>`. Aprieta los botones del menú, camina con W y mouse, compra, pelea, usa el poder, abre cada app, pide Uber, abre la reja, duerme y vuelve al menú; saca fotos y anota errores, textos cortados, cuerpos que no tocan el suelo, cuadros sin el monito a la vista, tiempos por sistema y llamadas de dibujo. Guiones: `noche` (una noche entera), `red` (anfitrión e invitado con `TransporteMemoria`), `minis`, `poderes`, `lugares`, `gente`, `autos`, `clima`. `CANDE_FICHA` y `CANDE_SEMILLA` eligen amigo y noche. Está en `Vista/Prueba` y solo existe en el editor o con el símbolo `CANDE_PRUEBA`. Con `JUEGO=Builds/Prueba/Candelaria.x86_64` (se arma con `Construir.PruebaLinuxConsola`) corre un ejecutable de verdad, con ventana y clics. Algo nuevo que se juegue conviene agregarlo a un guión.
- **Cosas que se dibujan pero no chocan**: `DONDE=1 dotnet run -c Release --project Herramientas/net/VerCiudad -- <mapa.json>` las lista por sitio. Lo que asome más de 30 cm de un muro tiene que chocar en `MapaPueblo.Solidos`: si no, se atraviesa y la cámara se mete adentro.
- **Color**: `PC_RPAsset` va con ajuste de color HDR (`m_ColorGradingMode: 1`). En LDR la noche sale a manchas.
- **Recorrido corto por la red de verdad**: `Herramientas/unity/recorrido.sh <carpeta fotos> <registro>`. Abre el proyecto, espera el pueblo, elige amigo, parte la noche, camina y vuelve al menú; deja fotos con la interfaz encima y termina con código 1 si hubo un error.

## La disco (`ModuloHub`, Fase.Lobby)
Mensajes nuevos: `bolsillos`, `perfil`, `charla`.
**Antes de caer** el asiento no tiene cuerpo (`Yo.MonitoId = 0`): la vista muestra la pantalla de elegir. Al volver del final pasa lo mismo.
| Mensaje | Cuándo | Qué hace |
|---|---|---|
| `perfil` | al conectarse | A = máscara de easter eggs ya encontrados (bit i = `MedidasHub.Huevos[i]`), N = con cuántos amigos distintos ha salido, Txt = ids de los amigos con los que ya tuvo un final bueno, separados por coma |
| `elegir` | lobby | si está libre, es tuyo. Si lo tiene otro que todavía no cae, se juega a cachipún (`charla` a los dos). Si ya cayó, no hay caso. Con cuerpo puesto, cambias de monito ahí mismo |
| `recuerdo` | lobby | Txt = id del recuerdo; vacío = sin recuerdo. `"cono+sifilis"` = el elegido más la peste pendiente. La sala valida que exista |
| `recuerdo` | noche, sin texto | usa el recuerdo de botón (`FichaRecuerdo.Boton`) |
| `bolsillos` | lobby | qué va en el bolsillo 1, el bolsillo 2 y la mano; tienen que ser las tres cosas |
| `caer` | lobby | crea el cuerpo adentro de la disco |
| `listo` | con cuerpo | con todos listos parte una cuenta de 3 s y se sale (`Fase.Intro`). E en la puerta es lo mismo. `empezar` del anfitrión sale al tiro |
| `charla` | con una abierta | A = 0, 1 o 2 |
| `baile` / `frase` | con cuerpo | bailar hasta que se mueva (también sirve en la noche) / decir una frase suya |
| `mini` | práctica | igual que en la noche; N = −1 la suelta |
| `opcion` | anfitrión | `bravura` 0 piola, 1 normal, 2 brava · `mods` máscara de `Modificador`, −1 al azar · `amigos` de la máquina 0..7, −1 al azar. Quedan en `S.Run.Opcion(clave, def)` |

Evento `Hub`: `Txt = "clave|..."`.
| Clave | Datos |
|---|---|
| `pantalla|<punto>` | para uno: abrir `guardarropia`, `casilleros`, `muro` o `vip` |
| `charla|<quién>|<frase>|<r1>|<r2>|<r3>` | para uno: conversación, cachipún o disputa. A = npc (0 = nadie), N = segundos para contestar. `charla` solo = se cerró |
| `contacto|<ficha npc>|<nombre>|<usuario>` | para uno: le dieron su Instagram. En la noche queda en `Monito.Contactos` |
| `huevo|<id>|<título>|<texto>` | para uno: easter egg nuevo. A = cuántos lleva, N = total |
| `musica|<nombre>` | A = índice de la canción |
| `pista` | N = 1 se prendió, 0 se apagó |
| `barra` | N = 0 cerró la barra, 1 abrió |
| `opcion|<clave>` | N = valor |
| `cuenta` | N = segundos para salir; −1 = alguien se arrepintió |
| `recuerdo|<id>` | para uno, en la noche: N = usos que le quedan, −1 = siempre puesto |
| `curado|sifilis` | para uno: se sanó en la farmacia, el perfil ya no la arrastra |

`Interactuable.Tipo` de la disco: el id del punto (`MedidasHub.Puntos`), `huevo`, `mina`, `wajeado`, `zapato`, `sentarse`. En la disco los demás módulos no corren: usar `TickLobby`, `DespuesLobby`, `MensajeLobby` y `AvisoLobby`.
Charcos de la disco: `Objeto` `Vomito` (el del Wajeado y las wajas) y `Charco` con `Item = "regador"`.
`MundoConHub(mundo)` envuelve al mapa en la sala y en el cliente (los dos con la misma envoltura); `Pueblo` es el mapa de verdad.

## Finales y recuerdos (`ModuloFinales`)
- `Monito.Donde` queda siempre resuelto: `casa:<x>`, `mina`, `after`, `vieja`, `preso`, `noqueado`, `mapocho`, `banca`, `cielo` (quest de la Tulita), `lugar:<id>` o `calle`. `Monito.Final` = id de `Finales`. `Finales.De(donde, ficha, mundo)` hace lo mismo en la vista.
- Evento `Final` con `Para` = slot: `Txt = "id|título|recuerdo|puntos"`, `A` = monito, `N` = 0 por ahora (todavía lo pueden despertar o llevar) o 1 definitivo. Al acabar la noche salen primero los especiales y al último el principal: **el perfil guarda solo los que traen N = 1**. `Para` = −1 es la noche del grupo: `Txt = "noche|titular||estrellas"`, `A` = puntos, `B` = personas.
- Escucha los avisos `plan` (txt = `casa:<x>` o `lugar:<id>`, o vacío), `noche_historica` (quien; su final bueno vale 1 más), `monje` (quien le pegó a uno; los golpes a `el_monje` ya los cuenta solo), `boto_jefa` (quien) y `waja`.
- `S.Gratis(m, que)`: preguntar justo antes de cobrar. `"uber"` (y queda el efecto `uber_seguro` 180 s), `"tienda:<lugar>"`, `"reja"` (un acierto menos), `"pacos"` (ya lo usa `S.Preso`).
- Balance: `CANDE_NOCHES=200 dotnet run --project Pruebas.csproj -v q -- balance` juega 200 noches por amigo, solo y en grupos de 4, con todo lo que esté unido, y falla si alguno queda a más de 8 puntos del promedio (descontado el margen de error). `CANDE_GRUPO=4` corre solo los grupos; `CANDE_AMIGOS=ian,abdo` acota. `SimuladorBalance.Noche` juega una sola.
- `Balance.Sueno(ficha)`: cuánto más rápido o más lento le da sueño a cada amigo, para que los lentos y los que viven lejos no queden en desventaja. **Se vuelve a sacar al final de cada unión**, porque depende del mapa y de la IA: `CANDE_CALIBRAR=3 CANDE_NOCHES=40` con el mismo comando imprime la tabla para pegar en `Balance.cs`.
- Efectos que deja un recuerdo: `no_resbala`, `seco` (río y lluvia no molestan), `uber_seguro`, `rapido_zapatillas`, `encantada` y `bailando` en la gente.

## Avisos internos (`Sala.Aviso(clave, quien, txt)`)
`ruido` (txt = radio en metros; lo escuchan las enemigas) · `compro` (txt = item) · `monje` (le pegaron, txt = lucas que soltó) · `parada` (txt = lugar) · `espabilo` (txt = cómo) · `salvado` (txt = dónde lo acostaron) · `abriendo_reja` / `fallo_reja` / `abrio_reja` (txt = índice de casa) · `subio_uber` / `bajo_uber` · `durmio` · `poder` (txt = poder_id) · `llamar_jefa` (txt = índice de casa) · `sol`.
`tomo` (txt = trago) · `waja` · `volado`.
`salieron` (primer tick de la noche, con todos los módulos armados: el gancho para la votación) · `instagram` (quien trae el contacto, txt = ficha de la mina; uno por contacto, en ese mismo tick).
La vista inclina el cuerpo con `Movimiento.Tambaleo(curadera)`: la propia sale de `Yo.Curadera`; la de los demás monitos viaja en `Extra` (0..100).
Favores: lo que pide un npc viaja como evento `Efecto` Txt = "antojo:<item>", A = npc, N = segundos (0 = ya no quiere).
Encuentros emite: `encuentro` (txt = id, al partir) · `gano_mini` / `perdio_mini` (txt = tipo) · `skip` (se durmió en la banquita) · `patrulla` (no tenía con qué pagar el parte) · `after_en` (txt = índice de la casa, un solo aviso al partir, quien = null) · `prueba_lista` (txt = 1, 0.5, 0, o vacío si lo interrumpieron). Escucha: `practicar` (txt = tipo, desde el hub), `prueba_paco` (quien = el controlado), `compro`, `waja`, `tomo`.
Efectos que pone en los monitos: `puesto` (pedido a la IA: quédate a `Fuerza` metros de la entidad `De`), `manos` (lleva algo con las dos manos), `campeon`, `respeto_copec`, `en_after`, `bajon` y `aderezo` (la próxima comida), `aliento`, `funado` y `monje` (los mira la caja), `ram`, `picante`, `mojado`, `perfumado`, `bigotes`, `pose_t`.
`TipoObjeto.Mesa` (`Extra` = patas que le quedan; 0 = la del after, entera), `Carrito` y `Utileria` (`Extra` = enum `Utileria`). `TipoAuto.Furgon`. Auto del encuentro: `Extra` 1 = esperando, 3 = chocado.
Favores: lo que pide un npc viaja como evento `Efecto` Txt = "antojo:<item>", A = npc, N = segundos (0 = ya no quiere), B = avance 0..100. Al cumplir: `Efecto` "favor:<npc>|<premios>" y aviso `favor`.
Las claves nuevas de la ola 2 (efectos, sonidos, puntos y votos) están en `OLA2_MENSAJES.md`.
Quests (`QUESTS.md`): Efecto `quest|id|título|qué hacer|paso|pasos|marca|nombre del paso` (A = `EstadoQuest`), Efecto `tulita` (A = monito, N = segundos, solo al que fumó) y `sapo|frase`; Punto con A = 82 = la marca de la quest. Avisos: `quest`, `quest_lista`, `quest_dejada`, `quest_perdida` (txt = id). `Interactuable.Tipo` = `quest`. Efectos en los monitos: `precio_amigo` (la mano de la plaza a mitad), `tulita`, `lento_tulita`. `Monito.Donde = "cielo"`: final Mirando el cielo.
Convención de `Extra`: Monito = curadera; Npc = fase visual de su ataque (0 nada, 1 avisa, 2 ataca, 3 cansada); Auto = estado (0 anda, 1 espera, 2 lleno); Objeto = variante.

## Minijuegos de encuentros
La sala abre uno con el evento `Mini` para un jugador: `Txt = "tipo|título|instrucción|dato extra"`, `A` = id del encuentro, `N` = dificultad 0..1, `B` = semilla. El cliente juega con esa semilla y contesta con el mensaje `mini`: `Txt = tipo`, `A` = puntaje 0..100, `N` = 1 ganó, 0.5 a medias, 0 perdió. La sala valida que haya un minijuego abierto, el tiempo mínimo y máximo, y cierra con `MiniFin`. Mientras tanto `Monito.Mini` = tipo. `reja` es del módulo reja y de la interfaz; todos los demás son de `SistemaMinis`.

## Gente y director
- Un `Npc` sin `Mente` y sin `Dueno` recibe su conducta de `ModuloGente` según `Ficha.Id` (sin caso propio: la enemiga común si es hostil, si no se queda en su puesto). El módulo que quiera manejar uno por su cuenta le pone `Mente` o `Dueno` apenas lo crea.
- `ModuloDirector.Mios` son las fichas que el director coloca o suelta; las de los encuentros las agrega `FabricaSala` mientras falta su módulo. Si otro módulo quiere una (por ejemplo `rive_mods`), la saca de ahí antes de partir la run. `Fijos` = modificadores elegidos a mano (null = al azar). `Tension` 0..1, `Presupuesto`, `Respiro`, `Avance` y `JefaId` son de solo lectura.
- `Npc.EstadoIA`: patrulla, sospecha, persigue, avisa, ataca, cansada, vuelve, huye, vencida, se_va y los propios de cada una. `Npc.Objetivo` = a quién persigue o atiende; 0 = a nadie. Marcas: `Persiguiendo`, `Furiosa` (la reja falló, 6 s), `Brillo` (nariz de la Rena prendida, influencer en vivo, la ex con un poder ajeno).
- Escucha: `ruido` · `susto` (txt = radio: las comunes arrancan) · `poder` · `compro` · `abriendo_reja` · `fallo_reja` · `llamar_jefa` · `robo` · `monje` · `bajo_uber` · `sol`. Los sonidos `petardo` y `bocina` además espantan (13 y 10 m), y `grito` y `vidrio` se oyen a 22 m, los haga quien los haga.
- Avisa: `invita_noche` (quien ya aceptó, txt = id del npc) · `jefa_cierra` (quien = la jefa, txt = cuánto baja el avance) · `patrulla` (a quién suben al furgón).
- La jefa llega cuando alguien toca una reja o trepa un muro de casa, y una vez por noche sola, si el grupo lleva más de 70 s sin apuros después de los 200 s.
- El monje suelta 5 lucas con el primer empujón. La Tía Pocha (`tia_pocha`, no la Vieja del Pepo) ofrece el sofá (`invita_noche` con txt = `vieja`) con más de 72 de sueño o sin llaves, y despierta de un beso al que le lleven a caballito (`S.Espabilar` + sífilis). Los pacos que pillan mota: `S.Preso`.
- Efectos: `pase` (los pacos no lo paran), `respeto` (−10% de daño), `embajador` (poder al doble, mientras reparte flyers), `susto` (npc que huye). El poder robado se ve como `Recarga`; el cambiado es una copia de `Ficha` con otro `PoderId` (mismo `Id` e `Indice`).
- Item nuevo `chancla`: se tira y vuelve a la mano; lo maneja `ModuloGente.UsarItem`. En vuelo es un `Objeto` `Proyectil` con `Item = "chancla"` (`Extra` 1 = botada en el suelo).
- Sonidos nuevos: `pisoton`, `campana`, `musiquita` (N = velocidad 0.35..1: más lenta mientras más cerca viene la jefa).
- Efectos visuales nuevos: `flash` (N = segundos encandilado, A = a quién), `papelito` (tapa un tercio de la pantalla N segundos, solo a ese jugador; lo dibuja `Papelito` en la interfaz), `flecha` (apunta a `Pos` por N segundos, solo a ese jugador), `linea` (raya en el suelo desde A hasta `Pos` por N segundos), `tema` (luz del DJ: N = 0 celeste, 1 blanca, 2 morada), `risa`. `onda` con N = radio avisa el pisotón de la Rena y el círculo del Viejo de 120.

## Lugares, items, pestes y Uber (lo que otros pueden usar)
- **Avisos que escucha**: `invita_noche` (quien = monito que ya aceptó; txt = `after` o `vieja` si es ahí, cualquier otra cosa = donde una mina; revisa el sueño, hace el fundido y termina con `S.Llegar`) · `pegar_peste` (txt = ladillas, gonorrea, sifilis o vacío = al azar) · `curar_peste` · `descuento` (la próxima compra, a mitad de precio) · `waja` · `se_cayo`.
- **Avisos que manda**: `compro` y `robo` (txt = item) · `pillado` (txt = lugar; justo antes de `S.Preso`) · `skip` (la banquita de Abdo lo mandó a otra parte) · `helado_caido` · `subio_uber` · `bajo_uber` (txt = llego, copec, choque, otro_barrio, se_paso, o vacío si se bajó antes) · `se_robaron` (quien = npc, txt = cosa) · `ruido`.
- **Mensajes que atiende**: `tienda` (Txt = item o `robar:item`, A = interactuable) · `pasar_plata` · `guardar` · `uber` (Txt = lugar, apodo de casa, vacío = la propia, o `cancelar`) · `chat` y `frase` arriba del Uber.
- **`Interactuable.Tipo`**: tienda, cajero, pega, reparto, apuesta, cargador, refugio, velaton, banca, visita, recoger, pasar, uber, escondite. `visita` está en todo lugar que no vende nada: una vez por persona, cuenta como parada; en los de `peligro` a veces te sacan volando.
- Todos los puestos de un lugar llevan su `LugarId`.
- **Paradas y sueño**: cada lugar nuevo quita `Reglas.ParadaDespierta`. En el Uber, el que contesta (`chat` o `frase`) no cuenta como quieto; el que va callado se duerme.
- **Efectos nuevos**: valiente (−25% de daño), cono (Fuerza = golpes que aguanta), pase (pacos y guardias lo dejan pasar), bailando, reu, no_resbala (nada lo hace patinar), encandilo, mano_firme, ya_se_escondio.
- **Objetos**: cualquiera de `TipoObjeto.Item` se puede recoger, lo cree quien lo cree. `Item = "lucas"` con `Cantidad` se va solo a la billetera al pasar por encima. En Item y Proyectil, `Extra` = `CatalogoItems.Variante(id)`; `Marca.Brillo` = cosa personal botada, o algo prendido o sonando. Correr sobre Charco, Vomito o Helado bota a los monitos.
- **Auto.Extra** = 3: chocado, echando humo.
- **Bancas**: `Mundo.Bancas[0]` es la banquita de Abdo (así viene en mapa.json), la única con *skip cutscene*. En las demás, dormirse deja `Donde = "banca"`.
- **Tablas para la interfaz**: `CatalogoItems.Todos`, `Buscar`, `Nombre(cosa, fichas)`, `DeVariante`, `Inicial(ficha)`, `Ofertas(lugarId, mundo)` (la lista de precios del evento `Tienda`; `CatalogoItems.Carta` permite enchufar otra) y `PrecioPara(precio, curadera)`. `ModuloUber.Punto` y `ModuloUber.Tarifa` dan destino y precio antes de pedir.

- **Uber**: `ModuloUber.CancelaProb` (de instancia, parte en `ModuloUber.Cancela` = 0,3) es la chance de que el conductor cancele antes de aparecer; las pruebas que necesitan que llegue la ponen en 0. Los amigos de la máquina cuentan con `ModuloUber.Tarifa(mods)` (Uber caro incluido).

## La salida de la disco (pedido del dueño: que respire)
Números en `Reglas`: `SalidaCalma` 30 s, `SalidaQuieta` 60 s, `PuertaRadio` 40 m, `SalidaRadio` 80 m, `SalidaCosas` 120 m, medidos desde `Lugar("candelaria").Entrada`.
- **Lo nuevo no va ahí**: nada nuevo a menos de `SalidaRadio` de la puerta ni antes de `SalidaQuieta`. Cosas botadas (lucas, botín, items de la ola 2) desde `SalidaCosas`.
- **La puerta**: el guardia y uno más. `ModuloDirector.Puerta` = el que acompaña al guardia esta noche (sale al azar entre los que tienen `Candelaria` en `donde`); el resto se va a sus otros lugares y ningún puesto del director queda a menos de `SalidaRadio`, salvo los fijos (cajeros, farmacéutica, el de Líquidos, el guardia), que están siempre y se prenden primero.
- **Recién salidos**: los amigos de la máquina hablan a un tercio y la gente (`Conducta.Charla`) también hasta `SalidaCalma`; "pasarle" entre amigos aparece después de `SalidaCalma`; el paquete de Kevin, la visita a la disco ("Tratar de entrar de nuevo") y las pegas de los locales a menos de `SalidaRadio` (Líquidos, la Petro) esperan `SalidaQuieta`. Líquidos atiende desde el principio.
- **Cómo se mide**: `dotnet Cande.Pruebas.dll caos 24 3 d` (cuenta desde `Fase.Run`; la escena de la salida no entra). Meta en 0-30 s: como mucho 2 personas a 30 m, 2 teclas a la vez y menos de 12 globos por minuto. `PruebaSalidaTranquila.LaSalidaDeLaDiscoEsTranquila` lo revisa con las mismas noches: si algo nuevo se amontona en la salida, salta ahí.
## Wajear a propósito (`ModuloWaja`, Nucleo/Sim/Waja)
- Con más de 90 de curadera (`ModuloWaja.Desde`), de pie y sin nada en brazos, el mensaje `wajear` hace `Sala.IrseDeWaja(m, caer: false)`: misma waja y mismo charco (`Vomito`, 0,9 m al frente) pero sin caerse ni anunciarla, y 0,6 s doblado (`quieto`). Devuelve el charco (null si no estaba en pie). Con bolsa (encuentros) no queda charco ni escándalo.
- La enemiga que está al frente (3,2 m) resbala (`Flop`); la jefa queda aturdida y lenta (`lento_waja`); la Vieja del Pepo no se ensucia: reta. Al amigo pegado al frente lo bota (`causa: "tropiezo"`). Después, `susto` de 4 m. El charco bota a las que pasen corriendo (eso ya lo hacía `Conducta.Resbaladero`).
- **Testigos**: cualquier `Npc` de clase tienda, mina, autoridad, ambiente o transporte (menos el quiltro y el chofer del Uber) que lo vea: distancia `max(10, Vision)` × luz × `Monito.Visible` (agachado 0,6), mirando para allá (a menos de 3 m da lo mismo) y `Mundo.Ve`. Los curados (`TextosWaja.Curados`) aplauden y no cuentan.
- **La escoba**: `Sala.NoAtiende(m, npc, lugar)` (lo pone `ModuloWaja` en `Sala.Escoba`). Queda con ese personaje (y, si es tienda o mina, con su ficha aunque vuelva a aparecer) y, si atiende un local o vende caminando, con su `LugarId`. Preguntan: las cajas de `ModuloLugares` (texto "No te atienden: te vieron wajear"), las misiones de las paradas (`MisionParada.Vetado`), los favores, el sofá de la Tía Pocha, `ConductaMina.Elegir` y todo `Conducta.Ofrecer` / `OfrecerEn`. A la máquina simplemente no le ofrecen nada. Las minas que andaban detrás de él se van (`se_va`). Pacos, seguritos y guardias no quedan con escoba: llaman (pesan 2,5).
- **Los pacos**: la llamada tarda `40 s / testigos` (`ModuloWaja.Llamada`). Llegan dos `Npc` de la ficha `pacos` (su `ConductaPaco` de siempre, con patrulla) a 26–42 m, fuera de la vista, nunca a menos de 80 m de la disco ni en el primer minuto, de a una patrulla y solo si cabe en `ModuloDirector.MaxNpcs`. El módulo solo les mueve `Casa` y `EstadoIA` (`control` = van a donde lo vieron por última vez; `persigue` = lo ven); al alcanzarlo, la prueba de caminar derecho es la de siempre. Si se mete a un local lo esperan en la puerta. Sin verlo 14 s se rinden; con la prueba hecha (`pase`) o su noche terminada se van (`se_va`). Si en 90 s después de la llamada no hubo cómo traerlos, cortan.
- Avisos: `escoba` (quien = el que wajeó, txt = ficha del testigo) · `pacos_waja` (quien = el buscado, txt = `llegan`, `lo_ven` o `se_van`). Los de la máquina wajean solos si nadie mira y están por irse de waja, o si tienen una enemiga encima.
## Conos y clínica (`ModuloConos`, `ModuloClinica`, Nucleo/Sim/Conos)
- Van en `FabricaSala` después de Favores y antes de Lugares (el cono en la mano es de ModuloConos, antes que ModuloItems). Usan su propio `Azar` sacado de `Run.Semilla`: no le mueven los números a nadie.
- **Conos**: `Objeto` `Utileria` con `Extra = Utileria.Cono`, `Dueno` = monito que lo plantó (0 = de la calle). `Interactuable.Tipo` = `cono` (E medio segundo). En la mano son el item `cono`, uno por mano. Nunca a menos de 80 m de la disco; aparecen cuando alguien pasa a 140 m. Los `cono` de botín de ModuloItems se paran al empezar.
- Efectos: `cono` (el casco: aguanta un golpe, lo gasta ModuloItems.AlDanar; al caerse queda el cono botado) · `de_la_obra` (recuerdo Chaleco reflectante: nadie te persigue por un cono). `ModuloConos.Lleva(m)` = conos encima (manos + casco); con 3 en una casa sale el final especial `conos`.
- Avisos: manda `cono_robado` (quien = monito, txt = id del paco o segurito que lo vio; lo atiende ModuloGente con `Conducta.AlCono`) y `choque_cono` (quien = el Uber con gente que pasó por encima de un cono plantado; ModuloUber choca ahí). Escucha `cono_requisado` (quien = monito, txt = id del que lo pilló): le quita todos los conos y quedan parados al lado del paco.
- Eventos `Efecto`: `conos` (para uno: `N` = robados en la noche, `B` = los que lleva encima; el HUD los muestra) · `casco_cono` (`A` = monito, `N` = 1 puesto / 0 se cayó; se repite cada 2 s).
- **Clínica**: solo las noches en que anda Abdo. La enfermera (`enfermera_turno`, `Mente` = el módulo, no camina) y su pantalla (`Utileria.Radiografia`, que pasa a `Utileria.Cocos`) aparecen cuando alguien se acerca a la clínica y hay cupo (`ModuloDirector.MaxNpcs - 1`). Los cocos que saltan son `Utileria.Coco` (30 s). Evento `Efecto` `apodo:Medios Cocos` (`A` = Abdo, `N` = 1, cada 5 s): `Etiquetas` lo pone en vez del nombre, también sobre la cabeza propia.

## Reja
- `Interactuable.Tipo`: `reja` (abrir, forzar o cerrar), `sostener` (apretado mientras otro abre), `puerta` (acostarse, o dejar acostado al que se lleva a caballito). `LugarId` = id de la casa. Hay una de cada una en todas las casas, menos las de fuera del mapa. Con las llaves del dueño en el grupo son 3 aciertos; si no, 5.
- Evento `Mini` con `Txt = "reja"`: `A` = casa, `N` = dificultad 0..1, `B` = semilla. Todo lo que se dibuja sale de `MiniReja` (`Faltan(B)` rondas que quedan, `Aguja`, `Centro`, `Zona`, `Acierta`). Si llega otro `Mini` con el juego abierto, solo se pone al día la dificultad y las rondas que faltan. Cierra con `MiniFin`.
- Respuesta `mini("reja", A = aciertos, N)`: 0.5 acierto, 1 acierto final, 0 fallo, -1 soltarla sin castigo. La sala lleva su propia cuenta.
- Avisos: `llamar_jefa` sale una vez por casa, al tocar la reja o trepar · `cerro_reja` (txt = casa) · `susto` (un fantasma, txt = radio) · escucha `jefa_cierra` (quien = la jefa, txt = cuánto baja el avance, 0..100).
- Mensaje `fantasma`: `frase`, `asustar`, `siguiente`. El fantasma es otra entidad con `Marca.Fantasma` (la crea la sala, el cuerpo queda donde durmió: `S.CuerpoDe(slot)`); vuela por todo el mapa con Mover, Saltar sube y Agachar baja.
- `Run.Premios` y evento `Premio`: slot -1 = un amigo de la IA; el detalle siempre trae el nombre.
- Sonidos nuevos: `trepar`, `reja_cierra`.
La sala abre uno con el evento `Mini` para un jugador: `Txt = "tipo|título|instrucción|dato extra"`, `A` = id del encuentro, `N` = dificultad 0..1, `B` = semilla. El cliente juega con esa semilla y contesta con el mensaje `mini`: `Txt = tipo`, `A` = puntaje 0..100, `N` = 1 ganó, 0.5 a medias, 0 perdió. La sala valida que haya un minijuego abierto, el tiempo mínimo y máximo, y cierra con `MiniFin`. En `preguntas`, el renglón de memoria que parte con `-` se dibuja tachado. El texto de práctica sale de `Minis.DePractica(tipo, azar).Txt`. Mientras tanto `Monito.Mini` = tipo. `reja` es del módulo reja y de la interfaz; todos los demás son de `SistemaMinis`.

## Gente que camina (`ModuloPeatones`)
- Fichas `peaton_*` (clase `ambiente`): micro, pucho, celular, curado, turno, trote, pan. `FichaNpc.Relleno` = es una de ellas. **No cuentan para `ModuloDirector.MaxNpcs`** (el director tampoco las saca para hacer espacio; todo módulo que compare con el tope cuenta con `ModuloDirector.Gente(sala, vivos)`, que no las incluye, y no con `Sala.Npcs.Count`): tienen su tope, `ModuloPeatones.Tope()` = 5 + jugadores, máximo 10, y no más de 6 a 70 m de un mismo monito.
- Aparecen a 34–72 m de alguien, fuera de su vista (cono de 0,95 rad con muros), nunca a menos de 85 m de la disco ni antes de los 60 s, de a uno cada 2,6 s y a 12 m de otro. Se borran a más de 115 m, o a más de 80 m si nadie los ve hace 6 s. Usan su propio `Azar` (sembrado con la semilla de la noche) para no correrle los números a los demás módulos.
- Llevan `Npc.Mente` = `ModuloPeatones.Peaton` (ModuloGente no los toma) y `Npc.EstadoIA`: camina, espera, fuma, telefono (con `Marca.Hablando`), trota, curado, roban, persigue (`Hostil` y `Marca.Persiguiendo` solo mientras corretea), ofendido, susto. No reciben daño (`AlDanar` = 0). Se asustan con petardo, bocina y grito; un empujón los ofende y se van. El del pucho echa el efecto `vapor` cada 3–5 s si hay alguien a 35 m.
- `Interactuable.Tipo` = `robar`, solo para jugadores (la IA no roba), a 1,8 m y con el texto puesto solo a esa distancia. Una vez por persona y peatón.
- Minijuego `robo` (de este módulo y de `Vista/UI/MiniRobo`, no de `SistemaMinis`): evento `Mini` con `Txt = "robo|<nombre>|<1 si te está mirando>"`, `A` = npc, `N` = dificultad, `B` = semilla. Barra con aguja que va y viene (`MiniRobo.Aguja`, `Centro`, `Zona`, `Acierta`): se aprieta una vez. Respuesta `mini("robo", A = milisegundos de aguja, N = 1 cree que le achuntó / 0 / −1 la soltó)`; la sala lo revisa con la misma cuenta y con su reloj. Cierra con `MiniFin` (N = 1 ganó). De frente cuesta más que por la espalda.
- **Bien**: 100 pesos (`Pesos.Dar`), el peatón ni se entera (al rato se palpa el bolsillo). **Mal**: grita (sonido `grito`), te corretea 6 s a 4,3 m/s después de 1 s de reacción (la barra se cierra al tiro para que alcances a arrancar) (corriendo apenas se zafa; caminando te alcanza: empujón y 6 de vida) y quedas con el efecto `fichado` 180 s.
- `fichado`: `ConductaPaco` lo ve desde 15 m aunque vaya sobrio, lo para y le pasa un parte aunque camine derecho (y se le borra).
- `Monito.Pesos` (0..999): `Pesos.Dar(sala, monito, pesos)` los suma y cada 1000 da una luca con `S.DarPlata`. El jugador lo ve con el evento `Efecto` `pesos` (`A` = monito, `N` = pesos que lleva, `B` = lo que sumó recién; solo para él, se repite cada 10 s). El HUD muestra "+$100" y "tu plata · $300".
- Aviso `robo_peaton` (quien = monito, txt = `bien` o `mal`). Para pruebas: `ModuloPeatones.Poner(ficha, pos, rumbo, hace)` y `Gente`.
