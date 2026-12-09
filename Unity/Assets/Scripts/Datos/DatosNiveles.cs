using System;
using Linea0.Matematica;

namespace Linea0.Datos
{
    public enum TipoPuzzle { Contar, Boletos, Repartir, Divisor, Lupa, ContarSaltos, SinVia, Compas, Rueda, Clasificar, Jerarquia, Serpiente, SinNombre }

    [Serializable]
    public class DatosNiveles
    {
        public Zona[] zonas;
        public Puzzle[] puzzles;
        public PreguntaControl[] control;
        public string[] preguntasCierre;
    }

    [Serializable]
    public class Zona
    {
        public int numero;
        public string nombre;
        public string conjunto;
        public string color;
        public string hora;
        public string anuncio;
        public string boletoNuevo;
        public string boletoNuevoTexto;
        public string animo;           // primera línea del resumen al cerrar la zona
        public string resumen;         // la regla de la zona, en una frase
        public string resumenEjemplo;  // una cuenta que la muestra
    }

    [Serializable]
    public class Boleto
    {
        public string operacion;   // suma, resta, mult, div, expreso, espejo
        public string valor;       // racional en texto
        public int repeticiones;   // expreso y viaje
        public int copias;         // cuántas veces se puede soltar (0 = una)
        public string[] pasos;     // solo viaje

        public int Copias => copias > 0 ? copias : 1;

        public Racional Valor => string.IsNullOrEmpty(valor) ? Racional.Cero : Racional.Parse(valor);

        /// <summary>Lo que hace el boleto con la posición. invertido = palanca Restar activa.</summary>
        public Racional Aplicar(Racional p, bool invertido = false)
        {
            switch (operacion)
            {
                case "suma": return invertido ? p - Valor : p + Valor;
                case "resta": return invertido ? p + Valor : p - Valor;
                case "mult": return p * Valor;
                case "div": return p / Valor;
                case "expreso": return invertido ? p - repeticiones * Valor : p + repeticiones * Valor;
                case "espejo": return -p;
                case "viaje":
                    foreach (var s in pasos) p += repeticiones * Racional.Parse(s);
                    return p;
            }
            throw new ArgumentException("Operación desconocida: " + operacion);
        }

        public bool Invertible => operacion == "suma" || operacion == "resta" || operacion == "expreso";

        static string Bonito(string v) => v.Replace('-', Racional.Menos);

        /// <summary>Texto del boleto: "+3", "−5", "× (−1)", "3 saltos de 4".</summary>
        public string Etiqueta()
        {
            string v = Bonito(valor ?? "");
            switch (operacion)
            {
                case "suma": return v.StartsWith(Racional.Menos.ToString()) ? v : "+" + v;
                case "resta": return Racional.Menos + v;
                case "mult": return "× " + (Valor.Signo < 0 ? "(" + v + ")" : v);
                case "div": return ": " + v;
                case "expreso": return repeticiones + " saltos de " + (Valor.Signo < 0 ? "(" + v + ")" : v);
                case "espejo": return "× (" + Racional.Menos + "1)";
                case "viaje": return repeticiones + " viajes de (" + Viaje() + ")";
            }
            return v;
        }

        string Viaje() => Bonito(string.Join(" + ", pasos));

        /// <summary>Trozo de cuenta escrita: " + 3", " − 5", " − (−3)", " + 3 × 4", " × (−1)".</summary>
        public string Cuenta(bool invertido)
        {
            string v = Bonito(valor ?? "");
            string abs = v.TrimStart(Racional.Menos);
            bool neg = Valor.Signo < 0;
            switch (operacion)
            {
                case "suma":
                    if (invertido) return " " + Racional.Menos + " " + (neg ? "(" + v + ")" : v);
                    return neg ? " " + Racional.Menos + " " + abs : " + " + v;
                case "resta":
                    return invertido ? " + " + v : " " + Racional.Menos + " " + v;
                case "mult": return " × " + (neg ? "(" + v + ")" : v);
                case "div": return " : " + v;
                case "expreso":
                    string s = repeticiones + " × " + (neg ? "(" + v + ")" : v);
                    return (invertido ? " " + Racional.Menos + " " : " + ") + s;
                case "espejo": return " × (" + Racional.Menos + "1)";
                case "viaje": return " + (" + Viaje() + ") × " + repeticiones;
            }
            return "";
        }
    }

    [Serializable]
    public class Puzzle
    {
        public string id;
        public int zona;
        public string tipo;
        public bool esencial;
        public bool sinPuntos;

        public string inicio;
        public string meta;
        public string letreroMeta;
        public Boleto[] mano;
        public Boleto[] rutaInicial; // boletos que ya están en la vía
        public Boleto[] manoChoque;  // mano antes del boleto nuevo
        public int subdivisionChoque;
        public int demo;             // 0 = sin demostración; si no, cuántas veces prueba el tren el boleto nuevo antes de pedir
        public int casillas;
        public string[] rangoVia;
        public int subdivision;
        public string estiloEstacion;

        public string hablante;
        public string frasePedido;
        public string fraseNombre;
        public string cuentaEscrita;
        public string[] pistas;
        public string[] lineasGuion;

        public string[] alternativas;
        public int correcta = -1; // índice desde 0

        public int[] solucion;    // índices de la mano, en orden
        public int[] invertidos;  // posiciones de la solución que van con la palanca Restar
        public bool palanca;

        public int dialFijo;
        public int partesSolucion;
        public int avanceSolucion;

        public string guion;
        public string salto;
        public string[] tramo;
        public string expresion;
        public string resultadoErrado;

        public int cantidad;
        public int vagones;
        public string[] cartas;
        public string[] regiones;
        public string comprobacion;

        /// <summary>Mano seguida de los boletos que parten en la vía. La solución indexa esta lista.</summary>
        public Boleto[] Todos
        {
            get
            {
                var l = new System.Collections.Generic.List<Boleto>();
                if (mano != null) l.AddRange(mano);
                if (rutaInicial != null) l.AddRange(rutaInicial);
                return l.ToArray();
            }
        }

        /// <summary>Máximo de boletos distintos en la vía.</summary>
        public int MaxDistintos => casillas > 0 ? casillas : Todos.Length;

        public TipoPuzzle Tipo => (TipoPuzzle)Enum.Parse(typeof(TipoPuzzle), tipo);
        public Racional Inicio => string.IsNullOrEmpty(inicio) ? Racional.Cero : Racional.Parse(inicio);
        public Posicion Meta => Posicion.Parse(meta);
        public Racional RangoMin => rangoVia != null && rangoVia.Length == 2 ? Racional.Parse(rangoVia[0]) : -1;
        public Racional RangoMax => rangoVia != null && rangoVia.Length == 2 ? Racional.Parse(rangoVia[1]) : 6;

        /// <summary>Se escribe con decimales si alguno de sus números usa coma.</summary>
        public bool UsaDecimales
        {
            get
            {
                if ((inicio ?? "").Contains(",") || (meta ?? "").Contains(",") || (expresion ?? "").Contains(",") || (salto ?? "").Contains(",")) return true;
                if (mano != null) foreach (var b in mano) if ((b.valor ?? "").Contains(",")) return true;
                return false;
            }
        }
    }

    [Serializable]
    public class PreguntaControl
    {
        public int numero;
        public string texto;
        public string[] alternativas;
        public int correcta; // índice desde 0
    }
}
