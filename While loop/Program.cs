using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace While_loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int i = 0;

            //while (i < 5)
            //{
            //    i++;
            //    Console.WriteLine("i = " + i);

            //}

            string text = "dev Joshua";
            int index = 0;
            int letterCount = 0;

            while (index < text.Length)
            {
                if (text[index] != ' ')
                {
                    letterCount++;
                    Console.WriteLine($"Letter {letterCount}: {text[index]}");
                }

                index++;
            }

            Console.WriteLine($"Total letters (excluding spaces): {letterCount}");

        }
    }
}
