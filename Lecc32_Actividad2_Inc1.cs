using System;

namespace SignoZodiacal
{
    class Program
    {
        static void Main(string[] args)
        {
            int mes, dia;
            string signo = "";
            string horoscopo = "";

            Console.WriteLine("====================================");
            Console.WriteLine("    SIGNO ZODIACAL Y HOROSCOPO");
            Console.WriteLine("====================================");

            Console.Write("Ingrese el mes de nacimiento (1-12): ");
            mes = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el dia de nacimiento: ");
            dia = int.Parse(Console.ReadLine());

            if ((mes == 3 && dia >= 21) || (mes == 4 && dia <= 19))
            {
                signo = "Aries";
                horoscopo = "Hoy tendras mucha energia para cumplir tus metas.";
            }
            else if ((mes == 4 && dia >= 20) || (mes == 5 && dia <= 20))
            {
                signo = "Tauro";
                horoscopo = "La paciencia sera tu mejor aliada.";
            }
            else if ((mes == 5 && dia >= 21) || (mes == 6 && dia <= 20))
            {
                signo = "Geminis";
                horoscopo = "Recibiras buenas noticias muy pronto.";
            }
            else if ((mes == 6 && dia >= 21) || (mes == 7 && dia <= 22))
            {
                signo = "Cancer";
                horoscopo = "Es un buen momento para compartir con tu familia.";
            }
            else if ((mes == 7 && dia >= 23) || (mes == 8 && dia <= 22))
            {
                signo = "Leo";
                horoscopo = "Tu liderazgo sera reconocido.";
            }
            else if ((mes == 8 && dia >= 23) || (mes == 9 && dia <= 22))
            {
                signo = "Virgo";
                horoscopo = "Organiza tus ideas antes de actuar.";
            }
            else if ((mes == 9 && dia >= 23) || (mes == 10 && dia <= 22))
            {
                signo = "Libra";
                horoscopo = "Encontraras equilibrio en tus decisiones.";
            }
            else if ((mes == 10 && dia >= 23) || (mes == 11 && dia <= 21))
            {
                signo = "Escorpio";
                horoscopo = "Confia en tu intuicion.";
            }
            else if ((mes == 11 && dia >= 22) || (mes == 12 && dia <= 21))
            {
                signo = "Sagitario";
                horoscopo = "Se aproxima una nueva aventura.";
            }
            else if ((mes == 12 && dia >= 22) || (mes == 1 && dia <= 19))
            {
                signo = "Capricornio";
                horoscopo = "El esfuerzo traera recompensas.";
            }
            else if ((mes == 1 && dia >= 20) || (mes == 2 && dia <= 18))
            {
                signo = "Acuario";
                horoscopo = "Una buena oportunidad llegara pronto.";
            }
            else if ((mes == 2 && dia >= 19) || (mes == 3 && dia <= 20))
            {
                signo = "Piscis";
                horoscopo = "Escucha tus emociones antes de decidir.";
            }
            else
            {
                signo = "Fecha invalida";
                horoscopo = "Verifique los datos ingresados.";
            }

            Console.WriteLine();
            Console.WriteLine("Tu signo zodiacal es: " + signo);
            Console.WriteLine("Horoscopo:");
            Console.WriteLine(horoscopo);

            Console.ReadKey();
        }
    }
}