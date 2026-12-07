using System;
using System.IO;

namespace Prog12_MezclaDirectaTransacciones
{
    internal class Program
    {
        static void Main()
        {
            string archivo = "transacciones.csv", aux1 = "t_aux1.csv", aux2 = "t_aux2.csv";
            Console.WriteLine("=== PROGRAMA 12: MEZCLA DIRECTA (TRANSACCIONES) ===");

            int n;
            do { Console.Write("Cantidad de transacciones a generar: "); } while (!int.TryParse(Console.ReadLine(), out n) || n < 2);

            GenerarTransacciones(archivo, n);
            Console.WriteLine("\n--- Transacciones Originales ---");
            MostrarArchivo(archivo);

            int pasadas = MezclaDirecta(archivo, aux1, aux2, n);

            Console.WriteLine("\n--- Transacciones Ordenadas por No. de Operación ---");
            MostrarArchivo(archivo);
            Console.WriteLine($"\nResumen -> Registros procesados: {n} | Pasadas realizadas: {pasadas}");
            Console.ReadKey();
        }

        static void GenerarTransacciones(string ruta, int n)
        {
            Random rnd = new Random();
            using (StreamWriter sw = new StreamWriter(ruta))
            {
                for (int i = 0; i < n; i++)
                    sw.WriteLine($"{rnd.Next(10000, 99999)},${Math.Round(rnd.NextDouble() * 5000 + 50, 2):F2}");
            }
        }

        static int Clave(string l) => int.Parse(l.Split(',')[0]);

        static int MezclaDirecta(string origen, string f1, string f2, int n)
        {
            int pasadas = 0;
            for (int tam = 1; tam < n; tam *= 2)
            {
                pasadas++;
                using (var sr = new StreamReader(origen))
                using (var sw1 = new StreamWriter(f1))
                using (var sw2 = new StreamWriter(f2))
                {
                    bool turno = true;
                    while (!sr.EndOfStream)
                    {
                        for (int i = 0; i < tam && !sr.EndOfStream; i++)
                            (turno ? sw1 : sw2).WriteLine(sr.ReadLine());
                        turno = !turno;
                    }
                }

                using (var sr1 = new StreamReader(f1))
                using (var sr2 = new StreamReader(f2))
                using (var sw = new StreamWriter(origen))
                {
                    string l1 = sr1.ReadLine(), l2 = sr2.ReadLine();
                    while (l1 != null || l2 != null)
                    {
                        int c1 = 0, c2 = 0;
                        while (c1 < tam && c2 < tam && l1 != null && l2 != null)
                        {
                            if (Clave(l1) <= Clave(l2)) { sw.WriteLine(l1); l1 = sr1.ReadLine(); c1++; }
                            else { sw.WriteLine(l2); l2 = sr2.ReadLine(); c2++; }
                        }
                        while (c1 < tam && l1 != null) { sw.WriteLine(l1); l1 = sr1.ReadLine(); c1++; }
                        while (c2 < tam && l2 != null) { sw.WriteLine(l2); l2 = sr2.ReadLine(); c2++; }
                    }
                }
            }
            return pasadas;
        }

        static void MostrarArchivo(string ruta)
        {
            foreach (string l in File.ReadAllLines(ruta)) Console.WriteLine("  Op #" + l);
        }
    }
}