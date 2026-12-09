using System.Linq;
using System.Text;
using Linea0.Datos;
using Linea0.Vista;
using UnityEngine;
using UnityEngine.UI;

namespace Linea0.Juego
{
    /// <summary>
    /// Teclas para probar el juego rápido:
    /// F9 salta el puzzle actual sin preguntar (igual que el botón Saltar).
    /// Shift + F9 muestra u oculta un panel con los datos del puzzle: id, meta, solución, turno y puntos.
    /// El panel no bloquea los clics: se puede seguir jugando con él abierto.
    /// </summary>
    public partial class GameManager
    {
        Canvas lienzoDebug;
        Text textoDebug;

        /// <summary>Se llama en cada frame desde Update.</summary>
        void TeclasDebug()
        {
            if (Input.GetKeyDown(KeyCode.F9))
            {
                bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (shift) AlternarPanelDebug();
                else if (actual != null && !Pausado) saltar = true;
            }
            // el panel se actualiza solo, para ver cómo cambian el turno, los puntos y los intentos
            if (lienzoDebug != null) textoDebug.text = TextoDebug();
        }

        void AlternarPanelDebug()
        {
            if (lienzoDebug != null)
            {
                Destroy(lienzoDebug.gameObject);
                lienzoDebug = null;
                return;
            }
            lienzoDebug = UI.Lienzo("Depuracion", 25); // encima del juego, debajo de la pausa
            var fondo = UI.Caja(lienzoDebug.transform, "Fondo", Paleta.ConAlfa(Paleta.Texto, 0.85f));
            fondo.raycastTarget = false;
            // arriba a la izquierda, bajo la barra: tapa el diálogo y no los boletos ni los botones
            UI.Ubicar(fondo.rectTransform, new Vector2(0, 1), new Vector2(16, -96), new Vector2(820, 380), new Vector2(0, 1));
            textoDebug = UI.Texto(fondo.transform, "", 24, Color.white, TextAnchor.UpperLeft, false);
            textoDebug.raycastTarget = false;
            // tamaño fijo: con el ajuste automático, si el texto no cabe Unity no muestra nada
            textoDebug.resizeTextForBestFit = false;
            UI.Ubicar(textoDebug.rectTransform, new Vector2(0, 1), new Vector2(20, -16), new Vector2(780, 350), new Vector2(0, 1));
            textoDebug.text = TextoDebug();
        }

        string TextoDebug()
        {
            var sb = new StringBuilder();
            sb.AppendLine("DEPURACIÓN · F9 saltar · Shift+F9 cerrar");
            sb.AppendLine("Estado: " + estado + "   Modo: " + (S.conCuadrillas ? "curso" : "solo"));
            if (S.conCuadrillas)
                sb.AppendLine("Turno: " + Paleta.Letras[S.turno] + "   Puntos: " +
                              string.Join("  ", Enumerable.Range(0, Sesion.NumCuadrillas).Select(i => Paleta.Letras[i] + " " + S.puntos[i])));
            if (actual == null) { sb.Append("No hay un puzzle en juego."); return sb.ToString(); }

            var p = actual.P;
            sb.AppendLine("Puzzle " + p.id + " · " + p.Tipo + " · zona " + p.zona);
            if (!string.IsNullOrEmpty(p.meta))
                sb.AppendLine("Inicio " + UI.M(p.Inicio.ToTexto(p.UsaDecimales)) + "  →  meta " + UI.M(p.Meta.ToTexto(p.UsaDecimales)));
            sb.AppendLine("Tren (posición dibujada): " + P.tren.x.ToString("0.###"));
            if (p.Tipo == TipoPuzzle.Boletos && p.solucion != null && p.solucion.Any())
                sb.AppendLine("Solución: " + string.Join("  ", p.solucion.Select(i => UI.M(p.Todos[i].Etiqueta()))));
            if (p.alternativas != null && p.alternativas.Length > 0 && p.correcta >= 0 && p.correcta < p.alternativas.Length)
                sb.AppendLine("Correcta: " + (p.correcta + 1) + ") " + UI.M(p.alternativas[p.correcta]));
            sb.Append("Intentos: " + actual.R.intentos + "   Pistas: " + actual.R.pistas);
            return sb.ToString();
        }
    }
}
