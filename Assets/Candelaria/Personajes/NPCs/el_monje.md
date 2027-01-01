---
id: el_monje
nombre: "El Monje"
apodos:
  - "El hijo del dueño de Chile"
  - "Don Mi Viejo"
tipo: npc
clase: ambiente
titulo: "todo esto que ves es de mi viejo"
donde:
  - "Mall Vivo"
  - "Copec Trapenses"
  - "Terraza Arrayán"
  - "Av. La Dehesa"
hora: "toda la partida"
color_pelaje: "#D9B98A"
color_secundario: "#1F3A5F"
accesorio: "chaleco inflable sin mangas en pleno verano, camisa celeste con las mangas dobladas, mocasines sin calcetines y un llavero con demasiadas llaves"
voz_tono: 0.92
vida: 60
velocidad: 5
vision: 18
dano: 0
efecto: "se te pega y no para de hablar de su viejo; no te deja correr a fondo"
efecto_duracion: 25
probabilidad: 0.5
da:
  - "5 lucas si le pegas: justo lo que cuesta el Uber"
  - "descuento de hijo del dueño: 30% de las veces es verdad y te llevas algo gratis"
quita:
  - "velocidad: 20% menos mientras te conversa"
  - "lucas: si en la tienda no lo conocen, te cobran el doble"
como_se_vence: "dile que el papá de otro es más dueño que el de él, preséntaselo a un amigo, o júntalo con Tala: se quedan hablando los dos y ninguno escucha"
frases:
  - "¿Cachai quién es mi viejo?"
  - "Esta Copec es de mi viejo, o sea, la mitad"
  - "El cerro también. Se lo compró al tata"
  - "Mi viejo es muy choro, muy pero muy choro"
  - "El Mapocho lo arrendamos en verano"
  - "¿Uber? Qué lata, yo le digo al chofer"
  - "Mi viejo es dueño de Chile, pero de perfil bajo"
  - "Tenemos la cordillera a medias con un tío"
  - "¿Tú en qué colegio estuviste? No, pero ¿en serio?"
  - "Este semáforo lo donó mi abuelo, por eso se demora"
  - "Yo igual soy súper normal, ando en micro dos veces al año"
  - "Atroz el frío, menos mal que el sol también es nuestro"
frases_ataque:
  - "Espérate, no te vayai, que no te he contado del campo"
  - "Oye pero déjame terminar"
  - "Mi viejo conoce a tu viejo, seguro"
frases_derrota:
  - "¡Toma, toma, es lo que ando trayendo! ¡Mi viejo se va a enterar!"
  - "¿Cómo que hay otro más dueño?"
  - "Voy a llamar a mi viejo. No contesta. Está en el campo"
---
# El Monje — todo esto que ves es de mi viejo

## Quién es
Un cuico de colegio de curas, de los que el grupo llama "monjes". No pelea, no roba y no persigue: conversa. Su único tema es que su viejo es choro y que es dueño de todo Chile, y a medida que caminan le va apareciendo más Chile.
Nadie ha visto nunca al viejo. Es inventado, y él también.

## Cómo se ve
Pelaje dorado bien peinado para el lado, chaleco inflable azul marino que no se saca ni corriendo, camisa celeste y mocasines sin calcetines. Las llaves le suenan a cada paso, así que se escucha venir. Ojos entrecerrados y pera arriba, hablando con la papa en la boca.

## Qué hace
- **Pasea:** camina lento cerca de su lugar, mirando las cosas como si las estuviera tasando.
- **Te ve (18 m):** levanta la mano, dice "¿cachai quién es mi viejo?" y se acerca trotando a 5 m/s.
- **Se pega (a 1,5 m, hasta 25 s):** te sigue al lado, suelta una frase cada 3 s y tu velocidad baja 20%. Cada lugar del mapa que pasan a menos de 20 m, lo declara de su viejo por su nombre.
- **Tienda:** si compras con él al lado, 30% de las veces el dato es cierto y el item sale gratis; si no, el cajero se pica y cobra el doble.
- **Se aburre:** a los 25 s le suena el teléfono, no es su viejo, y se queda parado. No vuelve a pegarse al mismo por 60 s.

## Cómo zafar
- E frente a él: "el viejo de otro es más dueño". Queda procesándolo 8 s.
- Ponte detrás de un amigo: se le pega al que tenga más cerca.
- Con Tala, con el pegote o con el chofer del Uber a menos de 4 m, se ponen a hablar todos a la vez y te sueltan.
- **Pégale:** con un cornete o dos empujones se le caen 5 lucas, justo lo que cuesta el Uber, y se queda llamando a su viejo, que no contesta. Si hay un segurito a menos de 25 m, corre.

## Qué te da o te quita
Un item gratis de vez en cuando y, si tienes mucha suerte, el portón de un condominio que corta camino. A cambio te quita velocidad y, casi siempre, plata.

## Guiños
En el chat "monje" sale de cómo le dicen a la gente de los colegios de curas del sector. Aquí el chiste es la plata y el viejo, no la religión.
- **Quest** *Todo esto es de mi viejo* (`QuestMonje`, Docs/QUESTS.md): quiere vivir como gente normal y lo paga todo. Escucharlo, el descuento "a la cuenta de mi viejo", prestarle el celular para llamar al viejo (contesta la secretaria), juntarlo con sus dos hermanos iguales para la foto y acompañarlo donde lo pasa a buscar el chofer del viejo, que deja la plata del Uber. Si le pegas suelta plata, pero se acaba.
