---
id: chofer_uber
nombre: "El Chofer del Uber"
apodos:
  - "El Tío del Uber"
  - "4,2 estrellas"
tipo: npc
clase: transporte
titulo: "la app dice que es aquí"
donde:
  - "Candelaria"
  - "Mall Sport"
  - "Metro Los Dominicos"
  - "Casa Costanera"
hora: "desde el minuto 1"
color_pelaje: "#8C8F98"
color_secundario: "#39D98A"
accesorio: "celular pegado al parabrisas con el mapa al revés y un pinito aromático"
voz_tono: 0.95
vida: 100
velocidad: 13
vision: 20
dano: 0
efecto: "te lleva rápido, casi nunca donde pediste, y no para de hablar puras weas"
efecto_duracion: 28
probabilidad: 0.9
da:
  - "viaje: hasta 4 personas a 13 m/s, sin que nadie los toque arriba del auto"
  - "agua: botellita que baja 25 de curadera (1 por viaje)"
quita:
  - "lucas de la vaca: 2 más 1 por cada 250 m, y el doble en noche de Uber caro"
  - "vida: 12 a cada uno si choca"
  - "paciencia: un globo de texto cada 2 a 3 s"
como_se_vence: "no se pelea: se le paga, se le cancela o se le aguanta la conversa sin contestarle"
frases:
  - "La app dice que es aquí"
  - "¿Me ayuda y se va adelante?"
  - "¿Y ustedes a qué se dedican? No me digan. Yo sé."
  - "Yo antes tenía otro auto. Igual a este, pero otro."
  - "¿Sabe por qué no como pepino? Yo tampoco."
  - "Mi teoría es que los semáforos se conocen entre ellos"
  - "Le voy a dar un consejo, joven. Se me fue."
  - "¿Le conté la del peaje? Bueno, había un peaje."
  - "¿Tienen frío? Yo no. ¿Calor? Tampoco."
  - "Y ahí fue cuando dije: no po"
  - "Eso que le conté no es nada. Espérese a la otra parte."
  - "¿Usted cree en los lomos de toro? Yo sí, porque los he visto."
  - "Una vez manejé tres horas y era a la vuelta"
  - "Yo duermo ocho horas. No seguidas. No todas el mismo día."
  - "Nunca compre una silla de noche, joven. Hágame caso."
  - "¿Le molesta si dejo la radio? No es radio, soy yo"
  - "Todo pasa por algo, menos la micro"
  - "Mi cuñado inventó eso. No le digo qué, para no aburrirlo."
  - "¿Conoce a un Jorge? Yo conozco a cuatro. Ninguno se conoce."
  - "Doblo aquí porque me tinca, no porque diga"
  - "Son cinco estrellas, ¿cierto? Sin presión. Cinco."
  - "¿Les molesta la conversación? Ya, entonces sigo."
frases_ataque:
  - "Caben cuatro nomás, jefe"
  - "En el auto no se wajea"
  - "Tarifa dinámica, no la pongo yo"
  - "Uy. Eso no salía en el mapa."
  - "Hasta acá no más llego"
frases_derrota:
  - "Me cayó otro viaje"
  - "Ya, bájense todos. ¿Y les conté la del puente?"
  - "Le puse una estrella. Con cariño."
---
# El Chofer del Uber — la app dice que es aquí

## Quién es
Tu salvación, por unas pocas lucas, en un sedán gris con olor a pino. No para de hablar desde que te subes hasta que te bajas: cuentos sin final, preguntas que contesta él mismo y consejos que nadie pidió. Tiene una fe ciega en la app, y la app cree que tu casa es la Copec. Todas las casas son la Copec.
Lo que asusta: las luces de un auto que se acerca despacio y no sabes si es tu Uber.

## Cómo se ve
Monito gris con chaleco de lana, asiento reclinado a 45 grados y un celular que le alumbra la cara desde abajo. Auto gris igual a todos los autos grises. Mueve una mano para conversar y la otra también, y ahí es cuando el auto se va para el lado.

## Qué hace
1. **Disponible** (inicial): estacionado en un punto de la lista con intermitentes. También se le pide desde cualquier lado con el celular, si hay batería y plata en la vaca. Sin plata no viene.
2. **Voy llegando**: la app dice "2 min". Llega entre 15 y 40 s después, a 20 m de donde lo pediste, y toca bocina (ruido de 30 m). Espera 12 s y se va. Cobra igual.
3. **Suben**: caben 4, ni uno más, por orden de llegada. Al quinto le dice "caben cuatro nomás, jefe", pone seguro y parte. Un amigo cargado en brazos también ocupa asiento. Los amigos de la máquina le ceden el cupo a los jugadores. Al que quedó abajo le aparece para dónde partió el auto.
4. **Viaje**: 13 m/s por avenidas, máximo 28 s. Un globo cada 2 a 3 s, encadenando frases. Si alguien le contesta (chat o frase), habla más y maneja más lento. Si todos se quedan callados 8 s, pregunta si les molesta la conversación y sigue.
5. **Bajada**, se decide al subirse y nadie lo sabe:
   - 50%: los deja en la Copec más cercana del camino. "La app dice que es aquí".
   - 18%: cerca de donde pediste. Milagro.
   - 17%: choca. Frenazo, volantín y todos salen volando a medio camino, −12 de vida cada uno. El auto queda echando humo y sirve de escondite. Él se baja a seguir conversando.
   - 10%: en cualquier otro barrio, porque la aplicación decía.
   - 5%: se pasa dos cuadras contando algo y no hay caso de que pare.
6. **Waja arriba**: si un pasajero subió con más de 55 de curadera, 25% de irse de waja en el auto. Todos abajo y 3 lucas de limpieza.

**Números para programar**
- `efecto_id: viaje_copec` · `precio_base: 2` · `precio_por_250m: 1` · `mult_uber_caro: 2` · `cupos: 4` · `espera: 12` · `llegada_min: 15` · `llegada_max: 40`
- `prob_copec: 0.50` · `prob_cerca: 0.18` · `prob_choque: 0.17` · `prob_otro_barrio: 0.10` · `prob_se_pasa: 0.05` · `dano_choque: 12`
- `globo_min: 2` · `globo_max: 3` · `silencio_pregunta: 8` · `lento_si_contestan: 0.75` · `prob_waja: 0.25` · `limpieza: 3`
- Si cae en el control de los pacos, el auto se detiene 10 s y siguen.

## Cómo zafar
- No es enemigo, pero no lo esperes parado en la calle: 40 s son eternos. Espéralo dentro de un local.
- Tómate la botellita de agua antes de que parta: con menos de 55 de curadera no hay waja arriba.
- No le contestes. Ni un "ah". Cada respuesta son dos cuentos más.
- Si son cinco, corran: el último se queda conversando con la vereda.

## Qué te da o te quita
Te da hasta 360 m en medio minuto y un rato sin que te persigan. Te quita plata de la vaca, la paciencia y toda certeza sobre dónde queda tu casa.

## Guiños
- "Si la vuelta es Copec Los Trapos" fue la condición oficial de una van que organizó Palacios en octubre de 2024. La Copec es la casa de todos.
- Noviembre de 2022, Palacios: no hay nada más awkward que el del uber te pida que te vayas adelante, y callados los dos. Tfer: "yo siempre me subo adelante". Este chofer resolvió lo del silencio para siempre.
- Octubre de 2024, Tala: "me pagai el uber y voy". Si Tala está en el grupo, el botón de pagar le aparece a otro. Y si Tala va arriba, el chofer por fin encuentra a alguien que lo escucha: hablan los dos a la vez y el viaje sale una luca menos.
- El chofer es inventado. El chiste es lo pesado que es conversando, nada más.
