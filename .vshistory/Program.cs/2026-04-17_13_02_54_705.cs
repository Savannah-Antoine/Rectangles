using System;
using System.ComponentModel.DataAnnotations;
using static System.Console;
namespace Rectangles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            try
            {

                Rectangle r = new Rectangle();
                Rectangle r2 = new Rectangle(11, 22);
                Rectangle r3 = new Rectangle(-33, 22);

                WriteLine("-------------- Output ! -------------------\n");
                WriteLine(r.ToString());

                r.Length = 33;
                r.Width = 44;
                WriteLine($"R1 area is {r.Area}");
                WriteLine($"R1 area is {r.ToString()}");
                WriteLine($"R2 area is {r2.ToString()}");


            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }


    }
    public class Rectangle()
    {






    }
}
    