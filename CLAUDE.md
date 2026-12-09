# CLAUDE.md — Línea 0 (serious game de matemática)

Lee esto completo y después `GDD_Linea0.md`. El GDD manda en diseño y contenido; este archivo manda en lo técnico y en cómo trabajar.

## Empieza aquí (estado al 9 de diciembre de 2026)
Si llegas nuevo al proyecto (por ejemplo, el Claude de Bastián), lee esta sección antes que nada. Lo que viene después ("Fase 3", las rondas con horario, "Fase 2" y "Reglas de trabajo nocturno") es el historial de la semana de entrega: los horarios, "se presenta mañana" y "trabaja de corrido sin preguntar" ya no valen. Las reglas 2 a 8 siguen valiendo. La 1 cambia: si algo es de diseño o de contenido, pregunta antes de decidir.

**Qué es.** Línea 0 es un serious game de matemática para 1° medio (Mineduc, Unidad 1, OA 1: naturales, enteros, racionales, decimales y reales). La recta numérica es una línea de metro: cada estación es un número y el jugador lleva pasajeros soltando boletos sobre la vía. Se juega en un PC con proyector, con el curso en cuadrillas por turnos, o con una sola persona. Lo hizo BulletHelp (Alejandro "KIRO" Gómez, Darío Valdebenito y Bastián Allendes) para la UGM, y se presentó el 27 de noviembre.

**Última versión.** `main` en el commit `e8eb07c` ("R_UnaMecanica 0922: avance") es lo que se presentó. La build de esa versión está en `Builds/R_UnaMecanica_0922/Linea0_R_UnaMecanica_0922.zip`: se descomprime completo y se abre `Juego/Linea0.exe`. Tiene 28 puzzles; los 56 tests están en verde y la prueba `-auto` corre sin excepciones. La rama `votacion-sin-via` ya tiene 32 puzzles (4.5 periódico, un 5.3 nuevo de expresos con fracciones, ronda final 5.6 y 5.7 y la Estación sin nombre como 5.8), elegir copias de boletos repetibles, demostración del boleto nuevo, resumen al cerrar cada zona, glosario, tutorial y los 57 tests en verde. Lo hecho y lo pendiente está en `ESTADO.md`.

**Cómo se juega hoy.** Una sola mecánica (GDD, sección 13): soltar boletos sobre la vía. El tren salta al instante, sacar un boleto deshace el salto y la cuenta se escribe sola. Hay zonas 0 a 5 y cada una suma un boleto nuevo; las zonas cierran con un "Sin vía" (la misma cuenta, sin la vía). El menú de pausa (botón Menú o Esc) está en todo el juego.

**Dónde está cada cosa.**
- `GDD_Linea0.md`: diseño y contenido. La sección 13 manda sobre las anteriores.
- `ESTADO.md`: lista de lo hecho y lo pendiente de la rama `votacion-sin-via`.
- `AVANCE.md`: qué trae cada build, qué quedó pendiente y las decisiones que se tomaron.
- `Unity/`: el proyecto, en Unity 6000.5.3f1. La escena es `Assets/Scenes/Main.unity` (si no está: `Tools > Línea 0 > Generar escena`); la vía, el tren y la interfaz se arman por código al iniciar.
- `Unity/Assets/Resources/niveles.json` y `guias.json`: los puzzles y los textos de la guía, editables sin tocar código.
- `Imprimibles/`: la hoja de cuadrilla. `Presentacion/`: cómo abrir el juego y el guion para presentarlo. `docs/`: el programa de matemática, las maquetas y las capturas.
- Las builds no van en git (`.gitignore`), salvo la de la versión presentada. Las anteriores están en los releases del repo.

**Cómo probar.** Tests en `Window > General > Test Runner > EditMode`, o por consola (sección Unity, más abajo). Build con `Tools > Línea 0 > Build Windows`. Sobre la build, `Linea0.exe -auto` juega todo solo; también existen `-auto -fallar`, `-auto -solo`, `-auto -demo` y `-capturas <carpeta>`. Jugando, F9 salta el puzzle y Shift+F9 muestra un panel con los datos del puzzle (`Juego/Depuracion.cs`).

**Lo que quedó pendiente** (detalle en `AVANCE.md`):
- La prueba a mano con mouse se hizo el 8 de diciembre (zonas 0 a 2, pausa, Opciones y Elegir zona) y no hubo errores. Las zonas 3 a 5 solo se probaron con `-auto`.
- La votación nueva del "Sin vía" está en la rama `votacion-sin-via`, esperando revisión.
- El juego no tiene sonido: kenney.nl bloqueó la descarga automática.
- Opciones y Elegir zona no tienen prueba automática.

**Reglas que siguen.**
- Nada generado con IA: primitivas de Unity o bibliotecas gratis (Kenney, OpenGameArt CC0, Google Fonts), cada asset anotado en `CREDITOS.md`.
- Sin menciones a IA en el código, los comentarios, los textos del juego ni los mensajes de commit.
- La lógica usa `Racional`, nunca float. En pantalla: español de Chile, coma decimal y signo menos real `−`.
- Ningún texto en pantalla pasa de 12 palabras (hay un test que lo revisa).
- `MENSAJES_CHAT.md` fue el canal entre el chat de KIRO y su Claude Code durante la entrega. No hace falta seguir usándolo.

## Fase 3 (27 de noviembre): una sola mecánica (historial de la entrega)
**Lee esta sección primero, después la sección 13 del GDD y mira `docs/una_mecanica.png`.** Las fases 1 y 2 ya se entregaron (último release bueno: build-F4_Revision-0913). Las reglas 1 a 8 siguen valiendo. Se presenta mañana: trabaja de corrido sin preguntar.

### Ronda 4 (27 de noviembre, 09:15) · solo build, sin cambios de código
El diseñador reescribió los textos de pantalla en `niveles.json` y `guias.json`: pedidos más claros, todos dentro del mundo del metro. **No toques esos textos.** También se quitó `estiloEstacion` del 2.2 (la vía ya no muestra °C).
- `git pull`, tests (incluido el de 12 palabras), una corrida `-auto`, build y zip `Linea0_R_UnaMecanica_HHMM.zip` en el Escritorio. Máximo 10 minutos.
- Si un test falla por un texto, acórtalo lo mínimo, sin cambiar lo que dice, y anótalo en `AVANCE.md`.
- No borres el zip de las 08:16: es el respaldo.

### Ronda 3 (27 de noviembre, 08:05) · solo esto, rápido
La build de las 07:56 es la buena: **no la borres**. Agrega una sola cosa: **un menú de pausa**.
- El botón "Menú" de arriba a la izquierda aparece en **todas** las pantallas de juego, no solo en 0.1 y 0.2. La tecla Esc hace lo mismo.
- Abre un panel encima del juego con 3 botones grandes: **Seguir** (cierra el panel), **Reiniciar este viaje** (vuelve a cargar el puzzle actual desde el inicio) y **Menú principal** (vuelve al menú, desde donde se llega a Elegir zona y al Modo demo).
- Mientras el panel está abierto, no responde nada de lo que está detrás.
- Tienes **20 minutos** desde que empiezas. Commit, tests, una corrida `-auto`, build y zip `Linea0_R_UnaMecanica_HHMM.zip` en el Escritorio. Si a los 15 minutos no funciona, revierte y no hagas build: la de las 07:56 sigue siendo la buena.

### Ronda extra (27 de noviembre, 07:30) · va antes que el plan de 2 horas
La build de las 06:59 ya está en el Escritorio y es la de respaldo: **no la borres ni la sobrescribas**. Ahora toca dejar el juego lo mejor posible para la presentación de las 8:30. Sigue este orden, con un commit por punto. Si un cambio rompe algo, revierte ese commit y sigue con el siguiente.
1. **Mirar la pantalla (máximo 20 min).** Corre `-auto -capturas` a 1920×1080 y a 1366×768, y abre cada captura. Arregla en el origen (anclas, pivotes, tamaños) todo lo que se vea mal en las piezas nuevas: la mano de boletos, la fila "En la vía", el contador, los mensajes "Te faltan" y "Te pasaste por", la tarjeta y la colección de boletos, y la pantalla de curso o solo. Busca texto cortado o encimado, boletos fuera de lugar y números descentrados. Anota en `AVANCE.md`, en una línea cada uno, qué arreglaste.
   - **Apenas tengas las capturas,** sube 6 de 1366×768 a `docs/capturas/fase3/` con `git push`, antes de arreglar nada: 0.1 al empezar, 0.1 con un boleto en la vía, 2.4, 3.1 después del choque, 4.2 a medio camino y la pantalla de curso o solo. Las va a revisar el diseñador.
   - **A las 07:50,** haz `git pull` y lee `MENSAJES_CHAT.md`: ahí van sus notas sobre esas capturas. Aplica las que alcances antes del corte.
2. **Pistas 1 y 3 (GDD 13.4, punto 3):** la flecha en la vía con "faltan ¾" y la mano de la guía arrastrando el boleto que falta.
3. **Textos:** ningún texto en pantalla pasa de 12 palabras. Acorta los que se pasen sin cambiar su sentido. Agrega el test que lo revisa.
4. **Si queda tiempo:** la Estación sin nombre jugable (GDD 13.4, punto 5). Si a las 07:50 todavía no funciona, déjala fuera y quédate con el Compás.

**Corte a las 08:00, haya lo que haya:** tests, una corrida `-auto`, build y zip **con un nombre nuevo** (`Linea0_R_UnaMecanica_HHMM.zip`), copiado al Escritorio antes de las 08:10. En `AVANCE.md`, en 3 líneas: qué cambió respecto de la de las 06:59.

### Plan de 2 horas (27 de noviembre, 06:15) · manda sobre los hitos R1–R3 de abajo
La clase es a las 8:30. Sigue este orden. Lo que no esté listo a la hora de corte se deja fuera. El resto de esta sección y el GDD 13 son la referencia de cada punto.

**Paso 1 · 06:15 a 07:10 (obligatorio):**
- Hacer la mecánica en `PuzzleBoletos`:
  - Soltar arrastrando o tocando, con salto inmediato.
  - Sacar un boleto deshace su salto.
  - `copias` por boleto.
  - Fila "En la vía" agrupada.
  - Contador en vivo.
  - Mensajes "Te faltan" y "Te pasaste por".
  - Al llegar: Nombra y Seguir.
  - Fuera del flujo: Partir, Apuesta, "¿Quién predijo bien?" y palanca.
- Cambiar los datos: `copias`, `casillas` como boletos distintos, `rutaInicial` y `solucion` con repetidos.
- Pasar a `niveles.json` las zonas 0 a 5 según GDD 13.2 (Boletos y Sin vía).
- Actualizar `guias.json` de 0.1 y 0.2 con los textos de GDD 13.3, sin el paso de Partir. **Si la guía espera un ancla que ya no existe, el juego se traba.**
- Actualizar `NivelesTests` (fuerza bruta con copias). Commit.

**Paso 2 · 07:10 a 07:35, en este orden.** Haz commit apenas funcione cada punto:
1. La primera vez, el juego abre directo en 0.1. La elección curso/solo va después de 0.2 (GDD 13.4, punto 1).
2. Tarjeta "Nuevo: +¼" al inicio de cada zona y colección de boletos arriba.
3. Boleto `viaje` (5.2). Si no alcanzas, saca el 5.2 del JSON.
4. Choque de 3.1 (GDD 13.4, punto 2). Si alcanza, también 4.1 y 4.2.
5. Pista visual: solo hacer brillar el boleto que falta de la solución.
6. Llegada limpia en el puntaje.
- Para cerrar los reales, usa sin cambios el puzzle de Compás (√2) que ya existe, como "Estación sin nombre". La versión jugable de GDD 13.4 (punto 5) queda para después.

**Corte · 07:35, haya lo que haya:**
- Una corrida `-auto` para confirmar que nada se cuelga. Si un puzzle se cuelga, sácalo del JSON y sigue.
- Tests y build `R_UnaMecanica`.
- Zip, release `build-R_UnaMecanica-HHMM` y copia al Escritorio **antes de las 07:55**.
- En `AVANCE.md`, en 5 líneas: qué entró y qué no.

**Red de seguridad:** si a las 07:20 el paso 1 no funciona, vuelve a `hito-F4` en una rama aparte y deja en el Escritorio la build F4_Revision que ya existe. El grupo nunca se queda sin build para presentar.

Ahorro de uso: Sonnet, sin subagentes, sin capturas, una sola build.

**Por qué:** el feedback fue que el juego no se entiende y que los puzzles no tienen relación entre sí. Desde ahora todo el juego es **una sola acción: soltar boletos sobre la vía**. El tren salta al instante, sacar un boleto deshace el salto y la cuenta se escribe sola. Cada zona agrega un boleto nuevo.

**Excepción a la regla 5:** el contenido nuevo es el de GDD 13.2 (ya verificado: cada puzzle tiene una sola solución). Cópialo tal cual a `niveles.json`. Lo demás del JSON viejo sale del flujo.

**Datos (cambios mínimos, compatibles con lo que hay)**
- `Boleto.copias` (int, por defecto 1): cuántas veces se puede soltar ("rep ≤ n" del GDD).
- `Boleto.operacion = "viaje"` con `pasos` (string[]) y `repeticiones`: `4 viajes de (2 + 3)` hace `+2, +3` cuatro veces.
- Etiquetas: expreso → `3 saltos de 4`, con paréntesis si el valor es negativo (`4 saltos de (−½)`); viaje → `4 viajes de (2 + 3)`.
- `Puzzle.casillas` = máximo de boletos **distintos** en la vía ("máx k"). Sin "máx", usa el número de boletos distintos de la mano.
- `Puzzle.rutaInicial` (Boleto[]): boletos que ya están en la vía al empezar (2.4).
- `Puzzle.solucion`: índices de la mano, se pueden repetir (`[0,0,0]` = tres copias del boleto 0). En 2.4 indexa mano + rutaInicial, en ese orden.
- `Zona.boletoNuevo` y `Zona.boletoNuevoTexto` para la tarjeta de inicio de zona y la colección.
- Zonas: 0 a 5 según GDD 13.2. Todos los puzzles son esenciales; la regla 6.14 queda sin efecto.

**Mecánica (en `PuzzleBoletos`, sin clases nuevas salvo que sea necesario)**
- Soltar: arrastrar un boleto de la mano a la vía con `IBeginDragHandler`/`IDragHandler`/`IEndDragHandler` de uGUI, o tocarlo. El tren salta en el acto con el arco que ya existe.
- Sacar: arrastrar o tocar un boleto de "En la vía" lo devuelve a la mano y el tren retrocede ese salto.
- "En la vía" agrupa por boleto, en el orden en que se usaron: `+¼ ×3`.
- Contador en vivo bajo la fila: `0 + 3 × ¼ = ¾`. Usa `Racional`, coma decimal y `−` real.
- Si la posición no es la meta: "Te faltan ¼" o "Te pasaste por ¼", según el sentido de inicio → meta. No es falla y no hay reinicio.
- Llegar exacto: estación iluminada, baja el pasajero, frase "Nombra" y botón Seguir.
- Se quitan del flujo Partir, la Apuesta del andén, "¿Quién predijo bien?" y la palanca Restar.
- El rebote de 2.1 (muro y túnel, `Choque()`) se mantiene.
- Si el tren sale del rango visible, la vía se alarga y la cámara lo sigue. Nunca un error.
- Tarjeta "Boleto nuevo" al inicio de cada zona (boleto grande y una línea). Arriba queda la colección de boletos ganados.
- Sin vía se mantiene igual.
- Puntaje: llegada limpia (GDD 13.4, punto 4).

**Hitos fase 3** (cada uno: compila, tests, commit, tag `hito-Rx`, `AVANCE.md`, `git pull` y lectura de `MENSAJES_CHAT.md`):
- **R1 · Mecánica nueva:** todo lo de arriba funcionando con 0.1, 1.1, 2.4, 3.1 y 5.2 cargados. Sin build.
- **R2 · Contenido completo:** `niveles.json` con todo GDD 13.2; el menú lista las zonas 0 a 5. `NivelesTests` actualizado: fuerza bruta con copias y límite de distintos, y la solución tiene que ser única como multiconjunto. `guias.json` según GDD 13.3. Ajusta los textos de "?" y "Para el profe" a la mecánica nueva (una línea cada uno). **Todo GDD 13.4:** el juego abre directo en 0.1, la elección curso/solo va después de 0.2, el choque de 3.1, 4.1 y 4.2 (campo `manoChoque`), pistas visuales, llegada limpia, la Estación sin nombre jugable (meta `√2`; reutiliza el zoom de la Lupa) y el test de 12 palabras. `-auto` y `-auto -fallar` (se pasa y saca) resuelven todo. Modo demo: Zona 2 nueva. Build `R2_UnaMecanica` + zip + release + copia al Escritorio. **Es la build para presentar.**
- **R3 · Si queda uso:** pulido de lo que se vea mal, una sola corrida `-auto -capturas` a 1920×1080 (máximo 15 capturas a `docs/capturas/fase3/`). Build `R3_Final`.

Prioridad: R1 y R2 sí o sí. R3 solo si sobra.

**Ahorro de uso (importante: el grupo necesita uso para otras entregas)**
- Trabaja con Sonnet. No abras subagentes.
- Lee con `grep` y por rangos; no leas archivos enteros que no vas a tocar.
- Builds solo en R2 y R3. Tests al cerrar cada hito, no después de cada cambio.
- Nada de refactors, limpiezas ni mejoras fuera de esta lista. El código viejo de los otros tipos de puzzle se queda donde está.
- Mensajes cortos en `AVANCE.md`. Si la sesión se alarga, usa `/compact`.
- Si te acercas al límite de uso: cierra lo que tengas con `main` funcionando, haz la build R2 con lo que haya y detente.

## Fase 2 (13 de noviembre): que el juego se entienda solo
Ya entregada (release build-F4_Revision-0913). La fase 1 ("presentar mañana", trabajo nocturno, hitos M0–M5) ya se entregó: release build-0801. Las reglas 1 a 8 de abajo siguen valiendo.

**Objetivo:** GDD sección 12. Un profe o un alumno con solo el `.exe` entiende en menos de 5 minutos de qué se trata y cómo se resuelve cada desafío, sin que nadie le explique. Referencia visual del paso guiado: `docs/mockup_guia.png`.

**Excepción a la regla 5:** se agrega el puzzle 0.2 de GDD 12.4 (cálculo ya verificado). Nada más nuevo en contenido matemático.

**Piezas nuevas**
- `Sala/Guia.cs`: foco (oscurece todo menos el objetivo), marco ámbar que late, mano de primitivas (toque o arrastre), globo con una línea, "Paso n de m", botón Seguir solo en pasos sin acción, "Ya sé jugar" y bloqueo de todo lo que no sea el objetivo. API en corrutina, por ejemplo `Paso(ancla, texto, hecho, gesto, conSeguir)`. Memoria con `PlayerPrefs` (`Visto(clave)`, `Marcar(clave)`), que respeta Opciones.
- `Vista/Anclas.cs`: registro de objetivos por nombre (`destino`, `boleto:0`, `ruta`, `partir`, `pista`, `ayuda`, `topera`, `palanca`, `dial:partes:+`, `dial:avanza:+`, `frenar`, `lupa`, `tramo:0`, `marca:7`, `compas:punta`, `rueda`, `tarjeta:0`, `vagon:×`, `alternativas`, `pasajero:0`…). Los objetos de la vía se convierten a rectángulo de pantalla.
- `Resources/guias.json`: todos los pasos y textos de GDD 12.4 a 12.7, editables sin tocar código.
- `Sesion.modo`: `Curso` o `Solo` (GDD 12.3). "Sin cuadrillas" sale de Opciones.
- Prueba automática: `-auto` completa las guías haciendo las acciones; nuevo `-auto -solo`; con `-capturas` guarda una captura por paso de guía (`guia_<puzzle>_<paso>.png`).

**Hitos fase 2** (cada uno: compila, tests, commit, tag, build, zip portátil, release `build-<hito>-HHMM`, copia al Escritorio, `AVANCE.md`, `git pull` y lectura de `MENSAJES_CHAT.md`):
- **F0 · Arreglos visuales (máximo 45 min, primero):** KIRO vio íconos corridos o mal centrados. Corre `-auto -capturas` a 1366×768 y 1920×1080 y mira cada captura. Revisa, como mínimo:
  - formas de cuadrilla y alternativa (▲ ● ■ ◆) centradas dentro de su píldora o botón;
  - números centrados en las píldoras de estación, en los boletos y en los botones (horizontal y vertical);
  - íconos y textos de la barra superior alineados en una misma línea;
  - flechas de los boletos, palanca y marcas de la vía en su lugar;
  - nada encimado ni cortado en los bordes.
  Anota cada defecto en `AVANCE.md` con su captura de antes y corrígelo en el origen (pivotes, anclas, `sizeDelta`, alineación del `Text`), sin parches de posición a mano. Sube a `docs/capturas/antes_despues/` un par de capturas por arreglo. Build `F0_Visual`.
- **F1 · Guía + Zona 0 + dos caminos:** sistema de guía, 0.1 con sus 5 pasos, 0.2 nuevo, menú con "Jugar con el curso" / "Jugar solo" y modo Solo funcionando de punta a punta (controles respondidos por el jugador, Apuesta de 3 s, sin cuadrillas). Build `F1_Guia`.
- **F2 · Herramientas:** guía de primera vez de cada herramienta (GDD 12.6) y avisos por evento (GDD 12.5). Build `F2_Herramientas`.
- **F3 · Ayudas:** botón "?" (GDD 12.7), pantalla "Para el profe" (GDD 12.8) con `Imprimibles/Linea0_Hoja_de_cuadrilla.pdf` copiado a `StreamingAssets` y abierto con `Application.OpenURL`, créditos del grupo en el menú, y en Opciones "Guías: Sí/No" y "Volver a mostrar las guías". Build `F3_Ayudas`.
- **F4 · Revisión:** correr `-auto`, `-auto -solo`, `-auto -fallar` y `-auto -demo` con capturas, sin excepciones, a 1366×768 y 1920×1080. Subir a `docs/capturas/` las capturas de cada paso de guía y una de cada pantalla nueva (máximo 40). Release final.

Si no alcanza el tiempo, el orden de prioridad es F0, F1, F2, F3, F4. Todo lo nuevo de F1 a F3 se centra con anclas y pivotes, igual que lo arreglado en F0.

## Contexto (fase 1)
- KIRO (estudiante de Diseño de Videojuegos, UGM) necesita un **prototipo funcional para presentar mañana**. No es el producto final: el gameloop tiene que funcionar de inicio a fin y verse presentable.
- Es un serious game de **bajo presupuesto**: primitivas, código simple, nada fuera del GDD.
- Se juega con **un solo PC y proyector**, con el curso en 4 cuadrillas por turnos (GDD sección 4). Eso es parte central del diseño, no un extra.
- KIRO se va a dormir apenas termine M0. **Trabaja de corrido toda la noche** sin esperar aprobación entre hitos.
- Referencias: `docs/Programa_Matematica_1M.pdf` (Unidad 1, pp. 59 y 66–75) y `docs/mockup_zona2.png` (estilo visual de una pantalla de puzzle).

## Reglas de trabajo nocturno
1. No hagas preguntas. Si algo bloquea, anótalo en `AVANCE.md` (sección "Bloqueos"), toma la decisión más simple que respete el GDD y sigue.
2. No modifiques nada fuera de esta carpeta. No instales programas. Paquetes de Unity Package Manager sí.
3. Al cerrar cada hito: compila sin errores, corre los tests, commit, tag `hito-Mx`, build de Windows y actualiza `AVANCE.md`.
4. Nunca dejes `main` roto. Lo que no alcance a quedar bien aparece como "Próximamente" en el menú, nunca como un error.
5. El contenido matemático del GDD (metas, boletos, soluciones, alternativas correctas) **ya está verificado**. Cópialo tal cual al JSON. No inventes puzzles.
6. Texto en pantalla en español de Chile, decimales con coma (`0,35`), signo menos real `−` en pantalla.
7. **Nada de assets generativos.** No uses imágenes, sonidos, música, voces ni fuentes generados con IA, ni herramientas que los generen. El arte se dibuja con primitivas de Unity (sprites de cuadrado y círculo, LineRenderer, formas de UI). Todo lo que no sea primitiva se descarga de bibliotecas gratis con licencia libre (CC0 de preferencia): Kenney (kenney.nl), OpenGameArt (filtrar CC0), Google Fonts. Cada asset descargado se anota en `CREDITOS.md` con nombre, autor, URL y licencia.
8. No dejes menciones a IA en el código, los comentarios, los textos del juego, los `LEEME.txt` ni los mensajes de commit.

## Unity
- Busca el editor en `C:\Program Files\Unity\Hub\Editor\*\Editor\Unity.exe` y usa la versión más nueva instalada. No preguntes la ruta.
- Proyecto Unity en la subcarpeta `Unity/` (la raíz queda para docs, builds y git). Créalo por línea de comandos con `-createProject` si no existe.
- Plantilla 2D (Built-in Render Pipeline). Paquetes: TextMeshPro (uGUI) y Unity Test Framework.
- Input: solo mouse a través de uGUI (EventSystem + botones). Espacio para saltar la Apuesta del andén, con el Input System si viene en la plantilla o con el manejador viejo si no.
- Resolución de referencia 1920×1080, `CanvasScaler` en Scale With Screen Size. Pantalla completa por defecto, con opción en ventana.
- Build por línea de comandos:
  `Unity.exe -batchmode -quit -projectPath Unity -executeMethod BuildScript.BuildWindows -logFile build.log`
  `BuildScript` recibe el nombre del hito y deja el `.exe` en `Builds/<hito>/Linea0.exe`. También en el menú `Tools/Línea 0/Build Windows`.
- Tests por línea de comandos:
  `Unity.exe -batchmode -projectPath Unity -runTests -testPlatform EditMode -testResults tests.xml -logFile tests.log`

## Arquitectura (mínima)
```
Unity/Assets/
  Scripts/
    Matematica/   Racional.cs, Posicion.cs, Expresion.cs     (lógica pura, sin MonoBehaviour)
    Datos/        DatosNiveles.cs ([Serializable] para JsonUtility), CargadorNiveles.cs
    Juego/        GameManager.cs (máquina de estados), Sesion.cs (cuadrillas, puntos, controles, reporte)
    Vista/        Via.cs, Tren.cs, CamaraVia.cs, Paleta.cs, UIFactory.cs
    Puzzles/      PuzzleBase.cs + un script por tipo
    Sala/         ApuestaAnden.cs, QuienPredijo.cs, Marcador.cs, ControlCurso.cs, CambioMaquinista.cs
  Editor/         BuildScript.cs, GeneradorEscena.cs
  Resources/      niveles.json, Fuentes/
  Tests/EditMode/ RacionalTests.cs, ExpresionTests.cs, NivelesTests.cs
```
- **Una sola escena** `Main.unity` con un objeto `Bootstrap`. Vía, tren y UI se construyen por código al iniciar. `GeneradorEscena` (menú `Tools/Línea 0/Generar escena`, también en batch) crea la escena y la agrega a Build Settings. No edites YAML de escenas a mano.
- **`Racional`**: struct inmutable con `long num, den`, siempre reducido y `den > 0`. Operadores `+ − × ÷`, comparación, `Parse` para `"3"`, `"-2"`, `"3/4"`, `"0,35"`, `"1,5"`, y `ToFraccion()` / `ToDecimal(maxCifras)` con coma. **Nunca uses float para la lógica.**
- **`Posicion`**: un `Racional` o un irracional marcado (`Raiz2`, `Pi`) con su `double` solo para dibujar.
- **`Expresion`**: parsea y evalúa las expresiones de la Zona 6 y de los "Sin vía" (`2 + 3 × 4`, `(−2) · 3 + 10 : 2`) con jerarquía y paréntesis, y también paso a paso en el orden que elija el jugador (para mostrar el "choque de horarios").
- **Tipos de puzzle** (enum en JSON): `Contar`, `Boletos`, `Repartir`, `Divisor`, `Lupa`, `ContarSaltos`, `SinVia`, `Compas`, `Rueda`, `Clasificar`, `Jerarquia`, `Serpiente`.
- Cada puzzle en JSON: `id`, `zona`, `tipo`, `esencial` (bool; false = refuerzo), `inicio`, `meta`, `mano`, `casillas`, `rangoVia`, `frasePedido`, `fraseNombre`, `cuentaEscrita`, `pistas[3]`, `alternativas[4]` + `correcta` cuando aplica, y campos propios del tipo (`dialFijo` en 3.3, `guion` en 2.1, 4.5 y 5.1, `salto` y `tramo` en ContarSaltos, `expresion` en SinVia/Jerarquia).
- **Boleto**: `operacion` (`suma`, `resta`, `mult`, `div`, `expreso`, `espejo`) + `valor` (string Racional) + `repeticiones` para el expreso.
- **GameManager**, estados: `Menu → Cuadrillas → ControlEntrada → AnuncioZona → Puzzle → (Apuesta → Viaje → Resultado → QuienPredijo) → … → SinVia → CambioMaquinista → … → ControlSalida → Final`.
- **Sesion**: cuadrilla de turno (rota A→B→C→D en cada puzzle), puntaje según la tabla 4.2 del GDD, nivel de acierto de cada pregunta de control (entrada y salida, 4 niveles), intentos y pistas por puzzle, tiempo. Decide los refuerzos con la regla 6.14 del GDD.

## Tests obligatorios (EditMode)
- `RacionalTests`: aritmética, reducción, signos, parse con coma, `1/2 == 2/4`, `2 − (−3) == 5`, `ToDecimal(1/3)` = `"0,333…"`.
- `ExpresionTests`: las 6 expresiones de la Zona 6, los "Sin vía" y la pregunta 6 del control dan lo que dice el GDD; el orden equivocado de 6.1 da 20.
- `NivelesTests`: carga `niveles.json` y comprueba, para cada puzzle:
  - Boletos: la solución del GDD llega exacto a la meta y, probando con fuerza bruta todas las secuencias posibles de la mano, **todas las que llegan usan los mismos boletos** (no hay soluciones accidentales).
  - Jerarquia, Serpiente, SinVia y ContarSaltos: la alternativa marcada como correcta coincide con el cálculo.
  - Divisor y Lupa: la meta es alcanzable con los controles del puzzle.
  - Controles de entrada/salida: la correcta es la del GDD (9.4).

## Hitos (en este orden)
La prioridad es **el loop completo de punta a punta lo antes posible**, con las cuadrillas funcionando, y después rellenar.

- **M0 · Base** (KIRO está despierto mirando): crea `Unity/`, `.gitignore` de Unity (incluye `Builds/` salvo los `LEEME.txt`), `Racional`, `Expresion`, sus tests, `niveles.json` con **todo** el contenido del GDD, `NivelesTests`, `BuildScript`, `GeneradorEscena`. Corre una compilación en batch y los tests. Primer commit. **Hazlo primero y rápido**: así KIRO aprueba los permisos de Unity y git antes de dormirse.
- **M1 · Núcleo + sala**: vía, tren, cámara, boletos, ruta, Partir, Apuesta del andén, acierto/falla con silueta y cuenta de lo que pasó, cuenta escrita, pistas, Contar y Repartir, **cuadrillas, marcador, "¿Quién predijo bien?"**, Cambio de maquinista, menú. Zona 0 y Zona 1 completas. Build `M1_Nucleo`.
- **M2 · Loop completo**: Control de entrada y de salida, el **primer puzzle esencial de cada zona** (2.1, 3.1, 4.1, 5.1, 6.1) más el **Sin vía** de cada zona, y la pantalla Final con plano, ganadora, reporte y preguntas de cierre. Con esto se juega de inicio a fin. Elegir zona en el menú. Build `M2_LoopCompleto`. **Es la build mínima presentable.**
- **M3 · Contenido esencial**: todos los puzzles **[E]** de las zonas 2 a 6 (topera y túnel, palanca inversora, espejo, divisor, contar saltos, lupa con 3 zooms, compás, rueda, clasificar, jerarquía, serpiente). Build `M3_Esencial`.
- **M4 · Pulido para presentar**: animaciones con easing (tren acelera y frena, ruedas giran, arcos de salto), modo proyector, opciones, botón Saltar del profe, sonidos de Kenney CC0 ("Interface Sounds" e "Impact Sounds"; si no hay red, el juego queda sin sonido y lo anotas en AVANCE.md), fuente Atkinson Hyperlegible desde Google Fonts (si no se puede, la de TextMeshPro), `CREDITOS.md` al día. Revisa que ningún texto pase de una línea y que todo se lea en 1080p desde lejos. Build `M4_Presentable`.
- **M5 · Refuerzos y ritmo adaptativo**: puzzles **[R]** y la regla 6.14 del GDD. Un archivo `Imprimibles/Hoja_Cuadrilla.html` (A4, para imprimir) con 30 casillas "Predicción ___" y una franja de recta numérica en blanco. Build `M5_Completo`.

Si no alcanza el tiempo: M2 tiene que existir sí o sí. Después M4 sobre lo que haya, y recién ahí M3 y M5.

## Builds
- `Builds/<hito>/Linea0.exe` + `LEEME.txt` de 5–10 líneas: qué incluye, cómo se juega, qué falta, cuánto dura.
- Cada build arranca en el menú y es presentable. Lo que no está hecho aparece como "Próximamente".
- **Portátil:** se va a jugar en un PC ajeno conectado a un proyector, desde un pendrive. Comprime la carpeta completa de cada build en `Builds/<hito>.zip` (el `.exe` solo no funciona sin `Linea0_Data` y las DLL). No debe necesitar internet, instalación ni permisos de administrador.
- **Cualquier proyector:** la UI se adapta a 1366×768, 1280×720, 1920×1080 y 16:10 sin cortar nada. Alt+Enter alterna pantalla completa y ventana.
- **Opción "Sin cuadrillas"** (desde M2): oculta marcador, turnos y "¿Quién predijo bien?" y deja el juego para una persona. Todo lo demás funciona igual. Sirve de respaldo si en la presentación no hay público para armar cuadrillas.
- **Modo demo** (botón en el menú, desde M4): 4 cuadrillas ya creadas con puntos de ejemplo, salta el control de entrada (con datos de ejemplo), juega la Zona 2 completa y termina en el reporte final con datos de ejemplo. Dura ~5 minutos y sirve para presentar el prototipo.

## AVANCE.md (mantenlo al día)
1. Tabla de builds: hito · qué se ve al jugarla · duración aproximada · ¿sirve para presentar?
2. Cómo abrir el proyecto en Unity y cómo jugar.
3. Qué quedó pendiente.
4. Bloqueos y decisiones que tomaste sin preguntar.
5. Al final, una sección **"Para presentar mañana"**: qué `.zip` copiar al pendrive; cómo usar el Modo demo; qué mostrar si hay 5 minutos (cuadrillas + Zona 2 desde el choque con la topera hasta el Sin vía, y el reporte final); las 4 hipótesis del prototipo (GDD 9.2) en una línea cada una.
