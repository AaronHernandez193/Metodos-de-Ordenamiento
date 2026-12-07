using System;

namespace Prog09_IntercalacionListas
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 9: INTERCALACIÓN DE DOS LISTAS ORDENADAS ===");
            int[] listaA = CapturarListaOrdenada("Lista A");
            int[] listaB = CapturarListaOrdenada("Lista B");

            int[] resultado = Intercalar(listaA, listaB);

            Console.WriteLine("\n--- Listas de Entrada ---");
            Console.WriteLine("Lista A: " + string.Join(", ", listaA));
            Console.WriteLine("Lista B: " + string.Join(", ", listaB));
            Console.WriteLine("\n--- Lista Intercalada ---");
            Console.WriteLine("Salida : " + string.Join(", ", resultado));
            Console.ReadKey();
        }

        static int[] CapturarListaOrdenada(string nombre)
        {
            int n;
            do { Console.Write($"\nTamaño de {nombre}: "); } while (!int.TryParse(Console.ReadLine(), out n) || n < 1);
            int[] arr = new int[n];
            Console.WriteLine($"Ingrese los elementos de {nombre} en orden ascendente:");
            for (int i = 0; i < n; i++)
            {
                while (true)
                {
                    Console.Write($"  [{i}]: ");
                    if (int.TryParse(Console.ReadLine(), out int val) && (i == 0 || val >= arr[i - 1]))
                    {
                        arr[i] = val;
                        break;
                    }
                    Console.WriteLine("  Valor inválido. Debe ser entero y mayor o igual al anterior.");
                }
            }
            return arr;
        }

        // Intercalación lineal O(n + m) usando tres índices
        static int[] Intercalar(int[] a, int[] b)
        {
            int[] c = new int[a.Length + b.Length];
            int i = 0, j = 0, k = 0;

            while (i < a.Length && j < b.Length)
                c[k++] = (a[i] <= b[j]) ? a[i++] : b[j++];

            while (i < a.Length) c[k++] = a[i++];
            while (j < b.Length) c[k++] = b[j++];
            return c;
        }
    }
}