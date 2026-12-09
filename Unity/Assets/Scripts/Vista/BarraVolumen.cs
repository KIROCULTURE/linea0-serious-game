using System;
using UnityEngine;
using UnityEngine.UI;

namespace Linea0.Vista
{
    /// <summary>
    /// Fila de Opciones con un nombre ("Música", "Efectos") y una barra que se arrastra de 0 % a 100 %.
    /// Cada vez que se mueve la barra, avisa el valor nuevo (entre 0 y 1) y muestra el porcentaje.
    /// </summary>
    public static class BarraVolumen
    {
        public static Slider Crear(Transform padre, string nombre, float y, float valor, Action<float> alCambiar)
        {
            var fila = UI.Nodo(padre, "Barra " + nombre);
            UI.Ubicar(fila, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(1000, 96));

            var titulo = UI.Texto(fila, nombre, 44, Paleta.Texto, TextAnchor.MiddleLeft);
            UI.Ubicar(titulo.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(240, 80), new Vector2(0, 0.5f));
            var porcentaje = UI.Texto(fila, "", 40, Paleta.Texto, TextAnchor.MiddleRight);
            UI.Ubicar(porcentaje.rectTransform, new Vector2(1, 0.5f), new Vector2(0, 0), new Vector2(140, 80), new Vector2(1, 0.5f));

            // la barra: un fondo gris, el relleno de color hasta el valor y una perilla redonda para arrastrar
            var zona = UI.Nodo(fila, "Slider");
            UI.Ubicar(zona, new Vector2(0, 0.5f), new Vector2(260, 0), new Vector2(580, 60), new Vector2(0, 0.5f));
            var fondo = UI.Caja(zona, "Fondo", Paleta.Borde, UI.Pildora);
            UI.Llenar(fondo.rectTransform, 0, 0, 18, 18);
            var areaRelleno = UI.Llenar(UI.Nodo(zona, "AreaRelleno"), 0, 0, 18, 18);
            var relleno = UI.Caja(areaRelleno, "Relleno", Paleta.Racionales, UI.Pildora);
            relleno.raycastTarget = false;
            UI.Llenar(relleno.rectTransform);
            var areaPerilla = UI.Llenar(UI.Nodo(zona, "AreaPerilla"), 22, 22, 0, 0);
            var perilla = UI.Caja(areaPerilla, "Perilla", Paleta.Texto, UI.Circulo);
            perilla.rectTransform.sizeDelta = new Vector2(52, 0);

            var s = zona.gameObject.AddComponent<Slider>();
            s.fillRect = relleno.rectTransform;
            s.handleRect = perilla.rectTransform;
            s.targetGraphic = perilla;
            s.minValue = 0; s.maxValue = 1;
            s.value = valor;
            void Mostrar(float v) => porcentaje.text = Mathf.RoundToInt(v * 100) + " %";
            Mostrar(valor);
            s.onValueChanged.AddListener(v => { Mostrar(v); alCambiar(v); });
            return s;
        }
    }
}
