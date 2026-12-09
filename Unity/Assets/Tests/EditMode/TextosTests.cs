using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Linea0.Datos;
using Linea0.Sala;
using NUnit.Framework;

public class TextosTests
{
    /// <summary>GDD 13.4, punto 6: ningún texto de pantalla pasa de 12 palabras. Los signos sueltos no cuentan.</summary>
    static int Palabras(string s) =>
        Regex.Replace(s, "<[^>]*>", "").Split(' ', '\n').Count(w => w.Any(char.IsLetterOrDigit));

    static IEnumerable<(string, string)> Textos()
    {
        var d = CargadorNiveles.Datos;
        foreach (var z in d.zonas) { yield return ("zona " + z.numero, z.anuncio); yield return ("boleto " + z.numero, z.boletoNuevoTexto);
            yield return ("ánimo " + z.numero, z.animo); yield return ("resumen " + z.numero, z.resumen); yield return ("ejemplo " + z.numero, z.resumenEjemplo); }
        foreach (var p in d.puzzles)
        {
            yield return (p.id + " pedido", p.frasePedido);
            yield return (p.id + " nombra", p.fraseNombre);
            yield return (p.id + " cuenta", p.cuentaEscrita);
            foreach (var s in (p.lineasGuion ?? new string[0]).Concat(p.pistas ?? new string[0])) yield return (p.id, s);
        }
        foreach (var q in d.control) yield return ("control " + q.numero, q.texto);
        foreach (var s in d.preguntasCierre) yield return ("cierre", s);
        foreach (var g in Guia.Datos.guias) foreach (var p in g.pasos) yield return ("guía " + g.clave, p.texto);
        foreach (var tu in Guia.Datos.tutorial) yield return ("tutorial " + tu.modo, tu.texto);
        foreach (var gl in Guia.Datos.glosario) yield return ("glosario " + gl.palabra, gl.texto);
        foreach (var a in Guia.Datos.avisos) yield return ("aviso " + a.clave, a.texto);
    }

    [Test] public void NingunTextoPasaDe12Palabras()
    {
        var largos = Textos().Where(t => !string.IsNullOrEmpty(t.Item2) && Palabras(t.Item2) > 12)
            .Select(t => t.Item1 + " (" + Palabras(t.Item2) + "): " + t.Item2).ToList();
        Assert.IsEmpty(largos, string.Join("\n", largos));
    }
}
