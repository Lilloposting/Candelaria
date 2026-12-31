#!/bin/bash
# Un jugador automático recorre el juego de verdad dentro de Unity, sin ventana, y deja fotos y un registro. No molesta al juego normal: solo despierta con CANDE_PROBAR.
# uso: probar.sh <guiones> <carpeta fotos> <registro> [segundos máximo]
#   guiones: noche, red, minis, poderes, lugares, gente, autos, clima (varios separados por coma)
#   CANDE_FICHA = amigo, CANDE_SEMILLA = noche, UNITY = ruta del editor
#   JUEGO = ejecutable de Linux hecho con Construir.PruebaLinux: en vez del editor corre ese, con ventana y clics de verdad
P=$(cd "$(dirname "$0")/../.." && pwd); U=${UNITY:-/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity}
export CANDE_PROBAR="$1" CANDE_FOTOS="$2" LIBGL_ALWAYS_SOFTWARE=1; [ -f /usr/share/vulkan/icd.d/lvp_icd.json ] && export VK_ICD_FILENAMES=/usr/share/vulkan/icd.d/lvp_icd.json
rm -f "$3"; mkdir -p "$2"; rm -f "$2"/*.png
if [ -n "$JUEGO" ]; then timeout ${4:-3000} xvfb-run -a -s "-screen 0 1280x720x24" "$JUEGO" -logFile "$3" -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -force-vulkan
else timeout ${4:-3000} xvfb-run -a -s "-screen 0 1280x720x24" "$U" -batchmode -projectPath "$P" -executeMethod Cande.Editor.Probar.Entrar -logFile "$3" -force-vulkan -job-worker-count 2 -desiredWorkerCount 0; fi
s=$?; echo "salida $s" >> "$3"; grep -E "error CS|Shader error|\[PRUEBA\]" "$3" | sed 's/^\[PRUEBA\] //' ; echo "salida $s"; exit $s
