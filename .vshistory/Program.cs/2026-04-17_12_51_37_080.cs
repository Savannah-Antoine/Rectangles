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

    public class Rectangle(int width, int height)
    {
        
        
    }
