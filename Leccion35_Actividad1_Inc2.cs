using System;

class Program
{
    static void Main()
    {
        int precio, pago, cambio;
        int b200, b100, b50, b20, monedas;

        Console.Write("Ingrese el precio del producto: ");
        precio = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el billete con el que pago el cliente: ");
        pago = int.Parse(Console.ReadLine());

        if (pago < precio)
        {
            Console.WriteLine("El dinero no es suficiente.");
        }
        else
        {
            cambio = pago - precio;

            b200 = cambio / 200;
            cambio %= 200;

            b100 = cambio / 100;
            cambio %= 100;

            b50 = cambio / 50;
            cambio %= 50;

            b20 = cambio / 20;
            cambio %= 20;

            monedas = cambio;

            Console.WriteLine();
            Console.WriteLine("Cambio total: Q" + (pago - precio));
            Console.WriteLine("Billetes de Q200: " + b200);
            Console.WriteLine("Billetes de Q100: " + b100);
            Console.WriteLine("Billetes de Q50: " + b50);
            Console.WriteLine("Billetes de Q20: " + b20);
            Console.WriteLine("Monedas: Q" + monedas);
        }

        Console.ReadKey();
    }
}