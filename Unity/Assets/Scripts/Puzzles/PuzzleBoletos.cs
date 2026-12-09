using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Linea0.Datos;
using Linea0.Juego;
using Linea0.Matematica;
using Linea0.Sala;
using Linea0.Vista;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Linea0.Puzzles
{
    /// <summary>Boletos: se sueltan sobre la vía y el tren salta al instante. Sacar un boleto deshace su salto.</summary>
    public class PuzzleBoletos : PuzzleBase
    {
        const float AltoPanelBoletos = 330;

        Boleto[] todos;                               // mano + ruta inicial
        readonly List<int> ruta = new List<int>();    // índices de 'todos', en el orden en que se soltaron
        readonly List<UI.Boton> mano = new List<UI.Boton>();
        readonly List<Text> copias = new List<Text>();
        readonly Dictionary<int, UI.Boton> fichas = new Dictionary<int, UI.Boton>();
        RectTransform filaVia, filaMano;
        Text contador, mensaje;
        int accionPoner = -1, accionSacar = -1;
        int sacados;                                  // boletos propios sacados (llegada limpia)
        int brilla = -1;
        bool ocupado, yaFallo, avisoPaso, fotoPista, primeraVezPasado;
        bool enChoque;                                // todavía con la mano que no alcanza
        RectTransform[] filas;
        RectTransform fantasma;
        RectTransform selector;                       // "¿Cuántas veces lo usas?" de un boleto repetible
        int selectorDe = -1, copiasPedidas = 1;
        int nivelPista;
        RectTransform flecha, flechaLinea, flechaPunta, flechaPildora, manoPista;
        Text flechaTexto;

        Racional Meta => P.Meta.Valor;
        int Base => enChoque ? P.manoChoque.Length : P.mano == null ? 0 : P.mano.Length;

        public static Color ColorBoleto(Boleto b, bool dec)
        {
            if (b.operacion == "espejo") return Paleta.Enteros;
            var v = b.operacion == "viaje" ? b.Aplicar(Racional.Cero) : b.Valor;
            if (b.operacion == "resta") v = -v;
            return ColorNumero(v, dec);
        }

        Racional Donde()
        {
            var p = P.Inicio;
            foreach (int i in ruta) p = todos[i].Aplicar(p);
            return p;
        }

        int Usados(int i) => ruta.Count(x => x == i);
        int Quiere(int i) => enChoque ? 0 : P.solucion.Count(x => x == i);
        int Disponibles(int i) => (i < Base ? todos[i].Copias : 1) - Usados(i);
        int Maximo => enChoque ? todos.Length : P.MaxDistintos;
        bool Cabe(int i) => ruta.Contains(i) || ruta.Distinct().Count() < Maximo;
        /// <summary>Boleto de la mano con varias copias: se elige cuántas antes de soltarlo, y sale completo.</summary>
        bool Repetible(int i) => i < Base && todos[i].Copias > 1;
        /// <summary>Hay que sacarlo de la vía: sobra, o es repetible y tiene otra cantidad que la de la solución.</summary>
        bool Sobra(int i) => Usados(i) > Quiere(i) || (Repetible(i) && Usados(i) > 0 && Usados(i) != Quiere(i));
        /// <summary>Copias que pone la prueba automática (y la pista 3): las que pide la solución.</summary>
        int CopiasAuto(int i) => Repetible(i) && !enChoque ? Mathf.Max(1, Quiere(i) - Usados(i)) : 1;

        public override IEnumerator Jugar()
        {
            Pa.AltoDelPanel(AltoPanelBoletos);
            enChoque = P.manoChoque != null && P.manoChoque.Length > 0;
            todos = enChoque ? P.manoChoque : P.Todos;
            for (int i = Base; i < todos.Length; i++) ruta.Add(i);
            PrepararVia();
            if (enChoque) { V.subdivision = P.subdivisionChoque; V.Redibujar(); }
            Pedido();
            ArmarPanel();
            T.Poner(Donde());
            DibujarArcos(ruta.Count);
            Refrescar();
            G.Captura(P.id + "_ruta");
            if (!enChoque && P.demo > 0) yield return Demostrar();
            Lanzar(Guia.Pasos(G, P.id, AccionGuia));

            float espera = 0, quieto = 0, sinLlegar = 0;
            while (enChoque || Donde() != Meta)
            {
                Latir();
                if (enChoque && !Guia.EnPantalla) sinLlegar += Time.deltaTime;
                // el choque: la primera vez que se pasa, o a los 15 s sin llegar
                if (enChoque && (sinLlegar > 15 || Pasado()))
                {
                    yield return CambiarMano();
                    quieto = 0;
                }
                if (accionPoner >= 0 || accionSacar >= 0) quieto = 0;
                if (accionPoner >= 0)
                {
                    int k = accionPoner; accionPoner = -1;
                    OcultarPista();
                    yield return Soltar(k, copiasPedidas);
                }
                else if (accionSacar >= 0)
                {
                    int k = accionSacar; accionSacar = -1;
                    OcultarPista();
                    yield return Sacar(k);
                }
                else if (G.auto && !Guia.EnPantalla)
                {
                    espera += Time.deltaTime;
                    if (espera > 0.25f) { espera = 0; PasoAutomatico(); }
                }
                quieto += Time.deltaTime;
                if (G.auto && !fotoPista && manoPista != null && quieto > 0.1f) { fotoPista = true; G.Captura(P.id + "_pista"); }
                if (quieto > 20 && Pa.pista != null)
                    Pa.pista.fondo.color = Mathf.Repeat(Time.time, 0.8f) < 0.4f ? Paleta.Sol : Color.white;
                yield return null;
            }

            ocupado = true;
            brilla = -1;
            QuitarPista();
            CerrarSelector();
            Refrescar();
            Borrar();
            while (Guia.EnPantalla) yield return null;
            yield return Llegada();
            yield return Guia.Pasos(G, P.id, a => a == "contador" ? ((System.Func<bool>, System.Action)?)(null, null) : null);
            yield return Cierre();
        }

        /// <summary>Llegada limpia (sin sacar boletos) y sin pista: 2 puntos; cualquier otra llegada: 1.</summary>
        IEnumerator Cierre()
        {
            bool limpia = sacados == 0;
            intento++; R.intentos++;
            R.logrado = true;
            R.primerIntento = limpia && R.pistas == 0;
            string extra = "";
            if (!P.sinPuntos)
            {
                if (G.S.conCuadrillas)
                {
                    int pts = limpia && R.pistas == 0 ? 2 : 1;
                    G.S.Sumar(G.S.turno, pts);
                    Marcador.Refrescar(Pa, G.S);
                    extra = "+" + pts + " para " + Paleta.Letras[G.S.turno];
                }
                else if (limpia) extra = "★ Llegada limpia";
            }
            G.fallasPuzzle = 0;
            yield return Cartel(true, CuentaFinal(), P.fraseNombre, extra, "Seguir");
        }

        /// <summary>La cuenta de la tarjeta de llegada. Si el jugador soltó los boletos en otro orden que la solución,
        /// la primera parte es la suya, para que coincida con lo que hizo y con el contador.</summary>
        string CuentaFinal()
        {
            if (ruta.Distinct().SequenceEqual(P.solucion.Distinct())) return UI.M(P.cuentaEscrita);
            int k = P.cuentaEscrita.IndexOf(" = ");
            return Cuenta() + " = " + (k >= 0 ? UI.M(P.cuentaEscrita.Substring(k + 3)) : UI.M(Num(Donde())));
        }

        /// <summary>Qué acción espera cada objetivo de la guía y cómo la hace la prueba automática.</summary>
        (System.Func<bool>, System.Action)? AccionGuia(string ancla)
        {
            if (ancla == "destino") return (null, null);
            if (ancla.StartsWith("boleto:"))
            {
                int k = int.Parse(ancla.Substring(7));
                // en un repetible el paso termina al abrir "¿Cuántas veces?", para que la guía no tape esa ventanita
                return (() => ruta.Contains(k) || selectorDe == k, () => Poner(k, CopiasAuto(k)));
            }
            if (ancla.StartsWith("via:"))
            {
                int k = int.Parse(ancla.Substring(4));
                return (() => !ruta.Contains(k), () => accionSacar = k);
            }
            return null;
        }

        /// <summary>Prueba automática: se acerca a la solución de a un boleto. Con -fallar primero mete uno que sobra.</summary>
        void PasoAutomatico()
        {
            if (G.fallar && !yaFallo)
            {
                yaFallo = true;
                for (int i = 0; i < Base; i++)
                    if (Quiere(i) == 0 && Disponibles(i) > 0 && Cabe(i)) { Poner(i, 1); return; }
            }
            for (int k = ruta.Count - 1; k >= 0 && !enChoque; k--)
                if (Sobra(ruta[k])) { accionSacar = ruta[k]; return; }
            if (!enChoque)
                foreach (int i in P.solucion)
                    if (Usados(i) < Quiere(i)) { Poner(i, CopiasAuto(i)); return; }
            if (enChoque)
                for (int i = 0; i < Base; i++)
                    if (Disponibles(i) > 0) { Poner(i, 1); return; }
        }

        void Poner(int i, int n) { copiasPedidas = n; accionPoner = i; }

        // ------------------------------------------------------------------ movimiento

        List<(Racional a, Racional b, string et)> Saltos(Boleto b, Racional desde)
        {
            var l = new List<(Racional a, Racional b, string et)>();
            var p = desde;
            string Signo(Racional v) => (v.Signo < 0 ? "" : "+") + UI.M(Num(v));
            if (b.operacion == "expreso")
                for (int i = 0; i < b.repeticiones; i++) { l.Add((p, p + b.Valor, Signo(b.Valor))); p += b.Valor; }
            else if (b.operacion == "viaje")
                for (int i = 0; i < b.repeticiones; i++)
                    foreach (var s in b.pasos) { var v = Racional.Parse(s); l.Add((p, p + v, Signo(v))); p += v; }
            else l.Add((desde, b.Aplicar(desde), b.Etiqueta()));
            return l;
        }

        Via.Arco Arco(Racional a, Racional b, string et, Color c, bool conTexto)
        {
            bool cabe = Mathf.Abs(V.X(b.ToDouble()) - V.X(a.ToDouble())) >= 100;
            return V.CrearArco(a.ToDouble(), b.ToDouble(), cabe || conTexto ? et : "", c, 130);
        }

        /// <summary>Redibuja los arcos de los primeros n boletos de la ruta.</summary>
        void DibujarArcos(int n, bool conUltima = true)
        {
            V.LimpiarArcos();
            var p = P.Inicio;
            for (int k = 0; k < n; k++)
            {
                var b = todos[ruta[k]];
                var saltos = Saltos(b, p);
                for (int j = 0; j < saltos.Count; j++)
                    Arco(saltos[j].a, saltos[j].b, saltos[j].et, ColorBoleto(b, Dec), conUltima && k == n - 1 && j == saltos.Count - 1).Progreso(1);
                p = b.Aplicar(p);
            }
        }

        /// <summary>Suelta n copias del boleto i (n &gt; 1 solo en los repetibles, elegido en el selector).</summary>
        IEnumerator Soltar(int i, int n = 1)
        {
            if (i >= todos.Length || Disponibles(i) <= 0) yield break;
            if (!Cabe(i))
            {
                Avisar(Maximo == 1 ? "Solo un tipo de boleto. Saca el otro." : "Máximo " + Maximo + " boletos distintos.", Paleta.Error);
                yield break;
            }
            n = Mathf.Clamp(n, 1, Disponibles(i));
            ocupado = true;
            brilla = -1;
            var boleto = todos[i];
            int largoAntes = ruta.Count;
            var antesDeSoltar = Donde();
            for (int c = 0; c < n; c++)
            {
                var saltos = Saltos(boleto, Donde());
                foreach (var s in saltos)
                {
                    if (!V.tunel && s.b.Signo < 0)
                    {
                        // choca con el muro del cero: el boleto no entra y se deshace todo lo que se soltó esta vez
                        var arco = Arco(s.a, Racional.Cero, s.et, ColorBoleto(boleto, Dec), false);
                        yield return T.Mover(Racional.Cero, -1, arco.Progreso);
                        Sonido.Error();
                        yield return T.Choque();
                        if (P.guion == "choque" && !G.tunelAbierto)
                        {
                            yield return T.Mover(Racional.Parse("1"));
                            yield return AbrirTunel();
                        }
                        ruta.RemoveRange(largoAntes, ruta.Count - largoAntes);
                        Refrescar();
                        DibujarArcos(ruta.Count);
                        yield return T.Mover(antesDeSoltar);
                        ocupado = false;
                        yield break;
                    }
                }
                yield return V.Incluir(saltos.Min(s => s.b.ToDouble()));
                yield return V.Incluir(saltos.Max(s => s.b.ToDouble()));
                DibujarArcos(ruta.Count, false);
                ruta.Add(i);
                if (c == 0) Sonido.Soltar();
                Refrescar();
                int total = saltos.Count * n;
                float dur = total > 4 ? 0.3f : total > 1 ? 0.45f : -1;
                foreach (var s in saltos)
                {
                    var a = Arco(s.a, s.b, s.et, ColorBoleto(boleto, Dec), saltos.Count == 1);
                    yield return T.Mover(s.b, dur, a.Progreso);
                }
            }
            DibujarArcos(ruta.Count);
            ocupado = false;
            if (Pasado()) Sonido.Error();
            if (Pasado() && !enChoque && !primeraVezPasado)
            {
                // la primera vez que se pasa, la flecha "sobran N" aparece sola; no cuenta como pista
                primeraVezPasado = true;
                nivelPista = Mathf.Max(nivelPista, 1);
            }
            G.Captura(P.id + (Pasado() ? "_pasado" : "_via" + ruta.Count));

            if (P.id == "0.2" && !avisoPaso && Pasado())
            {
                avisoPaso = true;
                int previos = sacados;
                Lanzar(Guia.Paso(G, P.id, 0, () => sacados > previos, () => accionSacar = ruta[ruta.Count - 1]));
            }
        }

        IEnumerator Sacar(int i)
        {
            if (!ruta.Contains(i)) yield break;
            var antes = Donde();
            ocupado = true;
            brilla = -1;
            // un repetible sale completo (todas sus copias), para volver a decidir cuántas
            int n = Repetible(i) ? Usados(i) : 1;
            for (int c = 0; c < n; c++) ruta.RemoveAt(ruta.LastIndexOf(i));
            if (i < Base) sacados += n;
            Sonido.Sacar();
            Refrescar();
            var p = Donde();
            yield return V.Incluir(p.ToDouble());
            DibujarArcos(ruta.Count);
            yield return T.Mover(p);
            string quitado = todos[i].Cuenta(true);
            if (todos[i].operacion == "viaje") quitado = " " + Racional.Menos + quitado.Substring(2);
            if (n > 1)
            {
                var v = todos[i].Valor;
                string vs = UI.M(Num(v));
                quitado = " " + Racional.Menos + " " + n + " × " + (v.Signo < 0 ? "(" + vs + ")" : vs);
            }
            MostrarResta(UI.M(Num(antes)) + quitado + " = " + UI.M(Num(p)));
            G.Captura(P.id + "_saco");
            // si con eso llegó, se deja leer antes de seguir
            if (p == Meta && !enChoque) yield return Ease.Pausa(G.auto ? 0.4f : 2f);
            ocupado = false;
        }

        RectTransform resta;

        /// <summary>"2 − (−3) = 5" durante 2 segundos, arriba a la derecha del panel.</summary>
        void MostrarResta(string s)
        {
            if (resta != null) Object.Destroy(resta.gameObject);
            var caja = UI.Caja(Pa.panel, "Resta", Paleta.Texto, UI.Pildora);
            caja.raycastTarget = false;
            // arriba a la derecha, en la fila "En la vía": así no tapa los boletos de la mano
            resta = UI.Ubicar(caja.rectTransform, new Vector2(1, 1), new Vector2(-40, -14), new Vector2(560, 90), new Vector2(1, 1));
            var t = UI.Texto(caja.transform, s, 50, Color.white);
            UI.Llenar(t.rectTransform, 24, 24, 4, 4);
            Object.Destroy(caja.gameObject, 2f);
        }

        /// <summary>2.1: el muro del cero se agrieta y al tocarlo se abre el túnel.</summary>
        IEnumerator AbrirTunel()
        {
            Central(P.lineasGuion[0]);
            yield return Ease.Pausa(G.auto ? 0.2f : 1.6f);
            V.toperaAgrietada = true;
            V.Redibujar();
            Central(P.lineasGuion[1]);
            var s = new Senal();
            if (V.toperaRT != null)
            {
                var img = V.toperaRT.GetComponent<Image>();
                img.raycastTarget = true;
                var bt = V.toperaRT.gameObject.AddComponent<Button>();
                bt.onClick.AddListener(() => s.Dar());
            }
            else s.Dar();
            Anclas.Poner("topera", () => V.toperaRT != null ? Anclas.Esquinas(V.toperaRT) : null);
            while (Guia.EnPantalla) yield return null;
            yield return Guia.Pasos(G, P.id, a => a == "topera" ? ((System.Func<bool>, System.Action)?)(() => s.listo, () => s.Dar()) : null);
            G.Captura(P.id + "_topera");
            if (G.auto) s.Dar();
            float t = 0;
            while (!s.listo)
            {
                t += Time.deltaTime;
                if (V.toperaRT != null) V.toperaRT.localScale = Vector3.one * (1 + 0.06f * Mathf.Sin(t * 6));
                yield return null;
            }
            G.tunelAbierto = true;
            V.tunel = true;
            V.LimpiarArcos();
            V.Redibujar();
            yield return Ease.Pausa(0.5f);
            Pedido();
        }

        /// <summary>Antes de pedir nada, el tren prueba el boleto nuevo para que se vea qué hace.
        /// No suma puntos, no cuenta como sacado y al final todo queda como estaba.</summary>
        IEnumerator Demostrar()
        {
            ocupado = true;
            int i = P.mano.Length - 1;                 // el boleto nuevo siempre es el último de la mano
            Central("Mira lo que hace el boleto nuevo.");
            yield return Ease.Pausa(G.auto ? 0.2f : 1.4f);
            yield return Soltar(i, P.demo);
            ocupado = true;                            // Soltar lo apaga al terminar
            G.Captura(P.id + "_demo");
            yield return Ease.Pausa(G.auto ? 0.3f : 1.5f);
            ruta.Clear();                              // se vuelve atrás sin pasar por Sacar: no cuenta como sacado
            Refrescar();
            yield return T.Mover(P.Inicio);
            DibujarArcos(0);
            Pedido();
            ocupado = false;
        }

        /// <summary>No alcanza con lo que hay: el tren vuelve, la vía se corta más fino y llega el boleto nuevo.</summary>
        IEnumerator CambiarMano()
        {
            ocupado = true;
            accionPoner = accionSacar = -1;
            brilla = -1;
            CerrarSelector();
            Central("Con estos boletos no se puede llegar.");
            yield return Ease.Pausa(G.auto ? 0.3f : 1.8f);
            enChoque = false;
            ruta.Clear();
            sacados = 0;
            V.LimpiarArcos();
            yield return T.Mover(P.Inicio);
            V.subdivision = P.subdivision;
            V.Redibujar();
            yield return Ease.Pausa(0.5f);
            todos = P.Todos;
            foreach (var f in filas) Object.Destroy(f.gameObject);
            mano.Clear(); copias.Clear(); fichas.Clear();
            var nuevo = P.mano[P.mano.Length - 1];
            yield return G.BoletoNuevo(nuevo.Etiqueta(), ColorBoleto(nuevo, Dec));
            ArmarPanel();
            Refrescar();
            Pedido();
            ocupado = false;
            G.Captura(P.id + "_choque");
            if (P.demo > 0) yield return Demostrar();
        }

        // ------------------------------------------------------------------ pistas

        /// <summary>Pista 1: flecha hasta la meta. Pista 2: brilla el boleto. Pista 3: la mano lo arrastra.</summary>
        public override bool PistaVisual()
        {
            if (todos == null) return false;
            if (enChoque) { nivelPista = 1; return true; }
            nivelPista = Mathf.Min(nivelPista + 1, 3);
            brilla = -1;
            if (nivelPista < 2) return true;
            for (int k = ruta.Count - 1; k >= 0 && brilla < 0; k--)
                if (Sobra(ruta[k])) brilla = ruta[k];
            if (brilla < 0)
                foreach (int i in P.solucion)
                    if (Usados(i) < Quiere(i)) { brilla = i; break; }
            return true;
        }

        void DibujarFlecha()
        {
            if (nivelPista < 1) return;
            if (flecha == null)
            {
                flecha = UI.Llenar(UI.Nodo(V.capaEncima, "Flecha"));
                var l = UI.Caja(flecha, "Linea", Paleta.Error); l.raycastTarget = false; flechaLinea = l.rectTransform;
                var p = UI.Caja(flecha, "Punta", Paleta.Error, UI.Triangulo); p.raycastTarget = false; flechaPunta = p.rectTransform;
                var c = UI.Caja(flecha, "Pildora", Paleta.Error, UI.Pildora); c.raycastTarget = false; flechaPildora = c.rectTransform;
                flechaTexto = UI.Texto(c.transform, "", 32, Color.white);
                UI.Llenar(flechaTexto.rectTransform, 10, 10, 2, 2);
            }
            var falta = Meta - Donde();
            flecha.gameObject.SetActive(!ocupado && falta.Signo != 0);
            if (falta.Signo == 0) return;
            if (falta.Signo < 0) falta = -falta;
            float x0 = V.X(T.x), x1 = V.X(Meta.ToDouble()), y = Via.YVia + 124;
            UI.Ubicar(flechaLinea, Vector2.zero, new Vector2((x0 + x1) / 2, y), new Vector2(Mathf.Abs(x1 - x0), 8));
            UI.Ubicar(flechaPunta, Vector2.zero, new Vector2(x1, y), new Vector2(30, 34), new Vector2(0.5f, 1f));
            flechaPunta.localRotation = Quaternion.Euler(0, 0, x1 >= x0 ? -90 : 90);
            UI.Ubicar(flechaPildora, Vector2.zero, new Vector2(Mathf.Clamp((x0 + x1) / 2, 140, V.Ancho - 140), y + 36), new Vector2(260, 50));
            flechaTexto.text = (Pasado() ? "sobran " : "faltan ") + UI.M(Num(falta));
        }

        void MoverMano()
        {
            bool ver = nivelPista >= 3 && brilla >= 0 && !ocupado && !Guia.EnPantalla;
            UI.Boton origen = null;
            bool sacar = ver && Sobra(brilla);
            if (sacar) fichas.TryGetValue(brilla, out origen);
            else if (ver && brilla < mano.Count) origen = mano[brilla];
            if (origen == null)
            {
                if (manoPista != null) Object.Destroy(manoPista.gameObject);
                manoPista = null;
                return;
            }
            if (manoPista == null) manoPista = Guia.Mano(Pa.overlay);
            Vector3 a = origen.rt.TransformPoint(origen.rt.rect.center), b;
            if (sacar) b = new Vector3(a.x, filaMano.TransformPoint(filaMano.rect.center).y);
            else { var e = V.Esquinas(V.X(T.x), Via.YVia + 40, 10, 10); b = (e[0] + e[2]) / 2; }
            manoPista.position = Vector3.Lerp(a, b, Ease.SuaveInOut(Mathf.Repeat(Time.time * 0.6f, 1f)));
        }

        void OcultarPista()
        {
            if (flecha != null) flecha.gameObject.SetActive(false);
            if (manoPista != null) Object.Destroy(manoPista.gameObject);
            manoPista = null;
        }

        void QuitarPista()
        {
            nivelPista = 0;
            if (flecha != null) Object.Destroy(flecha.gameObject);
            if (manoPista != null) Object.Destroy(manoPista.gameObject);
            flecha = manoPista = null;
        }

        void Latir()
        {
            DibujarFlecha();
            MoverMano();
            if (brilla < 0) return;
            float onda = Mathf.Abs(Mathf.Sin(Time.time * 5));
            UI.Boton b = null;
            if (Sobra(brilla)) fichas.TryGetValue(brilla, out b);
            else if (brilla < mano.Count) b = mano[brilla];
            if (b == null) return;
            b.rt.localScale = Vector3.one * (1 + 0.09f * onda);
            b.fondo.color = Color.Lerp(ColorBoleto(todos[brilla], Dec), Paleta.Sol, onda);
        }

        // ------------------------------------------------------------------ panel

        RectTransform Fila(string nombre, float y, float alto)
        {
            var r = UI.Nodo(Pa.panel, nombre);
            r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1);
            r.pivot = new Vector2(0.5f, 1);
            r.anchoredPosition = new Vector2(0, y); r.sizeDelta = new Vector2(0, alto);
            return r;
        }

        void Rotulo(RectTransform fila, string s)
        {
            var t = UI.Texto(fila, s, 26, Paleta.Via, TextAnchor.MiddleLeft);
            UI.Ubicar(t.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(190, 40), new Vector2(0, 0.5f));
        }

        void ArmarPanel()
        {
            var arriba = Fila("EnLaVia", -14, 92);
            Rotulo(arriba, "EN LA VÍA");
            filaVia = UI.Llenar(UI.Nodo(arriba, "Fichas"), 240, 0, 0, 0);
            var medio = Fila("Contador", -112, 76);
            contador = UI.Texto(medio, "", 54, Paleta.Texto, TextAnchor.MiddleLeft);
            UI.Llenar(contador.rectTransform, 240, 760, 0, 0);
            mensaje = UI.Texto(medio, "", 40, Paleta.Error, TextAnchor.MiddleRight);
            UI.Llenar(mensaje.rectTransform, 1180, 40, 0, 0);
            filaMano = Fila("Mano", -204, 112);
            filas = new[] { arriba, medio, filaMano };
            Rotulo(filaMano, "BOLETOS");

            float x = 240;
            for (int i = 0; i < todos.Length; i++)
            {
                int k = i;
                var b = todos[i];
                var bt = Boleto(filaMano, b.Etiqueta(), ColorBoleto(b, Dec), () => Pedir(k));
                bool varias = i < Base && b.Copias > 1;
                float margen = varias ? 130 : 80;
                float w = Mathf.Clamp(UnaLinea(bt.texto) + margen, 220, 430);
                UI.Ubicar(bt.rt, new Vector2(0, 0.5f), new Vector2(x, 0), new Vector2(w, 100));
                Ajustar(bt.texto, w - margen);
                var n = UI.Texto(bt.rt, "", 26, Paleta.TextoSobre(ColorBoleto(b, Dec)), TextAnchor.LowerRight);
                UI.Ubicar(n.rectTransform, new Vector2(1, 0), new Vector2(-10, 6), new Vector2(60, 32), new Vector2(1, 0));
                bt.texto.alignment = TextAnchor.MiddleCenter;
                UI.Llenar(bt.texto.rectTransform, 40, 40, 4, 4);
                copias.Add(n);
                x += w + 24;
                mano.Add(bt);
                var a = bt.rt.gameObject.AddComponent<Arrastre>();
                a.alArrastrar = e => Arrastrar(bt.rt, b, e);
                a.alSoltar = e => { Borrar(); if (SobreLaVia(e)) Pedir(k); };
                Anclas.Poner("boleto:" + i, bt.rt);
                Anclas.Poner("via:" + i, () => fichas.TryGetValue(k, out var f) && f.rt != null ? Anclas.Esquinas(f.rt) : null);
            }
            // destino del gesto de arrastrar: la vía, sobre el tren
            Anclas.Poner("boleto:0:fin", () => V.Esquinas(V.X(T.x), Via.YVia + 40, 200, 140));
            Anclas.Poner("contador", medio);
            Anclas.Poner("ultimo", () => ruta.Count > 0 && fichas.TryGetValue(ruta[ruta.Count - 1], out var f) && f.rt != null ? Anclas.Esquinas(f.rt) : null);
        }

        public static UI.Boton Boleto(Transform padre, string texto, Color c, UnityEngine.Events.UnityAction a)
        {
            var bt = UI.CrearBoton(padre, texto, 50, c, a);
            bt.fondo.sprite = UI.Cuadrado; bt.fondo.type = Image.Type.Simple;
            // línea punteada del talón
            for (int y = -32; y <= 32; y += 16)
            {
                var d = UI.Caja(bt.rt, "Talon", Paleta.ConAlfa(Paleta.TextoSobre(c), 0.5f)); d.raycastTarget = false;
                UI.Ubicar(d.rectTransform, new Vector2(0, 0.5f), new Vector2(28, y), new Vector2(4, 9));
            }
            UI.Llenar(bt.texto.rectTransform, 40, 12, 4, 4);
            return bt;
        }

        static float UnaLinea(Text t)
        {
            t.resizeTextForBestFit = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            return t.preferredWidth;
        }

        /// <summary>El texto del boleto nunca parte línea: si no cabe, se achica.</summary>
        static void Ajustar(Text t, float ancho)
        {
            float pref = UnaLinea(t);
            if (pref > ancho) t.fontSize = Mathf.Max(24, (int)(t.fontSize * ancho / pref));
        }

        void Pedir(int i)
        {
            if (G.Pausado || ocupado || accionPoner >= 0 || accionSacar >= 0 || i >= todos.Length || Disponibles(i) <= 0) return;
            if (!Repetible(i)) { Poner(i, 1); return; }
            // repetible: primero se decide cuántas veces, así hay que calcular y no ir de a uno mirando el tren
            if (Usados(i) > 0) { Avisar("Ya está en la vía. Sácalo para cambiar cuántas.", Paleta.Error); return; }
            bool eraEste = selectorDe == i;
            CerrarSelector();
            if (eraEste) return; // tocar el mismo boleto otra vez cierra la ventanita
            selectorDe = i;
            int sugerido = nivelPista >= 3 && brilla == i ? Quiere(i) : 1; // la pista 3 deja elegida la cantidad
            selector = SelectorCopias.Abrir(Pa.overlay, mano[i].rt, Disponibles(i), sugerido,
                n => { CerrarSelector(); Poner(i, n); }, CerrarSelector);
        }

        void CerrarSelector()
        {
            if (selector != null) Object.Destroy(selector.gameObject);
            selector = null;
            selectorDe = -1;
        }

        void PedirSacar(int i)
        {
            if (G.Pausado || ocupado || accionPoner >= 0 || accionSacar >= 0) return;
            accionSacar = i;
        }

        void Arrastrar(RectTransform origen, Boleto b, PointerEventData e)
        {
            if (fantasma == null)
            {
                var g = Boleto(Pa.overlay, b.Etiqueta(), ColorBoleto(b, Dec), null);
                foreach (var gr in g.rt.GetComponentsInChildren<Graphic>()) gr.raycastTarget = false;
                fantasma = g.rt;
                UI.Ubicar(fantasma, new Vector2(0.5f, 0.5f), Vector2.zero, origen.rect.size);
            }
            RectTransformUtility.ScreenPointToWorldPointInRectangle(Pa.overlay, e.position, e.pressEventCamera, out var w);
            fantasma.position = w;
        }

        void Borrar()
        {
            if (fantasma != null) Object.Destroy(fantasma.gameObject);
            fantasma = null;
        }

        bool SobreLaVia(PointerEventData e) => RectTransformUtility.RectangleContainsScreenPoint(Pa.viaRT, e.position, e.pressEventCamera);

        void Avisar(string s, Color c) { mensaje.text = s; mensaje.color = c; }

        bool Pasado()
        {
            int sentido = P.Meta.Valor.ToDouble() >= P.Inicio.ToDouble() ? 1 : -1;
            return (Meta - Donde()).Signo * sentido < 0;
        }

        /// <summary>"0 + 3 × 1/4": los saltos iguales se agrupan.</summary>
        string Cuenta()
        {
            string s = UI.M(Num(P.Inicio));
            foreach (var g in ruta.GroupBy(x => x))
            {
                var b = todos[g.Key];
                int n = g.Count();
                if (n > 1 && b.operacion == "suma" && b.Valor != Racional.Parse("1") && b.Valor != Racional.Parse("-1"))
                {
                    bool neg = b.Valor.Signo < 0;
                    var abs = neg ? -b.Valor : b.Valor;
                    s += (neg ? " " + Racional.Menos + " " : " + ") + n + " × " + UI.M(Num(abs));
                }
                else for (int k = 0; k < n; k++) s += b.Cuenta(false);
            }
            return s;
        }

        void Refrescar()
        {
            for (int i = 0; i < mano.Count; i++)
            {
                var b = todos[i];
                int quedan = Disponibles(i);
                mano[i].rt.gameObject.SetActive(i < Base || quedan > 0);
                mano[i].rt.localScale = Vector3.one;
                copias[i].text = i < Base && b.Copias > 1 ? "×" + quedan : "";
                // un repetible que ya está en la vía se ve apagado: para cambiar la cantidad hay que sacarlo
                UI.Atenuar(mano[i], ColorBoleto(b, Dec), quedan <= 0 || (Repetible(i) && Usados(i) > 0));
            }
            UI.Limpiar(filaVia);
            fichas.Clear();
            float x = 0;
            foreach (var g in ruta.GroupBy(v => v))
            {
                int i = g.Key;
                var b = todos[i];
                string t = b.Etiqueta() + (g.Count() > 1 ? "  ×" + g.Count() : "");
                var bt = Boleto(filaVia, t, ColorBoleto(b, Dec), () => PedirSacar(i));
                float w = Mathf.Clamp(UnaLinea(bt.texto) + 90, 190, 480);
                UI.Ubicar(bt.rt, new Vector2(0, 0.5f), new Vector2(x, 0), new Vector2(w, 84));
                Ajustar(bt.texto, w - 70);
                x += w + 18;
                fichas[i] = bt;
                var a = bt.rt.gameObject.AddComponent<Arrastre>();
                a.alArrastrar = e => Arrastrar(bt.rt, b, e);
                a.alSoltar = e => { Borrar(); if (!SobreLaVia(e)) PedirSacar(i); };
            }
            var pos = Donde();
            contador.text = Cuenta() + (ruta.Count > 0 ? " = " + UI.M(Num(pos)) : "");
            // desde el comienzo dice cuánto falta y hacia dónde, para quien no sabe por dónde empezar
            if (pos == Meta) Avisar("¡Llegaste!", Paleta.Racionales);
            else
            {
                var d = Meta - pos;
                // hacia dónde falta, en las mismas palabras de los boletos: avanzar o retroceder
                string hacia = d.Signo > 0 ? " hacia adelante" : " hacia atrás";
                if (d.Signo < 0) d = -d;
                if (Pasado()) Avisar("Te pasaste por " + UI.M(Num(d)) + ": saca un boleto.", Paleta.Error);
                else Avisar("Te faltan " + UI.M(Num(d)) + hacia, Paleta.Via);
            }
        }
    }
}
