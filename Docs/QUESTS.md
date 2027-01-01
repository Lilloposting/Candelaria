# Quests largas

Pedido del dueño (COLA punto 2 y "separar los quests"): cadenas de 4 a 6 pasos que cruzan el pueblo, con varios amigos metidos. Cada paso sirve por sí solo, así que se puede dejar a medias. Y que no se amontonen: **una sola quest ofrecida o activa a la vez por grupo**.

Código: `Codigo/Nucleo/Sim/Quests` (`ModuloQuests`, la base `Quest` y las seis: `QuestTulita`, `QuestAfter`, `QuestMods`, `QuestVieja`, `QuestCobs`, `QuestMonje`) y en la vista `Codigo/Vista/Quests` (`SistemaQuests`, `PanelQuest`). Pruebas: `Herramientas/net/Pruebas/PruebaQuests.cs`.
Medidor con personas de verdad (el `caos` normal juega solo con bots, y a los bots no se les ofrece ninguna): `dotnet Cande.Pruebas.dll quests [noches] [personas]` (`Pruebas/MedidorQuests.cs`). Las personas caminan a su casa y se desvían a la quest que les sale cerca; dice cuándo y dónde salen, si alguna vez hay dos y cuánta gente traen.

## Las reglas del armazón (`ModuloQuests`)
- La primera **no antes de los 90 s** de la noche (`Primera`) **ni a menos de 80 m de la disco** (`LejosDisco`: se mide el gancho, o sea dónde se ofrece).
- **Una a la vez.** Mientras haya una ofrecida o activa no se ofrece otra, aunque haya otro jugador lejos y solo.
- **Entre una y otra**: 120 s (`Entre`) y que el gancho nuevo quede a 150 m (`Separa`) de donde terminó la anterior. Si nadie dijo que sí, se retira sola (a los `Espera` s, o si todos se alejan 90 m) y la siguiente espera solo 45 s (`TrasRetirar`).
- Cada quest se ofrece como mucho 2 veces por noche (`VecesPorNoche`) y, si alguien dijo que sí, ya no se vuelve a ofrecer.
- **A medias**: si en `Paciencia` s (240 por defecto) no avanza ningún paso y no hay nadie a 50 m de la marca, se cierra como *Dejada*. Lo que dio cada paso se queda.
- Solo se ofrecen si hay al menos una persona jugando (la máquina sola no las busca). Una quest activa sigue mientras alguna persona tenga su noche abierta (dormitando cuenta).
- Respeta el tope de gente: las quests revisan `ModuloDirector.MaxNpcs` antes de poner a alguien que no sea imprescindible. Los suyos llevan `Dueno = -1`, así el director no los saca, y `Mente` = la quest, así nadie más los mueve.
- `ModuloQuests.Forzar(id)` la ofrece ahora mismo (pruebas y consola). `SinReglas = true` se salta la hora y las distancias (solo pruebas).

## Lo que viaja por la red (nada nuevo en el protocolo)
| Qué | Evento | Datos |
|---|---|---|
| El panel | `Efecto` `quest\|id\|título\|qué hacer\|paso\|pasos\|marca\|nombre del paso` | `A` = `EstadoQuest` (0 ofrecida, 1 activa, 2 lista, 3 a medias, 4 perdida), `N` = reloj en segundos (0 = sin reloj), `Pos` = adónde ir, `Para` = −1. Cada 4 s y en cada cambio; al cerrar llega una vez con el estado final. |
| La marca | `Punto` con `A` = `AvisosQuest.Punto` (82) | `B` = 1 poner / 0 sacar, `Txt` = "Título: paso". La dibujan `SistemaPlan` (columna de luz con nombre y metros) y la brújula/mapa de la interfaz. Solo se manda cuando cambia o se corre 8 m (cada Punto suena en la pantalla), y entera al que se conecta. |
| Volado pal pico (Tulita) | `Efecto` `tulita` | `A` = monito, `N` = segundos que quedan (0 = se le pasó), `Para` = el que fumó. |
| El sapo | `Efecto` `sapo\|frase` | `Pos` = dónde fumaron, `N` = segundos, `Para` = el que fumó. |
| Globo de lo que pide | `Efecto` `antojo:clave` | el mismo de los favores (lo dibuja `SistemaFavores`). |
| Favor cumplido | `Efecto` `favor:npc\|premios` | la misma tarjeta de los favores. |

Avisos internos que manda: `quest` (quien dijo que sí, txt = id), `quest_lista`, `quest_dejada`, `quest_perdida` (txt = id). `Interactuable.Tipo` de sus teclas: `quest` (la IA de los amigos no las usa).

## Cómo se agrega una quest nueva
1. Una clase en `Codigo/Nucleo/Sim/Quests/QuestAlgo.cs` que herede de `Quest`:
   ```csharp
   public sealed class QuestMonje : Quest
   {
       public QuestMonje() : base("monje", "El viejo se va a enterar", "Paso uno", "Paso dos", "Paso tres", "Paso cuatro") { }   // 4 a 6 pasos, nombres cortos (≤ 26)
       public override bool Buscar(out V3 donde) { ... }        // ¿hay dónde ofrecerla ahora? (el armazón ya miró la hora, la disco y que no haya otra)
       protected override void AlOfrecer(V3 donde) { ... }      // el gancho: quién la ofrece y una Tecla(...) que llame a Empezar(m)
       protected override void AlEmpezar(Monito m) { ... }      // primer paso: Toca("qué hacer", dónde)
       protected override void Jugar(float dt) { switch (Paso) { ... } }   // cada paso: cuando se cumple, se premia y Avanzar("por qué")
   }
   ```
2. Una línea en `ModuloQuests.Catalogo`: `() => new QuestMonje()`.
3. Si usa a un personaje que el director pone en la calle, sacarlo de `ModuloDirector.Mios` en `FabricaSala` (como `la_del_after`), o, si es uno solo en el pueblo y además tiene que seguir saliendo en la calle, no ofrecerla mientras ande otro (`Anda`) y sacar al otro si aparece cerca (como la Vieja del Pepo).
4. Pruebas en `PruebaQuests.cs`: la quest completa en la sala de verdad, dejarla a medias y que no choque con las otras (la de "una a la vez" ya las cubre a todas).

Lo que da la base:
- `Toca(texto, dónde)` / `Ir(dónde)` / `SinMarca()`: el panel y la marca. `Reloj` = segundos que se muestran.
- `Avanzar(porQué)`: siguiente paso (al pasar el último, queda *Lista*). `IrAlPaso(k)`, `Cerrar(EstadoQuest, frase)`.
- `Tecla(pos, radio, segundos, texto, hacer, prioridad)`: una E que vale solo mientras la quest vive; se borra sola al cerrar. `texto` devuelve null cuando no toca.
- `Poner(ficha, pos)`: un personaje de la quest (se va solo al cerrar). `Caminar(n, punto, vel)`, `Seguir(n, ruta, ref i, vel)`, `Mirar(n, p)`. Los que no caminan en un tick se quedan quietos solos.
- `Dejar(TipoObjeto, pos, item, extra)`: cosas en el suelo o utilería (se borran al cerrar).
- `Antojo(npc, clave)` y `Premiar(m, npc, "item:x+lucas:2+vida:30+sueno:10+poder+pila+pacos")`: el globo y la tarjeta de los favores, con los premios de verdad.
- `Sitio(desde, min, max, out p)`: un punto de calle a pie, fuera del río y a 80 m de la disco. `JugadorCerca`, `GenteCerca`, `Amigo(ficha)`, `Meter(m)` (los metidos cuentan para el lugar donde terminó).
- `Q.Minis.Abrir(m, new PedidoMini { Juego = Minis.Baile(...) }, (q, puntaje) => ...)`: minijuegos (`MinisParadas`), igual que las paradas.
- `Dormir(m, donde, grande, chico)`: se queda a dormir ahí (fundido a negro con esos textos y, a los 3 s, `Sala.Llegar` con ese `Donde`). Lo lleva `ModuloQuests`, así termina aunque la quest se cierre entremedio. False si todavía no tiene sueño.
- `PonerAuto(tipo, p, rumbo)` y `Manejar(auto, ruta, ref i, vel, dt)`: un auto de la quest que anda por una ruta de `RutaAuto`; al cerrar queda donde estaba y se borra cuando nadie lo mira.
- `Anda(ficha, cerca, radio)` (¿anda otro con esa ficha que no es mío?), `HayCupo(n)` (el tope del director), `Maquina(p, r)` (un amigo de la máquina cerca), `Guino(ficha, p, r, frase)` (la frase de un amigo si anda cerca, una vez), `Charla(npc, frases, ref t, dt, cada)`, `Local(de, min, max, vende)` (el local más cercano que venda algo), `Sacarle(m, casilla)` y `Trae(m, tipos...)`.
- Una marca que se mueve suena cada 8 m: para seguir a alguien que camina con el grupo, mejor `SinMarca()` y que el panel diga qué hacer.
- Ganchos opcionales: `Esperar(dt)` (mientras se ofrece), `Aviso(clave, quien, txt)`, `Golpe(m, a)`, `Termino(m)` (se acabó la noche de uno; corre antes que `ModuloFinales`, así se puede dejar `m.Donde`), `AlMover`, `AlCerrar(fin)`.
- Para un final propio: un `Donde` nuevo (como `"cielo"`) en `Finales.De`, la fila en `Finales.Todos` y su recuerdo en `Recuerdos.Todos`, la maqueta en `amaneceres.txt` (`[id del final]`), la foto del muro en `HubFotos` + `AtlasHub.Finales`, y la fila en `FINALES.md`.

Reglas de siempre: nada nuevo a menos de 80 m de la disco ni en el primer minuto; nada de marcas ni nombres de tiendas en los textos nuevos; personajes nuevos inventados (con su ficha `.md` y `validar_personajes.py`); mota solo en caricatura y con vendedores inventados.

## La Tulita de Tala (`QuestTulita`, id `tulita`)
Se ofrece en la plaza de esta noche (donde se hace mano), si hay alguien a 30 m. El de la Mano (inventado) le hace señas.
1. **Un favor pal de la mano**: le traen algo pa la garganta (agua, bebida, café, chela, monster). Premio: *precio de amigo* (efecto `precio_amigo`, 15 min): la mano de la plaza (`MisionPlaza`) sale a mitad y la Tulita también.
2. **La otra mano**: o ganan la mano de la plaza (se la regala) o le piden la otra (2 lucas, 1 con precio de amigo) y hacen el minijuego `mano`. Queda la Tulita "en el bolsillo de la quest" (no ocupa manos).
3. **Fuego**: un encendedor botado que brilla (55–100 m), o el vago se los presta por una luca o algo de comer. Si un amigo recoge el encendedor a mano, también vale.
4. **La pipa de Pedro**: si Pedro viene, la saca del bolsillo (si es de la máquina, solo, cuando está al lado). Si no vino, está muteado en una esquina (60–110 m, como el Tuto en la plaza): al desmutearlo se suma al grupo. Si el grupo está lleno, la pipa quedó botada.
5. **La Tulita**: con los tres a menos de 6 m, se prende (E 1,5 s). 8 s para que se sumen los que quieran (la máquina, 60%). 45 s volados: `volado`, `bajon`, `lento_tulita`. Solo los que fumaron ven el mundo verde, ovnis, marcianos y el sapo; los demás los ven hablando solos, quedándose tiesos (`pose_t`), bailando y viendo estrellas.
6. **Mirando el cielo**: los que siguen a 30 m se tiran al pasto (sentados) y el sueño les sube rápido. Un amigo los saca (E 1 s) o se paran solos con 5 veces Espacio. Si se duermen ahí y nadie los despierta: final **Mirando el cielo** (`Donde = "cielo"`, regular, recuerdo *Foto borrosa del ovni*).
- Guiño: si Tala viene, reclama cada 30 s que nadie le preguntó por el nombre.

## La última y nos vamos (`QuestAfter`, id `after`)
La del After ya no la pone el director (`FabricaSala` la saca de `Mios`) ni te lleva en 8 segundos: aparece después de los 3 minutos cerca de alguien que anda a pie, lejos de la disco, y la invitación es una quest con challa.
1. **Faltan papas**: hielo y papas (o chelas): dos cosas. Se marca el local abierto más cercano que venda. Premio: el favor de siempre (+50 de vida y pila).
2. **Acompáñala**: camina 120–200 m hasta su casa (a pie, por la calle) y solo avanza si alguien va a menos de 9 m. A la cuarta parte aparece la ex de alguien; a los dos tercios, su ex (el funado). Un empujón los espanta (al funado también se le puede escuchar su versión). Si uno de ellos llega donde ella, si la dejan sola 40 s o si le pegan, baja un corazón (tiene 3); sin corazones se va sola en el taxi (*perdida*).
3. **El after**: en la vereda de su casa: parlante, sillón, mesa de beerpong, cumbia, luces y confeti, y dos amigas bailando. Lucirse: baile o beerpong. Ganar le da poder, pila y menos sueño; perder baja un corazón.
4. **¿Te quedái?**: el que se lució se queda a dormir donde ella (aviso `invita_noche` de siempre: fundido a negro y final *¿Dónde dormiste?*). Los demás pueden quedarse en el after (final *Nos quedamos en el after*). El after dura 3 minutos.

## Sí o sí fue el mods (`QuestMods`, id `mods`)
Rive Mods (ficha `rive_mods`) con su auto (`TipoAuto.RiveMods`) en una calle oscura cerca de alguien. Sale a 160 m o más del McDo, del Portal y de las bencineras de Los Trapenses, que es donde se pone su encuentro (`EncMods`), y no se ofrece si ya anda otro Rive. Si igual aparece el otro cerca, reclama que le copian los mods.
1. **No prende**: empujarle el auto (E 3 s desde atrás; si hay un amigo de la máquina al lado, ayuda). Premio: pila y *pata de fibra* (corre más 8 s).
2. **Los pendrives**: se le cayeron tres, sin etiqueta (utilería `Pendrive` con brillo, a 40–110 m y separados). Cada uno que se recoge se prueba: 70% un mod bueno (ojitos, pata de fibra, cachitos o RAM europea) y 30% fake (laggeas, te ven a ti o se te pega la bocina) y todos alrededor leen "obviamente era fake".
3. **Instalar el parche**: el minijuego `mods` en el maletero. Ganar lo instala (y el poder queda listo); a medias "se pegó en el 99%" y otra; perder es otro fake y otra.
4. **Probarlo en producción**: *All the mods* para los que estén a 30 m (corren más, pila infinita y ven a las enemigas, 32 s) y Rive se va en el auto al server, a 120–200 m por la calle. Hasta dos se cuelgan del maletero (E); en la primera curva cada uno tiene 30% de caerse (−10 de vida). Llegar antes de que se acabe el *All the mods* importa.
5. **El patch note**: Rive publica las notas del parche ("se agregó Prato, se eliminó a Herobrine"). Si llegaron a tiempo, la caja de donuts. El que tenga sueño puede dormir en el auto: final **Dormí en el auto del Mods** (`Donde = "auto_mods"`, regular, recuerdo *Pendrive sin etiqueta*). Rive se va a los 60 s.
- Guiños: Palacios le contesta "Porfavor no rive slang" si anda a 9 m cuando Rive habla; Risv ("¿Risv Mods? Ni la organización lo sabe"), Beals ("Rivemodz"), Pablo ("Sí o sí fue el mods" cuando sale un fake), Tuto (la RAM europea a doce lucas), Kevin ("¿dónde está el patch note?").

## Son las cuatro de la mañana (`QuestVieja`, id `vieja`)
La Vieja del Pepo (ficha `vieja_en_bata`). **Solo chanclazos, retos y desayuno**: nada de pestes, de la Tía Pocha ni nada subido de tono. Esta noche el Pepo no contesta y ella salió en bata a buscarlo; sale cerca de alguien y a 150 m o más de la casa del Pepo (su esquina de siempre la pone el director). Es una sola: no se ofrece si anda otra, y si aparece otra cerca mientras dura (la de la esquina o la del timbre), esa se va.
- Con ella cerca **no se corre**: al que corre a menos de 13 m le llega un chanclazo (9 de vida, empujón y estrellitas; la chancla, un `Proyectil` "chancla", va y vuelve sola, cada 2,2 s). Caminando no pasa nada. Al Pepo le apunta primero. Si la empujan, también.
1. **La chancla**: le falta una (se la tiró a un gato); está a 45–90 m y brilla. Recogerla y devolvérsela (si alguien la tomó a mano, igual vale). Premio: café y vida.
2. **¿Y el Pepo?**: el interrogatorio (minijuego de preguntas: "¿Tomaron?" "Nada. Una bebida") o que llegue el Pepo, si viene en el grupo: chanclazo, reto y alivio. Perder el interrogatorio es otro chanclazo y otra vez.
3. **El pan**: marraquetas del Panadero de las Cinco (ficha nueva `panadero`, inventado, a 90–160 m): una luca, o ayudarle con el saco 3 s y te regala. Llegan calientitas si se entregan antes de 75 s (mejor premio); frías igual sirven. Si no hay cupo para el panadero, la Vieja "tenía pan en la bata".
4. **Shhh**: pone la mesa (`Mesa`) y pide 20 s sin correr, gritar, pelear ni usar el poder a 30 m. Cada ruido prende la luz de un vecino y la cuenta parte de cero; al cuarto se rinde ("ya despertaron a todos"). Después, desayuno para los que estén cerca: vida, una parada, café y pan con queso en la mesa.
5. **¿Se quedan?**: el que tenga sueño se queda en su sillón: final **Desayuno con reto** (`Donde = "desayuno"`, bueno, recuerdo *La chancla de la Vieja*). Al Pepo se lo lleva a su casa (amanece en la suya) y se va con él: a los demás les quedan 8 s para quedarse. Si no, ella se va a acostar a los 75 s.
- Guiños: "Tala, córrete." "No." si Tala se le pone al lado; Maluk la saluda de colega.

## ¿Y la hielera? (`QuestCobs`, id `cobs`)
Los del COBS (fichas `del_cobs` y `funado_cobs`, inventados, rivales de broma). Tres de la patota, cerca de alguien; no sale si el encuentro del COBS anda a menos de 150 m ni si ya anda el Funado.
1. **El scrum de entrada**: scrum (minijuego `scrum`; más fuerte con gente al lado, con Prato y con Pablo) o fondo blanco (`fondo_blanco`, sube 12 de curadera). Ganar o empatar alcanza; perder es un tackle con cariño y otra vez.
2. **¿Y el ocho?**: el Funado se llevó la hielera ("la capitana", la utilería `Congelador`) a 80–140 m. Tres maneras: escucharle su versión (E 10 s: suelta la hielera, da vendas y viene a pedir disculpas), alumbrarlo con la linterna (cree que lo graban y arranca) o empujarlo dos veces (al primero contesta con un tackle).
3. **La capitana**: se carga con las manos ocupadas (E de nuevo la deja en el suelo) hasta el asado de la patota, en otra cuadra. Sola pesa: 60% de rapidez si nadie va a menos de 3,4 m. Si al que la lleva lo botan, queda en el suelo. Premio: chela, vida y una parada.
4. **El grito**: nadie se lo sabe entero; el capitán lo dice una vez y hay que repetirlo (minijuego de preguntas con memoria). Si al Funado lo escucharon y vino, le hacen un pasillo: perdonado (por esta noche).
5. **La escolta**: la patota te acompaña 50 s (70 con Prato en el grupo) y bota a la enemiga que se te acerque (las jefas no).

## Todo esto es de mi viejo (`QuestMonje`, id `monje`)
El Monje (ficha `el_monje`, inventado): su viejo es dueño de todo Chile y él anda con plata; hoy quiere vivir como gente normal y paga todo. Sale cerca de alguien y no si ya hay otro monje a 60 m.
1. **¿Cachai quién es mi viejo?**: caminar a su lado 22 s mientras declara cada local de su viejo (te frena un poco). Con Tala al lado se quedan hablando los dos y se acaba al tiro. Premio: 2 lucas (y una a cada uno de los que estaban cerca).
2. **El descuento**: lo acompañas al local de comida más cercano (25–240 m, lejos de la disco): "a la cuenta de mi viejo". 30% es verdad (gratis para todos); si no, el cajero le cobra el doble y paga él. Comida para el que pidió y hasta tres más.
3. **Llamar al viejo**: prestarle el celular (−15 de batería). "No era mi viejo, era la secretaria": 3 lucas y un WhatsApp. Si nadie le presta en 50 s, sigue sin premio.
4. **Los otros dos**: su viejo tiene tres hijos iguales; los otros dos andan a 60–130 m tasando cosas. Avisarles y vienen por la calle; con los tres juntos, foto (poder y pila). Si no hay cupo, "están en el campo con el viejo".
5. **El chofer del viejo**: acompañarlo a una esquina a 50–100 m; llega el auto del viejo, el Monje paga **lo que cuesta un Uber** (`ModuloUber.Tarifa`) al que lo acompañó y se va.
- Si le pegas al Monje suelta 5 lucas y se va llamando a su viejo: la quest queda *perdida* (se avisa al empezar). A los hermanos se les caen 2 lucas y se arrancan. Pegarles a los tres cuenta para el final especial *El viejo se va a enterar*.
