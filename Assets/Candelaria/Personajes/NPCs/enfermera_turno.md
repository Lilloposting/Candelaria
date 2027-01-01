---
id: enfermera_turno
nombre: "La Enfermera de Turno"
apodos:
  - "La del Negatoscopio"
  - "Señorita Radiografía"
tipo: npc
clase: ambiente
titulo: "nunca había visto algo así en el turno"
donde:
  - "Clínica"
hora: "cuando alguien se acerca a la clínica"
color_pelaje: "#F7E3EC"
color_secundario: "#5FB3C9"
accesorio: "cofia, bata blanca, lentes en la punta de la nariz y una pantalla de radiografías con ruedas"
voz_tono: 1.2
vida: 100
velocidad: 0
vision: 10
dano: 0
efecto: "si Abdo pasa, le saca una radiografía de turno: vida llena y el apodo Medios Cocos el resto de la noche"
efecto_duracion: 9
probabilidad: 1.0
da:
  - "vida: llena, a Abdo, una vez por noche"
  - "apodo: Medios Cocos sobre la cabeza hasta que amanezca"
  - "parada: la radiografía cuenta como pasar por la clínica"
quita:
  - "dignidad: la radiografía queda prendida en la pantalla para que la vea todo el que pase"
  - "nueve segundos: quietito, que si se mueve sale movida"
como_se_vence: "no se vence: se saluda. Si te tira un beso, devuélveselo con la mano y sigue caminando"
frases:
  - "Turno de noche, mijito. Si se siente mal, pase"
  - "¿Viene de la disco? Se le nota en la radiografía"
  - "Respire hondo. No tanto, que huele a piscola"
  - "La pantalla no miente. Las personas sí"
  - "Aquí se ve todo. Todo, todo"
  - "¿Le duele? Entonces está vivo"
  - "Tómese el agüita, que el suero se acabó a las tres"
  - "Llevo nueve horas de turno y nadie me trae un cafecito"
  - "Siguiente. No, usted no. El otro"
  - "Se ve sanito. Medio curado, pero sanito"
frases_ataque:
  - "¡Quietito! Que sale movida"
  - "¡No se mueva, que es radiografía, no foto!"
  - "Mire al frente, mijito"
frases_derrota:
  - "Ay, me pilló mirando la pantalla"
  - "Ya, siga no más. Cuídese"
---
# La Enfermera de Turno — nunca había visto algo así en el turno

## Quién es
Hace el turno de noche en la puerta de la clínica, con una pantalla de radiografías con ruedas que saca a la vereda "para que corra el aire". Es inventada: no es nadie del grupo ni conocida de nadie.
Le saca radiografía gratis a cualquiera que se deje. Con casi todos sale lo mismo: costillas, un poco de piscola y sueño. Con Abdo no.

## Cómo se ve
Monita rosada clarita y esponjosa, con cofia, bata blanca y lentes en la punta de la nariz. Al lado tiene el negatoscopio: un marco con ruedas y una pantalla celeste que brilla. Cuando le saca la radiografía a Abdo, en la pantalla salen dos cocos gigantes y saltan dos más al suelo, peludos y redondos, que ruedan por la vereda.

## Qué hace
1. **Turno** (inicial): parada en la puerta de la clínica, al lado de su pantalla. Aparece cuando alguien se acerca y solo las noches en que anda Abdo.
2. **Llama**: si ve a Abdo a 40 m, le grita que le toca su control.
3. **Radiografía**: si Abdo llega a 6 m, lo deja quietito 9 s. Flash, la pantalla se prende y salen los cocos.
4. **Impacto**: "Usted... usted tiene los medios cocos". Se pone colorada, lo jotea de lejos y le tira besos. No pasa nada más.
5. **Saludo**: el resto de la noche, cada vez que Abdo pasa por la clínica lo saluda por su apodo nuevo.
6. **Charla**: a los demás les conversa del turno si pasan cerca.

**Números para programar**
- `aparece: 70` · `se_va: 115` · `llama: 40` · `empieza: 6.5` · `saluda: 9` · `escena: 9 s` · `cocos_en_el_suelo: 30 s` · `una_vez_por_noche: true`
- La escena es de `ModuloClinica`; la enfermera no camina ni pega.

## Cómo zafar
- No hay de qué zafar: es la única de la noche que no quiere nada. Si eres Abdo y no quieres la radiografía, pasa por la vereda del frente.
- Los cocos que saltan no hacen daño, pero estorban la vereda un rato.

## Qué te da o te quita
A Abdo le da vida llena, el apodo Medios Cocos sobre la cabeza y una parada. A todos les quita la duda de qué había en esa radiografía.

## Guiños
- "Tener los medios cocos" va con doble sentido, en caricatura: en la pantalla salen cocos, cocos de verdad, peludos.
- La pantalla queda prendida con la radiografía de Abdo el resto de la noche, como trofeo.
- Si Abdo pasa de nuevo, ella hace como que no lo esperaba. Lo esperaba.
