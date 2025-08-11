using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OOPAsignment_7
{
    internal class Maths
    {
        public static int Const = 0;
        public static int Add(int a, int b)
        {
            Const++;
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            Const++;
            return a - b;
        }

        public static int Multiply(int a, int b)
        {
            Const++;
            return a * b;
        }

        public static double Divide(int a, int b)
        {
            Const++;
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }

            return (double)a / b;
        }

        public static double power(int a, int b)
        {
            Const++;
            return Math.Pow(a, b);
        }

        public static double Average(int[] numbers)
        {
            Const++;
            if (numbers == null || numbers.Length == 0)
            {
                throw new ArgumentException("Array cannot be null or empty.");
            }
            return numbers.Average();
        }

        public static int ShowOperationCount()
        {
            return Const;
        }
    }
}
