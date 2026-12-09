using System.Collections.Generic;
using System.Linq;
using Linea0.Datos;
using Linea0.Matematica;
using NUnit.Framework;

public class NivelesTests
{
    static DatosNiveles D => CargadorNiveles.Datos;
    static Racional R(string s) => Racional.Parse(s);
    static IEnumerable<Puzzle> DeTipo(TipoPuzzle t) => D.puzzles.Where(p => p.Tipo == t);

    static readonly string[] Ids =
    {
        "0.1", "0.2", "1.1", "1.2", "1.3", "1.4", "1.5",
        "2.1", "2.2", "2.3", "2.4", "2.5", "2.6",
        "3.1", "3.2", "3.3", "3.4", "3.5",
        "4.1", "4.2", "4.3", "4.4", "4.5", "4.6",
        "5.1", "5.2", "5.3", "5.4", "5.5", "5.6", "5.7", "5.8"
    };

    // Respuesta correcta según el GDD (no solo el índice).
    static readonly Dictionary<string, string> RespuestaGdd = new Dictionary<string, string>
    {
        { "1.5", "15" }, { "2.6", "−7" }, { "3.5", "3/4" }, { "4.6", "0,75" }, { "5.5", "−1" },
        { "5.6", "−0,75" }, { "5.7", "−1,5" }
    };

    [Test] public void TodosLosPuzzlesDelGdd()
    {
        CollectionAssert.AreEquivalent(Ids, D.puzzles.Select(p => p.id).ToArray());
        foreach (var p in D.puzzles)
        {
            Assert.IsTrue(p.esencial, p.id + " esencial");
            Assert.AreEqual(p.zona.ToString(), p.id.Split('.')[0], p.id);
            Assert.DoesNotThrow(() => { var _ = p.Tipo; }, p.id);
            Assert.IsFalse(string.IsNullOrEmpty(p.frasePedido), p.id + " pedido");
            if (p.alternativas != null && p.alternativas.Length > 0)
            {
                Assert.AreEqual(4, p.alternativas.Length, p.id);
                Assert.That(p.correcta, Is.InRange(0, 3), p.id);
            }
        }
        Assert.AreEqual(6, D.zonas.Length);
    }

    [Test] public void RespuestasSonLasDelGdd()
    {
        foreach (var kv in RespuestaGdd)
        {
            var p = CargadorNiveles.Puzzle(kv.Key);
            Assert.AreEqual(kv.Value, p.alternativas[p.correcta], kv.Key);
        }
    }

    /// <summary>Todas las combinaciones de boletos (0..copias de cada uno, sin pasar del máximo de distintos)
    /// que llegan a la meta. Los saltos solo suman, así que el orden no cambia el final.</summary>
    static IEnumerable<int[]> Llegan(Puzzle p)
    {
        var todos = p.Todos;
        int baseMano = p.mano == null ? 0 : p.mano.Length;
        var n = new int[todos.Length];
        var res = new List<int[]>();
        void Rec(int i, Racional pos, int distintos, int total)
        {
            if (i == todos.Length)
            {
                if (total > 0 && pos == p.Meta.Valor) res.Add((int[])n.Clone());
                return;
            }
            int copias = i < baseMano ? todos[i].Copias : 1;
            var q = pos;
            for (int k = 0; k <= copias; k++)
            {
                n[i] = k;
                int d = distintos + (k > 0 ? 1 : 0);
                if (d <= p.MaxDistintos) Rec(i + 1, q, d, total + k);
                q = todos[i].Aplicar(q);
            }
            n[i] = 0;
        }
        Rec(0, p.Inicio, 0, 0);
        return res;
    }

    [Test] public void BoletosSolucionUnica()
    {
        foreach (var p in DeTipo(TipoPuzzle.Boletos))
        {
            var todos = p.Todos;
            var pos = p.Inicio;
            foreach (int i in p.solucion) pos = todos[i].Aplicar(pos);
            Assert.AreEqual(p.Meta.Valor, pos, p.id + ": la solución del GDD no llega");

            var esperado = Enumerable.Range(0, todos.Length).Select(i => p.solucion.Count(x => x == i)).ToArray();
            var llegan = Llegan(p).ToList();
            Assert.AreEqual(1, llegan.Count, p.id + ": solución única");
            CollectionAssert.AreEqual(esperado, llegan[0], p.id);
        }
    }

    [Test] public void LaDemostracionNuncaEsLaSolucion()
    {
        // la demo suelta el último boleto de la mano; no puede dejar al tren en la meta
        foreach (var p in D.puzzles.Where(x => x.demo > 0))
        {
            var b = p.mano[p.mano.Length - 1];
            var pos = p.Inicio;
            for (int k = 0; k < p.demo; k++) pos = b.Aplicar(pos);
            Assert.AreNotEqual(p.Meta.Valor, pos, p.id + ": la demo llega a la meta");
            Assert.IsTrue(p.demo <= b.Copias, p.id + ": la demo usa más copias de las que hay");
        }
    }

    [Test] public void AntesDelChoqueNoSeLlega()
    {
        foreach (var p in D.puzzles.Where(x => x.manoChoque != null && x.manoChoque.Length > 0))
            foreach (var b in p.manoChoque)
            {
                var pos = p.Inicio;
                for (int k = 0; k < b.Copias; k++)
                {
                    pos = b.Aplicar(pos);
                    Assert.AreNotEqual(p.Meta.Valor, pos, p.id);
                }
                Assert.IsTrue(pos > p.Meta.Valor, p.id + ": tiene que poder pasarse");
            }
    }

    [Test] public void En24SeSacaElNegativo()
    {
        // la vía parte con +5, −3 y +2 (el tren en 4); hay que decidir cuál sacar: solo sacar el −3 llega a 7
        var p = CargadorNiveles.Puzzle("2.4");
        var t = p.Todos;
        Assert.AreEqual(R("4"), t[2].Aplicar(t[1].Aplicar(t[0].Aplicar(p.Inicio))));
        Assert.AreEqual(R("7"), t[2].Aplicar(t[0].Aplicar(p.Inicio)));
        Assert.AreNotEqual(R("7"), t[2].Aplicar(t[1].Aplicar(p.Inicio)), "sacar el +5 no llega");
        Assert.AreNotEqual(R("7"), t[1].Aplicar(t[0].Aplicar(p.Inicio)), "sacar el +2 no llega");
    }

    [Test] public void SinViaYJerarquia()
    {
        foreach (var p in DeTipo(TipoPuzzle.SinVia))
        {
            var v = Expresion.EvaluarJerarquia(p.expresion);
            Assert.AreEqual(v, R(p.alternativas[p.correcta]), p.id);
            if (p.comprobacion == "viaje")
            {
                var pos = p.Inicio;
                foreach (var b in p.mano) pos = b.Aplicar(pos);
                Assert.AreEqual(v, pos, p.id + " comprobación");
            }
            if (p.comprobacion == "repartir") Assert.AreEqual(v, new Racional(p.cantidad, p.vagones), p.id);
        }
        foreach (var p in DeTipo(TipoPuzzle.Jerarquia))
            Assert.AreEqual(R(p.meta), Expresion.EvaluarJerarquia(p.expresion), p.id);
        Assert.AreEqual(R("2"), Expresion.EvaluarIzqDer(CargadorNiveles.Puzzle("5.5").expresion));
    }

    [Test] public void Serpiente()
    {
        foreach (var p in DeTipo(TipoPuzzle.Serpiente))
        {
            Assert.AreEqual(R(p.alternativas[p.correcta]), Expresion.EvaluarIzqDer(p.expresion), p.id);
            Assert.AreEqual(p.Inicio, Expresion.Tokenizar(p.expresion)[0].Valor, p.id);
        }
    }

    [Test] public void ContarSaltos()
    {
        foreach (var p in DeTipo(TipoPuzzle.ContarSaltos))
            Assert.AreEqual((R(p.tramo[1]) - R(p.tramo[0])) / R(p.salto), R(p.alternativas[p.correcta]), p.id);
    }

    [Test] public void RepartirYContar()
    {
        foreach (var p in DeTipo(TipoPuzzle.Repartir))
            Assert.AreEqual(new Racional(p.cantidad / p.vagones), R(p.alternativas[p.correcta]), p.id);
        foreach (var p in DeTipo(TipoPuzzle.Contar))
            Assert.AreEqual(new Racional(p.cantidad), R(p.alternativas[p.correcta]), p.id);
    }

    static bool DivisorAlcanza(Racional ini, Racional meta, int dialFijo, Racional max)
    {
        for (int partes = 1; partes <= 12; partes++)
        {
            if (dialFijo > 0 && partes != dialFijo) continue;
            for (int k = 0; ini + new Racional(k, partes) <= max; k++)
                if (ini + new Racional(k, partes) == meta) return true;
        }
        return false;
    }

    [Test] public void DivisorAlcanzable()
    {
        foreach (var p in DeTipo(TipoPuzzle.Divisor))
        {
            Assert.IsTrue(DivisorAlcanza(p.Inicio, p.Meta.Valor, p.dialFijo, p.RangoMax), p.id);
            Assert.AreEqual(p.Meta.Valor, p.Inicio + new Racional(p.avanceSolucion, p.partesSolucion), p.id + " solución");
            if (p.dialFijo > 0) Assert.AreEqual(p.dialFijo, p.partesSolucion, p.id);
        }
    }

    [Test] public void LupaAlcanzable()
    {
        foreach (var p in DeTipo(TipoPuzzle.Lupa))
        {
            var m = p.Meta.Valor;
            Assert.That(m >= p.RangoMin && m <= p.RangoMax, p.id + " fuera de la vía");
            if (p.guion == "periodico")
            {
                Assert.IsFalse((m * 1000).EsEntero, p.id + " debería no terminar");
                Assert.AreEqual(m, new Racional(p.avanceSolucion, p.partesSolucion), p.id);
            }
            else Assert.IsTrue((m * 1000).EsEntero, p.id + ": la lupa llega hasta milésimas");
        }
    }

    [Test] public void Clasificar()
    {
        foreach (var p in DeTipo(TipoPuzzle.Clasificar))
        {
            Assert.AreEqual(p.cartas.Length, p.regiones.Length);
            for (int i = 0; i < p.cartas.Length; i++)
            {
                var pos = Posicion.Parse(p.cartas[i]);
                string reg = !pos.EsRacional ? "I" : !pos.Valor.EsEntero ? "Q" : pos.Valor.Signo > 0 ? "N" : "Z";
                Assert.AreEqual(reg, p.regiones[i], p.id + " " + p.cartas[i]);
            }
        }
    }

    [Test] public void Controles()
    {
        string[] correctas = { "15", "2", "1/2", "0,3", "√2", "0" };
        Assert.AreEqual(6, D.control.Length);
        for (int i = 0; i < 6; i++)
        {
            var q = D.control[i];
            Assert.AreEqual(4, q.alternativas.Length);
            Assert.AreEqual(correctas[i], q.alternativas[q.correcta], "Control " + q.numero);
        }
        Assert.AreEqual(R("15"), 5 * R("3"));
        Assert.AreEqual(R("2"), R("-1") + 3);
        Assert.AreEqual(R("4/8"), R("1/2"));
        Assert.AreEqual(R("3/10"), R("0,3"));
        Assert.AreEqual(R("0"), Expresion.EvaluarJerarquia(D.control[5].texto.Replace("¿Cuánto es ", "").Replace("?", "")));
    }
}
