using System;
using System.IO;

namespace Prog14_MezclaNaturalBitacora
{
    internal class Program
    {
        static void Main()
        {
            string archivo = "bitacora.csv", f1 = "bit_aux1.csv", f2 = "bit_aux2.csv";
            Console.WriteLine("=== PROGRAMA 14: MEZCLA NATURAL (BITÁCORA POR FECHA) ===");

            // Clave en formato fecha normalizada YYYYMMDD
            File.WriteAllLines(archivo, new[] {
                "20260301,Inicio de servidor", "20260305,Respaldo BD", "20260302,Error de red",
                "20260308,Actualización OS", "20260310,Usuario conectado", "20260304,Alerta CPU",
                "20260306,Limpieza caché", "20260303,Reinicio servicio"
            });

            Console.WriteLine("\n--- Bitácora Original ---");
            Mostrar(archivo);

            MezclaNatural(archivo, f1, f2);

            Console.WriteLine("\n--- Bitácora Ordenada Cronológicamente ---");
            Mostrar(archivo);
            Console.ReadKey();
        }

        static int Clave(string linea) => int.Parse(linea.Split(',')[0]);

        static void MezclaNatural(string origen, string f1, string f2)
        {
            int pasadas = 0;
            while (true)
            {
                pasadas++;
                int corridas = Distribuir(origen, f1, f2);
                Console.WriteLine($"Pasada {pasadas} -> Corridas detectadas: {corridas}");
                if (corridas <= 1) break;
                Fusionar(origen, f1, f2);
            }
            Console.WriteLine($"Total de pasadas realizadas: {pasadas}");
        }

        static int Distribuir(string origen, string f1, string f2)
        {
            int corridas = 0;
            using (var sr = new StreamReader(origen))
            using (var sw1 = new StreamWriter(f1))
            using (var sw2 = new StreamWriter(f2))
            {
                bool turno = true;
                int ant = int.MinValue;
                while (!sr.EndOfStream)
                {
                    string linea = sr.ReadLine();
                    int claveActual = Clave(linea);
                    if (corridas == 0) corridas = 1;
                    else if (claveActual < ant) { turno = !turno; corridas++; }
                    (turno ? sw1 : sw2).WriteLine(linea);
                    ant = claveActual;
                }
            }
            return corridas;
        }

        static void Fusionar(string destino, string f1, string f2)
        {
            using (var sr1 = new StreamReader(f1))
            using (var sr2 = new StreamReader(f2))
            using (var sw = new StreamWriter(destino))
            {
                string l1 = sr1.ReadLine(), l2 = sr2.ReadLine();
                while (l1 != null || l2 != null)
                {
                    bool fin1 = (l1 == null), fin2 = (l2 == null);
                    while (!fin1 || !fin2)
                    {
                        if (!fin1 && (fin2 || Clave(l1) <= Clave(l2)))
                        {
                            int ant1 = Clave(l1);
                            sw.WriteLine(l1);
                            l1 = sr1.ReadLine();
                            fin1 = (l1 == null || Clave(l1) < ant1);
                        }
                        else if (!fin2)
                        {
                            int ant2 = Clave(l2);
                            sw.WriteLine(l2);
                            l2 = sr2.ReadLine();
                            fin2 = (l2 == null || Clave(l2) < ant2);
                        }
                    }
                }
            }
        }

        static void Mostrar(string ruta)
        {
            foreach (string l in File.ReadAllLines(ruta)) Console.WriteLine("  " + l);
        }
    }
}