using System;
using System.IO;

namespace Prog13_MezclaNaturalCalificaciones
{
    internal class Program
    {
        static void Main()
        {
            string archivo = "calificaciones.txt", f1 = "nat_aux1.txt", f2 = "nat_aux2.txt";
            Console.WriteLine("=== PROGRAMA 13: MEZCLA NATURAL (CALIFICACIONES) ===");

            // Secuencia parcialmente ordenada para aprovechar corridas naturales
            File.WriteAllLines(archivo, new[] { "70", "85", "92", "60", "75", "88", "50", "95", "100", "65" });

            Console.WriteLine("\n--- Archivo Original ---");
            Console.WriteLine(string.Join(", ", File.ReadAllLines(archivo)));

            MezclaNatural(archivo, f1, f2);

            Console.WriteLine("\n--- Archivo Ordenado ---");
            Console.WriteLine(string.Join(", ", File.ReadAllLines(archivo)));
            Console.ReadKey();
        }

        // Detecta tramos ya ordenados (corridas), los reparte y fusiona hasta que quede 1 sola corrida
        static void MezclaNatural(string origen, string f1, string f2)
        {
            int pasada = 0;
            while (true)
            {
                pasada++;
                int corridas = DistribuirCorridas(origen, f1, f2);
                Console.WriteLine($"Pasada {pasada}: {corridas} corrida(s) natural(es) detectada(s).");
                if (corridas <= 1) break;
                FusionarCorridas(origen, f1, f2);
            }
        }

        static int DistribuirCorridas(string origen, string f1, string f2)
        {
            int corridas = 0;
            using (var sr = new StreamReader(origen))
            using (var sw1 = new StreamWriter(f1))
            using (var sw2 = new StreamWriter(f2))
            {
                bool aPrimero = true;
                int anterior = int.MinValue;
                while (!sr.EndOfStream)
                {
                    int actual = int.Parse(sr.ReadLine());
                    if (corridas == 0) corridas = 1;
                    else if (actual < anterior) // Fin de corrida natural
                    {
                        aPrimero = !aPrimero;
                        corridas++;
                    }
                    (aPrimero ? sw1 : sw2).WriteLine(actual);
                    anterior = actual;
                }
            }
            return corridas;
        }

        static void FusionarCorridas(string destino, string f1, string f2)
        {
            using (var sr1 = new StreamReader(f1))
            using (var sr2 = new StreamReader(f2))
            using (var sw = new StreamWriter(destino))
            {
                string s1 = sr1.ReadLine(), s2 = sr2.ReadLine();
                while (s1 != null || s2 != null)
                {
                    int ant1 = int.MinValue, ant2 = int.MinValue;
                    bool fin1 = (s1 == null), fin2 = (s2 == null);

                    while (!fin1 || !fin2)
                    {
                        if (!fin1 && (fin2 || int.Parse(s1) <= int.Parse(s2)))
                        {
                            sw.WriteLine(s1);
                            ant1 = int.Parse(s1);
                            s1 = sr1.ReadLine();
                            fin1 = (s1 == null || int.Parse(s1) < ant1);
                        }
                        else if (!fin2)
                        {
                            sw.WriteLine(s2);
                            ant2 = int.Parse(s2);
                            s2 = sr2.ReadLine();
                            fin2 = (s2 == null || int.Parse(s2) < ant2);
                        }
                    }
                }
            }
        }
    }
}