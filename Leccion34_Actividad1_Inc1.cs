using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese un numero decimal: ");
        int numero = int.Parse(Console.ReadLine());

        string binario = Convert.ToString(numero, 2);

        Console.WriteLine("Numero en binario: " + binario);

        Console.ReadKey();
    }
}