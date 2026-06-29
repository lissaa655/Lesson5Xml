using System;
using System.IO;

namespace AdminProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Програма адміністратора");

            Console.Write("Введіть колір тексту (Red, Green, Blue, Yellow, White): ");
            string textColor = Console.ReadLine();

            Console.Write("Введіть колір фону (Black, DarkBlue, DarkGreen, DarkRed): ");
            string backgroundColor = Console.ReadLine();

            Console.Write("Введіть заголовок програми користувача: ");
            string title = Console.ReadLine();

            using (StreamWriter writer = new StreamWriter("config.txt"))
            {
                writer.WriteLine(textColor);
                writer.WriteLine(backgroundColor);
                writer.WriteLine(title);
            }

            Console.WriteLine("Налаштування збережено у файл config.txt");
            Console.ReadKey();
        }
    }
}
