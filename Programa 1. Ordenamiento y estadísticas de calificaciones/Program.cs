using System;

namespace Prog01_BurbujaCalificaciones
{
    struct Estudiante { public string Nombre; public double Calificacion; }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 1: CALIFICACIONES (BURBUJA) ===");
            Estudiante[] lista = CapturarOGenerar();

            Console.Write("\nOrdenar (1) Ascendente o (2) Descendente: ");
            bool ascendente = Console.ReadLine() != "2";

            Console.WriteLine("\n--- Lista Original ---");
            Mostrar(lista);

            Burbuja(lista, ascendente, out int comparaciones, out int intercambios);

            Console.WriteLine($"\n--- Lista Ordenada ({(ascendente ? "Ascendente" : "Descendente")}) ---");
            Mostrar(lista);
            Console.WriteLine($"\nComparaciones: {comparaciones} | Intercambios: {intercambios}");
            Console.ReadKey();
        }

        static Estudiante[] CapturarOGenerar()
        {
            Console.Write("¿Desea (1) Capturar manualmente o (2) Generar aleatorios?: ");
            string op = Console.ReadLine();
            int n = LeerEntero("Cantidad de estudiantes: ", 1, 100);
            Estudiante[] arr = new Estudiante[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                if (op == "1")
                {
                    Console.Write($"Nombre del estudiante {i + 1}: ");
                    arr[i].Nombre = Console.ReadLine();
                    arr[i].Calificacion = LeerDouble("Calificación (0-100): ", 0, 100);
                }
                else
                {
                    arr[i].Nombre = $"Alumno_{i + 1}";
                    arr[i].Calificacion = Math.Round(rnd.NextDouble() * 40 + 60, 1);
                }
            }
            return arr;
        }

        // Algoritmo Burbuja: compara elementos adyacentes e intercambia si están fuera de orden
        static void Burbuja(Estudiante[] arr, bool asc, out int comp, out int interc)
        {
            comp = 0; interc = 0;
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    comp++;
                    bool condicion = asc
                        ? arr[j].Calificacion > arr[j + 1].Calificacion
                        : arr[j].Calificacion < arr[j + 1].Calificacion;

                    if (condicion)
                    {
                        Estudiante temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        interc++;
                    }
                }
            }
        }

        static void Mostrar(Estudiante[] arr)
        {
            foreach (var e in arr) Console.WriteLine($"{e.Nombre,-15} | {e.Calificacion:F1}");
        }

        static int LeerEntero(string msg, int min, int max)
        {
            int val;
            do { Console.Write(msg); } while (!int.TryParse(Console.ReadLine(), out val) || val < min || val > max);
            return val;
        }

        static double LeerDouble(string msg, double min, double max)
        {
            double val;
            do { Console.Write(msg); } while (!double.TryParse(Console.ReadLine(), out val) || val < min || val > max);
            return val;
        }
    }
}