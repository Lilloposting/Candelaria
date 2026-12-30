#!/usr/bin/env python3
"""Dibuja la tipografia del juego (trazo grueso y redondo) y la escribe como TTF, sin fontTools.
Uso: python hacer_fuente.py <carpeta de salida>    (necesita shapely)"""
import math, struct, sys, os
from shapely.geometry import LineString, Point, Polygon, MultiPolygon
from shapely.ops import unary_union

UPM, CAP, XH, ASC, DESC = 1000, 700, 520, 745, -190


class T:
    """Trazo: junta lineas centrales; los arcos son superelipses para que las curvas queden cuadraditas."""
    def __init__(s, w): s.h = w / 2.0; s.ls = []; s.p = []; s.pts = []; s.extra = []; s.resta = []
    def m(s, x, y): s.fin(); s.p = [(x, y)]; return s
    def l(s, x, y): s.p.append((x, y)); return s
    def a(s, cx, cy, rx, ry, g0, g1, n=2.35):
        k = max(6, int(abs(g1 - g0) / 5))
        for i in range(k + 1):
            t = math.radians(g0 + (g1 - g0) * i / k); c, e = math.cos(t), math.sin(t)
            s.p.append((cx + rx * math.copysign(abs(c) ** (2 / n), c), cy + ry * math.copysign(abs(e) ** (2 / n), e)))
        return s
    def b(s, x1, y1, x2, y2, x3, y3):
        x0, y0 = s.p[-1]
        for i in range(1, 19):
            t = i / 18.0; u = 1 - t
            s.p.append((u**3 * x0 + 3 * u * u * t * x1 + 3 * u * t * t * x2 + t**3 * x3, u**3 * y0 + 3 * u * u * t * y1 + 3 * u * t * t * y2 + t**3 * y3))
        return s
    def fin(s):
        if len(s.p) > 1: s.ls.append(list(s.p))
        s.p = []; return s
    def dot(s, x, y, r=None): s.fin(); s.pts.append((x, y, r or s.h * 1.18)); return s
    def forma(s):
        s.fin(); g = [LineString(p).buffer(s.h, 14) for p in s.ls] + [Point(x, y).buffer(r, 14) for x, y, r in s.pts] + s.extra
        f = unary_union(g)
        for r in s.resta: f = f.difference(r)
        return f


def glifos(w):
    """w = grosor. Devuelve {char: (forma, avance)}"""
    h = w / 2.0; G = {}; Lb = 46 if w > 125 else 52       # aire a los lados
    def pon(ch, ancho, fn, lb=None, rb=None):
        t = T(w); fn(t, h, ancho - h, h, CAP - h); G[ch] = (t.forma(), ancho, Lb if lb is None else lb, Lb if rb is None else rb)
    k = 1.0 if w > 125 else 0.93
    def A(v): return int(v * k)
    M = CAP * 0.5
    # ---------- mayusculas ----------
    pon('A', A(640), lambda t, l, r, b, T_: t.m(l, b).l((l + r) / 2 - 8, T_).l((l + r) / 2 + 8, T_).l(r, b).m(l + (r - l) * .17, 225 if w < 125 else 232).l(r - (r - l) * .17, 225 if w < 125 else 232), 14, 14)
    def fB(t, l, r, b, T_):
        m = M + 18; r1 = r - 26
        t.m(l, b).l(l, T_).l(r1 - 150, T_).a(r1 - 150, (T_ + m) / 2, 150, (T_ - m) / 2, 90, -90).l(l, m)
        t.m(l, m).l(r - 165, m).a(r - 165, (b + m) / 2, 165, (m - b) / 2, 90, -90).l(l, b)
    pon('B', A(590), fB)
    pon('C', A(620), lambda t, l, r, b, T_: arcC(t, l, r, b, T_, 42, 318))
    pon('D', A(630), lambda t, l, r, b, T_: t.m(l, b).l(l, T_).l(l + (r - l) * .42, T_).a(l + (r - l) * .42, M, (r - l) * .58, T_ - M, 90, -90, 2.5).l(l, b))
    pon('E', A(530), lambda t, l, r, b, T_: t.m(r, T_).l(l, T_).l(l, b).l(r, b).m(l, M + 8).l(r - 36, M + 8), None, 34)
    pon('F', A(515), lambda t, l, r, b, T_: t.m(r, T_).l(l, T_).l(l, b).m(l, M - 6).l(r - 40, M - 6), None, 22)
    def fG(t, l, r, b, T_): arcC(t, l, r, b, T_, 42, 318, False); t.l(r, M - 40).l((l + r) / 2 + 40, M - 40)
    pon('G', A(660), fG)
    pon('H', A(630), lambda t, l, r, b, T_: t.m(l, b).l(l, T_).m(r, b).l(r, T_).m(l, M).l(r, M))
    pon('I', w, lambda t, l, r, b, T_: t.m(l, b).l(l, T_))
    pon('J', A(480), lambda t, l, r, b, T_: t.m(r, T_).l(r, 215).a((l + r) / 2, 215, (r - l) / 2, 215 - b, 0, -150), 20)
    pon('K', A(610), lambda t, l, r, b, T_: t.m(l, b).l(l, T_).m(r - 12, T_).l(l + 20, M - 30).m(l + (r - l) * .36, M + 40).l(r, b), None, 14)
    pon('L', A(500), lambda t, l, r, b, T_: t.m(l, T_).l(l, b).l(r, b), None, 20)
    pon('M', A(790), lambda t, l, r, b, T_: t.m(l, b).l(l + 6, T_).l((l + r) / 2, 190).l(r - 6, T_).l(r, b))
    pon('N', A(655), lambda t, l, r, b, T_: t.m(l, b).l(l, T_).l(r, b).l(r, T_))
    pon('O', A(690), lambda t, l, r, b, T_: oval(t, l, r, b, T_))
    pon('P', A(575), lambda t, l, r, b, T_: t.m(l, b).l(l, T_).l(r - 175, T_).a(r - 175, (T_ + 270) / 2, 175, (T_ - 270) / 2, 90, -90).l(l, 270), None, 26)
    pon('Q', A(690), lambda t, l, r, b, T_: oval(t, l, r, b, T_).m((l + r) / 2 + 50, 200).l(r - 6, 30))
    pon('R', A(600), lambda t, l, r, b, T_: t.m(l, b).l(l, T_).l(r - 185, T_).a(r - 185, (T_ + 300) / 2, 172, (T_ - 300) / 2, 90, -90).l(l, 300).m(l + (r - l) * .48, 300).l(r, b), None, 20)
    pon('S', A(570), lambda t, l, r, b, T_: ese(t, l, r, b, T_))
    pon('T', A(560), lambda t, l, r, b, T_: t.m(l, T_).l(r, T_).m((l + r) / 2, T_).l((l + r) / 2, b), 16, 16)
    pon('U', A(630), lambda t, l, r, b, T_: t.m(l, T_).l(l, 270).a((l + r) / 2, 270, (r - l) / 2, 270 - b, 180, 360).l(r, T_))
    pon('V', A(620), lambda t, l, r, b, T_: t.m(l, T_).l((l + r) / 2 - 8, b).l((l + r) / 2 + 8, b).l(r, T_), 14, 14)
    pon('W', A(890), lambda t, l, r, b, T_: t.m(l, T_).l(l + (r - l) * .27, b).l((l + r) / 2, 520).l(r - (r - l) * .27, b).l(r, T_), 14, 14)
    pon('X', A(615), lambda t, l, r, b, T_: t.m(l, T_).l(r, b).m(r, T_).l(l, b), 16, 16)
    pon('Y', A(600), lambda t, l, r, b, T_: t.m(l, T_).l((l + r) / 2, 320).l(r, T_).m((l + r) / 2, 320).l((l + r) / 2, b), 12, 12)
    pon('Z', A(570), lambda t, l, r, b, T_: t.m(l, T_).l(r, T_).l(l, b).l(r, b), 30, 30)
    # ---------- minusculas ----------
    X = XH - h; xm = XH / 2.0
    def pm(ch, ancho, fn, lb=None, rb=None): pon(ch, ancho, fn, lb, rb)
    pm('a', A(545), lambda t, l, r, b, T_: oval(t, l, r, b, X).m(r, X).l(r, b))
    pm('b', A(545), lambda t, l, r, b, T_: oval(t, l, r, b, X).m(l, ASC - h).l(l, b))
    pm('c', A(485), lambda t, l, r, b, T_: arcC(t, l, r + 8, b, X, 46, 314), None, 24)
    pm('d', A(545), lambda t, l, r, b, T_: oval(t, l, r, b, X).m(r, ASC - h).l(r, b))
    def fe(t, l, r, b, T_): t.m(l + 10, xm).l(r, xm).a((l + r) / 2, xm, (r - l) / 2, X - xm, 0, 318)
    pm('e', A(530), fe, None, 36)
    def ff(t, l, r, b, T_): x = l + 88; t.m(r, ASC - h).b(x + 20, ASC - h + 6, x, ASC - h - 40, x, ASC - h - 130).l(x, b).m(l, X - 4).l(r - 14, X - 4)
    pm('f', A(375), ff, 14, 8)
    def fg(t, l, r, b, T_): oval(t, l, r, b, X); t.m(r, X).l(r, DESC + h + 130).a((l + r) / 2, DESC + h + 130, (r - l) / 2, 130, 0, -140)
    pm('g', A(545), fg)
    def arco(t, l, r, b, top): t.m(l, X - 160).a((l + r) / 2, X - 175, (r - l) / 2, 175, 180, 0).l(r, b)
    pm('h', A(535), lambda t, l, r, b, T_: (t.m(l, ASC - h).l(l, b), arco(t, l, r, b, X)))
    pm('i', w, lambda t, l, r, b, T_: t.m(l, b).l(l, X).dot(l, ASC - h * .95), None, None)
    pm('j', A(215) + int(h), lambda t, l, r, b, T_: t.m(r, X).l(r, DESC + h + 90).b(r, DESC + h + 10, r - 50, DESC + h, l, DESC + h).dot(r, ASC - h * .95), -40)
    pm('k', A(510), lambda t, l, r, b, T_: t.m(l, ASC - h).l(l, b).m(r - 14, X).l(l + 16, 210).m(l + (r - l) * .34, 262).l(r, b), None, 14)
    pm('l', w, lambda t, l, r, b, T_: t.m(l, ASC - h).l(l, b))
    def fm(t, l, r, b, T_):
        c = (l + r) / 2; t.m(l, X).l(l, b); q = (c - l) / 2
        t.m(l, X - 150).a(l + q, X - 160, q, 160, 180, 0).l(c, b).m(c, X - 150).a(c + q, X - 160, q, 160, 180, 0).l(r, b)
    pm('m', A(805), fm)
    pm('n', A(535), lambda t, l, r, b, T_: (t.m(l, X).l(l, b), arco(t, l, r, b, X)))
    pm('o', A(550), lambda t, l, r, b, T_: oval(t, l, r, b, X))
    pm('p', A(545), lambda t, l, r, b, T_: oval(t, l, r, b, X).m(l, X).l(l, DESC + h))
    pm('q', A(545), lambda t, l, r, b, T_: oval(t, l, r, b, X).m(r, X).l(r, DESC + h))
    pm('r', A(375), lambda t, l, r, b, T_: t.m(l, X).l(l, b).m(l, X - 170).b(l + 10, X - 40, l + 90, X, r, X - 2), None, 10)
    pm('s', A(465), lambda t, l, r, b, T_: ese(t, l, r, b, X), 34, 34)
    def ft(t, l, r, b, T_): x = l + 82; t.m(x, 660 - h).l(x, 165).b(x, b + 10, x + 40, b, r, b + 2).m(l, X - 4).l(r - 8, X - 4)
    pm('t', A(375), ft, 14, 14)
    pm('u', A(535), lambda t, l, r, b, T_: t.m(l, X).l(l, 235).a((l + r) / 2, 235, (r - l) / 2, 235 - b, 180, 360).m(r, X).l(r, b))
    pm('v', A(520), lambda t, l, r, b, T_: t.m(l, X).l((l + r) / 2 - 6, b).l((l + r) / 2 + 6, b).l(r, X), 12, 12)
    pm('w', A(760), lambda t, l, r, b, T_: t.m(l, X).l(l + (r - l) * .26, b).l((l + r) / 2, 380).l(r - (r - l) * .26, b).l(r, X), 12, 12)
    pm('x', A(510), lambda t, l, r, b, T_: t.m(l, X).l(r, b).m(r, X).l(l, b), 16, 16)
    pm('y', A(520), lambda t, l, r, b, T_: t.m(l, X).l((l + r) / 2 + 4, b + 30).m(r, X).l((l + r) / 2 - 40, DESC + h + 60).b((l + r) / 2 - 70, DESC + h, (l + r) / 2 - 110, DESC + h, l + 40, DESC + h + 4), 12, 12)
    pm('z', A(470), lambda t, l, r, b, T_: t.m(l, X).l(r, X).l(l, b).l(r, b), 30, 30)
    # ---------- numeros (mismo ancho) ----------
    N = A(560)
    pon('0', N, lambda t, l, r, b, T_: oval(t, l, r, b, T_), 34, 34)
    pon('1', N, lambda t, l, r, b, T_: t.m(l + 70, T_ - 120).l((l + r) / 2 + 30, T_).l((l + r) / 2 + 30, b), 34, 34)
    pon('2', N, lambda t, l, r, b, T_: dos(t, l, r, b, T_), 34, 34)
    def f3(t, l, r, b, T_):
        c = (l + r) / 2 - 10; m = M + 22; arc0(t, c, (T_ + m) / 2, r - c - 20, (T_ - m) / 2, 150, -90); t.fin(); arc0(t, c, (m + b) / 2, r - c, (m - b) / 2, 90, -152); t.fin(); t.m(c - 40, m).l(c + 8, m)
    pon('3', N, f3, 34, 34)
    pon('4', N, lambda t, l, r, b, T_: t.m(r - 120, b).l(r - 120, T_).l(l, 215).l(r, 215), 26, 26)
    def f5(t, l, r, b, T_): c = (l + r) / 2 - 12; t.m(r - 30, T_).l(l + 34, T_).l(l + 18, M + 40); arc0(t, c, 228, r - c, 228 - b, 122, -148, True)
    pon('5', N, f5, 34, 34)
    def f6(t, l, r, b, T_): oval(t, l, r, b, 420); t.m(l, 230).b(l, 440, l + 110, T_ - 50, r - 90, T_)
    pon('6', N, f6, 34, 34)
    pon('7', N, lambda t, l, r, b, T_: t.m(l, T_).l(r, T_).l(l + 130, b), 34, 34)
    def f8(t, l, r, b, T_): m = M + 26; oval(t, l + 26, r - 26, m, T_); oval(t, l, r, b, m)
    pon('8', N, f8, 34, 34)
    def f9(t, l, r, b, T_): oval(t, l, r, CAP - 420, T_); t.m(r, CAP - 230).b(r, CAP - 440, r - 110, b + 50, l + 90, b)
    pon('9', N, f9, 34, 34)
    # ---------- signos ----------
    d = h * 1.16; D = 2 * d
    def s1(ch, ancho, fn, lb=34, rb=34): t = T(w); fn(t); G[ch] = (t.forma(), ancho, lb, rb)
    s1('.', D, lambda t: t.dot(d, d, d)); s1('…', D * 3 + 120, lambda t: t.dot(d, d, d).dot(d * 3 + 60, d, d).dot(d * 5 + 120, d, d))
    s1(',', D, lambda t: t.dot(d, d, d).m(d + 8, d - 6).l(d - 26, -96 + h * .3)); s1(':', D, lambda t: t.dot(d, d, d).dot(d, 410, d))
    s1(';', D, lambda t: t.dot(d, 410, d).dot(d, d, d).m(d + 8, d - 6).l(d - 26, -96 + h * .3)); s1('·', D, lambda t: t.dot(d, 300, d)); s1('•', D * 1.5, lambda t: t.dot(d * 1.5, 300, d * 1.5))
    s1('!', D, lambda t: t.dot(d, d, d).m(d, 268 + h * .2).l(d, CAP - h)); s1('¡', D, lambda t: t.dot(d, XH - d + 10, d).m(d, 262 - h * .2).l(d, DESC + h + 10))
    def preg(t, l=h, r=A(480) - h): c = (l + r) / 2; arc0(t, c, CAP - h - 160, (r - l) / 2, 160, 168, -48); t.b(c + 60, 330, c, 330, c, 262 + h * .2); t.dot(c, d, d)
    s1('?', A(480), preg)
    from shapely import affinity
    f, an, _, _ = G['?']; G['¿'] = (affinity.translate(affinity.rotate(f, 180, origin=(an / 2, CAP / 2)), 0, -180), an, 34, 34)
    s1("'", w * .8, lambda t: t.m(h * .8, CAP - h).l(h * .8, 545)); s1('"', w * .8 * 2 + 50, lambda t: t.m(h * .8, CAP - h).l(h * .8, 545).m(h * 2.4 + 50, CAP - h).l(h * 2.4 + 50, 545))
    for c1, c2 in (('‘', "'"), ('’', "'"), ('“', '"'), ('”', '"'), ('´', "'"), ('`', "'")): G[c1] = G[c2]
    fino = max(.62 * h, 34)
    def par(t, s): t.h = h * .9; x0, x1 = (h + 110, h) if s > 0 else (h, h + 110); t.m(x0, ASC).b(x1 - 10 * s, 540, x1 - 10 * s, 60, x0, DESC + h * .6)
    s1('(', 110 + w, lambda t: par(t, 1)); s1(')', 110 + w, lambda t: par(t, -1))
    s1('[', 120 + w, lambda t: t.m(120 + h, ASC - h).l(h, ASC - h).l(h, DESC + h).l(120 + h, DESC + h)); s1(']', 120 + w, lambda t: t.m(h, ASC - h).l(120 + h, ASC - h).l(120 + h, DESC + h).l(h, DESC + h))
    s1('-', 330, lambda t: t.m(h, 275).l(330 - h, 275)); s1('–', 480, lambda t: t.m(h, 275).l(480 - h, 275)); s1('—', 760, lambda t: t.m(h, 275).l(760 - h, 275)); s1('_', 520, lambda t: t.m(h, -70).l(520 - h, -70), 0, 0)
    s1('+', 480, lambda t: t.m(h, 300).l(480 - h, 300).m(240, 300 - 240 + h).l(240, 540 - h)); s1('=', 460, lambda t: t.m(h, 210).l(460 - h, 210).m(h, 400 + w * .1).l(460 - h, 400 + w * .1)); s1('×', 420, lambda t: t.m(h, 300 - 210 + h).l(420 - h, 510 - h).m(h, 510 - h).l(420 - h, 90 + h))
    s1('/', 420, lambda t: t.m(h, -40).l(420 - h, ASC - h), 14, 14); s1('\\', 420, lambda t: t.m(h, ASC - h).l(420 - h, -40), 14, 14); s1('|', w, lambda t: t.m(h, DESC + h).l(h, ASC))
    s1('<', 420, lambda t: t.m(420 - h, 500 - h * .4).l(h, 280).l(420 - h, 60 + h * .4)); s1('>', 420, lambda t: t.m(h, 500 - h * .4).l(420 - h, 280).l(h, 60 + h * .4))
    s1('«', 520, lambda t: [t.m(x + 170, 430).l(x + h, 280).l(x + 170, 130) for x in (0, 250)]); s1('»', 520, lambda t: [t.m(x + h, 430).l(x + 170, 280).l(x + h, 130) for x in (0, 250)])
    def ast(t): t.h = h * .75; [t.m(170, 530).l(170 + 125 * math.cos(math.radians(a)), 530 + 125 * math.sin(math.radians(a))) for a in (90, 162, 234, 306, 18)]
    s1('*', 340, ast); s1('°', 300, lambda t: (setattr(t, 'h', h * .7), oval(t, h * .7, 300 - h * .7, CAP - 300 + h * .7, CAP - h * .7)))
    def alm(t): t.h = h * .8; t.m(190, 40).l(250, 660).m(400, 40).l(460, 660).m(60, 230).l(590, 230).m(70, 470).l(600, 470)
    s1('#', 650, alm)
    def pct(t): t.h = h * .82; q = t.h; oval(t, q, 290 - q, 390 + q - 10, 700 - q); oval(t, 470 + q, 760 - q, q, 310 - q); t.m(180, 30).l(580, 670)
    s1('%', 760, pct)
    def amp(t): t.m(620 - h, h).l(200, 440).b(130, 520, 170, CAP - h, 300, CAP - h).b(420, CAP - h, 440, 520, 330, 440).b(60, 320, h, 260, h, 190).b(h, h, 200, h, 280, h).b(440, h, 530, 170, 560, 300)
    s1('&', 640, amp)
    def arr(t): t.h = h * .62; q = t.h; oval(t, q, 800 - q, -90 + q, 700 - q); oval(t, 250, 520, 180, 440); t.m(520, 440).l(520, 230).b(530, 160, 690, 170, 800 - q, 330)
    s1('@', 800, arr)
    f, an, lb, rb = G['S']; G['$'] = (unary_union([f, LineString([(an / 2, -70), (an / 2, 60)]).buffer(h * .72, 14), LineString([(an / 2, CAP - 60), (an / 2, CAP + 70)]).buffer(h * .72, 14)]), an, lb, rb)
    def fl(t, dx, dy): cx, cy = 280, 290; t.m(cx - dx * 210, cy - dy * 210).l(cx + dx * 210, cy + dy * 210).m(cx + dx * 210 - 170 * (dx + dy), cy + dy * 210 - 170 * (dy + dx)).l(cx + dx * 210, cy + dy * 210).l(cx + dx * 210 - 170 * (dx - dy), cy + dy * 210 - 170 * (dy - dx))
    for c, dx, dy in (('→', 1, 0), ('←', -1, 0), ('↑', 0, 1), ('↓', 0, -1)): s1(c, 560, lambda t, dx=dx, dy=dy: fl(t, dx, dy))
    s1('✓', 560, lambda t: t.m(h, 290).l(210, 120).l(560 - h, 560)); s1('~', 470, lambda t: t.m(h, 260).b(140, 400, 200, 360, 240, 300).b(290, 230, 350, 210, 470 - h, 340)); s1('^', 420, lambda t: t.m(h, 480).l(210, 650).l(420 - h, 480))
    est = Polygon([(300 + (300 if i % 2 == 0 else 135) * math.cos(math.radians(90 + 36 * i)), 330 + (300 if i % 2 == 0 else 135) * math.sin(math.radians(90 + 36 * i))) for i in range(10)]).buffer(24, 8); G['★'] = (est, 600, 30, 30)
    cor = unary_union([Point(170, 420).buffer(150, 20), Point(430, 420).buffer(150, 20), Polygon([(38, 350), (300, 20), (562, 350), (430, 420), (300, 400), (170, 420)])]).buffer(18, 8); G['♥'] = (cor, 600, 30, 30)
    # ---------- tildes ----------
    def acento(base, tipo, alto):
        f, an, lb, rb = G[base]; c = (f.bounds[0] + f.bounds[2]) / 2; t = T(w * .86); y = alto + 62 + h * .5
        if tipo == 'aguda': t.m(c - 34, y).l(c + 52, y + 92)
        elif tipo == 'grave': t.m(c + 34, y).l(c - 52, y + 92)
        elif tipo == 'dier': t.dot(c - 112, y + 40, h * 1.02).dot(c + 112, y + 40, h * 1.02)
        elif tipo == 'tilde': t.h = h * .74; t.m(c - 150, y + 6).b(c - 90, y + 100, c - 30, y + 70, c, y + 40).b(c + 30, y + 10, c + 90, y - 10, c + 150, y + 84)
        elif tipo == 'circ': t.h = h * .8; t.m(c - 110, y).l(c, y + 90).l(c + 110, y)
        return (unary_union([f, t.forma()]), an, lb, rb)
    sinp = T(w); sinp.m(h, h).l(h, X); G['ı'] = (sinp.forma(), w, Lb, Lb)
    for b0, cs in (('a', 'áàäâ'), ('e', 'éèëê'), ('ı', 'íìïî'), ('o', 'óòöô'), ('u', 'úùüû')):
        for c, tp in zip(cs, ('aguda', 'grave', 'dier', 'circ')): G[c] = acento(b0, tp, XH)
        B0 = 'I' if b0 == 'ı' else b0.upper()
        for c, tp in zip(cs.upper(), ('aguda', 'grave', 'dier', 'circ')): G[c] = acento(B0, tp, CAP)
    for c in 'íìïîÍÌÏÎ':
        f, an, lb, rb = G[c]; G[c] = (f, an, max(lb, 70), max(rb, 70)) if c in 'ïîÏÎ' else (f, an, lb, rb)
    G['ñ'] = acento('n', 'tilde', XH); G['Ñ'] = acento('N', 'tilde', CAP)
    f, an, lb, rb = G['c']; G['ç'] = (unary_union([f, LineString([(an / 2, 20), (an / 2 - 10, -110)]).buffer(h * .7, 14)]), an, lb, rb)
    G['º'] = (affinity.scale(G['o'][0], .55, .55, origin=(0, CAP + 90)), an * .55, 24, 24); G['ª'] = (affinity.scale(G['a'][0], .55, .55, origin=(0, CAP + 90)), an * .55, 24, 24)
    G[' '] = (None, 235 if w > 125 else 250, 0, 0); G['\u00a0'] = G[' ']
    return G


def oval(t, l, r, b, T_):
    t.fin(); t.a((l + r) / 2.0, (b + T_) / 2.0, (r - l) / 2.0, (T_ - b) / 2.0, 0, 360, 2.45); t.fin(); return t
def arcC(t, l, r, b, T_, g0, g1, cierra=True):
    t.fin(); t.a((l + r) / 2.0, (b + T_) / 2.0, (r - l) / 2.0, (T_ - b) / 2.0, g0, g1, 2.45)
    if cierra: t.fin()
    return t
def arc0(t, cx, cy, rx, ry, g0, g1, sigue=False):
    if not sigue: t.fin()
    t.a(cx, cy, rx, ry, g0, g1, 2.25); return t
def ese(t, l, r, b, T_):
    m = (b + T_) / 2.0 + (T_ - b) * .015; c = (l + r) / 2.0; t.fin()
    t.a(c, (T_ + m) / 2, (r - l) / 2 - 8, (T_ - m) / 2, 34, 270, 2.3).a(c, (m + b) / 2, (r - l) / 2, (m - b) / 2, 90, -146, 2.3); t.fin(); return t
def dos(t, l, r, b, T_):
    c = (l + r) / 2.0 - 6; ry = 175; t.fin(); t.a(c, T_ - ry, r - c - 10, ry, 160, -30, 2.2).l(l, b).l(r, b); t.fin(); return t


# ---------------------------------------------------------------- TTF
def contornos(f, dx):
    ps = [] if f is None or f.is_empty else (list(f.geoms) if isinstance(f, MultiPolygon) else [f]); out = []
    for p in ps:
        if not isinstance(p, Polygon) or p.area < 30: continue
        for i, an in enumerate([p.exterior] + list(p.interiors)):
            q = Polygon(an).simplify(.7).exterior; c = [(int(round(x + dx)), int(round(y))) for x, y in list(q.coords)[:-1]]
            lim = [c[0]]
            for a in c[1:]:
                if a != lim[-1]: lim.append(a)
            if lim[-1] == lim[0]: lim.pop()
            if len(lim) < 3: continue
            ar = sum(lim[j][0] * lim[(j + 1) % len(lim)][1] - lim[(j + 1) % len(lim)][0] * lim[j][1] for j in range(len(lim)))
            if (ar > 0) == (i == 0): lim.reverse()      # afuera: horario; huecos: antihorario
            out.append(lim)
    return out

def glifo_bin(cs):
    if not cs: return b''
    xs = [x for c in cs for x, _ in c]; ys = [y for c in cs for _, y in c]
    d = struct.pack('>hhhhh', len(cs), min(xs), min(ys), max(xs), max(ys)); n = -1
    for c in cs: n += len(c); d += struct.pack('>H', n)
    d += struct.pack('>H', 0); fl = b''; bx = b''; by = b''; px = py = 0
    for c in cs:
        for x, y in c:
            f = 1; ex, ey = x - px, y - py; px, py = x, y
            if ex == 0: f |= 16
            elif -256 < ex < 256: f |= 2 | (16 if ex > 0 else 0); bx += struct.pack('>B', abs(ex))
            else: bx += struct.pack('>h', ex)
            if ey == 0: f |= 32
            elif -256 < ey < 256: f |= 4 | (32 if ey > 0 else 0); by += struct.pack('>B', abs(ey))
            else: by += struct.pack('>h', ey)
            fl += struct.pack('>B', f)
    d += fl + bx + by
    return d + b'\0' * (-len(d) % 4)

def escribir(G, familia, estilo, peso, ruta):
    chars = sorted(G.keys(), key=ord); nombres = ['.notdef'] + chars; notdef = Polygon([(60, 0), (440, 0), (440, 700), (60, 700)]).difference(Polygon([(130, 70), (370, 70), (370, 630), (130, 630)]))
    datos = [(contornos(notdef, 0), 500)]
    for c in chars: f, an, lb, rb = G[c]; datos.append((contornos(f, lb), int(round(an + lb + rb))))
    glyf = b''; loca = [0]; hmtx = b''; bxs = []
    for cs, av in datos:
        b = glifo_bin(cs); glyf += b; loca.append(len(glyf)); xs = [x for c in cs for x, _ in c]; ys = [y for c in cs for _, y in c]
        lsb = min(xs) if xs else 0; hmtx += struct.pack('>Hh', av, lsb)
        if xs: bxs.append((min(xs), min(ys), max(xs), max(ys), av - max(xs), lsb))
    n = len(datos); xmin = min(b[0] for b in bxs); ymin = min(b[1] for b in bxs); xmax = max(b[2] for b in bxs); ymax = max(b[3] for b in bxs)
    asc, desc = 960, -240; t = {}
    t['head'] = struct.pack('>IIIIHHQQhhhhHHhhh', 0x00010000, 0x00010000, 0, 0x5F0F3CF5, 3, UPM, 3800000000, 3800000000, xmin, ymin, xmax, ymax, 1 if peso >= 700 else 0, 8, 2, 1, 0)
    t['hhea'] = struct.pack('>IhhhHhhhhhhhhhhhH', 0x00010000, asc, desc, 0, max(d[1] for d in datos), min(b[5] for b in bxs), min(b[4] for b in bxs), xmax, 1, 0, 0, 0, 0, 0, 0, 0, n)
    t['maxp'] = struct.pack('>IHHHHHHHHHHHHHH', 0x00010000, n, max(sum(len(c) for c in d[0]) for d in datos), max(len(d[0]) for d in datos), 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0)
    t['hmtx'] = hmtx; t['loca'] = b''.join(struct.pack('>I', x) for x in loca); t['glyf'] = glyf
    seg = []                                                     # cmap formato 4
    for i, c in enumerate(chars):
        u = ord(c); g = i + 1
        if seg and seg[-1][1] == u - 1 and seg[-1][2] + (u - seg[-1][0]) == g: seg[-1][1] = u
        else: seg.append([u, u, g])
    seg.append([0xFFFF, 0xFFFF, 0]); sc = len(seg); e = int(math.log2(sc)); sr = 2 * 2 ** e
    sub = struct.pack('>HHHH', sc * 2, sr, e, sc * 2 - sr) + b''.join(struct.pack('>H', s[1]) for s in seg) + b'\0\0' + b''.join(struct.pack('>H', s[0]) for s in seg)
    sub += b''.join(struct.pack('>H', (s[2] - s[0]) & 0xFFFF if s[0] != 0xFFFF else 1) for s in seg) + b'\0\0' * sc
    sub = struct.pack('>HHH', 4, len(sub) + 6, 0) + sub; t['cmap'] = struct.pack('>HHHHIHHI', 0, 2, 0, 3, 20, 3, 1, 20) + sub
    textos = {0: 'Hecha para el juego Candelaria', 1: familia, 2: estilo, 3: familia + ' ' + estilo + ' 1.0', 4: familia + ' ' + estilo, 5: 'Version 1.0', 6: (familia + '-' + estilo).replace(' ', '')}
    rec = b''; st = b''
    for k_, v in sorted(textos.items()): b = v.encode('utf-16-be'); rec += struct.pack('>HHHHHH', 3, 1, 0x409, k_, len(b), len(st)); st += b
    t['name'] = struct.pack('>HHH', 0, len(textos), 6 + len(rec)) + rec + st; t['post'] = struct.pack('>IIhhIIIII', 0x00030000, 0, -100, 80, 0, 0, 0, 0, 0)
    prom = sum(d[1] for d in datos) // n
    t['OS/2'] = struct.pack('>HhHHHhhhhhhhhhhh10sIIII4sHHHhhhHHIIhhHHH', 4, prom, peso, 5, 0, 650, 600, 0, 75, 650, 600, 0, 350, 60, 300, 0, b'\0' * 10, 0x3, 0, 0, 0, b'CAND', 0x20 if peso >= 700 else 0x40, ord(chars[0]), min(0xFFFF, ord(chars[-1])), asc, desc, 0, asc, -desc, 1, 0, XH, CAP, 0, 32, 1)
    def cs(b): b += b'\0' * (-len(b) % 4); return sum(struct.unpack('>%dI' % (len(b) // 4), b)) & 0xFFFFFFFF
    tags = sorted(t); nt = len(tags); e = int(math.log2(nt)); off = 12 + 16 * nt; dirn = b''; cuerpo = b''
    for tg in tags: b = t[tg]; dirn += tg.encode() + struct.pack('>III', cs(b), off + len(cuerpo), len(b)); cuerpo += b + b'\0' * (-len(b) % 4)
    todo = struct.pack('>IHHHH', 0x00010000, nt, 16 * 2 ** e, e, 16 * nt - 16 * 2 ** e) + dirn + cuerpo
    aj = (0xB1B0AFBA - cs(todo)) & 0xFFFFFFFF; ph = off + sum(len(t[x]) + (-len(t[x]) % 4) for x in tags[:tags.index('head')]); todo = todo[:ph + 8] + struct.pack('>I', aj) + todo[ph + 12:]
    open(ruta, 'wb').write(todo); print(ruta, len(todo), 'bytes,', n, 'glifos')


if __name__ == '__main__':
    sal = sys.argv[1] if len(sys.argv) > 1 else '.'
    escribir(glifos(150), 'Cande Titulo', 'Bold', 800, os.path.join(sal, 'CandeTitulo.ttf'))
    escribir(glifos(118), 'Cande Texto', 'Regular', 500, os.path.join(sal, 'CandeTexto.ttf'))
