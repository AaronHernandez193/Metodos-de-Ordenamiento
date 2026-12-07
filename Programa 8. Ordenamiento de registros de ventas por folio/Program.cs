using System;

namespace Prog08_RadixVentas
{
    struct Venta { public int Folio; public string Descripcion; public double Monto; }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 8: VENTAS POR FOLIO (RADIX SORT) ===");
            Venta[] ventas = GenerarVentas();

            Console.WriteLine("\n--- Ventas Originales ---");
            Mostrar(ventas);

            RadixSortVentas(ventas);

            Console.WriteLine("\n--- Ventas Ordenadas por Folio ---");
            Mostrar(ventas);
            Console.ReadKey();
        }

        static Venta[] GenerarVentas()
        {
            int n;
            do { Console.Write("Cantidad de ventas a generar: "); } while (!int.TryParse(Console.ReadLine(), out n) || n < 1);
            Venta[] arr = new Venta[n];
            Random rnd = new Random();
            string[] conceptos = { "Electrónica", "Papelería", "Mobiliario", "Software", "Accesorios" };

            for (int i = 0; i < n; i++)
            {
                arr[i].Folio = rnd.Next(1000, 99999);
                arr[i].Descripcion = conceptos[rnd.Next(conceptos.Length)];
                arr[i].Monto = Math.Round(rnd.NextDouble() * 4500 + 100, 2);
            }
            return arr;
        }

        // Ordena registros completos usando Folio como clave numérica no negativa
        static void RadixSortVentas(Venta[] arr)
        {
            int max = arr[0].Folio;
            for (int i = 1; i < arr.Length; i++) if (arr[i].Folio > max) max = arr[i].Folio;

            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                int n = arr.Length;
                Venta[] salida = new Venta[n];
                int[] conteo = new int[10];

                for (int i = 0; i < n; i++) conteo[(arr[i].Folio / exp) % 10]++;
                for (int i = 1; i < 10; i++) conteo[i] += conteo[i - 1];
                for (int i = n - 1; i >= 0; i--)
                {
                    int d = (arr[i].Folio / exp) % 10;
                    salida[conteo[d] - 1] = arr[i];
                    conteo[d]--;
                }
                for (int i = 0; i < n; i++) arr[i] = salida[i];
            }
        }

        static void Mostrar(Venta[] arr)
        {
            foreach (var v in arr) Console.WriteLine($"Folio: {v.Folio,-6} | {v.Descripcion,-12} | ${v.Monto:F2}");
        }
    }
}