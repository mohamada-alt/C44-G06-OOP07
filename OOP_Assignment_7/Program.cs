using System;


namespace OOPAsignment_7
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine(Maths.Add(5, 3));
            Console.WriteLine(Maths.Subtract(10, 4));
            Console.WriteLine(Maths.Multiply(6, 7));
            Console.WriteLine(Maths.Divide(6, 8));
            Console.WriteLine(Maths.power(2, 3));
            int[] numbers = { 1, 2, 3, 4, 5 };
            Console.WriteLine(Maths.Average(numbers));
            Console.WriteLine("==========================");
            Console.WriteLine("Total operations performed: " + Maths.ShowOperationCount());


        }
    }

}