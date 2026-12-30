#!/usr/bin/env python3
"""Arma el pueblo de Candelaria: Assets/Candelaria/Resources/Datos/mapa.json y Docs/LUGARES.md.

    python hacer_mapa.py            genera, valida y guarda (sale con codigo 1 si algo falla)
    python hacer_mapa.py --revisar  solo valida, no escribe

Necesita Python 3.10+ y shapely (pip install shapely). Lo editable son las tablas de la PARTE 1.
Ejes: x = este, z = SUR (norte es z negativo).
Las tablas van en metros de tabla. Al exportar, escala.py agranda el pueblo 1,3 veces (las alturas, 1,1);
el json, las distancias y LUGARES.md ya van en metros del juego: 1 unidad = 1 metro.
Rumbos en grados: 0 mira al norte, 90 al este, 180 al sur (igual que el yaw de Unity).
Trazado inspirado en (c) OpenStreetMap contributors, Overture Maps Foundation: comprimido y ajustado a mano.
"""
import heapq
import json
import math
import random
import re
import sys
from collections import defaultdict
from pathlib import Path

from shapely import STRtree, maximum_inscribed_circle
from shapely.geometry import LineString, MultiPolygon, Point, Polygon, box
from shapely.ops import linemerge, unary_union
from shapely.prepared import prep

sys.dont_write_bytecode = True  # no dejar __pycache__ en el proyecto
sys.path.insert(0, str(Path(__file__).resolve().parent))
from escala import ESCALA, escalar

RAIZ = Path(__file__).resolve().parents[2]
SALIDA = RAIZ / "Assets/Candelaria/Resources/Datos/mapa.json"
FICHA = RAIZ / "Docs/LUGARES.md"
SEMILLA = 4107  # la run parte a las 4:07
LIMITES = (-490, -620, 465, 602)  # x min, z min, x max, z max

# =====================================================================================
# PARTE 1 · DATOS (se editan a mano)
# =====================================================================================

# tipo: (ancho de calzada, vereda por lado)
ANCHOS = {"avenida": (13.0, 3.0), "calle": (8.5, 2.5), "pasaje": (5.5, 2.0), "callejon": (3.6, 0.0), "sendero": (2.2, 0.0)}
RODADAS = ("avenida", "calle", "pasaje")  # las que cuentan como calle; callejones y senderos son atajos a pie

# id: (nombre, tipo, puntos). Los cruces se calculan solos; una punta a menos de 5 m de otra calle se pega a ella.
CALLES = {
    # --- ejes norte-sur
    "la_dehesa": ("Av. La Dehesa", "avenida", [(0, 352), (0, 290), (0, 150), (0, 15), (0, -110), (0, -190), (-10, -300), (-20, -418), (-30, -530), (-36, -612)]),
    "los_trapenses": ("Av. Camino Los Trapenses", "avenida", [(-318, -102), (-326, -190), (-326, -270), (-328, -378), (-332, -452), (-335, -512)]),
    "huinganal": ("Camino El Huinganal", "calle", [(214, -556), (212, -494), (205, -405), (190, -338), (167, -272), (151, -228), (140, -186)]),
    "arteaga": ("Av. Padre Alfredo Arteaga", "avenida", [(140, -186), (148, -60), (152, 16), (154, 80), (152, 138), (160, 215), (168, 281)]),
    "lo_barnechea": ("Av. Lo Barnechea", "calle", [(206, -190), (206, -94), (206, 18), (206, 80), (208, 134)]),
    "santa_blanca": ("Santa Blanca", "calle", [(-326, -190), (-285, -162), (-262, -122), (-250, -60), (-246, 14), (-240, 110), (-236, 205)]),
    "el_puente": ("El Puente", "calle", [(-105, -182), (-104, -240), (-100, -304)]),
    "girardi": ("Camino Girardi", "calle", [(167, -272), (118, -250), (100, -187)]),
    "del_candil": ("Del Candil", "pasaje", [(-44, 15), (-42, 76)]),
    "san_lucas": ("San Lucas", "calle", [(60, 82), (62, 142)]),
    # --- centro, este-oeste
    "el_rodeo": ("Av. El Rodeo", "avenida", [(300, -206), (206, -190), (140, -186), (0, -190), (-72, -186), (-88, -165), (-88, -60), (-86, 15)]),
    "el_gabino": ("El Gabino", "calle", [(0, -110), (60, -112), (145, -102), (206, -94)]),
    "malbec": ("Comandante Malbec", "calle", [(0, 15), (60, 18), (152, 16), (206, 18)]),
    "robles": ("Robles", "calle", [(-112, 12), (-104, 50), (-70, 74), (0, 80), (60, 82), (154, 80), (206, 80)]),
    "labbe": ("Av. Raúl Labbé", "avenida", [(-68, 188), (0, 150), (60, 142), (152, 138), (208, 134), (300, 116), (360, 120), (404, 140)]),
    "el_tranque": ("El Tranque", "calle", [(-390, 15), (-310, 20), (-246, 14), (-165, 10), (-86, 15), (0, 15)]),
    # --- Los Trapenses y el poniente
    "delano": ("Av. José Alcalde Délano", "avenida", [(-72, -186), (-130, -178), (-200, -158), (-262, -122), (-318, -102), (-372, -94), (-397, -66), (-390, 15), (-384, 75)]),
    "camino_real": ("Camino Real", "calle", [(-326, -262), (-378, -258), (-440, -262)]),
    "el_parque": ("El Parque", "calle", [(-450, -380), (-385, -386), (-328, -378), (-276, -386), (-244, -390)]),
    "camino_del_corral": ("Camino del Corral", "pasaje", [(-420, -383), (-426, -345), (-420, -316)]),
    "plaza_del_corral": ("Plaza del Corral", "pasaje", [(-420, -316), (-420, -284), (-380, -284), (-380, -316), (-420, -316)]),
    "gran_via": ("Gran Vía", "calle", [(-384, 75), (-370, 130), (-360, 180), (-356, 240)]),
    "santa_teresita": ("Bajada de Santa Teresita", "calle", [(-388, 38), (-350, 62), (-305, 125), (-255, 208)]),
    "turistico": ("Camino Turístico", "calle", [(-255, 208), (-236, 205), (-160, 207), (-98, 194), (-68, 188)]),
    # --- norte
    "pie_andino": ("Av. Paseo Pie Andino", "avenida", [(-488, -598), (-430, -556), (-374, -528), (-335, -512), (-270, -528), (-205, -540), (-30, -530), (70, -500), (140, -455), (205, -405), (275, -392), (345, -372)]),
    "paseo_del_aguila": ("Paseo del Águila", "calle", [(-335, -512), (-350, -558), (-334, -594), (-292, -588), (-270, -528)]),
    "pedro_lira": ("Av. Pedro Lira", "avenida", [(-456, -432), (-392, -446), (-332, -452), (-262, -436), (-205, -418), (-150, -408)]),
    "larrain_cotapos": ("Av. Bernardo Larraín Cotapos", "calle", [(92, -392), (40, -408), (-20, -418), (-90, -414), (-150, -408), (-172, -455), (-190, -500), (-205, -540)]),
    "paseo_de_alcala": ("Paseo de Alcalá", "calle", [(-270, -528), (-228, -502), (-181, -477), (-132, -468)]),
    # --- El Huinganal
    "el_peumo": ("Camino El Peumo", "calle", [(140, -455), (160, -494), (212, -494), (275, -490), (325, -455), (345, -372)]),
    "del_yunque": ("Camino del Yunque", "calle", [(190, -338), (232, -338), (274, -330), (322, -310)]),
    "del_sol": ("Camino del Sol", "calle", [(151, -228), (205, -242), (258, -285), (274, -330), (325, -352), (378, -338)]),
    "de_la_brisa": ("Camino de la Brisa", "calle", [(322, -310), (344, -268), (336, -228), (300, -206)]),
    # --- ribera sur
    "costanera": ("Costanera San Josemaría Escrivá", "avenida", [(-488, 400), (-444, 382), (-398, 362), (-300, 330), (-232, 312), (-150, 298), (-70, 291), (0, 290), (168, 281), (300, 262), (394, 250)]),
    "las_condes": ("Av. Las Condes", "avenida", [(404, 140), (394, 250), (330, 292), (245, 310), (168, 326), (70, 346), (0, 352), (-70, 376), (-130, 428), (-205, 490), (-288, 510), (-392, 522), (-440, 555)]),
    "vitacura": ("Av. Vitacura", "avenida", [(-488, 453), (-446, 437), (-398, 422), (-300, 402), (-222, 392)]),
    "apoquindo": ("Av. Apoquindo", "avenida", [(-488, 550), (-440, 555), (-350, 556), (-270, 554), (-196, 550)]),
    "san_francisco": ("Camino San Francisco de Asís", "calle", [(-68, 188), (-70, 291), (-70, 376), (-22, 418), (60, 440), (128, 446), (165, 470)]),
    "tabancura": ("Tabancura", "calle", [(-255, 208), (-232, 312), (-222, 392), (-213, 448), (-205, 490)]),
    "luis_pasteur": ("Luis Pasteur", "calle", [(-404, 256), (-400, 300), (-398, 362)]),
    "las_tranqueras": ("Las Tranqueras", "calle", [(-398, 362), (-398, 422), (-396, 478), (-392, 522)]),
    "padre_hurtado": ("Padre Hurtado", "calle", [(-300, 330), (-300, 402), (-296, 458), (-288, 510), (-270, 554)]),
    "nueva_costanera": ("Nueva Costanera", "calle", [(-444, 382), (-446, 437)]),
    "las_hualtatas": ("Las Hualtatas", "calle", [(-213, 448), (-296, 458), (-396, 478), (-486, 496)]),
    "el_alba": ("Camino El Alba", "calle", [(-196, 550), (-120, 540), (-50, 522), (20, 500), (95, 486), (165, 470), (240, 456), (332, 440)]),
    "san_carlos": ("San Carlos de Apoquindo", "calle", [(165, 470), (188, 520), (196, 600)]),
    "quebrada_honda": ("Quebrada Honda", "calle", [(20, 500), (30, 540), (80, 556), (140, 548), (190, 530)]),
    "farellones": ("Camino a Farellones", "calle", [(394, 250), (430, 262), (464, 270)]),
    "san_enrique": ("Plaza San Enrique", "pasaje", [(430, 262), (438, 316), (372, 326), (346, 282)]),
    # --- Santa María de Manquehue
    "santa_maria": ("Av. Santa María", "avenida", [(-488, 284), (-436, 268), (-404, 256), (-356, 240), (-300, 222), (-255, 208)]),
    "carolina_rabat": ("Carolina Rabat", "calle", [(-424, 264), (-428, 208), (-426, 172), (-424, 140)]),
    "playa_de_aro": ("Playa de Aro", "calle", [(-426, 172), (-452, 170), (-484, 160)]),
    "del_corralero": ("Del Corralero", "calle", [(-404, 256), (-398, 226), (-380, 216), (-358, 214)]),
    # --- pasajes inventados: rellenan manzanas grandes con frases del grupo, no existen en la vida real
    "voy_saliendo": ("Pasaje Voy Saliendo", "pasaje", [(-88, -76), (-148, -72), (-142, 11)]),
    "cinco_minutos": ("Pasaje Cinco Minutos", "pasaje", [(-13, -334), (-72, -338), (-92, -376)]),
    "falta_uno": ("Pasaje Falta Uno", "pasaje", [(128, 446), (172, 402), (300, 392), (332, 440)]),
    "no_hay_huevos": ("Pasaje No Hay Huevos", "pasaje", [(98, 342), (104, 396), (92, 442)]),
    "skip_cutscene": ("Pasaje Skip Cutscene", "pasaje", [(-243, 62), (-196, 64), (-186, 11)]),
    "waiting_room": ("Pasaje Waiting Room", "pasaje", [(-150, 298), (-146, 352), (-158, 451)]),
    "la_lista": ("Pasaje La Lista", "pasaje", [(-100, 402), (-76, 452), (-88, 532)]),
    "tengan_ojo": ("Pasaje Pa Que Tengan Ojo", "pasaje", [(58, -403), (48, -452), (70, -500)]),
    "caletera_mcdo": ("Caletera del McDo", "pasaje", [(0, -176), (21.5, -170), (21.5, -134), (0, -128)]),
    # --- callejones y senderos: atajos a pie, no cuentan para la distancia por calle
    "callejon_candelaria": ("Callejón de Candelaria", "callejon", [(50, 17), (50, 82)]),
    "callejon_wendys": ("Callejón del Wendy's", "callejon", [(0, -92), (-46, -92), (-88, -92)]),
    "callejon_portal": ("Callejón del Portal", "callejon", [(108, -106), (108, 17)]),
    "callejon_zoco": ("Callejón del Zoco", "callejon", [(-52, -188), (-52, -92), (-52, 15)]),
    "pasadizo_corral": ("Pasadizo del Corral", "callejon", [(-380, -284), (-378, -258)]),
    "escalera_alba": ("Escalera del Alba", "callejon", [(60, 440), (64, 492)]),
    "callejon_teresita": ("Pasadizo Santa Teresita", "callejon", [(-100, -304), (-93, -340), (-92, -376), (-92, -413)]),
    "pasadizo_pedro_lira": ("Pasadizo de El Parque", "callejon", [(-450, -380), (-454, -406), (-456, -432)]),
    "paso_golf": ("Paso del Golf", "callejon", [(92, -392), (126, -392), (160, -377), (190, -338)]),
    "pasadizo_sol": ("Pasadizo Estoy Afuera", "callejon", [(172, -287), (214, -300), (258, -285)]),
    "pasadizo_alcala": ("Pasadizo Un Ratito", "callejon", [(-132, -468), (-100, -462), (-24, -461)]),
    "pasadizo_vitacura": ("Pasadizo Ya Llegué", "callejon", [(-350, 346), (-350, 412)]),
    "pasadizo_condes": ("Pasadizo Bajando", "callejon", [(-149, 334), (-70, 336)]),
    "sendero_cerro": ("Sendero del cerro", "sendero", [(-244, -390), (-222, -362), (-216, -330), (-190, -312), (-204, -288), (-222, -262), (-196, -236), (-176, -208), (-172, -167)]),
}
ROTONDAS = {"rotonda_trapenses": ("Rotonda Los Trapenses", (-335, -512), 16.0)}

# id: (nombre, tipo, ancho, puntos, profundidad)
AGUA_LINEAS = {
    "mapocho": ("Río Mapocho", "rio", 32.0, [(490, 205), (400, 208), (300, 222), (150, 235), (0, 235), (-150, 238), (-300, 270), (-400, 300), (-510, 333)], 4.0),
    "estero": ("Estero Las Hualtatas", "canal", 14.0, [(-394, -640), (-386, -580), (-374, -528), (-363, -448), (-355, -384), (-351, -354), (-340, -340), (-312, -337), (-276, -333), (-258, -312), (-256, -232), (-240, -178), (-226, -140), (-205, -70), (-165, 10), (-131, 70), (-102, 140), (-98, 194), (-98, 240)], 3.0),
}
# id: (nombre, centro, radio x, radio z)
LAGUNAS = {
    "laguna_patos": ("Laguna de los Patos", (288, -440), 25, 17),
    "tranque_dehesa": ("Tranque La Dehesa", (-96, -492), 34, 17),
}
NOMBRES_PUENTES = {
    ("la_dehesa", "mapocho"): "Puente La Dehesa", ("arteaga", "mapocho"): "Puente Arteaga", ("las_condes", "mapocho"): "Puente Las Condes",
    ("san_francisco", "mapocho"): "Puente San Francisco", ("tabancura", "mapocho"): "Puente Tabancura", ("luis_pasteur", "mapocho"): "Puente Luis Pasteur",
    ("los_trapenses", "estero"): "Puente del Estero", ("delano", "estero"): "Puente Délano", ("el_tranque", "estero"): "Puente El Tranque",
}

# id: (nombre, alto, contorno). Se recortan solos contra calles, agua y lugares.
CERROS = {
    "cerro_pinera": ("El cerro", 30, [(-228, -372), (-200, -366), (-172, -350), (-158, -318), (-158, -262), (-164, -218), (-182, -206), (-214, -204), (-234, -222), (-244, -262), (-246, -312), (-242, -350)]),
    "cerro_manquehue": ("Cerro Manquehue", 70, [(-520, -236), (-452, -236), (-398, -214), (-384, -176), (-392, -124), (-420, -88), (-418, 10), (-410, 70), (-402, 104), (-416, 122), (-452, 140), (-520, 150)]),
    "cerro_norponiente": ("Cerros de Chicureo", 40, [(-520, -640), (-440, -640), (-410, -600), (-404, -566), (-420, -540), (-470, -520), (-478, -400), (-466, -290), (-520, -270)]),
    "cerro_norte": ("Cerros del Ecuestre", 45, [(-280, -640), (-262, -600), (-245, -566), (-190, -566), (-130, -572), (-108, -640)]),
    "cerro_nororiente": ("Cerros de Valle Escondido", 60, [(10, -650), (20, -606), (90, -590), (136, -556), (190, -552), (196, -588), (238, -588), (258, -530), (318, -516), (366, -462), (384, -400), (398, -366), (520, -360), (520, -650)]),
    "cerro_oriente": ("Precordillera", 60, [(520, -354), (402, -342), (392, -300), (388, -236), (352, -196), (400, -150), (520, -140)]),
    "cerro_18": ("Cerro 18", 45, [(244, -168), (330, -186), (420, -170), (520, -160), (520, 118), (428, 122), (380, 94), (300, 92), (250, 96), (236, 60), (246, -20), (236, -90)]),
    "cerro_kenny": ("Cerro Kenny", 55, [(362, 372), (520, 350), (520, 640), (262, 640), (274, 596), (282, 552), (292, 512), (336, 496), (346, 440), (350, 410)]),
    "cerro_sur_poniente": ("Cerros del sur", 24, [(-196, 640), (-192, 584), (-150, 574), (-90, 572), (-30, 566), (24, 578), (60, 594), (60, 640)]),
    "cerro_sur_oriente": ("Cerros del sur", 20, [(104, 640), (108, 588), (150, 576), (186, 582), (186, 640)]),
}
MIRADORES = {"cerro_pinera": (-204, -288)}

# id: (nombre, tipo, contorno)
PARQUES = {
    "golf": ("Golf La Dehesa", "golf", [(12, -208), (88, -206), (106, -248), (158, -276), (178, -330), (186, -386), (120, -384), (92, -376), (40, -390), (-6, -398), (4, -290)]),
    "parque_pataguas": ("Parque Las Pataguas", "plaza", [(-322, -180), (-290, -160), (-266, -126), (-312, -108)]),
    "plaza_corral": ("Plaza del Corral", "plaza", [(-416, -312), (-416, -288), (-384, -288), (-384, -312)]),
    "plaza_san_enrique": ("Plaza San Enrique", "plaza", [(396, 262), (426, 268), (431, 311), (376, 319), (356, 286)]),
    "ribera_norte": ("Parque de la Ribera", "parque", [(12, 164), (140, 152), (144, 212), (12, 212)]),
    "chilenidad": ("Parque de la Chilenidad", "parque", [(176, 176), (262, 166), (262, 206), (178, 212)]),
    "chilenidad_oriente": ("Parque de la Chilenidad", "parque", [(318, 160), (384, 164), (382, 190), (318, 194)]),
    "parque_bajada": ("Parque de la Bajada", "parque", [(-306, 58), (-262, 56), (-262, 168), (-270, 160)]),
    "plaza_alba": ("Plaza del Alba", "plaza", [(-62, 470), (-22, 462), (0, 482), (-4, 492), (-62, 508)]),
    "plaza_mano": ("Placita del Callejón", "plaza", [(52.5, 35.5), (68, 35.5), (68, 48.5), (52.5, 48.5)]),
    "ribera_poniente": ("Orilla del estero", "parque", [(-228, 120), (-140, 110), (-116, 150), (-112, 188), (-160, 198), (-228, 196)]),
}

# Lugares: id, nombre, tipo, calle, punto aproximado (se alinea solo a la calle), ancho, fondo, retiro, alto, color, funciones, gag, extras
CREMA, VERDE, CELESTE, NARANJO, ROJO, GRIS, BLANCO = "#e6dcc3", "#3b7262", "#748ca6", "#c0876d", "#b95a65", "#8f959c", "#eeeae0"
LUGARES = [
    # --- Centro
    ("candelaria", "Candelaria", "disco", "la_dehesa", (24, 50), 24, 22, 2.5, 9, "#7a3b6e", ["inicio", "uber"], "Si vuelves a la puerta, el de la entrada comenta que otra vez tú. Risv siempre dice que tiene lista.", {}),
    ("wendys", "KFC (ex Wendy's)", "comida", "la_dehesa", (-24, -118), 18, 15, 1.5, 6, ROJO, ["cura", "compra"], "Placa junto a la puerta: 'RIP nuggets del Wendy's'.", {"antes": "Wendy's"}),
    ("liquidos", "Líquidos", "botilleria", "la_dehesa", (24, 30), 12, 12, 1.5, 5, CELESTE, ["compra"], "La botillería al lado de la disco. Siempre cierra un minuto antes de que llegues.", {}),
    ("mcdonalds", "McDo", "comida", "la_dehesa", (36, -152), 24, 18, 17.3, 6, "#b8433f", ["cura", "compra"], "Placa en memoria de la piscina de cheddar. Cartel: ruta mítica 'casa Valde, Copec, McDo'.", {}),
    ("uncle_fletch", "Uncle Fletch", "bar", "la_dehesa", (-26, -271), 18, 15, 1, 7, VERDE, ["cura", "llaves"], "Pablo no puede pasar por la puerta sin soltar una crítica.", {}),
    ("farmacia", "Farmacia", "salud", "la_dehesa", (-22, -141), 14, 13, 1, 6, BLANCO, ["farmacia", "cura"], "Atienden por la ventanita. El timbre suena, pero nadie sabe dónde.", {}),
    ("zoco", "Zoco", "mall", "la_dehesa", (-28, -62), 42, 32, 4, 9, NARANJO, ["refugio", "atajo"], "El teatro anuncia la obra 'Voy saliendo', con tres horas de duración.", {"locales": [{"nombre": "Teatro Zoco", "tipo": "teatro"}]}),
    ("portal", "Portal La Dehesa", "mall", "la_dehesa", (72, -66), 58, 46, 40, 14, CREMA, ["compra", "refugio"], "Tienda de disfraces gigante con el gorro de pirata agotado.", {"locales": [{"nombre": "Cine", "tipo": "cine"}, {"nombre": "Disfraces", "tipo": "tienda"}]}),
    ("jumbo_portal", "Jumbo", "supermercado", "malbec", (76, -8), 44, 20, 1.5, 8, "#4c8a5a", ["compra"], "Un auto mal estacionado se va solo: lo dejaron sin freno de mano.", {}),
    ("la_petro", "La petro", "bencinera", "la_dehesa", (24, -4.8), 24, 24, 0.5, 5, "#3f7f6a", ["compra", "uber"], "Al entrar suena el chat: 'estoy en la petro, ¿alguien quiere algo?' y todos piden a la vez.", {}),
    ("copec_dehesa", "Copec Av. La Dehesa", "bencinera", "la_dehesa", (-24, -27.4), 26, 24, 0.5, 5, "#d06a3c", ["compra"], "Prato la llama 'mi despensa'.", {}),
    ("copec_pronto", "Pronto Copec", "bencinera", "la_dehesa", (-28, -218), 28, 26, 0.5, 5, "#d06a3c", ["compra", "cura"], "Cartel: 'esta no es la copec, es la otra'. Si citas al grupo acá, llegan a la de Los Trapenses.", {}),
    ("burger_king", "Burger King", "comida", "el_rodeo", (-66, -212), 22, 18, 1.5, 6, "#c98a3d", ["cura", "compra"], "El baño pide clave y nadie la tiene. Hay que preguntarla en el chat.", {}),
    ("flannerys", "Flannery's", "bar", "la_dehesa", (-26, -248), 20, 16, 1, 8, "#2f5d4c", ["cura", "llaves"], "Si Lillo pasa cerca dice '¿Flannery's?', sin importar la hora.", {}),
    ("mampato", "Mampato", "diversiones", "la_dehesa", (-40, 110), 32, 44, 3, 4, "#d9a441", ["evento", "atajo"], "Juegos apagados. El carrusel parte solo cuando nadie lo mira.", {"construccion": False}),
    ("padel", "Canchas de San Lucas", "deporte", "san_lucas", (84, 112), 34, 26, 2, 4, "#3f7fa8", ["evento", "apuesta"], "Hay una pelota arriba del techo desde el verano pasado.", {"construccion": False}),
    ("comisaria", "Comisaría", "pacos", "lo_barnechea", (188, 48), 24, 18, 1, 7, "#5e7d5a", ["peligro", "llaves"], "Objetos perdidos: tres llaves, un zapato y una lista de invitados.", {}),
    ("parroquia_pueblo", "Parroquia del pueblo", "iglesia", "lo_barnechea", (226, 46), 16, 24, 2, 12, CREMA, ["refugio"], "Las campanas dan la hora cinco minutos después.", {}),
    ("funicular", "Funicular del Cerro 18", "hito", "lo_barnechea", (222, -34), 10, 14, 1, 6, NARANJO, ["atajo"], "Sale 'en cinco minutos' desde hace años.", {}),
    ("medialuna", "Medialuna", "deporte", "labbe", (292, 158), 44, 44, 4, 4, "#b08a5c", ["evento", "apuesta"], "Un huaso ensaya solo, sin caballo.", {"construccion": False}),
    # --- CDA y Délano
    ("cda", "CDA (Alumni)", "deporte", "el_puente", (-124, -204), 26, 15, 1.5, 7, "#2f4f7a", ["llaves", "evento"], "Cartel que explica que 'la C es de Complejo'. En la reja, citación a entrenar a las 7 am.", {}),
    ("cancha_cda", "Cancha del CDA", "deporte", "el_puente", (-128, -262), 66, 40, 2, 1, "#5f9a5a", ["evento", "apuesta"], "Prato entrena. El resto mira desde la reja.", {"construccion": False}),
    ("clinica", "Clínica", "salud", "delano", (-134, -146), 38, 26, 3, 15, BLANCO, ["cura"], "", {}),
    ("pumptrack", "Pumptrack", "deporte", "delano", (-206, -186), 40, 24, 2, 2, "#b08a5c", ["evento", "atajo"], "Cartel: 'solo para niños'. Está lleno de adultos.", {"construccion": False}),
    ("selvatik", "Selvatik (ex Monseñor)", "disco", "delano", (-280, -84), 32, 24, 2, 10, "#4b5d3a", ["peligro", "uber"], "El nombre viejo asoma bajo el letrero nuevo. En la puerta: 'solo con lista'.", {"locales": [{"nombre": "Sportlife", "tipo": "deporte", "gag": "Van al gimnasio y suben en ascensor."}]}),
    ("streat", "Streat Burger", "comida", "delano", (-314, -78), 16, 16, 1.5, 6, "#33363b", ["cura", "atajo"], "Encuesta en la vitrina: 'me banco al Streat' 4, el resto 0. La puerta de atrás da al Vivo.", {}),
    ("vivo", "Mall Vivo", "mall", "delano", (-344, -60), 40, 38, 3.5, 14, "#a8b3bd", ["compra", "refugio", "uber"], "Afiche de la 'disco del Vivo', con duda de si es en la tienda de Lego.", {"locales": [{"nombre": "La Birra", "tipo": "comida", "gag": "Letrero 'próximamente' que lleva meses."}]}),
    ("brunapoli", "Brunapoli", "comida", "delano", (-370, 0), 16, 14, 1.5, 6, "#a8483f", ["cura"], "El horno sigue prendido. Nadie sabe quién lo cuida.", {}),
    # --- Los Trapenses
    ("copec_trapenses", "LA Copec", "bencinera", "los_trapenses", (-350, -146), 30, 26, 0.5, 5, "#e07b39", ["compra", "cura", "uber"], "Completos de bajón y la caja más lenta del mundo. Aceite de oliva en oferta. Beals se come el tuyo si lo dejas en la barra.", {}),
    ("teclados", "Teclados", "bar", "los_trapenses", (-348, -178), 14, 12, 1, 5, "#5b5f66", ["hito"], "Local a oscuras con el cartel 'cerró' y un monito esperando mesa.", {}),
    ("shell_trapenses", "Shell Los Trapenses", "bencinera", "los_trapenses", (-302, -218), 22, 20, 0.5, 5, "#d9b13b", ["compra"], "Vacía: están todos en la copec.", {}),
    ("paseo_trapenses", "Paseo Los Trapenses", "mall", "los_trapenses", (-296, -274), 58, 32, 2, 12, "#d8c7a3", ["compra", "refugio"], "Cartelera de cine con películas inventadas sobre el grupo.", {"locales": [{"nombre": "Holy Bread", "tipo": "comida", "gag": "Luz divina sobre el sándwich de la vitrina."}, {"nombre": "Cine", "tipo": "cine"}, {"nombre": "Jumbo", "tipo": "supermercado"}]}),
    ("cerro", "El cerro (Parque Piñera)", "parque", "sendero_cerro", (-204, -288), 12, 12, 0, 3, VERDE, ["mirador", "banca", "evento"], "El celular vibra con '¿cerro ahora?' en el peor momento. Encuesta: sí 12, no 0.", {"construccion": False, "centro": True}),
    ("rotonda", "Rotonda Los Trapenses", "hito", "los_trapenses", (-335, -512), 14, 14, 0, 1, "#5f9a5a", ["evento"], "Velas prendidas y nadie presente. Si interactúas, manda '¿velatón ahora?' al chat.", {"construccion": False, "centro": True}),
    ("santa_teresita_iglesia", "Santa Teresita", "iglesia", "larrain_cotapos", (-122, -390), 18, 24, 2, 13, CREMA, ["refugio"], "Letrero en la puerta: 'silencio, vecina despierta'.", {}),
    ("santuario", "El Santuario", "deporte", "pie_andino", (-408, -512), 34, 26, 2, 4, "#3f7fa8", ["evento", "cura", "apuesta"], "Tres monitos en la cancha gritan 'falta uno'. Al lado, un food truck de smash con la parrilla prendida.", {"construccion": False}),
    # --- Norte
    ("domos", "Domos La Dehesa", "disco", "la_dehesa", (-68, -588), 34, 40, 3, 8, "#d5d2c4", ["evento"], "Música lejana. Cuando te acercas, se apaga.", {"construccion": False}),
    ("shell_pie_andino", "Shell y Upa", "bencinera", "la_dehesa", (0, -572), 26, 22, 0.5, 5, "#d9b13b", ["compra"], "Cartel 'abierto en la noche' con un signo de pregunta escrito a mano.", {}),
    ("pie_andino_mall", "Mall Pie Andino", "mall", "pie_andino", (58, -540), 50, 32, 3, 10, "#a8b3bd", ["compra", "uber"], "El Jumbo y el Líder se miran de frente. Nadie saluda.", {"locales": [{"nombre": "Jumbo", "tipo": "supermercado"}, {"nombre": "Líder", "tipo": "supermercado"}]}),
    # --- Ribera sur y oriente
    ("lider", "Líder Puente Nuevo", "supermercado", "la_dehesa", (-28, 324), 32, 32, 1, 9, "#4a78a8", ["compra", "cura"], "Un carro solitario cruza el estacionamiento. Es Beals.", {}),
    ("canchas_puente", "Canchas Puente Nuevo", "deporte", "costanera", (56, 266), 46, 21, 1.5, 1, "#5f9a5a", ["evento"], "El marcador quedó pegado en la semifinal de Abdo.", {"construccion": False}),
    ("mall_sport", "Mall Sport", "mall", "las_condes", (252, 344), 64, 40, 3, 13, "#7f8c99", ["refugio"], "El mapa del mall tiene todas las flechas apuntando a Salvaje.", {"locales": [{"nombre": "Karting", "tipo": "deporte", "gag": "Tabla de tiempos donde todos reclaman que su auto era el más lento."}, {"nombre": "Pista de hielo", "tipo": "deporte"}]}),
    ("salvaje", "Salvaje", "disco", "las_condes", (196, 342), 20, 20, 2, 9, "#8a4b2f", ["peligro", "uber"], "Dos monitos discuten Salvaje contra One toda la noche, sin ir a ninguna.", {}),
    ("teatro_alicia", "Teatro Alicia", "disco", "labbe", (372, 148), 24, 18, 1, 9, "#7d3f4f", ["peligro"], "Marquesina con el show 'Los que no quedaron en lista'.", {}),
    ("terraza_arrayan", "Terraza Arrayán", "disco", "san_enrique", (392, 343), 26, 18, 1, 7, NARANJO, ["evento"], "El afiche siempre dice que la fiesta es 'el próximo sábado'.", {}),
    ("campus", "Campus San Carlos", "colegio", "san_carlos", (240, 526), 56, 44, 8, 13, CREMA, ["refugio"], "Pizarrón: 'mañana hay clase a las 8:30'.", {}),
    ("estadio", "Estadio San Carlos", "deporte", "el_alba", (296, 474), 46, 30, 2, 2, "#5f9a5a", ["evento"], "Los goles se escuchan desde la casa de Tala.", {"construccion": False}),
    ("one", "One (ex Casa Piedra)", "disco", "costanera", (-463, 360), 36, 24, 1.5, 10, "#2f3e52", ["peligro", "uber"], "Cartel: 'Casa Piedra se cambió, para evitar confusiones'. Abdo jura que queda en la casa de Lillo.", {}),
    ("borderio", "BordeRío", "comida", "costanera", (-429, 338), 28, 18, 2, 7, "#8c6a4f", ["cura"], "Mesas reservadas para las 21:00. De ayer.", {}),
    ("casa_costanera", "Casa Costanera", "mall", "nueva_costanera", (-470, 419), 17, 18, 0.5, 12, "#c7bfae", ["refugio"], "Cartel: 'venga arreglado, es una pasarela'.", {}),
    ("alto_las_condes", "Alto Las Condes", "mall", "las_condes", (-250, 476), 50, 24, 1.5, 14, "#b9ada0", ["refugio"], "El estacionamiento tiene más pisos que el mall.", {}),
    ("apumanque", "Apumanque", "mall", "apoquindo", (-340, 578), 48, 24, 1.5, 12, NARANJO, ["refugio", "uber"], "Placa: 'Beals llegó hasta acá caminando'.", {}),
    # --- Paradas chicas en las rutas largas (inventadas)
    ("minimarket_huinganal", "Minimarket La Última", "tienda", "huinganal", (206, -318), 14, 11, 1, 5, NARANJO, ["compra", "cura", "uber"], "'La última y nos vamos', dice el letrero. Lo dice hace años.", {}),
    ("kiosco_santa_blanca", "Kiosco Santa Blanca", "tienda", "santa_blanca", (-230, 34), 6, 5, 0.6, 3.4, "#c9a13b", ["compra", "llaves"], "Guarda cosas perdidas en una caja de zapatos. Los zapatos también son perdidos.", {}),
    ("carrito_tia", "Carrito de la tía", "comida", "santa_maria", (-341, 220), 7, 4, 0.6, 3.2, ROJO, ["cura", "compra"], "Completo italiano a cualquier hora. La tía te dice 'mijito' y te da servilletas de más.", {}),
    ("quincho_estero", "Quincho vecinal", "parque", "santa_blanca", (-214, 150), 16, 11, 2, 4, "#a8794f", ["refugio", "llaves"], "Se llueve por un solo lado: justo donde están sentados.", {}),
    ("farmacia_turno", "Farmacia de turno", "salud", "las_condes", (-104, 384), 14, 12, 1.5, 6, BLANCO, ["farmacia", "cura"], "Está de turno, pero el que atiende no sabe de qué.", {}),
    ("lavanderia", "Lavandería 24 horas", "tienda", "san_francisco", (22, 446), 14, 11, 1, 5, CELESTE, ["llaves", "refugio"], "Da vueltas un solo calcetín. Adentro de la máquina suena algo como llaves.", {}),
    ("obra", "La obra eterna", "obra", "el_puente", (-126, -318), 30, 28, 1.5, 9, "#c98a3d", ["refugio", "atajo"], "Cartel: 'entrega inmediata', con fecha de hace tres años.", {"construccion": False}),
    ("los_dominicos", "Metro Los Dominicos", "metro", "apoquindo", (-216, 530), 22, 14, 3, 5, CELESTE, ["uber", "banca"], "Tala lleva acá desde las 5 am esperando el Uber.", {}),
]
# Lugares fijos: si falta uno, la validación falla.
LUGARES_PEDIDOS = ["candelaria", "liquidos", "mcdonalds", "wendys", "copec_trapenses", "copec_pronto", "copec_dehesa", "la_petro", "cda", "cerro", "vivo", "selvatik", "streat", "brunapoli",
                   "one", "burger_king", "flannerys", "portal", "jumbo_portal", "zoco", "paseo_trapenses", "shell_trapenses", "terraza_arrayan", "mall_sport", "lider", "borderio",
                   "casa_costanera", "apumanque", "alto_las_condes", "los_dominicos", "clinica", "farmacia", "pumptrack", "domos", "rotonda", "comisaria", "teatro_alicia", "santuario"]

# Casas: apodo, calle, punto aproximado, forma, ancho, fondo, alto, color, gag. Nunca números ni pistas para dar con la casa real.
CASAS = [
    ("Lillo", "playa_de_aro", (-456, 190), "casa", 14, 11, 7, "#d9c7a0", "Fila de zapatos en la entrada y cartel 'no tocar el timbre, llamar'."),
    ("Pepo", "larrain_cotapos", (-56, -444), "casa", 14, 11, 7, "#c9b48f", "La vieja en bata de la esquina reta a quien haga ruido."),
    ("Abdo", "pedro_lira", (-240, -458), "condominio", 15, 11, 7, "#b7c4c9", "Letrero 'Asabdo'. El quincho se llueve y no tiene baño."),
    ("Ian", "de_la_brisa", (368, -262), "casa", 14, 11, 7, "#a9b98f", "La dirección que mandó siempre es la de otra casa."),
    ("Tala", "quebrada_honda", (82, 580), "casa", 14, 11, 7, "#c7a08a", "Toda la cuadra iluminada menos esa casa."),
    ("Pablo", "el_peumo", (234, -516), "casa", 15, 11, 7, "#b9a7c2", "Boleta pegada en la reja: hay que dividirla y nadie se pone."),
    ("Prato", "la_dehesa", (24, -30.6), "torre", 18, 15, 36, "#9db0bf", "Quincho del edificio reservado hasta el próximo año."),
    ("Maluk", "del_corralero", (-384, 196), "casa", 14, 11, 7, "#cbb27e", "Quincho recién estrenado. Está prohibido apoyarse en él."),
    ("Oriol", "las_hualtatas", (-346, 488), "condominio", 14, 11, 7, "#b3bfa5", "Encuesta en la reja: ¿quién abre? Dos votos, los dos de él."),
    ("Valde", "camino_del_corral", (-448, -346), "casa", 14, 11, 7, "#d0a58c", "Marcas de frenada en la entrada."),
    ("Palacios", "plaza_del_corral", (-362, -300), "casa", 13, 10, 7, "#a7bccb", "Cartel: 'sin parrilla hasta nuevo aviso'."),
    ("Risv", "paseo_de_alcala", (-222, -478), "condominio", 15, 11, 7, "#c4b5cf", "Sala de espera en la entrada: 'casa Risv, waiting room'."),
    ("Tuto", "del_yunque", (246, -358), "casa", 14, 11, 7, "#bcae86", "Desde acá se ve la banca de Abdo. Nadie habla del tema."),
]
# Sin calle conocida: el sitio es inventado y en el juego la calle se muestra como "por confirmar"
CASAS_SIN_CALLE = [
    ("Jadre", "el_parque", (-300, -362), "casa", 14, 11, 7, "#b9c2a4", "El timbre suena en toda la cuadra, menos adentro."),
    ("Pedro", "del_sol", (250, -236), "casa", 14, 11, 7, "#c8b18f", "Los fines de semana llega gente buscando otra dirección."),
    ("Pascal", "tengan_ojo", (84, -428), "casa", 16, 11, 7, "#a8b8c6", "Dos camas y un juego de llaves. Siempre lo tiene el otro."),
    ("Beals", "paseo_del_aguila", (-256, -566), "casa", 14, 11, 7, "#c2a98e", "La luz del living está prendida desde el jueves."),
    ("Facuse", "cinco_minutos", (-46, -316), "casa", 14, 11, 7, "#b5a3b0", "El citófono contesta y corta."),
    ("Ilabaca", "santa_teresita", (-340, 118), "casa", 14, 11, 7, "#a9bba0", "Pasto perfecto y un cartel: 'no pisar, en serio'."),
    ("Kevin", "camino_real", (-404, -236), "casa", 14, 11, 7, "#cdb79a", "Tres felpudos. La llave no está debajo de ninguno."),
    ("Cleme", "pedro_lira", (-186, -388), "casa", 14, 11, 7, "#b0b7c0", "Portón automático: abre cuando quiere."),
]
CONVIVEN = {"Pascal": ["Pascal", "Camilo"]}  # comparten casa
AFUERA = [("Vicho", "salida_chicureo", "Chicureo", "Vive tan lejos que el Uber pide colación."), ("Tfer", "salida_apoquindo", "Escuela Militar", "Para allá solo se llega en Uber, y si el Uber quiere.")]  # viven fuera del mapa
CASAS_POR_CONFIRMAR = [a for c in CASAS_SIN_CALLE for a in CONVIVEN.get(c[0], [c[0]])]
AMIGOS = 24
RANGO_CASAS = (400, 1250)  # metros del juego por calle desde Candelaria
MINIMO_CASA = {"Prato": 100}  # excepción pedida: queda a la vuelta de la disco y el juego debe compensarlo (campo "cerca")
CASAS_FIJAS = {"Lillo": "playa_de_aro", "Pepo": "larrain_cotapos", "Abdo": "pedro_lira", "Ian": "de_la_brisa", "Tala": "quebrada_honda", "Prato": "la_dehesa"}  # no cambiarlas de calle

# Sectores donde a pie no se entra: solo en auto, por la caseta. id, nombre, contorno, casas, gag
ZONAS_UBER = [
    ("zona_playa_de_aro", "Sector Playa de Aro", [(-489, 150), (-440, 126), (-404, 126), (-396, 140), (-396, 180), (-368, 180), (-368, 227), (-388, 237), (-412, 240), (-440, 240), (-489, 236)], ("Lillo", "Maluk"), "'¿A qué casa va?' 'A la del Lillo.' 'No está en la lista.'"),
    ("zona_quebrada_honda", "Sector Quebrada Honda", [(-14, 514), (40, 514), (70, 522), (132, 513), (168, 510), (178, 524), (178, 600), (-14, 600)], ("Tala",), "El guardia anota la patente, el nombre y el signo zodiacal."),
    ("zona_las_hualtatas", "Sector Las Hualtatas", [(-386, 449), (-308, 433), (-306, 470), (-300, 497), (-386, 506)], ("Oriol",), "Peatones no, por instrucción. ¿De quién? De la instrucción."),
]

# Bancas: id, nombre, punto, rumbo, gag
BANCAS = [
    ("banca_abdo", "La banca de Abdo", "huinganal", (178, -350), "Te sientas a descansar y despiertas en otro punto. Teoría oficial: hay una micro directa.", True),
    ("banca_dominicos", "La banca de Tala", "apoquindo", (-196, 538), "Uber a 4 minutos. Desde hace dos horas.", False),
    ("banca_cerro", "Banca del mirador", None, (-198, -292), "Se ve todo el pueblo. También se ve lo que falta para llegar.", False),
    ("banca_pataguas", "Banca de Las Pataguas", None, (-296, -140), "", False),
    ("banca_corral", "Banca de la plaza", None, (-400, -300), "", False),
    ("banca_san_enrique", "Banca de San Enrique", None, (402, 292), "", False),
    ("banca_estero", "Banca del estero", None, (-190, 150), "", False),
    ("banca_placita", "Banca de la placita", None, (60, 46.5), "La ampolleta del poste se quemó en marzo.", False),
    ("banca_placita_fondo", "Banca del fondo", None, (65, 46.5), "Coja de una pata. Igual sirve.", False),
    ("banca_placita_muro", "Banca del muro", None, (65, 37.5), "Alguien dejó media bebida. Nadie la toca.", False),
    ("banca_ribera", "Banca de la ribera", None, (76, 184), "", False),
]

# Salidas del mapa: id, nombre, calle, punto, amigo, gag
SALIDAS = [
    ("salida_chicureo", "Chicureo", "pie_andino", (-488, -598), "Vicho", "Vicho vive para allá. Dice que está a cinco minutos."),
    ("salida_ecuestre", "Club Ecuestre", "la_dehesa", (-36, -612), "", "Estimados socios: piscinas cerradas por viento."),
    ("salida_valle_escondido", "Valle Escondido", "pie_andino", (345, -372), "", "Tan escondido que el GPS se rinde."),
    ("salida_farellones", "Farellones", "farellones", (464, 270), "", "40 curvas. Con curadera cuentan el doble."),
    ("salida_san_carlos", "San Carlos", "san_carlos", (196, 600), "", "Fiesta de año nuevo: solo 40 minutos de trekking."),
    ("salida_apoquindo", "Escuela Militar", "apoquindo", (-488, 550), "Tfer", "Si llegas caminando, cuenta como hazaña."),
    ("salida_vitacura", "Vitacura poniente", "vitacura", (-488, 453), "", "Ramen sí, estacionamiento no."),
    ("salida_santa_maria", "Costanera Norte", "santa_maria", (-488, 284), "", "Prohibido peatones. Prohibido monitos."),
]

# Eventos: id, nombre, tipo, calle (o None), punto, radio, modificador del juego (si existe), gag
EVENTOS = [
    ("velaton", "Velatón", "broma", None, (-335, -512), 16, "Velaton", "'¿Velatón ahora?' Alguien responde: 'no hay huevos'."),
    ("lomo_trapenses", "Lomo de toro gigante", "lomo_de_toro", "los_trapenses", (-324, -172), 7, "", "Si lo pasas corriendo, el monito sale volando. Aviso municipal: vienen más."),
    ("lomo_rodeo", "Lomo de toro triple", "lomo_de_toro", "el_rodeo", (-34, -188), 9, "", "Son tres. El tercero nadie lo ve venir."),
    ("lomo_larrain_1", "Lomo de toro nuevo", "lomo_de_toro", "larrain_cotapos", (-106, -412), 5, "", "Ayer no estaba."),
    ("lomo_larrain_2", "Lomo de toro más nuevo", "lomo_de_toro", "larrain_cotapos", (14, -412), 5, "", "Este tampoco."),
    ("camara_trapenses", "Cámara de velocidad", "camara", "los_trapenses", (-338, -300), 14, "", "Saca foto con flash al que pasa corriendo y la manda al chat."),
    ("alcotest", "Alcotest", "pacos", "delano", (-344, -98), 18, "ControlPacos", "Los miran pasar y los felicitan por volver caminando."),
    ("radar_dehesa", "Pacos pistoleando", "pacos", "la_dehesa", (-8, -172), 16, "ControlPacos", "Aviso de Palacios al chat: 'pa que tengan ojo'."),
    ("vieja_en_bata", "La vieja en bata", "npc", "larrain_cotapos", (-34, -426), 18, "", "Reta a cualquiera que haga ruido cerca de la casa del Pepo."),
    ("partido_cda", "Partido en el CDA", "evento", None, (-128, -262), 36, "PartidoCDA", "Tercer tiempo eterno: la calle El Puente se llena."),
    ("corte_santa_teresita", "Cerrado Santa Teresita", "corte", "santa_teresita", (-318, 107), 12, "", "Aparece al azar. Noob el que se va por Gran Vía."),
    ("pendiente_santa_teresita", "La bajada", "pendiente", "santa_teresita", (-290, 150), 30, "", "Los monitos toman vuelo solos. Valde, más que nadie."),
    ("micro_fantasma", "Micro directa al Huinganal", "broma", "huinganal", (204, -540), 8, "", "El paradero existe. La micro, no."),
    ("furgon_copec", "Furgón de vuelta", "broma", None, (-368, -164), 6, "", "Lista de vuelta imposible de entender."),
    ("quiltros_barnechea", "Quiltros del pueblo", "animales", "lo_barnechea", (206, 104), 22, "Quiltros", "Te siguen hasta la casa si llevas un completo."),
    ("choque_bandejon", "Choque en el bandejón", "choque", None, (12.6, -152), 8, "", "Un auto arriba del pasto y un curado que jura que el bandejón se le cruzó."),
    ("vago_esquina", "El vago de la esquina", "npc", "la_dehesa", (9, 70.5), 7, "", "Ofrece barato y no da boleta. Puede ser puro orégano."),
    ("vende_mota", "Hacer mano", "npc", None, (57.5, 41), 9, "", "La plata va en el saludo. Ojo con el segurito, que mira para acá."),
    ("uber_candelaria", "Uber de Candelaria", "uber", "la_dehesa", (-8, 60), 8, "UberCaro", "Tarifa dinámica: el precio sube mientras lo miras."),
]

EVENTOS_PEDIDOS = ["uber_candelaria", "vieja_en_bata", "choque_bandejon", "vago_esquina", "vende_mota"]
# Rincones oscuros donde también puede aparecer el evento: cada noche el juego elige uno
OTROS_PUNTOS = {"vende_mota": [(-52, -142), (108, -80), (-96, -352)]}

# Bandejones: id, nombre, punto adentro (el contorno es la isla de pasto que dejan las calles), calle, letrero
BANDEJONES = [("bandejon_mcdo", "Bandejón del McDo", (12.6, -152), "la_dehesa", "NO ESTACIONAR EN EL BANDEJÓN")]
HUECO_CHOQUE = (6.4, 9.0)  # ancho y largo sin nada, para el auto chocado

# Afiches de lugares que quedan fuera del mapa: texto, punto
AFICHES = [
    ("Teatro C: 'Sábado, techno. El otro sábado, también techno'", (53, 34)), ("Amanda: '¿Dónde queda Amanda?'", (53, 60)),
    ("Bosque Luz: 'Furgón de vuelta a la copec'", (-49, -120)), ("Sala Gente: 'Si no hay Monseñor, ven acá'", (-55, -40)),
    ("La ICE: 'Tú sabes dónde es'", (111, -70)), ("Kintaro: 'Ramen sí, estacionamiento no'", (111, -30)),
]
PARADEROS = [("la_dehesa", (-10, 34)), ("la_dehesa", (10, -106)), ("la_dehesa", (-14, -300)), ("los_trapenses", (-338, -240)), ("pie_andino", (-240, -526)), ("huinganal", (204, -536)),
             ("arteaga", (164, 116)), ("las_condes", (84, 352)), ("vitacura", (-262, 388)), ("apoquindo", (-300, 565)), ("costanera", (-180, 312)), ("el_rodeo", (170, -178)), ("santa_maria", (-330, 222))]
# estacionamientos: id, calle, punto, ancho, fondo, retiro
ESTACIONAMIENTOS = [("est_portal", "la_dehesa", (28, -72.2), 54, 34, 2), ("est_vivo", "el_tranque", (-330, -10), 52, 24, 2),
                    ("est_mall_sport", "las_condes", (318, 326), 40, 34, 3), ("est_pie_andino", "pie_andino", (112, -506), 34, 26, 3), ("est_ribera", "costanera", (-366, 336), 34, 20, 2),
                    ("est_candelaria", "robles", (82, 62), 34, 24, 1.5), ("est_apumanque", "apoquindo", (-392, 576), 34, 20, 2)]

# Barrios: id, nombre, etiqueta, estilo de relleno, anclas (cada punto del mapa es del barrio con el ancla más cercana)
BARRIOS = [
    ("centro", "Centro La Dehesa", (34, 126), "centro", [(0, -150), (0, -60), (60, -30), (-50, -60), (30, 50), (-40, 50), (90, 40), (90, -140), (0, 110), (110, -60), (-40, -230)]),
    ("pueblo", "Pueblo Lo Barnechea", (184, -30), "pueblo", [(186, -140), (186, -40), (186, 50), (190, 110), (240, 0), (230, -170), (120, 112), (240, 110)]),
    ("trapenses", "Los Trapenses", (-392, -350), "barrio", [(-350, -330), (-420, -330), (-360, -240), (-420, -420), (-300, -420), (-370, -160)]),
    ("vivo", "El Vivo", (-300, -30), "centro", [(-330, -50), (-280, -60), (-350, 0)]),
    ("rotonda_norte", "Pie Andino", (-150, -560), "barrio", [(-310, -560), (-420, -500), (-180, -560), (-60, -560), (40, -540), (30, -460)]),
    ("alcala", "Pedro Lira y Alcalá", (-120, -440), "barrio", [(-240, -460), (-120, -440), (-60, -380), (-100, -350), (-40, -340)]),
    ("cda", "El Puente", (-70, -300), "barrio", [(-90, -240), (-150, -140), (-180, -100), (-120, -60), (-130, -310), (-200, -290), (-60, -290)]),
    ("santa_blanca", "Santa Blanca", (-200, 90), "barrio", [(-210, 60), (-280, 80), (-190, 140), (-320, 60), (-130, 100), (-300, 160)]),
    ("huinganal", "El Huinganal", (300, -250), "parcelas", [(230, -300), (300, -280), (170, -460), (250, -440), (330, -400), (130, -300), (250, -230), (340, -240)]),
    ("manquehue", "Santa María de Manquehue", (-436, 96), "barrio", [(-450, 220), (-400, 200), (-340, 200), (-400, 110)]),
    ("vitacura", "Vitacura", (-352, 376), "deptos", [(-440, 420), (-340, 380), (-260, 360), (-340, 440), (-440, 480), (-250, 430)]),
    ("las_condes", "Las Condes", (-90, 480), "deptos", [(-330, 530), (-240, 520), (-120, 480), (-40, 440), (-100, 360), (-160, 350), (-440, 580), (60, 320)]),
    ("san_carlos", "San Carlos de Apoquindo", (318, 516), "barrio", [(60, 400), (140, 400), (100, 520), (40, 460), (240, 440), (-40, 560), (250, 400), (140, 580)]),
    ("arrayan", "El Arrayán", (420, 236), "pueblo", [(400, 300), (440, 240), (330, 330), (340, 170), (370, 240)]),
]
ESTILOS = {
    "centro": dict(ancho=(10, 19), fondo=(11, 16), pisos=(2, 5), retiro=0.3, hueco=0.05, callejon=0.16, lote=False),
    "pueblo": dict(ancho=(7, 12), fondo=(8, 12), pisos=(1, 2), retiro=0.3, hueco=0.05, callejon=0.14, lote=False),
    "barrio": dict(ancho=(17, 22), fondo=(19, 23), pisos=(1, 2), casa=(10, 13.5), casa_f=(8, 10), lote=True),
    "parcelas": dict(ancho=(22, 28), fondo=(22, 27), pisos=(1, 2), casa=(12, 16), casa_f=(9, 11), lote=True),
    "deptos": dict(ancho=(16, 24), fondo=(12, 16), pisos=(3, 7), retiro=3.5, hueco=5.5, callejon=0.0, lote=False),
}
FACHADAS = {
    "centro": [VERDE, CELESTE, NARANJO, ROJO, CREMA, "#d8c7a3", "#8a9a86", "#a7867a"],
    "pueblo": ["#c97f5e", "#d9b26a", "#8fb0a6", "#c9d0c0", "#b7675f", "#7f9bb5", CREMA],
    "barrio": [CREMA, "#d8cdb6", "#cfc4b2", "#c8b69a", "#dcd6cb", "#bfae98"],
    "parcelas": ["#cfc0a3", "#b99f7f", "#d8cdb6", "#a89478", "#dcd6cb"],
    "deptos": ["#c9c4ba", "#b8b2a6", CELESTE, "#d5c9b2", "#9fa9ad", NARANJO],
}
TECHOS = {"centro": ["#9aa0a3", "#868d92", "#b0aca2", "#7a8288"], "pueblo": ["#a5583f", "#b56a48", "#8d4c3a", "#7e8488"], "barrio": ["#8a5a48", "#74594f", "#5f676d", "#9a6a52", "#6d5a50"],
          "parcelas": ["#6f5a4c", "#5c646a", "#875a46", "#4f5b55"], "deptos": ["#a9a79f", "#8f9599", "#bdb8ac"]}
# Lo que distingue a cada barrio de casas (pisa lo de ESTILOS, FACHADAS y TECHOS). en_obra = proporción de casas a medio construir
VARIANTES = {
    "trapenses": dict(fachadas=["#ece4d3", "#e6dcc6", "#efe9dc"], techos=["#565c63", "#4e545b"], formas=["cuatro_aguas"], muros=["muro"], muro_color=["#e9dfca"], muro_alto=(2.3, 2.4), pisos=(2, 2), arboles=["redondo", "arbusto"]),
    "rotonda_norte": dict(fachadas=["#dfe2e1", "#cfd4d5", "#b9bfc2", "#e8e3d8"], techos=["#6c757c", "#828a90", "#5d666d"], formas=["dos_aguas", "plano"], muros=["reja", "reja", "muro"], muro_color=["#c3c5c4"], en_obra=0.2, arboles=["arbusto", "alamo"]),
    "alcala": dict(fachadas=["#b9674a", "#c27a57", "#d9b08a", "#a9583f"], techos=["#b4563a", "#c0643f", "#a34d36"], formas=["cuatro_aguas", "dos_aguas"], muros=["muro"], muro_color=["#b9674a", "#c98a66"], muro_alto=(1.7, 2.1), arboles=["redondo", "palmera"]),
    "cda": dict(fachadas=["#c9b48f", "#a98d68", "#d8cdb6"], techos=["#5b4636", "#4f5b45", "#665040"], formas=["dos_aguas"], muros=["seto", "seto", "reja"], arboles=["pino", "redondo"]),
    "santa_blanca": dict(ancho=(11, 13), fondo=(18, 20), casa=(8.4, 9.6), casa_f=(8.2, 9.6), fachadas=["#e0a458", "#7fa7b8", "#c9705c", "#9fb77f", "#e3cf8a", "#b58fb0"], techos=["#8a5a48", "#74594f", "#6d5a50"], formas=["dos_aguas"],
                         muros=["reja"], muro_alto=(1.5, 1.7), arboles=["redondo", "arbusto"]),
    "manquehue": dict(ancho=(20, 25), fondo=(20, 24), casa=(13, 16), casa_f=(9, 11), fachadas=["#f3f2ee", "#e9ebec", "#dfe3e4"], techos=["#e2e3e1", "#cfd3d4", "#b9bfc2"], formas=["plano"], muros=["muro"], muro_color=["#8f8d88", "#9a958c"], muro_alto=(2.0, 2.4), arboles=["palmera", "redondo"]),
    "san_carlos": dict(ancho=(22, 27), fondo=(21, 24), casa=(13, 17), casa_f=(9, 11), fachadas=["#d8cdb6", "#cfc4b2", "#bfae98", "#e2d9c4"], techos=["#7a4a3c", "#5f676d", "#6b4437"], formas=["cuatro_aguas"], muros=["seto"], muro_alto=(2.2, 2.5), arboles=["redondo", "alamo"]),
}
# Manzanas del centro con el interior pavimentado (patio de carga): un punto dentro de cada una
PATIOS = [("patio_candelaria", (44, 66)), ("patio_portal", (104, -20)), ("patio_zoco", (-56, -30)), ("patio_mcdo", (100, -150)), ("patio_candil", (-20, 48)), ("patio_vivo", (-300, -36))]
CALLEJONES_CENTRO = ("callejon_candelaria", "callejon_wendys", "callejon_portal", "callejon_zoco")  # van entre muros por los dos lados
PASADIZOS = ("pasadizo_sol", "pasadizo_alcala", "pasadizo_vitacura", "pasadizo_condes", "callejon_teresita", "pasadizo_pedro_lira")  # con muro donde no haya una casa
COLOR_AUTO = ["#d9d9d6", "#2f3640", "#8b2f35", "#38618c", "#b9bcc0", "#e2c044", "#4d6b57", "#f1efe9", "#6e737a"]

# =====================================================================================
# PARTE 2 · GEOMETRÍA
# =====================================================================================
azar = random.Random(SEMILLA)
MARCO = box(*LIMITES)


def r1(v): return round(float(v), 2) + 0.0
def pt(p): return [r1(p[0]), r1(p[1])]
def frente(rot): a = math.radians(rot); return math.sin(a), -math.cos(a)
def lado(rot): a = math.radians(rot); return math.cos(a), math.sin(a)
def rumbo(dx, dz): return round(math.degrees(math.atan2(dx, -dz)) % 360, 1) % 360


def rect(cx, cz, w, d, rot):
    (tx, tz), (fx, fz) = lado(rot), frente(rot)
    return Polygon([(cx + tx * w / 2 * a + fx * d / 2 * b, cz + tz * w / 2 * a + fz * d / 2 * b) for a, b in ((-1, 1), (1, 1), (1, -1), (-1, -1))])


def mover(p, rot, adelante=0.0, derecha=0.0):
    (tx, tz), (fx, fz) = lado(rot), frente(rot)
    return p[0] + fx * adelante + tx * derecha, p[1] + fz * adelante + tz * derecha


def piezas(g):
    if g.is_empty: return []
    if g.geom_type == "Polygon": return [g]
    return [x for x in getattr(g, "geoms", []) if x.geom_type == "Polygon"]


def piezas_punto(g): return [g] if g.geom_type == "Point" and not g.is_empty else [p for p in getattr(g, "geoms", []) if p.geom_type == "Point"]


def piezas_linea(g):
    g = linemerge(g) if g.geom_type == "MultiLineString" else g
    return [g] if g.geom_type == "LineString" else [p for p in getattr(g, "geoms", []) if p.geom_type == "LineString"]


def mayor(g):
    ps = piezas(g)
    return max(ps, key=lambda p: p.area) if ps else Polygon()


def contorno(p, tol=0.6):
    return [pt(c) for c in p.simplify(tol).exterior.coords[:-1]]


def armar_calles():
    """Pega puntas sueltas, mete los cruces como vértices y redondea las curvas sin mover los cruces."""
    crudo = {k: [tuple(map(float, p)) for p in v[2]] for k, v in CALLES.items()}
    for k, ps in crudo.items():
        for i in (0, -1):
            mejor = None
            for o, qs in crudo.items():
                if o == k: continue
                l = LineString(qs); d = l.distance(Point(ps[i]))
                if d < 5 and (mejor is None or d < mejor[0]):
                    q = l.interpolate(l.project(Point(ps[i])))
                    v = min(qs, key=lambda c: math.dist(c, (q.x, q.y)))
                    mejor = (d, v if math.dist(v, (q.x, q.y)) < 4 else (q.x, q.y))
            if mejor: ps[i] = mejor[1]
    lin = {k: LineString(p) for k, p in crudo.items()}
    fijos = {k: [] for k in crudo}
    ks = list(crudo)
    for i, a in enumerate(ks):
        for b in ks[i + 1:]:
            x = lin[a].intersection(lin[b])
            pts = [x] if x.geom_type == "Point" else [g if g.geom_type == "Point" else Point(g.coords[0]) for g in getattr(x, "geoms", [])]
            for e in (0, -1):  # una punta pegada puede quedar a milésimas de la otra línea
                for m, n in ((a, b), (b, a)):
                    p = Point(crudo[m][e])
                    if lin[n].distance(p) < 0.05: pts.append(p)
            for p in pts:
                if not p.is_empty:
                    c = (round(p.x, 2), round(p.y, 2))
                    for m in (a, b):
                        if all(math.dist(c, f) > 0.3 for f in fijos[m]): fijos[m].append(c)
    final = {}
    for k, ps in crudo.items():
        l = lin[k]; cerrada = ps[0] == ps[-1]
        marcas = [(l.project(Point(p)), p, False) for p in ps]
        if cerrada: marcas[-1] = (l.length, ps[-1], False)
        for f in fijos[k]:
            s = l.project(Point(f)); cerca = [i for i, m in enumerate(marcas) if abs(m[0] - s) < 1.2]
            for i in cerca: marcas[i] = (marcas[i][0], f, True)
            if not cerca: marcas.append((s, f, True))
            if cerrada and s < 1: marcas[-1] = (l.length, f, True)
        marcas.sort(key=lambda m: m[0])
        sal = []
        for i, (_, p, fijo) in enumerate(marcas):
            if fijo or i in (0, len(marcas) - 1) or CALLES[k][1] == "callejon": sal.append(p); continue
            a, b = marcas[i - 1][1], marcas[i + 1][1]
            da, db = math.dist(a, p), math.dist(b, p); r = min(16, da * 0.45, db * 0.45)
            if r < 1: sal.append(p); continue
            pa = (p[0] + (a[0] - p[0]) * r / da, p[1] + (a[1] - p[1]) * r / da); pb = (p[0] + (b[0] - p[0]) * r / db, p[1] + (b[1] - p[1]) * r / db)
            for t in (0, 0.25, 0.5, 0.75, 1):
                sal.append(((1 - t) ** 2 * pa[0] + 2 * t * (1 - t) * p[0] + t * t * pb[0], (1 - t) ** 2 * pa[1] + 2 * t * (1 - t) * p[1] + t * t * pb[1]))
        final[k] = [(round(x, 2), round(z, 2)) for x, z in sal]
    return final


TRAZO = armar_calles()
LINEA = {k: LineString(p) for k, p in TRAZO.items()}
MEDIO = {k: ANCHOS[CALLES[k][1]][0] / 2 for k in CALLES}
VEREDA = {k: ANCHOS[CALLES[k][1]][1] for k in CALLES}
ES_CALLE = {k: CALLES[k][1] in RODADAS for k in CALLES}

CIEGAS = {k: [not any(o != k and ES_CALLE[o] and p in TRAZO[o] for o in CALLES) for p in (TRAZO[k][0], TRAZO[k][-1])] for k in CALLES}  # puntas sin salida


def franja(k, medio):
    """Calle con punta redonda solo si no tiene salida. Si remata en otra más angosta, la punta no asoma al otro lado."""
    g = [LINEA[k].buffer(medio[k], cap_style="flat")]
    for p, ciega in zip((TRAZO[k][0], TRAZO[k][-1]), CIEGAS[k]):
        otras = [o for o in CALLES if o != k and ES_CALLE[o] and p in TRAZO[o]]
        g.append(Point(p).buffer(medio[k] if ciega or TRAZO[k][0] == TRAZO[k][-1] else min(medio[k], max(medio[o] for o in otras))))
        if len(otras) == 1 and medio[otras[0]] < medio[k] and p in (TRAZO[otras[0]][0], TRAZO[otras[0]][-1]):  # sigue en una más angosta: se angosta de a poco
            o = LINEA[otras[0]]; q = o.interpolate(14 if o.project(Point(p)) < 1 else o.length - 14); g.append(unary_union([Point(p).buffer(medio[k]), q.buffer(medio[otras[0]])]).convex_hull)
    return unary_union(g)


calzada = unary_union([franja(k, MEDIO) for k in CALLES if ES_CALLE[k]] + [Point(c).buffer(r) for _, c, r in ROTONDAS.values()])
CON_VEREDA = {k: MEDIO[k] + VEREDA[k] for k in CALLES}
borde = unary_union([franja(k, CON_VEREDA) for k in CALLES if ES_CALLE[k]] + [Point(c).buffer(r + 3) for _, c, r in ROTONDAS.values()])
calzada, borde = calzada.buffer(3).buffer(-3), borde.buffer(2).buffer(-2)
atajos = unary_union([LINEA[k].buffer(MEDIO[k], cap_style="flat") for k in CALLES if CALLES[k][1] == "callejon"])
senderos = unary_union([LINEA[k].buffer(MEDIO[k]) for k in CALLES if CALLES[k][1] == "sendero"])

AGUA = {}
for k, (n, t, w, p, _) in AGUA_LINEAS.items(): AGUA[k] = LineString(p).buffer(w / 2, join_style="round").intersection(MARCO.buffer(20))
for k, (n, c, a, b) in LAGUNAS.items():
    f = random.Random(k)
    AGUA[k] = Polygon([(c[0] + a * (1 + f.uniform(-.1, .1)) * math.cos(t * math.pi / 9), c[1] + b * (1 + f.uniform(-.1, .1)) * math.sin(t * math.pi / 9)) for t in range(18)])
agua = unary_union(list(AGUA.values()))
manzanas = piezas(MARCO.difference(borde))
def manzana(p): return next(m for m in manzanas if m.contains(Point(p)))


def tangente(k, s):
    l = LINEA[k]; a, b = l.interpolate(max(0, s - 0.5)), l.interpolate(min(l.length, s + 0.5)); d = math.dist((a.x, a.y), (b.x, b.y)) or 1
    return (b.x - a.x) / d, (b.y - a.y) / d


def junto(k, p, w, d, retiro):
    """Alinea un rectángulo a la calle k por el lado donde cae p. Devuelve centro, rumbo de la fachada y punto en la vereda."""
    l = LINEA[k]; s = l.project(Point(p)); q = l.interpolate(s); nx, nz = p[0] - q.x, p[1] - q.y; m = math.hypot(nx, nz) or 1; nx, nz = nx / m, nz / m
    f = MEDIO[k] + VEREDA[k] + retiro + d / 2
    return (q.x + nx * f, q.y + nz * f), rumbo(-nx, -nz), (q.x + nx * (MEDIO[k] + VEREDA[k] / 2), q.y + nz * (MEDIO[k] + VEREDA[k] / 2))


ANCLAS = [(a, "barrio_" + b[0]) for b in BARRIOS for a in b[4]]
ESTILO = {"barrio_" + b[0]: b[3] for b in BARRIOS}
def barrio_de(x, z): return min(ANCLAS, key=lambda a: (a[0][0] - x) ** 2 + (a[0][1] - z) ** 2)[1]


class Espacio:
    """Rejilla para preguntar rápido si un polígono choca con algo ya puesto."""
    def __init__(self, celda=24): self.c, self.d = celda, defaultdict(list)

    def _celdas(self, g):
        a, b, c, d = g.bounds
        return [(i, j) for i in range(int(a // self.c), int(c // self.c) + 1) for j in range(int(b // self.c), int(d // self.c) + 1)]

    def poner(self, g):
        for p in piezas(g):
            if p.area > 4000:  # las piezas gigantes se trocean para que la rejilla sirva
                for i, j in self._celdas(p):
                    t = p.intersection(box(i * self.c, j * self.c, (i + 1) * self.c, (j + 1) * self.c))
                    if not t.is_empty: self.d[i, j].append(prep(t))
            else:
                q = prep(p)
                for c in self._celdas(p): self.d[c].append(q)

    def libre(self, g): return not any(q.intersects(g) for c in self._celdas(g) for q in self.d.get(c, ()))


# =====================================================================================
# PARTE 3 · ARMADO
# =====================================================================================
def hacer_puentes():
    r = []
    for k in CALLES:
        for a, g in AGUA.items():
            x = LINEA[k].intersection(g)
            for t in ([x] if x.geom_type == "LineString" else list(getattr(x, "geoms", []))):
                if t.is_empty or t.length < 1: continue
                s = LINEA[k].project(t.interpolate(0.5, normalized=True)); c = LINEA[k].interpolate(s); dx, dz = tangente(k, s)
                ancho = 2 * (MEDIO[k] + VEREDA[k])
                # se alarga hasta que las cuatro esquinas pisan tierra firme
                largo = t.length + 4
                while largo < 90 and any(g.distance(Point(e)) < 1.6 for e in rect(c.x, c.y, ancho, largo, rumbo(dx, dz)).exterior.coords): largo += 1
                r.append(dict(id=f"puente_{k}_{a}", nombre=NOMBRES_PUENTES.get((k, a), f"Puente {CALLES[k][0].split(' ', 1)[-1]}"), calle_id=k, agua_id=a, pos=pt((c.x, c.y)), rot=rumbo(dx, dz), ancho=r1(ancho), largo=r1(largo),
                              alto=1.0 if a == "mapocho" else 0.6, baranda=1.0, se_corta=a == "mapocho"))
    return r


def hacer_lugares():
    r = []
    for (i, nombre, tipo, calle, p, w, d, ret, alto, color, fun, gag, ex) in LUGARES:
        if ex.get("centro"): c, rot, acc = p, 180.0, p
        else: c, rot, acc = junto(calle, p, w, d, ret)
        o = dict(id=i, nombre=nombre, tipo=tipo, barrio=barrio_de(*c), calle=CALLES[calle][0], calle_id=calle, pos=pt(c), tam=[w, d], rot=rot, alto=alto, color=color,
                 entrada=pt(mover(c, rot, d / 2)), acceso=pt(acc), construccion=ex.get("construccion", True), funcion=fun[0], funciones=fun, gag=gag)
        for k in ("locales", "antes"):
            if k in ex: o[k] = ex[k]
        r.append(o)
    return r


LOTE = {"casa": (22, 23, 7.5), "condominio": (23, 23, 7.5), "torre": (26, 25, 6)}


def hacer_casas():
    r = []
    for (apodo, calle, p, forma, w, d, alto, color, gag) in CASAS + CASAS_SIN_CALLE:
        lw, ld, jardin = LOTE[forma]; c, rot, acc = junto(calle, p, lw, ld, 0.4)
        casa = mover(c, rot, ld / 2 - jardin - d / 2)
        zona = next((z[0] for z in ZONAS_UBER if apodo in z[3]), ""); nueva = apodo in CASAS_POR_CONFIRMAR
        r.append(dict(id="casa_" + apodo.lower(), apodo=apodo, amigos=CONVIVEN.get(apodo, [apodo]), calle="por confirmar" if nueva else CALLES[calle][0], por_confirmar=nueva, lejos=bool(zona), afuera=False, zona=zona, calle_id=calle, barrio=barrio_de(*c), forma=forma,
                      pos=pt(casa), tam=[w, d], rot=rot, alto=alto, color=color, entrada=pt(mover(casa, rot, d / 2)), reja=pt(mover(c, rot, ld / 2)), acceso=pt(acc),
                      lote=dict(pos=pt(c), tam=[lw, ld], rot=rot), gag=gag))
    return r


def poligono(o): return rect(*o["pos"], *o["tam"], o["rot"])


puentes, lugares, casas = hacer_puentes(), hacer_lugares(), hacer_casas()
plano_puentes = unary_union([rect(*p["pos"], p["ancho"], p["largo"], p["rot"]) for p in puentes])
suelo_lugares = {l["id"]: poligono(l) for l in lugares}
suelo_casas = {c["id"]: poligono(c["lote"]) for c in casas}

# Sectores solo en auto: reja alrededor y, en cada calle que entra, caseta y barrera
zonas_uber, suelo_zonas, cierres = [], {}, {}
for i, nombre, ps, amigos, gag in ZONAS_UBER:
    g = Polygon(ps).intersection(MARCO); entradas = []; suelo_zonas[i] = g
    for k in CALLES:
        for q in piezas_punto(LINEA[k].intersection(g.exterior)):
            s = LINEA[k].project(q); tx, tz = tangente(k, s); a = LINEA[k].interpolate(min(LINEA[k].length, s + 4))
            if g.contains(a): tx, tz = -tx, -tz  # que mire hacia afuera
            rot = rumbo(tx, tz); p = (q.x, q.y)
            entradas.append(dict(id=f"acceso_{i[5:]}_{len(entradas) + 1}", calle=CALLES[k][0], calle_id=k, pos=pt(p), rot=rot, ancho=r1(2 * MEDIO[k]),
                                 caseta=dict(pos=pt(mover(p, rot, -2.4, MEDIO[k] + 1.3)), tam=[2.2, 2.4], rot=rot, alto=2.8), barrera=dict(pos=pt(p), rot=rot, largo=r1(2 * MEDIO[k]))))
    cierres[i] = g.exterior.intersection(MARCO.buffer(-2.5)).difference(unary_union([calzada.buffer(0.5), agua.buffer(1)]))
    zonas_uber.append(dict(id=i, nombre=nombre, contorno=[pt(q) for q in g.exterior.coords[:-1]], casas=["casa_" + a.lower() for a in amigos], calles=[k for k in CALLES if ES_CALLE[k] and LINEA[k].intersection(g).length > 12], accesos=entradas, gag=gag))
cierre = unary_union(list(cierres.values()))

estacionamientos = []
for i, k, p, w, d, ret in ESTACIONAMIENTOS:
    c, rot, acc = junto(k, p, w, d, ret)
    estacionamientos.append(dict(id=i, calle=CALLES[k][0], pos=pt(c), tam=[w, d], rot=rot, acceso=pt(acc)))
suelo_est = [poligono(e) for e in estacionamientos]

no_cerro = unary_union([cierre.buffer(1.5), borde.buffer(3), agua.buffer(4), atajos.buffer(2)] + [g.buffer(3) for k, g in suelo_lugares.items() if k not in ("cerro", "rotonda")] + [g.buffer(3) for g in suelo_casas.values()] + [g.buffer(2) for g in suelo_est])
CERRO = {k: mayor(Polygon(p).buffer(0).difference(no_cerro).buffer(-2).buffer(2)) for k, (_, _, p) in CERROS.items()}
cerros_todos = unary_union(list(CERRO.values()))
no_parque = unary_union([cierre.buffer(1), borde.buffer(1), agua.buffer(2.5), cerros_todos.buffer(1), atajos.buffer(0.5)] + [g.buffer(1.5) for k, g in suelo_lugares.items() if k not in ("cerro", "rotonda")] + [g.buffer(1.5) for g in suelo_casas.values()] + [g.buffer(1) for g in suelo_est])
PARQUE = {k: mayor(Polygon(p).buffer(0).difference(no_parque)) for k, (_, _, p) in PARQUES.items()}

bandejones = []
for i, nombre, p, k, texto in BANDEJONES:
    g = manzana(p); rot = rumbo(*tangente(k, LINEA[k].project(Point(p)))); e = [mover(p, rot, a, b) for a, b in ((7.2, -1.2), (9.8, 1), (-6.6, 1), (-9.2, -1.1))]
    bandejones.append(dict(id=i, nombre=nombre, calle=CALLES[k][0], calle_id=k, pos=pt(p), rot=rot, contorno=contorno(g, 0.05), hueco=dict(pos=pt(p), tam=list(HUECO_CHOQUE), rot=rot),
                           letrero=dict(pos=pt(mover(p, rot, 5.4, -1.6)), rot=(rot + 180) % 360, texto=texto), arbolitos=[pt(q) for q in e]))
suelo_bandejones = [manzana(b["pos"]) for b in bandejones]
CASA_BLOQUE = unary_union([g for g in PARQUE.values()] + [g.buffer(0.3) for g in suelo_casas.values()])
PATIO = {i: manzana(p).difference(CASA_BLOQUE.buffer(0.2)).buffer(-0.3) for i, p in PATIOS}

ocupado = Espacio()
for g in [cierre.buffer(0.4), borde, agua.buffer(2.5), atajos.buffer(0.25), plano_puentes.buffer(1), cerros_todos.buffer(1)] + list(PARQUE.values()) + [g.buffer(1) for k, g in suelo_lugares.items() if k not in ("cerro", "rotonda")] + [g.buffer(0.3) for g in suelo_casas.values()] + [g.buffer(1) for g in suelo_est] + suelo_bandejones:
    ocupado.poner(g)

edificios, muros, autos, arboles, objetos = [], [], [], [], []
jardines = []  # (polígono del lote, polígono de la casa, árboles del barrio) para plantar después
dentro = prep(MARCO.buffer(-3))


def cercar(lote, w_porton, tipo, alto, color, dueno):
    """Cierra un lote dejando el portón abierto al medio del frente. Una sola polilínea."""
    (x, z), (w, d), rot = lote["pos"], lote["tam"], lote["rot"]; w, d = w - 0.3, d - 0.3
    p = [mover((x, z), rot, d / 2, w_porton / 2), mover((x, z), rot, d / 2, w / 2), mover((x, z), rot, -d / 2, w / 2), mover((x, z), rot, -d / 2, -w / 2), mover((x, z), rot, d / 2, -w / 2), mover((x, z), rot, d / 2, -w_porton / 2)]
    muros.append(dict(id=f"muro_{len(muros):04d}", tipo=tipo, alto=alto, color=color, de=dueno, puntos=[pt(q) for q in p]))


for c in casas:
    cercar(c["lote"], 3.2, "reja" if c["forma"] != "casa" else "muro", 2.2, "#3a4048" if c["forma"] != "casa" else "#d9cfbb", c["id"])
    jardines.append((suelo_casas[c["id"]], poligono(c), VARIANTES.get(c["barrio"][7:], {}).get("arboles", ["redondo", "redondo", "arbusto", "palmera"])))


def rellenar():
    orden = sorted([k for k in CALLES if ES_CALLE[k]], key=lambda k: (RODADAS.index(CALLES[k][1]), k))
    for k in orden:
        l = LINEA[k]
        for sg in (1, -1):
            s = 0.0
            while s < l.length - 4:
                q = l.interpolate(min(s + 6, l.length)); tx, tz = tangente(k, min(s + 6, l.length)); nx, nz = -tz * sg, tx * sg
                b = barrio_de(q.x + nx * 18, q.y + nz * 18); est = ESTILO[b]; E = dict(dict(fachadas=FACHADAS[est], techos=TECHOS[est], **ESTILOS[est]), **VARIANTES.get(b[7:], {}))
                w, d = azar.uniform(*E["ancho"]), azar.uniform(*E["fondo"]); puesto = False
                for escala in (1, 0.86, 0.72):
                    ww, dd = w * escala, d * escala; m = s + ww / 2
                    if m + 1 > l.length: break
                    if E["lote"] and ww < 10: continue
                    q = l.interpolate(m); tx, tz = tangente(k, m); nx, nz = -tz * sg, tx * sg
                    f = MEDIO[k] + VEREDA[k] + (0.4 if E["lote"] else E["retiro"]) + dd / 2; c = (q.x + nx * f, q.y + nz * f); rot = rumbo(-nx, -nz); g = rect(*c, ww, dd, rot)
                    if not (dentro.contains(g) and ocupado.libre(g)): continue
                    n = len(edificios); pisos = azar.randint(*E["pisos"])
                    if est == "deptos" and azar.random() < 0.4: pisos = azar.randint(2, 3)
                    base = dict(id=f"edificio_{n:04d}", barrio=b, calle_id=k)
                    if E["lote"]:
                        jar = min(6.5, dd * 0.3); cw, cd = min(azar.uniform(*E["casa"]), ww - 3.5), min(azar.uniform(*E["casa_f"]), dd - jar - 2.5); cor = azar.uniform(-1, 1) * (ww - cw - 2.4) / 2
                        p = mover(c, rot, dd / 2 - jar - cd / 2, cor); lote = dict(pos=pt(c), tam=[r1(ww), r1(dd)], rot=rot)
                        o = dict(base, tipo="casa", pos=pt(p), tam=[r1(cw), r1(cd)], rot=rot, pisos=pisos, alto=r1(pisos * 3 + 1.6), color=azar.choice(E["fachadas"]), techo=azar.choice(E.get("formas", ["dos_aguas", "cuatro_aguas", "cuatro_aguas"])),
                                 color_techo=azar.choice(E["techos"]), lote=lote)
                        if azar.random() < E.get("en_obra", 0): o.update(en_obra=True, pisos=1, alto=3.4, techo="plano", color="#a9a49a", color_techo="#c4bfb3")
                        cercar(lote, 3.2, azar.choice(E.get("muros", ["muro", "muro", "seto", "reja"])), r1(azar.uniform(*E.get("muro_alto", (1.6, 2.4)))), azar.choice(E.get("muro_color", ["#d9cfbb", "#c9beab", "#b7a893", "#cbb9a4"])), o["id"])
                        jardines.append((g, poligono(o), E.get("arboles", ["redondo", "redondo", "arbusto", "palmera"])))
                        if azar.random() < 0.45 and jar > 5:
                            a = mover(c, rot, dd / 2 - 3.1, (ww / 2 - 2) * (1 if cor < 0 else -1)); autos.append(dict(pos=pt(a), rot=round((rot + 180 * azar.randint(0, 1)) % 360, 1), color=azar.choice(COLOR_AUTO), tipo=azar.choice(["auto", "auto", "camioneta"]), donde="casa"))
                    else:
                        o = dict(base, tipo={"centro": "local", "pueblo": "casa_continua", "deptos": "departamentos"}[est], pos=pt(c), tam=[r1(ww), r1(dd)], rot=rot, pisos=pisos, alto=r1(pisos * 3.1 + (1.2 if est != "pueblo" else 1.0)),
                                 color=azar.choice(FACHADAS[est]), techo="plano" if est != "pueblo" else azar.choice(["dos_aguas", "plano"]), color_techo=azar.choice(TECHOS[est]))
                        if est == "centro": o["local"] = True; o["toldo"] = azar.choice([ROJO, VERDE, NARANJO, CREMA])
                    edificios.append(o); ocupado.poner(g.buffer(0.03)); puesto = True
                    s += ww + (0.5 if E["lote"] else (3.4 if azar.random() < E["callejon"] else E["hueco"]))
                    break
                if not puesto: s += 2.5


rellenar()


def fila_callejones():
    """Bodegas y galpones pegados a los callejones del centro, para que se pase entre muros."""
    for k in CALLEJONES_CENTRO:
        l = LINEA[k]
        for sg in (1, -1):
            s = 0.8
            while s < l.length - 3:
                puesto = False; w0 = azar.uniform(9, 15)
                for d in (azar.uniform(9, 12), 8, 6, 4.4, 3):
                    for w in (w0, 7.5, 5):
                        if s + w > l.length - 0.4: continue
                        q = l.interpolate(s + w / 2); tx, tz = tangente(k, s + w / 2); nx, nz = -tz * sg, tx * sg; f = MEDIO[k] + 0.4 + d / 2; c = (q.x + nx * f, q.y + nz * f); rot = rumbo(-nx, -nz); g = rect(*c, w, d, rot)
                        if not (dentro.contains(g) and ocupado.libre(g)): continue
                        pisos = 1 if d < 6 else azar.randint(1, 3); b = barrio_de(*c)
                        edificios.append(dict(id=f"edificio_{len(edificios):04d}", barrio=b, calle_id=k, tipo="bodega" if d >= 6 else "galpon", pos=pt(c), tam=[r1(w), r1(d)], rot=rot, pisos=pisos, alto=r1(pisos * 3.1 + 0.6), color=azar.choice(FACHADAS["centro"]), techo="plano", color_techo=azar.choice(TECHOS["centro"])))
                        ocupado.poner(g.buffer(0.03)); s += w + (0.1 if azar.random() < 0.8 else 2.6); puesto = True; break
                    if puesto: break
                if not puesto: s += 1.2


fila_callejones()


def segunda_fila():
    """Patios del centro: galpones y estacionamientos chicos donde quedó hueco."""
    x0, z0, x1, z1 = LIMITES; n = 0
    patios = [p.bounds for p in PATIO.values()]
    for v in range(8200):
        if v >= 5200: x0, z0, x1, z1 = patios[v % len(patios)]
        x, z = azar.uniform(x0, x1), azar.uniform(z0, z1); b = barrio_de(x, z); est = ESTILO[b]
        if est not in ("centro", "deptos", "pueblo") or (v < 5200 and borde.distance(Point(x, z)) > 24): continue
        q = min((k for k in CALLES if ES_CALLE[k]), key=lambda k: LINEA[k].distance(Point(x, z))); s = LINEA[q].project(Point(x, z)); tx, tz = tangente(q, s); rot = rumbo(tx, tz) if azar.random() < .5 else rumbo(-tz, tx)
        w, d = azar.choice([(18, 16.5), (13, 16.5), (10.4, 11), (8, 7), (6, 5)]); g = rect(x, z, w, d, rot)
        if not (dentro.contains(g) and ocupado.libre(g.buffer(0.8))): continue
        if d > 10: estacionamientos.append(dict(id=f"est_{n:02d}", calle=CALLES[q][0], pos=pt((x, z)), tam=[w, d], rot=rot, acceso=pt((LINEA[q].interpolate(s).x, LINEA[q].interpolate(s).y)))); n += 1
        else:
            edificios.append(dict(id=f"edificio_{len(edificios):04d}", barrio=b, calle_id=q, tipo="galpon", pos=pt((x, z)), tam=[w, d], rot=rot, pisos=1, alto=3.4, color=azar.choice(FACHADAS[est]), techo="plano", color_techo=azar.choice(TECHOS[est])))
        ocupado.poner(g.buffer(0.03))


segunda_fila()

for z in zonas_uber:
    for t in piezas_linea(cierres[z["id"]]):
        if t.length > 1: muros.append(dict(id=f"muro_{len(muros):04d}", tipo="reja", alto=2.6, color="#3a4048", de=z["id"], puntos=[pt(q) for q in t.simplify(0.05).coords]))

# La placita queda medio escondida: muro hacia el callejón con una pasada al medio
(a, b, c, d) = PARQUE["plaza_mano"].bounds
for z0, z1 in ((b + 0.2, (b + d) / 2 - 2), ((b + d) / 2 + 2, d - 0.2)): muros.append(dict(id=f"muro_{len(muros):04d}", tipo="muro", alto=2.4, color="#8a8f94", de="plaza_mano", puntos=[pt((a + 0.2, z0)), pt((a + 0.2, z1))]))

# Muro a los lados de los pasadizos de barrio, solo donde no hay ya una casa
construido = unary_union([borde.buffer(0.3), agua.buffer(1), cerros_todos.buffer(0.5)] + [g.buffer(0.4) for g, *_ in jardines] + [poligono(e).buffer(0.4) for e in edificios + estacionamientos] + [g.buffer(1) for k, g in suelo_lugares.items() if k not in ("cerro", "rotonda")] + [LINEA[k].buffer(MEDIO[k] + 0.3) for k in CALLES if CALLES[k][1] == "callejon"])
for k in PASADIZOS:
    for sg in (1, -1):
        x = LINEA[k].parallel_offset(MEDIO[k] + 0.5, "left" if sg > 0 else "right").difference(construido)
        for t in ([x] if x.geom_type == "LineString" else list(getattr(x, "geoms", []))):
            if t.length > 5: muros.append(dict(id=f"muro_{len(muros):04d}", tipo="muro", alto=2.3, color="#c9beab", de=k, puntos=[pt(q) for q in t.simplify(0.2).coords]))

# --- autos estacionados
for e in estacionamientos:
    (x, z), (w, d), rot = e["pos"], e["tam"], e["rot"]; filas = [d / 2 - 2.9, -(d / 2 - 2.9)] if d >= 16 else [-(d / 2 - 2.9)]
    if d >= 30: filas += [2.6, -2.6]
    e["cupos"] = 0
    for f in filas:
        for i in range(int((w - 1) // 2.7)):
            e["cupos"] += 1
            if azar.random() < 0.42: autos.append(dict(pos=pt(mover((x, z), rot, f, -w / 2 + 1.9 + i * 2.7)), rot=round((rot + 180 * azar.randint(0, 1)) % 360, 1), color=azar.choice(COLOR_AUTO), tipo=azar.choice(["auto", "auto", "camioneta"]), donde="estacionamiento"))

cruces = defaultdict(set)
for k, ps in TRAZO.items():
    for p in ps: cruces[p].add(k)
cruces = {p: sorted(ks) for p, ks in cruces.items() if len(ks) > 1}  # ordenados: la salida no debe cambiar entre corridas
cruces_rodados = [p for p, ks in cruces.items() if sum(ES_CALLE[k] for k in ks) > 1]
accesos = [c["acceso"] for c in casas] + [l["acceso"] for l in lugares] + [a["pos"] for z in zonas_uber for a in z["accesos"]]
porterias = [a["caseta"]["pos"] for z in zonas_uber for a in z["accesos"]]
for k in CALLES:
    if CALLES[k][1] != "calle": continue
    l = LINEA[k]; s = 10.0; sg = azar.choice((1, -1))
    while s < l.length - 10:
        q = l.interpolate(s); tx, tz = tangente(k, s); c = (q.x - tz * sg * (MEDIO[k] - 1.15), q.y + tx * sg * (MEDIO[k] - 1.15))
        if azar.random() < 0.34 and all(math.dist(c, p) > 15 for p in cruces_rodados) and all(math.dist(c, a) > 7 for a in accesos) and plano_puentes.distance(Point(c)) > 5:
            autos.append(dict(pos=pt(c), rot=rumbo(tx * sg, tz * sg), color=azar.choice(COLOR_AUTO), tipo=azar.choice(["auto", "auto", "camioneta"]), donde="calle"))
        s += 6.4
for i, a in enumerate(autos): a["id"] = f"auto_{i:03d}"

# --- mobiliario: postes, semáforos, paraderos, basureros
def poner(tipo, c, rot, **mas): objetos.append(dict(id=f"{tipo}_{sum(o['tipo'] == tipo for o in objetos):03d}", tipo=tipo, pos=pt(c), rot=round(rot % 360, 1), **mas))


OSCURO = [(e[4], 20) for e in EVENTOS if e[0] == "vende_mota"] + [(p, 12) for p in OTROS_PUNTOS["vende_mota"]]  # ahí los postes están quemados
for k in CALLES:
    t = CALLES[k][1]
    if t == "sendero": continue
    l = LINEA[k]; paso = {"avenida": 27, "calle": 30, "pasaje": 24, "callejon": 22}[t]; s, sg = paso * 0.5, 1
    while s < l.length - 4:
        q = l.interpolate(s); tx, tz = tangente(k, s); f = MEDIO[k] + (0.55 if t != "callejon" else -0.35); c = (q.x - tz * sg * f, q.y + tx * sg * f)
        if (t == "callejon" or calzada.distance(Point(c)) > 0.4) and all(math.dist(c, a) > 3.5 for a in porterias): poner("poste", c, rumbo(tz * sg, -tx * sg), luz=all(math.dist(c, o) > r for o, r in OSCURO))
        s += paso; sg = -sg
grado = {p: sum((2 if 0 < TRAZO[k].index(p) < len(TRAZO[k]) - 1 else 1) for k in ks if ES_CALLE[k]) for p, ks in cruces.items()}
for p, ks in cruces.items():
    av = [k for k in ks if CALLES[k][1] == "avenida"]
    if len(av) < 2 or grado[p] < 3 or math.dist(p, ROTONDAS["rotonda_trapenses"][1]) < 5: continue
    for k in av:
        s = LINEA[k].project(Point(p))
        for sg in (1, -1):
            a = s + sg * 11.5
            if not 0 < a < LINEA[k].length: continue
            q = LINEA[k].interpolate(a); tx, tz = tangente(k, a); c = (q.x - tz * sg * (MEDIO[k] + 0.6), q.y + tx * sg * (MEDIO[k] + 0.6))
            if calzada.distance(Point(c)) > 0.2: poner("semaforo", c, rumbo(tx * sg, tz * sg))
for k, p in PARADEROS:
    c, rot, _ = junto(k, p, 4, 1.6, 0); c = mover(c, rot, 1.7); poner("paradero", c, rot, calle=CALLES[k][0])
for l in lugares:
    if l["construccion"] and l["tipo"] in ("comida", "bar", "bencinera", "mall", "disco", "supermercado", "metro"): poner("basurero", mover(l["entrada"], l["rot"], 0.8, l["tam"][0] / 2 - 1.2), l["rot"])
for k in CALLEJONES_CENTRO:
    for s in range(9, int(LINEA[k].length) - 8, 17):
        q = LINEA[k].interpolate(s); tx, tz = tangente(k, s); poner("contenedor", (q.x - tz * 1.1, q.y + tx * 1.1), rumbo(tx, tz))
for b in bandejones: poner("letrero", b["letrero"]["pos"], b["letrero"]["rot"], texto=b["letrero"]["texto"])
for i, g in PATIO.items():  # patios de carga: contenedores sueltos
    a, b, c, d = g.bounds; faltan = 6
    for _ in range(400):
        x, z, rot = azar.uniform(a, c), azar.uniform(b, d), azar.choice((0, 90)); f = rect(x, z, 2.6, 1.7, rot)
        if faltan and g.contains(f) and ocupado.libre(f): poner("contenedor", (x, z), rot); ocupado.poner(f.buffer(6)); faltan -= 1

# --- escondites repartidos: que desde cualquier vereda haya uno a mano
MEDIDA = {"contenedor": [2.2, 1.3], "quiosco": [2.4, 1.6], "paradero": [4.4, 1.9]}
portones = [mover(o["lote"]["pos"], o["lote"]["rot"], o["lote"]["tam"][1] / 2) for o in edificios + casas if "lote" in o]
fijos = unary_union([suelo_lugares[l["id"]] for l in lugares if set(l["funciones"]) & {"refugio", "atajo"}] + [LINEA[k].buffer(2) for k in CALLES if CALLES[k][1] == "callejon"] + list(PARQUE[k] for k in PARQUE if k != "golf") + [poligono(e) for e in estacionamientos] + piezas(cerros_todos.buffer(-3).simplify(2)))
moviles = [o["pos"] for o in objetos if o["tipo"] in MEDIDA]
def a_escondite(p): return min([fijos.distance(Point(p))] + [math.dist(p, q) for q in moviles])


def muestras(paso=10.0): return [(k, s, (q.x, q.y)) for k in CALLES if ES_CALLE[k] for s in [paso / 2 + i * paso for i in range(int((LINEA[k].length - paso / 2) // paso) + 1)] for q in [LINEA[k].interpolate(s)]]


def repartir_escondites():
    for k, s0, p in muestras():
        if a_escondite(p) < 50 or CALLES[k][1] == "pasaje" and VEREDA[k] < 2: continue
        for s in (s0, s0 + 4, s0 - 4, s0 + 8, s0 - 8):
            if not 6 < s < LINEA[k].length - 6: continue
            q = LINEA[k].interpolate(s); tx, tz = tangente(k, s); listo = False
            for sg in azar.sample((1, -1), 2):
                tipo = "quiosco" if VEREDA[k] >= 3 and azar.random() < 0.4 else "contenedor"; f = MEDIO[k] + VEREDA[k] - MEDIDA[tipo][1] / 2 - 0.1; c = (q.x - tz * sg * f, q.y + tx * sg * f)
                if calzada.distance(Point(c)) < 0.9 or any(math.dist(c, a) < 4.5 for a in portones) or any(math.dist(c, a) < 6 for a in accesos) or plano_puentes.distance(Point(c)) < 4 or any(math.dist(c, o["pos"]) < 2.6 for o in objetos) or not dentro.contains(Point(c)): continue
                poner(tipo, c, rumbo(tz * sg, -tx * sg)); moviles.append(objetos[-1]["pos"]); listo = True; break
            if listo: break


repartir_escondites()
for o in objetos:
    if o["tipo"] in MEDIDA: o["tam"] = MEDIDA[o["tipo"]]; o["esconde"] = True
escondite = defaultdict(list)
for k, _, p in muestras(): escondite[barrio_de(*p)].append(a_escondite(p))

bancas = []
for (i, nombre, calle, p, gag, spawn) in BANCAS:
    if calle: c, rot, _ = junto(calle, p, 2, 0.8, 0); c = mover(c, rot, 0.9)
    else: c, rot = p, 180.0
    bancas.append(dict(id=i, nombre=nombre, pos=pt(c), rot=rot, despierta_en_otro_lado=spawn, gag=gag))

# --- árboles
no_arbol = Espacio(16)
for g in [cierre.buffer(0.8), borde, agua.buffer(1), atajos, senderos, plano_puentes] + [poligono(e).buffer(1.2) for e in edificios] + [poligono(c).buffer(1.2) for c in casas] + [g.buffer(0.8) for k, g in suelo_lugares.items() if k != "rotonda"] + [poligono(e).buffer(0.3) for e in estacionamientos] + [Point(b["pos"]).buffer(2) for b in bancas] + suelo_bandejones + list(PATIO.values()) + [Point(o["pos"]).buffer(1.6) for o in objetos if o["tipo"] in ("contenedor", "quiosco", "letrero")]:
    no_arbol.poner(g)
lotes = Espacio(24)
for g, *_ in jardines: lotes.poner(g.exterior.buffer(0.7))
rejas = [c["reja"] for c in casas]
plantados = defaultdict(list)


def plantar(x, z, tipo, alto, radio, sep):
    p = Point(x, z); n = int(sep // 4) + 1; ci, cj = int(x // 4), int(z // 4)
    if not MARCO.contains(p) or not no_arbol.libre(p.buffer(0.9)) or not lotes.libre(p.buffer(0.3)): return False
    if any(math.dist((x, z), q) < sep for i in range(ci - n, ci + n + 1) for j in range(cj - n, cj + n + 1) for q in plantados.get((i, j), ())): return False
    plantados[ci, cj].append((x, z)); arboles.append(dict(id=f"arbol_{len(arboles):04d}", tipo=tipo, pos=pt((x, z)), alto=r1(alto), radio=r1(radio))); return True


for b in bandejones:
    for p in b["arbolitos"]: arboles.append(dict(id=f"arbol_{len(arboles):04d}", tipo="redondo", pos=p, alto=3.4, radio=1.2))
autos_cerca = defaultdict(list)
for a in autos: autos_cerca[int(a["pos"][0] // 8), int(a["pos"][1] // 8)].append(a["pos"])
def junto_auto(x, z): return any(math.dist((x, z), q) < 3 for i in (-1, 0, 1) for j in (-1, 0, 1) for q in autos_cerca.get((int(x // 8) + i, int(z // 8) + j), ()))


for lote, casa, especies in jardines:
    a, b, c, d = lote.bounds; q = prep(lote.buffer(-1.4))
    for _ in range(azar.randint(3, 7)):
        x, z = azar.uniform(a, c), azar.uniform(b, d)
        if q.contains(Point(x, z)) and all(math.dist((x, z), r) > 4 for r in rejas) and not junto_auto(x, z): plantar(x, z, azar.choice(especies), azar.uniform(3, 6), azar.uniform(1.2, 2.1), 3.2)
for k, g in list(CERRO.items()) + list(PARQUE.items()):
    a, b, c, d = g.bounds; q = prep(g.buffer(-1.5)); golf = k == "golf"; n = int(g.area / (30 if k in CERRO else 260 if golf else 70))
    for _ in range(n):
        x, z = azar.uniform(a, c), azar.uniform(b, d)
        if q.contains(Point(x, z)):
            pino = azar.random() < (0.85 if k in CERRO else 0.35)
            plantar(x, z, "pino" if pino else "redondo", azar.uniform(5, 10) if pino else azar.uniform(4, 7), azar.uniform(1.6, 2.6), 5.2 if k in CERRO else 6)
for _ in range(9000):
    x, z = azar.uniform(LIMITES[0] + 2, LIMITES[2] - 2), azar.uniform(LIMITES[1] + 2, LIMITES[3] - 2)
    if not junto_auto(x, z): plantar(x, z, azar.choice(["redondo", "redondo", "pino", "alamo"]), azar.uniform(4, 8), azar.uniform(1.5, 2.5), 6.5)

# --- curvas de nivel de los cerros (terrazas low-poly)
cerros = []
for k, (nombre, alto, _) in CERROS.items():
    g = CERRO[k]; niveles, h = [], 0.0; paso = maximum_inscribed_circle(g).length * 0.9 / (alto / 6)  # la cumbre queda cerca del centro
    while h < alto:
        g = mayor(g.buffer(-paso if h else 0)); h += 6
        if g.area < 60: break
        niveles.append(dict(alto=min(h, alto), contorno=contorno(g, 1.0)))
    cerros.append(dict(id=k, nombre=nombre, alto=niveles[-1]["alto"], contorno=contorno(CERRO[k]), niveles=niveles, mirador=pt(MIRADORES[k]) if k in MIRADORES else None, por_confirmar=k == "cerro_kenny"))

# --- red para rutas
nodos, indice, aristas = [], {}, []
for k, ps in TRAZO.items():
    for p in ps:
        if p not in indice: indice[p] = len(nodos); nodos.append(p)
    for a, b in zip(ps, ps[1:]):
        if a != b: aristas.append((indice[a], indice[b], k, math.dist(a, b)))


def distancias(origen, calle, tipos):
    """Dijkstra por la red desde un punto pegado a su calle. Devuelve una función que mide hasta otro punto pegado a la suya."""
    ady = defaultdict(list)
    for a, b, k, d in aristas:
        if CALLES[k][1] in tipos: ady[a].append((b, d)); ady[b].append((a, d))

    def pegar(p, k):
        mejor = None
        for a, b, kk, d in aristas:
            if kk != k: continue
            s = LineString([nodos[a], nodos[b]]); e = s.distance(Point(p)); t = s.project(Point(p))
            if mejor is None or e < mejor[0]: mejor = (e, a, b, t, d - t)
        return mejor
    e0, a0, b0, ta0, tb0 = pegar(origen, calle); dist = {}; cola = [(e0 + ta0, a0), (e0 + tb0, b0)]
    while cola:
        d, n = heapq.heappop(cola)
        if n in dist: continue
        dist[n] = d
        for m, w in ady[n]:
            if m not in dist: heapq.heappush(cola, (d + w, m))

    def hasta(p, k):
        e, a, b, ta, tb = pegar(p, k)
        return min(dist.get(a, math.inf) + ta, dist.get(b, math.inf) + tb) + e
    return hasta, dist


casas_afuera = []
cande = next(l for l in lugares if l["id"] == "candelaria")
por_calle, alcanzados = distancias(cande["entrada"], cande["calle_id"], RODADAS)
con_atajos, _ = distancias(cande["entrada"], cande["calle_id"], tuple(ANCHOS))
for c in casas:
    c["distancia_calle"] = round(por_calle(c["reja"], c["calle_id"]) * ESCALA); c["distancia_atajos"] = min(c["distancia_calle"], round(con_atajos(c["reja"], c["calle_id"]) * ESCALA)); c["cerca"] = c["distancia_calle"] < RANGO_CASAS[0]
salidas = [dict(id=i, nombre=n, calle=CALLES[k][0], pos=pt(p), amigo=a, gag=g, distancia_calle=round(por_calle(p, k) * ESCALA)) for i, n, k, p, a, g in SALIDAS]
for apodo, i, calle, gag in AFUERA:  # la "casa" es la punta de la calle: ahí se va el Uber
    s = next(s for s in salidas if s["id"] == i); k = next(v[2] for v in SALIDAS if v[0] == i); p = s["pos"]
    casas_afuera.append(dict(id="casa_" + apodo.lower(), apodo=apodo, amigos=[apodo], calle=calle, por_confirmar=False, lejos=True, afuera=True, zona="", salida=i, calle_id=k, barrio=barrio_de(*p), forma="afuera", pos=p, tam=[0, 0], rot=0.0, alto=0,
                             color="#d9d4c5", entrada=p, reja=p, acceso=p, lote=dict(pos=p, tam=[0, 0], rot=0.0), gag=gag, distancia_calle=s["distancia_calle"], distancia_atajos=s["distancia_calle"], cerca=False))
eventos = []
for i, n, t, k, p, radio, mod, gag in EVENTOS:
    if k and t in ("lomo_de_toro", "corte", "pendiente", "uber"): q = LINEA[k].interpolate(LINEA[k].project(Point(p))); s = LINEA[k].project(Point(p)); p, rot = (q.x, q.y), rumbo(*tangente(k, s))
    elif k: c, rot, _ = junto(k, p, 1, 0, 0); p = mover(c, rot, 1.2)
    else: rot = 180.0
    eventos.append(dict(id=i, nombre=n, tipo=t, calle=CALLES[k][0] if k else "", pos=pt(p), rot=rot, radio=radio, modificador=mod, gag=gag))
    if t == "lomo_de_toro": eventos[-1]["cantidad"] = 3 if i == "lomo_rodeo" else 1
    if i in OTROS_PUNTOS: eventos[-1]["otros_puntos"] = [pt(q) for q in OTROS_PUNTOS[i]]
afiches = [dict(id=f"afiche_{i}", texto=t, pos=pt(p)) for i, (t, p) in enumerate(AFICHES)]


# =====================================================================================
# PARTE 4 · VALIDACIÓN
# =====================================================================================
def entre_muros(k, lejos=6.0):
    """Parte del callejón que tiene algo construido por los dos lados."""
    obra = STRtree([poligono(e) for e in edificios if LINEA[k].distance(Point(e["pos"])) < 40] + [suelo_lugares[l["id"]] for l in lugares if l["construccion"]] + [LineString(m["puntos"]) for m in muros if LINEA[k].distance(LineString(m["puntos"])) < 10]); n = si = 0; s = 1.0
    def choca(q, x, z): return len(obra.query(LineString([q, (x, z)]), predicate="intersects")) > 0
    while s < LINEA[k].length:
        q = LINEA[k].interpolate(s); tx, tz = tangente(k, s); s += 2
        if borde.contains(q): continue
        n += 1; si += all(choca(q, q.x - tz * g * (MEDIO[k] + lejos), q.y + tx * g * (MEDIO[k] + lejos)) for g in (1, -1))
    return si / n


def validar(mapa):
    mal = []
    # 1. red conectada
    rod = {n for a, b, k, _ in aristas if ES_CALLE[k] for n in (a, b)}
    sueltos = rod - set(alcanzados)
    if sueltos: mal.append(f"red cortada: {len(sueltos)} nodos sueltos en {sorted({k for a, b, k, _ in aristas if ES_CALLE[k] and (a in sueltos or b in sueltos)})}")
    red = unary_union([LINEA[k] for k in CALLES if ES_CALLE[k]]); red_pie = unary_union(list(LINEA.values()))
    # 2. acceso a menos de 25 m
    for o in lugares + casas + estacionamientos:
        e = o.get("reja") or o.get("entrada") or o["acceso"]; d = (red_pie if o["id"] == "cerro" else red).distance(Point(e))
        if d * ESCALA > 25 and o["id"] != "portal": mal.append(f"{o['id']}: entrada a {d:.0f} m de la calle")
        if o["id"] == "portal" and unary_union(suelo_est).distance(Point(e)) > 5: mal.append("portal: su entrada debe dar al estacionamiento")
    # 3. nada encima de nada
    obras = [(e["id"], poligono(e)) for e in edificios] + [(c["id"], poligono(c)) for c in casas] + [(l["id"], suelo_lugares[l["id"]]) for l in lugares if l["id"] not in ("cerro", "rotonda")] + [(e["id"], poligono(e)) for e in estacionamientos]
    obras_lote = obras + [("lote_" + c["id"], suelo_casas[c["id"]]) for c in casas] + [("lote_" + e["id"], poligono(e["lote"])) for e in edificios if "lote" in e]
    pb, pa, pc, pt_ = prep(borde.buffer(-0.02)), prep(agua), prep(cerros_todos), prep(atajos.buffer(-0.1)); pp = prep(unary_union(list(PARQUE.values())).buffer(-0.05))
    for i, g in obras_lote:
        for que, q in (("calle o vereda", pb), ("agua", pa), ("cerro", pc), ("callejón", pt_), ("parque", pp)):
            if q.intersects(g): mal.append(f"{i} pisa {que}")
        if not MARCO.contains(g): mal.append(f"{i} se sale del mapa")
    rejilla = defaultdict(list)
    for n, (i, g) in enumerate(obras_lote):
        a, b, c, d = g.bounds
        for x in range(int(a // 30), int(c // 30) + 1):
            for z in range(int(b // 30), int(d // 30) + 1): rejilla[x, z].append(n)
    vistos = set()
    for ns in rejilla.values():
        for x, a in enumerate(ns):
            for b in ns[x + 1:]:
                (ia, ga), (ib, gb) = obras_lote[a], obras_lote[b]
                if (a, b) in vistos or ia.removeprefix("lote_") == ib.removeprefix("lote_"): continue
                vistos.add((a, b))
                if ga.intersects(gb) and ga.intersection(gb).area > 0.05: mal.append(f"{ia} se monta sobre {ib}")
    # 4. toda calle que cruza agua tiene puente, y ninguna se moja fuera de un puente
    for k in CALLES:
        for a, g in AGUA.items():
            if LINEA[k].intersects(g) and not any(p["calle_id"] == k and p["agua_id"] == a for p in puentes): mal.append(f"{CALLES[k][0]} cruza {a} sin puente")
    mojado = unary_union([borde, atajos]).intersection(agua).intersection(MARCO).difference(plano_puentes.buffer(0.6)).area
    if mojado > 1: mal.append(f"hay {mojado:.1f} m2 de calle o vereda dentro del agua")
    # 5. distancias
    for c in casas:
        minimo = MINIMO_CASA.get(c["apodo"], RANGO_CASAS[0])
        if not minimo <= c["distancia_calle"] <= RANGO_CASAS[1]: mal.append(f"{c['apodo']}: {c['distancia_calle']} m por calle, fuera de {(minimo, RANGO_CASAS[1])}")
        if not c["por_confirmar"] and c["calle"] not in {v[0] for v in CALLES.values()}: mal.append(f"{c['apodo']}: su calle no existe en el mapa")
    # 6. ids únicos
    ids = []
    def juntar(o):
        if isinstance(o, dict):
            if isinstance(o.get("id"), str): ids.append(o["id"])
            for v in o.values(): juntar(v)
        elif isinstance(o, list):
            for v in o: juntar(v)
    juntar(mapa)
    rep = sorted({i for i in ids if ids.count(i) > 1}) if len(ids) != len(set(ids)) else []
    if rep: mal.append(f"ids repetidos: {rep[:8]}")
    # 7. privacidad: sin números de casa, sin nombre + apellido, sin datos de contacto
    apodos = {a for c in casas + casas_afuera for a in c["amigos"]}
    textos = []
    def leer(o, clave=""):
        if isinstance(o, dict):
            for k, v in o.items(): leer(v, k)
        elif isinstance(o, list):
            for v in o: leer(v, clave)
        elif isinstance(o, str) and not re.fullmatch(r"#[0-9a-fA-F]{6}", o) and clave not in ("id", "de", "calle_id", "agua_id", "barrio"): textos.append(o)
    leer(mapa)
    for t in textos:
        if re.search(r"\d{3,}", t): mal.append(f"número sospechoso en el texto: {t!r}")
        if re.search(r"@|\+56|https?://|\b(depto|dpto|departamento|casa) ?(n[°º]?\.? ?)?\d", t, re.I): mal.append(f"dato de contacto o de casa: {t!r}")
        limpio = t.replace("Pedro Lira", "")  # la calle, no el amigo
        for a in apodos:
            if re.search(rf"\b{a} [A-ZÁÉÍÓÚÑ][a-záéíóúñ]+", limpio): mal.append(f"parece nombre con apellido: {t!r}")
    for c in casas:
        if c["apodo"] not in apodos or not c["apodo"].isalpha(): mal.append(f"apodo raro: {c['apodo']}")
        if re.search(r"\d", c["calle"]): mal.append(f"{c['apodo']}: la calle lleva número")
    # 8. lo pedido está
    hay = {l["id"] for l in lugares}
    for i in LUGARES_PEDIDOS:
        if i not in hay: mal.append(f"falta el lugar pedido {i}")
    for a, k in CASAS_FIJAS.items():
        if not any(c["apodo"] == a and c["calle_id"] == k for c in casas): mal.append(f"la casa de {a} va en {CALLES[k][0]}")
    por_id = {o["id"]: o for o in lugares + casas + eventos}
    for i in EVENTOS_PEDIDOS:
        if i not in por_id: mal.append(f"falta el evento pedido {i}")
    # 9. lo que va al lado de la disco y frente al McDo
    if "liquidos" in por_id:
        m = con_atajos(por_id["liquidos"]["entrada"], por_id["liquidos"]["calle_id"]) * ESCALA
        if m > 120: mal.append(f"Líquidos quedó a {m:.0f} m a pie de Candelaria (máximo 120)")
    if "vago_esquina" in por_id and math.dist(por_id["vago_esquina"]["pos"], cande["entrada"]) > 45: mal.append("el vago va en la esquina de Candelaria")
    prato = por_id["casa_prato"]
    if not any(l["tipo"] == "bencinera" and "Copec" in l["nombre"] and math.dist(l["entrada"], prato["reja"]) < 30 for l in lugares): mal.append("Prato no tiene una Copec al frente")
    if suelo_casas["casa_prato"].distance(suelo_lugares["portal"]) > 20: mal.append("Prato no está al lado del Portal")
    b, mc = bandejones[0], por_id["mcdonalds"]; isla = Polygon(b["contorno"]); hueco = poligono(b["hueco"])
    if not LINEA["la_dehesa"].distance(isla) < isla.distance(suelo_lugares["mcdonalds"]) + 20 or not LineString([mc["entrada"], mc["acceso"]]).intersects(isla): mal.append("el bandejón no está entre el McDo y la calle")
    if not isla.buffer(0.2).contains(hueco): mal.append("en el bandejón no cabe el auto chocado")
    for o in objetos + arboles:
        if hueco.contains(Point(o["pos"])): mal.append(f"{o['id']} estorba en el hueco del choque")
    if not hueco.contains(Point(por_id["choque_bandejon"]["pos"])): mal.append("el choque no cae en el bandejón")
    # 10. callejones entre muros y escondites a mano
    for k in CALLEJONES_CENTRO:
        if entre_muros(k) < 0.55: mal.append(f"{CALLES[k][0]}: solo {entre_muros(k):.0%} va entre muros")
    for b, v in escondite.items():
        if sum(v) / len(v) * ESCALA > 40: mal.append(f"{b}: el escondite más cercano queda a {sum(v) / len(v) * ESCALA:.0f} m en promedio")
    # 11. los 24 tienen casa, y los sectores solo en auto están cerrados
    todos = [a for c in casas + casas_afuera for a in c["amigos"]]
    if len(todos) != AMIGOS or len(set(todos)) != AMIGOS: mal.append(f"tienen casa {len(set(todos))} de {AMIGOS} amigos")
    for z in zonas_uber:
        g = suelo_zonas[z["id"]]
        if not z["accesos"]: mal.append(f"{z['id']}: no tiene por dónde entrar")
        for i in z["casas"]:
            if not g.contains(suelo_casas[i]): mal.append(f"{i} se sale de {z['id']}")
        for c in casas:
            if c["id"] not in z["casas"] and g.intersects(suelo_casas[c["id"]]): mal.append(f"{c['id']} quedó dentro de {z['id']}")
        for o in lugares + eventos + bancas + salidas:
            if g.contains(Point(o["pos"])): mal.append(f"{o['id']} quedó encerrado en {z['id']}")
        for a in z["accesos"]:
            if calzada.intersects(rect(*a["caseta"]["pos"], *a["caseta"]["tam"], a["caseta"]["rot"])): mal.append(f"{a['id']}: la caseta pisa la calzada")
        for i, o in obras:
            if o.intersects(cierres[z["id"]]): mal.append(f"{i} pisa la reja de {z['id']}")
    adentro = {n for n, p in enumerate(nodos) if any(g.contains(Point(p)) for g in suelo_zonas.values())}; vistos, cola = set(), [next(b for a, b, k, _ in aristas if k == "la_dehesa")]
    while cola:
        n = cola.pop()
        if n in vistos or n in adentro: continue
        vistos.add(n); cola += [b if a == n else a for a, b, k, _ in aristas if ES_CALLE[k] and n in (a, b)]
    if rod - adentro - vistos: mal.append("los sectores solo en auto cortan el pueblo a pie")
    if len([b for b in bancas if PARQUE["plaza_mano"].buffer(1).contains(Point(b["pos"]))]) < 2: mal.append("a la plaza de la mano le faltan bancas")
    if any(o.get("luz") and PARQUE["plaza_mano"].distance(Point(o["pos"])) < 12 for o in objetos): mal.append("la plaza de la mano tiene mucha luz")
    if next(l for l in lugares if l["id"] == "cda")["calle_id"] != "el_puente": mal.append("el CDA va en El Puente")
    if cande["calle_id"] != "la_dehesa": mal.append("Candelaria va en La Dehesa")
    for k, g in list(CERRO.items()) + list(PARQUE.items()):
        if g.area < 100: mal.append(f"{k} quedó sin espacio")
    return mal


# =====================================================================================
# PARTE 5 · SALIDA
# =====================================================================================
def armar():
    """El mapa en metros de tabla. Lo que se guarda es escalar(armar())."""
    return dict(
        version=3, escala=ESCALA, nombre="Candelaria", atribucion="Trazado inspirado en © OpenStreetMap contributors, Overture Maps Foundation", semilla=SEMILLA,
        unidades=dict(largo="metros", rumbo="grados, 0 = norte, 90 = este, sentido horario", pos="[x, z] del centro", tam="[ancho de fachada, fondo]"),
        ejes=dict(x="este", z="sur", unity="usar (x, y, -z): con eso el norte queda en +z, el mapa no se espeja y rot es el yaw"),
        limites=dict(min=[LIMITES[0], LIMITES[1]], max=[LIMITES[2], LIMITES[3]]),
        velocidades=dict(correr=6.4, caminar=3.4), inicio=dict(lugar="candelaria", pos=cande["acceso"], rot=cande["rot"]),
        calles=[dict(id=k, nombre=v[0], tipo=v[1], ancho=ANCHOS[v[1]][0], vereda=ANCHOS[v[1]][1], rodada=ES_CALLE[k], largo=round(LINEA[k].length), ciega=CIEGAS[k], puntos=[pt(p) for p in TRAZO[k]]) for k, v in CALLES.items()],
        rotondas=[dict(id=k, nombre=n, pos=pt(c), radio=r, isla=r1(r * 0.45)) for k, (n, c, r) in ROTONDAS.items()],
        cruces=[dict(pos=pt(p), calles=ks) for p, ks in cruces.items()],
        red=dict(nodos=[pt(n) for n in nodos], aristas=[[a, b, list(CALLES).index(k), r1(d)] for a, b, k, d in aristas]),
        agua=[dict(id=k, nombre=n, tipo=t, ancho=w, profundidad=h, puntos=[pt(p) for p in ps]) for k, (n, t, w, ps, h) in AGUA_LINEAS.items()]
             + [dict(id=k, nombre=v[0], tipo="laguna", profundidad=1.2, contorno=contorno(AGUA[k], 0.1)) for k, v in LAGUNAS.items()],
        puentes=puentes, cerros=cerros, bandejones=bandejones, patios=[dict(id=i, contornos=[contorno(p, 0.3) for p in piezas(g) if p.area > 20], huecos=[[pt(q) for q in h.coords[:-1]] for p in piezas(g) for h in p.interiors]) for i, g in PATIO.items()],
        parques=[dict(id=k, nombre=PARQUES[k][0], tipo=PARQUES[k][1], contorno=contorno(PARQUE[k])) for k in PARQUES],
        barrios=[dict(id="barrio_" + i, nombre=n, pos=list(p), estilo=e, anclas=[list(a) for a in an]) for i, n, p, e, an in BARRIOS],
        zonas_uber=zonas_uber, lugares=lugares, casas=casas + casas_afuera, casas_por_confirmar=CASAS_POR_CONFIRMAR, bancas=bancas, salidas=salidas, eventos=eventos, afiches=afiches,
        estacionamientos=estacionamientos, edificios=edificios, muros=muros, autos=autos, arboles=arboles, objetos=objetos)


def escribir(o):
    """Un elemento por línea: se lee en un diff y no pesa de más."""
    f = lambda v: json.dumps(v, ensure_ascii=False, separators=(",", ":"))
    lin = []
    for k, v in o.items():
        lin.append(f'"{k}":[\n' + ",\n".join(f(x) for x in v) + "\n]" if isinstance(v, list) and v and isinstance(v[0], dict) else f'"{k}":{f(v)}')
    return "{\n" + ",\n".join(lin) + "\n}\n"


SIRVE = {"inicio": "punto de partida", "cura": "curarse", "compra": "comprar", "uber": "pedir Uber", "banca": "descansar", "peligro": "peligro", "llaves": "buscar llaves", "farmacia": "remedios", "refugio": "esconderse",
         "atajo": "atajo", "evento": "evento", "apuesta": "apostar", "mirador": "mirar el pueblo", "hito": "referencia"}


DONDE = {"velaton": "Rotonda Los Trapenses", "partido_cda": "Cancha del CDA", "furgon_copec": "LA Copec", "choque_bandejon": "Bandejón de Av. La Dehesa, frente al McDo", "vago_esquina": "Av. La Dehesa con Robles, al salir de la disco",
         "vende_mota": "Placita del Callejón, detrás de la disco; otras noches, en otro rincón oscuro"}


def escribir_ficha():
    barrio = {"barrio_" + b[0]: b[1] for b in BARRIOS}; lin = ["# Lugares de Candelaria", "", "Sale solo de `Herramientas/mapa/hacer_mapa.py`. Para cambiar algo, edita las tablas de ese archivo y vuelve a correrlo.", "", "![Mapa del pueblo](mapa.png)", "",
           "## Casas", "", "Distancias por calle desde Candelaria, en metros del juego. El pueblo se exporta agrandado 1,3 veces.", "", "| Apodo | Calle | Distancia | Corriendo | Con atajos a pie |", "|---|---|---:|---:|---:|"]
    for c in sorted(casas, key=lambda c: c["distancia_calle"]):
        lin.append(f"| {' y '.join(c['amigos'])} | {barrio[c['barrio']]}, calle por confirmar | {c['distancia_calle']} m | {reloj(c['distancia_calle'])} | {c['distancia_atajos']} m |" if c["por_confirmar"] else
                   f"| {c['apodo']} | {c['calle']}{' (solo en auto)' if c['lejos'] else ''} | {c['distancia_calle']} m | {reloj(c['distancia_calle'])} | {c['distancia_atajos']} m |")
    lin += ["", "Viven fuera del mapa y se van en Uber: " + "; ".join(f"{c['apodo']} por la salida a {c['calle']} ({c['distancia_calle']} m)" for c in casas_afuera) + ".", "", "Donde dice \"calle por confirmar\", el sitio de la casa es inventado.", "",
            f"Prato queda a la vuelta de la disco. Es la única casa a menos de {RANGO_CASAS[0]} m: en el json lleva `cerca: true` para que esa noche el juego la compense.", "",
            "## Sectores solo en auto", "", "A pie no se entra: hay reja alrededor, y caseta y barrera en cada calle que llega.", "", "| Sector | Casas | Entradas |", "|---|---|---|"]
    lin += [f"| {z['nombre']} | {', '.join(c['apodo'] for c in casas if c['id'] in z['casas'])} | {', '.join(a['calle'] + (' (' + str(n) + ')' if (n := sum(b['calle'] == a['calle'] for b in z['accesos'])) > 1 else '') for j, a in enumerate(z['accesos']) if a['calle'] not in [b['calle'] for b in z['accesos'][:j]])} |" for z in zonas_uber]
    lin += ["", "## Lugares", "", "| Lugar | Dónde | Sirve para |", "|---|---|---|"]
    for l in sorted(lugares, key=lambda l: (l["id"] != "candelaria", [b[1] for b in BARRIOS].index(barrio[l["barrio"]]), l["nombre"])):
        donde = barrio[l["barrio"]] if l["id"] == "cerro" or l["calle"] == barrio[l["barrio"]] else f"{l['calle']}, {barrio[l['barrio']]}"; lin.append(f"| {l['nombre']} | {donde} | {', '.join(SIRVE[f] for f in l['funciones'])} |")
    lin += ["", "## Bancas con historia", "", "| Banca | Dónde |", "|---|---|", "| La banca de Abdo | Camino del Yunque con Camino El Huinganal |", "| La banca de Tala | Av. Apoquindo, junto al metro Los Dominicos |", "| Banca del mirador | Arriba del cerro |", "", "## Cosas que pasan", "", "| Qué | Dónde |", "|---|---|"]
    lin += [f"| {e['nombre']} | {DONDE.get(e['id']) or e['calle'] or barrio[barrio_de(*e['pos'])]} |" for e in eventos]
    lin += ["",
            "## Por confirmar", "", "- Cerro Kenny: ubicación por confirmar. Está puesto al suroriente.", "- Los pasajes Voy Saliendo, Falta Uno, Skip Cutscene y parecidos, los pasadizos a pie y la Caletera del McDo son inventados.",
            "- También son inventados el Minimarket La Última, el Kiosco Santa Blanca, el Carrito de la tía, el Quincho vecinal, la Farmacia de turno, la Lavandería 24 horas y La obra eterna: están para que ninguna ruta larga quede vacía.", "", "_" + "Trazado inspirado en © OpenStreetMap contributors, Overture Maps Foundation" + "_", ""]
    FICHA.parent.mkdir(parents=True, exist_ok=True); FICHA.write_text("\n".join(lin), encoding="utf-8")


def reloj(m): return f"{int(m / 6.4 // 60)}:{int(m / 6.4 % 60):02d}"


def main():
    mapa = armar(); mal = validar(mapa); mapa = escalar(mapa); todas = sorted(mapa["casas"], key=lambda c: c["distancia_calle"])
    print(f"{'casa':<18}{'calle':<40}{'por calle':>10}{'corriendo':>11}{'atajos':>9}{'corriendo':>11}")
    t = reloj
    for c in todas:
        print(f"{' y '.join(c['amigos']):<18}{c['calle'] + (' (solo en auto)' if c['lejos'] and not c['afuera'] else ' (fuera del mapa)' if c['afuera'] else ''):<40}{c['distancia_calle']:>8} m{t(c['distancia_calle']):>11}{c['distancia_atajos']:>7} m{t(c['distancia_atajos']):>11}")
    print("\n" + " · ".join(f"{len(mapa[k])} {k}" for k in ("calles", "puentes", "zonas_uber", "lugares", "casas", "edificios", "muros", "autos", "arboles", "objetos", "estacionamientos")))
    print("Entre muros: " + " · ".join(f"{CALLES[k][0]} {entre_muros(k):.0%}" for k in CALLEJONES_CENTRO)); print("Escondite más cercano, promedio y máximo: " + " · ".join(f"{b[7:]} {sum(v) / len(v) * ESCALA:.0f}/{max(v) * ESCALA:.0f}" for b, v in sorted(escondite.items())))
    if mal:
        print(f"\nFALLA: {len(mal)} problemas"); [print("  -", m) for m in mal[:60]]; return 1
    print("\nValidación: todo bien")
    if "--revisar" not in sys.argv:
        SALIDA.parent.mkdir(parents=True, exist_ok=True); SALIDA.write_text(escribir(mapa), encoding="utf-8"); json.loads(SALIDA.read_text(encoding="utf-8"))
        escribir_ficha(); print(f"Guardado {SALIDA.relative_to(RAIZ)} ({SALIDA.stat().st_size // 1024} KB) y {FICHA.relative_to(RAIZ)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
