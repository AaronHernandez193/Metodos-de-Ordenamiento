using System;

namespace Prog10_IntercalacionGrupos
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 10: CONSOLIDACIÓN DE DOS GRUPOS (INTERCALACIÓN) ===");
            double[] grupoA = CapturarGrupo("Grupo A");
            double[] grupoB = CapturarGrupo("Grupo B");

            // Ordenamiento previo sencillo (Burbuja)
            Burbuja(grupoA);
            Burbuja(grupoB);

            double[] consolidado = Intercalar(grupoA, grupoB, out int comparaciones);

            Console.WriteLine("\nGrupo A ordenado: " + string.Join(", ", grupoA));
            Console.WriteLine("Grupo B ordenado: " + string.Join(", ", grupoB));
            Console.WriteLine("\n--- Lista Consolidada ---");
            Console.WriteLine(string.Join(", ", consolidado));
            Console.WriteLine($"\nComparaciones durante la intercalación: {comparaciones}");
            Console.ReadKey();
        }

        static double[] CapturarGrupo(string nombre)
        {
            int n;
            do { Console.Write($"Cantidad de calificaciones en {nombre}: "); } while (!int.TryParse(Console.ReadLine(), out n) || n < 1);
            double[] arr = new double[n];
            for (int i = 0; i < n; i++)
                do { Console.Write($"  {nombre} - Calificación {i + 1} (0-100): "); }
                while (!double.TryParse(Console.ReadLine(), out arr[i]) || arr[i] < 0 || arr[i] > 100);
            return arr;
        }

        static void Burbuja(double[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - 1 - i; j++)
                    if (arr[j] > arr[j + 1])
                    { double t = arr[j]; arr[j] = arr[j + 1]; arr[j + 1] = t; }
        }

        static double[] Intercalar(double[] a, double[] b, out int comp)
        {
            comp = 0;
            double[] c = new double[a.Length + b.Length];
            int i = 0, j = 0, k = 0;
            while (i < a.Length && j < b.Length)
            {
                comp++;
                c[k++] = (a[i] <= b[j]) ? a[i++] : b[j++];
            }
            while (i < a.Length) c[k++] = a[i++];
            while (j < b.Length) c[k++] = b[j++];
            return c;
        }
    }
}