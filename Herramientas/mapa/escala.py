"""Agranda o achica un mapa completo. Lo usan hacer_mapa.py (al exportar) y dibujar_mapa.py (al leer).

El pueblo se diseña en metros de tabla y se exporta más grande para que las casas queden lejos.
Se agrandan posiciones, calles, agua, cerros y edificios; las alturas, menos. Los muebles de calle,
los autos y los árboles conservan su tamaño y solo se mueven.
"""
ESCALA, ESCALA_ALTO = 1.3, 1.1

PUNTOS = {"pos", "puntos", "contorno", "contornos", "huecos", "entrada", "reja", "acceso", "otros_puntos", "arbolitos", "mirador", "anclas", "nodos", "min", "max"}
LARGOS = {"tam", "ancho", "vereda", "largo", "radio", "isla"}
FIJOS = {"objetos", "autos", "arboles", "bancas", "caseta"}  # aquí solo se mueve la posición
SIN_TOCAR = {"unidades", "ejes", "velocidades"}


def _por(v, f): return [_por(x, f) for x in v] if isinstance(v, list) else v if v is None else round(v * f, 3)


def escalar(o, f=ESCALA, h=ESCALA_ALTO, fijo=False):
    """Copia de o con las medidas multiplicadas: f en planta y h en altura."""
    if isinstance(o, list): return [escalar(x, f, h, fijo) for x in o]
    if not isinstance(o, dict): return o
    r = {}
    for k, v in o.items():
        if k in SIN_TOCAR: r[k] = v
        elif k in PUNTOS: r[k] = _por(v, f)
        elif k == "aristas": r[k] = [[a, b, c, round(d * f, 3)] for a, b, c, d in v]
        elif not fijo and k in LARGOS: r[k] = _por(v, f)
        elif not fijo and k == "alto": r[k] = round(v * h, 3)
        else: r[k] = escalar(v, f, h, fijo or k in FIJOS)
    return r
