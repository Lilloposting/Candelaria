#!/usr/bin/env python3
"""Hub.uss se escribe como se ve en un navegador (mezcla en gamma); el proyecto mezcla en espacio lineal. Aqui se corrige el alfa de cada rgba() y se deja en Resources/UI/Hub.uss.
Uso: python3 hacer_estilos.py     (misma cuenta que KitHub.Tinte)"""
import re, os
A = os.path.dirname(os.path.abspath(__file__)); SAL = os.path.join(A, '../../../Assets/Candelaria/Resources/UI/Hub.uss')
def L(x): return max(0.0, min(1.0, x)) ** 2.2
def alfa(luz, a):
    f = .13 if luz > .42 else .36; d = L(luz) - L(f)
    return a if abs(d) < .02 else max(0.0, min(1.0, (L(luz * a + f * (1 - a)) - L(f)) / d))
def cambia(m):
    r, g, b, a = int(m[1]), int(m[2]), int(m[3]), float(m[4])
    if a <= 0 or a >= 1: return m[0]
    return 'rgba(%d, %d, %d, %s)' % (r, g, b, ('%.3f' % alfa((r * .299 + g * .587 + b * .114) / 255, a)).rstrip('0').rstrip('.'))
s = open(os.path.join(A, 'Hub.uss'), encoding='utf-8').read(); s = re.sub(r'rgba\((\d+), (\d+), (\d+), ([\d.]+)\)', cambia, s)
os.makedirs(os.path.dirname(SAL), exist_ok=True); open(SAL, 'w', encoding='utf-8').write('/* GENERADO por Herramientas/net/VerHub/hacer_estilos.py desde Hub.uss de esa carpeta: editar alla. */\n' + s); print('listo', os.path.normpath(SAL))
