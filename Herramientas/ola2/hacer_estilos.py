#!/usr/bin/env python3
"""Pasa Herramientas/ola2/Ola2.uss a Resources/UI/Ola2.uss corrigiendo el alfa de cada rgba() para el espacio lineal del proyecto (misma cuenta que Kit.Corregir y que Herramientas/ui/hacer_estilos.py).
Uso: python3 hacer_estilos.py"""
import re, os
A = os.path.dirname(os.path.abspath(__file__)); SAL = os.path.normpath(os.path.join(A, '../../Assets/Candelaria/Resources/UI/Ola2.uss'))
L = lambda x: max(0.0, min(1.0, x)) ** 2.2
def alfa(luz, a):
    f = .13 if luz > .42 else .36; d = L(luz) - L(f)
    return a if abs(d) < .02 else max(0.0, min(1.0, (L(luz * a + f * (1 - a)) - L(f)) / d))
def cambia(m):
    r, g, b, a = int(m[1]), int(m[2]), int(m[3]), float(m[4])
    return m[0] if a <= 0 or a >= 1 else 'rgba(%d, %d, %d, %s)' % (r, g, b, ('%.3f' % alfa((r * .299 + g * .587 + b * .114) / 255, a)).rstrip('0').rstrip('.'))
s = open(os.path.join(A, 'Ola2.uss'), encoding='utf-8').read()
s = '/* GENERADO por Herramientas/ola2/hacer_estilos.py desde Herramientas/ola2/Ola2.uss: editar alla. */\n' + re.sub(r'rgba\((\d+), (\d+), (\d+), ([\d.]+)\)', cambia, s)
open(SAL, 'w', encoding='utf-8').write(s); print('listo', SAL)
