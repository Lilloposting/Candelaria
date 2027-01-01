---
id: del_cobs
nombre: "Los del COBS"
apodos:
  - "La Patota del Tercer Tiempo"
  - "Los Pilares"
tipo: npc
clase: ambiente
titulo: "tercer tiempo desde las cuatro de la tarde"
donde:
  - "CDA (Alumni)"
  - "Copec Trapenses"
  - "Copec Av. La Dehesa"
  - "Av. José Alcalde Délano"
hora: "desde el minuto 1"
color_pelaje: "#B5533C"
color_secundario: "#F0E6D2"
accesorio: "poleras de rugby embarradas, una pelota abollada y una hielera que cargan entre dos"
voz_tono: 0.76
vida: 130
velocidad: 5.6
vision: 18
dano: 10
efecto: "si les ganas te escoltan; si les caes mal te taclean entre todos"
efecto_duracion: 45
probabilidad: 0.6
da:
  - "escolta: 45 s con la patota alrededor, y bota a la primera enemiga que se acerque"
  - "chela: una de la hielera si aguantas el fondo blanco"
  - "respeto: cada integrante te saluda con la misma palmada, muy fuerte"
quita:
  - "vida: 10 por tackle"
  - "ritmo: te levantan en un line y quedas mirando para el otro lado"
como_se_vence: "ganarles el scrum entre dos, aguantar el fondo blanco o preguntarles por el partido y arrancar mientras lo cuentan"
frases:
  - "¿Tú de qué juegas? No importa, al scrum"
  - "Perdimos por cuarenta, pero ganamos el tercer tiempo"
  - "¡Fondo blanco o tackle, elige!"
  - "El árbitro era del CDA, siempre es del CDA"
  - "¿Alguien ha visto al ocho?"
  - "Cuidado con la hielera, es la capitana"
  - "Yo me duché. Él no."
  - "¡Line, line, levántenlo!"
  - "Eso no fue knock on y lo voy a discutir hasta que amanezca"
  - "¿Este es del CDA? Cara de CDA tiene"
  - "Uno, dos, tres... ¿cuál era el grito?"
  - "Sipo, si estamos entrenando"
frases_ataque:
  - "¡Agáchense, toquen, YA!"
  - "¡Ese! ¡El de la cara de backs!"
  - "¡Tackle con cariño!"
  - "¡Maul hasta la rotonda!"
frases_derrota:
  - "Buen partido, wn. Buen partido."
  - "Nos ganaron. Hagámosle un pasillo."
  - "Revancha el sábado. Lleva hielo."
---
# Los del COBS — tercer tiempo desde las cuatro de la tarde

## Quién es
Entre tres y cinco rugbistas que terminaron de jugar ayer y todavía no se enteran. Van en patota, cantan un grito que ninguno se sabe completo y resuelven todo con un scrum: quién paga, quién pasa y quién carga la hielera.
Son los rivales de toda la vida del CDA. Rivales de camarín: se pegan ochenta minutos y después se abrazan ciento veinte.

## Cómo se ve
Monitos anchos y embarrados, todos del mismo color porque el barro empareja. Uno lleva vincha, otro va con una sola zapatilla y el más chico carga la pelota como si fuera una guagua. Se mueven en bloque, hombro con hombro, y para doblar una esquina necesitan ponerse de acuerdo.

## Qué hace
1. **Caminan en patota** (inicial): 3 a 5 monitos en fila por la vereda, a 2,5 m/s, cantando. Se oyen a 30 m.
2. **Te cachan (18 m)**: se callan todos al mismo tiempo, te miran y uno grita "¿tú de qué juegas?". Tienes 6 s para elegir.
3. **Scrum**: empujar al ritmo contra ellos. Si entras con un amigo, vale el doble. Ganar da la escolta; perder te manda rodando 4 m.
4. **Fondo blanco**: tomarse el vaso sin pasarse de la raya. Si te sale, chela y risas, pero sube 12 de curadera.
5. **Escolta**: caminan alrededor tuyo 45 s. La primera enemiga que se acerca a 4 m sale botada; después la patota se siente realizada y se va.
6. **Les caes mal**: si los empujas, les botas la hielera o arrancas en la mitad del scrum, te persiguen 12 s a 5,6 m/s y el más rápido te taclea.
7. **Se aburren**: a los 90 s uno dice "¿y la hielera?", se dan vuelta y vuelven a buscarla.

**Números para programar**
- `efecto_id: escolta_cobs` · `patota_min: 3` · `patota_max: 5` · `escolta: 45` · `minijuegos: scrum, fondo_blanco` · `castigo_vida: 10` · `aturde: 1.4` · `curadera_vaso: 12`
- Si `funado_cobs` anda a menos de 15 m, la patota se cruza a la vereda del frente y hace como que no lo conoce.

## Cómo zafar
- Pregúntales por el partido. Lo cuentan los cinco a la vez y ninguno te está mirando.
- Entra al scrum acompañado: de a uno es paliza, de a dos es fiesta.
- Son malos para doblar. Métete por un callejón y se quedan atascados en la esquina.

## Qué te da o te quita
La mejor escolta del pueblo, o el peor abrazo de tu vida. Depende de seis segundos y de si pisaste la hielera.

## Guiños
- El CDA es la cancha del grupo, y todo CDA necesita un rival al frente.
- Con Prato en el equipo parten desafiando: le ven los hombros y se emocionan. El scrum sale más difícil, pero la escolta dura 60 s.
- Son todos inventados y no representan a nadie del club.
- **Quest** *¿Y la hielera?* (`QuestCobs`, Docs/QUESTS.md): perdieron la hielera, la capitana; se la llevó el ocho. Scrum o fondo blanco de entrada, recuperarla del Funado, cargarla entre dos hasta el asado, aprenderse el grito (nadie se lo sabe) y la escolta.
