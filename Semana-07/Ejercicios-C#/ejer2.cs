using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios_C_
{
    internal class ejer2
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int secreto = rnd.Next(1, 21);
            int intentos = 3;

            Console.WriteLine("*************************************************");
            Console.WriteLine("*        BIENVENIDOS AL JUEGO ADIVINADOR        *");
            Console.WriteLine("*                                               *");
            Console.WriteLine("* 1. Ud. deberá adivinar el número entre 1 y 20 *");
            Console.WriteLine("* 2. Ud. tiene 3 intentos                       *");
            Console.WriteLine("* 3. Por cada falla se otorgará una pista       *");
            Console.WriteLine("*************************************************");

            do
            {
                Console.Write($"\nIngrese número (Intento {intentos}): ");
                int num = int.Parse(Console.ReadLine());

                if(num == secreto)
                {
                    Console.WriteLine("\nFelicidades. Adivinaste!");
                    return;
                }
                else
                {
                    intentos--;
                    if (num < secreto)
                        Console.WriteLine("El número es mayor.");
                    else
                        Console.WriteLine("El número es menor.");
                }
            } while (intentos > 0);
            Console.WriteLine("\nNo lograste adivinar el número " + secreto);
            Console.ReadKey();
        }
    }
}
