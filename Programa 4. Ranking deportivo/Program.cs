using System;

namespace Prog04_QuicksortRanking
{
    struct Participante { public string Nombre; public int Puntos; }

    internal class Program
    {
        static int comparaciones = 0, intercambios = 0;

        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 4: RANKING DEPORTIVO (QUICKSORT) ===");
            Participante[] torneo = Capturar();

            Console.WriteLine("\n--- Participantes (Sin ordenar) ---");
            Mostrar(torneo, false);

            QuickSortDesc(torneo, 0, torneo.Length - 1);

            Console.WriteLine("\n--- RANKING FINAL (Mayor a Menor) ---");
            Mostrar(torneo, true);
            Console.WriteLine($"\nComparaciones: {comparaciones} | Intercambios: {intercambios}");
            Console.ReadKey();
        }

        static Participante[] Capturar()
        {
            int n;
            do { Console.Write("Número de participantes: "); } while (!int.TryParse(Console.ReadLine(), out n) || n < 1);
            Participante[] arr = new Participante[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nombre participante {i + 1}: ");
                arr[i].Nombre = Console.ReadLine();
                do { Console.Write("Puntuación: "); } while (!int.TryParse(Console.ReadLine(), out arr[i].Puntos) || arr[i].Puntos < 0);
            }
            return arr;
        }

        // Quicksort adaptado para ordenar descendentemente (>= pivote)
        static void QuickSortDesc(Participante[] arr, int izq, int der)
        {
            if (izq < der)
            {
                int piv = ParticionarDesc(arr, izq, der);
                QuickSortDesc(arr, izq, piv - 1);
                QuickSortDesc(arr, piv + 1, der);
            }
        }

        static int ParticionarDesc(Participante[] arr, int izq, int der)
        {
            int pivote = arr[der].Puntos;
            int i = izq - 1;
            for (int j = izq; j < der; j++)
            {
                comparaciones++;
                if (arr[j].Puntos >= pivote)
                {
                    i++;
                    Participante temp = arr[i]; arr[i] = arr[j]; arr[j] = temp;
                    intercambios++;
                }
            }
            Participante tmp = arr[i + 1]; arr[i + 1] = arr[der]; arr[der] = tmp;
            intercambios++;
            return i + 1;
        }

        static void Mostrar(Participante[] arr, bool conPosicion)
        {
            for (int i = 0; i < arr.Length; i++)
                Console.WriteLine(conPosicion
                    ? $"#{i + 1,-3} | {arr[i].Nombre,-18} | {arr[i].Puntos} pts"
                    : $"{arr[i].Nombre,-18} | {arr[i].Puntos} pts");
        }
    }
}