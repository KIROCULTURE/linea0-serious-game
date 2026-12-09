using System.Collections;
using Linea0.Juego;
using Linea0.Matematica;
using Linea0.Vista;
using UnityEngine;
using UnityEngine.UI;

namespace Linea0.Puzzles
{
    /// <summary>
    /// Estación sin nombre (GDD 13.4, punto 5): ningún boleto llega exacto a √2. Cada vez que el tren se pasa,
    /// vuelve atrás, la vía hace zoom a ese tramo, se corta en 10 y llega un boleto diez veces más chico.
    /// El mismo puzzle sirve para 1/3 (4.5): tampoco llega nunca, porque 0,333… se repite sin terminar.
    /// </summary>
    public class PuzzleSinNombre : PuzzleBase
    {
        static readonly string[] Saltos = { "0,1", "0,01", "0,001" };
        const float Limite = 90;

        UI.Boton boleto;
        RectTransform fila;
        Text contador, mensaje;
        bool pedido, brilla;

        public override bool PistaVisual() { brilla = true; return true; }

        public override IEnumerator Jugar()
        {
            Pa.AltoDelPanel(330);
            double meta = P.Meta.ToDouble();
            PrepararVia();
            V.subdivision = 10; V.rotulos = true; V.colorSubdivision = Paleta.Decimales; V.Redibujar();
            Pedido();

            contador = UI.Texto(Pa.panel, P.Inicio.ToTexto(true), 60, Paleta.Texto, TextAnchor.MiddleLeft);
            UI.Ubicar(contador.rectTransform, new Vector2(0, 1), new Vector2(240, -40), new Vector2(1100, 90), new Vector2(0, 1));
            mensaje = UI.Texto(Pa.panel, "", 40, Paleta.Error, TextAnchor.MiddleRight);
            UI.Ubicar(mensaje.rectTransform, new Vector2(1, 1), new Vector2(-40, -50), new Vector2(520, 70), new Vector2(1, 1));
            fila = UI.Nodo(Pa.panel, "Mano");
            UI.Ubicar(fila, new Vector2(0, 0), new Vector2(240, 40), new Vector2(300, 100), new Vector2(0, 0));

            var pos = P.Inicio;
            float t = 0;
            for (int etapa = 0; etapa < Saltos.Length && t < Limite; etapa++)
            {
                var paso = Racional.Parse(Saltos[etapa]);
                string etiqueta = "+" + Saltos[etapa];
                if (etapa > 0) yield return G.BoletoNuevo(etiqueta, Paleta.Decimales, false);
                Poner(etiqueta);
                int usados = 0;
                var desde = pos;
                while (t < Limite)
                {
                    t += Time.deltaTime;
                    if (brilla && boleto != null) boleto.rt.localScale = Vector3.one * (1 + 0.09f * Mathf.Abs(Mathf.Sin(Time.time * 5)));
                    if (G.auto && !pedido) { yield return Ease.Pausa(0.15f); pedido = true; }
                    if (!pedido) { yield return null; continue; }

                    brilla = false;
                    var nueva = pos + paso;
                    var arco = V.CrearArco(pos.ToDouble(), nueva.ToDouble(), etiqueta, Paleta.Decimales, 130);
                    yield return T.Mover(nueva, 0.45f, arco.Progreso);
                    usados++;
                    contador.text = UI.M(desde.ToTexto(true)) + " + " + (usados > 1 ? usados + " × " : "") + Saltos[etapa] + " = " + nueva.ToTexto(true);
                    pedido = false;
                    if (nueva.ToDouble() <= meta) { pos = nueva; mensaje.text = ""; continue; }

                    // se pasó: vuelve a donde estaba y la vía muestra ese tramo diez veces más grande
                    mensaje.text = "Te pasaste.";
                    G.Captura(P.id + "_pasado" + etapa);
                    yield return Ease.Pausa(G.auto ? 0.3f : 1.2f);
                    V.LimpiarArcos();
                    yield return T.Mover(pos);
                    contador.text = pos.ToTexto(true);
                    mensaje.text = "";
                    if (etapa < Saltos.Length - 1)
                    {
                        yield return V.AnimarRango(pos.ToDouble(), (pos + paso).ToDouble());
                        V.subdivision *= 10;
                        V.salida = null;
                        V.Redibujar();
                        T.Poner(pos);
                    }
                    G.Captura(P.id + "_zoom" + etapa);
                    break;
                }
            }

            Object.Destroy(fila.gameObject);
            intento++; R.intentos++;
            R.logrado = true; R.primerIntento = true;
            V.letreroDestino = UI.M(P.meta); // √2, o 1/3 en el decimal periódico
            V.destinoIluminado = true;
            V.Redibujar();
            yield return Cartel(true, P.cuentaEscrita, P.lineasGuion[0], "", "Seguir");
            yield return Cartel(true, P.lineasGuion[1], P.fraseNombre, "", "Seguir");
        }

        void Poner(string etiqueta)
        {
            UI.Limpiar(fila);
            boleto = PuzzleBoletos.Boleto(fila, etiqueta, Paleta.Decimales, () => pedido = true);
            UI.Llenar(boleto.rt);
            pedido = false;
        }
    }
}
