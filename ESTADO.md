# Estado de la rama `votacion-sin-via`

Última actualización: 9 de diciembre de 2026. Detalle de cada cambio en `AVANCE.md`; el diseño está en `GDD_Linea0.md` (sección 13).

## Hecho

- [x] Votación del Sin vía en el modo curso (todas las cuadrillas votan con los dedos antes de ver la respuesta).
- [x] 2.4 con decisión: tres boletos en la vía y hay que elegir cuál sacar.
- [x] Teclas de depuración: F9 salta el puzzle y Shift+F9 muestra los datos del puzzle.
- [x] Boletos repetibles: se elige cuántas copias soltar con "¿Cuántas veces lo usas?".
- [x] Accesibilidad: la cuenta se escribe sola con los números reales, el aviso dice "hacia adelante" o "hacia atrás", hay un aviso al sacar un boleto (la resta) y se sacaron las opciones que no hacían nada.
- [x] Control de entrada y salida sin jerga.
- [x] Decimal periódico (4.5) y Estación sin nombre con nombre de zona propio.
- [x] Ronda final del Sin vía, ahora sin multiplicar ni dividir fracciones (se enseñan en el juego solo suma y resta de fracciones y decimales).
- [x] Sonidos (Kenney, CC0), música de fondo (CC0) que se calla en el menú, y barras de volumen de música y efectos en Opciones.
- [x] Título del menú más arriba y créditos con el apellido Allendes.
- [x] Zona 5 con un paso intermedio nuevo (5.3, expresos de fracciones) y ids 5.1 a 5.8.
- [x] Demostración del boleto nuevo antes de pedir (1.1, 2.1, 3.1, 4.1 y 5.1).
- [x] El aviso de pasarse dice qué hacer ("saca un boleto") y la primera vez aparece sola la flecha "sobran N", sin contar como pista.
- [x] Resumen al cerrar cada zona, con un ánimo arriba, la regla y un ejemplo.
- [x] Zonas 0 y 1 sin reloj ni colección de boletos en la barra de arriba.
- [x] Mini glosario en el botón "?" ("Palabras del juego").
- [x] Pauta para probar con estudiantes (`Presentacion/PRUEBA_CON_ESTUDIANTES.md`).
- [x] Tutorial "Antes de empezar" por modo, con botón "Ver tutorial" en "Para el profe".
- [x] 57 tests en verde y los cuatro modos `-auto` sin excepciones a 1366×768.

## Pendiente

- [ ] Probar a mano el selector "¿Cuántas veces?" y las zonas 3 a 5 con mouse: hasta ahora solo las recorrió la prueba automática y eso no cubre cómo se siente arrastrar.
- [ ] Probar con 2 o 3 estudiantes reales usando `Presentacion/PRUEBA_CON_ESTUDIANTES.md`: los cambios de hoy (demo, resumen, glosario, tutorial) son hipótesis de aprendizaje y hay que ver si funcionan.
- [ ] Que Kiro revise y apruebe los cambios de diseño y una el pull request a `main`: el diseño es de él y la rama sigue separada.
- [ ] Silbato de tren "chu chu" en la llegada limpia: falta descargar un sonido CC0 (por ejemplo https://opengameart.org/node/5258) y anotarlo en `CREDITOS.md`.
- [ ] La cuenta regresiva del Sin vía en modo solo tapa la ecuación: no se arregló hoy.
- [ ] Devolver el contexto real a 2.2 y 2.3 (temperatura y deuda) en el pedido del pasajero: hoy los pedidos son más secos.
- [ ] La zona 1 es muy fácil para 1° medio: no se acortó porque el boleto +1 solo se usa en 1.1.
- [ ] Enseñar multiplicación y división de fracciones con la vía, si se quiere volver a ponerlas en la ronda final.
- [ ] Build final, release sin la marca de pre-release y actualizar `Presentacion/` con los números de puzzle nuevos (cambió la zona 5).
- [ ] Mirar a mano la ventana del glosario en la zona 5, con las 7 palabras: la prueba automática solo la abre en 2.3, con 4.

9 de diciembre de 2026 · versión publicada: B.1.0 (pre-release).
