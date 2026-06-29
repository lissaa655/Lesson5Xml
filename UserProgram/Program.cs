using System;
using System.IO;

namespace UserProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            if (File.Exists("config.txt"))
            {
                string[] settings = File.ReadAllLines("config.txt");

                string textColor = settings[0];
                string backgroundColor = settings[1];
                string title = settings[2];

                Console.ForegroundColor =
                    (ConsoleColor)Enum.Parse(typeof(ConsoleColor), textColor);

                Console.BackgroundColor =
                    (ConsoleColor)Enum.Parse(typeof(ConsoleColor), backgroundColor);

                Console.Title = title;

                Console.Clear();

                Console.WriteLine(title);
                Console.WriteLine("-------------------------");
                Console.WriteLine("Це програма користувача.");
                Console.WriteLine("Її зовнішнім виглядом керує програма адміністратора.");
            }
            else
            {
                Console.WriteLine("Файл config.txt не знайдено.");
                Console.WriteLine("Спочатку запустіть програму адміністратора.");
            }

            Console.ReadKey();
        }
    }
}