using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Linea0.Datos;
using Linea0.Puzzles;
using Linea0.Sala;
using Linea0.Vista;
using UnityEngine;
using UnityEngine.UI;

namespace Linea0.Juego
{
    public enum Estado { Menu, Cuadrillas, ControlEntrada, AnuncioZona, Puzzle, CambioMaquinista, ControlSalida, Final }

    public class Opciones
    {
        public bool apuesta = true;
        public bool proyector = true;
        public bool guias = true;
    }

    /// <summary>Máquina de estados del juego: Menú → Cuadrillas → Control de entrada → zonas → Control de salida → Final.</summary>
    public partial class GameManager : MonoBehaviour
    {
        public Pantalla P;
        public Sesion S = new Sesion();
        public Opciones opciones = new Opciones();
        public Estado estado;
        public bool auto;
        public bool fallar;   // prueba automática: equivocarse al primer intento
        bool demoArg;
        public bool tunelAbierto;
        public int fallasPuzzle;
        bool saltar;
        string dirCapturas;
        PuzzleBase actual;
        bool reiniciar;
        public string PuzzleActual => actual?.P.id;
        bool soloElegido;

        static readonly HashSet<TipoPuzzle> Implementados = new HashSet<TipoPuzzle>
        {
            TipoPuzzle.Boletos, TipoPuzzle.Contar, TipoPuzzle.Repartir, TipoPuzzle.SinVia, TipoPuzzle.Divisor,
            TipoPuzzle.Lupa, TipoPuzzle.Compas, TipoPuzzle.Jerarquia, TipoPuzzle.Serpiente, TipoPuzzle.ContarSaltos,
            TipoPuzzle.Rueda, TipoPuzzle.Clasificar, TipoPuzzle.SinNombre
        };

        void Start()
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-auto") auto = true;
                if (args[i] == "-fallar") fallar = true;
                if (args[i] == "-demo") demoArg = true;
                if (args[i] == "-solo") soloElegido = true;
                if (args[i] == "-capturas" && i + 1 < args.Length) { dirCapturas = args[i + 1]; Directory.CreateDirectory(dirCapturas); }
            }
            opciones.guias = auto || PlayerPrefs.GetInt("linea0_guias", 1) == 1;
            UI.AsegurarEventSystem();
            P = Pantalla.Crear();
            P.pista.button.onClick.AddListener(Pista);
            P.ayuda.button.onClick.AddListener(() => { if (actual != null && !Linea0.Sala.Guia.EnPantalla && !ayudaAbierta) StartCoroutine(Ayuda()); });
            P.saltar.button.onClick.AddListener(() => StartCoroutine(ConfirmarSaltar()));
            P.MostrarJuego(false);
            int za = Array.IndexOf(args, "-zona");
            if (auto && za >= 0) StartCoroutine(Partida(new List<int> { int.Parse(args[za + 1]) }, false, false));
            else if (auto && demoArg) StartCoroutine(Partida(new List<int> { 2 }, false, true, new HashSet<int> { 2 }));
            else if (auto || PlayerPrefs.GetInt(Abierto, 0) == 0) StartCoroutine(PrimeraVez());
            else StartCoroutine(Menu());
            if (auto && Array.IndexOf(args, "-pausa") >= 0) StartCoroutine(ProbarPausa());
        }

        bool eraCompleta = true;

        /// <summary>Una ventana más grande que la pantalla corta el reloj y la vía: se achica al 80 % del monitor.</summary>
        void AjustarVentana()
        {
            if (Screen.fullScreen || dirCapturas != null) return; // las pruebas eligen su tamaño
            int dw = Display.main.systemWidth, dh = Display.main.systemHeight;
            if (Screen.width <= dw * 0.92f && Screen.height <= dh * 0.85f) return;
            int h = (int)(dh * 0.8f), w = h * 16 / 9;
            if (w > dw * 0.92f) { w = (int)(dw * 0.92f); h = w * 9 / 16; }
            Screen.SetResolution(w, h, FullScreenMode.Windowed);
        }

        void Update()
        {
            TeclaPausa();
            TeclasDebug(); // F9 y Shift+F9 (Depuracion.cs)
            // música de fondo: callada en el menú principal, más baja con una guía o la pausa
            Sonido.Musica(Linea0.Sala.Guia.EnPantalla || Pausado, !enPartida);
            if (Screen.fullScreen != eraCompleta) { eraCompleta = Screen.fullScreen; AjustarVentana(); }
            // la pista parpadea tras 2 fallas
            if (P != null && P.pista != null)
            {
                bool parpadea = fallasPuzzle >= 2 && estado == Estado.Puzzle;
                P.pista.fondo.color = parpadea && Mathf.Repeat(Time.time, 0.8f) < 0.4f ? Paleta.Sol : Color.white;
            }
        }

        public void Captura(string nombre)
        {
            if (dirCapturas == null) return;
            ScreenCapture.CaptureScreenshot(Path.Combine(dirCapturas, nombre.Replace('.', '_') + ".png"));
        }

        // ------------------------------------------------------------------ primera vez

        const string Abierto = "linea0_f3_abierto";

        /// <summary>La primera vez el juego parte en 0.1; después de 0.2 se elige cómo jugar (GDD 13.4).</summary>
        IEnumerator PrimeraVez()
        {
            if (!auto) { PlayerPrefs.SetInt(Abierto, 1); PlayerPrefs.Save(); }
            S = new Sesion { conCuadrillas = false };
            Linea0.Sala.Guia.NuevaPartida();
            tunelAbierto = false;
            EnPartida(true);
            P.MostrarJuego(true);
            var zona = CargadorNiveles.Zona(0);
            P.Zona(zona.nombre, Paleta.Hex(zona.color), zona.hora, 0);
            Marcador.Refrescar(P, S);
            Coleccion(0, false);
            foreach (var p in PuzzlesDe(0, true)) yield return JugarPuzzle(p);

            var raiz = PantallaCompleta("ComoVanAJugar");
            var t = UI.Texto(raiz, "¿Cómo van a jugar?", 90, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 260), new Vector2(1400, 130));
            string elegido = null;
            BotonCamino(raiz, "Con el curso", "Profe con proyector · 4 grupos", Paleta.Enteros, new Vector2(-340, -40), () => elegido = "curso");
            BotonCamino(raiz, "Solo", "A tu ritmo", Paleta.Racionales, new Vector2(340, -40), () => elegido = "solo");
            Captura("como_van_a_jugar");
            if (auto) { yield return Ease.Pausa(0.6f); elegido = soloElegido ? "solo" : "curso"; }
            while (elegido == null) yield return null;
            Destroy(raiz.gameObject);
            soloElegido = elegido == "solo";
            yield return Partida(Enumerable.Range(1, CargadorNiveles.Datos.zonas.Length - 1).ToList(), true, false);
        }

        // ------------------------------------------------------------------ colección de boletos

        /// <summary>Boletos ganados antes de la zona z; con 'conLaZona', también el de esa zona.</summary>
        void Coleccion(int z, bool conLaZona)
        {
            coleccion.Clear();
            foreach (var zona in CargadorNiveles.Datos.zonas)
                if ((zona.numero < z || (conLaZona && zona.numero == z)) && !string.IsNullOrEmpty(zona.boletoNuevo))
                    foreach (var b in zona.boletoNuevo.Split('|')) coleccion.Add((b, Paleta.Hex(zona.color)));
            DibujarColeccion();
        }

        readonly List<(string, Color)> coleccion = new List<(string, Color)>();

        void DibujarColeccion()
        {
            UI.Limpiar(P.coleccion);
            float x = 0;
            for (int i = coleccion.Count - 1; i >= 0; i--)
            {
                var (texto, c) = coleccion[i];
                if (texto.Contains("saltos")) texto = "3×4";
                float w = Mathf.Max(64, texto.Length * 13 + 22);
                var caja = UI.Caja(P.coleccion, "Boleto", c);
                caja.raycastTarget = false;
                UI.Ubicar(caja.rectTransform, new Vector2(1, 0.5f), new Vector2(-x, 0), new Vector2(w, 64), new Vector2(1, 0.5f));
                var t = UI.Texto(caja.transform, UI.M(texto), 30, Paleta.TextoSobre(c));
                UI.Llenar(t.rectTransform, 8, 8, 2, 2);
                x += w + 10;
            }
        }

        /// <summary>El boleto nuevo aparece grande y vuela a la colección.</summary>
        public IEnumerator BoletoNuevo(string texto, Color c, bool guardar = true)
        {
            Sonido.Nuevo();
            var caja = UI.Caja(P.overlay, "BoletoNuevo", c);
            caja.raycastTarget = false;
            var rt = UI.Ubicar(caja.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 260));
            var t = UI.Texto(caja.transform, "Nuevo: " + UI.M(texto), 90, Paleta.TextoSobre(c));
            UI.Llenar(t.rectTransform, 30, 30, 20, 20);
            Captura("nuevo_" + texto.Replace("/", "_"));
            yield return Ease.Pausa(auto ? 0.4f : 1.6f);
            Vector3 desde = rt.position, hasta = P.coleccion.position;
            yield return Ease.Durante(0.6f, k =>
            {
                rt.position = Vector3.Lerp(desde, hasta, Ease.SuaveInOut(k));
                rt.localScale = Vector3.one * Mathf.Lerp(1, 0.2f, k);
            });
            Destroy(caja.gameObject);
            if (guardar) coleccion.Add((texto, c));
            DibujarColeccion();
        }

        // ------------------------------------------------------------------ pantallas de menú

        RectTransform PantallaCompleta(string nombre)
        {
            var raiz = UI.Llenar(UI.Nodo(P.overlay, nombre));
            var f = UI.Caja(raiz, "Fondo", Paleta.Cielo); UI.Llenar(f.rectTransform);
            return raiz;
        }

        UI.Boton BotonMenu(Transform padre, string texto, float y, Action a, bool proximamente = false)
        {
            var b = UI.CrearBoton(padre, proximamente ? texto + " · Próximamente" : texto, 50, proximamente ? Paleta.Borde : Paleta.Texto, () => { if (!proximamente) a(); });
            UI.Ubicar(b.rt, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(720, 104));
            if (proximamente) b.texto.color = Paleta.Gris;
            return b;
        }

        IEnumerator Menu()
        {
            estado = Estado.Menu;
            EnPartida(false);
            P.MostrarJuego(false);
            UI.Limpiar(P.overlay);
            var raiz = PantallaCompleta("Menu");
            // vía decorativa
            for (int i = 0; i < 4; i++)
            {
                var l = UI.Caja(raiz, "Linea", new[] { Paleta.Naturales, Paleta.Enteros, Paleta.Racionales, Paleta.Irracionales }[i], UI.Pildora);
                UI.Ubicar(l.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250 - i * 20), new Vector2(900 - i * 120, 12));
            }
            // el título va más arriba que antes para que las líneas de colores no le toquen las letras
            var t = UI.Texto(raiz, "Línea 0", 140, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -105), new Vector2(1200, 170));
            var st = UI.Texto(raiz, "Inauguración de la línea más nueva de Santiago", 40, Paleta.Via, TextAnchor.MiddleCenter, false);
            UI.Ubicar(st.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -360), new Vector2(1400, 60));
            string elegido = null;
            // dos caminos (GDD 12.3)
            BotonCamino(raiz, "Jugar con el curso", "Profe con proyector · 4 cuadrillas · 45 min", Paleta.Enteros, new Vector2(-340, -20), () => elegido = "curso");
            BotonCamino(raiz, "Jugar solo", "A tu ritmo · unos 30 min", Paleta.Racionales, new Vector2(340, -20), () => elegido = "solo");
            string[] chicos = { "Para el profe", "Modo demo", "Elegir zona", "Opciones" };
            string[] claves = { "profe", "demo", "zona", "opciones" };
            for (int i = 0; i < 4; i++)
            {
                string k = claves[i];
                var b = UI.BotonContorno(raiz, chicos[i], 36, () => elegido = k);
                UI.Ubicar(b.rt, new Vector2(0.5f, 0.5f), new Vector2(-495 + i * 330, -240), new Vector2(310, 84));
            }
            var salir = UI.CrearBoton(raiz, "Salir", 32, Color.white, Application.Quit, Paleta.Gris);
            UI.Ubicar(salir.rt, new Vector2(0.5f, 0.5f), new Vector2(0, -340), new Vector2(200, 64));
            var cred = UI.Texto(raiz, Creditos, 28, Paleta.Via, TextAnchor.MiddleCenter, false);
            UI.Ubicar(cred.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(1600, 40));
            Captura("menu");
            if (auto) { yield return null; yield return null; Destroy(raiz.gameObject); yield return ParaElProfe(false); elegido = soloElegido ? "solo" : "curso"; }
            while (elegido == null) yield return null;
            if (raiz != null) Destroy(raiz.gameObject);
            if (elegido == "curso") { soloElegido = false; yield return Partida(Enumerable.Range(0, CargadorNiveles.Datos.zonas.Length).ToList(), true, false); }
            else if (elegido == "solo") { soloElegido = true; yield return Partida(Enumerable.Range(0, CargadorNiveles.Datos.zonas.Length).ToList(), true, false); }
            else if (elegido == "profe") yield return ParaElProfe();
            else if (elegido == "zona") yield return ElegirZona();
            else if (elegido == "opciones") yield return MenuOpciones();
            else if (elegido == "demo") { soloElegido = false; yield return Partida(new List<int> { 2 }, false, true, new HashSet<int> { 2 }); }
        }

        /// <summary>Pantalla "Para el profe" (GDD 12.8): una sola pantalla, sin scroll.</summary>
        IEnumerator ParaElProfe(bool volverAlMenu = true)
        {
            var raiz = PantallaCompleta("ParaElProfe");
            var t = UI.Texto(raiz, "Para el profe", 80, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(1200, 100));
            string[,] filas =
            {
                { "Qué enseña", "Naturales a reales. 1° medio, Unidad 1, OA 1." },
                { "Cuánto dura", "Unos 25 minutos de juego en un bloque de 45." },
                { "Cómo se juega en sala", "4 grupos se turnan. En la vía tapada votan todos." },
                { "Qué mide", "6 preguntas al inicio y al final, más un reporte." },
                { "Si algo se traba", "\"Saltar\" pasa de puzzle y \"?\" explica el actual." }
            };
            for (int i = 0; i < filas.GetLength(0); i++)
            {
                float y = -190 - i * 125;
                var k = UI.Texto(raiz, filas[i, 0], 36, Paleta.Enteros, TextAnchor.UpperRight);
                UI.Ubicar(k.rectTransform, new Vector2(0.5f, 1), new Vector2(-560, y), new Vector2(440, 100), new Vector2(0.5f, 1));
                var v = UI.Texto(raiz, filas[i, 1], 32, Paleta.Texto, TextAnchor.UpperLeft, false);
                UI.Ubicar(v.rectTransform, new Vector2(0.5f, 1), new Vector2(-300, y), new Vector2(1180, 110), new Vector2(0, 1));
            }
            var hoja = UI.CrearBoton(raiz, "Abrir la hoja para imprimir", 40, Paleta.Racionales, () =>
                Application.OpenURL("file:///" + Path.Combine(Application.streamingAssetsPath, "Linea0_Hoja_de_cuadrilla.pdf").Replace('\\', '/')));
            UI.Ubicar(hoja.rt, new Vector2(0.5f, 0), new Vector2(-430, 150), new Vector2(560, 100));
            bool listo = false, verTutorial = false;
            var tut = UI.BotonContorno(raiz, "Ver tutorial", 40, () => verTutorial = true);
            UI.Ubicar(tut.rt, new Vector2(0.5f, 0), new Vector2(40, 150), new Vector2(340, 100));
            var volver = UI.BotonContorno(raiz, "Volver", 40, () => listo = true);
            UI.Ubicar(volver.rt, new Vector2(0.5f, 0), new Vector2(420, 150), new Vector2(300, 100));
            var cred = UI.Texto(raiz, Creditos, 28, Paleta.Via, TextAnchor.MiddleCenter, false);
            UI.Ubicar(cred.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(1600, 40));
            Captura("para_el_profe");
            if (auto) { yield return null; yield return null; listo = true; }
            while (!listo)
            {
                // el tutorial del modo elegido (el del curso si no se ha elegido ninguno)
                if (verTutorial) { verTutorial = false; yield return Linea0.Sala.ComoJugar.Tutorial(this, soloElegido ? "solo" : "curso"); }
                yield return null;
            }
            Destroy(raiz.gameObject);
            if (volverAlMenu) yield return Menu();
        }

        public const string Creditos ="Grupo BulletHelp: Darío Valdebenito, Bastián Allendes y Alejandro Gómez";

        /// <summary>Botón grande del menú con una línea de detalle debajo.</summary>
        void BotonCamino(RectTransform padre, string titulo, string detalle, Color col, Vector2 pos, Action a)
        {
            var b = UI.CrearBoton(padre, titulo, 56, col, () => a());
            b.fondo.sprite = UI.Cuadrado; b.fondo.type = Image.Type.Simple;
            UI.Ubicar(b.rt, new Vector2(0.5f, 0.5f), pos, new Vector2(620, 210));
            UI.Ubicar(b.texto.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(580, 80));
            var d = UI.Texto(b.rt, detalle, 28, Paleta.TextoSobre(col), TextAnchor.MiddleCenter, false);
            UI.Ubicar(d.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(580, 50));
        }

        IEnumerator MenuOpciones()
        {
            var raiz = PantallaCompleta("Opciones");
            var t = UI.Texto(raiz, "Opciones", 90, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(1000, 120));
            bool listo = false;
            // "Apuesta del andén" salió de aquí: con una sola mecánica ya no se usa (opciones.apuesta queda en Sí)
            UI.Boton bC = null, bP = null, bF = null;
            void Refrescar()
            {
                bC.texto.text = "Guías: " + (opciones.guias ? "Sí" : "No");
                bP.texto.text = "Modo proyector: " + (opciones.proyector ? "Sí" : "No");
                bF.texto.text = "Pantalla completa: " + (Screen.fullScreen ? "Sí" : "No") + "  (Alt+Enter)";
                P.escalador.referenceResolution = opciones.proyector ? new Vector2(1920, 1080) : new Vector2(2200, 1238);
            }
            bC = BotonMenu(raiz, "", 210, () => { opciones.guias = !opciones.guias; PlayerPrefs.SetInt("linea0_guias", opciones.guias ? 1 : 0); Refrescar(); });
            // volumen con barras: se arrastran de 0 % (apagado) a 100 %
            BarraVolumen.Crear(raiz, "Música", 100, Sonido.VolumenMusica, v => Sonido.VolumenMusica = v);
            BarraVolumen.Crear(raiz, "Efectos", -10, Sonido.VolumenEfectos, v => Sonido.VolumenEfectos = v);
            bP = BotonMenu(raiz, "", -120, () => { opciones.proyector = !opciones.proyector; Refrescar(); });
            bF = BotonMenu(raiz, "", -230, () => { Screen.fullScreen = !Screen.fullScreen; StartCoroutine(RefrescarLuego(Refrescar)); });
            foreach (var b in new[] { bC, bP, bF }) b.rt.sizeDelta = new Vector2(1000, 96);
            var bO = BotonMenu(raiz, "Volver a mostrar las guías", -340, () => { Linea0.Sala.Guia.Olvidar(); });
            bO.rt.sizeDelta = new Vector2(1000, 96);
            BotonMenu(raiz, "Volver", -450, () => listo = true);
            Refrescar();
            while (!listo) yield return null;
            Destroy(raiz.gameObject);
            yield return Menu();
        }

        IEnumerator RefrescarLuego(Action a) { yield return null; yield return null; a(); }

        List<Puzzle> PuzzlesDe(int zona, bool refuerzo) =>
            CargadorNiveles.PuzzlesDeZona(zona, refuerzo).Where(p => Implementados.Contains(p.Tipo)).ToList();

        IEnumerator ElegirZona()
        {
            var raiz = PantallaCompleta("ElegirZona");
            var t = UI.Texto(raiz, "Elegir zona", 80, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(1000, 110));
            int elegida = -1; bool volver = false;
            for (int z = 0; z < CargadorNiveles.Datos.zonas.Length; z++)
            {
                int zz = z;
                var zona = CargadorNiveles.Zona(z);
                bool hay = PuzzlesDe(z, true).Count > 0;
                var col = Paleta.Hex(zona.color);
                string txt = "Zona " + z + " · " + zona.nombre + (string.IsNullOrEmpty(zona.conjunto) ? "" : " · " + zona.conjunto);
                var b = UI.CrearBoton(raiz, txt, 40, hay ? col : Paleta.Borde, () => { if (hay) elegida = zz; });
                UI.Ubicar(b.rt, new Vector2(0.5f, 1), new Vector2(0, -230 - z * 98), new Vector2(1100, 84));
                if (!hay) b.texto.text = txt + " · Próximamente";
            }
            // "Con refuerzo" salió de aquí: con el contenido de una sola mecánica todos los puzzles son esenciales
            UI.Boton bM = null;
            bM = UI.BotonContorno(raiz, soloElegido ? "Modo: Solo" : "Modo: Con el curso", 36, () => { soloElegido = !soloElegido; bM.texto.text = soloElegido ? "Modo: Solo" : "Modo: Con el curso"; });
            UI.Ubicar(bM.rt, new Vector2(0.5f, 0), new Vector2(-260, 70), new Vector2(440, 96));
            var bv = UI.BotonContorno(raiz, "Volver", 40, () => volver = true);
            UI.Ubicar(bv.rt, new Vector2(0.5f, 0), new Vector2(260, 70), new Vector2(440, 96));
            while (elegida < 0 && !volver) yield return null;
            Destroy(raiz.gameObject);
            if (volver) { yield return Menu(); yield break; }
            yield return Partida(new List<int> { elegida }, false, false, null);
        }

        // ------------------------------------------------------------------ partida

        IEnumerator Partida(List<int> zonas, bool conControles, bool demo, HashSet<int> forzadas = null)
        {
            EnPartida(true);
            S = new Sesion { conCuadrillas = !soloElegido };
            Linea0.Sala.Guia.NuevaPartida();
            if (forzadas != null) S.refuerzoForzado = forzadas;
            tunelAbierto = zonas[0] > 2;
            if (demo) { S.conCuadrillas = true; S.CargarEjemplo(); }
            else if (S.conCuadrillas) yield return Cuadrillas();
            S.PrimerTurno();
            if (conControles)
            {
                // "Antes de empezar": una vez por modo, después de las cuadrillas y antes del control
                string modoTutorial = S.conCuadrillas ? "curso" : "solo";
                if (auto || (opciones.guias && !Linea0.Sala.ComoJugar.TutorialVisto(modoTutorial))) yield return Linea0.Sala.ComoJugar.Tutorial(this, modoTutorial);
                estado = Estado.ControlEntrada;
                yield return Pantallas.Control(this, false);
            }
            for (int i = 0; i < zonas.Count; i++)
            {
                int z = zonas[i];
                bool refuerzo = S.ConRefuerzo(z);
                var lista = PuzzlesDe(z, refuerzo);
                if (lista.Count == 0) continue;
                if (refuerzo && lista.Any(p => !p.esencial)) S.zonasJugadasConRefuerzo.Add(z);
                yield return AnuncioZona(z);
                foreach (var p in lista)
                {
                    yield return JugarPuzzle(p);
                    S.SiguienteTurno();
                }
                var cierre = CargadorNiveles.Zona(z);
                if (!string.IsNullOrEmpty(cierre.resumen)) yield return Pantallas.ResumenZona(this, cierre);
                if (i < zonas.Count - 1 && S.conCuadrillas)
                {
                    estado = Estado.CambioMaquinista;
                    yield return Pantallas.CambioMaquinista(this, "Zona " + zonas[i + 1]);
                }
            }
            if (conControles) { estado = Estado.ControlSalida; P.MostrarJuego(false); yield return Pantallas.Control(this, true); }
            yield return Final();
            if (auto) { Application.Quit(); yield break; }
            yield return Menu();
        }

        IEnumerator Cuadrillas()
        {
            estado = Estado.Cuadrillas;
            var raiz = PantallaCompleta("Cuadrillas");
            var t = UI.Texto(raiz, "Armen 4 grupos", 80, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(1400, 110));
            var d = UI.Texto(raiz, "▲ Formen 4 grupos\n● En cada viaje juega un grupo\n■ Al final de cada zona votan todos", 38, Paleta.Via, TextAnchor.MiddleCenter, false);
            UI.Ubicar(d.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -255), new Vector2(1600, 170));
            var botones = new List<UI.Boton>();
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                var b = UI.CrearBoton(raiz, "", 60, Color.white, null);
                UI.Ubicar(b.rt, new Vector2(0.5f, 0.5f), new Vector2(-570 + i * 380, -60), new Vector2(340, 300));
                b.fondo.sprite = UI.Cuadrado; b.fondo.type = Image.Type.Simple;
                var f = UI.Forma(b.rt, i, Paleta.Cuadrillas[i], 120);
                UI.Ubicar(f.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 40), f.rectTransform.sizeDelta);
                b.texto.text = "Cuadrilla " + Paleta.Letras[i];
                b.texto.color = Paleta.Texto;
                UI.Ubicar(b.texto.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(320, 70));
                b.button.onClick.AddListener(() =>
                {
                    if (S.activas[k] && S.CuantasActivas <= 2) return;
                    S.activas[k] = !S.activas[k];
                    b.fondo.color = S.activas[k] ? Color.white : Paleta.ConAlfa(Color.white, 0.3f);
                    f.color = S.activas[k] ? Paleta.Cuadrillas[k] : Paleta.Borde;
                });
                botones.Add(b);
            }
            bool listo = false;
            var e = UI.CrearBoton(raiz, "Empezar", 56, Paleta.Texto, () => listo = true);
            UI.Ubicar(e.rt, new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(460, 120));
            Captura("cuadrillas");
            if (auto) { yield return Ease.Pausa(0.6f); listo = true; }
            while (!listo) yield return null;
            Destroy(raiz.gameObject);
        }

        IEnumerator AnuncioZona(int z)
        {
            estado = Estado.AnuncioZona;
            var zona = CargadorNiveles.Zona(z);
            var col = Paleta.Hex(zona.color);
            P.MostrarJuego(true);
            P.LimpiarPuzzle();
            P.Zona("Zona " + z + " · " + zona.nombre, col, zona.hora, z);
            Marcador.Refrescar(P, S);
            MostrarPrioridad(false);
            // en las zonas con choque el boleto aparece recién al pasarse
            bool conChoque = PuzzlesDe(z, true).Any(x => x.manoChoque != null && x.manoChoque.Length > 0);
            bool tarjeta = !conChoque && !string.IsNullOrEmpty(zona.boletoNuevo);
            Coleccion(z, !conChoque);
            P.Dialogo("Central", zona.anuncio, Color.white);
            P.via.zona = z;
            P.via.tunel = z >= 3 || (z == 2 && tunelAbierto);
            P.via.Rango(z >= 2 ? -3 : 0, 6);
            P.tren.Poner(Linea0.Matematica.Racional.Cero);
            var v = P.Ventana(new Vector2(1300, 520));
            var caja = v.GetChild(1);
            var pill = UI.Caja(caja, "Pill", col, UI.Pildora);
            UI.Ubicar(pill.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(980, 100));
            var t = UI.Texto(pill.transform, ("Zona " + z + " · " + zona.nombre).ToUpperInvariant(), 52, Paleta.TextoSobre(col));
            UI.Llenar(t.rectTransform, 20, 20, 4, 4);
            var c = UI.Texto(caja, (string.IsNullOrEmpty(zona.conjunto) ? "" : zona.conjunto + " · ") + zona.hora, 46, Paleta.Via);
            UI.Ubicar(c.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -200), new Vector2(1200, 70));
            var a = UI.Texto(caja, tarjeta ? zona.boletoNuevoTexto : zona.anuncio, 40, Paleta.Texto, TextAnchor.MiddleCenter, false);
            UI.Ubicar(a.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, tarjeta ? -78 : -50), new Vector2(1200, tarjeta ? 60 : 110));
            if (tarjeta)
            {
                c.text = "";
                var bn = UI.Caja(caja, "Boleto", col);
                UI.Ubicar(bn.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 15), new Vector2(900, 110));
                var tb = UI.Texto(bn.transform, "Nuevo: " + UI.M(zona.boletoNuevo), zona.boletoNuevo.Length > 8 ? 58 : 72, Paleta.TextoSobre(col));
                UI.Llenar(tb.rectTransform, 20, 20, 8, 8);
            }
            var s = new Senal();
            var b = UI.CrearBoton(caja, "Empezar", 50, Paleta.Texto, () => s.Dar());
            UI.Ubicar(b.rt, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(360, 100));
            Captura("zona" + z);
            if (auto) s.Dar();
            yield return s.Esperar();
            Destroy(v.gameObject);
        }

        void MostrarPrioridad(bool v)
        {
            var r = P.letreroPrioridad;
            r.gameObject.SetActive(v);
            if (!v || r.childCount > 0) return;
            UI.Ubicar(r, new Vector2(1, 1), new Vector2(-20, -Pantalla.AltoBarra - 14), new Vector2(270, 136), new Vector2(1, 1));
            var c = UI.Caja(r, "Fondo", Paleta.Texto); UI.Llenar(c.rectTransform);
            var t = UI.Texto(r, "PRIORIDAD\n1° ( )\n2° × :   3° + −", 30, Color.white);
            UI.Llenar(t.rectTransform, 8, 8, 6, 6);
        }

        PuzzleBase Crear(Puzzle p)
        {
            switch (p.Tipo)
            {
                case TipoPuzzle.Boletos: return new PuzzleBoletos();
                case TipoPuzzle.Contar: return new PuzzleContar();
                case TipoPuzzle.Repartir: return new PuzzleRepartir();
                case TipoPuzzle.SinVia: return new PuzzleSinVia();
                case TipoPuzzle.Divisor: return new PuzzleDivisor();
                case TipoPuzzle.Lupa: return new PuzzleLupa();
                case TipoPuzzle.Compas: return new PuzzleCompas();
                case TipoPuzzle.Jerarquia: return new PuzzleJerarquia();
                case TipoPuzzle.Serpiente: return new PuzzleSerpiente();
                case TipoPuzzle.ContarSaltos: return new PuzzleContarSaltos();
                case TipoPuzzle.Rueda: return new PuzzleRueda();
                case TipoPuzzle.Clasificar: return new PuzzleClasificar();
                case TipoPuzzle.SinNombre: return new PuzzleSinNombre();
            }
            return null;
        }

        IEnumerator JugarPuzzle(Puzzle p)
        {
            estado = Estado.Puzzle;
            P.LimpiarPuzzle();
            Marcador.Refrescar(P, S);
            Debug.Log("Puzzle " + p.id);
            bool tunelAntes = tunelAbierto;
            var puntosAntes = (int[])S.puntos.Clone();
            var coleccionAntes = coleccion.ToArray();
            var pz = Crear(p);
            pz.G = this; pz.P = p; pz.R = S.Registro(p.id, p.zona);
            actual = pz;
            fallasPuzzle = 0;
            pistaNivel = 0;
            saltar = false;
            if (EsSinNombre(p)) P.Zona("Estación sin nombre", Paleta.Irracionales, "18:15", 5);
            bool fin = false;
            Coroutine c = null;
            IEnumerator Envolver() { yield return Corrutinas.Plano(pz.Jugar()); fin = true; }
            c = StartCoroutine(Corrutinas.Plano(Envolver()));
            if (auto && fallar) { Pista(); Pista(); Pista(); }
            if (auto && (p.id == "2.3" || (fallar && p.id == "1.4" && !probadoVer))) StartCoroutine(Ayuda()); // prueba del botón "?"
            float t0 = Time.time;
            while (!fin && !saltar && !reiniciar)
            {
                // prueba automática de Saltar: un puzzle común y uno con zoom de lupa
                if (auto && fallar && (p.id == "1.3" || p.id == "4.2") && Time.time - t0 > 2.5f) saltar = true;
                yield return null;
            }
            foreach (var e in pz.extras) if (e != null) StopCoroutine(e);
            if (reiniciar)
            {
                // "Ver cómo se hace" y "Reiniciar este viaje": el mismo puzzle vuelve a empezar
                StopCoroutine(c);
                reiniciar = false;
                ayudaAbierta = false;
                tunelAbierto = tunelAntes;
                S.puntos = puntosAntes;
                S.registros.Remove(pz.R);
                coleccion.Clear(); coleccion.AddRange(coleccionAntes);
                DibujarColeccion();
                for (int i = P.overlay.childCount - 1; i >= 0; i--) Destroy(P.overlay.GetChild(i).gameObject);
                Linea0.Sala.Guia.EnPantalla = false;
                actual = null;
                yield return JugarPuzzle(p);
                yield break;
            }
            if (!fin)
            {
                StopCoroutine(c);
                pz.R.saltado = true;
                for (int i = P.overlay.childCount - 1; i >= 0; i--) Destroy(P.overlay.GetChild(i).gameObject);
                Linea0.Sala.Guia.EnPantalla = false;
                if (p.guion == "choque") tunelAbierto = true;
            }
            actual = null;
            P.LimpiarPuzzle();
            if (EsSinNombre(p)) { coleccion.Add(("ℝ", Paleta.Irracionales)); DibujarColeccion(); }
        }

        bool ayudaAbierta, probadoVer;

        /// <summary>La Estación sin nombre (√2). El mismo tipo de puzzle sirve para 1/3 = 0,333…,
        /// pero ese es racional: no cambia el nombre de la zona ni gana ℝ.</summary>
        static bool EsSinNombre(Puzzle p) => p.Tipo == TipoPuzzle.SinNombre && !p.Meta.EsRacional;

        static readonly Dictionary<TipoPuzzle, string> ComoSeUsa = new Dictionary<TipoPuzzle, string>
        {
            { TipoPuzzle.Boletos, "Arrastra un boleto a la vía. Si tiene ×, elige cuántas veces. Para volver, sácalo." },
            { TipoPuzzle.Contar, "Toca a cada pasajero. El número que aparece es cuántos van." },
            { TipoPuzzle.Repartir, "Toca los pasajeros: suben por turno a cada vagón." },
            { TipoPuzzle.Divisor, "Elige en cuántas partes iguales se corta el tramo y cuántas avanza el tren. Después frena." },
            { TipoPuzzle.Lupa, "Toca la lupa y un tramo para hacer zoom. Cada zoom agrega una cifra después de la coma." },
            { TipoPuzzle.ContarSaltos, "Elige cuántos saltos del tamaño indicado caben en el tramo." },
            { TipoPuzzle.SinVia, "Resuelve la cuenta y elige la alternativa. Después el tren comprueba." },
            { TipoPuzzle.Compas, "Arrastra la punta de la diagonal hasta acostarla sobre la vía." },
            { TipoPuzzle.Rueda, "Haz rodar la rueda una vuelta y frena donde quedó el punto rojo." },
            { TipoPuzzle.Clasificar, "Arrastra cada número a la línea más chica que lo contiene." },
            { TipoPuzzle.Jerarquia, "Toca los vagones en el orden en que parten: ( ), después × :, después + −." },
            { TipoPuzzle.Serpiente, "Predice dónde termina. El tren hace cada paso en orden." },
            { TipoPuzzle.SinNombre, "Toca el boleto para acercarte a la estación." }
        };

        /// <summary>Botón "?" (GDD 12.7): qué hay que lograr y cómo se usa la herramienta. No cuenta como pista.</summary>
        IEnumerator Ayuda()
        {
            var p = actual.P;
            ayudaAbierta = true;
            var v = P.Ventana(new Vector2(1400, 560));
            var caja = v.GetChild(1);
            var t = UI.Texto(caja, "¿Qué hay que hacer?", 56, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(1300, 70));
            string meta = string.IsNullOrEmpty(p.meta) ? "" : "  ·  Destino: " + (!string.IsNullOrEmpty(p.letreroMeta) ? p.letreroMeta : UI.M(p.Meta.ToTexto(p.UsaDecimales)));
            string[,] filas = { { "Lo que hay que lograr", "\"" + p.frasePedido + "\"" + meta }, { "Cómo se usa", ComoSeUsa[p.Tipo] } };
            for (int i = 0; i < 2; i++)
            {
                var k = UI.Texto(caja, filas[i, 0], 30, Paleta.Enteros, TextAnchor.UpperLeft);
                UI.Ubicar(k.rectTransform, new Vector2(0.5f, 1), new Vector2(-620, -140 - i * 150), new Vector2(1240, 40), new Vector2(0, 1));
                var x = UI.Texto(caja, filas[i, 1], 38, Paleta.Texto, TextAnchor.UpperLeft, false);
                UI.Ubicar(x.rectTransform, new Vector2(0.5f, 1), new Vector2(-620, -185 - i * 150), new Vector2(1240, 100), new Vector2(0, 1));
            }
            bool cerrar = false, ver = false, palabras = false;
            // "Ver cómo se hace" repite la guía del puzzle que estrena la herramienta (en los demás, la guía depende de otros valores)
            if (Linea0.Sala.Guia.Buscar(p.id) != null)
            {
                var b = UI.CrearBoton(caja, "Ver cómo se hace", 40, Paleta.Racionales, () => ver = true);
                UI.Ubicar(b.rt, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(440, 96));
            }
            var c = UI.BotonContorno(caja, "Cerrar", 40, () => cerrar = true);
            UI.Ubicar(c.rt, new Vector2(0.5f, 0), new Vector2(Linea0.Sala.Guia.Buscar(p.id) != null ? 470 : 250, 50), new Vector2(300, 96));
            var pal = UI.BotonContorno(caja, "Palabras del juego", 34, () => palabras = true);
            UI.Ubicar(pal.rt, new Vector2(0.5f, 0), new Vector2(Linea0.Sala.Guia.Buscar(p.id) != null ? -480 : -170, 50), new Vector2(400, 96));
            Captura("ayuda_" + p.id);
            if (auto) { yield return null; yield return null; if (p.id == "2.3") yield return Glosario(p.zona); if (fallar && p.id == "1.4" && !probadoVer) { probadoVer = true; ver = true; } else cerrar = true; }
            while (!cerrar && !ver)
            {
                if (palabras) { palabras = false; yield return Glosario(p.zona); }
                yield return null;
            }
            Destroy(v.gameObject);
            ayudaAbierta = false;
            if (ver) { Linea0.Sala.Guia.Repetir(p.id); reiniciar = true; }
        }

        /// <summary>Segunda ventana del "?": las palabras del juego que ya aparecieron (zona del puzzle o anteriores).</summary>
        IEnumerator Glosario(int zona)
        {
            var lista = Linea0.Sala.Guia.Datos.glosario.Where(x => x.zona <= zona).ToList();
            var v = P.Ventana(new Vector2(1600, 840));
            var caja = v.GetChild(1);
            var t = UI.Texto(caja, "Palabras del juego", 60, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(1400, 80));
            for (int i = 0; i < lista.Count; i++)
            {
                float y = -160 - i * 72;
                // la palabra va en negrita (el texto por defecto lo es) y la explicación al lado
                var pal = UI.Texto(caja, lista[i].palabra, 40, Paleta.Enteros, TextAnchor.MiddleLeft);
                UI.Ubicar(pal.rectTransform, new Vector2(0.5f, 1), new Vector2(-740, y), new Vector2(280, 64), new Vector2(0, 0.5f));
                var def = UI.Texto(caja, lista[i].texto, 34, Paleta.Texto, TextAnchor.MiddleLeft, false);
                UI.Ubicar(def.rectTransform, new Vector2(0.5f, 1), new Vector2(-440, y), new Vector2(1200, 64), new Vector2(0, 0.5f));
            }
            bool cerrar = false;
            var c = UI.BotonContorno(caja, "Cerrar", 40, () => cerrar = true);
            UI.Ubicar(c.rt, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(300, 96));
            if (auto) { Captura("glosario"); yield return null; yield return null; cerrar = true; }
            while (!cerrar) yield return null;
            Destroy(v.gameObject);
        }

        int pistaNivel;

        void Pista()
        {
            if (actual == null) return;
            if (actual.PistaVisual()) { actual.R.pistas++; return; }
            if (actual.P.pistas == null || actual.P.pistas.Length == 0) return;
            pistaNivel = Mathf.Min(pistaNivel + 1, actual.P.pistas.Length);
            actual.R.pistas = Mathf.Max(actual.R.pistas, pistaNivel);
            P.Dialogo("Central", "Pista " + pistaNivel + ": " + actual.P.pistas[pistaNivel - 1], Color.white);
        }

        IEnumerator ConfirmarSaltar()
        {
            if (actual == null) yield break;
            var v = P.Ventana(new Vector2(1000, 360));
            var caja = v.GetChild(1);
            var t = UI.Texto(caja, "¿Saltar este puzzle?", 60, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(900, 90));
            int r = -1;
            var si = UI.CrearBoton(caja, "Sí, saltar", 44, Paleta.Error, () => r = 1);
            UI.Ubicar(si.rt, new Vector2(0.5f, 0), new Vector2(-220, 60), new Vector2(380, 100));
            var no = UI.BotonContorno(caja, "No", 44, () => r = 0);
            UI.Ubicar(no.rt, new Vector2(0.5f, 0), new Vector2(220, 60), new Vector2(380, 100));
            while (r < 0) yield return null;
            Destroy(v.gameObject);
            if (r == 1) saltar = true;
        }

        // ------------------------------------------------------------------ final y reporte

        IEnumerator Final()
        {
            estado = Estado.Final;
            P.MostrarJuego(false);
            UI.Limpiar(P.overlay);
            var raiz = PantallaCompleta("Final");
            var t = UI.Texto(raiz, "18:30 · ¡Inauguración de la Línea 0!", 74, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(1800, 100));
            // cinta cortada
            var cintaI = UI.Caja(raiz, "Cinta", Paleta.Error); UI.Ubicar(cintaI.rectTransform, new Vector2(0.5f, 1), new Vector2(-560, -170), new Vector2(700, 26));
            cintaI.rectTransform.localRotation = Quaternion.Euler(0, 0, -4);
            var cintaD = UI.Caja(raiz, "Cinta", Paleta.Error); UI.Ubicar(cintaD.rectTransform, new Vector2(0.5f, 1), new Vector2(560, -170), new Vector2(700, 26));
            cintaD.rectTransform.localRotation = Quaternion.Euler(0, 0, 4);
            Plano(raiz, new Vector2(-380, -40));
            // ganadora
            if (S.conCuadrillas)
            {
                var g = S.Ganadoras();
                var gt = UI.Texto(raiz, g.Count > 1 ? "¡Empate!" : "Gana la cuadrilla", 50, Paleta.Texto);
                UI.Ubicar(gt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(560, 250), new Vector2(700, 70));
                for (int i = 0; i < g.Count; i++)
                    Marcador.Pildora(raiz, g[i], S.puntos[g[i]] + " pts", new Vector2(560, 160 - i * 100) + new Vector2(0, 0), new Vector2(330, 88), 44).anchorMin =
                        new Vector2(0.5f, 0.5f);
                float y = -120;
                for (int i = 0; i < 4; i++)
                {
                    if (!S.activas[i]) continue;
                    Marcador.Pildora(raiz, i, S.puntos[i] + " pts", new Vector2(560, y), new Vector2(260, 64), 34);
                    y -= 76;
                }
            }
            var conf = UI.Llenar(UI.Nodo(raiz, "Confeti"));
            StartCoroutine(Confeti(conf));
            bool listo = false;
            var b = UI.CrearBoton(raiz, "Ver reporte", 50, Paleta.Texto, () => listo = true);
            UI.Ubicar(b.rt, new Vector2(0.5f, 0), new Vector2(0, 60), new Vector2(460, 104));
            Captura("final");
            if (auto) { yield return Ease.Pausa(1f); listo = true; }
            while (!listo) yield return null;
            Destroy(raiz.gameObject);
            yield return Reporte();
        }

        IEnumerator Confeti(RectTransform capa)
        {
            var piezas = new List<(RectTransform rt, float v, float giro)>();
            var cols = new[] { Paleta.Naturales, Paleta.Enteros, Paleta.Racionales, Paleta.Irracionales, Paleta.Error, Paleta.Decimales };
            for (int i = 0; i < 90; i++)
            {
                var c = UI.Caja(capa, "p", cols[i % cols.Length]); c.raycastTarget = false;
                UI.Ubicar(c.rectTransform, new Vector2(UnityEngine.Random.value, 1), new Vector2(0, UnityEngine.Random.Range(0, 900)), new Vector2(18, 30));
                piezas.Add((c.rectTransform, UnityEngine.Random.Range(120, 260), UnityEngine.Random.Range(-200, 200)));
            }
            float alto = ((RectTransform)P.canvas.transform).rect.height + 100;
            while (capa != null)
            {
                foreach (var (rt, v, g) in piezas)
                {
                    var p = rt.anchoredPosition; p.y -= v * Time.deltaTime;
                    if (p.y < -alto) p.y = 60;
                    rt.anchoredPosition = p;
                    rt.Rotate(0, 0, g * Time.deltaTime);
                }
                yield return null;
            }
        }

        /// <summary>Plano de la red: cuatro líneas anidadas ℕ ⊂ ℤ ⊂ ℚ ⊂ ℝ.</summary>
        public static RectTransform Plano(RectTransform padre, Vector2 pos, float escala = 1)
        {
            var raiz = UI.Nodo(padre, "Plano");
            UI.Ubicar(raiz, new Vector2(0.5f, 0.5f), pos, new Vector2(1000, 680) * escala);
            var conj = new[] { ("ℝ Reales · Irracionales √2  π", Paleta.Irracionales), ("ℚ Racionales  3/4  0,35", Paleta.Racionales), ("ℤ Enteros  −2", Paleta.Enteros), ("ℕ Naturales  7", Paleta.Naturales) };
            for (int i = 0; i < 4; i++)
            {
                var (n, c) = conj[i];
                float w = (1000 - i * 190) * escala, h = (680 - i * 150) * escala;
                var b = UI.CajaConBorde(raiz, n, Paleta.ConAlfa(c, 0.10f), c, 10 * escala);
                b.raycastTarget = false;
                UI.Ubicar(b.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -i * 55 * escala), new Vector2(w, h));
                b.transform.GetChild(0).GetComponent<Image>().color = i == 0 ? Color.white : Paleta.Hex("#FAFCFE");
                var t = UI.Texto(b.transform, n, (int)(36 * escala), c == Paleta.Naturales ? Paleta.Hex("#B07A00") : c, TextAnchor.UpperCenter);
                UI.Llenar(t.rectTransform, 10, 10, 14 * escala, 0);
            }
            return raiz;
        }

        static string Barra(int nivel) => nivel < 0 ? "—" : Sesion.Niveles[nivel];

        IEnumerator Reporte()
        {
            var raiz = PantallaCompleta("Reporte");
            var t = UI.Texto(raiz, "Reporte para el profe", 64, Paleta.Texto);
            UI.Ubicar(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(1600, 80));

            // columna izquierda: controles
            var izq = UI.Nodo(raiz, "Controles");
            UI.Ubicar(izq, new Vector2(0, 1), new Vector2(60, -130), new Vector2(880, 560), new Vector2(0, 1));
            Linea(izq, "Control      Entrada → Salida", 0, 34, Paleta.Via);
            for (int q = 0; q < 6; q++)
            {
                Linea(izq, "Pregunta " + (q + 1), 60 + q * 76, 32, Paleta.Texto);
                Barras(izq, S.entrada[q], new Vector2(260, -(60 + q * 76) - 4), Paleta.Gris);
                Barras(izq, S.salida[q], new Vector2(560, -(60 + q * 76) - 4), Paleta.Racionales);
            }

            // columna derecha: zonas
            var der = UI.Nodo(raiz, "Zonas");
            UI.Ubicar(der, new Vector2(1, 1), new Vector2(-60, -130), new Vector2(880, 560), new Vector2(1, 1));
            Linea(der, "Zona    1er intento    Pistas    Refuerzo", 0, 34, Paleta.Via);
            int fila = 1;
            for (int z = 0; z < CargadorNiveles.Datos.zonas.Length; z++)
            {
                var regs = S.registros.Where(r => r.zona == z).ToList();
                if (regs.Count == 0) continue;
                int primer = regs.Count(r => r.primerIntento);
                int pct = Mathf.RoundToInt(100f * primer / regs.Count);
                Linea(der, "Zona " + z + "      " + pct + " %  (" + primer + "/" + regs.Count + ")      " + regs.Sum(r => r.pistas) + "      " + (S.zonasJugadasConRefuerzo.Contains(z) ? "Sí" : "No"), fila * 64, 32, Paleta.Texto);
                fila++;
            }

            var todas = S.registros.SelectMany(r => r.aciertosPrediccion).ToList();
            string pred = todas.Count > 0 ? (todas.Average()).ToString("0.0").Replace('.', ',') : "—";
            string pts = S.conCuadrillas ? string.Join("   ", Enumerable.Range(0, 4).Where(i => S.activas[i]).Select(i => Paleta.Letras[i] + ": " + S.puntos[i])) : "Sin cuadrillas";
            var resumen = UI.Texto(raiz, "Votos correctos en la vía tapada (de " + S.CuantasActivas + "): " + pred + "   ·   Puntos  " + pts + "   ·   Tiempo: " + Mathf.RoundToInt(S.MinutosJugados) + " min", 34, Paleta.Texto, TextAnchor.MiddleCenter, false);
            UI.Ubicar(resumen.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 330), new Vector2(1800, 60));

            var cierre = UI.Texto(raiz, "Para conversar:  1. " + CargadorNiveles.Datos.preguntasCierre[0] + "\n2. " + CargadorNiveles.Datos.preguntasCierre[1] + "   3. " + CargadorNiveles.Datos.preguntasCierre[2], 34, Paleta.Enteros, TextAnchor.MiddleCenter, false);
            UI.Ubicar(cierre.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 210), new Vector2(1800, 110));

            bool listo = false;
            var b = UI.CrearBoton(raiz, "Menú", 46, Paleta.Texto, () => listo = true);
            UI.Ubicar(b.rt, new Vector2(0.5f, 0), new Vector2(0, 60), new Vector2(360, 96));
            Captura("reporte");
            if (auto) { yield return Ease.Pausa(1f); listo = true; }
            while (!listo) yield return null;
            Destroy(raiz.gameObject);
        }

        static void Linea(RectTransform padre, string s, float y, int tam, Color c)
        {
            var t = UI.Texto(padre, s, tam, c, TextAnchor.MiddleLeft, false);
            UI.Ubicar(t.rectTransform, new Vector2(0, 1), new Vector2(0, -y), new Vector2(880, tam + 16), new Vector2(0, 1));
        }

        /// <summary>Barra de 4 niveles (Casi nadie → Casi todos).</summary>
        static void Barras(RectTransform padre, int nivel, Vector2 pos, Color c)
        {
            for (int i = 0; i < 4; i++)
            {
                var b = UI.Caja(padre, "Nivel", i <= nivel ? c : Paleta.GrisClaro); b.raycastTarget = false;
                UI.Ubicar(b.rectTransform, new Vector2(0, 1), pos + new Vector2(i * 62, 0), new Vector2(54, 40), new Vector2(0, 1));
            }
        }
    }
}
