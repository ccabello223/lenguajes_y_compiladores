using System;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese valor n");
        int n = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Ingrese numero x");
        double x = double.Parse(Console.ReadLine()!);

        Stopwatch sw = Stopwatch.StartNew();

        long[][] pascal = GenerarTrianguloPascal(n);

        long[] coef = pascal[n];

        string polinomio = GenerarPolinomio(coef);

        Console.WriteLine($"\nPolinomio (x+1)^{n} = {polinomio}\n");

        double resultado = CalcularFuncion(coef, x, true);

        sw.Stop();

        Console.WriteLine($"\nResultado f({x}) = {resultado}");
        Console.WriteLine($"Tiempo de ejucuacion: {sw.Elapsed.TotalMilliseconds}ms");

        GuardarResultadoTxt(n, x, polinomio,resultado, sw.Elapsed.TotalMilliseconds);

        Console.WriteLine("\nResultado guardado en 'resultado.txt'.");
    }

    static long[][] GenerarTrianguloPascal(int n)
    {
        long[][] pascal = new long[n + 1][];
        for (int i = 0; i <= n; i++)
        {
            pascal[i] = new long[i + 1];
            pascal[i][0] = 1;
            pascal[i][i] = 1;

            for (int j = 1; j < i; j++)
            {
                pascal[i][j] = pascal[i - 1][j - 1] + pascal[i - 1][j];
            }
        }
        return pascal;
    }

    static string GenerarPolinomio(long[] coef)
    {
        string polinomio = "";
        int n = coef.Length - 1;

        for (int i = 0; i <= n; i++)
        {
            int exp = n - i;
            polinomio += $"{coef[i]}";

            if (exp > 0)
                polinomio += $"x^{exp}";

            if (i < n)
                polinomio += " + ";
        }

        return polinomio;
    }

    static double CalcularFuncion(long[] coef, double x, bool mostrarPasos)
    {
        double resultado = 0;
        int n = coef.Length - 1;

        for (int i = 0; i <= n; i++)
        {
            int exp = n - i;
            double termino = coef[i] * Math.Pow(x, exp);
            resultado += termino;

            if (mostrarPasos)
                Console.WriteLine($"Término {i + 1}: {coef[i]} * ({x}^{exp}) = {termino}");
        }

        return resultado;
    }

    static void GuardarResultadoTxt(int n, double x, string polinomio, double resultado, double tiempoMs)
    {
        string contenido = $"Polinomio (x+1)^{n} = {polinomio}\n" +
                           $"Valor de x = {x}\n" +
                           $"Resultado f(x) = {resultado}\n" +
                           $"Tiempo de ejecución = {tiempoMs} ms\n";

        File.WriteAllText("resultado.txt", contenido);
    }

}

