using System;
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
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }


    }
    public class Rectangle
    {






    }
}
