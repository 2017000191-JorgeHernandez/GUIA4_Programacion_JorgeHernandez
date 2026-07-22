using System;

class Program
{
    static void Main()
    {
        double peso, altura, imc;

        Console.Write("Ingrese su peso en kilogramos: ");
        peso = double.Parse(Console.ReadLine());

        Console.Write("Ingrese su altura en metros: ");
        altura = double.Parse(Console.ReadLine());

        imc = peso / (altura * altura);

        Console.WriteLine();
        Console.WriteLine("Su IMC es: " + imc.ToString("0.00"));

        if (imc < 18.5)
        {
            Console.WriteLine("Clasificacion: Bajo peso");
        }
        else if (imc < 25)
        {
            Console.WriteLine("Clasificacion: Peso normal");
        }
        else if (imc < 30)
        {
            Console.WriteLine("Clasificacion: Sobrepeso");
        }
        else
        {
            Console.WriteLine("Clasificacion: Obesidad");
        }

        Console.ReadKey();
    }
}