# Candelaria

Son las 4:07, cerró Candelaria y hay que volver a la casa. Un friendslop en 3D, en tercera persona, para jugar online con el grupo: cada uno es un monito esponjoso y curado, y la noche se termina donde te duermes. Tu casa, la de un amigo, la Copec, una banca, el after o en cana.

Hecho en **Unity 6000.7.1f1** (URP) y C#.

## Jugar
1. Descarga la carpeta del juego (el `.zip` que comparte el anfitrión), descomprímela entera y abre `Candelaria.exe`.
2. Si Windows reclama: *Más información* → *Ejecutar de todas formas*. Si pregunta por el firewall, acepta.
3. El anfitrión aprieta **Crear sala** y manda el código al grupo. Los demás: **Entrar con código**. Todos tienen que tener la misma versión.

Las teclas están en `LEEME.txt`, dentro del juego, y en *Cómo se juega* del menú.

## Abrir el proyecto
1. Instala **Unity Hub** y, dentro, **Unity 6000.7.1f1** (exactamente esa) con *Windows Build Support (Mono)*.
2. Instala **GitHub Desktop** y clona `Lilloposting/Candelaria` (trae Git LFS solo).
3. En Unity Hub: *Add* → *Add project from disk* → la carpeta clonada. La primera vez se demora harto en importar.
4. Menú **Candelaria → Jugar** para probar en el editor. **Candelaria → Crear el juego para Windows (.exe)** deja el ejecutable en `Builds/Windows/`.

## Qué hay dónde
| Carpeta | Qué tiene |
|---|---|
| `Docs/` | El diseño: `DISENO.md`, `FINALES.md`, `PARADAS.md`, `ENCUENTROS.md`, `QUESTS.md`, `COLA.md` (lo que viene) y `CONTRATO.md` (cómo se arma por dentro) |
| `Assets/Candelaria/Personajes/` | Una ficha `.md` por personaje: los 24 del grupo (`Jugables/`) y los de la calle (`NPCs/`) |
| `Assets/Candelaria/Codigo/Nucleo/` | Las reglas del juego, sin Unity: la sala del anfitrión, la red y cada módulo |
| `Assets/Candelaria/Codigo/Vista/` | Lo que se ve y se escucha: ciudad, monitos, interfaz, cámara, cielo |
| `Assets/Candelaria/Resources/Datos/` | El mapa (`mapa.json`), los amaneceres y las fichas ya procesadas |
| `Herramientas/` | Pruebas, simuladores y los scripts del mapa y de las fichas |

## Aportar
Lee **[CONTRIBUTING.md](CONTRIBUTING.md)**. Lo más fácil para partir es mejorar tu propia ficha.

## Créditos
El mapa del pueblo sale de datos de © colaboradores de OpenStreetMap (licencia ODbL) y de Overture Maps.
