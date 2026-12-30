---
id: curao_bandejon
nombre: "El Curao del Bandejón"
apodos:
  - "Don Bandejón"
  - "El Estacionado"
tipo: npc
clase: ambiente
titulo: "quedó perfecto, mejor que en un estacionamiento"
donde:
  - "McDo"
  - "Av. La Dehesa"
hora: "desde el minuto 2"
color_pelaje: "#C4726C"
color_secundario: "#9FD3C7"
accesorio: "manubrio en la mano, sin el resto del auto, y una flor del bandejón detrás de la oreja"
voz_tono: 0.9
vida: 60
velocidad: 1.6
vision: 9
dano: 0
efecto: "su auto queda arriba del bandejón: se empuja, sirve de escondite y, si se demoran, atrae a los pacos"
efecto_duracion: 90
probabilidad: 0.5
da:
  - "lucas: 6 a la vaca si le empujan el auto entre dos"
  - "vida: +15 si lo llevan a una banca y le compran un agua"
  - "escondite: caben 2 detrás del auto con humo"
quita:
  - "tiempo: el auto pesa como si estuviera enojado"
  - "tranquilidad: la bocina pegada se oye a 45 m"
como_se_vence: "sacarle las llaves, sentarlo en una banca y dejarlo contándole todo a un cono"
frases:
  - "Quedó impeque. ¿Dónde pago el parquímetro?"
  - "El bandejón se me tiró encima, yo venía parado"
  - "¿Este es el AutoMac? Quiero una con queso"
  - "Shhh, la bocina está durmiendo"
  - "Yo me bajo aquí, gracias"
  - "Le puse freno. A todo. En la vida."
  - "¿Alguien vio un auto? Es igual a este, pero abajo"
  - "Perdone, señorita palmera, no la vi"
  - "Me quedó derecho si uno ladea la cabeza"
  - "Mañana me vuelvo a pata. Hoy también, parece"
  - "¿Usted es la grúa o es el McDonald's?"
  - "Tengo el manubrio, así que técnicamente sigo manejando"
frases_ataque:
  - "¡Empujen, empujen! ¡Para el otro lado!"
  - "¡No me toquen el espejo, es prestado!"
  - "¡Tuuuuuut! Perdón, esa fue mi boca"
frases_derrota:
  - "Tome las llaves. Yo con el cono me entiendo"
  - "La banca está más cómoda que el auto, lo digo en serio"
  - "Buena, cabros. Vuelvan a pata, que es más lindo"
---
# El Curao del Bandejón — quedó perfecto, mejor que en un estacionamiento

## Quién es
Iba a comprarse una con queso y se estacionó arriba del bandejón, entre el McDo y la calle, a la velocidad de un carrito de supermercado. No le pasó nada a nadie, salvo a un arbusto que ya venía mal.
Está convencido de que quedó bien. Se baja con el manubrio en la mano y anda buscando el parquímetro.

## Cómo se ve
Monito rosado con la camisa abrochada en el botón equivocado, una flor en la oreja y el manubrio en las manos, todavía doblando. El auto quedó con dos ruedas arriba, una luz mirando al cielo, humo blanco de dibujo animado y la bocina pegada. Hay un cono en el techo y nadie sabe cómo llegó.

## Qué hace
1. **El frenazo** (al empezar): chirrido, golpe seco, bocina. Se oye a 45 m. Ningún monito puede salir lastimado: el auto viene lento y siempre termina en el arbusto.
2. **Da la vuelta al auto**: camina en círculos a 1,6 m/s, felicitándose. Le habla a la palmera, al cono y al que se acerque a menos de 9 m.
3. **Empujar el auto**: dos jugadores manteniendo E por 8 s. Si lo bajan, 6 lucas para la vaca y se calla la bocina. Uno solo también puede, en 25 s y con todo el aguante.
4. **Llevarlo a la banca**: E para tomarlo del brazo. Hay que dejarlo en la banca más cercana, y va 38% más lento y cantando. Con un agua, además te da +15 de vida porque te convida su hamburguesa.
5. **Escondite**: detrás del auto y el humo caben dos. Las enemigas no los ven, pero el curao los saluda cada 10 s.
6. **Llegan los pacos**: a los 90 s aparece el control. Si el auto sigue arriba, se quedan 40 s haciendo preguntas a todos los que estén cerca. Si alguien lleva mota, mejor no estar.

**Números para programar**
- `efecto_id: bandejon` · `ruido: 45` · `empuje_dos: 8` · `empuje_uno: 25` · `paga: 6` · `banca_vida: 15` · `lento_cargando: 0.62` · `pacos: 90` · `control: 40`
- Le quitas las llaves con E apenas llegas. Sin llaves el auto no se vuelve a mover en toda la noche.

## Cómo zafar
- La bocina se apaga abriendo el capó: E por 2 s. Es lo primero que conviene hacer.
- Si no hay tiempo, déjale el cono al lado. Se queda conversándole y no sigue a nadie.
- Si van con mota, crucen por la vereda del frente.

## Qué te da o te quita
Seis lucas, una hamburguesa a medias y un escondite con humo. A cambio, noventa segundos con una bocina pegada y los pacos en camino.

## Guiños
- Por esto el grupo se vuelve a pata: al bandejón se le llega caminando.
- El McDo de Av. La Dehesa es el más visitado de la noche. El auto y el curao son inventados.
