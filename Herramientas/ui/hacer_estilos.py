#!/usr/bin/env python3
"""Los estilos se escriben en Herramientas/ui/Estilos.uss como se ven en un navegador (mezcla en gamma).
El proyecto de Unity mezcla en espacio lineal, asi que aqui se corrige el alfa de cada rgba() y se deja el resultado en Resources/UI/Estilos.uss.
Uso: python3 hacer_estilos.py     (misma cuenta que Lienzo.AlfaLineal en Elementos.cs)"""
import re, os
A = os.path.dirname(os.path.abspath(__file__)); SAL = os.path.join(A, '../../Assets/Candelaria/Resources/UI/Estilos.uss')
def L(x): return max(0.0, min(1.0, x)) ** 2.2
def alfa(luz, a):
    f = .13 if luz > .42 else .36; d = L(luz) - L(f)
    return a if abs(d) < .02 else max(0.0, min(1.0, (L(luz * a + f * (1 - a)) - L(f)) / d))
def cambia(m):
    r, g, b, a = int(m[1]), int(m[2]), int(m[3]), float(m[4])
    if a <= 0 or a >= 1: return m[0]
    return 'rgba(%d, %d, %d, %s)' % (r, g, b, ('%.3f' % alfa((r * .299 + g * .587 + b * .114) / 255, a)).rstrip('0').rstrip('.'))
s = open(os.path.join(A, 'Estilos.uss'), encoding='utf-8').read()
s = re.sub(r'rgba\((\d+), (\d+), (\d+), ([\d.]+)\)', cambia, s)
s = s.replace('/* Estilos de Candelaria.', '/* GENERADO por Herramientas/ui/hacer_estilos.py desde Herramientas/ui/Estilos.uss: editar alla.\n   Estilos de Candelaria.', 1)
open(SAL, 'w', encoding='utf-8').write(s); print('listo', os.path.normpath(SAL))
