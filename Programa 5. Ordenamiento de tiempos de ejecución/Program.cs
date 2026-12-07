using System;

namespace Prog05_ShellSortTiempos
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 5: TIEMPOS DE EJECUCIÓN (SHELLSORT) ===");
            double[] tiempos = ObtenerTiempos();

            Console.WriteLine("\n--- Tiempos Originales (ms) ---");
            Mostrar(tiempos);

            ShellSort(tiempos, out int comparaciones, out int movimientos);

            Console.WriteLine("\n--- Tiempos Ordenados (ms) ---");
            Mostrar(tiempos);
            Console.WriteLine($"\nComparaciones: {comparaciones} | Movimientos: {movimientos}");
            Console.ReadKey();
        }

        static double[] ObtenerTiempos()
        {
            int n;
            do { Console.Write("Cantidad de mediciones: "); } while (!int.TryParse(Console.ReadLine(), out n) || n < 1);
            double[] arr = new double[n];
            Console.Write("¿Generar aleatorios (S) o capturar (N)?: ");
            if (Console.ReadLine().ToUpper() == "S")
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++) arr[i] = Math.Round(rnd.NextDouble() * 500 + 1, 2);
            }
            else
            {
                for (int i = 0; i < n; i++)
                    do { Console.Write($"Tiempo {i + 1} (ms): "); } while (!double.TryParse(Console.ReadLine(), out arr[i]) || arr[i] < 0);
            }
            return arr;
        }

        // ShellSort: ordena elementos separados por un salto (gap) que se reduce a la mitad
        static void ShellSort(double[] arr, out int comp, out int mov)
        {
            comp = 0; mov = 0;
            int n = arr.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    double temp = arr[i];
                    int j = i;
                    while (j >= gap)
                    {
                        comp++;
                        if (arr[j - gap] > temp)
                        {
                            arr[j] = arr[j - gap];
                            mov++;
                            j -= gap;
                        }
                        else break;
                    }
                    arr[j] = temp;
                    mov++;
                }
            }
        }

        static void Mostrar(double[] arr) => Console.WriteLine(string.Join(" ms, ", arr) + " ms");
    }
}