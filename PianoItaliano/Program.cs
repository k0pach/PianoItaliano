using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PianoItaliano
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int ind = 0;
            while (true)
            {
                Random rand = new Random();

                switch (Console.ReadKey().Key)
                {
                    case ConsoleKey.D1: 
                        Console.Beep(rand.Next(37, 15000), 1600);
                        args[ind] = Convert.ToString(Console.ReadKey().Key);
                        break;
                    case ConsoleKey.D2:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D3:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D4:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D5:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D6:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D7:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D8:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D9:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                    case ConsoleKey.D0:
                        Console.Beep(rand.Next(37, 15000), 1600);
                        break;
                }

                ind++;

                for(int i = 0; i < args.Length; i++)
                {
                    Console.WriteLine(args[i]);
                }
            }
        }
    }
}
