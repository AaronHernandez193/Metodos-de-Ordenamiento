using System;
using System.IO;

namespace Prog11_MezclaDirectaAlumnos
{
    internal class Program
    {
        static void Main()
        {
            string archivo = "alumnos.csv", aux1 = "aux1.csv", aux2 = "aux2.csv";
            Console.WriteLine("=== PROGRAMA 11: MEZCLA DIRECTA (ARCHIVO DE ALUMNOS) ===");

            CrearArchivoInicial(archivo);
            Console.WriteLine("\n--- Contenido Original (alumnos.csv) ---");
            MostrarArchivo(archivo);

            MezclaDirecta(archivo, aux1, aux2);

            Console.WriteLine("\n--- Contenido Ordenado por Matrícula (alumnos.csv) ---");
            MostrarArchivo(archivo);
            Console.ReadKey();
        }

        static void CrearArchivoInicial(string ruta)
        {
            string[] registros = {
                "202405,Carlos Lopez", "202401,Ana Martinez", "202408,Luis Gomez",
                "202403,Maria Perez", "202407,Sofia Ruiz", "202402,Jorge Diaz",
                "202406,Elena Torres", "202404,Pedro Silva"
            };
            File.WriteAllLines(ruta, registros);
        }

        static int ObtenerClave(string linea) => int.Parse(linea.Split(',')[0]);

        // Mezcla directa: duplica el tamaño del bloque (1, 2, 4, 8...) en cada pasada
        static void MezclaDirecta(string origen, string f1, string f2)
        {
            int n = File.ReadAllLines(origen).Length;
            int paso = 1;

            for (int tamBloque = 1; tamBloque < n; tamBloque *= 2)
            {
                Console.WriteLine($"\n[Pasada {paso++}] Fase 1: Distribución en bloques de tamaño {tamBloque}...");
                Distribuir(origen, f1, f2, tamBloque);

                Console.WriteLine($"[Pasada {paso - 1}] Fase 2: Mezcla de segmentos hacia archivo principal...");
                Mezclar(origen, f1, f2, tamBloque);
            }
        }

        static void Distribuir(string origen, string f1, string f2, int tamBloque)
        {
            using (StreamReader sr = new StreamReader(origen))
            using (StreamWriter sw1 = new StreamWriter(f1))
            using (StreamWriter sw2 = new StreamWriter(f2))
            {
                bool aPrimero = true;
                while (!sr.EndOfStream)
                {
                    for (int i = 0; i < tamBloque && !sr.EndOfStream; i++)
                        (aPrimero ? sw1 : sw2).WriteLine(sr.ReadLine());
                    aPrimero = !aPrimero;
                }
            }
        }

        static void Mezclar(string destino, string f1, string f2, int tamBloque)
        {
            using (StreamReader sr1 = new StreamReader(f1))
            using (StreamReader sr2 = new StreamReader(f2))
            using (StreamWriter sw = new StreamWriter(destino))
            {
                string l1 = sr1.ReadLine(), l2 = sr2.ReadLine();
                while (l1 != null || l2 != null)
                {
                    int c1 = 0, c2 = 0;
                    while (c1 < tamBloque && c2 < tamBloque && l1 != null && l2 != null)
                    {
                        if (ObtenerClave(l1) <= ObtenerClave(l2)) { sw.WriteLine(l1); l1 = sr1.ReadLine(); c1++; }
                        else { sw.WriteLine(l2); l2 = sr2.ReadLine(); c2++; }
                    }
                    while (c1 < tamBloque && l1 != null) { sw.WriteLine(l1); l1 = sr1.ReadLine(); c1++; }
                    while (c2 < tamBloque && l2 != null) { sw.WriteLine(l2); l2 = sr2.ReadLine(); c2++; }
                }
            }
        }

        static void MostrarArchivo(string ruta)
        {
            foreach (string linea in File.ReadAllLines(ruta)) Console.WriteLine("  " + linea);
        }
    }
}