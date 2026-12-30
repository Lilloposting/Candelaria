---
id: farmaceutica
nombre: "La Farmacéutica"
apodos:
  - "La de la Ventanilla"
  - "Más Fuerte que no Escucho"
tipo: npc
clase: tienda
titulo: "discreción garantizada, por altoparlante"
donde:
  - "Farmacia"
hora: "toda la partida"
color_pelaje: "#F4F7F5"
color_secundario: "#2FB36B"
accesorio: "delantal, lentes en la punta de la nariz y un micrófono que nunca apagó"
voz_tono: 1.15
vida: 100
velocidad: 0
vision: 6
dano: 2
efecto: "cura cualquier peste, pero anuncia cuál es a 40 m a la redonda"
efecto_duracion: 4
probabilidad: 1.0
da:
  - "cura: quita ladillas, gonorrea o sífilis de caricatura"
  - "suero_pa_la_cana: curadera -40 y vida +25"
  - "parche: vida +25, se puede usar en otro"
  - "perfume: encanta 5 s a cualquier mina"
quita:
  - "lucas: entre 2 y 8"
  - "privacidad: todos escuchan lo que tienes"
como_se_vence: "pagarle, esperar tu número y aguantar 4 s quieto; tocar el micrófono se lo apaga"
frases:
  - "¿Qué se le ofrece, mijito?"
  - "¿Cómo? Hable más fuerte, que está el vidrio"
  - "¡JOVEN! ¡SU CREMA PARA LAS LADILLAS!"
  - "¿Es para usted o para un amigo?"
  - "Siempre es para un amigo"
  - "Saque número"
  - "Es solo un pinchacito"
  - "¡GONORREA, NÚMERO SETENTA Y DOS!"
  - "¿Genérico o del que duele menos?"
  - "¿Lo quiere en bolsa? La bolsa es transparente"
  - "Esto se toma con agua. Con agua, dije."
  - "¿Viene de la disco? Se nota"
frases_ataque:
  - "¡ACÁ HAY UNO QUE SE RASCA!"
  - "No se mueva, que es peor"
  - "¡Permiso, aguja!"
  - "¿Tiene la receta? Entonces le va a doler"
frases_derrota:
  - "Ya, quedó sanito"
  - "Ay, el micrófono estaba prendido"
  - "Se me acabaron las bolsas opacas"
---
# La Farmacéutica — discreción garantizada, por altoparlante

## Quién es
Atiende de noche por una ventanilla de quince centímetros. Es un amor y te cura de todo. El problema es que el micrófono sale por un parlante a la calle y ella no sabe.
La cruz verde es la única luz de la cuadra. Parpadea. Cuando dices bajito lo que tienes, la calle entera se queda callada para escuchar.

## Cómo se ve
Monita blanca y esponjosa detrás de un vidrio grueso: solo se le ven los lentes, los ojos gigantes por el aumento y una mano con guante verde que sale por la ventanilla. La mano se estira más de lo normal. Nunca se le ha visto el resto.

## Qué hace
1. **Ventanilla** (inicial): no se mueve. Toca el timbre (interactuar) y se prende el parlante.
2. **Número**: si hay más de una persona, atiende por orden, 6 s cada una.
3. **Consulta**: tres opciones para contestar.
   - **Decirlo**: rápido (1 s). Ella lo repite por el parlante: ruido de 40 m y a todos les llega el aviso con tu peste.
   - **"Es para un amigo"**: 2 s. 50% de que le crea y lo diga bajito (ruido de 10 m). Si no, lo repite igual y agrega "dice que es para un amigo".
   - **Escribirlo en el vidrio**: 6 s quieto, sin ruido.
4. **Tratamiento**: 4 s quieto con la mano afuera. 2 de daño y queda curado. Si te mueves, se pierde el pinchazo y se paga de nuevo la mitad.

| Peste | Tratamiento | Precio | Lo que dice el parlante |
|---|---|---|---|
| Ladillas | crema | 4 lucas | "¡Su crema, joven! ¡Que se la eche toda!" |
| Gonorrea | jarabe | 6 lucas | "¡El jarabe verde, para la nubecita!" |
| Sífilis | inyección | 8 lucas | "¡El de las manchas que brillan de noche!" |

5. **Otros**: suero pa la caña 5 lucas (−40 de curadera y +25 de vida), parche 2 lucas, perfume 3 lucas.
6. **Fiado**: sin plata, atiende igual pero deja tu nombre anotado en el vidrio y lo lee por el parlante cada 30 s hasta que alguien pague.
7. **Micrófono**: mantener interactuar 2 s en la cajita de al lado lo corta por 60 s. Uno distrae, otro corta.

**Números para programar**
- `efecto_id: cura_peste` · `turno: 6` · `tratamiento: 4` · `ruido_parlante: 40` · `ruido_bajito: 10` · `prob_amigo: 0.50`
- `mic_cortado: 60` · `fiado_cada: 30`
- `precio_ladillas: 4` · `precio_gonorrea: 6` · `precio_sifilis: 8` · `precio_suero: 5` · `precio_parche: 2` · `precio_perfume: 3`
- La peste la pega `la_del_after`: ahí están sus efectos y cuánto dura (720 s: toda la partida si no te curas). Aquí solo se cura.
- Los precios salen de la vaca.

## Cómo zafar
- Escríbelo en el vidrio si la jefa anda cerca. Seis segundos son menos que una persecución.
- Pedro la cura gratis con su Contacto. La farmacia es para los que no tienen contacto.
- El parlante también sirve de carnada: a 40 m a la redonda todas van a mirar quién es el de la crema. La Rena llega al último, pero llega.

## Qué te da o te quita
Te da la cura, suero y perfume. Te quita plata, 4 s y todo lo que quedaba de tu reputación.

## Guiños
- Las pestes son de caricatura y tienen cura en la misma cuadra: el chiste es el parlante, no la peste.
- El perfume existe por un "Valde lore" de abril de 2026: el micrero le pidió parar en la farmacia para comprar uno. Valde lo consigue a mitad de precio.
- "Hay que pedirte hora", dice Tala en agosto de 2026. La farmacéutica también lo dice si llegas cuando está atendiendo a otro.
- "La caña del demonio" la bautizó Risv en octubre de 2022 y otra vez en octubre de 2023. El suero lleva esa etiqueta. Palacios, en 2026, tuvo la versión "macroeconómica".
- "¿Dónde se consigue arbitraje de caña?", Pablo, junio de 2025. Aquí: 5 lucas.
