#!/usr/bin/env python3
"""Valida las fichas .md de personajes y genera personajes.json para Unity.

Uso:
  python3 validar_personajes.py                valida y escribe el JSON
  python3 validar_personajes.py --revisar      valida sin escribir nada
  python3 validar_personajes.py --vetadas F    suma una lista local de palabras prohibidas, una por
                                               linea (apellidos, por ejemplo). No subir esa lista.
  --fichas CARPETA, --salida ARCHIVO, --mapa ARCHIVO   para probar con otras rutas

Sale con 0 si todo esta bien y con 1 si hay algun error; en ese caso no toca el JSON.
Los avisos se muestran, pero no hacen fallar. Python 3.8 o mas, sin dependencias.
"""
import argparse
import json
import os
import re
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
JUEGO = os.path.join(RAIZ, 'Assets', 'Candelaria')

# --- El contrato ---------------------------------------------------------------------------------

# id: (poder_id, recarga, calle). El orden manda en el JSON. None = calle por confirmar.
AMIGOS = {
    'palacios': ('risa', 40, 'Plaza del Corral'),
    'abdo': ('skip_cutscene', 55, 'Av. Pedro Lira'),
    'risv': ('maximini', 60, 'Paseo de Alcalá'),
    'pablo': ('aceite', 30, 'Camino El Peumo'),
    'prato': ('tackle', 22, 'Av. La Dehesa, al lado del Portal'),
    'maluk': ('malukear', 35, 'Del Corralero'),
    'beals': ('stealth_puke', 38, None),
    'tala': ('escudo', 40, 'Quebrada Honda'),
    'jadre': ('speedrun', 35, None),
    'tfer': ('cachipun', 30, None),
    'lillo': ('falta_1', 120, 'Playa de Aro'),
    'kevin': ('paquete_usa', 50, None),
    'tuto': ('animo_mi_perro', 45, 'Camino del Yunque'),
    'ian': ('queso_senuelo', 30, 'Camino de la Brisa'),
    'valde': ('impreza', 50, 'Camino del Corral'),
    'vicho': ('yo_apano', 35, 'Chicureo'),
    'facuse': ('tuf_en_la_nuca', 20, None),
    'ilabaca': ('segun_yo', 35, None),
    'pascal': ('lanzar_amigo', 18, None),
    'oriol': ('grito_espanol', 25, 'Las Hualtatas'),
    'pepo': ('torta_vasca', 45, 'Av. Bernardo Larraín Cotapos'),
    'pedro': ('contacto', 60, None),
    'camilo': ('modo_maquina', 45, None),
    'cleme': ('reposera', 45, None),
}
SIN_CALLE = 'por confirmar'

# NPC que el juego nombra por id: si falta uno, algo se rompe.
NPC_FIJOS = set('''
    hartmann rena la_ex influencer promotora dj bruja_tarot la_cobra la_del_after vieja_en_bata viejo_120
    quiltro choma_hackeado don_comedia ninja_pudahuel meta_ai pacos segurito chofer_uber guardia_candelaria
    bartender cajera_mcdo cajero_pronto farmaceutica tia_completo heladero rive_mods velero acomodador micrero
    lomo_de_toro el_monje funado_cobs del_cobs choro_copec anfitrion_after vago_disco vende_mota
    curao_bandejon la_que_jotea el_pegote dependiente_liquidos enfermera_turno'''.split())

TEXTO, LISTA, NUMERO, ENTERO, COLOR = 'texto', 'lista', 'numero', 'entero', 'color'

# (clave, tipo, minimo, maximo). En listas el rango es la cantidad de elementos.
JUGABLE = [
    ('id', TEXTO, 0, 0), ('nombre', TEXTO, 0, 0), ('apodos', LISTA, 1, 8), ('tipo', TEXTO, 0, 0), ('titulo', TEXTO, 0, 0),
    ('casa_calle', TEXTO, 0, 0), ('color_pelaje', COLOR, 0, 0), ('color_secundario', COLOR, 0, 0), ('pelo', TEXTO, 0, 0),
    ('accesorio', TEXTO, 0, 0), ('silueta', TEXTO, 0, 0), ('voz_tono', NUMERO, 0.7, 1.4), ('velocidad', ENTERO, 1, 5),
    ('aguante', ENTERO, 1, 5), ('suerte', ENTERO, 1, 5), ('higado', ENTERO, 1, 5), ('labia', ENTERO, 1, 5),
    ('poder_id', TEXTO, 0, 0), ('poder_nombre', TEXTO, 0, 0), ('poder_descripcion', TEXTO, 0, 0), ('poder_radio', NUMERO, 0, 999),  # 999 = todo el mapa
    ('poder_duracion', NUMERO, 0, 60), ('poder_recarga', NUMERO, 1, 300), ('item_inicial', TEXTO, 0, 0), ('item_efecto', TEXTO, 0, 0),
    ('debilidad', TEXTO, 0, 0), ('helado', TEXTO, 0, 0), ('frases', LISTA, 12, 16), ('frases_poder', LISTA, 2, 4),
    ('frases_botado', LISTA, 2, 4), ('frases_rescate', LISTA, 2, 4), ('frases_reja', LISTA, 2, 4), ('npc_prioridad', TEXTO, 0, 0),
    ('npc_rareza', NUMERO, 0, 1), ('rivalidad', TEXTO, 0, 0), ('socio', TEXTO, 0, 0),
]
NPC = [
    ('id', TEXTO, 0, 0), ('nombre', TEXTO, 0, 0), ('apodos', LISTA, 1, 8), ('tipo', TEXTO, 0, 0), ('clase', TEXTO, 0, 0),
    ('titulo', TEXTO, 0, 0), ('donde', LISTA, 1, 12), ('hora', TEXTO, 0, 0), ('color_pelaje', COLOR, 0, 0), ('color_secundario', COLOR, 0, 0),
    ('accesorio', TEXTO, 0, 0), ('voz_tono', NUMERO, 0.5, 1.6), ('vida', NUMERO, 0, 2000), ('velocidad', NUMERO, 0, 20),
    ('vision', NUMERO, 0, 80), ('dano', NUMERO, 0, 60), ('efecto', TEXTO, 0, 0), ('efecto_duracion', NUMERO, 0, 720),
    ('probabilidad', NUMERO, 0, 1), ('da', LISTA, 1, 12), ('quita', LISTA, 1, 12), ('como_se_vence', TEXTO, 0, 0),
    ('frases', LISTA, 8, 14), ('frases_ataque', LISTA, 3, 5), ('frases_derrota', LISTA, 2, 4),
]
FRASES_DISTINTAS = {'chofer_uber': (20, 24)}  # no para de hablar

SECCIONES_JUGABLE = ['Quién es', 'Cómo se ve el monito', 'Poder', 'Cuando lo maneja la máquina', 'Historias', 'Combos']
SECCIONES_NPC = ['Quién es', 'Cómo se ve', 'Qué hace', 'Cómo zafar', 'Qué te da o te quita', 'Guiños']
CLASES = {'jefa', 'enemiga', 'mina', 'tienda', 'transporte', 'ambiente', 'autoridad', 'broma'}
PRIORIDADES = {'seguir', 'explorar', 'rescatar', 'comer', 'huir'}
STATS = ('velocidad', 'aguante', 'suerte', 'higado', 'labia')
SUMA_STATS = 15
LARGO_FRASE = 90  # mas que esto no cabe bien en un globo

# Nombres de `donde` que valen aunque no esten tal cual en mapa.json.
DONDE_EXTRA = {'McDonald\'s La Dehesa', 'Copec Trapenses', 'cualquier calle del mapa', 'la reja de la casa', 'una casa distinta cada noche'}

# --- Datos personales ----------------------------------------------------------------------------

VIA = r'(?:Av\.|Avda\.?|Avenida|Calle|Camino|Pasaje|Pje\.|Paseo|Plaza|Playa|Quebrada|Callej[oó]n|Las|Los|Del|El|La)'
PRIVADO = [
    ('un correo', re.compile(r'[\w.+-]+@[\w-]+\.[a-z]{2,}', re.I)),
    ('un enlace', re.compile(r'https?://|www\.|\b[\w-]+\.(?:com|cl|net|org|io)\b', re.I)),
    ('un RUT', re.compile(r'\b\d{1,2}(?:\.\d{3}){2}\s?-\s?[\dk]\b|\b\d{7,8}\s?-\s?[\dk]\b', re.I)),
    ('un telefono', re.compile(r'\+\s?\d[\d ().-]{6,}\d|(?<![\d.])(?:\d[ .-]?){7,}\d(?![\d.])')),
    ('coordenadas', re.compile(r'-\s?(?:33|70)[.,]\d{3,}')),
    ('un numero de casa', re.compile(r'\b(?:casa|depto\.?|departamento|parcela|sitio|block|torre)\s*(?:n[°ºo]\.?\s*|#\s*|n[uú]mero\s+)?\d{1,5}\b', re.I)),
    ('un numero de casa', re.compile(r'\bn[°º]\.?\s*\d{2,}|#\s*\d{2,5}(?![0-9A-F])', re.I)),
    ('un numero de casa', re.compile(r'\b' + VIA + r'(?:\s+(?:de|del|la|las|los|el|al|[A-ZÁÉÍÓÚÑ][\wáéíóúñ]+)){0,3}\s+[A-ZÁÉÍÓÚÑ][\wáéíóúñ]+,?\s+\d{2,5}\b(?!\s*(?:m\b|metros|s\b|seg|min|lucas|%|km|,\d))')),
]
EMOJI = re.compile('[\U0001F000-\U0001FAFF\u2600-\u27BF\uFE0F]')


def buscar_privado(linea):
    """Devuelve [(que, texto)] con lo que parezca un dato personal."""
    limpia = re.sub(r'"?#[0-9A-Fa-f]{6}"?', '', linea)  # los colores no son numeros de casa
    return [(que, m.group(0)) for que, patron in PRIVADO for m in patron.finditer(limpia)]


# --- Lectura -------------------------------------------------------------------------------------

class Ficha:
    def __init__(self, ruta, corta):
        self.ruta, self.corta, self.datos, self.claves, self.linea = ruta, corta, {}, [], {}
        self.h1, self.secciones, self.lineas, self.errores, self.avisos = '', [], [], [], []

    def error(self, texto, n=0):
        self.errores.append('%s%s: %s' % (self.corta, ':%d' % n if n else '', texto))

    def aviso(self, texto, n=0):
        self.avisos.append('%s%s: %s' % (self.corta, ':%d' % n if n else '', texto))


def leer_valor(f, crudo, n):
    """YAML simple: texto pelado o entre comillas dobles."""
    v = crudo.strip()
    if v.startswith('"'):
        if len(v) < 2 or not v.endswith('"') or v.endswith('\\"') and not v.endswith('\\\\"'):
            f.error('comillas sin cerrar', n)
            return v.strip('"')
        dentro = v[1:-1]
        if re.search(r'(?<!\\)"', dentro):
            f.error('comillas dobles sueltas dentro de un texto entre comillas', n)
        return re.sub(r'\\(["\\])', r'\1', dentro)
    if v.startswith("'"):
        f.error('usar comillas dobles, no simples', n)
    elif v and v[0] in '[]{}&*!|>%@`,#' or v.startswith('- '):
        f.error('valor que YAML lee distinto: ponerlo entre comillas dobles', n)
    elif re.search(r':(\s|$)|\s#', v):
        f.error('texto con ":" o "#" sin comillas dobles', n)
    return v


def leer(ruta, corta):
    f = Ficha(ruta, corta)
    with open(ruta, 'rb') as a:
        crudo = a.read()
    try:
        texto = crudo.decode('utf-8')
    except UnicodeDecodeError as e:
        f.error('no es UTF-8 (%s)' % e)
        return f
    if texto.startswith('\ufeff'):
        f.error('sobra la marca BOM al principio')
        texto = texto[1:]
    if '\r' in texto:
        f.error('saltos de linea de Windows: usar LF')
        texto = texto.replace('\r\n', '\n').replace('\r', '\n')
    if not texto.endswith('\n'):
        f.aviso('falta el salto de linea final')
    f.lineas = texto.split('\n')
    if f.lineas[0] != '---' or '---' not in f.lineas[1:]:
        f.error('falta el frontmatter entre ---', 1)
        return f
    fin = f.lineas.index('---', 1)

    actual = None
    for n, linea in enumerate(f.lineas[1:fin], 2):
        if linea != linea.rstrip():
            f.error('espacios al final de la linea', n)
        m = re.match(r'^  - (.*)$', linea)
        if m:
            if actual is None or not isinstance(f.datos[actual], list):
                f.error('elemento de lista fuera de una lista', n)
                continue
            f.datos[actual].append(leer_valor(f, m.group(1), n))
            continue
        m = re.match(r'^([a-z_]+):(?: (.*))?$', linea)
        if not m:
            f.error('linea que no se entiende: %r' % linea[:60], n)
            continue
        actual = m.group(1)
        if actual in f.datos:
            f.error('clave repetida: ' + actual, n)
        f.claves.append(actual)
        f.linea[actual] = n
        f.datos[actual] = leer_valor(f, m.group(2), n) if m.group(2) is not None else []

    seccion = None
    for n, linea in enumerate(f.lineas[fin + 1:], fin + 2):
        if linea.startswith('# '):
            if f.h1:
                f.error('hay mas de un titulo con #', n)
            f.h1 = linea[2:]
        elif linea.startswith('## '):
            seccion = (linea[3:].strip(), [])
            f.secciones.append(seccion)
        elif seccion:
            seccion[1].append(linea)
        elif linea.strip():
            f.error('texto suelto antes de la primera seccion', n)
    return f


def plano(lineas):
    """Markdown a texto corrido, para mostrarlo en pantalla."""
    t = ' '.join(re.sub(r'^\s*(?:[-*]|\d+\.)\s+', '', x).strip() for x in lineas if x.strip())
    t = re.sub(r'\[([^\]]*)\]\([^)]*\)', r'\1', t)
    t = re.sub(r'\*\*(.+?)\*\*', r'\1', t)
    t = re.sub(r'(?<!\w)[*_](.+?)[*_](?!\w)', r'\1', t)
    return re.sub(r'\s+', ' ', t.replace('`', '')).strip()


# --- Revision ------------------------------------------------------------------------------------

def revisar_campos(f, esquema):
    """Revisa claves, tipos y rangos. Devuelve el objeto listo para el JSON."""
    esperadas = [c[0] for c in esquema]
    faltan, sobran = [c for c in esperadas if c not in f.claves], [c for c in f.claves if c not in esperadas]
    if faltan:
        f.error('faltan claves: ' + ', '.join(faltan))
    if sobran:
        f.error('claves que no van: ' + ', '.join(sobran))
    if not faltan and not sobran and f.claves != esperadas:
        f.error('las claves estan todas, pero en otro orden')

    salida = {}
    for clave, tipo, minimo, maximo in esquema:
        v, n = f.datos.get(clave), f.linea.get(clave, 0)
        vacio = [] if tipo == LISTA else 0 if tipo in (NUMERO, ENTERO) else ''
        if v is None:
            salida[clave] = vacio
            continue
        if tipo == LISTA:
            if not isinstance(v, list):
                f.error(clave + ' tiene que ser una lista', n)
                v = [v]
            if clave == 'frases' and f.datos.get('id') in FRASES_DISTINTAS:
                minimo, maximo = FRASES_DISTINTAS[f.datos['id']]
            if not minimo <= len(v) <= maximo:
                f.error('%s trae %d elementos; van entre %d y %d' % (clave, len(v), minimo, maximo), n)
            if any(not x for x in v):
                f.error(clave + ' tiene un elemento vacio', n)
            if len(set(x.lower() for x in v)) != len(v):
                f.error(clave + ' tiene elementos repetidos', n)
            if clave.startswith('frases'):
                for x in v:
                    if len(x) > LARGO_FRASE:
                        f.aviso('frase de %d letras, no cabe en el globo: %s' % (len(x), x[:50]), n)
            salida[clave] = v
            continue
        if isinstance(v, list):
            f.error(clave + (' esta vacia' if not v else ' no es una lista'), n)
            salida[clave] = vacio
            continue
        if tipo in (NUMERO, ENTERO):
            if not re.match(r'^-?\d+$' if tipo == ENTERO else r'^-?\d+(\.\d+)?$', v):
                f.error('%s no es un %s: %s' % (clave, tipo, v), n)
                salida[clave] = 0
                continue
            x = float(v)
            if not minimo <= x <= maximo:
                f.error('%s vale %s; va entre %s y %s' % (clave, v, minimo, maximo), n)
            salida[clave] = int(x) if x == int(x) else x
            continue
        if not v:
            f.error(clave + ' esta vacia', n)
        if tipo == COLOR and not re.match(r'^#[0-9A-Fa-f]{6}$', v):
            f.error('%s no es un color #RRGGBB: %s' % (clave, v), n)
        salida[clave] = v
    return salida


def revisar_cuerpo(f, secciones, d):
    if f.h1 != '%s — %s' % (d['nombre'], d['titulo']):
        f.error('el titulo del cuerpo tiene que ser "# %s — %s"' % (d['nombre'], d['titulo']))
    nombres = [s[0] for s in f.secciones]
    if nombres != secciones:
        f.error('secciones: %s. Van: %s' % (', '.join(nombres) or 'ninguna', ', '.join(secciones)))
    for nombre, lineas in f.secciones:
        if not any(x.strip() for x in lineas):
            f.error('la seccion "%s" esta vacia' % nombre)
    d['descripcion'] = plano(next((s[1] for s in f.secciones if s[0] == 'Quién es'), []))


def cuenta(f, seccion):
    return sum(1 for s in f.secciones if s[0] == seccion for x in s[1] if re.match(r'^(?:[-*]|\d+\.)\s', x))


def revisar_jugable(f):
    d = revisar_campos(f, JUGABLE)
    revisar_cuerpo(f, SECCIONES_JUGABLE, d)
    if sum(d[k] for k in STATS) != SUMA_STATS:
        f.error('los atributos suman %s y tienen que sumar %d' % (sum(d[k] for k in STATS), SUMA_STATS))
    if d['tipo'] != 'jugable':
        f.error('tipo tiene que ser jugable')
    if d['npc_prioridad'] not in PRIORIDADES:
        f.error('npc_prioridad no existe: %s' % d['npc_prioridad'])
    for k in ('rivalidad', 'socio'):
        if d[k] not in AMIGOS:
            f.error('%s apunta a alguien que no existe: %s' % (k, d[k]))
        elif d[k] == d['id']:
            f.error('%s apunta a si mismo' % k)
    if re.search(r'\d', d['casa_calle']):
        f.error('casa_calle no puede llevar numeros')
    if d['id'] not in AMIGOS:
        f.error('id que no esta en la lista de amigos: %s' % d['id'])
    else:
        poder, recarga, calle = AMIGOS[d['id']]
        if d['poder_id'] != poder:
            f.error('poder_id es %s y va %s' % (d['poder_id'], poder))
        if d['poder_recarga'] != recarga:
            f.error('poder_recarga es %s y va %s' % (d['poder_recarga'], recarga))
        if d['casa_calle'] != (calle or SIN_CALLE):
            f.error('casa_calle es "%s" y va "%s"' % (d['casa_calle'], calle or SIN_CALLE))
    for seccion, a, b in (('Cuando lo maneja la máquina', 3, 5), ('Historias', 2, 4)):
        n = cuenta(f, seccion)
        if not a <= n <= b:
            f.error('"%s" trae %d puntos; van entre %d y %d' % (seccion, n, a, b))
    return d


def revisar_npc(f, lugares):
    d = revisar_campos(f, NPC)
    revisar_cuerpo(f, SECCIONES_NPC, d)
    if d['tipo'] != 'npc':
        f.error('tipo tiene que ser npc')
    if d['clase'] not in CLASES:
        f.error('clase no existe: %s' % d['clase'])
    if lugares:
        for x in d['donde']:
            if x not in lugares and x not in DONDE_EXTRA:
                f.aviso('"%s" no esta en el mapa' % x, f.linea.get('donde', 0))
    return d


def revisar_contenido(f, vetadas):
    for n, linea in enumerate(f.lineas, 1):
        for que, texto in buscar_privado(linea):
            f.error('parece %s: %s' % (que, texto), n)
        if EMOJI.search(linea):
            f.error('lleva emoji y la letra del juego no los tiene', n)
        for p in vetadas:
            if re.search(r'(?<!\w)' + re.escape(p) + r'(?!\w)', linea, re.I):
                f.error('palabra vetada: ' + p, n)


def nombres_del_mapa(ruta):
    try:
        with open(ruta, encoding='utf-8') as a:
            mapa = json.load(a)
    except (OSError, ValueError):
        return set()
    return {x['nombre'] for k in ('lugares', 'calles', 'rotondas', 'agua', 'parques', 'cerros', 'bancas', 'barrios')
            for x in mapa.get(k, []) if isinstance(x, dict) and x.get('nombre')}


def revisar_json(datos):
    """Ultima mano: que JsonUtility lo pueda leer (mismas claves en todos, nada null, nada anidado)."""
    malos = []
    for grupo, esquema in (('jugables', JUGABLE), ('npcs', NPC)):
        claves = [c[0] for c in esquema] + ['descripcion']
        for x in datos[grupo]:
            if list(x) != claves:
                malos.append('%s: claves distintas en el JSON' % x.get('id'))
            for k, v in x.items():
                if not (isinstance(v, (str, int, float)) and not isinstance(v, bool) or isinstance(v, list) and all(isinstance(y, str) for y in v)):
                    malos.append('%s.%s: tipo que JsonUtility no lee' % (x.get('id'), k))
    return malos


def main():
    p = argparse.ArgumentParser(description='Valida las fichas de personajes y genera personajes.json')
    p.add_argument('--fichas', default=os.path.join(JUEGO, 'Personajes'))
    p.add_argument('--salida', default=os.path.join(JUEGO, 'Resources', 'Datos', 'personajes.json'))
    p.add_argument('--mapa', default=os.path.join(JUEGO, 'Resources', 'Datos', 'mapa.json'))
    p.add_argument('--vetadas', help='archivo local con palabras prohibidas, una por linea')
    p.add_argument('--revisar', action='store_true', help='solo valida')
    a = p.parse_args()

    vetadas = []
    if a.vetadas:
        with open(a.vetadas, encoding='utf-8') as x:
            vetadas = [y.strip() for y in x if y.strip()]
    lugares = nombres_del_mapa(a.mapa)
    errores, avisos, fichas = [], [], []
    if not lugares:
        avisos.append('no se pudo leer el mapa: no se revisa el campo donde')

    datos = {'version': 1, 'jugables': [], 'npcs': []}
    for carpeta, grupo in (('Jugables', 'jugables'), ('NPCs', 'npcs')):
        ruta = os.path.join(a.fichas, carpeta)
        if not os.path.isdir(ruta):
            errores.append('no existe la carpeta ' + ruta)
            continue
        for nombre in sorted(os.listdir(ruta)):
            if nombre.endswith('.meta'):
                continue
            if not re.match(r'^[a-z0-9_]+\.md$', nombre):
                errores.append('%s/%s: el archivo tiene que llamarse <id>.md, en minusculas y sin tildes' % (carpeta, nombre))
                continue
            f = leer(os.path.join(ruta, nombre), carpeta + '/' + nombre)
            fichas.append(f)
            if not f.claves:
                continue
            d = revisar_jugable(f) if grupo == 'jugables' else revisar_npc(f, lugares)
            if d['id'] != nombre[:-3]:
                f.error('el id es "%s" y el archivo se llama %s' % (d['id'], nombre))
            revisar_contenido(f, vetadas)
            datos[grupo].append(d)
    for f in fichas:
        errores += f.errores
        avisos += f.avisos

    ids = [x['id'] for g in ('jugables', 'npcs') for x in datos[g]]
    errores += ['id repetido: ' + i for i in sorted(set(i for i in ids if ids.count(i) > 1))]
    errores += ['falta la ficha de ' + i for i in list(AMIGOS) + sorted(NPC_FIJOS) if i not in ids]
    dueno = {}
    for g in ('jugables', 'npcs'):
        for x in datos[g]:
            for y in x['frases']:
                dueno.setdefault(re.sub(r'\W+', ' ', y.lower()).strip(), []).append(x['id'])
    avisos += ['frase repetida entre %s: "%s"' % (' y '.join(v), k) for k, v in sorted(dueno.items()) if len(v) > 1 and k]

    orden = list(AMIGOS)
    datos['jugables'].sort(key=lambda x: orden.index(x['id']) if x['id'] in AMIGOS else 99)
    errores += revisar_json(datos)

    for x in avisos:
        print('aviso  ' + x)
    for x in errores:
        print('ERROR  ' + x)
    print('%d jugables, %d NPC, %d errores, %d avisos' % (len(datos['jugables']), len(datos['npcs']), len(errores), len(avisos)))
    if errores:
        print('No se escribio el JSON.')
        return 1
    if not a.revisar:
        temporal = a.salida + '.tmp'
        os.makedirs(os.path.dirname(os.path.abspath(a.salida)), exist_ok=True)
        with open(temporal, 'w', encoding='utf-8', newline='\n') as x:
            json.dump(datos, x, ensure_ascii=False, indent=1, allow_nan=False)
            x.write('\n')
        os.replace(temporal, a.salida)
        print('Listo: ' + a.salida)
    return 0


if __name__ == '__main__':
    sys.exit(main())
