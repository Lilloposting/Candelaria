# De las reglas viejas a las nuevas (30-12)

> **Hecho en `mod/integracion`:** puntos 1 a 10, 12 a 17 y 19 (menos los despertares que son de Ola 2). Quedan: Instagram, Tinder y casino (11 y 20, Ola 2), y unir encuentros, hub y paradas (18). En la rama `juego` ya están además los mini poderes y toda la vista.

El dueño cambió el corazón del juego cuando los módulos ya estaban en camino. La base (`Sala`, `Entidades`, `Reglas`, `Cosas`, `Contrato`, `IMundo`) ya trae lo nuevo. **Quien une módulos aplica esta lista**; `DISENO.md` y `FINALES.md` mandan.

1. **No hay un destino común.** Cada uno tiene su casa (`Mundo.BuscarCasa(m.Ficha.Id)`) y puede dormir en cualquiera. `Run.CasaDestino` queda en −1; lo que lo use pasa a "la casa de cada uno" (director: usar la dirección promedio del grupo).
2. **Plata personal.** `S.Gastar` ya no existe: `S.Pagar(m, lucas)`, `S.DarPlata(m, lucas)`, `m.Plata`. Todos parten con 0. `Run.Vaca` es solo la suma del grupo. Tiene que haber 10 a 16 lucas sueltas repartidas por run (Objeto Item "lucas"), siempre alguna a menos de 60 m de la ruta; un monje golpeado suelta 5.
3. **Bolsillos y manos.** `Reglas.Casillas = 4`: 0 y 1 bolsillos, 2 mano izquierda, 3 mano derecha. `Items[]` guarda "tipo:dueño" para celular, billetera y llaves (`Cosas`). Usar `S.Dar`, `S.Recoger`, `S.AlSuelo`, `S.Soltarse`, `S.Sacar`, `S.Guardar`. Un item usado tiene que estar en una mano. Lo caído de alguien puede llevárselo un NPC después de 60 s.
4. **Todos parten con sus llaves.** Ya no se pierden solas al inicio. Abre una casa quien lleve `llaves:<apodo>` (3 aciertos) o se fuerza (5 aciertos), o se trepa el muro. Reja abierta 25 s.
5. **Dormir = terminar.** En una casa: `S.Llegar(m, "casa:<apodo>")` si `S.PuedeDormir(m)`; si no, aviso "todavía no tienes sueño". Otros: `"mina"`, `"after"`, `"vieja"`, `"lugar:<id>"`. `S.Preso(m)`. Noqueado y dormido en la calle los resuelve la base (`AlTerminar`, `Monito.Donde`).
6. **Sueño** (`m.Sueno`): café, monster, bajón, río, gritos y golpes llaman a `S.Despabilar`. Banca: sentarse recupera, pero da sueño; dormirse ahí es final `banca`. Solo la banquita de Abdo puede hacer *skip cutscene* (despertar en otra parte y seguir).
7. **Fantasmas.** La base crea el fantasma del jugador (`Marca.Fantasma`, `Jugador = slot`) y deja su cuerpo durmiendo donde cayó. El módulo reja solo lo hace volar (por TODO el mapa, sin correa), hablar y asustar. No llamar a `TomarNpc` al morir; solo al entrar tarde. ¡Falta 1! usa `S.Revivir(cuerpo, ...)`.
8. **A caballito.** `S.SePuedeCargar`, `S.Cargar`, `S.Cargadores`, `S.Soltar`, `S.Reubicar`: ya está en la base con sus avisos en pantalla. Quitar cualquier otro sistema de cargar. Los amigos de la máquina ayudan como segundo cargador.
9. **Robar** en tiendas y **preso** (mensaje `tienda` con Txt = "robar:<item>"). Pacos que pillan con mota: `S.Preso`.
10. **Uber**: 5 lucas, celular y billetera; probabilidades nuevas; casas `Lejos` y `Afuera`; `Mundo.SoloAuto` bloquea a pata.
11. **Celular**: apps Instagram y Tinder (mensajes `like` y `swipe`, A = 1 sí / 0 no) e invitación de una mina con marca en el mapa.
12. **Vieja en bata**: sofá (final `vieja`).
13. **Fin de la run**: `S.Termino` queda en null (usa `NadieEnLaCalle`). El módulo reja conserva premios y titular.
14. **Copete**: usar `Copete.*` y `S.Tomar`; no duplicar bonificaciones.
15. **Red**: versión de protocolo nueva. Viajan `Sueno`, `Plata`, `Paradas`, 4 casillas, `Donde` y `Recuerdo` por jugador, y el fantasma como entidad normal con su marca.
16. **IA de los amigos**: siguen al grupo; si van solos, hacen 2 o 3 paradas, juntan lucas y se van a su casa (o donde el amigo más cercano si la suya queda lejos y no hay Uber). Despiertan y cargan a otros.
17. **Metas de la simulación** (solo máquina): mediana 8 a 12 min; finales buenos 45% a 65%, regulares 5% a 15%, malos el resto; cada tipo de final aparece; casas lejos por Uber entre 5% y 15%.
18. Encuentros, mini poderes y hub se unen después; dejar los ganchos (`AlAviso`, `Parada`) funcionando.
19. **Quieto da sueño** y **despertar**: ya están en la base (`Monito.Quieto`, `S.Espabilar(m, quien, como, vida)`, dos por noche). Los módulos que despiertan (chela, beso de la vieja en bata, piscola con hielo, completo, gritos, sirena, quiltro, canal) llaman a `S.Espabilar`.
20. **Plan, votos, puntos en el mapa, casino, llamar por celular y más eventos**: los hace el módulo `Ola2` (rama `mod/ola2`); se une después.
21. **La Vieja del Pepo y la Tía Pocha.** `vieja_en_bata` se llama en pantalla **La Vieja del Pepo**: solo chanclazos, retos y desayuno en su esquina (al Pepo le pega más; si llega dormido, abre la reja). El **beso que despierta, el sofá y la sífilis** pasan a `tia_pocha`, personaje inventado, con su propia puerta en otra parte del mapa. El id del final sigue siendo `vieja`. Cambiar en `ModuloDespertar`, `ModuloLugares.Descanso`, `Finales`, textos y vista.
