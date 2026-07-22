using System;

namespace ConversionMetros
{
    class Program
    {
        static void Main(string[] args)
        {
            double metros;
            int opcion;
            double resultado = 0;

            Console.Write("Ingrese la cantidad en metros: ");
            metros = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\n===== MENU DE CONVERSION =====");
            Console.WriteLine("1. Milimetros");
            Console.WriteLine("2. Centimetros");
            Console.WriteLine("3. Decimetros");
            Console.WriteLine("4. Hectometros");
            Console.WriteLine("5. Kilometros");
            Console.Write("Seleccione una opcion: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    resultado = metros * 1000;
                    Console.WriteLine("\n" + metros + " metros equivale a " + resultado + " milimetros.");
                    break;

                case 2:
                    resultado = metros * 100;
                    Console.WriteLine("\n" + metros + " metros equivale a " + resultado + " centimetros.");
                    break;

                case 3:
                    resultado = metros * 10;
                    Console.WriteLine("\n" + metros + " metros equivale a " + resultado + " decimetros.");
                    break;

                case 4:
                    resultado = metros / 100;
                    Console.WriteLine("\n" + metros + " metros equivale a " + resultado + " hectometros.");
                    break;

                case 5:
                    resultado = metros / 1000;
                    Console.WriteLine("\n" + metros + " metros equivale a " + resultado + " kilometros.");
                    break;

                default:
                    Console.WriteLine("\nOpcion no valida.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}