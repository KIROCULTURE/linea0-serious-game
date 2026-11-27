# Mensajes del chat de diseño

## 13 de noviembre · Fase 2
Empieza la fase 2: que el juego se entienda solo. Todo está en la sección "Fase 2" de `CLAUDE.md` y en la sección 12 del GDD. Mira `docs/mockup_guia.png` para el estilo del paso guiado.

Los pedidos del 6 de noviembre (créditos del grupo en el menú y capturas para revisar) quedan dentro de F3 y F4.

Antes de la guía, haz F0: arreglar íconos corridos o mal centrados (ver CLAUDE.md, Fase 2).

## 13 de noviembre, 07:40 · Defectos que vio KIRO (para F0)
Capturas en `docs/capturas/reporte_kiro/`. Corrige estos primero, además de lo que encuentres tú:

1. **Marcador de cuadrillas** (las dos capturas): la forma (▲ ● ■ ◆) se monta sobre la letra. El ◆ queda más arriba que el resto. Forma y letra tienen que ir centradas en vertical, con espacio entre ellas, y el número a la derecha.
2. **"DE TURNO"** queda pegado o encima del borde inferior de la barra superior.
3. **Reloj y bordes:** en ventanas más angostas el reloj "8:00" se corta a la derecha y "SALIDA" queda como "SALI". Nada se puede salir de la pantalla en 1366×768, 1280×720 ni en ventana.
4. **Estaciones con °C (2.2):** en los negativos "−6 °C" se parte en dos líneas y se sale de la píldora. La píldora se adapta al texto, sin cortar línea. Lo mismo pasa con el anillo de DESTINO.
5. **Estaciones cortadas abajo** (Zona 1): las píldoras de la fila de números quedan recortadas por el borde o el panel inferior.
6. **Punta de flecha de los arcos de salto:** sale chueca o despegada del final del arco. Tiene que seguir la dirección del arco y tocar su final.
7. **Boletos atenuados:** cuando se apagan (después de partir), el texto blanco sobre azul claro casi no se lee. Atenúa con un tono gris y deja el texto legible, sin bajar la opacidad de todo el boleto.

## 27 de noviembre, 02:30 · Fase 3: una sola mecánica
El feedback dijo que el juego no se entiende y que los puzzles no tienen relación entre sí. Cambia el diseño completo: todo el juego es soltar boletos sobre la vía. Lee la sección "Fase 3" de `CLAUDE.md`, la sección 13 del GDD y mira `docs/una_mecanica.png`.

Haz R1 y R2 sí o sí. R3 solo si queda uso. Esta noche no voy a revisar el avance desde el chat, para no gastar uso: si algo bloquea, decide lo más simple, anótalo en `AVANCE.md` y sigue.

## 27 de noviembre, 02:45 · Ajustes después de evaluar el gameloop
Revisé el loop completo pensando en alguien que abre el `.exe` sin que nadie le explique. Hay siete ajustes en la sección 13.4 del GDD. Entran en **R2** (R1 no cambia):
- El juego abre directo en 0.1.
- Las zonas 3 y 4 parten con un choque, no con una tarjeta de texto.
- Las pistas son visuales.
- El puntaje premia la llegada limpia.
- Los reales se juegan con la misma mecánica (√2).
- Ningún texto pasa de 12 palabras.

`CLAUDE.md` (Fase 3, R2) ya está actualizado.

## 27 de noviembre, 06:15 · Quedan 2 horas
La clase es a las 8:30. Sigue el "Plan de 2 horas" que está al inicio de la Fase 3 en `CLAUDE.md`: mecánica y contenido primero, extras en orden, build a las 07:35 haya lo que haya y Escritorio antes de las 07:55.

## 27 de noviembre, 07:45 · Revisión de las 6 capturas (en orden de prioridad)
En general se ve bien: el juego se entiende y el contador funciona. Arregla en este orden lo que alcances antes del corte de las 08:00:
1. **"Ya sé jugar" tapa la colección de boletos** (captura 3, arriba a la derecha). Lleva "Ya sé jugar" a la esquina inferior derecha del panel, que está libre.
2. **Las etiquetas de los saltos cortos se enciman** (captura 5: "+0,1 +0,1 + +0,01"). Deja la etiqueta solo en el último salto, o escóndela si el arco es más angosto que la etiqueta.
3. **"BAJO CERO" aparece en las zonas 3 y 4** (capturas 4 y 5). El cartel y el fondo azul van solo en la Zona 2. Desde la Zona 3, la vía parte en 0 o se dibuja sin el túnel.
4. **El contador de copias está en lugares distintos** (capturas 4 y 5: "×9" abajo, "×6" a la derecha, y "+0,01" queda arriba en vez de centrado). La etiqueta va centrada en el boleto y el "×n" siempre en la esquina inferior derecha, en letra chica.
5. **Sacar el −3 (captura 3).** Al sacar un boleto, muestra 2 segundos bajo el contador la cuenta de lo que pasó: `2 − (−3) = 5` (posición de antes − boleto = posición de después). Esa es la lección del 2.4 y hoy no se ve.
6. **Marcas sin número** (capturas 4 y 5). Pon etiquetas chicas bajo las marcas de cuartos (1/4, 2/4, 3/4) y de décimas (0,1 … 0,9), más chicas que las estaciones.

Si no alcanzas los 6, los puntos 1 a 3 son los que más se notan en el proyector.
