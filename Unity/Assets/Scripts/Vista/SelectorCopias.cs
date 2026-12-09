using System;
using UnityEngine;

namespace Linea0.Vista
{
    /// <summary>
    /// Ventanita "¿Cuántas veces lo usas?" sobre un boleto repetible: botones − y +, el número elegido y Soltar.
    /// Obliga a decidir cuántos saltos antes de que el tren se mueva: así no se puede ir de a uno mirando el tren.
    /// </summary>
    public static class SelectorCopias
    {
        public static RectTransform Abrir(Transform capa, RectTransform sobre, int max, int inicial, Action<int> alSoltar, Action alCerrar)
        {
            int n = Mathf.Clamp(inicial, 1, max);
            var caja = UI.CajaConBorde(capa, "SelectorCopias", Color.white, Paleta.Naturales, 6);
            var rt = caja.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0);
            rt.sizeDelta = new Vector2(620, 190);
            // justo encima del boleto
            rt.position = sobre.TransformPoint(new Vector3(sobre.rect.center.x, sobre.rect.yMax, 0));
            rt.anchoredPosition += new Vector2(0, 14);

            var titulo = UI.Texto(rt, "¿Cuántas veces lo usas?", 34, Paleta.Texto);
            UI.Ubicar(titulo.rectTransform, new Vector2(0, 1), new Vector2(24, -14), new Vector2(500, 44), new Vector2(0, 1));
            var cerrar = UI.BotonContorno(rt, "×", 36, () => alCerrar());
            UI.Ubicar(cerrar.rt, new Vector2(1, 1), new Vector2(-12, -10), new Vector2(56, 56), new Vector2(1, 1));

            var num = UI.Texto(rt, "", 60, Paleta.Texto);
            UI.Ubicar(num.rectTransform, new Vector2(0, 0), new Vector2(190, 22), new Vector2(100, 100), new Vector2(0.5f, 0));
            void Mostrar() => num.text = "×" + n;
            var menos = UI.BotonContorno(rt, "−", 56, () => { if (n > 1) n--; Mostrar(); });
            UI.Ubicar(menos.rt, new Vector2(0, 0), new Vector2(80, 22), new Vector2(100, 100), new Vector2(0.5f, 0));
            var mas = UI.BotonContorno(rt, "+", 56, () => { if (n < max) n++; Mostrar(); });
            UI.Ubicar(mas.rt, new Vector2(0, 0), new Vector2(300, 22), new Vector2(100, 100), new Vector2(0.5f, 0));
            var soltar = UI.CrearBoton(rt, "Soltar", 44, Paleta.Racionales, () => alSoltar(n));
            UI.Ubicar(soltar.rt, new Vector2(1, 0), new Vector2(-20, 22), new Vector2(210, 100), new Vector2(1, 0));
            Mostrar();
            return rt;
        }
    }
}
