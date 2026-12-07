using System;

namespace Prog02_BurbujaInventario
{
    struct Producto { public string Nombre; public double Precio; }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 2: INVENTARIO POR PRECIO (BURBUJA) ===");
            Producto[] inventario = CapturarProductos();

            Console.WriteLine("\n--- Inventario Original ---");
            Mostrar(inventario);

            OrdenarBurbuja(inventario);

            Console.WriteLine("\n--- Inventario Ordenado Ascendentemente ---");
            Mostrar(inventario);

            Console.WriteLine($"\nMás barato: {inventario[0].Nombre} (${inventario[0].Precio:F2})");
            Console.WriteLine($"Más caro  : {inventario[inventario.Length - 1].Nombre} (${inventario[inventario.Length - 1].Precio:F2})");
            Console.ReadKey();
        }

        static Producto[] CapturarProductos()
        {
            Console.Write("¿Usar 10 productos de prueba (S) o capturar manualmente (N)?: ");
            if (Console.ReadLine().ToUpper() == "S")
            {
                return new Producto[] {
                    new Producto { Nombre = "Mouse", Precio = 350 }, new Producto { Nombre = "Monitor", Precio = 4200 },
                    new Producto { Nombre = "Teclado", Precio = 890 }, new Producto { Nombre = "USB 64GB", Precio = 180 },
                    new Producto { Nombre = "Laptop", Precio = 16500 }, new Producto { Nombre = "Audífonos", Precio = 620 },
                    new Producto { Nombre = "Webcam", Precio = 1150 }, new Producto { Nombre = "Cable HDMI", Precio = 140 },
                    new Producto { Nombre = "SSD 1TB", Precio = 1950 }, new Producto { Nombre = "Silla Gamer", Precio = 3800 }
                };
            }

            int n = LeerEntero("Cantidad de productos (mínimo 10): ", 10, 100);
            Producto[] arr = new Producto[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nombre del producto {i + 1}: ");
                arr[i].Nombre = Console.ReadLine();
                double p;
                do { Console.Write("Precio: "); } while (!double.TryParse(Console.ReadLine(), out p) || p < 0);
                arr[i].Precio = p;
            }
            return arr;
        }

        // Intercambia la estructura completa para conservar la relación Nombre-Precio
        static void OrdenarBurbuja(Producto[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - 1 - i; j++)
                    if (arr[j].Precio > arr[j + 1].Precio)
                    {
                        Producto temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
        }

        static void Mostrar(Producto[] arr)
        {
            foreach (var p in arr) Console.WriteLine($"{p.Nombre,-18} | ${p.Precio:F2}");
        }

        static int LeerEntero(string msg, int min, int max)
        {
            int val;
            do { Console.Write(msg); } while (!int.TryParse(Console.ReadLine(), out val) || val < min || val > max);
            return val;
        }
    }
}