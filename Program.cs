using System;

//Crea un menu para un restaurante con 15 productos.
//El menu se repite cada vez se realiza una venta. Debes almacenar las ventas en un arreglar y mostrar al final el total de las ventas y el total de ventas  por cada producto.
class Restaurante
{
    static void Main(string[] args)
    {

        string[] productos = {
            "Hamburguesa", "Pizza", "Hot Dog", "Tacos", "Sandwich",
            "Ensalada", "Pasta", "Sushi", "Pollo Frito", "Papas Fritas",
            "Refresco", "Agua", "Café", "Postre", "Helado"
        };


        decimal[] precios = {
            80, 120, 50, 40, 60,
            55, 90, 150, 100, 30,
            20, 15, 25, 45, 35
        };


        int[] cantidadVendida = new int[15];


        bool repetirmenu = true;


        while (repetirmenu)
        {
            Console.Clear();
            

            Console.WriteLine("*** MENÚ DEL RESTAURANTE *** ");
            Console.WriteLine("*******************************");


            for (int i = 0; i < productos.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {productos[i]} = ${precios[i]}");
            }
            Console.WriteLine("16. Terminar ventas");
            Console.WriteLine("*******************************");
            Console.Write("Seleccione un producto: ");


            int opcion = int.Parse(Console.ReadLine());


            if (opcion == 16)
            {
                repetirmenu = false;
            }
            else if (opcion >= 1 && opcion <= 15)
            {
                cantidadVendida[opcion - 1]++;
                Console.WriteLine($"El producto {productos[opcion - 1]} fue agregado correctamente");
                Console.WriteLine("Presione ENTER para continuar...");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("ESTA OPCION NO EXISTE. Presione ENTER...");
                Console.ReadLine();
            }
        }


        Console.Clear();
        Console.WriteLine("*** REPORTE DE VENTAS ***");
        Console.WriteLine("*******************************");


        decimal totalGeneral = 0;



        for (int i = 0; i < productos.Length; i++)
        {
            decimal totalProducto = cantidadVendida[i] * precios[i]; totalGeneral += totalProducto;

            Console.WriteLine($"{productos[i]}: {cantidadVendida[i]} ventas = Total: ${totalProducto}");
        }


        Console.WriteLine("*******************************");
        Console.WriteLine($"TOTAL DE LA VENTAS: ${totalGeneral}");
        Console.WriteLine("\n Presione ENTER para salir...");
        Console.ReadLine();
    }
}
