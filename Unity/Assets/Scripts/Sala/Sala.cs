using System.Collections;
using System.Collections.Generic;
using Linea0.Juego;
using Linea0.Vista;
using UnityEngine;
using UnityEngine.UI;

namespace Linea0.Sala
{
    /// <summary>Marcador de cuadrillas en la barra superior.</summary>
    public static class Marcador
    {
        public static void Refrescar(Pantalla p, Sesion s)
        {
            UI.Limpiar(p.marcadorRT);
            p.marcadorRT.gameObject.SetActive(s.conCuadrillas);
            if (!s.conCuadrillas) return;
            int n = 0;
            for (int i = 0; i < Sesion.NumCuadrillas; i++) if (s.activas[i]) n++;
            float x = -(n - 1) * 88f;
            for (int i = 0; i < Sesion.NumCuadrillas; i++)
            {
                if (!s.activas[i]) continue;
                bool turno = i == s.turno;
                if (turno)
                {
                    var b = UI.Caja(p.marcadorRT, "Turno", Paleta.Texto, UI.Pildora);
                    UI.Ubicar(b.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 16), new Vector2(172, 70));
                    var dt = UI.Texto(p.marcadorRT, "DE TURNO", 20, Paleta.Texto);
                    UI.Ubicar(dt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, -32), new Vector2(160, 22));
                }
                Pildora(p.marcadorRT, i, s.puntos[i].ToString(), new Vector2(x, 16), new Vector2(160, 58));
                x += 176;
            }
        }

        /// <summary>Píldora de cuadrilla: forma y letra a la izquierda, el número (o texto) a la derecha.</summary>
        public static RectTransform Pildora(Transform padre, int i, string extra, Vector2 pos, Vector2 tam, int tamTexto = 38)
        {
            var c = Paleta.Cuadrillas[i];
            var tc = Paleta.TextoSobre(c);
            var img = UI.Caja(padre, "Cuadrilla " + Paleta.Letras[i], c, UI.Pildora);
            UI.Ubicar(img.rectTransform, new Vector2(0.5f, 0.5f), pos, tam);
            float h = tam.y;
            var f = UI.Forma(img.transform, i, tc, h * 0.42f);
            UI.Ubicar(f.rectTransform, new Vector2(0, 0.5f), new Vector2(h * 0.55f, 0), f.rectTransform.sizeDelta, new Vector2(0.5f, 0.5f));
            var letra = UI.Texto(img.transform, Paleta.Letras[i], tamTexto, tc, TextAnchor.MiddleLeft);
            letra.horizontalOverflow = HorizontalWrapMode.Overflow;
            UI.Llenar(letra.rectTransform, h * 0.98f, 8, 2, 2);
            if (!string.IsNullOrEmpty(extra))
            {
                var num = UI.Texto(img.transform, extra, tamTexto, tc, TextAnchor.MiddleRight);
                num.horizontalOverflow = HorizontalWrapMode.Overflow;
                UI.Llenar(num.rectTransform, h * 1.5f, h * 0.42f, 2, 2);
            }
            return img.rectTransform;
        }
    }

    /// <summary>Apuesta del andén: cuenta regresiva de 8 s antes de que el tren se mueva. Espacio la salta.</summary>
    public static class ApuestaAnden
    {
        public static IEnumerator Correr(GameManager g, string pregunta = "Cuadrillas: ¿dónde para el tren? ¡Escríbanlo!")
        {
            if (!g.opciones.apuesta) yield break;
            bool solo = !g.S.conCuadrillas;
            if (solo) pregunta = pregunta.Contains("¿dónde para el tren?") ? "Piensa dónde va a parar." : "Piensa tu respuesta.";
            var raiz = UI.Llenar(UI.Nodo(g.P.overlay, "Apuesta"));
            var velo = UI.Caja(raiz, "Velo", Paleta.ConAlfa(Paleta.Texto, 0.55f));
            UI.Llenar(velo.rectTransform);
            var t = UI.Texto(raiz, pregunta, 64, Color.white);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(1700, 100));
            var n = UI.Texto(raiz, "8", 260, Paleta.Sol);
            UI.Ubicar(n.rectTransform, new Vector2(0.5f, 0.42f), Vector2.zero, new Vector2(600, 300));
            var ayuda = UI.Texto(raiz, "Espacio: saltar", 30, Paleta.Borde);
            UI.Ubicar(ayuda.rectTransform, new Vector2(0.5f, 0.12f), Vector2.zero, new Vector2(600, 40));
            Anclas.Poner("apuesta", n.rectTransform);
            bool fin = false;
            // paso de la guía sobre la cuenta regresiva (0.1, solo con el curso): avanza solo cuando termina
            bool conGuia = g.PuzzleActual != null && Guia.Debe(g, g.PuzzleActual);
            if (conGuia) g.StartCoroutine(Guia.Pasos(g, g.PuzzleActual, a => a == "apuesta" ? ((System.Func<bool>, System.Action)?)(() => fin, null) : null));
            float dur = solo ? 3f : 8f, tt = 0;
            if (g.auto) dur = conGuia ? 1f : 0.3f;
            yield return null;
            while (tt < dur)
            {
                n.text = Mathf.CeilToInt(dur - tt).ToString();
                if (Input.GetKeyDown(KeyCode.Space) && !Guia.EnPantalla && !g.Pausado) break;
                tt += Time.deltaTime;
                yield return null;
            }
            fin = true;
            if (solo) { Object.Destroy(raiz.gameObject); yield break; }
            t.text = "";
            n.text = "¡Arriba los papeles!";
            n.fontSize = 120; n.resizeTextMaxSize = 120;
            UI.Ubicar(n.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1700, 200));
            ayuda.text = "";
            yield return Ease.Pausa(g.auto ? 0.1f : 1.1f);
            Object.Destroy(raiz.gameObject);
        }
    }

    /// <summary>"¿Quién predijo bien?": se marcan las cuadrillas que acertaron y se presiona Listo.
    /// Con votacion = true es la votación del Sin vía: votan todas, también la de turno, y no depende de la Apuesta.
    /// En 'acertaron' (si no es null) quedan las cuadrillas marcadas.</summary>
    public static class QuienPredijo
    {
        public static IEnumerator Correr(GameManager g, Sesion.RegistroPuzzle r, bool votacion = false, List<int> acertaron = null)
        {
            if ((!votacion && !g.opciones.apuesta) || !g.S.conCuadrillas) yield break;
            var s = g.S;
            var v = g.P.Ventana(new Vector2(1200, 420), false);
            var caja = v.GetChild(0);
            ((RectTransform)caja).anchoredPosition = new Vector2(0, -220);
            var t = UI.Texto(caja, votacion ? "¿Quién votó por la correcta?" : "¿Quién predijo bien?", 56, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(1100, 80));
            var marcadas = new bool[4];
            float x = -420;
            for (int i = 0; i < 4; i++)
            {
                if (!s.activas[i]) continue;
                int k = i;
                bool deTurno = !votacion && i == s.turno; // en la votación también vota la de turno
                var b = UI.CrearBoton(caja, "", 40, Color.white, null, Paleta.Texto);
                UI.Ubicar(b.rt, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(230, 110));
                var pil = Marcador.Pildora(b.rt, i, "", Vector2.zero, new Vector2(210, 90), 36);
                var chk = UI.Texto(b.rt, "", 60, Paleta.Racionales);
                UI.Ubicar(chk.rectTransform, new Vector2(1, 1), new Vector2(-10, 0), new Vector2(60, 60));
                if (deTurno) { b.Activo = false; pil.GetComponent<Image>().color = Color.Lerp(Paleta.Cuadrillas[i], Paleta.Borde, 0.75f); }
                b.button.onClick.AddListener(() =>
                {
                    marcadas[k] = !marcadas[k];
                    b.fondo.color = marcadas[k] ? Paleta.Texto : Color.white;
                    chk.text = marcadas[k] ? "✓" : "";
                });
                x += 280;
            }
            var listo = new Senal();
            var bl = UI.CrearBoton(caja, "Listo", 48, Paleta.Texto, () => listo.Dar());
            UI.Ubicar(bl.rt, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(300, 96));
            Anclas.Poner("quienpredijo", (RectTransform)caja);
            yield return Guia.Aviso(g, votacion ? "votacion" : "quienpredijo");
            if (g.auto) { marcadas[(s.turno + 1) % 4] = true; if (votacion) marcadas[s.turno] = true; listo.Dar(); }
            yield return listo.Esperar();
            int aciertos = 0;
            for (int i = 0; i < 4; i++)
                if (marcadas[i] && s.activas[i] && (votacion || i != s.turno))
                {
                    s.Sumar(i, 1); aciertos++;
                    acertaron?.Add(i);
                }
            r.aciertosPrediccion.Add(aciertos);
            Object.Destroy(v.gameObject);
            Marcador.Refrescar(g.P, s);
        }
    }

    /// <summary>
    /// Votación del Sin vía en el modo curso (GDD 13.4, punto 7): todas las cuadrillas votan a la vez,
    /// con 1 a 4 dedos, antes de ver la respuesta. Este cartel solo dice cómo votar y espera a que
    /// el maquinista toque Comprobar (o Espacio). Las 4 alternativas las dibuja el puzzle.
    /// </summary>
    public static class Votacion
    {
        public static IEnumerator Votar(GameManager g, string idPuzzle)
        {
            // cartel en el mismo lugar que el de llegada, para que se lea igual
            var raiz = UI.Nodo(g.P.capaPuzzle, "Votacion");
            UI.Ubicar(raiz, new Vector2(0.5f, 1), new Vector2(0, -170), new Vector2(1760, 150), new Vector2(0.5f, 1));
            var caja = UI.CajaConBorde(raiz, "Caja", Color.white, Paleta.Naturales, 6);
            UI.Llenar(caja.rectTransform);

            // mano levantada: la misma mano de la guía, apuntando hacia arriba
            var mano = Guia.Mano(caja.transform);
            mano.anchorMin = mano.anchorMax = new Vector2(0, 1);
            mano.anchoredPosition = new Vector2(90, -24);
            mano.sizeDelta = new Vector2(110, 110);

            var t = UI.Texto(caja.transform, "Todas las cuadrillas votan: muestren 1, 2, 3 o 4 dedos.", 46, Paleta.Texto, TextAnchor.MiddleLeft);
            UI.Ubicar(t.rectTransform, new Vector2(0, 0.5f), new Vector2(170, 0), new Vector2(1180, 110), new Vector2(0, 0.5f));

            var s = new Senal();
            var b = UI.CrearBoton(caja.transform, "Comprobar", 46, Paleta.Texto, () => s.Dar());
            UI.Ubicar(b.rt, new Vector2(1, 0.5f), new Vector2(-24, 0), new Vector2(340, 104), new Vector2(1, 0.5f));

            Anclas.Poner("votacion", raiz);
            g.Captura(idPuzzle + "_votacion");
            if (g.auto) s.Dar();
            yield return null;
            while (!s.listo)
            {
                if (Input.GetKeyDown(KeyCode.Space) && !Guia.EnPantalla && !g.Pausado) s.Dar();
                yield return null;
            }
            Object.Destroy(raiz.gameObject);
        }
    }

    /// <summary>Pantallas de sala: cambio de maquinista y controles de entrada/salida.</summary>
    public static class Pantallas
    {
        public static IEnumerator CambioMaquinista(GameManager g, string siguiente)
        {
            if (g.auto) yield break;
            var v = g.P.Ventana(new Vector2(1300, 520));
            var caja = v.GetChild(1);
            var t = UI.Texto(caja, "Cambio de maquinista", 72, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(1200, 100));
            var d = UI.Texto(caja, "Otra persona toma el mouse para la " + siguiente + ".", 44, Paleta.Via, TextAnchor.MiddleCenter, false);
            UI.Ubicar(d.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(1200, 80));
            var s = new Senal();
            var b = UI.CrearBoton(caja, "Listo", 52, Paleta.Texto, () => s.Dar());
            UI.Ubicar(b.rt, new Vector2(0.5f, 0), new Vector2(0, 60), new Vector2(320, 100));
            yield return s.Esperar();
            Object.Destroy(v.gameObject);
        }

        /// <summary>Al cerrar una zona: ánimo, lo que se aprendió y un ejemplo. Con la prueba automática sigue sola.</summary>
        public static IEnumerator ResumenZona(GameManager g, Linea0.Datos.Zona zona)
        {
            var col = Paleta.Hex(zona.color);
            var v = g.P.Ventana(new Vector2(1500, 800));
            var caja = v.GetChild(1);
            // el color de la zona, un poco más oscuro para que se lea sobre blanco
            var animo = UI.Texto(caja, zona.animo, 56, Color.Lerp(col, Paleta.Texto, 0.2f));
            UI.Ubicar(animo.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(1400, 110));
            var titulo = UI.Texto(caja, "Lo que aprendiste", 44, Paleta.Via);
            UI.Ubicar(titulo.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -190), new Vector2(1400, 60));
            var regla = UI.Texto(caja, zona.resumen, 46, Paleta.Texto, TextAnchor.MiddleCenter, false);
            UI.Ubicar(regla.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(1360, 120));
            var fondo = UI.Caja(caja, "Ejemplo", col);
            UI.Ubicar(fondo.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -450), new Vector2(1200, 160));
            var ej = UI.Texto(fondo.transform, UI.M(zona.resumenEjemplo), 78, Paleta.TextoSobre(col));
            UI.Llenar(ej.rectTransform, 30, 30, 10, 10);
            var s = new Senal();
            var b = UI.CrearBoton(caja, "Seguir", 52, Paleta.Texto, () => s.Dar());
            UI.Ubicar(b.rt, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(360, 100));
            g.Captura("resumen_zona_" + zona.numero);
            if (g.auto) s.Dar();
            yield return s.Esperar();
            Object.Destroy(v.gameObject);
        }

        /// <summary>Control de entrada o salida: 6 preguntas, 10 s para votar, el profe marca cuántos acertaron.</summary>
        public static IEnumerator Control(GameManager g, bool salida)
        {
            var preguntas = Linea0.Datos.CargadorNiveles.Datos.control;
            var res = salida ? g.S.salida : g.S.entrada;
            var raiz = UI.Llenar(UI.Nodo(g.P.overlay, "Control"));
            var fondo = UI.Caja(raiz, "Fondo", Paleta.Cielo); UI.Llenar(fondo.rectTransform);
            var titulo = UI.Texto(raiz, salida ? "Control de salida" : "Control de entrada", 56, Paleta.Via);
            UI.Ubicar(titulo.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(1600, 70));
            var cuerpo = UI.Llenar(UI.Nodo(raiz, "Cuerpo"));
            for (int q = 0; q < preguntas.Length; q++)
            {
                UI.Limpiar(cuerpo);
                var pr = preguntas[q];
                var n = UI.Texto(cuerpo, "Pregunta " + pr.numero + " de " + preguntas.Length, 34, Paleta.Gris);
                UI.Ubicar(n.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -140), new Vector2(1600, 50));
                var tx = UI.Texto(cuerpo, pr.texto, 60, Paleta.Texto);
                UI.Ubicar(tx.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -240), new Vector2(1760, 140));
                bool solo = !g.S.conCuadrillas;
                var eleccion = new Senal();
                var botones = Alternativas.Crear(cuerpo, pr.alternativas, solo ? (System.Action<int>)(k => { if (!eleccion.listo) eleccion.Dar(k); }) : null, new Vector2(0.5f, 0.5f), new Vector2(0, 20));
                foreach (var b in botones) b.button.interactable = true;
                var rts = new RectTransform[botones.Count];
                for (int i = 0; i < rts.Length; i++) rts[i] = botones[i].rt;
                Anclas.Poner("alternativas", rts);
                if (q == 0 && !salida) yield return Guia.Aviso(g, solo ? "control_solo" : "control_curso");
                if (solo)
                {
                    // modo Solo (GDD 12.3): el mismo jugador responde y el juego registra si acertó
                    if (g.auto) eleccion.Dar(salida || q % 2 == 0 ? pr.correcta : (pr.correcta + 1) % 4);
                    yield return eleccion.Esperar();
                    res[q] = eleccion.valor == pr.correcta ? 3 : 0;
                    for (int i = 0; i < botones.Count; i++)
                        UI.Atenuar(botones[i], Paleta.Cuadrillas[i], salida ? i != pr.correcta : i != eleccion.valor);
                    if (salida)
                    {
                        var ok = UI.Texto(cuerpo, "Respuesta: " + UI.M(pr.alternativas[pr.correcta]), 50, Paleta.Racionales);
                        UI.Ubicar(ok.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 290), new Vector2(1200, 70));
                    }
                    var seguir = new Senal();
                    var bs = UI.CrearBoton(cuerpo, "Seguir", 44, Paleta.Texto, () => seguir.Dar());
                    UI.Ubicar(bs.rt, new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(320, 100));
                    if (g.auto) seguir.Dar();
                    yield return seguir.Esperar();
                    continue;
                }
                var cuenta = UI.Texto(cuerpo, "", 90, Paleta.Error);
                UI.Ubicar(cuenta.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 300), new Vector2(400, 110));
                var ayuda = UI.Texto(cuerpo, "Voten con dedos o tarjetas · Espacio: saltar", 30, Paleta.Gris, TextAnchor.MiddleCenter, false);
                UI.Ubicar(ayuda.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 240), new Vector2(1600, 40));
                float tt = 0, dur = g.auto ? 0.2f : 10f;
                yield return null;
                while (tt < dur && !(Input.GetKeyDown(KeyCode.Space) && Time.timeScale > 0)) { cuenta.text = Mathf.CeilToInt(dur - tt).ToString(); tt += Time.deltaTime; yield return null; }
                cuenta.text = ""; ayuda.text = "";
                if (salida)
                {
                    for (int i = 0; i < botones.Count; i++)
                        UI.Atenuar(botones[i], Paleta.Cuadrillas[i], i != pr.correcta);
                    var ok = UI.Texto(cuerpo, "Respuesta: " + pr.alternativas[pr.correcta], 50, Paleta.Racionales);
                    UI.Ubicar(ok.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 290), new Vector2(1200, 70));
                }
                var lbl = UI.Texto(cuerpo, "Profe: ¿cuántos acertaron?", 38, Paleta.Texto);
                UI.Ubicar(lbl.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 200), new Vector2(1200, 50));
                var sen = new Senal();
                for (int i = 0; i < 4; i++)
                {
                    int k = i;
                    var b = UI.BotonContorno(cuerpo, Sesion.Niveles[i], 34, () => sen.Dar(k));
                    UI.Ubicar(b.rt, new Vector2(0.5f, 0), new Vector2(-645 + i * 430, 90), new Vector2(400, 100));
                }
                if (g.auto) sen.Dar(salida ? 3 : (q % 2));
                yield return sen.Esperar();
                res[q] = sen.valor;
            }
            Object.Destroy(raiz.gameObject);
        }
    }

    /// <summary>Cuatro alternativas grandes con forma, color y número (▲ ● ■ ◆).</summary>
    public static class Alternativas
    {
        public static List<UI.Boton> Crear(Transform padre, string[] alts, System.Action<int> alElegir, Vector2 ancla, Vector2 centro, float ancho = 400, float alto = 130)
        {
            var lista = new List<UI.Boton>();
            float sep = ancho + 30;
            for (int i = 0; i < alts.Length; i++)
            {
                int k = i;
                var c = Paleta.Cuadrillas[i];
                var b = UI.CrearBoton(padre, (i + 1) + ")  " + UI.M(alts[i]), 56, c, () => alElegir?.Invoke(k));
                UI.Ubicar(b.rt, ancla, centro + new Vector2((i - (alts.Length - 1) / 2f) * sep, 0), new Vector2(ancho, alto));
                UI.Llenar(b.texto.rectTransform, alto * 0.75f, 16, 4, 4);
                var f = UI.Forma(b.rt, i, Paleta.TextoSobre(c), alto * 0.42f);
                UI.Ubicar(f.rectTransform, new Vector2(0, 0.5f), new Vector2(alto * 0.45f, 0), f.rectTransform.sizeDelta, new Vector2(0.5f, 0.5f));
                if (alElegir == null) b.button.transition = Selectable.Transition.None;
                lista.Add(b);
            }
            return lista;
        }
    }
}
