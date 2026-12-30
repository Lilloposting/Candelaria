# Ola 2: lo que se dicen la sala y la vista

Completa los mensajes de `CONTRATO.md`. Lo escribe la vista (`Vista/Ola2`); la sala puede cambiarlo, pero avisando aqui. Un **quien** es un slot (0..7) o, si es un amigo de la maquina, `100 + id del monito`.

## Salida (Fase.Intro)
- Cliente: `saltar` (A = 1). Cuando apretaron todos los jugadores, la sala corta la intro.
- Sala: evento `Cine` Txt = `salida|apretaron|total`. Lo hace `ModuloSalida`, que ademas deja `Monito.Extra` = curadera desde el primer cuadro para que cada uno se tambalee lo suyo.

## Plan y puntos
- Cliente: `votar` (Txt = `lugar:<id>` o `casa:<apodo>`, vacio = cada uno a la suya). `punto` (Txt = `texto|x|z`; vacio lo borra). `responder` (A = quien puso el punto, N = 1 voy / 0 paso).
- Sala: `Votos` Txt = `quien=voto;quien=voto`, N = segundos que quedan (0 = se cerro). `Punto` A = quien (-1 = el plan), B = 1 puesto (Txt = texto o `lugar:<id>` / `casa:<apodo>`, N = segundos), 0 borrado, 2 "voy", 3 "paso" (en 2 y 3, N = quien responde).

## Casino (todo en dolares)
- Cliente: `casino` Txt = juego, A = apuesta, N = jugada. `avion`: A > 0 despega, A = 0 y N = 1 se retira. `ruleta`: N = 0..36 un numero, 100 rojo, 101 negro, 102 par, 103 impar. `tragamonedas`: solo apuesta. `prestar`: A = dolares, N = a quien. `retirar`: A = dolares (siempre dice que no). `saldo`: pide el saldo.
- Sala, solo al jugador: `Telefono` Txt = `casino|juego|dato`, **A = dolares que le quedan**, N = lo que gano (0 si perdio).
  - `casino|avion|sube` · `casino|avion|cobro:2.35` · `casino|avion|cayo:1.87`. El multiplicador sube igual en los dos lados: `e^(0.13 t)`; la sala sabe cuando se cae.
  - `casino|ruleta|17` · `casino|tragamonedas|completo,chela,mayonesa` (completo, chela, piscola, mayonesa, aceite, corona) · `casino|saldo|` · `casino|aviso|texto`.

## Llamar
- Cliente: `llamar` (A = quien). Sala: `Telefono` Txt = `llamada|Nombre|estado`, A = quien, estado = `suena`, `desperto`, `contesta`, `no_contesta`, `sin_celular`, `sin_bateria`, `entra` (a mi me estan llamando).

## Instagram y Tinder
- Cliente: `like` y `swipe` (A = 1 si / 0 no, Txt = id de la mina). `contestar` (A = opcion 0..2, Txt = `app|id`).
- Sala: `Telefono` Txt = `instagram|Nombre|texto|respuesta A/respuesta B/respuesta C` (igual con `tinder`). Sin el cuarto pedazo no espera respuesta. Si invita, Pos = su casa y N = 1.
