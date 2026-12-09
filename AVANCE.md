# AVANCE — Línea 0

## 9 de diciembre · aprendizaje
- Ronda final sin multiplicar ni dividir fracciones (se sacaron `1/2 × 2/3` y `3/4 : 1/2`). Zona 5 renumerada: 5.1 a 5.8, con un 5.3 nuevo de expresos de fracciones (`4 saltos de 1/2`). En el 5.1 el expreso pasó al final de la mano.
- `Puzzle.demo`: antes de pedir, el tren prueba el boleto nuevo (1.1, 2.1, 3.1, 4.1 y 5.1). Un test comprueba que la demo no llegue a la meta.
- "Te pasaste por N: saca un boleto." y la primera vez que se pasa se enciende sola la flecha de la pista 1, sin sumar a las pistas.
- Resumen al cerrar cada zona (`Zona.animo`, `Zona.resumen`, `Zona.resumenEjemplo`): el ánimo va arriba, en el color de la zona; después "Lo que aprendiste", la regla y el ejemplo. Los textos entran al test de 12 palabras.
- Zonas 0 y 1 sin reloj ni colección de boletos arriba.
- Glosario en el "?" (`glosario` en `guias.json`) y tutorial "Antes de empezar" por modo (`tutorial` en `guias.json`, láminas reutilizadas de `ComoJugar.cs`). "Para el profe" tiene "Ver tutorial".
- Pauta `Presentacion/PRUEBA_CON_ESTUDIANTES.md` y `ESTADO.md` con lo hecho y lo pendiente.
- Probado: 57 tests y los 4 modos `-auto` a 1366×768 sin excepciones. Se revisaron las capturas de la demo, el resumen, el glosario, el 5.3 nuevo, la zona 0 y los tutoriales.
- Pendiente: nada de esto se probó a mano con mouse ni con estudiantes; falta el silbato de la llegada limpia y devolver el contexto real a 2.2 y 2.3 (ver `ESTADO.md`).

## 9 de diciembre · sonido
- 6 sonidos de Kenney "Interface Sounds" (CC0) en `Resources/Sonidos`, con su licencia y anotados en `CREDITOS.md`.
- `Vista/Sonido.cs`: clic en todos los botones, soltar y sacar boletos, llegar a la estación, error (pasarse, chocar con el muro, falla) y boleto nuevo. Nada depende de oírlos.
- Música de fondo: "Happy Clappy Loop" de OwlishMedia (CC0, OpenGameArt) en `Resources/Musica`, en loop. Baja a la mitad mientras hay una guía o la pausa, con cambios suaves.
- Opciones tiene dos barras de volumen (`Vista/BarraVolumen.cs`): "Música" (parte en 50 %, con techo para que nunca tape los efectos) y "Efectos" (parte en 100 %). 0 % apaga. Quedan guardadas en el PC.
- Probado: 56 tests y `-auto -fallar` sin excepciones.

## 8 de diciembre · prueba con mouse y votación del Sin vía (rama `votacion-sin-via`)
- **Prueba a mano con mouse** sobre la build 0922 (ventana 1366×768): arrastrar y tocar boletos, sacarlos, Esc y botón Menú, muro y túnel de 2.1, sacar el −3 en 2.4, Opciones y Elegir zona. Todo responde y no hubo errores.
- **Votación nueva del Sin vía** (GDD 13.4, punto 7), solo en el modo curso:
  - Se ven la cuenta y las 4 alternativas. Un cartel pide que todas las cuadrillas voten con 1 a 4 dedos; el maquinista toca Comprobar (o Espacio).
  - Se levanta el letrero, el tren comprueba y se destaca la alternativa correcta.
  - El maquinista marca quién votó por la correcta, también la de turno: +1 cada una. Aviso nuevo `votacion` en `guias.json`.
  - No hay segundo intento: la respuesta ya se vio. En el modo solo sigue igual (elegir y reintentar).
  - Reporte: "Votos correctos en la vía tapada (de 4)". El "1er intento" de un Sin vía cuenta si acertó al menos la mitad de las cuadrillas.
- Probado: 56 tests (el de avisos ahora espera 8) y `-auto`, `-auto -fallar`, `-auto -demo` y `-auto -solo` a 1366×768, sin excepciones.
- **2.4 con decisión:** la vía parte con `+5 −3 +2` (el tren en 4) y la meta es 7. El jugador tiene que decidir qué boleto sacar; solo sacar el `−3` llega (`4 − (−3) = 7`). La guía ya no dice cuál sacar. Cambiados `niveles.json`, `guias.json`, el GDD (13.2 y 13.3) y el test `En24SeSacaElNegativo`. Probado con `-auto -fallar`.
- **Teclas de depuración** (`Juego/Depuracion.cs`): F9 salta el puzzle sin preguntar; Shift+F9 abre o cierra un panel arriba a la izquierda con estado, modo, turno, puntos, id, meta, solución, intentos y pistas. Funcionan también en la build. Probadas a mano.
- **Pendiente 5 cerrado:** la lupa y el divisor de 5.1/5.2 eran de los puzzles viejos de Compás y Rueda, que ya no se juegan (GDD 13.1). Las frases largas las cubre el test de 12 palabras.
- **Accesibilidad y jugabilidad (arreglado después de la prueba con mouse):**
  - La tarjeta de llegada muestra la cuenta real, en el orden que hizo el jugador (0.2 ya no dice `0 + 2 + 3` si hizo `0 + 3 + 2`).
  - El mensaje dice "Te faltan N hacia adelante/atrás" desde el inicio.
  - El aviso de la resta se movió arriba a la derecha y la etiqueta del arco del muro de 2.1 ya no se encima.
  - Quitadas las opciones muertas: "Apuesta del andén" (Opciones) y "Con refuerzo" (Elegir zona).
  - Elegir copias: los boletos repetibles abren la ventanita "¿Cuántas veces lo usas?" (`Vista/SelectorCopias.cs`) y se sueltan todas las copias de una vez. Si ya están en la vía no se agregan más; al sacarlos salen completos. El muro del cero deshace todo lo soltado. Guía 1.1 nueva.
  - Control de entrada sin jerga: "¿Cuánto es 5 × 3?" y "¿Qué fracción es igual a 4/8?".
  - Decimal periódico: 4.5 nuevo (estación sin nombre con 1/3 = 0,333…); el Sin vía pasa a 4.6.
  - Ronda final de Zona 5: Sin vía 5.5 a 5.8 (−1,5 + 0,75; 1/2 × 2/3; 3/4 : 1/2; −2 × (0,5 + 1/4)); la Estación sin nombre (√2) pasa a 5.9. Ahora son 33 puzzles.
  - Probado: 56 tests en verde y los 4 modos `-auto` a 1366×768 sin excepciones; capturas revisadas. El selector no sale en `-auto` (suelta directo), así que se prueba a mano.
- Sin arreglar todavía: en el Sin vía del modo solo, la cuenta regresiva tapa la ecuación.

## Ronda 4 · Linea0_R_UnaMecanica_0922.zip (la actual)
- Textos de pantalla nuevos en `niveles.json` y `guias.json`; el 2.2 ya no muestra °C. Sin cambios de código.
- Probado: 56 tests (incluido el de 12 palabras, ningún texto se acortó) y `-auto` con los 28 puzzles, sin excepciones. Sin capturas ni prueba con mouse. Respaldo: la de las 08:16.

## Ronda 3 · Linea0_R_UnaMecanica_0816.zip
- Menú de pausa en todas las pantallas de juego (botón o Esc): Seguir, Reiniciar este viaje y Menú principal.
- Probado: 56 tests y `-auto`, `-auto -pausa` y `-auto -fallar -solo` sin excepciones. Esc y el mouse no se probaron a mano. Respaldo: la de las 07:56.

## Ronda extra · Linea0_R_UnaMecanica_0756.zip (reemplaza a la de las 06:59)
- Pantalla revisada y corregida; pistas con flecha y mano; textos de hasta 12 palabras; Estación sin nombre jugable.
- Aplicadas las 6 notas de revisión de las 07:45. Probado: 56 tests y `-auto`, `-auto -fallar -solo` y `-auto -demo` sin excepciones.
- Sin probar con mouse real. Falta la votación nueva del Sin vía. Release en GitHub pendiente (`gh` sin sesión). Respaldo: la de las 06:59.

### Arreglos de pantalla
- Boletos de la mano y de la vía: ya no se corren ni se enciman.
- Boletos largos en una sola línea; el contador de copias va en la esquina inferior derecha.
- Tarjeta de la Zona 5: el texto cabe en el boleto.
- Zona 4: vías más cortas, cada salto se lee.
- Etiquetas de saltos cortos: ya no se montan.
- Muro del cero: el tren rebota y lo deja a la vista.
- Marcador: la cuadrilla de turno no se corta arriba.
- "Ya sé jugar" pasa a la esquina inferior derecha.
- El túnel "Bajo cero" se dibuja solo en la Zona 2.
- Números chicos bajo las marcas de cuartos y décimas.
- Al sacar un boleto aparece 2 segundos la resta, por ejemplo 2 − (−3) = 5.

## Build anterior: 06:59 (respaldo)
- Entró: soltar y sacar boletos, contador, zonas 0 a 5, guías, primera vez directo en 0.1, tarjeta y colección, viaje (5.2), choque en 3.1, 4.1 y 4.2, pista visual, llegada limpia y √2 con el Compás.
- Probado: 55 tests en verde; `-auto`, `-auto -fallar -solo` y `-auto -demo` terminan sin excepciones.
- Sin probar: no se revisó la pantalla a ojo ni con mouse real (sin capturas).
- No entró: Estación sin nombre jugable, test de 12 palabras, pistas 1 y 3 (flecha y mano), votación nueva del Sin vía.
- Release en GitHub pendiente: `gh` no tiene sesión en este PC. La build está en el Escritorio (`Linea0_R_UnaMecanica_0659.zip`).

## Release anterior: build-F4_Revision-0913

`Escritorio\Linea0_F4_Revision_0913.zip`, también en GitHub como release [build-F4_Revision-0913](https://github.com/KIROCULTURE/linea0-serious-game/releases/tag/build-F4_Revision-0913). Trae `Juego/` (la build completa), `COMO_ABRIR.txt`, `PARA_PRESENTAR.md`, el GDD y el mockup. Se descomprime y se abre `Juego/Linea0.exe`.

Lo que trae (fase 2, hasta F3):
- Guía paso a paso con la mano de Kenney (CC0).
- Zona 0 guiada con 0.1 y 0.2.
- Menú con "Jugar con el curso" y "Jugar solo", y modo Solo.
- Guía de cada herramienta y avisos de primera vez.
- Botón "?" con "Ver cómo se hace" y pantalla "Para el profe".
- Arreglos visuales de F0.
- Todo lo de la fase 1 (build-0801).

Pasa los 54 tests y la prueba automática sin excepciones. También pasó las pruebas de F4: los 4 modos a 1366×768 y 1920×1080, sin excepciones. No tiene sonido.

Releases anteriores, por si algo falla:
- build-F3_Ayudas-0859: igual, con la mano dibujada con primitivas.
- build-0801: la fase 1 completa, sin guía.
- build-0720: la versión segura de la fase 1.

## Fase 2 · F0 Arreglos visuales (13 de noviembre)

Revisé las 100 capturas de `-auto` a 1366×768 y 1920×1080, y probé además 1280×720 y 1024×768 en ventana. Cada arreglo se hizo en el origen (pivotes, anclas, tamaño del texto). Las capturas de antes y después están en `docs/capturas/antes_despues/` (`<arreglo>_antes.png` / `_despues.png`).

| # | Defecto | Causa | Arreglo |
|---|---|---|---|
| R_UnaMecanica | Fase 3: soltar boletos en la vía, zonas 0 a 5 y √2. Reemplaza a las anteriores | ~25 min completo · ~3 min el Modo demo | **Sí (la recomendada)** |
| 1 | La forma (▲ ● ■ ◆) se montaba sobre la letra y el ◆ quedaba más arriba (marcador y alternativas) | La forma usaba como pivote su borde izquierdo, y el rombo giraba en torno a ese borde | Pivote al centro. En la píldora van la forma y la letra a la izquierda, y el número a la derecha |
| 2 | "DE TURNO" pegado al borde de la barra | Píldoras muy bajas | Píldoras más arriba y más bajas (58 px), con la etiqueta debajo y aire hasta el borde |
| 3 | Reloj y "SALIDA" cortados en ventana | La ventana podía quedar más grande que el monitor (al pasar a ventana con Alt+Enter u Opciones) | La ventana se ajusta al 80 % del monitor. SALIDA y DESTINO no se salen del borde de la vía |
| 4 | "−6 °C" partido en dos líneas y fuera de la píldora | La píldora tenía ancho fijo y el texto saltaba de línea | La píldora toma el ancho de su texto, que no salta de línea; si no cabe, se achica la letra. El anillo de DESTINO sigue a la píldora |
| 5 | Estaciones cortadas abajo | Con la ventana más grande que el monitor, la parte de abajo quedaba fuera de pantalla (mismo caso del 3) | Igual que el 3. A 1024×768, 1280×720 y 1366×768 se ve la fila completa |
| 6 | Punta de flecha chueca o despegada | Dos barras giradas según la cuerda del final del arco | Un triángulo con la punta en el final exacto del arco, girado según la tangente |
| 7 | Boletos apagados ilegibles | Se bajaba la opacidad de todo el boleto | `UI.Atenuar`: fondo gris y texto oscuro, a opacidad completa. Se usa en boletos, alternativas descartadas, vagones que todavía no pueden partir y control de salida |
| 8 | Marcas de la lupa cortadas abajo | Iban 150 px bajo la vía | Van en la fila de las estaciones, y los enteros conservan su píldora |
| 9 | "nota" encimado con SALIDA (4.3) | Etiqueta suelta bajo la píldora | El letrero dice "nota 5,0" dentro de la píldora, como pide el GDD |
| 10 | Rueda (5.2) cortada en el borde izquierdo | El margen de la vía era menor que el radio de la rueda | La vía parte en −0,6 en ese puzzle |
| 11 | Repartir: pasajeros encima de la topera y botón sobre la vía | | El andén oculta la topera y el botón queda bajo la vía |

Textos: con el skill de edición corregí tres frases de pantalla con dos puntos de más ("El destino está 12 estaciones más allá.", "1/4 = 25/100, así que necesitas dos zooms.", "Otra persona toma el mouse para la Zona 3."). Los textos del GDD no se tocaron.

## Fase 2 · F4 Revisión (13 de noviembre)

| Prueba | 1366×768 | 1920×1080 |
|---|---|---|
| `-auto` (curso) | 133 capturas, 0 excepciones, llega al reporte | 133, 0, sí |
| `-auto -solo` | 115, 0, sí | 115, 0, sí |
| `-auto -fallar` | 171, 0, sí | 171, 0, sí |
| `-auto -demo` | 28, 0, sí | 28, 0, sí |

- En `docs/capturas/fase2/` hay 35 capturas a 1920×1080:
  - un paso de guía por archivo (`guia_<puzzle>_<paso>.png`, 25 en total);
  - los avisos de control (curso y solo), "¿Quién predijo bien?", Sin vía, Serpiente y falla;
  - el menú nuevo, "Para el profe", la tarjeta del "?" y la primera lámina de "Cómo jugar".
- Release final: [build-F4_Revision-0913](https://github.com/KIROCULTURE/linea0-serious-game/releases/tag/build-F4_Revision-0913), el mismo código que pasó estas pruebas. El proyecto Unity para abrir en otro PC está en el release [proyecto-unity-0920](https://github.com/KIROCULTURE/linea0-serious-game/releases/tag/proyecto-unity-0920).
- Sin cubrir:
  - El aviso de la Pista que parpadea, porque la prueba falla solo una vez por puzzle.
  - La "prueba de los 5 minutos" con una persona real (GDD 12.9), que se hace con alguien de verdad antes de entregar.

## Fase 2 · F3 Ayudas (13 de noviembre)

- **Botón "?" (GDD 12.7)** junto a Pista. Abre una tarjeta con "Lo que hay que lograr" (la frase del pasajero y el destino) y "Cómo se usa" (el texto del GDD según el tipo de puzzle). No cuenta como pista ni quita puntos.
- **"Ver cómo se hace"** reinicia el puzzle con su guía. Aparece solo en el puzzle que estrena la herramienta (0.1, 0.2, 1.1, 1.4, 1.5, 2.1, 2.4, 2.5, 3.1, 3.7, 4.1, 5.1, 5.2, 5.3 y 6.1).
  - Decisión: en los demás puzzles la guía no calza, porque sus pasos dependen de los valores del puzzle que la estrena (por ejemplo, "Toca la 7" en 4.1). Ahí la tarjeta explica la herramienta con texto.
- **Ya estaban desde F1:**
  - Pantalla "Para el profe" (GDD 12.8), con "Abrir la hoja para imprimir", que abre `StreamingAssets/Linea0_Hoja_de_cuadrilla.pdf` con `Application.OpenURL`.
  - Créditos del grupo en el menú y en "Para el profe".
  - En Opciones, "Guías: Sí/No" (guardado en el PC) y "Volver a mostrar las guías".
- **Pruebas:** con `-auto` se abre el "?" en 2.3. Con `-auto -fallar` se prueba "Ver cómo se hace" en 1.4 (reinicia y vuelve a guiar). No hubo excepciones.

## Fase 2 · F2 Herramientas y avisos (13 de noviembre)

- **Guía de primera vez (GDD 12.6)** en 1.1, 1.4, 1.5, 2.1, 2.4, 2.5, 3.1, 3.7, 4.1, 5.1, 5.2, 5.3 y 6.1. Cada paso espera la acción real: tocar el pasajero, poner el boleto, activar la palanca, subir el dial, hacer zoom, tocar la marca, frenar, arrastrar, tocar el vagón ×.
  - En 5.1 y 5.3 la mano hace el recorrido del arrastre.
  - En 5.3 la guía corre en paralelo, porque la tarjeta se suelta fuera del hueco.
- **Avisos por evento (GDD 12.5):** primera falla, Pista que parpadea (tras 2 fallas), primer "¿Quién predijo bien?", primer control (curso o solo), primer Sin vía y Serpiente.
  - Cada aviso aparece una vez por partida.
  - Con "Guías: Sí" queda guardado en el PC.
- **Repartir:** además del botón, se puede tocar al pasajero que sigue, como dice la guía.
- **Cambios de diseño:**
  - El globo va del lado contrario a la mano, para que no se tapen.
  - En "¿Quién predijo bien?", la cuadrilla de turno ya no dice "turno" encima de su letra.
- **Pruebas:**
  - La prueba automática hace la acción de cada paso y guarda `guia_<puzzle>_<paso>.png` y `aviso_<evento>.png`.
  - Con `-fallar` se ven los avisos de falla y de pista.
  - Una guía completa no se repite en la misma partida, ni siquiera en las pruebas.

## Fase 2 · F1 Guía, Zona 0 y dos caminos (13 de noviembre)

- **Guía (`Sala/Guia.cs`):** todos sus pasos esperan la acción real del jugador. Cada paso tiene:
  - foco que oscurece todo menos el objetivo y marco ámbar que late;
  - mano dibujada con primitivas: llega desde arriba si el objetivo está abajo y desde abajo si está arriba;
  - globo de una línea con "PASO n DE m", y Seguir solo en los pasos sin acción;
  - "Ya sé jugar" y bloqueo del resto de la pantalla.
- **Textos y anclas:**
  - Los textos están en `Resources/guias.json`, que ya trae también las guías y avisos de F2.
  - Los objetivos se registran por nombre en `Vista/Anclas.cs` (`destino`, `boleto:0`, `ruta`, `partir`, `apuesta`, `cuenta`, `pista`…).
- **Zona 0:** 0.1 con sus 5 pasos (el paso 4 solo en modo curso) y el puzzle nuevo 0.2 (0 → 5 con `+2 +3`), con su paso de guía. El test de boletos confirma que solo `+2 +3` llega.
- **Menú:**
  - Arriba están "Jugar con el curso" y "Jugar solo".
  - Abajo, "Para el profe", "Modo demo", "Elegir zona" y "Opciones", más los créditos del grupo.
  - "Cómo jugar" se muestra solo en el camino del curso.
- **Modo Solo (`Sesion.modo`):**
  - Sin cuadrillas, marcador ni "¿Quién predijo bien?".
  - La Apuesta dura 3 s y dice "Piensa dónde va a parar".
  - El jugador responde los controles y el juego guarda si acertó (barra llena o vacía en el reporte).
  - "Sin cuadrillas" salió de Opciones. "Elegir zona" tiene un botón de modo.
- **Adelantado de F3** (era poco y el menú nuevo lo necesitaba):
  - Pantalla "Para el profe", con la hoja PDF en `StreamingAssets`.
  - Créditos en el menú.
  - En Opciones, "Guías: Sí/No" y "Volver a mostrar las guías".
- **Memoria:** `PlayerPrefs` con prefijo `linea0_guia_`. Las pruebas automáticas no guardan nada, para no esconder las guías en el PC de KIRO.
- **Pruebas:**
  - Tests: 54, todos pasan, con `GuiasTests` nuevo (textos de guía de 70 caracteres o menos y una guía por cada puzzle del GDD).
  - `-auto` (curso) y `-auto -solo` corren de punta a punta sin excepciones y guardan `guia_<puzzle>_<paso>.png`.

## 1. Builds
| Hito | Qué se ve al jugarla | Duración | ¿Sirve para presentar? |
|---|---|---|---|
| M0_Base | Menú con título y "Próximamente" (solo prueba que compila y arranca) | — | No |
| M5_Completo | Todo el GDD: las 7 zonas con esenciales y refuerzos, ritmo adaptativo (regla 6.14) y hoja imprimible | 26–34 min completo · ~5 min el Modo demo | Sí |
| M3_Esencial | Todos los esenciales del GDD, incluidas 5.2 Rueda y 5.3 Clasificar | ~30 min completo | Sí |
| M4_Presentable | Igual que M2 más pulido: el pasajero baja al llegar, margen para el tren, UI revisada en 1366×768 y 16:10 | ~30 min completo · ~5 min el Modo demo | Sí |
| M2_LoopCompleto | Juego de punta a punta: menú → cuadrillas → control de entrada → Zonas 0 a 6 (esenciales y Sin vía; refuerzos según la regla 6.14) → control de salida → final con plano, ganadora y reporte. Modo demo, Elegir zona y Opciones | ~30 min completo · ~5 min el Modo demo | **Sí** |

La build M1 no salió por separado: el núcleo (vía, tren, boletos, cuadrillas, marcador, "¿Quién predijo bien?") quedó dentro de M2, porque se pidió priorizar M2.

Cada build está en `Builds/<hito>/` y comprimida en `Builds/<hito>.zip`. Las presentables también se copiaron a `Escritorio\Linea0_<hito>.zip`.

## 2. Cómo abrir y jugar
- Abrir `Unity/` con Unity 6000.5.3f1 (Unity Hub → Add → carpeta `Unity`). La escena es `Assets/Scenes/Main.unity` (la crea `Tools/Línea 0/Generar escena`).
- Tests: Window → General → Test Runner → EditMode (52 tests en verde), o por consola (ver `CLAUDE.md`).
- Build: `Tools/Línea 0/Build Windows` o por consola con `-executeMethod BuildScript.BuildWindows -hito <nombre>`.
- Jugar: descomprimir el zip y abrir `Linea0.exe`. Solo mouse; Espacio salta las cuentas regresivas; Alt+Enter alterna ventana y pantalla completa.
- Prueba automática (para desarrollo): `Linea0.exe -auto -capturas <carpeta>` juega todo solo con las respuestas correctas y guarda capturas de cada pantalla.

## 3. Pendiente
- Sonido (ver Bloqueos).
- 5.1 Compás: la diagonal ya se arrastra (el botón "Girar compás" queda de respaldo). El divisor y la lupa de los pasos 2 y 3 se muestran como texto (7/5, 17/12; 1,4 → 1,41 → 1,414…), sin usar las herramientas.
- 5.2 Rueda: la lupa sobre π también se muestra como texto.
- 5.3 Clasificar: las tarjetas se arrastran a su línea (tocar tarjeta y luego línea también funciona). Da +2 o +1 por tarjeta a la cuadrilla de turno y no tiene Apuesta.
- Los arrastres se probaron con eventos simulados en la prueba automática, no con un mouse real.
- Algunas frases de "Nombra" del GDD pasan de 90 caracteres. El texto se achica solo para caber en el cartel, pero a veces ocupa dos líneas.
- No se probó a mano con mouse. Todo se verificó con pruebas automáticas sobre la build, todas sin excepciones:
  - `-auto`: juega todo con las respuestas correctas.
  - `-auto -fallar`: se equivoca al primer intento en cada puzzle que lo permite, pide pista y usa Saltar en 1.3 y 4.2.
  - `-auto -demo`: recorre el Modo demo real.
  - Quedan sin prueba automática las pantallas de Opciones y Elegir zona. Conviene abrirlas una vez antes de presentar.
- Corregido: el refuerzo forzado (Modo demo o "Con refuerzo" en Elegir zona) ya no queda pegado para la siguiente partida.

## 4. Bloqueos y decisiones
- Sonido: kenney.nl rechaza descargas automáticas (403), así que el juego no trae sonido. El GDD lo marca como opcional y ningún contenido depende de él.
- Input: el proyecto quedó con el manejador viejo (`activeInputHandler: 0`), así que se usa `StandaloneInputModule` e `Input.GetKeyDown(KeyCode.Space)`.
- Texto: se usa `UnityEngine.UI.Text` (uGUI) con Atkinson Hyperlegible como fuente dinámica, en vez de TextMeshPro. Las fuentes SDF de TMP habría que generarlas a mano; la fuente dinámica muestra `−`, `ℕ ℤ ℚ ℝ`, `√` y `π` (con respaldo de fuentes del sistema).
- Las formas de cuadrilla y alternativa (▲ ● ■ ◆) se dibujan con primitivas, sin depender de la fuente.
- `niveles.json`: los valores numéricos van con `-` ASCII y en pantalla se muestran con `−`. `correcta` es un índice desde 0 y `tipo` va como texto.
- Pistas (3 por puzzle): el GDD no las trae. Las escribí cortas y la tercera siempre es la solución del GDD.
- Anuncios de zona de la Central: el GDD solo trae los de las Zonas 0 y 6. Escribí una línea corta para las Zonas 1 a 5.
- Pedidos que el GDD no trae: 1.6 ("Reparte parejo en los 2 vagones."), 4.8, 5.3 y los Sin vía ("Vía en mantención. Solo queda la cuenta.").
- Zona 5 no tiene Sin vía en el GDD (la cierra 5.3). No se inventó uno.
- Jerarquía (6.1, 6.2, 6.3, 6.5): no tiene alternativas en el GDD.
  - Se predice el resultado final.
  - La cuadrilla de turno toca los vagones en el orden que quiere, después de la Apuesta.
  - Si el resultado no coincide, sale "Choque de horarios".
- Puntos: si se usó una pista antes de llegar, se da +1 aunque sea el primer intento (GDD 6.12: deja de contar "al primer intento").
- "¿Quién predijo bien?" aparece después de cada viaje que cuenta, también en las fallas. El 0.1 y el primer intento obligado de 2.1 no dan puntos.
- Alternativas falladas quedan descoloridas y no se pueden volver a elegir.
- Tras una falla en un Sin vía, la comprobación muestra la respuesta, así que el segundo intento vale +1.
- Modo demo: entra directo a la Zona 2 con refuerzo, con 4 cuadrillas y datos de ejemplo en puntos y controles.
- Commits sin línea de coautoría (regla 8 de `CLAUDE.md`).
- Se trabajó con la prioridad que pidió KIRO por chat: M2 primero y mínimo, y después M4, M3 y M5.
- Hoja imprimible: KIRO ya la tiene en PDF. Queda además `Imprimibles/Hoja_Cuadrilla.html`, hecha antes de que lo avisara.
- `MENSAJES_CHAT.md`: no apareció en ningún `git pull` (M2, M3, M4 y M5), así que no hubo instrucciones del diseñador que aplicar.

## 5. Para presentar mañana
- Qué copiar al pendrive: `Escritorio\Linea0_R_UnaMecanica_0922.zip` (respaldo: `Linea0_R_UnaMecanica_0816.zip`). Descomprimir completo y abrir `Juego/Linea0.exe`. Si Windows avisa, Más información → Ejecutar de todas formas.
- **No abrirlo antes en el PC del proyector:** solo el primer arranque parte en 0.1. Si ya se abrió: Opciones → *Volver a mostrar las guías*, cerrar y abrir.
- **Antes de la clase:** jugar con mouse las zonas 0 a 3 en otro PC.
- **Guion de 5 minutos:**
  1. *(1 min)* 0.1: arrastrar el +2 a la vía. El tren salta y la cuenta se escribe sola.
  2. *(1 min)* 0.2: pasarse con +3 y +4, sacar un boleto y llegar con +2 y +3.
  3. *(2 min)* Menú → *Modo demo* (Zona 2): 2.1 el muro del cero y el túnel; 2.4 sacar el −3; 2.6 vía tapada.
     - El botón *Menú* (o Esc) está en todo el juego: *Menú principal* lleva a la demo y a *Elegir zona*.
  4. *(1 min)* Menú → *Elegir zona* → 3: soltar +1, pasarse y recibir el boleto nuevo +1/4.
- Desde la segunda vez el juego abre en el menú.
- Hipótesis del prototipo (GDD 9.2): H1 se mide ahora con las llegadas limpias por zona; H2 con la votación en la vía tapada; H3 con control de entrada contra salida; H4 con el tiempo del reporte.
