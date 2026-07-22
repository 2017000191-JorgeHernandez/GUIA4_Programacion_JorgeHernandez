using System;

class Program
{
    static void Main()
    {
        double quetzales;
        double dolar, euro, pesoMex, yen, libra;

        Console.Write("Ingrese la cantidad en quetzales (GTQ): ");
        quetzales = double.Parse(Console.ReadLine());

        dolar = quetzales * 0.13;
        euro = quetzales * 0.11;
        pesoMex = quetzales * 2.45;
        yen = quetzales * 19.30;
        libra = quetzales * 0.09;

        Console.WriteLine();
        Console.WriteLine("Equivalencias:");
        Console.WriteLine("Dólar estadounidense: " + dolar.ToString("0.00"));
        Console.WriteLine("Euro: " + euro.ToString("0.00"));
        Console.WriteLine("Peso mexicano: " + pesoMex.ToString("0.00"));
        Console.WriteLine("Yen japonés: " + yen.ToString("0.00"));
        Console.WriteLine("Libra esterlina: " + libra.ToString("0.00"));

        Console.ReadKey();
    }
}