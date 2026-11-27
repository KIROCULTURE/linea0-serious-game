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
