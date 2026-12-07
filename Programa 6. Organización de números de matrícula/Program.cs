using System;

namespace Prog06_ShellSortMatriculas
{
    internal class Program
    {
        static void Main()
        {
            string continuar;
            do
            {
                Console.Clear();
                Console.WriteLine("=== PROGRAMA 6: MATRÍCULAS (SHELLSORT) ===");
                int[] matriculas = CapturarMatriculas();

                Console.WriteLine("\n--- Matrículas Originales ---");
                Mostrar(matriculas);

                ShellSort(matriculas);

                Console.WriteLine("\n--- Matrículas Ordenadas ---");
                Mostrar(matriculas);

                Console.Write("\n¿Desea repetir con otra secuencia? (S/N): ");
                continuar = Console.ReadLine().ToUpper();
            } while (continuar == "S");
        }

        static int[] CapturarMatriculas()
        {
            int n;
            do { Console.Write("Cantidad de matrículas (mínimo 15): "); }
            while (!int.TryParse(Console.ReadLine(), out n) || n < 15);

            int[] arr = new int[n];
            Console.Write("¿Generar automáticamente (S) o capturar (N)?: ");
            if (Console.ReadLine().ToUpper() == "S")
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++) arr[i] = rnd.Next(20200000, 20269999);
            }
            else
            {
                for (int i = 0; i < n; i++)
                    do { Console.Write($"Matrícula {i + 1}: "); } while (!int.TryParse(Console.ReadLine(), out arr[i]) || arr[i] <= 0);
            }
            return arr;
        }

        static void ShellSort(int[] arr)
        {
            for (int gap = arr.Length / 2; gap > 0; gap /= 2)
                for (int i = gap; i < arr.Length; i++)
                {
                    int temp = arr[i], j = i;
                    while (j >= gap && arr[j - gap] > temp)
                    {
                        arr[j] = arr[j - gap];
                        j -= gap;
                    }
                    arr[j] = temp;
                }
        }

        static void Mostrar(int[] arr) => Console.WriteLine(string.Join(", ", arr));
    }
}