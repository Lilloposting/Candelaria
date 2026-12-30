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

## Avisos internos (`Sala.Aviso(clave, quien, txt)`)
`ruido` (txt = radio en metros; lo escuchan las enemigas) · `compro` (txt = item) · `encontro_llaves` · `abriendo_reja` / `fallo_reja` / `abrio_reja` (txt = índice de casa) · `subio_uber` / `bajo_uber` · `durmio` · `poder` (txt = poder_id) · `llamar_jefa` (txt = índice de casa) · `sol`.
`tomo` (txt = trago) · `waja` · `volado`.
La vista inclina el cuerpo con `Movimiento.Tambaleo(curadera)`: la propia sale de `Yo.Curadera`; la de los demás monitos viaja en `Extra` (0..100).
Favores: lo que pide un npc viaja como evento `Efecto` Txt = "antojo:<item>", A = npc, N = segundos (0 = ya no quiere).
Convención de `Extra`: Monito = curadera; Npc = fase visual de su ataque (0 nada, 1 avisa, 2 ataca, 3 cansada); Auto = estado (0 anda, 1 espera, 2 lleno); Objeto = variante.

## Minijuegos de encuentros
La sala abre uno con el evento `Mini` para un jugador: `Txt = "tipo|título|instrucción|dato extra"`, `A` = id del encuentro, `N` = dificultad 0..1, `B` = semilla. El cliente juega con esa semilla y contesta con el mensaje `mini`: `Txt = tipo`, `A` = puntaje 0..100, `N` = 1 ganó, 0.5 a medias, 0 perdió. La sala valida que haya un minijuego abierto, el tiempo mínimo y máximo, y cierra con `MiniFin`. Mientras tanto `Monito.Mini` = tipo. `reja` es del módulo reja y de la interfaz; todos los demás son de `SistemaMinis`.
