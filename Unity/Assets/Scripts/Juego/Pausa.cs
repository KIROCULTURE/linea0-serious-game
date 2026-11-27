using System.Collections;
using Linea0.Vista;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Linea0.Juego
{
    /// <summary>
    /// Menú de pausa: botón "Menú" (o Esc) en todas las pantallas de una partida. El panel va en su propio lienzo,
    /// encima de todo, bloquea lo de atrás y detiene el tiempo.
    /// </summary>
    public partial class GameManager
    {
        bool enPartida;
        Canvas lienzoBoton, lienzoPausa;
        public bool Pausado => lienzoPausa != null;

        void EnPartida(bool v)
        {
            enPartida = v;
            if (lienzoBoton == null)
            {
                lienzoBoton = UI.Lienzo("MenuChico", 20);
                var m = UI.BotonContorno(lienzoBoton.transform, "Menú", 30, AbrirPausa);
                UI.Ubicar(m.rt, new Vector2(0, 1), new Vector2(14, -22), new Vector2(130, 60), new Vector2(0, 1));
            }
            lienzoBoton.gameObject.SetActive(v);
        }

        void TeclaPausa()
        {
            if (!enPartida || !Input.GetKeyDown(KeyCode.Escape)) return;
            if (Pausado) CerrarPausa(); else AbrirPausa();
        }

        void AbrirPausa()
        {
            if (!enPartida || Pausado) return;
            Time.timeScale = 0;
            // que Enter o Espacio no activen el último botón tocado
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            lienzoPausa = UI.Lienzo("Pausa", 30);
            var velo = UI.Caja(lienzoPausa.transform, "Velo", Paleta.ConAlfa(Paleta.Texto, 0.7f));
            UI.Llenar(velo.rectTransform);
            var caja = UI.CajaConBorde(lienzoPausa.transform, "Caja", Color.white, Paleta.Borde, 4);
            UI.Ubicar(caja.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 640));
            var t = UI.Texto(caja.transform, "Pausa", 70, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(800, 90));

            var seguir = UI.CrearBoton(caja.transform, "Seguir", 52, Paleta.Racionales, CerrarPausa);
            UI.Ubicar(seguir.rt, new Vector2(0.5f, 0.5f), new Vector2(0, 100), new Vector2(720, 120));
            bool hayViaje = actual != null;
            var otra = UI.CrearBoton(caja.transform, "Reiniciar este viaje", 52, Paleta.Enteros, ReiniciarViaje);
            UI.Ubicar(otra.rt, new Vector2(0.5f, 0.5f), new Vector2(0, -50), new Vector2(720, 120));
            if (!hayViaje) { otra.Activo = false; UI.Atenuar(otra, Paleta.Enteros, true); }
            var menu = UI.CrearBoton(caja.transform, "Menú principal", 52, Paleta.Texto, MenuPrincipal);
            UI.Ubicar(menu.rt, new Vector2(0.5f, 0.5f), new Vector2(0, -200), new Vector2(720, 120));
        }

        void CerrarPausa()
        {
            if (lienzoPausa != null) Destroy(lienzoPausa.gameObject);
            lienzoPausa = null;
            Time.timeScale = 1;
        }

        void ReiniciarViaje()
        {
            if (actual == null) return;
            reiniciar = true;
            CerrarPausa();
        }

        void MenuPrincipal()
        {
            CerrarPausa();
            StopAllCoroutines();
            UI.Limpiar(P.overlay);
            Linea0.Sala.Guia.EnPantalla = false;
            actual = null; ayudaAbierta = false; reiniciar = false; saltar = false;
            fallasPuzzle = 0;
            P.LimpiarPuzzle();
            StartCoroutine(Menu());
        }

        /// <summary>Prueba automática (-auto -pausa): usa los tres botones durante una partida.</summary>
        IEnumerator ProbarPausa()
        {
            IEnumerator Esperar(string id)
            {
                while (PuzzleActual != id) yield return null;
                yield return new WaitForSecondsRealtime(1.2f);
                AbrirPausa();
                Debug.Log("Pausa en " + id);
                Captura("pausa_" + id);
                yield return new WaitForSecondsRealtime(1f);
            }
            yield return Esperar("1.2");
            CerrarPausa();
            yield return Esperar("2.1");
            ReiniciarViaje();
            yield return Esperar("3.1");
            Debug.Log("Pausa: menu principal");
            MenuPrincipal();
        }
    }
}
