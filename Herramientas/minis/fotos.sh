#!/bin/bash
# Fotos de los minijuegos dentro de Unity, sin ventana. uso: fotos.sh <carpeta fotos> <registro> [segundos máximo]     (UNITY = ruta del editor; variables CANDE_* en FotosMinis.cs)
P=$(cd "$(dirname "$0")/../.." && pwd); U=${UNITY:-/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity}; E=$P/Assets/Candelaria/Codigo/Editor/FotosMinis
mkdir -p "$E" "$1"; cp "$P"/Herramientas/minis/FotosMinis.cs "$P"/Herramientas/net/Pruebas/{Programa,PruebaMinis,JugadorSimulado}.cs "$E"/; trap 'rm -rf "$E" "$E.meta"' EXIT
export CANDE_FOTOS="$1" LIBGL_ALWAYS_SOFTWARE=1; [ -f /usr/share/vulkan/icd.d/lvp_icd.json ] && export VK_ICD_FILENAMES=/usr/share/vulkan/icd.d/lvp_icd.json
rm -f "$2"; timeout ${3:-1500} xvfb-run -a -s "-screen 0 640x360x24" "$U" -batchmode -projectPath "$P" -executeMethod Cande.Editor.FotosMinis.Entrar -logFile "$2" -force-vulkan -job-worker-count 2 -desiredWorkerCount 0
s=$?; echo "salida $s" >> "$2"; grep -E "error CS|Shader error|\[MINIS\]|^salida" "$2" | sort -u | head -80; exit $s
