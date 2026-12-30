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
8. Nada de assets ajenos ni nombres o logos de Schedule I. Todo procedural.

## Carpetas
`Assets/Candelaria/Codigo/Nucleo/{Comun,Datos,Mapa,Sim,Red}` · `Codigo/Vista/{Base,Ciudad,Monitos,UI,Audio,Atmosfera,RedUnity}` · `Codigo/Editor` · `Resources/{Datos,Shaders,UI}` · `Herramientas/net` (compilar y probar sin Unity).

## Compilar y probar
```bash
cd Herramientas/net && CANDE_OBJ=<carpeta propia> dotnet run --project Pruebas.csproj -v q -- <filtro>
CANDE_OBJ=<carpeta propia> dotnet build Vista.csproj -v q -nologo
```
Cada módulo trae su archivo `Herramientas/net/Pruebas/Prueba<Modulo>.cs` con métodos `[Prueba]`.

## Mensajes del cliente (`Sala.Mensaje`)
elegir(Txt ficha) · listo(A) · empezar(A semilla) · lobby · caer · votar(Txt "lugar:<id>" o "casa:<apodo>") · punto(Txt "texto|x|z" en metros, ejes de Unity; vacío = borrar el mío) · responder(A slot del punto, N 1 voy / 0 paso) · casino(Txt juego, A apuesta en dólares, N jugada) · llamar(A slot) · chat(Txt) · casilla(A) · frase(A índice) · baile(A) · mini(Txt tipo, A rondas ganadas, N 1 ganó / 0 perdió / 0.5 acierto parcial) · tienda(Txt item, A interactuable) · uber(Txt lugar) · telefono(Txt app) · fantasma(Txt accion) · like / swipe(A 1 sí, 0 no) · pasar_plata(A entidad, N lucas) · guardar(A mano) · recuerdo(Txt id) · opcion(Txt clave, N valor)

## Claves de sonido (Evento.Sonido) y visuales (Evento.Efecto)
Sonido: paso, tropiezo, golpe, caida, agua, bocina, frenazo, motor, reja_abre, reja_falla, reja_acierto, compra, plata, comer, tomar, eructo, vomito, perro, grito, risa, chancleta, celular, mensaje, sirena, silbato, trueno, magia, poder, jefa, victoria, muerte, cumbia, petardo, vidrio, uber_llega.
Efecto: polvo, estrellas, corazones, onda, aceite, humo, chispas, teleport, pelos, notas, billetes, vapor, salpicon, confeti, grito, enojo, zzz, luz, explosion.
Un módulo puede agregar claves nuevas si las anota aquí.

### Mini poderes
Sonidos nuevos: `llanto`, `bombo`, `foto`, `palitroques`, `campana`.
Visuales nuevos (`A` = de quién es; `N` = segundos que dura y 0 = se acabó, salvo que diga otra cosa). Los que duran se repiten cada 2 s, así que no hay que contar con ver el primero:
| Clave | A | N |
|---|---|---|
| `mini_carga` | dueño, solo para ese jugador | 0..1: medidor de su tarjeta (1 = listo o lleno) |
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

## Quién hace cada cosa (nombres fijos: los demás los van a usar)
| Módulo | Clases públicas | Carpeta |
|---|---|---|
| mapa | `MapaPueblo : IMundo` con `static MapaPueblo Leer(string json)` y `MapaDatos Datos` (calles, agua, cerros, edificios, props, ya en ejes de Unity) | Nucleo/Mapa |
| red | `ServidorPartida(Sala, ITransporteServidor)` con `Actualizar(float dt)`; `ClientePartida(ITransporteCliente, IMundo, Catalogo) : IPartida`; `PartidaLocal : IPartida` (sala + cliente en memoria, y opcionalmente un transporte para invitados); `TransporteMemoria` (latencia, pérdida, desorden simulados); en Vista/RedUnity `OnlineUnity : IOnline` | Nucleo/Red, Vista/RedUnity |
| poderes | `ModuloPoderes : Modulo` (los 24, por `Ficha.PoderId`) | Nucleo/Sim/Poderes |
| amigos | `ModuloAmigos : Modulo` (IA de los amigos: escribe `Monito.Ent`) | Nucleo/Sim/Amigos |
| gente | `ModuloGente : Modulo` (enemigas, minas, jefas, ambiente), `ModuloDirector : Modulo` (qué aparece, dónde y cuándo; modificadores) | Nucleo/Sim/Gente |
| lugares | `ModuloLugares : Modulo` (tiendas, bancas, noche, farmacia, plata), `ModuloItems : Modulo`, `ModuloPestes : Modulo`, `ModuloUber : Modulo` | Nucleo/Sim/Lugares |
| reja | `ModuloReja : Modulo` (destino, llaves, minijuego de la reja, muros, llegada, final, premios, sol) | Nucleo/Sim/Reja |
| mini poderes | `ModuloMiniPoderes : Modulo` y la tabla estática `MiniPoderes` (por id de ficha: nombre, descripción, `EscalaAlto`, `EscalaAncho`, radio) que usa también la vista | Nucleo/Sim/MiniPoderes |
| hub y finales | `ModuloHub`, `MundoConHub`, `ModuloFinales`, tablas `Finales` y `Recuerdos`; en la vista `SistemaHub`, `Perfil` | Nucleo/Sim/Hub, Vista/Hub |
| paradas | `MundoConInteriores`, `ModuloParadas`; en la vista `SistemaInteriores` | Nucleo/Sim/Paradas, Vista/Interiores |
| ola 2 | `ModuloPlan`, `ModuloCelular`, `ModuloDespertar`, `ModuloFavores`, `ModuloExtras`; en la vista `SistemaPlan`, `SistemaCelularExtra`, `SistemaSalida`, `SistemaFavores` | Nucleo/Sim/Ola2, Vista/Ola2 |
| encuentros | `ModuloEncuentros : Modulo` (lo que pasa en el camino: cornetes, COBS, mods, banquita, after…) y `CartaLugares` (qué vende cada lugar) | Nucleo/Sim/Encuentros |
| minis | `SistemaMinis : Sistema` (todos los minijuegos menos la reja) | Vista/Minis |
| ciudad | `SistemaCiudad : Sistema` | Vista/Ciudad |
| monitos | `SistemaMonitos : Sistema` (monitos, gente, objetos, autos) | Vista/Monitos |
| ui | `SistemaUI : Sistema` | Vista/UI |
| atmosfera | `SistemaAtmosfera`, `SistemaEfectos`, `SistemaAudio : Sistema` | Vista/Atmosfera, Vista/Audio |
| integración | `SistemaCamara`, `SistemaEntrada`, `Arranque`, `Codigo/Editor` | Vista/Base, Editor |

Orden de los módulos en la sala: Hub, Reja, Director, Encuentros, Lugares, Items, Pestes, Uber, MiniPoderes, Poderes, Gente, Amigos, Finales.

## Avisos internos (`Sala.Aviso(clave, quien, txt)`)
`ruido` (txt = radio en metros; lo escuchan las enemigas) · `compro` (txt = item) · `encontro_llaves` · `abriendo_reja` / `fallo_reja` / `abrio_reja` (txt = índice de casa) · `subio_uber` / `bajo_uber` · `durmio` · `poder` (txt = poder_id) · `llamar_jefa` (txt = índice de casa) · `sol`.
`tomo` (txt = trago) · `waja` · `volado`.
La vista inclina el cuerpo con `Movimiento.Tambaleo(curadera)`: la propia sale de `Yo.Curadera`; la de los demás monitos viaja en `Extra` (0..100).
Favores: lo que pide un npc viaja como evento `Efecto` Txt = "antojo:<item>", A = npc, N = segundos (0 = ya no quiere).
Convención de `Extra`: Monito = curadera; Npc = fase visual de su ataque (0 nada, 1 avisa, 2 ataca, 3 cansada); Auto = estado (0 anda, 1 espera, 2 lleno); Objeto = variante.

## Minijuegos de encuentros
La sala abre uno con el evento `Mini` para un jugador: `Txt = "tipo|título|instrucción|dato extra"`, `A` = id del encuentro, `N` = dificultad 0..1, `B` = semilla. El cliente juega con esa semilla y contesta con el mensaje `mini`: `Txt = tipo`, `A` = puntaje 0..100, `N` = 1 ganó, 0.5 a medias, 0 perdió. La sala valida que haya un minijuego abierto, el tiempo mínimo y máximo, y cierra con `MiniFin`. Mientras tanto `Monito.Mini` = tipo. `reja` es del módulo reja y de la interfaz; todos los demás son de `SistemaMinis`.
