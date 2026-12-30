#!/usr/bin/env python3
"""Dibuja Docs/mapa.png desde mapa.json: lámina cenital low-poly del pueblo.

    python dibujar_mapa.py                 json -> svg -> png (2518 px de ancho, unos 50 s)
    python dibujar_mapa.py --svg otro.svg  guarda también el svg

Necesita Python 3.12+, shapely, numpy y pillow, y node con playwright para pasar el svg a png.
"""
import json
import math
import random
import subprocess
import sys
import tempfile
from html import escape
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont
from shapely import delaunay_triangles
from shapely.geometry import LineString, MultiPoint, Point, Polygon, box
from shapely.ops import unary_union
from shapely.prepared import prep

sys.dont_write_bytecode = True  # no dejar __pycache__ en el proyecto
sys.path.insert(0, str(Path(__file__).resolve().parent))
from escala import escalar

RAIZ = Path(__file__).resolve().parents[2]
M = json.loads((RAIZ / "Assets/Candelaria/Resources/Datos/mapa.json").read_text(encoding="utf-8"))
ESCALA = M["escala"]; M = escalar(M, 1 / ESCALA, 1 / 1.1)  # se dibuja en metros de tabla; la regla de abajo va en metros del juego
PNG = RAIZ / "Docs/mapa.png"
ALTO, MARGEN, PIE = 3200, 40, 188  # PIE: franja de la leyenda, debajo del mapa
(X0, Z0), (X1, Z1) = M["limites"]["min"], M["limites"]["max"]
K = (ALTO - 2 * MARGEN) / (Z1 - Z0)
ANCHO = round((X1 - X0) * K + 2 * MARGEN)
azar = random.Random(M["semilla"])
CASAS = [c for c in M["casas"] if not c["afuera"]]

# --- paleta
PASTO = ["#a7b585", "#adb98a", "#a1b080", "#b2bd90", "#a9b687"]
ASFALTO, ASFALTO2, VEREDA, VEREDA2, LINEA_A = "#656f79", "#515860", "#cfcdd0", "#b4a69d", "#f0c64a"
SOMBRA, MARINO, ROCA = "#071b33", "#0d2340", "#878a91"
AGUA_C, AGUA_L, AGUA_S = "#6fb3d9", "#9ad0ec", "#4d93bd"
AMIGO, AMIGO_O, INICIO = "#ff7a2f", "#b8430c", "#8f2f86"
CREMA = "#fff7e3"
COLOR_TIPO = {"disco": "#8f2f86", "comida": "#d2553f", "bar": "#2f7a5c", "bencinera": "#e08a1e", "mall": "#3f74b5", "supermercado": "#3f74b5", "tienda": "#2f8c9a", "botilleria": "#7a5cc0", "obra": "#b5742a", "salud": "#d23c55", "deporte": "#2f8f4e", "pacos": "#4c6a3f",
              "iglesia": "#7a6a55", "hito": "#6a5fa8", "parque": "#2f8f4e", "colegio": "#8a5a2e", "metro": "#c22f2f", "diversiones": "#c9469a"}


def X(x): return (x - X0) * K + MARGEN
def Y(z): return (z - Z0) * K + MARGEN
def P(p): return X(p[0]), Y(p[1])
def n(v): return f"{v:.1f}".rstrip("0").rstrip(".")
def ruta(ps, cerrar=True): return "M" + "L".join(f"{n(X(x))} {n(Y(z))}" for x, z in ps) + ("Z" if cerrar else "")


def d_geo(g):
    if g.is_empty: return ""
    ps = [g] if g.geom_type == "Polygon" else [p for p in g.geoms if p.geom_type == "Polygon"]
    return "".join(ruta(p.exterior.coords[:-1]) + "".join(ruta(i.coords[:-1]) for i in p.interiors) for p in ps)


def tono(c, f):
    """f < 1 oscurece, f > 1 aclara."""
    r = [int(c[i:i + 2], 16) for i in (1, 3, 5)]
    r = [v * f if f <= 1 else v + (255 - v) * (f - 1) for v in r]
    return "#" + "".join(f"{max(0, min(255, round(v))):02x}" for v in r)


def frente(r): a = math.radians(r); return math.sin(a), -math.cos(a)
def lado(r): a = math.radians(r); return math.cos(a), math.sin(a)
def en(p, r, ad=0.0, de=0.0):
    (tx, tz), (fx, fz) = lado(r), frente(r)
    return p[0] + fx * ad + tx * de, p[1] + fz * ad + tz * de
def rect(o, m=0.0, w=None, d=None):
    w, d = (w or o["tam"][0]) + 2 * m, (d or o["tam"][1]) + 2 * m
    return [en(o["pos"], o["rot"], d / 2 * b, w / 2 * a) for a, b in ((-1, 1), (1, 1), (1, -1), (-1, -1))]


FUENTES = {}
def ancho_texto(t, px, peso=700):
    if peso not in FUENTES:
        FUENTES[peso] = None
        for f in (f"/usr/share/fonts/opentype/inter/Inter-{'ExtraBold' if peso >= 800 else 'Bold' if peso >= 700 else 'SemiBold'}.otf", "C:/Windows/Fonts/segoeuib.ttf", "/System/Library/Fonts/Helvetica.ttc", "DejaVuSans-Bold.ttf"):
            try: FUENTES[peso] = ImageFont.truetype(f, 100); break
            except OSError: pass
    f = FUENTES[peso]
    return f.getlength(t) * px / 100 if f else len(t) * px * 0.6


sal = []
def add(s): sal.append(s)
def camino(d, relleno="none", **a):
    if d: add(f'<path d="{d}" fill="{relleno}"' + "".join(f' {k.replace("_", "-")}="{v}"' for k, v in a.items()) + "/>")


# =====================================================================================
# TERRENO
# =====================================================================================
calles = {c["id"]: c for c in M["calles"]}
linea = {k: LineString(c["puntos"]) for k, c in calles.items()}
rodadas = [k for k, c in calles.items() if c["rodada"]]
rot_ = [(Point(r["pos"]), r["radio"], r["isla"]) for r in M["rotondas"]]
def franja(k, extra):
    """Igual que en hacer_mapa.py: la punta es redonda solo si la calle no tiene salida."""
    m = lambda o: calles[o]["ancho"] / 2 + (calles[o]["vereda"] if extra else 0); ps = calles[k]["puntos"]; g = [linea[k].buffer(m(k), cap_style="flat")]
    for p, ciega in zip((ps[0], ps[-1]), calles[k]["ciega"]):
        otras = [o for o in rodadas if o != k and p in calles[o]["puntos"]]; g.append(Point(p).buffer(m(k) if ciega or ps[0] == ps[-1] else min(m(k), max(m(o) for o in otras))))
        if len(otras) == 1 and m(otras[0]) < m(k) and p in (calles[otras[0]]["puntos"][0], calles[otras[0]]["puntos"][-1]):
            o = linea[otras[0]]; q = o.interpolate(14 if o.project(Point(p)) < 1 else o.length - 14); g.append(unary_union([Point(p).buffer(m(k)), q.buffer(m(otras[0]))]).convex_hull)
    return unary_union(g)


calzada = unary_union([franja(k, False) for k in rodadas] + [p.buffer(r) for p, r, _ in rot_]).buffer(3).buffer(-3)
borde = unary_union([franja(k, True) for k in rodadas] + [p.buffer(r + 3) for p, r, _ in rot_]).buffer(2).buffer(-2)
marco = box(X0, Z0, X1, Z1)


def facetas(g, colores, paso, semilla):
    """Triangula una zona y le da a cada cara un tono apenas distinto."""
    a = random.Random(semilla); x0, z0, x1, z1 = g.bounds
    ps = [(x0 + (i + a.uniform(.1, .9)) * paso, z0 + (j + a.uniform(.1, .9)) * paso) for i in range(-1, int((x1 - x0) / paso) + 2) for j in range(-1, int((z1 - z0) / paso) + 2)]
    grupos = {}
    for t in delaunay_triangles(MultiPoint(ps)).geoms:
        c = t.intersection(g)
        if not c.is_empty: grupos.setdefault(a.choice(colores), []).append(d_geo(c) if c.geom_type in ("Polygon", "MultiPolygon") else "")
    for c, ds in grupos.items(): camino("".join(ds), c, stroke=c, stroke_width=0.6)


def terreno():
    facetas(marco, PASTO, 46, 1)
    for p in M["parques"]:
        g = Polygon(p["contorno"]).buffer(0); base = {"golf": "#8fbf6c", "plaza": "#93b574", "parque": "#97b877"}[p["tipo"]]
        facetas(g, [base, tono(base, 1.08), tono(base, .96)], 22, p["id"])
        camino(d_geo(g), stroke=tono(base, .8), stroke_width=1.6)
        if p["tipo"] == "golf":
            a = random.Random(9); q = g.buffer(-14)
            for i in range(60):
                x0, z0, x1, z1 = q.bounds; c = (a.uniform(x0, x1), a.uniform(z0, z1))
                if not q.contains(Point(c)) or any(math.dist(c, o) < 46 for o in golf): continue
                golf.append(c); r = [(c[0] + a.uniform(9, 15) * math.cos(t), c[1] + a.uniform(7, 12) * math.sin(t)) for t in [j * math.pi / 5 for j in range(10)]]
                camino(d_geo(Polygon(r).buffer(3).buffer(0)), "#a9d583")
                camino(d_geo(Point(c[0] + 13, c[1] + 5).buffer(3.6, 4)), "#ecdcae")
        elif p["tipo"] == "plaza":
            c = g.representative_point(); x0, z0, x1, z1 = g.bounds
            cruz = unary_union([LineString([(x0, z0), (x1, z1)]).buffer(1.1), LineString([(x0, z1), (x1, z0)]).buffer(1.1), g.centroid.buffer(4.5, 6)]).intersection(g)
            camino(d_geo(cruz), "#d9cbb0")


golf = []


def cerros():
    for c in M["cerros"]:
        nn = len(c["niveles"]); base = Polygon(c["contorno"]).buffer(0)
        for i, niv in enumerate(c["niveles"]):
            g = Polygon(niv["contorno"]).buffer(0).intersection(marco); t = i / max(1, nn - 1)
            if g.is_empty: continue
            col = mezcla("#8aa568", "#b3ab8b", t / .7) if t < .7 else mezcla("#b3ab8b", tono(ROCA, 1.15), (t - .7) / .3 * (1 if c["alto"] > 40 else .3))
            camino(d_geo(g), SOMBRA, transform="translate(4 7)", opacity=.2)
            facetas(g, [col, tono(col, 1.07), tono(col, .95), tono(col, 1.03)], 26, c["id"] + str(i))
            camino(d_geo(g), stroke=tono(col, .78), stroke_width=1.5, stroke_linejoin="round")


def mezcla(a, b, t):
    t = max(0, min(1, t)); return "#" + "".join(f"{round(int(a[i:i + 2], 16) * (1 - t) + int(b[i:i + 2], 16) * t):02x}" for i in (1, 3, 5))


def agua():
    for a in sorted(M["agua"], key=lambda a: a["tipo"] == "rio"):  # el río tapa la desembocadura del estero
        if a["tipo"] == "laguna":
            g = Polygon(a["contorno"]); camino(d_geo(g.buffer(2.2, 3)), "#d8c79c"); camino(d_geo(g), AGUA_S); camino(d_geo(g.buffer(-1).intersection(translate(g, 1, 1.4))), AGUA_C)
            for f in (-7, -12): camino(d_geo(g.buffer(f)), stroke=AGUA_L, stroke_width=1.6, stroke_dasharray="26 34", opacity=.7)
            continue
        l = LineString(a["puntos"]); w = a["ancho"] / 2; g = l.buffer(w, join_style="round").intersection(marco)
        if a["tipo"] == "canal":
            camino(d_geo(g.buffer(1.4)), "#d6d2c6"); camino(d_geo(g), "#9b9a95"); f = l.buffer(w - 1.2).intersection(marco)
            camino(d_geo(f), "#7f8285"); h = l.buffer(w - 3.4).intersection(marco); camino(d_geo(h), AGUA_C)
            camino(ruta(a["puntos"], False), stroke=AGUA_L, stroke_width=2.4, stroke_dasharray="40 26 14 30", clip_path="url(#mapa)")
            camino(ruta([(x + 1.6, z) for x, z in a["puntos"]], False), stroke="#ffffff", stroke_width=1.2, stroke_dasharray="16 50", opacity=.6, clip_path="url(#mapa)")
        else:
            camino(d_geo(g.buffer(3.2, 3)), "#cfc09a"); camino(d_geo(g.buffer(1.2)), "#a99c7c"); camino(d_geo(g), AGUA_S); camino(d_geo(g.intersection(translate(g, 0, 2.2))), AGUA_C)
            for i, dz in enumerate((-9, -5, -1, 4, 8, 11)):
                camino(ruta([(x, z + dz) for x, z in a["puntos"]], False), stroke=AGUA_L if i % 2 else "#ffffff", stroke_width=2.2 if i % 2 else 1.3, stroke_dasharray=f"{34 + i * 9} {50 + i * 17} {12 + i * 4} {70 - i * 5}", opacity=.75, stroke_linecap="round", clip_path="url(#mapa)")


def translate(g, dx, dz):
    from shapely.affinity import translate as t
    return t(g, dx, dz)


# =====================================================================================
# CALLES
# =====================================================================================
def dib_calles():
    for p in M["patios"]:
        g = unary_union([Polygon(q).buffer(0) for q in p["contornos"]]).difference(unary_union([Polygon(q).buffer(.1) for q in p["huecos"]])); facetas(g, ["#b5b1a8", "#bab6ad", "#b0aca3"], 17, p["id"])
    # lotes y atajos van por debajo de la vereda
    for e in M["edificios"]:
        if "lote" in e: camino(ruta(rect(e["lote"], -0.2)), azar.choice(["#b9c596", "#bfc99d", "#b3c08f", "#c6c7a2"]))
        elif e["tipo"] in ("bodega", "galpon"): camino(ruta(rect(e, .8)), "#a39e94")
        elif e["tipo"] in ("local", "casa_continua"): camino(ruta(rect(e, 1.6)), "#b9b0a2")
        else: camino(ruta(rect(e, 2.4)), "#bdc49f")
    for k, c in calles.items():
        d = ruta(c["puntos"], False)
        if c["tipo"] == "callejon":
            camino(d, stroke=tono(VEREDA2, .82), stroke_width=n(c["ancho"] * K + 3)); camino(d, stroke=VEREDA2, stroke_width=n(c["ancho"] * K)); camino(d, stroke=tono(VEREDA2, 1.35), stroke_width=1.6, stroke_dasharray="3 8")
        elif c["tipo"] == "sendero":
            camino(d, stroke="#7b6a4c", stroke_width=6.5, stroke_linecap="round", stroke_linejoin="round"); camino(d, stroke="#e3cf9e", stroke_width=4, stroke_dasharray="9 6", stroke_linejoin="round")
    b, c = borde.intersection(marco), calzada.intersection(marco)
    camino(d_geo(b), SOMBRA, transform="translate(3 4)", opacity=.18); camino(d_geo(b), VEREDA, stroke="#a9a6a8", stroke_width=1.4)
    camino(d_geo(c), "#8d8f94"); camino(d_geo(c.buffer(-0.35)), ASFALTO)
    chicas = unary_union([linea[k].buffer(calles[k]["ancho"] / 2 - .35, cap_style="flat") for k in rodadas if calles[k]["tipo"] != "avenida"]).difference(unary_union([linea[k].buffer(calles[k]["ancho"] / 2 + .2) for k in rodadas if calles[k]["tipo"] == "avenida"]))
    camino(d_geo(chicas.intersection(marco)), "#6e7781")
    # líneas: se cortan antes de cada cruce
    esquinas = unary_union([Point(q["pos"]).buffer(max(calles[k]["ancho"] for k in q["calles"]) / 2 + 4.2) for q in M["cruces"] if sum(calles[k]["rodada"] for k in q["calles"]) > 1] + [p.buffer(r + 2) for p, r, _ in rot_])
    for k in rodadas:
        t = calles[k]["tipo"]; g = linea[k].intersection(marco).difference(esquinas)
        for s in ([g] if g.geom_type == "LineString" else g.geoms):
            if s.length < 5 or t == "pasaje": continue
            d = ruta(s.coords, False)
            if t == "avenida":
                camino(d, stroke=LINEA_A, stroke_width=2.4, stroke_dasharray="13 10")
                for m in (-1, 1):
                    o = s.parallel_offset(5.7, "left" if m < 0 else "right")
                    for t in ([o] if o.geom_type == "LineString" else o.geoms): camino(ruta(t.coords, False) if t.length > 8 else "", stroke="#c9cdd2", stroke_width=1.1, opacity=.55)
            else: camino(d, stroke=LINEA_A, stroke_width=1.7, stroke_dasharray="8 9", opacity=.85)
    # pasos de cebra en las avenidas
    for q in M["cruces"]:
        ks = [k for k in q["calles"] if calles[k]["rodada"]]
        if len(ks) < 2 or any(p.distance(Point(q["pos"])) < r for p, r, _ in rot_): continue
        for k in ks:
            if calles[k]["tipo"] == "pasaje": continue
            l = linea[k]; s = l.project(Point(q["pos"])); otro = max(calles[o]["ancho"] / 2 for o in ks if o != k)
            for sg in (1, -1):
                a = s + sg * (otro + 2.6)
                if not 2 < a < l.length - 2 or any(abs(l.project(Point(o["pos"])) - a) < 6 and o is not q for o in M["cruces"] if k in o["calles"]): continue
                u, v = l.interpolate(a - .6), l.interpolate(a + .6); m = calles[k]["ancho"] / 2 - .5; dx, dz = v.x - u.x, v.y - u.y; h = math.hypot(dx, dz); dx, dz = dx / h, dz / h; c = l.interpolate(a)
                camino(ruta([(c.x - dz * m, c.y + dx * m), (c.x + dz * m, c.y - dx * m)], False), stroke="#e9e7e2", stroke_width=n(2 * K * .85), stroke_dasharray="2.6 2.4", opacity=.92)
    for e in M["eventos"]:  # lomos de toro pintados en la calzada
        if e["tipo"] != "lomo_de_toro": continue
        k = next(k for k in rodadas if calles[k]["nombre"] == e["calle"]); a = calles[k]["ancho"] / 2 - .4; f = 1.7 if "gigante" in e["nombre"] else .9
        for j in range(e["cantidad"]):
            q = en(e["pos"], e["rot"], (j - (e["cantidad"] - 1) / 2) * 5); o = dict(pos=q, rot=e["rot"]); camino(ruta(rect(o, w=2 * a, d=2 * f)), "#8a4a2c", stroke="#5b2f1b", stroke_width=1.2)
            camino(ruta([en(q, e["rot"], 0, -a + .5), en(q, e["rot"], 0, a - .5)], False), stroke="#ffd84a", stroke_width=n(1.5 * f * K), stroke_dasharray="5 5")
    for b in M["bandejones"]:
        g = Polygon(b["contorno"]); camino(d_geo(g), "#f2eee4"); facetas(g.buffer(-.45), ["#8fc06a", "#98c973", "#87b863"], 5, b["id"])
        for m in (-.8, .8): camino(ruta([en(b["pos"], b["rot"], 3.4, m - 5.4), en(b["pos"], b["rot"], 1.6, m - 2.2), en(b["pos"], b["rot"], 0, m)], False), stroke="#3b3a35", stroke_width=2, opacity=.6)
    for r in M["rotondas"]:
        x, z = P(r["pos"]); R = r["isla"] * K
        add(f'<circle cx="{n(x)}" cy="{n(z)}" r="{n(R + 5)}" fill="#d8d5d2"/><circle cx="{n(x)}" cy="{n(z)}" r="{n(R)}" fill="#86b565"/>')
        for i in range(9):
            t = i * math.tau / 9; add(f'<circle cx="{n(x + R * .68 * math.cos(t))}" cy="{n(z + R * .68 * math.sin(t))}" r="2.6" fill="#ffe9a8" stroke="#f2a23a" stroke-width="1.2"/>')


def dib_puentes():
    for p in M["puentes"]:
        o = dict(pos=p["pos"], tam=[p["ancho"], p["largo"]], rot=p["rot"]); k = calles[p["calle_id"]]
        camino(ruta(rect(o)), SOMBRA, transform="translate(6 9)", opacity=.35); camino(ruta(rect(o)), "#dcd8d2", stroke="#8f8b86", stroke_width=1.5); camino(ruta(rect(o, w=k["ancho"])), "#5b646e")
        u, v = en(p["pos"], p["rot"], p["largo"] / 2), en(p["pos"], p["rot"], -p["largo"] / 2)
        camino(ruta([u, v], False), stroke=LINEA_A, stroke_width=2.2, stroke_dasharray="12 9")
        for sg in (-1, 1):
            a, b = en(p["pos"], p["rot"], p["largo"] / 2, sg * p["ancho"] / 2), en(p["pos"], p["rot"], -p["largo"] / 2, sg * p["ancho"] / 2)
            camino(ruta([a, b], False), stroke="#6d6a68", stroke_width=4.4); camino(ruta([a, b], False), stroke="#f4f1ea", stroke_width=2.4)


# =====================================================================================
# COSAS CON ALTURA
# =====================================================================================
def sube(h): return h * .3 if h <= 7 else 2.1 + (h - 7) * .1  # cuánto se corre el techo al norte: poco, para no tapar la calle
def caja(ps, alto, color, techo, borde_techo=None):
    """Prisma visto casi desde arriba: paredes que dan al sur y techo corrido."""
    h = sube(alto); s = ""
    for i in range(len(ps)):
        a, b = ps[i], ps[(i + 1) % len(ps)]; nx, nz = b[1] - a[1], -(b[0] - a[0]); m = math.hypot(nx, nz) or 1; nz /= m; nx /= m
        if nz <= 0.02: continue
        s += f'<path d="{ruta([a, b, (b[0], b[1] - h), (a[0], a[1] - h)])}" fill="{tono(color, .62 + .2 * nz - .1 * nx)}"/>'
        if alto > 4.5:
            for f in range(max(1, round((alto - 1) / 3.1))):
                y = (f + .55) * 3.1 * h / alto; u = .8 / m if m > 3 else .2
                p, q = (a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u - y), (b[0] - (b[0] - a[0]) * u, b[1] - (b[1] - a[1]) * u - y)
                s += f'<path d="{ruta([p, q], False)}" stroke="{"#ffe6a0" if azar.random() < .3 else "#dfeaf2"}" stroke-width="1.5" stroke-dasharray="3 2.6" opacity=".8"/>'
    t = [(x, z - h) for x, z in ps]
    return s + f'<path d="{ruta(t)}" fill="{techo}" stroke="{borde_techo or tono(techo, .72)}" stroke-width="1.1" stroke-linejoin="round"/>', t


def techo_de(tipo, t, color):
    """Dos o cuatro aguas sobre el techo ya corrido."""
    a, b, c, d = t
    if math.dist(a, b) < math.dist(b, c): a, b, c, d = b, c, d, a
    m = lambda p, q, f=.5: (p[0] + (q[0] - p[0]) * f, p[1] + (q[1] - p[1]) * f)
    u, v = m(a, d), m(b, c)
    if tipo == "cuatro_aguas": f = min(.45, math.dist(a, d) / 2 / math.dist(a, b)); u, v = m(u, v, f), m(v, u, f / (1 - f) if f < .5 else .5)
    s = ""
    for cara in ([a, b, v, u], [b, c, v], [c, d, u, v], [d, a, u]):
        nx = sum(p[0] for p in cara[:2]) / 2 - (u[0] + v[0]) / 2; nz = sum(p[1] for p in cara[:2]) / 2 - (u[1] + v[1]) / 2; h = math.hypot(nx, nz) or 1
        s += f'<path d="{ruta(cara)}" fill="{tono(color, 1 - .2 * nz / h - .1 * nx / h if nz + nx / 2 > 0 else 1 + .16 * -nz / h + .05)}"/>'
    return s + f'<path d="{ruta([u, v], False)}" stroke="{tono(color, 1.35)}" stroke-width="1.3"/>'


def edificio(e, resalta=None):
    color, ct = e["color"], resalta or e.get("color_techo") or tono(e["color"], 1.25); s, t = caja(rect(e), e["alto"], color, ct)
    if e.get("techo") in ("dos_aguas", "cuatro_aguas"): s += techo_de(e["techo"], t, ct)
    else:
        g = Polygon(t).buffer(-0.9, join_style="mitre")
        if not g.is_empty and g.geom_type == "Polygon":
            s += f'<path d="{d_geo(g)}" fill="{tono(ct, 1.12)}"/>'
            for _ in range(max(1, int(g.area // 70))):
                x0, z0, x1, z1 = g.bounds; c = (azar.uniform(x0, x1), azar.uniform(z0, z1)); q = Polygon([en(c, e["rot"], b * 1, a * 1.3) for a, b in ((-1, 1), (1, 1), (1, -1), (-1, -1))])
                if g.buffer(-.5).contains(q): s += f'<path d="{d_geo(translate(q, .5, .6))}" fill="{SOMBRA}" opacity=".3"/><path d="{d_geo(q)}" fill="#e4e6e6"/>'
    if e.get("en_obra"):  # casa a medio construir: vigas a la vista
        (a, b, c, d) = t; u = lambda p, q, f: (p[0] + (q[0] - p[0]) * f, p[1] + (q[1] - p[1]) * f)
        for f in (.2, .4, .6, .8): s += f'<path d="{ruta([u(a, b, f), u(d, c, f)], False)}" stroke="#a5662f" stroke-width="2"/>'
        s += f'<path d="{ruta([u(a, d, .5), u(b, c, .5)], False)}" stroke="#d08a45" stroke-width="2.6"/>'
    if e.get("toldo"):
        w = e["tam"][0] / 2 - .6; f = e["tam"][1] / 2
        if frente(e["rot"])[1] > -.3: s += f'<path d="{ruta([en(e["pos"], e["rot"], f, -w), en(e["pos"], e["rot"], f, w), en(e["pos"], e["rot"], f + 1.3, w), en(e["pos"], e["rot"], f + 1.3, -w)])}" fill="{e["toldo"]}"/>'
    return s


def gasolinera(l):
    """Tienda al fondo y techo de los surtidores adelante."""
    w, d = l["tam"]; piso = f'<path d="{ruta(rect(l))}" fill="#a7a9ab" stroke="#8b8d90" stroke-width="1"/>'
    tienda = dict(l, pos=en(l["pos"], l["rot"], -d / 2 + 4.2), tam=[w - 2, 7.4], alto=4.5, techo="plano", color_techo="#ece7da")
    ala = dict(l, pos=en(l["pos"], l["rot"], d / 2 - 7), tam=[w - 5, 8.4], alto=5.5)
    s1 = edificio(tienda); s2 = "".join(f'<path d="{ruta(rect(dict(l, pos=en(ala["pos"], l["rot"], 0, u * w * .22), tam=[1.6, 4])))}" fill="#e9e6df"/>' for u in (-1, 1)); s3, t = caja(rect(ala), 5.5, l["color"], l["color"]); g = Polygon(t).buffer(-1, join_style="mitre")
    s3 = f'<path d="{ruta([(x + 1.6, z + 2) for x, z in rect(ala)])}" fill="{SOMBRA}" opacity=".28"/>' + s3 + f'<path d="{d_geo(g)}" fill="{tono(l["color"], 1.55)}"/>'
    return piso + (s1 + s2 + s3 if ala["pos"][1] > tienda["pos"][1] else s2 + s3 + s1)


def abierto(l):
    """Lugares sin edificio: canchas, juegos, domos, medialuna, pumptrack."""
    w, d = l["tam"]; p, r = l["pos"], l["rot"]; q = lambda c, relleno, extra="": f'<path d="{ruta(c)}" fill="{relleno}" {extra}/>'; blanca = 'stroke="#f6f6ee" stroke-width="2"'
    i = l["id"]; R = lambda ad, de, ww, dd: rect(dict(pos=en(p, r, ad, de), tam=[ww, dd], rot=r))
    if i in ("cancha_cda", "canchas_puente", "estadio"):
        s = q(rect(l), "#6fa95c", 'stroke="#5a8f49" stroke-width="1.5"')
        for j in range(0, 8, 2): s += q(R(0, -w / 2 + w / 16 + j * w / 8, w / 8, d), "#7cb768")
        s += q(R(0, 0, w - 5, d - 5), "none", blanca)
        for f in ((0,) if i != "cancha_cda" else (-.28, 0, .28)): s += f'<path d="{ruta([en(p, r, d / 2 - 2.5, f * w), en(p, r, -d / 2 + 2.5, f * w)], False)}" {blanca}/>'
        for sg in (-1, 1): s += f'<path d="{ruta([en(p, r, 3, sg * (w / 2 - 2.5)), en(p, r, -3, sg * (w / 2 - 2.5))], False)}" stroke="#ffe08a" stroke-width="4.5"/>'
        return s
    if i == "obra":
        s = q(rect(l), "#c4a877", 'stroke="#8d7446" stroke-width="1.6" stroke-dasharray="7 5"') + q(R(-1, 2, w * .66, d * .62), SOMBRA, 'opacity=".3" transform="translate(9 12)"') + q(R(-1, 2, w * .66, d * .62), "#cfcabd", 'stroke="#8f8a7d" stroke-width="1.6"')
        for a in range(5):
            for b in range(4): s += q(R(-1 + (b - 1.5) * d * .19, 2 + (a - 2) * w * .15, 1, 1), "#7d7a70")
        for b in (-.24, 0, .24): s += f'<path d="{ruta([en(p, r, b * d - 1, 2 - w * .33), en(p, r, b * d - 1, 2 + w * .33)], False)}" stroke="#b5642f" stroke-width="2.4"/>'
        g0, g1, g2 = en(p, r, d * .36, -w * .38), en(p, r, -d * .2, w * .3), en(p, r, d * .46, -w * .49)
        s += f'<path d="{ruta([g2, g0, g1], False)}" stroke="#6b4a12" stroke-width="7"/><path d="{ruta([g2, g0, g1], False)}" stroke="#ffc83d" stroke-width="4.4" stroke-dasharray="7 2.5"/>' + q(rect(dict(pos=g0, tam=[3, 3], rot=r + 45)), "#e8a21f", 'stroke="#6b4a12" stroke-width="1.4"')
        return s + q(R(d * .36, w * .3, 6, 2.6), "#3f7fa8", 'stroke="#22465e" stroke-width="1.2"')
    if i == "santuario":  # dos canchas de pádel y el food truck
        s = q(rect(l), "#b9b0a2")
        for a in (-1, 1): s += q(R(-3.5, a * w / 4 - 1.5 * a, w / 2 - 5, d - 11), "#3b7fc0", 'stroke="#dfeaf2" stroke-width="2.4"') + f'<path d="{ruta([en(p, r, -3.5, a * (w / 4 - 1.5) - w / 4 + 3.4), en(p, r, -3.5, a * (w / 4 - 1.5) + w / 4 - 3.4)], False)}" {blanca}/>'
        return s + q(R(d / 2 - 3.6, 4, 7.4, 3), SOMBRA, 'opacity=".3" transform="translate(3 5)"') + q(R(d / 2 - 3.6, 4, 7.4, 3), "#e4574c", 'stroke="#7d2b23" stroke-width="1.4"') + q(R(d / 2 - 1.6, 4, 6.4, 1.2), "#ffe08a") + "".join(f'<circle cx="{n(P(en(p, r, d / 2 - 3, a))[0])}" cy="{n(P(en(p, r, d / 2 - 3, a))[1])}" r="3.6" fill="#fff0cf" stroke="#94703f" stroke-width="1.4"/>' for a in (-3, -7, -11))
    if i == "padel":
        s = q(rect(l), "#b9b0a2")
        for a in (-1, 1): s += q(R(0, a * w / 4, w / 2 - 3, d - 4), "#3b7fc0", 'stroke="#dfeaf2" stroke-width="2.4"') + f'<path d="{ruta([en(p, r, 0, a * w / 4 - w / 4 + 1.5), en(p, r, 0, a * w / 4 + w / 4 - 1.5)], False)}" {blanca}/>'
        return s
    if i == "medialuna":
        x, y = P(p); k = w / 2 * K; s = "".join(f'<circle cx="{n(x)}" cy="{n(y)}" r="{n(k * f)}" fill="{c}"/>' for f, c in ((1, "#8a5f38"), (.93, "#c99a63"), (.8, "#8a5f38"), (.76, "#d9b98a")))
        return s + f'<path d="M{n(x)} {n(y - k * .76)}V{n(y + k * .76)}" stroke="#f3e6c9" stroke-width="2"/>'
    if i == "pumptrack":
        s = q(rect(l), "#c6a06c", 'stroke="#94703f" stroke-width="1.5"'); c = [en(p, r, d * .34 * math.sin(2 * t), w * .42 * math.cos(t)) for t in [j * math.tau / 40 for j in range(40)]]
        return s + f'<path d="{ruta(c)}" fill="none" stroke="#7d5c33" stroke-width="11"/><path d="{ruta(c)}" fill="none" stroke="#5a6068" stroke-width="7"/><path d="{ruta(c)}" fill="none" stroke="#f3ead2" stroke-width="1.2" stroke-dasharray="6 7"/>'
    if i == "domos":
        s = q(rect(l), "#cfc4a4")
        for a, b, m in ((8, -7, 7), (-8, -5, 8), (1, 9, 6.5)):
            x, y = P(en(p, r, a, b)); k = m * K
            s += f'<circle cx="{n(x + 6)}" cy="{n(y + 8)}" r="{n(k)}" fill="{SOMBRA}" opacity=".3"/><circle cx="{n(x)}" cy="{n(y)}" r="{n(k)}" fill="#e9e6da" stroke="#aaa694" stroke-width="1.5"/>' + "".join(f'<path d="M{n(x)} {n(y - 3)}L{n(x + k * math.cos(t))} {n(y + k * math.sin(t))}" stroke="#bdb8a5" stroke-width="1.2"/>' for t in [j * math.tau / 7 for j in range(7)]) + f'<circle cx="{n(x - k * .25)}" cy="{n(y - k * .3)}" r="{n(k * .33)}" fill="#ffffff" opacity=".6"/>'
        return s
    if i == "mampato":
        s = q(rect(l), "#dccba6", 'stroke="#b39c6d" stroke-width="1.5"')
        for a, b, m, c1, c2 in ((0, -12, 8, "#e4574c", "#fff0cf"), (3, 9, 9.5, "#3f8fc4", "#ffe08a"), (-10, 0, 4.6, "#53a867", "#fff0cf")):
            x, y = P(en(p, r, a, b)); k = m * K; s += f'<circle cx="{n(x + 5)}" cy="{n(y + 7)}" r="{n(k)}" fill="{SOMBRA}" opacity=".3"/>'
            for j in range(12): t, u = j * math.tau / 12, (j + 1) * math.tau / 12; s += f'<path d="M{n(x)} {n(y)}L{n(x + k * math.cos(t))} {n(y + k * math.sin(t))}A{n(k)} {n(k)} 0 0 1 {n(x + k * math.cos(u))} {n(y + k * math.sin(u))}Z" fill="{c1 if j % 2 else c2}"/>'
            s += f'<circle cx="{n(x)}" cy="{n(y)}" r="{n(k * .22)}" fill="{tono(c1, .7)}"/>'
        return s
    if i == "cerro":
        x, y = P(p); return f'<circle cx="{n(x + 3)}" cy="{n(y + 5)}" r="15" fill="{SOMBRA}" opacity=".3"/><circle cx="{n(x)}" cy="{n(y)}" r="15" fill="#d9b98a" stroke="#8a6a3f" stroke-width="2"/>'
    return ""


SIMBOLOS = ""
def hacer_simbolos():
    global SIMBOLOS; a = random.Random(5)
    def pol(m, r, dx=0, dy=0, j=.12): f = a.uniform(0, 6); return " ".join(f"{(dx + r * (1 + a.uniform(-j, j)) * math.cos(f + i * math.tau / m)):.2f},{(dy + r * (1 + a.uniform(-j, j)) * math.sin(f + i * math.tau / m)):.2f}" for i in range(m))
    fam = {"redondo": ["#5f8f4e", "#6c9a52", "#557f49"], "pino": ["#437b51", "#39704b", "#4b8357"], "arbusto": ["#7ba05a", "#6e9654", "#88a862"], "palmera": ["#6fa055", "#7aa95c", "#639650"], "alamo": ["#8aa24f", "#96a955", "#7d9748"]}
    for t, cs in fam.items():
        for v, c in enumerate(cs):
            s = f'<ellipse cx=".42" cy=".5" rx="1.02" ry=".9" fill="{SOMBRA}" opacity=".32"/>'
            if t == "pino": s += f'<polygon points="{pol(8, 1.05, j=.2)}" fill="#1d4a3a"/><polygon points="{pol(7, .78, 0, -.22, .16)}" fill="{tono(c, .82)}"/><polygon points="{pol(6, .5, 0, -.46, .1)}" fill="{c}"/><polygon points="{pol(5, .22, 0, -.66, .05)}" fill="{tono(c, 1.3)}"/>'
            elif t == "palmera": s += "".join(f'<path d="M0 -.3L{1.15 * math.cos(u):.2f} {1.15 * math.sin(u) - .3:.2f}" stroke="{tono(c, .8 + .25 * (i % 2))}" stroke-width=".34" stroke-linecap="round"/>' for i, u in enumerate([j * math.tau / 8 for j in range(8)])) + f'<circle cy="-.3" r=".22" fill="{tono(c, 1.3)}"/>'
            else: s += f'<polygon points="{pol(8, 1)}" fill="{tono(c, .68)}"/><polygon points="{pol(7, .8, -.08, -.2)}" fill="{c}"/><polygon points="{pol(6, .42, -.2, -.42)}" fill="{tono(c, 1.24)}"/>'
            SIMBOLOS += f'<g id="{t}{v}">{s}</g>'
    for i, c in enumerate(sorted({x["color"] for x in M["autos"]})):
        AUTO[c] = f"a{i}"
        SIMBOLOS += f'<g id="a{i}"><rect x="-2.6" y="-5.2" width="6" height="11.6" rx="2" fill="{SOMBRA}" opacity=".35"/><rect x="-2.7" y="-5.7" width="5.4" height="11.4" rx="1.7" fill="{c}" stroke="{tono(c, .6)}" stroke-width=".5"/><rect x="-2.1" y="-2.9" width="4.2" height="6.4" rx="1" fill="#26323f"/><rect x="-1.9" y="-1.4" width="3.8" height="3.7" rx=".7" fill="{tono(c, 1.2)}"/></g>'


AUTO = {}


def dib_altura():
    for e in M["estacionamientos"]:
        w, d = e["tam"]; camino(ruta(rect(e)), ASFALTO2, stroke="#8b9199", stroke_width=1.4); m = 5.2 if d < 30 else 5.2
        for f in ([d / 2 - .3, -(d / 2 - .3)] if d >= 16 else [-(d / 2 - .3)]):
            for i in range(int((w - 1) // 2.7) + 1): camino(ruta([en(e["pos"], e["rot"], f, -w / 2 + .55 + i * 2.7), en(e["pos"], e["rot"], f - math.copysign(m, f), -w / 2 + .55 + i * 2.7)], False), stroke="#dfe2e4", stroke_width=1)
    # sombras corridas de todo lo construido, en una sola pasada para que no se sumen
    som = []
    cosas = [e for e in M["edificios"]] + CASAS + [l for l in M["lugares"] if l["construccion"] and l["tipo"] != "bencinera"]
    for e in cosas:
        a = Polygon(rect(e)); L = min(e["alto"], 26) * .42; som.append(unary_union([a, translate(a, L * .8, L)]).convex_hull)
    camino(d_geo(unary_union(som).intersection(marco)), SOMBRA, opacity=.3)
    for z in M["zonas_uber"]:  # sectores solo en auto
        camino(ruta(z["contorno"]), "#ff5a4d", opacity=.13); camino(ruta(z["contorno"]), stroke="#ffffff", stroke_width=5, stroke_linejoin="round", opacity=.75); camino(ruta(z["contorno"]), stroke="#d2383a", stroke_width=3.4, stroke_dasharray="13 8")
    for c in CASAS:
        o = dict(c["lote"]); camino(ruta(rect(o, 1.4)), "#fff1c9", stroke=AMIGO, stroke_width=4, stroke_linejoin="round"); camino(ruta(rect(o, -.6)), "#c9d49c")
        camino(ruta([c["reja"], c["entrada"]], False), stroke="#efe2c4", stroke_width=6)
    for l in M["lugares"]:
        if l["id"] == "candelaria":
            for r, o in ((13, .16), (9, .26), (5, .5)): camino(d_geo(Polygon(rect(l)).buffer(r, 6)), "#ffd45e", opacity=o)
            camino(ruta(rect(l, 2.2)), "#ffe9a8", stroke=INICIO, stroke_width=4, stroke_linejoin="round")
    for m in M["muros"]:
        s = m["tipo"] == "seto"; d = ruta(m["puntos"], False); camino(d, stroke=SOMBRA, stroke_width=2.6, opacity=.25, transform="translate(1.6 2.2)"); camino(d, stroke="#5d8a4d" if s else "#4b525b" if m["tipo"] == "reja" else tono(m["color"], .86), stroke_width=3.4 if s else 1.5 if m["tipo"] == "reja" else 2.3, stroke_linejoin="round")
    for a in M["autos"]:
        x, y = P(a["pos"]); add(f'<use href="#{AUTO[a["color"]]}" transform="translate({n(x)} {n(y)}) rotate({a["rot"]}) scale({n(K / 2.55)})"/>')
    orden = [(e["pos"][1] + e["tam"][1] / 2, "e", e) for e in M["edificios"]] + [(e["pos"][1] + e["tam"][1] / 2, "c", e) for e in CASAS] + [(l["pos"][1] + l["tam"][1] / 2 - (60 if not l["construccion"] else 0), "l", l) for l in M["lugares"]] + [(a["pos"][1], "a", a) for a in M["arboles"]]
    for _, t, o in sorted(orden, key=lambda v: v[0]):
        if t == "a": x, y = P(o["pos"]); r = o["radio"] * K * .92; v = int(abs(o["pos"][0] * 7 + o["pos"][1] * 3)) % 3; add(f'<use href="#{o["tipo"]}{v}" transform="translate({n(x)} {n(y)}) scale({n(r)})"/>')
        elif t == "e": add(edificio(o))
        elif t == "c": add(edificio(dict(o, techo="plano" if o["forma"] == "torre" else "cuatro_aguas"), AMIGO))
        elif o["tipo"] == "bencinera": add(gasolinera(o))
        elif o["construccion"]: add(edificio(dict(o, techo="cuatro_aguas" if o["tipo"] in ("iglesia",) else "plano", color_techo=tono(o["color"], 1.3 if o["id"] != "candelaria" else 1.12))))
        else: add(abierto(o))
    for c in golf:
        x, y = P(c); add(f'<circle cx="{n(x)}" cy="{n(y)}" r="2.4" fill="#2a3a2a"/><path d="M{n(x)} {n(y)}v-17l10 4l-10 4" fill="#e4574c" stroke="#f7f3e6" stroke-width="1.2"/>')
    for o in M["objetos"]:
        x, y = P(o["pos"])
        if o["tipo"] == "poste": add(f'<circle cx="{n(x)}" cy="{n(y)}" r="2" fill="#39424c"/><circle cx="{n(x)}" cy="{n(y)}" r="1.1" fill="#ffe9a8"/>')
        elif o["tipo"] == "semaforo": add(f'<g transform="translate({n(x)} {n(y)})"><rect x="-2.6" y="-6" width="5.2" height="12" rx="1.6" fill="#22292f"/><circle cy="-3.4" r="1.4" fill="#ff5a4d"/><circle r="1.4" fill="#ffc83d"/><circle cy="3.4" r="1.4" fill="#59d26b"/></g>')
        elif o["tipo"] == "paradero": camino(ruta(rect(o)), "#3f74b5", stroke="#f4f1ea", stroke_width=1.2)
        elif o["tipo"] == "quiosco": camino(ruta(rect(o)), "#d9a441", stroke="#7a5518", stroke_width=1.2); camino(ruta(rect(o, -.45)), "#f4e2b0")
        elif o["tipo"] == "letrero": camino(ruta(rect(dict(o, tam=[3.4, .9]))), "#2f7a5c", stroke="#ffffff", stroke_width=1.6)
        elif o["tipo"] in ("contenedor", "basurero"): camino(ruta(rect(o) if "tam" in o else rect(dict(o, tam=[1, 1]))), "#3b7262", stroke="#1f3f36", stroke_width=.8)
    for b in M["bandejones"]:  # el auto del curado
        x, y = P(b["pos"]); add(f'<use href="#{AUTO.get("#8b2f35") or next(iter(AUTO.values()))}" transform="translate({n(x)} {n(y)}) rotate({b["rot"] + 118}) scale({n(K / 2.3)})"/>' + "".join(f'<circle cx="{n(x + a)}" cy="{n(y + d)}" r="{r}" fill="#e9ecee" opacity="{o}"/>' for a, d, r, o in ((15, 5, 5, .8), (20, -1, 6.5, .6), (24, -9, 8, .4))))
    for a in (a for z in M["zonas_uber"] for a in z["accesos"]):  # caseta y barrera
        (x, y), u = P(a["barrera"]["pos"]), a["barrera"]["largo"] * K; add(f'<g transform="translate({n(x)} {n(y)}) rotate({a["rot"]})"><path d="M{n(-u / 2)} 0H{n(u / 2)}" stroke="#ffffff" stroke-width="5"/><path d="M{n(-u / 2)} 0H{n(u / 2)}" stroke="#d2383a" stroke-width="5" stroke-dasharray="5 5"/></g>')
        camino(ruta(rect(a["caseta"], .5)), "#fff7e3", stroke="#d2383a", stroke_width=2.4)
    for b in M["bancas"]: camino(ruta(rect(dict(b, tam=[2.6, 1.1]))), "#8a5a2e", stroke="#fff1c9", stroke_width=1)


# =====================================================================================
# TEXTOS
# =====================================================================================
puestos = []  # (x0, y0, x1, y1, peso)
def solape(a, b): return max(0, min(a[2], b[2]) - max(a[0], b[0])) * max(0, min(a[3], b[3]) - max(a[1], b[1]))


def nombres_calles():
    """Busca en cada calle los tramos más rectos y despejados para escribir su nombre encima."""
    pines = [P(l["pos"]) for l in M["lugares"]] + [P(c["pos"]) for c in CASAS]; cr = [(P(q["pos"]), q["calles"]) for q in M["cruces"]]
    for k in sorted(calles, key=lambda k: (-calles[k]["ancho"], -calles[k]["largo"])):
        c = calles[k]; t = c["tipo"]
        if k in SIN_NOMBRE or t in ("callejon", "sendero") and k not in ("callejon_wendys", "callejon_portal", "callejon_zoco"): continue
        px = {"avenida": 23, "calle": 17.5, "pasaje": 14.5, "callejon": 11.5}[t]; txt = c["nombre"]; l = LineString([P(p) for p in c["puntos"]]).intersection(box(MARGEN, MARGEN, ANCHO - MARGEN, ALTO - MARGEN)); esp = 1.2 if t == "avenida" else .5
        if l.geom_type != "LineString": continue
        w = ancho_texto(txt, px) + esp * len(txt)
        while w > l.length - 14 and px > 11: px -= .5; w = ancho_texto(txt, px) + esp * len(txt)
        if w > l.length - 4 and t == "callejon": continue
        veces = 1 if t not in ("avenida",) and l.length < 900 else max(1, round(l.length / 900)) + (k in ("el_rodeo",)); cand = []
        s = 6.0
        while s + w < l.length - 4 or s == 6.0:
            ps = [l.interpolate(min(l.length, s + w * i / 10)) for i in range(11)]; ang = [math.atan2(b.y - a.y, b.x - a.x) for a, b in zip(ps, ps[1:])]; giro = sum(abs(math.remainder(b - a, math.tau)) for a, b in zip(ang, ang[1:]))
            cajas = [(p.x - px * .55, p.y - px * .55, p.x + px * .55, p.y + px * .55) for p in ps]
            costo = giro * 60 + sum(14 for q in pines if min(math.dist(q, (p.x, p.y)) for p in ps) < 26) + sum(22 for q, ks in cr if len(ks) > 1 and min(math.dist(q, (p.x, p.y)) for p in ps) < 20) + sum(solape(a, b[:4]) for a in cajas for b in puestos) * .5 + abs(s + w / 2 - l.length / 2) * .012
            cand.append((costo, s, ps, cajas)); s += 9
        usados = []; cand = [(v[0] - (200 if k in TRAMO_FIJO and math.dist(P(TRAMO_FIJO[k]), (v[2][5].x, v[2][5].y)) < 50 else 0), *v[1:]) for v in cand]
        for costo, s, ps, cajas in sorted(cand, key=lambda v: v[0]):
            if len(usados) >= veces: break
            if any(abs(s - u) < max(w * 1.6, 430) for u in usados) or (usados and costo > 90): continue
            usados.append(s); puestos.extend((*b, 5.0 if t == "avenida" else 4.0) for b in cajas)
            qs = [l.interpolate(min(l.length, s - 5 + (w + 10) * i / 24)) for i in range(25)]
            if qs[-1].x < qs[0].x - 2 or (abs(qs[-1].x - qs[0].x) <= 2 and qs[-1].y > qs[0].y): qs = qs[::-1]
            i = f"n{len(textos_calle)}"; d = "M" + "L".join(f"{n(q.x)} {n(q.y)}" for q in qs)
            textos_calle.append(f'<path id="{i}" d="{d}" fill="none"/><text font-size="{px}" font-weight="700" letter-spacing="{esp}" fill="#ffffff" stroke="#3b444e" stroke-width="{4.2 if t != "callejon" else 3}" stroke-linejoin="round" paint-order="stroke" dy=".35em"><textPath href="#{i}" startOffset="50%" text-anchor="middle">{escape(txt)}</textPath></text>')


SIN_NOMBRE = ("caletera_mcdo", "farellones")  # muy cortas: el bandejón y el letrero de salida ya las explican
TRAMO_FIJO = {"el_rodeo": (-88, -20)}  # el tramo norte-sur también lleva su nombre
textos_calle = []
ICONO = {  # dibujos de 20 x 20 centrados en 0,0, en blanco
    "disco": '<path d="M-2 5.5V-6l8-1.8V3.6" fill="none" stroke="#fff" stroke-width="2"/><circle cx="-4" cy="5.5" r="2.7" fill="#fff"/><circle cx="4" cy="3.7" r="2.7" fill="#fff"/>',
    "comida": '<path d="M-7-1.6a7 5.4 0 0 1 14 0z" fill="#fff"/><rect x="-7.4" y="-.3" width="14.8" height="2.2" rx="1" fill="#ffd36b"/><path d="M-7 3.1h14v1a2.6 2.6 0 0 1-2.6 2.6h-8.800a2.600 2.600 0 0 1-2.600-2.600z" fill="#fff"/>',
    "bar": '<path d="M-5.500-4h8v10.500h-8z" fill="#fff"/><path d="M2.500-1.500h2a1.800 1.800 0 0 1 1.800 1.800v2a1.800 1.800 0 0 1-1.800 1.800h-2" fill="none" stroke="#fff" stroke-width="1.700"/><path d="M-6-4.200a2.200 2.200 0 0 1 3-2.500a2.600 2.600 0 0 1 4.200 0a2 2 0 0 1 1.800 2.500z" fill="#ffe9a8"/>',
    "bencinera": '<path d="M-6 7V-5.500a1.500 1.500 0 0 1 1.500-1.500h5a1.500 1.500 0 0 1 1.500 1.500V7z" fill="#fff"/><rect x="-4.200" y="-5" width="4.400" height="3.600" fill="#6b4a12"/><path d="M2 0h1.700v4a1.500 1.500 0 0 0 3 0V-2.500L4-5.500" fill="none" stroke="#fff" stroke-width="1.600"/>',
    "mall": '<path d="M-6-2.500H6L7 7H-7z" fill="#fff"/><path d="M-3-1V-4a3 3 0 0 1 6 0v3" fill="none" stroke="#fff" stroke-width="1.700"/>',
    "supermercado": '<path d="M-8-6h2.600l2 8.600h8.400l1.900-6.200H-4.500" fill="none" stroke="#fff" stroke-width="2" stroke-linejoin="round"/><circle cx="-2.500" cy="5.700" r="1.700" fill="#fff"/><circle cx="3.800" cy="5.700" r="1.700" fill="#fff"/>',
    "tienda": '<path d="M-6.500-7h13l1.500 5h-16z" fill="#fff"/><path d="M-6-.800H6V7H-6z" fill="#fff"/><path d="M-3.800 1.200h3v5.800h-3zM1.200 1.200h3v3h-3z" fill="#2f8c9a"/>',
    "obra": '<path d="M-1.800-7h3.600L5 5.500H-5z" fill="#fff"/><path d="M-3-1.500H3M-3.900 2H3.900" stroke="#b5742a" stroke-width="1.700"/><rect x="-7" y="5" width="14" height="2.300" rx="1" fill="#fff"/>',
    "salida": '<path d="M8 0l-7-6.500v4H-7v5H1v4z" fill="#fff"/>',
    "botilleria": '<path d="M-1.500-7.500h3v3.500l2 2.500V7h-7v-8.500l2-2.500z" fill="#fff"/>',
    "salud": '<path d="M-2.300-7h4.600v4.700H7v4.600H2.300V7h-4.600V2.300H-7v-4.600h4.700z" fill="#fff"/>',
    "deporte": '<circle r="7" fill="#fff"/><path d="M0-3l2.900 2.100l-1.100 3.400h-3.600l-1.100-3.400zM0-3v-4M2.900-.900l3.800-1.300M1.800 2.500l2.300 3.200M-1.800 2.500l-2.300 3.200M-2.900-.900l-3.800-1.300" fill="#2f5a3c" stroke="#2f5a3c" stroke-width="1"/>',
    "pacos": '<path d="M0-7.500l6.500 2.300v4.700c0 4-3 6.500-6.500 8c-3.500-1.500-6.500-4-6.500-8v-4.700z" fill="#fff"/><path d="M0-3.400l1.100 2.200l2.400.300l-1.800 1.700l.500 2.400l-2.200-1.200l-2.200 1.200l.500-2.400l-1.800-1.700l2.400-.300z" fill="#4c6a3f"/>',
    "iglesia": '<path d="M-1.200-8h2.400v2.400h2.200v2.200H1.200V-1l5.300 3.200V7.500h-13V2.200L-1.200-1v-2.400h-2.200v-2.200h2.200z" fill="#fff"/>',
    "hito": '<path d="M-4.500 7.500V-7.500h2V7.500z" fill="#fff"/><path d="M-2.500-7h8.500l-2.400 3.300l2.400 3.300h-8.500z" fill="#fff"/>',
    "parque": '<path d="M0-8l5 6.500H2.800L6.500 4h-13l3.700-5.500H-5z" fill="#fff"/><rect x="-1.200" y="4" width="2.400" height="3.500" fill="#fff"/>',
    "colegio": '<path d="M0-6l8.500 4L0 2l-8.500-4z" fill="#fff"/><path d="M-4.800 1.200v3.600c2.500 2.300 7.100 2.300 9.600 0V1.200L0 3.600z" fill="#fff"/>',
    "metro": '<rect x="-5.500" y="-7" width="11" height="11.500" rx="2.600" fill="#fff"/><rect x="-3.500" y="-4.800" width="7" height="4" fill="#c22f2f"/><path d="M-3.500 5.500l-2 2.500M3.500 5.500l2 2.500" stroke="#fff" stroke-width="1.700"/>',
    "diversiones": '<circle r="6.300" fill="none" stroke="#fff" stroke-width="1.700"/><path d="M-6 0H6M0-6V6M-4.300-4.300L4.300 4.300M4.300-4.300L-4.300 4.300" stroke="#fff" stroke-width="1.200"/><circle r="1.800" fill="#fff"/>',
    "casa": '<path d="M0-7.500L8.200-.300H5.800V7H1.800V2.300h-3.600V7h-4V-.300h-2.400z" fill="#fff"/>',
    "banca": '<path d="M-7-4.500H7v2.400H-7zM-7-.700H7v2.400H-7z" fill="#fff"/><path d="M-5 1.700v4.500M5 1.700v4.500" stroke="#fff" stroke-width="1.900"/>',
    "barrera": '<path d="M-9-2.600h18v5.200h-18z" fill="#fff"/><path d="M-6-2.600h4l-2 5.200h-4zM2-2.600h4l-2 5.200h-4z" fill="#d2383a"/>',
    "evento": '<path d="M-1.700-7h3.400l-.600 8h-2.200z" fill="#3a2a00"/><circle cy="4.600" r="1.900" fill="#3a2a00"/>',
}
EVENTOS_VISIBLES = {"velaton": "Velatón", "lomo_trapenses": "Lomo de toro gigante", "camara_trapenses": "Cámara", "alcotest": "Alcotest", "vieja_en_bata": "Vieja en bata", "lomo_rodeo": "Lomo triple", "micro_fantasma": "Micro fantasma", "corte_santa_teresita": "Cerrado",
                    "choque_bandejon": "Choque en el bandejón", "vago_esquina": "El vago de la esquina", "vende_mota": "Hacer mano"}


def etiquetas():
    """Pastillas con icono. Se colocan minimizando choques, en varias vueltas."""
    it = []
    for l in M["lugares"]:
        if l["id"] in SIN_ETIQUETA: continue
        ps = [P((x, z - (sube(l["alto"]) if l["construccion"] else 0))) for x, z in rect(l)]; caj = (min(p[0] for p in ps), min(p[1] for p in ps), max(p[0] for p in ps), max(p[1] for p in ps))
        nom = {"copec_dehesa": "Copec La Dehesa", "candelaria": "Candelaria"}.get(l["id"], l["nombre"]); ini = l["id"] == "candelaria"
        it.append(dict(t=nom, px=29 if ini else 17, ic=l["tipo"], fondo=INICIO if ini else CREMA, tinta="#ffffff" if ini else MARINO, c=COLOR_TIPO[l["tipo"]] if not ini else "#5b1656", caja=caj, pr=0 if ini else 2, borde="#ffd45e" if ini else MARINO))
    for c in CASAS:
        ps = [P((x, z - sube(c["alto"]))) for x, z in rect(c)]; caj = (min(p[0] for p in ps), min(p[1] for p in ps), max(p[0] for p in ps), max(p[1] for p in ps))
        it.append(dict(t=" y ".join(c["amigos"]), px=22, ic="casa", fondo=AMIGO, tinta="#ffffff", c=AMIGO_O, caja=caj, pr=1, borde="#ffffff"))
    for b in M["bancas"][:2]: x, y = P(b["pos"]); it.append(dict(t=b["nombre"], px=15.5, ic="banca", fondo="#fff1c9", tinta="#5a3a14", c="#8a5a2e", caja=(x - 6, y - 5, x + 6, y + 5), pr=3, borde="#8a5a2e"))
    for e in M["eventos"]:
        if e["id"] in EVENTOS_VISIBLES: x, y = P(e["pos"]); y += 17 if e["id"] == "choque_bandejon" else 0; it.append(dict(t=EVENTOS_VISIBLES[e["id"]], px=14.5, ic="evento", fondo="#ffe27a", tinta="#3a2a00", c="#ffc21f", caja=(x - 7, y - 7, x + 7, y + 7), pr=4, borde="#7a5a00"))
    for i in it:
        i["h"] = i["px"] * 1.62; i["w"] = i["h"] + ancho_texto(i["t"], i["px"]) + i["px"] * .75; x0, y0, x1, y1 = i["caja"]; cx, cy = (x0 + x1) / 2, (y0 + y1) / 2; i["cand"] = []
        for d in (0, 7, 20, 36, 56, 80, 108) if i["pr"] else (9, 18):
            for ux, uy in ((0, 0),) if d == 0 else ((1, 0), (1, .35), (1, .6), (1, -.35), (-1, 0), (0, -1), (0, 1)) if not i["pr"] else ((0, -1), (0, 1), (1, 0), (-1, 0), (.75, -1), (-.75, -1), (.75, 1), (-.75, 1), (1, -.5), (-1, -.5), (1, .5), (-1, .5)):
                if i["t"] in LADO_FIJO and (ux, uy, d) != LADO_FIJO[i["t"]]: continue
                px = cx + ux * ((x1 - x0) / 2 + i["w"] / 2 + d) if abs(ux) == 1 else cx + ux * (d + i["w"] / 2); py = cy + uy * ((y1 - y0) / 2 + i["h"] / 2 + d) if abs(uy) == 1 else cy + uy * (d + (y1 - y0) / 2)
                i["cand"].append((px - i["w"] / 2, py - i["h"] / 2, px + i["w"] / 2, py + i["h"] / 2, d))
        i["sitio"] = None
    duros = [(*i["caja"], 7 if i["pr"] in (0, 1) else 9 if i["pr"] > 2 or i["t"] in ("Líquidos", "Jumbo", "La petro") else .6) for i in it]; fijos = puestos + PANELES  # nada tapa una casa, una banca ni un evento
    for i in it:  # una línea guía que pasa por encima de otra cosa confunde: se paga una vez por cada cosa cruzada
        x0, y0 = (i["caja"][0] + i["caja"][2]) / 2, (i["caja"][1] + i["caja"][3]) / 2; otras = [j["caja"] for j in it if j is not i and math.dist((x0, y0), j["caja"][:2]) < 420]; cand = []
        for c in i["cand"]:
            x1, y1 = (c[0] + c[2]) / 2, (c[1] + c[3]) / 2; ps = [(x0 + (x1 - x0) * f, y0 + (y1 - y0) * f) for f in (.15, .3, .45, .6, .75, .9)]; cand.append((*c, 260 * sum(any(o[0] < x < o[2] and o[1] < y < o[3] for x, y in ps) for o in otras) if c[4] else 0))
        i["cand"] = cand

    def costo(i, c):
        s = c[5] + c[4] * 9 + (0 if c[4] else (0 if (i["caja"][2] - i["caja"][0]) > i["w"] * .9 and i["pr"] == 2 else 130 if i["pr"] == 2 else 420)); s += 1e5 * (c[0] < MARGEN + 8 or c[2] > ANCHO - MARGEN - 8 or c[1] < MARGEN + 8 or c[3] > ALTO - MARGEN - 8)
        s += sum(solape(c, f[:4]) * f[4] for f in fijos)
        for j, f in zip(it, duros):
            if j is not i:
                s += solape(c, f[:4]) * f[4]
                if j["sitio"]: g = j["sitio"]; s += solape((c[0] - 4, c[1] - 4, c[2] + 4, c[3] + 4), g[:4]) * 60
        return s
    global ETIQUETAS; ETIQUETAS = it; it.sort(key=lambda i: (i["pr"], -i["w"]))
    for vuelta in range(7):
        for i in it: i["sitio"] = None if vuelta == 0 else i["sitio"]; i["sitio"] = min(i["cand"], key=lambda c: costo(i, c))


def dib_etiquetas():
    it = ETIQUETAS
    for a in range(len(it)):
        for b in range(a + 1, len(it)):
            if solape(it[a]["sitio"], it[b]["sitio"]) > 1: print("etiquetas encimadas:", it[a]["t"], "/", it[b]["t"])
    for i in it:
        s, c = i["sitio"], i["caja"]; q = (min(max((c[0] + c[2]) / 2, s[0] + 8), s[2] - 8), min(max((c[1] + c[3]) / 2, s[1] + 4), s[3] - 4)); m = ((c[0] + c[2]) / 2, (c[1] + c[3]) / 2)
        if math.dist(q, m) > 3 and s[4]: add(f'<path d="M{n(m[0])} {n(m[1])}L{n(q[0])} {n(q[1])}" stroke="{MARINO}" stroke-width="5" stroke-linecap="round" opacity=".55"/><path d="M{n(m[0])} {n(m[1])}L{n(q[0])} {n(q[1])}" stroke="{i["borde"] if i["borde"] != MARINO else CREMA}" stroke-width="2.4" stroke-linecap="round"/><circle cx="{n(m[0])}" cy="{n(m[1])}" r="5" fill="{i["c"]}" stroke="#fff" stroke-width="1.6"/>')
    for i in sorted(it, key=lambda i: -i["pr"]): pastilla(i["sitio"][0], i["sitio"][1], i)


def pastilla(x, y, i):
    h, r = i["h"], i["h"] / 2; g = "3.2" if i["pr"] == 0 else "2.4" if i["pr"] == 1 else "1.7"
    add(f'<g transform="translate({n(x)} {n(y)})"><rect x="2" y="4" width="{n(i["w"])}" height="{n(h)}" rx="{n(r)}" fill="{SOMBRA}" opacity=".38"/><rect width="{n(i["w"])}" height="{n(h)}" rx="{n(r)}" fill="{i["fondo"]}" stroke="{i["borde"]}" stroke-width="{g}"/><circle cx="{n(r)}" cy="{n(r)}" r="{n(r - 2.2)}" fill="{i["c"]}"/><g transform="translate({n(r)} {n(r)}) scale({n(h / 30)})">{ICONO[i["ic"]]}</g><text x="{n(h + i["px"] * .16)}" y="{n(r)}" dy=".355em" font-size="{i["px"]}" font-weight="700" fill="{i["tinta"]}">{escape(i["t"])}</text></g>')


def suma_rapida():
    """Imagen reducida a 1/4 con lo que un rótulo grande no debería tapar. Devuelve una función que suma cualquier rectángulo al toque."""
    im = Image.new("F", (ANCHO // 4 + 1, ALTO // 4 + 1), 0); d = ImageDraw.Draw(im); q = lambda ps: [(X(x) / 4, Y(z) / 4) for x, z in ps]
    for g, v in ((borde.intersection(marco), 5), (calzada.intersection(marco), 7)):
        for p in ([g] if g.geom_type == "Polygon" else g.geoms):
            d.polygon(q(p.exterior.coords), fill=v)
            for i in p.interiors: d.polygon(q(i.coords), fill=0)
    for a in M["agua"]:
        for p in [LineString(a["puntos"]).buffer(a["ancho"] / 2)] if "puntos" in a else [Polygon(a["contorno"])]: d.polygon(q(p.exterior.coords), fill=9)
    for e in M["edificios"]: d.polygon(q([(x, z - sube(e["alto"])) for x, z in rect(e)]), fill=8)
    for l in M["lugares"] + M["estacionamientos"]: d.polygon(q(rect(l)), fill=9)
    for f in puestos + PANELES + [(*i["sitio"][:4], 40) for i in ETIQUETAS] + [(*i["caja"], 40) for i in ETIQUETAS]: d.rectangle([v / 4 for v in f[:4]], fill=max(24, f[4]))
    t = np.pad(np.asarray(im, dtype=float).cumsum(0).cumsum(1), ((1, 0), (1, 0))); h, w = t.shape

    def total(a):
        x0, y0, x1, y1 = (int(max(0, min(m, v / 4))) for v, m in zip(a, (w - 1, h - 1, w - 1, h - 1))); return (t[y1, x1] - t[y0, x1] - t[y1, x0] + t[y0, x0]) * 16
    return total


def nombres_barrios():
    """En el hueco más limpio cerca del centro de cada barrio: esquiva techos, agua, calles y etiquetas."""
    total = suma_rapida(); otros = []; px, salto = 29, 33
    for b in M["barrios"]:
        x, y = P(b["pos"]); t = b["nombre"].upper(); ps = t.split(" "); ops = [[t]] + [[" ".join(ps[:j]), " ".join(ps[j:])] for j in range(1, len(ps))] + ([[" ".join(ps[:-2]), ps[-2], ps[-1]]] if len(ps) > 3 else []); mejor = None
        for lin in ops:
            w, h = max(ancho_texto(l, px, 800) + 4 * len(l) for l in lin), salto * len(lin)
            for dx in range(-300, 301, 12):
                for dy in range(-260, 261, 10):
                    q = (x + dx - w / 2 - 4, y + dy - h / 2 - 2, x + dx + w / 2 + 4, y + dy + h / 2 + 2)
                    if q[0] < MARGEN + 12 or q[2] > ANCHO - MARGEN - 12 or q[1] < MARGEN + 12 or q[3] > ALTO - MARGEN - 12: continue
                    v = total(q) + math.hypot(dx, dy) * 55 + max(0, math.hypot(dx, dy) - 150) * 260 + sum(solape(q, o) for o in otros) * 60
                    if mejor is None or v < mejor[0]: mejor = (v, x + dx, y + dy, lin, q)
        _, x, y, lin, q = mejor; otros.append((q[0] - 60, q[1] - 30, q[2] + 60, q[3] + 30))
        for j, t in enumerate(lin): add(f'<text x="{n(x)}" y="{n(y + (j - (len(lin) - 1) / 2) * salto)}" dy=".35em" font-size="{px}" font-weight="800" letter-spacing="4" text-anchor="middle" fill="#fffdf4" fill-opacity=".96" stroke="{MARINO}" stroke-opacity=".78" stroke-width="6.5" stroke-linejoin="round" paint-order="stroke">{escape(t)}</text>')


def nombres_naturales():
    for a in M["agua"]:
        if a["tipo"] == "laguna": g = Polygon(a["contorno"]).centroid; x, y = P((g.x, g.y)); add(f'<text x="{n(x)}" y="{n(y)}" dy=".35em" font-size="16" font-style="italic" font-weight="600" text-anchor="middle" fill="#0f4467">{escape(a["nombre"])}</text>'); puestos.append((x - 70, y - 10, x + 70, y + 10, 6))
    for k, txt, t0, px in (("mapocho", "RÍO MAPOCHO", .2, 27), ("mapocho", "RÍO MAPOCHO", .635, 27), ("estero", "Estero Las Hualtatas", .47, 17), ("estero", "Estero Las Hualtatas", .86, 17)):
        a = next(a for a in M["agua"] if a["id"] == k); l = LineString([P(p) for p in a["puntos"]]); w = ancho_texto(txt, px) + (6 if px > 20 else 1.5) * len(txt); s = l.length * t0; qs = [l.interpolate(s - w / 2 - 10 + (w + 20) * i / 20) for i in range(21)]
        if qs[-1].x < qs[0].x: qs = qs[::-1]
        i = f"r{len(textos_calle)}{int(t0 * 100)}"; textos_calle.append(f'<path id="{i}" d="M' + "L".join(f"{n(q.x)} {n(q.y)}" for q in qs) + f'" fill="none"/><text font-size="{px}" font-style="italic" font-weight="700" letter-spacing="{6 if px > 20 else 1.5}" fill="#0f4467" dy=".35em"><textPath href="#{i}" startOffset="50%" text-anchor="middle">{escape(txt)}</textPath></text>')
        puestos.extend((q.x - 11, q.y - 11, q.x + 11, q.y + 11, 4) for q in qs[1:-1:2])
    for c in M["cerros"]:
        if c["id"] == "cerro_pinera" or c["id"].startswith("cerro_sur"): continue
        g = Polygon(c["contorno"]).buffer(0).intersection(marco.buffer(-20)); p = SITIO_CERRO.get(c["id"]) or g.representative_point().coords[0]; x, y = P(p); lin = c["nombre"].split(" ", 1) if len(c["nombre"]) > 12 else [c["nombre"]]
        if c["por_confirmar"]: lin.append("(por confirmar)")
        for j, t in enumerate(lin): add(f'<text x="{n(x)}" y="{n(y + j * 25)}" font-size="22" font-style="italic" font-weight="700" text-anchor="middle" fill="#2f3a26" stroke="#dfe3c8" stroke-opacity=".65" stroke-width="4" paint-order="stroke">{escape(t)}</text>')
        w = max(ancho_texto(t, 22) for t in lin) / 2; puestos.append((x - w, y - 20, x + w, y + 8 + 25 * (len(lin) - 1), 5))


SITIO_CERRO = {"cerro_manquehue": (-452, -60), "cerro_norponiente": (-448, -470), "cerro_nororiente": (410, -430), "cerro_oriente": (430, -250), "cerro_18": (345, -40), "cerro_norte": (-192, -592), "cerro_kenny": (398, 470)}


def salidas():
    """Letrero verde encima de la punta de su propia calle, con la flecha hacia donde sigue."""
    for s in M["salidas"]:
        t = s["nombre"] + (f" ({s['amigo']})" if s["amigo"] else ""); w = ancho_texto(t, 16.5) + 52; h = 28; k = min((k for k in rodadas if calles[k]["nombre"] == s["calle"]), key=lambda k: linea[k].distance(Point(s["pos"])))
        l = LineString([P(p) for p in calles[k]["puntos"]]); fin = l.project(Point(P(s["pos"]))); d = 1 if fin < l.length / 2 else -1; a = l.interpolate(fin + 30 * d); b = l.interpolate(fin); g = math.degrees(math.atan2(b.y - a.y, b.x - a.x))
        orilla = min(b.x - MARGEN, ANCHO - MARGEN - b.x, b.y - MARGEN, ALTO - MARGEN - b.y) < 60
        if orilla:  # la calle sigue fuera de la lámina: letrero sobre el pavimento, metido hacia adentro
            for m in range(20, 400, 4):
                c = l.interpolate(fin + m * d); x, y = c.x, c.y
                if x - w / 2 > MARGEN + 12 and x + w / 2 < ANCHO - MARGEN - 12 and y - h / 2 > MARGEN + 12 and y + h / 2 < ALTO - MARGEN - 12: break
        else: x, y = b.x + math.cos(math.radians(g)) * (w / 2 + 34), b.y + math.sin(math.radians(g)) * 44
        bx, by = x - w / 2, y - h / 2; puestos.append((bx - 4, by - 4, bx + w + 4, by + h + 4, 40)); g = round(g / 45) * 45
        TARDE.append(f'<g transform="translate({n(bx)} {n(by)})"><rect x="2" y="3" width="{n(w)}" height="{h}" rx="6" fill="{SOMBRA}" opacity=".4"/><rect width="{n(w)}" height="{h}" rx="6" fill="#2f7a5c" stroke="#ffffff" stroke-width="2"/><g transform="translate(20 14) rotate({g}) scale(.95)">{ICONO["salida"]}</g><text x="37" y="14" dy=".36em" font-size="16.500" font-weight="700" fill="#fff">{escape(t)}</text></g>')


TARDE, PANELES, PIE_SVG = [], [], []
LADO_FIJO = {"La petro": (1, -.5, 7), "Copec La Dehesa": (0, 1, 7)}  # etiquetas que se acomodan a mano: hacia dónde salen y a cuánto
SIN_ETIQUETA = ("cancha_cda", "rotonda")
ETIQUETAS = []


def paneles():
    # título
    w, h, x, y = 880, 128, ANCHO - MARGEN - 880 - 16, MARGEN + 16; PANELES.append((x - 6, y - 6, x + w + 6, y + h + 6, 60))
    TARDE.append(f'<g transform="translate({x} {y})"><rect x="5" y="8" width="{w}" height="{h}" rx="20" fill="{SOMBRA}" opacity=".45"/><rect width="{w}" height="{h}" rx="20" fill="{MARINO}" stroke="{CREMA}" stroke-width="4"/><text x="{w / 2}" y="68" font-size="54" font-weight="800" text-anchor="middle" fill="{CREMA}">Candelaria <tspan fill="#ffd45e">·</tspan> mapa del pueblo</text><text x="{w / 2}" y="104" font-size="19.5" font-weight="600" text-anchor="middle" fill="#a2cdfe">De la disco a la casa, a pie y de noche. Ojalá con llaves.</text></g>')
    # leyenda: franja propia debajo del mapa, para no tapar nada
    filas = [("casa", AMIGO_O, "Casa de un amigo"), ("disco", INICIO, "Disco"), ("comida", 0, "Comida"), ("bar", 0, "Bar"), ("botilleria", 0, "Botillería"), ("bencinera", 0, "Bencinera"), ("mall", 0, "Mall"), ("supermercado", 0, "Supermercado"), ("tienda", 0, "Tienda"),
             ("salud", 0, "Salud"), ("deporte", 0, "Deporte"), ("parque", 0, "Parque"), ("pacos", 0, "Pacos"), ("iglesia", 0, "Iglesia"), ("metro", 0, "Metro"), ("colegio", 0, "Campus"), ("diversiones", 0, "Juegos"), ("obra", 0, "Obra"),
             ("hito", 0, "Funicular"), ("banca", "#8a5a2e", "Banca con historia"), ("evento", "#ffc21f", "Cosas que pasan"), ("salida", "#2f7a5c", "Salida del mapa"), ("barrera", "#d2383a", "Solo en auto")]
    faltan = {l["tipo"] for l in M["lugares"] if l["id"] not in SIN_ETIQUETA} - {f[0] for f in filas}
    if faltan: print("la leyenda no explica:", ", ".join(sorted(faltan)))
    w, h, x, y = ANCHO - 2 * MARGEN, PIE - 22, MARGEN, ALTO - MARGEN + 26; columnas = 8
    s = f'<g transform="translate({x} {y})"><rect x="5" y="8" width="{w}" height="{h}" rx="18" fill="{SOMBRA}" opacity=".35"/><rect width="{w}" height="{h}" rx="18" fill="{CREMA}" stroke="{MARINO}" stroke-width="5"/>'
    for i, (ic, c, t) in enumerate(filas): s += f'<g transform="translate({44 + (i % columnas) * 226} {37 + i // columnas * 46})"><circle r="15.500" fill="{c or COLOR_TIPO[ic]}"/>{ICONO[ic]}<text x="25" dy=".36em" font-size="19" font-weight="600" fill="{MARINO}">{t}</text></g>'
    u = 40 / ESCALA * K; x1 = w - 2 * u - 190
    s += f'<g transform="translate({n(x1)} 36)"><rect width="{n(u)}" height="12" fill="{MARINO}"/><rect x="{n(u)}" width="{n(u)}" height="12" fill="#fff" stroke="{MARINO}" stroke-width="2"/>' + "".join(f'<text x="{n(u * i)}" y="34" font-size="17" font-weight="700" text-anchor="middle" fill="{MARINO}">{t}</text>' for i, t in enumerate(("0", "40", "80 m"))) + f'<text x="{n(u)}" y="60" font-size="14.500" font-weight="600" text-anchor="middle" fill="{MARINO}">80 m: 12 s corriendo, 23 caminando</text></g>'
    s += f'<g transform="translate({w - 76} 66)"><circle r="46" fill="#ffffff" stroke="{MARINO}" stroke-width="4"/><path d="M0-24L13 26L0 16z" fill="{MARINO}"/><path d="M0-24L-13 26L0 16z" fill="#d2553f"/><text y="-27" font-size="17" font-weight="800" text-anchor="middle" fill="{MARINO}">N</text></g>'
    PIE_SVG.append(s + f'<text x="{w - 24}" y="{h - 14}" font-size="13.500" font-weight="600" text-anchor="end" fill="#5b6673">{escape(M["atribucion"])}</text></g>')


def main():
    hacer_simbolos(); terreno(); cerros(); agua(); dib_calles(); dib_puentes(); dib_altura()
    paneles(); salidas(); nombres_naturales(); nombres_calles(); sal.extend(textos_calle); etiquetas(); nombres_barrios(); dib_etiquetas(); sal.extend(TARDE)
    m = MARGEN; svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{ANCHO}" height="{ALTO + PIE}" viewBox="0 0 {ANCHO} {ALTO + PIE}" font-family="Inter, \'Segoe UI\', Helvetica, Arial, sans-serif"><defs><clipPath id="mapa"><rect x="{m}" y="{m}" width="{ANCHO - 2 * m}" height="{ALTO - 2 * m}" rx="18"/></clipPath>{SIMBOLOS}</defs>'
                       f'<rect width="{ANCHO}" height="{ALTO + PIE}" fill="#a2cdfe"/><rect x="{m + 6}" y="{m + 10}" width="{ANCHO - 2 * m}" height="{ALTO - 2 * m}" rx="18" fill="{SOMBRA}" opacity=".35"/><g clip-path="url(#mapa)">' + "\n".join(sal) + f'</g><rect x="{m}" y="{m}" width="{ANCHO - 2 * m}" height="{ALTO - 2 * m}" rx="18" fill="none" stroke="{MARINO}" stroke-width="7"/>{"".join(PIE_SVG)}</svg>')
    if "--svg" in sys.argv: Path(sys.argv[sys.argv.index("--svg") + 1]).write_text(svg, encoding="utf-8")
    PNG.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory() as t:
        html = Path(t) / "mapa.html"; html.write_text(f'<!doctype html><meta charset="utf-8"><style>body{{margin:0}}svg{{display:block}}</style>{svg}', encoding="utf-8")
        js = f"const {{chromium}}=require('playwright');(async()=>{{const b=await chromium.launch();const p=await b.newPage({{viewport:{{width:{ANCHO},height:{ALTO + PIE}}}}});await p.goto({json.dumps(html.as_uri())});await p.evaluate(()=>document.fonts.ready);await p.screenshot({{path:{json.dumps(str(PNG))}}});await b.close()}})().catch(e=>{{console.error(e);process.exit(1)}})"
        r = subprocess.run(["node", "-e", js], capture_output=True, text=True)
    if r.returncode: print("No pude pasar el svg a png (¿falta node con playwright?):\n" + r.stderr[-800:]); return 1
    print(f"Guardado {PNG.relative_to(RAIZ)} ({ANCHO}x{ALTO + PIE}, {PNG.stat().st_size // 1024} KB, svg {len(svg) // 1024} KB)"); return 0


if __name__ == "__main__":
    sys.exit(main())
