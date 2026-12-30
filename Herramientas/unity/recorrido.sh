#!/bin/bash
# Juega solo una noche corta dentro de Unity, sin ventana, y saca fotos con la interfaz encima.
# uso: recorrido.sh <carpeta fotos> <registro> [segundos máximo]     (UNITY = ruta del editor; por defecto la de esta máquina)
P=$(cd "$(dirname "$0")/../.." && pwd); U=${UNITY:-/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity}
export CANDE_FOTOS="$1" LIBGL_ALWAYS_SOFTWARE=1; [ -f /usr/share/vulkan/icd.d/lvp_icd.json ] && export VK_ICD_FILENAMES=/usr/share/vulkan/icd.d/lvp_icd.json
rm -f "$2"; timeout ${3:-1200} xvfb-run -a -s "-screen 0 640x360x24" "$U" -batchmode -projectPath "$P" -executeMethod Cande.Editor.Recorrido.Entrar -logFile "$2" -force-vulkan -job-worker-count 2 -desiredWorkerCount 0
s=$?; echo "salida $s" >> "$2"; grep -E "error CS|Shader error|\[RECORRIDO\]" "$2" | sort -u | head -60; exit $s
