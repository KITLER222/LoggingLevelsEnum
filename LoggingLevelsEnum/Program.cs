using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoggingLevelsEnum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int threshold = int.Parse(Console.ReadLine());

            string level = Console.ReadLine();

            string text = Console.ReadLine();

            if (! Enum.TryParse(level, out LogLevel logLevel))
            {
                Console.WriteLine("unknown level");
                return;
            }
            if ((int)logLevel >= threshold)
            {
                Console.WriteLine($"{level}: {text}");
            }
        }
    }
}
