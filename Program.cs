using System;

namespace PyramidBuilder
{
    //Viktor Gustafsson SUT25
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hej, skriv en siffra för att bestämma höjden på pyramiden.");
        start:
            string input = Console.ReadLine();
        // Code so the user picks number for how height of the pyramid.
        // And also a "start:" so the program starts over here above if the user doesn't write a number

            if (int.TryParse(input, out int height) && height > 0)
            {
                //code to se if the user picked a number or something else.

                Console.WriteLine("Välj en symbol pyramiden ska vara gjord av.");
                string symbol = Console.ReadLine();

                for(int i = 1; i <= height; i++)
                {
                    //This code is so that the pyramid builds line by line.

                    Console.Write(new string(' ', height - i));
                    //To get spaces so that the pyramid is centered

                    Console.WriteLine(new string(symbol[0], i * 2 - 1));
                    //code to write the choosen symbol
                }
            }

            else
            {
                Console.WriteLine("Skriv ett nummer inte något annat! Är de svårt att läsa?");
                goto start;
            }
            //Code so that the user writes agaian until a number i choosen and a goto to start when this else is activated.
            
        }
    }
}
