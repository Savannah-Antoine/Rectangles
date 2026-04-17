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

                WriteLine("-------------- Output 1 -------------------\n");
                WriteLine(r.ToString());

                r.Length = 33;
                r.Width = 44;
                WriteLine($"R1 area is {r.Area}");
                WriteLine($"R1 area is {r.ToString()}");
                WriteLine($"R2 area is {r2.ToString()}");


                WriteLine("\n -----------Output 2 - Objects of Classes are reference types ----------\n");
                r2 = r;

                r.Width = 20;
                r2.Length = 775;

                WriteLine($"R1 {r.ToString()}");
                WriteLine($"R2 {r2.ToString()}");

                Console.ReadLine();


            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }


    }
    class Rectangle()
    {

        private double _width;
        private double _length;

        public Rectangle()
        {
            Width = 0;
            Length = 0;
        }

        public Rectangle(double w_, double l_)
        {
            Width = w_;
            Length = l_;

        }

        public double Length
        {
            get
            {
                return _length;                                                                                                                                
            }
        }





    }
}
    