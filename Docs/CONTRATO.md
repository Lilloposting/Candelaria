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
- `Monito.Donde` queda siempre resuelto: `casa:<x>`, `mina`, `after`, `vieja`, `preso`, `noqueado`, `mapocho`, `banca`, `lugar:<id>` o `calle`. `Monito.Final` = id de `Finales`. `Finales.De(donde, ficha, mundo)` hace lo mismo en la vista.
- Evento `Final` con `Para` = slot: `Txt = "id|título|recuerdo|puntos"`, `A` = monito, `N` = 0 por ahora (todavía lo pueden despertar o llevar) o 1 definitivo. Al acabar la noche salen primero los especiales y al último el principal: **el perfil guarda solo los que traen N = 1**. `Para` = −1 es la noche del grupo: `Txt = "noche|titular||estrellas"`, `A` = puntos, `B` = personas.
- Escucha los avisos `plan` (txt = `casa:<x>` o `lugar:<id>`, o vacío), `noche_historica` (quien; su final bueno vale 1 más), `monje` (quien le pegó a uno; los golpes a `el_monje` ya los cuenta solo), `boto_jefa` (quien) y `waja`.
- `S.Gratis(m, que)`: preguntar justo antes de cobrar. `"uber"` (y queda el efecto `uber_seguro` 180 s), `"tienda:<lugar>"`, `"reja"` (un acierto menos), `"pacos"` (ya lo usa `S.Preso`).
- Balance: `CANDE_NOCHES=200 dotnet run --project Pruebas.csproj -v q -- balance` juega 200 noches por amigo, solo y en grupos de 4, con todo lo que esté unido, y falla si alguno queda a más de 8 puntos del promedio (descontado el margen de error). `CANDE_GRUPO=4` corre solo los grupos; `CANDE_AMIGOS=ian,abdo` acota. `SimuladorBalance.Noche` juega una sola.
- `Balance.Sueno(ficha)`: cuánto más rápido o más lento le da sueño a cada amigo, para que los lentos y los que viven lejos no queden en desventaja. **Se vuelve a sacar al final de cada unión**, porque depende del mapa y de la IA: `CANDE_CALIBRAR=3 CANDE_NOCHES=40` con el mismo comando imprime la tabla para pegar en `Balance.cs`.
- Efectos que deja un recuerdo: `no_resbala`, `seco` (río y lluvia no molestan), `uber_seguro`, `rapido_zapatillas`, `encantada` y `bailando` en la gente.

## Avisos internos (`Sala.Aviso(clave, quien, txt)`)
`ruido` (txt = radio en metros; lo escuchan las enemigas) · `compro` (txt = item) · `encontro_llaves` · `abriendo_reja` / `fallo_reja` / `abrio_reja` (txt = índice de casa) · `subio_uber` / `bajo_uber` · `durmio` · `poder` (txt = poder_id) · `llamar_jefa` (txt = índice de casa) · `sol`.
`tomo` (txt = trago) · `waja` · `volado`.
`salieron` (primer tick de la noche, con todos los módulos armados: el gancho para la votación) · `instagram` (quien trae el contacto, txt = ficha de la mina; uno por contacto, en ese mismo tick).
La vista inclina el cuerpo con `Movimiento.Tambaleo(curadera)`: la propia sale de `Yo.Curadera`; la de los demás monitos viaja en `Extra` (0..100).
Favores: lo que pide un npc viaja como evento `Efecto` Txt = "antojo:<item>", A = npc, N = segundos (0 = ya no quiere).
Convención de `Extra`: Monito = curadera; Npc = fase visual de su ataque (0 nada, 1 avisa, 2 ataca, 3 cansada); Auto = estado (0 anda, 1 espera, 2 lleno); Objeto = variante.

## Minijuegos de encuentros
La sala abre uno con el evento `Mini` para un jugador: `Txt = "tipo|título|instrucción|dato extra"`, `A` = id del encuentro, `N` = dificultad 0..1, `B` = semilla. El cliente juega con esa semilla y contesta con el mensaje `mini`: `Txt = tipo`, `A` = puntaje 0..100, `N` = 1 ganó, 0.5 a medias, 0 perdió. La sala valida que haya un minijuego abierto, el tiempo mínimo y máximo, y cierra con `MiniFin`. Mientras tanto `Monito.Mini` = tipo. `reja` es del módulo reja y de la interfaz; todos los demás son de `SistemaMinis`.
