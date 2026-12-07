using System;

namespace Prog03_QuicksortNumeros
{
    internal class Program
    {
        static int comparaciones = 0;
        static int llamadasRecursivas = 0;

        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 3: CLASIFICACIÓN DE NÚMEROS (QUICKSORT) ===");
            int[] datos = ObtenerDatos(20);

            Console.WriteLine("\n--- Arreglo Original ---");
            Mostrar(datos);

            QuickSort(datos, 0, datos.Length - 1);

            Console.WriteLine("\n--- Arreglo Ordenado ---");
            Mostrar(datos);
            Console.WriteLine($"\nComparaciones: {comparaciones} | Llamadas recursivas: {llamadasRecursivas}");
            Console.ReadKey();
        }

        static int[] ObtenerDatos(int n)
        {
            int[] arr = new int[n];
            Console.Write($"¿Generar {n} números aleatorios (S) o capturar (N)?: ");
            if (Console.ReadLine().ToUpper() == "S")
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++) arr[i] = rnd.Next(1, 200);
            }
            else
            {
                for (int i = 0; i < n; i++)
                    do { Console.Write($"Número {i + 1}: "); } while (!int.TryParse(Console.ReadLine(), out arr[i]));
            }
            return arr;
        }

        // Divide y vencerás: selecciona pivote, particiona y ordena subarreglos
        static void QuickSort(int[] arr, int izq, int der)
        {
            llamadasRecursivas++;
            if (izq < der)
            {
                int indicePivote = Particionar(arr, izq, der);
                QuickSort(arr, izq, indicePivote - 1);
                QuickSort(arr, indicePivote + 1, der);
            }
        }

        static int Particionar(int[] arr, int izq, int der)
        {
            int pivote = arr[der];
            int i = izq - 1;
            for (int j = izq; j < der; j++)
            {
                comparaciones++;
                if (arr[j] <= pivote)
                {
                    i++;
                    int temp = arr[i]; arr[i] = arr[j]; arr[j] = temp;
                }
            }
            int tmp = arr[i + 1]; arr[i + 1] = arr[der]; arr[der] = tmp;
            return i + 1;
        }

        static void Mostrar(int[] arr) => Console.WriteLine(string.Join(", ", arr));
    }
}