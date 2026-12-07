using System;

namespace Prog07_RadixIdentificadores
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 7: NÚMEROS DE IDENTIFICACIÓN (RADIX SORT) ===");
            int[] ids = ObtenerDatos();

            Console.WriteLine("\n--- IDs Originales ---");
            Mostrar(ids);

            RadixSort(ids);

            Console.WriteLine("\n--- IDs Ordenados ---");
            Mostrar(ids);
            Console.ReadKey();
        }

        static int[] ObtenerDatos()
        {
            int n;
            do { Console.Write("Cantidad de IDs: "); } while (!int.TryParse(Console.ReadLine(), out n) || n < 1);
            int[] arr = new int[n];
            Console.Write("¿Generar aleatorios (S) o capturar (N)?: ");
            if (Console.ReadLine().ToUpper() == "S")
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++) arr[i] = rnd.Next(0, 9999);
            }
            else
            {
                for (int i = 0; i < n; i++)
                    do { Console.Write($"ID {i + 1} (no negativo): "); } while (!int.TryParse(Console.ReadLine(), out arr[i]) || arr[i] < 0);
            }
            return arr;
        }

        // Radix Sort: procesa dígito por dígito (exp = 1 unidades, 10 decenas, 100 centenas...)
        static void RadixSort(int[] arr)
        {
            int max = ObtenerMaximo(arr);
            // Cada iteración ordena según el dígito correspondiente a 'exp'
            for (int exp = 1; max / exp > 0; exp *= 10)
                ConteoPorDigito(arr, exp);
        }

        static void ConteoPorDigito(int[] arr, int exp)
        {
            int n = arr.Length;
            int[] salida = new int[n]; // Arreglo auxiliar de distribución
            int[] conteo = new int[10]; // Cubetas para dígitos 0 al 9

            // 1. Contar ocurrencias del dígito actual (unidades, decenas, centenas, etc.)
            for (int i = 0; i < n; i++)
                conteo[(arr[i] / exp) % 10]++;

            // 2. Acumular conteos para saber la posición final de cada dígito
            for (int i = 1; i < 10; i++)
                conteo[i] += conteo[i - 1];

            // 3. Construir el arreglo auxiliar recorriendo de derecha a izquierda (estabilidad)
            for (int i = n - 1; i >= 0; i--)
            {
                int digito = (arr[i] / exp) % 10;
                salida[conteo[digito] - 1] = arr[i];
                conteo[digito]--;
            }

            // 4. Copiar el resultado de la pasada al arreglo original
            for (int i = 0; i < n; i++)
                arr[i] = salida[i];
        }

        static int ObtenerMaximo(int[] arr)
        {
            int max = arr[0];
            for (int i = 1; i < arr.Length; i++) if (arr[i] > max) max = arr[i];
            return max;
        }

        static void Mostrar(int[] arr) => Console.WriteLine(string.Join(", ", arr));
    }
}