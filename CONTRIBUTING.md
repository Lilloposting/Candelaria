# Cómo aportar a Candelaria

Bienvenido al carrete. Cualquiera del grupo puede proponer cambios: se hacen en una rama, se abre un *Pull Request* y el dueño del repo lo revisa y lo junta. **Nadie sube directo a `main`.**

## Lo más fácil: tu personaje
Cada amigo tiene su ficha en `Assets/Candelaria/Personajes/Jugables/<tu-apodo>.md`. Ahí puedes cambiar sin saber programar:
- `titulo`, `debilidad`, `helado` y la historia de abajo;
- las frases: `frases`, `frases_poder`, `frases_botado`, `frases_rescate`, `frases_reja`… (cortas: tienen que caber en un globo);
- los colores (`color_pelaje`, `color_secundario`), `pelo`, `accesorio` y `silueta`, que cambian cómo se ve tu monito.

No toques `id` ni los números (`velocidad`, `aguante`, `poder_*`…) sin conversarlo: el juego está equilibrado con ellos.

Después de cambiar una ficha, revísala (hace falta Python 3):
```bash
python3 Herramientas/personajes/validar_personajes.py
```
Tiene que decir `0 errores`. Sube también el `Assets/Candelaria/Resources/Datos/personajes.json` que se regenera.

## Ideas y errores
En la pestaña **Issues** de GitHub: *Nuevo issue* → elige **Idea**, **Error** o **Mi personaje**. Si es un error, cuenta qué estabas haciendo y, si puedes, pega una foto.

## El paso a paso con GitHub Desktop
1. *Current branch* → *New branch*: ponle tu apodo y lo que haces, por ejemplo `tala/frases-nuevas`.
2. Haz tus cambios. En GitHub Desktop aparecen a la izquierda.
3. Escribe un resumen corto abajo a la izquierda y aprieta **Commit**.
4. **Push origin** y después **Create Pull Request**. Cuenta qué cambiaste y por qué.
5. Si te piden cambios, los haces en la misma rama y vuelves a hacer *Push*.

Antes de partir algo nuevo, haz **Fetch origin** y **Pull** en `main` para trabajar sobre lo último.

## Reglas del grupo (no se negocian)
- El roast va, y con permiso de los 24. Pero **solo apodos**: nada de apellidos, RUT, teléfonos, correos, direcciones ni números de casa.
- La gente de afuera del grupo (pololas, familia, conocidos) no aparece como personaje. Los personajes nuevos son inventados.
- Nada racista, homofóbico ni sexual explícito.
- La Vieja del Pepo solo reta, tira chanclazos y da desayuno. Nada más.
- La mota va en caricatura, siempre con vendedores inventados.
- Todo lo que pasa en el mundo es 3D; en 2D solo barras, botones, íconos y textos.
- Nada de marcas, logos ni nombres reales de tiendas.

## Si vas a programar
- Unity **6000.7.1f1** exacto. No subas `Library/`, `Temp/`, `Logs/`, `Builds/` ni `UserSettings/` (ya están en `.gitignore`).
- Lee primero `Docs/CONTRATO.md`, la parte *Cómo se arma el juego*.
- `Codigo/Nucleo` es la verdad del juego: la sala del anfitrión manda y **no puede usar UnityEngine**. Lo que se ve va en `Codigo/Vista`.
- Las reglas tienen pruebas. Córrelas antes de abrir el Pull Request (hace falta .NET 8):
  ```bash
  cd Herramientas/net && dotnet run --project Pruebas.csproj -c Release
  ```
  Tiene que terminar en `0 mal`. Con un filtro corres solo algunas: `dotnet run --project Pruebas.csproj -c Release -- quests`.
- Un módulo nuevo se registra en `Nucleo/Sim/FabricaSala.cs`; un sistema de la vista, en `Vista/Base/Arranque.cs`. Para quests nuevas hay una guía en `Docs/QUESTS.md`.
- Si cambias cómo se mandan los mensajes de red (`Nucleo/Red/Protocolo.cs`), sube la `Version`: así una versión vieja no entra a una sala nueva.
