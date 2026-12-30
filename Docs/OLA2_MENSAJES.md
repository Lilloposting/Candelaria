# Ola 2: lo que se dicen la sala y la vista

Completa los mensajes de `CONTRATO.md`. Lo escribe la vista (`Vista/Ola2`); la sala puede cambiarlo, pero avisando aqui. Un **quien** es un slot (0..7) o, si es un amigo de la maquina, `100 + id del monito`.

## Salida (Fase.Intro)
- Cliente: `saltar` (A = 1). Cuando apretaron todos los jugadores, la sala corta la intro.
- Sala: evento `Efecto` Txt = `salida|apretaron|total`. Lo hace `ModuloSalida`, que ademas deja `Monito.Extra` = curadera desde el primer cuadro para que cada uno se tambalee lo suyo.

## Plan y puntos
- Cliente: `votar` (Txt = `lugar:<id>` o `casa:<apodo>`, vacio = cada uno a la suya). `punto` (Txt = `texto|x|z`; vacio lo borra). `responder` (A = quien puso el punto, N = 1 voy / 0 paso).
- Sala: `Votos` Txt = `quien=voto;quien=voto`, N = segundos que quedan (0 = se cerro). **El primero de la lista es lo que va ganando** (al cerrar, lo que gano): la pantalla no vuelve a contar. `-1=destino` es el plan vigente, que vale por los jugadores que no han votado. `Punto` A = quien (-1 = el plan), B = 1 puesto (Txt = texto o `lugar:<id>` / `casa:<apodo>`, N = segundos), 0 borrado, 2 "voy", 3 "paso" (en 2 y 3, N = quien responde).

## Casino (todo en dolares)
- Cliente: `casino` Txt = juego, A = apuesta, N = jugada. `avion`: A > 0 despega, A = 0 y N = 1 se retira. `ruleta`: N = 0..36 un numero, 100 rojo, 101 negro, 102 par, 103 impar. `tragamonedas`: solo apuesta. `prestar`: A = dolares, N = a quien. `retirar`: A = dolares (siempre dice que no). `saldo`: pide el saldo.
- Sala, solo al jugador: `Telefono` Txt = `casino|juego|dato`, **A = dolares que le quedan**, N = lo que gano (0 si perdio).
  - `casino|avion|sube` · `casino|avion|cobro:2.35` · `casino|avion|cayo:1.87`. El multiplicador sube igual en los dos lados: `e^(0.13 t)`; la sala sabe cuando se cae.
  - `casino|ruleta|17` · `casino|tragamonedas|completo,chela,mayonesa` (completo, chela, piscola, mayonesa, aceite, corona) · `casino|saldo|` · `casino|aviso|texto`.

## Llamar
- Cliente: `llamar` (A = quien). Sala: `Telefono` Txt = `llamada|Nombre|estado`, A = quien, estado = `suena`, `desperto`, `contesta`, `no_contesta`, `sin_celular`, `sin_bateria` (el otro), `ocupado` (muy seguido), `no_puedes` (sin celular o sin bateria tu), `entra` (a mi me estan llamando). Siempre llega una respuesta.

## Instagram y Tinder
- Cliente: `like` y `swipe` (A = 1 si / 0 no, Txt = id de la mina). `contestar` (A = opcion 0..2, Txt = `app|id`).
- Sala: `Telefono` Txt = `instagram|Nombre|texto|respuesta A/respuesta B/respuesta C` (igual con `tinder`). Sin el cuarto pedazo no espera respuesta. Si invita, Pos = su casa y N = 1.

---

# Agregado por la sala (`Nucleo/Sim/Ola2`)
Lo de arriba vale tal cual. Esto es lo que faltaba:

- **Votos**: un voto vacio (`2=`) es "cada uno a la suya". `votar` sin votacion abierta la abre (pide celular y 40 s desde la anterior). `Votos` llega cada segundo y cuando alguien cambia.
- **Punto**: N = 0 en el plan (no vence); 90 s en los de cada uno. **B = 4 sugerencia**, solo para uno: Txt = `lugar:<id>` o `casa:<apodo>`, N = segundos que se puede aceptar. Aceptarla es mandar `punto` con Txt = `|x|z` (texto vacio): la sala le pone el nombre de lo que haya a 30 m.
- **Punto, marcas del juego**: A entre 8 y 99 no es una persona: se muestra Txt tal cual y nadie contesta. Aqui se usan 80 (un dato: lucas botadas, solo para uno) y 81 (donde entregar el encargo, para todos). `ModuloParadas` usa 91 a 94.
- **Punto B = 5**: hay un destino que no esta en el mapa. A = -1, Txt = `lugar:after`, Pos = donde. Llega cuando se sabe y a cada uno que entra despues.
- **Casino**: toda apuesta tiene respuesta. `casino|aviso|...` = no se jugo. Bajarse sin avion devuelve `casino|saldo|`. Si se acaba la noche de la persona en pleno vuelo llega `casino|avion|cayo:x`.
- **Casino**: `ruleta` tambien recibe 104 (1 al 18), 105 (19 al 36) y 110, 111, 112 (docenas); la rueda tiene un solo cero. `avion` A = apuesta y N mayor que 1 = se retira solo en ese multiplicador. Al cobrar o caer, N = lo que recibio de vuelta (0 si perdio). `pedir` le pide dolares a Pablo. Apuesta de US$ 10 a US$ 50.000, una cada 1,5 s. `retirar` funciona una vez si llega al millon (easter egg).
- **Instagram y Tinder**: N = segundos para contestar cuando viene el cuarto pedazo. Cuando la invitacion vence o ya no corre, llega otro `Telefono` de la misma con **N = -1**: borrar la marca del mapa.
- **telefono** (Txt = app abierta; vacio al cerrar): la app abierta gasta mas bateria.
- **Despertar**: `despertar` Txt = `himno`, `line`, `alarmas`, `arrobar`, `ian` o `quorum`, A = quien esta dormido (-1 = el mas cercano). Parte esa manera o se suma a la que ya partio; en `arrobar` cada mensaje es una arroba. `posponer`: el dormido aplaza las ocho alarmas, una vez. Tambien sirven por chat: "@Prato", "Ian ha despertado", "todo estaba planeado", "lethal alert".
  - Sala: `Efecto` Txt = `despertar:<manera>`, A = monito dormido, N = avance de 0 a 1 (−1 = no resulto, 2 = desperto).
- **Efecto** nuevos: `riega` (rociada del Regador: A = npc, N = largo del cono) · `viento` (Pos = direccion como vector, N = segundos) · `temblor` (N = segundos) · `lance:<id>` (N = 1 partio, 0 termino, Pos = donde) · `barrio` (N = 1 se prendio todo, 0 se apago, 2 parpadea; A = segundos; Pos = centro, 80 m) · `polera:<cual>` (A = monito: bulla, colo, seleccion, arquero, nino, firmada) · `regla:<cual>` (A = quien la puso, N = segundos, Pos = centro, 15 m) · `disfraz:abdo` y `disfraz:nadie` (A = monito, N = segundos: verlo como Abdo / sin nombre) · `antorcha` (A = monito, N = segundos).
- **Objetos de los lances**: `Objeto` tipo `Paquete` con Item = `naipe`, `tubos`, `pelota_golf`, `banderin`, `qr`, `fuegos`, `tiza`, `cono_piscoleando`; tipo `Vela` con Item = `fogon`, `auto_matri`, `puerta_mina`; `Charco` con Item = `regador` o `llanto`. La limosina es un `Auto` `Transito` con Extra 1 (espera) o 2 (lleva gente). El Regador hablando: `Npc.Extra` = 1 y marca `Hablando`.
- **Favores**: `Efecto` Txt = `antojo:<clave>`, A = npc, N = segundos que vale el globo (0 = ya no quiere), B = avance 0..100 si alguien lo esta cumpliendo. Se repite cada 2,5 s mientras haya un jugador a 65 m. Clave = id de item (`cafe`, `hielo`, `papas`, `agua`, `cargador`, `donuts`, `pano`, `petardo`, `helado`, `completo`, `chela`, `chancla`), `lucas`, o un gesto: `firma`, `musica`, `dicho`, `escucha`, `hora`, `silla`, `bateria`, `gracias`, `pintura`, `foto`, `encargo`, `baston`.
- **Favor cumplido**: `Efecto` Txt = `favor:<npc>|<premios>`, A = monito que cobra, B = npc. Premios separados por `+`: `item:id`, `item:id*2`, `lucas:3`, `vida:30`, `sueno:20`, `poder`, `pila`, `pacos`, `dato`, `atajo`, `escolta`, `angel`, `cura`. Se leen con `TextosFavores.Premios`.
- **Avisos internos** nuevos: `favor` (quien, txt = npc). Escucha `durmio` (para despertar al que le deben una) y `after_en` (txt = indice de casa).
- **Objetos** nuevos: `Item` = `chancla` (la que perdio la Vieja del Pepo) y `encargo:<npc>`; `Vela` con Item = `puerta_pocha`.
- **Sonido** nuevos: `trombon`, `viento`, `temblor`, `fuegos`, `tarareo`, `regadera`, `pelotazo`.

---

# Cómo se enchufa la vista (`Vista/Ola2`)
- **Sala**: agregar `ModuloSalida` (sin orden especial). **Vista**, en `Arranque.Sistemas()`: `SistemaSalida` antes de `SistemaMonitos`; `SistemaPlan` y `SistemaCelularExtra` después de `SistemaUI`; `EnchufesOla2` al final. En `Enchufes.cs` se borra el `#if` cuando ya estén unidas la interfaz, los monitos y el ambiente: ese archivo hace todas las conexiones.
- **Cámara**: `SistemaCamara` no mueve nada mientras `SistemaSalida.Yo.Activa` (deja la cámara y el fov como la salida los puso; al terminar corta a la de juego).
- **Sin el archivo de enchufes** cada pieza anda sola: panel propio, caras simples y sin guardia ni Wajeado. Los puntos de enganche son `SistemaSalida.RaizDe`, `.CrearMuneco`, `.Repartir`, `.Gesto`; `SistemaPlan.Tecla`, `.Callado`, `.Ocupa`, `.Puntos`; `SistemaCelularExtra.Apps`, `.Avisos`, `.CerrarCelular`; `Kit.CapaDe`, `Kit.CaraDe`, `Kit.Sonar`.
- **Interfaz**: ya estan hechos en `mod/ui` (`3c247c3`) los arreglos que se pedian aqui: ignora `casino` y `llamada`, parte el texto en 4 y las frases pasaron a la tecla C.
- **Orden completo en `Arranque.Sistemas()`**: camara, ciudad, `SistemaUI`, `SistemaSalida`, `SistemaDisfraz`, `SistemaMonitos`, ..., atmosfera, efectos, audio, `SistemaPlan`, `SistemaCelularExtra`, `SistemaFavores`, `SistemaEfectosOla2` y, al final de todo, `EnchufesOla2`.
- `SistemaEfectosOla2` dibuja las claves propias (`riega`, `viento`, `temblor`, `barrio`, `regla`, `antorcha`, `lance`, `polera`, `disfraz`, `despertar`). `SistemaEfectos` puede seguir recibiendolas: no las conoce y no hace nada. Enchufes: `SistemaEfectosOla2.Sacudir`, `.Lanzar`, `.Alumbrar`, `Kit.CabezaDe`, `Kit.ItemDe`.
- `SistemaDisfraz` cambia `EntidadVista.Modelo` por el de Abdo mientras dura "Todos son Abdo". `SistemaMonitos` arma cada cuerpo una sola vez, asi que por un cuadro le muestra la entidad como objeto para que lo arme de nuevo. Por eso va justo antes de los monitos y `SistemaEfectosOla2` despues.
- **Mirarlo sin Unity**: `Herramientas/ola2/Simulador` + `mirar.js` corren este mismo C# y sacan fotos de las pantallas; `Herramientas/ola2/VerSalida` revisa la coreografía con 60 grupos y la dibuja en three.js con los monitos y la ciudad de verdad.
- **De punta a punta**: la escena `punta` del simulador corre la sala de verdad (los seis modulos) contra la pantalla de verdad y revisa plan, casino, alarmas, favores, Regador y los 16 lances. `revoltijo` manda cualquier cosa al azar. `VerSalida ... regador` + `fotos.js` con `{"t":0.5,"largo":2.5}` muestra la rociada con los monitos.
- **Estilos**: se editan en `Herramientas/ola2/Ola2.uss` y se pasan al juego con `hacer_estilos.py`.
