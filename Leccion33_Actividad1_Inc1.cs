using System;

namespace AgendaTelefonica
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] nombres = new string[10];
            string[] telefonos = new string[10];
            int posicion;

            Console.WriteLine("===== AGENDA TELEFONICA =====");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine();
                Console.WriteLine("Persona " + (i + 1));

                Console.Write("Ingrese el nombre: ");
                nombres[i] = Console.ReadLine();

                Console.Write("Ingrese el numero de telefono: ");
                telefonos[i] = Console.ReadLine();
            }

            Console.WriteLine();
            Console.Write("Ingrese la posicion que desea consultar (1-10): ");
            posicion = int.Parse(Console.ReadLine());

            if (posicion >= 1 && posicion <= 10)
            {
                Console.WriteLine();
                Console.WriteLine("Datos almacenados en la posicion " + posicion);
                Console.WriteLine("Nombre: " + nombres[posicion - 1]);
                Console.WriteLine("Telefono: " + telefonos[posicion - 1]);
            }
            else
            {
                Console.WriteLine("Posicion invalida.");
            }

            Console.ReadKey();
        }
    }
}