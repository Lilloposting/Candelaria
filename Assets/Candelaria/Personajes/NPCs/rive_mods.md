---
id: rive_mods
nombre: "Rive Mods"
apodos:
  - "El Modz"
  - "El Mods"
  - "Rivemodz"
tipo: npc
clase: tienda
titulo: "full vanilla, compa, garantizado"
donde:
  - "McDonald's La Dehesa"
  - "Portal La Dehesa"
  - "Copec Trapenses"
  - "Shell Los Trapenses"
  - "Callejón de Candelaria"
hora: "desde el minuto 1"
color_pelaje: "#2B2140"
color_secundario: "#00E5A8"
accesorio: "polerón con capucha, notebook con ventilador ruidoso y migas de donut en la guata"
voz_tono: 0.88
vida: 90
velocidad: 14
vision: 12
dano: 6
efecto: "te instala un mod: hace algo buenísimo o sale malo, y no hay reembolso"
efecto_duracion: 15
probabilidad: 0.95
da:
  - "ojitos: ver enemigas a través de paredes, 45 m por 12 s"
  - "pata_de_fibra: velocidad por 1.5 durante 8 s"
  - "manito_derecha: 3 lanzamientos con puntería automática"
  - "reja_de_mentira: atravesar muros por 3 s"
  - "cachitos: disfraz de rena chica por 15 s"
  - "ram_europea: tu poder se recarga altiro"
  - "late_compa: un amigo muerto vuelve a la partida"
  - "full_vanilla: no hace nada (casi siempre)"
  - "all_the_mods: tres al mismo tiempo"
  - "donut: vida +10"
quita:
  - "lucas: entre 1 y 20 por mod"
  - "suerte: cada mod tiene su probabilidad de salir malo"
  - "compras: 120 s baneado si te pilla con las donuts"
como_se_vence: "no se le gana, se le regatea; para las donuts, uno lo distrae por el maletero y otro abre la puerta del copiloto"
frases:
  - "Epa, compa. Baja la voz y sube la plata."
  - "Tengo mods. Full vanilla, eso sí."
  - "Noventa y nueve por ciento... ya casi..."
  - "No es un bug, es una función"
  - "Key europea, no necesitas VPN"
  - "La garantía vence cuando arranco"
  - "¿Donut? ¿Qué donut? No hay donuts."
  - "Esa caja ya estaba abierta cuando llegué"
  - "Es fake, pero fake del bueno"
  - "¿Cómo sabía que venías? Lo saqué de un simulador"
  - "Yo no vendo, yo comparto con costo"
  - "Está en beta. Tú también estás en beta."
  - "Eso es rive slang, si no lo cachas no es para ti"
  - "Te lo parcho, te lo buffeo, te lo dejo sano"
frases_ataque:
  - "¡La caja NO, compa!"
  - "Baneado. Quedaste baneado."
  - "¡Se me cae el server, me voy!"
  - "Te mandé un parche. Suerte."
  - "¿Reembolso? Reinicia y me cuentas"
frases_derrota:
  - "Ya, una donut. UNA."
  - "No prende... ¿me empujai?"
  - "Sí o sí fue otro mods"
  - "Me hackearon el maletero"
---
# Rive Mods — full vanilla, compa, garantizado

## Quién es
Vende mods y trucos para la vida real desde un auto estacionado en lo oscuro. ¿Quieres correr más? Tiene. ¿Atravesar un muro? Tiene. ¿Funcionan? Eso ya es otra conversación, y él ya prendió el motor.
Habla rive slang: un idioma propio que nadie le pidió. Cuando algo raro pasa en la noche, el grupo entero llega a la misma conclusión: sí o sí fue el mods.
Da miedo el auto: luces apagadas, bajo retumbando, vidrios negros. Baja el vidrio cuatro centímetros y sale olor a azúcar.
Es una caricatura, de los pies al notebook.

## Cómo se ve
**Él**: monito morado oscuro, guatoncito, polerón con capucha verde agua, ojeras de pantalla y azúcar flor en los bigotes. Las manos no paran nunca de tipear, aunque no tenga teclado.
**El auto**: sedán negro bajito, neón verde agua por abajo, un foco delantero más amarillo que el otro, alerón de otra marca de auto. Maletero abierto con un notebook, un nudo de cables, veinte pendrives sin etiqueta y un ventilador que suena como avión. En el asiento del copiloto, con el cinturón puesto, **una caja de 12 donuts**.
**De lejos**: el bajo se escucha a 35 m. El neón se ve a 50 m. Si te vienen persiguiendo, te hace cambio de luces.

## Qué hace
1. **Estacionado** (inicial): parte en el McDonald's La Dehesa, en la mesa del fondo o en el estacionamiento. Cada 150 s se cambia a otro de sus lugares, sin repetir.
2. **Contacto**: jugador a menos de 12 m. Dos cambios de luces y baja el vidrio 4 cm. Hay que tocar el vidrio (interactuar) y se abre el maletero.
3. **Catálogo**: muestra **3 mods al azar** de la lista, más el Full Vanilla, que está siempre. Salen con el nombre en rive slang y sin explicación. Con 4 o más de labia, o si alguien del grupo ya compró ese mod, aparece la traducción.
4. **Instala**: 3 s de barra de carga. Se queda pegada en 99% entre 1 y 4 s más. Hay que quedarse a menos de 3 m del maletero o se pierde la plata.
5. **Sale el dado**: bueno o malo (tabla). El mod se guarda y se usa cuando quieras; recién ahí te enteras de si era bueno.
6. **Desconfiado**: si hay pacos a menos de 30 m, una jefa a menos de 25 m o más de 4 monitos alrededor, cierra el maletero y dice que está esperando a un primo. Si insistes, vende "apurado": +10 puntos de que salga malo.
7. **Arranca**: 2.5 s de motor tosiendo (ruido de 30 m) y sale a 14 m/s al próximo lugar.
   - **Colgarse del maletero**: hasta 2 jugadores que lo estén tocando cuando parte se van con él. 30% de caerse en la primera curva (10 de daño).
   - **No prende** (20%): se baja a mirarlo con cara de ofendido. Si un jugador lo empuja 4 s, regala un mod de los de 7 lucas o menos.
8. **Se aburre**: a los 90 s sin clientes se come una donut y toca la bocina (ruido de 25 m). Quedan 11.

### Catálogo
| Rive slang | id | Precio | Si sale bueno | Falla base | Si sale malo |
|---|---|---|---|---|---|
| "Full vanilla" | full_vanilla | 1 luca | nada. 10% de las veces: tres mods buenos a la vez | 0% | nada también |
| "Manito derecha" | manito_derecha | 4 lucas | tus próximos 3 lanzamientos se van solos a la enemiga más cercana, hasta 14 m | 20% | se van solos al amigo más cercano |
| "Ojitos" | ojitos | 5 lucas | ves a todas las enemigas a través de paredes, 45 m, 12 s | 25% | ellas te ven a ti: marcado 45 m, 8 s |
| "Pata de fibra" | pata_de_fibra | 7 lucas | velocidad por 1.5 durante 8 s (corres a 9.6 m/s) | 30% | controles al revés 6 s |
| "Cachitos" | cachitos | 8 lucas | disfraz de rena chica 15 s: las enemigas comunes te ignoran | 25% | la jefa te encuentra adorable y te sigue a ti 15 s |
| "Reja de mentira" | reja_de_mentira | 10 lucas | atraviesas muros y cercos de hasta 1 m durante 3 s | 25% | quedas pegado en el muro 5 s, patas para afuera |
| "RAM europea" | ram_europea | 12 lucas | tu poder se recarga altiro | 30% | pantalla pixelada 6 s y +20 s de recarga |
| "Late Compa" | late_compa | 15 lucas | un amigo muerto vuelve al lado tuyo a los 8 s, con 40 de vida. Una vez por partida | 35% | vuelve igual, pero 25 s convertido en quiltro. Puede ladrar |
| "All the mods" | all_the_mods | 20 lucas | tres mods al azar juntos | 50% | "el juego dejó de funcionar": congelado 5 s y después anda uno solo |

**La reja de la casa está parchada**: ningún mod la atraviesa ni la abre. "Eso ya no funciona desde la última actualización, compa."

### Cómo se calcula si sale malo
`falla = base − 0.03 × labia + 0.10 si pediste rebaja + 0.10 si vendió apurado`, con mínimo 0.05 y máximo 0.70. Full Vanilla no se calcula.
- **Pedir rebaja**: 2 lucas menos, 10 puntos más de falla. Una vez por compra.
- **Garantía extendida**: 2 lucas. Si sale malo, vuelves y hay 50% de que te lo cambie. El otro 50% te mira y dice "¿y tú quién eres?".
- **Todo mod que sale malo** avisa a todos con el mensaje "obviamente era fake" y suena a 18 m.

### La caja de donuts
12 donuts en el asiento del copiloto. Se necesitan dos: uno abre el catálogo y lo mantiene abierto; el otro va por el lado derecho y mantiene interactuar 3 s en la puerta.
- Mientras uno mira el catálogo, 25% de que Rive se dé vuelta igual. Si nadie lo distrae, 80%.
- **Resulta**: la caja es del grupo. Cada donut da +10 de vida y se come corriendo. El que la lleva va a 5.5 m/s máximo y deja migas: el quiltro lo huele desde 30 m.
- **Los pilla**: 6 de daño de portazo, baneados 120 s (los dos) y bocina pegada 15 s (ruido de 40 m).
- **Venganza**: haya resultado o no, a los 20 s te manda un "parche": 4 s de controles al revés. Una sola vez.

**Números para programar**
- `efecto_id: mod_instalado` · `cambia_lugar: 150` · `contacto: 12` · `instala: 3` · `pegado_99_min: 1` · `pegado_99_max: 4` · `rango_instala: 3`
- `oferta: 3` · `falla_min: 0.05` · `falla_max: 0.70` · `labia_baja_falla: 0.03` · `rebaja: 2` · `rebaja_falla: 0.10` · `apurado_falla: 0.10` · `garantia: 2` · `garantia_prob: 0.50`
- `arranca: 2.5` · `prob_no_prende: 0.20` · `empujar: 4` · `cupos_maletero: 2` · `prob_caerse: 0.30`
- `donuts: 12` · `donut_vida: 10` · `abrir_puerta: 3` · `pilla_distraido: 0.25` · `pilla_solo: 0.80` · `ban: 120`
- Un mod activo por jugador. Comprar otro reemplaza al guardado, sin devolución.
- Pasar por el control de los pacos con un mod prendido: 50% de "¿y eso?" y parte de 4 lucas.
- Pegarle al auto prende la alarma: 10 s, ruido de 40 m, y se va.

## Cómo zafar
- No compres con la jefa encima: apurado sale peor y el motor avisa a toda la cuadra.
- Si hay una sola persona con labia en el grupo, que compre ella. Con labia 5, el Ojitos falla 10 de cada 100.
- Prueba el mod lejos de la reja. Los controles al revés al lado de la Hartmann no perdonan.
- Si suena la alarma, usa el auto de carnada: la jefa va al ruido y tú vas a la casa.

## Qué te da o te quita
Te da lo más fuerte del juego, por plata y con susto. Te quita entre 1 y 20 lucas, la confianza y a veces el control de tus propias patas.

## Guiños
- El nombre viene de un conocido del grupo: pedirle permiso antes de publicarlo. La caja de donuts es puro relleno.
- "Rivemodz" lo escribió Beals en enero de 2023. Desde ahí es "el modz" o "el mods".
- "Porfavor no rive slang", Palacios, julio de 2026. Si Palacios está a menos de 8 m cuando Rive habla, el monito de Palacios contesta eso solo.
- "Risv o Rive, ni la organización lo sabía", Palacios, agosto de 2026. Si hay un Risv en la partida, una de cada cuatro veces el cartel del auto dice "Risv Mods" y a Risv le hacen 2 lucas de descuento sin subir la falla. Pablo ya había avisado: "risv, mini mods".
- "Sí o sí fue el mods", Pablo, diciembre de 2023. Cada vez que pasa algo raro en la partida (se cae el sistema del Pronto, el Uber los deja en cualquier parte, se corta la luz), 1 de cada 5 veces el juego lo anota en el chat.
- La RAM europea la ofreció Tuto en mayo de 2025: link para descargar RAM, key europea, no VPN needed, a 12.000. Mismo precio.
- "Late Compa" y "All the mods" vienen de los servidores del grupo: Abdo explicó en 2023 un mod que deja entrar amigos con la partida ya empezada, e Ian levantó uno con todos los mods.
- "¿Metiste otro mod full vanilla?", Beals a Ian, marzo de 2024. Kevin: "¿dónde está el patch note?". Al cambiar de lugar, Rive publica notas de parche falsas en el chat: "se agregó Prato, se eliminó a Herobrine".
- **Quest** *Sí o sí fue el mods* (`QuestMods`, Docs/QUESTS.md): el auto no prende, se le caen tres pendrives sin etiqueta, instala el parche *All the mods*, se va al "server" con dos colgados del maletero y publica el patch note. Al final regala la caja de donuts y deja dormir en el auto (final *Dormí en el auto del Mods*). Sale lejos del McDo para que no haya dos Rive.
