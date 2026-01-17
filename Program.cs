using System;

namespace LoginConsola
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sistema Login");
            Console.Write("Ingrese su usuario: ");
            string usuario = Console.ReadLine();
            Console.Write("Ingrese su Contraseña: ");
            int password = int.Parse(Console.ReadLine());

          /*if((usuario == "jperez") && (password == 123456))
            {
                Console.WriteLine("Bienvenido al Sistema");
            }
            else
            {
                Console.WriteLine("Vayase de ahi importor");
            }*/

            if ((usuario == "jperez") || (password == 123456))
            {
                Console.WriteLine("Bienvenido al Sistema");
            }
            else
            {
                Console.WriteLine("Vayase de ahi importor");
            }
        }
    }
}